"""Makes the wet mud and the wind-packed snow: seamless texture sets and .tmat files for the terrain, and .vmat files for the rutted mud strips and puddles of mud_snow.cs. Own work, no source images.
Run: python blender_run.py make_mud_snow.py   then python make_surfaces.py, python sb.py cs compile_mud_snow.cs
mud: one tile about 4.9 m. snow: about 9.8 m."""
import json, struct, zlib
from pathlib import Path
import numpy as np
N = 1024; A = Path(__file__).resolve().parents[1] / "ironvale_county" / "Assets"; OUT = A / "materials" / "ironvale_terrain"
y, x = np.mgrid[0:N, 0:N] / N


def png(name, a):
    a = np.clip(a, 0, 255).astype(np.uint8); H, W = a.shape[:2]; ch = 1 if a.ndim == 2 else 3; raw = b"".join(b"\0" + a[j].tobytes() for j in range(H)); c = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d))
    data = (b"\x89PNG\r\n\x1a\n" + c(b"IHDR", struct.pack(">IIBBBBB", W, H, 8, 2 if ch == 3 else 0, 0, 0, 0)) + c(b"IDAT", zlib.compress(raw, 6)) + c(b"IEND", b""))
    if not (OUT / name).exists() or (OUT / name).read_bytes() != data: (OUT / name).write_bytes(data)   # unchanged pictures stay untouched: a rewrite makes the open editor load them again


def noise(u, v, nx, ny, seed):
    """Seamless value noise, -1..1, nx by ny cells across the tile."""
    g = np.random.default_rng(seed).uniform(-1, 1, (ny, nx)); a, b = u * nx, v * ny; i, j = np.floor(a).astype(int), np.floor(b).astype(int); f, h = a - i, b - j; f = f * f * (3 - 2 * f); h = h * h * (3 - 2 * h)
    p = lambda jj, ii: g[jj % ny, ii % nx]; return (p(j, i) * (1 - f) + p(j, i + 1) * f) * (1 - h) + (p(j + 1, i) * (1 - f) + p(j + 1, i + 1) * f) * h


def fbm(u, v, nx, ny, o, seed): return sum(noise(u, v, nx * 2 ** k, ny * 2 ** k, seed + k) * .5 ** (k + 1) for k in range(o))


def write(name, col, h, rough, bump, scale, strength, surface):
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * bump; dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * bump; l = np.sqrt(dx * dx + dy * dy + 1); low = sum(np.roll(np.roll(h, a, 0), b, 1) for a in (-12, 0, 12) for b in (-12, 0, 12)) / 9
    h8 = (h - h.min()) / (h.max() - h.min()) * 255; ao = 228 + np.clip(h - low, -1, .2) * 150
    png(f"{name}_color.png", col); png(f"{name}_normal.png", np.dstack([(-dx / l + 1) * 127.5, (dy / l + 1) * 127.5, (1 / l + 1) * 127.5])); png(f"{name}_rough.png", rough); png(f"{name}_height.png", h8); png(f"{name}_ao.png", ao)
    P = f"materials/ironvale_terrain/{name}_"; print(name, "mean colour", col.reshape(-1, 3).mean(0).round())
    (OUT / f"{name}.tmat").write_text(json.dumps({"AlbedoImage": P + "color.png", "RoughnessImage": P + "rough.png", "NormalImage": P + "normal.png", "HeightImage": P + "height.png", "AOImage": P + "ao.png", "UVScale": scale, "Metalness": 0, "NoTiling": False, "NormalStrength": strength, "HeightBlendStrength": 1, "Surface": surface, "__references": [], "__version": 0}, indent=2), "utf-8")


