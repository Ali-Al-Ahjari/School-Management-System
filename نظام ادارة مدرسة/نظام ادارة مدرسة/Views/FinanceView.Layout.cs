using System.Drawing;
using System.Windows.Forms;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class FinanceView
    {
        private void ApplyCustomTheme()
        {
            EnsureDockOrder();

            BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;

            lblTitleFees.ForeColor = Theme.TextLight;
            lblTitleCollected.ForeColor = Theme.TextLight;
            lblTitleRemaining.ForeColor = Theme.TextLight;
            lblTitleReceipts.ForeColor = Theme.TextLight;
            lblTitlePayments.ForeColor = Theme.TextLight;

            _lblTotalFees.ForeColor = Theme.TextDark;
            _lblCollected.ForeColor = Theme.TextDark;
            _lblRemaining.ForeColor = Theme.TextDark;
            _lblReceipts.ForeColor = Theme.TextDark;
            _lblPayments.ForeColor = Theme.TextDark;
            gridContainer.BackColor = Color.White;

            tabs.Appearance = TabAppearance.Normal;
            tabs.DrawMode = TabDrawMode.Normal;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(180, 34);
            tabs.Multiline = false;
            tabs.Padding = new Point(16, 6);
        }

        private void EnsureDockOrder()
        {
            SuspendLayout();
            try
            {
                // Keep Fill content first in z-order so all top-docked strips reserve space correctly.
                Controls.SetChildIndex(gridContainer, 0);
                Controls.SetChildIndex(actionBar, 1);
                Controls.SetChildIndex(cardsPanel, 2);
                Controls.SetChildIndex(lblTitle, 3);
            }
            finally
            {
                ResumeLayout(true);
            }
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * تخطيط ومحاذاة مكونات الواجهة للمالية.
 * ==========================================================
 */

