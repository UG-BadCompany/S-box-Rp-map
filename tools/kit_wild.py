"""Rustic, camp, farm and mining pieces of the Ironvale kit. Run from tools: python blender_run.py kit_wild.py [model ...]
Only tints over the shared textures are added here (bark, rust, iron, olive ...) plus two rock materials that the map already loads."""
from kit_core import *

# paths only: writing the shared palette again would make the editor recompile it on every run
if not M:
    if not (TEX / "kit_paint_white.vmat").exists(): materials()
    for t in ("paint", "metal", "canvas", "plastic"):
        for c in PALETTE: M[f"{t}_{c}"] = f"materials/ironvale_kit/kit_{t}_{c}.vmat"
    for c in ("teak", "grey", "dark", "pale"): M[f"wood_{c}"] = f"materials/ironvale_kit/kit_wood_{c}.vmat"
    for c in ("natural", "white", "brown", "grey"): M[f"weave_{c}"] = f"materials/ironvale_kit/kit_weave_{c}.vmat"
    for c in ("stripe", "coral", "navy"): M[f"canvas_striped_{c}"] = f"materials/ironvale_kit/kit_canvas_striped_{c}.vmat"


def own(name, tex, tint):
    p = TEX / f"kit_{name}.vmat"; line = f"[{tint[0]:.4f} {tint[1]:.4f} {tint[2]:.4f} 0.000000]"
    if not p.exists() or line not in p.read_text("utf-8"): vmat(f"kit_{name}", tex, tint)
    M[name] = f"materials/ironvale_kit/kit_{name}.vmat"


# own muted timber: the shared teak and pale tones look orange and yellow in the game
for n_, t_, c_ in (("wood_tan", "wood", (.60, .55, .485)), ("wood_straw", "wood", (.80, .785, .745)), ("paint_brown", "paint", (.24, .155, .10)), ("metal_clean", "plastic", (.93, .92, .87)), ("metal_chrome", "plastic", (.66, .68, .69)), ("glass_dark", "plastic", (.10, .125, .14)), ("wood_bark", "wood", (.23, .17, .125)), ("wood_char", "wood", (.075, .068, .062)), ("wood_honey", "wood", (.69, .625, .535)), ("wood_barn", "wood", (.44, .16, .12)), ("metal_iron", "metal", (.115, .115, .125)), ("metal_rust", "metal", (.34, .17, .095)),
                   ("metal_steel", "metal", (.62, .64, .65)), ("metal_olive", "metal", (.25, .28, .17)), ("metal_yellow", "metal", (.80, .56, .11)), ("canvas_olive", "canvas", (.30, .33, .20)), ("canvas_jute", "canvas", (.62, .48, .31)),
                   ("weave_hay", "weave", (.84, .68, .33)), ("canvas_wool", "canvas", (.60, .58, .54)), ("canvas_brown", "canvas", (.34, .22, .14)), ("solar_cell", "plastic", (.035, .055, .11)), ("brick_red", "paint", (.36, .165, .12)), ("gold_bar", "plastic", (.86, .60, .17)), ("stone_pale", "canvas", (.66, .64, .59)), ("metal_brass", "metal", (.72, .53, .24))): own(n_, t_, c_)
M["wood_teak"], M["wood_pale"] = M["wood_tan"], M["wood_straw"]
M["rock"] = "materials/cliff/cliff_rock_b.vmat"; M["rock_dark"] = "materials/cliff/cliff_rock_a.vmat"; M["dirt"] = "materials/generic/floor_dirt_a.vmat"


# ---------------------------------------------------------------- helpers
def aim(d):
    """Turn in degrees that points local z along d."""
    e = Vector((0, 0, 1)).rotation_difference(Vector(d).normalized()).to_euler(); return tuple(math.degrees(a) for a in e)


def bar(k, a, b, w, h, mat, bevel=.004, up=(0, 0, 1)):
    """Sawn member from a to b, w wide, h high."""
    a, b = Vector(a), Vector(b); x = (b - a).normalized(); u = Vector(up) if abs(x.dot(Vector(up))) < .97 else Vector((0, 1, 0)); y = u.cross(x).normalized(); z = x.cross(y)
    e = Matrix((x, y, z)).transposed().to_euler(); k.box(((b - a).length, w, h), (a + b) / 2, tuple(math.degrees(t) for t in e), mat, bevel)


class grain:
    """While open, everything added gets its grain along direction d (round timber would otherwise show rings)."""
    def __init__(self, k, d): self.k, self.d = k, Vector(d).normalized(); self.s = self.d.orthogonal().normalized(); self.t = self.d.cross(self.s)
    def __enter__(self):
        old = self.old = self.k._add; d, s, t = self.d, self.s, self.t
        def add(bm, mat, at=(0, 0, 0), turn=(0, 0, 0), uv=None, sharp=38, tile=.5): old(bm, mat, at, turn, lambda c, n: (c.dot(d), c.dot(s) if abs(n.dot(t)) > abs(n.dot(s)) else c.dot(t)) if abs(n.dot(d)) < .7 else (c.dot(s), c.dot(t)), sharp, tile)
        self.k._add = add
    def __exit__(self, *_): del self.k._add


def rod(k, a, b, r, mat, sides=None, r2=None, dome=0):
    """Round bar, pipe or disc from a to b with flat or slightly domed ends."""
    a, b = Vector(a), Vector(b); l = (b - a).length; r2 = r if r2 is None else r2; c = min(r * .12, l * .2, .006) if k.d == 0 else 0
    with grain(k, (0, 0, 1)): k.lathe(([(0, 0)] if dome else []) + ([(r - c, 0), (r, c), (r2, l - c), (r2 - c, l)] if c else [(r, 0), (r2, l)]) + ([(0, l + dome)] if dome else []), a, mat, sides or (14, 8, 5)[k.d], aim(b - a))


def log(k, a, b, r, bark="bark", cut="cut", r2=None, sides=None, bend=.02, seed=0):
    """Round timber: slightly crooked, never quite round, sawn ends in another material."""
    a, b = Vector(a), Vector(b); d = b - a; q = random.Random(hash((round(a.x, 3), round(a.y, 3), round(a.z, 3), seed)) & 0xffff); n = ((6, 3, 1) if r > .05 else (3, 2, 1))[k.d] if d.length > r * 4 else 1; s = d.orthogonal().normalized(); t = d.normalized().cross(s); r2 = r if r2 is None else r2
    ph = q.uniform(0, 6.28); pts = [a + d * (i / n) + (s * math.cos(ph) + t * math.sin(ph)) * bend * math.sin(math.pi * i / n) for i in range(n + 1)]; rs = [(r + (r2 - r) * i / n) * (1 + (q.uniform(-.05, .05) if 0 < i < n else 0)) for i in range(n + 1)]
    m = sides or ((14, 8, 5) if r > .05 else (9, 6, 4))[k.d]; 
    with grain(k, d): k.tube(pts, rs, bark, sides=m, caps=False)
    e = .004 if k.d < 2 else 0
    for p, w, rr in ((pts[0], pts[0] - pts[1], rs[0]), (pts[-1], pts[-1] - pts[-2], rs[-1])):
        w = w.normalized(); k.lathe([(rr * 1.0, -.002), (rr * .93, e), (0, e)], p, cut, m, aim(w))


def rock(k, c, r, mat="rock", squash=(1, 1, .7), seed=0, tile=1.1, cuts=9, sub=None):
    """Broken stone: a ball cut by planes."""
    q = random.Random(seed * 7919 + 13); bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub or (3, 2, 1)[k.d], radius=1)
    pl = [(Vector((q.gauss(0, 1), q.gauss(0, 1), q.gauss(0, 1))).normalized(), q.uniform(.62, .92)) for _ in range(cuts)]
    for v in bm.verts:
        for n, d in pl:
            e = v.co.dot(n) - d
            if e > 0: v.co -= n * e
        v.co = Vector((v.co.x * r * squash[0], v.co.y * r * squash[1], v.co.z * r * squash[2]))
    k._add(bm, mat, c, (0, 0, q.uniform(0, 360)), sharp=28, tile=tile)


def blob(k, f, nu, nv, mat, tile=.5, sharp=70):
    """Closed soft body: f(a, t) gives a point for angle share a and height share t, poles at t 0 and 1."""
    s = (1, 2, 3)[k.d]; nu, nv = max(6, nu // s), max(4, nv // s); bm = bmesh.new(); rows = [[bm.verts.new(f(0, 0))]] + [[bm.verts.new(f(i / nu, j / nv)) for i in range(nu)] for j in range(1, nv)] + [[bm.verts.new(f(0, 1))]]
    for a, b in zip(rows, rows[1:]):
        for i in range(nu):
            v = [a[i % len(a)], a[(i + 1) % len(a)], b[(i + 1) % len(b)], b[i % len(b)]]; v = [w for n, w in enumerate(v) if w is not v[n - 1]]; bm.faces.new(v)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); k._add(bm, mat, sharp=sharp, tile=tile)


def sack(k, c, w, l, h, mat, turn=0, seed=0, stand=False):
    """Filled sack: flat sewn ends, belly resting on what is under it."""
    q = random.Random(seed); ph = [q.uniform(0, 6.28) for _ in range(4)]; ca, sa = math.cos(math.radians(turn)), math.sin(math.radians(turn)); c = Vector(c)
    def f(a, t):
        g = 2 * math.pi * a
        if stand:                                                                     # upright, tied neck
            z = t * h; r = (1 - abs(2 * min(t / .8, 1) - 1) ** 4) ** .5 if t < .74 else .22 + .5 * max(0, (t - .84)) ; r = max(r, .0 if t in (0, 1) else .2); r *= 1 + .05 * math.sin(3 * g + ph[0]) * (1 - t) + .04 * math.sin(7 * g + ph[1]) * t; x, y = math.cos(g) * r * w / 2, math.sin(g) * r * l / 2
        else:                                                                         # lying: t runs along the sack, seam ends drawn out flat
            e = min(1, math.sin(math.pi * t) ** .42) if 0 < t < 1 else 0; hh = e * (1 + .05 * math.sin(5 * t * 3 + ph[2])); cz = math.sin(g); y = (t - .5) * l * (1 + .03 * math.sin(2 * g)); x = math.copysign(abs(math.cos(g)) ** .7, math.cos(g)) * w / 2 * (.80 + .20 * e) * (1 if 0 < t < 1 else .0); z = h * .5 * hh * math.copysign(abs(cz) ** .8, cz) * (1 if cz > 0 else .92) + h * .46 + .012 * math.sin(4 * g + 9 * t + ph[3]) * (cz > 0)
        return (c.x + x * ca - y * sa, c.y + x * sa + y * ca, c.z + z)
    blob(k, f, 18, 14, mat)


