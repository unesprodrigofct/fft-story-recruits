# Delita Recruitment Prototype Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking. Execute inline; do not spawn additional agents for this front.

**Goal:** Prove an original, offline guest-preservation contract for Delita, without writing game events, touching saves, or claiming native recruitment works.

**Architecture:** A temporary fixture runner takes explicitly tagged roster snapshots and returns an intent with zero roster writes. A separate temporary schema regression exercises the existing read-only Mod Studio reader. Neither is a production adapter, runtime framework, or approved game implementation.

**Tech Stack:** Existing Python standard library (`json`, `unittest`, `copy`) for disposable research probes only; the inspected interpreter is `3.15.2`. No repository Python tooling, package installation, C# project, or runtime dependency is introduced.

**Spec:** [Approved story recruitment arcs](../specs/2026-12-19-story-recruitment-arcs-design.md), especially Delita and shared guest-identity rules. Read the [concrete technical mapping](../../research/delita-recruitment-prototype.md) before execution.

## Global Constraints

- **Approval:** This plan is a proposal. The story spec approves research and planning, not this plan's execution or a playable mod. Obtain explicit prototype approval first; gameplay implementation requires a separate approved concrete design/plan.
- “Recruitment follows the respective battle; it must not report success if the game-side roster operation did not succeed.”
- “Existing original campaign appearances must not create duplicate Delita or Milleuda entries or silently erase learned abilities/equipment.”
- “Universal guest identity rule: if any story event presents a character as a guest when that character is already in the roster, do not create a duplicate roster entry or overwrite/reset the existing character; keep the existing roster entry intact.”
- “Inventing event IDs, map coordinates, dialogue opcodes, or roster-persistence behavior without evidence” remains a non-goal.
- Do not replace the original campaign opening/Falls, change skills, add a per-unit skill hook, install dependencies, deploy, commit, or push.
- No copied event scripts, ENTD blocks, saves, memory dumps, third-party files, or machine paths enter Git. Product implementation remains unapproved; the probe is not a choice of product language/runtime.

## Review Focus

1. A guest-only presence must not answer “recruited and in roster”; test `test_guest_only_is_not_recruited`.
2. An existing recruit may have arbitrary learned/equipment/state fields; preserve the entire input, not a selected subset; test `test_input_unchanged_including_unknown_fields`.
3. A repeated/reloaded request must not create another record; test `test_repeat_is_identical` and `test_json_roundtrip_is_identical`.
4. Two recruited matches are a conflict, not permission to merge/reset/delete; test `test_duplicate_recruits_fail_closed`.
5. A schema-valid temporary unit is not proof of a safe native guest path; unknown isolation must return unsupported; test `test_unknown_isolation_fails_closed`. Keep native verification out of success claims.

---

## Scope and exact file ownership

**Current front:** only
`docs/research/delita-recruitment-prototype.md` and this plan.
Do not edit common research/spec/changelog/agent files, Ovelia work,
`src/`, `data/`, `tests/`, `scripts/`, or `packaging/`.

**Proposed execution after approval:** set `DELITA_PROBE_DIR` to the dedicated
temporary `delita-front` subfolder under the supplied inspection directory.
The following are **temporary paths, not proposed repository additions**:

| File relative to `DELITA_PROBE_DIR` | Responsibility |
| --- | --- |
| `roster-cases.json` | Original synthetic roster seed and test vectors; no game IDs/data. |
| `test_guest_seam.py` | Ten standard-library unit tests for the single preservation seam. |
| `guest_seam.py` | One pure policy function; no filesystem, process, game, or memory APIs. |
| `schema_probe.py` | Original seven-case schema regression from the linked research document. |

No solution/project files are needed. No packaging or installed-game file is
owned. Use `python -B` throughout so importing the external reader cannot write
`__pycache__` into the reference tree.

## Task 1: Original guest-preservation fixture

**Files:** Create temporary `roster-cases.json`, `test_guest_seam.py`, `guest_seam.py`.

**Interfaces:**

