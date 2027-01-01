"""Makes the original palm, agave and bird-of-paradise assets: textures, materials and .vmdl sources with three detail levels.
Own work, no source images. Run: python make_palm.py [models | litter]   ("models" skips the textures, "litter" makes only the spilled mulch), then python sb.py cs compile_palms.cs
Metres in, inches out. Trees stand on z 0 and reach a little below it, so they can sit on uneven ground."""
import json, math, random, struct, sys, zlib
from sb import PROJECT

U = 39.37008
TEX = PROJECT / "Assets" / "materials" / "ironvale_palms"; MDL = PROJECT / "Assets" / "models" / "ironvale_palms"
TEX.mkdir(parents=True, exist_ok=True); MDL.mkdir(parents=True, exist_ok=True)
S = 1024; GOLD = math.pi * (3 - math.sqrt(5))
# regions of the leaf sheet, pixels: x0, y0, x1, y1
FAN, DEAD, FROND, PADDLE, AGAVE, STALK = (0, 0, 512, 512), (512, 0, 1024, 512), (0, 516, 1024, 740), (0, 744, 512, 896), (0, 900, 512, 988), (0, 992, 512, 1024)
FLOWER, HUSK, ROSETTE, GRASS = (516, 744, 772, 1000), (784, 752, 912, 880), (780, 884, 916, 1020), (920, 744, 1020, 1020)


# ---------------------------------------------------------------- textures
def png(path, w, h, ch, data):
    raw = b"".join(b"\0" + bytes(data[y * w * ch:(y + 1) * w * ch]) for y in range(h))
    chunk = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d))
    path.write_bytes(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 2 if ch == 3 else 0, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(raw, 6)) + chunk(b"IEND", b""))


clamp = lambda v, a=0.0, b=1.0: a if v < a else b if v > b else v
mix = lambda a, b, t: tuple(x + (y - x) * t for x, y in zip(a, b))
def smooth(a, b, v): t = clamp((v - a) / (b - a)); return t * t * (3 - 2 * t)


class Noise:
    """Value noise that repeats every `cx`, `cy` cells."""
    def __init__(self, cx, cy, seed): r = random.Random(seed); self.cx, self.cy = cx, cy; self.g = [[r.uniform(-1, 1) for _ in range(cx)] for _ in range(cy)]
    def __call__(self, u, v):
        x, y = u * self.cx, v * self.cy; i, j = math.floor(x), math.floor(y); a, b = x - i, y - j; a, b = a * a * (3 - 2 * a), b * b * (3 - 2 * b)
        p, q = self.g[j % self.cy], self.g[(j + 1) % self.cy]; i0, i1 = i % self.cx, (i + 1) % self.cx
        return (p[i0] * (1 - a) + p[i1] * a) * (1 - b) + (q[i0] * (1 - a) + q[i1] * a) * b


