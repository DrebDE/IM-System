using Microsoft.Data.Sqlite;

namespace ConsignmentStore;

/// <summary>
/// Handles the SQLite database connection and all simple SQL queries (CRUD + Sale + Payout).
/// Every query uses parameterized SQL ($param) so user input is always safe.
/// </summary>
public class DatabaseHelper
{
    private readonly string _connectionString;

    public string DatabasePath { get; }

    public DatabaseHelper(string? customDatabasePath = null)
    {
        if (string.IsNullOrWhiteSpace(customDatabasePath))
        {
            // Default database location: %LOCALAPPDATA%\ConsignmentStore\consignment_store.db
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ConsignmentStore");
            DatabasePath = Path.Combine(folder, "consignment_store.db");
        }
        else
        {
            DatabasePath = Path.GetFullPath(customDatabasePath);
        }

        // Build a standard SQLite connection string.
        SqliteConnectionStringBuilder builder = new SqliteConnectionStringBuilder();
        builder.DataSource = DatabasePath;
        builder.ForeignKeys = true;
        _connectionString = builder.ToString();
    }

    /// <summary>
    /// Opens a connection to the SQLite database file and enables foreign keys.
    /// </summary>
    private SqliteConnection OpenConnection()
    {
        SqliteConnection connection = new SqliteConnection(_connectionString);
        connection.Open();

        using SqliteCommand pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();

        return connection;
    }

