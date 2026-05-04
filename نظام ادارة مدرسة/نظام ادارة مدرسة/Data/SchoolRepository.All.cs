using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Data
{
    public sealed partial class SchoolRepository
    {
        private static readonly object NotificationStateSyncRoot = new();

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
                    reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    reader.GetString(3),
                    ReadDecimal(reader, 4),
                    ParseDate(reader.GetString(5)),
                    reader.GetString(6),
                    ParseDate(reader.GetString(7))));
            }

            return invoices;
        }

        public int AddInvoice(NewInvoiceInput input)
        {
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            string invoiceNumber = GenerateNextInvoiceNumber(connection);

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO invoices (invoice_number, student_id, student_name, amount, invoice_date, status, created_at)
                VALUES ($invoiceNumber, $studentId, $studentName, $amount, $invoiceDate, $status, $createdAt);
                SELECT last_insert_rowid();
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

        public IReadOnlyList<TuitionInstallment> GetTuitionInstallments()
        {
            List<TuitionInstallment> installments = new();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, installment_number, student_id, student_name, amount_due, amount_paid, due_date, last_payment_date, created_at
                FROM tuition_installments
                ORDER BY id DESC;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                installments.Add(new TuitionInstallment(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    reader.GetString(3),
                    ReadDecimal(reader, 4),
                    ReadDecimal(reader, 5),
                    ParseDate(reader.GetString(6)),
                    reader.IsDBNull(7) ? null : ParseDate(reader.GetString(7)),
                    ParseDate(reader.GetString(8))));
            }

            return installments;
        }

        public int AddTuitionInstallment(NewTuitionInstallmentInput input)
        {
            if (input.AmountDue <= 0m)
            {
                throw new InvalidOperationException("مبلغ القسط يجب أن يكون أكبر من صفر.");
            }

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            int? studentId = input.StudentId ?? ResolveStudentIdByName(connection, input.StudentName);
            string installmentNumber = GenerateYearlyReferenceNumber(connection, "tuition_installments", "installment_number", "INS");

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO tuition_installments (installment_number, student_id, student_name, amount_due, amount_paid, due_date, last_payment_date, created_at)
                VALUES ($installmentNumber, $studentId, $studentName, $amountDue, 0, $dueDate, NULL, $createdAt);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$installmentNumber", installmentNumber);
            command.Parameters.AddWithValue("$studentId", studentId.HasValue ? studentId.Value : DBNull.Value);
            command.Parameters.AddWithValue("$studentName", input.StudentName.Trim());
            command.Parameters.AddWithValue("$amountDue", input.AmountDue);
            command.Parameters.AddWithValue("$dueDate", input.DueDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));

            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public bool CollectInstallmentPayment(CollectInstallmentPaymentInput input, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (input.PaymentAmount <= 0m)
            {
                errorMessage = "مبلغ التحصيل يجب أن يكون أكبر من صفر.";
                return false;
            }

            using SqliteConnection connection = new(_connectionString);
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();

            try
            {
                TuitionInstallment? installment = GetInstallmentById(connection, transaction, input.InstallmentId);
                if (installment is null)
                {
                    errorMessage = "القسط المحدد غير موجود.";
                    transaction.Rollback();
                    return false;
                }

                if (installment.RemainingAmount <= 0m)
                {
                    errorMessage = "هذا القسط مسدد بالكامل.";
                    transaction.Rollback();
                    return false;
                }

                if (input.PaymentAmount > installment.RemainingAmount)
                {
                    errorMessage = "مبلغ التحصيل أكبر من المبلغ المتبقي.";
                    transaction.Rollback();
                    return false;
                }

                using (SqliteCommand updateCommand = connection.CreateCommand())
                {
                    updateCommand.Transaction = transaction;
                    updateCommand.CommandText =
                        """
                        UPDATE tuition_installments
                        SET amount_paid = amount_paid + $paymentAmount,
                            last_payment_date = $paymentDate
                        WHERE id = $id;
                        """;
                    updateCommand.Parameters.AddWithValue("$paymentAmount", input.PaymentAmount);
                    updateCommand.Parameters.AddWithValue("$paymentDate", input.PaymentDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    updateCommand.Parameters.AddWithValue("$id", input.InstallmentId);
                    updateCommand.ExecuteNonQuery();
                }

                string voucherNumber = GenerateYearlyReferenceNumber(connection, "vouchers", "voucher_number", "VCH", transaction);

                using (SqliteCommand voucherCommand = connection.CreateCommand())
                {
                    voucherCommand.Transaction = transaction;
                    voucherCommand.CommandText =
                        """
                        INSERT INTO vouchers (voucher_number, voucher_type, related_installment_id, party_name, description, amount, voucher_date, created_at)
                        VALUES ($voucherNumber, 'قبض', $relatedInstallmentId, $partyName, $description, $amount, $voucherDate, $createdAt);
                        """;
                    voucherCommand.Parameters.AddWithValue("$voucherNumber", voucherNumber);
                    voucherCommand.Parameters.AddWithValue("$relatedInstallmentId", installment.Id);
                    voucherCommand.Parameters.AddWithValue("$partyName", installment.StudentName);
                    voucherCommand.Parameters.AddWithValue("$description", $"تحصيل القسط {installment.InstallmentNumber}");
                    voucherCommand.Parameters.AddWithValue("$amount", input.PaymentAmount);
                    voucherCommand.Parameters.AddWithValue("$voucherDate", input.PaymentDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    voucherCommand.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
                    voucherCommand.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                errorMessage = $"تعذر تحصيل القسط: {ex.Message}";
                return false;
            }
        }

        public IReadOnlyList<Voucher> GetVouchers()
        {
            List<Voucher> vouchers = new();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, voucher_number, voucher_type, related_installment_id, party_name, description, amount, voucher_date, created_at
                FROM vouchers
                ORDER BY id DESC;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                vouchers.Add(new Voucher(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    ReadDecimal(reader, 6),
                    ParseDate(reader.GetString(7)),
                    ParseDate(reader.GetString(8))));
            }

            return vouchers;
        }

        public int AddVoucher(NewVoucherInput input)
        {
            string voucherType = input.VoucherType.Trim();
            if (voucherType != "قبض" && voucherType != "صرف")
            {
                throw new InvalidOperationException("نوع السند يجب أن يكون قبض أو صرف.");
            }

            if (input.Amount <= 0m)
            {
                throw new InvalidOperationException("مبلغ السند يجب أن يكون أكبر من صفر.");
            }

            if (string.IsNullOrWhiteSpace(input.PartyName))
            {
                throw new InvalidOperationException("الجهة أو الشخص مطلوب.");
            }

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            string voucherNumber = GenerateYearlyReferenceNumber(connection, "vouchers", "voucher_number", "VCH");

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO vouchers (voucher_number, voucher_type, related_installment_id, party_name, description, amount, voucher_date, created_at)
                VALUES ($voucherNumber, $voucherType, $relatedInstallmentId, $partyName, $description, $amount, $voucherDate, $createdAt);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$voucherNumber", voucherNumber);
            command.Parameters.AddWithValue("$voucherType", voucherType);
            command.Parameters.AddWithValue("$relatedInstallmentId", input.RelatedInstallmentId.HasValue ? input.RelatedInstallmentId.Value : DBNull.Value);
            command.Parameters.AddWithValue("$partyName", input.PartyName.Trim());
            command.Parameters.AddWithValue("$description", string.IsNullOrWhiteSpace(input.Description) ? "-" : input.Description.Trim());
            command.Parameters.AddWithValue("$amount", input.Amount);
            command.Parameters.AddWithValue("$voucherDate", input.VoucherDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));

            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public IReadOnlyList<PayrollEntry> GetPayrollEntries()
        {
            List<PayrollEntry> entries = new();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, payroll_number, employee_id, employee_number, employee_name, job_title,
                       payroll_month, basic_salary, allowances, deductions, net_salary, calculated_on, created_at
                FROM payroll_entries
                ORDER BY payroll_month DESC, id DESC;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                entries.Add(new PayrollEntry(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    ParseDate(reader.GetString(6)),
                    ReadDecimal(reader, 7),
                    ReadDecimal(reader, 8),
                    ReadDecimal(reader, 9),
                    ReadDecimal(reader, 10),
                    ParseDate(reader.GetString(11)),
                    ParseDate(reader.GetString(12))));
            }

            return entries;
        }

        public int CalculatePayroll(DateTime payrollMonth, decimal allowancePercent, decimal deductionPercent)
        {
            if (allowancePercent < 0m || allowancePercent > 100m)
            {
                throw new InvalidOperationException("نسبة البدلات يجب أن تكون بين 0 و 100.");
            }

            if (deductionPercent < 0m || deductionPercent > 100m)
            {
                throw new InvalidOperationException("نسبة الاستقطاعات يجب أن تكون بين 0 و 100.");
            }

            DateTime monthStart = new DateTime(payrollMonth.Year, payrollMonth.Month, 1);
            string monthText = monthStart.ToString("yyyy-MM-01", CultureInfo.InvariantCulture);

            using SqliteConnection connection = new(_connectionString);
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();

            using (SqliteCommand deleteCommand = connection.CreateCommand())
            {
                deleteCommand.Transaction = transaction;
                deleteCommand.CommandText = "DELETE FROM payroll_entries WHERE payroll_month = $payrollMonth;";
                deleteCommand.Parameters.AddWithValue("$payrollMonth", monthText);
                deleteCommand.ExecuteNonQuery();
            }

            List<(int Id, string EmployeeNumber, string FullName, string JobTitle, decimal BaseSalary)> employees = new();
            using (SqliteCommand employeesCommand = connection.CreateCommand())
            {
                employeesCommand.Transaction = transaction;
                employeesCommand.CommandText =
                    """
                    SELECT id, employee_number, full_name, job_title, base_salary
                    FROM employees
                    WHERE status <> 'منقطع'
                    ORDER BY id;
                    """;

                using SqliteDataReader reader = employeesCommand.ExecuteReader();
                while (reader.Read())
                {
                    employees.Add((
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        ReadDecimal(reader, 4)));
                }
            }

            int sequence = 1;
            foreach ((int Id, string EmployeeNumber, string FullName, string JobTitle, decimal BaseSalary) employee in employees)
            {
                decimal allowances = decimal.Round(employee.BaseSalary * allowancePercent / 100m, 2);
                decimal deductions = decimal.Round(employee.BaseSalary * deductionPercent / 100m, 2);
                decimal netSalary = employee.BaseSalary + allowances - deductions;

                using SqliteCommand insertCommand = connection.CreateCommand();
                insertCommand.Transaction = transaction;
                insertCommand.CommandText =
                    """
                    INSERT INTO payroll_entries (payroll_number, employee_id, employee_number, employee_name, job_title, payroll_month, basic_salary, allowances, deductions, net_salary, calculated_on, created_at)
                    VALUES ($payrollNumber, $employeeId, $employeeNumber, $employeeName, $jobTitle, $payrollMonth, $basicSalary, $allowances, $deductions, $netSalary, $calculatedOn, $createdAt);
                    """;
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

        public IReadOnlyList<Employee> GetEmployees()
        {
            List<Employee> employees = new();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, employee_number, full_name, job_title, join_date, status, base_salary, created_at
                FROM employees
                ORDER BY id DESC;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                employees.Add(new Employee(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    ParseDate(reader.GetString(4)),
                    reader.GetString(5),
                    ReadDecimal(reader, 6),
                    ParseDate(reader.GetString(7))));
            }

            return employees;
        }

        public int AddEmployee(NewEmployeeInput input)
        {
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            string employeeNumber = GenerateNextCode(connection, "employees", "employee_number", 100);

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO employees (employee_number, full_name, job_title, join_date, status, base_salary, created_at)
                VALUES ($employeeNumber, $fullName, $jobTitle, $joinDate, $status, $baseSalary, $createdAt);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$employeeNumber", employeeNumber);
            command.Parameters.AddWithValue("$fullName", input.FullName.Trim());
            command.Parameters.AddWithValue("$jobTitle", input.JobTitle.Trim());
            command.Parameters.AddWithValue("$joinDate", input.JoinDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$status", input.Status.Trim());
            command.Parameters.AddWithValue("$baseSalary", input.BaseSalary);
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));

            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public IReadOnlyList<EmployeeAttendance> GetEmployeeAttendanceByDate(DateTime date)
        {
            List<EmployeeAttendance> attendanceRecords = new();
            string dateText = date.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT ea.id,
                       ea.employee_id,
                       e.employee_number,
                       e.full_name,
                       e.job_title,
                       ea.attendance_date,
                       ea.status,
                       IFNULL(ea.notes, ''),
                       ea.recorded_at
                FROM employee_attendance ea
                INNER JOIN employees e ON e.id = ea.employee_id
                WHERE ea.attendance_date = $attendanceDate
                ORDER BY e.full_name;
                """;
            command.Parameters.AddWithValue("$attendanceDate", dateText);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                attendanceRecords.Add(new EmployeeAttendance(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    ParseDate(reader.GetString(5)),
                    reader.GetString(6),
                    reader.GetString(7),
                    ParseDate(reader.GetString(8))));
            }

            return attendanceRecords;
        }

        public IReadOnlyList<EmployeeAttendance> GetEmployeeAttendanceHistory(int maxRows = 500)
        {
            List<EmployeeAttendance> attendanceRecords = new();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT ea.id,
                       ea.employee_id,
                       e.employee_number,
                       e.full_name,
                       e.job_title,
                       ea.attendance_date,
                       ea.status,
                       IFNULL(ea.notes, ''),
                       ea.recorded_at
                FROM employee_attendance ea
                INNER JOIN employees e ON e.id = ea.employee_id
                ORDER BY ea.attendance_date DESC, e.full_name
                LIMIT $maxRows;
                """;
            command.Parameters.AddWithValue("$maxRows", Math.Max(1, maxRows));

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                attendanceRecords.Add(new EmployeeAttendance(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    ParseDate(reader.GetString(5)),
                    reader.GetString(6),
                    reader.GetString(7),
                    ParseDate(reader.GetString(8))));
            }

            return attendanceRecords;
        }

        public void SaveEmployeeDailyAttendance(
            DateTime date,
            IReadOnlyDictionary<int, string> statusByEmployeeId,
            IReadOnlyDictionary<int, string>? notesByEmployeeId = null)
        {
            string attendanceDate = date.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            using SqliteConnection connection = new(_connectionString);
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();

            foreach (KeyValuePair<int, string> entry in statusByEmployeeId)
            {
                string status = NormalizeEmployeeAttendanceStatus(entry.Value);
                string notes = string.Empty;
                if (notesByEmployeeId != null && notesByEmployeeId.TryGetValue(entry.Key, out string? noteValue) && !string.IsNullOrWhiteSpace(noteValue))
                {
                    notes = noteValue.Trim();
                }

                using SqliteCommand command = connection.CreateCommand();
                command.Transaction = transaction;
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

                ApplyStatusByAttendance(connection, transaction, entry.Key, date.Date, status);
            }

            transaction.Commit();
        }

        public int AddEmployeeLeave(NewEmployeeLeaveInput input)
        {
            if (input.EndDate.Date < input.StartDate.Date)
            {
                throw new ArgumentException("تاريخ النهاية يجب أن يكون بعد تاريخ البداية");
            }

            string leaveType = string.IsNullOrWhiteSpace(input.LeaveType) ? "إجازة اعتيادية" : input.LeaveType.Trim();
            string approvalStatus = NormalizeApprovalStatus(input.ApprovalStatus);
            string notes = string.IsNullOrWhiteSpace(input.Notes) ? string.Empty : input.Notes.Trim();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();

            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                """
                INSERT INTO employee_leaves (employee_id, leave_type, start_date, end_date, approval_status, notes, created_at)
                VALUES ($employeeId, $leaveType, $startDate, $endDate, $approvalStatus, $notes, $createdAt);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$employeeId", input.EmployeeId);
            command.Parameters.AddWithValue("$leaveType", leaveType);
            command.Parameters.AddWithValue("$startDate", input.StartDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$endDate", input.EndDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$approvalStatus", approvalStatus);
            command.Parameters.AddWithValue("$notes", notes);
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));

            int leaveId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);

            if (approvalStatus == "معتمدة")
            {
                DateTime today = DateTime.Today;
                if (today >= input.StartDate.Date && today <= input.EndDate.Date)
                {
                    UpdateEmployeeStatus(connection, transaction, input.EmployeeId, "إجازة");
                }
            }

            transaction.Commit();
            return leaveId;
        }

        public IReadOnlyList<EmployeeLeave> GetEmployeeLeaves()
        {
            List<EmployeeLeave> leaves = new();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT el.id,
                       el.employee_id,
                       e.employee_number,
                       e.full_name,
                       el.leave_type,
                       el.start_date,
                       el.end_date,
                       el.approval_status,
                       IFNULL(el.notes, ''),
                       el.created_at
                FROM employee_leaves el
                INNER JOIN employees e ON e.id = el.employee_id
                ORDER BY el.start_date DESC, el.id DESC;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                leaves.Add(new EmployeeLeave(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    ParseDate(reader.GetString(5)),
                    ParseDate(reader.GetString(6)),
                    reader.GetString(7),
                    reader.GetString(8),
                    ParseDate(reader.GetString(9))));
            }

            return leaves;
        }

        public int GetEmployeesOnLeaveCount(DateTime date)
        {
            string dateText = date.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT COUNT(DISTINCT employee_id)
                FROM employee_leaves
                WHERE approval_status = 'معتمدة'
                  AND start_date <= $dateValue
                  AND end_date >= $dateValue;
                """;
            command.Parameters.AddWithValue("$dateValue", dateText);
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public IReadOnlySet<string> GetReadNotificationKeys()
        {
            lock (NotificationStateSyncRoot)
            {
                HashSet<string> keys = new(StringComparer.Ordinal);

                if (!File.Exists(AppPaths.NotificationsStateFilePath))
                {
                    return keys;
                }

                foreach (string line in File.ReadAllLines(AppPaths.NotificationsStateFilePath))
                {
                    string key = line.Trim();
                    if (!string.IsNullOrWhiteSpace(key))
                    {
                        keys.Add(key);
                    }
                }

                return keys;
            }
        }

        public void MarkNotificationsAsRead(IEnumerable<string> keys)
        {
            lock (NotificationStateSyncRoot)
            {
                Directory.CreateDirectory(AppPaths.DataDirectory);

                HashSet<string> existingKeys = File.Exists(AppPaths.NotificationsStateFilePath)
                    ? File.ReadAllLines(AppPaths.NotificationsStateFilePath)
                        .Select(line => line.Trim())
                        .Where(line => !string.IsNullOrWhiteSpace(line))
                        .ToHashSet(StringComparer.Ordinal)
                    : new HashSet<string>(StringComparer.Ordinal);

                foreach (string? key in keys)
                {
                    if (!string.IsNullOrWhiteSpace(key))
                    {
                        existingKeys.Add(key.Trim());
                    }
                }

                File.WriteAllLines(
                    AppPaths.NotificationsStateFilePath,
                    existingKeys.OrderBy(line => line, StringComparer.Ordinal));
            }
        }

        public IReadOnlyList<Student> GetStudents()
        {
            List<Student> students = new();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, registration_number, full_name, level, class_name, guardian, phone,
                       IFNULL(admission_status, 'مقبول'),
                       IFNULL(enrollment_date, created_at),
                       IFNULL(notes, ''),
                       created_at
                FROM students
                ORDER BY id DESC;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                students.Add(new Student(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    reader.GetString(6),
                    reader.GetString(7),
                    ParseDate(reader.GetString(8)),
                    reader.GetString(9),
                    ParseDate(reader.GetString(10))));
            }

            return students;
        }

        public Student? GetStudentById(int studentId)
        {
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, registration_number, full_name, level, class_name, guardian, phone,
                       IFNULL(admission_status, 'مقبول'),
                       IFNULL(enrollment_date, created_at),
                       IFNULL(notes, ''),
                       created_at
                FROM students
                WHERE id = $id
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$id", studentId);

            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new Student(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetString(6),
                reader.GetString(7),
                ParseDate(reader.GetString(8)),
                reader.GetString(9),
                ParseDate(reader.GetString(10)));
        }

        public IReadOnlyList<StudentLookupItem> GetStudentsLookup()
        {
            List<StudentLookupItem> students = new();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, full_name
                FROM students
                ORDER BY full_name;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                students.Add(new StudentLookupItem(reader.GetInt32(0), reader.GetString(1)));
            }

            return students;
        }

        public int AddStudent(NewStudentInput input)
        {
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            string registrationNumber = GenerateNextCode(connection, "students", "registration_number", 1001);
            DateTime enrollmentDate = (input.EnrollmentDate ?? DateTime.Today).Date;
            string admissionStatus = string.IsNullOrWhiteSpace(input.AdmissionStatus) ? "مقبول" : input.AdmissionStatus.Trim();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO students (registration_number, full_name, level, class_name, guardian, phone, admission_status, enrollment_date, notes, created_at)
                VALUES ($registrationNumber, $fullName, $level, $className, $guardian, $phone, $admissionStatus, $enrollmentDate, $notes, $createdAt);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$registrationNumber", registrationNumber);
            command.Parameters.AddWithValue("$fullName", input.FullName.Trim());
            command.Parameters.AddWithValue("$level", input.Level.Trim());
            command.Parameters.AddWithValue("$className", input.ClassName.Trim());
            command.Parameters.AddWithValue("$guardian", input.Guardian.Trim());
            command.Parameters.AddWithValue("$phone", input.Phone.Trim());
            command.Parameters.AddWithValue("$admissionStatus", admissionStatus);
            command.Parameters.AddWithValue("$enrollmentDate", enrollmentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$notes", string.IsNullOrWhiteSpace(input.Notes) ? string.Empty : input.Notes.Trim());
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));

            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public bool UpdateStudent(UpdateStudentInput input)
        {
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                UPDATE students
                SET full_name = $fullName,
                    level = $level,
                    class_name = $className,
                    guardian = $guardian,
                    phone = $phone,
                    admission_status = $admissionStatus,
                    enrollment_date = $enrollmentDate,
                    notes = $notes
                WHERE id = $id;
                """;
            command.Parameters.AddWithValue("$id", input.StudentId);
            command.Parameters.AddWithValue("$fullName", input.FullName.Trim());
            command.Parameters.AddWithValue("$level", input.Level.Trim());
            command.Parameters.AddWithValue("$className", input.ClassName.Trim());
            command.Parameters.AddWithValue("$guardian", input.Guardian.Trim());
            command.Parameters.AddWithValue("$phone", input.Phone.Trim());
            command.Parameters.AddWithValue("$admissionStatus", string.IsNullOrWhiteSpace(input.AdmissionStatus) ? "مقبول" : input.AdmissionStatus.Trim());
            command.Parameters.AddWithValue("$enrollmentDate", input.EnrollmentDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$notes", string.IsNullOrWhiteSpace(input.Notes) ? string.Empty : input.Notes.Trim());

            return command.ExecuteNonQuery() > 0;
        }

        public IReadOnlyList<StudentDocument> GetStudentDocuments(int studentId)
        {
            List<StudentDocument> documents = new();

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, student_id, document_title, file_path, added_at
                FROM student_documents
                WHERE student_id = $studentId
                ORDER BY id DESC;
                """;
            command.Parameters.AddWithValue("$studentId", studentId);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                documents.Add(new StudentDocument(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    ParseDate(reader.GetString(4))));
            }

            return documents;
        }

        public IReadOnlyDictionary<int, int> GetStudentDocumentCounts(IEnumerable<int> studentIds)
        {
            Dictionary<int, int> counts = new();
            List<int> ids = studentIds
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (ids.Count == 0)
            {
                return counts;
            }

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            List<string> parameterNames = new(ids.Count);
            for (int i = 0; i < ids.Count; i++)
            {
                string parameterName = $"$id{i}";
                parameterNames.Add(parameterName);
                command.Parameters.AddWithValue(parameterName, ids[i]);
            }

            command.CommandText =
                $"""
                SELECT student_id, COUNT(*)
                FROM student_documents
                WHERE student_id IN ({string.Join(", ", parameterNames)})
                GROUP BY student_id;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                counts[reader.GetInt32(0)] = reader.GetInt32(1);
            }

            return counts;
        }

        public int AddStudentDocument(NewStudentDocumentInput input)
        {
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO student_documents (student_id, document_title, file_path, added_at)
                VALUES ($studentId, $documentTitle, $filePath, $addedAt);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$studentId", input.StudentId);
            command.Parameters.AddWithValue("$documentTitle", input.DocumentTitle.Trim());
            command.Parameters.AddWithValue("$filePath", input.FilePath.Trim());
            command.Parameters.AddWithValue("$addedAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));

            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public bool DeleteStudentDocument(int documentId)
        {
            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM student_documents WHERE id = $id;";
            command.Parameters.AddWithValue("$id", documentId);
            return command.ExecuteNonQuery() > 0;
        }

        public IReadOnlyList<StudentAttendance> GetAttendanceByDate(DateTime date)
        {
            List<StudentAttendance> attendance = new();
            string dateText = date.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            using SqliteConnection connection = new(_connectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id, student_id, attendance_date, is_present, recorded_at
                FROM student_attendance
                WHERE attendance_date = $attendanceDate;
                """;
            command.Parameters.AddWithValue("$attendanceDate", dateText);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                attendance.Add(new StudentAttendance(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    ParseDate(reader.GetString(2)),
                    reader.GetInt32(3) == 1,
                    ParseDate(reader.GetString(4))));
            }

            return attendance;
        }

        public void SaveDailyAttendance(DateTime date, IReadOnlyDictionary<int, bool> attendanceByStudentId)
        {
            string attendanceDate = date.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            using SqliteConnection connection = new(_connectionString);
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();

            foreach (KeyValuePair<int, bool> entry in attendanceByStudentId)
            {
                using SqliteCommand command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText =
                    """
                    INSERT INTO student_attendance (student_id, attendance_date, is_present, recorded_at)
                    VALUES ($studentId, $attendanceDate, $isPresent, $recordedAt)
                    ON CONFLICT(student_id, attendance_date)
                    DO UPDATE SET
                        is_present = excluded.is_present,
                        recorded_at = excluded.recorded_at;
                    """;
                command.Parameters.AddWithValue("$studentId", entry.Key);
                command.Parameters.AddWithValue("$attendanceDate", attendanceDate);
                command.Parameters.AddWithValue("$isPresent", entry.Value ? 1 : 0);
                command.Parameters.AddWithValue("$recordedAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }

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
                command.CommandText =
                    """
                    SELECT id, level, class_name, IFNULL(admission_status, 'مقبول')
                    FROM students;
                    """;

                using SqliteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    students.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
                }
            }

            foreach ((int id, string level, string className, string admissionStatus) in students)
            {
                if (!string.Equals(admissionStatus, "مقبول", StringComparison.Ordinal))
                {
                    continue;
                }

                if (!TryPromote(level, className, out string nextLevel, out string nextClass, out bool graduated))
                {
                    continue;
                }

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
                command.Parameters.AddWithValue("$status", graduated ? "متخرج" : "مقبول");
                command.Parameters.AddWithValue("$id", id);
                command.ExecuteNonQuery();

                promotedCount++;
            }

            transaction.Commit();
            return promotedCount;
        }

        private static TuitionInstallment? GetInstallmentById(SqliteConnection connection, SqliteTransaction transaction, int installmentId)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                """
                SELECT id, installment_number, student_id, student_name, amount_due, amount_paid, due_date, last_payment_date, created_at
                FROM tuition_installments
                WHERE id = $id
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$id", installmentId);

            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new TuitionInstallment(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetInt32(2),
                reader.GetString(3),
                ReadDecimal(reader, 4),
                ReadDecimal(reader, 5),
                ParseDate(reader.GetString(6)),
                reader.IsDBNull(7) ? null : ParseDate(reader.GetString(7)),
                ParseDate(reader.GetString(8)));
        }

        private static int? ResolveStudentIdByName(SqliteConnection connection, string studentName)
        {
            if (string.IsNullOrWhiteSpace(studentName))
            {
                return null;
            }

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT id
                FROM students
                WHERE full_name = $fullName
                ORDER BY id DESC
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$fullName", studentName.Trim());

            object? value = command.ExecuteScalar();
            if (value is null)
            {
                return null;
            }

            return Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }

        private static string NormalizeEmployeeAttendanceStatus(string status)
        {
            string value = string.IsNullOrWhiteSpace(status) ? string.Empty : status.Trim();
            return value switch
            {
                "غياب" => "غياب",
                "إجازة" => "إجازة",
                "تأخر" => "تأخر",
                _ => "حاضر"
            };
        }

        private static string NormalizeApprovalStatus(string status)
        {
            string value = string.IsNullOrWhiteSpace(status) ? string.Empty : status.Trim();
            return value switch
            {
                "معتمدة" => "معتمدة",
                "مرفوضة" => "مرفوضة",
                _ => "قيد المراجعة"
            };
        }

        private static void ApplyStatusByAttendance(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int employeeId,
            DateTime attendanceDate,
            string status)
        {
            if (status == "إجازة")
            {
                UpdateEmployeeStatus(connection, transaction, employeeId, "إجازة");
                return;
            }

            if (status == "حاضر" || status == "غياب" || status == "تأخر")
            {
                if (!IsEmployeeOnApprovedLeave(connection, transaction, employeeId, attendanceDate))
                {
                    UpdateEmployeeStatus(connection, transaction, employeeId, "على رأس العمل");
                }
            }
        }

        private static bool IsEmployeeOnApprovedLeave(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int employeeId,
            DateTime date)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                """
                SELECT EXISTS(
                    SELECT 1
                    FROM employee_leaves
                    WHERE employee_id = $employeeId
                      AND approval_status = 'معتمدة'
                      AND start_date <= $dateValue
                      AND end_date >= $dateValue
                    LIMIT 1
                );
                """;
            command.Parameters.AddWithValue("$employeeId", employeeId);
            command.Parameters.AddWithValue("$dateValue", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) == 1;
        }

        private static void UpdateEmployeeStatus(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int employeeId,
            string status)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                """
                UPDATE employees
                SET status = $status
                WHERE id = $employeeId;
                """;
            command.Parameters.AddWithValue("$status", status);
            command.Parameters.AddWithValue("$employeeId", employeeId);
            command.ExecuteNonQuery();
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * ----------------------------------------------------------
 * 1. الهدف: المحرك الرئيسي والعملي (CRUD Engine) للجانب الإداري والمالي للنظام.
 * 2. العمليات الرئيسية (CRUD Operations):
 *    - الطلاب: جلب بيانات الطلاب (GetStudents)، الإضافة (AddStudent)، وتعديل البيانات وحفظ غياب الطلاب.
 *    - الموظفين: حفظ سجلات الموظفين، تحصيل دوامهم (SaveEmployeeDailyAttendance) بناءً على الإجازات والغياب للتأثير على حالاتهم بشكل آلي.
 *    - مسيرات الرواتب: دالة CalculatePayroll المعقدة التي تحتسب خصميات وبدلات الرواتب.
 *    - النظام المالي: حفظ الفواتير، السندات الدائنة والمدينة، وتسديد الأقساط (CollectInstallmentPayment) وتعديل حالة القسط بشكل مباشر إلى "مسدد".
 * ==========================================================
 */

