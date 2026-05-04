namespace نظام_ادارة_مدرسة.Forms
{
    partial class EmployeeAttendanceForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeeAttendanceForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblTitle = new Label();
            actionBar = new Panel();
            _lblSummary = new Label();
            btnAllAbsent = new Button();
            btnAllPresent = new Button();
            _dtpDate = new DateTimePicker();
            lblDate = new Label();
            gridContainer = new Panel();
            colEmployeeId = new DataGridViewTextBoxColumn();
            colEmployeeNumber = new DataGridViewTextBoxColumn();
            colEmployeeName = new DataGridViewTextBoxColumn();
            colJobTitle = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewComboBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            _grid = new DataGridView();
            footerPanel = new Panel();
            btnSave = new Button();
            btnClose = new Button();
            actionBar.SuspendLayout();
            gridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            footerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(920, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "متابعة الحضور والغياب";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // actionBar
            // 
            actionBar.Controls.Add(_lblSummary);
            actionBar.Controls.Add(btnAllAbsent);
            actionBar.Controls.Add(btnAllPresent);
            actionBar.Controls.Add(_dtpDate);
            actionBar.Controls.Add(lblDate);
            actionBar.Dock = DockStyle.Top;
            actionBar.Location = new Point(0, 70);
            actionBar.Name = "actionBar";
            actionBar.Padding = new Padding(20, 10, 20, 10);
            actionBar.Size = new Size(920, 70);
            actionBar.TabIndex = 1;
            // 
            // _lblSummary
            // 
            _lblSummary.Dock = DockStyle.Right;
            _lblSummary.Font = new Font("Segoe UI Variable Display", 10.5F);
            _lblSummary.Location = new Point(580, 10);
            _lblSummary.Name = "_lblSummary";
            _lblSummary.Size = new Size(320, 50);
            _lblSummary.TabIndex = 4;
            _lblSummary.Text = "حاضر: 0 | غياب: 0 | إجازة: 0 | تأخر: 0";
            _lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAllAbsent
            // 
            btnAllAbsent.BackColor = Color.FromArgb(220, 38, 38);
            btnAllAbsent.Cursor = Cursors.Hand;
            btnAllAbsent.FlatAppearance.BorderSize = 0;
            btnAllAbsent.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 12, 12);
            btnAllAbsent.FlatAppearance.MouseOverBackColor = Color.FromArgb(206, 24, 24);
            btnAllAbsent.FlatStyle = FlatStyle.Flat;
            btnAllAbsent.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnAllAbsent.ForeColor = Color.White;
            btnAllAbsent.Image = (Image)resources.GetObject("btnAllAbsent.Image");
            btnAllAbsent.ImageAlign = ContentAlignment.MiddleLeft;
            btnAllAbsent.Location = new Point(419, 12);
            btnAllAbsent.Name = "btnAllAbsent";
            btnAllAbsent.Padding = new Padding(12, 0, 12, 0);
            btnAllAbsent.Size = new Size(157, 44);
            btnAllAbsent.TabIndex = 3;
            btnAllAbsent.Text = "تحديد الكل غائب";
            btnAllAbsent.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAllAbsent.UseVisualStyleBackColor = false;
            btnAllAbsent.Click += btnAllAbsent_Click;
            // 
            // btnAllPresent
            // 
            btnAllPresent.BackColor = Color.FromArgb(22, 163, 74);
            btnAllPresent.Cursor = Cursors.Hand;
            btnAllPresent.FlatAppearance.BorderSize = 0;
            btnAllPresent.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 137, 48);
            btnAllPresent.FlatAppearance.MouseOverBackColor = Color.FromArgb(8, 149, 60);
            btnAllPresent.FlatStyle = FlatStyle.Flat;
            btnAllPresent.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnAllPresent.ForeColor = Color.White;
            btnAllPresent.Image = (Image)resources.GetObject("btnAllPresent.Image");
            btnAllPresent.ImageAlign = ContentAlignment.MiddleLeft;
            btnAllPresent.Location = new Point(245, 12);
            btnAllPresent.Name = "btnAllPresent";
            btnAllPresent.Padding = new Padding(12, 0, 12, 0);
            btnAllPresent.Size = new Size(164, 44);
            btnAllPresent.TabIndex = 2;
            btnAllPresent.Text = "تحديد الكل حاضر";
            btnAllPresent.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAllPresent.UseVisualStyleBackColor = false;
            btnAllPresent.Click += btnAllPresent_Click;
            // 
            // _dtpDate
            // 
            _dtpDate.CalendarForeColor = Color.FromArgb(17, 24, 39);
            _dtpDate.CalendarMonthBackground = Color.FromArgb(255, 255, 255);
            _dtpDate.CalendarTitleBackColor = Color.FromArgb(79, 70, 229);
            _dtpDate.CalendarTitleForeColor = Color.White;
            _dtpDate.CalendarTrailingForeColor = Color.FromArgb(156, 163, 175);
            _dtpDate.Font = new Font("Segoe UI Variable Display", 11F);
            _dtpDate.Format = DateTimePickerFormat.Short;
            _dtpDate.Location = new Point(85, 14);
            _dtpDate.Name = "_dtpDate";
            _dtpDate.Size = new Size(140, 27);
            _dtpDate.TabIndex = 1;
            _dtpDate.ValueChanged += dtpDate_ValueChanged;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblDate.Location = new Point(23, 20);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(43, 19);
            lblDate.TabIndex = 0;
            lblDate.Text = "التاريخ:";
            lblDate.Click += lblDate_Click;
            // 
            // gridContainer
            // 
            gridContainer.BackColor = Color.White;
            gridContainer.Controls.Add(_grid);
            gridContainer.Dock = DockStyle.Fill;
            gridContainer.Location = new Point(0, 140);
            gridContainer.Name = "gridContainer";
            gridContainer.Padding = new Padding(20);
            gridContainer.Size = new Size(920, 430);
            gridContainer.TabIndex = 2;
            // 
            // _grid
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.BackgroundColor = Color.FromArgb(242, 244, 248);
            _grid.BorderStyle = BorderStyle.None;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _grid.ColumnHeadersHeight = 50;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.Columns.AddRange(new DataGridViewColumn[] { colEmployeeId, colEmployeeNumber, colEmployeeName, colJobTitle, colStatus, colNotes });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _grid.DefaultCellStyle = dataGridViewCellStyle3;
            _grid.Dock = DockStyle.Fill;
            _grid.EnableHeadersVisualStyles = false;
            _grid.GridColor = Color.FromArgb(226, 232, 240);
            _grid.Location = new Point(20, 20);
            _grid.Name = "_grid";
            _grid.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _grid.RowsDefaultCellStyle = dataGridViewCellStyle4;
            _grid.RowTemplate.Height = 60;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.ShowCellToolTips = false;
            _grid.Size = new Size(880, 390);
            _grid.TabIndex = 0;
            // 
            // colEmployeeId
            // 
            colEmployeeId.HeaderText = "معرف الموظف الداخلي";
            colEmployeeId.Name = "EmployeeId";
            colEmployeeId.ReadOnly = true;
            colEmployeeId.Visible = false;
            // 
            // colEmployeeNumber
            // 
            colEmployeeNumber.HeaderText = "الرقم الوظيفي";
            colEmployeeNumber.Name = "EmployeeNumber";
            colEmployeeNumber.ReadOnly = true;
            // 
            // colEmployeeName
            // 
            colEmployeeName.HeaderText = "اسم الموظف";
            colEmployeeName.Name = "EmployeeName";
            colEmployeeName.ReadOnly = true;
            // 
            // colJobTitle
            // 
            colJobTitle.HeaderText = "المسمى الوظيفي";
            colJobTitle.Name = "JobTitle";
            colJobTitle.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            colStatus.FlatStyle = FlatStyle.Flat;
            colStatus.HeaderText = "حالة الدوام";
            colStatus.Items.AddRange(new object[] { "حاضر", "غياب", "إجازة", "تأخر" });
            colStatus.Name = "Status";
            // 
            // colNotes
            // 
            colNotes.HeaderText = "ملاحظات الدوام";
            colNotes.Name = "Notes";
            // 
            // footerPanel
            // 
            footerPanel.Controls.Add(btnSave);
            footerPanel.Controls.Add(btnClose);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Location = new Point(0, 570);
            footerPanel.Name = "footerPanel";
            footerPanel.Padding = new Padding(20, 10, 20, 15);
            footerPanel.Size = new Size(920, 70);
            footerPanel.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(59, 130, 246);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Dock = DockStyle.Left;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 104, 220);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 116, 232);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Image = (Image)resources.GetObject("btnSave.Image");
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(20, 10);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(12, 0, 12, 0);
            btnSave.Size = new Size(140, 45);
            btnSave.TabIndex = 0;
            btnSave.Text = "حفظ الحضور";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(226, 232, 240);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 206, 214);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(212, 218, 226);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnClose.Image = (Image)resources.GetObject("btnClose.Image");
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(800, 10);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(12, 0, 12, 0);
            btnClose.Size = new Size(100, 45);
            btnClose.TabIndex = 1;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // EmployeeAttendanceForm
            // 
            ClientSize = new Size(920, 640);
            Controls.Add(gridContainer);
            Controls.Add(footerPanel);
            Controls.Add(actionBar);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(17, 24, 39);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EmployeeAttendanceForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "تسجيل حضور الموظفين والمعلمين";
            actionBar.ResumeLayout(false);
            actionBar.PerformLayout();
            gridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel actionBar;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker _dtpDate;
        private System.Windows.Forms.Button btnAllPresent;
        private System.Windows.Forms.Button btnAllAbsent;
        private System.Windows.Forms.Label _lblSummary;
        private System.Windows.Forms.Panel gridContainer;
        private DataGridViewTextBoxColumn colEmployeeId;
        private DataGridViewTextBoxColumn colEmployeeNumber;
        private DataGridViewTextBoxColumn colEmployeeName;
        private DataGridViewTextBoxColumn colJobTitle;
        private DataGridViewComboBoxColumn colStatus;
        private DataGridViewTextBoxColumn colNotes;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.Panel footerPanel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}
