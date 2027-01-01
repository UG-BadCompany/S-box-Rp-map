"""Step 2 of the far windows, in Blender, processor only:   python blender_run.py far_windows_make.py [try]     (started by far_windows.py make)
From windows.json (glass of the master), near.json (what the same windows show close by) and the finished shells it makes sheets of glowing panes for every cell: empty near by,
there from exactly the distance of the cell's shell. A window counts only if a ray from outside meets the shell at its place first; the pane lies 0.1 m before what the ray meets.
Same distance as the shell: the engine measures to the middle of a model's box, so every sheet carries two 5 mm specks on the corners of the shell's box.
What a window shows is what it shows close by:
  a painted room   the look of its own near pane (living_panes), with the glass and bars before it; without a near pane it is dark there, so it is dark here
  a real room      tint and brightness of the lamps behind the glass, by the engine's falloff, set against real game pictures (docs/shots/tg_n1.png); lamps cast no shadow and shine
                   through floors, here as there
Hours: every window has the circuit of its near pane or strongest lamp. BUDGET sheets are dealt to the cells so that all windows together are right for as many hours as possible.
Writes .build/opt/far/win/*.vmdl and list.json; with "try" into win_try, which nothing reads.
With "early" window sheets start at 100 m and light pools at 125 m instead of at the distance of the shell: real lamps end at 95 m or less, shells begin at 134 to 258 m, and
between the two a real room is dark. No sheet more, but they are drawn from nearer. Not yet looked at in the game."""
import collections, hashlib, json, math, re, sys, time
from pathlib import Path
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree
O = Path(__file__).resolve().parents[1] / ".build" / "opt"; F = O / "far"; W = F / ("win_try" if "try" in sys.argv[1:] else "win"); W.mkdir(exist_ok=True); U = 39.37008; C = 40 * U; t0 = time.time(); EARLY = "early" in sys.argv[1:]; BUDGET = 513   # sheets of windows: never more draw calls than the first version had
cells = {k: v for k, v in json.loads((F / "cells.json").read_text()).items() if "ids" in v}; box = json.loads((F / "shell_box.json").read_text()); win = json.loads((F / "windows.json").read_text("utf-8-sig"))
lamps = json.loads((F / "lamps.json").read_text("utf-8-sig")) if (F / "lamps.json").exists() else []
rnd = lambda *a: int(hashlib.md5("|".join(map(str, a)).encode()).hexdigest()[:8], 16) / 0xffffffff


near = json.loads((F / "near.json").read_text())

# ---- hours of a circuit, as Burns() works them out, over one night in quarters of an hour; evening hours count double
KINDS = [(m[0], *(float(x) for x in m[1:])) for m in re.findall(r'new IronvaleLampSort\( "(\w+)",\s*([\d.]+)f,\s*([\d.]+)f,\s*([\d.]+)f,\s*([\d.]+)f,\s*([\d.]+)f,\s*([\d.]+)f,\s*([\d.]+)f \)', (O.parents[1] / "ironvale_county/Assets/scripts/ironvale_data.csx").read_text("utf-8-sig"))]
NAMES = [k[0] for k in KINDS]; T = np.arange(17, 30.3, .25); Q = np.where((T >= 18.75) & (T < 24.5), 2.0, 1.0); assert len(KINDS) == 13, "the lamp table of ironvale_data.csx reads differently now"


def burns(kind, s, h):
    """Rows: seeds, columns: hours."""
    _, a0, b0, spread, late, day, _, _ = KINDS[kind]; s = np.atleast_1d(s)[:, None]; h = np.atleast_1d(h)[None, :]; a, b, d = s % 100 * .01, s // 100 % 100 * .01, s * 7919 % 10007 / 10007
    if b0 - a0 >= 24: return np.ones((s.shape[0], h.shape[1]), bool)
    within = lambda f, t: (h - f + 48) % 24 < (t - f + 48) % 24
    return ~((spread > 2) & (d >= late) & (d < late + .38)) & within(a0 + (a - .5) * spread, b0 + (b - .5) * spread) | (d < late) & within(19.6, 6.4) | (d > 1 - day)


