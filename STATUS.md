# Project status

[Miqat.slnx](Miqat.slnx) builds the offline C# calculation engine and its developer console. The console accepts Gregorian or Solar Hijri dates and any of four bundled Iranian cities. It prints Fajr, sunrise, Dhuhr, sunset, Maghrib and Islamic midnight. Services now models independent playback settings for all eight events. Separate Asr and Isha definitions, settings persistence, desktop UI, scheduling and audio remain open.

## Verified baseline

Verification started from `f873a4e728eac6cc761b3d814f63d5b17855b4ae`. On 2026-12-05, .NET SDK 10.0.404 restored and built Miqat with zero warnings and errors. All 11 tests passed. A fresh Release build of Bridge.Core also succeeded. Test-LocalBridge.ps1 received `local-probe-034c93cc4d034789978481be81969424` at 18:16:22.1905617 UTC and verified its local transport receipt at 18:16:22.2500135 UTC. Receipt SHA-256: `10EADFA1B02CE39411EC28381DF69BFBB37007CF1D76D96A7D0F5606B6931407`.

The active Bridge path is local Windows storage. On 2026-12-05 Bridge.Core.InboxQueue detected synthetic task `local-probe-aae12e522fbc4a80877b92d9aaf25af0` with SHA-256 `638EDC967F2E672AF5F8FB9232DC01E987842EBF1DADDCFEDE7715030F0A800E` at 18:08:08.8980170 UTC. The test read back its local Outbox transport receipt at 18:08:08.9490308 UTC with SHA-256 `7E88E3D9450A07C103167BDAF09F57DEF4D54D2CCD85FE1B8322B5843D32B7CD`. No task was executed or human review simulated. Earlier network tests below are historical.

On 2026-12-05 Windows repeated the Drive v3 requests without an API key or Authorization header. Only error fields and UTC times were recorded.

| UTC | Operation | HTTP | errors[].reason | error.message | details[].reason |
| --- | --- | --- | --- | --- | --- |
| 18:00:09 | Get private folder metadata | 403 | forbidden | Permission denied on the service. | ACCESS_DENIED |
| 18:00:10 | List private Inbox | 403 | forbidden | Permission denied on the service. | ACCESS_DENIED |
| 18:00:11 | Download existing probe bytes | 403 | forbidden | The request is missing a valid API key. | absent |

These requests lacked a Google user identity and an identified application project. The responses do not establish whether the intended project's API is enabled or whether the Bridge account has access to those files. Check each with the authorized desktop client. An API key alone cannot authorize private file access.

The Bridge exchange root on Windows is `D:\Projects\Miqat`, with local Inbox and Outbox directories on fixed NTFS storage. At setup both were empty. The account connector could identify the private Drive folders and the existing 57-byte probe. Direct unauthenticated Drive v3 requests from Windows to get folder metadata, list Inbox children and download the probe returned HTTP 403. The checked local credential locations supplied no Drive OAuth authorization. No new test task was received or report returned via the API. No round-trip ID, checksum or timestamps exist for this attempt.

On 2026-12-05 Windows authenticated to the Tehran server using only the dedicated local key and strict verification of the previously accepted host key. Read-only inspection found Ubuntu 24.04 LTS, two CPUs, 1.9 GiB RAM, 17 GiB free on the root filesystem, a synchronized UTC clock and TCP 22 listening. The only failed systemd unit was swapfile.swap. The swap file was zero bytes and no swap was active.

In a temporary SFTP test, the Windows receiver listed a private server directory before a final JSON file existed. A separate publisher renamed a staged upload to the final name. Automatic polling then found it, downloaded it, and passed it to the existing Bridge.Core.Review reader. After 47.7 seconds from watcher start, the task ID matched and the SHA-256 of all 361 bytes matched at the source, on the server and in the local reader (`723F2FCD8A095F863D8F3C87F3FFE3481A5BE707FA7436C2A927204BF759181E`). The sample required local approval and disabled execution. The test cleaned up the temporary files. No persistent receiver, server queue or desktop integration was installed.

The earlier cloud probe eventually appeared in the Windows Inbox and matched its cloud hash. Its arrival time and trigger are unknown. A second 57-byte cloud copy, `miqat-auto-73wsfzt81g.txt`, was created at 17:22:18 UTC after a negative baseline. The direct monitor and 18 automatic directory scans did not see it. At 17:28:31 UTC it was still absent. The Drive delivery criterion remains open.

