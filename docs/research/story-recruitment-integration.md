# Story Recruitment Integration Research

Research started: 2026-12-19.
Status: research synthesis complete; technical compatibility and gameplay remain unverified.

## Scope and evidence rules

This report supports the approved narrative requirements in
[Story Recruitment Arcs](../superpowers/specs/2026-12-19-story-recruitment-arcs-design.md).
It separates user-authored requirements from game facts and technical evidence.
Unknown IDs, formats, and trigger behavior remain unknown until verified.

Confidence labels:

- **User requirement** — requested and approved by the project owner; not a claim about the unmodified game.
- **Documented reference evidence** — reported by an existing research record; not independently re-extracted during this task.
- **Observed locally** — directly observed in this environment without exposing machine paths.
- **Unverified** — evidence is unavailable or insufficient.

## User requirements

The complete requirements and recruitment order are maintained in the linked
approved design. The following progression gates are especially important:

| Quest | Required prior state |
| --- | --- |
| Wiegraf post-Belias side quest | Milleuda has been recruited and is in the roster; she need not be in the normal formation. |
| Ovelia post-Lionel escort | Delita has been recruited and is in the roster; Milleuda is not a prerequisite. |

These are **user requirements**, not verified native game conditions.

The user also requires Ovelia to retain her existing skills and gain exclusive, shorter-cast variants of White Mage's Holy, Curaga, and Arise. The approved names/effects are Royal Radiance (Holy damage), Crown's Grace (powerful healing), and Regal Rebirth (full-HP revival). These are separate skills; the original White Mage skills must remain unchanged. Exact cast-time values are not yet specified.

Universal guest identity requirement: when any character is presented as a guest while already in the roster, do not create a duplicate roster entry or replace/reset the existing character. Keep the existing roster entry; the character may still participate in the story battle as required. This is a user requirement, not yet a verified native game behavior.

## Compatibility context

| Item | Evidence | Status |
| --- | --- | --- |
| Game edition/build installed for intended testing | Not safely observed during this task. The exact version is needed before event-format conclusions. | **Unverified** — request the version/build when needed; do not inspect or publish installation paths. |
| .NET SDKs visible to the current shell | `dotnet --list-sdks` reported `11.0.100`. | **Observed locally** on 2026-12-19; no SDK installed or changed. |
| .NET runtimes visible to the current shell | `dotnet --list-runtimes` reported `Microsoft.AspNetCore.App 11.0.0`, `Microsoft.NETCore.App 9.0.8`, `Microsoft.NETCore.App 11.0.0`, `Microsoft.WindowsDesktop.App 9.0.8`, and `Microsoft.WindowsDesktop.App 11.0.0`. | **Observed locally** on 2026-12-19; no runtime installed or changed. |
| Candidate reference target | The draft foundation design notes `net8.0-windows7.0` and `Reloaded.Mod.Interfaces` 2.4.0 in the separate technical reference. | **Documented reference evidence only**; not an approved target or proof of compatibility. |
| Reloaded-II / FFTIVC loader versions for the target game | Not observed. | **Unverified**. |
| Runtime, SDK, and package baseline for this repository | No C# solution or implementation exists. | **Unselected by design**; decide only after compatibility research. |

## Existing reference evidence

| Source | Recorded finding | Limit |
| --- | --- | --- |
| [`docs/research/wotl-restoration.md`](wotl-restoration.md) | WotL Restoration 3.1.0 is attributed to Dana Crysalis. Its prior analysis associates Delita/Ovelia at Zeirchele Falls with events `[513,514,515]` in `scenario9512.en.pzd`; it also records separate Ovelia sequences. | This task did not reopen the archive or independently inspect those records. The event-to-opening/battle/victory roles, deployment, conditions, and world-map trigger are explicitly unverified. |
| [`CREDITS.md`](../../CREDITS.md) | WotL Restoration is reference-only; applicable permission for direct reuse has not been established. | Attribution is not permission. Do not copy scripts, dialogue, or assets. The Ovelia event will be authored independently and the reference used only for general inspiration. |
| [`docs/superpowers/specs/2026-12-19-repository-foundation-design.md`](../superpowers/specs/2026-12-19-repository-foundation-design.md) | Candidate architecture and runtime constraints are documented; the foundation design remains a draft. | It does not authorize scaffolding, choose the repository runtime, or prove event integration. |

