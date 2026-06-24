# Build And Publish

## Purpose

Build and publish WeekCounter consistently.

## When To Use

Use this before testing release output, installing locally, or preparing a GitHub Release asset.

## Rules

- Run `dotnet build` before publishing.
- Publish as a Windows x64 self-contained single-file executable.
- Do not commit published output.
- Do not commit `.exe`, `.pdb`, `bin/`, `obj/`, or `publish/`.

## Checklist

- Build succeeds with no errors.
- Publish succeeds.
- `WeekCounter.exe` exists in the expected publish folder.
- Publish output remains ignored by git.

## Commands

```powershell
dotnet build
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
git status --short --ignored
```

Expected executable:

```text
bin\Release\net8.0-windows\win-x64\publish\WeekCounter.exe
```
