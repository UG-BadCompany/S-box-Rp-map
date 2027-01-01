"""Street and plaza trees with a clear trunk. Own shapes, wearing the bark and leaf materials of the engine's oak_tree_3, so they match the other trees and need no new textures.
    python kit_tree.py [model ...]          writes .build/kit_tree/*.vmdl and prints sizes, triangles and the lowest twig
    python kit_tree_install.py trees [model ...]  tests them outside the editor, then copies the sound ones into Assets/models/ironvale_kit (KitPut finds them there)
Street trees (oak_tree_street_*): nothing below 2.9 m, and from 0.8 m off the trunk on nothing below 4.35 m, whichever way the tree is turned: so they may stand 1 m from a kerb.
Do not place them smaller than 0.94. Plaza trees (oak_tree_plaza_*): nothing below 2.7 m; not beside a lane; smallest scale 0.92.
Four detail levels like the engine's trees; the last one stays for good (kit_far.far gives 0 for everything over 6 m, so far_patch.py leaves these models alone).
The trunk carries its own collision. Metres in, inches out, foot on z 0 with a little below it."""
import json, math, random, sys
from make_palm import U, Mesh, add, sub, mul, dot, cross, unit, clamp, smooth
from sb import ROOT

OUT = ROOT / ".build" / "kit_tree"; OUT.mkdir(parents=True, exist_ok=True); GOLD = math.pi * (3 - math.sqrt(5)); MOST = 1500   # triangles in one primitive: larger ones can kill the model compiler
BARK, LEAF = "models/props/nature/weeds/long_oak_bark.vmat", "models/props/nature/weeds/oak_branches_3.vmat"
# the three sprays on the leaf picture: box (u0, v0, u1, v1), foot of the stalk (u, v), direction the stalk grows in, length of the spray in the picture
SPRAY = (((.003, .418, .492, .978), (.226, .976), (0, -1), .56), ((.462, .436, .984, .976), (.816, .974), (-.16, -.987), .54), ((.046, .012, .998, .414), (.050, .082), (.985, .17), .95))
SWITCH = (0, 60, 190, 520)   # metres x 1.72

TREES = {
    # H height, fork first branch, base lowest leaves, R crown radius, wide where the crown is widest (over 1 = higher), lean of the branches in degrees (low, high), limbs, fork: the trunk splits into leaders
    "oak_tree_street_oval": dict(H=10.4, fork=3.3, R=2.75, wide=.95, lean=(38, 66), limbs=14, seed=3),
    "oak_tree_street_round": dict(H=9.4, fork=3.15, R=2.85, wide=.90, lean=(30, 58), limbs=14, seed=11),
    "oak_tree_street_vase": dict(H=9.9, fork=3.0, R=2.9, wide=1.45, lean=(56, 70), limbs=12, seed=23, split=4),
    "oak_tree_street_slim": dict(H=10.8, fork=3.2, R=2.15, wide=.90, lean=(48, 72), limbs=15, seed=31),
    "oak_tree_plaza_round": dict(H=7.6, fork=2.25, R=2.75, wide=.85, lean=(24, 56), limbs=13, seed=41, plaza=True),
    "oak_tree_plaza_spread": dict(H=7.2, fork=2.2, R=3.15, wide=1.15, lean=(34, 52), limbs=12, seed=53, plaza=True, split=3),
    "oak_tree_plaza_young": dict(H=6.1, fork=2.2, R=1.75, wide=.85, lean=(36, 64), limbs=11, seed=61, plaza=True, thin=.62),
}


def clear(q, plaza):
    """Lowest height allowed at this place."""
    r = math.hypot(q[0], q[1]); return 2.72 if plaza else 2.95 if r < .8 else 4.38


