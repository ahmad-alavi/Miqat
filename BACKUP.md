# Local backup and recovery

A Git bundle carries committed history and refs to another machine without a remote or an account. Run these commands from the repository root. Choose a new bundle filename and keep a copy on owner-controlled offline storage.

```powershell
git status --short --branch
New-Item -ItemType Directory -Force artifacts | Out-Null
git bundle create .\artifacts\Miqat-backup.bundle --all
git bundle verify .\artifacts\Miqat-backup.bundle
git rev-parse main
```

Record the printed commit ID with the backup. A bundle omits working-tree and staged changes, ignored build outputs, local Git configuration and NuGet caches. Review pending files and commit intended project work before creating the bundle. Keep credentials out of both the repository and the transfer.

To recover, use a new directory and run the following from the directory containing the bundle.

```powershell
git clone --branch main .\Miqat-backup.bundle .\Miqat-restored
git -C .\Miqat-restored rev-parse HEAD
git -C .\Miqat-restored status --short --branch
```

Compare the restored commit ID with the one recorded at backup time. Open [HANDOFF.md](HANDOFF.md) in the restored copy and use [BUILD.md](BUILD.md) to verify it. For offline restoration of dependencies, also make the required NuGet packages available locally.
