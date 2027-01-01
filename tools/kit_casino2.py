"""Building fittings of The Meridian casino and the Lucky Gull arcade: canopies, neon signs, bar, stage, columns, railings, entrance, windows, counters, lamps. No games:
every playable machine comes from the server's own add-on. Same rules as the rest of the kit (front -y, foot z 0).
Run: python blender_run.py kit_casino2.py [model ...] ; python kit_casino_install.py (tests in the stand-alone compiler, then copies to Assets)"""
from kit_casino import *

for _n in ("lime", "grey", "dark", "white"): M[f"stone_{_n}"] = f"{P}kit_fun_stone_{_n}.vmat"
for _n in ("warm", "white", "aqua", "pink", "yellow"): M[f"fun_glow_{_n}"] = f"{P}kit_fun_glow_{_n}.vmat"
M["glass_clear"] = "materials/sbox/glass/glass_a.vmat"; M["mirror"] = f"{P}kith_bare_mirror.vmat"
extra("bronze", "kit_plastic_color", (.13, .10, .075), .45, .6); extra("glow_soft", "kit_plastic_color", (1, .80, .52), .5, 0, .55); extra("room_glow", "kit_plastic_color", (.55, .36, .18), .8, 0, .35)
extra("pic_a", "kit_plastic_color", (.16, .30, .34), .2, 0, .5); extra("pic_b", "kit_plastic_color", (.34, .36, .30), .2, 0, .5)
for _n, _c in {"lime": (.84, .78, .66), "dark": (.085, .10, .105), "white": (.90, .89, .85)}.items(): extra(f"marble_{_n}", "kit_plastic_color", _c, .30); M[f"stone_{_n}"] = M[f"cas_marble_{_n}"]   # polished stone, without the chips of the metal texture
S3 = lambda k, a, b, c: (a, b, c)[k.d]


def bar3(k, a, b, r, mat, n=(8, 5, 3)): k.tube([a, b], r, mat, sides=n[k.d])


# ---------------------------------------------------------------- outside
def canopy_street(k):
    """Canopy over a street door, 5.80 wide, back on y 0, reaching to y -2.33, 0.60 high (z 0 = soffit). Blank front for lettering at y -2.33, z 0.30."""
    k.box((5.80, 2.30, .56), (0, -1.15, .30), (0, 0, 0), "body", .03)
    for z in (.03, .57): k.box((5.84, 2.34, .05), (0, -1.15, z), (0, 0, 0), "gold", .01)
    for z in (.10, .50):
        k.box((5.70, .02, .03), (0, -2.315, z), (0, 0, 0), "glow", 0)
        for s in (-1, 1): k.box((.02, 2.2, .03), (s * 2.905, -1.15, z), (0, 0, 0), "glow", 0)
    for i in range(7):
        for j in range(3): k.lathe([(0, -.035), (.05, -.012), (.055, .01)], (-2.55 + i * .85, -.42 - j * .74, 0), "glow", S3(k, 10, 6, 4))
    for s in (-1, 1): bar3(k, (s * 2.4, -.02, 1.75), (s * 2.4, -2.05, .58), .022, "gold"); k.lathe([(.09, 0), (.09, .03), (.05, .05)], (s * 2.4, 0, 1.75), "gold", S3(k, 14, 8, 5), (90, 0, 0))
    k.solid((5.80, 2.30, .56), (0, -1.15, .30))


def canopy_valet(k):
    """Porte-cochere 11.6 wide (x), back on y 0, reaching to y -9.3; soffit at z 3.60, top 4.28; two columns at (+-5.3, -8.95). Blank faces for lettering at y -9.29 and x +-5.80, z 3.94."""
    k.box((11.6, 9.28, .62), (0, -4.64, 3.93), (0, 0, 0), "body", .04)
    for z in (3.63, 4.25): k.box((11.66, 9.34, .06), (0, -4.67, z), (0, 0, 0), "gold", .012)
    for z in (3.71, 4.16):
        k.box((11.4, .02, .035), (0, -9.29, z), (0, 0, 0), "glow", 0)
        for s in (-1, 1): k.box((.02, 9.1, .035), (s * 5.81, -4.64, z), (0, 0, 0), "glow", 0)
    nx, ny = S3(k, 9, 9, 5), S3(k, 7, 7, 4)
    for i in range(nx):
        for j in range(ny): k.box((.16, .16, .03), (-5.0 + i * 10 / (nx - 1), -.9 - j * 7.2 / (ny - 1), 3.59), (0, 0, 0), "glow", 0)
    for s in (-1, 1):
        k.box((.62, .62, 1.0), (s * 5.3, -8.95, .50), (0, 0, 0), "stone", .02); k.box((.70, .70, .12), (s * 5.3, -8.95, .06), (0, 0, 0), "gold", .012); k.box((.68, .68, .06), (s * 5.3, -8.95, 1.02), (0, 0, 0), "gold", .012)
        k.lathe([(.24, 1.05), (.22, 3.25), (.26, 3.28), (.26, 3.33), (.36, 3.60)], (s * 5.3, -8.95, 0), "stone", S3(k, 20, 12, 7)); k.lathe([(.275, 1.05), (.275, 1.13)], (s * 5.3, -8.95, 0), "gold", S3(k, 20, 12, 7)); k.solid((.62, .62, 3.6), (s * 5.3, -8.95, 1.8))
    k.solid((11.6, 9.28, .62), (0, -4.64, 3.93))


def sign_blade(k):
    """Upright neon sign standing out from a wall: 1.75 deep (y 0 to -1.75), 0.40 thick (x), 9.70 high. Blank faces for letters at x +-0.200, middle at y -0.875."""
    k.box((.40, 1.75, 9.70), (0, -.875, 4.85), (0, 0, 0), "body", .03)
    for z in (.05, 9.65): k.box((.44, 1.79, .10), (0, -.875, z), (0, 0, 0), "gold", .015)
    for i in range(3): k.box((.34 - i * .06, 1.30 - i * .36, .16), (0, -.875, 9.78 + i * .16), (0, 0, 0), "gold" if i % 2 else "body", .015)
    for s in (-1, 1):
        x = s * .212; k.tube([(x, -.09, .20), (x, -1.66, .20), (x, -1.66, 9.50), (x, -.09, 9.50)], .022, "glow", closed=True, sides=S3(k, 6, 4, 3)); k.box((.012, 1.42, .03), (s * .203, -.875, 1.02), (0, 0, 0), "gold", 0)
        if k.d < 2: k.tube([(x, -.17, .28), (x, -1.58, .28), (x, -1.58, 9.42), (x, -.17, 9.42)], .012, "gold", closed=True, sides=4)
    for z in (1.2, 4.8, 8.4): k.box((.16, .30, .16), (0, .10, z), (0, 0, 0), "body", .01)
    k.solid((.40, 1.75, 9.70), (0, -.875, 4.85))


def sign_panel(k):
    """Long name panel 6.40 x 0.10 x 1.00 with neon lines above and below: back on y 0, blank face at y -0.10, middle at z 0.50."""
    k.box((6.40, .10, 1.00), (0, -.05, .50), (0, 0, 0), "body", .012)
    for z, q in ((.05, .055), (.95, -.055)): k.box((6.44, .13, .05), (0, -.06, z), (0, 0, 0), "gold", .01); bar3(k, (-3.10, -.120, z + q), (3.10, -.120, z + q), .013, "glow", (6, 4, 3))
    for s in (-1, 1):
        for i in range(3): k.box((.05, .13, .90 - i * .22), (s * (3.24 + i * .09), -.06, .50), (0, 0, 0), "gold", .008)
    k.solid((6.40, .10, 1.00), (0, -.05, .50))


def poster_case(k):
    """Lit poster case 1.48 x 0.22 x 2.50, back on y 0, blank poster face at y -0.118 (1.20 wide, z 0.2 to 2.3), a gold star emblem at z 1.62, hood light above."""
    k.box((1.44, .10, 2.40), (0, -.05, 1.24), (0, 0, 0), "body", .015); k.box((1.32, .02, 2.28), (0, -.105, 1.24), (0, 0, 0), "gold", .006); k.box((1.22, .02, 2.18), (0, -.108, 1.24), (0, 0, 0), "paper", 0)
    k.box((1.48, .22, .07), (0, -.11, 2.47), (0, 0, 0), "body", .012); k.box((1.20, .04, .025), (0, -.17, 2.428), (0, 0, 0), "glow", 0)
    if k.d < 2:
        for s in (-1, 1): k.box((.90, .006, .012), (0, -.120, 1.24 + s * .98), (0, 0, 0), "gold", 0)
        k.lathe([(.16, 0), (.16, .006), (.13, .008)], (0, -.117, 1.62), "gold", 20, (90, 0, 0)); k.prism([(0, .12), (.03, .03), (.11, 0), (.03, -.03), (0, -.12), (-.03, -.03), (-.11, 0), (-.03, .03)], .008, (0, -.128, 1.62), (0, 0, 0), "body", 0)
    k.solid((1.44, .12, 2.40), (0, -.06, 1.24))


