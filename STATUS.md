# Project status

[Miqat.slnx](Miqat.slnx) builds the offline C# calculation engine and its developer console. The console accepts Gregorian or Solar Hijri dates and any of four bundled Iranian cities. It prints Fajr, sunrise, Dhuhr, sunset, Maghrib and Islamic midnight. Separate Asr and Isha definitions, desktop UI and playback remain open.

## Verified baseline

On 2026-12-02 the six-event milestone built with zero warnings and errors and passed all four xUnit cases. The tests compared all 33 archived bulletin entries, reproduced the four known second-level differences, and checked midnight across dates. Console checks covered four cities, city identifiers, both calendars, Persian digits, minute and second output, and invalid input.

At source commit `262fe2c`, SDK 10.0.404 restored all four projects and built them with zero warnings and errors. The test host loaded Core successfully (one test passed), and the console ran. Reproduce these checks with [BUILD.md](BUILD.md).

The portability milestone added local handoff and recovery instructions. Verification using the existing restore assets built all four projects with zero warnings and errors, passed the single smoke test and ran the console successfully.

## Known issues and open work

In a separate six-day Mashhad check (3–8 Esfand 1404), the current console matched the announced midnight on one day and displayed it one minute early on five. Repeating the same-date Fajr with the console's inputs matched all six published minutes. These cases are separate from the initial 33-value regression run. [Inputs and results](RESEARCH.md#mashhad-when-dawn-moves-earlier)

Five consecutive Mashhad bulletins have now been compared using regional inputs alone. Repeating the same-date Fajr clock reading reproduces four printed midnights exactly and misses one by 5.5 seconds. Using the next bulletin's Fajr is 24.5 to 29.5 seconds late on the four complete pairs. These are research results for 7–11 Azar 1405. [Paired evidence](RESEARCH.md#consecutive-mashhad-regional-bulletins)

The [midnight investigation](RESEARCH.md#investigating-the-24-second-mashhad-midnight-discrepancy) reproduced the Mashhad bulletin's 22:35:57 from its own sunset and same-date Fajr clock reading. Cross-checks against the IRIB city/date form show that applying this convention across all cities would lose existing minute-level agreement in two comparisons using the form's inputs. The engine continues to use next-day dawn.

The offline research city sample covers Tehran, Mashhad, Ahvaz and Qom. The solution built with zero warnings and errors and the infrastructure test passed. The desktop city selector is pending.

The Tehran candidate matched all 27 minute-level values and two of six second-level values in the offline comparison. Its largest discrepancy after rounding was 24 seconds for Mashhad midnight. The comparison tool is a standalone research script.

The C# engine matches 29 of 33 published values at bulletin precision. On 2026-12-02 in Mashhad its Fajr was 1 second later, sunrise 2 seconds later, Maghrib 10 seconds earlier and midnight 24 seconds later. All 27 minute-level observations match. Establish the publisher's coordinates and rounding to investigate the residuals. See [RESEARCH.md](RESEARCH.md).

Git previously reported a repository ownership mismatch when commands ran under a different Windows account. In an owner-verified checkout, a command-scoped exception such as `git -c safe.directory=D:/Projects/Miqat status` works without a global configuration change.

Calculation rules and reference examples await product-owner validation. Feature implementation requires authorization. See [TASKS.md](TASKS.md) for outstanding work and [HANDOFF.md](HANDOFF.md) for where to resume.
