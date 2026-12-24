# Milleuda Post-Battle Flow Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Keep defeated enemies down, show Milleuda rise and remain kneeling during the post-battle dialogue, recruit her immediately after victory, and make her six allies fixed Lv. 6 with career progress aligned to their main jobs.

**Architecture:** Keep the change in the Mod Studio quest package adapter. Encode a targeted UnitAnim sequence for Milleuda in the won script; put the won event's `NextEvent` in its native `Setup` object and link it to the recruitment scene; author the allies' level and career-job fields in their ENTD rows.

**Tech Stack:** C#/.NET 9, xUnit, Mod Studio declarative quest JSON and event-script bytes.

**Spec:** `docs/superpowers/specs/2026-12-24-milleuda-postbattle-flow-design.md`

## Global Constraints

- Do not change the original Chapter 1 Milleuda encounters.
- Do not change the battle outcome condition, enemy composition, or job data.
- Do not alter saves or deploy/install the mod.
- Use only the source-verified map-77 positions already occupied by the current formation when spreading units.
- Encode each soldier's character level as 6, career job as `MainJob - 74`, career job level as 6, and retain secondary-command sentinel `0xFE`.
- Automated validation does not replace in-game confirmation.

## Review Focus

- A `UnitAnim` target accidentally remains `EVERY_UNIT`; the won-script test must assert unit 131 is the only target.
- Milleuda is sent directly to the kneeling pose with no visible rise; assert an ordered stand, wait, and kneel sequence.
- `NextEvent` is attached to the wrong event; assert `MilleudaWon` points to `MilleudaRecruitmentScene`.
- The map `Starts` fallback remains and can replay or defer recruitment; assert only the battle start remains.
- The scene chain loses the existing join/party-capacity flow; keep and validate the existing recruitment scene setup and join-unit flag.
- A rearranged unit leaves the validated map-77 position set; assert the chosen positions are the previously verified occupied tiles.
- A soldier's character level and career progression diverge; assert byte 3 is 6, byte 8 is `MainJob - 74`, and byte 9 is 6 for all six.

---

### Task 1: Target Milleuda in the post-battle dialogue

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`

**Interfaces:**
- Consumes: existing `AddDialogueSequence` and UnitAnim byte layout.
- Produces: `milleuda-won.e` with a UnitAnim targeting unit 131 to stand, a visible wait, then a UnitAnim targeting unit 131 to kneel before the dialogue. No won-script UnitAnim targets unit 0 / every unit.

- [x] **Step 1: Write the failing test** `WonDialogueAnimatesOnlyMilleudaAndLeavesHerKneeling`
  - Decode/assert the first UnitAnim target in `milleuda-won.e` is 131 and animation is STAND (2).
  - Assert a wait follows, then a UnitAnim target 131 with KNEEL (22) before the first dialogue focus.
  - Assert no UnitAnim instruction in the won-script pre-dialogue sequence targets 0 / EVERY_UNIT.
- [x] **Step 2: Run the focused test and verify it fails** because the current script targets every unit with STAND.
- [x] **Step 3: Implement the smallest script change**: keep the existing all-unit stand sequence for the battle-opening script, but build the won-script pre-dialogue sequence for Milleuda only, with a wait between STAND and KNEEL.
- [x] **Step 4: Run the focused test and verify it passes.**

### Task 2: Chain recruitment immediately after the won scene

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`

**Interfaces:**
- Consumes: Task 1's won event and existing `MilleudaRecruitmentScene`.
- Produces: `MilleudaWon.NextEvent = MilleudaRecruitmentScene`; the recruitment scene is no longer a separate world-map `Starts` event.

- [x] **Step 1: Write the failing test** `StartsRecruitmentDirectlyAfterWonEventWithoutReturningToMap`
  - Assert the won event has `NextEvent` equal to `MilleudaRecruitmentScene`.
  - Assert `Starts` contains only the initial `MilleudaBattle` start.
  - Assert the existing recruitment scene still uses `MilleudaPartyUnits` and keeps its recruitment-resolved flag.
- [x] **Step 2: Run the focused test and verify it fails** because recruitment currently exists only as a second map start.
- [x] **Step 3: Implement the manifest change** by linking the won scene through `NextEvent` and removing the second `Starts` entry.
- [x] **Step 4: Run the focused test and verify it passes.**

### Task 3: Spread Milleuda's allies around her

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentBattleFormation.cs`
- Test: `tests/FftStoryRecruits.Adapters.Tests/MilleudaRecruitmentBattleFormationTests.cs`

**Interfaces:**
- Consumes: the currently verified map-77 positions in the formation.
- Produces: Milleuda at `(7,3)` and soldiers at `(5,2)`, `(6,2)`, `(7,2)`, `(8,2)`, `(5,4)`, `(8,3)`; all remain near her and on previously verified walkable positions. Each soldier has character level 6, career job `MainJob - 74`, career job level 6, and random secondary-command state `0xFE`.

- [x] **Step 1: Write the failing test** asserting Milleuda and all six soldier coordinates, plus character level 6 and career job mapping `MainJob - 74`.
- [x] **Step 2: Run the focused test and verify it fails** on the old compact formation.
- [x] **Step 3: Update the formation** to the spread positions and fixed level/career-job fields without changing job composition, teams, or identities.
- [x] **Step 4: Run the focused test and verify it passes.**

### Task 4: Verify and package the follow-up test ZIP

**Files:**
- Modify: `CHANGELOG.md`
- Update: `docs/research/milleuda-recruitment-technical.md`
- Create: `artifacts/fft-storyrecruits-milleuda-followup-test-v7.zip`

**Interfaces:**
- Consumes: Tasks 1–3 and the existing package builder/preflight.
- Produces: v7 ZIP with the updated script/manifest, spread formation, fixed soldier levels, preserved recruitment unit and job data, plus a recorded inventory and SHA-256.

- [x] **Step 1: Run the full test suite** with `dotnet test FftStoryRecruits.sln --no-restore`; require zero failures.
- [x] **Step 2: Regenerate the versioned ZIP** as v7; preserve prior versions and refuse to overwrite an existing v7 artifact.
- [x] **Step 3: Inspect the ZIP** for `Setup.NextEvent`, no recruitment map-start entry, targeted stand/wait/kneel script, spread formation positions, fixed soldier levels/career jobs, and all existing recruitment files.
- [x] **Step 4: Copy v7 to the user's tests folder** only because the destination did not exist; compare SHA-256 and entry count. Do not install it or alter a save.
- [x] **Step 5: Record the v7 hash and distinguish structural/test validation from in-game confirmation** in the research notes and changelog.
