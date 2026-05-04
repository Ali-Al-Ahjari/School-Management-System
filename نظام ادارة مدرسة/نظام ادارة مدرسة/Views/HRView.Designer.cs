namespace نظام_ادارة_مدرسة.Views
{
    partial class HRView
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HRView));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            lblTitle = new Label();
            pnlSummary = new Panel();
            tlpSummary = new TableLayoutPanel();
            cardTotal = new Panel();
            _lblTotalEmployees = new Label();
            lblTitleTotal = new Label();
            cardPresent = new Panel();
            _lblPresentToday = new Label();
            lblTitlePresent = new Label();
            cardAbsent = new Panel();
            _lblAbsentToday = new Label();
            lblTitleAbsent = new Label();
            cardLeave = new Panel();
            _lblOnLeave = new Label();
            lblTitleLeave = new Label();
            actionBar = new Panel();
            flpActions = new FlowLayoutPanel();
            btnLeave = new Button();
            btnAttendance = new Button();
            btnAddEmployee = new Button();
            tabsContainer = new Panel();
            tabControl = new TabControl();
            tabEmployees = new TabPage();
            pnlEmployeesGrid = new Panel();
            _employeesGrid = new DataGridView();
            colEmployeeNumber = new DataGridViewTextBoxColumn();
            colEmployeeName = new DataGridViewTextBoxColumn();
            colEmployeeJob = new DataGridViewTextBoxColumn();
            colEmployeeJoinDate = new DataGridViewTextBoxColumn();
            colEmployeeSalary = new DataGridViewTextBoxColumn();
            colEmployeeStatus = new DataGridViewTextBoxColumn();
            tabAttendance = new TabPage();
            pnlAttendanceGrid = new Panel();
            _attendanceGrid = new DataGridView();
            colAttendanceDate = new DataGridViewTextBoxColumn();
            colAttendanceEmployeeNumber = new DataGridViewTextBoxColumn();
            colAttendanceName = new DataGridViewTextBoxColumn();
            colAttendanceJob = new DataGridViewTextBoxColumn();
            colAttendanceStatus = new DataGridViewTextBoxColumn();
            colAttendanceNotes = new DataGridViewTextBoxColumn();
            tabLeaves = new TabPage();
            pnlLeavesGrid = new Panel();
            _leavesGrid = new DataGridView();
            colLeaveEmployeeNumber = new DataGridViewTextBoxColumn();
            colLeaveName = new DataGridViewTextBoxColumn();
            colLeaveType = new DataGridViewTextBoxColumn();
            colLeaveStartDate = new DataGridViewTextBoxColumn();
            colLeaveEndDate = new DataGridViewTextBoxColumn();
            colLeaveDuration = new DataGridViewTextBoxColumn();
            colLeaveApprovalStatus = new DataGridViewTextBoxColumn();
            colLeaveNotes = new DataGridViewTextBoxColumn();
            pnlSummary.SuspendLayout();
            tlpSummary.SuspendLayout();
            cardTotal.SuspendLayout();
            cardPresent.SuspendLayout();
            cardAbsent.SuspendLayout();
            cardLeave.SuspendLayout();
            actionBar.SuspendLayout();
            flpActions.SuspendLayout();
            tabsContainer.SuspendLayout();
            tabControl.SuspendLayout();
            tabEmployees.SuspendLayout();
            pnlEmployeesGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_employeesGrid).BeginInit();
            tabAttendance.SuspendLayout();
            pnlAttendanceGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_attendanceGrid).BeginInit();
            tabLeaves.SuspendLayout();
            pnlLeavesGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_leavesGrid).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 0, 0, 20);
            lblTitle.Size = new Size(1000, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "الموارد البشرية";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSummary
            // 
            pnlSummary.Controls.Add(tlpSummary);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Location = new Point(0, 70);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new Padding(0, 0, 0, 12);
            pnlSummary.Size = new Size(1000, 122);
            pnlSummary.TabIndex = 1;
            // 
            // tlpSummary
            // 
            tlpSummary.ColumnCount = 4;
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpSummary.Controls.Add(cardTotal, 0, 0);
            tlpSummary.Controls.Add(cardPresent, 1, 0);
            tlpSummary.Controls.Add(cardAbsent, 2, 0);
            tlpSummary.Controls.Add(cardLeave, 3, 0);
            tlpSummary.Dock = DockStyle.Fill;
            tlpSummary.Location = new Point(0, 0);
            tlpSummary.Name = "tlpSummary";
            tlpSummary.RowCount = 1;
            tlpSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSummary.Size = new Size(1000, 110);
            tlpSummary.TabIndex = 0;
            // 
            // cardTotal
            // 
            cardTotal.BackColor = Color.White;
            cardTotal.Controls.Add(_lblTotalEmployees);
            cardTotal.Controls.Add(lblTitleTotal);
            cardTotal.Dock = DockStyle.Fill;
            cardTotal.Location = new Point(758, 8);
            cardTotal.Margin = new Padding(8);
            cardTotal.Name = "cardTotal";
            cardTotal.Padding = new Padding(10);
            cardTotal.Size = new Size(234, 94);
            cardTotal.TabIndex = 0;
            // 
            // _lblTotalEmployees
            // 
            _lblTotalEmployees.AutoSize = false;
            _lblTotalEmployees.Dock = DockStyle.Fill;
            _lblTotalEmployees.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            _lblTotalEmployees.ForeColor = Color.FromArgb(17, 24, 39);
            _lblTotalEmployees.Location = new Point(10, 36);
            _lblTotalEmployees.Name = "_lblTotalEmployees";
            _lblTotalEmployees.Size = new Size(214, 48);
            _lblTotalEmployees.TabIndex = 2;
            _lblTotalEmployees.Text = "0";
            _lblTotalEmployees.TextAlign = ContentAlignment.MiddleCenter;
            _lblTotalEmployees.Click += _lblTotalEmployees_Click;
            // 
            // lblTitleTotal
            // 
            lblTitleTotal.AutoSize = false;
            lblTitleTotal.Dock = DockStyle.Top;
            lblTitleTotal.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblTitleTotal.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitleTotal.Location = new Point(10, 10);
            lblTitleTotal.Name = "lblTitleTotal";
            lblTitleTotal.Size = new Size(214, 26);
            lblTitleTotal.TabIndex = 1;
            lblTitleTotal.Text = "إجمالي الكادر";
            lblTitleTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardPresent
            // 
            cardPresent.BackColor = Color.White;
            cardPresent.Controls.Add(_lblPresentToday);
            cardPresent.Controls.Add(lblTitlePresent);
            cardPresent.Dock = DockStyle.Fill;
            cardPresent.Location = new Point(508, 8);
            cardPresent.Margin = new Padding(8);
            cardPresent.Name = "cardPresent";
            cardPresent.Padding = new Padding(10);
            cardPresent.Size = new Size(234, 94);
            cardPresent.TabIndex = 1;
            // 
            // _lblPresentToday
            // 
            _lblPresentToday.AutoSize = false;
            _lblPresentToday.Dock = DockStyle.Fill;
            _lblPresentToday.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            _lblPresentToday.ForeColor = Color.FromArgb(17, 24, 39);
            _lblPresentToday.Location = new Point(10, 36);
            _lblPresentToday.Name = "_lblPresentToday";
            _lblPresentToday.Size = new Size(214, 48);
            _lblPresentToday.TabIndex = 2;
            _lblPresentToday.Text = "0";
            _lblPresentToday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitlePresent
            // 
            lblTitlePresent.AutoSize = false;
            lblTitlePresent.Dock = DockStyle.Top;
            lblTitlePresent.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblTitlePresent.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitlePresent.Location = new Point(10, 10);
            lblTitlePresent.Name = "lblTitlePresent";
            lblTitlePresent.Size = new Size(214, 26);
            lblTitlePresent.TabIndex = 1;
            lblTitlePresent.Text = "حضور اليوم";
            lblTitlePresent.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardAbsent
            // 
            cardAbsent.BackColor = Color.White;
            cardAbsent.Controls.Add(_lblAbsentToday);
            cardAbsent.Controls.Add(lblTitleAbsent);
            cardAbsent.Dock = DockStyle.Fill;
            cardAbsent.Location = new Point(258, 8);
            cardAbsent.Margin = new Padding(8);
            cardAbsent.Name = "cardAbsent";
            cardAbsent.Padding = new Padding(10);
            cardAbsent.Size = new Size(234, 94);
            cardAbsent.TabIndex = 2;
            // 
            // _lblAbsentToday
            // 
            _lblAbsentToday.AutoSize = false;
            _lblAbsentToday.Dock = DockStyle.Fill;
            _lblAbsentToday.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            _lblAbsentToday.ForeColor = Color.FromArgb(17, 24, 39);
            _lblAbsentToday.Location = new Point(10, 36);
            _lblAbsentToday.Name = "_lblAbsentToday";
            _lblAbsentToday.Size = new Size(214, 48);
            _lblAbsentToday.TabIndex = 2;
            _lblAbsentToday.Text = "0";
            _lblAbsentToday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitleAbsent
            // 
            lblTitleAbsent.AutoSize = false;
            lblTitleAbsent.Dock = DockStyle.Top;
            lblTitleAbsent.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblTitleAbsent.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitleAbsent.Location = new Point(10, 10);
            lblTitleAbsent.Name = "lblTitleAbsent";
            lblTitleAbsent.Size = new Size(214, 26);
            lblTitleAbsent.TabIndex = 1;
            lblTitleAbsent.Text = "غياب اليوم";
            lblTitleAbsent.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardLeave
            // 
            cardLeave.BackColor = Color.White;
            cardLeave.Controls.Add(_lblOnLeave);
            cardLeave.Controls.Add(lblTitleLeave);
            cardLeave.Dock = DockStyle.Fill;
            cardLeave.Location = new Point(8, 8);
            cardLeave.Margin = new Padding(8);
            cardLeave.Name = "cardLeave";
            cardLeave.Padding = new Padding(10);
            cardLeave.Size = new Size(234, 94);
            cardLeave.TabIndex = 3;
            // 
            // _lblOnLeave
            // 
            _lblOnLeave.AutoSize = false;
            _lblOnLeave.Dock = DockStyle.Fill;
            _lblOnLeave.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            _lblOnLeave.ForeColor = Color.FromArgb(17, 24, 39);
            _lblOnLeave.Location = new Point(10, 36);
            _lblOnLeave.Name = "_lblOnLeave";
            _lblOnLeave.Size = new Size(214, 48);
            _lblOnLeave.TabIndex = 2;
            _lblOnLeave.Text = "0";
            _lblOnLeave.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitleLeave
            // 
            lblTitleLeave.AutoSize = false;
            lblTitleLeave.Dock = DockStyle.Top;
            lblTitleLeave.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblTitleLeave.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitleLeave.Location = new Point(10, 10);
            lblTitleLeave.Name = "lblTitleLeave";
            lblTitleLeave.Size = new Size(214, 26);
            lblTitleLeave.TabIndex = 1;
            lblTitleLeave.Text = "على إجازة";
            lblTitleLeave.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // actionBar
            // 
            actionBar.Controls.Add(flpActions);
            actionBar.Dock = DockStyle.Top;
            actionBar.Location = new Point(0, 192);
            actionBar.Name = "actionBar";
            actionBar.Padding = new Padding(0, 10, 0, 0);
            actionBar.Size = new Size(1000, 60);
            actionBar.TabIndex = 2;
            // 
            // flpActions
            // 
            flpActions.AutoScroll = true;
            flpActions.Controls.Add(btnLeave);
            flpActions.Controls.Add(btnAttendance);
            flpActions.Controls.Add(btnAddEmployee);
            flpActions.Dock = DockStyle.Fill;
            flpActions.FlowDirection = FlowDirection.RightToLeft;
            flpActions.Location = new Point(0, 10);
            flpActions.Name = "flpActions";
            flpActions.Size = new Size(1000, 50);
            flpActions.TabIndex = 0;
            flpActions.WrapContents = false;
            // 
            // btnLeave
            // 
            btnLeave.BackColor = Color.FromArgb(245, 158, 11);
            btnLeave.Cursor = Cursors.Hand;
            btnLeave.FlatAppearance.BorderSize = 0;
            btnLeave.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 132, 0);
            btnLeave.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 144, 0);
            btnLeave.FlatStyle = FlatStyle.Flat;
            btnLeave.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnLeave.ForeColor = Color.White;
            btnLeave.Image = (Image)resources.GetObject("btnLeave.Image");
            btnLeave.ImageAlign = ContentAlignment.MiddleLeft;
            btnLeave.Location = new Point(0, 0);
            btnLeave.Margin = new Padding(8, 0, 0, 0);
            btnLeave.Name = "btnLeave";
            btnLeave.Padding = new Padding(12, 0, 12, 0);
            btnLeave.Size = new Size(180, 45);
            btnLeave.TabIndex = 0;
            btnLeave.Text = "تسجيل إجازة";
            btnLeave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLeave.UseVisualStyleBackColor = false;
            btnLeave.Click += btnLeave_Click;
            // 
            // btnAttendance
            // 
            btnAttendance.BackColor = Color.FromArgb(59, 130, 246);
            btnAttendance.Cursor = Cursors.Hand;
            btnAttendance.FlatAppearance.BorderSize = 0;
            btnAttendance.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 104, 220);
            btnAttendance.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 116, 232);
            btnAttendance.FlatStyle = FlatStyle.Flat;
            btnAttendance.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnAttendance.ForeColor = Color.White;
            btnAttendance.Image = (Image)resources.GetObject("btnAttendance.Image");
            btnAttendance.ImageAlign = ContentAlignment.MiddleLeft;
            btnAttendance.Location = new Point(188, 0);
            btnAttendance.Margin = new Padding(8, 0, 0, 0);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Padding = new Padding(12, 0, 12, 0);
            btnAttendance.Size = new Size(180, 45);
            btnAttendance.TabIndex = 1;
            btnAttendance.Text = "تسجيل الحضور";
            btnAttendance.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAttendance.UseVisualStyleBackColor = false;
            btnAttendance.Click += btnAttendance_Click;
            // 
            // btnAddEmployee
            // 
            btnAddEmployee.BackColor = Color.FromArgb(16, 185, 129);
            btnAddEmployee.Cursor = Cursors.Hand;
            btnAddEmployee.FlatAppearance.BorderSize = 0;
            btnAddEmployee.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 159, 103);
            btnAddEmployee.FlatAppearance.MouseOverBackColor = Color.FromArgb(2, 171, 115);
            btnAddEmployee.FlatStyle = FlatStyle.Flat;
            btnAddEmployee.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnAddEmployee.ForeColor = Color.White;
            btnAddEmployee.Image = (Image)resources.GetObject("btnAddEmployee.Image");
            btnAddEmployee.ImageAlign = ContentAlignment.MiddleLeft;
            btnAddEmployee.Location = new Point(376, 0);
            btnAddEmployee.Margin = new Padding(8, 0, 0, 0);
            btnAddEmployee.Name = "btnAddEmployee";
            btnAddEmployee.Padding = new Padding(12, 0, 12, 0);
            btnAddEmployee.Size = new Size(180, 45);
            btnAddEmployee.TabIndex = 2;
            btnAddEmployee.Text = "إضافة موظف جديد";
            btnAddEmployee.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddEmployee.UseVisualStyleBackColor = false;
            btnAddEmployee.Click += btnAddEmployee_Click;
            // 
            // tabsContainer
            // 
            tabsContainer.BackColor = Color.White;
            tabsContainer.Controls.Add(tabControl);
            tabsContainer.Dock = DockStyle.Fill;
            tabsContainer.Location = new Point(0, 252);
            tabsContainer.Name = "tabsContainer";
            tabsContainer.Padding = new Padding(20);
            tabsContainer.Size = new Size(1000, 448);
            tabsContainer.TabIndex = 3;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabEmployees);
            tabControl.Controls.Add(tabAttendance);
            tabControl.Controls.Add(tabLeaves);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI Variable Display", 10F, FontStyle.Bold);
            tabControl.Location = new Point(20, 20);
            tabControl.Name = "tabControl";
            tabControl.RightToLeft = RightToLeft.Yes;
            tabControl.RightToLeftLayout = true;
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(960, 408);
            tabControl.TabIndex = 0;
            // 
            // tabEmployees
            // 
            tabEmployees.BackColor = Color.White;
            tabEmployees.Controls.Add(pnlEmployeesGrid);
            tabEmployees.Location = new Point(4, 26);
            tabEmployees.Name = "tabEmployees";
            tabEmployees.Padding = new Padding(8);
            tabEmployees.Size = new Size(952, 378);
            tabEmployees.TabIndex = 0;
            tabEmployees.Text = "ملفات المعلمين والموظفين";
            // 
            // pnlEmployeesGrid
            // 
            pnlEmployeesGrid.BackColor = Color.White;
            pnlEmployeesGrid.Controls.Add(_employeesGrid);
            pnlEmployeesGrid.Dock = DockStyle.Fill;
            pnlEmployeesGrid.Location = new Point(8, 8);
            pnlEmployeesGrid.Name = "pnlEmployeesGrid";
            pnlEmployeesGrid.Padding = new Padding(10);
            pnlEmployeesGrid.Size = new Size(936, 362);
            pnlEmployeesGrid.TabIndex = 0;
            // 
            // _employeesGrid
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _employeesGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _employeesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _employeesGrid.BackgroundColor = Color.FromArgb(242, 244, 248);
            _employeesGrid.BorderStyle = BorderStyle.None;
            _employeesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _employeesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            _employeesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _employeesGrid.ColumnHeadersHeight = 50;
            _employeesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _employeesGrid.Columns.AddRange(new DataGridViewColumn[] { colEmployeeNumber, colEmployeeName, colEmployeeJob, colEmployeeJoinDate, colEmployeeSalary, colEmployeeStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _employeesGrid.DefaultCellStyle = dataGridViewCellStyle3;
            _employeesGrid.Dock = DockStyle.Fill;
            _employeesGrid.EnableHeadersVisualStyles = false;
            _employeesGrid.GridColor = Color.FromArgb(226, 232, 240);
            _employeesGrid.Location = new Point(10, 10);
            _employeesGrid.Name = "_employeesGrid";
            _employeesGrid.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _employeesGrid.RowsDefaultCellStyle = dataGridViewCellStyle4;
            _employeesGrid.RowTemplate.Height = 60;
            _employeesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _employeesGrid.ShowCellToolTips = false;
            _employeesGrid.Size = new Size(916, 342);
            _employeesGrid.TabIndex = 0;
            // 
            // colEmployeeNumber
            // 
            colEmployeeNumber.HeaderText = "الرقم الوظيفي";
            colEmployeeNumber.Name = "colEmployeeNumber";
            colEmployeeNumber.ReadOnly = true;
            // 
            // colEmployeeName
            // 
            colEmployeeName.HeaderText = "اسم الموظف";
            colEmployeeName.Name = "colEmployeeName";
            colEmployeeName.ReadOnly = true;
            // 
            // colEmployeeJob
            // 
            colEmployeeJob.HeaderText = "المسمى الوظيفي";
            colEmployeeJob.Name = "colEmployeeJob";
            colEmployeeJob.ReadOnly = true;
            // 
            // colEmployeeJoinDate
            // 
            colEmployeeJoinDate.HeaderText = "تاريخ التعيين";
            colEmployeeJoinDate.Name = "colEmployeeJoinDate";
            colEmployeeJoinDate.ReadOnly = true;
            // 
            // colEmployeeSalary
            // 
            colEmployeeSalary.HeaderText = "الراتب الأساسي";
            colEmployeeSalary.Name = "colEmployeeSalary";
            colEmployeeSalary.ReadOnly = true;
            // 
            // colEmployeeStatus
            // 
            colEmployeeStatus.FillWeight = 78F;
            colEmployeeStatus.HeaderText = "حالة العمل";
            colEmployeeStatus.Name = "colEmployeeStatus";
            colEmployeeStatus.ReadOnly = true;
            // 
            // tabAttendance
            // 
            tabAttendance.BackColor = Color.White;
            tabAttendance.Controls.Add(pnlAttendanceGrid);
            tabAttendance.Location = new Point(4, 26);
            tabAttendance.Name = "tabAttendance";
            tabAttendance.Padding = new Padding(8);
            tabAttendance.Size = new Size(952, 378);
            tabAttendance.TabIndex = 1;
            tabAttendance.Text = "الحضور والغياب";
            // 
            // pnlAttendanceGrid
            // 
            pnlAttendanceGrid.BackColor = Color.White;
            pnlAttendanceGrid.Controls.Add(_attendanceGrid);
            pnlAttendanceGrid.Dock = DockStyle.Fill;
            pnlAttendanceGrid.Location = new Point(8, 8);
            pnlAttendanceGrid.Name = "pnlAttendanceGrid";
            pnlAttendanceGrid.Padding = new Padding(10);
            pnlAttendanceGrid.Size = new Size(936, 362);
            pnlAttendanceGrid.TabIndex = 1;
            // 
            // _attendanceGrid
            // 
            dataGridViewCellStyle5.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _attendanceGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            _attendanceGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _attendanceGrid.BackgroundColor = Color.FromArgb(242, 244, 248);
            _attendanceGrid.BorderStyle = BorderStyle.None;
            _attendanceGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _attendanceGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle6.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle6.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            _attendanceGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            _attendanceGrid.ColumnHeadersHeight = 50;
            _attendanceGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _attendanceGrid.Columns.AddRange(new DataGridViewColumn[] { colAttendanceDate, colAttendanceEmployeeNumber, colAttendanceName, colAttendanceJob, colAttendanceStatus, colAttendanceNotes });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle7.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle7.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            _attendanceGrid.DefaultCellStyle = dataGridViewCellStyle7;
            _attendanceGrid.Dock = DockStyle.Fill;
            _attendanceGrid.EnableHeadersVisualStyles = false;
            _attendanceGrid.GridColor = Color.FromArgb(226, 232, 240);
            _attendanceGrid.Location = new Point(10, 10);
            _attendanceGrid.Name = "_attendanceGrid";
            _attendanceGrid.RowHeadersVisible = false;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _attendanceGrid.RowsDefaultCellStyle = dataGridViewCellStyle8;
            _attendanceGrid.RowTemplate.Height = 60;
            _attendanceGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _attendanceGrid.ShowCellToolTips = false;
            _attendanceGrid.Size = new Size(916, 342);
            _attendanceGrid.TabIndex = 0;
            // 
            // colAttendanceDate
            // 
            colAttendanceDate.HeaderText = "تاريخ الحضور";
            colAttendanceDate.Name = "colAttendanceDate";
            colAttendanceDate.ReadOnly = true;
            // 
            // colAttendanceEmployeeNumber
            // 
            colAttendanceEmployeeNumber.HeaderText = "الرقم الوظيفي";
            colAttendanceEmployeeNumber.Name = "colAttendanceEmployeeNumber";
            colAttendanceEmployeeNumber.ReadOnly = true;
            // 
            // colAttendanceName
            // 
            colAttendanceName.HeaderText = "اسم الموظف";
            colAttendanceName.Name = "colAttendanceName";
            colAttendanceName.ReadOnly = true;
            // 
            // colAttendanceJob
            // 
            colAttendanceJob.HeaderText = "المسمى الوظيفي";
            colAttendanceJob.Name = "colAttendanceJob";
            colAttendanceJob.ReadOnly = true;
            // 
            // colAttendanceStatus
            // 
            colAttendanceStatus.FillWeight = 78F;
            colAttendanceStatus.HeaderText = "حالة الحضور";
            colAttendanceStatus.Name = "colAttendanceStatus";
            colAttendanceStatus.ReadOnly = true;
            // 
            // colAttendanceNotes
            // 
            colAttendanceNotes.HeaderText = "ملاحظات الحضور";
            colAttendanceNotes.Name = "colAttendanceNotes";
            colAttendanceNotes.ReadOnly = true;
            // 
            // tabLeaves
            // 
            tabLeaves.BackColor = Color.White;
            tabLeaves.Controls.Add(pnlLeavesGrid);
            tabLeaves.Location = new Point(4, 26);
            tabLeaves.Name = "tabLeaves";
            tabLeaves.Padding = new Padding(8);
            tabLeaves.Size = new Size(952, 378);
            tabLeaves.TabIndex = 2;
            tabLeaves.Text = "الإجازات";
            // 
            // pnlLeavesGrid
            // 
            pnlLeavesGrid.BackColor = Color.White;
            pnlLeavesGrid.Controls.Add(_leavesGrid);
            pnlLeavesGrid.Dock = DockStyle.Fill;
            pnlLeavesGrid.Location = new Point(8, 8);
            pnlLeavesGrid.Name = "pnlLeavesGrid";
            pnlLeavesGrid.Padding = new Padding(10);
            pnlLeavesGrid.Size = new Size(936, 362);
            pnlLeavesGrid.TabIndex = 1;
            // 
            // _leavesGrid
            // 
            dataGridViewCellStyle9.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _leavesGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            _leavesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _leavesGrid.BackgroundColor = Color.FromArgb(242, 244, 248);
            _leavesGrid.BorderStyle = BorderStyle.None;
            _leavesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _leavesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle10.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle10.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle10.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
            _leavesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            _leavesGrid.ColumnHeadersHeight = 50;
            _leavesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _leavesGrid.Columns.AddRange(new DataGridViewColumn[] { colLeaveEmployeeNumber, colLeaveName, colLeaveType, colLeaveStartDate, colLeaveEndDate, colLeaveDuration, colLeaveApprovalStatus, colLeaveNotes });
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle11.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle11.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle11.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle11.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.False;
            _leavesGrid.DefaultCellStyle = dataGridViewCellStyle11;
            _leavesGrid.Dock = DockStyle.Fill;
            _leavesGrid.EnableHeadersVisualStyles = false;
            _leavesGrid.GridColor = Color.FromArgb(226, 232, 240);
            _leavesGrid.Location = new Point(10, 10);
            _leavesGrid.Name = "_leavesGrid";
            _leavesGrid.RowHeadersVisible = false;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _leavesGrid.RowsDefaultCellStyle = dataGridViewCellStyle12;
            _leavesGrid.RowTemplate.Height = 60;
            _leavesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _leavesGrid.ShowCellToolTips = false;
            _leavesGrid.Size = new Size(916, 342);
            _leavesGrid.TabIndex = 0;
            // 
            // colLeaveEmployeeNumber
            // 
            colLeaveEmployeeNumber.HeaderText = "الرقم الوظيفي";
            colLeaveEmployeeNumber.Name = "colLeaveEmployeeNumber";
            colLeaveEmployeeNumber.ReadOnly = true;
            // 
            // colLeaveName
            // 
            colLeaveName.HeaderText = "اسم الموظف";
            colLeaveName.Name = "colLeaveName";
            colLeaveName.ReadOnly = true;
            // 
            // colLeaveType
            // 
            colLeaveType.HeaderText = "نوع الإجازة";
            colLeaveType.Name = "colLeaveType";
            colLeaveType.ReadOnly = true;
            // 
            // colLeaveStartDate
            // 
            colLeaveStartDate.HeaderText = "تاريخ البداية";
            colLeaveStartDate.Name = "colLeaveStartDate";
            colLeaveStartDate.ReadOnly = true;
            // 
            // colLeaveEndDate
            // 
            colLeaveEndDate.HeaderText = "تاريخ النهاية";
            colLeaveEndDate.Name = "colLeaveEndDate";
            colLeaveEndDate.ReadOnly = true;
            // 
            // colLeaveDuration
            // 
            colLeaveDuration.HeaderText = "عدد الأيام";
            colLeaveDuration.Name = "colLeaveDuration";
            colLeaveDuration.ReadOnly = true;
            // 
            // colLeaveApprovalStatus
            // 
            colLeaveApprovalStatus.FillWeight = 82F;
            colLeaveApprovalStatus.HeaderText = "حالة الاعتماد";
            colLeaveApprovalStatus.Name = "colLeaveApprovalStatus";
            colLeaveApprovalStatus.ReadOnly = true;
            // 
            // colLeaveNotes
            // 
            colLeaveNotes.HeaderText = "ملاحظات الإجازة";
            colLeaveNotes.Name = "colLeaveNotes";
            colLeaveNotes.ReadOnly = true;
            // 
            // HRView
            // 
            Controls.Add(tabsContainer);
            Controls.Add(actionBar);
            Controls.Add(pnlSummary);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "HRView";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1000, 700);
            pnlSummary.ResumeLayout(false);
            tlpSummary.ResumeLayout(false);
            cardTotal.ResumeLayout(false);
            cardPresent.ResumeLayout(false);
            cardAbsent.ResumeLayout(false);
            cardLeave.ResumeLayout(false);
            actionBar.ResumeLayout(false);
            flpActions.ResumeLayout(false);
            tabsContainer.ResumeLayout(false);
            tabControl.ResumeLayout(false);
            tabEmployees.ResumeLayout(false);
            pnlEmployeesGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_employeesGrid).EndInit();
            tabAttendance.ResumeLayout(false);
            pnlAttendanceGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_attendanceGrid).EndInit();
            tabLeaves.ResumeLayout(false);
            pnlLeavesGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_leavesGrid).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.TableLayoutPanel tlpSummary;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Label _lblTotalEmployees;
        private System.Windows.Forms.Label lblTitleTotal;
        private System.Windows.Forms.Panel cardPresent;
        private System.Windows.Forms.Label _lblPresentToday;
        private System.Windows.Forms.Label lblTitlePresent;
        private System.Windows.Forms.Panel cardAbsent;
        private System.Windows.Forms.Label _lblAbsentToday;
        private System.Windows.Forms.Label lblTitleAbsent;
        private System.Windows.Forms.Panel cardLeave;
        private System.Windows.Forms.Label _lblOnLeave;
        private System.Windows.Forms.Label lblTitleLeave;
        private System.Windows.Forms.Panel actionBar;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnLeave;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Button btnAddEmployee;
        private System.Windows.Forms.Panel tabsContainer;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabEmployees;
        private System.Windows.Forms.Panel pnlEmployeesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployeeNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployeeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployeeJob;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployeeJoinDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployeeSalary;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployeeStatus;
        private System.Windows.Forms.DataGridView _employeesGrid;
        private System.Windows.Forms.TabPage tabAttendance;
        private System.Windows.Forms.Panel pnlAttendanceGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttendanceDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttendanceEmployeeNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttendanceName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttendanceJob;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttendanceStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttendanceNotes;
        private System.Windows.Forms.DataGridView _attendanceGrid;
        private System.Windows.Forms.TabPage tabLeaves;
        private System.Windows.Forms.Panel pnlLeavesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveEmployeeNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveStartDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveEndDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveApprovalStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveNotes;
        private System.Windows.Forms.DataGridView _leavesGrid;
    }
}

