"""Parked cars of no known make: saloon, estate, hatchback, pickup, van. Run from tools:  python blender_run.py kit_cars.py [model ...]  then  python kit_plant_install.py car_saloon ...
Writes into .build/kit_plant/ like kit_plant.py. The shell is one smooth skin over cross sections: every station along the length has the same twelve points from the sill up to the
middle of the roof, so bonnet, wings, pillars and roof flow into each other; window glass, pillars and shut lines are places on that skin. Nose to -y, wheels on z 0.
Four materials: paint (tinted, with grime at the sills), parts (one picture for lamps, wheels, tyres, seats, trim), glass, and the number plate."""
import kit_core
from kit_core import *

OUT = ROOT / ".build" / "kit_plant"; OUT.mkdir(parents=True, exist_ok=True); kit_core.MDL = OUT
M["glass"] = "materials/sbox/glass/glass_a.vmat"; P_ = "materials/ironvale_kit/"; N = 1024


# ---------------------------------------------------------------- one picture for all cars, 1024 px. Left half: paint, white, to be tinted; v is the height over the ground / 2.3 m.
# Right half: 4 x 8 fields of 128 px.
def sheet_picture():
    c = np.full((N, N, 3), 238.0); r = np.full((N, N), 66.0); a, b, f = noise(N, 6, 6, 1), noise(N, 40, 40, 2), noise(N, 160, 160, 3); z = 2.3 * (1 - np.arange(N) / N)[:, None]
    grime = np.clip((.52 - z) / .34, 0, 1) ** 1.3 * (.70 + .25 * b + .15 * a); spots = np.clip((f - .35 - np.clip((z - .25) / .5, 0, 1)) * 2.2, 0, 1) * .5; g = np.clip(grime * .78 + spots * .40, 0, .8)[..., None]
    c = c * (1 + a * .012)[..., None] * (1 - g) + np.array([128, 112, 92]) * g; r = r + 150 * g[..., 0] + a * 8
    def cell(q, w, col, w2=1, h2=1, rough=140): x0, y0 = 512 + q * 128, w * 128; s = np.s_[y0:y0 + 128 * h2, x0:x0 + 128 * w2]; c[s] = col; r[s] = rough; return s
    def field(w2, h2): y, x = np.mgrid[0:128 * h2, 0:128 * w2]; return (x + .5) / (128 * w2), (y + .5) / (128 * h2)
    n1 = noise(128, 24, 24, 9)[..., None]; cell(0, 0, 34 + n1 * 5, rough=170); cell(1, 0, 52 + noise(128, 60, 60, 10)[..., None] * 9, rough=225); s = cell(2, 0, 0, rough=48); x, y = field(1, 1); c[s] = (150 + 70 * np.cos(y * 7) - 60 * np.exp(-((y - .55) / .09) ** 2))[..., None]; cell(3, 0, 13, rough=230)
    # wheels: a five-spoked alloy and a pressed steel wheel with cap
    x, y = field(2, 2); X, Y = x * 2 - 1, y * 2 - 1; R = np.hypot(X, Y); A = np.arctan2(Y, X)
    for q, kind in ((0, 0), (2, 1)):
        s = cell(q, 1, 0, 2, 2, 90)
        if kind == 0: spoke = np.abs(((A / (2 * math.pi / 5) + .5) % 1) - .5) * (2 * math.pi / 5) * np.maximum(R, .15); m = ((spoke < .135 - .03 * R) & (R < .86)) | (R > .80) | (R < .24); v = np.where(m, 172 - 30 * R + 26 * np.cos(A - 1.2) - 60 * (np.abs(spoke - .115 + .03 * R) < .015) * (R < .8), 30 + 24 * R)
        else: hole = (np.abs(((A / (2 * math.pi / 10) + .5) % 1) - .5) < .22) & (R > .60) & (R < .74); v = np.where(hole, 18, 150 - 34 * np.cos(R * 9) + 14 * np.cos(A - 1.2)); v = np.where(R < .34, 190 - 60 * R + 10 * np.cos(A), v); v = np.where(np.abs(R - .36) < .02, 60, v)
        v = np.where((np.hypot(X, Y) < .055), 60, v); [None for _ in ()]
        for i in range(5): an = i * 2 * math.pi / 5 + .63; v = np.where(np.hypot(X - math.cos(an) * .15, Y - math.sin(an) * .15) < .028, 54, v)
        c[s] = np.dstack([v, v, v * 1.01]) * (1 - .22 * np.clip(noise(256, 9, 9, 20 + q), 0, 1))[..., None]
    # head lamp and tail lamp, both with the outer end to the right
    x, y = field(2, 1); s = cell(0, 3, 0, 2, 1, 34); v = 150 + 46 * np.cos(x * 80) * (x < .70) + 40 * y
    for cx, rr in ((.24, .19), (.54, .16)): d = np.hypot((x - cx) * 2, y - .5); v = np.where(d < rr * 2, 205 - 150 * np.abs(d / (rr * 2) - .55), v); v = np.where(d < .07, 250, v); v = np.where(np.abs(d - rr * 2) < .03, 60, v)
    q = np.dstack([v, v, v * 1.02]); am = x > .78; q[am] = np.dstack([200 + 20 * np.cos(x * 90), 112 + 18 * np.cos(x * 90), 0 * x + 34])[am]; e = np.minimum(np.minimum(x * 2, 2 - x * 2), np.minimum(y, 1 - y)); q[e < .05] = 40; c[s] = q
    s = cell(2, 3, 0, 2, 1, 44); rib = 1 + .10 * np.cos(y * 60) + .08 * np.cos(x * 90); q = np.dstack([150 * rib, 16 * rib, 18 * rib]); k = (x > .30) & (x < .48); q[k] = (np.dstack([206 * rib, 204 * rib, 198 * rib]))[k]; k = x > .74; q[k] = (np.dstack([196 * rib, 92 * rib, 20 * rib]))[k]
    q[(np.abs(x - .30) < .012) | (np.abs(x - .48) < .012) | (np.abs(x - .74) < .012) | (e < .05)] = 30; c[s] = q
    # grille, plate, tread, side wall
    s = cell(0, 4, 0, 2, 1, 90); v = np.where((y * 7) % 1 < .34, 92 + 40 * np.cos(y * 44), 14); v = np.where(np.abs((x * 9) % 1 - .5) > .47, 44, v); v = np.where(e < .06, 168, v); c[s] = v[..., None]
    cell(2, 4, (204, 118, 34), rough=50); cell(3, 4, (128, 18, 18), rough=50); s = cell(0, 5, 0, 2, 1, 80); q = np.full(x.shape + (3,), 214.0); q[(y > .10) & (y < .20)] = (40, 62, 104)
    F = {"7": "111001010010010", "K": "101101110101101", "4": "101101111001001", "2": "111001111100111", "L": "100100100100111", "9": "111101111001111"}
    for i, ch in enumerate("KL4 729"):
        if ch == " ": continue
        u, w = (x - .10 - i * .117) / .088, (y - .30) / .52; inside = (u >= 0) & (u < 1) & (w >= 0) & (w < 1); gx, gy = np.clip((u * 3).astype(int), 0, 2), np.clip((w * 5).astype(int), 0, 4); q[inside & (np.array([int(z_) for z_ in F[ch]])[gy * 3 + gx] == 1)] = (34, 38, 52)
    q[e < .03] = 120; c[s] = q; x, y = field(1, 1); s = cell(2, 5, 0, rough=215); c[s] = np.where((np.abs(((x * 5 + .35 * np.abs(((y * 6) % 1) - .5)) % 1) - .5) > .42) | (((y * 12 + x * 2) % 1 < .16) & (np.abs(x - .5) > .22)), 14, 40)[..., None]
    s = cell(3, 5, 0, rough=205); R = np.hypot(x * 2 - 1, y * 2 - 1); c[s] = (33 + 9 * (np.abs(R - .93) < .02) + 8 * (np.abs(R - .74) < .015) - 7 * (R < .66) + 5 * n1[..., 0])[..., None]
    cell(0, 6, 44 + n1 * 5, rough=190); cell(1, 6, (150, 160, 170), rough=22); s = cell(2, 6, 0, rough=228); c[s] = (70 + 7 * np.cos(x * 60) + noise(128, 50, 50, 12) * 7)[..., None] * np.array([1, .97, .92]); s = cell(3, 6, 0, rough=30); c[s] = (np.array([30, 36, 42]) + (1 - y)[..., None] * np.array([22, 28, 34]))
    cell(0, 7, 92 + n1 * 12, rough=110); cell(1, 7, 22, rough=190); cell(2, 7, 62, rough=150); cell(3, 7, 200, rough=60); png("kit_car_color.png", c); png("kit_car_rough.png", r[::2, ::2])


