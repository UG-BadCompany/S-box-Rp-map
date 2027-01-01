"""Letter shapes for signs_make.py straight from the font files: outlines and triangles per letter, in cap heights (a capital H is 1.0 high). Runs in Blender (tessellate_polygon)."""
import struct
from pathlib import Path
import numpy as np
from mathutils import Vector
from mathutils.geometry import tessellate_polygon

CORE = Path(r"C:\Program Files (x86)\Steam\steamapps\common\sbox\core\fonts"); WIN = Path(r"C:\Windows\Fonts")
FILES = {"pop": CORE / "Poppins-Bold.ttf", "popsemi": CORE / "Poppins-SemiBold.ttf", "cond": CORE / "RobotoCondensed-Bold.ttf", "sans": CORE / "Roboto-Bold.ttf", "mono": CORE / "RobotoMono-Bold.ttf",
         "serif": WIN / "georgiab.ttf", "serifnum": WIN / "cambriab.ttf", "hand": WIN / "segoeprb.ttf"}


def area(p): x, y = p[:, 0], p[:, 1]; return .5 * float(np.sum(x * np.roll(y, -1) - np.roll(x, -1) * y))


def within(pt, poly):
    x, y = pt; a, b = poly, np.roll(poly, -1, 0); c = (a[:, 1] > y) != (b[:, 1] > y)
    return bool(np.count_nonzero(c & (x < (b[:, 0] - a[:, 0]) * (y - a[:, 1]) / np.where(c, b[:, 1] - a[:, 1], 1) + a[:, 0])) % 2)


class Font:
    def __init__(self, path):
        d = self.d = Path(path).read_bytes(); n = struct.unpack(">H", d[4:6])[0]; self.t = {}
        for i in range(n): tag, _, off, ln = struct.unpack(">4sIII", d[12 + 16 * i:28 + 16 * i]); self.t[tag.decode()] = off
        h = self.t["head"]; self.long = struct.unpack(">h", d[h + 50:h + 52])[0]; self.nh = struct.unpack(">H", d[self.t["hhea"] + 34:self.t["hhea"] + 36])[0]; self.map = {}; self.cache = {}
        c = self.t["cmap"]; k = struct.unpack(">H", d[c + 2:c + 4])[0]
        for i in range(k):
            p, e, o = struct.unpack(">HHI", d[c + 4 + 8 * i:c + 12 + 8 * i])
            if p == 3 and e == 1 and struct.unpack(">H", d[c + o:c + o + 2])[0] == 4: self.cmap4(c + o)
        self.cap = max(p[1] for l in self.outline(self.map[ord("H")]) for p in l)

    def cmap4(self, o):
        d = self.d; s = struct.unpack(">H", d[o + 6:o + 8])[0] // 2; u = lambda at, f="H": struct.unpack(f">{s}{f}", d[at:at + 2 * s]); end = u(o + 14); st = u(o + 16 + 2 * s); dl = u(o + 16 + 4 * s, "h"); ro = u(o + 16 + 6 * s)
        for i in range(s):
            for c in range(st[i], min(end[i], 0xfffe) + 1):
                if ro[i]: at = o + 16 + 6 * s + 2 * i + ro[i] + 2 * (c - st[i]); g = struct.unpack(">H", d[at:at + 2])[0]; g = (g + dl[i]) & 0xffff if g else 0
                else: g = (c + dl[i]) & 0xffff
                if g: self.map[c] = g

    def advance(self, g): at = self.t["hmtx"] + 4 * min(g, self.nh - 1); return struct.unpack(">H", self.d[at:at + 2])[0]

    def outline(self, g):
        """Contours as lists of (x, y, on curve)."""
        d = self.d; l = self.t["loca"]; a, b = struct.unpack(">II", d[l + 4 * g:l + 4 * g + 8]) if self.long else [2 * v for v in struct.unpack(">HH", d[l + 2 * g:l + 2 * g + 4])]
        if a == b: return []
        o = self.t["glyf"] + a; n = struct.unpack(">h", d[o:o + 2])[0]; o += 10
        if n < 0:
            out = []
            while True:
                fl, sub = struct.unpack(">HH", d[o:o + 4]); o += 4
                if fl & 1: dx, dy = struct.unpack(">hh", d[o:o + 4]); o += 4
                else: dx, dy = struct.unpack(">bb", d[o:o + 2]); o += 2
                m = [1, 0, 0, 1]; f = lambda at: struct.unpack(">h", d[at:at + 2])[0] / 16384
                if fl & 8: m[0] = m[3] = f(o); o += 2
                elif fl & 64: m[0], m[3] = f(o), f(o + 2); o += 4
                elif fl & 128: m = [f(o), f(o + 2), f(o + 4), f(o + 6)]; o += 8
                out += [[(m[0] * x + m[2] * y + dx, m[1] * x + m[3] * y + dy, c) for x, y, c in q] for q in self.outline(sub)]
                if not fl & 32: return out
        ends = struct.unpack(f">{n}H", d[o:o + 2 * n]); o += 2 * n; o += 2 + struct.unpack(">H", d[o:o + 2])[0]; N = ends[-1] + 1; fl = []
        while len(fl) < N:
            f = d[o]; o += 1; fl.append(f)
            if f & 8: fl += [f] * d[o]; o += 1
        co = []
        for short, same in ((2, 16), (4, 32)):
            v, q = 0, []
            for f in fl:
                if f & short: v += d[o] if f & same else -d[o]; o += 1
                elif not f & same: v += struct.unpack(">h", d[o:o + 2])[0]; o += 2
                q.append(v)
            co.append(q)
        out, s = [], 0
        for e in ends: out.append([(co[0][i], co[1][i], fl[i] & 1) for i in range(s, e + 1)]); s = e + 1
        return out

    def glyph(self, ch, steps):
        """(advance, points, triangles counter-clockwise, outline edges with the inside on the left)."""
        if (ch, steps) in self.cache: return self.cache[ch, steps]
        g = self.map.get(ord(ch), 0) or self.map.get(ord("-"), 0); k = 1 / self.cap; lines = []
        for q in self.outline(g):
            if len(q) < 3: continue
            p = []   # put in the points on the curve that the file leaves out
            for i, a in enumerate(q):
                b = q[(i + 1) % len(q)]; p.append(a)
                if not a[2] and not b[2]: p.append(((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, 1))
            s = next(i for i, a in enumerate(p) if a[2]); p = p[s:] + p[:s]; out, i = [], 0
            while i < len(p):
                a = p[i]; b = p[(i + 1) % len(p)]
                if b[2]: out.append(a[:2]); i += 1; continue
                c = p[(i + 2) % len(p)]; far = abs((c[0] - a[0]) * (b[1] - a[1]) - (c[1] - a[1]) * (b[0] - a[0])) / max(1, ((c[0] - a[0]) ** 2 + (c[1] - a[1]) ** 2) ** .5); n = max(1, min(steps, 1 + int(far / self.cap * (30 if steps > 2 else 14))))
                for t in range(n): t /= n; out.append(tuple((1 - t) ** 2 * a[j] + 2 * t * (1 - t) * b[j] + t * t * c[j] for j in (0, 1)))
                i += 2
            r = np.array(out) * k; keep = [i for i in range(len(r)) if np.abs(r[i] - r[i - 1]).max() > 1e-3]; r = r[keep]
            if len(r) > 2 and abs(area(r)) > 1e-4: lines.append(r)
        P, T, E = [], [], []
        if lines:
            depth = [sum(within(q[0], o) for o in lines if o is not q) for q in lines]; outer = [q for q, n in zip(lines, depth) if n % 2 == 0]; holes = [q for q, n in zip(lines, depth) if n % 2]; group = [[q if area(q) > 0 else q[::-1]] for q in outer]
            for o in holes: min((g for g in group if within(o[0], g[0])), key=lambda g: abs(area(g[0]))).append(o if area(o) < 0 else o[::-1])
            for q in group:
                pts = np.vstack(q); base = len(P); P += [tuple(map(float, x)) for x in pts]; at = base
                for r in q: E += [(at + i, at + (i + 1) % len(r)) for i in range(len(r))]; at += len(r)
                for t in tessellate_polygon([[Vector((x, y, 0)) for x, y in r] for r in q]):
                    a, b, c = (pts[i] for i in t); cr = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0])
                    if abs(cr) > 1e-6: T.append(tuple(base + i for i in (t if cr > 0 else t[::-1])))
        self.cache[ch, steps] = r = (self.advance(g) * k, P, T, E); return r


