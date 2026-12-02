using System.Globalization;
using System.Text;
using Miqat.Core;

Console.OutputEncoding = Encoding.UTF8;
const string usage = "Miqat.Console <city name or GeoNames ID> <yyyy-MM-dd or sh:yyyy-MM-dd> [--seconds]";
if (args is ["--help"])
{
    Console.WriteLine(usage);
    Console.WriteLine("Use --cities to list cities, or start without arguments for prompts.");
    return 0;
}

void ListCities()
{
    foreach (var item in CityCatalog.Cities)
        Console.WriteLine($"{item.GeonameId}  {item.Name}  {item.PersianName} ({item.PersianProvince})");
    Console.WriteLine("City data: GeoNames (geonames.org), CC BY 4.0. Persian labels by Miqat.");
}

if (args is ["--cities"])
{
    ListCities();
    return 0;
}

string? cityInput;
string? dateInput;
bool seconds = false;
if (args.Length == 0)
{
    ListCities();
    Console.Write("City name or ID: ");
    cityInput = Console.ReadLine();
    if (cityInput is null) return 0;
    Console.Write("Date (Gregorian yyyy-MM-dd or Solar Hijri sh:yyyy-MM-dd): ");
    dateInput = Console.ReadLine();
}
else if (args.Length == 2 || args is [_, _, "--seconds"])
{
    cityInput = args[0];
    dateInput = args[1];
    seconds = args.Length == 3;
}
else
{
    Console.Error.WriteLine(usage);
    return 2;
}

string key = NormalizeDigits(cityInput.Trim());
var city = CityCatalog.Cities.FirstOrDefault(c =>
    c.Name.Equals(key, StringComparison.OrdinalIgnoreCase) || c.PersianName == key ||
    c.GeonameId.ToString(CultureInfo.InvariantCulture) == key);
if (city is null)
{
    Console.Error.WriteLine("Unknown city. Use --cities for supported names and IDs.");
    return 2;
}

string text = NormalizeDigits(dateInput?.Trim() ?? "");
CultureInfo culture = CultureInfo.InvariantCulture;
if (text.StartsWith("sh:", StringComparison.OrdinalIgnoreCase))
{
    text = text[3..];
    culture = new CultureInfo("fa-IR", useUserOverride: false);
    culture.DateTimeFormat.Calendar = new PersianCalendar();
}
if (!DateOnly.TryParseExact(text, "yyyy-MM-dd", culture, DateTimeStyles.None, out var date) ||
    date.Year is < 1800 or > 2200)
{
    Console.Error.WriteLine("Enter a valid date from Gregorian years 1800 to 2200. Example: 2026-12-02 or sh:1405-09-11.");
    return 2;
}

var times = TehranCalculation.Calculate(city, date);
var zone = TimeZoneInfo.FindSystemTimeZoneById(city.TimeZone);
Console.WriteLine(FormattableString.Invariant($"{city.PersianName} ({city.Name})  {date:yyyy-MM-dd}  {city.TimeZone}"));
Show("Fajr", times.Fajr);
Show("Sunrise", times.Sunrise);
Show("Dhuhr", times.Dhuhr);
Show("Sunset", times.Sunset);
Show("Maghrib", times.Maghrib);
Show("Islamic midnight", times.IslamicMidnight);
return 0;

void Show(string name, DateTimeOffset instant)
{
    long unit = seconds ? TimeSpan.TicksPerSecond : TimeSpan.TicksPerMinute;
    long roundedTicks = (instant.UtcTicks + unit / 2) / unit * unit;
    var rounded = TimeZoneInfo.ConvertTime(new DateTimeOffset(roundedTicks, TimeSpan.Zero), zone);
    string day = DateOnly.FromDateTime(rounded.DateTime) == date ? "" : rounded.ToString(" yyyy-MM-dd", CultureInfo.InvariantCulture);
    Console.WriteLine($"{name,-17}{rounded.ToString(seconds ? "HH:mm:ss" : "HH:mm", CultureInfo.InvariantCulture)}{day}");
}

static string NormalizeDigits(string text) => string.Concat(text.Select(c => c switch
{
    >= '۰' and <= '۹' => (char)('0' + c - '۰'),
    >= '٠' and <= '٩' => (char)('0' + c - '٠'),
    _ => c
}));
