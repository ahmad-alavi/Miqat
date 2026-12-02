# Build, run and test

Use Git and the .NET 10 SDK. Open PowerShell in the repository root containing `Miqat.slnx`. The console and tests run without a desktop application or AI account.

```powershell
dotnet --version
dotnet restore Miqat.slnx
dotnet build Miqat.slnx --no-restore
dotnet test Miqat.slnx --no-build
dotnet run --project src/Miqat.Console --no-build
```

A fresh machine needs the test packages declared in [Miqat.Tests.csproj](tests/Miqat.Tests/Miqat.Tests.csproj) and their transitive dependencies. Restore can download them from NuGet. For a disconnected machine with a populated local NuGet feed, substitute `dotnet restore Miqat.slnx --source <local-feed-path>` using the actual directory. The remaining commands reuse the restored assets.

Running without arguments prompts for a city and date. List the bundled cities or pass a Persian name, English name or GeoNames ID directly. Examples from the repository root:

```powershell
dotnet run --project src/Miqat.Console --no-build -- --cities
dotnet run --project src/Miqat.Console --no-build -- مشهد sh:1405-09-11
dotnet run --project src/Miqat.Console --no-build -- Mashhad 2026-12-02 --seconds
```

Gregorian dates use yyyy-MM-dd. Prefix a Solar Hijri date with `sh:`. Persian, Arabic and Latin decimal digits are supported. The console accepts dates in Gregorian years 1800–2200 and uses local system time-zone rules. Display rounds once to the nearest minute by default or second with `--seconds`. The library returns the unrounded local instants. See [STATUS.md](STATUS.md) for the narrower range covered by published reference cases.
