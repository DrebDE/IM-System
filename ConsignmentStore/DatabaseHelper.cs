using Microsoft.Data.Sqlite;

namespace ConsignmentStore;

public class DatabaseHelper
{
    private readonly string connectionString;

    public DatabaseHelper(string? dbPath = null)
    {
        if (string.IsNullOrWhiteSpace(dbPath))
        {
            string appFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ConsignmentStore");
            Directory.CreateDirectory(appFolder);
            dbPath = Path.Combine(appFolder, "consignment_ph.db");
        }
        else
        {
            string? dir = Path.GetDirectoryName(Path.GetFullPath(dbPath));
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }
        }

        connectionString = $"Data Source={dbPath};Foreign Keys=True";
    }

    private SqliteConnection GetConnection()
    {
        SqliteConnection conn = new SqliteConnection(connectionString);
        conn.Open();

        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON;";
        cmd.ExecuteNonQuery();

        return conn;
    }

    public void InitializeDatabase(bool insertSampleData = true)
    {
        using SqliteConnection conn = GetConnection();

        // Check if table already exists so existing records are kept
        using SqliteCommand checkCmd = conn.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'ConsignmentItems';";
        long exists = Convert.ToInt64(checkCmd.ExecuteScalar());

        if (exists == 1)
        {
            return;
        }

        string schemaPath = Path.Combine(AppContext.BaseDirectory, "schema.sql");
        string sql = File.ReadAllText(schemaPath);

        using SqliteTransaction tx = conn.BeginTransaction();

        using (SqliteCommand createCmd = conn.CreateCommand())
        {
            createCmd.Transaction = tx;
            createCmd.CommandText = sql;
            createCmd.ExecuteNonQuery();
        }

        if (insertSampleData)
        {
            InsertStarterData(conn, tx);
        }

        tx.Commit();
    }

    public static (decimal Commission, decimal Payout) ComputeSplit(decimal price, decimal rate)
    {
        decimal commission = Math.Round(price * (rate / 100m), 2, MidpointRounding.AwayFromZero);
        decimal payout = price - commission;
        return (commission, payout);
    }

    public string GetNextItemCode()
    {
        using SqliteConnection conn = GetConnection();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT IFNULL(MAX(ItemId), 0) FROM ConsignmentItems;";
        int nextNum = 101 + Convert.ToInt32(cmd.ExecuteScalar());

        while (CodeExists(conn, "CS-" + nextNum))
        {
            nextNum++;
        }

        return "CS-" + nextNum;
    }

    private bool CodeExists(SqliteConnection conn, string code)
    {
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM ConsignmentItems WHERE ItemCode = $code COLLATE NOCASE;";
        cmd.Parameters.AddWithValue("$code", code);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public List<ConsignmentItem> GetItems(string search = "", string status = "All")
    {
        List<ConsignmentItem> list = new List<ConsignmentItem>();

        using SqliteConnection conn = GetConnection();
        using SqliteCommand cmd = conn.CreateCommand();

        string query = "SELECT ItemId, ItemCode, SellerName, ItemName, Category, Price, CommissionRate, " +
                       "StoreCommission, SellerPayout, PaymentMethod, Status, SoldAt, PaidAt " +
                       "FROM ConsignmentItems WHERE 1=1";

        if (!string.IsNullOrWhiteSpace(search))
        {
            query += " AND (ItemCode LIKE $search OR SellerName LIKE $search OR ItemName LIKE $search)";
            cmd.Parameters.AddWithValue("$search", "%" + search.Trim() + "%");
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            query += " AND Status = $status";
            cmd.Parameters.AddWithValue("$status", status);
        }

        query += " ORDER BY ItemId DESC;";
        cmd.CommandText = query;

        using SqliteDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            ConsignmentItem item = new ConsignmentItem
            {
                ItemId = reader.GetInt32(0),
                ItemCode = reader.GetString(1),
                SellerName = reader.GetString(2),
                ItemName = reader.GetString(3),
                Category = reader.GetString(4),
                Price = Convert.ToDecimal(reader.GetDouble(5)),
                CommissionRate = Convert.ToDecimal(reader.GetDouble(6)),
                StoreCommission = Convert.ToDecimal(reader.GetDouble(7)),
                SellerPayout = Convert.ToDecimal(reader.GetDouble(8)),
                PaymentMethod = reader.IsDBNull(9) ? "" : reader.GetString(9),
                Status = reader.GetString(10),
                SoldAt = reader.IsDBNull(11) ? "" : reader.GetString(11),
                PaidAt = reader.IsDBNull(12) ? "" : reader.GetString(12)
            };
            list.Add(item);
        }

        return list;
    }

    public int AddItem(ConsignmentItem item)
    {
        string code = string.IsNullOrWhiteSpace(item.ItemCode) ? GetNextItemCode() : item.ItemCode.Trim();
        var (commission, payout) = ComputeSplit(item.Price, item.CommissionRate);

        using SqliteConnection conn = GetConnection();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText =
            "INSERT INTO ConsignmentItems " +
            "(ItemCode, SellerName, ItemName, Category, Price, CommissionRate, StoreCommission, SellerPayout, Status, CreatedAt) " +
            "VALUES ($code, $seller, $name, $category, $price, $rate, $commission, $payout, 'Available', $created) " +
            "RETURNING ItemId;";

        cmd.Parameters.AddWithValue("$code", code);
        cmd.Parameters.AddWithValue("$seller", item.SellerName.Trim());
        cmd.Parameters.AddWithValue("$name", item.ItemName.Trim());
        cmd.Parameters.AddWithValue("$category", item.Category.Trim());
        cmd.Parameters.AddWithValue("$price", (double)item.Price);
        cmd.Parameters.AddWithValue("$rate", (double)item.CommissionRate);
        cmd.Parameters.AddWithValue("$commission", (double)commission);
        cmd.Parameters.AddWithValue("$payout", (double)payout);
        cmd.Parameters.AddWithValue("$created", DateTime.Now.ToString("MM/dd hh:mm tt"));

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public bool UpdateItem(ConsignmentItem item)
    {
        var (commission, payout) = ComputeSplit(item.Price, item.CommissionRate);

        using SqliteConnection conn = GetConnection();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText =
            "UPDATE ConsignmentItems " +
            "SET SellerName = $seller, ItemName = $name, Category = $category, " +
            "    Price = $price, CommissionRate = $rate, StoreCommission = $commission, SellerPayout = $payout " +
            "WHERE ItemId = $id AND Status = 'Available';";

        cmd.Parameters.AddWithValue("$id", item.ItemId);
        cmd.Parameters.AddWithValue("$seller", item.SellerName.Trim());
        cmd.Parameters.AddWithValue("$name", item.ItemName.Trim());
        cmd.Parameters.AddWithValue("$category", item.Category.Trim());
        cmd.Parameters.AddWithValue("$price", (double)item.Price);
        cmd.Parameters.AddWithValue("$rate", (double)item.CommissionRate);
        cmd.Parameters.AddWithValue("$commission", (double)commission);
        cmd.Parameters.AddWithValue("$payout", (double)payout);

        return cmd.ExecuteNonQuery() == 1;
    }

    public bool DeleteItem(int itemId)
    {
        using SqliteConnection conn = GetConnection();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM ConsignmentItems WHERE ItemId = $id AND Status = 'Available';";
        cmd.Parameters.AddWithValue("$id", itemId);
        return cmd.ExecuteNonQuery() == 1;
    }

    public bool MarkAsSold(int itemId, decimal salePrice, decimal rate)
    {
        var (commission, payout) = ComputeSplit(salePrice, rate);
        string status = payout > 0 ? "Unpaid" : "Paid";
        string now = DateTime.Now.ToString("MM/dd hh:mm tt");

        using SqliteConnection conn = GetConnection();
        using SqliteTransaction tx = conn.BeginTransaction();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText =
            "UPDATE ConsignmentItems " +
            "SET Price = $price, CommissionRate = $rate, StoreCommission = $commission, " +
            "    SellerPayout = $payout, Status = $status, SoldAt = $soldAt, PaidAt = $paidAt " +
            "WHERE ItemId = $id AND Status = 'Available';";

        cmd.Parameters.AddWithValue("$id", itemId);
        cmd.Parameters.AddWithValue("$price", (double)salePrice);
        cmd.Parameters.AddWithValue("$rate", (double)rate);
        cmd.Parameters.AddWithValue("$commission", (double)commission);
        cmd.Parameters.AddWithValue("$payout", (double)payout);
        cmd.Parameters.AddWithValue("$status", status);
        cmd.Parameters.AddWithValue("$soldAt", now);
        cmd.Parameters.AddWithValue("$paidAt", payout == 0 ? now : DBNull.Value);

        int rows = cmd.ExecuteNonQuery();
        tx.Commit();
        return rows == 1;
    }

    public bool MarkAsPaid(int itemId, string method)
    {
        using SqliteConnection conn = GetConnection();
        using SqliteTransaction tx = conn.BeginTransaction();
        using SqliteCommand cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText =
            "UPDATE ConsignmentItems " +
            "SET Status = 'Paid', PaidAt = $paidAt, PaymentMethod = $method " +
            "WHERE ItemId = $id AND Status = 'Unpaid';";

        cmd.Parameters.AddWithValue("$id", itemId);
        cmd.Parameters.AddWithValue("$paidAt", DateTime.Now.ToString("MM/dd hh:mm tt"));
        cmd.Parameters.AddWithValue("$method", method);

        int rows = cmd.ExecuteNonQuery();
        tx.Commit();
        return rows == 1;
    }

    private static void InsertStarterData(SqliteConnection conn, SqliteTransaction tx)
    {
        string now = DateTime.Now.ToString("MM/dd hh:mm tt");
        string yesterday = DateTime.Now.AddDays(-1).ToString("MM/dd hh:mm tt");

        using SqliteCommand cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText =
            "INSERT INTO ConsignmentItems (ItemCode, SellerName, ItemName, Category, Price, CommissionRate, StoreCommission, SellerPayout, Status, SoldAt, PaidAt, PaymentMethod, CreatedAt) VALUES " +
            "('CS-101', 'Maria Santos', 'Coach Leather Bag', 'Bags & Wallets', 3500.00, 20.00, 700.00, 2800.00, 'Paid', $y, $y, 'E-Wallet', $y), " +
            "('CS-102', 'Juan Dela Cruz', 'Nike Dunk Low', 'Sneakers & Shoes', 4200.00, 15.00, 630.00, 3570.00, 'Paid', $y, $now, 'Bank Transfer', $y), " +
            "('CS-103', 'Ana Reyes', 'Casio Vintage Watch', 'Watches & Jewelry', 1250.00, 10.00, 125.00, 1125.00, 'Unpaid', $now, NULL, NULL, $y), " +
            "('CS-104', 'Maria Santos', 'Levis Denim Jacket', 'Clothes & Streetwear', 850.00, 20.00, 170.00, 680.00, 'Unpaid', $now, NULL, NULL, $now), " +
            "('CS-105', 'Carlo Mendoza', 'Sony Digicam', 'Gadgets & Tech', 2800.00, 20.00, 560.00, 2240.00, 'Available', NULL, NULL, NULL, $now), " +
            "('CS-106', 'Liza Bautista', 'Pop Mart Figurine', 'Collectibles & Toys', 650.00, 15.00, 97.50, 552.50, 'Available', NULL, NULL, NULL, $now);";

        cmd.Parameters.AddWithValue("$y", yesterday);
        cmd.Parameters.AddWithValue("$now", now);
        cmd.ExecuteNonQuery();
    }
}
