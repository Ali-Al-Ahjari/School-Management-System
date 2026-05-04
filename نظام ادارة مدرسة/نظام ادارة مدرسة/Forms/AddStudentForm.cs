using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class AddStudentForm : ThemedForm
    {
        private readonly List<(string Title, string Path)> _documents = new();

        public AddStudentForm()
        {
            InitializeComponent();
            ApplyCustomTheme();

            if (IsInDesignMode)
            {
                return;
            }

            ConfigureInputsLogic();
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;

            lblName.ForeColor = Theme.TextLight;
            lblLevel.ForeColor = Theme.TextLight;
            lblClass.ForeColor = Theme.TextLight;
            lblGuardian.ForeColor = Theme.TextLight;
            lblPhone.ForeColor = Theme.TextLight;
            lblEnrollmentDate.ForeColor = Theme.TextLight;
            lblAdmissionStatus.ForeColor = Theme.TextLight;
            lblNotes.ForeColor = Theme.TextLight;
            lblDocuments.ForeColor = Theme.TextLight;

            btnCancel.ForeColor = Theme.TextDark;
            btnRemoveDoc.ForeColor = Theme.TextDark;
        }

        private void ConfigureInputsLogic()
        {
            _cmbLevel.SelectedIndexChanged += (s, e) => RefreshClassOptions();
            _dtpEnrollmentDate.Value = DateTime.Today;
            _cmbLevel.SelectedIndex = 0;
            _cmbAdmissionStatus.SelectedIndex = 0;

            RefreshClassOptions();
        }

        private void RefreshClassOptions()
        {
            _cmbClass.Items.Clear();
            string[] classOptions = GetClassesForLevel(_cmbLevel.Text);
            _cmbClass.Items.AddRange(classOptions);
            if (_cmbClass.Items.Count > 0)
            {
                _cmbClass.SelectedIndex = 0;
            }
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Multiselect = true,
                Title = "اختيار وثائق الطالب",
                Filter = "كل الملفات|*.*|ملفات PDF|*.pdf|صور|*.jpg;*.jpeg;*.png"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            foreach (string filePath in dialog.FileNames)
            {
                bool exists = _documents.Any(document => string.Equals(document.Path, filePath, StringComparison.OrdinalIgnoreCase));
                if (exists) continue;

                _documents.Add((Path.GetFileNameWithoutExtension(filePath), filePath));
            }

            RefreshDocuments();
        }

        private void btnRemoveDoc_Click(object sender, EventArgs e)
        {
            int selectedIndex = _lstDocuments.SelectedIndex;
            if (selectedIndex < 0 || selectedIndex >= _documents.Count)
            {
                return;
            }

            _documents.RemoveAt(selectedIndex);
            RefreshDocuments();
        }

        private void RefreshDocuments()
        {
            _lstDocuments.Items.Clear();
            foreach ((string title, string path) in _documents)
            {
                _lstDocuments.Items.Add($"{title} - {Path.GetFileName(path)}");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم الطالب.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtGuardian.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم ولي الأمر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtPhone.Text))
            {
                MessageBox.Show("الرجاء إدخال رقم الجوال.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int studentId = AppServices.Repository.AddStudent(new NewStudentInput(
                    _txtName.Text,
                    _cmbLevel.Text,
                    _cmbClass.Text,
                    _txtGuardian.Text,
                    _txtPhone.Text,
                    _cmbAdmissionStatus.Text,
                    _dtpEnrollmentDate.Value.Date,
                    _txtNotes.Text));

                foreach ((string title, string path) in _documents)
                {
                    AppServices.Repository.AddStudentDocument(new NewStudentDocumentInput(studentId, title, path));
                }

                MessageBox.Show("تم تسجيل الطالب وحفظ ملفه بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حفظ بيانات الطالب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private static string[] GetClassesForLevel(string level)
        {
            if (string.Equals(level, "الابتدائية", StringComparison.Ordinal))
            {
                return new[] { "الأول", "الثاني", "الثالث", "الرابع", "الخامس", "السادس" };
            }
            return new[] { "الأول", "الثاني", "الثالث" };
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * هذا الملف (AddStudentForm) يُشغّل النافذة المخصصة لتسجيل طالب جديد.
 * تتيح الواجهة إدخال البيانات الأساسية للطالب (الاسم، المستوى، الصف، ولي الأمر، الخ)
 * بالإضافة إلى القدرة على إرفاق ملفات أو مستندات (مثل شهادة الميلاد). 
 * بمجرد النقر على حفظ، يتم إرسال البيانات إلى قاعدة البيانات باستخدام Repository.
 * ==========================================================
 */

