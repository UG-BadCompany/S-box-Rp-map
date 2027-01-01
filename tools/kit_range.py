"""Dry Fork shooting range: targets, stands, benches, control posts and signs. Own designs, no brands, no new textures; words are letter outlines of the engine's Poppins font, cut as geometry on boards.
Run: python blender_run.py kit_range.py [model ...]   It writes to .build/kit_range; kit_range_install.py tests every file outside the editor and copies it into Assets. Placed by range.cs, moved by ironvale_range.csx.
Fronts face -y (towards the shooter), ground pieces stand on z 0. Pieces that move have their origin on the axis they turn about (x axis). A piece is made wider than 1.3 m where it has to be seen from far:
kit pieces vanish by size. Heights that range.cs uses: rack_plates_steel hinges at z 1.12, x -1.25 .. 1.25 every 0.5; gong_frame axis z 1.55; gong_frame_large axis z 2.05; target_lifter hinge z 0.30, y 0.05; target_popper_base hinge z 0.07."""
import kit_core
from kit_core import *

kit_core.MDL = ROOT / ".build" / "kit_range"; kit_core.MDL.mkdir(parents=True, exist_ok=True); M.update(materials())
FONTS = Path(r"C:\Program Files (x86)\Steam\steamapps\common\sbox\core\fonts"); CUT = {}


def S(slots, **versions): return {n: dict(zip(slots.split(), v.split())) for n, v in versions.items()}


def glyphs(s, font, res):
    """Triangles of a line of text, capital height 1, from x 0; cached."""
    if (s, font, res) not in CUT:
        c = bpy.data.curves.new("t", "FONT"); c.body = s; c.font = bpy.data.fonts.load(str(FONTS / font), check_existing=True); c.space_character = 1.05; c.resolution_u = res; o = bpy.data.objects.new("t", c); bpy.context.collection.objects.link(o); bpy.context.view_layer.update()
        me = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); bm = bmesh.new(); bm.from_mesh(me); bpy.data.objects.remove(o); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.verts.index_update()
        x0 = min(v.co.x for v in bm.verts); P = [((v.co.x - x0) / .4125, v.co.y / .4125) for v in bm.verts]; T = [[v.index for v in f.verts][::1 if f.normal.z > 0 else -1] for f in bm.faces]; CUT[s, font, res] = P, T, max(p[0] for p in P); bm.free()
    return CUT[s, font, res]


def word(k, s, width, x, y, z, m, cap=9.0, mid=True, back=False, lift=.004, bold=True):
    """A line fitted to width, capitals at most cap high, foot on z, standing lift proud of the plane y. back: on the other side of a board, read from +y."""
    P, T, w = glyphs(s, "Poppins-Bold.ttf" if bold else "Poppins-SemiBold.ttf", (2, 1, 1)[k.d]); f = min(width / w, cap); x0 = -w * f / 2 if mid else 0; g = -1 if back else 1
    bm = bmesh.new(); vs = [bm.verts.new((x + g * (x0 + p[0] * f), y - g * lift, z + p[1] * f)) for p in P]
    for t in T:
        try: bm.faces.new([vs[i] for i in t])
        except ValueError: pass
    k._add(bm, m, sharp=30); return f


def disc(k, r0, r1, x, y, z, m, n=None):
    """Flat ring seen from -y, without anything behind it in the same plane."""
    n = n or (32, 16, 10)[k.d]; bm = bmesh.new(); a = [bm.verts.new((x + r1 * math.cos(2 * math.pi * i / n), y, z + r1 * math.sin(2 * math.pi * i / n))) for i in range(n)]
    if r0 <= 0: bm.faces.new(a)
    else:
        b = [bm.verts.new((x + r0 * math.cos(2 * math.pi * i / n), y, z + r0 * math.sin(2 * math.pi * i / n))) for i in range(n)]
        for i in range(n): bm.faces.new((b[i], a[i], a[(i + 1) % n], b[(i + 1) % n]))
    k._add(bm, m)