def leaf_sheet():
    col = [(78, 92, 44)] * (S * S); alpha = bytearray(S * S); through = [(0, 0, 0)] * (S * S); height = [0.0] * (S * S)
    broad, fine = Noise(9, 9, 1), Noise(120, 120, 2); r = random.Random(5)

    def fill(box, f):
        x0, y0, x1, y1 = box
        for y in range(y0, y1):
            for x in range(x0, x1):
                c, a, t, h = f(x - x0 + .5, y - y0 + .5); o = y * S + x
                col[o] = tuple(int(clamp(q, 0, 255)) for q in c); alpha[o] = int(clamp(a) * 255); through[o] = tuple(int(clamp(q, 0, 255)) for q in t); height[o] = h

    # Palmate blade: folded segments joined to 45 % of the radius, then free tapering tips. Hub at (256, 318); 300 degrees.
    N = 34; span = math.radians(296); seg = [(r.uniform(.9, 1.0), r.uniform(-.3, .3), r.uniform(-1, 1)) for _ in range(N)]
    def fan(dead):
        def f(x, y):
            dx, dy = x - 256, 318 - y; d = math.hypot(dx, dy); a = math.atan2(dx, dy); n = fine(x / 512, y / 512); b = broad(x / 512, y / 512)
            q = (a / span + .5) * N; k = int(clamp(math.floor(q), 0, N - 1)); lng, bend, tone = seg[(k * 7 + 3) % N if dead else k]
            side = abs(a) / (span / 2); reach = 306 * lng * (1 - .36 * side ** 2.2); t = d / reach
            w = abs(q - math.floor(q) - .5 - bend * max(0, t - .5) ** 1.5) * 2; cell = d * span / N / 2
            free = .40 if not dead else .22; open_ = 1.12 if t < free else .94 * (1 - ((min(t, 1) - free) / (1 - free)) ** 1.1)
            edge = (open_ - w) * cell + .5; al = clamp(edge) if t < 1 else 0
            if abs(a) > span / 2: al = 0
            if d < 15: al = 1
            fold = 1 - w; rib = smooth(.80, 1, fold)
            if dead:
                c = mix((112, 94, 68), (160, 141, 108), .5 + .32 * tone + .25 * b); c = tuple(v * (.74 + .30 * fold + .10 * n) * (1.05 - .20 * t) for v in c); tr = tuple(v * .45 for v in c)
            else:
                c = mix((78, 95, 38), (118, 132, 60), .45 + .22 * tone + .22 * b + .15 * t); c = tuple(v * (.80 + .24 * fold + .07 * n) for v in c)
                c = mix(c, (156, 160, 86), rib * .45); c = mix(c, (150, 138, 82), smooth(.90, 1, t) * .4); c = mix(c, (150, 128, 62), 1 - smooth(8, 34, d)); tr = mix((104, 122, 26), (130, 140, 40), rib)
            return c, al, tr, fold * cell * .55
        return f
    fill(FAN, fan(False)); fill(DEAD, fan(True))

    # Feather frond, base at the left: leaflets slant forward from a pale midrib.
    W, H = FROND[2], FROND[3] - FROND[1]; M = 38; leaf = [[(r.uniform(.86, 1.04), r.uniform(-1, 1)) for _ in range(M + 40)] for _ in (0, 1)]
    def frond(x, y):
        v = (y - H / 2) / (H / 2); s = 0 if v < 0 else 1; d = abs(v); u = x / W; root = u - d * (.075 + .045 * u) - d * d * .02
        q = root * M; k = int(math.floor(q)); al = 0; fold = 0; tone = 0
        if 1 <= k < M:
            lng, tone = leaf[s][k]; ru = (k + .5) / M; reach = lng * (.25 + .75 * smooth(.0, .28, ru)) * (1 - .86 * smooth(.45, 1.04, ru)); t = d / reach
            if t < 1:
                w = abs(q - k - .5) * 2; fold = 1 - w; al = clamp((.44 * (1 - t ** 1.8) * (.6 + .4 * smooth(0, .18, t)) - w) * W / M / 2 + .5)
        rib = 3.4 - 2.2 * u; rd = abs(y - H / 2); n = fine(u * 2, y / 512); b = broad(u * 2, y / 512)
        c = mix((68, 88, 34), (112, 128, 54), .5 + .22 * tone + .2 * b); c = tuple(p * (.82 + .22 * fold + .06 * n) for p in c); c = mix(c, (140, 140, 74), smooth(.7, 1, d) * .2); tr = (96, 112, 30)
        if rd < rib + 1 and x < W - 14: c = mix(c, (150, 146, 78), clamp(rib + 1 - rd)); al = max(al, clamp(rib + 1 - rd)); tr = (30, 34, 10)
        return c, al, tr, fold * 3
    fill(FROND, frond)

    # Paddle leaf (bird of paradise), base at the left, a few wind splits.
    W2, H2 = 512, PADDLE[3] - PADDLE[1]; splits = [(r.uniform(.25, .85), r.choice((-1, 1)), r.uniform(.35, .75)) for _ in range(7)]
    def paddle(x, y):
        u = x / W2; v = (y - H2 / 2) / (H2 / 2); d = abs(v); half = .95 * math.sin(math.pi * clamp(u * .97 + .015) ** .82) ** .62; al = clamp((half - d) * H2 / 2 + .5)
        for su, side, depth in splits:
            if v * side > 0 and d > half * depth: al = min(al, clamp(abs(u - su - (d - .5) * .06) * W2 - (d - half * depth) * 9))
        vein = .5 + .5 * math.cos((u - d * .10) * W2 * .62); b = broad(u, y / 512); n = fine(u, y / 512); rib = clamp(3.6 - 2 * u - abs(y - H2 / 2))
        c = tuple(p * (.90 + .10 * vein + .05 * n) for p in mix((52, 84, 40), (88, 118, 58), .5 + .4 * b)); c = mix(c, (150, 156, 92), rib)
        return c, al, mix((110, 146, 40), (30, 40, 10), rib), vein * .7 - rib
    fill(PADDLE, paddle)

    # Agave leaf, base at the left: opaque grey-green with a pale toothed margin; the geometry gives the outline.
    H3 = AGAVE[3] - AGAVE[1]
    def agave(x, y):
        u = x / 512; d = abs(y - H3 / 2) / (H3 / 2); b = broad(u, y / 512); n = fine(u, y / 512); c = mix((92, 116, 98), (132, 152, 130), .5 + .35 * b + .10 * n); c = mix(c, (176, 182, 146), smooth(.80, .90, d) * .7)
        c = mix(c, (92, 62, 42), smooth(.90, .97, d) * (.5 + .5 * math.cos(x * .42))); c = mix(c, (70, 48, 36), smooth(.95, .985, u)); c = mix(c, (172, 180, 150), 1 - smooth(0, .12, u))
        return c, 1, (8, 11, 7), -d * 5
    fill(AGAVE, agave)

    # Leaf stalk: orange-brown at the trunk to yellow-green at the blade.
    def stalk(x, y): u = x / 512; n = fine(u, y / 512); return tuple(p * (1 + .08 * n) for p in mix((140, 98, 54), (132, 144, 66), smooth(.05, .6, u))), 1, (12, 14, 5), 0
    fill(STALK, stalk)

    # Bird of paradise flower, side view: stem from the bottom, beak to the right, orange sepals and a blue tongue above.
    def spear(px, py, ax, ay, bx, by, w, sharp=1.0):
        lx, ly = bx - ax, by - ay; L = lx * lx + ly * ly; t = ((px - ax) * lx + (py - ay) * ly) / L
        if t < 0 or t > 1: return 0, t
        return clamp(w * max(0, math.sin(math.pi * t ** .7)) ** sharp + .5 - abs((px - ax) * ly - (py - ay) * lx) / math.sqrt(L)), t
    def flower(x, y):
        c, al, tr = (214, 116, 26), 0, (0, 0, 0); n = fine(x / 512, y / 512)
        for bx, by, w in ((34, 78, 11), (78, 18, 13), (128, 8, 13), (176, 26, 12), (112, 40, 11)):
            a, t = spear(x, y, 94, 158, bx, by, w)
            if a > al: al = a; c = tuple(p * (1 + .10 * n) for p in mix((206, 84, 18), (238, 150, 36), t)); tr = (190, 90, 14)
        a, t = spear(x, y, 100, 156, 204, 84, 6)
        if a > .3: al = max(al, a); c = (44, 58, 148); tr = (10, 14, 50)
        a, t = spear(x, y, 52, 172, 250, 146, 12, .7)
        if a > .3: al = max(al, a); c = mix((86, 112, 62), (142, 66, 58), smooth(.2, .8, t)); tr = (20, 20, 8)
        if y > 164: a = clamp(5.5 - abs(x - 56 - 24 * smooth(256, 164, y) * 0 - 10 * (1 - (y - 164) / 92))); al = max(al, a); c = mix(c, (92, 118, 58), a)
        return c, al, tr, 0
    fill(FLOWER, flower)
    def husk(x, y): n = fine(x / 200, y / 900); return tuple(p * (1 + .12 * n) for p in mix((118, 122, 48), (128, 92, 50), smooth(-.3, .5, broad(x / 256, y / 256)))), 1, (0, 0, 0), 0
    fill(HUSK, husk)

    # Beach shrub: a rosette of thick spoon-shaped leaves seen from above.
    spoons = [(k * GOLD, (.98 if k < 9 else .60) * r.uniform(.86, 1), r.uniform(-1, 1)) for k in range(14)]
    def rosette(x, y):
        dx, dy = (x - 68) / 68, (y - 68) / 68; out = ((46, 62, 32), 0, (0, 0, 0), 0)
        for k, (a, lng, tone) in enumerate(spoons):
            u = (dx * math.cos(a) + dy * math.sin(a)) / lng; v = abs(-dx * math.sin(a) + dy * math.cos(a))
            if 0 < u < 1:
                w = .135 * lng * (u ** .8) * (1 - u ** 7) ** .5; al = clamp((w - v) * 68 + .5)
                if al > .5 or al > out[1]: c = mix((50, 70, 36), (88, 108, 56), .5 + .4 * tone); c = tuple(q * (.40 + .62 * u) * (1.0 if k < 9 else 1.15) for q in c); out = (mix(c, (124, 136, 84), clamp(1.4 - v * 68) * .4), al, (20, 26, 7), (w - v) * 12)
        return out
    fill(ROSETTE, rosette)
    # The blades of the dune grass are cut by geometry, not by alpha: this strip is opaque, root at the bottom, tone changing from side to side.
    def grass(x, y):
        h = 1 - y / 276; tone = .5 + .5 * math.sin(x * .19) * math.cos(x * .043 + 1); n = fine(x / 100, y / 1200); k = mix(mix((48, 56, 32), (66, 72, 42), tone), mix((86, 98, 62), (126, 122, 80), tone), smooth(.02, .55, h)); k = mix(k, (150, 136, 94), smooth(.55, 1, h) * (.35 + .5 * tone))
        return tuple(p * (1 + .10 * n) for p in k), 1, (14, 16, 5), 0
    fill(GRASS, grass)

    nor = bytearray()
    for y in range(S):
        for x in range(S):
            o = y * S + x; H = lambda q: height[q] if alpha[q] > 127 else height[o]; dx = H(o + 1 if x < S - 1 else o) - H(o - 1 if x else o); dy = H(o + S if y < S - 1 else o) - H(o - S if y else o)
            if alpha[o] < 128: dx = dy = 0
            nx, ny = clamp(-dx * .35, -.8, .8), clamp(dy * .35, -.8, .8); l = math.sqrt(nx * nx + ny * ny + 1); nor += bytes((int((nx / l * .5 + .5) * 255), int((ny / l * .5 + .5) * 255), int((1 / l * .5 + .5) * 255)))
    png(TEX / "palm_leaf_color.png", S, S, 3, bytes(v for c in col for v in c)); png(TEX / "palm_leaf_trans.png", S, S, 1, alpha)
    png(TEX / "palm_leaf_through.png", S, S, 3, bytes(v for c in through for v in c)); png(TEX / "palm_leaf_normal.png", S, S, 3, nor)


