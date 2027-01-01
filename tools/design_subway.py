"""DESIGN ONLY (31 Dec 2026): routes of the subway and the sewer for the next big update, checked against the ground, roads and road tunnels. Builds nothing.
    python design_subway.py        prints grades, depth and clashes, writes .build/design_routes.json for the drawing (design_draw.ps1)
Rail height is the top of the rail. The coast stations lie below sea level: the sea's swimming volume now reaches under the town (to y 180) and must first be cut back to the shore line."""
import array, json, math
from pathlib import Path
R = Path(__file__).resolve().parent.parent; N = 2048
H = array.array("f"); H.frombytes((R / ".build/height.f32").read_bytes()); ROADS = json.loads((R / ".build/roads.json").read_text("utf-8-sig"))


def ground(x, y):
    fx, fy = min(max((x + 1280) / 1.25 - .5, 0), N - 1.01), min(max((y + 1280) / 1.25 - .5, 0), N - 1.01); i, j = int(fx), int(fy); u, w = fx - i, fy - j; h = lambda a, b: H[b * N + a]
    return h(i, j) * (1 - u) * (1 - w) + h(i + 1, j) * u * (1 - w) + h(i, j + 1) * (1 - u) * w + h(i + 1, j + 1) * u * w


def curve(p, step=6):   # closed smooth line through the points (Catmull-Rom)
    out = []; n = len(p)
    for k in range(n):
        a, b, c, d = (p[(k + q) % n] for q in (-1, 0, 1, 2)); m = max(2, int(math.dist(b[:2], c[:2]) / step))
        for s in range(m):
            t = s / m; out.append(tuple(.5 * (2 * b[i] + (c[i] - a[i]) * t + (2 * a[i] - 5 * b[i] + 4 * c[i] - d[i]) * t * t + (3 * b[i] - a[i] - 3 * c[i] + d[i]) * t ** 3) for i in range(2)))
    return out


# name, x, y, rail height; None = a bend between stations. Clockwise = "Outer", the other way = "Inner"
LINE = [("Civic Center", -330, -205, 21), (None, -420, 130, None), ("Fernhollow", -735, 545, 56), (None, -520, 800, None), ("Harlan Village", 20, 815, 80), (None, 420, 880, None), ("Corrow Lake", 745, 700, 102), (None, 830, 400, None), (None, 1010, 170, None), ("Mud Park", 1035, -100, 56), (None, 850, -120, None), (None, 650, -60, None),
        ("Foundry", 445, -190, 21), (None, 600, -500, None), ("Sable Heights", 930, -790, 38), (None, 760, -880, None), (None, 520, -790, None), ("Port Sable", 230, -845, 0), ("Beach Town", -140, -848, 0), (None, -500, -830, None), ("Badlands", -885, -650, 38), (None, -690, -420, None)]
pts = curve([(q[1], q[2]) for q in LINE]); st = []
for name, x, y, z in LINE:
    if name: k = min(range(len(pts)), key=lambda i: math.dist(pts[i], (x, y))); st.append((k, name, z))
st.sort(); n = len(pts); s = [0]
for i in range(1, n + 1): s.append(s[-1] + math.dist(pts[i - 1], pts[i % n]))
L = s[-1]; Z = [0] * n
for a in range(len(st)):
    (i, _, za), (j, _, zb) = st[a], st[(a + 1) % len(st)]; end = j if j > i else j + n
    for k in range(i, end + 1):   # level 60 m on both sides of a station, smooth in between
        d, D = (s[k % n] + (L if k >= n else 0)) - s[i], (s[j] + (L if end >= n and j <= i else 0)) - s[i]; t = min(1, max(0, (d - 60) / max(1, D - 120))); Z[k % n] = za + (zb - za) * (t * .8 + .2 * t * t * (3 - 2 * t))
tun = [(r["name"], p) for r in ROADS for p in r["pts"]]
print(f"SUBWAY loop {L:.0f} m, {len(st)} stations")
for a in range(len(st)):
    (i, na, za), (j, nb, zb) = st[a], st[(a + 1) % len(st)]; run = range(i, j if j > i else j + n); g = max(abs(Z[(k + 1) % n] - Z[k % n]) / max(.1, s[k % n + 1] - s[k % n]) for k in run); low = min(run, key=lambda k: ground(*pts[k % n]) - Z[k % n]); d = (s[j] - s[i]) % L; q = pts[low % n]
    clash = {}
    for k in run:
        x, y = pts[k % n]; z = Z[k % n]
        for nm, p in tun:
            if abs(p[0] - x) < 9 and abs(p[1] - y) < 9 and -7 < p[2] - z < 9: clash[nm] = (round(x), round(y), round(p[2] - z, 1))
    print(f"{na} -> {nb}: {d:.0f} m, steepest {100 * g:.1f} %, least cover {ground(*q) - Z[low % n]:.0f} m at {q[0]:.0f},{q[1]:.0f}; roads too near in height: {clash or 'none'}")