# seeds a sheet may have: only of kinds that never burn by day, since a pane before the window would show in daylight too
FREE = [(k, s) for k in map(NAMES.index, ("window", "neon", "porch", "garden", "rural", "street")) for s in range(9973)]; FV = np.concatenate([burns(k, np.arange(9973), T) for k in map(NAMES.index, ("window", "neon", "porch", "garden", "rural", "street"))]).astype(np.float32)
twin, hrs = {}, {}


def hours(c):
    """Night hours of circuit c of the map."""
    if c not in hrs:
        hrs[c] = burns(near["kind"][c], near["seed"][c], T)[0].astype(np.float32)
        if NAMES[near["kind"][c]] not in ("window", "home"): hrs[c][T < 18.75] = 0   # lamps that burn by day too: nobody sees them through a window before dusk
    return hrs[c]


def stand_in(c):
    """The seed for a sheet that burns like circuit c: its own, if that kind is dark by day, else the most similar one."""
    if NAMES[near["kind"][c]] == "window": return near["kind"][c], near["seed"][c]
    k = hours(c).tobytes()
    if k not in twin: v = hours(c); twin[k] = FREE[int(((FV * (1 - v) + (1 - FV) * v) @ Q).argmin())]
    return twin[k]


# ---- what a window shows close by
grid = collections.defaultdict(list)
for i, p in enumerate(near["panes"]): grid[tuple(round(v / 2) for v in p["c"])].append(i)


