# Wiegraf Offline Prototype

Date: 2026-12-20. **Status: synthetic offline contract prototype only.**

This small Python-standard-library prototype exercises Wiegraf rescue policy
from the approved story design. Its symbolic characters and state are original
fixtures. It does not invoke Mod Studio, the game, a loader, or a roster API,
and it makes no claim about runtime support or in-game behavior.

## Fixture policy exercised

- Rescue is eligible only after Belias is defeated and recruited Milleuda is
  present as a permanent roster character. A guest-only Milleuda does not
  satisfy this policy. A completed rescue is not offered again.
- The intended fixture party is Ramza and Milleuda, with Wiegraf as guest.
- The battle produces join intent only after all five fixture demons are
  defeated and Wiegraf is alive. Guest defeat takes precedence over the
  all-demons-defeated state.
- A failed join acknowledgement leaves the fixture roster unchanged. An
  acknowledged first join appends Wiegraf without changing existing character
  state; acknowledging again when Wiegraf is already rostered leaves that
  existing entry and its state intact.

These are acceptance-policy checks, not claims that the game can enforce the
party restriction, detect recruited status, provide a reliable join receipt,
or preserve roster identity across guest appearances. The prototype does not
model save data, IDs, event sequence details beyond the approved story intent,
dialogue, or runtime integration.

## Implementation and verification

Disposable files are outside the repository at the owner's designated
Wiegraf temp root:

- `wiegraf_prototype.py`
- `test_wiegraf_prototype.py`

TDD record:

1. **RED:** `python -B -m unittest -v` failed with
   `ModuleNotFoundError: No module named 'wiegraf_prototype'`, as expected
   before implementation.
2. **GREEN:** after implementing the minimal synthetic policy model, the same
   command passed all six tests.
3. **Recheck after test cleanup:** `python -B -m unittest -v` passed all six
   tests.

No dependencies were installed. No game, save, asset, or third-party content
was accessed or changed. In-game integration and playability remain
unverified; technical design and owner approval are still required before any
real event integration.
