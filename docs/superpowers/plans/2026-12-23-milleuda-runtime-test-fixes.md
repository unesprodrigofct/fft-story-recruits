# Milleuda Runtime Test Fixes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Correct the runtime defects found in the integrated Milleuda test, using a Death Knight-specific black palette while preserving Milleuda's hostile battle role.

**Architecture:** Keep changes in the existing Mod Studio quest package and ENTD adapter. Use tests to pin any encoded unit/job-level data and event wiring. Validate against the read-only Mod Studio reference and installed data; only rebuild the separate test ZIP after source-level gates pass.

**Tech Stack:** C#/.NET 9, xUnit, Mod Studio side-quest JSON, ENTD, PowerShell ZIP verification.

**Spec:** `docs/superpowers/specs/2026-12-23-milleuda-battle-stability-design.md`

## Global Constraints

- Keep the authored Milleuda battle unit on the hostile team unless evidence shows a supported black appearance palette independent of faction.
- Do not copy third-party sprite/palette data; author Death Knight palette colors in the custom job's documented `Look.Colors` schema.
- Do not claim an unverified portrait, map, Retry behavior, or learned-skill mapping.
- Do not copy game or third-party assets; read installed data only.
- Preserve the temporary `0–65535` story-progress gate only in the integrated test artifact; keep intended source/test window `740–790`.
- Do not install the ZIP, change saves, or claim in-game validation from automated tests.

## Review Focus

- Distinguish character level from Death Knight job level; test encoded level fields independently.
- Ensure the opening dialogue's event timing does not show an unintended black battle backdrop.
- Separate team allegiance from sprite palette; never make Milleuda an ally merely to change her appearance.
- Confirm map 91 is the intended encounter battlefield and distinguish it from the Lenalian Plateau world-map marker.
- Preserve the integrated-test-only progress override and mark all remaining runtime checks.

---

### Task 1: Pin Milleuda's battle job level and learned skills

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/EntdUnitDefinition.cs`
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/EntdUnitEncoder.cs`
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentBattleFormation.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`

**Interfaces:**
- Consumes: `EntdUnitDefinition` and the `DeathKnightJobConfiguration` custom job ID.
- Produces: an authored Milleuda ENTD row with job level at least 4 in battle, while preserving the post-recruitment job-level-1 reset and not conflating either with character level.

- [ ] Write a failing package test asserting Milleuda's encoded character-level and job-level fields separately, plus the intended learned-skill state; assert the post-recruitment level-1 rule independently.
- [ ] Run the focused test and verify it fails on the current unset career metadata.
- [ ] Confirm the custom-job level and learned-skill encoding in the read-only Mod Studio reference before implementation.
- [ ] Implement only the reference-supported ENTD fields/skill state.
- [ ] Run the focused test and full solution suite.

### Task 2: Correct the black opening-dialogue backdrop

**Files:**
- Modify: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentQuestPackage.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`

**Interfaces:**
- Consumes: `Battle.Start` and the `MilleudaEntry` event script.
- Produces: dialogue shown only at a battle phase where the battlefield is rendered, if the framework supports such a phase without changing the quest flow.

- [ ] Add a failing test for the chosen event timing and ensure the dialogue is no longer attached to a pre-map-load phase.
- [ ] Verify the framework's battle opening lifecycle and event schema in read-only source.
- [ ] Move or sequence the dialogue only if a documented post-map-load hook exists; otherwise record the runtime limitation and do not claim this issue fixed.
- [ ] Run the focused package tests and full solution suite.

### Task 3: Author Milleuda's Death Knight-specific black appearance and preserve enemy allegiance

**Files:**
- Modify only if evidence supports a value: `src/adapters/FftStoryRecruits.Adapters.ModStudio/MilleudaRecruitmentBattleFormation.cs`
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`
- Update: `docs/research/milleuda-recruitment-technical.md`

**Interfaces:**
- Consumes: the current sprite-set, palette, and team fields.
- Produces: custom Death Knight `Look.Colors` palettes for the woman sprite across team palettes, with black armor colors and preserved skin/hair colors; `BattleTeam.Red` remains the hostile battle allegiance.

- [ ] Add a failing package test requiring a Death Knight `Look.Colors` woman palette for each team-color slot; verify that the current job JSON has none.
- [ ] Author a new black palette using the documented 16-color format, preserving skin/hair values and darkening the armor/clothing values; do not copy third-party palettes or assets.
- [ ] Verify schema and generated job JSON, then run the focused and full test suites.
- [ ] Clarify in test notes that team color remains faction; the custom job look supplies the black appearance.

### Task 4: Verify battlefield map and transition

**Files:**
- Test: `tests/FftStoryRecruits.Application.Tests/MilleudaRecruitmentQuestPackageTests.cs`
- Update: `docs/research/milleuda-recruitment-technical.md`
- Update: `TEST-ONLY.md` in the generated package

**Interfaces:**
- Consumes: world-map start place 29 and battle map setup 91.
- Produces: source-level confirmation that the battle uses the intended battlefield, or a corrected map only if a better authoritative mapping is found.

- [ ] Compare the reported battle scene with the documented vanilla “Releasing Miluda” scenario/map mapping.
- [ ] Add/retain an assertion that the manifest's battle map matches the verified mapping.
- [ ] Do not change map 91 to another ID based only on the screenshot or a visual guess.

### Task 5: Rebuild and verify the one integrated-test ZIP

**Files:**
- Replace only: the previously delivered Milleuda integrated-test ZIP in the user's local tests folder.

**Interfaces:**
- Consumes: source-level fixes and explicit notes for any unresolved runtime limitation.
- Produces: one updated test ZIP with the temporary progress gate and a truthful checklist.

- [x] Run the full suite and structural preflight.
- [x] Verify the archive's manifest, ENTD, scripts, word files, job file, and temporary gate.
- [x] Replace the existing ZIP only after verifying it is still the previously delivered artifact.
- [x] Record the archive inventory and checksum; do not install it or alter saves.
