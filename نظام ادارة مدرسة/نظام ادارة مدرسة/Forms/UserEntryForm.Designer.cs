namespace نظام_ادارة_مدرسة.Forms
{
    partial class UserEntryForm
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
            _txtFullName = new System.Windows.Forms.TextBox();
            _txtUsername = new System.Windows.Forms.TextBox();
            _txtPassword = new System.Windows.Forms.TextBox();
            _cmbRole = new System.Windows.Forms.ComboBox();
            _btnSave = new System.Windows.Forms.Button();
            _btnCancel = new System.Windows.Forms.Button();
            _lblError = new System.Windows.Forms.Label();
            lblFullName = new System.Windows.Forms.Label();
            lblUsername = new System.Windows.Forms.Label();
            lblPassword = new System.Windows.Forms.Label();
            lblRole = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new System.Drawing.Point(30, 30);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new System.Drawing.Size(91, 24);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "الاسم الكامل:";
            // 
            // _txtFullName
            // 
            _txtFullName.Location = new System.Drawing.Point(30, 55);
            _txtFullName.Name = "_txtFullName";
            _txtFullName.Size = new System.Drawing.Size(340, 30);
            _txtFullName.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new System.Drawing.Point(30, 100);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(107, 24);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "اسم المستخدم:";
            // 
            // _txtUsername
            // 
            _txtUsername.Location = new System.Drawing.Point(30, 125);
            _txtUsername.Name = "_txtUsername";
            _txtUsername.RightToLeft = System.Windows.Forms.RightToLeft.No;
            _txtUsername.Size = new System.Drawing.Size(340, 30);
            _txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(30, 170);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(89, 24);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "كلمة المرور:";
            // 
            // _txtPassword
            // 
            _txtPassword.Location = new System.Drawing.Point(30, 195);
            _txtPassword.Name = "_txtPassword";
            _txtPassword.PasswordChar = '●';
            _txtPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            _txtPassword.Size = new System.Drawing.Size(340, 30);
            _txtPassword.TabIndex = 5;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new System.Drawing.Point(30, 240);
            lblRole.Name = "lblRole";
            lblRole.Size = new System.Drawing.Size(124, 24);
            lblRole.TabIndex = 6;
            lblRole.Text = "الصلاحية (الدور):";
            // 
            // _cmbRole
            // 
            _cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            _cmbRole.Items.AddRange(new object[] { "Admin", "Students", "Academic", "HR", "Finance" });
            _cmbRole.Location = new System.Drawing.Point(30, 265);
            _cmbRole.Name = "_cmbRole";
            _cmbRole.Size = new System.Drawing.Size(340, 32);
            _cmbRole.TabIndex = 7;
            // 
            // _lblError
            // 
            _lblError.ForeColor = System.Drawing.Color.Red;
            _lblError.Location = new System.Drawing.Point(30, 312);
            _lblError.Name = "_lblError";
            _lblError.Size = new System.Drawing.Size(340, 40);
            _lblError.TabIndex = 8;
            // 
            // _btnSave
            // 
            _btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            _btnSave.FlatAppearance.BorderSize = 0;
            _btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            _btnSave.Location = new System.Drawing.Point(30, 362);
            _btnSave.Name = "_btnSave";
            _btnSave.Size = new System.Drawing.Size(160, 40);
            _btnSave.TabIndex = 9;
            _btnSave.Text = "حفظ";
            _btnSave.Click += BtnSave_Click;
            // 
            // _btnCancel
            // 
            _btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            _btnCancel.FlatAppearance.BorderSize = 0;
            _btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            _btnCancel.Location = new System.Drawing.Point(210, 362);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new System.Drawing.Size(160, 40);
            _btnCancel.TabIndex = 10;
            _btnCancel.Text = "إلغاء";
            _btnCancel.Click += BtnCancel_Click;
            // 
            // UserEntryForm
            // 
            ClientSize = new System.Drawing.Size(400, 480);
            Controls.Add(_btnCancel);
            Controls.Add(_btnSave);
            Controls.Add(_lblError);
            Controls.Add(_cmbRole);
            Controls.Add(lblRole);
            Controls.Add(_txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(_txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(_txtFullName);
            Controls.Add(lblFullName);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserEntryForm";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox _txtFullName;
        private System.Windows.Forms.TextBox _txtUsername;
        private System.Windows.Forms.TextBox _txtPassword;
        private System.Windows.Forms.ComboBox _cmbRole;
        private System.Windows.Forms.Button _btnSave;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Label _lblError;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblRole;
    }
}