def bolt(k, x, y, z, m="dark", r=.012):
    if k.d == 0: k.lathe([(r, 0), (r, .008), (0, .010)], (x, y, z), m, 6, (90, 0, 0))


def plank(k, size, at, m, turn=(0, 0, 0), b=.006): k.box(size, at, turn, m, b)


# ---------------------------------------------------------------- targets that move
BODY = [(-.06, 0), (.06, 0), (.06, .22), (.20, .27), (.23, .34), (.23, .74), (.17, .82), (.085, .84), (.085, .90), (.095, .98), (.06, 1.05), (-.06, 1.05), (-.095, .98), (-.085, .90), (-.085, .84), (-.17, .82), (-.23, .74), (-.23, .34), (-.20, .27), (-.06, .22)]


def person(k, y=0, z=0, plate="plate", mark="mark"):
    """Plain steel figure, shoulders and head, 0.46 x 1.05, with a painted ring on the chest."""
    k.prism(BODY, .012, (0, y, z), (0, 0, 0), plate, .003); disc(k, .075, .095, 0, y - .0085, z + .58, mark); disc(k, 0, .022, 0, y - .0085, z + .58, mark)
    k.solid((.46, .05, .52), (0, y, z + .56)); k.solid((.18, .05, .22), (0, y, z + .94)); k.solid((.12, .05, .3), (0, y, z + .15))


def target_silhouette(k): person(k); k.tube([(-.09, 0, 0), (.09, 0, 0)], .016, "dark"); [k.box((.05, .010, .20), (x, .011, .11), (0, 0, 0), "dark", .002) for x in (-.03, .03)]


def target_popper(k):
    """Falling steel: round head on a tapered column, 1.05 high; axis at the foot."""
    n = (18, 10, 7)[k.d]; a0 = math.asin(.07 / .15); o = [(-.10, 0), (.10, 0), (.07, .76)] + [(.15 * math.sin(math.pi - a0 - (2 * math.pi - 2 * a0) * i / n), .90 - .15 * math.cos(math.pi - a0 - (2 * math.pi - 2 * a0) * i / n)) for i in range(1, n)] + [(-.07, .76)]
    k.prism([(x, z) for x, z in o], .014, (0, 0, 0), (0, 0, 0), "plate", .003); disc(k, .05, .068, 0, -.0095, .90, "mark"); k.tube([(-.13, 0, 0), (.13, 0, 0)], .016, "dark"); k.solid((.20, .05, .78), (0, 0, .39)); k.solid((.30, .05, .30), (0, 0, .90))


def plate_round(k): k.lathe([(0, -.005), (.11, -.005), (.11, .005), (0, .005)], (0, 0, .17), "plate", (24, 12, 8)[k.d], (90, 0, 0)); k.box((.05, .012, .09), (0, .008, .045), (0, 0, 0), "dark", .002); k.tube([(-.045, 0, 0), (.045, 0, 0)], .012, "dark"); k.solid((.22, .05, .22), (0, 0, .17)); k.solid((.06, .05, .08), (0, 0, .04))


