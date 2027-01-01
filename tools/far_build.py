"""Step 3 of the far versions: one simple closed shell per 40 m cell, seen instead of the real buildings from far away. Runs in Blender, processor only:
    python blender_run.py far_build.py -- all [fresh] part=0/2       (and part=1/2 beside it), then      python blender_run.py far_build.py -- join
    python blender_run.py far_build.py -- X_Y [X_Y ...] | -list      single cells (after far_export.py)
Writes only to .build/opt/far: shell models (.vmdl text), far.vmat with its two small pictures, cells.json (place, switch distance, counts) and pieces.json
{baked model: switch value from which it is not drawn}. Nothing goes into Assets here.

How a shell is made: every surface of the cell (walls, roofs, roads, doors in their closed place) keeps only the triangles that see the outside, glass counts as
closed and becomes dark and opaque, so nobody looks through an empty building; crumbs and thin strips go; flat neighbours are joined; every material becomes one
colour field of a single picture, so a cell is one draw. The shell lies 4 cm inside the real surface: while both are drawn, the real one wins.
Switching: shell from D = 2 x (radius + 60 m) from its middle, so its nearest wall is 120 m or more away (60 m in the low preset, which halves every distance).
A real part goes at D + the way from its own middle to the shell's middle + 2 m: it can only go when the shell is already there. No hole is possible."""
import collections, json, math, struct, sys, time, zlib
from pathlib import Path
import bmesh, bpy
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree
O = Path(__file__).resolve().parents[1] / ".build" / "opt"; F = O / "far"; F.mkdir(exist_ok=True); U = 39.37008; CELL, REACH = 40 * U, 60 * U; MOST = 2000; SW = 1.72   # switch value per metre: 1920 px wide, 80 degrees (50 x distance / 1144 px; checked in the engine with far_see.cs on 29 Dec)
BELOW = {"Underground Network", "Tunnels", "Caves", "Copperhead Mine"}; NEVER = {"Elevators"}; t0 = time.time()
geo = json.loads((O / "geo.json").read_text()); obj = json.loads((O / "far_objects.json").read_text()); raw = np.fromfile(O / "geo.bin", np.float32).reshape(-1, 3, 3); sw = json.loads((O / "swatch.json").read_text()); seen = json.loads((O / "open.json").read_text())
skip = lambda m: "decal" in m or "tallgrass" in m


def turn(q):
    x, y, z, w = q; return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]], np.float32)


def colour(mat, tint):
    if "glass" in mat: return (22, 28, 34, 1)
    if "water" in mat: return (26, 44, 46, 1)
    c = sw.get(mat, {"color": [.5, .5, .5]})["color"]; t = [float(v) for v in (tint or "1,1,1,1").split(",")][:3]; s = lambda v: round((max(0, min(1, v)) ** (1 / 2.2)) * 255 / 12) * 12   # linear averages to picture values, in steps so that few fields are needed
    return (min(255, s(c[0] * t[0])), min(255, s(c[1] * t[1])), min(255, s(c[2] * t[2])), 0)


cells, stay = collections.defaultdict(list), []
for i, o in enumerate(obj):
    if o["model"] not in geo: continue
    if o["root"] in BELOW | NEVER or o["ball"][3] > 60 * U: stay.append(i); continue
    cells[f"{math.floor(o['ball'][0] / CELL)}_{math.floor(o['ball'][1] / CELL)}"].append(i)
if "-list" in sys.argv: print(sorted(((len(v), k, collections.Counter(obj[i]["root"] for i in v).most_common(1)[0][0]) for k, v in cells.items()), reverse=True)[:60]); sys.exit()
part = next((a[5:].split("/") for a in sys.argv if a.startswith("part=")), None); CELLS = F / (f"cells_{part[0]}.json" if part else "cells.json"); join = "join" in sys.argv
if join: CELLS.write_text(json.dumps({k: v for f in sorted(F.glob("cells_[0-9].json")) for k, v in json.loads(f.read_text()).items() if k in cells}))
done0 = json.loads(CELLS.read_text()) if CELLS.exists() and "fresh" not in sys.argv else {}   # "all" goes on where it stopped, "all fresh" starts anew
mine = sorted(cells)[int(part[0])::int(part[1])] if part else sorted(cells); todo = [] if join else [c for c in mine if c not in done0] if "all" in sys.argv else [a for a in sys.argv[1:] if a in cells]
GH = np.fromfile(O.parent / "height.f32", np.float32).reshape(2048, 2048) if (O.parent / "height.f32").exists() else None   # what lies under the ground is not seen from outside