def entrance_frame(k):
    """Glazed entrance for an opening of 3.10 x 3.30: double door way 2.12 x 2.46 in the middle (hinges at x +-1.06), side lights and transom with a sunrise of gold bars. Stands on y 0."""
    F = "body"
    for s in (-1, 1):
        k.box((.07, .14, 3.30), (s * 1.515, 0, 1.65), (0, 0, 0), F, .008); k.box((.06, .12, 3.24), (s * 1.095, 0, 1.63), (0, 0, 0), F, .008); k.box((.36, .10, .30), (s * 1.305, 0, .15), (0, 0, 0), F, .008); k.box((.36, .012, 2.10), (s * 1.305, 0, 1.36), (0, 0, 0), "glass", 0); k.box((.36, .02, .02), (s * 1.305, 0, 1.36), (0, 0, 0), "gold", 0)
    k.box((3.10, .14, .08), (0, 0, 2.52), (0, 0, 0), F, .008); k.box((3.10, .14, .07), (0, 0, 3.265), (0, 0, 0), F, .008); k.box((2.96, .012, .67), (0, 0, 2.90), (0, 0, 0), "glass", 0); k.box((3.0, .016, .03), (0, -.075, 2.52), (0, 0, 0), "gold", 0)
    for i in range(-3, 4): a = math.radians(i * 24); k.box((.018, .022, .50), (.32 * math.sin(a), 0, 2.58 + .32 * math.cos(a)), (0, i * 24, 0), "gold", 0)
    for s in (-1, 1): k.solid((.42, .14, 2.56), (s * 1.32, 0, 1.28))
    k.solid((3.10, .14, .80), (0, 0, 2.90))


def entrance_leaf(k):
    """Glazed door leaf 1.04 x 2.44: hinge line at the origin, leaf towards +x, alike on both sides; turn it by 180 for the other hand."""
    F = "body"
    for x in (.05, .99): k.box((.10, .045, 2.44), (x, 0, 1.22), (0, 0, 0), F, .006)
    k.box((.84, .045, .28), (.52, 0, .14), (0, 0, 0), F, .006); k.box((.84, .045, .11), (.52, 0, 2.385), (0, 0, 0), F, .006); k.box((.84, .010, 2.06), (.52, 0, 1.30), (0, 0, 0), "glass", 0)
    for s in (-1, 1):
        bar3(k, (.90, s * .075, .85), (.90, s * .075, 1.65), .016, "gold"); k.box((.80, .008, .20), (.52, s * .025, .14), (0, 0, 0), "gold", .002)
        for z in (.92, 1.58): bar3(k, (.90, s * .02, z), (.90, s * .075, z), .010, "gold", (6, 4, 3))
    k.solid((1.03, .05, 2.44), (.52, 0, 1.22))


def window_tall(k):
    """Tall glazed window 1.80 x 3.10 with a fan of gold bars, set back 0.22; z 0 = sill, y 0 = outside wall face, looks to -y. The sill, 2.10 wide, stands out 0.10."""
    F = "body"; y = .22
    for s in (-1, 1): k.box((.07, .10, 3.10), (s * .865, y, 1.55), (0, 0, 0), F, .008)
    for z in (.035, 3.065): k.box((1.80, .10, .07), (0, y, z), (0, 0, 0), F, .008)
    k.box((.05, .08, 3.0), (0, y, 1.55), (0, 0, 0), F, .006); k.box((1.70, .08, .05), (0, y, 2.15), (0, 0, 0), F, .006); k.box((1.70, .010, 3.0), (0, y, 1.55), (0, 0, 0), "glass", 0); k.box((2.10, .22, .12), (0, .01, -.06), (0, 0, 0), "stone", .012)
    for s in (-1, 1):
        for a in (18, 40, 62): r = math.radians(a); k.box((.014, .02, .74), (s * (.03 + .39 * math.sin(r)), y - .02, 2.19 + .39 * math.cos(r)), (0, s * a, 0), "gold", 0)
    k.solid((1.80, .08, 3.10), (0, y, 1.55))


def window_show(k):
    """Closed show window 2.30 x 3.10: frame, glass, drawn drapes and a warm glow behind them. Back on y 0, reaches 0.17 forward."""
    F = "body"; k.box((2.10, .02, 2.80), (0, -.012, 1.55), (0, 0, 0), "lit", 0); n = S3(k, 24, 10, 4)
    for s in (-1, 1): k.box((.10, .15, 3.0), (s * 1.10, -.075, 1.55), (0, 0, 0), F, .01); k.sheet(lambda u, v, s=s: (s * (1.05 - u * (.80 - .42 * abs(v - .42) ** .7)), -.05 + .022 * math.sin(u * math.pi * 11), .16 + 2.78 * v), n * (1, 2, 4)[k.d], 6, "drape", .006)
    for z in (.09, 3.04): k.box((2.30, .16, .12), (0, -.08, z), (0, 0, 0), F, .01)
    k.box((2.34, .02, .03), (0, -.165, 3.04), (0, 0, 0), "gold", 0); k.box((.05, .05, 2.80), (0, -.115, 1.55), (0, 0, 0), F, .006); k.box((2.10, .05, .05), (0, -.115, 2.35), (0, 0, 0), F, .006); k.box((2.10, .008, 2.80), (0, -.105, 1.55), (0, 0, 0), "glass", 0); k.solid((2.30, .16, 3.10), (0, -.08, 1.55))


def canopy_dock(k):
    """Steel roof over a loading door, 5.00 x 1.62, back on y 0, z 0 = underside, two stays to the wall. Blank edge 0.20 high at y -1.625."""
    k.box((5.0, 1.60, .05), (0, -.80, .06), (0, 0, 0), "body", .008); k.box((5.0, .05, .20), (0, -1.60, .06), (0, 0, 0), "body", .008); k.box((1.3, .12, .05), (0, -.70, -.02), (0, 0, 0), "glow", .01)
    for s in (-1, 1): k.box((.05, 1.60, .20), (s * 2.475, -.80, .06), (0, 0, 0), "body", .008); bar3(k, (s * 2.2, -.02, 1.10), (s * 2.2, -1.45, .10), .020, "gold")
    for x in (-1.6, 0, 1.6): k.box((.06, 1.5, .10), (x, -.80, 0), (0, 0, 0), "body", 0)
    k.solid((5.0, 1.60, .10), (0, -.80, .06))


def door_roller(k):
    """Roller door for an opening of 4.00 x 2.95, curtain almost wholly up (2.42 clear): rails, curtain, drum box; stands inside, wall face on y 0, room towards -y."""
    for s in (-1, 1): k.box((.12, .12, 2.98), (s * 2.06, -.06, 1.49), (0, 0, 0), "body", .008); k.box((.16, .46, .50), (s * 2.10, -.24, 3.16), (0, 0, 0), "body", .01); k.solid((.12, .12, 2.98), (s * 2.06, -.06, 1.49))
    n = S3(k, 7, 4, 2)
    for i in range(n): k.box((4.02, .035, .5 / n * .96), (0, -.06, 2.47 + (i + .5) * .5 / n), (0, 0, 0), "slat", .004)
    k.box((4.02, .06, .07), (0, -.06, 2.45), (0, 0, 0), "body", .01); k.tube([(-2.04, -.25, 3.17), (2.04, -.25, 3.17)], .19, "slat", sides=S3(k, 14, 8, 5)); bar3(k, (2.19, -.30, 3.1), (2.19, -.30, 1.2), .008, "slat", (5, 3, 3)); k.solid((4.3, .46, .55), (0, -.24, 3.16)); k.solid((4.0, .06, .52), (0, -.06, 2.68))