def pane_of(w):
    k = [round(v / 2) for v in w["c"]]; best = None
    for i in range(27):
        for j in grid.get((k[0] + i % 3 - 1, k[1] + i // 3 % 3 - 1, k[2] + i // 9 - 1), ()):
            p = near["panes"][j]; r = [p["c"][x] - w["c"][x] for x in range(3)]
            if abs(r[2]) > .15 or p["n"][0] * w["n"][0] + p["n"][1] * w["n"][1] < .9: continue
            d = r[0] * w["n"][0] + r[1] * w["n"][1]
            if -1.4 < d < .3 and math.hypot(r[0] - d * w["n"][0], r[1] - d * w["n"][1]) < .15 and (best is None or abs(d) < best[0]): best = (abs(d), j)
    return None if best is None else best[1]


INDOOR = {"home", "office", "shop", "venue", "always"}; L = [l for l in near["lights"] if NAMES[near["kind"][l["circuit"]]] in INDOOR]; LP = np.array([l["p"] for l in L]); LR = np.array([l["r"] for l in L]); LK = np.array([KINDS[near["kind"][l["circuit"]]][7] for l in L])
LC = np.array([l["colour"] for l in L]) * LK[:, None]; LO = np.array([l["circuit"] for l in L])


def room(m, n, open_):
    """Colour (linear) seen in a window at m (metres) with a real room behind, and the circuit that rules it; None if it stays dark. The numbers 1.36 (window above the lamp: it shows
    lit walls and the ceiling) and .79 (below) and the tint of the glass come from seven storeys of windows around one lamp in docs/shots/tg_n1.png."""
    r = LP - m; d2 = (r ** 2).sum(1); ok = np.nonzero((d2 < LR ** 2) & (r[:, :2] @ np.array(n) < .3))[0]
    if not len(ok): return None
    e = (1 / np.maximum(d2[ok], 4) - 1 / LR[ok] ** 2) * np.where(r[ok, 2] < .8, 1.36, .79); col = LC[ok] * e[:, None] * np.array([.86, 1, .97]) * open_; sums = collections.Counter()
    for i, q in zip(ok, col): sums[LO[i]] += float(q[1])
    top = max(sums, key=lambda c: sums[c] * float(hours(c) @ Q)); v = hours(top); on = float(v @ Q)
    if not on: return None
    rgb = sum(q * float((hours(LO[i]) * v) @ Q) / on for i, q in zip(ok, col)); return rgb, int(top)


CELLS = json.loads((F / "glow_cells.json").read_text())   # far_windows.py glow(): 0-3 near looks, 4-7 the same behind glass and bars, then real rooms with their colour


def room_look(rgb):
    if rgb[1] < .022: return None   # as dark as the glass of the shell itself
    return min(range(8, len(CELLS)), key=lambda i: sum((math.log(max(rgb[k], 1e-4) / CELLS[i][k])) ** 2 * (1 if k == 1 else .5) for k in range(3)))


# ---- the shells as they stand
P, I = [], []
for k in cells:
    t = (F / f"cell_{k}.vmdl").read_text("utf-8"); at = np.array(cells[k]["at"])
    for q in t.split('_class = "RenderPrimitiveMesh" name = "far1')[1:]:
        v = np.array(re.findall(r"\[ (\S+), (\S+), (\S+) \]", q[q.index("position_3d"):q.index("face_vertices_stream_data")]), np.float64) + at; I.append(np.arange(len(v)).reshape(-1, 3) + sum(map(len, P))); P.append(v)
tree = BVHTree.FromPolygons(np.concatenate(P).tolist(), np.concatenate(I).tolist(), all_triangles=True); print("shells", len(cells), "triangles", sum(map(len, I)), "windows", len(win), flush=True)


def first(p, d, reach):
    at = 0.0
    for _ in range(30):
        h = tree.ray_cast(p + d * at, d, reach - at)
        if h[0] is None: return None
        at += h[3]
        if h[1].dot(d) < -.05: return at
        at += .05


def cell_of(x, y):
    """The shell whose cell holds the place, or the next one that has a shell."""
    a, b = math.floor(x / C), math.floor(y / C); near = [(abs(i) + abs(j), f"{a + i}_{b + j}") for i in (0, -1, 1) for j in (0, -1, 1)]; return next((k for _, k in sorted(near) if k in cells), None)


sheets, why = collections.defaultdict(list), collections.Counter(); taken = set(); tone, off_by, red = collections.Counter(), [], []; rows = collections.defaultdict(list); known = any("closed" in w for w in win)
if not known: print("windows.json is of the older kind: which windows are closed behind and which have glass before a painted room is guessed. Run far_windows.py list")
for w in win:
    c = Vector(w["c"]) * U; n = Vector((*w["n"], 0)).normalized(); r = Vector((0, 0, 1)).cross(n); wide, up = w["wide"], w["up"]; big = wide * up > 9; j = None if big else pane_of(w)
    if j is None and w.get("closed", w["paint"]): why["painted room, dark close by too"] += 1; continue
    if j is None and (big or wide > 5):   # a glass front: panes of a room's width in every storey
        nx, nz = max(1, round(wide / 3)), max(1, round(up / 3.7)); sx, sz = wide / nx, up / nz; parts = [((i + .5) * sx - wide / 2, (q + .56) * sz - up / 2, sx * .9, sz * .62 if nz > 1 else sz * .9) for i in range(nx) for q in range(nz)]
    else: parts = [(0, 0, wide, up)]
    for dx, dz, a, b in parts:
        m = c + r * (dx * U) + Vector((0, 0, dz * U)); key = (round(m.x / 20), round(m.y / 20), round(m.z / 20))
        if j is not None: p = near["panes"][j]; circuit = p["circuit"]; look = p["look"] + (4 if w.get("glazed", not w["paint"] or p["look"] != 3) else 0)
        else:
            q = room(np.array(m) / U, w["n"], .85 if big else .62); look = room_look(q[0]) if q else None
            if look is None: why["real room without a lamp that burns at night"] += 1; continue
            circuit = q[1]; tone[look] += 1; off_by.append(abs(math.log2(q[0][1] / CELLS[look][1]))); red.append(tuple(q[0] / q[0][1]))
        if not hours(circuit).any(): why["its lamp never burns at night"] += 1; continue
        if key in taken: why["twice"] += 1; continue
        d = first(m + n * (8 * U), -n, 9.2 * U)
        if d is None: why["no shell there"] += 1; continue
        off = 8 * U - d   # how far the shell lies before the glass
        if off > .9 * U: why["behind something or inside"] += 1; continue
        good = all((e := first(m + n * (8 * U) + r * (x * a * U) + Vector((0, 0, z * b * U)), -n, 9.4 * U)) is not None and 8 * U - e < off + .25 * U for x in (-.4, .4) for z in (-.4, .4))
        if not good: why["partly covered"] += 1; continue
        k = cell_of(m.x, m.y)
        if not k: why["cell without a shell"] += 1; continue
        taken.add(key); p = m + n * (off + .1 * U); hx, hz = r * (a * U / 2), Vector((0, 0, b * U / 2)); why["near pane" if j is not None else "real room"] += 1
        rows[k].append((circuit, (n, [p - hx - hz, p + hx - hz, p + hx + hz, p - hx + hz], look)))
print(dict(why), "| real rooms by field", dict(sorted(tone.items())), "brightness off by, in steps of 2, middle and 95 %", [round(sorted(off_by)[int(len(off_by) * x)], 2) for x in (.5, .95)], "red and blue against green, middle", [round(sorted(q[x] for q in red)[len(red) // 2], 2) for x in (0, 2)], flush=True)

# ---- which sheets: in every cell the circuits that put the most window hours right, the best of all cells until the budget is used
offers, plan = [], {}
for k, q in rows.items():
    V = np.stack([hours(c) for c, _ in q]); cand = sorted({stand_in(c) for c, _ in q}); X = np.concatenate([burns(a, s, T) for a, s in cand]).astype(np.float32); cost = (V * Q) @ (1 - X.T) + ((1 - V) * Q) @ X.T; now = V @ Q; seq = []   # cost: rows windows, columns candidates
    while True:
        gain = np.maximum(now[:, None] - cost, 0).sum(0); i = int(gain.argmax())
        if gain[i] < 3: break
        seq.append((float(gain[i]), i)); now = np.minimum(now, cost[:, i])
    plan[k] = (cand, cost, V, seq); offers += [(g, k, i) for i, (g, _) in enumerate(seq)]
use = collections.Counter(k for _, k, _ in sorted(offers, reverse=True)[:BUDGET]); seeds, right, dark = {}, [], 0; H = {h: [0, 0, 0] for h in (18, 19, 20, 21, 22, 23, 24, 25, 28)}
for k, q in rows.items():
    cand, cost, V, seq = plan[k]; mine = [i for _, i in seq[:use[k]]]; none = V @ Q
    for x, (c, pane) in enumerate(q):
        i = min(mine, key=lambda i: cost[x, i], default=None)
        if i is not None and cost[x, i] >= none[x]: i = None
        if i is not None: g = f"w{mine.index(i)}"; sheets[k, g].append(pane); seeds[k, g] = cand[i]
        else: dark += 1
        right.append(1 - (none[x] if i is None else cost[x, i]) / Q.sum())
        for h, z in H.items(): a = bool(hours(c)[int(round((h - T[0]) / .25))]); b = i is not None and bool(burns(*cand[i], h if h < 24 else h - 24)[0, 0]); z[0] += a; z[1] += b; z[2] += a == b
print("windows with a light at some time", len(right), "right for", f"{100 * sum(right) / max(1, len(right)):.1f} % of the night on average, left dark {dark}", "sheets wanted", len(offers), "used", len(seeds)); print("hour: lit close by / lit from afar / share in the same state", {h % 24: (a, b, round(z / max(1, len(right)), 3)) for h, (a, b, z) in H.items()}, flush=True)
pools = 0
for l in lamps:   # a pool of light on the ground under every street and yard lamp
    k = cell_of(l["x"] * U, l["y"] * U)
    if not k: continue
    g = l.get("grid"); n = 6 if g else 1; h = l["r"]   # laid over the ground in 6 x 6 pieces, so that kerbs and slopes do not cut it off
    at = lambda i, j: Vector((l["x"] + (i * 2 / n - 1) * h, l["y"] + (j * 2 / n - 1) * h, (g[j][i] if g else l["ground"]) + .3)) * U
    for i in range(n):
        for j in range(n):
            if math.hypot(max(0, abs(i + .5 - n / 2) - .5), max(0, abs(j + .5 - n / 2) - .5)) * 2 / n >= 1: continue   # the corners of the square are empty
            sheets[k, "p" + l["kind"]].append((Vector((0, 0, 1)), [at(i, j), at(i + 1, j), at(i + 1, j + 1), at(i, j + 1)], [(i / n, 1 - j / n), ((i + 1) / n, 1 - j / n), ((i + 1) / n, 1 - (j + 1) / n), (i / n, 1 - (j + 1) / n)]))
    pools += 1

for f in W.glob("*.vmdl"): f.unlink()
num = lambda v: "[ " + ", ".join(f"{x:.3f}" for x in v) + " ]"; out = []
for (k, g), q in sorted(sheets.items()):
    at = Vector(cells[k]["at"]); lo, hi = Vector(box[k]["mins"]), Vector(box[k]["maxs"]); V, N, T_, fs = [], [], [], []
    def quad(n, c4, uv):
        i = len(V); V.extend(x - at for x in c4); N.extend([n] * 4); T_.extend(uv); fs.append(f"{{ group_index = 0 vertices = [ {i}, {i + 1}, {i + 2}, {i + 3} ] }}")
    for n, c4, look in q:
        if isinstance(look, list): quad(n, c4, look)
        else: u, v = look % 4 * .25, look // 4 * .25; quad(n, c4, [(u + .01, v + .24), (u + .24, v + .24), (u + .24, v + .01), (u + .01, v + .01)])
    inside = all(lo.x - 9 < v.x < hi.x + 9 and lo.y - 9 < v.y < hi.y + 9 and lo.z - 9 < v.z < hi.z + 9 for v in V); a, b = Vector([min([lo[i]] + [v[i] for v in V]) for i in range(3)]), Vector([max([hi[i]] + [v[i] for v in V]) for i in range(3)])
    m0 = (lo + hi) / 2; half = Vector([max(b[i] - m0[i], m0[i] - a[i]) for i in range(3)])   # the box grows evenly, so that its middle stays
    for s in (-1, 1): x = m0 + half * s; e = -.2 * s; quad(Vector((0, 0, 1)), [Vector((x.x, x.y, x.z)) + at, Vector((x.x + e, x.y, x.z)) + at, Vector((x.x + e, x.y + e, x.z)) + at, Vector((x.x, x.y + e, x.z)) + at], [(.01, .01), (.02, .01), (.02, .02), (.01, .02)])
    mat = "materials/ironvale_far/pool.vmat" if g[0] == "p" else "materials/ironvale_far/glow.vmat"; name = f"win_{k}_{g}"; st = lambda n, t, v: f'{{ name = "{n}" type = "{t}" values = [ ' + ", ".join(v) + " ] }"
    (W / f"{name}.vmdl").write_text(f'''<!-- kv3 encoding:text:version{{e21c7f3c-8a33-41c5-9977-a76d3a32aa0d}} format:modeldoc30:version{{8c2d7a91-9c42-4bf0-883a-5a3b1762d4f1}} -->
{{ rootNode = {{ _class = "RootNode" children = [
{{ _class = "MaterialGroupList" children = [ {{ _class = "DefaultMaterialGroup" remaps = [ ] use_global_default = false global_default_material = "" }}, ] }},
{{ _class = "RenderMeshList" children = [ {{ _class = "RenderPrimitiveMesh" name = "far1" physics_hint = "None" mesh = {{
vertices_stream_data = {{ num_values = {len(V)} streams = [ {st("position", "position_3d", [num(v) for v in V])} ] }}
face_vertices_stream_data = {{ num_values = {len(V)} streams = [ {st("normal", "normal_3d", [num(v) for v in N])}, {st("texcoord", "texcoord_2d", [f"[ {a:.4f}, {b:.4f} ]" for a, b in T_])} ] }}
face_groups = [ "{mat}" ]
faces = [ {", ".join(fs)} ] }} }}, ] }},
{{ _class = "LODGroupList" children = [ {{ _class = "LODGroup" switch_threshold = 0.0 meshes = [ ] }}, {{ _class = "LODGroup" switch_threshold = {min(box[k]["switch"], (100 if g[0] == "w" else 125) * 1.72) if EARLY else box[k]["switch"]:.1f} meshes = [ "far1", ] }}, ] }},
]
model_archetype = "" primary_associated_entity = "" anim_graph_name = "" base_model_name = "" }} }}
''', "utf-8"); out.append(dict(name=name, cell=k, at=cells[k]["at"], group=g, kind=NAMES[seeds[k, g][0]] if g[0] == "w" else g[1:], seed=int(seeds[k, g][1]) if g[0] == "w" else int(rnd("pool", k) * 9972), panes=len(q), inside=inside))
(W / "list.json").write_text(json.dumps(out, indent=0)); w_ = [o for o in out if o["group"][0] == "w"]
print("models", len(out), "of them windows", len(w_), "panes", sum(o["panes"] for o in w_), "pools", pools, "grown boxes", sum(not o["inside"] for o in out), "s", round(time.time() - t0))
print("sheets lit at once:", {h: sum(bool(burns(*seeds[k, g], h)[0, 0]) for k, g in seeds) for h in (12, 18, 19, 20, 21, 22, 23, 0, 1, 4)})
