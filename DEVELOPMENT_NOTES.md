# Development Notes

WeekCounter was built as a small Windows tray utility focused on a single job: displaying the current ISO week number clearly in the Windows notification area.

## Summary

- Created a .NET 8 Windows Forms tray application.
- Used `ApplicationContext` so the app can run without a visible main window.
- Added dynamic icon rendering using `System.Drawing`.
- Added ISO 8601 week calculation using `System.Globalization.ISOWeek`.
- Added a tray menu with current week, refresh, startup toggle, and exit actions.
- Added current-user startup support through the Windows Run registry key.
- Added local error logging for unexpected exceptions.
- Added a PowerShell install script for copying the published executable into the default installation folder.
- Added selectable tray icon color themes persisted in a local user settings file.

## Icon Iterations

The tray icon was refined several times for readability:

- Started with `WXX` text.
- Changed to number-only text to make better use of the small tray icon area.
- Switched to a high-contrast black background with neon green text.
- Adjusted rendering to draw directly at tray-icon size for better alignment and less scaling distortion.

## Public Repository Preparation

The public repository version excludes generated files, build outputs, machine-specific paths, temporary files, logs, executables, symbols, and local task reports.

## AI-Assisted Development

This project was developed as an AI-assisted coding project using OpenAI Codex.
