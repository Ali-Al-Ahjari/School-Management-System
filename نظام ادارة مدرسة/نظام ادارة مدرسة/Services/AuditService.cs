using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace نظام_ادارة_مدرسة.Services
{
    public class AuditService
    {
        private static readonly object SyncRoot = new();

        public void LogView(int? userId, string viewName, string filtersJson = "{}")
        {
            try
            {
                lock (SyncRoot)
                {
                    Directory.CreateDirectory(AppPaths.LogsDirectory);

                    StringBuilder builder = new();
                    builder.Append('[')
                        .Append(DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture))
                        .Append("] view=")
                        .Append(Sanitize(viewName))
                        .Append(" user=")
                        .Append(userId?.ToString(CultureInfo.InvariantCulture) ?? "-")
                        .Append(" filters=")
                        .Append(Sanitize(filtersJson))
                        .AppendLine();

                    File.AppendAllText(AppPaths.AuditTrailFilePath, builder.ToString(), Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                TechnicalLogger.LogError("Failed to write audit trail entry.", ex);
            }
        }

        private static string Sanitize(string? value)
        {
            return (value ?? string.Empty)
                .Replace(Environment.NewLine, " ", StringComparison.Ordinal)
                .Trim();
        }
    }
}

/*
 * ==========================================================
 * ملخص شرح الملف:
 * هذا الملف (AuditService) عبارة عن خدمة وظيفتها الأساسية تتبع 
 * أو تسجيل نشاطات المستخدم في النظام (Audit Trail). 
 * تقوم أداة LogView بحفظ اسم الشاشة التي تم فتحها، ووقت الزيارة 
 * في ملف نصي (Log) بصيغة مُهيكلة؛ ليُستخدم كمرجع للتدقيق والمتابعة 
 * الأمنية للتعرف على التحركات التي تمت داخل البرنامج.
 * ==========================================================
 */

