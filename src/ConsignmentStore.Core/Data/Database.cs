using System.Reflection;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>
/// Owns the SQLite database file: opens connections (with foreign keys enforced on every
/// connection) and creates the schema from the embedded schema.sql on first use.
/// </summary>
public sealed class Database
{
    public const int CurrentSchemaVersion = 1;
    public const string AppFolderName = "ConsignmentStore";
    public const string DefaultFileName = "consignment.db";
    public const string DemoFileName = "consignment-demo.db";

    private readonly string _connectionString;

    public Database(string databasePath)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException("A database path is required.", nameof(databasePath));
        }

        DatabasePath = Path.GetFullPath(databasePath);
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
            Pooling = false,
            DefaultTimeout = 30,
        }.ToString();
    }

    public string DatabasePath { get; }

    /// <summary>%LOCALAPPDATA%\ConsignmentStore</summary>
    public static string DefaultFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppFolderName);

    /// <summary>%LOCALAPPDATA%\ConsignmentStore\consignment.db</summary>
    public static string DefaultDatabasePath => Path.Combine(DefaultFolder, DefaultFileName);

    /// <summary>%LOCALAPPDATA%\ConsignmentStore\consignment-demo.db (sample data only).</summary>
    public static string DefaultDemoDatabasePath => Path.Combine(DefaultFolder, DemoFileName);

    /// <summary>Opens a new connection with foreign keys enabled.</summary>
    public SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;";
            command.ExecuteNonQuery();

            command.CommandText = "PRAGMA foreign_keys;";
            if (Convert.ToInt64(command.ExecuteScalar()) != 1)
            {
                throw new InvalidOperationException("SQLite foreign key enforcement could not be enabled.");
            }
        }
        catch
        {
            connection.Dispose();
            throw;
        }

        return connection;
    }

    /// <summary>
    /// Creates the database file and schema if needed. Existing data is never modified.
    /// Returns true when the schema was created by this call.
    /// </summary>
    public bool Initialize()
    {
        string? folder = Path.GetDirectoryName(DatabasePath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        using var connection = OpenConnection();
        long version = GetUserVersion(connection);
        if (version > CurrentSchemaVersion)
        {
            throw new InvalidOperationException(
                $"The database at '{DatabasePath}' uses schema version {version}, which is newer than this application supports ({CurrentSchemaVersion}).");
        }

        if (version == CurrentSchemaVersion)
        {
            return false;
        }

        using var transaction = connection.BeginTransaction();
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = ReadEmbeddedScript("schema.sql");
            command.ExecuteNonQuery();
        }

        transaction.Commit();
        return true;
    }

    public long GetUserVersion(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version;";
        return Convert.ToInt64(command.ExecuteScalar());
    }

    /// <summary>True when the database contains no sellers, items, sales or payouts.</summary>
    public bool IsEmpty()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT (SELECT COUNT(*) FROM Sellers) + (SELECT COUNT(*) FROM Items) + (SELECT COUNT(*) FROM Sales) + (SELECT COUNT(*) FROM Payouts);";
        return Convert.ToInt64(command.ExecuteScalar()) == 0;
    }

    /// <summary>
    /// Loads the embedded sample-data.sql into this (empty) database in one transaction.
    /// Refuses to run against a database that already contains data.
    /// </summary>
    public void LoadSampleData()
    {
        Initialize();
        if (!IsEmpty())
        {
            throw new InvalidOperationException("Sample data can only be loaded into an empty database.");
        }

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = ReadEmbeddedScript("sample-data.sql");
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    internal static string ReadEmbeddedScript(string name)
    {
        string resourceName = "ConsignmentStore.Core." + name;
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' was not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
