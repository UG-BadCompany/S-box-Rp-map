"""Aether Networks around the map: billboards, welcome signs, banners, poster frames, light boxes, plates.
Run: python blender_run.py kit_brand.py [model ...]   It writes to .build/kit_brand; kit_brand_install.py tests every file outside the editor and copies it into Assets.
THE LOGO is drawn in tools/brand/aether_shape.py and nowhere else; the name and all other words are letter outlines of the engine's Poppins font, cut as geometry
with far levels, so nothing one has to read is a picture. A finished picture can replace the emblem everywhere: tools/brand/logo.png. See docs/BRAND.md.
Fronts face -y, ground pieces stand on z 0, wall pieces have their back on y 0. Board fields are given at each model; brand.cs uses the same numbers."""
import kit_core
from kit_core import *
sys.path.insert(0, str(ROOT / "tools" / "brand"))
import aether_shape as logo_shape

kit_core.MDL = ROOT / ".build" / "kit_brand"; kit_core.MDL.mkdir(parents=True, exist_ok=True)
M.update(materials()); P = "materials/ironvale_kit/"; LOGO = ROOT / "tools" / "brand" / "logo.png"; HAS = LOGO.exists(); LOGO_SIZE = (1, 1)


# ---------------------------------------------------------------- pictures: three of 1024, soft backgrounds only. Everything one has to read is geometry.
def lerp(stops, t):
    t = np.clip(t, 0, 1); return np.stack([np.interp(t, [s[0] for s in stops], [s[1][c] for s in stops]) for c in range(3)], -1)


def ridge(w, seed, base, high, cells):
    """Height of a hill line per column, seen from the top (0..1)."""
    r = np.random.default_rng(seed); y = np.zeros(w); a = 1.0
    for o in range(5):
        n = cells * 2 ** o; g = r.uniform(-1, 1, n + 2); x = np.arange(w) * n / w; i = x.astype(int); t = x - i; t = t * t * (3 - 2 * t); y += a * (g[i] * (1 - t) + g[i + 1] * t); a *= .46
    return base - high * (y / 1.8)


def scene(w, h, sky, hills, glow=None, sea=None, stars=0, seed=1):
    v, u = np.mgrid[0:h, 0:w]; v = (v + .5) / h; u = (u + .5) / w; c = lerp(sky, v)
    if stars:
        r = np.random.default_rng(seed + 90); xs, ys, b = r.integers(2, w - 2, stars), (r.random(stars) ** 1.6 * h * .5).astype(int) + 1, r.random(stars)
        for x, y, q in zip(xs, ys, b): c[y, x] += 70 + 110 * q; c[y, x + 1] += 40 * q
    if glow: x, y, sx, sy, col, k = glow; c += np.exp(-((u - x) / sx) ** 2 - ((v - y) / sy) ** 2)[..., None] * np.array(col) * k
    if sea:
        top, col = sea; m = v > top; q = np.array(col) * (1.06 - .4 * (v - top)[..., None] / (1 - top)); c = np.where(m[..., None], c[int(top * h) - 2][None, :, :] * .45 + q * .55 + (noise(1024, 9, 200, seed + 5)[:h, :w] * 7)[..., None], c)
    for n, (base, high, cells, col, haze) in enumerate(hills):
        y = ridge(w, seed * 10 + n, base, high, cells)[None, :]; m = np.clip((v - y) * h, 0, 1)[..., None]; d = np.clip((v - y) / .22, 0, 1)[..., None]; c = c * (1 - m) + (np.array(col) * (1 - d * haze) + np.array(sky[-1][1]) * d * haze) * m
    return c


def dark(w, h, s, gx=.17, gy=.5, sx=.26, sy=.75):
    """Near black with the logo's brown glow and fine diagonal lines."""
    v, u = np.mgrid[0:h, 0:w]; a = w / h; X, Y = (u + .5) / w, (v + .5) / h; g = np.exp(-((X - gx) / sx) ** 2 - ((Y - gy) / sy) ** 2)[..., None]; line = np.clip(np.cos((X * a * .5 + Y) * 2 * math.pi * 13) * 4 - 3, 0, 1)[..., None]
    return np.array([11, 11, 13]) * (1 - g) + np.array([48, 27, 10]) * g + line * (g * .85 + .12) * np.array([30, 17, 7]) + (np.random.default_rng(s).random((h, w, 1)) - .5) * 1.6


def light(w, h, s):
    v, u = np.mgrid[0:h, 0:w]; X, Y = (u + .5) / w * w / h, (v + .5) / h; line = np.clip(np.cos((X * .5 + Y) * 2 * math.pi * 13) * 4 - 3, 0, 1)[..., None]
    return lerp([(0, (238, 235, 231)), (.75, (234, 230, 225)), (1, (222, 212, 201))], Y) - line * np.array([7, 9, 11])


EMBER = lambda w, h, s: scene(w, h, [(0, (11, 11, 13)), (.5, (20, 14, 11)), (.78, (74, 38, 18)), (1, (206, 108, 50))], [(.86, .05, 5, (50, 27, 16), .35), (.92, .06, 7, (27, 17, 13), .15), (.98, .04, 9, (12, 11, 12), 0)], (.70, .88, .34, .11, (110, 58, 22), .9), None, 60, s)
VALLEY = lambda w, h, s: scene(w, h, [(0, (96, 146, 180)), (.6, (190, 212, 214)), (1, (222, 226, 208))], [(.52, .10, 4, (124, 154, 168), .3), (.66, .08, 6, (86, 124, 112), .3), (.80, .06, 7, (58, 96, 66), .2), (.94, .04, 8, (34, 62, 42), 0)], (.7, .5, .3, .2, (40, 34, 16), .8), None, 0, s)
TALL = lambda w, h, s: dark(w, h, s, .5, .32, .75, .34)

