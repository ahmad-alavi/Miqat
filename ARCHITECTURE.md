# Architecture

## Confirmed boundary

The astronomical calculation engine must be independent of the UI. Its planned output is the eight events listed in [REQUIREMENTS.md](REQUIREMENTS.md). Display settings and playback preferences must not change its results. The engine must be callable without a desktop window, an audio device or an internet connection. The exact astronomical method for each event still requires validation.

## Solution structure

`Miqat.slnx` contains four C# projects targeting `net10.0`.

| Project | Responsibility | Project references |
| --- | --- | --- |
| `src/Miqat.Core` | Independent library reserved for astronomical calculations. | None |
| `src/Miqat.Services` | Library reserved for scheduling, audio playback and settings. | Miqat.Core |
| `src/Miqat.Console` | Command-line entry point for exercising future calculations. | Miqat.Core |
| `tests/Miqat.Tests` | xUnit tests. The infrastructure test loads the Core assembly in the test host. | Miqat.Core |

Core uses only the .NET base framework. It has no GUI, network or audio dependencies. WPF and MVVM are proposed for a future desktop project.

## Proposed component responsibilities

- **Calculation engine** accepts explicit date, location and calculation inputs and returns the eight times. The engine has no reference to WPF or view models.
- **Application layer** passes the full result to the presentation layer and uses per-event preferences to determine which times should trigger playback.
- **Desktop adapters** handle the system clock, local preferences and audio output. These responsibilities sit outside the engine.
- **Presentation layer** receives the eight times and the playback settings. The product owner determines how users see and interact with them.

These boundaries beyond UI independence are proposals. The calculation method, time-zone data source, storage format and audio mechanism await decisions.
