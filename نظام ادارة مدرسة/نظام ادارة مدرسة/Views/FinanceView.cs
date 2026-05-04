using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Forms;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class FinanceView : ThemedView
    {
        public FinanceView()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                ConfigureAllGrids();
                LoadDesignTimePreview();
                return;
            }

            ConfigureAllGrids();
            LoadFinanceData();
        }

        private void LoadDesignTimePreview()
        {
            _lblTotalFees.Text = "120,000 ريال";
            _lblCollected.Text = "74,000 ريال";
            _lblRemaining.Text = "46,000 ريال";
            _lblReceipts.Text = "81,000 ريال";
            _lblPayments.Text = "18,000 ريال";

            _installmentsGrid.Rows.Clear();
            _installmentsGrid.Rows.Add("001", "أحمد علي", "12,000 ريال", "8,000 ريال", "4,000 ريال", "2026-04-01", "2026-03-10", "مدفوع جزئيًا");
            _installmentsGrid.Rows.Add("002", "سارة خالد", "10,000 ريال", "10,000 ريال", "0 ريال", "2026-03-01", "2026-03-01", "مسدد");

            _vouchersGrid.Rows.Clear();
            _vouchersGrid.Rows.Add("V-1201", "قبض", "ولي أمر أحمد علي", "سداد قسط", "8,000 ريال", "2026-03-10");
            _vouchersGrid.Rows.Add("V-2203", "صرف", "مورد القرطاسية", "شراء مستلزمات", "2,500 ريال", "2026-03-11");

            _payrollGrid.Rows.Clear();
            _payrollGrid.Rows.Add("P-2026-03", "2026-03", "EMP-001", "محمد سعيد", "معلم رياضيات", "25,000 ريال", "2,500 ريال", "750 ريال", "26,750 ريال", "2026-03-20");
            _payrollGrid.Rows.Add("P-2026-03", "2026-03", "EMP-014", "نوف أحمد", "إدارية", "18,000 ريال", "1,800 ريال", "540 ريال", "19,260 ريال", "2026-03-20");

            _installmentsGrid.ClearSelection();
            _vouchersGrid.ClearSelection();
            _payrollGrid.ClearSelection();
        }

        private void ConfigureAllGrids()
        {
            ConfigureGrid(_installmentsGrid);
            _installmentsGrid.CellFormatting -= InstallmentsGrid_CellFormatting;
            _installmentsGrid.CellFormatting += InstallmentsGrid_CellFormatting;

            ConfigureGrid(_vouchersGrid);
            _vouchersGrid.CellFormatting -= VouchersGrid_CellFormatting;
            _vouchersGrid.CellFormatting += VouchersGrid_CellFormatting;

            ConfigureGrid(_payrollGrid);
        }

        private static void ConfigureGrid(DataGridView grid) =>
            ViewStyleHelper.ConfigureReadOnlyGrid(
                grid,
                Color.FromArgb(239, 246, 255),
                fontSize: 10F,
                rowHeight: 46,
                headerPadding: new Padding(8, 12, 8, 12),
                cellPadding: new Padding(5, 0, 5, 0),
                clearColumns: false);

        private void LoadFinanceData()
        {
            IReadOnlyList<TuitionInstallment> installments = AppServices.Repository.GetTuitionInstallments();
            IReadOnlyList<Voucher> vouchers = AppServices.Repository.GetVouchers();
            IReadOnlyList<PayrollEntry> payrollEntries = AppServices.Repository.GetPayrollEntries();

            _installmentsGrid.Rows.Clear();
            foreach (TuitionInstallment installment in installments)
            {
                _installmentsGrid.Rows.Add(
                    installment.InstallmentNumber,
                    installment.StudentName,
                    FormatMoney(installment.AmountDue),
                    FormatMoney(installment.AmountPaid),
                    FormatMoney(installment.RemainingAmount),
                    installment.DueDate.ToString("yyyy-MM-dd"),
                    installment.LastPaymentDate?.ToString("yyyy-MM-dd") ?? "-",
                    installment.Status);
            }

            _vouchersGrid.Rows.Clear();
            foreach (Voucher voucher in vouchers)
            {
                _vouchersGrid.Rows.Add(
                    voucher.VoucherNumber,
                    voucher.VoucherType,
                    voucher.PartyName,
                    voucher.Description,
                    FormatMoney(voucher.Amount),
                    voucher.VoucherDate.ToString("yyyy-MM-dd"));
            }

            _payrollGrid.Rows.Clear();
            foreach (PayrollEntry payroll in payrollEntries)
            {
                _payrollGrid.Rows.Add(
                    payroll.PayrollNumber,
                    payroll.PayrollMonth.ToString("yyyy-MM"),
                    payroll.EmployeeNumber,
                    payroll.EmployeeName,
                    payroll.JobTitle,
                    FormatMoney(payroll.BasicSalary),
                    FormatMoney(payroll.Allowances),
                    FormatMoney(payroll.Deductions),
                    FormatMoney(payroll.NetSalary),
                    payroll.CalculatedOn.ToString("yyyy-MM-dd"));
            }

            decimal totalFees = installments.Sum(x => x.AmountDue);
            decimal totalCollected = installments.Sum(x => x.AmountPaid);
            decimal totalRemaining = installments.Sum(x => x.RemainingAmount);
            decimal totalReceipts = vouchers.Where(x => x.VoucherType == "قبض").Sum(x => x.Amount);
            decimal totalPayments = vouchers.Where(x => x.VoucherType == "صرف").Sum(x => x.Amount);

            _lblTotalFees.Text = FormatMoney(totalFees);
            _lblCollected.Text = FormatMoney(totalCollected);
            _lblRemaining.Text = FormatMoney(totalRemaining);
            _lblReceipts.Text = FormatMoney(totalReceipts);
            _lblPayments.Text = FormatMoney(totalPayments);
        }

        private static string FormatMoney(decimal amount)
        {
            return $"{amount:N0} ريال";
        }

        private void BtnDefineInstallment_Click(object? sender, EventArgs e)
        {
            tabs.SelectedTab = tabInstallments;

            IReadOnlyList<StudentLookupItem> studentsLookup = AppServices.Repository.GetStudentsLookup();
            if (studentsLookup.Count == 0)
            {
                MessageBox.Show("لا يوجد طلاب مسجلون لإضافة الأقساط.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using DefineInstallmentForm form = new DefineInstallmentForm(studentsLookup);
            if (form.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                AppServices.Repository.AddTuitionInstallment(new NewTuitionInstallmentInput(
                    form.SelectedStudentId,
                    form.SelectedStudentName,
                    form.AmountDue,
                    form.DueDate));

                LoadFinanceData();
                MessageBox.Show("تم تحديد القسط بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حفظ القسط: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCollectInstallment_Click(object? sender, EventArgs e)
        {
            tabs.SelectedTab = tabInstallments;

            var pendingInstallments = AppServices.Repository
                .GetTuitionInstallments()
                .Where(x => x.RemainingAmount > 0m)
                .ToList();

            if (pendingInstallments.Count == 0)
            {
                MessageBox.Show("لا توجد أقساط مستحقة للتحصيل حاليًا.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using CollectInstallmentForm form = new CollectInstallmentForm(pendingInstallments);
            if (form.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            bool success = AppServices.Repository.CollectInstallmentPayment(
                new CollectInstallmentPaymentInput(
                    form.SelectedInstallmentId,
                    form.PaymentAmount,
                    form.PaymentDate),
                out string errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadFinanceData();
            MessageBox.Show("تم تحصيل القسط وإصدار سند قبض تلقائيًا.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnIssueVoucher_Click(object? sender, EventArgs e)
        {
            tabs.SelectedTab = tabVouchers;

            using IssueVoucherForm form = new IssueVoucherForm();
            if (form.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                AppServices.Repository.AddVoucher(new NewVoucherInput(
                    form.VoucherTypeText,
                    form.PartyName,
                    form.DescriptionText,
                    form.Amount,
                    form.VoucherDate,
                    null));

                LoadFinanceData();
                MessageBox.Show("تم إصدار السند بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر إصدار السند: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCalcPayroll_Click(object? sender, EventArgs e)
        {
            tabs.SelectedTab = tabPayroll;

            using PayrollCalculationForm form = new PayrollCalculationForm();
            if (form.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                int count = AppServices.Repository.CalculatePayroll(
                    form.PayrollMonth,
                    form.AllowancePercent,
                    form.DeductionPercent);

                LoadFinanceData();
                MessageBox.Show($"تم احتساب رواتب {count} موظف.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر احتساب الرواتب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InstallmentsGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || _installmentsGrid.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            string status = e.Value?.ToString() ?? string.Empty;
            if (status == "مسدد")
            {
                ViewStyleHelper.ApplyBadgeStyle(e, Color.FromArgb(220, 252, 231), Color.FromArgb(22, 163, 74));
                return;
            }

            if (status == "مدفوع جزئيًا")
            {
                ViewStyleHelper.ApplyBadgeStyle(e, Color.FromArgb(254, 249, 195), Color.FromArgb(202, 138, 4));
                return;
            }

            ViewStyleHelper.ApplyBadgeStyle(e, Color.FromArgb(254, 226, 226), Color.FromArgb(220, 38, 38));
        }

        private void VouchersGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || _vouchersGrid.Columns[e.ColumnIndex].Name != "Type")
            {
                return;
            }

            string type = e.Value?.ToString() ?? string.Empty;
            if (type == "قبض")
            {
                ViewStyleHelper.ApplyBadgeStyle(e, Color.FromArgb(220, 252, 231), Color.FromArgb(22, 163, 74));
                return;
            }

            ViewStyleHelper.ApplyBadgeStyle(e, Color.FromArgb(254, 226, 226), Color.FromArgb(220, 38, 38));
        }
    }
}

/*
 * ==========================================================
 * ملخص شرح الملف:
 * هذا الملف (FinanceView) يُمثل الشاشة أو الواجهة الرسومية لقسم الإدارة المالية.
 * يهتم بعرض الأقساط المدرسية، سندات القبض والصرف، ورواتب الموظفين في جداول (DataGrids).
 * يحتوي على أكواد لربط الأزرار وإظهار النوافذ المنبثقة لإضافة الأقساط وتحصيلها، 
 * إصدار السندات، وحساب الرواتب اعتماداً على قاعدة البيانات. 
 * يهتم أيضاً بتنسيق الألوان وإظهار حالات الدفع (مثل: مدفوع، غير مسدد).
 * ==========================================================
 */

