"""Turns the sign texts of letters_export.cs into flat models with real letter outlines. Runs in Blender: python blender_run.py letters_mesh.py
Outline of each wording: contour of its 128 px picture at half coverage, straightened to a quarter pixel, then triangulated with its holes. One model per
area, colour, root and door. File names come from the content, so an unchanged sign keeps its model. Writes .build/bake/lettering.txt for bake_scene.cs."""
import json, struct, sys, time
from pathlib import Path
import numpy as np
from mathutils import Vector
from mathutils.geometry import tessellate_polygon

ROOT = Path(__file__).resolve().parents[1]; SRC = ROOT / ".build" / "letters"; ASSETS = ROOT / "ironvale_county" / "Assets"
MOD = ASSETS / "models" / "ironvale" / "letters"; MAT = ASSETS / "materials" / "ironvale_letters"; MOD = Path(sys.argv[1]) if len(sys.argv) > 1 else SRC / "out"   # never straight into Assets: test_letters.py first
MOD.mkdir(parents=True, exist_ok=True); MAT.mkdir(parents=True, exist_ok=True)
VERSION, TOL = "4", .34
t0 = time.time()


def loops(a):
    """Closed outlines at value .5, inside always on the same side."""
    a = np.pad(a, 1); i = a > .5; n = i[:-1, :-1] * 8 + i[:-1, 1:] * 4 + i[1:, 1:] * 2 + i[1:, :-1]; step = {}
    for y, x in zip(*np.nonzero((n > 0) & (n < 15))):
        y, x = int(y), int(x); c = (i[y, x], i[y, x + 1], i[y + 1, x + 1], i[y + 1, x]); e = ((0, x, y), (1, x + 1, y), (0, x, y + 1), (1, x, y))   # corners and edges clockwise from top left
        for k in range(4):
            if not c[k] and c[(k + 1) % 4]:   # the edge where the way round goes inside; find where it comes out again
                j = (k + 1) % 4
                while c[(j + 1) % 4]: j = (j + 1) % 4
                step[(e[j], x, y)] = e[k]
    nxt = {}
    for (start, _, _), end in step.items(): nxt[start] = end

    def pos(e):
        d, x, y = e; p, q = (a[y, x], a[y, x + 1]) if d == 0 else (a[y, x], a[y + 1, x]); t = (.5 - p) / (q - p); return (x + t - .5, y - .5) if d == 0 else (x - .5, y + t - .5)
    out = []
    while nxt:
        s, e = next(iter(nxt.items())); line = [pos(s)]; del nxt[s]
        while e != s: line.append(pos(e)); e = nxt.pop(e)
        out.append(line)
    return out


def thin(p):
    """Douglas-Peucker on a closed line."""
    p = np.array(p); far = int(np.argmax(((p - p[0]) ** 2).sum(1))); keep = {0, far}; todo = [(0, far), (far, len(p))]; q = np.vstack([p, p[:1]])
    while todo:
        s, e = todo.pop()
        if e - s < 2: continue
        d = q[e] - q[s]; l = np.hypot(*d); m = q[s + 1:e] - q[s]; h = np.abs(m[:, 0] * d[1] - m[:, 1] * d[0]) / l if l > 1e-9 else np.hypot(m[:, 0], m[:, 1]); k = int(np.argmax(h))
        if h[k] > TOL: keep.add(s + 1 + k); todo += [(s, s + 1 + k), (s + 1 + k, e)]
    return p[sorted(keep)]


def edges(T):
    """Outline of a triangulated shape: the edges that belong to one triangle only, in the triangle's own sense."""
    e = {(t[i], t[(i + 1) % 3]) for t in T for i in range(3)}; return [(a, b) for a, b in e if (b, a) not in e]


area = lambda p: .5 * float(np.sum(p[:, 0] * np.roll(p[:, 1], -1) - np.roll(p[:, 0], -1) * p[:, 1]))


def inside(pt, poly):
    x, y = pt; a, b = poly, np.roll(poly, -1, 0); c = (a[:, 1] > y) != (b[:, 1] > y); return bool(np.count_nonzero(c & (x < (b[:, 0] - a[:, 0]) * (y - a[:, 1]) / np.where(c, b[:, 1] - a[:, 1], 1) + a[:, 0])) % 2)


