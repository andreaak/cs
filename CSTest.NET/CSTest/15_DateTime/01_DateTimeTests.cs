using NUnit.Framework;
using System.Globalization;

namespace CSTest._15_DateTime;

// DateTime, DateTimeOffset, TimeSpan, formatting/parsing, TimeProvider (.NET 8).
[TestFixture]
public class _01_DateTimeTests
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    [Test]
    public void TestCreationAndParts()
    {
        var d = new DateTime(2024, 2, 29, 13, 45, 30, 123);
        Assert.That((d.Year, d.Month, d.Day), Is.EqualTo((2024, 2, 29)));
        Assert.That((d.Hour, d.Minute, d.Second, d.Millisecond), Is.EqualTo((13, 45, 30, 123)));
        Assert.That(d.DayOfWeek, Is.EqualTo(DayOfWeek.Thursday));
        Assert.That(d.DayOfYear, Is.EqualTo(60));
        Assert.That(d.Date, Is.EqualTo(new DateTime(2024, 2, 29)));
        Assert.That(d.TimeOfDay, Is.EqualTo(new TimeSpan(0, 13, 45, 30, 123)));
        Assert.That(DateTime.IsLeapYear(2024), Is.True);
        Assert.That(DateTime.DaysInMonth(2023, 2), Is.EqualTo(28));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = new DateTime(2023, 2, 29));
    }

    [Test]
    public void TestArithmetic()
    {
        var d = new DateTime(2024, 1, 31);
        Assert.That(d.AddMonths(1), Is.EqualTo(new DateTime(2024, 2, 29)));  // clamps to the last day
        Assert.That(d.AddDays(1), Is.EqualTo(new DateTime(2024, 2, 1)));
        Assert.That(d.AddYears(-1).Year, Is.EqualTo(2023));
        Assert.That(d.AddHours(25).Day, Is.EqualTo(1));

        TimeSpan diff = new DateTime(2024, 3, 1) - new DateTime(2024, 2, 1);
        Assert.That(diff.TotalDays, Is.EqualTo(29));
        Assert.That(d + TimeSpan.FromDays(1), Is.EqualTo(d.AddDays(1)));
        Assert.That(d < d.AddTicks(1), Is.True);
        Assert.That(DateTime.Compare(d, d), Is.EqualTo(0));
    }

    [Test]
    public void TestTimeSpan()
    {
        var t = new TimeSpan(1, 2, 3, 4);   // days, hours, minutes, seconds
        Assert.That(t.Days, Is.EqualTo(1));
        Assert.That(t.TotalHours, Is.EqualTo(26.0 + 3.0 / 60 + 4.0 / 3600).Within(1e-9));
        Assert.That(t.ToString(), Is.EqualTo("1.02:03:04"));
        Assert.That(TimeSpan.FromMinutes(90).ToString(), Is.EqualTo("01:30:00"));
        Assert.That(TimeSpan.Parse("00:01:30", Inv), Is.EqualTo(TimeSpan.FromSeconds(90)));
        Assert.That(TimeSpan.FromSeconds(1).Negate(), Is.EqualTo(TimeSpan.FromSeconds(-1)));
        Assert.That(TimeSpan.FromHours(1).Duration(), Is.EqualTo(TimeSpan.FromMinutes(60)));
        Assert.That(t.ToString("d\\.hh\\:mm"), Is.EqualTo("1.02:03"));
    }

    [Test]
    public void TestFormatting()
    {
        var d = new DateTime(2024, 3, 5, 7, 8, 9);
        Assert.That(d.ToString("yyyy-MM-dd", Inv), Is.EqualTo("2024-03-05"));
        Assert.That(d.ToString("dd/MM/yy HH:mm:ss", Inv), Is.EqualTo("05/03/24 07:08:09"));
        Assert.That(d.ToString("d MMMM yyyy, dddd", Inv), Is.EqualTo("5 March 2024, Tuesday"));
        Assert.That(d.ToString("h:mm tt", Inv), Is.EqualTo("7:08 AM"));
        Assert.That(d.ToString("s", Inv), Is.EqualTo("2024-03-05T07:08:09")); // sortable
        Assert.That(d.ToString("o", Inv), Is.EqualTo("2024-03-05T07:08:09.0000000"));
        Assert.That(d.ToString("D", new CultureInfo("de-DE")), Is.EqualTo("Dienstag, 5. März 2024"));
        Assert.That($"{d:yyyy}", Is.EqualTo("2024"));
    }

    [Test]
    public void TestParsing()
    {
        Assert.That(DateTime.Parse("2024-03-05", Inv), Is.EqualTo(new DateTime(2024, 3, 5)));
        Assert.That(DateTime.ParseExact("05.03.2024", "dd.MM.yyyy", Inv), Is.EqualTo(new DateTime(2024, 3, 5)));
        Assert.That(DateTime.TryParse("garbage", Inv, DateTimeStyles.None, out _), Is.False);
        Assert.That(DateTime.TryParseExact("31/12/2024", "dd/MM/yyyy", Inv, DateTimeStyles.None, out var r), Is.True);
        Assert.That(r.Month, Is.EqualTo(12));
        Assert.Throws<FormatException>(() => DateTime.ParseExact("2024-13-01", "yyyy-MM-dd", Inv));
    }

    [Test]
    public void TestKindAndUtc()
    {
        var utc = new DateTime(2024, 6, 1, 12, 0, 0, DateTimeKind.Utc);
        Assert.That(utc.Kind, Is.EqualTo(DateTimeKind.Utc));
        Assert.That(utc.ToUniversalTime(), Is.EqualTo(utc));
        Assert.That(DateTime.SpecifyKind(utc, DateTimeKind.Unspecified).Kind, Is.EqualTo(DateTimeKind.Unspecified));
        Assert.That(DateTime.UtcNow.Kind, Is.EqualTo(DateTimeKind.Utc));
        Assert.That(DateTime.Now.Kind, Is.EqualTo(DateTimeKind.Local));
        Assert.That(DateTime.Today, Is.EqualTo(DateTime.Now.Date));
    }

    [Test]
    public void TestDateTimeOffset()
    {
        var dto = new DateTimeOffset(2024, 6, 1, 12, 0, 0, TimeSpan.FromHours(2));
        Assert.That(dto.Offset, Is.EqualTo(TimeSpan.FromHours(2)));
        Assert.That(dto.UtcDateTime, Is.EqualTo(new DateTime(2024, 6, 1, 10, 0, 0)));
        Assert.That(dto.ToOffset(TimeSpan.Zero).Hour, Is.EqualTo(10));
        Assert.That(dto == dto.ToOffset(TimeSpan.FromHours(-5)), Is.True); // same instant
        Assert.That(dto.ToUnixTimeSeconds(), Is.EqualTo(1717236000));
        Assert.That(DateTimeOffset.FromUnixTimeSeconds(0).Year, Is.EqualTo(1970));
        Assert.That(dto.ToString("o", Inv), Is.EqualTo("2024-06-01T12:00:00.0000000+02:00"));
    }

    [Test]
    public void TestTimeZone()
    {
        var utc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        TimeZoneInfo zone = TimeZoneInfo.Utc;
        Assert.That(TimeZoneInfo.ConvertTimeFromUtc(utc, zone), Is.EqualTo(utc));
        Assert.That(zone.BaseUtcOffset, Is.EqualTo(TimeSpan.Zero));
        Assert.That(TimeZoneInfo.GetSystemTimeZones(), Is.Not.Empty);
    }

    [Test]
    public void TestDateOnlyTimeOnly()
    {
        var date = new DateOnly(2024, 3, 5);
        var time = new TimeOnly(23, 30);
        Assert.That(date.AddDays(30), Is.EqualTo(new DateOnly(2024, 4, 4)));
        Assert.That(time.AddHours(2), Is.EqualTo(new TimeOnly(1, 30)));      // wraps around midnight
        Assert.That(date.ToDateTime(time), Is.EqualTo(new DateTime(2024, 3, 5, 23, 30, 0)));
        Assert.That(DateOnly.FromDateTime(new DateTime(2020, 1, 2, 3, 4, 5)), Is.EqualTo(new DateOnly(2020, 1, 2)));
        Assert.That(time.IsBetween(new TimeOnly(22, 0), new TimeOnly(1, 0)), Is.True);
        Assert.That(date.ToString("yyyy-MM-dd", Inv), Is.EqualTo("2024-03-05"));
    }

    private sealed class FakeTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static string Greeting(TimeProvider clock) => clock.GetUtcNow().Hour < 12 ? "morning" : "afternoon";

    [Test]
    public void TestTimeProviderForTestability()
    {
        Assert.That(Greeting(new FakeTimeProvider(new DateTimeOffset(2024, 1, 1, 8, 0, 0, TimeSpan.Zero))), Is.EqualTo("morning"));
        Assert.That(Greeting(new FakeTimeProvider(new DateTimeOffset(2024, 1, 1, 15, 0, 0, TimeSpan.Zero))), Is.EqualTo("afternoon"));
        Assert.That(TimeProvider.System.GetUtcNow(), Is.EqualTo(DateTimeOffset.UtcNow).Within(TimeSpan.FromSeconds(5)));
        long start = TimeProvider.System.GetTimestamp();
        Assert.That(TimeProvider.System.GetElapsedTime(start), Is.GreaterThanOrEqualTo(TimeSpan.Zero));
    }

    [Test]
    public void TestStopwatch()
    {
        var sw = Stopwatch.StartNew();   // alias declared in GlobalUsings.cs
        Thread.Sleep(5);
        sw.Stop();
        Assert.That(sw.Elapsed, Is.GreaterThan(TimeSpan.Zero));
        Assert.That(Stopwatch.IsHighResolution, Is.True);
    }
}
