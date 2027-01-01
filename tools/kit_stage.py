"""Black stage cloths for the Majestic theatre (dt_hotel.cs). Run: python blender_run.py kit_stage.py [model ...]"""
from kit_core import *


def cloth(w, h, n, solid):
    """Heavy black serge in deep folds, hung on ties from a pipe. Origin in the middle of the lower edge, faces -y; panels join end to end, the fold runs through."""
    def f(k):
        N = n * (4, 2, 1)[k.d]; a = .085
        def p(u, v):  # v 0 = top
            t = u * n; s = math.sin(t * math.pi); return ((u - .5) * w + .02 * math.sin(t * 2 * math.pi) * v, s * a * (.45 + .55 * v), h - v * h)
        k.sheet(p, N, (6, 3, 1)[k.d], "cloth", .006, .6, None, 75)
        if k.d < 2:
            for x in (-w / 4, w / 4): k.box((w / 2, .05, .05), (x, 0, h + .07), (0, 0, 0), "pipe", .008)
        if k.d == 0:
            for i in range(0, n, 2): k.box((.03, .02, .09), ((i + .5) / n * w - w / 2, 0, h + .03), (0, 0, 0), "cloth", 0)
        if k.d == 0 and solid: k.box((w, .15, .05), (0, 0, .025), (0, 0, 0), "cloth", .01)   # weighted hem
        if solid: k.solid((w, .10, h), (0, 0, h / 2))
    return f


BLACK = {"black": {"cloth": "canvas_black", "pipe": "metal_black"}}
make("cloth_stage_back", cloth(4.9, 9.0, 22, True), BLACK, switch=(0, 18, 50))
make("cloth_stage_border", cloth(5.45, 3.7, 24, False), BLACK, switch=(0, 18, 50))