def gong(k, wide, drop, r, square):
    """Plate on two chains under a turning bar, all one piece that swings about the bar."""
    k.tube([(-wide / 2, 0, 0), (wide / 2, 0, 0)], .022, "dark")
    for s in (-1, 1):
        x = s * r * .62; k.lathe([(.036, -.03), (.036, .03)], (x, 0, 0), "dark", 10, (0, 90, 0)); n = 9 if k.d == 0 else 1; top, foot = -.03, -drop + r * .74
        if k.d == 0:
            for i in range(n): z = top + (foot - top) * (i + .5) / n; k.box((.030 if i % 2 else .008, .008 if i % 2 else .030, (top - foot) / n * 1.12), (x, 0, z), (0, 0, 0), "dark", .003)
        else: k.box((.018, .018, top - foot), (x, 0, (top + foot) / 2), (0, 0, 0), "dark", 0)
        bolt(k, x, -.009, foot - .03, "dark", .018)
    if square: c = r * .30; k.prism([(-r + c, -r), (r - c, -r), (r, -r + c), (r, r - c), (r - c, r), (-r + c, r), (-r, r - c), (-r, -r + c)], .016, (0, 0, -drop), (0, 0, 0), "plate", .004)
    else: k.lathe([(0, -.008), (r, -.008), (r, .008), (0, .008)], (0, 0, -drop), "plate", (30, 16, 9)[k.d], (90, 0, 0))
    disc(k, r * .30, r * .38, 0, -.0105, -drop, "mark"); disc(k, 0, r * .10, 0, -.0105, -drop, "mark"); k.solid((r * 1.86, .05, r * 1.86), (0, 0, -drop))


def target_trolley(k):
    """Runner: the figure on a two-wheeled carriage that hangs over the rail of rail_target; it moves along x. Origin on the ground under it."""
    person(k, 0, .52); k.box((.42, .10, .06), (0, .02, .47), (0, 0, 0), "dark", .006); [k.box((.05, .03, .24), (x, .012, .60), (0, 0, 0), "dark", .003) for x in (-.03, .03)]
    for x in (-.15, .15): k.lathe([(0, -.02), (.055, -.02), (.045, -.006), (.045, .006), (.055, .02), (0, .02)], (x, .02, .405), "dark", 14, (90, 0, 0)); k.box((.03, .012, .16), (x, .052, .43), (0, 0, 0), "dark", .002)
    k.box((1.32, .02, .02), (0, .06, .44), (0, 0, 0), "dark", .003)   # tow bar to the cable


PLATE = S("plate mark dark", white="metal_white metal_red metal_black", coral="metal_coral metal_white metal_black", butter="metal_butter metal_navy metal_black", sand="metal_sand metal_red metal_black")
STEEL = dict(surface="metal")
make("target_silhouette", target_silhouette, PLATE, **STEEL); make("target_popper", target_popper, PLATE, **STEEL); make("plate_round", plate_round, S("plate dark", white="metal_white metal_black", coral="metal_coral metal_black", butter="metal_butter metal_black"), **STEEL)
make("gong_round", lambda k: gong(k, 1.44, .78, .30, False), PLATE, **STEEL); make("gong_square", lambda k: gong(k, 1.44, .80, .32, True), PLATE, **STEEL); make("gong_large", lambda k: gong(k, 2.70, 1.10, .52, False), PLATE, **STEEL); make("target_trolley", target_trolley, PLATE, **STEEL)


# ---------------------------------------------------------------- stands that stay
def target_lifter(k):
    """Pop-up machine: weatherproof box with a hinge shaft, behind a sloped armour plate. Figure's axis at y 0.05, z 0.30."""
    k.box((.52, .34, .22), (0, .12, .13), (0, 0, 0), "case", .012); k.box((.54, .36, .015), (0, .12, .245), (0, 0, 0), "case", .004); k.box((.10, .012, .06), (.15, .294, .14), (0, 0, 0), "dark", .003)
    for x in (-.13, .13): k.box((.02, .07, .10), (x, .05, .28), (0, 0, 0), "dark", .003)
    k.box((.78, .014, .40), (0, -.15, .19), (-16, 0, 0), "plate", .004); [k.tube([(x, -.11, .30), (x, .02, .02)], .012, "dark") for x in (-.3, .3)]; k.box((.60, .52, .02), (0, .05, .01), (0, 0, 0), "dark", .003); k.solid((.78, .5, .30), (0, .05, .15))


