using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace نظام_ادارة_مدرسة.Forms
{
    public partial class NotificationsForm : ThemedForm
    {
        private NotificationService? _notificationService;

        public NotificationsForm()
        {
            _notificationService = IsInDesignMode ? null : AppServices.NotificationService;
            InitializeForDisplay();

            if (IsInDesignMode)
            {
                LoadDesignTimePreview();
                return;
            }

            LoadNotifications();
        }

        public NotificationsForm(NotificationService notificationService)
        {
            _notificationService = notificationService;
            InitializeForDisplay();

            if (IsInDesignMode)
            {
                LoadDesignTimePreview();
                return;
            }

            LoadNotifications();
        }

        private void InitializeForDisplay()
        {
            InitializeComponent();
            ApplyCustomTheme();
            ConfigureGridLogic();
        }

        private void ApplyCustomTheme()
        {
            this.BackColor = Theme.BackgroundColor;

            topBar.BackColor = Color.White;
            _summaryLabel.ForeColor = Theme.TextDark;
            _summaryLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            contentPanel.BackColor = Color.White;

            _emptyStateLabel.ForeColor = Theme.TextLight;
            _emptyStateLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        }

        private void ConfigureGridLogic()
        {
            DataGridViewColumn? messageColumn = _grid.Columns["Message"];
            DataGridViewColumn? titleColumn = _grid.Columns["Title"];
            DataGridViewColumn? moduleColumn = _grid.Columns["Module"];
            DataGridViewColumn? levelColumn = _grid.Columns["Level"];
            DataGridViewColumn? readStatusColumn = _grid.Columns["ReadStatus"];
            DataGridViewColumn? referenceDateColumn = _grid.Columns["ReferenceDate"];

            if (messageColumn != null) messageColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            if (messageColumn != null) messageColumn.FillWeight = 210;
            if (titleColumn != null) titleColumn.FillWeight = 110;
            if (moduleColumn != null) moduleColumn.FillWeight = 80;
            if (levelColumn != null) levelColumn.FillWeight = 75;
            if (readStatusColumn != null) readStatusColumn.FillWeight = 70;
            if (referenceDateColumn != null) referenceDateColumn.FillWeight = 80;

            _grid.CellFormatting -= Grid_CellFormatting;
            _grid.CellFormatting += Grid_CellFormatting;
        }

        private void LoadNotifications()
        {
            if (_notificationService == null)
            {
                return;
            }

            var notifications = _notificationService.GetNotifications(DateTime.Today);
            int unreadCount = notifications.Count(x => !x.IsRead);

            _grid.Rows.Clear();
            foreach (AppNotification notification in notifications)
            {
                int rowIndex = _grid.Rows.Add(
                    GetLevelText(notification.Level),
                    notification.Module,
                    notification.IsRead ? "مقروء" : "غير مقروء",
                    notification.Title,
                    notification.Message,
                    notification.ReferenceDate.ToString("yyyy-MM-dd"));

                if (notification.IsRead)
                {
                    DataGridViewRow row = _grid.Rows[rowIndex];
                    row.DefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
                    row.DefaultCellStyle.ForeColor = Theme.TextLight;
                }

                _grid.Rows[rowIndex].Tag = notification;
            }

            _summaryLabel.Text = notifications.Count == 0
                ? "لا توجد إشعارات حالياً"
                : $"الإجمالي: {notifications.Count} | غير المقروء: {unreadCount}";

            _emptyStateLabel.Visible = notifications.Count == 0;
            _grid.Visible = notifications.Count > 0;
        }

        private void LoadDesignTimePreview()
        {
            _grid.Rows.Clear();
            _grid.Rows.Add("عالي", "شؤون الطلاب", "غير مقروء", "قسط متأخر", "يوجد قسط متأخر على الطالب أحمد علي", "2026-03-22");
            _grid.Rows.Add("متوسط", "الموارد البشرية", "مقروء", "إجازة موظف", "تم اعتماد إجازة الموظفة سمر علي", "2026-03-21");
            _grid.Rows.Add("عادي", "الإدارة الأكاديمية", "مقروء", "اختبار جديد", "تمت إضافة اختبار نهائي لمادة الرياضيات", "2026-03-20");
            _summaryLabel.Text = "الإجمالي: 3 | غير المقروء: 1";
            _emptyStateLabel.Visible = false;
            _grid.Visible = true;
            _grid.ClearSelection();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void btnMarkAllRead_Click(object sender, EventArgs e)
        {
            if (_notificationService == null)
            {
                return;
            }

            _notificationService.MarkAllAsRead(DateTime.Today);
            LoadNotifications();
        }

        private void btnMarkSelectedRead_Click(object sender, EventArgs e)
        {
            if (_notificationService == null)
            {
                return;
            }

            var selectedKeys = _grid.SelectedRows
                .OfType<DataGridViewRow>()
                .Select(x => x.Tag)
                .OfType<AppNotification>()
                .Select(x => x.Key)
                .Distinct(StringComparer.Ordinal)
                .ToList();

            if (selectedKeys.Count == 0)
            {
                MessageBox.Show("حدد إشعارًا واحدًا على الأقل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _notificationService.MarkAsRead(selectedKeys);
            LoadNotifications();
        }

        private static string GetLevelText(NotificationLevel level)
        {
            return level switch
            {
                NotificationLevel.Critical => "عالي",
                NotificationLevel.Warning => "متوسط",
                _ => "عادي"
            };
        }

        private static void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Level")
            {
                return;
            }

            string level = e.Value?.ToString() ?? string.Empty;
            if (level == "عالي")
            {
                e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                e.CellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202);
                e.CellStyle.SelectionForeColor = Color.FromArgb(127, 29, 29);
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                return;
            }

            if (level == "متوسط")
            {
                e.CellStyle.BackColor = Color.FromArgb(254, 249, 195);
                e.CellStyle.ForeColor = Color.FromArgb(133, 77, 14);
                e.CellStyle.SelectionBackColor = Color.FromArgb(254, 240, 138);
                e.CellStyle.SelectionForeColor = Color.FromArgb(113, 63, 18);
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                return;
            }

            e.CellStyle.BackColor = Color.FromArgb(219, 234, 254);
            e.CellStyle.ForeColor = Color.FromArgb(30, 64, 175);
            e.CellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            e.CellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void _emptyStateLabel_Click(object sender, EventArgs e)
        {

        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * واجهة (NotificationsForm) تعمل كمركز التنبيهات (Notification Center). 
 * تعرض إشعارات متأخرات الدفع، وإشعارات الإدارة المتنوعة الواردة من بقية الأقسام. 
 * يُمكن للمستخدم تصفحها، تحديدها كمقروءة، وتمييز الرسائل الهامة بناءً على مستوى الخطورة (عادي، متوسط، عالي).
 * ==========================================================
 */