def shape(name):
    """(points, triangles) of one wording in picture pixels, kept in a cache file."""
    f = SRC / f"{name}.v{VERSION}.json"
    if f.exists(): return json.loads(f.read_text())
    raw = (SRC / f"{name}.bin").read_bytes(); w, h = struct.unpack("<ii", raw[:8]); a = np.frombuffer(raw, np.uint8, w * h, 8).reshape(h, w) / 255.0
    lines = [q for q in (thin(p) for p in loops(a)) if len(q) > 2 and abs(area(q)) > 1.2]; big = max(lines, key=lambda q: abs(area(q))); sign = np.sign(area(big))
    outer = [q for q in lines if np.sign(area(q)) == sign]; holes = [q for q in lines if np.sign(area(q)) != sign]; group = [[q] for q in outer]
    for o in holes:
        home = [g for g in group if inside(o[0], g[0])]
        if home: min(home, key=lambda g: abs(area(g[0]))).append(o)
    P, T = [], []
    for g in group:
        pts = np.vstack(g); base = len(P); P += [[round(float(x), 2), round(float(y), 2)] for x, y in pts]
        for t in tessellate_polygon([[Vector((x, y, 0)) for x, y in q] for q in g]):
            a0, b0, c0 = (pts[i] for i in t); cr = (b0[0] - a0[0]) * (c0[1] - a0[1]) - (b0[1] - a0[1]) * (c0[0] - a0[0])
            if abs(cr) > 1e-4: T.append([base + i for i in (t if cr < 0 else t[::-1])])   # one turning sense for all
    f.write_text(json.dumps([P, T])); return P, T


def fnv(text):
    h = 14695981039346656037
    for b in text.encode(): h = ((h ^ b) * 1099511628211) & 0xffffffffffffffff
    return f"{h:016x}"


def put(p, text):
    data = text.encode()
    if not p.exists() or p.read_bytes() != data: p.write_bytes(data); return 1
    return 0


def vmat(c):
    n = "ink_" + "".join(f"{max(0, min(255, round(v * 255))):02x}" for v in c)
    put(MAT / f"{n}.vmat", f'''// Generated by tools/letters_mesh.py

Layer0
{{
	shader "shaders/complex.shader"

	TextureColor "[{c[0]:.6f} {c[1]:.6f} {c[2]:.6f} 0.000000]"
	TextureNormal "materials/default/default_normal.tga"
	TextureRoughness "[0.700000 0.700000 0.700000 0.000000]"
	g_flMetalness "0.000"
}}
'''); return f"materials/ironvale_letters/{n}.vmat"


rows = json.loads((SRC / "texts.json").read_text("utf-8-sig")); groups = {}
for r in rows: groups.setdefault((r["root"], r["door"], tuple(r["cell"]), tuple(round(c, 3) for c in r["color"])), []).append(r)
entries, new, tris, num = [], 0, 0, lambda v: "[ " + ", ".join(f"{c:.4f}" for c in v) + " ]"
def pieces(part, most=1600):
    """Signs of one group in heaps of at most 1,600 triangles; a single longer sign is cut later."""
    heap, n = [], 0
    for r in part:
        k = len(shape(r["id"])[1]) * (3 if r.get("raised") else 1)
        if heap and n + k > most: yield heap; heap, n = [], 0
        heap.append(r); n += k
    if heap: yield heap


