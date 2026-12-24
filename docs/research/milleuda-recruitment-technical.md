# Milleuda Recruitment Technical Research

## Scope and evidence standard

This note records what the available Mod Studio source and installed
configuration establish. A field or number is not treated as proof of its
in-game appearance or persistence unless the source explains that behavior.
No game files or third-party assets are included in this repository.

## Findings

| Requirement | Evidence and finding | Confidence / implementation consequence |
|---|---|---|
| New Death Knight job and copied skills | In the Mod Studio reference tables, vanilla job 17 is Fell Knight and points to JobCommand 39; JobCommand 39 is Fell Sword with actions 165 and 164 plus six reaction/support/movement IDs. The WotL Restoration archive labels job 165 “Deathknight (Argath)” and that row also points to command 39. The adapter supports an explicit WotL profile (ID 165, no replacement definition) and a standalone profile with an authored Mod Studio definition based on Fell Knight's record and Fell Sword. The user's installed Framework `Numbers.json` currently maps `fft.storyrecruits.milleuda.followuptest/Death Knight` to job ID 174 and maps the older `fft.storyrecruits.milleuda.integratedtest/Death Knight` to 159. | **The follow-up package must use 174 for its current ModConfig ID.** The previous v3 package used 159, so its battle ENTD did not point to the job allocated to this mod. This mismatch is a concrete cause of the wrong runtime job appearance. Allocation is environment-specific; recheck `Numbers.json` if the ModConfig ID or installed mod set changes. WotL remains optional and is not bundled. |
| Milleuda-specific battle identity | `data/EncounterNames.txt` names ENTD battle 396 “Releasing Miluda.” Read-only parsing of installed `battle_entd4_ent.bin` identifies its fourth slot as unit ID 131, unit-name value 75, sprite set 129, job 76, palette 3, at (5,4). `event_attack_out.en.bin` associates battle 396 with scenarios 51/52 on map 91. | **Original identity and normal encounter sprite mapping confirmed.** This identifies the vanilla Miluda unit mapping, but does not establish that its generic sprite/palette provides the requested black Death Knight appearance. |
| Black Milleuda battle sprite | Mod Studio's custom-job schema documents `Look.Colors` as one to five 16-color palettes per gender; teams select palette slots by faction. The user clarified that black is the custom class's visual appearance, while red remains normal hostile allegiance. The standalone Death Knight now authors five matching black female palettes, keeping skin/hair tones distinct from dark armor/clothing; no third-party palette or sprite asset is copied. | **Authored candidate, runtime unverified.** The supported schema allows class-specific palettes, but only the next in-game run can confirm that the Framework applies them to the custom ENTD unit and recruited roster member as intended. |
| Matching black dialogue portrait | Mod Studio's `data/EventFaces.txt` documents event portrait slots, but the inspected reference does not provide a Milleuda black portrait mapping or an approved source asset. | **Unverified.** No matching portrait can currently be claimed. Do not bundle extracted assets. |
| Six soldiers' classes | `data/JobData.xml` has normal Knight job ID 76, Black Mage ID 80, and Thief ID 83 (generic entries; other character-specific entries also exist). | **High** for those generic class IDs. This establishes class mappings only, not uniform color, level, equipment, or balance. |
| Black soldier uniforms | ENTD exposes a palette field; inspected Mod Studio documentation does not establish which supported generic-unit palette yields the requested black uniforms. | **Unverified.** Do not invent a palette. |
| Defeat Milleuda while soldiers remain | `mod_studio/side_quests.py`, `Fight.to_json` (around lines 328–368), supports `WonWhen: { "Beaten": <unit slot> }`, distinct from the default every-enemy condition. | **High** for framework expression. A package may target Milleuda's battle unit slot while leaving the six soldiers alive. The slot is package-authored, not her permanent character identity. |
| Post-battle recruitment and re-entry | `mod_studio/side_quests.py` (around lines 123–132) documents the scene's join/New Party Member flow. The package leaves `MilleudaRecruitmentResolved` unset during entry/battle, sets it only in `MilleudaWon`, and requires it to remain 0 for the quest to start. | **Package-level retry eligibility is covered; runtime Retry/UI and party-state preservation are not.** A defeat before the Won event does not set the resolved flag, but the prior log does not prove the game's Retry button returned to this battle. Direct save-roster writes remain out of scope. |
| Dialogue camera in battle events | Mod Studio's sample battle-opening script initializes the camera (`0x19`), waits for the camera task (`0xE5`, task 4), then focuses each speaker (`0x1F`) and moves/waits the camera before battle speech (`mod_studio/quest_edits.py`, `battle_opening_script` and `_focused`). The sample won scene also focuses Ramza before its line. Runtime captures show the Milleuda opening and won dialogue over black; the package had emitted only message and message-wait instructions. | **Source-level cause identified and addressed:** both package dialogue phases now initialize a map-91 camera and focus each speaker before the line. The script uses battle speech-box kind `0x70`. Runtime confirmation that the black backdrop is gone is pending. |
| Chapter 2 start and expiry | Read-only parsing of installed `event_attack_out.en.bin` and the enhanced event scripts with Mod Studio's documented `BATTLE.BIN` instruction lengths: Battle 413 “Chapter 2 - Balias Swale” uses scenarios 175–179; scenario 179 returns to the world map and `event179.e` writes story progress 740. The following Battle 414 “Golgollada Gallows” uses scenarios 180–188. Its post-battle/route transition sets progress 790 in `event190.e` and returns to the world map before Battle 415 “Lionel Castle Gate” (scenarios 191–195), whose first progress write is 800. | **Source-backed candidate window: 740–790 inclusive**, meaning after Balias Swale through the world-map state immediately before Lionel Castle Gate. This is an explicit interpretation of the requested post-Balias “middle of Chapter 2” window; it does not start the quest automatically at Balias because the rumor still requires player activation. The prior `22..40` values are test fixtures only and are not campaign values. |
| Lenalian Plateau start and battle map | `mod_studio/map_roads.py` names world-map place 29 “Lenalian Plateau.” The scenario table maps battle 396 “Releasing Miluda” to battle map 91. | **Source mappings confirmed separately:** 29 is the world-map start place; 91 is the encounter's battle map. Do not conflate the two IDs. |
| Original Milleuda battle geometry | The installed `map_map091_9.bin` mesh has a 10×12 terrain grid. The original Miluda at `(5,4)` and three soldiers at `(5,2)`, `(6,2)`, `(7,2)` are nonblank, walkable tiles. Every map-91 tile is nonblank and walkable. | **Original map and positions confirmed.** The custom quest now targets map 91, preserves those four source positions, places the additional soldiers on observed walkable tiles, and deploys up to five party members on the walkable west-side 3×3 area `x=0..2, y=3..5`, facing East. Those deploy positions are authored choices, not claimed original deployment squares. |
| Former authored unit coordinates | ENTD stores `PositionX`/`PositionY` as map coordinates (`mod_studio/entd.py`, `ENTD_NUMERIC_SOURCES`). The prior custom setup used map 77 (an 11×11 grid) and placed three authored soldiers at `(11,10)`, `(12,9)`, and `(9,13)`, outside that grid. | **Map mismatch and three out-of-grid positions confirmed.** The package now uses the source encounter's map 91 and evidence-based positions. Whether this caused the reported Game Over remains a runtime question. |
| Wiegraf Chapter 1 appearance | `data/SpriteSetNames.txt` identifies sprite set 32 as “Wiegraf, chapter 1” and 40 as Chapter 3. | **High** in the reference; set 32 is an evidence-backed target for the requested normal appearance. Runtime appearance remains to be checked. |
| Recruited Milleuda identity in Wiegraf rescue | The documented party-change flow supports adding a unit, and ENTD can encode unit definitions. No inspected evidence demonstrates that a later side-quest battle automatically reuses a recruited story character with its existing equipment and learned state, or maps her roster identity to the required battle definition. | **Unverified.** Do not create a duplicate or claim state preservation. This is a required design/runtime gate before implementing the Wiegraf connection. |
| Custom-job package shape and appearance | The reference contains Mod Studio `job.json` examples with `Record`, `Skillset`, `Look`, and texture references. The helper guide (lines 4657–4686) says a custom job may use a generic look from 74–93; a custom Enhanced sprite requires its own sprite data and framework-assigned sprite numbers. A job can otherwise fall back to the look it resembles. | **Schema/runtime notes only.** A base look of 76 would resemble Knight, not prove a black Death Knight appearance. Do not bundle reference textures/assets; the safe black appearance remains unresolved. |
| WotL Restoration Deathknight reference | The locally available WotL Restoration 3.1.0 archive's `FFTIVC/tables/enhanced/JobData.xml` names job 165 “Deathknight (Argath)” and points it to command 39, with its own equipment/portrait row. This does not prove that the third-party class appearance or implementation can be reused. | **Name/job/command relationship confirmed in that mod only.** Do not copy its assets or class implementation; reuse permission is unresolved. Its job data does not solve the Mod Studio custom-job allocation or prove the requested black Milleuda appearance. |

