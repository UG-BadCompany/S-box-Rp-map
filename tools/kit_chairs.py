"""Outdoor chairs of the Ironvale kit; the reference for quality and style. Run: python blender_run.py kit_chairs.py [model ...]   (add "textures" once)"""
from kit_core import *

if "textures" in sys.argv: textures(); sys.argv.remove("textures")


def adirondack(k):
    """Classic slatted garden chair: fan back, wide arms, seat falling to the rear."""
    P = "paint"; W = .56
    for s in (-1, 1):
        x = s * (W / 2 - .012)
        k.prism([(-.40, .335), (-.40, .245), (-.33, .20), (.10, .10), (.46, 0), (.60, 0), (.585, .055), (.20, .235), (-.30, .355)], .024, (x, 0, 0), (0, 0, 90), P)                       # seat rail that runs out into the back leg
        k.box((.095, .024, .54), (s * (W / 2 + .012), -.335, .27), (0, 0, 0), P)                                                                   # front leg
        k.prism([(-.44, -.055), (-.40, -.075), (.36, -.045), (.42, 0), (.36, .04), (-.38, .075), (-.44, .06)], .022, (s * (W / 2 + .035), 0, .553), (90, 0, 90), P)   # arm board
        k.prism([(0, 0), (.07, 0), (0, -.17)], .022, (s * (W / 2 + .024), -.29, .54), (0, 0, 90), P, .003)                                          # arm bracket
        if k.d == 0:
            for z in (.32, .24): k.lathe([(.006, 0), (.006, .004), (0, .006)], (s * (W / 2 + .025), -.335, z), "screw", 8, (0, 90 * s, 0))
    for i in range(6):                                                                                                                            # seat slats follow the rail
        t = i / 5; y = -.385 + t * .43; k.box((W + .02, .068, .019), (0, y, .367 - t * .155 - .018 * math.sin(math.pi * t)), (-14 - 8 * t, 0, 0), P)
    k.box((W + .02, .019, .075), (0, -.41, .325), (6, 0, 0), P); n = 7
    for i in range(n):                                                                                                                            # fan back, rounded top
        a = (i - (n - 1) / 2); h = .80 - .021 * a * a; w = .068; top = [(-w / 2, 0), (w / 2, 0), (w / 2 + .006, h - .03), (w * .28, h), (-w * .28, h), (-w / 2 - .006, h - .03)]
        k.prism(top, .017, (a * .071, .085, .19), (-24, a * 2.9, 0), P, .004, "y")
    k.box((.60, .022, .062), (0, .215, .405), (-24, 0, 0), P); k.box((.52, .022, .055), (0, .365, .735), (-24, 0, 0), P)
    k.solid((.70, .82, .10), (0, -.02, .30), (12, 0, 0)); k.solid((.62, .08, .80), (0, .30, .60), (-24, 0, 0)); k.solid((.08, .82, .56), (.32, -.02, .28)); k.solid((.08, .82, .56), (-.32, -.02, .28))


def sling(k):
    """Low folding beach chair: bent tube frame, canvas sling, flat arms."""
    T = "tube"; r = .0125
    for s in (-1, 1):
        x = s * .275
        k.tube([(x, -.36, .035), (x, -.31, .012), (x, .28, .012), (x, .34, .03), (x, .30, .12), (x, .02, .245)], r, T)                              # floor runner and rear stay
        k.tube([(x * .96, -.32, .235), (x * .96, .05, .165), (x * .96, .16, .185), (x * .96, .44, .70), (x * .96, .455, .74)], r, T)                 # seat and back rail
        k.tube([(x, -.31, .012), (x, -.27, .235), (x, -.24, .42)], r, T); k.tube([(x, .02, .015), (x, .30, .435)], r * .9, T)
        k.prism([(-.29, -.026), (-.25, -.034), (.22, -.026), (.25, 0), (.22, .026), (-.25, .034), (-.29, .026)], .018, (x, .01, .43), (90, 0, 90), "arm", .006)
        if k.d == 0: k.lathe([(.017, -.004), (.017, .004), (0, .006)], (x + s * .012, .02, .245), "arm", 10, (0, 90 * s, 0))
    k.tube([(-.264, .455, .74), (-.2, .46, .755), (.2, .46, .755), (.264, .455, .74)], r, T); k.tube([(-.264, -.32, .235), (.264, -.32, .235)], r, T)
    line = [(-.325, .245), (-.20, .195), (-.05, .150), (.06, .140), (.15, .175), (.22, .28), (.30, .42), (.38, .57), (.462, .758)]
    def f(u, v):
        q = v * (len(line) - 1); i = min(int(q), len(line) - 2); t = q - i; p0, p1, p2, p3 = (line[max(0, min(len(line) - 1, i + o))] for o in (-1, 0, 1, 2))
        c = [.5 * (2 * b + (c2 - a) * t + (2 * a - 5 * b + 4 * c2 - d) * t * t + (3 * b - a - 3 * c2 + d) * t ** 3) for a, b, c2, d in zip(p0, p1, p2, p3)]; sag = math.sin(math.pi * u) * math.sin(math.pi * min(1, v * 1.05)) * .035
        return ((u - .5) * .53, c[0] + sag * .5, c[1] - sag)
    k.sheet(f, 10, 28, "sling", .004, None, lambda u, v: (u, v * 2.1)); k.sheet(lambda u, v: ((u - .5) * .44, .40 + v * .055 + .02 * math.sin(math.pi * v) * -1, .60 + v * .125), 6, 4, "sling", .035, None, lambda u, v: (u, v * .4))
    k.solid((.58, .74, .22), (0, -.02, .11)); k.solid((.56, .07, .62), (0, .31, .46), (-28, 0, 0))


