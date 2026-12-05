using System.Globalization;
using System.Text.Json;
using Miqat.Core;

namespace Miqat.Tests;

public class PrayerTimesTests
{
    // Transcribed start times from Tehran TV's dated schedules, linked in RESEARCH.md.
    [Theory]
    [InlineData("2026-12-02", "05:27", "11:54", "17:11")]
    [InlineData("2026-12-03", "05:28", "11:54", "17:11")]
    [InlineData("2026-12-04", "05:29", "11:54", "17:11")]
    [InlineData("2026-12-05", "05:30", "11:55", "17:11")]
    public void TehranAdhanMatchesScheduledStartMinutes(string day, string fajr, string dhuhr, string maghrib)
    {
        var date = DateOnly.ParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var city = CityCatalog.Cities.Single(city => city.Name == "Tehran");
        var times = TehranCalculation.Calculate(city, date);
        foreach (var (instant, expected) in new[] { (times.Fajr, fajr), (times.Dhuhr, dhuhr), (times.Maghrib, maghrib) })
        {
            var rounded = instant.AddSeconds(30);
            Assert.Equal(date, DateOnly.FromDateTime(rounded.DateTime));
            Assert.Equal(expected, rounded.ToString("HH:mm", CultureInfo.InvariantCulture));
        }
    }

    [Fact]
    public void ReproducesReferenceComparisonAtBulletinPrecision()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "ReferenceData", "irib-prayer-times.json");
        using var rows = JsonDocument.Parse(File.ReadAllText(path));
        int compared = 0;
        var residuals = new Dictionary<string, long>();
        foreach (var row in rows.RootElement.EnumerateArray())
        {
            var city = CityCatalog.Cities.Single(city => city.Name == row.GetProperty("city").GetString());
            var date = DateOnly.ParseExact(row.GetProperty("date").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var times = TehranCalculation.Calculate(city, date);
            foreach (var entry in row.GetProperty("expected").EnumerateObject())
            {
                var result = entry.Name switch
                {
                    "fajr" => times.Fajr, "sunrise" => times.Sunrise, "dhuhr" => times.Dhuhr,
                    "sunset" => times.Sunset, "maghrib" => times.Maghrib,
                    "islamicMidnight" => times.IslamicMidnight,
                    _ => throw new InvalidDataException(entry.Name)
                };
                string printed = entry.Value.GetString()!;
                long unit = printed.Length == 5 ? TimeSpan.TicksPerMinute : TimeSpan.TicksPerSecond;
                var expected = TimeOnly.ParseExact(printed, printed.Length == 5 ? "HH:mm" : "HH:mm:ss", CultureInfo.InvariantCulture);
                Assert.Equal(date, DateOnly.FromDateTime(result.DateTime));
                long difference = (result.TimeOfDay.Ticks + unit / 2) / unit - expected.Ticks / unit;
                if (difference != 0)
                    residuals.Add($"{city.Name}/{row.GetProperty("date").GetString()}/{entry.Name}", difference);
                compared++;
            }
        }
        Assert.Equal(45, compared);
        Assert.Equal(6, residuals.Count);
        Assert.Equal(1L, residuals["Mashhad/2023-05-20/islamicMidnight"]);
        Assert.Equal(1L, residuals["Mashhad/2025-05-02/sunrise"]);
        Assert.Equal(1L, residuals["Mashhad/2025-05-02/islamicMidnight"]);
        Assert.Equal(1L, residuals["Mashhad/2026-12-02/fajr"]);
        Assert.Equal(2L, residuals["Mashhad/2026-12-02/sunrise"]);
        Assert.Equal(-10L, residuals["Mashhad/2026-12-02/maghrib"]);
    }

    [Theory]
    [InlineData(2026, 12, 31)]
    [InlineData(2020, 3, 20)]
    public void MashhadRepeatsTheLocalFajrClockOnTheFollowingDate(int year, int month, int day)
    {
        var city = CityCatalog.Cities.Single(c => c.Name == "Mashhad");
        var date = new DateOnly(year, month, day);
        var times = TehranCalculation.Calculate(city, date);
        var endpoint = times.IslamicMidnight + (times.IslamicMidnight - times.Sunset);
        var local = TimeZoneInfo.ConvertTime(endpoint, TimeZoneInfo.FindSystemTimeZoneById(city.TimeZone));
        Assert.Equal(date.AddDays(1), DateOnly.FromDateTime(local.DateTime));
        Assert.InRange(Math.Abs((local.TimeOfDay - times.Fajr.TimeOfDay).Ticks), 0L, 1L);
    }

    [Fact]
    public void AdditionalMashhadBulletinsMatchWithinTheObservedPrecision()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "ReferenceData", "additional-midnights.json");
        using var rows = JsonDocument.Parse(File.ReadAllText(path));
        foreach (var row in rows.RootElement.EnumerateArray())
        {
            var city = CityCatalog.Cities.Single(c => c.Name == row.GetProperty("city").GetString());
            var date = DateOnly.ParseExact(row.GetProperty("date").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            string printed = row.GetProperty("midnight").GetString()!;
            var result = TehranCalculation.Calculate(city, date).IslamicMidnight;
            var expected = TimeOnly.Parse(printed, CultureInfo.InvariantCulture);
            long unit = printed.Length == 5 ? TimeSpan.TicksPerMinute : TimeSpan.TicksPerSecond;
            long difference = (result.TimeOfDay.Ticks + unit / 2) / unit - expected.Ticks / unit;
            Assert.Equal(date, DateOnly.FromDateTime(result.DateTime));
            Assert.InRange(Math.Abs(difference), 0L, printed.Length == 5 ? 0L : 1L);
        }
    }

    [Theory]
    [InlineData(2026, 12, 31)]
    [InlineData(2020, 6, 21)]
    public void MidnightUsesElapsedTimeUntilNextDaysDawn(int year, int month, int day)
    {
        var tehran = CityCatalog.Cities.Single(c => c.Name == "Tehran");
        var date = new DateOnly(year, month, day);
        var times = TehranCalculation.Calculate(tehran, date);
        var next = TehranCalculation.Calculate(tehran, date.AddDays(1));
        Assert.Equal(times.Sunset + (next.Fajr - times.Sunset) / 2, times.IslamicMidnight);
        var zone = TimeZoneInfo.FindSystemTimeZoneById(tehran.TimeZone);
        Assert.Equal(zone.GetUtcOffset(times.Dhuhr), times.Dhuhr.Offset);
    }
}
