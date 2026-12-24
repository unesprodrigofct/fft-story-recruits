# Milleuda Follow-up Integrated Test Design

> Superseded for the current runtime follow-up by
> `2026-12-24-milleuda-postbattle-flow-design.md`. The latest user request
> changes the soldiers to fixed character level 6 and requires immediate
> recruitment after the won event.

## Intent

Prepare one corrected integrated-test package after the latest runtime report.
The next test should show the battle on Lenalian Plateau, use a dark-gray
Death Knight appearance without changing Milleuda's original hair/skin colors,
give the enemies a functional and balanced job setup, recruit Milleuda at job
level 1, and present dialogue correctly. Portrait recoloring is deferred.

## Current findings

- The current quest enters at world-map place 29, Lenalian Plateau, but the
  package sets battle map 91. Mod Studio's map data names map 91 Brigands' Den
  and map 77 Lenalian Plateau. The battle terrain is therefore wrong for the
  user's clarified requirement. This follow-up intentionally replaces the
  earlier map-91 choice, which was based on the vanilla “Releasing Miluda”
  encounter rather than the user's requested battlefield.
- Milleuda's battle ENTD row explicitly sets job level 4. Directly joining that
  same battle unit preserves its job progress. Mod Studio also supports a
  follow-up scene with its own `SceneUnits` ENTD and native `DisplayConditions
  7` party change; this provides a supported candidate to offer a separate
  level-1 party definition with the same identity after battle, without
  joining the level-4 battle record. Runtime identity/recruitment behavior
  remains to be confirmed.
- The vanilla “Releasing Miluda” battle's fourth ENTD slot distinguishes
  `UnitId = 131` from `UnitName = 75`. The first follow-up test encoded the
  correct unit ID but left `UnitName` at the generic no-name sentinel `0xFF`;
  the runtime screenshot showed the wrong character identity/portrait. The
  adapter must encode these as separate fields and set Milleuda's name ID to
  75 in both the battle and post-battle scene definitions.
- The installed Framework allocation file maps the current follow-up ModConfig
  ID `fft.storyrecruits.milleuda.followuptest/Death Knight` to job 174; job 159
  belongs to the older `integratedtest` ID. The runtime screenshot still showed
  the wrong unit/job after a package encoded 159. The package must use 174 for
  the current ModConfig ID and recheck this mapping if the installed allocation
  changes.
- Each soldier was encoded with job level 0 (displayed as Lv. 1) and secondary
  command 0. Mod Studio's generic-unit example uses job level 2 and
  `secondary_command=0xFE` plus random ability/equipment sentinels for
  randomized command/ability state. The user has requested job level 6 for all
  six soldiers, while keeping character level party-scaled. This was the
  earlier accepted requirement; the latest user report supersedes it with
  fixed character level 6. Keep the Framework's randomized generic ability
  state rather than inventing fixed skill lists.
- The current Death Knight record is based on the Fell Knight record. Its
  equipment flags omit KnightSword, which prevents Knight Swords such as
  Excalibur and Ragnarok. Sword and FellSword are present. The generic Knight
  (job 76) and Holy Knight (job 30) both allow KnightSword, Sword, shields,
  helmets, and armor; add those categories and preserve the current FellSword
  allowance. Holy Sword is a command, not an equipment category; the existing
  Fell Sword skillset is to remain unchanged.
- The current five custom female palettes were authored without deriving them
  from the original Knight palette. The resulting hair color looked wrong.
  The user specifies dark gray while preserving original hair and skin colors.
  Read-only local Knight data shows indices 3–10 are team-varying, while
  indices 0–2 and 11–15 stay identical across team palettes. The Death Knight
  defines the same dark-gray palette in all five team slots so Milleuda is
  dark gray as a Death Knight on both sides of the new quest. This is a
  source-derived candidate, not runtime proof that all affected indices are
  clothing.
- This palette/class change applies only to the new recruitment side quest.
  The two vanilla story encounters with Milleuda must remain unchanged: Knight
  job, normal appearance, and original faction colors. Do not patch game-wide
  Milleuda identity or palette mappings.
- The six generic enemy units may retain their existing Red appearance; this
  does not affect Milleuda's separate custom Death Knight palette.
- The dialogue still appeared over black after the prior camera commands were
  added. The package's start script still differs from the Framework's
  documented opening sequence, which also stands units and waits before the
  first line. This is a hypothesis to test, not a confirmed runtime fix.
- Portrait recoloring is deferred by the user. When revisited, the original
  portrait should remain during the battle and only the clothing region should
  be recolored after recruitment, across all expression tiles, preserving
  hair, skin, shadows, highlights, transparency, layout, and dimensions.
  Framework job portraits are separate from proven named-character portrait
  behavior; no source asset is to be bundled in this test.

## Goals