def bark(name, seed, base, light, rings, crack):
    """Repeats in both directions; u goes round the trunk, v up it."""
    W, H = 256, 512; a, b, c, g = Noise(4, 5, seed), Noise(26, 9, seed + 1), Noise(64, 90, seed + 2), Noise(7, 40, seed + 3); hgt = [0.0] * (W * H); col = bytearray(); nor = bytearray()
    for y in range(H):
        for x in range(W):
            u, v = x / W, y / H; ph = (v * rings + .10 * a(u, v) + .05 * g(u, v)) % 1; ring = smooth(0, .16, ph) * (1 - .35 * ph); fis = smooth(.15, .75, b(u, v) + .35 * c(u, v)) * crack; hgt[y * W + x] = ring * 1.5 - fis * 2.4 + c(u, v) * .55
            t = clamp(.40 + .25 * a(u, v) + .22 * c(u, v) + .30 * (ring - .6) - .55 * fis); col += bytes(int(clamp(q, 0, 255)) for q in mix(base, light, t))
    for y in range(H):
        for x in range(W):
            dx = hgt[y * W + (x + 1) % W] - hgt[y * W + (x - 1) % W]; dy = hgt[((y + 1) % H) * W + x] - hgt[((y - 1) % H) * W + x]; nx, ny = -dx * .6, dy * .6; l = math.sqrt(nx * nx + ny * ny + 1)
            nor += bytes((int((nx / l * .5 + .5) * 255), int((ny / l * .5 + .5) * 255), int((1 / l * .5 + .5) * 255)))
    png(TEX / f"{name}_color.png", W, H, 3, col); png(TEX / f"{name}_normal.png", W, H, 3, nor)


