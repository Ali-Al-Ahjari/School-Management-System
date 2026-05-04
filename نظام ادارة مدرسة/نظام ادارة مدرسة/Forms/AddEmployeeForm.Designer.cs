namespace نظام_ادارة_مدرسة.Forms
{
    partial class AddEmployeeForm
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
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.fields = new System.Windows.Forms.TableLayoutPanel();
            this.rowName = new System.Windows.Forms.TableLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this._txtName = new System.Windows.Forms.TextBox();
            this.rowJob = new System.Windows.Forms.TableLayoutPanel();
            this.lblJob = new System.Windows.Forms.Label();
            this._txtJob = new System.Windows.Forms.TextBox();
            this.rowSalary = new System.Windows.Forms.TableLayoutPanel();
            this.lblSalary = new System.Windows.Forms.Label();
            this._txtBaseSalary = new System.Windows.Forms.TextBox();
            this.rowJoin = new System.Windows.Forms.TableLayoutPanel();
            this.lblJoin = new System.Windows.Forms.Label();
            this._dtpJoin = new System.Windows.Forms.DateTimePicker();
            this.rowStatus = new System.Windows.Forms.TableLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this._cmbStatus = new System.Windows.Forms.ComboBox();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.root.SuspendLayout();
            this.fields.SuspendLayout();
            this.rowName.SuspendLayout();
            this.rowJob.SuspendLayout();
            this.rowSalary.SuspendLayout();
            this.rowJoin.SuspendLayout();
            this.rowStatus.SuspendLayout();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            // 
            // root
            // 
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Controls.Add(this.lblTitle, 0, 0);
            this.root.Controls.Add(this.fields, 0, 1);
            this.root.Controls.Add(this.actions, 0, 2);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(0, 0);
            this.root.Name = "root";
            this.root.Padding = new System.Windows.Forms.Padding(20);
            this.root.RowCount = 3;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.root.Size = new System.Drawing.Size(484, 521);
            this.root.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(444, 55);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تعيين موظف جديد";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fields
            // 
            this.fields.AutoScroll = true;
            this.fields.ColumnCount = 1;
            this.fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fields.Controls.Add(this.rowName, 0, 0);
            this.fields.Controls.Add(this.rowJob, 0, 1);
            this.fields.Controls.Add(this.rowSalary, 0, 2);
            this.fields.Controls.Add(this.rowJoin, 0, 3);
            this.fields.Controls.Add(this.rowStatus, 0, 4);
            this.fields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fields.Location = new System.Drawing.Point(23, 88);
            this.fields.Name = "fields";
            this.fields.RowCount = 6;
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fields.Size = new System.Drawing.Size(438, 349);
            this.fields.TabIndex = 1;
            // 
            // rowName
            // 
            this.rowName.AutoSize = true;
            this.rowName.ColumnCount = 1;
            this.rowName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rowName.Controls.Add(this.lblName, 0, 0);
            this.rowName.Controls.Add(this._txtName, 0, 1);
            this.rowName.Dock = System.Windows.Forms.DockStyle.Top;
            this.rowName.Location = new System.Drawing.Point(0, 0);
            this.rowName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.rowName.Name = "rowName";
            this.rowName.RowCount = 2;
            this.rowName.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowName.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowName.Size = new System.Drawing.Size(438, 60);
            this.rowName.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(0, 0);
            this.lblName.Margin = new System.Windows.Forms.Padding(0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(438, 24);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "اسم الموظف الرباعي:";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtName
            // 
            this._txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtName.Dock = System.Windows.Forms.DockStyle.Top;
            this._txtName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._txtName.Location = new System.Drawing.Point(0, 24);
            this._txtName.Margin = new System.Windows.Forms.Padding(0);
            this._txtName.Name = "_txtName";
            this._txtName.Size = new System.Drawing.Size(438, 27);
            this._txtName.TabIndex = 1;
            // 
            // rowJob
            // 
            this.rowJob.AutoSize = true;
            this.rowJob.ColumnCount = 1;
            this.rowJob.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rowJob.Controls.Add(this.lblJob, 0, 0);
            this.rowJob.Controls.Add(this._txtJob, 0, 1);
            this.rowJob.Dock = System.Windows.Forms.DockStyle.Top;
            this.rowJob.Location = new System.Drawing.Point(0, 72);
            this.rowJob.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.rowJob.Name = "rowJob";
            this.rowJob.RowCount = 2;
            this.rowJob.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowJob.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowJob.Size = new System.Drawing.Size(438, 60);
            this.rowJob.TabIndex = 1;
            // 
            // lblJob
            // 
            this.lblJob.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblJob.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblJob.Location = new System.Drawing.Point(0, 0);
            this.lblJob.Margin = new System.Windows.Forms.Padding(0);
            this.lblJob.Name = "lblJob";
            this.lblJob.Size = new System.Drawing.Size(438, 24);
            this.lblJob.TabIndex = 0;
            this.lblJob.Text = "المسمى الوظيفي:";
            this.lblJob.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtJob
            // 
            this._txtJob.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtJob.Dock = System.Windows.Forms.DockStyle.Top;
            this._txtJob.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._txtJob.Location = new System.Drawing.Point(0, 24);
            this._txtJob.Margin = new System.Windows.Forms.Padding(0);
            this._txtJob.Name = "_txtJob";
            this._txtJob.Size = new System.Drawing.Size(438, 27);
            this._txtJob.TabIndex = 1;
            // 
            // rowSalary
            // 
            this.rowSalary.AutoSize = true;
            this.rowSalary.ColumnCount = 1;
            this.rowSalary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rowSalary.Controls.Add(this.lblSalary, 0, 0);
            this.rowSalary.Controls.Add(this._txtBaseSalary, 0, 1);
            this.rowSalary.Dock = System.Windows.Forms.DockStyle.Top;
            this.rowSalary.Location = new System.Drawing.Point(0, 144);
            this.rowSalary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.rowSalary.Name = "rowSalary";
            this.rowSalary.RowCount = 2;
            this.rowSalary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowSalary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowSalary.Size = new System.Drawing.Size(438, 60);
            this.rowSalary.TabIndex = 2;
            // 
            // lblSalary
            // 
            this.lblSalary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSalary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSalary.Location = new System.Drawing.Point(0, 0);
            this.lblSalary.Margin = new System.Windows.Forms.Padding(0);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(438, 24);
            this.lblSalary.TabIndex = 0;
            this.lblSalary.Text = "الراتب الأساسي (ريال):";
            this.lblSalary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtBaseSalary
            // 
            this._txtBaseSalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtBaseSalary.Dock = System.Windows.Forms.DockStyle.Top;
            this._txtBaseSalary.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._txtBaseSalary.Location = new System.Drawing.Point(0, 24);
            this._txtBaseSalary.Margin = new System.Windows.Forms.Padding(0);
            this._txtBaseSalary.Name = "_txtBaseSalary";
            this._txtBaseSalary.Size = new System.Drawing.Size(438, 27);
            this._txtBaseSalary.TabIndex = 1;
            this._txtBaseSalary.Text = "5500";
            // 
            // rowJoin
            // 
            this.rowJoin.AutoSize = true;
            this.rowJoin.ColumnCount = 1;
            this.rowJoin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rowJoin.Controls.Add(this.lblJoin, 0, 0);
            this.rowJoin.Controls.Add(this._dtpJoin, 0, 1);
            this.rowJoin.Dock = System.Windows.Forms.DockStyle.Top;
            this.rowJoin.Location = new System.Drawing.Point(0, 216);
            this.rowJoin.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.rowJoin.Name = "rowJoin";
            this.rowJoin.RowCount = 2;
            this.rowJoin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowJoin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowJoin.Size = new System.Drawing.Size(438, 60);
            this.rowJoin.TabIndex = 3;
            // 
            // lblJoin
            // 
            this.lblJoin.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblJoin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblJoin.Location = new System.Drawing.Point(0, 0);
            this.lblJoin.Margin = new System.Windows.Forms.Padding(0);
            this.lblJoin.Name = "lblJoin";
            this.lblJoin.Size = new System.Drawing.Size(438, 24);
            this.lblJoin.TabIndex = 0;
            this.lblJoin.Text = "تاريخ التعيين:";
            this.lblJoin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _dtpJoin
            // 
            this._dtpJoin.Dock = System.Windows.Forms.DockStyle.Top;
            this._dtpJoin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._dtpJoin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpJoin.Location = new System.Drawing.Point(0, 24);
            this._dtpJoin.Margin = new System.Windows.Forms.Padding(0);
            this._dtpJoin.Name = "_dtpJoin";
            this._dtpJoin.Size = new System.Drawing.Size(438, 27);
            this._dtpJoin.TabIndex = 1;
            // 
            // rowStatus
            // 
            this.rowStatus.AutoSize = true;
            this.rowStatus.ColumnCount = 1;
            this.rowStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rowStatus.Controls.Add(this.lblStatus, 0, 0);
            this.rowStatus.Controls.Add(this._cmbStatus, 0, 1);
            this.rowStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.rowStatus.Location = new System.Drawing.Point(0, 288);
            this.rowStatus.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.rowStatus.Name = "rowStatus";
            this.rowStatus.RowCount = 2;
            this.rowStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rowStatus.Size = new System.Drawing.Size(438, 62);
            this.rowStatus.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(438, 24);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "حالة الموظف:";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _cmbStatus
            // 
            this._cmbStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this._cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cmbStatus.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._cmbStatus.FormattingEnabled = true;
            this._cmbStatus.Items.AddRange(new object[] {
            "على رأس العمل",
            "إجازة",
            "منقطع"});
            this._cmbStatus.Location = new System.Drawing.Point(0, 24);
            this._cmbStatus.Margin = new System.Windows.Forms.Padding(0);
            this._cmbStatus.Name = "_cmbStatus";
            this._cmbStatus.Size = new System.Drawing.Size(438, 28);
            this._cmbStatus.TabIndex = 1;
            // 
            // actions
            // 
            this.actions.AutoSize = true;
            this.actions.Controls.Add(this.btnCancel);
            this.actions.Controls.Add(this.btnSave);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.actions.Location = new System.Drawing.Point(23, 443);
            this.actions.Name = "actions";
            this.actions.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.actions.Size = new System.Drawing.Size(438, 55);
            this.actions.TabIndex = 2;
            this.actions.WrapContents = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(320, 12);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 42);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(180, 12);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 42);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "حفظ البيانات";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.SaveEmployee);
            // 
            // AddEmployeeForm
            // 
            this.ClientSize = new System.Drawing.Size(500, 560);
            this.Controls.Add(this.root);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(460, 520);
            this.Name = "AddEmployeeForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "إضافة موظف جديد";
            this.root.ResumeLayout(false);
            this.root.PerformLayout();
            this.fields.ResumeLayout(false);
            this.fields.PerformLayout();
            this.rowName.ResumeLayout(false);
            this.rowName.PerformLayout();
            this.rowJob.ResumeLayout(false);
            this.rowJob.PerformLayout();
            this.rowSalary.ResumeLayout(false);
            this.rowSalary.PerformLayout();
            this.rowJoin.ResumeLayout(false);
            this.rowStatus.ResumeLayout(false);
            this.actions.ResumeLayout(false);
            this.ResumeLayout(false);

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

        private System.Windows.Forms.TableLayoutPanel rowJob;
        private System.Windows.Forms.Label lblJob;
        private System.Windows.Forms.TextBox _txtJob;

        private System.Windows.Forms.TableLayoutPanel rowSalary;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.TextBox _txtBaseSalary;

        private System.Windows.Forms.TableLayoutPanel rowJoin;
        private System.Windows.Forms.Label lblJoin;
        private System.Windows.Forms.DateTimePicker _dtpJoin;

        private System.Windows.Forms.TableLayoutPanel rowStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox _cmbStatus;
    }
}
