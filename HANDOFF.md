# Maintainer handoff

Miqat is intended to provide offline prayer times and Adhan for Persian-speaking Windows users. A maintainer can continue from this repository using Git and the .NET CLI. Start with the [documentation index](README.md) and [contributor instructions](AGENTS.md).

## Current revision and completed work

To identify the latest commit in the copy you received, run `git log -1 --format="%h %s"` from its root. The infrastructure milestone is `262fe2c` and the portability milestone is `88aeb89`.

The solution, three project references, console entry point and xUnit smoke test are in place. The repository also contains build, research and backup instructions. See [STATUS.md](STATUS.md) for results and known issues, including the Git ownership issue encountered across Windows accounts.

## Architecture and approved decisions

Core is the independent calculation library. Services, Console and Tests each reference Core. C#, .NET 10 and xUnit are approved for this infrastructure. WPF and MVVM remain proposals. See [ARCHITECTURE.md](ARCHITECTURE.md).

The owner approved eight displayed events, individually configurable playback and automatic Adhan at Fajr, Dhuhr and Maghrib by default. The project must remain transferable across accounts, providers, models, agents and human maintainers. The owner retains design authority. See [REQUIREMENTS.md](REQUIREMENTS.md), [DECISIONS.md](DECISIONS.md) and [DESIGN.md](DESIGN.md).

## Verify and resume

1. From the repository root, follow [BUILD.md](BUILD.md) to restore and build the solution. Run `dotnet test Miqat.slnx --no-build`. The current smoke test checks that the test host can load Core.
2. Review [TASKS.md](TASKS.md) for the remaining calculation, location, time-zone, playback and design questions.
3. Review the dated Tehran comparison and the candidate definitions in [RESEARCH.md](RESEARCH.md) with the owner. Establish the target timetable and what Asr and Isha represent. Collect reference rows with complete inputs, including next-day dawn for midnight. Record approvals in [DECISIONS.md](DECISIONS.md) and obtain authorization before implementing the engine.
