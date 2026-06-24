# Pre-Release Check

## Purpose

Verify the repository and app are ready before creating a release.

## Steps

1. Confirm the repository is clean.

```powershell
git status --short --ignored
```

2. Run a safety scan.

```powershell
rg -n --hidden --glob '!/.git/**' "token|secret|password|credential|BEGIN RSA|BEGIN OPENSSH|github_pat_|ghp_"
rg -n --hidden --glob '!/.git/**' "C:\\Users|O:|TASK_REPORT"
```

3. Build the app.

```powershell
dotnet build
```

4. Publish the release executable.

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

5. Confirm the executable exists.

```powershell
Test-Path "bin\Release\net8.0-windows\win-x64\publish\WeekCounter.exe"
```

6. Confirm generated files are not staged.

```powershell
git status --short --ignored
```
