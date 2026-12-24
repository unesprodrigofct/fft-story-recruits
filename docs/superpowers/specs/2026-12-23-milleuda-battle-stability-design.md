# Milleuda Battle Stability Design

## Intent

Replace the failed Milleuda quick-test battle with one coherent, reviewable
candidate that addresses all five reported issues before the user performs
another in-game test. The goal is a battle that enters through the native
battle transition, shows its pre-battle dialogue over the proper battle setup,
identifies Milleuda correctly, allows the player's party to deploy, does not
immediately end in defeat, and can be retried without leaving the game in a
broken state.

## Current evidence

- The previous in-game run showed a black screen during dialogue, an incorrect
  character appearance, red units without a player deployment, immediate Game
  Over, and a broken-looking Retry.
- The current authored ENTD formation puts all seven encounter opponents on the
  Red team. That is consistent with the Mod Studio model: the player's party is
  supplied separately through the battle's `Deploy` areas. The confirmed
  package defect is that the quest battle has no `Deploy` areas, so the game did
  not offer normal player-party deployment.
- The current sprite set and palette fields were candidates, not validated
  black Death Knight appearance mappings. The vanilla “Releasing Miluda”
  encounter (battle 396) identifies its named unit slot as unit 131, unit-name
  75, sprite set 129, palette 3, at (5,4) on battle map 91. That supports the
  original identity and normal encounter mapping, but does not prove a black
  Death Knight appearance.
- The former quest setup used map 77 and included authored units outside that
  map's 11×11 grid. The original encounter is on map 91, whose 10×12 terrain
  contains the original unit positions. The package now targets map 91.
- The quest has been changed so its map start points directly to the battle
  event and its dialogue is the battle's `Start` event. Automated package
  tests pass, but this flow has not yet been re-tested in game.
- Existing logs establish that the Framework registered the quest and entered
  its battle event; they do not establish why the display was black or why
  Retry appeared broken. Those causes remain open.

## Goals

1. Use the native battle-event opening flow, with the pre-battle conversation
   attached to `Battle.Start`.
2. Author player deployment areas using the documented side-quest `Deploy`
   format and keep player deployment distinct from authored enemy units.
3. Keep encounter opponents on their intended enemy team and encode
   victory/loss rules so the encounter
   cannot end immediately due to a missing or misidentified protected unit.
4. Use an evidence-backed Milleuda identity and appearance. Do not claim an
   unverified sprite or palette is correct, and do not reuse third-party
   assets without applicable permission.
5. Diagnose and address the black-dialogue and Retry symptoms at their actual
   cause, not by relying on the visual symptoms alone.
6. Validate the complete package and produce one experimental ZIP only after
   all source-level checks pass. The user will then perform one integrated
   in-game test.

## Non-goals

- Do not modify the separate Wiegraf rescue quest as part of this repair unless
  a shared Framework defect is demonstrated.
- Do not deploy into the game automatically or modify the user's save.
- Do not claim in-game success from unit tests, package validation, or log
  registration alone.
- Do not invent game IDs, palette meanings, sprite mappings, or Retry semantics.
- Do not create intermediate test ZIPs or ask the user to run partial tests.

## Approaches considered

1. **Patch each visible symptom independently.** This is rejected because
   deployment, faction, and immediate defeat are coupled; piecemeal edits risk
   another incoherent formation and would violate the user's request to wait
   for a complete candidate.
2. **Rebuild the Milleuda battle package as one integrated change, guided by
   documented Mod Studio behavior and verified game mappings.** This is the
   selected approach. It addresses the shared battle setup coherently and
   keeps unresolved runtime behavior visible.
3. **Keep the current formation and add visual workarounds.** This is rejected:
   it cannot provide normal party deployment and would preserve the wrong map
   and out-of-grid authored positions.

## Design and constraints

- Keep the direct battle start and `Battle.Start` dialogue flow, then verify
  the generated manifest follows the Framework schema.
- Add the documented battle-owned deployment areas with valid map tiles,
  facing, and party-unit capacity. Use the player's deployed party through
  this native mechanism rather than adding authored blue placeholders.
- Ensure all named victory/loss targets refer to authored, present ENTD slots;
  do not set `LoadFormation` on a unit whose presence controls battle outcome.
- Identify the visual source of Milleuda and any needed palette from
  provenance-safe, authoritative data before encoding it. If no such mapping
  is available, stop before packaging and report the evidence gap rather than
  shipping an approximation as corrected.
- Trace the black screen and Retry symptoms through event setup, scripts,
  battle rules, and available runtime logs. Keep hypotheses distinct from
  confirmed causes. Add regression tests for each reproducible package-level
  cause.
- Preserve existing user changes. Do not reset the repository, overwrite
  unrelated work, touch the installed game, or alter saves.

## Verification and release gate

Before creating the single experimental ZIP:

1. Add regression tests that fail against the affected current behavior and
   pass only after the corresponding package changes.
2. Run the complete solution test suite and package preflight.
3. Inspect the generated manifest, event links, deployment data, and ENTD
   fields together; verify the ZIP contents and profile/dependency claims.
4. Confirm that each of the five issues has either an evidence-backed
   correction or an explicit blocker. Do not call an unresolved issue fixed.
5. Only then create the experimental ZIP for the user's one integrated game
   run. The run is the first evidence that the visual transition, battle
   deployment, Retry, and appearance work in game.
