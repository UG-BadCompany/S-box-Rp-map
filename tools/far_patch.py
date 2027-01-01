"""Gives models a last detail level that the renderer really has, so that they stop being drawn far away.
Why: the renderer clamps the level to the highest one that holds a mesh (gpu_driven_cull.slangh, MeshLod: min( nLod, nLods - 1 )). The empty last level of kit_far.py
holds none, so it is never reached. Here the last level holds one triangle of 5 mm in a mesh group that is not shown by default: the level exists and draws nothing (seen in the engine, far_see.cs).
A renderer that was saved before keeps "all groups"; far_scene.cs sets it back, otherwise it draws that one triangle.
    python far_patch.py kit [write]        kit models: shorter distances for those that stand only indoors (.build/opt/indoor_models.json)
    python far_patch.py pieces [write]     baked structure: gone from the distance in .build/opt/far/pieces.json, where the shell has taken over
    python far_patch.py merge [write]      baked structure: one mesh instead of several with the same material (before "pieces"; undo = bake again)
    python far_patch.py whole [write]      crops, long decks and large signs: kept whole at any distance (after "pieces")
    python far_patch.py tests              three small test models for the lead in .build/opt/test_models
Without "write" the results go to .build/opt/patched, nothing in Assets changes. "write" is for the lead: back up first, nobody else working, all these models compile again.
Undo: python far_patch.py kit|pieces undo      (kit: the copies kept in .build/opt/originals; pieces: takes the level out again)"""
import json, math, re, sys, time
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path
R = Path(__file__).resolve().parents[1]; O = R / ".build" / "opt"; A = R / "ironvale_county" / "Assets"; KIT = A / "models" / "ironvale_kit"; NUM = r"-?[\d.]+(?:[eE][-+]?\d+)?"
GONE = re.compile(r'\{ _class = "RenderPrimitiveMesh" name = "gone".*?\n\}, ', re.S); EMPTY = re.compile(r'\{ _class = "LODGroup" switch_threshold = [\d.]+ meshes = \[ (?:"gone", )?\] \}, ')


SW = 1.72   # switch value per metre at 1920 px and 80 degrees. kit_far.py counts with 3.4, so its models reach twice as far as it says (seen in the engine, far_see.cs)


def lifts():
    """Kit models of the elevators: never changed (the lead's order)."""
    p = O / "far_objects.json"; return {Path(o["model"]).stem for o in json.loads(p.read_text()) if o["root"] == "Elevators"} if p.exists() else set()


def middle(t):
    a = t.index("position_3d"); b = t.index("face_vertices_stream_data", a); v = [tuple(map(float, m)) for m in re.findall(rf"\[ ({NUM}), ({NUM}), ({NUM}) \]", t[a:b])]
    return [(min(q[i] for q in v) + max(q[i] for q in v)) / 2 for i in range(3)], max(max(q[i] for q in v) - min(q[i] for q in v) for i in range(3)) / 39.37


def gone(t):
    (x, y, z), _ = middle(t); m = re.search(r"face_groups =\s*\[\s*(\"[^\"]+\")", t).group(1)
    return f'''{{ _class = "RenderPrimitiveMesh" name = "gone" physics_hint = "None" mesh = {{
vertices_stream_data = {{ num_values = 3 streams = [ {{ name = "position" type = "position_3d" values = [ [ {x - .1:.4f}, {y:.4f}, {z:.4f} ], [ {x + .1:.4f}, {y:.4f}, {z:.4f} ], [ {x:.4f}, {y:.4f}, {z + .2:.4f} ] ] }}, ] }}
face_vertices_stream_data = {{ num_values = 3 streams = [ {{ name = "normal" type = "normal_3d" values = [ [ 0.0, -1.0, 0.0 ], [ 0.0, -1.0, 0.0 ], [ 0.0, -1.0, 0.0 ] ] }}, {{ name = "texcoord" type = "texcoord_2d" values = [ [ 0.0, 0.0 ], [ 1.0, 0.0 ], [ 0.5, 1.0 ] ] }}, ] }}
face_groups = [ {m} ]
faces = [ {{ group_index = 0 vertices = [ 0, 1, 2 ] }} ] }}
}}, '''


