# Decision record

## Confirmed

| Decision | Consequence |
| --- | --- |
| Miqat is an offline Persian Windows application. | Core prayer-time and Adhan functions must work offline. |
| The owner requested local Inbox and Outbox directories under the Miqat project for the existing Bridge. | Continue locally. Google Cloud OAuth and the Tehran server are out of the active workflow. Preserve the existing review and task execution rules. |
| On 2026-12-02 the owner confirmed that the user selects a city to obtain its local prayer times. | Use the selected city for the timetable and its Adhan schedule. The list of supported cities and the source of their coordinates remain open. |
| On 2026-12-02 the owner selected IRIB announcements as the accuracy reference. | For a minute-level announcement, a displayed value one minute earlier or later fails the comparison for that city, date and event. |
| Display Fajr, Sunrise, Dhuhr, Asr, Sunset, Maghrib, Isha and Islamic Midnight. | Playback is configurable for each event. Disabling playback leaves the event visible. |
| Fajr, Dhuhr and Maghrib are the default automatic Adhan events. | The other five events begin with automatic playback disabled. |
| The owner authorized the eight-event playback settings model. | Implement independent settings in Services. Persistence, scheduling, audio and desktop UI remain outside this phase. |
| Keep the calculation engine independent of the UI. | Calculation tests can exercise the engine without loading the desktop UI. |
| The product owner owns UI and visual design decisions. | Record approved design direction in [DESIGN.md](DESIGN.md). |
| Use local Git version control with `main` as the initial branch. | Track documentation and exclude generated .NET and IDE files. |
| Use C#, .NET 10 and xUnit for the infrastructure phase. | Core, Services, Console and Tests share one solution. Services, Console and Tests each reference only Core among the projects. |
| The initial phase covered scaffolding and infrastructure verification. | Further features require separate authorization. |
| On 2026-12-02 the owner authorized an offline six-event C# engine and console selection of city and date. | Implement the six events with reference data using the Tehran profile. Asr and Isha remain open for the full eight-event product. |
| On 2026-12-02 the owner approved the Mashhad midnight rule. | For Mashhad, use the midpoint from sunset to the selected day's Fajr clock time on the next local date. Other cities use the following day's calculated Fajr. |

## Permanent, confirmed portability policy

Miqat must be transferable at every stage to another OpenAI account, AI provider, model, coding agent or human developer.

1. Preserve all essential project knowledge in the local repository so a successor can work without AI chat history.
2. Record architectural decisions, requirements, research, assumptions and significant changes in the local files identified in [README.md](README.md).
3. Avoid unnecessary dependencies on proprietary AI services, accounts and APIs.
4. Keep building, running, testing and maintenance possible with standard development tools and without AI.
5. Document every significant product-owner decision. Place approved UI, graphic and visual identity guidance in [DESIGN.md](DESIGN.md) and link it from the decision record.
6. After each significant development phase, update [STATUS.md](STATUS.md) with the verified state and [HANDOFF.md](HANDOFF.md) with instructions for continuing.
7. Write documentation that both human developers and other AI agents can understand without account-specific context.
8. Keep passwords, API keys, access tokens and account login details out of source code, documentation and Git history.

## Proposed

Evaluate GeoNames as a source of offline city identifiers, coordinates and time zones. The [research sample](research/iranian-city-sample.json) covers the four cities investigated so far. The sample does not define release coverage.

Use the Tehran profile as the first candidate for validating the offline engine. It ranked closest on the archived IRIB bulletins. The confirmed accuracy target is the IRIB announcement for the selected city and date. See [the numerical comparison](RESEARCH.md#which-convention-best-reproduces-the-bulletins).

WPF and MVVM are proposed for future Windows UI development. The component responsibilities in [ARCHITECTURE.md](ARCHITECTURE.md) are proposed within the confirmed engine boundary.

## Open

Any future exchange between separate devices needs a separately selected transport. The local queue test covers one Windows host.

Tehran TV’s 11–14 Azar schedules give a direct reference for scheduled starts. The public city/date form remains secondary. Actual transmission times and seasonal coverage remain open. [Evidence](RESEARCH.md#tehran-tv-scheduled-adhan-starts)

The combined regression check documents the evidence for the approved Mashhad exception and the one-minute loss of accuracy that applying it in Ahvaz would cause.

The broadcaster's general midnight convention remains open. The regional observations support a city-specific choice in Miqat. Two spring Mashhad bulletins favor next-day dawn at minute precision. A second-precision spring series would help evaluate a revision. [Spring comparison](RESEARCH.md#spring-mashhad-validation)

The [calculation reference review](RESEARCH.md) records candidate methods for reproducing IRIB times. Separate Asr and Isha values await evidence or an explicit owner decision on their meaning where the broadcaster supplies none.

The exact astronomical definitions and methods for the eight confirmed events await validation. Offline location and time-zone handling, playback edge cases and desktop technology approval are also tracked in [TASKS.md](TASKS.md).
