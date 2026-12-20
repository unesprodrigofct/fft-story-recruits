# Contributing

## Current scope

This repository is a code-free template. Architecture folders contain responsibility READMEs, and OpenCode uses native declarative configuration. There is no solution, mod implementation, test suite, build workflow, or deploy script yet.

Keep the initial template on `main`, as explicitly authorized by the project owner. Create a separate `feature/...` branch for implementation later, after approval of its design. Do not generate C# projects or choose runtime dependencies during template maintenance.

## Read first

1. [AGENTS.md](AGENTS.md).
2. [Architecture](docs/architecture.md).
3. [Approved template scope](docs/superpowers/specs/2026-12-19-code-free-template-design.md).
4. [Credits](CREDITS.md) and [third-party notices](THIRD_PARTY_NOTICES.md).

The larger [foundation design](docs/superpowers/specs/2026-12-19-repository-foundation-design.md) remains a future implementation proposal, not permission to create code now.

## OpenCode

Open the repository as the active project. Native V2 settings live in [opencode.jsonc](opencode.jsonc); Markdown agents and commands live under `.opencode/`.

| Command | Purpose |
| --- | --- |
| `/project-check` | Inspect the template, links, configuration, and no-code boundary |
| `/architecture-review` | Read-only review by `architecture-reviewer` |
| `/research-event` | Read-only evidence gathering by `fft-researcher` |
| `/session-handoff` | Summarize observed state, checks, decisions, and pending work |

The two custom agents deny mutations, shell execution, and child delegation. Supply any required diff from the parent session rather than bypassing their permissions.

Models and credentials are inherited from personal/global settings; no provider, custom runtime plugin, or MCP server is installed by this template. The Legendary Jobs reference is supporting context only and must not be edited.

OpenCode reloads project configuration and Markdown definitions on save. Use `/reload` if a manual full reload is needed; do not restart the background service for ordinary configuration edits.

## Template verification

- Inspect `git status --short` and run `git diff --check`.
- Check relative Markdown links and required responsibility READMEs.
- Parse the root JSON-compatible configuration and validate V2 field names against the official docs.
- Use the documented `opencode debug config` and `opencode debug agents` commands to verify project-source and custom-agent discovery. Capture their output and report only the relevant discovery result; never publish resolved global settings or credentials.
- Confirm there are no source/project files, scripts, binaries, extracted game assets, or accidental private data among intended changes.
- Preserve the approved MIT License. Update credits/notices and the `Unreleased` changelog when needed.

Do not run a nonexistent build or unit-test suite, install prerequisites, make paid model calls for a discovery check, deploy into the game, or claim gameplay validation.

## Future implementation

On an explicitly created feature branch, approve a concrete design and implementation plan first. Establish the loader/runtime compatibility baseline before generating projects, add real tests for behavior, and introduce dependency/CI checks only when there is an implementation to check.

Ask before pushing, publishing, changing remote visibility, modifying installed game files, or destructive operations. Stage only intended paths; preserve unrelated work.
