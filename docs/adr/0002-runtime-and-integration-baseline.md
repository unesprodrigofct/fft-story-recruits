# ADR 0002: Runtime and Integration Baseline

- Status: Deferred — no implementation target or dependency approved
- Date: 2026-12-29

## Context

The three-character implementation requires a known target game/build and
compatible loader/tooling before project generation. The
[requirements/evidence matrix](../research/three-character-requirements-evidence-matrix.md)
and current project data do not establish a user-approved target baseline.

## Decision

Defer selection of the game/build, SDK/runtime, loader integration, event
authoring mechanism, and all package dependencies. The project remains
code-free. This is an explicit no-go for scaffolding, adapter implementation,
dependency installation, packaging, and compatibility claims until the
required target evidence is supplied or approved and the relevant capabilities
are verified.

No runtime, SDK, loader package, event library, Mod Studio component, or other
third-party package is approved as a dependency by this ADR.

## Current evidence boundary

- The intended game edition/build and loader versions have not been approved
  for this implementation.
- Existing experimental Ovelia ability JSON files are not proof of supported
  IDs, effects, personal ownership, runtime compatibility, or in-game behavior.
- No SDK, runtime, loader package, event library, Mod Studio component, or
  other third-party dependency is approved by this ADR.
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

If this evidence is unavailable, keep the baseline deferred and continue only
independent documentation work. Do not silently retarget to match an installed
SDK or infer support from a tool's advertised feature list.

## Consequences

- The code-free template remains unchanged at the product-code level.
- Task 1.3 of the implementation plan is complete as an explicit deferral;
  runtime-dependent foundation work remains blocked.
- Story requirements and evidence gathering can continue without claiming
  that a feature is technically supported.

## References

- [Three-character implementation design](../superpowers/specs/2026-12-29-three-character-implementation-design.md)
- [Three-character requirements/evidence matrix](../research/three-character-requirements-evidence-matrix.md)
