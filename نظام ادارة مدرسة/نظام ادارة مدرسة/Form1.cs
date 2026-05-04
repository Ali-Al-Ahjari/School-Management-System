using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using نظام_ادارة_مدرسة.Forms;
using نظام_ادارة_مدرسة.Services;
using نظام_ادارة_مدرسة.Views;

namespace نظام_ادارة_مدرسة
{
    public partial class Form1 : ThemedForm
    {
        private sealed record MenuButtonMeta(string FullText, string CompactText);

        private readonly List<Button> _menuButtons = new();
        private System.Windows.Forms.Timer _notificationsTimer = null!;
        private System.Windows.Forms.Timer _searchDebounceTimer = null!;
        private bool _compactSidebar;
        private bool _searchPlaceholderActive = true;
        private bool _suspendSearchTextChanged;
        private DateTime _lastNotificationRefreshUtc = DateTime.MinValue;
        private const string SearchPlaceholderText = "";
        private const int SearchDebounceIntervalMs = 220;
        private static readonly TimeSpan NotificationRefreshThrottle = TimeSpan.FromSeconds(15);

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

            ApplyCustomTheme();
            InitializeMenuButtons();

            if (IsInDesignMode)
            {
                ApplyResponsiveLayout();
                return;
            }

            SetupUIAndEvents();
            InitializeNotifications();

            Resize += (_, _) => ApplyResponsiveLayout();
            Activated += (_, _) => RefreshNotificationBadge();
            FormClosed += (_, _) =>
            {
                _notificationsTimer?.Dispose();
                _searchDebounceTimer?.Dispose();
            };

            ShowView(new DashboardView(), btnDashboard);
            ApplyResponsiveLayout();
        }

        private void ApplyCustomTheme()
        {
            BackColor = Theme.BackgroundColor;
            Font = Theme.CreateFont(10F);

            _searchContainer.BackColor = Theme.SurfaceColor;
            _searchTextBox.BackColor = Theme.SurfaceColor;
            _searchTextBox.ForeColor = Theme.TextLight;
            _searchTextBox.Font = Theme.CreateFont(10.5F);

            searchIcon.Font = Theme.CreateIconFont(11.5F);
            searchIcon.ForeColor = Theme.TextLight;

            _notificationContainer.BackColor = Theme.SurfaceColor;
            bellLabel.Font = Theme.CreateFont(16F);
            bellLabel.ForeColor = Theme.TextDark;

            _notificationBadge.Font = Theme.CreateFont(8.5F, FontStyle.Bold);

            lblLogo.Font = Theme.CreateFont(14.5F, FontStyle.Bold);
            lblTagLine.Font = Theme.CreateFont(9.5F, FontStyle.Regular);
        }

        private void SetupUIAndEvents()
        {
            Text = GetSchoolName();
            lblLogo.AutoEllipsis = true;
            lblLogo.Text = GetSidebarTitle();
            string userName = AuthService.CurrentUser?.FullName ?? "مستخدم";
            lblTagLine.Text = $"أهلاً بك، {userName}";

            _sidebar.Paint += PaintSidebarBackground;

            _searchTextBox.Enter += (_, _) => ActivateSearchInput();
            _searchTextBox.Leave += (_, _) => RestoreSearchPlaceholderIfEmpty();
            _searchTextBox.TextChanged += (_, _) => HandleSearchTextChanged();
            _searchTextBox.KeyDown += HandleSearchKeyDown;
            _searchDebounceTimer = new System.Windows.Forms.Timer { Interval = SearchDebounceIntervalMs };
            _searchDebounceTimer.Tick += (_, _) =>
            {
                _searchDebounceTimer.Stop();
                ApplySearchToCurrentView();
            };

            _notificationContainer.Resize += (_, _) => PositionNotificationBadge();
            _notificationBadge.Resize += (_, _) => UpdateNotificationBadgeShape();

            _notificationContainer.Click += OpenNotificationsCenter;
            bellLabel.Click += OpenNotificationsCenter;
            _notificationBadge.Click += OpenNotificationsCenter;

            logoContainer.SendToBack();
        }

        private Button? btnUsers;

