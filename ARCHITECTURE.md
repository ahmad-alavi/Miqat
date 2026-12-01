# Architecture

## Confirmed boundary

The astronomical calculation engine must be independent of the UI. It computes the eight events listed in [PROJECT.md](PROJECT.md). Display settings and playback preferences must not change its results. The engine must be callable without a desktop window, an audio device or an internet connection. The exact astronomical method for each event still requires validation.

## Proposed stack

| Technology | Proposed role |
| --- | --- |
| C# and .NET 10 | Language and runtime |
| WPF | Windows desktop UI |
| MVVM | Separation of presentation state from views |
| xUnit | Automated tests, including calculation tests independent of WPF |

## Proposed component responsibilities

- **Calculation engine** accepts explicit date, location and calculation inputs and returns the eight times. The engine has no reference to WPF or view models.
- **Application layer** passes the full result to the presentation layer and uses per-event preferences to determine which times should trigger playback.
- **Desktop adapters** handle the system clock, local preferences and audio output. These responsibilities sit outside the engine.
- **Presentation layer** receives the eight times and the playback settings. The product owner determines how users see and interact with them.

These boundaries beyond UI independence are proposals. The calculation method, time-zone data source, storage format, audio mechanism and project layout await decisions.
