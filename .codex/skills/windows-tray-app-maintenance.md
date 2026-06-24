# Windows Tray App Maintenance

## Purpose

Maintain WeekCounter as a small, reliable Windows Forms tray utility.

## When To Use

Use this when changing tray behavior, menus, timers, startup handling, settings, or shutdown behavior.

## Rules

- Do not add a visible main window.
- Keep the app based on `ApplicationContext` and `NotifyIcon`.
- Dispose tray icons, timers, menus, and icons cleanly.
- Keep the right-click menu simple.
- Keep startup-with-Windows behavior using the current user's Run registry key.
- Store user settings under `%LOCALAPPDATA%\WeekCounter`, not under `Program Files`.
- Log recoverable errors instead of crashing silently.

## Checklist

- The tray icon appears without a visible window.
- The tooltip still shows the current week and date range.
- `Refresh now` still recalculates immediately.
- `Start with Windows` still toggles correctly.
- `Exit` disposes the tray icon cleanly.
- Any new user-facing behavior is documented in `README.md`.

## Commands

```powershell
dotnet build
```