        private void InitializeMenuButtons()
        {
            if (_menuButtons.Count > 0)
            {
                return;
            }

            ConfigureMenuButton(btnDashboard, "الرئيسية", "الرئيسية", isDefault: true);
            
            if (AuthService.HasPermission("StudentsView"))
                ConfigureMenuButton(btnStudents, "شؤون الطلاب", "الطلاب");
            else
                btnStudents.Visible = false;

            if (AuthService.HasPermission("AcademicView"))
                ConfigureMenuButton(btnAcademic, "الإدارة الأكاديمية", "الأكاديمية");
            else
                btnAcademic.Visible = false;

            if (AuthService.HasPermission("HRView"))
                ConfigureMenuButton(btnHR, "الموارد البشرية", "الموارد");
            else
                btnHR.Visible = false;

            if (AuthService.HasPermission("FinanceView"))
                ConfigureMenuButton(btnFinance, "الإدارة المالية", "المالية");
            else
                btnFinance.Visible = false;

            // Admin only users management button
            if (AuthService.CurrentUser?.Role == "Admin")
            {
                btnUsers = new Button();
                btnUsers.Cursor = Cursors.Hand;
                btnUsers.FlatStyle = FlatStyle.Flat;
                btnUsers.ForeColor = Color.White;
                btnUsers.Margin = new Padding(0, 0, 0, 8);
                btnUsers.UseVisualStyleBackColor = false;
                btnUsers.FlatAppearance.MouseDownBackColor = Color.Transparent;
                btnUsers.FlatAppearance.MouseOverBackColor = Color.Transparent;
                btnUsers.Click += btnUsers_Click;
                ConfigureMenuButton(btnUsers, "إدارة المستخدمين", "المستخدمون");
                this.menuPanel.Controls.Add(btnUsers);
            }
        }

        private void btnUsers_Click(object? sender, EventArgs e)
        {
            if (btnUsers != null) ShowView(new UsersManagementView(), btnUsers);
        }

        private void ConfigureMenuButton(Button button, string fullText, string compactText, bool isDefault = false)
        {
            button.Tag = new MenuButtonMeta(fullText, compactText);
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = isDefault ? Theme.SidebarActiveColor : Color.Transparent;
            button.Font = Theme.CreateFont(10.5F, isDefault ? FontStyle.Bold : FontStyle.Regular);
            button.Text = fullText;
            button.TextAlign = ContentAlignment.MiddleRight;
            button.Padding = new Padding(15, 0, 15, 0);
            button.Width = 230;
            button.Height = 48;
            button.MouseEnter -= MenuButton_MouseEnter;
            button.MouseLeave -= MenuButton_MouseLeave;
            button.MouseEnter += MenuButton_MouseEnter;
            button.MouseLeave += MenuButton_MouseLeave;
            _menuButtons.Add(button);
        }

