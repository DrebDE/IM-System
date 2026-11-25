using ConsignmentStore.Core.Models;

namespace ConsignmentStore.Core.Services;

/// <summary>
/// A recoverable, user-facing rule violation (invalid input, duplicate code, item no longer available...).
/// The UI shows <see cref="Exception.Message"/> and keeps the user's entered values.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message, string? field = null) : base(message)
    {
        Field = field;
    }

    /// <summary>Optional name of the input that caused the problem (e.g. "ItemCode").</summary>
    public string? Field { get; }
}

/// <summary>The item can no longer be sold (already sold, withdrawn, or changed since the form loaded).</summary>
public sealed class SaleConflictException : BusinessRuleException
{
    public SaleConflictException(string message) : base(message)
    {
    }
}

/// <summary>
/// The set of unpaid sales changed between the preview and the save. Contains the refreshed preview,
/// which must be shown to the user and confirmed again.
/// </summary>
public sealed class PayoutPreviewChangedException : BusinessRuleException
{
    public PayoutPreviewChangedException(PayoutPreview currentPreview)
        : base(currentPreview.HasAmountDue
            ? "The unpaid sales for this seller changed since the preview was shown. The preview has been refreshed - please review and confirm again."
            : "This seller no longer has any unpaid sales. No payout was recorded.")
    {
        CurrentPreview = currentPreview;
    }

    public PayoutPreview CurrentPreview { get; }
}
