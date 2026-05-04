using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace نظام_ادارة_مدرسة.Forms
{
    public class ThemedForm : Form
    {
        protected bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime
            || DesignMode
            || (Site?.DesignMode ?? false);

        public ThemedForm()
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
 * شاشة (Form) أساسية يتم توريثها لجميع شاشات العرض الأخرى لتوحيد التصميم (الألوان، الخطوط، الخلفيات).
 * ==========================================================
 */

