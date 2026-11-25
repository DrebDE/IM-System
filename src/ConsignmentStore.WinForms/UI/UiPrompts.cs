namespace ConsignmentStore.WinForms.UI;

/// <summary>
/// All message boxes and confirmations go through here so behaviour is consistent
/// (and so automated UI tests can answer prompts without showing modal dialogs).
/// </summary>
internal static class UiPrompts
{
    public const string AppTitle = "Consignment Store";

    /// <summary>Returns true when the user confirms. Default: Yes/No message box, "No" focused.</summary>
    public static Func<IWin32Window?, string, string, bool> ConfirmHandler { get; set; } = (owner, text, caption) =>
        MessageBox.Show(owner, text, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        == DialogResult.Yes;

    /// <summary>Shows a message. Default: OK message box.</summary>
    public static Action<IWin32Window?, string, string, MessageBoxIcon> MessageHandler { get; set; } = (owner, text, caption, icon) =>
        MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, icon);

    public static bool Confirm(IWin32Window? owner, string text, string caption = AppTitle) => ConfirmHandler(owner, text, caption);

    public static void Info(IWin32Window? owner, string text, string caption = AppTitle) =>
        MessageHandler(owner, text, caption, MessageBoxIcon.Information);

    public static void Warn(IWin32Window? owner, string text, string caption = AppTitle) =>
        MessageHandler(owner, text, caption, MessageBoxIcon.Warning);

    public static void Error(IWin32Window? owner, string text, string caption = AppTitle) =>
        MessageHandler(owner, text, caption, MessageBoxIcon.Error);

    /// <summary>Message for an unexpected failure during a save (the transaction was rolled back).</summary>
    public static void SaveFailed(IWin32Window? owner, Exception ex) =>
        Error(owner, "The changes could not be saved. Nothing was written to the database; your entries have been kept so you can try again.\n\nDetails: " + ex.Message);
}
