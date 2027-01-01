"""Models of Sable Cove, the private bay below Sable Heights: teak, white, sand, rope and stone. Run: python blender_run.py kit_bay.py [model ...]
Everything stands on z 0 unless its docstring says otherwise. Boats: z 0 is the keel. Rocks and driftwood reach below z 0, to be sunk in the sand."""
from kit_core import *
from mathutils import noise as mn

GLASS = "materials/sbox/glass/glass_a.vmat"; GLOW = "materials/sbox/fx/light_100.vmat"; STONE = "materials/sbox/wall/concrete_painted_a.vmat"; ROCK = "materials/cliff/cliff_rock_c.vmat"


def palette():
    """The shared materials by name, without rewriting their files (other agents are using them), plus engine materials already on the map."""
    P = "materials/ironvale_kit/kit_"; names = [f"{t}_{c}" for t in ("paint", "metal", "canvas", "plastic") for c in PALETTE] + [f"wood_{c}" for c in ("teak", "grey", "dark", "pale")] + [f"weave_{c}" for c in ("natural", "white", "brown", "grey")] + [f"canvas_striped_{c}" for c in ("stripe", "coral", "navy")]
    if all((TEX / f"kit_{n}.vmat").exists() for n in names): M.update({n: f"{P}{n}.vmat" for n in names})
    else: M.update(materials())
    M.update(glass=GLASS, glow=GLOW, stone=STONE, rock=ROCK); own = {"wood_varnish": ("plastic", (.66, .36, .20), "kit_wood_color"), "wood_honey": ("wood", (.72, .635, .55), None), "wood_silver": ("wood", (.76, .85, 1.0), None), "brass_aged": ("metal", (.60, .45, .24), None)}
    for n, (tex, tint, col) in own.items():   # four quiet tints of the bay over the shared images: varnished mahogany, teak after a season outdoors, sea-bleached timber, brass that is not polished
        p = TEX / f"kit_{n}.vmat"; old = p.read_text("utf-8") if p.exists() else ""
        if f"{tint[0]:.4f} {tint[1]:.4f} {tint[2]:.4f}" not in old or f"kit_{tex}_normal" not in old: vmat(f"kit_{n}", tex, tint, col)
        M[n] = f"{P}{n}.vmat"


palette()


# ---------------------------------------------------------------- helpers
class tiled:
    """with tiled(k, 3.25): everything inside gets its texture at that many metres per repeat."""
    def __init__(self, k, t): self.k, self.t = k, t
    def __enter__(self): o = self.k._add; t = self.t; self.k._add = lambda *a, **q: o(*a, **{**q, "tile": t})
    def __exit__(self, *_): del self.k._add


class upright:
    """with upright(k): the wood grain runs up a standing tube instead of round it."""
    def __init__(self, k): self.k = k
    def __enter__(self): o = self.k._add; self.k._add = lambda *a, **q: o(*a[:4], **{**q, "uv": lambda c, n: (c.z, math.atan2(n.y, n.x) * .09)})
    def __exit__(self, *_): del self.k._add


def soft(k, *a, **q):
    """Cushion with a coarser net, for small pads."""
    d = k.d; k.d = min(2, d + 1); k.cushion(*a, **q); k.d = d


def grid(k, P, mat, away, sharp=45, tile=.5, uv=None):
    """Surface from rows of points; every face is turned to look along away(centre)."""
    bm = bmesh.new(); V = [[bm.verts.new(p) for p in row] for row in P]
    for a, b in zip(V, V[1:]):
        for i in range(len(a) - 1):
            q = [a[i], a[i + 1], b[i + 1], b[i]]
            if (q[2].co - q[0].co).cross(q[3].co - q[1].co).length < 1e-9: continue
            f = bm.faces.new(q); f.normal_update()
            if f.normal.dot(Vector(away(f.calc_center_median()))) < 0: f.normal_flip()
    k._add(bm, mat, uv=uv, sharp=sharp, tile=tile)


def hang(a, b, drop, n): return [Vector(a).lerp(Vector(b), i / n) - Vector((0, 0, drop * 4 * (i / n) * (1 - i / n))) for i in range(n + 1)]


def ring(r, z, n, c=(0, 0), sq=1): return [(c[0] + r * math.cos(2 * math.pi * i / n), c[1] + r * sq * math.sin(2 * math.pi * i / n), z) for i in range(n)]