def target_popper_base(k):
    k.box((.46, .62, .02), (0, .06, .01), (0, 0, 0), "plate", .004); [k.box((.02, .08, .12), (x, 0, .07), (0, 0, 0), "plate", .004) for x in (-.15, .15)]; k.box((.24, .06, .05), (0, .28, .045), (0, 0, 0), "dark", .008)
    [k.lathe([(.022, 0), (.022, .02), (0, .026)], (x, y, .02), "dark", 8) for x in (-.19, .19) for y in (-.21, .33) if k.d == 0]; k.solid((.46, .62, .08), (0, .06, .04))


def rack_plates_steel(k):
    """Six-plate rack: square beam on two trestles, 3.0 wide, hinges on top at z 1.12."""
    k.box((3.0, .10, .10), (0, .02, 1.05), (0, 0, 0), "frame", .008); k.box((2.96, .012, .20), (0, -.045, 1.0), (0, 0, 0), "plate", .003)
    for x in (-1.3, 1.3):
        for y in (-.42, .46): k.tube([(x, .02, 1.02), (x, y, .02)], .028, "frame", sides=(8, 6, 4)[k.d]); k.box((.12, .12, .015), (x, y, .008), (0, 0, 0), "frame", .003)
        k.tube([(x, -.24, .42), (x, .27, .42)], .016, "frame")
    k.tube([(-1.3, .27, .42), (1.3, .27, .42)], .018, "frame")
    for i in range(6):
        x = -1.25 + i * .5; [k.box((.012, .05, .05), (x + s * .055, 0, 1.115), (0, 0, 0), "frame", .002) for s in (-1, 1)]; k.box((.07, .05, .012), (x, .085, 1.106), (0, 0, 0), "frame", .002)
    k.solid((3.0, .12, .22), (0, 0, 1.0)); [k.solid((.08, .9, 1.0), (x, .02, .5)) for x in (-1.3, 1.3)]


def gong_frame(k, wide, high):
    """A-shaped steel legs with bearings for the turning bar."""
    for s in (-1, 1):
        x = s * wide / 2
        for y in (-.62, .62): k.tube([(x, 0, high), (x + s * .10, y * high / 1.55, -.10)], .034, "frame", sides=(8, 6, 4)[k.d])
        k.tube([(x + s * .055, -.33 * high / 1.55, high * .47), (x + s * .055, .33 * high / 1.55, high * .47)], .018, "frame"); k.box((.07, .11, .12), (x, 0, high), (0, 0, 0), "plate", .008)
        k.solid((.12, .7, high), (x + s * .04, 0, high / 2))
    k.tube([(-wide / 2 - .055, .33 * high / 1.55, high * .47), (wide / 2 + .055, .33 * high / 1.55, high * .47)], .018, "frame")


def rail_target(k):
    """Track for target_trolley, bay of 3.00 along x: rail at z 0.34 on short posts behind a low armour plate, tow cable beside it."""
    k.box((3.0, .05, .05), (0, .02, .335), (0, 0, 0), "frame", .004); k.box((3.0, .014, .34), (0, -.20, .17), (-10, 0, 0), "plate", .003); k.tube([(-1.5, .09, .44), (1.5, .09, .44)], .005, "frame", sides=4, caps=False)
    for x in (-1.2, 0, 1.2): k.box((.06, .06, .34), (x, .02, .15), (0, 0, 0), "frame", .004); k.box((.05, .20, .03), (x, -.09, .25), (0, 0, 0), "frame", .003); k.box((.26, .30, .02), (x, .02, .01), (0, 0, 0), "frame", .003)
    k.solid((3.0, .30, .36), (0, -.05, .18))


def rail_target_end(k):
    """End of the track: winch drum and motor under a sheet hood."""
    k.box((.62, .50, .52), (0, .10, .28), (0, 0, 0), "plate", .02); k.box((.66, .54, .02), (0, .10, .55), (0, 0, 0), "plate", .006); k.box((.70, .60, .04), (0, .10, .02), (0, 0, 0), "frame", .006); k.lathe([(0, -.03), (.09, -.03), (.09, .03), (0, .03)], (-.32, .09, .42), "frame", 14, (0, 90, 0))
    if k.d == 0: [k.box((.34, .006, .016), (0, .353, .20 + i * .05), (0, 0, 0), "frame", .002) for i in range(5)]
    k.solid((.66, .56, .56), (0, .10, .28))


