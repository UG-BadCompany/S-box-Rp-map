"""Lifts: cab, sliding leaf, landing frame, buttons, operating panels, goods platform and gate.
Run: python blender_run.py kit_lift.py [model ...]   It writes to .build/lift_models; kit_lift_install.py tests each file and then copies it into Assets.
All pieces of one lift share one origin: middle of the door opening, floor level, y 0 = BACK of the lobby wall. The lobby lies towards -y, the shaft towards +y.
Passenger door opening 1.10 x 2.15 m. The moving pieces are placed and driven by tools/lifts.cs."""
import kit_core
from kit_core import *

kit_core.MDL = ROOT / ".build" / "lift_models"; kit_core.MDL.mkdir(parents=True, exist_ok=True)
M.update(materials()); P = "materials/ironvale_kit/"
M.update(bare_steel=P + "kit_street_steel.vmat", bare_brass=vmat("kit_lift_brass", "plastic", (.62, .45, .20)), glow="materials/sbox/fx/light_100.vmat", amber=P + "kit_street_lens_amber.vmat", amber_off=P + "kit_street_lens_amber_off.vmat")


def lift_cab(k):
    """Passenger cab, 1.96 wide, 1.80 deep, 2.35 high inside, open towards -y between the front returns. Floor top z 0."""
    W, T, F, G = "wall", "trim", "floor", "glow"; y0, y1, h = .17, 1.97, 2.35; my = (y0 + y1) / 2; d = y1 - y0
    k.box((1.96, d + .06, .09), (0, my - .03, -.045), (0, 0, 0), F, .004); k.box((1.12, .035, .012), (0, y0 - .045, -.005), (0, 0, 0), T, 0)
    k.box((1.96, d, .06), (0, my, h + .06), (0, 0, 0), W, .004); k.box((.05, d, h + .09), (-.955, my, h / 2 + .02), (0, 0, 0), W, .004); k.box((.05, d, h + .09), (.955, my, h / 2 + .02), (0, 0, 0), W, .004); k.box((1.86, .05, h + .09), (0, y1 - .025, h / 2 + .02), (0, 0, 0), W, .004)
    for s in (-1, 1): k.box((.38, .05, h + .09), (s * .74, y0 + .025, h / 2 + .02), (0, 0, 0), T, .004)
    for s in (-1, 1): k.box((.38, .056, h + .08), (s * .74, .1485, h / 2 + .04), (0, 0, 0), T, .002)   # lips that reach out to 2.5 mm behind the leaves: without them one saw past the doors into the lobby (30 Dec 2026)
    k.box((1.12, .056, .24), (0, .1485, 2.27), (0, 0, 0), T, .002)
    k.box((1.10, .05, .24), (0, y0 + .025, 2.27), (0, 0, 0), T, .004); k.box((1.50, 1.26, .02), (0, my, h + .022), (0, 0, 0), G, 0)
    for s in (-1, 1): k.box((.05, 1.30, .03), (s * .775, my, h + .015), (0, 0, 0), T, .004); k.box((1.60, .05, .03), (0, my + s * .655, h + .015), (0, 0, 0), T, .004)
    for s in (-1, 1):
        k.box((.012, d - .10, .11), (s * .925, my, .06), (0, 0, 0), T, .002); k.tube([(s * .87, y0 + .30, .95), (s * .87, y1 - .14, .95)], .018, T)
        for y in (y0 + .42, my, y1 - .26): k.tube([(s * .93, y, .95), (s * .87, y, .95)], .010, T)
        if k.d < 2:
            for y in (y0 + .06 + (d - .11) / 3, y0 + .06 + (d - .11) * 2 / 3): k.box((.006, .012, h - .14), (s * .928, y, h / 2 + .06), (0, 0, 0), T, 0)
    k.box((1.84, .012, .11), (0, y1 - .056, .06), (0, 0, 0), T, .002); k.tube([(-.74, y1 - .11, .95), (.74, y1 - .11, .95)], .018, T)
    for x in (-.62, 0, .62): k.tube([(x, y1 - .05, .95), (x, y1 - .11, .95)], .010, T)
    if k.d < 2:
        for x in (-.31, .31): k.box((.012, .006, h - .14), (x, y1 - .053, h / 2 + .06), (0, 0, 0), T, 0)
    k.solid((1.96, d + .07, .09), (0, my - .035, -.045)); k.solid((1.96, d, .06), (0, my, h + .06)); k.solid((1.96, .05, h), (0, y1 - .025, h / 2)); k.solid((1.10, .05, .20), (0, y0 + .025, 2.27))
    for s in (-1, 1): k.solid((.05, d, h), (s * .955, my, h / 2)); k.solid((.41, .05, h), (s * .755, y0 + .025, h / 2))


