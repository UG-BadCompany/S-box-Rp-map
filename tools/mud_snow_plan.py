"""Mud park and snowy summit: works out heights, painted ground, tracks, rut strips, puddles, plants and places. Never touches the editor; mud_snow.cs puts the result into the scene.
Starts every time from the terrain as world.cs left it (.build/mudsnow_base_*, written by mud_snow_base.cs), so it can run as often as you like.
    python sb.py cs mud_snow_base.cs ; python blender_run.py mud_snow_plan.py ; python sb.py cs lib.cs mud_snow.cs
Harlan Peak (21, 308) is lifted from 207 to about 250 m, because no ground inside the walls away from the rim was higher than 207. The rim itself stays untouched: edge.cs joins there."""
import json, math, struct, sys, zlib
from pathlib import Path
import numpy as np
R = Path(__file__).resolve().parents[1]; B = R / ".build"; N, C = 2048, 1.25; LOW, HIGH = -24, 340
MUD, SNOW, DIRT, GRAVEL, GRASS, DRY = 11, 12, 7, 4, 0, 1
h = np.fromfile(B / "mudsnow_base_height.f32", "<f4").reshape(N, N).astype(float); cm = np.fromfile(B / "mudsnow_base_control.u32", "<u4").reshape(N, N)
u16 = np.fromfile(B / "mudsnow_base_height.u16", "<u2").reshape(N, N)
roads = json.loads((B / "mudsnow_base_roads.json").read_text("utf-8-sig")); base = h.copy()
X, Y = np.meshgrid((np.arange(N) + .5) * C - 1280, (np.arange(N) + .5) * C - 1280)
S = lambda a, b, v: (lambda t: t * t * (3 - 2 * t))(np.clip((np.asarray(v, float) - a) / (b - a), 0, 1))


# ---- the noise of world.cs, so that new ground has the same grain as the old
def hash2(x, y):
    x, y = (np.asarray(v, np.int64).astype(np.uint32) for v in (x, y)); x, y = np.atleast_1d(x), np.atleast_1d(y); q = x * np.uint32(374761393) + y * np.uint32(668265263); q = (q ^ (q >> np.uint32(13))) * np.uint32(1274126177); return ((q ^ (q >> np.uint32(16))) & np.uint32(0xffffff)) / 16777215.


def noise(x, y):
    i, j = np.floor(x), np.floor(y); f, g = x - i, y - j; f = f ** 3 * (f * (f * 6 - 15) + 10); g = g ** 3 * (g * (g * 6 - 15) + 10); a, b, c, d = hash2(i, j), hash2(i + 1, j), hash2(i, j + 1), hash2(i + 1, j + 1)
    return (a + (b - a) * f + (c - a) * g + (a - b - c + d) * f * g) * 2 - 1


def fbm(x, y, o):
    x, y = np.asarray(x, float), np.asarray(y, float); s, a = 0, .5
    for _ in range(o): s = s + noise(x, y) * a; x, y = x * 1.6 + y * 1.2 + 17.3, y * 1.6 - x * 1.2 + 9.1; a *= .5
    return s


def blur(a, cells):
    k = np.exp(-.5 * (np.arange(-3 * cells, 3 * cells + 1) / cells) ** 2); k /= k.sum(); p = np.pad(a, 3 * cells, "edge")
    p = np.apply_along_axis(lambda r: np.convolve(r, k, "valid"), 0, p); return np.apply_along_axis(lambda r: np.convolve(r, k, "valid"), 1, p)


def at(a, x, y):
    fx, fy = np.clip((np.asarray(x) + 1280) / C - .5, 0, N - 2), np.clip((np.asarray(y) + 1280) / C - .5, 0, N - 2); i, j = fx.astype(int), fy.astype(int); u, w = fx - i, fy - j
    return a[j, i] * (1 - u) * (1 - w) + a[j, i + 1] * u * (1 - w) + a[j + 1, i] * (1 - u) * w + a[j + 1, i + 1] * u * w


def spline(p, closed=False, step=1.0):
    p = np.array(p, float); q = np.vstack([p[-1:], p, p[:2]]) if closed else np.vstack([p[0] * 2 - p[1], p, p[-1] * 2 - p[-2]]); out = []
    for k in range(1, len(q) - 2):
        a, b, d, e = q[k - 1:k + 3]; t = np.linspace(0, 1, 60, endpoint=False)[:, None]; out.append(.5 * (b * 2 + (d - a) * t + (a * 2 - b * 5 + d * 4 - e) * t ** 2 + (b * 3 - a - d * 3 + e) * t ** 3))
    out.append(q[-2][None]); f = np.vstack(out); s = np.r_[0, np.hypot(*np.diff(f[:, :2], axis=0).T).cumsum()]; m = np.linspace(0, s[-1], int(round(s[-1] / step)) + 1); return np.stack([np.interp(m, s, f[:, k]) for k in range(f.shape[1])], 1)


def graded(z, limit, step, pins=()):
    """Smoothed profile that never climbs faster than limit; pins are fixed heights (index, z)."""
    z = z.copy(); lo, hi = z.copy(), z.copy(); d = limit * step
    for k in range(1, len(z)): lo[k] = min(lo[k], lo[k - 1] + d); hi[k] = max(hi[k], hi[k - 1] - d)
    for k in range(len(z) - 2, -1, -1): lo[k] = min(lo[k], lo[k + 1] + d); hi[k] = max(hi[k], hi[k + 1] - d)
    z = (lo + hi) / 2
    for i, v in pins: r = np.abs(np.arange(len(z)) - i) * d; z = np.clip(z, v - r, v + r)
    return z


def smooth1(z, n, wrap=False): k = np.ones(2 * n + 1) / (2 * n + 1); return np.convolve(np.pad(z, n, "wrap" if wrap else "edge"), k, "valid")


def nearest(line, x0, x1, y0, y1):
    """Distance to a line of points and the index of its nearest point, over a window of cells."""
    i0, i1, j0, j1 = (int((v + 1280) / C) for v in (x0, x1, y0, y1)); W = (slice(j0, j1), slice(i0, i1)); x, y = X[W], Y[W]; best = np.full(x.shape, 1e9); idx = np.zeros(x.shape, int); off = np.zeros(x.shape)
    t = np.gradient(line[:, :2], axis=0); t /= np.hypot(*t.T)[:, None]
    for k, p in enumerate(line):
        a, b, c, d = max(0, int((p[1] - 50 + 1280) / C) - j0), max(0, int((p[1] + 50 + 1280) / C) - j0), max(0, int((p[0] - 50 + 1280) / C) - i0), max(0, int((p[0] + 50 + 1280) / C) - i0); w = (slice(a, b), slice(c, d)); dx, dy = x[w] - p[0], y[w] - p[1]; q = np.hypot(dx, dy); m = q < best[w]
        best[w] = np.where(m, q, best[w]); idx[w] = np.where(m, k, idx[w]); off[w] = np.where(m, t[k, 0] * dy - t[k, 1] * dx, off[w])
    return W, best, idx, off


