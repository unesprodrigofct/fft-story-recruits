# Ovelia experimental validation ledger

Plan: `docs/superpowers/plans/2026-12-20-ovelia-exclusive-skills.md`

## Authorized exception

2026-12-20: after collision disclosure, the owner authorized trying a local prototype (“bora tentar”; “se quebrar a gente ver depois”). IDs 359–361 remain occupied by native Piracy command 225. This is an accepted experimental risk, not a finding that they are free. No deployment, launch, commit or push is authorized.

Ruling: use the owner-selected native IDs instead of framework allocations — explicit experimental exception — Piracy users receive altered actions; Difficulty Enhanced is incompatible.

Ruling: keep full generated/patched NXD files only in ignored local staging — game-derived tables must not enter Git or a public release — this is a local test artifact, not distributable content.

## Implemented inputs and mapping

| Variant | Native ID/action | Source | Source CT | Prototype CT |
| --- | --- | --- | --- | --- |
| Royal Radiance | 359 | Holy 15 | 6 | 5 |
| Crown's Grace | 360 | Curaga 3 | 7 | 6 |
| Regal Rebirth | 361 | Arise 6 | 10 | 9 |

- Original JSON directives: `data/ovelia/abilities/` and `data/ovelia/princess-command.json`.
- Exporter: `scripts/package-ovelia-experimental.py`.
- Configuration: `packaging/ovelia-experimental.json`.
- Original Princess abilities 212/167 inherit unchanged; the sparse command patch sets only ability slots 3–5 in command 36, with required extend-flag initialization preceding those setters. Original RSM flags are preserved, retaining `(436,460,478,479,463,486)`. Job 12 already selects 36 and needs no patch.
- External read-only Mod Studio `GameJobs` supplies target common/action records. The verified developer-checker animation RVA supplies three-byte animation metadata. No guessed executable layout or extended-ID hooks.
- External Mod Studio `nxd_data`, `xml_io` and FF16Tools CLI 1.13.0 perform copy/edit/export/round-trip conversion and command serialization. The build imports these tools from their external directory with Python bytecode writes disabled.
- Only temporary vanilla Enhanced inputs are used: executable, `overrideabilityactiondata.nxd`, and English `ability.en.nxd`. The latter was extracted from a temporary copy of vanilla Enhanced `0004.en.pac`, not `modded.en.pac` or a third-party mod.
- Base executable SHA-256: `937233F7FE76182A665C487C8802F5CEC6662DDD09967E87CD09FB146FC6B5D5`. Input hashes remain unchanged after export.

## Actual RED → GREEN verification

1. `pwsh -NoProfile -File tests/validate-ovelia-ability-data.ps1`
   - RED, exit 1: missing `royal-radiance` definition.
   - GREEN, exit 0 after adding definitions and the command directive. A PowerShell singleton-property enumeration issue in the validator was corrected before GREEN.
2. `python tests/validate-ovelia-package.py --stage artifacts/ovelia-experimental-validated --studio <external-Mod-Studio> --exe <temporary-target-exe>`
   - RED, exit 1: local experimental package not generated.
   - GREEN, exit 0 after running the actual exporter.
   - Final review found that sparse command XML must initialize nullable extend flags **before** ability-ID setters, despite the template header's advice. A new assertion failed against the first artifact. The exporter now uses the external supported `xml_io.write_job_command_diff_xml`, preserving the original RSM flags as well. The corrected artifact was rebuilt in the fresh `ovelia-experimental-validated` stage; regression and full local checks passed. An initial regression expectation of zero RSM flags was corrected against measured target RSM IDs before GREEN.
3. Export command:

   ```text
   python scripts/package-ovelia-experimental.py
     --studio <external-Mod-Studio>
     --exe <temporary-target-exe>
     --ability-nxd <temporary-vanilla-ability.en.nxd>
     --override-nxd <temporary-vanilla-overrideabilityactiondata.nxd>
     --checker-report <temporary-verified-abilities-report.json>
     --accept-piracy-collision
   ```

   Exit 0. NXD → SQLite, patched SQLite → both NXDs, and generated NXD → SQLite round trip succeeded. No C# projects or runtime libraries were generated.
