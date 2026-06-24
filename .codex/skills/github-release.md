# GitHub Release

## Purpose

Create GitHub Releases without committing binary artifacts to the source repository.

## When To Use

Use this when preparing or publishing a public release such as `v1.0.0`.

## Rules

- Attach `WeekCounter.exe` only as a GitHub Release asset.
- Never commit `WeekCounter.exe` to the source tree.
- Keep release notes concise and user-facing.
- Verify the release after creation.
- If GitHub CLI is unavailable, provide manual release steps.

## Checklist

- Local repository is clean except ignored build output.
- `dotnet build` succeeds.
- Publish succeeds.
- Release asset path is correct.
- Release notes mention key features and AI-assisted development.
- `git status` does not include `.exe` or generated files.

## Commands

```powershell
git status --short
dotnet build
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
gh --version
gh auth status
gh release create v1.0.0 "bin\Release\net8.0-windows\win-x64\publish\WeekCounter.exe" --title "WeekCounter v1.0.0" --notes-file "RELEASE_NOTES_v1.0.0.md" -R Haenndel-Santos/weekcounter
gh release view v1.0.0 -R Haenndel-Santos/weekcounter
```