## Failed quick-test evidence (2026-12-23)

- The package source authored seven encounter opponents in
  `MilleudaRecruitmentBattleFormation`; every unit was assigned
  `BattleTeam.Red`. That team assignment is consistent with the Framework
  schema, where the player's party is supplied by `Battle.Deploy`. The quest
  battle had no `Battle.Deploy` areas; this is the confirmed defect explaining
  why the game did not offer the player's party a normal deployment screen.
- The battle log records the Framework registering `MilleudaBattle` as a
  battle event starting with event 401, then records the battle starting and
  unit 1 being named Milleuda. Later it records the entry and battle events
  starting again. It does not record the screen contents or establish why
  Retry appeared broken.
- The failed run's visual report says the displayed character looked like
  Gaffgarion. The original named encounter now provides evidence for the
  normal unit mapping (unit ID 131, sprite set 129, palette 3), but 129 is
  the generic female sprite and no source proves that palette 3 appears as
  black armor or as a Death Knight.
- The current `WonWhen: { "Beaten": 1 }` targets an authored unit slot, and
  that slot does not set `LoadFormation`. The reference documents an immediate
  defeat case for a missing `LoadFormation` unit used by a loss/protection
  rule, but that is not the current slot configuration. Therefore the exact
  immediate-Game-Over cause is not yet established; missing player deployment
  is a confirmed serious defect, not proof of the only cause.
