"""Reads every compiled model, material and texture that the scene of opt_scene.py uses. Writes .build/opt/models.json, materials.json, textures.json. Files only.
    python opt_inventory.py models | materials | textures      (in this order, each under a minute)"""
import json, os, sys, time
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
from opt_read import read, R, O
E = Path(r"C:\Program Files (x86)\Steam\steamapps\common\sbox"); A = R / "ironvale_county"
ROOTS = [A / "Assets", A / ".sbox" / "cloud", A / ".sbox" / "transient", E / "core", E / "addons" / "base" / "Assets", E / "addons" / "content" / "Assets", E / "addons" / "citizen" / "Assets", E / "addons" / "sandbox" / "Assets"]


def find(path):
    for r in ROOTS:
        f = r / (path + "_c")
        if f.exists(): return f


def sweep(kind, names):
    names = sorted(names); files = {n: find(n) for n in names}; have = [n for n in names if files[n]]; n = 3; parts = [have[i::n] for i in range(n)]
    with ThreadPoolExecutor(2) as pool: res = list(pool.map(lambda i: read(kind, [files[q] for q in parts[i]], f"{kind}{i}"), range(n)))
    out = {q: d for i in range(n) for q, d in zip(parts[i], res[i])}; print(len(names), "wanted", len(have), "found", sum("error" in d for d in out.values()), "unreadable; missing:", [q for q in names if not files[q]][:12]); return out


t0 = time.time(); what = sys.argv[1]
if what == "models":
    rows = json.loads((O / "scene.json").read_text("utf-8")); names = {r["Model"]["Path"] for r in rows if r.get("Model")}
    scene = (A / "Assets" / "scenes" / "ironvale_play.scene").read_text("utf-8-sig"); d = json.loads(scene)["SceneProperties"]["GameObjectSystems"]
    names |= {q for s in d.values() if isinstance(s, dict) for v in s.values() if isinstance(v, dict) for q in v.get("$refs", []) if q.endswith(".vmdl")}
    json.dump(sweep("m", names), open(O / "models.json", "w"))
elif what == "materials":
    m = json.loads((O / "models.json").read_text()); names = {d[0] for q in m.values() for k in q.get("meshes", []) for d in k["draws"]} | {v for q in m.values() for g in q.get("skins", []) for v in g[1]}
    rows = json.loads((O / "scene.json").read_text("utf-8")); names |= {r["MaterialOverride"]["Path"] for r in rows if r.get("MaterialOverride")}
    json.dump(sweep("v", {n for n in names if n and n != "null"}), open(O / "materials.json", "w"))
else:
    m = json.loads((O / "materials.json").read_text()); json.dump(sweep("t", {t[1] for q in m.values() for t in q.get("textures", []) if t[1] and t[1].endswith(".vtex")}), open(O / "textures.json", "w"))
print("seconds", round(time.time() - t0))
