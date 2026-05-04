namespace نظام_ادارة_مدرسة.Forms
{
    partial class StudentProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentProfileForm));
            root = new TableLayoutPanel();
            lblTitle = new Label();
            fieldsScrollHost = new Panel();
            fields = new TableLayoutPanel();
            rowRegistrationNumber = new TableLayoutPanel();
            lblRegistrationNumber = new Label();
            _txtRegistrationNumber = new TextBox();
            rowName = new TableLayoutPanel();
            lblName = new Label();
            _txtName = new TextBox();
            rowLevel = new TableLayoutPanel();
            lblLevel = new Label();
            _cmbLevel = new ComboBox();
            rowClass = new TableLayoutPanel();
            lblClass = new Label();
            _cmbClass = new ComboBox();
            rowGuardian = new TableLayoutPanel();
            lblGuardian = new Label();
            _txtGuardian = new TextBox();
            rowPhone = new TableLayoutPanel();
            lblPhone = new Label();
            _txtPhone = new TextBox();
            rowEnrollmentDate = new TableLayoutPanel();
            lblEnrollmentDate = new Label();
            _dtpEnrollmentDate = new DateTimePicker();
            rowAdmissionStatus = new TableLayoutPanel();
            lblAdmissionStatus = new Label();
            _cmbAdmissionStatus = new ComboBox();
            rowNotes = new TableLayoutPanel();
            lblNotes = new Label();
            _txtNotes = new TextBox();
            rowDocuments = new TableLayoutPanel();
            lblDocuments = new Label();
            _lstDocuments = new ListBox();
            documentButtons = new FlowLayoutPanel();
            btnDeleteDoc = new Button();
            btnOpenDoc = new Button();
            btnAttachDoc = new Button();
            actions = new FlowLayoutPanel();
            btnClose = new Button();
            btnSave = new Button();
            root.SuspendLayout();
            fieldsScrollHost.SuspendLayout();
            fields.SuspendLayout();
            rowRegistrationNumber.SuspendLayout();
            rowName.SuspendLayout();
            rowLevel.SuspendLayout();
            rowClass.SuspendLayout();
            rowGuardian.SuspendLayout();
            rowPhone.SuspendLayout();
            rowEnrollmentDate.SuspendLayout();
            rowAdmissionStatus.SuspendLayout();
            rowNotes.SuspendLayout();
            rowDocuments.SuspendLayout();
            documentButtons.SuspendLayout();
            actions.SuspendLayout();
            SuspendLayout();
            // 
            // root
            // 
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.Controls.Add(lblTitle, 0, 0);
            root.Controls.Add(fieldsScrollHost, 0, 1);
            root.Controls.Add(actions, 0, 2);
            root.Dock = DockStyle.Fill;
            root.Location = new Point(0, 0);
            root.Name = "root";
            root.Padding = new Padding(20);
            root.RowCount = 3;
            root.RowStyles.Add(new RowStyle());
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle());
            root.Size = new Size(584, 751);
            root.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Margin = new Padding(0, 0, 0, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(544, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "إدارة ملف الطالب";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // fieldsScrollHost
            // 
            fieldsScrollHost.AutoScroll = true;
            fieldsScrollHost.Controls.Add(fields);
            fieldsScrollHost.Dock = DockStyle.Fill;
            fieldsScrollHost.Location = new Point(23, 88);
            fieldsScrollHost.Name = "fieldsScrollHost";
            fieldsScrollHost.RightToLeft = RightToLeft.Yes;
            fieldsScrollHost.Size = new Size(538, 578);
            fieldsScrollHost.TabIndex = 1;
            // 
            // fields
            // 
            fields.AutoSize = true;
            fields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            fields.ColumnCount = 1;
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.Controls.Add(rowRegistrationNumber, 0, 0);
            fields.Controls.Add(rowName, 0, 1);
            fields.Controls.Add(rowLevel, 0, 2);
            fields.Controls.Add(rowClass, 0, 3);
            fields.Controls.Add(rowGuardian, 0, 4);
            fields.Controls.Add(rowPhone, 0, 5);
            fields.Controls.Add(rowEnrollmentDate, 0, 6);
            fields.Controls.Add(rowAdmissionStatus, 0, 7);
            fields.Controls.Add(rowNotes, 0, 8);
            fields.Controls.Add(rowDocuments, 0, 9);
            fields.Dock = DockStyle.Top;
            fields.Location = new Point(0, 0);
            fields.Margin = new Padding(0);
            fields.Name = "fields";
            fields.RightToLeft = RightToLeft.Yes;
            fields.RowCount = 11;
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            fields.Size = new Size(521, 819);
            fields.TabIndex = 0;
            // 
            // rowRegistrationNumber
            // 
            rowRegistrationNumber.AutoSize = true;
            rowRegistrationNumber.ColumnCount = 1;
            rowRegistrationNumber.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowRegistrationNumber.Controls.Add(lblRegistrationNumber, 0, 0);
            rowRegistrationNumber.Controls.Add(_txtRegistrationNumber, 0, 1);
            rowRegistrationNumber.Dock = DockStyle.Top;
            rowRegistrationNumber.Location = new Point(0, 0);
            rowRegistrationNumber.Margin = new Padding(0, 0, 0, 12);
            rowRegistrationNumber.Name = "rowRegistrationNumber";
            rowRegistrationNumber.RowCount = 2;
            rowRegistrationNumber.RowStyles.Add(new RowStyle());
            rowRegistrationNumber.RowStyles.Add(new RowStyle());
            rowRegistrationNumber.Size = new Size(521, 51);
            rowRegistrationNumber.TabIndex = 0;
            // 
            // lblRegistrationNumber
            // 
            lblRegistrationNumber.Dock = DockStyle.Top;
            lblRegistrationNumber.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblRegistrationNumber.Location = new Point(0, 0);
            lblRegistrationNumber.Margin = new Padding(0);
            lblRegistrationNumber.Name = "lblRegistrationNumber";
            lblRegistrationNumber.Size = new Size(521, 24);
            lblRegistrationNumber.TabIndex = 0;
            lblRegistrationNumber.Text = "رقم القيد:";
            lblRegistrationNumber.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _txtRegistrationNumber
            // 
            _txtRegistrationNumber.BackColor = Color.FromArgb(243, 244, 246);
            _txtRegistrationNumber.BorderStyle = BorderStyle.FixedSingle;
            _txtRegistrationNumber.Dock = DockStyle.Top;
            _txtRegistrationNumber.Font = new Font("Segoe UI", 11F);
            _txtRegistrationNumber.ForeColor = Color.FromArgb(107, 114, 128);
            _txtRegistrationNumber.Location = new Point(0, 24);
            _txtRegistrationNumber.Margin = new Padding(0);
            _txtRegistrationNumber.Name = "_txtRegistrationNumber";
            _txtRegistrationNumber.ReadOnly = true;
            _txtRegistrationNumber.Size = new Size(521, 27);
            _txtRegistrationNumber.TabIndex = 1;
            // 
            // rowName
            // 
            rowName.AutoSize = true;
            rowName.ColumnCount = 1;
            rowName.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowName.Controls.Add(lblName, 0, 0);
            rowName.Controls.Add(_txtName, 0, 1);
            rowName.Dock = DockStyle.Top;
            rowName.Location = new Point(0, 63);
            rowName.Margin = new Padding(0, 0, 0, 12);
            rowName.Name = "rowName";
            rowName.RowCount = 2;
            rowName.RowStyles.Add(new RowStyle());
            rowName.RowStyles.Add(new RowStyle());
            rowName.Size = new Size(521, 51);
            rowName.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.Dock = DockStyle.Top;
            lblName.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblName.Location = new Point(0, 0);
            lblName.Margin = new Padding(0);
            lblName.Name = "lblName";
            lblName.Size = new Size(521, 24);
            lblName.TabIndex = 0;
            lblName.Text = "اسم الطالب:";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _txtName
            // 
            _txtName.BorderStyle = BorderStyle.FixedSingle;
            _txtName.Dock = DockStyle.Top;
            _txtName.Font = new Font("Segoe UI", 11F);
            _txtName.ForeColor = Color.FromArgb(17, 24, 39);
            _txtName.Location = new Point(0, 24);
            _txtName.Margin = new Padding(0);
            _txtName.Name = "_txtName";
            _txtName.Size = new Size(521, 27);
            _txtName.TabIndex = 1;
            // 
            // rowLevel
            // 
            rowLevel.AutoSize = true;
            rowLevel.ColumnCount = 1;
            rowLevel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowLevel.Controls.Add(lblLevel, 0, 0);
            rowLevel.Controls.Add(_cmbLevel, 0, 1);
            rowLevel.Dock = DockStyle.Top;
            rowLevel.Location = new Point(0, 126);
            rowLevel.Margin = new Padding(0, 0, 0, 12);
            rowLevel.Name = "rowLevel";
            rowLevel.RowCount = 2;
            rowLevel.RowStyles.Add(new RowStyle());
            rowLevel.RowStyles.Add(new RowStyle());
            rowLevel.Size = new Size(521, 52);
            rowLevel.TabIndex = 2;
            // 
            // lblLevel
            // 
            lblLevel.Dock = DockStyle.Top;
            lblLevel.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblLevel.Location = new Point(0, 0);
            lblLevel.Margin = new Padding(0);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(521, 24);
            lblLevel.TabIndex = 0;
            lblLevel.Text = "المرحلة الدراسية:";
            lblLevel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _cmbLevel
            // 
            _cmbLevel.Dock = DockStyle.Top;
            _cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbLevel.FlatStyle = FlatStyle.Flat;
            _cmbLevel.Font = new Font("Segoe UI", 11F);
            _cmbLevel.ForeColor = Color.FromArgb(17, 24, 39);
            _cmbLevel.FormattingEnabled = true;
            _cmbLevel.Items.AddRange(new object[] { "الابتدائية", "المتوسطة", "الثانوية" });
            _cmbLevel.Location = new Point(0, 24);
            _cmbLevel.Margin = new Padding(0);
            _cmbLevel.Name = "_cmbLevel";
            _cmbLevel.Size = new Size(521, 28);
            _cmbLevel.TabIndex = 1;
            // 
            // rowClass
            // 
            rowClass.AutoSize = true;
            rowClass.ColumnCount = 1;
            rowClass.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowClass.Controls.Add(lblClass, 0, 0);
            rowClass.Controls.Add(_cmbClass, 0, 1);
            rowClass.Dock = DockStyle.Top;
            rowClass.Location = new Point(0, 190);
            rowClass.Margin = new Padding(0, 0, 0, 12);
            rowClass.Name = "rowClass";
            rowClass.RowCount = 2;
            rowClass.RowStyles.Add(new RowStyle());
            rowClass.RowStyles.Add(new RowStyle());
            rowClass.Size = new Size(521, 52);
            rowClass.TabIndex = 3;
            // 
            // lblClass
            // 
            lblClass.Dock = DockStyle.Top;
            lblClass.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblClass.Location = new Point(0, 0);
            lblClass.Margin = new Padding(0);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(521, 24);
            lblClass.TabIndex = 0;
            lblClass.Text = "الصف:";
            lblClass.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _cmbClass
            // 
            _cmbClass.Dock = DockStyle.Top;
            _cmbClass.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbClass.FlatStyle = FlatStyle.Flat;
            _cmbClass.Font = new Font("Segoe UI", 11F);
            _cmbClass.ForeColor = Color.FromArgb(17, 24, 39);
            _cmbClass.FormattingEnabled = true;
            _cmbClass.Location = new Point(0, 24);
            _cmbClass.Margin = new Padding(0);
            _cmbClass.Name = "_cmbClass";
            _cmbClass.Size = new Size(521, 28);
            _cmbClass.TabIndex = 1;
            // 
            // rowGuardian
            // 
            rowGuardian.AutoSize = true;
            rowGuardian.ColumnCount = 1;
            rowGuardian.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowGuardian.Controls.Add(lblGuardian, 0, 0);
            rowGuardian.Controls.Add(_txtGuardian, 0, 1);
            rowGuardian.Dock = DockStyle.Top;
            rowGuardian.Location = new Point(0, 254);
            rowGuardian.Margin = new Padding(0, 0, 0, 12);
            rowGuardian.Name = "rowGuardian";
            rowGuardian.RowCount = 2;
            rowGuardian.RowStyles.Add(new RowStyle());
            rowGuardian.RowStyles.Add(new RowStyle());
            rowGuardian.Size = new Size(521, 51);
            rowGuardian.TabIndex = 4;
            // 
            // lblGuardian
            // 
            lblGuardian.Dock = DockStyle.Top;
            lblGuardian.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblGuardian.Location = new Point(0, 0);
            lblGuardian.Margin = new Padding(0);
            lblGuardian.Name = "lblGuardian";
            lblGuardian.Size = new Size(521, 24);
            lblGuardian.TabIndex = 0;
            lblGuardian.Text = "ولي الأمر:";
            lblGuardian.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _txtGuardian
            // 
            _txtGuardian.BorderStyle = BorderStyle.FixedSingle;
            _txtGuardian.Dock = DockStyle.Top;
            _txtGuardian.Font = new Font("Segoe UI", 11F);
            _txtGuardian.ForeColor = Color.FromArgb(17, 24, 39);
            _txtGuardian.Location = new Point(0, 24);
            _txtGuardian.Margin = new Padding(0);
            _txtGuardian.Name = "_txtGuardian";
            _txtGuardian.Size = new Size(521, 27);
            _txtGuardian.TabIndex = 1;
            // 
            // rowPhone
            // 
            rowPhone.AutoSize = true;
            rowPhone.ColumnCount = 1;
            rowPhone.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowPhone.Controls.Add(lblPhone, 0, 0);
            rowPhone.Controls.Add(_txtPhone, 0, 1);
            rowPhone.Dock = DockStyle.Top;
            rowPhone.Location = new Point(0, 317);
            rowPhone.Margin = new Padding(0, 0, 0, 12);
            rowPhone.Name = "rowPhone";
            rowPhone.RowCount = 2;
            rowPhone.RowStyles.Add(new RowStyle());
            rowPhone.RowStyles.Add(new RowStyle());
            rowPhone.Size = new Size(521, 51);
            rowPhone.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.Dock = DockStyle.Top;
            lblPhone.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblPhone.Location = new Point(0, 0);
            lblPhone.Margin = new Padding(0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(521, 24);
            lblPhone.TabIndex = 0;
            lblPhone.Text = "رقم الجوال:";
            lblPhone.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _txtPhone
            // 
            _txtPhone.BorderStyle = BorderStyle.FixedSingle;
            _txtPhone.Dock = DockStyle.Top;
            _txtPhone.Font = new Font("Segoe UI", 11F);
            _txtPhone.ForeColor = Color.FromArgb(17, 24, 39);
            _txtPhone.Location = new Point(0, 24);
            _txtPhone.Margin = new Padding(0);
            _txtPhone.Name = "_txtPhone";
            _txtPhone.Size = new Size(521, 27);
            _txtPhone.TabIndex = 1;
            // 
            // rowEnrollmentDate
            // 
            rowEnrollmentDate.AutoSize = true;
            rowEnrollmentDate.ColumnCount = 1;
            rowEnrollmentDate.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowEnrollmentDate.Controls.Add(lblEnrollmentDate, 0, 0);
            rowEnrollmentDate.Controls.Add(_dtpEnrollmentDate, 0, 1);
            rowEnrollmentDate.Dock = DockStyle.Top;
            rowEnrollmentDate.Location = new Point(0, 380);
            rowEnrollmentDate.Margin = new Padding(0, 0, 0, 12);
            rowEnrollmentDate.Name = "rowEnrollmentDate";
            rowEnrollmentDate.RowCount = 2;
            rowEnrollmentDate.RowStyles.Add(new RowStyle());
            rowEnrollmentDate.RowStyles.Add(new RowStyle());
            rowEnrollmentDate.Size = new Size(521, 51);
            rowEnrollmentDate.TabIndex = 6;
            // 
            // lblEnrollmentDate
            // 
            lblEnrollmentDate.Dock = DockStyle.Top;
            lblEnrollmentDate.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblEnrollmentDate.Location = new Point(0, 0);
            lblEnrollmentDate.Margin = new Padding(0);
            lblEnrollmentDate.Name = "lblEnrollmentDate";
            lblEnrollmentDate.Size = new Size(521, 24);
            lblEnrollmentDate.TabIndex = 0;
            lblEnrollmentDate.Text = "تاريخ التسجيل:";
            lblEnrollmentDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _dtpEnrollmentDate
            // 
            _dtpEnrollmentDate.CalendarForeColor = Color.FromArgb(17, 24, 39);
            _dtpEnrollmentDate.CalendarMonthBackground = Color.FromArgb(255, 255, 255);
            _dtpEnrollmentDate.CalendarTitleBackColor = Color.FromArgb(79, 70, 229);
            _dtpEnrollmentDate.CalendarTitleForeColor = Color.White;
            _dtpEnrollmentDate.CalendarTrailingForeColor = Color.FromArgb(156, 163, 175);
            _dtpEnrollmentDate.Dock = DockStyle.Top;
            _dtpEnrollmentDate.Font = new Font("Segoe UI", 11F);
            _dtpEnrollmentDate.Format = DateTimePickerFormat.Short;
            _dtpEnrollmentDate.Location = new Point(0, 24);
            _dtpEnrollmentDate.Margin = new Padding(0);
            _dtpEnrollmentDate.Name = "_dtpEnrollmentDate";
            _dtpEnrollmentDate.Size = new Size(521, 27);
            _dtpEnrollmentDate.TabIndex = 1;
            // 
            // rowAdmissionStatus
            // 
            rowAdmissionStatus.AutoSize = true;
            rowAdmissionStatus.ColumnCount = 1;
            rowAdmissionStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowAdmissionStatus.Controls.Add(lblAdmissionStatus, 0, 0);
            rowAdmissionStatus.Controls.Add(_cmbAdmissionStatus, 0, 1);
            rowAdmissionStatus.Dock = DockStyle.Top;
            rowAdmissionStatus.Location = new Point(0, 443);
            rowAdmissionStatus.Margin = new Padding(0, 0, 0, 12);
            rowAdmissionStatus.Name = "rowAdmissionStatus";
            rowAdmissionStatus.RowCount = 2;
            rowAdmissionStatus.RowStyles.Add(new RowStyle());
            rowAdmissionStatus.RowStyles.Add(new RowStyle());
            rowAdmissionStatus.Size = new Size(521, 52);
            rowAdmissionStatus.TabIndex = 7;
            // 
            // lblAdmissionStatus
            // 
            lblAdmissionStatus.Dock = DockStyle.Top;
            lblAdmissionStatus.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblAdmissionStatus.Location = new Point(0, 0);
            lblAdmissionStatus.Margin = new Padding(0);
            lblAdmissionStatus.Name = "lblAdmissionStatus";
            lblAdmissionStatus.Size = new Size(521, 24);
            lblAdmissionStatus.TabIndex = 0;
            lblAdmissionStatus.Text = "حالة القبول:";
            lblAdmissionStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _cmbAdmissionStatus
            // 
            _cmbAdmissionStatus.Dock = DockStyle.Top;
            _cmbAdmissionStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAdmissionStatus.FlatStyle = FlatStyle.Flat;
            _cmbAdmissionStatus.Font = new Font("Segoe UI", 11F);
            _cmbAdmissionStatus.ForeColor = Color.FromArgb(17, 24, 39);
            _cmbAdmissionStatus.FormattingEnabled = true;
            _cmbAdmissionStatus.Items.AddRange(new object[] { "مقبول", "قيد المراجعة", "مرفوض", "متخرج" });
            _cmbAdmissionStatus.Location = new Point(0, 24);
            _cmbAdmissionStatus.Margin = new Padding(0);
            _cmbAdmissionStatus.Name = "_cmbAdmissionStatus";
            _cmbAdmissionStatus.Size = new Size(521, 28);
            _cmbAdmissionStatus.TabIndex = 1;
            // 
            // rowNotes
            // 
            rowNotes.AutoSize = true;
            rowNotes.ColumnCount = 1;
            rowNotes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowNotes.Controls.Add(lblNotes, 0, 0);
            rowNotes.Controls.Add(_txtNotes, 0, 1);
            rowNotes.Dock = DockStyle.Top;
            rowNotes.Location = new Point(0, 507);
            rowNotes.Margin = new Padding(0, 0, 0, 12);
            rowNotes.Name = "rowNotes";
            rowNotes.RowCount = 2;
            rowNotes.RowStyles.Add(new RowStyle());
            rowNotes.RowStyles.Add(new RowStyle());
            rowNotes.Size = new Size(521, 104);
            rowNotes.TabIndex = 8;
            // 
            // lblNotes
            // 
            lblNotes.Dock = DockStyle.Top;
            lblNotes.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblNotes.Location = new Point(0, 0);
            lblNotes.Margin = new Padding(0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(521, 24);
            lblNotes.TabIndex = 0;
            lblNotes.Text = "ملاحظات الملف:";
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
            _txtNotes.Size = new Size(521, 80);
            _txtNotes.TabIndex = 1;
            // 
            // rowDocuments
            // 
            rowDocuments.AutoSize = true;
            rowDocuments.ColumnCount = 1;
            rowDocuments.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowDocuments.Controls.Add(lblDocuments, 0, 0);
            rowDocuments.Controls.Add(_lstDocuments, 0, 1);
            rowDocuments.Controls.Add(documentButtons, 0, 2);
            rowDocuments.Dock = DockStyle.Top;
            rowDocuments.Location = new Point(0, 623);
            rowDocuments.Margin = new Padding(0, 0, 0, 12);
            rowDocuments.Name = "rowDocuments";
            rowDocuments.RowCount = 3;
            rowDocuments.RowStyles.Add(new RowStyle());
            rowDocuments.RowStyles.Add(new RowStyle());
            rowDocuments.RowStyles.Add(new RowStyle());
            rowDocuments.Size = new Size(521, 184);
            rowDocuments.TabIndex = 9;
            // 
            // lblDocuments
            // 
            lblDocuments.Dock = DockStyle.Top;
            lblDocuments.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblDocuments.Location = new Point(0, 0);
            lblDocuments.Margin = new Padding(0);
            lblDocuments.Name = "lblDocuments";
            lblDocuments.Size = new Size(521, 24);
            lblDocuments.TabIndex = 0;
            lblDocuments.Text = "وثائق الطالب:";
            lblDocuments.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lstDocuments
            // 
            _lstDocuments.BorderStyle = BorderStyle.FixedSingle;
            _lstDocuments.Dock = DockStyle.Top;
            _lstDocuments.Font = new Font("Segoe UI", 10F);
            _lstDocuments.ForeColor = Color.FromArgb(17, 24, 39);
            _lstDocuments.HorizontalScrollbar = true;
            _lstDocuments.Location = new Point(3, 27);
            _lstDocuments.Name = "_lstDocuments";
            _lstDocuments.Size = new Size(515, 104);
            _lstDocuments.TabIndex = 1;
            // 
            // documentButtons
            // 
            documentButtons.AutoSize = true;
            documentButtons.Controls.Add(btnDeleteDoc);
            documentButtons.Controls.Add(btnOpenDoc);
            documentButtons.Controls.Add(btnAttachDoc);
            documentButtons.Dock = DockStyle.Top;
            documentButtons.FlowDirection = FlowDirection.RightToLeft;
            documentButtons.Location = new Point(0, 140);
            documentButtons.Margin = new Padding(0, 6, 0, 0);
            documentButtons.Name = "documentButtons";
            documentButtons.Size = new Size(521, 44);
            documentButtons.TabIndex = 2;
            documentButtons.WrapContents = false;
            // 
            // btnDeleteDoc
            // 
            btnDeleteDoc.BackColor = Color.FromArgb(226, 232, 240);
            btnDeleteDoc.Cursor = Cursors.Hand;
            btnDeleteDoc.FlatAppearance.BorderSize = 0;
            btnDeleteDoc.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 206, 214);
            btnDeleteDoc.FlatAppearance.MouseOverBackColor = Color.FromArgb(212, 218, 226);
            btnDeleteDoc.FlatStyle = FlatStyle.Flat;
            btnDeleteDoc.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnDeleteDoc.Image = (Image)resources.GetObject("btnDeleteDoc.Image");
            btnDeleteDoc.ImageAlign = ContentAlignment.MiddleLeft;
            btnDeleteDoc.Location = new Point(0, 0);
            btnDeleteDoc.Margin = new Padding(0);
            btnDeleteDoc.Name = "btnDeleteDoc";
            btnDeleteDoc.Padding = new Padding(12, 0, 12, 0);
            btnDeleteDoc.Size = new Size(112, 44);
            btnDeleteDoc.TabIndex = 0;
            btnDeleteDoc.Text = "حذف";
            btnDeleteDoc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDeleteDoc.UseVisualStyleBackColor = false;
            btnDeleteDoc.Click += btnDeleteDoc_Click;
            // 
            // btnOpenDoc
            // 
            btnOpenDoc.BackColor = Color.FromArgb(226, 232, 240);
            btnOpenDoc.Cursor = Cursors.Hand;
            btnOpenDoc.FlatAppearance.BorderSize = 0;
            btnOpenDoc.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 206, 214);
            btnOpenDoc.FlatAppearance.MouseOverBackColor = Color.FromArgb(212, 218, 226);
            btnOpenDoc.FlatStyle = FlatStyle.Flat;
            btnOpenDoc.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnOpenDoc.Image = (Image)resources.GetObject("btnOpenDoc.Image");
            btnOpenDoc.ImageAlign = ContentAlignment.MiddleLeft;
            btnOpenDoc.Location = new Point(112, 0);
            btnOpenDoc.Margin = new Padding(0);
            btnOpenDoc.Name = "btnOpenDoc";
            btnOpenDoc.Padding = new Padding(12, 0, 12, 0);
            btnOpenDoc.Size = new Size(103, 44);
            btnOpenDoc.TabIndex = 1;
            btnOpenDoc.Text = "فتح";
            btnOpenDoc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnOpenDoc.UseVisualStyleBackColor = false;
            btnOpenDoc.Click += btnOpenDoc_Click;
            // 
            // btnAttachDoc
            // 
            btnAttachDoc.BackColor = Color.FromArgb(15, 118, 110);
            btnAttachDoc.Cursor = Cursors.Hand;
            btnAttachDoc.FlatAppearance.BorderSize = 0;
            btnAttachDoc.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 92, 84);
            btnAttachDoc.FlatAppearance.MouseOverBackColor = Color.FromArgb(1, 104, 96);
            btnAttachDoc.FlatStyle = FlatStyle.Flat;
            btnAttachDoc.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnAttachDoc.ForeColor = Color.White;
            btnAttachDoc.Image = (Image)resources.GetObject("btnAttachDoc.Image");
            btnAttachDoc.ImageAlign = ContentAlignment.MiddleLeft;
            btnAttachDoc.Location = new Point(215, 0);
            btnAttachDoc.Margin = new Padding(0);
            btnAttachDoc.Name = "btnAttachDoc";
            btnAttachDoc.Padding = new Padding(12, 0, 12, 0);
            btnAttachDoc.Size = new Size(138, 44);
            btnAttachDoc.TabIndex = 2;
            btnAttachDoc.Text = "إضافة.";
            btnAttachDoc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAttachDoc.UseVisualStyleBackColor = false;
            btnAttachDoc.Click += btnAttachDoc_Click;
            // 
            // actions
            // 
            actions.AutoSize = true;
            actions.Controls.Add(btnClose);
            actions.Controls.Add(btnSave);
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.RightToLeft;
            actions.Location = new Point(23, 672);
            actions.Name = "actions";
            actions.Padding = new Padding(0, 12, 0, 0);
            actions.Size = new Size(538, 56);
            actions.TabIndex = 2;
            actions.WrapContents = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(226, 232, 240);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 206, 214);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(212, 218, 226);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Variable Display", 11F, FontStyle.Bold);
            btnClose.Image = (Image)resources.GetObject("btnClose.Image");
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(0, 12);
            btnClose.Margin = new Padding(8, 0, 0, 0);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(12, 0, 12, 0);
            btnClose.Size = new Size(110, 44);
            btnClose.TabIndex = 0;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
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
            btnSave.Location = new Point(118, 12);
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(12, 0, 12, 0);
            btnSave.Size = new Size(160, 44);
            btnSave.TabIndex = 1;
            btnSave.Text = "حفظ التعديلات";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // StudentProfileForm
            // 
            ClientSize = new Size(584, 751);
            Controls.Add(root);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(17, 24, 39);
            MinimizeBox = false;
            MinimumSize = new Size(560, 700);
            Name = "StudentProfileForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "إدارة ملف الطالب";
            root.ResumeLayout(false);
            root.PerformLayout();
            fieldsScrollHost.ResumeLayout(false);
            fieldsScrollHost.PerformLayout();
            fields.ResumeLayout(false);
            fields.PerformLayout();
            rowRegistrationNumber.ResumeLayout(false);
            rowRegistrationNumber.PerformLayout();
            rowName.ResumeLayout(false);
            rowName.PerformLayout();
            rowLevel.ResumeLayout(false);
            rowClass.ResumeLayout(false);
            rowGuardian.ResumeLayout(false);
            rowGuardian.PerformLayout();
            rowPhone.ResumeLayout(false);
            rowPhone.PerformLayout();
            rowEnrollmentDate.ResumeLayout(false);
            rowAdmissionStatus.ResumeLayout(false);
            rowNotes.ResumeLayout(false);
            rowNotes.PerformLayout();
            rowDocuments.ResumeLayout(false);
            rowDocuments.PerformLayout();
            documentButtons.ResumeLayout(false);
            actions.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel fieldsScrollHost;
        private System.Windows.Forms.TableLayoutPanel fields;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;

        private System.Windows.Forms.TableLayoutPanel rowRegistrationNumber;
        private System.Windows.Forms.Label lblRegistrationNumber;
        private System.Windows.Forms.TextBox _txtRegistrationNumber;

        private System.Windows.Forms.TableLayoutPanel rowName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox _txtName;

        private System.Windows.Forms.TableLayoutPanel rowLevel;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.ComboBox _cmbLevel;

        private System.Windows.Forms.TableLayoutPanel rowClass;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox _cmbClass;

        private System.Windows.Forms.TableLayoutPanel rowGuardian;
        private System.Windows.Forms.Label lblGuardian;
        private System.Windows.Forms.TextBox _txtGuardian;

        private System.Windows.Forms.TableLayoutPanel rowPhone;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox _txtPhone;

        private System.Windows.Forms.TableLayoutPanel rowEnrollmentDate;
        private System.Windows.Forms.Label lblEnrollmentDate;
        private System.Windows.Forms.DateTimePicker _dtpEnrollmentDate;

        private System.Windows.Forms.TableLayoutPanel rowAdmissionStatus;
        private System.Windows.Forms.Label lblAdmissionStatus;
        private System.Windows.Forms.ComboBox _cmbAdmissionStatus;

        private System.Windows.Forms.TableLayoutPanel rowNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox _txtNotes;

        private System.Windows.Forms.TableLayoutPanel rowDocuments;
        private System.Windows.Forms.Label lblDocuments;
        private System.Windows.Forms.ListBox _lstDocuments;
        private System.Windows.Forms.FlowLayoutPanel documentButtons;
        private System.Windows.Forms.Button btnDeleteDoc;
        private System.Windows.Forms.Button btnOpenDoc;
        private System.Windows.Forms.Button btnAttachDoc;
    }
}
