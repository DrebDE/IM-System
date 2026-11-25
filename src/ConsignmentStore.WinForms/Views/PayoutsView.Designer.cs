namespace ConsignmentStore.WinForms.Views;

partial class PayoutsView
{
    private System.ComponentModel.IContainer components = null;
    private SplitContainer splitMain = null!;
    private SplitContainer splitTop = null!;
    private GroupBox grpSellersOwed = null!;
    private Label lblNoSellersOwed = null!;
    private DataGridView gridSellersOwed = null!;
    private GroupBox grpPayoutPreview = null!;
    private Panel pnlPreviewHeader = null!;
    private Label lblSelectedSeller = null!;
    private Label lblPreviewTotal = null!;
    private Panel pnlUnpaidSalesHost = null!;
    private Label lblNoUnpaidSales = null!;
    private DataGridView gridUnpaidSales = null!;
    private Panel pnlPayoutForm = null!;
    private Label lblOutsideNote = null!;
    private Label lblPaymentMethod = null!;
    private ComboBox cmbPaymentMethod = null!;
    private Label lblReference = null!;
    private TextBox txtReference = null!;
    private Button btnRefreshPreview = null!;
    private Button btnRecordPayout = null!;
    private GroupBox grpPayoutHistory = null!;
    private Label lblNoPayoutHistory = null!;
    private DataGridView gridPayoutHistory = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        splitMain = new SplitContainer();
        splitTop = new SplitContainer();
        grpSellersOwed = new GroupBox();
        lblNoSellersOwed = new Label();
        gridSellersOwed = new DataGridView();
        grpPayoutPreview = new GroupBox();
        pnlUnpaidSalesHost = new Panel();
        lblNoUnpaidSales = new Label();
        gridUnpaidSales = new DataGridView();
        pnlPayoutForm = new Panel();
        btnRecordPayout = new Button();
        btnRefreshPreview = new Button();
        txtReference = new TextBox();
        lblReference = new Label();
        cmbPaymentMethod = new ComboBox();
        lblPaymentMethod = new Label();
        lblOutsideNote = new Label();
        pnlPreviewHeader = new Panel();
        lblPreviewTotal = new Label();
        lblSelectedSeller = new Label();
        grpPayoutHistory = new GroupBox();
        lblNoPayoutHistory = new Label();
        gridPayoutHistory = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitTop).BeginInit();
        splitTop.Panel1.SuspendLayout();
        splitTop.Panel2.SuspendLayout();
        splitTop.SuspendLayout();
        grpSellersOwed.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellersOwed).BeginInit();
        grpPayoutPreview.SuspendLayout();
        pnlUnpaidSalesHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridUnpaidSales).BeginInit();
        pnlPayoutForm.SuspendLayout();
        pnlPreviewHeader.SuspendLayout();
        grpPayoutHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPayoutHistory).BeginInit();
        SuspendLayout();

        // splitMain
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 0);
        splitMain.Name = "splitMain";
        splitMain.Orientation = Orientation.Horizontal;
        splitMain.Panel1MinSize = 270;
        splitMain.Panel2MinSize = 150;
        splitMain.Size = new Size(1000, 630);
        splitMain.SplitterDistance = 385;
        splitMain.SplitterWidth = 6;
        splitMain.TabIndex = 0;

        // splitMain.Panel1
        splitMain.Panel1.Controls.Add(splitTop);

        // splitTop
        splitTop.Dock = DockStyle.Fill;
        splitTop.Location = new Point(0, 0);
        splitTop.Name = "splitTop";
        splitTop.Panel1MinSize = 280;
        splitTop.Panel2MinSize = 420;
        splitTop.Size = new Size(1000, 385);
        splitTop.SplitterDistance = 390;
        splitTop.SplitterWidth = 6;
        splitTop.TabIndex = 0;

        // splitTop.Panel1
        splitTop.Panel1.Controls.Add(grpSellersOwed);

        // grpSellersOwed
        grpSellersOwed.Controls.Add(lblNoSellersOwed);
        grpSellersOwed.Controls.Add(gridSellersOwed);
        grpSellersOwed.Dock = DockStyle.Fill;
        grpSellersOwed.Location = new Point(0, 0);
        grpSellersOwed.Name = "grpSellersOwed";
        grpSellersOwed.Padding = new Padding(8);
        grpSellersOwed.Size = new Size(390, 385);
        grpSellersOwed.TabIndex = 0;
        grpSellersOwed.TabStop = false;
        grpSellersOwed.Text = "Sellers with Unpaid Balances (Including Inactive)";

        // gridSellersOwed
        gridSellersOwed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellersOwed.Dock = DockStyle.Fill;
        gridSellersOwed.Location = new Point(8, 24);
        gridSellersOwed.Name = "gridSellersOwed";
        gridSellersOwed.Size = new Size(374, 353);
        gridSellersOwed.TabIndex = 0;
        gridSellersOwed.SelectionChanged += GridSellersOwed_SelectionChanged;

        // lblNoSellersOwed
        lblNoSellersOwed.BackColor = Color.White;
        lblNoSellersOwed.Dock = DockStyle.Fill;
        lblNoSellersOwed.ForeColor = SystemColors.GrayText;
        lblNoSellersOwed.Location = new Point(8, 24);
        lblNoSellersOwed.Name = "lblNoSellersOwed";
        lblNoSellersOwed.Size = new Size(374, 353);
        lblNoSellersOwed.TabIndex = 1;
        lblNoSellersOwed.Text = "No sellers currently have unpaid balances.";
        lblNoSellersOwed.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellersOwed.Visible = false;

        // splitTop.Panel2
        splitTop.Panel2.Controls.Add(grpPayoutPreview);

        // grpPayoutPreview
        grpPayoutPreview.BackColor = Color.White;
        grpPayoutPreview.Controls.Add(pnlUnpaidSalesHost);
        grpPayoutPreview.Controls.Add(pnlPayoutForm);
        grpPayoutPreview.Controls.Add(pnlPreviewHeader);
        grpPayoutPreview.Dock = DockStyle.Fill;
        grpPayoutPreview.Location = new Point(0, 0);
        grpPayoutPreview.Name = "grpPayoutPreview";
        grpPayoutPreview.Padding = new Padding(8);
        grpPayoutPreview.Size = new Size(604, 385);
        grpPayoutPreview.TabIndex = 0;
        grpPayoutPreview.TabStop = false;
        grpPayoutPreview.Text = "Payout Preview & Record Payout";

        // pnlPreviewHeader
        pnlPreviewHeader.Dock = DockStyle.Top;
        pnlPreviewHeader.Location = new Point(8, 24);
        pnlPreviewHeader.Name = "pnlPreviewHeader";
        pnlPreviewHeader.Size = new Size(588, 36);
        pnlPreviewHeader.TabIndex = 0;

        // lblSelectedSeller
        lblSelectedSeller.AutoSize = true;
        lblSelectedSeller.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblSelectedSeller.Location = new Point(4, 8);
        lblSelectedSeller.Name = "lblSelectedSeller";
        lblSelectedSeller.Size = new Size(134, 19);
        lblSelectedSeller.TabIndex = 0;
        lblSelectedSeller.Text = "No seller selected";

        // lblPreviewTotal
        lblPreviewTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPreviewTotal.AutoSize = true;
        lblPreviewTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewTotal.ForeColor = Color.FromArgb(22, 101, 52);
        lblPreviewTotal.Location = new Point(430, 6);
        lblPreviewTotal.Name = "lblPreviewTotal";
        lblPreviewTotal.Size = new Size(150, 20);
        lblPreviewTotal.TabIndex = 1;
        lblPreviewTotal.Text = "Payout Total: $0.00";
        lblPreviewTotal.TextAlign = ContentAlignment.MiddleRight;

        // pnlUnpaidSalesHost
        pnlUnpaidSalesHost.Controls.Add(lblNoUnpaidSales);
        pnlUnpaidSalesHost.Controls.Add(gridUnpaidSales);
        pnlUnpaidSalesHost.Dock = DockStyle.Fill;
        pnlUnpaidSalesHost.Location = new Point(8, 60);
        pnlUnpaidSalesHost.Name = "pnlUnpaidSalesHost";
        pnlUnpaidSalesHost.Size = new Size(588, 193);
        pnlUnpaidSalesHost.TabIndex = 1;

        // gridUnpaidSales
        gridUnpaidSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridUnpaidSales.Dock = DockStyle.Fill;
        gridUnpaidSales.Location = new Point(0, 0);
        gridUnpaidSales.Name = "gridUnpaidSales";
        gridUnpaidSales.Size = new Size(588, 193);
        gridUnpaidSales.TabIndex = 0;

        // lblNoUnpaidSales
        lblNoUnpaidSales.BackColor = Color.White;
        lblNoUnpaidSales.Dock = DockStyle.Fill;
        lblNoUnpaidSales.ForeColor = SystemColors.GrayText;
        lblNoUnpaidSales.Location = new Point(0, 0);
        lblNoUnpaidSales.Name = "lblNoUnpaidSales";
        lblNoUnpaidSales.Size = new Size(588, 193);
        lblNoUnpaidSales.TabIndex = 1;
        lblNoUnpaidSales.Text = "Select a seller on the left to preview their unpaid sales.";
        lblNoUnpaidSales.TextAlign = ContentAlignment.MiddleCenter;
        lblNoUnpaidSales.Visible = false;

        // pnlPayoutForm
        pnlPayoutForm.Dock = DockStyle.Bottom;
        pnlPayoutForm.Location = new Point(8, 253);
        pnlPayoutForm.Name = "pnlPayoutForm";
        pnlPayoutForm.Size = new Size(588, 124);
        pnlPayoutForm.TabIndex = 2;

        // lblOutsideNote
        lblOutsideNote.ForeColor = SystemColors.GrayText;
        lblOutsideNote.Location = new Point(4, 6);
        lblOutsideNote.Name = "lblOutsideNote";
        lblOutsideNote.Size = new Size(578, 20);
        lblOutsideNote.TabIndex = 0;
        lblOutsideNote.Text = "Payouts record money paid outside this application and cover all currently unpaid sales with a positive share.";

        // lblPaymentMethod
        lblPaymentMethod.AutoSize = true;
        lblPaymentMethod.Location = new Point(4, 38);
        lblPaymentMethod.Name = "lblPaymentMethod";
        lblPaymentMethod.Size = new Size(105, 15);
        lblPaymentMethod.TabIndex = 1;
        lblPaymentMethod.Text = "Payment Method:*";

        // cmbPaymentMethod
        cmbPaymentMethod.FormattingEnabled = true;
        cmbPaymentMethod.Location = new Point(116, 34);
        cmbPaymentMethod.MaxLength = 40;
        cmbPaymentMethod.Name = "cmbPaymentMethod";
        cmbPaymentMethod.Size = new Size(175, 23);
        cmbPaymentMethod.TabIndex = 2;

        // lblReference
        lblReference.AutoSize = true;
        lblReference.Location = new Point(304, 38);
        lblReference.Name = "lblReference";
        lblReference.Size = new Size(97, 15);
        lblReference.TabIndex = 3;
        lblReference.Text = "Reference / Note:";

        // txtReference
        txtReference.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtReference.Location = new Point(406, 34);
        txtReference.MaxLength = 500;
        txtReference.Name = "txtReference";
        txtReference.PlaceholderText = "Optional (check #, receipt...)";
        txtReference.Size = new Size(176, 23);
        txtReference.TabIndex = 4;

        // btnRefreshPreview
        btnRefreshPreview.Location = new Point(4, 78);
        btnRefreshPreview.Name = "btnRefreshPreview";
        btnRefreshPreview.Size = new Size(124, 32);
        btnRefreshPreview.TabIndex = 5;
        btnRefreshPreview.Text = "Refresh Preview";
        btnRefreshPreview.UseVisualStyleBackColor = true;
        btnRefreshPreview.Click += BtnRefreshPreview_Click;

        // btnRecordPayout
        btnRecordPayout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRecordPayout.BackColor = Color.FromArgb(22, 101, 52);
        btnRecordPayout.FlatStyle = FlatStyle.Flat;
        btnRecordPayout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnRecordPayout.ForeColor = Color.White;
        btnRecordPayout.Location = new Point(416, 76);
        btnRecordPayout.Name = "btnRecordPayout";
        btnRecordPayout.Size = new Size(166, 34);
        btnRecordPayout.TabIndex = 6;
        btnRecordPayout.Text = "Record Payout...";
        btnRecordPayout.UseVisualStyleBackColor = false;
        btnRecordPayout.Click += BtnRecordPayout_Click;

        // splitMain.Panel2
        splitMain.Panel2.Controls.Add(grpPayoutHistory);

        // grpPayoutHistory
        grpPayoutHistory.Controls.Add(lblNoPayoutHistory);
        grpPayoutHistory.Controls.Add(gridPayoutHistory);
        grpPayoutHistory.Dock = DockStyle.Fill;
        grpPayoutHistory.Location = new Point(0, 0);
        grpPayoutHistory.Name = "grpPayoutHistory";
        grpPayoutHistory.Padding = new Padding(8);
        grpPayoutHistory.Size = new Size(1000, 239);
        grpPayoutHistory.TabIndex = 0;
        grpPayoutHistory.TabStop = false;
        grpPayoutHistory.Text = "Payout History";

        // gridPayoutHistory
        gridPayoutHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridPayoutHistory.Dock = DockStyle.Fill;
        gridPayoutHistory.Location = new Point(8, 24);
        gridPayoutHistory.Name = "gridPayoutHistory";
        gridPayoutHistory.Size = new Size(984, 207);
        gridPayoutHistory.TabIndex = 0;

        // lblNoPayoutHistory
        lblNoPayoutHistory.BackColor = Color.White;
        lblNoPayoutHistory.Dock = DockStyle.Fill;
        lblNoPayoutHistory.ForeColor = SystemColors.GrayText;
        lblNoPayoutHistory.Location = new Point(8, 24);
        lblNoPayoutHistory.Name = "lblNoPayoutHistory";
        lblNoPayoutHistory.Size = new Size(984, 207);
        lblNoPayoutHistory.TabIndex = 1;
        lblNoPayoutHistory.Text = "No payouts have been recorded yet.";
        lblNoPayoutHistory.TextAlign = ContentAlignment.MiddleCenter;
        lblNoPayoutHistory.Visible = false;

        // PayoutsView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(splitMain);
        Name = "PayoutsView";
        Size = new Size(1000, 630);
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        splitTop.Panel1.ResumeLayout(false);
        splitTop.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitTop).EndInit();
        splitTop.ResumeLayout(false);
        grpSellersOwed.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellersOwed).EndInit();
        grpPayoutPreview.ResumeLayout(false);
        pnlUnpaidSalesHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridUnpaidSales).EndInit();
        pnlPayoutForm.ResumeLayout(false);
        pnlPayoutForm.PerformLayout();
        pnlPreviewHeader.ResumeLayout(false);
        pnlPreviewHeader.PerformLayout();
        grpPayoutHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPayoutHistory).EndInit();
        ResumeLayout(false);
    }
}
