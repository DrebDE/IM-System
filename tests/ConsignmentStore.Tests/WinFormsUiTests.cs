using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.Forms;
using ConsignmentStore.WinForms.UI;
using ConsignmentStore.WinForms.Views;

namespace ConsignmentStore.Tests;

public sealed class WinFormsUiTests
{
    [Fact]
    public void AllFormsAndViews_SupportDesignerParameterlessConstruction()
    {
        StaTestRunner.Run(() =>
        {
            using var main = new MainForm();
            using var about = new AboutDialog();
            using var sellerDlg = new SellerEditDialog();
            using var itemDlg = new ItemEditDialog();
            using var dash = new DashboardView();
            using var sellers = new SellersView();
            using var inventory = new InventoryView();
            using var sales = new SalesView();
            using var payouts = new PayoutsView();
            using var reports = new ReportsView();

            Assert.NotEmpty(main.Controls);
            Assert.NotEmpty(about.Controls);
            Assert.NotEmpty(sellerDlg.Controls);
            Assert.NotEmpty(itemDlg.Controls);
            Assert.NotEmpty(dash.Controls);
            Assert.NotEmpty(sellers.Controls);
            Assert.NotEmpty(inventory.Controls);
            Assert.NotEmpty(sales.Controls);
            Assert.NotEmpty(payouts.Controls);
            Assert.NotEmpty(reports.Controls);
        });
    }

