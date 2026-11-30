namespace ConsignmentStore.WinForms.Views;

partial class PayoutsView
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlLeft;
    private GroupBox grpPayoutInfo;
    private Label lblSelectedSeller;
    private Label lblPreviewTotal;
    private Label lblPaymentMethod;
    private ComboBox cmbPaymentMethod;
    private Label lblReference;
    private TextBox txtReference;
    private Label lblOutsideNote;
    private GroupBox grpActions;
    private Button btnRecordPayout;
    private Button btnRefreshPreview;
    private Panel pnlRight;
    private SplitContainer splitRight;
    private SplitContainer splitTopTables;
    private GroupBox grpSellersOwed;
    private Label lblNoSellersOwed;
    private DataGridView gridSellersOwed;
    private GroupBox grpUnpaidSales;
    private Label lblNoUnpaidSales;
    private DataGridView gridUnpaidSales;
    private GroupBox grpPayoutHistory;
    private Label lblNoPayoutHistory;
    private DataGridView gridPayoutHistory;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlLeft = new Panel();
        grpActions = new GroupBox();
        btnRefreshPreview = new Button();
        btnRecordPayout = new Button();
        grpPayoutInfo = new GroupBox();
        lblOutsideNote = new Label();
        txtReference = new TextBox();
        lblReference = new Label();
        cmbPaymentMethod = new ComboBox();
        lblPaymentMethod = new Label();
        lblPreviewTotal = new Label();
        lblSelectedSeller = new Label();
        pnlRight = new Panel();
        splitRight = new SplitContainer();
        splitTopTables = new SplitContainer();
        grpSellersOwed = new GroupBox();
        lblNoSellersOwed = new Label();
        gridSellersOwed = new DataGridView();
        grpUnpaidSales = new GroupBox();
        lblNoUnpaidSales = new Label();
        gridUnpaidSales = new DataGridView();
        grpPayoutHistory = new GroupBox();
        lblNoPayoutHistory = new Label();
        gridPayoutHistory = new DataGridView();
        pnlLeft.SuspendLayout();
        grpActions.SuspendLayout();
        grpPayoutInfo.SuspendLayout();
        pnlRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitRight).BeginInit();
        splitRight.Panel1.SuspendLayout();
        splitRight.Panel2.SuspendLayout();
        splitRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitTopTables).BeginInit();
        splitTopTables.Panel1.SuspendLayout();
        splitTopTables.Panel2.SuspendLayout();
        splitTopTables.SuspendLayout();
        grpSellersOwed.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellersOwed).BeginInit();
        grpUnpaidSales.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridUnpaidSales).BeginInit();
        grpPayoutHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPayoutHistory).BeginInit();
        SuspendLayout();

        // pnlLeft
        pnlLeft.Controls.Add(grpActions);
        pnlLeft.Controls.Add(grpPayoutInfo);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Location = new Point(0, 0);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(0, 0, 10, 0);
        pnlLeft.Size = new Size(315, 620);
        pnlLeft.TabIndex = 0;

        // grpPayoutInfo
        grpPayoutInfo.Controls.Add(lblOutsideNote);
        grpPayoutInfo.Controls.Add(txtReference);
        grpPayoutInfo.Controls.Add(lblReference);
        grpPayoutInfo.Controls.Add(cmbPaymentMethod);
        grpPayoutInfo.Controls.Add(lblPaymentMethod);
        grpPayoutInfo.Controls.Add(lblPreviewTotal);
        grpPayoutInfo.Controls.Add(lblSelectedSeller);
        grpPayoutInfo.Location = new Point(0, 4);
        grpPayoutInfo.Name = "grpPayoutInfo";
        grpPayoutInfo.Size = new Size(304, 290);
        grpPayoutInfo.TabIndex = 0;
        grpPayoutInfo.TabStop = false;
        grpPayoutInfo.Text = "Payout Information";

        // lblSelectedSeller
        lblSelectedSeller.Location = new Point(12, 24);
        lblSelectedSeller.Name = "lblSelectedSeller";
        lblSelectedSeller.Size = new Size(278, 36);
        lblSelectedSeller.TabIndex = 0;
        lblSelectedSeller.Text = "Select a seller with an unpaid balance on the right.";

        // lblPreviewTotal
        lblPreviewTotal.AutoSize = true;
        lblPreviewTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewTotal.Location = new Point(12, 66);
        lblPreviewTotal.Name = "lblPreviewTotal";
        lblPreviewTotal.Size = new Size(150, 20);
        lblPreviewTotal.TabIndex = 1;
        lblPreviewTotal.Text = "Payout Total: $0.00";

        // lblPaymentMethod
        lblPaymentMethod.AutoSize = true;
        lblPaymentMethod.Location = new Point(12, 100);
        lblPaymentMethod.Name = "lblPaymentMethod";
        lblPaymentMethod.Size = new Size(105, 15);
        lblPaymentMethod.TabIndex = 2;
        lblPaymentMethod.Text = "Payment Method:*";

        // cmbPaymentMethod
        cmbPaymentMethod.FormattingEnabled = true;
        cmbPaymentMethod.Location = new Point(12, 118);
        cmbPaymentMethod.MaxLength = 40;
        cmbPaymentMethod.Name = "cmbPaymentMethod";
        cmbPaymentMethod.Size = new Size(278, 23);
        cmbPaymentMethod.TabIndex = 3;

        // lblReference
        lblReference.AutoSize = true;
        lblReference.Location = new Point(12, 152);
        lblReference.Name = "lblReference";
        lblReference.Size = new Size(146, 15);
        lblReference.TabIndex = 4;
        lblReference.Text = "Reference / Note (optional):";

        // txtReference
        txtReference.Location = new Point(12, 170);
        txtReference.MaxLength = 500;
        txtReference.Name = "txtReference";
        txtReference.Size = new Size(278, 23);
        txtReference.TabIndex = 5;

        // lblOutsideNote
        lblOutsideNote.ForeColor = SystemColors.GrayText;
        lblOutsideNote.Location = new Point(12, 206);
        lblOutsideNote.Name = "lblOutsideNote";
        lblOutsideNote.Size = new Size(278, 72);
        lblOutsideNote.TabIndex = 6;
        lblOutsideNote.Text = "Payouts record money paid outside this application and cover all currently unpaid positive-share sales for the selected seller (including inactive sellers).";

        // grpActions
        grpActions.Controls.Add(btnRefreshPreview);
        grpActions.Controls.Add(btnRecordPayout);
        grpActions.Location = new Point(0, 302);
        grpActions.Name = "grpActions";
        grpActions.Size = new Size(304, 76);
        grpActions.TabIndex = 1;
        grpActions.TabStop = false;
        grpActions.Text = "Actions";

        // btnRecordPayout
        btnRecordPayout.Enabled = false;
        btnRecordPayout.Location = new Point(12, 24);
        btnRecordPayout.Name = "btnRecordPayout";
        btnRecordPayout.Size = new Size(134, 34);
        btnRecordPayout.TabIndex = 0;
        btnRecordPayout.Text = "Record Payout";
        btnRecordPayout.UseVisualStyleBackColor = true;
        btnRecordPayout.Click += BtnRecordPayout_Click;

        // btnRefreshPreview
        btnRefreshPreview.Location = new Point(156, 24);
        btnRefreshPreview.Name = "btnRefreshPreview";
        btnRefreshPreview.Size = new Size(134, 34);
        btnRefreshPreview.TabIndex = 1;
        btnRefreshPreview.Text = "Refresh";
        btnRefreshPreview.UseVisualStyleBackColor = true;
        btnRefreshPreview.Click += BtnRefreshPreview_Click;

        // pnlRight
        pnlRight.Controls.Add(splitRight);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(315, 0);
        pnlRight.Name = "pnlRight";
        pnlRight.Size = new Size(805, 620);
        pnlRight.TabIndex = 1;

        // splitRight
        splitRight.Dock = DockStyle.Fill;
        splitRight.Location = new Point(0, 0);
        splitRight.Name = "splitRight";
        splitRight.Orientation = Orientation.Horizontal;
        splitRight.Panel1MinSize = 220;
        splitRight.Panel2MinSize = 150;
        splitRight.Size = new Size(805, 620);
        splitRight.SplitterDistance = 370;
        splitRight.SplitterWidth = 6;
        splitRight.TabIndex = 0;

        // splitRight.Panel1
        splitRight.Panel1.Controls.Add(splitTopTables);

        // splitTopTables
        splitTopTables.Dock = DockStyle.Fill;
        splitTopTables.Location = new Point(0, 0);
        splitTopTables.Name = "splitTopTables";
        splitTopTables.Panel1MinSize = 240;
        splitTopTables.Panel2MinSize = 260;
        splitTopTables.Size = new Size(805, 370);
        splitTopTables.SplitterDistance = 370;
        splitTopTables.SplitterWidth = 6;
        splitTopTables.TabIndex = 0;

        // splitTopTables.Panel1
        splitTopTables.Panel1.Controls.Add(grpSellersOwed);

        // grpSellersOwed
        grpSellersOwed.Controls.Add(lblNoSellersOwed);
        grpSellersOwed.Controls.Add(gridSellersOwed);
        grpSellersOwed.Dock = DockStyle.Fill;
        grpSellersOwed.Location = new Point(0, 0);
        grpSellersOwed.Name = "grpSellersOwed";
        grpSellersOwed.Padding = new Padding(6);
        grpSellersOwed.Size = new Size(370, 370);
        grpSellersOwed.TabIndex = 0;
        grpSellersOwed.TabStop = false;
        grpSellersOwed.Text = "Sellers with Unpaid Balances";

        // gridSellersOwed
        gridSellersOwed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellersOwed.Dock = DockStyle.Fill;
        gridSellersOwed.Location = new Point(6, 22);
        gridSellersOwed.Name = "gridSellersOwed";
        gridSellersOwed.Size = new Size(358, 342);
        gridSellersOwed.TabIndex = 0;
        gridSellersOwed.SelectionChanged += GridSellersOwed_SelectionChanged;

        // lblNoSellersOwed
        lblNoSellersOwed.BackColor = SystemColors.Window;
        lblNoSellersOwed.Dock = DockStyle.Fill;
        lblNoSellersOwed.ForeColor = SystemColors.GrayText;
        lblNoSellersOwed.Location = new Point(6, 22);
        lblNoSellersOwed.Name = "lblNoSellersOwed";
        lblNoSellersOwed.Size = new Size(358, 342);
        lblNoSellersOwed.TabIndex = 1;
        lblNoSellersOwed.Text = "No sellers currently have unpaid balances.";
        lblNoSellersOwed.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellersOwed.Visible = false;

        // splitTopTables.Panel2
        splitTopTables.Panel2.Controls.Add(grpUnpaidSales);

        // grpUnpaidSales
        grpUnpaidSales.Controls.Add(lblNoUnpaidSales);
        grpUnpaidSales.Controls.Add(gridUnpaidSales);
        grpUnpaidSales.Dock = DockStyle.Fill;
        grpUnpaidSales.Location = new Point(0, 0);
        grpUnpaidSales.Name = "grpUnpaidSales";
        grpUnpaidSales.Padding = new Padding(6);
        grpUnpaidSales.Size = new Size(429, 370);
        grpUnpaidSales.TabIndex = 0;
        grpUnpaidSales.TabStop = false;
        grpUnpaidSales.Text = "Unpaid Sales Included in Payout";

        // gridUnpaidSales
        gridUnpaidSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridUnpaidSales.Dock = DockStyle.Fill;
        gridUnpaidSales.Location = new Point(6, 22);
        gridUnpaidSales.Name = "gridUnpaidSales";
        gridUnpaidSales.Size = new Size(417, 342);
        gridUnpaidSales.TabIndex = 0;

        // lblNoUnpaidSales
        lblNoUnpaidSales.BackColor = SystemColors.Window;
        lblNoUnpaidSales.Dock = DockStyle.Fill;
        lblNoUnpaidSales.ForeColor = SystemColors.GrayText;
        lblNoUnpaidSales.Location = new Point(6, 22);
        lblNoUnpaidSales.Name = "lblNoUnpaidSales";
        lblNoUnpaidSales.Size = new Size(417, 342);
        lblNoUnpaidSales.TabIndex = 1;
        lblNoUnpaidSales.Text = "Select a seller to preview their unpaid sales.";
        lblNoUnpaidSales.TextAlign = ContentAlignment.MiddleCenter;
        lblNoUnpaidSales.Visible = false;

        // splitRight.Panel2
        splitRight.Panel2.Controls.Add(grpPayoutHistory);

        // grpPayoutHistory
        grpPayoutHistory.Controls.Add(lblNoPayoutHistory);
        grpPayoutHistory.Controls.Add(gridPayoutHistory);
        grpPayoutHistory.Dock = DockStyle.Fill;
        grpPayoutHistory.Location = new Point(0, 0);
        grpPayoutHistory.Name = "grpPayoutHistory";
        grpPayoutHistory.Padding = new Padding(6);
        grpPayoutHistory.Size = new Size(805, 244);
        grpPayoutHistory.TabIndex = 0;
        grpPayoutHistory.TabStop = false;
        grpPayoutHistory.Text = "Payout History";

        // gridPayoutHistory
        gridPayoutHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridPayoutHistory.Dock = DockStyle.Fill;
        gridPayoutHistory.Location = new Point(6, 22);
        gridPayoutHistory.Name = "gridPayoutHistory";
        gridPayoutHistory.Size = new Size(793, 216);
        gridPayoutHistory.TabIndex = 0;

        // lblNoPayoutHistory
        lblNoPayoutHistory.BackColor = SystemColors.Window;
        lblNoPayoutHistory.Dock = DockStyle.Fill;
        lblNoPayoutHistory.ForeColor = SystemColors.GrayText;
        lblNoPayoutHistory.Location = new Point(6, 22);
        lblNoPayoutHistory.Name = "lblNoPayoutHistory";
        lblNoPayoutHistory.Size = new Size(793, 216);
        lblNoPayoutHistory.TabIndex = 1;
        lblNoPayoutHistory.Text = "No payouts have been recorded yet.";
        lblNoPayoutHistory.TextAlign = ContentAlignment.MiddleCenter;
        lblNoPayoutHistory.Visible = false;

        // PayoutsView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);
        Name = "PayoutsView";
        Size = new Size(1120, 620);
        pnlLeft.ResumeLayout(false);
        grpActions.ResumeLayout(false);
        grpPayoutInfo.ResumeLayout(false);
        grpPayoutInfo.PerformLayout();
        pnlRight.ResumeLayout(false);
        splitRight.Panel1.ResumeLayout(false);
        splitRight.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitRight).EndInit();
        splitRight.ResumeLayout(false);
        splitTopTables.Panel1.ResumeLayout(false);
        splitTopTables.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitTopTables).EndInit();
        splitTopTables.ResumeLayout(false);
        grpSellersOwed.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellersOwed).EndInit();
        grpUnpaidSales.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridUnpaidSales).EndInit();
        grpPayoutHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPayoutHistory).EndInit();
        ResumeLayout(false);
    }
}
