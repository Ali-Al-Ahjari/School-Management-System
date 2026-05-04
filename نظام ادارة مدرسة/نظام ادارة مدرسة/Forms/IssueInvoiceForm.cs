using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class IssueInvoiceForm : ThemedForm
    {
        private List<StudentLookupItem> _students = new();

        public IssueInvoiceForm()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                return;
            }

            ConfigureInputsLogic();
            LoadStudents();
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;

            lblStudent.ForeColor = Theme.TextLight;
            lblAmount.ForeColor = Theme.TextLight;
            lblDate.ForeColor = Theme.TextLight;
            lblStatus.ForeColor = Theme.TextLight;

            btnCancel.ForeColor = Theme.TextDark;
        }

        private void ConfigureInputsLogic()
        {
            _dtpDate.Value = DateTime.Today;
            if (_cmbStatus.Items.Count > 0) _cmbStatus.SelectedIndex = 0;
        }

        private void LoadStudents()
        {
            _students = AppServices.Repository.GetStudentsLookup().ToList();

            _cmbStudent.DataSource = null;
            _cmbStudent.DataSource = _students;
            _cmbStudent.DisplayMember = nameof(StudentLookupItem.DisplayName);
            _cmbStudent.ValueMember = nameof(StudentLookupItem.Id);

            if (_students.Count == 0)
            {
                _cmbStudent.Text = "لا يوجد طلاب";
                _cmbStudent.Enabled = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_students.Count == 0)
            {
                MessageBox.Show("لا يمكن إصدار فاتورة بدون طلاب مسجلين", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryParseAmount(_txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("الرجاء إدخال مبلغ صحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_cmbStudent.SelectedItem is not StudentLookupItem student)
            {
                MessageBox.Show("الرجاء اختيار طالب", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppServices.Repository.AddInvoice(new NewInvoiceInput(
                    student.Id,
                    student.DisplayName,
                    amount,
                    _dtpDate.Value.Date,
                    _cmbStatus.Text));

                MessageBox.Show("تم إصدار الفاتورة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر إصدار الفاتورة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private static bool TryParseAmount(string text, out decimal amount)
        {
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out amount)
                || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * هذا الملف (IssueInvoiceForm) يُمثل النـافذة المخصصة لإصدار فاتورة 
 * مالية لطالب معين. يحتوي على منسدلة لاختيار الطالب وحقول لكتابة 
 * المبلغ المطلوب والتاريخ. عند الحفظ، يتم التخزين كفاتورة مُستحقة، 
 * ليتمكن قسم المالية من تسويتها أو إدارتها لاحقاً.
 * ==========================================================
 */

