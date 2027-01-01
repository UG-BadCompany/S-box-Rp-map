"""Makes two seamless ground texture sets for the mountains and their .tmat files. Own work, no source images. Run: python blender_run.py make_rock.py
rock: one tile covers about 23 m, so that a mountainside shows blocks, joints and stains and no wallpaper; the finer engine rock is mixed in by world.cs.
scree: stony earth for talus and desert, one tile about 11 m."""
import json, struct, zlib
from pathlib import Path
import numpy as np
N = 1024; OUT = Path(__file__).resolve().parents[1] / "ironvale_county" / "Assets" / "materials" / "ironvale_terrain"
y, x = np.mgrid[0:N, 0:N] / N


def png(name, a):
    a = np.clip(a, 0, 255).astype(np.uint8); ch = 1 if a.ndim == 2 else 3; raw = b"".join(b"\0" + a[j].tobytes() for j in range(N)); c = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d))
    (OUT / name).write_bytes(b"\x89PNG\r\n\x1a\n" + c(b"IHDR", struct.pack(">IIBBBBB", N, N, 8, 2 if ch == 3 else 0, 0, 0, 0)) + c(b"IDAT", zlib.compress(raw, 6)) + c(b"IEND", b""))


def noise(u, v, n, seed):
    """Seamless value noise, -1..1, n cells across the tile."""
    g = np.random.default_rng(seed).uniform(-1, 1, (n, n)); a, b = u * n, v * n; i, j = np.floor(a).astype(int), np.floor(b).astype(int); f, h = a - i, b - j; f = f * f * (3 - 2 * f); h = h * h * (3 - 2 * h)
    p = lambda jj, ii: g[jj % n, ii % n]; return (p(j, i) * (1 - f) + p(j, i + 1) * f) * (1 - h) + (p(j + 1, i) * (1 - f) + p(j + 1, i + 1) * f) * h


def fbm(u, v, n, o, seed): return sum(noise(u, v, n * 2 ** k, seed + k) * .5 ** (k + 1) for k in range(o))


def cells(u, v, n, seed):
    """Seamless Worley: a value per block and the distance to its nearest joint."""
    r = np.random.default_rng(seed); px, py, val = r.random((n, n)), r.random((n, n)), r.random((n, n)); a, b = u * n, v * n; i, j = np.floor(a).astype(int), np.floor(b).astype(int); d1 = np.full(u.shape, 9.); d2 = d1.copy(); q = np.zeros(u.shape)
    for jj in (-1, 0, 1):
        for ii in (-1, 0, 1):
            m, k = (j + jj) % n, (i + ii) % n; d = np.hypot(i + ii + px[m, k] - a, j + jj + py[m, k] - b); near = d < d1; d2 = np.where(near, d1, np.minimum(d2, d)); q = np.where(near, val[m, k], q); d1 = np.where(near, d, d1)
    return q, (d2 - d1) / n


def write(name, col, h, rough, bump, scale, strength, surface):
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * bump; dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * bump; l = np.sqrt(dx * dx + dy * dy + 1); low = sum(np.roll(np.roll(h, a, 0), b, 1) for a in (-12, 0, 12) for b in (-12, 0, 12)) / 9
    h8 = (h - h.min()) / (h.max() - h.min()) * 255; ao = 225 + np.clip(h - low, -1, .2) * 190
    png(f"{name}_color.png", col); png(f"{name}_normal.png", np.dstack([(-dx / l + 1) * 127.5, (dy / l + 1) * 127.5, (1 / l + 1) * 127.5])); png(f"{name}_rough.png", rough); png(f"{name}_height.png", h8); png(f"{name}_ao.png", ao)
    P = f"materials/ironvale_terrain/{name}_"; print(name, "mean colour", col.reshape(-1, 3).mean(0).round())
    (OUT / f"{name}.tmat").write_text(json.dumps({"AlbedoImage": P + "color.png", "RoughnessImage": P + "rough.png", "NormalImage": P + "normal.png", "HeightImage": P + "height.png", "AOImage": P + "ao.png", "UVScale": scale, "Metalness": 0, "NoTiling": False, "NormalStrength": strength, "HeightBlendStrength": 1, "Surface": surface, "__references": [], "__version": 0}, indent=2), "utf-8")


