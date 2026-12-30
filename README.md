# FFT Story Recruits

An independent **Final Fantasy Tactics: The Ivalice Chronicles** mod project focused on recruiting Gaffgarion, Delita, and Ovelia while preserving their story appearances.

## Status

**Code-free template.** This repository contains project documentation and
native OpenCode configuration, not a playable mod. Experimental Ovelia ability
JSON files are present, but no C# solution, implemented adapters/plugins, or
verified in-game behavior exists.

## Repository workflow

The current `main` branch is a code-free template with native OpenCode
configuration, this overview, a changelog, and the licensed project material.
Outdated architecture and research documents are intentionally not restored by
this change.

No C# projects, runtime hooks, or playable integration are present. Experimental
Ovelia ability JSON files exist under `data/ovelia/`; they do not establish
target compatibility or in-game behavior. Runtime and integration gates remain
unresolved.

## Requested features

- Recruit Gaffgarion only through a separate optional event after his final Lionel Castle Gate confrontation; earlier confrontations do not recruit him.
- Recruit Delita through an approved story event while preserving original guest appearances; the exact insertion and persistence behavior remain to be verified.
- Recruit Ovelia through an optional post-Lionel escort: Delita is the only player-controlled unit, Ovelia is AI-controlled, and recruited Delita is a prerequisite.
- Preserve CPU-controlled guest roles without duplicating recruited characters.
- Give Ovelia separate abilities **Royal Radiance**, **Crown's Grace**, and **Regal Rebirth**, with shorter casting times and no changes to the original White Mage skills; technical feasibility and exact values remain unverified.

Event triggers, character identities, roster persistence, and game integration remain to be verified. These are requirements, not implemented features.

Milleuda and Wiegraf remain in historical research and older design material;
they are not part of the current implementation scope.

## Architecture template

The future engineering direction is object-oriented C# with a game-independent
core, application use cases, explicit character modules, external adapters,
and one host/package. This is a design direction, not an approved runtime or
implemented architecture.

- [Three-character implementation design](docs/superpowers/specs/2026-12-29-three-character-implementation-design.md).
- [Requirements/evidence/unknowns matrix](docs/research/three-character-requirements-evidence-matrix.md).
- [Runtime and integration baseline decision](docs/adr/0002-runtime-and-integration-baseline.md) — explicitly deferred pending approved target evidence.
- [Native OpenCode configuration](opencode.jsonc).
- [Changelog](CHANGELOG.md).
- [AI contributor instructions](AGENTS.md).

OpenCode provides `/project-check`, `/architecture-review`, `/research-event`, and `/session-handoff`. Custom review/research agents are read-only; personal models/credentials and global configuration are not changed.

## References, not dependencies

- [fft-job-expansion / Legendary Jobs](https://github.com/unesprodrigofct/fft-job-expansion) is technical context only. This is not its fork, submodule, or additional package.

Do not commit game files, extracted third-party mods, credentials, private saves, or unapproved copied assets. Do not treat a technical reference as permission to reuse its content.

## License

Original project code and documentation are licensed under [MIT](LICENSE). Game content, other mods, upstream code, and third-party assets retain their own rights and terms.
