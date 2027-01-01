"""Finer pieces for The Meridian: polished doors, raised-letter boards, straight drapes, paintings. Run: python blender_run.py kit_casino3.py [textures] [model ...] ; python kit_casino_install.py"""
import sys
_art = "textures" in sys.argv; sys.argv = [a for a in sys.argv if a != "textures"]
from kit_casino2 import *


def paintings():
    """Four oil-like pictures of 512 px in one image of 1024: city at night, coast at dusk, golden fans, mountain lake."""
    n = 512; y, x = np.mgrid[0:n, 0:n] / n; out = np.zeros((1024, 1024, 3)); rng = np.random.default_rng(11); L = lambda a, b, t: np.array(a)[None, None] * (1 - t[..., None]) + np.array(b)[None, None] * t[..., None]
    fbm = lambda s, c: sum(noise(n, c * 2 ** i, c * 2 ** i, s + i) / 2 ** i for i in range(4)); line = lambda s, c: sum(np.interp(np.arange(n) / n * c * 2 ** i, np.arange(c * 2 ** i + 2), np.random.default_rng(s + i).uniform(-1, 1, c * 2 ** i + 2)) / 2 ** i for i in range(5))[None, :]
    dab = noise(n, 90, 30, 40) * .5 + noise(n, 40, 120, 41) * .5; brush = lambda p: np.clip(p + dab[..., None] * 13 + rng.normal(0, 2.5, (n, n, 1)), 0, 255)
    # city at night: moon, two rows of towers with lit windows, river with broken reflections
    p = L((12, 18, 48), (96, 66, 104), np.clip(y / .62 + fbm(1, 3) * .10, 0, 1)); d = np.hypot(x - .74, y - .20); p += (np.clip(1 - d / .34, 0, 1) ** 2)[..., None] * np.array([70, 66, 60]); p[d < .062] = (246, 236, 206); g = np.random.default_rng(5)
    for row, (base, tone) in enumerate((((.62), (34, 34, 66)), ((.64), (14, 15, 34)))):
        a = -.02
        while a < 1:
            w = g.uniform(.05, .11); h = g.uniform(.12, .34 if row else .42); m = (x > a) & (x < a + w) & (y > base - h) & (y < .64); p[m] = tone
            if g.random() < .4: p[(np.abs(x - a - w / 2) < w * .28) & (y > base - h - .04) & (y < base - h)] = tone; p[(np.abs(x - a - w / 2) < .003) & (y > base - h - .11) & (y < base - h)] = tone
            wx, wy = ((x - a) / .0135).astype(int), ((y - base + h) / .020).astype(int); lit = np.sin(wx * 12.99 + wy * 78.2 + a * 400) * 43758.5; lit = (lit - np.floor(lit)) > (.62 if row else .74); fx, fy = ((x - a) / .0135) % 1, ((y - base + h) / .020) % 1; p[m & lit & (fx > .3) & (fx < .8) & (fy > .3) & (fy < .8)] = (250, 200, 110) if row else (196, 150, 104); a += w * g.uniform(.85, 1.1)
    m = y > .64; ry = np.clip(((1.28 - y) * n).astype(int), 0, n - 1); rx = np.clip((np.arange(n)[None, :] + (noise(n, 6, 60, 9) * 9)).astype(int), 0, n - 1); refl = p[ry, rx]; p[m] = (refl * .62 + np.array([10, 16, 40]) * .5)[m]; out[:n, :n] = brush(p)
    # coast at dusk: low sun, three capes, glitter, foam
    p = L((60, 74, 128), (250, 172, 96), np.clip(y / .5 + fbm(20, 3) * .16, 0, 1) ** 1.3); d = np.hypot(x - .40, (y - .43)); p += (np.clip(1 - d / .42, 0, 1) ** 2)[..., None] * np.array([90, 60, 10]); p[d < .050] = (255, 240, 190); cl = np.clip(noise(n, 4, 16, 25) + noise(n, 8, 30, 26) * .6 - .35, 0, 1) * np.clip(1 - y / .42, 0, 1); p = p * (1 - cl[..., None] * .6) + np.array([240, 134, 110]) * cl[..., None] * .6
    sea = y > .5; p[sea] = L((214, 134, 100), (18, 44, 78), np.clip((y - .5) / .42, 0, 1) ** .6)[sea]; gl = sea & (noise(n, 14, 110, 27) > .25 + np.abs(x - .40) * 3.2 - (y - .5) * .8); p[gl] = (255, 214, 150)
    for q, (lo, amp, tone) in enumerate(((.46, .035, (120, 92, 120)), (.45, .06, (74, 60, 88)), (.50, .13, (30, 32, 48)))): h = lo + line(60 + q, 3) * amp * .5 - np.clip((x - (.55 + q * .12)) * (.35 + q * .5), -.4, .34); p[(y > h) & (y < .505 + q * .035 + line(70 + q, 9) * .006)] = tone
    sand = y > .90 + line(80, 4) * .03; p[sand] = (92, 72, 62); p[(np.abs(y - .90 - line(80, 4) * .03) < .006 + noise(n, 30, 30, 81) * .005)] = (236, 214, 200); out[:n, n:] = brush(p)
    # golden fans on teal
    p = np.zeros((n, n, 3)) + (10, 46, 54) + fbm(90, 4)[..., None] * 10
    for q, (cx, cy, r) in enumerate(((.5, .98, .86), (.02, .66, .46), (.98, .66, .46), (.5, .52, .40), (.20, .28, .26), (.80, .28, .26))):
        d = np.hypot(x - cx, y - cy); a = np.arctan2(cy - y, x - cx); m = (d < r) & (a > -.02); k = np.floor(np.clip(a, 0, math.pi) / math.pi * 13).astype(int); f = d / r; base = np.where((k % 2 == 0)[..., None], np.array([16, 74, 84]), np.array([120, 28, 44]) if q in (0, 3) else np.array([24, 34, 70])); p[m] = (base * (.55 + .7 * f[..., None]))[m]; e = np.abs((a / math.pi * 13) % 1 - .5); gold = m & ((e > .455) | (np.abs(f - .97) < .016) | (np.abs(f - .62) < .009) | (np.abs(f - .30) < .012)); p[gold] = (np.array([214, 168, 84]) * (.85 + .25 * noise(n, 30, 30, 95))[..., None])[gold]
    out[n:, :n] = brush(p)
    # mountain lake in the morning
    p = L((108, 148, 190), (246, 222, 190), np.clip(y / .48 + fbm(30, 3) * .14, 0, 1))
    for q, (lo, amp, a, b) in enumerate(((.26, .24, (150, 160, 188), (206, 206, 214)), (.36, .20, (92, 108, 138), (132, 140, 160)), (.47, .10, (38, 66, 62), (62, 92, 72)))): h = lo + line(100 + q * 7, 3) * amp * .55; m = (y > h) & (y < .60); s = np.clip(np.gradient(np.broadcast_to(h, (n, n)), axis=1) * n * .7 + .5 + fbm(110 + q, 8) * .35, 0, 1); p[m] = L(a, b, s)[m]; snow = m & (y < h + .045 + noise(n, 24, 24, 120) * .03) & (q == 0); p[snow] = (240, 240, 244)
    m = y > .60; ry = np.clip(((1.20 - y) * n).astype(int), 0, n - 1); p[m] = (p[ry, rx] * .70 + np.array([40, 74, 96]) * .28)[m]
    for i in range(16): cx = (i * .137 + .03) % 1; h = .16 + .12 * ((i * 7) % 5) / 5; by = .99 - .05 * ((i * 3) % 4); w = np.clip((y - by + h) / h, 0, 1) * h * .22 * (.7 + .3 * np.sin(y * 260 + i)); m = (np.abs(x - cx) < w) & (y < by) & (np.abs(cx - .5) > .20); p[m] = (18 + i % 3 * 5, 36 + i % 4 * 4, 34)
    p[(y > .955 + line(130, 5) * .02)] = (40, 50, 34); out[n:, n:] = brush(p); png("kit_casino_art.png", out)


