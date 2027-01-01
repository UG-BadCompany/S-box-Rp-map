"""Light forest plants for painting: two oaks and a slim scrub tree in place of the engine's oak_tree_3 and weed_tree_large, and a low oak bush for the small copies.
    python opt3_plants.py            writes .build/kit_tree/*.vmdl, prints size, vertices and records
    python kit_tree_install.py trees oak_forest_a oak_forest_b oak_forest_scrub oak_forest_bush     crash test, then into Assets
    python sb.py cs opt3_plants.cs   swaps the painted plants by model name (places, turns and sizes stay)
Same bark and leaf materials as before, no new textures. The models have the height of the ones they replace, so every saved scale fits; the bush too: painted at 0.2 to 0.45 it is 2 to 4.5 m high.
Why light: the engine keeps one record per copy x mesh part x level, near or far. The leaf picture also holds a strip of bark, so from the second level on trunk and leaves share one material: one part.
Records: oak and scrub 2 + 1 + 1 = 4 (before 8), bush 3 (before 8)."""
import math
import random

import kit_tree as K
from kit_tree import BARK, GOLD, LEAF, corners, curve, plan, tube, write
from make_palm import Mesh, U, add, clamp, cross, dot, mul, sub, unit

STRIP = (.062, .178, .067, .094)   # bark on the leaf picture: u along, v across; full there, no holes
TREES = {   # up: the plan is drawn small and enlarged, which gives larger and fewer sprays
    "oak_forest_a": dict(up=1.40, H=7.2, fork=1.75, R=2.70, wide=1.05, lean=(26, 56), limbs=17, seed=71, plaza=True, split=3),
    "oak_forest_b": dict(up=1.40, H=7.3, fork=1.9, R=2.55, wide=.90, lean=(22, 60), limbs=18, seed=83, plaza=True),
    "oak_forest_scrub": dict(up=1.36, H=6.6, fork=1.95, R=1.80, wide=.85, lean=(36, 62), limbs=9, seed=97, plaza=True, thin=.8),
}
SWITCH = (0, 95, 300)   # metres x 1.72 at scale 1: 55 and 174 m; the engine stretches them with the size of the copy
K.SWITCH = SWITCH


def strip(m, line, rad, sides):
    """Bark with the leaf material: a tube on the strip of bark, there and back round the stem so that no seam shows."""
    n = len(m.faces); tube(m, line, rad, sides, 1); g = m.mats.index(BARK); long = max(1e-3, sum(math.dist(a, b) for a, b in zip(line, line[1:]))) / 1.3; new = []
    if LEAF not in m.mats: m.mats.append(LEAF)
    h = m.mats.index(LEAF); u0, u1, v0, v1 = STRIP
    for k, t in m.faces[n:]:
        assert k == g; new.append((h, tuple((q[0], q[1], (u0 + (u1 - u0) * clamp(-q[2][1] / long), v0 + (v1 - v0) * (1 - abs(2 * clamp(q[2][0]) - 1)))) for q in t)))
    m.faces[n:] = new


def tidy(m, up=1.0):
    """Enlarges, and drops materials without faces."""
    used = sorted({k for k, _ in m.faces}); mats = [m.mats[k] for k in used]
    m.faces = [(used.index(k), tuple((tuple(c * up for c in q[0]), q[1], q[2]) for q in t)) for k, t in m.faces]; m.mats[:] = mats; return m


def leaves(m, cards, order, every, grow, steps, core, floor):
    for i in sorted(order[::every]):
        rows = corners(cards[i], steps, grow); low = max(floor - q[2] for row in rows for q in row[:2]); n = cards[i][2]
        if low > 0: rows = [(add(a, (0, 0, low)), add(b, (0, 0, low)), c, d) for a, b, c, d in rows]
        soft = lambda p: unit(add(mul(unit(sub(p, core)), .62), mul(n if dot(n, sub(p, core)) > 0 else mul(n, -1), .38)))
        for a, b in zip(rows, rows[1:]):
            q, w = (a[0], a[1], b[1], b[0]), (a[2], a[3], b[3], b[2])
            if dot(cross(sub(q[1], q[0]), sub(q[2], q[0])), sub(q[2], core)) < 0: q, w = q[::-1], w[::-1]
            m.face(LEAF, q, [soft(p) for p in q], w)


