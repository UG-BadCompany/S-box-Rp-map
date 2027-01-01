"""Mud park and mountain track pieces of the Ironvale kit. No text, no brands, no new textures.
Run: python blender_run.py kit_offroad.py [model ...] ; python kit_offroad_install.py    (written to .build/kit_offroad, crash-tested there, then copied to Assets)
Placed by tools/mud_snow.cs. Origin on the ground, front -y."""
import math
import kit_core
from kit_core import *
kit_core.MDL = ROOT / ".build" / "kit_offroad"; kit_core.MDL.mkdir(parents=True, exist_ok=True); M.update(materials())
circle = lambda r, n, z=0., x=0., y=0.: [(x + math.cos(2 * math.pi * i / n) * r, y + math.sin(2 * math.pi * i / n) * r, z) for i in range(n)]


def rinse_frame(k):
    """Gate that rinses cars: 4.9 wide (x), 3.05 high, 4.3 x 2.75 m clear, cars pass along y. Galvanised posts on foot plates, a spray bar at each side and one overhead, valve box on the right post."""
    for s in (-1, 1):
        k.box((.11, .11, 3.0), (s * 2.3, 0, 1.5), mat="post", bevel=.012); k.box((.30, .30, .02), (s * 2.3, 0, .01), mat="post", bevel=.004); k.solid((.16, .16, 3.0), (s * 2.3, 0, 1.5))
        k.box((.05, .05, .75), (s * 2.02, 0, 2.70), (0, s * 42, 0), "post", .006) if k.d < 2 else None
        k.tube([(s * 2.19, -.10, .25), (s * 2.19, -.10, 2.80)], .021, "pipe", sides=(10, 6, 4)[k.d])
        for z in (.45, .95, 1.45, 1.95):
            if k.d < 2: k.lathe([(.022, 0), (.026, .02), (.014, .06), (0, .062)], (s * 2.17, -.10, z), "head", (10, 6, 4)[k.d], (0, -s * 90, 0))
            if k.d == 0: k.box((.05, .035, .02), (s * 2.24, -.075, z + .14), mat="post", bevel=.003)
    k.box((4.71, .11, .11), (0, 0, 2.98), mat="post", bevel=.012); k.solid((4.7, .14, .14), (0, 0, 2.98)); k.tube([(-2.19, -.10, 2.80), (2.19, -.10, 2.80)], .021, "pipe", sides=(10, 6, 4)[k.d])
    for x in (-1.5, -.75, 0, .75, 1.5):
        if k.d < 2: k.lathe([(.022, 0), (.026, .02), (.014, .06), (0, .062)], (x, -.10, 2.785), "head", (10, 6, 4)[k.d], (180, 0, 0)); k.box((.035, .05, .11), (x + .2, -.05, 2.86), mat="post", bevel=.003)
    k.box((.26, .16, .36), (2.3, .13, 1.25), mat="box", bevel=.012); k.tube([(2.3, .13, .02), (2.3, .13, 1.08)], .024, "pipe", sides=(10, 6, 4)[k.d])
    if k.d == 0: k.lathe([(.045, 0), (.045, .012), (.012, .016), (.012, .03), (0, .03)], (2.3, .21, 1.27), "head", 14, (-90, 0, 0))


def hose_post(k):
    """Water post with a coiled hose, 0.42 x 0.38 x 1.25: square timber, brass tap, hook, lance hanging on the side; 0.3 more in the ground."""
    k.box((.13, .13, 1.55), (0, 0, .475), mat="wood", bevel=.012); k.solid((.16, .16, 1.3), (0, 0, .65)); k.box((.17, .17, .025), (0, 0, 1.262), mat="post", bevel=.006)
    k.tube([(0, .085, -.05), (0, .085, 1.02), (0, .03, 1.07), (0, -.12, 1.07), (0, -.15, 1.03)], .013, "pipe", sides=(8, 5, 3)[k.d])
    if k.d == 0: k.box((.07, .012, .014), (0, -.10, 1.105), mat="head", bevel=.003)
    k.tube([(0, -.06, .84), (0, -.20, .84), (0, -.215, .88)], .009, "post", sides=(8, 5, 3)[k.d])
    n = (22, 12, 7)[k.d]
    for i in range((5, 3, 1)[k.d]): r = .185 + .008 * (i % 2); k.tube([(math.sin(2 * math.pi * a / n) * r * (1 + .05 * math.sin(a + i)), -.09 - i * .024, .665 + math.cos(2 * math.pi * a / n) * r * 1.05) for a in range(n)], .0115 if k.d < 2 else .04, "hose", True, (8, 5, 4)[k.d])
    if k.d < 2: k.tube([(.0, -.15, 1.03), (.05, -.17, .93), (.13, -.17, .84), (.17, -.12, .72)], .0115, "hose", sides=(8, 5)[k.d]); k.tube([(.09, .02, 1.0), (.09, -.01, .45)], .010, "pipe", sides=(8, 5)[k.d]); k.box((.03, .05, .13), (.09, .02, 1.03), mat="hose", bevel=.008)


