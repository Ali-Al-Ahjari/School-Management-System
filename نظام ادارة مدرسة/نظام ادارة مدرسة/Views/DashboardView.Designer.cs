namespace نظام_ادارة_مدرسة.Views
{
    partial class DashboardView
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
            rootLayout = new System.Windows.Forms.TableLayoutPanel();
            headerPanel = new System.Windows.Forms.Panel();
            headerLayout = new System.Windows.Forms.TableLayoutPanel();
            textLayout = new System.Windows.Forms.TableLayoutPanel();
            titleLabel = new System.Windows.Forms.Label();
            subtitleLabel = new System.Windows.Forms.Label();
            _lastUpdatedLabel = new System.Windows.Forms.Label();
            statsPanel = new System.Windows.Forms.Panel();
            statsLayout = new System.Windows.Forms.TableLayoutPanel();
            statsTitle = new System.Windows.Forms.Label();
            _headerAmountLabel = new System.Windows.Forms.Label();
            _headerRatioLabel = new System.Windows.Forms.Label();
            _cardsLayout = new System.Windows.Forms.FlowLayoutPanel();
            cardStudents = new System.Windows.Forms.Panel();
            _lblStudentsSubtitle = new System.Windows.Forms.Label();
            _lblStudentsValue = new System.Windows.Forms.Label();
            lblStudentsTitle = new System.Windows.Forms.Label();
            cardEmployees = new System.Windows.Forms.Panel();
            _lblEmployeesSubtitle = new System.Windows.Forms.Label();
            _lblEmployeesValue = new System.Windows.Forms.Label();
            lblEmployeesTitle = new System.Windows.Forms.Label();
            cardInvoices = new System.Windows.Forms.Panel();
            _lblInvoicesSubtitle = new System.Windows.Forms.Label();
            _lblInvoicesValue = new System.Windows.Forms.Label();
            lblInvoicesTitle = new System.Windows.Forms.Label();
            cardPending = new System.Windows.Forms.Panel();
            _lblPendingSubtitle = new System.Windows.Forms.Label();
            _lblPendingValue = new System.Windows.Forms.Label();
            lblPendingTitle = new System.Windows.Forms.Label();
            gridCard = new System.Windows.Forms.Panel();
            gridLayout = new System.Windows.Forms.TableLayoutPanel();
            headerBar = new System.Windows.Forms.Panel();
            _gridTitleLabel = new System.Windows.Forms.Label();
            studentNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            classColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            _grid = new System.Windows.Forms.DataGridView();
            rootLayout.SuspendLayout();
            headerPanel.SuspendLayout();
            headerLayout.SuspendLayout();
            textLayout.SuspendLayout();
            statsPanel.SuspendLayout();
            statsLayout.SuspendLayout();
            _cardsLayout.SuspendLayout();
            cardStudents.SuspendLayout();
            cardEmployees.SuspendLayout();
            cardInvoices.SuspendLayout();
            cardPending.SuspendLayout();
            gridCard.SuspendLayout();
            gridLayout.SuspendLayout();
            headerBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.BackColor = System.Drawing.Color.Transparent;
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            rootLayout.Controls.Add(headerPanel, 0, 0);
            rootLayout.Controls.Add(_cardsLayout, 0, 1);
            rootLayout.Controls.Add(gridCard, 0, 2);
            rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            rootLayout.Location = new System.Drawing.Point(0, 0);
            rootLayout.Name = "rootLayout";
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 142F));
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 154F));
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            rootLayout.Size = new System.Drawing.Size(1000, 700);
            rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = System.Drawing.Color.White;
            headerPanel.Controls.Add(headerLayout);
            headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new System.Windows.Forms.Padding(18, 10, 18, 10);
            headerPanel.Size = new System.Drawing.Size(1000, 130);
            headerPanel.TabIndex = 0;
            // 
            // headerLayout
            // 
            headerLayout.ColumnCount = 2;
            headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            headerLayout.Controls.Add(textLayout, 0, 0);
            headerLayout.Controls.Add(statsPanel, 1, 0);
            headerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            headerLayout.Location = new System.Drawing.Point(18, 10);
            headerLayout.Name = "headerLayout";
            headerLayout.RightToLeft = System.Windows.Forms.RightToLeft.No;
            headerLayout.RowCount = 1;
            headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            headerLayout.Size = new System.Drawing.Size(964, 110);
            headerLayout.TabIndex = 0;
            // 
            // textLayout
            // 
            textLayout.ColumnCount = 1;
            textLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            textLayout.Controls.Add(titleLabel, 0, 0);
            textLayout.Controls.Add(subtitleLabel, 0, 1);
            textLayout.Controls.Add(_lastUpdatedLabel, 0, 2);
            textLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            textLayout.Location = new System.Drawing.Point(3, 3);
            textLayout.Name = "textLayout";
            textLayout.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            textLayout.RowCount = 3;
            textLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            textLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            textLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            textLayout.Size = new System.Drawing.Size(668, 104);
            textLayout.TabIndex = 0;
            // 
            // titleLabel
            // 
            titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            titleLabel.Location = new System.Drawing.Point(3, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new System.Drawing.Size(662, 44);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "لوحة التحكم";
            titleLabel.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // subtitleLabel
            // 
            subtitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            subtitleLabel.Location = new System.Drawing.Point(3, 44);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new System.Drawing.Size(662, 30);
            subtitleLabel.TabIndex = 1;
            subtitleLabel.Text = "نظرة عامة على الطلاب والموارد والمالية";
            subtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _lastUpdatedLabel
            // 
            _lastUpdatedLabel.AutoEllipsis = true;
            _lastUpdatedLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            _lastUpdatedLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            _lastUpdatedLabel.Location = new System.Drawing.Point(3, 74);
            _lastUpdatedLabel.Name = "_lastUpdatedLabel";
            _lastUpdatedLabel.Size = new System.Drawing.Size(662, 30);
            _lastUpdatedLabel.TabIndex = 2;
            _lastUpdatedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // statsPanel
            // 
            statsPanel.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            statsPanel.Controls.Add(statsLayout);
            statsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            statsPanel.Location = new System.Drawing.Point(690, 0);
            statsPanel.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            statsPanel.Name = "statsPanel";
            statsPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            statsPanel.Size = new System.Drawing.Size(274, 110);
            statsPanel.TabIndex = 1;
            // 
            // statsLayout
            // 
            statsLayout.ColumnCount = 1;
            statsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            statsLayout.Controls.Add(statsTitle, 0, 0);
            statsLayout.Controls.Add(_headerAmountLabel, 0, 1);
            statsLayout.Controls.Add(_headerRatioLabel, 0, 2);
            statsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            statsLayout.Location = new System.Drawing.Point(12, 10);
            statsLayout.Name = "statsLayout";
            statsLayout.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            statsLayout.RowCount = 3;
            statsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            statsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            statsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            statsLayout.Size = new System.Drawing.Size(250, 90);
            statsLayout.TabIndex = 0;
            // 
            // statsTitle
            // 
            statsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            statsTitle.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            statsTitle.Location = new System.Drawing.Point(3, 0);
            statsTitle.Name = "statsTitle";
            statsTitle.Size = new System.Drawing.Size(244, 24);
            statsTitle.TabIndex = 0;
            statsTitle.Text = "تحصيل الشهر الحالي";
            statsTitle.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // _headerAmountLabel
            // 
            _headerAmountLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            _headerAmountLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            _headerAmountLabel.Location = new System.Drawing.Point(3, 24);
            _headerAmountLabel.Name = "_headerAmountLabel";
            _headerAmountLabel.Size = new System.Drawing.Size(244, 34);
            _headerAmountLabel.TabIndex = 1;
            _headerAmountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _headerRatioLabel
            // 
            _headerRatioLabel.AutoEllipsis = true;
            _headerRatioLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            _headerRatioLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            _headerRatioLabel.Location = new System.Drawing.Point(3, 58);
            _headerRatioLabel.Name = "_headerRatioLabel";
            _headerRatioLabel.Size = new System.Drawing.Size(244, 32);
            _headerRatioLabel.TabIndex = 2;
            _headerRatioLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _cardsLayout
            // 
            _cardsLayout.AutoScroll = true;
            _cardsLayout.BackColor = System.Drawing.Color.Transparent;
            _cardsLayout.Controls.Add(cardStudents);
            _cardsLayout.Controls.Add(cardEmployees);
            _cardsLayout.Controls.Add(cardInvoices);
            _cardsLayout.Controls.Add(cardPending);
            _cardsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            _cardsLayout.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            _cardsLayout.Location = new System.Drawing.Point(0, 142);
            _cardsLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            _cardsLayout.Name = "_cardsLayout";
            _cardsLayout.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            _cardsLayout.Size = new System.Drawing.Size(1000, 142);
            _cardsLayout.TabIndex = 1;
            // 
            // cardStudents
            // 
            cardStudents.BackColor = System.Drawing.Color.White;
            cardStudents.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardStudents.Controls.Add(_lblStudentsSubtitle);
            cardStudents.Controls.Add(_lblStudentsValue);
            cardStudents.Controls.Add(lblStudentsTitle);
            cardStudents.Margin = new System.Windows.Forms.Padding(5);
            cardStudents.Name = "cardStudents";
            cardStudents.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            cardStudents.Size = new System.Drawing.Size(240, 112);
            cardStudents.TabIndex = 0;
            // 
            // _lblStudentsSubtitle
            // 
            _lblStudentsSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblStudentsSubtitle.Location = new System.Drawing.Point(14, 74);
            _lblStudentsSubtitle.Name = "_lblStudentsSubtitle";
            _lblStudentsSubtitle.Size = new System.Drawing.Size(210, 28);
            _lblStudentsSubtitle.TabIndex = 2;
            _lblStudentsSubtitle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // _lblStudentsValue
            // 
            _lblStudentsValue.Dock = System.Windows.Forms.DockStyle.Top;
            _lblStudentsValue.Location = new System.Drawing.Point(14, 36);
            _lblStudentsValue.Name = "_lblStudentsValue";
            _lblStudentsValue.Size = new System.Drawing.Size(210, 38);
            _lblStudentsValue.TabIndex = 1;
            _lblStudentsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStudentsTitle
            // 
            lblStudentsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblStudentsTitle.Location = new System.Drawing.Point(14, 10);
            lblStudentsTitle.Name = "lblStudentsTitle";
            lblStudentsTitle.Size = new System.Drawing.Size(210, 26);
            lblStudentsTitle.TabIndex = 0;
            lblStudentsTitle.Text = "إجمالي الطلاب";
            lblStudentsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cardEmployees
            // 
            cardEmployees.BackColor = System.Drawing.Color.White;
            cardEmployees.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardEmployees.Controls.Add(_lblEmployeesSubtitle);
            cardEmployees.Controls.Add(_lblEmployeesValue);
            cardEmployees.Controls.Add(lblEmployeesTitle);
            cardEmployees.Margin = new System.Windows.Forms.Padding(5);
            cardEmployees.Name = "cardEmployees";
            cardEmployees.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            cardEmployees.Size = new System.Drawing.Size(240, 112);
            cardEmployees.TabIndex = 1;
            // 
            // _lblEmployeesSubtitle
            // 
            _lblEmployeesSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblEmployeesSubtitle.Location = new System.Drawing.Point(14, 74);
            _lblEmployeesSubtitle.Name = "_lblEmployeesSubtitle";
            _lblEmployeesSubtitle.Size = new System.Drawing.Size(210, 28);
            _lblEmployeesSubtitle.TabIndex = 2;
            _lblEmployeesSubtitle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // _lblEmployeesValue
            // 
            _lblEmployeesValue.Dock = System.Windows.Forms.DockStyle.Top;
            _lblEmployeesValue.Location = new System.Drawing.Point(14, 36);
            _lblEmployeesValue.Name = "_lblEmployeesValue";
            _lblEmployeesValue.Size = new System.Drawing.Size(210, 38);
            _lblEmployeesValue.TabIndex = 1;
            _lblEmployeesValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEmployeesTitle
            // 
            lblEmployeesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblEmployeesTitle.Location = new System.Drawing.Point(14, 10);
            lblEmployeesTitle.Name = "lblEmployeesTitle";
            lblEmployeesTitle.Size = new System.Drawing.Size(210, 26);
            lblEmployeesTitle.TabIndex = 0;
            lblEmployeesTitle.Text = "إجمالي الكادر";
            lblEmployeesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cardInvoices
            // 
            cardInvoices.BackColor = System.Drawing.Color.White;
            cardInvoices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardInvoices.Controls.Add(_lblInvoicesSubtitle);
            cardInvoices.Controls.Add(_lblInvoicesValue);
            cardInvoices.Controls.Add(lblInvoicesTitle);
            cardInvoices.Margin = new System.Windows.Forms.Padding(5);
            cardInvoices.Name = "cardInvoices";
            cardInvoices.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            cardInvoices.Size = new System.Drawing.Size(240, 112);
            cardInvoices.TabIndex = 2;
            // 
            // _lblInvoicesSubtitle
            // 
            _lblInvoicesSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblInvoicesSubtitle.Location = new System.Drawing.Point(14, 74);
            _lblInvoicesSubtitle.Name = "_lblInvoicesSubtitle";
            _lblInvoicesSubtitle.Size = new System.Drawing.Size(210, 28);
            _lblInvoicesSubtitle.TabIndex = 2;
            _lblInvoicesSubtitle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // _lblInvoicesValue
            // 
            _lblInvoicesValue.Dock = System.Windows.Forms.DockStyle.Top;
            _lblInvoicesValue.Location = new System.Drawing.Point(14, 36);
            _lblInvoicesValue.Name = "_lblInvoicesValue";
            _lblInvoicesValue.Size = new System.Drawing.Size(210, 38);
            _lblInvoicesValue.TabIndex = 1;
            _lblInvoicesValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblInvoicesTitle
            // 
            lblInvoicesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblInvoicesTitle.Location = new System.Drawing.Point(14, 10);
            lblInvoicesTitle.Name = "lblInvoicesTitle";
            lblInvoicesTitle.Size = new System.Drawing.Size(210, 26);
            lblInvoicesTitle.TabIndex = 0;
            lblInvoicesTitle.Text = "الفواتير";
            lblInvoicesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cardPending
            // 
            cardPending.BackColor = System.Drawing.Color.White;
            cardPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardPending.Controls.Add(_lblPendingSubtitle);
            cardPending.Controls.Add(_lblPendingValue);
            cardPending.Controls.Add(lblPendingTitle);
            cardPending.Margin = new System.Windows.Forms.Padding(5);
            cardPending.Name = "cardPending";
            cardPending.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            cardPending.Size = new System.Drawing.Size(240, 112);
            cardPending.TabIndex = 3;
            // 
            // _lblPendingSubtitle
            // 
            _lblPendingSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblPendingSubtitle.Location = new System.Drawing.Point(14, 74);
            _lblPendingSubtitle.Name = "_lblPendingSubtitle";
            _lblPendingSubtitle.Size = new System.Drawing.Size(210, 28);
            _lblPendingSubtitle.TabIndex = 2;
            _lblPendingSubtitle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // _lblPendingValue
            // 
            _lblPendingValue.Dock = System.Windows.Forms.DockStyle.Top;
            _lblPendingValue.Location = new System.Drawing.Point(14, 36);
            _lblPendingValue.Name = "_lblPendingValue";
            _lblPendingValue.Size = new System.Drawing.Size(210, 38);
            _lblPendingValue.TabIndex = 1;
            _lblPendingValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPendingTitle
            // 
            lblPendingTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblPendingTitle.Location = new System.Drawing.Point(14, 10);
            lblPendingTitle.Name = "lblPendingTitle";
            lblPendingTitle.Size = new System.Drawing.Size(210, 26);
            lblPendingTitle.TabIndex = 0;
            lblPendingTitle.Text = "المبلغ المتبقي";
            lblPendingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // gridCard
            // 
            gridCard.BackColor = System.Drawing.Color.White;
            gridCard.Controls.Add(gridLayout);
            gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            gridCard.Location = new System.Drawing.Point(0, 296);
            gridCard.Margin = new System.Windows.Forms.Padding(0);
            gridCard.Name = "gridCard";
            gridCard.Padding = new System.Windows.Forms.Padding(14, 12, 14, 14);
            gridCard.Size = new System.Drawing.Size(1000, 404);
            gridCard.TabIndex = 2;
            // 
            // gridLayout
            // 
            gridLayout.ColumnCount = 1;
            gridLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            gridLayout.Controls.Add(headerBar, 0, 0);
            gridLayout.Controls.Add(_grid, 0, 1);
            gridLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            gridLayout.Location = new System.Drawing.Point(14, 12);
            gridLayout.Name = "gridLayout";
            gridLayout.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            gridLayout.RowCount = 2;
            gridLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            gridLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            gridLayout.Size = new System.Drawing.Size(972, 378);
            gridLayout.TabIndex = 0;
            // 
            // headerBar
            // 
            headerBar.BackColor = System.Drawing.Color.Transparent;
            headerBar.Controls.Add(_gridTitleLabel);
            headerBar.Dock = System.Windows.Forms.DockStyle.Fill;
            headerBar.Location = new System.Drawing.Point(3, 3);
            headerBar.Name = "headerBar";
            headerBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            headerBar.Size = new System.Drawing.Size(966, 28);
            headerBar.TabIndex = 0;
            // 
            // _gridTitleLabel
            // 
            _gridTitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            _gridTitleLabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            _gridTitleLabel.Location = new System.Drawing.Point(0, 0);
            _gridTitleLabel.Name = "_gridTitleLabel";
            _gridTitleLabel.Size = new System.Drawing.Size(966, 22);
            _gridTitleLabel.TabIndex = 0;
            _gridTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _grid
            // 
            _grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { studentNameColumn, classColumn, dateColumn, statusColumn });
            _grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.Dock = System.Windows.Forms.DockStyle.Fill;
            _grid.Location = new System.Drawing.Point(3, 37);
            _grid.Name = "_grid";
            _grid.RowTemplate.Height = 25;
            _grid.Size = new System.Drawing.Size(966, 338);
            _grid.TabIndex = 1;
            // 
            // studentNameColumn
            // 
            studentNameColumn.HeaderText = "اسم الطالب";
            studentNameColumn.Name = "StudentName";
            studentNameColumn.ReadOnly = true;
            // 
            // classColumn
            // 
            classColumn.HeaderText = "المرحلة / الصف الدراسي";
            classColumn.Name = "Class";
            classColumn.ReadOnly = true;
            // 
            // dateColumn
            // 
            dateColumn.HeaderText = "تاريخ التسجيل";
            dateColumn.Name = "Date";
            dateColumn.ReadOnly = true;
            // 
            // statusColumn
            // 
            statusColumn.FillWeight = 72F;
            statusColumn.HeaderText = "حالة القبول";
            statusColumn.Name = "Status";
            statusColumn.ReadOnly = true;
            // 
            // DashboardView
            // 
            Controls.Add(rootLayout);
            Name = "DashboardView";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            Size = new System.Drawing.Size(1000, 700);
            rootLayout.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            textLayout.ResumeLayout(false);
            statsPanel.ResumeLayout(false);
            statsLayout.ResumeLayout(false);
            _cardsLayout.ResumeLayout(false);
            cardStudents.ResumeLayout(false);
            cardEmployees.ResumeLayout(false);
            cardInvoices.ResumeLayout(false);
            cardPending.ResumeLayout(false);
            gridCard.ResumeLayout(false);
            gridLayout.ResumeLayout(false);
            headerBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.TableLayoutPanel headerLayout;
        private System.Windows.Forms.TableLayoutPanel textLayout;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label _lastUpdatedLabel;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.TableLayoutPanel statsLayout;
        private System.Windows.Forms.Label statsTitle;
        private System.Windows.Forms.Label _headerAmountLabel;
        private System.Windows.Forms.Label _headerRatioLabel;
        private System.Windows.Forms.FlowLayoutPanel _cardsLayout;
        private System.Windows.Forms.Panel cardStudents;
        private System.Windows.Forms.Label lblStudentsTitle;
        private System.Windows.Forms.Label _lblStudentsValue;
        private System.Windows.Forms.Label _lblStudentsSubtitle;
        private System.Windows.Forms.Panel cardEmployees;
        private System.Windows.Forms.Label lblEmployeesTitle;
        private System.Windows.Forms.Label _lblEmployeesValue;
        private System.Windows.Forms.Label _lblEmployeesSubtitle;
        private System.Windows.Forms.Panel cardInvoices;
        private System.Windows.Forms.Label lblInvoicesTitle;
        private System.Windows.Forms.Label _lblInvoicesValue;
        private System.Windows.Forms.Label _lblInvoicesSubtitle;
        private System.Windows.Forms.Panel cardPending;
        private System.Windows.Forms.Label lblPendingTitle;
        private System.Windows.Forms.Label _lblPendingValue;
        private System.Windows.Forms.Label _lblPendingSubtitle;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.TableLayoutPanel gridLayout;
        private System.Windows.Forms.Panel headerBar;
        private System.Windows.Forms.Label _gridTitleLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn classColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusColumn;
        private System.Windows.Forms.DataGridView _grid;
    }
}
