"""Files only: does the ground close round every water sheet? Heights from .build/height.f32"""
import array, collections
from sb import ROOT
h = array.array("f"); h.frombytes((ROOT / ".build" / "height.f32").read_bytes())
def g(x, y):
    fx = (x + 1280) / 1.25 - .5; fy = (y + 1280) / 1.25 - .5; i, j = int(fx), int(fy); u, w = fx - i, fy - j; o = j * 2048 + i
    return (h[o] * (1 - u) + h[o + 1] * u) * (1 - w) + (h[o + 2048] * (1 - u) + h[o + 2049] * u) * w
def sheet(name, cx, cy, sx, sy, z, seed):
    x0, x1, y0, y1 = cx - sx / 2, cx + sx / 2, cy - sy / 2, cy + sy / 2; edge = []
    n = int(sx); edge += [(x0 + k, y, "S" if y == y0 else "N") for k in range(n + 1) for y in (y0, y1)]; edge += [(x, y0 + k, "W" if x == x0 else "E") for k in range(int(sy) + 1) for x in (x0, x1)]
    low = [(round(x), round(y), s, round(z - g(x, y), 1)) for x, y, s in edge if g(x, y) < z]; print(name, "rim points below the water:", len(low), low[:12])
    st = 1.25; nx, ny = int(sx / st), int(sy / st); wet = {(i, j) for i in range(nx) for j in range(ny) if g(x0 + i * st, y0 + j * st) < z}; groups = []
    while wet:
        q = [wet.pop()]; k = 0; part = [q[0]]
        while q:
            a, b = q.pop()
            for c in ((a + 1, b), (a - 1, b), (a, b + 1), (a, b - 1)):
                if c in wet: wet.remove(c); q.append(c); part.append(c)
        groups.append(part)
    groups.sort(key=len, reverse=True)
    for p in groups[:12]:
        xs = [x0 + a * st for a, b in p]; ys = [y0 + b * st for a, b in p]; dp = max(z - g(x, y) for x, y in zip(xs, ys)); print("   pool", len(p) * st * st, "m2  x", round(min(xs)), round(max(xs)), " y", round(min(ys)), round(max(ys)), " deepest", round(dp, 1))
sheet("Corrow Lake", 919, 740, 262, 184, 124, None)
sheet("Sea on the map (north of the coast only)", 0, -550, 2558, 1460, 8, None)
