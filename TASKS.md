# Tasks

## Documentation baseline

- [x] Record the product scope, eight-time display requirement and default automatic Adhan events.
- [x] Document the independent calculation engine, proposed stack and product owner's design authority.
- [x] Record the eight confirmed events, their Persian names and their individual playback defaults.
- [x] Record the permanent development rules and prepare the local repository with a `main` branch and .NET ignore rules.

## Programming infrastructure

- [x] Create the .NET 10 solution, the three source projects and the xUnit test project.
- [x] Configure the three references to Core and add a test that loads Core in the test host.
- [x] Restore and build all four projects, pass the xUnit smoke test and run the console entry point.

## Project portability

- [x] Record permanent portability rules and provide local build, status, handoff, research and backup documentation.

## Pending decisions

- [x] Compare candidate definitions for all eight events and record a dated five-event Tehran example in [RESEARCH.md](RESEARCH.md).
- [x] Record IRIB announcements as the owner's accuracy reference.
- [x] Transcribe dated regional bulletins from two cities across four seasons at their published precision.
- [x] Compare four known conventions using a common solar model and quantify the remaining discrepancies.
- [ ] Compare the future engine with every published value in the [IRIB reference cases](tests/Miqat.Tests/ReferenceData/irib-prayer-times.json).

- [ ] Validate the exact astronomical definition and method for each of the eight confirmed events.
- [ ] Agree on the calculation method, rounding rules and expected results for representative dates and locations.
- [x] Record offline selection of a city as the user's way to obtain local times.
- [x] Source an attributed offline sample for Tehran, Mashhad and Ahvaz and use it in the bulletin comparison.
- [ ] Establish the supported city list, coordinate source and time-zone data for calculation and playback.
- [ ] Define playback behavior when Windows is asleep or the application is closed at a scheduled time.
- [ ] Review the proposed WPF and MVVM approach for the desktop UI.
- [ ] Obtain UI and visual design direction from the product owner.
- [ ] Obtain authorization for feature implementation.

## Proposed acceptance checks for later implementation

- [ ] Compare engine results with the agreed reference cases without loading the UI.
- [ ] Verify on Windows that all eight times appear with the network disconnected.
- [x] Collect a same-day reference for Mashhad, Ahvaz and Qom on 11 Azar 1405.
- [ ] Offline, select two supported cities successively for the same date. Check each timetable against that city's reference values and verify that upcoming enabled Adhan events follow the second city's times after the switch.
- [ ] With default settings, verify automatic Adhan at Fajr, Dhuhr and Maghrib only.
- [ ] Disable playback for a default event and enable it for another time. Verify the new playback behavior and that all eight times remain visible.