def duct_roof(k):
    """Air duct on feet for flat roofs, 4.80 long (x), 0.70 deep, 1.05 high, with a bend down at +x."""
    k.box((4.4, .60, .60), (-.2, 0, .72), (0, 0, 0), "steel", .02); k.box((.62, .60, 1.02), (2.09, 0, .51), (0, 0, 0), "steel", .02); k.box((.80, .78, .08), (2.09, 0, .04), (0, 0, 0), "steel", .008); k.box((.9, .02, .34), (-1.8, -.305, .72), (0, 0, 0), "dark", 0)
    for x in (-2.38, -1.2, 0, 1.2): k.box((.05, .66, .66), (x, 0, .72), (0, 0, 0), "steel", .006)
    for x in (-1.8, .6): bar3(k, (x, -.24, 0), (x, -.24, .44), .03, "steel"); bar3(k, (x, .24, 0), (x, .24, .44), .03, "steel"); k.box((.12, .7, .03), (x, 0, .015), (0, 0, 0), "steel", 0)
    k.solid((4.8, .66, 1.05), (0, 0, .52))


# ---------------------------------------------------------------- columns, railings
def column(h, kind):
    def f(k):
        n = S3(k, 22, 12, 7); w = .36 if kind != "round" else .40
        if kind == "square":   # square pier with gold fillets and a stepped head
            m = h - .55; k.box((.62, .62, .16), (0, 0, .08), (0, 0, 0), "foot", .012); k.box((.50, .50, m), (0, 0, .16 + m / 2), (0, 0, 0), "shaft", .012)
            for c, s in ((1, 0), (0, 1), (-1, 0), (0, -1)) if k.d < 2 else ():
                for q in (-.15, 0, .15): k.box((.03, .045, m - .4) if c else (.045, .03, m - .4), (c * .255 + (0 if c else q), s * .255 + (q if c else 0), .16 + m / 2), (0, 0, 0), "gold", .004)
            for i, q in enumerate((.56, .66, .78)): k.box((q, q, .13), (0, 0, h - .325 + i * .13), (0, 0, 0), "gold" if i == 1 else "shaft", .012)
            k.solid((.56, .56, h), (0, 0, h / 2)); return
        k.box((2 * w, 2 * w, .14), (0, 0, .07), (0, 0, 0), "foot", .012); k.box((2 * w - .08, 2 * w - .08, .80), (0, 0, .54), (0, 0, 0), "foot", .015); k.box((2 * w + .02, 2 * w + .02, .06), (0, 0, .97), (0, 0, 0), "gold", .012); k.lathe([(.31, 1.0), (.31, 1.06), (.28, 1.10)], (0, 0, 0), "gold", n)
        if kind == "round": k.lathe([(.275, 1.04), (.245, h - .50)], (0, 0, 0), "shaft", n)
        else:   # fluted: ring with grooves, drawn out
            m = S3(k, 32, 16, 8); bm = bmesh.new(); a = [[bm.verts.new((b * (1 - .09 * (i % 2)) * math.cos(math.tau * i / m), b * (1 - .09 * (i % 2)) * math.sin(math.tau * i / m), z)) for i in range(m)] for b, z in ((.285, 1.04), (.255, h - .50))]
            for i in range(m): bm.faces.new((a[0][i], a[0][(i + 1) % m], a[1][(i + 1) % m], a[1][i]))
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces); k._add(bm, "shaft", sharp=20)
        k.lathe([(.255, h - .52), (.29, h - .48), (.27, h - .44), (.32, h - .30), (.45, h - .12), (.45, h - .10)], (0, 0, 0), "gold", n); k.box((.94, .94, .10), (0, 0, h - .05), (0, 0, 0), "shaft", .012); k.solid((2 * w, 2 * w, 1.0), (0, 0, .5)); k.solid((.50, .50, h - 1), (0, 0, .5 + h / 2))
    f.__doc__ = f"Column {h} m high, {kind}."; return f


def rail_level(k):
    """Railing panel 1.50 long (x, centred), 1.02 high, posts at both ends, a gold ring in the middle. Scale x for other lengths."""
    k.box((1.50, .05, .045), (0, 0, 1.0), (0, 0, 0), "gold", .012); n = S3(k, 11, 11, 5)
    for z in (.12, .84): k.box((1.46, .02, .03), (0, 0, z), (0, 0, 0), "body", 0)
    for s in (-1, 1): k.box((.04, .04, .99), (s * .725, 0, .495), (0, 0, 0), "body", .004)
    for i in range(n): x = -.66 + 1.32 * i / (n - 1); bar3(k, (x, 0, .12), (x, 0, .84), .008, "body", (6, 3, 3))
    if k.d < 2: k.tube([(.16 * math.cos(math.tau * i / 14), -.012, .48 + .16 * math.sin(math.tau * i / 14)) for i in range(14)], .010, "gold", closed=True, sides=4)
    k.solid((1.50, .06, 1.02), (0, 0, .51))


def rail_stair(run, rise, kind):
    def f(k):
        L = math.hypot(run, rise); a = -math.degrees(math.atan2(rise, run)); mid = lambda z: (run / 2, 0, rise / 2 + z); k.box((L, .05, .045), mid(.95), (0, a, 0), "gold", .012); k.box((L - .05, .02, .03), mid(.16), (0, a, 0), "body", 0); n = max(2, round(run / 1.25))
        if kind == "steel": k.box((L - .05, .02, .03), mid(.55), (0, a, 0), "body", 0)
        else:
            m = S3(k, int(run / .13), int(run / .26), int(run / .5))
            for i in range(m): x = run * (i + .5) / m; z = rise * (i + .5) / m; bar3(k, (x, 0, z + .16), (x, 0, z + .93), .008, "body", (6, 3, 3))
        for i in range(n + 1): k.box((.04, .04, .95), (run * i / n * .985 + .02, 0, rise * i / n + .47), (0, 0, 0), "body", .004)
        k.solid((L, .05, .92), mid(.50), (0, a, 0))
    f.__doc__ = f"Stair railing: foot at the origin, climbs along +x, run {run}, rise {rise}, hand rail 0.95 above the slope."; return f


def fence_yard(k):
    """Steel fence bay 2.00 long (x, centred), 1.86 high, pointed bars between two rails. Scale x for other lengths."""
    n = S3(k, 14, 14, 7)
    for s in (-1, 1): k.box((.06, .06, 1.86), (s * .97, 0, .93), (0, 0, 0), "body", .006); k.box((.08, .08, .04), (s * .97, 0, 1.88), (0, 0, 0), "body", .006)
    for z in (.18, 1.55): k.box((1.9, .03, .05), (0, 0, z), (0, 0, 0), "body", 0)
    for i in range(n):
        x = -.87 + 1.74 * i / (n - 1); k.box((.018, .018, 1.72), (x, 0, .94), (0, 0, 0), "body", 0)
        if k.d == 0: k.lathe([(.018, 0), (0, .06)], (x, 0, 1.79), "body", 4)
    k.solid((2.0, .06, 1.86), (0, 0, .93))


def gate_yard(k):
    """Gate leaf 3.70 long: hinge at the origin, towards +x, 2.0 high, steel sheet below, bars above."""
    n = S3(k, 22, 22, 9)
    for x in (.03, 1.85, 3.67): k.box((.06, .05, 1.9), (x, 0, 1.03), (0, 0, 0), "body", .006)
    for z in (.11, .95, 1.95): k.box((3.64, .05, .06), (1.85, 0, z), (0, 0, 0), "body", .006)
    k.box((3.58, .012, .80), (1.85, 0, .53), (0, 0, 0), "body", 0)
    for i in range(n): k.box((.016, .016, .96), (.14 + 3.42 * i / (n - 1), 0, 1.45), (0, 0, 0), "body", 0)
    k.solid((3.70, .05, 1.9), (1.85, 0, 1.03))


# ---------------------------------------------------------------- lounge, lobby, rooms
def bar_counter(k):
    """Bar counter module 1.60 long (x), 0.92 deep, 1.10 high; guests at -y. Fluted front, stone top, brass foot rail, light line under the top. Join modules end to end."""
    e = .015 if k.d == 0 else 0; n = S3(k, 16, 16, 6); k.box((1.60, .50, .92), (0, .10, .58), (0, 0, 0), "wood", 0); k.box((1.60, .40, .12), (0, .10, .06), (0, 0, 0), "stone", 0); k.box((1.60, .92, .06), (0, 0, 1.07), (0, 0, 0), "stone", e); k.box((1.60, .03, .025), (0, -.17, 1.025), (0, 0, 0), "glow", 0)
    for i in range(n): k.box((1.6 / n * .72, .035, .80), (-.8 + 1.6 * (i + .5) / n, -.165, .57), (0, 0, 0), "wood", e * .8)
    k.box((1.60, .012, .03), (0, -.188, .20), (0, 0, 0), "gold", 0); bar3(k, (-.80, -.36, .19), (.80, -.36, .19), .024, "gold", (10, 6, 3))
    for x in (-.4, .4): bar3(k, (x, -.36, .19), (x, -.15, .15), .012, "gold", (6, 4, 3))
    k.solid((1.60, .60, 1.08), (0, .06, .54)); k.solid((1.60, .92, .06), (0, 0, 1.07))