BODY = '{ _class = "BodyGroupList" children = [ { _class = "BodyGroup" name = "far" children = [ { _class = "BodyGroupChoice" name = "nothing" meshes = [ ] }, { _class = "BodyGroupChoice" name = "dot" meshes = [ "gone", ] }, ] }, ] },\n'


def kit(t, threshold, hidden=True):
    """A model of kit_core.make(): its last level gets the dot in a group that is never shown, so it draws nothing; threshold 0 = never gone.
    A model that goes early changes its two middle levels earlier too, otherwise the last one could not come in time."""
    t = GONE.sub("", t).replace(BODY, ""); i = t.rindex('_class = "LODGroupList"'); t = t[:i] + EMPTY.sub("", t[i:])
    if not threshold: return t
    s = [float(x) for x in re.findall(r"switch_threshold = ([\d.]+)", t[i:])]; last = max(s)
    if last * 1.1 > threshold and len(s) == 3:
        new = iter((0, min(s[1], threshold * .6), min(s[2], threshold * .8))); t = t[:i] + re.sub(r"switch_threshold = [\d.]+", lambda m: f"switch_threshold = {next(new):.1f}", t[i:]); last = threshold * .8
    i = t.rindex('_class = "LODGroupList"'); j = t.rindex("] }, ") + 5; t = t[:j] + f'{{ _class = "LODGroup" switch_threshold = {max(threshold, last * 1.05):.1f} meshes = [ "gone", ] }}, ' + t[j:]
    k = t.index('_class = "RenderMeshList" children = [ ') + len('_class = "RenderMeshList" children = [ '); return t[:k] + gone(t) + t[k:] if not hidden else (t[:k] + gone(t) + t[k:]).replace('{ _class = "LODGroupList"', BODY + '{ _class = "LODGroupList"')


def first_text(p):
    """The model text without our last level, so that a second run measures the same size as the first."""
    t = p.read_text("utf-8"); first = O / "originals" / p.relative_to(A)
    return first.read_text("utf-8") if '"gone"' in t and first.exists() else t


# what closes an opening: when it goes, one looks through the hole. On the Low preset distances halve, and a small window shortens them again, so 75 m became 25 m (the doors of the casino, 30 Dec).
CLOSES = re.compile(r"door|leaf|window|shutter|curtain|drape|blind|gate|entrance|partition|cubicle|screen_|hatch|vault|bar_back|bar_counter|counter_")


def reach(name, size):
    """Switch value from which a kit model is gone: kit_far.far(), but nearer for models that stand only in closed rooms (opt_indoor.py: 80 % of the uses or more)."""
    from kit_far import far
    f = round(far(size, name) / 3.4 * SW); p = O / "indoor_models.json"; share = json.loads(p.read_text()) if p.exists() else {}
    if CLOSES.search(name): return max(f, round(190 * SW)) if f else 0
    return min(f or 9e9, round((50 if size <= .35 else 80 if size <= 1.3 else 110) * SW)) if share.get(name, 0) >= .8 else f


def unpiece(t):
    if '"gone"' not in t: return t
    t = t.replace(BODY, ""); t = GONE.sub("\0", t).replace(" \0", "").replace("\0", ""); t = re.sub(r'\n\t*name = "m\d+"', "", t); return re.sub(r'\{ _class = "LODGroupList" children = \[.*?\] \},\r?\n', "", t, flags=re.S)


