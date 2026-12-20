# Repository Foundation and AI Operability

- Date: 2026-12-19
- Status: **Draft — awaiting user approval**
- Repository: `unesprodrigofct/fft-story-recruits`
- Scope: engineering foundation, not implementation of playable recruitment.
- Builder check: completed; no blocking questions identified. User approval remains pending.

## 1. Intent

Create a professional, independent repository for a Final Fantasy Tactics: The Ivalice Chronicles recruitment mod. Make it understandable and maintainable by both human contributors and OpenCode without mixing domain rules with game hooks or carrying over another project's identity.

The user requested a new Git repository, object-oriented mod code, a `src/core/...` structure, hexagonal architecture with plugins and adapters, and project-local OpenCode configuration.

The repository is private. The existing `fft-job-expansion` project is reference context only, not a fork, submodule, package dependency, or folder to modify.

## 2. Goals and non-goals

### Foundation goals

- A reproducible C# solution with explicit project dependencies.
- A core that can be tested without a game installation or Reloaded-II.
- Application use cases and plugin contracts behind typed interfaces.
- External integrations isolated in adapters and assembled by one host.
- An explicit, deterministic plugin registry without runtime discovery.
- Project-local OpenCode V2 instructions, commands, read-only review/research agents, and conservative permissions.
- Automated unit, adapter-contract, architecture, and repository/configuration checks.
- CI with least-privilege permissions and no game assets or installation paths.
- Traceable design decisions, research evidence, limitations, credits, and an accurate `CHANGELOG.md`.

### Non-goals for this foundation

- Implementing recruitment, story-event relocation, combat skills, native hooks, or roster synchronization.
- Claiming that a scaffold is a working mod.
- Editing Legendary Jobs or importing WotL Restoration files.
- Building a general-purpose modding framework, plugin marketplace, hot reload, or dynamic assembly loader.
- Automatically installing, updating, or launching the game.
- Introducing custom OpenCode runtime plugins, paid services, or mandatory MCP servers.

An implementation that builds but falsely reports successful recruitment or in-game compatibility is a failure.

## 3. Approaches

The user selected hexagonal architecture, plugins, and adapters. This document proposes a **modular monolith with compile-time plugins** as the concrete implementation.

| Approach | Benefit | Trade-off |
| --- | --- | --- |
| Modular hexagonal monolith; explicit modules, one package | Strong boundaries, straightforward deployment and testing | Modules are released together |
| Independently loaded plugin assemblies | Separately distributed extensions | Adds discovery, compatibility, lifecycle, and versioning work not needed for three characters |
| One project organized only by folders | Lowest initial setup cost | Cannot enforce important dependency boundaries with project references |

**Recommendation:** the first approach. The user has not yet approved this concrete design. Dynamic plugins and folder-only layering are not proposed for the initial foundation.

## 4. Proposed layout

```text
fft-story-recruits/
  AGENTS.md
  README.md
  CREDITS.md
  THIRD_PARTY_NOTICES.md
  LICENSE
  CHANGELOG.md
  CONTRIBUTING.md
  opencode.jsonc
  .opencode/
    agents/
      architecture-reviewer.md
      fft-researcher.md
    commands/
      project-check.md
      architecture-review.md
      research-event.md
      session-handoff.md
  .github/workflows/
    ci.yml
  src/
    core/FftStoryRecruits.Core/
      Domain/
      Ports/
    application/FftStoryRecruits.Application/
      UseCases/
      Plugins/
    plugins/FftStoryRecruits.Plugins.Story/
      Delita/
      Milleuda/
      Ovelia/
      Wiegraf/
    adapters/
      FftStoryRecruits.Adapters.ModStudio/
      FftStoryRecruits.Adapters.Reloaded/
    host/FftStoryRecruits.Mod/
  tests/
    FftStoryRecruits.Core.Tests/
    FftStoryRecruits.Application.Tests/
    FftStoryRecruits.Adapters.Tests/
    FftStoryRecruits.Architecture.Tests/
  data/
  packaging/
  scripts/
  docs/
    adr/
    research/
    runbooks/
    superpowers/specs/
    superpowers/plans/
  artifacts/                         # generated; ignored
```

Use `src`, not `scr`. Do not create meaningless placeholder files merely to populate every proposed directory. Add directories as their first real responsibility is introduced.

## 5. Dependency rules

- **Core:** domain objects, value types, invariants, and domain-facing outbound ports. References no other production project and no game, loader, filesystem, or serialization API.
- **Application:** orchestrates use cases and declares application-level plugin contracts. References Core only.
- **Story plugins:** declare the character modules and their capabilities through the application contract. Reference Application/Core, never adapters or host.
- **Adapters:** implement outbound ports or translate external input into application calls. Reference Application/Core, not story plugins or host.
- **Host:** the composition root; constructs adapters and registers the chosen plugins. May reference all required production projects.
- No project references the host. No circular dependencies. No generic repository abstraction without a concrete need.

