using System;
using System.IO;
using Microsoft.Data.Sqlite;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Data
{
    /// <summary>
    /// كلاس ثابت (Static Class) مسؤول عن إدارة دورة حياة قاعدة البيانات المحلية.
    /// وظيفته الأساسية التأكد من وجود ملف قاعدة البيانات، إنشاء الجداول إذا لم تكن موجودة،
    /// ونقل البيانات من النسخ القديمة للنظام إن وجدت.
    /// </summary>
    public static class LocalDatabase
    {
        /// <summary>
        /// نص الاتصال بقاعدة البيانات.
        /// يحتوي على مسار الملف، تفعيل وضع القراءة والكتابة والإنشاء، وتفعيل المفاتيح الأجنبية.
        /// </summary>
        public static string ConnectionString =>
            $"Data Source={AppPaths.DatabaseFilePath};Mode=ReadWriteCreate;Foreign Keys=True";

        /// <summary>
        /// نقطة البداية (Entry Point) لتهيئة قاعدة البيانات. يتم استدعاؤها عادة عند بدء تشغيل البرنامج.
        /// </summary>
        public static void Initialize()
        {
            // 1. التأكد من وجود المجلد الذي سيحفظ فيه ملف قاعدة البيانات
            Directory.CreateDirectory(AppPaths.DataDirectory);

            // 2. التحقق مما إذا كانت هذه هي المرة الأولى لتشغيل النظام (الملف غير موجود بعد)
            bool isNewDatabase = !File.Exists(AppPaths.DatabaseFilePath);

            // 3. فتح الاتصال (سيتم إنشاء الملف تلقائياً بفضل Mode=ReadWriteCreate)
            using SqliteConnection connection = new(ConnectionString);
            connection.Open();

            // 4. تفعيل قيود المفاتيح الأجنبية برمجياً (لضمان سلامة البيانات)
            EnableForeignKeys(connection);
            
            // 5. بناء هيكل الجداول (Schema)
            EnsureSimplifiedSchema(connection);

            // 6. إذا كانت القاعدة جديدة كلياً، ويوجد ملف قاعدة بيانات لإصدار قديم، قم بسحب البيانات منه
            if (isNewDatabase && File.Exists(AppPaths.LegacyDatabaseFilePath))
            {
                ImportLegacyData(connection);
            }
        }

        /// <summary>
        /// يُفعّل المفاتيح الأجنبية (Foreign Keys) في SQLite.
        /// (ملاحظة: في SQLite يجب تفعيلها صراحة في كل مرة نفتح فيها الاتصال عبر أمر PRAGMA).
        /// </summary>
        private static void EnableForeignKeys(SqliteConnection connection)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// يقوم بإنشاء جميع جداول النظام الأساسية والفهارس (Indexes) إذا لم تكن موجودة.
        /// نستخدم (IF NOT EXISTS) لمنع مسح البيانات القديمة عند تشغيل البرنامج مرة أخرى.
        /// </summary>
        private static void EnsureSimplifiedSchema(SqliteConnection connection)
        {
            using SqliteCommand command = connection.CreateCommand();
            
            // سكريبت شامل لإنشاء الجداول. لاحظ استخدام ON DELETE CASCADE لحذف السجلات المرتبطة تلقائياً
            // واستخدام ON DELETE SET NULL للحفاظ على السجلات المالية حتى لو تم حذف الطالب.
            command.CommandText =
                """
                CREATE TABLE IF NOT EXISTS students (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    registration_number TEXT NOT NULL UNIQUE,
                    full_name TEXT NOT NULL,
                    level TEXT NOT NULL,
                    class_name TEXT NOT NULL,
                    guardian TEXT NOT NULL,
                    phone TEXT NOT NULL,
                    admission_status TEXT NOT NULL DEFAULT 'مقبول',
                    enrollment_date TEXT NOT NULL,
                    notes TEXT NOT NULL DEFAULT '',
                    created_at TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS student_documents (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    student_id INTEGER NOT NULL,
                    document_title TEXT NOT NULL,
                    file_path TEXT NOT NULL,
                    added_at TEXT NOT NULL,
                    FOREIGN KEY(student_id) REFERENCES students(id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS student_attendance (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    student_id INTEGER NOT NULL,
                    attendance_date TEXT NOT NULL,
                    is_present INTEGER NOT NULL,
                    recorded_at TEXT NOT NULL,
                    UNIQUE(student_id, attendance_date),
                    FOREIGN KEY(student_id) REFERENCES students(id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS employees (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    employee_number TEXT NOT NULL UNIQUE,
                    full_name TEXT NOT NULL,
                    job_title TEXT NOT NULL,
                    join_date TEXT NOT NULL,
                    status TEXT NOT NULL,
                    base_salary REAL NOT NULL DEFAULT 5500,
                    created_at TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS employee_attendance (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    employee_id INTEGER NOT NULL,
                    attendance_date TEXT NOT NULL,
                    status TEXT NOT NULL,
                    notes TEXT NOT NULL DEFAULT '',
                    recorded_at TEXT NOT NULL,
                    UNIQUE(employee_id, attendance_date),
                    FOREIGN KEY(employee_id) REFERENCES employees(id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS employee_leaves (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    employee_id INTEGER NOT NULL,
                    leave_type TEXT NOT NULL,
                    start_date TEXT NOT NULL,
                    end_date TEXT NOT NULL,
                    approval_status TEXT NOT NULL,
                    notes TEXT NOT NULL DEFAULT '',
                    created_at TEXT NOT NULL,
                    FOREIGN KEY(employee_id) REFERENCES employees(id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS invoices (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    invoice_number TEXT NOT NULL UNIQUE,
                    student_id INTEGER NULL,
                    student_name TEXT NOT NULL,
                    amount REAL NOT NULL,
                    invoice_date TEXT NOT NULL,
                    status TEXT NOT NULL,
                    created_at TEXT NOT NULL,
                    FOREIGN KEY(student_id) REFERENCES students(id) ON DELETE SET NULL
                );

                CREATE TABLE IF NOT EXISTS tuition_installments (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    installment_number TEXT NOT NULL UNIQUE,
                    student_id INTEGER NULL,
                    student_name TEXT NOT NULL,
                    amount_due REAL NOT NULL,
                    amount_paid REAL NOT NULL DEFAULT 0,
                    due_date TEXT NOT NULL,
                    last_payment_date TEXT NULL,
                    created_at TEXT NOT NULL,
                    FOREIGN KEY(student_id) REFERENCES students(id) ON DELETE SET NULL
                );

                CREATE TABLE IF NOT EXISTS vouchers (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    voucher_number TEXT NOT NULL UNIQUE,
                    voucher_type TEXT NOT NULL,
                    related_installment_id INTEGER NULL,
                    party_name TEXT NOT NULL,
                    description TEXT NOT NULL,
                    amount REAL NOT NULL,
                    voucher_date TEXT NOT NULL,
                    created_at TEXT NOT NULL,
                    FOREIGN KEY(related_installment_id) REFERENCES tuition_installments(id) ON DELETE SET NULL
                );

                CREATE TABLE IF NOT EXISTS payroll_entries (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    payroll_number TEXT NOT NULL UNIQUE,
                    employee_id INTEGER NULL,
                    employee_number TEXT NOT NULL,
                    employee_name TEXT NOT NULL,
                    job_title TEXT NOT NULL,
                    payroll_month TEXT NOT NULL,
                    basic_salary REAL NOT NULL,
                    allowances REAL NOT NULL,
                    deductions REAL NOT NULL,
                    net_salary REAL NOT NULL,
                    calculated_on TEXT NOT NULL,
                    created_at TEXT NOT NULL,
                    FOREIGN KEY(employee_id) REFERENCES employees(id) ON DELETE SET NULL
                );

                CREATE TABLE IF NOT EXISTS academic_exam_setups (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    class_name TEXT NOT NULL,
                    subject_name TEXT NOT NULL,
                    exam_type TEXT NOT NULL,
                    max_score REAL NOT NULL,
                    exam_date TEXT NOT NULL,
                    UNIQUE(class_name, subject_name, exam_type)
                );

                CREATE TABLE IF NOT EXISTS academic_grade_records (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    student_id INTEGER NOT NULL,
                    class_name TEXT NOT NULL,
                    subject_name TEXT NOT NULL,
                    coursework_score REAL NOT NULL,
                    midterm_score REAL NOT NULL,
                    final_score REAL NOT NULL,
                    coursework_max_score REAL NOT NULL,
                    midterm_max_score REAL NOT NULL,
                    final_max_score REAL NOT NULL,
                    updated_at TEXT NOT NULL,
                    UNIQUE(student_id, class_name, subject_name),
                    FOREIGN KEY(student_id) REFERENCES students(id) ON DELETE CASCADE
                );

                -- إنشاء الفهارس (Indexes) لتسريع عمليات البحث والفلترة في الجداول الكبيرة
                CREATE INDEX IF NOT EXISTS idx_students_full_name ON students(full_name);
                CREATE INDEX IF NOT EXISTS idx_students_class_name ON students(class_name);
                CREATE INDEX IF NOT EXISTS idx_student_documents_student_id ON student_documents(student_id);
                CREATE INDEX IF NOT EXISTS idx_student_attendance_date ON student_attendance(attendance_date);
                CREATE INDEX IF NOT EXISTS idx_employee_attendance_date ON employee_attendance(attendance_date);
                CREATE INDEX IF NOT EXISTS idx_employee_leaves_employee_date ON employee_leaves(employee_id, start_date, end_date);
                CREATE INDEX IF NOT EXISTS idx_invoices_status_date ON invoices(status, invoice_date);
                CREATE INDEX IF NOT EXISTS idx_tuition_installments_due_date ON tuition_installments(due_date);
                CREATE INDEX IF NOT EXISTS idx_payroll_entries_month ON payroll_entries(payroll_month);
                CREATE INDEX IF NOT EXISTS idx_academic_grade_records_student ON academic_grade_records(student_id);
                """;
            command.ExecuteNonQuery();
        }

        // =================================================================================
        // قسم التهجير (Migration) - استيراد البيانات من النسخة القديمة إن وجدت
        // =================================================================================

        /// <summary>
        /// يقوم بربط قاعدة البيانات القديمة وسحب كل الجداول منها لتحديث البرنامج بدون فقدان بيانات المستخدم.
        /// </summary>
        private static void ImportLegacyData(SqliteConnection connection)
        {
            try
            {
                // 1. استخدام أمر ATTACH لربط القاعدة القديمة مؤقتاً بالاتصال الحالي وتسميتها 'legacy'
                using SqliteCommand attachCommand = connection.CreateCommand();
                attachCommand.CommandText = "ATTACH DATABASE $legacyPath AS legacy;";
                attachCommand.Parameters.AddWithValue("$legacyPath", AppPaths.LegacyDatabaseFilePath);
                attachCommand.ExecuteNonQuery();

                try
                {
                    // 2. استخدام Transaction (المعاملات): لضمان نقل كل الجداول بنجاح، أو التراجع عن النقل بالكامل في حال حدوث أي خطأ
                    using SqliteTransaction transaction = connection.BeginTransaction();

                    // استدعاء دوال النسخ لكل جدول
                    CopyStudents(connection, transaction);
                    CopyWholeTableIfExists(connection, transaction, "student_documents");
                    CopyWholeTableIfExists(connection, transaction, "student_attendance");
                    CopyEmployees(connection, transaction);
                    CopyWholeTableIfExists(connection, transaction, "employee_attendance");
                    CopyWholeTableIfExists(connection, transaction, "employee_leaves");
                    CopyWholeTableIfExists(connection, transaction, "invoices");
                    CopyWholeTableIfExists(connection, transaction, "tuition_installments");
                    CopyWholeTableIfExists(connection, transaction, "vouchers");
                    CopyWholeTableIfExists(connection, transaction, "payroll_entries");
                    CopyWholeTableIfExists(connection, transaction, "academic_exam_setups");
                    CopyWholeTableIfExists(connection, transaction, "academic_grade_records");

                    // 3. تأكيد حفظ التغييرات (Commit)
                    transaction.Commit();
                }
                finally
                {
                    // 4. فصل القاعدة القديمة بعد الانتهاء (حتى لو حدث خطأ)
                    using SqliteCommand detachCommand = connection.CreateCommand();
                    detachCommand.CommandText = "DETACH DATABASE legacy;";
                    detachCommand.ExecuteNonQuery();
                }

                TechnicalLogger.LogInfo("Legacy database imported into the simplified database.");
            }
            catch (Exception ex)
            {
                TechnicalLogger.LogError("Failed to import legacy database into the simplified database.", ex);
            }
        }

        /// <summary>
        /// ينسخ بيانات الطلاب مع معالجة الاختلافات بين هيكل القاعدة القديمة والجديدة.
        /// </summary>
        private static void CopyStudents(SqliteConnection connection, SqliteTransaction transaction)
        {
            if (!TableExists(connection, "legacy", "students")) return;

            // التحقق مما إذا كانت هذه الأعمدة موجودة في القاعدة القديمة أم لا
            bool hasAdmissionStatus = ColumnExists(connection, "legacy", "students", "admission_status");
            bool hasEnrollmentDate = ColumnExists(connection, "legacy", "students", "enrollment_date");
            bool hasNotes = ColumnExists(connection, "legacy", "students", "notes");

            // دالة COALESCE في SQL تأخذ أول قيمة غير فارغة. 
            // نستخدمها لتوفير قيم افتراضية ('مقبول' أو التاريخ الحالي) إذا كان العمود غير موجود في النسخة القديمة
            string sourceColumns =
                "id, registration_number, full_name, level, class_name, guardian, phone, "
                + (hasAdmissionStatus ? "COALESCE(admission_status, 'مقبول')" : "'مقبول'")
                + ", "
                + (hasEnrollmentDate
                    ? "COALESCE(NULLIF(enrollment_date, ''), substr(created_at, 1, 10), date('now'))"
                    : "COALESCE(substr(created_at, 1, 10), date('now'))")
                + ", "
                + (hasNotes ? "COALESCE(notes, '')" : "''")
                + ", created_at";

            CopyTableIfExists(
                connection, transaction, "students", sourceColumns,
                "id, registration_number, full_name, level, class_name, guardian, phone, admission_status, enrollment_date, notes, created_at");
        }

        /// <summary> ينسخ بيانات الموظفين مع معالجة الراتب الأساسي. </summary>
        private static void CopyEmployees(SqliteConnection connection, SqliteTransaction transaction)
        {
            if (!TableExists(connection, "legacy", "employees")) return;

            bool hasBaseSalary = ColumnExists(connection, "legacy", "employees", "base_salary");
            string sourceColumns =
                "id, employee_number, full_name, job_title, join_date, status, "
                + (hasBaseSalary ? "COALESCE(base_salary, 5500)" : "5500") // 5500 كراتب افتراضي
                + ", created_at";

            CopyTableIfExists(
                connection, transaction, "employees", sourceColumns,
                "id, employee_number, full_name, job_title, join_date, status, base_salary, created_at");
        }

        /// <summary> دالة عامة لنسخ جدول بالكامل كما هو إذا لم تتغير أعمدته. </summary>
        private static void CopyWholeTableIfExists(SqliteConnection connection, SqliteTransaction transaction, string tableName)
        {
            if (!TableExists(connection, "legacy", tableName)) return;

            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            // INSERT OR IGNORE: إذا كان السجل موجوداً مسبقاً، تجاهله ولا تقم بإيقاف العملية
            command.CommandText = $"INSERT OR IGNORE INTO {tableName} SELECT * FROM legacy.{tableName};";
            command.ExecuteNonQuery();
        }

        /// <summary> دالة عامة لتنفيذ أمر النسخ لجداول مخصصة. </summary>
        private static void CopyTableIfExists(SqliteConnection connection, SqliteTransaction transaction, string tableName, string sourceColumns, string targetColumns)
        {
            if (!TableExists(connection, "legacy", tableName)) return;

            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = $"INSERT OR IGNORE INTO {tableName} ({targetColumns}) SELECT {sourceColumns} FROM legacy.{tableName};";
            command.ExecuteNonQuery();
        }

        // --- دوال التحقق من هيكل القاعدة القديمة ---

        /// <summary> تتحقق مما إذا كان جدول معين موجوداً في قاعدة البيانات (بالاستعلام من جدول sqlite_master المخفي). </summary>
        private static bool TableExists(SqliteConnection connection, string schemaName, string tableName)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                $"""
                SELECT EXISTS(
                    SELECT 1
                    FROM {schemaName}.sqlite_master
                    WHERE type = 'table' AND name = $tableName
                    LIMIT 1
                );
                """;
            command.Parameters.AddWithValue("$tableName", tableName);
            return Convert.ToInt32(command.ExecuteScalar() ?? 0) == 1;
        }

        /// <summary> تتحقق مما إذا كان عمود معين موجوداً داخل جدول (باستخدام PRAGMA table_info). </summary>
        private static bool ColumnExists(SqliteConnection connection, string schemaName, string tableName, string columnName)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = $"PRAGMA {schemaName}.table_info({tableName});";

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                // الحقل رقم 1 في نتيجة table_info يحتوي على اسم العمود
                if (string.Equals(reader.GetString(1), columnName, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }
    }
}
