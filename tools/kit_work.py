"""Ironvale kit: offices, shops, hospital, police, courts, restaurants and workshops. Run: python blender_run.py kit_work.py [model ...]
In the map: KitPut yaw = heading of the front - (-90), so a piece that should face the direction yaw stands at yaw + 90. Sitters' side of a desk is the front.
Wall pieces have their back on y 0 and hang at real height: whiteboard_wall (lower edge .85), extinguisher_wall (foot of the bottle .75), lockers and shelves stand on the floor with the back on y 0."""
from kit_core import *


# ---------------------------------------------------------------- helpers of this file
def B(k, x0, x1, y0, y1, z0, z1, m, b=.004, lod=2, turn=(0, 0, 0)):
    """Block given by its limits; left out on levels beyond lod."""
    if k.d <= lod: k.box((x1 - x0, y1 - y0, z1 - z0), ((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), turn, m, b)


def cyl(k, x, y, z0, z1, r, m, n=16, lod=2, b=.002):
    if k.d <= lod: k.lathe([(r - b, z0), (r, z0 + b), (r, z1 - b), (r - b, z1)] if b and k.d == 0 else [(r, z0), (r, z1)], (x, y, 0), m, max(5, n >> k.d))


def rod(k, a, b, r, m, lod=2, n=8):
    if k.d <= lod: k.tube([a, b], r, m, sides=max(4, n >> k.d))


def disc(k, x, y, z, r, w, m, axis="x", n=18, lod=2):
    """Wheel or roller lying across x or y."""
    if k.d <= lod: e = min(w * .25, r * .2); k.lathe([(r - e, -w / 2), (r, -w / 2 + e), (r, w / 2 - e), (r - e, w / 2)] if k.d == 0 else [(r, -w / 2), (r, w / 2)], (x, y, z), m, max(6, n >> k.d), (0, 90, 0) if axis == "x" else (90, 0, 0))


def caster(k, x, y, h=.10, fork="frame", tyre="tyre", lod=1):
    if k.d > lod: return
    r = h * .36; disc(k, x, y + .012, r, r, h * .24, tyre, "x", 14); B(k, x - h * .2, x + h * .2, y - r * .6, y + r * .9, r * 2.02, h, fork, 0)
    for s in (-1, 1): B(k, x + s * h * .19 - .002, x + s * h * .19 + .002, y - r * .35, y + r * .7, r * .7, r * 2.1, fork, 0, 0)


def soft(k, *a, **q):
    """Small cushion: near level with a quarter of the faces."""
    d = k.d; k.d = max(1, d); k.cushion(*a, **q); k.d = d


def pad(k, size, at, turn, m):
    """Upholstered block with full, rounded edges."""
    k.box(size, at, turn, m, min(size[2] * .42, .045))


def fil(k, pts, r=.05):
    """Rounds the corners of a bent tube."""
    n = (5, 3, 1)[k.d]; P = [Vector(p) for p in pts]; out = [P[0]]
    for a, p, b in zip(P, P[1:], P[2:]):
        u, v = a - p, b - p; q = min(r, u.length * .48, v.length * .48); s, e = p + u.normalized() * q, p + v.normalized() * q
        out += [s * (1 - t) ** 2 + p * 2 * t * (1 - t) + e * t * t for t in (i / n for i in range(n + 1))] if n > 1 else [p]
    return out + [P[-1]]


def curve(line, t):
    """Smooth curve through (y, z) points, t 0..1."""
    q = t * (len(line) - 1); i = min(int(q), len(line) - 2); t = q - i; p = [line[max(0, min(len(line) - 1, i + o))] for o in (-1, 0, 1, 2)]
    return [.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3) for a, b, c, d in zip(*p)]


def drawer(k, x0, x1, z0, z1, y, m, pull="trim", kind="bar"):
    """Drawer front or door leaf standing in front of plane y, with its handle."""
    B(k, x0, x1, y - .018, y, z0, z1, m, .003); c = (x0 + x1) / 2; w = min(.07, (x1 - x0) * .22)
    if kind == "bar" and k.d < 2:
        z = z1 - min(.05, (z1 - z0) * .35); B(k, c - w, c + w, y - .042, y - .032, z - .006, z + .006, pull, .002)
        for s in (-1, 1): B(k, c + s * w * .8 - .005, c + s * w * .8 + .005, y - .034, y - .017, z - .005, z + .005, pull, 0, 0)
    elif kind == "knob" and k.d < 2: k.lathe([(.006, 0), (.006, .012), (.014, .016), (.013, .026), (0, .03)], (c, y - .017, (z0 + z1) / 2), pull, 10 if k.d == 0 else 6, (90, 0, 0))
    elif kind == "cup" and k.d < 2: B(k, c - w, c + w, y - .036, y - .017, z1 - .055, z1 - .035, pull, .004)


def label(k, x, z, y, m, w=.035, h=.018):
    B(k, x - w, x + w, y - .004, y, z - h, z + h, m, 0, 0)


def goods(k, x0, x1, y0, y1, z, hmax, mats, kind="box", lod=2):
    """A run of plain packs on a shelf, front at y0. Few triangles: sharp boxes or eight-sided tins; far away one block per group."""
    r = k.rng; x = x0
    if k.d == 2:
        r2 = random.Random(int(z * 997 + x0 * 31)); n = max(1, round((x1 - x0) / .3)); w = (x1 - x0) / n
        for i in range(n): B(k, x0 + i * w, x0 + (i + 1) * w - .02, y0 + .01, y1, z, z + hmax * r2.uniform(.65, .9), mats[r2.randrange(len(mats))], 0)
        return
    r = random.Random(int(z * 997 + x0 * 31))
    while x < x1 - .05:
        m = mats[r.randrange(len(mats))]; w = r.uniform(.055, .15) if kind == "box" else r.uniform(.07, .10) if kind == "tin" else r.uniform(.065, .085); h = min(hmax, {"box": r.uniform(.12, .30), "tin": r.uniform(.10, .17), "bottle": r.uniform(.22, .32), "big": r.uniform(.2, .36)}[kind]); run = r.randint(2, 4)
        if kind == "big": w = r.uniform(.22, .36); run = 1
        for i in range(run):
            if x + w > x1: break
            if r.random() > .07:
                d = r.uniform(0, .025)
                if kind in ("box", "big"):
                    B(k, x + .003, x + w - .003, y0 + d, y1, z, z + h, m, 0)
                    if k.d == 0: o = [q for q in mats if q != m]; B(k, x + w * .14, x + w * .86, y0 + d - .0015, y0 + d + .002, z + h * .30, z + h * (.62 if kind == "box" else .52), o[int(x * 50) % len(o)], 0)
                elif kind == "tin":
                    for s in range(1 + (h < hmax * .45)): k.lathe([(w * .47, 0), (w * .47, h)], (x + w / 2, y0 + d + w / 2, z + s * h), m, 8 if k.d == 0 else 5)
                    B(k, x + .004, x + w - .004, y0 + w * 1.2, y1, z, z + h * .96, m, 0, 0)
                else: k.lathe([(w * .46, 0), (w * .46, h * .62), (w * .17, h * .8), (w * .17, h)], (x + w / 2, y0 + d + w / 2, z), m, 6 if k.d == 0 else 4); B(k, x + .006, x + w - .006, y0 + w * 1.25, y1, z, z + h * .62, m, 0, 0)
            x += w
        x += r.uniform(.008, .04)


def books(k, x0, x1, y0, y1, z, hmax, mats, seed=0):
    r = random.Random(int(z * 991 + x0 * 53) + seed); x = x0
    while x < x1 - .02:
        w = r.uniform(.022, .055) if k.d == 0 else r.uniform(.09, .18) if k.d == 1 else r.uniform(.3, .5); w = min(w, x1 - x); h = min(hmax, r.uniform(.19, .29)); m = mats[r.randrange(len(mats))]
        if r.random() < .05: x += w; continue
        B(k, x, x + w - .0015, y0 + r.uniform(0, .03), y1, z, z + h, m, 0); x += w


# ---------------------------------------------------------------- desks (front = the sitter)
def desk_steel(k):
    """Double pedestal steel office desk, 1.5 x .75 x .74."""
    B(k, -.75, .75, -.375, .375, .708, .74, "top", .006); B(k, -.735, .735, -.36, .36, .69, .708, "trim", 0, 1)
    for s in (-1, 1):
        a, b = sorted((s * .72, s * .30)); B(k, a, b, -.335, .345, .05, .69, "body", .005); B(k, a + .02, b - .02, -.30, .32, 0, .05, "trim", 0)
        n = [(.065, .22), (.235, .39), (.405, .56), (.575, .68)] if s < 0 else [(.065, .355), (.37, .56), (.575, .68)]
        for z0, z1 in n: drawer(k, a + .012, b - .012, z0, z1, -.335, "body", "trim", "cup")
        if k.d == 0: k.lathe([(.008, 0), (.008, .006), (0, .007)], (b - .04 if s < 0 else a + .04, -.352, .655), "trim", 10, (90, 0, 0))
    B(k, -.30, .30, -.33, .30, .60, .69, "body", .003); drawer(k, -.29, .29, .605, .685, -.33, "body", "trim", "cup"); B(k, -.30, .30, .32, .335, .22, .69, "body", .002)
    k.solid((1.5, .75, .10), (0, 0, .69)); k.solid((.44, .72, .66), (-.51, 0, .33)); k.solid((.44, .72, .66), (.51, 0, .33)); k.solid((.6, .03, .5), (0, .33, .45))


def desk_executive(k):
    """Panelled timber desk with an inlaid writing surface, 1.8 x .9 x .77."""
    W = "wood"; B(k, -.90, .90, -.45, .45, .735, .77, W, .010); B(k, -.875, .875, -.425, .425, .715, .735, W, .008, 1); B(k, -.62, .62, -.36, .30, .7695, .772, "inlay", 0)
    for s in (-1, 1):
        a, b = sorted((s * .85, s * .38)); B(k, a, b, -.40, .40, .09, .715, W, .004); B(k, a - .012, b + .012, -.412, .412, 0, .09, W, .008)
        for z0, z1 in [(.105, .36), (.375, .54), (.555, .70)]:
            drawer(k, a + .025, b - .025, z0, z1, -.40, W, "brass", "knob" if z0 > .3 else "none")
            if z0 < .3 and k.d < 2:
                for q in (-.1, .1): k.lathe([(.006, 0), (.006, .012), (.014, .016), (0, .03)], ((a + b) / 2 + q, -.417, .24), "brass", 10 if k.d == 0 else 6, (90, 0, 0))
        x = s * .85                                                                                                                       # raised fields on the sides
        for y0, y1 in ((-.36, -.02), (.02, .36)): B(k, *sorted((x, x + s * .012)), y0, y1, .15, .67, W, .010, 1)
        B(k, a + .04, b - .04, .40, .412, .15, .67, W, .010, 1)
    B(k, -.38, .38, -.38, .35, .61, .715, W, .003); drawer(k, -.36, .36, .62, .705, -.385, W, "brass", "knob"); B(k, -.38, .38, .33, .35, .09, .715, W, .003)
    for a, b in ((-.35, -.02), (.02, .35)): B(k, a, b, .35, .362, .15, .67, W, .010, 1)
    k.solid((1.8, .9, .1), (0, 0, .72)); k.solid((.5, .82, .7), (-.615, 0, .35)); k.solid((.5, .82, .7), (.615, 0, .35)); k.solid((.76, .03, .6), (0, .34, .4))


def desk_open(k):
    """Open modern desk: slim top on two closed steel loops, with a small roll-out cabinet, 1.6 x .8 x .74."""
    B(k, -.80, .80, -.40, .40, .715, .74, "top", .004)
    for s in (-1, 1):
        x = s * .72
        for y in (-.36, .36): B(k, x - .025, x + .025, y - .02, y + .02, .012, .70, "frame", .004)
        for z in (.028, .690): B(k, x - .025, x + .025, -.38, .38, z - .02, z + .025 if z > .5 else z + .015, "frame", .004)
        for y in (-.34, .34): cyl(k, x, y, 0, .012, .018, "frame", 10, 0)
    for y in (-.22, .26): B(k, -.72, .72, y - .015, y + .015, .675, .715, "frame", .003)
    B(k, -.55, .55, .20, .32, .60, .606, "frame", 0, 1)
    for s in (-1, 1): B(k, s * .55 - .002, s * .55 + .002, .20, .32, .60, .70, "frame", 0, 1)
    B(k, .24, .64, -.30, .22, .075, .585, "body", .006)
    for z0, z1 in ((.09, .315), (.325, .445), (.455, .575)): drawer(k, .248, .632, z0, z1, -.30, "body", "frame", "cup")
    for x in (.29, .59):
        for y in (-.25, .15): caster(k, x, y, .075, "frame", "frame")
    k.solid((1.6, .8, .05), (0, 0, .715)); k.solid((.05, .76, .7), (.72, 0, .35)); k.solid((.05, .76, .7), (-.72, 0, .35)); k.solid((.4, .54, .5), (.44, -.04, .33))


def desk_clerk(k):
    """Plain timber clerk's desk: four legs, one bank of drawers, low rail at the back, 1.3 x .7 x .76."""
    W = "wood"; B(k, -.65, .65, -.35, .35, .732, .76, W, .007)
    for x in (-.60, .60):
        for y in (-.30, .30): k.prism([(-.028, .732), (-.020, 0), (.020, 0), (.028, .732)], .05, (x, y, 0), (0, 0, 0), W, .005, "y")
        B(k, x - .012, x + .012, -.28, .28, .63, .732, W, .002); B(k, x - .015, x + .015, -.28, .28, .14, .175, W, .003, 1)
    B(k, -.58, .58, .288, .312, .62, .732, W, .002); B(k, -.58, .16, -.312, -.290, .65, .732, W, .002); B(k, -.60, .60, -.015, .015, .145, .17, W, .003, 1)
    B(k, .17, .575, -.31, .27, .33, .732, W, .003)
    for z0, z1 in ((.345, .47), (.48, .60), (.61, .72)): drawer(k, .185, .565, z0, z1, -.31, W, "pull", "knob")
    drawer(k, -.45, .05, .657, .727, -.312, W, "pull", "knob")
    B(k, -.63, .63, .325, .345, .76, .825, W, .005)
    for x in (-.62, .62): k.prism([(.345, 0), (.345, .065), (.20, .02), (.17, 0)], .018, (x, 0, .76), (0, 0, 90), W, .004)
    k.solid((1.3, .7, .13), (0, 0, .70)); k.solid((.41, .6, .4), (.37, 0, .53)); k.solid((.06, .64, .73), (.6, 0, .365)); k.solid((.06, .64, .73), (-.6, 0, .365))


# ---------------------------------------------------------------- office chairs
def star(k, m, r=.30, z=.095, n=5):
    for i in range(n):
        a = 2 * math.pi * i / n + .31; c, s = math.cos(a), math.sin(a); k.tube([(c * .02, s * .02, z + .012), (c * r * .55, s * r * .55, z), (c * r, s * r, z - .022)], [.024, .019, .014], m, sides=(8, 5, 4)[k.d], flat=.8)
        if k.d < 2: disc(k, c * r, s * r, .026, .026, .046, "tyre", "x", 12); rod(k, (c * r, s * r, .04), (c * r, s * r, z - .02), .008, m, 0, 6)


def chair_task(k):
    """Swivel chair with a netted back."""
    star(k, "frame"); cyl(k, 0, 0, .08, .24, .027, "frame", 12); cyl(k, 0, 0, .24, .42, .015, "steel", 10); B(k, -.10, .10, -.12, .14, .405, .435, "frame", .006)
    pad(k, (.49, .48, .10), (0, -.01, .475), (0, 0, 0), "pad")
    k.tube(fil(k, [(0, .10, .415), (0, .27, .42), (0, .285, .60), (0, .27, .78)], .07), .017, "frame", flat=1.5)
    back = [(.225, .55), (.255, .64), (.262, .72), (.25, .82), (.262, .93), (.29, 1.02)]
    f = lambda u, v: ((u - .5) * (.42 + .05 * math.sin(math.pi * v)), curve(back, v)[0] - .045 * (2 * u - 1) ** 2, curve(back, v)[1]); k.sheet(f, 10, 12, "pad", .010, .5)
    n = (6, 4, 2)[k.d]; ring = [f(i / n, 0) for i in range(n)] + [f(1, i / n) for i in range(n)] + [f(1 - i / n, 1) for i in range(n)] + [f(0, 1 - i / n) for i in range(n)]; k.tube(ring, .011, "frame", closed=True)
    for s in (-1, 1): k.tube(fil(k, [(s * .10, .02, .418), (s * .275, .02, .43), (s * .285, .03, .66)], .05), .012, "frame"); B(k, s * .285 - .035, s * .285 + .035, -.13, .13, .655, .68, "frame", .010)
    k.solid((.50, .50, .10), (0, 0, .47)); k.solid((.46, .07, .5), (0, .26, .78)); k.solid((.4, .4, .42), (0, 0, .21))


def chair_manager(k):
    """High-backed padded swivel chair with closed arms."""
    star(k, "frame", .32); cyl(k, 0, 0, .08, .25, .03, "frame", 12); cyl(k, 0, 0, .25, .41, .018, "frame", 10, 1); B(k, -.12, .12, -.14, .16, .395, .425, "frame", .006)
    pad(k, (.54, .54, .15), (0, -.02, .485), (3, 0, 0), "pad")
    for i, (z, h, y) in enumerate(((.655, .22, .225), (.835, .21, .252), (1.01, .20, .28), (1.17, .17, .318))): pad(k, (.52 - .035 * i, h, .13), (0, y, z), (99 if i < 2 else 104, 0, 0), "pad")
    k.sheet(lambda u, v: ((u - .5) * (.45 - .06 * v), .275 + .02 * math.sin(math.pi * v) + .085 * v * v, .50 + v * .70), 4, 8, "frame", .018)
    for s in (-1, 1): k.tube(fil(k, [(s * .24, -.10, .45), (s * .315, -.12, .47), (s * .315, -.16, .68), (s * .315, .14, .70), (s * .26, .27, .62)], .06), .016, "frame", flat=1.4); soft(k, (.075, .30, .045), (s * .315, -.01, .715), (3, 0, 0), "pad", .4)
    k.solid((.56, .56, .14), (0, 0, .48)); k.solid((.52, .13, .72), (0, .27, .90), (8, 0, 0)); k.solid((.4, .4, .4), (0, 0, .2)); k.solid((.08, .4, .25), (.31, 0, .60)); k.solid((.08, .4, .25), (-.31, 0, .60))


def chair_cantilever(k):
    """Visitor chair on one bent tube without rear legs."""
    r = .0125
    for s in (-1, 1): k.tube(fil(k, [(0, .235, .0125), (s * .245, .235, .0125), (s * .245, -.25, .0125), (s * .245, -.235, .445), (s * .245, .20, .425), (s * .245, .285, .86), (0, .285, .86)], .065), r, "tube")
    for s in (-1, 1): k.tube(fil(k, [(s * .25, .232, .60), (s * .27, .15, .655), (s * .27, -.20, .655), (s * .252, -.238, .43)], .05), r * .9, "tube"); B(k, s * .27 - .022, s * .27 + .022, -.17, .14, .664, .686, "arm", .008)
    rod(k, (-.245, -.12, .433), (.245, -.12, .433), .009, "tube", 1); rod(k, (-.245, .12, .425), (.245, .12, .425), .009, "tube", 1)
    pad(k, (.465, .46, .075), (0, -.015, .468), (-2, 0, 0), "pad"); pad(k, (.455, .36, .06), (0, .238, .715), (79, 0, 0), "pad")
    k.solid((.52, .48, .48), (0, 0, .24)); k.solid((.5, .07, .4), (0, .25, .68))


def chair_visitor(k):
    """Square visitor's armchair: timber frame, upholstered seat and back."""
    W = "wood"
    for s in (-1, 1):
        x = s * .275; B(k, x - .02, x + .02, -.265, -.225, 0, .64, W, .005); k.prism([(.215, 0), (.255, 0), (.262, .45), (.33, .84), (.295, .85), (.222, .46)], .04, (x, 0, 0), (0, 0, 90), W, .005)
        k.prism([(-.28, .64), (.285, .625), (.292, .65), (-.28, .668)], .055, (x, 0, 0), (0, 0, 90), W, .007); B(k, x - .012, x + .012, -.225, .22, .375, .425, W, .003); B(k, x - .010, x + .010, -.225, .22, .13, .155, W, .003, 1)
    B(k, -.255, .255, -.262, -.238, .375, .425, W, .003); B(k, -.255, .255, .222, .246, .375, .425, W, .003, 1); B(k, -.265, .265, -.012, .012, .13, .155, W, .003, 1)
    pad(k, (.50, .50, .11), (0, -.01, .465), (0, 0, 0), "pad"); pad(k, (.50, .40, .08), (0, .262, .70), (80, 0, 0), "pad"); B(k, -.255, .255, .305, .325, .79, .84, W, .005, 1)
    k.solid((.59, .54, .48), (0, 0, .24)); k.solid((.55, .08, .42), (0, .28, .66), (10, 0, 0)); k.solid((.05, .55, .2), (.275, 0, .56)); k.solid((.05, .55, .2), (-.275, 0, .56))


def chair_stack_shell(k):
    """Moulded shell on four steel legs, for halls and waiting rooms."""
    line = [(-.225, .435), (-.20, .452), (-.05, .445), (.10, .438), (.175, .47), (.205, .56), (.225, .68), (.25, .79), (.262, .815)]
    def f(u, v):
        y, z = curve(line, v); e = (2 * u - 1) ** 2; w = .45 - .05 * max(0, v - .55) * 2 - .05 * max(0, .08 - v) * 8; return ((u - .5) * w, y - (.035 * e if v > .55 else 0) * min(1, (v - .55) * 5), z + (.028 * e if v < .5 else .028 * e * max(0, 1 - (v - .5) * 4)))
    k.sheet(f, 12, 22, "shell", .007, .5)
    for s in (-1, 1):
        k.tube(fil(k, [(s * .235, -.235, .008), (s * .185, -.17, .425), (s * .185, .12, .420), (s * .235, .25, .008)], .04), .0105, "leg")
        if k.d < 2:
            for y in (-.235, .25): cyl(k, s * .235, y, 0, .025, .014, "foot", 8, 1)
    for y in (-.12, .09): rod(k, (-.185, y, .421), (.185, y, .421), .009, "leg", 1)
    k.solid((.46, .46, .45), (0, 0, .225)); k.solid((.44, .06, .36), (0, .225, .63), (8, 0, 0))


def chair_stack_ply(k):
    """Stacking chair with moulded plywood seat and back on two sled hoops."""
    for s in (-1, 1): k.tube([(s * .200, .165, .46), (s * .205, .205, .62), (s * .205, .235, .82)], .010, "leg"); k.tube(fil(k, [(s * .200, .165, .46), (s * .225, .25, .011), (s * .225, -.25, .011), (s * .200, -.19, .432), (s * .200, .165, .425)], .045), .010, "leg")
    for y in (-.15, .13): rod(k, (-.2, y, .429), (.2, y, .427), .008, "leg", 1)
    rod(k, (-.225, .10, .011), (.225, .10, .011), .008, "leg", 1)
    k.sheet(lambda u, v: ((u - .5) * (.42 + .02 * math.sin(math.pi * v)), -.225 + .43 * v, .452 - .012 * math.sin(math.pi * u) - .022 * max(0, .15 - v) / .15 + .012 * v * v), 8, 8, "ply", .012, .5)
    k.sheet(lambda u, v: ((u - .5) * (.43 - .02 * (2 * v - 1) ** 2), .222 + .03 * v + .028 * math.sin(math.pi * u) - .012, .63 + .20 * v), 10, 4, "ply", .011, .5)
    if k.d == 0:
        for s in (-1, 1):
            for z in (.68, .78): k.lathe([(.007, 0), (.006, .004), (0, .005)], (s * .185, .205 + (z - .63) * .15, z), "leg", 8, (90, 0, 0))
    k.solid((.46, .5, .45), (0, 0, .225)); k.solid((.44, .05, .26), (0, .23, .72))


def chair_hoop(k):
    """Restaurant chair: turned seat, hoop back with an inner hoop, splayed legs."""
    W = "wood"; k.lathe([(.17, .425), (.205, .43), (.212, .447), (.205, .46), (.19, .463)], (0, 0, 0), W, (28, 14, 8)[k.d]); k.lathe([(.188, .462), (.186, .474), (.12, .48), (0, .478)], (0, 0, 0), "seat", (24, 12, 8)[k.d])
    for x, y, a, b in ((-.15, -.15, -.19, -.21), (.15, -.15, .19, -.21), (-.13, .15, -.17, .235), (.13, .15, .17, .235)): k.tube([(x, y, .43), ((x + a) / 2, (y + b) / 2, .22), (a, b, 0)], [.0175, .016, .0125], W)
    def hoop(w, h, y): n = (16, 8, 5)[k.d]; return [(-w * math.cos(t) * (1 + .12 * math.sin(t)), y + .085 * math.sin(t) ** .8, .44 + h * math.sin(t) ** .75) for t in (math.pi * i / n for i in range(n + 1))]
    k.tube(hoop(.175, .43, .125), .0135, W); k.tube(hoop(.095, .30, .135), .010, W); n = (24, 12, 6)[k.d]
    k.tube([(.155 * math.cos(2 * math.pi * i / n), .165 * math.sin(2 * math.pi * i / n), .20) for i in range(n)], .008, W, closed=True)
    k.solid((.40, .42, .47), (0, 0, .235)); k.solid((.36, .05, .4), (0, .19, .67))


# ---------------------------------------------------------------- waiting
def bench_beam(k, n=3):
    """Steel seats with cut-outs on one beam, .58 a seat (three: 1.74)."""
    H = n * .29; B(k, -H + .07, H - .07, -.035, .035, .30, .36, "frame", .006)
    for s in (-1, 1):
        x = s * (H - .31); B(k, x - .03, x + .03, -.025, .025, .05, .31, "frame", .004); k.tube([(x, -.28, .02), (x, -.1, .045), (x, .1, .045), (x, .30, .02)], .022, "frame", flat=1.2)
        for y in (-.27, .29): cyl(k, x, y, 0, .02, .022, "frame", 8, 0)
    line = [(-.24, .405), (-.20, .428), (-.05, .415), (.13, .405), (.20, .45), (.24, .58), (.29, .74), (.325, .83)]
    for i in range(n):
        x = (i - (n - 1) / 2) * .58; k.sheet(lambda u, v: (x + (u - .5) * .52, curve(line, v)[0], curve(line, v)[1] + .012 * (2 * u - 1) ** 2), 4, 12, "seat", .010); B(k, x - .07, x + .07, -.10, .10, .355, .405, "frame", 0, 1)
        if k.d == 0:
            for j in range(4): k.sheet(lambda u, v: (x + (u - .5) * .36, curve(line, .60 + j * .085 + v * .035)[0] - .008, curve(line, .60 + j * .085 + v * .035)[1]), 2, 1, "frame", .002)
    for i in range(n + 1): x = -H + i * .58; k.tube(fil(k, [(x, .10, .33), (x, .19, .56), (x, -.19, .60), (x, -.10, .36)], .05), .011, "frame", caps=False) if k.d < 2 else None; B(k, x - .02, x + .02, -.18, .16, .595, .62, "frame", .006, 1)
    B(k, -H, H, -.02, .02, .32, .345, "frame", 0, 1); k.solid((2 * H, .52, .45), (0, 0, .225)); k.solid((2 * H - .04, .08, .42), (0, .27, .64), (12, 0, 0))


def bench_padded(k):
    """Upholstered backless bench, 1.5 wide."""
    for i in (-1, 0, 1): pad(k, (.50, .50, .13), (i * .5, 0, .43), (0, 0, 0), "pad")
    B(k, -.74, .74, -.235, .235, .335, .375, "frame", .004)
    for s in (-1, 1): k.tube(fil(k, [(s * .62, -.20, .335), (s * .62, -.22, .012), (s * .62, .22, .012), (s * .62, .20, .335)], .04), .014, "frame")
    rod(k, (-.62, 0, .012), (.62, 0, .012), .010, "frame", 1); k.solid((1.5, .5, .5), (0, 0, .25))