def tree(name):
    t = dict(TREES[name]); up = t.pop("up"); stems, cards, core, stem = plan(**t); order = list(range(len(cards))); random.Random(9).shuffle(order); out = []
    for lod, (sides, skip, every, grow, steps) in enumerate((((8, 5, 3), 1, 1, 1.05, 1), ((5, 3, 0), 2, 2, 1.42, 1), ((3, 0, 0), 4, 5, 2.15, 1))):
        m = Mesh(f"{name}_lod{lod}")
        for line, rad, rank in stems:
            if not sides[rank]: continue
            step = 2 if rank == 2 else skip if rank or lod else 1; pick = [i for i in range(len(line)) if i % step == 0 or i == len(line) - 1]; pts, r = [line[i] for i in pick], [rad[i] * (1 + .25 * lod) for i in pick]
            if lod: strip(m, pts, r, sides[rank])
            else: tube(m, pts, r, sides[rank], 1 if rank else 2)
        leaves(m, cards, order, every, grow, steps, core, 1.5 if lod else 0); out.append(tidy(m, up))
    return out, [((0, 0, .1), (0, 0, t["fork"] * up), (stem + .02) * up)]


def bush(name, H=2.9, R=1.45, seed=7, up=10.35 / 2.9):
    """Several stems from the ground, leaves down to the ground: a low, wide mass."""
    r = random.Random(seed); stems, cards = [], []; core = (0, 0, H * .30)
    for i in range(9):
        a = i * GOLD + r.uniform(-.3, .3); f = (i + .5) / 9; out = R * (.25 + .62 * f ** .7); top = H * (.86 - .50 * f) * r.uniform(.88, 1.06); o = (math.cos(a) * .14, math.sin(a) * .14, -.06); e = (math.cos(a) * out, math.sin(a) * out, top)
        line = curve(o, (e[0] * .35, e[1] * .35, top * .55), e, 3); stems.append((line, [.032, .026, .018, .007]))
        for t, size, turn in ((.40, .95, 1.1), (.40, .95, -1.1), (.66, 1.0, .75), (.66, 1.0, -.75), (.86, .95, .9), (.86, .95, -.9), (1, 1.1, 0), (1, 1.0, 2.6)):
            p, d = K.on(line, t); b = a + turn + r.uniform(-.3, .3); d = unit(add(mul(d, .45), (math.cos(b) * .8, math.sin(b) * .8, r.uniform(.05, .55)))); s = unit(cross(d, (0, 0, 1))); z = r.uniform(-1.1, 1.1); n = unit(add(mul(cross(s, d), math.cos(z)), mul(s, math.sin(z)))); cards.append((p, d, n, size * r.uniform(.85, 1.1), r.choice((0, 1)), .12))
    order = list(range(len(cards))); random.Random(3).shuffle(order); out = []
    for lod, (sides, every, grow) in enumerate(((4, 1, 1.0), (3, 2, 1.40), (0, 5, 2.0))):
        m = Mesh(f"{name}_lod{lod}")
        if sides:
            for line, rad in stems: strip(m, line[::1 if not lod else 3], [q * (1 + .5 * lod) for q in (rad if not lod else rad[::3])], sides)
        leaves(m, cards, order, every, grow, 1, core, .02); out.append(tidy(m, up))
    return out, []


def told(name, lods):
    p = [q[0] for _, t in lods[0].faces for q in t]; v = [len({(q, k) for k, t in m.faces for q in t}) for m in lods]
    print(f"{name}: {max(q[2] for q in p) / U:.1f} m high, {max(math.hypot(q[0], q[1]) for q in p) / U:.1f} m out, triangles {[len(m.faces) for m in lods]}, vertices {v} = {sum(v)}, records {sum(len(m.mats) for m in lods)}")


if __name__ == "__main__":
    for n in TREES: lods, cap = tree(n); write(n, lods, cap); told(n, lods)
    lods, cap = bush("oak_forest_bush"); write("oak_forest_bush", lods, cap); told("oak_forest_bush", lods)