def below(p):
    if GH is None: return np.zeros(len(p), bool)
    x, y = (np.clip((p[:, i] / U + 1280) / 1.25, 0, 2047).astype(int) for i in (0, 1)); return p[:, 2] / U < GH[y, x] - .6


tris = {}


def world(i):
    if i not in tris:
        o = obj[i]; q = [(raw[a:a + n], m) for m, a, n in geo[o["model"]] if not skip(m)]
        if q: tris[i] = ((np.concatenate([w for w, _ in q]) * np.array(o["scale"], np.float32)) @ turn(o["rot"]).T + np.array(o["pos"], np.float32), sum(([colour(m, o["tint"])] * len(w) for w, m in q), []))
        else: tris[i] = (np.zeros((0, 3, 3), np.float32), [])
    return tris[i]


k = np.arange(40) + .5; ph = np.arccos(1 - 2 * k / 40); th = math.pi * (1 + 5 ** .5) * k; D = np.stack([np.cos(th) * np.sin(ph), np.sin(th) * np.sin(ph), np.cos(ph)], 1); D = D[D[:, 2] > -.22]; DL = [tuple(map(float, d)) for d in D]
fields = {c: n for n, c in enumerate(sorted({",".join(map(str, colour(m, o["tint"]))) for o in obj if o["model"] in geo for m, _, _ in geo[o["model"]]} | {"22,28,34,0"}))}   # the same numbers in every part
if "keep" in sys.argv or "join" not in sys.argv and "all" not in sys.argv:   # shells that stay use the installed picture: its fields keep their places, new colours come behind them
    was = json.loads((F / "fields_installed.json").read_text()) if (F / "fields_installed.json").exists() else {}
    if was:
        for c in list(fields): was.setdefault(c, len(was))
        fields = was


def field(c):
    return fields[",".join(map(str, c))]


num = lambda v: "[ " + ", ".join(f"{c:.3f}" for c in v) + " ]"