if _art: paintings()
for _i, _n in enumerate(("city", "coast", "fans", "lake")): extra(f"art_{_n}", "kit_casino_art", rough=.6, offset=(.5 * (_i % 2), .5 * (_i // 2)))
extra("polished", "kit_wood_color", (.36, .17, .085), .20, normal_="kit_plastic_normal"); extra("polished_dark", "kit_wood_color", (.17, .075, .04), .20, normal_="kit_plastic_normal")
for _n, _c in {"red": (.36, .022, .04), "navy": (.045, .075, .24)}.items(): extra(f"velvet_{_n}", "kit_canvas_color", _c, .92, glow=.05, normal_="kit_canvas_normal")   # a little light of its own: it hangs in the shade of the frame


def painting(k):
    """Oil painting 1.56 x 1.18 in a stepped gilt frame: origin at the floor, back on the wall (y 0), middle at 1.72."""
    z = 1.72; a, b = 1.30 / 2, .92 / 2; q = (4 / 1024, 78 / 1024, 508 / 1024, 435 / 1024); k.sheet(lambda u, v: (-a + 2 * a * u, -.022, z - b + 2 * b * v), 1, 1, "art", .004, None, lambda u, v: (q[0] + (q[2] - q[0]) * u, -(q[3] - (q[3] - q[1]) * v)))
    for w, d, o in ((.05, .030, .015), (.055, .055, .062), (.035, .038, .105)):
        for s in (-1, 1): k.box((2 * (a + o) + w, d, w), (0, -d / 2, z + s * (b + o)), (0, 0, 0), "frame", .010); k.box((w, d, 2 * (b + o) - w), (s * (a + o), -d / 2, z), (0, 0, 0), "frame", .010)


def drapes(k):
    """Closed show window 2.30 x 3.10: frame and two floor-length velvet curtains hanging straight in deep folds, all but closed, under a pelmet. Back on y 0, reaches 0.21 forward."""
    F = "body"; n = S3(k, 56, 20, 7); k.box((2.10, .02, 2.80), (0, -.010, 1.55), (0, 0, 0), F, 0)
    k.sheet(lambda u, v: (-1.04 + 2.08 * u, -.075 + .036 * math.sin(u * math.pi * 28) + .008 * math.sin(u * 40), .15 + 2.66 * v), n * (1, 2, 4)[k.d], 1, "drape", .008)
    for s in (-1, 1): k.box((.10, .19, 3.0), (s * 1.10, -.095, 1.55), (0, 0, 0), F, .01)
    k.box((2.10, .10, .30), (0, -.075, 2.82), (0, 0, 0), "drape", .02); k.box((2.10, .012, .035), (0, -.130, 2.685), (0, 0, 0), "gold", 0)
    for z in (.09, 3.04): k.box((2.30, .20, .12), (0, -.10, z), (0, 0, 0), F, .01)
    k.box((2.34, .02, .03), (0, -.205, 3.04), (0, 0, 0), "gold", 0); k.box((.05, .05, 2.80), (0, -.165, 1.55), (0, 0, 0), F, .006); k.box((2.10, .05, .05), (0, -.165, 2.35), (0, 0, 0), F, .006); k.solid((2.30, .20, 3.10), (0, -.10, 1.55))


def leaf(w):
    def f(k):
        k.box((w, .046, 2.74), (w / 2, 0, 1.37), (0, 0, 0), "wood", .005)
        for s in (-1, 1):
            for z, h in ((.52, .66), (1.96, 1.26)): k.box((w - .30, .016, h), (w / 2, s * .026, z), (0, 0, 0), "inlay", .006); k.box((w - .42, .012, h - .12), (w / 2, s * .034, z), (0, 0, 0), "wood", .006)
            k.box((w - .06, .006, .16), (w / 2, s * .025, .11), (0, 0, 0), "metal", .002); k.box((.055, .008, .30), (w - .085, s * .026, 1.06), (0, 0, 0), "metal", .003); k.tube([(w - .085, s * .026, 1.04), (w - .085, s * .075, 1.04), (w - .20, s * .078, 1.04)], .011, "metal", sides=S3(k, 8, 5, 3))
        for z in (.30, 1.37, 2.44): k.box((.018, .056, .11), (.004, 0, z), (0, 0, 0), "metal", 0)
        k.solid((w, .05, 2.74), (w / 2, 0, 1.37))
    f.__doc__ = f"Polished door leaf {w} wide, 2.74 high: hinge line at the origin, leaf towards +x, both sides alike, brass lever and kick plate."; return f


def door_frame(w):
    def f(k):
        a = w / 2
        for s in (-1, 1): k.box((.075, .24, 2.835), (s * (a - .0385), 0, 1.4175), (0, 0, 0), "wood", .006); k.solid((.075, .24, 2.835), (s * (a - .0385), 0, 1.4175))
        k.box((w - .15, .24, .075), (0, 0, 2.80), (0, 0, 0), "wood", .006); k.solid((w - .15, .24, .075), (0, 0, 2.80))
        for q in (-1, 1):
            for s in (-1, 1): k.box((.11, .022, 2.90), (s * (a + .03), q * .129, 1.45), (0, 0, 0), "wood", .008); k.box((.018, .010, 2.90), (s * (a - .012), q * .143, 1.45), (0, 0, 0), "metal", 0)
            k.box((w + .22, .026, .13), (0, q * .131, 2.915), (0, 0, 0), "wood", .010); k.box((w + .25, .05, .028), (0, q * .135, 2.99), (0, 0, 0), "metal", .006)
    f.__doc__ = f"Polished door frame for an opening {w} x 2.845 in a wall 0.20 to 0.24 thick (middle on y 0), brass fillets on both sides."; return f


def letters(k, s, size, at, mat, deep):
    """Raised letters in a real serif face (Georgia bold, as the painted signs of the house); at = middle of the line on the board, facing -y."""
    if k.d == 2: return
    c = bpy.data.curves.new("t", "FONT"); c.body = s; c.font = bpy.data.fonts.load("C:/Windows/Fonts/georgiab.ttf", check_existing=True); c.size = size; c.align_x = "CENTER"; c.align_y = "CENTER"; c.extrude = deep / 2; c.resolution_u = (3, 1)[k.d]; o = bpy.data.objects.new("t", c); bpy.context.collection.objects.link(o)
    bm = bmesh.new(); bm.from_mesh(o.to_mesh()); o.to_mesh_clear(); bpy.data.objects.remove(o); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); k._add(bm, mat, (at[0], at[1] - deep / 2, at[2]), (90, 0, 0), sharp=30)


def board(text, w, h, size):
    def f(k):
        k.box((w, .045, h), (0, -.0225, h / 2), (0, 0, 0), "wood", .008); [k.box((w + .05, .06, .035), (0, -.03, z), (0, 0, 0), "metal", .008) for z in (0, h)]; [k.box((.035, .06, h), (s * (w / 2 + .008), -.03, h / 2), (0, 0, 0), "metal", .008) for s in (-1, 1)]; letters(k, text, size, (0, -.045, h / 2), "metal", .022)
    f.__doc__ = f"Name board {w} x {h} with raised brass letters {text}, back on y 0, z 0 = lower edge."; return f


PW = {"mahogany": {"wood": "cas_polished", "inlay": "cas_polished_dark", "metal": "cas_brass"}, "ebony": {"wood": "cas_polished_dark", "inlay": "cas_polished", "metal": "cas_brass"}}; FW = {v: {q: m for q, m in s.items() if q != "inlay"} for v, s in PW.items()}
if Path(sys.argv[0]).name == "kit_casino3.py":
    make("painting_gilt", painting, {n: {"art": f"cas_art_{n}", "frame": "cas_brass"} for n in ("city", "coast", "fans", "lake")}, **WOOD)
    make("window_show_velvet", drapes, {v: {"body": "cas_bronze", "gold": "cas_brass", "drape": f"cas_velvet_{v}", } for v in ("red", "navy")}, **MID)
    make("door_polished_leaf", leaf(1.25), PW, **WOOD); make("door_polished_frame", door_frame(1.42), FW, **WOOD); make("door_polished_frame_double", door_frame(2.64), FW, **WOOD)
    make("board_name_cashier", board("CASHIER", 2.10, .46, .30), {"mahogany": {"wood": "cas_polished_dark", "metal": "cas_brass"}}, **MID); make("board_name_coats", board("COAT CHECK", 2.70, .46, .28), {"mahogany": {"wood": "cas_polished_dark", "metal": "cas_brass"}}, **MID)