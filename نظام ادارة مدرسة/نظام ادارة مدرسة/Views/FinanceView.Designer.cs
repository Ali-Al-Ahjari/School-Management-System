namespace نظام_ادارة_مدرسة.Views
{
    partial class FinanceView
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FinanceView));
            lblTitle = new Label();
            cardsPanel = new TableLayoutPanel();
            pnlFees = new Panel();
            _lblTotalFees = new Label();
            lblTitleFees = new Label();
            pnlCollected = new Panel();
            _lblCollected = new Label();
            lblTitleCollected = new Label();
            pnlRemaining = new Panel();
            _lblRemaining = new Label();
            lblTitleRemaining = new Label();
            pnlReceipts = new Panel();
            _lblReceipts = new Label();
            lblTitleReceipts = new Label();
            pnlPayments = new Panel();
            _lblPayments = new Label();
            lblTitlePayments = new Label();
            gridContainer = new Panel();
            tabs = new TabControl();
            tabInstallments = new TabPage();
            _installmentsGrid = new DataGridView();
            colInstallmentNumber = new DataGridViewTextBoxColumn();
            colInstallmentStudentName = new DataGridViewTextBoxColumn();
            colInstallmentAmountDue = new DataGridViewTextBoxColumn();
            colInstallmentAmountPaid = new DataGridViewTextBoxColumn();
            colInstallmentRemaining = new DataGridViewTextBoxColumn();
            colInstallmentDueDate = new DataGridViewTextBoxColumn();
            colInstallmentLastPayment = new DataGridViewTextBoxColumn();
            colInstallmentStatus = new DataGridViewTextBoxColumn();
            tabVouchers = new TabPage();
            _vouchersGrid = new DataGridView();
            colVoucherNumber = new DataGridViewTextBoxColumn();
            colVoucherType = new DataGridViewTextBoxColumn();
            colVoucherParty = new DataGridViewTextBoxColumn();
            colVoucherDescription = new DataGridViewTextBoxColumn();
            colVoucherAmount = new DataGridViewTextBoxColumn();
            colVoucherDate = new DataGridViewTextBoxColumn();
            tabPayroll = new TabPage();
            _payrollGrid = new DataGridView();
            colPayrollNumber = new DataGridViewTextBoxColumn();
            colPayrollMonth = new DataGridViewTextBoxColumn();
            colPayrollEmployeeNumber = new DataGridViewTextBoxColumn();
            colPayrollEmployeeName = new DataGridViewTextBoxColumn();
            colPayrollJobTitle = new DataGridViewTextBoxColumn();
            colPayrollBasicSalary = new DataGridViewTextBoxColumn();
            colPayrollAllowances = new DataGridViewTextBoxColumn();
            colPayrollDeductions = new DataGridViewTextBoxColumn();
            colPayrollNetSalary = new DataGridViewTextBoxColumn();
            colPayrollCalculatedOn = new DataGridViewTextBoxColumn();
            actionBar = new Panel();
            flpActions = new FlowLayoutPanel();
            btnCalcPayroll = new Button();
            btnIssueVoucher = new Button();
            btnCollectInstallment = new Button();
            btnDefineInstallment = new Button();
            cardsPanel.SuspendLayout();
            pnlFees.SuspendLayout();
            pnlCollected.SuspendLayout();
            pnlRemaining.SuspendLayout();
            pnlReceipts.SuspendLayout();
            pnlPayments.SuspendLayout();
            gridContainer.SuspendLayout();
            tabs.SuspendLayout();
            tabInstallments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_installmentsGrid).BeginInit();
            tabVouchers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_vouchersGrid).BeginInit();
            tabPayroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_payrollGrid).BeginInit();
            actionBar.SuspendLayout();
            flpActions.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 0, 0, 20);
            lblTitle.Size = new Size(1000, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "الإدارة المالية";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardsPanel
            // 
            cardsPanel.ColumnCount = 5;
            cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            cardsPanel.Controls.Add(pnlFees, 0, 0);
            cardsPanel.Controls.Add(pnlCollected, 1, 0);
            cardsPanel.Controls.Add(pnlRemaining, 2, 0);
            cardsPanel.Controls.Add(pnlReceipts, 3, 0);
            cardsPanel.Controls.Add(pnlPayments, 4, 0);
            cardsPanel.Dock = DockStyle.Top;
            cardsPanel.Location = new Point(0, 70);
            cardsPanel.Name = "cardsPanel";
            cardsPanel.Padding = new Padding(0, 0, 0, 15);
            cardsPanel.RowCount = 1;
            cardsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardsPanel.Size = new Size(1000, 120);
            cardsPanel.TabIndex = 2;
            // 
            // pnlFees
            // 
            pnlFees.BackColor = Color.White;
            pnlFees.Controls.Add(_lblTotalFees);
            pnlFees.Controls.Add(lblTitleFees);
            pnlFees.Dock = DockStyle.Fill;
            pnlFees.Location = new Point(806, 6);
            pnlFees.Margin = new Padding(6);
            pnlFees.Name = "pnlFees";
            pnlFees.Padding = new Padding(10);
            pnlFees.Size = new Size(188, 93);
            pnlFees.TabIndex = 0;
            // 
            // _lblTotalFees
            // 
            _lblTotalFees.Dock = DockStyle.Fill;
            _lblTotalFees.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblTotalFees.ForeColor = Color.FromArgb(17, 24, 39);
            _lblTotalFees.Location = new Point(10, 40);
            _lblTotalFees.Name = "_lblTotalFees";
            _lblTotalFees.Size = new Size(168, 43);
            _lblTotalFees.TabIndex = 1;
            _lblTotalFees.Text = "0 ريال";
            _lblTotalFees.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitleFees
            // 
            lblTitleFees.Dock = DockStyle.Top;
            lblTitleFees.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblTitleFees.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitleFees.Location = new Point(10, 10);
            lblTitleFees.Name = "lblTitleFees";
            lblTitleFees.Size = new Size(168, 30);
            lblTitleFees.TabIndex = 0;
            lblTitleFees.Text = "الرسوم المحددة";
            lblTitleFees.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlCollected
            // 
            pnlCollected.BackColor = Color.White;
            pnlCollected.Controls.Add(_lblCollected);
            pnlCollected.Controls.Add(lblTitleCollected);
            pnlCollected.Dock = DockStyle.Fill;
            pnlCollected.Location = new Point(606, 6);
            pnlCollected.Margin = new Padding(6);
            pnlCollected.Name = "pnlCollected";
            pnlCollected.Padding = new Padding(10);
            pnlCollected.Size = new Size(188, 93);
            pnlCollected.TabIndex = 1;
            // 
            // _lblCollected
            // 
            _lblCollected.Dock = DockStyle.Fill;
            _lblCollected.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblCollected.ForeColor = Color.FromArgb(17, 24, 39);
            _lblCollected.Location = new Point(10, 40);
            _lblCollected.Name = "_lblCollected";
            _lblCollected.Size = new Size(168, 43);
            _lblCollected.TabIndex = 1;
            _lblCollected.Text = "0 ريال";
            _lblCollected.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitleCollected
            // 
            lblTitleCollected.Dock = DockStyle.Top;
            lblTitleCollected.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblTitleCollected.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitleCollected.Location = new Point(10, 10);
            lblTitleCollected.Name = "lblTitleCollected";
            lblTitleCollected.Size = new Size(168, 30);
            lblTitleCollected.TabIndex = 0;
            lblTitleCollected.Text = "المحصّل من الأقساط";
            lblTitleCollected.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlRemaining
            // 
            pnlRemaining.BackColor = Color.White;
            pnlRemaining.Controls.Add(_lblRemaining);
            pnlRemaining.Controls.Add(lblTitleRemaining);
            pnlRemaining.Dock = DockStyle.Fill;
            pnlRemaining.Location = new Point(406, 6);
            pnlRemaining.Margin = new Padding(6);
            pnlRemaining.Name = "pnlRemaining";
            pnlRemaining.Padding = new Padding(10);
            pnlRemaining.Size = new Size(188, 93);
            pnlRemaining.TabIndex = 2;
            // 
            // _lblRemaining
            // 
            _lblRemaining.Dock = DockStyle.Fill;
            _lblRemaining.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblRemaining.ForeColor = Color.FromArgb(17, 24, 39);
            _lblRemaining.Location = new Point(10, 40);
            _lblRemaining.Name = "_lblRemaining";
            _lblRemaining.Size = new Size(168, 43);
            _lblRemaining.TabIndex = 1;
            _lblRemaining.Text = "0 ريال";
            _lblRemaining.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitleRemaining
            // 
            lblTitleRemaining.Dock = DockStyle.Top;
            lblTitleRemaining.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblTitleRemaining.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitleRemaining.Location = new Point(10, 10);
            lblTitleRemaining.Name = "lblTitleRemaining";
            lblTitleRemaining.Size = new Size(168, 30);
            lblTitleRemaining.TabIndex = 0;
            lblTitleRemaining.Text = "المتبقي للتحصيل";
            lblTitleRemaining.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlReceipts
            // 
            pnlReceipts.BackColor = Color.White;
            pnlReceipts.Controls.Add(_lblReceipts);
            pnlReceipts.Controls.Add(lblTitleReceipts);
            pnlReceipts.Dock = DockStyle.Fill;
            pnlReceipts.Location = new Point(206, 6);
            pnlReceipts.Margin = new Padding(6);
            pnlReceipts.Name = "pnlReceipts";
            pnlReceipts.Padding = new Padding(10);
            pnlReceipts.Size = new Size(188, 93);
            pnlReceipts.TabIndex = 3;
            // 
            // _lblReceipts
            // 
            _lblReceipts.Dock = DockStyle.Fill;
            _lblReceipts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblReceipts.ForeColor = Color.FromArgb(17, 24, 39);
            _lblReceipts.Location = new Point(10, 40);
            _lblReceipts.Name = "_lblReceipts";
            _lblReceipts.Size = new Size(168, 43);
            _lblReceipts.TabIndex = 1;
            _lblReceipts.Text = "0 ريال";
            _lblReceipts.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitleReceipts
            // 
            lblTitleReceipts.Dock = DockStyle.Top;
            lblTitleReceipts.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblTitleReceipts.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitleReceipts.Location = new Point(10, 10);
            lblTitleReceipts.Name = "lblTitleReceipts";
            lblTitleReceipts.Size = new Size(168, 30);
            lblTitleReceipts.TabIndex = 0;
            lblTitleReceipts.Text = "إجمالي سندات القبض";
            lblTitleReceipts.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPayments
            // 
            pnlPayments.BackColor = Color.White;
            pnlPayments.Controls.Add(_lblPayments);
            pnlPayments.Controls.Add(lblTitlePayments);
            pnlPayments.Dock = DockStyle.Fill;
            pnlPayments.Location = new Point(6, 6);
            pnlPayments.Margin = new Padding(6);
            pnlPayments.Name = "pnlPayments";
            pnlPayments.Padding = new Padding(10);
            pnlPayments.Size = new Size(188, 93);
            pnlPayments.TabIndex = 4;
            // 
            // _lblPayments
            // 
            _lblPayments.Dock = DockStyle.Fill;
            _lblPayments.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblPayments.ForeColor = Color.FromArgb(17, 24, 39);
            _lblPayments.Location = new Point(10, 40);
            _lblPayments.Name = "_lblPayments";
            _lblPayments.Size = new Size(168, 43);
            _lblPayments.TabIndex = 1;
            _lblPayments.Text = "0 ريال";
            _lblPayments.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitlePayments
            // 
            lblTitlePayments.Dock = DockStyle.Top;
            lblTitlePayments.Font = new Font("Segoe UI Variable Display", 10.5F);
            lblTitlePayments.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitlePayments.Location = new Point(10, 10);
            lblTitlePayments.Name = "lblTitlePayments";
            lblTitlePayments.Size = new Size(168, 30);
            lblTitlePayments.TabIndex = 0;
            lblTitlePayments.Text = "إجمالي سندات الصرف";
            lblTitlePayments.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gridContainer
            // 
            gridContainer.BackColor = Color.White;
            gridContainer.Controls.Add(tabs);
            gridContainer.Dock = DockStyle.Fill;
            gridContainer.Location = new Point(0, 190);
            gridContainer.Name = "gridContainer";
            gridContainer.Padding = new Padding(15);
            gridContainer.Size = new Size(1000, 510);
            gridContainer.TabIndex = 3;
            // 
            // tabs
            // 
            tabs.Controls.Add(tabInstallments);
            tabs.Controls.Add(tabVouchers);
            tabs.Controls.Add(tabPayroll);
            tabs.Dock = DockStyle.Fill;
            tabs.Font = new Font("Segoe UI Variable Display", 10F, FontStyle.Bold);
            tabs.Location = new Point(15, 15);
            tabs.Name = "tabs";
            tabs.RightToLeft = RightToLeft.Yes;
            tabs.RightToLeftLayout = true;
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(970, 480);
            tabs.TabIndex = 0;
            // 
            // tabInstallments
            // 
            tabInstallments.BackColor = Color.White;
            tabInstallments.Controls.Add(_installmentsGrid);
            tabInstallments.Location = new Point(4, 26);
            tabInstallments.Name = "tabInstallments";
            tabInstallments.Padding = new Padding(10);
            tabInstallments.Size = new Size(962, 450);
            tabInstallments.TabIndex = 0;
            tabInstallments.Text = "الأقساط الدراسية";
            // 
            // _installmentsGrid
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _installmentsGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _installmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _installmentsGrid.BackgroundColor = Color.FromArgb(242, 244, 248);
            _installmentsGrid.BorderStyle = BorderStyle.None;
            _installmentsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _installmentsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            _installmentsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _installmentsGrid.ColumnHeadersHeight = 50;
            _installmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _installmentsGrid.Columns.AddRange(new DataGridViewColumn[] { colInstallmentNumber, colInstallmentStudentName, colInstallmentAmountDue, colInstallmentAmountPaid, colInstallmentRemaining, colInstallmentDueDate, colInstallmentLastPayment, colInstallmentStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _installmentsGrid.DefaultCellStyle = dataGridViewCellStyle3;
            _installmentsGrid.Dock = DockStyle.Fill;
            _installmentsGrid.EnableHeadersVisualStyles = false;
            _installmentsGrid.GridColor = Color.FromArgb(226, 232, 240);
            _installmentsGrid.Location = new Point(10, 10);
            _installmentsGrid.Name = "_installmentsGrid";
            _installmentsGrid.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _installmentsGrid.RowsDefaultCellStyle = dataGridViewCellStyle4;
            _installmentsGrid.RowTemplate.Height = 60;
            _installmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _installmentsGrid.ShowCellToolTips = false;
            _installmentsGrid.Size = new Size(942, 430);
            _installmentsGrid.TabIndex = 0;
            // 
            // colInstallmentNumber
            // 
            colInstallmentNumber.HeaderText = "رقم القسط";
            colInstallmentNumber.Name = "colInstallmentNumber";
            colInstallmentNumber.ReadOnly = true;
            // 
            // colInstallmentStudentName
            // 
            colInstallmentStudentName.HeaderText = "اسم الطالب";
            colInstallmentStudentName.Name = "colInstallmentStudentName";
            colInstallmentStudentName.ReadOnly = true;
            // 
            // colInstallmentAmountDue
            // 
            colInstallmentAmountDue.HeaderText = "المبلغ المستحق";
            colInstallmentAmountDue.Name = "colInstallmentAmountDue";
            colInstallmentAmountDue.ReadOnly = true;
            // 
            // colInstallmentAmountPaid
            // 
            colInstallmentAmountPaid.HeaderText = "المبلغ المسدد";
            colInstallmentAmountPaid.Name = "colInstallmentAmountPaid";
            colInstallmentAmountPaid.ReadOnly = true;
            // 
            // colInstallmentRemaining
            // 
            colInstallmentRemaining.HeaderText = "المتبقي";
            colInstallmentRemaining.Name = "colInstallmentRemaining";
            colInstallmentRemaining.ReadOnly = true;
            // 
            // colInstallmentDueDate
            // 
            colInstallmentDueDate.HeaderText = "تاريخ الاستحقاق";
            colInstallmentDueDate.Name = "colInstallmentDueDate";
            colInstallmentDueDate.ReadOnly = true;
            // 
            // colInstallmentLastPayment
            // 
            colInstallmentLastPayment.HeaderText = "تاريخ آخر سداد";
            colInstallmentLastPayment.Name = "colInstallmentLastPayment";
            colInstallmentLastPayment.ReadOnly = true;
            // 
            // colInstallmentStatus
            // 
            colInstallmentStatus.FillWeight = 82F;
            colInstallmentStatus.HeaderText = "حالة القسط";
            colInstallmentStatus.Name = "colInstallmentStatus";
            colInstallmentStatus.ReadOnly = true;
            // 
            // tabVouchers
            // 
            tabVouchers.BackColor = Color.White;
            tabVouchers.Controls.Add(_vouchersGrid);
            tabVouchers.Location = new Point(4, 26);
            tabVouchers.Name = "tabVouchers";
            tabVouchers.Padding = new Padding(10);
            tabVouchers.Size = new Size(962, 390);
            tabVouchers.TabIndex = 1;
            tabVouchers.Text = "سندات القبض والصرف";
            // 
            // _vouchersGrid
            // 
            dataGridViewCellStyle5.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _vouchersGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            _vouchersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _vouchersGrid.BackgroundColor = Color.FromArgb(242, 244, 248);
            _vouchersGrid.BorderStyle = BorderStyle.None;
            _vouchersGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _vouchersGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle6.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle6.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            _vouchersGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            _vouchersGrid.ColumnHeadersHeight = 50;
            _vouchersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _vouchersGrid.Columns.AddRange(new DataGridViewColumn[] { colVoucherNumber, colVoucherType, colVoucherParty, colVoucherDescription, colVoucherAmount, colVoucherDate });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle7.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle7.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            _vouchersGrid.DefaultCellStyle = dataGridViewCellStyle7;
            _vouchersGrid.Dock = DockStyle.Fill;
            _vouchersGrid.EnableHeadersVisualStyles = false;
            _vouchersGrid.GridColor = Color.FromArgb(226, 232, 240);
            _vouchersGrid.Location = new Point(10, 10);
            _vouchersGrid.Name = "_vouchersGrid";
            _vouchersGrid.RowHeadersVisible = false;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _vouchersGrid.RowsDefaultCellStyle = dataGridViewCellStyle8;
            _vouchersGrid.RowTemplate.Height = 60;
            _vouchersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _vouchersGrid.ShowCellToolTips = false;
            _vouchersGrid.Size = new Size(942, 370);
            _vouchersGrid.TabIndex = 0;
            // 
            // colVoucherNumber
            // 
            colVoucherNumber.HeaderText = "رقم السند";
            colVoucherNumber.Name = "colVoucherNumber";
            colVoucherNumber.ReadOnly = true;
            // 
            // colVoucherType
            // 
            colVoucherType.FillWeight = 70F;
            colVoucherType.HeaderText = "نوع السند";
            colVoucherType.Name = "colVoucherType";
            colVoucherType.ReadOnly = true;
            // 
            // colVoucherParty
            // 
            colVoucherParty.HeaderText = "الجهة / المستفيد";
            colVoucherParty.Name = "colVoucherParty";
            colVoucherParty.ReadOnly = true;
            // 
            // colVoucherDescription
            // 
            colVoucherDescription.HeaderText = "البيان";
            colVoucherDescription.Name = "colVoucherDescription";
            colVoucherDescription.ReadOnly = true;
            // 
            // colVoucherAmount
            // 
            colVoucherAmount.HeaderText = "المبلغ";
            colVoucherAmount.Name = "colVoucherAmount";
            colVoucherAmount.ReadOnly = true;
            // 
            // colVoucherDate
            // 
            colVoucherDate.HeaderText = "تاريخ السند";
            colVoucherDate.Name = "colVoucherDate";
            colVoucherDate.ReadOnly = true;
            // 
            // tabPayroll
            // 
            tabPayroll.BackColor = Color.White;
            tabPayroll.Controls.Add(_payrollGrid);
            tabPayroll.Location = new Point(4, 26);
            tabPayroll.Name = "tabPayroll";
            tabPayroll.Padding = new Padding(10);
            tabPayroll.Size = new Size(962, 390);
            tabPayroll.TabIndex = 2;
            tabPayroll.Text = "مسير الرواتب";
            // 
            // _payrollGrid
            // 
            dataGridViewCellStyle9.BackColor = Color.FromArgb(237, 240, 246);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _payrollGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            _payrollGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _payrollGrid.BackgroundColor = Color.FromArgb(242, 244, 248);
            _payrollGrid.BorderStyle = BorderStyle.None;
            _payrollGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _payrollGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle10.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle10.Padding = new Padding(12, 10, 12, 10);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(233, 236, 242);
            dataGridViewCellStyle10.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
            _payrollGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            _payrollGrid.ColumnHeadersHeight = 50;
            _payrollGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _payrollGrid.Columns.AddRange(new DataGridViewColumn[] { colPayrollNumber, colPayrollMonth, colPayrollEmployeeNumber, colPayrollEmployeeName, colPayrollJobTitle, colPayrollBasicSalary, colPayrollAllowances, colPayrollDeductions, colPayrollNetSalary, colPayrollCalculatedOn });
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle11.Font = new Font("Segoe UI Variable Display", 10.5F);
            dataGridViewCellStyle11.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle11.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle11.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.False;
            _payrollGrid.DefaultCellStyle = dataGridViewCellStyle11;
            _payrollGrid.Dock = DockStyle.Fill;
            _payrollGrid.EnableHeadersVisualStyles = false;
            _payrollGrid.GridColor = Color.FromArgb(226, 232, 240);
            _payrollGrid.Location = new Point(10, 10);
            _payrollGrid.Name = "_payrollGrid";
            _payrollGrid.RowHeadersVisible = false;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(242, 244, 248);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(211, 219, 233);
            dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _payrollGrid.RowsDefaultCellStyle = dataGridViewCellStyle12;
            _payrollGrid.RowTemplate.Height = 60;
            _payrollGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _payrollGrid.ShowCellToolTips = false;
            _payrollGrid.Size = new Size(942, 370);
            _payrollGrid.TabIndex = 0;
            // 
            // colPayrollNumber
            // 
            colPayrollNumber.HeaderText = "رقم المسير";
            colPayrollNumber.Name = "colPayrollNumber";
            colPayrollNumber.ReadOnly = true;
            // 
            // colPayrollMonth
            // 
            colPayrollMonth.HeaderText = "شهر المسير";
            colPayrollMonth.Name = "colPayrollMonth";
            colPayrollMonth.ReadOnly = true;
            // 
            // colPayrollEmployeeNumber
            // 
            colPayrollEmployeeNumber.HeaderText = "الرقم الوظيفي";
            colPayrollEmployeeNumber.Name = "colPayrollEmployeeNumber";
            colPayrollEmployeeNumber.ReadOnly = true;
            // 
            // colPayrollEmployeeName
            // 
            colPayrollEmployeeName.HeaderText = "اسم الموظف";
            colPayrollEmployeeName.Name = "colPayrollEmployeeName";
            colPayrollEmployeeName.ReadOnly = true;
            // 
            // colPayrollJobTitle
            // 
            colPayrollJobTitle.HeaderText = "المسمى الوظيفي";
            colPayrollJobTitle.Name = "colPayrollJobTitle";
            colPayrollJobTitle.ReadOnly = true;
            // 
            // colPayrollBasicSalary
            // 
            colPayrollBasicSalary.HeaderText = "الراتب الأساسي";
            colPayrollBasicSalary.Name = "colPayrollBasicSalary";
            colPayrollBasicSalary.ReadOnly = true;
            // 
            // colPayrollAllowances
            // 
            colPayrollAllowances.HeaderText = "البدلات";
            colPayrollAllowances.Name = "colPayrollAllowances";
            colPayrollAllowances.ReadOnly = true;
            // 
            // colPayrollDeductions
            // 
            colPayrollDeductions.HeaderText = "الاستقطاعات";
            colPayrollDeductions.Name = "colPayrollDeductions";
            colPayrollDeductions.ReadOnly = true;
            // 
            // colPayrollNetSalary
            // 
            colPayrollNetSalary.HeaderText = "صافي الراتب";
            colPayrollNetSalary.Name = "colPayrollNetSalary";
            colPayrollNetSalary.ReadOnly = true;
            // 
            // colPayrollCalculatedOn
            // 
            colPayrollCalculatedOn.HeaderText = "تاريخ احتساب المسير";
            colPayrollCalculatedOn.Name = "colPayrollCalculatedOn";
            colPayrollCalculatedOn.ReadOnly = true;
            // 
            // actionBar
            // 
            actionBar.Controls.Add(flpActions);
            actionBar.Dock = DockStyle.Top;
            actionBar.Location = new Point(0, 190);
            actionBar.Name = "actionBar";
            actionBar.Padding = new Padding(0, 10, 0, 0);
            actionBar.Size = new Size(1000, 60);
            actionBar.TabIndex = 5;
            // 
            // flpActions
            // 
            flpActions.AutoScroll = true;
            flpActions.Controls.Add(btnCalcPayroll);
            flpActions.Controls.Add(btnIssueVoucher);
            flpActions.Controls.Add(btnCollectInstallment);
            flpActions.Controls.Add(btnDefineInstallment);
            flpActions.Dock = DockStyle.Fill;
            flpActions.FlowDirection = FlowDirection.RightToLeft;
            flpActions.Location = new Point(0, 10);
            flpActions.Margin = new Padding(0);
            flpActions.Name = "flpActions";
            flpActions.Size = new Size(1000, 50);
            flpActions.TabIndex = 0;
            flpActions.WrapContents = false;
            // 
            // btnCalcPayroll
            // 
            btnCalcPayroll.BackColor = Color.FromArgb(79, 70, 229);
            btnCalcPayroll.Cursor = Cursors.Hand;
            btnCalcPayroll.FlatAppearance.BorderSize = 0;
            btnCalcPayroll.FlatAppearance.MouseDownBackColor = Color.FromArgb(53, 44, 203);
            btnCalcPayroll.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 56, 215);
            btnCalcPayroll.FlatStyle = FlatStyle.Flat;
            btnCalcPayroll.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnCalcPayroll.ForeColor = Color.White;
            btnCalcPayroll.Image = (Image)resources.GetObject("btnCalcPayroll.Image");
            btnCalcPayroll.ImageAlign = ContentAlignment.MiddleLeft;
            btnCalcPayroll.Location = new Point(0, 0);
            btnCalcPayroll.Margin = new Padding(8, 0, 0, 0);
            btnCalcPayroll.Name = "btnCalcPayroll";
            btnCalcPayroll.Padding = new Padding(12, 0, 12, 0);
            btnCalcPayroll.Size = new Size(184, 45);
            btnCalcPayroll.TabIndex = 0;
            btnCalcPayroll.Text = "احتساب الرواتب";
            btnCalcPayroll.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCalcPayroll.UseVisualStyleBackColor = false;
            btnCalcPayroll.Click += BtnCalcPayroll_Click;
            // 
            // btnIssueVoucher
            // 
            btnIssueVoucher.BackColor = Color.FromArgb(14, 116, 144);
            btnIssueVoucher.Cursor = Cursors.Hand;
            btnIssueVoucher.DialogResult = DialogResult.OK;
            btnIssueVoucher.FlatAppearance.BorderSize = 0;
            btnIssueVoucher.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 90, 118);
            btnIssueVoucher.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 102, 130);
            btnIssueVoucher.FlatStyle = FlatStyle.Flat;
            btnIssueVoucher.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnIssueVoucher.ForeColor = Color.White;
            btnIssueVoucher.Image = (Image)resources.GetObject("btnIssueVoucher.Image");
            btnIssueVoucher.ImageAlign = ContentAlignment.MiddleLeft;
            btnIssueVoucher.Location = new Point(192, 0);
            btnIssueVoucher.Margin = new Padding(8, 0, 0, 0);
            btnIssueVoucher.Name = "btnIssueVoucher";
            btnIssueVoucher.Padding = new Padding(12, 0, 12, 0);
            btnIssueVoucher.Size = new Size(160, 45);
            btnIssueVoucher.TabIndex = 1;
            btnIssueVoucher.Text = "إصدار سند";
            btnIssueVoucher.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnIssueVoucher.UseVisualStyleBackColor = false;
            btnIssueVoucher.Click += BtnIssueVoucher_Click;
            // 
            // btnCollectInstallment
            // 
            btnCollectInstallment.BackColor = Color.FromArgb(16, 185, 129);
            btnCollectInstallment.Cursor = Cursors.Hand;
            btnCollectInstallment.FlatAppearance.BorderSize = 0;
            btnCollectInstallment.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 159, 103);
            btnCollectInstallment.FlatAppearance.MouseOverBackColor = Color.FromArgb(2, 171, 115);
            btnCollectInstallment.FlatStyle = FlatStyle.Flat;
            btnCollectInstallment.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnCollectInstallment.ForeColor = Color.White;
            btnCollectInstallment.Image = (Image)resources.GetObject("btnCollectInstallment.Image");
            btnCollectInstallment.ImageAlign = ContentAlignment.MiddleLeft;
            btnCollectInstallment.Location = new Point(360, 0);
            btnCollectInstallment.Margin = new Padding(8, 0, 0, 0);
            btnCollectInstallment.Name = "btnCollectInstallment";
            btnCollectInstallment.Padding = new Padding(12, 0, 12, 0);
            btnCollectInstallment.Size = new Size(160, 45);
            btnCollectInstallment.TabIndex = 2;
            btnCollectInstallment.Text = "تحصيل قسط";
            btnCollectInstallment.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCollectInstallment.UseVisualStyleBackColor = false;
            btnCollectInstallment.Click += BtnCollectInstallment_Click;
            // 
            // btnDefineInstallment
            // 
            btnDefineInstallment.BackColor = Color.FromArgb(245, 158, 11);
            btnDefineInstallment.Cursor = Cursors.Hand;
            btnDefineInstallment.FlatAppearance.BorderSize = 0;
            btnDefineInstallment.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 132, 0);
            btnDefineInstallment.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 144, 0);
            btnDefineInstallment.FlatStyle = FlatStyle.Flat;
            btnDefineInstallment.Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold);
            btnDefineInstallment.ForeColor = Color.White;
            btnDefineInstallment.Image = (Image)resources.GetObject("btnDefineInstallment.Image");
            btnDefineInstallment.ImageAlign = ContentAlignment.MiddleLeft;
            btnDefineInstallment.Location = new Point(528, 0);
            btnDefineInstallment.Margin = new Padding(8, 0, 0, 0);
            btnDefineInstallment.Name = "btnDefineInstallment";
            btnDefineInstallment.Padding = new Padding(12, 0, 12, 0);
            btnDefineInstallment.Size = new Size(160, 45);
            btnDefineInstallment.TabIndex = 3;
            btnDefineInstallment.Text = "تحديد قسط";
            btnDefineInstallment.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDefineInstallment.UseVisualStyleBackColor = false;
            btnDefineInstallment.Click += BtnDefineInstallment_Click;
            // 
            // FinanceView
            // 
            Controls.Add(actionBar);
            Controls.Add(gridContainer);
            Controls.Add(cardsPanel);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "FinanceView";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1000, 700);
            cardsPanel.ResumeLayout(false);
            pnlFees.ResumeLayout(false);
            pnlCollected.ResumeLayout(false);
            pnlRemaining.ResumeLayout(false);
            pnlReceipts.ResumeLayout(false);
            pnlPayments.ResumeLayout(false);
            gridContainer.ResumeLayout(false);
            tabs.ResumeLayout(false);
            tabInstallments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_installmentsGrid).EndInit();
            tabVouchers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_vouchersGrid).EndInit();
            tabPayroll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_payrollGrid).EndInit();
            actionBar.ResumeLayout(false);
            flpActions.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TableLayoutPanel cardsPanel;
        private System.Windows.Forms.Panel pnlFees;
        private System.Windows.Forms.Label lblTitleFees;
        private System.Windows.Forms.Label _lblTotalFees;
        private System.Windows.Forms.Panel pnlCollected;
        private System.Windows.Forms.Label _lblCollected;
        private System.Windows.Forms.Label lblTitleCollected;
        private System.Windows.Forms.Panel pnlRemaining;
        private System.Windows.Forms.Label _lblRemaining;
        private System.Windows.Forms.Label lblTitleRemaining;
        private System.Windows.Forms.Panel pnlReceipts;
        private System.Windows.Forms.Label _lblReceipts;
        private System.Windows.Forms.Label lblTitleReceipts;
        private System.Windows.Forms.Panel pnlPayments;
        private System.Windows.Forms.Label _lblPayments;
        private System.Windows.Forms.Label lblTitlePayments;
        private System.Windows.Forms.Panel gridContainer;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabInstallments;
        private DataGridViewTextBoxColumn colInstallmentNumber;
        private DataGridViewTextBoxColumn colInstallmentStudentName;
        private DataGridViewTextBoxColumn colInstallmentAmountDue;
        private DataGridViewTextBoxColumn colInstallmentAmountPaid;
        private DataGridViewTextBoxColumn colInstallmentRemaining;
        private DataGridViewTextBoxColumn colInstallmentDueDate;
        private DataGridViewTextBoxColumn colInstallmentLastPayment;
        private DataGridViewTextBoxColumn colInstallmentStatus;
        private System.Windows.Forms.DataGridView _installmentsGrid;
        private System.Windows.Forms.TabPage tabVouchers;
        private DataGridViewTextBoxColumn colVoucherNumber;
        private DataGridViewTextBoxColumn colVoucherType;
        private DataGridViewTextBoxColumn colVoucherParty;
        private DataGridViewTextBoxColumn colVoucherDescription;
        private DataGridViewTextBoxColumn colVoucherAmount;
        private DataGridViewTextBoxColumn colVoucherDate;
        private System.Windows.Forms.DataGridView _vouchersGrid;
        private System.Windows.Forms.TabPage tabPayroll;
        private DataGridViewTextBoxColumn colPayrollNumber;
        private DataGridViewTextBoxColumn colPayrollMonth;
        private DataGridViewTextBoxColumn colPayrollEmployeeNumber;
        private DataGridViewTextBoxColumn colPayrollEmployeeName;
        private DataGridViewTextBoxColumn colPayrollJobTitle;
        private DataGridViewTextBoxColumn colPayrollBasicSalary;
        private DataGridViewTextBoxColumn colPayrollAllowances;
        private DataGridViewTextBoxColumn colPayrollDeductions;
        private DataGridViewTextBoxColumn colPayrollNetSalary;
        private DataGridViewTextBoxColumn colPayrollCalculatedOn;
        private System.Windows.Forms.DataGridView _payrollGrid;
        private Panel actionBar;
        private FlowLayoutPanel flpActions;
        private Button btnCalcPayroll;
        private Button btnIssueVoucher;
        private Button btnCollectInstallment;
        private Button btnDefineInstallment;
    }
}
