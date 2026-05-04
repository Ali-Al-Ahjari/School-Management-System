namespace نظام_ادارة_مدرسة.Forms
{
    partial class RecordGradesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RecordGradesForm));
            lblTitle = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblStudent = new Label();
            cmbStudent = new ComboBox();
            lblClass = new Label();
            txtClass = new TextBox();
            lblSubject = new Label();
            cmbSubject = new ComboBox();
            lblCoursework = new Label();
            panelCoursework = new Panel();
            numCoursework = new NumericUpDown();
            lblCourseworkMax = new Label();
            lblMidterm = new Label();
            panelMidterm = new Panel();
            numMidterm = new NumericUpDown();
            lblMidtermMax = new Label();
            lblFinal = new Label();
            panelFinal = new Panel();
            numFinal = new NumericUpDown();
            lblFinalMax = new Label();
            lblAveragePreview = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            tableLayoutPanel1.SuspendLayout();
            panelCoursework.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCoursework).BeginInit();
            panelMidterm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMidterm).BeginInit();
            panelFinal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numFinal).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(544, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "رصد درجات الطالب وحساب المعدل تلقائياً";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(lblStudent, 0, 0);
            tableLayoutPanel1.Controls.Add(cmbStudent, 0, 1);
            tableLayoutPanel1.Controls.Add(lblClass, 0, 2);
            tableLayoutPanel1.Controls.Add(txtClass, 0, 3);
            tableLayoutPanel1.Controls.Add(lblSubject, 0, 4);
            tableLayoutPanel1.Controls.Add(cmbSubject, 0, 5);
            tableLayoutPanel1.Controls.Add(lblCoursework, 0, 6);
            tableLayoutPanel1.Controls.Add(panelCoursework, 0, 7);
            tableLayoutPanel1.Controls.Add(lblMidterm, 0, 8);
            tableLayoutPanel1.Controls.Add(panelMidterm, 0, 9);
            tableLayoutPanel1.Controls.Add(lblFinal, 0, 10);
            tableLayoutPanel1.Controls.Add(panelFinal, 0, 11);
            tableLayoutPanel1.Controls.Add(lblAveragePreview, 0, 12);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 13);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 70);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(35, 10, 35, 10);
            tableLayoutPanel1.RowCount = 14;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.Size = new Size(544, 451);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // lblStudent
            // 
            lblStudent.AutoSize = true;
            lblStudent.Dock = DockStyle.Fill;
            lblStudent.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblStudent.Location = new Point(38, 10);
            lblStudent.Name = "lblStudent";
            lblStudent.Size = new Size(468, 22);
            lblStudent.TabIndex = 0;
            lblStudent.Text = "الطالب:";
            lblStudent.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbStudent
            // 
            cmbStudent.Dock = DockStyle.Fill;
            cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudent.FlatStyle = FlatStyle.Flat;
            cmbStudent.Font = new Font("Segoe UI", 11F);
            cmbStudent.ForeColor = Color.FromArgb(17, 24, 39);
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(38, 35);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(468, 28);
            cmbStudent.TabIndex = 1;
            cmbStudent.SelectedIndexChanged += cmbStudent_SelectedIndexChanged;
            // 
            // lblClass
            // 
            lblClass.AutoSize = true;
            lblClass.Dock = DockStyle.Fill;
            lblClass.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblClass.Location = new Point(38, 67);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(468, 22);
            lblClass.TabIndex = 2;
            lblClass.Text = "الصف:";
            lblClass.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtClass
            // 
            txtClass.BackColor = Color.FromArgb(243, 244, 246);
            txtClass.BorderStyle = BorderStyle.FixedSingle;
            txtClass.Dock = DockStyle.Fill;
            txtClass.Font = new Font("Segoe UI", 11F);
            txtClass.ForeColor = Color.FromArgb(107, 114, 128);
            txtClass.Location = new Point(38, 92);
            txtClass.Name = "txtClass";
            txtClass.ReadOnly = true;
            txtClass.Size = new Size(468, 27);
            txtClass.TabIndex = 3;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Dock = DockStyle.Fill;
            lblSubject.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblSubject.Location = new Point(38, 124);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(468, 22);
            lblSubject.TabIndex = 4;
            lblSubject.Text = "المادة:";
            lblSubject.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbSubject
            // 
            cmbSubject.Dock = DockStyle.Fill;
            cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubject.FlatStyle = FlatStyle.Flat;
            cmbSubject.Font = new Font("Segoe UI", 11F);
            cmbSubject.ForeColor = Color.FromArgb(17, 24, 39);
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Location = new Point(38, 149);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(468, 28);
            cmbSubject.TabIndex = 5;
            cmbSubject.SelectedIndexChanged += cmbSubject_SelectedIndexChanged;
            // 
            // lblCoursework
            // 
            lblCoursework.AutoSize = true;
            lblCoursework.Dock = DockStyle.Fill;
            lblCoursework.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblCoursework.Location = new Point(38, 181);
            lblCoursework.Name = "lblCoursework";
            lblCoursework.Size = new Size(468, 22);
            lblCoursework.TabIndex = 6;
            lblCoursework.Text = "أعمال سنة:";
            lblCoursework.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelCoursework
            // 
            panelCoursework.Controls.Add(numCoursework);
            panelCoursework.Controls.Add(lblCourseworkMax);
            panelCoursework.Dock = DockStyle.Fill;
            panelCoursework.Location = new Point(35, 203);
            panelCoursework.Margin = new Padding(0);
            panelCoursework.Name = "panelCoursework";
            panelCoursework.Size = new Size(474, 35);
            panelCoursework.TabIndex = 7;
            // 
            // numCoursework
            // 
            numCoursework.BorderStyle = BorderStyle.FixedSingle;
            numCoursework.DecimalPlaces = 2;
            numCoursework.Dock = DockStyle.Left;
            numCoursework.Font = new Font("Segoe UI", 11F);
            numCoursework.ForeColor = Color.FromArgb(17, 24, 39);
            numCoursework.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numCoursework.Location = new Point(0, 0);
            numCoursework.Name = "numCoursework";
            numCoursework.Size = new Size(350, 27);
            numCoursework.TabIndex = 0;
            numCoursework.TextAlign = HorizontalAlignment.Center;
            // 
            // lblCourseworkMax
            // 
            lblCourseworkMax.AutoSize = true;
            lblCourseworkMax.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblCourseworkMax.Location = new Point(360, 5);
            lblCourseworkMax.Name = "lblCourseworkMax";
            lblCourseworkMax.Size = new Size(49, 19);
            lblCourseworkMax.TabIndex = 1;
            lblCourseworkMax.Text = "من 100";
            // 
            // lblMidterm
            // 
            lblMidterm.AutoSize = true;
            lblMidterm.Dock = DockStyle.Fill;
            lblMidterm.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblMidterm.Location = new Point(38, 238);
            lblMidterm.Name = "lblMidterm";
            lblMidterm.Size = new Size(468, 22);
            lblMidterm.TabIndex = 8;
            lblMidterm.Text = "نصفي:";
            lblMidterm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelMidterm
            // 
            panelMidterm.Controls.Add(numMidterm);
            panelMidterm.Controls.Add(lblMidtermMax);
            panelMidterm.Dock = DockStyle.Fill;
            panelMidterm.Location = new Point(35, 260);
            panelMidterm.Margin = new Padding(0);
            panelMidterm.Name = "panelMidterm";
            panelMidterm.Size = new Size(474, 35);
            panelMidterm.TabIndex = 9;
            // 
            // numMidterm
            // 
            numMidterm.BorderStyle = BorderStyle.FixedSingle;
            numMidterm.DecimalPlaces = 2;
            numMidterm.Dock = DockStyle.Left;
            numMidterm.Font = new Font("Segoe UI", 11F);
            numMidterm.ForeColor = Color.FromArgb(17, 24, 39);
            numMidterm.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numMidterm.Location = new Point(0, 0);
            numMidterm.Name = "numMidterm";
            numMidterm.Size = new Size(350, 27);
            numMidterm.TabIndex = 0;
            numMidterm.TextAlign = HorizontalAlignment.Center;
            // 
            // lblMidtermMax
            // 
            lblMidtermMax.AutoSize = true;
            lblMidtermMax.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblMidtermMax.Location = new Point(360, 5);
            lblMidtermMax.Name = "lblMidtermMax";
            lblMidtermMax.Size = new Size(49, 19);
            lblMidtermMax.TabIndex = 1;
            lblMidtermMax.Text = "من 100";
            // 
            // lblFinal
            // 
            lblFinal.AutoSize = true;
            lblFinal.Dock = DockStyle.Fill;
            lblFinal.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblFinal.Location = new Point(38, 295);
            lblFinal.Name = "lblFinal";
            lblFinal.Size = new Size(468, 22);
            lblFinal.TabIndex = 10;
            lblFinal.Text = "نهائي:";
            lblFinal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelFinal
            // 
            panelFinal.Controls.Add(numFinal);
            panelFinal.Controls.Add(lblFinalMax);
            panelFinal.Dock = DockStyle.Fill;
            panelFinal.Location = new Point(35, 317);
            panelFinal.Margin = new Padding(0);
            panelFinal.Name = "panelFinal";
            panelFinal.Size = new Size(474, 35);
            panelFinal.TabIndex = 11;
            // 
            // numFinal
            // 
            numFinal.BorderStyle = BorderStyle.FixedSingle;
            numFinal.DecimalPlaces = 2;
            numFinal.Dock = DockStyle.Left;
            numFinal.Font = new Font("Segoe UI", 11F);
            numFinal.ForeColor = Color.FromArgb(17, 24, 39);
            numFinal.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numFinal.Location = new Point(0, 0);
            numFinal.Name = "numFinal";
            numFinal.Size = new Size(350, 27);
            numFinal.TabIndex = 0;
            numFinal.TextAlign = HorizontalAlignment.Center;
            // 
            // lblFinalMax
            // 
            lblFinalMax.AutoSize = true;
            lblFinalMax.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblFinalMax.Location = new Point(360, 5);
            lblFinalMax.Name = "lblFinalMax";
            lblFinalMax.Size = new Size(49, 19);
            lblFinalMax.TabIndex = 1;
            lblFinalMax.Text = "من 100";
            // 
            // lblAveragePreview
            // 
            lblAveragePreview.AutoSize = true;
            lblAveragePreview.Dock = DockStyle.Fill;
            lblAveragePreview.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAveragePreview.Location = new Point(38, 352);
            lblAveragePreview.Name = "lblAveragePreview";
            lblAveragePreview.Padding = new Padding(0, 5, 0, 0);
            lblAveragePreview.Size = new Size(468, 35);
            lblAveragePreview.TabIndex = 12;
            lblAveragePreview.Text = "المعدل المتوقع: 0%";
            lblAveragePreview.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnCancel);
            flowLayoutPanel1.Controls.Add(btnSave);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(35, 397);
            flowLayoutPanel1.Margin = new Padding(0, 10, 0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(474, 44);
            flowLayoutPanel1.TabIndex = 13;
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
            btnCancel.Location = new Point(0, 0);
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
            btnSave.BackColor = Color.FromArgb(59, 130, 246);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 104, 220);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 116, 232);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Variable Display", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Image = (Image)resources.GetObject("btnSave.Image");
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(110, 0);
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(12, 0, 12, 0);
            btnSave.Size = new Size(160, 44);
            btnSave.TabIndex = 0;
            btnSave.Text = "حفظ الدرجات";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // RecordGradesForm
            // 
            ClientSize = new Size(544, 521);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(17, 24, 39);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RecordGradesForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "رصد الدرجات";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panelCoursework.ResumeLayout(false);
            panelCoursework.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCoursework).EndInit();
            panelMidterm.ResumeLayout(false);
            panelMidterm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMidterm).EndInit();
            panelFinal.ResumeLayout(false);
            panelFinal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numFinal).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.ComboBox cmbStudent;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.TextBox txtClass;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.ComboBox cmbSubject;
        private System.Windows.Forms.Label lblCoursework;
        private System.Windows.Forms.Panel panelCoursework;
        private System.Windows.Forms.NumericUpDown numCoursework;
        private System.Windows.Forms.Label lblCourseworkMax;
        private System.Windows.Forms.Label lblMidterm;
        private System.Windows.Forms.Panel panelMidterm;
        private System.Windows.Forms.NumericUpDown numMidterm;
        private System.Windows.Forms.Label lblMidtermMax;
        private System.Windows.Forms.Label lblFinal;
        private System.Windows.Forms.Panel panelFinal;
        private System.Windows.Forms.NumericUpDown numFinal;
        private System.Windows.Forms.Label lblFinalMax;
        private System.Windows.Forms.Label lblAveragePreview;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}