def bench_timber(k):
    """Slatted hall bench with a high back, 1.5 wide."""
    W = "wood"
    for x in (-.70, 0, .70):
        k.prism([(-.24, 0), (-.18, 0), (-.175, .40), (.12, .37), (.17, 0), (.235, 0), (.215, .42), (.30, .93), (.262, .94), (.165, .47), (-.24, .455)], .045, (x, 0, 0), (0, 0, 90), "end", .006)
        if x: k.prism([(-.25, .64), (.235, .635), (.24, .665), (-.25, .675), (-.265, .66)], .06, (x, 0, 0), (0, 0, 90), W, .008); B(k, x - .02, x + .02, -.235, -.195, .45, .645, "end", .004)
    for i in range(6): B(k, -.75, .75, -.245 + i * .068, -.185 + i * .068, .462 - (.006 * i), .484 - (.006 * i), W, .006)
    for i in range(5): z = .545 + i * .082; k.box((1.5, .018, .066), (0, .168 + (z - .47) * .205, z), (-11.5, 0, 0), W, .006)
    k.solid((1.5, .5, .48), (0, 0, .24)); k.solid((1.5, .06, .5), (0, .22, .70), (-11, 0, 0))


def bench_changing(k):
    """Changing-room bench: three planks on steel hoops, 1.5 wide."""
    for y in (-.115, 0, .115): B(k, -.75, .75, y - .05, y + .05, .425, .455, "wood", .008)
    for x in (-.58, .58): k.tube(fil(k, [(x, -.15, .008), (x, -.15, .415), (x, .15, .415), (x, .15, .008)], .035), .015, "frame"); B(k, x - .02, x + .02, -.18, -.12, 0, .008, "frame", 0, 0); B(k, x - .02, x + .02, .12, .18, 0, .008, "frame", 0, 0)
    rod(k, (-.58, 0, .413), (.58, 0, .413), .010, "frame", 1); k.solid((1.5, .34, .455), (0, 0, .2275))


# ---------------------------------------------------------------- cabinets, lockers (back on y 0, depth towards -y)
def cabinet_file(k):
    """Four-drawer filing cabinet, .46 x .62 x 1.32, back on y 0."""
    B(k, -.23, .23, -.60, 0, .04, 1.32, "body", .006); B(k, -.215, .215, -.58, -.02, 0, .04, "trim", 0)
    for i in range(4): z = .055 + i * .315; drawer(k, -.218, .218, z, z + .30, -.60, "body", "trim", "bar"); label(k, 0, z + .20, -.618, "card"); B(k, .16, .19, -.622, -.617, z + .245, z + .262, "trim", 0, 0)
    k.solid((.46, .62, 1.32), (0, -.31, .66))


def cabinet_lateral(k):
    """Wide low filing cabinet with three drawers, .9 x .47 x 1.0, back on y 0."""
    B(k, -.45, .45, -.45, 0, .05, .985, "body", .005); B(k, -.455, .455, -.462, .0, .985, 1.005, "top", .005); B(k, -.43, .43, -.43, -.02, 0, .05, "trim", 0)
    for i in range(3): z = .065 + i * .306; drawer(k, -.438, .438, z, z + .294, -.45, "body", "trim", "none"); B(k, -.43, .43, -.480, -.467, z + .262, z + .280, "trim", .003, 1)
    for i in range(3): label(k, -.32, .27 + i * .306, -.468, "trim", .04, .016)
    k.solid((.9, .47, 1.0), (0, -.235, .5))


def cabinet_doors(k):
    """Steel stationery cupboard with two doors, .9 x .45 x 1.8, back on y 0."""
    B(k, -.45, .45, -.43, 0, .05, 1.80, "body", .006); B(k, -.43, .43, -.41, -.02, 0, .05, "trim", 0)
    for s in (-1, 1):
        a, b = sorted((s * .003, s * .44)); B(k, a, b, -.448, -.43, .065, 1.785, "body", .004); B(k, a + .05, b - .05, -.451, -.447, .12, 1.73, "body", .003, 0)
        if k.d < 2:
            for z in (.16, .90, 1.68): B(k, s * .44 - .008, s * .44 + .008, -.452, -.432, z, z + .08, "trim", 0, 0)
    B(k, .025, .05, -.475, -.447, .92, 1.04, "trim", .004, 1); label(k, -.22, 1.60, -.451, "trim", .05, .02)
    for i in range(3):
        for s in (-1, 1): B(k, s * .22 - .06, s * .22 + .06, -.454, -.450, .22 + i * .03, .232 + i * .03, "trim", 0, 0)
    k.solid((.9, .45, 1.8), (0, -.225, .9))


def lockers(k, cols, rows, top):
    w = .30; W = cols * w; B(k, -W / 2, W / 2, -.46, 0, .10, 1.80, "body", .004); B(k, -W / 2 + .01, W / 2 - .01, -.43, -.02, 0, .10, "trim", 0); h = 1.68 / rows
    if top: k.prism([(-.47, 1.80), (0, 1.80), (0, 1.95)], W, (0, 0, 0), (0, 0, 90), "body", .003)
    for i in range(cols):
        for j in range(rows):
            x0 = -W / 2 + i * w + .006; x1 = x0 + w - .012; z0 = .11 + j * h; z1 = z0 + h - .010; B(k, x0, x1, -.477, -.46, z0, z1, "door", .003)
            if k.d == 0:
                for q in range(4):
                    for zz in ((z1 - .06, z0 + .06) if rows == 1 else (z1 - .06,)): B(k, x0 + .07, x1 - .07, -.4795, -.4765, zz - q * .018, zz + .007 - q * .018, "trim", 0)
            B(k, x1 - .05, x1 - .032, -.492, -.476, (z0 + z1) / 2 - .05, (z0 + z1) / 2 + .03, "trim", .003, 1); label(k, x0 + .06, (z0 + z1) / 2 + .1, -.477, "trim", .022, .014)
    k.solid((W, .48, 1.8), (0, -.24, .9))


def locker_tall(k): "Three full-height lockers under a sloping top, .9 x .48 x 1.95, back on y 0."; lockers(k, 3, 1, True)
def locker_two(k): "Six half-height lockers, .9 x .48 x 1.8, back on y 0."; lockers(k, 3, 2, False)


def locker_open(k):
    """Open duty locker for kit: two bays with a shelf, hooks, a jacket and a drawer below, 1.2 x .5 x 1.9, back on y 0."""
    W = "body"; B(k, -.60, .60, -.012, 0, .04, 1.90, W, 0)
    for x in (-.59, 0, .59): B(k, x - .010, x + .010, -.50, -.01, 0, 1.90, W, .003)
    for z in (.05, .44, 1.52, 1.88): B(k, -.58, .58, -.49, -.012, z, z + .02, W, .002)
    for s in (-1, 1):
        c = s * .295; drawer(k, c - .27, c + .27, .075, .435, -.485, "front", W, "cup"); rod(k, (c - .28, -.25, 1.44), (c + .28, -.25, 1.44), .010, W, 1)
        for q in ((-.12, .02, .15) if s < 0 else (-.05, .13)):                                                                             # hanging jackets
            k.sheet(lambda u, v, q=q: (c + q + .035 * math.sin(math.pi * u) * (.5 + v) * (1 if q > 0 else -1), -.25 + (u - .5) * (.22 + .22 * min(1, v * 3.5)), 1.43 - v * (.68 + q * .3)), 6, 8, "cloth", .035, .5)
        B(k, c - .22, c + .05, -.40, -.10, 1.54, 1.66, "cloth" if s > 0 else "front", .02); k.lathe([(.13, 0), (.135, .05), (.11, .11), (.05, .15), (0, .155)], (c + .15, -.26, 1.54), "cloth" if s < 0 else "front", (16, 8, 6)[k.d])
        for q in (-.16, -.03): B(k, c + q - .05, c + q + .05, -.40, -.12, .46, .53, "front", .015, 1); B(k, c + q - .045, c + q + .045, -.20, -.12, .53, .68, "front", .015, 1)
    k.solid((1.2, .5, 1.9), (0, -.25, .95))


# ---------------------------------------------------------------- shelving
def rack(k, w, d, h, zs, m="frame", post=.035):
    """Steel posts and shelf trays, back on y 0."""
    for x in (-w / 2 + post / 2, w / 2 - post / 2):
        for y in (-d + post / 2, -post / 2): B(k, x - post / 2, x + post / 2, y - post / 2, y + post / 2, 0, h, m, .002)
    for z in zs: B(k, -w / 2, w / 2, -d, 0, z - .03, z, m, .003)


def shelf_wall(kind):
    def f(k):
        w, d, h = 1.0, .42, 2.1; B(k, -.5, .5, -.015, 0, .1, h, "frame", 0); B(k, -.5, .5, -d, 0, 0, .10, "frame", .004)
        for x in (-.488, .488): B(k, x - .012, x + .012, -.05, 0, .1, h, "frame", .002, 1)
        for i in range(5):
            z = .12 + i * .40; y = -d if i == 0 else -.36
            if i: B(k, -.495, .495, y, -.015, z - .02, z, "frame", .002); B(k, -.495, .495, y - .008, y, z - .035, z + .004, "tag", 0, 1)
            goods(k, -.475, .475, y + .015, -.03, z, .335, ("a", "b", "tag"), kind if i or kind != "tin" else "big")
        k.solid((1.0, d, h), (0, -d / 2, h / 2))
    return f


def shelf_gondola(k):
    """Free-standing double-sided shop shelving, 1.2 x .86 x 1.5."""
    B(k, -.60, .60, -.43, .43, 0, .12, "frame", .005); B(k, -.60, .60, -.018, .018, .12, 1.50, "frame", .003)
    for s in (-1, 1):
        for i in range(4):
            z = .13 + i * .345; dep = .42 if i == 0 else .34 - .03 * i
            if i: B(k, -.595, .595, *sorted((s * .018, s * dep)), z - .02, z, "frame", .002); B(k, -.595, .595, *sorted((s * dep, s * (dep + .008))), z - .034, z + .004, "tag", 0, 1)
            if s < 0: goods(k, -.58, .58, -dep + .012, -.025, z, .29, ("a", "b", "tag"), ("big", "box", "tin", "box")[i])
            else:                                                                                                                       # rear side: built mirrored
                n = 4 if k.d < 2 else 2; r = random.Random(i * 7 + 3); W = 1.16 / n
                for j in range(n): h = r.uniform(.14, .29); m = ("a", "b", "tag")[r.randrange(3)]; [B(k, -.58 + j * W + q * W / 3 + .004, -.58 + j * W + (q + 1) * W / 3 - .004, .025, dep - .012, z, z + h, m, 0) for q in range(3)] if k.d < 2 else B(k, -.58 + j * W, -.60 + (j + 1) * W, .025, dep - .012, z, z + h, m, 0)
    k.solid((1.2, .86, .5), (0, 0, .25)); k.solid((1.2, .7, 1.0), (0, 0, 1.0))


def shelf_produce(k):
    """Sloping greengrocer's stand with crates of fruit, 1.4 x .8 x 1.15."""
    W = "wood"
    for x in (-.67, .67): k.prism([(-.40, 0), (-.34, 0), (-.34, .30), (.34, .85), (.34, 0), (.40, 0), (.40, 1.0), (-.40, .42)], .035, (x, 0, 0), (0, 0, 90), W, .004)
    B(k, -.655, .655, -.36, .36, .10, .125, W, .003, 1); B(k, -.655, .655, .36, .385, .10, 1.12, W, .003); a = 36; ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a)); r = random.Random(5)
    for j in range(2):
        for i in range(3):
            c = Vector((-.435 + i * .435, -.185 + j * .385, .60 + j * .285)); T = Matrix.Rotation(math.radians(a), 3, "X"); P = lambda x, y, z: tuple(c + T @ Vector((x, y, z))); m = ("a", "b", "c")[(i + j * 2) % 3]
            for s in (-1, 1): k.box((.42, .012, .13), P(0, s * .205, 0), (a, 0, 0), W, .002); k.box((.012, .41, .13), P(s * .204, 0, 0), (a, 0, 0), W, .002)
            k.box((.40, .40, .10), P(0, 0, -.012), (a, 0, 0), m, .02 if k.d == 0 else 0)
            if k.d < 2:
                n = 4 if k.d == 0 else 2; q = .40 / n
                for u in range(n):
                    for v in range(n): R = q * .52; k.lathe([(0, -R * .9), (R * .75, -R * .55), (R, 0), (R * .72, R * .62), (0, R * .8)], P((u - n / 2 + .5) * q + r.uniform(-.008, .008), (v - n / 2 + .5) * q, .045 + r.uniform(0, .012)), m, 6)
    for i in range(3): x = -.435 + i * .435; B(k, x - .06, x + .06, .352, .360, 1.0, 1.10, W, .002, 0)
    k.solid((1.4, .8, .5), (0, 0, .25)); k.solid((1.4, .5, .7), (0, .15, .6)) ; k.solid((1.4, .08, 1.12), (0, .36, .56))


def case_books(low, mixed):
    def f(k):
        W = "wood"; w, d, h, n = 1.0, .32, 1.5 if low else 2.4, 4 if low else 6; B(k, -w / 2, w / 2, -.014, 0, .08, h - .03, W, 0); B(k, -w / 2 + .01, w / 2 - .01, -d + .02, 0, 0, .08, W, .003); B(k, -w / 2 - .0, w / 2 + .0, -d - .012, 0, h - .035, h, W, .008)
        for s in (-1, 1): B(k, *sorted((s * w / 2, s * (w / 2 - .024))), -d, -.0, 0, h - .03, W, .003)
        sp = (h - .035 - .08) / n; r = random.Random(3 if mixed else 8)
        for i in range(n):
            z = .08 + i * sp; B(k, -w / 2 + .02, w / 2 - .02, -d + .005, -.012, z, z + .022, W, .002); z += .022; L, R = -w / 2 + .03, w / 2 - .03
            if mixed and i in (1, 4): B(k, L + .02, L + .30, -d + .04, -.05, z, z + .20, "b", .004); books(k, L + .36, R, -d + .03, -.04, z, sp - .05, ("a", "b", "c"), 4); continue
            if mixed and i == 3:
                for q in range(3): B(k, L + .05, L + .31 - q * .02, -d + .03, -.05, z + q * .045, z + (q + 1) * .045 - .002, "abc"[q], .002)
                k.lathe([(.05, 0), (.075, .05), (.06, .15), (.035, .2), (.042, .22)], (R - .12, -.17, z), "a", (14, 8, 5)[k.d]); books(k, L + .36, R - .24, -d + .03, -.04, z, sp - .05, ("a", "b", "c"), 4); continue
            books(k, L, R - (r.uniform(.06, .3) if i % 2 else .01), -d + .025, -.03, z, sp - .05, ("a", "b", "c"), 2 if mixed else 0)
        k.solid((w, d, h), (0, -d / 2, h / 2))
    return f


def shelf_med(kind):
    def f(k):
        w, d, h = .95, .40, 1.95
        for x in (-w / 2 + .013, w / 2 - .013):
            for y in (-d + .013, -.013): cyl(k, x, y, 0, h, .013, "frame", 8)
        for i in range(5):
            z = .15 + i * .42; B(k, -w / 2, w / 2, -d, 0, z - .022, z, "frame", .004)
            if i == 4: goods(k, -.44, .10, -d + .03, -.04, z, .16, ("a", "b"), "big"); continue
            if kind == "linen":
                for j in range(3):
                    x = -.44 + j * .30
                    for q in range((4, 5, 3, 5)[i] - j % 2): B(k, x + (q * 7 % 3) * .004, x + .27 - (q * 5 % 3) * .004, -.365 + (q * 3 % 4) * .004, -.035, z + q * .064, z + .062 + q * .064, "abc"[(i + j) % 3], .014)
            elif kind == "bins":
                for j in range(4):
                    x = -.455 + j * .23; m = "abc"[(i + j) % 3]; B(k, x, x + .215, -.37, -.03, z, z + .015, m, 0); B(k, x, x + .006, -.37, -.03, z, z + .15, m, 0); B(k, x + .209, x + .215, -.37, -.03, z, z + .15, m, 0); B(k, x, x + .215, -.376, -.368, z, z + .10, m, .002); B(k, x, x + .215, -.036, -.03, z, z + .17, m, 0)
                    B(k, x + .02, x + .195, -.35, -.05, z + .015, z + .08 + .02 * ((i * j) % 3), "frame", 0, 1); label(k, x + .107, z + .05, -.377, "frame", .04, .018)
            else: goods(k, -.44, .44, -d + .025, -.04, z, .33, ("a", "b", "c", "frame"), "bottle" if i == 2 else "box")
        k.solid((w, d, h), (0, -d / 2, h / 2))
    return f


def rack_evidence(k):
    """Archive rack with closed cartons, 1.9 x .48 x 2.1, back on y 0."""
    rack(k, 1.9, .48, 2.1, [.12 + i * .62 for i in range(4)]); r = random.Random(11)
    for i in range(4):
        z = .12 + i * .62
        for j in range(4):
            if (i, j) in ((3, 1), (1, 3)): continue
            x = -.90 + j * .455 + r.uniform(0, .02); w = .39; h = r.uniform(.26, .30); t = r.uniform(-3, 3); m = "box"; k.box((w, .38, h), (x + w / 2, -.245, z + h / 2), (0, 0, t), m, .004); k.box((w + .012, .392, .06), (x + w / 2, -.245, z + h - .02), (0, 0, t), m, .003); B(k, x + w / 2 - .07, x + w / 2 + .07, -.4465, -.438, z + .07, z + .16, "tag", 0, 1, (0, 0, t))
            if (i + j) % 3 == 0 and i < 3: k.box((.36, .36, .22), (x + .2, -.25, z + h + .125), (0, 0, -t * 2), "box", .004)
    for s in (-1, 1): rod(k, (s * .93, -.47, .3), (s * .93, -.02, 1.8), .006, "frame", 0, 6)
    k.solid((1.9, .48, 2.1), (0, -.24, 1.05))


def rack_files(k):
    """Archive rack with rows of lever-arch files, 1.9 x .42 x 2.1, back on y 0."""
    rack(k, 1.9, .42, 2.1, [.10, .49, .88, 1.27, 1.66, 2.05])
    for i in range(5):
        z = .10 + i * .39; r = random.Random(i + 2); x = -.90
        while x < .84:
            w = .075 if k.d < 2 else .30; run = r.randint(3, 8) if k.d < 2 else 1; m = "ab"[r.randrange(2)]
            for _ in range(run):
                if x > .84: break
                if k.d < 2 and r.random() < .08: x += w; continue
                B(k, x, min(.9, x + w - .003), -.36 - r.uniform(0, .015), -.07, z, z + .315, m, 0)
                if k.d == 0: B(k, x + .014, x + w - .018, -.3785, -.36, z + .16, z + .27, "tag", 0)
                x += w
            x += .02
    k.solid((1.9, .42, 2.1), (0, -.21, 1.05))


def rack_steel(k):
    """Workshop rack: heavy shelves with crates, tins and coiled hose, 1.5 x .5 x 1.9, back on y 0."""
    rack(k, 1.5, .5, 1.9, [.15, .72, 1.29, 1.87], "frame", .045); r = random.Random(4)
    for s in (-1, 1): rod(k, (s * .728, -.48, .2), (s * .728, -.02, 1.2), .007, "frame", 0, 6); rod(k, (s * .728, -.02, .2), (s * .728, -.48, 1.2), .007, "frame", 0, 6)
    for x, w, h, m in ((-.68, .46, .30, "box"), (-.17, .40, .36, "bin"), (.28, .40, .28, "box")): B(k, x, x + w, -.44, -.06, .15, .15 + h, m, .006); B(k, x + w / 2 - .05, x + w / 2 + .05, -.447, -.438, .15 + h - .09, .15 + h - .06, "frame", 0, 0)
    for j, x in enumerate((-.60, -.42, -.24, -.06)): h = (.2, .24, .2, .16)[j]; cyl(k, x, -.30, .72, .72 + h, .08, ("bin", "frame", "bin", "tin")[j], 14, 2, .004); (k.tube([(x - .08, -.30, .72 + h - .03), (x, -.36, .72 + h - .10), (x + .08, -.30, .72 + h - .03)], .003, "frame", sides=4) if k.d == 0 else None)
    for q in range(4): n = (18, 10, 6)[k.d]; k.tube([(.40 + (.17 - .008 * q) * math.cos(2 * math.pi * i / n), -.25 + (.17 - .008 * q) * math.sin(2 * math.pi * i / n), .742 + q * .032) for i in range(n)], .017, "tin", closed=True, sides=(7, 5, 3)[k.d])
    for i in range(4): x = -.70 + i * .235; B(k, x, x + .215, -.45, -.12, 1.29, 1.31, "bin", 0); B(k, x, x + .215, -.45, -.44, 1.29, 1.39, "bin", .002); B(k, x, x + .008, -.45, -.12, 1.29, 1.44, "bin", 0); B(k, x + .207, x + .215, -.45, -.12, 1.29, 1.44, "bin", 0); B(k, x + .02, x + .195, -.43, -.13, 1.30, 1.37, "frame", 0, 1)
    B(k, .30, .68, -.42, -.10, 1.29, 1.55, "box", .005, 2, (0, 0, 4)); k.solid((1.5, .5, 1.9), (0, -.25, .95))


# ---------------------------------------------------------------- shop stock for fixed counters and shelves
def stock_tins(k): "Group of tins and jars, .8 x .3."; goods(k, -.40, .40, -.15, .14, 0, .30, ("a", "b", "c"), "tin"); k.solid((.8, .3, .2), (0, 0, .1))
def stock_bottles(k): "Group of bottles, .8 x .25."; goods(k, -.40, .40, -.125, .115, 0, .32, ("a", "b", "c"), "bottle"); k.solid((.8, .25, .26), (0, 0, .13))
def stock_packets(k): "Group of upright packets, .8 x .3."; goods(k, -.40, .40, -.15, .14, 0, .30, ("a", "b", "c"), "box"); k.solid((.8, .3, .24), (0, 0, .12))


# ---------------------------------------------------------------- things on desks (stand on z 0 of the desk top)
def cash_register(k):
    """Till with keys, display and drawer, .40 x .44."""
    B(k, -.20, .20, -.21, .21, 0, .10, "body", .006); drawer(k, -.19, .19, .012, .088, -.21, "body", "dark", "cup"); k.prism([(-.19, .10), (.19, .10), (.19, .27), (.02, .27), (-.17, .135)], .36, (0, 0, 0), (0, 0, 90), "body", .008)
    a = 35.4; ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a)); at = lambda u, v, h: (u, -.17 + v * ca - h * sa, .135 + v * sa + h * ca)
    k.box((.31, .20, .006), at(0, .115, .001), (a, 0, 0), "dark", .001)
    if k.d == 0:
        for i in range(7):
            for j in range(4): k.box((.030, .030, .012), at(-.123 + i * .041, .043 + j * .046, .008), (a, 0, 0), "key" if i < 5 else "body", .003)
    elif k.d == 1: k.box((.18, .18, .012), at(-.04, .11, .006), (a, 0, 0), "key", 0)
    B(k, -.13, .13, .04, .13, .30, .39, "dark", .006); B(k, -.03, .03, .07, .10, .26, .31, "dark", 0, 1); B(k, -.11, .11, .036, .041, .325, .37, "key", 0, 1)
    B(k, -.165, -.09, .02, .16, .268, .285, "dark", .003, 1); k.sheet(lambda u, v: (-.155 + u * .055, .03 - .035 * math.sin(v * 1.6), .286 + .05 * v - .02 * v * v), 2, 5, "key", .001) if k.d == 0 else None
    k.solid((.40, .42, .28), (0, 0, .14))


def monitor_flat(k):
    """Flat screen with keyboard and mouse, .56 wide; screen centre at y .08, keyboard towards the sitter."""
    B(k, -.28, .28, .075, .100, .12, .46, "case", .005); B(k, -.268, .268, .0735, .0755, .135, .448, "screen", 0); B(k, -.15, .15, .10, .125, .20, .38, "case", .008, 1)
    k.tube([(0, .125, .30), (0, .15, .20), (0, .135, .012)], .018, "case", flat=1.6); B(k, -.12, .12, .03, .21, 0, .012, "case", .004)
    keyboard(k); k.solid((.56, .04, .36), (0, .09, .28))


def keyboard(k):
    B(k, -.22, .22, -.27, -.125, .002, .018, "case", .004)
    if k.d == 0:
        for j in range(5): [B(k, -.212 + i * .0425, -.212 + (i + 1) * .0425 - .005, -.262 + j * .026, -.262 + j * .026 + .021, .018, .024, "key", 0) for i in range(10)]
    elif k.d == 1: B(k, -.21, .21, -.262, -.133, .018, .023, "key", 0)
    pad(k, (.06, .10, .034), (.29, -.19, .014), (0, 0, 0), "case") if k.d < 2 else None


def monitor_tube(k):
    """Old office computer: deep glass screen on a flat case, keyboard in front."""
    B(k, -.21, .21, -.09, .30, 0, .11, "case", .006); B(k, .02, .18, -.093, -.089, .04, .075, "key", 0, 1); B(k, -.18, -.06, -.093, -.089, .03, .04, "key", 0, 0)
    B(k, -.09, .09, -.01, .19, .11, .135, "case", .004); B(k, -.20, .20, -.09, .03, .135, .48, "case", .012); k.prism([(-.17, .16), (.17, .16), (.17, .45), (-.17, .45)], .16, (0, .10, 0), (0, 0, 0), "case", .02); B(k, -.12, .12, .17, .27, .19, .40, "case", .02, 1)
    k.sheet(lambda u, v: ((u - .5) * .325, -.090 - .010 * math.sin(math.pi * u) * math.sin(math.pi * v), .195 + v * .245), 6, 6, "screen", .003); B(k, .13, .165, -.095, -.088, .155, .168, "key", 0, 0)
    B(k, -.22, .22, -.31, -.15, .002, .026, "case", .006); B(k, -.205, .12, -.30, -.165, .026, .034, "key", 0, 1); B(k, .135, .205, -.30, -.165, .026, .034, "key", 0, 1)
    k.solid((.42, .4, .48), (0, .1, .24))


def laptop(k):
    """Open notebook computer, .34 wide."""
    B(k, -.17, .17, -.12, .11, .004, .020, "case", .004); B(k, -.15, .15, -.03, .09, .0195, .0215, "key", 0); B(k, -.045, .045, -.105, -.045, .0195, .0208, "key", 0, 0)
    k.box((.34, .009, .225), (0, .147, .125), (-18, 0, 0), "case", .003); k.box((.318, .002, .198), (0, .142, .127), (-18, 0, 0), "screen", 0); k.solid((.34, .23, .03), (0, 0, .015)); k.solid((.34, .03, .22), (0, .147, .125), (-18, 0, 0))


def telephone(k):
    """Desk telephone with cord, .20 x .22."""
    k.prism([(-.11, 0), (.11, 0), (.11, .075), (.08, .08), (-.11, .03)], .19, (0, 0, 0), (0, 0, 90), "case", .005); a = 14.7; at = lambda x, v, h: (x, -.11 + v * math.cos(math.radians(a)) - h * .25, .03 + v * math.sin(math.radians(a)) + h * .97)
    if k.d == 0:
        for i in range(3):
            for j in range(4): k.box((.018, .014, .006), at(.005 + i * .025, .035 + j * .022, .003), (a, 0, 0), "key", .002)
    k.box((.09, .03, .003), at(.03, .145, .001), (a, 0, 0), "key", 0) if k.d < 2 else None
    x = -.058; k.tube([(x, -.085, .075), (x, -.05, .092), (x, .05, .118), (x, .09, .118)], .014, "case", flat=1.2)
    for y, z in ((-.088, .062), (.086, .103)): k.lathe([(.024, 0), (.027, .014), (.018, .03)], (x, y, z - .012), "case", (14, 8, 5)[k.d], (12, 0, 0))
    if k.d == 0: k.tube([(x - .035 + .008 * math.cos(i * 1.3), -.10 - .02 * math.sin(i / 36 * math.pi) + i * .005, .012 + .008 * math.sin(i * 1.3)) for i in range(36)], .0025, "case", sides=4)
    k.solid((.19, .22, .09), (0, 0, .045))