CELL = {"trim": (0, 0), "cloth": (1, 0), "chrome": (2, 0), "void": (3, 0), "alloy": (0, 1, 2, 2), "steel": (2, 1, 2, 2), "head": (0, 3, 2, 1), "tail": (2, 3, 2, 1), "grille": (0, 4, 2, 1), "amber": (2, 4), "redlamp": (3, 4), "plate": (0, 5, 2, 1), "tread": (2, 5), "wall": (3, 5), "dash": (0, 6), "mirror": (1, 6), "seat": (2, 6), "dark": (3, 6), "pipe": (0, 7), "under": (1, 7), "bump": (2, 7)}


def material(name, tint):
    keep(TEX / f"kit_{name}.vmat", ("// Generated by tools/kit_cars.py\n\nLayer0\n{\n\tshader \"shaders/complex.shader\"\n\n\tTextureColor \"" + P_ + "kit_car_color.png\"\n\tTextureNormal \"" + P_ + "kit_plastic_normal.png\"\n\tTextureRoughness \"" + P_ + "kit_car_rough.png\"\n\tg_flMetalness \"0.000\"\n" + f"\tg_vColorTint \"[{tint[0]:.4f} {tint[1]:.4f} {tint[2]:.4f} 0.000000]\"\n" + "}\n").replace("\n", os.linesep).encode("utf-8")); M[name] = f"{P_}kit_{name}.vmat"


PAINT = {"silver": (.56, .57, .57), "graphite": (.15, .16, .17), "navy": (.075, .11, .19), "claret": (.27, .055, .055), "white": (.80, .79, .75), "bottle": (.10, .17, .13), "stone": (.50, .455, .37), "slate": (.29, .36, .42), "black": (.045, .047, .05), "ochre": (.50, .36, .13), "brick": (.40, .14, .085), "olive": (.22, .235, .15)}


# ---------------------------------------------------------------- number plates: one for every colour of every shape, all made up; 4 x 8 fields of 128 x 64 px in one picture of 512 px
PLATES = {"car_saloon": "LT3 507,VK2 163,PR7 924,KF5 270,TL9 356,CR4 715,YP6 032", "car_estate": "RJ5 261,LV7 903,XT3 572,PK9 104,CL2 635,FY7 320", "car_hatch": "TR6 257,KP3 901,VL5 736,HX2 053,JC7 162,RT9 530",
          "car_pickup": "CF4 617,LR2 950,YK5 372,PT6 203,XC7 539,VR3 016", "car_van": "FL9 275,KT2 306,RC5 761,JP7 053,HV3 952"}
GLYPH = dict(zip("CFHJKLPRTVXY0123456789", "111100100100111 111100110100100 101101111101101 001001001101111 101101110101101 100100100100111 111101111100100 110101110101101 111010010010010 101101101101010 101101010101101 101101010010010 111101101101111 010110010010111 111001111100111 111001111001111 101101111001001 111100111001111 111100111101111 111001001001001 111101111101111 111101111001111".split()))


def plate_picture():
    out = np.zeros((512, 512, 3)); y, x = np.mgrid[0:64, 0:128]; x, y = (x + .5) / 128, (y + .5) / 64; e = np.minimum(np.minimum(x * 2, 2 - x * 2), np.minimum(y, 1 - y))
    for f, text in enumerate(t for v in PLATES.values() for t in v.split(",")):
        q = np.full(x.shape + (3,), 214.0) + noise(128, 9, 9, 300 + f)[:64, :, None] * 9; q[(y > .10) & (y < .20)] = (40, 62, 104)
        for i, ch in enumerate(text):
            if ch == " ": continue
            u, w = (x - .10 - i * .117) / .088, (y - .30) / .52; inside = (u >= 0) & (u < 1) & (w >= 0) & (w < 1); gx, gy = np.clip((u * 3).astype(int), 0, 2), np.clip((w * 5).astype(int), 0, 4); q[inside & (np.array([int(b) for b in GLYPH[ch]])[gy * 3 + gx] == 1)] = (34, 38, 52)
        q[e < .045] = 120; r, k = divmod(f, 4); out[r * 64:r * 64 + 64, k * 128:k * 128 + 128] = q
    png("kit_car_plates.png", out)


