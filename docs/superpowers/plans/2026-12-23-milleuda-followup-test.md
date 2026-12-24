# Milleuda Follow-up Integrated Test Plan

> Historical plan. Current post-battle flow and the latest fixed soldier
> character-level requirement are covered by
> `2026-12-24-milleuda-postbattle-flow.md`.

> **For agentic workers:** REQUIRED SUB-SKILL: Use `superpowers:executing-plans` or `superpowers:subagent-driven-development` to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Correct the Milleuda side-quest test package so its battle uses Lenalian Plateau, enemy units have the requested level/abilities, recruitment resets her job level, class/team palettes behave as requested, equipment matches Knight/Holy Knight, and dialogue is presented through the documented battle lifecycle.

**Architecture:** Keep changes in the existing Mod Studio quest package, ENTD adapter, and custom Death Knight job definition. Verify unresolved game/framework behavior from read-only sources before encoding it; use tests to pin every supported field and event sequence. Portrait recoloring is deferred.

**Tech Stack:** C#/.NET 9, xUnit, Mod Studio side-quest JSON, ENTD, PowerShell ZIP verification.

**Spec:** `docs/superpowers/specs/2026-12-23-milleuda-followup-test-design.md`

## Global Constraints

- Do not change the Death Knight skillset; the user confirmed it is correct.
- Do not change faction allegiance to achieve a palette.
- Do not change Milleuda's job between battle and recruitment. Use the documented per-team palettes to keep her normal as a Red enemy and gray as a Blue party member.
- Do not modify Milleuda's Knight identity, appearance, palette, or faction in the two vanilla story encounters before this recruitment event.
- Do not recolor or bundle a portrait in this test.
- Do not copy game or third-party assets into the repository.
- Do not install the ZIP, modify saves, or claim runtime fixes from tests.
- Preserve the temporary 0–65535 story-progress gate only in the integrated test ZIP; source/test intended window remains 740–790.

## Review Focus

- Job level and random character level are separate fields; cover their exact ENTD offsets for all authored enemy rows.
- Recruitment must reset Milleuda from battle job level 4 to party job level 1 without changing the vanilla story character.
- Blue/Red palette selection must not change team allegiance or affect the two vanilla Milleuda encounters.
- Map 77 must be used with positions and deploy tiles valid on that map; map 91 is Brigands' Den.
- Dialogue script startup and battle-rendered backdrop need source-level sequence checks and separate in-game verification.

---

### Task 1: Resolve source-level blockers before editing behavior

**Files:**
- Read-only reference: Mod Studio Framework source and installed data.
- Update: `docs/research/milleuda-recruitment-technical.md`
- Test: none (research-only gate)

**Interfaces:**
- Consumes: the requirements in the spec and current adapters.
- Produces: evidence for recruitment reset, generic enemy palette, map-77 tiles, palette slot order, and the exact Framework opening sequence.

- [x] Trace the native side-quest join flow. Framework `helper/README.md` lines 3827–3842 confirms the joining unit's job progress is kept; no separate supported career reset was found in the inspected quest/event API. Recorded as a blocker in `docs/research/milleuda-recruitment-technical.md`; do not invent a reset.
- [x] Inspect map 77 geometry from the authorized local reference. The terrain is 11×11; all current formation and deployment coordinates are walkable/cursor-valid. Evidence and source paths are recorded in the research note.
- [x] Verify custom `Look.Colors` ordering and original Knight palette: index 0 is the player palette; missing team slots fall back to `Like`; Knight woman palette indices 3–10 vary by team while indices 0–2 and 11–15 remain constant. Whether every varied index is apparel still needs in-game confirmation.
- [x] Check the generic-unit palette mechanism. ENTD selects a palette slot, but no inspected mechanism supplies custom colors to vanilla generic jobs without modifying their look or changing jobs; leave enemy colors unchanged unless new source evidence appears.
- [x] Read the sample battle-opening sequence and exact order/operands from `quest_edits.py`; recorded in the research note.
- [x] Record unresolved runtime and source blockers separately in the research note.

### Task 2: Correct the battle map and soldier formation

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentBattleFormation.cs`
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/EntdUnitDefinition.cs`
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/EntdUnitEncoder.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`
- Test: `tests/FftStoryRecruits.Adapters.Tests/MilleudaRecruitmentBattleFormationTests.cs`

**Interfaces:**
- Consumes: Task 1's verified map-77 geometry and supported ENTD fields.
- Produces: map 77 setup, valid unit/deploy coordinates, six soldiers at job level 6, random character levels preserved, and Framework-supported randomized generic command/ability state.

- [x] Write failing package/formation tests asserting map 77, six Red soldiers at job level 6 (ENTD byte 9), random character level (byte 3), and secondary command sentinel `0xFE` (byte 11). Current formation coordinates and deployment were checked against decoded map-77 tiles.
- [x] Run the focused tests and observe expected red failures: map 91 instead of 77 and soldier career level 0 instead of 6.
- [x] Implement map 77 and the soldiers' career/random-command fields, including a distinct secondary-command encoder field; preserve Milleuda's Red allegiance and custom Death Knight skillset.
- [x] Run full solution suite: `dotnet test FftStoryRecruits.sln --no-restore` passed 119/119 tests.

### Task 3: Implement Knight/Holy Knight equipment and team-specific Death Knight colors

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/DeathKnightJobConfiguration.cs`
- Test: `tests/FftStoryRecruits.Adapters.Tests/DeathKnightJobConfigurationTests.cs`
- Update: `docs/research/milleuda-recruitment-technical.md`

