using ConsignmentStore.Core.Data;

namespace ConsignmentStore.Core.Services;

/// <summary>Creates and holds the database and all services for one database file.</summary>
public sealed class AppServices
{
    public AppServices(Database database, TimeProvider? clock = null)
    {
        Database = database;
        Clock = clock ?? TimeProvider.System;
        Sellers = new SellerService(database, Clock);
        Inventory = new InventoryService(database, Clock);
        Sales = new SaleService(database, Clock);
        Payouts = new PayoutService(database, Clock);
        Reports = new ReportService(database, Clock);
    }

    public Database Database { get; }
    public TimeProvider Clock { get; }
    public SellerService Sellers { get; }
    public InventoryService Inventory { get; }
    public SaleService Sales { get; }
    public PayoutService Payouts { get; }
    public ReportService Reports { get; }

    /// <summary>Opens (creating if needed) the database at <paramref name="databasePath"/> and returns its services.</summary>
    public static AppServices Open(string databasePath, TimeProvider? clock = null)
    {
        var database = new Database(databasePath);
        database.Initialize();
        return new AppServices(database, clock);
    }
}