def plate_material(shape, i):
    f = sum(len(v.split(",")) for n, v in PLATES.items() if list(PLATES).index(n) < list(PLATES).index(shape)) + i; name = f"car_plate_{f:02d}"; r, k = divmod(f, 4)
    keep(TEX / f"kit_{name}.vmat", ("// Generated by tools/kit_cars.py\n\nLayer0\n{\n\tshader \"shaders/complex.shader\"\n\n\tTextureColor \"" + P_ + "kit_car_plates.png\"\n\tTextureNormal \"" + P_ + "kit_plastic_normal.png\"\n\tTextureRoughness \"" + P_ + "kit_plastic_rough.png\"\n\tg_flMetalness \"0.000\"\n\tg_vColorTint \"[1.0000 1.0000 1.0000 0.000000]\"\n" + f"\tg_vTexCoordOffset \"[{k / 4:.5f} {(r + 1) / 8:.5f}]\"\n" + "}\n").replace("\n", os.linesep).encode("utf-8")); M[name] = f"{P_}kit_{name}.vmat"; return name


# ---------------------------------------------------------------- geometry
class CarKit(kit_core.Kit):
    def lay(self, cell, inset=.03):
        """Texture rule: the whole piece once over a field of the picture; seen from the front, left stays left."""
        inset = .44 if cell in ("void", "trim") else inset   # hair lines take the middle of their field: at its rim the smaller mip levels mix in the bright neighbours
        q = CELL[cell]; w, h = (q[2], q[3]) if len(q) > 2 else (1, 1); x0, y0 = .5 + q[0] / 8, q[1] / 8
        return lambda u, v: (x0 + (inset + (1 - 2 * inset) * u) * w / 8, -(y0 + (inset + (1 - 2 * inset) * (1 - v)) * h / 8))
    def box(self, size, at, turn=(0, 0, 0), mat="paint", bevel=.004): d = self.d; self.d = 1 if d == 0 and (mat != "paint" or min(size) < .06) else d; super().box(size, at, turn, mat, 0 if d == 1 else bevel); self.d = d
    def _add(self, bm, mat, at=(0, 0, 0), turn=(0, 0, 0), uv=None, sharp=38, tile=.5):
        if mat == "plate":   # its own small picture: the field is chosen by the material, the face shows it once
            lo = [min(v.co[i] for v in bm.verts) for i in range(3)]; sp = [max(max(v.co[i] for v in bm.verts) - lo[i], 1e-4) for i in range(3)]
            return super()._add(bm, "plate", at, turn, lambda c, n: ((.01 + .98 * (c[0] - lo[0]) / sp[0]) / 4, (.02 + .96 * (c[2] - lo[2]) / sp[2]) / 8), sharp, 0)
        if mat in CELL:
            lo = [min(v.co[i] for v in bm.verts) for i in range(3)]; sp = [max(max(v.co[i] for v in bm.verts) - lo[i], 1e-4) for i in range(3)]; f = self.lay(mat)
            def r(c, n): ax = max(range(3), key=lambda i: abs(n[i])); i, j = ((1, 2), (0, 2), (0, 1))[ax]; return f((c[i] - lo[i]) / sp[i], (c[j] - lo[j]) / sp[j])
            return super()._add(bm, "parts", at, turn, r, sharp, 0)
        if mat == "paint": X = Matrix.Translation(at) @ Euler([math.radians(a) for a in turn]).to_matrix().to_4x4(); return super()._add(bm, "paint", at, turn, lambda c, n: ((X @ c).y * .09 + .25, (X @ c).z / 2.3 - 1), sharp, 0)
        super()._add(bm, mat, at, turn, uv, sharp, tile)


kit_core.Kit = CarKit


def toward(f, d):
    """The face, wound so that it is seen from direction d (the engine draws one side only)."""
    a, b, c = (Vector(q) for q in f[:3]); n = (b - a).cross(c - a); n = n if n.length > 1e-9 or len(f) < 4 else (c - a).cross(Vector(f[3]) - a); return f if n.dot(Vector(d)) >= 0 else tuple(f[::-1])


def polygons(k, faces, mat, sharp=32, uv=None, backs=()):
    """Free polygons, welded where they meet. backs: faces that only close the body while its outside is found."""
    bm = bmesh.new(); seen = {}
    def vert(p): q = tuple(round(c, 4) for c in p); seen[q] = seen.get(q) or bm.verts.new(q); return seen[q]
    shut = []
    for q, f in enumerate(list(faces) + list(backs)):
        v = []; [v.append(w) for w in map(vert, f) if w not in v]
        if len(v) > 2 and bm.faces.get(v) is None:
            try: g = bm.faces.new(v); shut += [g] if q >= len(faces) else []
            except ValueError: pass
    if shut: bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.delete(bm, geom=shut, context="FACES_ONLY")
    if not bm.faces: bm.free(); return
    if uv: kit_core.Kit.__mro__[1]._add(k, bm, "parts", uv=uv, sharp=sharp, tile=0)
    else: k._add(bm, mat, sharp=sharp)


def interp(pts, y):
    """Height line through given points, softened at its corners."""
    def lin(q):
        if q <= pts[0][0]: return pts[0][1]
        for (a, za), (b, zb) in zip(pts, pts[1:]):
            if q <= b: return za + (zb - za) * (q - a) / max(b - a, 1e-6)
        return pts[-1][1]
    return lin(y)


