# Architecture

## Template status

This is a **code-free architecture template**, not a C# solution or playable mod. Directory names reserve responsibilities; they do not imply that projects, interfaces, plugins, adapters, or tests are implemented.

The template baseline lives on `main`. Implement the mod later on an explicitly created `feature/...` branch, after the corresponding implementation design is approved.

## Hexagonal boundaries

```text
Host (composition root)
  ├── Story plugins ────────┐
  ├── Reloaded adapter ────┼──> Application ──> Core
  └── Mod Studio adapter ──┘                    Domain + ports
```

These arrows describe allowed future dependencies, not existing project references.

| Boundary | Responsibility | Allowed production dependencies |
| --- | --- | --- |
| Core / Domain | Domain objects, value types, invariants, and lifecycle rules | None |
| Core / Ports | Small domain-facing outbound contracts | Core domain |
| Application | Use-case orchestration and application-level plugin contracts | Core |
| Story plugins | Gaffgarion, Delita, and Ovelia feature declarations | Application and Core |
| Adapters | Translate external APIs/formats and implement outbound ports | Application and Core |
| Host | Construct adapters, register plugins, and connect the loader lifecycle | Required inward projects |

Plugins must not reference adapters or host. Adapters must not reference story plugins or host. No production layer references the host; no dependency cycles are allowed.

## Reserved structure

```text
src/
  core/FftStoryRecruits.Core/
    Domain/
    Ports/
  application/FftStoryRecruits.Application/
  plugins/FftStoryRecruits.Plugins.Story/
    Gaffgarion/
    Delita/
    Ovelia/
  adapters/
    FftStoryRecruits.Adapters.Reloaded/
    FftStoryRecruits.Adapters.ModStudio/
  host/FftStoryRecruits.Mod/
tests/
  FftStoryRecruits.Core.Tests/
  FftStoryRecruits.Application.Tests/
  FftStoryRecruits.Adapters.Tests/
  FftStoryRecruits.Architecture.Tests/
```

Each in-scope reserved area contains only a responsibility README. One
eventual host/package can include exactly the Gaffgarion, Delita, and Ovelia
modules; the historical Milleuda directory is not a module in this
implementation scope. This is not a dynamic plugin-loading system.

## Object-oriented direction

- Give objects focused responsibilities and preserve domain invariants.
- Prefer composition, constructor injection, immutable value types, and explicit typed outcomes.
- Keep domain decisions independent of memory layouts, loader APIs, serialization formats, static global state, and local installation paths.
- Put contracts at the inward boundary that needs them. Do not introduce generic repositories, service locators, deep inheritance, or a custom DI framework without a concrete need.
- Unsupported integrations must be explicit, never fake success.

No classes or contracts are defined by this template. Exact APIs, framework targets, and package versions belong to the future implementation plan.

## External boundaries

- Reloaded-II and the FFTIVC loader belong at the host/Reloaded-adapter edge.
- Mod Studio manifests and supported integration formats belong in the Mod Studio adapter.
- Future game-specific hooks and roster persistence require separate research and validation; directory creation does not prove feasibility.
- Legendary Jobs remains a read-only technical reference, not a dependency.
- WotL Restoration remains reference-only until applicable reuse permission is established.

## Supporting areas

- `data/`: future original declarative definitions, not extracted game files.
- `packaging/`: future release metadata and license/notice inclusion rules.
- `scripts/`: reserved for future maintenance automation; currently no scripts.
- `tests/`: future validation ownership; currently no tests or test projects.

Architecture enforcement, compilation, packaging, and gameplay validation remain unimplemented. Do not run a nonexistent solution or claim a green unit-test suite.

See [the architecture decision](adr/0001-hexagonal-template.md), [template scope](superpowers/specs/2026-12-19-code-free-template-design.md), the [three-character implementation design](superpowers/specs/2026-12-29-three-character-implementation-design.md), and [future foundation design](superpowers/specs/2026-12-19-repository-foundation-design.md).
