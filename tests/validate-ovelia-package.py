"""Local integration checks; requires the externally generated staging artifact."""
import argparse
import json
import sqlite3
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

sys.dont_write_bytecode = True
parser = argparse.ArgumentParser()
parser.add_argument("--stage", required=True, type=Path)
parser.add_argument("--studio", required=True, type=Path)
parser.add_argument("--exe", required=True, type=Path)
args = parser.parse_args()
package = args.stage / "package"
assert (package / "ModConfig.json").is_file(), "FAIL: local experimental package not generated"
sys.path.insert(0, str(args.studio))
from mod_studio.mod_jobs import GameJobs

game = GameJobs(args.exe.read_bytes())
config = json.loads((package / "ModConfig.json").read_text())
assert "EXPERIMENTAL" in config["ModName"]
assert config["ModDependencies"] == ["fftivc.utility.modloader"]
assert "Piracy" in (package / "EXPERIMENTAL.txt").read_text()
tables = package / "FFTIVC/tables/enhanced"
def entries(name, tag):
    return ET.parse(tables / name).findall(f"./Entries/{tag}")

commands = entries("JobCommandData.xml", "JobCommand")
assert len(commands) == 1 and commands[0].findtext("Id") == "36"
assert commands[0].find("ExtendAbilityIdFlagBits") is not None, "FAIL: loader nullable extend flags must precede ability setters"
assert commands[0].find("ExtendReactionSupportMovementIdFlagBits") is not None, "FAIL: loader requires initialized RSM flags"
tags = [c.tag for c in commands[0]]
assert tags.index("ExtendAbilityIdFlagBits") < tags.index("AbilityId3")
assert set(commands[0].findtext("ExtendAbilityIdFlagBits").split(", ")) == {
    "ExtendedAbility3", "ExtendedAbility4", "ExtendedAbility5"
}
assert set(commands[0].findtext("ExtendReactionSupportMovementIdFlagBits").split(", ")) == {
    "ExtendRSMId1", "ExtendRSMId2", "ExtendRSMId3", "ExtendRSMId4", "ExtendRSMId5", "ExtendRSMId6"
}
# Only append slots are written: originals and remaining slots inherit unchanged.
assert {c.tag: c.text for c in commands[0] if not c.tag.startswith("Extend")} == {
    "Id": "36", "AbilityId3": "359", "AbilityId4": "360", "AbilityId5": "361"
}
assert game.job_record(12)[0] == 36
assert game.skillset(36)[0][:5] == (212, 167, 0, 0, 0)
assert game.skillset(36)[1] == (436, 460, 478, 479, 463, 486)
abilities = entries("AbilityData.xml", "Ability")
animations = entries("AbilityTypeData.xml", "AbilityType")
assert [int(a.findtext("Id")) for a in abilities] == [359, 360, 361]
assert [int(a.findtext("Id")) for a in animations] == [359, 360, 361]
assert all(a.findtext("AbilityType") == "Normal" for a in abilities)
assert [int(a.findtext("ChanceToLearn")) for a in abilities] == [50, 60, 50]
assert [a.findtext("Flags") for a in abilities] == ["DisplayAbilityName"] * 3

def rows(database, table):
    with sqlite3.connect(f"file:{database.as_posix()}?mode=ro", uri=True) as db:
        db.row_factory = sqlite3.Row
        return {r["Key"]: dict(r) for r in db.execute(f'SELECT * FROM "{table}"')}

base = args.stage / "work/base.sqlite"
roundtrip = args.stage / "work/roundtrip.sqlite"
for table in ["Ability-en", "OverrideAbilityActionData"]:
    old, new = rows(base, table), rows(roundtrip, table)
    assert old.keys() == new.keys(), f"{table}: dropped/added rows"
    assert [key for key in old if old[key] != new[key]] == [359, 360, 361], f"{table}: unrelated/source rows changed"

action_rows = rows(roundtrip, "OverrideAbilityActionData")
text_rows = rows(roundtrip, "Ability-en")
fields = {"Range": 0, "EffectArea": 1, "Vertical": 2, "Element": 7,
          "Formula": 8, "X": 9, "Y": 10, "InflictStatus": 11, "CT": 12, "MPCost": 13}
for slot, source, ct, name in [(359, 15, 5, "Royal Radiance"),
                               (360, 3, 6, "Crown's Grace"),
                               (361, 6, 9, "Regal Rebirth")]:
    expected = game.action(source)
    row = action_rows[slot]
    for field, index in fields.items():
        assert row[field] == (ct if field == "CT" else expected[index]), (slot, field)
    assert json.loads(row["Flags12"]) == list(expected[3:5])
    assert json.loads(row["Flags34"]) == list(expected[5:7])
    assert text_rows[slot]["Name"] == name
    assert text_rows[slot]["Description"]
    assert len(text_rows[slot]["Name"]) <= 32
# Arise's formula and max-HP parameter are preserved, not inferred from its name.
assert action_rows[361]["Formula"] == 13 and action_rows[361]["Y"] == 100
assert [game.action(n)[12] for n in [15, 3, 6]] == [6, 7, 10]
assert not list(package.rglob("*.exe")) and not list(package.rglob("*.dll"))
assert not list(package.rglob("*.sqlite")) and not list(package.rglob("*.pac"))
assert sorted(p.name for p in (package / "FFTIVC/data/enhanced/nxd").glob("*.nxd")) == [
    "ability.en.nxd", "overrideabilityactiondata.nxd"
]
assert (args.stage / "ovelia-experimental-local.zip").is_file()
print("PASS: local package; 3 distinct clones; CT 5/6/9; source/nonvariant NXD rows unchanged; Princess append; full-HP revive formula retained")
