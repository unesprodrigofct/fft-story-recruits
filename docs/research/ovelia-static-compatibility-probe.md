# Ovelia static compatibility probe

Date: 2026-12-20. Scope: read-only inspection only. No DLL was executed, no game
was installed or launched, and no mod/profile/game files were changed.

## Result

The installed **Harder Story Battles 0.5.0** and the experimental Ovelia
command-36 patch address overlapping fields in hardcoded command row 36.
Reloaded/FFTIVC table merging is field-based, so they are not inherently
whole-file-exclusive. However, the installed HSB row explicitly writes zero
to Princess ability slots 3–16, while the Ovelia change writes IDs 359–361
there. Therefore the Ovelia mod must be later than HSB for those three IDs to
survive. The loader documentation does not make optional dependencies reorder
mods; neither inspected package declares the other as a dependency. A manual
mod order is required.

The parent-session verification reopened the current locally generated Ovelia
`JobCommandData.xml` row 36. Its serialized fields are exactly `Id`,
`ExtendAbilityIdFlagBits`, `ExtendReactionSupportMovementIdFlagBits`, and
`AbilityId3`–`AbilityId5`; it emits **no** `ReactionSupportMovementId*` values.
Therefore the Ovelia patch does not overwrite HSB's RSM slot 2 (or its other
RSM values). The validation ledger's tuple `436,460,478,479,463,486` describes
the vanilla values preserved in the generated result, not values emitted by
the sparse patch. This corrects the earlier concern that Ovelia would restore
vanilla RSM slot 2.

**Recommended manual order for Ovelia ability IDs to win:** Harder Story
Battles before Ovelia. This is necessary for the three new IDs to survive; the
sparse Ovelia patch leaves HSB's RSM values untouched. Combined runtime
behavior still needs validation. Do not rely on an optional dependency to
enforce this order.

## Evidence collected

### Ovelia patch

- `data/ovelia/princess-command.json` in this checkout declares command 36,
  preserves abilities 212 and 167, and appends 359, 360, and 361.
- `docs/research/ovelia-experimental-validation.md` records the patch's
  purpose and states that command 36 initializes extension flags, adds those
  three IDs in slots 3–5, and preserves original RSM flags
  `(436,460,478,479,463,486)`.
- The generated package artifact cited in that validation ledger is not
  present in this checkout. Thus this probe verifies the checked-in directive
  and recorded patch behavior, but cannot re-open the generated Ovelia XML
  here to independently establish its exact serialized field list.
- The accepted experimental collision remains unchanged: IDs 359–361 are
  used by native Piracy command 225. No alternate ID route was attempted.

### Harder Story Battles 0.5.0

Installed package metadata:

- Installed package manifest: `ModConfig.json` at the Harder Story Battles package root.
- `ModId`: `fftivc.gameplay.harderstory`
- `ModName`: `Harder Story Battles`
- `ModVersion`: `0.5.0`
- Required dependency: `fftivc.utility.modloader`
- No optional dependencies.

Inspected table:

- `FFTIVC/tables/enhanced/JobCommandData.xml` in the installed Harder Story Battles package.
- XML parse command: `python -` with `xml.etree.ElementTree`, selecting
  `JobCommand` where `Id` is `36` and counting `JobCommand` records.
- Output: 41 command rows; row 36 has `AbilityId1=212`, `AbilityId2=167`,
  `AbilityId3` through `AbilityId16` all `0`; RSM slots are
  `436,0,478,479,463,486`.
- The package also contains `FFTIVC/data/enhanced/nxd/overrideentrydata.nxd`
  and `FFTIVC/tables/enhanced/ItemData.xml`. Neither is the same path as the
  current Ovelia patch's declared `JobCommandData.xml` change.
- No 359, 360, or 361 reference was identified in the HSB command table
  according to the existing compatibility ledger.

### Merge and order semantics

The installed FFTIVC loader's `TableData/JobCommandData.xml` states that only
supplied properties are tracked as edits, and unedited
properties inherit from the original table or other mods “depending on mod
order.” The installed HSB XML header repeats that only properties present are
tracked. Official FFTIVC [Creating Mods — Hardcoded Table Editing](https://nenkai.github.io/ffxvi-modding/modding/creating_mods_fft/)
also says only actual property changes are tracked, allowing multiple mods to
edit the same table. This establishes field-level merge behavior and order
sensitivity, rather than automatic whole-file replacement, for this table.

Official Reloaded-II
[Optional Dependencies](https://reloaded-project.github.io/Reloaded-II/DependencyInjection_Consumer/#optional-dependencies)
documentation says optional dependencies do not reorder mod load order or
warn users. Required dependencies do reorder their consumer after the
dependency. HSB requires only the FFTIVC loader; no ordering relationship with
Ovelia exists in the inspected metadata. Consequently a profile must manually
put HSB before Ovelia (or otherwise ensure Ovelia's field writes are applied
later). This documents the loader model, not a measured merged runtime table.

### FFT Level Scaling 2.0.0

Installed package metadata:

- Installed package manifest: `ModConfig.json` at the FFT Level Scaling package root.
- `ModId`: `fftivc.mechanics.levelscaling`
- `ModName`: `FFT Level Scaling`
- `ModVersion`: `2.0.0`
- `ModDll`: `LevelScaling.dll`; the config identifies x86/x64 DLL entries.
- Required dependencies include `fftivc.utility.modloader`,
  `Reloaded.Memory.SigScan.ReloadedII`, and `reloaded.sharedlib.hooks`.
- The installed package inventory contains DLL/PDB/config/dependency files;
  no FFTIVC table XML or NXD data file was present in this package directory.
- The DLL was not executed. A SHA-256 and byte-count inventory was written
  outside the repository for this audit.

The public 2.0.0 description identifies it as an event-start hook that raises
enemy/guest levels to the player's level when lower (and leaves higher levels
unchanged). On the exact installed inventory, no shared command/ability table
file overlap with the Ovelia patch is demonstrated. The event hook may affect
battle enemy/guest levels, but whether it affects a particular new Ovelia
battle, character, or outcome is unverified. No additional DLL behavior is
claimed.

## Commands and boundaries

Commands used for local inspection:

```powershell
Get-Content <HarderStoryBattlesPackageRoot>\ModConfig.json -Raw
Get-ChildItem <HarderStoryBattlesPackageRoot> -Force -Recurse
python -   # parse installed JobCommandData.xml; print row Id 36 and row count
Get-Content <LevelScalingPackageRoot>\ModConfig.json -Raw
Get-ChildItem <LevelScalingPackageRoot> -File -Recurse
Get-FileHash <each installed LevelScaling package file> -Algorithm SHA256
```

No ZIP contents were needed: the installed HSB package includes the target
command XML. No third-party or game file was copied into the repository.

## Conclusion and unresolved points

This probe establishes only a **static, syntactic/loader-model compatibility
assessment**. It does **not** establish combined gameplay compatibility.
Specifically unverified: actual runtime table merge output/order in a game
session; whether HSB's RSM slot-2 zero is intentional/required; ability
availability, UI text, casting/effects/animations, Piracy collision
effects, and Level Scaling behavior in a new Ovelia battle.
