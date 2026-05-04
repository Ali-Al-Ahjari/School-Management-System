using System;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace نظام_ادارة_مدرسة.Data
{
    /// <summary>
    /// الجزء المساعد (Partial) من مستودع البيانات (SchoolRepository).
    /// يحتوي على الدوال المخفية (Private) المسؤولة عن العمليات التقنية المعقدة 
    /// مثل توليد الأرقام التسلسلية للفواتير، تحويل البيانات، ومنطق ترفيع الطلاب.
    /// </summary>
    public sealed partial class SchoolRepository
    {
        // مصفوفات ثابتة (Static Arrays) لتعريف هيكل المراحل الدراسية والصفوف.
        // تم تعريفها هنا لكي يسهل تعديلها في مكان واحد وتستخدم في عملية الترفيع التلقائي.
        private static readonly string[] ElementaryClasses = { "الأول", "الثاني", "الثالث", "الرابع", "الخامس", "السادس" };
        private static readonly string[] MiddleClasses = { "الأول", "الثاني", "الثالث" };
        private static readonly string[] HighClasses = { "الأول", "الثاني", "الثالث" };

        private readonly string _connectionString;

        /// <summary> المُشيد (Constructor). </summary>
        public SchoolRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // =================================================================================
        // القسم الأول: دوال التحويل والقراءة الآمنة (Parsing & Safe Reading)
        // =================================================================================

        /// <summary>
        /// دالة آمنة لقراءة القيم العشرية (الكسور) من قاعدة البيانات.
        /// SQLite لا تمتلك نوع بيانات "Decimal" صريح، بل تحفظها كـ Real (Double) أو نصوص.
        /// هذه الدالة تضمن تحويل أي صيغة تأتي من قاعدة البيانات إلى decimal بدقة عالية دون أخطاء.
        /// </summary>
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

        /// <summary>
        /// دالة آمنة لتحويل النصوص القادمة من قاعدة البيانات إلى كائن تاريخ (DateTime).
        /// تعود بأقل تاريخ ممكن (MinValue) إذا فشل التحويل بدلاً من إيقاف البرنامج (Crash).
        /// </summary>
        private static DateTime ParseDate(string text)
        {
            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime value))
            {
                return value;
            }
            return DateTime.MinValue;
        }

        // =================================================================================
        // القسم الثاني: دوال التوليد التلقائي للأرقام التسلسلية (Auto-Numbering)
        // =================================================================================

        /// <summary>
        /// تولد رقماً تسلسلياً جديداً لجدول معين (تُستخدم لأرقام الطلاب والموظفين).
        /// تبحث عن آخر رقم مدخل، وتحوله إلى رقم، وتضيف عليه 1.
        /// </summary>
        private static string GenerateNextCode(SqliteConnection connection, string tableName, string columnName, int startAt)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = $"SELECT {columnName} FROM {tableName} ORDER BY id DESC LIMIT 1;";
            object? lastCode = command.ExecuteScalar();
            
            // إذا كان الجدول فارغاً، ابدأ من الرقم المحدد (مثلاً 1000)
            if (lastCode is null || string.IsNullOrWhiteSpace(lastCode.ToString()))
            {
                return startAt.ToString(CultureInfo.InvariantCulture);
            }

            // محاولة استخراج الرقم كـ (Integer) وزيادته بمقدار 1
            if (int.TryParse(lastCode.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
            {
                return (number + 1).ToString(CultureInfo.InvariantCulture);
            }

            // في حال كان الرقم السابق نصياً لا يمكن تحويله، عد للرقم الافتراضي (حالة استثنائية)
            return startAt.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// دالة مخصصة لتوليد أرقام الفواتير بتنسيق (INV-YYYY-XXX) مثلاً: INV-2024-001
        /// </summary>
        private static string GenerateNextInvoiceNumber(SqliteConnection connection)
        {
            string yearPart = DateTime.Now.Year.ToString(CultureInfo.InvariantCulture);

            using SqliteCommand command = connection.CreateCommand();
            // نبحث عن آخر فاتورة مسجلة في السنة الحالية فقط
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
            
            // إذا لم توجد فواتير لهذه السنة، ابدأ من 001
            if (string.IsNullOrWhiteSpace(lastInvoice))
            {
                return $"INV-{yearPart}-001";
            }

            // تقسيم النص لاستخراج الرقم المتسلسل. (INV-2024-005 -> ينتج 005)
            string[] parts = lastInvoice.Split('-', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 3 && int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int sequence))
            {
                // زيادة الرقم بـ 1 وتنسيقه ليكون 3 خانات دائماً (006)
                return $"INV-{yearPart}-{(sequence + 1):000}";
            }

            return $"INV-{yearPart}-001";
        }

        /// <summary>
        /// دالة ديناميكية عامة (Generic) لتوليد أرقام مرجعية سنوية لأي جدول (سندات، أقساط، مسيرات رواتب).
        /// تستقبل الـ Prefix مثل VCH للسندات أو INS للأقساط وتولد التسلسل.
        /// </summary>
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
            command.Transaction = transaction; // ربط الدالة بالعملية الحالية (Transaction) إن وجدت
            command.CommandText = $"SELECT {columnName} FROM {tableName} WHERE {columnName} LIKE $pattern ORDER BY id DESC LIMIT 1;";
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

        // =================================================================================
        // القسم الثالث: منطق الأعمال (Business Logic)
        // =================================================================================

        /// <summary>
        /// دالة معالجة الترفيع الأكاديمي.
        /// تستقبل المرحلة والصف الحاليين، وتُرجع عبر (out) المرحلة والصف الجديدين أو تقرر التخرج.
        /// </summary>
        /// <param name="level">المرحلة الحالية (الابتدائية، المتوسطة، الثانوية)</param>
        /// <param name="className">الصف الحالي (الأول، الثاني...)</param>
        /// <param name="nextLevel">المرحلة الجديدة (المُخرَجة)</param>
        /// <param name="nextClass">الصف الجديد (المُخرَج)</param>
        /// <param name="graduated">قيمة منطقية (المُخرَجة) تصبح true إذا أنهى الطالب الثانوية</param>
        /// <returns>تعود بـ true إذا تمت عملية حساب الترفيع بنجاح، و false إذا كانت البيانات الحالية غير صحيحة.</returns>
        private static bool TryPromote(string level, string className, out string nextLevel, out string nextClass, out bool graduated)
        {
            // تعيين قيم افتراضية قبل البدء
            nextLevel = level;
            nextClass = className;
            graduated = false;

            // --- 1. الترفيع داخل المرحلة الابتدائية ---
            if (string.Equals(level, "الابتدائية", StringComparison.Ordinal))
            {
                int index = Array.IndexOf(ElementaryClasses, className); // البحث عن ترتيب الصف
                if (index < 0) return false; // الصف غير موجود في المصفوفة

                if (index < ElementaryClasses.Length - 1)
                {
                    // الطالب سينتقل للصف التالي داخل نفس المرحلة (مثال: من الأول للثاني)
                    nextClass = ElementaryClasses[index + 1];
                    return true;
                }

                // الطالب أنهى آخر صف ابتدائي، سينتقل للمرحلة المتوسطة (الصف الأول)
                nextLevel = "المتوسطة";
                nextClass = MiddleClasses[0];
                return true;
            }

            // --- 2. الترفيع داخل المرحلة المتوسطة ---
            if (string.Equals(level, "المتوسطة", StringComparison.Ordinal))
            {
                int index = Array.IndexOf(MiddleClasses, className);
                if (index < 0) return false;

                if (index < MiddleClasses.Length - 1)
                {
                    nextClass = MiddleClasses[index + 1];
                    return true;
                }

                // الطالب أنهى المتوسطة، سينتقل للثانوية
                nextLevel = "الثانوية";
                nextClass = HighClasses[0];
                return true;
            }

            // --- 3. الترفيع داخل المرحلة الثانوية ---
            if (string.Equals(level, "الثانوية", StringComparison.Ordinal))
            {
                int index = Array.IndexOf(HighClasses, className);
                if (index < 0) return false;

                if (index < HighClasses.Length - 1)
                {
                    nextClass = HighClasses[index + 1];
                    return true;
                }

                // الطالب أنهى الصف الثالث الثانوي.. مبروك التخرج!
                graduated = true;
                return true;
            }

            // إذا لم يتطابق المستوى مع أي من المراحل المعروفة
            return false;
        }
    }
}