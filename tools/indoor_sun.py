"""python indoor_sun.py [room id ...] : writes the rooms for indoor_sun.cs (none = all furnished or lit rooms under 400 m2)"""
import json, sys
from sb import ROOT
B = ROOT / ".build"; T = json.loads((B / "indoor_todo.json").read_text("utf-8")); w = set(map(int, sys.argv[1:]))
L = [r for r in T if (r["id"] in w if w else r["area"] < 400 and r["twin"] is None and not r["own"].startswith(("Caves", "Copperhead", "Terrain", "Hidden")))]
(B / "indoor_sun_in.txt").write_text("\n".join(f"{r['id']} {r['box'][0] - .5} {r['box'][1] - .5} {r['box'][2] + .5} {r['box'][3] + .5} {r['z']}" for r in L)); (B / "indoor_sun_at.txt").write_text("0"); print(len(L), "rooms")
