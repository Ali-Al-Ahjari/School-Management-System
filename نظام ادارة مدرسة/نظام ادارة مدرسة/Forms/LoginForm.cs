using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class LoginForm : ThemedForm
    {

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public LoginForm()
        {
            InitializeComponent();
            ApplyTheme();
        }



        private void PicLogo_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(Color.White))
            {
                e.Graphics.FillEllipse(brush, 10, 10, 100, 100);
            }
            using (var iconBrush = new SolidBrush(Theme.PrimaryColor))
            {
                // Simple user icon layout
                e.Graphics.FillEllipse(iconBrush, 45, 30, 30, 30);
                e.Graphics.FillPie(iconBrush, 30, 65, 60, 60, 180, 180);
            }
        }

        private void LoginForm_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.SurfaceColor;
            
            this._leftPanel.BackColor = Theme.PrimaryColor;
            this._rightPanel.BackColor = Theme.SurfaceColor;
            
            // Left panel text
            this._lblSystemName.Font = Theme.CreateFont(16f, FontStyle.Bold);
            this._lblSystemName.ForeColor = Color.White;
            
            this._lblWelcome.Font = Theme.CreateFont(10f);
            this._lblWelcome.ForeColor = Color.White;

            this._btnSecondary.Font = Theme.CreateFont(12f, FontStyle.Bold);
            this._btnSecondary.ForeColor = Color.White;
            this._btnSecondary.BackColor = Theme.PrimaryColor;
            this._btnSecondary.FlatAppearance.BorderColor = Color.White;
            this._btnSecondary.FlatAppearance.BorderSize = 1;

            // Right panel text
            this._btnClose.Font = Theme.CreateFont(12f, FontStyle.Bold);
            this._btnClose.ForeColor = Theme.TextLight;
            this._btnClose.BackColor = Theme.SurfaceColor;

            this._lblTitle.Font = Theme.CreateFont(20f, FontStyle.Bold);
            this._lblTitle.ForeColor = Theme.TextDark;

            foreach (Control c in this._rightPanel.Controls)
            {
                if (c is Label lbl && lbl != _lblTitle && lbl != _lblError)
                {
                    lbl.Font = Theme.CreateFont(11f);
                    lbl.ForeColor = Theme.TextDark;
                }
            }

            this._chkShowPassword.Font = Theme.CreateFont(10f);
            this._chkShowPassword.ForeColor = Theme.TextLight;

            this._txtUsername.Font = Theme.CreateFont(14f);
            this._txtUsername.BackColor = Theme.BackgroundColor;
            this._txtUsername.ForeColor = Theme.TextDark;
            this._txtUsername.BorderStyle = BorderStyle.FixedSingle;

            this._txtPassword.Font = Theme.CreateFont(14f);
            this._txtPassword.BackColor = Theme.BackgroundColor;
            this._txtPassword.ForeColor = Theme.TextDark;
            this._txtPassword.BorderStyle = BorderStyle.FixedSingle;

            this._lblError.Font = Theme.CreateFont(10f);

            this._btnLogin.Font = Theme.CreateFont(12f, FontStyle.Bold);
            this._btnLogin.BackColor = Theme.PrimaryColor;
            this._btnLogin.ForeColor = Color.White;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            this._lblError.Text = string.Empty;

            string username = this._txtUsername.Text.Trim();
            string password = this._txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                this._lblError.Text = "الرجاء إدخال اسم المستخدم وكلمة المرور.";
                return;
            }

            try
            {
                bool success = AuthService.Login(username, password);
                if (success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    this._lblError.Text = "اسم المستخدم أو كلمة المرور غير صحيحة.";
                }
            }
            catch (Exception ex)
            {
                TechnicalLogger.LogError("Login error", ex);
                this._lblError.Text = "حدث خطأ أثناء محاولة تسجيل الدخول.";
            }
        }

        private void BtnSecondary_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("يرجى التواصل مع مدير النظام لإنشاء حساب.", "معلومة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void TxtPassword_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
                BtnLogin_Click(sender, e);
        }

        private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            this._txtPassword.PasswordChar = this._chkShowPassword.Checked ? '\0' : '●';
        }
    }
}
