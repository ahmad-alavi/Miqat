# Changelog

## Unreleased

- Added independent playback settings for all eight events with automatic playback enabled by default for Fajr, Dhuhr and Maghrib.

- Clarified the implemented six-event console, approved eight-event display and playback defaults, and outstanding Asr and Isha definitions in the handoff.

### Bridge verification

- Switched the active handoff to local Windows queues and verified one synthetic intake and transport receipt with the existing Bridge.Core.

- Captured sanitized Drive API error reasons and messages per operation before desktop OAuth setup.

- Set up local, Git-ignored Bridge queues and recorded the Windows Drive API authentication blocker.

- Verified key-based SSH and temporary automatic SFTP delivery through Tehran. Checked delayed and fresh cloud probes separately.

- Rechecked task 008 report integrity and recorded the timed cloud Inbox delivery test on Windows.

### Offline calculations

- Added four dated Tehran TV regression cases covering twelve scheduled Adhan starts.

- Added a reproducible 20-value Tehran comparison using both output modes of the offline console.

- Expanded the regional regression fixture to 45 values and recorded two Mashhad spring midnight discrepancies and one sunrise discrepancy.

- Applied the approved Mashhad midnight rule and verified ten additional published midnights. The engine now matches 30 of the original 33 reference values.

- Implemented Fajr, sunrise, Dhuhr, sunset, Maghrib and Islamic midnight with dated, zone-aware results in C#.
- Added console city selection and Gregorian and Solar Hijri date input using the four embedded GeoNames records.
- Compared all 33 IRIB observations in xUnit and recorded the four known residuals at second precision.

### Programming infrastructure

- Added the .NET 10 solution with Core and Services libraries, a console entry point and an xUnit test project.
- Added a smoke test for loading Core independently in the test host.

### Documentation

- Made the 14-case midnight comparison reproducible offline and identified the one-minute Ahvaz regression from a nationwide endpoint change.

- Added a six-day falling-dawn comparison from the Mashhad regional channel, including daily web-form inputs and the observed console discrepancy on five days.

- Compared sunset, Fajr and midnight across five consecutive second-precision Mashhad regional bulletins and recorded the exceptional 10 Azar result.

- Compared four published regional midnight values with paired dates in the IRIB city/date form and documented the source-dependent Mashhad discrepancy.

- Added same-day IRIB cases for Qom and Ahvaz alongside Mashhad, expanded the research city data and repeated the four-profile comparison on all 33 values.

- Added an attributed offline city sample for Tehran, Mashhad and Ahvaz. The research comparison now reads its city coordinates from the sample.

- Recorded offline city selection and an acceptance check for changing the city used for the timetable and upcoming Adhan.

- Compared four published conventions against the regional bulletins with a reproducible offline script. The Tehran convention was the closest in this sample.

- Added four offline reference cases with 23 published event times for Mashhad and Ahvaz, retaining the precision of the regional IRIB channel posts.

- Recorded the owner's requirement to match IRIB announcements at their published precision and documented the provenance of two Qom bulletin leads.

- Compared candidate definitions for all eight events and recorded a published five-event Tehran comparison and a cross-date midnight arithmetic example.

- Recorded the confirmed AI-independence rules and added a local documentation index, requirements reference, handoff, status, build instructions, research record and offline backup procedure.

- Established the project scope, decision record, roadmap and task list for Miqat.
- Recorded the eight-time display requirement, configurable playback and three default automatic Adhan events.
- Documented the independent calculation engine, proposed Windows stack and the product owner's authority over UI and visual design.
- Recorded the eight events in English and Persian, their individual playback defaults and the outstanding validation of astronomical methods.
- Added permanent development rules for project work, verification and reporting.

### Repository

- Prepared the local Git repository with `main` as its initial branch and added ignore rules for .NET build outputs, IDE state and test results.