    [Fact]
    public void WinFormsUi_FullWorkflow_DialogValidation_StalePreview_AndRestartPersistence()
    {
        StaTestRunner.Run(() =>
        {
            using var scope = new TestDbScope("winforms_ui");
            var clock = new FakeTimeProvider(DateTimeOffset.UtcNow);
            clock.SetLocalTime(2026, 6, 20, 14, 30, 0);

            var warnings = new List<string>();
            var originalConfirm = UiPrompts.ConfirmHandler;
            var originalMessage = UiPrompts.MessageHandler;
            UiPrompts.ConfirmHandler = (_, _, _) => true;
            UiPrompts.MessageHandler = (_, text, _, _) => warnings.Add(text);

            try
            {
                AppServices services = scope.Open(clock);

                long sellerId;
                long item50Id;
                long item1005Id;

                using (var main = new MainForm(services, isCustomDatabase: true))
                {
                    main.ShowInTaskbar = false;
                    main.Opacity = 0;
                    main.Show();

                    // AboutDialog shows the active custom database path.
                    using (var about = new AboutDialog(services.Database.DatabasePath, isCustomDatabase: true))
                    {
                        Assert.Equal(services.Database.DatabasePath, about.DisplayedDatabasePath);
                    }

                    // SellerEditDialog validates out-of-range commission and preserves entry before succeeding.
                    using (var sellerDlg = new SellerEditDialog(services.Sellers))
                    {
                        Assert.False(sellerDlg.TrySaveForTest("Jamie Lin", "555-019-2020", "jamie@example.com", "150"));
                        Assert.Contains(warnings, w => w.Contains("0% and 100%", StringComparison.OrdinalIgnoreCase));

                        warnings.Clear();
                        Assert.True(sellerDlg.TrySaveForTest("Jamie Lin", "555-019-2020", "jamie@example.com", "20"));
                        sellerId = sellerDlg.SavedSellerId;
                    }

                    // ItemEditDialog lists $50.00 item and rejects duplicate code regardless of case.
                    using (var itemDlg = new ItemEditDialog(services))
                    {
                        Assert.True(itemDlg.TrySaveForTest("UI-001", sellerId, "Designer Purse", "Accessories", "Like New", "50.00"));
                        item50Id = itemDlg.SavedItemId;
                    }

                    using (var dupDlg = new ItemEditDialog(services))
                    {
                        warnings.Clear();
                        Assert.False(dupDlg.TrySaveForTest("ui-001", sellerId, "Duplicate Purse", "Accessories", "Good", "25.00"));
                        Assert.Contains(warnings, w => w.Contains("already in use", StringComparison.OrdinalIgnoreCase));
                    }

                    // Navigate to Inventory and verify item is visible & editable.
                    main.NavigateTo(ViewKeys.Inventory);
                    Assert.Equal(ViewKeys.Inventory, main.CurrentViewKey);
                    Assert.Equal(1, main.InventoryView.ItemCount);
                    Assert.True(main.InventoryView.SelectItemForTest(item50Id));
                    Assert.True(main.InventoryView.CanEditSelected);
                    Assert.True(main.InventoryView.CanWithdrawSelected);
                    Assert.True(main.InventoryView.CanSellSelected);

                    // Navigate to Sales, find by code (case-insensitive), verify live preview, and record $50.00 sale.
                    main.NavigateTo(ViewKeys.Sales);
                    Assert.True(main.SalesView.FindByCodeForTest("ui-001"));
                    Assert.Equal("50.00", main.SalesView.ActualPriceInputText);
                    Assert.Equal("$50.00", main.SalesView.PreviewPriceText);
                    Assert.Equal("20.00%", main.SalesView.PreviewRateText);
                    Assert.Equal("$10.00", main.SalesView.PreviewCommissionText);
                    Assert.Equal("$40.00", main.SalesView.PreviewSellerShareText);

                    // Invalid price is rejected while preserving input.
                    warnings.Clear();
                    main.SalesView.SetActualPriceForTest("-5");
                    Assert.False(main.SalesView.RecordSaleForTest());
                    Assert.Equal("-5", main.SalesView.ActualPriceInputText);

                    main.SalesView.SetActualPriceForTest("50.00");
                    Assert.True(main.SalesView.RecordSaleForTest());
                    Assert.Equal(1, main.SalesView.HistoryRowCount);

                    // Finding sold item by code reports warning and cannot be sold again.
                    warnings.Clear();
                    Assert.False(main.SalesView.FindByCodeForTest("UI-001"));
                    Assert.Contains(warnings, w => w.Contains("already been sold", StringComparison.OrdinalIgnoreCase));

                    // Dashboard KPIs reflect the $50.00 sale and $40.00 owed.
                    main.NavigateTo(ViewKeys.Dashboard);
                    Assert.Equal("0", main.DashboardView.AvailableCountText);
                    Assert.Equal("1", main.DashboardView.ItemsSoldTodayText);
                    Assert.Equal("$50.00", main.DashboardView.GrossSalesTodayText);
                    Assert.Equal("$40.00", main.DashboardView.TotalOwedText);
                    Assert.Equal(1, main.DashboardView.RecentSalesRowCount);

                    // Sellers view shows $40.00 balance and 1 item + 1 sale.
                    main.NavigateTo(ViewKeys.Sellers);
                    Assert.True(main.SellersView.SelectSellerForTest(sellerId));
                    Assert.Contains("$40.00", main.SellersView.DisplayedBalanceText);
                    Assert.Equal(1, main.SellersView.SellerInventoryCount);
                    Assert.Equal(1, main.SellersView.SellerSalesCount);

                    // Payouts view: test stale preview refresh when a new $10.05 @ 10% sale arrives before confirmation!
                    main.NavigateTo(ViewKeys.Payouts);
                    Assert.Equal(1, main.PayoutsView.SellersOwedCount);
                    Assert.True(main.PayoutsView.SelectSellerForTest(sellerId));
                    Assert.Contains("$40.00", main.PayoutsView.PreviewTotalText);

                    // While PayoutsView is showing $40.00 preview, add and sell a $10.05 @ 10% item in the background.
                    item1005Id = services.Inventory.AddItem(new ItemInput
                    {
                        ItemCode = "UI-1005",
                        SellerId = sellerId,
                        Name = "Coffee Cup",
                        Category = "Home Decor",
                        Condition = "New",
                        AskingPriceCents = 1005,
                        CommissionBasisPoints = 1000, // 10% -> $1.01 comm, $9.04 share
                    });
                    services.Sales.RecordSale(new SaleRequest
                    {
                        ItemId = item1005Id,
                        SalePriceCents = 1005,
                        ExpectedCommissionBasisPoints = 1000,
                    });

                    // First payout click sees stale preview -> refreshes preview to $49.04 and does NOT save!
                    warnings.Clear();
                    Assert.False(main.PayoutsView.RecordPayoutForTest("Check", "Check #900"));
                    Assert.Contains(warnings, w => w.Contains("changed since the preview", StringComparison.OrdinalIgnoreCase));
                    Assert.Contains("$49.04", main.PayoutsView.PreviewTotalText);
                    Assert.Equal(2, main.PayoutsView.UnpaidSalesRowCount);
                    Assert.Equal(0, main.PayoutsView.PayoutHistoryRowCount);

                    // Now confirm again against the refreshed $49.04 preview -> succeeds!
                    Assert.True(main.PayoutsView.RecordPayoutForTest("Check", "Check #900"));
                    Assert.Equal(0, main.PayoutsView.SellersOwedCount);
                    Assert.Equal(1, main.PayoutsView.PayoutHistoryRowCount);

                    // Reports view reflects both sales ($60.05 gross, $11.01 commission, $49.04 earnings) and 1 payout.
                    main.NavigateTo(ViewKeys.Reports);
                    var today = new DateOnly(2026, 6, 20);
                    main.ReportsView.RunSalesSummaryForTest(today, today);
                    Assert.Equal(2, main.ReportsView.SalesReportRowCount);
                    Assert.Contains("$60.05", main.ReportsView.SalesTotalsText);
                    Assert.Contains("$11.01", main.ReportsView.SalesTotalsText);
                    Assert.Contains("$49.04", main.ReportsView.SalesTotalsText);

                    // Empty date range shows clear no-results overlay.
                    main.ReportsView.RunSalesSummaryForTest(today.AddDays(-10), today.AddDays(-1));
                    Assert.Equal(0, main.ReportsView.SalesReportRowCount);
                    Assert.True(main.ReportsView.SalesReportEmptyVisible);

                    main.ReportsView.RunPayoutHistoryForTest(today, today);
                    Assert.Equal(1, main.ReportsView.PayoutReportRowCount);
                    Assert.Equal(2, main.ReportsView.PayoutIncludedSaleCount);
                    Assert.Contains("$49.04", main.ReportsView.PayoutTotalsText);
                }

                // Simulate restarting the desktop application with a brand new AppServices + MainForm on the same DB.
                AppServices restartedServices = scope.Open(clock);
                using (var restartedMain = new MainForm(restartedServices, isCustomDatabase: true))
                {
                    restartedMain.ShowInTaskbar = false;
                    restartedMain.Opacity = 0;
                    restartedMain.Show();
                    Assert.Equal("$60.05", restartedMain.DashboardView.GrossSalesTodayText);
                    Assert.Equal("$0.00", restartedMain.DashboardView.TotalOwedText);
                    Assert.Equal(2, restartedMain.DashboardView.RecentSalesRowCount);

                    restartedMain.NavigateTo(ViewKeys.Sellers);
                    Assert.Equal(1, restartedMain.SellersView.SellerCount);
                    Assert.True(restartedMain.SellersView.SelectSellerForTest(sellerId));
                    Assert.Contains("$0.00", restartedMain.SellersView.DisplayedBalanceText);
                    Assert.Equal(2, restartedMain.SellersView.SellerSalesCount);
                    Assert.Equal(1, restartedMain.SellersView.SellerPayoutsCount);

                    // Deactivate seller via SellersView and verify inactive seller still appears when searching.
                    restartedMain.SellersView.ToggleSelectedSellerActiveForTest();
                    Assert.False(restartedMain.SellersView.SelectedSeller!.IsActive);
                    restartedMain.SellersView.SearchForTest("5550192020", includeInactive: true);
                    Assert.Equal(1, restartedMain.SellersView.SellerCount);

                    // Verify every DataGridView across all views is strictly read-only.
                    foreach (DataGridView grid in FindControls<DataGridView>(restartedMain))
                    {
                        Assert.True(grid.ReadOnly, $"Grid {grid.Name} should be ReadOnly.");
                        Assert.False(grid.AllowUserToAddRows, $"Grid {grid.Name} should not allow adding rows.");
                        Assert.False(grid.AllowUserToDeleteRows, $"Grid {grid.Name} should not allow deleting rows.");
                    }
                }
            }
            finally
            {
                UiPrompts.ConfirmHandler = originalConfirm;
                UiPrompts.MessageHandler = originalMessage;
            }
        });
    }

