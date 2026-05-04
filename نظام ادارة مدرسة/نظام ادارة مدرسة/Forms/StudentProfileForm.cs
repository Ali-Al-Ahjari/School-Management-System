using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Data;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class StudentProfileForm : ThemedForm
    {
        private int _studentId;
        private readonly List<StudentDocument> _documents = new();

        public StudentProfileForm()
        {
            InitializeForDisplay();

            if (IsInDesignMode)
            {
                LoadDesignTimePreview();
            }
        }

        public StudentProfileForm(int studentId)
        {
            _studentId = studentId;
            InitializeForDisplay();

            if (IsInDesignMode)
            {
                LoadDesignTimePreview();
                return;
            }

            LoadStudent();
        }

        private void InitializeForDisplay()
        {
            InitializeComponent();
            ApplyCustomTheme();
            ConfigureInputsLogic();

            if (_cmbLevel.Items.Count > 0 && _cmbLevel.SelectedIndex < 0)
            {
                _cmbLevel.SelectedIndex = 0;
            }

            RefreshClassOptions();

            if (_cmbAdmissionStatus.Items.Count > 0 && _cmbAdmissionStatus.SelectedIndex < 0)
            {
                _cmbAdmissionStatus.SelectedIndex = 0;
            }
        }

        private void LoadDesignTimePreview()
        {
            Text = "ملف الطالب - أحمد علي";
            _txtRegistrationNumber.Text = "2026-001";
            _txtName.Text = "أحمد علي";
            _cmbLevel.SelectedItem = "الثانوية";
            if (_cmbLevel.SelectedIndex < 0 && _cmbLevel.Items.Count > 0)
            {
                _cmbLevel.SelectedIndex = 0;
            }

            RefreshClassOptions();
            _cmbClass.SelectedItem = "الأول";
            if (_cmbClass.SelectedIndex < 0 && _cmbClass.Items.Count > 0)
            {
                _cmbClass.SelectedIndex = 0;
            }

            _txtGuardian.Text = "علي محمد";
            _txtPhone.Text = "777000111";
            _dtpEnrollmentDate.Value = new DateTime(2026, 9, 1);
            _cmbAdmissionStatus.SelectedItem = "مقبول";
            if (_cmbAdmissionStatus.SelectedIndex < 0 && _cmbAdmissionStatus.Items.Count > 0)
            {
                _cmbAdmissionStatus.SelectedIndex = 0;
            }

            _txtNotes.Text = "ملف تجريبي لعرض التصميم فقط.";
            _lstDocuments.Items.Clear();
            _lstDocuments.Items.Add("شهادة الميلاد - birth-certificate.pdf - 2026-09-01");
            _lstDocuments.Items.Add("البطاقة الصحية - health-card.pdf - 2026-09-02");
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;
            lblTitle.ForeColor = Theme.TextDark;
            fieldsScrollHost.BackColor = Theme.BackgroundColor;

            lblRegistrationNumber.ForeColor = Theme.TextLight;
            lblName.ForeColor = Theme.TextLight;
            lblLevel.ForeColor = Theme.TextLight;
            lblClass.ForeColor = Theme.TextLight;
            lblGuardian.ForeColor = Theme.TextLight;
            lblPhone.ForeColor = Theme.TextLight;
            lblEnrollmentDate.ForeColor = Theme.TextLight;
            lblAdmissionStatus.ForeColor = Theme.TextLight;
            lblNotes.ForeColor = Theme.TextLight;
            lblDocuments.ForeColor = Theme.TextLight;

            btnClose.ForeColor = Theme.TextDark;
            btnDeleteDoc.ForeColor = Theme.TextDark;
            btnOpenDoc.ForeColor = Theme.TextDark;

            _txtRegistrationNumber.BackColor = Color.FromArgb(241, 245, 249);
        }

        private void ConfigureInputsLogic()
        {
            _cmbLevel.SelectedIndexChanged += (s, e) => RefreshClassOptions();
            _dtpEnrollmentDate.Value = DateTime.Today;
        }

        private void LoadStudent()
        {
            Student? student = AppServices.Repository.GetStudentById(_studentId);
            if (student == null)
            {
                MessageBox.Show("تعذر تحميل بيانات الطالب.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            Text = $"ملف الطالب - {student.FullName}";
            _txtRegistrationNumber.Text = student.RegistrationNumber;
            _txtName.Text = student.FullName;

            _cmbLevel.SelectedItem = student.Level;
            if (_cmbLevel.SelectedIndex < 0 && _cmbLevel.Items.Count > 0)
            {
                _cmbLevel.SelectedIndex = 0;
            }

            RefreshClassOptions();

            _cmbClass.SelectedItem = student.ClassName;
            if (_cmbClass.SelectedIndex < 0 && _cmbClass.Items.Count > 0)
            {
                _cmbClass.SelectedIndex = 0;
            }

            _txtGuardian.Text = student.Guardian;
            _txtPhone.Text = student.Phone;
            _dtpEnrollmentDate.Value = student.EnrollmentDate == default ? DateTime.Today : student.EnrollmentDate;

            _cmbAdmissionStatus.SelectedItem = student.AdmissionStatus;
            if (_cmbAdmissionStatus.SelectedIndex < 0 && _cmbAdmissionStatus.Items.Count > 0)
            {
                _cmbAdmissionStatus.SelectedIndex = 0;
            }

            _txtNotes.Text = student.Notes;
            LoadDocuments();
        }

        private void LoadDocuments()
        {
            _documents.Clear();
            _documents.AddRange(AppServices.Repository.GetStudentDocuments(_studentId));

            _lstDocuments.Items.Clear();
            foreach (StudentDocument document in _documents)
            {
                string fileName = Path.GetFileName(document.FilePath);
                _lstDocuments.Items.Add($"{document.DocumentTitle} - {fileName} - {document.AddedAt:yyyy-MM-dd}");
            }
        }

        private void RefreshClassOptions()
        {
            _cmbClass.Items.Clear();
            string[] classOptions = GetClassesForLevel(_cmbLevel.Text);
            _cmbClass.Items.AddRange(classOptions);
            if (_cmbClass.Items.Count > 0 && _cmbClass.SelectedIndex < 0)
            {
                _cmbClass.SelectedIndex = 0;
            }
        }

        private void btnAttachDoc_Click(object sender, EventArgs e)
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
                AppServices.Repository.AddStudentDocument(new NewStudentDocumentInput(
                    _studentId,
                    Path.GetFileNameWithoutExtension(filePath),
                    filePath));
            }

            LoadDocuments();
        }

        private void btnOpenDoc_Click(object sender, EventArgs e)
        {
            StudentDocument? document = GetSelectedDocument();
            if (document == null)
            {
                return;
            }

            if (!File.Exists(document.FilePath))
            {
                MessageBox.Show("الوثيقة غير موجودة في المسار المحدد.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = document.FilePath,
                    UseShellExecute = true
                });
            }
            catch
            {
                MessageBox.Show("تعذر فتح الوثيقة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteDoc_Click(object sender, EventArgs e)
        {
            StudentDocument? document = GetSelectedDocument();
            if (document == null)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل تريد حذف الوثيقة المحددة من ملف الطالب؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            AppServices.Repository.DeleteStudentDocument(document.Id);
            LoadDocuments();
        }

        private StudentDocument? GetSelectedDocument()
        {
            int selectedIndex = _lstDocuments.SelectedIndex;
            if (selectedIndex < 0 || selectedIndex >= _documents.Count)
            {
                return null;
            }

            return _documents[selectedIndex];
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

            bool updated = AppServices.Repository.UpdateStudent(new UpdateStudentInput(
                _studentId,
                _txtName.Text,
                _cmbLevel.Text,
                _cmbClass.Text,
                _txtGuardian.Text,
                _txtPhone.Text,
                _cmbAdmissionStatus.Text,
                _dtpEnrollmentDate.Value.Date,
                _txtNotes.Text));

            if (!updated)
            {
                MessageBox.Show("تعذر حفظ التعديلات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("تم حفظ التعديلات بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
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
 * شاشة الملف الشخصي للطالب، تعرض معلوماته الأكاديمية والشخصية والمالية في مكان واحد.
 * ==========================================================
 */

