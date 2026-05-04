using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Forms;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class StudentsView : ThemedView
    {
        private const string AdmissionStatusColumnName = "AdmissionStatus";
        private const string DocumentsCountColumnName = "DocumentsCount";
        private const string TodayAttendanceColumnName = "TodayAttendance";
        private const string ProfileActionColumnName = "ActionProfile";
        private const string AttendanceActionColumnName = "ActionAttendance";
        private const string ProfileActionText = "فتح الملف";
        private const string AttendanceActionText = "الحضور";

        private enum StudentsGridMode
        {
            StudentFiles,
            Attendance,
            Admissions
        }

        private StudentsGridMode _currentGridMode = StudentsGridMode.StudentFiles;

        public StudentsView()
        {
            InitializeComponent();
            ApplyCustomTheme();
            InitializeGridTabs();
            ConfigureGridLogic();

            if (IsInDesignMode)
            {
                LoadDesignTimePreview();
                return;
            }

            SetGridMode(StudentsGridMode.StudentFiles);
            LoadStudents();
        }

        private void InitializeGridTabs()
        {
            _gridTabs.Font = Theme.CreateFont(10.5F, FontStyle.Bold);
            _gridTabs.SelectedIndexChanged -= GridTabs_SelectedIndexChanged;
            _gridTabs.SelectedIndexChanged += GridTabs_SelectedIndexChanged;
        }

        private void GridTabs_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SetGridMode(_gridTabs.SelectedIndex switch
            {
                1 => StudentsGridMode.Attendance,
                2 => StudentsGridMode.Admissions,
                _ => StudentsGridMode.StudentFiles
            });
        }

        private void LoadDesignTimePreview()
        {
            _grid.Rows.Clear();
            _grid.Rows.Add(101, "2026-001", "أحمد علي", "الثانوية", "الأول", "علي محمد", "777000111", "مقبول", 4, "حاضر", "فتح الملف", "الحضور");
            _grid.Rows.Add(102, "2026-002", "سارة خالد", "المتوسطة", "الثالث", "خالد أحمد", "777000222", "قيد المراجعة", 2, "غير مسجل", "فتح الملف", "الحضور");
            _grid.Rows.Add(103, "2026-003", "ريم عبدالله", "الابتدائية", "السادس", "عبدالله صالح", "777000333", "مقبول", 5, "غائب", "فتح الملف", "الحضور");

            _lblSummary.Visible = true;
            _lblSummary.Text = "إجمالي الطلاب: 3 | المقبولون: 2 | حضور اليوم: 1 | غياب اليوم: 1 | غير مسجل: 1";
            _lblTotalStudentsCard.Text = "3";
            _lblAcceptedCard.Text = "2";
            _lblPresentCard.Text = "1";
            _lblAbsentCard.Text = "1";
            _lblUnrecordedCard.Text = "1";
            _gridTabs.SelectedIndex = 0;
            ApplyGridMode();
            _grid.ClearSelection();
        }

        private void ConfigureGridLogic()
        {
            ConfigureGridColumns();
            ConfigureGridBehavior();
            WireGridEvents();
            ApplyGridMode();
        }

        private void ConfigureGridColumns()
        {
            if (_grid.Columns["StudentId"] is DataGridViewColumn studentIdColumn)
            {
                studentIdColumn.Visible = false;
            }

            ViewStyleHelper.ConfigureActionColumn(_grid.Columns[ProfileActionColumnName], "ملف الطالب");
            ViewStyleHelper.ConfigureActionColumn(_grid.Columns[AttendanceActionColumnName], "الحضور");
        }

        private void ConfigureGridBehavior()
        {
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
        }

        private void WireGridEvents()
        {
            _grid.CellDoubleClick -= Grid_CellDoubleClick;
            _grid.CellDoubleClick += Grid_CellDoubleClick;

            _grid.CellContentClick -= Grid_CellContentClick;
            _grid.CellContentClick += Grid_CellContentClick;

            _grid.CellPainting -= PaintDecoratedCells;
            _grid.CellPainting += PaintDecoratedCells;
        }

        private void SetGridMode(StudentsGridMode mode)
        {
            _currentGridMode = mode;
            ApplyGridMode();

            int targetIndex = mode switch
            {
                StudentsGridMode.Attendance => 1,
                StudentsGridMode.Admissions => 2,
                _ => 0
            };

            if (_gridTabs.SelectedIndex != targetIndex)
            {
                _gridTabs.SelectedIndex = targetIndex;
            }
        }

        private void ApplyGridMode()
        {
            if (_grid.Columns.Count == 0)
            {
                return;
            }

            SetColumnVisible(AdmissionStatusColumnName, true);
            SetColumnVisible(DocumentsCountColumnName, true);
            SetColumnVisible(TodayAttendanceColumnName, true);
            SetColumnVisible(ProfileActionColumnName, true);
            SetColumnVisible(AttendanceActionColumnName, true);

            if (_currentGridMode == StudentsGridMode.Attendance)
            {
                SetColumnVisible(AdmissionStatusColumnName, false);
                SetColumnVisible(DocumentsCountColumnName, false);
                return;
            }

            if (_currentGridMode == StudentsGridMode.Admissions)
            {
                SetColumnVisible(TodayAttendanceColumnName, false);
                SetColumnVisible(AttendanceActionColumnName, false);
            }
        }

        private void SetColumnVisible(string columnName, bool visible)
        {
            if (_grid.Columns[columnName] is DataGridViewColumn column)
            {
                column.Visible = visible;
            }
        }

        private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string columnName = _grid.Columns[e.ColumnIndex].Name;
            _grid.ClearSelection();
            _grid.Rows[e.RowIndex].Selected = true;

            if (columnName == ProfileActionColumnName)
            {
                OpenStudentProfile();
                return;
            }

            if (columnName == AttendanceActionColumnName)
            {
                OpenAttendanceDialog();
            }
        }

        private void PaintDecoratedCells(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string columnName = _grid.Columns[e.ColumnIndex].Name;
            if (columnName == AdmissionStatusColumnName || columnName == TodayAttendanceColumnName)
            {
                Theme.PaintStatusBadge(sender, e);
                return;
            }

            if (columnName == ProfileActionColumnName || columnName == AttendanceActionColumnName)
            {
                PaintActionCell(e);
            }
        }

        private void PaintActionCell(DataGridViewCellPaintingEventArgs e)
        {
            bool isProfileAction = string.Equals(_grid.Columns[e.ColumnIndex].Name, ProfileActionColumnName, StringComparison.Ordinal);
            ViewStyleHelper.PaintActionChip(
                e,
                isProfileAction ? ProfileActionText : AttendanceActionText,
                isProfileAction ? Color.FromArgb(219, 234, 254) : Color.FromArgb(220, 252, 231),
                isProfileAction ? Color.FromArgb(147, 197, 253) : Color.FromArgb(134, 239, 172),
                isProfileAction ? Color.FromArgb(30, 64, 175) : Color.FromArgb(22, 101, 52));
        }

        private void btnAddStudent_Click(object sender, EventArgs e) => ReloadAfterDialog(new AddStudentForm());

        private void btnStudentProfile_Click(object sender, EventArgs e) => OpenStudentProfile();

        private void btnAttendance_Click(object sender, EventArgs e) => OpenAttendanceDialog();

        private void btnPromoteStudents_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "سيتم ترفيع جميع الطلاب المقبولين إلى الصف التالي. هل تريد المتابعة؟",
                "تأكيد الترفيع",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            int promoted = AppServices.Repository.PromoteStudentsEndOfYear();
            LoadStudents();

            if (promoted == 0)
            {
                MessageBox.Show("لا يوجد طلاب صالحون للترفيع حاليًا.", "معلومة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show($"تم ترفيع {promoted} طالب/طالبة بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenStudentProfile()
        {
            int? studentId = GetSelectedStudentId();
            if (!studentId.HasValue)
            {
                MessageBox.Show("الرجاء اختيار طالب من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ReloadAfterDialog(new StudentProfileForm(studentId.Value));
        }

        private int? GetSelectedStudentId()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                return null;
            }

            object? value = _grid.SelectedRows[0].Cells["StudentId"].Value;
            return value is int id ? id : null;
        }

        private void LoadStudents()
        {
            IReadOnlyList<Student> students = AppServices.Repository.GetStudents();
            IReadOnlyList<StudentAttendance> todayAttendance = AppServices.Repository.GetAttendanceByDate(DateTime.Today);
            IReadOnlyDictionary<int, int> documentsCountByStudentId =
                AppServices.Repository.GetStudentDocumentCounts(students.Select(student => student.Id));
            Dictionary<int, bool> attendanceByStudentId = todayAttendance.ToDictionary(item => item.StudentId, item => item.IsPresent);

            _grid.Rows.Clear();
            foreach (Student student in students)
            {
                documentsCountByStudentId.TryGetValue(student.Id, out int documentsCount);
                AddStudentRow(student, documentsCount, GetAttendanceStatus(student.Id, attendanceByStudentId));
            }

            UpdateSummary(students, todayAttendance);
            ApplyGridMode();
        }

        private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenStudentProfile();
            }
        }

        private void OpenAttendanceDialog() => ReloadAfterDialog(new AttendanceForm());

        private void ReloadAfterDialog(Form form)
        {
            using (form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadStudents();
                }
            }
        }

        private void AddStudentRow(Student student, int documentsCount, string attendanceStatus)
        {
            _grid.Rows.Add(
                student.Id,
                student.RegistrationNumber,
                student.FullName,
                student.Level,
                student.ClassName,
                student.Guardian,
                student.Phone,
                student.AdmissionStatus,
                documentsCount,
                attendanceStatus,
                ProfileActionText,
                AttendanceActionText);
        }

        private void UpdateSummary(IReadOnlyList<Student> students, IReadOnlyList<StudentAttendance> todayAttendance)
        {
            int accepted = students.Count(student => string.Equals(student.AdmissionStatus, "مقبول", StringComparison.Ordinal));
            int present = todayAttendance.Count(item => item.IsPresent);
            int absent = todayAttendance.Count(item => !item.IsPresent);
            int unrecorded = Math.Max(0, students.Count - todayAttendance.Count);

            _lblSummary.Text = $"إجمالي الطلاب: {students.Count} | المقبولون: {accepted} | حضور اليوم: {present} | غياب اليوم: {absent} | غير مسجل: {unrecorded}";
            _lblTotalStudentsCard.Text = students.Count.ToString("N0");
            _lblAcceptedCard.Text = accepted.ToString("N0");
            _lblPresentCard.Text = present.ToString("N0");
            _lblAbsentCard.Text = absent.ToString("N0");
            _lblUnrecordedCard.Text = unrecorded.ToString("N0");
        }

        private static string GetAttendanceStatus(int studentId, IReadOnlyDictionary<int, bool> attendanceByStudentId)
        {
            if (!attendanceByStudentId.TryGetValue(studentId, out bool isPresent))
            {
                return "غير مسجل";
            }

            return isPresent ? "حاضر" : "غائب";
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * واجهة قسم شؤون الطلاب. تعرض قائمة جميع الطلاب وتُمكّن من إضافة، تعديل وحذف الملفات للطلاب.
 * ==========================================================
 */

