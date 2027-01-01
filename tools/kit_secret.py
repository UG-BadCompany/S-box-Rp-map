"""Hidden places of the Ironvale kit: club fittings, grow racks, hatches, the fitting-room mirror, tombs and track. No text, no brands, no new textures.
Run: python blender_run.py kit_secret.py [model ...] ; python kit_secret_install.py    (written to .build/kit_secret, crash-tested there, then copied to Assets)"""
import kit_core
from kit_core import *
kit_core.MDL = ROOT / ".build" / "kit_secret"; kit_core.MDL.mkdir(parents=True, exist_ok=True)
P = "materials/ironvale_kit/"; M.update(materials())
for g in ("aqua", "pink", "warm", "white", "yellow"): M[f"glow_{g}"] = f"{P}kit_fun_glow_{g}.vmat"
M["steel_plain"] = f"{P}kit_fun_steel_plain.vmat"
for c in ("grey", "dark", "lime"): M[f"stone_{c}"] = f"{P}kit_fun_stone_{c}.vmat"
for n in ("mirror", "brass", "steel"): M[f"bare_{n}"] = f"{P}kith_bare_{n}.vmat"
for n in ("dark", "mid", "pale"): M[f"leaf_{n}"] = f"{P}kith_leaf_{n}.vmat"
for n in ("wine", "charcoal"): M[f"canvas_{n}"] = f"{P}kith_canvas_{n}.vmat"
M["soil"] = f"{P}kith_soil.vmat"; M["leather_black"] = f"{P}kith_leather_black.vmat"; M["leather_oxblood"] = f"{P}kith_leather_oxblood.vmat"