1. Load the tactical battle on map 77 and author positions/deployment only on
   verified valid tiles.
2. Keep the battle Milleuda at job level 4 and do not recruit that battle
   record. After victory, use a documented post-battle scene with a separate
   ENTD unit row sharing the same Milleuda identity (unit ID 131), Death Knight
   job level 1, and native party-change flow. Verify the quest references and
   avoid a duplicate party identity; report a blocker if the Framework
   rejects this supported scene-unit pattern.
3. Set all six soldiers to job level 6, retain party-scaled character levels,
   and encode the documented randomized command/ability state rather than
   inventing a fixed list of enemy skills.
4. Extend the standalone Death Knight's equipment flags to include the same
   applicable weapon and armor categories as the generic Knight and Holy
   Knight, including KnightSword and FellSword. Keep the existing Fell Sword
   skillset unchanged.
5. Derive the custom palette from the original Knight palette; change only
   team-varying palette indices 3–10 to dark gray, preserve the original
   values at indices 0–2 and 11–15, and define the dark-gray palette in all
   five team slots so Milleuda is gray on the hostile Red team and the Blue
   player team after recruitment. Keep her Death Knight job in both phases of
   the new side quest and preserve Red allegiance during its battle. Do not
   modify either vanilla story encounter.
6. Leave the six generic enemies on their existing Red-team appearance. The
   user accepts the current red appearance; do not change their jobs, factions,
   or global palette data to force gray.
7. Correct opening and victory dialogue sequencing using the documented
   Framework battle-scene lifecycle; do not claim the black backdrop is fixed
   until runtime confirms it.
8. Keep Milleuda's portrait unchanged for this test. Portrait recoloring is
   deferred. In the later portrait task, change only the clothing region in
   every expression tile and preserve the rest of the image and its layout.
9. Produce one test ZIP after source-level checks pass, with unresolved
   runtime limitations accurately stated and the temporary 0–65535 story gate
   limited to that ZIP.

## Non-goals

- Do not change the Death Knight skillset; the user confirmed it is correct.
- Do not change faction allegiance to achieve a palette.
- Do not change Milleuda's job between battle and recruitment. Use the
  documented per-team palettes to keep her dark gray on both teams in this
  side quest.
- Do not modify Milleuda's Knight identity, appearance, palette, or faction in
  the two vanilla story encounters before this recruitment event.
- Do not recolor or bundle a portrait in this test.
- Do not invent map positions, portrait IDs, event opcodes, or learned-skill
  mappings.
- Do not copy game or third-party assets into the repository.
- Do not install the ZIP, modify saves, or claim runtime fixes from tests.

## Approaches

1. **Patch individual symptoms with guessed values.** Rejected: the previous
   guessed palette changed the hair, and the prior camera patch did not remove
   the black dialogue backdrop.
2. **Use documented game/Framework structures and keep runtime evidence
   separate.** Selected: derive palette/equipment and ENTD fields from
   reference data; use map 77 and verify its deployment tiles; use per-team
   class palettes while keeping the Death Knight job unchanged; trace a
   supported separate recruitment reset; follow the full documented battle
   opening sequence; and defer portrait work. This avoids disguising guesses
   as completed fixes.

## Constraints and unresolved gates

- The Framework reference supports the generic-unit `prereq_job_level` field
  and randomized command/ability values. Tests must keep this career field
  separate from the random character-level byte.
- The direct battle-unit join preserves career progress. The supported
  candidate is a separate post-battle scene unit at job level 1, same identity
  ID 131; verify it through package tests and keep in-game identity/recruitment
  confirmation distinct.
- The exact original Knight palette and team-varying color indices have been
  read from the authorized local extraction. The custom palette changes only
  indices 3–10; runtime appearance and anatomical mapping still require
  in-game confirmation. Palette slot order is source-confirmed: the first is
  player, and missing later slots fall back to the job's `Like` palette.
- The user accepts the existing Red appearance for the generic enemies. Do not
  attempt a global or unsupported palette workaround.
- Portrait recoloring is deferred. `Look.Portraits` is documented for job
  portraits but is not evidence that Milleuda's named-character portrait
  changes with her job.
- Map 77 geometry and deployment tiles must be verified before changing the
  manifest and ENTD coordinates.

## Verification

- Add tests first for map 77, valid deployment coordinates, soldier job level
  6 and randomized ability sentinel, Milleuda's separate battle/recruitment
  levels, equipment categories, palette preservation/transformation and team
  slot behavior, and battle-scene command order. Add an enemy-gray test only
  if source research establishes an encoding mechanism.
- Verify generated job and quest JSON plus ENTD fields from the produced
  package.
- Run the full solution suite and structural ZIP preflight.
- Keep in-game confirmation of dialogue, palette, recruitment reset,
  enemy abilities, deployment, and Retry separate from automated test results.
