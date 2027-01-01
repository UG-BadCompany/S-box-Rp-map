"""Writes the logo files from aether_shape.py: tools/brand/aether_emblem.svg, aether_logo_side.svg, aether_logo_stacked.svg and docs/shots/aether_logo.png (1024 px).
Run from tools/: python blender_run.py brand/make_logo.py"""
import math, struct, sys, zlib
from pathlib import Path
import bpy, numpy as np
sys.path.insert(0, str(Path(__file__).resolve().parent))
from aether_shape import *

R = Path(__file__).resolve().parents[2]; F = Path(r"C:\Program Files (x86)\Steam\steamapps\common\sbox\core\fonts"); HERE = Path(__file__).resolve().parent
INK = {"white": WHITE, "shade": SHADE, "orange": ORANGE, "void": NIGHT}


def letters(s, font):
    """Outlines as Bezier loops, capital height 1, starting at x 0: ([[(p0, h1, h2, p1) ...] ...], width)."""
    c = bpy.data.curves.new("t", "FONT"); c.body = s; c.font = bpy.data.fonts.load(str(F / font), check_existing=True); c.space_character = 1.06; o = bpy.data.objects.new("t", c); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o; [x.select_set(x == o) for x in bpy.data.objects]; bpy.ops.object.convert(target="CURVE"); cap = .698; L = []
    for sp in o.data.splines: b = sp.bezier_points; L.append([(b[i].co, b[i].handle_right, b[(i + 1) % len(b)].handle_left, b[(i + 1) % len(b)].co) for i in range(len(b))])
    xs = [p.x for l in L for q in l for p in (q[0], q[3])]; x0 = min(xs); L = [[tuple(((p.x - x0) / cap, p.y / cap) for p in q) for q in l] for l in L]; w = (max(xs) - x0) / cap; bpy.data.objects.remove(o); return L, w


def fitted(s, font, width, x, y, color):
    L, w = letters(s, font); k = width / w; return color, [[tuple((x + p[0] * k, y + p[1] * k) for p in q) for q in l] for l in L], k


def art(form):
    """List of (colour, loops); loops as Bezier pieces or plain points."""
    out = [(INK[c], [[(p, p, q, q) for p, q in zip(pts, pts[1:] + pts[:1])]]) for c, _, pts in emblem(2.5)]
    n = 48; edge = orbit(200, 340, n); mid = [((a[0] * .72 + b[0] * .28), (a[1] * .72 + b[1] * .28)) for a, b in zip(edge[:n + 1], edge[n + 1:][::-1])]; inner = edge[n + 1:][::-1]; lit = [((a[0] * .14 + b[0] * .86), (a[1] * .14 + b[1] * .86)) for a, b in zip(edge[:n + 1], inner)]; pts = inner + lit[::-1]; out.append((LIT, [[(p, p, q, q) for p, q in zip(pts, pts[1:] + pts[:1])]]))   # light on the upper edge
    bold, plain = "Poppins-BoldItalic.ttf", "Poppins-SemiBold.ttf"
    if form == "side": a = fitted("AETHER", bold, 3.9, 1.62, .13, WHITE); b = fitted("NETWORKS", bold, 3.9, 1.62, -.62, ORANGE); out += [a[:2], b[:2]]; box = (-1.35, -1.35, 5.9, 1.35)
    elif form == "stacked": a = fitted("AETHER", bold, 2.5, -1.25, -1.72, WHITE); b = fitted("NETWORKS", bold, 2.5, -1.25, -2.26, ORANGE); u = fitted("playonaether.com", plain, 2.5, -1.25, -2.66, WHITE); out += [a[:2], b[:2], u[:2]]; box = (-2.05, -2.98, 2.05, 1.12)
    else: box = (-1.35, -1.35, 1.35, 1.35)
    return out, box


def svg(form, name):
    out, (x0, y0, x1, y1) = art(form); f = lambda p: f"{p[0]:.4f} {-p[1]:.4f}"; t = f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{x0} {-y1} {x1 - x0} {y1 - y0}">\n<rect x="{x0}" y="{-y1}" width="{x1 - x0}" height="{y1 - y0}" fill="{NIGHT}"/>\n'
    for c, loops in out: t += f'<path fill="{c}" fill-rule="evenodd" d="' + " ".join("M" + f(l[0][0]) + "".join(("L" + f(q[3])) if q[0] == q[1] and q[2] == q[3] else "C" + f(q[1]) + "," + f(q[2]) + "," + f(q[3]) for q in l) + "Z" for l in loops) + '"/>\n'
    (HERE / name).write_text(t + "</svg>\n", "utf-8")


def raster(form, W, S=3):
    out, (x0, y0, x1, y1) = art(form); H = round(W * (y1 - y0) / (x1 - x0)); w, h = W * S, H * S; k = w / (x1 - x0); hexa = lambda s: np.array([int(s[i:i + 2], 16) for i in (1, 3, 5)], float); v, u = np.mgrid[0:H, 0:W]; X = x0 + (u + .5) * S / k; Y = y1 - (v + .5) * S / k; g = np.exp(-(X / 1.5) ** 2 - ((Y + .1) / 1.1) ** 2)[..., None]
    base = hexa(NIGHT) * (1 - g) + np.array([44, 25, 9]) * g; line = np.clip(np.cos((X * .5 - Y) * 2 * math.pi / .16) * 4 - 3, 0, 1)[..., None]; img = base + line * g * np.array([26, 14, 5])
    for c, loops in out:
        E = []
        for l in loops:
            P = []
            for a, b, q, d in l:
                n = 1 if a == b and q == d else 8
                for i in range(n): t = i / n; m = 1 - t; P.append(tuple(m ** 3 * a[j] + 3 * m * m * t * b[j] + 3 * m * t * t * q[j] + t ** 3 * d[j] for j in (0, 1)))
            P = [((p[0] - x0) * k, (y1 - p[1]) * k) for p in P]; E += list(zip(P, P[1:] + P[:1]))
        M_ = np.zeros((h, w), np.uint8); A = np.array([(*a, *b) for a, b in E])
        for y in range(max(0, int(A[:, [1, 3]].min())), min(h, int(A[:, [1, 3]].max()) + 1)):
            yy = y + .5; m = (A[:, 1] > yy) != (A[:, 3] > yy); e = A[m]; xs = sorted(e[:, 0] + (yy - e[:, 1]) * (e[:, 2] - e[:, 0]) / (e[:, 3] - e[:, 1]))
            for a, b in zip(xs[::2], xs[1::2]): M_[y, max(0, round(a)):max(0, round(b))] = 1
        cov = M_.reshape(H, S, W, S).mean((1, 3))[..., None]; img = img * (1 - cov) + hexa(c) * cov
    return np.clip(img, 0, 255).astype(np.uint8)


def png(p, a):
    h, w = a.shape[:2]; raw = b"".join(b"\0" + a[y].tobytes() for y in range(h)); ch = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d)); p.write_bytes(b"\x89PNG\r\n\x1a\n" + ch(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 2, 0, 0, 0)) + ch(b"IDAT", zlib.compress(raw, 9)) + ch(b"IEND", b""))


for f, n in (("emblem", "aether_emblem.svg"), ("side", "aether_logo_side.svg"), ("stacked", "aether_logo_stacked.svg")): svg(f, n)
png(R / "docs" / "shots" / "aether_logo.png", raster("stacked", 1024)); png(R / "docs" / "shots" / "aether_logo_side.png", raster("side", 1024)); print("written")
