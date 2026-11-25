using System.Globalization;

namespace ConsignmentStore.Core.Domain;

/// <summary>
/// Money and commission-rate helpers. Money is always held as integer cents (USD) and
/// commission rates as integer basis points (1% = 100 bp). All parsing and arithmetic
/// uses <see cref="decimal"/> - never floating point.
/// </summary>
public static class Money
{
    /// <summary>Culture used for all currency/number formatting (single store, USD).</summary>
    public static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    /// <summary>Largest accepted price: $1,000,000.00.</summary>
    public const long MaxPriceCents = 100_000_000;

    public const int MinBasisPoints = 0;
    public const int MaxBasisPoints = 10_000;

    public static decimal ToDollars(long cents) => cents / 100m;

    public static string Format(long cents) => ToDollars(cents).ToString("C2", UsCulture);

    /// <summary>Formats a price for an editable text box, e.g. 5000 -> "50.00".</summary>
    public static string FormatForInput(long cents) => ToDollars(cents).ToString("0.00", UsCulture);

    public static decimal ToPercent(int basisPoints) => basisPoints / 100m;

    public static string FormatRate(int basisPoints) => ToPercent(basisPoints).ToString("0.00", UsCulture) + "%";

    /// <summary>Formats a rate for an editable text box, e.g. 2000 -> "20.00".</summary>
    public static string FormatRateForInput(int basisPoints) => ToPercent(basisPoints).ToString("0.00", UsCulture);

    /// <summary>
    /// Parses a positive dollar amount with at most two decimal places ("50", "$1,250.5", "10.05").
    /// </summary>
    public static bool TryParsePrice(string? text, out long cents, out string error)
    {
        cents = 0;
        string s = (text ?? string.Empty).Trim();
        if (s.StartsWith('$'))
        {
            s = s[1..].Trim();
        }

        if (s.Length == 0)
        {
            error = "Enter a price.";
            return false;
        }

        if (!decimal.TryParse(s, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign,
                UsCulture, out decimal dollars))
        {
            error = $"'{text?.Trim()}' is not a valid dollar amount.";
            return false;
        }

        if (dollars <= 0m)
        {
            error = "The price must be greater than $0.00.";
            return false;
        }

        decimal scaled = dollars * 100m;
        if (scaled != decimal.Truncate(scaled))
        {
            error = "Prices can have at most two decimal places (whole cents).";
            return false;
        }

        if (scaled > MaxPriceCents)
        {
            error = $"The price cannot exceed {Format(MaxPriceCents)}.";
            return false;
        }

        cents = (long)scaled;
        error = string.Empty;
        return true;
    }

    /// <summary>
    /// Parses a commission rate percentage from 0 through 100 with at most two decimal places
    /// ("20", "20%", "12.5", "7.25") into basis points.
    /// </summary>
    public static bool TryParseRate(string? text, out int basisPoints, out string error)
    {
        basisPoints = 0;
        string s = (text ?? string.Empty).Trim();
        if (s.EndsWith('%'))
        {
            s = s[..^1].Trim();
        }

        if (s.Length == 0)
        {
            error = "Enter a commission rate.";
            return false;
        }

        if (!decimal.TryParse(s, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, UsCulture, out decimal percent))
        {
            error = $"'{text?.Trim()}' is not a valid commission rate.";
            return false;
        }

        if (percent < 0m || percent > 100m)
        {
            error = "The commission rate must be between 0% and 100%.";
            return false;
        }

        decimal scaled = percent * 100m;
        if (scaled != decimal.Truncate(scaled))
        {
            error = "The commission rate can have at most two decimal places.";
            return false;
        }

        basisPoints = (int)scaled;
        error = string.Empty;
        return true;
    }

    public static bool IsValidBasisPoints(int basisPoints) =>
        basisPoints >= MinBasisPoints && basisPoints <= MaxBasisPoints;

    public static bool IsValidPriceCents(long cents) => cents > 0 && cents <= MaxPriceCents;
}