def lamp_arm(k):
    """Jointed desk lamp, .48 high. No light of its own."""
    k.lathe([(.085, 0), (.09, .006), (.085, .02), (.02, .026)], (0, .08, 0), "paint", (24, 12, 7)[k.d]);
    for s in (-1, 1): rod(k, (s * .012, .08, .03), (s * .012, .17, .24), .004, "steel", 1, 6); rod(k, (s * .012, .17, .24), (s * .012, .02, .43), .004, "steel", 1, 6)
    disc(k, 0, .17, .24, .014, .034, "paint", "x", 10, 1); disc(k, 0, .08, .034, .014, .034, "paint", "x", 10, 1); rod(k, (0, .08, .03), (0, .17, .24), .008, "steel") if k.d == 2 else None; rod(k, (0, .17, .24), (0, .02, .43), .008, "steel") if k.d == 2 else None
    k.lathe([(.075, 0), (.070, .03), (.045, .085), (.022, .10), (.020, .125), (0, .127)], (0, -.055, .335), "paint", (24, 12, 7)[k.d], (-28, 0, 0)); k.lathe([(0, .012), (.03, .02), (.034, .045), (.018, .08)], (0, -.055, .335), "bulb", 12, (-28, 0, 0)) if k.d == 0 else None
    disc(k, 0, .015, .435, .012, .03, "paint", "x", 10, 1); k.solid((.18, .18, .03), (0, .08, .015)); k.solid((.06, .2, .4), (0, .05, .23))


def lamp_bank(k):
    """Library lamp with a long shade on a brass stem, .36 high. No light of its own."""
    k.lathe([(.085, 0), (.085, .012), (.06, .022), (.018, .032), (.010, .05), (.010, .25), (.014, .26), (0, .268)], (0, .03, 0), "brass", (24, 12, 7)[k.d], squash=(1.25, .85)); k.tube([(0, .03, .25), (0, .02, .30), (0, .0, .325)], .006, "brass")
    k.sheet(lambda u, v: ((u - .5) * .26, -.01 + .075 * math.cos(math.pi * (.08 + v * .84)) * -1, .265 + .07 * math.sin(math.pi * (.08 + v * .84))), 2, 12, "shade", .004)
    for s in (-1, 1): k.prism([(.075 * math.cos(math.pi * (.08 + .84 * i / 8)), .07 * math.sin(math.pi * (.08 + .84 * i / 8))) for i in range(9)], .004, (s * .13, -.01, .265), (0, 0, 90), "shade", 0)
    rod(k, (-.10, -.01, .285), (.10, -.01, .285), .011, "bulb", 1); k.lathe([(.006, 0), (.006, .008), (0, .009)], (0, -.01, .333), "brass", 8) if k.d == 0 else None; k.solid((.22, .16, .34), (0, .01, .17))


# ---------------------------------------------------------------- boards
def whiteboard_wall(k, written=True):
    """Wall whiteboard 1.8 x 1.2 with tray, lower edge .85 above the floor, back on y 0."""
    B(k, -.88, .88, -.018, 0, .87, 2.03, "board", 0)
    for z in (.85, 2.02): B(k, -.90, .90, -.026, 0, z, z + .03, "frame", .004)
    for s in (-1, 1): B(k, *sorted((s * .90, s * .87)), -.026, 0, .85, 2.05, "frame", .004)
    B(k, -.45, .45, -.085, -.02, .845, .855, "frame", .003); B(k, -.45, .45, -.088, -.082, .845, .868, "frame", .002, 1)
    for x, m in ((-.30, "pen"), (-.14, "ink"), (.02, "pen")): rod(k, (x, -.055, .863), (x + .12, -.052, .863), .008, m, 0, 8)
    B(k, .22, .36, -.075, -.03, .855, .885, "ink", .006, 1)
    if written: marks(k, -.019, 0, 1.45, 1.5, .9)


def marks(k, y, cx, cz, w, h):
    """Handwriting as thin strokes: headings, lines of notes and one box drawing."""
    if k.d > 0: return
    r = random.Random(9); z = cz + h * .42
    for i in range(8):
        x = cx - w * .46; end = cx - w * .46 + w * r.uniform(.25, .48)
        while x < end: q = r.uniform(.02, .07); B(k, x, x + q, y - .0012, y, z + r.uniform(-.003, .003), z + .006, "ink" if i else "pen", 0); x += q + .014
        z -= h * .115
    for a, b, c, d in ((.10, .22, .25, .37), (.31, .43, .25, .37), (.20, .34, -.05, .07), (.10, .24, -.34, -.22)):
        for x0, x1, z0, z1 in ((a, b, c, c + .006 / h), (a, b, d, d + .006 / h), (a, a + .006 / w, c, d), (b, b + .006 / w, c, d)): B(k, cx + x0 * w, cx + x1 * w, y - .0012, y, cz + z0 * h, cz + z1 * h, "pen", 0)


def whiteboard_stand(k):
    """Whiteboard on a rolling frame, 1.3 x .55 x 1.85."""
    for s in (-1, 1):
        x = s * .62; B(k, x - .015, x + .015, -.015, .015, .10, 1.85, "frame", .003); B(k, x - .02, x + .02, -.27, .27, .085, .115, "frame", .004)
        for y in (-.25, .25): caster(k, x, y, .085, "frame", "ink")
        disc(k, s * .64, 0, 1.40, .022, .02, "ink", "x", 10, 0)
    B(k, -.60, .60, -.02, .02, .20, .23, "frame", .003); B(k, -.60, .60, -.012, .012, .95, 1.83, "board", .002)
    for z in (.94, 1.82): B(k, -.605, .605, -.017, .017, z, z + .022, "frame", .003)
    B(k, -.35, .35, -.075, -.015, .925, .935, "frame", .002); rod(k, (-.2, -.05, .943), (-.08, -.05, .943), .008, "pen", 0); rod(k, (0, -.05, .943), (.12, -.05, .943), .008, "ink", 0); marks(k, -.012, 0, 1.40, 1.1, .7)
    k.solid((1.28, .05, 1.0), (0, 0, 1.38)); k.solid((1.28, .5, .1), (0, 0, .1))


# ---------------------------------------------------------------- hospital
def rails(k, x, y0, y1, z0, z1, m):
    """Let-down side rail: rounded hoop with two bars."""
    k.tube(fil(k, [(x, y0, z0), (x, y0, z1), (x, y1, z1), (x, y1, z0)], .06), .011, m)
    for z in (.33, .66): rod(k, (x, y0, z0 + (z1 - z0) * z), (x, y1, z0 + (z1 - z0) * z), .007, m, 1, 6)


def bed_hospital(k):
    """Adjustable ward bed with raised back, rails and blanket: 1.0 x 2.15 x 1.05. The foot is the front, the head at +y."""
    F = "frame"; B(k, -.40, .40, -.95, .95, .27, .32, F, .005)
    for x in (-.36, .36):
        for y in (-.90, .90): B(k, x - .02, x + .02, y - .02, y + .02, .12, .28, F, .003, 1); caster(k, x, y, .125, F, F, 2)
    for y in (-.55, .45): k.prism([(-.18, .32), (.18, .32), (.05, .50), (-.05, .50)], .5, (0, y, 0), (0, 0, 90), F, .004)
    B(k, -.45, .45, -1.02, .22, .50, .54, F, .006); k.box((.90, .80, .03), (0, .60, .655), (24, 0, 0), F, .004); rod(k, (0, .80, .34), (0, .70, .68), .018, F, 1)
    for y, h in ((-1.055, .88), (1.055, 1.05)):
        k.prism([(-.46, .36), (.46, .36), (.46, h - .08), (.40, h), (-.40, h), (-.46, h - .08)], .035, (0, y, 0), (0, 0, 0), "panel", .008); B(k, -.12, .12, y - .022, y + .022, h - .10, h - .06, F, .004, 0)
        for s in (-1, 1): B(k, s * .30 - .02, s * .30 + .02, *sorted((y, y * .88)), .40, .44, F, 0, 1)
    pad(k, (.88, 1.26, .15), (0, -.39, .615), (0, 0, 0), "sheet") if k.d < 2 else B(k, -.44, .44, -1.02, .24, .54, .69, "sheet", 0); pad(k, (.88, .84, .15), (0, .59, .755), (24, 0, 0), "sheet"); k.cushion((.58, .36, .13), (0, .73, .92), (26, 0, 0), "sheet", .4)
    def bl(u, v):
        x = (u - .5) * 2; y = -1.03 + v * 1.12; a = abs(x); out = .455; return (max(-1, min(1, x * 1.28)) * out + (math.sin(v * 17) * .008 if a > .8 else 0), y, .712 - max(0, a - .78) / .22 * .20 + .006 * math.sin(v * 23 + x * 4) + .015 * math.exp(-((x * 2.2) ** 2)) * math.sin(v * 3))
    k.sheet(bl, 18, 14, "cover", .018, .5); k.sheet(lambda u, v: (lambda p: (p[0] * 1.012, .05 + v * .11, p[2] + .012))(bl(u, 1)), 18, 2, "sheet", .014, .5)
    for s in (-1, 1): rails(k, s * .495, -.45, .28, .52, .84, F)
    k.solid((.98, 2.15, .72), (0, 0, .36)); k.solid((.9, .5, .3), (0, .8, .84)); k.solid((.92, .05, .5), (0, -1.055, .63))


def bed_gurney(k):
    """Ambulance and corridor stretcher on tall wheels: .72 x 2.0 x .95. The foot is the front."""
    F = "frame"
    for x in (-.27, .27): k.tube([(x, -.92, .70), (x, .92, .70)], .016, F); k.tube([(x, -.72, .17), (x, .72, .17)], .014, F)
    for s in (-1, 1):
        for x in (-.25, .25): rod(k, (x, s * .70, .17), (x, -s * .48, .69), .012, F)
        for x in (-.27, .27): disc(k, x, s * .72, .085, .085, .03, "tyre", "x", 18); B(k, x - .022, x + .022, s * .72 - .02, s * .72 + .02, .10, .19, F, .003, 1)
        rod(k, (-.27, s * .72, .17), (.27, s * .72, .17), .012, F); k.tube(fil(k, [(-.24, s * .90, .70), (-.24, s * 1.0, .72), (.24, s * 1.0, .72), (.24, s * .90, .70)], .05), .012, F)
    B(k, -.29, .29, -.92, .30, .705, .725, F, .003); pad(k, (.58, 1.22, .10), (0, -.31, .765), (0, 0, 0), "pad"); k.box((.58, .62, .02), (0, .58, .835), (22, 0, 0), F, .003); pad(k, (.58, .64, .10), (0, .575, .885), (22, 0, 0), "pad"); soft(k, (.44, .26, .09), (0, .72, 1.0), (22, 0, 0), "sheet", .4)
    for y in (-.62, -.05): k.sheet(lambda u, v: ((u - .5) * .62, y + (v - .5) * .05, .826 - .10 * max(0, abs(2 * u - 1) - .88) / .12), 14, 1, "tyre", .004); B(k, -.03, .03, y - .03, y + .03, .826, .84, F, .003, 0)
    for s in (-1, 1): rails(k, s * .315, -.40, .22, .70, .93, F)
    k.solid((.66, 1.95, .82), (0, 0, .41)); k.solid((.58, .5, .2), (0, .68, .88))


def couch_exam(k):
    """Examination couch with paper roll and step: .66 x 1.9 x .95. The foot is the front."""
    B(k, -.30, .30, -.85, .85, .12, .60, "body", .006); B(k, -.27, .27, -.80, .80, 0, .12, "dark", 0); B(k, -.33, .33, -.95, .95, .60, .64, "body", .006)
    for i in range(2):
        for s in (-1, 1): y0 = -.80 + i * .81; B(k, *sorted((s * .30, s * .314)), y0, y0 + .79, .14, .58, "body", .004); B(k, *sorted((s * .314, s * .328)), y0 + .34, y0 + .45, .50, .515, "dark", .003, 1)
    pad(k, (.66, 1.30, .11), (0, -.30, .69), (0, 0, 0), "pad"); pad(k, (.66, .66, .11), (0, .63, .795), (20, 0, 0), "pad"); k.box((.60, .60, .02), (0, .64, .735), (20, 0, 0), "body", 0)
    k.sheet(lambda u, v: ((u - .5) * .46, -.955 + v * 1.30, .752 + (.004 * math.sin(u * 9 + v * 14)) - .10 * max(0, .04 - v) / .04), 4, 14, "paper", .002); k.sheet(lambda u, v: ((u - .5) * .46, .325 + v * .60, .765 + v * .21 + .012 * math.sin(math.pi * v)), 4, 6, "paper", .002)
    disc(k, 0, .985, .87, .045, .48, "paper", "x", 14, 1);
    k.solid((.66, 1.9, .74), (0, 0, .37)); k.solid((.64, .6, .2), (0, .65, .82))


def drip_stand(k):
    """Drip stand with two bags on five wheels, .5 x .5 x 1.95."""
    star(k, "steel", .25, .10); cyl(k, 0, 0, .08, 1.10, .014, "steel", 10); cyl(k, 0, 0, 1.08, 1.90, .009, "steel", 8); cyl(k, 0, 0, 1.06, 1.12, .022, "tyre", 10, 1)
    for s in (-1, 1): k.tube(fil(k, [(0, 0, 1.88), (s * .12, 0, 1.88), (s * .13, 0, 1.92)], .02), .005, "steel", sides=(6, 4, 3)[k.d]); soft(k, (.10, .17, .045), (s * .105, 0, 1.76), (90, 0, 0), "bag", .4) if s < 0 or k.d < 2 else None; cyl(k, s * .105, 0, 1.60, 1.675, .009, "bag", 8, 0); rod(k, (s * .105, 0, 1.845), (s * .12, 0, 1.885), .003, "steel", 0, 4)
    k.tube([(-.105, 0, 1.60), (-.10, -.03, 1.35), (-.03, -.05, 1.15), (.02, -.04, 1.05)], .003, "bag", sides=4) if k.d == 0 else None; B(k, -.05, .05, -.09, -.02, 1.0, 1.18, "bag", .008, 1); B(k, -.035, .035, -.094, -.089, 1.10, 1.16, "tyre", 0, 0)
    k.solid((.3, .3, .12), (0, 0, .06)); k.solid((.06, .06, 1.8), (0, 0, 1.0))


def trolley_ward(k):
    """Two-shelf dressing trolley with bowls and packs: .76 x .48 x .92."""
    for x in (-.36, .36):
        for y in (-.21, .21): cyl(k, x, y, .10, .90, .0125, "steel", 8); caster(k, x, y, .10, "steel", "dark")
    for z in (.26, .82):
        B(k, -.37, .37, -.22, .22, z, z + .010, "steel", 0)
        for y in (-.215, .215): B(k, -.37, .37, y - .004, y + .004, z, z + .045, "steel", 0)
        for x in (-.365, .365): B(k, x - .004, x + .004, -.21, .21, z, z + .045, "steel", 0)
    k.tube(fil(k, [(.36, -.21, .89), (.43, -.21, .92), (.43, .21, .92), (.36, .21, .89)], .04), .010, "steel")
    k.lathe([(.05, 0), (.085, .03), (.10, .07), (.095, .07), (.07, .02), (0, .012)], (.18, .02, .83), "steel", (18, 10, 6)[k.d]); B(k, -.31, -.06, -.13, .10, .832, .862, "pack", .004); B(k, -.27, -.12, -.10, .06, .862, .90, "cloth", .012); B(k, -.30, -.02, -.15, .14, .272, .42, "pack", .005); B(k, .05, .28, -.14, .12, .272, .36, "cloth", .015)
    for i in range(3): cyl(k, .02 + i * .055, .15, .83, .93, .02, "pack" if i % 2 else "dark", 8, 0)
    k.solid((.78, .46, .92), (0, 0, .46))


def trolley_drawers(k):
    """Emergency cart with five drawers, .66 x .52 x 1.02."""
    B(k, -.30, .30, -.23, .23, .14, .92, "body", .006); B(k, -.32, .32, -.25, .25, .92, .945, "top", .006); B(k, -.32, .32, -.25, .25, .11, .14, "top", .006)
    for x in (-.27, .27):
        for y in (-.20, .20): caster(k, x, y, .11, "top", "top")
    for z0, z1 in ((.15, .36), (.37, .52), (.53, .66), (.67, .79), (.80, .91)): drawer(k, -.285, .285, z0, z1, -.23, "front", "top", "none"); B(k, -.26, .26, -.266, -.247, z1 - .028, z1 - .012, "top", .003, 1); label(k, -.2, (z0 + z1) / 2 - .015, -.248, "body", .04, .015)
    k.tube(fil(k, [(-.30, .22, .945), (-.30, .22, 1.04), (.30, .22, 1.04), (.30, .22, .945)], .03), .009, "top"); k.tube(fil(k, [(.30, -.18, .80), (.375, -.18, .80), (.375, .18, .80), (.30, .18, .80)], .03), .011, "top")
    B(k, -.24, .04, -.12, .14, .945, 1.07, "front", .010); B(k, -.21, .01, -.124, -.118, .985, 1.05, "top", 0, 0); B(k, .10, .26, -.10, .12, .945, .99, "body", .004); k.solid((.66, .5, 1.0), (0, 0, .5))


def curtain(w, bunch=1.0):
    def f(k):
        n = max(6, round(w / .075)); N = n * (4, 2, 1)[k.d]; a = .035 * bunch
        def p(u, v): t = u * n; return ((u - .5) * (w - .04) + .012 * math.sin(t * 5.1), math.sin(t * math.pi) * a * (.65 + .5 * v) + .012 * math.sin(t * .9 + v * 2), 2.31 - v * 1.96 - .008 * abs(math.sin(t * math.pi)) * (1 - v))
        q = (1, 2, 4)[k.d]; k.sheet(p, N * q, 5 * q if k.d < 2 else 4, "cloth", .003, .6, None, 75)
        B(k, -w / 2, w / 2, -.014, .014, 2.325, 2.345, "rail", .002)
        for s in (-1, 1): rod(k, (s * (w / 2 - .03), 0, 2.34), (s * (w / 2 - .03), 0, 2.40), .008, "rail", 1)
        if k.d == 0:
            for i in range(n): x = (i + .5) / n; rod(k, (p(x, 0)[0], 0, 2.326), (p(x, 0)[0], p(x, 0)[1] * .6, 2.30), .003, "rail", 0, 4)
    return f


def wheelchair(k):
    """Folding wheelchair, .64 x 1.05 x .92."""
    F = "frame"
    for s in (-1, 1):
        x = s * .225; X = s * .285; n = (28, 16, 9)[k.d]; ring = lambda r, xx: [(xx, .12 + r * math.cos(2 * math.pi * i / n), .30 + r * math.sin(2 * math.pi * i / n)) for i in range(n)]
        k.tube(ring(.285, X), .015, "tyre", closed=True); k.tube(ring(.245, X + s * .03), .007, F, closed=True, sides=(6, 4, 3)[k.d]); disc(k, X, .12, .30, .035, .05, F, "x", 12)
        if k.d < 2: [rod(k, (X, .12, .30), (X, .12 + .275 * math.cos(t), .30 + .275 * math.sin(t)), .0035, F, 1, 4) for t in (2 * math.pi * i / (10 >> k.d) for i in range(10 >> k.d))]
        disc(k, x, -.27, .07, .07, .028, "tyre", "x", 14); rod(k, (x, -.27, .07), (x, -.25, .22), .010, F)
        k.tube(fil(k, [(x, .235, .20), (x, .235, .90), (x, .34, .92)], .05), .011, F); rod(k, (x, .30, .915), (x, .39, .925), .016, "tyre", 1); k.tube(fil(k, [(x, .235, .47), (x, -.27, .49), (x, -.33, .45), (x, -.42, .12)], .05), .011, F); rod(k, (x, .235, .20), (x, -.25, .20), .010, F)
        k.tube(fil(k, [(s * .245, .235, .68), (s * .245, -.10, .70), (s * .245, -.12, .48)], .04), .010, F); B(k, s * .245 - .025, s * .245 + .025, -.10, .18, .69, .715, "pad", .008); k.box((.17, .13, .012), (s * .115, -.45, .11), (-12, 0, 0), "tyre", .003); B(k, s * .24 - .002, s * .24 + .002, -.09, .20, .50, .67, "pad", 0, 1)
    rod(k, (-.225, .10, .20), (.225, .02, .47), .010, F, 1); rod(k, (.225, .10, .20), (-.225, .02, .47), .010, F, 1)
    k.sheet(lambda u, v: ((u - .5) * .45, .225 - v * .47, .49 - .03 * math.sin(math.pi * u)), 8, 4, "pad", .02); k.sheet(lambda u, v: ((u - .5) * .45, .235 + .04 * math.sin(math.pi * u), .50 + v * .39), 8, 4, "pad", .012)
    k.solid((.62, .60, .60), (0, .1, .30)); k.solid((.46, .4, .5), (0, -.25, .25)); k.solid((.48, .06, .42), (0, .25, .70))


# ---------------------------------------------------------------- police
def bunk(k, tiers):
    """Cell bunk of folded steel: .78 x 2.05, long side along y, bolted to the wall at +x. The foot is the front."""
    for i in range(tiers):
        z = .45 + i * 1.05; B(k, -.39, .39, -1.025, 1.025, z - .05, z, "steel", .006); B(k, -.39, -.375, -1.02, 1.02, z, z + .04, "steel", .003); B(k, .375, .39, -1.02, 1.02, z - .1, z + .10, "steel", .003, 1)
        pad(k, (.73, 1.98, .11), (0, 0, z + .05), (0, 0, 0), "pad"); pad(k, (.56, .34, .10), (0, .78, z + .125), (0, 0, 0), "pad")
        if i != 1: k.sheet(lambda u, v: (-.375 + .75 * u, -1.0 + v * .55, z + .118 + .006 * math.sin(v * 17 + u * 3)), 6, 6, "cover", .02)
        else: B(k, -.28, .28, -.98, -.62, z + .1, z + .19, "cover", .02)
    H = 1.5 if tiers == 2 else .4
    for y in (-.98, .98): B(k, -.385, -.335, y - .025, y + .025, 0, H + (.35 if tiers == 2 else 0), "steel", .004); B(k, .335, .385, y - .025, y + .025, 0, H, "steel", .004); B(k, -.41, -.31, y - .05, y + .05, 0, .008, "steel", 0, 0)
    if tiers == 2:
        rod(k, (-.36, -.98, 1.80), (-.36, .98, 1.80), .014, "steel")
        for z in (.72, .98, 1.24): rod(k, (-.36, -.98, z), (.36, -.98, z), .012, "steel")
    k.solid((.78, 2.05, .56), (0, 0, .28));
    if tiers == 2: k.solid((.78, 2.05, .22), (0, 0, 1.53))
def bunk_single(k): bunk(k, 1)
def bunk_double(k): bunk(k, 2)


# ---------------------------------------------------------------- workshops
def vice(k, x, y, z, m="vice"):
    B(k, x - .07, x + .07, y - .06, y + .08, z, z + .03, m, .004); B(k, x - .05, x + .05, y - .05, y + .07, z + .03, z + .09, m, .008); B(k, x - .065, x + .065, y - .06, y - .02, z + .08, z + .15, m, .006); B(k, x - .065, x + .065, y - .15, y - .11, z + .06, z + .15, m, .006); B(k, x - .035, x + .035, y - .14, y - .03, z + .05, z + .085, m, 0, 1)
    rod(k, (x, y - .22, z + .065), (x, y - .14, z + .065), .012, m); rod(k, (x - .09, y - .215, z + .055), (x + .09, y - .215, z + .075), .006, m, 1, 6)


def workbench_vice(k):
    """Heavy timber bench with a vice and a tool shelf, 2.0 x .75 x .90."""
    W = "wood"
    for i in range(4): B(k, -1.0, 1.0, -.375 + i * .1875, -.3765 + (i + 1) * .1875 - .002, .84, .90, W, .005)
    for x in (-.88, .88):
        for y in (-.30, .30): B(k, x - .045, x + .045, y - .045, y + .045, 0, .84, W, .005)
        B(k, x - .02, x + .02, -.255, .255, .18, .27, W, .004); B(k, x - .02, x + .02, -.255, .255, .74, .84, W, .004)
    for y in (-.31, .31): B(k, -.835, .835, y - .02, y + .02, .74, .84, W, .004)
    for i in range(4): B(k, -.90, .90, -.25 + i * .128, -.13 + i * .128, .27, .29, W, .004)
    B(k, -1.0, 1.0, .355, .38, .90, 1.02, W, .005); vice(k, -.72, -.24, .90);
    B(k, .30, .74, -.12, .12, .90, .915, "vice", 0); B(k, .30, .74, -.12, -.108, .90, .99, "vice", .002); B(k, .30, .74, .108, .12, .90, .99, "vice", .002); B(k, .30, .312, -.12, .12, .90, 1.03, "vice", .002); B(k, .728, .74, -.12, .12, .90, 1.03, "vice", .002); rod(k, (.306, 0, 1.02), (.734, 0, 1.02), .012, W, 1)
    rod(k, (-.32, -.05, .912), (-.03, -.12, .912), .011, W, 1); B(k, -.36, -.30, -.09, -.01, .90, .93, "vice", .005, 1, (0, 0, -13)); B(k, -.5, -.05, -.18, .15, .29, .52, "box", .006); B(k, .15, .55, -.16, .16, .29, .46, "vice", .006); k.solid((2.0, .75, .16), (0, 0, .82)); k.solid((1.85, .7, .3), (0, 0, .15))


def workbench_steel(k):
    """Steel bench with drawers, perforated tool board and hanging tools, 1.6 x .7 x 1.75."""
    B(k, -.80, .80, -.35, .35, .855, .90, "top", .006); B(k, -.78, -.28, -.32, .32, .08, .855, "body", .005)
    for z0, z1 in ((.09, .33), (.34, .52), (.53, .69), (.70, .845)): drawer(k, -.77, -.29, z0, z1, -.32, "body", "tool", "cup")
    for x in (.74,):
        for y in (-.31, .31): B(k, x - .025, x + .025, y - .025, y + .025, 0, .855, "body", .003)
    B(k, -.76, -.30, -.29, .29, 0, .08, "tool", 0); B(k, -.28, .74, -.30, .32, .25, .27, "body", .003); B(k, -.28, .74, .31, .325, .27, .855, "body", 0, 1); B(k, -.80, .80, .315, .335, .90, 1.75, "body", .003)
    for s in (-1, 1): B(k, s * .78 - .02, s * .78 + .02, .30, .35, .90, 1.75, "body", .003, 1)
    y = .312
    for i, h in enumerate((.26, .23, .20, .17, .14)): x = -.66 + i * .07; rod(k, (x, y - .008, 1.62 - h), (x, y - .008, 1.62), .007, "tool", 1, 6); B(k, x - .016, x + .016, y - .014, y, 1.60, 1.64, "tool", .002, 1); B(k, x - .013, x + .013, y - .013, y, 1.60 - h, 1.635 - h, "tool", .002, 0)
    for x in (-.18, -.05): rod(k, (x, y - .015, 1.28), (x, y - .015, 1.58), .012, "grip", 1); B(k, x - .06, x + .06, y - .035, y, 1.57, 1.61, "tool", .006, 1)
    for i in range(5): x = .12 + i * .055; rod(k, (x, y - .012, 1.50), (x, y - .012, 1.60), .012, "grip", 1); rod(k, (x, y - .012, 1.34), (x, y - .012, 1.50), .004, "tool", 0, 6)
    k.prism([(.45, 1.62), (.68, 1.60), (.70, 1.52), (.47, 1.44), (.45, 1.50)], .006, (0, y - .006, 0), (0, 0, 0), "tool", 0) if k.d < 2 else None; B(k, .44, .56, y - .02, y, 1.60, 1.70, "grip", .008, 1)
    vice(k, .56, -.22, .90, "tool"); B(k, -.70, -.40, .05, .25, .90, 1.02, "grip", .008); B(k, -.15, .25, -.22, .20, .27, .50, "grip", .006); k.solid((1.6, .7, .2), (0, 0, .80)); k.solid((.5, .64, .85), (-.53, 0, .43)); k.solid((1.0, .62, .27), (.25, 0, .135)); k.solid((1.6, .05, .85), (0, .325, 1.32))


