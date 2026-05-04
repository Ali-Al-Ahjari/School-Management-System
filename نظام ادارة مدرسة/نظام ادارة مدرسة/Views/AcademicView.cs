using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
using نظام_ادارة_مدرسة.Academic;
using نظام_ادارة_مدرسة.Forms;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class AcademicView : ThemedView
    {
        private static readonly string[] Days = { "الأحد", "الإثنين", "الثلاثاء", "الأربعاء", "الخميس" };
        private const int PeriodCount = 7;

        private readonly List<StageItem> _stages = new();
        private readonly List<GradeItem> _grades = new();
        private readonly List<SectionItem> _sections = new();
        private readonly List<SubjectItem> _subjects = new();
        private readonly List<SubjectAssignment> _assignments = new();
        private readonly List<string> _teachers = new();

        public AcademicView()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                LoadDesignTimePreview();
                return;
            }

            LoadData();
            RefreshAllData();
            ResetScheduleGrid();
            RefreshExamGradesTab();
        }

        private void LoadDesignTimePreview()
        {
            SetPreviewItems(_cmbStageForGrade, "الابتدائية", "المتوسطة", "الثانوية");
            SetPreviewItems(_cmbGradeForSection, "الابتدائية / الرابع", "المتوسطة / الأول", "الثانوية / الأول");
            SetPreviewItems(_cmbSubject, "الرياضيات", "العلوم", "اللغة الإنجليزية");
            SetPreviewItems(_cmbSection, "الثانوية / الأول / أ", "المتوسطة / الأول / ب");
            SetPreviewItems(_cmbScheduleSection, "الثانوية / الأول / أ", "المتوسطة / الأول / ب");
            SetPreviewItems(_cmbTeacher, "أ. عبدالله محمد", "أ. فهد ناصر", "أ. نوف خالد");

            SetPreviewRows(_gridSections,
                new object[] { "الثانوية", "الأول الثانوي", "أ" },
                new object[] { "المتوسطة", "الأول المتوسط", "ب" });

            SetPreviewItems(_lstSubjects, "الرياضيات", "العلوم", "اللغة الإنجليزية");

            SetPreviewRows(_gridAssignments,
                new object[] { "الثانوية / الأول / أ", "الرياضيات", "أ. عبدالله محمد", "5" },
                new object[] { "المتوسطة / الأول / ب", "العلوم", "أ. سعيد عمر", "4" });

            SetPreviewRows(_gridExamGrades,
                new object[] { "أحمد علي", "الأول الثانوي", "الرياضيات", "18/20", "17/20", "45/60", "80/100", "80%", "جيد جدًا" },
                new object[] { "سارة خالد", "الأول المتوسط", "العلوم", "19/20", "18/20", "50/60", "87/100", "87%", "ممتاز" });

            ResetScheduleGrid();
            SetScheduleSubject(0, 0, "الرياضيات");
            SetScheduleSubject(1, 1, "العلوم");
            SetScheduleSubject(2, 2, "اللغة الإنجليزية");

            SetCountText(_lblStagesCard, 3);
            SetCountText(_lblGradesCard, 9);
            SetCountText(_lblSectionsCard, 12);
            SetCountText(_lblSubjectsCard, 18);
            SetCountText(_lblAssignmentsCard, 26);
            _lblExamSummary.Text = "إعدادات الاختبارات: 6 | السجلات المرصودة: 2 | متوسط المعدلات: 83.5%";
        }

        private static void SetPreviewItems(ComboBox combo, params object[] items)
        {
            combo.Items.Clear();
            combo.Items.AddRange(items);
            if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = 0;
            }
        }

        private static void SetPreviewItems(ListBox listBox, params object[] items)
        {
            listBox.Items.Clear();
            listBox.Items.AddRange(items);
        }

        private static void SetPreviewRows(DataGridView grid, params object[][] rows)
        {
            grid.Rows.Clear();
            foreach (object[] row in rows)
            {
                grid.Rows.Add(row);
            }
        }

        private void SetScheduleSubject(int periodIndex, int dayIndex, string value)
        {
            _gridSchedule.Rows[periodIndex].Cells[dayIndex + 1].Value = value;
        }

        private void LoadData()
        {
            try
            {
                string path = System.IO.Path.Combine(نظام_ادارة_مدرسة.Services.AppPaths.DataDirectory, "academic_config.json");
                if (!System.IO.File.Exists(path))
                {
                    return; // Start empty.
                }

                string json = System.IO.File.ReadAllText(path);
                var obj = JsonSerializer.Deserialize<AcademicConfigDto>(json);
                if (obj == null) return;

                _teachers.Clear();
                _stages.Clear();
                _grades.Clear();
                _sections.Clear();
                _subjects.Clear();
                _assignments.Clear();

                if (obj.Teachers != null) _teachers.AddRange(obj.Teachers);
                if (obj.Stages != null) foreach (var s in obj.Stages) EnsureStage(s);
                if (obj.Grades != null) foreach (var g in obj.Grades) EnsureGrade(g.Stage, g.Name);
                if (obj.Sections != null) foreach (var s in obj.Sections) EnsureSection(s.Stage, s.Grade, s.Name);
                if (obj.Subjects != null) foreach (var s in obj.Subjects) EnsureSubject(s);
                if (obj.Assignments != null)
                {
                    foreach (var a in obj.Assignments)
                    {
                        var section = _sections.FirstOrDefault(s => s.DisplayName == a.SectionDisplayName);
                        var subject = _subjects.FirstOrDefault(s => s.Name == a.Subject);
                        if (section != null && subject != null)
                        {
                            _assignments.Add(new SubjectAssignment(section, subject, a.Teacher ?? string.Empty, a.Sessions));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                نظام_ادارة_مدرسة.Services.TechnicalLogger.LogError("Failed to load academic config.", ex);
            }
        }

        private void SaveData()
        {
            try
            {
                var obj = new AcademicConfigDto
                {
                    Stages = _stages.Select(s => s.Name).ToList(),
                    Grades = _grades.Select(g => new GradeDto { Stage = g.Stage.Name, Name = g.Name }).ToList(),
                    Sections = _sections.Select(s => new SectionDto { Stage = s.Grade.Stage.Name, Grade = s.Grade.Name, Name = s.Name }).ToList(),
                    Subjects = _subjects.Select(s => s.Name).ToList(),
                    Teachers = _teachers.ToList(),
                    Assignments = _assignments.Select(a => new AssignmentDto { SectionDisplayName = a.Section.DisplayName, Subject = a.Subject.Name, Teacher = a.Teacher, Sessions = a.Sessions }).ToList()
                };

                string path = System.IO.Path.Combine(نظام_ادارة_مدرسة.Services.AppPaths.DataDirectory, "academic_config.json");
                System.IO.File.WriteAllText(path, JsonSerializer.Serialize(obj));
            }
            catch (Exception ex)
            {
                نظام_ادارة_مدرسة.Services.TechnicalLogger.LogError("Failed to save academic config.", ex);
            }
        }

        private StageItem EnsureStage(string name)
        {
            string normalized = Normalize(name);
            StageItem? existing = _stages.FirstOrDefault(s => Same(s.Name, normalized));
            if (existing is not null) return existing;

            StageItem item = new StageItem(normalized);
            _stages.Add(item);
            return item;
        }

        private GradeItem EnsureGrade(string stage, string grade)
        {
            StageItem stageItem = EnsureStage(stage);
            string normalized = Normalize(grade);
            GradeItem? existing = _grades.FirstOrDefault(g => ReferenceEquals(g.Stage, stageItem) && Same(g.Name, normalized));
            if (existing is not null) return existing;

            GradeItem item = new GradeItem(stageItem, normalized);
            _grades.Add(item);
            return item;
        }

        private SectionItem EnsureSection(string stage, string grade, string section)
        {
            GradeItem gradeItem = EnsureGrade(stage, grade);
            string normalized = Normalize(section);
            SectionItem? existing = _sections.FirstOrDefault(s => ReferenceEquals(s.Grade, gradeItem) && Same(s.Name, normalized));
            if (existing is not null) return existing;

            SectionItem item = new SectionItem(gradeItem, normalized);
            _sections.Add(item);
            return item;
        }

        private SubjectItem EnsureSubject(string name)
        {
            string normalized = Normalize(name);
            SubjectItem? existing = _subjects.FirstOrDefault(s => Same(s.Name, normalized));
            if (existing is not null) return existing;

            SubjectItem item = new SubjectItem(normalized);
            _subjects.Add(item);
            return item;
        }

        private void btnAddStage_Click(object sender, EventArgs e)
        {
            if (!TryGetRequiredText(_txtStageName.Text, "أدخل اسم المرحلة.", out string name))
            {
                return;
            }

            if (_stages.Any(s => Same(s.Name, name)))
            {
                ShowInfo("المرحلة موجودة مسبقاً.");
                return;
            }

            _stages.Add(new StageItem(name));
            SaveData();
            RefreshAfterTextEntry(_txtStageName);
        }

        private void btnAddGrade_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedItem(_cmbStageForGrade.SelectedItem, "اختر المرحلة أولاً.", out StageItem stage))
            {
                return;
            }

            if (!TryGetRequiredText(_txtGradeName.Text, "أدخل اسم الصف.", out string name))
            {
                return;
            }

            if (_grades.Any(g => ReferenceEquals(g.Stage, stage) && Same(g.Name, name)))
            {
                ShowInfo("الصف موجود مسبقاً في هذه المرحلة.");
                return;
            }

            _grades.Add(new GradeItem(stage, name));
            SaveData();
            RefreshAfterTextEntry(_txtGradeName);
        }

        private void btnAddSection_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedItem(_cmbGradeForSection.SelectedItem, "اختر الصف أولاً.", out GradeItem grade))
            {
                return;
            }

            if (!TryGetRequiredText(_txtSectionName.Text, "أدخل رمز الشعبة.", out string name))
            {
                return;
            }

            if (_sections.Any(s => ReferenceEquals(s.Grade, grade) && Same(s.Name, name)))
            {
                ShowInfo("الشعبة موجودة مسبقاً في هذا الصف.");
                return;
            }

            _sections.Add(new SectionItem(grade, name));
            SaveData();
            RefreshAfterTextEntry(_txtSectionName);
        }

        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            if (!TryGetRequiredText(_txtSubjectName.Text, "أدخل اسم المادة.", out string name))
            {
                return;
            }

            if (_subjects.Any(s => Same(s.Name, name)))
            {
                ShowInfo("المادة موجودة مسبقاً.");
                return;
            }

            _subjects.Add(new SubjectItem(name));
            SaveData();
            RefreshAfterTextEntry(_txtSubjectName);
        }

        private void btnDeleteSubject_Click(object sender, EventArgs e)
        {
            if (_lstSubjects.SelectedItem is not SubjectItem subject)
            {
                ShowInfo("اختر مادة للحذف.");
                return;
            }

            if (!Confirm("سيتم حذف المادة وكل توزيعاتها. هل تريد المتابعة؟")) return;

            _subjects.Remove(subject);
            _assignments.RemoveAll(a => ReferenceEquals(a.Subject, subject));
            SaveData();
            RefreshDataAndSchedule();
        }

        private void btnSaveAssignment_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedItem(_cmbSubject.SelectedItem, "اختر المادة.", out SubjectItem subject))
            {
                return;
            }

            if (!TryGetSelectedItem(_cmbSection.SelectedItem, "اختر الشعبة.", out SectionItem section))
            {
                return;
            }

            if (!TryGetRequiredText(_cmbTeacher.Text, "أدخل اسم المعلم.", out string teacher))
            {
                return;
            }

            EnsureTeacher(teacher);
            SaveAssignment(section, subject, teacher, (int)_numSessions.Value);
            SaveData();
            RefreshAssignmentState(section, teacher);
        }

        private void btnDeleteAssignment_Click(object sender, EventArgs e)
        {
            if (_gridAssignments.SelectedRows.Count == 0 || _gridAssignments.SelectedRows[0].Tag is not SubjectAssignment assignment)
            {
                ShowInfo("اختر توزيعاً للحذف.");
                return;
            }

            _assignments.Remove(assignment);
            SaveData();
            RefreshDataAndSchedule();
        }

        private void btnGenerateSchedule_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedItem(_cmbScheduleSection.SelectedItem, "اختر الشعبة أولاً.", out SectionItem section))
            {
                return;
            }

            List<SubjectAssignment> source = GetAssignmentsForSection(section);

            ResetScheduleGrid();
            if (source.Count == 0)
            {
                ShowInfo("لا توجد مواد موزعة لهذه الشعبة.");
                return;
            }

            List<SubjectAssignment> pool = ExpandAssignments(source);
            SubjectAssignment?[,] matrix = GenerateScheduleMatrix(pool);
            RenderSchedule(matrix);

            if (pool.Count > 0)
            {
                ShowInfo($"تم إنشاء الجدول مع بقاء {pool.Count} حصة غير موزعة.");
            }
        }

        private static bool CanPlace(SubjectAssignment candidate, SubjectAssignment?[,] matrix, Dictionary<int, Dictionary<SubjectItem, int>> dayUsage, int period, int day)
        {
            if (period > 0)
            {
                SubjectAssignment? previous = matrix[period - 1, day];
                if (previous is not null && ReferenceEquals(previous.Subject, candidate.Subject))
                {
                    return false;
                }
            }

            int used = dayUsage[day].TryGetValue(candidate.Subject, out int count) ? count : 0;
            return used < 2;
        }

        private static List<SubjectAssignment> ExpandAssignments(IEnumerable<SubjectAssignment> source)
        {
            return source.SelectMany(item => Enumerable.Repeat(item, item.Sessions)).ToList();
        }

        private static SubjectAssignment?[,] GenerateScheduleMatrix(List<SubjectAssignment> pool)
        {
            SubjectAssignment?[,] matrix = new SubjectAssignment?[PeriodCount, Days.Length];
            Dictionary<int, Dictionary<SubjectItem, int>> dayUsage = Enumerable
                .Range(0, Days.Length)
                .ToDictionary(day => day, _ => new Dictionary<SubjectItem, int>());

            for (int period = 0; period < PeriodCount; period++)
            {
                for (int day = 0; day < Days.Length; day++)
                {
                    if (pool.Count == 0)
                    {
                        return matrix;
                    }

                    int index = pool.FindIndex(candidate => CanPlace(candidate, matrix, dayUsage, period, day));
                    if (index < 0)
                    {
                        index = 0;
                    }

                    SubjectAssignment selected = pool[index];
                    pool.RemoveAt(index);
                    matrix[period, day] = selected;

                    if (!dayUsage[day].ContainsKey(selected.Subject))
                    {
                        dayUsage[day][selected.Subject] = 0;
                    }

                    dayUsage[day][selected.Subject]++;
                }
            }

            return matrix;
        }

        private void RenderSchedule(SubjectAssignment?[,] matrix)
        {
            for (int period = 0; period < PeriodCount; period++)
            {
                for (int day = 0; day < Days.Length; day++)
                {
                    SubjectAssignment? assignment = matrix[period, day];
                    _gridSchedule.Rows[period].Cells[day + 1].Value = assignment is null
                        ? string.Empty
                        : $"{assignment.Subject.Name}{Environment.NewLine}{assignment.Teacher}";
                }
            }
        }

        private void btnClearSchedule_Click(object sender, EventArgs e) => ResetScheduleGrid();
        private void btnManageExams_Click(object sender, EventArgs e) => ShowDialogAndRefresh(new ManageExamsForm(), refreshOnOk: true);
        private void btnRecordGrades_Click(object sender, EventArgs e) => ShowDialogAndRefresh(new RecordGradesForm(), refreshOnOk: true);
        private void btnReportCards_Click(object sender, EventArgs e) => ShowDialogAndRefresh(new ReportCardForm(), refreshOnOk: false);

        private void RefreshAllData()
        {
            RefreshSectionsGrid();
            RefreshSubjectsList();
            RefreshAssignmentsGrid();
            RefreshSelectors();
            RefreshTeacherList();
            UpdateSummaryCards();
            RefreshExamGradesTab();
        }

        private void RefreshSectionsGrid()
        {
            _gridSections.Rows.Clear();
            foreach (SectionItem section in _sections)
            {
                _gridSections.Rows.Add(section.Grade.Stage.Name, section.Grade.Name, section.Name);
            }
        }

        private void RefreshSubjectsList()
        {
            _lstSubjects.BeginUpdate();
            _lstSubjects.Items.Clear();
            foreach (SubjectItem subject in _subjects)
            {
                _lstSubjects.Items.Add(subject);
            }
            _lstSubjects.EndUpdate();
        }

        private void RefreshAssignmentsGrid()
        {
            _gridAssignments.Rows.Clear();
            foreach (SubjectAssignment assignment in _assignments)
            {
                int row = _gridAssignments.Rows.Add(assignment.Section.DisplayName, assignment.Subject.Name, assignment.Teacher, assignment.Sessions.ToString());
                _gridAssignments.Rows[row].Tag = assignment;
            }
        }

        private void RefreshSelectors()
        {
            Rebind(_cmbStageForGrade, _stages);
            Rebind(_cmbGradeForSection, _grades);
            Rebind(_cmbSubject, _subjects);
            Rebind(_cmbSection, _sections);
            Rebind(_cmbScheduleSection, _sections);
        }

        private void UpdateSummaryCards()
        {
            SetCountText(_lblStagesCard, _stages.Count);
            SetCountText(_lblGradesCard, _grades.Count);
            SetCountText(_lblSectionsCard, _sections.Count);
            SetCountText(_lblSubjectsCard, _subjects.Count);
            SetCountText(_lblAssignmentsCard, _assignments.Count);
        }

        private void RefreshExamGradesTab()
        {
            if (_gridExamGrades is null || _lblExamSummary is null) return;

            IReadOnlyList<GradeRecord> records = AcademicDataStore.GetGradeRecords();
            _gridExamGrades.Rows.Clear();

            foreach (GradeRecord record in records)
            {
                _gridExamGrades.Rows.Add(
                    record.StudentName,
                    record.ClassName,
                    record.SubjectName,
                    $"{record.CourseworkScore:0.##}/{record.CourseworkMaxScore:0.##}",
                    $"{record.MidtermScore:0.##}/{record.MidtermMaxScore:0.##}",
                    $"{record.FinalScore:0.##}/{record.FinalMaxScore:0.##}",
                    $"{record.TotalScore:0.##}/{record.TotalMaxScore:0.##}",
                    $"{record.AveragePercent:0.##}%",
                    record.GradeLabel);
            }

            decimal overallAverage = records.Count == 0 ? 0m : records.Average(x => x.AveragePercent);
            int examSetupsCount = AcademicDataStore.GetExamSetups().Count;
            _lblExamSummary.Text = $"إعدادات الاختبارات: {examSetupsCount} | السجلات المرصودة: {records.Count} | متوسط المعدلات: {overallAverage:0.##}%";
        }

        private void ResetScheduleGrid()
        {
            _gridSchedule.Rows.Clear();
            for (int i = 1; i <= PeriodCount; i++)
            {
                _gridSchedule.Rows.Add($"الحصة {i}", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
            }
        }

        private static void Rebind<T>(ComboBox combo, IEnumerable<T> items)
        {
            object? selected = combo.SelectedItem;
            combo.BeginUpdate();
            combo.Items.Clear();
            foreach (T item in items) combo.Items.Add(item!);
            combo.EndUpdate();

            if (selected is not null)
            {
                int index = combo.Items.IndexOf(selected);
                if (index >= 0)
                {
                    combo.SelectedIndex = index;
                    return;
                }
            }

            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        private List<SubjectAssignment> GetAssignmentsForSection(SectionItem section)
        {
            return _assignments
                .Where(a => ReferenceEquals(a.Section, section))
                .OrderByDescending(a => a.Sessions)
                .ToList();
        }

        private void RefreshAfterTextEntry(TextBox textBox)
        {
            textBox.Clear();
            RefreshAllData();
        }

        private void RefreshDataAndSchedule()
        {
            RefreshAllData();
            ResetScheduleGrid();
        }

        private void EnsureTeacher(string teacher)
        {
            if (!_teachers.Any(t => Same(t, teacher)))
            {
                _teachers.Add(teacher);
            }
        }

        private void SaveAssignment(SectionItem section, SubjectItem subject, string teacher, int sessions)
        {
            SubjectAssignment? existing = _assignments.FirstOrDefault(a =>
                ReferenceEquals(a.Section, section) && ReferenceEquals(a.Subject, subject));

            if (existing is null)
            {
                _assignments.Add(new SubjectAssignment(section, subject, teacher, sessions));
                return;
            }

            existing.Teacher = teacher;
            existing.Sessions = sessions;
        }

        private void RefreshAssignmentState(SectionItem section, string teacher)
        {
            RefreshAllData();
            _cmbScheduleSection.SelectedItem = section;
            _cmbTeacher.Text = teacher;
        }

        private void RefreshTeacherList()
        {
            string teacherText = Normalize(_cmbTeacher.Text);
            _cmbTeacher.Items.Clear();
            foreach (string teacher in _teachers.Distinct(StringComparer.CurrentCultureIgnoreCase).OrderBy(t => t))
            {
                _cmbTeacher.Items.Add(teacher);
            }

            _cmbTeacher.Text = teacherText;
            if (_cmbTeacher.SelectedIndex < 0 && _cmbTeacher.Items.Count > 0 && string.IsNullOrWhiteSpace(teacherText))
            {
                _cmbTeacher.SelectedIndex = 0;
            }
        }

        private void ShowDialogAndRefresh(Form form, bool refreshOnOk)
        {
            using (form)
            {
                DialogResult result = form.ShowDialog();
                if (!refreshOnOk || result == DialogResult.OK)
                {
                    RefreshExamGradesTab();
                }
            }
        }

        private static void SetCountText(Label? label, int count) => label?.Text = count.ToString("N0");

        private static bool TryGetRequiredText(string? value, string message, out string normalized)
        {
            normalized = Normalize(value ?? string.Empty);
            if (!string.IsNullOrWhiteSpace(normalized))
            {
                return true;
            }

            ShowInfo(message);
            return false;
        }

        private static bool TryGetSelectedItem<TItem>(object? selectedItem, string message, out TItem item) where TItem : class
        {
            if (selectedItem is TItem typedItem)
            {
                item = typedItem;
                return true;
            }

            ShowInfo(message);
            item = null!;
            return false;
        }

        private static string Normalize(string value) => value.Trim();
        private static bool Same(string left, string right) => string.Equals(Normalize(left), Normalize(right), StringComparison.CurrentCultureIgnoreCase);
        private static void ShowInfo(string message) => MessageBox.Show(message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static bool Confirm(string message) => MessageBox.Show(message, "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        private sealed class StageItem
        {
            public StageItem(string name) => Name = name;
            public string Name { get; }
            public override string ToString() => Name;
        }

        private sealed class GradeItem
        {
            public GradeItem(StageItem stage, string name) { Stage = stage; Name = name; }
            public StageItem Stage { get; }
            public string Name { get; }
            public override string ToString() => $"{Stage.Name} / {Name}";
        }

        private sealed class SectionItem
        {
            public SectionItem(GradeItem grade, string name) { Grade = grade; Name = name; }
            public GradeItem Grade { get; }
            public string Name { get; }
            public string DisplayName => $"{Grade.Stage.Name} / {Grade.Name} / الشعبة {Name}";
            public override string ToString() => DisplayName;
        }

        private sealed class SubjectItem
        {
            public SubjectItem(string name) => Name = name;
            public string Name { get; }
            public override string ToString() => Name;
        }

        private sealed class SubjectAssignment
        {
            public SubjectAssignment(SectionItem section, SubjectItem subject, string teacher, int sessions)
            { Section = section; Subject = subject; Teacher = teacher; Sessions = sessions; }
            public SectionItem Section { get; }
            public SubjectItem Subject { get; }
            public string Teacher { get; set; }
            public int Sessions { get; set; }
        }

        private class AcademicConfigDto
        {
            public List<string> Stages { get; set; } = new();
            public List<GradeDto> Grades { get; set; } = new();
            public List<SectionDto> Sections { get; set; } = new();
            public List<string> Subjects { get; set; } = new();
            public List<string> Teachers { get; set; } = new();
            public List<AssignmentDto> Assignments { get; set; } = new();
        }

        private class GradeDto { public string Stage { get; set; } = ""; public string Name { get; set; } = ""; }
        private class SectionDto { public string Stage { get; set; } = ""; public string Grade { get; set; } = ""; public string Name { get; set; } = ""; }
        private class AssignmentDto { public string SectionDisplayName { get; set; } = ""; public string Subject { get; set; } = ""; public string Teacher { get; set; } = ""; public int Sessions { get; set; } }

        private void _lblGradesCard_Click(object sender, EventArgs e)
        {

        }
    }
}