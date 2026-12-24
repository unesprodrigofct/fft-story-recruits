# Wiegraf Playable Quest and Recruitment Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Complete the Wiegraf rumor quest through native post-victory party joining and verify the package before considering a merge.

**Architecture:** Add the researched ENTD `JoinAfterEvent` bit at the Mod Studio adapter boundary, then reuse it in the existing Wiegraf formation and quest package. Keep victory/recruitment state rules in Core and avoid direct roster writes or custom retry logic.

**Tech Stack:** C#/.NET 9, xUnit, Mod Studio side-quest JSON, ENTD.

**Spec:** `docs/superpowers/specs/2026-12-21-wiegraf-playable-recruitment-design.md`

## Global Constraints

- Wiegraf is a blue-team, uncontrolled guest and must survive the battle.
- The battle is a playable 3-versus-4 encounter: Ramza, recruited Milleuda,
  and guest Wiegraf against four Archaeodaemons. The Wiegraf quest gate requires
  Milleuda to be recruited.
- Ramza and Milleuda load/save their roster state. Wiegraf is an uncontrolled
  White Knight guest at job level 4 with his class skills available and
  Chapter 1 sprite set 32. His temporary guest job progression resets when he
  joins.
- The formation spreads four demons, faces both teams toward one another, and
  places Wiegraf nearer to the demons. Add dialogue before and after the fight.
- Reported runtime bugs: the encounter entered as story instead of battle, and
  defeating Wiegraf froze without Game Over. Both require in-game verification.
- A loss uses the game's normal retry behavior; do not author a custom retry loop.
- Recruitment uses the game's native New Party Member flow; do not write persistent roster state directly.
- Keep Framework-owned quest/event/flag IDs out of authored hard-coded values.
- Do not copy extracted game data or third-party scripts/assets into the repository or package.
- Do not deploy to or modify the installed game without the user's explicit authorization.
- Build/test evidence is separate from in-game validation.

## Review Focus

- The Join After Event bit could corrupt adjacent ENTD flags — test that only byte 1 bit `0x10` changes.
- The join bit could be placed on the wrong battle unit — test Wiegraf slot 3 is marked and all other slots are not.
- The winner/loss references could stop normal battle completion or retry — preflight and package-test both declared events and the protected slot.
- A declined or full-party join could be recorded as recruitment — preserve Core's success-only transition tests and avoid a speculative runtime signal.
- A package test could be mistaken for game verification — keep local package checks and in-game results reported separately.

---

### Task 1: Encode Join After Event in ENTD

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/EntdUnitDefinition.cs`
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/EntdUnitEncoder.cs`
- Modify: `tests/FftStoryRecruits.Adapters.Tests/EntdUnitEncoderTests.cs`

**Interfaces:**
- Consumes: `EntdUnitDefinition` and `EntdUnitEncoder.CreateUnit`.
- Produces: a `JoinAfterEvent` definition property encoded at byte 1 mask `0x10`; all other flags and bytes remain unchanged.

- [x] Add `EncodesJoinAfterEventFlagWithoutChangingOtherByteOneFlags`, checking both true and false values and all neighboring byte-1 flags.
- [x] Run the focused test and confirm it fails because the property/encoding is absent.
- [x] Add the boolean property and encode only byte 1 bit `0x10`.
- [x] Run the focused adapter tests and confirm they pass.

### Task 2: Mark Wiegraf as the joining unit

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/WiegrafQuestBattleFormation.cs`
- Modify: `tests/FftStoryRecruits.Adapters.Tests/WiegrafQuestBattleFormationTests.cs`

**Interfaces:**
- Consumes: Task 1's `EntdUnitDefinition.JoinAfterEvent`.
- Produces: Wiegraf's slot 3 marked Join After Event; Ramza, Milleuda, and all four enemies unmarked.

- [x] Add `MarksOnlyProtectedWiegrafAsJoiningAfterEvent`, asserting byte 1 bit `0x10` only on slot 3 and preserving Wiegraf's blue/no-Control bits.
- [x] Run the focused test and confirm it fails before changing the formation.
- [x] Set Join After Event only on Wiegraf's unit definition.
- [x] Run the focused formation tests and confirm they pass.

### Task 3: Verify the full native quest package

**Files:**
- Modify: `tests/FftStoryRecruits.Application.Tests/WiegrafRescueQuestPackageTests.cs`

**Interfaces:**
- Consumes: the Task 2 formation and existing `WiegrafRescueQuestPackage.Create()` / package validator.
- Produces: a validated rumor-to-battle package whose battle protects Wiegraf slot 3, uses the existing win/loss event links, and marks Wiegraf to join through native game behavior.

- [x] Extend `CreatesRumorGatedEntryPackageWithFrameworkOwnedIds` to assert the Wiegraf join bit, all-enemy victory default, protected slot 3, declared victory/loss events, and no custom retry or direct roster-writing configuration.
- [x] Run the focused integration test to verify the package composes the proven formation flags and declared outcome events.
- [x] Change only what the focused integration test shows is missing; retain the standard `Lost` event and Framework retry behavior.
- [x] Run the focused package integration test and confirm it passes.

### Task 4: Document the runtime boundary

**Files:**
- Modify: `CHANGELOG.md`
- Modify: `docs/superpowers/plans/2026-12-21-wiegraf-playable-recruitment-plan.md`

- [x] Update the unreleased entry to distinguish tested native join configuration from in-game recruitment verification.
- [x] Record that runtime validation requires a separate authorization before touching the installed game.

### Task 5: Verify the branch

- [x] Run `dotnet test FftStoryRecruits.sln --no-restore --verbosity minimal -m:1`.
- [x] Run `dotnet build FftStoryRecruits.sln --no-restore --verbosity minimal -m:1`.
- [x] Run `git diff --check`.
- [x] Prepare a local package/test checklist; do not deploy to the installed game without explicit authorization.

### In-game checklist (not yet run)

- At the post-Belias point and only after Milleuda has been recruited, check the Wiegraf rumor appears in a tavern; read it and verify the Riovanes Castle marker.
- Select the marker and verify the map-7 formation, the standard battle prompt, Ramza/Milleuda control, and Wiegraf as an allied guest.
- Defeat all four Archaeodaemons while Wiegraf survives; verify the native New Party Member screen offers Wiegraf.
- Accept the join and verify Wiegraf is in the party after the scene and remains recruited after a save/reload.
- With a full party, verify the game's native replacement/decline choices and that declining does not add Wiegraf.
- Lose by having Wiegraf defeated; verify the game does not freeze, uses the normal loss/retry flow, and does not mark the quest won or recruit him.

Run this checklist only after the user explicitly authorizes a controlled test against the installed game.

## Validation Boundary

Passing tests and build checks prove that the generated formation and quest package consistently describe the native battle/recruitment flow. They do not prove that the Framework loads the package, the game's retry/recruitment screens run as expected, or Wiegraf is saved as a party member. Keep those as separate in-game validation results.
