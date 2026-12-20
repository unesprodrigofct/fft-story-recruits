# Requested Mod Compatibility

Date: 2026-12-20.
Status: read-only interoperability audit in progress; no combined gameplay test.

## Owner-selected targets

- FFT Level Scaling.
- Harder Story Battles.
- WotL Restoration (the locally supplied WotL reference).

Difficulty Enhanced is explicitly outside the compatibility goal. The three
named targets supersede the earlier shorthand about mods without class changes.
They are not dependencies unless an approved integration actually needs them.
Do not edit their packages, reuse their content, or change enabled profiles
without authorization.

## Current experimental footprint

The [Ovelia prototype](ovelia-experimental-validation.md) patches native
Princess command `36`, ability/action IDs `359–361`, and animation metadata.
It supplies entire English `ability.en.nxd` and
`overrideabilityactiondata.nxd` files. Piracy command `225` also references
these occupied IDs. The local prototype is therefore not evidence of
compatibility with WotL/Piracy, and file load order cannot resolve an
ability-ID collision while preserving both meanings of an ID.

## Measured checks

| Target | Local evidence | Current conclusion |
| --- | --- | --- |
| Harder Story Battles `0.5.0` | Installed package metadata and command XML; official loader docs describe hardcoded-table property merging. Generated Ovelia row 36 was re-opened and is sparse. | Static composition appears possible if Ovelia loads after HSB: HSB's command 36 zeros slots 3–16 and Ovelia writes 359–361 to 3–5. Ovelia emits no RSM values, so it does not overwrite HSB's RSM slots. Runtime merge/order and gameplay remain unverified. |
| FFT Level Scaling `2.0.0` | Installed inventory has no FFTIVC table XML or NXD payloads. The public description and prior static IL audit identify a battle-unit level-floor hook. | No direct file/table overlap found. The hook may affect units in custom/new battles; effects on these recruits/battles and gameplay remain unverified. |
| WotL Restoration `3.1.0` | Native Piracy command `225` references IDs `359–361`; job `162` is Balthier and selects command `225`. Mod Studio IDs `549–1023` cannot be represented by the reviewed native command encoding (maximum `511`), and the reviewed planner does not target native Princess. | **Not compatible in the current prototype**: it replaces the three IDs used by Piracy/Balthier. Combined WotL gameplay has not been run. |

### Harder Story Battles

Its `FFTIVC/tables/enhanced/JobCommandData.xml` contains 41 command rows,
including Princess `36`. The row retains ability IDs `212,167`, explicitly
zeros slots `3–16`, and sets RSM entries to
`436,0,478,479,463,486`. Our prototype sets command `36` slots `3–5` to
`359,360,361` and initializes extension flags from the vanilla command.
No `359–361` ability references were found in the inspected Harder command XML.

Its package also supplies `overrideentrydata.nxd` and `ItemData.xml`, which
our current skill prototype does not supply. This non-overlap does not prove
that new recruitment battles receive the intended enemy scaling/equipment.

The [official FFTIVC mod-loader guide](https://nenkai.github.io/ffxvi-modding/modding/creating_mods_fft/)
says hardcoded table edits track actual property changes so multiple mods can
edit one table. The local Ovelia `JobCommandData.xml` patch is sparse: it sets
only ability slots 3–5 and extension flags. Its generated row was independently
reopened and contains no `ReactionSupportMovementId*` fields. Harder Story
Battles sets command 36 slots 1–16 and all six RSM entries. Thus a static merge
with Harder Story Battles first and Ovelia second should retain Harder's
original abilities and RSM values while Ovelia fills slots 3–5; applying
Harder Story Battles after Ovelia would write zeroes to those slots and clear
them. The shared `ExtendAbilityIdFlagBits` field also needs the Ovelia value
for IDs 359–361.

This is a data-level load-order prediction from the documented merge model,
not a verified in-game result or proof of how every installed loader version
resolves conflicting writes. Do not claim unconditional coexistence until the
exact loader version's ordering and the combined game behavior are tested.

FFT Level Scaling `2.0.0` contains no FFTIVC table/NXD payload in its installed
package inventory. Its public description and prior static IL audit identify
an event-start hook that raises eligible lower-level battle units to the
player-level value. This creates no direct ability-table file collision, but
it may affect new story guests or enemies. Whether the hook alters the intended
level, stats, or balance of these specific character events is not established.

## Required test sequence

1. Check the exact installed versions and files, not names/categories alone.
2. Verify a merged command row and independent ability IDs before claiming
   coexistence; keep any target-specific fixes self-authored.
3. Check shared NXD replacement behavior. A later full-file override can erase
   unrelated rows from another mod even if our logical edits are sparse.
4. With separately authorized installation, test each target individually and
   then all three together: menu, cast CT/effects, unchanged source spells,
   restored-job abilities, scaled enemies, and original story/retry behavior.
5. Keep prototype acceptance, static checks, and observed gameplay separate.
   Do not publish local generated game-derived tables as a compatibility patch.