def tube(m, line, rad, sides, turns):
    """Bark round a bent line; the frame is carried along, so nothing twists. turns: whole repeats of the picture round the stem."""
    ref = None; rows = []; at = 0
    for i, p in enumerate(line):
        d = unit(sub(line[min(i + 1, len(line) - 1)], line[max(i - 1, 0)])); ref = ref or (1, 0, 0) if abs(d[0]) < .8 or ref else (0, 1, 0); s = unit(sub(ref, mul(d, dot(ref, d)))); ref = s; w = cross(d, s); at += math.dist(p, line[i - 1]) if i else 0
        rows.append([(add(p, mul(n, rad[i])), n, (k / sides * turns, -at / 1.3)) for k in range(sides + 1) for n in [add(mul(s, math.cos(math.tau * (k % sides) / sides)), mul(w, math.sin(math.tau * (k % sides) / sides)))]])
    for lo, hi in zip(rows, rows[1:]):
        for k in range(sides): q = (lo[k], lo[k + 1], hi[k + 1], hi[k]); m.face(BARK, [v[0] for v in q], [v[1] for v in q], [v[2] for v in q])


def curve(a, b, c, n):
    """Bent line a to c, pulled towards b."""
    return [tuple((1 - t) ** 2 * a[i] + 2 * t * (1 - t) * b[i] + t * t * c[i] for i in range(3)) for t in (k / n for k in range(n + 1))]


def on(line, t): f = clamp(t) * (len(line) - 1); i = min(int(f), len(line) - 2); return add(line[i], mul(sub(line[i + 1], line[i]), f - i)), unit(sub(line[i + 1], line[i]))


def corners(card, steps, grow=1.0):
    """Rows of a spray from its foot to its tip: [(left, right, uv left, uv right)]. The tip hangs a little."""
    foot, d, n, size, kind, sag = card; box, (fu, fv), (gu, gv), long = SPRAY[kind]; k = size / long; s = cross(d, n); out = []
    pts = [((u - fu) * gu + (v - fv) * gv, (u - fu) * -gv + (v - fv) * gu, u, v) for u in (box[0], box[2]) for v in (box[1], box[3])]; along = [p[0] for p in pts]; across = [p[1] for p in pts]; l0, l1, a0, a1 = min(along), max(along), min(across), max(across)
    if abs(gu) > abs(gv): l0, l1, a0, a1 = 0, max(p[0] for p in pts), -.17, .335
    mid = add(foot, mul(d, size * .5)) if grow != 1 else None
    for i in range(steps + 1):
        l = max(l0, -.02) + (l1 - max(l0, -.02)) * i / steps; row = []
        for a in (a0, a1):
            u, v = fu + l * gu - a * gv, fv + l * gv + a * gu; u, v = min(max(u, box[0]), box[2]), min(max(v, box[1]), box[3]); l2, a2 = (u - fu) * gu + (v - fv) * gv, (u - fu) * -gv + (v - fv) * gu
            p = add(add(foot, mul(d, l2 * k)), mul(s, a2 * k)); p = (p[0], p[1], p[2] - sag * size * max(0, l2 / long) ** 2); p = add(mid, mul(sub(p, mid), grow)) if mid else p; row.append((p, (u, v)))
        out.append((row[0][0], row[1][0], row[0][1], row[1][1]))
    return out


