# WotL Restoration Compatibility Audit

Audit date: 2026-12-20. Read-only inspection; no package files were changed,
executed, installed, or copied into this repository.

## Scope and sources

- Installed package: `C:\Reloaded-II\Mods\WotLCharacters`.
- `ModConfig.json`: `ModId` `WotLCharacters`, name **WotL Restoration**,
  author **Dana Crysalis**, version **3.1.0**. Its description explicitly
  lists the Falls Delita/Ovelia sequence, the Wiegraf/Milleuda sequence,
  chapel events, Bervenia, and Balthier recruitment.
- `Sewer56.Update.Metadata.json`: version `3.1.0`.
- Inspected file inventory in `FFTIVC\tables\enhanced`: only
  `JobData.xml`. In `TableData`: six WotL item-related XML files (accessory,
  armor, item, equip bonus, shield, weapon).
- Relevant package paths observed:
  `FFTIVC\data\enhanced\nxd\ability.en.nxd`,
  `scenarioid.nxd`, `eventid.nxd`, `enhancedbattleevent.nxd`,
  `enhancedworldevent.nxd`, scenario text files, and scripts
  `event513.e`–`event515.e`, `event532.e`–`event534.e`, and `event536.e`.
- Existing project research: [WotL Restoration reference](wotl-restoration.md),
  [requested mod compatibility](mod-compatibility.md), and
  [story recruitment integration](story-recruitment-integration.md).

## Findings

### Ability IDs and Balthier/Piracy

- `JobData.xml` explicitly identifies job **162** as “Sky Pirate (Balthier)”.
  Its edits concern equippable items, not command or ability assignments.
  The package comment says Balthier and Luso are hardcoded by spriteset.
- The installed WotL package has a binary `ability.en.nxd`, but this audit
  did not decode binary NXD records. No text/XML ability or command table
  declaring ownership of ability IDs 359–361 was found in the inspected
  package files. This is **not** evidence that those IDs are unused by the
  package or runtime.
- Independent target evidence already recorded in this repository shows
  native Piracy command **225** references IDs **359–361** (among others),
  and native job 162 selects that command. Thus the Ovelia prototype's reuse
  remains an observed Piracy/Balthier collision, irrespective of whether
  WotL adds another override. WotL compatibility cannot be claimed.
- The installed package contains `enhancedbattleevent.nxd` and
  `enhancedworldevent.nxd`; event/roster behavior is not inferable from the
  filenames alone. This audit did not decode their records or run the DLL.

### Story and roster overlap

- The package's scenario text/event associations previously verified from
  its `ScenarioId` and `ScionFiles` tables are:
  - Zeirchele Falls, Delita/Ovelia and ambush: scenario `9512`, events
    `513, 514, 515`.
  - Zeltennia chapel prayer/attack: scenario `9531`, events `532, 533, 534`.
  - Delita/Ovelia at Bervenia: scenario `9536`, event `536`.
- The corresponding script files exist in the installed package. Presence
  alone does not establish each event's opening/battle/victory role,
  trigger conditions, roster transitions, or interaction with a separate
  recruitment mod. The project currently has research/prototypes for Delita
  and Milleuda/Wiegraf, not validated gameplay implementations.
- WotL's description specifically names Wiegraf mourning Milleuda as Loffrey
  recruits him. This signals a story-content overlap relevant to a future
  Milleuda/Wiegraf feature, but no exact event/roster collision is asserted
  here without decoded records and behavioral testing.

## Compatibility evidence checklist

Status labels: **static** means inspectable data/package composition;
**gameplay** means an observed in-game result with the named combination.
Neither should be represented as the other.

| Target | Static evidence required | Gameplay evidence required |
| --- | --- | --- |
| Ovelia + WotL Restoration | Decode and compare effective ability/action rows, command 36 and Piracy 225 references, table replacement/merge behavior, and relevant event/roster records for each exact package version. Resolve IDs 359–361 collision before any non-experimental compatibility claim. | Separately authorized, isolated run with WotL only and together: Ovelia ability menu/casts, Balthier/Piracy actions, WotL event access, roster state before/after, save/load and retry. Confirm no lost or misrouted skills/events. |
| Ovelia + Harder Story Battles | Verify merged Princess command 36 preserves both mods' intended fields/flags; compare shared `JobCommandData.xml`, IDs/actions, and full-file NXD overrides. | Individual then combined runs: Princess menu/casts and CT, original skills, Balthier if present, battle start and story/retry behavior. |
| Ovelia + FFT Level Scaling | Inspect exact installed version and all table/runtime hooks relevant to unit stats, CT, ability records, and roster/job progression; static non-overlap alone is insufficient. | Individual then combined runs: Ovelia and enemy level/stat scaling, ability CT/effects, learned-state persistence, story battles and save/load. |
| Delita + WotL | Compare exact scenario/event identifiers, scripts, deployment/roster rules, world-map triggers, and battle setup; avoid reusing WotL material absent permission. | Verify recruitment, WotL scenes, deployment, victory/defeat, retry, party restoration, and save/load together. |
| Milleuda/Wiegraf + WotL | Resolve the described Wiegraf/Milleuda/Loffrey sequence against decoded event and roster records; check identifiers and triggers. | Verify both story paths and recruited/guest roster states across relevant battles, retries, and save/load. |

Current result: **no combined gameplay compatibility established** for any
target. The observed Piracy collision is a concrete incompatibility risk, not
a load-order problem that can be dismissed by static command-row composition.
Difficulty Enhanced is outside the requested target set.

## Worktree and PR isolation

At audit time, `git worktree list --porcelain` showed:

| Worktree | Branch | State |
| --- | --- | --- |
| `C:\Users\rsilv\OneDrive\Desktop\dev\fft-mods\fft-story-recruits` | `docs/ovelia-guest-feasibility-research` | clean |
| `C:\Users\rsilv\.local\share\opencode\worktree\4abb42\design-ovelia-ability-ct` | `feature/ovelia-exclusive-skills` | many modified and untracked files spanning Ovelia, Delita, Milleuda/Wiegraf, and compatibility |
| `C:\Users\rsilv\.local\share\opencode\worktree\4abb42\wiegraf-research-fix` | `docs/wiegraf-research-fix` | two modified research/spec files |

No branch or worktree was created, moved, or removed. Do not split the
uncommitted primary worktree by switching branches, resetting, or cherry-picking
from its dirty state. Safe sequence: preserve the current worktree unchanged;
first have its owner identify/commit or otherwise explicitly isolate each
owned file group, then create separate feature branches/worktrees from clean
bases for Ovelia, Delita, and Milleuda/Wiegraf. Keep compatibility research in
its own documentation-only PR (this report belongs with compatibility
documentation); avoid including other agents' edits. Existing documentation
worktrees are not automatically safe destinations: the Wiegraf one is dirty,
and ownership/base-branch intent must be confirmed before using either for a
PR. No publication, push, or PR was performed.
