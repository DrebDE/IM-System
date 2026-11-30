namespace ConsignmentStore;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        DatabaseHelper db = new DatabaseHelper();
        db.InitializeDatabase();

        Application.Run(new Form1(db));
    }
}
