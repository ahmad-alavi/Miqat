namespace Miqat.Services;

public sealed record PlaybackSettings
{
    public bool Fajr { get; init; } = true;
    public bool Sunrise { get; init; }
    public bool Dhuhr { get; init; } = true;
    public bool Asr { get; init; }
    public bool Sunset { get; init; }
    public bool Maghrib { get; init; } = true;
    public bool Isha { get; init; }
    public bool IslamicMidnight { get; init; }
}
