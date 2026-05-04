namespace نظام_ادارة_مدرسة.Views
{
    partial class StudentsView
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
            lblTitle = new System.Windows.Forms.Label();
            pnlSummary = new System.Windows.Forms.Panel();
            tlpSummary = new System.Windows.Forms.TableLayoutPanel();
            cardTotalStudents = new System.Windows.Forms.Panel();
            _lblTotalStudentsCard = new System.Windows.Forms.Label();
            lblTitleTotalStudents = new System.Windows.Forms.Label();
            cardAccepted = new System.Windows.Forms.Panel();
            _lblAcceptedCard = new System.Windows.Forms.Label();
            lblTitleAccepted = new System.Windows.Forms.Label();
            cardPresent = new System.Windows.Forms.Panel();
            _lblPresentCard = new System.Windows.Forms.Label();
            lblTitlePresent = new System.Windows.Forms.Label();
            cardAbsent = new System.Windows.Forms.Panel();
            _lblAbsentCard = new System.Windows.Forms.Label();
            lblTitleAbsent = new System.Windows.Forms.Label();
            cardUnrecorded = new System.Windows.Forms.Panel();
            _lblUnrecordedCard = new System.Windows.Forms.Label();
            lblTitleUnrecorded = new System.Windows.Forms.Label();
            actionBar = new System.Windows.Forms.Panel();
            actions = new System.Windows.Forms.FlowLayoutPanel();
            btnPromoteStudents = new System.Windows.Forms.Button();
            btnAttendance = new System.Windows.Forms.Button();
            btnStudentProfile = new System.Windows.Forms.Button();
            btnAddStudent = new System.Windows.Forms.Button();
            gridContainer = new System.Windows.Forms.Panel();
            studentIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            registrationNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            studentNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            levelColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            classColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            guardianColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            phoneColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            admissionStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            documentsCountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            todayAttendanceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            profileActionColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            attendanceActionColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            _grid = new System.Windows.Forms.DataGridView();
            _lblSummary = new System.Windows.Forms.Label();
            _gridTabs = new System.Windows.Forms.TabControl();
            tabStudentFiles = new System.Windows.Forms.TabPage();
            tabAttendanceRecords = new System.Windows.Forms.TabPage();
            tabAdmissions = new System.Windows.Forms.TabPage();
            pnlSummary.SuspendLayout();
            tlpSummary.SuspendLayout();
            cardTotalStudents.SuspendLayout();
            cardAccepted.SuspendLayout();
            cardPresent.SuspendLayout();
            cardAbsent.SuspendLayout();
            cardUnrecorded.SuspendLayout();
            actionBar.SuspendLayout();
            actions.SuspendLayout();
            gridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            _gridTabs.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            lblTitle.Size = new System.Drawing.Size(1000, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "شؤون الطلاب";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSummary
            // 
            pnlSummary.Controls.Add(tlpSummary);
            pnlSummary.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSummary.Location = new System.Drawing.Point(0, 70);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            pnlSummary.Size = new System.Drawing.Size(1000, 120);
            pnlSummary.TabIndex = 1;
            // 
            // tlpSummary
            // 
            tlpSummary.ColumnCount = 5;
            tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tlpSummary.Controls.Add(cardTotalStudents, 0, 0);
            tlpSummary.Controls.Add(cardAccepted, 1, 0);
            tlpSummary.Controls.Add(cardPresent, 2, 0);
            tlpSummary.Controls.Add(cardAbsent, 3, 0);
            tlpSummary.Controls.Add(cardUnrecorded, 4, 0);
            tlpSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpSummary.Location = new System.Drawing.Point(0, 0);
            tlpSummary.Name = "tlpSummary";
            tlpSummary.RowCount = 1;
            tlpSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpSummary.Size = new System.Drawing.Size(1000, 108);
            tlpSummary.TabIndex = 0;
            // 
            // cardTotalStudents
            // 
            cardTotalStudents.BackColor = System.Drawing.Color.White;
            cardTotalStudents.Controls.Add(_lblTotalStudentsCard);
            cardTotalStudents.Controls.Add(lblTitleTotalStudents);
            cardTotalStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            cardTotalStudents.Location = new System.Drawing.Point(806, 6);
            cardTotalStudents.Margin = new System.Windows.Forms.Padding(6);
            cardTotalStudents.Name = "cardTotalStudents";
            cardTotalStudents.Padding = new System.Windows.Forms.Padding(10);
            cardTotalStudents.Size = new System.Drawing.Size(188, 96);
            cardTotalStudents.TabIndex = 0;
            // 
            // _lblTotalStudentsCard
            // 
            _lblTotalStudentsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblTotalStudentsCard.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            _lblTotalStudentsCard.Location = new System.Drawing.Point(10, 40);
            _lblTotalStudentsCard.Name = "_lblTotalStudentsCard";
            _lblTotalStudentsCard.Size = new System.Drawing.Size(168, 46);
            _lblTotalStudentsCard.TabIndex = 1;
            _lblTotalStudentsCard.Text = "0";
            _lblTotalStudentsCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitleTotalStudents
            // 
            lblTitleTotalStudents.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitleTotalStudents.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTitleTotalStudents.Location = new System.Drawing.Point(10, 10);
            lblTitleTotalStudents.Name = "lblTitleTotalStudents";
            lblTitleTotalStudents.Size = new System.Drawing.Size(168, 30);
            lblTitleTotalStudents.TabIndex = 0;
            lblTitleTotalStudents.Text = "إجمالي الطلاب";
            lblTitleTotalStudents.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardAccepted
            // 
            cardAccepted.BackColor = System.Drawing.Color.White;
            cardAccepted.Controls.Add(_lblAcceptedCard);
            cardAccepted.Controls.Add(lblTitleAccepted);
            cardAccepted.Dock = System.Windows.Forms.DockStyle.Fill;
            cardAccepted.Location = new System.Drawing.Point(606, 6);
            cardAccepted.Margin = new System.Windows.Forms.Padding(6);
            cardAccepted.Name = "cardAccepted";
            cardAccepted.Padding = new System.Windows.Forms.Padding(10);
            cardAccepted.Size = new System.Drawing.Size(188, 96);
            cardAccepted.TabIndex = 1;
            // 
            // _lblAcceptedCard
            // 
            _lblAcceptedCard.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblAcceptedCard.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            _lblAcceptedCard.Location = new System.Drawing.Point(10, 40);
            _lblAcceptedCard.Name = "_lblAcceptedCard";
            _lblAcceptedCard.Size = new System.Drawing.Size(168, 46);
            _lblAcceptedCard.TabIndex = 1;
            _lblAcceptedCard.Text = "0";
            _lblAcceptedCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitleAccepted
            // 
            lblTitleAccepted.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitleAccepted.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTitleAccepted.Location = new System.Drawing.Point(10, 10);
            lblTitleAccepted.Name = "lblTitleAccepted";
            lblTitleAccepted.Size = new System.Drawing.Size(168, 30);
            lblTitleAccepted.TabIndex = 0;
            lblTitleAccepted.Text = "المقبولون";
            lblTitleAccepted.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardPresent
            // 
            cardPresent.BackColor = System.Drawing.Color.White;
            cardPresent.Controls.Add(_lblPresentCard);
            cardPresent.Controls.Add(lblTitlePresent);
            cardPresent.Dock = System.Windows.Forms.DockStyle.Fill;
            cardPresent.Location = new System.Drawing.Point(406, 6);
            cardPresent.Margin = new System.Windows.Forms.Padding(6);
            cardPresent.Name = "cardPresent";
            cardPresent.Padding = new System.Windows.Forms.Padding(10);
            cardPresent.Size = new System.Drawing.Size(188, 96);
            cardPresent.TabIndex = 2;
            // 
            // _lblPresentCard
            // 
            _lblPresentCard.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblPresentCard.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            _lblPresentCard.Location = new System.Drawing.Point(10, 40);
            _lblPresentCard.Name = "_lblPresentCard";
            _lblPresentCard.Size = new System.Drawing.Size(168, 46);
            _lblPresentCard.TabIndex = 1;
            _lblPresentCard.Text = "0";
            _lblPresentCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitlePresent
            // 
            lblTitlePresent.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitlePresent.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTitlePresent.Location = new System.Drawing.Point(10, 10);
            lblTitlePresent.Name = "lblTitlePresent";
            lblTitlePresent.Size = new System.Drawing.Size(168, 30);
            lblTitlePresent.TabIndex = 0;
            lblTitlePresent.Text = "حضور اليوم";
            lblTitlePresent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardAbsent
            // 
            cardAbsent.BackColor = System.Drawing.Color.White;
            cardAbsent.Controls.Add(_lblAbsentCard);
            cardAbsent.Controls.Add(lblTitleAbsent);
            cardAbsent.Dock = System.Windows.Forms.DockStyle.Fill;
            cardAbsent.Location = new System.Drawing.Point(206, 6);
            cardAbsent.Margin = new System.Windows.Forms.Padding(6);
            cardAbsent.Name = "cardAbsent";
            cardAbsent.Padding = new System.Windows.Forms.Padding(10);
            cardAbsent.Size = new System.Drawing.Size(188, 96);
            cardAbsent.TabIndex = 3;
            // 
            // _lblAbsentCard
            // 
            _lblAbsentCard.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblAbsentCard.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            _lblAbsentCard.Location = new System.Drawing.Point(10, 40);
            _lblAbsentCard.Name = "_lblAbsentCard";
            _lblAbsentCard.Size = new System.Drawing.Size(168, 46);
            _lblAbsentCard.TabIndex = 1;
            _lblAbsentCard.Text = "0";
            _lblAbsentCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitleAbsent
            // 
            lblTitleAbsent.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitleAbsent.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTitleAbsent.Location = new System.Drawing.Point(10, 10);
            lblTitleAbsent.Name = "lblTitleAbsent";
            lblTitleAbsent.Size = new System.Drawing.Size(168, 30);
            lblTitleAbsent.TabIndex = 0;
            lblTitleAbsent.Text = "غياب اليوم";
            lblTitleAbsent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardUnrecorded
            // 
            cardUnrecorded.BackColor = System.Drawing.Color.White;
            cardUnrecorded.Controls.Add(_lblUnrecordedCard);
            cardUnrecorded.Controls.Add(lblTitleUnrecorded);
            cardUnrecorded.Dock = System.Windows.Forms.DockStyle.Fill;
            cardUnrecorded.Location = new System.Drawing.Point(6, 6);
            cardUnrecorded.Margin = new System.Windows.Forms.Padding(6);
            cardUnrecorded.Name = "cardUnrecorded";
            cardUnrecorded.Padding = new System.Windows.Forms.Padding(10);
            cardUnrecorded.Size = new System.Drawing.Size(188, 96);
            cardUnrecorded.TabIndex = 4;
            // 
            // _lblUnrecordedCard
            // 
            _lblUnrecordedCard.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblUnrecordedCard.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            _lblUnrecordedCard.Location = new System.Drawing.Point(10, 40);
            _lblUnrecordedCard.Name = "_lblUnrecordedCard";
            _lblUnrecordedCard.Size = new System.Drawing.Size(168, 46);
            _lblUnrecordedCard.TabIndex = 1;
            _lblUnrecordedCard.Text = "0";
            _lblUnrecordedCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitleUnrecorded
            // 
            lblTitleUnrecorded.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitleUnrecorded.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTitleUnrecorded.Location = new System.Drawing.Point(10, 10);
            lblTitleUnrecorded.Name = "lblTitleUnrecorded";
            lblTitleUnrecorded.Size = new System.Drawing.Size(168, 30);
            lblTitleUnrecorded.TabIndex = 0;
            lblTitleUnrecorded.Text = "غير مسجل";
            lblTitleUnrecorded.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // actionBar
            // 
            actionBar.Controls.Add(actions);
            actionBar.Dock = System.Windows.Forms.DockStyle.Top;
            actionBar.Location = new System.Drawing.Point(0, 190);
            actionBar.Name = "actionBar";
            actionBar.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            actionBar.Size = new System.Drawing.Size(1000, 60);
            actionBar.TabIndex = 2;
            // 
            // actions
            // 
            actions.AutoScroll = true;
            actions.Controls.Add(btnPromoteStudents);
            actions.Controls.Add(btnAttendance);
            actions.Controls.Add(btnStudentProfile);
            actions.Controls.Add(btnAddStudent);
            actions.Dock = System.Windows.Forms.DockStyle.Fill;
            actions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            actions.Location = new System.Drawing.Point(0, 10);
            actions.Margin = new System.Windows.Forms.Padding(0);
            actions.Name = "actions";
            actions.Size = new System.Drawing.Size(1000, 50);
            actions.TabIndex = 0;
            actions.WrapContents = false;
            // 
            // btnPromoteStudents
            // 
            btnPromoteStudents.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            btnPromoteStudents.Cursor = System.Windows.Forms.Cursors.Hand;
            btnPromoteStudents.FlatAppearance.BorderSize = 0;
            btnPromoteStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPromoteStudents.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnPromoteStudents.ForeColor = System.Drawing.Color.White;
            btnPromoteStudents.Location = new System.Drawing.Point(812, 0);
            btnPromoteStudents.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            btnPromoteStudents.Name = "btnPromoteStudents";
            btnPromoteStudents.Size = new System.Drawing.Size(188, 45);
            btnPromoteStudents.TabIndex = 0;
            btnPromoteStudents.Text = "ترفيع نهاية العام";
            btnPromoteStudents.UseVisualStyleBackColor = false;
            btnPromoteStudents.Click += btnPromoteStudents_Click;
            // 
            // btnAttendance
            // 
            btnAttendance.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAttendance.FlatAppearance.BorderSize = 0;
            btnAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAttendance.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnAttendance.ForeColor = System.Drawing.Color.White;
            btnAttendance.Location = new System.Drawing.Point(624, 0);
            btnAttendance.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Size = new System.Drawing.Size(180, 45);
            btnAttendance.TabIndex = 1;
            btnAttendance.Text = "تسجيل الحضور";
            btnAttendance.UseVisualStyleBackColor = false;
            btnAttendance.Click += btnAttendance_Click;
            // 
            // btnStudentProfile
            // 
            btnStudentProfile.BackColor = System.Drawing.Color.FromArgb(14, 116, 144);
            btnStudentProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            btnStudentProfile.FlatAppearance.BorderSize = 0;
            btnStudentProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStudentProfile.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnStudentProfile.ForeColor = System.Drawing.Color.White;
            btnStudentProfile.Location = new System.Drawing.Point(436, 0);
            btnStudentProfile.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            btnStudentProfile.Name = "btnStudentProfile";
            btnStudentProfile.Size = new System.Drawing.Size(180, 45);
            btnStudentProfile.TabIndex = 2;
            btnStudentProfile.Text = "إدارة ملف الطالب";
            btnStudentProfile.UseVisualStyleBackColor = false;
            btnStudentProfile.Click += btnStudentProfile_Click;
            // 
            // btnAddStudent
            // 
            btnAddStudent.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnAddStudent.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddStudent.FlatAppearance.BorderSize = 0;
            btnAddStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddStudent.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnAddStudent.ForeColor = System.Drawing.Color.White;
            btnAddStudent.Location = new System.Drawing.Point(248, 0);
            btnAddStudent.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new System.Drawing.Size(180, 45);
            btnAddStudent.TabIndex = 3;
            btnAddStudent.Text = "تسجيل/قبول طالب";
            btnAddStudent.UseVisualStyleBackColor = false;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // gridContainer
            // 
            gridContainer.BackColor = System.Drawing.Color.White;
            gridContainer.Controls.Add(_grid);
            gridContainer.Controls.Add(_lblSummary);
            gridContainer.Controls.Add(_gridTabs);
            gridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            gridContainer.Location = new System.Drawing.Point(0, 250);
            gridContainer.Name = "gridContainer";
            gridContainer.Padding = new System.Windows.Forms.Padding(20);
            gridContainer.Size = new System.Drawing.Size(1000, 450);
            gridContainer.TabIndex = 3;
            // 
            // _grid
            // 
            _grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { studentIdColumn, registrationNumberColumn, studentNameColumn, levelColumn, classColumn, guardianColumn, phoneColumn, admissionStatusColumn, documentsCountColumn, todayAttendanceColumn, profileActionColumn, attendanceActionColumn });
            _grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.Dock = System.Windows.Forms.DockStyle.Fill;
            _grid.Location = new System.Drawing.Point(20, 102);
            _grid.Name = "_grid";
            _grid.RowTemplate.Height = 25;
            _grid.Size = new System.Drawing.Size(960, 328);
            _grid.TabIndex = 2;
            // 
            // studentIdColumn
            // 
            studentIdColumn.HeaderText = "معرف الطالب الداخلي";
            studentIdColumn.Name = "StudentId";
            studentIdColumn.ReadOnly = true;
            studentIdColumn.Visible = false;
            // 
            // registrationNumberColumn
            // 
            registrationNumberColumn.HeaderText = "رقم القيد";
            registrationNumberColumn.Name = "RegistrationNumber";
            registrationNumberColumn.ReadOnly = true;
            // 
            // studentNameColumn
            // 
            studentNameColumn.HeaderText = "اسم الطالب";
            studentNameColumn.Name = "StudentName";
            studentNameColumn.ReadOnly = true;
            // 
            // levelColumn
            // 
            levelColumn.HeaderText = "المرحلة الدراسية";
            levelColumn.Name = "Level";
            levelColumn.ReadOnly = true;
            // 
            // classColumn
            // 
            classColumn.HeaderText = "الصف الدراسي";
            classColumn.Name = "Class";
            classColumn.ReadOnly = true;
            // 
            // guardianColumn
            // 
            guardianColumn.HeaderText = "اسم ولي الأمر";
            guardianColumn.Name = "Guardian";
            guardianColumn.ReadOnly = true;
            // 
            // phoneColumn
            // 
            phoneColumn.HeaderText = "جوال ولي الأمر";
            phoneColumn.Name = "Phone";
            phoneColumn.ReadOnly = true;
            // 
            // admissionStatusColumn
            // 
            admissionStatusColumn.HeaderText = "حالة القبول";
            admissionStatusColumn.Name = "AdmissionStatus";
            admissionStatusColumn.ReadOnly = true;
            // 
            // documentsCountColumn
            // 
            documentsCountColumn.HeaderText = "عدد الوثائق";
            documentsCountColumn.Name = "DocumentsCount";
            documentsCountColumn.ReadOnly = true;
            // 
            // todayAttendanceColumn
            // 
            todayAttendanceColumn.HeaderText = "حضور اليوم";
            todayAttendanceColumn.Name = "TodayAttendance";
            todayAttendanceColumn.ReadOnly = true;
            // 
            // profileActionColumn
            // 
            profileActionColumn.HeaderText = "ملف الطالب";
            profileActionColumn.Name = "ActionProfile";
            profileActionColumn.ReadOnly = true;
            profileActionColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            profileActionColumn.Text = "فتح الملف";
            profileActionColumn.UseColumnTextForButtonValue = true;
            // 
            // attendanceActionColumn
            // 
            attendanceActionColumn.HeaderText = "الحضور";
            attendanceActionColumn.Name = "ActionAttendance";
            attendanceActionColumn.ReadOnly = true;
            attendanceActionColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            attendanceActionColumn.Text = "الحضور";
            attendanceActionColumn.UseColumnTextForButtonValue = true;
            // 
            // _lblSummary
            // 
            _lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            _lblSummary.Location = new System.Drawing.Point(20, 60);
            _lblSummary.Name = "_lblSummary";
            _lblSummary.Size = new System.Drawing.Size(960, 42);
            _lblSummary.TabIndex = 1;
            _lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            _lblSummary.Visible = false;
            // 
            // _gridTabs
            // 
            _gridTabs.Controls.Add(tabStudentFiles);
            _gridTabs.Controls.Add(tabAttendanceRecords);
            _gridTabs.Controls.Add(tabAdmissions);
            _gridTabs.Dock = System.Windows.Forms.DockStyle.Top;
            _gridTabs.ItemSize = new System.Drawing.Size(180, 30);
            _gridTabs.Location = new System.Drawing.Point(20, 20);
            _gridTabs.Name = "_gridTabs";
            _gridTabs.Padding = new System.Drawing.Point(16, 4);
            _gridTabs.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            _gridTabs.RightToLeftLayout = true;
            _gridTabs.SelectedIndex = 0;
            _gridTabs.Size = new System.Drawing.Size(960, 40);
            _gridTabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            _gridTabs.TabIndex = 0;
            // 
            // tabStudentFiles
            // 
            tabStudentFiles.Location = new System.Drawing.Point(4, 34);
            tabStudentFiles.Name = "tabStudentFiles";
            tabStudentFiles.Padding = new System.Windows.Forms.Padding(3);
            tabStudentFiles.Size = new System.Drawing.Size(952, 2);
            tabStudentFiles.TabIndex = 0;
            tabStudentFiles.Text = "ملفات الطلاب";
            tabStudentFiles.UseVisualStyleBackColor = true;
            // 
            // tabAttendanceRecords
            // 
            tabAttendanceRecords.Location = new System.Drawing.Point(4, 34);
            tabAttendanceRecords.Name = "tabAttendanceRecords";
            tabAttendanceRecords.Padding = new System.Windows.Forms.Padding(3);
            tabAttendanceRecords.Size = new System.Drawing.Size(952, 2);
            tabAttendanceRecords.TabIndex = 1;
            tabAttendanceRecords.Text = "الحضور والغياب";
            tabAttendanceRecords.UseVisualStyleBackColor = true;
            // 
            // tabAdmissions
            // 
            tabAdmissions.Location = new System.Drawing.Point(4, 34);
            tabAdmissions.Name = "tabAdmissions";
            tabAdmissions.Padding = new System.Windows.Forms.Padding(3);
            tabAdmissions.Size = new System.Drawing.Size(952, 2);
            tabAdmissions.TabIndex = 2;
            tabAdmissions.Text = "القبول والوثائق";
            tabAdmissions.UseVisualStyleBackColor = true;
            // 
            // StudentsView
            // 
            Controls.Add(gridContainer);
            Controls.Add(actionBar);
            Controls.Add(pnlSummary);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "StudentsView";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            Size = new System.Drawing.Size(1000, 700);
            pnlSummary.ResumeLayout(false);
            tlpSummary.ResumeLayout(false);
            cardTotalStudents.ResumeLayout(false);
            cardAccepted.ResumeLayout(false);
            cardPresent.ResumeLayout(false);
            cardAbsent.ResumeLayout(false);
            cardUnrecorded.ResumeLayout(false);
            actionBar.ResumeLayout(false);
            actions.ResumeLayout(false);
            gridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            _gridTabs.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.TableLayoutPanel tlpSummary;
        private System.Windows.Forms.Panel cardTotalStudents;
        private System.Windows.Forms.Label _lblTotalStudentsCard;
        private System.Windows.Forms.Label lblTitleTotalStudents;
        private System.Windows.Forms.Panel cardAccepted;
        private System.Windows.Forms.Label _lblAcceptedCard;
        private System.Windows.Forms.Label lblTitleAccepted;
        private System.Windows.Forms.Panel cardPresent;
        private System.Windows.Forms.Label _lblPresentCard;
        private System.Windows.Forms.Label lblTitlePresent;
        private System.Windows.Forms.Panel cardAbsent;
        private System.Windows.Forms.Label _lblAbsentCard;
        private System.Windows.Forms.Label lblTitleAbsent;
        private System.Windows.Forms.Panel cardUnrecorded;
        private System.Windows.Forms.Label _lblUnrecordedCard;
        private System.Windows.Forms.Label lblTitleUnrecorded;
        private System.Windows.Forms.Panel actionBar;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Button btnPromoteStudents;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Button btnStudentProfile;
        private System.Windows.Forms.Button btnAddStudent;
        private System.Windows.Forms.Panel gridContainer;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn registrationNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn levelColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn classColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn guardianColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn phoneColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn admissionStatusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn documentsCountColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn todayAttendanceColumn;
        private System.Windows.Forms.DataGridViewButtonColumn profileActionColumn;
        private System.Windows.Forms.DataGridViewButtonColumn attendanceActionColumn;
        private System.Windows.Forms.TabControl _gridTabs;
        private System.Windows.Forms.TabPage tabStudentFiles;
        private System.Windows.Forms.TabPage tabAttendanceRecords;
        private System.Windows.Forms.TabPage tabAdmissions;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.Label _lblSummary;
    }
}