def coil(k, c, r, turns, mat, rr=.014):
    n = (14, 8, 6)[k.d]; k.tube([(c[0] + (r - rr * 1.7 * (i // n)) * math.cos(2 * math.pi * i / n), c[1] + (r - rr * 1.7 * (i // n)) * math.sin(2 * math.pi * i / n), c[2] + rr) for i in range(n * turns + 1)], rr, mat, sides=(6, 4, 3)[k.d])


# ---------------------------------------------------------------- seats and tables
def lounger(k):
    """Poolside lounger: teak frame, raised back, thick pads. Feet to the front (-y), two wheels at the head."""
    T, C = "teak", "pad"
    for s in (-1, 1):
        k.box((.045, 1.94, .085), (s * .325, 0, .275), (0, 0, 0), T); k.box((.065, .065, .315), (s * .325, -.80, .1575), (0, 0, 0), T, .006); k.box((.055, .055, .25), (s * .325, .74, .165), (0, 0, 0), T)
        k.lathe([(.03, -.016), (.105, -.016), (.115, -.008), (.115, .008), (.105, .016), (.03, .016)], (s * .372, .74, .115), T, (18, 10, 6)[k.d], (0, 90, 0))
        if k.d == 0: k.lathe([(.022, -.006), (.022, .008), (0, .011)], (s * .388, .74, .115), "brass", 8, (0, 90 * s, 0))
        k.box((.036, .78, .05), (s * .275, .50, .53), (36, 0, 0), T)
    k.box((.70, .05, .085), (0, -.965, .275), (0, 0, 0), T); k.box((.70, .05, .085), (0, .965, .275), (0, 0, 0), T); k.tube([(-.36, .74, .115), (.36, .74, .115)], .011, "brass")
    for i in range((11, 6, 0)[k.d]): k.box((.61, .07 if k.d == 0 else .13, .018), (0, -.90 + i * (1.05 / (10 if k.d == 0 else 5)), .312), (0, 0, 0), T, 0)
    for i in range((7, 4, 2)[k.d]): t = .08 + i * (.66 / (6, 3, 1)[k.d]); k.box((.56, .065, .016), (0, .185 + t * .809, .325 + t * .588), (36, 0, 0), T, 0)
    if k.d < 2: k.tube([(-.24, .60, .29), (-.24, .67, .62), (.24, .67, .62), (.24, .60, .29)], .010, "brass")
    k.cushion((.63, 1.17, .115), (0, -.385, .372), (0, 0, 0), C, .22); k.cushion((.63, .82, .115), (0, .468, .598), (36, 0, 0), C, .22); soft(k, (.46, .20, .10), (0, .70, .84), (36, 0, 0), "roll", puff=.6)
    k.solid((.72, 1.96, .42), (0, 0, .21)); k.solid((.66, .80, .16), (0, .47, .58), (36, 0, 0))


def side_table(k):
    """Small teak table with a brass tray, a carafe and two glasses, 0.44 high without them."""
    T = "teak"
    for x in (-1, 1):
        for y in (-1, 1): k.box((.038, .038, .42), (x * .19, y * .19, .21), (0, 0, 0), T)
    for s in (-1, 1): k.box((.34, .02, .045), (0, s * .19, .375), (0, 0, 0), T, .003); k.box((.02, .34, .045), (s * .19, 0, .375), (0, 0, 0), T, .003)
    for i in range(6): k.box((.47, .072, .02), (0, -.195 + i * .078, .43), (0, 0, 0), T)
    for i in range((5, 5, 0)[k.d]): k.box((.36, .05, .014), (0, -.14 + i * .07, .14), (0, 0, 0), T, 0)
    k.lathe([(0, 0), (.145, 0), (.155, .018), (.15, .018), (.142, .006), (0, .006)], (0, 0, .44), "brass", (24, 12, 8)[k.d])
    if k.d < 2:
        k.lathe([(.035, 0), (.05, .01), (.055, .07), (.03, .14), (.026, .18), (.036, .21)], (-.04, .035, .447), "glass", (14, 8)[k.d])
        for x, y in ((.07, .02), (.03, -.07)): k.lathe([(.024, 0), (.032, .09)], (x, y, .447), "glass", (12, 7)[k.d])
    k.solid((.48, .48, .44), (0, 0, .22))


def daybed(k):
    """Woven oval daybed for two, 1.95 x 1.60: low front, high wrapped back, deep round mattress, loose pillows."""
    W, C = "weave", "pad"; A, B = .975, .80; n = (36, 18, 10)[k.d]
    k.lathe([(.88, .05), (.965, .12), (.975, .30), (.95, .33), (.90, .30)], (0, 0, 0), W, n, squash=(1, B / A))
    for a in range(6): t = a * math.pi / 3 + .5; k.lathe([(.03, 0), (.035, .07)], (.78 * math.cos(t), .64 * math.sin(t), 0), "foot", 8)
    lift = lambda t: .50 * max(0, math.sin(t)) ** .55 if 0 < t < math.pi else 0
    lo, hi = -.12, math.pi + .12
    def wall(u, v): t = lo + (hi - lo) * u; r = 1 + .06 * v; return (A * r * math.cos(t), B * r * math.sin(t), .28 + (lift(t) + .03) * v)
    k.sheet(wall, 36, 4, W, .045); m = (30, 14, 8)[k.d]; k.tube([wall(i / m, 1) for i in range(m + 1)], .034, W, sides=(8, 6, 4)[k.d]); k.tube([(A * math.cos(2 * math.pi * i / m + lo), B * math.sin(2 * math.pi * i / m + lo), .315) for i in range(m)], .026, W, closed=True, sides=(6, 5, 4)[k.d])
    k.lathe([(.86, .28), (.915, .32), (.925, .40), (.90, .455), (.80, .478), (.45, .49), (0, .492)], (0, -.005, 0), C, n, squash=(1, .815))
    for x, y, z, w, a, b, m2 in ((-.50, .36, .63, .50, -62, 32, C), (.02, .53, .65, .52, -66, 0, "pillow"), (.52, .34, .63, .50, -62, -34, C), (.26, .30, .59, .40, -52, -14, "pillow")): soft(k, (w, w * .84, .16), (x, y, z), (-a, 0, b), m2, puff=.55)
    k.solid((1.6, 1.4, .46), (0, 0, .23)); k.solid((1.9, .9, .46), (0, 0, .23)); k.solid((1.5, .14, .55), (0, .74, .53)); k.solid((.14, .6, .4), (.93, .3, .48), (0, 0, 20)); k.solid((.14, .6, .4), (-.93, .3, .48), (0, 0, -20))


def rope_chair(k):
    """Round lounge chair: bent steel rings strung with thick cord, deep round seat pad, one back pillow."""
    F, R = "frame", "rope"; n = (32, 16, 10)[k.d]; r0, r1 = .40, .46
    k.tube(ring(.37, .014, n), .013, F, closed=True); k.tube(ring(r0, .30, n), .015, F, closed=True)
    for a in range(4): t = math.pi / 4 + a * math.pi / 2; k.tube([(.37 * math.cos(t), .37 * math.sin(t), .014), (.33 * math.cos(t), .33 * math.sin(t), .16), (r0 * math.cos(t), r0 * math.sin(t), .30)], .013, F)
    lo, hi = -.35, math.pi + .35; top = lambda t: .47 + .31 * max(0, math.sin((t - lo) / (hi - lo) * math.pi)) ** .8; edge = lambda t: (r1 * math.cos(t), r1 * math.sin(t) + .02, top(t))
    m = (28, 14, 9)[k.d]; k.tube([(r0 * math.cos(lo), r0 * math.sin(lo), .30)] + [edge(lo + (hi - lo) * i / m) for i in range(m + 1)] + [(r0 * math.cos(hi), r0 * math.sin(hi), .30)], .015, F)
    c = (34, 18, 10)[k.d]
    for i in range(1, c): t = lo + (hi - lo) * i / c; a = Vector((r0 * math.cos(t), r0 * math.sin(t), .30)); b = Vector(edge(t)); mid = (a + b) / 2 + Vector((math.cos(t), math.sin(t), 0)) * .02; k.tube([a, mid, b], (.0085, .012, .018)[k.d], R, sides=(5, 4, 3)[k.d], caps=False)
    k.lathe([(0, .27), (.385, .275), (.40, .33), (.39, .39), (.34, .415), (.18, .425), (0, .427)], (0, -.01, 0), "pad", (24, 12, 8)[k.d]); soft(k, (.52, .40, .15), (0, .26, .59), (68, 0, 0), "pad", puff=.55)
    k.solid((.70, .70, .42), (0, 0, .21)); k.solid((.72, .10, .46), (0, .42, .54)); k.solid((.10, .5, .3), (.42, .1, .45)); k.solid((.10, .5, .3), (-.42, .1, .45))


def teak_sofa(k):
    """Low terrace sofa, 2.05 x 0.86: slatted teak frame, open arms, deep pads."""
    T, C = "teak", "pad"
    for s in (-1, 1):
        for y, h in ((-.37, .56), (.37, .60)): k.box((.065, .065, h), (s * .985, y, h / 2), (0, 0, 0), T, .006)
        k.box((.095, .84, .03), (s * .985, -.005, .575), (0, 0, 0), T, .006); k.box((.035, .70, .07), (s * .985, 0, .225), (0, 0, 0), T); k.box((.02, .70, .045), (s * .985, 0, .40), (0, 0, 0), T)
    k.box((1.92, .035, .085), (0, -.385, .22), (0, 0, 0), T); k.box((1.92, .035, .085), (0, .37, .22), (0, 0, 0), T); k.box((1.92, .03, .07), (0, .385, .64), (0, 0, 0), T); k.box((1.92, .03, .05), (0, .385, .36), (0, 0, 0), T, .003)
    for s in (-1, 1): k.box((.05, .035, .46), (s * .33, .385, .43), (0, 0, 0), T, .003)
    for i in range((6, 3, 0)[k.d]): k.box((1.92, .06, .018), (0, -.32 + i * (.62 / (5 if k.d == 0 else 2)), .262), (0, 0, 0), T, 0)
    for i in (-1, 0, 1): soft(k, (.632, .70, .15), (i * .635, -.045, .345), (0, 0, 0), C, puff=.2, piping=C); soft(k, (.62, .42, .17), (i * .635, .285, .605), (74, 0, 0), C, puff=.35)
    soft(k, (.44, .40, .14), (-.76, .13, .60), (64, 0, 14), "pillow", puff=.55); soft(k, (.42, .36, .13), (.78, .13, .59), (62, 0, -18), "pillow", puff=.55)
    k.solid((2.04, .84, .40), (0, 0, .20)); k.solid((2.0, .16, .62), (0, .34, .40)); k.solid((.1, .84, .58), (.985, 0, .29)); k.solid((.1, .84, .58), (-.985, 0, .29))


def low_table(k):
    """Low slatted terrace table, 1.20 x 0.68 x 0.33, with a shelf below."""
    T = "teak"
    for x in (-1, 1):
        for y in (-1, 1): k.box((.06, .06, .30), (x * .53, y * .27, .15), (0, 0, 0), T, .006)
    for s in (-1, 1): k.box((1.02, .03, .06), (0, s * .27, .27), (0, 0, 0), T); k.box((.03, .50, .06), (s * .53, 0, .27), (0, 0, 0), T); k.box((.03, .50, .04), (s * .53, 0, .10), (0, 0, 0), T)
    for i in range(8): k.box((1.20, .078, .024), (0, -.301 + i * .086, .318), (0, 0, 0), T)
    for i in range((5, 3, 0)[k.d]): k.box((1.06, .07, .016), (0, -.2 + i * (.1 if k.d == 0 else .2), .128), (0, 0, 0), T, 0)
    k.lathe([(0, 0), (.10, .004), (.15, .035), (.165, .065), (.158, .066), (.14, .036), (.09, .012), (0, .010)], (-.26, .03, .33), "bowl", (24, 12, 8)[k.d])
    if k.d < 2:
        for x, y, z, r in ((-.30, .05, .375, .036), (-.22, .06, .374, .035), (-.255, -.015, .373, .034), (-.262, .035, .42, .033)): k.lathe([(0, -r), (r * .7, -r * .7), (r, 0), (r * .7, r * .7), (0, r * .9)], (x, y, z), "fruit", (10, 6)[k.d])
        k.box((.27, .20, .022), (.27, -.05, .341), (0, 0, 12), "bowl", .003); k.box((.24, .18, .018), (.275, -.045, .361), (0, 0, 24), "fruit", .003)
    k.solid((1.2, .68, .34), (0, 0, .17))


def dining_chair(k):
    """Teak armchair for the dining tables, 0.57 x 0.58 x 0.88: slatted back, thin seat pad."""
    T = "teak"; B = lambda z: .185 + z * .1405
    for s in (-1, 1):
        k.box((.042, .042, .635), (s * .255, -.235, .3175), (0, 0, 0), T, .005); k.box((.042, .045, .885), (s * .255, B(.43) - .004, .4375), (-8, 0, 0), T, .005)
        k.prism([(-.29, -.022), (-.27, -.032), (.20, -.024), (.27, -.020), (.27, .020), (.20, .024), (-.27, .032), (-.29, .022)], .024, (s * .257, .005, .643), (90, 0, 90), T, .006); k.box((.022, .43, .055), (s * .255, 0, .405), (0, 0, 0), T, .003); k.box((.018, .42, .03), (s * .255, -.01, .17), (0, 0, 0), T, .003)
        if k.d == 0:
            for z in (.405, .643): k.lathe([(.006, 0), (.006, .003), (0, .005)], (s * .276, -.235, z), "brass", 8, (0, 90 * s, 0))
    k.box((.47, .022, .055), (0, -.235, .405), (0, 0, 0), T, .003); k.box((.47, .022, .055), (0, B(.405), .405), (0, 0, 0), T, .003); k.box((.47, .024, .075), (0, B(.835), .835), (-8, 0, 0), T, .005); k.box((.47, .020, .045), (0, B(.535), .535), (-8, 0, 0), T, .003)
    for i in range(7): k.box((.036, .012, .27), ((i - 3) * .064, B(.68), .68), (-8, 0, 0), T, .002)
    for i in range((7, 4, 2)[k.d]): k.box((.47, .052 if k.d == 0 else .09, .016), (0, -.20 + i * (.39 / (6, 3, 1)[k.d]), .436), (0, 0, 0), T, .003 if k.d == 0 else 0)
    soft(k, (.45, .43, .05), (0, -.01, .466), (0, 0, 0), "pad", puff=.2, piping="pad"); k.solid((.55, .52, .46), (0, 0, .23)); k.solid((.55, .06, .45), (0, .275, .66), (-8, 0, 0)); k.solid((.05, .5, .22), (.257, 0, .54)); k.solid((.05, .5, .22), (-.257, 0, .54))


def dining_table(k):
    """Teak table for four to six, 1.60 x 0.92 x 0.75: board ends, trestle legs with a stretcher."""
    T = "teak"
    for i in range(7): k.box((1.36, .124, .03), (0, -.384 + i * .128, .735), (0, 0, 0), T, .005)
    for s in (-1, 1):
        k.box((.115, .92, .034), (s * .742, 0, .735), (0, 0, 0), T, .006); k.box((.06, .74, .07), (s * .56, 0, .685), (0, 0, 0), T); k.box((.07, .66, .05), (s * .56, 0, .025), (0, 0, 0), T, .008)
        for y in (-1, 1): k.box((.055, .075, .62), (s * .56, y * .235, .345), (y * -7, 0, 0), T, .006)
    k.box((1.36, .035, .08), (0, 0, .30), (0, 0, 0), T, .005)
    if k.d == 0:
        for s in (-1, 1): k.box((.05, .02, .11), (s * .63, 0, .30), (0, 0, 0), T, .004)
    k.lathe([(0, 0), (.06, 0), (.075, .05), (.055, .12), (.06, .15), (.052, .15), (0, .13)], (.05, .04, .75), "vase", (18, 10, 6)[k.d])
    for i in range((9, 6, 3)[k.d]): a = i * 2.4; k.tube([(.05, .04, .87), (.05 + .05 * math.cos(a), .04 + .05 * math.sin(a), 1.0), (.05 + (.09 + .05 * (i % 3)) * math.cos(a), .04 + (.09 + .05 * (i % 3)) * math.sin(a), 1.06 + .05 * (i % 2))], [.003, .003, .012], "vase" if i % 3 else "leaf", sides=4)
    k.solid((1.6, .92, .06), (0, 0, .72)); k.solid((.10, .66, .70), (.56, 0, .35)); k.solid((.10, .66, .70), (-.56, 0, .35))


def round_table(k):
    """Round teak table for two or three, 0.95 across, 0.74 high, turned column on a cross foot, lantern glass in the middle."""
    T = "teak"
    c = lambda x: math.sqrt(max(0, .475 ** 2 - x * x))
    for i in range(9): x = (i - 4) * .1055; o = [(-c(x + t), t) for t in (.05, 0, -.05)] + [(c(x + t), t) for t in (-.05, 0, .05)]; k.prism(o, .026, (x, 0, .727), (90, 0, 90), T, .004)
    k.lathe([(.44, -.02), (.45, -.02), (.45, .018), (.44, .018)], (0, 0, .70), "brass", (32, 16, 10)[k.d]); k.lathe([(.05, .05), (.065, .10), (.045, .20), (.04, .50), (.06, .62), (.10, .70)], (0, 0, 0), T, (18, 10, 6)[k.d])
    for a in (0, 90): k.prism([(-.34, 0), (.34, 0), (.34, .035), (.08, .085), (-.08, .085), (-.34, .035)], .06, (0, 0, 0), (0, 0, a + 45), T, .006); k.box((.80, .05, .045), (0, 0, .692), (0, 0, a + 45), T)
    if k.d < 2: k.lathe([(.035, 0), (.048, .02), (.045, .13), (.035, .15)], (0, 0, .74), "glass", (14, 8)[k.d]); k.lathe([(.022, 0), (.022, .06), (0, .065)], (0, 0, .742), "candle", 10)
    k.solid((.80, .80, .06), (0, 0, .71)); k.solid((.95, .4, .06), (0, 0, .71)); k.solid((.4, .95, .06), (0, 0, .71)); k.solid((.16, .16, .70), (0, 0, .35)); k.solid((.5, .5, .07), (0, 0, .035))


def timber_bench(k):
    """Heavy bench without a back, 1.80 x 0.42 x 0.45: three thick planks on two braced trestles."""
    T = "teak"
    for i in (-1, 0, 1): k.box((1.80, .128, .052), (0, i * .138, .424), (0, 0, 0), T, .009)
    for s in (-1, 1):
        k.box((.09, .40, .06), (s * .62, 0, .368), (0, 0, 0), T, .006); k.box((.10, .40, .06), (s * .62, 0, .03), (0, 0, 0), T, .008)
        for y in (-1, 1): k.box((.085, .085, .29), (s * .62, y * .13, .20), (0, 0, 0), T, .006)
        k.box((.05, .06, .36), (s * .47, 0, .23), (0, s * 52, 0), T, .004)
        if k.d == 0:
            for y in (-1, 0, 1): k.lathe([(.011, 0), (.011, .004), (0, .006)], (s * .62, y * .138, .449), "bolt", 8)
    k.box((1.16, .06, .07), (0, 0, .12), (0, 0, 0), T, .006); k.solid((1.8, .42, .45), (0, 0, .225))


# ---------------------------------------------------------------- shade
def parasol(k):
    """Square parasol, 2.9 m across, 2.85 high, lowest edge 2.12: timber pole, four panels that sag between the ribs, stone foot."""
    T, C = "pole", "cloth"; H, E, R = 2.72, 2.27, 1.45
    with upright(k): k.lathe([(.034, .04), (.034, H - .02), (.03, H + .06), (.045, H + .09), (.03, H + .13), (0, H + .14)], (0, 0, 0), T, (12, 8, 5)[k.d])
    with tiled(k, 2.4): k.box((.62, .62, .085), (0, 0, .0425), (0, 0, 0), "stone", .012)
    k.lathe([(.055, .08), (.055, .34), (.045, .35)], (0, 0, 0), "brass", (14, 8, 6)[k.d]); k.lathe([(.055, 1.96), (.055, 2.03)], (0, 0, 0), T, (12, 8, 5)[k.d])
    for a in range(4):
        X = Matrix.Rotation(a * math.pi / 2, 3, "Z"); pt = lambda x, y, z, X=X: X @ Vector((x, y, z))
        def panel(u, v, pt=pt): s = .03 + .97 * v; w = (2 * u - 1) * s * R; return pt(w, -s * R, H - (H - E) * s - .055 * math.sin(math.pi * u) * v - .05 * math.sin(math.pi * v))
        def flap(u, v, pt=pt): w = (2 * u - 1) * R; return pt(w, -R - .012 * v * (1 + math.sin(u * 23 + a)), E - .055 * math.sin(math.pi * u) - v * (.125 + .025 * abs(math.sin(u * math.pi * 6))))
        k.sheet(panel, 8, 5, C, .006, 1.2); k.sheet(flap, 18, 1, C, .005, 1.2)
        for x in ((-1, 0) if k.d < 2 else ()): k.tube([pt(x * .05, -.05, H - .05), pt(x * R * .5, -R * .5, (H + E) / 2 - (.09 if x else .125)), pt(x * (R - .01), -(R - .01), E - (.03 if x else .105))], .0115, T, sides=(6, 4)[k.d]); k.tube([pt(x * .04, -.04, 2.0), pt(x * R * .5, -R * .5, (H + E) / 2 - (.10 if x else .135))], .009, T, sides=(6, 4)[k.d])
        def cap(u, v, pt=pt): s = .02 + .24 * v; return pt((2 * u - 1) * s, -s, H + .075 - .115 * v - .01 * math.sin(math.pi * u))
        k.sheet(cap, 4, 2, C, .005, 1.2)
    k.solid((.62, .62, .09), (0, 0, .045)); k.solid((.09, .09, 2.8), (0, 0, 1.4))


def drape(k, a, b, z0, z1, folds, wind, tie=0, seed=0, nu=20, nv=6):
    """Curtain from a to b (x, y) hung at z1: folds, a hem that the wind has caught, drawn together at tie (share of the height) if given."""
    a, b = Vector((*a, 0)), Vector((*b, 0)); d = b - a; L = d.length; d /= L; n = Vector((-d.y, d.x, 0))
    def f(u, v):
        g = 1 - (.62 * math.exp(-((v - tie) / .17) ** 2) if tie else 0); mid = .18 if tie else .5; x = (mid + (u - mid) * g) * L; low = v ** 1.8
        w = wind * low * (.55 + .45 * math.sin(u * 3.1 + seed)) + (.045 + .03 * v) * math.sin(u * folds * 2 * math.pi + seed + .6 * v) * (g if tie else 1); p = a + d * (x + wind * .25 * low * math.sin(seed * 2 + 1)) + n * w; return (p.x, p.y, z1 - (z1 - z0) * v + abs(wind) * .28 * low * (.5 + .5 * math.sin(u * 4 + seed)))
    k.sheet(f, nu, nv, "linen", .004, 1.2, sharp=70)


def cabana(k):
    """Beach cabana, platform 3.40 x 3.40, 2.72 high, open to the front (-y): timber frame, sagging cloth roof, linen moving in the wind. Empty inside, floor at z 0.16; the skirt reaches to z -0.45."""
    T = "timber"; F = .16
    for i in range(19): k.box((3.40, .168, .032), (0, -1.611 + i * .179, F - .016), (0, 0, 0), "floor", .004 if k.d == 0 and i in (0, 18) else 0)
    for s in (-1, 1): k.box((3.38, .05, .58), (0, s * 1.665, F - .325), (0, 0, 0), "floor", 0); k.box((.05, 3.30, .58), (s * 1.665, 0, F - .325), (0, 0, 0), "floor", 0)
    k.box((1.5, .36, .30), (0, -1.90, -.07), (0, 0, 0), "floor", .006)
    for x in (-1, 1):
        for y in (-1, 1): k.box((.115, .115, 2.36), (x * 1.56, y * 1.56, F + 1.18), (0, 0, 0), T, .008)
        k.box((.075, 3.46, .15), (x * 1.56, 0, F + 2.43), (0, 0, 0), T, .006); k.box((3.46, .075, .15), (0, x * 1.56, F + 2.30), (0, 0, 0), T, .006)
        if k.d < 2:
            for y in (-1, 1): k.box((.05, .05, .55), (x * 1.56, y * 1.36, F + 2.13), (y * 45, 0, 0), T, .004)
    for i in range((7, 7, 4)[k.d]): y = -1.5 + i * 3 / (6, 6, 3)[k.d]; k.box((3.52, .05, .085), (0, y, F + 2.50), (0, 0, 0), T, .004 if k.d == 0 else 0)
    k.sheet(lambda u, v: ((u - .5) * 3.3, (v - .5) * 3.34, F + 2.555 + .012 - .045 * abs(math.sin(v * math.pi * 6))), 2, 24, "linen", .005, 1.2, sharp=70)
    z0, z1 = F + .03, F + 2.27
    drape(k, (1.48, 1.49), (-1.48, 1.49), z0, z1, 9, .10, 0, 1.0, 40, 6)
    drape(k, (-1.49, -1.47), (-1.49, -.62), z0, z1, 4, .22, .56, .4, 16, 8); drape(k, (1.49, -1.47), (1.49, -.62), z0, z1, 4, -.12, .56, 2.2, 16, 8)
    drape(k, (-1.49, 1.47), (-1.49, .55), z0, z1, 4, -.10, 0, 3.0, 14, 6); drape(k, (1.49, 1.47), (1.49, .75), z0, z1, 3, .20, 0, 4.4, 14, 6)
    k.solid((3.4, 3.4, .30), (0, 0, .01)); k.solid((1.5, .36, .30), (0, -1.90, -.07))
    for x in (-1, 1):
        for y in (-1, 1): k.solid((.12, .12, 2.4), (x * 1.56, y * 1.56, F + 1.2))
    k.solid((3.3, 3.3, .12), (0, 0, F + 2.5))


# ---------------------------------------------------------------- fire, light, small things
def fire_bowl(k):
    """Cast stone fire bowl, 1.24 across, 0.50 high: ash, embers and charred logs."""
    n = (32, 16, 10)[k.d]
    with tiled(k, 3): k.lathe([(.30, -.06), (.34, 0), (.36, .06), (.54, .24), (.615, .42), (.62, .485), (.60, .50), (.525, .50), (.51, .485), (.49, .42)], (0, 0, 0), "stone", n)
    k.lathe([(.50, .40), (.30, .425), (0, .44)], (0, 0, 0), "ash", (18, 10, 7)[k.d])
    for i in range(6): a = i * 1.05 + .3; c = Vector((math.cos(a), math.sin(a), 0)); k.tube([c * .37 + Vector((0, 0, .47)), c * .2 + Vector((.01, .02, .55)), c * -.03 + Vector((0, 0, .66))], [.043, .046, .034], "wood", sides=(8, 6, 4)[k.d])
    for i in range((9, 5, 0)[k.d]): a = i * 2.4; r = .12 + .03 * i; k.lathe([(.03, 0), (.045, .025), (.02, .05)], (r * math.cos(a), r * math.sin(a), .425), "wood", 6)
    k.solid((1.0, 1.0, .5), (0, 0, .25)); k.solid((1.24, .5, .3), (0, 0, .35)); k.solid((.5, 1.24, .3), (0, 0, .35))


def curved_bench(k):
    """Quarter of a ring round the fire: stone plinth, teak seat. Seat 0.44 high and 0.46 deep on a radius of 2.15; the fire stands 2.15 in front (-y) of its middle. 78 degrees wide."""
    R, W, H = 2.15, .23, .44; a0, a1 = math.radians(90 - 39), math.radians(90 + 39); n = (26, 13, 6)[k.d]; P = lambda r, t, z: (r * math.cos(t), r * math.sin(t) - R, z); T = [a0 + (a1 - a0) * i / n for i in range(n + 1)]
    with tiled(k, 3):
        prof = [(R - .17, -.25), (R - .17, .385), (R + .17, .385), (R + .17, -.25)]
        grid(k, [[P(r, t, z) for t in T] for r, z in prof[:2]], "stone", lambda c: -Vector((c.x, c.y + R, 0))); grid(k, [[P(r, t, z) for t in T] for r, z in prof[2:]], "stone", lambda c: Vector((c.x, c.y + R, 0)))
        for t, s in ((a0, -1), (a1, 1)): grid(k, [[P(R - .17, t, -.25), P(R + .17, t, -.25)], [P(R - .17, t, .385), P(R + .17, t, .385)]], "stone", lambda c, t=t, s=s: Vector((-math.sin(t), math.cos(t), 0)) * s)
    m = (17, 17, 9)[k.d]
    for i in range(m): t = a0 + (a1 - a0) * (i + .5) / m; k.box((2 * W, (a1 - a0) * R / m * .94, .05), P(R, t, .415), (0, 0, math.degrees(t)), "teak", .007)
    for r in ((R - .12, R + .12) if k.d == 0 else ()): k.tube([P(r, t, .386) for t in T], .012, "teak", sides=4)
    for i in range(5): t = a0 + (a1 - a0) * (i + .5) / 5; k.solid((.46, .60, .44), P(R, t, .22), (0, 0, math.degrees(t)))


def towel_basket(k):
    """Woven basket with rolled towels, 0.56 x 0.42 x 0.50."""
    W = "weave"; n = (26, 14, 8)[k.d]; sq = (1, .74); k.lathe([(.21, 0), (.245, .015), (.262, .16), (.272, .33), (.275, .345), (.262, .345), (.25, .33), (.24, .20)], (0, 0, 0), W, n, squash=sq); k.lathe([(0, .19), (.245, .19)], (0, 0, 0), W, n, squash=sq)
    k.tube(ring(.272, .345, n, sq=.74), .014, W, closed=True, sides=(6, 5, 4)[k.d])
    for s in (-1, 1): k.tube([(s * .268, -.07, .33), (s * .29, -.06, .41), (s * .295, 0, .44), (s * .29, .06, .41), (s * .268, .07, .33)], .013, W, sides=(6, 5, 4)[k.d])
    for i, (x, y, z, a, b, m) in enumerate(((-.13, -.05, .33, 10, 4, "towel"), (0, -.075, .35, 5, -6, "towelb"), (.135, -.045, .33, 12, 3, "towel"), (-.075, .075, .36, -8, 6, "towelb"), (.075, .08, .365, -10, -5, "towel"))):
        r = .062; k.lathe([(0, -.185), (.028, -.185), (.032, -.178), (.036, -.187), (.050, -.187), (.054, -.180), (r, -.176), (r + .002, 0), (r, .176), (.054, .180), (.050, .187), (.036, .187), (.032, .178), (.028, .185), (0, .185)] if k.d == 0 else [(0, -.183), (r, -.18), (r, .18), (0, .183)], (x, y, z), m, (14, 9, 6)[k.d], (a, b, 0))
    k.solid((.54, .40, .46), (0, 0, .23))


def lantern(k):
    """Standing lantern, 0.24 x 0.24 x 0.50 with its rope handle: teak corner posts, glass, one big candle."""
    T = "teak"; k.box((.24, .24, .03), (0, 0, .025), (0, 0, 0), T, .005); k.box((.25, .25, .024), (0, 0, .352), (0, 0, 0), T, .005); k.lathe([(.10, 0), (.07, .035), (.035, .045), (0, .046)], (0, 0, .362), "brass", (16, 10, 6)[k.d])
    for x in (-1, 1):
        for y in (-1, 1): k.box((.022, .022, .31), (x * .102, y * .102, .19), (0, 0, 0), T, .003); k.box((.03, .03, .012), (x * .095, y * .095, .006), (0, 0, 0), T, 0)
        k.box((.003, .182, .30), (x * .10, 0, .19), (0, 0, 0), "glass", 0); k.box((.182, .003, .30), (0, x * .10, .19), (0, 0, 0), "glass", 0)
    k.lathe([(.048, 0), (.05, .15), (.044, .16), (.01, .152), (0, .152)], (0, 0, .04), "candle", (16, 9, 6)[k.d]); k.lathe([(.003, 0), (.011, .014), (.007, .032), (0, .05)], (0, 0, .196), "glow", (8, 6, 4)[k.d])
    k.tube(arc(0, math.pi, (12, 7, 4)[k.d], lambda t: (.09 * math.cos(t), 0, .37 + .125 * math.sin(t))), .007, "rope", sides=(6, 4, 3)[k.d]); k.solid((.25, .25, .40), (0, 0, .2))


def path_light(k):
    """Slim path light, 0.68 high: teak post, brass hood, light thrown down to the front (-y). The post reaches to z -0.30."""
    k.box((.075, .075, .92), (0, .01, .16), (0, 0, 0), "teak", .006); k.box((.088, .135, .022), (0, -.018, .67), (0, 0, 0), "brass", .004); k.box((.088, .012, .05), (0, -.08, .642), (0, 0, 0), "brass", .003); k.box((.06, .045, .010), (0, -.05, .654), (0, 0, 0), "glow", 0)
    k.box((.088, .088, .02), (0, .01, .56), (0, 0, 0), "brass", .003); k.solid((.08, .10, .68), (0, 0, .34))


def shower(k):
    """Rinse shower, base 1.05 x 1.05, 2.32 high: teak post and grid, brass pipe, wide head, one hook with a towel. Back at y 0.50."""
    T, B = "teak", "brass"
    for i in range((12, 12, 6)[k.d]): w = (.075, .075, .15)[k.d]; k.box((1.05, w, .028), (0, -.482 + i * (.0876, .0876, .19)[k.d], .066), (0, 0, 0), T, .004 if k.d == 0 else 0)
    for x in (-.42, 0, .42): k.box((.06, 1.04, .052), (x, 0, .026), (0, 0, 0), T, 0)
    k.box((.17, .085, 2.32), (0, .44, 1.16), (0, 0, 0), T, .008); k.box((.21, .125, .03), (0, .44, 2.33), (0, 0, 0), T, .006)
    k.tube([(0, .385, .95), (0, .372, 1.0), (0, .372, 2.12), (0, .345, 2.19), (0, .28, 2.215), (0, -.02, 2.215), (0, -.055, 2.20), (0, -.06, 2.15)], .013, B); k.lathe([(.125, 0), (.13, .008), (.03, .022), (.018, .05)], (0, -.06, 2.11), B, (24, 12, 8)[k.d])
    k.lathe([(.034, 0), (.034, .012), (.02, .02), (.02, .05), (0, .052)], (0, .398, 1.08), B, (14, 8, 6)[k.d], (90, 0, 0)); k.tube([(-.045, .345, 1.08), (.045, .345, 1.08)], .009, B)
    for z in (1.35, 1.9): k.box((.05, .03, .02), (0, .385, z), (0, 0, 0), B, .003)
    k.tube([(.085, .42, 1.62), (.125, .42, 1.61), (.135, .42, 1.64)], .008, B)
    k.sheet(lambda u, v: (.128 + .012 * math.sin(u * 13) * (.4 + v), .42 + (u - .5) * (.10 + .22 * v), 1.625 - v * .78 - .03 * abs(u - .5)), 14, 6, "towel", .012, .5)
    k.tube([(0, .39, .30), (0, .33, .30), (0, .32, .26)], .012, B); k.lathe([(.03, 0), (.03, .012), (0, .014)], (0, .36, .335), B, 10)
    k.solid((1.05, 1.05, .08), (0, 0, .04)); k.solid((.17, .10, 2.3), (0, .44, 1.15))


def bike(k):
    """Upright beach bicycle, 1.80 long, 1.06 high, front wheel to -y: curved frame, mudguards, woven basket, leather saddle. Leans on its stand."""
    F, S, K = "frame", "steel", "black"; Y0, Y1, R = -.56, .54, .33; n = (28, 14, 10)[k.d]
    for y in (Y0, Y1):
        c = lambda r: [(0, y + r * math.cos(2 * math.pi * i / n), R + .005 + r * math.sin(2 * math.pi * i / n)) for i in range(n)]
        k.tube(c(R - .018), .021, "tyre", closed=True, sides=(7, 5, 4)[k.d]); k.lathe([(.02, -.045), (.028, -.04), (.018, -.02), (.018, .02), (.028, .04), (.02, .045)], (0, y, R), S, (10, 6, 5)[k.d], (0, 90, 0))
        if k.d < 2: k.tube(c(R - .045), .010, S, closed=True, sides=(5, 4)[k.d])
        for i in range((14, 8, 0)[k.d]): a = i * math.pi * 2 / (14, 8, 1)[k.d]; k.tube([((-1) ** i * .03, y + .02 * math.cos(a + .6), R + .02 * math.sin(a + .6)), (0, y + (R - .045) * math.cos(a), R + (R - .045) * math.sin(a))], .0018, S, sides=3, caps=False)
        g = arc(.15, 2.5, (10, 6, 4)[k.d], lambda t: t + (.35 if y < 0 else .15)); k.tube([(0, y + (R + .022) * math.cos(t), R + .005 + (R + .022) * math.sin(t)) for t in g], .030, F, sides=(6, 4, 4)[k.d], flat=.35)
    bb = Vector((0, .10, .29)); head0, head1 = Vector((0, -.375, .70)), Vector((0, -.335, .90)); seat = Vector((0, .27, .78))
    k.tube([bb, seat, seat + Vector((0, .018, .06))], .017, F); k.tube([head0 + Vector((0, .005, .02)), (0, -.22, .52), (0, -.06, .345), bb], .020, F); k.tube([head1 - Vector((0, 0, .06)), (0, -.18, .69), (0, .0, .58), bb.lerp(seat, .55)], .016, F); k.tube([head0, head1], .023, F)
    for s in (-1, 1): k.tube([bb + Vector((s * .02, .02, 0)), (s * .05, Y1, R)], .010, F); k.tube([seat - Vector((0, 0, .06)), (s * .05, Y1, R)], .009, F); k.tube([head0 + Vector((s * .03, 0, 0)), (s * .045, -.44, .55), (s * .05, Y0, R)], .011, F)
    k.box((.09, .05, .025), tuple(head0), (0, 0, 0), F, .006)
    k.tube([head1, (0, -.325, .99)], .012, S); k.tube([(-.30, -.10, .985), (-.27, -.18, 1.0), (-.12, -.33, 1.03), (0, -.335, 1.0), (.12, -.33, 1.03), (.27, -.18, 1.0), (.30, -.10, .985)], .011, S)
    for s in (-1, 1): k.tube([(s * .275, -.17, .999), (s * .305, -.08, .982)], .017, "leather", sides=(8, 5, 4)[k.d])
    k.tube([seat, (0, .295, .86)], .013, S); k.sheet(lambda u, v: ((u - .5) * (.055 + .17 * v ** 1.6), .14 + v * .27, .905 - .05 * (2 * u - 1) ** 2 - .012 * math.sin(math.pi * v)), 6, 8, "leather", .022)
    k.lathe([(.085, -.004), (.09, 0), (.085, .004)], tuple(bb + Vector((.045, 0, 0))), S, (18, 10, 6)[k.d], (0, 90, 0))
    for s in (-1, 1): p = bb + Vector((s * .075, s * .06, s * .155)); k.tube([bb + Vector((s * .05, 0, 0)), p], .008, S); k.box((.085, .07, .02), tuple(p + Vector((s * .045, 0, 0))), (0, 0, 0), "leather", .004)
    k.box((.035, .40, .06), (.055, .32, .315), (3, 0, 0), F, .012); k.tube([(-.03, .22, .30), (-.16, .27, .012)], .009, S)
    def basket(u, v): t = 2 * math.pi * u; p = lambda c: math.copysign(abs(c) ** .55, c); return (.185 * p(math.cos(t)) * (.84 + .16 * v), -.525 + .13 * p(math.sin(t)) * (.84 + .16 * v), .70 + .23 * v)
    k.sheet(basket, 24, 3, "weave", .012); k.box((.30, .21, .012), (0, -.525, .705), (0, 0, 0), "weave", 0); k.tube([basket(i / 20, 1) for i in range(20)], .010, "weave", closed=True, sides=(6, 4, 3)[k.d])
    k.solid((.12, 1.75, .70), (0, 0, .35)); k.solid((.5, .35, .35), (0, -.35, .85)); k.solid((.18, .3, .25), (0, .28, .80))


# ---------------------------------------------------------------- boats: bow to the front (-y), keel on z 0
def hull(k, L, B, H, mats, M=5, tk=.028, sheer=.30, lap=.0, tail=.80, bottom=1, flare=.62, gone=()):
    """Lofted hull; returns side(s, t, k, inset): s 0 stern .. 1 bow, t 0 keel .. 1 rail. mats: (bottom, sides, inside)."""
    N = (18, 10, 6)[k.d]
    def hb(s): return max(.012, B / 2 * (tail + (1 - tail) * math.sin(min(1, s / .45) * math.pi / 2) if s < .45 else max(0, math.cos((s - .45) / .55 * math.pi / 2)) ** flare))
    def side(s, t, q, inset=0):
        b = max(.006, hb(s) - inset); top = H * (1 + sheer * s ** 2.2); kl = .62 * H * max(0, (s - .72) / .28) ** 2.2 + inset * .6; y = L * (.5 - s) - .10 * L * max(0, s - .8) * t; return Vector((q * b * (1 - (1 - t) ** 2.0) ** .80, y, kl + (top - kl) * t ** 1.45))
    S = [i / N for i in range(N + 1)]; M = (M, max(3, M - 1), 3)[k.d]
    def runs(q, j):   # stretches of plank that are still there; gone: (side, strake, from share, to share) on the near level, holes stay open on all levels
        cut = [(a, b) for qq, jj, a, b in gone if qq == q and round(jj * M / 5) == j]; out, row = [], []
        for s in S:
            if any(a < s < b for a, b in cut):
                if len(row) > 1: out.append(row)
                row = []
            else: row.append(s)
        return out + ([row] if len(row) > 1 else [])
    for q in (-1, 1):
        for j in range(M):
            t0, t1 = j / M, (j + 1) / M; o = lambda c, q=q: Vector((q, 0, -.35)); out = Vector((q * lap, 0, -lap * .3)); m = mats[0] if j < bottom else mats[1]
            for R in runs(q, j): grid(k, [[side(s, t0, q) + out * (hb(s) > .1) for s in R], [side(s, t1, q) for s in R]], m, o, 50, uv=lambda c, n: (c.y, c.z + abs(c.x)))
            for R in (runs(q, j) if gone else ()): grid(k, [[side(s, t0, q, tk) for s in R], [side(s, t1, q, tk) for s in R]], mats[2], lambda c, q=q: Vector((-q, 0, .3)), 50, uv=lambda c, n: (c.y, c.z + abs(c.x)))
            if lap and j and k.d < 2: grid(k, [[side(s, t0, q) + out * (hb(s) > .1) for s in S], [side(s, t0, q) for s in S]], m, lambda c: Vector((0, 0, -1)), 50)
        if not gone: grid(k, [[side(s, j / M, q, tk) for s in S] for j in range(M + 1)], mats[2], lambda c, q=q: Vector((-q, 0, .3)), 50, uv=lambda c, n: (c.y, c.z + abs(c.x)))
    for inset, m, dy in ((0, mats[1], 1), (tk, mats[2], -1)):   # transom, outside and inside
        T = [j / M for j in range(M + 1)]; off = Vector((0, 0 if dy > 0 else -tk, 0)); grid(k, [[side(0, t, q, inset) + off for t in T] for q in (-1, 1)], m, lambda c, dy=dy: Vector((0, dy, 0)), uv=lambda c, n: (c.x, c.z))
    return side, hb, S


def floor(k, side, tz, s0, s1, mat, n, inset=.03):
    """Flat boards inside the hull at the height where the side reaches share tz."""
    z = side(.2, tz, 1, inset).z
    def at(s):
        t = tz
        for _ in range(12): t += (z - side(s, t, 1, inset).z) * .8; t = min(1, max(0, t))
        return side(s, t, 1, inset)
    m = (10, 6, 3)[k.d]; row = [at(s0 + (s1 - s0) * i / m) for i in range(m + 1)]; grid(k, [[Vector((p.x * u, p.y, z)) for p in row] for u in [-1 + 2 * j / n for j in range(n + 1)]], mat, lambda c: Vector((0, 0, 1)), uv=lambda c, nn: (c.y, c.x)); return z


def launch(k):
    """Varnished day launch, 6.4 x 2.05: mahogany hull, white bottom, planked foredeck, low screen, two rows of seats. Waterline at z 0.36."""
    V, D = "hull", "deck"; H = .96; side, hb, S = hull(k, 6.4, 2.05, H, ("bottom", V, "inside"), 5, .035, .26, 0, .82, 2, .60)
    fz = floor(k, side, .42, 0, .74, D, 6, .036); n = (12, 7, 4)[k.d]
    def deck(s0, s1, m):                                                                                                                       # crowned deck planks
        rows = [[(lambda e, u: Vector((e.x * u, e.y, e.z - .004 + .05 * (1 - u * u))))(side(s0 + (s1 - s0) * i / n, 1, 1), -1 + 2 * j / m) for i in range(n + 1)] for j in range(m + 1)]
        grid(k, rows, D, lambda c: Vector((0, 0, 1)), 60, uv=lambda c, nn: (c.y, c.x)); return rows
    fore = deck(.55, 1, 10 if k.d == 0 else 6); aft = deck(0, .10, 6)
    if k.d < 2:
        for rows, sk in ((fore, 1), (aft, 1)):
            for j in range(1, len(rows) - 1): k.tube([p + Vector((0, 0, .001)) for p in rows[j]], .0045, "trim", sides=4, flat=.5)   # pale caulking seams
    for s in (.55, .10):                                                                                                                       # bulkheads under the deck edges
        e = [side(s, t / 5, 1, .036) for t in range(6)]; dy = .004 if s > .3 else -.004; grid(k, [[Vector((p.x * u, p.y + dy, max(p.z, .02))) for p in e] for u in (-1, 1)], V, lambda c, dy=dy: Vector((0, dy, 0)), uv=lambda c, nn: (c.x, c.z)); r = [Vector((e[-1].x * u, e[-1].y, e[-1].z + .05 * (1 - u * u) + .012)) for u in (-1, -.5, 0, .5, 1)]; k.tube(r, .022, "trim", sides=(6, 4, 4)[k.d])
    for q in (-1, 1): k.tube([side(s, 1, q) + Vector((0, 0, .008)) for s in S], .026, "trim", sides=(8, 5, 4)[k.d]); k.tube([side(s, .62, q) + Vector((q * .006, 0, 0)) for s in S], .012, "trim", sides=(5, 4, 3)[k.d])
    k.tube([side(0, 1, -1), side(0, 1, 1)], .026, "trim", sides=(8, 5, 4)[k.d])
    for s, w in ((.45, 1.45), (.21, 1.5)):
        y = 6.4 * (.5 - s); k.box((w, .50, .26), (0, y, fz + .13), (0, 0, 0), V, .01); soft(k, (w, .52, .13), (0, y, fz + .31), (0, 0, 0), "seat", puff=.2, piping="seat"); soft(k, (w, .42, .13), (0, y + .29, fz + .50), (76, 0, 0), "seat", puff=.25, piping="seat")
    e = side(.585, 1, 1); y0 = e.y; zt = e.z + .05                                                                                               # raked screen in a brass frame
    fr = [Vector((-.78, y0 + .20, e.z + .01)), Vector((-.70, y0 + .34, zt + .30)), Vector((0, y0 + .13, zt + .33)), Vector((.70, y0 + .34, zt + .30)), Vector((.78, y0 + .20, e.z + .01)), Vector((0, y0 - .02, zt + .0))]
    for a, b, c, d in ((fr[0], fr[5], fr[2], fr[1]), (fr[5], fr[4], fr[3], fr[2])):
        for w in (-1, 1): grid(k, [[a, b], [d, c]], "glass", lambda c0, w=w: Vector((0, w, 0)))
    k.tube(fr[:5], .012, "brass"); k.tube([fr[0], fr[5], fr[4]], .010, "brass"); k.tube([fr[5], fr[2]], .010, "brass")
    k.tube([(.42 + .17 * math.cos(t), y0 + .52 + .05 * math.sin(t), fz + .66 + .16 * math.sin(t)) for t in [2 * math.pi * i / 16 for i in range(16)]], .013, "trim", closed=True, sides=(6, 4, 3)[k.d]); k.tube([(.42, y0 + .52, fz + .66), (.42, y0 + .20, fz + .60)], .018, "brass"); k.tube([(.26, y0 + .52, fz + .66), (.58, y0 + .52, fz + .66)], .008, "brass")
    bow = side(.95, 1, 1); k.tube([(-.05, bow.y + .02, bow.z + .055), (0, bow.y + .02, bow.z + .085), (.05, bow.y + .02, bow.z + .055)], .012, "brass"); k.lathe([(.03, 0), (.03, .02), (.012, .04), (.012, .16), (0, .17)], (0, bow.y + .22, bow.z + .05), "brass", 10)
    for q in (-1, 1): p = side(.03, 1, q); k.tube([(p.x * .8, p.y - .06, p.z + .06), (p.x * .8, p.y - .02, p.z + .085), (p.x * .8, p.y + .06, p.z + .06)], .011, "brass")
    k.solid((1.9, 4.4, fz + .02), (0, .95, (fz + .02) / 2)); k.solid((.12, 4.6, .95), (.95, .75, .5)); k.solid((.12, 4.6, .95), (-.95, .75, .5)); k.solid((1.9, .5, 1.0), (0, 2.95, .5)); k.solid((1.7, 1.5, 1.05), (0, -1.25, .55)); k.solid((1.0, 1.2, .95), (0, -2.45, .7)); k.solid((1.45, .5, .4), (0, .32, fz + .2)); k.solid((1.5, .5, .4), (0, 1.86, fz + .2))


def rowing(k):
    """Clinker rowing boat, 3.7 x 1.40: lapped planks, three thwarts, ribs, two oars shipped along the seats. Waterline at z 0.20."""
    H = .56; side, hb, S = hull(k, 3.7, 1.40, H, ("bottom", "hull", "inside"), 6, .018, .42, .011, .74, 1, .66); fz = floor(k, side, .30, .02, .80, "inside", 5, .02)
    for q in (-1, 1): k.tube([side(s, 1, q) for s in S], .021, "wood", sides=(8, 5, 4)[k.d])
    k.tube([side(0, 1, -1), side(0, 1, 1)], .021, "wood", sides=(8, 5, 4)[k.d])
    for i in range((9, 5, 0)[k.d]):
        s = .06 + i * .80 / (8, 4, 1)[k.d]; k.tube([side(s, t / 8, q, .024) for q, r in ((-1, range(8, 1, -1)), (1, range(2, 9))) for t in r], .010, "wood", sides=4)
    for s, w in ((.10, .30), (.42, .22), (.68, .20)):
        e = side(s, .74, 1, .018); k.box((2 * e.x + .02, w, .026), (0, e.y, e.z), (0, 0, 0), "wood", .005)
        if k.d < 2 and s > .3: k.box((.04, .04, e.z - fz), (0, e.y, (e.z + fz) / 2), (0, 0, 0), "wood", .003)
    e = side(1, 1, 1); k.tube([side(1, 0, 1) * 1, side(1, .5, 1), e + Vector((0, 0, .05))], .022, "wood", sides=(6, 4, 4)[k.d]); k.box((.03, .05, .30), (0, 1.80, .13), (0, 0, 0), "wood", .004)
    z = side(.42, .74, 1).z + .035
    for x, a in ((-.17, 2.5), (.15, -3.5)):
        c = math.sin(math.radians(a)); k.tube([(x - c * 1.2, 1.22, z + .012), (x, .1, z + .010), (x + c * .7, -.85, z + .012)], [.019, .023, .019], "oar", sides=(8, 5, 4)[k.d]); k.prism([(-.30, -.03), (-.24, -.055), (.22, -.068), (.30, -.05), (.30, .05), (.22, .068), (-.24, .055), (-.30, .03)], .014, (x + c * .95, -1.12, z + .012), (90, 0, -90 + a), "oar", .003)
    for q in (-1, 1): p = side(.52, 1, q); k.tube([(p.x, p.y - .04, p.z + .02), (p.x, p.y - .035, p.z + .09)], .008, "iron", sides=5); k.tube([(p.x, p.y + .04, p.z + .02), (p.x, p.y + .035, p.z + .09)], .008, "iron", sides=5)
    b = side(.93, 1, 1); coil(k, (0, side(.80, .5, 1).y, fz + .0), .13, 3, "rope", .012); k.solid((1.2, 2.6, fz + .02), (0, .4, (fz + .02) / 2)); k.solid((.08, 2.7, .56), (.62, .4, .30)); k.solid((.08, 2.7, .56), (-.62, .4, .30)); k.solid((1.1, .1, .56), (0, 1.8, .30)); k.solid((.7, .8, .60), (0, -1.35, .38)); k.solid((1.25, .25, .06), (0, side(.42, .7, 1).y, z - .05))


def mooring(k):
    """Mooring post for a jetty deck, 0.98 above the boards, reaching to z -0.40: iron band, two turns of rope and a coil at its foot."""
    with upright(k): k.tube([(0, 0, -.40), (0, 0, .5), (.004, .002, .90), (.004, .002, .955)], [.105, .10, .098, .078], "timber", sides=(14, 8, 6)[k.d])
    k.lathe([(.104, .80), (.108, .805), (.108, .845), (.104, .85)], (.003, 0, 0), "iron", (16, 9, 6)[k.d]); k.lathe([(.09, .955), (.095, .965), (.06, .985), (0, .99)], (.004, .002, 0), "iron", (16, 9, 6)[k.d])
    n = (14, 8, 6)[k.d]; k.tube([(.115 * math.cos(2 * math.pi * i / n), .115 * math.sin(2 * math.pi * i / n), .56 + .030 * i / n) for i in range(n * 3 + 1)] + [(.16, -.03, .52), (.20, -.10, .30), (.27, -.16, .06), (.32, -.12, .016)], .0145, "rope", sides=(6, 5, 4)[k.d]); coil(k, (.24, .10, 0), .17, 4, "rope", .0145)
    k.solid((.20, .20, .98), (0, 0, .49))


# ---------------------------------------------------------------- what the sea leaves
def trunk(k, pts, r, seed, mat="wood", sides=None):
    """Bleached trunk: a bent tube with an uneven, slightly flattened outline."""
    rnd = random.Random(seed); P = [Vector(p) for p in pts]; out, rr = [], []; n = (5, 3, 2)[k.d]
    for i in range(len(P) - 1):
        a, b, c, d = P[max(0, i - 1)], P[i], P[i + 1], P[min(len(P) - 1, i + 2)]
        for j in range(n): t = j / n; out.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)); rr.append(r[i] + (r[i + 1] - r[i]) * t)
    out.append(P[-1]); rr.append(r[-1]); k.tube(out, [q * (1 + .16 * mn.noise(p * 3.1 + Vector((seed, 0, 0)))) for p, q in zip(out, rr)], mat, sides=sides or (12, 8, 5)[k.d], flat=.88)


def drift_log(k):
    """Long bleached trunk, 3.6 m, with three broken limbs. Lies along x; the belly is 0.08 below z 0."""
    trunk(k, [(-1.8, .05, .07), (-1.1, -.04, .11), (-.2, .06, .13), (.7, .02, .15), (1.35, -.12, .22), (1.8, -.30, .36)], [.205, .19, .17, .14, .10, .055], 3)
    trunk(k, [(.45, .04, .18), (.75, .24, .34), (1.05, .48, .42), (1.22, .70, .40)], [.085, .065, .045, .018], 5); trunk(k, [(-.55, .02, .20), (-.62, -.16, .44), (-.50, -.26, .66)], [.075, .05, .022], 7); trunk(k, [(1.0, -.04, .2), (1.28, .10, .42), (1.52, .12, .60)], [.05, .035, .012], 9)
    for i in range((5, 3, 0)[k.d]): a = i * 1.25 + .4; trunk(k, [(-1.72, .05 + .10 * math.cos(a), .10 + .10 * math.sin(a)), (-1.90, .05 + .20 * math.cos(a), .10 + .18 * max(-.35, math.sin(a))), (-2.02, .05 + .36 * math.cos(a), .12 + .26 * max(-.25, math.sin(a)))], [.07, .042, .012], 11 + i, sides=(7, 5)[min(1, k.d)])
    k.solid((2.6, .32, .34), (-.55, .02, .12)); k.solid((.9, .24, .26), (1.15, -.06, .2), (0, 0, -12))


def drift_fork(k):
    """Forked crown of a tree, 2.6 m, both arms weathered to points. Lies along x."""
    trunk(k, [(-1.3, 0, .06), (-.7, .05, .10), (-.15, 0, .15), (.15, -.02, .17)], [.165, .15, .14, .12], 21); trunk(k, [(-.05, .0, .16), (.40, .24, .30), (.85, .36, .33), (1.28, .62, .22), (1.5, .78, .10)], [.11, .085, .065, .042, .014], 23); trunk(k, [(-.02, -.02, .16), (.42, -.28, .16), (.95, -.42, .20), (1.35, -.40, .36)], [.10, .08, .052, .014], 25)
    trunk(k, [(.62, .30, .33), (.78, .24, .58), (.72, .12, .82)], [.05, .034, .010], 27); trunk(k, [(-.85, .04, .16), (-.95, .22, .34), (-.88, .40, .42)], [.055, .036, .012], 29); trunk(k, [(.75, -.37, .2), (.98, -.62, .14), (1.2, -.78, .06)], [.045, .03, .010], 31)
    k.solid((1.5, .30, .30), (-.55, .02, .12)); k.solid((1.2, .2, .28), (.75, .33, .22), (0, 0, 26)); k.solid((1.2, .2, .26), (.65, -.32, .16), (0, 0, -20))


def drift_root(k):
    """Root plate washed ashore on its side, 1.5 m across and 0.95 high: short stump along +x, roots spread like a hand."""
    trunk(k, [(-.15, 0, .34), (.25, .02, .27), (.72, .04, .18), (1.05, .10, .13)], [.23, .185, .165, .15], 41); rnd = random.Random(6)
    for i in range((11, 7, 5)[k.d]):
        a = i * 2 * math.pi / (11, 7, 5)[k.d] + .3; c, s = math.cos(a), math.sin(a); L = .42 + .30 * rnd.random(); z = lambda q: max(.02, .36 + q * s); trunk(k, [(-.05, .13 * c, z(.13)), (-.22, .30 * c, z(.30)), (-.30 - .12 * rnd.random(), (.30 + L * .5) * c + .06, z(.30 + L * .5)), (-.24, (.30 + L) * c, z(.30 + L * .86))], [.105, .07, .042, .010], 43 + i, sides=(8, 5, 4)[k.d])
    k.solid((.5, .9, .75), (-.1, 0, .33)); k.solid((.95, .34, .34), (.6, .04, .19))


def boulder(k, c, size, seed, turn=0, sub=(4, 3, 2)):
    """Sea-worn rock: a ball cut by planes, softened, with bedding and pits. Texture at 2.6 m per repeat."""
    rnd = random.Random(seed); bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub[k.d], radius=1); cut = []
    for i in range(13): t = rnd.random() * 2 * math.pi; u = rnd.uniform(-.55, 1); q = math.sqrt(1 - u * u); cut.append((Vector((q * math.cos(t), q * math.sin(t), u)), rnd.uniform(.64, .93)))
    A = math.radians(turn); off = Vector((seed * 3.7, seed, 0))
    for v in bm.verts:
        d = v.co.normalized(); s = sum(max(0, d.dot(n) / h) ** 14 for n, h in cut); r = min(1.02, (1e-6 + s) ** (-1 / 14)); r *= 1 + .07 * mn.noise(d * 1.7 + off) + .035 * mn.noise(d * 5 + off) + .016 * mn.noise(d * 12 + off); p = Vector((d.x * size[0], d.y * size[1], d.z * size[2])) * r; p.z += .018 * size[2] * math.sin(p.z / size[2] * 21 + 3 * mn.noise(p * 1.3 + off)); v.co = p
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); k._add(bm, "rock", c, (0, 0, turn), sharp=34, tile=2.6)


def rock_flat(k):
    """Low slab, 2.3 x 1.5, 0.45 above z 0, 0.35 below."""
    boulder(k, (0, 0, .02), (1.15, .76, .46), 4, 12); boulder(k, (1.06, -.52, -.02), (.34, .26, .22), 14, 40, (2, 2, 1)); k.solid((1.7, 1.1, .7), (0, 0, .06), (0, 0, 12))


def rock_tall(k):
    """Upright sea rock, 1.6 x 1.4, 1.15 above z 0, 0.6 below."""
    boulder(k, (0, 0, .22), (.80, .66, .98), 9, 30); boulder(k, (-.70, -.42, .02), (.42, .36, .34), 19, 70, (3, 2, 1)); k.solid((1.15, 1.0, 1.5), (0, 0, .28), (0, 0, 30)); k.solid((.6, .5, .5), (-.70, -.42, .0))


def rock_group(k):
    """Five worn stones sunk close together, 2.6 x 1.8, up to 0.6 high."""
    for c, s, n, t, q in (((-.45, .10, .06), (.72, .55, .52), 21, 20, (3, 2, 1)), ((.55, .30, .02), (.52, .46, .42), 22, 80, (3, 2, 1)), ((.20, -.52, -.01), (.40, .30, .27), 23, 130, (3, 2, 1)), ((1.05, -.18, -.02), (.26, .22, .19), 24, 10, (2, 2, 1)), ((-1.10, -.38, -.02), (.28, .20, .18), 25, 60, (2, 2, 1))): boulder(k, c, s, n, t, q)
    k.solid((1.05, .8, .85), (-.45, .10, .02), (0, 0, 20)); k.solid((.7, .7, .7), (.55, .30, .0)); k.solid((.55, .4, .4), (.20, -.52, -.01), (0, 0, -50))


def pales(k, seed, gone, sag):
    rnd = random.Random(seed); n = 20; W = 2.4; tops = []
    for i in range(n):
        x = -W / 2 + W * (i + .5) / n; lx, ly = rnd.uniform(-.045, .045) + sag * math.sin(i / n * math.pi) * .10, rnd.uniform(-.03, .03) + sag * math.sin(i / n * math.pi) * -.16; h = rnd.uniform(.84, .98) - sag * .06; r = rnd.uniform(.014, .021); tops.append((x + lx * .5, ly * .5))
        if i in gone: continue
        b = Vector((x, 0, -.35)); t = Vector((x + lx, ly, h)); m = b.lerp(t, .6) + Vector((rnd.uniform(-.012, .012), rnd.uniform(-.01, .01), 0))
        with upright(k): k.tube([b, m, b.lerp(t, .92), t], [r, r, r * .85, .004], "pale", sides=(5, 4, 3)[k.d], flat=.7)
    with upright(k): k.tube([(-W / 2, 0, -.45), (-W / 2 + .01, -.01 * sag, .5), (-W / 2 + .015, -.02 * sag, 1.06)], [.046, .043, .036], "post", sides=(9, 6, 4)[k.d])
    for z in (.26, .70):
        pts = [Vector((-W / 2, -.045, z))] + [Vector((x * 1 if z < .5 else x + (x - (-W / 2 + W * (i + .5) / n)) * .4, y * z * 1.3 + (.022 if i % 2 else -.022), z - .012 * (i % 3) - .03 * math.sin(math.pi * i / n))) for i, (x, y) in enumerate(tops)] + [Vector((W / 2, -.045, z))]
        k.tube(pts if k.d < 2 else pts[::4] + [pts[-1]], .0085, "rope", sides=(5, 4, 3)[k.d])
    k.tube([(-W / 2 + .05 * math.cos(t), .05 * math.sin(t), .70 + .004 * t) for t in [i * math.pi / 4 for i in range(13)]], .0085, "rope", sides=4) if k.d == 0 else None
    k.solid((W, .06, 1.25), (0, 0, .30))


def fence_dune(k):
    """Dune fence, one 2.40 m bay along x: twenty split chestnut pales on two ropes, post at the left end (-x). 1.0 high; reaches to z -0.45. Bays chain at 2.40."""
    pales(k, 5, (), .15)


def fence_dune_worn(k):
    """The same fence after some winters: bellied by the wind, four pales gone. Chains with fence_dune."""
    pales(k, 8, (4, 11, 12, 17), 1)


def cabin_boat(k):
    """Day cruiser, 9.2 x 2.95: low cabin with side windows, open cockpit under a hard top, teak decks. Bow to -y, keel on z 0, waterline at z 0.52."""
    L = 9.2; side, hb, S = hull(k, L, 2.95, 1.35, ("bottom", "hull", "inside"), 5, .045, .30, 0, .86, 2, .60); fz = floor(k, side, .50, 0, .52, "deck", 6, .046); n = (12, 7, 4)[k.d]; Y = lambda s: L * (.5 - s)
    rows = [[(lambda e, u: Vector((e.x * u, e.y, e.z - .004 + .06 * (1 - u * u))))(side(.46 + .54 * i / n, 1, 1), -1 + 2 * j / 8) for i in range(n + 1)] for j in range(9)]; grid(k, rows, "deck", lambda c: Vector((0, 0, 1)), 60, uv=lambda c, nn: (c.y, c.x))
    if k.d < 2:
        for j in (1, 2, 3, 5, 6, 7): k.tube([p + Vector((0, 0, .001)) for p in rows[j]], .005, "trim", sides=4, flat=.5)
    for q in (-1, 1):
        k.tube([side(s, 1, q) + Vector((0, 0, .008)) for s in S], .036, "trim", sides=(8, 5, 4)[k.d]); k.tube([side(s, .60, q) + Vector((q * .008, 0, 0)) for s in S], .018, "trim", sides=(5, 4, 3)[k.d])
        k.box((.20, L * .46, .035), (q * (side(.2, 1, 1).x - .13), Y(.23), side(.2, 1, 1).z), (0, 0, 0), "deck", .006)
    k.tube([side(0, 1, -1), side(0, 1, 1)], .036, "trim", sides=(8, 5, 4)[k.d]); d = side(.6, 1, 1).z; a, b, c = Y(.44), Y(.66), Y(.76); W = 1.78
    k.prism([(a, fz - .02), (a, d + .62), (b, d + .56), (c, d + .08), (c, d - .10), (a - .1, d - .12), (a - .1, fz - .02)], W, (0, 0, 0), (0, 0, 90), "hull2", .03)                                       # cabin
    for q in (-1, 1): k.prism([(a - .30, d + .20), (a - .30, d + .50), (b + .02, d + .46), (b - .36, d + .20)], .012, (q * (W / 2 + .002), 0, 0), (0, 0, 90), "pane", .003)
    s0 = Vector((0, (b + c) / 2, d + .325)); k.box((1.42, .56, .012), tuple(s0), (math.degrees(math.atan2(.48, abs(c - b))), 0, 0), "pane", .003)
    k.box((.72, .03, 1.02), (-.35, a + .012, fz + .52), (0, 0, 0), "deck", .008); k.box((.62, .62, .035), (0, Y(.56), d + .605), (0, 0, 0), "deck", .008)
    top = fz + 2.06                                                                                                                            # hard top on four steel posts
    k.prism([(-1.25, -.92), (1.25, -.92), (1.38, -.60), (1.38, .60), (1.25, .92), (-1.25, .92), (-1.32, .5), (-1.32, -.5)], .06, (0, Y(.335), top), (90, 0, 90), "hull2", .02)
    for q in (-1, 1):
        for y, z0 in ((Y(.335) - 1.05, d + .45), (Y(.335) + 1.10, side(.2, 1, 1).z)): k.tube([(q * .84, y + (.10 if y > Y(.335) else 0), z0), (q * .82, y, top - .02)], .022, "steel")
    fr = [(-.80, a - .34, d + .58), (-.74, a - .02, top - .10), (.74, a - .02, top - .10), (.80, a - .34, d + .58)]
    for w in (-1, 1): grid(k, [[fr[0], fr[3]], [fr[1], fr[2]]], "glass", lambda c0, w=w: Vector((0, w, 0)))
    k.tube(fr, .014, "steel"); k.box((.86, .30, .86), (.42, a + .16, fz + .43), (0, 0, 0), "hull2", .02); w = Vector((.42, a + .40, fz + .92)); k.tube([w + Vector((.19 * math.cos(2 * math.pi * i / 16), .06 * math.sin(2 * math.pi * i / 16), .18 * math.sin(2 * math.pi * i / 16))) for i in range(16)], .014, "trim", closed=True, sides=(6, 4, 3)[k.d]); k.tube([w, w + Vector((0, -.14, -.05))], .02, "steel")
    k.box((1.7, .52, .36), (0, Y(.055), fz + .18), (0, 0, 0), "hull2", .02); soft(k, (1.7, .54, .13), (0, Y(.055), fz + .41), (0, 0, 0), "seat", puff=.2, piping="seat"); soft(k, (1.7, .40, .13), (0, Y(.055) + .28, fz + .60), (78, 0, 0), "seat", puff=.25, piping="seat"); k.box((.5, .46, .40), (.42, a + 1.06, fz + .2), (0, 0, 0), "hull2", .02); soft(k, (.52, .48, .12), (.42, a + 1.06, fz + .46), (0, 0, 0), "seat", puff=.2)
    for q in (-1, 1): r = [side(s, 1, q) * 1 for s in (.58, .68, .78, .88, .96)]; k.tube([Vector((p.x * .93, p.y, p.z + .42)) for p in r], .013, "steel"); [k.tube([Vector((p.x * .93, p.y, p.z)), Vector((p.x * .93, p.y, p.z + .42))], .011, "steel") for p in r]
    e = side(.96, 1, 1); k.tube([(-e.x * .93, e.y, e.z + .42), (0, e.y - .22, e.z + .44), (e.x * .93, e.y, e.z + .42)], .013, "steel"); k.lathe([(.05, 0), (.05, .03), (.02, .05), (.02, .16), (0, .17)], (0, Y(.93), side(.93, 1, 1).z + .05), "steel", 10)
    for y in (-2.6, .5, 2.9): p = side(.5 - y / L, .92, 1); [k.lathe([(.02, -.24), (.085, -.18), (.085, .18), (.02, .24)], (q * (p.x + .10), y, p.z - .22), "fender", (12, 7, 5)[k.d]) for q in (-1, 1)]; [k.tube([(q * (p.x + .10), y, p.z), (q * (p.x + .03), y, p.z + .16)], .007, "fender", sides=4) for q in (-1, 1)]
    k.solid((2.6, 4.9, fz), (0, 2.1, fz / 2)); k.solid((.16, 5.0, 1.35), (1.38, 2.0, .70)); k.solid((.16, 5.0, 1.35), (-1.38, 2.0, .70)); k.solid((2.6, .5, 1.3), (0, Y(.05), .65)); k.solid((1.8, 2.7, d + .55), (0, (a + c) / 2, (d + .55) / 2)); k.solid((2.3, 3.0, d), (0, Y(.62), d / 2)); k.solid((1.3, 1.6, 1.0), (0, Y(.88), 1.0)); k.solid((1.85, 2.7, .08), (0, Y(.335), top))


def wreck(k):
    """Old smugglers' launch, 5.6 x 2.0, half gone: bleached planks missing on both sides, ribs showing, boards inside at z 0.50. Bow to -y, keel on z 0; bury it 0.7 deep."""
    side, hb, S = hull(k, 5.6, 2.0, 1.0, ("wood", "wood", "inside"), 5, .03, .30, 0, .84, 1, .62, ((1, 4, .28, .47), (1, 3, .60, .74), (-1, 4, .55, .85), (-1, 3, .14, .27), (1, 4, .80, .93)))
    floor(k, side, .616, .02, .52, "inside", 6, .035)
    for i in range((9, 6, 3)[k.d]): s = .07 + i * .82 / (8, 5, 2)[k.d]; [k.tube([side(s, t / 6, q, .055) for t in range(1, 7)] + [side(s, 1, q, .055) + Vector((0, 0, .03 + .10 * ((i * 7 + q) % 3 == 0)))], .024, "inside", sides=(5, 4, 3)[k.d]) for q in (-1, 1)]
    for q, a, b in ((-1, 0, .55), (1, .0, .80), (-1, .84, 1)): k.tube([side(a + (b - a) * i / 8, 1, q) + Vector((0, 0, .01)) for i in range(9)], .032, "wood", sides=(7, 5, 4)[k.d])
    e = side(1, 1, 1); k.tube([side(1, .1, 1), side(1, .6, 1), e + Vector((.01, 0, .22))], [.05, .05, .035], "wood", sides=(8, 5, 4)[k.d]); y = side(.62, 1, 1); k.box((1.75, .24, .035), (0, y.y, .80), (0, 3, 2), "wood", .005); k.box((.16, 1.5, .03), (.38, .9, .56), (3, 2, 14), "inside", .004)
    k.solid((1.7, 3.0, .50), (0, 1.2, .25)); k.solid((.10, 3.4, 1.0), (.95, 1.0, .5)); k.solid((.10, 3.4, 1.0), (-.95, 1.0, .5)); k.solid((1.7, .1, 1.0), (0, 2.78, .5)); k.solid((1.4, 1.0, 1.0), (0, -1.2, .5)); k.solid((.7, 1.0, 1.1), (0, -2.1, .65))


def chest(k):
    """Iron-bound sea chest standing open, 0.78 x 0.52, full of gold bars and coins. Front to -y, lid at the back."""
    W = "wood"
    for z in (.10, .20, .30):
        for s in (-1, 1): k.box((.76, .035, .094), (0, s * .242, z - .03), (0, 0, 0), W, .005); k.box((.035, .45, .094), (s * .3625, 0, z - .03), (0, 0, 0), W, .005)
    k.box((.72, .46, .03), (0, 0, .03), (0, 0, 0), W, 0); n = (8, 5, 3)[k.d]; H = Vector((0, .26, .325)); ang = math.radians(-112)
    def lid(r): return [(lambda y, z: H + Vector((0, y * math.cos(ang) - z * math.sin(ang), y * math.sin(ang) + z * math.cos(ang))))(-.26 - r * math.cos(t), r * .62 * math.sin(t)) for t in [math.pi * i / n for i in range(n + 1)]]
    for r, sg in ((.26, 1), (.235, -1)): p = lid(r); mid = sum(p, Vector()) / len(p); grid(k, [[Vector((x, q.y, q.z)) for q in p] for x in (-.38, .38)], W, lambda c, mid=mid, sg=sg: (Vector((0, c.y, c.z)) - Vector((0, mid.y, mid.z))) * sg, 50, uv=lambda c, nn: (c.x, c.z + c.y))
    for x in (-.38, .38):
        p = lid(.26); bm_c = sum(p, Vector()) / len(p)
        for w in (-1, 1): grid(k, [[Vector((x, q.y, q.z)) for q in p], [Vector((x, bm_c.y, bm_c.z))] * len(p)], W, lambda c, w=w: Vector((w, 0, 0)))
    for x in (-.24, .24): [k.box((.045, .006, .30), (x, s * .262, .17), (0, 0, 0), "iron", .002) for s in (-1, 1)]; k.tube([Vector((x, q.y, q.z)) for q in lid(.265)], .016, "iron", sides=4, flat=.3)
    k.box((.09, .01, .10), (0, -.264, .27), (0, 0, 0), "iron", .003); rnd = random.Random(4)
    for i in range((12, 8, 4)[k.d]): k.box((.17, .07, .045), (rnd.uniform(-.24, .24), rnd.uniform(-.14, .14), .20 + .012 * (i % 9)), (rnd.uniform(-14, 14), rnd.uniform(-14, 14), rnd.uniform(0, 180)), "gold", .008)
    k.lathe([(.33, .17), (.22, .235), (0, .26)], (0, 0, 0), "gold", (14, 8, 6)[k.d], squash=(1, .62))
    for i in range((26, 10, 0)[k.d]): a, r = rnd.uniform(0, 6.3), rnd.uniform(.02, .26); k.lathe([(.022, 0), (.022, .005)], (r * math.cos(a), r * .62 * math.sin(a), .262 - r * .16), "gold", 8, (rnd.uniform(-25, 25), rnd.uniform(-25, 25), 0))
    k.solid((.78, .52, .34), (0, 0, .17)); k.solid((.78, .12, .5), (0, .36, .5))


# ---------------------------------------------------------------- signs and gear; the lettering stays in the map script
def sign_wide(k):
    """Wide board between two teak posts for a car park: board 2.60 x 1.30, its face on y -0.105, z 1.20 to 2.50; reaches to z -0.60."""
    for s in (-1, 1): k.box((.14, .14, 3.30), (s * 1.12, 0, 1.05), (0, 0, 0), "teak", .01); k.box((.18, .18, .035), (s * 1.12, 0, 2.71), (0, 0, 0), "trim", .006)
    k.box((2.60, .035, 1.30), (0, -.0875, 1.85), (0, 0, 0), "face", .008)
    for z in (1.215, 2.485): k.box((2.60, .05, .04), (0, -.09, z), (0, 0, 0), "trim", .006)
    for z in (1.5, 2.2): k.box((2.2, .05, .07), (0, -.045, z), (0, 0, 0), "teak", .005)
    k.solid((2.6, .2, 1.35), (0, -.03, 1.85)); k.solid((.14, .14, 2.7), (1.12, 0, 1.35)); k.solid((.14, .14, 2.7), (-1.12, 0, 1.35))


def sign_post(k):
    """Small board on one teak post: board 0.78 x 0.48, its face on y -0.085, middle at z 1.28; reaches to z -1.20."""
    k.box((.11, .11, 2.72), (0, 0, .24), (0, 0, 0), "teak", .008); k.box((.15, .15, .03), (0, 0, 1.61), (0, 0, 0), "trim", .006); k.box((.78, .028, .48), (0, -.071, 1.28), (0, 0, 0), "face", .008)
    for z in (1.055, 1.505): k.box((.78, .04, .025), (0, -.074, z), (0, 0, 0), "trim", .004)
    k.solid((.78, .16, .5), (0, -.04, 1.28)); k.solid((.11, .11, 1.6), (0, 0, .8))


def sign_map(k):
    """Map board of the bay between two teak posts under a small roof, 2.1 wide, 2.25 high: panel 1.6 x 1.15, its face on y -0.05, z 0.85 to 2.0. Sea, beach, hill and the way down in relief; reaches to z -0.50."""
    for s in (-1, 1): k.box((.12, .12, 2.65), (s * .85, 0, .825), (0, 0, 0), "teak", .008); k.box((1.06, .30, .03), (s * .515, 0, 2.225), (0, s * 7, 0), "teak", .006)
    k.box((1.6, .05, 1.15), (0, -.025, 1.425), (0, 0, 0), "face", .006); q = lambda pts, m, d: k.prism(pts, .004, (0, -.05 - d, 0), (0, 0, 0), m, 0)
    q([(-.74, .90), (.74, .90), (.74, 1.12), (.30, 1.09), (-.20, 1.13), (-.74, 1.10)], "sea", .001); q([(-.74, 1.10), (-.20, 1.13), (.30, 1.09), (.74, 1.12), (.74, 1.27), (.2, 1.23), (-.74, 1.25)], "sand", .002); q([(-.74, 1.25), (.2, 1.23), (.74, 1.27), (.74, 1.76), (-.74, 1.76)], "hill", .001)
    w = [(.02, 1.74), (.14, 1.66), (-.18, 1.56), (.10, 1.48), (-.34, 1.42), (-.16, 1.34), (-.30, 1.27), (-.02, 1.20), (.18, 1.13), (.20, .95)]; k.tube([(x, -.0585, z) for x, z in w], .010, "line", sides=4, flat=.4)
    for x, z in ((-.30, 1.27), (0, 1.21), (.20, .95), (.02, 1.74)): k.lathe([(.024, 0), (.024, .008)], (x, -.054, z), "line", 8, (90, 0, 0))
    k.solid((1.8, .14, 1.2), (0, 0, 1.42)); k.solid((.12, .12, 2.2), (.85, 0, 1.1)); k.solid((.12, .12, 2.2), (-.85, 0, 1.1))

def sign_crossing(k):
    """Crossing sign, 2.35 high, square board 0.60 with a zebra on both faces; reaches to z -0.50."""
    k.box((.09, .09, 2.85), (0, 0, .925), (0, 0, 0), "teak", .007)
    for s in (-1, 1):
        k.box((.60, .02, .60), (0, s * .056, 2.0), (0, 0, 0), "trim", .008); k.box((.53, .008, .53), (0, s * .068, 2.0), (0, 0, 0), "face", .003)
        for i in range(5): k.box((.056, .006, .36), ((i - 2) * .092, s * .073, 2.0), (0, 0, 0), "trim", 0)
    k.solid((.09, .09, 2.3), (0, 0, 1.15)); k.solid((.6, .14, .6), (0, 0, 2.0))


def lifebuoy(k):
    """Lifebuoy on a teak post with a small roof, 1.75 high, line coiled behind the ring."""
    k.box((.10, .10, 1.70), (0, .06, .85), (0, 0, 0), "teak", .008); k.box((.34, .30, .03), (0, 0, 1.73), (12, 0, 0), "teak", .006); k.box((.62, .03, .10), (0, -.0, 1.42), (0, 0, 0), "teak", .005); n = (28, 14, 10)[k.d]
    k.tube([(.29 * math.cos(2 * math.pi * i / n), -.08, 1.16 + .29 * math.sin(2 * math.pi * i / n)) for i in range(n)], .062, "ring", closed=True, sides=(10, 6, 4)[k.d])
    for a in range(4): t = math.pi / 4 + a * math.pi / 2; k.tube([((.29) * math.cos(t + o), -.08, 1.16 + .29 * math.sin(t + o)) for o in (-.17, -.06, .06, .17)], .066, "band", sides=(10, 6, 4)[k.d])
    k.tube([(.37 * math.cos(2 * math.pi * i / 16) * (1 + .03 * (i % 2)), -.08, 1.16 + .37 * math.sin(2 * math.pi * i / 16)) for i in range(16)], .009, "rope", closed=True, sides=(5, 4, 3)[k.d]); k.solid((.12, .12, 1.7), (0, .06, .85)); k.solid((.75, .16, .75), (0, -.08, 1.16))


def deck_locker(k):
    """Teak locker for lines and cushions, 1.50 x 0.74 x 0.58, brass straps, and a coil of rope beside it (+x)."""
    for i in range(4): z = .10 + i * .125; [k.box((1.42, .028, .115), (0, s * .335, z), (0, 0, 0), "teak", .005) for s in (-1, 1)]; [k.box((.028, .66, .115), (s * .70, 0, z), (0, 0, 0), "teak", .005) for s in (-1, 1)]
    for x in (-1, 1): [k.box((.07, .07, .53), (x * .695, y * .33, .265), (0, 0, 0), "teak", .006) for y in (-1, 1)]
    for i in range(6): k.box((1.50, .118, .03), (0, -.31 + i * .124, .555), (0, 0, 0), "teak", .006)
    for x in (-.48, .48): k.box((.05, .76, .006), (x, 0, .573), (0, 0, 0), "brass", .002); k.box((.05, .006, .14), (x, -.378, .50), (0, 0, 0), "brass", .002)
    coil(k, (1.12, .02, 0), .24, 5, "rope", .016); coil(k, (1.12, .02, .03), .21, 3, "rope", .016); k.solid((1.5, .74, .58), (0, 0, .29))


def bottles(k):
    """Row for a bar shelf, 1.20 long and 0.12 deep: twelve bottles in five shapes, at most 0.33 high."""
    n = (12, 7, 5)[k.d]; shapes = ([(.036, 0), (.037, .19), (.013, .235), (.013, .30), (.016, .302), (.016, .32)], [(.044, 0), (.046, .13), (.040, .16), (.014, .19), (.014, .25), (.018, .252), (.018, .27)], [(.032, 0), (.033, .22), (.012, .27), (.013, .33)], [(.05, 0), (.052, .09), (.018, .16), (.016, .21), (.022, .212), (.022, .235)], [(.034, 0), (.030, .10), (.036, .18), (.014, .23), (.014, .28)])
    for i in range(12): j = (i * 7 + i // 5) % 5; k.lathe(shapes[j], (-.55 + i * .10, .012 * ((i * 5) % 3 - 1), 0), ("glass", "green", "amber", "clear")[(i * 5 + i // 4) % 4], n)
    k.solid((1.2, .12, .28), (0, 0, .14))


def wrack(k, seed, L, W, count, twigs):
    """Seaweed the last tide left: ribbons and stems in a loose windrow along x, some lying over others, with bits of stick."""
    rnd = random.Random(seed); m = count // (1, 3, 7)[k.d]
    for i in range(m):
        u = (rnd.random() + rnd.random() - 1) * .5 * L if i % 3 else rnd.uniform(-.5, .5) * L; heap = max(0, 1 - abs(u - .18 * L * math.sin(seed)) / (.33 * L)); y = (rnd.random() + rnd.random() - 1) * W * (.35 + .5 * heap) + .10 * math.sin(u * 2.3 + seed); a = rnd.gauss(0, .75) + math.pi * (i % 2); z = .006 + rnd.random() * .075 * heap; s = rnd.uniform(.10, .30); p = [Vector((u, y, z))]; r = rnd.uniform(.007, .019) * (1, 1.5, 2.3)[k.d]
        for j in range((4, 3, 2)[k.d]): a += rnd.uniform(-.75, .75); p.append(p[-1] + Vector((math.cos(a), math.sin(a), 0)) * s / 3 * (1, 1.4, 2)[k.d]); p[-1].z = max(.004, z + rnd.uniform(-.02, .02))
        k.tube(p, [r * .6] + [r] * (len(p) - 2) + [r * .25], "weed" if i % 3 else "wet", sides=4 if k.d == 0 else 3, flat=.28, caps=False)
    for i in range(twigs if k.d < 2 else 0): u, a = rnd.uniform(-.4, .4) * L, rnd.uniform(-.7, .7); d = Vector((math.cos(a), math.sin(a), 0)) * rnd.uniform(.12, .34); c = Vector((u, rnd.uniform(-.2, .2) * W, .02)); k.tube([c - d, c + Vector((0, .02, .015)), c + d], [.012, .010, .005], "stick", sides=(5, 4)[k.d])

TEAK = {"teak": "wood_honey", "brass": "brass_aged"}; GREY = {"teak": "wood_silver", "brass": "brass_aged"}
make("lounger_teak", lounger, {"white": {**TEAK, "pad": "canvas_white", "roll": "canvas_sand"}, "sand": {**TEAK, "pad": "canvas_sand", "roll": "canvas_white"}, "silver": {**GREY, "pad": "canvas_white", "roll": "canvas_navy"}, "navy": {**TEAK, "pad": "canvas_navy", "roll": "canvas_white"}})
make("table_side_teak", side_table, {"teak": {**TEAK, "glass": "glass"}, "silver": {**GREY, "glass": "glass"}, "dark": {"teak": "wood_dark", "brass": "brass_aged", "glass": "glass"}})
make("daybed_woven", daybed, {"natural": {"weave": "weave_natural", "foot": "wood_dark", "pad": "canvas_white", "pillow": "canvas_foam"}, "white": {"weave": "weave_white", "foot": "wood_honey", "pad": "canvas_sand", "pillow": "canvas_navy"}, "grey": {"weave": "weave_grey", "foot": "wood_dark", "pad": "canvas_white", "pillow": "canvas_sand"}})
make("chair_rope_round", rope_chair, {"sand": {"frame": "metal_grey", "rope": "canvas_sand", "pad": "canvas_white"}, "white": {"frame": "metal_white", "rope": "canvas_white", "pad": "canvas_sand"}, "navy": {"frame": "metal_black", "rope": "canvas_navy", "pad": "canvas_white"}, "foam": {"frame": "metal_white", "rope": "canvas_foam", "pad": "canvas_white"}})
make("sofa_teak_low", teak_sofa, {"white": {"teak": "wood_honey", "pad": "canvas_white", "pillow": "canvas_sand"}, "silver": {"teak": "wood_silver", "pad": "canvas_white", "pillow": "canvas_navy"}, "sand": {"teak": "wood_honey", "pad": "canvas_sand", "pillow": "canvas_white"}})
make("table_teak_low", low_table, {"teak": {"teak": "wood_honey", "bowl": "plastic_white", "fruit": "plastic_butter"}, "silver": {"teak": "wood_silver", "bowl": "plastic_navy", "fruit": "plastic_coral"}, "dark": {"teak": "wood_dark", "bowl": "plastic_white", "fruit": "plastic_green"}})
make("chair_teak_dining", dining_chair, {"white": {**TEAK, "pad": "canvas_white"}, "silver": {**GREY, "pad": "canvas_white"}, "navy": {**TEAK, "pad": "canvas_navy"}, "sand": {"teak": "wood_dark", "brass": "brass_aged", "pad": "canvas_sand"}})
make("table_teak_dining", dining_table, {"teak": {"teak": "wood_honey", "vase": "plastic_white", "leaf": "canvas_foam"}, "silver": {"teak": "wood_silver", "vase": "plastic_white", "leaf": "canvas_foam"}, "dark": {"teak": "wood_dark", "vase": "plastic_sand", "leaf": "canvas_green"}})
make("table_teak_round", round_table, {"teak": {**TEAK, "glass": "glass", "candle": "plastic_white"}, "silver": {**GREY, "glass": "glass", "candle": "plastic_white"}, "dark": {"teak": "wood_dark", "brass": "brass_aged", "glass": "glass", "candle": "plastic_sand"}})
make("bench_timber_heavy", timber_bench, {"teak": {"teak": "wood_honey", "bolt": "metal_black"}, "silver": {"teak": "wood_silver", "bolt": "metal_black"}, "pale": {"teak": "wood_pale", "bolt": "metal_grey"}})
make("parasol_square_timber", parasol, {"white": {"pole": "wood_honey", "stone": "stone", "brass": "brass_aged", "cloth": "canvas_white"}, "sand": {"pole": "wood_honey", "stone": "stone", "brass": "brass_aged", "cloth": "canvas_sand"}, "navy": {"pole": "wood_pale", "stone": "stone", "brass": "brass_aged", "cloth": "canvas_navy"}}, (0, 90, 260))
make("cabana_linen", cabana, {"white": {"timber": "wood_honey", "floor": "wood_silver", "linen": "canvas_white"}, "painted": {"timber": "paint_white", "floor": "wood_silver", "linen": "canvas_white"}, "sand": {"timber": "wood_silver", "floor": "wood_pale", "linen": "canvas_sand"}}, (0, 90, 260))
make("firebowl_stone", fire_bowl, {"pale": {"stone": "stone", "ash": "plastic_grey", "wood": "wood_dark"}, "dark": {"stone": "plastic_black", "ash": "plastic_grey", "wood": "wood_dark"}}, surface="concrete")
make("bench_curved_stone", curved_bench, {"teak": {"stone": "stone", "teak": "wood_honey"}, "silver": {"stone": "stone", "teak": "wood_silver"}}, (0, 90, 260), "concrete")
make("basket_towels", towel_basket, {"white": {"weave": "weave_natural", "towel": "canvas_white", "towelb": "canvas_sand"}, "navy": {"weave": "weave_white", "towel": "canvas_navy", "towelb": "canvas_white"}, "foam": {"weave": "weave_brown", "towel": "canvas_foam", "towelb": "canvas_white"}}, (0, 30, 80))
make("lantern_teak", lantern, {"teak": {**TEAK, "glass": "glass", "candle": "plastic_white", "glow": "glow", "rope": "canvas_sand"}, "silver": {**GREY, "glass": "glass", "candle": "plastic_white", "glow": "glow", "rope": "canvas_navy"}, "white": {"teak": "paint_white", "brass": "metal_white", "glass": "glass", "candle": "plastic_sand", "glow": "glow", "rope": "canvas_sand"}}, (0, 25, 70))
make("light_path_teak", path_light, {"teak": {**TEAK, "glow": "glow"}, "silver": {**GREY, "glow": "glow"}, "dark": {"teak": "wood_dark", "brass": "metal_black", "glow": "glow"}}, (0, 25, 70))
make("shower_teak", shower, {"white": {**TEAK, "towel": "canvas_white"}, "silver": {**GREY, "towel": "canvas_sand"}, "navy": {"teak": "wood_dark", "brass": "brass_aged", "towel": "canvas_navy"}})
make("bike_basket", bike, {"cream": {"frame": "plastic_sand", "steel": "metal_grey", "tyre": "plastic_black", "leather": "weave_brown", "weave": "weave_natural"}, "sage": {"frame": "plastic_foam", "steel": "metal_grey", "tyre": "plastic_black", "leather": "weave_brown", "weave": "weave_natural"}, "navy": {"frame": "plastic_navy", "steel": "metal_white", "tyre": "plastic_sand", "leather": "weave_brown", "weave": "weave_brown"}, "white": {"frame": "metal_white", "steel": "metal_grey", "tyre": "plastic_sand", "leather": "plastic_navy", "weave": "weave_white"}})
make("boat_launch_varnished", launch, {"mahogany": {"hull": "wood_varnish", "bottom": "plastic_white", "inside": "paint_sand", "deck": "wood_honey", "trim": "wood_pale", "seat": "canvas_white", "brass": "brass_aged", "glass": "glass"}, "navy": {"hull": "plastic_navy", "bottom": "plastic_red", "inside": "paint_white", "deck": "wood_honey", "trim": "wood_varnish", "seat": "canvas_sand", "brass": "metal_white", "glass": "glass"}, "white": {"hull": "plastic_white", "bottom": "plastic_navy", "inside": "paint_sand", "deck": "wood_honey", "trim": "wood_varnish", "seat": "canvas_navy", "brass": "brass_aged", "glass": "glass"}}, (0, 120, 320))
make("boat_rowing_clinker", rowing, {"white": {"hull": "paint_white", "bottom": "paint_navy", "inside": "wood_pale", "wood": "wood_honey", "oar": "wood_silver", "iron": "metal_grey", "rope": "canvas_sand"}, "varnished": {"hull": "wood_varnish", "bottom": "paint_white", "inside": "wood_honey", "wood": "wood_pale", "oar": "wood_silver", "iron": "metal_grey", "rope": "canvas_white"}, "faded": {"hull": "paint_sky", "bottom": "paint_grey", "inside": "wood_silver", "wood": "wood_dark", "oar": "wood_pale", "iron": "metal_black", "rope": "canvas_sand"}}, (0, 90, 260))
make("post_mooring", mooring, {"grey": {"timber": "wood_silver", "iron": "metal_black", "rope": "canvas_sand"}, "dark": {"timber": "wood_dark", "iron": "metal_grey", "rope": "canvas_white"}}, (0, 40, 120))
for n, f in (("driftwood_log", drift_log), ("driftwood_fork", drift_fork), ("driftwood_root", drift_root)): make(n, f, {"grey": {"wood": "wood_silver"}, "pale": {"wood": "wood_pale"}}, (0, 70, 200))
for n, f in (("rock_beach_flat", rock_flat), ("rock_beach_tall", rock_tall), ("rock_beach_group", rock_group)): make(n, f, {"grey": {"rock": "rock"}}, (0, 80, 240), "concrete")
for n, f in (("fence_dune", fence_dune), ("fence_dune_worn", fence_dune_worn)): make(n, f, {"grey": {"pale": "wood_silver", "post": "wood_dark", "rope": "canvas_sand"}, "teak": {"pale": "wood_honey", "post": "wood_silver", "rope": "canvas_white"}}, (0, 50, 150))
make("boat_cabin_cruiser", cabin_boat, {"navy": {"bottom": "plastic_red", "hull": "plastic_navy", "inside": "paint_white", "deck": "wood_honey", "trim": "wood_varnish", "hull2": "plastic_white", "pane": "plastic_black", "glass": "glass", "steel": "metal_grey", "seat": "canvas_sand", "fender": "canvas_white"}, "white": {"bottom": "plastic_navy", "hull": "plastic_white", "inside": "paint_sand", "deck": "wood_honey", "trim": "wood_varnish", "hull2": "plastic_white", "pane": "plastic_black", "glass": "glass", "steel": "metal_grey", "seat": "canvas_navy", "fender": "canvas_navy"}, "green": {"bottom": "plastic_red", "hull": "plastic_green", "inside": "paint_white", "deck": "wood_honey", "trim": "wood_pale", "hull2": "paint_white", "pane": "plastic_black", "glass": "glass", "steel": "metal_grey", "seat": "canvas_white", "fender": "canvas_sand"}}, (0, 140, 380))
make("boat_wreck", wreck, {"grey": {"wood": "wood_silver", "inside": "wood_grey"}, "dark": {"wood": "wood_dark", "inside": "wood_silver"}}, (0, 90, 260))
make("chest_gold", chest, {"dark": {"wood": "wood_dark", "iron": "metal_black", "gold": "brass_aged"}}, (0, 30, 80))
BOARD = {"navy": {"teak": "wood_honey", "trim": "paint_white", "face": "paint_navy"}, "silver": {"teak": "wood_silver", "trim": "wood_honey", "face": "paint_white"}, "green": {"teak": "wood_dark", "trim": "paint_white", "face": "paint_green"}}
make("sign_timber_wide", sign_wide, BOARD, (0, 60, 180)); make("sign_timber_post", sign_post, BOARD, (0, 40, 120)); make("sign_crossing_timber", sign_crossing, BOARD, (0, 50, 160))
make("lifebuoy_post", lifebuoy, {"red": {"teak": "wood_honey", "ring": "plastic_red", "band": "canvas_white", "rope": "canvas_sand"}, "white": {"teak": "wood_silver", "ring": "plastic_white", "band": "canvas_navy", "rope": "canvas_sand"}, "coral": {"teak": "paint_white", "ring": "plastic_coral", "band": "canvas_white", "rope": "canvas_butter"}}, (0, 40, 120))
make("locker_deck_teak", deck_locker, {"teak": {**TEAK, "rope": "canvas_sand"}, "silver": {**GREY, "rope": "canvas_white"}, "white": {"teak": "paint_white", "brass": "metal_grey", "rope": "canvas_sand"}}, (0, 40, 120))
make("bottles_bar_row", bottles, {"mixed": {"glass": "glass", "green": "plastic_green", "amber": "wood_varnish", "clear": "plastic_foam"}, "dark": {"glass": "glass", "green": "plastic_black", "amber": "plastic_red", "clear": "plastic_sand"}}, (0, 15, 40))
WEED = {"brown": {"weed": "weave_brown", "wet": "canvas_green", "stick": "wood_silver"}, "dry": {"weed": "weave_natural", "wet": "weave_brown", "stick": "wood_silver"}}
make("wrack_long", lambda k: wrack(k, 3, 4.2, .55, 120, 4), WEED, (0, 28, 70)); make("wrack_heap", lambda k: wrack(k, 7, 2.2, .95, 130, 6), WEED, (0, 28, 70)); make("wrack_thin", lambda k: wrack(k, 12, 5.0, .40, 66, 3), WEED, (0, 28, 70))
make("sign_map_timber", sign_map, {"navy": {"teak": "wood_honey", "face": "paint_navy", "sea": "plastic_sky", "sand": "plastic_sand", "hill": "plastic_foam", "line": "plastic_white"}, "silver": {"teak": "wood_silver", "face": "paint_white", "sea": "plastic_turq", "sand": "plastic_sand", "hill": "plastic_green", "line": "plastic_red"}}, (0, 40, 120))