## Campaign sequence and event insertion findings

### Published guide evidence

| Source | Observed finding | Confidence / limitation |
| --- | --- | --- |
| [Game8 — Chapter 2 Walkthrough](https://game8.co/games/Final-Fantasy-Tactics/archives/543020) | Lists Chapter 2 battles in order: Dorter, Araguay Woods, Zeirchele Falls, Zaland, Balias Tor, Tchigolith Fenlands, Goug Lowtown, Balias Swale, Golgollada Gallows, Lionel Castle Gate, Lionel Castle Oratory. Balias Swale is battle 8; the walkthrough identifies Agrias as joining after the Balias Swale battle. | Search-indexed guide excerpt, not an in-game test or primary game data. Corroborates the user's position for Milleuda's unlock after Agrias at Balias Swale. |
| [IGN — Chapter 2 Walkthrough](https://www.ign.com/wikis/final-fantasy-tactics-the-ivalice-chronicles/Chapter_2_Walkthrough) | The Balias Swale section describes Lionel Castle forces pursuing Agrias and lists 2 Black Mages, 2 Archers, and 2 Knights. | Search-indexed guide excerpt; direct fetch returned HTTP 403. This is the original battle's reported enemy lineup, not a proposal for Milleuda's separate side battle. |
| [Neoseeker — Zeirchele Falls](https://www.neoseeker.com/final-fantasy-tactics-the-ivalice-chronicles/Zeirchele_Falls) | The published guide describes Delita and Ovelia present at the bridge battle, Ramza's party participating, and a post-battle scene in which Ovelia remains with the party as a guest. | Search-indexed guide excerpt; direct fetch returned HTTP 403. Establishes a canonical Chapter 2 battle that overlaps the characters and ambush premise, but not the exact event-script roles in the target build. |
| [Game8 — Chapter 2 Walkthrough](https://game8.co/games/Final-Fantasy-Tactics/archives/543020) and [Game8 — Riovanes Castle Keep](https://game8.co/games/Final-Fantasy-Tactics/archives/553191) | The guides place the Wiegraf/Belias sequence at Riovanes Castle Keep in Chapter 3 and describe the Wiegraf duel followed by the Belias battle. The latter reports four Archaeodaemons in the enhanced-version encounter. | Published walkthrough evidence, not a modded event result. The user's separate recruitment quest intentionally specifies five demons; do not substitute the canonical count. |

### Design compatibility flags

1. **Delita's new opening ambush overlaps the existing early Chapter 2 Zeirchele Falls battle.** Published guide evidence says the canonical Falls battle already includes Delita, Ovelia, and Ramza's party and concludes with Ovelia becoming a guest. The approved user design asks for an additional earlier ambush where Ovelia escapes before battle and Delita is a guest, while the design's non-goal says not to replace original campaign events. This is not yet proven impossible, but an insertion point that does not duplicate or replace the Falls sequence must be established before implementation.
2. **Milleuda chronology is supported by guide order, not tested game state.** Balias Swale is listed as Chapter 2 battle 8, after Goug Lowtown, and Agrias joins after the battle. The user's optional return trigger at Lenalian Plateau, its persistence through Chapter 2, and its close at the chapter boundary remain mod behavior requiring technical verification.
3. **Ovelia's after-Lionel access is unresolved.** The original campaign walkthrough proceeds from Lionel Castle Oratory into Chapter 3. Public WotL Restoration research confirms a Delita/Ovelia Falls sequence but does not establish a separate post-Lionel escort trigger. A new optional event/location may be possible, but no usable world-map gap or supported trigger has been proven.
4. **Wiegraf quest chronology is plausible but event access is unverified.** Wiegraf/Belias is a Chapter 3 Riovanes Castle Keep sequence. A new optional post-Belias map event is user-authored behavior; no source yet proves how to insert or gate it.

### Candidate technical capabilities (not adopted dependencies)

| Source | Reported capability | What it does not prove |
| --- | --- | --- |
| [The Ivalice Chronicles Mod Studio 0.13.1](https://www.nexusmods.com/finalfantasytacticstheivalicechronicles/mods/111) | Its page advertises new side quests, events, world-map settlements/roads, battles with win conditions, deploy areas, and event editing for maps, units, and story progression. It says new features require Mod Studio Framework and a separate Mod Studio Event Setup component. | A feature list does not prove that the exact campaign conditions or unit/guest transitions in this design work. The project is GPL-3.0 per the page; no source, package, or asset was copied or added here. Its source workflow lists Python, but this repository remains C# and no Python tooling was introduced. |
| [Event Instruction Upgrade](https://github.com/thomasjteachey/eiu-ivalice-chronicles) and its [writing-events guide](https://github.com/thomasjteachey/eiu-ivalice-chronicles/blob/main/docs/WRITING-EVENTS.md) / [API](https://github.com/thomasjteachey/eiu-ivalice-chronicles/blob/main/docs/API.md) | Docs describe marked event scripts, `RosterHasUnit`, `PostEvent`, `GenerateUnit`, event variables, and mod-defined battle condition tables. The runtime is a C# Reloaded-II mod; its documented tooling uses Python for conversion/build tasks. | This is a third-party library, not adopted or approved as a dependency. Its docs do not prove the target build, exact story event IDs, world-map side-quest discovery, or that every required vanilla instruction is available. The documented port says 42 instructions run; some are explicitly not ported. No scripts/tools were run or copied. |

## Battle and roster evidence

### Supported mechanisms described by tools

| Source | Evidence | Limitation |
| --- | --- | --- |
| [Mod Studio 0.13.1](https://www.nexusmods.com/finalfantasytacticstheivalicechronicles/mods/111) | Advertises new battles with win conditions, deployment areas, enemy arrangements, and event editing; its 0.11/0.12 changelog names event map/unit/progression editing and new side quests. | General feature claims only. The exact guest/AI rules, fail conditions, campaign join persistence, and compatibility with this target's game build remain unverified. |
| [Event Instruction Upgrade — WRITING-EVENTS](https://github.com/thomasjteachey/eiu-ivalice-chronicles/blob/main/docs/WRITING-EVENTS.md) | Documents marked event scripts, `GenerateUnit`, `LoadConditionals`, event variables, and `PostEvent` writing per-event map settings. | Does not prove that any particular battle condition or world-map event can be safely attached to the user's target event. |
| [Event Instruction Upgrade — INSTRUCTIONS](https://github.com/thomasjteachey/eiu-ivalice-chronicles/blob/main/docs/INSTRUCTIONS.md) | Describes `RosterHasUnit` and guest-inclusive unit lookups. | `RosterHasUnit` includes the remaster's 54 roster slots, including guest slots 50–53. By itself it may return true for a story guest, even when the user requires the character to have been recruited. |
| [Event Instruction Upgrade — MEMORY-MAP](https://github.com/thomasjteachey/eiu-ivalice-chronicles/blob/main/docs/MEMORY-MAP.md) | Documents a mapping between 20 PS1-style roster slots and 54 remaster slots, with guest slots at 50–53, and a `WorldUnitAddress` path for guest slots. | Describes the library's November 2026 memory map; it is not verified against the user's installed build. No safe recruitment-state predicate has been established here. |

### Required battle/roster matrix

| Event | User-required units and outcome | Evidence status |
| --- | --- | --- |
| Delita opening ambush | Ramza's normal party plus guest Delita; Ovelia is absent after escaping. Defeat Northern Sky attackers and keep Delita alive. | New battle and guest conditions are advertised as possible by external tools, but the required Chapter 2 insertion point, exact roster state, loss/retry, and guest-to-recruited transition are unverified. |
| Milleuda return | Ramza's group fights enemy-boss Milleuda plus 3 Knights, 2 Black Mages, and 1 Thief. Victory when Milleuda is defeated; the six soldiers may remain. She accepts joining after dialogue. | General battle creation is advertised; the exact boss-only victory condition, Death Knight unit record, recruit outcome, repeated entry, and progression preservation are unverified. |
| Ovelia escort | Delita is the only player-controlled unit; AI Ovelia must be protected and escorted to the exit. Ovelia joins after dialogue. This quest is gated by Delita already recruited. | General battle/AI/event features are advertised; exact escort objective and stateful campaign gate are unverified. |
| Ovelia-exclusive magic | Ovelia keeps her own existing skills and gains Royal Radiance (Holy), Crown's Grace (Curaga), and Regal Rebirth (Arise/full-HP revival). Only these separate Ovelia skills have shorter casting times; original White Mage skills stay unchanged. | No mechanism is verified for adding separate skills or assigning character-specific cast-time values. Exact times and in-game skill IDs remain open. |
| Wiegraf rescue | Player-controlled Ramza and Milleuda plus guest Wiegraf against five demons. Defeat the demons and keep Wiegraf alive; dialogue then makes Wiegraf recruitable as White Knight. The user reports that White Knight has only one skill in the game, Hallowed Bolt; no special skill restriction is requested. This quest is gated by Milleuda already recruited. | General battle/guest/custom-condition capabilities are documented, but exact five-demon setup, guest survival condition, Wiegraf recruitment/persistence, and the ability ID are unverified. |
| Any already-recruited character presented as a guest | Keep the existing roster entry and do not add a duplicate or reset/replace it; the character may still appear in the story battle. | No mechanism has been verified for all guest-event paths, including preservation of learned abilities/equipment and save/load behavior. |

### Roster identity risk

Delita is requested as recruitable before his existing Zeirchele Falls guest appearance. A later vanilla story battle may therefore attempt to create a second Delita while the recruited Delita is already on the roster. Ovelia likewise has an existing guest appearance before her requested later recruitment. The current design correctly requires no duplicate entries or erased progression, but no supported conditional replacement/guest suppression or state-preserving transition has yet been demonstrated. This is a blocker for implementation planning, not evidence that the feature is impossible.

The no-duplicate rule is universal, not limited to Delita and Ovelia: any character already in the roster who is later used as a guest must keep the existing roster entry without a second entry or reset. Whether the guest battle can reuse that identity without modifying its roster data is unverified.

The `RosterHasUnit` behavior described above is not sufficient proof of recruitment status because it includes guests. A later implementation plan must identify and test a roster predicate that distinguishes “recruited and in roster” from “present only as a guest,” including repeat events and save/load.

## Visual asset and provenance findings

| Source | What is supported/documented | What remains unknown |
| --- | --- | --- |
| [Nenkai FFTIVC modding guide — G2D texture modding](https://nenkai.github.io/ffxvi-modding/modding/creating_mods_fft/) | The FFTIVC Mod Loader can override G2D texture files under `system/ffto/g2d/tex_<fileIndex>.bin` in a mod. | The texture index and exact data/layout for Milleuda's animated dialogue portrait, and whether a recolored portrait can preserve all its animation states, have not been mapped. |
| [FFT Ivalice Chronicles Sprite Modding Toolkit v1.3.0](https://www.nexusmods.com/finalfantasytacticstheivalicechronicles/mods/20) | Describes extracting sprites as PNG/BMP, editing and repacking them, palette editing, and battle-sprite previews. Its author credits original extraction/format research contributors. | The page describes character sprites, not this project's exact portrait change. The toolkit was not run or adopted; do not reuse its bundled assets without checking its permissions. |
| [FFT Sprite Porter](https://www.nexusmods.com/finalfantasytacticstheivalicechronicles/mods/159) | Its page explicitly says portraits are not changed by that sprite-replacement workflow. | It does not provide a solution for Milleuda's matching dialogue portrait. |
| [Mod Studio 0.13.1](https://www.nexusmods.com/finalfantasytacticstheivalicechronicles/mods/111) | Advertises HD sprite/effect editing and new content creation. | The page does not establish the exact animated dialogue-portrait recolor workflow or the correct original asset mapping. |

### Provenance decision

- The visual changes requested for Milleuda (battle sprite and matching animated dialogue portrait), black enemy uniforms, and Wiegraf's Chapter 1 sprite are requirements, not assets or formats currently mapped.
- Any extraction or editing must happen only in an authorized local development workflow. Do not add extracted original game assets, unapproved third-party files, or generated derivatives to the repository.
- WotL Restoration remains general reference only, with direct reuse gated on permission. No WotL Restoration content was used to define the color changes or recruit assets.
- Mod Studio's page identifies GPL-3.0; its framework is not adopted. The Sprite Modding Toolkit is not adopted and its assets are not used. If either is later selected as a project dependency or bundled tool, review exact license/permission terms and update credits/notices first.
- No Python scripts, packages, or project tooling were introduced. The external event toolkit pages mention Python utilities; they have not been run or adopted. The mod's product implementation remains planned in C#.

The current supported route is therefore **unverified for the portrait requirement**. A later implementation plan must not claim visual consistency until both sprite and animated dialogue portrait can be recolored and tested together in-game.

## Unknowns to resolve

- Exact target game/build and corresponding event/battle data version.
- Supported insertion points for Delita at the Chapter 2 opening and the optional Milleuda, Ovelia, and Wiegraf quests.
- Supported battle setup, guest/AI control, victory/failure conditions, retry behavior, and world-map progression gates.
- Recruitment identity/persistence across CPU guest appearances, save/load, repeated events, and learned abilities/equipment.
- Universal handling of guest events for characters already in the roster, without duplicate entries or overwriting/resetting their existing state.
- A reliable way to distinguish recruited roster members from guest-only entries when evaluating the Delita→Ovelia and Milleuda→Wiegraf quest gates.
- Sprite, portrait, palette, and uniform modification formats and a provenance-safe workflow.
- Exact mapping of the animated dialogue portrait and validation that all of its states use the recolored palette.
- Exact Zodiac Stone / Lucavi story mechanism behind Milleuda's return, beyond the user's requirement that a Zodiac Stone directly resurrects her.
- Game ability ID for Hallowed Bolt; the user's report that White Knight has only this one skill has not been independently verified here.
- Whether the game/tooling supports three separate Ovelia-only skills with distinct names and shorter casting times while preserving the original White Mage skills unchanged; exact cast-time values require research and balance decisions.

## Feasibility synthesis and implementation-plan boundaries

### Go/no-go matrix

| Requirement area | Evidence-backed status | Gate before implementation |
| --- | --- | --- |
| Chapter 2 route and Balias Swale ordering | **Supported as campaign chronology by published guides**: Balias Swale is battle 8 and Agrias joins afterward. | Exact in-game build/locale not verified; confirm names and state flags in the target build. |
| Delita's additional opening ambush | **Potentially feasible, insertion unresolved**. New battles/events are advertised by Mod Studio, but canonical Zeirchele Falls already has a Delita/Ovelia battle. | Choose/verify an insertion that does not accidentally replace or duplicate the Falls scene. Verify guest-to-roster transition and enemy objective. |
| Milleuda's revisitable recruitment battle | **Potentially feasible, trigger and roster behavior unverified**. Mod Studio advertises events/new battles; EIU describes event condition and unit mechanisms. | Verify Lenalian Plateau return availability, Chapter 2 close condition, boss-only victory, recruitment persistence, and appropriate unit data. |
| Wiegraf rescue side quest | **Potentially feasible, side-quest trigger and guest condition unverified**. New optional events/battles and custom conditions are described by external tools. | Verify post-Belias map access, the Milleuda-recruited prerequisite, five-demon setup, Wiegraf guest survival, and safe post-battle recruitment. |
| Ovelia escort after Lionel | **Potentially feasible, optional map access unverified**. Mod Studio advertises side quests/events/world-map content; WotL is only general inspiration. | Verify a post-Lionel optional trigger, Delita-recruited prerequisite, AI Ovelia/solo-Delita deployment, escort failure rule, and post-battle recruitment without copying WotL content. |
| Ovelia-exclusive magic | **Requested, technical mechanism unverified**. The names/effects are approved by the user; no cited source proves new character-exclusive spells or per-character cast-time tuning. | Verify separate skill records, effects, and shorter cast times that affect only Ovelia's variants and leave the White Mage originals untouched; establish exact cast-time values through balance research. |
| Recruited-vs-guest quest gates and duplicate prevention | **Not proven**. EIU docs say `RosterHasUnit` searches guest slots too; no separate recruited-state predicate has been verified. | Prototype/tests must distinguish guest-only story appearances from recruited roster membership and prove save/load, retries, and no duplicate/erased progression. |
| Universal guest reappearance for rostered characters | **Required, mechanism unverified**. The user requires any already-recruited character to keep their existing roster entry when a story event presents them as a guest. | Verify every relevant guest-event path avoids duplicate roster entries and preserves abilities, equipment, and other state; guest-inclusive lookup alone is insufficient. |
| Sprite/palette changes | **A possible sprite-editing workflow is documented**, but exact character mappings and game build are unverified. | Verify original game sprite IDs and safe local extraction/repack workflow. |
| Matching animated dialogue portrait | **Blocked pending research**. General G2D texture overrides exist, but the exact portrait texture and animated states are unmapped; a sprite porter explicitly does not change portraits. | Find and test an independent portrait workflow before claiming the black recolor is complete. |
| Runtime and dependency baseline | **Unselected**. Local .NET SDK/runtime versions are observed, but the target game/loader build is not. Mod Studio and EIU are third-party candidates, not adopted dependencies. | Establish the exact target game and loader build; then compare supported mechanisms, license/notice obligations, and C# compatibility. |

### Recommended evidence-first direction

1. Use Mod Studio's advertised new event/side-quest/battle support as the first candidate for authoring the new encounters, but do not assume its feature list proves the exact campaign gates.
2. Evaluate Event Instruction Upgrade only if supported event scripting/roster checks are needed beyond the Mod Studio route. It is an optional external C# library, not a current project dependency; its Python event conversion/build utilities are not adopted.
3. Do not select either tool, framework, or runtime until the target game/loader build is identified and the exact capabilities are tested. The current evidence does not justify changing the C# target or adding packages.
4. Treat the animated dialogue portrait as a separate blocking visual task. A successful battle-sprite recolor alone does not satisfy the user requirement.

### Design decision to bring back before implementation

The user-approved Delita arc adds an ambush at the beginning of Chapter 2, with Ovelia escaping and Delita remaining as a guest. Published guide evidence places an existing Delita/Ovelia battle at Zeirchele Falls as Chapter 2 battle 3. The spec also says original battles should not be replaced. Before implementation, confirm whether the new ambush is a distinct event before the original Falls battle (preferred if technically supported) or whether the user wants a change to that existing scene. Do not choose silently or merge/replace the Falls battle without approval.

### Separate future implementation plans

After the design conflicts and compatibility gates are resolved, create independent plans with shared contracts introduced only if research proves they are needed:

1. **Delita opening recruitment** — distinct insertion, Northern Sky enemy formation, guest survival, recruitment state, and duplicate handling at later Falls.
2. **Milleuda return recruitment** — Chapter 2 unlock/close window, Lenalian Plateau revisit, boss-only victory, Death Knight, Zodiac Stone story, six soldiers, and sprite/portrait research-backed deliverables.
3. **Ovelia escort/recruitment and exclusive magic** — Delita-prerequisite gate, optional post-Lionel access, Delita-only player unit, AI Ovelia, escort objective, recruitment, and Ovelia-only Royal Radiance/Crown's Grace/Regal Rebirth with separately tuned shorter casting times. Preserve original White Mage skill behavior.
4. **Wiegraf post-Belias side quest** — Milleuda-prerequisite gate, Ramza/Milleuda party, guest Wiegraf, five demons, survival, White Knight return, and recruitment.
5. **Shared event/roster infrastructure** — only the minimal tested logic needed to distinguish recruited units from guest-only entries and prevent duplicate/progression loss, including the universal rule for any already-rostered character presented as a guest.

The dependency graph is narrative: Delita recruitment precedes Ovelia; Milleuda recruitment precedes Wiegraf. The two prerequisite quests need not be linked to each other.

### Foundation/runtime gate

The game build and loader versions are still unknown, so this discovery cannot make a responsible runtime compatibility recommendation. The existing `net8.0-windows7.0`/Reloaded interface candidate came from a separate reference project; EIU documents .NET 9 tooling, and Mod Studio has its own framework/event-setup requirements. Keep all of these as candidates and update the draft foundation only after the user supplies/approves the target build and the compatibility comparison is complete.

## Task 2–5 verification boundary

- Research is based on published guide/tool documentation and the existing WotL reference record; no event files or installed game data were opened.
- Sources that returned HTTP 403 were used only via visible search-indexed excerpts and are identified as such above.
- No prototypes, in-game tests, runtime integration checks, or product-code tests were run. Every support statement is therefore either a documented tool capability or an unresolved question—not a verified working mod feature.

## Ovelia exclusive skills: target mapping gate

**Blocked for ability authoring.** The framework checker found the base ability
table and its expected readers in the Enhanced executable for Steam Build ID
`24304444`. Effective base CT, a personal attachment to recruited Ovelia, and
three verified allocations for the target remain open. The recorded loader
baseline is game version `1.00`, FFTIVC Mod Loader `1.7.5`, and Mod Studio
Framework `2.0.7`.

### Source spells and the native Princess command

The loader `1.7.5` [AbilityData](https://github.com/Nenkai/fftivc.utility.modloader/blob/c74047dc1b36bfe1bf6a466cf3645f1fe9815425/fftivc.utility.modloader/TableData/AbilityData.xml)
and [JobCommandData](https://github.com/Nenkai/fftivc.utility.modloader/blob/c74047dc1b36bfe1bf6a466cf3645f1fe9815425/fftivc.utility.modloader/TableData/JobCommandData.xml)
agree with the action keys in Mod Studio `0.13.1`'s
[AbilityActionDefaults](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio/blob/9bdb05f7ff8500362592446b38db5c632798e6f3/data/AbilityActionDefaults.txt).
That file explains that its defaults are derived from War of the Lions and that
Enhanced overrides some values. Use this evidence to identify the records to
inspect, not to select variant timing.

| Source | Ability ID | Action key | Reference default CT | Target NEX CT override | Effective target CT |
| --- | ---: | ---: | ---: | ---: | --- |
| Holy | 15 | 15 | 6 | `-1` (inherits) | Unverified |
| Curaga | 3 | 3 | 7 | `-1` (inherits) | Unverified |
| Arise | 6 | 6 | 10 | `-1` (inherits) | Unverified |

Loader [JobData](https://github.com/Nenkai/fftivc.utility.modloader/blob/c74047dc1b36bfe1bf6a466cf3645f1fe9815425/fftivc.utility.modloader/TableData/JobData.xml)
maps Princess job `12` to Holy Magicks command `36`, whose existing action slots
contain Aegis `212` and Dispelna `167`. Princess is the only job pointing to
command `36` in the published XML; two other commands named Holy Magicks have
different IDs (`49`, `76`). Generic White Mage job `79` points to White Magicks
command `10`, which includes all three source spells. The Princess-to-command
link is a job-level reference, not evidence that an Ovelia-only grant attaches
to her unit at recruitment, persists across job changes, or cannot be used by
another unit. That attachment and preservation of her existing skills remain
unverified.

### Data formats, allocation, and CT

- [Reloaded-II](https://reloaded-project.github.io/Reloaded-II/CreatingMods/)
  is the packaging and mod-loader context. FFTIVC Mod Loader provides
  the game-specific XML/NEX integration. Mod Studio Framework is a separate
  Reloaded-II mod that interprets Mod Studio ability and job manifests.
  Legendary Jobs illustrates one package declaring both integrations;
  this project has not adopted its files or gameplay content.
- The [loader guide](https://nenkai.github.io/ffxvi-modding/modding/creating_mods_fft/#hardcoded-table-editing)
  documents XML edits under `FFTIVC/tables/enhanced`; `AbilityData.xml` addresses
  the 512 hardcoded common records, and `JobCommandData.xml` addresses command
  slots. [AbilityActionData.xml](https://github.com/Nenkai/fftivc.utility.modloader/blob/c74047dc1b36bfe1bf6a466cf3645f1fe9815425/fftivc.utility.modloader/TableData/AbilityActionData.xml)
  is a placeholder. The separate, single-keyed
  [OverrideAbilityActionData NEX layout](https://github.com/Nenkai/fftivc-nex-layouts/blob/d4a60952531d82bfd8a4fbb76b1f9b363f721dc1/OverrideAbilityActionData.layout)
  uses a signed short for CT (charge time): a negative value inherits; a
  nonnegative value is applied as a byte to the keyed action, with zero
  specifying no charge delay. The key is not a unit or character condition.
- Mod Studio `0.13.1` identifies its shipped Framework as
  [2.0.7](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio/blob/9bdb05f7ff8500362592446b38db5c632798e6f3/helper/ModStudioEventSetup/ModConfig.json).
  Its [ability manifest parser](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio/blob/9bdb05f7ff8500362592446b38db5c632798e6f3/helper/ModStudioEventSetup/AbilityFile.cs)
  accepts `ModStudioAbilities/<ability>/ability.json`, format `Mod Studio ability`
  version `1`, with an internal `Name`, a vanilla `Like` reference, eight common
  `Record` bytes, fourteen `Action` bytes, and `Words.Name`/`Words.Description`.
  The action's CT is byte index `12` (zero-based), with no negative inheritance
  sentinel. `Like` supplies inherited behavior such as effect presentation;
  it is not the new action's identity. The framework has distinct storage for
  the common record and the action record under the same allocated number.
- The framework's [allocator](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio/blob/9bdb05f7ff8500362592446b38db5c632798e6f3/helper/ModStudioEventSetup/AbilityFile.cs#L265)
  reserves `512–548` and allocates `549–1023` by mod ID and internal ability name.
  Its [record table](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio/blob/9bdb05f7ff8500362592446b38db5c632798e6f3/helper/ModStudioEventSetup/AbilityRecords.cs)
  preserves the original 512 records, and its
  [action table](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio/blob/9bdb05f7ff8500362592446b38db5c632798e6f3/helper/ModStudioEventSetup/AbilityRoom.cs)
  writes a separate action record for each allocated ability. The range is
  evidence of capacity by design; no three IDs have been selected or proven
  free on the target. The loader XML's populated ID range also does not identify
  unused records.
- The documented [skillset binding](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio/blob/9bdb05f7ff8500362592446b38db5c632798e6f3/helper/ModStudioEventSetup/AbilityPlan.cs)
  resolves named actions by the mod ID and ability name and maps them to an
  allocated framework job's skillset and slot.
  [`JobFile`](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio/blob/9bdb05f7ff8500362592446b38db5c632798e6f3/helper/ModStudioEventSetup/JobFile.cs)
  accepts generic jobs `74–93` for the top-level `Like`. Its separate `Game`
  field accepts only Dark Knight `160` and Onion Knight `161`. The normal
  `Skillset.Like` range is `5–23` and selects an icon source, not a native
  skillset to patch. Princess `12` and Holy Magicks `36` are outside these
  binding paths. Writing a placeholder or vanilla `Like` ID into the native
  command XML does not establish a framework binding or a personal grant.

### Validation and remaining evidence

Read-only checks parsed the versioned loader XML, cross-checked the three spell
keys and both job-to-command links, and validated the reference CT rows and a
read-only example manifest's shape. They passed for the published inputs.

- **Local extraction and table exports.** The supplied Enhanced unit directory
  contains sprite BINs. The separate `jobs.sqlite` export corroborates the
  spell names/IDs and the Princess `12` → `36` and White Mage `79` → `10` links.
  Its 512 English ability rows span `0–511`; it has no action or override
  table, and its build provenance is unverified. A separate supplied SQLite
  export of `nxd/overrideabilityactiondata.nxd` from the byte-matched temporary
  copy of Enhanced `0004.pac` was queried read-only. It has 368 distinct keys
  `0–367`. At keys `3`, `6`, and `15`, CT and all other scalar override fields
  are `-1`, both flag arrays are empty, and the unused field is `0`. This
  confirms the target NEX rows leave charge time inherited. The underlying
  action bytes, and therefore effective target CT, remain unverified.
- **Target executable.** The local XML/default sources and relevant checker
  files matched the published Mod Studio `0.13.1` files byte for byte. The
  [developer checker](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio/blob/9bdb05f7ff8500362592446b38db5c632798e6f3/helper/Checks/AbilityChecks.cs#L1-L20)
  was built from a temporary source copy for its original .NET 8 target and
  run via major runtime roll-forward on a byte-identical copy of the Enhanced
  executable. `dotnet Checks.dll --abilities <request.json> <report.json>`
  found 512 base common records of eight bytes each and all expected readers
  for the common (21), effect (4), and animation (8) tables. It reported an
  expanded table of 1,024 slots starting allocations at `549`. This was a
  base-only check with no manifests or persisted allocation state; it returned
  zero assignments. No game or reference directory was modified.
- **Remaining gate.** Verify the inherited CT values in the target's base
  action records, and verify that recruited Ovelia receives the variants and
  retains her existing skills across job changes. The local
  SQL and XML describe jobs and commands, while the matching Framework
  `AbilityPlan` requires a mod-owned job/skillset binding. Once the personal
  path is demonstrated, prove three distinct allocations with the actual
  allocation state and confirm the original spells remain untouched. No
  gameplay validation was performed.

## Permissions and handling

- No game/mod files, dialogue, assets, binaries, saves, or extracted data were added to this report.
- `fft-job-expansion` and WotL Restoration remain read-only.
- The game/build version, loader support, and direct-reuse permission must not be inferred from names, IDs, or the reference project.
- Any future direct use of WotL Restoration material is blocked until applicable permission is documented.

## Task 1 verification

- `dotnet --list-sdks` — observed SDK version only; no path retained.
- `dotnet --list-runtimes` — observed runtime names/versions only; no paths retained.
- No C# build, test suite, game inspection, or in-game validation was run; this repository has no product code.
