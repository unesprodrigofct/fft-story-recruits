# Milleuda Death Knight Recruitment Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Keep Milleuda as her original Knight in both main-story battles, then add a separate Chapter 2 side quest where she becomes a black Death Knight and is recruited as a Death Knight after battle.

**Architecture:** Keep campaign availability and battle objectives in the game-independent Core, compose the optional Mod Studio package in Application/Adapters, and keep ENTD, palette, event-script, and roster-flow details at the adapter boundary. Research exact game mappings and supported native behavior before encoding any ID or writing any event bytes.

**Tech Stack:** C#/.NET 9, xUnit, Mod Studio side-quest JSON and ENTD.

**Spec:** `docs/superpowers/specs/2026-12-21-milleuda-death-knight-recruitment-design.md`

## Global Constraints

- The exact Zodiac Stone and resurrection mechanism are unspecified; do not invent them.
- Milleuda remains in her original Knight form in both existing main-story battles.
- In the new side quest, dialogue shows Milleuda becoming a new Death Knight job before the battle; she is recruited as Death Knight after victory. This job is distinct from the original Knight and existing Fell Knight jobs.
- The new Death Knight job copies the skills of the existing Fell Knight job.
- In the recruitment battle, Milleuda is Death Knight job level 4 or higher and has skills learned. On recruitment, she becomes job level 1 and the battle's learned-skill progression resets; she remains Death Knight.
- The reset is intentional so the recruited character does not retain boss-battle progression and join overpowered.
- The recruitment battle has 3 Knights, 2 Black Mages, and 1 Thief in black uniforms; defeating Milleuda, not every soldier, wins.
- The Milleuda rumor unlocks when the story reaches the Balias Swale (Bariaus Valley) battle. Activating the rumor activates the side quest and displays Lenalian Plateau (Lenalia Plateau) on the map with the normal blue side-quest arrow.
- The recruitment side quest is intended for the middle of Chapter 2; exact progress and expiry values are not yet verified.
- Do not create duplicate roster members. The requested reset to Death Knight job level 1 is intentional so Milleuda does not join overpowered.
- Do not copy game files or third-party assets into this repository.
- Keep unverified game mappings explicit; never invent IDs, offsets, event bytes, or assets.
- Do not automatically deploy or modify the installed game; the user will perform runtime validation.
- Keep unit-test/build evidence separate from in-game verification.

## Review Focus

- Battle victory with soldiers still alive must be based on Milleuda's defeat, not the default all-enemies condition; pin this to the Core objective and package tests.
- Keep the rumor-unlock trigger at the Balias Swale battle separate from the side-quest availability window in the middle of Chapter 2; pin sourced boundaries to tests once mapped.
- Re-entry or an existing roster Milleuda must not create a duplicate or reset state; pin supported behavior to application/package tests and report any unverified native behavior.
- Black battle and dialogue visuals must be consistent without bundling unapproved extracted assets; pin the selected representation and provenance to adapter/package tests and notices.
- The Wiegraf quest must require recruited Milleuda, reuse her black Death Knight identity, and face both sides toward one another; pin the gate and ENTD fields to package/formation tests.

---

### Task 1: Verify the game-facing Milleuda mappings

**Files:**
- Create: `docs/research/milleuda-recruitment-technical.md`
- Read-only reference: Mod Studio side-quest source and the installed ecosystem's documented job, sprite, palette, portrait, identity, and party-change behavior.

**Interfaces:**
- Consumes: The approved design and existing Mod Studio/ENTD adapter boundaries.
- Produces: A sourced mapping table for the Balias Swale rumor-unlock trigger, middle-Chapter-2 availability/window, Lenalian Plateau map marker and event, new Death Knight job and copied Fell Knight skill set, Milleuda battle identity, black sprite and portrait representation, six soldier jobs/uniforms, boss-only victory, Death Knight job level 4+ and learned battle skills, job-level-1 recruitment reset, and post-battle recruitment/persistence.

- [ ] **Step 1: Research each mapping and native behavior.** Record source and confidence separately for every value. Do not copy reference assets or source files.
- [ ] **Step 2: Decide whether the current adapter and Framework can express each requirement.** Mark unsupported or uncertain behavior explicitly; do not replace a missing capability with guessed IDs or direct roster writes.
- [ ] **Step 3: Review the design against the evidence.** Update the spec only where evidence requires a change; if a core requirement is unsupported, stop that implementation path and report the blocker before coding it.

### Task 2: Model the rumor trigger, Chapter 2 availability, and boss-defeat objective