- Consumes: `guest_plan(roster: list[dict], identity: str, isolated_guest: bool | None) -> dict`.
- Produces: `status` (`Planned`, `Conflict`, `Unsupported`), `recruited`
  (bool), `roster_key` (string or null), `roster_writes` (always an empty list),
  and `guest_flags` (the three false flags below for `Planned`, otherwise null).
- `identity` is the original symbolic string `story:delita`, **not** a native
  identity. Snapshot records have unique `key`, `identity`, `membership`
  (`Recruited` or `GuestOnly`), and an opaque JSON `state`.
- Matching means exact identity plus `membership == "Recruited"`. More than
  one match returns `Conflict`, `recruited=false`, `roster_key=null`; do not
  repair the input. Otherwise report the single match's key/membership.
- `isolated_guest is not True` returns `Unsupported` with no guest flags,
  including when no recruit exists. Fixture capability `True` is an assumption
  under test, not a measured runtime capability.
- With no conflict and capability `True`, return `Planned` and
  `guest_flags={"load_formation": false, "save_formation": false, "join_after_event": false}`.
  Never create/update/remove a roster entry. Guest-only records are not promoted.

- [ ] **Step 1: Write the original fixture.**

Use format `fft-story-recruits.delita-guest-seam`, version `1`, with this seed:

```json
{
  "key": "fixture-delita-001",
  "identity": "story:delita",
  "membership": "Recruited",
  "state": {
    "level": 13,
    "experience": 47,
    "job": "fixture-job",
    "jp": 127,
    "learned": ["fixture-skill-A", "fixture-skill-B"],
    "equipment": ["fixture-item-A"],
    "bravery": 61,
    "faith": 53,
    "unknown_extension": {"sentinel": [9, 2, 7]}
  }
}
```

The fixture root contains `format`, `version`, `seed`, and `cases`.
Each case has `name`, `roster`, `isolated_guest`, `expected_status`,
`expected_recruited`, `expected_key`. In `roster`, the string `"seed"` resolves
to a deep copy of the seed; literal records are copied unchanged. Define:

| Case | Roster | Capability | Expected status / recruited / key |
| --- | --- | --- | --- |
| `absent` | `[]` | true | Planned / false / null |
| `guest-only` | A literal `fixture-guest-001`, `story:delita`, `GuestOnly`, state `{}` | true | Planned / false / null |
| `recruited` | `["seed"]` | true | Planned / true / fixture-delita-001 |
| `recruited-and-guest` | Seed + the guest-only record | true | Planned / true / fixture-delita-001 |
| `unrelated` | Seed + literal `fixture-other-001`, `story:other`, `Recruited`, state `{"sentinel":17}` | true | Planned / true / fixture-delita-001 |
| `duplicate` | Seed + seed copy with key `fixture-delita-002` | true | Conflict / false / null |
| `unsupported` | `["seed"]` | null | Unsupported / true / fixture-delita-001 |

- [ ] **Step 2: Write the ten failing tests.**

Tests `test_absent_is_not_recruited`, `test_guest_only_is_not_recruited`,
`test_recruited_is_preserved`, `test_recruited_plus_guest_uses_existing_key`,
and `test_unrelated_record_is_preserved` assert the corresponding fixture
result, empty `roster_writes`, and exactly the three false guest flags.

`test_duplicate_recruits_fail_closed` asserts the duplicate result, null
guest flags, and no writes. `test_unknown_isolation_fails_closed` checks the
unsupported vector and repeats it with capability `False`; both produce no
guest flags/writes. It also checks an empty roster with capability `None`
returns `Unsupported`, `recruited=false`, and no key.

`test_repeat_is_identical` calls twice against the same recruited snapshot and
asserts identical outputs and unchanged record count/key/state.
`test_json_roundtrip_is_identical` round-trips that snapshot through
`json.loads(json.dumps(...))` and asserts identical output. This is **not**
game save/load verification.
`test_input_unchanged_including_unknown_fields` deep-copies each vector before
calling and asserts recursive equality afterward, including the extension
sentinel, equipment, learned abilities, JP and unrelated records.

- [ ] **Step 3: Run the tests before implementing the function.**

```powershell
python -B -m unittest discover -s "$env:DELITA_PROBE_DIR" -p "test_guest_seam.py" -v
```

