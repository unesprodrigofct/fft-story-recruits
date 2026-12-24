# Milleuda Death Knight Recruitment Design

## Status

Revised from user corrections on 2026-12-22. This document supersedes the
earlier conflicting requirements. The mod must add a new Death Knight job,
distinct from the original Knight and existing Fell Knight jobs.

## Intent

Add an optional Milleuda recruitment side quest during Chapter 2 without
changing her two original main-story battles. In those original battles,
Milleuda remains in her original Knight form. In the new side quest, dialogue
shows her becoming a Death Knight; after the battle, she joins Ramza as a Death
Knight.

## Approaches

- **Implement Milleuda's optional recruitment arc separately from her original
  story battles (selected):** keep both original encounters unchanged, then
  introduce the new Death Knight appearance and recruitment through the
  side quest. Wiegraf's rescue remains a separate quest with a prerequisite
  that Milleuda has already been recruited.

## Player-facing flow

1. Keep Milleuda's two original main-story battles in her original Knight form.
   The new side quest does not replace or alter those encounters.
2. When the story reaches the Balias Swale (Bariaus Valley) battle, make the
   Milleuda rumor available. Reaching this battle is the rumor-unlock point;
   do not describe it as becoming available only after the battle is completed.
3. Activating the rumor activates the side quest and shows the player where to
   go on the world map: Lenalian Plateau (Lenalia Plateau). Use the normal blue
   side-quest map arrow/marker.
4. The player travels to Lenalian Plateau to start the optional side-quest
   battle.
5. Before the battle, dialogue explicitly acknowledges that Milleuda died and
   has returned, then establishes that she is now a Death Knight. Do not name
   the resurrection mechanism or a Zodiac Stone. No custom transformation
   animation is needed; her Death Knight battle appearance is black. Do not
   present her as having been a Death Knight in either original story battle.
6. Battle Milleuda as the boss alongside six soldiers: 3 Knights, 2 Black
   Mages, and 1 Thief. Their requested visual direction is black uniforms; this
   does not change their classes. Their levels and equipment still require
   evidence/balance work.
7. Defeating Milleuda wins the battle; the soldiers do not all need to be
   defeated. During this battle, Milleuda is a Death Knight at job level 4 or
   higher and already has skills learned. The new Death Knight job copies the
   skills of the existing Fell Knight job. After the post-battle recruitment
   scene, she joins as a Death Knight at job level 1, with the battle's
   learned-skill progression reset.
8. The recruitment side quest is intended for the middle of Chapter 2. The
   exact story-progress boundary and expiry behavior still need to be mapped;
   the rumor-unlock point at Balias Swale is not itself evidence that the
   recruitment battle occurs immediately there.
9. The later Wiegraf rescue is a separate quest and is available only when
   Milleuda has been recruited. Its gate must not be confused with the
   Milleuda rumor or recruitment gate.

## Requirements

- Milleuda remains an original-form Knight in both existing main-story
  battles.
- In the new side quest, dialogue depicts her becoming a Death Knight before
  that quest's battle.
- The dialogue explicitly acknowledges that Milleuda died and has returned,
  without naming the resurrection mechanism or a Zodiac Stone. No custom
  transformation animation is required.
- The mod adds a new Death Knight job, distinct from the original Knight and
  the existing Fell Knight job.
- The Milleuda quest assigns Death Knight to Milleuda, not to generic soldiers
  or other authored units. Standalone job availability follows the game's
  normal job-unlock rules.
- The new Death Knight job copies the skills of the existing Fell Knight job.
- Milleuda is recruited as the new Death Knight job after winning the battle.
- During the recruitment battle, Milleuda's Death Knight job level is at least
  4 and she already has skills learned for that class.
- On recruitment, her Death Knight job level resets to 1 and the skills learned
  for the battle are reset. She remains a Death Knight; do not change her to
  the original Knight or existing Fell Knight job.
- This reset is intentional: Milleuda must not join the roster overpowered by
  the job progression and skills used for her boss battle.
- The Milleuda rumor unlocks when the story reaches the Balias Swale
  (Bariaus Valley) battle.
- Activating the rumor activates the side quest and displays Lenalian Plateau
  (Lenalia Plateau) as its world-map destination with the normal blue side-quest
  arrow/marker.
- The player travels to Lenalian Plateau to start the optional recruitment
  battle.
- The recruitment battle has the six-soldier composition above and a
  Milleuda-only victory condition.
- The side quest is intended to occur in the middle of Chapter 2; exact
  game-facing progress values remain unresolved.
- Wiegraf's rescue has its own separate prerequisite: Milleuda must already be
  recruited.

## Non-goals

- Naming a specific Zodiac Stone or inventing its lore mechanism.
- Replacing the soldiers' Knight, Black Mage, or Thief jobs with Death Knight.
- Changing Milleuda's class or appearance in either of her two original
  main-story battles.
