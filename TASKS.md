# Tasks

## Documentation baseline

- [x] Align the handoff with the approved eight-event display and playback defaults and verify the current six-event build and local Bridge receipt.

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

- [x] Record direct Windows Drive error fields before authentication to distinguish observed failures from untested project or file permissions.

- [x] Prepare local Inbox and Outbox directories and check Windows Drive API access to the private folder and existing probe.
- [x] Verify same-machine delivery with the existing Bridge reader and a local test receipt, including both hashes and UTC times.

- [x] Verify key-only Tehran SSH and automatic receipt of a synthetic SFTP file with the real local Bridge reader.

- [x] Compare Tehran’s three scheduled Adhan starts on four consecutive dates with the console and the same-day IRIB form.

- [x] Archive four seasonal Tehran form rows and verify both display precisions through the offline console.

- [x] Compare candidate definitions for all eight events and record a dated five-event Tehran example in [RESEARCH.md](RESEARCH.md).
- [x] Record IRIB announcements as the owner's accuracy reference.
- [x] Transcribe dated regional bulletins from two cities across four seasons at their published precision.
- [x] Compare four known conventions using a common solar model and quantify the remaining discrepancies.
- [x] Implement the authorized six-event C# engine and offline console city/date selection.
- [x] Compare all 33 published values in the [IRIB reference cases](tests/Miqat.Tests/ReferenceData/irib-prayer-times.json) in xUnit.
- [ ] Investigate the three remaining Mashhad differences in the original reference set and four one-second differences in the additional midnight series.
- [x] Apply the approved Mashhad midnight rule and check all 14 published midnight observations.
- [x] Compare same-date and following-date Fajr for the four regional midnight observations using consecutive dates from the IRIB web form.
- [x] Compare five consecutive second-precision Mashhad bulletins from the same regional channel, including four complete next-dawn pairs.
- [x] Validate all six events against two independent spring Mashhad bulletins and compare their midnights with both endpoints.
- [ ] Check whether the same-date Fajr pattern persists in a second-precision regional series when dawn moves earlier.
- [x] Compare six consecutive falling-dawn Mashhad bulletins at their published minute precision and quantify the five additional production misses.
- [x] Compare both endpoint rules across all 14 distinct archived midnight values and identify the Ahvaz regression.

- [ ] Validate the exact astronomical definition and method for each of the eight confirmed events.
- [ ] Agree on the calculation method, rounding rules and expected results for representative dates and locations.
- [x] Record offline selection of a city as the user's way to obtain local times.
- [x] Source an attributed offline sample for Tehran, Mashhad and Ahvaz and use it in the bulletin comparison.
- [ ] Establish the supported city list, coordinate source and time-zone data for calculation and playback.
- [ ] Define playback behavior when Windows is asleep or the application is closed at a scheduled time.
- [ ] Review the proposed WPF and MVVM approach for the desktop UI.
- [ ] Obtain UI and visual design direction from the product owner.
- [x] Obtain authorization for the six-event engine and developer console.

## Playback settings

- [x] Implement the authorized eight independent playback settings and cover defaults and overrides with xUnit.

## Proposed acceptance checks for later implementation

- [x] Compare the six-event engine with the published reference cases without loading the UI.
- [ ] Verify on Windows that all eight times appear with the network disconnected.
- [x] Collect a same-day reference for Mashhad, Ahvaz and Qom on 11 Azar 1405.
- [ ] Offline, select two supported cities successively for the same date. Check each timetable against that city's reference values and verify that upcoming enabled Adhan events follow the second city's times after the switch.
- [ ] With default settings, verify automatic Adhan at Fajr, Dhuhr and Maghrib only.
- [ ] Disable playback for a default event and enable it for another time. Verify the new playback behavior and that all eight times remain visible.
