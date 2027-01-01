"""Modelling toolkit for Ironvale's own props. Runs inside Blender: python blender_run.py kit_NAME.py [model ...]
Own work only: every texture is generated here, every shape is modelled in code. Metres in, inches out. +x is right, -y is the FRONT, z is up,
the model stands on z 0 and is centred on x 0, y 0.

    from kit_core import *
    def adirondack(k):                       # called once per detail level; k.d is 0 (near), 1, 2 (far)
        k.box((.6, .09, .02), (0, 0, .4), (0, 0, 0), "paint")          # size, centre, turn in degrees, material slot
        k.solid((.7, .7, .45), (0, 0, .225))                            # collision, boxes only
    make("chair_adirondack_a", adirondack, SKINS)

SKINS maps a colour version's name to {slot: material}; the first one is the default. In the map: renderer.MaterialGroup = "name"."""
import json, math, os, random, struct, sys, zlib
from pathlib import Path
import bpy, bmesh
import numpy as np
from mathutils import Euler, Matrix, Vector

ROOT = Path(__file__).resolve().parents[1]; ASSETS = ROOT / "ironvale_county" / "Assets"
TEX = ASSETS / "materials" / "ironvale_kit"; MDL = ASSETS / "models" / "ironvale_kit"; TEX.mkdir(parents=True, exist_ok=True); MDL.mkdir(parents=True, exist_ok=True)
U = 39.37008


# ---------------------------------------------------------------- textures: neutral and light, so that one image serves many tints
def keep(p, data):
    """Writes only what really changed: a new file date makes the editor compile every model that uses the file again."""
    if not p.exists() or p.read_bytes() != data: p.write_bytes(data)


def png(name, a):
    a = np.clip(a, 0, 255).astype(np.uint8); h, w = a.shape[:2]; ch = 1 if a.ndim == 2 else 3
    raw = b"".join(b"\0" + a[y].tobytes() for y in range(h)); chunk = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d))
    keep(TEX / name, b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 2 if ch == 3 else 0, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(raw, 6)) + chunk(b"IEND", b""))


def noise(n, cx, cy, seed):
    """Seamless value noise, -1..1, n x n pixels; cx, cy cells across and down."""
    g = np.random.default_rng(seed).uniform(-1, 1, (cy, cx)); x = np.arange(n) * cx / n; y = np.arange(n) * cy / n; i, j = x.astype(int), y.astype(int); s = lambda t: t * t * (3 - 2 * t)
    a, b = s(x - i)[None, :], s(y - j)[:, None]; p = lambda jj, ii: g[jj % cy][:, ii % cx]
    return (p(j, i) * (1 - a) + p(j, i + 1) * a) * (1 - b) + (p(j + 1, i) * (1 - a) + p(j + 1, i + 1) * a) * b


def normal(h, k): dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * k; dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * k; l = np.sqrt(dx * dx + dy * dy + 1); return np.dstack([(-dx / l + 1) * 127.5, (dy / l + 1) * 127.5, (1 / l) * 127.5 + 127.5])