- The vanilla “Releasing Miluda” encounter is battle 396. Its ENTD identifies
  Miluda as unit ID 131 / unit-name 75, sprite set 129, job 76, palette 3, at
  `(5,4)` on map 91; the original encounter table confirms map 91, and its
  10×12 mesh confirms the original units' positions are walkable.
- The prior custom quest used map 77 rather than the original encounter's map
  91, with three soldiers outside map 77's grid. The package now uses map 91,
  preserves Miluda and the original three soldier positions, and puts the
  extra soldiers and a five-unit deployment area on tiles confirmed walkable
  by the map-91 mesh. These fixes are source-level; the previous runtime
  failure's exact cause is not proven.
- The direct quest start and `Battle.Start` dialogue linkage now match the
  documented schema. Mod Studio's reference battle scenes also initialize and
  focus the camera before dialogue. The Milleuda scripts lacked those camera
  instructions; they now emit camera initialization, focus, and camera-task
  waits before each line. This is source-supported but not yet a runtime
  confirmation that the black backdrop is gone.
- Both entry and victory scripts use battle speech-box kind `0x70`. A test pins
  the camera-focus and battle-box instruction order for every line.
- Mod Studio's battle-unit custom-job conversion carries `prereq_job_level`
  when it is 1–8 and otherwise falls back to job level 2
  (`mod_battles.with_job`). The ENTD byte is 9; byte 8 is the base generic job
  offset. Milleuda's custom Death Knight row now encodes base job offset 2
   (Knight 76 relative to generic job 74) and job level 4 there, separately from
   byte 3's random party-scaled character level. The user's roster screenshot
   shows Death Knight Lv. 1 after recruitment, which matches the approved reset;
   the screenshot is not evidence of her in-battle job level.
