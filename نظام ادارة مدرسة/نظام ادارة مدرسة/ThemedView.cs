using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace نظام_ادارة_مدرسة.Views
{
    public class ThemedView : UserControl
    {
        protected bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime
            || DesignMode
            || (Site?.DesignMode ?? false);

        public ThemedView()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            if (!IsInDesignMode)
            {
                Load += (_, _) => Theme.ApplyModernTheme(this);
            }
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * أداة عرض (UserControl) يتم توريثها لجميع الواجهات التي ستُعرض في الشاشة الرئيسية (Form1).
 * ==========================================================
 */