FONTS = {}


def font(n):
    if n not in FONTS: FONTS[n] = Font(FILES[n])
    return FONTS[n]


ARROW = {">": 0, "^": 90, "<": 180}


def of(ch, f): return "serifnum" if f == "serif" and ch.isdigit() else f   # Georgia's figures hang below the line


def run(text, f, track):
    """Letters of one line with their places: [(char, x)], and the width; in cap heights. A lone > < ^ becomes a drawn arrow."""
    out, x = [], 0
    for i, ch in enumerate(text):
        lone = ch in ARROW and (i == 0 or text[i - 1] == " ") and (i + 1 == len(text) or text[i + 1] == " "); a = 1.15 if lone else font(of(ch, f)).glyph(ch, 1)[0]
        if ch != " ": out.append(("arrow" + ch if lone else ch, x))
        x += a + track
    return out, max(.01, x - track)


def shape(ch, f, steps):
    if ch.startswith("arrow"):
        q = [(-.5, -.09), (.08, -.09), (-.14, -.33), (.09, -.33), (.5, 0), (.09, .33), (-.14, .33), (.08, .09), (-.5, .09)]; c, s = {0: (1, 0), 90: (0, 1), 180: (-1, 0)}[ARROW[ch[5]]]
        P = [(x * c - y * s + .57, x * s + y * c + .5) for x, y in q]; T = [(0, 1, 7), (0, 7, 8), (1, 2, 3), (1, 3, 4), (1, 4, 7), (7, 4, 5), (7, 5, 6)]; return 1.15, P, T, [(i, (i + 1) % 9) for i in range(9)]
    return font(of(ch, f)).glyph(ch, steps)