def aged(c, seed):
    """Years of sun and rain: paler, warmer, dirt runs from the top edge, a few scuffs, one sheet of the vinyl fresher than the rest."""
    h, w = c.shape[:2]; r = np.random.default_rng(seed); g = c.mean(-1, keepdims=True); c = (c * .72 + g * .28) * .84 + np.array([34, 32, 27]); v = np.linspace(0, 1, h)[:, None]; run = np.zeros(w)
    for x, a, b in zip(r.integers(0, w, 70), r.random(70), r.uniform(1.5, 7, 70)): run += a * np.exp(-((np.arange(w) - x) / b) ** 2)
    c = c * (1 - .20 * np.clip(run, 0, 1.3)[None, :, None] * np.clip(1.15 - v, 0, 1)[..., None]); c = c * (1 - .16 * np.clip(noise(1024, 6, 6, seed)[:h, :w] + .1, 0, 1)[..., None]); q = np.clip((noise(1024, 26, 26, seed + 1)[:h, :w] + noise(1024, 90, 90, seed + 2)[:h, :w] * .8 - 1.05) * 6, 0, 1)[..., None]
    x = int(w * .62); c[:, x:x + w // 6] *= 1.05; return c * (1 - q * .5) + np.array([188, 184, 174]) * q * .5


def pictures():
    R = [(0, 341), (341, 682), (682, 1024)]; a = np.zeros((1024, 1024, 3)); b = a.copy(); t = a.copy()
    for (y0, y1), f, s in zip(R, (dark, light, EMBER), (3, 4, 6)): a[y0:y1] = f(1024, y1 - y0, s); b[y0:y1] = aged(a[y0:y1], s + 20)
    for j, row in enumerate(((TALL, light, EMBER), (VALLEY, TALL, light))):
        for i, f in enumerate(row): p = f(R[i][1] - R[i][0], 512, 11 + i + 3 * j); t[j * 512:j * 512 + 512, R[i][0]:R[i][1]] = aged(p, 40 + i) if j and i else p
    png("kit_aether_wide.png", a); png("kit_aether_wide_worn.png", b); png("kit_aether_tall.png", t)


def picture(src, name):
    """The user's own picture, at most 1024 px wide or high, and its transparency as a second picture."""
    i = bpy.data.images.load(str(src)); i.colorspace_settings.name = "Non-Color"; i.alpha_mode = "CHANNEL_PACKED"; w, h = i.size; f = min(1, 1024 / max(w, h))
    if f < 1: i.scale(max(1, int(w * f)), max(1, int(h * f)))
    w, h = i.size; a = np.array(i.pixels[:], dtype=np.float32).reshape(h, w, 4)[::-1] * 255; png(f"kit_aether_{name}.png", a[..., :3]); png(f"kit_aether_{name}_cut.png", a[..., 3]); return w, h

def mat(name, color, tint=(1, 1, 1), rough=.62, offset=None, glow=0, normal_="kit_plastic_normal", cut=None):
    lit = f'''
	F_SELF_ILLUM 1
	TextureSelfIllumMask "[1.000000 1.000000 1.000000 0.000000]"
	g_flSelfIllumAlbedoFactor "1.000"
	g_flSelfIllumBrightness "0.000"
	g_flSelfIllumScale "{glow:.3f}"
	g_vSelfIllumTint "[1.000000 1.000000 1.000000 0.000000]"''' if glow else ""
    off = f'\n\tg_vTexCoordOffset "[{offset[0]:.5f} {offset[1]:.5f}]"' if offset else ""; c = f'\n\tF_ALPHA_TEST 1\n\tTextureTranslucency "{P}{cut}.png"\n\tg_flAlphaTestReference "0.500"' if cut else ""
    keep(TEX / f"kit_aether_{name}.vmat", f'''// Generated by tools/kit_brand.py

Layer0
{{
	shader "shaders/complex.shader"
{lit}{c}
	TextureColor "{P}{color}.png"
	TextureNormal "{P}{normal_}.png"
	TextureRoughness "[{rough:.4f} {rough:.4f} {rough:.4f} 0.000000]"
	g_flMetalness "0.000"
	g_vColorTint "[{tint[0]:.4f} {tint[1]:.4f} {tint[2]:.4f} 0.000000]"{off}
}}
'''.replace("\n", os.linesep).encode("utf-8")); M["ae_" + name] = f"{P}kit_aether_{name}.vmat"


pictures()
for i, n in enumerate(("dark", "light", "ember")):
    mat(f"wide_{n}", "kit_aether_wide", offset=(0, i / 3) if i else None); mat(f"wide_{n}_worn", "kit_aether_wide_worn", offset=(0, i / 3) if i else None, rough=.8)
    mat(f"tall_{n}", "kit_aether_tall", offset=(i / 3, 0) if i else None, rough=.5)
mat("tall_valley", "kit_aether_tall", offset=(0, .5), rough=.55); mat("tall_dark_worn", "kit_aether_tall", offset=(1 / 3, .5), rough=.8); mat("tall_light_worn", "kit_aether_tall", offset=(2 / 3, .5), rough=.8)
mat("wide_lit", "kit_aether_wide", offset=(0, 1 / 3), glow=.55, rough=.3); mat("tall_lit", "kit_aether_tall", offset=(1 / 3, 0), glow=.55, rough=.3)
rgb = lambda s, k=1.0: tuple(min(1, int(s[i:i + 2], 16) / 236 * k) for i in (1, 3, 5))   # 236: brightness of the shared plastic picture
for n, c in (("white", logo_shape.WHITE), ("shade", logo_shape.SHADE), ("orange", logo_shape.ORANGE), ("void", logo_shape.NIGHT), ("ink", "#141417"), ("slate", logo_shape.SLATE), ("paper", "#E6E2DD")): mat(n, "kit_plastic_color", rgb(c), .6)
mat("orange_glow", "kit_plastic_color", rgb(logo_shape.ORANGE), .6, glow=.75); mat("galv", "kit_metal_color", (.60, .62, .63), .55, normal_="kit_metal_normal"); mat("rust", "kit_metal_color", (.40, .27, .20), .85, normal_="kit_metal_normal")
if HAS: LOGO_SIZE = picture(LOGO, "logo"); mat("logo", "kit_aether_logo", cut="kit_aether_logo_cut")
M.update(stone=P + "kit_street_sandstone.vmat", concrete=P + "kit_street_concrete.vmat", slate=P + "kit_street_concrete_dark.vmat", bronze=P + "kit_light_bronze.vmat", bulb=P + "kit_light_lit_cool.vmat")
def inks(light, glow=False): return {"white": "ae_ink" if light else "ae_white", "shade": "ae_slate" if light else "ae_shade", "orange": "ae_orange_glow" if glow else "ae_orange", "void": "ae_paper" if light else "ae_void", **({"logo": "ae_logo"} if HAS else {})}

# ---------------------------------------------------------------- helpers
def rbox(k, size, at, turn, m, b=.012):
    """Block with one narrow chamfer: 44 triangles instead of kit_core's 108."""
    if k.d or not b: return k.box(size, at, turn, m, 0)
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=size, verts=bm.verts); bmesh.ops.bevel(bm, geom=bm.edges[:], offset=min(b, min(size) * .4), segments=1, profile=.5, affect="EDGES"); k._add(bm, m, at, turn)


def bar(k, a, b, s, m):
    """Square steel or timber from a to b."""
    a, b = Vector(a), Vector(b); d = b - a; bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=(s[0], s[1], d.length), verts=bm.verts); q = d.to_track_quat("Z", "Y").to_euler(); k._add(bm, m, (a + b) / 2, [math.degrees(c) for c in q], lambda c, n: (c.z, c.x if abs(n.y) > .5 else c.y))


def flat(k, pts, y, m, uv=None):
    """Plane shape in x and z, seen from -y."""
    bm = bmesh.new(); bm.faces.new([bm.verts.new((x, y, z)) for x, z in pts]); k._add(bm, m, uv=uv, tile=None if uv else .5)


def art(k, w, h, at, m="face", wide=True):
    """Picture on a field of w x h, middle at `at`: cut from one strip (3:1, lower part) or one cell (2:3), never stretched."""
    U_, V_ = (1, 1 / 3) if wide else (1 / 3, .5); full = 3.0 if wide else 341 / 512; a = w / h; fu, fv = min(1, a / full) * .985, min(1, full / a) * .985; x, y, z = at; v0 = (1 - fv) * (.97 if wide else .5)
    uv = lambda c, n: (((c.x - x) / w * fu + .5) * U_, -((z + h / 2 - c.z) / h * fv + v0) * V_); flat(k, [(x - w / 2, z - h / 2), (x + w / 2, z - h / 2), (x + w / 2, z + h / 2), (x - w / 2, z + h / 2)], y, m, uv)


