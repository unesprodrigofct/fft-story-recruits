# Code-Free Architecture Template

- Date: 2026-12-19
- Status: approved for native execution and synchronization to private `main`
- Parent context: [repository foundation design](2026-12-19-repository-foundation-design.md)

## Intent and boundary

The user requested architecture in the initial repository template, **but no mod code**. This document narrows delivery to documented folders, contributor workflow, and declarative OpenCode setup. It does not authorize the future C# implementation.

Keep `main` as the template baseline. Create no feature branch during this task. Do not reset or remove the existing history.

The user approved the template-only plan with "Nativa + enviar (Recommended)" and reiterated that the implementation feature branch comes later.

## Approach

Use meaningful README files to preserve the architecture's directories and explain ownership. Empty `.gitkeep` files would preserve names without explaining boundaries. Running `dotnet new` would generate source/project files and violate this task's scope.

Follow a modular hexagonal structure, with future explicit, compile-time plugins and one eventual host/package. Runtime plugin discovery, service locators, and additional infrastructure are outside this template.

## Layout to document

- `src/core/FftStoryRecruits.Core/Domain/` — domain objects, value types, and invariants.
- `src/core/FftStoryRecruits.Core/Ports/` — domain-facing outbound contracts.
- `src/application/FftStoryRecruits.Application/` — use cases and application-level plugin contracts.
- `src/plugins/FftStoryRecruits.Plugins.Story/{Delita,Milleuda,Ovelia}/` — character module ownership.
- `src/adapters/FftStoryRecruits.Adapters.{Reloaded,ModStudio}/` — external integration boundaries.
- `src/host/FftStoryRecruits.Mod/` — future composition root.
- `tests/FftStoryRecruits.{Core,Application,Adapters,Architecture}.Tests/` — future validation responsibilities, not test implementations.
- `data/`, `packaging/`, and `scripts/` — documented purpose and prohibited inputs; no data, packages, or scripts added.
- `docs/architecture.md` and a short ADR — dependency direction and object-oriented design rules.

Core depends on no other production layer. Application depends on Core. Plugins and adapters depend inward on Application/Core, not each other. Host is the composition root. These are documented rules only; no project references exist yet.

## OpenCode setup

Add only native V2 declarative files, following the official docs already consulted:

- Root `opencode.jsonc`: `$schema`, instructions, read-only technical reference, conservative permissions, generated-file watcher exclusions.
- `.opencode/agents/architecture-reviewer.md` and `fft-researcher.md`: explicit read-only tool policies, no shell, edits, or child delegation.
- `.opencode/commands/{project-check,architecture-review,research-event,session-handoff}.md`: repeatable prompts, without automatic shell interpolation.
- `CONTRIBUTING.md`: template-stage checks and the later feature-branch workflow.
- `.editorconfig`: portable UTF-8/LF formatting defaults.

Do not change global config, select a paid model, store credentials, install plugins/MCP servers, or make model requests merely to check config discovery.

Use the native reference `unesprodrigofct/fft-job-expansion` only as read-only supporting context. It is not a build dependency.

## Explicit exclusions

No `.cs`, `.csproj`, solution, source script, executable, native hook, copied game/mod asset, SDK/package installation, runtime dependency, build workflow, dummy test, or playable feature. No custom JavaScript/TypeScript OpenCode plugin.

The host framework/SDK decision and implementation tests remain future feature work. Do not create a CI workflow that runs a nonexistent solution.

## Acceptance

1. The documented architecture directories exist with responsibility READMEs.
2. No product/source/project/binary files are introduced.
3. README and AGENTS distinguish a configured template from unimplemented gameplay and CI.
4. OpenCode config uses documented V2 fields, has no personal model/credential settings, and has discoverable read-only agents/commands.
5. JSON/config shapes, Markdown links, MIT text, whitespace, and forbidden file types are checked without installing dependencies.
6. Use OpenCode v2.4.3's documented `debug config` and `debug agents` commands to verify discovery without printing resolved secrets; report any live-validation limit.
7. Credits, third-party notices, and `CHANGELOG.md` remain accurate and unreleased.
8. Commit/push only after user authorization; preserve the private remote and leave feature-branch creation for later.

The root edit-deny rule must match the actual cached reference directory suffix `fft-job-expansion@main`; validate against a representative canonical path, not only the repository slug.
