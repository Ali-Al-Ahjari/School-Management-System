using System;
using System.Threading;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += HandleThreadException;
            AppDomain.CurrentDomain.UnhandledException += HandleUnhandledException;

            TechnicalLogger.LogInfo("Application startup.");

            try
            {
                AppServices.Initialize();
                
                using Forms.LoginForm loginForm = new();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new Form1());
                }
            }
            finally
            {
                AppServices.Shutdown();
            }
        }

        private static void HandleThreadException(object sender, ThreadExceptionEventArgs e)
        {
            TechnicalLogger.LogError("Unhandled UI thread exception.", e.Exception);
            MessageBox.Show(
                "حدث خطأ غير متوقع وتم تسجيل التفاصيل الفنية.",
                "خطأ غير متوقع",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static void HandleUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception? exception = e.ExceptionObject as Exception;
            TechnicalLogger.LogError("Unhandled application exception.", exception);

            MessageBox.Show(
                "حدث خطأ غير متوقع وتم تسجيل التفاصيل الفنية.",
                "خطأ غير متوقع",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * نقطة انطلاق أو بداية تشغيل التطبيق (Entry Point). يقوم بتهيئة قاعدة البيانات وإعداد الثيم الافتراضي، ثم تشغيل الشاشة الرئيسية Form1.
 * ==========================================================
 */

