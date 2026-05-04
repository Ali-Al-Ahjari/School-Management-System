namespace نظام_ادارة_مدرسة.Forms
{
    partial class ManageExamsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageExamsForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblTitle = new Label();
            formPanel = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblClass = new Label();
            cmbClass = new ComboBox();
            lblSubject = new Label();
            cmbSubject = new ComboBox();
            lblExamType = new Label();
            cmbExamType = new ComboBox();
            lblMaxScore = new Label();
            numMaxScore = new NumericUpDown();
            lblDate = new Label();
            dtpExamDate = new DateTimePicker();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            gridContainer = new Panel();
            gridExamSetups = new DataGridView();
            colClassName = new DataGridViewTextBoxColumn();
            colSubjectName = new DataGridViewTextBoxColumn();
            colExamType = new DataGridViewTextBoxColumn();
            colMaxScore = new DataGridViewTextBoxColumn();
            colExamDate = new DataGridViewTextBoxColumn();
            formPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxScore).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            gridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridExamSetups).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(844, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "إعداد الاختبارات (نصفي / نهائي / أعمال سنة)";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // formPanel
            // 
            formPanel.Controls.Add(tableLayoutPanel1);
            formPanel.Dock = DockStyle.Top;
            formPanel.Location = new Point(0, 70);
            formPanel.Name = "formPanel";
            formPanel.Padding = new Padding(25, 10, 25, 10);
            formPanel.Size = new Size(844, 210);
            formPanel.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(lblClass, 0, 0);
            tableLayoutPanel1.Controls.Add(cmbClass, 1, 0);
            tableLayoutPanel1.Controls.Add(lblSubject, 2, 0);
            tableLayoutPanel1.Controls.Add(cmbSubject, 3, 0);
            tableLayoutPanel1.Controls.Add(lblExamType, 0, 1);
            tableLayoutPanel1.Controls.Add(cmbExamType, 1, 1);
            tableLayoutPanel1.Controls.Add(lblMaxScore, 2, 1);
            tableLayoutPanel1.Controls.Add(numMaxScore, 3, 1);
            tableLayoutPanel1.Controls.Add(lblDate, 0, 2);
            tableLayoutPanel1.Controls.Add(dtpExamDate, 1, 2);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 3, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(25, 10);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel1.Size = new Size(794, 190);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblClass
            // 
            lblClass.AutoSize = true;
            lblClass.Dock = DockStyle.Fill;
            lblClass.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblClass.Location = new Point(687, 0);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(104, 63);
            lblClass.TabIndex = 0;
            lblClass.Text = "الصف:";
            lblClass.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbClass
            // 
            cmbClass.Dock = DockStyle.Fill;
            cmbClass.FlatStyle = FlatStyle.Flat;
            cmbClass.Font = new Font("Segoe UI", 11F);
            cmbClass.ForeColor = Color.FromArgb(17, 24, 39);
            cmbClass.FormattingEnabled = true;
            cmbClass.Location = new Point(410, 10);
            cmbClass.Margin = new Padding(3, 10, 3, 3);
            cmbClass.Name = "cmbClass";
            cmbClass.Size = new Size(271, 28);
            cmbClass.TabIndex = 1;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Dock = DockStyle.Fill;
            lblSubject.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblSubject.Location = new Point(280, 0);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(124, 63);
            lblSubject.TabIndex = 2;
            lblSubject.Text = "المادة:";
            lblSubject.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbSubject
            // 
            cmbSubject.Dock = DockStyle.Fill;
            cmbSubject.FlatStyle = FlatStyle.Flat;
            cmbSubject.Font = new Font("Segoe UI", 11F);
            cmbSubject.ForeColor = Color.FromArgb(17, 24, 39);
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Location = new Point(3, 10);
            cmbSubject.Margin = new Padding(3, 10, 3, 3);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(271, 28);
            cmbSubject.TabIndex = 3;
            // 
            // lblExamType
            // 
            lblExamType.AutoSize = true;
            lblExamType.Dock = DockStyle.Fill;
            lblExamType.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblExamType.Location = new Point(687, 63);
            lblExamType.Name = "lblExamType";
            lblExamType.Size = new Size(104, 63);
            lblExamType.TabIndex = 4;
            lblExamType.Text = "نوع الاختبار:";
            lblExamType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbExamType
            // 
            cmbExamType.Dock = DockStyle.Fill;
            cmbExamType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExamType.FlatStyle = FlatStyle.Flat;
            cmbExamType.Font = new Font("Segoe UI", 11F);
            cmbExamType.ForeColor = Color.FromArgb(17, 24, 39);
            cmbExamType.FormattingEnabled = true;
            cmbExamType.Location = new Point(410, 73);
            cmbExamType.Margin = new Padding(3, 10, 3, 3);
            cmbExamType.Name = "cmbExamType";
            cmbExamType.Size = new Size(271, 28);
            cmbExamType.TabIndex = 5;
            // 
            // lblMaxScore
            // 
            lblMaxScore.AutoSize = true;
            lblMaxScore.Dock = DockStyle.Fill;
            lblMaxScore.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblMaxScore.Location = new Point(280, 63);
            lblMaxScore.Name = "lblMaxScore";
            lblMaxScore.Size = new Size(124, 63);
            lblMaxScore.TabIndex = 6;
            lblMaxScore.Text = "الدرجة العظمى:";
            lblMaxScore.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numMaxScore
            // 
            numMaxScore.BorderStyle = BorderStyle.FixedSingle;
            numMaxScore.DecimalPlaces = 2;
            numMaxScore.Dock = DockStyle.Fill;
            numMaxScore.Font = new Font("Segoe UI", 11F);
            numMaxScore.ForeColor = Color.FromArgb(17, 24, 39);
            numMaxScore.Location = new Point(3, 73);
            numMaxScore.Margin = new Padding(3, 10, 3, 3);
            numMaxScore.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numMaxScore.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMaxScore.Name = "numMaxScore";
            numMaxScore.Size = new Size(271, 27);
            numMaxScore.TabIndex = 7;
            numMaxScore.TextAlign = HorizontalAlignment.Center;
            numMaxScore.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Dock = DockStyle.Fill;
            lblDate.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblDate.Location = new Point(687, 126);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(104, 64);
            lblDate.TabIndex = 8;
            lblDate.Text = "تاريخ الاختبار:";
            lblDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpExamDate
            // 
            dtpExamDate.CalendarForeColor = Color.FromArgb(17, 24, 39);
            dtpExamDate.CalendarMonthBackground = Color.FromArgb(255, 255, 255);
            dtpExamDate.CalendarTitleBackColor = Color.FromArgb(79, 70, 229);
            dtpExamDate.CalendarTitleForeColor = Color.White;
            dtpExamDate.CalendarTrailingForeColor = Color.FromArgb(156, 163, 175);
            dtpExamDate.Dock = DockStyle.Fill;
            dtpExamDate.Font = new Font("Segoe UI", 11F);
            dtpExamDate.Format = DateTimePickerFormat.Short;
            dtpExamDate.Location = new Point(410, 136);
            dtpExamDate.Margin = new Padding(3, 10, 3, 3);
            dtpExamDate.Name = "dtpExamDate";
            dtpExamDate.Size = new Size(271, 27);
            dtpExamDate.TabIndex = 9;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnCancel);
            flowLayoutPanel1.Controls.Add(btnSave);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(3, 129);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(0, 5, 0, 0);
            flowLayoutPanel1.Size = new Size(271, 58);
            flowLayoutPanel1.TabIndex = 10;
            flowLayoutPanel1.WrapContents = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 206, 214);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(212, 218, 226);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Variable Display", 11F, FontStyle.Bold);
            btnCancel.Image = (Image)resources.GetObject("btnCancel.Image");
            btnCancel.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancel.Location = new Point(0, 5);
            btnCancel.Margin = new Padding(10, 0, 0, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(12, 0, 12, 0);
            btnCancel.Size = new Size(100, 44);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "إلغاء";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(139, 92, 246);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(113, 66, 220);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(125, 78, 232);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Variable Display", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Image = (Image)resources.GetObject("btnSave.Image");
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(110, 5);
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(12, 0, 12, 0);
            btnSave.Size = new Size(160, 44);
            btnSave.TabIndex = 0;
            btnSave.Text = "حفظ الإعداد";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // gridContainer
            // 
            gridContainer.BackColor = Color.White;
            gridContainer.Controls.Add(gridExamSetups);
            gridContainer.Dock = DockStyle.Fill;
            gridContainer.Location = new Point(0, 280);
            gridContainer.Name = "gridContainer";
            gridContainer.Padding = new Padding(15);
            gridContainer.Size = new Size(844, 301);
            gridContainer.TabIndex = 2;
            // 
            // gridExamSetups
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            gridExamSetups.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            gridExamSetups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridExamSetups.BackgroundColor = Color.FromArgb(242, 244, 248);
            gridExamSetups.BorderStyle = BorderStyle.None;
            gridExamSetups.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridExamSetups.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            gridExamSetups.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            gridExamSetups.ColumnHeadersHeight = 50;
            gridExamSetups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridExamSetups.Columns.AddRange(new DataGridViewColumn[] { colClassName, colSubjectName, colExamType, colMaxScore, colExamDate });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            gridExamSetups.DefaultCellStyle = dataGridViewCellStyle3;
            gridExamSetups.Dock = DockStyle.Fill;
            gridExamSetups.EnableHeadersVisualStyles = false;
            gridExamSetups.GridColor = Color.FromArgb(226, 232, 240);
            gridExamSetups.Location = new Point(15, 15);
            gridExamSetups.Name = "gridExamSetups";
            gridExamSetups.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            gridExamSetups.RowsDefaultCellStyle = dataGridViewCellStyle4;
            gridExamSetups.RowTemplate.Height = 60;
            gridExamSetups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridExamSetups.ShowCellToolTips = false;
            gridExamSetups.Size = new Size(814, 271);
            gridExamSetups.TabIndex = 0;
            // 
            // colClassName
            // 
            colClassName.HeaderText = "الصف الدراسي";
            colClassName.Name = "colClassName";
            colClassName.ReadOnly = true;
            // 
            // colSubjectName
            // 
            colSubjectName.HeaderText = "اسم المادة";
            colSubjectName.Name = "colSubjectName";
            colSubjectName.ReadOnly = true;
            // 
            // colExamType
            // 
            colExamType.HeaderText = "نوع الاختبار";
            colExamType.Name = "colExamType";
            colExamType.ReadOnly = true;
            // 
            // colMaxScore
            // 
            colMaxScore.HeaderText = "الدرجة العظمى";
            colMaxScore.Name = "colMaxScore";
            colMaxScore.ReadOnly = true;
            // 
            // colExamDate
            // 
            colExamDate.HeaderText = "تاريخ الاختبار";
            colExamDate.Name = "colExamDate";
            colExamDate.ReadOnly = true;
            // 
            // ManageExamsForm
            // 
            ClientSize = new Size(844, 581);
            Controls.Add(gridContainer);
            Controls.Add(formPanel);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(17, 24, 39);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManageExamsForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "إعداد الاختبارات";
            formPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxScore).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            gridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridExamSetups).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel formPanel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.ComboBox cmbSubject;
        private System.Windows.Forms.Label lblExamType;
        private System.Windows.Forms.ComboBox cmbExamType;
        private System.Windows.Forms.Label lblMaxScore;
        private System.Windows.Forms.NumericUpDown numMaxScore;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpExamDate;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel gridContainer;
        private DataGridViewTextBoxColumn colClassName;
        private DataGridViewTextBoxColumn colSubjectName;
        private DataGridViewTextBoxColumn colExamType;
        private DataGridViewTextBoxColumn colMaxScore;
        private DataGridViewTextBoxColumn colExamDate;
        private System.Windows.Forms.DataGridView gridExamSetups;
    }
}