Expected RED: import failure naming missing `guest_seam`/`guest_plan`, not a
missing dependency or invalid fixture. Correct unrelated errors before continuing.

- [ ] **Step 4: Implement only `guest_plan` in temporary `guest_seam.py`.**

Use the match/count rules in Interfaces. Treat the opaque state as read-only.
Do not add a roster repository, native slot mapping, serializer, loader hook,
recruit function, journal, or global service. `Planned` means only an intent;
it is never a roster-operation acknowledgement.

- [ ] **Step 5: Re-run the same command.**

Expected GREEN: `Ran 10 tests` and `OK`, with no game/helper process or output
files created. Record the actual interpreter and test result in the handoff.
Do not commit temporary probes or stage unrelated concurrent work.

## Task 2: Lock the measured schema boundary

**Files:** Create temporary `schema_probe.py` only.

**Interfaces:**

- Consumes the existing read-only `MOD_STUDIO_SOURCE`; imports
  `mod_studio.side_quests.read_quest_text(text, read_script, folder=...)`.
- Produces the seven-case result already observed in the research report.
  Uses synthetic in-memory bytes, `Starts=[]`, and no game-side operations.

- [ ] **Step 1: Put the original schema probe from the research document into
  `schema_probe.py`, omitting only its PowerShell wrapper.**

This is this project's original probe, not a copied third-party implementation.
Its positive case is reader acceptance, not a deployable event. The rejected
cases must remain independent: wrong block length, empty protected slot,
Load Formation, random presence, duplicate identity, numeric quest NextEvent.

- [ ] **Step 2: Run the probe.**

```powershell
python -B "$env:DELITA_PROBE_DIR\schema_probe.py"
```

Expected:
`schema assertions: 7 passed; no event executed; no files written`.
On changed upstream behavior, stop at the specific mismatched case and report
the reader version/source difference; do not weaken the assertions to pass.

- [ ] **Step 3: Hand off evidence without promoting it to native support.**

Report ten original policy tests and seven schema checks separately from the
static executable mapping and from **zero** gameplay tests. Include exact
temporary file ownership and commands actually run. No commits or remote work.

## Native integration gate — deliberately not execution tasks

The approved player-facing sequence remains:

```text
Argath conclusion -> original Chapter 2 opening + distinct new ambush
  Ovelia escapes -> normal party + AI guest Delita -> survival/all-enemies result
  -> victory dialogue -> confirmed join -> original campaign continues
  -> later original Falls guest appearance preserves the recruit
```

The following are bounded evidence requests, not permission to invent triggers:

1. Follow the measured setup edge `88 -> 89`, then target opening scripts and
   Dorter's original world-map chains before event `118`. Record the exact
   insertion and return edges and story-variable conditions. A source-supported
   place-start appended after the story does not automatically meet this timing.
2. Inspect inherited encounter `405` and event scripts `128–136` for the
   actual Delita identity and roster effects. Identify a predicate distinguishing
   recruited membership from guest-only presence, and one native temporary-guest
   operation that cannot write back/reset/rejoin the original record.
3. Verify native join acknowledgement, full-roster handling, cancellation,
   loss/retry and replay. Proposed named states `ambush completed` and
   `delita recruited` must remain distinct; no numeric flag allocations yet.
   Ovelia's future gate requires confirmed recruitment **and current membership**,
   not deployment, guest presence, or battle completion alone.
4. Obtain approval of a concrete game design/plan covering those measured edges,
   original dialogue/units, final map/deployment and enemy balance. Only then
   implement the battle. Source and host/adapters remain outside this plan.

Run the gameplay checklist in the research document only after that approval
and explicit authorization for a disposable game/save test. Even a passing
offline fixture leaves native roster preservation and automatic Chapter 2
insertion **unverified**; it provides a small acceptance contract for that next
adapter test, not a substitute for it.

## Completion boundary

This document's preparation includes an executed seven-case reader probe and
static mapping, as recorded in the research. **Task 1 and this plan's execution
are not approved or completed.** No C# files/projects, triggers, original-event
overrides, runtime dependencies, copied assets, or installed-game writes are
part of the deliverable.
