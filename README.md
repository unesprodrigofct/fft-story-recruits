# FFT Story Recruits

An independent **Final Fantasy Tactics: The Ivalice Chronicles** mod project focused on recruiting Gaffgarion, Delita, and Ovelia while preserving their story appearances.

## Status

**Shared foundation only; not a playable mod.** The repository has game-
independent Core/Application contracts and automated tests on .NET 10.
Experimental Ovelia ability JSON files are present, but no implemented
adapters/plugins or verified in-game behavior exists.

## Repository workflow

The shared foundation is built and tested independently of any game install.
Game and loader integration remain deferred; the approved .NET baseline does
not establish compatibility with Mod Studio, Reloaded-II, or the game.

Experimental Ovelia ability JSON files exist under `data/ovelia/`; they do not
establish target compatibility or in-game behavior. No runtime hooks, adapters,
or playable integration are present.

## Requested features

- Recruit Gaffgarion only through a separate optional event after his final Lionel Castle Gate confrontation; earlier confrontations do not recruit him.
- Recruit Delita through an approved story event while preserving original guest appearances; the exact insertion and persistence behavior remain to be verified.
- Recruit Ovelia through an optional post-Lionel escort: Delita is the only player-controlled unit, Ovelia is AI-controlled, and recruited Delita is a prerequisite.
- Preserve CPU-controlled guest roles without duplicating recruited characters.
- Give Ovelia separate abilities **Royal Radiance**, **Crown's Grace**, and **Regal Rebirth**, with shorter casting times and no changes to the original White Mage skills; technical feasibility and exact values remain unverified.

Event triggers, character identities, roster persistence, and game integration remain to be verified. These are requirements, not implemented features.

Milleuda and Wiegraf remain in historical research and older design material;
they are not part of the current implementation scope.

## Shared foundation and future architecture

Core owns game-independent identity and registration invariants. Application
depends on Core and owns recruited-state eligibility and explicit capability
readiness outcomes. Future character modules and integrations remain outside
this PR.

- [PR 2 shared foundation design](docs/superpowers/specs/2026-12-29-pr2-shared-foundation-design.md).
- [Three-character implementation design](docs/superpowers/specs/2026-12-29-three-character-implementation-design.md).
- [Requirements/evidence/unknowns matrix](docs/research/three-character-requirements-evidence-matrix.md).
- [Runtime and integration baseline decision](docs/adr/0002-runtime-and-integration-baseline.md) — explicitly deferred pending approved target evidence.
- [Native OpenCode configuration](opencode.jsonc).
- [Changelog](CHANGELOG.md).
- [AI contributor instructions](AGENTS.md).

## Development checks

Requires the .NET 10 SDK. Run `dotnet test FFTStoryRecruits.sln` to verify the
shared contracts and project-reference boundaries. These tests do not validate
Mod Studio, a loader, or in-game behavior.

OpenCode provides `/project-check`, `/architecture-review`, `/research-event`, and `/session-handoff`. Custom review/research agents are read-only; personal models/credentials and global configuration are not changed.

## References, not dependencies

- [fft-job-expansion / Legendary Jobs](https://github.com/unesprodrigofct/fft-job-expansion) is technical context only. This is not its fork, submodule, or additional package.

Do not commit game files, extracted third-party mods, credentials, private saves, or unapproved copied assets. Do not treat a technical reference as permission to reuse its content.

## License

Original project code and documentation are licensed under [MIT](LICENSE). Game content, other mods, upstream code, and third-party assets retain their own rights and terms.