def bar_back(k):
    """Back bar module 1.60 long (x), 0.55 deep, 2.65 high, back on y 0: cupboards, stone top, mirror, three lit shelves with bottles."""
    e = .012 if k.d == 0 else 0; k.box((1.60, .50, .86), (0, -.25, .47), (0, 0, 0), "wood", 0); k.box((1.60, .55, .04), (0, -.275, .92), (0, 0, 0), "stone", e * .7); k.box((1.60, .02, 1.60), (0, -.011, 1.76), (0, 0, 0), "mirror", 0); k.box((1.60, .34, .12), (0, -.17, 2.59), (0, 0, 0), "wood", e)
    for s in (-1, 1): k.box((.04, .30, 1.66), (s * .78, -.15, 1.76), (0, 0, 0), "wood", 0); k.box((.72, .02, .72), (s * .39, -.508, .47), (0, 0, 0), "wood", e); k.box((.10, .02, .015), (s * .10, -.525, .72), (0, 0, 0), "mirror", 0)
    rng = random.Random(3); m = S3(k, 13, 9, 0)
    for j, z in enumerate((1.36, 1.78, 2.18)):
        k.box((1.52, .27, .03), (0, -.15, z), (0, 0, 0), "wood", 0); k.box((1.50, .015, .015), (0, -.026, z + .03), (0, 0, 0), "glow", 0)
        if k.d == 2: k.box((1.3, .10, .22), (0, -.15, z + .13), (0, 0, 0), "stone", 0); continue
        for i in range(m):
            x = -.68 + 1.36 * i / (m - 1); h = rng.uniform(.20, .29); r = rng.uniform(.032, .042); k.lathe([(r, 0), (r, h * .60), (r * .36, h * .76), (r * .36, h), (0, h)], (x, -.16 + rng.uniform(-.03, .03), z + .016), ("wood", "glow", "stone", "mirror")[(i * 3 + j) % 4], S3(k, 8, 5, 3))
    k.solid((1.60, .55, .94), (0, -.275, .47)); k.solid((1.60, .32, 1.72), (0, -.16, 1.79))


def stage(k):
    """Corner stage 5.36 x 3.66 x 0.36 with a step on the -x side, light line, curtain at the back (+y) and round the right corner to z 4.0; the band looks to -y."""
    n = S3(k, 18, 9, 4); k.box((5.36, 3.66, .30), (0, 0, .15), (0, 0, 0), "wood", 0)
    for i in range(n): k.box((5.40, 3.68 / n * .985, .06), (0, -1.83 + 3.66 * (i + .5) / n, .33), (0, 0, 0), "floor", .004 if k.d == 0 else 0)
    k.box((5.40, .025, .05), (0, -1.845, .28), (0, 0, 0), "gold", 0); k.box((5.30, .02, .035), (0, -1.842, .05), (0, 0, 0), "glow", 0); k.box((.45, 1.60, .18), (-2.90, 0, .09), (0, 0, 0), "wood", .01); k.box((.03, 1.60, .01), (-3.11, 0, .184), (0, 0, 0), "gold", 0)
    k.sheet(lambda u, v: (-2.62 + 5.24 * u, 1.72 + .055 * math.sin(u * math.pi * 24), .37 + 3.6 * v), 72, 1, "floor2", .008); k.sheet(lambda u, v: (2.60 + .045 * math.sin(u * math.pi * 8), 1.62 - 1.5 * u, .37 + 3.6 * v), 24, 1, "floor2", .008); k.box((5.36, .12, .26), (0, 1.70, 3.98), (0, 0, 0), "gold", .01)
    k.solid((5.36, 3.66, .36), (0, 0, .18)); k.solid((.45, 1.60, .18), (-2.90, 0, .09)); k.solid((5.3, .14, 3.6), (0, 1.74, 2.1))


def coat_rail(k):
    """Coat check rail 3.40 long (x), 0.50 deep, 1.90 high, with nine coats on hangers and two hats on the shelf."""
    for s in (-1, 1): bar3(k, (s * 1.66, 0, .05), (s * 1.66, 0, 1.72), .018, "metal"); k.box((.05, .50, .03), (s * 1.66, 0, .06), (0, 0, 0), "metal", .004); [k.lathe([(.03, -.012), (.03, .012)], (s * 1.66, y, .03), "metal", S3(k, 10, 6, 4), (0, 90, 0)) for y in (-.22, .22)]
    bar3(k, (-1.66, 0, 1.66), (1.66, 0, 1.66), .016, "metal"); k.box((3.36, .34, .02), (0, 0, 1.78), (0, 0, 0), "metal", 0); rng = random.Random(5)
    for i in range(9):
        x = -1.42 + i * .35 + rng.uniform(-.04, .04); w = rng.uniform(.40, .46); h = rng.uniform(.85, 1.15); mat = ("coat_a", "coat_b", "coat_c")[i % 3]
        k.sheet(lambda u, v, x=x, w=w, h=h: (x + .055 * math.sin(math.tau * u) * (1 + .4 * v), .5 * w * math.cos(math.tau * u) * (.62 + .38 * min(1, v * 6)) * (1 + .06 * v), 1.57 - .10 * abs(math.cos(math.tau * u)) * (1 - v) - h * v), 12, 4, mat, .008)
        if k.d == 0: k.tube([(x, 0, 1.56), (x, 0, 1.66), (x, .02, 1.685), (x, .035, 1.665)], .004, "metal", sides=4)
    for x, m in ((-1.0, "coat_a"), (.2, "coat_c")): k.lathe([(.17, 0), (.17, .012), (.10, .02), (.095, .11), (0, .12)], (x, 0, 1.79), m, S3(k, 18, 10, 6))
    k.solid((3.40, .50, 1.80), (0, 0, .90))


def counter_coat(k):
    """Counter board for a serving hatch 3.00 wide: stone top 3.20 x 0.72 on y 0 (wall middle), z 0 = top; ticket tray, bell, brass edge."""
    k.box((3.20, .72, .05), (0, 0, -.025), (0, 0, 0), "stone", .012); k.box((3.20, .012, .03), (0, -.365, -.025), (0, 0, 0), "gold", 0); k.box((.30, .20, .025), (.95, -.12, .0125), (0, 0, 8), "gold", .006); k.lathe([(.045, 0), (.045, .01), (.042, .03), (.02, .05), (.006, .055), (.006, .07), (0, .072)], (-.9, -.15, 0), "gold", S3(k, 16, 8, 5)); k.solid((3.20, .72, .05), (0, 0, -.025))


def cashier_desk(k):
    """Cashier's desk behind a window, 1.60 x 0.60 x 0.76, the clerk sits at -y: drawers, note tray, counting machine, screen."""
    k.box((1.60, .60, .04), (0, 0, .74), (0, 0, 0), "wood", .008)
    for s in (-1, 1):
        k.box((.40, .54, .68), (s * .58, .02, .38), (0, 0, 0), "body", .008)
        for j in range(3 if k.d < 2 else 0): k.box((.36, .015, .19), (s * .58, -.257, .16 + j * .215), (0, 0, 0), "body", .004); k.box((.12, .02, .012), (s * .58, -.272, .21 + j * .215), (0, 0, 0), "metal", 0)
    k.box((.40, .30, .06), (.10, .10, .79), (0, 0, 0), "body", .008); k.box((.22, .24, .20), (.60, .10, .86), (0, 0, -10), "metal", .015); k.box((.18, .02, .08), (.60, -.03, .92), (0, 0, -10), "glow", 0); k.box((.42, .03, .28), (-.48, .14, 1.0), (0, 0, 14), "body", .006); k.box((.38, .006, .24), (-.483, .121, 1.0), (0, 0, 14), "glow", 0); k.box((.05, .05, .14), (-.48, .16, .82), (0, 0, 0), "body", 0); k.solid((1.60, .60, .78), (0, 0, .39))


