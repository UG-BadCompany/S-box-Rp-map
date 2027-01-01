"""Dry country behind the Badlands: dead trees and thorn bushes. Run from tools: python blender_run.py kit_dry.py [model ...]
z 0 is the ground line; the trunks reach .25 m below it. Painted by edge_badlands.cs and edge_trees.cs."""
import kit_core
from kit_core import *
from mathutils import noise as mn
from pathlib import Path
kit_core.MDL = Path(__file__).resolve().parents[1] / ".build" / "kit_dry"; kit_core.MDL.mkdir(parents=True, exist_ok=True)   # edge_test_models.py tests them there and copies sound ones into Assets


def limb(k, pts, r, seed, sides):
    rnd = random.Random(seed); k.tube([Vector(p) for p in pts], [q * (1 + .14 * mn.noise(Vector(p) * 2.3 + Vector((seed, 0, 0)))) for p, q in zip(pts, r)], "wood", sides=sides, flat=.9)


def dead(k, H, r0, lean, seed, forks, spread, broken=.0):
    """Bare weathered tree: a bent trunk with a flared foot, crooked limbs, each with twigs."""
    q = random.Random(seed); n = 7; P, R = [], []; a = q.uniform(0, 6.28); dx, dy = math.cos(a) * lean, math.sin(a) * lean
    for i in range(n + 1):
        t = i / n; z = -.25 + (H + .25) * t; P.append((dx * t * t * H + math.sin(t * 5 + seed) * .045 * H * t, dy * t * t * H + math.cos(t * 4 + seed * 2) * .04 * H * t, z)); R.append(r0 * (1.55 if i == 0 else (1 - t) * .86 + .14 + broken * t))
    limb(k, P, R, seed, (9, 6, 4)[k.d])
    for i in range(forks):
        t = .38 + .56 * i / max(1, forks - 1); j = min(n - 1, int(t * n)); f = t * n - j; o = Vector(P[j]).lerp(Vector(P[j + 1]), f); a = i * 2.4 + q.uniform(-.4, .4); L = spread * H * (1.05 - t * .62) * q.uniform(.75, 1.15); up = q.uniform(.35, .8); d = Vector((math.cos(a), math.sin(a), up)).normalized(); side = Vector((-math.sin(a), math.cos(a), 0)); w = q.uniform(-.3, .3); r = r0 * (1 - t * .75) * .5
        L1 = [o, o + d * L * .4 + side * w * L * .35, o + d * L * .75 + side * w * L * .1 + Vector((0, 0, .06 * L)), o + d * L + side * w * L * .5 + Vector((0, 0, .2 * L))]; limb(k, L1, [r, r * .72, r * .42, r * .1], seed + i, (6, 4, 3)[k.d])
        twigs = [(q.uniform(.3, .85), q.uniform(-1, 1), q.uniform(.1, .8), q.uniform(.25, .5)) for _ in range(3)]
        for m, (u, s, v, l) in enumerate(twigs[:(3, 2, 0)[k.d]]): b = o.lerp(L1[3], u); e = (d * .5 + side * (1 if s > 0 else -1) * .8 + Vector((0, 0, v))).normalized(); limb(k, [b, b + e * L * l * .5 + Vector((0, 0, -.03 * L)), b + e * L * l], [r * .36, r * .22, r * .06], seed + 40 + i * 5 + m, (4, 3, 3)[k.d])
    k.solid((r0 * 1.7, r0 * 1.7, H * .55), (0, 0, H * .27))


def thorn(k, seed):
    """Leafless thorn bush, 1.1 m high, 1.7 m wide: crooked stems out of one foot."""
    q = random.Random(seed)
    for i in range((15, 11, 7)[k.d]):
        a = i * 2.4 + q.uniform(-.3, .3); s = q.uniform(.45, .9); h = q.uniform(.5, 1.1) * (1.2 - s * .5); x, y = math.cos(a), math.sin(a); w = q.uniform(-.2, .2); r = q.uniform(.014, .024) * (1, 1.25, 1.8)[k.d]; p = [(x * .05, y * .05, -.08), (x * s * .35 - y * w, y * s * .35 + x * w, h * .5), (x * s * .7 + y * w, y * s * .7 - x * w, h * .72), (x * s, y * s, h)]; limb(k, p, [r, r * .8, r * .5, r * .12], seed + i, (4, 3, 3)[k.d])
        for m in range((3, 2, 1)[k.d]): t = .35 + m * .22; b = Vector(p[1]).lerp(Vector(p[3]), t); c = a + (1.1 if m % 2 else -1.1); l = q.uniform(.18, .36); limb(k, [b, b + Vector((math.cos(c) * l * .5, math.sin(c) * l * .5, l * .5)), b + Vector((math.cos(c) * l, math.sin(c) * l, l * .55))], [r * .55, r * .36, r * .1], seed + 90 + i * 4 + m, 3)


W = {"grey": {"wood": "wood_grey"}, "pale": {"wood": "wood_pale"}}
make("dead_tree_tall", lambda k: dead(k, 6.4, .17, .05, 5, 7, .36), W, (0, 45, 130))
make("dead_tree_bent", lambda k: dead(k, 4.3, .16, .16, 12, 6, .46), W, (0, 45, 130))
make("dead_tree_snag", lambda k: dead(k, 3.4, .20, .07, 23, 4, .34, .38), W, (0, 45, 130))
make("dry_thorn_bush", lambda k: thorn(k, 7), W, (0, 25, 70))
