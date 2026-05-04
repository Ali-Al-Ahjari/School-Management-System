using System.Drawing;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class StudentsView
    {
        private void ApplyCustomTheme()
        {
            BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;
            pnlSummary.BackColor = Theme.BackgroundColor;
            gridContainer.BackColor = Color.White;

            _lblSummary.ForeColor = Theme.TextDark;
            _lblSummary.Font = Theme.CreateFont(10F, FontStyle.Bold);

            lblTitleTotalStudents.ForeColor = Theme.TextLight;
            lblTitleAccepted.ForeColor = Theme.TextLight;
            lblTitlePresent.ForeColor = Theme.TextLight;
            lblTitleAbsent.ForeColor = Theme.TextLight;
            lblTitleUnrecorded.ForeColor = Theme.TextLight;

            _lblTotalStudentsCard.ForeColor = Theme.TextDark;
            _lblAcceptedCard.ForeColor = Theme.TextDark;
            _lblPresentCard.ForeColor = Theme.TextDark;
            _lblAbsentCard.ForeColor = Theme.TextDark;
            _lblUnrecordedCard.ForeColor = Theme.TextDark;
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * تخطيط واجهة عرض الطلاب.
 * ==========================================================
 */

