# Changelog

All notable changes to this project will be documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
There are no published mod releases yet. The current repository contains a tested shared foundation, not a playable mod; game and loader integrations remain deferred.

## [Unreleased]

### Added

- .NET 10 Core/Application solution and xUnit test harness for character identity, duplicate-safe registration, recruited-versus-guest eligibility, explicit capability outcomes, and production project-reference direction.
- Approved shared-foundation design and an ADR that separates the .NET test baseline from deferred game integration.
- Three-character implementation design and reconciled implementation-facing scope for Gaffgarion, Delita, and Ovelia; runtime and gameplay remain unimplemented and gated.
- Requirements/evidence/unknowns matrix for the three in-scope characters, with missing technical evidence kept explicit.
- Runtime/integration ADR recording the deferred baseline and the evidence needed before scaffolding or dependency adoption.
- Initial independent FFT Story Recruits repository, originally documenting Delita, Milleuda, and Ovelia recruitment.
- Original code-free template baseline on `main`; the shared foundation is now implemented without game integration.
- Responsibility READMEs preserving Core, Application, character-plugin, adapter, host, test, data, packaging, and script boundaries without generating source/project files.
- Architecture guidance and ADR documenting inward dependencies; automated tests now enforce the Core/Application production project-reference direction.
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

[Unreleased]: https://github.com/unesprodrigofct/fft-story-recruits/commits/main
