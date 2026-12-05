# Maintainer handoff

Miqat is intended to provide offline prayer times and Adhan for Persian-speaking Windows users. A maintainer can continue from this repository using Git and the .NET CLI. Start with the [documentation index](README.md) and [contributor instructions](AGENTS.md).

## Current revision and completed work

To identify the latest commit in the copy you received, run `git log -1 --format="%h %s"` from its root. The infrastructure milestone is `262fe2c` and the portability milestone is `88aeb89`.

The solution, three project references, console entry point and xUnit smoke test are in place. The repository also contains build, research and backup instructions. See [STATUS.md](STATUS.md) for results and known issues, including the Git ownership issue encountered across Windows accounts.

## Architecture and approved decisions

Core is the independent calculation library. Services, Console and Tests each reference Core. C#, .NET 10 and xUnit are approved for this infrastructure. WPF and MVVM remain proposals. See [ARCHITECTURE.md](ARCHITECTURE.md).

The owner approved eight displayed events, individually configurable playback and automatic Adhan at Fajr, Dhuhr and Maghrib by default. The project must remain transferable across accounts, providers, models, agents and human maintainers. The owner retains design authority. See [REQUIREMENTS.md](REQUIREMENTS.md), [DECISIONS.md](DECISIONS.md) and [DESIGN.md](DESIGN.md).

## Verify and resume

The sanitized pre-authentication 403 responses are in STATUS.md. On the Windows receiver the non-secret settings are in `%LOCALAPPDATA%\MiqatBridge\OAuth\settings.json`. The intended client registration is a Desktop app named Miqat Bridge Windows. Its downloaded Google-issued `installed` JSON belongs in that directory as `desktop-client.json`, outside Git. Settings alone do not authorize a user. Use the Bridge account's Google Cloud project, enable Drive API, and obtain browser consent using a loopback redirect and PKCE. The first authenticated checks should list the intended Inbox, verify one downloaded file's hash and confirm Outbox write access with a single harmless report.

For the requested Drive API path, configure a Google Cloud desktop OAuth client with Drive API enabled and authorize the Windows process for offline access. It needs to list and download intended Inbox files and create and read back report files in Outbox. The `drive.file` scope applies to files the app creates or the user grants to it. Selecting a folder alone does not grant this scope for every externally created file in it. For unattended intake of externally created tasks, a dedicated account with access to the relevant folders can use `drive.readonly` for intake and `drive.file` for app-created reports in an app-authorized Outbox. Keep credentials outside Git. [Drive scopes](https://developers.google.com/workspace/drive/api/guides/api-specific-auth) · [Desktop authorization](https://developers.google.com/identity/protocols/oauth2/native-app)

Use the existing Bridge with this repository root as the exchange folder. A future transport may download messages into Inbox and upload completed reports from Outbox. Preserve local review and approval. Once Windows can list the private Inbox and fetch the known probe directly, test one harmless supported message. Record its ID, byte hashes and UTC receipt and verified cloud return times. Never treat a legacy Outbox file as a new reply.

Windows key-only login and a temporary automatic SFTP delivery through Tehran have been verified. See STATUS.md for the synthetic round trip and the outstanding Google Drive check. Check the second cloud probe by exact path and SHA-256. A late appearance alone does not establish its trigger. The desktop Bridge still reviews local files only. A persistent transport and its permissions require an owner decision. Neither checkout specifies a German server dependency.

Run `node research/compare-tehran-form.mjs` after building to compare the four seasonal form dates. The xUnit suite now also checks four dated Tehran TV schedules in Azar. Seek dated schedules in another season or time-stamped recordings to verify actual audio onset.

Run the C# tests for the approved Mashhad midnight rule and the ten additional observations. Run `node research/compare-bulletins.mjs` to compare the two uniform endpoint conventions independently. See the [combined comparison](RESEARCH.md#combined-midnight-comparison-with-miqat-coordinates).

For the Mashhad midnight residual, start with the [five consecutive bulletins](RESEARCH.md#consecutive-mashhad-regional-bulletins). Seek an independent series when dawn moves earlier and investigate the 10 Azar discrepancy before revising a general calculation rule.

1. From the repository root, follow [BUILD.md](BUILD.md) to restore and build the solution. Run `dotnet test Miqat.slnx --no-build`. The current smoke test checks that the test host can load Core.
2. Review [TASKS.md](TASKS.md) for the remaining calculation, location, time-zone, playback and design questions.
   Reproduce the four-profile comparison with `node research/compare-bulletins.mjs`. Its second table identifies the five uniform Tehran discrepancies to investigate. The .NET build and test commands are independent of Node.
   The [city sample](research/iranian-city-sample.json) is the research input for coordinates. Review the city list and coordinate provenance before adopting a production catalogue.
3. Run the [console examples](BUILD.md) and compare Mashhad, Ahvaz and Qom on 2026-12-02. The C# reference test checks all 45 entries, including the six known residuals documented in [STATUS.md](STATUS.md). Investigate publisher coordinates and rounding before claiming exact second-level agreement. The current authorization covers six events and the console. Separate Asr and Isha definitions, playback and desktop UI need further decisions.
