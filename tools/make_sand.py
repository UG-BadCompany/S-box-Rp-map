"""Makes the original seamless sand texture set and materials/ironvale_terrain/ironvale_sand.tmat. Own work, no source images."""
import array, json, math, random, struct, zlib
from sb import PROJECT

N = 512
OUT = PROJECT / "Assets" / "materials" / "ironvale_terrain"; OUT.mkdir(parents=True, exist_ok=True)
rng = random.Random(2612)


def png(name, channels, data):
    raw = b"".join(b"\0" + bytes(data[y * N * channels:(y + 1) * N * channels]) for y in range(N))
    chunk = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d))
    (OUT / name).write_bytes(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", N, N, 8, 2 if channels == 3 else 0, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(raw, 6)) + chunk(b"IEND", b""))


def noise(cells):
    """Seamless value noise, -1..1."""
    g = [[rng.uniform(-1, 1) for _ in range(cells)] for _ in range(cells)]
    ax = []
    for i in range(N):
        f = i * cells / N; a = int(f); t = f - a; ax.append((a % cells, (a + 1) % cells, t * t * (3 - 2 * t)))
    out = array.array("f", bytes(4 * N * N))
    for y in range(N):
        a, b, t = ax[y]; ra, rb = g[a], g[b]; row = [ra[k] + (rb[k] - ra[k]) * t for k in range(cells)]
        for x in range(N):
            c, d, u = ax[x]; out[y * N + x] = row[c] + (row[d] - row[c]) * u
    return out


broad, mid, small, warp = noise(4), noise(11), noise(47), noise(7)
grain = array.array("f", (rng.gauss(0, 1) for _ in range(N * N)))
height = array.array("f", bytes(4 * N * N))
for y in range(N):
    for x in range(N):
        o = y * N + x
        ripple = math.sin(2 * math.pi * (13 * y + 3 * x) / N + warp[o] * 3.2)
        height[o] = .5 + ripple * .035 * (.6 + .4 * broad[o]) + mid[o] * .10 + small[o] * .05 + grain[o] * .022
col, nor, rough, ao, hgt = bytearray(), bytearray(), bytearray(), bytearray(), bytearray()
clamp = lambda v: 0 if v < 0 else 255 if v > 255 else int(v)
for y in range(N):
    for x in range(N):
        o = y * N + x; h = height[o]
        shade = 1 + broad[o] * .018 + mid[o] * .02 + (h - .5) * .22 + grain[o] * .035
        fleck = grain[o] < -2.7
        r, g, b = (104, 90, 72) if fleck else (158, 143, 116)
        col += bytes((clamp(r * shade), clamp(g * shade), clamp(b * shade * (1 - broad[o] * .02))))
        dx = height[y * N + (x + 1) % N] - height[y * N + x - 1 if x else y * N + N - 1]
        dy = height[((y + 1) % N) * N + x] - height[((y - 1) % N) * N + x]
        nx, ny, nz = -dx * 3.2, dy * 3.2, 1.0; l = math.sqrt(nx * nx + ny * ny + 1)
        nor += bytes((clamp((nx / l * .5 + .5) * 255), clamp((ny / l * .5 + .5) * 255), clamp((nz / l * .5 + .5) * 255)))
        rough.append(clamp(232 + grain[o] * 6)); ao.append(clamp(236 + (h - .5) * 60)); hgt.append(clamp(h * 255))
for n, c, d in (("ironvale_sand_color.png", 3, col), ("ironvale_sand_normal.png", 3, nor), ("ironvale_sand_rough.png", 1, rough), ("ironvale_sand_ao.png", 1, ao), ("ironvale_sand_height.png", 1, hgt)):
    png(n, c, d)
P = "materials/ironvale_terrain/ironvale_sand_"
(OUT / "ironvale_sand.tmat").write_text(json.dumps({"AlbedoImage": P + "color.png", "RoughnessImage": P + "rough.png", "NormalImage": P + "normal.png", "HeightImage": P + "height.png", "AOImage": P + "ao.png", "UVScale": 5, "Metalness": 0, "NoTiling": True, "NormalStrength": 0.6, "HeightBlendStrength": 1, "Surface": "surfaces/sand.surface", "__references": [], "__version": 0}, indent=2), "utf-8")
print("sand written to", OUT)
