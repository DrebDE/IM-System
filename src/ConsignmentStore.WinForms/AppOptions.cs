using ConsignmentStore.Core.Data;

namespace ConsignmentStore.WinForms;

/// <summary>
/// Command-line options:
///   --db &lt;path&gt;     use a separate database file (verification, training, demo)
///   --sample-data    load the demo data into an empty separate database
///                    (defaults to %LOCALAPPDATA%\ConsignmentStore\consignment-demo.db)
///   --help           show usage
/// </summary>
internal sealed class AppOptions
{
    public const string Usage =
        "Usage: ConsignmentStore.exe [--db <path>] [--sample-data]\n\n" +
        "  --db <path>     Use a separate SQLite database file instead of the default.\n" +
        "  --sample-data   Load demo data into an empty separate database. Without --db this uses\n" +
        "                  %LOCALAPPDATA%\\ConsignmentStore\\consignment-demo.db.\n\n" +
        "Default database: %LOCALAPPDATA%\\ConsignmentStore\\consignment.db";

    public string DatabasePath { get; private set; } = Database.DefaultDatabasePath;
    public bool IsCustomDatabase { get; private set; }
    public bool LoadSampleData { get; private set; }
    public bool ShowHelp { get; private set; }

    public static AppOptions Parse(IReadOnlyList<string> args)
    {
        var options = new AppOptions();
        string? dbPath = null;
        for (int i = 0; i < args.Count; i++)
        {
            string arg = args[i];
            if (arg.StartsWith("--db=", StringComparison.OrdinalIgnoreCase))
            {
                dbPath = arg["--db=".Length..];
            }
            else if (arg.Equals("--db", StringComparison.OrdinalIgnoreCase))
            {
                if (i + 1 >= args.Count)
                {
                    throw new ArgumentException("--db requires a file path.");
                }

                dbPath = args[++i];
            }
            else if (arg.Equals("--sample-data", StringComparison.OrdinalIgnoreCase))
            {
                options.LoadSampleData = true;
            }
            else if (arg is "--help" or "-h" or "/?")
            {
                options.ShowHelp = true;
            }
            else
            {
                throw new ArgumentException($"Unknown argument '{arg}'.");
            }
        }

        if (dbPath is not null)
        {
            if (string.IsNullOrWhiteSpace(dbPath))
            {
                throw new ArgumentException("--db requires a file path.");
            }

            options.DatabasePath = Path.GetFullPath(Environment.ExpandEnvironmentVariables(dbPath.Trim('"')));
        }
        else if (options.LoadSampleData)
        {
            options.DatabasePath = Database.DefaultDemoDatabasePath;
        }

        options.IsCustomDatabase = !string.Equals(options.DatabasePath, Path.GetFullPath(Database.DefaultDatabasePath),
            StringComparison.OrdinalIgnoreCase);

        if (options.LoadSampleData && !options.IsCustomDatabase)
        {
            throw new ArgumentException("Sample data can only be loaded into a separate database, not the default store database.");
        }

        return options;
    }
}
