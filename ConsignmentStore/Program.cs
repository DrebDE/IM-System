namespace ConsignmentStore;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        // Optional: allow passing --db <filepath> to use a separate database file.
        string? customDbPath = null;
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i].Equals("--db", StringComparison.OrdinalIgnoreCase))
            {
                customDbPath = args[i + 1];
            }
        }

        DatabaseHelper db = new DatabaseHelper(customDbPath);
        db.InitializeDatabase();

        Application.Run(new Form1(db));
    }
}
