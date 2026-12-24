# Milleuda Battle Stability Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Correct all five reported Milleuda battle issues in one integrated package change, then produce a single experimental ZIP only after source-level and package verification pass.

**Architecture:** Keep the repair in the existing Mod Studio quest package and ENTD adapter. Extend package preflight to reject malformed battle deployment/event wiring, and use sourced game/Framework evidence for mappings instead of embedding guesses. Separate automated package evidence from the user's final in-game verification.

**Tech Stack:** .NET 9, C#, xUnit, `System.Text.Json`, Mod Studio side-quest JSON and ENTD.

**Spec:** `docs/superpowers/specs/2026-12-23-milleuda-battle-stability-design.md`

## Global Constraints

- Do not create intermediate test ZIPs or ask the user to run partial tests.
- Do not invent game IDs, palette meanings, sprite mappings, or Retry semantics.
- Do not copy game files or third-party assets into this repository.
- Do not deploy into the game automatically or modify the user's save.
- Preserve existing user changes; do not reset or overwrite unrelated work.
- A package test, preflight, or log registration is not proof of in-game success.
- The user explicitly approved one integrated test ZIP while Milleuda's black appearance remains unconfirmed. Carry the documented vanilla sprite/palette candidate only with that limitation explicit; do not claim it is the requested black appearance or invent a palette/asset.

## Review Focus

- Unverified Milleuda sprite/identity or palette: tests must assert only a sourced mapping and must fail closed when no mapping is established.
- Missing/invalid player deployment squares or capacity: validator tests must reject malformed `Battle.Deploy` areas and package tests must assert the intended number of player slots; authored encounter opponents remain on the Red team.
- Battle outcome targets a missing or formation-loaded unit: formation tests must verify the protected/victory slot is authored and does not use `LoadFormation`.
- Start dialogue or quest start points to the wrong event: package tests must assert the direct battle start and the battle's `Start` event linkage.
- Retry/re-entry duplicates state or leaves unresolved flags: package tests must verify the documented repeat-state contract; runtime behavior must remain explicitly unverified until the final integrated game run.

---

### Task 1: Establish evidence for the five failure causes

**Files:**
- Read: `docs/research/milleuda-recruitment-technical.md`
- Read: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentBattleFormation.cs`
- Read: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Read-only reference: Mod Studio's `mod_studio/side_quests.py`
- Read-only reference: Mod Studio's `helper/README.md`
- Update if evidence changes: `docs/research/milleuda-recruitment-technical.md`

**Interfaces:**
- Consumes: existing runtime report and Reloaded-II log from the failed quick-test session, if still available; read-only Mod Studio source/reference data.
- Produces: a concise evidence ledger for (a) battle entry/black dialogue, (b) Milleuda identity and palette, (c) party deployment/faction and immediate defeat, (d) Retry/re-entry, and (e) `Battle.Start` transition. Each item is marked confirmed, likely, or unresolved with source.

- [x] **Step 1: Trace quest start, battle Start, setup, and event order** in the package manifest and compare them with the documented native battle-event sequence.
- [x] **Step 2: Trace each ENTD slot's unit ID, sprite set, palette, team, control, join, and formation flags**; compare against the reference's allowed unit identities and available character/battle mappings.
- [x] **Step 3: Trace the victory/loss and Retry path** from battle event fields and script flags; use the prior log only for what it actually records.
- [x] **Step 4: Record findings and remaining blockers** in the research note. Do not change runtime code in this task.
- [x] **Step 5: Gate implementation**: the normal vanilla identity mapping is sourced, but the requested black Death Knight appearance remains unsupported. The user has explicitly authorized one integrated test ZIP with this appearance limitation clearly disclosed; no intermediate ZIPs or unsupported visual claims.

### Task 2: Add package regression coverage and deploy validation

**Files:**
- Modify: `src/application/FftStoryRecruits.Application/Packaging/ModStudioQuestPackageValidator.cs`
- Modify if needed: `src/application/FftStoryRecruits.Application/Packaging/QuestPackageIssueCode.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/ModStudioQuestPackageValidatorTests.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`

**Interfaces:**
- Consumes: the existing `ModStudioQuestPackageValidator.Validate(string, IReadOnlyDictionary<string, byte[]>, IReadOnlyDictionary<string, byte[]>?)`.
- Produces: validator behavior for documented `Battle.Deploy` arrays: each area has 1–25 unique `[x,y]` squares in a 5-by-5-or-smaller formation footprint, `Units` is 1 through 5 and no greater than its square count, and `Facing` is one of `South`, `West`, `North`, or `East`. Map-specific tile bounds are established from the sourced target map data, not guessed by a generic validator.

- [x] **Step 1: Write failing validator tests** for valid deployment, missing/empty area fields, duplicate/invalid squares, invalid unit capacity, and invalid facing.
- [x] **Step 2: Run the focused validator tests** with `dotnet test tests/FftStoryRecruits.Application.Tests/FftStoryRecruits.Application.Tests.csproj --no-restore --filter FullyQualifiedName~ModStudioQuestPackageValidatorTests`; verify the new cases fail for the expected missing validation.
- [x] **Step 3: Implement only the documented deployment checks** in `ModStudioQuestPackageValidator` and add an issue code only if existing codes cannot accurately represent an invalid deployment.
- [x] **Step 4: Run the focused validator tests** and require all new and existing cases to pass.

### Task 3: Correct battle teams, deployment, and outcome slots

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentBattleFormation.cs`
- Test: `tests/FftStoryRecruits.Adapters.Tests/MilleudaRecruitmentBattleFormationTests.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`