def piece(t, threshold):
    """A model of EditorUtility.CreateModelFromMeshComponents: names for its meshes, two levels."""
    t = unpiece(t); t = re.sub(r'(_class = "RenderPrimitiveMesh") name = "letters"', r"\1", t); n = 0

    def name(m):
        nonlocal n; n += 1; return m.group(0) + f'\n\t\t\t\t\t\tname = "m{n - 1}"'
    dot = gone(t); t = re.sub(r'_class = "RenderPrimitiveMesh"', name, t); k = re.search(r'_class = "RenderMeshList"\s*children =\s*\[', t).end(); t = t[:k] + " " + dot + t[k:]; i = t.index("model_archetype"); j = t.rindex("]", 0, i)
    return t[:j] + BODY + '{ _class = "LODGroupList" children = [ { _class = "LODGroup" switch_threshold = 0.0 meshes = [ ' + "".join(f'"m{q}", ' for q in range(n)) + f'] }}, {{ _class = "LODGroup" switch_threshold = {threshold:.1f} meshes = [ "gone", ] }}, ] }},\n' + t[j:]


VEC = re.compile(r"\[ [^\[\]]+ \]")


def merge(t, most=9000):
    """Baked models hold one mesh for every editor mesh that went in, and each costs a draw even when the material is the same. Joins them into one mesh.
    Leaves the model alone when a mesh shares places between corners (smooth shading) or the whole would pass "most" faces."""
    a = [m.start() for m in re.finditer(r"\{\s*_class = \"RenderPrimitiveMesh\"", t)]
    if len(a) < 2 or '"gone"' in t: return t
    e = re.search(r"\]\s*\},\s*\]\s*model_archetype", t).start(); P, N, X, G, F = [], [], [], [], []
    for i, s in enumerate(a):
        q = t[s:a[i + 1] if i + 1 < len(a) else e]; k = [q.index(w) for w in ('"position_3d"', '"normal_3d"', '"texcoord_2d"', "face_groups", "faces =")] + [len(q)]; p, n, x = (VEC.findall(q[k[j]:k[j + 1]]) for j in range(3))
        if not len(p) == len(n) == len(x): return t
        g = re.findall(r"\"([^\"]+)\"", q[k[3]:k[4]]); faces = re.findall(r"group_index = (\d+),?\s*vertices =\s*\[([\d,\s]+)\]", q[k[4]:]); base = len(P); slot = [G.index(m) if m in G else (G.append(m) or len(G) - 1) for m in g]
        P += p; N += n; X += x; F += [f"{{ group_index = {slot[int(j)]} vertices = [ {', '.join(str(int(v) + base) for v in vs.split(',') if v.strip())} ] }}" for j, vs in faces]
        if len(faces) != q.count("group_index"): raise ValueError("a face could not be read")   # lists of five corners and more go over several lines: they were skipped, and roofs were missing in the game (30 Dec)
    if len(F) > most: return t
    j = lambda v: ", ".join(v); body = f'''{{ _class = "RenderPrimitiveMesh" physics_hint = "Mesh" mesh = {{
vertices_stream_data = {{ num_values = {len(P)} streams = [ {{ name = "position" type = "position_3d" values = [ {j(P)} ] }}, ] }}
face_vertices_stream_data = {{ num_values = {len(P)} streams = [ {{ name = "normal" type = "normal_3d" values = [ {j(N)} ] }}, {{ name = "texcoord" type = "texcoord_2d" values = [ {j(X)} ] }}, ] }}
face_groups = [ {j(chr(34) + g + chr(34) for g in G)}, ]
faces = [ {j(F)} ] }} }},
'''
    return t[:a[0]] + body + t[e:]


def whole():
    """Models that are neither in a shell nor hidden far away, but fall apart there: the engine thins out every model without levels of its own, and thin planks and letters
    vanish first (the deck of the pier, the K of KESSLER, seen on 30 Dec). Two levels, the second out of reach, keep them whole: crops, long decks, signs from 4 m on outdoors
    (one model may hold the signs of all sides of a tower: its middle lies indoors, so from 12 m on the place does not matter)."""
    obj = json.loads((O / "far_objects.json").read_text()); geo = json.loads((O / "geo.json").read_text()); P = json.loads((O / "far" / "pieces.json").read_text()); S = json.loads((O / "open.json").read_text()); out = set()
    deck = re.compile("pier|jetty|dock|float|marina|boardwalk|promenade|ocean front|beach access|bridge|walkway|pontoon", re.I)
    for o in obj:
        if o["root"] in ("Underground Network", "Tunnels", "Caves", "Copperhead Mine", "Elevators"): continue
        m = o["model"]
        if m in geo and m not in P and (deck.search(o["path"]) or any("tallgrass" in q for q, _, _ in geo[m])) or o["kind"] == "sign letters" and (S[o["id"]] > .12 and o["ball"][3] >= 2 * 39.37 or o["ball"][3] >= 6 * 39.37): out.add(m)
    return sorted(out)


