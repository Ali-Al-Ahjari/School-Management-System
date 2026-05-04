namespace نظام_ادارة_مدرسة.Forms
{
    partial class AddStudentForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddStudentForm));
            root = new TableLayoutPanel();
            lblTitle = new Label();
            fields = new TableLayoutPanel();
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
            btnRemoveDoc = new Button();
            btnAttach = new Button();
            actions = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            root.SuspendLayout();
            fields.SuspendLayout();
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
            root.Size = new Size(544, 933);
            root.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Margin = new Padding(0, 0, 0, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(504, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "تسجيل وقبول طالب جديد";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // fields
            // 
            fields.AutoScroll = true;
            fields.ColumnCount = 1;
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.Controls.Add(rowName, 0, 0);
            fields.Controls.Add(rowLevel, 0, 1);
            fields.Controls.Add(rowClass, 0, 2);
            fields.Controls.Add(rowGuardian, 0, 3);
            fields.Controls.Add(rowPhone, 0, 4);
            fields.Controls.Add(rowEnrollmentDate, 0, 5);
            fields.Controls.Add(rowAdmissionStatus, 0, 6);
            fields.Controls.Add(rowNotes, 0, 7);
            fields.Controls.Add(rowDocuments, 0, 8);
            fields.Dock = DockStyle.Fill;
            fields.Location = new Point(23, 88);
            fields.Name = "fields";
            fields.RowCount = 10;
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
            fields.Size = new Size(498, 760);
            fields.TabIndex = 1;
            // 
            // rowName
            // 
            rowName.AutoSize = true;
            rowName.ColumnCount = 1;
            rowName.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowName.Controls.Add(lblName, 0, 0);
            rowName.Controls.Add(_txtName, 0, 1);
            rowName.Dock = DockStyle.Top;
            rowName.Location = new Point(0, 0);
            rowName.Margin = new Padding(0, 0, 0, 12);
            rowName.Name = "rowName";
            rowName.RowCount = 2;
            rowName.RowStyles.Add(new RowStyle());
            rowName.RowStyles.Add(new RowStyle());
            rowName.Size = new Size(498, 51);
            rowName.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.Dock = DockStyle.Top;
            lblName.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblName.Location = new Point(0, 0);
            lblName.Margin = new Padding(0);
            lblName.Name = "lblName";
            lblName.Size = new Size(498, 24);
            lblName.TabIndex = 0;
            lblName.Text = "اسم الطالب الرباعي:";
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
            _txtName.Size = new Size(498, 27);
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
            rowLevel.Location = new Point(0, 63);
            rowLevel.Margin = new Padding(0, 0, 0, 12);
            rowLevel.Name = "rowLevel";
            rowLevel.RowCount = 2;
            rowLevel.RowStyles.Add(new RowStyle());
            rowLevel.RowStyles.Add(new RowStyle());
            rowLevel.Size = new Size(498, 52);
            rowLevel.TabIndex = 1;
            // 
            // lblLevel
            // 
            lblLevel.Dock = DockStyle.Top;
            lblLevel.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblLevel.Location = new Point(0, 0);
            lblLevel.Margin = new Padding(0);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(498, 24);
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
            _cmbLevel.Size = new Size(498, 28);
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
            rowClass.Location = new Point(0, 127);
            rowClass.Margin = new Padding(0, 0, 0, 12);
            rowClass.Name = "rowClass";
            rowClass.RowCount = 2;
            rowClass.RowStyles.Add(new RowStyle());
            rowClass.RowStyles.Add(new RowStyle());
            rowClass.Size = new Size(498, 52);
            rowClass.TabIndex = 2;
            // 
            // lblClass
            // 
            lblClass.Dock = DockStyle.Top;
            lblClass.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblClass.Location = new Point(0, 0);
            lblClass.Margin = new Padding(0);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(498, 24);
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
            _cmbClass.Size = new Size(498, 28);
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
            rowGuardian.Location = new Point(0, 191);
            rowGuardian.Margin = new Padding(0, 0, 0, 12);
            rowGuardian.Name = "rowGuardian";
            rowGuardian.RowCount = 2;
            rowGuardian.RowStyles.Add(new RowStyle());
            rowGuardian.RowStyles.Add(new RowStyle());
            rowGuardian.Size = new Size(498, 51);
            rowGuardian.TabIndex = 3;
            // 
            // lblGuardian
            // 
            lblGuardian.Dock = DockStyle.Top;
            lblGuardian.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblGuardian.Location = new Point(0, 0);
            lblGuardian.Margin = new Padding(0);
            lblGuardian.Name = "lblGuardian";
            lblGuardian.Size = new Size(498, 24);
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
            _txtGuardian.Size = new Size(498, 27);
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
            rowPhone.Location = new Point(0, 254);
            rowPhone.Margin = new Padding(0, 0, 0, 12);
            rowPhone.Name = "rowPhone";
            rowPhone.RowCount = 2;
            rowPhone.RowStyles.Add(new RowStyle());
            rowPhone.RowStyles.Add(new RowStyle());
            rowPhone.Size = new Size(498, 51);
            rowPhone.TabIndex = 4;
            // 
            // lblPhone
            // 
            lblPhone.Dock = DockStyle.Top;
            lblPhone.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblPhone.Location = new Point(0, 0);
            lblPhone.Margin = new Padding(0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(498, 24);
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
            _txtPhone.Size = new Size(498, 27);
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
            rowEnrollmentDate.Location = new Point(0, 317);
            rowEnrollmentDate.Margin = new Padding(0, 0, 0, 12);
            rowEnrollmentDate.Name = "rowEnrollmentDate";
            rowEnrollmentDate.RowCount = 2;
            rowEnrollmentDate.RowStyles.Add(new RowStyle());
            rowEnrollmentDate.RowStyles.Add(new RowStyle());
            rowEnrollmentDate.Size = new Size(498, 51);
            rowEnrollmentDate.TabIndex = 5;
            // 
            // lblEnrollmentDate
            // 
            lblEnrollmentDate.Dock = DockStyle.Top;
            lblEnrollmentDate.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblEnrollmentDate.Location = new Point(0, 0);
            lblEnrollmentDate.Margin = new Padding(0);
            lblEnrollmentDate.Name = "lblEnrollmentDate";
            lblEnrollmentDate.Size = new Size(498, 24);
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
            _dtpEnrollmentDate.Size = new Size(498, 27);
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
            rowAdmissionStatus.Location = new Point(0, 380);
            rowAdmissionStatus.Margin = new Padding(0, 0, 0, 12);
            rowAdmissionStatus.Name = "rowAdmissionStatus";
            rowAdmissionStatus.RowCount = 2;
            rowAdmissionStatus.RowStyles.Add(new RowStyle());
            rowAdmissionStatus.RowStyles.Add(new RowStyle());
            rowAdmissionStatus.Size = new Size(498, 52);
            rowAdmissionStatus.TabIndex = 6;
            // 
            // lblAdmissionStatus
            // 
            lblAdmissionStatus.Dock = DockStyle.Top;
            lblAdmissionStatus.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblAdmissionStatus.Location = new Point(0, 0);
            lblAdmissionStatus.Margin = new Padding(0);
            lblAdmissionStatus.Name = "lblAdmissionStatus";
            lblAdmissionStatus.Size = new Size(498, 24);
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
            _cmbAdmissionStatus.Items.AddRange(new object[] { "مقبول", "قيد المراجعة", "مرفوض" });
            _cmbAdmissionStatus.Location = new Point(0, 24);
            _cmbAdmissionStatus.Margin = new Padding(0);
            _cmbAdmissionStatus.Name = "_cmbAdmissionStatus";
            _cmbAdmissionStatus.Size = new Size(498, 28);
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
            rowNotes.Location = new Point(0, 444);
            rowNotes.Margin = new Padding(0, 0, 0, 12);
            rowNotes.Name = "rowNotes";
            rowNotes.RowCount = 2;
            rowNotes.RowStyles.Add(new RowStyle());
            rowNotes.RowStyles.Add(new RowStyle());
            rowNotes.Size = new Size(498, 104);
            rowNotes.TabIndex = 7;
            // 
            // lblNotes
            // 
            lblNotes.Dock = DockStyle.Top;
            lblNotes.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblNotes.Location = new Point(0, 0);
            lblNotes.Margin = new Padding(0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(498, 24);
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
            _txtNotes.Size = new Size(498, 80);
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
            rowDocuments.Location = new Point(0, 560);
            rowDocuments.Margin = new Padding(0, 0, 0, 12);
            rowDocuments.Name = "rowDocuments";
            rowDocuments.RowCount = 3;
            rowDocuments.RowStyles.Add(new RowStyle());
            rowDocuments.RowStyles.Add(new RowStyle());
            rowDocuments.RowStyles.Add(new RowStyle());
            rowDocuments.Size = new Size(498, 184);
            rowDocuments.TabIndex = 8;
            // 
            // lblDocuments
            // 
            lblDocuments.Dock = DockStyle.Top;
            lblDocuments.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblDocuments.Location = new Point(0, 0);
            lblDocuments.Margin = new Padding(0);
            lblDocuments.Name = "lblDocuments";
            lblDocuments.Size = new Size(498, 24);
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
            _lstDocuments.Size = new Size(492, 104);
            _lstDocuments.TabIndex = 1;
            // 
            // documentButtons
            // 
            documentButtons.AutoSize = true;
            documentButtons.Controls.Add(btnRemoveDoc);
            documentButtons.Controls.Add(btnAttach);
            documentButtons.Dock = DockStyle.Top;
            documentButtons.FlowDirection = FlowDirection.RightToLeft;
            documentButtons.Location = new Point(0, 140);
            documentButtons.Margin = new Padding(0, 6, 0, 0);
            documentButtons.Name = "documentButtons";
            documentButtons.Size = new Size(498, 44);
            documentButtons.TabIndex = 2;
            documentButtons.WrapContents = false;
            // 
            // btnRemoveDoc
            // 
            btnRemoveDoc.BackColor = Color.FromArgb(226, 232, 240);
            btnRemoveDoc.Cursor = Cursors.Hand;
            btnRemoveDoc.FlatAppearance.BorderSize = 0;
            btnRemoveDoc.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 206, 214);
            btnRemoveDoc.FlatAppearance.MouseOverBackColor = Color.FromArgb(212, 218, 226);
            btnRemoveDoc.FlatStyle = FlatStyle.Flat;
            btnRemoveDoc.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnRemoveDoc.Image = (Image)resources.GetObject("btnRemoveDoc.Image");
            btnRemoveDoc.ImageAlign = ContentAlignment.MiddleLeft;
            btnRemoveDoc.Location = new Point(0, 0);
            btnRemoveDoc.Margin = new Padding(0);
            btnRemoveDoc.Name = "btnRemoveDoc";
            btnRemoveDoc.Padding = new Padding(12, 0, 12, 0);
            btnRemoveDoc.Size = new Size(142, 44);
            btnRemoveDoc.TabIndex = 0;
            btnRemoveDoc.Text = "حذف المحدد";
            btnRemoveDoc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRemoveDoc.UseVisualStyleBackColor = false;
            btnRemoveDoc.Click += btnRemoveDoc_Click;
            // 
            // btnAttach
            // 
            btnAttach.BackColor = Color.FromArgb(15, 118, 110);
            btnAttach.Cursor = Cursors.Hand;
            btnAttach.FlatAppearance.BorderSize = 0;
            btnAttach.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 92, 84);
            btnAttach.FlatAppearance.MouseOverBackColor = Color.FromArgb(1, 104, 96);
            btnAttach.FlatStyle = FlatStyle.Flat;
            btnAttach.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnAttach.ForeColor = Color.White;
            btnAttach.Image = (Image)resources.GetObject("btnAttach.Image");
            btnAttach.ImageAlign = ContentAlignment.MiddleLeft;
            btnAttach.Location = new Point(142, 0);
            btnAttach.Margin = new Padding(0);
            btnAttach.Name = "btnAttach";
            btnAttach.Padding = new Padding(12, 0, 12, 0);
            btnAttach.Size = new Size(153, 44);
            btnAttach.TabIndex = 1;
            btnAttach.Text = "إرفاق وثيقة";
            btnAttach.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAttach.UseVisualStyleBackColor = false;
            btnAttach.Click += btnAttach_Click;
            // 
            // actions
            // 
            actions.AutoSize = true;
            actions.Controls.Add(btnCancel);
            actions.Controls.Add(btnSave);
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.RightToLeft;
            actions.Location = new Point(23, 854);
            actions.Name = "actions";
            actions.Padding = new Padding(0, 12, 0, 0);
            actions.Size = new Size(498, 56);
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
            btnSave.Size = new Size(150, 44);
            btnSave.TabIndex = 1;
            btnSave.Text = "حفظ القبول";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // AddStudentForm
            // 
            ClientSize = new Size(544, 933);
            Controls.Add(root);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(17, 24, 39);
            MinimizeBox = false;
            MinimumSize = new Size(520, 680);
            Name = "AddStudentForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "تسجيل وقبول طالب جديد";
            root.ResumeLayout(false);
            root.PerformLayout();
            fields.ResumeLayout(false);
            fields.PerformLayout();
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
        private System.Windows.Forms.TableLayoutPanel fields;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;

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
        private System.Windows.Forms.Button btnRemoveDoc;
        private System.Windows.Forms.Button btnAttach;
    }
}