def drain_channel(k):
    """Grated drain for a concrete pad, 4.0 x 0.30, lies 6 mm proud of the floor it is set in."""
    k.box((4.0, .30, .05), (0, 0, -.022), mat="dark", bevel=.002)
    for s in (-1, 1): k.box((4.0, .03, .05), (0, s * .135, -.019), mat="post", bevel=.003)
    for i in range((50, 25, 0)[k.d]): k.box((.022, .24, .012), (-1.96 + 3.92 * i / max(1, (50, 25, 1)[k.d] - 1), 0, .0), mat="post", bevel=0)


def winch_post(k):
    """Anchor to winch from, 0.42 x 0.95 x 1.25: a trunk set 0.6 deep with a raking strut behind (+y), a yellow strap slung round it and a shackle to -y."""
    k.lathe([(0, -.6), (.17, -.6), (.175, 0), (.165, .6), (.16, 1.19), (.13, 1.235), (0, 1.245)], mat="wood", sides=(18, 10, 6)[k.d]); k.solid((.31, .31, 1.24), (0, 0, .62))
    k.tube([(0, .86, -.12), (0, .10, .88)], .085, "wood", sides=(12, 8, 5)[k.d]); k.solid((.17, .17, 1.15), (0, .46, .38), (-37, 0, 0))
    for z in (.30, 1.10):
        if k.d < 2: k.lathe([(.172, 0), (.178, .004), (.178, .046), (.168, .05)], (0, 0, z), "post", (18, 10)[k.d])
    n = (20, 12, 8)[k.d]
    for i in range(3 if k.d < 2 else 1): k.tube([(math.cos(a) * .182, math.sin(a) * .182, .53 + i * .028 + .02 * math.sin(a)) for a in (2 * math.pi * j / n for j in range(n))], .015, "strap", True, (6, 4, 4)[k.d], .5)
    k.tube([(.12, -.14, .55), (.04, -.27, .50), (.02, -.36, .45)], .018, "strap", sides=(6, 4, 3)[k.d]); k.tube([(-.12, -.14, .55), (-.04, -.27, .50), (-.02, -.36, .45)], .018, "strap", sides=(6, 4, 3)[k.d])
    if k.d == 0: k.tube([(-.035, -.36, .445), (-.045, -.40, .425), (-.03, -.45, .395), (.03, -.45, .395), (.045, -.40, .425), (.035, -.36, .445)], .011, "post", sides=8); k.tube([(-.06, -.36, .445), (.06, -.36, .445)], .012, "post", sides=8)


def snow_pole(k):
    """Snow pole for the edge of a mountain track: 2.35 above the ground and 0.45 in it, 0.065 across, dark with an orange top and two white reflectors to -y and +y."""
    n = (12, 7, 4)[k.d]; k.lathe([(0, -.45), (.034, -.45), (.032, 1.75)], mat="pole", sides=n); k.lathe([(.034, 1.75), (.031, 2.33), (.018, 2.35), (0, 2.352)], mat="top", sides=n); k.solid((.07, .07, 2.3), (0, 0, 1.15))
    for z in (1.62, 1.92):
        for s in (-1, 1): k.box((.045, .008, .10 if z < 1.8 else .06), (0, s * .034, z), mat="mirror", bevel=.002)


G = {"post": "metal_grey", "pipe": "paint_grey", "head": "metal_butter", "box": "paint_green"}
make("rinse_frame", rinse_frame, {"steel": G}, surface="metal")
make("hose_post", hose_post, {"green": {"wood": "wood_grey", "post": "metal_grey", "pipe": "paint_grey", "head": "metal_red", "hose": "plastic_green"}})
make("drain_channel", drain_channel, {"steel": {"dark": "metal_black", "post": "metal_grey"}}, surface="metal")
make("winch_post", winch_post, {"raw": {"wood": "wood_grey", "post": "metal_black", "strap": "canvas_butter"}, "dark": {"wood": "wood_dark", "post": "metal_black", "strap": "canvas_butter"}})
make("snow_pole", snow_pole, {"orange": {"pole": "paint_black", "top": "paint_coral", "mirror": "plastic_white"}, "red": {"pole": "paint_black", "top": "paint_red", "mirror": "plastic_white"}}, switch=(0, 40, 120))
