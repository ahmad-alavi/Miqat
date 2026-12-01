# Decision record

## Confirmed

| Decision | Consequence |
| --- | --- |
| Miqat is an offline Persian Windows application. | Core prayer-time and Adhan functions must work offline. |
| Display Fajr, Sunrise, Dhuhr, Asr, Sunset, Maghrib, Isha and Islamic Midnight. | Playback is configurable for each event. Disabling playback leaves the event visible. |
| Fajr, Dhuhr and Maghrib are the default automatic Adhan events. | The other five events begin with automatic playback disabled. |
| Keep the calculation engine independent of the UI. | Calculation tests can exercise the engine without loading the desktop UI. |
| The product owner owns UI and visual design decisions. | Record approved design direction in [DESIGN.md](DESIGN.md). |
| Use local Git version control with `main` as the initial branch. | Track documentation and exclude generated .NET and IDE files. |
| Use C#, .NET 10 and xUnit for the infrastructure phase. | Core, Services, Console and Tests share one solution. Services, Console and Tests each reference only Core among the projects. |
| Limit this phase to scaffolding and infrastructure verification. | Calculation algorithms and application features require further authorization. |

## Proposed

WPF and MVVM are proposed for future Windows UI development. The component responsibilities in [ARCHITECTURE.md](ARCHITECTURE.md) are proposed within the confirmed engine boundary.

## Open

The exact astronomical definitions and methods for the eight confirmed events await validation. Offline location and time-zone handling, playback edge cases and desktop technology approval are also tracked in [TASKS.md](TASKS.md).
