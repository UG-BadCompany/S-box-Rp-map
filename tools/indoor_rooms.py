"""Room list and one or more views for every room (also the empty ones).
python indoor_rooms.py columns -> columns to scan; then indoor_rooms.cs until done; python indoor_rooms.py rooms -> .build/indoor_rooms.json (id, building, floor z, size, views, props) and a table.
A room = connected roofed floor where a person has 0.6 m to every side; doorways (up to 1.2 m) part rooms. Views see at least 85 % of the room's floor and every prop."""
import collections, json, math, sys
from sb import ROOT
B = ROOT / ".build"; what = sys.argv[1]; sys.argv = sys.argv[:1]
import indoor_rules as R
if what == "columns":
    C = {}
    pts = [(o["c"][0], o["c"][1], o["z0"], 5) for o in R.I] + [(m["c"][0], m["c"][1], m["c"][2] - 1, 8) for m in R.M if m["k"] == "door"] + [(m["p"][0], m["p"][1], m["p"][2] - 2, 6) for m in R.M if m["k"] == "lamp"]
    for x, y, z, r in pts:
        n = int(r * 2)
        for i in range(-n, n + 1):
            for j in range(-n, n + 1):
                if i * i + j * j <= n * n: k = (round(x * 2) + i, round(y * 2) + j); a = C.get(k); C[k] = (max(a[0], z + 1.5), min(a[1], z - 1.5)) if a else (z + 1.5, z - 1.5)
    (B / "indoor_columns.txt").write_text("\n".join(f"{k[0]} {k[1]} {v[0]:.2f} {v[1]:.2f}" for k, v in sorted(C.items()))); (B / "indoor_rooms_at.txt").write_text("0"); print(len(C), "columns")
else:
    col = collections.defaultdict(list)
    for l in open(B / "indoor_cells.txt", encoding="utf-8-sig"):
        f = l.rstrip("\n").split(" ", 6); col[(int(f[0]), int(f[1]))].append([float(f[2]), int(f[3]), float(f[4]), int(f[5]), f[6]])
    cell = {}
    for k, v in col.items():
        v.sort(key=lambda t: t[0]); v = [c for n, c in enumerate(v) if not (c[4] == "Terrain" and any(.02 < q[0] - c[0] < 1.3 and q[4] != "Terrain" for q in v[n + 1:n + 4]))]; low = -99  # ground under a floor slab does not count
        for c in v:
            if c[0] - low < 1.9: continue  # a table top or counter over the floor
            low = c[0]; cell[(k[0], k[1], c[0])] = c
    at = collections.defaultdict(list)
    for (i, j, z), c in cell.items(): at[(i, j)].append(z)
    def step(i, j, z): return next((q for q in at.get((i, j), ()) if abs(q - z) < .24), None)
    seen = set(); rooms = []
    for k, c in cell.items():
        if not c[1] or c[3] < 6 or k in seen: continue
        st = [k]; seen.add(k); got = []
        while st:
            i, j, z = st.pop(); got.append((i, j, z))
            for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                q = step(i + a, j + b, z)
                if q is not None and (i + a, j + b, q) not in seen and cell[(i + a, j + b, q)][1] and cell[(i + a, j + b, q)][3] >= 6: seen.add((i + a, j + b, q)); st.append((i + a, j + b, q))
        rooms.append(got)
    rooms = [r for r in rooms if len(r) >= 2]; O = collections.defaultdict(list)
    for o in R.I: O[(int(o["c"][0] // 4), int(o["c"][1] // 4))].append(o)
    def free(i, j, z): q = step(i, j, z); return q is not None
    out = []
    for r in rooms:
        zs = sorted(q[2] for q in r); z = zs[len(zs) // 2]; S = {(i, j) for i, j, _ in r}
        G = {(i + a, j + b) for i, j in S for a in (-1, 0, 1) for b in (-1, 0, 1) if free(i + a, j + b, z)}
        def sees(p, q):
            n = max(abs(q[0] - p[0]), abs(q[1] - p[1])); return all((round(p[0] + (q[0] - p[0]) * t / n), round(p[1] + (q[1] - p[1]) * t / n)) in G for t in range(1, n)) if n else True
        own = collections.Counter(cell[(i, j, q)][4] for i, j, q in r).most_common(1)[0][0]; xs = [i / 2 for i, j in S]; ys = [j / 2 for i, j in S]; props = []
        for a in range(int(min(xs) // 4) - 1, int(max(xs) // 4) + 2):
            for b in range(int(min(ys) // 4) - 1, int(max(ys) // 4) + 2):
                for o in O.get((a, b), ()):
                    if -.4 < o["z0"] - z < 3 and o["k"] not in ("door", "lamp") and any((round(o["c"][0] * 2) + u, round(o["c"][1] * 2) + v) in S for u in (-1, 0, 1) for v in (-1, 0, 1)): props.append(o)
        T = list(G); left = set(T); step_n = max(1, len(S) // 70); cand = sorted(S)[::step_n]; views = []
        while left and len(views) < 8 and len(left) > .15 * len(T):
            best = (0, None)
            for p in cand:
                vis = [q for q in left if .6 < math.dist(p, q) / 2 < 11 and sees(p, q)]
                if len(vis) <= best[0]: continue
                an = [(math.degrees(math.atan2(q[1] - p[1], q[0] - p[0])), q) for q in vis]
                for w in range(0, 360, 30):
                    g = [q for a, q in an if abs((a - w + 180) % 360 - 180) < 36]
                    if len(g) > best[0]: best = (len(g), (p, w, g))
            if not best[1] or (views and best[0] < max(6, .06 * len(T))): break
            p, w, g = best[1]; left -= set(g); views.append([p[0] / 2, p[1] / 2, round(z + 1.62, 2), w])
        out.append(dict(own=own, z=round(z, 2), area=round(len(G) / 4, 1), c=[round(sum(xs) / len(xs), 1), round(sum(ys) / len(ys), 1)], box=[min(xs), min(ys), max(xs), max(ys)], high=sorted(cell[(i, j, q)][2] for i, j, q in r)[len(r) // 2], views=views, props=len(props), kinds=collections.Counter(o["m"] for o in props).most_common(8)))
    out.sort(key=lambda r: (r["own"].split("/")[0], r["own"], r["z"], r["c"])); [r.update(id=n) for n, r in enumerate(out)]
    old = json.loads((B / "indoor_rooms.json").read_text("utf-8")) if (B / "indoor_rooms.json").exists() else []; (B / "indoor_rooms.json").write_text(json.dumps(out), "utf-8")
    t = collections.defaultdict(lambda: [0, 0, 0])
    for r in out: q = t[r["own"].split("/")[0]]; q[0] += 1; q[1] += len(r["views"]); q[2] += not r["props"]
    print(len(out), "rooms", sum(len(r["views"]) for r in out), "views"); [print(f"{k:28s} rooms {v[0]:4d} views {v[1]:4d} without props {v[2]}") for k, v in sorted(t.items())]