4. Integration assertions: precisely rows 359–361 differ in both exported tables; all other rows, including original spells, are identical to the vanilla temporary inputs. All action fields/flags equal the source except CT; full-HP revival formula 13 / Y 100 is retained. Actual gameplay semantics are not proven by these data checks.

## Existing local artifacts

- `artifacts/ovelia-experimental-validated/package/ModConfig.json`
- `artifacts/ovelia-experimental-validated/package/FFTIVC/tables/enhanced/AbilityData.xml`
- `artifacts/ovelia-experimental-validated/package/FFTIVC/tables/enhanced/AbilityTypeData.xml`
- `artifacts/ovelia-experimental-validated/package/FFTIVC/tables/enhanced/JobCommandData.xml`
- `artifacts/ovelia-experimental-validated/package/FFTIVC/data/enhanced/nxd/ability.en.nxd`
- `artifacts/ovelia-experimental-validated/package/FFTIVC/data/enhanced/nxd/overrideabilityactiondata.nxd`
- `artifacts/ovelia-experimental-validated/package/EXPERIMENTAL.txt` and original project `LICENSE`.
- `artifacts/ovelia-experimental-validated/ovelia-experimental-local.zip`.
- `artifacts/ovelia-experimental-validated/build-evidence.json`: input/output hashes and experimental collision scope, without installation paths.
- Intermediate databases are confined to ignored staging `work/` directories. The earlier `artifacts/ovelia-experimental` attempt is superseded and must not be used.

## Remaining limitations

This is **unsafe for Piracy users**, conflicts with Difficulty Enhanced, and is **not compatible with WotL Restoration in its current form**: Piracy command 225 references IDs 359–361, and native job 162 selects that command for Balthier. The prototype also replaces entire English Ability/OverrideAbilityActionData NXD files. Other mods touching those files/IDs may conflict regardless of load order.

The owner explicitly excluded Difficulty Enhanced compatibility from the goal
and then named the intended targets: FFT Level Scaling, Harder Story Battles,
and WotL Restoration. This explicit list supersedes the earlier shorthand
"mods without class changes." The current package does not meet the WotL target
because of the Piracy/Balthier ID collision. Compatibility with the other two
remains unverified. Track actual overlap and composition tests in
[the compatibility report](mod-compatibility.md); do not add a Difficulty
Enhanced compatibility layer or silently change other enabled mods.

The native per-ability visual-effect mapping is not patched. Source action mechanics and charge/animation metadata are cloned, but correct Holy/Curaga/Arise VFX are not established. In-game casting, English UI, learned-state availability, healing/revival at full HP, CT, Ovelia-only availability in the presence of Piracy, and save persistence remain unverified. No installation or launch was performed.

Author self-review: nullable extend-flag defect fixed RED→GREEN, full local suite passed. No unrelated character documents were edited.

## Independent review and parent verification

The parent reran both validators successfully, then independently compared all
eight packaged files with the ZIP and recorded evidence hashes. ZIP integrity
and hashes matched; intended original prototype files passed whitespace and
private-path checks. Evidence uses Windows path separators, so ZIP-name
comparison normalized separators before comparison; no package change was needed.

A fresh independent reviewer found no Critical/Important blocker for testing
the inspected artifact in a separately authorized, isolated game session.
This is not deployment authorization, gameplay verification, or release approval.

Deferred minor findings for future exporter use:

- `tests/validate-ovelia-package.py` checks retained round-trip databases and
  ZIP existence, but does not itself bind those checks to the current packaged
  NXD/ZIP bytes. Parent and reviewer independently checked the current artifact
  hashes; later rebuilds should make that automatic.
- The exporter rejects linked staging directories but does not reject
  preexisting linked final `build-evidence.json`/ZIP paths in an otherwise empty
  stage. The inspected artifact has no such links. Future use should require
  an exclusively new staging directory or reject existing final outputs.

The inspected local ZIP remains uninstalled. Installation and manual game
testing still require the owner's separate authorization.
