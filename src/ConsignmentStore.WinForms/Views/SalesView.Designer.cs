namespace ConsignmentStore.WinForms.Views;

partial class SalesView
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlLeft;
    private GroupBox grpSaleInfo;
    private Label lblFindCode;
    private TextBox txtFindCode;
    private Button btnFindCode;
    private Label lblSelectItem;
    private ComboBox cmbAvailableItems;
    private Label lblItemDetails;
    private Label lblActualPrice;
    private TextBox txtActualPrice;
    private GroupBox grpPreview;
    private Label lblPreviewPriceCaption;
    private Label lblPreviewPrice;
    private Label lblPreviewRateCaption;
    private Label lblPreviewRate;
    private Label lblPreviewCommissionCaption;
    private Label lblPreviewCommission;
    private Label lblPreviewSellerShareCaption;
    private Label lblPreviewSellerShare;
    private Label lblPreviewStatus;
    private GroupBox grpActions;
    private Button btnRecordSale;
    private Button btnRefreshAvailable;
    private Panel pnlRight;
    private Panel pnlHistoryFilters;
    private CheckBox chkFilterDates;
    private Label lblFrom;
    private DateTimePicker dtpFrom;
    private Label lblTo;
    private DateTimePicker dtpTo;
    private Label lblHistorySeller;
    private ComboBox cmbHistorySeller;
    private Label lblHistoryItem;
    private TextBox txtHistoryItem;
    private Button btnSearchHistory;
    private Button btnShowAllHistory;
    private Label lblHistoryTotals;
    private Panel pnlHistoryGridHost;
    private Label lblNoHistory;
    private DataGridView gridSalesHistory;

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
        btnRefreshAvailable = new Button();
        btnRecordSale = new Button();
        grpPreview = new GroupBox();
        lblPreviewStatus = new Label();
        lblPreviewSellerShare = new Label();
        lblPreviewSellerShareCaption = new Label();
        lblPreviewCommission = new Label();
        lblPreviewCommissionCaption = new Label();
        lblPreviewRate = new Label();
        lblPreviewRateCaption = new Label();
        lblPreviewPrice = new Label();
        lblPreviewPriceCaption = new Label();
        grpSaleInfo = new GroupBox();
        txtActualPrice = new TextBox();
        lblActualPrice = new Label();
        lblItemDetails = new Label();
        cmbAvailableItems = new ComboBox();
        lblSelectItem = new Label();
        btnFindCode = new Button();
        txtFindCode = new TextBox();
        lblFindCode = new Label();
        pnlRight = new Panel();
        pnlHistoryGridHost = new Panel();
        lblNoHistory = new Label();
        gridSalesHistory = new DataGridView();
        pnlHistoryFilters = new Panel();
        lblHistoryTotals = new Label();
        btnShowAllHistory = new Button();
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
        pnlLeft.SuspendLayout();
        grpActions.SuspendLayout();
        grpPreview.SuspendLayout();
        grpSaleInfo.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlHistoryGridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSalesHistory).BeginInit();
        pnlHistoryFilters.SuspendLayout();
        SuspendLayout();

        // pnlLeft
        pnlLeft.Controls.Add(grpActions);
        pnlLeft.Controls.Add(grpPreview);
        pnlLeft.Controls.Add(grpSaleInfo);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Location = new Point(0, 0);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(0, 0, 10, 0);
        pnlLeft.Size = new Size(320, 620);
        pnlLeft.TabIndex = 0;

        // grpSaleInfo
        grpSaleInfo.Controls.Add(txtActualPrice);
        grpSaleInfo.Controls.Add(lblActualPrice);
        grpSaleInfo.Controls.Add(lblItemDetails);
        grpSaleInfo.Controls.Add(cmbAvailableItems);
        grpSaleInfo.Controls.Add(lblSelectItem);
        grpSaleInfo.Controls.Add(btnFindCode);
        grpSaleInfo.Controls.Add(txtFindCode);
        grpSaleInfo.Controls.Add(lblFindCode);
        grpSaleInfo.Location = new Point(0, 4);
        grpSaleInfo.Name = "grpSaleInfo";
        grpSaleInfo.Size = new Size(308, 250);
        grpSaleInfo.TabIndex = 0;
        grpSaleInfo.TabStop = false;
        grpSaleInfo.Text = "Sale Information";

        // lblFindCode
        lblFindCode.AutoSize = true;
        lblFindCode.Location = new Point(12, 24);
        lblFindCode.Name = "lblFindCode";
        lblFindCode.Size = new Size(105, 15);
        lblFindCode.TabIndex = 0;
        lblFindCode.Text = "Find by Item Code:";

        // txtFindCode
        txtFindCode.Location = new Point(12, 42);
        txtFindCode.Name = "txtFindCode";
        txtFindCode.Size = new Size(204, 23);
        txtFindCode.TabIndex = 1;
        txtFindCode.KeyDown += TxtFindCode_KeyDown;

        // btnFindCode
        btnFindCode.Location = new Point(222, 40);
        btnFindCode.Name = "btnFindCode";
        btnFindCode.Size = new Size(74, 26);
        btnFindCode.TabIndex = 2;
        btnFindCode.Text = "Find";
        btnFindCode.UseVisualStyleBackColor = true;
        btnFindCode.Click += BtnFindCode_Click;

        // lblSelectItem
        lblSelectItem.AutoSize = true;
        lblSelectItem.Location = new Point(12, 74);
        lblSelectItem.Name = "lblSelectItem";
        lblSelectItem.Size = new Size(86, 15);
        lblSelectItem.TabIndex = 3;
        lblSelectItem.Text = "Available Item:";

        // cmbAvailableItems
        cmbAvailableItems.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAvailableItems.FormattingEnabled = true;
        cmbAvailableItems.Location = new Point(12, 92);
        cmbAvailableItems.Name = "cmbAvailableItems";
        cmbAvailableItems.Size = new Size(284, 23);
        cmbAvailableItems.TabIndex = 4;
        cmbAvailableItems.SelectedIndexChanged += CmbAvailableItems_SelectedIndexChanged;

        // lblItemDetails
        lblItemDetails.ForeColor = SystemColors.GrayText;
        lblItemDetails.Location = new Point(12, 122);
        lblItemDetails.Name = "lblItemDetails";
        lblItemDetails.Size = new Size(284, 58);
        lblItemDetails.TabIndex = 5;
        lblItemDetails.Text = "Select an available item or find one by item code.";

        // lblActualPrice
        lblActualPrice.AutoSize = true;
        lblActualPrice.Location = new Point(12, 188);
        lblActualPrice.Name = "lblActualPrice";
        lblActualPrice.Size = new Size(116, 15);
        lblActualPrice.TabIndex = 6;
        lblActualPrice.Text = "Actual Sale Price ($):*";

        // txtActualPrice
        txtActualPrice.Location = new Point(12, 206);
        txtActualPrice.MaxLength = 16;
        txtActualPrice.Name = "txtActualPrice";
        txtActualPrice.Size = new Size(160, 23);
        txtActualPrice.TabIndex = 7;
        txtActualPrice.TextChanged += TxtActualPrice_TextChanged;

        // grpPreview
        grpPreview.Controls.Add(lblPreviewStatus);
        grpPreview.Controls.Add(lblPreviewSellerShare);
        grpPreview.Controls.Add(lblPreviewSellerShareCaption);
        grpPreview.Controls.Add(lblPreviewCommission);
        grpPreview.Controls.Add(lblPreviewCommissionCaption);
        grpPreview.Controls.Add(lblPreviewRate);
        grpPreview.Controls.Add(lblPreviewRateCaption);
        grpPreview.Controls.Add(lblPreviewPrice);
        grpPreview.Controls.Add(lblPreviewPriceCaption);
        grpPreview.Location = new Point(0, 262);
        grpPreview.Name = "grpPreview";
        grpPreview.Size = new Size(308, 168);
        grpPreview.TabIndex = 1;
        grpPreview.TabStop = false;
        grpPreview.Text = "Sale Preview (USD)";

        // lblPreviewPriceCaption
        lblPreviewPriceCaption.AutoSize = true;
        lblPreviewPriceCaption.Location = new Point(12, 26);
        lblPreviewPriceCaption.Name = "lblPreviewPriceCaption";
        lblPreviewPriceCaption.Size = new Size(62, 15);
        lblPreviewPriceCaption.TabIndex = 0;
        lblPreviewPriceCaption.Text = "Sale Price:";

        // lblPreviewPrice
        lblPreviewPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewPrice.Location = new Point(146, 26);
        lblPreviewPrice.Name = "lblPreviewPrice";
        lblPreviewPrice.Size = new Size(148, 17);
        lblPreviewPrice.TabIndex = 1;
        lblPreviewPrice.Text = "-";
        lblPreviewPrice.TextAlign = ContentAlignment.MiddleRight;

        // lblPreviewRateCaption
        lblPreviewRateCaption.AutoSize = true;
        lblPreviewRateCaption.Location = new Point(12, 50);
        lblPreviewRateCaption.Name = "lblPreviewRateCaption";
        lblPreviewRateCaption.Size = new Size(102, 15);
        lblPreviewRateCaption.TabIndex = 2;
        lblPreviewRateCaption.Text = "Commission Rate:";

        // lblPreviewRate
        lblPreviewRate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewRate.Location = new Point(146, 50);
        lblPreviewRate.Name = "lblPreviewRate";
        lblPreviewRate.Size = new Size(148, 17);
        lblPreviewRate.TabIndex = 3;
        lblPreviewRate.Text = "-";
        lblPreviewRate.TextAlign = ContentAlignment.MiddleRight;

        // lblPreviewCommissionCaption
        lblPreviewCommissionCaption.AutoSize = true;
        lblPreviewCommissionCaption.Location = new Point(12, 74);
        lblPreviewCommissionCaption.Name = "lblPreviewCommissionCaption";
        lblPreviewCommissionCaption.Size = new Size(105, 15);
        lblPreviewCommissionCaption.TabIndex = 4;
        lblPreviewCommissionCaption.Text = "Store Commission:";

        // lblPreviewCommission
        lblPreviewCommission.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewCommission.Location = new Point(146, 74);
        lblPreviewCommission.Name = "lblPreviewCommission";
        lblPreviewCommission.Size = new Size(148, 17);
        lblPreviewCommission.TabIndex = 5;
        lblPreviewCommission.Text = "-";
        lblPreviewCommission.TextAlign = ContentAlignment.MiddleRight;

        // lblPreviewSellerShareCaption
        lblPreviewSellerShareCaption.AutoSize = true;
        lblPreviewSellerShareCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewSellerShareCaption.Location = new Point(12, 98);
        lblPreviewSellerShareCaption.Name = "lblPreviewSellerShareCaption";
        lblPreviewSellerShareCaption.Size = new Size(82, 15);
        lblPreviewSellerShareCaption.TabIndex = 6;
        lblPreviewSellerShareCaption.Text = "Seller Share:";

        // lblPreviewSellerShare
        lblPreviewSellerShare.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblPreviewSellerShare.Location = new Point(146, 96);
        lblPreviewSellerShare.Name = "lblPreviewSellerShare";
        lblPreviewSellerShare.Size = new Size(148, 20);
        lblPreviewSellerShare.TabIndex = 7;
        lblPreviewSellerShare.Text = "-";
        lblPreviewSellerShare.TextAlign = ContentAlignment.MiddleRight;

        // lblPreviewStatus
        lblPreviewStatus.ForeColor = SystemColors.GrayText;
        lblPreviewStatus.Location = new Point(12, 124);
        lblPreviewStatus.Name = "lblPreviewStatus";
        lblPreviewStatus.Size = new Size(282, 34);
        lblPreviewStatus.TabIndex = 8;
        lblPreviewStatus.Text = string.Empty;

        // grpActions
        grpActions.Controls.Add(btnRefreshAvailable);
        grpActions.Controls.Add(btnRecordSale);
        grpActions.Location = new Point(0, 438);
        grpActions.Name = "grpActions";
        grpActions.Size = new Size(308, 76);
        grpActions.TabIndex = 2;
        grpActions.TabStop = false;
        grpActions.Text = "Actions";

        // btnRecordSale
        btnRecordSale.Location = new Point(12, 24);
        btnRecordSale.Name = "btnRecordSale";
        btnRecordSale.Size = new Size(138, 34);
        btnRecordSale.TabIndex = 0;
        btnRecordSale.Text = "Record Sale";
        btnRecordSale.UseVisualStyleBackColor = true;
        btnRecordSale.Click += BtnRecordSale_Click;

        // btnRefreshAvailable
        btnRefreshAvailable.Location = new Point(158, 24);
        btnRefreshAvailable.Name = "btnRefreshAvailable";
        btnRefreshAvailable.Size = new Size(138, 34);
        btnRefreshAvailable.TabIndex = 1;
        btnRefreshAvailable.Text = "Refresh Items";
        btnRefreshAvailable.UseVisualStyleBackColor = true;
        btnRefreshAvailable.Click += BtnRefreshAvailable_Click;

        // pnlRight
        pnlRight.Controls.Add(pnlHistoryGridHost);
        pnlRight.Controls.Add(pnlHistoryFilters);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(320, 0);
        pnlRight.Name = "pnlRight";
        pnlRight.Size = new Size(800, 620);
        pnlRight.TabIndex = 1;

        // pnlHistoryFilters
        pnlHistoryFilters.Controls.Add(lblHistoryTotals);
        pnlHistoryFilters.Controls.Add(btnShowAllHistory);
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
        pnlHistoryFilters.Location = new Point(0, 0);
        pnlHistoryFilters.Name = "pnlHistoryFilters";
        pnlHistoryFilters.Size = new Size(800, 88);
        pnlHistoryFilters.TabIndex = 0;

        // lblHistoryItem
        lblHistoryItem.AutoSize = true;
        lblHistoryItem.Location = new Point(2, 4);
        lblHistoryItem.Name = "lblHistoryItem";
        lblHistoryItem.Size = new Size(135, 15);
        lblHistoryItem.TabIndex = 0;
        lblHistoryItem.Text = "Search Item Code/Name";

        // txtHistoryItem
        txtHistoryItem.Location = new Point(2, 22);
        txtHistoryItem.Name = "txtHistoryItem";
        txtHistoryItem.Size = new Size(175, 23);
        txtHistoryItem.TabIndex = 1;
        txtHistoryItem.KeyDown += TxtHistoryItem_KeyDown;

        // btnSearchHistory
        btnSearchHistory.Location = new Point(183, 20);
        btnSearchHistory.Name = "btnSearchHistory";
        btnSearchHistory.Size = new Size(74, 27);
        btnSearchHistory.TabIndex = 2;
        btnSearchHistory.Text = "Search";
        btnSearchHistory.UseVisualStyleBackColor = true;
        btnSearchHistory.Click += BtnSearchHistory_Click;

        // btnShowAllHistory
        btnShowAllHistory.Location = new Point(263, 20);
        btnShowAllHistory.Name = "btnShowAllHistory";
        btnShowAllHistory.Size = new Size(74, 27);
        btnShowAllHistory.TabIndex = 3;
        btnShowAllHistory.Text = "Show All";
        btnShowAllHistory.UseVisualStyleBackColor = true;
        btnShowAllHistory.Click += BtnShowAllHistory_Click;

        // lblHistorySeller
        lblHistorySeller.AutoSize = true;
        lblHistorySeller.Location = new Point(348, 4);
        lblHistorySeller.Name = "lblHistorySeller";
        lblHistorySeller.Size = new Size(82, 15);
        lblHistorySeller.TabIndex = 4;
        lblHistorySeller.Text = "Filter by Seller";

        // cmbHistorySeller
        cmbHistorySeller.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHistorySeller.FormattingEnabled = true;
        cmbHistorySeller.Location = new Point(348, 22);
        cmbHistorySeller.Name = "cmbHistorySeller";
        cmbHistorySeller.Size = new Size(155, 23);
        cmbHistorySeller.TabIndex = 5;
        cmbHistorySeller.SelectedIndexChanged += HistoryFilter_Changed;

        // chkFilterDates
        chkFilterDates.AutoSize = true;
        chkFilterDates.Location = new Point(512, 24);
        chkFilterDates.Name = "chkFilterDates";
        chkFilterDates.Size = new Size(56, 19);
        chkFilterDates.TabIndex = 6;
        chkFilterDates.Text = "Dates";
        chkFilterDates.UseVisualStyleBackColor = true;
        chkFilterDates.CheckedChanged += ChkFilterDates_CheckedChanged;

        // lblFrom
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(572, 4);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(35, 15);
        lblFrom.TabIndex = 7;
        lblFrom.Text = "From";

        // dtpFrom
        dtpFrom.Enabled = false;
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(572, 22);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(104, 23);
        dtpFrom.TabIndex = 8;

        // lblTo
        lblTo.AutoSize = true;
        lblTo.Location = new Point(682, 4);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(20, 15);
        lblTo.TabIndex = 9;
        lblTo.Text = "To";

        // dtpTo
        dtpTo.Enabled = false;
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(682, 22);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(104, 23);
        dtpTo.TabIndex = 10;

        // lblHistoryTotals
        lblHistoryTotals.AutoSize = true;
        lblHistoryTotals.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblHistoryTotals.Location = new Point(2, 60);
        lblHistoryTotals.Name = "lblHistoryTotals";
        lblHistoryTotals.Size = new Size(210, 15);
        lblHistoryTotals.TabIndex = 11;
        lblHistoryTotals.Text = "Sales History: 0 sale(s) | Gross: $0.00";

        // pnlHistoryGridHost
        pnlHistoryGridHost.Controls.Add(lblNoHistory);
        pnlHistoryGridHost.Controls.Add(gridSalesHistory);
        pnlHistoryGridHost.Dock = DockStyle.Fill;
        pnlHistoryGridHost.Location = new Point(0, 88);
        pnlHistoryGridHost.Name = "pnlHistoryGridHost";
        pnlHistoryGridHost.Size = new Size(800, 532);
        pnlHistoryGridHost.TabIndex = 1;

        // gridSalesHistory
        gridSalesHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSalesHistory.Dock = DockStyle.Fill;
        gridSalesHistory.Location = new Point(0, 0);
        gridSalesHistory.Name = "gridSalesHistory";
        gridSalesHistory.Size = new Size(800, 532);
        gridSalesHistory.TabIndex = 0;

        // lblNoHistory
        lblNoHistory.BackColor = SystemColors.Window;
        lblNoHistory.Dock = DockStyle.Fill;
        lblNoHistory.ForeColor = SystemColors.GrayText;
        lblNoHistory.Location = new Point(0, 0);
        lblNoHistory.Name = "lblNoHistory";
        lblNoHistory.Size = new Size(800, 532);
        lblNoHistory.TabIndex = 1;
        lblNoHistory.Text = "No sales match the current filters.";
        lblNoHistory.TextAlign = ContentAlignment.MiddleCenter;
        lblNoHistory.Visible = false;

        // SalesView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);
        Name = "SalesView";
        Size = new Size(1120, 620);
        pnlLeft.ResumeLayout(false);
        grpActions.ResumeLayout(false);
        grpPreview.ResumeLayout(false);
        grpPreview.PerformLayout();
        grpSaleInfo.ResumeLayout(false);
        grpSaleInfo.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlHistoryGridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSalesHistory).EndInit();
        pnlHistoryFilters.ResumeLayout(false);
        pnlHistoryFilters.PerformLayout();
        ResumeLayout(false);
    }
}
