"""Pieces that were missing when the map was checked. Run: python blender_run.py kit_repair.py [model ...]"""
from kit_core import *


def clock_facade(k):
    """Facade clock with hour marks and hands at ten past ten, 1.62 m across, 0.10 deep: back on y 0, middle at z 0, faces -y. Scale it for other sizes."""
    n = (56, 32, 18)[k.d]
    k.lathe([(0, 0), (.81, 0), (.81, .075), (.785, .10), (.735, .10), (.72, .05), (.72, .02)], (0, 0, 0), "rim", n, (90, 0, 0))
    k.lathe([(.735, .044), (.735, .05), (0, .05)], (0, 0, 0), "face", n, (90, 0, 0))
    for i in range(12):
        a = 30 * i; s, c = math.sin(math.radians(a)), math.cos(math.radians(a)); big = i % 3 == 0; k.box((.055 if big else .032, .010, .17 if big else .12), (s * .61, -.054, c * .61), (0, a, 0), "hand", .002)
    if k.d == 0:
        for i in range(60):
            if i % 5: a = 6 * i; s, c = math.sin(math.radians(a)), math.cos(math.radians(a)); k.box((.010, .006, .035), (s * .69, -.053, c * .69), (0, a, 0), "hand", 0)
    for a, l, w, y in ((305, .44, .060, -.066), (60, .66, .040, -.078)):
        s, c = math.sin(math.radians(a)), math.cos(math.radians(a)); m = l / 2 - .06; k.box((w, .010, l), (s * m, y, c * m), (0, a, 0), "hand", .003)
    k.lathe([(.05, .05), (.05, .088), (0, .095)], (0, 0, 0), "hand", (16, 10, 6)[k.d], (90, 0, 0)); k.solid((1.6, .10, 1.6), (0, -.05, 0))


def seat_theatre(n):
    """A row of n folding theatre seats on shared standards, 0.56 a seat, 1.02 high, sitter looks towards -y, seat at 0.46."""
    def f(k):
        w = n * .56
        for i in range(n + 1):
            x = -w / 2 + i * .56; k.box((.045, .36, .56), (x, .06, .30), (0, 0, 0), "metal", .006); k.box((.060, .44, .045), (x, .02, .605), (0, 0, 0), "wood", .012); k.box((.10, .34, .02), (x, .06, .01), (0, 0, 0), "metal", 0)
        for i in range(n):
            x = -w / 2 + (i + .5) * .56; k.box((.485, .45, .11), (x, -.03, .415), (-4, 0, 0), "cloth", .035); k.box((.475, .085, .60), (x, .235, .735), (-9, 0, 0), "cloth", .035); k.box((.470, .018, .66), (x, .288, .690), (-9, 0, 0), "wood", .006)
        k.solid((w, .46, .46), (0, 0, .23)); k.solid((w, .10, .72), (0, .26, .68), (-9, 0, 0))
    return f


SEATS = {v: {"cloth": f"canvas_{c}", "wood": f"wood_{w}", "metal": "metal_black"} for v, c, w in (("red", "red", "dark"), ("navy", "navy", "dark"), ("green", "green", "teak"))}
for name, n in (("seat_theatre_four", 4), ("seat_theatre_eleven", 11)): make(name, seat_theatre(n), SEATS, switch=(0, 25, 70))
make("clock_facade", clock_facade,{v: {"rim": f"metal_{r}", "face": "paint_white", "hand": "plastic_black"} for v, r in (("black", "black"), ("grey", "grey"), ("green", "green"))}, switch=(0, 80, 240), surface="metal")
