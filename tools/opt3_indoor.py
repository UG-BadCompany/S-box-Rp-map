"""Read only: detail levels of the kit models that stand (almost) only in closed rooms, and what fewer levels would save (counted from the play scene). python opt3_indoor.py"""
import collections
import json
import re
import sys

from far_patch import KIT, O, lifts
from kit_far import RANGE
from opt3_count import plants   # noqa: F401  (same folder)
from opt_read import read

A = KIT.parents[1]; share = json.loads((O / "indoor_models.json").read_text()); LIFT = lifts()
use = collections.Counter(re.findall(r'"(models/ironvale_kit/[^"]+)\.vmdl"', (A / "scenes" / "ironvale_play.scene").read_text("utf-8-sig")))
P = [p for p in sorted(KIT.glob("*.vmdl")) if share.get(p.stem, 0) >= .8 and use[f"models/ironvale_kit/{p.stem}"]]; M = dict(zip([p.stem for p in P], read("m", [str(p) + "_c" for p in P], "ind")))
print("indoor models used", len(P), "of", len(list(KIT.glob("*.vmdl"))), "| lift", [p.stem for p in P if p.stem in LIFT or p.stem.startswith("lift_")][:9], "| range", [p.stem for p in P if RANGE.match(p.stem)])
kinds = collections.defaultdict(lambda: [0, 0, 0, 0, 0]); big = []
for p in P:
    m = M[p.stem]; n = use[f"models/ironvale_kit/{p.stem}"]
    if "meshes" not in m: print("unread", p.stem); continue
    lv = [sum(len(q["draws"]) for q in m["meshes"] if q["lod"] >> i & 1) for i in range(m["lods"])]; ve = [sum(q["verts"] for q in m["meshes"] if q["lod"] >> i & 1) for i in range(m["lods"])]; g = '"gone"' in p.read_text("utf-8")
    k = kinds[(m["lods"], g)]; k[0] += 1; k[1] += n; k[2] += n * sum(lv); k[3] += n * (lv[0] + (g and 1)); k[4] += n * (lv[0] + (lv[-2] if g and len(lv) > 2 else 0) + (g and 1)); big.append((n * sum(lv), p.stem, n, lv, ve, [round(s / 1.72) for s in m["switch"]]))
print("levels, gone | models, uses, records now, nearest + gone, nearest + coarsest + gone"); [print(k, v) for k, v in sorted(kinds.items())]
print("sum", [sum(v[i] for v in kinds.values()) for i in range(5)]); [print(b) for b in sorted(big, reverse=True)[:int(sys.argv[1]) if len(sys.argv) > 1 else 14]]
