# Ovelia Exclusive Skills Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Status:** Owner-authorized EXPERIMENTAL LOCAL PROTOTYPE implemented and packaged on 2026-12-20. Native IDs 359–361 are intentionally reused despite their known Piracy 225 collision. Local validation passed; installation/gameplay remain unauthorized/unverified.

## Experimental execution exception and result

After disclosure of the collision, the owner's “bora tentar” and “se quebrar a gente ver depois” authorize a risky local prototype, not a safe allocation or deployment. This exception supersedes the stop condition and framework-auto-allocation steps below for this prototype only.

- Native IDs/actions `359 ← Holy 15`, `360 ← Curaga 3`, `361 ← Arise 6`; CT `5/6/9`. Distinct from original spell actions, but **not** free of existing Piracy references.
- Original concise patch directives live under `data/ovelia/`; the exporter derives target fields through external read-only Mod Studio modules, without bundling their code.
- Princess command 36 appends slots 3–5 only; original slots 1–2 (`212,167`) inherit unchanged. No other command/job row is patched. Piracy still references the repurposed records and is unsafe.
- RED→GREEN: `tests/validate-ovelia-ability-data.ps1` and `tests/validate-ovelia-package.py`. The latter verifies actual exported NXD round trips, unchanged nonvariant/source rows, source action fields except CT, and Arise formula 13 / Y 100.
- Actual validated ignored output: `artifacts/ovelia-experimental-validated/package/` and `artifacts/ovelia-experimental-validated/ovelia-experimental-local.zip`. The earlier `ovelia-experimental` attempt is superseded.
- Runtime declaration: FFTIVC Mod Loader only, within Reloaded-II. Mod Studio/FF16Tools are external build tools; no Mod Studio Framework runtime dependency.
- Native per-ability visual-effect mapping is not overridden. VFX, learned-state access, actual casting, healing/revival and balance require authorized in-game tests.
- Validation/execution ledger: [experimental validation](../../research/ovelia-experimental-validation.md).

## Original pre-exception plan (historical)

**Goal:** Add Royal Radiance, Crown's Grace, and Regal Rebirth as separate, faster-casting abilities available only to Ovelia, while leaving White Mage Holy, Curaga, and Arise unchanged.

**Architecture:** Package the feature as one Reloaded-II mod. Use Princess's native command/skillset 36 as the job-scoped availability path (Princess is Ovelia-exclusive by the product design); do not add a per-unit identity hook. Use the Mod Studio Framework for distinct ability/action definitions only if Task 1 verifies its extension path can safely supply them to native command 36; otherwise stop rather than add speculative offsets or modify shared actions.

**Tech Stack:** .NET 8, Reloaded-II, FFTIVC Mod Loader 1.7.5, Mod Studio Framework 2.0.7, and the target Enhanced build. Difficulty Enhanced and Legendary Jobs are technical examples only, not dependencies or copied content. Do not install or deploy into the game automatically.

**Specs:** `docs/superpowers/specs/2026-12-20-ovelia-exclusive-skills-design.md`; `docs/superpowers/specs/2026-12-19-story-recruitment-arcs-design.md`

## Global Constraints

- Implement distinct ability/action identities for Royal Radiance, Crown's Grace, and Regal Rebirth; do not edit or rename source White Mage records/actions.
- Expose the variants through Princess command/skillset 36; preserve its existing entries and do not add the variants to generic White Magicks.
- Use no guessed IDs or offsets. Let the verified framework allocate identities, or stop if that cannot be validated against the target runtime.
- Do not copy third-party code, data, manifests, or assets. Existing mods may be inspected as examples only.
- Use provisional CT values Royal Radiance `5`, Crown's Grace `6`, and Regal Rebirth `9`, subject to target-build verification and in-game tuning.
- Do not deploy into or modify the installed game automatically.
- Do not claim in-game behavior without an observed target-build test.

## Review Focus