**Files:**
- Modify: `src/core/FftStoryRecruits.Core/Domain/CampaignRecruitmentGate.cs` only after the sourced middle-Chapter-2 window is established; do not model rumor unlock and recruitment availability as the same gate.
- Modify: `src/core/FftStoryRecruits.Core/Domain/RecruitmentBattlePlan.cs`
- Create: `src/core/FftStoryRecruits.Core/Domain/RecruitmentVictoryCondition.cs`
- Create: `src/core/FftStoryRecruits.Core/Domain/MilleudaRecruitmentBattle.cs`
- Create or modify: focused Core tests for the campaign gate and recruitment battle plan.

**Interfaces:**
- Consumes: The Balias Swale rumor-unlock milestone, the separately researched middle-Chapter-2 availability window, `CampaignStoryState`, and `RecruitmentBattlePlan`.
- Produces: Separate representations for the rumor-unlock trigger and the recruitment availability window, plus `RecruitmentVictoryCondition.DefeatEnemyCount(int Count)` and `RecruitmentVictoryCondition.DefeatCharacter(StoryCharacter Character)`. `RecruitmentBattlePlan` carries one condition; Wiegraf uses `DefeatEnemyCount(4)`, while `MilleudaRecruitmentBattle.Create()` uses `DefeatCharacter(StoryCharacter.Milleuda)`.

- [ ] **Step 1: Add `MilleudaRecruitmentBattleTests.RequiresDefeatingMilleudaWhileAllowingTheSixSoldiersToRemain`, asserting `DefeatCharacter(Milleuda)`.**
- [ ] **Step 2: Run the focused test and confirm it fails because no typed boss-defeat condition or Milleuda battle plan exists.**
- [ ] **Step 3: Add `RecruitmentVictoryCondition`, change `RecruitmentBattlePlan` to carry it, and define `MilleudaRecruitmentBattle.Create()`.**
- [ ] **Step 4: Update `WiegrafRecruitmentBattleTests` to assert `DefeatEnemyCount(4)` and its existing protected guest.**
- [ ] **Step 5: Run focused Core tests for both victory objectives and the distinct rumor/window rules. Do not encode a guessed middle-Chapter-2 boundary.**

### Task 3: Encode the researched Milleuda and soldier formation

**Files:**
- Create: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentBattleFormation.cs`
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/EntdUnitDefinition.cs` or the narrow adapter representation only if Task 1 proves a needed authored field is missing.
- Modify: focused adapter formation tests.

**Interfaces:**
- Consumes: Task 1's verified new Death Knight job, sprite, palette, identity, and copied Fell Knight skill mappings.
- Produces: An ENTD formation with Milleuda as a black Death Knight boss and exactly 3 Knights, 2 Black Mages, and 1 Thief in black uniforms. No unverified palette may be described as a proven black recolor.

- [ ] **Step 1: Write a formation test that asserts the researched Milleuda sprite/job/palette and exact six-soldier composition.**
- [ ] **Step 2: Run the focused adapter test and confirm it fails because no Milleuda recruitment formation exists.**
- [ ] **Step 3: Encode the researched unit definitions in the Mod Studio adapter.** Keep any unavailable black recolor or portrait representation outside the package until a supported, provenance-safe method is established.
- [ ] **Step 4: Test slot count, unique IDs, class/team/appearance fields, and that no unoccupied ENTD slot receives data.**
- [ ] **Step 5: Run focused adapter tests and verify they pass.**

### Task 4: Build the optional Chapter 2 quest package