- The post-recruitment screen also shows JP 84. The job level 1 is the intended
  reset after recruitment; the separate battle ENTD career metadata now sets it
  to 4 for the encounter.
 - The user's screenshots show appearance changing with team allegiance. ENTD
   team 0/1 maps to Blue/Red, while custom-job `Look.Colors` supplies independent
   palettes per team. The standalone Death Knight now authors five matching
   female palettes to preserve its black look on either side; this still needs
   in-game confirmation.
- The battle screenshot shows the player's deployed party against the authored
  enemy formation. The quest starts at world-map place 29 (Lenalian Plateau)
  and intentionally loads tactical battle map 91, which the installed scenario
  table associates with vanilla “Releasing Miluda” (battle 396). These are
  different layers of the game, not two names for one screen. If the user's
  concern is that map 91's terrain itself is not the intended battle terrain,
  the expected terrain/map has not been identified by the runtime report.
- The existing log does not record a Retry selection, its screen, or result.
  The package keeps the quest unresolved until its Won/recruitment event, so
  a battle failure does not set the completion flag. That source-level state
  contract is covered, but the game UI's Retry transition and preservation of
  party state remain unverified.

The failed quick-test run does not provide enough evidence to select a correct
Milleuda identity/black palette or to claim Retry is fixed. Do not package the
next test candidate until these gates have evidence-backed resolutions.

## Current repository capability

- `EntdUnitDefinition` and `EntdUnitEncoder` expose independent sprite-set,
  main-job, palette, team, control, and join-after-event fields. The encoder
  exposes the byte-29 primary command field and validates basic ranges, but
  does not establish what a palette looks like or what a particular unit ID
  means to the game.
- `WiegrafRescueQuestPackage` serializes a side-quest manifest and
  `WiegrafQuestBattleFormation` assembles the revised four-demon ENTD formation.
  Both quest packages emit the user-approved rumor/dialogue in localized word
  files. Package tests verify references and authored bytes, not Framework
  loading or runtime recruitment.
- `CampaignStoryState` already models Chapter 2 started, Balias Swale complete,
  and Chapter 2 complete as semantic booleans. `CampaignRecruitmentGate`
  already opens Milleuda after Balias Swale and closes the window after
  Chapter 2. This is a game-independent domain rule, not a mapping of actual
  game progress values into the quest manifest.
- The reference's `WonWhen.Beaten` lets the Milleuda quest end when its authored
  boss slot is beaten; the C# package serializes this field and its focused
  package test passes.
- A baseline full solution test run on 2026-12-22 fails to compile because
  `WiegrafRescueQuestPackageFiles` has no `WordFiles` property and
  `EntdUnitDefinition` has no `PrimaryCommand` property. These are incomplete
  package/model features, not evidence of a runtime root cause.
- ENTD main-job values are supplied by `DeathKnightJobConfiguration`.
  `UseWotlRestoration()` selects job 165 without bundling a duplicate.
  `CreateStandalone(id)` accepts only the documented Mod Studio free-ID set and
  emits `ModStudioJobs/Death Knight/job.json`. Tests use 142 as an allocation
  fixture only, not as a confirmed user allocation.
- The latest full solution test run on 2026-12-23 reports Core 28/28,
  Application 23/23, and Adapter 48/48 passing.
  These tests use a fixture allocation and do not prove the job definition is
  installed or that the framework assigned ID 142. This is not in-game
  validation.

