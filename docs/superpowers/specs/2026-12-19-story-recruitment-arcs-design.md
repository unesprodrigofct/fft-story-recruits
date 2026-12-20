# Story Recruitment Arcs: Delita, Milleuda, Ovelia, and Wiegraf

- Date: 2026-12-19
- Status: Approved for research and planning; implementation remains gated on technical verification and separate approval
- Scope: Narrative and gameplay design for the five-character campaign roster (Ramza, Delita, Milleuda, Ovelia, and Wiegraf) in FFT: The Ivalice Chronicles.

## Intent

Extend the original campaign with story-consistent recruitment opportunities for Delita, Milleuda, Ovelia, and Wiegraf, completing the intended five-character roster with Ramza. Keep the events in the campaign flow and make the player's actions—not automatic roster insertion—the cause of recruitment. The repository's implementation is still unapproved and code-free; this document approves no C# project, game hook, asset, or runtime dependency.

## Goals

- Recruit Delita through a new ambush battle at the beginning of Chapter 2.
- Let the player optionally recruit Milleuda by returning to the place where she was defeated.
- Preserve relevant sibling dialogue between a recruited Milleuda and Wiegraf during their normal boss encounter.
- Gate Ovelia's later recruitment event on Delita having already been recruited; this is a progression prerequisite, not a direct narrative connection between the two.
- Complete the campaign recruitment arcs for Ramza, Delita, Wiegraf, Ovelia, and Milleuda.
- Keep the original story's political stakes and character roles legible.
- Verify event locations, ordering, and integration feasibility before implementing any game-specific trigger.

## Non-goals

- Replacing or removing original campaign events, battles, or CPU-guest appearances.
- Making Milleuda's return battle automatic or permanently missable before the end of Chapter 2.
- Inventing event IDs, map coordinates, dialogue opcodes, or roster-persistence behavior without evidence.
- Reusing or bundling WotL Restoration assets, scripts, or dialogue.
- Claiming playability before in-game verification.

## Approaches

1. **Integrate the additions into the original campaign flow — selected.** Delita's ambush occurs at the beginning of Chapter 2; Milleuda's optional return event is unlocked by story progress and started by revisiting her defeat location. This best preserves the FFT campaign feel, but depends on verified event integration points.
2. **Place the recruitment battles in a separate menu or standalone flow.** This isolates the additions from original story triggers, but makes the events feel less like part of the campaign and does not match the requested revisitable location.

The first approach is selected. Research must establish whether the current game's supported formats and loader integrations can safely realize each trigger. If not, return with evidence and alternatives before changing the intended player experience.

## Delita arc

### Placement and premise

- The new encounter is at the very beginning of Chapter 2, following the end-of-Chapter-1 events after the battle against Argath.
- Delita is with Princess Ovelia when soldiers of the Order of the Northern Sky ambush them. The attackers are acting under direct orders from Duke Larg.
- During the ambush, Ovelia escapes before the battle begins. Delita remains behind to hold off the attackers; she is not a battle unit in this encounter.
- The political motive, as requested: Larg and Dycedarg seek Ovelia's death to eliminate the legitimate heir supported by Goltanna, consolidate Larg's power over the child-prince Orinas, and advance the political conflict that becomes the War of the Lions.
- Ramza's normal party intervenes in a battle to help Delita. Delita is a guest unit; Ovelia is not in the battle. Delita is recruited after the battle, using the familiar FFT story-battle convention.
- The battle objective is to defeat the enemy formation and keep Delita alive as a guest unit.

### Dialogue intent

The arc needs dialogue that establishes the danger to Ovelia, her escape, Delita's choice to stay behind, and the political nature of the attack. Delita and Ramza are friends and both want to protect the princess; their friendship and shared goal motivate Delita joining Ramza after the battle. Dialogue must not erase Delita's independent aims or prematurely resolve their conflict.

The enemy formation is to be researched and balanced for the beginning of Chapter 2, using soldiers of the Order of the Northern Sky. Exact lines remain to be written and reviewed as a separate narrative pass; do not infer a permanent allegiance beyond the requested recruitment. After the battle, Delita accepts joining the roster following dialogue.