SWAY = '\tg_flSwayStrength "14.000"\n\tg_flSwaySpeed "0.700"\n'
def materials():
    P = "materials/ironvale_palms/"
    (TEX / "palm_leaf.vmat").write_text(f'''// Generated by tools/make_palm.py

Layer0
{{
	shader "shaders/foliage.shader"

	F_ALPHA_TEST 1
	F_RENDER_BACKFACES 1
	F_TRANSMISSIVE 1
	F_FOLIAGE_ANIMATION 2

	TextureColor "{P}palm_leaf_color.png"
	TextureTranslucency "{P}palm_leaf_trans.png"
	TextureNormal "{P}palm_leaf_normal.png"
	TextureRoughness "[0.820000 0.820000 0.820000 0.000000]"
	TextureTransmissiveColor "{P}palm_leaf_through.png"
	g_flAlphaTestReference "0.380"
	g_flAlphaDistanceStart "1500.000"
	g_flAlphaDistanceEnd "9000.000"
	g_flTransmissionScale "0.700"
	g_flWrapAmount "0.500"
	g_flWrapStrength "0.350"
	g_flNormalVariation "0.000"
	g_flMinRoughness "0.500"
{SWAY}}}
''', "utf-8")
    for n in ("palm_bark_fan", "palm_bark_coco"):
        (TEX / f"{n}.vmat").write_text(f'''// Generated by tools/make_palm.py

Layer0
{{
	shader "shaders/foliage.shader"

	F_FOLIAGE_ANIMATION 2

	TextureColor "{P}{n}_color.png"
	TextureNormal "{P}{n}_normal.png"
	TextureRoughness "[0.880000 0.880000 0.880000 0.000000]"
	g_flNormalVariation "0.000"
{SWAY}}}
''', "utf-8")


def litter(w=512, h=256):
    """Mulch that thins out into sand: a soft stain with chips in it, solid at the bottom edge and gone at the top. Repeats sideways; 2 m wide."""
    r = random.Random(41); col = []; alpha = bytearray(w * h); broad, fine = Noise(7, 5, 42), Noise(90, 45, 43)
    for y in range(h):
        for x in range(w):
            v = (y + .5) / h; b = broad(x / w, v); f = fine(x / w, v); col.append(tuple(int(clamp(k * (1 + .16 * f), 0, 255)) for k in (112, 90, 66))); alpha[y * w + x] = int(255 * clamp(smooth(.22, 1.0, v + b * .16) * (1 + .5 * f)) * smooth(.0, .15, v))
    for _ in range(900):
        v = 1 - r.random() ** 2.1 * .97; cy = v * h; cx = r.uniform(0, w); a = r.uniform(0, math.pi); lng = r.uniform(3, 10) * (.55 + .45 * v); wid = r.uniform(1.0, 2.6); base = mix((84, 64, 46), (150, 126, 94), r.random() ** 1.3); c, s = math.cos(a), math.sin(a); R = int(lng) + 2
        for y in range(max(4, int(cy) - R), min(h, int(cy) + R + 1)):
            for x in range(int(cx) - R, int(cx) + R + 1):
                dx, dy = x - cx, y - cy; p, q = dx * c + dy * s, -dx * s + dy * c
                if (p / lng) ** 2 + (q / wid) ** 2 < 1: o = y * w + x % w; col[o] = tuple(int(clamp(k * (1.05 - .22 * (q / wid + 1) / 2), 0, 255)) for k in base); alpha[o] = max(alpha[o], int(255 * min(1, .25 + v)))
    png(TEX / "bed_litter_color.png", w, h, 3, bytes(k for p in col for k in p)); png(TEX / "bed_litter_trans.png", w, h, 1, alpha)
    (TEX / "bed_litter.vmat").write_text("""// Generated by tools/make_palm.py

Layer0
{
	shader "shaders/complex.shader"

	F_TRANSLUCENT 1

	TextureColor "materials/ironvale_palms/bed_litter_color.png"
	TextureTranslucency "materials/ironvale_palms/bed_litter_trans.png"
	TextureRoughness "[0.920000 0.920000 0.920000 0.000000]"
	g_flMetalness "0.000"
}
""", "utf-8")


# ---------------------------------------------------------------- geometry
add = lambda a, b: (a[0] + b[0], a[1] + b[1], a[2] + b[2]); sub = lambda a, b: (a[0] - b[0], a[1] - b[1], a[2] - b[2]); mul = lambda a, k: (a[0] * k, a[1] * k, a[2] * k)
dot = lambda a, b: a[0] * b[0] + a[1] * b[1] + a[2] * b[2]; cross = lambda a, b: (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])
def unit(a): l = math.sqrt(dot(a, a)) or 1; return mul(a, 1 / l)
def uv(box, x, y): return ((box[0] + x * (box[2] - box[0])) / S, (box[1] + y * (box[3] - box[1])) / S)
LEAF, FANBARK, COCOBARK = (f"materials/ironvale_palms/{n}.vmat" for n in ("palm_leaf", "palm_bark_fan", "palm_bark_coco"))


class Mesh:
    def __init__(self, name): self.name = name; self.faces, self.mats = [], []
    def face(self, m, pts, nor, tex):
        """pts anticlockwise seen from the front. Repeated corners are dropped, quads become triangles."""
        c = [(tuple(round(k * U, 3) for k in p), n, t) for p, n, t in zip(pts, nor, tex)]; c = [q for i, q in enumerate(c) if q[0] != c[i - 1][0]]
        if len(c) < 3: return
        if m not in self.mats: self.mats.append(m)
        for t in ([c] if len(c) == 3 else [[c[0], c[1], c[2]], [c[0], c[2], c[3]]]):
            a, b, d = (q[0] for q in t); n = cross(sub(b, a), sub(d, a))
            if dot(n, n) > 1e-6: self.faces.append((self.mats.index(m), t))