## Source locations

These are read-only technical references; none of their source or assets were
copied into this repository.

- Mod Studio reference checkout: `The-Ivalice-Chronicles-Mod-Studio-main`
  - `data/JobData.xml`
  - `data/JobCommandData.xml`
  - `data/SpriteSetNames.txt`
  - `data/EncounterNames.txt`
  - `data/EventFaces.txt`
  - `mod_studio/side_quests.py`
  - `mod_studio/map_roads.py`
- WotL Restoration 3.1.0 archive (read-only technical lookup)
  - `FFTIVC/tables/enhanced/JobData.xml` (Deathknight/Argath row, ID 165)
- Installed ecosystem reference:
  - `fft-job-expansion.special-jobs/ModStudioJobs/fallen-knight/job.json`
  - `fftivc.utility.modloader/TableData/JobData.xml`
- Sprite Porter tutorial: `fftivc.utility.spriteporter/TUTORIAL.txt`

## Implementation boundary

The framework supports the required boss-only victory and describes a native
party-join flow. The exact middle-Chapter-2 progress window remains unverified.
The new Death Knight job has a clear user requirement but still needs a
target-build-safe job definition and black appearance. Safe reuse of recruited
Milleuda state remains unverified. Keep runtime validation separate from
automated checks; do not treat the Wiegraf launch or defeat-freeze reports as
fixed until reproduced and validated in game.

## Follow-up research (2026-12-23)

This section records the newer user-approved side-quest requirements and
supersedes earlier map-91 and palette assumptions above **for the new
recruitment side quest only**. It does not authorize changes to either vanilla
story encounter with Milleuda.

