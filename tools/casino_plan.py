"""Site plan from .build/casino_occ.tsv: python casino_plan.py out.png x0 y0 x1 y1 px_per_m   buildings red, low things yellow, trees green, slopes dark, grid every 20 m"""
import array, json, struct, sys, zlib
from pathlib import Path
R = Path(__file__).resolve().parents[1]; B = R / ".build"
out, x0, y0, x1, y1, s = sys.argv[1], *map(float, sys.argv[2:7]); W, H = int((x1 - x0) * s), int((y1 - y0) * s)
h = array.array("f"); h.frombytes((B / "height.f32").read_bytes())
def g(x, y): return h[min(2047, max(0, int((y + 1280) / 1.25))) * 2048 + min(2047, max(0, int((x + 1280) / 1.25)))]
img = [bytearray(W * 3) for _ in range(H)]
for j in range(H):
    y = y1 - (j + .5) / s
    for i in range(W):
        x = x0 + (i + .5) / s; z = g(x, y); sl = min(1, (abs(g(x + 1.25, y) - z) + abs(g(x, y + 1.25) - z)) / .6); v = int(235 - 170 * sl); img[j][i * 3:i * 3 + 3] = bytes((v, v, v)) if z > 8 else b"\x60\x90\xd0"
def rect(a, b, c, d, col, k=.6):
    for j in range(max(0, int((y1 - d) * s)), min(H, int((y1 - b) * s) + 1)):
        for i in range(max(0, int((a - x0) * s)), min(W, int((c - x0) * s) + 1)):
            for q in range(3): img[j][i * 3 + q] = int(img[j][i * 3 + q] * (1 - k) + col[q] * k)
for l in (B / "casino_occ.tsv").read_text("utf-8-sig").splitlines():
    t = l.split("\t"); a, b, z, c, d, e = map(float, t[3:9])
    if c < x0 or a > x1 or d < y0 or b > y1 or t[0] in ("Ironvale Terrain", "Environment", "Ambience", "Tunnels", "Caves", "Underground Network"): continue
    if (c - a) * (d - b) > 9000: continue
    gz = g((a + c) / 2, (b + d) / 2)
    if e < gz - .3: continue
    n = t[2].lower(); tree = any(w in n for w in ("tree", "palm", "shrub", "weed", "pine", "bush"))
    if tree: m, o = (a + c) / 2, (b + d) / 2; rect(m - 1, o - 1, m + 1, o + 1, (20, 140, 40)); continue
    rect(a, b, c, d, (220, 40, 30) if e > gz + 2.6 else (240, 190, 40), .35)
for r in json.loads((B / "roads.json").read_text("utf-8-sig")):
    r = {k.lower(): v for k, v in r.items()}
    for p in r["pts"]:
        if x0 < p[0] < x1 and y0 < p[1] < y1: rect(p[0] - .7, p[1] - .7, p[0] + .7, p[1] + .7, (40, 60, 220), .9)
for q in range(int(x0 // 20 * 20), int(x1) + 1, 20):
    i = int((q - x0) * s)
    if 0 <= i < W:
        for j in range(H): img[j][i * 3:i * 3 + 3] = b"\x00\x00\x00" if q % 100 == 0 else b"\x90\x90\xb0"
for q in range(int(y0 // 20 * 20), int(y1) + 1, 20):
    j = int((y1 - q) * s)
    if 0 <= j < H: img[j][:] = (b"\x00\x00\x00" if q % 100 == 0 else b"\x90\x90\xb0") * W
raw = b"".join(b"\0" + bytes(r) for r in img); c = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d))
Path(out).write_bytes(b"\x89PNG\r\n\x1a\n" + c(b"IHDR", struct.pack(">IIBBBBB", W, H, 8, 2, 0, 0, 0)) + c(b"IDAT", zlib.compress(raw, 6)) + c(b"IEND", b"")); print(out, W, H)