def target_paper(k):
    """Timber stand on two steel feet with a square paper target, black and white rings, bull at z 1.35."""
    for x in (-.30, .30): plank(k, (.045, .022, 1.75), (x, .02, .90), "wood"); k.box((.05, .62, .05), (x, .02, .03), (0, 0, 0), "steel", .005); k.box((.06, .04, .14), (x, .02, .11), (0, 0, 0), "steel", .004)
    for z in (.98, 1.72): plank(k, (.68, .020, .045), (0, .041, z), "wood")
    k.box((.62, .012, .78), (0, 0, 1.35), (0, 0, 0), "card", .001); q = -.0095
    for r0, r1, m in ((0, .028, "card2"), (.028, .10, "ink"), (.103, .172, "ink2"), (.232, .236, "ink"), (.292, .296, "ink")): disc(k, r0, r1, 0, q, 1.35, "ink" if m.startswith("ink") else "red")
    if k.d < 2: [k.box((.018, .010, .03), (x, -.008, z), (0, 0, 0), "steel", .002) for x in (-.27, .27) for z in (.99, 1.71)]
    k.solid((.62, .04, .80), (0, 0, 1.35)); k.solid((.66, .05, .95), (0, .02, .5))


STAND = S("frame plate dark", grey="metal_grey metal_sand metal_black", green="metal_green metal_sand metal_black", rust="metal_black metal_grey metal_red")
make("target_lifter", target_lifter, S("case plate dark", green="metal_green metal_sand metal_black", grey="metal_grey metal_sand metal_black"), **STEEL); make("target_popper_base", target_popper_base, S("plate dark", grey="metal_grey plastic_black"), **STEEL)
two = S("frame plate", grey="metal_grey metal_sand", green="metal_green metal_sand", black="metal_black metal_grey"); make("rack_plates_steel", rack_plates_steel, two, **STEEL); make("gong_frame", lambda k: gong_frame(k, 1.44, 1.55), two, **STEEL); make("gong_frame_large", lambda k: gong_frame(k, 2.70, 2.05), two, **STEEL); make("rail_target", rail_target, two, **STEEL); make("rail_target_end", rail_target_end, two, **STEEL)
make("target_paper", target_paper, S("wood card ink red steel", white="wood_pale paint_white plastic_black metal_red metal_grey", sand="wood_grey paint_sand plastic_black metal_red metal_grey"))


# ---------------------------------------------------------------- the firing line
def bench_shooting(k):
    """Heavy timber shooting bench, 1.25 wide, 1.30 deep, top at 0.78, cut away on the right for the shooter, with a fixed seat. The shooter sits at -y and looks to +y."""
    k.prism([(-.62, -.62), (-.10, -.62), (-.10, -.16), (.62, -.16), (.62, .66), (-.62, .66)], .06, (0, 0, .75), (-90, 0, 0), "top", .010)
    for x, y, s in ((-.42, -.42, .16), (-.42, .46, .16), (.44, .28, .16)): plank(k, (s, s, .72), (x, y, .36), "leg", b=.012)
    plank(k, (.92, .10, .12), (0, .38, .62), "leg"); plank(k, (.10, .95, .12), (-.42, .02, .62), "leg"); k.prism([(-.21, -.18), (.21, -.18), (.21, .18), (-.21, .18)], .05, (.24, -.52, .47), (-90, 0, 0), "top", .012); plank(k, (.13, .13, .45), (.24, -.52, .225), "leg", b=.01); plank(k, (.74, .09, .09), (-.10, -.50, .10), "leg")
    k.solid((1.24, .82, .78), (0, .25, .39)); k.solid((.52, .48, .78), (-.36, -.38, .39)); k.solid((.42, .36, .50), (.24, -.52, .25))