| Requirement | Source evidence | Consequence |
|---|---|---|
| Milleuda named-character field | Mod Studio `entd.py` maps `unit_name` to ENTD byte 2 and `unit_id` separately to byte 32. The authorized local extraction's battle 396, slot 4 has `unit_id=131` and `unit_name=75`. The first integrated package encoded unit ID 131 but used the generic no-name sentinel 255 at byte 2; the user's runtime screenshot showed the wrong character. | Model `UnitName` separately from `UnitId`; write 75 for Milleuda in both her battle and scene party records, retaining 255 for generic soldiers. A new runtime run is still needed to confirm the identity and visual appearance. |
| Enemy job level and abilities | Mod Studio `mod_studio/entd.py` maps `level` to ENTD byte 3, `prereq_job` to byte 8, `prereq_job_level` to byte 9, and `secondary_command` to byte 11. Its generic-unit example sets `prereq_job = main_job - 74`, career job level 2, random secondary command/ability state, and `level=0xFE`; byte 3's `0xFE` is specifically “Party Level - Random.” | Runtime reported the enemies at Lv. 1 with no usable skills. Set soldier character level to 6 in byte 3, set byte 8 to `MainJob - 74` for Knight/Monk/Archer, keep career job level 6 in byte 9, and use byte 11's `0xFE` randomized secondary-command state. The exact battle skill picks remain runtime-dependent. |
| Job progress at recruitment | The Framework guide, `helper/README.md` lines 3827–3842, says a quest unit learns its job abilities at the career level in ENTD byte 9, and that a joining unit's job is loaded for the party before the game writes the battle unit back (`0x274EB8`), preserving its progress under that job. The guide/source for native side-quest scenes (`quest_edits.py` lines 725–747, 1255–1263, and `side_quests.py` lines 166–175) also supports a post-battle scene with its own `SceneUnits` ENTD and the normal `DisplayConditions 7` party-change screen. | Do not try to reset the battle unit: that join preserves career progress. Instead, the package can make the battle Milleuda (identity 131) not join, then offer a distinct scene-local ENTD record with the same identity 131 and Death Knight job level 1 through the documented scene-unit join flow. This is a separate battle/scene definition, not a duplicate roster member or direct save write. Automated package checks can prove fields and references; runtime confirmation that the remaster accepts and retains the same named identity is still required. |
| Map 77 geometry | The authorized local extraction contains `fftpack/map/map_map077_9.bin`. Mod Studio `map_classic.read_gns` + `read_mesh` resolves the default map-77 terrain to that mesh and reports an 11×11 grid. The decoded walkable/cursor-valid tile set includes all coordinates in the current formation (x 5–8, y 2–4) and deployment area (x 0–2, y 3–5), except `(9,1)` which is not used. | Map 77 is geometrically valid for the currently authored positions and deploy tiles. This validates the grid/tiles only, not the in-game choice of terrain or deployment presentation. The user's explicit map-77 requirement supersedes the earlier map-91 preference in this side quest. |
| Custom job team palettes | Mod Studio `mod_studio/job_looks.py` lines 22–26 and `shown_colors`/`palettes` lines 283–309 document the first custom `Look.Colors` entry as the player's team; missing slots fall back to the job's `Like` look. `FIRST_TEAM` is 8 (line 122), and the guide maps palette/team 08 to player, 09–12 to battle teams. | The user clarified that Milleuda is already a Death Knight at the start of the side quest, so her enemy Red and recruited Blue appearances should both be dark gray. The Death Knight must supply custom colors to all five team slots; keep her Red in battle and do not change either vanilla encounter. |
| Original Knight palette derivation | Read-only parsing of the authorized local extraction's `fftpack/unit/battle_knight_w_spr.bin`, using Mod Studio `UnitSprites` and `job_looks.generic_sprite(76, 1)` (sprite 101, entry `knight_w`), returns five Knight-woman team palettes. Palette indices 3–10 vary by team; indices 0–2 and 11–15 are identical across the five palettes. The raw sprite file is not copied into this repository. | The source-derived Death Knight palette changes indices 3–10 to graded dark grays and preserves indices 0–2 and 11–15. Since each array position maps to a team, emit this same palette in all five slots; verify the visual result in game. |
| Generic enemy appearance | ENTD byte 23 selects a palette index; the generic units retain their existing generic jobs. No inspected Framework mechanism lets the quest define new palette colors for those vanilla jobs without changing global job look data or their job. The user accepts their existing Red appearance. | Keep the six soldiers on the Red team and leave their current palette behavior unchanged. Do not change global job looks, jobs, or factions. |
| Battle-opening dialogue | `mod_studio/quest_edits.py` lines 778–799 documents the sample order: initialize camera (`0x19`, one frame) → wait camera task (`0xE5`, task 4) → stand all units (`0x11`, `EVERY_UNIT`, `STAND`) → wait 30 frames (`0x4D`) → wait 50 frames (`0xF1`) → for each line focus the speaker (`0x1F`), move camera (`0x19`, 32 frames), wait camera task (`0xE5`, task 4), show battle speech (`0x10`, box `0x70`), wait message task (`0xE5`) → wait 16 frames → objective box → march all units (`0x80`) → end. | This complete source-supported sequence is more comprehensive than the prior camera-only patch. Apply through tests, but keep “black backdrop fixed” as runtime-unverified until tested in game. |
| Vanilla identity boundary | The new quest uses its own ENTD and job definition. No requirement authorizes modifying the vanilla “Releasing Miluda” or other story encounter records. | Limit the Death Knight/team-palette change to the new side quest. Leave both original Milleuda Knight encounters, their faction colors, and global identity mappings unchanged. |
| Portrait | The user explicitly deferred portrait recoloring. | Do not change or bundle portrait content in this test. |

### Follow-up implementation status

- Confirmed from source: map 77 tile validity for currently authored coordinates;
  random character level and prerequisite job level are separate ENTD fields;
  custom job palette slot ordering; and the full sample battle-start sequence.
- Source-supported candidate, runtime unverified: use a scene-local unit
  definition at job level 1 after the battle unit at level 4 is not recruited.