def trunk(m, mat, line, radius, sides, tile):
    """Tube along `line` (points) with a radius per point."""
    at = 0; rings = []
    for i, p in enumerate(line):
        d = unit(sub(line[min(i + 1, len(line) - 1)], line[max(i - 1, 0)])); s = unit(cross((0, 1, 0), d)); w = cross(d, s); at += math.dist(p, line[i - 1]) if i else 0; row = []
        for k in range(sides + 1): a = math.tau * (k % sides) / sides; n = add(mul(s, math.cos(a)), mul(w, math.sin(a))); row.append((add(p, mul(n, radius[i])), n, (k / sides * 2, -at / tile)))
        rings.append(row)
    for lo, hi in zip(rings, rings[1:]):
        for k in range(sides): q = (lo[k], lo[k + 1], hi[k + 1], hi[k]); m.face(mat, [v[0] for v in q], [v[1] for v in q], [v[2] for v in q])


def round_normal(p, core, up, k):
    """Leaf normals lean outwards from the crown centre, so that the crown is shaded as one soft mass and not as loose cards."""
    return unit(add(mul(unit(sub(p, core)), k), mul(up, 1 - k)))


def stalk(m, a, b, w0, w1, core):
    f = unit(sub(b, a)); s = unit(cross(f, (0, 0, 1))); n = cross(s, f); lo = uv(STALK, .02, .5); hi = uv(STALK, .98, .5)
    m.face(LEAF, [add(a, mul(s, w0)), add(b, mul(s, w1)), sub(b, mul(s, w1)), sub(a, mul(s, w0))], [round_normal(p, core, n, .5) for p in (a, b, b, a)], [(lo[0], lo[1] + .008), (hi[0], hi[1] + .008), (hi[0], hi[1] - .008), (lo[0], lo[1] - .008)])


def fan_leaf(m, hub, f, n, size, core, box, sectors, droop, cup, shade=.55):
    """Palmate blade as a folded, drooping polar mesh. f points along the stalk, n is the upper side."""
    s = unit(cross(f, n)); n = cross(s, f); span = math.radians(292); two = sectors > 3; rad = (0, .56, 1) if two else (0, 1)
    def P(i, r):
        a = (i / sectors - .5) * span; d = r * 1.02 * (1 - .32 * (abs(a) / (span / 2)) ** 2.2); x, y = math.sin(a) * d, math.cos(a) * d
        ridge = (.07 if i % 2 else -.03) * r if two else 0; lift = cup * abs(math.sin(a)) * d * .6 + ridge; q = add(hub, mul(add(add(mul(s, x), mul(f, y)), mul(n, lift)), size)); q = (q[0], q[1], q[2] - droop * size * d * d)
        return q, uv(box, (256 + x * 306) / 512, (318 - y * 306) / 512)
    for i in range(sectors):
        for r0, r1 in zip(rad, rad[1:]): q = [P(i, r0), P(i + 1, r0), P(i + 1, r1), P(i, r1)]; m.face(LEAF, [v[0] for v in q], [round_normal(v[0], core, n, shade) for v in q], [v[1] for v in q])


def spine(root, yaw, pitch, length, sag, steps):
    """Curve that starts at `pitch` and bends down by `sag` radians along its length, more towards the tip."""
    p = root; out = [p]; h = (math.cos(yaw), math.sin(yaw), 0)
    for i in range(steps): t = (i + .5) / steps; e = max(pitch - sag * t ** 1.35, -1.5); p = add(p, mul(add(mul(h, math.cos(e)), (0, 0, math.sin(e))), length / steps)); out.append(p)
    return out


def ribbon(m, line, box, half, fold, core, yaw, shade=.45, roll=0.0):
    """Leaf along a curve: two halves folded down (fold > 0) or up from the midrib. half(t) is the half width."""
    side = (-math.sin(yaw), math.cos(yaw), 0); rows = []; k = len(line) - 1
    for i, p in enumerate(line):
        d = unit(sub(line[min(i + 1, k)], line[max(i - 1, 0)])); n = cross(d, side); w = half(i / k); sd = add(mul(side, math.cos(roll)), mul(n, math.sin(roll))); nn = cross(d, sd); c, s = math.cos(fold), math.sin(fold)
        rows.append((p, sub(add(p, mul(sd, w * c)), mul(nn, w * s)), sub(sub(p, mul(sd, w * c)), mul(nn, w * s)), nn, i / k, sd))
    for a, b in zip(rows, rows[1:]):
        for sg, j, v in ((1, 1, .008), (-1, 2, .992)):
            q = [(a, 0, .5), (b, 0, .5), (b, j, v), (a, j, v)]; q = q if sg > 0 else q[::-1]
            m.face(LEAF, [e[0][e[1]] for e in q], [round_normal(e[0][e[1]], core, unit(add(e[0][3], mul(e[0][5], sg * math.sin(fold) * .6))), shade) for e in q], [uv(box, .002 + .996 * e[0][4], e[2]) for e in q])



