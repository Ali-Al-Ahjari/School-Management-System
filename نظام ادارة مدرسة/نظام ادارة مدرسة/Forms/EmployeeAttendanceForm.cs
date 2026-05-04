using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class EmployeeAttendanceForm : ThemedForm
    {
        private List<Employee> _employees = new();

        public EmployeeAttendanceForm()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                return;
            }

            ConfigureGridLogic();
            LoadAttendance(DateTime.Today);
        }

        private void ApplyCustomTheme()
        {
            // نطبق الألوان هنا لتجنب أعطال شاشة التصميم
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;
            lblDate.ForeColor = Theme.TextLight;
            _lblSummary.ForeColor = Theme.TextDark;
            btnClose.ForeColor = Theme.TextDark;

            // إذا كانت RoundedPanel تحتوي على خاصية لون
            gridContainer.BackColor = Color.White;
        }

        private void ConfigureGridLogic()
        {
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            _grid.EnableHeadersVisualStyles = false;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeColumns = false;
            _grid.AllowUserToResizeRows = false;
            _grid.ReadOnly = false;
            _grid.RowHeadersVisible = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.RowTemplate.Height = 45;
            _grid.GridColor = Theme.CardBorderColor;
            _grid.RightToLeft = RightToLeft.Yes;

            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextLight;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 12, 10, 12);
            _grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            _grid.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            _grid.DefaultCellStyle.ForeColor = Theme.TextDark;
            _grid.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
            _grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            foreach (DataGridViewColumn column in _grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            if (_grid.Columns["EmployeeId"] is DataGridViewColumn employeeIdCol) employeeIdCol.Visible = false;
            if (_grid.Columns["EmployeeNumber"] is DataGridViewColumn employeeNumCol) employeeNumCol.ReadOnly = true;
            if (_grid.Columns["EmployeeName"] is DataGridViewColumn employeeNameCol) employeeNameCol.ReadOnly = true;
            if (_grid.Columns["JobTitle"] is DataGridViewColumn jobTitleCol) jobTitleCol.ReadOnly = true;
            if (_grid.Columns["Notes"] is DataGridViewColumn notesCol) notesCol.ReadOnly = false;

            _grid.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (_grid.IsCurrentCellDirty)
                {
                    _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };
            _grid.CellValueChanged += (s, e) => UpdateDraftSummary();
        }

        private void LoadAttendance(DateTime date)
        {
            _employees = AppServices.Repository.GetEmployees().OrderBy(x => x.FullName).ToList();
            IReadOnlyList<EmployeeAttendance> attendance = AppServices.Repository.GetEmployeeAttendanceByDate(date);
            Dictionary<int, EmployeeAttendance> attendanceByEmployeeId = attendance.ToDictionary(item => item.EmployeeId, item => item);

            _grid.Rows.Clear();
            foreach (Employee employee in _employees)
            {
                string status = "حاضر";
                string notes = string.Empty;
                if (attendanceByEmployeeId.TryGetValue(employee.Id, out EmployeeAttendance? savedRecord))
                {
                    status = savedRecord.Status;
                    notes = savedRecord.Notes;
                }
                else if (employee.Status == "إجازة")
                {
                    status = "إجازة";
                }

                _grid.Rows.Add(
                    employee.Id,
                    employee.EmployeeNumber,
                    employee.FullName,
                    employee.JobTitle,
                    status,
                    notes);
            }

            UpdateDraftSummary();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Dictionary<int, string> statuses = new();
            Dictionary<int, string> notes = new();

            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.Cells["EmployeeId"].Value is not int employeeId) continue;

                string status = row.Cells["Status"].Value?.ToString() ?? "حاضر";
                string note = row.Cells["Notes"].Value?.ToString() ?? string.Empty;

                statuses[employeeId] = status;
                notes[employeeId] = note;
            }

            AppServices.Repository.SaveEmployeeDailyAttendance(_dtpDate.Value.Date, statuses, notes);
            MessageBox.Show("تم حفظ حضور الموظفين بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnAllPresent_Click(object sender, EventArgs e) => MarkAll("حاضر");

        private void btnAllAbsent_Click(object sender, EventArgs e) => MarkAll("غياب");

        private void btnClose_Click(object sender, EventArgs e) => Close();

        private void dtpDate_ValueChanged(object sender, EventArgs e) => LoadAttendance(_dtpDate.Value.Date);

        private void MarkAll(string status)
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                row.Cells["Status"].Value = status;
            }
            UpdateDraftSummary();
        }

        private void UpdateDraftSummary()
        {
            int present = 0, absent = 0, leaves = 0, late = 0;

            foreach (DataGridViewRow row in _grid.Rows)
            {
                string value = row.Cells["Status"].Value?.ToString() ?? "حاضر";
                if (value == "حاضر") present++;
                else if (value == "غياب") absent++;
                else if (value == "إجازة") leaves++;
                else late++;
            }

            _lblSummary.Text = $"حاضر: {present} | غياب: {absent} | إجازة: {leaves} | تأخر: {late}";
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * هذا الملف (EmployeeAttendanceForm) مشابه لنموذج حضور الطلاب، 
 * ولكنه مخصص لتسجيل وإدارة الحضور والانصراف الخاص بالموظفين في النظام. 
 * يُتيح تحديث حالة كل موظف (حاضر، غائب، تأخير، إجازة) وتخزينها، 
 * كما تُعرض ملخصات للحضور بناءً على التاريخ المُختار.
 * ==========================================================
 */

