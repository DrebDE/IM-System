using System.Runtime.ExceptionServices;
using ConsignmentStore.Core.Services;

namespace ConsignmentStore.Tests;

/// <summary>Creates an isolated SQLite database file in a temp directory for verification tests.</summary>
internal sealed class TestDbScope : IDisposable
{
    public TestDbScope(string? prefix = null)
    {
        Folder = Path.Combine(Path.GetTempPath(), "ConsignmentStoreTests", (prefix ?? "test") + "_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Folder);
        DatabasePath = Path.Combine(Folder, "test.db");
    }

    public string Folder { get; }
    public string DatabasePath { get; }

    public AppServices Open(TimeProvider? clock = null) => AppServices.Open(DatabasePath, clock);

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(Folder))
            {
                Directory.Delete(Folder, recursive: true);
            }
        }
        catch
        {
            // Ignore cleanup lock contention in temp folder.
        }
    }
}

/// <summary>Controllable clock with explicit local time zone for deterministic date-boundary tests.</summary>
internal sealed class FakeTimeProvider : TimeProvider
{
    private DateTimeOffset _utcNow;
    private readonly TimeZoneInfo _localTimeZone;

    public FakeTimeProvider(DateTimeOffset utcNow, TimeZoneInfo? localTimeZone = null)
    {
        _utcNow = utcNow.ToUniversalTime();
        _localTimeZone = localTimeZone ?? TimeZoneInfo.CreateCustomTimeZone(
            "Test-UTC-5",
            TimeSpan.FromHours(-5),
            "Test Eastern Standard",
            "Test Eastern Standard");
    }

    public override TimeZoneInfo LocalTimeZone => _localTimeZone;

    public override DateTimeOffset GetUtcNow() => _utcNow;

    public void SetUtcNow(DateTimeOffset utcNow) => _utcNow = utcNow.ToUniversalTime();

    public void SetLocalTime(int year, int month, int day, int hour, int minute, int second = 0, int millisecond = 0)
    {
        var local = new DateTime(year, month, day, hour, minute, second, millisecond, DateTimeKind.Unspecified);
        DateTime utc = TimeZoneInfo.ConvertTimeToUtc(local, _localTimeZone);
        _utcNow = new DateTimeOffset(utc, TimeSpan.Zero);
    }

    public void Advance(TimeSpan delta) => _utcNow = _utcNow.Add(delta);
}

/// <summary>Executes WinForms tests on a dedicated STA thread.</summary>
internal static class StaTestRunner
{
    public static void Run(Action action)
    {
        ExceptionDispatchInfo? captured = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                captured = ExceptionDispatchInfo.Capture(ex);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        captured?.Throw();
    }
}