def fan_palm(name, height, seed, leaves, skirt, skirt_len, bend, thin):
    top_r, base_r = .135 * thin, .31 * thin
    def axis(z): t = z / height; return (bend * math.sin(t * math.pi * .55) * t, bend * .35 * math.sin(t * math.pi * 1.3), z)
    out = []
    for lod, (steps, sides, sect) in enumerate(((11, 9, 8), (6, 6, 3), (3, 4, 2))):
        r = random.Random(seed); m = Mesh(f"{name}_lod{lod}"); zs = ([-.35, 0, .35, 1.0] if lod == 0 else [-.35, 1.0]) + [1.0 + (height - 1.0) * (i + 1) / steps for i in range(steps)]
        rad = [top_r + .05 * (1 - z / height) + (base_r - top_r - .05) * math.exp(-max(z, 0) / .55) for z in zs]; trunk(m, FANBARK, [axis(z) for z in zs], rad, sides, 1.5)
        head = axis(height); core = (head[0], head[1], height - .35); every = (1, 1, 3)[lod]; grow = (1, 1.04, 1.5)[lod]
        for i in range(leaves):
            t = (i + .5) / leaves; yaw = i * GOLD + r.uniform(-.22, .22); pitch = math.radians(84 - 132 * t ** .95 + r.uniform(-9, 9)); stem = r.uniform(1.0, 1.4) * (.60 + .40 * smooth(0, .25, t)); size = r.uniform(.82, 1.0) * (.72 + .28 * smooth(0, .2, t)); jit = r.uniform(-.35, .35); dr = r.uniform(.38, .62)
            if i % every: continue
            base = add(axis(height - .55 * t), (math.cos(yaw) * .10, math.sin(yaw) * .10, 0)); line = spine(base, yaw, pitch, stem, .30, 2); f = unit(add(unit(sub(line[2], line[1])), (0, 0, -.22 * t)))
            side = (math.sin(yaw), -math.cos(yaw), 0); up = cross(side, f); up = add(mul(up, math.cos(jit)), mul(side, math.sin(jit)))
            if lod == 0: stalk(m, line[0], line[1], .034, .022, core); stalk(m, line[1], line[2], .022, .014, core)
            elif lod == 1: stalk(m, line[0], line[2], .034, .018, core)
            fan_leaf(m, line[2], f, up, size * grow, core, FAN, sect, dr * (.6 + .6 * t), .35)
        # thatch of dead leaves folded down against the trunk
        for i in range(skirt):
            t = (i + .5) / skirt; yaw = i * GOLD + r.uniform(-.3, .3); z = height - .42 - skirt_len * t; gap = (.36 - .17 * t) * r.uniform(.85, 1.15); size = r.uniform(.62, .90); lean = r.uniform(-.35, .35); tilt = math.radians(r.uniform(66, 88) - 22 * (1 - t) ** 3)
            if i % (1, 2, 4)[lod]: continue
            size *= (1, 1.25, 1.7)[lod]; c = axis(z); h = (math.cos(yaw), math.sin(yaw), 0); hub = add(c, mul(h, gap)); f = add(mul(h, math.cos(tilt)), (0, 0, -math.sin(tilt))); s = (-h[1], h[0], 0); f = unit(add(f, mul(s, lean))); n = cross(f, s)
            if dot(n, h) < 0: n = mul(n, -1)
            fan_leaf(m, hub, f, n, size, (c[0], c[1], z - .3), DEAD, (4, 2, 2)[lod], .0, -.95, .7)
            if lod == 0 and i % 2 == 0: stalk(m, add(axis(z + .35), mul(h, top_r * .8)), hub, .03, .02, c)
        out.append(m)
    write(name, out, [(axis(height * a), axis(height * (a + .25)), top_r + .05) for a in (0, .25, .5, .75)], (0, 150, 520))


def coco_palm(name, height, seed, leaves):
    lean = 3.1
    def axis(z): t = z / height; return (lean * (1 - (1 - t) ** 1.9) if t > 0 else t * lean * 1.9, .35 * math.sin(max(t, 0) * 2.6), z)
    out = []
    for lod, (steps, sides, seg) in enumerate(((12, 9, 7), (6, 6, 4), (3, 4, 2))):
        r = random.Random(seed); m = Mesh(f"{name}_lod{lod}"); zs = ([-.4, 0, .3, .8] if lod == 0 else [-.4, .8]) + [.8 + (height - .8) * (i + 1) / steps for i in range(steps)]
        rad = [.13 + .05 * (1 - z / height) + .15 * math.exp(-max(z, 0) / .40) for z in zs]; trunk(m, COCOBARK, [axis(z) for z in zs], rad, sides, 1.25); head = axis(height); core = add(head, (0, 0, -.8)); wide = (.84, .87, 1.0)[lod]
        for i in range(leaves):
            t = (i + .5) / leaves; yaw = i * GOLD + r.uniform(-.2, .2); pitch = math.radians(82 - 118 * t ** 1.0 + r.uniform(-6, 6)); length = r.uniform(3.9, 4.8) * (.62 + .38 * smooth(0, .22, t)); sag = r.uniform(1.05, 1.45) * (.75 + .25 * t); roll = r.uniform(-.35, .35); fold = r.uniform(.45, .80) + .35 * t
            if i % (1, 1, 2)[lod]: continue
            line = spine(add(axis(height - .3 * t), (math.cos(yaw) * .1, math.sin(yaw) * .1, 0)), yaw, pitch, length, sag, seg); ribbon(m, line, FROND, lambda q: wide, fold, core, yaw, .45, roll)
        if lod < 2:
            for i in range(7): a = i * GOLD; nut(m, add(head, (math.cos(a) * .26, math.sin(a) * .26, -.42 - .06 * (i % 3))), .125, lod)
        out.append(m)
    write(name, out, [(axis(height * a), axis(height * (a + .25)), .19) for a in (0, .25, .5, .75)], (0, 170, 560))


