using System;
using System.Drawing;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Forms;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Views
{
    public partial class UsersManagementView : ThemedView
    {
        public UsersManagementView()
        {
            InitializeComponent();
            ApplyLocalTheme();
            if (IsInDesignMode) return;
            LoadData();
        }

        private void ApplyLocalTheme()
        {
            _lblTitle.Font = Theme.CreateFont(16f, FontStyle.Bold);
            _lblTitle.ForeColor = Theme.TextDark;

            _btnAdd.Font = Theme.CreateFont(10.5f, FontStyle.Bold);
            _btnAdd.BackColor = Theme.PrimaryColor;
            _btnAdd.ForeColor = Color.White;

            _btnEdit.Font = Theme.CreateFont(10.5f);
            _btnEdit.BackColor = Theme.SurfaceColor;
            _btnEdit.ForeColor = Theme.TextDark;

            _btnDelete.Font = Theme.CreateFont(10.5f);
        }

        private void LoadData()
        {
            try
            {
                var users = UserRepository.GetAllUsers();
                _gridUsers.DataSource = users;

                if (_gridUsers.Columns["PasswordHash"] is DataGridViewColumn pwdCol)
                    pwdCol.Visible = false;

                if (_gridUsers.Columns["Id"] is DataGridViewColumn idCol)
                    idCol.HeaderText = "المعرف";
                    
                if (_gridUsers.Columns["Username"] is DataGridViewColumn unCol)
                    unCol.HeaderText = "اسم المستخدم";

                if (_gridUsers.Columns["FullName"] is DataGridViewColumn fnCol)
                    fnCol.HeaderText = "الاسم الكامل";

                if (_gridUsers.Columns["Role"] is DataGridViewColumn roleCol)
                    roleCol.HeaderText = "الصلاحية";

                if (_gridUsers.Columns["CreatedAt"] is DataGridViewColumn crCol)
                    crCol.HeaderText = "تاريخ الإنشاء";
            }
            catch (Exception ex)
            {
                TechnicalLogger.LogError("Failed to load users.", ex);
                MessageBox.Show("حدث خطأ أثناء تحميل المستخدمين.");
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var entryForm = new UserEntryForm();
            if (entryForm.ShowDialog(this) == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_gridUsers.SelectedRows.Count == 0 || _gridUsers.SelectedRows[0].DataBoundItem is not User selectedUser)
            {
                MessageBox.Show("الرجاء تحديد مستخدم لتعديله.");
                return;
            }

            using var entryForm = new UserEntryForm(selectedUser);
            if (entryForm.ShowDialog(this) == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_gridUsers.SelectedRows.Count == 0 || _gridUsers.SelectedRows[0].DataBoundItem is not User selectedUser)
            {
                MessageBox.Show("الرجاء تحديد مستخدم لحذفه.");
                return;
            }

            var confirmResult = MessageBox.Show(
                $"هل أنت متأكد من رغبتك في حذف المستخدم ({selectedUser.FullName})؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    UserRepository.DeleteUser(selectedUser.Id);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
