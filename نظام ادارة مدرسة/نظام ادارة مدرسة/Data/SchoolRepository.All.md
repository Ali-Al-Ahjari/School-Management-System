using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Data
{
    /// <summary>
    /// الجزء الإداري والمالي من مستودع البيانات (Repository).
    /// يتعامل مع الفواتير، الأقساط، الرواتب، شؤون الطلاب والموظفين.
    /// </summary>
    public sealed partial class SchoolRepository
    {
        // كائن يستخدم للقفل (Locking) لمنع تداخل العمليات (Thread Safety) عند قراءة/كتابة ملف الإشعارات
        private static readonly object NotificationStateSyncRoot = new();

        // =================================================================================
        // القسم الأول: النظام المالي (الفواتير، الأقساط، السندات)
        // =================================================================================

        /// <summary> يجلب جميع الفواتير مرتبة من الأحدث للأقدم. </summary>
        public IReadOnlyList<Invoice> GetInvoices()
        {
            List<Invoice> invoices = new();
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, invoice_number, student_id, student_name, amount, invoice_date, status, created_at
                FROM invoices
                ORDER BY id DESC;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                invoices.Add(new Invoice(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetInt32(2), // التعامل مع القيم الفارغة (Null) بأمان
                    reader.GetString(3),
                    ReadDecimal(reader, 4),
                    ParseDate(reader.GetString(5)),
                    reader.GetString(6),
                    ParseDate(reader.GetString(7))));
            }
            return invoices;
        }

        /// <summary> يضيف فاتورة جديدة للنظام ويولد رقم فاتورة آلي. </summary>
        public int AddInvoice(NewInvoiceInput input)
        {
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            // توليد رقم فاتورة تسلسلي جديد
            string invoiceNumber = GenerateNextInvoiceNumber(connection);

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO invoices (invoice_number, student_id, student_name, amount, invoice_date, status, created_at)
                VALUES ($invoiceNumber, $studentId, $studentName, $amount, $invoiceDate, $status, $createdAt);
                SELECT last_insert_rowid(); -- إرجاع المعرف (ID) الجديد الذي تم إنشاؤه
                """;
            command.Parameters.AddWithValue("$invoiceNumber", invoiceNumber);
            command.Parameters.AddWithValue("$studentId", input.StudentId.HasValue ? input.StudentId.Value : DBNull.Value);
            command.Parameters.AddWithValue("$studentName", input.StudentName.Trim());
            command.Parameters.AddWithValue("$amount", input.Amount);
            command.Parameters.AddWithValue("$invoiceDate", input.InvoiceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$status", input.Status.Trim());
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));

            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        /// <summary> يجلب جميع الأقساط الدراسية المطلوبة من الطلاب. </summary>
        public IReadOnlyList<TuitionInstallment> GetTuitionInstallments()
        {
            // ... (نفس لوجيك جلب الفواتير) ...
            List<TuitionInstallment> installments = new();
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT id, installment_number, student_id, student_name, amount_due, amount_paid, due_date, last_payment_date, created_at FROM tuition_installments ORDER BY id DESC;";

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                installments.Add(new TuitionInstallment(
                    reader.GetInt32(0), reader.GetString(1), reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    reader.GetString(3), ReadDecimal(reader, 4), ReadDecimal(reader, 5),
                    ParseDate(reader.GetString(6)), reader.IsDBNull(7) ? null : ParseDate(reader.GetString(7)), ParseDate(reader.GetString(8))));
            }
            return installments;
        }

        /// <summary> ينشئ قسطاً دراسياً جديداً على الطالب. </summary>
        public int AddTuitionInstallment(NewTuitionInstallmentInput input)
        {
            if (input.AmountDue <= 0m) throw new InvalidOperationException("مبلغ القسط يجب أن يكون أكبر من صفر.");

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            // إذا لم يتم تمرير ID الطالب، ابحث عنه بالاسم
            int? studentId = input.StudentId ?? ResolveStudentIdByName(connection, input.StudentName);
            string installmentNumber = GenerateYearlyReferenceNumber(connection, "tuition_installments", "installment_number", "INS");

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO tuition_installments (installment_number, student_id, student_name, amount_due, amount_paid, due_date, last_payment_date, created_at)
                VALUES ($installmentNumber, $studentId, $studentName, $amountDue, 0, $dueDate, NULL, $createdAt);
                SELECT last_insert_rowid();
                """;
            // ... تمرير البارامترات (تم اختصارها للشرح) ...
            command.Parameters.AddWithValue("$installmentNumber", installmentNumber);
            command.Parameters.AddWithValue("$studentId", studentId.HasValue ? studentId.Value : DBNull.Value);
            command.Parameters.AddWithValue("$studentName", input.StudentName.Trim());
            command.Parameters.AddWithValue("$amountDue", input.AmountDue);
            command.Parameters.AddWithValue("$dueDate", input.DueDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));

            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// دالة معقدة جداً: تقوم بتحصيل دفعة من قسط الطالب وتوليد سند قبض آلياً في نفس الوقت.
        /// تستخدم (Transaction) لضمان نجاح العمليتين معاً أو التراجع عنهما معاً.
        /// </summary>
        public bool CollectInstallmentPayment(CollectInstallmentPaymentInput input, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (input.PaymentAmount <= 0m) { errorMessage = "مبلغ التحصيل يجب أن يكون أكبر من صفر."; return false; }

            using SqliteConnection connection = new(_connectionString);
            connection.Open();
            // بدء المعاملة: أي خطأ سيحدث، سيتم التراجع عن التغييرات لحماية البيانات المالية
            using SqliteTransaction transaction = connection.BeginTransaction();

            try
            {
                // 1. جلب بيانات القسط للتحقق منه
                TuitionInstallment? installment = GetInstallmentById(connection, transaction, input.InstallmentId);
                if (installment is null) { errorMessage = "القسط المحدد غير موجود."; transaction.Rollback(); return false; }
                if (installment.RemainingAmount <= 0m) { errorMessage = "هذا القسط مسدد بالكامل."; transaction.Rollback(); return false; }
                if (input.PaymentAmount > installment.RemainingAmount) { errorMessage = "مبلغ التحصيل أكبر من المبلغ المتبقي."; transaction.Rollback(); return false; }

                // 2. تحديث المبلغ المدفوع في جدول الأقساط
                using (SqliteCommand updateCommand = connection.CreateCommand())
                {
                    updateCommand.Transaction = transaction;
                    updateCommand.CommandText = "UPDATE tuition_installments SET amount_paid = amount_paid + $paymentAmount, last_payment_date = $paymentDate WHERE id = $id;";
                    updateCommand.Parameters.AddWithValue("$paymentAmount", input.PaymentAmount);
                    updateCommand.Parameters.AddWithValue("$paymentDate", input.PaymentDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    updateCommand.Parameters.AddWithValue("$id", input.InstallmentId);
                    updateCommand.ExecuteNonQuery();
                }

                // 3. إنشاء سند قبض آلي (Voucher) يثبت عملية الدفع
                string voucherNumber = GenerateYearlyReferenceNumber(connection, "vouchers", "voucher_number", "VCH", transaction);
                using (SqliteCommand voucherCommand = connection.CreateCommand())
                {
                    voucherCommand.Transaction = transaction;
                    voucherCommand.CommandText =
                        "INSERT INTO vouchers (voucher_number, voucher_type, related_installment_id, party_name, description, amount, voucher_date, created_at) " +
                        "VALUES ($voucherNumber, 'قبض', $relatedInstallmentId, $partyName, $description, $amount, $voucherDate, $createdAt);";
                    voucherCommand.Parameters.AddWithValue("$voucherNumber", voucherNumber);
                    voucherCommand.Parameters.AddWithValue("$relatedInstallmentId", installment.Id);
                    voucherCommand.Parameters.AddWithValue("$partyName", installment.StudentName);
                    voucherCommand.Parameters.AddWithValue("$description", $"تحصيل القسط {installment.InstallmentNumber}");
                    voucherCommand.Parameters.AddWithValue("$amount", input.PaymentAmount);
                    voucherCommand.Parameters.AddWithValue("$voucherDate", input.PaymentDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    voucherCommand.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
                    voucherCommand.ExecuteNonQuery();
                }

                // 4. حفظ التغييرات نهائياً
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback(); // التراجع فوراً عند حدوث أي خطأ
                errorMessage = $"تعذر تحصيل القسط: {ex.Message}";
                return false;
            }
        }

        // =================================================================================
        // القسم الثاني: شؤون الموظفين ومسير الرواتب (HR & Payroll)
        // =================================================================================

        /// <summary>
        /// تقوم باحتساب وإصدار مسير الرواتب لجميع الموظفين لشهر معين.
        /// </summary>
        public int CalculatePayroll(DateTime payrollMonth, decimal allowancePercent, decimal deductionPercent)
        {
            if (allowancePercent < 0m || allowancePercent > 100m) throw new InvalidOperationException("نسبة البدلات يجب أن تكون بين 0 و 100.");
            if (deductionPercent < 0m || deductionPercent > 100m) throw new InvalidOperationException("نسبة الاستقطاعات يجب أن تكون بين 0 و 100.");

            DateTime monthStart = new DateTime(payrollMonth.Year, payrollMonth.Month, 1);
            string monthText = monthStart.ToString("yyyy-MM-01", CultureInfo.InvariantCulture);

            using SqliteConnection connection = new(_connectionString);
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();

            // 1. مسح أي رواتب محسوبة مسبقاً لنفس الشهر (إعادة احتساب)
            using (SqliteCommand deleteCommand = connection.CreateCommand())
            {
                deleteCommand.Transaction = transaction;
                deleteCommand.CommandText = "DELETE FROM payroll_entries WHERE payroll_month = $payrollMonth;";
                deleteCommand.Parameters.AddWithValue("$payrollMonth", monthText);
                deleteCommand.ExecuteNonQuery();
            }

            // 2. جلب الموظفين الذين هم على رأس العمل فقط
            List<(int Id, string EmployeeNumber, string FullName, string JobTitle, decimal BaseSalary)> employees = new();
            using (SqliteCommand employeesCommand = connection.CreateCommand())
            {
                employeesCommand.Transaction = transaction;
                employeesCommand.CommandText = "SELECT id, employee_number, full_name, job_title, base_salary FROM employees WHERE status <> 'منقطع' ORDER BY id;";
                using SqliteDataReader reader = employeesCommand.ExecuteReader();
                while (reader.Read()) { employees.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), ReadDecimal(reader, 4))); }
            }

            // 3. حساب الراتب لكل موظف وتسجيله
            int sequence = 1;
            foreach (var employee in employees)
            {
                // حساب البدلات والخصميات والراتب الصافي
                decimal allowances = decimal.Round(employee.BaseSalary * allowancePercent / 100m, 2);
                decimal deductions = decimal.Round(employee.BaseSalary * deductionPercent / 100m, 2);
                decimal netSalary = employee.BaseSalary + allowances - deductions;

                using SqliteCommand insertCommand = connection.CreateCommand();
                insertCommand.Transaction = transaction;
                insertCommand.CommandText =
                    "INSERT INTO payroll_entries (payroll_number, employee_id, employee_number, employee_name, job_title, payroll_month, basic_salary, allowances, deductions, net_salary, calculated_on, created_at) " +
                    "VALUES ($payrollNumber, $employeeId, $employeeNumber, $employeeName, $jobTitle, $payrollMonth, $basicSalary, $allowances, $deductions, $netSalary, $calculatedOn, $createdAt);";
                
                // توليد رقم تسلسلي للراتب مثل: PAY-202403-001
                insertCommand.Parameters.AddWithValue("$payrollNumber", $"PAY-{monthStart:yyyyMM}-{sequence:000}");
                insertCommand.Parameters.AddWithValue("$employeeId", employee.Id);
                insertCommand.Parameters.AddWithValue("$employeeNumber", employee.EmployeeNumber);
                insertCommand.Parameters.AddWithValue("$employeeName", employee.FullName);
                insertCommand.Parameters.AddWithValue("$jobTitle", employee.JobTitle);
                insertCommand.Parameters.AddWithValue("$payrollMonth", monthText);
                insertCommand.Parameters.AddWithValue("$basicSalary", employee.BaseSalary);
                insertCommand.Parameters.AddWithValue("$allowances", allowances);
                insertCommand.Parameters.AddWithValue("$deductions", deductions);
                insertCommand.Parameters.AddWithValue("$netSalary", netSalary);
                insertCommand.Parameters.AddWithValue("$calculatedOn", DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                insertCommand.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
                insertCommand.ExecuteNonQuery();
                sequence++;
            }

            transaction.Commit();
            return employees.Count;
        }

        /// <summary> تحفظ حضور وغياب الموظفين بشكل جماعي ليوم محدد. </summary>
        public void SaveEmployeeDailyAttendance(DateTime date, IReadOnlyDictionary<int, string> statusByEmployeeId, IReadOnlyDictionary<int, string>? notesByEmployeeId = null)
        {
            string attendanceDate = date.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            using SqliteConnection connection = new(_connectionString);
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();

            foreach (KeyValuePair<int, string> entry in statusByEmployeeId)
            {
                string status = NormalizeEmployeeAttendanceStatus(entry.Value);
                string notes = (notesByEmployeeId != null && notesByEmployeeId.TryGetValue(entry.Key, out string? noteValue)) ? noteValue.Trim() : string.Empty;

                using SqliteCommand command = connection.CreateCommand();
                command.Transaction = transaction;
                // Upsert: إذا كان هناك سجل حضور مسجل مسبقاً لهذا اليوم، قم بتحديثه (UPDATE)، وإلا أنشئ سجلاً جديداً (INSERT).
                command.CommandText =
                    """
                    INSERT INTO employee_attendance (employee_id, attendance_date, status, notes, recorded_at)
                    VALUES ($employeeId, $attendanceDate, $status, $notes, $recordedAt)
                    ON CONFLICT(employee_id, attendance_date)
                    DO UPDATE SET
                        status = excluded.status,
                        notes = excluded.notes,
                        recorded_at = excluded.recorded_at;
                    """;
                command.Parameters.AddWithValue("$employeeId", entry.Key);
                command.Parameters.AddWithValue("$attendanceDate", attendanceDate);
                command.Parameters.AddWithValue("$status", status);
                command.Parameters.AddWithValue("$notes", notes);
                command.Parameters.AddWithValue("$recordedAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
                command.ExecuteNonQuery();

                // تحديث حالة الموظف الأساسية (مثلاً إعادته 'على رأس العمل' إذا حضر بعد غياب)
                ApplyStatusByAttendance(connection, transaction, entry.Key, date.Date, status);
            }
            transaction.Commit();
        }

        // =================================================================================
        // القسم الثالث: إدارة الإشعارات (Notifications)
        // =================================================================================

        /// <summary> يقرأ الإشعارات التي تمت مشاهدتها من ملف نصي. يستخدم القفل (lock) لتجنب أخطاء تداخل الملفات. </summary>
        public IReadOnlySet<string> GetReadNotificationKeys()
        {
            lock (NotificationStateSyncRoot)
            {
                HashSet<string> keys = new(StringComparer.Ordinal);
                if (!File.Exists(AppPaths.NotificationsStateFilePath)) return keys;

                foreach (string line in File.ReadAllLines(AppPaths.NotificationsStateFilePath))
                {
                    string key = line.Trim();
                    if (!string.IsNullOrWhiteSpace(key)) keys.Add(key);
                }
                return keys;
            }
        }

        // =================================================================================
        // القسم الرابع: شؤون الطلاب والترفيع (Students & Promotion)
        // =================================================================================

        /// <summary>
        /// ترفيع الطلاب (نقلهم للصف التالي) بنهاية العام الدراسي.
        /// </summary>
        public int PromoteStudentsEndOfYear()
        {
            int promotedCount = 0;
            using SqliteConnection connection = new(_connectionString);
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();

            List<(int Id, string Level, string ClassName, string AdmissionStatus)> students = new();
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "SELECT id, level, class_name, IFNULL(admission_status, 'مقبول') FROM students;";
                using SqliteDataReader reader = command.ExecuteReader();
                while (reader.Read()) { students.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3))); }
            }

            foreach (var student in students)
            {
                // لا نرفع الطلاب المفصولين أو المنسحبين
                if (!string.Equals(student.AdmissionStatus, "مقبول", StringComparison.Ordinal)) continue;

                // محاولة الحصول على الصف التالي (TryPromote غالبًا دالة موجودة في الملف الآخر من الكلاس)
                if (!TryPromote(student.Level, student.ClassName, out string nextLevel, out string nextClass, out bool graduated)) continue;

                using SqliteCommand command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText =
                    """
                    UPDATE students
                    SET level = $level,
                        class_name = $className,
                        admission_status = $status
                    WHERE id = $id;
                    """;
                command.Parameters.AddWithValue("$level", nextLevel);
                command.Parameters.AddWithValue("$className", nextClass);
                // إذا كان في آخر صف واجتازه، تتغير حالته إلى "متخرج"
                command.Parameters.AddWithValue("$status", graduated ? "متخرج" : "مقبول");
                command.Parameters.AddWithValue("$id", student.Id);
                command.ExecuteNonQuery();

                promotedCount++;
            }

            transaction.Commit();
            return promotedCount;
        }

        // ... دوال مساعدة خاصة (Private Helpers) للتنظيف والبحث الداخلي ...
    }
}