def plan(H, fork, R, wide, lean, limbs, seed, plaza=False, split=0, thin=1.0):
    """The tree itself: stems as (line, radii, rank) and sprays. All detail levels are drawn from it."""
    r = random.Random(seed); base = 2.72 if plaza else 4.38; stems, cards = [], []; low = base + .1
    def radius(z): t = clamp((z - low) / (H - low), .02, .985); return R * math.sin(math.pi * t ** wide) ** .62
    def inside(p, k=1.0):
        q = math.hypot(p[0], p[1]); m = radius(p[2]) * k; return p if q <= m else (p[0] * m / q, p[1] * m / q, p[2])
    sway = [(r.uniform(-.09, .09), r.uniform(-.09, .09)) for _ in range(4)]
    def axis(z): t = z / H; k = smooth(.6, fork, z); return (k * sum(a * math.sin((i + 1) * 2.1 * t) for i, (a, _) in enumerate(sway)), k * sum(b * math.sin((i + 1) * 2.1 * t) for i, (_, b) in enumerate(sway)), z)   # upright in its guard, bent higher up
    top = fork + .25 if split else H * .93; foot = .19 * thin ** .5; stem = .145 * thin ** .7
    def thick(z): return max(.012, stem * (1 - (max(z, 0) / H) ** 1.25 * .93) + (foot - stem) * math.exp(-max(z, 0) / .22))
    zs = [-.22, 0, .12, .35, .8] + [.8 + (top - .8) * i / 8 for i in range(1, 9)]; stems.append(([axis(z) for z in zs], [thick(z) for z in zs], 0)); leaders = [stems[0][0]]
    def spray(p, d, size, sag=.10):
        """Leaves at a twig end: turned up until nothing hangs under the clear height."""
        kind = r.choices((0, 1, 2), (4, 4, 1.6))[0]; size *= 1.36 if kind == 2 else 1.09; tilt = r.uniform(-1.25, 1.25)
        for lift in (0, .25, .5, .8, 1.2, 1.8):
            e = unit(add(d, (0, 0, lift))); s = cross(e, (0, 0, 1)); s = unit(s) if dot(s, s) > 1e-4 else (1, 0, 0); n = unit(add(mul(cross(s, e), math.cos(tilt)), mul(s, math.sin(tilt)))); c = (p, e, n, size, kind, sag)
            if all(q[2] >= clear(q, plaza) and math.hypot(q[0], q[1]) < R * 1.2 and q[2] < H * 1.06 for row in corners(c, 2) for q in row[:2]): cards.append(c); return
    if split:   # vase: the trunk opens into leaders that arch outwards
        leaders = []
        for i in range(split):
            a = i * math.tau / split + r.uniform(-.25, .25); o = axis(top - .03); z1 = H * r.uniform(.84, .95); q = R * r.uniform(.40, .58); end = (math.cos(a) * q, math.sin(a) * q, z1); l = curve(o, (o[0] + math.cos(a) * q * .55, o[1] + math.sin(a) * q * .55, o[2] + (z1 - o[2]) * .42), end, 7); n = len(l) - 1
            stems.append((l, [stem * .70 * (1 - .86 * k / n) for k in range(n + 1)], 0)); leaders.append(l)
    for i in range(limbs):
        t = (i + .5) / limbs; l = leaders[i % len(leaders)]; z0 = fork + (H * .86 - fork) * t ** 1.05; a = i * GOLD + r.uniform(-.3, .3)
        if split: p, _ = on(l, .16 + .74 * t); a = math.atan2(l[-1][1], l[-1][0]) + r.uniform(-1.45, 1.45)
        else: p = axis(z0)
        e = math.radians(lean[0] + (lean[1] - lean[0]) * t + r.uniform(-6, 6)); reach = R * r.uniform(.78, .98); h = (math.cos(a), math.sin(a), 0)
        for _ in range(12):   # as far out as the outline of the crown allows
            c = add(p, add(mul(h, reach * math.cos(e)), (0, 0, reach * math.sin(e) + .10 * reach)))
            if math.hypot(c[0], c[1]) <= radius(max(c[2], low + .15)) * .86 and c[2] < H * .97: break
            reach *= .9
        if c[2] < base + .35 and math.hypot(c[0], c[1]) > .5: c = (c[0], c[1], base + r.uniform(.35, .7))
        run = math.dist(p, c); bend = add(add(p, mul(sub(c, p), .5)), (-h[0] * run * .02, -h[1] * run * .02, -run * .10 if lean[0] < 45 else run * -.04)); bend = add(bend, (r.uniform(-.12, .12), r.uniform(-.12, .12), 0)); line = curve(p, bend, c, 4); w = clamp(.021 * run + .012, .02, .062) * thin ** .5; stems.append((line, [w * (1 - .78 * k / 4) for k in range(5)], 1))
        twigs = max(3, round(run * 2.1))
        for j in range(twigs):
            u = .30 + .70 * (j + .6) / twigs; q, d = on(line, u); side = (1 if j % 2 else -1) * r.uniform(.55, 1.15); s = unit(cross(d, (0, 0, 1))); g = unit(add(add(mul(d, .75), mul(s, side)), (0, 0, r.uniform(-.05, .75)))); long = r.uniform(.55, 1.15) * (1.15 - .35 * u) * (.75 if thin < 1 else 1); f = add(q, mul(g, long))
            f = inside(f, .97); f = (f[0], f[1], max(f[2], base + .1 if math.hypot(f[0], f[1]) > .75 or plaza else 3.05)); stems.append((curve(q, add(add(q, mul(sub(f, q), .5)), (0, 0, .06)), f, 2), [w * .34, w * .24, w * .10], 2)); g = unit(sub(f, q)) if math.dist(f, q) > .05 else g; out = unit((f[0], f[1], (f[2] - (low + H) / 2) * .8)); size = r.uniform(.95, 1.35) * (.80 if thin < 1 else 1)
            spray(f, unit(add(mul(g, .6), mul(out, .7))), size)
            spray(on([q, f], .55)[0], unit(add(add(mul(g, .4), mul(s, -side * .6)), (0, 0, .45))), size * .9)
            if j % 2 == 0: spray(on([q, f], .8)[0], unit(add(add(mul(out, .5), mul(s, side)), (0, 0, r.uniform(0, .8)))), size * .95)
        spray(c, on(line, 1)[1], r.uniform(1.1, 1.4) * (.8 if thin < 1 else 1)); spray(on(line, .86)[0], unit(add(on(line, 1)[1], (r.uniform(-.6, .6), r.uniform(-.6, .6), .3))), 1.1 * (.8 if thin < 1 else 1))
    for l in leaders:   # the head of the crown
        for i in range(9 if not split else 5): a = i * GOLD; p, d = on(l, .80 + .20 * (i + 1) / (9 if not split else 5)); spray(p, unit((math.cos(a) * .8, math.sin(a) * .8, r.uniform(.35, 1.2))), r.uniform(.9, 1.2) * (.8 if thin < 1 else 1), .04)
    return stems, cards, (0, 0, low + (H - low) * .42), stem


