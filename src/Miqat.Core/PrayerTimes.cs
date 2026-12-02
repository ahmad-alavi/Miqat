namespace Miqat.Core;

public sealed record PrayerTimes(DateTimeOffset Fajr, DateTimeOffset Sunrise, DateTimeOffset Dhuhr,
    DateTimeOffset Sunset, DateTimeOffset Maghrib, DateTimeOffset IslamicMidnight);

public static class TehranCalculation
{
    private const double Radians = Math.PI / 180;
    private const int MashhadGeoNamesId = 124665;
    private static readonly DateTimeOffset J2000 = new(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);

    public static PrayerTimes Calculate(City city, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(city);
        var zone = TimeZoneInfo.FindSystemTimeZoneById(city.TimeZone);
        // UTC midnight is the origin of the astronomical day. A negative minute
        // offset correctly puts an early Iranian dawn on the previous UTC date.
        var origin = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        DateTimeOffset At(double depression, int direction, int dayOffset = 0) =>
            Solve(origin.AddDays(dayOffset), city, depression, direction);
        DateTimeOffset Local(DateTimeOffset instant) => TimeZoneInfo.ConvertTime(instant, zone);

        var fajr = Local(At(17.7, -1));
        var sunset = At(0.833, 1);
        // Mashhad repeats today's local Fajr clock reading on tomorrow's civil date.
        DateTimeOffset nightEnd = city.GeonameId == MashhadGeoNamesId
            ? TimeZoneInfo.ConvertTimeToUtc(fajr.DateTime.AddDays(1), zone)
            : At(17.7, -1, 1);
        var midnight = sunset + (nightEnd - sunset) / 2;
        return new PrayerTimes(fajr, Local(At(0.833, -1)), Local(At(0, 0)),
            Local(sunset), Local(At(4.5, 1)), Local(midnight));
    }

    private static DateTimeOffset Solve(DateTimeOffset origin, City city, double depression, int direction)
    {
        double utcMinutes = 720 - 4 * city.Longitude;
        double latitude = city.Latitude * Radians;
        double daysFromEpoch = (origin - J2000).TotalDays;
        for (int iteration = 0; iteration < 4; iteration++)
        {
            var (declination, equationMinutes) = SolarPosition(daysFromEpoch + utcMinutes / 1440);
            utcMinutes = 720 - 4 * city.Longitude - equationMinutes;
            if (direction == 0) continue;

            double cosine = (-Math.Sin(depression * Radians) - Math.Sin(latitude) * Math.Sin(declination))
                / (Math.Cos(latitude) * Math.Cos(declination));
            if (cosine is < -1 or > 1)
                throw new ArgumentOutOfRangeException(nameof(city), "The Sun does not cross the requested altitude.");
            utcMinutes += direction * 4 * Math.Acos(cosine) / Radians;
        }
        return origin.AddMinutes(utcMinutes);
    }

    private static (double Declination, double EquationMinutes) SolarPosition(double days)
    {
        double anomaly = (357.529 + 0.98560028 * days) * Radians;
        double meanLongitude = (280.459 + 0.98564736 * days) % 360;
        double longitude = (meanLongitude + 1.915 * Math.Sin(anomaly) + 0.020 * Math.Sin(2 * anomaly)) * Radians;
        double tilt = (23.439 - 0.00000036 * days) * Radians;
        double ascension = Math.Atan2(Math.Cos(tilt) * Math.Sin(longitude), Math.Cos(longitude)) / Radians;
        double equationMinutes = 4 * Math.IEEERemainder(meanLongitude - ascension, 360);
        return (Math.Asin(Math.Sin(tilt) * Math.Sin(longitude)), equationMinutes);
    }
}
