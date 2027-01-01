"""Night club, fight club and gun shop fittings of the Ironvale kit. No text except the club's own name in tube, no brands, no goods, no new textures.
Run: python blender_run.py kit_club.py [model ...] ; python kit_club_install.py [model ...]   (written to .build/kit_club, crash-tested there, then copied to Assets) ; then compile_kit.cs"""
import kit_core
from kit_core import *
kit_core.MDL = ROOT / ".build" / "kit_club"; kit_core.MDL.mkdir(parents=True, exist_ok=True)
P = "materials/ironvale_kit/"; M.update(materials())
for g in ("aqua", "pink", "warm", "white", "yellow"): M[f"glow_{g}"] = f"{P}kit_fun_glow_{g}.vmat"
for n in ("mirror", "brass", "steel"): M[f"bare_{n}"] = f"{P}kith_bare_{n}.vmat"
M["glass"] = "materials/sbox/glass/glass_a.vmat"; M["leather_black"] = f"{P}kith_leather_black.vmat"; M["leather_oxblood"] = f"{P}kith_leather_oxblood.vmat"


def B(k, x0, x1, y0, y1, z0, z1, m, b=.004, lod=2):
    if k.d <= lod: k.box((x1 - x0, y1 - y0, z1 - z0), ((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (0, 0, 0), m, b)


def rod(k, a, b, r, m, lod=2, n=8):
    if k.d <= lod: k.tube([a, b], r, m, sides=max(4, n >> k.d))


# ---- night club
F_ = [[(0, 0), (0, 1), (.62, 1)], [(0, .54), (.50, .54)]]; E_ = [[(.62, 0), (0, 0), (0, 1), (.62, 1)], [(0, .52), (.50, .52)]]
U_ = [[(0, 1), (0, .26), (.08, .08), (.24, 0), (.42, 0), (.58, .08), (.66, .26), (.66, 1)]]; S_ = [[(.60, .84), (.50, .96), (.34, 1), (.14, .96), (.03, .80), (.10, .62), (.32, .52), (.54, .42), (.62, .24), (.50, .05), (.30, 0), (.12, .04), (0, .17)]]


def neon_fuse(s, stand):
    """The club's name FUSE in glass tube with a bolt through a broken ring, on a dark board; back on y 0, middle at z 0. Board 1.00 x 0.40 (small) or 3.00 x 1.20 (hall)."""
    def f(k):
        r = .0110 * s ** .60; y = -.022 - .030 * s ** .5; B(k, -.50 * s, .50 * s, -.022, 0, -.20 * s, .20 * s, "body", .006); n = (7, 5, 3)[k.d]; h = .22 * s
        for i, letter in enumerate((F_, U_, S_, E_)):
            x0 = (-.145 + i * .152) * s
            for line in letter: k.tube([(x0 + a * .165 * s, y, -.11 * s + b * h) for a, b in line], r, "glow", sides=n)
        cx = -.315 * s; q = (22, 12, 7)[k.d]
        for a0, a1 in ((-1.15, 1.15), (math.pi - 1.15, math.pi + 1.15)): k.tube([(cx + .125 * s * math.cos(a0 + (a1 - a0) * i / q), y, .125 * s * math.sin(a0 + (a1 - a0) * i / q)) for i in range(q + 1)], r, "glowb", sides=n)
        k.tube([(cx + .035 * s, y - .012, .165 * s), (cx - .040 * s, y - .012, -.005 * s), (cx + .030 * s, y - .012, .010 * s), (cx - .035 * s, y - .012, -.165 * s)], r * 1.15, "glowb", sides=n)
        if k.d < 2: [B(k, x * s - .006, x * s + .006, y, -.022, z * s, z * s + .012, "metal", 0, 1) for x, z in ((-.125, .02), (.03, -.10), (.19, -.105), (.355, -.02), (-.44, 0), (-.19, 0))]
    return f


def ball_mirror(k):
    """Mirror ball 0.56 across under its motor; z 0 is the ceiling, reaches 0.95 down."""
    rod(k, (0, 0, -.10), (0, 0, -.40), .008, "metal"); k.lathe([(.055, 0), (.055, -.10), (.03, -.12), (0, -.12)][::-1], (0, 0, 0), "body", (14, 8, 6)[k.d]); n, m = ((26, 13), (16, 8), (9, 5))[k.d]
    bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=n, v_segments=m, radius=.28); k._add(bm, "mirror", (0, 0, -.67), sharp=2); k.lathe([(.05, 0), (.045, .03), (0, .035)], (0, 0, -.40), "metal", (12, 8, 5)[k.d])


def post_queue(k):
    """Queue post without a rope, the partner of stanchion_rope: 1.02 high, stands 1.9 m further on where that rope ends."""
    k.lathe([(.17, 0), (.175, .008), (.165, .022), (.05, .045), (.026, .07), (.023, .90), (.034, .915), (.034, .945), (.022, .955), (.034, .985), (.026, 1.01), (0, 1.02)], (0, 0, 0), "brass", (22, 12, 7)[k.d]); k.solid((.32, .32, .05), (0, 0, .025)); k.solid((.08, .08, 1.0), (0, 0, .5))


def ring_queue(k):
    """Wall plate with a ring for the end of a queue rope: back on y 0, ring at z 0 (hang it at 0.925), reaches 0.05 out."""
    k.lathe([(.048, 0), (.046, .010), (.018, .014), (.014, .030), (0, .032)], (0, 0, 0), "brass", (16, 10, 6)[k.d], (90, 0, 0)); n = (14, 8, 5)[k.d]; k.tube([(.030 * math.cos(math.tau * i / n), -.034, -.020 + .030 * math.sin(math.tau * i / n)) for i in range(n)], .006, "brass", closed=True, sides=(6, 5, 3)[k.d])


def rail_coats_bare(k):
    """Coat check rail without coats, 3.40 long (x), 0.50 deep, 1.80 high: shelf, rail, a dozen empty hangers."""
    for s in (-1, 1): rod(k, (s * 1.66, 0, .05), (s * 1.66, 0, 1.78), .018, "metal"); B(k, s * 1.66 - .025, s * 1.66 + .025, -.25, .25, .045, .075, "metal"); [k.lathe([(.03, -.012), (.03, .012)], (s * 1.66, y, .03), "wheel", (10, 6, 4)[k.d], (0, 90, 0)) for y in (-.22, .22)]
    rod(k, (-1.66, 0, 1.66), (1.66, 0, 1.66), .016, "metal"); B(k, -1.68, 1.68, -.17, .17, 1.77, 1.79, "metal", 0); r = random.Random(4)
    for i in range((12, 8, 0)[k.d]):
        x = -1.40 + 2.5 * i / (12, 8, 1)[k.d] + r.uniform(-.05, .05); k.tube([(x, -.20, 1.50), (x, 0, 1.575), (x, .20, 1.50)], .009, "wood", sides=5); k.tube([(x, 0, 1.57), (x, 0, 1.675), (x, .02, 1.69), (x, .03, 1.665)], .004, "metal", sides=4) if k.d == 0 else None
    k.solid((3.40, .50, 1.80), (0, 0, .90))


# ---- fight club
def ring_fight(k):
    """Fight ring platform 6.20 x 6.20 x 0.60: boarded skirt, canvas laced over the edge, two flights of steps (0.20 each) at the corners -x/-y and +x/+y. ring_ropes stands on it."""
    B(k, -3.0, 3.0, -3.0, 3.0, 0, .54, "skirt", 0); B(k, -3.10, 3.10, -3.10, 3.10, .54, .60, "canvas", .02)
    for s in (-1, 1):
        n = (16, 8, 0)[k.d]
        for i in range(n):
            x = -2.9 + 5.8 * i / (n - 1); B(k, x - .012, x + .012, *sorted((s * 3.0, s * 3.018)), .02, .54, "metal", 0, 1); B(k, *sorted((s * 3.0, s * 3.018)), x - .012, x + .012, .02, .54, "metal", 0, 1)
        for i, (z, d) in enumerate(((.40, .30), (.20, .60))):
            y0, y1 = sorted((s * (3.10 + d - .30), s * (3.10 + d))); x = s * 2.0; B(k, x - .58, x + .58, y0, y1, z - .045, z, "wood", .008); B(k, x - .54, x + .54, y0 + .02, y1 - .02, 0, z - .045, "skirt", 0); k.solid((1.16, .30, z), (x, (y0 + y1) / 2, z / 2))
    k.solid((6.2, 6.2, .60), (0, 0, .30))


def ring_ropes(k):
    """Posts, padded corners and three ropes for ring_fight, z 0 = floor of the hall. Free gates of 1.15 m at the steps: x -2.58 to -1.43 on the -y side, 1.43 to 2.58 on the +y side."""
    for x in (-1, 1):
        for y in (-1, 1):
            k.lathe([(.055, .60), (.055, 1.98), (.035, 2.02), (0, 2.02)], (x * 2.75, y * 2.75, 0), "metal", (12, 8, 5)[k.d]); m = "pad" if x == y else "padb"; k.box((.20, .11, 1.12), (x * 2.67, y * 2.67, 1.36), (0, 0, -45 * x * y), m, .035); k.solid((.18, .18, 1.42), (x * 2.72, y * 2.72, 1.31))
    for s in (-1, 1): k.lathe([(.11, .60), (.11, .615), (.032, .62), (.032, 1.90), (0, 1.915)], (s * 1.40, s * 2.75, 0), "metal", (12, 8, 5)[k.d])
    n = (6, 4, 1)[k.d]; q = (7, 5, 3)[k.d]
    for z in (1.02, 1.42, 1.82):
        for s in (-1, 1):
            sag = lambda a, b, f: [f(a + (b - a) * i / n, z - .03 * math.sin(math.pi * i / n)) for i in range(n + 1)]
            k.tube(sag(-2.70, 2.70, lambda t, h: (s * 2.75, t, h)), .019, "rope", sides=q); k.tube(sag(s * 1.40, -s * 2.70, lambda t, h: (t, s * 2.75, h)), .019, "rope", sides=q)
    for s in (-1, 1): k.solid((.05, 5.4, .95), (s * 2.75, 0, 1.38)); k.solid((4.10, .05, .95), (-s * .65, s * 2.75, 1.38))


def bleacher_timber(k):
    """Two-step timber stand, 2.40 (x) x 1.50 deep, sitting edges at 0.42 and 0.84; spectators look to -y. Boards on a steel frame; joins end to end."""
    for lv, (y0, z) in enumerate(((-.75, .42), (0, .84))):
        for i in range(4): B(k, -1.2, 1.2, y0 + i * .1875 + .005, y0 + i * .1875 + .180, z - .04, z, "wood", .006)
        B(k, -1.17, 1.17, y0 + .03, y0 + .05, z - .40, z - .06, "board", 0)
        for x in (-1.12, 0, 1.12): B(k, x - .025, x + .025, y0 + .06, y0 + .72, z - .09, z - .04, "metal", 0, 1); [B(k, x - .025, x + .025, y - .025, y + .025, 0, z - .09, "metal", 0) for y in (y0 + .09, y0 + .68)]
    for x in (-1.12, 1.12): rod(k, (x, -.66, .06), (x, .66, .72), .012, "metal", 1, 6)
    k.solid((2.4, .75, .42), (0, -.375, .21)); k.solid((2.4, .75, .84), (0, .375, .42))


def board_odds(k):
    """Odds board without writing: slate 2.40 x 1.20 in a timber frame, chalk lines for six rows and four columns, ledge; back on y 0, middle at z 0, slate face at y -0.030."""
    B(k, -1.20, 1.20, -.030, 0, -.60, .60, "slate", 0); [B(k, -1.26, 1.26, -.05, 0, *sorted((s * .60, s * .66)), "wood", .006) for s in (-1, 1)]; [B(k, *sorted((s * 1.20, s * 1.26)), -.05, 0, -.60, .60, "wood", .006) for s in (-1, 1)]; B(k, -1.20, 1.20, -.12, -.03, -.62, -.60, "wood", .004)
    if k.d < 2: [B(k, -1.14, 1.14, -.034, -.030, .36 - i * .155, .369 - i * .155, "chalk", 0) for i in range(6)]; [B(k, x, x + .009, -.0345, -.030, -.54, .54, "chalk", 0) for x in (-.10, .38, .76)]; [k.box((.07, .012, .012), (x, -.075, -.594), (0, 0, a), "chalk", 0) for x, a in ((-.8, 12), (-.66, -30), (.5, 5))]


def grille_bets(k):
    """Betting window for an opening 2.20 wide and 1.15 high in a wall 0.20 thick: z 0 is the sill at counter height, two pay slots, a board 0.62 deep right through; centred on the wall, bars at y 0."""
    B(k, -1.10, 1.10, -.36, .36, -.05, 0, "wood", .010); [B(k, *sorted((s * 1.04, s * 1.10)), -.10, .10, 0, 1.15, "metal", .004) for s in (-1, 1)]; B(k, -1.04, 1.04, -.10, .10, 1.09, 1.15, "metal", .004); B(k, -.03, .03, -.05, .05, 0, 1.09, "metal", .004); B(k, -1.04, 1.04, -.018, .018, .24, .275, "metal", .003); B(k, -1.04, 1.04, -.018, .018, .80, .83, "metal", .003, 1)
    for i in range(19):
        x = -.99 + i * .11
        if abs(x) > .05: rod(k, (x, 0, .26 if .30 < abs(x) < .78 else 0), (x, 0, 1.09), .009, "metal", 2, 8)
    for s in (-1, 1): B(k, s * .54 - .24, s * .54 + .24, -.10, .10, 0, .006, "tray", .002)
    k.solid((2.2, .06, 1.15), (0, 0, .575)); k.solid((2.2, .72, .05), (0, 0, -.025))


def bell_ring(k):
    """Ring-side bell on a timber board for a post or table: 0.30 x 0.16 x 0.34, foot on z 0, striker to the right."""
    B(k, -.15, .15, -.08, .08, 0, .025, "wood", .006); B(k, -.13, .13, .04, .065, .025, .34, "wood", .006); k.lathe([(.11, 0), (.108, .012), (.085, .035), (.03, .048), (0, .05)], (0, .02, .20), "brass", turn=(90, 0, 0)); rod(k, (.10, -.02, .05), (.085, -.045, .18), .006, "metal", 1); k.lathe([(.0, 0), (.016, .010), (0, .022)], (.085, -.045, .175), "metal", (10, 6, 4)[k.d]); k.solid((.3, .16, .34), (0, 0, .17))


# ---- gun shop: everything empty
def rack_long_empty(k):
    """Empty wall rack for long pieces, 2.00 wide, hangs at real height 0.55 to 2.15: slatted back in a steel frame, padded rests above, lined notches below, a locking bar across, eight places. Back on y 0, 0.24 deep."""
    B(k, -1.0, 1.0, -.03, 0, .55, 2.15, "board", .003); [B(k, *sorted((s * .97, s * 1.0)), -.24, -.03, .55, 2.15, "metal", .003) for s in (-1, 1)]; B(k, -.97, .97, -.24, -.03, .55, .59, "metal", .003); B(k, -.97, .97, -.24, -.225, .59, .66, "metal", .002); B(k, -1.0, 1.0, -.16, -.03, 2.11, 2.15, "metal", .003)
    if k.d < 2: [B(k, -.97, .97, -.034, -.030, z, z + .008, "metal", 0, 1) for z in (.80, 1.0, 1.2, 1.4, 1.6, 1.8, 2.0)]
    B(k, -.97, .97, -.15, -.03, 1.62, 1.655, "metal", .003)
    for i in range(9): x = -.94 + i * .235; B(k, x - .028, x + .028, -.20, -.03, 1.655, 1.70, "pad", .010); B(k, x - .014, x + .014, -.21, -.03, .59, .635, "pad", 0, 1)
    rod(k, (-.97, -.225, 1.45), (.97, -.225, 1.45), .010, "metal"); k.box((.05, .035, .07), (.90, -.235, 1.41), (0, 0, 0), "pad", .006) if k.d == 0 else None; k.solid((2.0, .24, 1.60), (0, -.12, 1.35))


def rack_short_empty(k):
    """Empty wall rack for small pieces, 2.00 wide, 0.55 to 2.15: pegboard with four sloping lined ledges and rows of bare hooks. Back on y 0, 0.20 deep."""
    B(k, -1.0, 1.0, -.03, 0, .55, 2.15, "board", .003); [B(k, *sorted((s * .97, s * 1.0)), -.06, 0, .55, 2.15, "metal", .003) for s in (-1, 1)]; [B(k, -1.0, 1.0, -.06, 0, z, z + .03, "metal", .003) for z in (.55, 2.12)]
    for z in (.72, 1.02, 1.32, 1.62): k.box((1.92, .16, .015), (0, -.105, z), (24, 0, 0), "pad", .003); B(k, -.96, .96, -.188, -.176, z - .045, z + .005, "metal", .002)
    n = (12, 6, 0)[k.d]
    for i in range(n): x = -.88 + 1.76 * i / max(1, n - 1); k.tube([(x, -.03, 1.95), (x, -.13, 1.94), (x, -.15, 1.97)], .005, "metal", sides=5)
    k.solid((2.0, .19, 1.60), (0, -.095, 1.35))


def case_glass_empty(k):
    """Empty glass display counter, 1.60 (x) x 0.60 x 1.02, joins end to end: closed base 0.44, lined floor, one glass shelf, lit edge; customers at -y, sliding back at +y."""
    B(k, -.80, .80, -.27, .30, 0, .07, "metal", 0); B(k, -.80, .80, -.30, .30, .07, .44, "body", .004); B(k, -.78, .78, -.27, .27, .44, .45, "felt", 0)
    for x in (-.785, .785): [B(k, x - .015, x + .015, y - .015, y + .015, .44, 1.0, "metal", .002) for y in (-.285, .285)]
    for y in (-.285, .285): B(k, -.80, .80, y - .015, y + .015, .985, 1.015, "metal", .003)
    [B(k, *sorted((s * .77, s * .80)), -.285, .285, .985, 1.015, "metal", .003) for s in (-1, 1)]
    B(k, -.77, .77, -.288, -.282, .45, .985, "glass", 0); B(k, -.785, .785, -.285, .285, 1.012, 1.02, "glass", 0); [B(k, *sorted((s * .782, s * .788)), -.27, .27, .45, .985, "glass", 0) for s in (-1, 1)]; B(k, -.77, .77, -.20, .27, .72, .728, "glass", 0); B(k, -.77, .77, .278, .284, .45, .985, "body", 0)
    B(k, -.77, .77, -.27, -.255, .965, .985, "glow", 0); k.solid((1.6, .6, 1.02), (0, 0, .51))


def counter_shop_plain(k):
    """Closed shop counter to match case_glass_empty, 1.60 (x) x 0.60 x 1.02: framed front to -y, timber top, open shelf behind."""
    B(k, -.80, .80, -.27, .28, 0, .07, "metal", 0); B(k, -.80, .80, -.30, -.27, .07, .98, "body", .003); [B(k, *sorted((s * .77, s * .80)), -.27, .28, .07, .98, "body", .002) for s in (-1, 1)]; B(k, -.77, .77, -.27, .28, .07, .10, "body", 0); B(k, -.77, .77, -.27, .26, .54, .56, "body", 0, 1); B(k, -.80, .80, -.33, .30, .98, 1.02, "top", .008)
    [B(k, x - .34, x + .34, -.312, -.30, .16, .88, "body", .006, 1) for x in (-.40, .40)]; k.solid((1.6, .6, 1.02), (0, 0, .51))


def S(slots, **v): return {n: dict(zip(slots.split(), m.split())) for n, m in v.items()}


NEON = S("body glow glowb metal", pink="plastic_black glow_pink glow_yellow metal_grey", aqua="plastic_black glow_aqua glow_pink metal_grey")
make("neon_fuse", neon_fuse(1, 0), NEON, surface="metal"); make("neon_fuse_wall", neon_fuse(3, 0), NEON, surface="metal")
make("ball_mirror", ball_mirror, S("mirror body metal", silver="bare_mirror plastic_black bare_steel", gold="bare_brass plastic_black metal_black"), surface="metal")
make("post_queue", post_queue, S("brass", yellow="metal_butter", grey="plastic_grey"), surface="metal"); make("ring_queue", ring_queue, S("brass", yellow="metal_butter", grey="plastic_grey"), surface="metal")
make("rail_coats_bare", rail_coats_bare, S("metal wheel wood", steel="bare_steel plastic_black wood_teak", black="metal_black plastic_grey wood_pale"), surface="metal")
make("ring_fight", ring_fight, S("skirt canvas metal wood", worn="wood_dark canvas_sand metal_black wood_grey", navy="paint_navy canvas_white metal_grey wood_teak"))
make("ring_ropes", ring_ropes, S("metal rope pad padb", worn="metal_grey canvas_white leather_oxblood leather_black", bright="metal_black canvas_white plastic_red plastic_navy"))
make("bleacher_timber", bleacher_timber, S("wood board metal", grey="wood_grey wood_dark metal_black", teak="wood_teak wood_dark metal_grey", dark="wood_dark paint_black metal_grey"))
make("board_odds", board_odds, S("slate wood chalk", black="plastic_black wood_dark plastic_white", green="plastic_green wood_teak plastic_white"))
make("grille_bets", grille_bets, S("metal wood tray", black="metal_black wood_dark bare_brass", grey="metal_grey wood_teak bare_steel"), surface="metal")
make("bell_ring", bell_ring, S("wood brass metal", brass="wood_dark bare_brass metal_black", steel="wood_teak bare_steel metal_black"))
RACK = S("board metal pad", dark="wood_dark metal_black canvas_green", pale="wood_pale metal_grey canvas_navy", grey="plastic_grey metal_black canvas_red")
make("rack_long_empty", rack_long_empty, RACK); make("rack_short_empty", rack_short_empty, RACK)
make("case_glass_empty", case_glass_empty, S("metal body felt glass glow", dark="metal_black wood_dark canvas_green glass glow_white", grey="metal_grey plastic_grey canvas_navy glass glow_white", teak="metal_black wood_teak canvas_red glass glow_warm"))
make("counter_shop_plain", counter_shop_plain, S("metal body top", dark="metal_black wood_dark wood_teak", grey="metal_grey plastic_grey wood_pale", teak="metal_black wood_teak wood_dark"))

