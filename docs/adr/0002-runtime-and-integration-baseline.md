# ADR 0002: Runtime and Integration Baseline

- Status: Shared .NET baseline approved; game integration deferred
- Date: 2026-12-29

## Context

The shared Core/Application contracts and tests can be implemented without a
game installation, game IDs, loader APIs, or native formats. Their .NET
framework can therefore be selected independently from the still-unverified
game integration.

## Decision

- Use .NET SDK 10 and `net10.0` for the shared Core, Application, and test
  projects only. The repository requests SDK 10.0.100 with feature-band
  roll-forward; the implementation was verified with SDK 10.0.405.
- Use Microsoft.NET.Test.Sdk 18.13.0 (MIT), xunit 2.9.3 (Apache-2.0), and
  xunit.runner.visualstudio 4.0.2 (Apache-2.0) as test-only dependencies. They
  are not included in a mod package, so this PR does not bundle third-party
  runtime components.
- Keep the target game/build, loader integration, event authoring mechanism,
  Mod Studio version/compatibility, and all game/runtime integration
  dependencies deferred.
- Mod Studio is the preferred future authoring integration, outside Core. It
  is not a package dependency in this PR. No Reloaded adapter or Sprite Port
  integration is included; sprites are not changed.

## Current evidence boundary

- The intended game edition/build and loader versions have not been approved
  for integration.
- Existing experimental Ovelia ability JSON files are not proof of supported
  IDs, effects, personal ownership, runtime compatibility, or in-game behavior.
- The .NET 10 SDK is approved for the integration-free shared projects only.
- No loader package, event library, Mod Studio component, or game integration
  dependency is approved by this ADR.
- Outdated research notes and candidate tool claims are not carried forward as
  compatibility evidence in this decision.

## Evidence needed to revisit

1. User-approved target edition and exact game/build identifier, provided
   without exposing local installation paths.
2. User-approved loader and relevant event/Mod Studio versions, if those are
   intended for the target.
3. Authorized compatibility evidence connecting that target to an SDK/runtime
   and the event/roster/ability capabilities required by the three-character
   design.
4. Dependency and license/notice review for any component proposed for actual
   adoption.

If this evidence is unavailable, keep game integration deferred. Do not infer
support from the shared project's .NET target or from a tool's advertised
feature list.

## Consequences

- Core/Application contracts and automated tests can build without a game
  install.
- The approved framework target does not imply support for Mod Studio,
  Reloaded-II, the game, events, roster persistence, or abilities.
- Story requirements and evidence gathering can continue without claiming
  that a feature is technically supported.

## References

- [PR 2 shared foundation design](../superpowers/specs/2026-12-29-pr2-shared-foundation-design.md)
- [Three-character implementation design](../superpowers/specs/2026-12-29-three-character-implementation-design.md)