def lift_leaf(k):
    """One leaf of a centre-opening pair, 0.565 x 0.035 x 2.165, origin at the middle of its foot; 15 mm larger than the opening on three sides. Closed at x -0.2825 and 0.2825, open 0.54 further out."""
    k.box((.566, .032, 2.164), (0, 0, 1.083), (0, 0, 0), "leaf", .003)
    if k.d < 2:
        for s in (-1, 1): k.box((.018, .036, 2.10), (s * .254, 0, 1.0775), (0, 0, 0), "edge", .002)
        k.box((.505, .036, .10), (0, 0, .075), (0, 0, 0), "edge", .002)
    k.solid((.568, .035, 2.16), (0, 0, 1.08))


def lift_frame_shaft(k):
    """lift_frame with a sheet on the shaft side of the wall, right behind the leaves: nothing of the room shows past the doors, whatever the wall is like. For lifts that run."""
    lift_frame(k)
    for s in (-1, 1): k.box((.43, .010, 2.45), (s * .765, .005, 1.225), (0, 0, 0), "frame", 0)
    k.box((1.12, .010, .31), (0, .005, 2.295), (0, 0, 0), "frame", 0)


def lift_frame(k):
    """Landing frame for a wall 0.20 thick (scale y for others): jambs, head, sill. Opening 1.10 x 2.15."""
    F = "frame"
    for s in (-1, 1): k.box((.05, .235, 2.20), (s * .575, -.1125, 1.10), (0, 0, 0), F, .005); k.box((.14, .025, 2.31), (s * .62, -.2125, 1.155), (0, 0, 0), F, .005)
    k.box((1.20, .235, .05), (0, -.1125, 2.175), (0, 0, 0), F, .005); k.box((1.38, .028, .16), (0, -.2135, 2.23), (0, 0, 0), F, .005); k.box((1.10, .31, .09), (0, -.065, -.043), (0, 0, 0), "sill", .002)
    if k.d == 0:
        for y in (-.02, .055): k.box((1.10, .006, .004), (0, y, .003), (0, 0, 0), F, 0)
    k.solid((1.10, .31, .09), (0, -.065, -.045)); k.solid((1.20, .20, .06), (0, -.10, 2.18))
    for s in (-1, 1): k.solid((.05, .22, 2.18), (s * .575, -.11, 1.09))


def lift_button(k):
    """Round button, 0.044 across, stands out 0.012 towards -y from the plate at y 0. The lamp ring is lift_button_lamp."""
    k.lathe([(.022, 0), (.022, .008), (.019, .011), (0, .012)], (0, 0, 0), "cap", (18, 10, 6)[k.d], (90, 0, 0)); k.solid((.075, .05, .075), (0, -.005, 0))


def lift_button_lamp(k):
    """Glowing ring that slides out round a lift_button when it is lit: 0.060 across, rests inside the plate."""
    k.lathe([(.024, 0), (.030, 0), (.030, .006), (.024, .006)], (0, 0, 0), "lamp", (18, 10, 6)[k.d], (90, 0, 0))


def text(k, s, at, size, mat):
    """Raised letters, 1.5 mm, facing -y; size is the height of a capital."""
    if k.d == 2: return
    c = bpy.data.curves.new("t", "FONT"); c.body = s; c.size = size / .69; c.align_x = "CENTER"; c.align_y = "CENTER"; c.extrude = .00075; c.resolution_u = 2 if k.d == 0 else 1
    o = bpy.data.objects.new("t", c); bpy.context.collection.objects.link(o); bpy.context.view_layer.update(); me = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); bm = bmesh.new(); bm.from_mesh(me); bpy.data.objects.remove(o)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); k._add(bm, mat, at, (90, 0, 0))


def lift_call(k):
    """Call plate on the lobby wall, 0.12 x 0.24, back on y 0, faces -y; button seat in the middle (y -0.012)."""
    k.box((.12, .012, .24), (0, -.006, 0), (0, 0, 0), "plate", .004)
    if k.d == 0:
        for z in (-.105, .105): k.lathe([(.006, 0), (.005, .003)], (0, -.012, z), "plate", 8, (90, 0, 0))
    text(k, "LIFT", (0, -.0125, .068), .020, "ink")


