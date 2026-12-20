# Milleuda Offline Eligibility Prototype

Date: 2026-12-20. **Status: disposable local semantic prototype; not a game
implementation or playable event.**

This prototype models only Milleuda's approved eligibility and preservation
intent. It was created in a designated temporary directory outside the
repository using Python's standard library and `-B`. Its original synthetic
fixtures are not game data.
The only repository change in this front is this report.

## Semantic rules exercised

- The optional return is available only after Balias Swale, before Chapter 2
  ends, before completion, and when Lenalian Plateau is selected. Merely
  passing through does not start it. Unknown boundary state fails closed.
- Battle victory and completed dialogue do not establish recruitment without
  acknowledged join success.
- A single existing Milleuda entry is preserved verbatim on repeat requests;
  duplicate/ambiguous entries, unsupported join behavior, and unacknowledged
  joins fail closed. Synthetic learned-ability/equipment tuples make reset
  regressions observable.
- The later rescue eligibility oracle requires post-Belias progression,
  established recruitment, current roster membership, and not guest-only.
- No real campaign variable, native event/flag identity, roster encoding,
  progression boundary, save behavior, or game API is represented.

## RED → GREEN record

Disposable directory contents: `test_milleuda.py` and `milleuda.py`. Tests were
written first.

RED command:

```powershell
python -B -m unittest discover -s "$env:MILLEUDA_PROBE_DIR" -v
```

Observed RED result: `ModuleNotFoundError: No module named 'milleuda'`; 1
test module failed to import, exit code 1. This was the expected failure before
the implementation existed.

After writing the small semantic oracle in `milleuda.py`, the same command
reported:

```text
Ran 6 tests in 0.001s
OK
```

All six test methods passed, covering optional-window bounds/selection,
recruitment acknowledgement, idempotence and state preservation, ambiguous or
unsupported failures, and post-Belias recruited-versus-guest eligibility.

## Limits and interpretation

These tests exercise only the rules encoded by this prototype's synthetic
fixtures. They do not prove how the real game or Mod Studio executes
progression conditions, handles chapter transitions, identifies a permanent
roster member, accepts a join, serializes saves, or preserves character state.
They create no event package, dialogue, battle, assets, or playable event.
Technical design and approval remain necessary before any game-facing story
implementation; all in-game validation is pending.
