"""Makes every text of the map a real sign. Reads .build/signs/census.jsonl (signs_census.cs), decides what kind of sign suits the place, and writes merged models plus
.build/signs/place.json for signs_place.cs. Runs in Blender, never touches the editor:  python blender_run.py signs_make.py [only=TEXT|TEXT ...] [sheet]
One material (ironvale_signs/board.vmat, one 2048 x 1024 sheet of finishes) serves all signs, so a model is one draw call. Letters are cut from the font outlines, not printed."""
import collections, hashlib, json, math, re, struct, sys, time, zlib
from pathlib import Path
import numpy as np
sys.path.insert(0, str(Path(__file__).resolve().parent))
from signs_font import FONTS, font, run, shape

ROOT = Path(__file__).resolve().parents[1]; B = ROOT / ".build" / "signs"; A = ROOT / "ironvale_county" / "Assets"; OUT = B / "out"; OUT.mkdir(parents=True, exist_ok=True); MAT = A / "materials" / "ironvale_signs"; MAT.mkdir(parents=True, exist_ok=True)
MATERIAL = "materials/ironvale_signs/board.vmat"; t0 = time.time(); C = collections.Counter
SKIP_ROOTS = {"Living Map"}   # living.cs makes these after us, new on every run

# ------------------------------------------------------------------ finishes: name -> colour, roughness, metal, grain
FLAT = {
    "white": ("f1efe8", .45, 0), "cream": ("eadfc2", .5, 0), "ivory": ("f4ead2", .5, 0), "black": ("191a1b", .45, 0), "charcoal": ("2e3235", .5, 0), "slate": ("48525a", .55, 0), "grey": ("8c9194", .55, 0), "lightgrey": ("c3c7c7", .5, 0),
    "green": ("1f4a35", .45, 0), "street": ("0f6340", .4, 0), "racing": ("173a2b", .45, 0), "sage": ("7f957c", .55, 0), "navy": ("1b2d4a", .45, 0), "blue": ("1c4f8f", .4, 0), "sky": ("6fa8bf", .5, 0), "teal": ("1d6468", .45, 0),
    "red": ("b3261e", .42, 0), "maroon": ("5c1a20", .45, 0), "oxblood": ("72241f", .5, 0), "rust": ("9a4a24", .6, 0), "orange": ("d9701f", .45, 0), "yellow": ("f0b81c", .42, 0), "mustard": ("c98f2a", .5, 0), "coral": ("d8705a", .5, 0),
    "gold": ("c79a45", .36, .85), "brass": ("b08a47", .34, .9), "bronze": ("5b4430", .45, .8), "bronzehi": ("b78f58", .35, .85), "steel": ("a9aeb0", .38, .85), "galv": ("8f9698", .5, .8), "darkmetal": ("3a3d3f", .5, .7), "copper": ("a4643f", .36, .85),
    "paper": ("e6dcc0", .9, 0), "paperold": ("cdb98d", .95, 0), "ink": ("22242c", .8, 0), "inkred": ("8a2a22", .8, 0), "board": ("26302b", .85, 0), "chalk": ("e6e6dc", .95, 0), "stone": ("b9b2a2", .85, 0), "carved": ("3b352c", .95, 0),
    "digits": ("f3c542", .4, 0), "purple": ("3d2a4f", .45, 0), "plum": ("4a1f38", .45, 0), "beige": ("cbb58f", .55, 0), "tan": ("a78459", .6, 0), "brown": ("4a3222", .6, 0), "mint": ("a9cdbb", .5, 0), "pin": ("c0392b", .3, 0)}
WOOD = {"grey": ("8b8377", .28), "brown": ("6b472b", .3), "dark": ("40291a", .3), "honey": ("a87442", .3), "whitewash": ("d3ccbb", .14), "greenpaint": ("2f5a45", .14), "bluepaint": ("355f7d", .14), "redpaint": ("7f2f26", .14)}
SW, SH = 2048, 1024; CELL = {n: (128 * (i % 16), 128 * (i // 16)) for i, n in enumerate(FLAT)}; STRIP = {n: 512 + 64 * i for i, n in enumerate(WOOD)}; assert len(FLAT) <= 64


def png(path, a):
    h, w, n = a.shape; raw = b"".join(b"\0" + a[y].tobytes() for y in range(h)); chunk = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d))
    put(path, b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, {1: 0, 3: 2}[n], 0, 0, 0)) + chunk(b"IDAT", zlib.compress(raw, 6)) + chunk(b"IEND", b""))


def put(p, data):
    data = data.encode() if isinstance(data, str) else data
    if p.exists() and p.read_bytes() == data: return 0
    p.write_bytes(data); return 1