def bistro(k):
    """Folding slatted cafe chair: flat steel frame, timber seat and back."""
    F, W = "frame", "slat"
    for s in (-1, 1):
        x = s * .195
        k.tube([(x, -.23, 0), (x, -.19, .09), (x, .13, .56), (x, .195, .70), (x, .215, .84)], .0105, F, flat=.55); k.tube([(x * .93, .23, 0), (x * .93, .18, .09), (x * .93, -.15, .43), (x * .93, -.185, .455)], .0105, F, flat=.55)
        k.tube([(x * .97, -.19, .45), (x * .97, .17, .45)], .009, F, flat=.6); k.lathe([(.013, -.004), (.013, .004), (0, .006)], (x + s * .004, -.005, .262), F, 10, (0, 90 * s, 0))
        for y in (-.23, .23): k.box((.024, .034, .012), (x if y < 0 else x * .93, y, .006), (0, 0, 0), "foot", .003)
    k.tube([(-.195, -.205, .055), (.195, -.205, .055)], .007, F); k.tube([(-.18, .20, .055), (.18, .20, .055)], .007, F)
    for i in range(7): y = -.185 + i * .058; k.box((.40, .046, .014), (0, y, .462 - .010 * math.sin(math.pi * i / 6)), (0, 0, 0), W, .004)
    for z, y in ((.655, .176), (.725, .200), (.795, .210)):
        k.sheet(lambda u, v, z=z, y=y: ((u - .5) * .41, y - .004 + .022 * math.sin(math.pi * u), z + (v - .5) * .052), 10, 2, W, .013, .5)
    k.tube([(-.195, .215, .84), (-.17, .222, .872), (0, .232, .888), (.17, .222, .872), (.195, .215, .84)], .0105, F, flat=.7)
    k.solid((.42, .42, .47), (0, 0, .235)); k.solid((.42, .05, .44), (0, .19, .67))


make("chair_adirondack", adirondack, {"white": {"paint": "paint_white", "screw": "metal_grey"}, "turq": {"paint": "paint_turq", "screw": "metal_grey"}, "coral": {"paint": "paint_coral", "screw": "metal_grey"}, "butter": {"paint": "paint_butter", "screw": "metal_grey"}, "weathered": {"paint": "wood_grey", "screw": "metal_grey"}})
make("chair_beach_sling", sling, {"stripe": {"tube": "metal_white", "arm": "wood_teak", "sling": "canvas_striped_stripe"}, "coral": {"tube": "metal_white", "arm": "wood_teak", "sling": "canvas_striped_coral"}, "navy": {"tube": "metal_grey", "arm": "wood_grey", "sling": "canvas_striped_navy"}, "butter": {"tube": "metal_white", "arm": "wood_pale", "sling": "canvas_butter"}})
make("chair_bistro", bistro, {"teak": {"frame": "metal_black", "slat": "wood_teak", "foot": "plastic_black"}, "white": {"frame": "metal_white", "slat": "paint_white", "foot": "plastic_black"}, "sky": {"frame": "metal_sky", "slat": "paint_sky", "foot": "plastic_black"}, "green": {"frame": "metal_green", "slat": "wood_pale", "foot": "plastic_black"}})
