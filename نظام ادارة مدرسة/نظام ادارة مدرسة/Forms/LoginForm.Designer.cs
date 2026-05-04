namespace نظام_ادارة_مدرسة.Forms
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            _txtUsername = new TextBox();
            _txtPassword = new TextBox();
            _btnLogin = new Button();
            _lblError = new Label();
            _lblTitle = new Label();
            _leftPanel = new Panel();
            _btnSecondary = new Button();
            _lblWelcome = new Label();
            _lblSystemName = new Label();
            _picLogo = new PictureBox();
            _rightPanel = new Panel();
            _chkShowPassword = new CheckBox();
            lblPass = new Label();
            lblUser = new Label();
            _btnClose = new Button();
            _leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_picLogo).BeginInit();
            _rightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // _txtUsername
            // 
            _txtUsername.BorderStyle = BorderStyle.FixedSingle;
            _txtUsername.Font = new Font("Segoe UI", 14F);
            _txtUsername.ForeColor = Color.FromArgb(17, 24, 39);
            _txtUsername.Location = new Point(50, 150);
            _txtUsername.Name = "_txtUsername";
            _txtUsername.RightToLeft = RightToLeft.No;
            _txtUsername.Size = new Size(350, 32);
            _txtUsername.TabIndex = 3;
            // 
            // _txtPassword
            // 
            _txtPassword.BorderStyle = BorderStyle.FixedSingle;
            _txtPassword.Font = new Font("Segoe UI", 14F);
            _txtPassword.ForeColor = Color.FromArgb(17, 24, 39);
            _txtPassword.Location = new Point(50, 230);
            _txtPassword.Name = "_txtPassword";
            _txtPassword.PasswordChar = '●';
            _txtPassword.RightToLeft = RightToLeft.No;
            _txtPassword.Size = new Size(350, 32);
            _txtPassword.TabIndex = 5;
            _txtPassword.KeyDown += TxtPassword_KeyDown;
            // 
            // _btnLogin
            // 
            _btnLogin.BackColor = Color.FromArgb(79, 70, 229);
            _btnLogin.Cursor = Cursors.Hand;
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(53, 44, 203);
            _btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 56, 215);
            _btnLogin.FlatStyle = FlatStyle.Flat;
            _btnLogin.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold);
            _btnLogin.ForeColor = Color.White;
            _btnLogin.Image = (Image)resources.GetObject("_btnLogin.Image");
            _btnLogin.ImageAlign = ContentAlignment.MiddleLeft;
            _btnLogin.Location = new Point(50, 340);
            _btnLogin.Name = "_btnLogin";
            _btnLogin.Padding = new Padding(12, 0, 12, 0);
            _btnLogin.Size = new Size(150, 45);
            _btnLogin.TabIndex = 7;
            _btnLogin.Text = "دخول";
            _btnLogin.TextImageRelation = TextImageRelation.ImageBeforeText;
            _btnLogin.UseVisualStyleBackColor = false;
            _btnLogin.Click += BtnLogin_Click;
            // 
            // _lblError
            // 
            _lblError.ForeColor = Color.Red;
            _lblError.Location = new Point(50, 395);
            _lblError.Name = "_lblError";
            _lblError.RightToLeft = RightToLeft.No;
            _lblError.Size = new Size(350, 25);
            _lblError.TabIndex = 8;
            _lblError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblTitle
            // 
            _lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            _lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            _lblTitle.Location = new Point(50, 50);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.RightToLeft = RightToLeft.No;
            _lblTitle.Size = new Size(350, 40);
            _lblTitle.TabIndex = 1;
            _lblTitle.Text = "تسجيل الدخول";
            _lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            _lblTitle.MouseDown += LoginForm_MouseDown;
            // 
            // _leftPanel
            // 
            _leftPanel.BackColor = Color.FromArgb(79, 70, 229);
            _leftPanel.Controls.Add(_btnSecondary);
            _leftPanel.Controls.Add(_lblWelcome);
            _leftPanel.Controls.Add(_lblSystemName);
            _leftPanel.Controls.Add(_picLogo);
            _leftPanel.Dock = DockStyle.Left;
            _leftPanel.Location = new Point(0, 0);
            _leftPanel.Name = "_leftPanel";
            _leftPanel.Size = new Size(300, 450);
            _leftPanel.TabIndex = 0;
            _leftPanel.MouseDown += LoginForm_MouseDown;
            // 
            // _btnSecondary
            // 
            _btnSecondary.BackColor = Color.FromArgb(79, 70, 229);
            _btnSecondary.Cursor = Cursors.Hand;
            _btnSecondary.FlatAppearance.BorderColor = Color.White;
            _btnSecondary.FlatAppearance.BorderSize = 0;
            _btnSecondary.FlatAppearance.MouseDownBackColor = Color.FromArgb(53, 44, 203);
            _btnSecondary.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 56, 215);
            _btnSecondary.FlatStyle = FlatStyle.Flat;
            _btnSecondary.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold);
            _btnSecondary.ForeColor = Color.White;
            _btnSecondary.Image = (Image)resources.GetObject("_btnSecondary.Image");
            _btnSecondary.ImageAlign = ContentAlignment.MiddleLeft;
            _btnSecondary.Location = new Point(72, 340);
            _btnSecondary.Name = "_btnSecondary";
            _btnSecondary.Padding = new Padding(12, 0, 12, 0);
            _btnSecondary.Size = new Size(200, 45);
            _btnSecondary.TabIndex = 3;
            _btnSecondary.Text = "إنشاء حساب";
            _btnSecondary.TextImageRelation = TextImageRelation.ImageBeforeText;
            _btnSecondary.UseVisualStyleBackColor = false;
            _btnSecondary.Click += BtnSecondary_Click;
            // 
            // _lblWelcome
            // 
            _lblWelcome.Font = new Font("Segoe UI Variable Display", 10.5F);
            _lblWelcome.ForeColor = Color.White;
            _lblWelcome.Location = new Point(20, 300);
            _lblWelcome.Name = "_lblWelcome";
            _lblWelcome.Size = new Size(260, 30);
            _lblWelcome.TabIndex = 2;
            _lblWelcome.Text = "تسجيل حساب جديد";
            _lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _lblSystemName
            // 
            _lblSystemName.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            _lblSystemName.ForeColor = Color.White;
            _lblSystemName.Location = new Point(20, 200);
            _lblSystemName.Name = "_lblSystemName";
            _lblSystemName.Size = new Size(260, 40);
            _lblSystemName.TabIndex = 1;
            _lblSystemName.Text = "نظام إدارة مدرسة";
            _lblSystemName.TextAlign = ContentAlignment.MiddleCenter;
            _lblSystemName.MouseDown += LoginForm_MouseDown;
            // 
            // _picLogo
            // 
            _picLogo.Location = new Point(90, 60);
            _picLogo.Name = "_picLogo";
            _picLogo.Size = new Size(120, 120);
            _picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            _picLogo.TabIndex = 0;
            _picLogo.TabStop = false;
            _picLogo.Paint += PicLogo_Paint;
            _picLogo.MouseDown += LoginForm_MouseDown;
            // 
            // _rightPanel
            // 
            _rightPanel.BackColor = Color.White;
            _rightPanel.Controls.Add(_lblError);
            _rightPanel.Controls.Add(_btnLogin);
            _rightPanel.Controls.Add(_chkShowPassword);
            _rightPanel.Controls.Add(_txtPassword);
            _rightPanel.Controls.Add(lblPass);
            _rightPanel.Controls.Add(_txtUsername);
            _rightPanel.Controls.Add(lblUser);
            _rightPanel.Controls.Add(_lblTitle);
            _rightPanel.Controls.Add(_btnClose);
            _rightPanel.Dock = DockStyle.Fill;
            _rightPanel.Location = new Point(300, 0);
            _rightPanel.Name = "_rightPanel";
            _rightPanel.Size = new Size(450, 450);
            _rightPanel.TabIndex = 1;
            _rightPanel.MouseDown += LoginForm_MouseDown;
            // 
            // _chkShowPassword
            // 
            _chkShowPassword.Font = new Font("Segoe UI", 10F);
            _chkShowPassword.Location = new Point(50, 275);
            _chkShowPassword.Name = "_chkShowPassword";
            _chkShowPassword.RightToLeft = RightToLeft.Yes;
            _chkShowPassword.Size = new Size(350, 25);
            _chkShowPassword.TabIndex = 6;
            _chkShowPassword.Text = "إظهار كلمة المرور";
            _chkShowPassword.UseVisualStyleBackColor = true;
            _chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;
            // 
            // lblPass
            // 
            lblPass.Font = new Font("Segoe UI", 11F);
            lblPass.ForeColor = Color.FromArgb(17, 24, 39);
            lblPass.Location = new Point(50, 200);
            lblPass.Name = "lblPass";
            lblPass.RightToLeft = RightToLeft.No;
            lblPass.Size = new Size(350, 25);
            lblPass.TabIndex = 4;
            lblPass.Text = "كلمة المرور:";
            // 
            // lblUser
            // 
            lblUser.Font = new Font("Segoe UI", 11F);
            lblUser.ForeColor = Color.FromArgb(17, 24, 39);
            lblUser.Location = new Point(50, 120);
            lblUser.Name = "lblUser";
            lblUser.RightToLeft = RightToLeft.No;
            lblUser.Size = new Size(350, 25);
            lblUser.TabIndex = 2;
            lblUser.Text = "اسم المستخدم:";
            // 
            // _btnClose
            // 
            _btnClose.Cursor = Cursors.Hand;
            _btnClose.FlatAppearance.BorderSize = 0;
            _btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 229, 229);
            _btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 241, 241);
            _btnClose.FlatStyle = FlatStyle.Flat;
            _btnClose.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            _btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            _btnClose.Location = new Point(386, 2);
            _btnClose.Name = "_btnClose";
            _btnClose.Padding = new Padding(12, 0, 12, 0);
            _btnClose.Size = new Size(62, 44);
            _btnClose.TabIndex = 0;
            _btnClose.Text = "x";
            _btnClose.TextImageRelation = TextImageRelation.ImageAboveText;
            _btnClose.UseVisualStyleBackColor = false;
            _btnClose.Click += BtnClose_Click;
            // 
            // LoginForm
            // 
            ClientSize = new Size(750, 450);
            Controls.Add(_rightPanel);
            Controls.Add(_leftPanel);
            Font = new Font("Segoe UI Variable Display", 10.5F);
            ForeColor = Color.FromArgb(17, 24, 39);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول - نظام إدارة المدرسة";
            MouseDown += LoginForm_MouseDown;
            _leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_picLogo).EndInit();
            _rightPanel.ResumeLayout(false);
            _rightPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TextBox _txtUsername;
        private System.Windows.Forms.TextBox _txtPassword;
        private System.Windows.Forms.Button _btnLogin;
        private System.Windows.Forms.Label _lblError;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Panel _leftPanel;
        private System.Windows.Forms.Panel _rightPanel;
        private System.Windows.Forms.Button _btnClose;
        private System.Windows.Forms.CheckBox _chkShowPassword;
        private System.Windows.Forms.PictureBox _picLogo;
        private System.Windows.Forms.Label _lblSystemName;
        private System.Windows.Forms.Label _lblWelcome;
        private System.Windows.Forms.Button _btnSecondary;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;
    }
}
