#!/usr/bin/env python3
"""replace_plant.py <staging dir> <name> <archive dir>

Put a re-converted plant (Tools/plants_to_unity.sh <glb> --out <staging dir>) in place of the one already in the Unity
project's Art/Plants: its old files (not their .meta files, so Unity keeps their GUIDs and every prefab and material
that points at them) moved to the archive dir, the staged ones copied in, and its plants.json entry replaced (re-read
right before writing: other sessions add plants too). Nothing is deleted. Run it holding the machine lock
(Tools/dev/with_lock.sh), then AssetBuilder.PlantsOnly -plants <name> and Tools/plants/growth_map.py <name>.
(11-13, the kiln's fire moss: its first conversion's SMART atlas used 0% of the texture; again with --keep-uv.)"""
import importlib.util, json, os, shutil, sys

stage, name, archive = sys.argv[1:4]
here = os.path.dirname(os.path.abspath(__file__))
art = os.path.join(here, "..", "..", "UnityProject.nosync", "Assets", "AntGarden", "Art", "Plants")
src, dst = os.path.join(stage, name), os.path.join(art, name)
staged = {p["name"]: p for p in json.load(open(os.path.join(stage, "plants.json")))["plants"]}
if name not in staged or not os.path.isdir(src) or not os.path.isdir(dst):
    sys.exit(f"{name}: not staged in {stage}, or not in Art/Plants")
os.makedirs(archive, exist_ok=True)
for f in sorted(os.listdir(dst)):
    if not f.endswith(".meta"):
        shutil.move(os.path.join(dst, f), os.path.join(archive, f))
for f in sorted(os.listdir(src)):
    shutil.copy2(os.path.join(src, f), os.path.join(dst, f))
cur = json.load(open(os.path.join(art, "plants.json")))
cur["plants"] = [staged[name] if p["name"] == name else p for p in cur["plants"]]
spec = importlib.util.spec_from_file_location("ptu", os.path.join(here, "..", "plants_to_unity.py"))
m = importlib.util.module_from_spec(spec); spec.loader.exec_module(m)
open(os.path.join(art, "plants.json"), "w").write(m._dump_json(cur) + "\n")
print(f"{name}: replaced from {stage}; its old files in {archive}: {sorted(os.listdir(archive))}")