todo = [(k, h) for k, part in groups.items() for h in pieces(part)]
while todo:
    (root, door, cell, color), part = todo.pop(0); cut = 0
    o = np.array(part[0]["at"]); V, N, F, UV = [], [], [], []   # UV in metres along and down the letter plane: with one point for all corners the model compiler crashed the editor
    for r in part:
        P, T = shape(r["id"]); a, u, v = (np.array(r[k]) for k in "auv"); n = np.cross(v, u); n /= np.linalg.norm(n); pts = np.array(P); w = a - o + np.outer((pts[:, 0] + .5) / r["w"], u) + np.outer((pts[:, 1] + .5) / r["h"], v)
        if r.get("raised"):   # letters stand off the wall by an eighth of their height, 2 to 9 cm, and reach a little into it
            d = max(.8, min(3.5, r["letter"] * .125)); back = w - n * .6; w = w + n * d; mid = pts.mean(0)
            for i, j in sorted(edges(T)):
                s = np.cross(back[j] - w[i], w[j] - back[i]); l = np.linalg.norm(s)
                if l < 1e-5 or num(w[i]) == num(w[j]): continue
                k = len(V); V += [num(w[i]), num(back[i]), num(back[j]), num(w[j])]; N += [num(s / l)] * 4; run = float(np.linalg.norm(w[j] - w[i])) / 39.37; UV += ["[ 0.0, 0.0 ]", f"[ 0.0, {d / 39.37:.4f} ]", f"[ {run:.4f}, {d / 39.37:.4f} ]", f"[ {run:.4f}, 0.0 ]"]; F += [f"{{ group_index = 0 vertices = [ {k}, {k + 1}, {k + 2} ] }}", f"{{ group_index = 0 vertices = [ {k}, {k + 2}, {k + 3} ] }}"]
        for t in T:
            c3 = np.cross(w[t[1]] - w[t[0]], w[t[2]] - w[t[0]])
            if np.linalg.norm(c3) < 1e-5 or len({num(w[i]) for i in t}) < 3: continue   # hair-thin leftovers
            UV += [f"[ {pts[i][0] / 40:.4f}, {pts[i][1] / 40:.4f} ]" for i in t]
            F.append(f"{{ group_index = 0 vertices = [ {len(V)}, {len(V) + 1}, {len(V) + 2} ] }}"); V += [num(w[i]) for i in t]; N += [num(n)] * 3
    if not F: print("no letters:", root, part[0]["id"]); continue
    whole = (V, N, F, UV)
    for at in range(0, len(F), 1600):   # a sign that is still too long is cut into several models at the same place
        F = whole[2][at:at + 1600]; ids = [list(map(int, f[f.index("[") + 1:f.index("]")].split(","))) for f in F]; V = [whole[0][i] for q in ids for i in q]; N = [whole[1][i] for q in ids for i in q]; UV = [whole[3][i] for q in ids for i in q]
        F = [f"{{ group_index = 0 vertices = [ {3 * i}, {3 * i + 1}, {3 * i + 2} ] }}" for i in range(len(ids))]
        tris += len(F); m = vmat((1, 1, 1)); body = f'''<!-- kv3 encoding:text:version{{e21c7f3c-8a33-41c5-9977-a76d3a32aa0d}} format:modeldoc30:version{{8c2d7a91-9c42-4bf0-883a-5a3b1762d4f1}} -->
{{ rootNode = {{ _class = "RootNode" children = [
{{ _class = "MaterialGroupList" children = [ {{ _class = "DefaultMaterialGroup" remaps = [ ] use_global_default = false global_default_material = "" }}, ] }},
{{ _class = "RenderMeshList" children = [ {{ _class = "RenderPrimitiveMesh" name = "letters" physics_hint = "None" mesh = {{
vertices_stream_data = {{ num_values = {len(V)} streams = [ {{ name = "position" type = "position_3d" values = [ {", ".join(V)} ] }}, ] }}
face_vertices_stream_data = {{ num_values = {len(V)} streams = [ {{ name = "normal" type = "normal_3d" values = [ {", ".join(N)} ] }}, {{ name = "texcoord" type = "texcoord_2d" values = [ {", ".join(UV)} ] }}, ] }}
face_groups = [ {json.dumps(m)} ]
faces = [ {", ".join(F)} ] }} }}, ] }},
]
model_archetype = "" primary_associated_entity = "" anim_graph_name = "" base_model_name = "" }} }}
'''
        name = fnv(body); new += put(MOD / f"{name}.vmdl", body); entries.append({"model": f"models/ironvale/letters/{name}.vmdl", "position": [float(c) for c in o], "root": root, "door": door, "tint": list(color), "texts": len(part)})
(ROOT / ".build" / "bake").mkdir(exist_ok=True); (ROOT / ".build" / "bake" / "lettering.txt").write_text(json.dumps(entries), "utf-8")
for q in MAT.glob("ink_*"):   # the one white ink stays
    if not q.name.startswith("ink_ffffff"): q.unlink()
used = {e["model"].split("/")[-1] for e in entries}; old = [p for p in MOD.glob("*.vmdl") if p.name not in used]
for p in old:   # models this script wrote earlier for wording that has changed; the play scene is baked again right after
    for q in (p, p.with_name(p.name + "_c"), p.with_name(p.name + ".meta")): q.unlink(missing_ok=True)
print(json.dumps({"texts": len(rows), "models": len(entries), "new": new, "triangles": tris, "colours": len({k[3] for k in groups}), "old models removed": len(old), "seconds": round(time.time() - t0, 1)}))
if len(sys.argv) < 2:   # normal run: new models go into Assets only after the resource compiler has survived them outside the editor
    import shutil
    from test_letters import sweep
    HOME = ASSETS / "models" / "ironvale" / "letters"; HOME.mkdir(parents=True, exist_ok=True); fresh = [MOD / n for n in sorted(used) if not (HOME / n).exists()]; bad = sweep(fresh)
    if bad: print("CRASH:", [q.name for q in bad]); raise SystemExit(1)
    for q in fresh: shutil.copyfile(q, HOME / q.name)
    print("handed over", len(fresh), "of", len(used))
