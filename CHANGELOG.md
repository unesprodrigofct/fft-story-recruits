# Changelog

All notable changes to this project will be documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
There are no published mod releases yet. The current repository is a code-free template with documentation and declarative tool configuration, not a playable mod.

## [Unreleased]

### Added

- C# recruitment eligibility rules for all four story characters, including Delita→Ovelia and Milleuda→Wiegraf gates. The rules are unit-tested but are not yet connected to game events or the roster.
- Application service and roster-reader port for checking eligibility from a supplied roster snapshot; no game-facing roster adapter is included.
- Story-progress gates for Delita's Chapter 2 opening side quest, Milleuda's optional Chapter 2 window, and Wiegraf's post-Belias side quest; plus a fixed Wiegraf battle plan with Ramza and Milleuda, Wiegraf as a protected guest, and five demons. These contracts are not yet connected to game event flags or battle setup.
- Pure C# decoder for the 54 persistent roster slots, validating the `0x258`-byte slot layout and empty-slot marker; it deliberately does not infer recruited-versus-guest status.
- C# preflight validation for Mod Studio side-quest manifests and bundled event scripts, including traversal protection and the Framework's 10,236-byte script limit; this does not claim that a quest is playable.
- Reusable memory-adapter primitives for masked signature scans that fail closed on zero/multiple matches and signed RIP-relative address resolution. The target-build signatures are not embedded or claimed as verified.
- Fingerprint extraction for roster and battle-unit snapshots using the documented offsets, enabling controlled before/guest/recruited snapshot comparisons without claiming the fingerprint itself proves recruitment.
- Fingerprint matching across occupied roster slots, with explicit not-found, unique, and ambiguous results for controlled guest/recruitment comparisons.
- Snapshot-backed implementation of `IRecruitmentRosterReader` using an injected verified identity map; missing identities return `Unknown`, present identities return `Ambiguous`, and only verified absent identities return `NotRecruited`.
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

[Unreleased]: https://github.com/unesprodrigofct/fft-story-recruits/commits/main