- **Shared-action CT side effects:** assert the original Holy/Curaga/Arise action rows are not changed.
- **Command scope:** verify the variants appear only in Princess command 36, preserve its original entries, and do not enter generic White Magicks.
- **Skill preservation:** assert Princess command 36's existing ability slots remain present and in their existing order.
- **Dynamic ID collisions:** verify framework allocations are distinct and stable for all three manifests.
- **Unsupported IDs:** fail closed if the chosen separate ability IDs cannot be represented by the supported command-36 data path.
- **Revival/healing semantics:** test Royal Radiance damage, Crown's Grace healing, and Regal Rebirth reviving a KO'd unit at full HP.

---

### Task 1: Prove the Princess command ability-ID path

**Files:**
- Modify: `docs/research/story-recruitment-integration.md`
- Test/probe: temporary files under the approved OS temp directory only

**Interfaces:**
- Consumes: approved requirements from the spec and the locally observed game/loader baseline.
- Produces: a verified route for distinct variant ability/action IDs to native Princess command/skillset 36. If the framework's extended IDs cannot be represented there and no safe base-ID allocation is verified, stop with evidence and no source implementation.

- [x] **Step 1: Confirm source actions and inherited CT**

Use the existing target Enhanced executable checker and extracted `OverrideAbilityActionData` to record the Holy/Curaga/Arise action keys and CT inheritance. Keep base CT defaults labeled as references until target action bytes are verified.

Execution result: read-only target `GameJobs.action` verified Holy `15` CT `6`, Curaga `3` CT `7`, Arise `6` CT `10`. Target overrides remain inherited. See the research report's narrow slot-gate audit.

- [ ] **Step 2: Trace Princess command 36 and ability-ID representation**

Confirm the native Princess job 12 → command/skillset 36 mapping. Inspect the loader's JobCommand data schema and Mod Studio ability allocation path to establish whether three distinct IDs can be referenced by that row without replacing existing entries. The user defines Princess as Ovelia-exclusive for this feature; no unit-identity hook is needed.

- [ ] **Step 3: Verify a minimal command-data probe**

Run a temporary, non-deploying checker/probe against copies of the target executable and relevant tables. Expected: the proposed distinct IDs are accepted and resolve through command 36 while existing command entries remain unchanged. If the supported format cannot represent the IDs, document that exact blocker and stop before Tasks 2–4.

Execution result: IDs 359–366 fit the native encoding and are absent from commands 0–175 and monster commands 176–223. However, the target executable also contains the exact separate Piracy command 225 record, with all eight candidates, and native job 162 selects it. This is an observed collision, not an inference from the XML template or from populated ability records. Tasks 2–4 were not started. Minimum next requirement: a verified alternative three-slot allocation, or target evidence proving these separate native jobs/commands cannot be reached and explicit approval to reuse their records.

### Task 2: Define and validate the three distinct variant abilities

**Files:**
- Create: `data/ovelia/abilities/royal-radiance.json`
- Create: `data/ovelia/abilities/crowns-grace.json`
- Create: `data/ovelia/abilities/regal-rebirth.json`
- Create: `tests/validate-ovelia-ability-data.ps1`

**Interfaces:**
- Consumes: verified record/action mappings and schema from Task 1.
- Produces: three self-owned Mod Studio ability manifests with distinct names and action records, auto-allocated IDs, and variant-only CT values `5`, `6`, and `9`.

- [ ] **Step 1: Write the standalone data validator**

Add PowerShell assertions (no Pester dependency) that exactly the three approved names exist; the manifest `Like` fields preserve source effects (`Holy=15`, `Curaga=3`, `Arise=6`); variant CT values are `5`, `6`, `9`; source ability/action definitions are unchanged; and manifest keys are unique. Allocation uniqueness is checked with the Mod Studio checker, not guessed static IDs.

- [ ] **Step 2: Run the data-validation tests and confirm they fail**

