# Ovelia Exclusive Skills — Technical Design

- Date: 2026-12-20
- Status: EXPERIMENTAL LOCAL PROTOTYPE implemented and locally packaged after explicit owner acceptance of the native Piracy collision. No safe allocation or general compatibility is claimed.
- Scope: Three local Enhanced skill variants. Original source spells stay unchanged; IDs 359–361 intentionally replace existing Piracy actions. Installation is not authorized.

## Owner-authorized experimental exception (2026-12-20)

After the collision was disclosed, the owner said “bora tentar” and “se quebrar a gente ver depois”. For this local prototype only, this supersedes the safe-slot stop condition and framework allocation requirement below. Use native IDs 359/360/361 as distinct copies of Holy 15 / Curaga 3 / Arise 6, CT 5/6/9, appended after Princess command 36 entries 212/167. **These IDs are not free: Piracy command 225 still references them. The prototype is unsafe for Piracy users and incompatible with Difficulty Enhanced.** No per-unit identity hook, game installation, launch, commit or push is authorized.

Original JSON patch directives, tests and an exporter are implemented. Two generated NXDs and three sparse XML tables exist only under ignored local staging, together with a Reloaded-II data-mod configuration. Local round-trip checks preserve nonvariant rows and all source-spell overrides. This is not a Mod Studio Framework ability manifest or extended-ID allocation. Native visual-effect identity remains unpatched; gameplay, learned-state access and presentation remain unverified. See the [execution evidence](../../research/ovelia-experimental-validation.md).

## Intent

Define a safe route to give Ovelia three separate variants of White Mage spells while keeping the original shared spells unchanged for every character. The feature belongs to the approved [story recruitment design](2026-12-19-story-recruitment-arcs-design.md), which leaves technical feasibility and exact cast-time values unresolved.

## Approved requirements

- Ovelia retains her existing skills.
- For this feature, the user defines the Princess job as Ovelia-exclusive; job/command membership is the intended scope for these variants.
- She gains three separate, Ovelia-exclusive variants:

  | Source skill | Variant | Intended effect |
  | --- | --- | --- |
  | Holy | Royal Radiance | Holy damage |
  | Curaga | Crown's Grace | Powerful healing |
  | Arise | Regal Rebirth | Revive a KO'd unit at full HP |

- The three variants have shorter casting times than their source skills.
- Original Holy, Curaga, and Arise behavior and casting times remain unchanged for other users.
- No other characters receive or use these variants as part of this feature.
- Compatibility targets explicitly requested by the owner: FFT Level Scaling, Harder Story Battles, and WotL Restoration. Difficulty Enhanced compatibility is not required. The current prototype is statically incompatible with Piracy/Balthier in WotL because IDs 359–361 are shared; the reviewed Mod Studio route cannot place allocated IDs 549–1023 into native command 36. Compatibility with Level Scaling and Harder Story Battles remains unverified. See [compatibility research](../../research/mod-compatibility.md).

These are product requirements, not verified game behavior.

## Approaches

1. **Create distinct ability records and action records in our own mod, then expose them through a supported Ovelia-specific skillset path.** This is the least invasive option when the framework can bind the abilities to Ovelia. The inspected Mod Studio Framework manifests bind abilities to skillsets on jobs defined by the same mod; its reviewed job schema does not support native Princess job `12` or command `36`. This route is not currently established for Ovelia.
2. **Add the three distinct variants to the Princess job's command/skillset — selected by the user as the normal FFT job-scoped route.** Princess is the user's intended exclusive job for Ovelia, so no per-unit runtime identity hook is required by this design. Keep each variant's ability/action identity separate from the shared White Mage originals; apply the shorter CT only to those variant actions. Verify the native command/skillset binding and ability-ID representation before implementation.
3. **Change CT on the existing Holy, Curaga, or Arise actions and change only their availability.** Rejected: a shared action-level override can affect every user of that action, violating the requirement to preserve the original White Mage skills.

The user selected the Princess job/command path and clarified that job-scoped skillsets are the intended FFT mechanism. Do not add a per-unit identity hook. If new ability IDs cannot be safely represented in native Princess command 36, report that specific table/ID limitation; do not change shared actions as a workaround.

## Proposed design

