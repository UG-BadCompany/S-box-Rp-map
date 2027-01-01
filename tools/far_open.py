"""Step 2 of the far versions: how much of the outside every object sees (0 = closed room, 1 = open air). Runs in Blender, processor only:
    python blender_run.py far_open.py            (after far_export.py; writes .build/opt/open.json {object id: share of 28 rays that leave the building})
Rays start at the middle of a prop, and at 10 random surfaces of a structure part; glass stops a ray. Terrain is not in it: caves and mines count as open above rock."""
import json, math, sys, time
from pathlib import Path
import numpy as np
from mathutils.bvhtree import BVHTree
O = Path(__file__).resolve().parents[1] / ".build" / "opt"; U = 39.37008; t0 = time.time(); TILE, REACH = 160 * U, 60 * U
geo = json.loads((O / "geo.json").read_text()); obj = json.loads((O / "far_objects.json").read_text()); raw = np.fromfile(O / "geo.bin", np.float32).reshape(-1, 3, 3); sw = json.loads((O / "swatch.json").read_text())


def turn(q):
    x, y, z, w = q; return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]], np.float32)


skip = lambda m: "decal" in m or "tallgrass" in m or "water" in m
parts, own = [], []
for i, o in enumerate(obj):
    if o["model"] not in geo: continue
    q = [raw[a:a + n] for m, a, n in geo[o["model"]] if not skip(m)]
    if q: w = (np.concatenate(q) * np.array(o["scale"], np.float32)) @ turn(o["rot"]).T + np.array(o["pos"], np.float32); parts.append(w); own.append(np.full(len(w), i, np.int32))
W = np.concatenate(parts); own = np.concatenate(own); lo, hi = W.min(1), W.max(1); print("triangles", len(W), "s", round(time.time() - t0), flush=True)
k = np.arange(48) + .5; ph = np.arccos(1 - 2 * k / 48); th = math.pi * (1 + 5 ** .5) * k; D = np.stack([np.cos(th) * np.sin(ph), np.sin(th) * np.sin(ph), np.cos(ph)], 1); D = D[D[:, 2] > -.12]; DL = [tuple(map(float, d)) for d in D]; print("directions", len(DL), flush=True)
rng = np.random.default_rng(1); share, tiles = {}, {}; tri_of = {}
order = np.argsort(own, kind="stable"); cut = np.searchsorted(own[order], np.arange(len(obj) + 1))
for i, o in enumerate(obj): tiles.setdefault((math.floor(o["ball"][0] / TILE), math.floor(o["ball"][1] / TILE)), []).append(i)
for n, ((tx, ty), ids) in enumerate(sorted(tiles.items())):
    x0, y0 = tx * TILE - REACH, ty * TILE - REACH; x1, y1 = x0 + TILE + 2 * REACH, y0 + TILE + 2 * REACH; sel = (hi[:, 0] > x0) & (lo[:, 0] < x1) & (hi[:, 1] > y0) & (lo[:, 1] < y1); tri = W[sel]
    if not len(tri): share.update({obj[i]["id"]: 1.0 for i in ids}); continue
    v = tri.reshape(-1, 3); uq, inv = np.unique(np.round(v, 1), axis=0, return_inverse=True); tree = BVHTree.FromPolygons(uq.tolist(), inv.reshape(-1, 3).tolist(), all_triangles=True)
    for i in ids:
        o = obj[i]; mine = order[cut[i]:cut[i + 1]]
        if len(mine):   # structure: only the side that the surface shows
            pick = rng.choice(mine, min(10, len(mine)), replace=False); free = tot = 0
            for t in pick:
                a, b, c = W[t]; nn = np.cross(b - a, c - a); l = np.linalg.norm(nn)
                if l < 1e-3: continue
                nn = nn / l; p = tuple(map(float, (a + b + c) / 3 + nn * 1.5))
                for d, dl in zip(D, DL):
                    if d @ nn < .05: continue
                    tot += 1; free += tree.ray_cast(p, dl, REACH)[0] is None
            share[o["id"]] = round(free / tot, 3) if tot else 1.0
        else:
            p = tuple(o["ball"][:3]); share[o["id"]] = round(sum(tree.ray_cast(p, dl, REACH)[0] is None for dl in DL) / len(DL), 3)
    if n % 15 == 0: print(n, "/", len(tiles), len(tri), "s", round(time.time() - t0), flush=True)
(O / "open.json").write_text(json.dumps(share)); print("objects", len(share), "seconds", round(time.time() - t0))
