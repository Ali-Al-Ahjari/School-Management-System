namespace نظام_ادارة_مدرسة.Views
{
    partial class UsersManagementView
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsersManagementView));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            _topPanel = new Panel();
            buttonPanel = new FlowLayoutPanel();
            _btnDelete = new Button();
            _btnEdit = new Button();
            _btnAdd = new Button();
            _lblTitle = new Label();
            _gridUsers = new DataGridView();
            _topPanel.SuspendLayout();
            buttonPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_gridUsers).BeginInit();
            SuspendLayout();
            // 
            // _topPanel
            // 
            _topPanel.Controls.Add(buttonPanel);
            _topPanel.Controls.Add(_lblTitle);
            _topPanel.Dock = DockStyle.Top;
            _topPanel.Location = new Point(20, 20);
            _topPanel.Name = "_topPanel";
            _topPanel.Size = new Size(960, 60);
            _topPanel.TabIndex = 0;
            // 
            // buttonPanel
            // 
            buttonPanel.AutoSize = true;
            buttonPanel.Controls.Add(_btnDelete);
            buttonPanel.Controls.Add(_btnEdit);
            buttonPanel.Controls.Add(_btnAdd);
            buttonPanel.Dock = DockStyle.Left;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.Location = new Point(0, 0);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Padding = new Padding(0, 5, 0, 0);
            buttonPanel.Size = new Size(383, 60);
            buttonPanel.TabIndex = 1;
            buttonPanel.WrapContents = false;
            // 
            // _btnDelete
            // 
            _btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            _btnDelete.Cursor = Cursors.Hand;
            _btnDelete.FlatAppearance.BorderSize = 0;
            _btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(213, 42, 42);
            _btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 54, 54);
            _btnDelete.FlatStyle = FlatStyle.Flat;
            _btnDelete.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            _btnDelete.ForeColor = Color.White;
            _btnDelete.Image = (Image)resources.GetObject("_btnDelete.Image");
            _btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
            _btnDelete.Location = new Point(0, 5);
            _btnDelete.Margin = new Padding(0);
            _btnDelete.Name = "_btnDelete";
            _btnDelete.Padding = new Padding(12, 0, 12, 0);
            _btnDelete.Size = new Size(100, 44);
            _btnDelete.TabIndex = 2;
            _btnDelete.Text = "حذف";
            _btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            _btnDelete.UseVisualStyleBackColor = false;
            _btnDelete.Click += BtnDelete_Click;
            // 
            // _btnEdit
            // 
            _btnEdit.BackColor = Color.FromArgb(243, 244, 246);
            _btnEdit.Cursor = Cursors.Hand;
            _btnEdit.FlatAppearance.BorderSize = 0;
            _btnEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(217, 218, 220);
            _btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 230, 232);
            _btnEdit.FlatStyle = FlatStyle.Flat;
            _btnEdit.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            _btnEdit.ForeColor = Color.FromArgb(17, 24, 39);
            _btnEdit.Image = (Image)resources.GetObject("_btnEdit.Image");
            _btnEdit.ImageAlign = ContentAlignment.MiddleLeft;
            _btnEdit.Location = new Point(100, 5);
            _btnEdit.Margin = new Padding(10, 0, 0, 0);
            _btnEdit.Name = "_btnEdit";
            _btnEdit.Padding = new Padding(12, 0, 12, 0);
            _btnEdit.Size = new Size(100, 44);
            _btnEdit.TabIndex = 1;
            _btnEdit.Text = "تعديل";
            _btnEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            _btnEdit.UseVisualStyleBackColor = false;
            _btnEdit.Click += BtnEdit_Click;
            // 
            // _btnAdd
            // 
            _btnAdd.BackColor = Color.FromArgb(79, 70, 229);
            _btnAdd.Cursor = Cursors.Hand;
            _btnAdd.FlatAppearance.BorderSize = 0;
            _btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(53, 44, 203);
            _btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 56, 215);
            _btnAdd.FlatStyle = FlatStyle.Flat;
            _btnAdd.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            _btnAdd.ForeColor = Color.White;
            _btnAdd.Image = (Image)resources.GetObject("_btnAdd.Image");
            _btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            _btnAdd.Location = new Point(210, 5);
            _btnAdd.Margin = new Padding(10, 0, 0, 0);
            _btnAdd.Name = "_btnAdd";
            _btnAdd.Padding = new Padding(12, 0, 12, 0);
            _btnAdd.Size = new Size(163, 44);
            _btnAdd.TabIndex = 0;
            _btnAdd.Text = "إضافة مستخدم";
            _btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            _btnAdd.UseVisualStyleBackColor = false;
            _btnAdd.Click += BtnAdd_Click;
            // 
            // _lblTitle
            // 
            _lblTitle.AutoSize = true;
            _lblTitle.Dock = DockStyle.Right;
            _lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            _lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            _lblTitle.Location = new Point(679, 0);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(281, 30);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "إدارة المستخدمين والصلاحيات";
            _lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _gridUsers
            // 
            _gridUsers.AllowUserToAddRows = false;
            _gridUsers.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _gridUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _gridUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridUsers.BackgroundColor = Color.FromArgb(242, 244, 248);
            _gridUsers.BorderStyle = BorderStyle.None;
            _gridUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _gridUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            _gridUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _gridUsers.ColumnHeadersHeight = 50;
            _gridUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _gridUsers.DefaultCellStyle = dataGridViewCellStyle3;
            _gridUsers.Dock = DockStyle.Fill;
            _gridUsers.EnableHeadersVisualStyles = false;
            _gridUsers.GridColor = Color.FromArgb(226, 232, 240);
            _gridUsers.Location = new Point(20, 80);
            _gridUsers.Name = "_gridUsers";
            _gridUsers.ReadOnly = true;
            _gridUsers.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _gridUsers.RowsDefaultCellStyle = dataGridViewCellStyle4;
            _gridUsers.RowTemplate.Height = 60;
            _gridUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridUsers.ShowCellToolTips = false;
            _gridUsers.Size = new Size(960, 500);
            _gridUsers.TabIndex = 1;
            // 
            // UsersManagementView
            // 
            Controls.Add(_gridUsers);
            Controls.Add(_topPanel);
            Name = "UsersManagementView";
            Padding = new Padding(20);
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1000, 600);
            _topPanel.ResumeLayout(false);
            _topPanel.PerformLayout();
            buttonPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_gridUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _topPanel;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button _btnDelete;
        private System.Windows.Forms.Button _btnEdit;
        private System.Windows.Forms.Button _btnAdd;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.DataGridView _gridUsers;
    }
}