Constructor injection makes dependencies explicit. Prefer composition and focused interfaces over deep inheritance, static mutable state, or a global service locator.

Module identification and registry behavior must be real and tested: stable unique IDs, duplicate-ID rejection, deterministic registration, and no automatic enablement of unimplemented capabilities. Missing game integration must yield an explicit unsupported/not-ready result, never a success placeholder.

The four requested character modules may share one plugin assembly. Separate classes/namespaces preserve their ownership without creating one loader package per character. This is a proposed structure only; it does not create or approve Wiegraf implementation work.

## 6. Integration boundaries and runtime

The Mod Studio adapter owns supported manifest/configuration translation. The Reloaded adapter owns loader-facing services such as logging and lifecycle translation. Any future native hooks, memory layouts, or game-specific structures belong behind the adapter boundary and require game-build validation.

The host is a loader-facing composition shell, not an assertion that gameplay works. A Windows host build must not require or modify a local game installation. Packaging writes to `artifacts`, not directly to Reloaded-II's installed Mods directory.

Technical reference currently targets `net8.0-windows7.0` with `Reloaded.Mod.Interfaces` 2.4.0. This is evidence for a candidate compatibility baseline, not proof that another target can be chosen freely.

Local research on 2026-12-19 observed SDK 11.0.100 and .NET 9.0.8/11.0.0 runtimes; a .NET 8 runtime was not listed. The game build and FFTIVC loader version for the target installation remain unverified.

The story-recruitment research report records Mod Studio 0.13.1 and Event Instruction Upgrade as candidate event/battle mechanisms only. Their feature documentation does not prove the exact campaign triggers, guest-to-roster behavior, or target-build compatibility. Event Instruction Upgrade documents .NET 9 tooling and optional Python conversion/build tools; neither it nor Mod Studio is adopted as a dependency, and no Python tooling is added to this C# project. Keep the C# target, SDK, loader/runtime dependencies, and event integration mechanism unselected until the target game/loader build and the relevant behavior are verified.

The implementation plan must establish the host's actual target/runtime and pin compatible tooling before generating projects. If .NET 8 is retained, provision the matching test runtime explicitly; do not silently rely on major-version roll-forward or retarget the mod just to match the installed SDK.

## 7. OpenCode and AI operability

Use native **OpenCode V2** configuration, checked against the official docs. Do not introduce deprecated V1 field names.

- Root `AGENTS.md` stays concise: project boundaries, dependency direction, verified-versus-assumed facts, validation workflow, and third-party provenance.
- `opencode.jsonc` declares `$schema`, selected additional instruction files, references, ordered permissions, and appropriate generated-file watcher exclusions.
- Models, providers, credentials, terminal preferences, and personal UI settings remain user/global choices. Do not pin a paid model or copy the current user's secrets/settings.
- Declare the `unesprodrigofct/fft-job-expansion` Git reference with a description limiting it to read-only technical context. Do not add it as a .NET project dependency or edit its cached checkout.
- `architecture-reviewer` reports dependency violations, bugs, unsafe placeholders, and missing tests without editing. `fft-researcher` reports evidence and uncertainty without modifying game or reference files.
- Configure read-only agent permissions explicitly; instructions alone are not a security boundary.
- Slash commands provide repeatable project verification, architecture review, targeted event research, and a concise handoff with actual commands/results and unresolved questions.
- Commands must not interpolate user arguments into automatic shell blocks. Have the agent invoke permission-checked tools instead.
- Ask before pushes, publishing, external mutations, game deployment, or destructive operations. Use narrow allow rules for routine inspection/checks, not blanket `shell: *` access. Shell permissions are defense in depth, not an OS sandbox.
- Project configuration must not change global OpenCode settings. No custom OpenCode runtime plugin or MCP server is required.

AI operability means that a fresh session can identify current status, find the approved design, run a documented verification command, inspect evidence, and leave an honest handoff. It does not mean treating prototype behavior as game-tested or ingesting all reference files into every prompt.

Official references consulted:

- https://opencode.ai/docs/config/
- https://opencode.ai/docs/agents/
- https://opencode.ai/docs/commands/
- https://opencode.ai/docs/permissions/
- https://opencode.ai/docs/references/

## 8. Quality, automation, and diagnostics

