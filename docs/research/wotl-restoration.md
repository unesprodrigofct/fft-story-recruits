# WotL Restoration Reference

Research date: 2026-12-19.

## Provenance and permissions

- Package: **WotL Restoration 3.1.0**.
- Author: **Dana Crysalis**, verified in its `ModConfig.json`.
- Mod identity: `WotLCharacters`.
- Source: https://www.nexusmods.com/finalfantasytacticstheivalicechronicles/mods/33
- Supplied archive: `WotL Restoration 33 3.1.0 2026-11-05T20-13Z H7JXIrBi6.7z`.

The package was extracted into a temporary research directory outside this repository. FF16Tools.CLI 1.13.0 converted its NXD tables to a temporary SQLite database using `nxd-to-sqlite -g fft`. Original package files were not modified or installed.

No extracted files, dialogue transcripts, binaries, artwork, or derived database are included here. See [CREDITS.md](../../CREDITS.md) for attribution and unresolved reuse permissions.

## Verified text-to-event associations

| Sequence | Text file | ScenarioId.EventIds |
| --- | --- | --- |
| Delita and Ovelia at Zeirchele Falls, including the ambush | `scenario9512.en.pzd` | `[513,514,515]` |
| Ovelia's prayer and the attack at Zeltennia's chapel ruins | `scenario9531.en.pzd` | `[532,533,534]` |
| Delita and Ovelia at Bervenia | `scenario9536.en.pzd` | `[536]` |

These associations were read from the package's `ScenarioId` and `ScionFiles` tables and checked against the English scene text. The Falls encounter and the chapel attack are separate sequences.

This does **not** yet establish the individual opening/battle/victory/defeat role of each event, its deployment rules, or its world-map conditions.

## Unverified integration work

- Identify the exact battle event, enemy composition, setup record, and victory/defeat scripts.
- Determine whether the recruited Delita can be used while retaining his learned abilities, equipment, and progression.
- Keep Ovelia CPU-controlled and protect her without duplicate party members.
- Establish a valid optional post-Lionel trigger; do not assume a freely explorable gap exists before Chapter 3.
- Test retry, loss, victory, save/load, and restoration of the normal party.
- Resolve direct-reuse permissions before importing any source-package content.

## Known upstream warning

The source page reports that choosing **Retry From Formation** in a new Delita fight may send the player back to the previous battle. Any future adaptation must explicitly test this flow; it must not inherit an untested retry path.