def turned(k, f, x=0, deg=180):
    """Runs f on a scratch kit and turns the result about the upright axis at x: the other side of a two-sided piece."""
    t = Kit(k.name + "t", k.d); f(t); R = Matrix.Rotation(math.radians(deg), 3, "Z"); o = Vector((x * U, 0, 0))
    for m, l in t.tris.items(): k.tris.setdefault(m, []).extend([[(tuple(round(c, 3) for c in R @ (Vector(p) - o) + o), tuple(R @ Vector(n)), q) for p, n, q in tri] for tri in l])


def mark(k, x, y, z, R, thick=.02, fine=None):
    """The emblem, R = radius of its circle (the orbit reaches 1.2 R to the sides), standing `thick` proud of the plane y. Seen from the side it is solid."""
    if HAS:
        a = LOGO_SIZE[0] / LOGO_SIZE[1]; w, h = (2.3 * R, 2.3 * R / a) if a > 1.12 else (2.05 * R * a, 2.05 * R); flat(k, [(x - w / 2, z - h / 2), (x + w / 2, z - h / 2), (x + w / 2, z + h / 2), (x - w / 2, z + h / 2)], y - thick, "logo", lambda c, n: ((c.x - x) / w + .5, (c.z - z) / h - .5)); return
    for m, up, pts in logo_shape.emblem(fine or (1.0, .55, .3)[k.d], R > .6 and k.d < 2):
        if len(pts) < 3: continue
        d = thick * up; bm = bmesh.new(); n = len(pts); f = [bm.verts.new((x + p[0] * R, y - d, z + p[1] * R)) for p in pts]; bm.faces.new(f if sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pts, pts[1:] + pts[:1])) > 0 else f[::-1]); bm.faces.ensure_lookup_table(); ring = list(bm.faces[0].verts)
        if thick >= .015 and k.d < 2:   # flanks back to the board
            g = [bm.verts.new((v.co.x, y, v.co.z)) for v in ring]
            for i in range(n): bm.faces.new((ring[i], g[i], g[(i + 1) % n], ring[(i + 1) % n]))
        k._add(bm, m, sharp=30)


BOLD, PLAIN = "Poppins-BoldItalic.ttf", "Poppins-SemiBold.ttf"; FONTS = Path(r"C:\Program Files (x86)\Steam\steamapps\common\sbox\core\fonts"); CUT = {}


def glyphs(s, font, res):
    """Triangles and rim of a line of text, capital height 1 (Poppins capitals are .4125 of Blender's text size), from x 0; cached. Returns points, triangles, rim edges, width."""
    if (s, font, res) not in CUT:
        c = bpy.data.curves.new("t", "FONT"); c.body = s; c.font = bpy.data.fonts.load(str(FONTS / font), check_existing=True); c.space_character = 1.06 if font == BOLD else 1.02; c.resolution_u = res; o = bpy.data.objects.new("t", c); bpy.context.collection.objects.link(o); bpy.context.view_layer.update()
        me = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); bm = bmesh.new(); bm.from_mesh(me); bpy.data.objects.remove(o); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.verts.index_update(); x0 = min(v.co.x for v in bm.verts); cap = .4125; P_ = [((v.co.x - x0) / cap, v.co.y / cap) for v in bm.verts]; T = []
        for f in bm.faces: t = [v.index for v in f.verts]; T.append(t if f.normal.z > 0 else t[::-1])
        e = {(t[i], t[(i + 1) % 3]) for t in T for i in range(3)}; CUT[s, font, res] = P_, T, [(a, b) for a, b in e if (b, a) not in e], max(p[0] for p in P_); bm.free()
    return CUT[s, font, res]


def word(k, s, width, x, y, z, m, font=BOLD, thick=0.0, cap=9.0, mid=False, up=False, keep=3):
    """A line of text fitted to `width` (its capitals at most `cap` high), from x (or centred on x), foot on z, standing thick proud of the plane y. up: reads upwards. keep: detail levels that show it. Returns the height of a capital."""
    P_, T, rim, w = glyphs(s, font, (3 if font == BOLD and thick >= .015 else 1 if font == PLAIN and width < 1.4 else 2, 1, 1)[k.d]); f = min(width / w, cap); lift = thick or min(.02, max(.004, width * .006))   # never in the plane of the board: that flickers
    if k.d >= keep: return f
    x0 = -w * f / 2 if mid else 0; at = (lambda p: (x - p[1] * f, z + x0 + p[0] * f)) if up else (lambda p: (x + x0 + p[0] * f, z + p[1] * f)); bm = bmesh.new(); vs = [bm.verts.new((at(p)[0], y - lift, at(p)[1])) for p in P_]
    for t in T:
        try: bm.faces.new([vs[i] for i in t])
        except ValueError: pass
    if thick >= .015 and k.d == 0:
        g = [bm.verts.new((v.co.x, y, v.co.z)) for v in vs]
        for a, b in rim: bm.faces.new((vs[b], vs[a], g[a], g[b]))
    k._add(bm, m, sharp=30); return f


def lockup(k, x, y, top, width, thick=0.0, mid=False):
    """AETHER over NETWORKS, both as wide as `width`; returns the foot of the second line."""
    a = word(k, "AETHER", width, x, y, 0, "white", keep=0); b = word(k, "NETWORKS", width, x, y, 0, "orange", keep=0); word(k, "AETHER", width, x, y, top - a, "white", BOLD, thick, mid=mid); z = top - a - a * .32 - b; word(k, "NETWORKS", width, x, y, z, "orange", BOLD, thick, mid=mid); return z


SITE = "playonaether.com"


def stack(k, x, y, z, q, H, thick=0.0, mid=False, keep=3):
    """Name in two lines and the address, all q wide or as wide as the height H allows, middle at z; x is the left edge (or the middle). Returns the width used."""
    q = min(q, H / .53); a = lockup(k, x, y, z + q * .262, q, thick, mid); word(k, SITE, q, x, y, a - q * .14, "white", PLAIN, mid=mid, keep=keep); return q

