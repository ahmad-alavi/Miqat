using Miqat.Services;

namespace Miqat.Tests;

public class PlaybackSettingsTests
{
    [Fact]
    public void DefaultsEnableOnlyFajrDhuhrAndMaghrib()
    {
        var settings = new PlaybackSettings();

        Assert.Equal(
            (true, false, true, false, false, true, false, false),
            (settings.Fajr, settings.Sunrise, settings.Dhuhr, settings.Asr,
             settings.Sunset, settings.Maghrib, settings.Isha, settings.IslamicMidnight));
    }

    [Fact]
    public void OverridesLeaveOtherEventsAndOriginalSettingsIntact()
    {
        var defaults = new PlaybackSettings();
        var customized = defaults with { Fajr = false, Asr = true, Isha = true };

        Assert.Equal(
            (false, false, true, true, false, true, true, false),
            (customized.Fajr, customized.Sunrise, customized.Dhuhr, customized.Asr,
             customized.Sunset, customized.Maghrib, customized.Isha, customized.IslamicMidnight));
        Assert.Equal(new PlaybackSettings(), defaults);
    }
}
