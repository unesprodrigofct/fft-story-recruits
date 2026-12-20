"""Generate a local-only native-data prototype using external Mod Studio tools.

No deployment, runtime hook, downloaded dependency, or third-party code bundling.
Only temporary inputs and an ignored artifacts/ directory may be written.
"""
import argparse
import hashlib
import json
import os
import shutil
import sys
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[1]
TARGET_SHA256 = "937233f7fe76182a665c487c8802f5cec6662ddd09967e87cd09fb146fc6b5d5"

def xml_table(path, table, tag, records):
    root = ET.Element(table)
    ET.SubElement(root, "Version").text = "1"
    entries = ET.SubElement(root, "Entries")
    for fields in records:
        row = ET.SubElement(entries, tag)
        for name, value in fields.items():
            ET.SubElement(row, name).text = str(value)
    ET.indent(root)
    ET.ElementTree(root).write(path, encoding="utf-8", xml_declaration=True)

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--studio", required=True, type=Path)
    parser.add_argument("--exe", required=True, type=Path)
    parser.add_argument("--ability-nxd", required=True, type=Path)
    parser.add_argument("--override-nxd", required=True, type=Path)
    parser.add_argument("--checker-report", required=True, type=Path)
    parser.add_argument("--stage", default="ovelia-experimental-validated")
    parser.add_argument("--accept-piracy-collision", action="store_true")
    args = parser.parse_args()
    if not args.accept_piracy_collision:
        parser.error("Explicit --accept-piracy-collision is required. These slots are NOT free.")
    if Path(args.stage).name != args.stage or args.stage in (".", ".."):
        parser.error("--stage must be a simple directory name under artifacts/")
    temporary = (Path(tempfile.gettempdir()) / "opencode").resolve()
    for path in [args.exe, args.ability_nxd, args.override_nxd, args.checker_report]:
        if not path.resolve().is_relative_to(temporary):
            parser.error("Inputs must be existing temporary copies under the approved opencode temp directory")
    image = args.exe.read_bytes()
    if hashlib.sha256(image).hexdigest() != TARGET_SHA256:
        parser.error("Unverified target executable; refusing to guess its layout")
    report = json.loads(args.checker_report.read_text())
    if report["missing"] or report["animationsMissing"] or report["effectsMissing"]:
        parser.error("Target checker did not validate the required readers")
    stage = ROOT / "artifacts" / args.stage
    # Refuse directory links that could redirect output into the game or references.
    if not stage.resolve().is_relative_to(ROOT.resolve()) or any(
        p.is_symlink() or p.is_junction() for p in [ROOT / "artifacts", stage] if p.exists()
    ):
        parser.error("Staging must be an ordinary local artifacts/ directory")
    stage.mkdir(parents=True, exist_ok=True)
    work = stage / "work"
    package = stage / "package"
    if package.exists() or work.exists():
        parser.error("Stage already contains an export; choose a fresh --stage name")
    work.mkdir()
    package.mkdir()
    sys.path.insert(0, str(args.studio.resolve()))
    from mod_studio import ff16tools, mod_jobs, nxd_data, xml_io
    game = mod_jobs.GameJobs(image)
    if game.job_record(12)[0] != 36 or game.skillset(36)[0][:5] != (212, 167, 0, 0, 0):
        raise ValueError("Target Princess route or append slots differ")
    definitions = sorted(
        (json.loads(p.read_text()) for p in (ROOT / "data/ovelia/abilities").glob("*.json")),
        key=lambda d: d["Id"]
    )
    if [(d["Id"], d["Like"], d["Action"]["CT"]) for d in definitions] != [
        (359, 15, 5), (360, 3, 6), (361, 6, 9)
    ]:
        raise ValueError("Only the three owner-approved experimental directives may be packaged")
    if not all(d["Experimental"] and set(d["Action"]) == {"CT"} for d in definitions):
        raise ValueError("Unapproved action changes or missing experimental designation")
    input_hashes = {p.name: hashlib.sha256(p.read_bytes()).hexdigest()
                    for p in [args.exe, args.ability_nxd, args.override_nxd]}
    inputs = work / "inputs"
    inputs.mkdir()
    shutil.copyfile(args.ability_nxd, inputs / "ability.en.nxd")
    shutil.copyfile(args.override_nxd, inputs / "overrideabilityactiondata.nxd")
    cli = ff16tools.find_cli_in(args.studio.resolve() / "tools/FF16Tools")
    if cli is None:
        raise ValueError("External FF16Tools CLI is unavailable; no download attempted")
    # Run tool operations here, never with the game/reference as current directory.
    os.chdir(work)
    base_db = work / "base.sqlite"
    if ff16tools.run_nxd_to_sqlite(cli, inputs, base_db, line_cb=print) != 0 or not base_db.is_file():
        raise RuntimeError("Base NXD -> SQLite failed")
    text_source = {r.key: r.values for r in nxd_data.read_ability_table(base_db, "en")}
    source_overrides = {r.key: r for r in nxd_data.read_override_action_table(base_db)}
    patched_db = nxd_data.stage_sqlite_copy(base_db, work / "patched")
    ability_edits, action_edits, common, animations = {}, {}, [], []
    for d in definitions:
        slot, source, ct = d["Id"], d["Like"], d["Action"]["CT"]
        action = bytearray(game.action(source))
        override = source_overrides[source]
        # Target sources were measured inherited; stop if the supplied NXD disagrees.
        if any(value != -1 for value in override.scalars.values()) or override.flags12 or override.flags34:
            raise ValueError(f"Source {source} has unexpected NXD overrides")
        action[12] = ct
        fields = {name: action[index] for name, index in mod_jobs.ACTION_AT.items()}
        fields["Element"] = action[7]
        fields["Flags12"], fields["Flags34"] = list(action[3:5]), list(action[5:7])
        action_edits[slot] = fields
        ability_edits[slot] = dict(text_source[source], Name=d["Name"], Description=d["Description"])
        clone = mod_jobs.copy_of_ability(game, source, d["Name"], d["Description"])
        common.append({
            "Id": slot,
            "ChanceToLearn": mod_jobs.chance(clone),
            "Flags": ", ".join(mod_jobs.record_flags(clone)) or "0",
            "AbilityType": "Normal",
            "AIBehaviorFlags": ", ".join(mod_jobs.ai_flags(clone)) or "0"
        })
        # Report RVA comes from the already-verified target animation reader, not a guessed offset.
        animation = game._at(report["animations"] + source * 3, 3)
        animations.append(dict(zip(
            ["Id", "ChargeEffectType", "AnimationId", "BattleTextId"], [slot, *animation]
        )))
    nxd_data.write_ability_edits(patched_db, "en", ability_edits)
    nxd_data.write_override_action_edits(patched_db, action_edits)
    tables = package / "FFTIVC/tables/enhanced"
    tables.mkdir(parents=True)
    xml_table(tables / "AbilityData.xml", "AbilityTable", "Ability", common)
    xml_table(tables / "AbilityTypeData.xml", "AbilityTypeTable", "AbilityType", animations)
    actions, others = game.skillset(36)
    command = xml_io.JobCommandRecord(36, None, list(actions), list(others))
    # Upstream writer initializes nullable extend flags BEFORE ability setters.
    # Omitting them (despite the template header advice) breaks deserialization.
    xml_io.write_job_command_diff_xml(tables / "JobCommandData.xml", "1", [
        (command, {"AbilityId3": "359", "AbilityId4": "360", "AbilityId5": "361"}, None)
    ])
    shutil.copyfile(ROOT / "packaging/ovelia-experimental.json", package / "ModConfig.json")
    shutil.copyfile(ROOT / "LICENSE", package / "LICENSE")
    (package / "EXPERIMENTAL.txt").write_text(
        "LOCAL TEST PROTOTYPE - NOT A RELEASE\n"
        "IDs 359-361 are occupied by native Piracy command 225. This intentionally changes its actions.\n"
        "UNSAFE for Piracy users. INCOMPATIBLE with Difficulty Enhanced and mods replacing these tables/slots.\n"
        "English Enhanced target only. No installation or launch has been performed or authorized.\n"
        "Source Holy/Curaga/Arise and existing Princess entries are not patched.\n"
        "Cloned mechanics, animation metadata and English text are generated locally from temporary target inputs.\n"
        "Native per-ability visual-effect mapping is not patched: spell VFX/charge presentation must be tested.\n"
        "Gameplay, learned-state availability, full-HP revival and actual CT remain unverified in game.\n"
        "Generated game-derived NXD files are LOCAL ONLY: do not commit or redistribute this artifact.\n",
        encoding="utf-8"
    )
    output = package / "FFTIVC/data/enhanced/nxd"
    output.mkdir(parents=True)
    if ff16tools.run_sqlite_to_nxd(
        cli, patched_db, output, tables=["Ability-en", "OverrideAbilityActionData"], line_cb=print
    ) != 0:
        raise RuntimeError("Patched SQLite -> NXD failed")
    if not all((output / n).is_file() for n in ["ability.en.nxd", "overrideabilityactiondata.nxd"]):
        raise RuntimeError("Exporter returned without both required NXD outputs")
    roundtrip = work / "roundtrip.sqlite"
    if ff16tools.run_nxd_to_sqlite(cli, output, roundtrip, line_cb=print) != 0:
        raise RuntimeError("Generated NXD round-trip import failed")
    for path in [args.exe, args.ability_nxd, args.override_nxd]:
        if hashlib.sha256(path.read_bytes()).hexdigest() != input_hashes[path.name]:
            raise RuntimeError("Input mutation detected")
    (stage / "build-evidence.json").write_text(json.dumps({
        "experimental": True, "acceptedCollision": {"command": 225, "ids": [359, 360, 361]},
        "inputSha256": input_hashes, "gameplayVerified": False,
        "files": {str(p.relative_to(package)): hashlib.sha256(p.read_bytes()).hexdigest()
                  for p in package.rglob("*") if p.is_file()}
    }, indent=2), encoding="utf-8")
    shutil.make_archive(str(stage / "ovelia-experimental-local"), "zip", package)
    print(f"LOCAL PACKAGE GENERATED: {package}")

if __name__ == "__main__":
    main()
