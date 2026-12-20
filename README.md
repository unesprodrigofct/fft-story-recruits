# FFT Story Recruits

An independent **Final Fantasy Tactics: The Ivalice Chronicles** mod project focused on recruiting Delita, Milleuda, and Ovelia while preserving their story appearances.

## Status

**Code-free template.** This repository contains documented architecture folders and native OpenCode configuration, not a playable mod. No C# solution, implemented adapters/plugins, unit-test suite, or build CI exists yet.

## Repository workflow

The initial `main` branch is a code-free project template: documented architecture folders, declarative OpenCode setup, overview, contributor instructions, license, credits, third-party notices, changelog, research, and design documents.

No C# files, projects, runtime hooks, or gameplay implementation belong to this initial template. Create a feature branch for implementation later, after the relevant design is approved. No feature branch has been created yet.

## Requested features

- Recruit Delita after Chapter 1, with story-driven job progression.
- Recruit Milleuda after Balias Swale in Chapter 2, with a black recolor, Death Knight progression, HP/MP absorption, and interactions with Wiegraf.
- Recruit Ovelia through an optional Delita-only escort battle inspired by War of the Lions.
- Preserve CPU-controlled guest roles without duplicating recruited characters.
- Give Ovelia independent abilities named **Royal Grace**, **Sacred Rebirth**, and **Crown's Judgment**, with faster casting and no changes to White Mage.

Event triggers, character identities, roster persistence, and game integration remain to be verified. These are requirements, not implemented features.

## Architecture template

C# with object-oriented design and a modular hexagonal architecture: a game-independent core, application use cases, explicit plugin contracts, external adapters, and one Reloaded-II host/package.

- [Architecture and reserved directories](docs/architecture.md).
- [Code-free template scope](docs/superpowers/specs/2026-12-19-code-free-template-design.md).
- [Contributing and OpenCode commands](CONTRIBUTING.md).
- [Native OpenCode configuration](opencode.jsonc).
- [Repository and architecture design](docs/superpowers/specs/2026-12-19-repository-foundation-design.md) — draft awaiting approval.
- [WotL Restoration research](docs/research/wotl-restoration.md).
- [Credits and reuse status](CREDITS.md).
- [Third-party notices and redistribution inventory](THIRD_PARTY_NOTICES.md).
- [Changelog](CHANGELOG.md).
- [AI contributor instructions](AGENTS.md).

OpenCode provides `/project-check`, `/architecture-review`, `/research-event`, and `/session-handoff`. Custom review/research agents are read-only; personal models/credentials and global configuration are not changed.

## References, not dependencies

- [fft-job-expansion / Legendary Jobs](https://github.com/unesprodrigofct/fft-job-expansion) is technical context only. This is not its fork, submodule, or additional package.
- [WotL Restoration](https://www.nexusmods.com/finalfantasytacticstheivalicechronicles/mods/33), by Dana Crysalis, is a research reference. No files from it are included.

Do not commit game files, extracted third-party mods, credentials, private saves, or unapproved copied assets. Third-party reuse requires applicable permission, provenance, and attribution; see [CREDITS.md](CREDITS.md).

## License

Original project code and documentation are licensed under [MIT](LICENSE). Game content, other mods, upstream code, and third-party assets retain their own rights and terms; see [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
