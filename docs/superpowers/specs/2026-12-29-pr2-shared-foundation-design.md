# PR 2: Shared Foundation and Test Harness

- Date: 2026-12-29
- Status: Approved; shared foundation implemented, game integration remains deferred
- Scope: Minimal shared Core/Application contracts and an executable .NET test
  harness. No game integration or character-specific feature implementation.

## Intent

Create the smallest runnable, game-independent foundation needed by the
Gaffgarion, Delita, and Ovelia arcs. The purpose is to make shared identity,
registration, roster eligibility, and unavailable capability states testable
before any story module or integration is implemented.

The target framework is `.NET 10` (`net10.0`) for Core, Application, and test
projects, with xUnit. Mod Studio is the preferred future authoring
integration, but it remains outside Core and is not a dependency in this PR.
The public Mod Studio repository lists .NET 9 as a requirement of the tool
itself; that does not set this project's target framework. No sprite work or
Sprite Port integration is in scope.

## Goals

- Add a solution containing only Core, Application, and their test projects.
- Keep Core independent of game IDs, file formats, game memory, loaders,
  Mod Studio, and filesystem APIs.
- Define a stable, non-game-specific character identity.
- Make registration deterministic and reject duplicate identity without
  changing the existing registry.
- Make recruited membership distinct from guest, absent, and unavailable
  roster observations.
- Represent not-ready and unsupported capability states explicitly; neither
  can be reported as a successful event or recruitment.
- Enforce project-reference direction through tests that inspect actual
  project files.
- Run all automated tests without a game installation or deployment step.

## Non-goals

- Implementing Gaffgarion, Delita, or Ovelia events, battles, plugins, dialogue,
  abilities, roster adapters, or character data.
- Integrating Mod Studio, Reloaded-II, Sprite Port, or any loader API.
- Editing, converting, validating, or repackaging existing sprites.
- Choosing game IDs, event triggers, persistence mechanisms, native formats,
  or concrete roster storage.
- Claiming loader compatibility, game compatibility, or in-game validation.
- Installing anything into or deploying anything to the game.

## Approaches

1. **Small typed Core/Application contracts with test projects (selected).**
   Keep identity, registry invariants, roster observations, and capability
   outcomes explicit and independent of integrations. This supports the
   planned three arcs without committing to an adapter.
2. **Build the foundation around Mod Studio types and manifests.** This could
   connect sooner to an authoring tool, but would pull a specific external
   format into shared contracts before its required runtime behavior and
   compatibility are verified. It conflicts with the inward dependency rule.
3. **Create only folders and placeholder READMEs.** This would avoid choosing
   interfaces but would not deliver the runnable test harness or prove the
   shared invariants requested by PR 2.

Approach 1 is preferred because PR 2 is explicitly the shared, integration-free
foundation; Mod Studio belongs at a future boundary.

## Proposed contracts

### Core identity and registration

- `CharacterId` is an immutable reference type with value equality, wrapping a
  non-empty stable textual key. Equality is ordinal and case-sensitive. A
  default-constructed invalid identity is not possible. It does not wrap or
  infer a numeric game ID.
- `CharacterDefinition` contains a `CharacterId` and only the minimal
  identity metadata required by registration. It contains no event, asset, or
  integration data.
- `CharacterRegistry` preserves registration order and exposes a read-only
  view. Registering a new identity returns `Added`; registering an existing
  identity returns `Duplicate`. A duplicate attempt does not mutate the
  registry. No dynamic assembly discovery is introduced.

The registry is a shared domain invariant, not a host composition root or a
character-module implementation. Future host registration remains explicit.

### Roster observation and recruited eligibility

- `RosterObservation` distinguishes `Recruited`, `Guest`, `Absent`, and
  `Unavailable`.
- An Application eligibility check accepts a `CharacterId` and explicit
  `RosterObservation`, and returns that identity with its outcome.
- It returns `Eligible` only for `Recruited`. `Guest` and `Absent` return
  `NotRecruited`; `Unavailable` returns `StateUnavailable`.
- An unrecognized enum value fails closed as `StateUnavailable`.
- It does not query game state or depend on a concrete storage interface.

This models the confirmed invariant that a guest-only Delita does not satisfy
Ovelia's recruited-Delita prerequisite, without claiming that any adapter can
yet obtain the observation.

### Capability and event-readiness outcomes

- `CapabilityReadiness` distinguishes `Ready`, `NotReady`, and `Unsupported`.
- `Ready` means only that the caller reports a capability as available; it
  does not execute an event or prove in-game behavior.
- `NotReady` and `Unsupported` are explicit non-success outcomes. No PR 2
  contract reports event completion or roster recruitment.
- These outcomes carry a small stable reason code suitable for tests and
  diagnostics, not raw game or adapter objects.
- Assessments are created through factories so callers cannot construct an
  inconsistent status/reason-code pair.

If review finds that capability readiness has no concrete consumer in this
foundation, it may be kept as an Application result contract only; no
speculative service or adapter port will be added to give it a consumer.

## Proposed project layout

```text
FFTStoryRecruits.sln
src/
  core/FftStoryRecruits.Core/
  application/FftStoryRecruits.Application/
tests/
  FftStoryRecruits.Core.Tests/
  FftStoryRecruits.Application.Tests/
  FftStoryRecruits.Architecture.Tests/
global.json
```

- Core has no production project references.
- Application references Core only.
- Core and Application tests reference only their subject project.
- Architecture tests inspect `.csproj` project references and assert the
  approved production graph; they do not infer architecture from folder names.
- No plugin, adapter, host, packaging, build/deploy workflow, or test dependency
  on a game installation is created.
- The test framework and runner are test-only package dependencies. Exact
  package versions and notices will be recorded in implementation files.

## Verification

- Test-first coverage for valid identity, unique registration, duplicate
  rejection, stable registration order, and no mutation on rejection.
- Eligibility coverage for recruited, guest-only, absent, and unavailable
  observations.
- Capability outcome coverage proving not-ready and unsupported are not
  success.
- Architecture tests proving Core has no production project references and
  Application references Core only.
- A clean `dotnet test` of the solution on the declared .NET 10 SDK.
- `git diff --check` and review of the project graph and dependencies.

Automated tests prove only these contracts and project boundaries. They do not
prove that Mod Studio, a loader, or the game supports any feature.

## Constraints and open decisions

- The user's implementation scope remains exactly Gaffgarion, Delita, and
  Ovelia. This PR does not register character modules.
- The approved `.NET 10` baseline is for shared Core/Application/test projects
  only. Game build, loader version, Mod Studio compatibility, and concrete
  integration remain deferred in ADR 0002.
- The shared projects use .NET SDK 10.0.405 and `net10.0`; the repository
  requests SDK 10.0.100 with feature-band roll-forward.
- Exact identifier validation beyond non-empty stable text, the minimal
  identity metadata, and stable reason-code naming are implementation details
  to settle while preserving the stated outcomes.
- Test-only package versions are Microsoft.NET.Test.Sdk 18.13.0, xunit 2.9.3,
  and xunit.runner.visualstudio 4.0.2. No runtime or game integration package
  is approved by this design.

## Consequences

- Future story modules can depend on shared contracts without depending on one
  another or on Mod Studio.
- A later adapter must translate its own roster/capability state into these
  explicit outcomes and cannot make unknown state look like recruitment.
- Runtime-dependent integration remains blocked until its separate evidence
  and approval gates are met.
