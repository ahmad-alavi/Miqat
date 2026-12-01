# Tasks

## Documentation baseline

- [x] Record the product scope, eight-time display requirement and default automatic Adhan events.
- [x] Document the independent calculation engine, proposed stack and product owner's design authority.
- [x] Record the eight confirmed events, their Persian names and their individual playback defaults.
- [x] Record the permanent development rules and prepare the local repository with a `main` branch and .NET ignore rules.

## Pending decisions

- [ ] Validate the exact astronomical definition and method for each of the eight confirmed events.
- [ ] Agree on the calculation method, rounding rules and expected results for representative dates and locations.
- [ ] Specify supported locations, how users supply a location offline and which time zone applies to calculations and playback.
- [ ] Define playback behavior when Windows is asleep or the application is closed at a scheduled time.
- [ ] Review the proposed C#, .NET 10, WPF, MVVM and xUnit stack.
- [ ] Obtain UI and visual design direction from the product owner.
- [ ] Obtain authorization to begin implementation.

## Proposed acceptance checks for later implementation

- [ ] Compare engine results with the agreed reference cases without loading the UI.
- [ ] Verify on Windows that all eight times appear with the network disconnected.
- [ ] With default settings, verify automatic Adhan at Fajr, Dhuhr and Maghrib only.
- [ ] Disable playback for a default event and enable it for another time. Verify the new playback behavior and that all eight times remain visible.
