using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Academic;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class ManageExamsForm : ThemedForm
    {
        public ManageExamsForm()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                return;
            }

            ConfigureGridLogic();
            LoadReferenceData();
            LoadExamSetupsGrid();

            cmbClass.SelectedIndexChanged += (_, _) => RefreshSubjectList();
            cmbClass.TextChanged += (_, _) => RefreshSubjectList();
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;

            lblClass.ForeColor = Theme.TextLight;
            lblSubject.ForeColor = Theme.TextLight;
            lblExamType.ForeColor = Theme.TextLight;
            lblMaxScore.ForeColor = Theme.TextLight;
            lblDate.ForeColor = Theme.TextLight;

            btnCancel.ForeColor = Theme.TextDark;
            gridContainer.BackColor = Color.White;
        }

        private void ConfigureGridLogic()
        {
            gridExamSetups.BackgroundColor = Color.White;
            gridExamSetups.BorderStyle = BorderStyle.None;
            gridExamSetups.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridExamSetups.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            gridExamSetups.EnableHeadersVisualStyles = false;
            gridExamSetups.AllowUserToAddRows = false;
            gridExamSetups.AllowUserToDeleteRows = false;
            gridExamSetups.AllowUserToResizeColumns = false;
            gridExamSetups.AllowUserToResizeRows = false;
            gridExamSetups.ReadOnly = true;
            gridExamSetups.RowHeadersVisible = false;
            gridExamSetups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridExamSetups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridExamSetups.RowTemplate.Height = 45;
            gridExamSetups.GridColor = Theme.CardBorderColor;
            gridExamSetups.RightToLeft = RightToLeft.Yes;
            gridExamSetups.ShowCellToolTips = false;

            gridExamSetups.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            gridExamSetups.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextLight;
            gridExamSetups.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gridExamSetups.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            gridExamSetups.DefaultCellStyle.ForeColor = Theme.TextDark;
            gridExamSetups.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
            gridExamSetups.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridExamSetups.DefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 232, 255);
            gridExamSetups.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
        }

        private void LoadReferenceData()
        {
            cmbClass.Items.Clear();
            foreach (string className in AcademicDataStore.GetClassNames())
            {
                cmbClass.Items.Add(className);
            }

            if (cmbClass.Items.Count > 0)
            {
                cmbClass.SelectedIndex = 0;
            }

            cmbExamType.Items.Clear();
            foreach (ExamType type in Enum.GetValues(typeof(ExamType)))
            {
                cmbExamType.Items.Add(new ExamTypeItem(type));
            }

            if (cmbExamType.Items.Count > 0)
            {
                cmbExamType.SelectedIndex = 0;
            }
        }

        private void RefreshSubjectList()
        {
            string selectedClass = (cmbClass.Text ?? string.Empty).Trim();
            string previousValue = cmbSubject.Text;

            var subjects = string.IsNullOrWhiteSpace(selectedClass)
                ? AcademicDataStore.GetExamSetups().Select(x => x.SubjectName).Distinct().OrderBy(x => x).ToList()
                : AcademicDataStore.GetSubjectsForClass(selectedClass);

            cmbSubject.Items.Clear();
            foreach (string subject in subjects)
            {
                cmbSubject.Items.Add(subject);
            }

            if (!string.IsNullOrWhiteSpace(previousValue))
            {
                cmbSubject.Text = previousValue;
            }
            else if (cmbSubject.Items.Count > 0)
            {
                cmbSubject.SelectedIndex = 0;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string className = (cmbClass.Text ?? string.Empty).Trim();
                string subjectName = (cmbSubject.Text ?? string.Empty).Trim();

                if (cmbExamType.SelectedItem is not ExamTypeItem examTypeItem)
                {
                    MessageBox.Show("الرجاء اختيار نوع الاختبار.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                AcademicDataStore.UpsertExamSetup(
                    className,
                    subjectName,
                    examTypeItem.Value,
                    numMaxScore.Value,
                    dtpExamDate.Value);

                LoadExamSetupsGrid();
                MessageBox.Show("تم حفظ إعداد الاختبار بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void LoadExamSetupsGrid()
        {
            gridExamSetups.Rows.Clear();

            foreach (ExamSetup setup in AcademicDataStore.GetExamSetups())
            {
                gridExamSetups.Rows.Add(
                    setup.ClassName,
                    setup.SubjectName,
                    setup.ExamType.ToArabicLabel(),
                    setup.MaxScore.ToString("0.##"),
                    setup.ExamDate.ToString("yyyy/MM/dd"));
            }
        }

        private sealed class ExamTypeItem
        {
            public ExamTypeItem(ExamType value)
            {
                Value = value;
                Label = value.ToArabicLabel();
            }

            public ExamType Value { get; }
            public string Label { get; }

            public override string ToString()
            {
                return Label;
            }
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * نافذة (ManageExamsForm) تستخدم لإعداد الامتحانات وإدارتها، مثل 
 * تحديد (المادة، الصف، نوع الاختبار كأعمال سنة أو نصفي، والدرجة العظمى). 
 * هذا الإعداد ضروري لاحقاً كي لا يسمح النظام بإدخال درجة للطالب تتجاوز 
 * هذه الدرجة العظمى التي تم تحديدها هنا.
 * ==========================================================
 */

