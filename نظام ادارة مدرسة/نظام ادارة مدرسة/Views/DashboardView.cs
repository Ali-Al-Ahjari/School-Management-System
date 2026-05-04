using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class DashboardView : ThemedView
    {
        public DashboardView()
        {
            InitializeComponent();
            ApplyCustomTheme();
            ConfigureGridLogic();

            if (IsInDesignMode)
            {
                LoadDesignTimePreview();
                return;
            }

            Resize += (_, _) => ApplyCardsResponsiveWidth();
            LoadDashboardData();
        }

        private void LoadDesignTimePreview()
        {
            _lastUpdatedLabel.Text = $"آخر تحديث: {DateTime.Today:yyyy/MM/dd} 08:30";
            _headerAmountLabel.Text = "245,000 ريال";
            _headerRatioLabel.Text = "نسبة السداد: 78%   (39/50)";

            _lblStudentsValue.Text = "320";
            _lblStudentsSubtitle.Text = "285 مقبول - 35 قيد الإجراء";
            _lblEmployeesValue.Text = "48";
            _lblEmployeesSubtitle.Text = "المعلمين والإداريين المسجلين";
            _lblInvoicesValue.Text = "50";
            _lblInvoicesSubtitle.Text = "39 مدفوعة - 11 غير مدفوعة";
            _lblPendingValue.Text = "68,000 ريال";
            _lblPendingSubtitle.Text = "إجمالي المبالغ غير المحصلة";

            ApplyCardsResponsiveWidth();

            _grid.Rows.Clear();
            _grid.Rows.Add("أحمد علي", "الثانوية / الصف الأول", "2026-03-20", "مقبول");
            _grid.Rows.Add("سارة خالد", "المتوسطة / الصف الثالث", "2026-03-19", "قيد المراجعة");
            _grid.Rows.Add("ريم عبدالله", "الابتدائية / الصف السادس", "2026-03-18", "مقبول");
            _gridTitleLabel.Text = "أحدث عمليات التسجيل (3/320)";
            _grid.ClearSelection();
        }

        private void ApplyCustomTheme()
        {
            BackColor = Theme.BackgroundColor;
            headerPanel.BackColor = Color.White;
            statsPanel.BackColor = Color.White;
            gridCard.BackColor = Color.White;

            ApplySummaryCardTheme(cardStudents, lblStudentsTitle, _lblStudentsValue, _lblStudentsSubtitle);
            ApplySummaryCardTheme(cardEmployees, lblEmployeesTitle, _lblEmployeesValue, _lblEmployeesSubtitle);
            ApplySummaryCardTheme(cardInvoices, lblInvoicesTitle, _lblInvoicesValue, _lblInvoicesSubtitle);
            ApplySummaryCardTheme(cardPending, lblPendingTitle, _lblPendingValue, _lblPendingSubtitle);

            titleLabel.ForeColor = Theme.TextDark;
            titleLabel.Font = Theme.CreateFont(16F, FontStyle.Bold);

            subtitleLabel.ForeColor = Theme.TextLight;
            subtitleLabel.Font = Theme.CreateFont(10F);

            _lastUpdatedLabel.ForeColor = Color.FromArgb(100, 116, 139);
            _lastUpdatedLabel.Font = Theme.CreateFont(9F);

            statsTitle.ForeColor = Theme.TextLight;
            statsTitle.Font = Theme.CreateFont(9F, FontStyle.Bold);

            _headerAmountLabel.ForeColor = Theme.TextDark;
            _headerAmountLabel.Font = Theme.CreateFont(13F, FontStyle.Bold);

            _headerRatioLabel.ForeColor = Theme.TextLight;
            _headerRatioLabel.Font = Theme.CreateFont(9F);

            _gridTitleLabel.ForeColor = Theme.TextDark;
            _gridTitleLabel.Font = Theme.CreateFont(12F, FontStyle.Bold);
        }

        private static void ApplySummaryCardTheme(Panel card, Label title, Label value, Label subtitle)
        {
            card.BackColor = Color.White;
            title.ForeColor = Theme.TextLight;
            title.Font = Theme.CreateFont(9.5F, FontStyle.Bold);

            value.ForeColor = Theme.TextDark;
            value.Font = Theme.CreateFont(15F, FontStyle.Bold);

            subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            subtitle.Font = Theme.CreateFont(8.8F);
        }

        private void ConfigureGridLogic()
        {
            ConfigureBaseGrid(_grid);

            if (_grid.Columns["Status"] is DataGridViewColumn statusColumn)
            {
                statusColumn.FillWeight = 72;
            }

            _grid.CellPainting -= PaintStatusBadge;
            _grid.CellPainting += PaintStatusBadge;
        }

        private void LoadDashboardData()
        {
            var students = AppServices.Repository.GetStudents();
            var employees = AppServices.Repository.GetEmployees();
            var invoices = AppServices.Repository.GetInvoices();

            int acceptedCount = students.Count(s => string.Equals(s.AdmissionStatus, "مقبول", StringComparison.Ordinal));
            int pendingStudents = Math.Max(0, students.Count - acceptedCount);

            int paidCount = invoices.Count(i => string.Equals(i.Status, "مدفوع", StringComparison.Ordinal));
            int unpaidCount = Math.Max(0, invoices.Count - paidCount);
            int paidRatio = invoices.Count == 0
                ? 0
                : (int)Math.Round((double)paidCount / invoices.Count * 100, MidpointRounding.AwayFromZero);

            decimal currentMonthCollected = invoices
                .Where(i =>
                    string.Equals(i.Status, "مدفوع", StringComparison.Ordinal)
                    && i.InvoiceDate.Month == DateTime.Today.Month
                    && i.InvoiceDate.Year == DateTime.Today.Year)
                .Sum(i => i.Amount);

            decimal pendingAmount = invoices
                .Where(i => !string.Equals(i.Status, "مدفوع", StringComparison.Ordinal))
                .Sum(i => i.Amount);

            _lastUpdatedLabel.Text = $"آخر تحديث: {DateTime.Now:yyyy/MM/dd HH:mm}";
            _headerAmountLabel.Text = FormatCurrency(currentMonthCollected);
            _headerRatioLabel.Text = invoices.Count == 0
                ? "لا توجد فواتير مسجلة"
                : $"نسبة السداد: {paidRatio}%   ({paidCount:N0}/{invoices.Count:N0})";

            _lblStudentsValue.Text = students.Count.ToString("N0", CultureInfo.InvariantCulture);
            _lblStudentsSubtitle.Text = $"{acceptedCount:N0} مقبول - {pendingStudents:N0} قيد الإجراء";

            _lblEmployeesValue.Text = employees.Count.ToString("N0", CultureInfo.InvariantCulture);
            _lblEmployeesSubtitle.Text = "المعلمين والإداريين المسجلين";

            _lblInvoicesValue.Text = invoices.Count.ToString("N0", CultureInfo.InvariantCulture);
            _lblInvoicesSubtitle.Text = $"{paidCount:N0} مدفوعة - {unpaidCount:N0} غير مدفوعة";

            _lblPendingValue.Text = FormatCurrency(pendingAmount);
            _lblPendingSubtitle.Text = "إجمالي المبالغ غير المحصلة";

            ApplyCardsResponsiveWidth();

            _grid.Rows.Clear();
            foreach (var student in students.OrderByDescending(s => s.CreatedAt).Take(8))
            {
                string level = string.IsNullOrWhiteSpace(student.Level) ? "غير محدد" : student.Level;
                string className = string.IsNullOrWhiteSpace(student.ClassName) ? "-" : student.ClassName;
                string status = string.IsNullOrWhiteSpace(student.AdmissionStatus) ? "قيد المراجعة" : student.AdmissionStatus;

                _grid.Rows.Add(
                    student.FullName,
                    $"{level} / الصف {className}",
                    student.CreatedAt.ToString("yyyy-MM-dd"),
                    status);
            }

            int shown = Math.Min(8, students.Count);
            _gridTitleLabel.Text = students.Count == 0
                ? "أحدث عمليات التسجيل"
                : $"أحدث عمليات التسجيل ({shown:N0}/{students.Count:N0})";

            _grid.ClearSelection();
            _grid.CurrentCell = null;
        }

        private void ApplyCardsResponsiveWidth()
        {
            if (_cardsLayout.Controls.Count == 0) return;

            int availableWidth = Math.Max(320, _cardsLayout.ClientSize.Width - 16);
            int cardsPerRow = availableWidth >= 1160 ? 4 : availableWidth >= 760 ? 2 : 1;
            int cardWidth = Math.Max(248, availableWidth / cardsPerRow - 10);
            int cardHeight = cardsPerRow == 1 ? 118 : 112;

            foreach (Control card in _cardsLayout.Controls)
            {
                card.Width = cardWidth;
                card.Height = cardHeight;
            }
        }

        private static string FormatCurrency(decimal value)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:N0} ريال", value);
        }

        private static void ConfigureBaseGrid(DataGridView grid)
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
            grid.RowTemplate.Height = 44;
            grid.GridColor = Theme.CardBorderColor;
            grid.RightToLeft = RightToLeft.Yes;
            grid.ShowCellToolTips = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextLight;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.CreateFont(10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 12, 8, 12);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            grid.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            grid.DefaultCellStyle.ForeColor = Theme.TextDark;
            grid.DefaultCellStyle.Font = Theme.CreateFont(10F);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        }

        private void PaintStatusBadge(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                Theme.PaintStatusBadge(sender, e);
            }
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * واجهة لوحة التحكم الرئيسية (Dashboard). تعرض إحصائيات عامة وسريعة (مثل عدد الطلاب والموظفين).
 * ==========================================================
 */

