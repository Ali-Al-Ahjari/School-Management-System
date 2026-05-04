using System;
using System.Drawing;
using System.Formats.Asn1;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Academic;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class RecordGradesForm : ThemedForm
    {
        private decimal courseworkMax = 40m;
        private decimal midtermMax = 20m;
        private decimal finalMax = 40m;

        public RecordGradesForm()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                return;
            }

            LoadStudents();

            numCoursework.ValueChanged += (_, _) => RecalculateAveragePreview();
            numMidterm.ValueChanged += (_, _) => RecalculateAveragePreview();
            numFinal.ValueChanged += (_, _) => RecalculateAveragePreview();
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;

            lblStudent.ForeColor = Theme.TextLight;
            lblClass.ForeColor = Theme.TextLight;
            lblSubject.ForeColor = Theme.TextLight;
            lblCoursework.ForeColor = Theme.TextLight;
            lblMidterm.ForeColor = Theme.TextLight;
            lblFinal.ForeColor = Theme.TextLight;

            lblCourseworkMax.ForeColor = Theme.TextLight;
            lblMidtermMax.ForeColor = Theme.TextLight;
            lblFinalMax.ForeColor = Theme.TextLight;

            lblAveragePreview.ForeColor = Theme.TextDark;
            btnCancel.ForeColor = Theme.TextDark;

            txtClass.BackColor = Color.FromArgb(241, 245, 249);
        }

        private void LoadStudents()
        {
            cmbStudent.Items.Clear();
            foreach (StudentProfile student in AcademicDataStore.GetStudents().OrderBy(x => x.StudentName))
            {
                cmbStudent.Items.Add(student.StudentName);
            }

            if (cmbStudent.Items.Count > 0)
            {
                cmbStudent.SelectedIndex = 0;
            }
        }

        private void cmbStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            string studentName = cmbStudent.Text;
            StudentProfile? student = AcademicDataStore.FindStudent(studentName);

            txtClass.Text = student?.ClassName ?? string.Empty;
            LoadSubjectsForClass(txtClass.Text);
        }

        private void LoadSubjectsForClass(string className)
        {
            cmbSubject.Items.Clear();

            if (!string.IsNullOrWhiteSpace(className))
            {
                foreach (string subject in AcademicDataStore.GetSubjectsForClass(className))
                {
                    cmbSubject.Items.Add(subject);
                }
            }

            if (cmbSubject.Items.Count > 0)
            {
                cmbSubject.SelectedIndex = 0;
            }
            else
            {
                ResetScoresAndLimits();
            }
        }

        private void cmbSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshScoreLimits();
            LoadExistingGradeIfAny();
            RecalculateAveragePreview();
        }

        private void LoadExistingGradeIfAny()
        {
            if (!TryGetSelection(out string studentName, out string className, out string subjectName))
            {
                return;
            }

            GradeRecord? existing = AcademicDataStore.GetGradeRecord(studentName, className, subjectName);
            if (existing == null)
            {
                numCoursework.Value = 0;
                numMidterm.Value = 0;
                numFinal.Value = 0;
                return;
            }

            numCoursework.Value = ClampValue(existing.CourseworkScore, numCoursework.Minimum, numCoursework.Maximum);
            numMidterm.Value = ClampValue(existing.MidtermScore, numMidterm.Minimum, numMidterm.Maximum);
            numFinal.Value = ClampValue(existing.FinalScore, numFinal.Minimum, numFinal.Maximum);
        }

        private void RefreshScoreLimits()
        {
            if (!TryGetSelection(out _, out string className, out string subjectName))
            {
                ResetScoresAndLimits();
                return;
            }

            courseworkMax = AcademicDataStore.GetMaxScore(className, subjectName, ExamType.Coursework);
            midtermMax = AcademicDataStore.GetMaxScore(className, subjectName, ExamType.Midterm);
            finalMax = AcademicDataStore.GetMaxScore(className, subjectName, ExamType.Final);

            ApplyMaxToNumeric(numCoursework, courseworkMax, lblCourseworkMax, "أعمال سنة");
            ApplyMaxToNumeric(numMidterm, midtermMax, lblMidtermMax, "نصفي");
            ApplyMaxToNumeric(numFinal, finalMax, lblFinalMax, "نهائي");
        }

        private static void ApplyMaxToNumeric(NumericUpDown numeric, decimal maxValue, Label maxLabel, string title)
        {
            numeric.Maximum = maxValue;
            if (numeric.Value > maxValue)
            {
                numeric.Value = maxValue;
            }

            maxLabel.Text = $"من {maxValue:0.##} ({title})";
        }

        private void RecalculateAveragePreview()
        {
            decimal total = numCoursework.Value + numMidterm.Value + numFinal.Value;
            decimal totalMax = courseworkMax + midtermMax + finalMax;
            decimal average = totalMax <= 0m ? 0m : Math.Round((total / totalMax) * 100m, 2);

            lblAveragePreview.Text = $"المعدل المتوقع: {average:0.##}% ({GradeRecord.CalculateGradeLabel(average)})";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!TryGetSelection(out string studentName, out string className, out string subjectName))
            {
                MessageBox.Show("الرجاء اختيار الطالب والمادة قبل الحفظ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AcademicDataStore.SaveGrade(
                    studentName,
                    className,
                    subjectName,
                    numCoursework.Value,
                    numMidterm.Value,
                    numFinal.Value);

                MessageBox.Show("تم حفظ الدرجات وحساب المعدل بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool TryGetSelection(out string studentName, out string className, out string subjectName)
        {
            studentName = (cmbStudent.Text ?? string.Empty).Trim();
            className = (txtClass.Text ?? string.Empty).Trim();
            subjectName = (cmbSubject.Text ?? string.Empty).Trim();

            return !string.IsNullOrWhiteSpace(studentName)
                   && !string.IsNullOrWhiteSpace(className)
                   && !string.IsNullOrWhiteSpace(subjectName);
        }

        private void ResetScoresAndLimits()
        {
            courseworkMax = 40m;
            midtermMax = 20m;
            finalMax = 40m;
            ApplyMaxToNumeric(numCoursework, courseworkMax, lblCourseworkMax, "أعمال سنة");
            ApplyMaxToNumeric(numMidterm, midtermMax, lblMidtermMax, "نصفي");
            ApplyMaxToNumeric(numFinal, finalMax, lblFinalMax, "نهائي");
            RecalculateAveragePreview();
        }

        private static decimal ClampValue(decimal value, decimal min, decimal max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * نافذة لتسجيل ورصد درجات الطلاب (أعمال سنة، نصفي، نهائي) وتخزينها في قاعدة البيانات.
 * ==========================================================
 */

