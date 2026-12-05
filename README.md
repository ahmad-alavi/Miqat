# Miqat

> میقات در حال توسعه است و هنوز نسخهٔ قابل نصب برای ویندوز منتشر نشده است.

Miqat is an offline Persian Windows prayer-time and Adhan project. The current executable is a developer console. Start a transfer with [HANDOFF.md](HANDOFF.md) and follow [BUILD.md](BUILD.md) to run it with the .NET CLI.

## Local documentation

The developer console calculates six local prayer-related times offline for Tehran, Mashhad, Qom and Ahvaz. Run `dotnet run --project src/Miqat.Console -- Mashhad 2026-12-02` or follow the [interactive and Persian-date examples](BUILD.md).

| Question | Primary reference |
| --- | --- |
| What is the project for? | [Project scope](PROJECT.md) |
| What must the product do? | [Requirements and per-event defaults](REQUIREMENTS.md) |
| How are the projects connected? | [Architecture](ARCHITECTURE.md) |
| What has the owner approved? | [Decision record](DECISIONS.md) |
| What visual guidance has the owner approved? | [Design record](DESIGN.md) |
| How should contributors work? | [Contributor instructions](AGENTS.md) |
| What do we know, and what are we assuming? | [Research and assumptions](RESEARCH.md) |
| What works at the current milestone? | [Status and verification](STATUS.md) |
| Where should a new maintainer resume? | [Handoff](HANDOFF.md) |
| How do I build, run and test? | [Build instructions](BUILD.md) |
| What tasks remain, and in what proposed sequence? | [Task list](TASKS.md) and [roadmap](ROADMAP.md) |
| What changed? | [Changelog](CHANGELOG.md) |
| How can I transfer or recover committed work offline? | [Local backup and recovery](BACKUP.md) |