def monitor_wall(k):
    """Screens of a security room, 5.10 x 0.16 x 1.55, back on y 0, z 0 = lower edge: twelve camera pictures in a steel frame."""
    k.box((5.10, .12, 1.55), (0, -.06, .775), (0, 0, 0), "body", .01)
    for i in range(6):
        for j in range(2):
            x, z = -2.09 + i * .836, .41 + j * .735; a = (i * 5 + j * 3) % 4; q = (i * 7 + j * 11) % 5; k.box((.80, .04, .69), (x, -.13, z), (0, 0, 0), "body", .008 if k.d == 0 else 0); k.box((.75, .006, .62), (x, -.152, z), (0, 0, 0), "pic_a" if a else "pic_b", 0)
            if k.d < 2: k.box((.70, .004, .02), (x, -.157, z - .12 + q * .02), (0, 0, 0), "body", 0); k.box((.10 + q * .05, .004, .16), (x - .2 + q * .08, -.157, z - .10), (0, 0, 0), "body", 0); k.box((.12, .004, .10), (x + .22 - q * .05, -.157, z + .06), (0, 0, 0), "pic_b" if a else "pic_a", 0)
    k.solid((5.10, .16, 1.55), (0, -.08, .775))


def cubicle(k):
    """Toilet cubicle 1.25 wide (x), 1.50 deep, 2.08 high, back on y 0: side walls, front opening 1.06 wide with the door folded in against the right wall."""
    for s in (-1, 1): k.box((.03, 1.46, 1.88), (s * .61, -.75, 1.10), (0, 0, 0), "board", .004); k.box((.09, .03, 1.88), (s * .575, -1.485, 1.10), (0, 0, 0), "board", .004); k.box((.05, .05, .16), (s * .60, -.3, .08), (0, 0, 0), "metal", 0); k.box((.05, .05, .16), (s * .60, -1.46, .08), (0, 0, 0), "metal", 0); k.solid((.03, 1.46, 1.88), (s * .61, -.75, 1.10)); k.solid((.09, .03, 1.88), (s * .575, -1.485, 1.10))
    k.box((1.25, .04, .05), (0, -1.485, 2.06), (0, 0, 0), "metal", .004); k.box((.98, .03, 1.84), (.565, -.985, 1.10), (0, 0, 88), "board", .004); k.lathe([(.02, 0), (.02, .03)], (.55, -.6, 1.05), "metal", S3(k, 10, 6, 4), (0, -90, 0))