On 2026-12-05 all 11 Miqat and 19 separate MiqatBridge tests passed using the existing builds. The separate Bridge checkout was clean at `0f07bd9`. Its task 008 input and base report matched both hashes recorded in the detailed report.

The cloud-to-Windows check is open. The local target was absent at 15:15:56 UTC. At 15:16:19 UTC a Drive-side copy created `miqat-auto-3f3iqh53z1.txt` in the verified Bridge Inbox. Cloud metadata confirmed 57 bytes and SHA-256 `5515002e5e4cb146ad55c3082f6c40dced5fa7e4a70699e9a9e0b1f4e65ec410`. A four-minute exact-path monitor started before creation and an overlapping series of twelve automatic directory scans ten seconds apart both ended without seeing the copy. Explorer was never refreshed. This tests file delivery to Windows. The desktop review UI was not part of this run. The delay's cause is unknown.

On 2026-12-05 the three Tehran Adhan times matched all twelve scheduled starts for 11–14 Azar. The build had zero warnings or errors and all 11 tests passed. [Schedule evidence](RESEARCH.md#tehran-tv-scheduled-adhan-starts)

On 2026-12-05 the Tehran console matched 15 of 20 rounded minutes and one published second in a four-season comparison against the public IRIB city/date form. The maximum difference was 50 seconds. [Tehran evidence](RESEARCH.md#tehran-citydate-form-across-four-seasons)

On 2026-12-03 the expanded regression fixture contained 45 reference values. The C# console matched 39, including 36 of the 39 published minutes. Across two new spring Mashhad bulletins the two midnights and one sunrise displayed one minute late. All seven tests passed and the build reported zero warnings or errors. [Spring comparison](RESEARCH.md#spring-mashhad-validation)

On 2026-12-02 the six-event milestone built with zero warnings and errors and passed all four xUnit cases. The tests compared all 33 archived bulletin entries, reproduced the four known second-level differences, and checked midnight across dates. Console checks covered four cities, city identifiers, both calendars, Persian digits, minute and second output, and invalid input.

At source commit `262fe2c`, SDK 10.0.404 restored all four projects and built them with zero warnings and errors. The test host loaded Core successfully (one test passed), and the console ran. Reproduce these checks with [BUILD.md](BUILD.md).

The portability milestone added local handoff and recovery instructions. Verification using the existing restore assets built all four projects with zero warnings and errors, passed the single smoke test and ran the console successfully.

## Known issues and open work

The Mashhad console now matches all six Esfand midnights. Across the 14 archived midnights, 8 of 12 Mashhad and both Ahvaz results match at publication precision. The other four Mashhad values are one second late.

Five consecutive Mashhad bulletins have now been compared using regional inputs alone. Repeating the same-date Fajr clock reading reproduces four printed midnights exactly and misses one by 5.5 seconds. Using the next bulletin's Fajr is 24.5 to 29.5 seconds late on the four complete pairs. These are research results for 7–11 Azar 1405. [Paired evidence](RESEARCH.md#consecutive-mashhad-regional-bulletins)

The [midnight investigation](RESEARCH.md#investigating-the-24-second-mashhad-midnight-discrepancy) reproduced the Mashhad bulletin's 22:35:57 from its sunset and same-date Fajr clock reading. The approved engine uses that endpoint in Mashhad and next-day dawn elsewhere.

The offline research city sample covers Tehran, Mashhad, Ahvaz and Qom. The solution built with zero warnings and errors and the infrastructure test passed. The desktop city selector is pending.

The Tehran candidate matched all 27 minute-level values and two of six second-level values in the offline comparison. Its largest discrepancy after rounding was 24 seconds for Mashhad midnight. The comparison tool is a standalone research script.

The C# engine matches 30 of 33 original observations, including all 27 minute-level values. On 2026-12-02 in Mashhad its Fajr is one second late, sunrise two seconds late and Maghrib ten seconds early. The updated solution built with zero warnings and errors and passed all seven tests. See [RESEARCH.md](RESEARCH.md).

Git previously reported a repository ownership mismatch when commands ran under a different Windows account. In an owner-verified checkout, a command-scoped exception such as `git -c safe.directory=D:/Projects/Miqat status` works without a global configuration change.

Calculation rules and reference examples await product-owner validation. Feature implementation requires authorization. See [TASKS.md](TASKS.md) for outstanding work and [HANDOFF.md](HANDOFF.md) for where to resume.
