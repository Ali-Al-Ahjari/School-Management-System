namespace نظام_ادارة_مدرسة.Forms
{
    partial class IssueInvoiceForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IssueInvoiceForm));
            root = new TableLayoutPanel();
            lblTitle = new Label();
            fields = new TableLayoutPanel();
            rowStudent = new TableLayoutPanel();
            lblStudent = new Label();
            _cmbStudent = new ComboBox();
            rowAmount = new TableLayoutPanel();
            lblAmount = new Label();
            _txtAmount = new TextBox();
            rowDate = new TableLayoutPanel();
            lblDate = new Label();
            _dtpDate = new DateTimePicker();
            rowStatus = new TableLayoutPanel();
            lblStatus = new Label();
            _cmbStatus = new ComboBox();
            actions = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            root.SuspendLayout();
            fields.SuspendLayout();
            rowStudent.SuspendLayout();
            rowAmount.SuspendLayout();
            rowDate.SuspendLayout();
            rowStatus.SuspendLayout();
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
            root.Size = new Size(484, 491);
            root.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Margin = new Padding(0, 0, 0, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(444, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "فاتورة رسوم دراسية";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // fields
            // 
            fields.AutoScroll = true;
            fields.ColumnCount = 1;
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.Controls.Add(rowStudent, 0, 0);
            fields.Controls.Add(rowAmount, 0, 1);
            fields.Controls.Add(rowDate, 0, 2);
            fields.Controls.Add(rowStatus, 0, 3);
            fields.Dock = DockStyle.Fill;
            fields.Location = new Point(23, 88);
            fields.Name = "fields";
            fields.RowCount = 5;
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle());
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            fields.Size = new Size(438, 318);
            fields.TabIndex = 1;
            // 
            // rowStudent
            // 
            rowStudent.AutoSize = true;
            rowStudent.ColumnCount = 1;
            rowStudent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowStudent.Controls.Add(lblStudent, 0, 0);
            rowStudent.Controls.Add(_cmbStudent, 0, 1);
            rowStudent.Dock = DockStyle.Top;
            rowStudent.Location = new Point(0, 0);
            rowStudent.Margin = new Padding(0, 0, 0, 12);
            rowStudent.Name = "rowStudent";
            rowStudent.RowCount = 2;
            rowStudent.RowStyles.Add(new RowStyle());
            rowStudent.RowStyles.Add(new RowStyle());
            rowStudent.Size = new Size(438, 52);
            rowStudent.TabIndex = 0;
            // 
            // lblStudent
            // 
            lblStudent.Dock = DockStyle.Top;
            lblStudent.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblStudent.Location = new Point(0, 0);
            lblStudent.Margin = new Padding(0);
            lblStudent.Name = "lblStudent";
            lblStudent.Size = new Size(438, 24);
            lblStudent.TabIndex = 0;
            lblStudent.Text = "الطالب:";
            lblStudent.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _cmbStudent
            // 
            _cmbStudent.Dock = DockStyle.Top;
            _cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbStudent.FlatStyle = FlatStyle.Flat;
            _cmbStudent.Font = new Font("Segoe UI", 11F);
            _cmbStudent.ForeColor = Color.FromArgb(17, 24, 39);
            _cmbStudent.Location = new Point(0, 24);
            _cmbStudent.Margin = new Padding(0);
            _cmbStudent.Name = "_cmbStudent";
            _cmbStudent.Size = new Size(438, 28);
            _cmbStudent.TabIndex = 1;
            // 
            // rowAmount
            // 
            rowAmount.AutoSize = true;
            rowAmount.ColumnCount = 1;
            rowAmount.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowAmount.Controls.Add(lblAmount, 0, 0);
            rowAmount.Controls.Add(_txtAmount, 0, 1);
            rowAmount.Dock = DockStyle.Top;
            rowAmount.Location = new Point(0, 64);
            rowAmount.Margin = new Padding(0, 0, 0, 12);
            rowAmount.Name = "rowAmount";
            rowAmount.RowCount = 2;
            rowAmount.RowStyles.Add(new RowStyle());
            rowAmount.RowStyles.Add(new RowStyle());
            rowAmount.Size = new Size(438, 51);
            rowAmount.TabIndex = 1;
            // 
            // lblAmount
            // 
            lblAmount.Dock = DockStyle.Top;
            lblAmount.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblAmount.Location = new Point(0, 0);
            lblAmount.Margin = new Padding(0);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(438, 24);
            lblAmount.TabIndex = 0;
            lblAmount.Text = "المبلغ (ريال):";
            lblAmount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _txtAmount
            // 
            _txtAmount.BorderStyle = BorderStyle.FixedSingle;
            _txtAmount.Dock = DockStyle.Top;
            _txtAmount.Font = new Font("Segoe UI", 11F);
            _txtAmount.ForeColor = Color.FromArgb(17, 24, 39);
            _txtAmount.Location = new Point(0, 24);
            _txtAmount.Margin = new Padding(0);
            _txtAmount.Name = "_txtAmount";
            _txtAmount.Size = new Size(438, 27);
            _txtAmount.TabIndex = 1;
            // 
            // rowDate
            // 
            rowDate.AutoSize = true;
            rowDate.ColumnCount = 1;
            rowDate.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowDate.Controls.Add(lblDate, 0, 0);
            rowDate.Controls.Add(_dtpDate, 0, 1);
            rowDate.Dock = DockStyle.Top;
            rowDate.Location = new Point(0, 127);
            rowDate.Margin = new Padding(0, 0, 0, 12);
            rowDate.Name = "rowDate";
            rowDate.RowCount = 2;
            rowDate.RowStyles.Add(new RowStyle());
            rowDate.RowStyles.Add(new RowStyle());
            rowDate.Size = new Size(438, 51);
            rowDate.TabIndex = 2;
            // 
            // lblDate
            // 
            lblDate.Dock = DockStyle.Top;
            lblDate.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblDate.Location = new Point(0, 0);
            lblDate.Margin = new Padding(0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(438, 24);
            lblDate.TabIndex = 0;
            lblDate.Text = "تاريخ الفاتورة:";
            lblDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _dtpDate
            // 
            _dtpDate.CalendarForeColor = Color.FromArgb(17, 24, 39);
            _dtpDate.CalendarMonthBackground = Color.FromArgb(255, 255, 255);
            _dtpDate.CalendarTitleBackColor = Color.FromArgb(79, 70, 229);
            _dtpDate.CalendarTitleForeColor = Color.White;
            _dtpDate.CalendarTrailingForeColor = Color.FromArgb(156, 163, 175);
            _dtpDate.Dock = DockStyle.Top;
            _dtpDate.Font = new Font("Segoe UI", 11F);
            _dtpDate.Format = DateTimePickerFormat.Short;
            _dtpDate.Location = new Point(0, 24);
            _dtpDate.Margin = new Padding(0);
            _dtpDate.Name = "_dtpDate";
            _dtpDate.Size = new Size(438, 27);
            _dtpDate.TabIndex = 1;
            // 
            // rowStatus
            // 
            rowStatus.AutoSize = true;
            rowStatus.ColumnCount = 1;
            rowStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowStatus.Controls.Add(lblStatus, 0, 0);
            rowStatus.Controls.Add(_cmbStatus, 0, 1);
            rowStatus.Dock = DockStyle.Top;
            rowStatus.Location = new Point(0, 190);
            rowStatus.Margin = new Padding(0, 0, 0, 12);
            rowStatus.Name = "rowStatus";
            rowStatus.RowCount = 2;
            rowStatus.RowStyles.Add(new RowStyle());
            rowStatus.RowStyles.Add(new RowStyle());
            rowStatus.Size = new Size(438, 52);
            rowStatus.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Top;
            lblStatus.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblStatus.Location = new Point(0, 0);
            lblStatus.Margin = new Padding(0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(438, 24);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "الحالة:";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _cmbStatus
            // 
            _cmbStatus.Dock = DockStyle.Top;
            _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbStatus.FlatStyle = FlatStyle.Flat;
            _cmbStatus.Font = new Font("Segoe UI", 11F);
            _cmbStatus.ForeColor = Color.FromArgb(17, 24, 39);
            _cmbStatus.FormattingEnabled = true;
            _cmbStatus.Items.AddRange(new object[] { "غير مدفوع", "مدفوع" });
            _cmbStatus.Location = new Point(0, 24);
            _cmbStatus.Margin = new Padding(0);
            _cmbStatus.Name = "_cmbStatus";
            _cmbStatus.Size = new Size(438, 28);
            _cmbStatus.TabIndex = 1;
            // 
            // actions
            // 
            actions.AutoSize = true;
            actions.Controls.Add(btnCancel);
            actions.Controls.Add(btnSave);
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.RightToLeft;
            actions.Location = new Point(23, 412);
            actions.Name = "actions";
            actions.Padding = new Padding(0, 12, 0, 0);
            actions.Size = new Size(438, 56);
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
            btnSave.BackColor = Color.FromArgb(245, 158, 11);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 132, 0);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 144, 0);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Variable Display", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Image = (Image)resources.GetObject("btnSave.Image");
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(118, 12);
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(12, 0, 12, 0);
            btnSave.Size = new Size(162, 44);
            btnSave.TabIndex = 1;
            btnSave.Text = "إصدار الفاتورة";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // IssueInvoiceForm
            // 
            ClientSize = new Size(484, 491);
            Controls.Add(root);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(17, 24, 39);
            MinimizeBox = false;
            MinimumSize = new Size(460, 500);
            Name = "IssueInvoiceForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "إصدار فاتورة جديدة";
            root.ResumeLayout(false);
            root.PerformLayout();
            fields.ResumeLayout(false);
            fields.PerformLayout();
            rowStudent.ResumeLayout(false);
            rowAmount.ResumeLayout(false);
            rowAmount.PerformLayout();
            rowDate.ResumeLayout(false);
            rowStatus.ResumeLayout(false);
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

        private System.Windows.Forms.TableLayoutPanel rowStudent;
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.ComboBox _cmbStudent;

        private System.Windows.Forms.TableLayoutPanel rowAmount;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox _txtAmount;

        private System.Windows.Forms.TableLayoutPanel rowDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker _dtpDate;

        private System.Windows.Forms.TableLayoutPanel rowStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox _cmbStatus;
    }
}