- Corrected after runtime screenshot: Milleuda's `UnitName` is 75, distinct
  from `UnitId` 131; the adapter now encodes this field explicitly.
- Corrected after checking installed `Numbers.json`: the current follow-up
  ModConfig ID maps to custom Death Knight job 174, not 159. Regenerate and
  retest any package after changing this allocation.
- User's runtime report after v3: after battle, the scene could be revisited
  and the wrong-looking recruit joined; manually changing that recruit to
  Death Knight made Milleuda's appearance show. This is consistent with the
  v3 `MainJob=159` versus installed allocation 174 mismatch, but is not a
  controlled test of v4. V4 now serializes job 174 and is awaiting that
  runtime confirmation.
- Resolved by scope decision: generic enemies may retain their existing Red
  appearance; no palette workaround is required.
- Generated test artifact: `artifacts/fft-storyrecruits-milleuda-followup-test-v4.zip`
  has 11 entries and SHA-256
  `510C98B9583B7F616C4761B45ADBB24C167E00E1802753C512AD84720E76BA0B`.
  Package validation reported zero structural issues. No in-game behavior is
  claimed from this artifact or the automated tests.
- User runtime report for v4: the battle unit now displays as Death Knight
  Lv. 4, but still uses the old palette. V4 supplied only a custom player-team
  palette, so the Red enemy fell back to `Like: 76`. The accepted requirement
  is dark gray for both Red battle and Blue recruited teams; the new candidate
  defines five identical dark-gray palettes. The two Chapter 1 encounters
  remain outside this custom job definition.
- User runtime report for v5: the post-battle dialogue made Milleuda and
  defeated enemies stand, and recruitment only started after leaving and
  revisiting the map. The shipped won script used `UnitAnim` with target 0
  (every unit), and the quest manifest put recruitment in a separate map
  `Starts` entry. The updated candidate targets only Milleuda (unit 131),
  waits for her to rise, then kneels her for the dialogue, and links
  `MilleudaWon.NextEvent` directly to `MilleudaRecruitmentScene`. The user
  approved the kneeling pose. In-game confirmation remains required.
- Follow-up runtime clarified recruitment still did not occur at victory.
  Source tracing found the prior candidate put `NextEvent` at the top level of
  the event object, while Mod Studio reads it only inside `Setup`; v7 now
  serializes `Setup.NextEvent` and retains only the initial battle map start.
- User also confirmed soldiers still appeared Lv. 1 and had no usable skills.
  The candidate now fixes their character level at 6 and sets byte 8 to
  `MainJob - 74`, matching Mod Studio's generic-unit construction. Career
  level remains 6 and secondary command remains randomized. Verify in game.
- Generated test artifact: `artifacts/fft-storyrecruits-milleuda-followup-test-v6.zip`
  contains 11 entries and SHA-256
  `CC40E446D6698F041E67ECA3CE82DA4E61DCE207A11BA04C730D0E7D99D52F14`.
  Package preflight reported zero structural issues, and the copy in the
  user's tests folder has the same hash. No in-game result is claimed yet.
- Generated test artifact: `artifacts/fft-storyrecruits-milleuda-followup-test-v7.zip`
  contains 11 entries and SHA-256
  `63EAC15729662190FB64DB3DB06572F06CE23FCC30E1D79CB1028FAAC6A20FF7`.
  Archive inspection confirmed `MilleudaWon.Setup.NextEvent` targets
  `MilleudaRecruitmentScene`, there is only one map start (the initial battle),
  and all six soldier ENTD rows encode character level 6, career job
  `MainJob - 74`, career level 6, and randomized secondary-command state.
  The copy in the user's tests folder has the same hash. These are structural
  checks, not in-game confirmation.
- Still requires in-game verification: dialogue backdrop, palette rendering,
  deployment behavior, enemy ability behavior, recruitment result, and Retry.