def B(k, x0, x1, y0, y1, z0, z1, m, b=.004, lod=2):
    if k.d <= lod: k.box((x1 - x0, y1 - y0, z1 - z0), ((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (0, 0, 0), m, b)


def rod(k, a, b, r, m, lod=2, n=8):
    if k.d <= lod: k.tube([a, b], r, m, sides=max(4, n >> k.d))


def bar_club(k):
    """Bar counter, a 2.0 m piece that joins end to end: guests at -y. Padded front in a steel frame, glowing line, foot rail, 0.62 deep, 1.10 high."""
    B(k, -1, 1, -.22, .26, 0, 1.03, "body", .003); B(k, -1, 1, -.33, .31, 1.03, 1.10, "top", .012); B(k, -1, 1, -.235, -.22, .06, .10, "glow", 0); B(k, -1, 1, -.30, -.285, 1.012, 1.03, "glow", 0, 1); B(k, -1, 1, -.232, -.22, 0, .05, "metal", 0)
    for i in range(4): x = -.75 + i * .5; k.box((.46, .035, .74), (x, -.232, .53), (0, 0, 0), "top", .016); [k.lathe([(.012, 0), (.010, .004), (0, .006)], (x + dx, -.249, .53 + dz), "metal", 8, (90, 0, 0)) for dx in (-.115, .115) for dz in (-.18, .18)] if k.d == 0 else None
    k.tube([(-1, -.40, .19), (1, -.40, .19)], .021, "metal", sides=(10, 6, 4)[k.d])
    for x in (-.75, .25): k.tube([(x, -.40, .19), (x, -.30, .14), (x, -.23, .14)], .013, "metal", sides=(8, 5, 4)[k.d])
    for z in (.36, .70): B(k, -.98, .98, .02, .255, z, z + .02, "metal", 0, 1)
    k.solid((2.0, .62, 1.10), (0, 0, .55))


def bar_back(k):
    """Back bar, a 2.0 m piece: cupboard, three lit shelves with bottles and glasses before a mirror; back on y 0, 0.36 deep, 2.15 high."""
    B(k, -1, 1, -.34, 0, 0, .92, "body", .004); B(k, -1, 1, -.36, 0, .92, .96, "body", .008); B(k, -1, 1, -.02, 0, .96, 2.15, "mirror", 0); B(k, -1, 1, -.26, 0, 2.11, 2.15, "body", .004)
    for i in range(4): B(k, -.98 + i * .5, -.52 + i * .5, -.352, -.34, .08, .88, "body", .004, 1); B(k, -.56 + i * .5, -.545 + i * .5, -.365, -.35, .42, .56, "metal", 0, 0)
    r = random.Random(5)
    for z in (.96, 1.34, 1.72):
        if z > 1: B(k, -.98, .98, -.24, -.02, z - .02, z, "body", 0); B(k, -.98, .98, -.245, -.238, z - .024, z - .004, "glow", 0)
        n = (13, 9, 5)[k.d]
        for i in range(n):
            x = -.90 + i * 1.8 / (n - 1) + r.uniform(-.015, .015); h = r.uniform(.24, .31); w = r.uniform(.032, .042); m = ("glass", "glass", "metal")[r.randrange(3)]
            k.lathe([(w, 0), (w, h * .56), (w * .34, h * .74), (w * .34, h)] if k.d < 2 else [(w, 0), (w, h * .6), (w * .4, h)], (x, -.12 + r.uniform(-.03, .03), z), m, (7, 5, 4)[k.d])
    k.solid((2.0, .36, 2.15), (0, -.18, 1.075))


def rig_spots(k):
    """Ladder truss with five spot cans for a low ceiling, 3.0 long (x); z 0 is the ceiling, lamps reach 0.55 down."""
    for y in (-.11, .11): k.tube([(-1.5, y, -.16), (1.5, y, -.16)], .024, "metal", sides=(8, 5, 4)[k.d])
    for i in range(13 if k.d == 0 else 7): x = -1.45 + i * 2.9 / (12 if k.d == 0 else 6); s = 1 if i % 2 else -1; rod(k, (x, -.11 * s, -.16), (min(1.45, x + 2.9 / (12 if k.d == 0 else 6)), .11 * s, -.16), .010, "metal", 1, 6)
    for x in (-1.2, 1.2): rod(k, (x, 0, 0), (x, 0, -.16), .010, "metal"); B(k, x - .03, x + .03, -.13, .13, -.175, -.150, "metal", 0, 1)
    for i, (t, p) in enumerate(((34, -20), (22, 25), (0, 0), (-24, 18), (-34, -24))):
        x = -1.16 + i * .58; k.lathe([(.055, 0), (.085, -.05), (.085, -.23), (.078, -.23)], (x, 0, -.24), "body", (14, 9, 6)[k.d], (p, t, 0)); e = Euler((math.radians(p), math.radians(t), 0)).to_matrix() @ Vector((0, 0, -.226)); k.lathe([(.076, -.004), (0, 0)], Vector((x, 0, -.24)) + e, "glow" if i % 2 else "glowb", (14, 9, 6)[k.d], (p, t, 0))
        if k.d < 2: k.tube([(x - .095, 0, -.30), (x - .095, 0, -.19), (x + .095, 0, -.19), (x + .095, 0, -.30)], .008, "body", sides=5)


def neon_tube(k):
    """Glowing tube in a dark channel, 3.0 high, 0.06 wide; back on y 0. Lay it down for ceilings."""
    B(k, -.03, .03, -.022, 0, 0, 3.0, "body", .003); k.tube([(0, -.034, .05), (0, -.034, 2.95)], .013, "glow", sides=(8, 5, 4)[k.d]); [B(k, -.022, .022, -.05, -.012, z, z + .03, "body", .003, 1) for z in (.02, 1.0, 2.0, 2.95)]


def floor_dance(k):
    """Dance floor plate, 2.0 x 2.0 x 0.03: sixteen glass tiles in a steel grid, some of them lit."""
    B(k, -1, 1, -1, 1, 0, .018, "metal", 0); lit = {(0, 1): "glow", (2, 0): "glowb", (1, 3): "glowb", (3, 2): "glow", (2, 2): "glowb"}
    for i in range(4):
        for j in range(4): x, y = -.75 + i * .5, -.75 + j * .5; B(k, x - .24, x + .24, y - .24, y + .24, .018, .030, lit.get((i, j), "tile"), .003)
    k.solid((2.0, 2.0, .03), (0, 0, .015))


def stage_dj(k):
    """Low stage for the music desk, 2.4 (x) x 4.0 x 0.30 with a lit edge and a step at +x."""
    B(k, -1.2, 1.2, -2, 2, 0, .26, "body", .006); B(k, -1.22, 1.22, -2.02, 2.02, .26, .30, "top", .008); B(k, -1.206, -1.2, -1.9, 1.9, .10, .15, "glow", 0); B(k, 1.2, 1.5, -.5, .5, 0, .15, "top", .006)
    for i in range(7): B(k, -1.215, -1.2, -1.9 + i * .6, -1.86 + i * .6, .02, .25, "metal", 0, 1)
    k.solid((2.42, 4.02, .30), (0, 0, .15)); k.solid((.3, 1.0, .15), (1.35, 0, .075))


def door_bunker(k):
    """Steel door leaf 0.92 x 2.07 x 0.06: hinge line on x 0, y 0, the leaf reaches to x 0.92; ribs, bolts and a wheel on the -y side."""
    B(k, .005, .915, -.045, 0, 0, 2.07, "body", .004); B(k, .005, .915, 0, .012, .03, 2.04, "body", .003)
    for z in (.18, .98, 1.80): B(k, .04, .88, -.062, -.045, z, z + .07, "trim", .004)
    for x in (.05, .81): B(k, x, x + .06, -.060, -.045, .06, 2.0, "trim", .004)
    if k.d == 0: [k.lathe([(.012, 0), (.010, .006), (0, .008)], (x, -.062, z), "metal", 8, (90, 0, 0)) for x in (.08, .30, .62, .84) for z in (.215, 1.015, 1.835)]
    k.tube([(.46 + .13 * math.cos(a * math.tau / 20), -.115, 1.32 + .13 * math.sin(a * math.tau / 20)) for a in range(0, 20, (1, 2, 4)[k.d])], .012, "metal", closed=True, sides=(8, 5, 4)[k.d]); [rod(k, (.46 - .13 * math.cos(a), -.115, 1.32 - .13 * math.sin(a)), (.46 + .13 * math.cos(a), -.115, 1.32 + .13 * math.sin(a)), .008, "metal", 1, 6) for a in (.5, .5 + math.pi / 2)]; rod(k, (.46, -.12, 1.32), (.46, -.045, 1.32), .018, "metal")
    for y in (.012, .05): B(k, .74, .77, .012, .05, .98, 1.18, "metal", .004, 1)
    for z in (.25, 1.0, 1.75): k.lathe([(.016, 0), (.016, .11)], (.0, -.012, z), "metal", (10, 6, 4)[k.d])
    k.solid((.91, .06, 2.07), (.46, -.02, 1.035))


def slot_eye(k):
    """Sliding shutter of an eye slot with its two runners, 0.47 x 0.03 x 0.24; back on y 0, middle at z 0."""
    B(k, -.235, .235, -.018, 0, -.10, .10, "body", .004); B(k, -.05, .05, -.034, -.018, -.015, .015, "metal", .005); [B(k, -.235, .235, -.026, 0, s * .105 - .012, s * .105 + .012, "metal", .003, 1) for s in (-1, 1)]; k.solid((.47, .03, .24), (0, -.015, 0))


def rack_grow(k):
    """Two-tier growing rack, 1.50 x 0.60 x 2.05: steel posts, trays (soil at z 0.41 and 1.29), lamp panels 0.66 above; the plants are leafy_row_tall and leafy_row_low."""
    for x in (-.735, .735):
        for y in (-.285, .285): B(k, x - .015, x + .015, y - .015, y + .015, 0, 2.05, "frame", .002)
    r = random.Random(8)
    for z in (.30, 1.18):
        B(k, -.74, .74, -.29, .29, z - .025, z, "frame", .003); B(k, -.71, .71, -.27, .27, z, z + .11, "tray", .008); B(k, -.69, .69, -.25, .25, z + .10, z + .114, "tray", 0, 1)
        B(k, -.70, .70, -.17, .17, z + .78, z + .82, "tray", .004); B(k, -.67, .67, -.15, .15, z + .772, z + .78, "glow", 0); [rod(k, (x, 0, z + .82), (x, 0, z + .865), .005, "frame", 0, 5) for x in (-.5, .5)]
    k.solid((1.5, .6, 2.05), (0, 0, 1.025))


def duct_round(k):
    """Spiral duct under a ceiling, 2.0 long (x), 0.32 across, z 0 is the ceiling; joins end to end, a grille on the underside."""
    n = (21, 11, 2)[k.d]; k.tube([(-1 + 2 * i / (n - 1), 0, -.22) for i in range(n)], [.163 if i % 2 else .156 for i in range(n)], "metal", sides=(16, 10, 7)[k.d])
    for x in (-.6, .6): k.tube([(x + 0 * a, .175 * math.cos(a), -.22 + .175 * math.sin(a)) for a in arc(-math.pi, 0, (10, 6, 3)[k.d], lambda t: t)], .008, "frame", sides=4); [rod(k, (x, s * .175, -.22), (x, s * .175, 0), .006, "frame", 1, 4) for s in (-1, 1)]
    B(k, -.18, .18, -.09, .09, -.41, -.36, "frame", .004, 1); [B(k, -.16 + i * .05, -.145 + i * .05, -.08, .08, -.418, -.409, "metal", 0, 0) for i in range(7)]


def line_drying(k):
    """Two cords along x with bunches hung head down, 2.0 long; z 0 is the ceiling, reaches 0.85 down."""
    for x in (-.96, .96): B(k, x - .02, x + .02, -.22, .22, -.10, -.07, "wood", .003); [rod(k, (x, y, 0), (x, y, -.08), .006, "cord", 1, 5) for y in (-.18, .18)]
    r = random.Random(3)
    for y in (-.18, .18):
        k.tube([(-.96, y, -.10), (0, y, -.13), (.96, y, -.10)], .004, "cord", sides=4)
        for i in range((7, 5, 4)[k.d]):
            n = (7, 5, 4)[k.d]; x = -.84 + 1.68 * i / (n - 1); h = r.uniform(.40, .58); rod(k, (x, y, -.12), (x, y, -.12 - h * .5), .007, "wood", 1, 5)
            for q in range((10, 6, 4)[k.d]):
                a = q * 2.4 + r.random(); g = -.17 - h * q / (10, 6, 4)[k.d]; l = r.uniform(.11, .17); c = Vector((x, y, g)); d = Vector((math.cos(a) * .75, math.sin(a) * .75, -.65)); w = Vector((-math.sin(a), math.cos(a), 0)); k.sheet(lambda u, v, c=c, d=d, w=w, l=l: c + d * l * v + w * (u - .5) * l * (.85 - .5 * v), 1, 1, "leaf", .003, .5)


def hatch_cellar(k):
    """Steel cellar hatch leaf 1.28 (x) x 2.52 (y) x 0.07: hinge line along y on x 0, chequer ribs, pull handle at the free side."""
    B(k, 0, 1.28, -1.26, 1.26, 0, .035, "body", .006); [B(k, .06, 1.22, y - .03, y + .03, .035, .05, "body", .004, 1) for y in (-1.15, -.58, 0, .58, 1.15)]; [B(k, x - .03, x + .03, -1.18, 1.18, .035, .048, "body", .004, 1) for x in (.08, 1.20)]
    k.tube([(1.08, -.13, .035), (1.08, -.12, .068), (1.08, .12, .068), (1.08, .13, .035)], .010, "metal", sides=(8, 5, 4)[k.d]); [k.lathe([(.018, -.09), (.018, .09)], (0, y, .02), "metal", (10, 6, 4)[k.d], (90, 0, 0)) for y in (-.9, 0, .9)]; k.solid((1.28, 2.52, .05), (.64, 0, .025))


def hatch_boards(k):
    """Floor boards on battens that slide as one plate, 2.66 (x) x 1.30 (y) x 0.036, with an iron ring."""
    for i in range(7): y = -.557 + i * .1857; k.box((2.66, .182, .036), (0, y, .018), (0, 0, 0), "wood", .004)
    for x in (-1.1, 1.1): [k.lathe([(.007, 0), (.006, .003), (0, .004)], (x, -.557 + i * .1857, .036), "metal", 6) for i in range(7)] if k.d == 0 else None
    k.tube([(1.12 + .045 * math.cos(a * math.tau / 12), .045 * math.sin(a * math.tau / 12), .043) for a in range(0, 12, (1, 2, 4)[k.d])], .006, "metal", closed=True, sides=(6, 4, 4)[k.d]); k.solid((2.66, 1.30, .036), (0, 0, .018))


def mirror_fitting(k):
    """Full-length fitting-room mirror in a pale frame with a lit head, 1.14 x 0.05 x 2.25; back on y 0, foot on z 0."""
    B(k, -.57, .57, -.03, 0, 0, 2.25, "frame", .004); B(k, -.47, .47, -.036, -.03, .12, 2.05, "mirror", 0); [B(k, s * .52 - .05, s * .52 + .05, -.05, -.03, .02, 2.23, "frame", .006) for s in (-1, 1)]; B(k, -.47, .47, -.05, -.03, .02, .12, "frame", .006); B(k, -.47, .47, -.05, -.03, 2.05, 2.23, "frame", .006); B(k, -.40, .40, -.056, -.05, 2.12, 2.16, "glow", 0)
    k.lathe([(.012, 0), (.016, .03), (0, .036)], (.52, -.05, 1.05), "metal", (12, 8, 5)[k.d], (90, 0, 0)); k.solid((1.14, .05, 2.25), (0, -.025, 1.125))


def tomb_slab(k):
    """Stone chest tomb, 2.20 (y) x 1.0 (x) x 0.80 high: panelled sides and a heavy bevelled lid with a plain cross."""
    B(k, -.50, .50, -1.10, 1.10, 0, .10, "stone", .012); B(k, -.42, .42, -1.02, 1.02, .10, .64, "stone", .006); [B(k, s * .42 - .025, s * .42 + .025, y - .27, y + .27, .18, .56, "dark", .010, 1) for s in (-1, 1) for y in (-.66, 0, .66)]; [k.box((.12, .12, .54), (x * .42, y * 1.02, .37), (0, 0, 0), "stone", .012) for x in (-1, 1) for y in (-1, 1)]
    B(k, -.52, .52, -1.12, 1.12, .64, .72, "stone", .014); B(k, -.42, .42, -1.02, 1.02, .72, .78, "stone", .020); [(B(k, -.42, .42, *sorted((s * 1.02, s * 1.03)), .10, .64, "stone", 0), B(k, -.29, .29, *sorted((s * 1.03, s * 1.045)), .18, .56, "dark", .006, 1), B(k, -.52, .52, *sorted((s * 1.12, s * 1.126)), .64, .72, "stone", 0)) for s in (-1, 1)]; B(k, -.045, .045, -.75, .75, .78, .80, "dark", .006); B(k, -.24, .24, .28, .37, .78, .799, "dark", .006); k.solid((1.0, 2.2, .78), (0, 0, .39))


def track_rail(k):
    """Old underground track, a 4.0 m piece along x: gauge 1.45, sleepers in the bed, z 0 = floor of the trench, rail top at 0.24."""
    for i in range(5): k.box((.24, 2.4, .10), (-1.6 + i * .8, 0, .05), (0, 0, 0), "wood", .010)
    for s in (-1, 1):
        y = s * .76; B(k, -2, 2, y - .065, y + .065, .10, .115, "iron", 0); B(k, -2, 2, y - .010, y + .010, .115, .205, "iron", 0, 1); B(k, -2, 2, y - .035, y + .035, .200 if k.d < 2 else .115, .24, "iron", .006); [B(k, -1.68 + i * .8, -1.52 + i * .8, y - .10, y + .10, .10, .125, "iron", .003, 0) for i in range(5)]
        k.solid((4.0, .08, .24), (0, y, .12))


def louvre_wall(k):
    """Louvred steel vent for a wall, 1.50 x 0.75; back on y 0, lower edge on z 0."""
    B(k, -.75, .75, -.012, 0, 0, .75, "dark", 0); [B(k, s * .72 - .03, s * .72 + .03, -.05, 0, 0, .75, "body", .004) for s in (-1, 1)]; [B(k, -.75, .75, -.05, 0, z, z + .05, "body", .004) for z in (0, .70)]; [k.box((1.40, .055, .006), (0, -.026, .085 + i * (.067 if k.d < 2 else .15)), (-38, 0, 0), "body", 0) for i in range(10 if k.d < 2 else 4)]


def leaf(k, base, yaw, length, width, rise, droop, mat, box=None):
    """One leaf seen from both sides: pointed oval, folded along its rib, on a short stalk. 24 triangles near, 8 far. box = (x, y) limits the tips keep inside."""
    T = ((0, .10), (.22, .78), (.52, 1), (.80, .62), (1, 0)) if k.d == 0 else ((0, .12), (.45, 1), (1, 0)); d = Vector((math.cos(yaw), math.sin(yaw), 0)); s = Vector((-math.sin(yaw), math.cos(yaw), 0)); b = Vector(base)
    if box:
        for a in (0, 1):
            if abs(d[a]) > .05: length = min(length, max(.05, (box[a] - (b[a] if d[a] > 0 else -b[a]) - width * .5 * abs(s[a])) / abs(d[a])))
    def p(t, w): return b + d * length * (.12 + .88 * t) + s * width * .5 * w + Vector((0, 0, length * (rise * t - droop * t * t) + width * .16 * abs(w)))
    bm = bmesh.new()
    for side in (0, 1):
        rows = [[bm.verts.new(p(t, e * w)) for e in (-1, 0, 1)] for t, w in T]
        for a, c in zip(rows, rows[1:]):
            for i in (0, 1): q = [a[i], a[i + 1], c[i + 1], c[i]]; bm.faces.new(q if side == 0 else q[::-1])
    bmesh.ops.dissolve_degenerate(bm, dist=1e-5, edges=bm.edges[:]); k._add(bm, mat, sharp=80, tile=.3)


def leafy(k, x, y, z, h, size, r, box=None):
    """Generic broad-leaved crop plant: a stem with pairs of leaves, large below, small on top. About 560 triangles near."""
    lean = (r.uniform(-.03, .03), r.uniform(-.03, .03)); P = lambda t: (x + lean[0] * t, y + lean[1] * t, z + h * t); k.tube([P(0), P(.5), P(.96)], [.009, .007, .004], "leafb", sides=(5, 4, 3)[k.d]) if k.d < 2 else None; n = (11, 7, 4)[k.d]; turn = r.uniform(0, 3)
    for i in range(n):
        t = .12 + .86 * i / (n - 1); g = size * (1.05 - .62 * t) * (1, 1.12, 1.35)[k.d]
        for o in (0, math.pi): leaf(k, P(t), turn + i * 1.75 + o + r.uniform(-.2, .2), g * r.uniform(.9, 1.1), g * .56, .30 + .75 * t, .55 - .15 * t, "leaf" if (i + (o > 0)) % 3 else "leafb", box)


def leafy_row(h, size, seed):
    def f(k):
        r = random.Random(seed)
        for i in range(3): leafy(k, -.45 + i * .45 + r.uniform(-.03, .03), r.uniform(-.03, .03), 0, h * r.uniform(.9, 1.06), size, r, (.70, .255))
    f.__doc__ = f"Three leafy plants for one tray of rack_grow, 1.40 (x) x 0.51, about {h:.2f} high; z 0 = soil. Leaves stay inside the posts."; return f


def portal(w):
    """Framed doorway: moulded timber casing round a clear opening 2.40 high, with a rod and two heavy curtains tied back; wall face on y 0, seen from -y. Not solid."""
    def f(k):
        o = w / 2
        for s in (-1, 1): B(k, *sorted((s * o, s * (o + .11))), -.045, 0, 0, 2.40, "wood", .008); B(k, *sorted((s * (o + .085), s * (o + .125))), -.06, 0, 0, 2.52, "wood", .006, 1); B(k, *sorted((s * (o - .01), s * (o + .13))), -.065, 0, 0, .16, "wood", .008, 1)
        B(k, -o - .11, o + .11, -.045, 0, 2.40, 2.51, "wood", .008); B(k, -o - .16, o + .16, -.085, 0, 2.51, 2.56, "wood", .010); rod(k, (-o - .08, -.10, 2.36), (o + .08, -.10, 2.36), .014, "metal"); [k.lathe([(.0, -.03), (.022, -.015), (.026, 0), (.018, .02), (0, .03)], (s * (o + .09), -.10, 2.36), "metal", (12, 8, 5)[k.d], (0, 90, 0)) for s in (-1, 1)]
        for s in (-1, 1):   # gathered at 1.05 m, open above and below; never more than 0.13 into the opening beside the head
            def c(u, v, s=s):
                z = 2.36 - v * 2.34; g = math.exp(-((z - 1.05) / .42) ** 2); wide = .27 * (1 - g) + .11 * g if z > 1.05 else .20 * (1 - g) + .11 * g; inner = o - .13 + .10 * g; x = inner + u * wide; return (s * x, -.10 - .030 * math.sin(u * math.tau * 3.5) * (1 - .55 * g), z)
            k.sheet(c, (18, 10, 5)[k.d] * (1, 2, 4)[k.d], (9, 6, 3)[k.d] * (1, 2, 4)[k.d], "cloth", .012, .5); B(k, *sorted((s * (o - .035), s * (o + .10))), -.155, -.045, 1.03, 1.075, "metal", .008, 1)
    return f


def neon_wave(k):
    """Wall sign without letters: three breaking waves in glass tube on a dark board, 2.60 x 1.10; back on y 0, middle at z 0."""
    B(k, -1.30, 1.30, -.03, 0, -.55, .55, "body", .010); n = (34, 18, 9)[k.d]
    for row, (z, a, m) in enumerate(((.16, .17, "glow"), (-.10, .14, "glowb"), (-.33, .10, "glow"))): k.tube([(-1.12 + 2.24 * i / n, -.065, z + a * abs(math.sin(math.pi * (i / n * 3 + row * .33))) ** .7 - a * .4) for i in range(n + 1)], .014, m, sides=(7, 5, 3)[k.d])
    k.tube([(.62 + .15 * math.cos(math.tau * i / (18, 10, 6)[k.d]), -.065, .37 + .11 * math.sin(math.tau * i / (18, 10, 6)[k.d])) for i in range((18, 10, 6)[k.d])], .012, "glowb", closed=True, sides=(6, 4, 3)[k.d]); [B(k, x - .012, x + .012, -.065, -.03, z, z + .02, "metal", 0, 1) for x in (-1.0, -.35, .35, 1.0) for z in (.12, -.12, -.35)]


def neon_glass(k):
    """Wall sign without letters: a cocktail glass with a straw and an olive in glass tube, 0.90 x 1.30; back on y 0, middle at z 0."""
    B(k, -.45, .45, -.03, 0, -.65, .65, "body", .010); s = (7, 5, 3)[k.d]; k.tube([(-.32, -.065, .34), (0, -.065, -.04), (.32, -.065, .34)], .014, "glow", sides=s); k.tube([(-.32, -.065, .34), (.32, -.065, .34)], .014, "glow", sides=s); k.tube([(0, -.065, -.04), (0, -.065, -.44)], .014, "glow", sides=s); k.tube([(-.20, -.065, -.47), (0, -.065, -.44), (.20, -.065, -.47)], .014, "glow", sides=s); k.tube([(-.02, -.08, .06), (.24, -.08, .54)], .011, "glowb", sides=s)
    n = (14, 8, 5)[k.d]; k.tube([(.06 + .05 * math.cos(math.tau * i / n), -.08, .20 + .05 * math.sin(math.tau * i / n)) for i in range(n)], .011, "glowb", closed=True, sides=s); [B(k, x - .012, x + .012, -.065, -.03, z, z + .02, "metal", 0, 1) for x, z in ((-.2, .32), (.2, .32), (0, -.25))]


def poster(kind):
    """Framed poster without text, 0.80 x 1.15; back on y 0, middle at z 0."""
    def f(k):
        B(k, -.40, .40, -.022, 0, -.575, .575, "frame", .006); B(k, -.365, .365, -.026, -.022, -.54, .54, "paper", 0); n = (30, 16, 9)[k.d]
        if kind == "record":
            for r0, m, y in ((.29, "ink", .029), (.20, "paper", .031), (.19, "ink", .033), (.10, "accent", .035), (.018, "paper", .037)): k.lathe([(r0, 0), (0, .001)], (0, -y, .10), m, n, (90, 0, 0))
            [B(k, -.29, .29, -.029, -.026, z, z + .025, "accent", 0) for z in (-.36, -.42, -.48)]
        elif kind == "sun":
            k.lathe([(.23, 0), (0, .001)], (0, -.029, .20), "accent", n, (90, 0, 0)); [B(k, -.33, .33, -.032, -.029, -.06 - i * .085, -.02 - i * .085, "ink", 0) for i in range(6)]; [B(k, -.25, .25, -.033, -.031, .02 + i * .05, .032 + i * .05, "paper", 0, 1) for i in range(3)]
        else:
            for i in range(7): h = (.18, .42, .30, .62, .48, .34, .22)[i]; B(k, -.31 + i * .092, -.25 + i * .092, -.029, -.026, -.34, -.34 + h, "accent" if i % 2 else "ink", 0)
            B(k, -.33, .33, -.029, -.026, -.44, -.40, "ink", 0); k.lathe([(.05, 0), (0, .001)], (.20, -.029, .40), "accent", n, (90, 0, 0))
    return f


def S(slots, **v): return {n: dict(zip(slots.split(), m.split())) for n, m in v.items()}


make("bar_club", bar_club, S("body top glow metal", night="plastic_black leather_oxblood glow_pink bare_brass", amber="wood_dark leather_oxblood glow_warm bare_brass", ice="plastic_black leather_black glow_aqua bare_steel"))
make("bar_club_back", bar_back, S("body glow metal mirror glass", night="plastic_black glow_warm bare_brass wood_teak plastic_green", amber="wood_dark glow_warm bare_brass wood_teak plastic_green"))   # wood instead of a mirror: that showed the bright sky (31 Dec)
make("rig_spots", rig_spots, S("metal body glow glowb", pink="metal_grey plastic_black glow_pink glow_aqua", warm="metal_grey plastic_black glow_warm glow_pink"), surface="metal")
make("neon_tube", neon_tube, S("body glow", pink="plastic_black glow_pink", aqua="plastic_black glow_aqua", warm="plastic_black glow_warm"), surface="metal")
make("floor_dance", floor_dance, S("metal tile glow glowb", mixed="metal_black plastic_black glow_pink glow_aqua", cool="metal_black plastic_black glow_aqua glow_white", warm="metal_black plastic_black glow_yellow glow_pink"))
make("stage_dj", stage_dj, S("body top glow metal", night="plastic_black wood_dark glow_pink metal_grey", ice="plastic_black plastic_grey glow_aqua metal_white"))
make("door_bunker", door_bunker, S("body trim metal", green="metal_green metal_black bare_steel", black="metal_black metal_grey bare_steel", grey="metal_grey metal_black bare_steel"), surface="metal")
make("slot_eye", slot_eye, S("body metal", black="metal_black bare_steel", green="metal_green bare_steel"), surface="metal")
make("rack_grow", rack_grow, S("frame tray glow", pink="metal_white plastic_black glow_pink", white="metal_grey plastic_black glow_white"), surface="metal")
make("duct_round", duct_round, S("metal frame", zinc="steel_plain metal_black", white="metal_white metal_grey"), surface="metal")
make("line_drying", line_drying, S("wood cord leaf", green="wood_grey canvas_sand leaf_mid", dry="wood_pale canvas_white leaf_dark"))
make("hatch_cellar", hatch_cellar, S("body metal", green="metal_green bare_steel", grey="metal_grey metal_black", rust="metal_red metal_black"), surface="metal")
make("hatch_boards", hatch_boards, S("wood metal", pale="wood_pale metal_black", grey="wood_grey metal_black", dark="wood_dark metal_grey"))
make("mirror_fitting", mirror_fitting, S("frame mirror glow metal", white="paint_white bare_mirror glow_warm bare_brass", dark="wood_dark bare_mirror glow_warm bare_steel"))
make("tomb_slab", tomb_slab, S("stone dark", grey="stone_grey stone_dark", sand="stone_lime stone_grey"))
make("track_rail", track_rail, S("wood iron", old="wood_dark metal_red", grey="wood_grey metal_black"), surface="metal")
make("louvre_wall", louvre_wall, S("body dark", green="metal_green plastic_black", grey="metal_grey plastic_black"), surface="metal")
GREENS = S("leaf leafb", mid="leaf_mid leaf_dark", pale="leaf_pale leaf_mid")
make("leafy_row_tall", leafy_row(.56, .27, 4), GREENS); make("leafy_row_low", leafy_row(.34, .23, 9), GREENS)
DRAPES = S("wood cloth metal", wine="wood_dark canvas_wine bare_brass", night="plastic_black canvas_charcoal bare_steel", green="wood_dark canvas_green bare_brass")
make("portal_curtain", portal(1.10), DRAPES); make("portal_curtain_wide", portal(1.60), DRAPES)
make("neon_wave", neon_wave, S("body glow glowb metal", aqua="plastic_black glow_aqua glow_pink metal_grey", pink="plastic_black glow_pink glow_white metal_grey"), surface="metal")
make("neon_glass", neon_glass, S("body glow glowb metal", pink="plastic_black glow_pink glow_yellow metal_grey", warm="plastic_black glow_warm glow_aqua metal_grey"), surface="metal")
POSTERS = S("frame paper ink accent", coral="plastic_black plastic_sand plastic_navy plastic_coral", turq="plastic_black plastic_white plastic_red plastic_turq")
make("poster_record", poster("record"), POSTERS); make("poster_sun", poster("sun"), POSTERS); make("poster_bars", poster("bars"), POSTERS)
