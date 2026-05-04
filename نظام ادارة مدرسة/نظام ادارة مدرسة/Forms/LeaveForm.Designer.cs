namespace نظام_ادارة_مدرسة.Forms
{
    partial class LeaveForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LeaveForm));
            root = new TableLayoutPanel();
            lblTitle = new Label();
            fields = new TableLayoutPanel();
            rowEmployee = new TableLayoutPanel();
            lblEmployee = new Label();
            _cmbEmployee = new ComboBox();
            rowLeaveType = new TableLayoutPanel();
            lblLeaveType = new Label();
            _cmbLeaveType = new ComboBox();
            rowStart = new TableLayoutPanel();
            lblStart = new Label();
            _dtpStart = new DateTimePicker();
            rowEnd = new TableLayoutPanel();
            lblEnd = new Label();
            _dtpEnd = new DateTimePicker();
            rowApprovalStatus = new TableLayoutPanel();
            lblApprovalStatus = new Label();
            _cmbApprovalStatus = new ComboBox();
            rowNotes = new TableLayoutPanel();
            lblNotes = new Label();
            _txtNotes = new TextBox();
            actions = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            root.SuspendLayout();
            fields.SuspendLayout();
            rowEmployee.SuspendLayout();
            rowLeaveType.SuspendLayout();
            rowStart.SuspendLayout();
            rowEnd.SuspendLayout();
            rowApprovalStatus.SuspendLayout();
            rowNotes.SuspendLayout();
            actions.SuspendLayout();
            SuspendLayout();
            // 
            // root
            // 
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.Controls.Add(lblTitle, 0, 0);
            root.Controls.Add(fields, 0, 1);
            root.Controls.Add(actions, 0, 2);
            root.Dock = DockStyle.Fill;
            root.Location = new Point(0, 0);
            root.Name = "root";
            root.Padding = new Padding(20);
            root.RowCount = 3;
            root.RowStyles.Add(new RowStyle());
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle());
            root.Size = new Size(524, 624);
            root.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Margin = new Padding(0, 0, 0, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(484, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "طلب/تسجيل إجازة";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // fields
            // 
            fields.ColumnCount = 1;
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.Controls.Add(rowEmployee, 0, 0);
            fields.Controls.Add(rowLeaveType, 0, 1);
            fields.Controls.Add(rowStart, 0, 2);
            fields.Controls.Add(rowEnd, 0, 3);
            fields.Controls.Add(rowApprovalStatus, 0, 4);
            fields.Controls.Add(rowNotes, 0, 5);
            fields.Dock = DockStyle.Fill;
            fields.Location = new Point(23, 88);
            fields.Name = "fields";
            fields.RowCount = 7;
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            fields.Size = new Size(478, 451);
            fields.TabIndex = 1;
            // 
            // rowEmployee
            // 
            rowEmployee.AutoSize = true;
            rowEmployee.ColumnCount = 1;
            rowEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowEmployee.Controls.Add(lblEmployee, 0, 0);
            rowEmployee.Controls.Add(_cmbEmployee, 0, 1);
            rowEmployee.Dock = DockStyle.Top;
            rowEmployee.Location = new Point(0, 0);
            rowEmployee.Margin = new Padding(0, 0, 0, 12);
            rowEmployee.Name = "rowEmployee";
            rowEmployee.RowCount = 2;
            rowEmployee.RowStyles.Add(new RowStyle());
            rowEmployee.RowStyles.Add(new RowStyle());
            rowEmployee.Size = new Size(478, 52);
            rowEmployee.TabIndex = 0;
            // 
            // lblEmployee
            // 
            lblEmployee.Dock = DockStyle.Top;
            lblEmployee.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblEmployee.Location = new Point(0, 0);
            lblEmployee.Margin = new Padding(0);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(478, 24);
            lblEmployee.TabIndex = 0;
            lblEmployee.Text = "الموظف/المعلم:";
            lblEmployee.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _cmbEmployee
            // 
            _cmbEmployee.Dock = DockStyle.Top;
            _cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbEmployee.FlatStyle = FlatStyle.Flat;
            _cmbEmployee.Font = new Font("Segoe UI", 11F);
            _cmbEmployee.ForeColor = Color.FromArgb(17, 24, 39);
            _cmbEmployee.Location = new Point(0, 24);
            _cmbEmployee.Margin = new Padding(0);
            _cmbEmployee.Name = "_cmbEmployee";
            _cmbEmployee.Size = new Size(478, 28);
            _cmbEmployee.TabIndex = 1;
            // 
            // rowLeaveType
            // 
            rowLeaveType.AutoSize = true;
            rowLeaveType.ColumnCount = 1;
            rowLeaveType.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowLeaveType.Controls.Add(lblLeaveType, 0, 0);
            rowLeaveType.Controls.Add(_cmbLeaveType, 0, 1);
            rowLeaveType.Dock = DockStyle.Top;
            rowLeaveType.Location = new Point(0, 64);
            rowLeaveType.Margin = new Padding(0, 0, 0, 12);
            rowLeaveType.Name = "rowLeaveType";
            rowLeaveType.RowCount = 2;
            rowLeaveType.RowStyles.Add(new RowStyle());
            rowLeaveType.RowStyles.Add(new RowStyle());
            rowLeaveType.Size = new Size(478, 52);
            rowLeaveType.TabIndex = 1;
            // 
            // lblLeaveType
            // 
            lblLeaveType.Dock = DockStyle.Top;
            lblLeaveType.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblLeaveType.Location = new Point(0, 0);
            lblLeaveType.Margin = new Padding(0);
            lblLeaveType.Name = "lblLeaveType";
            lblLeaveType.Size = new Size(478, 24);
            lblLeaveType.TabIndex = 0;
            lblLeaveType.Text = "نوع الإجازة:";
            lblLeaveType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _cmbLeaveType
            // 
            _cmbLeaveType.Dock = DockStyle.Top;
            _cmbLeaveType.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbLeaveType.FlatStyle = FlatStyle.Flat;
            _cmbLeaveType.Font = new Font("Segoe UI", 11F);
            _cmbLeaveType.ForeColor = Color.FromArgb(17, 24, 39);
            _cmbLeaveType.FormattingEnabled = true;
            _cmbLeaveType.Items.AddRange(new object[] { "إجازة سنوية", "إجازة مرضية", "إجازة اضطرارية", "إجازة أمومة", "إجازة بدون راتب" });
            _cmbLeaveType.Location = new Point(0, 24);
            _cmbLeaveType.Margin = new Padding(0);
            _cmbLeaveType.Name = "_cmbLeaveType";
            _cmbLeaveType.Size = new Size(478, 28);
            _cmbLeaveType.TabIndex = 1;
            // 
            // rowStart
            // 
            rowStart.AutoSize = true;
            rowStart.ColumnCount = 1;
            rowStart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowStart.Controls.Add(lblStart, 0, 0);
            rowStart.Controls.Add(_dtpStart, 0, 1);
            rowStart.Dock = DockStyle.Top;
            rowStart.Location = new Point(0, 128);
            rowStart.Margin = new Padding(0, 0, 0, 12);
            rowStart.Name = "rowStart";
            rowStart.RowCount = 2;
            rowStart.RowStyles.Add(new RowStyle());
            rowStart.RowStyles.Add(new RowStyle());
            rowStart.Size = new Size(478, 51);
            rowStart.TabIndex = 2;
            // 
            // lblStart
            // 
            lblStart.Dock = DockStyle.Top;
            lblStart.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblStart.Location = new Point(0, 0);
            lblStart.Margin = new Padding(0);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(478, 24);
            lblStart.TabIndex = 0;
            lblStart.Text = "من تاريخ:";
            lblStart.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _dtpStart
            // 
            _dtpStart.CalendarForeColor = Color.FromArgb(17, 24, 39);
            _dtpStart.CalendarMonthBackground = Color.FromArgb(255, 255, 255);
            _dtpStart.CalendarTitleBackColor = Color.FromArgb(79, 70, 229);
            _dtpStart.CalendarTitleForeColor = Color.White;
            _dtpStart.CalendarTrailingForeColor = Color.FromArgb(156, 163, 175);
            _dtpStart.Dock = DockStyle.Top;
            _dtpStart.Font = new Font("Segoe UI", 11F);
            _dtpStart.Format = DateTimePickerFormat.Short;
            _dtpStart.Location = new Point(0, 24);
            _dtpStart.Margin = new Padding(0);
            _dtpStart.Name = "_dtpStart";
            _dtpStart.Size = new Size(478, 27);
            _dtpStart.TabIndex = 1;
            // 
            // rowEnd
            // 
            rowEnd.AutoSize = true;
            rowEnd.ColumnCount = 1;
            rowEnd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowEnd.Controls.Add(lblEnd, 0, 0);
            rowEnd.Controls.Add(_dtpEnd, 0, 1);
            rowEnd.Dock = DockStyle.Top;
            rowEnd.Location = new Point(0, 191);
            rowEnd.Margin = new Padding(0, 0, 0, 12);
            rowEnd.Name = "rowEnd";
            rowEnd.RowCount = 2;
            rowEnd.RowStyles.Add(new RowStyle());
            rowEnd.RowStyles.Add(new RowStyle());
            rowEnd.Size = new Size(478, 51);
            rowEnd.TabIndex = 3;
            // 
            // lblEnd
            // 
            lblEnd.Dock = DockStyle.Top;
            lblEnd.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblEnd.Location = new Point(0, 0);
            lblEnd.Margin = new Padding(0);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(478, 24);
            lblEnd.TabIndex = 0;
            lblEnd.Text = "إلى تاريخ:";
            lblEnd.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _dtpEnd
            // 
            _dtpEnd.CalendarForeColor = Color.FromArgb(17, 24, 39);
            _dtpEnd.CalendarMonthBackground = Color.FromArgb(255, 255, 255);
            _dtpEnd.CalendarTitleBackColor = Color.FromArgb(79, 70, 229);
            _dtpEnd.CalendarTitleForeColor = Color.White;
            _dtpEnd.CalendarTrailingForeColor = Color.FromArgb(156, 163, 175);
            _dtpEnd.Dock = DockStyle.Top;
            _dtpEnd.Font = new Font("Segoe UI", 11F);
            _dtpEnd.Format = DateTimePickerFormat.Short;
            _dtpEnd.Location = new Point(0, 24);
            _dtpEnd.Margin = new Padding(0);
            _dtpEnd.Name = "_dtpEnd";
            _dtpEnd.Size = new Size(478, 27);
            _dtpEnd.TabIndex = 1;
            // 
            // rowApprovalStatus
            // 
            rowApprovalStatus.AutoSize = true;
            rowApprovalStatus.ColumnCount = 1;
            rowApprovalStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowApprovalStatus.Controls.Add(lblApprovalStatus, 0, 0);
            rowApprovalStatus.Controls.Add(_cmbApprovalStatus, 0, 1);
            rowApprovalStatus.Dock = DockStyle.Top;
            rowApprovalStatus.Location = new Point(0, 254);
            rowApprovalStatus.Margin = new Padding(0, 0, 0, 12);
            rowApprovalStatus.Name = "rowApprovalStatus";
            rowApprovalStatus.RowCount = 2;
            rowApprovalStatus.RowStyles.Add(new RowStyle());
            rowApprovalStatus.RowStyles.Add(new RowStyle());
            rowApprovalStatus.Size = new Size(478, 52);
            rowApprovalStatus.TabIndex = 4;
            // 
            // lblApprovalStatus
            // 
            lblApprovalStatus.Dock = DockStyle.Top;
            lblApprovalStatus.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblApprovalStatus.Location = new Point(0, 0);
            lblApprovalStatus.Margin = new Padding(0);
            lblApprovalStatus.Name = "lblApprovalStatus";
            lblApprovalStatus.Size = new Size(478, 24);
            lblApprovalStatus.TabIndex = 0;
            lblApprovalStatus.Text = "حالة الطلب:";
            lblApprovalStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _cmbApprovalStatus
            // 
            _cmbApprovalStatus.Dock = DockStyle.Top;
            _cmbApprovalStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbApprovalStatus.FlatStyle = FlatStyle.Flat;
            _cmbApprovalStatus.Font = new Font("Segoe UI", 11F);
            _cmbApprovalStatus.ForeColor = Color.FromArgb(17, 24, 39);
            _cmbApprovalStatus.FormattingEnabled = true;
            _cmbApprovalStatus.Items.AddRange(new object[] { "معتمدة", "قيد المراجعة", "مرفوضة" });
            _cmbApprovalStatus.Location = new Point(0, 24);
            _cmbApprovalStatus.Margin = new Padding(0);
            _cmbApprovalStatus.Name = "_cmbApprovalStatus";
            _cmbApprovalStatus.Size = new Size(478, 28);
            _cmbApprovalStatus.TabIndex = 1;
            // 
            // rowNotes
            // 
            rowNotes.AutoSize = true;
            rowNotes.ColumnCount = 1;
            rowNotes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowNotes.Controls.Add(lblNotes, 0, 0);
            rowNotes.Controls.Add(_txtNotes, 0, 1);
            rowNotes.Dock = DockStyle.Top;
            rowNotes.Location = new Point(0, 318);
            rowNotes.Margin = new Padding(0, 0, 0, 12);
            rowNotes.Name = "rowNotes";
            rowNotes.RowCount = 2;
            rowNotes.RowStyles.Add(new RowStyle());
            rowNotes.RowStyles.Add(new RowStyle());
            rowNotes.Size = new Size(478, 114);
            rowNotes.TabIndex = 5;
            // 
            // lblNotes
            // 
            lblNotes.Dock = DockStyle.Top;
            lblNotes.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblNotes.Location = new Point(0, 0);
            lblNotes.Margin = new Padding(0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(478, 24);
            lblNotes.TabIndex = 0;
            lblNotes.Text = "ملاحظات:";
            lblNotes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _txtNotes
            // 
            _txtNotes.BorderStyle = BorderStyle.FixedSingle;
            _txtNotes.Dock = DockStyle.Top;
            _txtNotes.Font = new Font("Segoe UI", 11F);
            _txtNotes.ForeColor = Color.FromArgb(17, 24, 39);
            _txtNotes.Location = new Point(0, 24);
            _txtNotes.Margin = new Padding(0);
            _txtNotes.Multiline = true;
            _txtNotes.Name = "_txtNotes";
            _txtNotes.ScrollBars = ScrollBars.Vertical;
            _txtNotes.Size = new Size(478, 90);
            _txtNotes.TabIndex = 1;
            // 
            // actions
            // 
            actions.AutoSize = true;
            actions.Controls.Add(btnCancel);
            actions.Controls.Add(btnSave);
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.RightToLeft;
            actions.Location = new Point(23, 545);
            actions.Name = "actions";
            actions.Padding = new Padding(0, 12, 0, 0);
            actions.Size = new Size(478, 56);
            actions.TabIndex = 2;
            actions.WrapContents = false;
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
            btnCancel.Location = new Point(0, 12);
            btnCancel.Margin = new Padding(8, 0, 0, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(12, 0, 12, 0);
            btnCancel.Size = new Size(110, 44);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "إلغاء";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(16, 185, 129);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 159, 103);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(2, 171, 115);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Variable Display", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Image = (Image)resources.GetObject("btnSave.Image");
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(118, 12);
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(12, 0, 12, 0);
            btnSave.Size = new Size(140, 44);
            btnSave.TabIndex = 1;
            btnSave.Text = "حفظ الإجازة";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // LeaveForm
            // 
            ClientSize = new Size(524, 624);
            Controls.Add(root);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(17, 24, 39);
            MinimizeBox = false;
            MinimumSize = new Size(500, 640);
            Name = "LeaveForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "تسجيل إجازة";
            root.ResumeLayout(false);
            root.PerformLayout();
            fields.ResumeLayout(false);
            fields.PerformLayout();
            rowEmployee.ResumeLayout(false);
            rowLeaveType.ResumeLayout(false);
            rowStart.ResumeLayout(false);
            rowEnd.ResumeLayout(false);
            rowApprovalStatus.ResumeLayout(false);
            rowNotes.ResumeLayout(false);
            rowNotes.PerformLayout();
            actions.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TableLayoutPanel fields;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;

        private System.Windows.Forms.TableLayoutPanel rowEmployee;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox _cmbEmployee;

        private System.Windows.Forms.TableLayoutPanel rowLeaveType;
        private System.Windows.Forms.Label lblLeaveType;
        private System.Windows.Forms.ComboBox _cmbLeaveType;

        private System.Windows.Forms.TableLayoutPanel rowStart;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker _dtpStart;

        private System.Windows.Forms.TableLayoutPanel rowEnd;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker _dtpEnd;

        private System.Windows.Forms.TableLayoutPanel rowApprovalStatus;
        private System.Windows.Forms.Label lblApprovalStatus;
        private System.Windows.Forms.ComboBox _cmbApprovalStatus;

        private System.Windows.Forms.TableLayoutPanel rowNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox _txtNotes;
    }
}
