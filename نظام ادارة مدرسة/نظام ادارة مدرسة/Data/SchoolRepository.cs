using System;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace نظام_ادارة_مدرسة.Data
{
    public sealed partial class SchoolRepository
    {
        private static readonly string[] ElementaryClasses = { "الأول", "الثاني", "الثالث", "الرابع", "الخامس", "السادس" };
        private static readonly string[] MiddleClasses = { "الأول", "الثاني", "الثالث" };
        private static readonly string[] HighClasses = { "الأول", "الثاني", "الثالث" };

        private readonly string _connectionString;

        public SchoolRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private static decimal ReadDecimal(SqliteDataReader reader, int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value switch
            {
                double doubleValue => Convert.ToDecimal(doubleValue, CultureInfo.InvariantCulture),
                float floatValue => Convert.ToDecimal(floatValue, CultureInfo.InvariantCulture),
                int intValue => Convert.ToDecimal(intValue, CultureInfo.InvariantCulture),
                long longValue => Convert.ToDecimal(longValue, CultureInfo.InvariantCulture),
                decimal decimalValue => decimalValue,
                _ => Convert.ToDecimal(value, CultureInfo.InvariantCulture)
            };
        }

        private static DateTime ParseDate(string text)
        {
            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime value))
            {
                return value;
            }

            return DateTime.MinValue;
        }

        private static string GenerateNextCode(SqliteConnection connection, string tableName, string columnName, int startAt)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = $"SELECT {columnName} FROM {tableName} ORDER BY id DESC LIMIT 1;";
            object? lastCode = command.ExecuteScalar();
            if (lastCode is null || string.IsNullOrWhiteSpace(lastCode.ToString()))
            {
                return startAt.ToString(CultureInfo.InvariantCulture);
            }

            if (int.TryParse(lastCode.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
            {
                return (number + 1).ToString(CultureInfo.InvariantCulture);
            }

            return startAt.ToString(CultureInfo.InvariantCulture);
        }

        private static string GenerateNextInvoiceNumber(SqliteConnection connection)
        {
            string yearPart = DateTime.Now.Year.ToString(CultureInfo.InvariantCulture);

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT invoice_number
                FROM invoices
                WHERE invoice_number LIKE $prefix
                ORDER BY id DESC
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$prefix", $"INV-{yearPart}-%");

            string? lastInvoice = command.ExecuteScalar()?.ToString();
            if (string.IsNullOrWhiteSpace(lastInvoice))
            {
                return $"INV-{yearPart}-001";
            }

            string[] parts = lastInvoice.Split('-', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 3 && int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int sequence))
            {
                return $"INV-{yearPart}-{(sequence + 1):000}";
            }

            return $"INV-{yearPart}-001";
        }

        private static string GenerateYearlyReferenceNumber(
            SqliteConnection connection,
            string tableName,
            string columnName,
            string prefix,
            SqliteTransaction? transaction = null)
        {
            string yearPart = DateTime.Now.Year.ToString(CultureInfo.InvariantCulture);
            string pattern = $"{prefix}-{yearPart}-%";

            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                $"SELECT {columnName} FROM {tableName} WHERE {columnName} LIKE $pattern ORDER BY id DESC LIMIT 1;";
            command.Parameters.AddWithValue("$pattern", pattern);

            string? last = command.ExecuteScalar()?.ToString();
            if (string.IsNullOrWhiteSpace(last))
            {
                return $"{prefix}-{yearPart}-001";
            }

            string[] parts = last.Split('-', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 3 && int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int sequence))
            {
                return $"{prefix}-{yearPart}-{(sequence + 1):000}";
            }

            return $"{prefix}-{yearPart}-001";
        }

        private static bool TryPromote(string level, string className, out string nextLevel, out string nextClass, out bool graduated)
        {
            nextLevel = level;
            nextClass = className;
            graduated = false;

            if (string.Equals(level, "الابتدائية", StringComparison.Ordinal))
            {
                int index = Array.IndexOf(ElementaryClasses, className);
                if (index < 0)
                {
                    return false;
                }

                if (index < ElementaryClasses.Length - 1)
                {
                    nextClass = ElementaryClasses[index + 1];
                    return true;
                }

                nextLevel = "المتوسطة";
                nextClass = MiddleClasses[0];
                return true;
            }

            if (string.Equals(level, "المتوسطة", StringComparison.Ordinal))
            {
                int index = Array.IndexOf(MiddleClasses, className);
                if (index < 0)
                {
                    return false;
                }

                if (index < MiddleClasses.Length - 1)
                {
                    nextClass = MiddleClasses[index + 1];
                    return true;
                }

                nextLevel = "الثانوية";
                nextClass = HighClasses[0];
                return true;
            }

            if (string.Equals(level, "الثانوية", StringComparison.Ordinal))
            {
                int index = Array.IndexOf(HighClasses, className);
                if (index < 0)
                {
                    return false;
                }

                if (index < HighClasses.Length - 1)
                {
                    nextClass = HighClasses[index + 1];
                    return true;
                }

                graduated = true;
                return true;
            }

            return false;
        }
    }
}

/*
 * ==========================================================
 * ملخص شرح الملف التفصيلي (SchoolRepository.cs):
 * ----------------------------------------------------------
 * 1. الهدف: جزء مساعد ومساند (partial class) من (SchoolRepository) يحتوي على الدوال والوظائف التقنية.
 * 2. المكونات الأساسية:
 *    - التوليد التلقائي للأرقام: GenerateNextInvoiceNumber و GenerateYearlyReferenceNumber لتوليد أرقام متسلسلة للسندات والفواتير بناءً على السنة.
 *    - قراءة آمنة للبيانات: يحتوي على ReadDecimal و ParseDate لتحويل القيم القادمة من SQLite بطريقة آمنة تتلافى أخطاء الانهيار.
 *    - العمليات المحورية: دوال مثل (TryPromote) التي تتولى تحليل الترقية التلقائية للطالب من صف إلى آخر (كالترفيع من سادس ابتدائي إلى أول متوسط) ومنحه حالة "متخرج".
 * ==========================================================
 */

