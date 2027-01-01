"""The glamour of The Meridian: coffered gold ceiling with bulbs, dome, chandeliers, lit portals and signs, back-lit wall panels, cashier's cage, wheel stage, armillary sphere. No games.
Everything shares ONE texture sheet of 1024 px (kit_meridian_sheet.png) and three materials, so that a whole portal costs three draws:
    lit   the sheet, glowing softly (back-lit onyx, painted coffers, red and black lacquer)      glow  the same sheet, bright (bulbs, neon, letters)      gold  gilded metal that never goes black
Run: python blender_run.py kit_casino4.py [textures] [model ...] ; python kit_casino_install.py [model ...] ; python sb.py cs compile_kit.cs. Look without the editor: kit_casino4_view.py
Front -y, foot z 0, as the rest of the kit. Pieces for a ceiling have z 0 at the underside of the ribs."""
import sys
_sheet = "textures" in sys.argv; sys.argv = [a for a in sys.argv if a != "textures"]
from kit_casino3 import *

MINE = Path(sys.argv[0]).name == "kit_casino4.py"
if not MINE: make = lambda *a, **b: None
S = 1024
# name: (x0, y0, x1, y1) in pixels from the top left. The first rows run round the whole sheet, so they may repeat along u.
ROW = {"marquee": (0, 64), "beads": (64, 112), "rope": (112, 144), "frieze": (144, 208), "neon_warm": (208, 240), "neon_pink": (240, 272), "neon_aqua": (272, 304), "cove_gold": (304, 384), "cove_red": (384, 464)}
CELL = {n: (i * 64, 464, i * 64 + 64, 496) for i, n in enumerate("white warm amber gold burgundy black ivory aqua green emerald crystal night marble red pink walnut".split())}
PIC = {"onyx": (0, 504, 256, 1016), "medal_red": (256, 504, 512, 760), "medal_green": (256, 760, 512, 1016), "sun": (512, 504, 768, 760), "compass": (768, 504, 1024, 760), "strands": (512, 760, 768, 1016), "onyx_blue": (768, 760, 1024, 1016)}
TONE = {"white": (255, 250, 238), "warm": (255, 214, 140), "amber": (255, 160, 62), "gold": (214, 158, 66), "burgundy": (92, 12, 24), "black": (14, 12, 14), "ivory": (232, 216, 184), "aqua": (90, 220, 235), "green": (90, 240, 130), "emerald": (10, 66, 46), "crystal": (255, 236, 204), "night": (14, 22, 52), "marble": (196, 182, 160), "red": (190, 18, 26), "pink": (255, 80, 150), "walnut": (62, 30, 16)}