    /// <summary>
    /// Creates the database folder and table on first launch using schema.sql.
    /// On a brand-new database, seeds a few sample rows so the table is ready to demo.
    /// On later launches, all existing data is preserved.
    /// </summary>
    public void InitializeDatabase(bool seedSampleDataIfNew = true)
    {
        string? folder = Path.GetDirectoryName(DatabasePath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        using SqliteConnection connection = OpenConnection();

        // Check if our ConsignmentItems table already exists.
        using SqliteCommand tableCheck = connection.CreateCommand();
        tableCheck.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'ConsignmentItems';";
        long tableExists = Convert.ToInt64(tableCheck.ExecuteScalar());

        if (tableExists == 1)
        {
            return;
        }

        // Read schema.sql from the app folder and create the table.
        string schemaFile = Path.Combine(AppContext.BaseDirectory, "schema.sql");
        string schemaSql = File.ReadAllText(schemaFile);

        using SqliteTransaction transaction = connection.BeginTransaction();

        using (SqliteCommand createCmd = connection.CreateCommand())
        {
            createCmd.Transaction = transaction;
            createCmd.CommandText = schemaSql;
            createCmd.ExecuteNonQuery();
        }

        if (seedSampleDataIfNew)
        {
            SeedSampleRows(connection, transaction);
        }

        using (SqliteCommand setVersion = connection.CreateCommand())
        {
            setVersion.Transaction = transaction;
            setVersion.CommandText = "PRAGMA user_version = 1;";
            setVersion.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    /// <summary>
    /// Calculates the store commission and seller payout using exact decimal math.
    /// Example: $50.00 at 20% -> $10.00 commission, $40.00 seller payout.
    /// Example: $10.05 at 10% -> $1.01 commission, $9.04 seller payout.
    /// </summary>
    public static (decimal Commission, decimal SellerPayout) CalculateSplit(decimal price, decimal commissionRate)
    {
        decimal commission = Math.Round(price * (commissionRate / 100m), 2, MidpointRounding.AwayFromZero);
        decimal sellerPayout = price - commission;
        return (commission, sellerPayout);
    }

    /// <summary>
    /// Loads all consignment items, with optional search (by code, seller, or item name) and status filter.
    /// </summary>
    public List<ConsignmentItem> GetItems(string searchText = "", string statusFilter = "All")
    {
        List<ConsignmentItem> items = new List<ConsignmentItem>();

        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();

        List<string> whereClauses = new List<string>();
        string cleanSearch = (searchText ?? string.Empty).Trim();

        if (cleanSearch.Length > 0)
        {
            whereClauses.Add("(ItemCode LIKE $search OR SellerName LIKE $search OR ItemName LIKE $search)");
            command.Parameters.AddWithValue("$search", "%" + cleanSearch + "%");
        }

        if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
        {
            whereClauses.Add("Status = $status");
            command.Parameters.AddWithValue("$status", statusFilter);
        }

        string sql = "SELECT ItemId, ItemCode, SellerName, SellerPhone, ItemName, Category, " +
                     "Price, CommissionRate, StoreCommission, SellerPayout, Status, SoldAt, PaidAt, PaymentMethod, CreatedAt " +
                     "FROM ConsignmentItems";

        if (whereClauses.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", whereClauses);
        }

        sql += " ORDER BY ItemId DESC;";
        command.CommandText = sql;

        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            ConsignmentItem item = new ConsignmentItem();
            item.ItemId = reader.GetInt32(0);
            item.ItemCode = reader.GetString(1);
            item.SellerName = reader.GetString(2);
            item.SellerPhone = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
            item.ItemName = reader.GetString(4);
            item.Category = reader.GetString(5);
            item.Price = Convert.ToDecimal(reader.GetDouble(6));
            item.CommissionRate = Convert.ToDecimal(reader.GetDouble(7));
            item.StoreCommission = Convert.ToDecimal(reader.GetDouble(8));
            item.SellerPayout = Convert.ToDecimal(reader.GetDouble(9));
            item.Status = reader.GetString(10);
            item.SoldAt = reader.IsDBNull(11) ? string.Empty : reader.GetString(11);
            item.PaidAt = reader.IsDBNull(12) ? string.Empty : reader.GetString(12);
            item.PaymentMethod = reader.IsDBNull(13) ? string.Empty : reader.GetString(13);
            item.CreatedAt = reader.GetString(14);
            items.Add(item);
        }

        return items;
    }

    /// <summary>Adds a new Available consignment item to SQLite.</summary>
    public int AddItem(ConsignmentItem item)
    {
        var (commission, payout) = CalculateSplit(item.Price, item.CommissionRate);

        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO ConsignmentItems " +
            "(ItemCode, SellerName, SellerPhone, ItemName, Category, Price, CommissionRate, StoreCommission, SellerPayout, Status, CreatedAt) " +
            "VALUES ($code, $seller, $phone, $name, $category, $price, $rate, $commission, $payout, 'Available', $createdAt) " +
            "RETURNING ItemId;";

        command.Parameters.AddWithValue("$code", item.ItemCode.Trim());
        command.Parameters.AddWithValue("$seller", item.SellerName.Trim());
        command.Parameters.AddWithValue("$phone", string.IsNullOrWhiteSpace(item.SellerPhone) ? DBNull.Value : item.SellerPhone.Trim());
        command.Parameters.AddWithValue("$name", item.ItemName.Trim());
        command.Parameters.AddWithValue("$category", item.Category.Trim());
        command.Parameters.AddWithValue("$price", (double)item.Price);
        command.Parameters.AddWithValue("$rate", (double)item.CommissionRate);
        command.Parameters.AddWithValue("$commission", (double)commission);
        command.Parameters.AddWithValue("$payout", (double)payout);
        command.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("MM/dd hh:mm tt"));

        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>Updates an Available item's details and recalculates commission & payout.</summary>
    public bool UpdateItem(ConsignmentItem item)
    {
        var (commission, payout) = CalculateSplit(item.Price, item.CommissionRate);

        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE ConsignmentItems " +
            "SET ItemCode = $code, SellerName = $seller, SellerPhone = $phone, ItemName = $name, " +
            "    Category = $category, Price = $price, CommissionRate = $rate, " +
            "    StoreCommission = $commission, SellerPayout = $payout " +
            "WHERE ItemId = $id AND Status = 'Available';";

        command.Parameters.AddWithValue("$id", item.ItemId);
        command.Parameters.AddWithValue("$code", item.ItemCode.Trim());
        command.Parameters.AddWithValue("$seller", item.SellerName.Trim());
        command.Parameters.AddWithValue("$phone", string.IsNullOrWhiteSpace(item.SellerPhone) ? DBNull.Value : item.SellerPhone.Trim());
        command.Parameters.AddWithValue("$name", item.ItemName.Trim());
        command.Parameters.AddWithValue("$category", item.Category.Trim());
        command.Parameters.AddWithValue("$price", (double)item.Price);
        command.Parameters.AddWithValue("$rate", (double)item.CommissionRate);
        command.Parameters.AddWithValue("$commission", (double)commission);
        command.Parameters.AddWithValue("$payout", (double)payout);

        return command.ExecuteNonQuery() == 1;
    }

    /// <summary>Deletes an Available item record by ID.</summary>
    public bool DeleteItem(int itemId)
    {
        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM ConsignmentItems WHERE ItemId = $id AND Status = 'Available';";
        command.Parameters.AddWithValue("$id", itemId);
        return command.ExecuteNonQuery() == 1;
    }

    /// <summary>
    /// Marks an Available item as Sold (Status becomes 'Unpaid' so the seller can be paid out).
    /// Prevents selling an already sold item.
    /// </summary>
    public bool MarkAsSold(int itemId, decimal actualSalePrice, decimal commissionRate)
    {
        var (commission, payout) = CalculateSplit(actualSalePrice, commissionRate);

        // If seller payout is $0.00 (100% commission), no payout is owed so mark directly as Paid.
        string newStatus = payout > 0 ? "Unpaid" : "Paid";
        string timestamp = DateTime.Now.ToString("MM/dd hh:mm tt");

        using SqliteConnection connection = OpenConnection();
        using SqliteTransaction transaction = connection.BeginTransaction();
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "UPDATE ConsignmentItems " +
            "SET Price = $price, CommissionRate = $rate, StoreCommission = $commission, SellerPayout = $payout, " +
            "    Status = $status, SoldAt = $soldAt, PaidAt = $paidAt " +
            "WHERE ItemId = $id AND Status = 'Available';";

        command.Parameters.AddWithValue("$id", itemId);
        command.Parameters.AddWithValue("$price", (double)actualSalePrice);
        command.Parameters.AddWithValue("$rate", (double)commissionRate);
        command.Parameters.AddWithValue("$commission", (double)commission);
        command.Parameters.AddWithValue("$payout", (double)payout);
        command.Parameters.AddWithValue("$status", newStatus);
        command.Parameters.AddWithValue("$soldAt", timestamp);
        command.Parameters.AddWithValue("$paidAt", payout == 0 ? timestamp : DBNull.Value);

        int updated = command.ExecuteNonQuery();
        transaction.Commit();
        return updated == 1;
    }

    /// <summary>
    /// Records a payout to the seller for a Sold ('Unpaid') item and changes Status to 'Paid'.
    /// Prevents paying the same sale twice.
    /// </summary>
    public bool MarkAsPaid(int itemId, string paymentMethod)
    {
        using SqliteConnection connection = OpenConnection();
        using SqliteTransaction transaction = connection.BeginTransaction();
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "UPDATE ConsignmentItems " +
            "SET Status = 'Paid', PaidAt = $paidAt, PaymentMethod = $method " +
            "WHERE ItemId = $id AND Status = 'Unpaid';";

        command.Parameters.AddWithValue("$id", itemId);
        command.Parameters.AddWithValue("$paidAt", DateTime.Now.ToString("MM/dd hh:mm tt"));
        command.Parameters.AddWithValue("$method", paymentMethod.Trim());

        int updated = command.ExecuteNonQuery();
        transaction.Commit();
        return updated == 1;
    }

    private static void SeedSampleRows(SqliteConnection connection, SqliteTransaction transaction)
    {
        string now = DateTime.Now.ToString("MM/dd hh:mm tt");
        string yesterday = DateTime.Now.AddDays(-1).ToString("MM/dd hh:mm tt");

        using SqliteCommand cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = """
            INSERT INTO ConsignmentItems (ItemCode, SellerName, SellerPhone, ItemName, Category, Price, CommissionRate, StoreCommission, SellerPayout, Status, SoldAt, PaidAt, PaymentMethod, CreatedAt) VALUES
            ('CS-101', 'Maria Santos',  '555-0101', 'Leather Handbag', 'Accessories',  80.00, 20.00, 16.00, 64.00, 'Paid',      $yesterday, $yesterday, 'Cash',  $yesterday),
            ('CS-102', 'James Carter',  '555-0102', 'Oak Side Table',  'Furniture',   110.00, 25.00, 27.50, 82.50, 'Paid',      $yesterday, $now,       'Check', $yesterday),
            ('CS-103', 'Priya Patel',   '555-0103', 'Ceramic Vase',    'Home Decor',   10.05, 10.00,  1.01,  9.04, 'Unpaid',    $now,       NULL,       NULL,    $yesterday),
            ('CS-104', 'Maria Santos',  '555-0101', 'Denim Jacket',    'Clothing',     50.00, 20.00, 10.00, 40.00, 'Unpaid',    $now,       NULL,       NULL,    $now),
            ('CS-105', 'Tom Nguyen',    '555-0104', 'Mountain Bike',   'Sports',      250.00, 20.00, 50.00, 200.00, 'Available', NULL,      NULL,       NULL,    $now),
            ('CS-106', 'James Carter',  '555-0102', 'Vintage Camera',  'Electronics',  65.00, 25.00, 16.25, 48.75, 'Available', NULL,      NULL,       NULL,    $now);
            """;
        cmd.Parameters.AddWithValue("$yesterday", yesterday);
        cmd.Parameters.AddWithValue("$now", now);
        cmd.ExecuteNonQuery();
    }
}
