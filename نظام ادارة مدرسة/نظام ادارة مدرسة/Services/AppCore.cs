using System;
using System.Globalization;
using System.IO;
using System.Text;
using نظام_ادارة_مدرسة.Data;

namespace نظام_ادارة_مدرسة.Services
{
    public static class AppPaths
    {
        private static readonly string RootName = "FutureSchools";

        public static string AppDataDirectory =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), RootName);

        public static string DataDirectory => Path.Combine(AppDataDirectory, "Data");

        public static string LogsDirectory => Path.Combine(AppDataDirectory, "Logs");

        public static string DatabaseFilePath => Path.Combine(DataDirectory, "school_simple.db");

        public static string LegacyDatabaseFilePath => Path.Combine(DataDirectory, "school.db");

        public static string NotificationsStateFilePath => Path.Combine(DataDirectory, "notification_reads.txt");

        public static string AuditTrailFilePath => Path.Combine(LogsDirectory, "audit_trail.log");
    }

    public static class AppServices
    {
        public const string SchoolDisplayName = "مدارس SAM";

        public static SchoolRepository Repository { get; } = new(LocalDatabase.ConnectionString);
        public static AcademicRepository Academic { get; } = new(LocalDatabase.ConnectionString);
        public static NotificationService NotificationService { get; } = new(Repository);
        public static AuditService Audit { get; } = new();

        public static void Initialize()
        {
            LocalDatabase.Initialize();
            TechnicalLogger.LogInfo("Application services initialized.");
        }

        public static void Shutdown()
        {
            TechnicalLogger.LogInfo("Application services shutdown completed.");
        }
    }

    public static class TechnicalLogger
    {
        private static readonly object SyncRoot = new();

        public static void LogInfo(string message)
        {
            Write("INFO", message, null);
        }

        public static void LogError(string message, Exception? exception = null)
        {
            Write("ERROR", message, exception);
        }

        private static void Write(string level, string message, Exception? exception)
        {
            lock (SyncRoot)
            {
                try
                {
                    Directory.CreateDirectory(AppPaths.LogsDirectory);

                    string filePath = Path.Combine(
                        AppPaths.LogsDirectory,
                        $"app_{DateTime.Now:yyyyMMdd}.log");

                    StringBuilder builder = new();
                    builder.Append('[')
                        .Append(DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture))
                        .Append("] [")
                        .Append(level)
                        .Append("] ")
                        .AppendLine(message ?? string.Empty);

                    if (exception is not null)
                    {
                        builder.AppendLine(exception.ToString());
                    }

                    File.AppendAllText(filePath, builder.ToString(), Encoding.UTF8);
                }
                catch
                {
                    // Never throw from logging to avoid secondary failures.
                }
            }
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * نقطة الأساس (Core)، يحتوي على الخدمات والإعدادات المشتركة على مستوى التطبيق (App Services) ومسارات الملفات.
 * ==========================================================
 */