def cabinet_tools(k):
    """Rolling tool chest with a lift-up box on top, .72 x .48 x 1.12."""
    B(k, -.34, .34, -.22, .22, .13, .78, "body", .006); B(k, -.35, .35, -.23, .23, .78, .80, "trim", .003); B(k, -.32, .32, -.20, .20, .80, 1.06, "body", .006); B(k, -.325, .325, -.205, .205, 1.06, 1.10, "body", .010)
    for x in (-.29, .29):
        for y in (-.17, .17): caster(k, x, y, .13, "trim", "tyre")
    for z0, z1 in ((.145, .36), (.37, .50), (.51, .60), (.61, .69), (.70, .77)): B(k, -.325, .325, -.236, -.22, z0, z1, "body", .003); B(k, -.30, .30, -.246, -.234, z1 - .022, z1 - .008, "trim", .003, 1)
    for z0, z1 in ((.81, .89), (.90, .97), (.98, 1.05)): B(k, -.305, .305, -.216, -.20, z0, z1, "body", .003); B(k, -.28, .28, -.226, -.214, z1 - .020, z1 - .007, "trim", .003, 1)
    k.tube(fil(k, [(.34, -.16, .68), (.40, -.16, .68), (.40, .16, .68), (.34, .16, .68)], .03), .010, "trim"); k.solid((.72, .46, .8), (0, 0, .4)); k.solid((.65, .42, .3), (0, 0, .95))


def drum(plastic):
    def f(k):
        if plastic: k.lathe([(.25, 0), (.275, .02), (.285, .10), (.285, .27), (.278, .30), (.285, .33), (.285, .60), (.278, .63), (.285, .66), (.285, .80), (.27, .87), (.245, .90), (.22, .90), (.215, .885), (0, .885)] if k.d < 2 else [(.27, 0), (.285, .45), (.25, .9), (0, .89)], (0, 0, 0), "drum", (32, 16, 9)[k.d])
        else:
            p = [(.27, .0), (.292, .004), (.292, .016), (.284, .022), (.284, .28), (.296, .292), (.296, .308), (.284, .32), (.284, .57), (.296, .582), (.296, .598), (.284, .61), (.284, .862), (.292, .868), (.292, .884), (.280, .884), (.278, .872), (0, .872)]
            k.lathe(p if k.d < 2 else [(.284, 0), (.29, .3), (.29, .6), (.284, .88), (0, .87)], (0, 0, 0), "drum", (32, 16, 9)[k.d])
        for x, y, r in ((.17, .06, .035), (-.17, -.04, .022)): cyl(k, x, y, .87, .905, r, "cap", 12, 1)
        k.solid((.50, .50, .89), (0, 0, .445)); k.solid((.50, .50, .89), (0, 0, .445), (0, 0, 45))
    return f


def pallet(k):
    """Timber pallet 1.2 x 1.0 x .144."""
    r = random.Random(2)
    for i in range(7): x = -.55 + i * .1833; B(k, x - .05, x + .05, -.5, .5, .122, .144, "wood", .003, 2, (0, 0, r.uniform(-.4, .4)))
    for y in (-.45, 0, .45):
        B(k, -.6, .6, y - .05, y + .05, .100, .122, "wood", .003); B(k, -.6, .6, y - .05, y + .05, 0, .022, "wood", .003)
        for x in (-.53, 0, .53): B(k, x - .06, x + .06, y - .05, y + .05, .022, .100, "wood", .003)
    if k.d == 0:
        for i in range(7):
            for y in (-.45, 0, .45): k.lathe([(.005, 0), (.004, .002)], (-.55 + i * .1833, y, .1435), "nail", 6)
    k.solid((1.2, 1.0, .144), (0, 0, .072))


def crate(k):
    """Closed timber packing crate with battens, .9 x .7 x .7."""
    w, d, h = .45, .35, .70; B(k, -w + .02, w - .02, -d + .02, d - .02, .07, h - .015, "wood", 0)
    for x in (-.36, 0, .36): B(k, x - .045, x + .045, -d, d, 0, .07, "wood", .004)
    for i in range(5): z = .075 + i * .122; [B(k, -w + .012, w - .012, *sorted((s * d, s * (d - .02))), z, z + .117, "wood", .003) for s in (-1, 1)]; [B(k, *sorted((s * w, s * (w - .02))), -d + .012, d - .012, z, z + .117, "wood", .003) for s in (-1, 1)]
    for s in (-1, 1):
        for x in (-.40, .40): B(k, x - .045, x + .045, *sorted((s * d, s * (d + .02))), .07, .69, "wood", .003)
        for z in (.115, .645): B(k, -.355, .355, *sorted((s * d, s * (d + .018))), z - .045, z + .045, "wood", .003, 1)
    for i in range(5): y = -.35 + i * .141; B(k, -w - .0, w + .0, y, y + .136, .685, .70, "wood", .003)
    if k.d == 0:
        for s in (-1, 1):
            for x in (-.40, .40):
                for z in (.12, .38, .64): k.lathe([(.005, 0), (.004, .002)], (x, s * (d + .02), z), "nail", 6, (90 * s * -1 + 0, 0, 0) if s > 0 else (90, 0, 0))
    k.solid((.9, .74, .70), (0, 0, .35))


def crate_slat(k):
    """Open slatted crate with straw and parts showing, .6 x .45 x .4."""
    for x in (-.28, .28):
        for y in (-.205, .205): B(k, x - .018, x + .018, y - .018, y + .018, 0, .40, "wood", .003)
    for z in (.03, .155, .28):
        for s in (-1, 1): B(k, -.30, .30, *sorted((s * .225, s * .239)), z, z + .09, "wood", .003); B(k, *sorted((s * .298, s * .312)), -.225, .225, z, z + .09, "wood", .003)
    B(k, -.28, .28, -.21, .21, .02, .035, "wood", 0); k.sheet(lambda u, v: ((u - .5) * .56, (v - .5) * .42, .27 + .03 * math.sin(u * 11) * math.cos(v * 9)), 8, 6, "fill", .02)
    for x, y, r in ((-.15, 0, .07), (.10, .06, .055), (.13, -.10, .05)): disc(k, x, y, .30, r, .10, "nail", "y", 14, 1)
    k.solid((.62, .48, .40), (0, 0, .20))


def sack_truck(k):
    """Two-wheeled sack truck standing upright, .50 x .42 x 1.2."""
    for s in (-1, 1): k.tube(fil(k, [(s * .17, .04, .03), (s * .17, .04, 1.02), (s * .17, .16, 1.17), (s * .17, .24, 1.18)], .09), .014, "frame"); rod(k, (s * .17, .155, 1.165), (s * .17, .26, 1.18), .018, "tyre", 1); disc(k, s * .225, .15, .13, .13, .055, "tyre", "x", 22); disc(k, s * .225, .15, .13, .065, .06, "frame", "x", 14, 1); rod(k, (s * .17, .04, .42), (s * .17, .15, .13), .010, "frame"); rod(k, (s * .17, .04, .08), (s * .17, .15, .13), .010, "frame", 1)
    rod(k, (-.25, .15, .13), (.25, .15, .13), .010, "frame"); B(k, -.21, .21, -.20, .05, 0, .010, "frame", .003); B(k, -.20, .20, .022, .036, .0, .10, "frame", .002, 1)
    for z in (.22, .44, .66, .88): k.sheet(lambda u, v: ((u - .5) * .34, .03 + .025 * math.sin(math.pi * u), z + v * .035), 6, 1, "frame", .006)
    k.solid((.5, .30, .3), (0, .08, .15)); k.solid((.38, .06, 1.1), (0, .05, .6))


def trolley_platform(k):
    """Platform trolley with one push handle, .7 x 1.15 x .95. The handle is at the back."""
    B(k, -.33, .33, -.55, .55, .175, .20, "deck", .006); B(k, -.35, .35, -.57, .57, .155, .178, "frame", .006)
    for x in (-.27, .27):
        for y in (-.44, .44): caster(k, x, y, .16, "frame", "tyre", 2)
    k.tube(fil(k, [(-.29, .53, .18), (-.29, .58, .93), (.29, .58, .93), (.29, .53, .18)], .08), .016, "frame"); rod(k, (-.29, .555, .55), (.29, .555, .55), .012, "frame"); k.solid((.7, 1.14, .20), (0, 0, .10)); k.solid((.62, .05, .8), (0, .56, .55))


def cable_drum(k):
    """Timber cable drum lying ready to roll, 1.0 across, .62 wide, axis along x."""
    n = (32, 16, 10)[k.d]
    for s in (-1, 1):
        k.lathe([(.045, -.022), (.50, -.022), (.50, .022), (.045, .022), (.045, -.022)], (s * .29, 0, .50), "wood", n, (0, 90, 0))
        for a in (0, 60, 120): t = math.radians(a); k.box((.018, .92, .09), (s * .318, 0, .50), (a, 0, 0), "wood", .003) if k.d < 2 else None
        k.lathe([(.07, -.004), (.07, .004)], (s * .330, 0, .50), "steel", 14, (0, 90, 0)) if k.d < 2 else None
    k.lathe([(.36, -.268), (.36, .268)], (0, 0, .50), "cable", n, (0, 90, 0))
    if k.d == 0:
        for i in range(13): x = -.246 + i * .041; k.tube([(x, .358 * math.cos(2 * math.pi * j / 24), .50 + .358 * math.sin(2 * math.pi * j / 24)) for j in range(24)], .0205, "cable", closed=True, sides=4)
    k.solid((.66, .72, 1.0), (0, 0, .5)); k.solid((.66, 1.0, .72), (0, 0, .5))


# ---------------------------------------------------------------- bars and restaurants
def stool_padded(k):
    """Bar stool: round pad on a column with foot ring, .77 high."""
    k.lathe([(.20, 0), (.205, .008), (.19, .018), (.05, .035), (.028, .06), (.026, .66)], (0, 0, 0), "steel", (28, 14, 8)[k.d]); n = (24, 12, 7)[k.d]; k.tube([(.16 * math.cos(2 * math.pi * i / n), .16 * math.sin(2 * math.pi * i / n), .27) for i in range(n)], .010, "steel", closed=True)
    for a in (0, 120, 240): t = math.radians(a); rod(k, (0, 0, .27), (.16 * math.cos(t), .16 * math.sin(t), .27), .007, "steel", 1, 6)
    k.lathe([(.14, .655), (.178, .665), (.182, .685)], (0, 0, 0), "steel", (28, 14, 8)[k.d]); k.lathe([(.180, .684), (.192, .70), (.194, .73), (.178, .758), (.12, .772), (0, .775)], (0, 0, 0), "pad", (28, 14, 8)[k.d]); k.solid((.36, .36, .77), (0, 0, .385))


def stool_timber(k):
    """Bar stool of turned timber with four splayed legs, .75 high."""
    W = "wood"; k.lathe([(.14, .705), (.165, .712), (.175, .73), (.168, .746), (.14, .75), (.06, .742), (0, .740)], (0, 0, 0), W, (28, 14, 8)[k.d])
    leg = lambda a, z: ((.115 + .085 * (1 - z / .71)) * math.cos(a), (.115 + .085 * (1 - z / .71)) * math.sin(a), z)
    for i in range(4): a = math.pi / 4 + i * math.pi / 2; k.tube([leg(a, 0), leg(a, .18), leg(a, .24), leg(a, .5), leg(a, .715)], [.013, .018, .015, .019, .014], W); b = a + math.pi / 2; z = .22 if i % 2 else .30; rod(k, leg(a, z), leg(b, z), .010, W); rod(k, leg(a, .48), leg(b, .48), .008, W, 1)
    k.solid((.36, .36, .75), (0, 0, .375))


def stool_tube(k):
    """Industrial stool of pressed steel with a low back, .76 seat, .98 high."""
    F = "frame"
    for sx in (-1, 1):
        for sy in (-1, 1): k.tube([(sx * .135, sy * .135, .74), (sx * .195, sy * .195, 0)], [.017, .013], F, flat=1.3); B(k, sx * .195 - .017, sx * .195 + .017, sy * .195 - .017, sy * .195 + .017, 0, .018, "foot", .004, 1)
    for z in (.24, .50): q = .135 + .06 * (1 - z / .74); [rod(k, (-q, s * q, z), (q, s * q, z), .009, F, 2 if z < .3 else 1) for s in (-1, 1)]; [rod(k, (s * q, -q, z + .03), (s * q, q, z + .03), .009, F, 1) for s in (-1, 1)]
    k.sheet(lambda u, v: ((u - .5) * .33, (v - .5) * .33, .765 - .012 * math.sin(math.pi * u) * math.sin(math.pi * v)), 8, 8, "seat", .022); B(k, -.16, .16, -.16, .16, .73, .753, F, .008)
    k.tube(fil(k, [(-.15, .15, .74), (-.155, .185, .955), (.155, .185, .955), (.15, .15, .74)], .05), .011, F); k.sheet(lambda u, v: ((u - .5) * .29, .172 + .01 * math.sin(math.pi * u), .86 + v * .075), 6, 2, "seat", .014); k.solid((.38, .38, .77), (0, 0, .385)); k.solid((.32, .04, .22), (0, .17, .87))


def table_pedestal(k):
    """Square restaurant table on a cast cross foot, .75 x .75 x .75."""
    B(k, -.375, .375, -.375, .375, .722, .75, "top", .006); B(k, -.378, .378, -.378, .378, .727, .744, "edge", .003, 1); B(k, -.16, .16, -.16, .16, .708, .722, "base", 0); cyl(k, 0, 0, .05, .71, .035, "base", 16)
    for a in (45, 135): k.prism([(-.30, .012), (.30, .012), (.29, .04), (.05, .085), (-.05, .085), (-.29, .04)], .055, (0, 0, 0), (0, 0, a), "base", .008)
    for i in range(4): a = math.pi / 4 + i * math.pi / 2; cyl(k, .285 * math.cos(a), .285 * math.sin(a), 0, .014, .02, "base", 10, 1)
    k.solid((.75, .75, .05), (0, 0, .725)); k.solid((.12, .12, .72), (0, 0, .36)); k.solid((.46, .46, .06), (0, 0, .03))


def table_round_cafe(k):
    """Round restaurant table with cloth to half height, .9 across, .76 high."""
    n = (40, 20, 10)[k.d]; k.lathe([(.44, .73), (.45, .735), (.45, .752), (.44, .757), (0, .757)], (0, 0, 0), "cloth", n)
    def s(u, v): a = 2 * math.pi * u; q = 4 * a; w = v * (.055 * math.sin(q * 2) + .012 * math.sin(q * 3)); r = .452 + w + .02 * v; return (r * math.cos(a), r * math.sin(a), .752 - v * (.24 + .05 * math.cos(4 * a)))
    k.sheet(s, 48, 5, "cloth", .003, .5, None, 80); k.lathe([(.25, 0), (.25, .02), (.09, .045), (.045, .08), (.04, .30), (.055, .36), (.04, .42), (.04, .70), (.18, .73)], (0, 0, 0), "base", (24, 12, 8)[k.d]); k.solid((.66, .66, .06), (0, 0, .73)); k.solid((.9, .36, .06), (0, 0, .73)); k.solid((.36, .9, .06), (0, 0, .73)); k.solid((.3, .3, .7), (0, 0, .35))


def table_long(k):
    """Long restaurant or canteen table: planks on two A-trestles, 1.6 x .8 x .75."""
    for i in range(5): B(k, -.80, .80, -.40 + i * .16, -.402 + (i + 1) * .16, .715, .75, "wood", .005)
    for s in (-1, 1):
        x = s * .58; B(k, x - .035, x + .035, -.36, .36, .675, .715, "base", .004)
        for q in (-1, 1): k.prism([(q * .30 - .03, 0), (q * .30 + .03, 0), (q * .12 + .03, .68), (q * .12 - .03, .68)], .05, (x, 0, 0), (0, 0, 90), "base", .005)
        B(k, x - .02, x + .02, -.24, .24, .20, .255, "base", .004)
    B(k, -.58, .58, -.02, .02, .205, .25, "base", .004); k.solid((1.6, .8, .07), (0, 0, .715)); k.solid((.08, .66, .7), (.58, 0, .35)); k.solid((.08, .66, .7), (-.58, 0, .35))


def booth(k):
    """Restaurant booth seat for two with channelled back, 1.2 x .66 x 1.15; faces the table at -y."""
    B(k, -.57, .57, -.26, .27, 0, .12, "plinth", 0); B(k, -.60, .60, -.32, .31, .12, .32, "side", .008); B(k, -.60, .60, .23, .32, .12, 1.12, "side", .008); B(k, -.61, .61, .215, .33, 1.12, 1.15, "trim", .006)
    for s in (-1, 1): pad(k, (.60, .56, .17), (s * .30, -.05, .395), (0, 0, 0), "pad")
    for i in range(8): x = -.525 + i * .15; (pad(k, (.152, .62, .11), (x, .195, .79), (84, 0, 0), "pad") if k.d < 2 else B(k, x - .075, x + .075, .16, .24, .48, 1.10, "pad", 0) if i % 2 == 0 else B(k, x - .075, x + .075, .16, .24, .48, 1.10, "pad", 0))
    k.solid((1.2, .64, .47), (0, 0, .235)); k.solid((1.2, .16, 1.15), (0, .24, .575))


# ---------------------------------------------------------------- courts and halls
def bench_court(k):
    """Panelled public bench for courts and chambers, 1.5 x .56 x 1.0."""
    W = "wood"; B(k, -.75, .75, -.26, .20, .42, .455, W, .008); k.box((1.5, .03, .56), (0, .215, .70), (-7, 0, 0), W, .005); B(k, -.76, .76, .205, .29, .97, 1.005, W, .010); B(k, -.72, .72, .14, .165, .06, .42, W, .003); B(k, -.72, .72, -.20, -.18, .33, .42, W, .003, 1)
    for i in range(3): x = -.485 + i * .485; k.box((.42, .012, .36), (x, .194, .71), (-7, 0, 0), W, .008) if k.d < 2 else None; k.box((.42, .012, .36), (x, .236, .71), (-7, 0, 0), W, .008) if k.d == 0 else None
    for s in (-1, 1): k.prism([(-.24, 0), (.24, 0), (.275, .5), (.31, 1.0), (.22, 1.0), (.10, .69), (-.20, .67), (-.275, .64), (-.275, .60), (-.235, .55)], .045, (s * .735, 0, 0), (0, 0, 90), W, .008); k.prism([(-.15, .12), (.15, .12), (.15, .54), (-.15, .54)], .012, (s * .762, 0, 0), (0, 0, 90), W, .005, "y") if k.d == 0 else None
    k.solid((1.5, .5, .46), (0, 0, .23)); k.solid((1.5, .09, .58), (0, .23, .72))


def lectern(k):
    """Timber lectern with sloped top, .62 x .52 x 1.18. The speaker stands behind it (+y), the audience is at the front."""
    W = "wood"; B(k, -.30, .30, -.22, .22, 0, .07, W, .008); B(k, -.24, .24, -.18, -.155, .07, 1.02, W, .004)
    for s in (-1, 1): B(k, *sorted((s * .24, s * .215)), -.18, .16, .07, 1.0, W, .004)
    for z in (.40, .72): B(k, -.215, .215, -.155, .15, z, z + .02, W, .002, 1)
    for a, b in ((.13, .52), (.57, .94)): B(k, -.18, .18, -.192, -.179, a, b, W, .010, 1)
    k.box((.62, .50, .03), (0, -.01, 1.08), (-16, 0, 0), W, .008); k.box((.60, .02, .035), (0, .225, 1.035), (-16, 0, 0), W, .005); k.box((.42, .30, .012), (0, .0, 1.10), (-16, 0, 0), "paper", .002); k.box((.52, .4, .05), (0, -.01, 1.045), (-16, 0, 0), W, 0) if k.d < 2 else None
    k.tube(fil(k, [(.20, -.18, 1.12), (.20, -.16, 1.24), (.17, .02, 1.33)], .06), .005, "mic", sides=6) if k.d < 2 else None; rod(k, (.17, .02, 1.33), (.165, .06, 1.35), .013, "mic", 1); k.solid((.6, .46, 1.1), (0, 0, .55))


def lectern_steel(k):
    """Light lectern on a column, .55 x .45 x 1.15. The speaker stands behind it (+y)."""
    k.lathe([(.22, 0), (.225, .008), (.21, .018), (.035, .03), (.03, 1.0)], (0, 0, 0), "mic", (28, 14, 8)[k.d]); k.box((.55, .42, .018), (0, 0, 1.06), (-18, 0, 0), "top", .005); k.box((.53, .015, .035), (0, .195, 1.02), (-18, 0, 0), "mic", .003); k.box((.30, .22, .008), (0, .01, 1.072), (-18, 0, 0), "paper", 0); B(k, -.09, .09, -.07, .07, 1.0, 1.035, "mic", .004, 1); B(k, -.23, .23, -.045, -.033, .52, .98, "top", .005); k.solid((.42, .4, 1.08), (0, 0, .54))


def flag_stand(k):
    """Furled flag on an indoor stand, 2.45 high."""
    k.lathe([(.18, 0), (.185, .012), (.16, .035), (.06, .055), (.028, .09), (.024, .16), (.016, .17), (.014, 2.30), (.026, 2.31), (.012, 2.33), (.03, 2.37), (.018, 2.42), (0, 2.46)], (0, 0, 0), "brass", (24, 12, 7)[k.d])
    def f(o, lo):
        def g(u, v): a = 2 * math.pi * u + o; r = (.028 + .10 * v ** .8) * (1 + .34 * math.sin(a * 5 + v * 1.2)); return (r * math.cos(a) * 1.15 + .035 * v, r * math.sin(a) * .8 - .02 * v, 2.24 - v * (lo + .16 * math.sin(a + 1)))
        return g
    k.sheet(f(0, 1.25), 40, 10, "a", .003, .5, None, 80); k.sheet(lambda u, v: (lambda p: (p[0] * 1.03 + (.004 if p[0] > 0 else -.004), p[1] * 1.03, p[2]))(f(0, 1.25)(.55 + u * .28, .12 + .88 * v)), 12, 8, "b", .003, .5, None, 80)
    k.tube([(.03, -.03, 2.22), (.07, -.06, 1.9), (.06, -.10, 1.62)], .005, "brass", sides=5) if k.d == 0 else None; k.lathe([(.004, .09), (.016, .07), (.02, 0)], (.06, -.10, 1.54), "brass", 8) if k.d == 0 else None; k.solid((.34, .34, .06), (0, 0, .03)); k.solid((.12, .12, 2.3), (0, 0, 1.15))


# ---------------------------------------------------------------- safety and street
def bottle(k, y, z, r=.085, h=.46):
    k.lathe([(r * .9, z), (r, z + .015), (r, z + h - .07), (r * .8, z + h - .025), (r * .35, z + h), (r * .35, z + h + .03)], (0, y, 0), "red", (24, 12, 7)[k.d]); B(k, -.018, .018, y - .03, y + .03, z + h + .03, z + h + .06, "black", .003, 1); k.box((.022, .15, .010), (0, y - .035, z + h + .085), (-10, 0, 0), "black", .003); k.box((.022, .12, .010), (0, y - .03, z + h + .055), (6, 0, 0), "black", .003) if k.d < 2 else None
    k.tube([(.02, y, z + h + .045), (.08, y - .01, z + h + .02), (r + .025, y - .01, z + h - .10), (r + .018, y, z + .12)], .010, "black", sides=(7, 5, 3)[k.d]); k.lathe([(.012, 0), (.02, -.10)][::-1], (r + .018, y, z + .13), "black", 10) if k.d < 2 else None
    k.sheet(lambda u, v: ((r + .0012) * math.sin((u - .5) * 1.9), y - (r + .0012) * math.cos((u - .5) * 1.9), z + .15 + v * .16), 8, 1, "tag", .001) if k.d < 2 else None


def extinguisher_wall(k):
    """Fire extinguisher on a wall plate with its sign, foot of the bottle .75 above the floor, back on y 0."""
    B(k, -.06, .06, -.012, 0, .85, 1.18, "black", .002); bottle(k, -.105, .75); k.tube([(-.05, -.01, 1.05), (-.088, -.06, 1.05), (-.088, -.12, 1.05)], .006, "black", sides=5) if k.d == 0 else None; B(k, -.10, .10, -.006, 0, 1.45, 1.65, "red", .002); B(k, -.03, .03, -.0072, -.0055, 1.48, 1.60, "tag", 0, 1); B(k, .035, .06, -.0072, -.0055, 1.52, 1.62, "tag", 0, 0); k.solid((.22, .2, .6), (0, -.1, 1.03))


def extinguisher_stand(k):
    """Pair of extinguishers on a floor stand with sign, .5 x .32 x 1.15."""
    B(k, -.25, .25, -.15, .15, 0, .03, "red", .008); rod(k, (0, .12, .03), (0, .12, .95), .013, "red"); B(k, -.11, .11, .105, .118, .90, 1.15, "red", .003); B(k, -.03, .03, .1035, .106, .94, 1.08, "tag", 0, 1)
    X = k.tris
    for s in (-1, 1):
        t = Kit(k.name, k.d); bottle(t, -.01, .03, .075, .40)
        for m, l in t.tris.items(): X.setdefault(m, []).extend([[((p[0] + s * .125 * U, p[1], p[2]), n, q) for p, n, q in tri] for tri in l])
    k.solid((.5, .3, .56), (0, 0, .28)); k.solid((.22, .04, 1.1), (0, .11, .55))


def bollard_guard(k):
    """Steel guard post with bands and foot plate, 1.05 high."""
    k.lathe([(.07, .012), (.07, 1.0), (.062, 1.03), (.035, 1.048), (0, 1.052)], (0, 0, 0), "post", (24, 12, 8)[k.d]); B(k, -.12, .12, -.12, .12, 0, .012, "post", .003)
    for z in (.70, .88): k.lathe([(.0712, z), (.0712, z + .09)], (0, 0, 0), "band", (24, 12, 8)[k.d])
    if k.d == 0: [k.lathe([(.014, .012), (.014, .024), (.008, .03)], (a * .095, b * .095, 0), "band", 6) for a in (-1, 1) for b in (-1, 1)]
    k.solid((.14, .14, 1.05), (0, 0, .525))


def cone(k):
    """Traffic cone with two reflecting sleeves, .36 x .36 x .72."""
    k.box((.36, .36, .03), (0, 0, .015), (0, 0, 0), "black", .008); r = lambda z: .135 - (z - .03) * .155; n = (24, 12, 8)[k.d]; k.lathe([(.15, .03), (r(.05), .045), (r(.70), .70), (.025, .718), (.015, .72)], (0, 0, 0), "cone", n)
    for a, b in ((.28, .38), (.47, .60)): k.lathe([(r(a) + .0012, a), (r(b) + .0012, b)], (0, 0, 0), "band", n)
    k.solid((.36, .36, .05), (0, 0, .025)); k.solid((.18, .18, .66), (0, 0, .36))


# ---------------------------------------------------------------- versions
def skins(slots, **v):
    """skins("top body trim", grey="wood_pale metal_grey plastic_black", ...)"""
    s = slots.split(); return {n: dict(zip(s, m.split())) for n, m in v.items()}


def clean(d):
    """Offices, shops and clinics: enamel without the chipped paint of the metal texture, wherever the plain material is still free."""
    return {n: {k: (m.replace("metal_", "plastic_") if m.startswith("metal_") and m.replace("metal_", "plastic_") not in v.values() else m) for k, m in v.items()} for n, v in d.items()}


