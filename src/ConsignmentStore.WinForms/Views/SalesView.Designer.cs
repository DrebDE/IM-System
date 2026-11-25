namespace ConsignmentStore.WinForms.Views;

partial class SalesView
{
    private System.ComponentModel.IContainer components = null;
    private SplitContainer splitSales = null!;
    private GroupBox grpRecordSale = null!;
    private Label lblFindCode = null!;
    private TextBox txtFindCode = null!;
    private Button btnFindCode = null!;
    private Label lblSelectItem = null!;
    private ComboBox cmbAvailableItems = null!;
    private Button btnRefreshAvailable = null!;
    private Label lblItemDetails = null!;
    private Label lblActualPrice = null!;
    private TextBox txtActualPrice = null!;
    private Label lblPriceHint = null!;
    private Panel pnlPreview = null!;
    private Label lblPreviewHeader = null!;
    private Label lblPreviewPriceCaption = null!;
    private Label lblPreviewPrice = null!;
    private Label lblPreviewRateCaption = null!;
    private Label lblPreviewRate = null!;
    private Label lblPreviewCommissionCaption = null!;
    private Label lblPreviewCommission = null!;
    private Label lblPreviewSellerShareCaption = null!;
    private Label lblPreviewSellerShare = null!;
    private Label lblPreviewStatus = null!;
    private Button btnRecordSale = null!;
    private GroupBox grpHistory = null!;
    private Panel pnlHistoryFilters = null!;
    private CheckBox chkFilterDates = null!;
    private Label lblFrom = null!;
    private DateTimePicker dtpFrom = null!;
    private Label lblTo = null!;
    private DateTimePicker dtpTo = null!;
    private Label lblHistorySeller = null!;
    private ComboBox cmbHistorySeller = null!;
    private Label lblHistoryItem = null!;
    private TextBox txtHistoryItem = null!;
    private Button btnSearchHistory = null!;
    private Button btnClearHistory = null!;
    private Label lblHistoryTotals = null!;
    private Panel pnlHistoryGridHost = null!;
    private Label lblNoHistory = null!;
    private DataGridView gridSalesHistory = null!;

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
        splitSales = new SplitContainer();
        grpRecordSale = new GroupBox();
        btnRecordSale = new Button();
        pnlPreview = new Panel();
        lblPreviewStatus = new Label();
        lblPreviewSellerShare = new Label();
        lblPreviewSellerShareCaption = new Label();
        lblPreviewCommission = new Label();
        lblPreviewCommissionCaption = new Label();
        lblPreviewRate = new Label();
        lblPreviewRateCaption = new Label();
        lblPreviewPrice = new Label();
        lblPreviewPriceCaption = new Label();
        lblPreviewHeader = new Label();
        lblPriceHint = new Label();
        txtActualPrice = new TextBox();
        lblActualPrice = new Label();
        lblItemDetails = new Label();
        btnRefreshAvailable = new Button();
        cmbAvailableItems = new ComboBox();
        lblSelectItem = new Label();
        btnFindCode = new Button();
        txtFindCode = new TextBox();
        lblFindCode = new Label();
        grpHistory = new GroupBox();
        pnlHistoryGridHost = new Panel();
        lblNoHistory = new Label();
        gridSalesHistory = new DataGridView();
        pnlHistoryFilters = new Panel();
        lblHistoryTotals = new Label();
        btnClearHistory = new Button();
        btnSearchHistory = new Button();
        txtHistoryItem = new TextBox();
        lblHistoryItem = new Label();
        cmbHistorySeller = new ComboBox();
        lblHistorySeller = new Label();
        dtpTo = new DateTimePicker();
        lblTo = new Label();
        dtpFrom = new DateTimePicker();
        lblFrom = new Label();
        chkFilterDates = new CheckBox();
        ((System.ComponentModel.ISupportInitialize)splitSales).BeginInit();
        splitSales.Panel1.SuspendLayout();
        splitSales.Panel2.SuspendLayout();
        splitSales.SuspendLayout();
        grpRecordSale.SuspendLayout();
        pnlPreview.SuspendLayout();
        grpHistory.SuspendLayout();
        pnlHistoryGridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSalesHistory).BeginInit();
        pnlHistoryFilters.SuspendLayout();
        SuspendLayout();

        // splitSales
        splitSales.Dock = DockStyle.Fill;
        splitSales.Location = new Point(0, 0);
        splitSales.Name = "splitSales";
        splitSales.Orientation = Orientation.Horizontal;
        splitSales.Panel1MinSize = 210;
        splitSales.Panel2MinSize = 220;
        splitSales.Size = new Size(1000, 630);
        splitSales.SplitterDistance = 242;
        splitSales.SplitterWidth = 6;
        splitSales.TabIndex = 0;

        // splitSales.Panel1
        splitSales.Panel1.Controls.Add(grpRecordSale);

        // grpRecordSale
        grpRecordSale.BackColor = Color.White;
        grpRecordSale.Controls.Add(btnRecordSale);
        grpRecordSale.Controls.Add(pnlPreview);
        grpRecordSale.Controls.Add(lblPriceHint);
        grpRecordSale.Controls.Add(txtActualPrice);
        grpRecordSale.Controls.Add(lblActualPrice);
        grpRecordSale.Controls.Add(lblItemDetails);
        grpRecordSale.Controls.Add(btnRefreshAvailable);
        grpRecordSale.Controls.Add(cmbAvailableItems);
        grpRecordSale.Controls.Add(lblSelectItem);
        grpRecordSale.Controls.Add(btnFindCode);
        grpRecordSale.Controls.Add(txtFindCode);
        grpRecordSale.Controls.Add(lblFindCode);
        grpRecordSale.Dock = DockStyle.Fill;
        grpRecordSale.Location = new Point(0, 0);
        grpRecordSale.Name = "grpRecordSale";
        grpRecordSale.Size = new Size(1000, 242);
        grpRecordSale.TabIndex = 0;
        grpRecordSale.TabStop = false;
        grpRecordSale.Text = "Record a Sale";

        // lblFindCode
        lblFindCode.AutoSize = true;
        lblFindCode.Location = new Point(14, 28);
        lblFindCode.Name = "lblFindCode";
        lblFindCode.Size = new Size(104, 15);
        lblFindCode.TabIndex = 0;
        lblFindCode.Text = "Find by Item Code:";

        // txtFindCode
        txtFindCode.Location = new Point(132, 24);
        txtFindCode.Name = "txtFindCode";
        txtFindCode.PlaceholderText = "Enter item code...";
        txtFindCode.Size = new Size(165, 23);
        txtFindCode.TabIndex = 1;
        txtFindCode.KeyDown += TxtFindCode_KeyDown;

        // btnFindCode
        btnFindCode.Location = new Point(303, 22);
        btnFindCode.Name = "btnFindCode";
        btnFindCode.Size = new Size(76, 27);
        btnFindCode.TabIndex = 2;
        btnFindCode.Text = "Find";
        btnFindCode.UseVisualStyleBackColor = true;
        btnFindCode.Click += BtnFindCode_Click;

        // lblSelectItem
        lblSelectItem.AutoSize = true;
        lblSelectItem.Location = new Point(14, 64);
        lblSelectItem.Name = "lblSelectItem";
        lblSelectItem.Size = new Size(88, 15);
        lblSelectItem.TabIndex = 3;
        lblSelectItem.Text = "Available Item:";

        // cmbAvailableItems
        cmbAvailableItems.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAvailableItems.FormattingEnabled = true;
        cmbAvailableItems.Location = new Point(132, 60);
        cmbAvailableItems.Name = "cmbAvailableItems";
        cmbAvailableItems.Size = new Size(340, 23);
        cmbAvailableItems.TabIndex = 4;
        cmbAvailableItems.SelectedIndexChanged += CmbAvailableItems_SelectedIndexChanged;

        // btnRefreshAvailable
        btnRefreshAvailable.Location = new Point(478, 58);
        btnRefreshAvailable.Name = "btnRefreshAvailable";
        btnRefreshAvailable.Size = new Size(78, 27);
        btnRefreshAvailable.TabIndex = 5;
        btnRefreshAvailable.Text = "Refresh";
        btnRefreshAvailable.UseVisualStyleBackColor = true;
        btnRefreshAvailable.Click += BtnRefreshAvailable_Click;

        // lblItemDetails
        lblItemDetails.ForeColor = Color.FromArgb(71, 85, 105);
        lblItemDetails.Location = new Point(132, 92);
        lblItemDetails.Name = "lblItemDetails";
        lblItemDetails.Size = new Size(424, 38);
        lblItemDetails.TabIndex = 6;
        lblItemDetails.Text = "Select an available item or find one by item code.";

        // lblActualPrice
        lblActualPrice.AutoSize = true;
        lblActualPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblActualPrice.Location = new Point(14, 144);
        lblActualPrice.Name = "lblActualPrice";
        lblActualPrice.Size = new Size(112, 15);
        lblActualPrice.TabIndex = 7;
        lblActualPrice.Text = "Actual Sale Price ($):";

        // txtActualPrice
        txtActualPrice.Location = new Point(132, 140);
        txtActualPrice.MaxLength = 16;
        txtActualPrice.Name = "txtActualPrice";
        txtActualPrice.Size = new Size(135, 23);
        txtActualPrice.TabIndex = 8;
        txtActualPrice.TextChanged += TxtActualPrice_TextChanged;

        // lblPriceHint
        lblPriceHint.AutoSize = true;
        lblPriceHint.ForeColor = SystemColors.GrayText;
        lblPriceHint.Location = new Point(275, 144);
        lblPriceHint.Name = "lblPriceHint";
        lblPriceHint.Size = new Size(218, 15);
        lblPriceHint.TabIndex = 9;
        lblPriceHint.Text = "Prefilled from asking price; editable USD";

        // pnlPreview
        pnlPreview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlPreview.BackColor = Color.FromArgb(248, 250, 252);
        pnlPreview.BorderStyle = BorderStyle.FixedSingle;
        pnlPreview.Controls.Add(lblPreviewStatus);
        pnlPreview.Controls.Add(lblPreviewSellerShare);
        pnlPreview.Controls.Add(lblPreviewSellerShareCaption);
        pnlPreview.Controls.Add(lblPreviewCommission);
        pnlPreview.Controls.Add(lblPreviewCommissionCaption);
        pnlPreview.Controls.Add(lblPreviewRate);
        pnlPreview.Controls.Add(lblPreviewRateCaption);
        pnlPreview.Controls.Add(lblPreviewPrice);
        pnlPreview.Controls.Add(lblPreviewPriceCaption);
        pnlPreview.Controls.Add(lblPreviewHeader);
        pnlPreview.Location = new Point(575, 22);
        pnlPreview.Name = "pnlPreview";
        pnlPreview.Size = new Size(408, 162);
        pnlPreview.TabIndex = 10;

        // lblPreviewHeader
        lblPreviewHeader.AutoSize = true;
        lblPreviewHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewHeader.Location = new Point(12, 10);
        lblPreviewHeader.Name = "lblPreviewHeader";
        lblPreviewHeader.Size = new Size(126, 17);
        lblPreviewHeader.TabIndex = 0;
        lblPreviewHeader.Text = "Sale Preview (USD)";

        // lblPreviewPriceCaption
        lblPreviewPriceCaption.AutoSize = true;
        lblPreviewPriceCaption.Location = new Point(12, 38);
        lblPreviewPriceCaption.Name = "lblPreviewPriceCaption";
        lblPreviewPriceCaption.Size = new Size(62, 15);
        lblPreviewPriceCaption.TabIndex = 1;
        lblPreviewPriceCaption.Text = "Sale Price:";

        // lblPreviewPrice
        lblPreviewPrice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPreviewPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewPrice.Location = new Point(220, 38);
        lblPreviewPrice.Name = "lblPreviewPrice";
        lblPreviewPrice.Size = new Size(172, 17);
        lblPreviewPrice.TabIndex = 2;
        lblPreviewPrice.Text = "-";
        lblPreviewPrice.TextAlign = ContentAlignment.MiddleRight;

        // lblPreviewRateCaption
        lblPreviewRateCaption.AutoSize = true;
        lblPreviewRateCaption.Location = new Point(12, 62);
        lblPreviewRateCaption.Name = "lblPreviewRateCaption";
        lblPreviewRateCaption.Size = new Size(102, 15);
        lblPreviewRateCaption.TabIndex = 3;
        lblPreviewRateCaption.Text = "Commission Rate:";

        // lblPreviewRate
        lblPreviewRate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPreviewRate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewRate.Location = new Point(220, 62);
        lblPreviewRate.Name = "lblPreviewRate";
        lblPreviewRate.Size = new Size(172, 17);
        lblPreviewRate.TabIndex = 4;
        lblPreviewRate.Text = "-";
        lblPreviewRate.TextAlign = ContentAlignment.MiddleRight;

        // lblPreviewCommissionCaption
        lblPreviewCommissionCaption.AutoSize = true;
        lblPreviewCommissionCaption.Location = new Point(12, 86);
        lblPreviewCommissionCaption.Name = "lblPreviewCommissionCaption";
        lblPreviewCommissionCaption.Size = new Size(105, 15);
        lblPreviewCommissionCaption.TabIndex = 5;
        lblPreviewCommissionCaption.Text = "Store Commission:";

        // lblPreviewCommission
        lblPreviewCommission.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPreviewCommission.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewCommission.ForeColor = Color.FromArgb(30, 64, 175);
        lblPreviewCommission.Location = new Point(220, 86);
        lblPreviewCommission.Name = "lblPreviewCommission";
        lblPreviewCommission.Size = new Size(172, 17);
        lblPreviewCommission.TabIndex = 6;
        lblPreviewCommission.Text = "-";
        lblPreviewCommission.TextAlign = ContentAlignment.MiddleRight;

        // lblPreviewSellerShareCaption
        lblPreviewSellerShareCaption.AutoSize = true;
        lblPreviewSellerShareCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewSellerShareCaption.Location = new Point(12, 112);
        lblPreviewSellerShareCaption.Name = "lblPreviewSellerShareCaption";
        lblPreviewSellerShareCaption.Size = new Size(88, 17);
        lblPreviewSellerShareCaption.TabIndex = 7;
        lblPreviewSellerShareCaption.Text = "Seller Share:";

        // lblPreviewSellerShare
        lblPreviewSellerShare.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPreviewSellerShare.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewSellerShare.ForeColor = Color.FromArgb(22, 101, 52);
        lblPreviewSellerShare.Location = new Point(220, 110);
        lblPreviewSellerShare.Name = "lblPreviewSellerShare";
        lblPreviewSellerShare.Size = new Size(172, 20);
        lblPreviewSellerShare.TabIndex = 8;
        lblPreviewSellerShare.Text = "-";
        lblPreviewSellerShare.TextAlign = ContentAlignment.MiddleRight;

        // lblPreviewStatus
        lblPreviewStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblPreviewStatus.ForeColor = Color.FromArgb(180, 83, 9);
        lblPreviewStatus.Location = new Point(12, 136);
        lblPreviewStatus.Name = "lblPreviewStatus";
        lblPreviewStatus.Size = new Size(382, 20);
        lblPreviewStatus.TabIndex = 9;
        lblPreviewStatus.Text = string.Empty;

        // btnRecordSale
        btnRecordSale.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRecordSale.BackColor = Color.FromArgb(37, 99, 235);
        btnRecordSale.FlatStyle = FlatStyle.Flat;
        btnRecordSale.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnRecordSale.ForeColor = Color.White;
        btnRecordSale.Location = new Point(823, 192);
        btnRecordSale.Name = "btnRecordSale";
        btnRecordSale.Size = new Size(160, 34);
        btnRecordSale.TabIndex = 11;
        btnRecordSale.Text = "Record Sale...";
        btnRecordSale.UseVisualStyleBackColor = false;
        btnRecordSale.Click += BtnRecordSale_Click;

        // splitSales.Panel2
        splitSales.Panel2.Controls.Add(grpHistory);

        // grpHistory
        grpHistory.Controls.Add(pnlHistoryGridHost);
        grpHistory.Controls.Add(pnlHistoryFilters);
        grpHistory.Dock = DockStyle.Fill;
        grpHistory.Location = new Point(0, 0);
        grpHistory.Name = "grpHistory";
        grpHistory.Padding = new Padding(8);
        grpHistory.Size = new Size(1000, 382);
        grpHistory.TabIndex = 0;
        grpHistory.TabStop = false;
        grpHistory.Text = "Sales History";

        // pnlHistoryFilters
        pnlHistoryFilters.Controls.Add(lblHistoryTotals);
        pnlHistoryFilters.Controls.Add(btnClearHistory);
        pnlHistoryFilters.Controls.Add(btnSearchHistory);
        pnlHistoryFilters.Controls.Add(txtHistoryItem);
        pnlHistoryFilters.Controls.Add(lblHistoryItem);
        pnlHistoryFilters.Controls.Add(cmbHistorySeller);
        pnlHistoryFilters.Controls.Add(lblHistorySeller);
        pnlHistoryFilters.Controls.Add(dtpTo);
        pnlHistoryFilters.Controls.Add(lblTo);
        pnlHistoryFilters.Controls.Add(dtpFrom);
        pnlHistoryFilters.Controls.Add(lblFrom);
        pnlHistoryFilters.Controls.Add(chkFilterDates);
        pnlHistoryFilters.Dock = DockStyle.Top;
        pnlHistoryFilters.Location = new Point(8, 24);
        pnlHistoryFilters.Name = "pnlHistoryFilters";
        pnlHistoryFilters.Size = new Size(984, 62);
        pnlHistoryFilters.TabIndex = 0;

        // chkFilterDates
        chkFilterDates.AutoSize = true;
        chkFilterDates.Location = new Point(4, 9);
        chkFilterDates.Name = "chkFilterDates";
        chkFilterDates.Size = new Size(98, 19);
        chkFilterDates.TabIndex = 0;
        chkFilterDates.Text = "Filter by date";
        chkFilterDates.UseVisualStyleBackColor = true;
        chkFilterDates.CheckedChanged += ChkFilterDates_CheckedChanged;

        // lblFrom
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(108, 10);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(38, 15);
        lblFrom.TabIndex = 1;
        lblFrom.Text = "From:";

        // dtpFrom
        dtpFrom.Enabled = false;
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(150, 6);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(106, 23);
        dtpFrom.TabIndex = 2;

        // lblTo
        lblTo.AutoSize = true;
        lblTo.Location = new Point(264, 10);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(23, 15);
        lblTo.TabIndex = 3;
        lblTo.Text = "To:";

        // dtpTo
        dtpTo.Enabled = false;
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(291, 6);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(106, 23);
        dtpTo.TabIndex = 4;

        // lblHistorySeller
        lblHistorySeller.AutoSize = true;
        lblHistorySeller.Location = new Point(408, 10);
        lblHistorySeller.Name = "lblHistorySeller";
        lblHistorySeller.Size = new Size(38, 15);
        lblHistorySeller.TabIndex = 5;
        lblHistorySeller.Text = "Seller:";

        // cmbHistorySeller
        cmbHistorySeller.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHistorySeller.FormattingEnabled = true;
        cmbHistorySeller.Location = new Point(450, 6);
        cmbHistorySeller.Name = "cmbHistorySeller";
        cmbHistorySeller.Size = new Size(165, 23);
        cmbHistorySeller.TabIndex = 6;
        cmbHistorySeller.SelectedIndexChanged += HistoryFilter_Changed;

        // lblHistoryItem
        lblHistoryItem.AutoSize = true;
        lblHistoryItem.Location = new Point(624, 10);
        lblHistoryItem.Name = "lblHistoryItem";
        lblHistoryItem.Size = new Size(34, 15);
        lblHistoryItem.TabIndex = 7;
        lblHistoryItem.Text = "Item:";

        // txtHistoryItem
        txtHistoryItem.Location = new Point(662, 6);
        txtHistoryItem.Name = "txtHistoryItem";
        txtHistoryItem.PlaceholderText = "Code or name...";
        txtHistoryItem.Size = new Size(155, 23);
        txtHistoryItem.TabIndex = 8;
        txtHistoryItem.KeyDown += TxtHistoryItem_KeyDown;

        // btnSearchHistory
        btnSearchHistory.Location = new Point(826, 4);
        btnSearchHistory.Name = "btnSearchHistory";
        btnSearchHistory.Size = new Size(74, 27);
        btnSearchHistory.TabIndex = 9;
        btnSearchHistory.Text = "Filter";
        btnSearchHistory.UseVisualStyleBackColor = true;
        btnSearchHistory.Click += BtnSearchHistory_Click;

        // btnClearHistory
        btnClearHistory.Location = new Point(906, 4);
        btnClearHistory.Name = "btnClearHistory";
        btnClearHistory.Size = new Size(70, 27);
        btnClearHistory.TabIndex = 10;
        btnClearHistory.Text = "Clear";
        btnClearHistory.UseVisualStyleBackColor = true;
        btnClearHistory.Click += BtnClearHistory_Click;

        // lblHistoryTotals
        lblHistoryTotals.AutoSize = true;
        lblHistoryTotals.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistoryTotals.Location = new Point(4, 38);
        lblHistoryTotals.Name = "lblHistoryTotals";
        lblHistoryTotals.Size = new Size(195, 15);
        lblHistoryTotals.TabIndex = 11;
        lblHistoryTotals.Text = "0 sales  |  Gross: $0.00";

        // pnlHistoryGridHost
        pnlHistoryGridHost.Controls.Add(lblNoHistory);
        pnlHistoryGridHost.Controls.Add(gridSalesHistory);
        pnlHistoryGridHost.Dock = DockStyle.Fill;
        pnlHistoryGridHost.Location = new Point(8, 86);
        pnlHistoryGridHost.Name = "pnlHistoryGridHost";
        pnlHistoryGridHost.Size = new Size(984, 288);
        pnlHistoryGridHost.TabIndex = 1;

        // gridSalesHistory
        gridSalesHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSalesHistory.Dock = DockStyle.Fill;
        gridSalesHistory.Location = new Point(0, 0);
        gridSalesHistory.Name = "gridSalesHistory";
        gridSalesHistory.Size = new Size(984, 288);
        gridSalesHistory.TabIndex = 0;

        // lblNoHistory
        lblNoHistory.BackColor = Color.White;
        lblNoHistory.Dock = DockStyle.Fill;
        lblNoHistory.ForeColor = SystemColors.GrayText;
        lblNoHistory.Location = new Point(0, 0);
        lblNoHistory.Name = "lblNoHistory";
        lblNoHistory.Size = new Size(984, 288);
        lblNoHistory.TabIndex = 1;
        lblNoHistory.Text = "No sales match the current filters.";
        lblNoHistory.TextAlign = ContentAlignment.MiddleCenter;
        lblNoHistory.Visible = false;

        // SalesView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(splitSales);
        Name = "SalesView";
        Size = new Size(1000, 630);
        splitSales.Panel1.ResumeLayout(false);
        splitSales.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitSales).EndInit();
        splitSales.ResumeLayout(false);
        grpRecordSale.ResumeLayout(false);
        grpRecordSale.PerformLayout();
        pnlPreview.ResumeLayout(false);
        pnlPreview.PerformLayout();
        grpHistory.ResumeLayout(false);
        pnlHistoryGridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSalesHistory).EndInit();
        pnlHistoryFilters.ResumeLayout(false);
        pnlHistoryFilters.PerformLayout();
        ResumeLayout(false);
    }
}
