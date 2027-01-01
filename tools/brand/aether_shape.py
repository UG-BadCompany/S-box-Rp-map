"""The emblem of Aether Networks as plain shapes: the ONE source of the drawing. kit_brand.py makes the signs from it, make_logo.py the SVG and PNG files.
Redrawn by hand from the user's small picture. Units: 1 = outer radius of the broken circle, centre 0, 0, x right, y up."""
import math

ORANGE, LIT, WHITE, SHADE, NIGHT, BROWN, SLATE = "#E77D3C", "#EF904F", "#EDE9E8", "#B9B7B7", "#0B0B0D", "#170E04", "#2C2D32"
rad = math.radians


def band(a, b, r0, r1, n):
    """Piece of a ring from angle a to b (degrees)."""
    q = [a + (b - a) * i / n for i in range(n + 1)]; return [(r1 * math.cos(rad(t)), r1 * math.sin(rad(t))) for t in q] + [(r0 * math.cos(rad(t)), r0 * math.sin(rad(t))) for t in q[::-1]]


def orbit(a, b, n, grow=0.0):
    """Part of the tilted ring; the near side is broader than the far side."""
    A, B, tilt, cx, cy = 1.14, .235, rad(13.5), .085, 0.0; o, i = [], []
    for k in range(n + 1):
        t = rad(a + (b - a) * k / n); w = .046 - .024 * math.sin(t) + grow; x, y = A * math.cos(t), B * math.sin(t); nx, ny = math.cos(t) / A, math.sin(t) / B; l = math.hypot(nx, ny); nx, ny = nx / l, ny / l
        for s, out in ((1, o), (-1, i)): px, py = x + nx * w * s * .95, y + ny * w * s; out.append((cx + px * math.cos(tilt) - py * math.sin(tilt), cy + px * math.sin(tilt) + py * math.cos(tilt)))
    return o + i[::-1]


def clip(pts, shape):
    """Part of pts inside a convex outline that runs clockwise."""
    for a, b in zip(shape, shape[1:] + shape[:1]):
        d = lambda p: (b[0] - a[0]) * (p[1] - a[1]) - (b[1] - a[1]) * (p[0] - a[0]); out = []
        for p, q in zip(pts, pts[1:] + pts[:1]):
            u, v = d(p), d(q)
            if u <= 0: out.append(p)
            if (u < 0 < v) or (v < 0 < u): t = u / (u - v); out.append((p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t))
        pts = out
    return pts


LEFT, RIGHT = [(.045, .70), (.265, .70), (.135, .19), (-.295, -.60), (-.70, -.60)], [(.265, .70), (.45, .70), (.61, -.60), (.225, -.60), (.135, .19)]


def emblem(fine=1.0, thin=True):

    """[(slot, height 0..1, outline)] from back to front. Slots: white, shade, orange, void (the dark gap where the ring passes the letter)."""
    n = lambda deg: max(2, round(abs(deg) / 5 * fine)); s = []
    for a, b, c in ((124, 71, "white"), (64, 41, "orange"), (34, 12, "white"), (-14, -30, "orange"), (-37, -84, "white"), (-91, -127, "orange"), (-143, -158, "white"), (171, 128, "white")): s.append((c, .45, band(a, b, .895, 1.0, n(a - b))))
    if thin: s += [("orange", .30, band(151, 95, .80, .825, n(56))), ("orange", .30, band(-62, -110, .80, .825, n(48)))]
    s.append(("orange", .40, orbit(0, 180, max(8, round(30 * fine)))))
    s.append(("shade", .70, [(.25, .70)] + RIGHT[1:4] + [(.12, .19)])); s.append(("white", .75, LEFT))
    [s.append(("void", .78, clip(orbit(225, 325, max(6, round(20 * fine)), .035), g))) for g in (LEFT, RIGHT)]; s.append(("orange", 1.0, orbit(179, 361, max(8, round(30 * fine))))); return s
