# Delita Recruitment: Prototype Mapping

Date: 2026-12-20. **Status: research and prototype proposal, not approved game implementation.**

This is the independent Delita front of the approved
[story recruitment design](../superpowers/specs/2026-12-19-story-recruitment-arcs-design.md).
It builds on [the integration research](story-recruitment-integration.md), rather
than reopening its narrative decisions. The accompanying
[prototype plan](../superpowers/plans/2026-12-20-delita-recruitment-prototype.md)
deliberately starts with an offline guest-preservation seam.

## Fixed requirements, not measured game facts

- Add a **distinct** encounter at the start of Chapter 2, after Argath; do not
  replace the original opening or Zeirchele Falls.
- Ovelia escapes before combat and is absent from the battle. Ramza's normal
  party helps AI guest Delita defeat Northern Sky attackers while keeping him alive.
- After victory and dialogue, Delita joins. Report recruitment only after a
  successful roster operation, not merely after showing a join screen.
- Later guest appearances must preserve the existing recruited Delita, without
  another roster entry or resets to equipment, learning, or progression.
- Map, final dialogue, enemy composition/levels/equipment, and rewards are not
  selected by this technical prototype.

The political premise is the owner's authored story addition. No new lore
verification or final dialogue was performed here.

## Evidence baseline and source pointers

The existing compatibility report records Steam Build ID `24304444`, game
version `1.00`, FFTIVC Mod Loader `1.7.5`, and Mod Studio Framework `2.0.7`.
Those are inherited observations, not a new in-game compatibility test.

