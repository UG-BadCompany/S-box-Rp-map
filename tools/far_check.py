"""Compares shells with the real cells by calculation. In Blender, one core, no graphics card:   python blender_run.py far_check.py -- all | X_Y [X_Y ...] [old]
old = reads the installed shells from Assets instead of .build/opt/far. Goes on where it stopped ("all fresh" starts anew). Result: .build/opt/far/check.json, worst first in the log.
Holes: parallel rays, 1.5 m apart, from 8 sides at 5, 30 and 60 degrees. Only front sides count, as in the game. A ray counts when the first thing it meets in the real
surroundings belongs to this cell; it is a hole when the shell's first surface lies more than 3 m deeper or is missing. Only holes of 2 x 2 rays or more are kept: single
rays are railings and trim that the shell leaves out on purpose.  Layers: area (m2) of shell faces with another colour less than the wanted gap in front of or behind them."""
import json, math, re, sys, time
from pathlib import Path
import numpy as np
HERE = Path(__file__).resolve().parent; src = (HERE / "far_build.py").read_text("utf-8"); argv = sys.argv; sys.argv = [argv[0], "none"]; exec(src[:src.index("report = dict(done0)")].replace("__file__", repr(str(HERE / "far_build.py")))); sys.argv = argv
OUT = F / ("check_old.json" if "old" in argv else "check.json"); res = json.loads(OUT.read_text()) if OUT.exists() and "fresh" not in argv else {}; CJ = json.loads((F / "cells.json").read_text()); t0 = time.time()
NAME = {v: [int(x) for x in c.split(",")] for c, v in json.loads((F / ("fields_installed.json" if "old" in argv else "fields.json")).read_text()).items()}; names = [k for k, v in CJ.items() if "ids" in v]; todo = [k for k in names if k not in res] if "all" in argv else [a for a in argv if a in CJ]; SRC = HERE.parent / "ironvale_county" / "Assets" / "models" / "ironvale" / "far" if "old" in argv else F


def shell(k):
    t = (SRC / f"cell_{k}.vmdl").read_text("utf-8"); at = np.array(CJ[k]["at"], np.float32); out = {1: [], 2: []}; col = {1: [], 2: []}
    for q in t.split('_class = "RenderPrimitiveMesh" name = "far')[1:]:
        lv = int(q[0]); v = np.array(re.findall(r"\[ (\S+), (\S+), (\S+) \]", q[q.index("position_3d"):q.index("face_vertices_stream_data")]), np.float32).reshape(-1, 3, 3); uv = re.findall(r"\[ ([\d.]+), ([\d.]+) \]", q[q.index("texcoord_2d"):q.index("face_groups")])[2::3]; out[lv].append(v + at); col[lv] += [(int(float(a) * 32), int((float(b) - .006) * 32)) for a, b in uv]
    return {l: (np.concatenate(out[l]), col[l]) for l in (1, 2) if out[l]}


def first(tree, p, d, reach=600 * U):
    at = 0.0
    for _ in range(40):
        h = tree.ray_cast(p + d * at, d, reach - at)
        if h[0] is None: return None
        at += h[3]
        if h[1].dot(d) < -.02: return at, h[2]
        at += .05
    return None


def pairs(L, c, gap):
    N, a = units(L); tree = soup(L); mid = L.mean(1); bad = 0
    for i in range(len(L)):
        if any(h[2] != i and h[0] < gap * .8 and c[h[2]] != c[i] and np.dot(h[1], N[i]) > .95 for h in hits(tree, mid[i] - N[i] * .1, -N[i], gap)):
            bad += a[i]
            if "show" in argv and a[i] > 3000: print("   layer", round(float(a[i]), 1), (mid[i] / U).round(1).tolist(), N[i].round(2).tolist(), c[i], [(round(h[0], 1), c[h[2]], round(float(a[h[2]]), 1)) for h in hits(tree, mid[i] - N[i] * .1, -N[i], gap) if h[2] != i])
    return round(float(bad) / U / U, 1)