def one(job):
    what, p, thr, write, undo = job; p = Path(p); old = p.read_bytes().decode("utf-8")
    if what == "kit":
        first = O / "originals" / p.relative_to(A)   # the model as it was before the first patch
        if undo: new = first.read_bytes().decode("utf-8") if first.exists() and '"gone"' in old else old
        else:
            new = kit(first.read_bytes().decode("utf-8") if '"gone"' in old and first.exists() else old, thr)   # from the first text: a patched one has lost its middle distances
            if write and '"gone"' not in old: first.parent.mkdir(parents=True, exist_ok=True); first.write_bytes(old.encode("utf-8"))
    elif what == "merge": new = merge(old)
    else: new = unpiece(old) if undo else piece(old, thr)
    out = p if write else O / "patched" / p.relative_to(A)
    if not write: out.parent.mkdir(parents=True, exist_ok=True)
    if new != old or not write: out.write_bytes(new.encode("utf-8"))
    return new != old


if __name__ == "__main__":
    what = sys.argv[1]; write, undo = "write" in sys.argv or "undo" in sys.argv, "undo" in sys.argv; t0 = time.time()
    if what == "tests":
        d = O / "test_models"; d.mkdir(exist_ok=True); s = (KIT / "chair_office_task.vmdl").read_text("utf-8"); (d / "opt_test_dot.vmdl").write_text(kit(s, 204, False), "utf-8"); (d / "opt_test_hidden.vmdl").write_text(kit(s, 204, True), "utf-8")
        c = max((O / "far").glob("cell_*.vmdl"), key=lambda p: -p.stat().st_size); (d / "opt_test_shell.vmdl").write_text(c.read_text("utf-8"), "utf-8"); print("written", d, "shell from", c.name)
    else:
        if what == "kit":
            LIFT = lifts(); print("elevator models left alone:", len(LIFT)); twins = [p for p in sorted((A / "models" / "ironvale_living").glob("*.vmdl")) if '"LODGroupList"' in p.read_text("utf-8")]; jobs = [(what, p, reach(next((n for n in (p.stem, p.stem.removesuffix("_off"), p.stem.removesuffix("_unlit")) if (KIT / f"{n}.vmdl").exists()), p.stem), middle(first_text(p))[1]), write, undo) for p in sorted(KIT.glob("*.vmdl")) + twins if p.stem not in LIFT and not p.stem.startswith("lift_")]   # the unlit twins of living_lamps.py too
        elif what == "whole": jobs = [(what, A / m, 200000, write, False) for m in whole()]
        elif what == "merge": lifts_ = lifts(); jobs = [(what, A / m, 0, write, False) for m in json.loads((O / "geo.json").read_text()) if Path(m).stem not in lifts_]
        else: jobs = [(what, A / m, s, write, undo) for m, s in json.loads((O / "far" / "pieces.json").read_text()).items()]
        with ProcessPoolExecutor(4) as pool: r = list(pool.map(one, jobs, chunksize=16))
        print(what, "models", len(jobs), "changed", sum(r), "seconds", round(time.time() - t0)) if what != "kit" else print("kit models", len(jobs), "changed", sum(r), {m: sum(1 for j in jobs if round(j[2] / SW) == m) for m in sorted({round(j[2] / SW) for j in jobs})}, "(metres: models; 0 = never)", "seconds", round(time.time() - t0))
