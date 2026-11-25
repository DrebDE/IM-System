using System.Globalization;

namespace ConsignmentStore.Core.Domain;

/// <summary>
/// Converts between UTC instants and the text representation stored in SQLite
/// (yyyy-MM-ddTHH:mm:ss.fffZ, which sorts chronologically), and between local
/// calendar dates and UTC query bounds.
/// </summary>
public static class DbTime
{
    public const string Format = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

    public static string ToDb(DateTimeOffset instant) =>
        instant.UtcDateTime.ToString(Format, CultureInfo.InvariantCulture);

    public static DateTime FromDb(string text) =>
        DateTime.SpecifyKind(
            DateTime.ParseExact(text, Format, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal),
            DateTimeKind.Utc);

    public static DateTime ToLocal(DateTime utc, TimeZoneInfo? zone = null) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone ?? TimeZoneInfo.Local);

    /// <summary>
    /// Returns the UTC instant at which the given local calendar date begins.
    /// Handles the (rare) case where local midnight does not exist because of a DST jump.
    /// </summary>
    public static DateTime StartOfLocalDayUtc(DateOnly date, TimeZoneInfo zone)
    {
        DateTime local = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        while (zone.IsInvalidTime(local))
        {
            local = local.AddMinutes(15);
        }

        return TimeZoneInfo.ConvertTimeToUtc(local, zone);
    }

    /// <summary>
    /// Converts an inclusive local calendar-date range into a half-open UTC range
    /// [fromUtc, toUtcExclusive) formatted for comparison with stored timestamps.
    /// </summary>
    public static (string FromUtc, string ToUtcExclusive) ToUtcBounds(DateOnly from, DateOnly to, TimeZoneInfo zone)
    {
        if (to < from)
        {
            throw new ArgumentException("The end date must be on or after the start date.");
        }

        DateTime start = StartOfLocalDayUtc(from, zone);
        DateTime end = StartOfLocalDayUtc(to.AddDays(1), zone);
        return (ToDb(new DateTimeOffset(start)), ToDb(new DateTimeOffset(end)));
    }

    public static DateOnly LocalToday(TimeProvider clock) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(clock.GetUtcNow().UtcDateTime, clock.LocalTimeZone));
}
