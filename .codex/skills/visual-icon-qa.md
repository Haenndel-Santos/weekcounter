# Visual Icon QA

## Purpose

Check that the WeekCounter tray icon remains readable at small Windows notification-area sizes.

## When To Use

Use this when changing `IconFactory`, icon themes, font sizing, or tray icon rendering.

## Rules

- Show only the ISO week number in the icon.
- Do not show `W` in the icon.
- Keep text centered horizontally and vertically.
- Keep themes high contrast and simple.
- Do not add gradients, borders, symbols, or extra decoration unless there is a clear readability reason.
- Ensure weeks `1` through `9`, `10` through `52`, and `53` fit on one line.

## Checklist

- Week number is readable in the tray.
- Tooltip remains unchanged.
- Theme changes update the icon immediately.
- Selected theme remains checked.
- Theme persists after restart.
- Screenshots in `assets/screenshots/` still represent the app accurately if visual behavior changed.

## Commands

```powershell
dotnet build
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