def nut(m, c, r, lod):
    ring = 6 if lod == 0 else 4; rows = [(0, 1.15), (.85, .55), (.85, -.55), (0, -1.05)] if lod == 0 else [(0, 1.1), (1, 0), (0, -1.1)]
    def P(row, k): a = math.tau * (k % ring) / ring; q = (math.cos(a) * row[0], math.sin(a) * row[0], row[1]); return add(c, mul(q, r)), unit(q), uv(HUSK, .1 + .8 * k / ring, .5 - .35 * row[1])
    for hi, lo in zip(rows, rows[1:]):
        for k in range(ring): q = [P(lo, k), P(lo, k + 1), P(hi, k + 1), P(hi, k)]; m.face(LEAF, [v[0] for v in q], [v[1] for v in q], [v[2] for v in q])


def agave(name, seed):
    out = []
    for lod, seg in enumerate((5, 3, 2)):
        r = random.Random(seed); m = Mesh(f"{name}_lod{lod}"); n = 34; big = .075 * (1, 1, 1.5)[lod]
        for i in range(n):
            t = (i + .5) / n; yaw = i * GOLD + r.uniform(-.12, .12); pitch = math.radians(84 - 72 * t ** .85 + r.uniform(-4, 4)); length = (.34 + .42 * smooth(0, .6, t)) * r.uniform(.92, 1.08)
            if i % (1, 1, 2)[lod]: continue
            line = spine((math.cos(yaw) * .05, math.sin(yaw) * .05, .02 + .10 * (1 - t)), yaw, pitch, length, -.28 + .35 * t, seg)
            ribbon(m, line, AGAVE, lambda q: big * (.62 + 1.5 * q - q * q) * (1 - q ** 3.2) + .001, -.42, (0, 0, -.15), yaw, .35)
        out.append(m)
    write(name, out, [((0, 0, .1), (0, 0, .22), .28)], (0, 70, 220))


def bird(name, seed):
    out = []
    for lod, seg in enumerate((4, 3, 2)):
        r = random.Random(seed); m = Mesh(f"{name}_lod{lod}"); core = (0, 0, .35); n = 40; grow = (1, 1, 1.5)[lod]
        for i in range(n):
            t = (i + .5) / n; yaw = i * GOLD + r.uniform(-.3, .3); pitch = math.radians(86 - 40 * t + r.uniform(-5, 5)); stem = r.uniform(.55, .95) * (1 - .30 * t); length = r.uniform(.42, .60); fold = r.uniform(-.55, -.2); roll = r.uniform(-.5, .5); o = r.uniform(.04, .30); w = r.uniform(.095, .13) * grow; sag = r.uniform(.5, 1.0)
            if i % (1, 1, 2)[lod]: continue
            line = spine((math.cos(yaw) * o, math.sin(yaw) * o, -.05), yaw, pitch, stem, .12, 1)
            if lod < 2: stalk(m, line[0], line[1], .013, .009, core)
            ribbon(m, spine(line[1], yaw, pitch - .15, length, sag, seg), PADDLE, lambda q: w, fold, core, yaw, .4, roll)
        for i in range(9):
            yaw = i * 2.1 + r.uniform(-.4, .4); o = r.uniform(.10, .42); z = r.uniform(.95, 1.28); a = (math.cos(yaw) * o * .6, math.sin(yaw) * o * .6, 0); b = (math.cos(yaw) * o, math.sin(yaw) * o, z)
            if lod == 2 and i % 2: continue
            if lod < 2: stalk(m, a, b, .010, .008, core)
            for turn in (0, 1) if lod == 0 else (0,):  # two crossed views of the flower head
                h = (math.cos(yaw + turn * .7), math.sin(yaw + turn * .7), 0); k = .30; q = [add(b, add(mul(h, x * k), (0, 0, y * k))) for x, y in ((-.22, -.05), (.78, -.05), (.78, .95), (-.22, .95))]
                m.face(LEAF, q, [unit((h[1] * .5, -h[0] * .5, .8))] * 4, [uv(FLOWER, x, y) for x, y in ((0, 1), (1, 1), (1, 0), (0, 0))])
        out.append(m)
    write(name, out, [], (0, 80, 260))


