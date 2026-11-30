using System.Globalization;

namespace ConsignmentStore.Core.Domain;

/// <summary>
/// Converts and validates USD dollar amounts (stored as integer cents) and
/// commission rates (stored as integer basis points, where 20% = 2000).
/// Uses decimal math instead of float/double so cents never drift.
/// </summary>
public static class Money
{
    public static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    /// <summary>Maximum allowed price: $1,000,000.00 (100,000,000 cents).</summary>
    public const long MaxPriceCents = 100_000_000;

    public const int MinBasisPoints = 0;
    public const int MaxBasisPoints = 10_000;

    public static decimal ToDollars(long cents)
    {
        return cents / 100m;
    }

    public static string Format(long cents)
    {
        return ToDollars(cents).ToString("C2", UsCulture);
    }

    /// <summary>Formats cents for a text box, e.g. 5000 -> "50.00".</summary>
    public static string FormatForInput(long cents)
    {
        return ToDollars(cents).ToString("0.00", UsCulture);
    }

    public static decimal ToPercent(int basisPoints)
    {
        return basisPoints / 100m;
    }

    public static string FormatRate(int basisPoints)
    {
        return ToPercent(basisPoints).ToString("0.00", UsCulture) + "%";
    }

    /// <summary>Formats basis points for a text box, e.g. 2000 -> "20.00".</summary>
    public static string FormatRateForInput(int basisPoints)
    {
        return ToPercent(basisPoints).ToString("0.00", UsCulture);
    }

    /// <summary>
    /// Parses a positive USD price string (such as "50", "$50.00", or "10.05") into integer cents.
    /// Rejects blank, non-numeric, zero/negative, and more than 2 decimal places.
    /// </summary>
    public static bool TryParsePrice(string? text, out long cents, out string error)
    {
        cents = 0;
        string cleaned = (text ?? string.Empty).Trim();

        // Allow an optional leading '$' sign.
        if (cleaned.StartsWith("$"))
        {
            cleaned = cleaned.Substring(1).Trim();
        }

        if (cleaned.Length == 0)
        {
            error = "Enter a price.";
            return false;
        }

        NumberStyles styles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign;
        if (!decimal.TryParse(cleaned, styles, UsCulture, out decimal dollars))
        {
            error = $"'{(text ?? string.Empty).Trim()}' is not a valid dollar amount.";
            return false;
        }

        if (dollars <= 0m)
        {
            error = "The price must be greater than $0.00.";
            return false;
        }

        // Multiply by 100 to convert dollars to cents, and make sure there are no fractional cents.
        decimal totalCents = dollars * 100m;
        if (totalCents != decimal.Truncate(totalCents))
        {
            error = "Prices can have at most two decimal places (whole cents).";
            return false;
        }

        if (totalCents > MaxPriceCents)
        {
            error = $"The price cannot exceed {Format(MaxPriceCents)}.";
            return false;
        }

        cents = (long)totalCents;
        error = string.Empty;
        return true;
    }

    /// <summary>
    /// Parses a commission rate from 0% to 100% (max 2 decimal places) into basis points.
    /// Example: "20" or "20%" -> 2000 basis points.
    /// </summary>
    public static bool TryParseRate(string? text, out int basisPoints, out string error)
    {
        basisPoints = 0;
        string cleaned = (text ?? string.Empty).Trim();

        // Allow an optional trailing '%' sign.
        if (cleaned.EndsWith("%"))
        {
            cleaned = cleaned.Substring(0, cleaned.Length - 1).Trim();
        }

        if (cleaned.Length == 0)
        {
            error = "Enter a commission rate.";
            return false;
        }

        NumberStyles styles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
        if (!decimal.TryParse(cleaned, styles, UsCulture, out decimal percent))
        {
            error = $"'{(text ?? string.Empty).Trim()}' is not a valid commission rate.";
            return false;
        }

        if (percent < 0m || percent > 100m)
        {
            error = "The commission rate must be between 0% and 100%.";
            return false;
        }

        decimal totalBasisPoints = percent * 100m;
        if (totalBasisPoints != decimal.Truncate(totalBasisPoints))
        {
            error = "The commission rate can have at most two decimal places.";
            return false;
        }

        basisPoints = (int)totalBasisPoints;
        error = string.Empty;
        return true;
    }

    public static bool IsValidBasisPoints(int basisPoints)
    {
        return basisPoints >= MinBasisPoints && basisPoints <= MaxBasisPoints;
    }

    public static bool IsValidPriceCents(long cents)
    {
        return cents > 0 && cents <= MaxPriceCents;
    }
}