def soft(rng, h, w, n):
    """Cloudy noise 0..1."""
    out = np.zeros((h, w)); k = n
    for o in range(4):
        g = rng.random((max(2, k * h // w) + 1, k + 1)); y = np.linspace(0, g.shape[0] - 1.001, h); x = np.linspace(0, g.shape[1] - 1.001, w); yi, xi = y.astype(int), x.astype(int); fy, fx = (y - yi)[:, None], (x - xi)[None]
        out += .5 ** o * ((g[yi][:, xi] * (1 - fx) + g[yi][:, xi + 1] * fx) * (1 - fy) + (g[yi + 1][:, xi] * (1 - fx) + g[yi + 1][:, xi + 1] * fx) * fy); k *= 2
    return (out - out.min()) / (out.max() - out.min())


def finishes():
    rgb = np.full((SH, SW, 3), .5); rough = np.full((SH, SW, 1), .6); metal = np.zeros((SH, SW, 1)); rng = np.random.default_rng(7); hexa = lambda s: np.array([int(s[i:i + 2], 16) / 255 for i in (0, 2, 4)])
    y, x = np.mgrid[0:128, 0:128] / 127.0; rim = np.clip(np.minimum(np.minimum(x, 1 - x), np.minimum(y, 1 - y)) / .09, 0, 1)
    for n, (c, r, m) in FLAT.items():   # grime at the rim and slightly more at the foot; the middle, where the letters take their colour, stays even
        u, v = CELL[n]; cloud = soft(rng, 128, 128, 3); streak = np.repeat(soft(rng, 2, 128, 40)[:1], 128, 0); k = 1 - .16 * (1 - rim) * (.5 + cloud) - .05 * cloud - .06 * y ** 2 * streak
        if m > .5: k = k + .05 * (np.repeat(rng.random((128, 1)), 128, 1) - .5)
        rgb[v:v + 128, u:u + 128] = np.clip(hexa(c)[None, None] * k[..., None], 0, 1); rough[v:v + 128, u:u + 128, 0] = np.clip(r + .12 * (1 - rim) + .08 * (cloud - .5), 0, 1); metal[v:v + 128, u:u + 128, 0] = m
    for n, (c, g) in WOOD.items():   # one plank per strip
        v = STRIP[n]; w = soft(rng, 64, SW, 8); lines = soft(rng, 512, 256, 6)[::8][:64]; yy = np.arange(64)[:, None] + 7 * w; grain = .5 + .5 * np.sin(yy * 1.35 + 3 * soft(rng, 64, SW, 24)); fine = np.repeat(rng.random((64, SW // 32)), 32, 1); k = 1 - g * (.55 * grain + .3 * fine + .35 * w)
        for _ in range(5): cx, cy = rng.integers(40, SW - 40), rng.integers(12, 52); d = np.hypot((np.arange(SW)[None] - cx) / 15, (np.arange(64)[:, None] - cy) / 6); k = k * (1 - .5 * g * 2 * np.exp(-d ** 2))
        k[:2] *= .7; k[-2:] *= .7; rgb[v:v + 64] = np.clip(hexa(c)[None, None] * k[..., None] * 1.12, 0, 1); rough[v:v + 64] = .82
    b = lambda a: (np.clip(a, 0, 1) * 255 + .5).astype(np.uint8); png(MAT / "board_color.png", b(rgb)); png(MAT / "board_rough.png", b(rough)); png(MAT / "board_metal.png", b(metal)); np.save(B / "color.npy", b(rgb))
    put(MAT / "board.vmat", '''// Generated by tools/signs_make.py

Layer0
{
	shader "shaders/complex.shader"

	F_METALNESS_TEXTURE 1
	F_SELF_ILLUM 1

	TextureColor "materials/ironvale_signs/board_color.png"
	TextureMetalness "materials/ironvale_signs/board_metal.png"
	TextureNormal "materials/default/default_normal.tga"
	TextureRoughness "materials/ironvale_signs/board_rough.png"
	TextureSelfIllumMask "materials/ironvale_living/white.png"
	g_flSelfIllumAlbedoFactor "1.000"
	g_flSelfIllumBrightness "0.000"
	g_flSelfIllumScale "0.220"
	g_vSelfIllumTint "[1.0000 1.0000 1.0000 0.000000]"
}
''')


# ------------------------------------------------------------------ one sign: triangles in its own frame, inches: x to the right, y up, z towards the reader, z 0 = the wall
class Sign:
    def __init__(self): self.t = ([], [])   # near and far level: (three points, normal, three uv)

    def tri(self, p, uv, lv):
        a, b, c = p; n = (b[1] - a[1]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[1] - a[1]), (b[2] - a[2]) * (c[0] - a[0]) - (b[0] - a[0]) * (c[2] - a[2]), (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]); l = math.sqrt(sum(v * v for v in n))
        if l < 1e-6: return
        for i in lv: self.t[i].append((p, tuple(v / l for v in n), uv))

    def poly(self, pts, sw, lv=(0, 1), rect=None):
        """Flat convex polygon, counter-clockwise from its front; rect = area that the whole swatch covers."""
        a = np.array(pts, float); n = np.cross(a[1] - a[0], a[2] - a[0]); k = int(np.argmax(np.abs(n))); ax = [(1, 2), (0, 2), (0, 1)][k]; lo = a.min(0); hi = a.max(0)
        if rect: lo = np.array([rect[0], rect[1], 0.]); hi = np.array([rect[2], rect[3], 0.]) if k == 2 else hi
        u0, v0 = CELL[sw]
        def uv(q):
            f = [min(1, max(0, (q[i] - lo[i]) / max(1e-6, hi[i] - lo[i]))) for i in ax]; m = 4; return ((u0 + m + f[0] * (128 - 2 * m)) / SW, (v0 + m + (1 - f[1]) * (128 - 2 * m)) / SH)
        w = [uv(q) for q in pts]
        for i in range(1, len(pts) - 1): self.tri((tuple(pts[0]), tuple(pts[i]), tuple(pts[i + 1])), (w[0], w[i], w[i + 1]), lv)

    def plate(self, r, z0, z1, face, edge=None, round_=0, lv=(0, 1), back=False):
        """Board with rectangle r = (x0, y0, x1, y1), sides and, if it can be seen, a back."""
        ring = outline(r, round_); self.poly([(x, y, z1) for x, y in ring], face, lv, r); e = edge or face
        for i, (x, y) in enumerate(ring): u, v = ring[(i + 1) % len(ring)]; self.poly([(x, y, z0), (u, v, z0), (u, v, z1), (x, y, z1)], e, lv)
        if back: self.poly([(x, y, z0) for x, y in ring[::-1]], e, lv, r)

    def line(self, r, inset, w, z, sw, round_=0, lv=(0, 1)):
        """Painted border line."""
        a = outline(grow(r, -inset), max(0, round_ - inset)); b = outline(grow(r, -inset - w), max(0, round_ - inset) and max(.05, round_ - inset - w))
        for i in range(len(a)): j = (i + 1) % len(a); self.poly([(*a[i], z), (*a[j], z), (*b[j], z), (*b[i], z)], sw, lv)

    def frame(self, r, w, z0, z1, sw, lv=(0, 1)):
        """Mitred moulding round the board, its outer edge on r."""
        a, b, m = outline(r, 0), outline(grow(r, -w), 0), outline(grow(r, -w * .35), 0)
        for i in range(4):
            j = (i + 1) % 4; low = z1 - (z1 - z0) * .3
            self.poly([(*a[i], z0), (*a[j], z0), (*a[j], low), (*a[i], low)], sw, lv); self.poly([(*a[i], low), (*a[j], low), (*m[j], z1), (*m[i], z1)], sw, (0,)); self.poly([(*m[i], z1), (*m[j], z1), (*b[j], z1), (*b[i], z1)], sw, (0,))
            self.poly([(*a[i], z1), (*a[j], z1), (*b[j], z1), (*b[i], z1)], sw, (1,)); self.poly([(*b[i], z1), (*b[j], z1), (*b[j], z0), (*b[i], z0)], sw, (0,))

    def screw(self, x, y, z, r, sw="steel"):
        q = [(x + r * math.cos(k * math.pi / 3), y + r * math.sin(k * math.pi / 3)) for k in range(6)]; self.poly([(*p, z + r * .35) for p in q], sw, (0,))
        for i in range(6): self.poly([(*q[i], z), (*q[(i + 1) % 6], z), (*q[(i + 1) % 6], z + r * .35), (*q[i], z + r * .35)], sw, (0,))

    def screws(self, r, inset, z, rad, sw="steel", middle=0):
        n = max(2, 1 + round((r[2] - r[0]) / middle)) if middle else 2
        for k in range(n):
            x = r[0] + inset + (r[2] - r[0] - 2 * inset) * k / (n - 1)
            for y in (r[1] + inset, r[3] - inset) if r[3] - r[1] > 5 * rad else ((r[1] + r[3]) / 2,): self.screw(x, y, z, rad, sw)

    def planks(self, r, z0, z1, wood, seed):
        """Boards one above the other, ends a little uneven, bolted at both sides. Returns the front."""
        rng = np.random.default_rng(seed); h = r[3] - r[1]; n = max(1, round(h / 6.5)); top = z1
        for k in range(n):
            y0, y1 = r[1] + h * k / n + (.06 if k else 0), r[1] + h * (k + 1) / n - (.06 if k < n - 1 else 0); a, b = (rng.random(2) - .5) * min(1., (r[2] - r[0]) * .02) if n > 1 else (0, 0); z = z1 - rng.random() * .1 if n > 1 else z1; x0, x1 = r[0] + a, r[2] + b; m = max(1, math.ceil((x1 - x0) / 100)); s = STRIP[wood]; long = min(1, (x1 - x0) / m / 100); at = rng.random() * (1 - long)
            for j in range(m):
                p, q = x0 + (x1 - x0) * j / m, x0 + (x1 - x0) * (j + 1) / m; u, v = (at, at + long) if j % 2 == 0 else (at + long, at); t0_, t1_ = (s + 3) / SH, (s + 61) / SH
                for f, w in (([(p, y0, z), (q, y0, z), (q, y1, z)], [(u, t1_), (v, t1_), (v, t0_)]), ([(p, y0, z), (q, y1, z), (p, y1, z)], [(u, t1_), (v, t0_), (u, t0_)])): self.tri(tuple(f), tuple(w), (0, 1))
                for y, d in ((y0, 1), (y1, -1)):
                    e = [(p, y, z0), (q, y, z0), (q, y, z), (p, y, z)][::d]; w = [(u, t1_), (v, t1_), (v, t1_ - .008), (u, t1_ - .008)][::d]; self.tri((e[0], e[1], e[2]), (w[0], w[1], w[2]), (0, 1)); self.tri((e[0], e[2], e[3]), (w[0], w[2], w[3]), (0, 1))
            for x, d in ((x0, -1), (x1, 1)):
                e = [(x, y0, z0), (x, y1, z0), (x, y1, z), (x, y0, z)][::d]; w = [(at, t0_), (at, t1_), (at + .012, t1_), (at + .012, t0_)][::d]; self.tri((e[0], e[1], e[2]), (w[0], w[1], w[2]), (0, 1)); self.tri((e[0], e[2], e[3]), (w[0], w[2], w[3]), (0, 1))
            if x1 - x0 > 14: [self.screw(x, (y0 + y1) / 2, z, min(.3, (y1 - y0) * .08), "darkmetal") for x in (x0 + min(2.2, (x1 - x0) * .04), x1 - min(2.2, (x1 - x0) * .04))]

    def text(self, s, f, cx, base, cap, z, sw, deep=0, squeeze=1., track=0, big=False, side=None):
        """One line, centred on cx, standing on base. deep > 0: solid letters."""
        line, w = run(s, f, track); x0 = cx - w * cap * squeeze / 2; u0, v0 = CELL[sw]; total = w * cap * squeeze
        for lv, steps in ((0, 5 if cap > 9 else 4 if cap > 3 else 3 if cap > 1.2 else 2), (1, 2 if big else 1)):
            for ch, x in line:
                _, P, T, E = shape(ch, f, steps); q = [(x0 + (x + a) * cap * squeeze, base + b * cap) for a, b in P]; uv = [((u0 + 44 + 40 * (p[0] - x0) / max(.1, total)) / SW, (v0 + 76 - 24 * max(-.3, min(1.2, b))) / SH) for p, (_, b) in zip(q, P)]
                for t in T: self.tri(tuple((*q[i], z + deep) for i in t), tuple(uv[i] for i in t), (lv,))
                if deep and lv == 0:
                    for i, j in E: self.poly([(*q[j], z), (*q[i], z), (*q[i], z + deep), (*q[j], z + deep)][::-1], side or sw, (0,))


grow = lambda r, d: (r[0] - d, r[1] - d, r[2] + d, r[3] + d)


def outline(r, c):
    x0, y0, x1, y1 = r
    if c <= 0: return [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]
    c = min(c, (x1 - x0) * .499, (y1 - y0) * .499); out = []
    for x, y, a in ((x1 - c, y0 + c, -90), (x1 - c, y1 - c, 0), (x0 + c, y1 - c, 90), (x0 + c, y0 + c, 180)): out += [(x + c * math.cos(math.radians(a + 30 * k)), y + c * math.sin(math.radians(a + 30 * k))) for k in range(4)]
    return out


# ------------------------------------------------------------------ what is behind a text
GX, GY = 112, 72


def surface(m):
    """Depth of the front surface on a grid over the window of a text."""
    W, H = m["gw"], m["gh"]; xs = (np.arange(GX) + .5) / GX * 2 * W - W; ys = H - (np.arange(GY) + .5) / GY * 2 * H; D = np.full((GY, GX), 99.); who = np.full((GY, GX), -1, int); names = []; walls = []; m["near"] = []; m["blade"] = None
    for q in m["polys"]:
        for mat, ps in q["mats"].items():
            names.append((mat, q["name"], (q["model"] or "").split("/")[-1].removesuffix(".vmdl"))); me = len(names) - 1
            for f in ps:
                p = np.array(f).reshape(-1, 3); r = np.roll(p, -1, 0); n = np.array([((p[:, 1] - r[:, 1]) * (p[:, 2] + r[:, 2])).sum(), ((p[:, 2] - r[:, 2]) * (p[:, 0] + r[:, 0])).sum(), ((p[:, 0] - r[:, 0]) * (p[:, 1] + r[:, 1])).sum()]); l = np.linalg.norm(n)
                if l < 1e-4: continue
                m["near"].append([*p.min(0).tolist(), *p.max(0).tolist()])
                if abs(n[2]) / l < .05: walls.append(p)   # seen edge-on: ceilings, side walls, frames
                if n[2] / l < .05: continue
                i0, i1 = np.searchsorted(xs, [p[:, 0].min(), p[:, 0].max()]); j0, j1 = np.searchsorted(-ys, [-p[:, 1].max(), -p[:, 1].min()])
                if i0 == i1 or j0 == j1: continue
                if names[me][2] in ("sign_street_pole", "sign_mast_blade") and n[2] / l > .95 and p[:, 0].min() < 0 < p[:, 0].max() and p[:, 1].min() < 0 < p[:, 1].max() and np.ptp(p[:, 0]) > 20 and abs(p[:, 2].mean()) < 1.5: m["blade"] = (*p[:, :2].min(0).tolist(), *p[:, :2].max(0).tolist())
                X, Y = np.meshgrid(xs[i0:i1], ys[j0:j1]); inn = np.zeros(X.shape, bool)
                for a, b in zip(p, r):
                    if a[1] != b[1]: inn ^= ((a[1] > Y) != (b[1] > Y)) & (X < (b[0] - a[0]) * (Y - a[1]) / (b[1] - a[1]) + a[0])
                z = p[0, 2] - (n[0] * (X - p[0, 0]) + n[1] * (Y - p[0, 1])) / n[2]; hit = inn & (z > -13.9) & (z < D[j0:j1, i0:i1]); D[j0:j1, i0:i1][hit] = z[hit]; who[j0:j1, i0:i1][hit] = me
    box = (np.abs(xs)[None] < max(1, m["w"] * .5)) & (np.abs(ys)[:, None] < max(.8, m["size"] * .36)); v = D[box]; v = v[(v < 14) & (v > -4)]
    m["d0"] = None; m["obj"] = ("", "", "")
    if len(v) > .12 * box.sum():
        k = C(np.round(v * 4) / 4); d = max(k, key=lambda q: k[q] * (1 if q > -.4 else .3)); near = v[np.abs(v - d) < .3]; m["d0"] = float(np.median(near)); w = who[box & (np.abs(D - d) < .3)]; m["obj"] = names[C(w.tolist()).most_common(1)[0][0]]
    if m["d0"] is not None:   # what stands out by 4 cm and more is an end for the board
        for p in walls:
            if p[:, 2].min() > m["d0"] - 1.6 or p[:, 2].max() < m["d0"] - 1.2: continue
            q = p[p[:, 2] < m["d0"] - .3] if (p[:, 2] < m["d0"] - .3).sum() > 1 else p; k = 0 if np.ptp(q[:, 0]) > np.ptp(q[:, 1]) else 1; a, b = q[np.argmin(q[:, k])], q[np.argmax(q[:, k])]; n = 2 + int(max(abs(b[0] - a[0]) / (xs[1] - xs[0]), abs(b[1] - a[1]) / (ys[0] - ys[1])) * 1.5); f = np.linspace(0, 1, min(n, 400))
            i = np.round((a[0] + (b[0] - a[0]) * f - xs[0]) / (xs[1] - xs[0])).astype(int); j = np.round((ys[0] - (a[1] + (b[1] - a[1]) * f)) / (ys[0] - ys[1])).astype(int); ok = (i >= 0) & (i < GX) & (j >= 0) & (j < GY); D[j[ok], i[ok]] = -99
    m["grid"] = (xs, ys, D); return m


def panel(m, tol=.45, over=.45):
    """Largest even rectangle round the text: (x0, y0, x1, y1) in the text's frame, and per side what ends it: wall (still going on), drop, block.
    over = how far something may stand out and still be covered (a pole before a street sign, ribs, bricks)."""
    xs, ys, D = m["grid"]; ok = (D - m["d0"] < tol) & (D - m["d0"] > -over); i0, i1 = np.searchsorted(xs, [-min(m["w"] * .2, 2), min(m["w"] * .2, 2)]); j = int(np.argmin(np.abs(ys))); i0 = min(i0, GX // 2 - 1); i1 = max(i1, GX // 2 + 1); b = [i0, j - 1, i1, j + 1]; why = [None] * 4   # left, top, right, bottom
    while not all(why):
        for s in range(4):
            if why[s]: continue
            for _ in range(2 if s % 2 == 0 else 1):
                n = b[s] + (-1 if s < 2 else 1)
                if n < 0 or n > (GX if s % 2 == 0 else GY): why[s] = "wall"; break
                k = min(n, b[s]); line = ok[b[1]:b[3], k] if s % 2 == 0 else ok[k, b[0]:b[2]]; deep = D[b[1]:b[3], k] if s % 2 == 0 else D[k, b[0]:b[2]]
                if line.mean() < .86: bad = deep[~line]; why[s] = "block" if (bad < m["d0"]).mean() > .5 else "drop"; break
                b[s] = n
    sx, sy = xs[1] - xs[0], ys[0] - ys[1]; return (xs[0] - sx / 2 + b[0] * sx, ys[0] + sy / 2 - b[3] * sy, xs[0] - sx / 2 + b[2] * sx, ys[0] + sy / 2 - b[1] * sy), (why[0], why[3], why[2], why[1])


# ------------------------------------------------------------------ kinds of place
WOODY = {"Badlands", "Copperhead Mine", "Hidden Places", "Harlan Village", "Harlan Flats", "Corrow Lake Cabins", "Corrow Highlands", "Sable Cove", "Town Beach", "Birch Road", "Alder Court", "Harbour Row", "Harbour Town", "Fernhollow"}
WORKS = {"Works Extension", "Works East", "Industrial District", "Foundry Works", "Port Sable", "Kessler Quarry", "Underground Network", "Tunnels"}
STATELY = {"Downtown Civic", "Downtown Hotel and Square", "Downtown Finance", "Casino", "Sable Heights"}
SERVICE = {"Downtown Police", "Downtown Medical"}
OLD = [("racing", "cream", "gold"), ("maroon", "ivory", "gold"), ("navy", "cream", "brass"), ("black", "mustard", "gold"), ("cream", "maroon", "brown"), ("oxblood", "cream", "gold"), ("ivory", "racing", "racing"), ("teal", "ivory", "brass"), ("plum", "ivory", "gold")]
NEW = [("charcoal", "white", "steel"), ("white", "navy", "steel"), ("teal", "white", "steel"), ("mustard", "black", "darkmetal"), ("red", "white", "white"), ("blue", "white", "white"), ("white", "red", "darkmetal"), ("slate", "ivory", "steel"), ("green", "white", "steel")]
PLANT = [("blue", "white", "galv"), ("yellow", "black", "darkmetal"), ("lightgrey", "navy", "galv"), ("green", "white", "galv"), ("rust", "ivory", "darkmetal"), ("white", "blue", "galv"), ("charcoal", "yellow", "galv")]
TIMBER = [("brown", "cream"), ("grey", "ink"), ("dark", "ivory"), ("honey", "ink"), ("whitewash", "navy"), ("greenpaint", "cream"), ("bluepaint", "white"), ("redpaint", "cream")]
WARN = re.compile(r"\b(DANGER|WARNING|CAUTION|KEEP CLEAR|EXPLOSIVES|NO SWIMMING|EAR PROTECTION|NON-POTABLE|MAX HEIGHT|MAY FLOOD|HARD HAT|NO ENTRY|DO NOT|STEEP STEPS|OXYGEN|11 KV|NO ADMITTANCE|WARD CLOSED|FIRES IN|PRIVATE|SECURE COMPOUND|POLICE VEHICLES ONLY|LORRIES ONLY|AMBULANCES ONLY|AUTHORISED|STAFF ONLY|SLOW|5 MPH|AWAIT TICKET|SWL|TAKE YOUR LITTER|MAX 8)\b", re.I)
HARD = re.compile(r"\b(DANGER|EXPLOSIVES|NO SWIMMING|EAR PROTECTION|MAY FLOOD|11 KV|OXYGEN)\b", re.I)
LET = re.compile(r"\b(TO LET|FOR LEASE|FOR SALE|PLOT|TO RENT|FOR RENT|COMING SOON|SQ M|sq m|\d+ x \d+ ?m|UNSOLD|ENQUIRE)\b"); PRICE = re.compile(r"\d\.\d\d\b"); YEAR = re.compile(r"^(\w+ +)?(18|19)\d\d$|^(EST|SINCE|FOUNDED|HARLAN|MARKET ROW|HARLAN BLOCK|BOILER HOUSE)\b.*(18|19)\d\d", re.I)
MEMORY = re.compile(r"IN MEMORY|41 MINERS|KESSLER PIT  -  MARCH|THEY LIT THIS|FOUNDERS OF|END OF WATCH|TO THOSE WHO|SINCE 1936|BUILDING  ·  1978|CLOSED BY ORDER")
NOTE = re.compile(r"(TELL NO|I KNOW|SAWDUST|WAGON|DAY 412|NIGHT 31|4:14|04:10|TRACK 41 L|MOVED THE|BLUE SEDAN|PAID\. FORGET|HOLD\. DO|NOT A STAR|KEEPER'S LOG|THREE FLASHES|TWO LAMPS|FLIGHT 9|GATE CAMERA|GRANDPA|THEY HID|STREET FUND|M\. \+ J|HOUSE RULES|CHANNEL 9|SMUGGLERS TRACK|P  1 CAR|MARA|STILL HERE|KILN KIDS|NO WAY UP|SMILE|RADAR  |GUEST BOOK|NOT THROUGH|MISSING SINCE|BOOKS THE COUNTY|LAST TRAIN|DRY YEARS|GET OUT TODAY)")
seed = lambda s: int(hashlib.md5(s.encode()).hexdigest()[:8], 16)


def kind(c):
    """Which sort of sign a cluster becomes: (kind, options)."""
    T = "\n".join(m["text"] for m in c); m = max(c, key=lambda q: q["size"]); o = m["obj"][2]; root = m["root"]; cap = max(q["size"] for q in c) * .72; h = seed(re.sub(r"\W", "", c[0]["text"]) + root[:8]); inside = m["cover"] < 900 and root != "Downtown Streets"
    if o.startswith(("gravestone", "grave_", "boat_wreck", "box_buried")): return "carved", {}
    if o in ("sign_mast_blade", "sign_street_pole", "signal_head"): return "plate", dict(pal=("street", "white", "white"), font="cond", radius=.6)
    if o == "sign_route_board": return "plate", dict(pal=("street", "white", "white"), font="cond", radius=1.5)
    if o.startswith("sign_plate"): return "plate", dict(pal=("white", "red" if "NO" in T.split() else "black", "red" if "NO" in T.split() else "black"), font="cond", radius=1.2)
    if o.startswith("bus_"): return "plate", dict(pal=("blue", "white", "white"), font="popsemi", radius=.5)
    if o.startswith("postbox"): return "plaque", dict(pal=("navy", "ivory", "ivory"))
    if o in ("pump_fuel", "fuel_pump") or re.fullmatch(r"[\d.]+", T.replace("\n", "")) and PRICE.search(T): return "plate", dict(pal=("black", "digits", "steel") if PRICE.search(T) else ("red" if "DIESEL" not in T else "green", "white", "white"), font="cond", radius=.2, thin=True)
    if o.startswith("case_poster"): return "plate", dict(pal=("plum", "mustard", "gold"), font="serif", radius=0, thin=True)
    if o.startswith("whiteboard"): return "plate", dict(pal=("white", "navy", "navy"), font="sans", radius=.2, thin=True)
    if o.startswith(("sign_blade_neon", "sign_panel_neon")): return "fascia", dict(pal=("plum", "ivory", "gold"), font="serif")
    if o.startswith("canopy_"): return "fascia", dict(pal=("black", "mustard", "gold"), font="serif")
    if NOTE.search(T): return "note", dict(hand=True)
    if MEMORY.search(T) or YEAR.search(T.strip()) and cap > 2: return "plaque", dict(pal=("bronze", "bronzehi", "bronzehi"))
    if root in ("Copperhead Mine",) and HARD.search(T): return "danger", {}
    if HARD.search(T): return "danger", {}
    if WARN.search(T) and (cap < 9 or root in WORKS): return "warn", dict(pal=("yellow", "black", "black") if re.search(r"HEIGHT|SLOW|5 MPH|SWL|KEEP CLEAR|STEEP|FLOOD", T, re.I) else ("white", "red", "red"))
    if re.search(r"\b(STREET|AVE|ROAD|LANE)$|^\d+ (MILL ST|GRANITE|MARKET|CAPITOL|FOUNDRY)", T, re.I) and not inside and cap < 9 and root not in WOODY: return "plate", dict(pal=("navy", "white", "white"), font="cond", radius=.5)
    if re.search(r"\bEXIT\b", T): return "plate", dict(pal=("street", "white", "white"), font="cond", radius=.3)
    if LET.search(T): return "let", dict(pal=[("white", "red", "red"), ("white", "navy", "navy"), ("yellow", "black", "black"), ("white", "green", "green")][h % 4])
    if PRICE.search(T) or re.search(r"\b(EGGS|MENU|SOUP|BREAKFAST)\b", T): return "menu", {}
    if root == "Hidden Rooms": return ("timber", dict(pal=TIMBER[h % 4])) if cap > 2 else ("note", {})
    if root in WOODY or o.startswith(("signboard_farm", "signboard_trail", "signpost", "sign_timber", "sign_map")): return "timber", dict(pal=TIMBER[h % len(TIMBER)])
    if o.startswith("signboard"): return "fascia", dict(pal=PLANT[h % len(PLANT)], font="pop")
    if root in WORKS: return ("plate", dict(pal=PLANT[h % len(PLANT)], font="cond", radius=.4)) if cap < 6 else ("fascia", dict(pal=PLANT[h % len(PLANT)], font="pop"))
    if inside and (cap < 7.5 or re.fullmatch(r"(WO)?MEN|LADIES|GENTLEMEN|(REST|WASH)ROOMS|STAIRS?|LIFTS|LEVEL \d|GROUND|ROOF|RECEPTION|COATS|VIP|OFFICE|BOOKING|HOLDING", T)):
        if root in STATELY: return "door", dict(pal=("brass", "black", "brass") if h % 3 or root == "Downtown Civic" else ("black", "mustard", "gold"), font="serif")
        if root in SERVICE: return "door", dict(pal=("white", "navy", "steel") if root == "Downtown Medical" else ("navy", "white", "steel"), font="popsemi")
        return "door", dict(pal=[("steel", "black", "steel"), ("black", "ivory", "brass"), ("ivory", "racing", "brass"), ("charcoal", "white", "steel")][seed(root) % 4], font="popsemi")
    if cap < 2.6: return "door", dict(pal=("black", "ivory", "brass"), font="popsemi")
    if re.fullmatch(r"[A-Z]?\d{1,3}[A-Z]?|[A-Z]", T): return "plate", dict(pal=("navy", "white", "white"), font="serif" if root in STATELY else "pop", radius=1.0)
    if root == "Downtown Police" and not re.search(r"PAWN|BAIL|GOLD|BUY", T): return "fascia", dict(pal=("navy", "white", "steel"), font="pop")
    if root == "Downtown Medical": return "fascia", dict(pal=("red", "white", "white") if re.search("EMERGENCY|FIRE", T) else ("white", "navy", "steel"), font="pop")
    old = m["font"].startswith("Georgia") or root in STATELY
    if root == "Downtown Civic" or "NATIONAL BANK" in T or "LIBRARY" in T: return "fascia", dict(pal=("black", "mustard", "gold"), font="serif")
    return "fascia", dict(pal=(OLD if old else NEW)[h % 9], font="serif" if old else "pop")


# ------------------------------------------------------------------ layout and building
def lines_of(c, f):
    """All lines of a cluster in the frame of its first text: [text, x, base, cap, old width]. Several lines of one text are spread by 1.55 cap heights."""
    out = []
    for m in c:
        q = [l.strip() for l in m["text"].split("\n") if l.strip()]; cap = m["size"] * .72 * (.94 if f in ("serif",) else 1); n = len(q); alone = not any(k is not m and abs(k["y"] - m["y"]) < cap for k in c)
        for i, l in enumerate(q): out.append([re.sub(r"  +", "  ", l) if alone else l, m["x"], m["y"] + ((n - 1) / 2 - i) * cap * 1.6 - cap / 2, cap, None if alone else m["w"]])
    return out


def build(c):
    m = c[0]; k, o = kind(c); f = {"danger": "cond", "warn": "cond", "note": "hand" if o.get("hand") else "serif", "timber": "serif" if seed(m["text"]) % 2 else "cond", "menu": "popsemi", "let": "pop", "plaque": "serif", "carved": "serif"}.get(k, o.get("font", "pop")); L = lines_of(c, f); s = Sign(); h = seed(m["text"])
    width = lambda l: run(l[0], f, .04)[1] * l[3]
    for l in L:   # neighbours in one row keep the width they had
        if l[4] and width(l) > l[4]: l[3] *= l[4] / width(l)
    L.sort(key=lambda l: -l[2])   # lines that touched keep a gap
    for i, l in enumerate(L):
        for q in L[:i]:
            if len(l[0]) > 1 and len(q[0]) > 1 and abs(l[1] - q[1]) < (width(l) + width(q)) / 2 and l[2] + l[3] < q[2] + q[3] * .6: l[2] = min(l[2], q[2] - l[3] * 1.4 - (.12 * q[3]))
    bx = (min(l[1] - width(l) / 2 for l in L), min(l[2] for l in L), max(l[1] + width(l) / 2 for l in L), max(l[2] + l[3] for l in L)); cap = max(l[3] for l in L); low = min(l[3] for l in L); tw, th = bx[2] - bx[0], bx[3] - bx[1]
    if m["d0"] is None or m["d0"] > 7: k_air = True
    else: k_air = False
    mx, my = {"door": (.9, .75), "plate": (.6, .55), "timber": (1.0, .7), "note": (1.6, 1.4), "plaque": (1.1, 1.0), "fascia": (1.1, .62)}.get(k, (.9, .8)); mx *= min(low * 1.4, cap); my *= min(low * 1.4, cap); mx = max(mx, .5); my = max(my, .4)
    want = [bx[0] - mx, bx[1] - my, bx[2] + mx, bx[3] + my]
    if k == "door" and want[2] - want[0] < (want[3] - want[1]) * 1.15: d = ((want[3] - want[1]) * 1.15 - want[2] + want[0]) / 2; want[0] -= d; want[2] += d
    if len(L) == 1 and re.fullmatch(r"\w{1,2}", L[0][0]) and k == "plate" and want[2] - want[0] < want[3] - want[1]: d = (want[3] - want[1] - want[2] + want[0]) / 2; want[0] -= d; want[2] += d
    grown = 1.
    def seat(panel_):
        """Rectangle of the board for one view of the wall, and how the text fits it."""
        want_ = list(want); fit = "wall"
        if panel_:
            F, why = panel_; fw, fh = F[2] - F[0], F[3] - F[1]; step = max(c[0]["gw"] / GX, c[0]["gh"] / GY); give = lambda i: .4 if why[i] == "drop" else -.12 - step if why[i] == "block" else 0   # half a grid step is not known exactly
            for a, b, size, need in ((0, 2, fw, want[2] - want[0]), (1, 3, fh, want[3] - want[1])):
                shut = why[a] != "wall" and why[b] != "wall"
                if c[0]["blade"]: need = 1e6
                if shut and size < need * (1.7 if a == 0 else 1.9): want_[a], want_[b] = F[a] - give(a), F[b] + give(b); fit = "board"   # an existing board: cover it whole
                elif why[a] != "wall" and want_[a] < F[a] + step: want_[a], want_[b] = F[a] + step, F[a] + step + need   # part of a wall or a long band: stay on it
                elif why[b] != "wall" and want_[b] > F[b] - step: want_[a], want_[b] = F[b] - step - need, F[b] - step
        r = tuple(want_); W, H = r[2] - r[0], r[3] - r[1]
        if W < 1 or H < .8: return r, W, H, False, 0, 0, r, .01, 1., fit
        pict = (k == "danger" or k == "warn" and (o["pal"][0] == "yellow" or re.search("DO NOT|POTABLE|STEEP", c[0]["text"], re.I))) and W > H * 1.9 and tw < W - H * .95 - mx; left = H * .8 if pict else 0; head = int(k == "danger" and len(L) > 1 and not pict)
        room = (r[0] + left, r[1], r[2], r[3]); rw, rh = room[2] - room[0], room[3] - room[1]; gx, gy = max(min(mx, rw * .09), min(rh * .16, rw * .06)), max(min(my, rh * .17), rh * .11)
        if k in ("fascia", "menu", "timber"): gx, gy = max(gx, min(1.3, rw * .05)), max(gy, min(1.0, rh * .1))
        if head: gy = rh * .13
        scale = min(1.0, (rw - 2 * gx) / tw, (rh - 2 * gy) / th); squeeze = 1.
        if scale < .97 and (rw - 2 * gx) / tw < (rh - 2 * gy) / th: squeeze = max(.84, scale); scale = min(1.0, scale / squeeze, (rh - 2 * gy) / th)   # too wide: first a little narrower letters, then smaller ones
        return r, W, H, pict, left, head, room, scale, squeeze, fit
    tries = [seat(p) for p in c.panel[:2]] if not k_air else [seat(None)]; best = tries[0] if c[0]["blade"] and not k_air else next((q for q in tries if q[7] * q[8] >= .72), max(tries, key=lambda q: q[7] * q[8]))
    if best[7] * best[8] < (.8 if k == "danger" else .5): 
        best = (*seat(None)[:9], "free")
        if not k_air:   # rough or broken-up wall: only its outer edge counts, and a lamp or pipe in the way moves the sign
            q = seat(c.panel[2]); best = (*q[:9], "free") if q[7] * q[8] >= .5 else best; r, W, H = best[:3]

            def clear(r):
                good, n = 0, 0
                for g in c:
                    xs, ys, D = g["grid"]; box = D[np.ix_((ys + g["y"] > r[1]) & (ys + g["y"] < r[3]), (xs + g["x"] > r[0]) & (xs + g["x"] < r[2]))]
                    whole = max(1, (r[2] - r[0]) * (r[3] - r[1]) / ((xs[1] - xs[0]) * (ys[0] - ys[1])))   # what lies outside the known window counts as bad
                    if box.size > n: n = box.size; good = float(min(1, box.size / whole * 1.06) * ((box < (m["d0"] + 3 if cap > 7 else 1e9)) & (box > m["d0"] - 3.2)).mean())   # a small board may be wider than the beam or post that carries it
                return good
            tries = []   # as big as possible, as near as possible, on clear wall
            for f_ in (1, .85, .72, .6) if k != "carved" else (1,):
                w2, h2 = W * f_ / 2, H * f_ / 2; mx_, my_ = (r[0] + r[2]) / 2, (r[1] + r[3]) / 2
                for dx in (0, .2, -.2, .4, -.4, .6, -.6):
                    for dy in (0, .5, -.5, .8, -.8, 1.1, -1.1, 1.5, -1.5, 2.2, -2.2, 3, -3): x, y = mx_ + dx * W, my_ + dy * H; tries.append(((x - w2, y - h2, x + w2, y + h2), f_, .5 * abs(dx * W) + abs(dy * H)))
            got = [(clear(q[0]), *q) for q in tries]; top = max(g[0] for g in got); fine = [g for g in got if g[0] >= min(.97, top - .015)]; pick = min(fine, key=lambda g: (1 - g[2]) * 1.4 * W + g[3])
            if got[0][0] < min(.97, top - .015): f_ = pick[2]; r2 = pick[1]; keep = best[4] * f_; best = (r2, W * f_, H * f_, best[3], keep, best[5], (r2[0] + keep, *r2[1:]), best[7] * f_, best[8], "moved")
    r, W, H, pict, left, head, room, scale, squeeze, fit = best
    m["base"] = m["d0"]   # the board lies on whatever stands out furthest behind it
    if not k_air and fit in ("free", "moved"):   # fins and beams that cannot be avoided carry the board
        stop = [p[2] for q in c for p in q["near"] if m["d0"] - 13.9 < p[2] < m["d0"] - 3.2 and p[0] + q["x"] < r[2] - .5 and p[3] + q["x"] > r[0] + .5 and p[1] + q["y"] < r[3] - .5 and p[4] + q["y"] > r[1] + .5]
        if stop: m["base"] = min(stop)
    if not k_air:
        for q in c:
            xs, ys, D = q["grid"]; box = D[np.ix_((ys + q["y"] > r[1] + .2) & (ys + q["y"] < r[3] - .2), (xs + q["x"] > r[0] + .2) & (xs + q["x"] < r[2] - .2))]; box = box[(box > m["d0"] - 3.2) & (box < 50)]
            if box.size: m["base"] = min(m["base"], float(box.min()))
            for p in q["near"]:   # narrow ribs and brackets slip through the grid
                if p[2] > m["d0"] - 3.2 and p[2] < m["base"] and p[0] + q["x"] < r[2] - .5 and p[3] + q["x"] > r[0] + .5 and p[1] + q["y"] < r[3] - .5 and p[4] + q["y"] > r[1] + .5: m["base"] = p[2]
    behind = min(3.2, m["d0"] - m["base"]) if not k_air else 0
    cx, cy = (room[0] + room[2]) / 2, (room[1] + room[3]) / 2; ox, oy = (bx[0] + bx[2]) / 2, (bx[1] + bx[3]) / 2
    for l in L: l[1] = cx + (l[1] - ox) * scale * squeeze; l[2] = cy + (l[2] - oy) * scale; l[3] *= scale
    if len(L) > 2 and all(len(l[0]) == 1 for l in L) and H > W:   # one letter below the other: fill the width of the blade
        g = min(1.3, (W * .74) / max(width(l) for l in L), .84 * min(abs(a[2] - b[2]) for a, b in zip(L, L[1:]) if a[2] != b[2]) / cap)   # .84 of the step: letters never touch
        for l in L: l[2] -= l[3] * (g - 1) / 2; l[3] *= g
        cap *= g
    cap *= scale; big = cap > 6; z = max(.25, min(1.6, H * .045)); ink = "ink"; deep = 0; T = "\n".join(q["text"] for q in c); th_ = .0
    if m["obj"][1] == "round": k = "cut"
    if "/light_" in m["obj"][0]: k = "marquee"
    if k_air:
        if len(c) > 2 and H > W: z = 3
        else: k = "skeleton"
    pal = o.get("pal", ("white", "black", "black"))
    if k == "carved":
        for l in L: s.text(l[0], f, l[1], l[2], l[3], .03, "carved", 0, squeeze, .04, big)
        r = None
    elif k == "cut":   # solid letters straight on a round tank
        for l in L: s.text(l[0], f, l[1], l[2], l[3], -2.5, "red", 3.1, squeeze, .04, True)
        r = None
    elif k == "marquee":   # black letters standing in rails on a lit panel, as over a theater door
        for l in L:
            s.text(l[0], f, l[1], l[2], l[3], .1, "black", .35, squeeze, .06, big)
            for y in (l[2] - .22 * l[3], l[2] + 1.12 * l[3]): s.plate((r[0] + W * .02, y, r[2] - W * .02, y + max(.15, l[3] * .035)), -.05 - behind, .3, "darkmetal")
    elif k == "skeleton":   # free letters on a steel rail
        d = max(1.5, cap * .12); ink = "ivory" if pal[1] in ("ivory", "cream", "white") else "gold"
        for y in (r[1] + H * .3, r[1] + H * .68): s.plate((r[0] + mx * .5, y - .7, r[2] - mx * .5, y + .7), -1.2, -.1, "darkmetal", back=True)
        n = max(2, round(W / 45) + 1)
        for i in range(n): x = r[0] + mx + (W - 2 * mx) * i / (n - 1); s.plate((x - .7, r[1] + H * .05, x + .7, r[3] - H * .1), -2.2, -1.2, "darkmetal", back=True)
        if m["d0"] and m["d0"] > 7:
            for i in range(n):
                x = r[0] + mx + (W - 2 * mx) * i / (n - 1)
                for y in (r[1] + H * .3, r[1] + H * .68): s.plate((x - .6, y - .6, x + .6, y + .6), -m["d0"], -2.2, "darkmetal")
        for l in L: s.text(l[0], f, l[1], l[2], l[3], 0, ink, d, squeeze, .04, True, "darkmetal")
    elif k == "timber":
        wood, ink = pal; z = max(.7, min(1.8, H * .06)); s.planks(r, -.05 - behind, z, wood, h); deep = max(.25, min(1.2, cap * .1)) if cap > 4 else 0
        for l in L: s.text(l[0], f, l[1], l[2], l[3], z + (.02 if not deep else -.02), ink, deep, squeeze, .04, big)
    elif k == "note":   # a sheet of paper on a thin board
        z = .3; s.plate(r, -.02 - behind, z, "tan" if h % 2 else "brown", "brown"); p = grow(r, -min(.7, H * .05)); s.plate(p, z, z + .04, "paperold" if h % 3 else "paper"); ink = "inkred" if h % 5 == 0 else "ink"
        for x, y in ((p[0] + .5, p[3] - .5), (p[2] - .5, p[3] - .5)): s.screw(x, y, z + .04, .2, "pin")
        for l in L: s.text(l[0], f, l[1], l[2], l[3], z + .06, ink, 0, squeeze, .02)
    else:
        if k == "door": z = .22 if cap < 3 else .4
        elif k == "plate": z = .16 if o.get("thin") else max(.2, min(.6, H * .03))
        elif k in ("danger", "warn"): z = max(.2, min(.7, H * .03))
        elif k == "plaque": z = max(.35, min(1.4, H * .05))
        if k_air: z = 3
        face, ink, trim = pal; rad = min(o.get("radius", 0), H * .2)
        if k == "danger": face, ink, trim = "white", "black", "red"; rad = min(1, H * .06)
        if k == "warn": rad = min(1, H * .08)
        if k == "menu": face, ink, trim = "board", "chalk", "brown"
        edge = {"fascia": trim, "door": trim, "plate": "galv", "danger": "galv", "warn": "galv", "let": "tan"}.get(k, face); s.plate(r, -.05 - behind, z, face, edge, rad, back=k_air); fine = min(H, W)
        if k in ("fascia", "menu"): fr = max(.35, min(2.6, fine * .055)); s.frame(grow(r, fr * .3), fr, -.05, z + fr * .55, trim if k == "menu" or trim != face else "darkmetal")
        elif k in ("plate", "danger", "warn"): s.line(r, fine * .035, max(.08, fine * .028), z + .015, trim, rad)
        elif k == "plaque": s.frame(r, max(.2, fine * .05), -.05, z + max(.1, fine * .02), trim if pal[0] != "bronze" else "bronze"); s.screws(r, max(.5, fine * .11), z, max(.12, fine * .02), trim)
        elif k == "let": b = min(H * .1, 2.5); s.poly([(r[0], r[1], z + .015), (r[2], r[1], z + .015), (r[2], r[1] + b, z + .015), (r[0], r[1] + b, z + .015)], trim); s.poly([(r[0], r[3] - b, z + .015), (r[2], r[3] - b, z + .015), (r[2], r[3], z + .015), (r[0], r[3], z + .015)], trim)
        elif k == "door" and pal[0] not in ("brass", "steel"): s.line(r, fine * .04, max(.05, fine * .02), z + .015, trim)
        if k in ("door", "danger", "warn", "let") or k == "plate" and not o.get("thin"): rr = max(.1, min(.45, fine * .03)); s.screws(r, fine * .11 if k != "let" else rr * 2.2, z + .02, rr, "brass" if trim in ("brass", "gold") else "steel", 60 if W > 90 else 0)
        if pict or head:
            if head:   # red bar with the first word in white
                y = min(L[0][2] - L[0][3] * .45, r[3] - fine * .2); s.poly([(r[0] + fine * .063, y, z + .02), (r[2] - fine * .063, y, z + .02), (r[2] - fine * .063, r[3] - fine * .063, z + .02), (r[0] + fine * .063, r[3] - fine * .063, z + .02)], "red")
            else:   # triangle with an exclamation mark
                a = H * .3; x, y = r[0] + H * .5, r[1] + H * .46; q = lambda g, zz, w: s.poly([(x - g, y - g * .62, zz), (x + g, y - g * .62, zz), (x, y + g * 1.12, zz)], w); q(a * 1.12, z + .02, "black"); q(a * .86, z + .03, "yellow"); s.text("!", "pop", x, y - a * .42, a * .72, z + .04, "black")
        deep = {"fascia": max(.3, min(2.2, cap * .11)) if cap > 2.2 else 0, "plaque": max(.06, min(.4, cap * .08))}.get(k, 0)
        for i, l in enumerate(L): s.text(l[0], f, l[1], l[2], l[3], z + (.045 if head and i == 0 else .02) - (.04 if deep else 0), "white" if head and i == 0 else ink, deep, squeeze, .04, big)
    info = dict(kind=k, fit=fit, scale=round(scale * squeeze, 2), cap=cap, rect=r, text=T, root=m["root"], obj=m["obj"], over=False)
    if r: ex = [(l[1] - width(l) * squeeze / 2, l[1] + width(l) * squeeze / 2, l[2], l[2] + l[3]) for l in L]; info["over"] = any(a < r[0] or b > r[2] or y < r[1] or t > r[3] for a, b, y, t in ex)
    s.info = info; return s


class Cluster(list): pass


def clusters(R):
    """Texts that belong on one sign: on the same small board, letters set one below the other, or lines close together."""
    par = list(range(len(R)))
    def top(i):
        while par[i] != i: par[i] = par[par[i]]; i = par[i]
        return i
    cell = collections.defaultdict(list)
    for i, r in enumerate(R): r["P"] = np.array(r["at"]); [cell[tuple((r["P"] // 400).astype(int) + np.array(d))].append(i) for d in np.ndindex(2, 2, 2)]
    pairs = {(min(i, j), max(i, j)) for v in cell.values() for i in v for j in v if i != j}
    local = lambda a, b: (float((b["P"] - a["P"]) @ a["right"]), float((b["P"] - a["P"]) @ a["up"]), float((b["P"] - a["P"]) @ a["front"]))
    for i, j in pairs:
        a, b = R[i], R[j]
        if a["root"] != b["root"] or np.dot(a["front"], b["front"]) < .995 or np.dot(a["up"], b["up"]) < .99: continue
        x, y, z = local(a, b); ca, cb = a["size"] * .72, b["size"] * .72
        if abs(z) > 1.5: continue
        one = len(a["text"]) == 1 == len(b["text"]) and abs(ca - cb) < .1 * ca and not (a["text"] + b["text"]).isdigit()
        if one and (abs(x) < .3 * ca and abs(y) < 2.3 * ca or abs(y) < .1 * ca and abs(x) < 2.0 * ca): par[top(i)] = top(j); continue
        gapx = abs(x) - (a["w"] + b["w"]) / 2; gapy = abs(y) - (ca + cb) / 2
        if gapx < 0 and gapy < .85 * max(ca, cb) or gapy < 0 and gapx < 1.2 * min(ca, cb): par[top(i)] = top(j); continue
        for p, q, u, v in ((a, b, x, y), (b, a, -x, -y)):   # on one board
            if p["d0"] is None: continue
            F, why = p["F"], p["why"]
            if all(w != "wall" for w in why) and F[0] < u < F[2] and F[1] < v < F[3] and (F[3] - F[1]) < 60 and (F[2] - F[0]) < 130 and gapy < 5 * max(ca, cb) and gapx < 30: par[top(i)] = top(j); break
    g = collections.defaultdict(Cluster)
    for i, r in enumerate(R): g[top(i)].append(r)
    out = []
    for c in g.values():
        a = c[0]; c.sort(key=lambda r: (-round(float((r["P"] - a["P"]) @ np.array(a["up"])), 1), float((r["P"] - a["P"]) @ np.array(a["right"]))))
        for r in c: r["x"], r["y"], _ = local(c[0], r)
        m = c[0]; best = max((r for r in c if r["d0"] is not None), key=lambda r: (r["F"][2] - r["F"][0]) * (r["F"][3] - r["F"][1]), default=None); c.panel = None
        if best is not None: 
            d0 = best["d0"]; c.panel = []
            for f, w in (("F", "why"), ("F2", "why2"), ("F3", "why3")):   # what the members see together
                E = [([r[f][0] + r["x"], r[f][1] + r["y"], r[f][2] + r["x"], r[f][3] + r["y"]], r[w]) for r in c if r["d0"] is not None and abs(r["d0"] - d0) < 1]; pick = [min(E, key=lambda e: e[0][0]), min(E, key=lambda e: e[0][1]), max(E, key=lambda e: e[0][2]), max(E, key=lambda e: e[0][3])]
                c.panel.append((tuple(p[0][i] for i, p in enumerate(pick)), tuple(p[1][i] for i, p in enumerate(pick))))
            m["d0"], m["obj"] = d0, best["obj"]
        out.append(c)
    return out


# ------------------------------------------------------------------ models
num = lambda v: "[ " + ", ".join(f"{c:.4f}" for c in v) + " ]"
HEAD = '<!-- kv3 encoding:text:version{e21c7f3c-8a33-41c5-9977-a76d3a32aa0d} format:modeldoc30:version{8c2d7a91-9c42-4bf0-883a-5a3b1762d4f1} -->\n'


def mesh(name, tris):
    V = [num(p) for t in tris for p in t[0]]; N = [num(t[1]) for t in tris for _ in range(3)]; UV = [f"[ {u:.5f}, {v:.5f} ]" for t in tris for u, v in t[2]]
    return f'''{{ _class = "RenderPrimitiveMesh" name = "{name}" physics_hint = "None" mesh = {{
vertices_stream_data = {{ num_values = {len(V)} streams = [ {{ name = "position" type = "position_3d" values = [ {", ".join(V)} ] }}, ] }}
face_vertices_stream_data = {{ num_values = {len(V)} streams = [ {{ name = "normal" type = "normal_3d" values = [ {", ".join(N)} ] }}, {{ name = "texcoord" type = "texcoord_2d" values = [ {", ".join(UV)} ] }}, ] }}
face_groups = [ "{MATERIAL}" ]
faces = [ {", ".join(f"{{ group_index = 0 vertices = [ {3 * i}, {3 * i + 1}, {3 * i + 2} ] }}" for i in range(len(tris)))} ] }} }}, '''


def model(near, far, switch, gone):
    parts, groups = "", ""
    for lv, (t, at) in enumerate(((near, 0), (far, switch))):
        names = []
        for i in range(0, len(t), 1500): names.append(f"m{lv}_{i // 1500}"); parts += mesh(names[-1], t[i:i + 1500])
        groups += f'{{ _class = "LODGroup" switch_threshold = {at:.1f} meshes = [ ' + "".join(f'"{n}", ' for n in names) + "] }, "
    body = ""
    if gone: p = near[0][0][0]; parts += mesh("gone", [(((p[0], p[1], p[2]), (p[0] + .02, p[1], p[2]), (p[0], p[1], p[2] + .02)), (0., -1., 0.), ((.01, .01), (.02, .01), (.01, .02)))]); groups += f'{{ _class = "LODGroup" switch_threshold = {gone:.1f} meshes = [ "gone", ] }}, '; body = '{ _class = "BodyGroupList" children = [ { _class = "BodyGroup" name = "far" children = [ { _class = "BodyGroupChoice" name = "nothing" meshes = [ ] }, { _class = "BodyGroupChoice" name = "dot" meshes = [ "gone", ] }, ] }, ] },\n'
    return HEAD + f'''{{ rootNode = {{ _class = "RootNode" children = [
{{ _class = "MaterialGroupList" children = [ {{ _class = "DefaultMaterialGroup" remaps = [ ] use_global_default = false global_default_material = "" }}, ] }},
{{ _class = "RenderMeshList" children = [ {parts}] }},
{body}{{ _class = "LODGroupList" children = [ {groups}] }},
]
model_archetype = "" primary_associated_entity = "" anim_graph_name = "" base_model_name = "" }} }}
'''


def sheet(S, name, cols=6, w=300, h=150):
    """Pictures of the signs from the front, without the editor: a quick look at all of them."""
    col = np.load(B / "color.npy") / 255.; rows = math.ceil(len(S) / cols); img = np.full((rows * h, cols * w, 3), .42); lamp = np.array([-.35, .5, .79])
    for n, s in enumerate(S):
        P = np.array([p for t in s.t[0] for p in t[0]]); lo, hi = P.min(0), P.max(0); k = min((w - 14) / (hi[0] - lo[0]), (h - 14) / (hi[1] - lo[1]), 9); ox, oy = (n % cols + .5) * w, (n // cols + .5) * h; mid = (lo + hi) / 2; Z = np.full((h, w), -1e9)
        for p, nn, uv in s.t[0]:
            if nn[2] < .02: continue
            q = np.array(p); x = (q[:, 0] - mid[0]) * k + w / 2; y = h / 2 - (q[:, 1] - mid[1]) * k; x0, x1 = int(max(0, x.min())), int(min(w - 1, x.max() + 1)); y0, y1 = int(max(0, y.min())), int(min(h - 1, y.max() + 1)); den = (y[1] - y[2]) * (x[0] - x[2]) + (x[2] - x[1]) * (y[0] - y[2])
            if abs(den) < 1e-9 or x1 < x0 or y1 < y0: continue
            X, Y = np.meshgrid(np.arange(x0, x1 + 1) + .0, np.arange(y0, y1 + 1) + .0); a = ((y[1] - y[2]) * (X - x[2]) + (x[2] - x[1]) * (Y - y[2])) / den; b = ((y[2] - y[0]) * (X - x[2]) + (x[0] - x[2]) * (Y - y[2])) / den; c = 1 - a - b; e = -1e-3; z = a * q[0, 2] + b * q[1, 2] + c * q[2, 2]; ok = (a >= e) & (b >= e) & (c >= e) & (z > Z[y0:y1 + 1, x0:x1 + 1])
            if not ok.any(): continue
            u = a * uv[0][0] + b * uv[1][0] + c * uv[2][0]; v = a * uv[0][1] + b * uv[1][1] + c * uv[2][1]; tex = col[np.clip((v * SH).astype(int), 0, SH - 1), np.clip((u * SW).astype(int), 0, SW - 1)] * (.35 + .75 * max(0, float(np.dot(nn, lamp)))); Z[y0:y1 + 1, x0:x1 + 1][ok] = z[ok]; yy, xx = int(oy - h / 2) + y0, int(ox - w / 2) + x0; img[yy:yy + y1 - y0 + 1, xx:xx + x1 - x0 + 1][ok] = tex[ok]
    png(B / name, (np.clip(img, 0, 1) * 255).astype(np.uint8))


if __name__ == "__main__":
    only = next((a[5:].split("|") for a in sys.argv[1:] if a.startswith("only=")), None); finishes(); R, left = [], C()
    for l in (B / "census.jsonl").read_text("utf-8-sig").splitlines():
        r = json.loads(l)
        if r["root"] in SKIP_ROOTS: left["made by living.cs"] += 1; continue
        if r["door"]: left["on a moving door"] += 1; continue
        if abs(r["front"][2]) > .7: left["painted on the ground"] += 1; continue
        surface(r); mat, obj, mdl = r["obj"]
        if "glass" in mat.lower() and r["root"] not in ("Casino",): left["lettering on glass"] += 1; continue
        if mdl.startswith(("car_", "truck_", "bus_city", "van_", "boat_f")): left["lettering on a vehicle"] += 1; continue
        if r["d0"] is not None: r["F"], r["why"] = panel(r); r["F2"], r["why2"] = panel(r, 1.2, 3.); r["F3"], r["why3"] = panel(r, 9., 9.)
        if r["blade"]: r["F"] = r["F2"] = r["blade"]; r["why"] = r["why2"] = ("drop",) * 4   # a street name covers its whole blade, the pole runs behind it
        R.append(r)
    G = clusters(R); print("texts", len(R), "signs", len(G), "left as they are", dict(left), round(time.time() - t0, 1), "s", flush=True)
    if only: G = [c for c in G if any(m["text"].split("\n")[0].startswith(tuple(only)) for m in c)]
    S = []
    for c in G: s = build(c); s.c = c; S.append(s)
    print("kinds", C(s.info["kind"] for s in S).most_common(), "fit", C(s.info["fit"] for s in S), "smaller than .75:", sum(s.info["scale"] < .75 for s in S), "text over the edge:", sum(s.info["over"] for s in S), "triangles near/far", sum(len(s.t[0]) for s in S), sum(len(s.t[1]) for s in S), flush=True)
    (B / "signs.txt").write_text("\n".join(f"{i} | {s.info['kind']} | {s.info['fit']} | {s.info['scale']} | cap {s.info['cap'] * 2.54:.0f} cm | board {(s.info['rect'][2] - s.info['rect'][0]) * .0254 if s.info['rect'] else 0:.2f} x {(s.info['rect'][3] - s.info['rect'][1]) * .0254 if s.info['rect'] else 0:.2f} m | d0 {s.c[0]['d0']} base {s.c[0]['base']} | {s.info['root']} | {'/'.join(s.info['obj'])} | {tuple(round(v / 39.37, 1) for v in s.c[0]['at'])} | {s.info['text'].replace(chr(10), ' / ')}" for i, s in enumerate(S)), "utf-8")
    if "sheet" in sys.argv:
        for i in range(0, len(S), 72): sheet(S[i:i + 72], f"sheet_{i // 72:02d}.png")
    # merged by area, 40 m or 16 m cells and storeys: big signs are seen from afar, small ones only in the room
    groups = collections.defaultdict(list)
    for s in S:
        s.F = np.array([s.c[0]["right"], s.c[0]["up"], s.c[0]["front"]]); s.o = np.array(s.c[0]["at"]) - s.F[2] * (s.c[0]["base"] if s.info["kind"] != "skeleton" and s.c[0]["d0"] is not None else 0); e = s.info["rect"]; size = 2 if s.info["cap"] > 7 or e and e[3] - e[1] > 45 else 1 if s.info["cap"] > 2.7 else 0; cell = (430, 900, 1575)[size]; groups[(s.info["root"], size, *(int(v // cell) for v in s.o[:2]), int(s.o[2] // 160 if size < 2 else s.o[2] // 472))].append(s)
    faces = []   # nine points on the front of every board, for signs_sight.cs
    for i, s in enumerate(S):
        e = s.info["rect"]
        if e: z = max(p[2] for t in s.t[0] for p in t[0]); faces.append(dict(n=i, root=s.info["root"], text=s.info["text"].replace("\n", " / ")[:60], front=s.F[2].tolist(), points=[(np.array([e[0] + (e[2] - e[0]) * u, e[1] + (e[3] - e[1]) * v, z]) @ s.F + s.o).tolist() for u in (.08, .5, .92) for v in (.12, .5, .88)]))
    (B / "faces.json").write_text(json.dumps(faces), "utf-8")
    place, names = [], set()
    for (root, size, *_), part in sorted(groups.items(), key=lambda q: str(q[0])):
        at = np.round(np.mean([s.o for s in part], 0)); heap = [[], []]; ids = []
        for s in part:
            ids += [dict(id=m["id"], text=m["text"], at=m["at"]) for m in s.c]
            for lv in (0, 1): heap[lv] += [(tuple(tuple((np.array(p) @ s.F + s.o - at).tolist()) for p in t[0]), tuple((np.array(t[1]) @ s.F).tolist()), t[2]) for t in s.t[lv]]
        heap = [[t for t in h if len({num(p) for p in t[0]}) == 3] for h in heap]; body = model(heap[0], heap[1], (30, 60, 130)[size] * 1.72, (85, 190, 0)[size] * 1.72); n = hashlib.md5(body.encode()).hexdigest()[:16] + ".vmdl"; put(OUT / n, body); names.add(n); place.append(dict(model=f"models/ironvale_signs/{n}", at=at.tolist(), size=size, root=root, texts=ids, tris=len(heap[0]), signs=len(part)))
    (B / "place.json").write_text(json.dumps(place), "utf-8"); print("models", len(place), C(p["size"] for p in place), "most triangles", max(p["tris"] for p in place), flush=True)
    from test_letters import sweep
    import shutil
    HOME = A / "models" / "ironvale_signs"; HOME.mkdir(parents=True, exist_ok=True); fresh = [OUT / n for n in sorted(names) if not (HOME / n).exists()]; bad = sweep(fresh) if "nocopy" not in sys.argv else []
    if bad: print("CRASH", [p.name for p in bad]); raise SystemExit(1)
    if "nocopy" not in sys.argv: [shutil.copyfile(p, HOME / p.name) for p in fresh]
    old = [p.name for p in HOME.glob("*.vmdl") if p.name not in names]; (B / "unused.txt").write_text("\n".join(old)); print("new models", len(fresh), "no longer used (delete with the editor closed)", len(old), "seconds", round(time.time() - t0))