def rest_bags(k):
    """Two sand bags as a rifle rest, 0.36 x 0.30 x 0.17."""
    k.cushion((.36, .17, .11), (0, 0, .055), (0, 0, 4), "bag", .5); k.cushion((.30, .13, .09), (.01, .01, .135), (0, 0, -5), "bag", .55); k.tube([(-.17, 0, .06), (-.20, .01, .07)], .018, "tie"); k.solid((.34, .16, .17), (0, 0, .085))


def divider_lane(k):
    """Partition between two lanes: 1.30 deep (y), 1.95 high, ply lining in a steel frame, hooks for ear defenders. Origin in the middle of its foot."""
    for y in (-.63, .63): k.box((.05, .05, 1.95), (0, y, .975), (0, 0, 0), "frame", .004); k.box((.16, .12, .012), (0, y, .006), (0, 0, 0), "frame", .003)
    for z in (.22, 1.92): k.box((.05, 1.21, .05), (0, 0, z), (0, 0, 0), "frame", .004)
    k.box((.03, 1.22, 1.66), (0, 0, 1.07), (0, 0, 0), "board", .003); [k.box((.034, .012, 1.64), (0, y, 1.07), (0, 0, 0), "frame", .001) for y in (-.21, .21)]
    for s in (-1, 1): k.tube([(s * .017, -.38, 1.52), (s * .07, -.38, 1.51), (s * .075, -.38, 1.56)], .007, "frame", sides=(6, 4, 4)[k.d])
    k.solid((.06, 1.3, 1.95), (0, 0, .975))


def post_control(k, labels):
    """Control post with a sloped plate, plate middle at z 1.06; button seats at x given by range.cs (0.13 apart), names under them."""
    n = len(labels); w = max(.26, .15 * n + .06); k.box((.09, .07, .92), (0, .03, .46), (0, 0, 0), "case", .008); k.box((.24, .20, .015), (0, .03, .008), (0, 0, 0), "case", .003); k.box((w, .13, .27), (0, .03, 1.06), (0, 0, 0), "case", .014); k.box((w - .03, .006, .24), (0, -.037, 1.06), (0, 0, 0), "face", .002)
    for i, l in enumerate(labels):
        x = (i - (n - 1) / 2) * .15; k.lathe([(.034, 0), (.034, .006), (.028, .008), (0, .008)], (x, -.040, 1.085), "case", (18, 10, 8)[k.d], (90, 0, 0)); word(k, l, .135, x, -.040, .985, "ink", .022, lift=.0015)
    k.solid((w, .13, .27), (0, .03, 1.06)); k.solid((.10, .08, .92), (0, .03, .46))


def button_range(k): k.lathe([(.024, 0), (.024, .010), (.021, .016), (0, .018)], (0, 0, 0), "key", (20, 12, 8)[k.d], (90, 0, 0)); k.solid((.10, .09, .10), (0, -.04, 0))


def barrel_clearing(k):
    """Sand-filled steel drum tilted in a frame: guns are made safe with the muzzle in it. 0.62 across, mouth towards -y, middle at z 0.95."""
    k.lathe([(0, -.42), (.27, -.42), (.285, -.40), (.285, -.15), (.295, -.14), (.285, -.13), (.285, .13), (.295, .14), (.285, .15), (.285, .40), (.27, .42), (.255, .40), (.255, .30)], (0, .08, .92), "drum", None, (55, 0, 0)); k.lathe([(0, .305), (.254, .295)], (0, .08, .92), "sand", None, (55, 0, 0)); k.lathe([(.05, .30), (.05, .34), (.035, .34), (.035, .30)], (0, .08, .92), "frame", 12, (55, 0, 0))
    for x in (-.31, .31):
        for y in (-.26, .42): k.tube([(x, .08, .92), (x * 1.08, y, .01)], .020, "frame")
        k.tube([(x * 1.05, -.15, .32), (x * 1.05, .31, .32)], .013, "frame")
    k.tube([(-.32, .31, .32), (.32, .31, .32)], .013, "frame"); k.solid((.62, .72, 1.25), (0, .08, .63))


