# Prepare GitHub Release

## Purpose

Prepare a GitHub Release and attach the published executable safely.

## Steps

1. Confirm status.

```powershell
git status --short
```

2. Build and publish.

```powershell
dotnet build
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

3. Create or update release notes outside the source commit unless the notes should be kept.

4. Confirm GitHub CLI is available and authenticated.

```powershell
gh --version
gh auth status
```

5. Create the release.

```powershell
gh release create v1.0.0 "bin\Release\net8.0-windows\win-x64\publish\WeekCounter.exe" --title "WeekCounter v1.0.0" --notes-file "RELEASE_NOTES_v1.0.0.md" -R Haenndel-Santos/weekcounter
```

6. Verify the release.

```powershell
gh release view v1.0.0 -R Haenndel-Santos/weekcounter
```

## Rules

- Do not commit the `.exe`.
- Do not commit generated publish output.
- If `gh` is unavailable, provide manual release steps instead.
