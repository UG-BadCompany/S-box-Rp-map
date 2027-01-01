"""python chk_walk.py  -> .build/chk_routes.json from cave, mine and trail paths"""
import json
from sb import ROOT
B = ROOT / ".build"; out = []
for v in json.loads((B / "cave_paths.json").read_text("utf-8-sig")): out.append(dict(name="cave " + v["name"], root="Caves", pts=v["pts"]))
for v in json.loads((B / "mine_paths.json").read_text("utf-8-sig")):
    if len(v["p"]) > 1: out.append(dict(name="mine " + v["id"], root="Copperhead Mine", pts=v["p"]))
for q in json.loads((B / "roads.json").read_text("utf-8-sig")):
    q = {k.lower(): v for k, v in q.items()}
    if q["id"] in ("t_down", "t_cove"): out.append(dict(name="trail " + q["id"], root="-", pts=[p[:3] for p in q["pts"]]))
(B / "chk_routes.json").write_text(json.dumps(out)); print(len(out))
