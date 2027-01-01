"""Draws the two small images for fountain water: a bright soft drop and a faint puff of spray. Own work, no source images. Run once: python make_drop.py"""
import math, random, struct, zlib
from pathlib import Path

OUT = Path(__file__).resolve().parents[1] / "ironvale_county" / "Assets" / "materials" / "ironvale_fx"; OUT.mkdir(parents=True, exist_ok=True)


def png(name, n, f):
    raw = b"".join(b"\0" + b"".join(bytes(max(0, min(255, round(c * 255))) for c in f((x + .5) / n * 2 - 1, (y + .5) / n * 2 - 1)) for x in range(n)) for y in range(n))
    chunk = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d))
    data = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", n, n, 8, 6, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b"")
    p = OUT / name
    if not p.exists() or p.read_bytes() != data: p.write_bytes(data)
    print(p.name, len(data))


def drop(x, y):
    """Round bead of water: clear middle, bright rim and one highlight, soft edge."""
    r = math.hypot(x, y); a = max(0, min(1, (1 - r) * 3.2)); rim = math.exp(-((r - .62) / .2) ** 2); hi = math.exp(-((x + .28) ** 2 + (y + .32) ** 2) / .045)
    v = .72 + .2 * rim + .3 * hi; return v * .95, v * .985, v, a * (.42 + .4 * rim + .5 * hi)


rnd = random.Random(7); blobs = [(rnd.uniform(-.45, .45), rnd.uniform(-.45, .45), rnd.uniform(.12, .34), rnd.uniform(.3, 1)) for _ in range(26)]


def puff(x, y):
    """Loose cloud of fine spray."""
    r = math.hypot(x, y); v = sum(w * math.exp(-((x - a) ** 2 + (y - b) ** 2) / (s * s)) for a, b, s, w in blobs) / 5.5; return .93, .97, 1, max(0, min(1, v)) * max(0, 1 - r * r) ** 1.5 * .8


png("water_drop.png", 64, drop); png("water_puff.png", 128, puff)
