namespace نظام_ادارة_مدرسة
{
    public partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            _sidebar = new Panel();
            menuPanel = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnStudents = new Button();
            btnAcademic = new Button();
            btnHR = new Button();
            btnFinance = new Button();
            logoContainer = new Panel();
            lblTagLine = new Label();
            lblLogo = new Label();
            lblUserName = new Label();
            _mainContent = new Panel();
            _contentArea = new Panel();
            lblContentPlaceholder = new Label();
            headerPanel = new Panel();
            _searchContainer = new Panel();
            _searchTextBox = new TextBox();
            searchIcon = new Label();
            _notificationContainer = new Panel();
            _notificationBadge = new Label();
            bellLabel = new Label();
            _sidebar.SuspendLayout();
            menuPanel.SuspendLayout();
            logoContainer.SuspendLayout();
            _mainContent.SuspendLayout();
            _contentArea.SuspendLayout();
            headerPanel.SuspendLayout();
            _searchContainer.SuspendLayout();
            _notificationContainer.SuspendLayout();
            SuspendLayout();
            // 
            // _sidebar
            // 
            _sidebar.Controls.Add(menuPanel);
            _sidebar.Controls.Add(logoContainer);
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Location = new Point(0, 0);
            _sidebar.Name = "_sidebar";
            _sidebar.Padding = new Padding(14, 22, 14, 18);
            _sidebar.Size = new Size(260, 611);
            _sidebar.TabIndex = 0;
            // 
            // menuPanel
            // 
            menuPanel.BackColor = Color.FromArgb(24, 45, 86);
            menuPanel.Controls.Add(btnDashboard);
            menuPanel.Controls.Add(btnStudents);
            menuPanel.Controls.Add(btnAcademic);
            menuPanel.Controls.Add(btnHR);
            menuPanel.Controls.Add(btnFinance);
            menuPanel.Dock = DockStyle.Fill;
            menuPanel.FlowDirection = FlowDirection.TopDown;
            menuPanel.Location = new Point(14, 114);
            menuPanel.Name = "menuPanel";
            menuPanel.Padding = new Padding(0, 18, 0, 0);
            menuPanel.Size = new Size(232, 479);
            menuPanel.TabIndex = 2;
            menuPanel.WrapContents = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.Transparent;
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Image = (Image)resources.GetObject("btnDashboard.Image");
            btnDashboard.ImageAlign = ContentAlignment.MiddleRight;
            btnDashboard.Location = new Point(2, 18);
            btnDashboard.Margin = new Padding(0, 0, 0, 8);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(15, 0, 15, 0);
            btnDashboard.Size = new Size(230, 48);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "الرئيسية";
            btnDashboard.TextAlign = ContentAlignment.MiddleRight;
            btnDashboard.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnStudents
            // 
            btnStudents.BackColor = Color.Transparent;
            btnStudents.Cursor = Cursors.Hand;
            btnStudents.FlatAppearance.BorderSize = 0;
            btnStudents.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnStudents.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnStudents.ForeColor = Color.White;
            btnStudents.Image = (Image)resources.GetObject("btnStudents.Image");
            btnStudents.ImageAlign = ContentAlignment.MiddleRight;
            btnStudents.Location = new Point(2, 74);
            btnStudents.Margin = new Padding(0, 0, 0, 8);
            btnStudents.Name = "btnStudents";
            btnStudents.Padding = new Padding(15, 0, 15, 0);
            btnStudents.Size = new Size(230, 48);
            btnStudents.TabIndex = 1;
            btnStudents.Text = "شؤون الطلاب";
            btnStudents.TextAlign = ContentAlignment.MiddleRight;
            btnStudents.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnStudents.UseVisualStyleBackColor = false;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnAcademic
            // 
            btnAcademic.BackColor = Color.Transparent;
            btnAcademic.Cursor = Cursors.Hand;
            btnAcademic.FlatAppearance.BorderSize = 0;
            btnAcademic.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnAcademic.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnAcademic.FlatStyle = FlatStyle.Flat;
            btnAcademic.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnAcademic.ForeColor = Color.White;
            btnAcademic.Image = (Image)resources.GetObject("btnAcademic.Image");
            btnAcademic.ImageAlign = ContentAlignment.MiddleRight;
            btnAcademic.Location = new Point(2, 130);
            btnAcademic.Margin = new Padding(0, 0, 0, 8);
            btnAcademic.Name = "btnAcademic";
            btnAcademic.Padding = new Padding(15, 0, 15, 0);
            btnAcademic.Size = new Size(230, 48);
            btnAcademic.TabIndex = 2;
            btnAcademic.Text = "الإدارة الأكاديمية";
            btnAcademic.TextAlign = ContentAlignment.MiddleRight;
            btnAcademic.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnAcademic.UseVisualStyleBackColor = false;
            btnAcademic.Click += btnAcademic_Click;
            // 
            // btnHR
            // 
            btnHR.BackColor = Color.Transparent;
            btnHR.Cursor = Cursors.Hand;
            btnHR.FlatAppearance.BorderSize = 0;
            btnHR.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnHR.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnHR.FlatStyle = FlatStyle.Flat;
            btnHR.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnHR.ForeColor = Color.White;
            btnHR.Image = (Image)resources.GetObject("btnHR.Image");
            btnHR.ImageAlign = ContentAlignment.MiddleRight;
            btnHR.Location = new Point(2, 186);
            btnHR.Margin = new Padding(0, 0, 0, 8);
            btnHR.Name = "btnHR";
            btnHR.Padding = new Padding(15, 0, 15, 0);
            btnHR.Size = new Size(230, 48);
            btnHR.TabIndex = 3;
            btnHR.Text = "الموارد البشرية";
            btnHR.TextAlign = ContentAlignment.MiddleRight;
            btnHR.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnHR.UseVisualStyleBackColor = false;
            btnHR.Click += btnHR_Click;
            // 
            // btnFinance
            // 
            btnFinance.BackColor = Color.Transparent;
            btnFinance.Cursor = Cursors.Hand;
            btnFinance.FlatAppearance.BorderSize = 0;
            btnFinance.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnFinance.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnFinance.FlatStyle = FlatStyle.Flat;
            btnFinance.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnFinance.ForeColor = Color.White;
            btnFinance.Image = (Image)resources.GetObject("btnFinance.Image");
            btnFinance.ImageAlign = ContentAlignment.MiddleRight;
            btnFinance.Location = new Point(2, 242);
            btnFinance.Margin = new Padding(0, 0, 0, 8);
            btnFinance.Name = "btnFinance";
            btnFinance.Padding = new Padding(15, 0, 15, 0);
            btnFinance.Size = new Size(230, 48);
            btnFinance.TabIndex = 4;
            btnFinance.Text = "الإدارة المالية";
            btnFinance.TextAlign = ContentAlignment.MiddleRight;
            btnFinance.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnFinance.UseVisualStyleBackColor = false;
            btnFinance.Click += btnFinance_Click;
            // 
            // logoContainer
            // 
            logoContainer.BackColor = Color.Transparent;
            logoContainer.Controls.Add(lblTagLine);
            logoContainer.Controls.Add(lblLogo);
            logoContainer.Dock = DockStyle.Top;
            logoContainer.Location = new Point(14, 22);
            logoContainer.Name = "logoContainer";
            logoContainer.Size = new Size(232, 92);
            logoContainer.TabIndex = 0;
            // 
            // lblTagLine
            // 
            lblTagLine.Dock = DockStyle.Fill;
            lblTagLine.ForeColor = Color.FromArgb(191, 219, 254);
            lblTagLine.Location = new Point(0, 58);
            lblTagLine.Name = "lblTagLine";
            lblTagLine.Size = new Size(232, 34);
            lblTagLine.TabIndex = 1;
            lblTagLine.Text = "لوحة تحكم الإدارة المدرسية";
            lblTagLine.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Top;
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(232, 58);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "مدارس SAM";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Click += lblLogo_Click;
            // 
            // lblUserName
            // 
            lblUserName.ForeColor = Color.White;
            lblUserName.Location = new Point(0, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(0, 0);
            lblUserName.TabIndex = 2;
            lblUserName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _mainContent
            // 
            _mainContent.Controls.Add(_contentArea);
            _mainContent.Controls.Add(headerPanel);
            _mainContent.Dock = DockStyle.Fill;
            _mainContent.Location = new Point(260, 0);
            _mainContent.Name = "_mainContent";
            _mainContent.Padding = new Padding(34);
            _mainContent.Size = new Size(704, 611);
            _mainContent.TabIndex = 1;
            // 
            // _contentArea
            // 
            _contentArea.BackColor = Color.Transparent;
            _contentArea.Controls.Add(lblContentPlaceholder);
            _contentArea.Dock = DockStyle.Fill;
            _contentArea.Location = new Point(34, 116);
            _contentArea.Name = "_contentArea";
            _contentArea.Size = new Size(636, 461);
            _contentArea.TabIndex = 1;
            // 
            // lblContentPlaceholder
            // 
            lblContentPlaceholder.Dock = DockStyle.Fill;
            lblContentPlaceholder.ForeColor = Color.FromArgb(100, 116, 139);
            lblContentPlaceholder.Location = new Point(0, 0);
            lblContentPlaceholder.Name = "lblContentPlaceholder";
            lblContentPlaceholder.Size = new Size(636, 461);
            lblContentPlaceholder.TabIndex = 0;
            lblContentPlaceholder.Text = "ستظهر الواجهة المختارة هنا";
            lblContentPlaceholder.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.Transparent;
            headerPanel.Controls.Add(_searchContainer);
            headerPanel.Controls.Add(_notificationContainer);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(34, 34);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(0, 0, 0, 16);
            headerPanel.RightToLeft = RightToLeft.No;
            headerPanel.Size = new Size(636, 82);
            headerPanel.TabIndex = 0;
            // 
            // _searchContainer
            // 
            _searchContainer.Controls.Add(_searchTextBox);
            _searchContainer.Controls.Add(searchIcon);
            _searchContainer.Dock = DockStyle.Right;
            _searchContainer.Location = new Point(256, 0);
            _searchContainer.Name = "_searchContainer";
            _searchContainer.Padding = new Padding(12, 10, 12, 10);
            _searchContainer.Size = new Size(380, 66);
            _searchContainer.TabIndex = 1;
            // 
            // _searchTextBox
            // 
            _searchTextBox.BorderStyle = BorderStyle.FixedSingle;
            _searchTextBox.Dock = DockStyle.Fill;
            _searchTextBox.Font = new Font("Segoe UI Variable Display", 11F);
            _searchTextBox.ForeColor = Color.FromArgb(17, 24, 39);
            _searchTextBox.Location = new Point(38, 10);
            _searchTextBox.Name = "_searchTextBox";
            _searchTextBox.RightToLeft = RightToLeft.Yes;
            _searchTextBox.Size = new Size(330, 27);
            _searchTextBox.TabIndex = 1;
            // 
            // searchIcon
            // 
            searchIcon.Dock = DockStyle.Left;
            searchIcon.Location = new Point(12, 10);
            searchIcon.Name = "searchIcon";
            searchIcon.Size = new Size(26, 46);
            searchIcon.TabIndex = 0;
            searchIcon.Text = "";
            searchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _notificationContainer
            // 
            _notificationContainer.Controls.Add(_notificationBadge);
            _notificationContainer.Controls.Add(bellLabel);
            _notificationContainer.Cursor = Cursors.Hand;
            _notificationContainer.Dock = DockStyle.Left;
            _notificationContainer.Location = new Point(0, 0);
            _notificationContainer.Name = "_notificationContainer";
            _notificationContainer.Size = new Size(64, 66);
            _notificationContainer.TabIndex = 0;
            // 
            // _notificationBadge
            // 
            _notificationBadge.Cursor = Cursors.Hand;
            _notificationBadge.ForeColor = Color.White;
            _notificationBadge.Location = new Point(38, 2);
            _notificationBadge.Name = "_notificationBadge";
            _notificationBadge.Size = new Size(24, 24);
            _notificationBadge.TabIndex = 1;
            _notificationBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // bellLabel
            // 
            bellLabel.Cursor = Cursors.Hand;
            bellLabel.Dock = DockStyle.Fill;
            bellLabel.Location = new Point(0, 0);
            bellLabel.Name = "bellLabel";
            bellLabel.Size = new Size(64, 66);
            bellLabel.TabIndex = 0;
            bellLabel.Text = "🔔";
            bellLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            ClientSize = new Size(964, 611);
            Controls.Add(_mainContent);
            Controls.Add(_sidebar);
            Font = new Font("Segoe UI Variable Display", 10.5F);
            ForeColor = Color.FromArgb(17, 24, 39);
            MinimumSize = new Size(980, 650);
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "لوحة التحكم";
            _sidebar.ResumeLayout(false);
            menuPanel.ResumeLayout(false);
            logoContainer.ResumeLayout(false);
            _mainContent.ResumeLayout(false);
            _contentArea.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            _searchContainer.ResumeLayout(false);
            _searchContainer.PerformLayout();
            _notificationContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _sidebar;
        private System.Windows.Forms.FlowLayoutPanel menuPanel;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnStudents;
        private System.Windows.Forms.Button btnAcademic;
        private System.Windows.Forms.Button btnHR;
        private System.Windows.Forms.Button btnFinance;
        private System.Windows.Forms.Panel logoContainer;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblTagLine;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel _mainContent;
        private System.Windows.Forms.Panel _contentArea;
        private System.Windows.Forms.Label lblContentPlaceholder;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Panel _searchContainer;
        private System.Windows.Forms.TextBox _searchTextBox;
        private System.Windows.Forms.Label searchIcon;
        private System.Windows.Forms.Panel _notificationContainer;
        private System.Windows.Forms.Label _notificationBadge;
        private System.Windows.Forms.Label bellLabel;
    }
}
