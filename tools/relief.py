"""Shaded relief map of the terrain with roads and a 200 m grid -> docs/relief.png, plus the largest unused flat basins."""
import array, json, struct, sys, zlib
from collections import deque
from sb import ROOT

N, CELL, HALF = 2048, 1.25, 1280.0
h = array.array("f"); h.frombytes((ROOT / ".build" / "height.f32").read_bytes())
roads = json.loads((ROOT / ".build" / "roads.json").read_text("utf-8-sig"))
pick = lambda d, k: next(v for q, v in d.items() if q.lower() == k)
STEP = 2; M = N // STEP
px = bytearray(M * M * 3)
for j in range(M):
    y = N - 1 - j * STEP
    for i in range(M):
        x = i * STEP; o = min(y, N - 3) * N + min(x, N - 3); z = h[o]
        sx, sy = h[o + 2] - z, h[o + 2 * N] - z
        shade = max(.25, min(1.25, .85 - (sx - sy) * .16))
        if z < 8: c = (60, 95, 130)
        elif 112 <= z <= 124 and 735 < x * CELL - HALF < 1065 and 625 < y * CELL - HALF < 865: c = (70, 120, 150)
        else:
            t = min(1, max(0, (z - 8) / 200)); c = (90 + 120 * t, 130 + 60 * t, 80 + 90 * t)
        k = (j * M + i) * 3
        for q in range(3): px[k + q] = int(max(0, min(255, c[q] * shade)))


def dot(x, y, col, r=1):
    i, j = int((x + HALF) / CELL / STEP), M - 1 - int((y + HALF) / CELL / STEP)
    for b in range(-r, r + 1):
        for a in range(-r, r + 1):
            if 0 <= i + a < M and 0 <= j + b < M: px[((j + b) * M + i + a) * 3:((j + b) * M + i + a) * 3 + 3] = bytes(col)


for g in range(-1200, 1201, 200):
    for t in range(-1280, 1280, 10):
        dot(g, t, (255, 255, 255) if g == 0 else (30, 30, 30), 0); dot(t, g, (255, 255, 255) if g == 0 else (30, 30, 30), 0)
near = bytearray(M * M)
for r in roads:
    for p in pick(r, "pts"):
        dot(p[0], p[1], (255, 200, 0) if p[5] < .5 else (255, 60, 60), 1)
raw = b"".join(b"\0" + bytes(px[j * M * 3:(j + 1) * M * 3]) for j in range(M))
chunk = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d))
(ROOT / "docs" / "relief.png").write_bytes(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", M, M, 8, 2, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(raw, 6)) + chunk(b"IEND", b""))

# Unused gentle ground: coarse 10 m cells, slope under 17 %, over 60 m from any road.
G = 256; S = 8
road_cells = set()
for r in roads:
    for p in pick(r, "pts"):
        if p[5] < .5:
            ci, cj = int((p[0] + HALF) / 10), int((p[1] + HALF) / 10)
            road_cells |= {(ci + a, cj + b) for a in range(-6, 7) for b in range(-6, 7)}
flat = {}
for j in range(2, G - 3):
    for i in range(2, G - 3):
        o = (j * S + 4) * N + i * S + 4; z = h[o]
        if z < 11 or (i, j) in road_cells: continue
        if max(abs(h[o + S] - h[o - S]), abs(h[o + S * N] - h[o - S * N])) / 20 < .17: flat[(i, j)] = z
seen, out = set(), []
for c in flat:
    if c in seen: continue
    q, comp = deque([c]), []; seen.add(c)
    while q:
        a = q.popleft(); comp.append(a)
        for d in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (a[0] + d[0], a[1] + d[1])
            if n in flat and n not in seen: seen.add(n); q.append(n)
    if len(comp) >= 12: out.append(comp)
for comp in sorted(out, key=len, reverse=True)[:26]:
    xs, ys, zs = [c[0] for c in comp], [c[1] for c in comp], [flat[c] for c in comp]
    print(f"{len(comp) * 100:7} m2  centre {sum(xs) / len(xs) * 10 - HALF + 5:6.0f},{sum(ys) / len(ys) * 10 - HALF + 5:6.0f}  x {min(xs) * 10 - HALF:.0f}..{max(xs) * 10 - HALF:.0f} y {min(ys) * 10 - HALF:.0f}..{max(ys) * 10 - HALF:.0f}  z {min(zs):.0f}..{max(zs):.0f}")
