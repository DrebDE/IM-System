using System.Reflection;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>
/// Handles the SQLite database file and opens connections.
/// Every connection enables foreign keys so related records stay consistent.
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

        // Turn the path into a full path and build the SQLite connection string.
        DatabasePath = Path.GetFullPath(databasePath);

        SqliteConnectionStringBuilder builder = new SqliteConnectionStringBuilder();
        builder.DataSource = DatabasePath;
        builder.Mode = SqliteOpenMode.ReadWriteCreate;
        builder.ForeignKeys = true;
        builder.Pooling = false;
        builder.DefaultTimeout = 30;
        _connectionString = builder.ToString();
    }

    public string DatabasePath { get; }

    /// <summary>Default folder: %LOCALAPPDATA%\ConsignmentStore</summary>
    public static string DefaultFolder
    {
        get
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, AppFolderName);
        }
    }

    /// <summary>Default database file: %LOCALAPPDATA%\ConsignmentStore\consignment.db</summary>
    public static string DefaultDatabasePath
    {
        get { return Path.Combine(DefaultFolder, DefaultFileName); }
    }

    /// <summary>Separate demo database file: %LOCALAPPDATA%\ConsignmentStore\consignment-demo.db</summary>
    public static string DefaultDemoDatabasePath
    {
        get { return Path.Combine(DefaultFolder, DemoFileName); }
    }

    /// <summary>
    /// Opens a fresh connection to the SQLite file and enables foreign key checks.
    /// Every repository query uses this method so foreign keys are never forgotten.
    /// </summary>
    public SqliteConnection OpenConnection()
    {
        SqliteConnection connection = new SqliteConnection(_connectionString);
        connection.Open();

        try
        {
            // Step 1: Turn on foreign key constraints and set a 5-second lock wait timeout.
            using SqliteCommand pragmaCommand = connection.CreateCommand();
            pragmaCommand.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;";
            pragmaCommand.ExecuteNonQuery();

            // Step 2: Confirm SQLite actually enabled foreign keys (1 = ON).
            using SqliteCommand checkCommand = connection.CreateCommand();
            checkCommand.CommandText = "PRAGMA foreign_keys;";
            long isForeignKeysOn = Convert.ToInt64(checkCommand.ExecuteScalar());
            if (isForeignKeysOn != 1)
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
    /// Automatically creates the database file and tables on first launch using schema.sql.
    /// If the database is already created (version 1), existing data is preserved.
    /// </summary>
    public bool Initialize()
    {
        // Make sure the folder exists before creating the .db file.
        string? folder = Path.GetDirectoryName(DatabasePath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        using SqliteConnection connection = OpenConnection();

        long version = GetUserVersion(connection);
        if (version > CurrentSchemaVersion)
        {
            throw new InvalidOperationException(
                $"The database at '{DatabasePath}' uses schema version {version}, which is newer than this application supports ({CurrentSchemaVersion}).");
        }

        // Already initialized: do not touch existing tables or data.
        if (version == CurrentSchemaVersion)
        {
            return false;
        }

        // First launch: execute schema.sql inside one transaction.
        using SqliteTransaction transaction = connection.BeginTransaction();
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = ReadEmbeddedScript("schema.sql");
        command.ExecuteNonQuery();
        transaction.Commit();

        return true;
    }

    /// <summary>Reads SQLite's user_version number (0 = brand new empty database).</summary>
    public long GetUserVersion(SqliteConnection connection)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version;";
        return Convert.ToInt64(command.ExecuteScalar());
    }

    /// <summary>Checks whether all four main tables are empty.</summary>
    public bool IsEmpty()
    {
        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT (SELECT COUNT(*) FROM Sellers) " +
            "+ (SELECT COUNT(*) FROM Items) " +
            "+ (SELECT COUNT(*) FROM Sales) " +
            "+ (SELECT COUNT(*) FROM Payouts);";

        long totalRows = Convert.ToInt64(command.ExecuteScalar());
        return totalRows == 0;
    }

    /// <summary>
    /// Runs sample-data.sql inside one transaction to populate an empty demo database.
    /// Refuses to run if the database already has any records.
    /// </summary>
    public void LoadSampleData()
    {
        Initialize();
        if (!IsEmpty())
        {
            throw new InvalidOperationException("Sample data can only be loaded into an empty database.");
        }

        using SqliteConnection connection = OpenConnection();
        using SqliteTransaction transaction = connection.BeginTransaction();
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = ReadEmbeddedScript("sample-data.sql");
        command.ExecuteNonQuery();
        transaction.Commit();
    }

    /// <summary>Reads schema.sql or sample-data.sql that was embedded into the compiled assembly.</summary>
    internal static string ReadEmbeddedScript(string fileName)
    {
        string resourceName = "ConsignmentStore.Core." + fileName;
        using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            throw new InvalidOperationException($"Embedded resource '{resourceName}' was not found.");
        }

        using StreamReader reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