def seats(labels):
    """Places of the buttons on a panel: (label, x, z) with z 0 at the lowest row. Same rule in lifts.cs (Seat)."""
    cols = 2 if len(labels) > 7 else 1; return [(l, (i % cols - (cols - 1) / 2) * .145, i // cols * .092) for i, l in enumerate(labels)]


def lift_cop(labels):
    """Operating panel in the cab: back on y 0, faces -y, lowest button at z 0; one label left of each button."""
    def f(k):
        q = seats(labels); top = max(z for _, _, z in q); w = .30 if len(labels) > 7 else .20
        k.box((w, .012, top + .22), (0, -.006, top / 2), (0, 0, 0), "plate", .004)
        for l, x, z in q: text(k, l, (x - .050, -.0125, z), .024 if len(l) < 2 else .020, "ink")
    return f


def lift_display(label):
    """Floor display over a landing door: 0.34 x 0.17, back on y 0, middle at z 0, faces -y. Version dark is a lift out of service."""
    def f(k):
        k.box((.34, .030, .17), (0, -.015, 0), (0, 0, 0), "frame", .005); k.box((.29, .004, .12), (0, -.031, 0), (0, 0, 0), "screen", 0)
        text(k, label, (0, -.0335, 0), .075, "ink")
        for s in (-1, 1):
            if k.d < 2: k.prism([(-.016, -.012), (.016, -.012), (0, .014)], .0015, (s * .112, -.0338, 0), (0, 0 if s < 0 else 180, 0), "ink", 0)
    return f


def lift_sign_out(k):
    """OUT OF SERVICE plate on two short chains from the head of a lift_frame: origin at floor level, the plate hangs at z 1.62 .. 1.74, y -0.012 .. 0."""
    k.box((.44, .010, .12), (0, -.006, 1.68), (0, 0, 0), "plate", .003); text(k, "OUT OF SERVICE", (0, -.0118, 1.68), .034, "ink")
    for s in (-1, 1):
        k.tube([(s * .19, -.006, 1.735), (s * .19, -.006, 2.20)], .0025, "chain", sides=(6, 5, 4)[k.d]); k.box((.022, .014, .022), (s * .19, -.004, 2.20), (0, 0, 0), "chain", .002)

def lift_goods_cab(k):
    """Goods platform 3.30 wide, 3.05 deep, 2.55 high: steel frame, barred sides, plank floor, open towards -y. Floor top z 0."""
    F, W, G = "frame", "floor", "glow"; w, y0, y1, h = 3.30, .20, 3.25, 2.55; my = (y0 + y1) / 2; d = y1 - y0
    k.box((w, d, .05), (0, my, -.095), (0, 0, 0), F, .004); n = (12, 6, 3)[k.d]
    for i in range(n): k.box((w - .04, (d + .08) / n - .008, .07), (0, y0 - .08 + (i + .5) * (d + .08) / n, -.036), (0, 0, 0), W, .004)
    for s in (-1, 1):
        for y in (y0 + .04, y1 - .04): k.box((.08, .08, h), (s * (w / 2 - .04), y, h / 2), (0, 0, 0), F, .004)
        for z in (.10, 1.10, h - .04): k.box((.05, d - .16, .07), (s * (w / 2 - .04), my, z), (0, 0, 0), F, .003)
        m = (18, 9, 4)[k.d]
        for i in range(1, m): k.box((.010, .022, h - .15), (s * (w / 2 - .04), y0 + .08 + (d - .16) * i / m, h / 2 + .02), (0, 0, 0), F, 0)
    for z in (.10, 1.10, h - .04): k.box((w - .16, .05, .07), (0, y1 - .04, z), (0, 0, 0), F, .003)
    m = (20, 10, 5)[k.d]
    for i in range(1, m): k.box((.022, .010, h - .15), (-w / 2 + .08 + (w - .16) * i / m, y1 - .04, h / 2 + .02), (0, 0, 0), F, 0)
    k.box((w, .08, .10), (0, y0 + .04, h), (0, 0, 0), F, .004); k.box((w, .08, .10), (0, y1 - .04, h), (0, 0, 0), F, .004); k.box((.12, d, .16), (0, my, h + .10), (0, 0, 0), F, .004); k.box((w - .08, d - .10, .012), (0, my, h + .03), (0, 0, 0), F, 0); k.box((.90, .14, .05), (0, my, h - .02), (0, 0, 0), G, .004)
    k.solid((w, d + .08, .12), (0, my - .04, -.06)); k.solid((w, d, .08), (0, my, h + .05)); k.solid((w, .06, h), (0, y1 - .04, h / 2))
    for s in (-1, 1): k.solid((.06, d, h), (s * (w / 2 - .04), my, h / 2))


def lift_goods_gate(k):
    """Half of a rising lattice gate, 3.04 x 1.27, origin at the middle of its foot. Two of them close an opening of 3.0 x 2.5."""
    F = "gate"; w, h = 3.04, 1.27
    for z in (.03, h / 2, h - .03): k.box((w, .030, .06), (0, 0, z), (0, 0, 0), F, .003)
    for s in (-1, 1): k.box((.06, .030, h), (s * (w / 2 - .03), 0, h / 2), (0, 0, 0), F, .003)
    m = (20, 10, 6)[k.d]
    for i in range(1, m): k.box((.022, .014, h - .06), (-w / 2 + w * i / m, 0, h / 2), (0, 0, 0), F, 0)
    k.solid((w, .035, h), (0, 0, h / 2))


SW = (0, 60, 180); near = (0, 14, 40)
CAB = {"steel": {"wall": "plastic_white", "trim": "bare_steel", "floor": "plastic_grey", "glow": "glow"}, "office": {"wall": "plastic_grey", "trim": "bare_steel", "floor": "plastic_black", "glow": "glow"},
       "hotel": {"wall": "wood_dark", "trim": "bare_brass", "floor": "canvas_red", "glow": "glow"}, "flat": {"wall": "wood_teak", "trim": "bare_steel", "floor": "plastic_grey", "glow": "glow"}}
make("lift_cab", lift_cab, CAB, SW, "metal")
make("lift_leaf", lift_leaf, {"steel": {"leaf": "plastic_grey", "edge": "bare_steel"}, "bright": {"leaf": "bare_steel", "edge": "plastic_grey"}, "hotel": {"leaf": "bare_brass", "edge": "plastic_black"}, "bronze": {"leaf": "plastic_black", "edge": "bare_brass"}}, SW, "metal")
FR = {"steel": {"frame": "bare_steel", "sill": "plastic_grey"}, "dark": {"frame": "plastic_black", "sill": "bare_steel"}, "hotel": {"frame": "bare_brass", "sill": "plastic_black"}}
make("lift_frame", lift_frame, FR, SW, "metal"); make("lift_frame_shaft", lift_frame_shaft, FR, SW, "metal")
make("lift_button", lift_button, {"steel": {"cap": "bare_steel"}, "hotel": {"cap": "bare_brass"}}, near, "metal")
make("lift_button_lamp", lift_button_lamp, {"amber": {"lamp": "amber"}}, near, "metal")
PL = {"steel": {"plate": "bare_steel", "ink": "plastic_black"}, "hotel": {"plate": "bare_brass", "ink": "plastic_black"}, "dark": {"plate": "plastic_grey", "ink": "plastic_white"}}
make("lift_call", lift_call, PL, near, "metal")
PANELS = {"hospital": "G 1 2", "hotel": "L 3 R", "marlowe": "1 2 3 4 5 6 7 8 9 10", "bank": "G M 3 4 5 6 7 8 9 10 11 12 13 14", "kessler": "1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19", "market": "1 2 3 4 5 6 7", "goods_three": "1 2 3", "goods_four": "1 2 3 4", "goods_five": "1 2 3 4 5"}
for n, l in PANELS.items(): make(f"lift_cop_{n}", lift_cop(l.split()), PL, near, "metal")
make("lift_goods_cab", lift_goods_cab, {"green": {"frame": "metal_green", "floor": "wood_dark", "glow": "glow"}, "grey": {"frame": "metal_grey", "floor": "wood_grey", "glow": "glow"}}, SW, "metal")
make("lift_goods_gate", lift_goods_gate, {"black": {"gate": "metal_black"}, "butter": {"gate": "metal_butter"}}, SW, "metal")
LABELS = ["G", "L", "M", "R"] + [str(i) for i in range(1, 20)]
for l in LABELS: make(f"lift_display_{l.lower()}", lift_display(l), {v: {"frame": f, "screen": "plastic_black" if f != "plastic_black" else "metal_black", "ink": i} for v, f, i in (("steel", "bare_steel", "amber"), ("steel_off", "bare_steel", "amber_off"), ("hotel", "bare_brass", "amber"), ("hotel_off", "bare_brass", "amber_off"), ("dark", "plastic_grey", "amber"), ("dark_off", "plastic_grey", "amber_off"))}, near, "metal")
make("lift_sign_out", lift_sign_out, {"white": {"plate": "plastic_white", "ink": "plastic_red", "chain": "bare_steel"}}, near, "metal")