for n, k in enumerate(todo):
    cx, cy = map(int, k.split("_")); own = [world(i)[0] for i in cells[k]]; own = np.concatenate(own); ocol = sum((world(i)[1] for i in cells[k]), []); tone = 0; lo, hi = own.min((0, 1)), own.max((0, 1)); R_ = 45 * U
    near = [world(i)[0] for a in range(cx - 2, cx + 3) for b in range(cy - 2, cy + 3) if (a, b) != (cx, cy) for i in cells.get(f"{a}_{b}", [])] + [world(i)[0] for i in stay if obj[i]["root"] not in BELOW and obj[i]["ball"][3] < 400 * U]; near = np.concatenate(near) if near else own[:0]; near = near[np.all((near.max(1) > lo - R_) & (near.min(1) < hi + R_), 1)]; every = np.concatenate([own, near]); S = shell(k); real = soup(every); T_ = {l: soup(v[0]) for l, v in S.items()}
    holes = {l: 0 for l in S}; seen_ = 0; where = {l: [] for l in S}; mid = Vector(((lo + hi) / 2).tolist()); half = float(np.linalg.norm(hi - lo)) / 2; step = 1.5 * U
    for az in range(8):
        for el in (5, 30, 60):
            A_, E = math.radians(az * 45 + 10), math.radians(el); d = Vector((math.cos(A_) * math.cos(E), math.sin(A_) * math.cos(E), -math.sin(E))); r = Vector((-math.sin(A_), math.cos(A_), 0)); u = r.cross(d) * -1
            cor = np.array([[x, y, z] for x in (lo[0], hi[0]) for y in (lo[1], hi[1]) for z in (lo[2], hi[2])]) - np.array(mid); su, sr = cor @ np.array(u), cor @ np.array(r); G = {l: set() for l in S}; P = {}
            for a in range(int(sr.min() // step), int(sr.max() // step) + 1):
                for b in range(int(su.min() // step), int(su.max() // step) + 1):
                    p = mid + r * (a * step) + u * (b * step) - d * (half + 30); h = first(real, p, d)
                    if not h or h[1] >= len(own): continue
                    q = p + d * h[0]
                    if below(np.array([q[:]]) - [[0, 0, 0]])[0]: continue
                    seen_ += 1; P[a, b] = q
                    for l in S:
                        s = first(T_[l], p, d)
                        if l == 1 and s and s[0] <= h[0] + 3 * U: x = S[1][1][s[1]]; tone += max(abs(e - g) for e, g in zip(NAME[x[0] + 32 * x[1]][:3], ocol[h[1]][:3])) > 45
                        if s is None or s[0] > h[0] + (3 if l == 1 else 5) * U: G[l].add((a, b))
            for l in S:
                big = {(a + i, b + j) for a, b in G[l] if (a + 1, b) in G[l] and (a, b + 1) in G[l] and (a + 1, b + 1) in G[l] for i in (0, 1) for j in (0, 1)}; holes[l] += len(big)
                if big and len(where[l]) < 6: q = P[max(big)]; where[l].append([az * 45 + 10, el, len(big)] + [round(v / U, 1) for v in q])
    res[k] = dict(root=CJ[k]["root"], rays=seen_, tone=round(100 * tone / max(1, seen_), 1), **{f"hole{l}": holes[l] for l in S}, **{f"share{l}": round(100 * holes[l] / max(1, seen_), 1) for l in S}, **{f"layers{l}": pairs(*S[l], 5 if l == 1 else 16) for l in S}, where={str(l): where[l] for l in S})
    print(k, {a: b for a, b in res[k].items() if a != "where"}, f"[{n + 1}/{len(todo)}] s {time.time() - t0:.0f}", flush=True)
    if len(todo) > 1 and time.time() - t0 > 480: print("STOPPED for time"); break
if todo: OUT.write_text(json.dumps(res))
print("cells", len(res), "with holes in level 1 (over 2 %)", sum(v.get("share1", 0) > 2 for v in res.values()), "with layers in level 1 (over 2 m2)", sum(v.get("layers1", 0) > 2 for v in res.values()))