def textures(n=512):
    grain = noise(n, 5, 90, 1) * .5 + noise(n, 9, 210, 2) * .35 + noise(n, 3, 24, 3) * .4; fine = np.random.default_rng(4).normal(0, 1, (n, n)); big = noise(n, 4, 4, 5); mid = noise(n, 14, 14, 6)
    def out(name, col, h, rough, k): png(f"kit_{name}_color.png", col); png(f"kit_{name}_normal.png", normal(h, k)); png(f"kit_{name}_rough.png", rough)
    # painted timber: brush marks along the board, paint worn thin on some of the grain
    worn = np.clip((grain - .52 + big * .22) * 5, 0, 1)[..., None]; v = 232 + grain * 7 + fine * 1.6 + big * 4
    out("paint", np.dstack([v, v, v]) * (1 - worn * .75) + np.array([168, 148, 122]) * worn * .75, grain * .5 - worn[..., 0] * .5, 150 + worn[..., 0] * 70 + fine * 4, 2.2)
    # weathered bare timber
    g = grain[..., None]; base = np.array([205, 178, 142]); out("wood", base + g * np.array([26, 25, 23]) + fine[..., None] * 2.4 + big[..., None] * 9, grain, 188 + grain * 18, 3)
    # coated metal, faint orange peel, a few small soft chips in loose groups; a tint darkens the chips with the paint, so they are only a little warmer and deeper than it
    group = np.clip(big * .7 + mid * .5, 0, 1); chip = np.clip((group * .55 + noise(n, 58, 58, 7) * .55 + noise(n, 121, 121, 77) * .38 - .74) * 2.6, 0, 1); chip = (chip * chip * (3 - 2 * chip) * .8)[..., None]; v = 234 + big * 4 + fine * .8
    out("metal", np.dstack([v, v, v]) * (1 - chip) + np.array([188, 138, 104]) * chip, noise(n, 90, 90, 8) * .12 - chip[..., 0] * .14, 96 + chip[..., 0] * 80 + big * 10, 1.4)
    # canvas: plain weave
    y, x = np.mgrid[0:n, 0:n] * 2 * math.pi / n; w = np.sin(x * 64) * np.cos(y * 64) * .5 + np.sin(x * 128) * .12 + np.sin(y * 128) * .12; v = 226 + w * 13 + big * 5 + fine * 3
    c = np.dstack([v, v, v]); out("canvas", c, w, 226 + fine * 4, 1.6)
    s = ((np.arange(n) * 8 // n) % 2)[None, :, None]; png("kit_canvas_stripe_color.png", c * (s + (1 - s) * np.array([.23, .56, .60]))); png("kit_canvas_coral_color.png", c * (s + (1 - s) * np.array([.90, .42, .34]))); png("kit_canvas_navy_color.png", c * (s + (1 - s) * np.array([.17, .25, .40])))
    # woven resin or rattan: over and under strands
    a = np.sin(x * 20); b = np.sin(y * 20); over = (np.sin(x * 10) * np.sin(y * 10) > 0); h = np.where(over, np.abs(a), np.abs(b)); v = 150 + h * 82 + fine * 4 + big * 8; out("weave", np.dstack([v, v * .985, v * .96]), h, 170 + fine * 4, 3.4)
    v = 236 + big * 3 + fine * .7; out("plastic", np.dstack([v, v, v]), noise(n, 40, 40, 9) * .1, 118 + big * 12, 1)


def vmat(name, tex, tint=(1, 1, 1), color=None, rough=None):
    """Writes one material: a tint over a shared texture set. Returns its path."""
    P = "materials/ironvale_kit/"; c = color or f"kit_{tex}_color"
    keep(TEX / f"{name}.vmat", (f'''// Generated by tools/kit_core.py

Layer0
{{
	shader "shaders/complex.shader"

	TextureColor "{P}{c}.png"
	TextureNormal "{P}kit_{tex}_normal.png"
	TextureRoughness "{P}kit_{tex}_rough.png"
	g_flMetalness "0.000"
	g_vColorTint "[{tint[0]:.4f} {tint[1]:.4f} {tint[2]:.4f} 0.000000]"
}}
''').replace("\n", os.linesep).encode("utf-8")); return f"{P}{name}.vmat"


# The shared palette. Add here rather than making one-off colours.
PALETTE = {"white": (.94, .93, .89), "sand": (.80, .69, .52), "coral": (.86, .42, .33), "turq": (.20, .58, .60), "foam": (.55, .76, .68), "sky": (.48, .66, .80), "butter": (.86, .72, .36), "navy": (.10, .17, .28), "black": (.06, .06, .07), "red": (.62, .12, .10), "green": (.14, .32, .22), "grey": (.46, .47, .47)}


def materials():
    m = {}
    for t in ("paint", "metal", "canvas", "plastic"):
        for c, v in PALETTE.items(): m[f"{t}_{c}"] = vmat(f"kit_{t}_{c}", t, v)
    for c, v in {"teak": (.86, .62, .42), "grey": (.72, .70, .66), "dark": (.36, .25, .17), "pale": (1, .95, .86)}.items(): m[f"wood_{c}"] = vmat(f"kit_wood_{c}", "wood", v)
    for c, v in {"natural": (.82, .64, .42), "white": (.96, .95, .92), "brown": (.36, .25, .18), "grey": (.55, .54, .52)}.items(): m[f"weave_{c}"] = vmat(f"kit_weave_{c}", "weave", v)
    for c in ("stripe", "coral", "navy"): m[f"canvas_striped_{c}"] = vmat(f"kit_canvas_striped_{c}", "canvas", (1, 1, 1), f"kit_canvas_{c}_color")
    return m


M = {}   # material name -> path; filled by make()


# ---------------------------------------------------------------- geometry
class Kit:
    def __init__(self, name, d): self.name, self.d = name, d; self.tris = {}; self.solids = []; self.rng = random.Random(name)

    def _add(self, bm, mat, at=(0, 0, 0), turn=(0, 0, 0), uv=None, sharp=38, tile=.5):
        """Takes over a bmesh in local space: smooth shading with hard edges, texture by the main local direction, then placed."""
        bmesh.ops.triangulate(bm, faces=bm.faces[:]); me = bpy.data.meshes.new("p"); bm.to_mesh(me); bm.free()
        me.polygons.foreach_set("use_smooth", [True] * len(me.polygons)); me.set_sharp_from_angle(angle=math.radians(sharp))
        X = Matrix.Translation(at) @ Euler([math.radians(a) for a in turn]).to_matrix().to_4x4(); R = X.to_3x3(); du, dv = self.rng.random(), self.rng.random(); out = self.tris.setdefault(mat, [])
        nor = me.corner_normals; vs = me.vertices
        for p in me.polygons:
            n = p.normal; ax = max(range(3), key=lambda i: abs(n[i])); t = []
            for li in p.loop_indices:
                vi = me.loops[li].vertex_index; c = vs[vi].co
                q = uv(c, n) if uv else ((c.x, c.y) if ax == 2 else (c.x, c.z) if ax == 1 else (c.y, c.z)); q = (q[0] / tile + du, q[1] / tile + dv) if tile else q
                w = X @ c; t.append((tuple(round(k * U, 3) for k in w), tuple((R @ nor[li].vector).normalized()), q))
            if (Vector(t[1][0]) - Vector(t[0][0])).cross(Vector(t[2][0]) - Vector(t[0][0])).length > 1e-5: out.append(t)
        bpy.data.meshes.remove(me)

    def box(self, size, at, turn=(0, 0, 0), mat="paint", bevel=.004):
        """Board or block with rounded edges. The grain runs along the longest side."""
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=size, verts=bm.verts)
        if self.d < 2 and bevel: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=min(bevel, min(size) * .45), segments=2 if self.d == 0 else 1, profile=.5, affect="EDGES")
        l = max(range(3), key=lambda i: size[i]); o = [i for i in range(3) if i != l]
        self._add(bm, mat, at, turn, lambda c, n: (c[l], c[o[0]] if abs(n[o[1]]) >= abs(n[o[0]]) else c[o[1]]))

    def prism(self, outline, thick, at, turn=(0, 0, 0), mat="paint", bevel=.004, axis="x"):
        """Flat shape cut from board: outline in local (length, height), extruded by thick, rounded edges. Long side takes the grain (axis x or y of the outline)."""
        bm = bmesh.new(); f = bm.faces.new([bm.verts.new((x, -thick / 2, y)) for x, y in outline]); e = bmesh.ops.extrude_face_region(bm, geom=[f]); bmesh.ops.translate(bm, vec=(0, thick, 0), verts=[v for v in e["geom"] if isinstance(v, bmesh.types.BMVert)]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        if self.d < 2 and bevel: bmesh.ops.bevel(bm, geom=[x for x in bm.edges if x.calc_face_angle(0) > .6], offset=min(bevel, thick * .4), segments=2 if self.d == 0 else 1, profile=.5, affect="EDGES")
        self._add(bm, mat, at, turn, (lambda c, n: (c.x, c.z if abs(n.y) > .5 else c.y)) if axis == "x" else (lambda c, n: (c.z, c.x if abs(n.y) > .5 else c.y)))

    def tube(self, pts, r, mat="metal", closed=False, sides=None, flat=1.0, caps=True):
        """Bent bar or pipe through points; r is a number or one per point; flat < 1 squashes it."""
        n = sides or (10, 6, 4)[self.d]; pts = [Vector(p) for p in pts]; N = len(pts); bm = bmesh.new(); rings = []; ref = None; L = 0; at = {}
        for i, p in enumerate(pts):
            a, b = (pts[i - 1], pts[(i + 1) % N]) if closed else (pts[max(0, i - 1)], pts[min(N - 1, i + 1)]); t = (b - a).normalized()
            if ref is None: ref = t.orthogonal().normalized()
            ref = (ref - t * ref.dot(t)).normalized(); s = t.cross(ref); rr = r[i] if isinstance(r, (list, tuple)) else r; L += (p - pts[i - 1]).length if i else 0; ring = []
            for j in range(n):
                g = 2 * math.pi * j / n; v = bm.verts.new(p + ref * math.cos(g) * rr + s * math.sin(g) * rr * flat); ring.append(v)
            rings.append(ring)
        for i in range(N if closed else N - 1):
            for j in range(n): bm.faces.new((rings[i][j], rings[i][(j + 1) % n], rings[(i + 1) % N][(j + 1) % n], rings[(i + 1) % N][j]))
        if caps and not closed: bm.faces.new(rings[0][::-1]); bm.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces); run = pts[-1] - pts[0]; long = sum((q - o).length for o, q in zip(pts, pts[1:])); along = None
        if not closed and run.length > .7 * long:   # grain along a more or less straight bar: u follows it, v goes across
            w = run.normalized(); p1 = w.orthogonal().normalized(); p2 = w.cross(p1)
            along = lambda c, n: (c.dot(w), c.dot(p2) if abs(n.dot(p1)) >= abs(n.dot(p2)) else c.dot(p1)) if abs(n.dot(w)) < .8 else (c.dot(p1), c.dot(p2))
        self._add(bm, mat, uv=along, sharp=50)

    def lathe(self, prof, at=(0, 0, 0), mat="metal", sides=None, turn=(0, 0, 0), squash=(1, 1)):
        """Turned shape from (radius, height) pairs, bottom to top."""
        n = sides or (28, 14, 8)[self.d]; bm = bmesh.new(); rings = [[bm.verts.new((max(r, 0) * math.cos(2 * math.pi * j / n) * squash[0], max(r, 0) * math.sin(2 * math.pi * j / n) * squash[1], z)) for j in range(n)] if r > 1e-5 else [bm.verts.new((0, 0, z))] for r, z in prof]
        for a, b in zip(rings, rings[1:]):
            for j in range(n):
                q = [a[j % len(a)], a[(j + 1) % len(a)], b[(j + 1) % len(b)], b[j % len(b)]]; q = [v for i, v in enumerate(q) if v is not q[i - 1]]
                if len(q) > 2: bm.faces.new(q)
        for ring, flip in ((rings[0], True), (rings[-1], False)):
            if len(ring) > 2: bm.faces.new(ring[::-1] if flip else ring)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces); r0 = max(r for r, _ in prof)
        self._add(bm, mat, at, turn, lambda c, n: (math.atan2(c.y, c.x) * r0, c.z) if abs(n.z) < .7 else (c.x, c.y), sharp=42)

    def sheet(self, f, nu, nv, mat="canvas", thick=.004, tile=.5, uvf=None, sharp=60):
        """Cloth, sling or cushion skin: f(u, v) gives a point for u, v in 0..1. Both sides, closed at the edges."""
        q = (1, 2, 4)[self.d]; nu, nv = max(1, nu // q), max(1, nv // q); bm = bmesh.new(); P = [[Vector(f(i / nu, j / nv)) for i in range(nu + 1)] for j in range(nv + 1)]; tex = {}
        def nrm(i, j): a = P[j][min(nu, i + 1)] - P[j][max(0, i - 1)]; b = P[min(nv, j + 1)][i] - P[max(0, j - 1)][i]; c = a.cross(b); return c.normalized() if c.length > 1e-9 else Vector((0, 0, 1))
        lu = sum((P[nv // 2][i + 1] - P[nv // 2][i]).length for i in range(nu)); lv = sum((P[j + 1][nu // 2] - P[j][nu // 2]).length for j in range(nv)); side = []
        for s in (0, 1):
            g = [[bm.verts.new(P[j][i] + nrm(i, j) * thick * (.5 - s)) for i in range(nu + 1)] for j in range(nv + 1)]; side.append(g)
            for j in range(nv + 1):
                for i in range(nu + 1): tex[tuple(round(c, 5) for c in g[j][i].co)] = uvf(i / nu, j / nv) if uvf else (i / nu * lu, j / nv * lv)
            for j in range(nv):
                for i in range(nu): v = [g[j][i], g[j][i + 1], g[j + 1][i + 1], g[j + 1][i]]; bm.faces.new(v if s == 0 else v[::-1])
        a, b = side; rim = [(i, 0) for i in range(nu)] + [(nu, j) for j in range(nv)] + [(i, nv) for i in range(nu, 0, -1)] + [(0, j) for j in range(nv, 0, -1)]
        for (i, j), (k, l) in zip(rim, rim[1:] + rim[:1]): bm.faces.new((b[j][i], b[l][k], a[l][k], a[j][i]))
        self._add(bm, mat, uv=lambda c, n: tex.get(tuple(round(q, 5) for q in c), (c.x, c.y)), sharp=sharp, tile=tile)

    def cushion(self, size, at, turn=(0, 0, 0), mat="canvas", puff=.35, piping=None):
        """Soft pad: rounded, fuller in the middle, with an optional piping colour round the seam."""
        w, l, h = size; n = (12, 6, 3)[self.d]; bm = bmesh.new(); X = Matrix.Translation(at) @ Euler([math.radians(a) for a in turn]).to_matrix().to_4x4()
        def e(t): return 1 - abs(2 * t - 1) ** 5
        g = {}
        for s in (1, -1):
            for j in range(n + 1):
                for i in range(n + 1):
                    u, v = i / n, j / n; k = (e(u) * e(v)) ** .5; dome = math.sin(math.pi * u) * math.sin(math.pi * v); key = (i, j, 0 if i in (0, n) or j in (0, n) else s)
                    if key not in g: g[key] = bm.verts.new(((u - .5) * w * (1 - .03 * (1 - math.sin(math.pi * v))), (v - .5) * l * (1 - .03 * (1 - math.sin(math.pi * u))), s * h / 2 * (k * (1 - puff) + puff * dome * 1.25) if key[2] else 0))
        for s in (1, -1):
            for j in range(n):
                for i in range(n):
                    q = [g[(a, b, 0 if a in (0, n) or b in (0, n) else s)] for a, b in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))]; bm.faces.new(q if s > 0 else q[::-1])
        self._add(bm, mat, at, turn, sharp=80)
        if piping and self.d < 2: r = [((u - .5) * w, (v - .5) * l) for u, v in [(i / n, 0) for i in range(n)] + [(1, i / n) for i in range(n)] + [(1 - i / n, 1) for i in range(n)] + [(0, 1 - i / n) for i in range(n)]]; self.tube([X @ Vector((x * .985, y * .985, 0)) for x, y in r], .005, piping, closed=True, sides=6 if self.d == 0 else 4)

    def solid(self, size, at, turn=(0, 0, 0)): self.solids.append((size, at, turn))


def arc(a, b, n, f): return [f(a + (b - a) * i / n) for i in range(n + 1)]


def owner(name):
    """The kit script that owns a model name, or None when it is ours: two scripts with one name would overwrite each other."""
    me = Path(sys.argv[0]).name; me = me if me.startswith("kit_") else ""   # blender_run.py puts the script here
    d = ROOT / ".build" / "kit_owner"; d.mkdir(parents=True, exist_ok=True); q = d / f"{name}.txt"
    if not me: return None
    if not q.exists(): q.write_text(me, "utf-8")
    other = q.read_text("utf-8").strip(); return other if other and other != me else None


def make(name, build, skins, switch=(0, 55, 170), surface="wood"):
    """Builds the three detail levels and writes the .vmdl. skins: {version: {slot: material name}}; every version must fill every slot."""
    if not M: M.update(materials())
    if len(sys.argv) > 1 and name not in sys.argv[1:]: return
    if other := owner(name): print(f"NAME CLASH: {name} belongs to {other}; not written, choose another name"); return
    lods = [];
    for d in range(3): k = Kit(name, d); build(k); lods.append(k)
    first = next(iter(skins)); slots = list(lods[0].tris); num = lambda v: "[ " + ", ".join(f"{c:.4f}" for c in v) + " ]"
    for s in skins.values(): assert set(slots) <= set(s), f"{name}: slots {set(slots) - set(s)} have no material"
    base = skins[first]; assert len({base[s] for s in slots}) == len(slots), f"{name}: two slots share a material in the default version"
    def mesh(k):
        c, f, mats = [], [], [s for s in slots if k.tris.get(s)]
        for g, s in enumerate(mats):
            for t in k.tris[s]: i = len(c); c += t; f.append(f"{{ group_index = {g} vertices = [ {i}, {i + 1}, {i + 2} ] }}")
        return f'''{{ _class = "RenderPrimitiveMesh" name = "{name}_lod{k.d}" physics_hint = "None" mesh = {{
vertices_stream_data = {{ num_values = {len(c)} streams = [ {{ name = "position" type = "position_3d" values = [ {", ".join(num(q[0]) for q in c)} ] }}, ] }}
face_vertices_stream_data = {{ num_values = {len(c)} streams = [ {{ name = "normal" type = "normal_3d" values = [ {", ".join(num(q[1]) for q in c)} ] }}, {{ name = "texcoord" type = "texcoord_2d" values = [ {", ".join(num((q[2][0], -q[2][1])) for q in c)} ] }}, ] }}
face_groups = [ {", ".join(json.dumps(M[base[s]]) for s in mats)} ]
faces = [ {", ".join(f)} ] }} }}'''
    def shape(s): size, at, t = s; return f'{{ _class = "PhysicsShapeBox" parent_bone = "" surface_prop = "{surface}" collision_tags = "solid" origin = {num([c * U for c in at])} angles = {num((t[1], t[2], t[0]))} dimensions = {num([c * U for c in size])} }}, '
    remap = lambda s: ", ".join(f'{{ from = {json.dumps(M[base[k]])} to = {json.dumps(M[s[k]])} }}' for k in slots if s[k] != base[k])
    groups = "".join(f'{{ _class = "MaterialGroup" name = "{n}" remaps = [ {remap(s)} ] }}, ' for n, s in list(skins.items())[1:])
    text = f'''<!-- kv3 encoding:text:version{{e21c7f3c-8a33-41c5-9977-a76d3a32aa0d}} format:modeldoc30:version{{8c2d7a91-9c42-4bf0-883a-5a3b1762d4f1}} -->
{{ rootNode = {{ _class = "RootNode" children = [
{{ _class = "MaterialGroupList" children = [ {{ _class = "DefaultMaterialGroup" remaps = [ ] use_global_default = false global_default_material = "" }}, {groups} ] }},
{{ _class = "PhysicsShapeList" children = [ {"".join(shape(s) for s in lods[0].solids)} ] }},
{{ _class = "RenderMeshList" children = [ {", ".join(mesh(k) for k in lods)}, ] }},
{{ _class = "LODGroupList" children = [ {"".join(f'{{ _class = "LODGroup" switch_threshold = {s:.1f} meshes = [ "{name}_lod{k.d}", ] }}, ' for k, s in zip(lods, switch))} ] }},
]
model_archetype = "" primary_associated_entity = "" anim_graph_name = "" base_model_name = "" }} }}
'''
    from kit_far import LINE, far   # last level without a mesh: the model disappears where it is only a few pixels high
    pts = [q[0] for l in k0.tris.values() for t in l for q in t] if (k0 := lods[0]) else []; gone = far(max(max(q[i] for q in pts) - min(q[i] for q in pts) for i in range(3)) / U, name)
    if gone: i = text.rindex('_class = "LODGroupList"'); j = text.index("] }, ", text.rindex("switch_threshold")) + 5; text = text[:j] + LINE.format(max(gone, switch[-1] * 1.25)) + text[j:]
    p = MDL / f"{name}.vmdl"
    if not p.exists() or p.read_text("utf-8") != text: p.write_text(text, "utf-8")
    print(f"{name}: triangles {[sum(map(len, k.tris.values())) for k in lods]}, materials {len(slots)}, versions {list(skins)}")