# ---------------------------------------------------------------- boards. Origin: middle of the board, its back on y 0; the printed face is at y -0.075 (letters go to y -0.10)
def board(w, h, kind):
    """left: emblem at the left, name in two lines and the address beside it. url: the address large, small emblem and name above. line: 'Welcome to Ironvale County', the name in one line, the address; emblem left."""
    def f(k):
        k.box((w, .05, h), (0, -.025, 0), (0, 0, 0), "trim", 0); art(k, w - .06, h - .06, (0, -.075, 0)); t = .055; y = -.075; d = .012 * h; L, R = -w / 2, w / 2
        for s in (-1, 1): rbox(k, (w + .06, .10, t), (0, -.045, s * (h / 2)), (0, 0, 0), "trim", .008); rbox(k, (t, .10, h + .06), (s * (w / 2), -.045, 0), (0, 0, 0), "trim", .008)
        if k.d == 0:   # the vinyl is hung in sheets: a thin shadow at each joint
            for i in range(1, int(w // 3)): k.box((.006, .003, h - .08), (L + i * 3, -.0755, 0), (0, 0, 0), "void", 0)
        if kind == "left":
            wide = w / h > 2.5; r = h * (.37 if wide else .27); x0 = L + r * 2.55 + h * .10; q = R - h * .12 - x0; u = min(q, h * .82 / .53); mark(k, L + r * 1.17 + h * .07 + (q - u) * .3, y, 0, r, d); stack(k, x0 + (q - u) * .5, y, 0, q, h * .82, d)
        if kind == "url":
            r = h * .17; mark(k, L + h * .07 + r * 1.17, y, h * .265, r, d); x0 = L + h * .14 + r * 2.4; u, n = glyphs("AETHER", BOLD, 1)[3], glyphs("NETWORKS", BOLD, 1)[3]; c = min(h * .15, (R - h * .10 - x0) / (u + n + .55)); p = u * c; word(k, "AETHER", 99, x0, y, h * .19, "white", BOLD, d * .6, c); word(k, "NETWORKS", 99, x0 + p + c * .55, y, h * .19, "orange", BOLD, d * .6, c)
            word(k, SITE, w * .90, 0, y, -h * .20 if w / h > 2.5 else -h * .17, "white", PLAIN, d, h * .26, True); k.box((w * .90, .008, h * .018), (0, y - .005, -h * .36), (0, 0, 0), "orange", 0)
        if kind == "line":
            r = h * .30; mark(k, L + h * .08 + r * 1.17, y, 0, r, d); x0 = L + h * .16 + r * 2.42; q = R - h * .12 - x0; word(k, "Welcome to Ironvale County", q, x0, y, h * .22, "white", PLAIN, 0, h * .13); u, n = glyphs("AETHER", BOLD, 1)[3], glyphs("NETWORKS", BOLD, 1)[3]; c = q / (u + n + .55); word(k, "AETHER", u * c, x0, y, -h * .06, "white", BOLD, d); word(k, "NETWORKS", n * c, x0 + (u + .55) * c, y, -h * .06, "orange", BOLD, d); word(k, SITE, q * .8, x0, y, -h * .30, "white", PLAIN, 0, h * .12)
        k.solid((w, .09, h), (0, -.045, 0))
    return f

FACE = {**{n: {"face": f"ae_wide_{n}", "trim": "ae_galv", **inks("light" in n)} for n in ("dark", "light", "ember", "dark_worn", "light_worn", "ember_worn")}, "dark_city": {"face": "ae_wide_dark", "trim": "ae_galv", **inks(False, True)}, "ember_city": {"face": "ae_wide_ember", "trim": "ae_galv", **inks(False, True)}}

# ---------------------------------------------------------------- what carries the boards
def ladder(k, x, y, z0, z1, m="frame"):
    for s in (-1, 1): bar(k, (x + s * .21, y, z0), (x + s * .21, y, z1), (.02, .05), m)
    if k.d < 2:
        n = int((z1 - z0) / (.30 if k.d == 0 else .60))
        for i in range(n): k.tube([(x - .21, y, z0 + .15 + i * (z1 - z0 - .3) / max(1, n - 1)), (x + .21, y, z0 + .15 + i * (z1 - z0 - .3) / max(1, n - 1))], .014, m, sides=(5, 4, 3)[k.d], caps=False)
    for z in (z0 + .3, (z0 + z1) / 2, z1 - .3): k.box((.42, .24, .02), (x, y - .12, z), (0, 0, 0), m, 0)


def catwalk(k, w, z, y0, y1, m="frame", n=5):
    """Grating on brackets in front of the board."""
    s = -1 if y1 < y0 else 1; d = abs(y1 - y0); c = (9, 4, 2)[k.d]
    for i in range(n): x = -w / 2 + .3 + i * (w - .6) / (n - 1); bar(k, (x, y0, z - .05), (x, y1, z - .05), (.05, .08), m); bar(k, (x, y0, z - .55), (x, y0 + s * d * .8, z - .08), (.04, .04), m)
    for i in range(c): k.box((w, d / c * (.45 if k.d < 2 else .9), .03), (0, y0 + s * (i + .5) * d / c, z), (0, 0, 0), m, 0)
    if k.d < 2: k.box((w, .02, .10), (0, y1, z + .05), (0, 0, 0), m, 0)


def flood(k, x, y0, y1, z, m="frame"):
    """Bracket arm from the catwalk to the front with a lamp head that looks back up at the board."""
    k.tube([(x, y0, z), (x, y1 + .1, z - .02), (x, y1, z + .10)], .024, m, sides=(6, 4, 3)[k.d]); k.box((.42, .20, .16), (x, y1, z + .20), (38, 0, 0), m, 0); k.box((.36, .11, .012), (x, y1 + .05, z + .275), (38, 0, 0), "lamp", 0)


def rack(k, w, h, zb, y, n, m="frame"):
    """Back frame of a board: uprights and rails; the board's back lies on y."""
    c = (4, 4, 2)[k.d]
    for i in range(n): k.box((.07, .09, h - .1), (-w / 2 + .25 + i * (w - .5) / (n - 1), y + .045, zb + h / 2), (0, 0, 0), m, 0)
    for i in range(c): k.box((w - .1, .14, .14), (0, y + .16, zb + .3 + i * (h - .6) / (c - 1)), (0, 0, 0), m, 0)


def beam(k, x, y, z0, z1, d=.34, w=.26, m="post"):
    """Upright of rolled steel."""
    k.box((.018, d - .03, z1 - z0), (x, y, (z0 + z1) / 2), (0, 0, 0), m, 0); [k.box((w, .022, z1 - z0), (x, y + s * (d / 2 - .011), (z0 + z1) / 2), (0, 0, 0), m, 0) for s in (-1, 1)]


def footing(k, x, y, a=1.1, up=.18, down=.9):
    rbox(k, (a, a, up + down), (x, y, (up - down) / 2), (0, 0, 0), "base", .03); k.box((a * .52, a * .52, .03), (x, y, up + .015), (0, 0, 0), "post", 0)
    if k.d == 0: [k.lathe([(.022, 0), (.022, .05), (0, .055)], (x + i * a * .2, y + j * a * .2, up + .03), "frame", 6) for i in (-1, 1) for j in (-1, 1)]


def twin(lit):
    """Two rolled posts at x -/+3.4: carries a 12 x 4 board with its middle at z 6.0 (4.0 to 8.0), back on y -0.20. 8.1 high. Catwalk in front below the board, ladder behind the right post."""
    def f(k):
        for x in (-3.4, 3.4): footing(k, x, .20); beam(k, x, .20, .1, 7.95)
        rack(k, 12, 4, 4.0, -.20, (9, 7, 4)[k.d])
        for s in (-1, 1): bar(k, (s * 3.4, .38, 3.6), (s * .1, .38, 7.7), (.07, .05), "frame"); bar(k, (s * 3.4, .10, 3.0), (s * 5.7, -.02, 4.35), (.08, .08), "frame")
        catwalk(k, 11.6, 3.72, -.06, -.98, n=(6, 5, 4)[k.d]); ladder(k, 3.4, .61, 2.6, 7.9)
        if lit: [flood(k, x, -.9, -1.9, 3.70) for x in (-4.4, -1.5, 1.5, 4.4)]
        for x in (-3.4, 3.4): k.solid((1.1, 1.1, .36), (x, .20, 0)); k.solid((.30, .36, 7.9), (x, .20, 4.0))
        k.solid((11.6, .95, .10), (0, -.52, 3.70))
    return f


def mono(lit):
    """One round steel column: carries a 12 x 4 board with its middle at z 7.2 (5.2 to 9.2), back on y -0.55. 9.3 high. Catwalk below the board, ladder on the column."""
    def f(k):
        n = (20, 12, 7)[k.d]; g = (10, 6, 0)[k.d]; rbox(k, (2.0, 2.0, 1.1), (0, .1, -.35), (0, 0, 0), "base", .04); k.lathe([(.72, .20), (.72, .25), (.44, .26), (.44, 6.9), (.40, 6.95), (0, 6.97)], (0, .1, 0), "post", n)
        for i in range(g): a = 2 * math.pi * i / g; k.box((.24, .02, .30), (.55 * math.cos(a), .1 + .55 * math.sin(a), .40), (0, 0, math.degrees(a)), "post", 0)
        k.tube([(-5.6, .1, 6.35), (5.6, .1, 6.35)], .24, "post", sides=(12, 8, 5)[k.d]); rack(k, 12, 4, 5.2, -.55, (9, 7, 4)[k.d])
        for i in range(5): x = -5.0 + i * 2.5; k.box((.12, .62, .22), (x, -.17, 6.35), (0, 0, 0), "post", 0); bar(k, (x, .10, 6.4), (x, -.38, 8.6), (.07, .07), "frame"); bar(k, (x, .10, 6.3), (x, -.38, 5.4), (.07, .07), "frame")
        catwalk(k, 11.6, 4.92, -.45, -1.35, n=5); ladder(k, 0, .78, 2.8, 6.6)
        if lit: [flood(k, x, -1.25, -2.25, 4.90) for x in (-4.4, -1.5, 1.5, 4.4)]
        k.solid((2.0, 2.0, 1.1), (0, .1, -.35)); k.solid((.80, .80, 6.8), (0, .1, 3.5)); k.solid((11.4, .5, .5), (0, .1, 6.35)); k.solid((11.6, .92, .10), (0, -.90, 4.90))
    return f


def timber_posts(k):
    """Four old timber posts with raking struts: carries a 6 x 3 board with its middle at z 3.3 (1.8 to 4.8), back on y -0.10. 5.1 high, plank back, struts reach y +1.7; 0.9 in the ground."""
    for i, x in enumerate((-2.5, -.85, .85, 2.5)):
        rbox(k, (.20, .20, 5.9 + .06 * (i % 2)), (x, .02, 2.05), (0, (.4, -.3, .2, -.4)[i], 0), "post", .02)
        if i in (0, 3) or k.d < 2: bar(k, (x, 1.7, -.6), (x, .10, 3.7), (.14, .14), "post")
    n = (11, 6, 1)[k.d]; m = (14, 7, 0)[k.d]
    for i in range(n): k.box((5.96, .015, 2.92 / n - .012), ((.03, -.02, .01)[i % 3] if n > 1 else 0, -.09 + (.004 if i % 2 else 0), 1.86 + (i + .5) * 2.92 / n), (0, 0, 0), "plank", 0)
    for z in (2.1, 4.5): k.box((5.7, .10, .16), (0, .17, z), (0, 0, 0), "post", 0)
    for i in range(m): k.box((.09, .02, 1.25), (-2.75 + i * 5.5 / (m - 1), -.105, 1.10), (0, 0, 0), "plank", 0)   # skirt below the board
    if k.d < 2: k.box((5.7, .03, .09), (0, -.085, .62), (0, 0, 0), "plank", 0)
    for x in (-2.5, -.85, .85, 2.5): k.solid((.24, .24, 5.0), (x, .02, 2.5))
    k.solid((5.7, .10, 1.3), (0, -.08, 1.1))


def steel_posts(k):
    """Two square steel posts: carries a 6 x 3 board with its middle at z 4.3 (2.8 to 5.8), back on y -0.20. 5.9 high, ladder behind the left post."""
    for x in (-1.9, 1.9): footing(k, x, .10, .8, .12, .7); rbox(k, (.20, .20, 5.75), (x, .10, 2.95), (0, 0, 0), "post", .015)
    rack(k, 6, 3, 2.8, -.20, (6, 5, 3)[k.d]); bar(k, (-1.9, .23, 3.0), (1.9, .23, 5.5), (.06, .04), "frame"); bar(k, (1.9, .27, 3.0), (-1.9, .27, 5.5), (.06, .04), "frame"); ladder(k, -1.9, .46, 2.4, 5.7)
    for x in (-1.9, 1.9): k.solid((.8, .8, .24), (x, .10, 0)); k.solid((.24, .24, 5.7), (x, .10, 2.9))


def roof_frame(k):
    """Stands on a flat roof: carries a 9 x 3 board with its middle at z 2.7 (1.2 to 4.2), back on y -0.20. Five steel trestles on sleepers with concrete ballast, 9.0 x 2.9 on plan (y -0.4 to 2.5), catwalk behind."""
    for i in range(5):
        x = -4.0 + i * 2.0; k.box((.12, 2.75, .12), (x, 1.05, .20), (0, 0, 0), "post", 0); k.box((.12, .12, 3.9), (x, .09, 2.2), (0, 0, 0), "post", 0); bar(k, (x, 2.3, .24), (x, .15, 3.9), (.09, .09), "post"); bar(k, (x, 1.25, .24), (x, .15, 2.0), (.06, .06), "frame"); bar(k, (x, .1, 2.05), (x, 1.22, 2.05), (.06, .06), "frame")
        for y in (-.1, 2.2): rbox(k, (.34, .26, .14), (x, y, .07), (0, 0, 0), "plank", .01)
        rbox(k, (.62, .62, .34), (x, 1.75, .43), (0, 0, 0), "base", .03)
    rack(k, 9, 3, 1.2, -.20, (7, 5, 3)[k.d]); c = (4, 2, 1)[k.d]
    for a, b in ((-4, -2), (2, 4)): bar(k, (a, .18, .3), (b, .18, 3.9), (.05, .05), "frame"); bar(k, (b, .22, .3), (a, .22, 3.9), (.05, .05), "frame")
    for i in range(c): k.box((8.6, .55 / c * .7, .03), (0, .35 + (i + .5) * .55 / c, 2.10), (0, 0, 0), "frame", 0)
    ladder(k, -3.0, 1.10, .3, 3.2); [flood(k, x, -.10, -1.1, 1.02) for x in (-3.0, 0, 3.0)]; k.solid((8.4, 2.6, .5), (0, 1.0, .3)); k.solid((8.4, .3, 3.9), (0, .09, 2.1))


POSTS = {n: {"post": p, "frame": f, "base": b, "lamp": "bulb", "plank": w} for n, p, f, b, w in (("grey", "ae_galv", "metal_grey", "concrete", "wood_grey"), ("dark", "metal_black", "ae_galv", "concrete", "wood_dark"), ("green", "metal_green", "metal_grey", "slate", "wood_grey"), ("rust", "ae_rust", "metal_grey", "concrete", "wood_grey"))}


# ---------------------------------------------------------------- welcome signs
def welcome(k, x, y, z, q):
    """Four lines beside the emblem, their middle at z: welcome, the county, the name, the address."""
    a = word(k, "Welcome to", q, x, y, 0, "white", PLAIN, cap=q * .062, keep=0); b = word(k, "Ironvale County", q, x, y, 0, "white", PLAIN, keep=0); u, n = glyphs("AETHER", BOLD, 1)[3], glyphs("NETWORKS", BOLD, 1)[3]; c = q * .86 / (u + n + .55); s = q * .044; g = q * .055; top = z + (a + b + c + s + g * 3.4) / 2
    word(k, "Welcome to", q, x, y, top - a, "white", PLAIN, .006, a); zb = top - a - g - b; word(k, "Ironvale County", q, x, y, zb, "white", PLAIN, .012); zc = zb - g * 1.4 - c; word(k, "AETHER", 9, x, y, zc, "white", BOLD, .008, c); word(k, "NETWORKS", 9, x + (u + .55) * c, y, zc, "orange", BOLD, .008, c); word(k, SITE, q, x, y, zc - g - s, "white", PLAIN, .006, s, keep=2)
def stones(k, w, d, z1, x=0, y=0, seed=3):
    """Field stone face of a pier or wall on a solid core that goes 0.5 into the ground."""
    r = random.Random(seed); k.box((w - .06, d - .06, z1 + .5), (x, y, (z1 - .5) / 2), (0, 0, 0), "joint", 0); rows = max(2, round(z1 / (.33, .42, .6)[k.d])); h = z1 / rows
    for j in range(rows):
        a = -w / 2
        while a < w / 2 - .02:
            l = min(r.uniform(.34, .74) * (1, 1.4, 2.6)[k.d], w / 2 - a); l = l if w / 2 - a - l > .2 else w / 2 - a; q = r.uniform(-.012, .012); rbox(k, (l - .018, d + q * 2, h - .018), (x + a + l / 2, y, (j + .5) * h), (0, 0, 0), "stone" if r.random() < .62 else "stone_b", .025 if w < 1 else 0); a += l


def welcome_stone(k):
    """Field-stone wall between two piers, 5.3 x 0.7 x 2.0, with a dark board 3.7 x 1.25: middle at z 1.12, face at y -0.30 (letters y -0.315). 0.5 in the ground."""
    for s in (-1, 1): stones(k, .66, .60, 1.78, s * 2.27, 0, 4 + s); rbox(k, (.80, .74, .12), (s * 2.27, 0, 1.84), (0, 0, 0), "cap", .02); rbox(k, (.56, .50, .10), (s * 2.27, 0, 1.94), (0, 0, 0), "cap", .02)
    stones(k, 3.90, .42, 1.80, 0, .02, 9); rbox(k, (3.86, .56, .10), (0, .02, 1.85), (0, 0, 0), "cap", .02); k.box((3.76, .08, 1.27), (0, -.26, 1.12), (0, 0, 0), "board", 0)
    for z in (.50, 1.74): rbox(k, (3.84, .12, .07), (0, -.27, z), (0, 0, 0), "wood", .008)
    for s in (-1, 1): rbox(k, (.07, .12, 1.18), (s * 1.885, -.27, 1.12), (0, 0, 0), "wood", .008)
    mark(k, -1.30, -.30, 1.12, .40, .02); welcome(k, -.72, -.30, 1.12, 2.44); k.solid((5.2, .62, 2.4), (0, 0, .70))


def welcome_timber(k):
    """Two peeled posts, a cross beam and a hung plank board, 4.3 x 0.9 x 3.1: board 3.2 x 1.45, middle at z 1.85, face at y -0.064 (letters y -0.08). Stones at the feet, 0.8 in the ground."""
    n = (12, 8, 5)[k.d]; g = (8, 5, 3)[k.d]; c = (6, 4, 2)[k.d]
    for s in (-1, 1):
        k.lathe([(.15, -.8), (.145, .5), (.13, 1.8), (.125, 3.05), (.10, 3.12), (0, 3.13)], (s * 1.85, 0, 0), "log", n); r = random.Random(5 + s)
        for i in range(g): a = 2 * math.pi * i / g; rbox(k, (r.uniform(.2, .32), r.uniform(.2, .3), r.uniform(.2, .34)), (s * 1.85 + .27 * math.cos(a), .27 * math.sin(a), .05), (0, 0, r.uniform(0, 90)), "stone", .05)
    k.tube([(-2.15, 0, 2.86), (0, 0, 2.90), (2.15, 0, 2.86)], .11, "log", sides=n)
    for i in range(c): rbox(k, (3.2 + (.03, -.02, .02)[i % 3], .06, 1.45 / c - .010), (0, -.03 - .004 * (i % 2), 1.125 + (i + .5) * 1.45 / c), (0, 0, 0), "board", .008)
    for s in (-1, 1):
        rbox(k, (.12, .06, 1.5), (s * 1.25, .03, 1.85), (0, 0, 0), "wood", .01)
        if k.d < 2: k.tube([(s * 1.25, .0, 2.56), (s * 1.25, 0, 2.80)], .016, "iron", sides=5)
    mark(k, -1.12, -.064, 1.85, .34, .018); welcome(k, -.62, -.064, 1.85, 2.08); k.solid((.34, .34, 3.1), (-1.85, 0, 1.5)); k.solid((.34, .34, 3.1), (1.85, 0, 1.5)); k.solid((3.2, .10, 1.45), (0, -.02, 1.85))


def welcome_steel(k):
    """City gateway: a tall steel fin beside a printed panel 4.6 x 1.5 on a concrete plinth 6.2 x 0.8, 3.9 high. Panel middle at x 0.45, z 1.25, face at y -0.14 (letters y -0.155)."""
    rbox(k, (6.2, .80, .85), (0, 0, -.10), (0, 0, 0), "base", .03); k.box((4.6, .22, 1.5), (.45, 0, 1.25), (0, 0, 0), "back", 0); art(k, 4.6, 1.5, (.45, -.14, 1.25)); [k.box((4.68, .30, .04), (.45, 0, z), (0, 0, 0), "trim", 0) for z in (.49, 2.01)]; [k.box((.04, .30, 1.50), (.45 + s * 2.31, 0, 1.25), (0, 0, 0), "trim", 0) for s in (-1, 1)]
    k.prism([(-2.95, .2), (-2.25, .2), (-2.25, 3.9), (-2.95, 3.45)], .16, (0, 0, 0), (0, 0, 0), "post", .01); k.box((.10, .20, 3.3), (-2.08, 0, 1.95), (0, 0, 0), "accent", 0); mark(k, -1.16, -.14, 1.25, .48, .02); welcome(k, -.46, -.14, 1.25, 3.05); k.solid((6.2, .8, .85), (0, 0, -.10)); k.solid((4.6, .30, 1.6), (.45, 0, 1.25)); k.solid((.95, .2, 3.6), (-2.5, 0, 2.0))


# ---------------------------------------------------------------- town pieces
def poster(k, x, y, z, w, h):
    """Upright sheet of w x h round (x, z): emblem, name in two lines, address. Flat, 2 mm proud."""
    r = min(w * .355, h * .235); q = w * .80; g = h * .06; H = r * 2.1 + g + q * .53; top = z + H / 2 + h * .02; mark(k, x, y, top - r * 1.05, r, .013); stack(k, x, y, top - r * 2.1 - g - q * .265, q, 9, 0, True, 2)


def strip(k, y, z, w, h):
    """Lying sheet of w x h with its middle at x 0, z: emblem left, name and address right."""
    r = h * .36; mark(k, -w / 2 + r * 1.2 + h * .07, y, z, r, .013); x0 = -w / 2 + r * 2.4 + h * .22; q = w / 2 - h * .14 - x0; stack(k, x0 + max(0, q - h * .80 / .53) / 2, y, z, q, h * .80, keep=2)


def frame_front(k, w, h, z, y, depth, b=.045, m="frame"):
    for s in (-1, 1): rbox(k, (w + 2 * b, depth, b), (0, y, z + s * (h + b) / 2), (0, 0, 0), m, .006); rbox(k, (b, depth, h), (s * (w + b) / 2, y, z), (0, 0, 0), m, .006)


def poster_shelter(k):
    """Case round the glass end of bus_shelter_flat: 0.87 x 1.59, both faces printed; origin on the ground below the glass, glass plane y 0, middle at z 1.32, faces at y -0.030 and +0.030 (letters 0.045)."""
    side = lambda t: (art(t, .80, 1.52, (0, -.030, 1.32), "face", False), poster(t, 0, -.030, 1.32, .80, 1.52)); side(k); turned(k, side); k.box((.80, .05, 1.52), (0, 0, 1.32), (0, 0, 0), "frame", 0); frame_front(k, .78, 1.50, 1.32, 0, .085)


def poster_shelter_wide(k):
    """Case on the back glass of bus_shelter_arched: field 1.50 x 0.80, middle at z 1.51, back on y 0, face at y -0.040 (letters y -0.055)."""
    k.box((1.50, .036, .80), (0, -.018, 1.51), (0, 0, 0), "frame", 0); art(k, 1.48, .78, (0, -.040, 1.51)); frame_front(k, 1.46, .76, 1.51, -.028, .055); strip(k, -.040, 1.51, 1.48, .78)


def banner_lamp(k):
    """Cloth banner for lamp_street_arm, to +x of the post axis: field 0.62 x 1.95, middle at x 0.47, z 4.35, faces y -/+0.006 (letters 0.016); two arms with clamps."""
    k.sheet(lambda u, v: (.16 + .62 * u, .004 * math.sin(7 * v) * math.sin(math.pi * u), 3.375 + 1.95 * v), 4, 12, "face", .006, None, lambda u, v: ((.18 + .64 * u) / 3, -(1 - v) * .5 * .985 - .003))
    for z in (3.36, 5.34):
        k.tube([(.05, 0, z), (.84, 0, z)], .017, "frame", sides=(8, 5, 4)[k.d]); k.lathe([(.098, -.05), (.098, .05)], (0, 0, z), "frame", (14, 8, 6)[k.d])
        if k.d < 2: k.lathe([(0, -.03), (.03, -.012), (.03, .012), (0, .03)], (.86, 0, z), "frame", (8, 6, 4)[k.d], (0, 90, 0))
    side = lambda t: (mark(t, .47, -.009, 5.02, .225, .010), word(t, "AETHER", 9, .47 + .055, -.012, 3.43, "white", BOLD, 0, .104, up=True), word(t, "NETWORKS", 9, .47 + .055, -.012, 3.43 + .104 * (glyphs("AETHER", BOLD, 1)[3] + .5), "orange", BOLD, 0, .073, up=True)); side(k); turned(k, side, .47)


def poster_notice(k):
    """Sheet 0.42 x 0.60 pinned to a notice board, back on y 0, middle at z 0, lower corner curling; letters at y -0.009."""
    n = (6, 3, 1)[k.d]; bm = bmesh.new(); g = [[bm.verts.new(((i / n - .5) * .42, -.004 - .022 * max(0, i / n + (1 - j / n) - 1.45) ** 1.3, (j / n - .5) * .60)) for i in range(n + 1)] for j in range(n + 1)]
    for j in range(n):
        for i in range(n): bm.faces.new((g[j][i], g[j][i + 1], g[j + 1][i + 1], g[j + 1][i]))
    k._add(bm, "face", uv=lambda c, nn: ((c.x / .42 * .985 + .5) / 3, -(.5 - c.z / .60 * .985) * .5), tile=None); poster(k, 0, -.007, 0, .42, .60)
    if k.d == 0: [k.lathe([(.008, 0), (.007, .006), (0, .008)], (x, -.004, .28), "pin", 7, (90, 0, 0)) for x in (-.18, .18)]


def poster_column(k):
    """Six-sided poster column, 1.35 across, 3.45 high, with a dark hood: fields 0.62 x 0.93, middle at z 1.62, faces 0.585 from the axis (letters 0.60) towards -y and every 60 degrees. The faces at -y and +y carry the brand, four show the county."""
    k.lathe([(.74, 0), (.74, .10), (.68, .16), (.68, .34)], (0, 0, 0), "base", 6); k.lathe([(.655, .30), (.655, 2.85)], (0, 0, 0), "body", 6)
    k.lathe([(.70, 2.80), (.80, 2.84), (.80, 2.96), (.70, 3.02), (.42, 3.22), (.10, 3.34), (.06, 3.40), (0, 3.45)], (0, 0, 0), "frame", (18, 12, 6)[k.d])
    for i in range(6):
        b = i % 3 == 0
        def side(t): art(t, .62, .93, (0, -.585, 1.62), "face" if b else ("view", "view_b")[i % 2], False); frame_front(t, .60, .91, 1.62, -.578, .035, .035); b and poster(t, 0, -.585, 1.62, .62, .93)
        turned(k, side, 0, 60 * i)
    k.solid((1.18, 1.18, 3.0), (0, 0, 1.5))


def panel_container(k):
    """Sheet panel for a container side or a yard wall: 4.8 x 1.6, back on y 0, middle at z 0, face at y -0.035 (letters y -0.05), ten bolts."""
    k.box((4.8, .03, 1.6), (0, -.015, 0), (0, 0, 0), "frame", 0); art(k, 4.76, 1.56, (0, -.035, 0)); strip(k, -.035, 0, 4.76, 1.56)
    if k.d == 0: [k.lathe([(.022, 0), (.018, .010), (0, .012)], (x, -.034, z), "frame", 6, (90, 0, 0)) for x in (-2.3, -1.15, 0, 1.15, 2.3) for z in (-.73, .73)]


def lightbox_wide(k):
    """Glowing wall box 2.4 x 0.8, 0.12 deep, back on y 0, middle at z 0, face at y -0.110 (letters y -0.122)."""
    k.box((2.40, .09, .80), (0, -.047, 0), (0, 0, 0), "frame", 0); art(k, 2.36, .76, (0, -.110, 0)); frame_front(k, 2.34, .74, 0, -.075, .085, .035); strip(k, -.110, 0, 2.36, .76); k.solid((2.4, .11, .8), (0, -.055, 0))


def lightbox_tall(k):
    """Glowing wall box 0.90 x 1.35, 0.12 deep, back on y 0, middle at z 0, face at y -0.110 (letters y -0.122)."""
    k.box((.90, .09, 1.35), (0, -.047, 0), (0, 0, 0), "frame", 0); art(k, .86, 1.31, (0, -.110, 0), "face", False); frame_front(k, .84, 1.29, 0, -.075, .085, .035); poster(k, 0, -.110, 0, .86, 1.31); k.solid((.9, .11, 1.35), (0, -.055, 0))


def totem_light(k):
    """Free-standing pavement light box on a steel foot, 1.20 x 0.44 x 2.55, both sides glowing: field 0.98 x 1.47, middle at z 1.55, faces y -/+0.105 (letters 0.118)."""
    rbox(k, (1.20, .44, .10), (0, 0, .05), (0, 0, 0), "base", .015); rbox(k, (.94, .16, .72), (0, 0, .44), (0, 0, 0), "frame", .01); k.box((1.02, .19, 1.76), (0, 0, 1.60), (0, 0, 0), "frame", 0); rbox(k, (1.16, .28, .07), (0, 0, 2.51), (0, 0, 0), "frame", .015)
    for s in (-1, 1): rbox(k, (.07, .25, 1.72), (s * .53, 0, 1.62), (0, 0, 0), "frame", .012)
    side = lambda t: (art(t, .98, 1.47, (0, -.105, 1.55), "face", False), poster(t, 0, -.105, 1.55, .98, 1.47)); side(k); turned(k, side); k.solid((1.2, .44, .1), (0, 0, .05)); k.solid((1.12, .25, 2.5), (0, 0, 1.27))


SLOPE = math.degrees(math.atan2(.32, .44))


def plate_plinth(k):
    """Welcome plate at the arrival place: stone plinth 1.15 x 0.55 x 1.14 with a bronze plate 0.94 x 0.50 on its slope, middle at y -0.027, z 0.990, leaning back SLOPE = 36.03 degrees from flat; letters 0.016 along its normal."""
    rbox(k, (1.15, .55, .14), (0, 0, .07), (0, 0, 0), "cap", .02); k.prism([(-.24, .14), (.24, .14), (.24, 1.12), (.20, 1.14), (-.24, .82)], .98, (0, 0, 0), (0, 0, 90), "stone", .012); a = math.radians(SLOPE); c = Vector((0, -.027, .990)); R = Euler((a, 0, 0)).to_matrix(); k.box((.94, .50, .024), tuple(c), (SLOPE, 0, 0), "plate", .003)
    if k.d == 0: [k.lathe([(.012, .012), (.010, .017), (0, .019)], tuple(c + R @ Vector((x, y, 0))), "cap", 7, (SLOPE, 0, 0)) for x in (-.44, .44) for y in (-.22, .22)]
    t = Kit("p", k.d); mark(t, -.31, -.012, 0, .115, .008); q = .52; word(t, "Welcome to Ironvale County", q, -.13, -.014, .115, "white", PLAIN); u, n = glyphs("AETHER", BOLD, 1)[3], glyphs("NETWORKS", BOLD, 1)[3]; e = q / (u + n + .55); word(t, "AETHER", 9, -.13, -.014, -.005, "white", BOLD, 0, e); word(t, "NETWORKS", 9, -.13 + (u + .55) * e, -.014, -.005, "orange", BOLD, 0, e); word(t, SITE, q * .8, -.13, -.014, -.125, "white", PLAIN, keep=2)
    T = Matrix.Rotation(math.radians(SLOPE - 90), 3, "X"); o = c * U
    for m, l in t.tris.items(): k.tris.setdefault(m, []).extend([[(tuple(round(v, 3) for v in T @ Vector(p) + o), tuple(T @ Vector(nn)), w) for p, nn, w in tri] for tri in l])
    k.solid((1.15, .55, .14), (0, 0, .07)); k.solid((.98, .46, .85), (0, 0, .56))


def plate_wall(k):
    """Bronze wall plate 0.80 x 0.46, back on y 0, middle at z 0, face at y -0.022 (letters y -0.028)."""
    rbox(k, (.80, .022, .46), (0, -.011, 0), (0, 0, 0), "plate", .006); [k.box((.76, .003, .006), (0, -.0232, s * .205), (0, 0, 0), "cap", 0) for s in (-1, 1)]
    if k.d == 0: [k.lathe([(.011, 0), (.009, .006), (0, .008)], (x, -.022, z), "cap", 7, (90, 0, 0)) for x in (-.37, .37) for z in (-.17, .17)]
    mark(k, -.215, -.022, 0, .125, .008); stack(k, -.035, -.024, 0, .36, .30, keep=2)


def tones(names, wide, frame="metal_black", **more): return {n: {"face": f"ae_{'wide' if wide else 'tall'}_{n}", "frame": frame, **inks(n.startswith(("light", "lit")), n == "lit"), **more} for n in names}


town, big, board_, small = (0, 45, 130), (0, 90, 260), (0, 140, 420), (0, 25, 80); W = inks(False)
for n, w, h, kind in (("board_aether_left", 12, 4, "left"), ("board_aether_url", 12, 4, "url"), ("board_aether_line", 12, 4, "line"), ("board_aether_roof_left", 9, 3, "left"), ("board_aether_roof_line", 9, 3, "line"), ("board_aether_small_left", 6, 3, "left"), ("board_aether_small_url", 6, 3, "url")): make(n, board(w, h, kind), FACE, board_, "metal")
make("billboard_twin", twin(False), POSTS, big, "metal"); make("billboard_twin_lit", twin(True), POSTS, big, "metal"); make("billboard_mono", mono(False), POSTS, big, "metal"); make("billboard_mono_lit", mono(True), POSTS, big, "metal")
make("billboard_steel", steel_posts, POSTS, big, "metal"); make("billboard_roof", roof_frame, POSTS, big, "metal")
make("billboard_timber", timber_posts, {"grey": {"post": "wood_grey", "plank": "wood_pale"}, "dark": {"post": "wood_dark", "plank": "wood_grey"}, "teak": {"post": "wood_teak", "plank": "wood_grey"}}, big)
make("sign_welcome_stone", welcome_stone, {"sand": {"stone": "stone", "stone_b": "concrete", "joint": "slate", "cap": "paint_sand", "board": "paint_black", "wood": "wood_dark", **W}, "grey": {"stone": "concrete", "stone_b": "stone", "joint": "slate", "cap": "paint_grey", "board": "paint_black", "wood": "wood_grey", **W}}, big, "stone")
make("sign_welcome_timber", welcome_timber, {"dark": {"log": "wood_teak", "board": "paint_black", "wood": "wood_grey", "stone": "concrete", "iron": "metal_black", **W}, "brown": {"log": "wood_grey", "board": "wood_dark", "wood": "wood_teak", "stone": "concrete", "iron": "metal_black", **W}}, big)
make("sign_welcome_steel", welcome_steel, {n: {"face": f"ae_wide_{n}", "back": "metal_black", "base": "concrete", "trim": "ae_galv", "post": p, "accent": "metal_grey", **W} for n, p in (("ember", "ae_slate"), ("dark", "metal_white"))}, big, "metal")
make("poster_shelter", poster_shelter, tones(("dark", "light", "ember", "dark_worn"), False), town, "metal"); make("poster_shelter_wide", poster_shelter_wide, tones(("ember", "dark", "light"), True), town, "metal")
make("banner_lamp", banner_lamp, tones(("dark", "light", "ember"), False), town, "metal"); make("poster_notice", poster_notice, {n: {**v, "pin": "metal_red"} for n, v in tones(("light_worn", "dark_worn", "ember"), False).items()}, small)
make("poster_column", poster_column, {n: {"face": f"ae_tall_{f}", "view": "ae_tall_valley", "view_b": "ae_tall_ember", "frame": f"metal_{n}", "body": "metal_grey", "base": "concrete", **inks(f == "light")} for n, f in (("green", "dark"), ("black", "light"))}, town, "metal")
make("panel_container", panel_container, tones(("dark_worn", "light_worn", "ember_worn"), True, "ae_galv"), town, "metal")
make("lightbox_wide", lightbox_wide, tones(("lit",), True), town, "metal"); make("lightbox_tall", lightbox_tall, tones(("lit",), False), town, "metal"); make("totem_light", totem_light, tones(("lit",), False, base="concrete"), town, "metal")
make("plate_plinth", plate_plinth, {"sand": {"stone": "stone", "cap": "concrete", "plate": "metal_black", **W}, "grey": {"stone": "concrete", "cap": "slate", "plate": "metal_black", **W}}, town, "stone"); make("plate_wall", plate_wall, {"bronze": {"plate": "bronze", "cap": "metal_butter", **W}, "black": {"plate": "metal_black", "cap": "metal_grey", **W}}, small, "metal")