grain = np.random.default_rng(5).normal(0, 1, (N, N))
# ---- rock face: blocks inside blocks, open joints, stained and bleached parts
u = x + fbm(x, y, 5, 6, 11) * .085; v = y + fbm(x, y, 5, 6, 21) * .085
b1, e1 = cells(u, v, 7, 31); b2, e2 = cells(u + noise(x, y, 9, 33) * .01, v, 21, 32); b3, e3 = cells(u, v, 58, 34)
joint = lambda e, w: np.clip(1 - e / w, 0, 1) ** 1.4
some = np.clip(.18 + fbm(x, y, 5, 4, 41) * 2.6, 0, 1)                         # joints open in some parts, closed in others
tilt = (b1 - .5) * 1.1 + (b2 - .5) * .55 + (b3 - .5) * .20 * some; rubble = fbm(x, y, 24, 5, 51)
h = tilt + rubble * .55 - joint(e1, .008) * .8 * (.12 + some) - joint(e2, .0040) * .35 * some - joint(e3, .0026) * .22 * some + grain * .012
broad, mid = fbm(x, y, 3, 3, 61), fbm(x, y, 9, 4, 71)
tone = 1 + (b1 - .5) * .24 + (b2 - .5) * .20 + (b3 - .5) * .11 + mid * .26 + rubble * .42 + grain * .03 - joint(e1, .007) * .34 * (.12 + some) - joint(e2, .0035) * .16 * some
rust = np.clip(fbm(x, y, 6, 4, 81) * 2.4 - .25 + (b2 - .5) * .5, 0, 1)[..., None]; pale = np.clip(broad * 2.2 - .1 + (b1 - .5) * .6, 0, 1)[..., None]; dark = np.clip(-fbm(x, y, 7, 5, 91) * 2.6 - .35, 0, 1)[..., None]
base = np.array([112., 105, 95]); base = base * (1 - rust * .45) + np.array([128., 100, 74]) * rust * .45; base = base * (1 - pale * .6) + np.array([143., 135, 121]) * pale * .6; base = base * (1 - dark * .5) + np.array([84., 82, 77]) * dark * .5
write("ironvale_rock", base * tone[..., None], h, 218 + mid * 24 + grain * 4, 3.0, 28, 1.0, "surfaces/default.surface")
# ---- stony earth: gravel and angular stones of three sizes on dry soil
u = x + fbm(x, y, 9, 3, 111) * .012; v = y + fbm(x, y, 9, 3, 121) * .012; col = np.array([133., 113, 86]) * (1 + fbm(x, y, 5, 5, 131)[..., None] * .34 + grain[..., None] * .035); h = fbm(x, y, 12, 5, 141) * .30 + grain * .02
for n, share, size, seed in ((78, .42, .48, 151), (34, .24, .50, 161), (14, .13, .46, 171)):
    q, e = cells(u, v, n, seed); near = np.clip(.5 + fbm(x, y, 4, 3, seed + 1) * 2, .15, 1.5); on = q < share * near; edge = np.clip(e * n / size * 2.2 - .35, 0, 1); body = (edge ** .5) * on; w = np.clip(body * 3, 0, 1)[..., None]
    k = ((q * 977.7) % 1)[..., None]; stone = np.array([118., 109, 95]) * (.78 + .5 * k) * (1 + rubble[..., None] * .25); rim = (on & (edge < .05) & (edge > 0))[..., None]; col = col * (1 - w) + stone * w - rim * 16; h = np.maximum(h, body * (12 / n) ** .5 * .75 + h * .4 * on)
write("ironvale_scree", col, h, 232 + grain * 5, 3.2, 14, .9, "surfaces/dirt.surface")
