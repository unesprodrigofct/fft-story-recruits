# FFT Story Recruits

An independent **Final Fantasy Tactics: The Ivalice Chronicles** mod project focused on recruiting Delita, Milleuda, and Ovelia while preserving their story appearances.

## Status

**Experimental local prototype.** Ovelia's three ability variants have data directives, validation scripts, and a locally generated package, but they have not been installed or validated in game. Delita and Milleuda/Wiegraf remain research and prototype plans; no playable recruitment events are implemented.

## Repository workflow

The initial `main` branch is a code-free project template. Experimental feature work is isolated on feature branches; generated game-derived package artifacts remain local and are not tracked.

There is no C# solution, runtime hook, or implemented recruitment-event integration. Keep research, data-prototype behavior, and in-game verification clearly distinguished.

## Requested features

- Recruit Delita after Chapter 1, with story-driven job progression.
- Recruit Milleuda after Balias Swale in Chapter 2, with a black recolor, Death Knight progression, HP/MP absorption, and interactions with Wiegraf.
- Recruit Ovelia through an optional Delita-only escort battle inspired by War of the Lions.
- Preserve CPU-controlled guest roles without duplicating recruited characters.
- Give Ovelia independent abilities named **Royal Radiance**, **Crown's Grace**, and **Regal Rebirth**, with faster casting and no changes to White Mage.

## Compatibility limitation

The Ovelia prototype uses native ability IDs 359–361. Those IDs are also referenced by Piracy command 225, selected by job 162 (Balthier). As a result, this prototype can alter Piracy/Balthier abilities and is **not compatible with WotL Restoration in its current form**. The Mod Studio allocator route does not solve this for native Princess command 36: it allocates IDs 549–1023, while the native command encoding supports only IDs through 511 and the reviewed planner only targets mod-owned jobs.

Compatibility with FFT Level Scaling and Harder Story Battles has not been validated in game. Harder Story Battles also edits Princess command 36, so the command fields must be composed and tested together. Difficulty Enhanced compatibility is out of scope. See [compatibility research](docs/research/mod-compatibility.md) and the [Ovelia prototype validation](docs/research/ovelia-experimental-validation.md).

## Architecture template

C# with object-oriented design and a modular hexagonal architecture: a game-independent core, application use cases, explicit plugin contracts, external adapters, and one Reloaded-II host/package.

- [Architecture and reserved directories](docs/architecture.md).
- [Code-free template scope](docs/superpowers/specs/2026-12-19-code-free-template-design.md).
- [Contributing and OpenCode commands](CONTRIBUTING.md).
- [Native OpenCode configuration](opencode.jsonc).
- [Repository and architecture design](docs/superpowers/specs/2026-12-19-repository-foundation-design.md) — draft awaiting approval.
- [WotL Restoration research](docs/research/wotl-restoration.md).
- [Requested mod compatibility and current limitations](docs/research/mod-compatibility.md).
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
