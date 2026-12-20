# Requested Mod Compatibility

Date: 2026-12-20.
Status: read-only interoperability audit in progress; no combined gameplay test.

## Owner-selected targets

- FFT Level Scaling.
- Harder Story Battles.
- WotL Restoration (the locally supplied WotL reference).

Difficulty Enhanced is explicitly outside the compatibility goal. The three
named targets supersede the earlier shorthand about mods without class changes.
They are not dependencies unless an approved integration actually needs them.
Do not edit their packages, reuse their content, or change enabled profiles
without authorization.

## Current experimental footprint

The [Ovelia prototype](ovelia-experimental-validation.md) patches native
Princess command `36`, ability/action IDs `359–361`, and animation metadata.
It supplies entire English `ability.en.nxd` and
`overrideabilityactiondata.nxd` files. Piracy command `225` also references
these occupied IDs. The local prototype is therefore not evidence of
compatibility with WotL/Piracy, and file load order cannot resolve an
ability-ID collision while preserving both meanings of an ID.

## Measured checks

| Target | Local evidence | Current conclusion |
| --- | --- | --- |
| Harder Story Battles `0.5.0` | Installed package metadata and command XML; supplied ZIP inspected independently with Python `zipfile`. | There is a concrete command-36 overlap; composition must be tested. |
| FFT Level Scaling | Separate read-only audit of the installed package requested. | Pending; no compatibility claim. |
| WotL Restoration `3.1.0` | Native Piracy command `225` references IDs `359–361`; job `162` is Balthier and selects command `225`. Mod Studio IDs `549–1023` cannot be represented by the reviewed native command encoding (maximum `511`), and the reviewed planner does not target native Princess. | **Not compatible in the current prototype**: it replaces the three IDs used by Piracy/Balthier. Combined WotL gameplay has not been run. |

### Harder Story Battles

Its `FFTIVC/tables/enhanced/JobCommandData.xml` contains 41 command rows,
including Princess `36`. The row retains ability IDs `212,167`, explicitly
zeros slots `3–16`, and sets RSM entries to
`436,0,478,479,463,486`. Our prototype sets command `36` slots `3–5` to
`359,360,361` and initializes extension flags from the vanilla command.
No `359–361` ability references were found in the inspected Harder command XML.

Its package also supplies `overrideentrydata.nxd` and `ItemData.xml`, which
our current skill prototype does not supply. This non-overlap does not prove
that new recruitment battles receive the intended enemy scaling/equipment.

Do not treat both mods using the command XML path as automatic whole-file
incompatibility: the loader's table edits are field based. Conversely, do not
assume load order alone preserves every field. The supplied loader model
`data/loader_models/JobCommand.cs` exposes shared extension-flag properties
and per-ID setters. Our vanilla RSM flag initialization and Harder's empty
second RSM entry need an explicit merged-row check. A proposed compatible
composition must retain Harder's intended RSM entries, preserve Princess's
original abilities, and add all three variants with correctly encoded IDs.

## Required test sequence

1. Check the exact installed versions and files, not names/categories alone.
2. Verify a merged command row and independent ability IDs before claiming
   coexistence; keep any target-specific fixes self-authored.
3. Check shared NXD replacement behavior. A later full-file override can erase
   unrelated rows from another mod even if our logical edits are sparse.
4. With separately authorized installation, test each target individually and
   then all three together: menu, cast CT/effects, unchanged source spells,
   restored-job abilities, scaled enemies, and original story/retry behavior.
5. Keep prototype acceptance, static checks, and observed gameplay separate.
   Do not publish local generated game-derived tables as a compatibility patch.
