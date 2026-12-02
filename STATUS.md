# Project status

The solution and test infrastructure are complete. [Miqat.slnx](Miqat.slnx) builds two libraries, a developer console and an xUnit project. Core and Services are reserved for future implementation. The console prints a readiness message. There is no prayer-time algorithm, playback implementation or desktop UI.

## Verified baseline

At source commit `262fe2c`, SDK 10.0.404 restored all four projects and built them with zero warnings and errors. The test host loaded Core successfully (one test passed), and the console ran. Reproduce these checks with [BUILD.md](BUILD.md).

The portability milestone added local handoff and recovery instructions. Verification using the existing restore assets built all four projects with zero warnings and errors, passed the single smoke test and ran the console successfully.

## Known issues and open work

The offline research city sample covers Tehran, Mashhad and Ahvaz. After switching the comparison to this file, the Tehran profile reproduced the same 19 exact matches across 23 reference values. The solution built with zero warnings and errors and the infrastructure test passed. The desktop city selector is pending.

The Tehran candidate matched all 17 minute-level values and two of six second-level values in the offline comparison. Its largest discrepancy after rounding was 24 seconds for Mashhad midnight. The comparison tool is a standalone research script.

Four regional IRIB channel bulletins provide 23 offline reference values for Mashhad and Ahvaz across four seasons. One bulletin reports seconds. The future engine still needs comparison with these cases. Asr and Isha have no separate values in the four bulletins. See [RESEARCH.md](RESEARCH.md).

Git previously reported a repository ownership mismatch when commands ran under a different Windows account. In an owner-verified checkout, a command-scoped exception such as `git -c safe.directory=D:/Projects/Miqat status` works without a global configuration change.

Calculation rules and reference examples await product-owner validation. Feature implementation requires authorization. See [TASKS.md](TASKS.md) for outstanding work and [HANDOFF.md](HANDOFF.md) for where to resume.
