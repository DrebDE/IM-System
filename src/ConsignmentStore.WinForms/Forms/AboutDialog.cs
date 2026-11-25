using System.Diagnostics;
using System.Reflection;
using ConsignmentStore.Core.Data;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Forms;

/// <summary>Displays application details and the active SQLite database path.</summary>
public partial class AboutDialog : Form
{
    private readonly string _activeDatabasePath;

    public AboutDialog()
        : this(Database.DefaultDatabasePath, isCustomDatabase: false)
    {
    }

    public AboutDialog(string activeDatabasePath, bool isCustomDatabase)
    {
        InitializeComponent();
        _activeDatabasePath = activeDatabasePath;

        string version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";
        lblVersion.Text = $"Version {version}  |  .NET 10 Windows Forms  |  SQLite (Microsoft.Data.Sqlite)";
        lblModeValue.Text = isCustomDatabase
            ? "Custom / Demo database (--db or --sample-data)"
            : "Default store database (Local AppData)";
        lblModeValue.ForeColor = isCustomDatabase ? Color.FromArgb(146, 64, 14) : SystemColors.ControlText;
        txtActivePath.Text = activeDatabasePath;
        txtDefaultPath.Text = Database.DefaultDatabasePath;
    }

    internal string DisplayedDatabasePath => txtActivePath.Text;

    private void BtnCopyPath_Click(object? sender, EventArgs e)
    {
        try
        {
            Clipboard.SetText(_activeDatabasePath);
            lblCopyStatus.Text = "Path copied to clipboard.";
        }
        catch (Exception ex)
        {
            UiPrompts.Warn(this, "Could not copy the path to the clipboard.\n\nDetails: " + ex.Message);
        }
    }

    private void BtnOpenFolder_Click(object? sender, EventArgs e)
    {
        try
        {
            string? folder = Path.GetDirectoryName(_activeDatabasePath);
            if (!string.IsNullOrWhiteSpace(folder) && Directory.Exists(folder))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = folder,
                    UseShellExecute = true,
                });
            }
            else
            {
                UiPrompts.Warn(this, "The database folder does not exist yet.");
            }
        }
        catch (Exception ex)
        {
            UiPrompts.Warn(this, "Could not open the database folder.\n\nDetails: " + ex.Message);
        }
    }
}
