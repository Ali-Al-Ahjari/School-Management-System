using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class AddEmployeeForm : ThemedForm
    {
        public AddEmployeeForm()
        {
            // هذه الدالة تقرأ التصميم من ملف Designer
            InitializeComponent();

            // تطبيق الألوان المخصصة (يُفضل وضعها هنا لكي لا تُعطل شاشة التصميم)
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                return;
            }
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;
            lblName.ForeColor = Theme.TextLight;
            lblJob.ForeColor = Theme.TextLight;
            lblSalary.ForeColor = Theme.TextLight;
            lblJoin.ForeColor = Theme.TextLight;
            lblStatus.ForeColor = Theme.TextLight;
            btnCancel.ForeColor = Theme.TextDark;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveEmployee(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم الموظف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryParseMoney(_txtBaseSalary.Text, out decimal baseSalary) || baseSalary <= 0m)
            {
                MessageBox.Show("الرجاء إدخال راتب أساسي صحيح أكبر من صفر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppServices.Repository.AddEmployee(new NewEmployeeInput(
                    _txtName.Text,
                    _txtJob.Text,
                    _dtpJoin.Value.Date,
                    _cmbStatus.Text,
                    decimal.Round(baseSalary, 2)));

                MessageBox.Show("تمت إضافة الموظف بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حفظ الموظف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool TryParseMoney(string value, out decimal amount)
        {
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out amount) ||
                   decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
        }
    }
}

/*
 * ==========================================================
 * ملخص شرح الملف:
 * هذا الملف (AddEmployeeForm) يمثل نافذة منبثقة مخصصة لإضافة موظف 
 * جديد إلى النظام. يحتوي على حقول إدخال لاسم الموظف، المسمى الوظيفي، 
 * والراتب الأساسي ومعلومات أخرى. يتم التحقق من صحة المدخلات (مثل التأكد 
 * من كتابة الراتب كرقم صحيح) قبل حفظها في قاعدة البيانات عبر الـ Repository.
 * ==========================================================
 */
