namespace نظام_ادارة_مدرسة.Forms
{
    partial class ReportCardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportCardForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblTitle = new Label();
            actionBar = new Panel();
            btnCancel = new Button();
            btnPrint = new Button();
            btnGenerate = new Button();
            cmbStudent = new ComboBox();
            lblStudentLabel = new Label();
            container = new Panel();
            printablePanel = new Panel();
            colSubject = new DataGridViewTextBoxColumn();
            colCoursework = new DataGridViewTextBoxColumn();
            colMidterm = new DataGridViewTextBoxColumn();
            colFinal = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colAverage = new DataGridViewTextBoxColumn();
            colGrade = new DataGridViewTextBoxColumn();
            gridReport = new DataGridView();
            lblNoData = new Label();
            reportHeader = new Panel();
            lblSchool = new Label();
            lblSubTitle = new Label();
            studentInfoPanel = new TableLayoutPanel();
            lblStudentValue = new Label();
            lblClassValue = new Label();
            lblDateValue = new Label();
            summaryPanel = new Panel();
            lblAverageValue = new Label();
            actionBar.SuspendLayout();
            container.SuspendLayout();
            printablePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridReport).BeginInit();
            reportHeader.SuspendLayout();
            studentInfoPanel.SuspendLayout();
            summaryPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(960, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "إصدار الشهادات (Report Cards)";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // actionBar
            // 
            actionBar.Controls.Add(btnCancel);
            actionBar.Controls.Add(btnPrint);
            actionBar.Controls.Add(btnGenerate);
            actionBar.Controls.Add(cmbStudent);
            actionBar.Controls.Add(lblStudentLabel);
            actionBar.Dock = DockStyle.Top;
            actionBar.Location = new Point(0, 70);
            actionBar.Name = "actionBar";
            actionBar.Padding = new Padding(20, 10, 20, 10);
            actionBar.Size = new Size(960, 60);
            actionBar.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 206, 214);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(212, 218, 226);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnCancel.Image = (Image)resources.GetObject("btnCancel.Image");
            btnCancel.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancel.Location = new Point(175, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(12, 0, 12, 0);
            btnCancel.Size = new Size(97, 44);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "إغلاق";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(14, 116, 144);
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 90, 118);
            btnPrint.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 102, 130);
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Image = (Image)resources.GetObject("btnPrint.Image");
            btnPrint.ImageAlign = ContentAlignment.MiddleLeft;
            btnPrint.Location = new Point(278, 10);
            btnPrint.Name = "btnPrint";
            btnPrint.Padding = new Padding(12, 0, 12, 0);
            btnPrint.Size = new Size(120, 44);
            btnPrint.TabIndex = 3;
            btnPrint.Text = "طباعة";
            btnPrint.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(16, 185, 129);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 159, 103);
            btnGenerate.FlatAppearance.MouseOverBackColor = Color.FromArgb(2, 171, 115);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Image = (Image)resources.GetObject("btnGenerate.Image");
            btnGenerate.ImageAlign = ContentAlignment.MiddleLeft;
            btnGenerate.Location = new Point(404, 10);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Padding = new Padding(12, 0, 12, 0);
            btnGenerate.Size = new Size(150, 44);
            btnGenerate.TabIndex = 2;
            btnGenerate.Text = "إصدار الشهادة";
            btnGenerate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // cmbStudent
            // 
            cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudent.FlatStyle = FlatStyle.Flat;
            cmbStudent.Font = new Font("Segoe UI", 11F);
            cmbStudent.ForeColor = Color.FromArgb(17, 24, 39);
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(574, 12);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(300, 28);
            cmbStudent.TabIndex = 1;
            // 
            // lblStudentLabel
            // 
            lblStudentLabel.AutoSize = true;
            lblStudentLabel.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblStudentLabel.Location = new Point(880, 16);
            lblStudentLabel.Name = "lblStudentLabel";
            lblStudentLabel.Size = new Size(42, 19);
            lblStudentLabel.TabIndex = 0;
            lblStudentLabel.Text = "الطالب:";
            // 
            // container
            // 
            container.BackColor = Color.White;
            container.Controls.Add(printablePanel);
            container.Dock = DockStyle.Fill;
            container.Location = new Point(0, 130);
            container.Name = "container";
            container.Padding = new Padding(20);
            container.Size = new Size(960, 590);
            container.TabIndex = 2;
            // 
            // printablePanel
            // 
            printablePanel.BackColor = Color.White;
            printablePanel.Controls.Add(gridReport);
            printablePanel.Controls.Add(lblNoData);
            printablePanel.Controls.Add(reportHeader);
            printablePanel.Controls.Add(summaryPanel);
            printablePanel.Dock = DockStyle.Fill;
            printablePanel.Location = new Point(20, 20);
            printablePanel.Name = "printablePanel";
            printablePanel.Size = new Size(920, 550);
            printablePanel.TabIndex = 0;
            // 
            // gridReport
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            gridReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            gridReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridReport.BackgroundColor = Color.FromArgb(242, 244, 248);
            gridReport.BorderStyle = BorderStyle.None;
            gridReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            gridReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            gridReport.ColumnHeadersHeight = 50;
            gridReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridReport.Columns.AddRange(new DataGridViewColumn[] { colSubject, colCoursework, colMidterm, colFinal, colTotal, colAverage, colGrade });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            gridReport.DefaultCellStyle = dataGridViewCellStyle3;
            gridReport.Dock = DockStyle.Fill;
            gridReport.EnableHeadersVisualStyles = false;
            gridReport.GridColor = Color.FromArgb(226, 232, 240);
            gridReport.Location = new Point(0, 120);
            gridReport.Name = "gridReport";
            gridReport.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            gridReport.RowsDefaultCellStyle = dataGridViewCellStyle4;
            gridReport.RowTemplate.Height = 60;
            gridReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridReport.ShowCellToolTips = false;
            gridReport.Size = new Size(920, 380);
            gridReport.TabIndex = 1;
            // 
            // colSubject
            // 
            colSubject.HeaderText = "اسم المادة";
            colSubject.Name = "Subject";
            colSubject.ReadOnly = true;
            // 
            // colCoursework
            // 
            colCoursework.HeaderText = "أعمال سنة";
            colCoursework.Name = "Coursework";
            colCoursework.ReadOnly = true;
            // 
            // colMidterm
            // 
            colMidterm.HeaderText = "الاختبار النصفي";
            colMidterm.Name = "Midterm";
            colMidterm.ReadOnly = true;
            // 
            // colFinal
            // 
            colFinal.HeaderText = "الاختبار النهائي";
            colFinal.Name = "Final";
            colFinal.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "إجمالي الدرجة";
            colTotal.Name = "Total";
            colTotal.ReadOnly = true;
            // 
            // colAverage
            // 
            colAverage.HeaderText = "المعدل (%)";
            colAverage.Name = "Average";
            colAverage.ReadOnly = true;
            // 
            // colGrade
            // 
            colGrade.HeaderText = "التقدير العام";
            colGrade.Name = "Grade";
            colGrade.ReadOnly = true;
            // 
            // lblNoData
            // 
            lblNoData.Dock = DockStyle.Fill;
            lblNoData.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblNoData.Location = new Point(0, 120);
            lblNoData.Name = "lblNoData";
            lblNoData.Size = new Size(920, 380);
            lblNoData.TabIndex = 2;
            lblNoData.Text = "لا توجد درجات مرصودة لهذا الطالب بعد.";
            lblNoData.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // reportHeader
            // 
            reportHeader.Controls.Add(lblSchool);
            reportHeader.Controls.Add(lblSubTitle);
            reportHeader.Controls.Add(studentInfoPanel);
            reportHeader.Dock = DockStyle.Top;
            reportHeader.Location = new Point(0, 0);
            reportHeader.Name = "reportHeader";
            reportHeader.Size = new Size(920, 120);
            reportHeader.TabIndex = 0;
            // 
            // lblSchool
            // 
            lblSchool.AutoSize = true;
            lblSchool.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSchool.Location = new Point(20, 8);
            lblSchool.Name = "lblSchool";
            lblSchool.Size = new Size(130, 30);
            lblSchool.TabIndex = 0;
            lblSchool.Text = "مدارس SAM";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSubTitle.Location = new Point(20, 40);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(148, 21);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "شهادة درجات الطالب";
            // 
            // studentInfoPanel
            // 
            studentInfoPanel.ColumnCount = 3;
            studentInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            studentInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            studentInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            studentInfoPanel.Controls.Add(lblStudentValue, 0, 0);
            studentInfoPanel.Controls.Add(lblClassValue, 1, 0);
            studentInfoPanel.Controls.Add(lblDateValue, 2, 0);
            studentInfoPanel.Dock = DockStyle.Bottom;
            studentInfoPanel.Location = new Point(0, 80);
            studentInfoPanel.Name = "studentInfoPanel";
            studentInfoPanel.Padding = new Padding(15, 0, 15, 0);
            studentInfoPanel.RowCount = 1;
            studentInfoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            studentInfoPanel.Size = new Size(920, 40);
            studentInfoPanel.TabIndex = 2;
            // 
            // lblStudentValue
            // 
            lblStudentValue.AutoSize = true;
            lblStudentValue.Dock = DockStyle.Fill;
            lblStudentValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStudentValue.Location = new Point(552, 0);
            lblStudentValue.Name = "lblStudentValue";
            lblStudentValue.Size = new Size(350, 40);
            lblStudentValue.TabIndex = 0;
            lblStudentValue.Text = "الطالب: -";
            lblStudentValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblClassValue
            // 
            lblClassValue.AutoSize = true;
            lblClassValue.Dock = DockStyle.Fill;
            lblClassValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblClassValue.Location = new Point(285, 0);
            lblClassValue.Name = "lblClassValue";
            lblClassValue.Size = new Size(261, 40);
            lblClassValue.TabIndex = 1;
            lblClassValue.Text = "الصف: -";
            lblClassValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDateValue
            // 
            lblDateValue.AutoSize = true;
            lblDateValue.Dock = DockStyle.Fill;
            lblDateValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDateValue.Location = new Point(18, 0);
            lblDateValue.Name = "lblDateValue";
            lblDateValue.Size = new Size(261, 40);
            lblDateValue.TabIndex = 2;
            lblDateValue.Text = "تاريخ الإصدار: -";
            lblDateValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // summaryPanel
            // 
            summaryPanel.Controls.Add(lblAverageValue);
            summaryPanel.Dock = DockStyle.Bottom;
            summaryPanel.Location = new Point(0, 500);
            summaryPanel.Name = "summaryPanel";
            summaryPanel.Size = new Size(920, 50);
            summaryPanel.TabIndex = 3;
            // 
            // lblAverageValue
            // 
            lblAverageValue.AutoSize = true;
            lblAverageValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAverageValue.Location = new Point(20, 15);
            lblAverageValue.Name = "lblAverageValue";
            lblAverageValue.Size = new Size(116, 20);
            lblAverageValue.TabIndex = 0;
            lblAverageValue.Text = "المعدل العام: 0%";
            // 
            // ReportCardForm
            // 
            ClientSize = new Size(960, 720);
            Controls.Add(container);
            Controls.Add(actionBar);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(17, 24, 39);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReportCardForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "إصدار الشهادات";
            actionBar.ResumeLayout(false);
            actionBar.PerformLayout();
            container.ResumeLayout(false);
            printablePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridReport).EndInit();
            reportHeader.ResumeLayout(false);
            reportHeader.PerformLayout();
            studentInfoPanel.ResumeLayout(false);
            studentInfoPanel.PerformLayout();
            summaryPanel.ResumeLayout(false);
            summaryPanel.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel actionBar;
        private System.Windows.Forms.Label lblStudentLabel;
        private System.Windows.Forms.ComboBox cmbStudent;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel container;
        private System.Windows.Forms.Panel printablePanel;
        private System.Windows.Forms.Panel reportHeader;
        private System.Windows.Forms.Label lblSchool;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.TableLayoutPanel studentInfoPanel;
        private System.Windows.Forms.Label lblStudentValue;
        private System.Windows.Forms.Label lblClassValue;
        private System.Windows.Forms.Label lblDateValue;
        private DataGridViewTextBoxColumn colSubject;
        private DataGridViewTextBoxColumn colCoursework;
        private DataGridViewTextBoxColumn colMidterm;
        private DataGridViewTextBoxColumn colFinal;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colAverage;
        private DataGridViewTextBoxColumn colGrade;
        private System.Windows.Forms.DataGridView gridReport;
        private System.Windows.Forms.Label lblNoData;
        private System.Windows.Forms.Panel summaryPanel;
        private System.Windows.Forms.Label lblAverageValue;
    }
}