        private void MenuButton_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button button && button.BackColor != Theme.SidebarActiveColor)
            {
                button.BackColor = Color.FromArgb(30, 41, 59);
            }
        }

        private void MenuButton_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button button && button.BackColor != Theme.SidebarActiveColor)
            {
                button.BackColor = Color.Transparent;
            }
        }

        private void LoadView(UserControl view)
        {
            _contentArea.Controls.Clear();
            view.Dock = DockStyle.Fill;
            _contentArea.Controls.Add(view);
            ApplySearchToCurrentView();

            try
            {
                AppServices.Audit.LogView(null, view.GetType().Name, "{}");
            }
            catch (Exception ex)
            {
                TechnicalLogger.LogError("Failed to audit view action.", ex);
            }
        }

        private void ShowView(UserControl view, Button activeButton)
        {
            SetActiveButton(activeButton);
            LoadView(view);
        }

        private void SetActiveButton(Button activeBtn)
        {
            foreach (Button btn in _menuButtons)
            {
                btn.BackColor = Color.Transparent;
                btn.Font = Theme.CreateFont(10.5F, FontStyle.Regular);
            }

            activeBtn.BackColor = Theme.SidebarActiveColor;
            activeBtn.Font = Theme.CreateFont(10.5F, FontStyle.Bold);
        }

        private void InitializeNotifications()
        {
            _notificationsTimer = new System.Windows.Forms.Timer { Interval = 60000 };
            _notificationsTimer.Tick += (_, _) => RefreshNotificationBadge();
            _notificationsTimer.Start();
            RefreshNotificationBadge(force: true);
        }

        private void OpenNotificationsCenter(object? sender, EventArgs e)
        {
            using NotificationsForm notificationsForm = new(AppServices.NotificationService);
            notificationsForm.ShowDialog(this);
            RefreshNotificationBadge(force: true);
        }

        private void RefreshNotificationBadge(bool force = false)
        {
            DateTime nowUtc = DateTime.UtcNow;
            if (!force && nowUtc - _lastNotificationRefreshUtc < NotificationRefreshThrottle)
            {
                return;
            }

            _lastNotificationRefreshUtc = nowUtc;
            int activeNotifications = AppServices.NotificationService.GetActiveCount(DateTime.Today);
            _notificationBadge.Width = activeNotifications > 99 ? 32 : 24;
            _notificationBadge.Text = activeNotifications > 99 ? "99+" : activeNotifications.ToString(CultureInfo.InvariantCulture);
            _notificationBadge.BackColor = activeNotifications > 0 ? Color.FromArgb(239, 68, 68) : Color.FromArgb(148, 163, 184);
            PositionNotificationBadge();
            UpdateNotificationBadgeShape();
        }

        private void UpdateNotificationBadgeShape()
        {
            if (_notificationBadge.Width <= 0 || _notificationBadge.Height <= 0)
            {
                return;
            }

            using GraphicsPath path = new();
            path.AddEllipse(0, 0, _notificationBadge.Width, _notificationBadge.Height);
            _notificationBadge.Region = new Region(path);
        }

        private void PositionNotificationBadge()
        {
            if (_notificationContainer.Width <= 0)
            {
                return;
            }

            _notificationBadge.Left = _notificationContainer.Width - _notificationBadge.Width - 2;
        }

        private void ApplyResponsiveLayout()
        {
            int width = ClientSize.Width;
            _compactSidebar = width < 1120;

            _sidebar.Width = _compactSidebar ? 98 : 260;
            _sidebar.Padding = _compactSidebar ? new Padding(9, 20, 9, 20) : new Padding(14, 22, 14, 18);
            _mainContent.Padding = width < 1180 ? new Padding(20) : new Padding(40);

            _searchContainer.Width = Math.Max(220, Math.Min(420, width / 3));

            lblLogo.Text = _compactSidebar ? "\uE7BE" : GetSidebarTitle();
            lblLogo.Font = _compactSidebar ? Theme.CreateIconFont(20F) : Theme.CreateFont(14.5F, FontStyle.Bold);
            lblLogo.Height = _compactSidebar ? 64 : 62;
            lblLogo.Padding = _compactSidebar ? new Padding(0) : new Padding(8, 0, 8, 0);

            lblTagLine.Visible = !_compactSidebar;
            logoContainer.Height = _compactSidebar ? 88 : 100;

            foreach (Button button in _menuButtons)
            {
                if (button.Tag is MenuButtonMeta meta)
                {
                    button.Text = _compactSidebar ? meta.CompactText : meta.FullText;
                }

                button.Width = Math.Max(60, _sidebar.Width - 30);
                button.TextAlign = _compactSidebar ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleRight;
                button.Padding = _compactSidebar ? new Padding(0) : new Padding(15, 0, 15, 0);
            }
        }

        private void ActivateSearchInput()
        {
            if (!_searchPlaceholderActive)
            {
                return;
            }

            _suspendSearchTextChanged = true;
            _searchTextBox.Text = string.Empty;
            _searchTextBox.ForeColor = Theme.TextDark;
            _searchPlaceholderActive = false;
            _suspendSearchTextChanged = false;
        }

        private void RestoreSearchPlaceholderIfEmpty()
        {
            if (!string.IsNullOrWhiteSpace(_searchTextBox.Text))
            {
                return;
            }

            _suspendSearchTextChanged = true;
            _searchTextBox.Text = SearchPlaceholderText;
            _searchTextBox.ForeColor = Theme.TextLight;
            _searchPlaceholderActive = true;
            _suspendSearchTextChanged = false;
            _searchDebounceTimer.Stop();
            ApplySearchToCurrentView();
        }

        private void HandleSearchTextChanged()
        {
            if (_suspendSearchTextChanged || _searchPlaceholderActive)
            {
                return;
            }

            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Start();
        }

        private void HandleSearchKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Escape)
            {
                return;
            }

            _suspendSearchTextChanged = true;
            _searchTextBox.Text = string.Empty;
            _searchTextBox.ForeColor = Theme.TextDark;
            _searchPlaceholderActive = false;
            _suspendSearchTextChanged = false;
            _searchDebounceTimer.Stop();
            ApplySearchToCurrentView();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void ApplySearchToCurrentView()
        {
            if (_contentArea.Controls.Count == 0)
            {
                return;
            }

            string query = GetActiveSearchQuery();
            foreach (DataGridView grid in EnumerateControls<DataGridView>(_contentArea.Controls[0]))
            {
                ApplySearchToGrid(grid, query);
            }
        }

        private string GetActiveSearchQuery() => _searchPlaceholderActive ? string.Empty : _searchTextBox.Text.Trim();

        private static IEnumerable<TControl> EnumerateControls<TControl>(Control root) where TControl : Control
        {
            foreach (Control child in root.Controls)
            {
                if (child is TControl typed)
                {
                    yield return typed;
                }

                foreach (TControl nested in EnumerateControls<TControl>(child))
                {
                    yield return nested;
                }
            }
        }

        private static void ApplySearchToGrid(DataGridView grid, string query)
        {
            bool hasQuery = !string.IsNullOrWhiteSpace(query);
            grid.SuspendLayout();
            try
            {
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow)
                    {
                        continue;
                    }

                    bool isMatch = !hasQuery || RowContainsQuery(row, query);
                    if (row.Visible != isMatch)
                    {
                        row.Visible = isMatch;
                    }
                }

                DataGridViewCell? currentCell = grid.CurrentCell;
                if (currentCell?.OwningRow != null && !currentCell.OwningRow.Visible)
                {
                    grid.CurrentCell = null;
                }

                if (hasQuery)
                {
                    grid.ClearSelection();
                }
            }
            finally
            {
                grid.ResumeLayout();
            }
        }

        private static bool RowContainsQuery(DataGridViewRow row, string query)
        {
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.Value is null)
                {
                    continue;
                }

                string value = Convert.ToString(cell.Value, CultureInfo.CurrentCulture) ?? string.Empty;
                if (value.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static void PaintSidebarBackground(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel)
            {
                return;
            }

            Rectangle rect = panel.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                return;
            }

            using LinearGradientBrush brush = new(rect, Theme.SidebarColor, Color.FromArgb(30, 58, 138), LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(brush, rect);
        }

        private static string GetSchoolName()
        {
            return AppServices.SchoolDisplayName;
        }

        private static string GetSidebarTitle()
        {
            string schoolName = GetSchoolName();
            return schoolName.StartsWith("مدارس", StringComparison.CurrentCultureIgnoreCase)
                ? schoolName
                : $"مدارس {schoolName}";
        }

        private void btnDashboard_Click(object sender, EventArgs e) => ShowView(new DashboardView(), btnDashboard);

        private void btnStudents_Click(object sender, EventArgs e) => ShowView(new StudentsView(), btnStudents);

        private void btnAcademic_Click(object sender, EventArgs e) => ShowView(new AcademicView(), btnAcademic);

        private void btnHR_Click(object sender, EventArgs e) => ShowView(new HRView(), btnHR);

        private void btnFinance_Click(object sender, EventArgs e) => ShowView(new FinanceView(), btnFinance);

        private void lblLogo_Click(object sender, EventArgs e)
        {
        }
    }
}

/*
 * ==========================================================
 * ملخص شرح الملف:
 * هذا الملف (Form1) هو النافذة الرئيسية الأساسية للمشروع (Main Container).
 * يعمل كحاوية لجميع الشاشات الأخرى، ويحتوي على:
 * 1. القائمة الجانبية (Sidebar) للتنقل بين شاشات (الطلاب، الأكاديمية، المالية، الموارد).
 * 2. مربع البحث الشامل (Search Bar) مع خاصية تأخير البحث (Debounce).
 * 3. نظام الإشعارات والتنبيهات، والذي يقوم بالتحقق من وجود إشعارات جديدة بانتظام.
 * 4. إدارة التنسيق والتصميم العام مثل تغيير الأحجام بشكل تفاعلي (Responsive).
 * ==========================================================
 */