**Interfaces:**
- Consumes: deployment coordinates/facing validated against the intended map, and findings from Task 1.
- Produces: a battle manifest with the player's party supplied through native `Battle.Deploy`; authored enemy units remain separate from the player party; battle outcome references a present, authored unit slot with `LoadFormation` off.

- [x] **Step 1: Add failing Milleuda package assertions** for a direct battle start, `Battle.Start` dialogue, sourced deploy areas, and no scene-only `NextEvent` chain; also add formation assertions decoding occupied ENTD slot team/control/formation flags and confirming that the named outcome slot exists and is not `LoadFormation`.
- [x] **Step 2: Run `dotnet test tests/FftStoryRecruits.Adapters.Tests/FftStoryRecruits.Adapters.Tests.csproj --no-restore --filter FullyQualifiedName~MilleudaRecruitmentBattleFormationTests`** and verify the authored opponent slots and named outcome slot are present and not `LoadFormation`; the package-level deploy test from Step 1 must catch the current missing-player-deployment behavior.
- [x] **Step 3: Keep authored encounter opponents on the Red team and do not add player-controlled ENTD placeholders; change other formation fields only when Task 1 evidence supports them.**
- [x] **Step 4: Add the researched, map-valid `Battle.Deploy` areas** to the Milleuda battle manifest and preserve the direct battle start with dialogue in `Battle.Start`.
- [x] **Step 5: Run `dotnet test tests/FftStoryRecruits.Adapters.Tests/FftStoryRecruits.Adapters.Tests.csproj --no-restore` and `dotnet test tests/FftStoryRecruits.Application.Tests/FftStoryRecruits.Application.Tests.csproj --no-restore`**; require the formation, deploy, and outcome assertions to pass together.

### Task 4: Correct Milleuda's identity and appearance from evidence