def levels(name):
    """The four detail levels as meshes, and the collision capsules."""
    t = TREES[name]; plaza = t.get("plaza", False); stems, cards, core, stem = plan(**t); order = list(range(len(cards))); random.Random(9).shuffle(order); out = []
    for lod, (sides, skip, every, grow, steps) in enumerate((((9, 5, 3), 1, 1, 1.0, 2), ((6, 4, 3), 1, 1, 1.0, 1), ((4, 3, 0), 2, 2, 1.36, 1), ((3, 0, 0), 4, 5, 2.1, 1))):
        m = Mesh(f"{name}_lod{lod}")
        for line, rad, rank in stems:
            if not sides[rank]: continue
            pick = [i for i in range(len(line)) if i % (skip if rank < 2 else 2 if lod else 1) == 0 or i == len(line) - 1]; tube(m, [line[i] for i in pick], [rad[i] for i in pick], sides[rank], 1 if rank else 2)
        for i in sorted(order[::every]):
            rows = corners(cards[i], steps, grow); low = max(clear(q, plaza) - q[2] for row in rows for q in row[:2]); n = cards[i][2]
            if low > 0: rows = [(add(a, (0, 0, low)), add(b, (0, 0, low)), c, d) for a, b, c, d in rows]   # a coarse level never hangs lower than the near one may
            soft = lambda p: unit(add(mul(unit(sub(p, core)), .62), mul(n if dot(n, sub(p, core)) > 0 else mul(n, -1), .38)))   # the crown is lit as one mass
            for a, b in zip(rows, rows[1:]):
                q, w = (a[0], a[1], b[1], b[0]), (a[2], a[3], b[3], b[2]); out_ = sub(q[2], core)
                if dot(cross(sub(q[1], q[0]), sub(q[2], q[0])), out_) < 0: q, w = q[::-1], w[::-1]   # the front looks out of the crown: the engine turns the light round on backs
                m.face(LEAF, q, [soft(p) for p in q], w)
        out.append(m)
    f = t["fork"]; return out, [((0, 0, .1), (0, 0, f), stem + .02)]


