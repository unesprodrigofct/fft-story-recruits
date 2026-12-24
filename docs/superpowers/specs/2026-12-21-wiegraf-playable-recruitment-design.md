# Wiegraf Playable Quest and Recruitment Design

## Intent

Complete the Wiegraf rescue from the existing tavern-rumor entry through a
successful, optional recruitment, so the whole player-facing flow can be
verified before the feature branch is merged.

## Approaches

- **Use the game's native quest-battle and joining flow (selected):** keep the
  existing Mod Studio battle event, let its normal loss handling retry the
  battle, and mark Wiegraf's quest battle unit to join after the victory event.
  This uses the game's own New Party Member screen and full-party replacement
  prompt instead of writing roster state directly.
- **Implement custom retry and roster changes:** add custom events or memory
  integration to replay the battle and mutate the roster. This duplicates
  behavior the game already provides and introduces unverified state changes;
  it is not selected.

## Player-facing flow

1. The Wiegraf quest is gated on Milleuda already being recruited. This is
   separate from the gate that unlocks Milleuda's rumor.
2. Selecting the quest starts a playable battle, not a story-only event. The
   team is Ramza, recruited Milleuda, and guest Wiegraf versus four
   Archaeodaemons.
3. Ramza and Milleuda load their current roster state into the battle and save
   it back afterward, preserving levels, equipment, and skills. Wiegraf is an
   allied, uncontrolled White Knight guest at job level 4 with his class skills
   available. Use his Chapter 1 sprite, set 32.
4. Spread the four demons across valid enemy-side tiles, face both teams toward
   one another, and place Wiegraf nearer to the demons than in the old
   formation.
5. The player wins by defeating all four Archaeodaemons. Wiegraf remains a
   protected allied guest and is not player-controlled.
6. If the player loses, use the quest battle's normal `Lost` event and the
   game's standard retry behavior. Do not set quest completion or recruitment
   state on this path.
7. After victory, use the game's native party-change flow to ask whether
   Wiegraf joins. If the party is full, use the native replacement choice. A
   successful join recruits Wiegraf; declining or not making room leaves him
   unrecruited. Do not directly edit the persistent roster or hard-code
   Framework-owned event/flag IDs.
8. Include dialogue before and after the battle.
9. Wiegraf's temporary guest job progression resets on recruitment so he does
   not retain the boosted guest state.
10. The Wiegraf rumor explicitly says that he survived the events at Belias and
    is now in danger. Ramza's pre-battle dialogue confirms that the party
    learned Wiegraf was still alive and in danger; this connects his survival
    after Belias to the rescue and closes that story arc.

## Reported runtime bugs

- The encounter was entered as a story event instead of a playable battle.
- Defeating Wiegraf froze the game without showing Game Over.

These reports have not been reproduced against a confirmed build. Investigate
the launch flow and defeat/loss path separately; do not claim either fixed
without in-game verification.

## Technical direction

The read-only Mod Studio reference documents `Protect` / `Lost` handling as
the normal battle-loss flow, after which the game starts over. It documents
`Join After Event` on a battle-owned unit as using the game's New Party Member
screen when the victory scene ends, including the full-party dismissal choice.
The ENTD reference maps that unit property to byte 1, mask `0x10`. The current
unit definition encoder does not expose this bit, so the next implementation
must add it explicitly and test preservation of the other unit flags.

The existing `RecruitmentQuestProgress` model remains a state contract:
victory can complete the quest, while recruitment is confirmed only after a
successful party change. It must not be wired to a guessed event or roster
signal. The native party-change flow owns the actual in-game membership.

No extracted game bytes or third-party scripts are to be copied into the
package. The project may author original, minimal event content needed for the
win/loss/recruitment flow. Keep test/build evidence separate from in-game
validation.

## Scope

- Add the Wiegraf join-after-event behavior to the authored formation and
  victory event, preserving the native party-change flow.
- Launch an actual playable battle and investigate both reported runtime bugs.
- Keep normal game retry behavior on battle loss.
- Add focused tests for the ENTD join flag, win/loss/recruit references, native
  recruitment configuration, and package preflight; run the full solution
  tests and build.
- Prepare a local package for controlled runtime verification before merge.

## Non-goals

- Custom battle retry, direct persistent-roster writes, or speculative memory
  hooks.
- New game assets, maps, or copied third-party content.
- Claiming runtime behavior is verified based on package tests alone.
- Keeping the old five-Archaeodaemon composition.
- Deploying to or modifying the installed game without the user's explicit
  authorization.

## Validation boundary

Automated checks can prove the authored ENTD bit, manifest references, and
package consistency. They cannot prove Framework loading, the native retry
and party-change screens, or saved recruitment in-game. Runtime validation
requires an approved local deployment/test procedure and must be reported
separately from unit/integration tests.

## Approved Wiegraf rumor and dialogue

The following English text was drafted by the lore agent and approved by the
user.

### Rumor — available after Milleuda has joined

**Title — A Knight in Peril**

**Rumormonger:** “Wiegraf Folles, the White Knight, survived the events at
Belias—but now he is in grave danger. If you mean to reach him, waste no time.”

### Wiegraf Rescue — pre-battle

**Wiegraf:** “Ramza. Milleuda. I did not expect you.”

**Ramza:** “We heard you were still alive—and in danger.”

**Wiegraf:** “You heard rightly. Those creatures have me cornered.”

**Milleuda:** “Then stop wasting breath, Wiegraf. We’ll clear a path.”

**Wiegraf:** “So be it. Stand ready!”

### Wiegraf Rescue — post-battle / recruitment

**Wiegraf:** “The way is clear. For now.”

**Ramza:** “Come with us, Wiegraf. You need not face this alone.”

**Wiegraf:** “I have little cause to trust a Beoulve.”

**Milleuda:** “Nor I. Yet here we stand.”

**Wiegraf:** “You ask me to fight beside you—not forget what was done.”

**Ramza:** “I ask only that you judge us by what we do next.”

**Wiegraf:** “Then I will come. But if your purpose strays from justice, I will oppose you.”