**Files:**
- Create: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Modify: `src/application/FftStoryRecruits.Application/Packaging/ModStudioQuestPackageValidator.cs` only for a demonstrated missing validation rule.
- Create: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`
- Modify: `tests/FftStoryRecruits.Application.Tests/ModStudioQuestPackageValidatorTests.cs` only if Task 1 exposes a required manifest rule not covered today.

**Interfaces:**
- Consumes: Task 2's campaign/boss objective and Task 3's researched ENTD formation.
- Produces: A Mod Studio-compatible optional event whose rumor unlocks when the story reaches the Balias Swale (Bariaus Valley) battle. Activating the rumor starts the side quest and marks Lenalian Plateau (Lenalia Plateau) on the map with the normal blue side-quest arrow; the player travels there to start the battle. The event must fit the middle of Chapter 2, subject to sourced progress boundaries, and link the Milleuda-boss battle to post-battle recruitment.

- [ ] **Step 1: Write package tests for rumor unlock at the Balias Swale battle, rumor activation and Lenalian Plateau map destination/blue side-quest marker, the middle-Chapter-2 window, battle/formation reference, boss victory outcome, and post-battle recruitment event.**
- [ ] **Step 2: Run the focused package tests and confirm they fail because the Milleuda package is absent.**
- [ ] **Step 3: Implement the package using only the fields and event behavior verified in Task 1, including the new Death Knight job, copied Fell Knight skills, job level 4+ with learned skills in battle, and job level 1 with reset skill progression on recruitment.**
- [ ] **Step 4: Validate references, safe package paths, battle bytes, and scripts with the existing package validator.**
- [ ] **Step 5: Run the focused Application tests and confirm they pass.**

### Lore and dialogue follow-up

- [x] Have the lore-focused agent draft separate Milleuda and Wiegraf rumor and
  dialogue text.
- [x] User approved the text recorded in the two design specs.
- [x] Integrate the approved rumor and dialogue into the Milleuda and Wiegraf
  word assets/event scripts; no custom transformation animation is required.
- [x] Keep the resurrection mechanism and Zodiac Stone unnamed in the approved
  dialogue.

### Task 5: Preserve recruitment identity and connect the Wiegraf rescue

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/WiegrafQuestBattleFormation.cs`
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/WiegrafRescueQuestPackage.cs`
- Modify: `src/core/FftStoryRecruits.Core/Domain/WiegrafRecruitmentBattle.cs` only if a domain rule is missing.
- Modify: `tests/FftStoryRecruits.Adapters.Tests/WiegrafQuestBattleFormationTests.cs`
- Modify: `tests/FftStoryRecruits.Application.Tests/WiegrafRescueQuestPackageTests.cs`

**Interfaces:**
- Consumes: Task 1's verified Wiegraf Chapter 1 sprite and documented ENTD LoadFormation/SaveFormation/JoinAfterEvent behavior; Task 3's recruited Milleuda Death Knight identity and researched appearance.
- Produces: A Wiegraf rescue gated on recruited Milleuda and launched as a playable 3-versus-4 battle, not a story-only event. Ramza, Milleuda, and guest Wiegraf face four demons; use Wiegraf's Chapter 1 sprite, distinct valid enemy tiles, inward facings, and a closer Wiegraf placement. Preserve Milleuda's recruited identity/state and Wiegraf's protected-guest/native join behavior.

- [ ] **Step 1: Add failing package and formation tests for the Milleuda prerequisite, playable battle event type, 3-versus-4 composition, transformed identity, Wiegraf Chapter 1 sprite, distinct valid enemy positions, inward facings, Wiegraf's closer placement, and entry/exit dialogue.**
- [ ] **Step 2: Run the focused tests and confirm they fail on the current package/formation.**
- [ ] **Step 3: Implement only values verified by Task 1; preserve the existing Wiegraf protected-guest and native join behavior.**
- [ ] **Step 4: Run focused adapter and package tests and confirm they pass.**

### Task 6: Verify package integrity and hand off runtime validation

**Files:**
- Modify: `CHANGELOG.md`
- Modify: `docs/superpowers/specs/2026-12-21-milleuda-death-knight-recruitment-design.md` with evidence boundaries or resolved mappings, not invented release/version claims.

- [ ] **Step 1: Run `dotnet test FftStoryRecruits.sln --no-restore --verbosity minimal -m:1`.**
- [ ] **Step 2: Run `dotnet build FftStoryRecruits.sln --no-restore --verbosity minimal -m:1`.**
- [ ] **Step 3: Run `git diff --check` and review architecture boundaries and provenance notices.**
- [ ] **Step 4: Prepare, but do not deploy, the package for the user's runtime checklist.** Record the exact artifact path and distinguish automated results from unrun in-game checks.

## Runtime checklist for the user

- Verify both original main-story Milleuda battles still show her original Knight form.
- Verify the rumor unlocks when the story reaches Balias Swale (Bariaus Valley); activating it marks Lenalian Plateau (Lenalia Plateau) with the normal blue side-quest arrow.
- Verify the side-quest battle occurs in the intended middle-Chapter-2 window, not automatically at the Balias Swale battle.
- Verify pre-battle dialogue shows Milleuda becoming a black Death Knight; during battle verify Death Knight job level 4+ and learned skills. Soldiers wear black while retaining the 3 Knight / 2 Black Mage / 1 Thief jobs.
- Defeat Milleuda while leaving soldiers alive; verify the post-battle scene recruits her as Death Knight at job level 1 with learned-skill progression reset.
- Repeat/reload where safe; verify no duplicate Milleuda and the intended post-recruitment state.
- Verify the later Wiegraf rescue requires recruited Milleuda and starts a playable 3-versus-4 battle: Ramza, Milleuda, and Wiegraf against four demons. Verify Wiegraf's normal Chapter 1 appearance, the spread formation, facing, and closer placement.