**Files:**
- Modify only if supported by Task 1 evidence: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentBattleFormation.cs`
- Modify only if supported by Task 1 evidence: `src/adapters/FftStoryRecruits.Adapters.ModStudio/DeathKnightJobConfiguration.cs`
- Test: `tests/FftStoryRecruits.Adapters.Tests/MilleudaRecruitmentBattleFormationTests.cs`
- Test: `tests/FftStoryRecruits.Adapters.Tests/DeathKnightJobConfigurationTests.cs`
- Update if needed: `docs/research/milleuda-recruitment-technical.md`
- Update: `CHANGELOG.md`

**Interfaces:**
- Consumes: authoritative, provenance-safe identity/sprite/palette evidence recorded by Task 1.
- Produces: authored Milleuda fields that match that evidence, with tests tied to the evidence. No visual asset is copied or bundled without applicable permission.

- [ ] **Step 1: Write a failing test** for each evidenced identity/appearance field, including the expected speaker/unit identity used by the pre-battle and post-battle scripts.
- [ ] **Step 2: Run the focused adapter tests** and confirm the current candidate values fail the evidence-backed assertion.
- [ ] **Step 3: Implement the minimum field changes** supported by the source; if matching black armor needs a new asset or permission not available, stop and do not represent a generic palette as the requested appearance.
- [ ] **Step 4: Run `dotnet test tests/FftStoryRecruits.Adapters.Tests/FftStoryRecruits.Adapters.Tests.csproj --no-restore` and `dotnet test tests/FftStoryRecruits.Application.Tests/FftStoryRecruits.Application.Tests.csproj --no-restore`**; update research/changelog claims to distinguish authored data from in-game verification.

### Task 5: Resolve black dialogue and Retry/re-entry behavior

**Files:**
- Modify if evidence requires: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`
- Update: `docs/research/milleuda-recruitment-technical.md`
- Update: `CHANGELOG.md`

**Interfaces:**
- Consumes: evidence ledger from Task 1 and corrected battle contract from Tasks 2–4.
- Produces: package-level regression coverage for the actual identified black-screen and Retry causes; event/flag flow remains idempotent on a retry or a later eligible visit, according to the documented Framework behavior.

- [x] **Step 1: Write one failing regression test per confirmed package-level cause**; do not create a test that merely restates an unverified hypothesis.
- [x] **Step 2: Run the focused package tests** and verify each test fails for its identified cause.
- [x] **Step 3: Apply one minimal correction per confirmed cause** to setup/event links, scripts, or quest flags, preserving successful behavior and avoiding unrelated quest changes.
- [x] **Step 4: Run `dotnet test tests/FftStoryRecruits.Application.Tests/FftStoryRecruits.Application.Tests.csproj --no-restore`**; document any runtime-only behavior that cannot be proved automatically.
- [x] **Step 5: If the existing evidence does not establish a correction for black dialogue or Retry, stop before ZIP generation** and report exactly what evidence or user-provided asset/data is needed. The speech-box mismatch and re-entry flag contract are corrected in source; black appearance and Retry UI behavior remain unverified but are explicitly included in the user's one integrated test authorization.

### Task 6: Full validation and the single experimental ZIP

**Files:**
- Verify: `FftStoryRecruits.sln`
- Verify: generated Milleuda quest manifest, scripts, word files, job files, and ENTD bytes
- Create only after all prior tasks pass: one experimental ZIP in the user's established test-artifact location

**Interfaces:**
- Consumes: all corrected package files and passing tests from Tasks 1–5.
- Produces: one validated experimental ZIP, with an inventory and explicit runtime verification checklist for the user's one integrated game run.

- [x] **Step 1: Run the complete suite** with `dotnet test FftStoryRecruits.sln --no-restore`; require zero failed tests (Core 28/28, Application 38/38, Adapters 50/50).
- [x] **Step 2: Run package preflight** on the final generated manifest, scripts, and battle file; require no validation issues and verify every referenced file is included. C# validator passed; structural preflight resolved all script/word/battle references, verified 640-byte ENTD/job 159, and confirmed the standalone job definition.
- [x] **Step 3: Inspect the final manifest/ENTD together** for battle `Start` wiring, deployment, unit factions, outcome slot, retry state, job profile, and provenance-backed visual mapping. The manifest and ENTD satisfy the source-level checks; black appearance and Retry UI behavior remain explicitly unverified.
- [x] **Step 4: Generate exactly one experimental ZIP** only after tests and preflight pass and actual job/story-progress inputs are sourced; include the user-approved visual uncertainty in the checklist, verify contents, and do not install or deploy it. Created `artifacts/fft-storyrecruits-milleuda-integrated-test.zip`; archive contains nine files.
- [x] **Step 5: Give the user the single test ZIP and a short checklist** covering dialogue display, correct Milleuda appearance, party deployment, battle start/result, and Retry. Record the in-game result separately from automated test results. `TEST-ONLY.md` in the ZIP contains this checklist; no in-game result is claimed.
