using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Tests;

public sealed class VerificationWorkflowTests
{
    [Fact]
    public void RequiredWorkflow_1_Through_7_EndToEnd_AndPersistenceAfterRestart()
    {
        using var scope = new TestDbScope("e2e");
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 6, 15, 16, 0, 0, TimeSpan.Zero));
        AppServices app = scope.Open(clock);

        // 1. Register a seller with a 20% commission and list an item.
        long sellerId = app.Sellers.AddSeller(new SellerInput
        {
            FullName = "Alex Morgan",
            Phone = "(555) 123-4567",
            Email = "alex.morgan@example.com",
            DefaultCommissionBasisPoints = 2000, // 20.00%
        });

        int defaultRate = app.Inventory.GetDefaultRateForSeller(sellerId);
        Assert.Equal(2000, defaultRate);

        long itemId = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "DEMO-001",
            SellerId = sellerId,
            Name = "Vintage Leather Bag",
            Category = "Accessories",
            Condition = "Like New",
            AskingPriceCents = 5000, // $50.00
            CommissionBasisPoints = defaultRate,
        });

        // Also list a second available item before changing seller default rate later (step 6).
        long secondItemId = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "DEMO-002",
            SellerId = sellerId,
            Name = "Canvas Jacket",
            Category = "Clothing",
            Condition = "Good",
            AskingPriceCents = 6000,
            CommissionBasisPoints = defaultRate,
        });

        // 2. Sell it for $50.00 and verify a $10.00 store commission, a $40.00 seller balance, and Sold status.
        Item itemBeforeSale = app.Inventory.GetItem(itemId);
        SaleAmounts preview = SaleService.Preview(itemBeforeSale, 5000);
        Assert.Equal(1000, preview.CommissionCents);
        Assert.Equal(4000, preview.SellerShareCents);

        SaleRecord sale = app.Sales.RecordSale(new SaleRequest
        {
            ItemId = itemId,
            SalePriceCents = 5000,
            ExpectedCommissionBasisPoints = itemBeforeSale.CommissionBasisPoints,
        });

        Assert.Equal(5000, sale.SalePriceCents);
        Assert.Equal(2000, sale.CommissionBasisPoints);
        Assert.Equal(1000, sale.CommissionCents);
        Assert.Equal(4000, sale.SellerShareCents);
        Assert.Equal(ItemStatus.Sold, app.Inventory.GetItem(itemId).Status);
        Assert.Equal(4000, app.Sellers.GetUnpaidBalanceCents(sellerId));

        // 3. Attempt a repeat sale and verify that only one sale exists.
        Assert.Throws<SaleConflictException>(() => app.Sales.RecordSale(new SaleRequest
        {
            ItemId = itemId,
            SalePriceCents = 5000,
            ExpectedCommissionBasisPoints = 2000,
        }));
        Assert.Equal(1, app.Sales.CountSalesForItem(itemId));

        // 4. Record a $40.00 payout and verify that the balance becomes $0.00 and the payout links to the sale.
        PayoutPreview payoutPreview = app.Payouts.GetPreview(sellerId);
        Assert.Equal(4000, payoutPreview.TotalCents);
        Assert.Single(payoutPreview.Sales);
        Assert.Equal(sale.SaleId, payoutPreview.Sales[0].SaleId);

        PayoutRecord payout = app.Payouts.RecordPayout(new PayoutRequest
        {
            SellerId = sellerId,
            ExpectedSaleIds = payoutPreview.SaleIds,
            ExpectedTotalCents = payoutPreview.TotalCents,
            PaymentMethod = "Cash",
            ReferenceOrNote = "Receipt #1001",
        });

        Assert.Equal(4000, payout.TotalAmountCents);
        Assert.Equal(1, payout.SaleCount);
        Assert.Equal("DEMO-001", payout.IncludedSales);
        Assert.Equal(0, app.Sellers.GetUnpaidBalanceCents(sellerId));

        List<SaleRecord> linkedSales = app.Payouts.GetSalesForPayout(payout.PayoutId);
        Assert.Single(linkedSales);
        Assert.Equal(sale.SaleId, linkedSales[0].SaleId);
        Assert.Equal(payout.PayoutId, app.Sales.GetSale(sale.SaleId)!.PayoutId);

        // 5. Attempt a repeat payout and verify that it creates no new payout.
        Assert.Throws<PayoutPreviewChangedException>(() => app.Payouts.RecordPayout(new PayoutRequest
        {
            SellerId = sellerId,
            ExpectedSaleIds = [sale.SaleId],
            ExpectedTotalCents = 4000,
            PaymentMethod = "Cash",
        }));
        Assert.Throws<BusinessRuleException>(() => app.Payouts.RecordPayout(new PayoutRequest
        {
            SellerId = sellerId,
            ExpectedSaleIds = [],
            ExpectedTotalCents = 0,
            PaymentMethod = "Cash",
        }));
        Assert.Equal(1, app.Payouts.CountPayouts(sellerId));

        // 6. Change the seller's default rate and verify that existing item rates and past sales are preserved.
        app.Sellers.UpdateSeller(sellerId, new SellerInput
        {
            FullName = "Alex Morgan",
            Phone = "(555) 123-4567",
            Email = "alex.morgan@example.com",
            DefaultCommissionBasisPoints = 3500, // Changed from 20% to 35%
        });

        Assert.Equal(3500, app.Inventory.GetDefaultRateForSeller(sellerId));
        Assert.Equal(2000, app.Inventory.GetItem(itemId).CommissionBasisPoints);
        Assert.Equal(2000, app.Inventory.GetItem(secondItemId).CommissionBasisPoints);

        SaleRecord pastSale = app.Sales.GetSale(sale.SaleId)!;
        Assert.Equal(2000, pastSale.CommissionBasisPoints);
        Assert.Equal(1000, pastSale.CommissionCents);
        Assert.Equal(4000, pastSale.SellerShareCents);

        // 7. Restart the application (fresh Database + AppServices pointing at the same SQLite file) and verify data persists.
        AppServices restarted = scope.Open(clock);
        Seller persistedSeller = restarted.Sellers.GetSeller(sellerId);
        Assert.Equal("Alex Morgan", persistedSeller.FullName);
        Assert.Equal(3500, persistedSeller.DefaultCommissionBasisPoints);
        Assert.Equal(0, restarted.Sellers.GetUnpaidBalanceCents(sellerId));
        Assert.Equal(ItemStatus.Sold, restarted.Inventory.GetItem(itemId).Status);
        Assert.Equal(2000, restarted.Inventory.GetItem(secondItemId).CommissionBasisPoints);
        Assert.Single(restarted.Sellers.GetSales(sellerId));
        Assert.Single(restarted.Sellers.GetPayouts(sellerId));
    }

    [Fact]
    public void RequiredWorkflow_8_MidpointRoundingAwayFromZero_1005At10Percent()
    {
        using var scope = new TestDbScope("rounding");
        AppServices app = scope.Open();

        long sellerId = app.Sellers.AddSeller(new SellerInput
        {
            FullName = "Taylor Reed",
            DefaultCommissionBasisPoints = 1000, // 10.00%
        });

        long itemId = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "RND-1005",
            SellerId = sellerId,
            Name = "Ceramic Mug",
            Category = "Home Decor",
            Condition = "New",
            AskingPriceCents = 1005, // $10.05
            CommissionBasisPoints = 1000,
        });

        SaleRecord sale = app.Sales.RecordSale(new SaleRequest
        {
            ItemId = itemId,
            SalePriceCents = 1005, // $10.05 * 10% = $1.005 -> $1.01 commission, $9.04 seller share
            ExpectedCommissionBasisPoints = 1000,
        });

        Assert.Equal(1005, sale.SalePriceCents);
        Assert.Equal(101, sale.CommissionCents);
        Assert.Equal(904, sale.SellerShareCents);
        Assert.Equal(sale.SalePriceCents, sale.CommissionCents + sale.SellerShareCents);
        Assert.Equal(904, app.Sellers.GetUnpaidBalanceCents(sellerId));
    }

    [Fact]
    public void RequiredWorkflow_9_ReportDateBoundaries_AndInactiveSellerCanStillReceivePayout()
    {
        using var scope = new TestDbScope("reports_inactive");
        // Fixed UTC-5 local time zone (no DST surprises).
        var clock = new FakeTimeProvider(DateTimeOffset.UtcNow);
        clock.SetLocalTime(2026, 5, 1, 9, 0, 0);
        AppServices app = scope.Open(clock);

        long sellerId = app.Sellers.AddSeller(new SellerInput
        {
            FullName = "Jordan Blake",
            DefaultCommissionBasisPoints = 2000,
        });

        long itemDay1End = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "DT-1",
            SellerId = sellerId,
            Name = "Day 1 Late Sale",
            Category = "Clothing",
            Condition = "Good",
            AskingPriceCents = 10000,
            CommissionBasisPoints = 2000,
        });

        long itemDay2Start = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "DT-2",
            SellerId = sellerId,
            Name = "Day 2 Midnight Sale",
            Category = "Clothing",
            Condition = "Good",
            AskingPriceCents = 5000,
            CommissionBasisPoints = 2000,
        });

        long itemDay3Start = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "DT-3",
            SellerId = sellerId,
            Name = "Day 3 Midnight Sale",
            Category = "Clothing",
            Condition = "Good",
            AskingPriceCents = 2500,
            CommissionBasisPoints = 2000,
        });

        // Deactivate seller BEFORE selling itemDay3Start and BEFORE payout.
        // Inactive sellers cannot receive new listings...
        app.Sellers.SetActive(sellerId, false);
        Assert.Throws<BusinessRuleException>(() => app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "DT-BLOCKED",
            SellerId = sellerId,
            Name = "Should Not List",
            Category = "Clothing",
            Condition = "Good",
            AskingPriceCents = 1000,
            CommissionBasisPoints = 2000,
        }));

        // ...but their existing available items can STILL sell!
        // Sale 1: 2026-05-10 23:59:59.999 local (which is 2026-05-11 04:59:59.999 UTC!)
        clock.SetLocalTime(2026, 5, 10, 23, 59, 59, 999);
        SaleRecord s1 = app.Sales.RecordSale(new SaleRequest { ItemId = itemDay1End, SalePriceCents = 10000, ExpectedCommissionBasisPoints = 2000 });

        // Sale 2: 2026-05-11 00:00:00.000 local (exact start of local day 2026-05-11)
        clock.SetLocalTime(2026, 5, 11, 0, 0, 0, 0);
        SaleRecord s2 = app.Sales.RecordSale(new SaleRequest { ItemId = itemDay2Start, SalePriceCents = 5000, ExpectedCommissionBasisPoints = 2000 });

        // Sale 3: 2026-05-12 00:00:00.000 local (exact start of local day 2026-05-12)
        clock.SetLocalTime(2026, 5, 12, 0, 0, 0, 0);
        SaleRecord s3 = app.Sales.RecordSale(new SaleRequest { ItemId = itemDay3Start, SalePriceCents = 2500, ExpectedCommissionBasisPoints = 2000 });

        // Check exact local date boundary reports:
        SalesSummary day10Only = app.Reports.GetSalesSummary(new DateOnly(2026, 5, 10), new DateOnly(2026, 5, 10));
        Assert.Equal(1, day10Only.SaleCount);
        Assert.Equal(s1.SaleId, day10Only.Sales[0].SaleId);
        Assert.Equal(10000, day10Only.GrossSalesCents);
        Assert.Equal(2000, day10Only.StoreCommissionCents);
        Assert.Equal(8000, day10Only.SellerEarningsCents);

        SalesSummary day11Only = app.Reports.GetSalesSummary(new DateOnly(2026, 5, 11), new DateOnly(2026, 5, 11));
        Assert.Equal(1, day11Only.SaleCount);
        Assert.Equal(s2.SaleId, day11Only.Sales[0].SaleId);
        Assert.Equal(5000, day11Only.GrossSalesCents);

        SalesSummary days10To11 = app.Reports.GetSalesSummary(new DateOnly(2026, 5, 10), new DateOnly(2026, 5, 11));
        Assert.Equal(2, days10To11.SaleCount);
        Assert.Equal(15000, days10To11.GrossSalesCents);

        SalesSummary emptyRange = app.Reports.GetSalesSummary(new DateOnly(2026, 5, 1), new DateOnly(2026, 5, 9));
        Assert.Equal(0, emptyRange.SaleCount);
        Assert.Equal(0, emptyRange.GrossSalesCents);

        // Inactive seller appears in Outstanding Balances and Payouts and CAN still receive a payout.
        OutstandingBalancesReport balances = app.Reports.GetOutstandingBalances();
        Assert.Single(balances.Sellers);
        Assert.False(balances.Sellers[0].IsActive);
        Assert.Equal(14000, balances.TotalOwedCents); // $80 + $40 + $20 = $140
        Assert.Equal(3, balances.UnpaidSales.Count);

        clock.SetLocalTime(2026, 5, 12, 23, 59, 59, 999);
        PayoutPreview inactivePreview = app.Payouts.GetPreview(sellerId);
        Assert.False(inactivePreview.SellerIsActive);
        Assert.Equal(14000, inactivePreview.TotalCents);
        Assert.Equal(3, inactivePreview.Sales.Count);

        PayoutRecord payout = app.Payouts.RecordPayout(new PayoutRequest
        {
            SellerId = sellerId,
            ExpectedSaleIds = inactivePreview.SaleIds,
            ExpectedTotalCents = inactivePreview.TotalCents,
            PaymentMethod = "Check",
            ReferenceOrNote = "Final check #402",
        });

        Assert.Equal(14000, payout.TotalAmountCents);
        Assert.Equal(0, app.Sellers.GetUnpaidBalanceCents(sellerId));

        // Verify payout history local date boundaries (paid at 23:59:59.999 on May 12 local = May 13 UTC!)
        PayoutHistoryReport paidMay12 = app.Reports.GetPayoutHistory(new DateOnly(2026, 5, 12), new DateOnly(2026, 5, 12));
        Assert.Single(paidMay12.Payouts);
        Assert.Equal(14000, paidMay12.TotalPaidCents);
        Assert.Equal(payout.PayoutId, paidMay12.Payouts[0].PayoutId);

        PayoutHistoryReport paidMay13 = app.Reports.GetPayoutHistory(new DateOnly(2026, 5, 13), new DateOnly(2026, 5, 13));
        Assert.Empty(paidMay13.Payouts);
        Assert.Equal(0, paidMay13.TotalPaidCents);

        // Invalid range (To < From) throws BusinessRuleException.
        Assert.Throws<BusinessRuleException>(() => app.Reports.GetSalesSummary(new DateOnly(2026, 5, 12), new DateOnly(2026, 5, 10)));
        Assert.Throws<BusinessRuleException>(() => app.Reports.GetPayoutHistory(new DateOnly(2026, 5, 12), new DateOnly(2026, 5, 10)));
    }

    [Fact]
    public void MoneyAndRateParsing_ValidationAndRoundingEdgeCases()
    {
        Assert.True(Money.TryParsePrice("$50", out long cents, out _));
        Assert.Equal(5000, cents);

        Assert.True(Money.TryParsePrice("1,234.56", out cents, out _));
        Assert.Equal(123456, cents);

        Assert.False(Money.TryParsePrice("0", out _, out _));
        Assert.False(Money.TryParsePrice("-10.00", out _, out _));
        Assert.False(Money.TryParsePrice("10.123", out _, out _));
        Assert.False(Money.TryParsePrice("abc", out _, out _));

        Assert.True(Money.TryParseRate("0", out int bp, out _));
        Assert.Equal(0, bp);
        Assert.True(Money.TryParseRate("100%", out bp, out _));
        Assert.Equal(10000, bp);
        Assert.True(Money.TryParseRate("12.75%", out bp, out _));
        Assert.Equal(1275, bp);

        Assert.False(Money.TryParseRate("-0.01", out _, out _));
        Assert.False(Money.TryParseRate("100.01", out _, out _));
        Assert.False(Money.TryParseRate("12.345", out _, out _));

        // 0% commission -> $0.00 commission, full share to seller
        SaleAmounts zeroComm = SaleCalculator.Calculate(5000, 0);
        Assert.Equal(0, zeroComm.CommissionCents);
        Assert.Equal(5000, zeroComm.SellerShareCents);

        // 100% commission -> full commission, $0.00 seller share
        SaleAmounts fullComm = SaleCalculator.Calculate(5000, 10000);
        Assert.Equal(5000, fullComm.CommissionCents);
        Assert.Equal(0, fullComm.SellerShareCents);

        // $0.01 @ 50% = 0.5 cents -> rounds away from zero to 1 cent commission, 0 seller share
        SaleAmounts halfCent = SaleCalculator.Calculate(1, 5000);
        Assert.Equal(1, halfCent.CommissionCents);
        Assert.Equal(0, halfCent.SellerShareCents);
    }

    [Fact]
    public void InventoryIntegrity_CaseInsensitiveCodes_FixedSeller_Withdraw_ZeroShare_AndStalePreviews()
    {
        using var scope = new TestDbScope("integrity");
        AppServices app = scope.Open();

        long sellerA = app.Sellers.AddSeller(new SellerInput { FullName = "Seller A", Phone = "555-222-3333", DefaultCommissionBasisPoints = 2000 });
        long sellerB = app.Sellers.AddSeller(new SellerInput { FullName = "Seller B", Phone = "555-444-5555", DefaultCommissionBasisPoints = 2500 });

        // Phone search ignores punctuation.
        Assert.Single(app.Sellers.Search("555222"));

        long item1 = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "AbC-100",
            SellerId = sellerA,
            Name = "Lamp",
            Category = "Home Decor",
            Condition = "Good",
            AskingPriceCents = 4000,
            CommissionBasisPoints = 2000,
        });

        // Duplicate item code regardless of letter case is rejected.
        Assert.Throws<BusinessRuleException>(() => app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "abc-100",
            SellerId = sellerB,
            Name = "Other Lamp",
            Category = "Home Decor",
            Condition = "Good",
            AskingPriceCents = 4000,
            CommissionBasisPoints = 2500,
        }));

        // Trying to reassign seller on edit is rejected.
        Assert.Throws<BusinessRuleException>(() => app.Inventory.UpdateItem(item1, new ItemInput
        {
            ItemCode = "AbC-100",
            SellerId = sellerB,
            Name = "Lamp",
            Category = "Home Decor",
            Condition = "Good",
            AskingPriceCents = 4000,
            CommissionBasisPoints = 2000,
        }));

        // Editing item's own commission rate while Available succeeds.
        app.Inventory.UpdateItem(item1, new ItemInput
        {
            ItemCode = "AbC-100",
            SellerId = sellerA,
            Name = "Updated Lamp",
            Category = "Home Decor",
            Condition = "Very Good",
            AskingPriceCents = 4500,
            CommissionBasisPoints = 1500,
        });

        // Stale sale form (still expecting 2000 bp instead of updated 1500 bp) is rejected!
        Assert.Throws<SaleConflictException>(() => app.Sales.RecordSale(new SaleRequest
        {
            ItemId = item1,
            SalePriceCents = 4500,
            ExpectedCommissionBasisPoints = 2000,
        }));

        // Withdraw another item and verify it cannot be edited or sold.
        long withdrawnItem = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "WD-1",
            SellerId = sellerA,
            Name = "Withdrawn Vase",
            Category = "Home Decor",
            Condition = "Fair",
            AskingPriceCents = 2000,
            CommissionBasisPoints = 2000,
        });
        app.Inventory.WithdrawItem(withdrawnItem);
        Assert.Equal(ItemStatus.Withdrawn, app.Inventory.GetItem(withdrawnItem).Status);
        Assert.Throws<BusinessRuleException>(() => app.Inventory.UpdateItem(withdrawnItem, new ItemInput
        {
            ItemCode = "WD-1",
            SellerId = sellerA,
            Name = "Nope",
            Category = "Home Decor",
            Condition = "Fair",
            AskingPriceCents = 2000,
            CommissionBasisPoints = 2000,
        }));
        Assert.Throws<SaleConflictException>(() => app.Sales.RecordSale(new SaleRequest
        {
            ItemId = withdrawnItem,
            SalePriceCents = 2000,
            ExpectedCommissionBasisPoints = 2000,
        }));

        // Zero seller share sale (100% commission) creates no payout due.
        long promoItem = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "PROMO-100",
            SellerId = sellerB,
            Name = "Donated Tote",
            Category = "Accessories",
            Condition = "New",
            AskingPriceCents = 1000,
            CommissionBasisPoints = 10000,
        });
        SaleRecord zeroShareSale = app.Sales.RecordSale(new SaleRequest
        {
            ItemId = promoItem,
            SalePriceCents = 1000,
            ExpectedCommissionBasisPoints = 10000,
        });
        Assert.Equal(0, zeroShareSale.SellerShareCents);
        Assert.Equal(0, app.Sellers.GetUnpaidBalanceCents(sellerB));
        Assert.Empty(app.Payouts.GetPreview(sellerB).Sales);

        // Stale payout preview detection: new sale arrives before payout save.
        SaleRecord sale1 = app.Sales.RecordSale(new SaleRequest
        {
            ItemId = item1,
            SalePriceCents = 4000,
            ExpectedCommissionBasisPoints = 1500, // $6.00 commission, $34.00 seller share
        });
        PayoutPreview stalePreview = app.Payouts.GetPreview(sellerA);
        Assert.Equal(3400, stalePreview.TotalCents);

        long item2 = app.Inventory.AddItem(new ItemInput
        {
            ItemCode = "EXTRA-2",
            SellerId = sellerA,
            Name = "Hat",
            Category = "Accessories",
            Condition = "New",
            AskingPriceCents = 2000,
            CommissionBasisPoints = 2000,
        });
        SaleRecord sale2 = app.Sales.RecordSale(new SaleRequest
        {
            ItemId = item2,
            SalePriceCents = 2000,
            ExpectedCommissionBasisPoints = 2000, // $4.00 commission, $16.00 seller share
        });

        var changedEx = Assert.Throws<PayoutPreviewChangedException>(() => app.Payouts.RecordPayout(new PayoutRequest
        {
            SellerId = sellerA,
            ExpectedSaleIds = stalePreview.SaleIds,
            ExpectedTotalCents = stalePreview.TotalCents,
            PaymentMethod = "Cash",
        }));
        Assert.Equal(0, app.Payouts.CountPayouts(sellerA));
        Assert.Equal(5000, changedEx.CurrentPreview.TotalCents); // $34 + $16
        Assert.Equal(2, changedEx.CurrentPreview.Sales.Count);
        Assert.Contains(sale1.SaleId, changedEx.CurrentPreview.SaleIds);
        Assert.Contains(sale2.SaleId, changedEx.CurrentPreview.SaleIds);
    }

    [Fact]
    public void DatabaseEnforcement_ForeignKeys_Triggers_AndSampleData()
    {
        using var scope = new TestDbScope("db_rules");
        var db = new Database(scope.DatabasePath);
        Assert.True(db.Initialize());
        Assert.False(db.Initialize()); // Idempotent on second launch

        // Verify foreign_keys = ON on every connection and invalid FK rejected.
        using (SqliteConnection conn = db.OpenConnection())
        {
            using var fkCmd = conn.CreateCommand();
            fkCmd.CommandText = "PRAGMA foreign_keys;";
            Assert.Equal(1L, Convert.ToInt64(fkCmd.ExecuteScalar()));

            using var badInsert = conn.CreateCommand();
            badInsert.CommandText = """
                INSERT INTO Items (SellerId, ItemCode, Name, Category, Condition, AskingPriceCents, CommissionBasisPoints, Status, CreatedAt)
                VALUES (99999, 'FK-FAIL', 'Ghost', 'Other', 'Good', 1000, 2000, 'Available', '2026-01-01T00:00:00.000Z');
                """;
            Assert.Throws<SqliteException>(() => badInsert.ExecuteNonQuery());
        }

        // Load sample data into this empty separate DB.
        db.LoadSampleData();
        Assert.False(db.IsEmpty());

        // Refuses to load sample data twice into a non-empty database.
        Assert.Throws<InvalidOperationException>(() => db.LoadSampleData());

        var services = new AppServices(db);
        Assert.Equal(4, services.Sellers.Search().Count);
        Assert.Equal(12, services.Inventory.Search(new ItemFilter()).Count);
        Assert.Equal(7, services.Sales.Search(new SaleFilter()).Count);
        Assert.Equal(2, services.Payouts.GetPayoutHistory().Count);

        // Verify AppOptions protects default DB from --sample-data.
        AppOptions defaultDemo = AppOptions.Parse(["--sample-data"]);
        Assert.True(defaultDemo.LoadSampleData);
        Assert.True(defaultDemo.IsCustomDatabase);
        Assert.EndsWith(Database.DemoFileName, defaultDemo.DatabasePath, StringComparison.OrdinalIgnoreCase);

        Assert.Throws<ArgumentException>(() => AppOptions.Parse(["--db", Database.DefaultDatabasePath, "--sample-data"]));
    }
}