def write(name, lods, capsules):
    num = lambda v: "[ " + ", ".join(f"{c:.4f}" for c in v) + " ]"; meshes = []; groups = []
    for m, sw in zip(lods, SWITCH):
        names = []
        for g, mat in enumerate(m.mats):
            tris = [t for k, t in m.faces if k == g]
            for i in range(0, len(tris), MOST):
                c = [q for t in tris[i:i + MOST] for q in t]; n = f"{m.name}_{'leaf' if mat == LEAF else 'bark'}{i // MOST}"; names.append(n)
                meshes.append(f'''{{ _class = "RenderPrimitiveMesh" name = "{n}" physics_hint = "None" mesh = {{
vertices_stream_data = {{ num_values = {len(c)} streams = [ {{ name = "position" type = "position_3d" values = [ {", ".join(num(q[0]) for q in c)} ] }}, ] }}
face_vertices_stream_data = {{ num_values = {len(c)} streams = [ {{ name = "normal" type = "normal_3d" values = [ {", ".join(num(q[1]) for q in c)} ] }}, {{ name = "texcoord" type = "texcoord_2d" values = [ {", ".join(num(q[2]) for q in c)} ] }}, ] }}
face_groups = [ {json.dumps(mat)} ]
faces = [ {", ".join(f"{{ group_index = 0 vertices = [ {j}, {j + 1}, {j + 2} ] }}" for j in range(0, len(c), 3))} ] }} }}''')
        groups.append(f'{{ _class = "LODGroup" switch_threshold = {sw:.1f} meshes = [ {", ".join(json.dumps(n) for n in names)}, ] }}, ')
    shapes = "".join(f'{{ _class = "PhysicsShapeCapsule" parent_bone = "" surface_prop = "wood" collision_tags = "solid" radius = {r * U:.3f} point0 = {num(mul(a, U))} point1 = {num(mul(b, U))} }}, ' for a, b, r in capsules)
    text = f'''<!-- kv3 encoding:text:version{{e21c7f3c-8a33-41c5-9977-a76d3a32aa0d}} format:modeldoc30:version{{8c2d7a91-9c42-4bf0-883a-5a3b1762d4f1}} -->
{{ rootNode = {{ _class = "RootNode" children = [
{{ _class = "PhysicsShapeList" children = [ {shapes} ] }},
{{ _class = "RenderMeshList" children = [ {", ".join(meshes)}, ] }},
{{ _class = "LODGroupList" children = [ {"".join(groups)} ] }},
]
model_archetype = "" primary_associated_entity = "" anim_graph_name = "" base_model_name = "" }} }}
'''
    p = OUT / f"{name}.vmdl"
    if not p.exists() or p.read_text("utf-8") != text: p.write_text(text, "utf-8")


def report(name, lods):
    pts = lambda m, mat=None: [tuple(c / U for c in q[0]) for g, t in m.faces if mat is None or m.mats[g] == mat for q in t]; a = pts(lods[0]); lane = min((p[2] for m in lods for p in pts(m) if math.hypot(p[0], p[1]) > .8), default=0); twig = min(p[2] for m in lods for p in pts(m) if math.hypot(p[0], p[1]) > .30)
    return f"{name}: {max(p[2] for p in a):.1f} m tall, crown {max(math.hypot(p[0], p[1]) for p in a):.2f} m from the trunk, lowest point over 0.30 m off the trunk {twig:.2f}, over 0.80 m off {lane:.2f}; triangles {[len(m.faces) for m in lods]}, of them leaves {[sum(1 for g, _ in m.faces if m.mats[g] == LEAF) for m in lods]}"


if __name__ == "__main__":
    for n in sys.argv[1:] or TREES:
        lods, cap = levels(n); write(n, lods, cap); print(report(n, lods))
