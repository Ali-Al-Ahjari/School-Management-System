using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class AttendanceForm : ThemedForm
    {
        private List<Student> _students = new();

        public AttendanceForm()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                return;
            }

            ConfigureGridLogic();
            LoadAttendanceForDate(DateTime.Today);
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;
            lblDate.ForeColor = Theme.TextLight;
            _lblSummary.ForeColor = Theme.TextDark;
            btnClose.ForeColor = Theme.TextDark;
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

            if (_grid.Columns["StudentId"] is DataGridViewColumn studentIdCol) studentIdCol.Visible = false;
            if (_grid.Columns["RegistrationNumber"] is DataGridViewColumn regNumCol) regNumCol.ReadOnly = true;
            if (_grid.Columns["StudentName"] is DataGridViewColumn studentNameCol) studentNameCol.ReadOnly = true;
            if (_grid.Columns["Level"] is DataGridViewColumn levelCol) levelCol.ReadOnly = true;
            if (_grid.Columns["Class"] is DataGridViewColumn classCol) classCol.ReadOnly = true;

            _grid.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (_grid.IsCurrentCellDirty)
                {
                    _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };
            _grid.CellValueChanged += (s, e) => UpdateDraftSummary();
        }

        private void LoadAttendanceForDate(DateTime date)
        {
            _students = AppServices.Repository.GetStudents().ToList();
            IReadOnlyList<StudentAttendance> attendance = AppServices.Repository.GetAttendanceByDate(date);
            Dictionary<int, bool> attendanceByStudentId = attendance.ToDictionary(item => item.StudentId, item => item.IsPresent);

            _grid.Rows.Clear();

            foreach (Student student in _students)
            {
                bool isPresent = true;
                if (attendanceByStudentId.TryGetValue(student.Id, out bool savedValue))
                {
                    isPresent = savedValue;
                }

                _grid.Rows.Add(
                    student.Id,
                    student.RegistrationNumber,
                    student.FullName,
                    student.Level,
                    student.ClassName,
                    isPresent);
            }

            int present = attendance.Count(item => item.IsPresent);
            int absent = attendance.Count(item => !item.IsPresent);
            int unrecorded = Math.Max(0, _students.Count - attendance.Count);
            _lblSummary.Text = $"مسجل: {attendance.Count} | حاضر: {present} | غائب: {absent} | غير مسجل: {unrecorded}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Dictionary<int, bool> attendanceByStudentId = new();

            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.Cells["StudentId"].Value is not int studentId) continue;
                bool isPresent = row.Cells["Present"].Value is bool value && value;
                attendanceByStudentId[studentId] = isPresent;
            }

            AppServices.Repository.SaveDailyAttendance(_dtpDate.Value.Date, attendanceByStudentId);
            MessageBox.Show("تم حفظ الحضور والغياب بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnAllPresent_Click(object sender, EventArgs e) => MarkAll(true);

        private void btnAllAbsent_Click(object sender, EventArgs e) => MarkAll(false);

        private void btnClose_Click(object sender, EventArgs e) => Close();

        private void dtpDate_ValueChanged(object sender, EventArgs e) => LoadAttendanceForDate(_dtpDate.Value.Date);

        private void MarkAll(bool isPresent)
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                row.Cells["Present"].Value = isPresent;
            }
            UpdateDraftSummary();
        }

        private void UpdateDraftSummary()
        {
            int present = _grid.Rows.Cast<DataGridViewRow>().Count(row => row.Cells["Present"].Value is bool value && value);
            int absent = _grid.Rows.Count - present;
            _lblSummary.Text = $"مسودة اليوم - حاضر: {present} | غائب: {absent}";
        }
    }
}

/*
 * ==========================================================
 * ملخص شرح الملف:
 * نافذة (AttendanceForm) تُستخدم لتسجيل وعرض الحضور والغياب اليومي للطلاب.
 * تقوم بجلب قائمة الطلاب من قاعدة البيانات وتعرضها في جدول (DataGrid)، 
 * مما يُمكن المستخدم من تحديد حالة كل طالب (حاضر أم غائب)، مع إمكانية 
 * حفظ التعديلات لتوثيقها بناءً على التاريخ المختار.
 * ==========================================================
 */

