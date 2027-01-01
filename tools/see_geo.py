"""Triangles of the baked structure in a box, from files: python see_geo.py x0 x1 y0 y1 z0 z1 [text in root or path]     joined by plane: normal, extent, material, area. Needs .build/opt (far_export.py)."""
import array, collections, json, math, sys
from pathlib import Path
O = Path(__file__).resolve().parents[1] / ".build" / "opt"; U = 39.37008; x0, x1, y0, y1, z0, z1 = map(float, sys.argv[1:7]); word = sys.argv[7] if len(sys.argv) > 7 else ""
obj = json.loads((O / "far_objects.json").read_text()); geo = json.loads((O / "geo.json").read_text()); f = open(O / "geo.bin", "rb"); G = collections.defaultdict(lambda: [0, [1e9] * 3, [-1e9] * 3, 0])
for o in obj:
    if o["model"] not in geo or word not in o["root"] + o["path"]: continue
    b, r = o["ball"], o["ball"][3] / U
    if not (x0 - r < b[0] / U < x1 + r and y0 - r < b[1] / U < y1 + r and z0 - r < b[2] / U < z1 + r): continue
    x, y, z, w = o["rot"]; m = [1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w), 2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w), 2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]
    for mat, at, n in geo[o["model"]]:
        f.seek(at * 36); a = array.array("f"); a.frombytes(f.read(n * 36))
        for t in range(n):
            P = []
            for c in range(3): v = [a[t * 9 + c * 3 + e] * o["scale"][e] for e in range(3)]; P.append([(m[e * 3] * v[0] + m[e * 3 + 1] * v[1] + m[e * 3 + 2] * v[2] + o["pos"][e]) / U for e in range(3)])
            lo, hi = [min(p[e] for p in P) for e in range(3)], [max(p[e] for p in P) for e in range(3)]
            if hi[0] < x0 or lo[0] > x1 or hi[1] < y0 or lo[1] > y1 or hi[2] < z0 or lo[2] > z1: continue
            e, g = [P[1][k] - P[0][k] for k in range(3)], [P[2][k] - P[0][k] for k in range(3)]; q = [e[1] * g[2] - e[2] * g[1], e[2] * g[0] - e[0] * g[2], e[0] * g[1] - e[1] * g[0]]; s = math.hypot(*q)
            if s < 1e-7: continue
            nn = tuple(round(k / s, 1) + 0 for k in q); G_ = G[mat.split("/")[-1][:-5], o["tint"], nn, round(sum(k / s * p for k, p in zip(q, P[0])), 2), o["path"]]; G_[0] += s / 2; G_[3] += 1; G_[1] = [min(i, j) for i, j in zip(G_[1], lo)]; G_[2] = [max(i, j) for i, j in zip(G_[2], hi)]
for (mat, tint, n, d, path), (a, lo, hi, k) in sorted(G.items(), key=lambda q: -q[1][0])[:int(sys.argv[8]) if len(sys.argv) > 8 else 40]: print(f"{a:8.2f} m2 n{n} x {lo[0]:.2f}..{hi[0]:.2f} y {lo[1]:.2f}..{hi[1]:.2f} z {lo[2]:.2f}..{hi[2]:.2f} {mat} {tint} {k} tri {path}")
