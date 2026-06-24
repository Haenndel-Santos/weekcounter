# Publish Local Build

## Purpose

Publish a local build for manual testing or installation.

## Steps

1. Build.

```powershell
dotnet build
```

2. Publish.

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

3. Run the published app for testing.

```powershell
Start-Process "bin\Release\net8.0-windows\win-x64\publish\WeekCounter.exe"
```

4. Install permanently only from an elevated PowerShell session.

```powershell
.\install.ps1
```

## Checks

- Tray icon appears.
- Right-click menu opens.
- `Icon Color` submenu works.
- `Refresh now` works.
- `Start with Windows` works.
- `Exit` works.
