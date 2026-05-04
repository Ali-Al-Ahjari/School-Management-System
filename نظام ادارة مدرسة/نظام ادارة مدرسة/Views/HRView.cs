using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Forms;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class HRView : ThemedView
    {
        public HRView()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                ConfigureAllGrids();
                LoadDesignTimePreview();
                return;
            }

            Load += (_, _) => ApplyCustomTheme();
            ConfigureAllGrids();
            LoadData();
        }

        private void LoadDesignTimePreview()
        {
            _lblTotalEmployees.Text = "48";
            _lblPresentToday.Text = "42";
            _lblAbsentToday.Text = "3";
            _lblOnLeave.Text = "3";

            _employeesGrid.Rows.Clear();
            _employeesGrid.Rows.Add("EMP-001", "محمد سعيد", "معلم رياضيات", "2022-09-01", "25,000 ريال", "على رأس العمل");
            _employeesGrid.Rows.Add("EMP-014", "نوف أحمد", "إدارية", "2023-01-15", "18,000 ريال", "على رأس العمل");

            _attendanceGrid.Rows.Clear();
            _attendanceGrid.Rows.Add("2026-03-22", "EMP-001", "محمد سعيد", "معلم رياضيات", "حاضر", "-");
            _attendanceGrid.Rows.Add("2026-03-22", "EMP-009", "خالد عمر", "مشرف", "غياب", "بعذر");

            _leavesGrid.Rows.Clear();
            _leavesGrid.Rows.Add("EMP-021", "سمر علي", "سنوية", "2026-03-18", "2026-03-24", "7 يوم", "معتمدة", "إجازة مخططة");

            _employeesGrid.ClearSelection();
            _attendanceGrid.ClearSelection();
            _leavesGrid.ClearSelection();
        }

        private void ConfigureAllGrids()
        {
            ConfigureBaseGrid(_employeesGrid, Color.FromArgb(209, 250, 229));
            _employeesGrid.CellFormatting -= EmployeesGrid_CellFormatting;
            _employeesGrid.CellFormatting += EmployeesGrid_CellFormatting;

            ConfigureBaseGrid(_attendanceGrid, Color.FromArgb(219, 234, 254));
            _attendanceGrid.CellFormatting -= AttendanceGrid_CellFormatting;
            _attendanceGrid.CellFormatting += AttendanceGrid_CellFormatting;

            ConfigureBaseGrid(_leavesGrid, Color.FromArgb(254, 243, 199));
            _leavesGrid.CellFormatting -= LeavesGrid_CellFormatting;
            _leavesGrid.CellFormatting += LeavesGrid_CellFormatting;
        }

        private static void ConfigureBaseGrid(DataGridView grid, Color selectionColor) =>
            ViewStyleHelper.ConfigureReadOnlyGrid(
                grid,
                selectionColor,
                fontSize: 10.5F,
                rowHeight: 45,
                headerPadding: new Padding(10, 12, 10, 12),
                cellPadding: new Padding(8, 0, 8, 0));

        private static void FormatStatusCell(DataGridView grid, DataGridViewCellFormattingEventArgs e, string statusColumnName)
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != statusColumnName || e.Value == null)
            {
                return;
            }

            string status = e.Value.ToString() ?? string.Empty;
            if (status == "حاضر" || status == "معتمدة" || status == "على رأس العمل")
            {
                e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                e.CellStyle.BackColor = Color.FromArgb(240, 253, 244);
            }
            else if (status == "غياب" || status == "مرفوضة" || status == "منقطع")
            {
                e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
            }
            else
            {
                e.CellStyle.ForeColor = Color.FromArgb(133, 77, 14);
                e.CellStyle.BackColor = Color.FromArgb(254, 249, 195);
            }
        }

        private void EmployeesGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) =>
            FormatStatusCell(_employeesGrid, e, "Status");

        private void AttendanceGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) =>
            FormatStatusCell(_attendanceGrid, e, "Status");

        private void LeavesGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) =>
            FormatStatusCell(_leavesGrid, e, "ApprovalStatus");

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            using AddEmployeeForm form = new AddEmployeeForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            using EmployeeAttendanceForm form = new EmployeeAttendanceForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnLeave_Click(object sender, EventArgs e)
        {
            using LeaveForm form = new LeaveForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void LoadData()
        {
            var employees = AppServices.Repository.GetEmployees();
            var todayAttendance = AppServices.Repository.GetEmployeeAttendanceByDate(DateTime.Today);
            var attendanceHistory = AppServices.Repository.GetEmployeeAttendanceHistory(500);
            var leaves = AppServices.Repository.GetEmployeeLeaves();

            _employeesGrid.Rows.Clear();
            foreach (var employee in employees)
            {
                _employeesGrid.Rows.Add(
                    employee.EmployeeNumber,
                    employee.FullName,
                    employee.JobTitle,
                    employee.JoinDate.ToString("yyyy-MM-dd"),
                    string.Format(CultureInfo.InvariantCulture, "{0:N0} ريال", employee.BaseSalary),
                    employee.Status);
            }

            _attendanceGrid.Rows.Clear();
            foreach (var attendance in attendanceHistory)
            {
                _attendanceGrid.Rows.Add(
                    attendance.AttendanceDate.ToString("yyyy-MM-dd"),
                    attendance.EmployeeNumber,
                    attendance.EmployeeName,
                    attendance.JobTitle,
                    attendance.Status,
                    attendance.Notes);
            }

            _leavesGrid.Rows.Clear();
            foreach (var leave in leaves)
            {
                int duration = (leave.EndDate.Date - leave.StartDate.Date).Days + 1;
                _leavesGrid.Rows.Add(
                    leave.EmployeeNumber,
                    leave.EmployeeName,
                    leave.LeaveType,
                    leave.StartDate.ToString("yyyy-MM-dd"),
                    leave.EndDate.ToString("yyyy-MM-dd"),
                    $"{duration} يوم",
                    leave.ApprovalStatus,
                    leave.Notes);
            }

            _lblTotalEmployees.Text = employees.Count.ToString();
            _lblPresentToday.Text = todayAttendance.Count(x => x.Status == "حاضر").ToString();
            _lblAbsentToday.Text = todayAttendance.Count(x => x.Status == "غياب").ToString();
            _lblOnLeave.Text = AppServices.Repository.GetEmployeesOnLeaveCount(DateTime.Today).ToString();
        }

        private void _lblTotalEmployees_Click(object sender, EventArgs e)
        {

        }
    }
}