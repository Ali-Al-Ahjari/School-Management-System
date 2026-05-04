using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Academic;
using نظام_ادارة_مدرسة.Services;
using نظام_ادارة_مدرسة.Views;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class ReportCardForm : ThemedForm
    {
        private readonly PrintDocument printDocument = new PrintDocument();
        private Bitmap? reportSnapshot;
        private ReportCardData? currentReport;

        public ReportCardForm()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                return;
            }

            ConfigureReportGrid();
            LoadStudents();
            printDocument.PrintPage += PrintDocumentOnPrintPage;
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;

            lblStudentLabel.ForeColor = Theme.TextLight;
            lblSchool.ForeColor = Theme.TextDark;
            lblSubTitle.ForeColor = Theme.TextLight;

            lblStudentValue.ForeColor = Theme.TextDark;
            lblClassValue.ForeColor = Theme.TextDark;
            lblDateValue.ForeColor = Theme.TextDark;
            lblAverageValue.ForeColor = Theme.TextDark;

            lblNoData.ForeColor = Theme.TextLight;
            btnCancel.ForeColor = Theme.TextDark;
        }

        private void ConfigureReportGrid()
        {
            ViewStyleHelper.ConfigureReadOnlyGrid(
                gridReport,
                Color.FromArgb(220, 252, 231),
                fontSize: 10.5F,
                rowHeight: 45,
                headerPadding: new Padding(10, 12, 10, 12),
                cellPadding: new Padding(8, 0, 8, 0),
                clearColumns: false);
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

            lblSchool.Text = AppServices.SchoolDisplayName;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string studentName = (cmbStudent.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(studentName))
            {
                MessageBox.Show("الرجاء اختيار الطالب أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentReport = AcademicDataStore.GetReportCardForStudent(studentName);

            lblStudentValue.Text = $"الطالب: {currentReport.StudentName}";
            lblClassValue.Text = $"الصف: {(string.IsNullOrWhiteSpace(currentReport.ClassName) ? "-" : currentReport.ClassName)}";
            lblDateValue.Text = $"تاريخ الإصدار: {currentReport.IssueDate:yyyy/MM/dd}";
            lblAverageValue.Text = $"المعدل العام: {currentReport.OverallAveragePercent:0.##}% ({GradeRecord.CalculateGradeLabel(currentReport.OverallAveragePercent)})";

            gridReport.Rows.Clear();
            foreach (GradeRecord record in currentReport.SubjectGrades)
            {
                gridReport.Rows.Add(
                    record.SubjectName,
                    $"{record.CourseworkScore:0.##}/{record.CourseworkMaxScore:0.##}",
                    $"{record.MidtermScore:0.##}/{record.MidtermMaxScore:0.##}",
                    $"{record.FinalScore:0.##}/{record.FinalMaxScore:0.##}",
                    $"{record.TotalScore:0.##}/{record.TotalMaxScore:0.##}",
                    $"{record.AveragePercent:0.##}%",
                    record.GradeLabel);
            }

            lblNoData.Visible = currentReport.SubjectGrades.Count == 0;
            if (!lblNoData.Visible)
            {
                gridReport.BringToFront();
            }
            else
            {
                lblNoData.BringToFront();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (currentReport == null)
            {
                MessageBox.Show("قم بإصدار الشهادة أولاً قبل الطباعة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentReport.SubjectGrades.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات درجات ليتم طباعتها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CapturePrintablePanel();

            using (PrintDialog dialog = new PrintDialog())
            {
                dialog.Document = printDocument;
                dialog.UseEXDialog = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CapturePrintablePanel()
        {
            if (reportSnapshot != null)
            {
                reportSnapshot.Dispose();
                reportSnapshot = null;
            }

            if (printablePanel.Width <= 0 || printablePanel.Height <= 0) return;

            reportSnapshot = new Bitmap(printablePanel.Width, printablePanel.Height);
            printablePanel.DrawToBitmap(reportSnapshot, new Rectangle(Point.Empty, printablePanel.Size));
        }

        private void PrintDocumentOnPrintPage(object sender, PrintPageEventArgs e)
        {
            if (reportSnapshot == null)
            {
                e.HasMorePages = false;
                return;
            }

            Rectangle bounds = e.MarginBounds;
            float scale = Math.Min(
                (float)bounds.Width / reportSnapshot.Width,
                (float)bounds.Height / reportSnapshot.Height);

            int targetWidth = (int)(reportSnapshot.Width * scale);
            int targetHeight = (int)(reportSnapshot.Height * scale);
            int targetX = bounds.X + ((bounds.Width - targetWidth) / 2);
            int targetY = bounds.Y + ((bounds.Height - targetHeight) / 2);

            Graphics? graphics = e.Graphics;
            if (graphics == null)
            {
                e.HasMorePages = false;
                return;
            }

            graphics.DrawImage(reportSnapshot, new Rectangle(targetX, targetY, targetWidth, targetHeight));
            e.HasMorePages = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (reportSnapshot != null)
            {
                reportSnapshot.Dispose();
                reportSnapshot = null;
            }

            printDocument.Dispose();
            base.OnFormClosed(e);
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * نافذة استخراج وعرض الشهادات (Report Cards)، تقوم بجلب الدرجات وحساب المعدل لكل طالب.
 * ==========================================================
 */