def sheet():
    n = S; img = np.zeros((n, n, 3)); y, x = np.mgrid[0:n, 0:n] + .5; T = lambda c: np.array(TONE[c] if isinstance(c, str) else c, float); soft = lambda d, w=1.2: np.clip(.5 - d / w, 0, 1)[..., None]
    def mixin(y0, y1, x0, x1, a, col): img[y0:y1, x0:x1] = img[y0:y1, x0:x1] * (1 - a) + col * a
    def bulbs(y0, y1, pitch, r, ground, edge):
        h = y1 - y0; yy, xx = y[y0:y1] - y0, x[y0:y1]; img[y0:y1] = T(ground); e = np.minimum(yy, h - yy); shine = .75 + .35 * np.sin(yy / h * math.pi); mixin(y0, y1, 0, n, soft(e - edge), T("gold") * shine[..., None])
        d = np.hypot((xx % pitch) - pitch / 2, yy - h / 2); mixin(y0, y1, 0, n, (np.exp(-(d / (r * 1.5)) ** 2) * .55)[..., None], T("amber")); mixin(y0, y1, 0, n, soft(d - r - 2.5), T("gold") * .6); mixin(y0, y1, 0, n, soft(d - r, 2), T("warm")); mixin(y0, y1, 0, n, (np.exp(-(d / (r * .55)) ** 2))[..., None], T("white"))
    bulbs(0, 64, 64, 17, "burgundy", 7); bulbs(64, 112, 32, 9, "burgundy", 7)
    yy = y[112:144] - 112; img[112:144] = T("gold") * (.55 + .55 * np.clip(np.sin((x[112:144] + yy * .8) / 16 * math.tau) * .5 + .5, 0, 1) * np.sin(yy / 32 * math.pi))[..., None]
    # frieze: gold fans on red
    yy, xx = 208 - y[144:208], x[144:208] % 64 - 32; img[144:208] = T("burgundy") * 1.15; d = np.hypot(xx, yy - 4); a = np.arctan2(yy - 4, xx); ray = np.abs((a / math.pi * 9) % 1 - .5) * d * math.pi / 9
    mixin(144, 208, 0, n, soft(np.abs(d - 29) - 1.6), T("gold")); mixin(144, 208, 0, n, soft(np.abs(d - 20) - .9), T("gold")); mixin(144, 208, 0, n, soft(ray - 1.1) * soft(d - 29) * soft(9 - d), T("gold")); mixin(144, 208, 0, n, soft(d - 7), T("amber")); mixin(144, 208, 0, n, soft(np.minimum(yy, 64 - yy) - 3.5), T("gold"))
    for r0, c in ((208, (255, 170, 70)), (240, (255, 40, 120)), (272, (40, 190, 235))): q = (y[r0:r0 + 32] - r0 - 16) / 16; core = np.exp(-(q / .42) ** 2)[..., None]; img[r0:r0 + 32] = np.array(c, float) * (.35 + .65 * np.exp(-(q / .8) ** 2))[..., None] * (1 - core * .8) + T("white") * core * .8
    for r0, lo, hi in ((304, (255, 196, 104), (96, 48, 14)), (384, (255, 120, 60), (58, 6, 14))):   # light from a hidden lamp at the lower edge
        t = ((r0 + 80 - y[r0:r0 + 80]) / 80)[..., None]; f = np.exp(-t * 2.6); img[r0:r0 + 80] = np.array(hi, float) + (np.array(lo, float) - np.array(hi, float)) * f
    for c, (x0, y0, x1, y1) in CELL.items(): img[y0:y1, x0:x1] = T(c)
    img[496:504] = 0
    def stone(name, dark, mid, light, vein, seed):
        x0, y0, x1, y1 = PIC[name]; h, w = y1 - y0, x1 - x0; N = 512; f = sum(noise(N, 2 * 2 ** i, 3 * 2 ** i, seed + i) / 1.8 ** i for i in range(5)); g = sum(noise(N, 3 * 2 ** i, 2 * 2 ** i, seed + 20 + i) / 1.8 ** i for i in range(5)); v = np.abs(np.sin((np.mgrid[0:N, 0:N][0] / N * 5 + f * 1.3 + g * .6) * math.pi)); v = np.clip(1 - v * 1.9, 0, 1) ** 1.6 * np.clip(.55 + g * .5, 0, 1)
        t = np.clip(.5 + f * .42, 0, 1)[..., None]; p = np.array(dark, float) * (1 - t) + np.array(mid, float) * t; p = p * (1 - v[..., None] * .34) + np.array(vein, float) * v[..., None] * .34; p = p[:h, :w]; yy, xx = np.mgrid[0:h, 0:w]; lamp = np.exp(-((xx / w - .5) / .42) ** 2) * (.45 + .75 * np.exp(-((yy / h - .5) / .40) ** 2)); lamp = lamp[..., None]
        img[y0:y1, x0:x1] = p * (.42 + .85 * lamp) + np.array(light, float) * lamp ** 2 * .30
    stone("onyx", (150, 66, 20), (222, 138, 56), (255, 206, 130), (255, 226, 176), 300); stone("onyx_blue", (16, 22, 66), (44, 62, 140), (120, 150, 230), (190, 180, 220), 340)
    def medal(name, field, glow):
        x0, y0, x1, y1 = PIC[name]; yy, xx = np.mgrid[0:256, 0:256] + .5; xx -= 128; yy -= 128; d = np.hypot(xx, yy); a = np.arctan2(yy, xx); e = np.maximum(np.abs(xx), np.abs(yy)); p = np.array(field, float) * (.75 + .5 * np.clip(e / 128, 0, 1) ** 2)[..., None] + np.array(glow, float) * (np.exp(-(d / 62) ** 2) * .55)[..., None]
        def ink(m, c="gold", k=1.0): nonlocal p; p = p * (1 - m) + T(c) * k * m
        ink(soft(np.abs(e - 116) - 2.6)); ink(soft(np.abs(e - 106) - .9)); ink(soft(np.abs(d - 92) - 2)); ink(soft(np.abs(d - 84) - .8))
        for m, r0, r1, wide in ((16, 34, 82, 5.5), (32, 60, 82, 2.4)): t = np.abs((a / math.tau * m + .5) % 1 - .5) * math.tau / m * d; ink(soft(t - wide * np.clip((r1 - d) / (r1 - r0), 0, 1)) * soft(r0 - d) * soft(d - r1), "gold", 1.05)
        for sx in (-1, 1):
            for sy in (-1, 1): q = np.hypot(xx - sx * 104, yy - sy * 104); ink(soft(np.abs(q - 26) - 1.2) * soft(e - 106)); ink(soft(np.abs(q - 17) - .9) * soft(e - 106)); ink(soft(q - 7) * soft(e - 106), "amber")
        ink(soft(np.abs(d - 32) - 2.4)); img[y0:y1, x0:x1] = p
    medal("medal_red", (96, 10, 24), (200, 70, 20)); medal("medal_green", (8, 58, 42), (150, 130, 30))
    # quarter of a sunburst, centre at the lower left; quarter of a compass rose, centre at the lower left
    x0, y0, x1, y1 = PIC["sun"]; yy, xx = np.mgrid[0:256, 0:256] + .5; yy = 256 - yy; d = np.hypot(xx, yy) / 256; a = np.arctan2(yy, xx) / (math.pi / 2) * 7; even = np.clip((np.abs(a % 1 - .5) - .25) * d * 60 + .5, 0, 1)[..., None]
    p = (np.array((150, 16, 26), float) * even + np.array((226, 150, 56), float) * (1 - even)) * (.45 + .9 * np.exp(-(d / .55) ** 2))[..., None]; p += T("warm") * (np.exp(-(d / .20) ** 2) * .8)[..., None]
    for r in (.97, .60): p = p * (1 - soft((np.abs(d - r) - .012) * 256)) + T("warm") * soft((np.abs(d - r) - .012) * 256)
    p[d > .99] = T("burgundy"); img[y0:y1, x0:x1] = p
    x0, y0, x1, y1 = PIC["compass"]; v = noise(256, 4, 4, 91) * .5 + noise(256, 11, 11, 92) * .3; p = (T("ivory") * .80 + v[..., None] * 14); r = d
    def ink(m, c, k=1.0): nonlocal p; p = p * (1 - m) + T(c) * k * m
    ink(soft((np.abs(r - .90) - .075) * 256), "burgundy", .8); ink(soft((np.abs(r - .985) - .012) * 256), "gold"); ink(soft((np.abs(r - .815) - .009) * 256), "gold")
    for ang, long, wide, c in ((45, .60, .13, "walnut"), (0, .80, .15, "gold"), (90, .80, .15, "gold")):
        g = math.radians(ang); along = (xx * math.cos(g) + yy * math.sin(g)) / 256; off = (-xx * math.sin(g) + yy * math.cos(g)) / 256; w = wide * np.where(along < .16, along / .16, (long - along) / (long - .16)); m = soft((np.abs(off) - w) * 256) * (along > 0)[..., None]; ink(m, c); ink(m * (off > 0)[..., None], "black", 1.6)
    ink(soft((r - .07) * 256), "gold"); img[y0:y1, x0:x1] = p
    # strands of crystal beads, seen lit from inside
    x0, y0, x1, y1 = PIC["strands"]; yy, xx = np.mgrid[0:256, 0:256] + .5; u = (xx % 16 - 8) / 8; w = ((yy + (xx // 16 % 2) * 8) % 16 - 8) / 8; r = np.hypot(u, w); p = np.array((150, 96, 44), float) * (.55 + .45 * np.exp(-((yy / 256 - .5) / .5) ** 2))[..., None]; m = np.clip((.92 - r) * 6, 0, 1)[..., None]; bead = T("crystal") * (.62 + .38 * np.clip(-u * .6 - w * .8 + .4, 0, 1))[..., None]; p = p * (1 - m) + bead * m; img[y0:y1, x0:x1] = p
    png("kit_meridian_sheet.png", img)


if _sheet and MINE: sheet()
extra("mer_lit", "kit_meridian_sheet", rough=.42, glow=-.75); extra("mer_glow", "kit_meridian_sheet", rough=.35, glow=1.5); extra("mer_gold", "kit_plastic_color", (.90, .63, .26), .30, .80, glow=-3.1); extra("mer_silver", "kit_plastic_color", (.80, .80, .84), .24, .80, glow=-3.3)
SKIN = {"gold": {"lit": "cas_mer_lit", "glow": "cas_mer_glow", "gold": "cas_mer_gold"}}; SKIN2 = {**SKIN, "silver": {"lit": "cas_mer_lit", "glow": "cas_mer_glow", "gold": "cas_mer_silver"}}
SW4 = dict(switch=(0, 60, 150), surface="metal")


# ---------------------------------------------------------------- drawing with the sheet
def face(k, pts, uv, mat):
    """Flat polygon, counter-clockwise from its visible side; uv in pixels of the sheet."""
    p = [Vector(q) for q in pts]; n = (p[1] - p[0]).cross(p[2] - p[0]).normalized()
    if n.length < .5: n = (p[2] - p[0]).cross(p[-1] - p[0]).normalized()
    v = [(tuple(round(c * U, 3) for c in q), tuple(n), (t[0] / S, -t[1] / S)) for q, t in zip(p, uv)]; out = k.tris.setdefault(mat, [])
    for i in range(1, len(v) - 1): out.append([v[0], v[i], v[i + 1]])


def pic(k, a, b, c, d, name, mat="lit", inset=1.5, turn=0, part=(0, 0, 1, 1)):
    """Picture on a rectangle: a lower left, b lower right, c upper right, d upper left, seen from the front."""
    x0, y0, x1, y1 = PIC[name] if name in PIC else CELL[name]; x0 += inset; y0 += inset; x1 -= inset; y1 -= inset; w, h = x1 - x0, y1 - y0; X0, X1, Y0, Y1 = x0 + w * part[0], x0 + w * part[2], y1 - h * part[1], y1 - h * part[3]
    q = [(X0, Y0), (X1, Y0), (X1, Y1), (X0, Y1)]; q = q[turn:] + q[:turn]; face(k, (a, b, c, d), q, mat)


def tone(k, a, b, c, d, name, mat="lit"): pic(k, a, b, c, d, name, mat, 8)


def strip(k, a, b, c, d, row, mat="lit", size=None, u0=0):
    """Repeating strip on a rectangle, u from a to b; size = length in metres of one sheet width (default: true proportions)."""
    y0, y1 = ROW[row]; L = (Vector(b) - Vector(a)).length; h = (Vector(d) - Vector(a)).length; size = size or S / (y1 - y0) * h; pitch = {"marquee": 64, "frieze": 64, "beads": 32, "rope": 16}.get(row, 0); w = L / size * S
    if pitch: w = max(1, round(w / pitch)) * pitch   # whole bulbs only
    face(k, (a, b, c, d), [(u0, y1 - 1.5), (u0 + w, y1 - 1.5), (u0 + w, y0 + 1.5), (u0, y0 + 1.5)], mat)


def dye(k, mat, colour, draw):
    """Draws with the ordinary tools and gives everything one tone of the sheet: dye(k, "glow", "warm", lambda m: k.lathe(..., mat=m))"""
    keep = k.tris.pop("_t", None); draw("_t"); new = k.tris.pop("_t", []); x0, y0, x1, y1 = CELL[colour]; cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    k.tris.setdefault(mat, []).extend([[(p, n, ((cx + (t[0] % 1 - .5) * 10) / S, -(cy + (t[1] % 1 - .5) * 10) / S)) for p, n, t in tri] for tri in new])


def rows(k, prof, mat, n, row, reps, at=(0, 0, 0), a0=0, a1=math.tau, sx=1, sy=1):
    """Turned band whose surface shows a strip or a picture: prof = two (radius, height) pairs, seen from outside when the height goes up."""
    (r0, z0), (r1, z1) = prof; y0, y1 = ROW[row] if row in ROW else (PIC[row][1] + 2, PIC[row][3] - 2); w = S * reps if row in ROW else None
    for i in range(n):
        a, b = a0 + (a1 - a0) * i / n, a0 + (a1 - a0) * (i + 1) / n; P = lambda r, g, z: (at[0] + r * math.cos(g) * sx, at[1] + r * math.sin(g) * sy, at[2] + z)
        if w: u, v = w * i / n, w * (i + 1) / n
        else: X0, X1 = PIC[row][0] + 2, PIC[row][2] - 2; f = lambda t: X0 + (X1 - X0) * (t % 1); u = f(i * reps / n); v = u + (X1 - X0) * reps / n; v = min(v, X1)
        face(k, (P(r0, a, z0), P(r0, b, z0), P(r1, b, z1), P(r1, a, z1)), [(u, y1 - 1.5), (v, y1 - 1.5), (v, y0 + 1.5), (u, y0 + 1.5)], mat)


def block(k, x0, x1, y0, y1, z0, z1, colour, mat="lit", sides="FLRTB"):
    """Plain box in one tone, only the named sides: F front (-y), K back, L left, R right, T top, B bottom."""
    c = lambda x, y, z: (x, y, z)
    for s, q in (("F", ((x0, y0, z0), (x1, y0, z0), (x1, y0, z1), (x0, y0, z1))), ("K", ((x1, y1, z0), (x0, y1, z0), (x0, y1, z1), (x1, y1, z1))), ("L", ((x0, y1, z0), (x0, y0, z0), (x0, y0, z1), (x0, y1, z1))), ("R", ((x1, y0, z0), (x1, y1, z0), (x1, y1, z1), (x1, y0, z1))), ("T", ((x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1))), ("B", ((x0, y1, z0), (x1, y1, z0), (x1, y0, z0), (x0, y0, z0)))):
        if s in sides: tone(k, *q, colour, mat)


def g(k, x0, x1, y0, y1, z0, z1, bevel=0): k.box((x1 - x0, y1 - y0, z1 - z0), ((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (0, 0, 0), "gold", bevel if k.d == 0 else 0)


def bulb(k, x, y, z, turn=(90, 0, 0), r=.030):
    if k.d == 0: dye(k, "glow", "warm", lambda m: k.lathe([(r, 0), (r * .95, r * .7), (0, r * 1.35)], (x, y, z), m, 6, turn))


def words(k, s, size, at, mat="glow", colour="warm", deep=.05, rim=True):
    """Lit letters on a slightly larger gold back, facing -y."""
    if k.d == 2: w = len(s) * size * .62; tone(k, (at[0] - w / 2, at[1] - deep, at[2] - size * .28), (at[0] + w / 2, at[1] - deep, at[2] - size * .28), (at[0] + w / 2, at[1] - deep, at[2] + size * .28), (at[0] - w / 2, at[1] - deep, at[2] + size * .28), "amber", "lit"); return
    def draw(m):   # as letters() of kit_casino3.py, with fewer corners and without the backs that nobody sees
        c = bpy.data.curves.new("t", "FONT"); c.body = s; c.font = bpy.data.fonts.load("C:/Windows/Fonts/georgiab.ttf", check_existing=True); c.size = size; c.align_x = "CENTER"; c.align_y = "CENTER"; c.extrude = deep / 2; c.resolution_u = (2, 1)[k.d]; o = bpy.data.objects.new("t", c); bpy.context.collection.objects.link(o)
        bm = bmesh.new(); bm.from_mesh(o.to_mesh()); o.to_mesh_clear(); bpy.data.objects.remove(o); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.normal.z < -.9], context="FACES"); k._add(bm, m, (at[0], at[1] - deep / 2, at[2]), (90, 0, 0), sharp=30)
    dye(k, mat, colour, draw)


# ---------------------------------------------------------------- ceiling
def coffer(k, x0, x1, y0, y1, medal, rib=.13, lift=.38, red=True):
    """One coffer seen from below: gilded rib, light line in the step, glowing slopes, painted medallion with a lamp rosette."""
    a, b = rib, rib + .045; c = b + .05; e = c + min(.26, (x1 - x0) * .13); z1, z2 = lift * .24, lift; q = lambda i, z: ((x0 + i, y0 + i, z), (x1 - i, y0 + i, z), (x1 - i, y1 - i, z), (x0 + i, y1 - i, z))
    R0, R1, R2, R3, R4, R5 = q(0, 0), q(a, 0), q(b, z1), q(c, z1), q(e, z2), None
    for i in range(4):
        j = (i + 1) % 4
        for lo, hi in ((R0, R1), (R1, R2)): face(k, (lo[j], lo[i], hi[i], hi[j]), [(0, 0), (S, 0), (S, 90), (0, 90)], "gold")
        strip(k, R2[j], R2[i], R3[i], R3[j], "neon_warm", "glow", 1); strip(k, R3[j], R3[i], R4[i], R4[j], "cove_red" if red else "cove_gold", "lit", 1)
    pic(k, R4[1], R4[0], R4[3], R4[2], medal)
    if k.d < 2: cx, cy = (x0 + x1) / 2, (y0 + y1) / 2; k.lathe([(.10, -.055), (.17, -.03), (.19, 0)], (cx, cy, lift), "gold", (12, 7)[k.d]); dye(k, "glow", "warm", lambda m: k.lathe([(0, -.12), (.07, -.095), (.10, -.045)], (cx, cy, lift), m, (8, 5)[k.d]))
    if k.d == 0:
        for i in range(4): bulb(k, R0[i][0] + (a if i in (0, 3) else -a) * .5, R0[i][1] + (a if i < 2 else -a) * .5, 0, (180, 0, 0), .035)


def coffers(W, D, nx, ny, walls="", medal="medal_red", skip=lambda i, j: False, lift=.38, red=True, drop=.30):
    """Field of coffers W x D. walls: sides (N S E W) that end at a wall and get a gilded cornice with bulbs, reaching `drop` below z 0."""
    def f(k):
        w, d = W / nx, D / ny
        for i in range(nx):
            for j in range(ny):
                if not skip(i, j): coffer(k, -W / 2 + i * w, -W / 2 + (i + 1) * w, -D / 2 + j * d, -D / 2 + (j + 1) * d, medal, lift=lift, red=red)
        for s in walls:
            X = lambda t, off, z: {"N": (t * W / 2, D / 2 - off, z), "S": (-t * W / 2, -D / 2 + off, z), "E": (W / 2 - off, -t * D / 2, z), "W": (-W / 2 + off, t * D / 2, z)}[s]; L = W if s in "NS" else D
            G = lambda o0, z0, o1, z1: face(k, (X(-1, o0, z0), X(1, o0, z0), X(1, o1, z1), X(-1, o1, z1)), [(0, 0), (S, 0), (S, 90), (0, 90)], "gold")
            h = drop; G(0, -h, .05, -h); G(.05, -h, .05, -h + .05); strip(k, X(-1, .05, -h + .05), X(1, .05, -h + .05), X(1, .13, -h + .17), X(-1, .13, -h + .17), "beads", "glow", 4.0); G(.13, -h + .17, .17, -h + .19); strip(k, X(-1, .17, -h + .19), X(1, .17, -h + .19), X(1, .21, -.0), X(-1, .21, -.0), "frieze", "lit", 1.8 if h < .25 else 2.2)
    f.__doc__ = f"Coffered ceiling field {W} x {D}, {nx} x {ny} coffers, z 0 = underside of the ribs, {lift} deep; gilded cornice on {walls or 'no'} side."; return f


def beams(k):
    """Cladding of the four beams of the gaming hall in one piece: 26.40 (x) x 30.35 (y), centred on the hall; beam axes at x -6.10 and +6.10, y -11.275 and +4.125; 0.54 wide, z 0 = ceiling ribs, underside at -0.39. Red lacquer sides with gilded edges, a row of bulbs below."""
    h = -.392; w = .27; X, Y = (-6.1, 6.1), (-11.275, 4.125); LX, LY = 13.2, 15.175
    def side(a, b): d = (Vector(b) - Vector(a)); u = lambda z0, z1: ((*a, z0), (*b, z0), (*b, z1), (*a, z1)); face(k, u(h, h + .06), [(0, 0), (S, 0), (S, 60), (0, 60)], "gold"); strip(k, *u(h + .06, -.05), "frieze", "lit", 2.6); face(k, u(-.05, 0), [(0, 0), (S, 0), (S, 60), (0, 60)], "gold")
    cutx = [-LX, X[0] - w, X[0] + w, X[1] - w, X[1] + w, LX]; cuty = [-LY, Y[0] - w, Y[0] + w, Y[1] - w, Y[1] + w, LY]
    for y in Y:
        for i in (0, 2, 4): a, b = cutx[i], cutx[i + 1]; side((a, y - w), (b, y - w)); side((b, y + w), (a, y + w)); strip(k, (a, y + w, h), (b, y + w, h), (b, y - w, h), (a, y - w, h), "marquee", "glow", 6.4)
    for x in X:
        for i in (0, 2, 4): a, b = cuty[i], cuty[i + 1]; side((x - w, b), (x - w, a)); side((x + w, a), (x + w, b)); strip(k, (x - w, a, h), (x - w, b, h), (x + w, b, h), (x + w, a, h), "marquee", "glow", 6.4)
        for y in Y: face(k, ((x - w, y + w, h), (x + w, y + w, h), (x + w, y - w, h), (x - w, y - w, h)), [(0, 0), (90, 0), (90, 90), (0, 90)], "gold")


def dome(k):
    """Shallow round dome in a rectangular field of 6.996 x 4.953, for the middle of the gaming hall: z 0 = underside of the ribs, crown at +0.40, 4.30 across: sunburst, rings of bulbs, gilded fans in the corners."""
    W, D, r = 6.996 / 2, 4.953 / 2, 2.15; n = (48, 24, 12)[k.d]; P = lambda q, a, z: (q * math.cos(a), q * math.sin(a), z); edge = lambda a: min(W / max(1e-6, abs(math.cos(a))), D / max(1e-6, abs(math.sin(a)))); corner = math.atan2(D, W)
    angles = sorted({round(math.tau * i / n, 5) for i in range(n)} | {round(q % math.tau, 5) for q in (corner, math.pi - corner, math.pi + corner, -corner)}) + [math.tau]
    for a, b in zip(angles, angles[1:]):   # red field between the ring and the frame
        o0, o1 = P(edge(a) - .0, a, 0), P(edge(b), b, 0); face(k, (P(r + .22, b, 0), P(r + .22, a, 0), o0, o1), [(CELL["burgundy"][0] + 8 + 40 * t, 480 + q) for t, q in ((1, 0), (0, 0), (0, 5), (1, 5))], "lit") if (Vector(o0) - Vector(P(r + .22, b, 0))).cross(Vector(o1) - Vector(P(r + .22, b, 0))).z < 0 else face(k, (P(r + .22, a, 0), P(r + .22, b, 0), o1, o0), [(CELL["burgundy"][0] + 8 + 40 * t, 480 + q) for t, q in ((0, 0), (1, 0), (1, 5), (0, 5))], "lit")
    ring = lambda q0, z0, q1, z1, row, mat, reps: [face(k, (P(q0, math.tau * (i + 1) / n, z0), P(q0, math.tau * i / n, z0), P(q1, math.tau * i / n, z1), P(q1, math.tau * (i + 1) / n, z1)), [(S * reps * (i + 1) / n, ROW[row][1] - 1.5), (S * reps * i / n, ROW[row][1] - 1.5), (S * reps * i / n, ROW[row][0] + 1.5), (S * reps * (i + 1) / n, ROW[row][0] + 1.5)], mat) for i in range(n)]
    G = lambda *p: k.lathe(list(p), (0, 0, 0), "gold", n)
    ring(r + .22, -.045, r + .02, -.045, "marquee", "glow", 3); [face(k, (P(r + .22, math.tau * i / n, -.045), P(r + .22, math.tau * (i + 1) / n, -.045), P(r + .22, math.tau * (i + 1) / n, .002), P(r + .22, math.tau * i / n, .002)), [(0, 0), (40, 0), (40, 40), (0, 40)], "gold") for i in range(n)]
    inner = lambda q0, z0, q1, z1: [face(k, (P(q0, math.tau * (i + 1) / n, z0), P(q0, math.tau * i / n, z0), P(q1, math.tau * i / n, z1), P(q1, math.tau * (i + 1) / n, z1)), [(0, 0), (40, 0), (40, 40), (0, 40)], "gold") for i in range(n)]
    inner(r + .02, -.045, r, .10); ring(r, .10, r - .10, .10, "neon_warm", "glow", 2); ring(r - .10, .10, 1.62, .27, "cove_gold", "lit", 2); inner(1.62, .27, 1.60, .22); ring(1.60, .22, 1.44, .22, "beads", "glow", 2); inner(1.44, .22, 1.42, .30)
    x0, y0, x1, y1 = PIC["sun"]; q4 = max(3, n // 4)
    for qd in range(4):   # painted sunburst, one quarter turned round
        for i in range(q4):
            a, b = [math.pi / 2 * (i + t) / q4 for t in (0, 1)]; T = lambda q, t: (x0 + 1 + (x1 - x0 - 2) * q * math.cos(t), y1 - 1 - (y1 - y0 - 2) * q * math.sin(t)); o = qd * math.pi / 2
            face(k, (P(1.42, b + o, .30), P(1.42, a + o, .30), P(.0, a + o, .40)), [T(.985, b), T(.985, a), T(0, a)], "lit")
    for sx in (-1, 1):
        for sy in (-1, 1):   # gilded fans
            cx, cy = sx * (W - .16), sy * (D - .16); g0 = math.atan2(-sy, -sx)
            for i in range((9, 5, 3)[k.d]):
                m = (9, 5, 3)[k.d]; a = math.atan2(0, -sx) if False else g0 + (i / (m - 1) - .5) * math.radians(78); reach = 1.18 - .20 * abs(i / (m - 1) - .5) * 2; k.box((reach, .035, .03), (cx + math.cos(a) * reach / 2, cy + math.sin(a) * reach / 2, -.012), (0, 0, math.degrees(a)), "gold", 0)
            dye(k, "glow", "warm", lambda m: k.lathe([(0, -.075), (.07, -.05), (.09, 0)], (cx, cy, 0), m, (10, 6, 4)[k.d]))
    for s in (-1, 1): g(k, -W, W, s * (D - .07) - .07, s * (D - .07) + .07, -.02, .03); g(k, s * (W - .07) - .07, s * (W - .07) + .07, -D + .14, D - .14, -.02, .03)


def ceiling_stars(k):
    """Night ceiling of the lounge: three gilded rings with light lines over dark blue, 6.4 x 6.4, hangs 0.10 below the ceiling (z 0); a compass star in the middle."""
    n = (56, 28, 14)[k.d]; P = lambda q, a, z: (q * math.cos(a), q * math.sin(a), z)
    for r, w, row in ((3.1, .16, "beads"), (2.2, .10, "neon_warm"), (1.25, .10, "neon_warm")):
        for i in range(n):
            a, b = math.tau * i / n, math.tau * (i + 1) / n; reps = (3, 1, 1)[(r < 3) + (r < 2)]; y0, y1 = ROW[row]; face(k, (P(r, a, -.10), P(r, b, -.10), P(r + w, b, -.10), P(r + w, a, -.10)), [(S * reps * i / n, y1 - 2), (S * reps * (i + 1) / n, y1 - 2), (S * reps * (i + 1) / n, y0 + 2), (S * reps * i / n, y0 + 2)], "glow")
            for q, s in ((r, -1), (r + w, 1)): face(k, (P(q, a, -.115), P(q, b, -.115), P(q, b, 0), P(q, a, 0)) if s > 0 else (P(q, b, -.115), P(q, a, -.115), P(q, a, 0), P(q, b, 0)), [(0, 0), (40, 0), (40, 40), (0, 40)], "gold")
    if k.d < 2:
        for i in range(8): a = math.tau * i / 8; L = (1.0, .55)[i % 2]; face(k, (P(L, a, -.02), P(.16, a - .39, -.02), (0, 0, -.09)), [(210, 480), (220, 480), (215, 485)], "gold"); face(k, (P(.16, a + .39, -.02), P(L, a, -.02), (0, 0, -.09)), [(210, 480), (220, 480), (215, 485)], "gold")
        rng = random.Random(8)
        for i in range((90, 40)[k.d]): a, q = rng.uniform(0, math.tau), 3.0 * rng.uniform(.13, 1) ** .5; s = rng.uniform(.012, .028); c = P(q, a, -.012); face(k, ((c[0] + s, c[1], c[2]), (c[0], c[1] - s, c[2]), (c[0] - s, c[1], c[2]), (c[0], c[1] + s, c[2])), [(20 + i % 2 * 64, 478), (24 + i % 2 * 64, 478), (24 + i % 2 * 64, 482), (20 + i % 2 * 64, 482)], "glow")


# ---------------------------------------------------------------- chandeliers: z 0 = underside of the ceiling ribs, rods go up into the coffer
def tier(k, r, z0, z1, n, taper=0, wave=True):
    """Curtain of crystal strands between two gilded rings, lit from inside."""
    m = (n, n // 2, max(6, n // 4))[k.d]; rows(k, ((r * (1 - taper), z0), (r, z1)), "glow", m, "strands", 1 if m % 2 else m / 2 if False else m); k.lathe([(r + .015, z1 - .012), (r + .028, z1 + .015), (r + .015, z1 + .042)], (0, 0, 0), "gold", m)
    q = r * (1 - taper); k.lathe([(q + .010, z0 - .02), (q + .016, z0), (q + .010, z0 + .02)], (0, 0, 0), "gold", m)


def under(k, r, z, n, colour="crystal"): m = (n, n // 2, max(6, n // 4))[k.d]; dye(k, "lit", colour, lambda t: k.lathe([(0, z - .05), (r * .6, z - .035), (r, z)], (0, 0, 0), t, m))


def drops(k, r, z, h, n, w=.022):
    if k.d == 0:
        for i in range(n): a = math.tau * i / n; dye(k, "glow", "crystal", lambda m: k.lathe([(0, -h), (w, -h * .62), (0, 0)], (r * math.cos(a), r * math.sin(a), z), m, 4))


def chandelier_grand(k):
    """Great chandelier 2.50 across, hangs from z 0 down to -1.75: three tiers of crystal in gilded rings, crown and pendant."""
    bar3(k, (0, 0, .02), (0, 0, -.50), .022, "gold"); k.lathe([(.05, -.06), (.22, -.02), (.24, .01)], (0, 0, 0), "gold", S3(k, 18, 10, 6)); tier(k, .52, -.62, -.34, 28); tier(k, 1.24, -1.02, -.72, 48, .03); tier(k, .84, -1.34, -1.05, 36, .04); under(k, .80, -1.36, 32)
    for i in range(8): a = math.tau * i / 8; k.tube([(.05 * math.cos(a), .05 * math.sin(a), -.20), (.50 * math.cos(a), .50 * math.sin(a), -.30), (.95 * math.cos(a), .95 * math.sin(a), -.46), (1.24 * math.cos(a), 1.24 * math.sin(a), -.70)], .013, "gold", sides=S3(k, 5, 4, 3))
    drops(k, 1.22, -1.04, .15, 32); drops(k, .82, -1.36, .16, 20); k.lathe([(0, -1.75), (.05, -1.70), (.10, -1.60), (.05, -1.50), (.16, -1.42), (.20, -1.38)], (0, 0, 0), "gold", S3(k, 14, 8, 5))
    for i in range(12 if k.d < 2 else 0): a = math.tau * (i + .5) / 12; k.lathe([(.035, -.74), (.05, -.70)], (1.24 * math.cos(a), 1.24 * math.sin(a), .04), "gold", 6) if k.d == 0 else None; dye(k, "glow", "white", lambda m: k.lathe([(.014, 0), (.024, .05), (0, .13)], (1.24 * math.cos(a), 1.24 * math.sin(a), -.66), m, S3(k, 6, 4, 3)))


def rod(k, z, xs=(0,)):
    for x in xs: bar3(k, (x, 0, .36), (x, 0, z), .011, "gold"); k.lathe([(.05, -.02), (.09, .0), (.09, .03)], (x, 0, 0), "gold", S3(k, 12, 7, 4))


def chandelier_drum(k):
    """Table chandelier 1.40 across, lowest point -1.70 under the ribs: a wide and a narrow tier of crystal."""
    rod(k, -1.0); tier(k, .70, -1.40, -1.10, 36); tier(k, .42, -1.60, -1.42, 26, .04); under(k, .40, -1.62, 24); drops(k, .68, -1.41, .10, 20); k.lathe([(0, -1.70), (.03, -1.68), (.03, -1.64)], (0, 0, 0), "gold", S3(k, 8, 5, 3))
    for i in range(6): a = math.tau * i / 6; bar3(k, (0, 0, -.72), (.70 * math.cos(a), .70 * math.sin(a), -1.07), .009, "gold", (5, 3, 3))


def chandelier_long(k):
    """Table chandelier 1.90 long (x), 0.56 deep, lowest point -1.70: rounded trough of crystal strands with stepped gilded frame."""
    rod(k, -1.10, (-.55, .55)); L, r = .67, .28; m = S3(k, 8, 5, 3)
    for z0, z1, q in ((-1.42, -1.12, r), (-1.62, -1.44, r * .68)):
        pts = [(L * q / r * 1.0 + q * math.cos(a), q * math.sin(a)) for a in [-math.pi / 2 + math.pi * i / m for i in range(m + 1)]]; pts = pts + [(-x, -y) for x, y in pts]; X0, Y0, X1, Y1 = PIC["strands"]; along = 0
        for (ax, ay), (bx, by) in zip(pts, pts[1:] + pts[:1]):
            d = math.hypot(bx - ax, by - ay); parts = max(1, round(d / .45))
            for i in range(parts): f = lambda t: (ax + (bx - ax) * t, ay + (by - ay) * t); p, q2 = f(i / parts), f((i + 1) / parts); w = max(2, round(d / parts / .035)) * 16; w = min(w, 224); face(k, ((*p, z0), (*q2, z0), (*q2, z1), (*p, z1)), [(X0 + 16, Y1 - 2), (X0 + 16 + w, Y1 - 2), (X0 + 16 + w, Y0 + 2), (X0 + 16, Y0 + 2)], "glow")
        for z in (z0 - .012, z1 + .012): k.tube([(x * 1.01, y * 1.03, z) for x, y in pts], .016, "gold", closed=True, sides=S3(k, 5, 4, 3))
        cx, cy = CELL["crystal"][0] + 32, 480; face(k, [(x, y, z0 - .005) for x, y in pts[::-1]], [(cx + x * 10, cy + y * 10) for x, y in pts[::-1]], "lit")
    k.box((.30, .05, .05), (0, 0, -1.67), (0, 0, 0), "gold", .01)


def chandelier_halo(k):
    """Table chandelier 1.50 across, lowest point -1.70: three slender gilded hoops with light inside, hung aslant from one point."""
    rod(k, -.95)
    for r, z, tx, ty in ((.74, -1.24, 7, 3), (.54, -1.40, -8, 5), (.34, -1.55, 5, -9)):
        n = S3(k, 40, 20, 10); E = Euler((math.radians(tx), math.radians(ty), 0)).to_matrix(); at = lambda q, a, h: tuple(E @ Vector((q * math.cos(a), q * math.sin(a), h)) + Vector((0, 0, z)))
        for i in range(n):
            a, b = math.tau * i / n, math.tau * (i + 1) / n
            for q0, h0, q1, h1, mat in ((r + .02, -.05, r + .02, .05, "glow"), (r - .02, .05, r - .02, -.05, "glow"), (r - .02, -.05, r + .02, -.05, "gold"), (r + .02, .05, r - .02, .05, "gold")): cx = CELL["warm"][0] + 32; face(k, (at(q0, a, h0), at(q0, b, h0), at(q1, b, h1), at(q1, a, h1)), [(cx - 4, 484), (cx + 4, 484), (cx + 4, 476), (cx - 4, 476)], mat)
        for i in range(3): a = math.tau * i / 3 + r; bar3(k, (0, 0, -.90), at(r, a, .05), .005, "gold", (4, 3, 3))
    dye(k, "glow", "white", lambda m: k.lathe([(0, -1.70), (.05, -1.66), (.07, -1.61), (.04, -1.55), (0, -1.53)], (0, 0, 0), m, S3(k, 12, 7, 4))); bar3(k, (0, 0, -.95), (0, 0, -1.54), .006, "gold", (5, 3, 3))


# ---------------------------------------------------------------- columns
def column_onyx(k):
    """Square column 4.62 high, foot 0.80 square: shaft of back-lit onyx between gilded edges, bulbs under a stepped head that spreads to 1.30."""
    h = 4.62; block(k, -.40, .40, -.40, .40, 0, .62, "black", sides="FKLRT"); g(k, -.41, .41, -.41, .41, 0, .07); g(k, -.41, .41, -.41, .41, .60, .67); a = .27; z0, z1 = .67, 3.70
    for (cx, sx) in ((0, 1), (1, 0), (2, -1), (3, 0)):
        t = cx * math.pi / 2; R = lambda x, y, z: (x * math.cos(t) - y * math.sin(t), x * math.sin(t) + y * math.cos(t), z); pic(k, R(-a, -a, z0), R(a, -a, z0), R(a, -a, z1), R(-a, -a, z1), "onyx", "lit", 2, 0, (.30, 0, .72, 1))
        strip(k, R(-.40, -.401, .30), R(.40, -.401, .30), R(.40, -.401, .52), R(-.40, -.401, .52), "frieze", "lit", 3.52)
        for q in (-.09, .09): k.box((.022, .03, z1 - z0), R(q, -a - .008, (z0 + z1) / 2), (0, 0, math.degrees(t)), "gold", 0)
        for z in (1.70, 2.70): k.box((2 * a, .035, .04), R(0, -a - .008, z), (0, 0, math.degrees(t)), "gold", 0)
        for w0, w1, y0, y1 in ((.32, .32, 3.70, 3.92), (.43, .43, 3.99, 4.19)): strip(k, R(-w0, -w0, y0), R(w0, -w0, y0), R(w1, -w1, y1), R(-w1, -w1, y1), "marquee", "glow", 3.4 * .5 * 2)
        strip(k, R(-.44, -.44, 4.24), R(.44, -.44, 4.24), R(.64, -.64, 4.56), R(-.64, -.64, 4.56), "cove_gold", "lit", 2)
        x, y, _ = R(-a, -a, 0); k.box((.06, .06, z1 - z0), (x, y, (z0 + z1) / 2), (0, 0, 0), "gold", .008 if k.d == 0 else 0)
    for q, lo, hi in ((.34, 3.66, 3.70), (.36, 3.92, 3.99), (.46, 4.19, 4.25), (.66, 4.55, 4.62)): g(k, -q, q, -q, q, lo, hi)
    k.solid((.80, .80, .66), (0, 0, .33)); k.solid((.56, .56, h - .6), (0, 0, .6 + (h - .6) / 2))


def column_palm(k):
    """Round column 4.62 high, foot 0.80 square: red lacquer shaft with gilded flutes, a collar of bulbs and a palm head of gilded ribs over glowing plaster, 1.70 across."""
    h = 4.62; n = S3(k, 32, 16, 8); block(k, -.40, .40, -.40, .40, 0, .12, "black", sides="FKLRT"); k.lathe([(.39, .12), (.39, .50), (.35, .58), (.35, .62), (.30, .70)], (0, 0, 0), "gold", n); rows(k, ((.392, .18), (.392, .46)), "lit", n, "frieze", .5)
    dye(k, "lit", "burgundy", lambda m: k.lathe([(.27, .68), (.245, 3.28)], (0, 0, 0), m, n)); q = S3(k, 12, 12, 6)
    for i in range(q): a = math.tau * i / q; k.box((.03, .03, 2.58), (.262 * math.cos(a), .262 * math.sin(a), 1.98), (0, 0, math.degrees(a)), "gold", 0)
    k.lathe([(.27, 3.20), (.31, 3.24), (.31, 3.28), (.28, 3.30)], (0, 0, 0), "gold", n); rows(k, ((.30, 3.30), (.30, 3.44)), "glow", n, "beads", .5); k.lathe([(.28, 3.44), (.32, 3.46), (.32, 3.50), (.25, 3.52)], (0, 0, 0), "gold", n)
    curve = [(.25, 3.50), (.27, 3.80), (.36, 4.10), (.53, 4.35), (.82, 4.54)]; y0, y1 = ROW["cove_gold"]
    for (r0, z0), (r1, z1) in zip(curve, curve[1:]):
        for i in range(n):
            a, b = math.tau * i / n, math.tau * (i + 1) / n; v = lambda z: y1 - 2 - (y1 - y0 - 4) * (z - 3.5) / 1.06 * .8; face(k, ((r0 * math.cos(a), r0 * math.sin(a), z0), (r0 * math.cos(b), r0 * math.sin(b), z0), (r1 * math.cos(b), r1 * math.sin(b), z1), (r1 * math.cos(a), r1 * math.sin(a), z1)), [(0, v(z0)), (30, v(z0)), (30, v(z1)), (0, v(z1))], "lit")
    for i in range(q): a = math.tau * i / q; k.tube([((r + .015) * math.cos(a), (r + .015) * math.sin(a), z) for r, z in curve], .016, "gold", sides=S3(k, 5, 4, 3))
    k.lathe([(.83, 4.53), (.86, 4.56), (.86, 4.62)], (0, 0, 0), "gold", n); k.solid((.78, .78, .62), (0, 0, .31)); k.solid((.50, .50, h - .6), (0, 0, .6 + (h - .6) / 2))


# ---------------------------------------------------------------- walls
def fan(k, cx, z, r, y, m, a0=8, a1=172):
    """Half sun of gilded rays on a wall, with a lamp in its middle."""
    m = (m, m // 2 + 1, 3)[k.d]
    for i in range(m): a = math.radians(a0 + (a1 - a0) * i / (m - 1)); L = r * (1 if i % 2 == 0 else .80); k.box((L - .16, .022, .026), (cx + math.cos(a) * (L + .16) / 2, y, z + math.sin(a) * (L + .16) / 2), (0, -math.degrees(a), 0), "gold", 0)
    for q in (.17, r * .62) if k.d < 2 else (): k.tube([(cx + q * math.cos(math.radians(t)), y - .008, z + q * math.sin(math.radians(t))) for t in np.linspace(0, 180, S3(k, 17, 9, 5))], .014, "gold", sides=4)
    dye(k, "glow", "warm", lambda t: k.lathe([(.14, 0), (.13, .03), (0, .06)], (cx, y + .01, z), t, S3(k, 14, 8, 5), (90, 0, 0)))


def panel(k, cx, H, kind, stone="onyx", w=2.50):
    """One bay: back-lit stone 1.90 wide in a gilded frame, fluted pilaster on both sides."""
    a = .95; block(k, cx - w / 2, cx + w / 2, -.05, 0, 0, H, "burgundy", sides="F"); pic(k, (cx - a, -.055, .14), (cx + a, -.055, .14), (cx + a, -.055, H - .30), (cx - a, -.055, H - .30), stone)
    for z0, z1 in ((.06, .14), (H - .30, H - .24)): g(k, cx - a - .07, cx + a + .07, -.12, 0, z0, z1, .01)
    for s in (-1, 1): g(k, cx + s * (a + .035) - .035, cx + s * (a + .035) + .035, -.12, 0, .14, H - .30, .01)
    strip(k, (cx - a - .06, -.101, H - .235), (cx + a + .06, -.101, H - .235), (cx + a + .06, -.101, H - .10), (cx - a - .06, -.101, H - .10), "marquee", "glow"); block(k, cx - a - .06, cx + a + .06, -.10, 0, H - .24, H - .10, "burgundy", sides="LRTB"); g(k, cx - w / 2, cx + w / 2, -.13, 0, H - .10, H); g(k, cx - w / 2, cx + w / 2, -.13, 0, 0, .06)
    for s in (-1, 1):   # pilaster with a lamp shell on top
        x = cx + s * (w / 2 - .11)
        for q in (-.055, 0, .055) if k.d < 2 else (0,): k.box((.032, .06, H - .62), (x + q, -.055, .06 + (H - .62) / 2), (0, 0, 0), "gold", 0)
        k.lathe([(.05, 0), (.10, .20), (.12, .22)], (x, -.055, H - .56), "gold", S3(k, 10, 6, 4), squash=(1, .55)); dye(k, "glow", "warm", lambda m: k.lathe([(.09, 0), (.08, .06), (0, .10)], (x, -.055, H - .34), m, S3(k, 10, 6, 4), squash=(1, .55)))
    z0, z1 = .14, H - .30
    if kind == "fan": fan(k, cx, z0 + .02, 1.05, -.075, 13); fan(k, cx, z0 + 1.22, .92, -.075, 11) if H > 2.6 else None; [g(k, cx + s * .62 - .012, cx + s * .62 + .012, -.085, -.06, z0 + 1.3, z1) for s in (-1, 1)]
    elif kind == "lattice":
        n = S3(k, 4, 4, 2); hh = z1 - z0
        for i in range(n):
            for s in (-1, 1): L = math.hypot(2 * a, hh / n * 2) if False else math.hypot(2 * a, hh / n); k.box((L, .018, .022), (cx, -.072 - .004 * s, z0 + hh * (i + .5) / n), (0, s * math.degrees(math.atan2(hh / n, 2 * a)), 0), "gold", 0)
            k.lathe([(.075, 0), (.06, .02), (0, .035)], (cx, -.075, z0 + hh * (i + .5) / n), "gold", S3(k, 12, 7, 4), (90, 0, 0))
    else:   # arch: tall gilded arches one in the other with a drop of crystal lamps
        for q in (.80, .58, .36): top = z1 - .12 - q; pts = [(cx - q, -.075, z0)] + [(cx - q * math.cos(t), -.075, top + q * math.sin(t)) for t in np.linspace(0, math.pi, S3(k, 15, 8, 5))] + [(cx + q, -.075, z0)]; k.tube(pts, .015, "gold", sides=4)
        dye(k, "glow", "crystal", lambda m: [k.lathe([(0, -.13), (.05, -.05), (0, .06)], (cx, -.085, z1 - .75 - i * .30), m, S3(k, 8, 5, 4)) for i in range(5 if k.d < 2 else 0)] or tone(k, (cx - .02, -.09, 1), (cx + .02, -.09, 1), (cx + .02, -.09, 2), (cx - .02, -.09, 2), "crystal", m))


def panels(kinds, H, pitch=3.20, stone="onyx"):
    def f(k):
        n = len(kinds)
        for i, q in enumerate(kinds): x = (i - (n - 1) / 2) * pitch; panel(k, x, H, q, stone); k.solid((2.50, .10, H), (x, -.05, H / 2))
    f.__doc__ = f"{len(kinds)} back-lit wall panels ({', '.join(kinds)}) {2.5 + pitch * (len(kinds) - 1):.2f} wide, {H} high, bays {pitch} apart, back on y 0; hang z 0 on the dado."; return f


def portal(W, H, text, size, pw=.50, hh=.80, crest=0, exit=False, deep=.26, sub=None, colour="warm", back=False):
    """Lit frame round an opening W x H: pylons of onyx and bulbs, header with letters, optional half sun on top."""
    def f(k):
        x1, x2 = W / 2 + .02, W / 2 + .02 + pw
        for s in (-1, 1):
            a, b = sorted((s * x1, s * x2)); block(k, a, b, -deep, 0, 0, H, "burgundy", sides="LR"); m = (a + b) / 2; q = pw / 2 - .11; pic(k, (m - q, -deep - .004, .42), (m + q, -deep - .004, .42), (m + q, -deep - .004, H - .06), (m - q, -deep - .004, H - .06), "onyx", "lit", 2, 0, (.34, 0, .66, 1)); block(k, a, b, -deep - .02, 0, 0, .36, "black", sides="FLR"); g(k, a - .01, b + .01, -deep - .03, 0, .34, .42)
            for x, row in ((m - pw / 2 + .055, 0), (m + pw / 2 - .055, 0)): strip(k, (x + .05, -deep, .42), (x + .05, -deep, H), (x - .05, -deep, H), (x - .05, -deep, .42), "beads", "glow", 2.1)
            for x in (m - q, m + q): g(k, x - .012, x + .012, -deep - .03, -deep, .42, H)
            for z in (H * .40, H * .70): g(k, m - q, m + q, -deep - .025, -deep, z - .02, z + .02)
            k.solid((pw, deep, H), (m, -deep / 2, H / 2))
        d = deep + .06; block(k, -x2, x2, -d, 0, H, H + hh, "burgundy", sides="FLRTB"); g(k, -x2 - .03, x2 + .03, -d - .03, 0, H - .01, H + .05, .01); g(k, -x2 - .03, x2 + .03, -d - .03, 0, H + hh - .06, H + hh, .01); y = -d - .003
        for z in (H + .05, H + hh - .18): strip(k, (-x2, y, z), (x2, y, z), (x2, y, z + .12), (-x2, y, z + .12), "marquee", "glow")
        L = min(x2 - .15, len(text) * size * .33 + .12); zc = H + hh / 2 - .005
        for s in (-1, 1) if not exit else (-1,): strip(k, *((s * L, y, zc - .10), (s * (x2 - .06), y, zc - .10), (s * (x2 - .06), y, zc + .10), (s * L, y, zc + .10)) if s > 0 else ((-(x2 - .06), y, zc - .10), (-L, y, zc - .10), (-L, y, zc + .10), (-(x2 - .06), y, zc + .10)), "frieze", "lit", 3.2) if x2 - L > .5 else None
        words(k, text, size, (0, y, zc), "glow", colour)
        if exit: words(k, "EXIT", .20, (x2 - .42, y - .005, zc), "glow", "green", .03)
        if crest: fan(k, 0, H + hh, crest, -d * .5, 17, 4, 176); block(k, -crest * .5, crest * .5, -d * .5 + .03, 0, H + hh, H + hh + crest * .35, "burgundy", sides="F") if False else None
        k.solid((2 * x2, d, hh), (0, -d / 2, H + hh / 2))
    f.__doc__ = f"Lit portal for an opening {W} wide and {H} high: {2 * (W / 2 + .02 + pw):.2f} x {H + hh + crest:.2f}, {deep + .09:.2f} deep, back on y 0; letters {text}."; return f


def wheel_stage(k):
    """Stage frame for the grand wheel: opening 3.40 x 3.20, 4.90 wide, 4.72 high, back on y 0; sunburst wall behind the wheel (0.03 deep), pylons 0.30 deep, crest with bulbs."""
    portal(3.40, 3.20, "GRAND WHEEL", .46, pw=.72, hh=.86, deep=.30)(k); X0, Y0, X1, Y1 = PIC["sun"]; n = S3(k, 8, 5, 3); W, zc = 1.70, 1.60   # the quarter sun, laid out four times
    for qx in (-1, 1):
        for qz in (-1, 1):
            a, b, c, d = (0, -.03, zc), (W, -.03, zc), (W, -.03, zc + 1.6), (0, -.03, zc + 1.6); T = [(X0 + 1, Y1 - 1), (X0 + 178, Y1 - 1), (X0 + 178, Y1 - 168), (X0 + 1, Y1 - 168)]; pts = [(qx * x, y, zc + qz * (z - zc)) for x, y, z in (a, b, c, d)]
            if qx * qz < 0: pts, T = pts[::-1], T[::-1]
            face(k, pts, T, "lit")
    fan(k, 0, 4.06, .64, -.18, 17, 4, 176)
    for i in range(19): a = math.pi * (i + .5) / 19; bulb(k, .70 * math.cos(a), -.16, 4.06 + .70 * math.sin(a) * .92, (90, 0, 0), .032)


def cage(k):
    """Front of the cashier's cage, 5.10 wide, 3.95 high, back on y 0: open middle bay 2.36 x 2.78 for the add-on's cashier, two teller windows with brass bars, marble counter and lit back wall, 0.62 deep, header with bulbs."""
    W, o, H = 2.55, 1.18, 2.78; d = .62
    for s in (-1, 1):
        a, b = sorted((s * o, s * W)); m = (a + b) / 2; block(k, a, b, -d, 0, 0, 1.04, "black", sides="FLR"); g(k, a, b, -d - .015, 0, 0, .08); strip(k, (a + .06, -d - .003, .20), (b - .06, -d - .003, .20), (b - .06, -d - .003, .44), (a + .06, -d - .003, .44), "frieze", "lit", 3.84); g(k, a + .10, b - .10, -d - .012, -d, .54, .56); g(k, a + .10, b - .10, -d - .012, -d, .94, .96)
        dye(k, "lit", "marble", lambda q: k.box((b - a + .06, .30, .05), (m, -d - .02, 1.065), (0, 0, 0), q, .012 if k.d == 0 else 0)); pic(k, (a, -.04, 1.04), (b, -.04, 1.04), (b, -.04, H), (a, -.04, H), "onyx", "lit", 2, 0, (0, .1, 1, .7)); tone(k, (a, -d + .1, 1.09), (b, -d + .1, 1.09), (b, -.04, 1.09), (a, -.04, 1.09), "walnut")
        for x in (a + .035, b - .035): g(k, x - .035, x + .035, -d, -.0, 1.09, H, .008);
        n = S3(k, 9, 9, 5); hole = .30
        for i in range(n):
            x = a + .07 + (b - a - .14) * (i + 1) / (n + 1); low = 1.42 if abs(x - m) < hole else 1.09; bar3(k, (x, -d + .03, low), (x, -d + .03, 2.44), .010, "gold", (6, 4, 3))
        for z in (1.42, 2.02, 2.44): g(k, a + .07, b - .07, -d + .012, -d + .048, z - .014, z + .014)
        if k.d < 2:
            for i in range(n + 1): x = a + .07 + (b - a - .14) * (i + .5) / (n + 1); k.tube([(x + .05 * math.cos(t), -d + .03, 2.23 + .16 * math.sin(t)) for t in np.linspace(0, math.tau, S3(k, 9, 6, 4))[:-1]], .006, "gold", closed=True, sides=3)
        dye(k, "glow", "warm", lambda q: k.box((.60, .06, .05), (m, -.30, H - .05), (0, 0, 0), q, 0)); g(k, m - .15, m + .15, -d - .11, -d + .05, 1.092, 1.105); k.box((.34, .05, .30), (m - .30 * s, -.16, 1.27), (0, 0, 0), "gold", 0)
        for j in range(3 if k.d < 2 else 0): dye(k, "lit", ("ivory", "red", "emerald")[j], lambda q: k.lathe([(.022, 0), (.022, .05 + .02 * j)], (m + s * (.15 + j * .06), -.34, 1.09), q, S3(k, 10, 6, 4)))
        k.solid((b - a, d + .1, H), (m, -d / 2, H / 2))
    D = d + .08; block(k, -W, W, -D, 0, H, 3.86, "burgundy", sides="FLRT"); block(k, -o, o, -D, 0, H, 3.0, "burgundy", sides="B"); [block(k, *sorted((s * o, s * W)), -D, 0, H, 3.0, "ivory", sides="B") for s in (-1, 1)]; g(k, -W - .03, W + .03, -D - .03, 0, H - .01, H + .05, .01); g(k, -W - .03, W + .03, -D - .03, 0, 3.86, 3.95, .012); y = -D - .003
    for z in (H + .05, 3.71): strip(k, (-W, y, z), (W, y, z), (W, y, z + .15), (-W, y, z + .15), "marquee", "glow")
    words(k, "CASHIER", .66, (0, y, 3.345)); [strip(k, *((s * 1.62 if s > 0 else -W + .06, y, 3.22), (W - .06 if s > 0 else -1.62, y, 3.22), (W - .06 if s > 0 else -1.62, y, 3.46), (s * 1.62 if s > 0 else -W + .06, y, 3.46)), "frieze", "lit", 3.84) for s in (-1, 1)]; k.solid((2 * W, D, 1.10), (0, -D / 2, 3.40))


def cage_lobby(k):
    """Lit header and pilasters over the two cashier windows of the lobby: 4.70 wide, back on y 0, pilasters at x +-2.20, header 2.46 to 3.36, 0.24 deep; letters CASHIER."""
    H, W = 2.46, 2.35
    for s in (-1, 1): x = s * 2.20; block(k, x - .15, x + .15, -.16, 0, 0, H, "burgundy", sides="FLR"); pic(k, (x - .09, -.164, .30), (x + .09, -.164, .30), (x + .09, -.164, H - .05), (x - .09, -.164, H - .05), "onyx", "lit", 2, 0, (.4, 0, .6, 1)); g(k, x - .17, x + .17, -.18, 0, 0, .26); [g(k, x + q - .012, x + q + .012, -.18, -.15, .26, H) for q in (-.10, .10)]; k.solid((.30, .16, H), (x, -.08, H / 2))
    block(k, -W, W, -.24, 0, H, 3.32, "burgundy", sides="FLRTB"); g(k, -W - .02, W + .02, -.27, 0, H - .01, H + .04, .01); g(k, -W - .02, W + .02, -.27, 0, 3.30, 3.36, .01)
    for z in (H + .04, 3.18): strip(k, (-W, -.243, z), (W, -.243, z), (W, -.243, z + .12), (-W, -.243, z + .12), "marquee", "glow")
    words(k, "CASHIER", .52, (0, -.243, 2.90)); k.solid((2 * W, .24, .86), (0, -.12, 2.89))


def sign_hung(text, W, H, size, colour="warm", drop=.60):
    """Double-sided sign on two rods."""
    def f(k):
        z1 = -drop; z0 = z1 - H; zc = (z0 + z1) / 2
        for s in (-1, 1): bar3(k, (s * W * .36, 0, .36), (s * W * .36, 0, z1), .014, "gold")
        block(k, -W / 2, W / 2, -.11, .11, z0, z1, "burgundy", sides="FKLRTB")
        for z in (z0, z1): g(k, -W / 2 - .04, W / 2 + .04, -.15, .15, z - .03, z + .03, .01)
        for s in (-1, 1): g(k, s * (W / 2 + .01) - .03, s * (W / 2 + .01) + .03, -.15, .15, z0, z1, .01); strip(k, (s * (W / 2 + .042), s * -.10, z0), (s * (W / 2 + .042), s * .10, z0), (s * (W / 2 + .042), s * .10, z1), (s * (W / 2 + .042), s * -.10, z1), "neon_warm", "glow", 1)
        for z in (z0 + .03, z1 - .13): strip(k, (-W / 2, -.113, z), (W / 2, -.113, z), (W / 2, -.113, z + .10), (-W / 2, -.113, z + .10), "marquee", "glow"); strip(k, (W / 2, .113, z), (-W / 2, .113, z), (-W / 2, .113, z + .10), (W / 2, .113, z + .10), "marquee", "glow")
        words(k, text, size, (0, -.113, zc), "glow", colour, .04); mark = {m: len(t) for m, t in k.tris.items()}; words(k, text, size, (0, -.113, zc), "glow", colour, .04)
        for m, t in k.tris.items():   # the second line turned round to the other face
            for i in range(mark.get(m, 0), len(t)): t[i] = [((-p[0], -p[1], p[2]), (-n[0], -n[1], n[2]), u) for p, n, u in t[i]]
        fan(k, 0, z1 + .02, .34, 0, 9) if k.d < 2 else None
        k.solid((W, .24, H), (0, 0, zc))
    f.__doc__ = f"Hanging sign {text}, {W} x {H}, lit letters on both faces, z 0 = ceiling ribs, lower edge at {-drop - H:.2f}."; return f


# ---------------------------------------------------------------- the feature: a great armillary sphere, the meridian ring of the house
def armillary(k):
    """Gilded armillary sphere on a round black plinth with a ring of lit water, 1.96 across, 3.46 high: the emblem of The Meridian."""
    n = S3(k, 40, 20, 10); R = .98; dye(k, "lit", "black", lambda m: k.lathe([(R - .02, 0), (R - .02, .34)], (0, 0, 0), m, n)); k.lathe([(R, 0), (R, .05), (R - .02, .06)], (0, 0, 0), "gold", n); k.lathe([(R - .02, .32), (R, .34), (R, .40), (R - .09, .42), (R - .09, .36)], (0, 0, 0), "gold", n); rows(k, ((R - .016, .10), (R - .016, .28)), "lit", n, "frieze", 1.4 if False else 1.375)
    y0, y1 = ROW["neon_aqua"]   # water: darker at the rim, bright at the foot of the inner drum
    for i in range(n): a, b = math.tau * i / n, math.tau * (i + 1) / n; P = lambda q, t: (q * math.cos(t), q * math.sin(t), .37); face(k, (P(R - .09, a), P(R - .09, b), P(.56, b), P(.56, a)), [(0, y0 + 2), (30, y0 + 2), (30, y0 + 13), (0, y0 + 13)], "lit")
    rows(k, ((.56, .36), (.52, .92)), "lit", n, "cove_gold", 1); q = S3(k, 16, 16, 8)
    for i in range(q): a = math.tau * i / q; k.box((.05, .035, .56), (.555 * math.cos(a), .555 * math.sin(a), .64), (0, 0, math.degrees(a)), "gold", 0)
    k.lathe([(.60, .92), (.62, .95), (.62, 1.0), (.54, 1.03)], (0, 0, 0), "gold", n); dye(k, "lit", "black", lambda m: k.lathe([(.54, 1.02), (.54, 1.12), (.40, 1.15)], (0, 0, 0), m, n)); rows(k, ((.545, 1.035), (.545, 1.105)), "glow", n, "beads", 1); k.lathe([(.30, 1.14), (.20, 1.20), (.09, 1.30), (.07, 1.42), (.13, 1.48), (.13, 1.52)], (0, 0, 0), "gold", S3(k, 20, 12, 7))
    C = Vector((0, 0, 2.42)); r = .92
    def hoop(q, wide, thick, turn, mat="gold", m=None):   # flat band standing round the centre
        m = m or S3(k, 48, 24, 12); E = Euler([math.radians(t) for t in turn]).to_matrix(); A = lambda rr, a, h: tuple(E @ Vector((rr * math.cos(a), rr * math.sin(a), h)) + C)
        for i in range(m):
            a, b = math.tau * i / m, math.tau * (i + 1) / m
            for q0, h0, q1, h1 in ((q, -wide, q, wide), (q - thick, wide, q - thick, -wide), (q, wide, q - thick, wide), (q - thick, -wide, q, -wide)): face(k, (A(q0, a, h0), A(q0, b, h0), A(q1, b, h1), A(q1, a, h1)), [(8, 480), (12, 480), (12, 484), (8, 484)], mat)
    hoop(r, .055, .035, (90, 0, 22)); hoop(r - .05, .040, .03, (90, 0, 112)); hoop(r - .02, .06, .03, (23.4, 0, 22)); hoop(r + .07, .035, .05, (0, 0, 0))
    for h, q in ((.42, .80), (-.42, .80)): E = Euler((math.radians(23.4), 0, math.radians(22))).to_matrix(); m = S3(k, 36, 18, 9); k.tube([tuple(E @ Vector((q * math.cos(math.tau * i / m), q * math.sin(math.tau * i / m), h)) + C) for i in range(m)], .014, "gold", closed=True, sides=4)
    for i in range(24 if k.d == 0 else 0): a = math.tau * i / 24; bulb(k, (r + .07) * math.cos(a), (r + .07) * math.sin(a), 2.42, (0, 90, math.degrees(a)), .022)
    for i in range(4): a = math.tau * i / 4 + .4; k.tube([(.10 * math.cos(a), .10 * math.sin(a), 1.50), (.55 * math.cos(a), .55 * math.sin(a), 1.56), (.88 * math.cos(a), .88 * math.sin(a), 1.95), ((r + .05) * math.cos(a), (r + .05) * math.sin(a), 2.40)], .022, "gold", sides=S3(k, 7, 5, 3))
    E = Euler((math.radians(23.4), 0, math.radians(22))).to_matrix(); ax = E @ Vector((0, 0, 1)); bar3(k, tuple(C - ax * 1.02), tuple(C + ax * 1.06), .014, "gold"); tip = C + ax * 1.04; dye(k, "glow", "warm", lambda m: k.lathe([(0, -.04), (.035, 0), (0, .05)], tuple(tip), m, 6))
    dye(k, "glow", "amber", lambda m: k.lathe([(.26 * math.sin(math.pi * i / S3(k, 10, 6, 4)), -.26 * math.cos(math.pi * i / S3(k, 10, 6, 4))) for i in range(S3(k, 10, 6, 4) + 1)], tuple(C), m, S3(k, 20, 12, 7)))
    for t in ((0, 0, 0), (90, 0, 0), (90, 0, 90)): q = Matrix(E.to_4x4()); m = S3(k, 20, 12, 8); e2 = Euler([math.radians(x) for x in t]).to_matrix(); k.tube([tuple(E @ (e2 @ Vector((.268 * math.cos(math.tau * i / m), .268 * math.sin(math.tau * i / m), 0))) + C) for i in range(m)], .008, "gold", closed=True, sides=3)
    k.solid((1.80, 1.80, .42), (0, 0, .21)); k.solid((1.10, 1.10, 1.2), (0, 0, .75)); k.solid((1.4, 1.4, 1.9), (0, 0, 2.42))


def floor_compass(k):
    """Compass rose laid in the marble floor, 4.20 across, 6 mm thick, no collision. z 0 = floor."""
    x0, y0, x1, y1 = PIC["compass"]; n = S3(k, 12, 6, 3); R = 2.10
    for q in range(4):
        for i in range(n): a, b = [math.pi / 2 * (i + t) / n for t in (0, 1)]; o = q * math.pi / 2; T = lambda t: (x0 + 1.5 + 252 * math.cos(t), y1 - 1.5 - 252 * math.sin(t)); face(k, ((0, 0, .006), (R * math.cos(a + o), R * math.sin(a + o), .006), (R * math.cos(b + o), R * math.sin(b + o), .006)), [(x0 + 1.5, y1 - 1.5), T(a), T(b)], "lit")
    k.lathe([(R + .05, 0), (R + .04, .007), (R - .02, .008)], (0, 0, 0), "gold", n * 4) if False else [face(k, ((R * math.cos(a), R * math.sin(a), .007), ((R + .06) * math.cos(a), (R + .06) * math.sin(a), .004), ((R + .06) * math.cos(b), (R + .06) * math.sin(b), .004), (R * math.cos(b), R * math.sin(b), .007)), [(0, 0), (40, 0), (40, 40), (0, 40)], "gold") for a, b in [(math.tau * i / (4 * n), math.tau * (i + 1) / (4 * n)) for i in range(4 * n)]]


# ---------------------------------------------------------------- lounge bar
def bar_canopy(k):
    """Lit canopy over the bar, 6.60 long (x), 2.10 deep (y -2.10 to 0, back on the wall), hangs at the wall between z 0 and 0.62; front with letters THE LOUNGE, light lines, glasses hanging below; blue onyx wall above the back bar down to -0.40."""
    W = 3.30; block(k, -W, W, -2.10, 0, .0, .62, "night", sides="FLRT"); tone(k, (-W, 0, 0), (W, 0, 0), (W, -2.10, 0), (-W, -2.10, 0), "walnut")
    for z in (0, .62): g(k, -W - .03, W + .03, -2.13, 0, z - .025, z + .025, .01)
    y = -2.103
    for z in (.03, .47): strip(k, (-W, y, z), (W, y, z), (W, y, z + .12), (-W, y, z + .12), "marquee", "glow")
    words(k, "THE LOUNGE", .36, (0, y, .305), "glow", "warm", .04)
    for s in (-1, 1): strip(k, *((s * 1.75 if s > 0 else -W + .05, y, .21), (W - .05 if s > 0 else -1.75, y, .21), (W - .05 if s > 0 else -1.75, y, .41), (s * 1.75 if s > 0 else -W + .05, y, .41)), "frieze", "lit", 3.2); strip(k, *(((W + .003, -2.10, .06), (W + .003, 0, .06), (W + .003, 0, .18), (W + .003, -2.10, .18)) if s > 0 else ((-W - .003, 0, .06), (-W - .003, -2.10, .06), (-W - .003, -2.10, .18), (-W - .003, 0, .18))), "marquee", "glow")
    for q in (-1.90, -.75): strip(k, (-W + .1, q + .04, -.027), (W - .1, q + .04, -.027), (W - .1, q - .04, -.027), (-W + .1, q - .04, -.027), "neon_warm", "glow", 1)
    for i in range(4): x = -W + W / 2 * i; pic(k, (x + .03, -.02, -.40), (x + W / 2 - .03, -.02, -.40), (x + W / 2 - .03, -.02, 0), (x + .03, -.02, 0), "onyx_blue", "lit", 2, 0, (0, .4, 1, .7))
    for q in (-1.62, -1.38): bar3(k, (-W + .5, q, -.05), (W - .5, q, -.05), .010, "gold", (5, 3, 3))
    for i in range(22 if k.d == 0 else 0):   # glasses, foot up
        x = -W + .62 + i * .255; dye(k, "glow", "crystal", lambda m: k.lathe([(.030, -.17), (.034, -.12), (.018, -.085), (.004, -.075), (.004, -.012), (.030, -.006)], (x, -1.50, -.045), m, 6))
    k.solid((2 * W, 2.10, .62), (0, -1.05, .31))


def ropes(k):
    """Two gilded posts with a sagging red velvet rope, 1.80 long (x), 1.00 high."""
    for s in (-1, 1):
        k.lathe([(.16, 0), (.16, .02), (.05, .05), (.022, .09), (.022, .88), (.045, .90), (.045, .93), (.03, .95), (.045, .98), (0, 1.03)], (s * .90, 0, 0), "gold", S3(k, 16, 9, 5)); k.solid((.30, .30, .98), (s * .90, 0, .49))
    dye(k, "lit", "burgundy", lambda m: k.tube([(-.86 + 1.72 * i / 12, 0, .88 - .26 * (1 - (2 * i / 12 - 1) ** 2)) for i in range(0, 13, (1, 2, 3)[k.d])], .022, m, sides=S3(k, 8, 5, 3)))


def ceiling_lobby(k):
    """The whole lobby ceiling in one piece, 19.60 (x) x 15.45 (y), centred on x 10.2, y 47.875 of the building: ten coffered fields between the ivory beams, 0.13 deep, z 0 = underside of the ribs."""
    X = ((.42, 6.08, 2), (6.52, 13.78, 3), (14.22, 19.98, 2)); Y = ((44.12, 47.08, 1), (47.52, 52.18, 2), (52.62, 55.58, 1)); fields = [(a, b, c, d, i, j) for a, b, i in X for c, d, j in Y] + [(13.62, 19.60, 40.55, 43.75, 3, 1)]
    for x0, x1, y0, y1, nx, ny in fields:
        for i in range(nx):
            for j in range(ny): w, d = (x1 - x0) / nx, (y1 - y0) / ny; coffer(k, x0 + i * w - 10.2, x0 + (i + 1) * w - 10.2, y0 + j * d - 47.875, y0 + (j + 1) * d - 47.875, "medal_red", lift=.13)


def window_watch(k):
    """One-way window of the security room for an opening 3.60 x 1.40: black glass under a gilded lattice, stepped frame with a row of small bulbs. Origin at the middle of the lower edge, back on y 0, 0.09 deep. The black side faces -y only, so the guards still look out."""
    W, H = 1.80, 1.40; tone(k, (-W, -.012, 0), (W, -.012, 0), (W, -.012, H), (-W, -.012, H), "black")
    for z0, z1 in ((-.11, 0), (H, H + .11)): g(k, -W - .11, W + .11, -.07, 0, z0, z1, .012); strip(k, (-W - .08, -.073, z0 + .025), (W + .08, -.073, z0 + .025), (W + .08, -.073, z1 - .025), (-W - .08, -.073, z1 - .025), "beads", "glow", 1.9)
    for s in (-1, 1): g(k, *sorted((s * W, s * (W + .11))), -.07, 0, 0, H, .012)
    n = S3(k, 4, 4, 2); w = 2 * W / n; m = S3(k, 20, 10, 6)
    for i in range(n):
        x = -W + w * (i + .5)
        if i: g(k, x - w / 2 - .012, x - w / 2 + .012, -.035, -.012, 0, H)
        if k.d == 2: continue
        for s in (-1, 1): k.box((math.hypot(w, H), .012, .016), (x, -.022, H / 2), (0, s * math.degrees(math.atan2(H, w)), 0), "gold", 0)
        k.tube([(x + .27 * math.cos(math.tau * q / m), -.026, H / 2 + .27 * math.sin(math.tau * q / m)) for q in range(m)], .010, "gold", closed=True, sides=4)
    k.solid((2 * W + .2, .07, H + .2), (0, -.035, H / 2))


def stand_host(k):
    """Host's stand of the gaming hall, 0.62 x 0.50 x 1.16: black lacquer body with an onyx front, gilded edges, sloped top with a book and a small lamp; the host stands at +y."""
    block(k, -.27, .27, -.20, .20, .08, 1.0, "black", sides="FKLR"); g(k, -.31, .31, -.24, .24, 0, .08, .01); pic(k, (-.17, -.205, .20), (.17, -.205, .20), (.17, -.205, .88), (-.17, -.205, .88), "onyx", "lit", 2, 0, (.2, .25, .8, .8))
    for s in (-1, 1): g(k, s * .185 - .015, s * .185 + .015, -.225, -.20, .20, .88); g(k, s * .27 - .012, s * .27 + .012, -.212, -.188, .08, 1.0)
    for z in (.19, .89): g(k, -.20, .20, -.225, -.20, z - .015, z + .015)
    g(k, -.31, .31, -.24, .24, .99, 1.03, .008); dye(k, "lit", "black", lambda m: k.box((.60, .47, .03), (0, 0, 1.085), (12, 0, 0), m, .006 if k.d == 0 else 0)); block(k, -.28, .28, -.21, .21, 1.03, 1.06, "black", sides="FKLR"); dye(k, "lit", "ivory", lambda m: k.box((.30, .22, .02), (-.05, .02, 1.115), (12, 0, 0), m, 0))
    k.tube([(.22, -.12, 1.07), (.22, -.12, 1.27), (.17, -.06, 1.32), (.08, 0, 1.31)], .009, "gold", sides=S3(k, 6, 4, 3)); dye(k, "glow", "warm", lambda m: k.box((.13, .035, .02), (.05, .02, 1.295), (0, 0, -30), m, 0)); k.solid((.62, .50, 1.10), (0, 0, .55))


def bin_gold(k):
    """Round lobby bin with a sand tray, 0.38 across, 0.80 high: black lacquer drum with gilded flutes and rings."""
    n = S3(k, 24, 14, 8); q = S3(k, 12, 12, 6); dye(k, "lit", "black", lambda m: k.lathe([(.165, .04), (.165, .66)], (0, 0, 0), m, n)); k.lathe([(.19, 0), (.19, .04), (.17, .055)], (0, 0, 0), "gold", n); k.lathe([(.17, .65), (.19, .665), (.19, .70), (.15, .72)], (0, 0, 0), "gold", n)
    dye(k, "lit", "black", lambda m: k.lathe([(.13, .70), (.13, .75)], (0, 0, 0), m, n)); k.lathe([(.13, .75), (.185, .765), (.19, .80), (.165, .80), (.15, .775)], (0, 0, 0), "gold", n); dye(k, "lit", "ivory", lambda m: k.lathe([(.155, .80), (.10, .812), (0, .815)], (0, 0, 0), m, n))
    for i in range(q): a = math.tau * i / q; k.box((.014, .018, .58), (.168 * math.cos(a), .168 * math.sin(a), .355), (0, 0, math.degrees(a)), "gold", 0)
    k.solid((.36, .36, .80), (0, 0, .40))

# ---------------------------------------------------------------- the list
GX, GY = 11.66 / 5, 14.86 / 6
SMALL = [(-10.15 + .4, None)]
MODELS = {
    "ceiling_meridian_corner_s": coffers(6.83, 3.63, 3, 2, "SW"), "ceiling_meridian_corner_s_b": coffers(6.83, 3.63, 3, 2, "SE"), "ceiling_meridian_mid_s": coffers(11.66, 3.63, 5, 2, "S"),
    "ceiling_meridian_side": coffers(6.83, 14.86, 3, 6, "W"), "ceiling_meridian_end": coffers(11.66, 2 * GY, 5, 2), "ceiling_meridian_flank": coffers(GX, 2 * GY, 1, 2),
    "ceiling_meridian_corner_n": coffers(6.83, 10.78, 3, 4, "NW"), "ceiling_meridian_corner_n_b": coffers(6.83, 10.78, 3, 4, "NE"), "ceiling_meridian_mid_n": coffers(11.66, 10.78, 5, 4, "N"),
    "ceiling_meridian_beams": beams, "ceiling_meridian_dome": dome,
    "ceiling_meridian_high": coffers(20.40, 8.90, 8, 4, "NSEW", "medal_green", lift=.15, drop=.20, red=False), "ceiling_meridian_lobby": ceiling_lobby, "ceiling_meridian_stars": ceiling_stars,
    "chandelier_meridian_grand": chandelier_grand, "chandelier_meridian_drum": chandelier_drum, "chandelier_meridian_long": chandelier_long, "chandelier_meridian_halo": chandelier_halo,
    "column_meridian_onyx": column_onyx, "column_meridian_palm": column_palm,
    "wallpanel_meridian_four": panels(("fan", "lattice", "fan", "arch"), 3.36), "wallpanel_meridian_pair": panels(("arch", "fan"), 3.36), "wallpanel_meridian_one": panels(("fan",), 3.36), "wallpanel_meridian_lattice": panels(("lattice",), 3.36), "wallpanel_meridian_low": panels(("lattice", "fan"), 2.94, 2.70), "wallpanel_meridian_low_one": panels(("arch",), 2.94),
    "portal_meridian_hall": portal(6.0, 3.62, "THE MERIDIAN", .52, .46, .74, exit=True), "portal_meridian_casino": portal(6.0, 3.62, "CASINO", .56, .36, .72), "portal_meridian_lounge": portal(8.0, 3.62, "THE LOUNGE", .52, .28, .74), "portal_meridian_high": portal(3.0, 3.08, "HIGH LIMIT", .50, .56, .84, crest=.62),
    "wallpanel_meridian_blue": panels(("arch",), 2.94, stone="onyx_blue"), "window_meridian_watch": window_watch, "stand_meridian_host": stand_host, "bin_meridian_gold": bin_gold, "stage_meridian_wheel": wheel_stage, "cage_meridian_front": cage, "cage_meridian_lobby": cage_lobby, "sign_meridian_slots": sign_hung("SLOTS", 2.90, .86, .72, drop=.55), "sign_meridian_tables": sign_hung("TABLE GAMES", 3.60, .66, .46, drop=.62),
    "statue_meridian_sphere": armillary, "floor_meridian_compass": floor_compass, "bar_meridian_canopy": bar_canopy, "stanchion_meridian_velvet": ropes}
if MINE:
    for _n, _f in MODELS.items(): make(_n, _f, SKIN2 if _n.startswith("chandelier") else SKIN, **SW4)