def coil(k, c, r, turns, th, mat, flat=.25, seed=1, tail=True):
    """Rope laid in rings."""
    q = random.Random(seed); n = int(turns * (14, 9, 6)[k.d]); pts = []
    for i in range(n + 1):
        t = i / n; a = t * turns * 2 * math.pi; lay = t * turns; rr = r * (1 - flat * ((lay % 3) / 3)) * (1 + .03 * math.sin(a * 1.7)); pts.append((c[0] + math.cos(a) * rr, c[1] + math.sin(a) * rr, c[2] + th + (lay // 3) * th * 1.8 + .004 * math.sin(a * 3)))
    if tail: x, y, z = pts[-1]; pts += [(x + .05, y - .05, c[2] + th * 1.6), (x + .14, y - .15, c[2] + th), (x + .16, y - .28, c[2] + th)]
    k.tube(pts, th, mat, sides=(7, 5, 3)[k.d])


def quilt(k, w, l, z, y0, mat, drop=.16, th=.03, seed=1, fold=0):
    """Blanket over a mattress w wide: hangs over both sides, soft folds; from y0 towards -y for l."""
    q = random.Random(seed); ph = [q.uniform(0, 6.28) for _ in range(4)]
    def f(u, v):
        s = (u - .5) * (w + 2 * drop); e = w / 2; over = max(0, abs(s) - e); x = math.copysign(min(abs(s), e) + min(over, .05) * .6 + .012 * math.sin(v * 17 + ph[0]) * (over > .02), s)
        zz = z + th / 2 + (.045 * math.sin(math.pi * min(1, max(0, u * 1.3 - .15))) if w > .7 else .02) + .010 * math.sin(v * 11 + s * 5 + ph[1]) + .008 * math.sin(s * 13 + ph[2]) - max(0, over - .015) * (1 + .12 * math.sin(v * 9 + ph[3])); return (x, y0 - v * l + .01 * math.sin(s * 6), zz)
    k.sheet(f, 16, 10, mat, th, sharp=80)
    if fold: k.sheet(lambda u, v: ((u - .5) * (w + .05), y0 + .02 - v * fold, z + th * 1.5 + .022 + (.045 * math.sin(math.pi * min(1, max(0, u * 1.3 - .15))) if w > .7 else .02) + .005 * math.sin(u * 14)), 12, 3, "sheetc", .018, sharp=80)


def lite(k, size, at, turn=(0, 0, 0), mat="wood", bevel=.003):
    """Board with a single bevel: for pieces made of many boards."""
    d = k.d; k.d = max(d, 1); k.box(size, at, turn, mat, bevel); k.d = d


def ring(k, prof, at, mat, turn=(0, 0, 0), sides=None, squash=(1, 1)):
    """Turned hoop: a closed section, open in the middle (lathe would fill it with discs)."""
    n = sides or (26, 14, 8)[k.d]; bm = bmesh.new(); r = [[bm.verts.new((q * math.cos(2 * math.pi * j / n) * squash[0], q * math.sin(2 * math.pi * j / n) * squash[1], z)) for j in range(n)] for q, z in prof]
    for a, b in zip(r, r[1:] + r[:1]):
        for j in range(n): bm.faces.new((a[j], a[(j + 1) % n], b[(j + 1) % n], b[j]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); R = max(q for q, _ in prof); k._add(bm, mat, at, turn, lambda c, m: (math.atan2(c.y, c.x) * R, c.z), sharp=42)


# ---------------------------------------------------------------- seats
def chair_log(k):
    """Armchair of peeled poles with a plank seat."""
    for s in (-1, 1):
        log(k, (s * .31, -.30, 0), (s * .31, -.30, .64), .042, r2=.038); log(k, (s * .31, .27, 0), (s * .30, .36, .98), .044, r2=.036); log(k, (s * .31, -.36, .62), (s * .31, .36, .64), .04); log(k, (s * .31, -.28, .34), (s * .31, .30, .32), .032)
    for y, z in ((-.30, .33), (.29, .31), (.35, .90), (.30, .52)): log(k, (-.31, y, z), (.31, y, z), .033 if z < .8 else .04)
    for i in range(5): k.box((.60, .106, .03), (0, -.25 + i * .115, .385 - i * .006), (-3, 0, 0), "seat", .007)
    for i in range(5): log(k, (-.2 + i * .1, .303, .50), (-.2 + i * .1, .35, .90), .019)
    k.solid((.70, .72, .40), (0, 0, .2)); k.solid((.68, .10, .60), (0, .34, .68)); k.solid((.09, .72, .3), (.31, 0, .5)); k.solid((.09, .72, .3), (-.31, 0, .5))


def chair_ladderback(k):
    """Turned ladder-back chair with a woven seat."""
    P = "frame"
    for s in (-1, 1):
        k.lathe([(.014, 0), (.019, .05), (.021, .3), (.022, .43), (.016, .455), (0, .46)], (s * .215, -.19, 0), P, (12, 8, 5)[k.d]); k.tube([(s * .18, .20, 0), (s * .18, .185, .42), (s * .185, .205, .75), (s * .185, .25, 1.02)], [.017, .021, .02, .013], P); k.lathe([(.012, 0), (.018, .014), (.014, .034), (0, .042)], (s * .185, .25, 1.015), P, 10)
        for z in (.16, .30): rod(k, (s * .21, -.19, z), (s * .18, .19, z), .011, P, 8)
    for z in (.20, .34): rod(k, (-.21, -.19, z), (.21, -.19, z), .012, P, 8)
    rod(k, (-.18, .19, .24), (.18, .19, .24), .011, P, 8)
    for z, y, h in ((.58, .19, .07), (.73, .203, .075), (.89, .225, .085)): k.sheet(lambda u, v, z=z, y=y, h=h: ((u - .5) * .36, y + .03 * math.sin(math.pi * u), z + (v - .5) * h + (.018 * math.sin(math.pi * u) if v > .5 else 0)), 10, 2, P, .011)
    k.sheet(lambda u, v: ((u - .5) * (.45 - .07 * v), -.205 + v * .40, .452 - .022 * math.sin(math.pi * u) * math.sin(math.pi * v)), 8, 8, "seat", .034, tile=.42)
    k.solid((.46, .42, .47), (0, 0, .235)); k.solid((.40, .05, .55), (0, .21, .74))


def stool_stump(k):
    """Seat sawn from a trunk, with root flare and a drying crack."""
    n = 40; prof = [(.235, 0), (.215, .05), (.195, .14), (.19, .30), (.196, .43), (.186, .445)]
    def f(u, v):
        q = v * (len(prof) - 1); i = min(int(q), len(prof) - 2); t = q - i; r = prof[i][0] + (prof[i + 1][0] - prof[i][0]) * t; z = prof[i][1] + (prof[i + 1][1] - prof[i][1]) * t; a = 2 * math.pi * u; r *= 1 + .045 * math.sin(5 * a + 1) * (1 - v * .6) + .018 * math.sin(17 * a) + (.012 * math.sin(33 * a) if k.d == 0 else 0); return (math.cos(a) * r, math.sin(a) * r, z)
    k.sheet(f, n, 5, "bark", .012, uvf=lambda u, v: (v * .45, u * 1.25)); k.lathe([(.188, .438), (.182, .446), (.09, .447), (0, .444)], (0, 0, 0), "cut", (28, 14, 8)[k.d])
    if k.d == 0: k.prism([(0, -.004), (.16, -.001), (.16, .001), (0, .004)], .003, (.012, 0, .4475), (90, 0, 25), "bark", 0)
    k.solid((.36, .36, .445), (0, 0, .2225))


def stool_milking(k):
    k.lathe([(.145, .30), (.155, .306), (.155, .332), (.147, .34), (.05, .334), (0, .333)], (0, 0, 0), "seat", (24, 14, 8)[k.d])
    for a in (90, 210, 330): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); rod(k, (c * .17, s * .17, 0), (c * .085, s * .085, .31), .014, "leg", 10, .019)
    k.solid((.27, .27, .34), (0, 0, .17))


def bench_log_split(k, L=1.7):
    """Half a trunk, flat side up, on four splayed pole legs."""
    n = (12, 7, 4)[k.d]; r = .20
    def f(u, v): a = math.pi * (1 + v); w = 1 + .03 * math.sin(u * 9 + v * 5); return ((u - .5) * L, math.cos(a) * r * w, .45 + math.sin(a) * r * .72 * w)
    k.sheet(f, 8, n, "bark", .008); k.box((L - .01, r * 1.96, .024), (0, 0, .447), (0, 0, 0), "cut", .006)
    for s in (-1, 1):
        h = [(math.cos(math.pi * (1 + i / 10)) * r * .985, math.sin(math.pi * (1 + i / 10)) * r * .71) for i in range(11)]; k.prism(h, .012, (s * (L / 2 - .004), 0, .45), (0, 0, 90), "cut", 0)
        for t in (-1, 1): log(k, (s * L * .37, t * .20, 0), (s * L * .32, t * .08, .36), .036, r2=.042)
    k.solid((L, .40, .16), (0, 0, .38)); k.solid((L * .74, .34, .30), (0, 0, .15))


def bench_log_whole(k, L=1.8):
    """A trunk by the fire, worn flat on top, chocked with two short pieces."""
    a = Vector((-L / 2, 0, .24)); q = .21
    def f(u, v): g = 2 * math.pi * v; w = q * (1 - .06 * u) * (1 + .03 * math.sin(3 * g + 1) + .02 * math.sin(u * 14 + g)); return (-L / 2 + u * L, math.cos(g) * w, .24 + min(math.sin(g) * w, .17))
    k.sheet(f, 12, 20, "bark", .008)
    for s in (-1, 1):
        w = q * (1 if s < 0 else .94) * .985; k.prism([(math.cos(2 * math.pi * i / 20) * w, min(math.sin(2 * math.pi * i / 20) * w, .165)) for i in range(20)], .012, (s * (L / 2 - .004), 0, .24), (0, 0, 90), "cut", 0)
        log(k, (s * L * .3, -.24, .05), (s * L * .3 + .02, .24, .05), .052)
    for x, g in ((-.35, 1.1), (.42, 2.3)): rod(k, (x, math.cos(g) * .17, .24 + math.sin(g) * .17), (x + .04, math.cos(g) * .27, .24 + math.sin(g) * .25), .024, "bark", 7, .016)
    k.solid((L, .38, .40), (0, 0, .21))


def bench_plank_rustic(k, L=1.5):
    """Thick plank bench with board ends and a wedged stretcher."""
    P = "wood"
    for s in (-1, 1): k.box((L, .165, .042), (0, s * .087, .45), (0, 0, 0), P, .008)
    for s in (-1, 1): k.prism([(-.17, 0), (-.05, 0), (0, .07), (.05, 0), (.17, 0), (.13, .43), (-.13, .43)], .042, (s * L * .36, 0, 0), (0, 0, 90), P, .006, "y")
    k.box((L * .72 + .18, .026, .09), (0, 0, .22), (0, 0, 0), P, .005)
    if k.d < 2:
        for s in (-1, 1): k.prism([(-.05, -.012), (.05, -.006), (.05, .01), (-.05, .012)], .018, (s * (L * .36 + .034), 0, .22), (0, 90, 0), "peg", .002)
    k.solid((L, .34, .05), (0, 0, .445)); k.solid((L * .78, .30, .42), (0, 0, .21))


# ---------------------------------------------------------------- tables
def table_plank_trestle(k, L=1.8, W=.82):
    """Plank table on two X trestles."""
    P = "top"; F = "frame"; n = 5
    for i in range(n): w = W / n; k.box((L + (.012 if i % 2 else -.01), w - .005, .042), (0, (i - 2) * w, .739 + (.0015 if i % 2 else 0)), (0, 0, 0), P, .006)
    for s in (-1, 1):
        x = s * L * .34; bar(k, (x - .024 * s, -.36, 0), (x - .024 * s, .27, .70), .046, .085, F, up=(1, 0, 0)); bar(k, (x + .024 * s, .36, 0), (x + .024 * s, -.27, .70), .046, .085, F, up=(1, 0, 0)); k.box((.06, W * .92, .045), (x, 0, .697), (0, 0, 0), F, .005)
        if k.d == 0: rod(k, (x - .06, 0, .40), (x + .06, 0, .40), .011, "bolt", 6)
    k.box((L * .68, .05, .08), (0, 0, .40), (0, 0, 0), F, .005)
    k.solid((L, W, .05), (0, 0, .738)); k.solid((.12, W * .85, .70), (L * .34, 0, .35)); k.solid((.12, W * .85, .70), (-L * .34, 0, .35))


def table_cabin(k, L=1.15, W=.75):
    """Four square legs, aprons, a drawer and a top worn at the front edge."""
    P = "top"; F = "frame"; n = 5
    for i in range(n): k.box((L, W / n - .003, .032), (0, (i - 2) * W / n, .744), (0, 0, 0), P, .005)
    for s in (-1, 1):
        for t in (-1, 1): k.prism([(-.034, 0), (.034, 0), (.04, .73), (-.04, .73)], .072, (s * (L / 2 - .085), t * (W / 2 - .085), 0), (0, 0, 0), F, .005, "y")
        k.box((.024, W - .20, .11), (s * (L / 2 - .075), 0, .672), (0, 0, 0), F)
    for t in (-1, 1): k.box((L - .20, .024, .11), (0, t * (W / 2 - .075), .672), (0, 0, 0), F)
    k.box((.40, .018, .082), (0, -W / 2 + .058, .672), (0, 0, 0), P, .004); k.lathe([(.009, 0), (.008, .012), (.016, .02), (.014, .03), (0, .032)], (0, -W / 2 + .05, .672), "bolt", 12, (90, 0, 0))
    k.solid((L, W, .035), (0, 0, .743)); k.solid((L - .1, W - .1, .12), (0, 0, .67))
    for s in (-1, 1):
        for t in (-1, 1): k.solid((.08, .08, .62), (s * (L / 2 - .085), t * (W / 2 - .085), .31))


def table_slab(k):
    """Slice of a big trunk, bark left on, on three pole legs."""
    n = (40, 22, 12)[k.d]; R = lambda a: .43 * (1 + .05 * math.sin(3 * a + .6) + .03 * math.sin(7 * a) + .012 * math.sin(19 * a)); o = [(math.cos(2 * math.pi * i / n) * R(2 * math.pi * i / n), math.sin(2 * math.pi * i / n) * R(2 * math.pi * i / n)) for i in range(n)]
    k.prism(o, .07, (0, 0, .465), (90, 0, 0), "cut", .006); k.sheet(lambda u, v: (math.cos(2 * math.pi * u) * R(2 * math.pi * u) * 1.012, -math.sin(2 * math.pi * u) * R(2 * math.pi * u) * 1.012, .432 + v * .062), n, 2, "bark", .014)
    for a in (80, 200, 320): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); log(k, (c * .33, s * .33, 0), (c * .22, s * .22, .44), .036, r2=.044)
    k.solid((.78, .78, .08), (0, 0, .462)); k.solid((.5, .5, .42), (0, 0, .21))


def table_cable_drum(k):
    """Empty cable drum set on its side: every site has one."""
    for z in (.03, .67): k.lathe([(.46, z - .028), (.475, z - .02), (.475, z + .02), (.46, z + .028)], (0, 0, 0), "wood", (30, 16, 10)[k.d])
    for i in range((14, 10, 7)[k.d]): a = 360 * i / (14, 10, 7)[k.d]; k.box((.60, .016, .105 * 14 / (14, 10, 7)[k.d]), (math.cos(math.radians(a)) * .235, math.sin(math.radians(a)) * .235, .35), (90, 90, a - 90 + 90), "wood", .003)
    if k.d < 2:
        for i in range(4): a = math.radians(45 + 90 * i); rod(k, (math.cos(a) * .30, math.sin(a) * .30, .69), (math.cos(a) * .30, math.sin(a) * .30, .708), .017, "bolt", 6)
        k.lathe([(.06, .697), (.06, .702), (.035, .702), (.035, .69), (0, .69)], (0, 0, 0), "bolt", 16)
    k.solid((.86, .86, .06), (0, 0, .67)); k.solid((.84, .84, .06), (0, 0, .03)); k.solid((.46, .46, .60), (0, 0, .35))


W3 = {"pine": {"bark": "wood_honey", "cut": "wood_pale", "seat": "wood_teak"}, "bark": {"bark": "wood_bark", "cut": "wood_teak", "seat": "wood_pale"}, "grey": {"bark": "wood_grey", "cut": "wood_pale", "seat": "wood_teak"}, "dark": {"bark": "wood_dark", "cut": "wood_teak", "seat": "wood_grey"}}
L3 = {"bark": {"bark": "wood_bark", "cut": "wood_pale"}, "pine": {"bark": "wood_honey", "cut": "wood_pale"}, "grey": {"bark": "wood_grey", "cut": "wood_pale"}, "dark": {"bark": "wood_dark", "cut": "wood_teak"}}
make("chair_log", chair_log, W3)
make("chair_ladderback", chair_ladderback, {"honey": {"frame": "wood_honey", "seat": "weave_natural"}, "dark": {"frame": "wood_dark", "seat": "weave_natural"}, "green": {"frame": "paint_green", "seat": "weave_natural"}, "red": {"frame": "paint_red", "seat": "weave_brown"}, "white": {"frame": "paint_white", "seat": "weave_natural"}})
make("stool_stump", stool_stump, L3)
make("stool_milking", stool_milking, {"teak": {"seat": "wood_teak", "leg": "wood_dark"}, "red": {"seat": "paint_red", "leg": "wood_grey"}, "grey": {"seat": "wood_grey", "leg": "wood_dark"}})
make("bench_log_split", bench_log_split, L3); make("bench_log_whole", bench_log_whole, L3)
make("bench_plank_rustic", bench_plank_rustic, {"teak": {"wood": "wood_teak", "peg": "wood_dark"}, "grey": {"wood": "wood_grey", "peg": "wood_dark"}, "green": {"wood": "paint_green", "peg": "wood_teak"}, "barn": {"wood": "wood_barn", "peg": "wood_dark"}})
T3 = {"teak": {"top": "wood_teak", "frame": "wood_dark", "bolt": "metal_iron"}, "pale": {"top": "wood_pale", "frame": "wood_honey", "bolt": "metal_iron"}, "grey": {"top": "wood_grey", "frame": "wood_dark", "bolt": "metal_rust"}, "blue": {"top": "wood_pale", "frame": "paint_sky", "bolt": "metal_iron"}, "green": {"top": "wood_teak", "frame": "paint_green", "bolt": "metal_iron"}}
make("table_plank_trestle", table_plank_trestle, T3); make("table_cabin", table_cabin, T3); make("table_slab", table_slab, L3)
make("table_cable_drum", table_cable_drum, {"grey": {"wood": "wood_grey", "bolt": "metal_rust"}, "pale": {"wood": "wood_pale", "bolt": "metal_iron"}})


# ================================================================ beds
def bedding(k, w, l, z, quilt_mat="quilt", head=.95, turn_down=.18, mat_h=.13, seed=1):
    """Mattress, pillow and blanket; head end at +y. z is the top of the base."""
    k.cushion((w, l, mat_h), (0, 0, z + mat_h / 2), (0, 0, 0), "sheetc", .5)
    top = z + mat_h * .92; n = 2 if w > 1.2 else 1
    for i in range(n): k.cushion((min(.62, w * .72), .38, .13), ((i - (n - 1) / 2) * w / n, l / 2 - .24, top + .055), (6, 0, 4 if i == 0 else -3), "sheetc", .45)
    quilt(k, w, l * .74, top + .004, l / 2 - .42, quilt_mat, drop=.13, th=.028, seed=seed, fold=turn_down)


def bed_log_frame(k, w):
    L = 2.04; x = w / 2 + .05
    for s in (-1, 1):
        log(k, (s * x, L / 2 + .03, 0), (s * x, L / 2 + .03, 1.06), .062, r2=.056); log(k, (s * x, -L / 2 - .03, 0), (s * x, -L / 2 - .03, .66), .062, r2=.057); log(k, (s * x, -L / 2, .30), (s * x, L / 2, .30), .052)
    for y, z in ((L / 2 + .03, .92), (L / 2 + .03, .46), (-L / 2 - .03, .54), (-L / 2 - .03, .26)): log(k, (-x, y, z), (x, y, z), .046)
    n = int(w / .16)
    for i in range(n):
        q = -w / 2 + (i + .5) * w / n; log(k, (q, L / 2 + .03, .47), (q, L / 2 + .03, .91), .021)
        if i % 2 == 0 or w < 1.2: log(k, (q, -L / 2 - .03, .27), (q, -L / 2 - .03, .53), .021)
    if k.d < 2:
        for i in range(6): k.box((w, .10, .022), (0, -.85 + i * .34, .335), (0, 0, 0), "cut")
    bedding(k, w, 1.94, .345, mat_h=.17); k.solid((w + .1, 2.1, .52), (0, 0, .26)); k.solid((w + .2, .11, 1.0), (0, L / 2 + .03, .5)); k.solid((w + .2, .11, .62), (0, -L / 2 - .03, .31))


def bed_log_single(k):
    """Single bed of peeled logs, head at +y."""
    bed_log_frame(k, .92)


def bed_log_double(k):
    bed_log_frame(k, 1.42)


def bed_bunk(k):
    """Two-storey bunk in sawn timber with a ladder on the front side (-x end free), head at +y. 1.75 m high."""
    P = "cut"; W, L = .90, 1.98; x, y = W / 2 + .035, L / 2 + .035
    for s in (-1, 1):
        for t in (-1, 1): lite(k, (.07, .07, 1.75), (s * x, t * y, .875), (0, 0, 0), P, .006)
        for z in (.36, 1.24): lite(k, (.032, L, .14), (s * x, 0, z), (0, 0, 0), P)
        for z in (1.46, 1.62): lite(k, (.026, L if s > 0 else L * .62, .075), (s * x, 0 if s > 0 else L * .19, z), (0, 0, 0), P)
    for t in (-1, 1):
        for z in (.36, .62, .80, 1.24, 1.46, 1.64): lite(k, (W, .026, .10), (0, t * y, z), (0, 0, 0), P, .003 if z > 1.6 else 0)
    for z in (.36, 1.24):
        if k.d < 2:
            for i in range(9): lite(k, (W - .02, .075, .018), (0, -.88 + i * .22, z + .01), (0, 0, 0), P, 0)
    for q in (-.92, -.52): lite(k, (.035, .055, 1.45), (-x - .035, q, .725), (0, 0, 0), P)
    for i in range(5): rod(k, (-x - .035, -.92, .22 + i * .27), (-x - .035, -.52, .22 + i * .27), .017, P, 8)
    bedding(k, W - .04, L - .05, .385, "quilt", seed=2); bedding(k, W - .04, L - .05, 1.265, "quilt", seed=5)
    k.solid((1.0, 2.1, .50), (0, 0, .27)); k.solid((1.0, 2.1, .24), (0, 0, 1.29)); k.solid((.05, .46, 1.45), (-x - .035, -.72, .725))
    for t in (-1, 1): k.solid((1.0, .08, 1.75), (0, t * y, .875))


def bed_plank(k):
    """Plank bunk on short log posts with a straw tick and a rough blanket, head at +y."""
    W, L = .82, 1.95
    for s in (-1, 1):
        for t in (-1, 1): log(k, (s * .34, t * .84, 0), (s * .34, t * .84, .34), .055)
        bar(k, (s * .34, -L / 2, .365), (s * .34, L / 2, .365), .05, .06, "cut")
    for i in range(5): k.box((.158, L + (.03 if i % 2 else -.02), .026), (-.33 + i * .165, 0, .408), (0, 0, 0), "cut", .004)
    k.box((W, .03, .26), (0, L / 2 + .01, .50), (0, 0, 0), "cut"); bedding(k, W - .06, L - .08, .42, seed=8, mat_h=.10, turn_down=0)
    k.solid((W, L, .54), (0, 0, .27))


def bed_camp(k):
    """Folding canvas cot on X legs, pillow and a blanket, head at +y."""
    L, W, H = 1.92, .70, .43
    for s in (-1, 1): k.tube([(s * W / 2, -L / 2, H), (s * W / 2, L / 2, H)], .015, "frame"); [k.lathe([(.017, 0), (.019, .01), (.017, .03)], (s * W / 2, t * (L / 2 + .012) - .015, H), "frame", 10, (90, 0, 0)) for t in (-1, 1) if k.d == 0]
    for y in (-.72, 0, .72):
        for s in (-1, 1): k.tube([(s * W / 2, y + .015 * s, H), (-s * W * .42, y + .015 * s, .012)], .012, "frame"); k.box((.05, .035, .022), (-s * W * .43, y + .015 * s, .011), (0, 0, 0), "frame", .004)
        rod(k, (0, y - .035, H / 2 + .02), (0, y + .035, H / 2 + .02), .009, "frame", 8)
    k.sheet(lambda u, v: ((u - .5) * W * 1.02, (v - .5) * (L - .04), H + .008 - .055 * math.sin(math.pi * u) * math.sin(math.pi * v) ** .3), 12, 10, "sling", .006)
    k.cushion((.46, .30, .11), (0, L / 2 - .22, H + .02), (4, 0, 3), "sheetc", .45); quilt(k, W - .05, 1.2, H + .0, .52, "quilt", drop=.08, th=.024, seed=4)
    k.solid((W, L, .10), (0, 0, H - .02)); k.solid((W * .8, L * .8, H - .06), (0, 0, H / 2 - .03))


# ================================================================ sleeping bags, packs
def bedroll(k):
    """Rolled mat with a bag inside, two straps. Lies along x."""
    L = .58; r = .105; n = (64, 36, 20)[k.d]
    k.sheet(lambda u, v: ((v - .5) * L, math.cos(u * 6.6 * math.pi) * (r * (.28 + .72 * u)) + 0, r + math.sin(u * 6.6 * math.pi) * (r * (.28 + .72 * u))), n, 2, "outer", .014, sharp=70)
    for s in (-1, 1): k.lathe([(r + .009, -.014), (r + .013, -.012), (r + .013, .012), (r + .009, .014)], (s * .17, 0, r), "strap", (24, 14, 8)[k.d], (0, 90, 0)); k.box((.034, .008, .03), (s * .17, -r - .014, r), (0, 0, 0), "buckle", .002)
    k.solid((L, .2, .2), (0, 0, .1))


def sleeping_bag(k):
    """Mummy bag laid out, hood at +y, zip half open."""
    L = 2.02; wd = lambda t: .40 * (.62 + .38 * min(1, t * 2.2)) * (1 if t < .80 else 1 - .42 * ((t - .80) / .20) ** 2)
    def f(a, t):
        g = 2 * math.pi * a; w = wd(t) * (min(1, math.sin(math.pi * min(max(t, 0), 1)) * 6) ** .5 if 0 < t < 1 else 0); q = .012 * abs(math.sin(t * 24)); s = math.sin(g); return (math.copysign(abs(math.cos(g)) ** .7, math.cos(g)) * w, (t - .5) * L, max(.004, .058 + s * (.062 - q) * (1 if t < .82 else .7)))
    blob(k, f, 22, 40, "outer")
    k.sheet(lambda u, v: ((u - .5) * .44 * (1 - .25 * v), .60 + v * .30, .122 - .035 * v + .008 * math.sin(math.pi * u)), 8, 5, "lining", .016, sharp=80)
    k.cushion((.36, .24, .10), (0, .79, .135), (0, 0, 2), "lining", .45); k.sheet(lambda u, v: (.12 + u * .26 + .02 * math.sin(v * 5), .25 + v * .36, .126 + .035 * math.sin(math.pi * u) * v), 6, 6, "lining", .014, sharp=80)
    k.solid((.76, 1.95, .1), (0, 0, .05))


def rucksack(k):
    """Framed walking pack standing against nothing: lid, two side pockets, mat on top."""
    def body(a, t):
        g = 2 * math.pi * a; e = min(1, math.sin(math.pi * t) ** .35) if 0 < t < 1 else 0; c, s = math.cos(g), math.sin(g); return (math.copysign(abs(c) ** .55, c) * .165 * e, math.copysign(abs(s) ** .6, s) * .115 * e + (.01 if s < 0 else 0) * math.sin(t * 9), .02 + t * .54)
    blob(k, body, 24, 16, "outer")
    k.sheet(lambda u, v: ((u - .5) * .33, -.135 + v * .24, .555 + .03 * math.sin(math.pi * v) - .055 * (1 - v) ** 3), 8, 6, "trim", .018, sharp=80)
    for s in (-1, 1):
        k.cushion((.08, .15, .24), (s * .19, -.01, .19), (0, 0, 0), "outer", .4); k.sheet(lambda u, v, s=s: (s * .075 + (u - .5) * .048, .125 + .035 * math.sin(math.pi * v), .16 + v * .33), 2, 8, "strap", .012); k.box((.018, .008, .20), (s * .075, -.128, .45), (4, 0, 0), "strap", .002); k.box((.028, .012, .02), (s * .075, -.136, .39), (0, 0, 0), "buckle", .002)
    k.cushion((.22, .07, .17), (0, -.135, .20), (0, 0, 0), "outer", .4); k.tube([(-.03, .1, .56), (-.02, .11, .60), (.02, .11, .60), (.03, .1, .56)], .007, "strap")
    r = .058; k.lathe([(0, -.23), (r * .8, -.23), (r, -.22), (r, .22), (r * .8, .23), (0, .23)], (0, .0, .635), "trim", (18, 10, 6)[k.d], (0, 90, 0))
    for s in (-1, 1): k.lathe([(r + .001, -.011), (r + .005, -.01), (r + .005, .01), (r + .001, .011)], (s * .1, 0, .635), "strap", (18, 10, 6)[k.d], (0, 90, 0))
    k.solid((.40, .26, .66), (0, 0, .33))


def rucksack_canvas(k):
    """Old canvas pack slumped on the ground: drawn neck, leather straps, a mug tied on."""
    def body(a, t):
        g = 2 * math.pi * a; r = (min(1, t * 7) ** .5) * (1 - .42 * max(0, t - .45) / .55 - .45 * max(0, t - .86) / .14) if 0 < t < 1 else 0; c, s = math.cos(g), math.sin(g); w = 1 + .05 * math.sin(5 * g) * t + .02 * math.sin(11 * g) * t; return (math.copysign(abs(c) ** .8, c) * .20 * r * w + .03 * t * t, math.copysign(abs(s) ** .8, s) * .15 * r * w, t * .43)
    blob(k, body, 26, 16, "outer")
    k.sheet(lambda u, v: ((u - .5) * (.25 - .05 * v) + .02, .06 - v * .23, .435 + .012 * math.sin(math.pi * v) - .16 * v * v), 8, 8, "outer", .010, sharp=80)
    for s in (-1, 1): k.sheet(lambda u, v, s=s: (s * .06 + .02 + (u - .5) * .026, -.13 - .045 * v + .004, .33 - v * .20), 1, 6, "strap", .006); k.box((.034, .008, .026), (s * .06 + .02, -.168, .20), (0, 0, 0), "buckle", .002)
    k.cushion((.19, .06, .14), (0, -.155, .12), (0, 0, 0), "outer", .4); k.tube([(.05, .12, .36), (.12, .20, .24), (.13, .22, .10), (.08, .17, .04)], .012, "strap", flat=.4)
    k.solid((.40, .34, .42), (0, 0, .21))


# ================================================================ tents (open side -y, floor at z 0)
def guy(k, a, g, rope="rope", peg="pole"):
    k.tube([a, g], .004, rope, sides=(5, 3, 3)[k.d]); d = (Vector(g) - Vector(a)); d.z = 0; d = d.normalized(); bar(k, Vector(g) - d * .03 + Vector((0, 0, -.06)), Vector(g) + d * .03 + Vector((0, 0, .09)), .018, .018, peg, .003)


def tent_ridge(k):
    """Two-man canvas ridge tent, 2.1 x 2.6 m, 1.45 high, flaps tied back, groundsheet and guys."""
    L, HX, HZ = 2.6, 1.05, 1.45
    def side(s): return lambda u, v: (s * HX * v * (1 - .05 * math.sin(math.pi * v)), (u - .5) * L, HZ * (1 - v) - .06 * math.sin(math.pi * u) * (1 - v * .7) - .05 * math.sin(math.pi * v) + .012 * math.sin(u * 26) * v)
    for s in (-1, 1): k.sheet(side(s), 14, 8, "cloth", .008)
    k.sheet(lambda u, v: ((u - .5) * 2 * HX * (1 - v) * .985, L / 2 - .01 - .03 * math.sin(math.pi * u) * math.sin(math.pi * v), HZ * v * .985), 10, 6, "cloth", .008)            # back wall
    for s in (-1, 1): k.sheet(lambda u, v, s=s: (s * ((1 - v) * HX * (.52 + .46 * u) + v * .012), -L / 2 + .01 - .05 * (1 - u) * math.sin(math.pi * min(1, v + .12)) - .02 * math.sin(u * 11), HZ * v * .985), 7, 8, "cloth", .008)   # flaps, tied back
    for e in (-1, 1): rod(k, (0, e * (L / 2 + .02), -.05), (0, e * (L / 2 + .02), HZ + .07), .019, "pole", 10); guy(k, (0, e * L / 2, HZ + .02), (0, e * (L / 2 + 1.05), .02))
    rod(k, (0, -L / 2 - .02, HZ - .02), (0, L / 2 + .02, HZ - .02), .016, "pole", 8)
    if k.d < 2:
        for s in (-1, 1):
            for y in (-L * .46, 0, L * .46): guy(k, (s * HX * .74, y, HZ * .235), (s * (HX + .50), y * 1.06, .02))
    k.box((HX * 1.94, L - .05, .012), (0, 0, .008), (0, 0, 0), "floor", 0)
    for s in (-1, 1): k.solid((.04, L, 1.72), (s * HX * .5, 0, HZ * .5), (0, s * -36, 0))
    k.solid((1.3, .04, 1.0), (0, L / 2, .5))


def tent_dome(k):
    """Dome tent for three, 2.3 x 2.2 m, 1.35 high: crossed poles, fly with a porch, open door."""
    R, H = 1.15, 1.32; n = (36, 20, 12)[k.d]; m = (10, 6, 4)[k.d]
    def P(a, t, k2=1.0):                                                                 # a turn, t 0 rim .. 1 top; square-ish plan
        sq = 1 / max(abs(math.cos(a)), abs(math.sin(a))); r = R * (sq * .55 + .45 * 1.12) * math.cos(t * math.pi / 2) ** .8; arch = .05 * math.cos(4 * a + math.pi) * math.sin(math.pi * t); return (math.cos(a) * r * k2 * (1 - arch), math.sin(a) * r * k2 * (1 - arch), H * k2 * math.sin(t * math.pi / 2) ** .92)
    door = lambda a, t: False
    A0 = -math.pi / 2 + .46; A1 = A0 + 2 * math.pi - .92
    k.sheet(lambda u, v: P(A0 + (A1 - A0) * u, v * .985), n, m, "cloth", .008)                                                   # body round to both door posts
    k.sheet(lambda u, v: P(-math.pi / 2 - .46 + .92 * u, .62 + .365 * v), 8, 4, "cloth", .008)                                    # panel above the door
    k.sheet(lambda u, v: tuple(c + d for c, d in zip(P(-math.pi / 2 + .40 - .13 * u + .02 * math.sin(v * 12), v * .60), (0, -.02 - .05 * math.sin(math.pi * u), 0))), 5, 6, "cloth", .02)      # rolled door
    for q in (math.pi / 4, 3 * math.pi / 4):                                                                                       # poles in their sleeves
        k.tube([tuple(c for c in P(q if i < 10 else q + math.pi, 1 - abs(i - 10) / 10 if i != 10 else .999, 1.012)) for i in range(21)], .013, "pole", sides=(8, 5, 3)[k.d])
    k.sheet(lambda u, v: ((u - .5) * 1.55 * (1 - .18 * (1 - v)), -.42 - v * 1.05, 1.28 - .30 * v - .10 * v * v - .20 * (2 * u - 1) ** 2 * (.5 + v)), 12, 6, "fly", .008)                 # porch fly
    k.sheet(lambda u, v: tuple(c * 1.02 for c in P(2 * math.pi * u, .60 + .395 * v)), n, 4, "fly", .008)
    for s in (-1, 1): rod(k, (s * .66, -1.43, 0), (s * .66, -1.43, .87), .010, "pole", 6); guy(k, (s * .66, -1.43, .85), (s * .95, -2.0, .02), "pole")
    if k.d < 2:
        for a in (45, 135, 225, 315): q = math.radians(a); e = P(q, 0, 1.0); rod(k, (e[0] * 1.02, e[1] * 1.02, -.08), (e[0] * 1.05, e[1] * 1.05, .03), .008, "pole", 6)
    k.box((R * 1.9, R * 1.9, .012), (0, 0, .008), (0, 0, 0), "floor", 0)
    for a in (0, 90, 180): q = math.radians(a); k.solid((1.7, .05, 1.05), (math.cos(q) * .98, math.sin(q) * .98, .5), (0, 0, a + 90))
    k.solid((1.2, 1.2, .1), (0, 0, 1.3))


def tent_wall(k):
    """Canvas wall tent on a pole frame, 3.0 x 3.6 m, walls 1.35, ridge 2.35, door flaps tied back. Tall enough to walk in."""
    W, L, E, H = 1.5, 3.6, 1.35, 2.35
    for s in (-1, 1):
        k.sheet(lambda u, v, s=s: (s * (W + .16) * v, (u - .5) * (L + .10), H - (H - E + .12) * v - .05 * math.sin(math.pi * v) * (1 + .4 * math.sin(u * 15)) + .035), 14, 8, "cloth", .009)
        k.sheet(lambda u, v, s=s: (s * (W + .015 * math.sin(u * 22) * (1 - v)), (u - .5) * L, E * v), 14, 4, "cloth", .009)
        for t in (-1, 0, 1): y = t * (L / 2 - .04); log(k, (s * (W - .05), y, 0), (s * (W - .05), y, E + .02), .032, "pole", "cut")
        log(k, (s * (W - .05), -L / 2, E), (s * (W - .05), L / 2, E), .03, "pole", "cut")
        if k.d < 2:
            for t in (-1, 0, 1): guy(k, (s * (W + .14), t * L * .46, E - .09), (s * (W + 1.05), t * L * .48, .02))
    k.sheet(lambda u, v: ((u - .5) * 2 * W, L / 2, 0 + (E + (H - E) * (1 - abs(2 * u - 1))) * v), 12, 6, "cloth", .009)
    for s in (-1, 1): k.sheet(lambda u, v, s=s: (s * (W - (W - .50) * u * (1 if v < .8 else 1)) , -L / 2 - .05 * u * math.sin(math.pi * v) - .012 * math.sin(u * 19), (E + (H - E) * (1 - (W - (W - .50) * u) / W)) * v), 7, 8, "cloth", .009)
    k.sheet(lambda u, v: ((u - .5) * 1.0, -L / 2 - .004, 1.92 + (E + (H - E) * (1 - abs(2 * u - 1) * .5 / W) - 1.92) * v), 8, 2, "cloth", .009)
    for s in (-1, 1): k.sheet(lambda u, v, s=s: (s * (.54 + .05 * math.cos(u * 6.28)), -L / 2 - .07 + .05 * math.sin(u * 6.28), .06 + v * 1.80), 8, 6, "cloth", .012); k.box((.13, .13, .02), (s * .54, -L / 2 - .07, 1.0), (0, 0, 0), "rope", .003)
    log(k, (0, -L / 2 - .22, H + .01), (0, L / 2 + .14, H + .01), .036, "pole", "cut")
    log(k, (0, L / 2 - .10, 0), (0, L / 2 - .10, H - .02), .036, "pole", "cut")
    for s in (-1, 1): log(k, (s * .95, -L / 2 + .06, 0), (0, -L / 2 + .06, H + .02), .034, "pole", "cut")
    for s in (-1, 1): k.solid((.06, L, E), (s * W, 0, E / 2)); k.solid((.95, .06, 1.7), (s * (W - .46), -L / 2, .85))
    k.solid((2 * W, .06, 1.9), (0, L / 2, .95))


# ================================================================ camp furniture and kitchen
def chair_camp(k):
    """Folding camp chair: crossed tubes, sling seat, cup pocket."""
    T = "tube"; r = .0095
    for s in (-1, 1):
        k.tube([(s * .30, -.24, .015), (-s * .245, -.225, .44)], r, T); k.tube([(s * .30, .24, .015), (-s * .245, .20, .44)], r, T); k.tube([(s * .30, -.24, .015), (s * .27, .20, .44)], r, T); k.tube([(-s * .30, .24, .015), (-s * .27, -.225, .44)], r, T)
        k.tube([(s * .30, .235, .02), (s * .285, .235, .44), (s * .28, .33, .89)], r * 1.1, T); k.tube([(s * .30, -.24, .02), (s * .29, -.235, .63)], r, T)
        for t in (-1, 1): k.lathe([(.024, 0), (.022, .014), (.012, .03)], (s * .30, t * .24, 0), T, 10)
        k.sheet(lambda u, v, s=s: (s * .285 + (u - .5) * .075, -.25 + v * .535, .635 - .025 * math.sin(math.pi * v) + (.0 if v < .9 else .01)), 3, 6, "cloth", .007)
    k.sheet(lambda u, v: ((u - .5) * .53, -.245 + v * .46, .445 - .055 * math.sin(math.pi * u) - .03 * v), 10, 8, "cloth", .006)
    k.sheet(lambda u, v: ((u - .5) * .56, .205 + v * .125 + .035 * math.sin(math.pi * u), .44 + v * .46), 10, 8, "cloth", .006); k.sheet(lambda u, v: ((u - .5) * .565, .315 + .035 * math.sin(math.pi * u) - .002 + v * .018, .83 + v * .072), 8, 2, "trim", .012)
    k.solid((.58, .50, .45), (0, 0, .225)); k.solid((.56, .06, .46), (0, .28, .67))


def stool_camp(k):
    """Three-legged folding stool with a leather or canvas seat."""
    for a in (90, 210, 330):
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); rod(k, (c * .21, s * .21, 0), (-c * .15, -s * .15, .43), .013, "wood", 10)
    rod(k, (-.02, 0, .235), (.02, .015, .25), .018, "buckle", 8); t = [Vector((-math.cos(math.radians(a)) * .165, -math.sin(math.radians(a)) * .165, .435)) for a in (90, 210, 330)]
    def f(u, v): p = t[0].lerp(t[1], u); q = p.lerp(t[2], v * .999); e = min(u, 1 - u, 1) * (1 - v) * v; return (q.x, q.y, q.z - .32 * e)
    k.sheet(f, 8, 8, "cloth", .008); k.solid((.3, .3, .42), (0, 0, .21))


def table_camp(k):
    """Folding table: slatted top on crossed legs."""
    for i in range(8): k.box((.86, .062, .014), (0, -.227 + i * .065, .68), (0, 0, 0), "top", .004)
    for s in (-1, 1): k.tube([(s * .34, -.24, .665), (s * .34, .24, .665)], .009, "tube"); k.tube([(s * .34, -.26, .01), (s * .36, .22, .66)], .010, "tube"); k.tube([(s * .37, .26, .01), (s * .355, -.22, .66)], .010, "tube")
    for y in (-.26, .26): k.tube([(-.355, y, .012), (.355, y, .012)], .009, "tube")
    k.solid((.86, .52, .03), (0, 0, .675)); k.solid((.76, .5, .6), (0, 0, .33))


def camp_cooler(k):
    """Hard cool box: lid, bail handles, drain plug, latches."""
    k.prism([(-.29, 0), (.29, 0), (.31, .30), (-.31, .30)], .34, (0, 0, .015), (0, 0, 0), "body", .018); k.box((.64, .37, .075), (0, 0, .355), (0, 0, 0), "lid", .022); k.box((.50, .24, .012), (0, 0, .395), (0, 0, 0), "lid", .005)
    for s in (-1, 1):
        k.tube([(s * .305, -.10, .24), (s * .345, -.10, .20), (s * .345, .10, .20), (s * .305, .10, .24)], .010, "metal"); k.box((.07, .012, .075), (s * .17, -.188, .325), (0, 0, 0), "metal", .003); k.box((.5, .03, .016), (0, s * .12, .008), (0, 0, 0), "metal", .003)
    k.box((.40, .006, .15), (0, -.173, .16), (0, 0, 0), "lid", .003); rod(k, (.24, -.170, .05), (.24, -.19, .05), .016, "metal", 12); k.solid((.64, .37, .40), (0, 0, .2))


def camp_cooler_steel(k):
    """Older picnic chest in painted steel with a single bail."""
    k.box((.50, .32, .30), (0, 0, .165), (0, 0, 0), "body", .022); k.box((.515, .335, .055), (0, 0, .335), (0, 0, 0), "metal", .018); k.tube([(-.262, 0, .27), (-.262, 0, .42), (-.24, 0, .445), (.24, 0, .445), (.262, 0, .42), (.262, 0, .27)], .007, "metal"); rod(k, (-.09, 0, .447), (.09, 0, .447), .014, "lid", 12)
    k.box((.03, .014, .07), (0, -.170, .315), (0, 0, 0), "metal", .003); k.box((.44, .323, .012), (0, 0, .23), (0, 0, 0), "lid", .001)
    for s in (-1, 1): k.box((.02, .30, .015), (s * .2, 0, .0075), (0, 0, 0), "metal", .002)
    k.solid((.52, .34, .36), (0, 0, .18))


def pot(k, c, r, h, body="body", rim="rim", lid=True, bail=True, up=False):
    x, y, z = c; k.lathe([(r * .80, 0), (r * .95, h * .08), (r, h * .3), (r, h * .97), (r + .006, h), (r - .002, h + .003), (r - .006, h * .95), (r - .008, h * .55), (0, h * .55)], c, body, (26, 14, 8)[k.d])
    k.lathe([(r + .002, h - .004), (r + .008, h - .001), (r + .008, h + .003), (r + .001, h + .006)], c, rim, (26, 14, 8)[k.d])
    if lid: k.lathe([(r + .003, h + .003), (r * .8, h + .020), (r * .3, h + .034), (0, h + .036)], c, body, (26, 14, 8)[k.d]); k.lathe([(.007, h + .034), (.007, h + .048), (.017, h + .054), (.015, h + .066), (0, h + .069)], c, rim, 12)
    if bail:
        for s in (-1, 1): k.box((.012, .03, .03), (x + s * (r + .004), y, z + h * .82), (0, 0, 0), rim, .003)
        q = [(x + math.cos(math.pi * i / 10) * (r + .008), y + (0 if up else math.sin(math.pi * i / 10) * r * 1.03), z + h * .84 + (math.sin(math.pi * i / 10) * r * 1.35 if up else .012 * math.sin(math.pi * i / 10))) for i in range(11)]; k.tube(q, .0035, rim, sides=(6, 4, 3)[k.d])


def pot_stew(k):
    """Enamel stew pot with lid, handle laid down."""
    pot(k, (0, 0, 0), .125, .17); k.solid((.26, .26, .22), (0, 0, .11))


def pot_dutch(k):
    """Cast iron camp oven on three feet, handle up."""
    for a in (90, 210, 330): c, s = math.cos(math.radians(a)) * .10, math.sin(math.radians(a)) * .10; rod(k, (c, s, 0), (c * .95, s * .95, .06), .009, "body", 8, .014)
    pot(k, (0, 0, .045), .145, .115, "body", "rim", True, True, True); k.solid((.3, .3, .2), (0, 0, .1))


def pan_skillet(k):
    k.lathe([(.10, 0), (.112, .006), (.135, .042), (.139, .044), (.133, .041), (.110, .011), (0, .009)], (0, 0, 0), "body", (28, 14, 8)[k.d]); k.sheet(lambda u, v: ((u - .5) * (.026 + .012 * v), -.130 - v * .17, .038 + .022 * v), 3, 8, "rim", .008); k.lathe([(.006, 0), (.010, .001), (.010, .005), (.006, .006)], (0, -.288, .056), "rim", 12); k.solid((.27, .27, .05), (0, 0, .025))


def kettle_camp(k):
    """Enamel coffee pot with spout, hinged lid and wire handle."""
    k.lathe([(.088, 0), (.094, .008), (.090, .05), (.066, .16), (.060, .185), (.063, .19), (.050, .200), (.02, .212), (0, .213)], (0, 0, 0), "body", (26, 14, 8)[k.d]); k.lathe([(.006, .21), (.006, .218), (.014, .224), (.012, .235), (0, .238)], (0, 0, 0), "rim", 12)
    k.tube([(.078, 0, .075), (.105, 0, .11), (.120, 0, .155), (.138, 0, .182)], [.020, .015, .012, .010], "body"); k.tube([(-.060, 0, .178), (-.115, 0, .185), (-.135, 0, .15), (-.125, 0, .085), (-.090, 0, .055)], .0075, "rim", flat=.6); k.tube([(-.06, .0, .18), (-.05, .0, .25), (0, 0, .285), (.05, 0, .25), (.06, 0, .18)], .003, "rim", sides=(6, 4, 3)[k.d]); k.solid((.2, .19, .24), (0, 0, .12))


def mug(k, c, turn, r=.042, h=.08):
    k.lathe([(r * .94, 0), (r, .004), (r, h), (r + .003, h + .002), (r - .003, h + .001), (r - .003, .006), (0, .006)], c, "body", (20, 11, 7)[k.d]); a = math.radians(turn); X = lambda q: (c[0] + math.cos(a) * q, c[1] + math.sin(a) * q)
    k.tube([(*X(r), c[2] + h * .85), (*X(r + .026), c[2] + h * .80), (*X(r + .028), c[2] + h * .42), (*X(r), c[2] + h * .22)], .0045, "body", flat=.6, sides=(8, 5, 3)[k.d]); ring(k, [(r + .001, h - .001), (r + .0035, h + .001), (r, h + .0035), (r - .003, h + .001)], c, "rim", sides=(20, 11, 7)[k.d])


def mugs_enamel(k):
    """Two enamel mugs, one of them on its side."""
    mug(k, (-.06, 0, 0), 200)
    x = Vector((.07, -.02, .046)); k.lathe([(.040, 0), (.042, .004), (.042, .08), (.045, .082), (.039, .081), (.039, .006), (0, .006)], x, "body", (20, 11, 7)[k.d], (0, 90, 35)); k.solid((.24, .1, .08), (0, 0, .04))


def cook_set(k):
    """A meal in progress on a tray board: skillet, pot, kettle, mug, plates and a spoon."""
    k.box((.62, .34, .02), (0, 0, .010), (0, 0, 0), "wood", .004)
    for x in (-.2, .2): k.box((.03, .32, .012), (x, 0, .006), (0, 0, 0), "wood", .002)
    pot(k, (-.17, .04, .02), .10, .13); k.lathe([(.07, 0), (.10, .012), (.104, .013), (.098, .010), (.068, .004), (0, .004)], (.07, -.05, .02), "body", (24, 12, 8)[k.d]); k.lathe([(.07, 0), (.10, .012), (.104, .013), (.098, .010), (.068, .004), (0, .004)], (.073, -.046, .030), "body", (24, 12, 8)[k.d]); mug(k, (.22, .07, .02), 330); mug(k, (.23, -.09, .02), 60); k.tube([(-.02, -.13, .024), (.10, -.11, .026)], .003, "rim", sides=5); k.lathe([(.011, 0), (.014, .003), (0, .003)], (-.035, -.133, .022), "rim", 10); k.solid((.62, .34, .1), (0, 0, .05))


def cook_tripod(k):
    """Three poles over a fire with a chain and a hanging pot, 1.6 m high, feet on a 0.85 m circle."""
    for i in range(3): a = math.radians(30 + 120 * i); log(k, (math.cos(a) * .85, math.sin(a) * .85, -.03), (-math.cos(a) * .06, -math.sin(a) * .06, 1.66), .022, "pole", "pole")
    ring(k, [(.05, 0), (.062, .015), (.062, .045), (.05, .06)], (0, 0, 1.50), "rope", sides=12)
    for i in range((14, 5, 1)[k.d]): n = (14, 5, 1)[k.d]; q = .52 / n; z = 1.5 - i * q; k.tube([(.006 * (i % 2), .006 * (1 - i % 2), z), (.006 * (i % 2), .006 * (1 - i % 2), z - q * 1.05)], .004, "rim", sides=4)
    pot(k, (0, 0, .62), .15, .16, "body", "rim", True, True, True); k.tube([(0, 0, .98), (0, 0, .955)], .006, "rim")
    for i in range(3): a = math.radians(30 + 120 * i); k.solid((.05, .05, 1.0), (math.cos(a) * .6, math.sin(a) * .6, .5), (0, 0, 0))


BED = {"red": {"bark": "wood_honey", "cut": "wood_pale", "sheetc": "canvas_white", "quilt": "canvas_red"}, "green": {"bark": "wood_bark", "cut": "wood_teak", "sheetc": "canvas_white", "quilt": "canvas_green"}, "navy": {"bark": "wood_honey", "cut": "wood_pale", "sheetc": "canvas_white", "quilt": "canvas_navy"}, "wool": {"bark": "wood_grey", "cut": "wood_teak", "sheetc": "canvas_sand", "quilt": "canvas_wool"}, "stripe": {"bark": "wood_bark", "cut": "wood_pale", "sheetc": "canvas_white", "quilt": "canvas_striped_navy"}}
make("bed_log_single", bed_log_single, BED); make("bed_log_double", bed_log_double, BED); make("bed_plank", bed_plank, BED)
make("bed_bunk", bed_bunk, {k_: {s_: m_ for s_, m_ in v_.items() if s_ != "bark"} for k_, v_ in BED.items()})
make("bed_camp", bed_camp, {"olive": {"frame": "wood_teak", "sling": "canvas_olive", "sheetc": "canvas_sand", "quilt": "canvas_grey"}, "navy": {"frame": "metal_grey", "sling": "canvas_navy", "sheetc": "canvas_white", "quilt": "canvas_red"}, "sand": {"frame": "wood_dark", "sling": "canvas_sand", "sheetc": "canvas_white", "quilt": "canvas_brown"}})
BG = {"olive": ("canvas_olive", "canvas_brown"), "navy": ("canvas_navy", "canvas_butter"), "red": ("canvas_red", "canvas_grey"), "turq": ("canvas_turq", "canvas_sand"), "sand": ("canvas_sand", "canvas_red")}
make("bedroll", bedroll, {c: {"outer": a, "strap": "canvas_black", "buckle": "metal_steel"} for c, (a, b) in BG.items()})
make("sleeping_bag", sleeping_bag, {c: {"outer": a, "lining": b} for c, (a, b) in BG.items()})
make("rucksack", rucksack, {c: {"outer": a, "trim": b, "strap": "canvas_black", "buckle": "metal_steel"} for c, (a, b) in BG.items()})
make("rucksack_canvas", rucksack_canvas, {c: {"outer": a, "strap": "canvas_brown", "buckle": "metal_brass"} for c, a in (("olive", "canvas_olive"), ("sand", "canvas_sand"), ("grey", "canvas_grey"))})
make("tent_ridge", tent_ridge, {c: {"cloth": a, "pole": "wood_teak", "rope": "canvas_jute", "floor": "canvas_grey"} for c, a in (("sand", "canvas_sand"), ("olive", "canvas_olive"), ("white", "canvas_white"), ("coral", "canvas_coral"), ("sky", "canvas_sky"))})
make("tent_dome", tent_dome, {c: {"cloth": a, "fly": b, "pole": "metal_grey", "floor": "plastic_grey"} for c, a, b in (("green", "canvas_foam", "canvas_green"), ("coral", "canvas_sand", "canvas_coral"), ("butter", "canvas_grey", "canvas_butter"), ("navy", "canvas_sky", "canvas_navy"), ("turq", "canvas_white", "canvas_turq"))})
make("tent_wall", tent_wall, {c: {"cloth": a, "pole": p, "cut": "wood_pale", "rope": "canvas_jute"} for c, a, p in (("white", "canvas_white", "wood_honey"), ("sand", "canvas_sand", "wood_bark"), ("olive", "canvas_olive", "wood_grey"))})
make("chair_camp", chair_camp, {c: {"cloth": a, "tube": "metal_iron", "trim": b} for c, (a, b) in BG.items()})
make("stool_camp", stool_camp, {"brown": {"wood": "wood_teak", "cloth": "canvas_brown", "buckle": "metal_brass"}, "olive": {"wood": "wood_dark", "cloth": "canvas_olive", "buckle": "metal_iron"}, "red": {"wood": "wood_pale", "cloth": "canvas_red", "buckle": "metal_iron"}})
make("table_camp", table_camp, {"steel": {"top": "metal_steel", "tube": "metal_iron"}, "teak": {"top": "wood_teak", "tube": "metal_grey"}, "green": {"top": "paint_green", "tube": "metal_iron"}})
make("camp_cooler", camp_cooler, {c: {"body": a, "lid": b, "metal": "plastic_black"} for c, a, b in (("red", "plastic_red", "plastic_white"), ("sky", "plastic_sky", "plastic_white"), ("green", "plastic_green", "plastic_sand"), ("white", "plastic_white", "plastic_turq"))})
make("camp_cooler_steel", camp_cooler_steel, {c: {"body": a, "lid": b, "metal": "metal_steel"} for c, a, b in (("green", "metal_green", "metal_white"), ("red", "metal_red", "metal_white"), ("sky", "metal_sky", "metal_white"))})
EN = {"navy": {"body": "metal_navy", "rim": "metal_white", "wood": "wood_teak"}, "white": {"body": "metal_white", "rim": "metal_navy", "wood": "wood_pale"}, "red": {"body": "metal_red", "rim": "metal_black", "wood": "wood_grey"}, "green": {"body": "metal_green", "rim": "metal_white", "wood": "wood_teak"}, "steel": {"body": "metal_steel", "rim": "metal_iron", "wood": "wood_dark"}}
make("pot_stew", pot_stew, EN); make("kettle_camp", kettle_camp, EN); make("mugs_enamel", mugs_enamel, EN); make("cook_set", cook_set, EN)
CI = {"iron": {"body": "metal_iron", "rim": "metal_grey"}, "rust": {"body": "metal_rust", "rim": "metal_iron"}, "black": {"body": "metal_black", "rim": "metal_steel"}}
make("pot_dutch", pot_dutch, CI); make("pan_skillet", pan_skillet, CI)
make("cook_tripod", cook_tripod, {c: {"pole": a, "rope": "canvas_jute", "body": b, "rim": "metal_grey"} for c, a, b in (("bark", "wood_bark", "metal_iron"), ("honey", "wood_honey", "metal_iron"), ("grey", "wood_grey", "metal_navy"))})


# ================================================================ wood, tools
class moved:
    """While open, everything added is afterwards turned (degrees) and shifted as one piece."""
    def __init__(self, k, at, turn=(0, 0, 0)): self.k = k; self.R = Euler([math.radians(a) for a in turn]).to_matrix(); self.t = Vector(at) * U
    def __enter__(self): self.n = {m: len(t) for m, t in self.k.tris.items()}
    def __exit__(self, *_):
        for m, l in self.k.tris.items():
            for i in range(self.n.get(m, 0), len(l)): l[i] = [(tuple(round(c, 3) for c in (self.R @ Vector(p) + self.t)), tuple(self.R @ Vector(n)), q) for p, n, q in l[i]]


def split_log(k, x, z, r, y0, y1, turn, whole):
    """One piece of firewood along y, cut end to the front."""
    n = (9, 6, 4)[k.d]; o = [(math.cos(2 * math.pi * i / n) * r, math.sin(2 * math.pi * i / n) * r) for i in range(n)] if whole else [(0, -r * .62)] + [(math.cos(math.pi * (.14 + .72 * i / 4)) * r * 1.2, math.sin(math.pi * (.14 + .72 * i / 4)) * r * 1.2 - r * .55) for i in range(5 if k.d == 0 else 3)]
    ca, sa = math.cos(math.radians(turn)), math.sin(math.radians(turn)); o = [(a * ca - b * sa, a * sa + b * ca) for a, b in o]; bm = bmesh.new(); f = [bm.verts.new((x + a, y0, z + b)) for a, b in o]; g = [bm.verts.new((x + a, y1, z + b)) for a, b in o]
    for i in range(len(o)): j = (i + 1) % len(o); bm.faces.new((f[i], f[j], g[j], g[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if f and bm.faces[:] and sum((fa.calc_center_median() - Vector((x, (y0 + y1) / 2, z))).dot(fa.normal) for fa in bm.faces) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    k._add(bm, "bark", uv=lambda c, nn: (c.y, c.x + c.z), sharp=40)
    for ring, rev in ((f, 0), (g, 1)):
        if rev and k.d == 2: continue
        bm = bmesh.new(); y = y0 if not rev else y1; v = [bm.verts.new((x + a, y, z + b)) for a, b in o]; fa = bm.faces.new(v); fa.normal_update()
        if fa.normal.y * (1 if rev else -1) < 0: fa.normal_flip()
        k._add(bm, "cut", uv=lambda c, nn: (c.x * 1.3, c.z * 1.3))


def pile(k, L, H, D, seed, posts=False, sag=0):
    q = random.Random(seed); r = .062 * (1, 1.35, 1.9)[k.d]; z = r + (.07 if posts else 0); row = 0
    if posts:
        for y in (-D * .3, D * .3): log(k, (-L / 2, y, .035), (L / 2, y, .035), .034)
        for s in (-1, 1): log(k, (s * (L / 2 + .035), 0, 0), (s * (L / 2 + .035), 0, H + .12), .036)
    while z < H:
        x = -L / 2 + r * (1.05 if row % 2 == 0 else 1.9); top = H - sag * (row % 2)
        while x < L / 2 - r * .8:
            if z < H - sag * abs(math.sin(x * 2.1 + seed)): split_log(k, x + q.uniform(-.006, .006), z + q.uniform(-.004, .004), r * q.uniform(.86, 1.04), -D / 2 + q.uniform(-.035, .03), D / 2 + q.uniform(-.03, .03), q.uniform(0, 360), q.random() < .4)
            x += r * 2.03
        z += r * 1.74; row += 1
    k.solid((L, D, H), (0, 0, H / 2))


def logpile_short(k):
    """Split firewood 1.0 m wide, 0.42 deep, 0.60 high, cut ends to the front."""
    pile(k, 1.0, .60, .42, 3)


def logpile_long(k):
    """Firewood between two stakes, 2.0 m wide, 0.42 deep, 0.90 high."""
    pile(k, 2.0, .90, .42, 5, True, .10)


def logpile_heap(k):
    """Split logs tipped in a heap, 1.5 m across."""
    q = random.Random(4); n = (34, 22, 10)[k.d]
    for i in range(n):
        ring = i / n; r = .62 * (1 - ring) ** .7; a = i * 2.4; h = .05 + .30 * ring ** .8
        with moved(k, (math.cos(a) * r, math.sin(a) * r, h), (q.uniform(-14, 14), q.uniform(0, 360), q.uniform(0, 360))): split_log(k, 0, 0, .06, -.2, .2, 0, i % 3 == 0)
    k.solid((1.1, 1.1, .3), (0, 0, .15))


def axe(k, big=True):
    """Axe standing on its handle end at the origin, head up, edge to -y."""
    L = .80 if big else .42; w = .017 if big else .014
    with grain(k, (0, 0, 1)): k.tube([(0, .018, 0), (0, .022, .03), (0, .004, L * .2), (0, -.008, L * .5), (0, 0, L * .85), (0, 0, L)], [w * 1.25, w * 1.2, w * .95, w, w * 1.05, w], "handle", flat=.62)
    s = 1 if big else .72; bm = bmesh.new(); o = [(.055, -.030, .011), (.055, .030, .011), (0, .032, .017), (-.045, .030, .012), (-.135, .062, .0015), (-.148, .01, .0008), (-.135, -.055, .0015), (-.045, -.026, .012), (0, -.030, .017)]
    f = [bm.verts.new((t * s, y * s, L - .045 + z * s)) for y, z, t in o]; g = [bm.verts.new((-t * s, y * s, L - .045 + z * s)) for y, z, t in o]; n = len(o); bm.faces.new(f); bm.faces.new(g[::-1])
    for i in range(n): j = (i + 1) % n; bm.faces.new((f[j], f[i], g[i], g[j]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); k._add(bm, "steel", sharp=25)


def axe_stump(k):
    """Chopping block with an axe struck into it and a few chips."""
    log(k, (0, 0, 0), (0, 0, .46), .20, r2=.185, bend=.008, sides=(20, 12, 7)[k.d])
    with moved(k, (-.02, .45, 1.095), (142, 0, 14)): axe(k)
    q = random.Random(2)
    for i in range((9, 3, 0)[k.d]): a = q.uniform(0, 6.28); r = q.uniform(.26, .5); k.box((.09, .035, .012), (math.cos(a) * r, math.sin(a) * r, .008), (q.uniform(-6, 6), q.uniform(-6, 6), q.uniform(0, 360)), "cut", 0)
    k.solid((.36, .36, .46), (0, 0, .23))


def axe_felling(k):
    """Axe leaning back against a wall at y +0.20, head down."""
    with moved(k, (0, .20, .80), (166, 0, 0)): axe(k)


def pick(k, L=.88):
    with grain(k, (0, 0, 1)): k.tube([(0, 0, 0), (0, 0, L * .5), (0, 0, L * .93), (0, 0, L + .03)], [.017, .016, .019, .024], "handle", flat=.72)
    c = [(0, .30 * t, L - .035 - .085 * t * t) for t in [i / 8 - 1 for i in range(17)]]; k.tube(c, [.005 + .016 * (1 - abs(i / 8 - 1)) ** .6 for i in range(17)], "steel", flat=.8, sides=(8, 5, 4)[k.d]); k.box((.042, .075, .055), (0, 0, L - .035), (0, 0, 0), "steel", .008)


def shovel(k, square=False):
    """Standing on its blade tip, handle up, dished to -y."""
    w = .125 if not square else .13
    def f(u, v): x = (u - .5) * 2; h = .29 * v; ww = w * (1 if square else min(1, .12 + 1.5 * v) ** .6); return (x * ww, .03 * (1 - x * x) - .045 * (1 - v) * .4, h + (0 if square else 0))
    k.sheet(f, 8, 8, "steel", .004); k.tube([(0, .030, .20), (0, .030, .30), (0, .028, .42)], [.008, .019, .019], "steel")
    with grain(k, (0, 0, 1)): k.tube([(0, .028, .36), (0, .045, .8), (0, .05, 1.14)], .0155, "handle")
    k.tube([(-.005, .05, 1.13), (-.05, .05, 1.19), (-.052, .05, 1.235)], .009, "steel"); k.tube([(.005, .05, 1.13), (.05, .05, 1.19), (.052, .05, 1.235)], .009, "steel"); rod(k, (-.062, .05, 1.235), (.062, .05, 1.235), .014, "handle", 10)


def pickaxe(k):
    """Pickaxe dropped flat on the ground."""
    with moved(k, (0, .42, .022), (90, 90, 0)): pick(k)


def shovel_leaning(k):
    """Round shovel leaning back against a wall at y +0.24."""
    with moved(k, (0, 0, .01), (-10, 0, 0)): shovel(k)


def tools_leaning(k):
    """Pick, square shovel and pinch bar leaning on a wall at y +0.24. 0.8 m wide."""
    with moved(k, (-.27, 0, .005), (-13, 0, 12)): pick(k, .95)
    with moved(k, (.05, 0, .01), (-10, 3, 8)): shovel(k, True)
    with moved(k, (.33, .02, 0), (-9, -5, 0)): k.tube([(0, -.02, 0), (0, 0, .06), (0, 0, 1.2), (0, -.03, 1.27), (0, -.08, 1.29)], [.006, .012, .012, .012, .006], "steel", sides=(6, 5, 4)[k.d])


# ================================================================ crates, barrels, drums, sacks
def crate_frame(k, w, d, h, skip=(), lid=True, gap=.012, straw=False):
    P = "wood"; t = .016; n = max(3, round(h / .12)); bh = h / n
    for i in range(n):
        for s in (-1, 1):
            if ("f" if s < 0 else "b", i) not in skip: lite(k, (w, t, bh - gap), (0, s * (d / 2 - t / 2), bh * (i + .5)), (0, 0, 0), P, .003)
            if ("l" if s < 0 else "r", i) not in skip: lite(k, (t, d - 2 * t, bh - gap), (s * (w / 2 - t / 2), 0, bh * (i + .5)), (0, 0, 0), P, .003)
    for s in (-1, 1):
        for q in (-1, 1): lite(k, (.045, .045, h - .01), (s * (w / 2 - t - .023), q * (d / 2 - t - .023), h / 2), (0, 0, 0), P, .003)
    lite(k, (w - .05, d - .05, .015), (0, 0, .02), (0, 0, 0), P, 0)
    if lid:
        m = max(3, round(d / .13))
        for i in range(m): lite(k, (w + .012, d / m - .008, t), (0, -d / 2 + (i + .5) * d / m, h + t / 2), (0, 0, 0), P, .003)


def crate_slat(k):
    """Open slatted crate for bottles or fruit, 0.50 x 0.36 x 0.30."""
    crate_frame(k, .50, .36, .30, lid=False, gap=.028)
    for s in (-1, 1): lite(k, (.13, .004, .026), (0, s * .1815, .245), (0, 0, 0), "metal", 0)
    k.solid((.5, .36, .30), (0, 0, .15))


def crate_box(k):
    """Framed shipping crate, 0.80 x 0.60 x 0.60, lid nailed down."""
    w, d, h = .80, .60, .58; crate_frame(k, w, d, h, gap=.004)
    for s in (-1, 1):
        for z in (.05, h - .05): lite(k, (w + .03, .02, .085), (0, s * (d / 2 + .010), z), (0, 0, 0), "trim", .004)
        for x in (-1, 1): lite(k, (.085, .02, h - .18), (x * (w / 2 - .035), s * (d / 2 + .010), h / 2), (0, 0, 0), "trim", .004)
        bar(k, (-w / 2 + .09, s * (d / 2 + .009), .10), (w / 2 - .09, s * (d / 2 + .009), h - .10), .018, .08, "trim", up=(0, 0, 1))
        for z in (.05, h - .05): lite(k, (.02, d + .04, .085), (s * (w / 2 + .010), 0, z), (0, 0, 0), "trim", .004)
        if k.d == 0:
            for x in (-.36, -.12, .12, .36):
                for z in (.05, h - .05): rod(k, (x, s * (d / 2 + .018), z), (x, s * (d / 2 + .023), z), .006, "metal", 6)
        lite(k, (.085, d, .02), (s * (w / 2 - .06), 0, h + .026), (0, 0, 0), "trim", .004)
    k.solid((w, d, h + .03), (0, 0, h / 2))


def crate_open(k):
    """Crate with its lid pushed aside and packing straw showing, 0.70 x 0.50 x 0.45."""
    crate_frame(k, .70, .50, .45, lid=False, gap=.006); q = random.Random(9); k.sheet(lambda u, v: ((u - .5) * .64, (v - .5) * .44, .36 + .05 * math.sin(u * 7 + 1) * math.sin(v * 6) + .02 * math.sin(u * 21) + .015 * math.sin(v * 25 + u * 9)), 14, 10, "straw", .01)
    for i in range((22, 8, 0)[k.d]): x, y = q.uniform(-.3, .3), q.uniform(-.22, .22); k.tube([(x, y, .39), (x + q.uniform(-.09, .09), y + q.uniform(-.09, .09), .43), (x + q.uniform(-.14, .14), y + q.uniform(-.12, .12), .40)], .002, "straw", sides=3)
    with moved(k, (.13, .03, .47), (0, 58, 8)):
        for i in range(4): lite(k, (.72, .118, .016), (0, -.186 + i * .124, 0), (0, 0, 0), "wood", .003)
        for x in (-.25, .25): lite(k, (.06, .48, .018), (x, 0, -.017), (0, 0, 0), "wood", .003)
    k.solid((.70, .50, .45), (0, 0, .225))


def crate_broken(k):
    """Smashed crate: boards off, one side down, planks lying round it."""
    with moved(k, (0, 0, 0), (0, 0, 7)): crate_frame(k, .72, .55, .48, skip={("f", 3), ("f", 2), ("f", 1), ("r", 3), ("r", 2), ("b", 3)}, lid=False, gap=.01)
    for i, (x, y, z, a, b, c, l) in enumerate(((.02, -.46, .012, 0, 0, 12, .70), (.24, -.40, .035, 3, 4, -38, .62), (.10, -.12, .16, 14, 0, 20, .55), (.62, .05, .012, 0, 0, 84, .50), (.52, .18, .04, 0, -8, 50, .52), (-.30, -.52, .012, 0, 0, -28, .38))): lite(k, (l, .105, .016), (x, y, z), (a, b, c), "wood", .003)
    if k.d == 0:
        for x, y in ((.1, -.44), (-.2, -.5), (.6, .2)): rod(k, (x, y, .02), (x + .004, y, .055), .0025, "metal", 5)
    k.solid((.72, .55, .40), (0, 0, .2), (0, 0, 7))


def staves(k, r0, r1, h, n, mat="wood", miss=(), z0=0, bulge=True):
    """Coopered wall with a gap line between staves; bulging or straight tapered."""
    n = (n, n // 2, n // 3)[k.d]; N = (7, 4, 2)[k.d]
    R = (lambda t: r0 + (r1 - r0) * math.sin(math.pi * t)) if bulge else (lambda t: r0 + (r1 - r0) * t)
    for i in range(n):
        if i in miss and k.d == 0: continue
        a0, a1 = 2 * math.pi * i / n, 2 * math.pi * (i + 1) / n; g = .0022 if k.d == 0 else 0
        k.sheet(lambda u, v, a0=a0, a1=a1: (lambda a, rr: (math.cos(a) * rr, math.sin(a) * rr, z0 + v * h))(a0 + (a1 - a0) * (g / (2 * r0) * n / 3 + u * (1 - 2 * g / (2 * r0) * n / 3)), R(v) - .009), 1, N if k.d == 0 else N * (1, 2, 4)[k.d], mat, .018, uvf=lambda u, v, i=i: (v * h + i * .37, i * .21 + u * .09))


def hoop(k, r, z, w=.034, mat="hoop", turn=None):
    ring(k, [(r, -w / 2), (r + .004, -w / 2), (r + .004, w / 2), (r, w / 2)], (0, 0, z), mat)


def barrel_oak(k):
    """Oak cask, 0.90 high, 0.62 across the belly."""
    h = .90; staves(k, .245, .305, h, 21); R = lambda z: .245 + .06 * math.sin(math.pi * z / h)
    for z in (.05, .20, .70, .85): hoop(k, R(z) + .0005, z, .040)
    for z in (.035, h - .035): k.lathe([(.235, z - .008), (.235, z + .008)], (0, 0, 0), "wood", (24, 14, 8)[k.d])
    rod(k, (0, -R(.45) + .005, .45), (0, -R(.45) - .022, .45), .022, "hoop", 10); k.solid((.50, .50, h), (0, 0, h / 2)); k.solid((.56, .56, h * .6), (0, 0, h / 2), (0, 0, 45))


def barrel_half(k):
    """Cask sawn in half as a tub, filled with earth."""
    h = .42; staves(k, .245, .305, h, 21, bulge=False)
    for z in (.05, .34): hoop(k, .245 + .06 * z / h + .001, z, .036)
    k.lathe([(.287, h - .07), (.20, h - .055), (.08, h - .035), (0, h - .035)], (0, 0, 0), "fill", (24, 12, 8)[k.d]); k.solid((.55, .55, h), (0, 0, h / 2))


def barrel_broken(k):
    """Cask fallen in on itself: staves missing, a hoop slipped to the ground."""
    h = .90; staves(k, .245, .305, h, 21, miss=(2, 3, 4, 5, 13, 14)); R = lambda z: .245 + .06 * math.sin(math.pi * z / h)
    for z in (.06, .22): hoop(k, R(z) + .001, z, .036)
    with moved(k, (.05, .02, .60), (13, 5, 0)): hoop(k, .309, 0, .036)
    with moved(k, (-.42, -.12, .022), (0, 2, 0)): hoop(k, .27, 0, .034)
    k.lathe([(.235, .03), (.235, .045)], (0, 0, 0), "wood", (24, 14, 8)[k.d])
    for x, y, a in ((.45, -.18, 30), (.40, .22, -50), (-.2, -.50, 5)): k.sheet(lambda u, v, x=x, y=y, a=a: (x + math.cos(math.radians(a)) * (v - .5) * h - math.sin(math.radians(a)) * (u - .5) * .08, y + math.sin(math.radians(a)) * (v - .5) * h + math.cos(math.radians(a)) * (u - .5) * .08, .012 + .055 * math.sin(math.pi * v)), 1, 6, "wood", .018, uvf=lambda u, v: (v * h, u * .1))
    k.solid((.5, .5, h * .9), (0, 0, h * .45))


def drum(k, dent=0, top=True, holes=False, h=.88, r=.292):
    n = (28, 14, 8)[k.d]; prof = [(r - .012, .012), (r, .004), (r + .004, .012), (r, .022), (r, .27), (r + .010, .285), (r, .30), (r, .57), (r + .010, .585), (r, .60), (r, h - .022), (r + .004, h - .012), (r, h - .004), (r - .012, h - .010)]
    if k.d == 2: prof = [(r, 0), (r, h)]
    if dent and k.d < 2:
        P = prof[1:-1]; rows = len(P) - 1
        def f(u, v): q = v * rows; i = min(int(q + 1e-6), rows - 1); t = q - i; rr = P[i][0] + (P[i + 1][0] - P[i][0]) * t; z = P[i][1] + (P[i + 1][1] - P[i][1]) * t; a = 2 * math.pi * u; d = dent * max(0, math.cos(a + 1.9)) ** 6 * math.exp(-((z - .5) / .16) ** 2) + dent * .6 * max(0, math.cos(a - .6)) ** 10 * math.exp(-((z - .2) / .1) ** 2); return (math.cos(a) * (rr - d), math.sin(a) * (rr - d), z)
        k.sheet(f, n * (1, 2, 4)[k.d], rows * (1, 1, 2)[k.d], "body", .003)
        k.lathe([(r - .006, .012), (0, .012)], (0, 0, 0), "body", n)
    else: k.lathe(prof, (0, 0, 0), "body", n)
    if top:
        k.lathe([(r - .004, h - .016), (0, h - .016)], (0, 0, 0), "body", n)
        for x, y, q in ((.19, .05, .028), (-.17, -.10, .016)): k.lathe([(q, h - .016), (q, h - .008), (q * .8, h - .005), (0, h - .005)], (x, y, 0), "cap", 12)


def drum_steel(k): """200 l steel drum, 0.88 high."""; drum(k); k.solid((.50, .50, .88), (0, 0, .44)); k.solid((.50, .50, .88), (0, 0, .44), (0, 0, 45))


def drum_dented(k): """Steel drum with two deep dents."""; drum(k, .06); k.solid((.50, .50, .88), (0, 0, .44))


def drum_fire(k):
    """Open drum used as a brazier: burnt rim, air holes, charred wood inside."""
    n = (28, 14, 8)[k.d]; r = .292; h = .80; k.lathe([(r - .02, .012), (r, .004), (r, .27), (r + .010, .285), (r, .30), (r, .57), (r + .010, .585), (r, .60), (r + .002, h), (r - .006, h), (r - .008, .5), (0, .5)], (0, 0, 0), "body", n)
    for i in range(10 if k.d < 2 else 0): a = 2 * math.pi * i / 10; c, s = math.cos(a), math.sin(a); rod(k, (c * (r - .004), s * (r - .004), .13), (c * (r + .0025), s * (r + .0025), .13), .018, "char", 8)
    for i in range(6): a = i * 1.05; log(k, (math.cos(a) * .17, math.sin(a) * .17, .50), (-math.cos(a) * .10 + .03, -math.sin(a) * .13, .84 + .02 * (i % 3)), .032, "char", "char")
    k.solid((.50, .50, .80), (0, 0, .40))


def sack_grain(k):
    """Full sack standing up, neck tied."""
    sack(k, (0, 0, 0), .44, .36, .66, "sack", seed=1, stand=True); k.lathe([(.055, -.01), (.062, 0), (.055, .01)], (0, 0, .565), "rope", 12); k.tube([(.05, -.02, .565), (.11, -.05, .54), (.12, -.07, .46)], .006, "rope"); k.solid((.38, .30, .58), (0, 0, .29))


def sack_pile(k):
    """Six sacks stacked crosswise."""
    for i, (x, y, z, a) in enumerate(((-.24, 0, 0, 3), (.24, .02, 0, -4), (.02, -.21, .19, 92), (0, .22, .19, 87), (-.10, .02, .38, 14), (.42, -.42, 0, 38))): sack(k, (x, y, z), .46, .80, .22, "sack", a, seed=i + 3)
    k.solid((.92, .80, .40), (0, 0, .2)); k.solid((.5, .7, .22), (-.1, 0, .47))


def sack_open(k):
    """Sack with its neck rolled down, grain and a tin scoop."""
    def f(a, t):
        g = 2 * math.pi * a; r = .20 * (min(1, t * 6 + .001) ** .5) * (1 + .04 * math.sin(3 * g) + .03 * math.sin(7 * g + 2) * t); return (math.cos(g) * r, math.sin(g) * r * .92, t * .42) if t < 1 else (0, 0, .36)
    k.sheet(lambda u, v: f(u, .02 + v * .97), 24, 8, "sack", .006); ring(k, [(.185, .025), (.215, .0), (.225, -.02), (.205, -.045), (.188, -.02)], (0, 0, .43), "sack", squash=(1, .94))
    k.lathe([(.182, .36), (.12, .395), (.05, .425), (0, .43)], (0, 0, 0), "fill", (22, 12, 8)[k.d])
    k.sheet(lambda u, v: (.03 + math.cos(math.pi * (1 + u)) * .045, -.02 - v * .12, .455 + math.sin(math.pi * (1 + u)) * .04 + v * .03), 6, 3, "rope", .003); rod(k, (.03, -.14, .465), (.03, -.24, .51), .011, "rope", 8); k.solid((.38, .36, .42), (0, 0, .21))


SK = {"jute": {"sack": "canvas_jute", "rope": "canvas_brown", "fill": "weave_hay"}, "white": {"sack": "canvas_white", "rope": "canvas_jute", "fill": "weave_natural"}, "sand": {"sack": "canvas_sand", "rope": "canvas_brown", "fill": "weave_hay"}, "brown": {"sack": "canvas_brown", "rope": "canvas_jute", "fill": "weave_brown"}}
WC = {"pale": {"wood": "wood_pale", "trim": "wood_teak", "metal": "metal_iron", "straw": "weave_hay"}, "teak": {"wood": "wood_teak", "trim": "wood_honey", "metal": "metal_iron", "straw": "weave_hay"}, "grey": {"wood": "wood_grey", "trim": "wood_dark", "metal": "metal_rust", "straw": "weave_natural"}, "dark": {"wood": "wood_dark", "trim": "wood_grey", "metal": "metal_rust", "straw": "weave_hay"}, "olive": {"wood": "paint_green", "trim": "wood_teak", "metal": "metal_iron", "straw": "weave_hay"}}
AX = {"honey": {"handle": "wood_honey", "steel": "metal_steel", "bark": "wood_bark", "cut": "wood_pale"}, "red": {"handle": "wood_pale", "steel": "metal_red", "bark": "wood_bark", "cut": "wood_teak"}, "old": {"handle": "wood_grey", "steel": "metal_rust", "bark": "wood_grey", "cut": "wood_teak"}}
make("logpile_short", logpile_short, L3); make("logpile_long", logpile_long, L3); make("logpile_heap", logpile_heap, L3)
make("axe_stump", axe_stump, AX); make("axe_felling", axe_felling, AX); make("pickaxe", pickaxe, AX); make("shovel_leaning", shovel_leaning, AX); make("tools_leaning", tools_leaning, AX)
make("crate_slat", crate_slat, WC); make("crate_box", crate_box, WC); make("crate_open", crate_open, WC); make("crate_broken", crate_broken, WC)
BR = {"oak": {"wood": "wood_teak", "hoop": "metal_iron", "fill": "dirt"}, "dark": {"wood": "wood_dark", "hoop": "metal_rust", "fill": "dirt"}, "grey": {"wood": "wood_grey", "hoop": "metal_rust", "fill": "dirt"}, "pale": {"wood": "wood_pale", "hoop": "metal_iron", "fill": "dirt"}}
make("barrel_oak", barrel_oak, BR); make("barrel_half", barrel_half, BR); make("barrel_broken", barrel_broken, BR)
DR = {"rust": {"body": "metal_rust", "cap": "metal_iron"}, "sky": {"body": "metal_sky", "cap": "metal_iron"}, "red": {"body": "metal_red", "cap": "metal_iron"}, "green": {"body": "metal_green", "cap": "metal_iron"}, "yellow": {"body": "metal_yellow", "cap": "metal_iron"}, "navy": {"body": "metal_navy", "cap": "metal_steel"}}
make("drum_steel", drum_steel, DR, surface="metal"); make("drum_dented", drum_dented, DR, surface="metal"); make("drum_fire", drum_fire, {"rust": {"body": "metal_rust", "char": "wood_char"}, "iron": {"body": "metal_iron", "char": "wood_char"}}, surface="metal")
make("sack_grain", sack_grain, SK); make("sack_pile", sack_pile, SK); make("sack_open", sack_open, SK)


# ================================================================ farm
def straws(k, box, n, mat="hay", l=.14, seed=1):
    """Loose stalks sticking out of a surface: box = lo, hi."""
    q = random.Random(seed); lo, hi = box
    for i in range((n, n // 3, 0)[k.d]): p = Vector(tuple(q.uniform(a, b) for a, b in zip(lo, hi))); d = Vector((q.gauss(0, 1), q.gauss(0, 1), q.gauss(0, .5))).normalized() * l; k.tube([p, p + d * .5 + Vector((0, 0, .01)), p + d], .0022, mat, sides=3)


def hay_bale(k):
    """Small square bale with two strings, 0.92 x 0.46 x 0.38."""
    def f(a, t):
        g = 2 * math.pi * a; c, s = math.cos(g), math.sin(g); e = .5 if t in (0, 1) else 1; e = 0 if t in (0, 1) else min(1, (min(t, 1 - t) * 26) ** .25); y = math.copysign(abs(c) ** .22, c) * .225 * e; z = math.copysign(abs(s) ** .22, s) * .185 * e; w = .007 * math.sin(t * 55 + 3 * g) + .005 * math.sin(t * 91 + 7 * s); return ((t - .5) * .92, y + w, .19 + z + w * (z > 0))
    blob(k, f, 28, 24, "hay", tile=.22, sharp=45)
    for x in (-.2, .2): k.tube([(x, -.234, .02), (x, -.234, .36), (x, -.21, .382), (x, .21, .382), (x, .234, .36), (x, .234, .02)], .004, "string", sides=(5, 3, 3)[k.d])
    straws(k, ((-.44, -.22, .05), (.44, .22, .37)), 40, seed=2); k.solid((.90, .45, .37), (0, 0, .187))


def hay_round(k):
    """Round bale on its side, 1.25 across, 1.2 long (x)."""
    r = .62; n = 28
    k.sheet(lambda u, v: ((v - .5) * 1.2, math.cos(2 * math.pi * u) * r * (1 + .008 * math.sin(v * 60)), r * .97 + max(-r * .95, math.sin(2 * math.pi * u) * r * (1 + .008 * math.sin(v * 60)))), n, 6, "hay", .01, tile=.3)
    for s in (-1, 1): k.sheet(lambda u, v, s=s: (s * (.598 - .03 * v - .012 * abs(math.sin(v * 22))), math.cos(2 * math.pi * u) * r * (1 - v * .995), r * .97 + max(-r * .95, math.sin(2 * math.pi * u) * r * (1 - v * .995))), n, 5, "hay", .004, tile=.25)
    for i in range((6, 4, 0)[k.d]): x = -.52 + 1.04 * i / (5 if k.d == 0 else 3); k.tube([(x, math.cos(2 * math.pi * j / 20) * (r + .006), r * .97 + max(-r * .95, math.sin(2 * math.pi * j / 20) * (r + .006))) for j in range(20)], .003, "string", closed=True, sides=3)
    straws(k, ((-.6, -.4, .1), (.6, .4, 1.1)), 30, l=.2, seed=6); k.solid((1.2, 1.1, .85), (0, 0, .60)); k.solid((1.2, .7, 1.2), (0, 0, .6))


def hay_loose(k):
    """Heap of forked hay, 1.6 m across."""
    k.sheet(lambda u, v: ((lambda a, r: (math.cos(a) * r, math.sin(a) * r * .85, .50 * (1 - (r / .82) ** 1.6) + .03 * math.sin(a * 5 + r * 9) + .02 * math.sin(a * 11) * r))(2 * math.pi * u, (.82 + .05 * math.sin(6 * math.pi * u)) * (1 - v * .99))), 30, 9, "hay", .01, tile=.3); straws(k, ((-.6, -.5, .08), (.6, .5, .35)), 110, l=.24, seed=3); k.solid((1.0, .9, .32), (0, 0, .16))


def trough_feed(k):
    """V-shaped plank feed trough on X ends, 1.6 m."""
    L = 1.6
    for s in (-1, 1): k.box((L, .024, .34), (0, s * .125, .42), (s * -38, 0, 0), "wood", .004)
    for s in (-1, 1):
        k.prism([(-.24, .56), (.24, .56), (.02, .27), (-.02, .27)], .026, (s * (L / 2 - .10), 0, 0), (0, 0, 90), "wood"); bar(k, (s * (L / 2 - .05), -.24, 0), (s * (L / 2 - .05), .20, .50), .035, .07, "trim", up=(1, 0, 0)); bar(k, (s * (L / 2 - .012), .24, 0), (s * (L / 2 - .012), -.20, .50), .035, .07, "trim", up=(1, 0, 0))
    k.sheet(lambda u, v: ((u - .5) * (L - .24), (v - .5) * .24, .43 + .015 * math.sin(u * 19)), 12, 3, "fill", .006); k.solid((L, .44, .56), (0, 0, .28))


def trough_steel(k):
    """Round-ended galvanised stock tank, 1.7 x 0.65 x 0.55, water inside."""
    A, B, H = .525, .325, .55; n = (32, 18, 10)[k.d]
    def o(u, g=0): a = 2 * math.pi * u; c, s = math.cos(a), math.sin(a); return ((A if c > 0 else -A) + c * (B + g), s * (B + g))
    def wall(u, v): x, y = o(u, .006 * math.sin(v * 25) if k.d == 0 else 0); return (x, y, v * H)
    k.sheet(wall, n, 4, "steel", .006); k.tube([(*o(i / n, .006), H) for i in range(n)], .014, "steel", closed=True); k.prism([o(i / n, -.008) for i in range(n)], .01, (0, 0, .42), (90, 0, 0), "water", 0); k.prism([o(i / n, -.004) for i in range(n)], .01, (0, 0, .01), (90, 0, 0), "steel", 0)
    for s in (-1, 1): k.tube([(s * (A + B + .004), -.07, .44), (s * (A + B + .035), -.05, .40), (s * (A + B + .035), .05, .40), (s * (A + B + .004), .07, .44)], .006, "steel")
    k.solid((1.7, .5, H), (0, 0, H / 2)); k.solid((1.1, .66, H), (0, 0, H / 2))


def milk_churn(k):
    """Ten-gallon churn with lid and two handles, 0.72 high."""
    k.lathe([(.155, 0), (.162, .006), (.162, .03), (.156, .036), (.158, .40), (.150, .45), (.105, .55), (.100, .60), (.112, .645), (.116, .65), (.108, .652)], (0, 0, 0), "steel", (28, 14, 8)[k.d]); k.lathe([(.119, .636), (.122, .64), (.122, .668), (.09, .676), (.05, .690), (.045, .70), (.045, .712), (0, .716)], (0, 0, 0), "band", (28, 14, 8)[k.d])
    for s in (-1, 1): k.tube([(s * .135, 0, .47), (s * .185, 0, .48), (s * .180, 0, .56), (s * .102, 0, .595)], .008, "steel")
    ring(k, [(.157, 0), (.163, .002), (.163, .022), (.157, .024)], (0, 0, .37), "band"); k.solid((.29, .29, .70), (0, 0, .35))


def bucket(k, r0, r1, h, mat, rim, wood=False, handle=100):
    n = (24, 14, 8)[k.d]
    if wood: staves(k, r0, r1, h, 15, mat, bulge=False); hoop(k, r0 + (r1 - r0) * .2 + .001, h * .2, .022, rim); hoop(k, r0 + (r1 - r0) * .8 + .001, h * .8, .022, rim); k.lathe([(r0 - .005, .02), (r0 - .005, .03)], (0, 0, 0), mat, n)
    else: k.lathe([(r0 - .004, .012), (r0, 0), (r0 + (r1 - r0) * .6, h * .6), (r0 + (r1 - r0) * .62 + .004, h * .62), (r0 + (r1 - r0) * .64, h * .64), (r1, h), (r1 + .006, h + .003), (r1, h + .006), (r1 - .003, h), (r0 - .001, .014), (0, .014)], (0, 0, 0), mat, n)
    a = math.radians(handle); k.tube([(math.cos(math.pi * i / 12) * (r1 + .006), -math.sin(math.pi * i / 12) * r1 * 1.05 * math.cos(a), h * .93 + math.sin(math.pi * i / 12) * r1 * 1.05 * math.sin(a)) for i in range(13)], .0035, rim, sides=(6, 4, 3)[k.d])
    for s in (-1, 1): k.box((.008, .03, .034), (s * (r1 + .003), 0, h * .92), (0, 0, 0), rim, .002)


def bucket_tin(k): """Galvanised pail, handle down."""; bucket(k, .105, .145, .27, "steel", "rim", handle=8); k.solid((.26, .26, .27), (0, 0, .135))


def bucket_wood(k): """Coopered pail with a rope-thin bail, handle up."""; bucket(k, .115, .145, .27, "wood", "hoop", True, 82); k.solid((.26, .26, .27), (0, 0, .135))


# ================================================================ mine
def tub(k, H0=.36):
    """V-bodied tipping tub on a wheeled frame, 1.6 m long (x), gauge 0.60, wheels on z 0."""
    B = "body"; F = "frame"; L = 1.5; t = .014
    sec = [(-.46, .98), (-.40, .62), (-.17, H0 + .06), (.17, H0 + .06), (.40, .62), (.46, .98)]
    for (y0, z0), (y1, z1) in zip(sec, sec[1:]): k.sheet(lambda u, v, y0=y0, z0=z0, y1=y1, z1=z1: ((u - .5) * L, y0 + (y1 - y0) * v, z0 + (z1 - z0) * v), 1, 1, B, t)
    for s in (-1, 1): k.prism([(a, b) for a, b in sec], t, (s * L / 2, 0, 0), (0, 0, 90), B, 0); k.tube([(s * (L / 2 + .004), y, z) for y, z in sec], .013, B, sides=(6, 4, 3)[k.d]); k.tube([(-L / 2, s * .46, .985), (L / 2, s * .46, .985)], .018, B, sides=(8, 5, 3)[k.d])
    for x in (-.38, 0, .38):
        for s in (-1, 1): bar(k, (x, s * .412, .62), (x, s * .474, .97), .05, .012, B, .002, up=(1, 0, 0)); bar(k, (x, s * .182, H0 + .055), (x, s * .412, .612), .05, .012, B, .002, up=(1, 0, 0))
    for s in (-1, 1): k.box((1.45, .055, .09), (0, s * .22, H0 - .02), (0, 0, 0), F, .006); k.box((.07, .56, .10), (s * .72, 0, H0 - .02), (0, 0, 0), F, .008); rod(k, (s * .76, 0, H0 - .02), (s * .83, 0, H0 - .02), .04, F, 12); k.box((.045, .42, .07), (s * .45, 0, H0 + .035), (0, 0, 0), F, .004)
    for x in (-.40, .40):
        rod(k, (x, -.36, .16), (x, .36, .16), .022, F, 10)
        for s in (-1, 1): k.box((.12, .05, .16), (x, s * .22, .22), (0, 0, 0), F, .008); k.lathe([(.0, -.045), (.05, -.045), (.05, -.022), (.135, -.018), (.16, -.03), (.16, .025), (.182, .032), (.182, .045), (.10, .045), (.0, .03)][::1], (x, s * .30, .16), "wheel", (18, 10, 6)[k.d], (90 * s, 0, 0))


def tub_solids(k): k.solid((1.6, .92, .55), (0, 0, .72)); k.solid((1.5, .64, .42), (0, 0, .21))


def minecart_empty(k): tub(k); k.sheet(lambda u, v: ((u - .5) * 1.4, (v - .5) * .40, .48 + .02 * math.sin(u * 17) * math.sin(v * 9 + 2)), 10, 4, "dirt", .01); tub_solids(k)


def minecart_full(k):
    """Tub heaped with broken ore."""
    tub(k); q = random.Random(5); k.sheet(lambda u, v: ((u - .5) * 1.46, (v - .5) * .86, .90 + .16 * math.sin(math.pi * u) * math.sin(math.pi * v)), 8, 5, "ore", .02, tile=1.2)
    for i in range((18, 10, 6)[k.d]): x, y = q.uniform(-.62, .62), q.uniform(-.33, .33); rock(k, (x, y, .94 + .15 * (1 - abs(x) / .75) * (1 - abs(y) / .45)), q.uniform(.09, .17), "ore", (1.2, 1, .8), i, sub=(2, 1, 1)[k.d])
    tub_solids(k); k.solid((1.2, .6, .2), (0, 0, 1.03))


def minecart_tipped(k):
    """Tub lying on its side with the load spilt towards -y."""
    q = random.Random(8)
    with moved(k, (0, .30, .50), (97, 0, 5)):
        with moved(k, (0, 0, -.42)): tub(k)
    for i in range((16, 10, 6)[k.d]): a = q.uniform(-2.6, -.5); r = q.uniform(.1, .95); s = q.uniform(.06, .17); rock(k, (math.cos(a) * r * .9, -.55 + math.sin(a) * r * .8 + .3, s * .45), s, "ore", (1.2, 1, .8), i, sub=(2, 1, 1)[k.d])
    k.solid((1.6, 1.1, .94), (0, .30, .47), (0, 0, 5))


def pit_prop(k):
    """Round prop 2.4 m with foot board, head lid and two driven wedges; scale it to the roof."""
    log(k, (0, 0, .05), (0, 0, 2.27), .095, r2=.088, bend=.015); k.box((.36, .20, .05), (0, 0, .025), (0, 0, 0), "cut", .006); k.box((.52, .18, .06), (0, 0, 2.37), (0, 0, 0), "cut", .006)
    for s in (-1, 1): k.prism([(-.15, 0), (.15, 0), (.15, .012), (-.15, .052)], .10, (0, 0, 2.275 if s < 0 else 2.342), (0, 180 if s > 0 else 0, 0), "cut", .003)
    k.solid((.18, .18, 2.4), (0, 0, 1.2))


def prop_stack(k):
    """Pit props lying ready: seven poles between two stakes, 2.4 m long (x)."""
    q = random.Random(3)
    for i, (y, z) in enumerate(((-.27, .16), (-.09, .16), (.09, .16), (.27, .16), (-.18, .315), (0, .315), (.18, .315))): e = q.uniform(-.08, .08); log(k, (-1.2 + e, y, z), (1.2 + e, y + q.uniform(-.01, .01), z), .088, seed=i, bend=.01)
    for x in (-.8, .8): k.box((.09, .80, .07), (x, 0, .035), (0, 0, 0), "cut", .005)
    for x in (-.8, .8):
        for s in (-1, 1): bar(k, (x, s * .39, 0), (x, s * .40, .48), .05, .05, "cut")
    k.solid((2.4, .72, .40), (0, 0, .2))


def rock_drill(k):
    """Air drill on its telescopic leg, hose on the ground."""
    with moved(k, (0, 0, .95), (0, 0, 0)):
        with moved(k, (0, 0, 0), (-12, 0, 0)):
            rod(k, (0, .28, 0), (0, -.06, 0), .058, "body", r2=.052); rod(k, (0, -.06, 0), (0, -.17, 0), .044, "steel"); rod(k, (0, .28, 0), (0, .33, 0), .046, "steel"); rod(k, (0, -.17, 0), (0, -1.05, 0), .012, "steel", 6); rod(k, (0, -1.05, 0), (0, -1.10, 0), .02, "steel", 8); k.box((.05, .17, .05), (0, .1, .062), (0, 0, 0), "body", .012)
            for s in (-1, 1): k.tube([(0, .33, 0), (s * .10, .35, .01), (s * .11, .42, .02)], .014, "rubber")
            rod(k, (.05, .2, -.01), (.10, .22, -.04), .018, "steel", 8)
    rod(k, (0, .10, .93), (0, .44, .42), .030, "steel"); rod(k, (0, .44, .42), (0, .70, .03), .020, "steel"); k.tube([(-.05, .72, .0), (0, .70, .035), (.05, .72, .0)], .012, "steel")
    k.tube([(.10, .22, .90), (.20, .34, .70), (.28, .55, .25), (.34, .75, .03), (.22, 1.02, .022), (-.08, 1.0, .022), (-.16, .78, .022), (.02, .92, .055), (.34, 1.12, .022), (.62, 1.05, .022)], .017, "rubber"); k.solid((.14, 1.0, 1.0), (0, .22, .5))


def dynamite_crate(k):
    """Plain powder box, lid off beside it, paper sticks in rows and a coil of fuse."""
    crate_frame(k, .52, .32, .26, lid=False, gap=.003); n = (7, 5, 3)[k.d]
    for i in range(n):
        for j in range((3, 2, 2)[k.d]): x = -.20 + .40 * i / (n - 1); y = -.09 + .18 * j / ((3, 2, 2)[k.d] - 1); rod(k, (x, y, .05), (x + .004, y, .235), .019, "stick", (7, 5, 4)[k.d]); (k.tube([(x, y, .235), (x + .01, y + .01, .275), (x + .035, y + .005, .285)], .0022, "fuse", sides=3) if k.d == 0 else None)
    for i in range(3): k.box((.54, .108, .016), (.10, -.30 + i * .11 - .08, .04 + i * .0), (0, -6, 9), "wood", .003)
    coil(k, (-.38, -.24, 0), .085, 5, .005, "fuse", tail=k.d < 2); k.solid((.52, .32, .26), (0, 0, .13))


def blasting_box(k):
    """Plunger exploder with two terminals and wire."""
    k.box((.21, .15, .22), (0, 0, .11), (0, 0, 0), "wood", .006); k.box((.225, .165, .02), (0, 0, .228), (0, 0, 0), "metal", .004); rod(k, (0, 0, .23), (0, 0, .43), .009, "metal", 8); rod(k, (-.10, 0, .435), (.10, 0, .435), .013, "wood", 10)
    for s in (-1, 1): rod(k, (s * .07, -.05, .238), (s * .07, -.05, .262), .008, "metal", 8); k.tube([(s * .07, -.05, .255), (s * .10, -.12, .20), (s * .11, -.16, .02), (s * .05 + .1, -.30, .006), (s * .03 + .25, -.45, .006)], .0028, "wire", sides=4)
    k.box((.23, .01, .02), (0, -.078, .06), (0, 0, 0), "metal", .002); k.box((.23, .01, .02), (0, .078, .06), (0, 0, 0), "metal", .002); k.solid((.22, .16, .24), (0, 0, .12))


def heap(k, R, H, n, big, seed, ex=1.0):
    q = random.Random(seed); ph = [q.uniform(0, 6.28) for _ in range(3)]
    def f(u, v): a = 2 * math.pi * u; r = R * (1 + .10 * math.sin(3 * a + ph[0]) + .05 * math.sin(7 * a + ph[1])) * (1 - .995 * v); t = r / R; return (math.cos(a) * r * ex, math.sin(a) * r, H * max(0, 1 - t) ** .9 * (1 + .08 * math.sin(5 * a + ph[2])) - .03 * (v < .01) + .03 * math.sin(9 * a + 14 * t))
    k.sheet(f, 24, 7, "ore", .01, tile=1.2, sharp=30)
    for i in range((n, n // 2, n // 4)[k.d]): a = q.uniform(0, 6.28); t = q.random() ** .6; r = R * t; s = big * q.uniform(.35, 1) * (.5 + .5 * t); rock(k, (math.cos(a) * r * ex, math.sin(a) * r, H * max(0, 1 - t) ** .9 + s * .15), s, "ore", (1.2, 1, .8), i + seed * 50, sub=(2, 1, 1)[k.d])


def ore_heap(k): """Broken ore, 1.6 m across, 0.55 high."""; heap(k, .82, .55, 28, .18, 2); k.solid((1.1, 1.1, .32), (0, 0, .16))


def ore_heap_wide(k): """Long tip of broken ore, 3.4 x 2.2 m, 0.85 high."""; heap(k, 1.1, .85, 32, .30, 6, 1.5); k.solid((2.3, 1.4, .45), (0, 0, .22)); k.solid((1.2, .8, .7), (0, 0, .35))


def rail_buffer(k):
    """Timber stop across a 0.60 m track, face to -y, 1.0 high."""
    for s in (-1, 1): k.box((.16, .16, .92), (s * .34, .05, .46), (0, 0, 0), "wood", .012); bar(k, (s * .34, .95, .06), (s * .34, .12, .74), .14, .14, "wood", .01); k.box((.14, 1.05, .10), (s * .34, .50, .05), (0, 0, 0), "wood", .008); k.box((.20, .02, .10), (s * .34, -.158, .62), (0, 0, 0), "metal", .003)
    k.box((1.15, .18, .24), (0, -.06, .66), (0, 0, 0), "wood", .014)
    for s in (-1, 1):
        for x in (-.05, .05): rod(k, (s * .34 + x, -.165, .62), (s * .34 + x, -.19, .62), .016, "metal", 6)
    k.solid((1.15, .22, .8), (0, -.03, .4)); k.solid((.86, .9, .5), (0, .5, .25))


def valve_wheel(k):
    """Hand wheel on a flanged gate valve in a pipe stub, pipe along x at z 0.35, wheel up, 0.95 high."""
    r = .10; rod(k, (-.45, 0, .35), (.45, 0, .35), r, "pipe", (20, 12, 7)[k.d])
    for x in (-.45, -.18, .18, .45):
        rod(k, (x - .014, 0, .35), (x + .014, 0, .35), .155, "pipe", (20, 12, 7)[k.d])
        if k.d == 0:
            for i in range(6): a = math.radians(30 + 60 * i); rod(k, (x - .03, math.cos(a) * .127, .35 + math.sin(a) * .127), (x + .03, math.cos(a) * .127, .35 + math.sin(a) * .127), .012, "bolt", 6)
    k.lathe([(.13, .24), (.15, .32), (.15, .42), (.10, .50), (.13, .505), (.13, .53), (.06, .54), (.045, .70), (.03, .71)], (0, 0, 0), "pipe", (20, 12, 7)[k.d]); rod(k, (0, 0, .70), (0, 0, .90), .014, "bolt", 8)
    k.tube([(math.cos(2 * math.pi * i / 28) * .19, math.sin(2 * math.pi * i / 28) * .19, .87) for i in range((28, 16, 10)[k.d])] if k.d == 0 else [(math.cos(2 * math.pi * i / 14) * .19, math.sin(2 * math.pi * i / 14) * .19, .87) for i in range(14)], .014, "wheel", closed=True); rod(k, (0, 0, .85), (0, 0, .90), .035, "wheel", 12)
    for i in range(5): a = 2 * math.pi * i / 5; k.tube([(math.cos(a) * .03, math.sin(a) * .03, .872), (math.cos(a) * .11, math.sin(a) * .11, .862), (math.cos(a) * .19, math.sin(a) * .19, .87)], .010, "wheel")
    for x in (-.32, .32): k.box((.08, .16, .26), (x, 0, .13), (0, 0, 0), "bolt", .006)
    k.solid((.95, .31, .52), (0, 0, .26)); k.solid((.38, .38, .4), (0, 0, .72))


# ================================================================ machines and panels
def dial(k, c, r, turn, face="face", rim="trim", needle=-30):
    with moved(k, c, turn): k.lathe([(r, 0), (r, .012), (r * .88, .016), (r * .86, .010), (0, .010)], (0, 0, 0), rim, (18, 10, 6)[k.d]); k.lathe([(r * .84, .0105), (0, .0115)], (0, 0, 0), face, (18, 10, 6)[k.d]); (k.box((.004, r * 1.1, .002), (math.sin(math.radians(-needle)) * r * .3, math.cos(math.radians(needle)) * r * .3, .014), (0, 0, needle), rim, 0) if k.d == 0 else None)


def panel_wall(k):
    """Wall switchboard: steel cabinet with gauges, lamps, knife switch and conduit. Back on y 0, bottom at 0, 0.90 x 0.24 x 1.30; hang it at 0.6 m."""
    k.box((.90, .20, 1.30), (0, -.10, .65), (0, 0, 0), "body", .012)
    for x in (-.225, .225): k.box((.42, .014, 1.20), (x, -.206, .65), (0, 0, 0), "body", .005)
    k.box((.03, .03, .10), (-.04, -.224, .62), (0, 0, 0), "trim", .004)
    for i, x in enumerate((-.32, -.13, .13, .32)): dial(k, (x, -.213, 1.05), .072, (90, 0, 0), needle=(-40, 25, 60, -70)[i])
    for i in range(4): rod(k, (.10 + i * .083, -.212, .86), (.10 + i * .083, -.232, .86), .017, "trim" if i % 2 else "face", 12)
    for i in range(3): k.box((.05, .012, .09), (-.33 + i * .11, -.218, .84), (0, 0, 0), "trim", .003); k.box((.018, .03, .03), (-.33 + i * .11, -.232, .855 if i != 1 else .825), (0, 0, 0), "face", .003)
    k.box((.26, .02, .30), (.225, -.222, .56), (0, 0, 0), "trim", .004); bar(k, (.17, -.24, .52), (.17, -.33, .70), .02, .012, "face"); bar(k, (.28, -.24, .52), (.28, -.33, .70), .02, .012, "face"); rod(k, (.13, -.333, .705), (.32, -.333, .705), .014, "trim", 10)
    for i in range(6 if k.d < 2 else 0): k.box((.30, .008, .012), (-.225, -.216, .18 + i * .045), (28, 0, 0), "trim", 0)
    for x in (-.3, -.22, .3): rod(k, (x, -.10, 1.30), (x, -.10, 1.62), .018, "trim", 8)
    k.solid((.90, .22, 1.30), (0, -.11, .65))


def panel_desk(k):
    """Sloped control desk, 1.5 x 0.75 x 1.15: gauges on the upstand, buttons and levers on the slope. Operator stands at -y."""
    P = "body"; k.prism([(-.30, 0), (.35, 0), (.35, 1.12), (.20, 1.12), (.10, .86), (-.36, .76), (-.36, .70), (-.30, .66)], 1.5, (0, 0, 0), (0, 0, 90), P, .012)
    if k.d < 2:
        for x in (-.5, 0, .5): k.box((.44, .012, .52), (x, -.305, .34), (0, 0, 0), P, .006); k.box((.10, .02, .02), (x, -.32, .52), (0, 0, 0), "trim", .003)
    S = math.degrees(math.atan2(.10, .46)); at = lambda x, t: (x, -.36 + .46 * t, .76 + .10 * t)
    for i, x in enumerate((-.58, -.36, -.14, .14, .36, .58)): dial(k, (x, .150, .995), .068, (69, 0, 0), needle=(-50, 10, 45, -20, 70, -65)[i])
    for i in range(12 if k.d == 0 else 6 if k.d == 1 else 0): x = -.60 + i * (1.2 / (11 if k.d == 0 else 5)); p = Vector(at(x, .74)); rod(k, p, p + Vector((0, -.006, .020)), .016, "face" if i % 3 else "trim", 10)
    for i in range(4): x = -.54 + i * .16; p = Vector(at(x, .35)); k.box((.05, .16, .008), p + Vector((0, 0, .004)), (S, 0, 0), "trim", .002); y = (.04, -.03, .02, -.05)[i]; rod(k, p, p + Vector((0, y, .10)), .006, "trim", 6); k.lathe([(.0, -.016), (.013, -.010), (.016, 0), (.010, .012), (0, .016)], p + Vector((0, y, .11)), "face", 10)
    k.box((.50, .24, .010), Vector(at(.36, .36)) + Vector((0, 0, .006)), (S, 0, 0), "trim", .003); k.box((.44, .19, .006), Vector(at(.36, .36)) + Vector((0, 0, .013)), (S, 0, 0), "face", .001)
    k.solid((1.5, .66, .80), (0, .0, .40)); k.solid((1.5, .2, .35), (0, .25, .95))


def panel_locker(k):
    """Free-standing switch cubicle, 0.80 x 0.60 x 2.0, one door with vents, handle, meters and warning plate."""
    k.box((.80, .58, 1.92), (0, .01, 1.04), (0, 0, 0), "body", .012); k.box((.76, .54, .08), (0, .01, .04), (0, 0, 0), "trim", .004); k.box((.74, .016, 1.82), (0, -.284, 1.05), (0, 0, 0), "body", .006); k.box((.03, .03, .20), (.31, -.30, 1.05), (0, 0, 0), "trim", .005)
    for i, x in enumerate((-.2, 0, .2)): dial(k, (x, -.292, 1.72), .062, (90, 0, 0), needle=(-35, 20, 50)[i])
    for i in range(3): rod(k, (-.2 + .2 * i, -.29, 1.56), (-.2 + .2 * i, -.31, 1.56), .017, "face" if i != 1 else "trim", 12)
    if k.d < 2:
        for z0 in (.25, .45): [k.box((.40, .010, .016), (0, -.294, z0 + i * .03), (25, 0, 0), "trim", 0) for i in range(5)]
        for z in (.35, 1.05, 1.75): rod(k, (-.385, -.29, z - .05), (-.385, -.29, z + .05), .010, "trim", 8)
    k.prism([(-.10, 0), (.10, 0), (0, .17)], .004, (0, -.294, 1.22), (0, 0, 0), "sign", .001); k.solid((.80, .60, 2.0), (0, 0, 1.0))


def generator_diesel(k):
    """Skid-mounted set, 2.3 (x) x 0.9 x 1.45: engine, radiator, alternator, exhaust with silencer, control box."""
    B, T = "body", "trim"
    for s in (-1, 1): k.box((2.3, .10, .14), (0, s * .34, .07), (0, 0, 0), T, .008); k.box((.10, .78, .10), (s * .95, 0, .17), (0, 0, 0), T, .008)
    k.box((.95, .44, .34), (.10, 0, .44), (0, 0, 0), B, .03); k.box((.90, .34, .34), (.10, 0, .76), (0, 0, 0), B, .02); k.box((.92, .26, .09), (.10, 0, .97), (0, 0, 0), B, .025)
    for i in range((4, 4, 2)[k.d]): x = -.24 + .225 * i; k.box((.17, .22, .05), (x, 0, 1.03), (0, 0, 0), T, .012); k.tube([(x, -.17, .86), (x, -.25, .86), (x, -.25, .93)], .028, "steel"); k.tube([(x, .10, 1.03), (x, .22, .98), (x, .22, .70)], .008, "steel", sides=(6, 4, 3)[k.d])
    rod(k, (-.32, -.25, .93), (.52, -.25, .93), .042, "steel"); k.tube([(.30, -.25, .93), (.30, -.25, 1.18), (.30, -.18, 1.25), (.30, 0, 1.28)], .035, "steel"); rod(k, (-.35, 0, 1.30), (.32, 0, 1.30), .088, "steel"); k.tube([(-.35, 0, 1.30), (-.52, 0, 1.30), (-.56, 0, 1.36), (-.56, 0, 1.47)], .034, "steel")
    k.box((.13, .72, .88), (.86, 0, .68), (0, 0, 0), T, .015); k.box((.02, .60, .70), (.935, 0, .68), (0, 0, 0), "steel", .003)
    for i in range((14, 6, 0)[k.d]): k.box((.012, .60, .010), (.95, 0, .36 + i * .64 / (13 if k.d == 0 else 5)), (0, 0, 0), T, 0)
    rod(k, (.62, 0, .72), (.78, 0, .72), .035, "steel")
    for i in range(6 if k.d < 2 else 0): a = 60 * i; k.box((.012, .27, .09), (.75, math.cos(math.radians(a)) * .15, .72 + math.sin(math.radians(a)) * .15), (a, 24, 0), T, .002)
    k.lathe([(.20, -1.02), (.25, -1.0), (.25, -.52), (.21, -.46), (.21, -.38)], (0, 0, .52), B, (24, 14, 8)[k.d], (0, 90, 0)); k.box((.32, .30, .34), (-.76, 0, .93), (0, 0, 0), B, .012); dial(k, (-.84, -.152, .99), .042, (90, 0, 0), "steel"); dial(k, (-.70, -.152, .99), .042, (90, 0, 0), "steel", needle=40); k.box((.20, .01, .06), (-.77, -.155, .87), (0, 0, 0), T, .002)
    rod(k, (.05, .22, .40), (.05, .34, .40), .055, T); rod(k, (.05, .28, .30), (.05, .28, .52), .055, T); k.solid((2.3, .80, 1.05), (0, 0, .55)); k.solid((1.0, .4, .4), (-.05, 0, 1.2))


def generator_portable(k):
    """Petrol generator in a tube frame, 0.62 x 0.46 x 0.48."""
    r = .014
    for s in (-1, 1): k.tube([(-.29, s * .21, .03), (.29, s * .21, .03), (.31, s * .21, .06), (.31, s * .21, .44), (.29, s * .21, .47), (-.29, s * .21, .47), (-.31, s * .21, .44), (-.31, s * .21, .06)], r, "trim", closed=True); [rod(k, (s * .25, t * .21, 0), (s * .25, t * .21, .03), .022, "trim", 10) for t in (-1, 1)]
    for x, z in ((-.31, .12), (.31, .12), (-.29, .47), (.29, .47)): rod(k, (x, -.21, z), (x, .21, z), r, "trim", 8)
    k.box((.50, .34, .11), (0, 0, .405), (0, 0, 0), "body", .035); k.lathe([(.035, 0), (.035, .02), (.02, .026), (0, .026)], (.08, 0, .46), "trim", 14); k.box((.23, .26, .24), (-.12, 0, .20), (0, 0, 0), "steel", .02)
    for i in range((6, 3, 0)[k.d]): k.box((.24, .28, .006), (-.12, 0, .11 + i * .034), (0, 0, 0), "steel", 0)
    rod(k, (.0, 0, .19), (.26, 0, .19), .115, "steel"); k.box((.20, .05, .16), (.14, -.19, .24), (0, 0, 0), "trim", .006); k.box((.17, .008, .13), (.14, -.217, .24), (0, 0, 0), "body", .002)
    for x in (.09, .19): rod(k, (x, -.215, .22), (x, -.228, .22), .022, "trim", 12)
    rod(k, (-.10, .14, .28), (.12, .14, .28), .048, "steel"); k.solid((.64, .44, .48), (0, 0, .24))


def water_tank_steel(k):
    """Riveted steel tank on a timber stand, 1.2 across, 2.35 high with stand, tap to -y."""
    r = .60; z = .75; n = (32, 18, 10)[k.d]; k.lathe([(r, 0), (r + .008, .01), (r + .008, .05), (r, .06), (r, .72), (r + .006, .73), (r + .006, .79), (r, .80), (r, 1.42), (r + .02, 1.44), (r + .02, 1.47), (r - .05, 1.50), (.14, 1.60), (.14, 1.63), (0, 1.635)], (0, 0, z), "steel", n)
    if k.d == 0:
        for zz in (.03, .745, .775): [k.lathe([(.008, 0), (.005, .005), (0, .006)], (math.cos(a) * (r + .007), math.sin(a) * (r + .007), z + zz), "steel", 5, (0, 90, math.degrees(a))) for a in [2 * math.pi * i / 30 for i in range(30)]]
    for s in (-1, 1):
        for t in (-1, 1): k.box((.12, .12, .60), (s * .42, t * .42, .30), (0, 0, 0), "wood", .008)
        k.box((1.1, .09, .11), (0, s * .42, .605), (0, 0, 0), "wood", .006); bar(k, (-.42, s * .50, .08), (.42, s * .50, .52), .03, .09, "wood")
    for i in range(7): k.box((.15, 1.15, .045), (-.48 + i * .16, 0, .725 - .04), (0, 0, 0), "wood", .005)
    k.tube([(0, -r + .01, z + .10), (0, -r - .12, z + .10), (0, -r - .15, z + .07), (0, -r - .15, z + .02)], .017, "tap"); k.box((.07, .012, .012), (0, -r - .08, z + .145), (0, 0, 0), "tap", .003); rod(k, (0, -r - .08, z + .10), (0, -r - .08, z + .14), .007, "tap", 6)
    k.solid((1.1, 1.1, .72), (0, 0, .36)); k.solid((.95, .95, 1.6), (0, 0, 1.55)); k.solid((.95, .95, 1.6), (0, 0, 1.55), (0, 0, 45))


def water_tank_poly(k):
    """Ribbed plastic water tank, 1.45 across, 1.6 high."""
    r = .72; p = [(r - .03, 0), (r, .03)]
    for i in range(6): z = .10 + i * .20; p += [(r, z), (r - .022, z + .025), (r - .022, z + .075), (r, z + .10)]
    p += [(r, 1.30), (r - .05, 1.38), (.24, 1.52), (.24, 1.50), (.235, 1.58), (.20, 1.60), (0, 1.605)]; k.lathe(p if k.d < 2 else [(r, 0), (r, 1.3), (.24, 1.55), (0, 1.6)], (0, 0, 0), "body", (36, 18, 10)[k.d]); ring(k, [(.24, 0), (.255, 0), (.255, .05), (.24, .05)], (0, 0, 1.53), "trim")
    k.tube([(.20, -r + .02, .10), (.20, -r - .09, .10), (.20, -r - .11, .08), (.20, -r - .11, .03)], .024, "trim"); k.solid((1.32, 1.0, 1.45), (0, 0, .72)); k.solid((1.0, 1.32, 1.45), (0, 0, .72))


def jerry_can(k):
    """20 l can with three handles and pressed cross ribs."""
    k.box((.345, .165, .43), (0, 0, .215), (0, 0, 0), "body", .03)
    for s in (-1, 1): bar(k, (-.115, s * .083, .08), (.115, s * .083, .33), .012, .022, "body"); bar(k, (.115, s * .083, .08), (-.115, s * .083, .33), .012, .022, "body")
    for y in (-.045, 0, .045): k.tube([(-.08, y, .425), (-.075, y, .465), (.07, y, .465), (.075, y, .425)], .0085, "body")
    with moved(k, (.125, 0, .425), (0, 28, 0)): rod(k, (0, 0, 0), (0, 0, .045), .027, "trim"); k.box((.065, .03, .012), (0, 0, .05), (0, 0, 0), "trim", .003)
    k.solid((.345, .165, .47), (0, 0, .235))


def satellite_dish(k):
    """Ground dish 1.8 m across on a post, looking to -y and up 38 degrees."""
    n = (30, 16, 10)[k.d]
    with moved(k, (0, 0, 1.45), (52, 0, 0)):
        k.sheet(lambda u, v: (math.cos(2 * math.pi * u) * .9 * (.02 + .98 * v), math.sin(2 * math.pi * u) * .9 * (.02 + .98 * v), .02 + .26 * (.02 + .98 * v) ** 2), n, 7, "dish", .008); k.tube([(math.cos(2 * math.pi * i / n) * .9, math.sin(2 * math.pi * i / n) * .9, .28) for i in range(n)], .012, "dish", closed=True)
        for i in range(3): a = 2 * math.pi * i / 3 + .5; rod(k, (math.cos(a) * .88, math.sin(a) * .88, .27), (math.cos(a) * .04, math.sin(a) * .04, .92), .010, "frame", 6)
        rod(k, (0, 0, .82), (0, 0, 1.0), .05, "frame", 14, .035)
        for i in range((8, 4, 0)[k.d]): a = 2 * math.pi * i / 8; bar(k, (math.cos(a) * .08, math.sin(a) * .08, -.05), (math.cos(a) * .72, math.sin(a) * .72, .15), .012, .035, "frame")
        rod(k, (0, 0, -.14), (0, 0, .02), .12, "frame")
    rod(k, (0, .10, 0), (0, .10, 1.32), .055, "frame"); k.box((.46, .46, .02), (0, .10, .01), (0, 0, 0), "frame", .003); k.box((.20, .24, .16), (0, .10, 1.38), (0, 0, 0), "frame", .01); bar(k, (0, .16, .85), (0, .42, 1.55), .04, .04, "frame"); k.box((.22, .10, .28), (0, .0, .72), (0, 0, 0), "dish", .008); k.tube([(.05, -.02, .60), (.06, -.02, .3), (.03, .03, .05)], .008, "frame", sides=5)
    k.solid((.46, .46, 1.4), (0, .1, .7)); k.solid((1.3, .5, 1.1), (0, 0, 1.5), (-38, 0, 0))


def radio_old(k):
    """Wooden table wireless with cloth front, dial and two knobs, 0.46 x 0.22 x 0.31."""
    a = [(-.23, 0), (.23, 0), (.23, .23)] + [(math.cos(t) * .08 + .15, math.sin(t) * .08 + .23) for t in (.4, .8, 1.2)] + [(.15, .31), (-.15, .31)] + [(-math.cos(t) * .08 - .15, math.sin(t) * .08 + .23) for t in (1.2, .8, .4)] + [(-.23, .23)]
    k.prism(a, .21, (0, .0, .008), (0, 0, 0), "case", .007); k.box((.19, .01, .20), (-.10, -.107, .165), (0, 0, 0), "cloth", .003); k.box((.15, .012, .07), (.11, -.107, .22), (0, 0, 0), "face", .004); k.box((.002, .003, .06), (.135, -.114, .22), (0, 0, 0), "knob", 0)
    for i in range(3): k.box((.012, .016, .20), (-.155 + i * .055, -.110, .165), (0, 0, 0), "case", .003)
    for x in (.06, .16): k.lathe([(.022, 0), (.020, .018), (.016, .022), (0, .022)], (x, -.105, .10), "knob", (18, 10, 6)[k.d], (90, 0, 0))
    k.solid((.46, .22, .32), (0, 0, .16))


def radio_set(k):
    """Field receiver: steel case, dials, switches, headphones and a hand microphone, 0.56 x 0.34 x 0.32."""
    k.box((.52, .30, .30), (0, 0, .165), (0, 0, 0), "case", .012); k.box((.49, .012, .27), (0, -.154, .165), (0, 0, 0), "knob", .004); dial(k, (-.13, -.160, .20), .075, (90, 0, 0), needle=25); dial(k, (.10, -.160, .235), .038, (90, 0, 0)); dial(k, (.19, -.160, .235), .038, (90, 0, 0), needle=50)
    for x in (.05, .12, .19): k.lathe([(.017, 0), (.015, .016), (0, .018)], (x, -.160, .15), "case", 12, (90, 0, 0))
    for i in range(5): k.box((.006, .018, .016), (.03 + i * .042, -.168, .085), (25 if i % 2 else -25, 0, 0), "case", .001)
    for s in (-1, 1): k.tube([(s * .262, -.06, .20), (s * .295, -.06, .20), (s * .295, .06, .20), (s * .262, .06, .20)], .006, "knob"); k.box((.02, .28, .015), (s * .2, 0, .0075), (0, 0, 0), "knob", .002)
    k.tube([(-.08, .02, .33), (-.075, .02, .40), (0, .02, .43), (.075, .02, .40), (.08, .02, .33)], .006, "knob", flat=.5); [k.lathe([(.036, -.012), (.038, 0), (.030, .014), (0, .014)], (s * .085, .02, .352), "knob", 14, (0, 90 * s, 0)) for s in (-1, 1)]
    k.tube([(-.085, .0, .33), (-.16, -.06, .322), (-.24, -.18, .30), (-.26, -.24, .02), (-.10, -.26, .008)], .003, "knob", sides=4); k.solid((.54, .32, .34), (0, 0, .17))


HY = {"gold": {"hay": "weave_hay", "string": "canvas_jute"}, "pale": {"hay": "weave_natural", "string": "canvas_navy"}}
make("hay_bale", hay_bale, HY, surface="wood"); make("hay_round", hay_round, HY); make("hay_loose", hay_loose, {"gold": {"hay": "weave_hay"}, "pale": {"hay": "weave_natural"}})
make("trough_feed", trough_feed, {"grey": {"wood": "wood_grey", "trim": "wood_dark", "fill": "weave_hay"}, "teak": {"wood": "wood_teak", "trim": "wood_honey", "fill": "weave_hay"}, "barn": {"wood": "wood_barn", "trim": "wood_grey", "fill": "weave_hay"}})
make("trough_tin", trough_steel, {"steel": {"steel": "metal_steel", "water": "plastic_navy"}, "rust": {"steel": "metal_rust", "water": "plastic_navy"}, "green": {"steel": "metal_green", "water": "plastic_navy"}}, surface="metal")
make("milk_can", milk_churn, {"steel": {"steel": "metal_steel", "band": "metal_grey"}, "rust": {"steel": "metal_rust", "band": "metal_iron"}, "sky": {"steel": "metal_sky", "band": "metal_steel"}, "red": {"steel": "metal_red", "band": "metal_steel"}}, surface="metal")
make("bucket_tin", bucket_tin, {"steel": {"steel": "metal_steel", "rim": "metal_iron"}, "rust": {"steel": "metal_rust", "rim": "metal_iron"}, "navy": {"steel": "metal_navy", "rim": "metal_steel"}, "red": {"steel": "metal_red", "rim": "metal_iron"}}, surface="metal"); make("bucket_wood", bucket_wood, {c: {"wood": v["wood"], "hoop": v["hoop"]} for c, v in BR.items()})
MC = {"rust": {"body": "metal_rust", "frame": "metal_iron", "wheel": "metal_steel", "ore": "rock", "dirt": "dirt"}, "olive": {"body": "metal_olive", "frame": "metal_iron", "wheel": "metal_rust", "ore": "rock", "dirt": "dirt"}, "grey": {"body": "metal_grey", "frame": "metal_rust", "wheel": "metal_steel", "ore": "rock", "dirt": "dirt"}}
make("minecart_empty", minecart_empty, MC, surface="metal"); make("minecart_full", minecart_full, MC, surface="metal"); make("minecart_tipped", minecart_tipped, MC, surface="metal")
make("pit_prop", pit_prop, L3); make("prop_stack", prop_stack, L3)
make("rock_drill", rock_drill, {"yellow": {"body": "metal_yellow", "steel": "metal_steel", "rubber": "plastic_black"}, "red": {"body": "metal_red", "steel": "metal_steel", "rubber": "plastic_black"}, "grey": {"body": "metal_grey", "steel": "metal_rust", "rubber": "plastic_black"}}, surface="metal")
make("dynamite_crate", dynamite_crate, {"teak": {"wood": "wood_teak", "stick": "canvas_red", "fuse": "canvas_white"}, "grey": {"wood": "wood_grey", "stick": "canvas_brown", "fuse": "canvas_white"}, "pale": {"wood": "wood_pale", "stick": "canvas_sand", "fuse": "canvas_black"}})
make("blasting_box", blasting_box, {"teak": {"wood": "wood_teak", "metal": "metal_brass", "wire": "plastic_red"}, "dark": {"wood": "wood_dark", "metal": "metal_iron", "wire": "plastic_black"}, "red": {"wood": "paint_red", "metal": "metal_iron", "wire": "plastic_black"}})
OR = {"rock": {"ore": "rock"}, "dark": {"ore": "rock_dark"}}
make("ore_heap", ore_heap, OR, surface="rock"); make("ore_heap_wide", ore_heap_wide, OR, surface="rock")
make("rail_buffer", rail_buffer, {"dark": {"wood": "wood_dark", "metal": "metal_rust"}, "red": {"wood": "paint_red", "metal": "metal_iron"}, "grey": {"wood": "wood_grey", "metal": "metal_rust"}})
make("valve_wheel", valve_wheel, {"grey": {"pipe": "metal_grey", "wheel": "metal_red", "bolt": "metal_iron"}, "green": {"pipe": "metal_green", "wheel": "metal_black", "bolt": "metal_iron"}, "rust": {"pipe": "metal_rust", "wheel": "metal_iron", "bolt": "metal_grey"}, "sky": {"pipe": "metal_sky", "wheel": "metal_red", "bolt": "metal_steel"}}, surface="metal")
PN = {"grey": {"body": "metal_grey", "trim": "metal_black", "face": "plastic_white", "sign": "metal_yellow"}, "foam": {"body": "metal_foam", "trim": "metal_black", "face": "plastic_butter", "sign": "metal_yellow"}, "olive": {"body": "metal_olive", "trim": "metal_black", "face": "plastic_white", "sign": "metal_yellow"}, "sand": {"body": "metal_sand", "trim": "metal_iron", "face": "plastic_white", "sign": "metal_red"}}
make("panel_wall", panel_wall, PN, surface="metal"); make("panel_desk", panel_desk, PN, surface="metal"); make("panel_locker", panel_locker, PN, surface="metal")
GN = {"olive": {"body": "metal_olive", "trim": "metal_iron", "steel": "metal_steel"}, "yellow": {"body": "metal_yellow", "trim": "metal_black", "steel": "metal_grey"}, "red": {"body": "metal_red", "trim": "metal_black", "steel": "metal_steel"}, "sky": {"body": "metal_sky", "trim": "metal_iron", "steel": "metal_rust"}}
make("generator_diesel", generator_diesel, GN, surface="metal"); make("generator_portable", generator_portable, GN, surface="metal")
make("water_tank_steel", water_tank_steel, {"steel": {"steel": "metal_steel", "wood": "wood_grey", "tap": "metal_brass"}, "rust": {"steel": "metal_rust", "wood": "wood_dark", "tap": "metal_iron"}, "green": {"steel": "metal_green", "wood": "wood_teak", "tap": "metal_brass"}}, surface="metal")
make("water_tank_poly", water_tank_poly, {"green": {"body": "plastic_green", "trim": "plastic_black"}, "sand": {"body": "plastic_sand", "trim": "plastic_black"}, "black": {"body": "plastic_black", "trim": "plastic_grey"}, "white": {"body": "plastic_white", "trim": "plastic_black"}})
make("jerry_can", jerry_can, {"olive": {"body": "metal_olive", "trim": "metal_iron"}, "red": {"body": "metal_red", "trim": "metal_black"}, "sky": {"body": "metal_sky", "trim": "metal_black"}, "rust": {"body": "metal_rust", "trim": "metal_iron"}}, surface="metal")
make("satellite_dish", satellite_dish, {"white": {"dish": "metal_white", "frame": "metal_grey"}, "grey": {"dish": "metal_grey", "frame": "metal_rust"}, "sand": {"dish": "metal_sand", "frame": "metal_iron"}}, surface="metal")
make("radio_old", radio_old, {"dark": {"case": "wood_dark", "cloth": "weave_natural", "face": "plastic_butter", "knob": "metal_brass"}, "teak": {"case": "wood_teak", "cloth": "weave_brown", "face": "plastic_white", "knob": "plastic_black"}, "cream": {"case": "plastic_sand", "cloth": "weave_brown", "face": "plastic_foam", "knob": "metal_brass"}})
make("radio_set", radio_set, {"olive": {"case": "metal_olive", "knob": "metal_black", "trim": "metal_steel", "face": "plastic_white"}, "grey": {"case": "metal_grey", "knob": "metal_black", "trim": "metal_steel", "face": "plastic_butter"}}, surface="metal")


# ================================================================ benches, chests, stoves
def workbench_timber(k):
    """Heavy joiner's bench, 1.7 x 0.65 x 0.88: vice at the left front, shelf below with a box, tools on top."""
    L, W = 1.7, .65
    for i in range(4): lite(k, (L, W / 4 - .004, .06), (0, (i - 1.5) * W / 4, .85), (0, 0, 0), "top", .006)
    for s in (-1, 1):
        for t in (-1, 1): lite(k, (.09, .09, .82), (s * .70, t * .25, .41), (0, 0, 0), "top", .006)
        lite(k, (.05, .42, .10), (s * .70, 0, .72)); lite(k, (.05, .42, .08), (s * .70, 0, .22))
    for t in (-1, 1): lite(k, (1.32, .04, .12), (0, t * .25, .75), (0, 0, 0), "top")
    for i in range(3): lite(k, (1.46, .145, .022), (0, -.155 + i * .155, .27), (0, 0, 0), "top")
    k.box((.30, .055, .20), (-.52, -.365, .79), (0, 0, 0), "top", .01); rod(k, (-.52, -.39, .72), (-.52, -.45, .72), .02, "steel", 10); rod(k, (-.63, -.435, .72), (-.41, -.435, .72), .008, "steel", 8)
    lite(k, (.42, .26, .18), (.35, .02, .37), (0, 0, 4), "top"); k.box((.23, .055, .05), (.18, .10, .905), (0, 0, 24), "steel", .006); k.box((.05, .055, .07), (.10, .065, .94), (0, 0, 24), "top", .008)
    with moved(k, (.55, -.08, .895), (0, 90, 70)): k.tube([(0, 0, -.13), (0, 0, .13)], .013, "top"); k.box((.03, .10, .03), (0, 0, .125), (0, 0, 0), "steel", .006)
    rod(k, (-.10, .17, .88), (-.10, .17, .99), .045, "tin", 14); [rod(k, (-.10 + .015 * i, .17, .95), (-.10 + .035 * i, .17 + .02 * (i % 2), 1.08), .006, "steel", 6) for i in (-1, 0, 1)]
    k.solid((L, W, .08), (0, 0, .84)); k.solid((1.5, .55, .8), (0, 0, .4))


def workbench_steel(k):
    """Workshop bench on angle legs, 1.8 x 0.70 x 0.90 with a drawer unit, a bench vice and a back rail."""
    L, W = 1.8, .70; k.box((L, W, .05), (0, 0, .875), (0, 0, 0), "top", .006); k.box((L, .02, .10), (0, W / 2 - .01, .95), (0, 0, 0), "frame", .003)
    for s in (-1, 1):
        for t in (-1, 1): k.box((.05, .05, .85), (s * .85, t * .30, .425), (0, 0, 0), "frame", .004)
        k.box((.035, .56, .04), (s * .85, 0, .20), (0, 0, 0), "frame", .003); k.box((.035, .56, .05), (s * .85, 0, .82), (0, 0, 0), "frame", .003)
    for t in (-1, 1): k.box((1.66, .035, .05), (0, t * .30, .82), (0, 0, 0), "frame", .003)
    k.box((1.66, .58, .015), (0, 0, .21), (0, 0, 0), "frame", 0); k.box((.42, .56, .46), (.58, 0, .57), (0, 0, 0), "body", .006)
    for i in range(3): k.box((.39, .012, .135), (.58, -.284, .415 + i * .15), (0, 0, 0), "body", .004); k.box((.14, .018, .018), (.58, -.298, .45 + i * .15), (0, 0, 0), "frame", .004)
    k.box((.16, .16, .03), (-.55, -.22, .915), (0, 0, 0), "body", .006); k.box((.10, .10, .09), (-.55, -.20, .97), (0, 0, 0), "body", .012); k.box((.17, .05, .10), (-.55, -.20, 1.04), (0, 0, 0), "body", .01); k.box((.17, .05, .10), (-.55, -.31, 1.04), (0, 0, 0), "body", .01); rod(k, (-.55, -.33, 1.01), (-.55, -.42, 1.01), .014, "frame", 10); rod(k, (-.64, -.41, 1.01), (-.46, -.41, 1.01), .007, "frame", 8)
    k.box((.40, .20, .16), (-.35, .08, .30), (0, 0, 8), "body", .012); rod(k, (.05, .14, .90), (.05, .14, 1.02), .055, "body", 14); k.solid((L, W, .06), (0, 0, .87)); k.solid((1.7, .6, .84), (0, 0, .42))


def lid_arc(k, w, d, z, h, mat, t=.022, open_=0):
    n = (8, 5, 3)[k.d]; k.sheet(lambda u, v: ((u - .5) * w, -math.cos(math.pi * v) * d / 2, z + math.sin(math.pi * v) * h), 1, n * 1, mat, t, sharp=30)
    for s in (-1, 1): k.prism([(-math.cos(math.pi * i / n) * d / 2, math.sin(math.pi * i / n) * h) for i in range(n + 1)], .02, (s * (w / 2 - .01), 0, z), (0, 0, 90), mat, 0)


def chest_plank(k):
    """Travelling chest with a rounded lid, iron bands and rope handles, 0.85 x 0.50 x 0.56."""
    w, d = .85, .50
    for i in range(3):
        for s in (-1, 1): lite(k, (w, .022, .115), (0, s * (d / 2 - .011), .06 + i * .118), (0, 0, 0), "wood", .004); lite(k, (.022, d - .045, .115), (s * (w / 2 - .011), 0, .06 + i * .118), (0, 0, 0), "wood", .004)
    lid_arc(k, w + .01, d + .01, .362, .185, "wood")
    for x in (-.30, .30):
        k.box((.05, .006, .36), (x, -d / 2 - .002, .18), (0, 0, 0), "iron", .001); n = (10, 6, 4)[k.d]; k.sheet(lambda u, v, x=x: (x + (u - .5) * .05, -math.cos(math.pi * v) * (d / 2 + .013), .362 + math.sin(math.pi * v) * .20), 1, n * (1, 2, 4)[k.d], "iron", .005)
        if k.d == 0: [rod(k, (x, -d / 2 - .004, z), (x, -d / 2 - .011, z), .009, "iron", 8) for z in (.05, .18, .31)]
    k.box((.13, .008, .12), (0, -d / 2 - .003, .33), (0, 0, 0), "iron", .003); k.box((.05, .022, .09), (0, -d / 2 - .014, .335), (0, 0, 0), "iron", .005); rod(k, (0, -d / 2 - .024, .315), (0, -d / 2 - .028, .315), .008, "rope", 8)
    for s in (-1, 1): k.tube([(s * (w / 2 + .002), -.09, .27), (s * (w / 2 + .03), -.07, .22), (s * (w / 2 + .035), 0, .20), (s * (w / 2 + .03), .07, .22), (s * (w / 2 + .002), .09, .27)], .011, "rope")
    k.solid((w, d, .55), (0, 0, .275))


def chest_iron(k):
    """Flat-lidded strongbox with straps, studs and a padlock, 0.72 x 0.45 x 0.42."""
    w, d, h = .72, .45, .33; k.box((w, d, h), (0, 0, h / 2 + .02), (0, 0, 0), "body", .008); k.box((w + .02, d + .02, .07), (0, 0, h + .058), (0, 0, 0), "body", .012)
    for x in (-.24, 0, .24): k.box((.045, d + .032, .012), (x, 0, h + .096), (0, 0, 0), "iron", .003); [k.box((.045, .008, h + .07), (x, s * (d / 2 + .012), h / 2 + .055), (0, 0, 0), "iron", .002) for s in (-1, 1)]
    for z in (.05, .31): [k.box((w + .008, .007, .035), (0, s * (d / 2 + .002), z), (0, 0, 0), "iron", .002) for s in (-1, 1)]; [k.box((.007, d + .008, .035), (s * (w / 2 + .002), 0, z), (0, 0, 0), "iron", .002) for s in (-1, 1)]
    if k.d == 0:
        for x in (-.24, 0, .24): [k.lathe([(.011, 0), (.008, .006), (0, .008)], (x, -d / 2 - .015, z), "iron", 8, (90, 0, 0)) for z in (.06, .14, .22, .40)]
    k.box((.07, .025, .06), (0, -d / 2 - .035, .25), (0, 0, 0), "lock", .008); k.tube([(-.02, -d / 2 - .035, .28), (-.02, -d / 2 - .035, .315), (0, -d / 2 - .035, .33), (.02, -d / 2 - .035, .315), (.02, -d / 2 - .035, .28)], .006, "lock"); [k.box((.07, .07, .025), (s * .3, t * .17, .0125), (0, 0, 0), "iron", .004) for s in (-1, 1) for t in (-1, 1)]
    for s in (-1, 1): k.tube([(s * (w / 2 + .004), -.07, .25), (s * (w / 2 + .03), -.06, .19), (s * (w / 2 + .03), .06, .19), (s * (w / 2 + .004), .07, .25)], .008, "iron")
    k.solid((w, d, .42), (0, 0, .21))


def pipe_foot(k, z, r=.075): ring(k, [(r, 0), (r + .014, 0), (r + .014, .03), (r, .03)], (0, .04, z), "iron", sides=(18, 10, 6)[k.d]); k.lathe([(r, 0), (r, .20)], (0, .04, z - .01), "iron", (18, 10, 6)[k.d])


def stove_box(k):
    """Cast box stove, 0.52 x 0.70 x 0.82, door to -y. Flue collar at y +0.04, top 1.00: put stove_pipe on it."""
    k.box((.46, .62, .44), (0, .02, .50), (0, 0, 0), "body", .03); k.box((.53, .70, .035), (0, .01, .74), (0, 0, 0), "body", .012); k.box((.51, .68, .03), (0, .01, .265), (0, 0, 0), "body", .01)
    for s in (-1, 1):
        for t in (-1, 1): k.tube([(s * .20, .02 + t * .27, .27), (s * .25, .02 + t * .30, .15), (s * .225, .02 + t * .30, .02), (s * .26, .02 + t * .33, .008)], [.030, .026, .018, .022], "body")
        k.box((.012, .42, .26), (s * .234, .02, .50), (0, 0, 0), "body", .006)
    k.box((.30, .025, .27), (0, -.300, .53), (0, 0, 0), "iron", .01); k.box((.20, .010, .12), (0, -.315, .56), (0, 0, 0), "glow", .002)
    for i in range(3): k.box((.010, .014, .12), (-.05 + .05 * i, -.319, .56), (0, 0, 0), "iron", .001)
    k.tube([(.12, -.31, .47), (.12, -.36, .47), (.07, -.365, .47)], .008, "nickel"); k.box((.30, .06, .02), (0, -.33, .30), (0, 0, 0), "iron", .004); k.box((.10, .012, .03), (0, -.302, .345), (0, 0, 0), "nickel", .003)
    ring(k, [(.075, 0), (.085, 0), (.085, .012), (.075, .012)], (-.12, -.16, .757), "iron"); pipe_foot(k, .757); k.solid((.52, .70, .78), (0, .01, .39))


def stove_potbelly(k):
    """Round potbelly stove, 0.56 across, 0.92 high, door to -y. Flue collar at y +0.04, top 1.09."""
    k.lathe([(.18, .16), (.19, .20), (.185, .27), (.235, .34), (.262, .45), (.250, .57), (.205, .66), (.195, .69), (.24, .70), (.24, .725), (.17, .735), (.17, .80), (.20, .81), (.20, .84), (.09, .86), (0, .86)], (0, .04, 0), "body", (30, 16, 9)[k.d])
    for a in (45, 135, 225, 315): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); k.tube([(c * .17, .04 + s * .17, .20), (c * .25, .04 + s * .25, .12), (c * .22, .04 + s * .22, .03), (c * .27, .04 + s * .27, .008)], [.028, .024, .017, .022], "body")
    ring(k, [(.262, -.012), (.275, -.008), (.275, .008), (.262, .012)], (0, .04, .45), "nickel"); k.box((.17, .05, .17), (0, -.205, .47), (0, 0, 0), "iron", .012); k.box((.10, .012, .07), (0, -.232, .49), (0, 0, 0), "glow", .002)
    for i in range(3): k.box((.008, .016, .07), (-.025 + .025 * i, -.236, .49), (0, 0, 0), "iron", .001)
    k.tube([(.06, -.23, .43), (.06, -.275, .43), (.03, -.28, .43)], .007, "nickel"); k.box((.15, .05, .07), (0, -.155, .235), (0, 0, 0), "iron", .008); pipe_foot(k, .85, .07); k.solid((.46, .48, .88), (0, .04, .44))


def stove_cook(k):
    """Wood range, 0.95 x 0.62 x 0.86 with splashback shelf to 1.35: oven right, fire left. Flue collar at y +0.20, x -0.30, top 1.05."""
    k.box((.90, .56, .64), (0, 0, .48), (0, 0, 0), "body", .012); k.box((.97, .63, .035), (0, -.01, .82), (0, 0, 0), "iron", .008); k.box((.92, .58, .03), (0, 0, .155), (0, 0, 0), "nickel", .006)
    for s in (-1, 1):
        for t in (-1, 1): k.tube([(s * .40, t * .22, .16), (s * .43, t * .24, .08), (s * .42, t * .24, .006)], [.028, .02, .025], "nickel")
    k.box((.44, .02, .40), (.20, -.288, .48), (0, 0, 0), "body", .008); k.box((.30, .02, .22), (-.24, -.288, .60), (0, 0, 0), "body", .008); k.box((.30, .02, .12), (-.24, -.288, .36), (0, 0, 0), "body", .006); k.box((.2, .008, .045), (-.24, -.30, .635), (0, 0, 0), "glow", .001)
    rod(k, (.02, -.325, .65), (.38, -.325, .65), .010, "nickel", 10); [k.box((.012, .035, .02), (x, -.31, .65), (0, 0, 0), "nickel", .002) for x in (.04, .36)]; rod(k, (-.44, -.345, .775), (.44, -.345, .775), .011, "nickel", 10); [k.box((.014, .05, .02), (x, -.325, .775), (0, 0, 0), "nickel", .002) for x in (-.42, .42)]; rod(k, (-.13, -.31, .60), (-.13, -.31, .68), .008, "nickel", 8)
    for x, y in ((-.27, -.14), (-.27, .12), (.05, -.12), (.05, .13)): k.lathe([(.10, 0), (.10, .004), (.095, .006), (0, .006)], (x, y, .8375), "iron", (22, 12, 7)[k.d]) if not (x < 0 and y > 0) else None
    k.box((.95, .02, .52), (0, .29, 1.09), (0, 0, 0), "body", .005); k.box((.95, .19, .025), (0, .20, 1.33), (0, 0, 0), "nickel", .005)
    with moved(k, (-.30, .12, 0)): k.lathe([(.072, 0), (.072, .22)], (0, .04, .835), "iron", (18, 10, 6)[k.d])
    k.solid((.95, .62, .84), (0, 0, .42)); k.solid((.95, .2, .5), (0, .2, 1.1))


def stove_pipe(k):
    """One metre of flue pipe with a rolled joint; stack them, 0.15 across, axis on the origin."""
    k.lathe([(.072, 0), (.072, .94), (.077, .945), (.077, 1.0), (.072, 1.0)], (0, 0, 0), "iron", (18, 10, 6)[k.d])


def stove_pipe_cap(k):
    """Flue end for outdoors: 0.45 m of pipe with a cone hat, axis on the origin."""
    k.lathe([(.072, 0), (.072, .30), (.077, .305), (.077, .32)], (0, 0, 0), "iron", (18, 10, 6)[k.d]); k.lathe([(.15, .38), (.15, .384), (.02, .45), (0, .452)], (0, 0, 0), "iron", (18, 10, 6)[k.d])
    for a in (0, 120, 240): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); bar(k, (c * .076, s * .076, .28), (c * .12, s * .12, .39), .018, .003, "iron", 0)


def fire_ring(k):
    """Camp fire place: twelve stones, ash and half-burnt logs, 1.35 m across."""
    q = random.Random(4)
    for i in range(12): a = 2 * math.pi * i / 12 + q.uniform(-.06, .06); rock(k, (math.cos(a) * .56, math.sin(a) * .56, .06), q.uniform(.12, .165), "rock", (1.1, .95, .8), i, tile=.9, sub=(2, 1, 1)[k.d])
    k.lathe([(.50, .012), (.36, .03), (.15, .055), (0, .06)], (0, 0, 0), "ash", (22, 12, 7)[k.d])
    for i in range(6): a = i * 1.047 + .3; log(k, (math.cos(a) * .40, math.sin(a) * .40, .07), (math.cos(a) * .03, math.sin(a) * .03, .36 - .03 * (i % 2)), .038, "char" if i % 2 else "bark", "char", bend=.012)
    k.solid((1.2, 1.2, .14), (0, 0, .07))


# ================================================================ water and hunting
def canoe_stand(k):
    """Open canoe, 4.4 m along x, lying keel up on two trestles; ribs and seats inside."""
    L = 4.4; n, m = 26, 10
    def hull(u, v, off=0):                                                              # v 0..1 gunwale to gunwale over the keel
        x = (2 * u - 1); w = .42 * (1 - abs(x) ** 2.6) ** .75 + .012; g = math.pi * v; y = -math.cos(g) * w; z = (.34 + .13 * abs(x) ** 3.5) * 1; r = abs(math.sin(g)) ** .62; return (x * L / 2 * (1 + .012 * r), math.copysign(abs(y) ** 1.0, y) * (1 - off), .66 + (r * (.36 + .02 * abs(x) ** 3)) * (1 - off) - .13 * abs(x) ** 3.5)
    k.sheet(lambda u, v: hull(u, v), n, m, "hull", .012, uvf=lambda u, v: (u * L, v * 1.2))
    for s in (0, 1): k.tube([hull(i / 24, s) for i in range(25)], .014, "trim", sides=(6, 4, 3)[k.d])
    k.tube([tuple(c + d for c, d in zip(hull(i / 24, .5), (0, 0, .006))) for i in range(25)], .012, "trim", sides=(6, 4, 3)[k.d])
    for x, w in ((-1.2, .33), (0, .41), (1.15, .34)): k.box((.05 if x == 0 else .22, w * 1.94, .02), (x, 0, .675), (0, 0, 0), "trim", .004)
    for x in (-1.15, 1.15):
        for s in (-1, 1): bar(k, (x - .20, s * .42, 0), (x, s * .36, .62), .05, .06, "wood", up=(0, 1, 0)); bar(k, (x + .20, s * .42, 0), (x, s * .36, .62), .05, .06, "wood", up=(0, 1, 0)); bar(k, (x - .13, s * .40, .2), (x + .13, s * .40, .2), .03, .05, "wood")
        lite(k, (.07, 1.0, .07), (x, 0, .625))
    k.solid((4.1, .75, .42), (0, 0, .82)); k.solid((2.9, .85, .6), (0, 0, .30))


def oar(k, x, y0, z0, L=2.3, mat="wood", blade="blade"):
    with grain(k, (0, 0, 1)): k.tube([(x, y0, z0), (x, y0, z0 + .12), (x, y0, z0 + .14), (x, y0, z0 + L * .72), (x, y0, z0 + L * .8)], [.016, .017, .023, .021, .018], mat)
    k.sheet(lambda u, v: (x + (u - .5) * (.05 + .10 * min(1, v * 2.4) ** .7) * (1 if v < .97 else .8), y0 + .012 * math.sin(math.pi * u), z0 + L * (.76 + .24 * v)), 4, 8, blade, .012); ring(k, [(.024, -.05), (.029, -.05), (.029, .05), (.024, .05)], (x, y0, z0 + L * .42), "band", sides=10)


def oars_leaning(k):
    """Pair of oars leaning on a wall at y +0.45, blades up, 2.3 m."""
    with moved(k, (-.10, 0, 0), (-11, 0, -4)): oar(k, 0, 0, 0)
    with moved(k, (.14, .02, 0), (-11, -5, 6)): oar(k, 0, 0, 0)
    k.solid((.4, .2, 1.6), (0, .15, .8), (-11, 0, 0))


def oar_wall(k):
    """Two crossed oars as a wall piece, 1.9 wide, 1.4 high about the origin (its middle); back on y 0."""
    for s in (-1, 1):
        with moved(k, (0, -.03 - .035 * (s > 0), 0), (0, s * 52, 0)): oar(k, 0, 0, -1.1, 2.2)
    k.box((.12, .03, .05), (0, -.015, .10), (0, 0, 0), "band", .003)


def rod_one(k, L, reel=True):
    k.tube([(0, 0, 0), (0, 0, .30), (0, 0, .34), (0, 0, L * .5), (0, -.02, L)], [.013, .013, .006, .0042, .0015], "rod", sides=(7, 5, 3)[k.d]); rod(k, (0, 0, .02), (0, 0, .13), .0155, "cork", 10); rod(k, (0, 0, .20), (0, 0, .33), .0155, "cork", 10)
    if reel: rod(k, (-.018, -.035, .165), (.018, -.035, .165), .028, "reel", 12); k.box((.008, .035, .03), (0, -.015, .165), (0, 0, 0), "reel", .001); k.tube([(.02, -.035, .165), (.028, -.035, .165), (.030, -.055, .15), (.045, -.055, .15)], .003, "reel", sides=5)
    if k.d == 0: [k.tube([(0, 0, z), (0, -.018, z + .006), (0, -.018, z - .006), (0, 0, z - .012)], .0012, "reel", sides=4) for z in (.7, 1.1, 1.45, L - .06)]


def rod_leaning(k):
    """Fishing rod leaning on a wall at y +0.30, 2.1 m."""
    with moved(k, (0, 0, .0), (-8.5, 3, 0)): rod_one(k, 2.1)


def rod_rack(k):
    """Free-standing rack with five rods, 0.9 wide, 0.95 high without the rods."""
    for s in (-1, 1): k.prism([(-.19, 0), (.19, 0), (.19, .05), (.05, .09), (.04, .95), (-.04, .95), (-.05, .09), (-.19, .05)], .024, (s * .44, 0, 0), (0, 0, 90), "wood", .004, "y")
    for z, w in ((.10, .20), (.86, .10)): k.box((.87, w, .022), (0, 0, z), (0, 0, 0), "wood", .004)
    k.box((.87, .02, .08), (0, 0, .55), (0, 0, 0), "wood", .004)
    for i in range(5):
        x = -.32 + i * .16
        with moved(k, (x, -.045 if i % 2 else .045, .112), ((-1.5, 2.5, 1, -2, 1.5)[i], (1, -1.5, .5, 2, -1)[i], i * 37 % 50 - 20)): rod_one(k, (2.1, 1.95, 2.25, 2.0, 2.15)[i])
    k.solid((.92, .38, .95), (0, 0, .47))


def landing_net(k):
    """Landing net hung or leaning at y +0.16, hoop up, 1.25 m."""
    with moved(k, (0, 0, 0), (-8, 0, 5)):
        rod(k, (0, 0, 0), (0, 0, .72), .012, "rod", 10); H = lambda a: (math.sin(a) * .20, 0, .98 - math.cos(a) * .26); k.tube([H(2 * math.pi * i / 22) for i in range(22)], .007, "rod", closed=True, sides=(6, 4, 3)[k.d])
        for i in range((9, 5, 3)[k.d]):
            a = math.pi * (i + 1) / ((9, 5, 3)[k.d] + 1); x = .20 * math.sin(math.pi / 2) * math.cos(a) * .95; h = .26 * math.sqrt(max(0, 1 - (x / .20) ** 2)); k.tube([(x, 0, .98 - h), (x * .6, -.12, .92 - h * .55), (x * .45, -.16, .88), (x * .6, -.10, .98 + h * .3), (x, 0, .98 + h)], .0018, "net", sides=3)
        for i in range((7, 4, 2)[k.d]): z = -.22 + .44 * i / 6; h = .20 * math.sqrt(max(0, 1 - (z / .26) ** 2)); k.tube([(-h, 0, .98 + z), (-h * .55, -.11, .92 + z * .7), (0, -.16, .90 + z * .6), (h * .55, -.11, .92 + z * .7), (h, 0, .98 + z)], .0018, "net", sides=3)


def tackle_box(k):
    """Metal tackle box standing open: two trays, floats and lures."""
    k.box((.42, .22, .16), (0, 0, .08), (0, 0, 0), "body", .008); k.box((.40, .20, .004), (0, 0, .162), (0, 0, 0), "tray", 0)
    with moved(k, (0, .11, .165), (-68, 0, 0)): k.box((.42, .22, .045), (0, -.11, .02), (0, 0, 0), "body", .008)
    for j, (y, z) in enumerate(((-.075, .20), (-.155, .245))):
        k.box((.39, .10, .006), (0, y, z), (0, 0, 0), "tray", 0); [k.box((.39, .005, .03), (0, y + s * .05, z + .015), (0, 0, 0), "tray", 0) for s in (-1, 1)]; [k.box((.005, .10, .03), (x, y, z + .015), (0, 0, 0), "tray", 0) for x in (-.195, -.065, .065, .195)]
        if k.d < 2: [k.lathe([(0, -.016), (.010, -.006), (.011, .004), (0, .02)], (-.14 + .055 * i, y + .02 * (-1) ** i, z + .014), "float" if (i + j) % 2 else "body", 8, (80, 0, 40 * i)) for i in range(6)]
    for s in (-1, 1): bar(k, (s * .20, -.02, .12), (s * .20, -.155, .25), .012, .003, "tray", 0)
    k.box((.03, .012, .04), (0, -.115, .12), (0, 0, 0), "tray", .002); k.solid((.42, .3, .26), (0, -.03, .13))


def rope_coil(k): """Coiled mooring rope, 0.5 m across, end trailing."""; coil(k, (0, 0, 0), .22, 9, .016, "rope"); k.solid((.44, .44, .12), (0, 0, .06))


def rope_hank(k):
    """Rope hank hung on a peg: back on y 0, peg at the origin, 0.55 m down."""
    n = (7, 5, 3)[k.d]
    for i in range(n): w = .07 + .012 * (i % 4); L = .46 + .03 * (i % 3); y = -.02 - .016 * (i % 3); k.tube([(math.sin(2 * math.pi * j / 18) * w * (.55 + .45 * (.5 - .5 * math.cos(2 * math.pi * j / 18))), y - .006 * i, -L / 2 + math.cos(2 * math.pi * j / 18) * L / 2) for j in range(18)], .009, "rope", closed=True, sides=(6, 4, 3)[k.d])
    ring(k, [(.05, -.025), (.062, -.02), (.062, .02), (.05, .025)], (0, -.045, -.13), "rope", squash=(1, .7)); rod(k, (0, 0, -.012), (0, -.12, .008), .011, "peg", 8)


def fish_trap(k):
    """Wicker fish trap, a tapering basket on its side along x, 0.95 m."""
    n = (18, 10, 6)[k.d]; R = lambda t: .19 - .02 * t if t < .55 else .179 - .12 * ((t - .55) / .45) ** 1.5; k.sheet(lambda u, v: ((v - .5) * .95, math.cos(2 * math.pi * u) * R(v), .195 + math.sin(2 * math.pi * u) * R(v)), n, 10, "weave", .012, uvf=lambda u, v: (u * 1.2, v * .95), tile=.36)
    for t in (0, .33, .66, .99): ring(k, [(R(t) + .004, -.012), (R(t) + .018, -.008), (R(t) + .018, .008), (R(t) + .004, .012)], ((t - .5) * .95, 0, .195), "weave", (0, 90, 0), n)
    k.sheet(lambda u, v: (-.474 + v * .30, math.cos(2 * math.pi * u) * (.185 - .13 * v), .195 + math.sin(2 * math.pi * u) * (.185 - .13 * v)), n, 3, "weave", .008, uvf=lambda u, v: (u * 1.2, v * .3), tile=.36); k.tube([(-.3, 0, .385), (-.2, .02, .44), (0, .03, .45), (.1, 0, .375)], .008, "rope"); k.solid((.9, .36, .36), (0, 0, .19))


def trap_jaw(k):
    """Old spring trap hung closed on a wall: back on y 0, chain from the origin, 0.62 down. Rusted shut, for show."""
    for i in range((11, 6, 2)[k.d]): n = (11, 6, 2)[k.d]; z = -.30 * i / n; k.tube([(-.011 * (i % 2), -.02 - .011 * (1 - i % 2), z), (.011 * (i % 2), -.02 + .011 * (1 - i % 2), z - .30 / n)], .004, "iron", sides=4)
    for s in (-1, 1): k.sheet(lambda u, v, s=s: (math.cos(math.pi * u) * .12, -.03 - .018 * s + (v - .5) * .012, -.42 - math.sin(math.pi * u) * .13), 12, 1, "iron", .02); k.box((.20, .016, .035), (s * .20, -.03, -.42), (0, s * 6, 0), "iron", .004)
    if k.d == 0: [k.prism([(-.010, 0), (.010, 0), (0, .022)], .008, (math.cos(math.pi * i / 8) * .11, -.028, -.42 - math.sin(math.pi * i / 8) * .12), (0, 0, 0), "iron", 0) for i in range(1, 8)]
    k.box((.03, .02, .26), (0, -.03, -.48), (0, 0, 0), "iron", .003); rod(k, (0, 0, 0), (0, -.05, .01), .007, "iron", 8)


def trap_cage(k):
    """Live-catch cage of wire with a drop door, 0.85 x 0.30 x 0.32."""
    L, W, H = .85, .30, .32; r = .003; e = .006
    for x in (-L / 2, 0, L / 2): k.tube([(x, -W / 2, e), (x, W / 2, e), (x, W / 2, H), (x, -W / 2, H)], e, "wire", closed=True, sides=4)
    for y, z in ((-W / 2, e), (W / 2, e), (W / 2, H), (-W / 2, H)): rod(k, (-L / 2, y, z), (L / 2, y, z), e, "wire", 4)
    n = (13, 7, 0)[k.d]
    for i in range(n): x = -L / 2 + L * (i + .5) / n; k.tube([(x, -W / 2, e), (x, -W / 2, H), (x, W / 2, H), (x, W / 2, e)], r, "wire", sides=3)
    for z in ((.08, .16, .24) if k.d == 0 else ()): [rod(k, (-L / 2, s * W / 2, z), (L / 2, s * W / 2, z), r, "wire", 3) for s in (-1, 1)]
    k.box((L, W, .006), (0, 0, .004), (0, 0, 0), "plate", 0); k.box((.004, W - .02, H - .02), (-L / 2, 0, H + .10), (0, 0, 0), "plate", 0); k.box((.12, W - .05, .005), (.18, 0, .03), (0, 9, 0), "plate", 0); k.box((.16, .06, .004), (0, 0, H + .008), (0, 0, 0), "plate", 0); k.tube([(-.06, 0, H + .005), (-.05, 0, H + .05), (.05, 0, H + .05), (.06, 0, H + .005)], .005, "wire", sides=5); k.solid((L, W, H), (0, 0, H / 2))


def bird_box(k):
    """Nest box for a trunk or post: back on y 0, bottom at z 0, 0.17 x 0.20 x 0.34."""
    k.box((.15, .02, .34), (0, -.01, .17), (0, 0, 0), "wood"); k.box((.15, .13, .016), (0, -.085, .03), (0, 0, 0), "wood")
    for s in (-1, 1): k.prism([(0, .02), (-.15, .02), (-.15, .22), (0, .28)], .016, (s * .068, 0, 0), (0, 0, 90), "wood", .003)
    k.box((.152, .016, .21), (0, -.150, .125), (0, 0, 0), "wood"); rod(k, (0, -.157, .165), (0, -.1595, .165), .017, "hole", 14); rod(k, (0, -.157, .115), (0, -.20, .118), .005, "roof", 6); k.box((.19, .23, .016), (0, -.09, .272), (21, 0, 0), "roof", .003)


# ================================================================ survey, signs, stones
def survey_tripod(k):
    """Theodolite on its tripod, 1.55 high, yellow body looking to -y."""
    for i in range(3): a = math.radians(90 + 120 * i); c, s = math.cos(a), math.sin(a); t = Vector((-s, c, 0)) * .028; [rod(k, Vector((c * .07, s * .07, 1.24)) + t * u, Vector((c * .38, s * .38, .42)) + t * u * .5, .011, "wood", 8) for u in (-1, 1)]; bar(k, (c * .33, s * .33, .55), (c * .54, s * .54, .015), .032, .022, "wood"); rod(k, (c * .53, s * .53, .05), (c * .555, s * .555, -.03), .010, "steel", 6, .002)
    k.lathe([(.085, 1.225), (.09, 1.235), (.09, 1.255), (.06, 1.262), (0, 1.262)], (0, 0, 0), "steel", 18); k.lathe([(.055, 1.26), (.06, 1.27), (.06, 1.30), (.05, 1.31), (.062, 1.32), (.062, 1.34), (0, 1.34)], (0, 0, 0), "black", 18)
    for s in (-1, 1): k.box((.028, .075, .17), (s * .065, 0, 1.42), (0, 0, 0), "body", .01)
    k.box((.155, .06, .025), (0, 0, 1.345), (0, 0, 0), "body", .006); k.tube([(0, .10, 1.45), (0, .06, 1.45), (0, -.03, 1.45), (0, -.12, 1.45)], [.018, .024, .030, .030], "body"); rod(k, (0, -.12, 1.45), (0, -.135, 1.45), .033, "black", 14); rod(k, (0, .10, 1.45), (0, .125, 1.45), .017, "black", 12); rod(k, (-.082, 0, 1.45), (-.095, 0, 1.45), .018, "black", 12); k.tube([(-.05, 0, 1.50), (-.05, 0, 1.54), (.05, 0, 1.54), (.05, 0, 1.50)], .006, "black"); k.solid((.30, .30, 1.5), (0, 0, .78))


def survey_stakes(k):
    """Four ranging poles and pegs with ribbon, tied together and leaning at y +0.25."""
    for i, (x, a) in enumerate(((-.05, -3), (0, 1), (.05, 4))):
        with moved(k, (x, 0, 0), (-9, a, 0)):
            for j in range(4): rod(k, (0, 0, .02 + j * .45), (0, 0, .02 + (j + 1) * .45), .013, "red" if j % 2 else "white", 10)
            rod(k, (0, 0, 0), (0, 0, .03), .004, "steel", 6, .012)
    with moved(k, (0, 0, 0), (-9, 0, 0)): ring(k, [(.05, 0), (.058, 0), (.058, .02), (.05, .02)], (0, 0, .8), "steel", squash=(1.3, .5))
    for i in range(3): bar(k, (.20 + .06 * i, -.05 * i, .0), (.21 + .06 * i, .16 - .05 * i, .42), .03, .03, "white"); k.box((.036, .036, .05), (.2085 + .06 * i, .137 - .05 * i, .375), (-27, 0, 0), "red", 0)


def plank_sign(k, w, h, z, y=-.06, turn=0, point=False, mat="wood"):
    o = [(-w / 2, -h / 2), (w / 2 - (h * .5 if point else 0), -h / 2)] + ([(w / 2, 0)] if point else []) + [(w / 2 - (h * .5 if point else 0), h / 2), (-w / 2, h / 2)]
    with moved(k, (0, 0, z), (0, 0, turn)): k.prism(o, .032, ((w * .22 if point else 0), y, 0), (0, 0, 0), mat, .006); (k.d == 0) and [rod(k, (x, y - .016, 0), (x, y - .020, 0), .008, "metal", 6) for x in ((-.05, .05) if point else (-w * .38, w * .38))]


def signpost_arms(k):
    """Trail post 2.3 high with three pointed arms (0.75 x 0.16) at z 2.05, 1.84, 1.63, turned 0, 200 and 75 degrees; front face at y -0.076."""
    log(k, (0, 0, -.5), (0, 0, 2.28), .062, "wood", "wood", r2=.056, bend=.01); k.lathe([(.075, 2.27), (.075, 2.29), (0, 2.36)], (0, 0, 0), "trim", 12); [plank_sign(k, .75, .16, z, -.066, a, True, "trim") for z, a in ((2.05, 0), (1.84, 200), (1.63, 75))]
    q = random.Random(1); [rock(k, (math.cos(a) * .16, math.sin(a) * .16, .03), .085, "rock", seed=i, sub=1) for i, a in enumerate((.3, 1.7, 2.9, 4.2, 5.4))]; k.solid((.13, .13, 2.3), (0, 0, 1.15))


def signpost_board(k):
    """Board on two posts under a small shingled roof, 1.3 wide, board 1.05 x 0.60 centred at z 1.45, face at y -0.055."""
    for s in (-1, 1): k.box((.09, .09, 2.35), (s * .60, 0, .70), (0, 0, 0), "wood", .008); bar(k, (s * .60, -.02, 1.62), (s * .60, -.22, 1.86), .05, .05, "wood")
    for i in range(4): lite(k, (1.12, .024, .148), (0, -.043, 1.225 + i * .15), (0, 0, 0), "trim", .004)
    for i in range(3):
        for s in (-1, 1): k.box((1.50, .15, .018), (0, s * (.235 - i * .105), 1.885 + i * .062), (31 if s < 0 else -31, 0, 0), "roof", .003)
    k.box((1.50, .06, .03), (0, 0, 2.055), (0, 0, 0), "wood", .004); k.solid((1.3, .14, 1.0), (0, 0, 1.45)); [k.solid((.1, .1, 1.9), (s * .6, 0, .95)) for s in (-1, 1)]


def signpost_stake(k):
    """Low trail marker: split post 1.15 high with a slanted face at z 0.95 (0.14 x 0.22) and a painted blaze."""
    k.prism([(-.07, -.4), (.07, -.4), (.07, 1.15), (-.07, .95)], .15, (0, 0, 0), (0, 0, 90), "wood", .008, "y"); k.box((.152, .005, .07), (0, -.0725, .80), (0, 0, 0), "blaze", 0); q = random.Random(1); [rock(k, (math.cos(a) * .15, math.sin(a) * .15, .02), .075, "rock", seed=i + 9, sub=1) for i, a in enumerate((.6, 2.4, 4.0, 5.3))]; k.solid((.15, .14, 1.1), (0, 0, .55))


def grave(k, o, t, base=True, tilt=0, seed=1):
    k.prism(o, t, (0, 0, .10 if base else -.12), (tilt, 0, 0), "stone", .012, "y")
    if base: k.box((max(x for x, _ in o) * 2 + .16, t + .16, .16), (0, 0, .04), (0, 0, 0), "stone", .015)


def gravestone_round(k): """Headstone with a round top, 0.55 x 0.90; face at y -0.05."""; grave(k, [(-.26, 0), (.26, 0), (.26, .58)] + [(math.cos(math.pi * i / 10) * .26, .58 + math.sin(math.pi * i / 10) * .24) for i in range(1, 10)] + [(-.26, .58)], .10); k.solid((.56, .14, .92), (0, 0, .46))


def gravestone_shoulder(k):
    """Slate with shoulders, sunk and leaning back a little, 0.50 x 0.78."""
    grave(k, [(-.24, 0), (.24, 0), (.24, .70), (.17, .74), (.15, .80)] + [(math.cos(math.pi * i / 6) * .13, .82 + math.sin(math.pi * i / 6) * .10) for i in range(1, 6)] + [(-.15, .80), (-.17, .74), (-.24, .70)], .07, False, -5); k.solid((.5, .1, .8), (0, .03, .4))


def gravestone_cross(k):
    """Stone cross on two steps, 0.62 wide, 1.25 high."""
    k.box((.62, .46, .16), (0, 0, .06), (0, 0, 0), "stone", .015); k.box((.42, .28, .15), (0, 0, .21), (0, 0, 0), "stone", .012); a = .062; k.prism([(-a - .015, 0), (a + .015, 0), (a, .56), (.27, .55), (.27, .68), (a, .67), (a - .004, .98), (-a + .004, .98), (-a, .67), (-.27, .68), (-.27, .55), (-a, .56)], .10, (0, 0, .28), (0, 0, 0), "stone", .012, "y"); ring(k, [(.15, -.03), (.185, -.03), (.185, .03), (.15, .03)], (0, 0, .895), "stone", (90, 0, 0)); k.solid((.62, .46, .28), (0, 0, .14)); k.solid((.5, .1, 1.0), (0, 0, .75))


def gravestone_broken(k):
    """Snapped headstone: jagged stump, the top lying in front."""
    grave(k, [(-.25, 0), (.25, 0), (.25, .30), (.12, .36), (.02, .31), (-.10, .42), (-.25, .46)], .09);
    with moved(k, (.06, -.42, .055), (84, 3, 14)): k.prism([(-.25, .0), (-.10, -.05), (.02, -.14), (.12, -.10), (.25, -.14), (.25, .10)] + [(math.cos(math.pi * i / 8) * .25, .10 + math.sin(math.pi * i / 8) * .22) for i in range(1, 8)] + [(-.25, .10)], .09, (0, 0, 0), (0, 0, 0), "stone", .012)
    for i, (x, y) in enumerate(((.33, -.2), (-.3, -.35), (.2, -.75))): rock(k, (x, y, .03), .06, "stone", seed=i + 3, sub=1)
    k.solid((.52, .12, .5), (0, 0, .25)); k.solid((.5, .45, .10), (.06, -.45, .05))


def grave_cross_wood(k):
    """Plain wooden cross with a heap of stones at its foot, 1.0 high."""
    k.box((.075, .035, 1.25), (0, 0, .37), (0, 2.5, 0), "wood", .006); k.box((.52, .032, .075), (.02, -.03, .72), (0, -3, 0), "wood", .006); q = random.Random(7); [rock(k, (math.cos(i * 2.1) * (.08 + .02 * i), math.sin(i * 2.1) * (.07 + .015 * i), .05), .10 - .003 * i, "stone", seed=i, sub=(2, 1, 1)[k.d]) for i in range(8)]; k.solid((.12, .1, .95), (0, 0, .47))


def cairn_small(k):
    """Seven flat stones on each other, 0.62 high."""
    z = 0
    for i, (r, h) in enumerate(((.26, .14), (.21, .12), (.19, .10), (.15, .09), (.13, .07), (.09, .06), (.06, .05))): rock(k, (.02 * math.sin(i * 2.3), .02 * math.cos(i * 1.7), z + h * .46), r, "rock", (1.1, .95, h / r * .62), i + 2, tile=.8); z += h * .92
    k.solid((.42, .40, .58), (0, 0, .29))


def cairn_tall(k):
    """Dry-laid cone of field stones, 1.25 high, with a pointer stone on top."""
    q = random.Random(11); rows = (7, 6, 5)[k.d]
    for j in range(rows):
        t = j / rows; R = .46 * (1 - t) ** .8 + .05; n = max(3, int((12, 8, 5)[k.d] * (1 - t) + 2))
        for i in range(n): a = 2 * math.pi * i / n + j * .5; rock(k, (math.cos(a) * R * .72, math.sin(a) * R * .72, .08 + t * 1.10), q.uniform(.13, .19) * (1 - .3 * t), "rock", (1.1, 1.0, .72), i + j * 20, tile=.9, sub=1)
    k.lathe([(.36, 0), (.30, .4), (.05, 1.1)], (0, 0, 0), "rock", 8); rock(k, (0, 0, 1.08), .15, "rock", (1.1, 1, .7), 98, tile=.8); rock(k, (0, -.05, 1.16), .20, "rock", (.62, 1.3, .30), 99, tile=.8); k.solid((.75, .75, .6), (0, 0, .3)); k.solid((.4, .4, .6), (0, 0, .9))


def bin_bearproof(k):
    """Heavy steel litter bin with a hooded, latched lid, 0.72 x 0.70 x 1.15; opens to -y."""
    k.box((.70, .62, .78), (0, .02, .43), (0, 0, 0), "body", .012); k.prism([(-.31, 0), (.33, 0), (.33, .36), (.12, .36), (-.31, .12)], .70, (0, .02, .82), (0, 0, 90), "body", .014); k.box((.52, .02, .60), (0, -.300, .42), (0, 0, 0), "body", .008)
    a = math.degrees(math.atan2(.24, .43))
    k.box((.50, .30, .014), (0, -.085, 1.075), (a, 0, 0), "metal", .005); k.box((.24, .05, .035), (0, -.215, 1.015), (a, 0, 0), "body", .012); rod(k, (-.26, .045, 1.155), (.26, .045, 1.155), .014, "metal", 8)
    k.box((.05, .035, .14), (.22, -.32, .55), (0, 0, 0), "metal", .008); [rod(k, (-.265, -.31, z - .05), (-.265, -.31, z + .05), .013, "metal", 8) for z in (.22, .62)]; [k.box((.72, .05, .05), (0, y, .025), (0, 0, 0), "metal", .006) for y in (-.22, .26)]; [k.box((.10, .10, .012), (s * .38, .02 + t * .24, .006), (0, 0, 0), "metal", .002) for s in (-1, 1) for t in (-1, 1)]
    k.solid((.70, .64, 1.15), (0, .02, .57))


# ================================================================ pallets, reels, scrap
def pallet(k, miss=(), P="wood"):
    for i in range(7):
        if i not in miss: lite(k, (1.2, .098, .021), (0, -.35 + i * .1168, .1335), (0, 0, (0, .5, -.4, 0, .3, 0, -.5)[i]), P)
    for x in (-.55, 0, .55):
        lite(k, (.098, .80, .021), (x, 0, .1125), (0, 0, 0), P); lite(k, (.098, .80, .02), (x, 0, .010), (0, 0, 0), P); [lite(k, (.098, .10, .082), (x, y, .061), (0, 0, 0), P) for y in (-.35, 0, .35)]


def pallet_wood(k): """Four-way pallet, 1.2 x 0.8 x 0.144."""; pallet(k); k.solid((1.2, .8, .144), (0, 0, .072))


def pallet_broken(k):
    """Pallet with two boards gone and one hanging loose."""
    pallet(k, (1, 4)); lite(k, (1.05, .098, .021), (.10, -.30, .16), (4, -5, 17)); lite(k, (.55, .098, .021), (.52, -.55, .012), (0, 0, 62)); k.solid((1.2, .8, .144), (0, 0, .072))


def pallet_stack(k):
    """Five pallets stacked, a little out of line, 0.73 high."""
    for i, (x, y, a) in enumerate(((0, 0, 0), (.02, -.015, 1.5), (-.02, .01, -1), (.015, .02, 2.5), (-.01, -.02, -3))):
        with moved(k, (x, y, i * .1455), (0, 0, a)): d = k.d; k.d = max(d, 1); pallet(k, (3,) if i == 4 else ()); k.d = d
    k.solid((1.2, .82, .73), (0, 0, .365))


def cable_reel(k):
    """Timber cable reel standing on its rims, 0.95 across, cable wound on it, axle along x, 0.62 wide."""
    r = .475; z = r
    for s in (-1, 1):
        k.lathe([(r - .006, -.02), (r, -.014), (r, .014), (r - .006, .02)], (s * .29, 0, z), "wood", (30, 16, 9)[k.d], (0, 90, 0))
        if k.d < 2: k.lathe([(.075, 0), (.075, .006), (.045, .006), (.045, .002), (0, .002)], (s * .31, 0, z), "bolt", 16, (0, 90 * s, 0)); [rod(k, (s * .31, math.cos(a) * .2, z + math.sin(a) * .2), (s * .318, math.cos(a) * .2, z + math.sin(a) * .2), .014, "bolt", 6) for a in (.6, 2.17, 3.74, 5.31)]
    n = (13, 6, 1)[k.d]
    if n > 1:
        for i in range(n): x = -.24 + .48 * i / (n - 1); ring(k, [(.33, -.022), (.362 + .004 * (i % 2), -.012), (.362 + .004 * (i % 2), .012), (.33, .022)], (x, 0, z), "cable", (0, 90, 0), (24, 14, 8)[k.d])
        k.lathe([(.335, -.265), (.335, .265)], (0, 0, z), "cable", (24, 14, 8)[k.d], (0, 90, 0))
    else: k.lathe([(.36, -.265), (.36, .265)], (0, 0, z), "cable", 8, (0, 90, 0))
    k.tube([(.10, -.36, z), (.11, -.40, .20), (.14, -.46, .03), (.05, -.66, .018), (-.18, -.74, .018)], .016, "cable"); [k.prism([(-.09, 0), (.09, 0), (-.09, .10)], .08, (s * .29, t * .30, 0), (0, 0, 90 if t > 0 else -90), "wood", .003) for s in (-1, 1) for t in (-1, 1)]
    k.solid((.62, .80, .90), (0, 0, z))


def cable_drum_steel(k):
    """Small steel hose or cable drum in a floor frame, 0.60 x 0.50 x 0.62, crank on the right."""
    z = .34
    for s in (-1, 1): k.tube([(s * .27, -.24, .012), (s * .27, .24, .012), (s * .27, .03, z + .02), (s * .27, -.03, z + .02)], .012, "frame", closed=True); k.lathe([(.23, -.004), (.24, 0), (.23, .004)], (s * .20, 0, z), "frame", (24, 14, 8)[k.d], (0, 90, 0))
    for y in (-.24, .24): rod(k, (-.27, y, .012), (.27, y, .012), .012, "frame", 8)
    rod(k, (-.29, 0, z), (.32, 0, z), .014, "frame", 8); n = (9, 5, 1)[k.d]
    if n > 1: [ring(k, [(.15, -.018), (.185, -.010), (.185, .010), (.15, .018)], (-.165 + .33 * i / (n - 1), 0, z), "cable", (0, 90, 0), (22, 12, 7)[k.d]) for i in range(n)]
    k.lathe([(.16, -.19), (.16, .19)], (0, 0, z), "cable", (20, 12, 7)[k.d], (0, 90, 0)); k.tube([(.32, 0, z), (.32, 0, z + .14), (.40, 0, z + .14)], .009, "frame"); k.tube([(-.05, -.18, z), (-.05, -.22, .08), (.02, -.32, .014), (.16, -.40, .014)], .011, "cable"); k.solid((.6, .5, .6), (0, 0, .3))


def tyre(k, at=(0, 0, 0), turn=(0, 0, 0), r=.34, w=.21, mat="rubber"):
    """Closed section round local z."""
    h = w / 2; s = [(r * .60, -h * .72), (r * .70, -h * .98), (r * .88, -h), (r * .975, -h * .80), (r, -h * .5), (r, h * .5), (r * .975, h * .80), (r * .88, h), (r * .70, h * .98), (r * .60, h * .72)]; ring(k, s if k.d < 2 else s[::3], at, mat, turn, (28, 16, 9)[k.d])
    if k.d == 0:
        with moved(k, at, turn):
            for i in range(28): a = 2 * math.pi * i / 28; k.box((.012, .042, .05), (math.cos(a) * r, math.sin(a) * r, (.055 if i % 2 else -.055) * w / .21), (0, 0, math.degrees(a)), mat, 0)


def tyre_old(k): """Worn tyre lying flat, 0.69 across."""; tyre(k, (0, 0, .105)); k.solid((.62, .62, .21), (0, 0, .105))


def tyre_leaning(k): """Tyre leaning back against something at y +0.20."""; tyre(k, (0, 0, .345), (78, 0, 0)); k.solid((.62, .26, .66), (0, 0, .34), (-12, 0, 0))


def tyre_stack(k):
    """Four tyres stacked, 0.84 high."""
    for i, (x, y, a) in enumerate(((0, 0, 0), (.03, -.02, 9), (-.02, .03, 21), (.02, .02, 33))): d = k.d; k.d = max(1, d); tyre(k, (x, y, .105 + i * .21), (0, 0, a)); k.d = d
    k.solid((.64, .64, .84), (0, 0, .42))


def wheel_truck(k):
    """Lorry wheel lying down: big tyre with a dished steel rim, 1.0 across."""
    tyre(k, (0, 0, .14), (0, 0, 0), .50, .28); k.lathe([(.31, .02), (.31, .24), (.29, .25), (.27, .16), (.14, .12), (.14, .19), (.08, .21), (0, .21)], (0, 0, 0), "steel", (24, 14, 8)[k.d]); [rod(k, (math.cos(a) * .20, math.sin(a) * .20, .135), (math.cos(a) * .20, math.sin(a) * .20, .165), .016, "steel", 6) for a in [2 * math.pi * i / 8 for i in range(8)] if k.d == 0]; k.solid((.92, .92, .28), (0, 0, .14))


def engine_block(k):
    """Engine out of its car on a timber cradle, 0.75 (x) x 0.55 x 0.80."""
    for x in (-.24, .24): k.box((.10, .62, .10), (x, 0, .05), (0, 0, 0), "wood", .006)
    k.box((.58, .26, .16), (0, 0, .19), (0, 0, 0), "body", .03); k.box((.62, .30, .22), (0, 0, .37), (0, 0, 0), "body", .015); k.box((.60, .22, .13), (0, .03, .545), (12, 0, 0), "steel", .012); k.box((.56, .15, .07), (0, .05, .64), (12, 0, 0), "body", .02); rod(k, (.12, .055, .67), (.12, .06, .70), .03, "steel", 12)
    for i in range(4): x = -.21 + .14 * i; k.tube([(x, -.10, .52), (x, -.20, .50), (x + (.02 - .02 * i), -.22, .40)], .022, "steel"); rod(k, (x, .16, .54), (x, .20, .55), .010, "body", 6)
    rod(k, (-.22, -.225, .39), (.22, -.225, .39), .030, "steel"); k.tube([(.22, -.225, .39), (.29, -.23, .34), (.29, -.23, .20)], .028, "steel")
    rod(k, (-.31, 0, .27), (-.36, 0, .27), .085, "steel", (20, 10, 7)[k.d]); rod(k, (-.31, -.13, .48), (-.36, -.13, .48), .05, "steel", 14); rod(k, (-.33, 0, .50), (-.42, 0, .50), .045, "steel", 14); [k.box((.012, .25, .05), (-.425, 0, .50), (45 + 90 * i, 25, 0), "body", .002) for i in range(2)]; k.lathe([(.17, 0), (.17, .03), (.06, .04), (0, .04)], (.31, 0, .30), "steel", (24, 12, 8)[k.d], (0, 90, 0)); rod(k, (.10, -.16, .28), (.10, -.24, .28), .04, "steel", 12)
    k.solid((.78, .56, .72), (0, 0, .36))


def car_door(k):
    """Rusty car door leaning back at y +0.30, window frame empty, 1.0 x 1.05."""
    with moved(k, (0, 0, .015), (-15, 0, 0)):
        k.prism([(-.48, .04), (-.40, 0), (.42, 0), (.48, .06), (.50, .52), (-.50, .56)], .07, (0, 0, 0), (0, 0, 0), "body", .014); k.tube([(-.485, 0, .55), (-.36, .0, .93), (-.28, 0, 1.0), (.36, 0, 1.02), (.44, 0, .98), (.485, 0, .52)], .020, "body", flat=.8); k.tube([(.20, 0, .53), (.20, 0, 1.01)], .013, "steel"); k.box((.14, .025, .028), (.36, -.045, .46), (0, 0, 0), "steel", .008); k.box((.96, .008, .03), (0, -.036, .33), (0, 0, 0), "steel", .002); k.box((.10, .06, .07), (-.42, -.07, .60), (0, 0, 0), "steel", .02)
    k.solid((1.0, .10, .60), (0, .07, .3), (-15, 0, 0))


def car_parts(k):
    """Heap of car scrap: bumper, wheel rim, exhaust, radiator, spring and a wing panel, 1.8 m across."""
    with moved(k, (0, .12, .26), (-20, 7, 6)): k.sheet(lambda u, v: ((u - .5) * 1.1, .12 * math.sin(math.pi * v) - .06 * math.sin(math.pi * u), (v - .5) * .55 * (1 - .75 * max(0, 1 - ((u - .55) / .27) ** 2) ** .5 * (v < .55))), 14, 8, "body", .006)
    with moved(k, (0, -.36, .10), (0, 0, -9)): k.tube([(-.80, .18, .02), (-.72, .03, .02), (-.4, -.02, 0), (.4, -.02, 0), (.72, .03, .02), (.80, .18, .02)], .062, "steel", flat=.55)
    k.lathe([(.19, -.08), (.205, -.075), (.185, -.05), (.185, .05), (.205, .075), (.19, .08), (.16, .03), (.06, .045), (.05, .0), (0, 0)], (.55, .08, .085), "steel", (24, 14, 8)[k.d], (6, 0, 0)); k.tube([(-.75, .30, .05), (-.35, .10, .06), (-.10, .02, .06), (.15, -.12, .05), (.40, -.16, .05)], .024, "body");
    with moved(k, (-.10, .02, .065), (0, 0, -28)): rod(k, (-.17, 0, 0), (.17, 0, 0), .062, "body")
    with moved(k, (-.55, .02, .26), (-24, 0, 24)): k.box((.55, .05, .42), (0, 0, 0), (0, 0, 0), "dark", .006); [k.box((.50, .056, .006), (0, 0, -.17 + i * .034), (0, 0, 0), "steel", 0) for i in range((11, 5, 0)[k.d])]
    if k.d < 2: k.tube([(.10 + .055 * math.cos(i * .7), -.62 + .30 * i / 50, .068 + .055 * math.sin(i * .7)) for i in range(50)], .009, "dark", sides=(6, 4)[k.d])
    k.solid((1.5, .75, .30), (0, 0, .15))


def shelf_tins(k):
    """Plank shelf with tins, jars and a sack: back on y 0, 1.0 x 0.24, two boards at z 0 and 0.36; hang it at 1.2 m."""
    for z in (0, .36): k.box((1.0, .22, .025), (0, -.11, z), (0, 0, 0), "wood", .004)
    for s in (-1, 1): k.box((.024, .22, .62), (s * .49, -.11, .20), (0, 0, 0), "wood", .004)
    q = random.Random(4); x = -.42; i = 0
    for z in (.0125, .3725):
        x = -.42
        while x < .42:
            r = q.uniform(.032, .05); h = q.uniform(.08, .16); m = ("tin", "red", "glass")[i % 3]; y = -.11 + q.uniform(-.03, .03)
            if q.random() < .85: k.lathe([(r, 0), (r, h), (r * .97, h + .003), (0, h + .003)] if m != "glass" else [(r, 0), (r, h * .75), (r * .72, h * .9), (r * .72, h), (0, h)], (x, y, z), m, (14, 8, 5)[k.d])
            x += r * 2 + q.uniform(.012, .05); i += 1
    k.solid((1.0, .22, .66), (0, -.11, .22))


WB = {"teak": {"wood": "wood_dark", "top": "wood_teak", "steel": "metal_steel", "tin": "metal_red"}, "grey": {"wood": "wood_dark", "top": "wood_grey", "steel": "metal_rust", "tin": "metal_sky"}, "pale": {"wood": "wood_teak", "top": "wood_pale", "steel": "metal_iron", "tin": "metal_green"}}
make("workbench_timber", workbench_timber, WB)
make("workbench_steel", workbench_steel, {"green": {"top": "wood_teak", "frame": "metal_iron", "body": "metal_green"}, "grey": {"top": "metal_steel", "frame": "metal_black", "body": "metal_grey"}, "red": {"top": "wood_dark", "frame": "metal_iron", "body": "metal_red"}, "sky": {"top": "wood_pale", "frame": "metal_grey", "body": "metal_sky"}})
make("chest_plank", chest_plank, {"teak": {"wood": "wood_teak", "iron": "metal_iron", "rope": "canvas_jute"}, "dark": {"wood": "wood_dark", "iron": "metal_rust", "rope": "canvas_jute"}, "grey": {"wood": "wood_grey", "iron": "metal_rust", "rope": "canvas_brown"}, "green": {"wood": "paint_green", "iron": "metal_iron", "rope": "canvas_jute"}})
make("chest_iron", chest_iron, {"rust": {"body": "metal_rust", "iron": "metal_iron", "lock": "metal_brass"}, "olive": {"body": "metal_olive", "iron": "metal_iron", "lock": "metal_steel"}, "dark": {"body": "wood_dark", "iron": "metal_iron", "lock": "metal_brass"}}, surface="metal")
ST = {"black": {"body": "metal_black", "iron": "metal_iron", "nickel": "metal_steel", "glow": "plastic_coral"}, "green": {"body": "metal_green", "iron": "metal_black", "nickel": "metal_steel", "glow": "plastic_coral"}, "rust": {"body": "metal_rust", "iron": "metal_iron", "nickel": "metal_grey", "glow": "plastic_black"}, "white": {"body": "metal_white", "iron": "metal_black", "nickel": "metal_brass", "glow": "plastic_coral"}}
make("stove_box", stove_box, ST, surface="metal"); make("stove_potbelly", stove_potbelly, ST, surface="metal"); make("stove_cook", stove_cook, ST, surface="metal")
PI = {"iron": {"iron": "metal_iron"}, "rust": {"iron": "metal_rust"}, "steel": {"iron": "metal_steel"}}
make("stove_pipe", stove_pipe, PI, surface="metal"); make("stove_pipe_cap", stove_pipe_cap, PI, surface="metal")
make("fire_ring", fire_ring, {"rock": {"rock": "rock", "ash": "canvas_grey", "char": "wood_char", "bark": "wood_bark"}, "dark": {"rock": "rock_dark", "ash": "canvas_grey", "char": "wood_char", "bark": "wood_grey"}}, surface="rock")
make("canoe_stand", canoe_stand, {"green": {"hull": "paint_green", "trim": "wood_honey", "wood": "wood_grey"}, "red": {"hull": "paint_red", "trim": "wood_honey", "wood": "wood_grey"}, "teak": {"hull": "wood_teak", "trim": "wood_dark", "wood": "wood_grey"}, "sand": {"hull": "paint_sand", "trim": "wood_dark", "wood": "wood_grey"}})
OA = {"white": {"wood": "wood_honey", "blade": "paint_white", "band": "metal_black"}, "red": {"wood": "wood_teak", "blade": "paint_red", "band": "metal_black"}, "green": {"wood": "wood_grey", "blade": "paint_green", "band": "metal_iron"}, "bare": {"wood": "wood_teak", "blade": "wood_honey", "band": "metal_iron"}}
make("oars_leaning", oars_leaning, OA); make("oar_wall", oar_wall, OA)
RD = {"dark": {"rod": "wood_dark", "cork": "wood_pale", "reel": "metal_iron", "net": "canvas_white", "wood": "wood_teak"}, "honey": {"rod": "wood_honey", "cork": "wood_teak", "reel": "metal_brass", "net": "canvas_green", "wood": "wood_grey"}, "green": {"rod": "metal_green", "cork": "wood_teak", "reel": "metal_steel", "net": "canvas_navy", "wood": "wood_dark"}}
make("rod_leaning", rod_leaning, RD); make("rod_rack", rod_rack, RD); make("landing_net", landing_net, RD)
make("tackle_box", tackle_box, {"green": {"body": "metal_green", "tray": "metal_steel", "float": "plastic_red"}, "red": {"body": "metal_red", "tray": "metal_steel", "float": "plastic_butter"}, "grey": {"body": "metal_grey", "tray": "metal_sand", "float": "plastic_coral"}}, surface="metal")
RP = {"jute": {"rope": "canvas_jute", "peg": "wood_dark"}, "white": {"rope": "canvas_white", "peg": "wood_teak"}, "navy": {"rope": "canvas_navy", "peg": "metal_iron"}, "grey": {"rope": "canvas_grey", "peg": "metal_iron"}}
make("rope_coil_old", rope_coil, RP); make("rope_hank", rope_hank, RP)
make("fish_trap", fish_trap, {"natural": {"weave": "weave_natural", "rope": "canvas_jute"}, "grey": {"weave": "weave_grey", "rope": "canvas_brown"}, "brown": {"weave": "weave_brown", "rope": "canvas_jute"}})
make("trap_jaw", trap_jaw, {"rust": {"iron": "metal_rust"}, "iron": {"iron": "metal_iron"}}, surface="metal"); make("trap_cage", trap_cage, {"steel": {"wire": "metal_steel", "plate": "metal_grey"}, "rust": {"wire": "metal_rust", "plate": "metal_iron"}, "green": {"wire": "metal_green", "plate": "metal_iron"}}, surface="metal")
make("bird_box", bird_box, {"teak": {"wood": "wood_teak", "roof": "wood_dark", "hole": "metal_black"}, "grey": {"wood": "wood_grey", "roof": "metal_rust", "hole": "metal_black"}, "red": {"wood": "paint_red", "roof": "wood_grey", "hole": "metal_black"}, "sky": {"wood": "paint_sky", "roof": "paint_white", "hole": "metal_black"}})
make("survey_tripod", survey_tripod, {"yellow": {"body": "metal_yellow", "wood": "wood_honey", "steel": "metal_steel", "black": "metal_black"}, "green": {"body": "metal_green", "wood": "wood_grey", "steel": "metal_brass", "black": "metal_iron"}}); make("survey_stakes", survey_stakes, {"red": {"red": "paint_red", "white": "paint_white", "steel": "metal_iron"}, "navy": {"red": "paint_navy", "white": "paint_white", "steel": "metal_iron"}, "coral": {"red": "paint_coral", "white": "wood_pale", "steel": "metal_iron"}})
SG = {"teak": {"wood": "wood_dark", "trim": "wood_teak", "roof": "wood_bark", "metal": "metal_iron", "rock": "rock", "blaze": "paint_butter"}, "grey": {"wood": "wood_grey", "trim": "wood_pale", "roof": "wood_dark", "metal": "metal_rust", "rock": "rock", "blaze": "paint_red"}, "green": {"wood": "wood_dark", "trim": "paint_green", "roof": "wood_grey", "metal": "metal_iron", "rock": "rock", "blaze": "paint_white"}, "barn": {"wood": "wood_bark", "trim": "wood_barn", "roof": "metal_rust", "metal": "metal_iron", "rock": "rock", "blaze": "paint_sky"}}
make("signpost_arms", signpost_arms, SG); make("signpost_board", signpost_board, SG); make("signpost_stake", signpost_stake, SG)
GS = {"rock": {"stone": "rock"}, "dark": {"stone": "rock_dark"}, "pale": {"stone": "stone_pale"}}
for n_, f_ in (("gravestone_round", gravestone_round), ("gravestone_shoulder", gravestone_shoulder), ("gravestone_cross", gravestone_cross), ("gravestone_broken", gravestone_broken)): make(n_, f_, GS, surface="rock")
make("grave_cross_wood", grave_cross_wood, {"grey": {"wood": "wood_grey", "stone": "rock"}, "dark": {"wood": "wood_dark", "stone": "rock"}, "white": {"wood": "paint_white", "stone": "rock_dark"}})
make("cairn_small", cairn_small, {"rock": {"rock": "rock"}, "dark": {"rock": "rock_dark"}}, surface="rock"); make("cairn_tall", cairn_tall, {"rock": {"rock": "rock"}, "dark": {"rock": "rock_dark"}}, surface="rock")
make("bin_bearproof", bin_bearproof, {"green": {"body": "metal_green", "metal": "metal_iron"}, "sand": {"body": "metal_sand", "metal": "metal_iron"}, "rust": {"body": "metal_rust", "metal": "metal_iron"}, "grey": {"body": "metal_grey", "metal": "metal_black"}}, surface="metal")
PL = {"pale": {"wood": "wood_pale"}, "grey": {"wood": "wood_grey"}, "teak": {"wood": "wood_teak"}, "dark": {"wood": "wood_dark"}}
make("pallet_wood", pallet_wood, PL); make("pallet_broken", pallet_broken, PL); make("pallet_stack", pallet_stack, PL)
make("cable_reel", cable_reel, {"grey": {"wood": "wood_grey", "bolt": "metal_rust", "cable": "plastic_black"}, "pale": {"wood": "wood_pale", "bolt": "metal_iron", "cable": "plastic_coral"}, "teak": {"wood": "wood_teak", "bolt": "metal_iron", "cable": "plastic_grey"}}); make("cable_drum_steel", cable_drum_steel, {"yellow": {"frame": "metal_yellow", "cable": "plastic_black"}, "red": {"frame": "metal_red", "cable": "plastic_black"}, "grey": {"frame": "metal_grey", "cable": "plastic_coral"}}, surface="metal")
TY = {"black": {"rubber": "plastic_black", "steel": "metal_rust"}, "dusty": {"rubber": "canvas_black", "steel": "metal_grey"}}
make("tyre_old", tyre_old, TY); make("tyre_leaning", tyre_leaning, TY); make("tyre_stack", tyre_stack, TY); make("wheel_truck", wheel_truck, TY)
make("engine_block", engine_block, {"iron": {"body": "metal_iron", "steel": "metal_steel", "wood": "wood_grey"}, "rust": {"body": "metal_rust", "steel": "metal_grey", "wood": "wood_grey"}, "sky": {"body": "metal_sky", "steel": "metal_rust", "wood": "wood_dark"}}, surface="metal")
CP = {"rust": {"body": "metal_rust", "steel": "metal_steel", "dark": "metal_iron"}, "sky": {"body": "metal_sky", "steel": "metal_rust", "dark": "metal_iron"}, "red": {"body": "metal_red", "steel": "metal_grey", "dark": "metal_iron"}, "butter": {"body": "metal_butter", "steel": "metal_rust", "dark": "metal_iron"}}
make("car_door", car_door, CP, surface="metal"); make("car_parts", car_parts, CP, surface="metal")
make("shelf_tins", shelf_tins, {"teak": {"wood": "wood_teak", "tin": "metal_steel", "red": "metal_red", "glass": "plastic_green"}, "grey": {"wood": "wood_grey", "tin": "metal_rust", "red": "metal_sky", "glass": "plastic_sand"}, "dark": {"wood": "wood_dark", "tin": "metal_butter", "red": "metal_green", "glass": "plastic_grey"}})

# ================================================================ camping by car (camp.cs)
def tent_bell(k):
    """Round canvas tent, 4 m across, wall 0.75, 2.65 high, door to -y with its flaps tied back, centre pole, groundsheet."""
    R, W, H = 2.0, .75, 2.6; n = (42, 22, 14)[k.d]; g = .34; A = -math.pi / 2
    def cone(u, v): a = 2 * math.pi * u; s = .035 * math.cos(14 * a) * math.sin(math.pi * v); q = R + .10 - (R + .02) * v; return (math.cos(a) * (q - s), math.sin(a) * (q - s), W - .06 + (H - W + .06) * v ** 1.12 + (0 if v < .97 else .02))
    k.sheet(lambda u, v: cone((A + g * (1 - v * .15) + (2 * math.pi - 2 * g * (1 - v * .15)) * u) / (2 * math.pi), v * .60), n, 6, "cloth", .008, sharp=80); k.sheet(lambda u, v: cone(u, .60 + .395 * v), n, 3, "cloth", .008, sharp=80)
    k.sheet(lambda u, v: (lambda a, w: (math.cos(a) * (R + w), math.sin(a) * (R + w), W * v))(A + g + (2 * math.pi - 2 * g) * u, .02 * math.sin(u * 90) * (1 - v)), n, 2, "cloth", .008, sharp=80)
    for s in (-1, 1): k.sheet(lambda u, v, s=s: (lambda p: (p[0] + s * .05 * math.cos(6.28 * u), p[1] - .05 - .05 * math.sin(6.28 * u), p[2]))(cone((A + s * (g + .02)) / (2 * math.pi), .52 * max(0, v * 1.4 - .4)) if v > .286 else (math.cos(A + s * (g + .02)) * R, math.sin(A + s * (g + .02)) * R, .04 + W * v / .286 * .94)), 6, 8, "cloth", .012, sharp=80); a = A + s * (g + .02); k.box((.14, .14, .02), (math.cos(a) * R, math.sin(a) * R - .05, .55), (0, 0, 0), "rope", .003)
    rod(k, (0, 0, 0), (0, 0, H + .05), .032, "pole", 10); k.lathe([(.10, H - .08), (.045, H + .02), (.03, H + .05), (0, H + .07)], (0, 0, 0), "cloth", 12); k.lathe([(R - .03, .008), (0, .010)], (0, 0, 0), "floor", n)
    for i in range((14, 7, 0)[k.d]):
        a = A + 2 * math.pi * (i + .5) / (14 if k.d == 0 else 7); c, q = math.cos(a), math.sin(a); guy(k, (c * (R + .08), q * (R + .08), W - .04), (c * (R + .85), q * (R + .85), .02))
    for i in range(7): a = A + g + .25 + i * (2 * math.pi - 2 * g - .5) / 7 + .35; k.solid((1.6, .06, .8), (math.cos(a) * R * .97, math.sin(a) * R * .97, .4), (0, 0, math.degrees(a) + 90))
    k.solid((.08, .08, 2.6), (0, 0, 1.3))


def car_wheel(k, x, y, r, w=.17):
    s = 1 if y > 0 else -1; h = w / 2; ring(k, [(r * .60, -h), (r * .93, -h), (r, -h * .6), (r, h * .6), (r * .93, h), (r * .60, h)], (x, y, r), "dark", (90, 0, 0), (24, 12, 8)[k.d])
    k.lathe([(r * .62, -.01), (r * .62, .045), (r * .54, .050), (r * .48, .02), (r * .24, .028), (r * .20, .055), (0, .06)], (x, y, r), "chrome", (20, 10, 7)[k.d], (-90 * s, 0, 0))


def clip(o, z, low=True):
    """Part of a convex outline below (or above) height z."""
    out = []
    for (x0, z0), (x1, z1) in zip(o, o[1:] + o[:1]):
        i0, i1 = (z0 <= z) == low, (z1 <= z) == low
        if i0: out.append((x0, z0))
        if i0 != i1: t = (z - z0) / (z1 - z0); out.append((x0 + (x1 - x0) * t, z))
    return out


def vehicle_window(k, x0, x1, z0, z1, y):
    s = 1 if y > 0 else -1; k.box((x1 - x0 + .09, .022, z1 - z0 + .09), ((x0 + x1) / 2, y + s * .002, (z0 + z1) / 2), (0, 0, 0), "chrome", .01); k.box((x1 - x0, .014, z1 - z0), ((x0 + x1) / 2, y + s * .012, (z0 + z1) / 2), (0, 0, 0), "dark", .005)


def trailer_camper(k):
    """Small round-backed travel trailer, 4.3 m body along x, hitch to -x, door and shade side -y, 2.4 high."""
    o = [(-2.0, .42), (2.0, .42), (2.14, .60), (2.18, 1.0), (2.10, 1.45), (1.92, 1.88), (1.62, 2.18), (1.20, 2.35), (0, 2.40), (-1.15, 2.37), (-1.60, 2.20), (-1.92, 1.85), (-2.10, 1.40), (-2.18, 1.0), (-2.14, .60)]; W = 1.95
    k.prism(clip(o, 1.05, False), W, (0, 0, 0), (0, 0, 0), "shell", .05); k.prism(clip(o, 1.06), W + .016, (0, 0, 0), (0, 0, 0), "low", .05)
    for s in (-1, 1):
        k.box((4.24, .012, .035), (0, s * (W / 2 + .012), 1.055), (0, 0, 0), "chrome", .003); [vehicle_window(k, a, b, 1.28, 1.82, s * W / 2) for a, b in ((-1.62, -.80), (.86, 1.60))]; car_wheel(k, .12, s * .92, .33)
        k.sheet(lambda u, v, s=s: (.12 + math.cos(math.pi * u) * (.40 + .06 * v), s * (W / 2 + .01 + .07 * v - .07 * v), .33 + math.sin(math.pi * u) * (.40 + .06 * v)), 14, 1, "chrome", .03)
        k.lathe([(.05, 0), (.045, .025), (0, .035)], (2.17, s * .72, .82), "low", 12, (0, 90, 0))
    for y in (-.45, .45): k.box((.02, .62, .42), (-1.985, 0, 1.62), (0, 21, 0), "dark", .008) if y < 0 else k.box((.02, .75, .45), (2.03, 0, 1.55), (0, -14, 0), "dark", .008)
    k.box((.72, .03, 1.62), (-.02, -W / 2 - .004, 1.25), (0, 0, 0), "shell", .012); k.box((.62, .02, .012), (-.02, -W / 2 - .022, .72), (0, 0, 0), "chrome", .003); vehicle_window(k, -.24, .20, 1.40, 1.80, -W / 2 - .016); k.box((.10, .035, .03), (.26, -W / 2 - .03, 1.18), (0, 0, 0), "chrome", .008)
    for s in (-1, 1): bar(k, (-2.0, s * .55, .44), (-2.95, 0, .44), .06, .09, "dark"); [rod(k, (x, s * .8, 0), (x, s * .8, .44), .025, "chrome", 8) for x in (-1.75, 1.75)]
    rod(k, (-2.75, 0, 0), (-2.75, 0, .75), .028, "chrome", 10); k.lathe([(.10, .46), (.11, .50), (.11, .92), (.07, 1.0), (0, 1.02)], (-2.42, 0, 0), "shell", 16); k.box((.16, .10, .09), (-3.0, 0, .46), (0, 0, 0), "chrome", .02)
    k.box((.80, .42, .04), (-.02, -1.22, .24), (0, 0, 0), "dark", .006); [k.box((.05, .38, .22), (-.02 + s * .34, -1.22, .11), (0, 0, 0), "dark", .004) for s in (-1, 1)]; k.box((.38, .38, .10), (.4, 0, 2.44), (0, 0, 0), "shell", .025)
    k.solid((4.2, 1.95, 1.95), (0, 0, 1.4)); k.solid((1.0, .3, .5), (-2.5, 0, .35)); k.solid((.8, .42, .26), (-.02, -1.22, .13))


def van_camper(k):
    """Rounded camper van, 4.3 m along x, nose to -x, sliding door on -y, roof rack, 2.0 high."""
    o = [(-2.02, .34), (2.0, .34), (2.12, .52), (2.13, 1.10), (2.02, 1.66), (1.82, 1.90), (1.50, 1.97), (-1.35, 1.97), (-1.66, 1.88), (-1.86, 1.62), (-2.10, 1.10), (-2.17, .70), (-2.12, .45)]; W = 1.74
    k.prism(clip(o, 1.07, False), W, (0, 0, 0), (0, 0, 0), "shell", .07); k.prism(clip(o, 1.08), W + .016, (0, 0, 0), (0, 0, 0), "low", .07)
    for s in (-1, 1):
        y = s * W / 2; k.box((4.0, .010, .030), (0, s * (W / 2 + .012), 1.075), (0, 0, 0), "chrome", .003); [vehicle_window(k, a, b, 1.22, 1.68, y) for a, b in ((-1.52, -.86), (-.72, .34), (.48, 1.55))]
        for x in (-1.32, 1.28): car_wheel(k, x, s * .80, .32); k.sheet(lambda u, v, x=x, s=s: (x + math.cos(math.pi * u) * (.375 + .035 * v), s * (W / 2 + .012), .32 + math.sin(math.pi * u) * (.375 + .035 * v)), 12, 1, "low", .025)
        if k.d < 2: [k.box((.008, .006, 1.25), (x, s * (W / 2 + .008), 1.0), (0, 0, 0), "dark", 0) for x in ((-.79, .41) if s < 0 else (-.79,))]; k.box((.13, .022, .022), (-.92 if s > 0 else -.66, s * (W / 2 + .024), .98), (0, 0, 0), "chrome", .006); k.box((.05, .12, .10), (-1.62, s * (W / 2 + .09), 1.22), (0, 0, 0), "chrome", .015)
        k.lathe([(.125, 0), (.125, .03), (.10, .045), (0, .055)], (-2.135, s * .58, .80), "chrome", (20, 12, 7)[k.d], (0, -90, 0)); k.box((.02, .10, .20), (2.13, s * .72, .86), (0, 0, 0), "chrome", .006)
        for z, x in ((.46, -2.18), (.46, 2.14)): k.box((.05, .85, .13), (x, s * .425, z), (0, 0, 0), "chrome", .015)
    k.box((.018, 1.50, .47), (-1.985, 0, 1.40), (0, 24.5, 0), "dark", .006); k.box((.05, .74, .15), (-2.148, 0, .80), (0, 0, 0), "chrome", .02); [k.box((.012, .68, .012), (-2.176, 0, .755 + i * .03), (0, 0, 0), "dark", 0) for i in range(4 if k.d == 0 else 0)]
    k.box((.018, 1.20, .42), (2.085, 0, 1.42), (0, -11, 0), "dark", .006); k.box((.012, .40, .10), (2.145, 0, .74), (0, 0, 0), "chrome", .004)
    for y in (-.62, .62): rod(k, (-1.15, y, 2.08), (1.35, y, 2.08), .014, "dark", 8)
    for i in range(6): x = -1.1 + i * .48; rod(k, (x, -.62, 2.08), (x, .62, 2.08), .011, "dark", 6); (i in (0, 3, 5)) and [rod(k, (x, s * .62, 1.94), (x, s * .62, 2.08), .012, "dark", 6) for s in (-1, 1)]
    k.solid((4.25, 1.76, 1.62), (0, 0, 1.17))


def awning_camp(k, P="pole"):
    """Striped shade on two poles, 3.0 wide (x): fixed edge on y 0 at z 0, falls 0.16 to y -1.3; poles 2.1 long below the outer edge."""
    k.sheet(lambda u, v: ((u - .5) * 3.0, -1.3 * v, -.16 * v - .05 * math.sin(math.pi * v) - .015 * math.sin(u * 18) * v), 16, 6, "cloth", .008, uvf=lambda u, v: (u * 1.5, v * .6), tile=.5); k.sheet(lambda u, v: ((u - .5) * 3.0, -1.3 - .015 * math.sin(u * 40), -.16 - v * (.13 + .03 * abs(math.sin(u * math.pi * 12)))), 24, 1, "cloth", .006, uvf=lambda u, v: (u * 1.5, v * .15), tile=.5)
    for s in (-1, 1): rod(k, (s * 1.42, -1.28, -2.3), (s * 1.42, -1.28, -.15), .018, P, 10); guy(k, (s * 1.42, -1.28, -.17), (s * 1.75, -2.15, -2.1), "rope", P)
    rod(k, (-1.5, -.02, .0), (1.5, -.02, 0), .014, P, 8)


def post_number(k):
    """Site post 1.15 high with a flat plate 0.30 x 0.30 on both sides at z 0.88; faces at y -0.120 and +0.120."""
    log(k, (0, 0, -.5), (0, 0, 1.15), .095, "wood", "wood", r2=.09, bend=.008); [k.box((.32, .035, .30), (0, s * .1025, .88), (0, 0, 0), "plate", .008) for s in (-1, 1)]
    if k.d == 0: [rod(k, (x, s * .12, z), (x, s * .1225, z), .008, "metal", 6) for s in (-1, 1) for x in (-.13, .13) for z in (.76, 1.0)]
    k.solid((.2, .2, 1.15), (0, 0, .57))


def map_board(k):
    """Frame for a map: posts at x -/+1.12, panel 2.06 x 1.57 centred at z 1.485 with its face at y -0.030, shingled roof at 2.45."""
    for s in (-1, 1): log(k, (s * 1.12, 0, -.5), (s * 1.12, 0, 2.36), .085, "wood", "wood", r2=.078, bend=.008); bar(k, (s * 1.12, -.02, 1.98), (s * 1.12, -.30, 2.33), .06, .06, "wood")
    k.box((2.08, .05, 1.57), (0, -.005, 1.485), (0, 0, 0), "plate", .004); [k.box((2.16, .075, .06), (0, 0, z), (0, 0, 0), "wood", .006) for z in (.70, 2.27)]
    for i in range(4): [k.box((2.95, .14, .02), (0, s * (.36 - i * .105), 2.36 + i * .058), (30 if s < 0 else -30, 0, 0), "roof", .004) for s in (-1, 1)]
    rod(k, (-1.5, 0, 2.565), (1.5, 0, 2.565), .035, "wood", 8); k.solid((2.3, .12, 1.9), (0, 0, 1.4)); [k.solid((.17, .17, 2.4), (s * 1.12, 0, 1.2)) for s in (-1, 1)]


make("tent_bell", tent_bell, {c: {"cloth": a, "pole": "wood_teak", "rope": "canvas_jute", "floor": "canvas_grey"} for c, a in (("white", "canvas_white"), ("sand", "canvas_sand"), ("turq", "canvas_turq"), ("olive", "canvas_olive"))})
make("trailer_camper", trailer_camper, {c: {"shell": "metal_clean", "low": a, "chrome": "metal_chrome", "dark": "glass_dark"} for c, a in (("turq", "plastic_turq"), ("coral", "plastic_coral"), ("butter", "plastic_butter"))}, surface="metal")
make("van_camper", van_camper, {c: {"shell": "metal_clean", "low": a, "chrome": "metal_chrome", "dark": "glass_dark"} for c, a in (("butter", "plastic_butter"), ("sky", "plastic_sky"), ("green", "plastic_green"), ("red", "plastic_red"))}, surface="metal")
make("awning_camp", awning_camp, {c: {"cloth": f"canvas_striped_{c}", "pole": "wood_teak", "rope": "canvas_jute"} for c in ("stripe", "coral", "navy")})
make("post_number", post_number, {"grey": {"wood": "wood_grey", "plate": "paint_brown", "metal": "metal_iron"}, "dark": {"wood": "wood_dark", "plate": "paint_green", "metal": "metal_iron"}}); make("map_board", map_board, {"grey": {"wood": "wood_grey", "plate": "paint_brown", "roof": "wood_dark"}, "dark": {"wood": "wood_dark", "plate": "paint_green", "roof": "wood_grey"}})

# ================================================================ yard and path pieces
def signpost_name(k):
    """Path post 1.28 high with one name board: 0.74 x 0.17 centred at x 0.05, z 1.08, face at y -0.094."""
    k.box((.11, .11, 1.75), (0, 0, .375), (0, 0, 0), "wood", .008); k.box((.125, .125, .03), (0, 0, 1.262), (0, 0, 0), "trim", .008); k.box((.76, .036, .175), (.05, -.074, 1.08), (0, 0, 0), "plate", .008); k.box((.114, .114, .10), (0, 0, .72), (0, 0, 0), "blaze", 0)
    if k.d == 0: [rod(k, (x, -.092, z), (x, -.0955, z), .007, "blaze", 6) for x in (-.03, .03) for z in (1.03, 1.13)]
    k.solid((.12, .12, 1.28), (0, 0, .64)); k.solid((.74, .04, .17), (.05, -.074, 1.08))


def lumber_stack(k):
    """Sawn boards on two bearers, 3.2 m long (y), 1.0 wide, 0.35 high, ends not quite in line."""
    q = random.Random(12)
    for y in (-1.05, 1.05): k.box((1.1, .10, .09), (0, y, .045), (0, 0, 0), "trim", .006)
    for j in range(4):
        for i in range(6): o = q.uniform(-.09, .09); lite(k, (.158, 3.2, .044), (-.42 + i * .168, o, .115 + j * .058), (0, 0, q.uniform(-.25, .25)), "wood", .003)
        if j < 3 and k.d < 2: [k.box((1.0, .03, .013), (0, y, .144 + j * .058), (0, 0, 0), "trim", 0) for y in (-1.0, 0, 1.0)]
    k.box((.158, 2.2, .044), (.1, -.35, .347), (0, 0, 9), "wood", .003); k.solid((1.02, 3.3, .34), (0, 0, .17))


def sawhorse_plank(k):
    """Two sawhorses with a plank and a hand saw on them, 2.6 m long (x), 0.80 high."""
    for x in (-.75, .75):
        k.box((.09, 1.0, .07), (x, 0, .705), (0, 0, 0), "wood", .006)
        for s in (-1, 1):
            for t in (-1, 1): bar(k, (x + s * .26, t * .44, 0), (x + s * .04, t * .36, .70), .07, .035, "wood", up=(0, 1, 0))
            bar(k, (x - .16, s * .405, .30), (x + .16, s * .405, .30), .025, .06, "wood")
    k.box((2.6, .24, .045), (0, .08, .765), (0, 0, 1.5), "trim", .005); k.box((1.9, .16, .045), (.2, -.22, .765), (0, 0, -3), "trim", .005)
    k.prism([(-.26, -.02), (.26, -.055), (.26, .055), (-.26, .02)], .003, (.10, .06, .792), (90, 0, 14), "steel", 0); k.box((.11, .10, .025), (.36, .125, .80), (0, 0, 14), "wood", .01); k.solid((1.7, 1.0, .78), (0, 0, .39))


def ladder_timber(k):
    """Pole ladder 3.4 m, leaning back: feet at y 0, top at y +0.95, z 3.25."""
    a = math.degrees(math.atan2(.95, 3.25))
    with moved(k, (0, 0, 0), (-a, 0, 0)):
        for s in (-1, 1): log(k, (s * .24, 0, 0), (s * .19, 0, 3.4), .034, "wood", "wood", r2=.028)
        for i in range(10): w = .235 - .05 * i / 10; rod(k, (-w, 0, .30 + i * .32), (w, 0, .30 + i * .32), .017, "trim", 8)
    k.solid((.5, .08, 3.3), (0, .47, 1.62), (-a, 0, 0))


def flagpole_yard(k):
    """Painted pole 7.6 m with a plain two-tone flag hanging in light wind towards +x."""
    k.lathe([(.055, -.5), (.055, 0), (.030, 7.5), (.03, 7.52), (.055, 7.56), (.05, 7.62), (0, 7.65)], (0, 0, 0), "pole", (14, 8, 5)[k.d]); k.lathe([(.16, 0), (.16, .05), (.07, .10)], (0, 0, 0), "pole", 14)
    f = lambda u, v: (.05 + u * 1.45, .10 * math.sin(u * 7 + v * 1.5) * u ** .7, 7.35 - v * .95 - .22 * u * u - .03 * math.sin(u * 9))
    k.sheet(lambda u, v: f(u, v * .4), 18, 3, "cloth", .005); k.sheet(lambda u, v: f(u, .4 + v * .6), 18, 4, "trim", .005); k.tube([(.045, 0, 7.45), (.05, .02, 4), (.045, 0, 1.2)], .005, "rope", sides=4); k.box((.03, .03, .14), (.055, 0, 1.2), (0, 0, 0), "rope", .004); k.solid((.12, .12, 7.5), (0, 0, 3.75))


make("signpost_name", signpost_name, {"dark": {"wood": "wood_dark", "trim": "wood_grey", "plate": "paint_brown", "blaze": "paint_sand"}, "grey": {"wood": "wood_grey", "trim": "wood_dark", "plate": "wood_dark", "blaze": "paint_butter"}, "green": {"wood": "wood_teak", "trim": "wood_dark", "plate": "paint_green", "blaze": "paint_white"}})
make("lumber_stack", lumber_stack, {"pale": {"wood": "wood_pale", "trim": "wood_dark"}, "teak": {"wood": "wood_teak", "trim": "wood_grey"}, "grey": {"wood": "wood_grey", "trim": "wood_dark"}}); make("sawhorse_plank", sawhorse_plank, {"grey": {"wood": "wood_grey", "trim": "wood_pale", "steel": "metal_steel"}, "teak": {"wood": "wood_teak", "trim": "wood_pale", "steel": "metal_rust"}})
make("ladder_timber", ladder_timber, {"grey": {"wood": "wood_grey", "trim": "wood_teak"}, "teak": {"wood": "wood_teak", "trim": "wood_dark"}, "bark": {"wood": "wood_bark", "trim": "wood_grey"}}); make("flagpole_yard", flagpole_yard, {"green": {"pole": "metal_white", "cloth": "canvas_sand", "trim": "canvas_green", "rope": "canvas_jute"}, "navy": {"pole": "metal_white", "cloth": "canvas_white", "trim": "canvas_navy", "rope": "canvas_jute"}, "coral": {"pole": "metal_grey", "cloth": "canvas_butter", "trim": "canvas_coral", "rope": "canvas_jute"}})


# ================================================================ plant: pumps, transformers, tanks, winding gear
N3 = lambda k: (28, 15, 9)[k.d]


def pump_end_suction(k):
    """End-suction pump on a plinth, 2.4 long (x): motor at -x, suction flange at x +1.30, z 0.72, discharge flange up at x 0.90, z 1.14."""
    k.box((2.4, 1.0, .22), (-.05, 0, .11), (0, 0, 0), "base", .015); k.box((2.0, .66, .10), (-.05, 0, .27), (0, 0, 0), "steel", .008)
    X = lambda p, m: k.lathe(p, (0, 0, .72), m, N3(k), (0, 90, 0))
    X([(.0, -1.02), (.22, -1.02), (.27, -.97), (.27, -.86), (.29, -.85), (.29, -.12), (.26, -.10), (.18, -.02), (.09, 0), (0, 0)], "body")
    for i in range((16, 8, 0)[k.d]): a = 2 * math.pi * i / (16 if k.d == 0 else 8); k.box((.66, .022, .035), (-.49, math.cos(a) * .30, .72 + math.sin(a) * .30), (a * 57.3 + 90, 0, 0), "body", 0)
    k.box((.24, .20, .14), (-.50, 0, 1.06), (0, 0, 0), "steel", .01); X([(.045, -.02), (.045, .60)], "steel"); k.sheet(lambda u, v: (.05 + v * .32, math.cos(math.pi * u) * .17, .56 + math.sin(math.pi * u) * .34), 10, 1, "guard", .01)
    k.box((.26, .30, .42), (.50, 0, .50), (0, 0, 0), "body", .02); X([(.12, .40), (.20, .44), (.20, .62), (.38, .66), (.42, .70), (.42, .92), (.36, .98), (.20, 1.02), (.18, 1.20), (.26, 1.20), (.26, 1.28), (0, 1.28)], "body")
    k.lathe([(.14, 1.02), (.14, 1.10), (.23, 1.10), (.23, 1.16), (0, 1.16)], (.90, 0, 0), "body", N3(k)); [k.box((.12, .16, .20), (x, y, .40), (0, 0, 0), "body", .01) for x in (-.75, -.25) for y in (-.18, .18)]
    k.solid((2.4, 1.0, .32), (-.05, 0, .16)); k.solid((2.2, .60, .75), (.1, 0, .70))


def transformer_yard(k):
    """Oil transformer, 2.4 (x) x 2.0 x 2.75: tank, radiator fins on both long sides, conservator, three bushings at x -0.7, 0, 0.7, y -0.25, tops at z 2.67."""
    B = "body"; k.box((2.1, 1.2, 1.68), (0, 0, 1.26), (0, 0, 0), B, .03); k.box((2.24, 1.34, .07), (0, 0, 2.135), (0, 0, 0), B, .01)
    for y in (-.4, .4): k.box((2.4, .14, .12), (0, y, .36), (0, 0, 0), "steel", .008); [k.box((.14, .14, .30), (x, y, .15), (0, 0, 0), "steel", .008) for x in (-1.0, 1.0)]
    for s in (-1, 1):
        n = (10, 6, 1)[k.d]
        for i in range(n): lite(k, (.03 if n > 1 else 1.7, .30, 1.26), (0 if n == 1 else -.86 + 1.72 * i / (n - 1), s * .84, 1.26), (0, 0, 0), B, .006)
        for z in (.74, 1.78): rod(k, (-.90, s * .80, z), (.90, s * .80, z), .05, B)
    rod(k, (-.7, .30, 2.62), (.75, .30, 2.62), .19, B, N3(k)); [k.box((.07, .07, .40), (x, .30, 2.30), (0, 0, 0), "steel", .005) for x in (-.5, .5)]; k.tube([(.65, .30, 2.45), (.65, .20, 2.30), (.45, .15, 2.17)], .03, B)
    for x in (-.7, 0, .7): k.lathe([(.075, 2.17), (.075, 2.20)] + [(r, 2.21 + i * .055 + d) for i in range((7, 4, 0)[k.d]) for r, d in ((.10 - .004 * i, 0), (.045, .03))] + [(.03, 2.60), (.022, 2.67), (0, 2.67)], (x, -.25, 0), "bushing", (16, 9, 6)[k.d])
    k.box((.34, .16, .46), (.80, -.70, 1.5), (0, 0, 0), "steel", .01); k.solid((2.1, 1.98, 2.15), (0, 0, 1.08)); k.solid((1.7, .7, .5), (0, .05, 2.45))


def tank_pressure(k):
    """Upright pressure vessel on legs and skirt, 1.7 across, 3.05 high, manhole and gauge to -y."""
    k.lathe([(.80, 0), (.80, .14), (.85, .18), (.85, 2.55), (.78, 2.74), (.60, 2.90), (.32, 3.01), (0, 3.05)], (0, 0, 0), "body", N3(k)); [ring(k, [(.85, 0), (.865, 0), (.865, .05), (.85, .05)], (0, 0, z), "body") for z in (.9, 1.9)]
    k.lathe([(.25, 0), (.25, .10), (.30, .10), (.30, .15), (0, .16)], (0, -.80, .75), "steel", 20, (90, 0, 0)); rod(k, (0, 0, 3.0), (0, 0, 3.2), .09, "steel"); rod(k, (0, 0, 3.2), (0, 0, 3.24), .16, "steel"); k.lathe([(.08, 0), (.08, .03), (0, .034)], (0, -.87, 1.75), "face", 16, (90, 0, 0)); rod(k, (.35, -.76, 1.2), (.35, -.95, 1.2), .03, "steel")
    k.solid((1.55, 1.1, 2.8), (0, 0, 1.4)); k.solid((1.1, 1.55, 2.8), (0, 0, 1.4))


def tank_lying(k, r, L, z, mat="body", ends=.35):
    """Vessel along x with dished ends."""
    k.lathe([(0, -L / 2), (r * .45, -L / 2 + ends * r * .10), (r * .80, -L / 2 + ends * r * .42), (r * .96, -L / 2 + ends * r * .8), (r, -L / 2 + ends * r * 1.15), (r, L / 2 - ends * r * 1.15), (r * .96, L / 2 - ends * r * .8), (r * .80, L / 2 - ends * r * .42), (r * .45, L / 2 - ends * r * .10), (0, L / 2)], (0, 0, z), mat, N3(k), (0, 90, 0))


def tank_propane(k):
    """Gas tank 3.2 long (x), 1.0 across, on two concrete saddles, dome with valves on top."""
    tank_lying(k, .5, 3.2, .90, "body", .75)
    for x in (-.9, .9): k.prism([(-.42, 0), (.42, 0), (.42, .62)] + [(math.cos(a) * .505, .90 + math.sin(a) * .505) for a in [math.radians(-35 - i * 11) for i in range(11)]] + [(-.42, .62)], .20, (x, 0, 0), (0, 0, 90), "base", .008) if k.d < 2 else k.box((.2, .84, .55), (x, 0, .27), (0, 0, 0), "base", 0)
    k.lathe([(.17, 1.36), (.17, 1.54), (.13, 1.61), (0, 1.63)], (0, 0, 0), "cap", 20); k.tube([(.10, -.16, 1.48), (.10, -.55, 1.48), (.10, -.62, 1.40), (.10, -.62, .02)], .014, "steel"); k.box((.36, .012, .20), (.8, -.497, .95), (4, 0, 0), "cap", .002)
    for s in (-1, 1): k.tube([(s * .75, -.06, 1.38), (s * .75, -.05, 1.46), (s * .75, .05, 1.46), (s * .75, .06, 1.38)], .012, "body")
    k.solid((3.1, .85, .9), (0, 0, .90)); k.solid((2.0, .84, .5), (0, 0, .25))


def tank_day(k):
    """Wall-side fuel tank on two trestles, 1.4 long (x), 0.8 across, 1.85 high, sight glass and tap to -y."""
    tank_lying(k, .40, 1.4, 1.40, "body", .4)
    for x in (-.42, .42): k.box((.07, .72, .07), (x, 0, .97), (0, 0, 0), "steel", .005); [bar(k, (x, s * .34, 0), (x, s * .28, .95), .06, .06, "steel", up=(1, 0, 0)) for s in (-1, 1)]; k.box((.04, .60, .05), (x, 0, .30), (0, 0, 0), "steel", .004)
    rod(k, (0, 0, 1.78), (0, 0, 1.86), .07, "steel"); k.tube([(.45, -.38, 1.25), (.45, -.46, 1.25), (.45, -.46, 1.62), (.45, -.34, 1.62)], .010, "cap"); k.tube([(0, 0, 1.01), (0, 0, .75), (0, -.20, .62), (0, -.30, .62)], .018, "steel"); k.box((.08, .02, .02), (0, -.24, .66), (0, 0, 0), "cap", .003); k.solid((1.35, .76, .85), (0, 0, 1.4)); k.solid((.95, .7, .95), (0, 0, .48))


def tank_fuel_bunded(k):
    """Bulk diesel tank, 6.8 long (x), 2.3 across, centre at z 1.65 on two saddles; manhole, vent and outlet at x +2.7."""
    tank_lying(k, 1.15, 6.78, 1.65, "body", .34)
    for x in (-1.9, 1.9): k.box((.36, 1.9, .80), (x, 0, .40), (0, 0, 0), "base", .015); [k.box((.36, .30, .55), (x, s * .92, .95), (s * 24, 0, 0), "base", .01) for s in (-1, 1)]
    for x in (-1.9, 0, 1.9): ring(k, [(1.15, -.04), (1.165, -.04), (1.165, .04), (1.15, .04)], (x, 0, 1.65), "steel", (0, 90, 0), N3(k))
    k.lathe([(.30, 2.70), (.30, 3.02), (.35, 3.02), (.35, 3.07), (0, 3.08)], (-.8, 0, 0), "body", 20); k.tube([(1.1, 0, 2.75), (1.1, 0, 3.85), (1.1, .08, 3.95), (1.1, .16, 3.88)], .035, "steel"); k.tube([(2.7, 0, .60), (2.7, 0, .30), (2.8, 0, .26), (3.8, 0, .26)], .05, "steel"); rod(k, (2.7, 0, .42), (2.7, 0, .52), .11, "steel")
    k.box((.80, .012, .36), (0, -1.158, 1.65), (0, 0, 0), "cap", .002); k.solid((6.5, 1.7, 2.1), (0, 0, 1.65)); k.solid((4.2, 1.9, .8), (0, 0, .4))


def tank_corrugated(k):
    """Rainwater tank in ribbed sheet, 2.76 across, 2.75 high, conical lid, tap to -y, on a slab 0.25."""
    k.lathe([(1.55, 0), (1.55, .25)], (0, 0, 0), "base", N3(k)); p = []
    for i in range((25, 9, 1)[k.d]): q = (24, 8, 1)[k.d]; p.append((1.36 + (.022 if i % 2 else 0), .25 + 2.28 * i / q))
    k.lathe(p + [(1.36, 2.53), (1.42, 2.55), (.40, 2.92), (.40, 2.98), (0, 3.0)], (0, 0, 0), "body", (34, 18, 10)[k.d]); k.tube([(0, -1.34, .42), (0, -1.52, .42), (0, -1.55, .38), (0, -1.55, .32)], .022, "cap"); k.tube([(1.3, .4, 2.4), (1.48, .45, 2.35), (1.48, .45, .1)], .04, "body"); k.solid((2.55, 1.9, 2.6), (0, 0, 1.3)); k.solid((1.9, 2.55, 2.6), (0, 0, 1.3))


def water_tank_stave(k):
    """Stave tank on a braced timber stand, 3.2 across the roof, 5.9 high, legs 2.1 apart: seven hoops, cone roof, outlet pipe, ladder on -x."""
    r0, r1, z0, z1 = 1.42, 1.36, 2.86, 5.10
    for a in (-1, 1):
        for b in (-1, 1): k.box((.20, .20, 2.42), (a * 1.05, b * 1.05, 1.29), (0, 0, 0), "wood", .01); k.box((.48, .48, .5), (a * 1.05, b * 1.05, -.13), (0, 0, 0), "base", .01)
        for u, v in ((-1, 1), (1, -1)): bar(k, (u * 1.05, a * 1.18, .5), (v * 1.05, a * 1.18, 2.2), .05, .14, "wood"); bar(k, (a * 1.18, u * 1.05, .5), (a * 1.18, v * 1.05, 2.2), .05, .14, "wood")
        k.box((3.0, .16, .24), (0, a * 1.05, 2.62), (0, 0, 0), "wood", .008)
    for i in range((9, 9, 3)[k.d]): n = (9, 9, 3)[k.d]; lite(k, (.10, 3.0, .12), (-1.4 + 2.8 * i / (n - 1), 0, 2.80), (0, 0, 0), "wood")
    n = (30, 16, 10)[k.d]
    for i in range(n):
        a0, a1 = 2 * math.pi * i / n, 2 * math.pi * (i + 1) / n; k.sheet(lambda u, v, a0=a0, a1=a1: (lambda a, r: (math.cos(a) * r, math.sin(a) * r, z0 + (z1 - z0) * v))(a0 + (a1 - a0) * (.012 + .976 * u), r0 + (r1 - r0) * v), 1, 1, "stave", .05, uvf=lambda u, v, i=i: (v * 2.2 + i * .31, i * .17 + u * .3), sharp=20)
    for j in range((7, 5, 0)[k.d]): q = (7, 5, 1)[k.d]; t = (j + .4) / q; ring(k, [(r0 + (r1 - r0) * t + .025, 0), (r0 + (r1 - r0) * t + .038, 0), (r0 + (r1 - r0) * t + .038, .04), (r0 + (r1 - r0) * t + .025, .04)], (0, 0, z0 + (z1 - z0) * t), "iron", sides=n)
    k.lathe([(1.60, 5.05), (1.62, 5.08), (.05, 5.95), (.06, 6.05), (0, 6.12)], (0, 0, 0), "iron", (12, 12, 8)[k.d]); k.lathe([(r0 - .05, z0 + .05), (0, z0 + .05)], (0, 0, 0), "wood", n)
    rod(k, (0, 0, -.3), (0, 0, 2.75), .06, "iron"); k.tube([(1.5, 0, -.2), (1.5, 0, 4.85), (1.30, 0, 4.9)], .035, "iron"); [k.box((.03, .05, 5.0), (-1.64, s * .2, 2.5), (0, 0, 0), "iron", .003) for s in (-1, 1)]
    for i in range((16, 8, 0)[k.d]): z = .4 + i * (.3 if k.d == 0 else .6); rod(k, (-1.64, -.2, z), (-1.64, .2, z), .012, "iron", 6)
    k.solid((2.5, 2.5, 3.0), (0, 0, 4.2)); [k.solid((.25, .25, 2.7), (a * 1.05, b * 1.05, 1.35)) for a in (-1, 1) for b in (-1, 1)]


def fire_finder(k):
    """Lookout's fire finder: map disc with a sighting bar on a post, 0.84 across, 1.20 high."""
    k.lathe([(.17, 0), (.17, .04), (.10, .06), (.085, .10), (.085, .88), (.16, .91), (.40, .92), (.42, .93), (.42, .955), (0, .955)], (0, 0, 0), "wood", N3(k)); k.lathe([(.36, .956), (0, .957)], (0, 0, 0), "face", N3(k)); ring(k, [(.355, .955), (.40, .955), (.40, .972), (.355, .972)], (0, 0, 0), "brass", sides=N3(k)); k.box((.74, .035, .014), (0, 0, .985), (0, 0, 22), "brass", .003)
    for s in (-1, 1): k.box((.012, .045, .21), (math.cos(math.radians(22)) * .34 * s, math.sin(math.radians(22)) * .34 * s, 1.09), (0, 0, 22), "brass", .002)
    k.solid((.5, .5, .98), (0, 0, .49))


def winder_mine(k):
    """Winding engine in one: rope drum (axis y, centre x 0, z 1.35, 2.2 across, 2.0 wide), brake ring, spur wheel, bearings, pinion and motor at x -2.65, three hand levers. 4.6 x 3.8 x 2.5."""
    Y = lambda p, c, m, n=None: k.lathe(p, c, m, n or (32, 18, 10)[k.d], (-90, 0, 0)); d = (0, 0, 1.35)
    Y([(0, -1.0), (1.10, -1.0), (1.10, -.93), (.78, -.92), (.78, .92), (1.10, .93), (1.10, 1.0), (0, 1.0)], d, "iron"); rod(k, (0, -1.7, 1.35), (0, 1.9, 1.35), .09, "steel")
    for i in range((14, 6, 0)[k.d]): ring(k, [(.78, -.03), (.82, 0), (.78, .03)], (0, -.80 + i * (.062 if k.d == 0 else .13), 1.35), "rope", (90, 0, 0), (24, 12, 8)[k.d])
    ring(k, [(.84, -.08), (.98, -.08), (.98, .08), (.84, .08)], (0, 1.38, 1.35), "iron", (90, 0, 0), (32, 18, 10)[k.d])
    for i in range(6): a = i * math.pi / 3; bar(k, (0, 1.38, 1.35), (math.cos(a) * .88, 1.38, 1.35 + math.sin(a) * .88), .08, .11, "iron", up=(0, 1, 0))
    for i in range((36, 18, 0)[k.d]): a = 2 * math.pi * i / (36 if k.d == 0 else 18); k.box((.07, .16, .07), (math.cos(a) * 1.0, 1.38, 1.35 + math.sin(a) * 1.0), (0, -a * 57.3, 0), "iron", 0)
    for y in (-1.45, 1.75): k.prism([(-.30, 0), (.30, 0), (.18, 1.15), (.18, 1.45), (.10, 1.56), (-.10, 1.56), (-.18, 1.45), (-.18, 1.15)], .26, (0, y, 0), (0, 0, 0), "steel", .012)
    x = -1.25; Y([(0, -.2), (.24, -.2), (.24, .2), (0, .2)], (x, 1.38, 1.0), "steel", 18); rod(k, (x, .5, 1.0), (x, 1.9, 1.0), .05, "steel"); [k.box((.30, .16, 1.05), (x, y, .52), (0, 0, 0), "steel", .01) for y in (.62, 1.85)]
    k.lathe([(0, -.70), (.36, -.70), (.42, -.62), (.42, .52), (.30, .62), (.08, .66), (.06, 1.25), (0, 1.25)], (-2.65, .9, .98), "body", N3(k), (0, 90, 0)); k.box((1.1, .74, .50), (-2.68, .9, .34), (0, 0, 0), "body", .015); k.box((.44, .30, .28), (-2.7, .9, 1.48), (0, 0, 0), "body", .012)
    for i in range(3): bar(k, (-1.6, -2.2 + i * .25, .08), (-1.82 - .06 * i, -2.2 + i * .25, 1.35), .05, .03, "steel", up=(0, 1, 0)); k.lathe([(0, -.03), (.03, -.01), (.03, .02), (0, .035)], (-1.82 - .06 * i, -2.2 + i * .25, 1.37), "body", 10)
    k.box((.5, .8, .08), (-1.6, -1.95, .04), (0, 0, 0), "steel", .006); k.solid((2.2, 2.2, 2.4), (0, 0, 1.25)); k.solid((.6, 3.7, 1.5), (0, .1, .75)); k.solid((2.6, 1.0, 1.4), (-2.0, 1.1, .7)); k.solid((.5, .8, 1.2), (-1.65, -1.95, .6))


def sheave_wheel(k):
    """Headframe rope wheel, 2.04 across, axle along y through the origin, with two bearing blocks reaching 0.60 down."""
    ring(k, [(.86, -.07), (1.02, -.07), (.95, -.02), (.95, .02), (1.02, .07), (.86, .07)], (0, 0, 0), "iron", (90, 0, 0), (32, 18, 10)[k.d]); rod(k, (0, -.5, 0), (0, .5, 0), .07, "steel"); rod(k, (0, -.13, 0), (0, .13, 0), .16, "iron")
    for i in range(8): a = i * math.pi / 4; bar(k, (math.cos(a) * .12, 0, math.sin(a) * .12), (math.cos(a) * .88, 0, math.sin(a) * .88), .06, .06, "iron", up=(0, 1, 0))
    for s in (-1, 1): k.prism([(-.24, -.60), (.24, -.60), (.15, -.05), (.10, .13), (-.10, .13), (-.15, -.05)], .20, (0, s * .42, 0), (0, 0, 0), "steel", .01)
    k.solid((1.9, .3, 1.9), (0, 0, 0))


def cage_mine(k):
    """Man-riding cage, 1.4 x 1.6 x 2.25 with a chain bridle to z 2.95; open to -x and +x."""
    for a in (-1, 1):
        for b in (-1, 1): k.box((.07, .07, 2.2), (a * .67, b * .77, 1.1), (0, 0, 0), "iron", .004); k.tube([(a * .67, b * .77, 2.24), (0, 0, 2.92)], .014, "steel", sides=(6, 4, 3)[k.d])
        for z in (.04, 1.05, 2.18): k.box((1.4, .07, .08), (0, a * .77, z), (0, 0, 0), "iron", .004)
        for z in (.04, 2.18): k.box((.07, 1.6, .08), (a * .67, 0, z), (0, 0, 0), "iron", .004)
        for i in range((9, 5, 0)[k.d]): x = -.56 + 1.12 * i / (8 if k.d == 0 else 4); k.box((.012, .012, 1.0), (x, a * .77, .55), (0, 0, 0), "steel", 0)
    k.box((1.36, 1.56, .04), (0, 0, .02), (0, 0, 0), "steel", 0); k.sheet(lambda u, v: ((u - .5) * 1.6, (v - .5) * 1.8, 2.36 - .5 * abs(v - .5) ** 1.5 * .9), 1, 8, "iron", .012, sharp=30); ring(k, [(.05, -.012), (.074, -.012), (.074, .012), (.05, .012)], (0, 0, 2.95), "steel", (90, 0, 0), 14); k.solid((1.4, 1.6, .06), (0, 0, .03)); [k.solid((1.4, .06, 2.2), (0, s * .77, 1.1)) for s in (-1, 1)]


def tippler_mine(k):
    """Rotary tipping frame for one tub: two hoops 2.06 across (axis y, 1.0 apart), centre at z 0.75, joined by angles, on a sleeper base with rollers; the track runs along y."""
    for y in (-.5, .5): ring(k, [(.95, -.045), (1.03, -.045), (1.03, .045), (.95, .045)], (0, y, .78), "iron", (90, 0, 0), (30, 16, 9)[k.d]); k.box((1.1, .10, .10), (0, y, -.14), (0, 0, 0), "steel", .006); [rod(k, (s * .62, y - .07, -.02), (s * .62, y + .07, -.02), .09, "steel", 14) for s in (-1, 1)]
    for a in (40, 140, 205, 335): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); k.box((.08, 1.1, .08), (c * .98, 0, .78 + s * .98), (0, -a, 0), "iron", .005)
    for s in (-1, 1): k.box((.05, 1.2, .07), (s * .3, 0, -.02), (0, 0, 0), "steel", .004)
    k.tube([(1.02, .5, .9), (1.25, .5, 1.3), (1.30, .5, 1.75)], .018, "steel")


def furnace_assay(k):
    """Small brick muffle furnace with iron doors, 0.95 x 1.05 x 1.05, door to -y, flue stub at the back centre, top 1.30."""
    for i in range((13, 7, 1)[k.d]): n = (13, 7, 1)[k.d]; h = .95 / n; lite(k, (.94 - .006 * (i % 2), 1.0 - .006 * (i % 2), h - (.004 if k.d < 2 else 0)), (0, 0, h * (i + .5)), (0, 0, 0), "brick", .004)
    k.box((1.02, 1.08, .06), (0, 0, .98), (0, 0, 0), "brick", .01); k.box((.46, .03, .32), (0, -.51, .62), (0, 0, 0), "iron", .008); k.box((.36, .03, .24), (0, -.53, .62), (0, 0, 0), "iron", .012); k.box((.46, .03, .18), (0, -.51, .25), (0, 0, 0), "iron", .008); k.tube([(.12, -.545, .62), (.12, -.59, .62), (.06, -.595, .62)], .009, "steel"); k.box((.12, .012, .05), (0, -.55, .62), (0, 0, 0), "glow", .002)
    for x in (-.40, .40): k.box((.04, .02, .92), (x, -.51, .47), (0, 0, 0), "iron", .003)
    k.lathe([(.10, 1.0), (.10, 1.30)], (0, .25, 0), "iron", 16); k.solid((.95, 1.02, 1.0), (0, 0, .5))


def scale_balance(k):
    """Brass assay balance on a wooden foot, 0.52 wide, 0.44 high."""
    k.box((.40, .20, .035), (0, 0, .018), (0, 0, 0), "wood", .006); k.box((.10, .012, .015), (0, -.103, .02), (0, 0, 0), "brass", .002); k.lathe([(.045, .035), (.018, .055), (.011, .08), (.011, .36), (.016, .38), (0, .42)], (0, 0, 0), "brass", 16); k.tube([(-.22, 0, .365), (-.10, 0, .378), (0, 0, .372), (.10, 0, .385), (.22, 0, .378)], [.004, .006, .008, .006, .004], "brass", flat=.6)
    for s, z in ((-1, .365), (1, .378)):
        for a in (0, 120, 240): c, q = math.cos(math.radians(a)), math.sin(math.radians(a)); k.tube([(s * .22, 0, z), (s * .22 + c * .068, q * .068, z - .235)], .0012, "brass", sides=3)
        k.lathe([(0, 0), (.045, .004), (.072, .020), (.070, .021), (.044, .008), (0, .005)], (s * .22, 0, z - .25), "brass", (20, 12, 7)[k.d])
    k.solid((.4, .2, .3), (0, 0, .15))


def ingots_gold(k):
    """Thirty bars in two rows on a short pallet, 0.75 x 0.85 x 0.32."""
    for y in (-.32, 0, .32): lite(k, (.74, .12, .05), (0, y, .025));
    for i in range(5): lite(k, (.13, .84, .022), (-.30 + i * .15, 0, .061))
    o = lambda s: [(-.05 * s, 0), (.05 * s, 0), (.034 * s, .055), (-.034 * s, .055)]
    for l in range(4):
        for i in range(5 - l):
            for r in (-1, 1): k.prism(o(1), .25, (r * .15 + .004 * ((i + l) % 3 - 1), -.24 + (i + l * .5) * .12, .073 + l * .057), (0, 0, 90), "gold", .005)
    k.solid((.74, .84, .3), (0, 0, .15))


def gearbox_stand(k):
    """Crusher gearbox out for repair, on two trestles: 2.75 long (x), 1.1 deep, 1.45 high."""
    z = .72; k.box((1.5, .84, .34), (0, 0, z + .18), (0, 0, 0), "body", .03); k.box((1.5, .84, .32), (0, 0, z + .53), (0, 0, 0), "body", .05); k.box((1.62, .94, .05), (0, 0, z + .355), (0, 0, 0), "body", .006); k.box((.22, .60, .46), (-.85, 0, z + .33), (0, 0, 0), "body", .03)
    for i in range(5): k.box((.03, .98, .60), (-.6 + i * .3, 0, z + .34), (0, 0, 0), "body", .004)
    rod(k, (-1.38, 0, z + .33), (1.38, 0, z + .33), .09, "steel", N3(k)); rod(k, (1.16, 0, z + .33), (1.28, 0, z + .33), .24, "steel", N3(k)); k.lathe([(.09, 0), (.09, .06), (0, .07)], (.3, 0, z + .69), "steel", 14)
    if k.d == 0: [rod(k, (-.72 + i * .24, s * .445, z + .38), (-.72 + i * .24, s * .445, z + .41), .016, "steel", 6) for i in range(7) for s in (-1, 1)]
    for x in (-.55, .55): k.box((.10, 1.15, .10), (x, 0, .67), (0, 0, 0), "steel", .006); [bar(k, (x + u * .22, s * .55, 0), (x, s * .46, .64), .05, .05, "steel", up=(0, 1, 0)) for u in (-1, 1) for s in (-1, 1)]
    k.solid((2.0, .95, 1.4), (0, 0, .75))


def board_tools(k):
    """Shadow board with hand tools, 2.4 wide, 1.25 high, back on y 0, bottom at z 0; hang it at 1.35 m."""
    k.box((2.4, .025, 1.25), (0, -.0125, .625), (0, 0, 0), "board", .004); [k.box((2.4, .035, .04), (0, -.018, z), (0, 0, 0), "trim", .003) for z in (.02, 1.23)]
    for i in range(12): x = -1.08 + i * .125; l = .36 - .018 * i; k.box((.022, .008, l), (x, -.036, 1.10 - l / 2), (0, 0, 0), "steel", .002); k.lathe([(.032 - .001 * i, 0), (.032 - .001 * i, .010), (.014, .010)], (x, -.032, 1.10), "steel", 10, (90, 0, 0)); k.lathe([(.027 - .001 * i, 0), (.027 - .001 * i, .010), (.012, .010)], (x, -.032, 1.10 - l), "steel", 10, (90, 0, 0))
    for i in range(8): x = -1.08 + i * .11; rod(k, (x, -.045, .55), (x, -.045, .43), .015, "grip", 8); rod(k, (x, -.045, .43), (x, -.045, .30 - .02 * (i % 4)), .004, "steel", 5)
    for x, h in ((.58, .36), (.78, .30), (.98, .33)): rod(k, (x, -.05, .30), (x, -.05, .30 + h), .015, "grip", 8); k.box((.12, .035, .035), (x + .01, -.05, .30 + h), (0, 0, 0), "steel", .006)
    k.prism([(-.32, -.035), (.12, -.055), (.12, .055), (-.32, .035)], .003, (.72, -.034, .96), (0, 0, 0), "steel", 0); k.box((.14, .03, .12), (.90, -.04, .96), (0, 0, 0), "grip", .02); k.tube([(-.20, -.04, .42), (-.20, -.04, .20), (-.08, -.04, .20), (-.08, -.04, .42)], .009, "steel"); k.box((.04, .05, .06), (-.08, -.045, .33), (0, 0, 0), "steel", .004); k.solid((2.4, .06, 1.25), (0, -.03, .625))


# ================================================================ hidden places
def rack_radio(k):
    """Valve receiver rack, 0.60 x 0.62 x 1.95, five drawers with dials and knobs to -y."""
    k.box((.60, .56, 1.95), (0, .03, .975), (0, 0, 0), "case", .01)
    for i in range(5):
        z = .28 + i * .36; k.box((.54, .03, .33), (0, -.265, z), (0, 0, 0), "case", .008); dial(k, (-.15, -.282, z + .02), .07, (90, 0, 0), needle=(-40, 30, 5, 60, -20)[i]); k.box((.26, .008, .055), (.10, -.284, z + .06), (0, 0, 0), "knob", .002)
        for j in range(4): rod(k, (-.02 + j * .075, -.28, z - .05), (-.02 + j * .075, -.305, z - .05), .016, "knob", 10)
        if k.d == 0: [k.tube([(s * .245, -.28, z - .06), (s * .245, -.315, z - .05), (s * .245, -.315, z + .05), (s * .245, -.28, z + .06)], .006, "trim", sides=6) for s in (-1, 1)]
    k.solid((.60, .60, 1.95), (0, 0, .975))


def safe_open(k):
    """Office safe standing open and empty but for papers, 0.85 x 0.70 x 1.28; door hinged on the left, turned out towards -y."""
    w, d, h, t = .85, .70, 1.28, .07
    for s in (-1, 1): k.box((t, d, h), (s * (w / 2 - t / 2), 0, h / 2), (0, 0, 0), "body", .012); k.box((w, d, t), (0, 0, h / 2 + s * (h / 2 - t / 2)), (0, 0, 0), "body", .012)
    k.box((w, t, h), (0, d / 2 - t / 2, h / 2), (0, 0, 0), "body", .012); k.box((w - 2 * t, d - .16, .02), (0, .03, .66), (0, 0, 0), "steel", .003); k.box((.24, .32, .05), (.1, .05, .70), (0, 0, 14), "paper", .002); k.box((.30, .22, .004), (-.1, -.05, .674), (0, 0, -20), "paper", 0)
    with moved(k, (-w / 2, -d / 2, 0), (0, 0, -112)):
        k.box((w, .10, h - .02), (w / 2, -.05, h / 2), (0, 0, 0), "body", .012); k.box((w - .2, .04, h - .2), (w / 2, .02, h / 2), (0, 0, 0), "steel", .006); k.lathe([(.055, 0), (.050, .03), (0, .034)], (w * .55, -.10, .80), "steel", 20, (90, 0, 0)); rod(k, (w * .55, -.10, .62), (w * .55, -.16, .62), .018, "steel", 10)
        for a in range(3): q = math.radians(a * 120 + 30); rod(k, (w * .55, -.155, .62), (w * .55 + math.cos(q) * .10, -.155, .62 + math.sin(q) * .10), .010, "steel", 8)
        for z in (.35, .64, .95): rod(k, (w - .02, .02, z), (w + .03, .02, z), .018, "steel", 10)
    k.solid((w, d, h), (0, 0, h / 2)); k.solid((.12, .85, h), (-w / 2 - .16, -d / 2 - .40, h / 2), (0, 0, -22))


def wheel_spoked(k, r, at, turn, mat="wood"):
    with moved(k, at, turn):
        ring(k, [(r - .085, -.032), (r - .008, -.032), (r - .008, .032), (r - .085, .032)], (0, 0, 0), mat, sides=N3(k)); ring(k, [(r - .008, -.032), (r, -.032), (r, .032), (r - .008, .032)], (0, 0, 0), "iron", sides=N3(k)); k.lathe([(.055, -.13), (.085, -.10), (.10, 0), (.085, .10), (.055, .13), (0, .13)], (0, 0, 0), mat, 16); ring(k, [(.086, -.09), (.094, -.09), (.094, -.06), (.086, -.06)], (0, 0, 0), "iron", sides=14)
        for i in range(12): a = i * math.pi / 6; rod(k, (math.cos(a) * .08, math.sin(a) * .08, 0), (math.cos(a) * (r - .075), math.sin(a) * (r - .075), 0), .020, mat, 7, .016)


def wheel_wagon(k):
    """Spoked wagon wheel leaning back at y +0.30, 1.16 across."""
    wheel_spoked(k, .58, (0, .15, .565), (76, 0, 10)); k.solid((1.0, .2, 1.1), (0, .15, .55), (-14, 0, 0))


def wagon_broken(k):
    """Farm wagon that lost a wheel: bed 3.4 (x) x 1.4 tilting to -y, pole on the ground at +x, the fourth wheel lying at (1.5, -1.9). 1.6 high."""
    a = -9
    with moved(k, (0, 0, .74), (a, 0, 0)):
        for i in range(7): lite(k, (3.4, .195, .04), (0, -.62 + i * .205, 0), (0, 0, 0), "wood", .004)
        for s in (-1, 1):
            k.box((3.2, .09, .12), (0, s * .45, -.09), (0, 0, 0), "wood", .008)
            for j in range(2): lite(k, (3.4, .03, .20), (0, s * .72, .14 + j * .215), (0, 0, 0), "wood", .004)
            for x in (-1.5, 0, 1.5): k.box((.07, .05, .55), (x, s * .755, .18), (0, 0, 0), "wood", .005)
        for x in (-1.15, 1.15): k.box((.12, 1.9, .12), (x, 0, -.20), (0, 0, 0), "wood", .008)
        lite(k, (.03, 1.42, .30), (-1.7, 0, .17), (0, 0, 0), "wood", .004)
    for x, y, r, t in ((-1.15, .98, .66, 81), (1.15, .98, .66, 81), (-1.15, -.98, .50, 83)): wheel_spoked(k, r, (x, y, r - .01), (t + (0 if y > 0 else 12), 0, 0))
    wheel_spoked(k, .56, (1.5, -1.9, .06), (3, 4, 0)); bar(k, (1.5, .05, .52), (3.9, -.25, .06), .10, .10, "wood"); k.box((.22, .22, .10), (1.15, -.98, .05), (0, 0, 12), "wood", .01)
    k.solid((3.4, 1.5, .60), (0, 0, .85), (a, 0, 0)); k.solid((2.6, 1.7, .5), (0, .1, .30))


def well_covered(k):
    """Stone well, 2.3 across, kerb 0.90 high, half closed with boards and a stone, windlass under a shingle roof 2.65 high."""
    q = random.Random(5)
    for j in range(4):
        n = (15, 11, 8)[k.d]
        for i in range(n): a = 2 * math.pi * (i + .5 * (j % 2)) / n; k.box((.24, 2 * math.pi * .98 / n * .97, .205), (math.cos(a) * .98, math.sin(a) * .98, .10 + j * .213), (0, 0, math.degrees(a)), "stone", q.uniform(.02, .04))
    ring(k, [(.78, .84), (1.14, .84), (1.14, .92), (.78, .92)], (0, 0, 0), "stone", sides=N3(k)); k.lathe([(.80, .12), (0, .12)], (0, 0, 0), "dark", 14)
    for i, y in enumerate((-.62, -.38, -.14, .10, .58)): lite(k, (2.0 + .1 * (i % 2), .22, .045), (.03 * i, y, .945), (0, 0, (-1, 2, 0, -2, 7)[i]), "wood", .005)
    rock(k, (.15, -.2, 1.06), .24, "stone", (1.1, .95, .6), 3)
    for s in (-1, 1): k.box((.13, .13, 2.75), (s * 1.27, 0, .95), (0, 0, 0), "wood", .008); [bar(k, (s * 1.27, t * .9, 2.08), (s * 1.27, 0, 2.55), .07, .09, "wood", up=(1, 0, 0)) for t in (-1, 1)]
    rod(k, (-1.45, 0, 1.6), (1.45, 0, 1.6), .085, "wood"); k.tube([(1.45, 0, 1.6), (1.50, 0, 1.6), (1.50, 0, 1.25), (1.68, 0, 1.25)], .018, "dark")
    for t in (-1, 1): k.sheet(lambda u, v, t=t: ((u - .5) * 3.1, t * (1.12 - 1.12 * v), 2.05 + .60 * v), 1, 1, "wood", .03); [lite(k, (3.12, .24, .022), (0, t * (1.0 - .21 * i), 2.135 + .112 * i), (-28 * t, 0, 0), "wood", .003) for i in range((5, 0, 0)[k.d])]
    k.solid((2.1, 1.5, .95), (0, 0, .47)); k.solid((1.5, 2.1, .95), (0, 0, .47)); [k.solid((.14, .14, 2.3), (s * 1.27, 0, 1.15)) for s in (-1, 1)]


def windsock_pole(k):
    """Pole 6.2 m with a striped sock blowing towards +x, half filled."""
    rod(k, (0, 0, -.3), (0, 0, 6.2), .055, "pole", 12, .035); ring(k, [(.40, -.014), (.428, -.014), (.428, .014), (.40, .014)], (.14, 0, 6.05), "pole", (0, 90, 0), 20); k.tube([(0, 0, 5.75), (.14, 0, 5.64)], .014, "pole"); k.tube([(0, 0, 6.18), (.14, 0, 6.46)], .014, "pole"); p = Vector((.14, 0, 6.05)); d = 0
    for i in range(5):
        a = -.10 - .13 * i; q = p + Vector((math.cos(a), 0, math.sin(a))) * .55; r0, r1 = .41 - i * .053, .41 - (i + 1) * .053; e = Vector((-math.sin(a), 0, math.cos(a)))
        k.sheet(lambda u, v, p=p, q=q, r0=r0, r1=r1, e=e: tuple(p.lerp(q, v) + (Vector((0, 1, 0)) * math.cos(2 * math.pi * u) + e * math.sin(2 * math.pi * u)) * (r0 + (r1 - r0) * v) * (1 + .02 * math.sin(u * 25))), 16, 2, "red" if i % 2 == 0 else "white", .005); p = q
    k.solid((.12, .12, 6.2), (0, 0, 3.1))


def solar_rack(k):
    """Eight panels in two rows on a steel frame, 4.5 wide (x), tilted 37 degrees to -y, 0.55 to 2.7 high."""
    a = 37; c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); P = lambda x, v, o=0: (x, -1.25 + v * c - o * s, .70 + v * s + o * c)
    for i in range(4):
        for j in range(2):
            x = -1.65 + i * 1.1; k.box((1.06, 1.52, .035), P(x, .77 + j * 1.55), (a, 0, 0), "frame", .004); k.box((1.01, 1.47, .006), P(x, .77 + j * 1.55, .018), (a, 0, 0), "cell", 0)
            if k.d == 0: [k.box((.005, 1.46, .002), P(x - .505 + u * .2525, .77 + j * 1.55, .0225), (a, 0, 0), "frame", 0) for u in (1, 2, 3)]; [k.box((1.0, .005, .002), P(x, .03 + v * .245 + j * 1.55, .0225), (a, 0, 0), "frame", 0) for v in range(1, 6)]
    for x in (-1.9, 0, 1.9): bar(k, P(x, 0, -.05), P(x, 3.1, -.05), .05, .07, "steel"); bar(k, (x, P(0, .35)[1], -.4), P(x, .35, -.06), .07, .07, "steel"); bar(k, (x, P(0, 2.75)[1], -.4), P(x, 2.75, -.06), .07, .07, "steel"); bar(k, (x, P(0, .35)[1], .15), P(x, 2.2, -.08), .04, .04, "steel")
    k.box((.32, .14, .42), (1.9, 1.05, 1.0), (0, 0, 0), "steel", .01); k.solid((4.5, 3.05, .10), (0, 0, 1.62), (a, 0, 0)); [k.solid((.1, .1, 2.2), (x, .95, 1.1)) for x in (-1.9, 1.9)]


def wind_generator(k):
    """Small wind turbine on a guyed mast, hub at 9.5 m, three blades 1.35 m facing -y, guys out to 4.2 m."""
    rod(k, (0, 0, -.3), (0, 0, 9.4), .07, "steel", 12, .055); k.lathe([(.0, -.42), (.07, -.38), (.12, -.28), (.13, .25), (.09, .42), (0, .45)], (0, 0, 9.52), "steel", 16, (-90, 0, 0)); k.box((.02, .85, .05), (0, .80, 9.56), (0, 0, 0), "steel", .003); k.prism([(-.25, -.18), (.22, -.30), (.30, .32), (-.10, .28)], .015, (0, 1.30, 9.60), (0, 0, 90), "blade", .004)
    for i in range(3):
        a = .5 + i * 2.094; e = Vector((math.cos(a), 0, math.sin(a))); t = Vector((-math.sin(a), 0, math.cos(a)))
        k.sheet(lambda u, v, e=e, t=t: tuple(Vector((0, -.40, 9.52)) + e * (.08 + 1.28 * v) + t * ((u - .35) * (.17 - .10 * v)) + Vector((0, (u - .35) * (.09 - .07 * v), 0))), 3, 6, "blade", .014)
    for i in range(3): a = i * 2.094 + .3; k.tube([(0, 0, 7.6), (math.cos(a) * 4.2, math.sin(a) * 4.2, .05)], .006, "steel", sides=3); bar(k, (math.cos(a) * 4.15, math.sin(a) * 4.15, .10), (math.cos(a) * 4.3, math.sin(a) * 4.3, -.25), .05, .05, "steel")
    k.solid((.15, .15, 9.4), (0, 0, 4.7))


def telescope_refractor(k):
    """Observatory refractor on its pier: tube 3.9 m, aimed to +x and 38 degrees up, axis at (0, 0.42, 1.32); pier foot at z -0.70."""
    d = Vector((.7888, 0, .6147)); o = Vector((0, .42, .62)); k.lathe([(.24, -1.25), (.20, 0), (.14, .06), (.14, .48), (0, .50)], (0, 0, 0), "steel", N3(k)); rod(k, (0, -.5, .6), (0, .30, .6), .09, "steel"); rod(k, (0, -.78, .6), (0, -.50, .6), .20, "steel", N3(k)); rod(k, (0, .24, .6), (0, .30, .6), .16, "steel", N3(k))
    k.lathe([(0, 0), (.06, 0), (.10, .05), (.10, .30), (.15, .36), (.15, 2.10), (.18, 2.12), (.18, 2.50), (.165, 2.50), (.165, 2.16), (0, 2.15)], o - d * 1.15, "tube", N3(k), aim(d)); rod(k, o - d * 1.42, o - d * 1.14, .045, "steel"); rod(k, o - d * 1.50, o - d * 1.41, .03, "brass"); q = o + Vector((0, .20, .12)); rod(k, q - d * .9, q - d * .1, .034, "steel"); [ring(k, [(.15, -.04), (.176, -.04), (.176, .04), (.15, .04)], o + d * u, "brass", aim(d), 22) for u in (-.3, .3, .8)]
    ring(k, [(.15, -.01), (.17, -.01), (.17, .01), (.15, .01)], o - d * .98 + Vector((0, -.16, 0)), "brass", (90, 0, 0), 18); k.solid((.4, .4, 1.2), (0, 0, -.1)); k.solid((3.4, .35, .35), tuple(o + d * .3), (0, -38, 0))


def telescope_tripod(k):
    """Field glass on a tripod, 1.32 high, looking to -y."""
    for i in range(3): a = math.radians(90 + 120 * i); c, s = math.cos(a), math.sin(a); rod(k, (c * .03, s * .03, 1.10), (c * .20, s * .20, .55), .014, "leg", 8); rod(k, (c * .19, s * .19, .58), (c * .37, s * .37, 0), .009, "leg", 8)
    rod(k, (0, 0, 1.06), (0, 0, 1.21), .022, "steel", 12); k.box((.05, .10, .03), (0, 0, 1.22), (0, 0, 0), "steel", .004); k.lathe([(0, 0), (.020, 0), (.020, .06), (.026, .07), (.026, .20), (.035, .22), (.035, .42), (.040, .43), (.040, .50), (0, .495)], (0, .22, 1.24), "tube", 18, (86, 0, 0)); k.tube([(0, .10, 1.21), (.05, .22, 1.10)], .006, "steel"); k.solid((.3, .3, 1.2), (0, 0, .6))


def radar_sail(k):
    """Search radar aerial, 9 m wide, 3.3 high, curved mesh facing -y on its turntable; origin on the turning axis 1.7 above the pedestal, feed horn at y -2.9."""
    P = lambda x, z: Vector((x, .55 - (x * x + z * z) / 13, z)); ZM = lambda x: 1.65 * math.sqrt(max(.12, 1 - x * x / 24)); n = (12, 8, 6)[k.d]
    for i in range(n + 1):
        x = -4.5 + 9 * i / n; zm = ZM(x); k.tube([tuple(P(x, -zm + 2 * zm * j / 6)) for j in range(7)], .026, "steel", sides=(5, 4, 3)[k.d])
    for s in (-1, 1): k.tube([tuple(P(-4.5 + 9 * i / 16, s * ZM(-4.5 + 9 * i / 16))) for i in range(17)], .035, "steel", sides=(6, 4, 3)[k.d])
    for j in range((15, 7, 0)[k.d]):
        z = -1.5 + 3.0 * j / (14 if k.d == 0 else 6); w = 4.5 if abs(z) < ZM(4.5) else math.sqrt(max(0, 24 * (1 - (z / 1.65) ** 2))); w = min(4.5, w)
        if w > .4: k.tube([tuple(P(-w + 2 * w * i / 12, z)) for i in range(13)], .009, "steel", sides=3)
    if k.d == 2: k.sheet(lambda u, v: tuple(P(-4.4 + 8.8 * u, (2 * v - 1) * ZM(-4.4 + 8.8 * u))), 8, 4, "steel", .01)
    k.box((.80, 1.0, .52), (0, .10, -1.46), (0, 0, 0), "body", .03)
    for s in (-1, 1): bar(k, (s * .35, .5, -1.3), P(s * 1.6, .7) + Vector((0, .04, 0)), .09, .09, "body"); bar(k, (s * .35, .1, -1.3), P(s * 1.6, -.9), .09, .09, "body"); bar(k, (s * .2, .5, -1.25), P(s * 4, 0) + Vector((0, .04, 0)), .07, .07, "body")
    bar(k, (0, -.3, -1.4), (0, -2.9, -.35), .09, .09, "body"); k.prism([(-.22, -.28), (.22, -.28), (.22, .28), (-.22, .28)], .30, (0, -2.9, -.18), (-15, 0, 0), "body", .02); k.lathe([(.62, -1.98), (.62, -1.72), (0, -1.72)], (0, 0, 0), "body", 24)
    k.solid((8.6, .5, 2.6), (0, 0, 0)); k.solid((1.0, 1.0, .6), (0, .1, -1.5))


def press_baling(k):
    """Car baling press, 8.0 (x) x 3.2 x 2.1: open trough, ram, two cylinders, power pack on +y."""
    for s in (-1, 1):
        k.box((5.2, .20, 1.56), (-.8, s * 1.35, .92), (0, 0, 0), "body", .02)
        for i in range(6): k.box((.14, .16, 1.70), (-3.23 + i * .98, s * 1.52, .97), (0, 0, 0), "body", .01)
        k.box((5.3, .26, .10), (-.8, s * 1.37, 1.74), (0, 0, 0), "body", .012); rod(k, (1.75, s * .6, .95), (3.7, s * .6, .95), .24, "steel", N3(k)); rod(k, (.90, s * .6, .95), (1.85, s * .6, .95), .12, "rod", N3(k)); [ring(k, [(.24, -.05), (.29, -.05), (.29, .05), (.24, .05)], (x, s * .6, .95), "steel", (0, 90, 0), N3(k)) for x in (1.82, 2.6)]
    k.box((.26, 2.9, 1.96), (-3.48, 0, 1.12), (0, 0, 0), "body", .02); k.box((5.2, 2.5, .12), (-.8, 0, .20), (0, 0, 0), "steel", .008); k.box((.26, 2.44, 1.40), (.82, 0, .96), (0, 0, 0), "steel", .015); k.box((.50, 2.4, 1.46), (3.85, 0, .87), (0, 0, 0), "steel", .02); [k.box((8.0, .22, .14), (0, s * 1.1, .07), (0, 0, 0), "steel", .01) for s in (-1, 1)]
    k.box((1.6, .85, 1.20), (3.0, 1.97, .74), (0, 0, 0), "pack", .03); [k.box((1.2, .02, .03), (3.0, 2.40, .5 + i * .09), (0, 0, 0), "steel", 0) for i in range((7, 3, 0)[k.d])]; k.tube([(2.4, 1.6, 1.2), (2.2, 1.0, 1.55), (2.0, .7, 1.25)], .035, "steel"); k.tube([(2.6, 1.6, 1.2), (3.0, .3, 1.65), (3.4, -.55, 1.25)], .035, "steel"); rod(k, (3.5, 2.1, 1.3), (3.5, 2.1, 1.9), .05, "steel")
    [k.solid((5.2, .3, 1.75), (-.8, s * 1.4, .9)) for s in (-1, 1)]; k.solid((.3, 2.9, 2.1), (-3.48, 0, 1.05)); k.solid((3.2, 2.4, 1.6), (2.4, 0, .8)); k.solid((1.6, .85, 1.35), (3.0, 1.97, .7))


def mast_flood(k):
    """Yard flood mast 7.6 m with two lamp heads at x -0.5 and +0.5, z 7.25, glass down and to -y."""
    k.lathe([(.16, -.3), (.16, .03), (.09, .05), (.09, 5), (.065, 7.6), (0, 7.62)], (0, 0, 0), "steel", 14); k.box((1.4, .08, .08), (0, 0, 7.5), (0, 0, 0), "steel", .006)
    for x in (-.5, .5): k.prism([(-.18, 0), (.16, 0), (.10, .18), (-.08, .20)], .40, (x, -.02, 7.27), (0, 0, 90), "head", .015); k.box((.33, .27, .012), (x, -.03, 7.262), (0, 0, 0), "glass", .003); k.box((.04, .04, .12), (x, 0, 7.48), (0, 0, 0), "steel", .003)
    k.box((.20, .14, .30), (0, -.13, 1.4), (0, 0, 0), "head", .01); k.solid((.2, .2, 7.6), (0, 0, 3.8))


def log_deck(k):
    """Felled trunks in a pile, 5.8 long (x), 3.1 wide, 1.75 high, held by four stakes."""
    q = random.Random(9)
    for l in range(4):
        for i in range(6 - l): y = -1.25 + i * .5 + l * .25; r = q.uniform(.215, .25); o = q.uniform(-.18, .18); log(k, (-2.8 + o, y, .23 + l * .43), (2.8 + o + q.uniform(-.1, .1), y, .23 + l * .43), r, r2=r * .86, seed=i + l * 9, bend=.03)
    for x in (-1.8, 1.7): [log(k, (x, y, -.4), (x, y, 1.25), .065) for y in (-1.58, 1.58)]
    k.solid((5.7, 3.0, .9), (0, 0, .45)); k.solid((5.6, 1.9, 1.7), (0, 0, .85))


def stump_felled(k):
    """Big stump with roots, saw cut, hinge splinters and moss-dark bark, 0.95 across, 0.75 high."""
    f = lambda u, v: (lambda a, r: (math.cos(a) * r, math.sin(a) * r, -.12 + .82 * v))(2 * math.pi * u, (.27 + .20 * (1 - v) ** 3) * (1 + .13 * math.sin(5 * 2 * math.pi * u + 1) * (1 - v) ** 1.2 + .03 * math.sin(13 * 2 * math.pi * u))); k.sheet(f, 40, 7, "bark", .012, uvf=lambda u, v: (v * .9, u * 2)); k.lathe([(.265, .69), (.26, .705), (0, .705)], (0, 0, 0), "cut", N3(k)); k.box((.42, .05, .07), (0, .06, .73), (0, 0, 8), "cut", .012); [k.prism([(-.012, 0), (.012, 0), (0, .10 + .05 * (i % 3))], .012, (-.16 + i * .06, .06 + .004 * i, .74), (0, 0, 8), "cut", 0) for i in range(6)]; k.solid((.5, .5, .72), (0, 0, .36))


def log_kerb(k):
    """Half sunk parking log, 2.2 long (x), pinned with two iron bars."""
    log(k, (-1.1, 0, .11), (1.1, 0, .11), .13, bend=.01); [rod(k, (x, 0, .1), (x, 0, .275), .014, "iron", 7) for x in (-.7, .7)]; k.solid((2.2, .25, .24), (0, 0, .12))


def box_buried(k):
    """Ammunition-type tin in a dug hole, lid open: papers, a cloth and a tin inside. 0.70 x 0.42, rim 0.20 above the ground, lid to z 0.60."""
    for s in (-1, 1): k.box((.68, .012, .38), (0, s * .196, .03), (0, 0, 0), "body", .003); k.box((.012, .40, .38), (s * .336, 0, .03), (0, 0, 0), "body", .003)
    k.box((.67, .39, .012), (0, 0, -.02), (0, 0, 0), "body", 0)
    with moved(k, (0, .205, .215), (68, 0, 0)): k.box((.70, .42, .03), (0, .21, 0), (0, 0, 0), "body", .008)
    k.box((.30, .24, .045), (-.13, -.02, .01), (0, 0, 6), "paper", .004); k.box((.22, .16, .004), (-.11, 0, .036), (0, 0, -14), "paper", 0); k.cushion((.22, .20, .07), (.18, -.05, .02), (0, 0, 12), "cloth", .4)
    for s in (-1, 1): k.tube([(s * .342, -.07, .12), (s * .372, -.06, .09), (s * .372, .06, .09), (s * .342, .07, .12)], .006, "steel")
    k.box((.05, .015, .07), (.18, -.206, .17), (0, 0, 0), "steel", .003); k.box((.05, .015, .07), (-.18, -.206, .17), (0, 0, 0), "steel", .003); k.solid((.70, .42, .22), (0, 0, .1))


def post_lantern_rough(k):
    """Weathered post 2.0 high with an arm to -y, its hook at y -0.36, z 1.88; 0.3 more in the ground."""
    log(k, (0, 0, -.3), (0, .01, 2.0), .06, "wood", "wood", r2=.05, bend=.02); bar(k, (0, .06, 1.95), (0, -.42, 1.95), .05, .06, "wood"); bar(k, (0, -.03, 1.62), (0, -.28, 1.92), .04, .04, "wood"); k.tube([(0, -.36, 1.93), (0, -.36, 1.90), (0, -.375, 1.875), (0, -.36, 1.86)], .006, "iron"); k.solid((.12, .12, 2.0), (0, 0, 1.0))


PS = {"navy": {"base": "stone_pale", "steel": "metal_grey", "body": "metal_navy", "guard": "metal_yellow"}, "green": {"base": "stone_pale", "steel": "metal_grey", "body": "metal_green", "guard": "metal_yellow"}, "sky": {"base": "stone_pale", "steel": "metal_iron", "body": "metal_sky", "guard": "metal_red"}, "rust": {"base": "stone_pale", "steel": "metal_iron", "body": "metal_rust", "guard": "metal_yellow"}}
make("pump_end_suction", pump_end_suction, PS, surface="metal")
make("transformer_yard", transformer_yard, {"grey": {"body": "metal_grey", "steel": "metal_iron", "bushing": "plastic_red"}, "green": {"body": "metal_green", "steel": "metal_iron", "bushing": "metal_rust"}, "sand": {"body": "metal_sand", "steel": "metal_rust", "bushing": "plastic_red"}}, surface="metal")
TK = {"white": {"body": "metal_white", "steel": "metal_grey", "base": "stone_pale", "cap": "metal_red", "face": "plastic_white"}, "sky": {"body": "metal_sky", "steel": "metal_iron", "base": "stone_pale", "cap": "metal_yellow", "face": "plastic_white"}, "rust": {"body": "metal_rust", "steel": "metal_iron", "base": "stone_pale", "cap": "metal_yellow", "face": "plastic_white"}, "olive": {"body": "metal_olive", "steel": "metal_iron", "base": "stone_pale", "cap": "metal_brass", "face": "plastic_white"}, "steel": {"body": "metal_steel", "steel": "metal_rust", "base": "stone_pale", "cap": "metal_brass", "face": "plastic_white"}}
for n_, f_ in (("tank_pressure", tank_pressure), ("tank_propane", tank_propane), ("tank_day", tank_day), ("tank_fuel_bunded", tank_fuel_bunded), ("tank_corrugated", tank_corrugated)): make(n_, f_, TK if n_ != "tank_pressure" else {c: {**v, "face": "plastic_butter"} for c, v in TK.items()}, surface="metal")
make("water_tank_stave", water_tank_stave, {"dark": {"wood": "wood_dark", "stave": "wood_teak", "iron": "metal_iron", "base": "stone_pale"}, "grey": {"wood": "wood_bark", "stave": "wood_grey", "iron": "metal_rust", "base": "stone_pale"}, "barn": {"wood": "wood_dark", "stave": "wood_barn", "iron": "metal_iron", "base": "stone_pale"}})
make("fire_finder", fire_finder, {"teak": {"wood": "wood_teak", "face": "plastic_white", "brass": "metal_brass"}, "green": {"wood": "paint_green", "face": "plastic_butter", "brass": "metal_steel"}})
WN = {"rust": {"iron": "metal_rust", "steel": "metal_iron", "rope": "metal_steel", "body": "metal_foam"}, "iron": {"iron": "metal_iron", "steel": "metal_rust", "rope": "metal_steel", "body": "metal_green"}}
make("winder_mine", winder_mine, WN, surface="metal"); make("sheave_wheel", sheave_wheel, WN, surface="metal"); make("cage_mine", cage_mine, WN, surface="metal"); make("tippler_mine", tippler_mine, WN, surface="metal")
make("furnace_assay", furnace_assay, {"red": {"brick": "brick_red", "iron": "metal_iron", "steel": "metal_steel", "glow": "plastic_coral"}, "stone": {"brick": "stone_pale", "iron": "metal_rust", "steel": "metal_steel", "glow": "plastic_black"}}, surface="rock")
make("scale_balance", scale_balance, {"dark": {"wood": "wood_dark", "brass": "metal_brass"}, "teak": {"wood": "wood_teak", "brass": "metal_steel"}}); make("ingots_gold", ingots_gold, {"gold": {"wood": "wood_grey", "gold": "gold_bar"}}, surface="metal")
make("gearbox_stand", gearbox_stand, {"green": {"body": "metal_green", "steel": "metal_steel"}, "rust": {"body": "metal_rust", "steel": "metal_grey"}, "yellow": {"body": "metal_yellow", "steel": "metal_grey"}}, surface="metal"); make("board_tools_shadow", board_tools, {"pale": {"board": "wood_pale", "trim": "wood_dark", "steel": "metal_steel", "grip": "plastic_red"}, "green": {"board": "paint_green", "trim": "wood_grey", "steel": "metal_steel", "grip": "plastic_butter"}, "white": {"board": "paint_white", "trim": "wood_teak", "steel": "metal_grey", "grip": "plastic_black"}})
make("rack_radio", rack_radio, {"olive": {"case": "metal_olive", "knob": "plastic_black", "trim": "metal_steel", "face": "plastic_white"}, "grey": {"case": "metal_grey", "knob": "plastic_black", "trim": "metal_steel", "face": "plastic_butter"}, "foam": {"case": "metal_foam", "knob": "plastic_black", "trim": "metal_steel", "face": "plastic_white"}}, surface="metal")
make("safe_open", safe_open, {"olive": {"body": "metal_olive", "steel": "metal_steel", "paper": "canvas_white"}, "black": {"body": "metal_black", "steel": "metal_brass", "paper": "canvas_white"}, "grey": {"body": "metal_grey", "steel": "metal_steel", "paper": "canvas_sand"}}, surface="metal")
WW = {"grey": {"wood": "wood_grey", "iron": "metal_rust"}, "dark": {"wood": "wood_dark", "iron": "metal_iron"}, "barn": {"wood": "wood_barn", "iron": "metal_rust"}}
make("wheel_wagon", wheel_wagon, WW); make("wagon_broken", wagon_broken, WW); make("well_covered", well_covered, {"grey": {"wood": "wood_grey", "stone": "rock", "dark": "metal_black"}, "dark": {"wood": "wood_dark", "stone": "rock_dark", "dark": "metal_black"}})
make("windsock_pole", windsock_pole, {"coral": {"pole": "metal_white", "red": "canvas_coral", "white": "canvas_sand"}, "red": {"pole": "metal_grey", "red": "canvas_red", "white": "canvas_white"}}); make("solar_rack", solar_rack, {"steel": {"frame": "metal_steel", "cell": "solar_cell", "steel": "metal_grey"}, "rust": {"frame": "metal_steel", "cell": "solar_cell", "steel": "metal_rust"}}, surface="metal")
make("wind_generator", wind_generator, {"steel": {"steel": "metal_grey", "blade": "plastic_white"}, "rust": {"steel": "metal_rust", "blade": "plastic_sand"}}, surface="metal"); make("telescope_refractor", telescope_refractor, {"white": {"steel": "metal_iron", "tube": "metal_white", "brass": "metal_brass"}, "green": {"steel": "metal_black", "tube": "metal_green", "brass": "metal_brass"}}, surface="metal"); make("telescope_tripod", telescope_tripod, {"olive": {"leg": "wood_dark", "steel": "metal_iron", "tube": "metal_olive"}, "white": {"leg": "metal_grey", "steel": "metal_iron", "tube": "metal_white"}, "brass": {"leg": "wood_teak", "steel": "metal_iron", "tube": "metal_brass"}})
make("radar_sail", radar_sail, {"olive": {"steel": "metal_grey", "body": "metal_olive"}, "rust": {"steel": "metal_rust", "body": "metal_iron"}}, surface="metal"); make("press_baling", press_baling, {"yellow": {"body": "metal_yellow", "steel": "metal_rust", "rod": "metal_steel", "pack": "metal_olive"}, "red": {"body": "metal_red", "steel": "metal_iron", "rod": "metal_steel", "pack": "metal_grey"}}, surface="metal")
make("mast_flood", mast_flood, {"grey": {"steel": "metal_grey", "head": "metal_black", "glass": "plastic_white"}, "rust": {"steel": "metal_rust", "head": "metal_iron", "glass": "plastic_white"}}, surface="metal"); make("log_deck", log_deck, L3); make("stump_felled", stump_felled, L3)
make("log_kerb", log_kerb, {c: {**v, "iron": "metal_rust"} for c, v in L3.items()}); make("box_buried", box_buried, {"olive": {"body": "metal_olive", "paper": "canvas_sand", "cloth": "canvas_brown", "steel": "metal_steel"}, "rust": {"body": "metal_rust", "paper": "canvas_white", "cloth": "canvas_jute", "steel": "metal_iron"}}, surface="metal"); make("post_lantern_rough", post_lantern_rough, {"bark": {"wood": "wood_bark", "iron": "metal_iron"}, "grey": {"wood": "wood_grey", "iron": "metal_rust"}, "dark": {"wood": "wood_dark", "iron": "metal_rust"}})