n24, n95, fine = fbm(X / 24, Y / 24, 4), fbm(X / 95 + 9, Y / 95, 3), fbm(X / 6.5 + 31, Y / 6.5, 3); log = {}
# ---- 1. the peak grows. Its own shape is kept, the sum fades out before anything built begins.
d = np.hypot((X - 61) / 300, (Y - 306) / 205); h += np.clip(1 - d * d, 0, 1) ** 2 * 60
# ---- 2. the summit track: from the Old Ridge Trail round the south side, with the city below, and once round the top
ridge = np.array([p for p in next(r for r in roads if r["id"] == "t_ridge")["pts"]]); PEAK = (17., 306.)
start = ridge[np.hypot(ridge[:, 0] - 470, ridge[:, 1] - 402).argmin()]
way = spline([start[:2], (446, 399), (418, 398), (368, 397), (318, 384), (268, 375), (224, 339), (182, 298), (136, 277), (86, 258), (36, 254), (-14, 257), (-50, 284), (-36, 322), (14, 341), (62, 336), (66, 312), (40, 303), (22, 305)], step=2.0)
hb = h.copy(); w = (slice(1000, 1420), slice(750, 1430)); hb[w] = blur(h[w], 5); gyb, gxb = np.gradient(hb, C)
def profile(l): q = graded(smooth1(at(hb, *l.T), 10), .15, 2.0, [(0, start[2])]); q = smooth1(q, 5); return q + (start[2] - q[0]) * (1 - S(0, 40, np.arange(len(q))))
for _ in range(260):   # the line slides across the slope to where the ground already has the right height
    zt = profile(way); off = zt - at(hb, *way.T); ax, ay = at(gxb, *way.T), at(gyb, *way.T); q = np.gradient(way, axis=0); q /= np.hypot(*q.T)[:, None]; nx, ny = -q[:, 1], q[:, 0]; g = ax * nx + ay * ny; mv = np.clip(off * g / (g * g + .12), -1, 1) * .35 * S(0, 14, np.arange(len(way))) * S(0, 26, len(way) - 1 - np.arange(len(way)))
    way = way + np.c_[nx, ny] * mv[:, None]; way[1:-1] = way[1:-1] + ((way[:-2] + way[2:]) / 2 - way[1:-1]) * .5; way = spline(way, step=2.0)
for _ in range(34): way[1:-1] = (way[:-2] + way[1:-1] * 2 + way[2:]) / 4   # round the corners for a car
way = spline(way, step=2.0); zt = profile(way); TOP = zt[-1]; k = int(np.argmax(np.hypot(way[:, 0] - PEAK[0], way[:, 1] - PEAK[1]) < 15.5) if np.hypot(way[-60:, 0] - PEAK[0], way[-60:, 1] - PEAK[1]).max() > 15.5 else len(way) - 1); zt[k:] = TOP; zt = np.clip(zt, TOP - np.maximum(0, k - np.arange(len(zt))) * .35, 1e9); zt[:k] = smooth1(zt, 3)[:k]; zt[0] = start[2]; q = np.gradient(way, axis=0); q = np.unwrap(np.arctan2(q[:, 1], q[:, 0])); log["tightest_radius"] = round(float(1 / np.abs(np.gradient(q) / 2.0)[2:-2].max()), 1)
log["summit"] = dict(metres=len(way) * 2, top=round(TOP, 1), start=[round(float(v), 1) for v in start[:3]], steepest=round(float(np.abs(np.diff(zt)).max() / 2 * 100), 1), cut=round(float((at(h, *way[:, :2].T) - zt).max()), 1), fill=round(float((zt - at(h, *way[:, :2].T)).max()), 1))
# the crag above the lookout comes down to a low rocky crown on the north side; the south and west stay open for the view
r = np.hypot(X - PEAK[0], Y - PEAK[1]); crown = TOP + 1.2 + S(6, 26, Y - PEAK[1]) * 5.5 + (r - 14) * .1 + n24 * 6 + fine * 2.5; cap = np.where(r < 62, crown - np.maximum(0, r - 20) * .52 * S(10, -6, Y - PEAK[1]), 1e9)
h = np.where(r < 62, h + (np.minimum(h, cap) - h) * S(62, 44, r), h)


# the west shoulder stood in front of the city: from the lookout the ground falls away to the south and west
away = np.degrees(np.arctan2(Y - PEAK[1], X - PEAK[0])) % 360; sector = S(158, 180, away) * S(318, 296, away); fall = TOP - .6 - np.maximum(0, r - 13) * .34 + n24 * 5 * S(16, 40, r) + fine * 1.5; h = np.where(r < 190, h + (np.minimum(h, fall) - h) * sector * S(190, 120, r), h)


def carve(line, z, half, x0, x1, y0, y1, cut=(.75, .5), fill=.55, reach=42, shoulder=.6, rough=.1):
    W, dist, idx, off = nearest(line, x0, x1, y0, y1); a = np.maximum(0, dist - half - shoulder); q = h[W]; zz = z[idx]; m = n24[W]
    v = np.clip(q, zz - a * (fill + m * .12) - a * a * .004, zz + a * (cut[0] + m * cut[1]) + a * a * .02); v = np.where(a <= 0, zz + fine[W] * rough, v); h[W] = v + (q - v) * S(reach * .7, reach, a); return W, dist, idx, off


wS, dS, iS, oS = carve(np.c_[way, zt], zt, 2.1, -120, 520, 190, 460)
p = S(17, 12, np.hypot(X - PEAK[0], Y - PEAK[1]) + n24 * 2); h += (TOP + (fine * .06) - h) * p   # the lookout: level, with a ragged rim
far = np.hypot(X - PEAK[0], Y - PEAK[1]); apron = S(30, 13, far) * S(13, 15, far) * (h > TOP) * S(4, -4, Y - PEAK[1] - 4); h += (TOP + .1 - h) * apron
HUT = (8.6, 315.4); hd = np.maximum(np.abs(X - HUT[0]) - 2.6, np.abs(Y - HUT[1]) - 2.2); h += (TOP + .02 - h) * S(4.2, .8, hd)   # level ground for the warming hut, at the back of the lookout
# the frozen pond on the shoulder beside the last bend: a shelf, a shallow bowl, snow drifted over its rim
POND = (95., 328.5); ICE = float(zt[np.hypot(way[:, 0] - 68, way[:, 1] - 324).argmin()]) - 1.1; pd = np.hypot((X - POND[0]) / 13.5, (Y - POND[1]) / 9.5) + n24 * .22 + fine * .10; dT0 = np.full((N, N), 1e9); dT0[wS] = dS; free = S(2.4, 6.5, dT0)
away = np.maximum(0, pd - 1.45) * 11; shelf = np.clip(h, ICE + .25 - away * .55, ICE + .25 + away * .62); shelf = np.where(pd < 1.45, ICE - .42 + S(.62, 1.12, pd) * .74 + S(1.0, 1.4, pd) * np.clip(.3 + fbm(X / 7 + 3, Y / 7, 2) * 1.5, 0, 1) * .5, shelf); q = pd < 5; h = np.where(q, h + (shelf - h) * free * S(5, 3.4, pd), h)
# ---- 3. the off-road park in the hill valley north of Kessler Quarry. Lines: mud_trails.py. Everything follows the hills; only the bed of a trail is cut or filled.
h0 = h.copy(); PW = (772, 1240, -305, 278); net = json.loads((R / "tools/mud_trails.json").read_text()); LOT = (1057., -151.); BOWL = (905., 18.); PIT = (895., 13.); BANK = (874., 30.); i0, i1, j0, j1 = (int((v + 1280) / C) for v in PW); W = (slice(j0, j1), slice(i0, i1))
hb = h.copy(); w = (slice(j0 - 20, j1 + 20), slice(i0 - 20, min(N, i1 + 20))); hb[w] = blur(h[w], 3); gyb, gxb = np.gradient(hb, C); LZ = float(at(hb, *LOT))