    [Fact]
    public void SampleData_LoadsIntoMainForm_AndAllSixScreensRenderCleanly()
    {
        StaTestRunner.Run(() =>
        {
            using var scope = new TestDbScope("sample_ui");
            var db = new ConsignmentStore.Core.Data.Database(scope.DatabasePath);
            db.LoadSampleData();
            var services = new AppServices(db);

            var messages = new List<string>();
            var originalMessage = UiPrompts.MessageHandler;
            UiPrompts.MessageHandler = (_, text, _, _) => messages.Add(text);

            try
            {
                using var main = new MainForm(services, isCustomDatabase: true);
                main.ShowInTaskbar = false;
                main.Opacity = 0;
                main.Show();

                Assert.Contains("Consignment Store Sales and Payout System", main.Text);
                Assert.Equal("4", main.DashboardView.AvailableCountText);
                Assert.Equal(7, main.DashboardView.RecentSalesRowCount);

                main.NavigateTo(ViewKeys.Sellers);
                Assert.Equal(4, main.SellersView.SellerCount);

                main.NavigateTo(ViewKeys.Inventory);
                Assert.Equal(12, main.InventoryView.ItemCount);

                main.NavigateTo(ViewKeys.Sales);
                Assert.Equal(7, main.SalesView.HistoryRowCount);

                main.NavigateTo(ViewKeys.Payouts);
                Assert.Equal(4, main.PayoutsView.SellersOwedCount);
                Assert.Equal(2, main.PayoutsView.PayoutHistoryRowCount);

                main.NavigateTo(ViewKeys.Reports);
                Assert.Equal(7, main.ReportsView.SalesReportRowCount);
                Assert.Equal(4, main.ReportsView.BalancesSellerCount);
                Assert.Equal(2, main.ReportsView.PayoutReportRowCount);

                Assert.Empty(messages);
            }
            finally
            {
                UiPrompts.MessageHandler = originalMessage;
            }
        });
    }

    [Fact]
    public void ApplicationRun_MessageLoopStartsShowsAndClosesCleanly()
    {
        StaTestRunner.Run(() =>
        {
            using var scope = new TestDbScope("apprun");
            var db = new ConsignmentStore.Core.Data.Database(scope.DatabasePath);
            db.LoadSampleData();
            var services = new AppServices(db);

            bool shownFired = false;
            string? windowTitle = null;
            using var main = new MainForm(services, isCustomDatabase: true);
            main.ShowInTaskbar = false;
            main.Opacity = 0;
            main.Shown += (_, _) =>
            {
                shownFired = true;
                windowTitle = main.Text;
                main.Close();
            };

            Application.Run(main);

            Assert.True(shownFired);
            Assert.Contains("Consignment Store Sales and Payout System", windowTitle);
        });
    }

    private static IEnumerable<T> FindControls<T>(Control root) where T : Control
    {
        foreach (Control child in root.Controls)
        {
            if (child is T match)
            {
                yield return match;
            }

            foreach (T nested in FindControls<T>(child))
            {
                yield return nested;
            }
        }
    }
}
