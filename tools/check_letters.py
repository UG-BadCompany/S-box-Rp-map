"""Checks every sign letter model before the editor may see it: numbers that are not numbers, empty or folded triangles, bad normals, size."""
import json, re, sys
from pathlib import Path
import math

R = Path(__file__).resolve().parents[1]; D = Path(sys.argv[1]) if len(sys.argv) > 1 else R / "ironvale_county" / "Assets" / "models" / "ironvale" / "letters"
bad, sizes = {}, []
for p in sorted(D.glob("*.vmdl")):
    t = p.read_text("utf-8"); g = lambda k: t[t.index(f'name = "{k}"'):]
    pos = g("position"); pos = pos[:pos.index("] }")]; nor = g("normal"); nor = nor[:nor.index("] }")]
    P = [tuple(map(float, m)) for m in re.findall(r"\[ (\S+), (\S+), (\S+) \]", pos)]; N = [tuple(map(float, m)) for m in re.findall(r"\[ (\S+), (\S+), (\S+) \]", nor)]
    F = [tuple(map(int, m)) for m in re.findall(r"vertices = \[ (\d+), (\d+), (\d+) \]", t)]; e = {}
    if "nan" in t or "inf" in t.split("RenderMeshList")[1]: e["nan"] = t.count("nan")
    if len(P) != len(N): e["counts"] = (len(P), len(N))
    if not F: e["no faces"] = 1
    if F and max(map(max, F)) >= len(P): e["index"] = max(map(max, F))
    thin = same = 0
    for a, b, c in F:
        A, B, C = P[a], P[b], P[c]
        if A == B or B == C or A == C: same += 1; continue
        u = [B[i] - A[i] for i in range(3)]; v = [C[i] - A[i] for i in range(3)]; x = (u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0])
        if math.sqrt(sum(q * q for q in x)) < 1e-6: thin += 1
    if same: e["corners at one place"] = same
    if thin: e["no area"] = thin
    w = sum(1 for n in N if not .9 < math.sqrt(sum(q * q for q in n)) < 1.1)
    if w: e["bad normals"] = w
    sizes.append((len(F), p.name, round(p.stat().st_size / 1e6, 1)))
    if e: bad[p.name] = e
print("checked", len(sizes), "models, with something odd", len(bad)); sizes.sort(reverse=True); print("largest", sizes[:4])
for k in ("nan", "counts", "no faces", "index", "corners at one place", "no area", "bad normals"): print(k, sum(1 for e in bad.values() if k in e))
print("crash file:", bad.get("2b2b33ba3a15e3e1.vmdl"), [s for s in sizes if s[1].startswith("2b2b33")], "rank", next((i for i, s in enumerate(sizes) if s[1].startswith("2b2b33")), None))