def table_prep(k):
    """Steel work table 2.20 x 0.80 x 0.90 with a lower shelf, boxes and a rack of glasses on it."""
    k.box((2.20, .80, .04), (0, 0, .88), (0, 0, 0), "steel", .008); k.box((2.10, .70, .02), (0, 0, .28), (0, 0, 0), "steel", 0); k.box((.50, .40, .24), (-.7, .02, .41), (0, 0, 4), "box", .008); k.box((.44, .36, .20), (-.1, 0, .39), (0, 0, -5), "box", .008); k.box((.50, .50, .10), (.6, .05, .95), (0, 0, 0), "box", .01)
    for x in (-1.02, 1.02):
        for y in (-.34, .34): bar3(k, (x, y, 0), (x, y, .86), .022, "steel")
    for i in range(16 if k.d < 2 else 0): k.lathe([(.033, 0), (.036, .10), (.030, .10)], (.42 + .12 * (i % 4), -.13 + .12 * (i // 4), 1.0), "steel", S3(k, 8, 5, 3))
    k.solid((2.20, .80, .90), (0, 0, .45))


def chandelier(k):
    """Great chandelier, hangs from z 0 down to -1.75, 1.90 across: two brass rings with glowing bands and glass rods."""
    k.lathe([(.16, -.05), (.16, 0)], (0, 0, 0), "metal", S3(k, 20, 10, 6)); bar3(k, (0, 0, -.05), (0, 0, -1.35), .018, "metal"); k.lathe([(0, -1.75), (.06, -1.70), (.04, -1.62), (.10, -1.56), (.02, -1.46)], (0, 0, 0), "metal", S3(k, 16, 8, 5))
    for r, z, h, n in ((.92, -1.05, .16, 32), (.55, -1.42, .16, 24)):
        m = (n, n // 2, 8)[k.d]; ring = lambda q, zz: [(q * math.cos(math.tau * i / m), q * math.sin(math.tau * i / m), zz) for i in range(m)]; k.tube(ring(r, z), .022, "metal", closed=True, sides=S3(k, 6, 4, 3)); k.tube(ring(r, z - h), .016, "metal", closed=True, sides=S3(k, 6, 4, 3)); k.lathe([(r - .04, z - h), (r - .04, z)], (0, 0, 0), "glow", m); c = S3(k, n, n // 2, 0)
        for i in range(c): a = math.tau * (i + .5) / c; k.box((.028, .012, .26), (r * math.cos(a), r * math.sin(a), z - h - .15), (0, 0, math.degrees(a) + 90), "crystal", 0)
        for i in range(4): a = math.tau * i / 4 + .4; bar3(k, (0, 0, -.30), (r * math.cos(a), r * math.sin(a), z), .008, "metal", (5, 3, 3))


def lamp_long(k):
    """Lamp over a gaming table, 1.50 long (x), hangs from z 0 down to -1.70 on two rods: trough shade with a glowing underside."""
    k.box((.70, .12, .035), (0, 0, -.018), (0, 0, 0), "metal", .006); k.prism([(-.21, 0), (.21, 0), (.10, .20), (-.10, .20)], 1.50, (0, 0, -1.66), (0, 0, 90), "shade", .010); k.box((1.46, .38, .016), (0, 0, -1.664), (0, 0, 0), "glow", 0)
    for s in (-1, 1): bar3(k, (s * .28, 0, -.03), (s * .52, 0, -1.44), .009, "metal", (6, 4, 3)); k.box((1.54, .03, .03), (0, s * .21, -1.655), (0, 0, 0), "metal", 0)


def lamp_dish(k):
    """Round lamp over a gaming table, 0.80 across, hangs from z 0 down to -1.70: dish with a glowing lens."""
    n = S3(k, 28, 14, 8); k.lathe([(.08, -.03), (.08, 0)], (0, 0, 0), "metal", S3(k, 14, 8, 5)); bar3(k, (0, 0, -.02), (0, 0, -1.40), .010, "metal"); k.lathe([(.39, -1.68), (.40, -1.66), (.30, -1.52), (.10, -1.42), (.03, -1.38)], (0, 0, 0), "shade", n); k.lathe([(0, -1.70), (.36, -1.675), (.37, -1.66)], (0, 0, 0), "glow", n); k.tube([(.395 * math.cos(math.tau * i / 24), .395 * math.sin(math.tau * i / 24), -1.67) for i in range(0, 24, (1, 2, 4)[k.d])], .012, "metal", closed=True, sides=S3(k, 6, 4, 3))


def lamp_trio(k):
    """Three small shades on a brass bar, 1.40 long (x), hangs from z 0 down to -1.69."""
    k.lathe([(.09, -.03), (.09, 0)], (0, 0, 0), "metal", S3(k, 14, 8, 5)); bar3(k, (0, 0, -.02), (0, 0, -1.30), .011, "metal"); bar3(k, (-.55, 0, -1.30), (.55, 0, -1.30), .012, "metal")
    for x in (-.52, 0, .52): bar3(k, (x, 0, -1.30), (x, 0, -1.46), .008, "metal", (6, 4, 3)); k.lathe([(.17, -1.68), (.10, -1.46), (.03, -1.44)], (x, 0, 0), "shade", S3(k, 20, 10, 6)); k.lathe([(0, -1.69), (.155, -1.675), (.155, -1.67)], (x, 0, 0), "glow", S3(k, 18, 10, 6))


def stool_barrel(k):
    """Drum-shaped bar stool with a low wrap-round back, 0.52 x 0.52 x 0.96, seat at 0.69."""
    n = S3(k, 22, 12, 7); k.lathe([(.20, 0), (.20, .02), (.17, .03), (.15, .30), (.17, .57)], (0, 0, 0), "wood", n); k.tube([(.215 * math.cos(math.tau * i / 18), .215 * math.sin(math.tau * i / 18), .24) for i in range(0, 18, (1, 2, 3)[k.d])], .012, "metal", closed=True, sides=S3(k, 6, 4, 3)); k.lathe([(.20, .57), (.24, .60), (.24, .65), (.19, .685), (0, .69)], (0, 0, 0), "hide", n); k.sheet(lambda u, v: (.245 * math.sin((u - .5) * 3.4), .245 * math.cos((u - .5) * 3.4), .64 + v * (.32 - .10 * (2 * u - 1) ** 2)), 14, 3, "hide", .05); k.solid((.44, .44, .69), (0, 0, .345)); k.solid((.44, .08, .28), (0, .23, .82))


# ---------------------------------------------------------------- games arcade: fittings, no games
def wall_panel(kind):
    def f(k):
        k.box((1.80, .05, 1.50), (0, -.025, .75), (0, 0, 0), "body", .010); T = lambda pts, m, r=.016, c=False: k.tube([(x, -.068, z) for x, z in pts], r, m, closed=c, sides=S3(k, 6, 4, 3))
        T([(-.84, .06), (.84, .06), (.84, 1.44), (-.84, 1.44)], "neon_a", .013, True); C = lambda x, z, r, n: [(x + r * math.cos(math.tau * i / n), z + r * math.sin(math.tau * i / n)) for i in range(n)]; n = S3(k, 24, 12, 7)
        if kind == "wave":
            for j in range(3): T([(-.70 + 1.4 * i / n, .34 + j * .17 + .09 * math.sin(i / n * math.pi * 4 + j)) for i in range(n + 1)], ("neon_b", "neon_a")[j % 2])
            T(C(.35, 1.08, .20, n), "neon_b", .018, True)
        elif kind == "star":
            for x, z, r in ((-.42, .92, .36), (.44, .58, .26), (.40, 1.16, .13)): T([(x + (r if i % 2 == 0 else r * .42) * math.sin(math.pi * i / 5), z + (r if i % 2 == 0 else r * .42) * math.cos(math.pi * i / 5)) for i in range(10)], "neon_b", .016, True)
        else:   # rings and bars
            for i, r in enumerate((.42, .29, .16)): T(C(-.30, .75, r, n), ("neon_b", "neon_a")[i % 2], .016, True)
            for i in range(5): T([(.32 + i * .10, .32), (.32 + i * .10, .60 + .16 * ((i * 3) % 4))], ("neon_b", "neon_a")[i % 2], .018)
        k.solid((1.80, .08, 1.50), (0, -.04, .75))
    f.__doc__ = f"Neon wall panel 1.80 x 0.09 x 1.50 for the arcade, back on y 0, hang its lower edge (z 0) at about 2.3 m: {kind}."; return f


def desk_change(k):
    """Change desk of an arcade, 1.60 x 1.10 x 2.45, guests at -y: counter with a glass screen on top, lit head board (blank face at y -0.575, z 2.30), coin trays."""
    k.box((1.60, .50, 1.02), (0, -.28, .51), (0, 0, 0), "body", .02); k.box((1.70, .66, .05), (0, -.28, 1.045), (0, 0, 0), "top", .012); k.box((1.52, .012, .95), (0, -.28, 1.56), (0, 0, 0), "glass", 0); k.box((.40, .03, .012), (0, -.28, 1.09), (0, 0, 0), "metal", 0)
    for s in (-1, 1): k.box((.05, .05, 1.28), (s * .78, -.28, 1.70), (0, 0, 0), "metal", .006); k.box((.30, .22, .05), (s * .42, -.10, 1.09), (0, 0, 0), "metal", .008); k.box((.05, 1.02, 1.0), (s * .775, .04, .50), (0, 0, 0), "body", .01)
    k.box((1.70, .60, .30), (0, -.27, 2.30), (0, 0, 0), "body", .02)
    for z in (2.17, 2.43): k.box((1.60, .015, .02), (0, -.575, z), (0, 0, 0), "glow", 0)
    for i in range(6 if k.d < 2 else 0): k.box((.20, .012, .62), (-.66 + i * .264, -.535, .52), (0, 0, 0), "top" if i % 2 else "metal", .004)
    k.solid((1.60, .60, 1.05), (0, -.28, .525)); k.solid((1.60, .10, 1.35), (0, -.28, 1.72)); k.solid((1.70, .60, .30), (0, -.27, 2.30)); [k.solid((.05, 1.02, 1.0), (s * .775, .04, .50)) for s in (-1, 1)]


def counter_prize(k):
    """Prize counter 2.40 (x) x 0.65 x 1.05, customers at -y: glazed front with three shelves of small prizes, lit from above."""
    k.box((2.40, .65, .14), (0, 0, .07), (0, 0, 0), "body", .01); k.box((2.40, .65, .05), (0, 0, 1.03), (0, 0, 0), "body", .012); k.box((2.40, .06, .90), (0, .295, .56), (0, 0, 0), "body", 0); k.box((2.34, .010, .86), (0, -.31, .57), (0, 0, 0), "glass", 0); k.box((2.34, .02, .02), (0, -.27, .995), (0, 0, 0), "glow", 0); rng = random.Random(8); n = S3(k, 12, 8, 4)
    for x in (-1.18, 0, 1.18): k.box((.04, .65, .90), (x, 0, .56), (0, 0, 0), "body", .004)
    for j, z in enumerate((.14, .42, .70)):
        if j: k.box((2.32, .44, .015), (0, .03, z), (0, 0, 0), "body", 0)
        for i in range(n):
            x = -1.06 + 2.12 * i / (n - 1); q = rng.randrange(3); m = ("red", "blue")[(i + j) % 2]; r = rng.uniform(.05, .08); c = S3(k, 8, 5, 4)
            if q == 0: k.box((r * 1.6, r * 1.5, r * 2), (x, -.04, z + .008 + r), (0, 0, rng.uniform(-20, 20)), m, 0)
            elif q == 1: k.lathe([(0, 0), (r * .7, r * .3), (r, r), (r * .7, r * 1.7), (0, r * 2)], (x, -.04, z + .008), m, c)
            else: k.lathe([(r, 0), (r * .8, r * .9), (0, r * 1.1)], (x, -.04, z + .008), m, c); k.lathe([(0, 0), (r * .6, r * .4), (0, r)], (x, -.04, z + .008 + r), m, c)
    k.solid((2.40, .65, 1.05), (0, 0, .525))


def shelf_prizes(k):
    """Prize wall 2.40 x 0.40 x 2.33, back on y 0: four boards with soft toys and boxes, light line at the top."""
    k.box((2.40, .03, 2.30), (0, -.015, 1.15), (0, 0, 0), "body", 0); k.box((2.40, .40, .06), (0, -.20, 2.30), (0, 0, 0), "body", .008); k.box((2.30, .03, .025), (0, -.36, 2.255), (0, 0, 0), "glow", 0); rng = random.Random(4)
    for s in (-1, 1): k.box((.04, .38, 2.30), (s * 1.18, -.20, 1.15), (0, 0, 0), "body", .004)
    for j, z in enumerate((.10, .68, 1.20, 1.70)):
        k.box((2.34, .36, .03), (0, -.19, z), (0, 0, 0), "body", 0); n = (5, 6, 6, 6)[j] if k.d < 2 else 3; c = S3(k, 9, 6, 4)
        for i in range(n):
            x = -1.05 + 2.1 * (i + .5) / n; m = ("red", "blue")[(i + j) % 2]; r = rng.uniform(.10, .13) * (1.25 if j == 0 else 1)
            if (i + j) % 4 == 3: k.box((r * 1.8, .20, r * 2.2), (x, -.19, z + .015 + r * 1.1), (0, 0, rng.uniform(-8, 8)), m, .008 if k.d == 0 else 0); continue
            k.lathe([(0, 0), (r * .8, r * .25), (r, r * .8), (r * .6, r * 1.5), (0, r * 1.7)], (x, -.19, z + .015), m, c); k.lathe([(0, 0), (r * .6, r * .3), (r * .66, r * .7), (0, r * 1.25)], (x, -.20, z + r * 1.45), m, c)   # sitting toy: body, head, ears, feet
            for s in (-1, 1) if k.d == 0 else (): k.lathe([(0, 0), (r * .24, r * .2), (0, r * .4)], (x + s * r * .48, -.19, z + r * 2.45), m, 5); k.lathe([(0, 0), (r * .3, r * .3), (0, r * .6)], (x + s * r * .55, -.30, z + .02), m, 5)
    k.solid((2.40, .40, 2.30), (0, -.20, 1.15))


def counter_snack(k):
    """Snack bar 2.60 (x) x 0.75 x 1.52, customers at -y: panelled front, steel top, warmer with buns, popcorn box, drink taps, till."""
    k.box((2.60, .66, 1.0), (0, .04, .50), (0, 0, 0), "body", .012); k.box((2.60, .75, .05), (0, 0, 1.025), (0, 0, 0), "steel", .010); k.box((2.60, .02, .06), (0, -.295, .06), (0, 0, 0), "steel", 0)
    for i in range(5): k.box((.40, .02, .74), (-1.04 + i * .52, -.298, .52), (0, 0, 0), "panel", .008 if k.d == 0 else 0)
    for z in (1.07, 1.42): k.box((.62, .44, .04), (-.85, .08, z), (0, 0, 0), "steel", 0)
    for a in (-1, 1):
        for b in (-1, 1): k.box((.03, .03, .32), (-.85 + a * .29, .08 + b * .20, 1.25), (0, 0, 0), "steel", 0)
    k.box((.50, .02, .02), (-.85, .08, 1.395), (0, 0, 0), "glow", 0)
    for i in range(8 if k.d < 2 else 0): k.lathe([(.05, 0), (.06, .025), (.045, .055), (0, .065)], (-1.05 + .13 * (i % 4), .0 + .13 * (i // 4), 1.09), "panel", S3(k, 10, 6, 4))
    k.box((.36, .36, .06), (0, .10, 1.08), (0, 0, 0), "panel", .008); k.box((.30, .30, .16), (0, .10, 1.19), (0, 0, 0), "glow", .04); k.box((.38, .38, .06), (0, .10, 1.49), (0, 0, 0), "panel", .012); [k.box((.02, .02, .40), (a * .17, .10 + b * .17, 1.29), (0, 0, 0), "steel", 0) for a in (-1, 1) for b in (-1, 1)]
    k.box((.36, .22, .34), (.58, .16, 1.22), (0, 0, 0), "steel", .02); [bar3(k, (.47 + i * .11, .05, 1.30), (.47 + i * .11, 0, 1.22), .012, "panel", (6, 4, 3)) for i in range(3)]; k.box((.34, .30, .12), (1.05, .08, 1.11), (0, 0, 0), "panel", .012); k.box((.28, .10, .10), (1.05, .20, 1.22), (-20, 0, 0), "panel", .01); k.solid((2.60, .75, 1.05), (0, 0, .525)); k.solid((2.2, .40, .40), (0, .10, 1.25))


def awning(k):
    """Striped shop awning 3.60 wide (x), back on y 0 with its upper edge at z 0, falling 0.45 to y -1.20, valance below, two steel arms."""
    n = S3(k, 24, 12, 6); k.sheet(lambda u, v: ((u - .5) * 3.6, -1.2 * v, -.45 * v - .03 * math.sin(math.pi * v)), 4, 8, "cloth", .012, None, lambda u, v: (u * 1.8, v * .5)); k.sheet(lambda u, v: ((u - .5) * 3.6, -1.205, -.45 - v * (.15 + .04 * abs(math.sin(u * math.pi * 12)))), n * (1, 2, 4)[k.d], 1, "cloth", .008, None, lambda u, v: (u * 1.8, .5 + v * .1)); bar3(k, (-1.8, -1.2, -.455), (1.8, -1.2, -.455), .016, "metal")
    for s in (-1, 1): bar3(k, (s * 1.72, -.02, -.62), (s * 1.72, -1.19, -.46), .013, "metal"); k.sheet(lambda u, v, s=s: (s * 1.795, -1.2 * u, -.45 * u - (.62 - .02) * v * (1 - u) - .10 * v * u), 6, 1, "cloth", .006, None, lambda u, v: (.03, v))
    k.box((3.64, .04, .05), (0, -.02, 0), (0, 0, 0), "metal", .006); k.solid((3.6, 1.2, .06), (0, -.6, -.24), (20.5, 0, 0))


def marquee(k):
    """Marquee of the arcade over its doors, 6.60 wide, back on y 0, reaching to y -2.10, 0.65 high (z 0 = soffit): blank white front at y -2.10, z 0.33, bulbs below, light lines."""
    k.box((6.60, 2.10, .58), (0, -1.05, .32), (0, 0, 0), "white", .02)
    for z in (.03, .62): k.box((6.66, 2.16, .05), (0, -1.05, z), (0, 0, 0), "body", .010)
    for z in (.085, .565): k.tube([(-3.32, 0, z), (-3.32, -2.13, z), (3.32, -2.13, z), (3.32, 0, z)], .022, "neon", sides=S3(k, 6, 4, 3))
    for i in range(7):
        for j in range(3): k.lathe([(0, -.055), (.045, -.02), (.05, .01)], (-2.7 + i * .9, -.45 - j * .62, 0), "glow", S3(k, 8, 5, 4))
    k.solid((6.60, 2.10, .60), (0, -1.05, .32))


def fin_sign(k):
    """Vertical fin sign on an arcade front: 1.50 wide, 0.55 deep, 6.0 high, back on y 0, blank face at y -0.55, neon at both edges, stepped white cap."""
    k.box((1.50, .55, 5.60), (0, -.275, 2.80), (0, 0, 0), "body", .02); k.box((1.60, .62, .12), (0, -.28, .06), (0, 0, 0), "white", .015)
    for w, d, z in ((1.80, .70, 5.67), (1.30, .56, 5.81), (.70, .40, 5.95)): k.box((w, d, .14), (0, -.28, z), (0, 0, 0), "white", .015)
    for s in (-1, 1): bar3(k, (s * .68, -.575, .30), (s * .68, -.575, 5.45), .025, "neon"); bar3(k, (s * .755, -.27, .30), (s * .755, -.27, 5.45), .02, "neon", (6, 4, 3))
    k.solid((1.50, .55, 5.8), (0, -.275, 2.9))


def booth_party(k):
    """Party table for eight, 2.36 (x) x 1.56 x 0.77: laminate table and two padded benches, one on each long side."""
    k.box((2.30, .74, .045), (0, 0, .74), (0, 0, 0), "top", .02); k.box((2.32, .76, .025), (0, 0, .73), (0, 0, 0), "metal", .010); [k.lathe([(.22, 0), (.22, .02), (.045, .05), (.045, .70), (.12, .72)], (x, 0, 0), "metal", S3(k, 18, 10, 6)) for x in (-.7, .7)]
    for s in (-1, 1):
        k.cushion((2.36, .36, .10), (0, s * .60, .43), mat="hide"); k.box((2.30, .30, .05), (0, s * .60, .375), (0, 0, 0), "top", .008); k.solid((2.36, .36, .47), (0, s * .60, .235))
        for x in (-.95, .95): k.box((.05, .26, .36), (x, s * .60, .18), (0, 0, 0), "metal", .008)
    k.solid((2.30, .74, .78), (0, 0, .39))


BB = {"body": "cas_bronze", "gold": "cas_brass", "glow": "fun_glow_warm"}; BK = {"body": "cas_lacquer_black", "gold": "cas_chrome", "glow": "fun_glow_aqua"}; BR = {"body": "cas_lacquer_red", "gold": "cas_brass", "glow": "fun_glow_yellow"}
FAR = dict(switch=(0, 90, 260), surface="metal"); MID = dict(switch=(0, 55, 150), surface="metal"); WOOD = dict(switch=(0, 55, 150))
if Path(sys.argv[0]).name != "kit_casino2.py": make = lambda *a, **b: None   # __only_here__ kit_casino3.py takes only the tools and materials
make("canopy_street_deco", canopy_street, {"bronze": BB, "black": BK, "red": BR}, **FAR); make("sign_blade_neon", sign_blade, {"red": BR, "bronze": BB, "black": BK}, **FAR); make("sign_panel_neon", sign_panel, {"bronze": BB, "red": BR, "black": BK}, **FAR)
make("canopy_valet_deco", canopy_valet, {"bronze": {**BB, "stone": "stone_lime"}, "black": {**BK, "stone": "stone_dark"}}, **FAR)
make("case_poster_lit", poster_case, {v: {**BB, "paper": f"canvas_{v}"} for v in ("red", "navy", "green")}, **MID)
EN = {"bronze": {"body": "cas_bronze", "gold": "cas_brass", "glass": "glass_clear"}, "white": {"body": "metal_white", "gold": "metal_turq", "glass": "glass_clear"}}; make("entrance_glazed", entrance_frame, EN, **MID); make("entrance_leaf", entrance_leaf, EN, **MID)
make("window_tall_fan", window_tall, {"bronze": {**EN["bronze"], "stone": "stone_lime"}, "white": {**EN["white"], "stone": "stone_white"}}, **FAR)
make("window_show_drapes", window_show, {v: {"body": "cas_bronze", "gold": "cas_brass", "drape": f"canvas_{v}", "lit": "cas_room_glow", "glass": "glass_clear"} for v in ("red", "navy", "sand")}, **MID)
make("canopy_dock_steel", canopy_dock, {"bronze": {**BB, "glow": "fun_glow_white"}, "grey": {"body": "metal_grey", "gold": "cas_steel", "glow": "fun_glow_white"}}, **MID); make("door_roller_up", door_roller, {"grey": {"body": "metal_grey", "slat": "cas_steel"}, "green": {"body": "metal_black", "slat": "metal_green"}}, **MID); make("duct_roof", duct_roof, {"steel": {"steel": "cas_steel", "dark": "metal_black"}, "grey": {"steel": "metal_grey", "dark": "metal_black"}}, **MID)
CS = {"lime": {"foot": "cas_lacquer_black", "shaft": "stone_lime", "gold": "cas_brass"}, "dark": {"foot": "wood_dark", "shaft": "stone_dark", "gold": "cas_brass"}, "red": {"foot": "wood_dark", "shaft": "cas_lacquer_red", "gold": "cas_brass"}}
for _k in ("round", "fluted", "square"):
    for _w, _h in (("lobby", 4.15), ("hall", 4.62)): make(f"column_{_k}_{_w}", column(_h, _k), CS if _k != "square" else {v: s for v, s in CS.items()}, switch=(0, 55, 150), surface="concrete")
RS = {"black": {"body": "metal_black", "gold": "cas_brass"}, "bronze": {"body": "cas_bronze", "gold": "cas_steel"}}
make("rail_panel_ring", rail_level, RS, **MID); make("rail_stair_house", rail_stair(3.64, 2.23, "house"), RS, **MID); make("rail_stair_roof", rail_stair(5.46, 3.72, "steel"), RS, **MID); make("rail_stair_yard", rail_stair(4.59, 2.89, "steel"), RS, **MID)
make("fence_steel_bay", fence_yard, {"black": {"body": "metal_black"}, "green": {"body": "metal_green"}, "grey": {"body": "metal_grey"}}, **MID); make("gate_yard_leaf", gate_yard, {"black": {"body": "metal_black"}, "green": {"body": "metal_green"}}, **MID)
WB = {"walnut": ("wood_dark", "cas_lacquer_black", "cas_brass"), "green": ("paint_green", "stone_lime", "cas_brass"), "teak": ("wood_teak", "stone_dark", "cas_chrome")}
make("bar_counter_fluted", bar_counter, {v: {"wood": a, "stone": b, "gold": c, "glow": "cas_glow_soft"} for v, (a, b, c) in WB.items()}, **WOOD); make("bar_back_lit", bar_back, {v: {"wood": a, "stone": b, "mirror": "mirror", "glow": "cas_glow_soft"} for v, (a, b, c) in WB.items()}, **WOOD)
make("stage_lounge", stage, {"red": {"wood": "wood_dark", "floor": "wood_teak", "gold": "cas_brass", "glow": "fun_glow_aqua", "floor2": "canvas_red"}, "navy": {"wood": "wood_dark", "floor": "wood_pale", "gold": "cas_brass", "glow": "fun_glow_pink", "floor2": "canvas_navy"}}, **WOOD)
make("rail_coats", coat_rail, {v: {"metal": f"cas_{m}", "coat_a": f"canvas_{a}", "coat_b": f"canvas_{b}", "coat_c": f"canvas_{c}"} for v, m, a, b, c in (("dark", "steel", "black", "navy", "grey"), ("warm", "brass", "sand", "red", "black"), ("mixed", "steel", "green", "grey", "butter"))}, **WOOD); make("counter_hatch_stone", counter_coat, {"black": {"stone": "cas_lacquer_black", "gold": "cas_brass"}, "lime": {"stone": "stone_lime", "gold": "cas_brass"}}, **WOOD)
make("desk_cashier", cashier_desk, {"dark": {"wood": "wood_dark", "body": "metal_black", "metal": "cas_steel", "glow": "fun_glow_aqua"}, "teak": {"wood": "wood_teak", "body": "metal_grey", "metal": "cas_steel", "glow": "fun_glow_aqua"}}, **WOOD); make("wall_monitors", monitor_wall, {"black": {"body": "metal_black", "pic_a": "cas_pic_a", "pic_b": "cas_pic_b"}, "grey": {"body": "metal_grey", "pic_a": "cas_pic_a", "pic_b": "cas_pic_b"}}, **MID)
make("cubicle_toilet", cubicle, {v: {"board": f"plastic_{v}", "metal": "cas_steel"} for v in ("navy", "green", "sand")}, **WOOD); make("table_prep_steel", table_prep, {"grey": {"steel": "cas_steel", "box": "plastic_grey"}, "red": {"steel": "cas_steel", "box": "plastic_red"}}, **MID)
LS = {v: {"metal": "cas_brass", "shade": s, "glow": "fun_glow_warm"} for v, s in (("black", "cas_lacquer_black"), ("green", "metal_green"), ("red", "cas_lacquer_red"))}
make("light_gaming_long", lamp_long, LS, **MID); make("light_gaming_dish", lamp_dish, LS, **MID); make("light_gaming_trio", lamp_trio, LS, **MID); make("light_chandelier_rings", chandelier, {"brass": {"metal": "cas_brass", "glow": "fun_glow_warm", "crystal": "glass_clear"}, "chrome": {"metal": "cas_chrome", "glow": "fun_glow_white", "crystal": "glass_clear"}}, **MID)
make("stool_bar_barrel", stool_barrel, {v: {"wood": f"wood_{w}", "hide": f"cas_hide_{v}", "metal": "cas_brass"} for v, w in (("tan", "dark"), ("oxblood", "teak"), ("cream", "dark"), ("navy", "dark"))})
for _k in ("wave", "star", "rings"): make(f"panel_neon_{_k}", wall_panel(_k), {v: {"body": f"plastic_{b}", "neon_a": f"fun_glow_{x}", "neon_b": f"fun_glow_{y}"} for v, b, x, y in (("navy", "navy", "aqua", "pink"), ("black", "black", "pink", "yellow"), ("turq", "turq", "yellow", "white"))}, **MID)
AR = (("turq", "turq", "white"), ("red", "red", "butter"), ("navy", "navy", "coral")); make("desk_change_arcade", desk_change, {v: {"body": f"plastic_{b}", "top": f"plastic_{t}", "metal": "cas_chrome", "glass": "glass_clear", "glow": "fun_glow_white"} for v, b, t in AR}, **MID)
make("counter_prizes", counter_prize, {v: {"body": f"plastic_{b}", "glass": "glass_clear", "glow": "fun_glow_white", "red": f"canvas_{r}", "blue": "canvas_sky"} for v, b, r in (("turq", "turq", "coral"), ("red", "red", "butter"), ("navy", "navy", "red"))}, **MID); make("shelf_prizes", shelf_prizes, {v: {"body": f"plastic_{b}", "glow": "fun_glow_white", "red": f"canvas_{x}", "blue": f"canvas_{y}"} for v, b, x, y in (("turq", "turq", "coral", "butter"), ("red", "red", "butter", "sky"), ("navy", "navy", "foam", "red"))}, **MID)
make("counter_snacks", counter_snack, {v: {"body": f"plastic_{b}", "panel": f"plastic_{p}", "steel": "cas_steel", "glow": "fun_glow_warm"} for v, b, p in (("red", "white", "red"), ("turq", "white", "turq"), ("navy", "sand", "navy"))}, **MID)
make("marquee_arcade", marquee, {v: {"white": "metal_white", "body": f"metal_{b}", "neon": f"fun_glow_{n}", "glow": "fun_glow_warm"} for v, b, n in (("turq", "turq", "aqua"), ("coral", "coral", "pink"))}, **FAR); make("sign_fin_neon", fin_sign, {v: {"body": f"metal_{b}", "white": "metal_white", "neon": f"fun_glow_{n}"} for v, b, n in (("turq", "turq", "pink"), ("coral", "coral", "aqua"))}, **FAR)
make("booth_party", booth_party, {v: {"top": f"plastic_{t}", "metal": "cas_chrome", "hide": f"plastic_{v}"} for v, t in (("red", "white"), ("turq", "butter"), ("coral", "sky"))})
make("awning_striped", awning, {v: {"cloth": f"canvas_striped_{v}", "metal": "cas_steel"} for v in ("stripe", "coral", "navy")}, **MID)
from kit_core import make