Run: `pwsh -NoProfile -File tests/validate-ovelia-ability-data.ps1`
Expected: FAIL because the three variant definitions do not yet exist.

- [ ] **Step 3: Create the original variant definitions**

Create original `Mod Studio ability` version 1 manifests with each source ability as `Like`, a distinct key/name, and a separate action record. Preserve the source action's fields and change only CT to the provisional value: Holy `6 → 5`, Curaga `7 → 6`, and Arise `10 → 9`. Task 1 verified those source CTs against the target executable; balance and in-game behavior remain unverified. Do not copy manifests or other files from Legendary Jobs.

- [ ] **Step 4: Run the data-validation tests**

Run: `pwsh -NoProfile -File tests/validate-ovelia-ability-data.ps1`
Expected: PASS for manifest invariants; checker returns three distinct allocations without editing source action rows.

### Task 3: Add the Princess command skillset mapping

**Files:**
- Create or modify: `FFTIVC/tables/enhanced/JobCommandData.xml` or the exact supported Mod Studio manifest/table path verified in Task 1
- Create: `tests/validate-ovelia-ability-data.ps1`
- Modify: `CHANGELOG.md`
- Modify: `THIRD_PARTY_NOTICES.md` only if actual new dependencies/material require it

**Interfaces:**
- Consumes: the three validated definitions from Task 2.
- Produces: a data integration that appends the three allocated variants to Princess command/skillset `36` while preserving existing entries. Task 1 supplies the supported table/framework seam and ID representation.

- [ ] **Step 1: Write failing command-data validation**

Add PowerShell assertions for three distinct variant IDs in Princess command `36`, preservation of its source entries, no changes to generic White Magicks, and unchanged source ability/action definitions.

- [ ] **Step 2: Run validation and confirm it fails**

Run: `pwsh -NoProfile -File tests/validate-ovelia-ability-data.ps1`
Expected: FAIL because the variant definitions and command mapping do not yet exist.

- [ ] **Step 3: Implement the verified command mapping**

Use the supported table/framework seam and ID representation proven in Task 1. Append only the allocated variants to native Princess command `36`. Do not add them to generic White Magicks or alter shared ability-action data.

- [ ] **Step 4: Run data validation**

Run: `pwsh -NoProfile -File tests/validate-ovelia-ability-data.ps1`

Expected: PASS for Princess-only command routing, all pre-existing command entries retained, other commands unchanged, and source action data unchanged.

- [ ] **Step 5: Export/package to a local staging directory**

Use the verified Mod Studio/FFTIVC export path to create a local Reloaded-II package. Do not target the installed game's mod folder.

- [ ] **Step 6: Review packaging and provenance**

Confirm no source spell action was overridden, no third-party code/files/assets were included, runtime dependencies are declared accurately, and notices/credits reflect actual use.

### Task 4: Verify in game when installation is authorized

**Files:**
- No repository file changes unless verification finds a defect.

**Interfaces:**
- Consumes: the local package from Task 3 and an explicitly authorized test installation.
- Produces: observed test results for Ovelia's variants and unchanged original spells.

- [ ] **Step 1: Obtain authorization before installing the test package**

Do not deploy automatically. If authorization is not given, stop after local package validation and report that gameplay remains unverified.

- [ ] **Step 2: Compare Ovelia against an ordinary White Mage**

Verify the Princess job can select/cast the variants; Royal Radiance deals Holy damage; Crown's Grace heals; Regal Rebirth revives a KO'd unit at full HP; and ordinary White Mage Holy/Curaga/Arise remain unchanged.

- [ ] **Step 3: Verify effects, full-HP revival, and CT**

Compare CTs on the target Enhanced build and confirm Regal Rebirth restores a KO'd unit to max HP. Record the observed build and outcome in the research report without private paths or saves. If installation is not authorized, stop at local validation and mark gameplay unverified.