CLEAN = ("desk_", "chair_", "bench_", "cabinet_file", "cabinet_steel", "locker_", "shelf_", "case_", "rack_e", "rack_f", "monitor", "laptop", "telephone", "lamp_", "whiteboard", "bed_", "couch_", "drip_", "trolley_ward", "trolley_drawers", "curtain_", "wheelchair", "stool_bar_padded", "table_r", "booth", "lectern", "flag", "extinguisher", "cash", "bunk_")
_make = make


def make(name, build, skin, **q): _make(name, build, clean(skin) if name.startswith(CLEAN) else skin, **q)
make("desk_steel_pedestal", desk_steel, skins("top body trim", grey="wood_pale metal_grey plastic_black", green="wood_teak metal_green plastic_black", sand="wood_dark metal_sand plastic_black", navy="plastic_white metal_navy plastic_black"), surface="metal")
make("desk_executive", desk_executive, skins("wood inlay brass", dark="wood_dark plastic_green metal_butter", teak="wood_teak plastic_black metal_butter", black="paint_black plastic_red metal_grey", brown="wood_dark plastic_navy metal_grey"))
make("desk_open_modern", desk_open, skins("top frame body", white="plastic_white metal_grey plastic_black", teak="wood_teak metal_black plastic_black", pale="wood_pale metal_white metal_turq", dark="wood_dark metal_grey plastic_white"))
make("desk_timber_clerk", desk_clerk, skins("wood pull", teak="wood_teak metal_black", dark="wood_dark metal_butter", grey="wood_grey metal_black", green="paint_green metal_butter"))
make("chair_office_task", chair_task, skins("frame tyre steel pad", black="plastic_black metal_black metal_grey canvas_black", navy="plastic_black metal_black metal_grey canvas_navy", green="plastic_black metal_black metal_grey canvas_green", red="plastic_grey metal_black metal_grey canvas_red", grey="plastic_white metal_black metal_grey canvas_grey"))
make("chair_office_manager", chair_manager, skins("frame tyre pad", black="metal_grey metal_black plastic_black", red="wood_dark metal_black plastic_red", green="wood_teak metal_black plastic_green", navy="metal_black plastic_black plastic_navy"))
make("chair_visitor_cantilever", chair_cantilever, skins("tube arm pad", black="metal_grey plastic_black canvas_black", navy="metal_grey wood_teak canvas_navy", green="metal_black wood_dark canvas_green", sand="metal_grey plastic_black canvas_sand"))
make("chair_visitor_timber", chair_visitor, skins("wood pad", teak="wood_teak canvas_turq", dark="wood_dark canvas_red", pale="wood_pale canvas_navy", brown="wood_dark canvas_green", foam="wood_pale canvas_foam"))
make("chair_stack_shell", chair_stack_shell, skins("shell leg foot", navy="plastic_navy metal_grey plastic_black", red="plastic_red metal_grey plastic_black", grey="plastic_grey metal_black plastic_black", sand="plastic_sand metal_black plastic_black", turq="plastic_turq metal_grey plastic_black"))
make("chair_stack_ply", chair_stack_ply, skins("leg ply", teak="metal_black wood_teak", pale="metal_grey wood_pale", dark="metal_grey wood_dark", green="metal_black paint_green"))
make("chair_restaurant_hoop", chair_hoop, skins("wood seat", dark="wood_dark plastic_black", teak="wood_teak weave_natural", black="paint_black plastic_red", green="paint_green weave_natural"))
make("bench_waiting_beam", bench_beam, skins("frame seat", turq="metal_grey metal_turq", black="metal_grey metal_black", navy="metal_black metal_navy", sand="metal_grey metal_sand"), surface="metal")
make("bench_waiting_padded", bench_padded, skins("pad frame", navy="canvas_navy metal_grey", foam="canvas_foam metal_white", red="plastic_red metal_black", black="plastic_black metal_grey"))
make("bench_waiting_timber", bench_timber, skins("wood end", teak="wood_teak metal_black", dark="wood_dark metal_green", pale="wood_pale metal_grey", green="paint_green metal_black"))
make("bench_changing", bench_changing, skins("wood frame", teak="wood_teak metal_grey", grey="wood_grey metal_black", pale="wood_pale metal_navy"))
make("cabinet_file_four", cabinet_file, skins("body trim card", grey="metal_grey plastic_black plastic_white", green="metal_green plastic_black plastic_white", sand="metal_sand plastic_black plastic_white", black="metal_black metal_grey plastic_white", navy="metal_navy metal_grey plastic_white"), surface="metal")
make("cabinet_file_lateral", cabinet_lateral, skins("body top trim", white="metal_white wood_teak plastic_black", grey="metal_grey plastic_black metal_black", sand="metal_sand wood_dark plastic_black", teak="wood_teak wood_dark metal_grey"), surface="metal")
make("cabinet_steel_doors", cabinet_doors, skins("body trim", grey="metal_grey plastic_black", green="metal_green metal_black", sand="metal_sand plastic_black", white="metal_white metal_grey"), surface="metal")
make("locker_tall", locker_tall, skins("body trim door", grey="metal_grey plastic_black metal_navy", red="metal_grey plastic_black metal_red", green="metal_sand plastic_black metal_green", white="metal_white plastic_black metal_sky"), surface="metal")
make("locker_two_tier", locker_two, skins("body trim door", sand="metal_sand plastic_black metal_white", grey="metal_grey plastic_black metal_sky", turq="metal_white plastic_black metal_turq", butter="metal_grey plastic_black metal_butter"), surface="metal")
make("locker_open_duty", locker_open, skins("body front cloth", navy="metal_grey metal_black canvas_navy", teak="wood_teak metal_black canvas_green", red="metal_red metal_grey canvas_black"), surface="metal")
for n, kd, sk in (("shelf_shop_packets", "box", dict(red="plastic_white plastic_red plastic_butter plastic_sky", green="metal_grey plastic_green plastic_sand plastic_white", navy="metal_white plastic_navy plastic_coral plastic_butter")), ("shelf_shop_tins", "tin", dict(turq="plastic_white plastic_turq plastic_coral plastic_butter", red="metal_black plastic_red plastic_white plastic_butter", green="metal_sand plastic_green plastic_butter plastic_white")), ("shelf_shop_bottles", "bottle", dict(green="metal_grey plastic_green plastic_red plastic_white", foam="metal_white plastic_foam plastic_navy plastic_butter", black="metal_black plastic_black plastic_green plastic_sand")), ("shelf_shop_bulk", "big", dict(sand="metal_grey plastic_sand plastic_navy plastic_white", grey="metal_black plastic_grey plastic_red plastic_butter", white="plastic_white plastic_sky plastic_black plastic_butter"))):
    make(n, shelf_wall(kd), skins("frame a b tag", **sk), surface="metal")
make("shelf_shop_gondola", shelf_gondola, skins("frame tag a b", red="metal_white plastic_butter plastic_red plastic_turq", green="metal_grey plastic_white plastic_green plastic_coral", navy="metal_white plastic_red plastic_navy plastic_sand"), surface="metal")
make("shelf_shop_produce", shelf_produce, skins("wood a b c", teak="wood_teak plastic_coral plastic_green plastic_butter", pale="wood_pale plastic_red plastic_butter plastic_green", green="paint_green plastic_coral plastic_red plastic_foam"))
for n, lo, mx in (("case_books_tall", 0, 0), ("case_books_mixed", 0, 1), ("case_books_low", 1, 0)):
    make(n, case_books(lo, mx), skins("wood a b c", dark="wood_dark canvas_red canvas_green canvas_sand", teak="wood_teak canvas_navy canvas_red canvas_grey", pale="wood_pale canvas_turq canvas_coral canvas_navy", white="paint_white canvas_black canvas_sand canvas_green"))
for n, kd, sk in (("shelf_medical_packs", "packs", dict(white="metal_white plastic_turq plastic_sand plastic_sky", grey="metal_grey plastic_white plastic_foam plastic_navy")), ("shelf_medical_linen", "linen", dict(white="metal_white canvas_white canvas_foam canvas_sky", grey="metal_grey canvas_white canvas_turq canvas_sand")), ("shelf_medical_bins", "bins", dict(sky="metal_white plastic_sky plastic_butter plastic_coral", green="metal_grey plastic_foam plastic_white plastic_navy", red="metal_white plastic_red plastic_grey plastic_turq"))):
    make(n, shelf_med(kd), skins("frame a b c", **sk), surface="metal")
make("rack_evidence", rack_evidence, skins("frame box tag", card="metal_grey paint_sand paint_white", grey="metal_green paint_grey paint_white", white="metal_black paint_white paint_butter"), surface="metal")
make("rack_files", rack_files, skins("frame a b tag", black="metal_grey plastic_black plastic_red plastic_white", navy="metal_sand plastic_navy plastic_grey plastic_white", green="metal_black plastic_green plastic_butter plastic_white"), surface="metal")
make("rack_workshop", rack_steel, skins("frame box bin tin", navy="metal_navy paint_sand plastic_red plastic_black", grey="metal_grey wood_pale plastic_sky plastic_green", red="metal_red wood_grey plastic_butter plastic_black"), surface="metal")
for n, f in (("stock_tins", stock_tins), ("stock_bottles", stock_bottles), ("stock_packets", stock_packets)): make(n, f, skins("a b c", red="plastic_red plastic_white plastic_butter", green="plastic_green plastic_sand plastic_coral", navy="plastic_navy plastic_foam plastic_white"), surface="cardboard")
make("cash_register", cash_register, skins("body dark key", sand="plastic_sand plastic_black plastic_white", grey="plastic_grey plastic_black plastic_white", black="metal_black plastic_black plastic_grey", white="plastic_white plastic_black plastic_grey"), surface="plastic")
make("monitor_flat", monitor_flat, skins("case screen key", off="plastic_black metal_black plastic_grey", on="plastic_black plastic_sky plastic_grey", white="plastic_white metal_black plastic_grey"), surface="plastic")
make("monitor_tube", monitor_tube, skins("case key screen", sand="plastic_sand plastic_white plastic_black", grey="plastic_grey plastic_white plastic_black", green="plastic_sand plastic_white plastic_green"), surface="plastic")
make("laptop", laptop, skins("case key screen", grey="plastic_grey plastic_black metal_black", black="plastic_black metal_grey metal_black", on="plastic_white plastic_black plastic_sky"), surface="plastic")
make("telephone_desk", telephone, skins("case key", black="plastic_black plastic_white", sand="plastic_sand plastic_white", red="plastic_red plastic_white", grey="plastic_grey plastic_white"), surface="plastic")
make("lamp_desk_arm", lamp_arm, skins("paint steel bulb", black="metal_black metal_grey plastic_white", red="metal_red metal_grey plastic_white", green="metal_green metal_grey plastic_white", white="metal_white metal_grey plastic_butter"), surface="metal")
make("lamp_desk_bank", lamp_bank, skins("brass shade bulb", green="metal_butter plastic_green plastic_white", red="metal_butter plastic_red plastic_white", white="metal_black plastic_butter plastic_white"), surface="metal")
make("whiteboard_wall", whiteboard_wall, skins("board frame pen ink", grey="plastic_white metal_grey plastic_red plastic_navy", teak="plastic_white wood_teak plastic_green plastic_black", green="plastic_green wood_dark plastic_white plastic_sand"))
make("whiteboard_stand", whiteboard_stand, skins("frame ink board pen", grey="metal_grey plastic_navy plastic_white plastic_red", black="metal_black plastic_black plastic_white plastic_green", cork="metal_black plastic_black wood_teak plastic_white"))
make("bed_hospital", bed_hospital, skins("frame panel sheet cover", turq="metal_grey wood_teak canvas_white canvas_turq", sky="metal_white plastic_sand canvas_white canvas_sky", foam="metal_grey plastic_white canvas_white canvas_foam", sand="metal_white wood_pale canvas_white canvas_sand"), surface="metal")
make("bed_gurney", bed_gurney, skins("frame tyre pad sheet", black="metal_grey plastic_black plastic_navy canvas_white", red="metal_butter plastic_black plastic_red canvas_white", green="metal_white plastic_black plastic_green canvas_white"), surface="metal")
make("couch_exam", couch_exam, skins("body dark pad paper", turq="plastic_white plastic_black plastic_turq canvas_white", teak="wood_teak plastic_black plastic_black canvas_white", navy="metal_grey plastic_black plastic_navy canvas_white"))
make("drip_stand", drip_stand, skins("steel tyre bag", grey="metal_grey plastic_black plastic_white", white="metal_white plastic_black plastic_butter"), surface="metal")
make("trolley_ward", trolley_ward, skins("steel dark pack cloth", turq="metal_grey plastic_black plastic_white canvas_turq", white="metal_white plastic_black plastic_sky canvas_white", foam="metal_grey plastic_navy plastic_sand canvas_foam"), surface="metal")
make("trolley_drawers", trolley_drawers, skins("body top front", red="metal_white plastic_grey plastic_red", sky="metal_white plastic_grey plastic_sky", butter="metal_grey plastic_black plastic_butter"), surface="metal")
make("curtain_ward", curtain(2.0), skins("cloth rail", foam="canvas_foam metal_white", sky="canvas_sky metal_white", sand="canvas_sand metal_grey", turq="canvas_turq metal_white"), surface="cloth")
make("curtain_ward_short", curtain(1.0, 1.25), skins("cloth rail", foam="canvas_foam metal_white", sky="canvas_sky metal_white", sand="canvas_sand metal_grey", turq="canvas_turq metal_white"), surface="cloth")
make("wheelchair", wheelchair, skins("frame tyre pad", black="metal_grey plastic_black canvas_black", red="metal_red plastic_black plastic_black", navy="metal_grey plastic_black canvas_navy"), surface="metal")
make("bunk_cell", bunk_single, skins("steel pad cover", grey="metal_grey plastic_navy canvas_grey", green="metal_green plastic_grey canvas_sand", sand="metal_sand plastic_green canvas_grey"), surface="metal")
make("bunk_cell_double", bunk_double, skins("steel pad cover", grey="metal_grey plastic_navy canvas_grey", green="metal_green plastic_grey canvas_sand", sand="metal_sand plastic_green canvas_grey"), surface="metal")
make("workbench_vice", workbench_vice, skins("wood vice box", teak="wood_teak metal_green plastic_red", grey="wood_grey metal_navy metal_grey", pale="wood_pale metal_red plastic_black"))
make("workbench_tools", workbench_steel, skins("top body tool grip", navy="wood_teak metal_navy metal_grey plastic_red", green="wood_grey metal_green metal_grey plastic_butter", red="metal_grey metal_red metal_black plastic_black"), surface="metal")
make("cabinet_tools", cabinet_tools, skins("body trim tyre", red="metal_red metal_grey plastic_black", navy="metal_navy metal_grey plastic_black", green="metal_green metal_grey plastic_black", grey="metal_grey metal_black plastic_black"), surface="metal")
make("drum_plastic", drum(True), skins("drum cap", navy="plastic_navy plastic_black", white="plastic_white plastic_red", black="plastic_black plastic_butter"), surface="plastic")
make("pallet_timber", pallet, skins("wood nail", pale="wood_pale metal_grey", grey="wood_grey metal_grey", teak="wood_teak metal_black"))
make("crate_packing", crate, skins("wood nail", pale="wood_pale metal_grey", grey="wood_grey metal_black", teak="wood_teak metal_grey", green="paint_green metal_black"))
make("crate_slatted", crate_slat, skins("wood fill nail", pale="wood_pale weave_natural metal_grey", grey="wood_grey canvas_sand metal_black", teak="wood_teak weave_natural metal_green"))
make("sack_truck", sack_truck, skins("frame tyre", red="metal_red plastic_black", green="metal_green plastic_black", grey="metal_grey plastic_black"), surface="metal")
make("trolley_platform", trolley_platform, skins("deck frame tyre", teak="wood_teak metal_navy plastic_black", grey="metal_grey metal_black plastic_black", red="wood_grey metal_red plastic_black"), surface="metal")
make("cable_drum", cable_drum, skins("wood steel cable", pale="wood_pale metal_grey plastic_black", grey="wood_grey metal_black plastic_red", green="wood_teak metal_grey plastic_green"))
make("stool_bar_padded", stool_padded, skins("steel pad", red="metal_grey plastic_red", black="metal_grey plastic_black", turq="metal_grey plastic_turq", green="metal_butter plastic_green"), surface="metal")
make("stool_bar_timber", stool_timber, skins("wood", teak="wood_teak", dark="wood_dark", black="paint_black", green="paint_green"))
make("stool_bar_pressed", stool_tube, skins("frame foot seat", black="metal_black plastic_black wood_teak", grey="metal_grey plastic_black wood_dark", red="metal_red plastic_black wood_pale", navy="metal_navy plastic_black wood_pale"), surface="metal")
make("table_restaurant_square", table_pedestal, skins("top edge base", teak="wood_teak wood_dark metal_black", white="plastic_white metal_grey metal_black", dark="wood_dark metal_butter metal_black", red="plastic_red metal_grey metal_grey"))
make("table_restaurant_cloth", table_round_cafe, skins("cloth base", white="canvas_white wood_dark", red="canvas_red metal_black", navy="canvas_navy wood_teak", sand="canvas_sand metal_black"))
make("table_restaurant_long", table_long, skins("wood base", teak="wood_teak metal_black", pale="wood_pale metal_grey", dark="wood_dark paint_green", white="paint_white wood_teak"))
make("booth_seat", booth, skins("pad side trim plinth", red="plastic_red wood_dark metal_grey plastic_black", green="plastic_green wood_teak metal_butter plastic_black", navy="plastic_navy wood_dark metal_grey plastic_black", sand="plastic_sand wood_teak metal_black plastic_black"))
make("bench_court", bench_court, skins("wood", teak="wood_teak", dark="wood_dark", pale="wood_pale"))
make("lectern_timber", lectern, skins("wood paper mic", dark="wood_dark plastic_white plastic_black", teak="wood_teak plastic_white plastic_black", pale="wood_pale plastic_white metal_grey"))
make("lectern_steel", lectern_steel, skins("mic top paper", black="metal_black wood_teak plastic_white", grey="metal_grey plastic_navy plastic_white", white="metal_white wood_pale plastic_white"), surface="metal")
make("flag_stand", flag_stand, skins("brass a b", red="metal_butter canvas_red canvas_white", green="metal_butter canvas_green canvas_white", navy="metal_butter canvas_navy canvas_butter", turq="metal_grey canvas_turq canvas_sand"))
make("extinguisher_wall", extinguisher_wall, skins("red black tag", red="metal_red plastic_black plastic_white", grey="metal_grey plastic_black plastic_red"), surface="metal")
make("extinguisher_stand", extinguisher_stand, skins("red black tag", red="metal_red plastic_black plastic_white"), surface="metal")
make("bollard_guard", bollard_guard, skins("post band", butter="metal_butter metal_black", grey="metal_grey metal_red", white="metal_white metal_red", black="metal_black metal_white"), surface="metal")
make("cone_traffic", cone, skins("cone band black", coral="plastic_coral plastic_white plastic_black", red="plastic_red plastic_white metal_black", green="plastic_green plastic_white metal_black"), surface="plastic")


# ---------------------------------------------------------------- second set: police, offices and clinic equipment
def monitor_screen(k):
    """Flat screen alone, .56 wide, for desks with more than one."""
    B(k, -.28, .28, -.012, .013, .12, .46, "case", .005); B(k, -.268, .268, -.0135, -.0115, .135, .448, "screen", 0); B(k, -.15, .15, .013, .038, .20, .38, "case", .008, 1); k.tube([(0, .038, .30), (0, .063, .20), (0, .048, .012)], .018, "case", flat=1.6); B(k, -.12, .12, -.057, .123, 0, .012, "stand", .004); k.solid((.56, .04, .46), (0, 0, .23))


def keyboard_desk(k):
    """Keyboard and mouse, .44 wide."""
    B(k, -.22, .22, -.073, .073, .002, .018, "case", .004)
    if k.d == 0:
        for j in range(5): [B(k, -.212 + i * .0425, -.212 + (i + 1) * .0425 - .005, -.065 + j * .026, -.065 + j * .026 + .021, .018, .024, "key", 0) for i in range(10)]
    elif k.d == 1: B(k, -.21, .21, -.065, .064, .018, .023, "key", 0)
    soft(k, (.06, .10, .034), (.29, 0, .014), (0, 0, 0), "case", .3)


def bench_steel_wall(k):
    """Bolted steel bench for cells and booking, 1.5 x .45 x .46, back on y 0, with a cuff rail."""
    B(k, -.75, .75, -.45, 0, .42, .46, "steel", .008); B(k, -.75, .75, -.45, -.435, .36, .43, "steel", .003)
    for x in (-.60, 0, .60): B(k, x - .03, x + .03, -.40, -.02, .34, .42, "steel", .003, 1); k.prism([(-.38, .36), (-.02, .36), (-.02, .06), (-.06, .06)], .010, (x, 0, 0), (0, 0, 90), "steel", .002); B(k, x - .05, x + .05, -.010, 0, .05, .44, "steel", .002, 1)
    if k.d == 0: [k.lathe([(.010, 0), (.010, .006), (.004, .009)], (x + s * .034, -.010, z), "bolt", 6, (90, 0, 0)) for x in (-.60, 0, .60) for s in (-1, 1) for z in (.10, .24)]
    k.tube(fil(k, [(-.45, 0, .82), (-.45, -.07, .82), (.45, -.07, .82), (.45, 0, .82)], .03), .013, "bolt"); k.solid((1.5, .45, .10), (0, -.225, .41)); k.solid((1.3, .06, .38), (0, -.03, .19))


def rack_rifles(k):
    """Locked gun rack with six long guns, 1.9 x .34 x 1.95, back on y 0."""
    for x in (-.93, .93): B(k, x - .02, x + .02, -.34, 0, 0, 1.95, "rack", .003)
    B(k, -.91, .91, -.012, 0, .10, 1.95, "rack", 0); B(k, -.91, .91, -.33, -.012, .10, .14, "rack", .003); B(k, -.91, .91, -.33, -.012, 1.60, 1.63, "rack", .003); B(k, -.91, .91, -.10, -.012, 1.14, 1.20, "rack", .004); rod(k, (-.91, -.24, 1.02), (.91, -.24, 1.02), .012, "bolt")
    for i in range(6):
        x = -.775 + i * .31; z = .14; B(k, x - .02, x + .02, -.20, -.07, z, z + .24, "gun", .008); k.prism([(-.17, .22), (-.09, .22), (-.09, .42), (-.13, .42)], .036, (x, 0, z), (0, 0, 90), "gun", 0); B(k, x - .022, x + .022, -.17, -.085, z + .38, z + .72, "gun", 0); B(k, x - .015, x + .015, -.30, -.17, z + .46, z + .51, "gun", 0, 1); B(k, x - .013, x + .013, -.215, -.165, z + .33, z + .40, "gun", 0, 0); B(k, x - .024, x + .024, -.16, -.095, z + .72, z + .92, "gun", .008, 1); rod(k, (x, -.128, z + .70), (x, -.128, z + 1.16), .010, "gun"); rod(k, (x, -.075, z + .50), (x, -.075, z + .70), .014, "gun", 0); B(k, x - .06, x - .035, -.105, -.09, 1.12, 1.22, "bolt", .003, 0)
    for i in range(5): x = -.72 + i * .36; B(k, x - .15, x + .15, -.29, -.05, 1.63, 1.82, "box", .006); B(k, x - .05, x + .05, -.297, -.289, 1.70, 1.73, "bolt", .002, 0)
    k.solid((1.9, .34, 1.95), (0, -.17, .975))


