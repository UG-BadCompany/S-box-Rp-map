"""Ground types for the TractionWorks car add-on: Assets/surfaces/ironvale/tw_*.surface, copies of the engine's own surfaces (same footsteps and bullet marks as before) under the names the add-on knows.
The map needs no add-on for them. Also sets the surface of our own terrain materials. Then drive.cs registers and compiles them; bake.py gives them to roads and yards.
    python make_surfaces.py"""
import json
from pathlib import Path
A = Path(__file__).resolve().parent.parent / "ironvale_county" / "Assets"
E = Path(r"C:\Program Files (x86)\Steam\steamapps\common\sbox\core\surfaces")
out = A / "surfaces" / "ironvale"; out.mkdir(parents=True, exist_ok=True)
def write(p, d):   # unchanged files stay untouched: a rewritten ground material makes the open editor load its textures again

    t = json.dumps(d, indent=2)
    if not p.exists() or p.read_text("utf-8-sig") != t: p.write_text(t, "utf-8"); print("changed", p.name)


FROM = {"tw_asphalt": "default", "tw_concrete": "default", "tw_gravel": "dirt", "tw_dirt": "dirt", "tw_grass": "grass", "tw_sand": "dirt", "tw_mud": "dirt", "tw_snow": "dirt", "tw_snow_deep": "dirt", "tw_ice": "default"}
for name, src in FROM.items():
    d = json.loads((E / f"{src}.surface").read_text("utf-8-sig")); d["Description"] = "Ground type for cars (TractionWorks)"
    d["BaseSurface"] = "surfaces/sand.surface" if name in ("tw_sand", "tw_snow", "tw_snow_deep") else f"surfaces/{src}.surface"
    write(out / f"{name}.surface", d)
for mat, s in (("rock", "tw_concrete"), ("scree", "tw_gravel"), ("sand", "tw_sand"), ("mud", "tw_mud"), ("snow", "tw_snow")):
    p = A / "materials" / "ironvale_terrain" / f"ironvale_{mat}.tmat"; d = json.loads(p.read_text("utf-8-sig")); d["Surface"] = f"surfaces/ironvale/{s}.surface"; write(p, d)
print("written", sorted(p.name for p in out.glob("*.surface")))
