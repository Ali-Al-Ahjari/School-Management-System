using System;
using System.Drawing;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class UserEntryForm : ThemedForm
    {
        public User? EditingUser { get; private set; }

        public UserEntryForm(User? editingUser = null)
        {
            EditingUser = editingUser;
            InitializeComponent();
            ApplyTheme();
            
            if (!this.DesignMode)
            {
                PopulateData();
            }
            
            this.Text = EditingUser == null ? "إضافة مستخدم جديد" : "تعديل بيانات المستخدم";
            lblPassword.Text = EditingUser == null ? "كلمة المرور:" : "كلمة المرور الجديدة (اتركه فارغاً لعدم التغيير):";
        }



        private void ApplyTheme()
        {
            this.BackColor = Theme.SurfaceColor;
            
            Font mainFont = Theme.CreateFont(11f);
            
            foreach (Control c in this.Controls)
            {
                if (c is Label lbl && lbl != _lblError)
                {
                    lbl.Font = Theme.CreateFont(10f);
                    lbl.ForeColor = Theme.TextDark;
                }
                else if (c is TextBox txt)
                {
                    txt.Font = mainFont;
                    txt.BackColor = Theme.BackgroundColor;
                    txt.ForeColor = Theme.TextDark;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Font = mainFont;
                    cmb.BackColor = Theme.BackgroundColor;
                    cmb.ForeColor = Theme.TextDark;
                }
            }

            _lblError.Font = Theme.CreateFont(9f);

            _btnSave.Font = Theme.CreateFont(11f, FontStyle.Bold);
            _btnSave.BackColor = Theme.PrimaryColor;
            _btnSave.ForeColor = Color.White;

            _btnCancel.Font = Theme.CreateFont(11f, FontStyle.Bold);
            _btnCancel.BackColor = Theme.BackgroundColor;
            _btnCancel.ForeColor = Theme.TextDark;
        }

        private void PopulateData()
        {
            if (EditingUser != null)
            {
                _txtFullName.Text = EditingUser.FullName;
                _txtUsername.Text = EditingUser.Username;
                _cmbRole.SelectedItem = EditingUser.Role;
            }
            else
            {
                _cmbRole.SelectedIndex = 0;
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            _lblError.Text = string.Empty;

            string fullName = _txtFullName.Text.Trim();
            string username = _txtUsername.Text.Trim();
            string password = _txtPassword.Text; // don't trim password
            string role = _cmbRole.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(role))
            {
                _lblError.Text = "الرجاء تعبئة جميع الحقول المطلوبة.";
                return;
            }

            if (EditingUser == null && string.IsNullOrEmpty(password))
            {
                _lblError.Text = "الرجاء إدخال كلمة المرور للمستخدم الجديد.";
                return;
            }

            var input = new NewUserInput(username, password, fullName, role);

            try
            {
                if (EditingUser == null)
                {
                    UserRepository.AddUser(input);
                }
                else
                {
                    bool updatePassword = !string.IsNullOrEmpty(password);
                    UserRepository.UpdateUser(EditingUser.Id, input, updatePassword);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                _lblError.Text = ex.Message;
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; 
            this.Close();
        }
    }
}