make("bench_shooting", bench_shooting, S("top leg", teak="wood_grey wood_dark", pale="wood_pale wood_grey", green="paint_green wood_dark")); make("rest_bags", rest_bags, S("bag tie", sand="canvas_sand canvas_black", green="canvas_green canvas_sand")); make("divider_lane", divider_lane, S("frame board", grey="metal_grey wood_pale", green="metal_green wood_pale"))
CASE = S("case face ink", grey="metal_grey plastic_black plastic_white"); make("post_range_pistol", lambda k: post_control(k, ["STEEL UP", "POP-UPS"]), CASE, surface="metal"); make("post_range_rifle", lambda k: post_control(k, ["RUNNER", "SPEED", "POP-UPS", "STEEL UP"]), CASE, surface="metal")
make("button_range", button_range, S("key", green="plastic_green", red="plastic_red", amber="plastic_butter", white="plastic_white"), surface="plastic"); make("barrel_clearing", barrel_clearing, S("drum sand frame", red="metal_red canvas_sand metal_black", navy="metal_navy canvas_sand metal_grey"), surface="metal")


# ---------------------------------------------------------------- signs
def posts(k, xs, high, size=.10, y=.05, deep=.5): [plank(k, (size, size, high + deep), (x, y + size / 2, (high - deep) / 2), "post", b=.008) for x in xs]


def boards(k, w, z0, z1, n, y=0, t=.035):
    h = (z1 - z0) / n; [plank(k, (w - (.02 if i % 2 else 0), t, h - .008), (0, y + t / 2, z0 + h * (i + .5)), "board", b=.005) for i in range(n)]


def sign_range_road(k):
    """Entrance sign, 3.30 x 1.55 between z 0.95 and 2.50 on two posts; both sides read."""
    posts(k, (-1.35, 1.35), 2.75, .14, .0); boards(k, 3.3, .95, 2.5, 6, -.04); boards(k, 3.3, .95, 2.5, 6, .145)
    for b, y in ((False, -.04), (True, .18)): word(k, "DRY FORK", 2.4, 0, y, 1.98, "ink", .34, back=b, lift=.010); word(k, "SHOOTING RANGE", 2.9, 0, y, 1.58, "ink", .30, back=b, lift=.010); word(k, "PISTOL    RIFLE    LONG RANGE", 2.8, 0, y, 1.16, "ink2", .15, back=b, lift=.008)
    k.solid((3.3, .22, 1.55), (0, .07, 1.72)); [k.solid((.14, .14, 1.0), (x, .07, .5)) for x in (-1.35, 1.35)]


def sign_range_rules(k):
    """Rules at the way to the firing line: 1.50 x 1.30, z 0.75 to 2.05."""
    posts(k, (-.62, .62), 2.2, .09, .03); k.box((1.5, .03, 1.3), (0, .015, 1.4), (0, 0, 0), "board", .006); k.box((1.5, .006, .26), (0, -.002, 1.90), (0, 0, 0), "head", .001); word(k, "RANGE RULES", 1.2, 0, -.005, 1.845, "board", .12)
    for i, l in enumerate(("TREAT EVERY GUN AS LOADED", "POINT IT DOWNRANGE ONLY", "FINGER OFF THE TRIGGER", "EARS AND EYES PROTECTED", "CEASE FIRE MEANS STOP")): word(k, l, 1.3, -.66, 0, 1.60 - i * .175, "ink", .072, mid=False, lift=.003, bold=False)
    k.solid((1.5, .10, 1.3), (0, .04, 1.4))