## Milleuda arc

### Unlock and optional return

- Balias Swale (Bariaus Valley in the classic PS1 translation) is the eighth Chapter 2 battle, immediately after Mustadio is recruited in Goug Lowtown (Goug Machine City).
- After the Agrias battle at Balias Swale, the optional Milleuda event becomes available.
- Availability persists through Chapter 2 and closes when Chapter 2 ends.
- The event does not start automatically. The player must revisit Lenalian Plateau (Lenalia Plateau in the classic PS1 translation), where Milleuda was defeated, to initiate the recruitment battle.
- Milleuda has returned to life and become a Death Knight. Her former green outfit is now black.
- Recoloring her sprite also requires recoloring her dialogue portrait to the same palette, so the visual change stays consistent in battle and story scenes.
- The recruitment event must include a substantial, character-focused dialogue revealing her return and transformation; it must not be only an encounter prompt followed by combat.
- The recruitment battle's opposing force is six soldiers: 3 Knights, 2 Black Mages, and 1 Thief (Ladino). Their levels and equipment should be appropriate to this point in Chapter 2. Black uniforms are the requested visual direction for these soldiers, pending confirmation of what original assets/formats can be safely used.
- Milleuda is the enemy boss in this battle, facing Ramza's group alongside the six soldiers.
- The battle ends in victory when Milleuda is defeated; the remaining soldiers need not all be defeated.
- After the battle, Milleuda's dialogue makes her decision clear and she accepts joining the roster automatically.

### Dialogue intent

The return scene should make the transformation emotionally and narratively meaningful. The contrast between her former green clothing and its new black appearance should help communicate that she has come back changed. Milleuda remembers everything about her former life and death, but now sees the world differently. She recognizes the threat posed by the demons connected to the Zodiac Stones and believes her brother Wiegraf will be possessed by Belias. She joins Ramza's cause as an anti-hero and pragmatic ally because she believes it is the only way to save the world, not because she has become Ramza's friend. This can be compared to Orlandeau's pragmatic alliance in broad narrative function, without assuming their personalities or stories are the same.

The scene should establish what she wants now and why she accepts recruitment, without reducing her transformation to a cosmetic change.

One of the Zodiac Stones directly resurrects Milleuda; becoming a Death Knight is a consequence of that return. The exact stone and technical/lore mechanism are unspecified and must be researched rather than invented. Research must verify the canonical name and timing of Wiegraf's possession and keep the user's story addition distinct from established game facts.

### Wiegraf dialogue continuity

If Milleuda has been recruited, she must exchange story dialogue with her brother Wiegraf during the game's normal boss encounter with him. This is dialogue continuity within that encounter, not a new battle or an alteration of Wiegraf's boss role. If she was not recruited, the original encounter proceeds without Milleuda's additional lines.

Exact dialogue wording and its placement within the encounter remain to be authored and verified. No line should imply a changed canonical event outcome unless separately approved.

## Shared player-facing rules

- Recruitment follows the respective battle; it must not report success if the game-side roster operation did not succeed.
- The optional Milleuda event must be reachable repeatedly while its Chapter 2 window is open, subject to normal game state, without producing duplicate characters or resetting existing character state.
- Existing original campaign appearances must not create duplicate Delita or Milleuda entries or silently erase learned abilities/equipment. The technical identity and persistence strategy is an implementation research gate, not settled by this narrative design.
- Universal guest identity rule: if any story event presents a character as a guest when that character is already in the roster, do not create a duplicate roster entry or overwrite/reset the existing character; keep the existing roster entry intact. The character may still appear in the event battle as required. The supported game-side way to enforce this remains a research gate.
- Missed Milleuda window behavior is explicitly limited: after Chapter 2 ends, the optional event is no longer available. No later recovery route is included in this scope.
- Ovelia's recruitment event must not activate unless Delita has been recruited and is in the roster. Delita must not need to be deployed in the battle formation unless the escort battle requires him. The Ovelia event is not directly connected to Delita's recruitment story; this is a progression prerequisite.

## Verification and research gates

Before implementation:

1. Verify the Chapter 2 opening insertion point relative to the Argath conclusion and the original Delita/Ovelia scenes.
2. Verify the original campaign sequence around Goug Lowtown, Mustadio, Balias Swale, Agrias, Lenalian Plateau, and Chapter 2's end.
3. Identify supported event/battle formats and stable integration mechanisms for campaign insertion and revisitable map triggers.
4. Verify the canonical Wiegraf boss encounter and a safe, conditional place for Milleuda's sibling dialogue.
5. Research roster identity/persistence and guest-to-playable transitions for both characters.
6. Verify supported sprite and dialogue-portrait formats and a consistent recoloring workflow; do not commit extracted game assets or unapproved third-party assets.
7. Confirm the Northern Sky/Larg/Dycedarg political premise against trusted references, keeping user-requested story additions distinct from sourced game facts.

Record sources, game version, uncertainty, and test status. Do not copy third-party event files or dialogue. If any required trigger cannot be supported, return with the evidence and a player-facing alternative for approval.

## Out of scope pending follow-up design

- Final dialogue script, exact lines, voice/text presentation, and localization beyond the project's documented English content direction.
- Delita's enemy unit composition (research and balance it), battle map, and rewards. Milleuda's enemy composition is specified above; her battle objective, map setup, and rewards are still open.
  - Unrelated job, equipment, AI, level, and progression changes; the three Ovelia-specific magic skills below are in scope.
- Recruitment recovery after Chapter 2.

## Wiegraf arc after Belias

After Belias is defeated, Wiegraf is freed from possession and returns to his White Knight identity/job. Completing his recruitment side quest brings him into the roster. The user reports that White Knight has only one skill in the game: **Hallowed Bolt**. Wiegraf therefore uses the class's existing skillset, with no special skill restriction requested. The skill name is user-confirmed; its game ID remains a technical research item. The visual direction is specifically to use Wiegraf's Chapter 1 sprite to distinguish him from the possessed form, subject to format and asset-workflow research. Other abilities and progression remain unspecified.

The Wiegraf side quest activates only if Milleuda has been recruited and is in the roster; she need not be deployed in the battle formation. After Belias is defeated, a new optional location/event appears on the map for the player to start the quest. Belias's spirit sends five demons—his allies from the battle—to kill Wiegraf. The battle party is Ramza and Milleuda, with Wiegraf as a guest unit; the normal party is not included. Victory requires defeating all five demons while keeping Wiegraf alive. After the battle, a character-driven exchange provides closure to Milleuda and Wiegraf's story, and Wiegraf accepts joining the roster as a White Knight. The scene must not treat possession as erasing Wiegraf's responsibility.

## Ovelia recruitment arc

Ovelia's recruitment uses the optional escort event after Lionel. Delita is the only player-controlled party member and Ovelia is controlled by the game's AI, following the existing foundation proposal. The objective is to keep Ovelia safe and escort her to the exit; the mission fails if she is defeated. After victory, Ovelia accepts joining the roster following dialogue. The battle will be recreated independently, using WotL Restoration only as general inspiration for the escort concept; its exact enemy composition will be researched and authored independently. No scripts, dialogue, assets, or other files will be copied. The exact trigger and battle implementation require technical research.

The event has a hard progression prerequisite: Delita must have been recruited and be in the roster. The escort battle uses Delita as the only player-controlled unit. The Ovelia event is not directly connected to Delita's recruitment story; without Delita having joined earlier, the event does not activate. Milleuda is not a prerequisite for Ovelia's event.

### Ovelia-exclusive magic skills

In addition to her existing skills, Ovelia receives three exclusive variants based on White Mage spells:

| Source skill | Ovelia-exclusive name | Intended effect |
| --- | --- | --- |
| Holy | **Royal Radiance** | Holy damage |
| Curaga | **Crown's Grace** | Powerful healing |
| Arise | **Regal Rebirth** | Revive a KO'd unit at full HP |

These are separate Ovelia-only skills, not edits or renames of the original White Mage skills. Their casting times should be shorter than those of the source skills, and only Ovelia's variants receive that adjustment. Exact cast-time values are left for research and balance testing. Technical feasibility—including creating separate skill entries and applying character-specific cast times without changing the originals—must be verified before implementation.