- Changing Wiegraf's normal Chapter 1 look into a possessed or dark form.
- Claiming sprite/portrait assets or in-game recruitment work before their
  formats, provenance, and behavior are validated.
- Merging or publishing the feature before the user reviews runtime evidence.

## Technical and provenance constraints

- Keep game memory layouts, native hooks, Mod Studio formats, and filesystem
  concerns outside the core.
- Verify the middle-Chapter-2 story-progress window, character identity,
  original story appearances, duplicate prevention, skill-reset semantics, and
  party persistence before implementation.
- Research how to add the new Death Knight job and produce its black battle
  sprite and matching portrait without copying extracted game files or
  third-party assets into this repository. The WotL mod mentioned by the user
  may be consulted as a reference; do not copy its assets or implementation
  without permission.
- Preserve the existing boundary between authored package tests and in-game
  validation.

## Verification

Automated tests should cover the rumor unlock and side-quest entry conditions,
Lenalian Plateau location, Milleuda boss-only victory condition, soldier
composition, original-versus-side-quest class states, recruitment as Death
Knight, the specified skill reset once its semantics are decided, and the
separate Wiegraf quest prerequisite. Build/package checks do not prove that the
game displays the transformation correctly or persists recruitment.

In-game validation must separately verify both original encounters remain
unchanged, the rumor unlock at the Balias Swale battle, the return to Lenalian
Plateau, transformation dialogue, Milleuda's black Death Knight appearance in
the side quest, victory/recruitment as Death Knight, the skill reset, and the
separate Wiegraf-rescue prerequisite.

## Open questions

- What sourced game-progress values define the middle-of-Chapter-2 availability
  and expiry window?
- What supported native party flow preserves the recruited Death Knight state?

## Death Knight implementation design

The user clarified that Death Knight is functionally equivalent to Fell Knight
but structurally separate—not a global rename. Keep the original Fell Knight
untouched. The side-quest formations assign Death Knight only to Milleuda;
standalone availability uses normal Mod Studio/game unlock rules.

- Copy Fell Knight's job record and combat skillset into an independently
  allocated custom job/skillset, changing the class display name to **Death
  Knight**. Preserve Fell Knight's stats, equipment, and Fell Sword skill
  progression; Milleuda's side quest assigns her the new job directly.
- The source Fell Sword command (JobCommand 39) has actions 165 and 164 plus
  six reaction/support/movement abilities. Table relationships are sourced;
  execution in the target build still requires in-game verification.
- Mod Studio allocates the custom job ID through persistent `Numbers.json`.
  Pass that allocated ID into Milleuda and Wiegraf formation/package creation;
  do not use Knight ID 76 or Fell Knight ID 17 as the custom job ID.
- Provide an optional WotL profile that references its existing Deathknight
  job 165 without redefining it. Standalone mode emits this mod's equivalent
  custom job at the allocated Mod Studio ID, so WotL is not a required
  dependency. The caller selects the profile explicitly; automatic detection
  of installed mods is not assumed.
- The initial `Like: 76` value is only the generic Knight look/JP template
  expected by the current custom-job workflow. It does not satisfy the desired
  black appearance. Keep the black sprite/portrait requirement open until
  original assets and provenance are approved; do not copy WotL Restoration or
  extracted game assets.
- Standalone job availability follows normal Mod Studio/game unlock rules.
  These packages assign the job to Milleuda's authored battle unit; they do not
  assign it to the generic soldiers or other authored units. The Mod Studio
  format does not provide a character-identity `Needs` field.
- The job's separate allocated ID must have its own skill-progression row. The
  existing requirement still applies: Milleuda has learned abilities at job
  level 4+ in her battle and joins at level 1 with that battle progression
  reset. The job definition alone does not implement this state transition.

## Approved Milleuda rumor and dialogue

The following English text was drafted by the lore agent and approved by the
user. Dialogue conveys her return and change to Death Knight; no custom
transformation animation is required.

### Rumor — available when the story reaches the Balias Swale (Bariaus Valley) battle

**Title — A Matter at Lenalia**

**Rumormonger:** “Word of a matter requiring Ramza Beoulve’s attention has come
from Lenalian Plateau. Look there for the blue mark on the map.”

### Lenalia Plateau — pre-battle

**Ramza:** “Milleuda… You died. Yet here you stand.”

**Milleuda:** “I died. I cannot tell you why I have returned. But I know what I
fight for. The nobles still call their hunger law. I will not kneel to it.”

**Ramza:** “Nor should you have to stand alone.”

**Milleuda:** “Do not mistake my cause for an invitation, Ramza Beoulve. I bear
the black armor and name of a Death Knight now. If you would stop me, draw your
sword.”

### Lenalia Plateau — post-battle / recruitment

**Ramza:** “The battle is over. Come with us.”

**Milleuda:** “You would have me fight beside you?”

**Ramza:** “I would have you choose where your blade is turned.”

**Milleuda:** “Then I will come. But do not ask me to forget.”

**Ramza:** “I would not.”
