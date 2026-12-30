# ADR 0002: Runtime and Integration Baseline

- Status: Deferred — no implementation target or dependency approved
- Date: 2026-12-29

## Context

The three-character implementation requires a known target game/build and
compatible loader/tooling before project generation. The local
[requirements/evidence matrix](../research/three-character-requirements-evidence-matrix.md)
and [integration research](../research/story-recruitment-integration.md)
record candidates and prior observations, but do not establish a user-approved
target baseline for this implementation.

## Decision

Defer selection of the game/build, SDK/runtime, loader integration, event
authoring mechanism, and all package dependencies. The project remains
code-free. This is an explicit no-go for scaffolding, adapter implementation,
dependency installation, packaging, and compatibility claims until the
required target evidence is supplied or approved and the relevant capabilities
are verified.

No runtime, SDK, loader package, event library, Mod Studio component, or other
third-party package is approved as a dependency by this ADR.

## Recorded candidates — not selections

| Candidate or observation | Existing local record | Decision |
| --- | --- | --- |
| .NET SDK/runtime | Research records SDK `11.0.100` and installed runtimes observed on 2026-12-19. | Historical local observation only; not the current or approved implementation target. |
| .NET target and Reloaded interface | The draft foundation design references `net8.0-windows7.0` and `Reloaded.Mod.Interfaces` `2.4.0` from a separate technical reference. | Candidate reference only; compatibility with the intended game/loader build is unproven. |
| Game and FFTIVC loader | Research includes a recorded game version `1.00` and FFTIVC Mod Loader `1.7.5` in an ability-mapping investigation, while its compatibility section says the intended installation/build was not safely established. | Do not treat these as the user's approved target installation or a verified project baseline. |
| Mod Studio | Local research records Mod Studio `0.13.1` and Framework `2.0.7`, with advertised event/battle capabilities. | Candidate only; exact target compatibility, triggers, roster behavior, terms, and required components remain to be verified. |
| Event Instruction Upgrade | Local research describes a possible Reloaded-II/C# event-scripting library and its separate tooling. | Optional candidate only; not adopted, installed, or approved. |
| Reloaded-II / FFTIVC loader | Documented as possible host/adapter boundaries. | No loader package or version is approved for this implementation. |

These records retain their original scope and provenance. This ADR does not
independently re-check external sources, inspect game files, or upgrade a
candidate into confirmed compatibility evidence.

## Evidence needed to revisit

1. User-approved target edition and exact game/build identifier, provided
   without exposing local installation paths.
2. User-approved loader and relevant Mod Studio/Event Setup versions, if those
   are installed or intended for the target.
3. Authorized local or published compatibility evidence connecting that
   target to an SDK/runtime and the candidate event/roster capabilities needed
   by the three-character design.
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
- [Story recruitment integration research](../research/story-recruitment-integration.md)
- [Architecture](../architecture.md)
