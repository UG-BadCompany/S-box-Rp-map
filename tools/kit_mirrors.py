"""Bathroom mirrors of the Ironvale kit. No text, no brands, no new textures: the glass is kith_mirror_glass of kit_home.py, no real reflection.
Run: python blender_run.py kit_mirrors.py [model ...] ; python kit_mirrors_install.py    (written to .build/kit_mirrors, crash-tested there, then copied to Assets)
All: origin at the floor, back on y 0, front -y, no collision. They hang over a basin whose top is at 1.00 to 1.03 m. Placed by tools/mirrors.cs."""
import kit_core
from kit_core import *
kit_core.MDL = ROOT / ".build" / "kit_mirrors"; kit_core.MDL.mkdir(parents=True, exist_ok=True)
P = "materials/ironvale_kit/"; M.update(materials())
for n in ("brass", "steel", "chrome"): M[f"bare_{n}"] = f"{P}kith_bare_{n}.vmat"
M["mirror_glass"] = f"{P}kith_mirror_glass.vmat"
for n in ("oak", "walnut"): M[f"wood_{n}"] = f"{P}kith_wood_{n}.vmat"


def B(k, x0, x1, y0, y1, z0, z1, m, b=.003, lod=2):
    if k.d <= lod: k.box((x1 - x0, y1 - y0, z1 - z0), ((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (0, 0, 0), m, b if k.d == 0 else 0)


def rim(k, w, z0, z1, t, d, m="frame"):
    """Four bars round an opening w wide from z0 to z1; t = width of a bar, d = depth."""
    for s in (-1, 1): B(k, min(s * w / 2, s * (w / 2 + t)), max(s * w / 2, s * (w / 2 + t)), -d, 0, z0 - t, z1 + t, m)
    B(k, -w / 2, w / 2, -d, 0, z1, z1 + t, m); B(k, -w / 2, w / 2, -d, 0, z0 - t, z0, m)


def mirror_clip(k):
    """Cheap flat: a bare pane held by four clips, 0.46 x 0.016 x 0.62, from 1.26 to 1.88."""
    B(k, -.23, .23, -.010, -.004, 1.26, 1.88, "mirror", .0015)
    for x in (-.15, .15):
        for z in (1.26, 1.88): B(k, x - .012, x + .012, -.016, 0, z - .014, z + .014, "clip", .002, 1)


def mirror_slim(k):
    """Narrow one for tight corners, 0.36 x 0.022 x 0.76 in a thin frame, from 1.20 to 1.96."""
    rim(k, .32, 1.22, 1.94, .02, .022); B(k, -.32 / 2, .32 / 2, -.010, -.002, 1.22, 1.94, "mirror", 0)


def mirror_shelf(k):
    """Pane with a narrow shelf under it on two brackets, 0.54 x 0.12 x 0.71, from 1.19 to 1.90."""
    B(k, -.25, .25, -.012, 0, 1.23, 1.90, "mirror", .002); B(k, -.27, .27, -.115, 0, 1.205, 1.222, "shelf", .003)
    for x in (-.20, .20): B(k, x - .008, x + .008, -.09, 0, 1.19, 1.205, "metal", 0, 1)
    if k.d < 2: k.tube([(-.255, -.012, 1.245), (-.255, -.105, 1.245), (.255, -.105, 1.245), (.255, -.012, 1.245)], .004, "metal", sides=(6, 4, 4)[k.d])


def mirror_cabinet(k):
    """Mirror cabinet with two doors, 0.56 x 0.135 x 0.64, from 1.24 to 1.88."""
    B(k, -.28, .28, -.115, 0, 1.24, 1.88, "body", .004)
    for s in (-1, 1):
        a, b = sorted((s * .002, s * .278)); B(k, a, b, -.131, -.116, 1.244, 1.876, "body", .002, 1); B(k, a + .012, b - .012, -.1335, -.131, 1.256, 1.864, "mirror", 0)
        k.lathe([(.007, 0), (.007, .010), (0, .012)], (s * .022, -.1335, 1.29), "metal", 8, (90, 0, 0)) if k.d == 0 else None


def mirror_cabinet_slim(k):
    """Mirror cabinet with one door, 0.38 x 0.135 x 0.60, from 1.24 to 1.84."""
    B(k, -.19, .19, -.115, 0, 1.24, 1.84, "body", .004); B(k, -.188, .188, -.131, -.116, 1.244, 1.836, "body", .002, 1); B(k, -.174, .174, -.1335, -.131, 1.258, 1.822, "mirror", 0)
    if k.d == 0: k.lathe([(.007, 0), (.007, .010), (0, .012)], (.155, -.1335, 1.29), "metal", 8, (90, 0, 0))


def mirror_villa(k):
    """Large one in a deep two-step frame, 0.76 x 0.040 x 0.94, from 1.22 to 2.16."""
    rim(k, .68, 1.26, 2.12, .04, .040); rim(k, .648, 1.276, 2.104, .016, .032, "inner") if k.d < 2 else None
    B(k, -.34, .34, -.030, -.026, 1.26, 2.12, "mirror", 0)


def S(slots, **v): s = slots.split(); return {n: dict(zip(s, x.split())) for n, x in v.items()}


make("mirror_clip", mirror_clip, S("mirror clip", steel="mirror_glass bare_steel", brass="mirror_glass bare_brass", white="mirror_glass plastic_white"))
make("mirror_slim", mirror_slim, S("frame mirror", white="paint_white mirror_glass", oak="wood_oak mirror_glass", black="metal_black mirror_glass"))
make("mirror_shelf", mirror_shelf, S("mirror shelf metal", white="mirror_glass paint_white bare_chrome", oak="mirror_glass wood_oak metal_black", walnut="mirror_glass wood_walnut bare_brass"))
make("mirror_cabinet", mirror_cabinet, S("body mirror metal", white="paint_white mirror_glass bare_chrome", oak="wood_oak mirror_glass metal_black", grey="paint_grey mirror_glass bare_steel"))
make("mirror_cabinet_slim", mirror_cabinet_slim, S("body mirror metal", white="paint_white mirror_glass bare_chrome", oak="wood_oak mirror_glass metal_black", grey="paint_grey mirror_glass bare_steel"))
make("mirror_villa", mirror_villa, S("frame inner mirror", brass="bare_brass metal_black mirror_glass", black="metal_black bare_brass mirror_glass", walnut="wood_walnut bare_brass mirror_glass", steel="bare_steel metal_grey mirror_glass", oak="wood_oak wood_walnut mirror_glass"))
