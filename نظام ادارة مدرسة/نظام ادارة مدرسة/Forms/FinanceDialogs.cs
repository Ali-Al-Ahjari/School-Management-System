using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;

namespace نظام_ادارة_مدرسة.Forms
{
    internal sealed class DefineInstallmentForm : ThemedForm
    {
        private readonly ComboBox _studentCombo = new();
        private readonly NumericUpDown _amountInput = new();
        private readonly DateTimePicker _dueDatePicker = new();

        public DefineInstallmentForm(IReadOnlyList<StudentLookupItem> students)
        {
            Text = "تحديد قسط";
            FinanceDialogLayout.BuildDialogLayout(this, "حفظ");

            _studentCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _studentCombo.DataSource = students.ToList();
            _studentCombo.DisplayMember = nameof(StudentLookupItem.DisplayName);
            _studentCombo.ValueMember = nameof(StudentLookupItem.Id);

            _amountInput.DecimalPlaces = 2;
            _amountInput.Maximum = 100000000;
            _amountInput.Minimum = 1;
            _amountInput.Value = 1000;

            _dueDatePicker.Format = DateTimePickerFormat.Short;
            _dueDatePicker.Value = DateTime.Today.AddMonths(1);

            FinanceDialogLayout.ConfigureDialog(this,
                ("الطالب", _studentCombo),
                ("المبلغ", _amountInput),
                ("تاريخ الاستحقاق", _dueDatePicker));
        }

        public int? SelectedStudentId => _studentCombo.SelectedItem is StudentLookupItem student ? student.Id : null;

        public string SelectedStudentName => _studentCombo.SelectedItem is StudentLookupItem student ? student.DisplayName : string.Empty;

        public decimal AmountDue => _amountInput.Value;

        public DateTime DueDate => _dueDatePicker.Value.Date;

    }

    internal sealed class CollectInstallmentForm : ThemedForm
    {
        private sealed record InstallmentItem(int Id, string Label, decimal RemainingAmount)
        {
            public override string ToString() => Label;
        }

        private readonly ComboBox _installmentCombo = new();
        private readonly NumericUpDown _paymentInput = new();
        private readonly DateTimePicker _paymentDatePicker = new();
        private readonly List<InstallmentItem> _items;

        public CollectInstallmentForm(IReadOnlyList<TuitionInstallment> installments)
        {
            Text = "تحصيل قسط";
            FinanceDialogLayout.BuildDialogLayout(this, "تحصيل");

            _items = installments
                .Select(item => new InstallmentItem(
                    item.Id,
                    $"{item.InstallmentNumber} - {item.StudentName} - المتبقي {item.RemainingAmount:N0} ريال",
                    item.RemainingAmount))
                .ToList();

            _installmentCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _installmentCombo.DataSource = _items;
            _installmentCombo.SelectedIndexChanged += (_, _) => UpdateSuggestedAmount();

            _paymentInput.DecimalPlaces = 2;
            _paymentInput.Maximum = 100000000;
            _paymentInput.Minimum = 1;

            _paymentDatePicker.Format = DateTimePickerFormat.Short;
            _paymentDatePicker.Value = DateTime.Today;

            FinanceDialogLayout.ConfigureDialog(this,
                ("القسط", _installmentCombo),
                ("المبلغ المحصل", _paymentInput),
                ("تاريخ التحصيل", _paymentDatePicker));

            UpdateSuggestedAmount();
        }

        public int SelectedInstallmentId => _installmentCombo.SelectedItem is InstallmentItem item ? item.Id : 0;

        public decimal PaymentAmount => _paymentInput.Value;

        public DateTime PaymentDate => _paymentDatePicker.Value.Date;

        private void UpdateSuggestedAmount()
        {
            if (_installmentCombo.SelectedItem is not InstallmentItem item)
            {
                return;
            }

            decimal maxAllowed = Math.Max(item.RemainingAmount, 1m);
            _paymentInput.Maximum = maxAllowed;
            _paymentInput.Value = Math.Min(maxAllowed, item.RemainingAmount <= 0m ? 1m : item.RemainingAmount);
        }
    }

    internal sealed class IssueVoucherForm : ThemedForm
    {
        private readonly ComboBox _typeCombo = new();
        private readonly TextBox _partyText = new();
        private readonly TextBox _descriptionText = new();
        private readonly NumericUpDown _amountInput = new();
        private readonly DateTimePicker _datePicker = new();

        public IssueVoucherForm()
        {
            Text = "إصدار سند";
            FinanceDialogLayout.BuildDialogLayout(this, "إصدار");

            _typeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _typeCombo.Items.AddRange(new object[] { "قبض", "صرف" });
            _typeCombo.SelectedIndex = 0;

            _amountInput.DecimalPlaces = 2;
            _amountInput.Maximum = 100000000;
            _amountInput.Minimum = 1;
            _amountInput.Value = 500;

            _datePicker.Format = DateTimePickerFormat.Short;
            _datePicker.Value = DateTime.Today;

            FinanceDialogLayout.ConfigureDialog(this,
                ("نوع السند", _typeCombo),
                ("الجهة", _partyText),
                ("البيان", _descriptionText),
                ("المبلغ", _amountInput),
                ("التاريخ", _datePicker));
        }

        public string VoucherTypeText => _typeCombo.Text.Trim();

        public string PartyName => _partyText.Text.Trim();

