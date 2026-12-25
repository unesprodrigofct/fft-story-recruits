# Changelog

All notable changes to this project will be documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
There are no published mod releases yet. The implementation branch contains tested domain and adapter code, but does not yet contain a playable mod.

## [Unreleased]

### Changed

- Revised the Milleuda side quest so the battle version remains a Death Knight at job level 4, while a separate same-identity scene unit is offered at job level 1 through the native party-change flow. This source-supported package candidate is automated-testable but still requires in-game identity/recruitment confirmation.
- Fixed Milleuda's ENTD identity encoding: her named-character field (75) is now distinct from unit ID 131 in both battle and recruitment-scene records.
- Reworded the recruitment rumor to name Lenalian Plateau directly, without claiming the map marker is blue.
- Restored the Framework-supported unsigned story-progress bounds (`0–65535`). The earlier signed-overflow explanation for the missing rumor was incorrect for the Framework's rumor predicate; the WotL interaction remains unresolved.
- Replaced Milleuda's flag-only victory generation with a required, validated local event-094 input. Its executable instructions and music metadata are preserved, native padding is omitted, and the win flag cannot terminate the script before results. No extracted native script is included in source or tests.
- Withheld another playable-test ZIP after Probe 29 reproduced wrong appearance, missing result screens/dialogue/recruitment, and an unrelated campaign transition. A complete candidate remains blocked on safe persistent identity/job/sprite mapping and scene-opening integration; automated tests do not resolve these gates.
- Identified an offline WotL Restoration 3.1.0 rumor-list incompatibility: its Rendezvous filter hides key 63, while its Gossip table already contains every key below 40. Another shared-number reservation cannot resolve this combination; no WotL files or runtime hooks were modified.
- Per user decision, WotL Restoration 3.1.0 compatibility is deferred to future backlog rather than required for the initial mod. The known conflict can hide the Milleuda rumor; this is not a claim that all mod features fail with WotL installed.
- Aligned the follow-up package's Death Knight job ID with the installed Framework allocation for its ModConfig ID (174; the prior package used 159, which belonged to the older integrated-test ID).
- Revised the Milleuda quest entry to start the battle event directly and play its dialogue through the battle's `Start` event, rather than chaining from a separate story scene. This requests the game's battle-entry flow but remains unverified in game.
- Changed only the Milleuda side quest to Lenalian Plateau battle map 77, with source-verified valid unit/deployment tiles. Its six soldiers use the Framework's party-scaled character-level sentinel, career-job level 6, and career-job fields matching their main jobs; they retain their Red appearance and randomized secondary-command state. The six now form a spaced ring around Milleuda with at least one empty tile between every pair. The custom Death Knight supplies the derived dark-gray palette to all team slots; visual confirmation remains pending.
- Changed the Milleuda entry and victory scripts to use battle speech boxes and added the documented opening camera/standing/wait sequence; the visual backdrop fix remains unverified in game.
- Added the native pre-battle objective `Defeat Milleuda!`, marked through `MilleudaEntry.ObjectiveInScript`. The battle still ends when Milleuda is beaten, not when every soldier is defeated.
- Chained `MilleudaWon` to a separate `MilleudaRecruitmentScene`, moving the four-line Ramza/Milleuda conversation before the native party-change screen. The recruitment scene uses the distinct level-1 party unit; the battle-won event no longer attempts recruitment inline.
- Left `MilleudaRecruitmentResolved` unset because the inspected Framework sources do not expose whether the player accepted or declined the native join prompt. The battle-won flag still prevents the initial battle from starting again. Runtime objective, chain, party change, and accept/decline behavior remain unverified.
- Generated the 11-entry v13 test ZIP and matching test-folder copy; package preflight reports zero issues. Automated structure checks do not establish in-game objective display, event sequencing, or recruitment.
- Runtime test of v13 reproduced the story-event regression: the log shows `MilleudaWon` and the party-unit data hook, but no `MilleudaRecruitmentScene begins` before the campaign scene. The serialized `NextEvent` is not proven to execute; do not use v13 as a successful runtime candidate.
- Revised the Wiegraf target to require recruited Milleuda and use a playable 3-versus-4 battle. The authored package now uses four demons and includes the approved rumor/dialogue, but launch, defeat, and recruitment behavior remain unverified in game.
- Removed superseded Wiegraf design/plan documents so agents use the current Wiegraf and Milleuda specs/plans.

### Added

- C# recruitment eligibility rules for all four story characters, including Delita→Ovelia and Milleuda→Wiegraf gates. The rules are unit-tested but are not yet connected to game events or the roster.
- Application service and roster-reader port for checking eligibility from a supplied roster snapshot; no game-facing roster adapter is included.
- Story-progress gates for Delita's Chapter 2 opening side quest and Milleuda's optional Chapter 2 window, plus an earlier Wiegraf gate/battle contract. The five-demon Wiegraf contract is superseded by the revised four-demon target; these contracts are not yet connected to game event flags or battle setup.
- Pure C# decoder for the 54 persistent roster slots, validating the `0x258`-byte slot layout and empty-slot marker; it deliberately does not infer recruited-versus-guest status.
- C# preflight validation for Mod Studio side-quest manifests and bundled event scripts, including traversal protection and the Framework's 10,236-byte script limit; this does not claim that a quest is playable.
- Reusable memory-adapter primitives for masked signature scans that fail closed on zero/multiple matches and signed RIP-relative address resolution. The target-build signatures are not embedded or claimed as verified.
- Fingerprint extraction for roster and battle-unit snapshots using the documented offsets, enabling controlled before/guest/recruited snapshot comparisons without claiming the fingerprint itself proves recruitment.
- Fingerprint matching across occupied roster slots, with explicit not-found, unique, and ambiguous results for controlled guest/recruitment comparisons.
- Snapshot-backed implementation of `IRecruitmentRosterReader` using an injected verified identity map; missing identities return `Unknown`, present identities return `Ambiguous`, and only verified absent identities return `NotRecruited`.
- Pure recruitment-quest progress state with separate guest-appearance, quest-unlocked, quest-completed, and recruitment-confirmed milestones; battle victory and successful party change are required before recruitment is recorded. This state model is not yet wired to game flags or a party-change event.
- Explicit Wiegraf guest deployment in the side-quest battle plan: blue team and no player control, separate from the permanent roster and selectable party.
- ENTD guest-unit encoding that sets team/control fields while preserving all unrelated unit bytes; Wiegraf is encoded blue and without `Control`.
- ENTD battle-file assembly for 16 fixed unit slots, applying one-based deployment assignments and keeping empty slots zeroed.
- Fresh ENTD unit encoding with validated identity, appearance, stats defaults, position, faction, control, and monster flags, including an explicit primary-command field; plus 640-byte map-7 Wiegraf and Lenalian formations. The Death Knight profile mapping is unit-tested; the target build's black palette remains unverified.
- Mod Studio quest preflight checks for bundled 640-byte battle files, named battle references, event references, and protected-unit loss-event pairing.
- Wiegraf rescue package with four Archaeodaemons, a recruited-Milleuda gate, localized approved rumor/dialogue text, and native join-after-event encoding. Package tests do not prove the encounter launches or handles Wiegraf's defeat correctly in game.
- Added two explicit Death Knight package modes: the optional WotL Restoration mode references existing job 165 without redefining it; standalone mode emits an equivalent Mod Studio job definition at its allocated custom ID. WotL is not a required dependency.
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