grain = np.random.default_rng(9).normal(0, 1, (N, N))
# ---- mud: churned clods, smeared streaks, water standing in the low parts
u = x + fbm(x, y, 5, 5, 4, 11) * .06; v = y + fbm(x, y, 5, 5, 4, 21) * .06
clod = 1 - np.abs(fbm(u, v, 13, 13, 5, 31)) * 2.1; smear = fbm(u, v, 5, 26, 4, 41); big = fbm(x, y, 3, 3, 3, 51)
h = big * .9 + clod * .55 + smear * .35 + (1 - np.abs(fbm(u, v, 60, 60, 4, 71)) * 2) * .13 + grain * .02
wet = np.clip((np.quantile(h, .27) - h) * 4.5, 0, 1); h = np.maximum(h, np.quantile(h, .13)); damp = np.clip(.5 - h * .7 + fbm(x, y, 7, 7, 3, 61) * .8, 0, 1)
dry, dark, pool = np.array([79., 65, 50]), np.array([57., 46, 35]), np.array([43., 35, 27])
col = dry * (1 - damp[..., None]) + dark * damp[..., None]; col = col * (1 - wet[..., None]) + pool * wet[..., None]; col = col * (1 + (clod - .6)[..., None] * .26 + fbm(x, y, 40, 40, 4, 81)[..., None] * .30 + grain[..., None] * .05)
write("ironvale_mud", col, h, 205 - damp * 85 - wet * 95 + grain * 4, 4.2, 6, 1.0, "surfaces/ironvale/tw_mud.surface")
# ---- snow: long low wind ridges running across, crusted patches, fine grain
u = x + fbm(x, y, 4, 4, 4, 111) * .07; v = y + fbm(x, y, 4, 4, 4, 121) * .07
ridge = 1 - np.abs(fbm(u, v, 5, 17, 4, 131)) * 2; soft = fbm(x, y, 3, 4, 4, 141); crust = np.clip(fbm(x, y, 7, 9, 4, 151) * 2.4, 0, 1)
h = ridge * .5 + soft * .8 + fbm(u, v, 16, 40, 3, 161) * .16 * (1 - crust) + grain * .010
t = np.clip((h - h.mean()) / h.std() * .5 + .5, 0, 1)[..., None]
col = (np.array([146., 156, 172]) * (1 - t) + np.array([176., 181, 188]) * t) * (1 + grain[..., None] * .008 - crust[..., None] * .025)
write("ironvale_snow", col, h, 196 - crust * 46 + grain * 6, 2.2, 12, .8, "surfaces/ironvale/tw_snow.surface")
# the terrain itself uses ironvale_snow_wide.tmat: the same pictures at 23 m a tile (NoTiling draws straight seams close by), because the 9.8 m tile showed as honeycomb from far away
m = json.loads((OUT / "ironvale_snow.tmat").read_text("utf-8")); m["UVScale"] = 28; (OUT / "ironvale_snow_wide.tmat").write_text(json.dumps(m, indent=2), "utf-8")
m = json.loads((OUT / "ironvale_mud.tmat").read_text("utf-8")); m["UVScale"] = 11; (OUT / "ironvale_mud_wide.tmat").write_text(json.dumps(m, indent=2), "utf-8")   # used by the terrain, 8.9 m a tile
# ---- the same mud on the rutted strips, and the brown water in the holes
P = "materials/ironvale_terrain/ironvale_mud_"
png("ironvale_mudwater_color.png", np.full((16, 16, 3), (50, 39, 28))); png("ironvale_mudwater_rough.png", np.full((16, 16), 12))
D = A / "materials" / "ironvale_offroad"; D.mkdir(exist_ok=True)
(D / "mud_ruts.vmat").write_text(f'''// Generated by tools/make_mud_snow.py

Layer0
{{
	shader "shaders/complex.shader"

	TextureColor "{P}color.png"
	TextureNormal "{P}normal.png"
	TextureRoughness "{P}rough.png"
	g_flMetalness "0.000"

	PhysicsSurfaceProperties "surfaces/ironvale/tw_mud.surface"
}}
''', "utf-8")
(D / "mud_water.vmat").write_text('''// Generated by tools/make_mud_snow.py

Layer0
{
	shader "shaders/complex.shader"

	TextureColor "materials/ironvale_terrain/ironvale_mudwater_color.png"
	TextureRoughness "materials/ironvale_terrain/ironvale_mudwater_rough.png"
	g_flMetalness "0.000"
}
''', "utf-8")