        public string DescriptionText => string.IsNullOrWhiteSpace(_descriptionText.Text) ? "-" : _descriptionText.Text.Trim();

        public decimal Amount => _amountInput.Value;

        public DateTime VoucherDate => _datePicker.Value.Date;
    }

    internal sealed class PayrollCalculationForm : ThemedForm
    {
        private readonly DateTimePicker _monthPicker = new();
        private readonly NumericUpDown _allowanceInput = new();
        private readonly NumericUpDown _deductionInput = new();

        public PayrollCalculationForm()
        {
            Text = "احتساب الرواتب";
            FinanceDialogLayout.BuildDialogLayout(this, "احتساب");

            _monthPicker.Format = DateTimePickerFormat.Custom;
            _monthPicker.CustomFormat = "yyyy-MM";
            _monthPicker.ShowUpDown = true;
            _monthPicker.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            _allowanceInput.DecimalPlaces = 2;
            _allowanceInput.Maximum = 100;
            _allowanceInput.Value = 10;

            _deductionInput.DecimalPlaces = 2;
            _deductionInput.Maximum = 100;
            _deductionInput.Value = 3;

            FinanceDialogLayout.ConfigureDialog(this,
                ("شهر الراتب", _monthPicker),
                ("نسبة البدلات", _allowanceInput),
                ("نسبة الاستقطاعات", _deductionInput));
        }

        public DateTime PayrollMonth => new(_monthPicker.Value.Year, _monthPicker.Value.Month, 1);

        public decimal AllowancePercent => _allowanceInput.Value;

        public decimal DeductionPercent => _deductionInput.Value;
    }

    internal static class FinanceDialogLayout
    {
        public static void BuildDialogLayout(Form form, string confirmText)
        {
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.MinimizeBox = false;
            form.MinimumSize = new Size(400, 450);
            form.ClientSize = new Size(450, 500);
            form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = true;
            form.BackColor = Theme.BackgroundColor;
            form.Font = Theme.CreateFont(10F);

            Button cancelButton = new()
            {
                Text = "إلغاء",
                DialogResult = DialogResult.Cancel,
                Width = 110,
                Height = 42,
                BackColor = Color.FromArgb(226, 232, 240),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.CreateFont(11F, FontStyle.Bold)
            };
            cancelButton.FlatAppearance.BorderSize = 0;

            Button confirmButton = new()
            {
                Text = confirmText,
                DialogResult = DialogResult.OK,
                Width = 140,
                Height = 42,
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.CreateFont(11F, FontStyle.Bold)
            };
            confirmButton.FlatAppearance.BorderSize = 0;

            form.AcceptButton = confirmButton;
            form.CancelButton = cancelButton;

            form.Tag = new Button[] { confirmButton, cancelButton };
        }

        public static void ConfigureDialog(Form form, params (string Label, Control Control)[] fields)
        {
            form.Controls.Clear();

            var buttons = (Button[])form.Tag!;
            var confirmButton = buttons[0];
            var cancelButton = buttons[1];

            TableLayoutPanel root = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(20)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lblTitle = new()
            {
                Text = form.Text,
                Dock = DockStyle.Fill,
                Font = Theme.CreateFont(16F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 10),
                Height = 55,
                ForeColor = Theme.TextDark
            };

            TableLayoutPanel fieldsPanel = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                AutoScroll = true
            };
            fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            int rowIndex = 0;
            foreach ((string labelText, Control control) in fields)
            {
                TableLayoutPanel rowPanel = new()
                {
                    Dock = DockStyle.Top,
                    ColumnCount = 1,
                    RowCount = 2,
                    AutoSize = true,
                    Margin = new Padding(0, 0, 0, 12)
                };
                rowPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                rowPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                rowPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                Label label = new()
                {
                    Text = labelText,
                    Dock = DockStyle.Top,
                    Font = Theme.CreateFont(10F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = new Padding(0),
                    Height = 24,
                    ForeColor = Theme.TextLight
                };

                control.Dock = DockStyle.Top;
                control.Margin = new Padding(0);

                if (control is TextBox textBox)
                {
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.Font = Theme.CreateFont(11F);
                }
                else if (control is ComboBox comboBox)
                {
                    if (comboBox.FlatStyle == FlatStyle.Standard)
                        comboBox.FlatStyle = FlatStyle.Flat;
                    comboBox.Font = Theme.CreateFont(11F);
                }
                else if (control is NumericUpDown num)
                {
                    num.Font = Theme.CreateFont(11F);
                }
                else if (control is DateTimePicker dtp)
                {
                    dtp.Font = Theme.CreateFont(11F);
                }

                rowPanel.Controls.Add(label, 0, 0);
                rowPanel.Controls.Add(control, 0, 1);

                fieldsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                fieldsPanel.Controls.Add(rowPanel, 0, rowIndex);
                rowIndex++;
            }

            fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            fieldsPanel.RowCount = rowIndex + 1;

            FlowLayoutPanel actions = new()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 12, 0, 0),
                AutoSize = true,
                WrapContents = false
            };

            actions.Controls.Add(confirmButton);
            confirmButton.Margin = new Padding(0);
            actions.Controls.Add(cancelButton);
            cancelButton.Margin = new Padding(8, 0, 0, 0);

            root.Controls.Add(lblTitle, 0, 0);
            root.Controls.Add(fieldsPanel, 0, 1);
            root.Controls.Add(actions, 0, 2);

            form.Controls.Add(root);
            root.BringToFront();
        }
    }

}