def naupaka(name, seed):
    out = []
    for lod, every in enumerate((1, 2, 5)):
        r = random.Random(seed); m = Mesh(f"{name}_lod{lod}"); n = 170; bumps = [(r.uniform(-.45, .45), r.uniform(-.45, .45), r.uniform(.42, .62)) for _ in range(6)]
        for i in range(n):
            bx, by, br = bumps[i % 6]; z = 1 - (i + .5) / n * 1.18; a = i * GOLD; q = math.sqrt(max(0, 1 - z * z)); d = unit((math.cos(a) * q, math.sin(a) * q, z * .9 + .25)); p = (bx + d[0] * br, by + d[1] * br, .16 + br * 1.2 * z); s = r.uniform(.12, .19) * (1, 1.45, 2.3)[lod]; d = unit(add(d, (r.uniform(-.45, .45), r.uniform(-.45, .45), r.uniform(-.2, .4)))); spin = r.uniform(0, 6.28)
            if i % every: continue
            e = unit(cross(d, (math.cos(spin), math.sin(spin), .3))); g = cross(d, e); c = [add(p, add(mul(e, x * s), mul(g, y * s))) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
            c = [(v[0], v[1], max(v[2], -.05)) for v in c]; m.face(LEAF, c, [round_normal(v, (0, 0, -.1), d, .5) for v in c], [uv(ROSETTE, x, y) for x, y in ((0, 0), (1, 0), (1, 1), (0, 1))])
        out.append(m)
    write(name, out, [], (0, 80, 260))


def dune_grass(name, seed):
    """A loose tuft of single arching blades, each a tapering strip of its own, so that gaps stay open at any distance."""
    out = []
    for lod, (every, seg, wide) in enumerate(((1, 3, .012), (2, 2, .020), (5, 1, .036))):
        r = random.Random(seed); m = Mesh(f"{name}_lod{lod}")
        for i in range(44):
            t = (i + .5) / 44; yaw = i * GOLD + r.uniform(-.35, .35); o = r.uniform(.01, .10) + .06 * t; pitch = math.radians(87 - 34 * t + r.uniform(-7, 7)); length = r.uniform(.62, .96) * (1 - .22 * t); sag = r.uniform(.35, 1.15) * (.5 + .7 * t); w = wide * r.uniform(.75, 1.2); tu = r.uniform(.08, .92); twist = r.uniform(-.9, .9)
            if i % every: continue
            line = spine((math.cos(yaw) * o, math.sin(yaw) * o, -.05), yaw, pitch, length, sag, seg); s = (-math.sin(yaw + twist), math.cos(yaw + twist), 0); h = (math.cos(yaw), math.sin(yaw), 0)
            for k in range(seg):
                u0, u1 = k / seg, (k + 1) / seg; w0, w1 = w * (1 - u0 ** 1.6), w * (1 - u1 ** 1.6); a, b = line[k], line[k + 1]; n0, n1 = (unit((h[0] * (.75 - .5 * u), h[1] * (.75 - .5 * u), .55 + .3 * u)) for u in (u0, u1))
                m.face(LEAF, [sub(a, mul(s, w0)), add(a, mul(s, w0)), add(b, mul(s, w1)), sub(b, mul(s, w1))], [n0, n0, n1, n1], [uv(GRASS, tu, 1 - (.04 + .92 * u)) for u in (u0, u0, u1, u1)])
        out.append(m)
    write(name, out, [], (0, 60, 200))


# ---------------------------------------------------------------- model files
def save(path, text):
    if not path.exists() or path.read_text("utf-8") != text: path.write_text(text, "utf-8")


def write(name, lods, capsules, switch):
    num = lambda v: "[ " + ", ".join(f"{c:.5f}" for c in v) + " ]"
    def mesh(m):
        corners = [c for _, t in m.faces for c in t]; faces = ",\n".join(f"{{ group_index = {g} vertices = [ {i * 3}, {i * 3 + 1}, {i * 3 + 2} ] }}" for i, (g, _) in enumerate(m.faces))
        return f'''{{ _class = "RenderPrimitiveMesh" name = "{m.name}" physics_hint = "None" mesh = {{
vertices_stream_data = {{ num_values = {len(corners)} streams = [ {{ name = "position" type = "position_3d" values = [ {", ".join(num(c[0]) for c in corners)} ] }}, ] }}
face_vertices_stream_data = {{ num_values = {len(corners)} streams = [ {{ name = "normal" type = "normal_3d" values = [ {", ".join(num(c[1]) for c in corners)} ] }}, {{ name = "texcoord" type = "texcoord_2d" values = [ {", ".join(num(c[2]) for c in corners)} ] }}, ] }}
face_groups = [ {", ".join(json.dumps(x) for x in m.mats)} ]
faces = [ {faces} ] }} }}'''
    shapes = "".join(f'{{ _class = "PhysicsShapeCapsule" parent_bone = "" surface_prop = "wood" collision_tags = "solid" radius = {r * U:.3f} point0 = {num(mul(a, U))} point1 = {num(mul(b, U))} }},\n' for a, b, r in capsules)
    groups = "".join(f'{{ _class = "LODGroup" switch_threshold = {s:.1f} meshes = [ "{m.name}", ] }},\n' for m, s in zip(lods, switch))
    physics = f'{{ _class = "PhysicsShapeList" children = [ {shapes} ] }},' if capsules else ""
    save(MDL / f"{name}.vmdl", f'''<!-- kv3 encoding:text:version{{e21c7f3c-8a33-41c5-9977-a76d3a32aa0d}} format:modeldoc30:version{{8c2d7a91-9c42-4bf0-883a-5a3b1762d4f1}} -->
{{ rootNode = {{ _class = "RootNode" children = [
{physics}
{{ _class = "RenderMeshList" children = [ {", ".join(mesh(m) for m in lods)}, ] }},
{{ _class = "LODGroupList" children = [ {groups} ] }},
]
model_archetype = "" primary_associated_entity = "" anim_graph_name = "" base_model_name = "" }} }}
''')
    print(name, "triangles per detail level:", [len(m.faces) for m in lods], "materials", len(lods[0].mats))


if __name__ == "__main__":
    if sys.argv[1:] == ["litter"]: litter(); sys.exit()
    if "models" not in sys.argv[1:]:
        leaf_sheet(); bark("palm_bark_fan", 11, (92, 80, 66), (158, 144, 124), 14, .8); bark("palm_bark_coco", 23, (112, 102, 88), (176, 166, 148), 9, .35)
    materials(); litter()
    fan_palm("palm_fan_tall", 16.4, 3, 46, 44, 2.5, .55, 1.0)
    fan_palm("palm_fan_mid", 9.4, 8, 44, 30, 1.3, .30, 1.08)
    coco_palm("palm_coco", 8.6, 4, 36)
    agave("agave", 6)
    bird("bird_of_paradise", 9)
    naupaka("naupaka", 12)
    dune_grass("dune_grass", 7)