- Give Royal Radiance, Crown's Grace, and Regal Rebirth distinct ability/action identities; leave original Holy, Curaga, and Arise records and actions unchanged.
- Add the variants to Princess command/skillset 36, which the user identifies as Ovelia's exclusive job path. Preserve its existing entries and do not add the variants to generic White Magicks.
- Apply shorter CT only to the three variant actions. Provisional first-pass CTs are Royal Radiance `5`, Crown's Grace `6`, and Regal Rebirth `9`, one step below the target executable's measured source CTs `6`, `7`, and `10` respectively. Balance and in-game behavior remain unverified.
- Use the least complex supported Mod Studio/FFTIVC data path for adding the variants to Princess command 36. Do not introduce a per-unit runtime hook or guessed offsets.
- Use Reloaded-II as the package/host context and the FFTIVC mod loader integration actually required by the chosen route. Difficulty Enhanced and Legendary Jobs are examples only, not dependencies or copied content. Record any actual Mod Studio Framework dependency and its provenance separately before packaging.
- Keep “powerful healing” as Curaga's healing effect for the first implementation. Regal Rebirth must revive a KO'd target to full HP; verify this against the target build.

## Evidence and constraints

- The target Enhanced `OverrideAbilityActionData` export has 368 rows. Source action keys Curaga `3`, Arise `6`, and Holy `15` all contain CT `-1`, so this override layer leaves them inherited. The subsequent read-only target executable audit verified base CTs `7`, `10`, and `6` respectively; these are now target measurements, not merely WotL-derived reference values.
- The Enhanced executable checker recognizes the target ability table and reports 512 common records plus the Mod Studio extension allocation range `549–1023`. The task has not yet reserved or verified three actual allocations for this mod.
- The user's installed Difficulty Enhanced package is a useful example: its `AbilityData.xml` marks IDs 359–366 as new and its `JobCommandData.xml` references those IDs. Its files/code are not copied. The local experimental exception now intentionally reuses 359–361 and therefore conflicts with it. The Legendary Jobs repository is also read-only technical reference, not a dependency.
- User decision (2026-12-20): implement this in our own Reloaded-II mod. Other mods may be inspected as examples but must not be copied or required dependencies.
- Local observations: Steam Build ID `24304444`, loader log game version `1.00`, FFTIVC Mod Loader `1.7.5`, and Mod Studio Framework package `2.0.7`. The target is the mod-supported Ivalice Chronicles mode; Classic is out of scope per the user.
- The native encoding represents IDs 359–366, and the target's Princess command 36 contains `[212, 167]` followed by empty slots. All 176 normal commands and all 48 monster commands have no references to candidates 359–366. However, exact target bytes also contain separate native Piracy command 225 with all eight candidates, and native job 162 selects it. The template correctly labels this command WotL-exclusive; that label alone does not establish inactivity in the target. Reuse is not safe without further evidence. See the research report's narrow slot-gate audit.

## Goals

- Keep all three source abilities unchanged.
- Make the new names/effects available through the Princess job's native command/skillset path; the user defines Princess as Ovelia-exclusive.
- Apply shorter CT only to the three new actions.
- Fail explicitly if the native Princess command cannot safely reference the separate variant IDs.
- Verify data/table integrity and, separately, in-game selection, effects, CT, and unchanged source-spell behavior.

## Non-goals

- Implementing Ovelia's recruitment/escort event or the universal guest identity rule.
- Changing other characters' skillsets or global spell balance.
- Adding speculative offsets or a generic hook framework.
- Installing or deploying the mod into the game as part of implementation.
- Copying or adapting third-party mod files, assets, manifests, or code.

## Verification gates before implementation planning

1. Confirm the target Enhanced build and Reloaded-II/FFTIVC loader integration baseline.
2. Verify Princess job `12` maps to command/skillset `36` and determine whether the chosen new ability IDs can be represented by the native command table or a supported framework extension. Do not add a per-unit Ovelia identity check.
3. Establish the simplest supported way to expose three separate ability/action identities, names, effects, and shorter CT through command 36 without editing the original White Mage actions.
4. Validate that the variants are added only to the Princess skillset, preserving its existing entries; do not add them to generic White Magicks.
5. Verify data integrity, then in game compare Ovelia's three variants with ordinary White Mage Holy, Curaga, and Arise.
6. Confirm Regal Rebirth's full-HP revival behavior and tune the provisional one-step CT reductions through in-game testing.
7. Confirm the provenance and actual dependencies for Reloaded-II/FFTIVC integration. Use other mods only as technical examples; do not copy their code or assets.

## Approval boundary

The project owner approved the Princess job-scoped route on 2026-12-20 and subsequently accepted the specific Piracy collision for an experimental local prototype. Safe-slot allocation is not claimed and remains a requirement for any generally compatible release. Approval does not authorize installing into the game; no gameplay behavior is claimed as validated by this document.
