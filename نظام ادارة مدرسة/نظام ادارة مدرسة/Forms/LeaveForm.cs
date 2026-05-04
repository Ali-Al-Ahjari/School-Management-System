using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class LeaveForm : ThemedForm
    {
        private List<Employee> _employees = new();

        public LeaveForm()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                return;
            }

            ConfigureInputsLogic();
            LoadEmployees();
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;

            lblEmployee.ForeColor = Theme.TextLight;
            lblLeaveType.ForeColor = Theme.TextLight;
            lblStart.ForeColor = Theme.TextLight;
            lblEnd.ForeColor = Theme.TextLight;
            lblApprovalStatus.ForeColor = Theme.TextLight;
            lblNotes.ForeColor = Theme.TextLight;

            btnCancel.ForeColor = Theme.TextDark;
        }

        private void ConfigureInputsLogic()
        {
            _dtpStart.Value = DateTime.Today;
            _dtpEnd.Value = DateTime.Today;

            if (_cmbLeaveType.Items.Count > 0) _cmbLeaveType.SelectedIndex = 0;
            if (_cmbApprovalStatus.Items.Count > 0) _cmbApprovalStatus.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            _employees = AppServices.Repository.GetEmployees().OrderBy(x => x.FullName).ToList();

            _cmbEmployee.DataSource = null;
            _cmbEmployee.DataSource = _employees;
            _cmbEmployee.DisplayMember = nameof(Employee.FullName);
            _cmbEmployee.ValueMember = nameof(Employee.Id);

            if (_employees.Count == 0)
            {
                _cmbEmployee.Text = "لا يوجد موظفون";
                _cmbEmployee.Enabled = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_employees.Count == 0 || _cmbEmployee.SelectedItem is not Employee employee)
            {
                MessageBox.Show("لا يوجد موظفون متاحون لتسجيل إجازة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_dtpEnd.Value.Date < _dtpStart.Value.Date)
            {
                MessageBox.Show("تاريخ نهاية الإجازة يجب أن يكون بعد تاريخ البداية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppServices.Repository.AddEmployeeLeave(new NewEmployeeLeaveInput(
                    employee.Id,
                    _cmbLeaveType.Text,
                    _dtpStart.Value.Date,
                    _dtpEnd.Value.Date,
                    _cmbApprovalStatus.Text,
                    _txtNotes.Text));

                MessageBox.Show("تم حفظ الإجازة بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حفظ الإجازة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * هذا الملف (LeaveForm) مخصص لتقديم وتسجيل إجازات الموظفين. 
 * يسمح باختيار الموظف، نوع الإجازة، تاريخ البداية والنهاية، وحالة القبول 
 * (مقبولة، معلقة، مرفوضة). يتم لاحقاً أخذ هذه البيانات في الحسبان 
 * عند التحضير وعند حساب الرواتب.
 * ==========================================================
 */

