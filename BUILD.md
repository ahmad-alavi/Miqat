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

The current [smoke test](tests/Miqat.Tests/InfrastructureTests.cs) loads the Core assembly. The console prints a readiness message. See [STATUS.md](STATUS.md) for the verified baseline.