def lay_line(p, limit, pins, closed=False, ends=(True, True), slide=70):
    """A line for cars: corners rounded, then moved across the slope to where the ground has the right height, and its height profile."""
    p = np.array(p, float); p = np.vstack([p, p[:1]]) if closed and np.hypot(*(p[0] - p[-1])) > 2 else p; l = spline(p, step=2.0)
    def soften(l, n):
        for _ in range(n):
            q = l.copy(); q[1:-1] = (l[:-2] + l[1:-1] * 2 + l[2:]) / 4
            if closed: q[0] = q[-1] = (l[-2] + l[0] * 2 + l[1]) / 4
            l = q
        return l
    def prof(l, step):
        g = at(hb, *l.T); n = int(18 / step); z = smooth1(g, n // 2, False); pp = [(0 if i == 0 else len(l) - 1, v) for i, v in pins]
        if closed: v = (z[0] + z[-1]) / 2; pp = pp or [(0, v), (len(l) - 1, v)]
        z = graded(z, limit, step, pp); s_ = smooth1(z, max(1, int(4 / step))); k = np.arange(len(l)) * step; w_ = S(0, 12, k) * S(0, 12, k[-1] - k); return z * (1 - w_) + s_ * w_
    l = soften(l, 26)
    for _ in range(slide):
        z = prof(l, 2.0); off = z - at(hb, *l.T); q = np.gradient(l, axis=0); q /= np.hypot(*q.T)[:, None]; nx, ny = -q[:, 1], q[:, 0]; gr = at(gxb, *l.T) * nx + at(gyb, *l.T) * ny; k = np.arange(len(l)); hold = 1 if closed else S(0, 12, k) * S(0, 12, len(l) - 1 - k)
        l = l + np.c_[nx, ny] * (np.clip(off * gr / (gr * gr + .12), -1, 1) * .3 * hold)[:, None]; l = soften(l, 1); l = spline(l, step=2.0)
    l = spline(soften(l, 16), step=1.0); return l, prof(l, 1.0)


def join(l, x, y): k = int(np.hypot(l[0][:, 0] - x, l[0][:, 1] - y).argmin()); return (*l[0][k], float(l[1][k]))
north = np.array(next(r for r in roads if r["id"] == "t_north")["pts"]); NET = {}
NET["door"] = lay_line([north[-3][:2], (1029, -163.4), (1041, -159), LOT], .13, [(0, float(north[-3][2])), (1, LZ)], slide=0)
NET["green"] = lay_line(net["green"], .165, [], True); a = join(NET["green"], 1062, 8); NET["gate"] = lay_line([LOT] + net["gate"][2:-1] + [a[:2]], .165, [(0, LZ), (1, a[2])])
a, b = join(NET["green"], *net["black"][0]), join(NET["gate"], *net["black"][-1]); NET["black"] = lay_line([a[:2]] + net["black"][1:-1] + [b[:2]], .30, [(0, a[2]), (1, b[2])], slide=30)
a, b = join(NET["green"], *net["spine"][0]), join(NET["green"], *net["spine"][-1]); NET["spine"] = lay_line([a[:2]] + net["spine"][1:-1] + [b[:2]], .28, [(0, a[2]), (1, b[2])], slide=30)
a = join(NET["green"], *net["climb"][0]); NET["climb"] = lay_line([a[:2]] + net["climb"][1:], .165, [(0, a[2])]); VP = NET["climb"][0][-1]; VZ = float(NET["climb"][1][-1])
lot = np.hypot(np.maximum(0, np.abs(X - LOT[0]) - 10), np.maximum(0, np.abs(Y - LOT[1]) - 5)) - 6 + n24 * 6 + fine * 3.5; h += (LZ + fine * .05 - h) * S(12, 1, lot)
def rest(n, inside, z0):   # level where the trail lies on a level place, from there on its own grade
    l, z = NET[n]; k = np.arange(len(l)); on = inside(l); lim = .17; d = np.abs(k[:, None] - k[on][None]).min(1) if on.any() else np.full(len(l), 999); z = np.clip(z, z0 - d * lim, z0 + d * lim); s_ = smooth1(z, 3); s_[0], s_[-1] = z[0], z[-1]; NET[n] = (l, s_)
rest("door", lambda l: at(lot, *l.T) < -1.5, LZ); rest("gate", lambda l: at(lot, *l.T) < 5, LZ)
rest("climb", lambda l: np.hypot(l[:, 0] - VP[0], l[:, 1] - VP[1]) < 10.5, VZ)
for n in ("black", "spine", "climb"):   # beside the trail it leaves or joins it shares the height of that one
    for o in ("green", "gate"):
        l, z = NET[n]; d = np.hypot(l[:, None, 0] - NET[o][0][None, :, 0], l[:, None, 1] - NET[o][0][None, :, 1]); on = d.min(1) < 6.0
        if on.any(): z = np.where(on, NET[o][1][d.argmin(1)], z); k = np.arange(len(l)); g = np.abs(k[:, None] - k[on][None]); u = g.min(1); zo = z[on][g.argmin(1)]; lim = dict(black=.30, spine=.26, climb=.17)[n]; z = np.clip(z, zo - u * lim, zo + u * lim); q = smooth1(z, 2); q[on] = z[on]; NET[n] = (l, q)
k = slice(6, 80); NET["north"] = (spline(north[k, :2], step=1.0), None); g = np.interp(np.linspace(0, 1, len(NET["north"][0])), np.linspace(0, 1, len(north[k])), north[k, 2]); NET["north"] = (NET["north"][0], graded(smooth1(g, 4), .165, 1.0, [(0, float(north[6, 2])), (len(g) - 1, float(north[79, 2]))]))   # the first rise of the Bench Trail had a hump of half a metre
HALF = dict(north=2.6, door=2.7, green=2.5, gate=2.5, black=2.3, spine=2.3, climb=2.3); GRID = {}; wsum, zsum, dn = 0, 0, np.full(X[W].shape, 1e9); who = np.full(X[W].shape, -1); near_i = np.zeros(X[W].shape, int); near_o = np.zeros(X[W].shape); mudw = np.zeros(X[W].shape); names = list(NET); mud = {}; bump = {}; strips = []; holes = []
seg_dir = {}
for n, (l, z) in NET.items(): q = np.gradient(l, axis=0); seg_dir[n] = q / np.hypot(*q.T)[:, None]
for n, (l, z) in NET.items():   # mud where water gathers: low ground, away from joints and from anything steep
    k = np.arange(len(l)); g = np.abs(np.gradient(smooth1(z, 6))); gate_ = S(-.30, -.16, fbm(k / 26 + 7 * len(l), k * 0. + 2, 2)); ease = S(9, 15, k) * S(9, 15, len(l) - 1 - k)   # dry stretches in between
    m = dict(green=S(.21, .16, g) * gate_, spine=S(83.5, 80, z) * S(.17, .12, g), black=S(.17, .11, g), climb=S(230, 200, k) * S(.24, .19, g) * gate_).get(n, np.zeros(len(l))) * ease
    if n != "green":
        for x, y in (NET["green"][0][0], NET["green"][0][-1]): m = m * S(8, 14, np.hypot(l[:, 0] - x, l[:, 1] - y))
    else:
        for o in ("gate", "climb"): x, y = NET[o][0][-1 if o == "gate" else 0]; m = m * S(8, 14, np.hypot(l[:, 0] - x, l[:, 1] - y))
        for x, y in (net["black"][0], net["spine"][0], net["spine"][-1]): m = m * S(8, 14, np.hypot(l[:, 0] - x, l[:, 1] - y))
    m = smooth1(m, 3); mud[n] = m; b = np.zeros(len(l)); on = m > .5; e = np.flatnonzero(np.diff(np.r_[0, on.astype(int), 0]))
    for s0, s1 in zip(e[::2], e[1::2]):
        if s1 - s0 < 14: m[max(0, s0 - 8):s1 + 8] = 0; continue
        strips.append((n, int(s0), int(s1)))
        for c in range(s0 + 11, s1 - 9, 21): dp, hf = (.62, 4.6) if (c // 21) % 2 else (.44, 3.4); dp *= dict(spine=.78, green=.55, climb=.42).get(n, 1); b -= dp * np.exp(-((k - c) / hf) ** 2 * 2) * m; holes.append((n, int(c), dp, hf))
    bump[n] = b
for q, (n, (l, z)) in enumerate(NET.items()):
    _, dist, idx, off = nearest(l, *PW); GRID[n] = (dist, idx, off); e = np.maximum(0, dist - HALF[n]); ww = (4 if n in ("green", "gate", "climb") else 1) / (e + .35) ** 3; wsum = wsum + ww; zsum = zsum + ww * z[idx]; m = e < dn; dn = np.where(m, e, dn); who = np.where(m, q, who); near_i = np.where(m, idx, near_i); near_o = np.where(m, off, near_o); mudw = np.maximum(mudw, mud[n][idx] * S(9, 3, dist))
zz = zsum / wsum; q, m = h[W], n24[W]; away = np.maximum(0, dn - .5); steep_ok = np.isin(who, [names.index("climb"), names.index("black")])
v = np.clip(q, zz - away * (np.where(steep_ok, .62, .45) + m * .12) - away ** 2 * .006, zz + away * (np.where(steep_ok, .8, .55) + m * .4) + away ** 2 * .02); v = np.where(away <= 0, zz + fine[W] * .1, v); h[W] = v + (q - v) * S(24, 34, away)
for n in names:   # holes, moguls and the off-camber stretch
    dist, idx, off = GRID[n]; k = S(HALF[n] + 2.4, HALF[n] - .4, dist); s_ = np.arange(len(NET[n][0])); add = bump[n][idx]
    if n == "spine": c = int(len(s_) * .74); on = S(c - 18, c - 12, s_) * S(c + 18, c + 12, s_) * (1 - mud[n]); add = add + on[idx] * .20 * np.sin(idx * 2 * np.pi / 6.5 + np.sign(off) * np.pi / 2 * np.clip(np.abs(off) / .8, 0, 1)); c = int(len(s_) * .30); on = S(c - 20, c - 10, s_) * S(c + 20, c + 10, s_); add = add + on[idx] * np.clip(off, -3.5, 3.5) * .17
    h[W] += add * k * (who == names.index(n))
# the mud bowl: the lowest hollow of the valley, 46 m across, soft banks; in it the winch-out pit with its long easy side to the east
pb = np.hypot((X - BOWL[0]) / 24, (Y - BOWL[1]) / 20) + n24 * .40 + fine * .20 + fbm(X / 13 + 3, Y / 13, 3) * .75; B0 = float(np.median(hb[pb < .8])) - 1.0; floor = B0 + fbm(X / 7.5 + 9, Y / 7.5, 3) * .60 + fbm(X / 2.7, Y / 2.7, 2) * .20; h += (floor - h) * S(1.18, .62, pb)
pq = np.hypot((X - PIT[0]) / np.where(X > PIT[0], 9.0, 6.0), (Y - PIT[1]) / 4.6) + fine * .34 + n24 * .25; h -= S(1.0, .22, pq) * .85
bk = np.hypot(X - BANK[0], Y - BANK[1]); h += (float(at(hb, *BANK)) - h) * S(8, 4, bk); vp = np.hypot(X - VP[0], Y - VP[1]); vpn = vp + n24 * 2; h += (VZ + fine * .06 - h) * S(17, 7.5, vpn)
raw = np.frombuffer((R / "tools/mountain_keep.bin").read_bytes(), "u1")[:1024 * 1024].reshape(1024, 1024) > 0; near_built = np.repeat(np.repeat(raw, 2, 0), 2, 1) | ((np.abs(X - 1028) < 1.6) & (Y > -225) & (Y < -110)); kb = np.zeros((N, N)); kb[w] = np.clip(blur(near_built[w].astype(float), 2) * 2, 0, 1); kb = np.maximum(kb, near_built); h = h * (1 - kb) + h0 * kb
for n, s0, s1 in strips: dist, idx, off = GRID[n]; k = S(s0, s0 + 4, idx) * S(s1, s1 - 4, idx); h[W] -= S(2.45, 1.55, dist) * .20 * k   # room for the rut strips
log["trails"] = {n: dict(metres=len(l) - 1, z=[round(float(z.min())), round(float(z.max()))], grade=round(float(np.abs(np.diff(z)).max() * 100)), cut=round(float((at(base, *l.T) - z).max()), 1), fill=round(float((z - at(base, *l.T)).max()), 1)) for n, (l, z) in NET.items()}; log["strips_m"] = [b - a for _, a, b in strips]
# ---- 4. painted ground
A, O, F = (cm & 31).astype(int), ((cm >> 5) & 31).astype(int), ((cm >> 10) & 255) / 255.; hole = (cm >> 18) & 1; gy, gx = np.gradient(h, C); slope = np.hypot(gx, gy)
grown = np.abs(h - base) > .5; dom = np.where(F > .5, O, A)


def lay(where, m, share):
    """Material m over what is there, with the given share. A cell holds two materials: the stronger of the old pair stays under it."""
    global A, O, F
    share = np.clip(share, 0, 1); q = where & (share > .02); u = np.where(F > .5, O, A); same = u == m; A = np.where(q, m, A); O = np.where(q, np.where(same, np.where(F > .5, O, O), u), O); F = np.where(q, np.where(same, 0, 1 - share), F)


full = lambda W, v, rest=1e9: (lambda a: (a.__setitem__(W, v), a)[1])(np.full((N, N), float(rest)))
# snow: one rule for here and for the ranges outside. Height, slope, noise, hollows.
LINE = 158.
sm = h.copy(); w = (slice(900, N), slice(0, N)); sm[w] = blur(h[w], 3); wide = np.hypot(*np.gradient(sm, C)); deep = h.copy(); deep[w] = blur(h[w], 8); deep2 = blur(h[w], 18); hollow = np.clip((deep - h) / 4, -1, 1) * .6; hollow[w] += np.clip((deep2 - h[w]) / 9, -1, 1) * .7; lean = wide * .55 + np.hypot(*np.gradient(h, C)) * .45; dry = 1 - S(330, 480, np.hypot(X + 880, Y + 700) + n24 * 60)
def snow(z, slope, n, wide_n, fine, hollow, dry):
    """Share of snow 0..1. The line lies at LINE, lower in gullies, higher on ribs and in the dry south-west; steep rock sheds it, less so the higher it stands, and not in its gullies and on its ledges."""
    line = S(-26, 16, z - LINE - dry * 62 + n * 34 + wide_n * 30 + fine * 11 + hollow * 21); bare = S(.92, 1.42, slope + fine * .55 + n * .42 - hollow * .62 - S(LINE + 14, LINE + 72, z) * .50)
    return line * (1 - bare)


cover = snow(h, lean, n24, n95, fine, hollow, dry); lay(cover > .03, SNOW, cover)
# drifts on the lee (east) side of ribs, the lookout rim and the track: soft low waves in the height
lee = np.clip(gx * -1, 0, 1) * cover * S(LINE, LINE + 14, h); dTr = full(wS, dS); drift = lee * .5 * np.clip(.4 + n24 * 1.6, 0, 1) + cover * S(2.6, 4, dTr) * S(8, 4.6, dTr) * np.clip(.15 + fbm(X / 9, Y / 9, 2) * 1.5, 0, 1) * .5
rim = S(11.2, 12.8, far) * S(17, 13.5, far) * np.clip(.35 + fbm(X / 5 + 7, Y / 5, 2) * 1.4, 0, 1) * .38 * S(60, 40, dTr) ; mouth = S(3.4, 5.5, dTr); h += (drift + rim * cover) * mouth * S(330, 285, r) * (far > 11)
h = np.where(hd < -.3, TOP - .42, np.where(hd < 1.4, np.minimum(h, TOP + .04), h))   # nothing of the ground inside the hut, no drift in front of its door
# tracks. e: distance from the wheel tracks' edge, made ragged by noise
def track(dist, idx, off, W, half, ragged=1.):
    e = full(W, dist - half) + (n24 * .9 + fine * .9) * ragged; wheel = np.abs(np.abs(full(W, off)) - .95) < .55; return e, wheel
e, wheel = track(dS, iS, oS, wS, 2.0); snowy = cover > .42
lay((e < 2.2) & ~snowy, DIRT, S(2.2, .3, e)); lay((e < 1.0) & wheel & ~snowy, GRAVEL, .8 * S(1., 0, e))
lay((e < 1.2) & snowy & wheel, GRAVEL, np.clip(.30 + fine * .35, .05, .46) * S(1.2, 0, e)); q = (e < 1.2) & snowy & (A == GRAVEL); A[q], O[q], F[q] = SNOW, GRAVEL, np.clip(.30 + fine[q] * .3, .04, .45)
q = (far < 13) & (cover > .2); lay(q, SNOW, np.clip(.86 + fine * .3, .6, 1)); log["snow_ha"] = round(float((cover > .5).sum() * C * C / 1e4), 2)
# the park: worn earth on the trails, churned mud in the hollows; the ground types run into each other through the noise
D_ = full(W, dn); offg = full(W, near_o); snowy = cover > .42; e = D_ + 2.0 - 2.0 + (n24 * 1.0 + fine * 1.1); wheel = np.abs(np.abs(offg) - .95) < .55
lay((e < 2.4) & ~snowy, DIRT, S(2.4, .2, e)); lay((e < .7) & wheel & ~snowy, GRAVEL, .62 * S(.7, -.6, e)); lay((e < 1.0) & snowy & wheel, GRAVEL, np.clip(.30 + fine * .35, .05, .46) * S(1.0, 0, e)); q = (e < 1.0) & snowy & (A == GRAVEL) & (D_ < 9); A[q], O[q], F[q] = SNOW, GRAVEL, np.clip(.30 + fine[q] * .3, .04, .45)
MW = full(W, mudw, 0); em = np.where(MW > .02, D_ + (1 - MW) * 7 + n24 * 3.4 + fine * 2.6, 99); eb = (pb - 1.02) * 21 + fine * 2.8
for tx, ty, bx_, by_ in ((936, 52, 912, 28), (941, 4, 914, 10)):   # wet tracks that cars drag in and out between bowl and loop
    p = NET["green"][0][int(np.hypot(NET["green"][0][:, 0] - tx, NET["green"][0][:, 1] - ty).argmin())]; q = np.array([bx_, by_]) - p; u = np.clip(((X - p[0]) * q[0] + (Y - p[1]) * q[1]) / (q @ q), 0, 1); eb = np.minimum(eb, np.hypot(X - p[0] - q[0] * u + n24 * 5, Y - p[1] - q[1] * u) - 1.7 + fine * 2.6)
em = np.minimum(em, eb); lay(em < 9, DIRT, S(9, 3.4, em)); lay(em < 3.4, MUD, S(3.4, 1.4, em)); q = (MW > .8) & (D_ < .3); A[q], O[q], F[q] = MUD, DIRT, 0
el = lot * 1.1 + n24 * 2 + fine * 3; lay(el < 4.5, DIRT, S(4.5, 1., el) * .9); lay(el < 1.4, GRAVEL, S(1.4, -1.6, el)); q = np.minimum.reduce([np.abs(np.abs(np.hypot(X - LOT[0] - cx, Y - LOT[1] - cy) - cr) - .85) for cx, cy, cr in ((3, 2, 6.2), (-2, 9, 11.5), (6, -9, 12.5))]); lay((lot < 1) & (q < .8), DIRT, S(.8, .1, q + fine * .5) * np.clip(.62 + n24 * .9, .15, .8));   # where cars have turned
lay(bk + n24 * 3 + fine * 2 < 5, DIRT, S(5, 1.5, bk + n24 * 3 + fine * 2) * .6); PAD = (1045.8, -147.4)
q = full(W, (np.abs(h - base)[W] > .8) & (slope[W] > .8), 0) > 0; q &= (cover < .5) & (D_ > 1.5); lay(q, 2, S(.8, 1.2, slope + fine * .3))
# steep new ground on the lifted peak that is not under snow: rock and scree, where the painted ground no longer fits its slope
q = (r < 400) & (Y < 470) & (np.abs(h - base) > 3) & (cover < .5) & (full(wS, dS) > 4) & (slope > .95 + fine * .3); lay(q, 2, np.clip(S(.9, 1.35, slope + fine * .3), 0, 1))
q = (r < 400) & (Y < 470) & (h > LINE - 22 + n24 * 26) & (cover < .5) & ((A == GRASS) | (A == 5)) & (full(wS, dS) > 3); O[q & ((O == GRASS) | (O == 5))] = 10; A[q] = 10   # no meadow just under the snow line
packed = (A.astype(np.uint32) | O.astype(np.uint32) << 5 | np.clip(np.round(F * 255), 0, 255).astype(np.uint32) << 10 | hole << 18)
changed = (np.abs(h - base) > .001); hm = np.where(changed, np.clip((h - LOW) / HIGH * 65535, 0, 65535).astype(np.uint16), u16).astype("<u2")
edge = np.maximum(np.abs(X), np.abs(Y)) > 1235; assert not (changed & edge).any(), "the rim must stay"
q = np.where(near_built, np.abs(h - base), 0); k = np.unravel_index(q.argmax(), q.shape); log["built_moved"] = [round(float(q[k]), 3), float(X[k]), float(Y[k]), int((q > .05).sum())]
h.astype("<f4").tofile(B / "mudsnow_height.f32"); hm.tofile(B / "mudsnow_height.u16"); packed.astype("<u4").tofile(B / "mudsnow_control.u32")
# ---- 5. rut strips: finer than the terrain grid can be. A strip lies 20 cm above its bed; its edges and both ends run under the mud beside it.
offs = np.array([-3.0, -2.35, -1.85, -1.5, -1.2, -.95, -.7, -.45, 0, .45, .7, .95, 1.2, 1.5, 1.85, 2.35, 3.0]); mats = []
for n, s0, s1 in strips:
    l, sd = NET[n][0], np.c_[-seg_dir[n][:, 1], seg_dir[n][:, 0]]; m = np.arange(s0, s1 + 1); wob = fbm(m / 13 + s0, m * 0. + 3, 3) * .55; dl = .15 + np.clip(fbm(m / 17 + 40 + s0, m * 0. + 8, 3) * .16, -.06, .10); dr = .15 + np.clip(fbm(m / 15 + 90 + s0, m * 0. + 2, 3) * .16, -.06, .10); rows = []
    for q, k in enumerate(m):
        tp = float(S(-.5, 4.5, min(q, len(m) - 1 - q))); o = offs + wob[q] * np.clip(1 - np.abs(offs) / 3.0, 0, 1); g = at(h, l[k, 0] + sd[k, 0] * offs, l[k, 1] + sd[k, 1] * offs); lift = np.interp(np.abs(offs), [0, 1.5, 2.35, 3.0], [.20, .20, .07, -.28])
        rut = -dl[q] * np.exp(-((offs + .82) / .24) ** 4) - dr[q] * np.exp(-((offs - .82) / .24) ** 4) + .05 * np.exp(-((np.abs(offs) - 1.45) / .28) ** 2) + .03 * np.exp(-(offs / .35) ** 2); px, py = l[k, 0] + sd[k, 0] * o, l[k, 1] + sd[k, 1] * o
        rows.append(np.c_[px, py, g + (lift + rut + fbm(px / 1.1, py / 1.1, 2) * .05 * (np.abs(offs) < 2.4) + .28) * tp - .28])
    mats.append(np.array(rows))
allrows = np.vstack([m.reshape(-1, 3) for m in mats]) if mats else np.full((1, 3), 1e6)
def surf(px, py):
    q = np.hypot(allrows[:, 0] - px, allrows[:, 1] - py); n4 = q.argpartition(4)[:4]
    return max(float(at(h, px, py)), float((allrows[n4, 2] / (q[n4] + .02)).sum() / (1 / (q[n4] + .02)).sum())) if q.min() < .8 else float(at(h, px, py))
puddles = []; jj = lambda v: int((v + 1280) / C)
def flood(cen, level, e, reach, most, bottom):
    grid = {(a, b): surf(cen[0] + a * e, cen[1] + b * e) for a in range(-reach, reach + 1) for b in range(-reach, reach + 1)}; first = min(((a, b) for a, b in grid if abs(a) < 4 and abs(b) < 4), key=grid.get)
    while True:   # the water falls until it stays in its hole
        seen, todo = {first}, [first]
        while todo:
            a, b = todo.pop()
            for c in ((a + 1, b), (a - 1, b), (a, b + 1), (a, b - 1)):
                if c in grid and c not in seen and grid[c] < level + .01: seen.add(c); todo.append(c)
        if len(seen) * e * e < most and max(max(abs(a), abs(b)) for a, b in seen) < reach or level < bottom: break
        level -= .015
    if len(seen) * e * e < 3 or len(seen) * e * e >= most: return
    wet = {(a + u, b + v) for a, b in seen for u in (-1, 0, 1) for v in (-1, 0, 1)}; puddles.append(dict(z=level, e=e, cells=[[round(float(cen[0] + a * e), 2), round(float(cen[1] + b * e), 2)] for a, b in wet], area=round(len(seen) * e * e, 1)))
for n, c, dp, hf in holes: p = NET[n][0][c]; b = surf(*p); flood(p, b + min(.34, dp * .55), .6, int((hf + 3) / .6), hf * 10, b - .1)
flood(np.array(BOWL), B0 + .10, 1.0, 27, 620, B0 - .5); flood(np.array(PIT), float(at(h, *PIT)) + .62, .6, 16, 75, float(at(h, *PIT)) + .1); log["puddles_m2"] = [q["area"] for q in puddles]
# ---- 6. things: [model, x, y, z, yaw, scale, tilt pitch, tilt roll, version, "low"]
rng = np.random.default_rng(77); things = []; texts = []; G = lambda x, y: float(at(h, x, y)); deg = lambda v: math.degrees(math.atan2(v[1], v[0]))
def put(m, x, y, up=0., yaw=0., scale=1., pitch=0., roll=0., version=None, z=None): things.append([m, float(x), float(y), float((G(x, y) if z is None else z) + up), float(yaw), float(scale), float(pitch), float(roll), version])
def text(t_, x, y, z, yaw, up, front, size, gold=False): texts.append([t_, float(x), float(y), float(z), float(yaw), up, front, size, bool(gold)])
def beside(n, k, off): l = NET[n][0]; k = max(0, min(len(l) - 1, int(k))); q = seg_dir[n][k]; return l[k] + np.array([-q[1], q[0]]) * off
bl, bz = NET["black"]; g = np.abs(np.gradient(smooth1(bz, 4))); step = int(g[20:-20].argmax()) + 20   # logs before the natural rock step, stones on it
for k in range(4): q = beside("black", step - 26 + k * 4.5, rng.uniform(-.3, .3)); put("driftwood_log", *q, yaw=deg(seg_dir["black"][step - 26 + int(k * 4.5)]) + 90 + rng.uniform(-9, 9), z=G(*q)); things[-1].append("low")
for k in range(8): f = rng.uniform(-1.6, 1.6); q = beside("black", step - 4 + k * 2.2, f); put("boulder_flat", *q, yaw=rng.uniform(0, 360), scale=rng.uniform(.32, .44), z=G(*q) - .13); things[-1].append("low")
for k, f, m, c in ((step - 8, 5.0, "boulder_big", .9), (step + 6, -5.2, "boulder_sharp", .8), (step + 14, 5.4, "boulder_big", 1.1)): put(m, *beside("black", k, f), up=-.35, yaw=rng.uniform(0, 360), scale=c)
for n in ("green", "spine", "gate"):   # marker posts outside the sharp bends only
    l = NET[n][0]; a = np.unwrap(np.arctan2(seg_dir[n][:, 1], seg_dir[n][:, 0])); bend = smooth1(np.gradient(a), 4); last = -40
    for k in range(12, len(l) - 12):
        if abs(bend[k]) > .055 and k - last > 26 and abs(bend[k]) == np.abs(bend[k - 6:k + 7]).max():
            q = beside(n, k, -np.sign(bend[k]) * 4.3); last = k
            if min(float(np.hypot(*(NET[o][0] - q).T).min()) for o in names) > 3.4: put("post_fence", *q, up=-1.12, yaw=deg(seg_dir[n][k]), pitch=rng.uniform(-3, 3)); put("tyre_old", *(beside(n, k + 3, -np.sign(bend[k]) * 4.5)), up=-.09, yaw=rng.uniform(0, 360), version="dusty")
def trailsign(n, k, off, a_, b_, back=True):
    q = beside(n, k, off); v = seg_dir[n][int(k)] * (-1 if back else 1); yaw = deg(v) + 90; put("sign_timber_post", *q, up=-.03, yaw=yaw, version="green"); z = G(*q) - .03; text(a_, *q, z, yaw, 1.35, .098, .046, True); text(b_, *q, z, yaw, 1.20, .098, .026)
Ln = lambda n: int(round((len(NET[n][0]) - 1) / 10.) * 10)
trailsign("green", 10, 4.4, "GREEN LOOP", f"EASY  -  {Ln('green')} m"); trailsign("black", 9, 4.0, "BLACK STEPS", "HARD  -  ROCK AND LOGS"); trailsign("spine", 10, 4.0, "THE SPINE", "HARD  -  OFF CAMBER"); trailsign("climb", 10, 4.0, "SNOW CLIMB", f"{Ln('climb')} m TO EAST RIM"); trailsign("black", len(bl) - 10, 4.0, "BLACK STEPS", "HARD  -  ROCK AND LOGS", False)
bx, by = LOT[0] + 14.5, LOT[1] - 6.5; put("signboard_trail", bx, by, yaw=270 + 22); bz_ = G(bx, by); text("KESSLER MUD PARK", bx, by, bz_, 292, 1.71, .056, .076); text("GREEN EASY  -  BLACK HARD", bx, by, bz_, 292, 1.43, .056, .054); text(f"SNOW CLIMB  {round(VZ)} m HIGH", bx, by, bz_, 292, 1.15, .056, .058, True)
for k in range(3): put("log_kerb", LOT[0] + 11.5 - k * 1.3, LOT[1] + 4.2 + k * 3.4, yaw=112 + rng.uniform(-5, 5), version="dark" if k == 1 else None)
for k in range(4): put("log_kerb", LOT[0] - 5 + k * 4.4, LOT[1] - 10.2 + (k % 2) * .5, yaw=rng.uniform(-6, 6))
q = (806.5, -283.); put("signpost_board", *q, yaw=0); text("MUD PARK", *q, G(*q), 0, 1.56, .06, .078); text("BENCH TRAIL", *q, G(*q), 0, 1.34, .06, .058, True)
sx, sy = way[7]; put("signpost_board", sx, sy + 4.2, yaw=0); text("HARLAN PEAK", sx, sy + 4.2, G(sx, sy + 4.2), 0, 1.56, .06, .062); text("SNOW TRACK 850 m", sx, sy + 4.2, G(sx, sy + 4.2), 0, 1.34, .06, .046, True)
put("bench_log_split", BANK[0] - 1.2, BANK[1], yaw=90 - 12); put("log_kerb", BANK[0] + 3.0, BANK[1] - 1.4, yaw=84); put("log_kerb", BANK[0] + 2.9, BANK[1] + 1.4, yaw=95)
put("rinse_frame", *PAD, yaw=90, z=LZ + .05); put("drain_channel", PAD[0] - 1.5, PAD[1], yaw=90, z=LZ + .052); put("hose_post", PAD[0] + 1.6, PAD[1] + 3.1, yaw=0, z=G(PAD[0] + 1.6, PAD[1] + 3.1) - .02); q = (PAD[0] + 4.7, PAD[1] + 2.9); put("sign_timber_post", *q, yaw=90, version="green"); text("RINSE", *q, G(*q), 90, 1.35, .098, .055); text("BEFORE THE ROAD", *q, G(*q), 90, 1.20, .098, .026, True)
wp = [(PIT[0] - 13.5, PIT[1] - 4.2), (PIT[0] - 13., PIT[1] + 3.6)]
for q in wp: put("winch_post", *q, up=-.05, yaw=90 + rng.uniform(-8, 8), version="dark")
q = (PIT[0] + 22., PIT[1] - 13.); put("sign_timber_post", *q, yaw=70, version="green"); text("WINCH PIT", *q, G(*q), 70, 1.35, .098, .046, True); text("DEEP  -  WAY OUT EAST", *q, G(*q), 70, 1.20, .098, .024)
put("signboard_trail", VP[0] + 4.5, VP[1] + 5.2, up=-.05, yaw=0); q = (VP[0] + 4.5, VP[1] + 5.2); text("EAST RIM", *q, G(*q) - .05, 0, 1.71, .056, .088); text(f"{round(VZ)} m ABOVE THE SEA", *q, G(*q) - .05, 0, 1.43, .056, .058); text("QUARRY  -  FOUNDRY  -  LAKE", *q, G(*q) - .05, 0, 1.15, .056, .042, True)
put("bench_log_whole", VP[0] + 1.0, VP[1] - 3.2, up=-.04, yaw=-25); put("cairn_small", VP[0] + 6.6, VP[1] - 1.5, up=-.05, yaw=40)
for a in (222, 248, 274, 300): put("log_kerb", VP[0] + math.cos(math.radians(a)) * 6.8, VP[1] + math.sin(math.radians(a)) * 6.8, up=-.09, yaw=a + 90 + rng.uniform(-4, 4), scale=1.3, version="dark" if a == 248 else None)
masts = [(1052., -138.5, 275.), (924.5, 40., 228.), (886., -7., 48.), (1019.5, 107., 215.)]
for x, y, a in masts: put("mast_flood", x, y, up=-.08, yaw=a + 90)
# the lookout: the sign and the cairn at the back, a bench to the south-west, a rail of posts along the drop
put("cairn_tall", PEAK[0] + 8.6, PEAK[1] + 5.6, up=-.06, yaw=200, version="dark"); put("signboard_trail", PEAK[0] + 3.4, PEAK[1] + 8.8, up=-.05, yaw=0); put("bench_log_whole", PEAK[0] - 5.4, PEAK[1] - 4.6, up=-.04, yaw=-45)
rail = []
for k in range(7): a = 184 + k * 18.5; put("log_kerb", PEAK[0] + math.cos(math.radians(a)) * 10.4, PEAK[1] + math.sin(math.radians(a)) * 10.4, up=-.11, yaw=a + 90 + rng.uniform(-4, 4), scale=1.35, version="dark" if k % 3 == 1 else None)
for a, m, k in ((322, "boulder_sharp", .8),): put(m, PEAK[0] + math.cos(math.radians(a)) * 12.5, PEAK[1] + math.sin(math.radians(a)) * 12.5, up=-.4, yaw=a * 3, scale=k)

poles = 0
for line, zl_, stop in ((way, zt, PEAK), (NET["climb"][0][::2], NET["climb"][1][::2], VP)):
    tw = np.gradient(line, axis=0); tw /= np.hypot(*tw.T)[:, None]; bend = np.abs(np.gradient(np.unwrap(np.arctan2(tw[:, 1], tw[:, 0]))) / 2.0); nxt = 0.
    for k in range(len(line)):
        if zl_[k] < LINE - 6 or k * 2 < nxt or np.hypot(*(line[k] - np.array(stop))) < 15: continue
        n_ = np.array([-tw[k, 1], tw[k, 0]]); a, b = line[k] + n_ * 9, line[k] - n_ * 9; o = n_ if at(h, *a) < at(h, *b) else -n_; q = line[k] + o * 3.05
        if np.hypot(*(line - q).T).min() < 2.7: continue
        put("snow_pole", *q, yaw=deg(tw[k]) + 90, pitch=rng.uniform(-3, 3), roll=rng.uniform(-3, 3)); nxt = k * 2 + (10 if bend[max(0, k - 2):k + 6].max() > .03 else 17); poles += 1
log["poles"] = poles; plants = []
KEEP = [(x, y, 3.2) for x, y, _ in masts] + [(x + math.cos(math.radians(a)) * 9, y + math.sin(math.radians(a)) * 9, 6) for x, y, a in masts] + [(PIT[0] + 22, PIT[1] - 13, 3), (bx, by, 4), (*wp[0], 4), (*wp[1], 4), (806.5, -283, 3)]
# what has to go: 1 everything (tracks, lot), 2 trees and grass under snow, 3 thinned out near the line
clear = np.zeros((N, N), np.uint8); clear[(cover > .10) & (h > LINE - 24)] = 3; clear[cover > .34] = 2; clear[(D_ < 1.9) | (full(wS, dS) < 4.4) | (lot < 6) | (pb < 1.12) | (bk < 6.5) | (vp < 10) | (far < 15) | (hd < 3.5) | (pd < 1.5)] = 1
for a, b, c in KEEP: clear[np.hypot(X - a, Y - b) < c] = 1
clear.tofile(B / "mudsnow_clear.u8"); touched = ((np.abs(h - base) > .004) | (clear > 0)).astype(np.uint8); touched.tofile(B / "mudsnow_touched.u8")
json.dump(dict(strips=[np.round(m, 3).tolist() for m in mats], puddles=puddles, things=things, texts=texts, plants=plants, top=TOP, pad=[*PAD, LZ], hut=[*HUT, TOP], ice=[*POND, ICE], masts=[[x, y, G(x, y), a] for x, y, a in masts], board=[PEAK[0] + 3.4, PEAK[1] + 8.8, G(PEAK[0] + 3.4, PEAK[1] + 8.8) - .05]), open(B / "mudsnow_places.json", "w"))
# the new tracks join roads.json as trails, so that nature.cs keeps them clear and eye.py can stand on them
def entry(id, name, half, l, z): q = np.gradient(l, axis=0); q /= np.hypot(*q.T)[:, None]; return dict(id=id, name=name, half=half, pts=[[float(a), float(b), float(c), float(d), float(e), 0.] for (a, b), c, (d, e) in zip(l, z, q)])
NAMES = dict(door="Mud Park Way In", gate="Mud Park Access", green="Green Loop", black="Black Steps", spine="The Spine", climb="Snow Climb")
extra = [entry("t_summit", "Harlan Peak Track", 2.2, way, zt)] + [entry("t_mud_" + n, NAMES[n], HALF[n], l[::2], (z + bump[n])[::2]) for n, (l, z) in NET.items() if n != "north"]
(B / "mudsnow_roads.json").write_text(json.dumps(roads + extra), "utf-8")
print(json.dumps(log))
if "pic" in sys.argv:
    col = np.array([[104, 128, 70], [128, 134, 84], [128, 122, 112], [124, 104, 80], [140, 134, 124], [98, 90, 60], [110, 110, 100], [128, 104, 74], [96, 80, 58], [196, 180, 146], [134, 116, 90], [74, 54, 36], [236, 242, 250]], float); mix = col[A] * (1 - F[..., None]) + col[O] * F[..., None]; light = np.clip(.72 + (np.gradient(h, C)[1] * -.45 + np.gradient(h, C)[0] * .45), .15, 1.15)[..., None]
    for name, x0, x1, y0, y1, k in (("plan_peak", -260, 500, 90, 480, 2), ("plan_park", 780, 1240, -178, 278, 3)):
        i0, i1, j0, j1 = (jj(v) for v in (x0, x1, y0, y1)); a = np.repeat(np.repeat((mix * light)[j0:j1, i0:i1], k, 0), k, 1)
        for m, px, py, *_ in things:
            u, v = int(((px + 1280) / C - i0) * k), int(((py + 1280) / C - j0) * k)
            if 2 < u < a.shape[1] - 3 and 2 < v < a.shape[0] - 3: a[v - 1:v + 2, u - 1:u + 2] = (230, 40, 200)
        a = np.clip(a[::-1], 0, 255).astype(np.uint8); H, W = a.shape[:2]; q = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d)); (B / f"mudsnow_{name}.png").write_bytes(b"\x89PNG\r\n\x1a\n" + q(b"IHDR", struct.pack(">IIBBBBB", W, H, 8, 2, 0, 0, 0)) + q(b"IDAT", zlib.compress(b"".join(b"\0" + a[j].tobytes() for j in range(H)), 6)) + q(b"IEND", b""))