This front read the supplied **temporary Enhanced executable** and existing
temporary SQLite exports, plus the read-only
[Mod Studio source](https://github.com/Zodi-ark/The-Ivalice-Chronicles-Mod-Studio).
`MS/` below means that source root; line ranges refer to the inspected local
snapshot. No source or game files were copied into this repository.

| Pointer | Relevant evidence |
| --- | --- |
| `MS/mod_studio/event_setup.py:174–224, 421–477` — `FIELDS`, `find_table`, `read_program` | Static executable setup reader and field decoding; used locally. |
| `MS/helper/ModStudioEventSetup/QuestFile.cs:361–411, 988–1165` — `QuestFile`, `ReadEvent` | Manifest identity, setup fields, script and relocation checks. |
| `MS/helper/ModStudioEventSetup/QuestFile.cs:1245–1386, 1574–1764` — `ReadFight`, `UnitsProblems`, `ReadStart`, `ReadConditions` | Victory, protection, protected-unit constraints, and start predicates. |
| `MS/helper/ModStudioEventSetup/Framework.cs:583–627, 1800–1881, 2510–2536` — `HasCharacter`, `ConditionSteps`, battle-rule generation, `WithRows` | Guest-inclusive lookup; start/loss/victory rule ordering; new starts appended after original chains. |
| `MS/mod_studio/side_quests.py:621–629, 1113–1161` — `read_quest_text`, `_units_problems` | Python counterpart of the helper's reader; exercised locally, not the C# runtime. |
| `MS/mod_studio/entd.py:139–153, 318–342` — `BYTE_FIELDS`, `FLAG_FIELDS` | ENTD field positions and flag meanings. |
| `MS/mod_studio/quest_edits.py:549–564, 1292–1301` — `own_units`, party-change constants | Load/save formation isolation; join-screen and silent-join distinctions. |
| `MS/helper/README.md:880–951, 1007–1026, 2188–2208` | Author-reported protection and recruitment tests, including the missing-Delita/instant-loss failure. These are not this project's gameplay results. |

### Target data actually measured

The setup reader found the table **by pattern**, with `887` slots, `713` populated
records, and `9216` deployment-squad bytes. The temporary executable's SHA-256:
`937233f7fe76182a665c487c8802f5cec6662ddd09967e87cd09fb146fc6b5d5`.
This identifies the inspected copy; no instruction address is proposed for patching.

**Event, ENTD encounter, map, world-map place, and character identity are different
ID spaces.** Names in the first column below come from
`MS/data/EncounterNames.txt:290–294, 382`, not from executing those events.

| Tool's encounter label | Event setup key | `EnemyBattle` (ENTD) | `Map` | `BattleRules` | `DeployArea1/2` |
| --- | ---: | ---: | ---: | ---: | --- |
| Chapter 1 — Ziekden Fortress | 78 | 401 | 49 | 25 | 265 / 266 |
| Chapter 2 — Dorter | 118 | 403 | 31 | 39 | 268 / 0 |
| Chapter 2 — Araguay Woods | 121 | 404 | 80 | 40 | 269 / 0 |
| Chapter 2 — Zeirchele Falls | 128 | 405 | 83 | 41 | 270 / 0 |
| Additional Zeirchele Falls entry | 512 | 512 | 83 | 146 | 0 / 0 |

The additional setup entry is **not** evidence of a usable Chapter 2 opening
trigger. Its script, availability, and relation to previously reported
Restoration events `513–515` were not established.

Other narrowly verified/reference-only mappings:

- The existing target `CharaControlId` export maps all `68` rule keys
  `1–52`, `100–103`, `128–139` to the same byte identity. Its inspected
  comments do not name Delita. This verifies rule addressing, **not** his
  persistent character identity.
- `MS/data/SpriteSetNames.txt:37–39` labels sprite sets `4`, `5`, `6` as
  Delita's Chapter 1, Chapter 2/3, and Chapter 4 appearances. A sprite set is
  not a roster-identity declaration.
- `MS/data/JobData.xml:186–188` maps template job `5` (Holy Knight) to
  command `29`; `JobCommandData.xml:817–825` lists actions `155–159` and `45`.
  This verifies a **reference-table pair**, not Delita's target-build entry
  or a reason to change his skills. The separate Legendary Jobs research
  also treats repeated job records cautiously.
- `MS/mod_studio/map_roads.py:85, 88, 98` labels world-map places `9`
  (Dorter), `15` (Ziekden), and `35` (Falls). These are tool reference labels,
  not the map IDs above or verified new insertion points.
- The target `OverrideEntryData` export's inspected rows for encounters
  `401`, `403`, `404`, `405` have zero sprite/job/identity overrides and
  `Present=255`. They do not resolve the inherited ENTD units. Do not use
  those zeros as Delita's identity or job.

**Still unmapped:** Delita's persistent identity and chapter variants, the exact
post-Argath/pre-Dorter insertion boundary, its story-variable values, and the
vanilla Falls roster writes. No numeric values are assigned to these unknowns.
In particular, the shop-availability enum `Chapter2_Start=5` is not evidence
that story variable `110` equals `5`.

## Verified authoring schema and its limits

| Surface | Accepted fields / behavior | Delita consequence |
| --- | --- | --- |
| Quest file | `ModStudioQuests/<folder>/quest.json`; `Format: "Mod Studio side quest"`, `Version: 1`; `Name`, `Flags`, `Battles`, `Events`, `Starts` | Added events/battles/flags use names; the framework allocates numbers. Do not select “free” event IDs. |
| Own battle | `Battles: [{"Name": ..., "Units": "<file>.entd"}]`; file exactly `640` bytes = `16 × 40` | Author original unit data; do not commit an extracted encounter as a fixture. |
| Battle event | `Battle.Units`, `Start`, `Won`; omit `WonWhen` for all enemies defeated; `Protect` is a **1-based slot** `1–16`; `Lost` required with protection | Proposed custom battle uses all-enemies victory and the chosen Delita slot as `Protect`. No boss-only shortcut. |
| Objective | `Battle.Objective`, 1–64 characters; start scene's `ObjectiveInScript` lists the display operand immediately after opcode `0x78` | Proposed wording: `Defeat all enemies! Delita must not fall.` The list must be generated from the authored script, never guessed. |
| Protected unit | Nonzero sprite; unique rule-addressable unit ID; byte `24 & 0xC0 == 0x80`; byte `1 & 0x08 == 0` | Always present, never random, **Load Formation off**. A protected slot cannot simply load the already-recruited unit through this schema. |
| Battle setup | `Map`, `Weather`, `Arrangement`, `Night`, `Music1/2`, `DeployArea1/2`, `Portrait`, `PortraitUnit`, `SceneUnits`, `RamzaRequired`, `AfterEvent`; battle units come from `Battle.Units`, not setup `EnemyBattle` | Normal party deployment and required Ramza have a schema surface. Actual deployment/AI must still be tested. |
| Scene setup | Additionally permits `EnemyBattle`; `Setup.NextEvent` names another event **of this quest**, not a vanilla numeric event | Ovelia's pre-combat scene can chain to a new battle, but this field alone cannot insert it between original numeric events. |
| Starts | `Place`, `When`, `Event`, `Passing: "Waits" \| "Stops"`; conditions are `Variable` + `Is/AtLeast/AtMost`, own `Flag` + `Is: 0/1`, or `Character` | Source calls variable `110` story progress; the required opening values remain unmeasured. `Stops` is travel behavior, not a guaranteed chapter-transition callback. |
| Deployment | Optional `Battle.Deploy`: one/two areas; `Squares`, `Units` (1–5 per area), `Facing`, optional `Upper` | Supports a party formation concept; final map/squares remain a separate authoring/balance decision. |
| Recruitment | Unit byte `1`, `JoinAfterEvent=0x10`; party changes `DisplayConditions 7`, wait task `56`; legacy `CallFunction 1` is a silent join | This is a candidate native join path, not a success acknowledgement or duplicate guard. Full-roster/cancel behavior needs verification. |

`LoadFormation=0x08` and `SaveFormation=0x01` share ENTD byte `1`.
Turning both off is the tool's own-unit construction pattern, not proof that
all subsequent vanilla scripts leave a recruited roster record untouched.
Likewise, the generic `control` bit at byte `24`, mask `0x08`, is documented
as a field, but this front has not measured its polarity for Delita's AI.

Two integration limits are now concrete:

1. `Framework.WithRows` appends starts **after** original world-map chains.
   A start at Dorter cannot be assumed to preempt its original story event.
   The framework also deliberately prevents side quests from changing story
   progress. Do not replace the original chain or advance progress to force entry.
2. `Framework.HasCharacter` scans `54` units and also accepts a carried identity.
   `{"Character": ...}` is not a proved “recruited, currently in roster” test.
   A quest-completion flag alone also fails if Delita was dismissed.

## Local probe executed

**Yes: an in-memory schema probe ran with Python `3.15.2`.** It imported the
read-only Python reader with `-B` (no reference-tree bytecode writes). It did
not load the game, invoke the helper DLL, or run an event.

The original fixture contained a zero-initialized `640`-byte block with only
`[0]=128`, `[24]=0x80`, `[32]=128` set. These are **synthetic generic-unit
fields**, not an extracted unit or Delita mapping. `Starts=[]` deliberately
made it untriggered. The three scene stubs were original terminal bytes,
not playable scenes.

For reproduction, set `MOD_STUDIO_SOURCE` to the authorized source root, then
run the following from a separate temporary `delita-front` directory:

```powershell
@'
import copy, json, os, sys
sys.path.insert(0, os.environ["MOD_STUDIO_SOURCE"])
from mod_studio import side_quests as sq
m = {
    "Format": "Mod Studio side quest", "Version": 1, "Name": "Original schema probe",
    "Flags": [], "Battles": [{"Name": "probe units", "Units": "probe.entd"}],
    "Events": [
        {"Name": "probe battle", "Setup": {"Map": 116, "RamzaRequired": 1},
         "Battle": {"Units": "probe units", "Start": "probe start", "Won": "probe won",
                    "Protect": 1, "Lost": "probe lost",
                    "Objective": "Defeat all enemies! Protect the guest."}},
        {"Name": "probe start", "Script": "start.e", "ObjectiveInScript": [1]},
        {"Name": "probe won", "Script": "won.e"},
        {"Name": "probe lost", "Script": "lost.e"}],
    "Starts": []}
u = bytearray(640)
u[0], u[24], u[32] = 128, 0x80, 128
files = {"probe.entd": bytes(u), "start.e": bytes([0x78, 8, 0xDB]),
         "won.e": bytes([0xDB]), "lost.e": bytes([0xDB])}
def parse(doc, content):
    return sq.read_quest_text(json.dumps(doc), lambda n: content[n], folder="original-probe")
q, errors = parse(m, files)
assert q is not None and not errors, errors
assert q.events[0].battle.won_by == sq.ENEMIES
for edit, text in (
    (lambda b: b[:-1], "not 640"),
    (lambda b: bytes(640), "empty place"),
    (lambda b: b[:1] + bytes([b[1] | 8]) + b[2:], "Load Formation"),
    (lambda b: b[:24] + bytes([0xC0]) + b[25:], "isn't always"),
    (lambda b: b[:40] + b[:40] + b[80:], "shares its unit ID")
):
    bad = dict(files, **{"probe.entd": edit(files["probe.entd"])})
    q, errors = parse(m, bad)
    assert q is None and any(text in e for e in errors), errors
bad = copy.deepcopy(m)
bad["Events"][1]["Setup"] = {"NextEvent": 128}
q, errors = parse(bad, files)
assert q is None and any("not a number" in e for e in errors), errors
print("schema assertions: 7 passed; no event executed; no files written")
'@ | python -B -
```

Expected final line is the printed line above; all assertions must pass.
The actual initial run printed one PASS per case and
`schema assertions: 7 passed; no event executed; no files written; Python 3.15.2`.
This proves **reader acceptance/rejection only**. Map `116` is the tool's
reference test arena, not the chosen recruitment location.

For the static setup probe, `event_setup.read_program(ENHANCED_EXE_COPY)`,
`event_setup.values(program.records[event])` reproduced the table above.
Read-only SQLite query `SELECT Key, Unknown8 FROM CharaControlId` verified
the 68 self-mapped rule keys. No new PAC extraction was performed.

## Smallest next prototype: roster snapshot → guest intent

Proposed, **not executed here**: an original temporary fixture and pure function
test one seam without pretending to solve native insertion:

```text
tagged roster snapshot + logical identity + isolation capability
  -> guest plan, recruited-membership answer, ZERO roster writes
```

Use symbolic identity `story:delita`, invented record keys/items/skills, and
explicit `Recruited` / `GuestOnly` tags. These tags are fixture facts, **not**
known native flags or slot offsets. When a recruited entry exists, an isolated
battle appearance may be planned only as a temporary unit with load/save
formation and join-after-event all disabled; the original record remains
unchanged. Unknown isolation capability fails closed. Multiple recruited
records produce a conflict, never automatic deletion or merging.

The [plan](../superpowers/plans/2026-12-20-delita-recruitment-prototype.md)
specifies original fixture values, exact temporary files, signatures, tests,
and expected commands. A passing fixture proves a preservation contract, not
that vanilla Falls can implement it.

## Bounded next actions and gameplay gates

| Unresolved seam | Next bounded action | Evidence needed before game implementation |
| --- | --- | --- |
| Chapter 2 opening insertion | Follow the target setup chain starting at event `88` (measured `NextEvent=89`, `AfterEvent=0x81`) through the opening; inspect the corresponding already-authorized event scripts and Dorter's world-map chains before event `118`. | Exact original sequence, progress values, and a supported once-only handoff that returns to it unchanged. If a place start is too late, record that result; do not replace the sequence. |
| Persistent Delita identity | Read inherited ENTD entries for encounter `405`, their target overrides, and the Falls scripts `128–136`; compare their uses of identity with a controlled roster snapshot. | Identity-to-roster mapping, recruited-vs-guest predicate, and every create/remove/write-back operation relevant to the reappearance. Sprite/job equality is insufficient. |
| Native preservation | Apply the temporary-fixture contract to **one** measured Falls guest path in an explicitly approved disposable gameplay test. | One existing Delita before/after, unchanged unrelated records and preserved state; temporary appearance removed without a second persistent entry. Both flags off alone is insufficient evidence. |
| Recruitment confirmation | Inspect the native join result around `DisplayConditions 7`; test free-space, full-roster and cancellation outcomes. | Commit a proposed `delita recruited` flag only after confirmed roster membership. Keep battle completion separate from recruitment; never unlock Ovelia from a guest-only match. |
| Final encounter | After these seams and a concrete game design/plan are approved, author original scenes/units and review map, formation and balance. | No extracted fixture/third-party dialogue; Ovelia absent at combat start; normal party plus AI Delita; survival loss before all-enemies victory. |

If authorized target ENTD/scripts/world-event rows are not available, request
that **specific** material or a controlled test; do not restart general tool
research. No runtime framework, per-unit skill hook, dependency, or speculative
address is needed for the offline slice.

Gameplay acceptance remains entirely unrun:

- [ ] Start immediately after Argath at the Chapter 2 opening, exactly once;
  original opening and later Dorter/Araguay/Falls remain in order.
- [ ] Escape scene finishes before combat; Ovelia has no battle slot.
- [ ] Ramza's normal party deploys; Delita is AI-controlled and present at start.
- [ ] Delita's defeat loses even if the final enemy falls in the same resolution;
  surviving Delita plus all attackers defeated wins.
- [ ] Victory dialogue and a successful join create one recruited Delita;
  failure/full-roster/cancel do not falsely mark recruitment.
- [ ] Falls reappearance, retry, save/reload and replay preserve roster count,
  stable identity, learned abilities, JP, equipment, stats and unrelated units.
- [ ] Ovelia's prerequisite is true only for Delita recruited **and still present**,
  including when he is not deployed; guest-only/dismissed states fail it.

Only this document and its paired plan are owned by this front. Common
research, specs, changelog, Ovelia work and implementation directories remain
untouched. No build/unit-test suite, game deployment, or gameplay success is
claimed.

Document checks actually run: `git diff --check` produced no errors; an inline
`python -B -` check verified both files' UTF-8, final newline, whitespace,
fence balance, JSON example, all six relative links, and absence of machine
paths. It also re-executed the exact documented schema probe successfully.
`git status --short --branch` showed the two new owned documents alongside
other agents' changes; none of those other paths was staged or modified here.
