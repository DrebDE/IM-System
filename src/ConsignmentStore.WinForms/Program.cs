using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.Forms;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms;

internal static class Program
{
    /// <summary>The main entry point for the application.</summary>
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            UiPrompts.Error(null, "An unexpected error occurred. Any incomplete sale or payout was rolled back.\n\nDetails: " + e.Exception.Message);

        AppOptions options;
        try
        {
            options = AppOptions.Parse(args);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message + "\n\n" + AppOptions.Usage, UiPrompts.AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return 2;
        }

        if (options.ShowHelp)
        {
            MessageBox.Show(AppOptions.Usage, UiPrompts.AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        }

        AppServices services;
        try
        {
            var database = new Database(options.DatabasePath);
            database.Initialize();
            if (options.LoadSampleData)
            {
                if (database.IsEmpty())
                {
                    database.LoadSampleData();
                }
                else
                {
                    MessageBox.Show($"The demo database already contains data, so the sample data was not loaded again.\n\n{database.DatabasePath}",
                        UiPrompts.AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            services = new AppServices(database);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"The database could not be opened or created:\n{options.DatabasePath}\n\nDetails: {ex.Message}",
                UiPrompts.AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }

        Application.Run(new MainForm(services, options.IsCustomDatabase));
        return 0;
    }
}