def cork(w, h, n):
    def f(k):
        """Pin board with papers, centred on its own middle, back on y 0."""
        B(k, -w / 2, w / 2, -.016, 0, -h / 2, h / 2, "cork", 0)
        for s in (-1, 1): B(k, -w / 2 - .03, w / 2 + .03, -.028, 0, *sorted((s * h / 2, s * (h / 2 + .03))), "frame", .004); B(k, *sorted((s * w / 2, s * (w / 2 + .03))), -.028, 0, -h / 2, h / 2, "frame", .004)
        r = random.Random(n); q = max(1, round(w / .30))
        for i in range(n):
            pw = r.uniform(.15, .23); ph = pw * r.choice((1.38, 1.38, .72)); x = -w / 2 + (i % q + .5) * w / q + r.uniform(-.03, .03); z = (.25 if (i // q) % 2 == 0 else -.24) * h + r.uniform(-.05, .05); t = r.uniform(-4, 4); y = -.0185 - (i % 3) * .001; k.box((pw, .0015, ph), (x, y, z), (0, t, 0), "paper", 0)
            if k.d == 0:
                for j in range(4): k.box((pw * (.7 if j < 3 else .4), .0008, .006), (x, y - .001, z + ph * (.28 - j * .16)), (0, t, 0), "pin", 0)
                k.lathe([(.007, 0), (.004, .008), (.008, .014), (0, .016)], (x, y, z + ph * .42), "pin", 6, (90, 0, 0))
    return f


def table_meeting(k):
    """Meeting table that joins end to end, 2.2 x 1.2 x .74, long side along x."""
    B(k, -1.1, 1.1, -.60, .60, .705, .74, "top", .005); B(k, -1.05, 1.05, -.50, .50, .68, .705, "leg", 0, 1); B(k, -.22, .22, -.05, .05, .739, .744, "leg", .002, 1)
    for s in (-1, 1): B(k, s * .72 - .04, s * .72 + .04, -.30, .30, .05, .69, "leg", .008); B(k, s * .72 - .06, s * .72 + .06, -.48, .48, 0, .05, "leg", .012); B(k, s * .72 - .05, s * .72 + .05, -.46, .46, .655, .69, "leg", .004, 1)
    B(k, -.68, .68, -.02, .02, .34, .60, "leg", .004); k.solid((2.2, 1.2, .06), (0, 0, .71)); k.solid((.12, .9, .7), (.72, 0, .35)); k.solid((.12, .9, .7), (-.72, 0, .35))


def table_operating(k):
    """Operating table with sectioned pad and drape, .62 x 2.05 x .95. The foot is the front."""
    B(k, -.29, .29, -.45, .30, 0, .13, "steel", .012); B(k, -.17, .17, -.22, .12, .13, .30, "steel", .008); B(k, -.13, .13, -.17, .07, .30, .74, "steel", .006); B(k, -.27, .27, -1.0, 1.02, .74, .80, "steel", .006)
    for s in (-1, 1): B(k, *sorted((s * .275, s * .295)), -.95, .95, .755, .785, "steel", .002, 1)
    for a, b, w in ((-1.02, -.33, .25), (-.31, .50, .28), (.52, 1.0, .20)): B(k, -w, w, a, b, .80, .90, "pad", .025)
    k.sheet(lambda u, v: ((max(-1, min(1, (u * 2 - 1) * 1.45))) * .325, -.98 + v * 1.15, .918 - .30 * max(0, abs(u * 2 - 1) - .69) / .31 + .006 * math.sin(v * 21 + u * 9)), 16, 14, "drape", .008); B(k, -.62, -.30, .36, .50, .81, .86, "pad", .015, 1); rod(k, (.30, .55, .77), (.30, .55, 1.25), .008, "steel", 1); rod(k, (.30, .55, 1.25), (-.30, .55, 1.25), .008, "steel", 1); rod(k, (-.30, .55, .77), (-.30, .55, 1.25), .008, "steel", 1)
    k.solid((.62, 2.05, .2), (0, 0, .82)); k.solid((.4, .5, .74), (0, -.05, .37))


def lamp_theatre(D, R):
    def f(k):
        """Operating lamp on a jointed ceiling arm; z 0 is the ceiling."""
        n = (28, 14, 8)[k.d]; k.lathe([(.11, -.05), (.11, 0)], (0, 0, 0), "shell", n); k.lathe([(.04, -.45), (.04, -.05)], (0, 0, 0), "arm", 12); z = -D
        k.tube([(0, 0, -.42), (.35, 0, -.42)], .03, "arm"); k.tube([(.35, 0, -.38), (.35, 0, -.52)], .036, "arm"); k.tube([(.35, 0, -.48), (0, 0, z + .34)], .026, "arm"); k.tube(fil(k, [(0, 0, z + .36), (0, 0, z + .26), (.0, 0, z + .16)], .03), .024, "arm")
        k.lathe([(R, z), (R * 1.02, z + .02), (R * .98, z + .06), (R * .55, z + .14), (.06, z + .18), (0, z + .18)], (0, 0, 0), "shell", n)
        for i in range(7): a = i * math.tau / 6; q = 0 if i == 6 else R * .62; k.lathe([(R * .24, z - .008), (R * .24, z + .004)], (q * math.cos(a), q * math.sin(a), 0), "lens", (16, 8, 5)[k.d])
        k.lathe([(.018, z - .16), (.022, z - .14), (.022, z - .03), (.016, z)], (0, 0, 0), "shell", 10) if k.d < 2 else None
    return f


def machine_anaesthesia(k):
    """Anaesthetic machine with screen, bellows, hoses and two bottles, .95 x .7 x 1.65."""
    B(k, -.33, .33, -.30, .30, .12, .90, "body", .012); B(k, -.36, .36, -.34, .32, .90, .93, "body", .008); B(k, -.33, .33, .04, .30, .93, 1.48, "body", .012); B(k, -.35, .35, -.32, .32, .08, .12, "dark", .008)
    for x in (-.28, .28):
        for y in (-.26, .26): caster(k, x, y, .09, "dark", "dark")
    for i in range(3): drawer(k, -.31, .31, .15 + i * .20, .33 + i * .20, -.30, "body", "steel", "bar")
    B(k, -.27, .10, .028, .042, 1.10, 1.42, "dark", .003); B(k, .13, .30, .03, .042, 1.10, 1.42, "steel", .003)
    if k.d < 2: [k.lathe([(.022, 0), (.020, .018), (0, .02)], (.215, .03, 1.16 + i * .085), "dark", 10 if k.d == 0 else 6, (90, 0, 0)) for i in range(3)]
    k.lathe([(.07, .93), (.075, .94), (.075, 1.12), (.05, 1.15), (0, 1.155)], (-.22, -.18, 0), "steel", (18, 10, 6)[k.d])
    if k.d == 0: k.tube([(-.16 + .30 * t, -.20 - .16 * math.sin(math.pi * t), 1.02 - .28 * math.sin(math.pi * t)) for t in (i / 14 for i in range(15))], .014, "dark"); k.tube([(-.18 + .36 * t, -.16 - .22 * math.sin(math.pi * t), 1.05 - .36 * math.sin(math.pi * t)) for t in (i / 14 for i in range(15))], .014, "dark")
    B(k, -.02, .22, -.02, .10, 1.48, 1.66, "body", .010); B(k, 0, .20, -.024, -.018, 1.505, 1.64, "dark", 0)
    for s in (-1, 1): k.lathe([(.07, .12), (.075, .14), (.075, .72), (.05, .80), (.02, .83), (.02, .90)], (s * .43, .12, 0), "steel" if s < 0 else "dark", (16, 9, 6)[k.d]); B(k, *sorted((s * .33, s * .50)), .03, .21, .09, .12, "dark", .003, 1); B(k, *sorted((s * .33, s * .42)), .10, .14, .55, .59, "dark", 0, 1)
    k.solid((.95, .62, .92), (0, 0, .46)); k.solid((.68, .3, .75), (0, .17, 1.28))


def xray_set(k):
    """X-ray couch with a tube head hanging from ceiling rails, 2.2 long (x) x .75, ceiling at 3.5."""
    B(k, -.42, .42, -.26, .26, 0, .66, "body", .02); B(k, -1.1, 1.1, -.36, .36, .66, .73, "body", .010); B(k, -1.05, 1.05, -.32, .32, .73, .79, "pad", .02); B(k, -1.1, 1.1, -.385, -.36, .67, .70, "steel", .003, 1); B(k, -.20, .20, -.365, -.355, .30, .60, "steel", .004, 1)
    for y in (-.28, .28): B(k, -1.7, 1.7, y - .03, y + .03, 3.42, 3.50, "steel", .003)
    B(k, -.22, .22, -.34, .34, 3.36, 3.42, "body", .006)
    for r, a, b in ((.075, 2.9, 3.36), (.06, 2.5, 2.95), (.045, 2.05, 2.55)): cyl(k, 0, 0, a, b, r, "steel", 16)
    B(k, -.10, .10, -.12, .12, 1.97, 2.09, "body", .012); disc(k, 0, 0, 1.88, .12, .46, "body", "x", 20); B(k, -.10, .10, -.10, .10, 1.64, 1.78, "dark", .008); k.tube(fil(k, [(-.18, -.10, 1.92), (-.18, -.26, 1.92), (.18, -.26, 1.92), (.18, -.10, 1.92)], .04), .012, "steel")
    if k.d == 0: k.tube([(.23, 0, 1.90), (.38, 0, 2.05), (.30, .05, 2.6), (.24, .08, 3.36)], .018, "dark")
    k.solid((2.2, .74, .14), (0, 0, .72)); k.solid((.84, .52, .66), (0, 0, .33)); k.solid((.5, .3, .5), (0, 0, 1.88))


def headwall(w):
    def f(k):
        """Bedhead service panel with sockets, gas outlets and lamp, back on y 0, lower edge 1.35."""
        B(k, -w / 2, w / 2, -.07, 0, 1.35, 1.60, "body", .006); B(k, -w / 2 + .02, w / 2 - .02, -.075, -.069, 1.365, 1.40, "stripe", 0); B(k, -w / 2 + .05, w / 2 - .05, -.065, -.02, 1.60, 1.625, "stripe", .004, 1); n = max(4, int(w / .22))
        for i in range(n):
            x = -w / 2 + .10 + i * (w - .2) / (n - 1)
            if k.d == 2: B(k, x - .035, x + .035, -.074, -.069, 1.45, 1.53, "dark", 0); continue
            if i % 3 == 2: k.lathe([(.034, 0), (.034, .012), (.018, .014), (.018, .03)], (x, -.069, 1.49), "stripe", 12 if k.d == 0 else 6, (90, 0, 0)); k.lathe([(.008, .03), (.008, .05)], (x, -.069, 1.49), "dark", 6, (90, 0, 0))
            else: B(k, x - .04, x + .04, -.078, -.069, 1.45, 1.53, "dark", .003); [B(k, x + a - .006, x + a + .006, -.0795, -.0775, 1.475, 1.505, "body", 0, 0) for a in (-.016, .016)]
    return f


def monitor_patient(k):
    """Patient monitor on a wall arm, .40 x .36; the arm's plate on y 0, lower edge on z 0."""
    B(k, -.05, .05, -.015, 0, .06, .26, "body", .003); k.tube([(0, -.01, .16), (0, -.13, .16)], .022, "body"); k.box((.40, .10, .32), (0, -.17, .16), (6, 0, 0), "body", .014); k.box((.35, .004, .225), (0, -.2215, .185), (6, 0, 0), "dark", 0)
    if k.d < 2:
        P = lambda x, z: (x, -.2245 + (z - .185) * -.105 * -1 * -1, z)
        for z, m, pts in ((.25, "trace", (0, 0, .5, -.3, 0, 0, 0, .5, -.3, 0, 0)), (.195, "trace", (.1, .3, .1, -.1, .1, .3, .1, -.1, .1, .3, .1)), (.14, "body", (.0, .15, .2, .1, 0, 0, .15, .2, .1, 0, 0))): k.tube([P(-.155 + i * .022, z + q * .05) for i, q in enumerate(pts)], .0018, m, sides=3)
        for z, m in ((.235, "trace"), (.175, "body"), (.115, "trace")): k.box((.05, .003, .03), P(.125, z), (6, 0, 0), m, 0)
        for i in range(5): k.box((.022, .006, .012), (-.12 + i * .04, -.213, .045), (6, 0, 0), "dark", 0) if k.d == 0 else None


def cabinet_bedside(k):
    """Ward bedside cabinet with jug and tumbler, .44 x .44 x .95 with the rail."""
    B(k, -.21, .21, -.20, .20, .10, .74, "body", .006); B(k, -.22, .22, -.22, .22, .74, .77, "front", .006); drawer(k, -.20, .20, .56, .725, -.20, "front", "steel", "bar"); drawer(k, -.20, .20, .115, .545, -.20, "front", "steel", "bar"); k.tube(fil(k, [(-.20, .20, .77), (-.20, .20, .86), (.20, .20, .86), (.20, .20, .77)], .03), .008, "steel")
    for x in (-.17, .17):
        for y in (-.16, .16): caster(k, x, y, .10, "steel", "steel")
    k.lathe([(.045, .77), (.055, .80), (.05, .93), (.055, .955), (.05, .955), (.045, .80), (0, .785)], (-.08, .05, 0), "steel", (14, 8, 6)[k.d]); k.lathe([(.028, .77), (.034, .86), (.030, .86), (.026, .78), (0, .778)], (.08, 0, 0), "steel", 10) if k.d == 0 else None; k.solid((.44, .44, .77), (0, 0, .385))


def cylinder_gas(k):
    """Tall gas bottle with valve and guard, .23 across, 1.45 high."""
    k.lathe([(.10, 0), (.115, .02), (.115, 1.14), (.095, 1.22), (.05, 1.27), (.032, 1.29), (.032, 1.33)], (0, 0, 0), "body", (24, 12, 7)[k.d]); k.lathe([(.1155, 1.02), (.1155, 1.14), (.0955, 1.222), (.0505, 1.272)], (0, 0, 0), "cap", (24, 12, 7)[k.d]); B(k, -.022, .022, -.022, .022, 1.33, 1.39, "valve", .004); disc(k, .045, 0, 1.36, .012, .05, "valve", "x", 8, 1); k.lathe([(.034, 1.39), (.036, 1.40), (.034, 1.415), (0, 1.42)], (0, 0, 0), "valve", 10); B(k, -.045, .045, -.1175, -.108, .60, .76, "cap", 0, 0); k.solid((.22, .22, 1.40), (0, 0, .70))


def sink_scrub(k):
    """Surgeons' steel scrub trough with two long-lever taps, 2.0 x .5, rim at .98, splash to 1.35, back on y 0."""
    B(k, -1.0, 1.0, -.02, 0, .70, 1.35, "steel", .004); B(k, -1.0, 1.0, -.50, -.48, .72, .98, "steel", .006); B(k, -1.0, 1.0, -.49, -.01, .70, .73, "steel", 0); B(k, -1.0, 1.0, -.52, -.47, .965, .985, "steel", .006, 1)
    for s in (-1, 1): B(k, *sorted((s * 1.0, s * .98)), -.50, -.01, .70, 1.0, "steel", .004); k.prism([(-.44, .70), (-.02, .70), (-.02, .30)], .02, (s * .82, 0, 0), (0, 0, 90), "steel", .003)
    for x in (-.5, .5): B(k, x - .10, x + .10, -.05, -.02, 1.12, 1.18, "tap", .008); k.tube(fil(k, [(x, -.04, 1.15), (x, -.16, 1.27), (x, -.27, 1.24), (x, -.27, 1.14)], .06), .012, "tap"); [k.tube([(x + a, -.045, 1.15), (x + a * 1.6, -.14, 1.17), (x + a * 1.9, -.24, 1.16)], .008, "tap") for a in (-.075, .075)] if k.d < 2 else None; cyl(k, x, -.25, .46, .71, .025, "tap", 10, 1); k.tube(fil(k, [(x, -.25, .47), (x, -.25, .40), (x, -.0, .40)], .04), .022, "tap") if k.d < 2 else None
    k.solid((2.0, .5, .30), (0, -.25, .85)); k.solid((2.0, .03, .65), (0, -.015, 1.02))


def breathing_set(k):
    """Breathing set on a wall hook: bottle, harness and mask. Back on y 0, hook at 1.75."""
    B(k, -.10, .10, -.012, 0, 1.68, 1.80, "plate", .003); k.tube(fil(k, [(0, 0, 1.74), (0, -.20, 1.74), (0, -.22, 1.79)], .02), .010, "plate"); k.lathe([(.05, .72), (.085, .76), (.085, 1.36), (.05, 1.43), (.024, 1.46), (.024, 1.50)], (0, -.20, 0), "bottle", (20, 10, 6)[k.d]); B(k, -.13, .13, -.115, -.085, .78, 1.58, "strap", .012); B(k, -.03, .03, -.23, -.17, 1.50, 1.55, "plate", .004, 1)
    for s in (-1, 1): k.sheet(lambda u, v: (s * (.03 + .13 * math.sin(math.pi * v)) + (u - .5) * .05, -.10 - .10 * math.sin(math.pi * v), 1.70 - v * .85), 1, 10, "strap", .008)
    for z in (.92, 1.24): k.lathe([(.088, z), (.088, z + .035)], (0, -.20, 0), "strap", (20, 10, 6)[k.d])
    k.lathe([(.075, 0), (.08, .03), (.06, .07), (.025, .10)], (.18, -.16, 1.18), "strap", (14, 8, 5)[k.d], (90, 0, 0), (.85, 1.2)); k.tube([(.05, -.22, 1.52), (.16, -.27, 1.45), (.20, -.28, 1.28), (.18, -.26, 1.18)], .010, "strap"); k.solid((.3, .3, 1.05), (0, -.15, 1.25))


make("monitor_screen", monitor_screen, skins("case screen stand", off="plastic_black metal_black metal_grey", on="plastic_black plastic_sky metal_grey", white="plastic_white metal_black metal_grey"), surface="plastic")
make("keyboard_desk", keyboard_desk, skins("case key", black="plastic_black plastic_grey", white="plastic_white plastic_grey", sand="plastic_sand plastic_white"), surface="plastic")
make("bench_steel_wall", bench_steel_wall, skins("steel bolt", grey="metal_grey plastic_black", green="metal_green metal_grey", sand="metal_sand metal_grey"), surface="metal")
make("rack_rifles", rack_rifles, skins("rack bolt gun box", grey="plastic_grey metal_grey plastic_black plastic_green", green="plastic_green metal_grey plastic_black plastic_sand"), surface="metal")
for n, w, h, c in (("board_cork", 1.5, 1.0, 9), ("board_cork_wide", 2.8, 1.25, 18)): make(n, cork(w, h, c), skins("cork frame paper pin", teak="weave_natural wood_teak paint_white plastic_red", black="weave_natural plastic_black paint_white plastic_navy", navy="canvas_navy wood_pale paint_white plastic_red", green="canvas_green wood_dark paint_white plastic_black"))
make("table_meeting", table_meeting, skins("top leg", dark="wood_dark metal_black", white="plastic_white metal_grey", teak="wood_teak metal_black"))
make("table_operating", table_operating, skins("steel pad drape", turq="plastic_grey plastic_black canvas_turq", white="plastic_white plastic_black canvas_foam"), surface="metal")
for n, D, R in (("lamp_theatre", 1.35, .40), ("lamp_theatre_small", 1.10, .32)): make(n, lamp_theatre(D, R), skins("shell arm lens", white="plastic_white metal_grey plastic_butter", foam="plastic_foam metal_grey plastic_white"), surface="metal")
make("machine_anaesthesia", machine_anaesthesia, skins("body dark steel", white="plastic_white plastic_black metal_grey", sky="plastic_sky plastic_black metal_grey"), surface="metal")
make("xray_set", xray_set, skins("body pad steel dark", white="plastic_white plastic_navy metal_grey plastic_black"), surface="metal")
for n, w in (("panel_headwall", 2.1), ("panel_headwall_narrow", .84)): make(n, headwall(w), skins("body stripe dark", turq="plastic_white plastic_turq plastic_grey", sky="plastic_white plastic_sky plastic_grey", sand="plastic_sand plastic_white plastic_grey"), surface="plastic")
make("monitor_patient", monitor_patient, skins("body dark trace", white="plastic_white plastic_black plastic_foam", grey="plastic_grey plastic_black plastic_butter"), surface="plastic")
make("cabinet_bedside", cabinet_bedside, skins("body front steel", turq="plastic_white plastic_turq metal_grey", pale="plastic_white wood_pale metal_grey", sand="plastic_grey plastic_sand metal_grey"))
make("cylinder_gas", cylinder_gas, skins("body cap valve", white="plastic_black plastic_white metal_butter", green="plastic_green plastic_white metal_butter", red="metal_red metal_grey metal_butter", sky="metal_grey metal_sky metal_butter"), surface="metal")
make("sink_scrub", sink_scrub, skins("steel tap", grey="plastic_grey metal_grey", white="plastic_white metal_grey"), surface="metal")
make("breathing_set", breathing_set, skins("plate bottle strap", butter="metal_grey metal_butter canvas_black", red="metal_grey metal_red canvas_black"), surface="metal")


def whiteboard_blank(k): "Clean whiteboard for boards that carry lettering of their own, 1.8 x 1.2."; whiteboard_wall(k, False)


def desk_papers(k):
    """Letter tray with folders, loose sheets, a mug with pens: .55 x .34, for desk tops."""
    for z in (0, .07): B(k, -.27, .0, -.16, .16, z, z + .004, "tray", 0); B(k, -.27, -.264, -.16, .16, z, z + .045, "tray", 0); B(k, -.006, .0, -.16, .16, z, z + .045, "tray", 0); B(k, -.27, 0, .154, .16, z, z + .045, "tray", 0)
    for x in (-.267, -.003): B(k, x - .003, x + .003, .10, .11, .04, .08, "tray", 0, 1); B(k, x - .003, x + .003, -.12, -.11, .04, .08, "tray", 0, 1)
    B(k, -.255, -.02, -.155, .145, .004, .024, "paper", 0); B(k, -.25, -.015, -.150, .145, .074, .092, "folder", .002); B(k, -.245, -.03, -.150, .14, .092, .100, "paper", 0, 1)
    B(k, .05, .27, -.17, .13, 0, .007, "folder", .001, 2, (0, 0, 7)); B(k, .06, .265, -.16, .12, .007, .010, "paper", 0, 1, (0, 0, -3))
    k.lathe([(.034, .0), (.040, .004), (.040, .092), (.036, .092), (.035, .01), (0, .009)], (.06, .20, 0), "tray", (18, 10, 6)[k.d])
    if k.d == 0: k.tube([(.10, .20, .075), (.125, .20, .06), (.125, .20, .035), (.10, .20, .02)], .005, "tray", sides=6); [rod(k, (.06 + a * .015, .20 + b * .015, .01), (.06 + a * .035, .20 + b * .03, .145), .004, m, 0, 6) for a, b, m in ((-1, .4, "folder"), (.6, 1, "tray"), (.8, -.7, "paper"))]


make("whiteboard_blank", whiteboard_blank, skins("board frame pen ink", grey="plastic_white metal_grey plastic_red plastic_navy", teak="plastic_white wood_teak plastic_green plastic_black"))
make("desk_papers", desk_papers, skins("tray paper folder", black="plastic_black paint_white plastic_sand", grey="plastic_grey paint_white plastic_green", teak="wood_teak paint_white plastic_red", navy="plastic_navy paint_white plastic_butter"), surface="plastic")


# ---------------------------------------------------------------- third set: rows, yards, shops of the coast town
def bench_beam_four(k): bench_beam(k, 4)
def locker_row(k): "Five full-height lockers, 1.5 wide."; lockers(k, 5, 1, True)
def locker_row_two(k): "Ten half-height lockers, 1.5 wide."; lockers(k, 5, 2, False)


def flag_pole(k):
    """Outdoor flag on a tapered pole, 9.2 high; the flag flies towards +x."""
    k.lathe([(.22, 0), (.22, .10), (.10, .13), (.068, .18), (.036, 9.0), (.012, 9.02), (.012, 9.06), (.06, 9.10), (.075, 9.15), (.05, 9.21), (0, 9.23)], (0, 0, 0), "pole", (20, 12, 7)[k.d])
    f = lambda u, v: (.05 + 2.1 * u - .05 * u * math.sin(v * 3), .13 * math.sin(u * 8.5 + v * .8) * u ** .6, 8.80 - v * 1.30 - .30 * u * u - .03 * math.sin(u * 7)); k.sheet(f, 24, 8, "a", .004, .5, None, 80); k.sheet(lambda u, v: (lambda q: (q[0], q[1], q[2]))(f(.002 + u * .996, .36 + v * .28)), 24, 2, "b", .010, .5, None, 80)
    if k.d < 2: rod(k, (.055, 0, 1.2), (.045, 0, 8.9), .004, "b", 1, 4); B(k, .04, .10, -.012, .012, 1.12, 1.30, "pole", .004)
    k.solid((.44, .44, .12), (0, 0, .06)); k.solid((.12, .12, 9), (0, 0, 4.5))


def lift_two_post(k):
    """Two-post car lift, posts 3.2 apart along y, arms at 1.72 (car floor 1.78), cross beam at 3.4."""
    for s in (-1, 1):
        y = s * 1.6; B(k, -.16, .16, *sorted((y - s * .02, y + s * .16)), .02, 3.42, "post", .008); B(k, -.16, -.10, *sorted((y - s * .14, y)), .02, 3.42, "post", .004); B(k, .10, .16, *sorted((y - s * .14, y)), .02, 3.42, "post", .004); B(k, -.35, .35, y - .28, y + .28, 0, .022, "steel", .003); B(k, -.095, .095, y - .12, y + .12, 1.35, 2.05, "steel", .008); B(k, -.13, .13, *sorted((y - s * .22, y - s * .10)), 1.62, 1.74, "steel", .008)
        for q in (-1, 1):
            k.tube([(q * .06, y - s * .18, 1.68), (q * 1.15, y - s * .85, 1.68)], .055, "steel", sides=(4, 4, 3)[k.d]); cyl(k, q * 1.15, y - s * .85, 1.64, 1.75, .065, "pad", 14)
            if k.d == 0: [k.lathe([(.022, .02), (.022, .05), (.010, .06)], (q * .29, y + b, 0), "steel", 6) for b in (-.22, .22)]
        if s > 0: B(k, -.13, .13, y + .16, y + .36, 1.10, 1.75, "pad", .012); B(k, -.05, .05, y - .16, y - .12, 1.30, 1.50, "pad", .004, 1)
    B(k, -.10, .10, -1.72, 1.72, 3.40, 3.54, "post", .008); k.solid((.4, .5, 3.45), (0, 1.6, 1.72)); k.solid((.4, .5, 3.45), (0, -1.6, 1.72)); k.solid((.2, 3.4, .14), (0, 0, 3.47))


def guitar_wall(k):
    """Guitar hanging on a wall hook, 1.0 long, middle of the body on z 0, back on y 0."""
    n = (36, 18, 9)[k.d]; o = [((.135 + .045 * -math.sin(a) + .028 * math.cos(2 * a)) * math.cos(a) * 1.15, .22 * math.sin(a)) for a in (2 * math.pi * i / n for i in range(n))]; k.prism(o, .085, (0, -.065, 0), (0, 0, 0), "body", .006, "y"); k.lathe([(.045, 0), (.045, .002)], (0, -.1075, .06), "neck", (18, 10, 6)[k.d], (90, 0, 0)); B(k, -.06, .06, -.118, -.107, -.10, -.075, "neck", .003, 1); B(k, -.026, .026, -.125, -.095, .10, .66, "neck", .006); k.prism([(-.03, .66), (.03, .66), (.042, .80), (-.042, .80)], .018, (0, -.10, 0), (0, 0, 0), "body", .003)
    if k.d == 0: [rod(k, (-.017 + i * .0068, -.128, -.088), (-.02 + i * .008, -.128, .70), .0012, "string", 0, 3) for i in range(6)]; [rod(k, (s * .034, -.10, .69 + i * .04), (s * .062, -.10, .69 + i * .04), .006, "string", 0, 5) for s in (-1, 1) for i in range(3)]
    k.tube([(0, 0, .72), (0, -.09, .70)], .008, "string"); B(k, -.03, .03, -.012, 0, .68, .78, "neck", .003, 1)


def pump_fuel(k):
    """Petrol pump with two hoses, .95 x .55 x 1.75, served from the front and the back."""
    B(k, -.50, .50, -.30, .30, 0, .10, "trim", .008); B(k, -.42, .42, -.24, .24, .10, 1.45, "body", .02); B(k, -.46, .46, -.27, .27, 1.45, 1.72, "band", .03)
    for s in (-1, 1):
        y = s * .24; B(k, -.34, .34, *sorted((y, y + s * .012)), 1.02, 1.38, "trim", .006); B(k, -.36, .36, *sorted((y, y + s * .010)), .20, .72, "band", .008, 1)
        for i in range(2): B(k, -.28, .06, *sorted((y + s * .010, y + s * .015)), 1.24 - i * .14, 1.33 - i * .14, "body", 0, 1)
        for i in range(3): B(k, .14, .28, *sorted((y + s * .010, y + s * .020)), 1.06 + i * .10, 1.13 + i * .10, "band", .003, 0)
        X = s * .43; B(k, *sorted((X, X + s * .05)), -.10, .10, .72, 1.02, "trim", .01); k.tube(fil(k, [(X + s * .05, -s * .02, .90), (X + s * .16, -s * .03, .72), (X + s * .19, -s * .04, .28), (X + s * .12, -s * .16, .20), (X + s * .05, -s * .20, .55), (X + s * .03, -s * .20, 1.38)], .10), .015, "trim"); B(k, *sorted((X + s * .03, X + s * .09)), -.03, .03, .84, 1.05, "band", .012, 1); k.tube([(X + s * .06, 0, .86), (X + s * .07, 0, .76), (X + s * .11, 0, .68)], .012, "trim")
    k.solid((1.0, .6, .10), (0, 0, .05)); k.solid((.95, .54, 1.62), (0, 0, .9))


def pump_fuel_old(k):
    """Old round-shouldered petrol pump with a globe and one hose, .55 x .45 x 2.05. The dial is on the front."""
    B(k, -.29, .29, -.24, .24, 0, .12, "trim", .01); k.prism([(-.25, .12), (.25, .12), (.27, 1.30), (.24, 1.46), (.14, 1.56), (-.14, 1.56), (-.24, 1.46), (-.27, 1.30)], .40, (0, 0, 0), (0, 0, 0), "body", .03); B(k, -.20, .20, -.212, -.198, .22, .82, "band", .012); cyl(k, 0, 0, 1.55, 1.62, .09, "trim", 16); k.lathe([(.07, 1.62), (.14, 1.68), (.185, 1.78), (.19, 1.86), (.15, 1.96), (.08, 2.02), (0, 2.04)], (0, 0, 0), "band", (22, 12, 7)[k.d])
    for s in (-1, 1): k.lathe([(.175, 0), (.175, .014), (.155, .018)], (0, s * .20, 1.22), "trim", (28, 14, 8)[k.d], (90 * -s, 0, 0)); k.lathe([(.150, .016), (.150, .019)], (0, s * .20, 1.22), "band", (24, 12, 8)[k.d], (90 * -s, 0, 0)); k.box((.012, .004, .12), (.025, s * .222, 1.25), (0, 24, 0), "trim", 0) if k.d < 2 else None
    k.tube(fil(k, [(.27, 0, 1.12), (.40, 0, 1.05), (.44, .02, .45), (.36, .06, .28), (.31, .08, .60), (.30, .06, .92)], .12), .016, "trim"); B(k, .26, .32, .02, .10, .82, 1.0, "trim", .008, 1); k.solid((.56, .46, 1.6), (0, 0, .8))


def machine_espresso(k):
    """Two-group coffee machine with cups on top, .78 x .52 x .56; the barista stands at the front."""
    S = "steel"; B(k, -.38, .38, -.24, .24, .05, .13, S, .008); B(k, -.38, .38, -.02, .24, .13, .44, "body", .02); B(k, -.39, .39, -.24, .24, .38, .47, S, .02); B(k, -.34, .34, -.23, -.03, .13, .136, "dark", 0)
    for x in (-.33, .33):
        for y in (-.18, .18): cyl(k, x, y, 0, .055, .022, "dark", 10)
    for x in (-.17, .17): cyl(k, x, -.13, .30, .39, .042, S, 18); cyl(k, x, -.13, .265, .30, .036, S, 16); k.tube([(x, -.17, .285), (x, -.33, .27)], .014, "dark"); [k.tube([(x + a, -.13, .27), (x + a, -.13, .235)], .006, S) for a in (-.012, .012)] if k.d == 0 else None; k.lathe([(.022, .136), (.032, .16), (.034, .19), (.030, .19), (.026, .145), (0, .143)], (x, -.13, 0), "cup", 12) if k.d < 2 else None; B(k, x - .06, x + .06, -.247, -.238, .405, .445, "dark", .003, 1)
    for s in (-1, 1): k.tube(fil(k, [(s * .33, -.20, .39), (s * .35, -.26, .33), (s * .34, -.27, .17)], .04), .006, S); k.lathe([(.022, 0), (.024, .02), (.018, .028)], (s * .33, -.24, .43), "dark", 10, (90, 0, 0)) if k.d < 2 else None
    k.lathe([(.032, 0), (.032, .003)], (0, -.241, .425), "cup", 16, (90, 0, 0)) if k.d < 2 else None
    for i in range(7):
        for j in range(2):
            if k.d < 2 and (i, j) != (3, 1): k.lathe([(.022, 0), (.034, .025), (.036, .06), (.032, .06), (.02, .008), (0, .006)] if k.d == 0 else [(.024, 0), (.036, .06)], (-.30 + i * .10, .02 + j * .11, .47), "cup", 10 if k.d == 0 else 5)
    if k.d == 2: B(k, -.33, .33, -.02, .17, .47, .53, "cup", 0)
    k.tube(fil(k, [(-.37, -.21, .47), (-.37, -.21, .53), (.37, -.21, .53), (.37, -.21, .47)], .02), .005, S); k.solid((.78, .5, .5), (0, 0, .25))


def washer(dry):
    def f(k):
        """Coin laundry machine, .70 x .75 x 1.10 (washer) or two-high dryer .75 x .8 x 1.95."""
        w, h = (.375, 1.95) if dry else (.35, 1.10); D = .375; B(k, -w, w, -D, D, .06, h, "body", .010); B(k, -w + .02, w - .02, -D + .03, D, 0, .06, "dark", 0)
        for zc, R in (((.56, .25), (1.42, .25)) if dry else ((.50, .215),)):
            n = (32, 16, 9)[k.d]; k.lathe([(R + .03, 0), (R + .03, .022), (R - .01, .034), (R - .025, .008), (R + .03, 0)], (0, -D, zc), "steel", n, (90, 0, 0)); k.lathe([(R - .02, .012), (R * .55, .030), (0, .036)] if not dry else [(R - .02, .012), (0, .014)], (0, -D, zc), "dark", n, (90, 0, 0)); B(k, R - .005, R + .045, -D - .055, -D - .02, zc - .06, zc + .06, "steel", .008, 1); B(k, -R - .05, -R + .0, -D - .035, -D, zc - .05, zc + .05, "steel", .004, 1)
            t = zc + R + .055; B(k, -w + .03, w - .03, -D - .008, -D + .002, t, t + .11, "band", .003); B(k, -w + .06, -.08, -D - .011, -D - .006, t + .03, t + .085, "dark", 0, 1); [k.lathe([(.014, 0), (.012, .010)], (.0 + i * .06, -D - .007, t + .055), "steel", 8, (90, 0, 0)) for i in range(3)] if k.d == 0 else None; B(k, w - .12, w - .05, -D - .05, -D - .006, t + .015, t + .10, "steel", .006, 1)
        if not dry: B(k, -w + .01, w - .01, -D + .01, D - .01, h, h + .025, "body", .008)
        k.solid((2 * w, 2 * D, h), (0, 0, h / 2))
    return f


def rail_wetsuit(k):
    """Hire rail with seven wetsuits on hangers, 1.8 x .6 x 1.75."""
    for s in (-1, 1): k.tube(fil(k, [(s * .86, -.28, .03), (s * .86, -.03, .10), (s * .86, 0, 1.72)], .05), .017, "frame"); k.tube([(s * .86, .0, .12), (s * .86, .28, .03)], .017, "frame"); [cyl(k, s * .86, y, 0, .035, .022, "dark", 8, 1) for y in (-.28, .28)]
    rod(k, (-.90, 0, 1.72), (.90, 0, 1.72), .017, "frame"); rod(k, (-.86, 0, .18), (.86, 0, .18), .012, "frame"); r = random.Random(6)
    for i in range(7):
        x = -.69 + i * .23; m = "suit" if i % 3 else "band"; t = r.uniform(-.12, .12); q = lambda yy, zz: (x + yy * t, yy, zz)
        k.tube([q(0, 1.74), q(0, 1.62), q(-.20, 1.54)], .005, "frame", sides=(5, 3, 3)[k.d]) if k.d < 2 else None; rod(k, q(-.20, 1.54), q(.20, 1.54), .006, "frame", 0, 5)
        body = lambda u, v: (lambda w: (x + (u - .5) * 2 * w * t + .014 * math.sin(v * 7 + i), (u - .5) * 2 * w, 1.58 - v * .72 - .05 * abs(u - .5) * 2 * (1 - v)))(.22 - .055 * math.sin(math.pi * min(1, v * 1.15))); k.sheet(body, 6, 8, m, .055, .5)
        for s in (-1, 1): k.tube([q(s * .10, .90), q(s * .11, .62), q(s * .10, .30 + .02 * (i % 3))], [.058, .046, .036], m, sides=(8, 5, 3)[k.d], flat=.55); k.tube([q(s * .205, 1.52), q(s * .25, 1.28), q(s * .235, 1.02)], [.045, .038, .030], m, sides=(8, 5, 3)[k.d], flat=.6)
        B(k, x - .036, x + .036, -.05, .05, 1.28, 1.36, "band" if m == "suit" else "suit", .004, 1)
    k.solid((1.8, .56, 1.75), (0, 0, .875))


def linen_shelf(w, d, h, n):
    """Open timber linen shelf with folded towels and sheets, back on y 0. shelf_linen_door is the swinging one of the motel laundry: 1.3 x .32 x 2.3."""
    def f(k):
        W = "wood"; H = w / 2; sp = (h - .06) / n
        for s in (-1, 1): B(k, *sorted((s * H, s * (H - .024))), -d, 0, 0, h, W, .003)
        B(k, -H + .02, H - .02, -.014, 0, 0, h, W, 0)
        for i in range(n + 1): z = .06 + i * sp - (.0 if i < n else .002); B(k, -H + .02, H - .02, -d + .005, -.01, z - .022, z, W, .003)
        r = random.Random(8)
        for i in range(n):
            z = .06 + i * sp; x = -H + .04
            while x < H - .29:
                wd = min(r.choice((.26, .30, .36)), H - .03 - x); q = r.randint(3, max(3, int((sp - .08) / .048))); m = "abc"[r.randrange(3)]
                if k.d == 2: B(k, x, x + wd, -d + .04, -.03, z, z + q * .048, m, 0)
                else: [B(k, x + r.uniform(0, .008), x + wd - r.uniform(0, .008), -d + .035 + r.uniform(0, .015), -.03, z + j * .048, z + j * .048 + .047, m, .016 if k.d == 0 and j == q - 1 else 0) for j in range(q)]
                x += wd + .02
        k.solid((w, d, h), (0, -d / 2, h / 2))
    return f


def clothes_line(k):
    """Washing line between two posts, 4.0 long, 1.95 high, with sheets, towels and pegs."""
    for s in (-1, 1): k.tube([(s * 1.95, 0, 0), (s * 1.95, 0, 1.95)], .030, "post"); B(k, s * 1.95 - .03, s * 1.95 + .03, -.55, .55, 1.86, 1.92, "post", .006); k.tube([(s * 1.95, 0, 1.40), (s * 1.95, -.42, 1.86)], .014, "post"); k.tube([(s * 1.95, 0, 1.40), (s * 1.95, .42, 1.86)], .014, "post")
    sag = lambda x: 1.89 - .07 * (1 - (x / 1.95) ** 2)
    for y in (-.48, 0, .48): k.tube([(-1.95 + 3.9 * i / 8, y, sag(-1.95 + 3.9 * i / 8)) for i in range(9)], .0035, "peg", sides=(4, 3, 3)[k.d])
    for y, x0, w, h, m, ph in ((-.48, -1.6, 1.5, 1.25, "a", 0), (-.48, .15, .7, .95, "b", 1), (-.48, 1.0, .55, .8, "a", 2), (0, -1.3, .6, .9, "b", 3), (0, -.5, 1.6, 1.15, "a", 4), (.48, -1.7, .5, .7, "b", 5), (.48, -.9, .5, .75, "a", 6), (.48, .2, 1.3, 1.2, "b", 7)):
        k.sheet(lambda u, v: (x0 + u * w, y + .05 * v * math.sin(u * 9 + ph) + .10 * v * v * math.sin(ph * 1.7 + u), sag(x0 + u * w) - v * h - .015 * math.sin(u * math.pi) * v), max(4, int(w * 10)), 8, m, .004, .5, None, 80)
        if k.d == 0: [B(k, x0 + q * w - .006, x0 + q * w + .006, y - .010, y + .010, sag(x0 + q * w) - .045, sag(x0 + q * w) + .025, "peg", 0) for q in (.04, .5, .96)]
    for s in (-1, 1): k.solid((.08, .08, 1.95), (s * 1.95, 0, .975))


STEELS = dict(turq="metal_grey metal_turq", black="metal_grey metal_black", navy="metal_black metal_navy", sand="metal_grey metal_sand")
make("bench_waiting_beam_four", bench_beam_four, skins("frame seat", **STEELS), surface="metal")
make("locker_row", locker_row, skins("body trim door", grey="metal_grey plastic_black metal_navy", red="metal_grey plastic_black metal_red", green="metal_sand plastic_black metal_green", white="metal_white plastic_black metal_sky"), surface="metal")
make("locker_row_two", locker_row_two, skins("body trim door", sand="metal_sand plastic_black metal_white", grey="metal_grey plastic_black metal_sky", turq="metal_white plastic_black metal_turq", butter="metal_grey plastic_black metal_butter"), surface="metal")
make("flag_pole", flag_pole, skins("pole a b", navy="plastic_white canvas_navy canvas_white", red="plastic_white canvas_red canvas_white", green="plastic_white canvas_green canvas_butter", turq="plastic_grey canvas_turq canvas_sand"), surface="metal")
make("lift_two_post", lift_two_post, skins("post steel pad", red="metal_red metal_grey plastic_black", navy="metal_navy metal_grey plastic_black", butter="metal_butter metal_grey plastic_black"), surface="metal")
make("guitar_wall", guitar_wall, skins("body neck string", teak="wood_teak wood_dark metal_grey", pale="wood_pale wood_dark metal_grey", black="plastic_black wood_dark metal_grey", red="plastic_red wood_dark metal_grey"))
make("pump_fuel", pump_fuel, skins("body band trim", red="plastic_white plastic_red plastic_black", turq="plastic_white plastic_turq plastic_black", navy="plastic_grey plastic_navy plastic_black"), surface="metal")
make("pump_fuel_old", pump_fuel_old, skins("body band trim", red="metal_red plastic_white metal_black", turq="metal_turq plastic_white metal_black", butter="metal_butter plastic_white metal_black"), surface="metal")
make("machine_espresso", machine_espresso, skins("body steel dark cup", red="plastic_red plastic_grey plastic_black plastic_white", turq="plastic_turq plastic_grey plastic_black plastic_white", black="metal_black plastic_grey plastic_black plastic_white"), surface="metal")
for n, d in (("machine_washer", False), ("machine_dryer", True)): make(n, washer(d), skins("body steel dark band", white="plastic_white plastic_grey plastic_black plastic_turq", sand="plastic_sand plastic_grey plastic_black plastic_coral", grey="plastic_grey metal_grey plastic_black plastic_navy"), surface="metal")
make("rail_wetsuit", rail_wetsuit, skins("frame dark suit band", black="metal_grey plastic_black canvas_black canvas_turq", navy="metal_white plastic_black canvas_navy canvas_coral"), surface="metal")
for n, q in (("shelf_linen", (1.2, .42, 1.9, 5)), ("shelf_linen_door", (1.3, .32, 2.3, 6))): make(n, linen_shelf(*q), skins("wood a b c", pale="wood_pale canvas_white canvas_foam canvas_coral", white="paint_white canvas_white canvas_turq canvas_butter", teak="wood_teak canvas_white canvas_navy canvas_sand"))
make("clothes_line", clothes_line, skins("post a b peg", white="metal_white canvas_white canvas_turq wood_pale", grey="wood_grey canvas_white canvas_coral wood_pale", green="metal_green canvas_white canvas_butter wood_teak"))


# ---------------------------------------------------------------- fourth set: bank, library, shops, club, garage, car wash
def stanchion(k):
    """Queue post with a rope running 1.9 m towards +x, 1.0 high; put the next one 1.9 further on."""
    k.lathe([(.17, 0), (.175, .008), (.165, .022), (.05, .045), (.026, .07), (.023, .90), (.034, .915), (.034, .945), (.022, .955), (.034, .985), (.026, 1.01), (0, 1.02)], (0, 0, 0), "brass", (22, 12, 7)[k.d]); n = (18, 9, 4)[k.d]
    k.tube([(.03 + 1.84 * i / n, 0, .925 - .26 * (1 - (2 * i / n - 1) ** 2)) for i in range(n + 1)], .017, "rope", sides=(8, 5, 3)[k.d]); [k.lathe([(.022, 0), (.024, .05), (.020, .055)], (x, 0, .925), "brass", 8, (0, t, 0)) for x, t in ((.02, 118), (1.88, 242))] if k.d == 0 else None
    k.solid((.32, .32, .05), (0, 0, .025)); k.solid((.08, .08, 1.0), (0, 0, .5))


def boxes_deposit(k):
    """Wall of safe-deposit boxes in five sizes, 1.4 x .30 x 2.5, back on y 0."""
    B(k, -.70, .70, -.28, 0, 0, 2.5, "case", 0); z = .10
    for h, n, rows in ((.40, 2, 1), (.27, 3, 2), (.17, 4, 4), (.115, 5, 6)):
        for r in range(rows):
            w = 1.34 / n
            for i in range(n):
                x = -.67 + i * w; B(k, x + .005, x + w - .005, -.295, -.279, z + .005, z + h - .005, "door", .002 if k.d == 0 and h > .2 else 0, 2 if h > .15 or (i + r) % 2 == 0 else 1)
                if k.d < 2: B(k, x + w - .095, x + w - .045, -.301, -.294, z + h / 2 - .022, z + h / 2 + .022, "lock", 0, 1); B(k, x + .04, x + .10, -.2975, -.2945, z + h / 2 - .012, z + h / 2 + .012, "lock", 0, 0)
            z += h
    B(k, -.70, .70, -.31, 0, 2.44, 2.5, "case", .004); k.solid((1.4, .3, 2.5), (0, -.15, 1.25))


def desk_bank_writing(k):
    """Customers' standing desk of a bank hall: stone top on two bronze pedestals, glass pigeonholes and pens, 1.8 x .7 x 1.3."""
    B(k, -.90, .90, -.35, .35, 1.0, 1.06, "top", .012); B(k, -.84, .84, -.29, .29, .965, 1.0, "metal", .006)
    for s in (-1, 1): B(k, s * .62 - .09, s * .62 + .09, -.24, .24, .10, .97, "metal", .010); B(k, s * .62 - .13, s * .62 + .13, -.28, .28, 0, .10, "metal", .014); B(k, s * .62 - .065, s * .62 + .065, -.248, .248, .20, .86, "top", .008, 1)
    B(k, -.55, .55, -.03, .03, .16, .24, "metal", .008); B(k, -.86, .86, -.012, .012, 1.06, 1.30, "metal", .004)
    for s in (-1, 1):
        B(k, -.80, .80, *sorted((s * .012, s * .07)), 1.06, 1.075, "metal", 0, 1)
        for i in range(5): x = -.72 + i * .36; B(k, x - .10, x + .10, *sorted((s * .016, s * .045)), 1.075, 1.20 + (i % 2) * .03, "paper", 0, 1); B(k, x + .16, x + .17, *sorted((s * .012, s * .07)), 1.06, 1.26, "metal", 0, 0)
        for x in (-.45, .45): k.lathe([(.03, 0), (.026, .015), (.010, .02)], (x, s * .24, 1.06), "metal", 10) if k.d < 2 else None; rod(k, (x, s * .24, 1.07), (x + .06, s * .21, 1.19), .005, "paper", 0, 6)
    k.solid((1.8, .7, .08), (0, 0, 1.02)); k.solid((1.5, .54, 1.0), (0, 0, .5))


def gate_speed(k):
    """Pedestal of an office entry gate with its glass wing, 1.3 long (x) x .24 x 1.0; wing towards -y, .34 m."""
    k.prism([(-.65, 0), (.65, 0), (.65, .86), (.58, .99), (-.58, .99), (-.65, .86)], .20, (0, 0, 0), (0, 0, 0), "case", .02); B(k, -.60, .60, -.106, .106, .12, .84, "dark", .004); B(k, -.62, .62, -.085, .085, .985, .996, "dark", .004)
    for s in (-1, 1): k.box((.12, .12, .006), (s * .50, 0, .998), (0, 0, 0), "lamp", .002); B(k, s * .651 - .003, s * .651 + .003, -.03, .03, .45, .75, "lamp", 0, 1)
    B(k, -.012, .012, -.44, -.10, .28, .31, "case", .003); B(k, -.006, .006, -.44, -.10, .31, .92, "glass", .002); B(k, -.03, .03, -.12, .0, .26, .94, "case", .006, 1); k.solid((1.3, .24, 1.0), (0, 0, .5))


def board_tools(k):
    """Shop board with tools for sale, 1.8 x 1.7, lower edge .9, back on y 0."""
    B(k, -.90, .90, -.02, 0, .90, 2.60, "board", 0)
    for z in (.88, 2.58): B(k, -.92, .92, -.035, 0, z, z + .04, "frame", .004)
    for s in (-1, 1): B(k, *sorted((s * .92, s * .88)), -.035, 0, .90, 2.60, "frame", .004)
    y = -.035
    for i in range(6): x = -.74 + i * .11; h = .34 - i * .035; rod(k, (x, y, 2.42 - h), (x, y, 2.42), .009, "steel"); B(k, x - .024, x + .024, y - .010, y + .008, 2.40, 2.45, "steel", .003, 1); B(k, x - .019, x + .019, y - .010, y + .008, 2.40 - h, 2.44 - h, "steel", .003, 1)
    for i in range(4): x = .02 + i * .12; rod(k, (x, y - .005, 2.02), (x, y - .005, 2.30), .014, "grip"); rod(k, (x, y - .005, 2.30), (x, y - .005, 2.38), .010, "steel", 1); B(k, x - .055, x + .055, y - .025, y + .010, 2.36, 2.41, "steel", .008)
    for i in range(3): x = .56 + i * .13; rod(k, (x, y, 2.05), (x, y, 2.17), .016, "grip"); rod(k, (x, y, 2.17), (x, y, 2.42 - i * .04), .005, "steel", 1, 6)
    for i in range(3): z = 1.72 - i * .24; k.prism([(-.80, z), (-.32, z - .03), (-.32, z - .06), (-.80, z - .15)], .004, (0, y, 0), (0, 0, 0), "steel", 0); B(k, -.86, -.74, y - .014, y + .014, z - .15, z + .02, "grip", .012)
    for i in range(5): x = -.16 + i * .13; [k.tube([(x + q * .012, y, 1.62), (x + q * .035, y, 1.50), (x + q * .025, y, 1.38)], .010, "grip", sides=(7, 5, 3)[k.d]) for q in (-1, 1)]; B(k, x - .022, x + .022, y - .010, y + .010, 1.62, 1.70, "steel", .005, 1)
    for i in range(2): x = .62; z = 1.40 + i * .0 - i * .34; B(k, x - .16, x + .16, y - .05, y + .01, z, z + .24, "grip" if i else "steel", .02); k.lathe([(.07, 0), (.07, .03)], (x, y - .05, z + .12), "frame", 14, (90, 0, 0)) if k.d < 2 else None
    for i in range(3): x = -.10 + i * .20; k.lathe([(.055, -.02), (.09, -.02), (.09, .02), (.055, .02), (.055, -.02)], (x, y - .01, 1.12), "grip" if i % 2 else "steel", (18, 10, 6)[k.d], (90, 0, 0))
    k.solid((1.84, .08, 1.74), (0, -.04, 1.75))


def mirror_barber(k):
    """Barber's place: framed mirror with a lamp bar, shelf with bottles and combs, 1.24 wide, shelf at .85, back on y 0."""
    B(k, -.62, .62, -.40, 0, .82, .86, "wood", .008); B(k, -.58, .58, -.34, -.02, .64, .82, "wood", .004); drawer(k, -.56, -.01, .655, .81, -.34, "wood", "steel", "knob"); drawer(k, .01, .56, .655, .81, -.34, "wood", "steel", "knob"); B(k, -.62, .62, -.045, 0, 1.05, 2.22, "wood", .010); B(k, -.55, .55, -.049, -.044, 1.12, 2.15, "steel", 0); B(k, -.40, .40, -.10, -.045, 2.25, 2.31, "lamp", .012); B(k, -.05, .05, -.06, 0, 2.20, 2.27, "wood", .003, 1)
    for i, (x, r, h) in enumerate(((-.50, .028, .17), (-.42, .025, .21), (-.35, .03, .14), (.30, .026, .20), (.38, .03, .16))): k.lathe([(r, 0), (r, h * .65), (r * .4, h * .8), (r * .4, h)], (x, -.12, .86), ("lamp", "wood", "steel")[i % 3], (12, 7, 5)[k.d])
    k.lathe([(.04, 0), (.045, .10), (.040, .10), (.036, .01), (0, .008)], (.48, -.14, .86), "steel", 12) if k.d < 2 else None; [rod(k, (.48 + a, -.14, .87), (.48 + a * 2, -.14 + a, 1.02), .004, "wood", 0, 5) for a in (-.02, 0, .02)]; k.cushion((.24, .16, .05), (-.05, -.20, .885), (0, 0, 8), "lamp", .3) if k.d < 2 else None; k.solid((1.24, .4, .24), (0, -.2, .75)); k.solid((1.24, .06, 1.3), (0, -.03, 1.6))


def clock_street(k):
    """Four-faced street clock on a cast column, 5.3 high. Dials .58 across, middle at 4.45."""
    n = (24, 12, 8)[k.d]; k.lathe([(.36, 0), (.36, .14), (.30, .20), (.27, .62), (.32, .68), (.32, .74), (.16, .84), (.13, 1.0), (.10, 3.30), (.15, 3.36), (.15, 3.42), (.10, 3.48), (.12, 3.70), (.26, 3.92), (.30, 3.96)], (0, 0, 0), "cast", n); B(k, -.36, .36, -.36, .36, 3.96, 4.02, "cast", .012); B(k, -.33, .33, -.33, .33, 4.02, 4.88, "cast", .02); B(k, -.39, .39, -.39, .39, 4.88, 4.95, "cast", .014); k.lathe([(.38, 4.95), (.30, 5.03), (.12, 5.12), (.05, 5.18), (.065, 5.24), (0, 5.32)], (0, 0, 0), "cast", n)
    for a in range(4):
        R = Matrix.Rotation(math.pi / 2 * a, 3, "Z"); P = lambda x, y, z: tuple(R @ Vector((x, y, z))); t = (90, 0, 90 * a); k.lathe([(.315, 0), (.315, .03), (.288, .034), (.286, .008), (.315, 0)], P(0, -.33, 4.45), "gold", (32, 16, 9)[k.d], t); k.lathe([(.288, 0), (.288, .012), (0, .012)], P(0, -.33, 4.45), "dial", (28, 14, 9)[k.d], t)
        if k.d < 2:
            for i in range(12 if k.d == 0 else 4): g = math.pi * 2 * i / (12 if k.d == 0 else 4); k.box((.014, .004, .05), P(.235 * math.sin(g), -.345, 4.45 + .235 * math.cos(g)), (0, math.degrees(g), 90 * a) if a == 0 else tuple(math.degrees(q) for q in (Matrix.Rotation(math.pi / 2 * a, 3, "Z") @ Matrix.Rotation(g, 3, "Y")).to_euler()), "cast", 0)
            for g, l, w in ((-1.05, .15, .022), (.95, .22, .015)): k.box((w, .005, l), P(l * .42 * math.sin(g), -.349, 4.45 + l * .42 * math.cos(g)), tuple(math.degrees(q) for q in (Matrix.Rotation(math.pi / 2 * a, 3, "Z") @ Matrix.Rotation(g, 3, "Y")).to_euler()), "cast", 0)
    k.solid((.62, .62, .8), (0, 0, .4)); k.solid((.26, .26, 3.3), (0, 0, 2.2)); k.solid((.7, .7, 1.0), (0, 0, 4.45))


def table_books_display(k):
    """Bookshop table with stacks and standing books, 1.4 x 1.0."""
    W = "wood"; B(k, -.70, .70, -.50, .50, .70, .74, W, .008); B(k, -.62, .62, -.42, .42, .60, .70, W, .003); B(k, -.60, .60, -.40, .40, .20, .23, W, .004)
    for x in (-.60, .60):
        for y in (-.40, .40): B(k, x - .035, x + .035, y - .035, y + .035, 0, .70, W, .006)
    r = random.Random(12)
    for i in range(5):
        for j in range(3):
            n = r.randint(1, 6); x, y = -.54 + i * .27, -.32 + j * .32; m = "abc"[(i + j * 2) % 3]
            if k.d == 2: B(k, x - .09, x + .09, y - .13, y + .13, .74, .74 + n * .028, m, 0); continue
            for q in range(n): B(k, x - .085, x + .085, y - .125, y + .125, .74 + q * .028, .767 + q * .028, m, 0, 1, (0, 0, r.uniform(-5, 5)))
            if j == 2 and i % 2 == 0: k.box((.15, .02, .22), (x, y + .02, .74 + n * .028 + .11), (-14, 0, 0), "abc"[(i + 1) % 3], .002)
    for i in range(4): B(k, -.52 + i * .28, -.30 + i * .28, -.30, .22, .23, .23 + .06 * (1 + i % 3), "abc"[i % 3], 0, 1)
    k.solid((1.4, 1.0, .16), (0, 0, .67)); k.solid((1.26, .86, .6), (0, 0, .3))


def table_reading(k):
    """Library table for ten, 3.5 x 1.1 x .78, long side along x."""
    W = "wood"; B(k, -1.75, 1.75, -.55, .55, .735, .78, W, .010); B(k, -1.68, 1.68, -.48, .48, .64, .735, W, .004); B(k, -1.55, 1.55, -.36, .36, .7795, .7815, "inlay", 0)
    for x in (-1.52, 0, 1.52):
        for y in (-.36, .36): k.lathe([(.045, 0), (.05, .02), (.035, .06), (.055, .14), (.06, .30), (.04, .50), (.055, .55), (.055, .64)], (x, y, 0), W, (16, 9, 6)[k.d])
        B(k, x - .03, x + .03, -.33, .33, .10, .15, W, .006, 1)
    B(k, -1.50, 1.50, -.025, .025, .105, .145, W, .006); k.solid((3.5, 1.1, .14), (0, 0, .71)); [k.solid((.12, .84, .64), (x, 0, .32)) for x in (-1.52, 0, 1.52)]


def speaker_stack(k):
    """Club loudspeaker stack, .95 x .7 x 2.1."""
    for z0, z1, w, d in ((0, .80, .95, .70), (.81, 1.50, .95, .66), (1.51, 2.10, .80, .56)):
        B(k, -w / 2, w / 2, -d / 2, d / 2, z0, z1, "case", .015); c = (z0 + z1) / 2; R = min(z1 - z0, w) * .38; k.lathe([(R + .02, 0), (R + .02, .014), (R, .016), (R * .86, .004), (R * .4, -.03), (R * .3, -.01), (0, -.004)], (0, -d / 2 - .001, c), "cone", (28, 14, 8)[k.d], (90, 0, 0)) if z0 < 1.5 else [k.lathe([(r + .012, 0), (r + .012, .012), (r * .8, .004), (r * .3, -.0), (0, .004)], (x, -d / 2 - .001, z), "cone", (20, 10, 6)[k.d], (90, 0, 0)) for x, z, r in ((-.18, 1.80, .15), (.20, 1.88, .09), (.20, 1.68, .06))]
        for s in (-1, 1): B(k, *sorted((s * w / 2, s * (w / 2 + .006))), -.08, .08, c - .03, c + .03, "steel", .002, 1); [B(k, *sorted((s * (w / 2 + .004), s * (w / 2 - .035))), *sorted((q * (d / 2 + .004), q * (d / 2 - .035))), z - .02, z + .02, "steel", .003, 0) for q in (-1, 1) for z in (z0 + .02, z1 - .02)]
    k.solid((.95, .7, 1.5), (0, 0, .75)); k.solid((.8, .56, .6), (0, 0, 1.8))


def desk_music(k):
    """Disc jockey's desk with two decks, mixer and lights, 2.0 x .75 x 1.05; the audience is at the front, the player behind (+y)."""
    B(k, -1.0, 1.0, -.375, -.33, 0, 1.05, "case", .008); B(k, -1.0, 1.0, -.33, .375, .86, .90, "case", .006); [B(k, *sorted((s * 1.0, s * .96)), -.33, .375, 0, .90, "case", .004) for s in (-1, 1)]; B(k, -.96, .96, -.33, .30, .30, .33, "case", 0, 1); B(k, -.94, .94, -.381, -.374, .46, .52, "glow", 0); [B(k, -.94 + i * .19, -.92 + i * .19, -.379, -.374, .10, .96, "steel", 0, 1) for i in range(11)]
    for s in (-1, 1): B(k, s * .58 - .23, s * .58 + .23, -.18, .19, .90, .96, "steel", .008); k.lathe([(.155, .96), (.158, .972), (.15, .978), (.04, .978), (.006, .982), (.004, .995), (0, .996)], (s * .58 - .04, 0, 0), "case", (30, 15, 8)[k.d]); k.tube([(s * .58 + .17, .13, .97), (s * .58 + .17, .13, 1.0), (s * .58 + .14, -.05, .995), (s * .58 + .06, -.09, .985)], .006, "steel", sides=(6, 4, 3)[k.d])
    B(k, -.17, .17, -.18, .20, .90, .985, "case", .006)
    if k.d == 0: [k.lathe([(.011, 0), (.010, .014), (0, .015)], (-.12 + i * .048, .02 + j * .05, .985), "steel" if (i + j) % 3 else "glow", 8) for i in range(6) for j in range(3)]; [B(k, x - .009, x + .009, y - .006, y + .006, .985, 1.0, "steel", .002) for x, y in ((-.10, -.10), (-.03, -.06), (.04, -.12), (.10, -.08))]
    k.solid((2.0, .75, .16), (0, 0, .85)); k.solid((2.0, .06, 1.05), (0, -.35, .52))


def rack_tyres(k):
    """Workshop rack with three rows of car tyres, 3.2 x .55 x 2.6, back on y 0."""
    for x in (-1.57, 0, 1.57):
        for y in (-.51, -.04): B(k, x - .025, x + .025, y - .025, y + .025, 0, 2.55, "frame", .003)
        for z in (.12, .97, 1.82): B(k, x - .02, x + .02, -.51, -.04, z - .06, z - .02, "frame", 0, 1)
    for i, z in enumerate((.12, .97, 1.82)):
        for y in (-.43, -.12): rod(k, (-1.57, y, z), (1.57, y, z), .022, "frame", 2, 8)
        for j in range(14):
            if (i, j) in ((1, 9), (2, 3), (2, 4), (2, 12)): continue
            x = -1.45 + j * .223; R = .325; k.lathe([(.20, -.085), (R - .03, -.098), (R, -.07), (R, .07), (R - .03, .098), (.20, .085), (.20, -.085)] if k.d == 0 else [(.20, -.09), (R, -.09), (R, .09), (.20, .09), (.20, -.09)], (x, -.275, z + .022 + math.sqrt(R * R - .155 ** 2)), "tyre", (15, 9, 6)[k.d], (0, 90, 0))
    k.solid((3.2, .56, 2.55), (0, -.28, 1.275))


def carwash_brushes(k):
    """Arch of a car wash: two upright brushes and one across, 4.6 wide (x), 3.95 high, 1.0 deep."""
    for s in (-1, 1): B(k, s * 2.21 - .09, s * 2.21 + .09, -.45, -.27, 0, 3.78, "frame", .008); B(k, s * 2.21 - .16, s * 2.21 + .16, -.52, -.20, 0, .025, "frame", .003, 1)
    B(k, -2.30, 2.30, -.48, -.24, 3.75, 3.95, "frame", .010)
    def brush(a, b, r0, m):
        d = Vector(b) - Vector(a); n = (26, 12, 4)[k.d]; pts = [Vector(a) + d * i / n for i in range(n + 1)]; k.tube(pts, [r0 * (1 if i % 2 else .82) * (.75 if i in (0, n) else 1) for i in range(n + 1)], m, sides=(18, 10, 6)[k.d]); u = d.normalized(); rod(k, Vector(a) - u * .16, Vector(b) + u * .16, .045, "steel")
    for s in (-1, 1): brush((s * 1.75, .10, .30), (s * 1.75, .10, 3.15), .34, "a"); [k.tube([(s * 2.21, -.36, z), (s * 1.75, .10, z)], .04, "steel", sides=(6, 5, 4)[k.d]) for z in (.16, 3.30)]
    brush((-1.55, .10, 3.35), (1.55, .10, 3.35), .28, "b"); [k.tube([(s * 1.68, .10, 3.35), (s * 1.95, -.30, 3.78)], .035, "steel", sides=(6, 5, 4)[k.d]) for s in (-1, 1)]
    for s in (-1, 1): k.solid((.2, .3, 3.8), (s * 2.21, -.33, 1.9)); k.solid((.5, .5, 3.0), (s * 1.80, .10, 1.75))
    k.solid((4.6, .3, .2), (0, -.36, 3.85))


make("stanchion_rope", stanchion, skins("brass rope", red="metal_butter canvas_red", navy="plastic_grey canvas_navy", green="metal_butter canvas_green"), surface="metal")
make("boxes_deposit", boxes_deposit, skins("case door lock", grey="plastic_black plastic_grey metal_butter", sand="plastic_black plastic_sand metal_grey"), surface="metal")
make("desk_bank_writing", desk_bank_writing, skins("top metal paper", black="plastic_black metal_black paint_white", green="plastic_green metal_black paint_white", sand="plastic_sand metal_black paint_white"))
make("gate_speed", gate_speed, skins("case dark lamp glass", grey="plastic_grey plastic_black plastic_foam plastic_sky", white="plastic_white plastic_black plastic_foam plastic_sky"), surface="metal")
make("board_tools", board_tools, skins("board frame steel grip", teak="weave_natural wood_teak metal_grey plastic_red", white="plastic_white wood_dark metal_grey plastic_green"))
make("mirror_barber", mirror_barber, skins("wood steel lamp", dark="wood_dark plastic_grey plastic_white", teak="wood_teak plastic_grey plastic_white", black="plastic_black plastic_grey plastic_white"))
make("clock_street", clock_street, skins("cast dial gold", black="plastic_black plastic_white metal_butter", green="plastic_green plastic_white metal_butter", navy="plastic_navy plastic_white metal_butter"), surface="metal")
make("table_books_display", table_books_display, skins("wood a b c", dark="wood_dark canvas_red canvas_navy canvas_sand", teak="wood_teak canvas_turq canvas_coral canvas_grey", pale="wood_pale canvas_green canvas_butter canvas_navy"))
make("table_reading", table_reading, skins("wood inlay", teak="wood_teak plastic_green", dark="wood_dark plastic_green", pale="wood_pale plastic_red"))
make("speaker_stack", speaker_stack, skins("case cone steel", black="plastic_black metal_grey metal_black", red="plastic_black plastic_red metal_grey"))
make("desk_music", desk_music, skins("case steel glow", black="plastic_black metal_grey plastic_sky", white="plastic_white metal_grey plastic_coral"))
make("rack_tyres", rack_tyres, skins("frame tyre", grey="metal_grey plastic_black", red="metal_red plastic_black", navy="metal_navy plastic_black"), surface="metal")
make("carwash_brushes", carwash_brushes, skins("frame steel a b", red="plastic_white metal_grey canvas_red canvas_navy", navy="plastic_white metal_grey canvas_navy canvas_sky", green="plastic_grey metal_black canvas_green canvas_butter"), surface="metal")


# ---------------------------------------------------------------- fifth set: machines and shop floor
def hand_wheel(k, at, r, m, turn, spokes=3, bar=.010):
    """Hand wheel lying in the plane given by turn (0,0,0 = level)."""
    R = Euler([math.radians(a) for a in turn]).to_matrix(); c = Vector(at); n = (18, 10, 6)[k.d]; P = lambda a, q: tuple(c + R @ Vector((q * math.cos(a), q * math.sin(a), 0))); k.tube([P(2 * math.pi * i / n, r) for i in range(n)], bar, m, closed=True, sides=(6, 4, 3)[k.d])
    if k.d < 2: [k.tube([tuple(c), P(2 * math.pi * i / spokes + .4, r)], bar * .8, m, sides=(6, 4, 3)[k.d]) for i in range(spokes)]


def machine_lathe(k):
    """Centre lathe, 2.85 x .85 x 1.55 with lamp. The operator stands at the front."""
    G, L, S, K = "body", "light", "steel", "dark"
    B(k, -1.33, -.47, -.27, .27, 0, .08, K, .004); B(k, .69, 1.33, -.27, .27, 0, .08, K, .004); B(k, -1.30, -.50, -.30, .30, .08, .82, G, .02); B(k, .72, 1.30, -.30, .30, .08, .82, G, .02); B(k, -.62, 1.32, -.17, .17, .78, .985, G, .012); B(k, -1.30, -.50, -.30, .30, .80, 1.42, G, .03); B(k, -1.44, -1.29, -.27, .27, .28, 1.44, L, .03); B(k, -1.24, -.56, -.25, .25, 1.41, 1.49, L, .02); B(k, -.82, -.54, -.308, -.298, 1.18, 1.32, L, .002, 1)
    k.prism([(.80, .985), (1.12, .985), (1.07, 1.20), (.86, 1.20)], .20, (0, 0, 0), (0, 0, 0), G, .015); disc(k, .955, 0, 1.22, .085, .35, G, "x", 18); B(k, -.50, 1.30, .37, .385, .66, 1.50, G, .003); B(k, -.50, 1.30, .27, .385, 1.50, 1.52, G, .003, 1); B(k, .02, .50, -.36, -.18, .66, .985, G, .02)
    B(k, -.50, .72, -.42, .37, .60, .63, S, .003); B(k, -.50, .72, -.42, -.405, .60, .68, S, .002, 1); [B(k, -.50, 1.31, y - .03, y + .03, .985, 1.005, S, .003, 1) for y in (-.115, .115)]; B(k, 0, .46, -.25, .22, 1.0, 1.055, S, .010); B(k, .11, .35, -.21, .14, 1.05, 1.10, S, .008); B(k, .17, .30, -.17, -.04, 1.10, 1.21, S, .008)
    disc(k, -.44, 0, 1.22, .145, .12, S, "x", 26); [k.box((.05, .035, .09), (-.365, .08 * math.cos(a), 1.22 + .08 * math.sin(a)), (math.degrees(a) - 90, 0, 0), S, .004) for a in (.5, 2.59, 4.69)] if k.d < 2 else None; rod(k, (-.40, 0, 1.22), (.70, 0, 1.22), .034, S, 2, 14); [rod(k, (-.50, -.235, z), (1.25, -.235, z), .014, S, 1) for z in (.72, .80)]
    hand_wheel(k, (.13, -.41, .83), .10, S, (90, 0, 0)); hand_wheel(k, (.23, -.32, 1.075), .055, S, (90, 0, 0), 3, .007) if k.d < 2 else None; hand_wheel(k, (1.19, 0, 1.22), .09, S, (0, 90, 0)); rod(k, (1.10, 0, 1.22), (1.19, 0, 1.22), .014, S, 1); rod(k, (.13, -.41, .83), (.13, -.35, .83), .014, S, 1)
    for x in (-.78, -.68, -.58): k.tube([(x, -.30, .94), (x, -.33, .94), (x + .03, -.38, 1.04)], .010, S, sides=(6, 4, 3)[k.d]) if k.d < 2 else None; disc(k, x + .03, -.385, 1.05, .02, .035, K, "y", 10, 0)
    B(k, -1.20, -.86, -.316, -.299, 1.12, 1.34, K, .003, 1); [disc(k, x, -.322, 1.28, .018, .014, m, "y", 10, 0) for x, m in ((-1.12, S), (-1.03, L), (-.94, S))]; k.lathe([(.024, 0), (.024, .03), (.016, .036)], (-1.03, -.314, 1.18), L, 12, (90, 0, 0)) if k.d == 0 else None
    k.sheet(lambda u, v: (-.53 + .22 * u, -.21 * math.cos(-.35 + v * 2.8), 1.22 + .21 * math.sin(-.35 + v * 2.8)), 2, 10, L, .006); k.tube(fil(k, [(-.60, .24, 1.42), (-.60, .24, 1.86), (-.15, .05, 1.90)], .08), .012, K, sides=(8, 5, 3)[k.d]); k.lathe([(.09, 0), (.075, .06), (.035, .12), (0, .125)], (-.12, .03, 1.78), K, (16, 9, 6)[k.d], (-12, 0, 0))
    k.solid((2.8, .62, 1.0), (0, 0, .5)); k.solid((.95, .6, .5), (-.95, 0, 1.24)); k.solid((1.8, .1, .9), (.4, .37, 1.05))


def machine_drill(k):
    """Pillar drill, .55 x .95 x 2.05. The operator stands at the front."""
    G, L, S, K = "body", "light", "steel", "dark"
    B(k, -.27, .27, -.42, .28, 0, .09, G, .015); k.lathe([(.13, .09), (.10, .13), (.085, .21)], (0, .10, 0), G, (18, 10, 6)[k.d]); cyl(k, 0, .10, .15, 1.58, .055, S, 18); cyl(k, 0, .10, .90, 1.08, .092, G, 18); B(k, -.06, .06, -.24, .06, .94, 1.03, G, .012); cyl(k, 0, -.24, 1.03, 1.055, .215, S, 28)
    B(k, -.14, .14, -.38, .24, 1.52, 1.86, G, .035); k.lathe([(.055, 1.42), (.075, 1.44), (.075, 1.54)], (0, -.24, 0), G, (16, 9, 6)[k.d]); k.lathe([(.006, 1.15), (.006, 1.25), (.016, 1.25), (.036, 1.33), (.036, 1.43)], (0, -.24, 0), S, (14, 8, 5)[k.d]); k.prism([(-.18, -.36), (-.12, -.46), (.12, -.46), (.18, -.36), (.18, .38), (.12, .50), (-.12, .50), (-.18, .38)], .17, (0, 0, 1.945), (90, 0, 0), L, .02)
    k.lathe([(.105, 1.52), (.115, 1.54), (.115, 1.84), (.105, 1.86)], (0, .36, 0), K, (18, 10, 6)[k.d]); disc(k, .165, -.24, 1.62, .035, .09, S, "x", 12, 1)
    for i in range(3): a = i * 2.094 + .4; e = (.235, -.24 + .22 * math.cos(a), 1.62 + .22 * math.sin(a)); rod(k, (.20, -.24, 1.62), e, .009, S, 1, 6); k.lathe([(0, -.03), (.018, -.02), (.02, .02), (0, .03)], e, K, 10, (0, 90, 0)) if k.d < 2 else None
    B(k, -.08, .08, -.33, -.15, 1.055, 1.09, K, .006, 1); [B(k, -.07, .07, y, y + .04, 1.09, 1.13, K, .004, 1) for y in (-.33, -.20)]; B(k, -.09, .09, -.389, -.378, 1.62, 1.78, K, .003, 1); disc(k, -.04, -.40, 1.70, .022, .03, L, "y", 12, 0); k.sheet(lambda u, v: (.10 * math.cos(math.pi * (1.1 + u * .8)), -.24 + .10 * math.sin(math.pi * (1.1 + u * .8)), 1.22 + v * .20), 8, 1, L, .004); k.tube([(.12, .36, 1.60), (.12, .30, 1.45), (.07, .19, 1.2), (.07, .19, .10)], .011, K, sides=(6, 4, 3)[k.d]) if k.d < 2 else None
    k.solid((.54, .7, .10), (0, -.07, .05)); k.solid((.22, .22, 1.5), (0, .10, .8)); k.solid((.42, .42, .08), (0, -.24, 1.03)); k.solid((.36, .9, .5), (0, .02, 1.76))


def machine_bandsaw(k):
    """Upright bandsaw, 1.15 x .75 x 2.2. The operator stands at the front."""
    G, L, S, K = "body", "light", "steel", "dark"
    B(k, -.38, .38, -.24, .24, 0, .06, K, .004); B(k, -.43, .43, -.27, .27, .06, .86, G, .025); B(k, .19, .43, -.14, .14, .82, 1.78, G, .025); disc(k, 0, 0, 1.72, .375, .38, G, "y", 32); k.prism([(-.36, .85), (.02, .85), (-.06, .985), (-.46, .985)], .34, (0, -.02, 0), (0, 0, 0), G, .012)
    for z, y in ((.46, -.285), (1.72, -.205)): disc(k, 0, y, z, .335, .028, L, "y", 30); disc(k, 0, y - .02, z, .11, .03, L, "y", 18, 1); k.lathe([(.018, 0), (.022, .03), (.016, .045)], (-.27, y - .01, z), K, 10, (90, 0, 0)) if k.d < 2 else None
    B(k, -.68, .10, -.36, .32, .985, 1.02, S, .006); B(k, -.312, -.307, -.012, .012, 1.01, 1.50, S, 0); B(k, -.53, -.48, -.35, .31, 1.02, 1.08, S, .006, 1); rod(k, (-.68, -.375, .99), (.10, -.375, .99), .014, S, 1); rod(k, (0, 0, 2.08), (0, 0, 2.18), .02, S, 1); hand_wheel(k, (0, 0, 2.18), .09, S, (0, 0, 0)); B(k, -.35, -.265, -.045, .045, 1.27, 1.60, L, .008); B(k, .24, .38, -.165, -.135, 1.12, 1.36, K, .004, 1); disc(k, .31, -.175, 1.20, .03, .03, L, "y", 12, 0); disc(k, .31, -.175, 1.30, .02, .02, S, "y", 10, 0)
    disc(k, .10, .42, .42, .12, .30, K, "y", 18); B(k, .02, .18, .30, .52, 0, .32, K, .006, 1); B(k, -.44, -.33, -.2, .12, 1.02, 1.06, L, .003, 1); k.solid((.86, .56, .98), (0, 0, .49)); k.solid((.78, .70, .06), (-.28, 0, 1.0)); k.solid((.75, .4, .8), (0, 0, 1.72)); k.solid((.26, .3, .9), (.31, 0, 1.3))


def trestle_steel(k):
    """Steel trestle, 1.0 x .5 x .77 high, bearer along x."""
    B(k, -.5, .5, -.045, .045, .68, .77, "steel", .004)
    for x in (-.40, .40):
        for s in (-1, 1): k.tube([(x, 0, .70), (x + (.08 if x > 0 else -.08), s * .24, 0)], .026, "steel", sides=(4, 4, 3)[k.d]); B(k, x + (.08 if x > 0 else -.08) - .05, x + (.08 if x > 0 else -.08) + .05, s * .24 - .04, s * .24 + .04, 0, .008, "steel", 0, 0)
        rod(k, (x + (.05 if x > 0 else -.05), -.15, .28), (x + (.05 if x > 0 else -.05), .15, .28), .014, "steel", 1, 6)
    rod(k, (-.45, 0, .30), (.45, 0, .30), .014, "steel", 1, 6); k.solid((1.0, .09, .10), (0, 0, .72)); k.solid((1.0, .5, .1), (0, 0, .05))


def table_welding(k):
    """Welder's steel table with slots, clamp, angle stock and an earth lead, 2.0 x 1.0 x .87."""
    for i in range(7): B(k, -1.0, 1.0, -.5 + i * .143, -.5 + i * .143 + .13, .82, .87, "steel", .003)
    for x in (-.90, .90):
        for y in (-.42, .42): B(k, x - .04, x + .04, y - .04, y + .04, 0, .82, "steel", .004); B(k, x - .07, x + .07, y - .07, y + .07, 0, .010, "steel", 0, 0)
        B(k, x - .03, x + .03, -.40, .40, .72, .80, "steel", .003, 1)
    [B(k, -.86, .86, y - .03, y + .03, .72, .80, "steel", .003, 1) for y in (-.42, .42)]; B(k, .05, .62, -.15, .28, .87, .93, "work", .003, 2, (0, 0, 4)); k.box((.95, .06, .06), (-.15, -.10, .90), (0, 0, 32), "work", .003); B(k, .90, .94, -.52, -.36, .78, .96, "work", .003, 1); rod(k, (.92, -.44, .70), (.92, -.44, .80), .010, "work", 1); k.tube([(-.95, .45, .90), (-1.08, .48, .70), (-1.10, .50, .25), (-1.05, .62, .03), (-.80, .78, .02)], .012, "lead", sides=(6, 4, 3)[k.d]); k.solid((2.0, 1.0, .10), (0, 0, .83)); k.solid((1.9, .92, .3), (0, 0, .15))


def welder_set(k):
    """Welding set on wheels with torch and hoses, .55 x .95 x .95."""
    B(k, -.25, .25, -.40, .30, .16, .80, "body", .02); B(k, -.27, .27, -.42, .44, .12, .16, "dark", .006); B(k, -.21, .21, -.408, -.398, .52, .76, "dark", .003); [disc(k, x, -.412, z, r, .02, "steel", "y", 12, 1) for x, z, r in ((-.12, .66, .035), (.02, .66, .035), (.13, .58, .022))]; B(k, -.20, .20, -.406, -.399, .22, .44, "dark", 0, 1); [B(k, *sorted((s * .25, s * .256)), -.32 + i * .08, -.28 + i * .08, .30, .66, "dark", 0, 0) for s in (-1, 1) for i in range(6)]
    for s in (-1, 1): disc(k, s * .27, .28, .11, .11, .045, "dark", "x", 16); caster(k, s * .20, -.34, .12, "steel", "dark")
    k.tube(fil(k, [(-.20, .28, .78), (-.20, .40, .94), (.20, .40, .94), (.20, .28, .78)], .05), .014, "steel"); n = (26, 14, 8)[k.d]; k.tube([(.31 + .02 * math.sin(i * .9), -.05 + .15 * math.cos(i * .55), .52 + .16 * math.sin(i * .55)) for i in range(n)], .012, "dark", sides=(6, 4, 3)[k.d]); k.tube([(.10, -.42, .28), (.16, -.62, .14), (.02, -.72, .02), (-.18, -.60, .02), (-.22, -.50, .10)], .013, "dark", sides=(6, 4, 3)[k.d]); rod(k, (-.22, -.50, .10), (-.17, -.44, .24), .017, "steel", 1); k.solid((.54, .86, .82), (0, 0, .41))


def screen_welding(k):
    """Folding welding screen of overlapping strips, 2.4 x .5 x 2.05."""
    for x in (-1.2, 1.2): rod(k, (x, 0, 0), (x, 0, 2.05), .020, "steel"); k.tube([(x, -.25, .02), (x, .25, .02)], .018, "steel"); rod(k, (x, -.2, .03), (x, 0, .30), .012, "steel", 1); rod(k, (x, .2, .03), (x, 0, .30), .012, "steel", 1)
    rod(k, (-1.2, 0, 2.05), (1.2, 0, 2.05), .020, "steel"); n = (10, 10, 5)[k.d]; w = 2.36 / n
    for i in range(n): k.sheet(lambda u, v, i=i: (-1.18 + i * w + u * w * 1.12, (.014 if i % 2 else -.014) + .010 * math.sin(v * 5 + i * 1.7) * v, 2.03 - v * 1.83), 2, 4, "strip", .003)
    k.solid((2.4, .06, 2.05), (0, 0, 1.02))


def compressor_air(k):
    """Workshop compressor: lying tank, motor, two-cylinder pump behind a guard, 1.35 x .55 x 1.15."""
    k.lathe([(0, -.68), (.14, -.67), (.24, -.62), (.275, -.54), (.275, .54), (.24, .62), (.14, .67), (0, .68)], (0, 0, .46), "body", (26, 14, 8)[k.d], (0, 90, 0))
    for x in (-.45, .45): B(k, x - .03, x + .03, -.20, .20, 0, .30, "body", .004); B(k, x - .05, x + .05, -.24, .24, 0, .012, "dark", 0, 0)
    B(k, -.52, .45, -.20, .20, .725, .75, "dark", .004); disc(k, .22, .02, .90, .12, .34, "dark", "x", 18); [disc(k, .08 + i * .045, .02, .90, .128, .012, "dark", "x", 18, 0) for i in range(7)]; B(k, .14, .30, -.10, .14, .75, .82, "dark", .004, 1); cyl(k, -.28, .02, .75, .90, .10, "steel", 16)
    for s in (-1, 1): k.tube([(-.28, .02, .85), (-.28, .02 + s * .14, 1.08)], .062, "steel", sides=(12, 7, 5)[k.d]); [k.lathe([(.075, -.004), (.075, .004)], (-.28, .02 + s * (.05 + .022 * i), .925 + .038 * i), "steel", 12, (-s * 31, 0, 0)) for i in range(4)] if k.d == 0 else None
    B(k, -.46, .36, -.245, -.215, .77, 1.09, "guard", .02); [B(k, -.42, .32, -.249, -.243, .81 + i * .05, .825 + i * .05, "dark", 0, 0) for i in range(5)]
    k.tube(fil(k, [(-.28, .20, 1.10), (-.28, .28, 1.0), (-.05, .28, .80), (-.05, .15, .70)], .06), .012, "steel", sides=(7, 5, 3)[k.d]); disc(k, .55, -.14, .74, .045, .025, "guard", "y", 14, 1); rod(k, (.55, -.12, .66), (.55, -.12, .74), .010, "steel", 1); k.solid((1.35, .5, .72), (0, 0, .38)); k.solid((.95, .48, .36), (-.03, 0, .92))


MC = "body light steel dark"
make("machine_lathe", machine_lathe, skins(MC, green="metal_green metal_sand plastic_grey plastic_black", grey="metal_grey metal_butter plastic_white plastic_black", sky="metal_sky metal_white plastic_grey plastic_black"), surface="metal")
make("machine_drill", machine_drill, skins(MC, green="metal_green metal_sand plastic_grey plastic_black", grey="metal_grey metal_butter plastic_white plastic_black", sky="metal_sky metal_white plastic_grey plastic_black"), surface="metal")
make("machine_bandsaw", machine_bandsaw, skins(MC, green="metal_green metal_sand plastic_grey plastic_black", grey="metal_grey metal_butter plastic_white plastic_black", sky="metal_sky metal_white plastic_grey plastic_black"), surface="metal")
make("trestle_steel", trestle_steel, skins("steel", grey="metal_grey", red="metal_red", navy="metal_navy", butter="metal_butter"), surface="metal")
make("table_welding", table_welding, skins("steel work lead", grey="metal_grey metal_black plastic_black", black="metal_black metal_grey plastic_red"), surface="metal")
make("welder_set", welder_set, skins("body dark steel", navy="metal_navy plastic_black metal_grey", red="metal_red plastic_black metal_grey", butter="metal_butter plastic_black metal_grey"), surface="metal")
make("screen_welding", screen_welding, skins("steel strip", red="metal_grey plastic_red", green="metal_black plastic_green", butter="metal_grey plastic_butter"), surface="metal")
make("compressor_air", compressor_air, skins("body dark steel guard", red="metal_red plastic_black metal_grey plastic_butter", navy="metal_navy plastic_black metal_grey plastic_white", green="metal_green plastic_black metal_grey plastic_butter"), surface="metal")
