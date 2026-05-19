# WeekCounter

WeekCounter is a lightweight Windows system tray utility that shows the current ISO 8601 week number in the notification area. The tray icon displays only the week number for readability, while the tooltip shows the full ISO week and date range.

## Screenshot

![WeekCounter running in the Windows system tray](assets/screenshots/weekcounter-tray.png)

![WeekCounter tooltip showing the ISO week range](assets/screenshots/weekcounter-tooltip.png)

![WeekCounter tray menu with selectable icon color themes](assets/screenshots/weekcounter-color-menu.png)

## Features

- Runs silently in the Windows notification area.
- Dynamically generates a tray icon with the current ISO week number.
- Includes five selectable tray icon color themes.
- Uses ISO 8601 week numbering through `System.Globalization.ISOWeek`.
- Refreshes automatically while the app is running.
- Shows a tooltip with the current week and Monday-to-Sunday date range.
- Provides a right-click tray menu with refresh, startup, and exit actions.
- Supports starting with Windows using the current user's Run registry key.
- Logs unexpected errors locally instead of failing silently.

## Tech Stack

- C#
- .NET 8
- Windows Forms
- System.Drawing

## Requirements

- Windows
- .NET 8 SDK or newer to build and publish
- No internet connection required at runtime
- No paid or external runtime dependencies

## Build

```powershell
dotnet build
```

## Publish

Create a Windows x64 self-contained single executable:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The executable is published to:

```text
bin\Release\net8.0-windows\win-x64\publish\WeekCounter.exe
```

## Install

After publishing, run PowerShell as Administrator from the project folder:

```powershell
.\install.ps1
```

To install and enable startup with Windows:

```powershell
.\install.ps1 -EnableStartup
```

By default, the installer copies the published executable to:

```text
C:\Program Files\weekcounter\WeekCounter.exe
```

## Startup With Windows

WeekCounter can start automatically for the current Windows user. It uses:

```text
HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run
```

You can enable or disable startup from the tray icon context menu by selecting `Start with Windows`.

To disable startup manually:

```powershell
Remove-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run" -Name "WeekCounter" -ErrorAction SilentlyContinue
```

## Uninstall

1. Exit WeekCounter from the tray menu.
2. Remove the startup registry value if enabled:

```powershell
Remove-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run" -Name "WeekCounter" -ErrorAction SilentlyContinue
```

3. Delete the installation folder:

```powershell
Remove-Item -Path "C:\Program Files\weekcounter" -Recurse -Force
```

## Troubleshooting

If the tray icon does not appear, check the hidden icons area in the Windows notification tray.

If installation fails, run PowerShell as Administrator because writing to `C:\Program Files` usually requires elevated permission.

If build or publish fails with `No SDKs were found`, install the .NET 8 SDK or newer. The runtime alone is not enough to build the project.

Application errors are logged under the current user's local application data folder:

```text
%LOCALAPPDATA%\WeekCounter\WeekCounter.log
```

## AI-Assisted Development

This project was developed as an AI-assisted coding project using OpenAI Codex.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for details.
