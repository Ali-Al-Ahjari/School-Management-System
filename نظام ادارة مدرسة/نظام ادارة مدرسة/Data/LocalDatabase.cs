using System;
using System.IO;
using Microsoft.Data.Sqlite;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Data
{
    public static class LocalDatabase
    {
        public static string ConnectionString =>
            $"Data Source={AppPaths.DatabaseFilePath};Mode=ReadWriteCreate;Foreign Keys=True";

        public static void Initialize()
        {
            Directory.CreateDirectory(AppPaths.DataDirectory);

            bool isNewDatabase = !File.Exists(AppPaths.DatabaseFilePath);

            using SqliteConnection connection = new(ConnectionString);
            connection.Open();

            EnableForeignKeys(connection);
            EnsureSimplifiedSchema(connection);

            if (isNewDatabase && File.Exists(AppPaths.LegacyDatabaseFilePath))
            {
                ImportLegacyData(connection);
            }
        }

        private static void EnableForeignKeys(SqliteConnection connection)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();
        }

        private static void EnsureSimplifiedSchema(SqliteConnection connection)
        {
            // The university version keeps only the tables that the UI uses directly.
            using SqliteCommand command = connection.CreateCommand();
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

                CREATE TABLE IF NOT EXISTS users (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    username TEXT NOT NULL UNIQUE,
                    password_hash TEXT NOT NULL,
                    full_name TEXT NOT NULL,
                    role TEXT NOT NULL,
                    created_at TEXT NOT NULL
                );
                """;
            command.ExecuteNonQuery();

            SeedAdminUser(connection);
        }

        private static void SeedAdminUser(SqliteConnection connection)
        {
            using SqliteCommand countCommand = connection.CreateCommand();
            countCommand.CommandText = "SELECT COUNT(*) FROM users;";
            long count = (long)(countCommand.ExecuteScalar() ?? 0);

            if (count == 0)
            {
                using SqliteCommand insertCommand = connection.CreateCommand();
                // "admin" hashed with SHA256 base64 is "8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918" but we can provide a simpler helper in AuthService. For now, the hash of 'admin' in SHA256
                insertCommand.CommandText = """
                    INSERT INTO users (username, password_hash, full_name, role, created_at)
                    VALUES ('admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'مدير النظام', 'Admin', datetime('now', 'localtime'));
                    """;
                insertCommand.ExecuteNonQuery();
            }
        }

        private static void ImportLegacyData(SqliteConnection connection)
        {
            try
            {
                using SqliteCommand attachCommand = connection.CreateCommand();
                attachCommand.CommandText = "ATTACH DATABASE $legacyPath AS legacy;";
                attachCommand.Parameters.AddWithValue("$legacyPath", AppPaths.LegacyDatabaseFilePath);
                attachCommand.ExecuteNonQuery();

                try
                {
                    using SqliteTransaction transaction = connection.BeginTransaction();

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

                    transaction.Commit();
                }
                finally
                {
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

        private static void CopyStudents(SqliteConnection connection, SqliteTransaction transaction)
        {
            if (!TableExists(connection, "legacy", "students"))
            {
                return;
            }

            bool hasAdmissionStatus = ColumnExists(connection, "legacy", "students", "admission_status");
            bool hasEnrollmentDate = ColumnExists(connection, "legacy", "students", "enrollment_date");
            bool hasNotes = ColumnExists(connection, "legacy", "students", "notes");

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
                connection,
                transaction,
                "students",
                sourceColumns,
                "id, registration_number, full_name, level, class_name, guardian, phone, admission_status, enrollment_date, notes, created_at");
        }

        private static void CopyEmployees(SqliteConnection connection, SqliteTransaction transaction)
        {
            if (!TableExists(connection, "legacy", "employees"))
            {
                return;
            }

            bool hasBaseSalary = ColumnExists(connection, "legacy", "employees", "base_salary");
            string sourceColumns =
                "id, employee_number, full_name, job_title, join_date, status, "
                + (hasBaseSalary ? "COALESCE(base_salary, 5500)" : "5500")
                + ", created_at";

            CopyTableIfExists(
                connection,
                transaction,
                "employees",
                sourceColumns,
                "id, employee_number, full_name, job_title, join_date, status, base_salary, created_at");
        }

        private static void CopyWholeTableIfExists(SqliteConnection connection, SqliteTransaction transaction, string tableName)
        {
            if (!TableExists(connection, "legacy", tableName))
            {
                return;
            }

            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                $"""
                INSERT OR IGNORE INTO {tableName}
                SELECT *
                FROM legacy.{tableName};
                """;
            command.ExecuteNonQuery();
        }

        private static void CopyTableIfExists(
            SqliteConnection connection,
            SqliteTransaction transaction,
            string tableName,
            string sourceColumns,
            string targetColumns)
        {
            if (!TableExists(connection, "legacy", tableName))
            {
                return;
            }

            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                $"""
                INSERT OR IGNORE INTO {tableName} ({targetColumns})
                SELECT {sourceColumns}
                FROM legacy.{tableName};
                """;
            command.ExecuteNonQuery();
        }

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
            object? result = command.ExecuteScalar();
            return Convert.ToInt32(result ?? 0) == 1;
        }

        private static bool ColumnExists(SqliteConnection connection, string schemaName, string tableName, string columnName)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = $"PRAGMA {schemaName}.table_info({tableName});";

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                if (string.Equals(reader.GetString(1), columnName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

/*
 * ==========================================================
 * ملخص شرح الملف التفصيلي (LocalDatabase.cs):
 * ----------------------------------------------------------
 * 1. الهدف: إعداد وتهيئة قاعدة بيانات SQLite عند تشغيل النظام لأول مرة أو لاستكمال العمل.
 * 2. المكونات الأساسية:
 *    - نص الاتصال (ConnectionString): تحديد مسار واسم ملف القاعدة (school_simple.db) وميزة تفعيل المفاتيح الأجنبية ForeignKeys.
 *    - دالة التهيئة (Initialize): تتحقق مما إذا كانت القاعدة موجودة أم لا وتنشئ المجلدات الأساسية.
 *    - دالة (EnsureSimplifiedSchema): تحتوي على أوامر SQL لإنشاء جداول النظام (الطلاب، الموظفين، الفواتير، الأقساط الأكاديمية ...).
 *    - دوال التهجير (ImportLegacyData): هذه الأداة مفيدة لجلب أي بيانات قديمة من ملف (school.db) وادراجها في الجداول الحديثة تلقائيا.
 * ==========================================================
 */

