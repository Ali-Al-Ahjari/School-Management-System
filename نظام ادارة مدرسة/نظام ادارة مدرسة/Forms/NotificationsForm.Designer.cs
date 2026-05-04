namespace نظام_ادارة_مدرسة.Forms
{
    partial class NotificationsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NotificationsForm));
            contentPanel = new Panel();
            _emptyStateLabel = new Label();
            colLevel = new DataGridViewTextBoxColumn();
            colModule = new DataGridViewTextBoxColumn();
            colReadStatus = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colMessage = new DataGridViewTextBoxColumn();
            colReferenceDate = new DataGridViewTextBoxColumn();
            _grid = new DataGridView();
            _summaryLabel = new Label();
            btnRefresh = new Button();
            btnMarkAllRead = new Button();
            btnMarkSelectedRead = new Button();
            topBar = new Panel();
            contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            topBar.SuspendLayout();
            SuspendLayout();
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.White;
            contentPanel.Controls.Add(_emptyStateLabel);
            contentPanel.Controls.Add(_grid);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 72);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(8);
            contentPanel.Size = new Size(944, 449);
            contentPanel.TabIndex = 1;
            // 
            // _emptyStateLabel
            // 
            _emptyStateLabel.Dock = DockStyle.Fill;
            _emptyStateLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            _emptyStateLabel.Location = new Point(8, 8);
            _emptyStateLabel.Name = "_emptyStateLabel";
            _emptyStateLabel.Size = new Size(928, 433);
            _emptyStateLabel.TabIndex = 1;
            _emptyStateLabel.Text = "لا توجد إشعارات نشطة حالياً";
            _emptyStateLabel.TextAlign = ContentAlignment.MiddleCenter;
            _emptyStateLabel.Visible = false;
            // 
            // _grid
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.BackgroundColor = Color.FromArgb(242, 244, 248);
            _grid.BorderStyle = BorderStyle.None;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _grid.ColumnHeadersHeight = 50;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.Columns.AddRange(new DataGridViewColumn[] { colLevel, colModule, colReadStatus, colTitle, colMessage, colReferenceDate });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _grid.DefaultCellStyle = dataGridViewCellStyle3;
            _grid.Dock = DockStyle.Fill;
            _grid.EnableHeadersVisualStyles = false;
            _grid.GridColor = Color.FromArgb(226, 232, 240);
            _grid.Location = new Point(8, 8);
            _grid.Name = "_grid";
            _grid.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _grid.RowsDefaultCellStyle = dataGridViewCellStyle4;
            _grid.RowTemplate.Height = 60;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.ShowCellToolTips = false;
            _grid.Size = new Size(928, 433);
            _grid.TabIndex = 0;
            // 
            // colLevel
            // 
            colLevel.FillWeight = 75F;
            colLevel.HeaderText = "الأولوية";
            colLevel.Name = "Level";
            colLevel.ReadOnly = true;
            // 
            // colModule
            // 
            colModule.FillWeight = 80F;
            colModule.HeaderText = "القسم / الوحدة";
            colModule.Name = "Module";
            colModule.ReadOnly = true;
            // 
            // colReadStatus
            // 
            colReadStatus.FillWeight = 70F;
            colReadStatus.HeaderText = "حالة القراءة";
            colReadStatus.Name = "ReadStatus";
            colReadStatus.ReadOnly = true;
            // 
            // colTitle
            // 
            colTitle.FillWeight = 110F;
            colTitle.HeaderText = "العنوان";
            colTitle.Name = "Title";
            colTitle.ReadOnly = true;
            // 
            // colMessage
            // 
            colMessage.FillWeight = 210F;
            colMessage.HeaderText = "التفاصيل";
            colMessage.Name = "Message";
            colMessage.ReadOnly = true;
            // 
            // colReferenceDate
            // 
            colReferenceDate.FillWeight = 80F;
            colReferenceDate.HeaderText = "التاريخ المرجعي";
            colReferenceDate.Name = "ReferenceDate";
            colReferenceDate.ReadOnly = true;
            // 
            // _summaryLabel
            // 
            _summaryLabel.AutoSize = true;
            _summaryLabel.Location = new Point(550, 26);
            _summaryLabel.Name = "_summaryLabel";
            _summaryLabel.Size = new Size(0, 19);
            _summaryLabel.TabIndex = 4;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(59, 130, 246);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 104, 220);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 116, 232);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Image = (Image)resources.GetObject("btnRefresh.Image");
            btnRefresh.ImageAlign = ContentAlignment.MiddleLeft;
            btnRefresh.Location = new Point(16, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(12, 0, 12, 0);
            btnRefresh.Size = new Size(146, 48);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "تحديث";
            btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnMarkAllRead
            // 
            btnMarkAllRead.BackColor = Color.FromArgb(15, 118, 110);
            btnMarkAllRead.Cursor = Cursors.Hand;
            btnMarkAllRead.FlatAppearance.BorderSize = 0;
            btnMarkAllRead.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 92, 84);
            btnMarkAllRead.FlatAppearance.MouseOverBackColor = Color.FromArgb(1, 104, 96);
            btnMarkAllRead.FlatStyle = FlatStyle.Flat;
            btnMarkAllRead.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnMarkAllRead.ForeColor = Color.White;
            btnMarkAllRead.Image = (Image)resources.GetObject("btnMarkAllRead.Image");
            btnMarkAllRead.ImageAlign = ContentAlignment.MiddleLeft;
            btnMarkAllRead.Location = new Point(172, 12);
            btnMarkAllRead.Margin = new Padding(8, 0, 0, 0);
            btnMarkAllRead.Name = "btnMarkAllRead";
            btnMarkAllRead.Padding = new Padding(12, 0, 12, 0);
            btnMarkAllRead.Size = new Size(170, 48);
            btnMarkAllRead.TabIndex = 1;
            btnMarkAllRead.Text = "تحديد الكل كمقروء";
            btnMarkAllRead.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMarkAllRead.UseVisualStyleBackColor = false;
            btnMarkAllRead.Click += btnMarkAllRead_Click;
            // 
            // btnMarkSelectedRead
            // 
            btnMarkSelectedRead.BackColor = Color.FromArgb(8, 145, 178);
            btnMarkSelectedRead.Cursor = Cursors.Hand;
            btnMarkSelectedRead.FlatAppearance.BorderSize = 0;
            btnMarkSelectedRead.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 119, 152);
            btnMarkSelectedRead.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 131, 164);
            btnMarkSelectedRead.FlatStyle = FlatStyle.Flat;
            btnMarkSelectedRead.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnMarkSelectedRead.ForeColor = Color.White;
            btnMarkSelectedRead.Image = (Image)resources.GetObject("btnMarkSelectedRead.Image");
            btnMarkSelectedRead.ImageAlign = ContentAlignment.MiddleLeft;
            btnMarkSelectedRead.Location = new Point(352, 12);
            btnMarkSelectedRead.Margin = new Padding(8, 0, 0, 0);
            btnMarkSelectedRead.Name = "btnMarkSelectedRead";
            btnMarkSelectedRead.Padding = new Padding(12, 0, 12, 0);
            btnMarkSelectedRead.Size = new Size(183, 48);
            btnMarkSelectedRead.TabIndex = 2;
            btnMarkSelectedRead.Text = "تحديد المحدد كمقروء";
            btnMarkSelectedRead.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMarkSelectedRead.UseVisualStyleBackColor = false;
            btnMarkSelectedRead.Click += btnMarkSelectedRead_Click;
            // 
            // topBar
            // 
            topBar.BackColor = Color.White;
            topBar.Controls.Add(btnMarkSelectedRead);
            topBar.Controls.Add(btnMarkAllRead);
            topBar.Controls.Add(btnRefresh);
            topBar.Controls.Add(_summaryLabel);
            topBar.Dock = DockStyle.Top;
            topBar.Location = new Point(0, 0);
            topBar.Name = "topBar";
            topBar.Padding = new Padding(16, 12, 16, 12);
            topBar.Size = new Size(944, 72);
            topBar.TabIndex = 0;
            // 
            // NotificationsForm
            // 
            ClientSize = new Size(944, 521);
            Controls.Add(contentPanel);
            Controls.Add(topBar);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(17, 24, 39);
            MinimumSize = new Size(760, 460);
            Name = "NotificationsForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "مركز الإشعارات";
            contentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            topBar.ResumeLayout(false);
            topBar.PerformLayout();
            ResumeLayout(false);

        }

#endregion
        private System.Windows.Forms.Panel contentPanel;
        private DataGridViewTextBoxColumn colLevel;
        private DataGridViewTextBoxColumn colModule;
        private DataGridViewTextBoxColumn colReadStatus;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colMessage;
        private DataGridViewTextBoxColumn colReferenceDate;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.Label _emptyStateLabel;
        private Button btnMarkSelectedRead;
        private Button btnRefresh;
        private Button btnMarkAllRead;
        private Panel topBar;
        private Label _summaryLabel;
    }
}
