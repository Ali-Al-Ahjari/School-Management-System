using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class HRView
    {
        private Panel accentTotal = new Panel { Width = 4, Dock = DockStyle.Right, BackColor = Color.FromArgb(16, 185, 129) };
        private Panel accentPresent = new Panel { Width = 4, Dock = DockStyle.Right, BackColor = Color.FromArgb(37, 99, 235) };
        private Panel accentAbsent = new Panel { Width = 4, Dock = DockStyle.Right, BackColor = Color.FromArgb(245, 158, 11) };
        private Panel accentLeave = new Panel { Width = 4, Dock = DockStyle.Right, BackColor = Theme.PrimaryColor };

        private void ApplyCustomTheme()
        {
            BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;
            actionBar.Dock = DockStyle.Top;
            tabsContainer.Dock = DockStyle.Fill;
            pnlSummary.BackColor = Theme.BackgroundColor;
            tabsContainer.BackColor = Color.White;

            lblTitleTotal.ForeColor = Theme.TextLight;
            _lblTotalEmployees.ForeColor = Theme.TextDark;
            lblTitlePresent.ForeColor = Theme.TextLight;
            _lblPresentToday.ForeColor = Theme.TextDark;
            lblTitleAbsent.ForeColor = Theme.TextLight;
            _lblAbsentToday.ForeColor = Theme.TextDark;
            lblTitleLeave.ForeColor = Theme.TextLight;
            _lblOnLeave.ForeColor = Theme.TextDark;

            StyleSummaryCard(cardTotal, lblTitleTotal, _lblTotalEmployees, accentTotal);
            StyleSummaryCard(cardPresent, lblTitlePresent, _lblPresentToday, accentPresent);
            StyleSummaryCard(cardAbsent, lblTitleAbsent, _lblAbsentToday, accentAbsent);
            StyleSummaryCard(cardLeave, lblTitleLeave, _lblOnLeave, accentLeave);

            ConfigureTabButtonsStyle();
        }

        private static void StyleSummaryCard(Panel card, Label titleLabel, Label valueLabel, Panel accentPanel)
        {
            if (!card.Controls.Contains(accentPanel))
            {
                card.Controls.Add(accentPanel);
            }

            card.Padding = new Padding(12);
            card.BackColor = Color.White;
            
            // Hide the accent panel because it's throwing off the layout and appearing as a dot
            accentPanel.Visible = false;

            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 26;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Font = Theme.CreateFont(10F, FontStyle.Bold);

            valueLabel.Dock = DockStyle.Top;
            valueLabel.Height = 42;
            valueLabel.TextAlign = ContentAlignment.MiddleCenter;
            valueLabel.Font = Theme.CreateFont(20F, FontStyle.Bold);
        }

        private void ConfigureTabButtonsStyle()
        {
            tabControl.Appearance = TabAppearance.Normal;
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.ItemSize = new Size(220, 38);
            tabControl.Multiline = false;
            tabControl.Padding = new Point(12, 4);

            tabControl.DrawItem -= TabControl_DrawItem;
            tabControl.DrawItem += TabControl_DrawItem;
        }

        private void TabControl_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tabs || e.Index < 0 || e.Index >= tabs.TabPages.Count)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = e.Bounds;
            rect.Inflate(-4, -4);

            bool isSelected = tabs.SelectedIndex == e.Index;
            Color baseColor = GetTabAccentColor(e.Index);
            Color backColor = isSelected ? baseColor : Color.FromArgb(241, 245, 249);
            Color foreColor = isSelected ? Color.White : Theme.TextDark;
            Color borderColor = isSelected ? baseColor : Theme.CardBorderColor;

            using GraphicsPath path = CreateRoundedPath(rect, 9);
            using SolidBrush fillBrush = new SolidBrush(backColor);
            using Pen borderPen = new Pen(borderColor);
            e.Graphics.FillPath(fillBrush, path);
            e.Graphics.DrawPath(borderPen, path);

            TextFormatFlags flags =
                TextFormatFlags.HorizontalCenter
                | TextFormatFlags.VerticalCenter
                | TextFormatFlags.EndEllipsis
                | TextFormatFlags.NoPadding;

            if (tabs.RightToLeft == RightToLeft.Yes)
            {
                flags |= TextFormatFlags.RightToLeft;
            }

            using Font font = isSelected
                ? Theme.CreateFont(10F, FontStyle.Bold)
                : Theme.CreateFont(10F, FontStyle.Regular);

            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, font, rect, foreColor, flags);
        }

        private static Color GetTabAccentColor(int index)
        {
            return index switch
            {
                0 => Color.FromArgb(16, 185, 129),
                1 => Color.FromArgb(37, 99, 235),
                2 => Color.FromArgb(245, 158, 11),
                _ => Theme.PrimaryColor
            };
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            int diameter = Math.Max(1, radius * 2);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * تخطيط واجهة عرض الموارد البشرية.
 * ==========================================================
 */

