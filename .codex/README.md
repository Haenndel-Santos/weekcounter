# Codex Project Notes

This folder contains lightweight maintenance guidance for WeekCounter.

WeekCounter is a small C#/.NET Windows Forms tray app. Keep changes focused, predictable, and easy to verify.

## Core Rules

- Preserve the lightweight tray app architecture.
- Do not create a visible main window.
- Keep `NotifyIcon` behavior stable.
- Keep ISO week calculation correct.
- Keep the app simple and reliable.
- Update `README.md` when user-facing behavior changes.
- Always run `dotnet build` before committing code changes.
- Do not commit `bin/`, `obj/`, publish output, `.exe`, `.pdb`, or logs.
- Do not expose private paths, company/internal folder names, credentials, tokens, or personal local configuration.
- For releases, attach `WeekCounter.exe` only as a GitHub Release asset. Never commit it to the source tree.

## Skills

- `skills/windows-tray-app-maintenance.md`
- `skills/build-and-publish.md`
- `skills/github-release.md`
- `skills/public-repo-safety.md`
- `skills/visual-icon-qa.md`

## Workflows

- `workflows/pre-release-check.md`
- `workflows/publish-local-build.md`
- `workflows/prepare-github-release.md`