class Shell:
    """The skin. s holds: L, W, H, axles, r, belt line, bonnet and boot line, cowl, head (front roof edge), tail (rear roof edge), foot (lower end of the rear window), roof width, pillars, bed."""
    ROWS = 12

    def __init__(self, k, **s): self.k = k; self.__dict__.update(s); self.R = self.r + .075; self.stations()

    def w(self, y):
        d = self.L / 2 - abs(y); a, l = (self.nose if y < 0 else self.rear), .95; t = max(0, 1 - d / l); return self.W / 2 * (1 - a * t ** 2.2 - .055 * max(0, 1 - d / .10) ** 2)

    def arch(self, y):
        for a in self.axles:
            if abs(y - a) < self.R - 1e-6: return self.r + math.sqrt(self.R ** 2 - (y - a) ** 2)
        return 0

    def lid(self, y): d = self.L / 2 - abs(y); return interp(self.line, y) - .055 * max(0, 1 - d / .16) ** 2

    def rise(self, y):
        """0 on bonnet and boot, 1 under the roof."""
        if y <= self.cowl or y >= self.foot: return 1 if y >= self.foot and self.upright else 0
        if y < self.head: return (y - self.cowl) / (self.head - self.cowl)
        if y > self.tail: return 1 if self.upright else 1 - (y - self.tail) / (self.foot - self.tail)
        return 1

    def profile(self, y, open_=False):
        w, b, t = self.w(y), self.lid(y), self.rise(y); H = self.H - .035 * ((y - (self.head + self.tail) / 2) / (self.tail - self.head)) ** 2 * 2; g, rw = w * .925, self.roof * (1 - .05 * max(0, (y - self.head) / (self.tail - self.head)) ** 2); za = self.arch(y); low = .20 + .05 * max(0, 1 - (self.L / 2 - abs(y)) / .5)
        p = [(w * .87, low), (w * .965, low + .05), (w, low + .20), (w * 1.0, .60), (w * .985, b - .085), (w * .955, b - .02)]; p = [(x, max(z, za)) for x, z in p]; cr = .035 * (1 - t)
        if open_: f = self.floor; return p + [(g, b), (w * .885, b), (w * .875, f), (w * .60, f), (w * .3, f), (0, f)]
        return p + [(g, b + .004), (g + (rw + .035 - g) * t if t else g * .985, b + .012 + (H - .075 - b - .012) * t), (g * .90 + (rw - g * .90) * t, b + .022 + (H - .022 - b - .022) * t), (g * .62 + (rw * .72 - g * .62) * t, b + (H - .004 - b) * t + cr * .8), (g * .31 + (rw * .36 - g * .31) * t, b + (H - b) * t + cr), (0, b + (H + .002 - b) * t + cr * 1.05)]

    def stations(self):
        d = self.k.d; h = self.L / 2; ys = {-h, h, self.cowl, self.head, self.tail, self.foot} | {s * (h - q) for s in (-1, 1) for q in ((.03, .10, .26, .58), (.08, .45), (.2,))[d]}
        for a in self.axles: ys |= {a + self.R * math.cos(q * math.pi / (9, 5, 3)[d]) for q in range((10, 6, 4)[d])}
        if d < 2: ys |= {y for q in self.pillars for y in q} | {self.quarter}
        if d == 0: ys |= {self.head + (self.tail - self.head) * q for q in (.2, .5, .8)}
        if self.bed: ys |= set(self.bed)
        ys = sorted(ys); out = [ys[0]]
        for y in ys[1:]:
            if y - out[-1] < .012 and y not in (self.cowl, self.head, self.tail, self.foot, *(self.bed or ()), h) and not any(abs(abs(y - a) - self.R) < 1e-6 for a in self.axles): continue
            out.append(y)
        self.ys = out

    def skin(self):
        d = self.k.d; keep_ = ((0, 2, 3, 4, 5, 6, 7, 8, 9, 11), (0, 2, 4, 6, 7, 8, 11), (0, 6, 7, 8, 11))[d]; paint, glass, black = [], [], []; prev = None; S = []
        for y in self.ys:
            if self.bed and abs(y - self.bed[0]) < 1e-6: S += [(y, False), (y, True)]
            elif self.bed and abs(y - self.bed[1]) < 1e-6: S += [(y, True), (y, False)]
            else: S.append((y, bool(self.bed and self.bed[0] < y < self.bed[1])))
        P = [[(x, y, z) for x, z in (self.profile(y, o)[i] for i in keep_)] for y, o in S]; rows = list(keep_)
        for (a, b), (y0, o0), (y1, o1) in zip(zip(P, P[1:]), S, S[1:]):
            m = (y0 + y1) / 2
            for i in range(len(rows) - 1):
                r0, r1 = rows[i], rows[i + 1]; to = paint; up = self.rise(m)
                if not (o0 or o1):
                    if r0 >= 8 and (self.cowl < m < self.head or self.tail < m < self.foot and self.back and not self.upright): to = glass
                    if r1 == 7 and up > 0 and self.cowl < m < self.foot:   # the side windows
                        if self.quarter < m < self.last: to = black if any(p <= m <= q for p, q in self.pillars) and not self.closed else glass if not any(p <= m <= q for p, q in self.pillars) else paint
                        elif m <= self.quarter: to = black
                for s in (1, -1):
                    q = [a[i], b[i], b[i + 1], a[i + 1]]; q = [(x * s, y, z) for x, y, z in q]; to.append(q if s > 0 else q[::-1])
        for e, flip in ((P[0], False), (P[-1], True)):   # nose and tail
            half = [q for i, q in enumerate(e) if i == 0 or q != e[i - 1]]; ring = half + [(-x, y, z) for x, y, z in half[::-1] if x > 1e-6]; paint.append(toward(ring, (0, 1 if flip else -1, 0)))
        polygons(self.k, paint, "paint", 34); polygons(self.k, black, "trim", 34); polygons(self.k, glass, "glass" if d < 2 else "dark", 34)

    def on(self, y, row, out=.002, s=1):
        """Point of the skin at a (fractional) row, a little in front of it."""
        p = self.profile(y); i = min(int(row), 10); f = row - i; x = p[i][0] + (p[i + 1][0] - p[i][0]) * f; z = p[i][1] + (p[i + 1][1] - p[i][1]) * f; n = Vector((p[i + 1][1] - p[i][1], 0, p[i][0] - p[i + 1][0])); n = n.normalized() if n.length > 1e-5 else Vector((1, 0, 0)); return Vector((s * (x + n.x * out), y, z + n.z * out))

    def seam(self, y, r0, r1, mat="void", wide=.007, lean=0):
        """Shut line round the car at y, on both sides."""
        n = (8, 4, 2)[self.k.d]; f = []
        for s in (-1, 1):
            q = [(self.on(y + lean * i / n - wide / 2, r0 + (r1 - r0) * i / n, .002, s), self.on(y + lean * i / n + wide / 2, r0 + (r1 - r0) * i / n, .002, s)) for i in range(n + 1)]; q = [e for e in q if e[0].z > self.arch(e[0].y) + .012]
            for (a, b), (c2, e2) in zip(q, q[1:]): f.append(toward((a, b, e2, c2), (s, 0, .4)))
        polygons(self.k, f, mat, 80)

    def line_y(self, ya, yb, row, mat="void", wide=.008, out=.002):
        ys = [ya] + [y for y in self.ys if ya < y < yb] + [yb]; f = []
        for s in (-1, 1):
            q = [None if self.arch(y) or self.arch(y + .001) and self.arch(y - .001) else (self.on(y, row, out, s), self.on(y, row + wide / .2, out, s)) for y in ys]
            for a_, b_ in zip(q, q[1:]):
                if a_ and b_ and not self.arch((a_[0].y + b_[0].y) / 2): (a, b), (c2, e2) = a_, b_; f.append(toward((a, c2, e2, b), (s, 0, .4)))
        polygons(self.k, f, mat, 80)

    def outline(self, e, z):
        """Plan line of the car's end e (-1 nose, 1 tail) from the middle outwards and round the corner, as (x, y) with arc lengths."""
        h = self.L / 2; p = [Vector((0, e * h))]; w0 = self.w(e * h); bow = .045
        p += [Vector((w0 * q, e * (h + bow * (1 - q * q)))) for q in (.25, .5, .75)]; p[0] = Vector((0, e * (h + bow))); p.append(Vector((w0 + .004, e * h))); p += [Vector((self.w(e * (h - q)) + .004, e * (h - q))) for q in (.03, .08, .16, .28, .42, .60)]; return p

    def belt_band(self, e, z0, z1, s0, s1, s, mat, out=.012, n=8, deep=.03):
        """Panel laid round a corner: from arc length s0 to s1 measured from the middle, s = side; a closed lens with its picture spread over it once."""
        p = self.outline(e, z0); L = [0]; [L.append(L[-1] + (b - a).length) for a, b in zip(p, p[1:])]; n = max(1, n // (1, 2, 4)[self.k.d])
        def at(q, o):
            q = max(0, min(q, L[-1] - 1e-4)); i = max(j for j in range(len(L)) if L[j] <= q); i = min(i, len(p) - 2); a, b = p[i], p[i + 1]; t = (b - a).normalized(); c = a + t * (q - L[i]); nr = Vector((t.y, -t.x)); nr = nr if nr.dot(Vector((c.x * .3, e))) > 0 else -nr; return c + nr * o
        f, uvs, lay, shut = [], {}, self.k.lay(mat, .015), []
        def V(q, z, o, u, v): c = at(q, o); r = (round(s * c.x, 4), round(c.y, 4), round(z, 4)); uvs[r] = lay(u, v); return r
        for i in range(n):
            a, b = s0 + (s1 - s0) * i / n, s0 + (s1 - s0) * (i + 1) / n; ua, ub = i / n, (i + 1) / n
            f.append((V(a, z0, out, ua, .02), V(b, z0, out, ub, .02), V(b, z1, out, ub, .98), V(a, z1, out, ua, .98)))
            shut.append((V(a, z0 - .004, out - deep, ua, .01), V(b, z0 - .004, out - deep, ub, .01), V(b, z1 + .004, out - deep, ub, .99), V(a, z1 + .004, out - deep, ua, .99)))
            for zz, vv in ((z1, .99), (z0, .01)): f.append((V(a, zz, out, ua, vv), V(b, zz, out, ub, vv), V(b, zz + (.004 if zz == z1 else -.004), out - deep, ub, vv), V(a, zz + (.004 if zz == z1 else -.004), out - deep, ua, vv)))
        for q, u in ((s0, .01), (s1, .99)): f.append((V(q, z0, out, u, .02), V(q, z1, out, u, .98), V(q, z1 + .004, out - deep, u, .99), V(q, z0 - .004, out - deep, u, .01)))
        polygons(self.k, f, mat, 40, lambda c, n_: uvs[tuple(round(t, 4) for t in c)], shut)
        if self.k.d == 0 and mat in ("head", "tail"): [self.k.tube([(s * at(s0 + (s1 - s0) * i / 3, out).x, at(s0 + (s1 - s0) * i / 3, out).y, z) for i in range(4)], .006, "chrome", sides=3, caps=False) for z in (z0 - .004, z1 + .004)]

    def bumper(self, e, z0, z1, mat, out=.055):
        """Moulded bumper wrapped round the end as far as the wheel arch."""
        p = self.outline(e, z0); h = z1 - z0; prof = ((-.03, 0), (out * .55, .005), (out * .95, h * .18), (out, h * .48), (out * .80, h * .90), (-.03, h)) if self.k.d == 0 else ((-.03, 0), (out, h * .10), (out, h * .88), (-.03, h)) if self.k.d == 1 else ((-.02, 0), (out, 0), (out, h), (-.02, h))
        if self.k.d == 2: p = [p[0], p[4], p[8], p[-1]]
        q = [Vector((-v.x, v.y)) for v in p[:0:-1]] + p; f = []; R = []
        for i, c in enumerate(q):
            t = (q[min(i + 1, len(q) - 1)] - q[max(i - 1, 0)]).normalized(); n = Vector((t.y, -t.x)); n = n if n.dot(Vector((c.x * .3, e))) > 0 else -n; R.append([(c.x + n.x * o, c.y + n.y * o, z0 + z) for o, z in prof])
        for a, b in zip(R, R[1:]):
            for j in range(len(prof) - 1): m = (Vector(a[j]) + Vector(b[j + 1])) / 2; f.append(toward((a[j], b[j], b[j + 1], a[j + 1]), (m.x, m.y - e * (self.L / 2 - .5), m.z - (z0 + z1) / 2) if 0 < j < len(prof) - 2 else (0, 0, m.z - (z0 + z1) / 2)))
        polygons(self.k, f, mat, 34)

    def wells(self):
        """Dark wheel housings, so that the arches have depth, and a floor that nobody can look through."""
        n = (9, 6, 0)[self.k.d]
        for a in self.axles:
            for s in (-1, 1):
                f = []; Q = [(a + self.R * math.cos(math.pi * i / n), self.r + self.R * math.sin(math.pi * i / n)) for i in range(n + 1)] if n else []
                for (y0, z0), (y1, z1) in zip(Q, Q[1:]): xo = self.w((y0 + y1) / 2) * .88; f.append(toward(((s * xo, y0, z0), (s * xo, y1, z1), (s * .42, y1, z1), (s * .42, y0, z0)), (0, a - (y0 + y1) / 2, self.r - (z0 + z1) / 2)))
                if f: polygons(self.k, f, "under", 60)
        self.k.box((self.W * .84, self.axles[1] - self.axles[0] - 2 * self.R, .16), (0, sum(self.axles) / 2, .27), (0, 0, 0), "under", 0); h = self.L / 2
        self.k.box((.84, self.L - .5, .34), (0, 0, .40), (0, 0, 0), "under", 0); [self.k.box((self.W * .72, h - abs(a) - self.R - .06, .12), (0, e * (h + abs(a) + self.R - .06) / 2, .30), (0, 0, 0), "under", 0) for a, e in zip(self.axles, (-1, 1))]

    def wheel(self, a, s, face):
        k, r, w = self.k, self.r, self.tyre; x = s * (self.W / 2 * .985 - w / 2 - .012); n = (14, 8, 6)[k.d]; ir = r * .66; T = (0, 90 * s, 0)
        if k.d == 0: k.lathe([(ir, w * .10), (ir, w * .42), (r * .90, w * .49), (r, w * .30)], (x, a, r), "wall", n, T); k.lathe([(r, w * .30), (r, -w * .42)], (x, a, r), "tread", n, T)
        else: k.lathe([(ir, w * .2), (ir, w * .48), (r * .97, w * .46), (r, w * .3), (r, -w * .48)] if k.d == 1 else [(r, w * .47), (r, -w * .47)], (x, a, r), "trim", n, T)
        rows = ((ir * 1.01, .455), (ir * .93, .47), (ir * .84, .35), (ir * .24, .37), (0, .40)) if k.d == 0 else ((ir, .47), (ir * .5, .36), (0, .40)) if k.d == 1 else ((ir, .48), (0, .48)); f, uvs, lay = [], {}, k.lay(face, .01)
        def V(q, i): rr, d = rows[q]; g = 2 * math.pi * i / n; p = (round(x + s * w * d, 4), round(a + math.cos(g) * rr * s, 4), round(r + math.sin(g) * rr, 4)); uvs[p] = lay(.5 + math.cos(g) * rr / ir / 2.04, .5 + math.sin(g) * rr / ir / 2.04); return p
        for q in range(len(rows) - 1):
            for i in range(n): f.append(toward((V(q, i), V(q, (i + 1) % n), V(q + 1, (i + 1) % n), V(q + 1, i)), (s, 0, 0)))
        polygons(k, f, face, 40, lambda c, n_: uvs[tuple(round(t, 4) for t in c)])

    def cabin(self):
        """Seats, dashboard, wheel, parcel shelf: seen through the glass."""
        k = self.k; b = self.lid((self.head + self.cowl) / 2); y0 = self.head + .42; k.box((self.W * .80, self.tail - self.cowl - .1, .06), (0, (self.tail + self.cowl) / 2, .48), (0, 0, 0), "cloth", 0); k.box((self.W * .80, .42, .20), (0, self.cowl + .36, b - .10), (10, 0, 0), "dash", .03 if k.d == 0 else 0)
        e = self.closed or self.tail; [k.box((.03, e - self.cowl, b - .50), (q * self.W * .425, (e + self.cowl) / 2, (b + .46) / 2), (0, 0, 0), "cloth", 0) for q in (-1, 1)]; k.box((self.roof * 1.86, e - self.head, .02), (0, (e + self.head) / 2, self.H - .065), (0, 0, 0), "seat", 0)   # door panels and headlining: the skin has no inside
        rowsY = [y0] + ([y0 + .88] if self.tail - y0 > 1.15 and not self.closed else [])
        for i, y in enumerate(rowsY):
            for x in ((-.37, .37) if i == 0 else (0,)):
                w = .50 if i == 0 else self.W * .66; k.box((w, .50, .16), (x, y - .10, .62), (6, 0, 0), "seat", .045 if k.d == 0 else 0); k.box((w, .14, .58), (x, y + .20, .93), (-16, 0, 0), "seat", .05 if k.d == 0 else 0)
                if k.d == 0: [k.box((.25, .09, .16), (x + q, y + .32, 1.27), (-14, 0, 0), "seat", .035) for q in ((0,) if i == 0 else ())]
        if k.d == 0: c, t = Vector((-.37, self.cowl + .66, b + .03)), math.radians(28); k.tube([c + Vector((math.cos(g) * .18, -math.sin(g) * .18 * math.sin(t), math.sin(g) * .18 * math.cos(t))) for g in [i * math.pi / 4 for i in range(8)]], .013, "trim", closed=True, sides=4); k.box((.34, .02, .05), c, (28, 0, 0), "trim", 0)
        if self.closed: k.box((self.W * .84, .04, self.H - .62), (0, self.closed, (self.H + .50) / 2), (0, 0, 0), "cloth", 0)
        elif k.d == 0: k.box((self.W * .74, .34, .03), (0, self.tail + .05, self.lid(self.tail) + .0), (0, 0, 0), "cloth", 0)

    def fittings(self):
        k, h = self.k, self.L / 2; b = self.lid(self.cowl); X = self.w(self.cowl + .3)
        for s in (-1, 1):
            y = self.quarter - .02; k.box((.17, .10, .13), (s * (X + .12), y, b + .10), (0, 0, s * 8), self.mirror_mat, .042 if k.d == 0 else 0); k.box((.10, .05, .035), (s * (X + .02), y - .01, b + .045), (0, 0, 0), "trim", 0)
            if k.d == 0: k.box((.135, .004, .10), (s * (X + .118), y + .051, b + .10), (0, 0, s * 8), "mirror", 0)
            for y in self.handles:
                if k.d < 2: p = self.on(y, 3.72, .014, s); k.box((.022, .16, .028), p, (0, 0, 0), self.mirror_mat, .009 if k.d == 0 else 0); (k.box((.004, .12, .05), self.on(y, 3.66, .002, s), (0, 0, 0), "void", 0) if k.d == 0 else None)
        if k.d < 2: k.box((.52, .014, .115), (0, -(h + .108), self.plate[0]), (4, 0, 0), "plate", 0); k.box((.52, .014, .115), (0, h + self.plate[2], self.plate[1]), (0, 0, 180), "plate", 0)
        if k.d == 0:
            for x in (-.50, .06): a, c = self.on(self.cowl + .015, 10, .012), None; z = self.lid(self.cowl) + .05; k.tube([(x + .52, self.cowl - .03, z), (x + .50, self.cowl + .03, z + .03), (x, self.cowl + .07, z + .055)], .007, "trim", sides=4)
            k.tube([(-self.W * .28, h - .05, .24), (-self.W * .28, h + .035, .235)], .026, "pipe", sides=8); y = self.fuel; p = [self.on(y + dy, r, .0025, 1) for dy, r in ((-.09, 3.35), (.09, 3.35), (.09, 3.85), (-.09, 3.85))]; [k.tube([a, b_], .003, "void", sides=3) for a, b_ in zip(p, p[1:] + p[:1])]
            k.tube([(self.W * .30, self.cowl - .06, self.lid(self.cowl) + .02), (self.W * .31, self.cowl + .22, self.lid(self.cowl) + .78)], .003, "trim", sides=3)


def build(k, doors, sill=1.5, wheel="alloy", bump="paint", lamps=(.30, .72, .58, .72), rears=(.46, .80, .62, .80), grille=(.26, .60, .70), rails=False, bench=True, **s):
    c = Shell(k, **s); c.skin(); c.wells(); h = c.L / 2; rng = 0
    for i, a in enumerate(c.axles): [c.wheel(a, e, wheel) for e in (-1, 1)]
    if k.d < 2: c.cabin()
    c.fittings() if k.d < 2 else None; c.bumper(-1, .27, c.bz[0], bump); c.bumper(1, .29, c.bz[1], bump)
    for e in (-1, 1): c.belt_band(-1, lamps[2], lamps[3], lamps[0], lamps[0] + lamps[1] - .28, e, "head"); c.belt_band(1, rears[2], rears[3], rears[0], rears[0] + rears[1] - .46, e, "tail")
    c.belt_band(-1, grille[1], grille[2], 0, grille[0], 1, "grille", .008, 4); c.belt_band(-1, grille[1], grille[2], 0, grille[0], -1, "grille", .008, 4)
    if k.d < 2:
        [c.seam(y, a, b, lean=l) for y, a, b, l in doors]; c.line_y(doors[0][0], doors[-1][0], sill); [c.seam(y, 5.2, 11) for y in ((c.cowl - .05,) if not c.bed else (c.cowl - .05,))]; c.line_y(-h + .10, c.cowl - .05, 6.4)
        c.line_y(-h + .5, h - .5, 2.55, "trim", .034, .006) if k.d == 0 and c.strip else None
        if not c.bed and not c.upright: c.seam(c.foot + .04, 6.4, 11)
    if rails: [k.tube([(s_ * c.roof * .80, c.head + .25, c.H + .005), (s_ * c.roof * .80, c.head + .32, c.H + .045), (s_ * c.roof * .80, c.tail - .22, c.H + .035), (s_ * c.roof * .80, c.tail - .15, c.H - .01)], .013, "trim", sides=(5, 3, 3)[k.d]) for s_ in (-1, 1)]
    b = c.lid(0); k.solid((c.W, c.L - .1, b - .24), (0, 0, (b + .24) / 2)); y0, y1 = (c.cowl + c.head) / 2, (c.tail + c.foot) / 2; k.solid((c.roof * 2 + .1, y1 - y0, c.H - b), (0, (y0 + y1) / 2, (c.H + b) / 2)); return c


BASE = dict(nose=.13, rear=.10, tyre=.20, bed=None, floor=0, upright=False, back=True, closed=0, strip=True, mirror_mat="paint", bz=(.55, .57), plate=(.415, .80, .012))


def car_saloon(k):
    """Four-door saloon, 4.55 m along y with its nose to -y, 1.76 wide, 1.42 high."""
    build(k, [(-.86, 1.2, 5.9, 0), (.16, 1.2, 5.9, 0), (1.12, 1.2, 5.9, -.10)], **{**BASE, **dict(L=4.55, W=1.76, H=1.42, axles=(-1.36, 1.30), r=.315, line=[(-2.275, .73), (-1.9, .80), (-.98, .90), (0, .925), (1.55, .955), (2.05, .95), (2.275, .90)], cowl=-1.0, head=-.24, tail=.92, foot=1.62, roof=.555, quarter=-.72, last=1.36, pillars=[(.10, .20), (1.00, 1.07)], handles=(.0, .96), fuel=1.72)})


def car_estate(k):
    """Estate car, 4.62 m along y with its nose to -y, 1.76 wide, 1.47 high, roof rails, long side windows."""
    build(k, [(-.86, 1.2, 5.9, 0), (.16, 1.2, 5.9, 0), (1.12, 1.2, 5.9, -.10)], rails=True, rears=(.52, .72, .66, .92), **{**BASE, **dict(L=4.62, W=1.76, H=1.45, axles=(-1.38, 1.30), r=.315, line=[(-2.31, .73), (-1.9, .80), (-.98, .90), (0, .925), (2.0, .965), (2.31, .96)], cowl=-1.0, head=-.24, tail=1.86, foot=2.24, roof=.57, quarter=-.72, last=2.0, pillars=[(.10, .20), (1.05, 1.14)], handles=(.0, .96), fuel=1.62)})


def car_hatch(k):
    """Three-door hatchback, 3.82 m along y with its nose to -y, 1.64 wide, 1.41 high, short tail, steel wheels."""
    build(k, [(-.70, 1.2, 5.9, 0), (.52, 1.2, 5.9, 0)], wheel="steel", bump="bump", lamps=(.27, .68, .58, .72), rears=(.50, .72, .66, .90), **{**BASE, **dict(L=3.82, W=1.64, H=1.41, axles=(-1.16, 1.18), r=.285, tyre=.175, line=[(-1.91, .72), (-1.6, .80), (-.84, .90), (.6, .94), (1.6, .95), (1.91, .93)], cowl=-.86, head=-.14, tail=1.22, foot=1.80, roof=.51, quarter=-.58, last=1.36, pillars=[(.47, .57)], handles=(.36,), fuel=1.20, mirror_mat="trim", strip=False)})


def car_pickup(k):
    """Pickup, 5.25 m along y with its nose to -y, 1.86 wide, 1.74 high, open bed with its floor at z 0.70."""
    build(k, [(-.98, 1.2, 5.9, 0), (.30, 1.2, 5.9, 0)], wheel="steel", bump="bump", lamps=(.36, .68, .74, .90), rears=(.64, .62, .72, .98), grille=(.34, .72, .92), **{**BASE, **dict(L=5.25, W=1.86, H=1.74, axles=(-1.62, 1.62), r=.365, tyre=.235, nose=.09, rear=.02, line=[(-2.625, .98), (-2.3, 1.02), (-1.12, 1.09), (.6, 1.10), (2.625, 1.09)], cowl=-1.14, head=-.46, tail=.42, foot=.60, roof=.625, quarter=-.86, last=.50, pillars=[], handles=(.14,), fuel=2.25, bed=(.70, 2.53), floor=.70, closed=0, bz=(.62, .62), plate=(.46, .71, .012), mirror_mat="trim", strip=False)})


def car_van(k):
    """Panel van, 4.98 m along y with its nose to -y, 1.92 wide, 2.08 high, closed load space, steel wheels."""
    c = build(k, [(-1.42, 1.2, 5.9, 0), (-.42, 1.2, 6.8, 0), (.80, 1.2, 6.9, 0)], wheel="steel", bump="bump", lamps=(.36, .66, .76, .94), rears=(.70, .60, .92, 1.30), grille=(.34, .74, .92), **{**BASE, **dict(L=4.98, W=1.92, H=2.08, axles=(-1.58, 1.46), r=.335, tyre=.215, nose=.11, rear=.03, line=[(-2.49, 1.00), (-2.25, 1.05), (-1.62, 1.15), (2.49, 1.17)], cowl=-1.66, head=-.92, tail=2.38, foot=2.49, roof=.76, quarter=-1.36, last=-.50, pillars=[(-.50, 2.5)], handles=(-.56, .66), fuel=2.0, upright=True, back=False, closed=-.40, bz=(.62, .60), plate=(.46, .78, .012), mirror_mat="trim", strip=False)})
    if k.d < 2: k.box((.008, .010, 1.45), (0, c.L / 2 + .002, 1.32), (0, 0, 0), "void", 0); [k.box((.60, .008, .42), (s * .40, c.L / 2 + .002, 1.62), (0, 0, 0), "dark", 0) for s in (-1, 1)]; [k.box((.05, .03, .09), (s * .84, c.L / 2 + .008, z), (0, 0, 0), "trim", 0) for s in (-1, 1) for z in (.85, 1.75) if k.d == 0]; c.line_y(.80, 2.30, 5.6, "void", .02)


# ---------------------------------------------------------------- writer: as kit_core.make, but no primitive holds more than MOST triangles
MOST = 1500


def make_car(name, fn, skins, switch=(0, 48, 150)):
    if len(sys.argv) > 1 and name not in sys.argv[1:]: return
    if other := owner(name): print(f"NAME CLASH: {name} belongs to {other}; not written"); return
    lods = []
    for d in range(3): k = CarKit(name, d); fn(k); lods.append(k)
    num = lambda v: "[ " + ", ".join(f"{c:.4f}" for c in v) + " ]"; first = next(iter(skins)); base = {"paint": f"car_{first}", "parts": "car_parts", "glass": "glass", "plate": plate_material(name, 0)}; names = [[], [], []]; meshes = []
    for k in lods:
        for slot in ("paint", "parts", "glass", "plate"):
            tris = k.tris.get(slot, [])
            for i in range(0, len(tris), MOST):
                part = tris[i:i + MOST]; n = f"{name}_lod{k.d}_{slot}{i // MOST}"; names[k.d].append(n); c = [q for t in part for q in t]
                meshes.append(f'''{{ _class = "RenderPrimitiveMesh" name = "{n}" physics_hint = "None" mesh = {{
vertices_stream_data = {{ num_values = {len(c)} streams = [ {{ name = "position" type = "position_3d" values = [ {", ".join(num(q[0]) for q in c)} ] }}, ] }}
face_vertices_stream_data = {{ num_values = {len(c)} streams = [ {{ name = "normal" type = "normal_3d" values = [ {", ".join(num(q[1]) for q in c)} ] }}, {{ name = "texcoord" type = "texcoord_2d" values = [ {", ".join(num((q[2][0], -q[2][1])) for q in c)} ] }}, ] }}
face_groups = [ {json.dumps(M[base[slot]])} ]
faces = [ {", ".join(f"{{ group_index = 0 vertices = [ {j}, {j + 1}, {j + 2} ] }}" for j in range(0, len(c), 3))} ] }} }}''')
    def shape(s): size, at, t = s; return f'{{ _class = "PhysicsShapeBox" parent_bone = "" surface_prop = "metal" collision_tags = "solid" origin = {num([c * U for c in at])} angles = {num((t[1], t[2], t[0]))} dimensions = {num([c * U for c in size])} }}, '
    groups = "".join(f'{{ _class = "MaterialGroup" name = "{n}" remaps = [ {{ from = {json.dumps(M[base["paint"]])} to = {json.dumps(M["car_" + n])} }}, {{ from = {json.dumps(M[base["plate"]])} to = {json.dumps(M[plate_material(name, i + 1)])} }} ] }}, ' for i, n in enumerate(list(skins)[1:]))
    lod = "".join(f'{{ _class = "LODGroup" switch_threshold = {s:.1f} meshes = [ {", ".join(json.dumps(n) for n in names[d])}, ] }}, ' for d, s in enumerate(switch)); from kit_far import LINE, far; lod += LINE.format(max(far(5, name), switch[-1] * 1.25))
    text = f'''<!-- kv3 encoding:text:version{{e21c7f3c-8a33-41c5-9977-a76d3a32aa0d}} format:modeldoc30:version{{8c2d7a91-9c42-4bf0-883a-5a3b1762d4f1}} -->
{{ rootNode = {{ _class = "RootNode" children = [
{{ _class = "MaterialGroupList" children = [ {{ _class = "DefaultMaterialGroup" remaps = [ ] use_global_default = false global_default_material = "" }}, {groups} ] }},
{{ _class = "PhysicsShapeList" children = [ {"".join(shape(s) for s in lods[0].solids)} ] }},
{{ _class = "RenderMeshList" children = [ {", ".join(meshes)}, ] }},
{{ _class = "LODGroupList" children = [ {lod} ] }},
]
model_archetype = "" primary_associated_entity = "" anim_graph_name = "" base_model_name = "" }} }}
'''
    p = OUT / f"{name}.vmdl"
    if not p.exists() or p.read_text("utf-8") != text: p.write_text(text, "utf-8")
    print(f"{name}: triangles {[sum(map(len, k.tris.values())) for k in lods]}, near level {[(s, len(t)) for s, t in lods[0].tris.items()]}, largest primitive {max(min(MOST, len(t)) for k in lods for t in k.tris.values())}, versions {list(skins)}")


if len(sys.argv) < 2 or not (TEX / "kit_car_color.png").exists(): sheet_picture()
if len(sys.argv) < 2 or not (TEX / "kit_car_plates.png").exists(): plate_picture()
assert len({t for v in PLATES.values() for t in v.split(",")}) == 30
[material(f"car_{n}", c) for n, c in PAINT.items()]; material("car_parts", (1, 1, 1))
make_car("car_saloon", car_saloon, ("silver", "navy", "claret", "graphite", "stone", "bottle", "white"))
make_car("car_estate", car_estate, ("slate", "stone", "graphite", "bottle", "silver", "claret"))
make_car("car_hatch", car_hatch, ("white", "brick", "slate", "ochre", "black", "olive"))
make_car("car_pickup", car_pickup, ("slate", "brick", "olive", "stone", "black", "white"))
make_car("car_van", car_van, ("white", "navy", "silver", "ochre", "graphite"))
