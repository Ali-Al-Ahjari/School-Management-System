using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace نظام_ادارة_مدرسة.Views
{
    internal static class ViewStyleHelper
    {
        public static void ConfigureReadOnlyGrid(
            DataGridView grid,
            Color selectionBackColor,
            float fontSize = 10.5F,
            int rowHeight = 45,
            Padding? headerPadding = null,
            Padding? cellPadding = null,
            bool clearColumns = false)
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
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = rowHeight;
            grid.GridColor = Theme.CardBorderColor;
            grid.RightToLeft = RightToLeft.Yes;
            grid.ShowCellToolTips = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextLight;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.CreateFont(fontSize, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = headerPadding ?? new Padding(10, 12, 10, 12);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.SelectionBackColor = selectionBackColor;
            grid.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            grid.DefaultCellStyle.ForeColor = Theme.TextDark;
            grid.DefaultCellStyle.Font = Theme.CreateFont(fontSize);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Padding = cellPadding ?? new Padding(8, 0, 8, 0);

            if (clearColumns)
            {
                grid.Columns.Clear();
            }
        }

        public static void ApplyBadgeStyle(DataGridViewCellFormattingEventArgs e, Color backColor, Color foreColor, float fontSize = 9.5F)
        {
            e.CellStyle.BackColor = backColor;
            e.CellStyle.ForeColor = foreColor;
            e.CellStyle.SelectionBackColor = backColor;
            e.CellStyle.SelectionForeColor = foreColor;
            e.CellStyle.Font = Theme.CreateFont(fontSize, FontStyle.Bold);
        }

        public static DataGridViewButtonColumn CreateActionColumn(string name, string text)
        {
            DataGridViewButtonColumn column = new()
            {
                Name = name,
                HeaderText = "تنقل",
                Text = text,
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Standard,
                ReadOnly = true
            };

            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.MinimumWidth = 86;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            column.DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            column.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            column.DefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 232, 240);
            column.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            return column;
        }

        public static void ConfigureActionColumn(DataGridViewColumn? column, string headerText, float fillWeight = 72F, int width = 110, int minimumWidth = 100)
        {
            if (column is null)
            {
                return;
            }

            column.FillWeight = fillWeight;
            column.HeaderText = headerText;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.Width = width;
            column.MinimumWidth = minimumWidth;
            column.Frozen = false;
        }

        public static void PaintActionChip(
            DataGridViewCellPaintingEventArgs e,
            string fallbackText,
            Color backColor,
            Color borderColor,
            Color textColor)
        {
            Graphics? graphics = e.Graphics;
            if (graphics == null)
            {
                return;
            }

            string text = Convert.ToString(e.FormattedValue) ?? string.Empty;
            if (string.IsNullOrWhiteSpace(text))
            {
                text = fallbackText;
            }

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);

            Rectangle buttonBounds = Rectangle.Inflate(e.CellBounds, -8, -10);
            buttonBounds.Height = Math.Min(28, e.CellBounds.Height - 10);
            buttonBounds.Y = e.CellBounds.Top + (e.CellBounds.Height - buttonBounds.Height) / 2;

            using GraphicsPath path = CreateRoundedPath(buttonBounds, 14);
            using SolidBrush backBrush = new(backColor);
            using Pen borderPen = new(borderColor);
            using Font font = Theme.CreateFont(9F, FontStyle.Bold);

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.FillPath(backBrush, path);
            graphics.DrawPath(borderPen, path);

            TextRenderer.DrawText(
                graphics,
                text,
                font,
                buttonBounds,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            int diameter = Math.Max(1, radius * 2);
            GraphicsPath path = new();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