for i, name, z in st: x, y = pts[i]; print(f"  {name}: {x:.0f},{y:.0f} ground {ground(x, y):.0f} rail {z} depth {ground(x, y) - z:.0f}")
v, stop = 17, 22; lap = L / v + len(st) * (stop + 14); print(f"one lap about {lap / 60:.1f} min at {v * 3.6:.0f} km/h with {stop} s stops; with 4 trains each way one every {lap / 4 / 60:.1f} min")

grid = {r["id"]: (r["name"], r["pts"][0][:3], r["pts"][-1][:3]) for r in ROADS if r["id"] in "main civic mill depot granite canal market capitol union exchange".split()}
for k, q in grid.items(): print(k, q[0], [round(a) for a in q[1]], [round(a) for a in q[2]])
json.dump(dict(pts=[(round(x, 1), round(y, 1), round(z, 1)) for (x, y), z in zip(pts, Z)], stations=[(name, *[round(a, 1) for a in pts[i]], z) for i, name, z in st], length=L), (R / ".build/design_routes.json").open("w"))

# ------------------------------------------------------------------ the sewer under downtown: name, width, floor heights at both ends, corners
SEWER = [("Market trunk", 4.0, [(-530, -290, 34), (-330, -290, 32.6), (-228, -290, 32), (-130, -290, 33)]), ("Canal trunk", 3.2, [(-530, -90, 34.6), (-430, -90, 34), (-330, -90, 33.6), (-228, -90, 33.2)]), ("Capitol line", 2.6, [(-430, 10, 35), (-430, -90, 34), (-430, -290, 33.3), (-430, -390, 34)]),
         ("Union line", 2.8, [(-228, 10, 34), (-228, -90, 33.2), (-228, -290, 32), (-228, -390, 31)]), ("Granite line", 2.4, [(-530, -390, 35), (-430, -390, 34), (-228, -390, 31)]), ("Depot line", 2.2, [(-330, 10, 35), (-228, 10, 34)]),
         ("Old outfall", 3.4, [(-228, -390, 31), (-222, -520, 26), (-214, -700, 18), (-226, -860, 9.2), (-238, -960, 8.4), (-240, -1088, 7.6)]), ("Junction link", 1.6, [(-228, -100, 33.3), (-205, -138, 34.6), (-166, -138, 35.2)])]
total = 0
print("SEWER")
for name, w, p in SEWER:
    m = sum(math.dist(a[:2], b[:2]) for a, b in zip(p, p[1:])); total += m; worst, at = 1e9, None
    for a, b in zip(p, p[1:]):
        k = max(1, int(math.dist(a[:2], b[:2]) / 5))
        for q in range(k + 1):
            x, y, z = (a[i] + (b[i] - a[i]) * q / k for i in range(3)); c = ground(x, y) - z - 3.4
            if c < worst and (q < k - 2 or b is not p[-1]): worst, at = c, (round(x), round(y))
    near = min(((math.dist((x, y), q[:2]), round(z), round(q[2])) for q in [] for x, y, z in pts), default=None)
    print(f"  {name}: {m:.0f} m, width {w}, floor {p[0][2]} to {p[-1][2]}, least earth above the roof {worst:.1f} m at {at}")
sub = [(x, y, z) for (x, y), z in zip(pts, Z)]
for name, w, p in SEWER:
    for a, b in zip(p, p[1:]):
        for q in range(41):
            x, y, z = (a[i] + (b[i] - a[i]) * q / 40 for i in range(3))
            for u, v, r in sub:
                if abs(u - x) < 7 and abs(v - y) < 7 and -4 < z - (r + 6.5) < 1.2 or abs(u - x) < 7 and abs(v - y) < 7 and abs(z - r) < 6: print("   too near the subway:", name, round(x), round(y), "sewer", round(z, 1), "rail", round(r, 1)); break
            else: continue
            break
print(f"  together {total:.0f} m; outfall mouth ground: {[round(ground(-240, y), 1) for y in range(-900, -1101, -20)]}")
json.dump(dict(pts=[(round(x, 1), round(y, 1), round(z, 1)) for (x, y), z in zip(pts, Z)], stations=[(name, *[round(a, 1) for a in pts[i]], z, round(ground(*pts[i]))) for i, name, z in st], length=L, sewer=[(a, b, c) for a, b, c in SEWER], roads=[[(p[0], p[1]) for p in r["pts"][::3] + r["pts"][-1:]] for r in ROADS if not r["id"].startswith("t_")]), (R / ".build/design_routes.json").open("w"))
with (R / ".build/design_height.bin").open("wb") as f: f.write(bytes(min(255, max(0, int(ground(x * 4 - 1278, 1278 - y * 4) * .8 + 4))) for y in range(640) for x in range(640)))