**Interfaces:**
- Consumes: Task 1's verified palette indices and generic Knight/Holy Knight equipment records.
- Produces: unchanged skillset; Knight/Holy Knight weapon and armor flags including KnightSword, Sword, and existing FellSword; the source-derived dark-gray palette in all five team slots, preserving original hair/skin entries and all other original colors.

- [x] Add a failing equipment test asserting Knight/Holy Knight categories, KnightSword, FellSword, and unchanged skillset actions.
- [x] Observe the expected red failure: the current Fell Knight record omitted KnightSword.
- [x] Implement the KnightSword equipment bit while preserving the existing Fell Sword skillset.
- [x] Add a failing palette test requiring five identical dark-gray team palettes and preserved original non-team-varying values.
- [x] Observe the expected red failure: the job defined only one custom player palette.
- [x] Implement the source-derived palette candidate in all five team slots; visual confirmation remains pending.
- [x] Re-run full solution suite after the palette change: `dotnet test FftStoryRecruits.sln --no-restore` passed 120/120 tests.

### Task 4: Make the recruited Milleuda reset to job level 1

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Add: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentPartyFormation.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`
- Update: `docs/research/milleuda-recruitment-technical.md`

**Interfaces:**
- Consumes: Task 1's supported side-quest scene-unit join flow.
- Produces: a level-4 enemy battle row that does not join, followed after victory by a scene-local row of the same Milleuda identity (unit ID 131) at job level 1 that joins through `DisplayConditions 7`. The two vanilla encounters stay unchanged.

- [x] Add a package test asserting the battle row does not have `JoinAfterEvent`, a post-battle scene uses a separate `SceneUnits` ENTD file, and its same-ID Milleuda row has Death Knight job level 1 and `JoinAfterEvent`.
- [x] After the runtime screenshot exposed the wrong character, add regression assertions for the independently mapped ENTD `UnitName` field (Milleuda 75, not the generic 255 sentinel) in battle and recruited-scene records.
- [x] Observe both tests fail with expected value 75 and actual value 255.
- [x] Encode `UnitName` as a separate ENTD field and set it to 75 for Milleuda in both records; generic enemies keep the no-name sentinel.
- [x] Add failing tests for Framework-allocated follow-up job ID 174 and observe rejection by the previous fixed custom-ID list.
- [x] Allow the currently allocated ID 174 and update the Milleuda package test fixture to use it. The mapping is from installed `Numbers.json` for this exact ModConfig ID.
- [x] Run the focused test and observe the expected red failure against the current direct battle-unit join.
- [x] Implement the separate scene-unit recruitment using the documented side-quest flow; the same ID is reused across mutually exclusive battle/scene definitions, not duplicated in the party.
- [x] Verify the post-battle start conditions and native party-change order in the quest manifest; do not alter the vanilla story event data.
- [x] Run focused package tests and the full solution suite. Keep actual party identity and runtime recruitment validation separate.
- [ ] Confirm in game that the separate scene unit is accepted as Milleuda and joins at job level 1.

### Task 5: Correct the battle dialogue startup sequence

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`
- Update: `docs/research/milleuda-recruitment-technical.md`

**Interfaces:**
- Consumes: Task 1's complete documented Framework opening and victory sequence.
- Produces: opening and victory scripts with source-supported camera initialization/focus, standing/wait timing, and battle speech commands; no claim of runtime backdrop resolution.

- [x] Add failing tests asserting the documented opening instruction order and operands before the first line in both dialogue scripts.
- [x] Observe the expected red failure: speaker focus occurred before the required stand/wait instructions.
- [x] Implement the source-supported opening camera/stand/wait sequence without changing event links, lines, or recruitment conditions.
- [x] Focused checks pass; the full solution suite passes 120/120 tests. This is structural validation, not in-game dialogue validation.

### Task 6: Build and preflight the one integrated test ZIP

**Files:**
- Create: `artifacts/fft-storyrecruits-milleuda-followup-test-v4.zip`
- Include: `ModConfig.json` and `TEST-ONLY.md` with truthful runtime caveats.

**Interfaces:**
- Consumes: source-supported fixes from Tasks 1–5 and explicit notes for unresolved gates.
- Produces: one updated test ZIP containing map 77, the temporary progress override, the applicable job/ENTD/scripts/word files, and a truthful runtime checklist.

- [x] User accepts the six generic enemies retaining their existing Red appearance; no unsupported global palette or faction/job workaround is needed.
- [x] Run the full solution suite after the identity, rumor, and job-allocation corrections: 122/122 passed; package structural preflight reported zero issues.
- [x] Verify manifest map/deployment, ENTD job-level/command and UnitName fields, job equipment/colors, scripts, word files, and the 0–65535 test-only gate through package tests and archive preflight.
- [x] Record the existing external archive SHA-256 and inventory without modifying it; it is an older map-91 package and is not the new test artifact.
- [x] Regenerate the package with job ID 174 after the UnitName and rumor text corrections; verified MainJob 174 and UnitName 75 in both ENTD files.
- [x] Create the versioned local test ZIP under `artifacts/` and copy it into the user's tests folder as v4; preserve earlier packages and do not install/deploy the new package.
- [ ] Record the v5 11-entry inventory and SHA-256; no save is to be altered.

## Final Review

- Review the implementation against the design, especially any Task 1 blockers.
- Keep portrait recoloring explicitly deferred; do not add portrait assets or claim portrait work complete.
- Run the full suite and verify the final test ZIP checksum.