def hung(k, s, t):
    """Board under the front beam of the roof, 2.60 x 0.42, hung by two straps: z 0 is the underside of the beam. Both sides read."""
    k.box((2.6, .04, .42), (0, 0, -.29), (0, 0, 0), "board", .006); [k.box((.04, .008, .12), (x, 0, -.05), (0, 0, 0), "post", .002) for x in (-1.0, 1.0)]
    for b, y in ((False, -.02), (True, .02)): word(k, s, 1.5, -.42, y, -.375, "ink", .17, back=b) if not b else word(k, s, 1.5, .42, y, -.375, "ink", .17, back=b); word(k, t, .72, (.80 if not b else -.80), y, -.35, "ink2", .11, back=b)
    k.solid((2.6, .05, .42), (0, 0, -.29))


def dist(k, s):
    """Distance board 1.40 x 0.62 on one post, z 0.60 to 1.22."""
    posts(k, (0,), 1.2, .09, .03); k.box((1.4, .03, .62), (0, .015, .91), (0, 0, 0), "board", .006); word(k, s, 1.1, 0, 0, .75, "ink", .33, lift=.006); k.solid((1.4, .10, .62), (0, .04, .91)); k.solid((.1, .1, .6), (0, .07, .3))


def lane(k, s): k.box((.26, .012, .26), (0, 0, 0), (0, 0, 0), "board", .004); word(k, s, .16, 0, -.006, -.075, "ink", .15, lift=.003)


def sign_range_danger(k):
    """Warning at the outer bank, 0.95 x 0.62, z 0.95 to 1.57."""
    posts(k, (0,), 1.55, .08, .02); k.box((.95, .02, .62), (0, .01, 1.26), (0, 0, 0), "board", .004); k.box((.95, .006, .24), (0, -.002, 1.45), (0, 0, 0), "head", .001); word(k, "DANGER", .72, 0, -.005, 1.395, "board", .125); word(k, "LIVE FIRING", .82, 0, 0, 1.165, "ink", .095, lift=.003); word(k, "KEEP OUT", .60, 0, 0, 1.02, "ink", .085, lift=.003); k.solid((.95, .08, .62), (0, .03, 1.26)); k.solid((.08, .08, .95), (0, .06, .47))


def sign_range_club(k):
    """Name board for the wall of the club house, 4.20 x 0.72, back on y 0, z 0 is its middle."""
    k.box((4.2, .05, .72), (0, -.025, 0), (0, 0, 0), "board", .010); k.box((4.28, .02, .80), (0, -.010, 0), (0, 0, 0), "post", .006); word(k, "DRY FORK RANGE", 3.7, 0, -.05, -.17, "ink", .36, lift=.012); k.solid((4.28, .06, .8), (0, -.03, 0))


WOOD = S("post board ink ink2", teak="wood_dark wood_grey plastic_white plastic_butter", green="wood_dark paint_green plastic_white plastic_butter"); PLAIN = S("post board ink", white="wood_grey paint_white plastic_black", butter="wood_grey paint_butter plastic_black")
make("sign_range_road", sign_range_road, WOOD); make("sign_range_club", sign_range_club, S("post board ink", green="wood_dark paint_green plastic_white")); make("sign_range_rules", sign_range_rules, S("post board head ink", white="wood_grey paint_white paint_red plastic_black")); make("sign_range_danger", sign_range_danger, S("post board head ink", white="metal_grey paint_white paint_red plastic_black"))
for n, s, t in (("pistol", "PISTOL", "10-25 M"), ("rifle", "RIFLE", "50-100 M"), ("long", "LONG RANGE", "100-250 M")): make(f"sign_range_{n}", lambda k, s=s, t=t: hung(k, s, t), S("board post ink ink2", green="paint_green metal_black plastic_white plastic_butter"))
for m in (10, 15, 25, 50, 75, 100, 150, 200, 250): make(f"sign_dist_{m}", lambda k, m=m: dist(k, f"{m}"), PLAIN)
for i in range(1, 7): make(f"sign_lane_{i}", lambda k, i=i: lane(k, str(i)), S("board ink", white="paint_white plastic_black"))
