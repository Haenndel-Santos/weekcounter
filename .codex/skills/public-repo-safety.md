# Public Repository Safety

## Purpose

Prevent private, generated, or machine-specific content from being published.

## When To Use

Use this before every commit and before preparing a release.

## Rules

- Do not commit `bin/`, `obj/`, `.vs/`, publish output, `.exe`, `.pdb`, `.log`, or temporary files.
- Do not expose private paths, company/internal folder names, private emails, secrets, tokens, or credentials.
- Keep local task reports out of the public repository if they contain private paths.
- Keep release binaries out of the source tree.

## Checklist

- `git status --short --ignored` shows generated files as ignored.
- No private paths or internal names are present.
- No credentials or tokens are present.
- Only intended source, docs, or safe assets are staged.

## Commands

```powershell
git status --short --ignored
rg -n --hidden --glob '!/.git/**' "token|secret|password|credential|BEGIN RSA|BEGIN OPENSSH|github_pat_|ghp_"
rg -n --hidden --glob '!/.git/**' "C:\\Users|O:|Program Files|TASK_REPORT"
```