def primitive(name, faces, cols):
    """One mesh of at most MOST triangles; every corner its own place on the picture, because a triangle without picture area can kill the compiler."""
    V = faces.reshape(-1, 3); n = np.cross(faces[:, 1] - faces[:, 0], faces[:, 2] - faces[:, 0]); n /= np.linalg.norm(n, axis=1)[:, None]; uv = []
    for c in cols:
        f = field(c); x, y = (f % 32 + .5) / 32, (f // 32 + .5) / 32; uv += [f"[ {x - .006:.5f}, {y - .006:.5f} ]", f"[ {x + .006:.5f}, {y - .006:.5f} ]", f"[ {x:.5f}, {y + .006:.5f} ]"]
    s = lambda n, t, v: f'{{ name = "{n}" type = "{t}" values = [ ' + ", ".join(v) + " ] }"
    return f'''{{ _class = "RenderPrimitiveMesh" name = "{name}" physics_hint = "None" mesh = {{
vertices_stream_data = {{ num_values = {len(V)} streams = [ {s("position", "position_3d", [num(v) for v in V])} ] }}
face_vertices_stream_data = {{ num_values = {len(V)} streams = [ {s("normal", "normal_3d", [num(v) for v in np.repeat(n, 3, 0)])}, {s("texcoord", "texcoord_2d", uv)} ] }}
face_groups = [ "materials/ironvale_far/far.vmat" ]
faces = [ {", ".join(f"{{ group_index = 0 vertices = [ {3 * i}, {3 * i + 1}, {3 * i + 2} ] }}" for i in range(len(faces)))} ] }} }}'''


def hits(tree, p, d, reach):
    """All faces along a ray: (distance, normal, index)."""
    p, d, at, out = Vector(p), Vector(d), 0.0, []
    while len(out) < 12:
        h = tree.ray_cast(p + d * at, d, reach - at)
        if h[0] is None: break
        out.append((at + h[3], h[1], h[2])); at += h[3] + .02
        if at >= reach: break
    return out


def simplify(T, cols, weld, angle, crumb, thin, inset):
    """Joins equal corners, drops crumbs, dissolves flat neighbours of one colour, moves the skin inwards."""
    ids = {c: n for n, c in enumerate(sorted(set(cols)))}; names = sorted(set(cols)); bm = bmesh.new(); at = {}; spot = {}; P = np.round(T / weld).astype(np.int64)
    for t, pk, c in zip(T, P, cols):
        v = []; n = np.cross(t[1] - t[0], t[2] - t[0]); ax = int(np.argmax(np.abs(n))); side = (ax, bool(n[ax] > 0))   # the two sides of a pane never share corners: joined flat, they cancelled each other and whole glass fronts were lost
        for q, key in zip(t, map(tuple, pk)):
            place = spot.setdefault((key, c), q.tolist()); key = (key, c, side)   # one place for all sides of a colour (no gaps along ribs), but not shared with the layer above or below
            if key not in at: at[key] = bm.verts.new(place)
            v.append(at[key])
        if len({x.index if x.index >= 0 else id(x) for x in v}) < 3 or len(set(map(id, v))) < 3: continue
        try: f = bm.faces.new(v); f.material_index = ids[c]
        except ValueError: pass   # the same triangle twice
    bm.verts.index_update(); done = set(); kill = []; cellof = collections.defaultdict(list); glass = {n for c, n in ids.items() if c[3]}
    for v in bm.verts: cellof[tuple(int(c // 10) for c in v.co)].append(v)   # loose pieces that lie side by side count as one: roof tiles, boards
    for v in bm.verts:   # crumbs: loose groups smaller than crumb inches
        if v.index in done: continue
        group, stack = [], [v]; done.add(v.index)
        while stack:
            a = stack.pop(); group.append(a)
            for e in a.link_edges:
                b = e.other_vert(a)
                if b.index not in done: done.add(b.index); stack.append(b)
            for b in cellof[tuple(int(c // 10) for c in a.co)]:
                if b.index not in done: done.add(b.index); stack.append(b)
        c = [[w.co[i] for w in group] for i in range(3)]; d = [max(x) - min(x) for x in c]
        if (max(d) < crumb or sorted(d)[1] < thin) and not any(f.material_index in glass for w in group for f in w.link_faces): kill += group
    bmesh.ops.delete(bm, geom=kill, context="VERTS")
    if angle: bmesh.ops.dissolve_limit(bm, angle_limit=math.radians(angle), use_dissolve_boundaries=False, verts=bm.verts[:], edges=bm.edges[:], delimit={"MATERIAL"})
    bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.normal_update()
    if inset:
        tree = BVHTree.FromBMesh(bm); room = {}   # a sheet thinner than two insets would be turned inside out: its lower side came to lie over the roof and threw a shadow on it (convention hall)
        for f in bm.faces:
            m = f.calc_center_median(); room[f.index] = min([inset] + [h[0] * .3 for h in hits(tree, m - f.normal * .02, -f.normal, 3.4 * inset) if h[1].dot(f.normal) < -.5])
        for v in bm.verts: v.co -= v.normal * min([room[f.index] for f in v.link_faces] or [inset])
    out = np.array([[w.co[:] for w in f.verts] for f in bm.faces], np.float32).reshape(-1, 3, 3); mc = [names[f.material_index] for f in bm.faces]; bm.free()
    ok = np.linalg.norm(np.cross(out[:, 1] - out[:, 0], out[:, 2] - out[:, 0]), axis=1) > .5 if len(out) else np.zeros(0, bool); return out[ok], [c for c, k in zip(mc, ok) if k]


def spread(t, m2):
    """Points over a triangle, 4 and one more per square metre up to 40, in an uneven order: at regular ones a whole glass front lay behind its own bars every time."""
    out = [(t[0] + t[1] + t[2]) / 3]
    for k in range(1, 4 + int(min(36, m2))):
        x, y = (k * .7548776662) % 1, (k * .5698402910) % 1
        if x + y > 1: x, y = 1 - x, 1 - y
        out.append(t[0] + (t[1] - t[0]) * x + (t[2] - t[0]) * y)
    return out


def soup(L): return BVHTree.FromPolygons(L.reshape(-1, 3).tolist(), np.arange(len(L) * 3).reshape(-1, 3).tolist(), all_triangles=True)


def units(L): n = np.cross(L[:, 1] - L[:, 0], L[:, 2] - L[:, 0]); a = np.linalg.norm(n, axis=1); return n / a[:, None], a / 2


def topped(L, c):
    """Undersides close below a roof or slab go: nobody sees them from afar, and flattened apart from the roof they came to lie over it in places."""
    if not len(L): return L, c
    N, a = units(L); tree = soup(L); mid = L.mean(1); keep = [not (N[i][2] < -.5 and any(h[1][2] > .3 for p in spread(L[i], 4) for h in hits(tree, p + N[i] * 6, -N[i], 22))) for i in range(len(L))]
    return L[np.array(keep)], [k for k, q in zip(c, keep) if q]


def lined(L, c):
    """Large faces get a dark back, so that an open window shows a dark room and not the sky behind the house. Not under ceilings (their back would lie in the roof
    above, the streaks on the convention hall) and not where the wall has its own other side."""
    if not len(L): return L, c
    N, a = units(L); tree = soup(L); big = (a > 1.5 * U * U) & (N[:, 2] > -.5); mid = L.mean(1)
    for i in np.nonzero(big)[0]:
        if any(np.dot(h[1], N[i]) < -.5 for h in hits(tree, mid[i] + N[i] * 4, -N[i], 1.2 * U)): big[i] = False   # from 4 inches before it: the inset has pushed the two sides of a thin sheet through each other
    return np.concatenate([L, L[big][:, ::-1] - N[big][:, None, :] * 1.5]), c + [(22, 28, 34, 0)] * int(big.sum())


def layered(L, c, gap):
    """Surfaces closer than gap one over the other flicker far away. What is wholly covered goes; a sheet of another colour that lies on something is lifted to a full gap."""
    if len(L) < 2: return L, c
    N, a = units(L); tree = soup(L); mid = L.mean(1); keep = np.ones(len(L), bool); on = {}
    for i in range(len(L)):
        free = False; over = []
        for p in spread(L[i], a[i]):
            front = [h for h in hits(tree, p - N[i] * .3, N[i], gap + .3) if h[2] != i and np.dot(h[1], N[i]) > .95 and (h[0] > .36 or a[h[2]] < a[i] or a[h[2]] == a[i] and h[2] > i)]; free |= not front
            over += [(max(0, h[0] - .3), h[2]) for h in hits(tree, p + N[i] * .3, -N[i], gap + .3) if h[2] != i and c[h[2]] != c[i] and np.dot(h[1], N[i]) > .95 and (h[0] > .36 or a[h[2]] > a[i] or a[h[2]] == a[i] and h[2] < i)]
        keep[i] = free or c[i][3] == 1 and a[i] > 1.5 * U * U
        if over: on[i] = over
    lift = {}

    def up(i, path=()):
        if i in lift or i in path or len(path) > 5: return lift.get(i, 0)
        lift[i] = max([0] + [up(j, path + (i,)) + gap - g for g, j in on.get(i, []) if keep[j]]); return lift[i]
    s = np.array([min(up(i), 3 * gap) for i in range(len(L))], np.float32)
    # On walls the lower surface goes back instead of the upper one coming forward: sign letters are objects of their own, a few centimetres before the wall, and window bars moved forward cut through them.
    wall = np.abs(N[:, 2]) < .5; s[wall] = 0; under = {}
    for i, q in on.items():
        if wall[i] and keep[i]:
            for g, j in q: under.setdefault(j, []).append((g, i))
    sunk = {}

    def down(j, path=()):
        if j in sunk or j in path or len(path) > 5: return sunk.get(j, 0)
        sunk[j] = max([0] + [down(i, path + (j,)) + gap - g for g, i in under.get(j, [])]); return sunk[j]
    for j in list(under): s[j] = -min(down(j), 3 * gap)
    L = L + N[:, None, :] * s[:, None, None]; return L[keep], [k for k, q in zip(c, keep) if q]


INST = {k: v for k, v in json.loads((F / "cells_parts.json").read_text()).items() if "ids" in v} if "keep" in sys.argv else {}   # "keep": new shells for parts that are installed already
ONE = set(json.loads((F / "one_level.json").read_text())) if (F / "one_level.json").exists() else set()   # cells whose coarse far shell had holes (steep roads): the near shell stays to the end
report = dict(done0)
for n, cell in enumerate(todo):
    ids = cells[cell]; cx, cy = map(int, cell.split("_")); T, cols = [], []
    for i in ids: w, c = world(i); T.append(w); cols += c
    T = np.concatenate(T)
    if not len(T): continue
    lo, hi = T.min((0, 1)) - REACH, T.max((0, 1)) + REACH; near = [world(i)[0] for a in range(cx - 3, cx + 4) for b in range(cy - 3, cy + 4) for i in cells.get(f"{a}_{b}", [])]; near = np.concatenate(near + [world(i)[0] for i in stay if obj[i]["root"] not in BELOW and obj[i]["ball"][3] < 400 * U]); a0, a1 = near.min(1), near.max(1); near = near[np.all((a1 > lo) & (a0 < hi), 1)]
    nl = np.stack([np.linalg.norm(near[:, (j + 1) % 3] - near[:, j], axis=1) for j in range(3)]).max(0); na = np.linalg.norm(np.cross(near[:, 1] - near[:, 0], near[:, 2] - near[:, 0]), axis=1); solidN = (na > 60) & (na / np.maximum(nl, 1e-6) > 4); uq, inv = np.unique(np.round(near.reshape(-1, 3), 1), axis=0, return_inverse=True); tree = BVHTree.FromPolygons(uq.tolist(), inv.reshape(-1, 3).tolist(), all_triangles=True)
    e1, e2 = T[:, 1] - T[:, 0], T[:, 2] - T[:, 0]; N = np.cross(e1, e2); A = np.linalg.norm(N, axis=1) / 2; longest = np.maximum(np.maximum(np.linalg.norm(e1, axis=1), np.linalg.norm(e2, axis=1)), np.linalg.norm(e2 - e1, axis=1)); fine = A > 4; thin = (A < 30) | (2 * A / np.maximum(longest, 1e-6) < 4); N /= np.maximum(2 * A, 1e-9)[:, None]; keep = np.zeros(len(T), bool)
    front = N @ D.T > .08; mid = T.mean(1); fine &= ~below(mid)
    for i in np.nonzero(fine)[0]:
        pts = [mid[i]] if A[i] < 1500 else spread(T[i], A[i] / U / U)
        for p in pts:
            q = tuple(map(float, p + N[i] * 1.2)); hit = False
            for j in np.nonzero(front[i])[0]:
                if tree.ray_cast(q, DL[j], REACH)[0] is None: hit = True; break
            if hit: keep[i] = True; break
        if keep[i] and thin[i] and not cols[i][3] and N[i][2] < .3:   # never on roofs and ground: tiles and road lines are the colour one sees
              # a narrow strip goes only when a surface lies close behind it: trim on a wall goes, the tiles of a roof stay
            h = tree.ray_cast(tuple(map(float, mid[i] - N[i] * .4)), tuple(map(float, -N[i])), 14); keep[i] = not (h[0] is not None and float(np.dot(h[1], N[i])) > .3 and solidN[h[2]])   # and only when that surface is no narrow strip itself: the ribs of a sheet wall took each other out
    out = [c for c, k in zip(cols, keep) if k]; L1, c1 = simplify(T[keep], out, .75, 5, 1.0 * U, .3 * U, .04 * U); L2, c2 = simplify(L1, c1, .75, 9, 2.5 * U, .9 * U, 0) if len(L1) else (L1, c1)
    if not len(L1): report[cell] = {"empty": True}; continue
    if len(L2) < 8 or len(L2) > .8 * len(L1) or cell in ONE: L2, c2 = L1[:0], []
    L1, c1 = layered(*lined(*topped(L1, c1)), 5); L2, c2 = layered(*lined(*topped(L2, c2)), 16)   # the dark backs are surfaces too: what lies close over them is lifted
    mn, mx = L1.min((0, 1)), L1.max((0, 1)); o = (mn + mx) / 2; rad = float(np.linalg.norm(mx - mn)) / 2 / U; Dm = 2 * (rad + 60); parts, groups = [], []
    if cell in INST: Dm = min(Dm, INST[cell]["metres"] + 1.9 - math.dist(o.tolist(), INST[cell]["at"]) / U)   # the real parts in the project keep their distances: the shell must still be there first
    for lv, (L, c) in enumerate(((L1, c1), (L2, c2)), 1):
        if not len(L): continue
        q = np.argsort([field(x) for x in c], kind="stable"); L, c = L[q] - o, [c[i] for i in q]; names = []
        for s in range(0, len(L), MOST): names.append(f"far{lv}_{s // MOST}"); parts.append(primitive(names[-1], L[s:s + MOST], c[s:s + MOST]))
        groups.append((Dm * SW if lv == 1 else max(Dm * 2.2, 480) * SW, names))
    body = f'''<!-- kv3 encoding:text:version{{e21c7f3c-8a33-41c5-9977-a76d3a32aa0d}} format:modeldoc30:version{{8c2d7a91-9c42-4bf0-883a-5a3b1762d4f1}} -->
{{ rootNode = {{ _class = "RootNode" children = [
{{ _class = "MaterialGroupList" children = [ {{ _class = "DefaultMaterialGroup" remaps = [ ] use_global_default = false global_default_material = "" }}, ] }},
{{ _class = "RenderMeshList" children = [ {", ".join(parts)}, ] }},
{{ _class = "LODGroupList" children = [ {{ _class = "LODGroup" switch_threshold = 0.0 meshes = [ ] }}, {", ".join(f'{{ _class = "LODGroup" switch_threshold = {s:.1f} meshes = [ ' + "".join(chr(34) + x + chr(34) + ", " for x in m) + "] }" for s, m in groups)}, ] }},
]
model_archetype = "" primary_associated_entity = "" anim_graph_name = "" base_model_name = "" }} }}
'''
    (F / f"cell_{cell}.vmdl").write_text(body, "utf-8"); report[cell] = dict(at=[round(float(v), 2) for v in o], radius=round(rad, 1), metres=round(Dm, 1), root=collections.Counter(obj[i]["root"] for i in ids).most_common(1)[0][0], objects=len(ids), moving=sum(obj[i]["moves"] for i in ids), materials=len({(m, obj[i]["tint"]) for i in ids for m, _, _ in geo[obj[i]["model"]]}), near=int(len(T)), outside=int(keep.sum()), far1=len(L1), far2=len(L2), draws1=math.ceil(len(L1) / MOST), draws2=math.ceil(len(L2) / MOST), kb=round(len(body) / 1024), ids=[obj[i]["id"] for i in ids])
    r = report[cell]; print(cell, r["root"], "objects", r["objects"], "tris", r["near"], "seen from outside", r["outside"], "far", r["far1"], r["far2"], "radius", r["radius"], "from", r["metres"], "m, s", round(time.time() - t0), f"[{n + 1}/{len(todo)}]", flush=True)
    if time.time() - t0 > 420: print("STOPPED for time after", n + 1, "of", len(todo)); break
CELLS.write_text(json.dumps(report)); (F / "fields.json").write_text(json.dumps(fields)); assert len(fields) <= 1024, len(fields)
gone = {}
for c in report.values():
    if "ids" not in c: continue
    by = {o["id"]: o for o in obj} if not gone else by   # noqa
    for i in c["ids"]: o = by[i]; d = c["metres"] + math.dist(o["ball"][:3], c["at"]) / U + 2; s = max(abs(k) for k in o["scale"]) or 1; gone[o["model"]] = max(gone.get(o["model"], 0), round(d * SW / s, 1))
for m in geo:   # fields of crops are not in the shells: they stay visible
    if any("tallgrass" in q for q, _, _ in geo[m]): gone.pop(m, None)
for i in stay: gone.pop(obj[i]["model"], None)   # also used underground, in a lift or as a very large part: never hidden
if not part: (F / "pieces.json").write_text(json.dumps(gone))


def png(path, a):
    h, w = a.shape[:2]; ch = 1 if a.ndim == 2 else 3; rawb = b"".join(b"\0" + a[y].tobytes() for y in range(h)); ck = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d)); path.write_bytes(b"\x89PNG\r\n\x1a\n" + ck(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 2 if ch == 3 else 0, 0, 0, 0)) + ck(b"IDAT", zlib.compress(rawb, 6)) + ck(b"IEND", b""))


pic, rough = np.zeros((256, 256, 3), np.uint8), np.full((256, 256), 215, np.uint8)
for k, f in fields.items(): c = [int(v) for v in k.split(",")]; y, x = f // 32 * 8, f % 32 * 8; pic[y:y + 8, x:x + 8] = c[:3]; rough[y:y + 8, x:x + 8] = 60 if c[3] else 215
png(F / "far_color.png", pic); png(F / "far_rough.png", rough); P = "materials/ironvale_far/"
(F / "far.vmat").write_text(f'''// Generated by tools/far_build.py
Layer0
{{
	shader "shaders/complex.shader"
	TextureColor "{P}far_color.png"
	TextureNormal "materials/default/default_normal.tga"
	TextureRoughness "{P}far_rough.png"
	g_flMetalness "0.000"
}}
''', "utf-8"); print("cells", len(report), "fields", len(fields), "pieces with a far switch", len(gone), "seconds", round(time.time() - t0))