- Pin the chosen SDK, package versions, nullable/reference-analysis settings, and formatting rules. Preserve platform-neutral Core/Application testability.
- Supply documented PowerShell entrypoints for restore, build, tests, and architecture/configuration checks. The normal check path must not deploy or need game files.
- GitHub Actions runs those checks on a clean Windows runner using the declared tooling, `contents: read`, and no embedded tokens. Do not claim CI passed without observing its result.
- Architecture tests inspect project dependencies and relevant forbidden production references/namespaces, not just folder names.
- Unit tests exercise identifiers, plugin registration, and explicit capability/unsupported behavior. Adapter tests validate the contracts actually implemented in the foundation, using original synthetic fixtures.
- Configuration checks validate the V2 field shapes and repository links; verify actual OpenCode discovery where tooling permits, otherwise document the validation limit.
- Diagnostics cross a small logging port and are implemented by the host/loader adapter. Do not log credentials, private saves, or uncontrolled memory dumps.

## 9. Gameplay context retained for later work

These requirements inform module boundaries but are outside the foundation's implementation:

- Delita joins after Chapter 1 and retains normal story/CPU-guest appearances. Requested progression: Squire -> Holy Knight -> Ark Knight, driven by story milestones. Exact job mappings are unverified.
- Milleuda joins in Chapter 2 after Balias Swale and before Golgollada Gallows. Her survival, Wiegraf interactions, black recolor, Death Knight progression, and HP/MP absorption need their own gameplay design and validation.
- Ovelia joins after a Delita-only optional escort battle, intended after Lionel. She remains CPU-controlled during it; Ramza and the normal squad are absent.
- WotL Restoration's Falls sequence maps to events 513-515 and `scenario9512.en.pzd`. Individual event roles and a safe post-Lionel trigger are not yet verified.
- Ovelia retains her existing skills and is intended to gain three separate, faster-casting variants: Royal Radiance (Holy), Crown's Grace (Curaga), and Regal Rebirth (Arise/full-HP revival). The original White Mage skills remain unchanged; exact cast times and technical feasibility are unverified.
- For any character already in the roster, a story guest appearance must not create a duplicate entry or overwrite/reset the existing roster member. The character may still appear in the event battle; the identity/persistence strategy remains future integration work.

Do not settle these open gameplay questions by hardcoding guessed IDs during scaffolding.

## 10. Provenance and release constraints

Maintain `CREDITS.md` and research source/version records from the beginning. Credit the entire ecosystem actually used, including Reloaded-II, FFTIVC Mod Loader, Mod Studio Framework, relevant tools, and optional hook/scanning libraries only if adopted. Distinguish actual development usage, runtime dependencies, reference-only material, and planned integrations.

Maintain `THIRD_PARTY_NOTICES.md` for copied, adapted, or bundled components. Record exact versions, upstream/copyright notices, verified terms, affected files, required license texts, applicable transitive dependencies, and any source-availability obligations. Include required notices in release packages, not only the repository.

Direct reuse of WotL Restoration files remains gated on applicable permission. Credit alone is insufficient.

The foundation must compile and test without proprietary or extracted third-party files. It must neither download those inputs automatically nor redistribute them.

The project owner selected MIT for original project code and documentation. Preserve the root `LICENSE` in applicable releases together with credits and required third-party notices. This decision does not license game content or relicense upstream material; no third-party license is inherited by assumption.

Maintain an English `CHANGELOG.md` in Keep a Changelog style. Record notable work under `Unreleased` until an actual release exists; never present the draft foundation or planned gameplay as a released mod.

## 11. Foundation acceptance

1. Independent repository with its own identity, history, and private remote; reference projects unchanged.
2. Approved design followed by a concrete implementation plan.
3. Production dependency graph matches section 5 and is guarded by tests.
4. Solution and tests run through the documented check command on declared prerequisites.
5. Core and application tests require no game installation.
6. Plugins register deterministically and cannot claim unavailable gameplay capabilities.
7. OpenCode configuration/agents/commands use verified V2 shapes, protect reference material, and contain no machine-specific secrets.
8. Clean-runner CI exists; its actual execution status is reported separately from local checks.
9. No extracted game/mod content is committed or packaged.
10. Documentation clearly identifies the foundation as non-playable and names remaining integration work.

## 12. Builder decisions and next gate

The user approved an expanded code-free template on `main`: documented architecture directories, native declarative OpenCode configuration, contributor instructions, MIT License, credits, third-party notices, changelog, research, and design documents. The approved subset is defined in [the code-free template design](2026-12-19-code-free-template-design.md). It does not approve or implement the C# solution, CI, or runtime integrations described above. Create the implementation feature branch later, not during this template delivery.

The builder may choose detailed class names, test framework, compatible package versions, and script internals, provided these boundaries and acceptance criteria hold. Record consequential choices in short ADRs.

Resolve the runtime/SDK baseline through technical verification before scaffolding; bring it back only if the ecosystem cannot support the requested design.

Next steps: independent builder check of this document, user approval, implementation plan, test-first foundation work, and verification. No product scaffolding or gameplay code is authorized by this draft alone.
