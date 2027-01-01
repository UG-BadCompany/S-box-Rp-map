"""Finds the lines of the off-road network north of Kessler Quarry on the ground of world.cs and keeps them in mud_trails.json, which mud_snow_plan.py reads. Each leg runs from stop to stop: A* on a 5 m grid, where steep steps, side slopes and sharp turns cost far more than distance.
python blender_run.py mud_trails.py"""
import heapq, json, math
from pathlib import Path
import numpy as np
R = Path(__file__).resolve().parents[1]; N, C, G = 2048, 1.25, 5.0
h = np.fromfile(R / ".build/mudsnow_base_height.f32", "<f4").reshape(N, N).astype(float); g = h.reshape(512, 4, 512, 4).mean((1, 3))
for _ in range(5): g = (np.roll(g, 1, 0) + np.roll(g, -1, 0) + g * 2) / 4; g = (np.roll(g, 1, 1) + np.roll(g, -1, 1) + g * 2) / 4
gy, gx = np.gradient(g, G); keep = np.frombuffer((R / "tools/mountain_keep.bin").read_bytes(), "u1")[:1024 * 1024].reshape(1024, 1024).reshape(512, 2, 512, 2).max((1, 3)) > 0
g_, gxl, gyl = g.tolist(), gx.tolist(), gy.tolist(); K = 16; dirs = [(2, 0), (2, 1), (1, 1), (1, 2), (0, 2), (-1, 2), (-1, 1), (-2, 1), (-2, 0), (-2, -1), (-1, -1), (-1, -2), (0, -2), (1, -2), (1, -1), (2, -1)]
ci = lambda v: int((v + 1280) / G); box = (ci(790), ci(1226), ci(-160), ci(262)); used = {}


def leg(a, b, want, most, heading=None, side_cost=9.):
    """want = grade that is still cheap, most = never steeper (on the smoothed ground)."""
    s, e = (ci(a[0]), ci(a[1])), (ci(b[0]), ci(b[1])); cost, frm, q, done = {}, {}, [], set()
    for k in range(K) if heading is None else [(heading + t) % K for t in (-3, -2, -1, 0, 1, 2, 3)]: cost[(*s, k)] = 0; heapq.heappush(q, (0, *s, k))
    while q:
        c, i, j, k = heapq.heappop(q)
        if (i, j, k) in done: continue
        done.add((i, j, k))
        if abs(i - e[0]) <= 1 and abs(j - e[1]) <= 1:
            p = [(i, j, k)]
            while p[-1] in frm: p.append(frm[p[-1]])
            p = p[::-1]; return [((i + .5) * G - 1280, (j + .5) * G - 1280) for i, j, _ in p][1:-1] + [tuple(b)], p[-1][2]
        for t in (-2, -1, 0, 1, 2):
            n = (k + t) % K; dx, dy = dirs[n]; x, y = i + dx, j + dy
            if not (box[0] <= x < box[1] and box[2] <= y < box[3]) or keep[y, x]: continue
            L = math.hypot(dx, dy) * G; gr = abs(g_[y][x] - g_[j][i]) / L
            if gr > most: continue
            side = abs(-gxl[y][x] * dy + gyl[y][x] * dx) / math.hypot(dx, dy); nc = c + L * (1 + (gr / want) ** 4 * .6 + max(0, side - .3) ** 2 * side_cost + used.get((x, y), 0)) + abs(t) * 3.5
            if nc < cost.get((x, y, n), 1e9): cost[(x, y, n)] = nc; frm[(x, y, n)] = (i, j, k); heapq.heappush(q, (nc, x, y, n))
    raise SystemExit(f"no way from {a} to {b}")


def trail(stops, want, most, side_cost=9.):
    line, k = [tuple(stops[0])], None
    for a, b in zip(stops, stops[1:]): p, k = leg(a, b, want, most, k, side_cost); line += p
    for x, y in line:   # later trails keep off the earlier ones, except at their ends
        for i in range(-2, 3):
            for j in range(-2, 3): used[(ci(x) + i, ci(y) + j)] = 2.5
    return line


T = {}
T["gate"] = trail([(1056, -146), (1062, 8)], .13, .26)
T["green"] = trail([(1062, 8), (1052, 48), (1010, 96), (950, 74), (932, 40), (944, 0), (1000, -8), (1062, 8)], .14, .30)
T["black"] = trail([(944, 0), (958, -36), (1000, -62), (1064, -48), (1112, -16)], .24, .55, 3.)
T["spine"] = trail([(1051, 38), (1092, 44), (1150, 78), (1122, 112), (1062, 106), (1032, 97)], .2, .6, 5.)
T["climb"] = trail([(1010, 96), (1178, 226)], .14, .38)
for k, p in T.items():
    L = sum(math.dist(a, b) for a, b in zip(p, p[1:])); z = [g[ci(y), ci(x)] for x, y in p]; print(k, "metres", round(L), "z", [round(float(v)) for v in z[::max(1, len(z) // 14)]])
(R / "tools/mud_trails.json").write_text(json.dumps(T))
