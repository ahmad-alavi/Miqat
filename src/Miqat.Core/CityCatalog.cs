using System.Text.Json;

namespace Miqat.Core;

public sealed record City(int GeonameId, string Name, string PersianName, string PersianProvince,
    double Latitude, double Longitude, string TimeZone);

public static class CityCatalog
{
    public static IReadOnlyList<City> Cities { get; } = Load();

    private static IReadOnlyList<City> Load()
    {
        using var stream = typeof(CityCatalog).Assembly.GetManifestResourceStream("Miqat.CityCatalog.json")
            ?? throw new InvalidDataException("Missing embedded city catalogue.");
        using var document = JsonDocument.Parse(stream);
        var cities = document.RootElement.GetProperty("cities").Deserialize<City[]>(JsonSerializerOptions.Web)
            ?? throw new InvalidDataException("Missing city records.");
        return Array.AsReadOnly(cities);
    }
}
