"""Reads the installed, compiled files: does any real part vanish before the shell of its cell is there?   python far_gap.py   (files only)"""
import json, math
from opt_read import read, R, O
A = R / "ironvale_county" / "Assets"; c = json.loads((O / "far" / "cells.json").read_text()); obj = {o["id"]: o for o in json.loads((O / "far_objects.json").read_text())}
ks = [k for k, v in c.items() if "ids" in v]; r = dict(zip(ks, read("m", [A / f"models/ironvale/far/cell_{k}.vmdl_c" for k in ks], "g1"))); ms = sorted({obj[i]["model"] for k in ks for i in c[k]["ids"]}); sw = dict(zip(ms, read("m", [str(A / m) + "_c" for m in ms], "g2"))); bad = never = near = 0; worst = 1e9
for k in ks:
    near += any(q["lod"] & 1 for q in r[k]["meshes"]); D = r[k]["switch"][1] / 1.72; mid = [(a + b) / 2 + p for a, b, p in zip(r[k]["mins"], r[k]["maxs"], c[k]["at"])]
    for i in c[k]["ids"]:
        o = obj[i]; s = sw[o["model"]]["switch"]
        if len(s) < 2: never += 1; continue
        g = s[-1] * max(abs(x) for x in o["scale"]) / 1.72 - D - math.dist(o["ball"][:3], mid) / 39.37; worst = min(worst, g); bad += g < 0
print("shells", len(ks), "that show close by", near, "| parts that go before their shell is there", bad, "| smallest margin in metres", round(worst, 2), "| parts that never go", never)
