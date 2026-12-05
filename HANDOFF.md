# Maintainer handoff

Miqat is intended to provide offline prayer times and Adhan for Persian-speaking Windows users. A maintainer can continue from this repository using Git and the .NET CLI. Start with the [documentation index](README.md) and [contributor instructions](AGENTS.md).

## Current revision and completed work

To identify the latest commit in the copy you received, run `git log -1 --format="%h %s"` from its root. The infrastructure milestone is `262fe2c` and the portability milestone is `88aeb89`.

The solution, three project references, console entry point and xUnit smoke test are in place. The repository also contains build, research and backup instructions. See [STATUS.md](STATUS.md) for results and known issues, including the Git ownership issue encountered across Windows accounts.

## Architecture and approved decisions

Core is the independent calculation library. Services and Console reference Core. Tests reference Core and Services. C#, .NET 10 and xUnit are approved for this infrastructure. WPF and MVVM remain proposals. See [ARCHITECTURE.md](ARCHITECTURE.md).

The owner approved eight displayed events, individually configurable playback and automatic Adhan at Fajr, Dhuhr and Maghrib by default. The project must remain transferable across accounts, providers, models, agents and human maintainers. The owner retains design authority. See [REQUIREMENTS.md](REQUIREMENTS.md), [DECISIONS.md](DECISIONS.md) and [DESIGN.md](DESIGN.md).

## Verify and resume

Use the local Inbox and Outbox under the repository root with the existing Windows Bridge. The Tehran server and Google Cloud OAuth are out of the active workflow. Prior connectivity checks are historical in STATUS.md.

To repeat the local delivery check, build MiqatBridge.Core in Release (project Bridge.Core in the sibling MiqatBridge repository), then run `./tools/Test-LocalBridge.ps1` from PowerShell running on .NET 10. The optional BridgeAssembly argument accepts another build path. Each run publishes a fresh synthetic message, scans it with the real queue using isolated test history, and reads back a transport receipt. Real task reports still follow the existing desktop review and approval process. This workflow covers producers and consumers with access to the same Windows disk.

Run `node research/compare-tehran-form.mjs` after building to compare the four seasonal form dates. The xUnit suite now also checks four dated Tehran TV schedules in Azar. Seek dated schedules in another season or time-stamped recordings to verify actual audio onset.

Run the C# tests for the approved Mashhad midnight rule and the ten additional observations. Run `node research/compare-bulletins.mjs` to compare the two uniform endpoint conventions independently. See the [combined comparison](RESEARCH.md#combined-midnight-comparison-with-miqat-coordinates).

For the Mashhad midnight residual, start with the [five consecutive bulletins](RESEARCH.md#consecutive-mashhad-regional-bulletins). Seek an independent series when dawn moves earlier and investigate the 10 Azar discrepancy before revising a general calculation rule.

1. From the repository root, follow [BUILD.md](BUILD.md) to restore and build the solution. Run `dotnet test Miqat.slnx --no-build`. The current smoke test checks that the test host can load Core.
2. Review [TASKS.md](TASKS.md) for the remaining calculation, location, time-zone, playback and design questions.
   Reproduce the four-profile comparison with `node research/compare-bulletins.mjs`. Its second table identifies the five uniform Tehran discrepancies to investigate. The .NET build and test commands are independent of Node.
   The [city sample](research/iranian-city-sample.json) is the research input for coordinates. Review the city list and coordinate provenance before adopting a production catalogue.
3. Run the [console examples](BUILD.md) and compare Mashhad, Ahvaz and Qom on 2026-12-02. The C# reference test checks all 45 entries, including the six known residuals documented in [STATUS.md](STATUS.md). The offline engine and console currently provide Fajr, sunrise, Dhuhr, sunset, Maghrib and Islamic midnight for a selected city and date.

The [approved product scope](REQUIREMENTS.md) includes those six events plus Asr and Isha. All eight remain visible regardless of playback settings. Automatic Adhan defaults to on for Fajr, Dhuhr and Maghrib and off for the other five events. Services implements the independent settings in `PlaybackSettings`. Persistence, desktop display, scheduling and audio are pending implementation and require separate authorization under [AGENTS.md](AGENTS.md).

Before implementing Asr or Isha, settle which instant each should display when IRIB supplies no separate announcement. For Asr, distinguish the prayer window from the preferred time and select a calculation rule for that instant. For Isha, choose the intended instant and its source before adopting a twilight criterion. The 14° value in the PrayTimes Tehran preset is a candidate. See the [research notes](RESEARCH.md) and [decision record](DECISIONS.md).
