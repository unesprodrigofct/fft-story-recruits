# Changelog

All notable changes to this project will be documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
There are no published mod releases yet. The repository includes an experimental Ovelia local-data prototype, but it is not validated in game and has documented compatibility limitations.

## [Unreleased]

### Added

- Owner-authorized Ovelia experimental data directives, local packaging/export scripts, and validation checks. The prototype reuses IDs 359–361 and is not compatible with WotL Restoration in its current form because those IDs are used by Piracy/Balthier.
- Independent FFT Story Recruits repository for the Delita, Milleuda, and Ovelia recruitment project.
- Code-free initial template on `main`; implementation and its future feature branch are intentionally deferred.
- Responsibility READMEs preserving Core, Application, character-plugin, adapter, host, test, data, packaging, and script boundaries without generating source/project files.
- Architecture guide and ADR documenting inward dependencies and object-oriented design direction; dependency enforcement remains future work.
- Project overview and explicit separation from the Legendary Jobs technical reference.
- Draft object-oriented C# foundation design with a hexagonal core, application layer, explicit plugins, adapters, and a Reloaded-II host.
- Native OpenCode V2 configuration with a read-only technical reference, conservative permissions, two read-only agents, and four prompt-only commands.
- Explicit edit-deny coverage for the cached `fft-job-expansion@main` reference path.
- Contributor workflow and portable EditorConfig defaults.
- Proposed implementation testing strategy and CI requirements; these remain unimplemented and subject to future design approval.
- AI contributor guidance in `AGENTS.md`.
- WotL Restoration research notes identifying the Falls and chapel text-to-event associations, with unverified integration details clearly marked.
- Approved research/planning design for the Delita, Milleuda, Ovelia, and Wiegraf recruitment arcs, including Ovelia's named exclusive magic variants, with implementation still gated on technical feasibility and separate approval.
- Research register covering campaign chronology, event insertion conflicts, battle/roster risks (including the universal no-duplicate guest rule), candidate modding mechanisms, visual provenance, and unresolved runtime gates; no implementation or gameplay validation is claimed.
- Ecosystem and development-tool acknowledgements in `CREDITS.md`, distinguishing actual research use from planned runtime dependencies.
- Third-party notice inventory and redistribution requirements, including unresolved permission for direct WotL Restoration reuse.
- MIT License for original project code and documentation, without relicensing third-party material.

### Changed

- Documented the current Ovelia compatibility limits: WotL/Piracy conflict; FFT Level Scaling and Harder Story Battles remain unverified; Difficulty Enhanced is out of scope.
- Added the documented Harder Story Battles command-36 merge/load-order analysis; combined gameplay remains unverified.
- Recorded the Ovelia serialized command patch's omission of RSM values and the static Level Scaling package inventory; gameplay behavior remains unverified.

[Unreleased]: https://github.com/unesprodrigofct/fft-story-recruits/commits/main
