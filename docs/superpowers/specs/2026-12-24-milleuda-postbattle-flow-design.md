# Milleuda Post-Battle Flow Design

## Intent

After the Milleuda side-quest battle, preserve the defeated enemies as downed,
show Milleuda rising and then remaining visibly wounded/ kneeling during the
post-battle dialogue, and continue directly into her recruitment scene without
requiring the player to leave and revisit Lenalian Plateau.

## Goals

- Animate only Milleuda in the post-battle sequence; do not issue a stand
  animation to every unit.
- Keep defeated generic enemies down throughout the post-battle dialogue.
- Show Milleuda rise, then use a kneeling/debilitated pose while she speaks.
- Link the recruitment scene immediately after the battle's won event.
- Spread the six soldiers around Milleuda using positions already confirmed
  walkable on map 77, rather than keeping them in a compact cluster.
- Give the six soldiers a fixed displayed character level of 6 and align each
  soldier's career-job field with its main job so the Framework can give it
  abilities at career job level 6.
- Preserve the existing recruitment flow and party-capacity handling.

## Non-goals

- Do not change the original Chapter 1 Milleuda encounters.
- Do not change the battle outcome condition, enemy composition, or job data.
- Do not alter saves or deploy/install the mod.

## Approaches

- **Chosen: direct event continuation and targeted animation.** Make the won
  scene's next event the recruitment scene, and replace the all-units stand
  command in the won script with commands targeting Milleuda only. This matches
  Mod Studio's documented same-visit event chaining and avoids touching enemy
  states.
- **Rejected: keep a map `Starts` trigger and tune its conditions.** This still
  makes recruitment depend on a later map visit, which is the reported bug.
- **Rejected: keep the all-units command and repair enemy states later.** This
  risks changing defeated units' state and is unnecessary when the script can
  target Milleuda.

## Implementation Notes

- The current `RecruitmentScene` is launched through a separate world-map
  `Starts` entry. The event log shows `MilleudaWon` (511) and later
  `MilleudaRecruitmentScene` (744).
- The current post-battle dialogue uses `UnitAnim` with the all-units selector
  and the stand animation.
- Add regression tests for the won-event continuation and the targeted
  animation sequence. Verify script structure and package contents; actual
  animation and immediate in-game sequencing still require runtime testing.
