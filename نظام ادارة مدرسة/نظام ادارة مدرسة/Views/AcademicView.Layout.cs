using System.Drawing;
using System.Windows.Forms;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class AcademicView
    {
        private void ApplyCustomTheme()
        {
            BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;
            cardPanel.BackColor = Color.White;

            StyleSummaryCard(cardStages, lblTitleStages, _lblStagesCard);
            StyleSummaryCard(cardGrades, lblTitleGrades, _lblGradesCard);
            StyleSummaryCard(cardSections, lblTitleSections, _lblSectionsCard);
            StyleSummaryCard(cardSubjects, lblTitleSubjects, _lblSubjectsCard);
            StyleSummaryCard(cardAssignments, lblTitleAssignments, _lblAssignmentsCard);

            tabs.Appearance = TabAppearance.Normal;
            tabs.DrawMode = TabDrawMode.Normal;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(210, 34);
            tabs.Multiline = false;
            tabs.Padding = new Point(16, 6);

            ConfigureGrid(_gridSections, false);
            ConfigureGrid(_gridAssignments, false);
            ConfigureGrid(_gridSchedule, true);
            ConfigureGrid(_gridExamGrades, false);
        }

        private static void StyleSummaryCard(Panel card, Label titleLabel, Label valueLabel)
        {
            card.BackColor = Color.White;
            titleLabel.ForeColor = Theme.TextLight;
            titleLabel.Font = Theme.CreateFont(10.5F);
            valueLabel.ForeColor = Theme.TextDark;
            valueLabel.Font = Theme.CreateFont(15F, FontStyle.Bold);
        }

        private void ConfigureGrid(DataGridView grid, bool wrapText)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.GridColor = Theme.CardBorderColor;
            grid.RightToLeft = RightToLeft.Yes;

            grid.RowTemplate.Height = 50;
            grid.ShowCellToolTips = false;
            grid.DefaultCellStyle.WrapMode = wrapText ? DataGridViewTriState.True : DataGridViewTriState.False;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            grid.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            grid.DefaultCellStyle.ForeColor = Theme.TextDark;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextLight;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * شفرات التحكم بتصميم ومحاذاة الواجهات الرسومية (Layout) الخاصة بالواجهة الأكاديمية.
 * ==========================================================
 */

