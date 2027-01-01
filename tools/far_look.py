"""Pictures of a shell beside the real cell, from its switch distance, in Blender on the processor (Cycles, no graphics card, plain colours, not the game's look):
    python blender_run.py far_look.py -8_-6 [cell ...] [near]        -> .build/opt/far/look_<cell>.png: left the real structure, right the shell
near = from 60 m, to look for holes. Both sides have the same colours, so a difference is a missing or wrong surface."""
import json, math, re, sys
from pathlib import Path
import bpy
import numpy as np
from mathutils import Vector
O = Path(__file__).resolve().parents[1] / ".build" / "opt"; F = O / "far"; U = 39.37008; cells = json.loads((F / "cells.json").read_text()); geo = json.loads((O / "geo.json").read_text()); raw = np.fromfile(O / "geo.bin", np.float32).reshape(-1, 3, 3); obj = {o["id"]: o for o in json.loads((O / "far_objects.json").read_text())}; sw = json.loads((O / "swatch.json").read_text()); fields = {v: k for k, v in json.loads((F / "fields.json").read_text()).items()}
src = (Path(__file__).resolve().parent / "far_build.py").read_text("utf-8"); exec(src[src.index("skip = lambda"):src.index("cells, stay =")])   # turn(), colour(), skip() as in the builder


def mesh(name, T, cols, shift):
    me = bpy.data.meshes.new(name); n = len(T); me.from_pydata((T.reshape(-1, 3) / U).tolist(), [], [(3 * i, 3 * i + 1, 3 * i + 2) for i in range(n)]); names = sorted(set(cols))
    for c in names:
        m = bpy.data.materials.get(str(c))
        if not m: m = bpy.data.materials.new(str(c)); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = [(v / 255) ** 2.2 for v in c[:3]] + [1]; b.inputs["Roughness"].default_value = .3 if c[3] else .85; T_ = m.node_tree; gn, tr, mx, out = T_.nodes.new("ShaderNodeNewGeometry"), T_.nodes.new("ShaderNodeBsdfTransparent"), T_.nodes.new("ShaderNodeMixShader"), T_.nodes["Material Output"]; T_.links.new(gn.outputs["Backfacing"], mx.inputs[0]); T_.links.new(b.outputs[0], mx.inputs[1]); T_.links.new(tr.outputs[0], mx.inputs[2]); T_.links.new(mx.outputs[0], out.inputs[0])   # backs are not drawn, as in the game
        me.materials.append(m)
    me.polygons.foreach_set("material_index", [names.index(c) for c in cols]); ob = bpy.data.objects.new(name, me); ob.location = shift; bpy.context.scene.collection.objects.link(ob)


sc = bpy.context.scene; sc.render.engine = "CYCLES"; sc.cycles.device = "CPU"; sc.cycles.samples = 12; sc.cycles.transparent_max_bounces = 64; sc.cycles.use_denoising = False; sc.render.threads_mode = "FIXED"; sc.render.threads = 2; sc.render.resolution_x, sc.render.resolution_y = 1400, 560
for cell in [a for a in sys.argv[1:] if a in cells]:
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    r = cells[cell]; at = np.array(r["at"], np.float32); T, cols = [], []
    for i in r["ids"]:
        o = obj[i]
        for m, a, n in geo[o["model"]]:
            if not skip(m): T.append((raw[a:a + n] * np.array(o["scale"], np.float32)) @ turn(o["rot"]).T + np.array(o["pos"], np.float32) - at); cols += [colour(m, o["tint"])] * n
    t = (F / f"cell_{cell}.vmdl").read_text("utf-8"); S, sc_ = [], []
    for part in t.split('_class = "RenderPrimitiveMesh" name = "')[1:]:
        if not part.startswith("far1"): continue
        p = part[part.index("position_3d"):part.index("face_vertices_stream_data")]; v = np.array([[float(x) for x in q] for q in re.findall(r"\[ (\S+), (\S+), (\S+) \]", p)], np.float32).reshape(-1, 3, 3); u = re.findall(r"\[ ([\d.]+), ([\d.]+) \]", part[part.index("texcoord_2d"):part.index("face_groups")])[2::3]; S.append(v); sc_ += [tuple(int(x) for x in fields[int(float(a) * 32) + 32 * int((float(b) - .006) * 32)].split(",")) for a, b in u]
    gap = r["radius"] * 1.15; turnx = -1 if "back" in sys.argv else 1; mesh("real", np.concatenate(T), cols, (-gap * turnx, 0, 0)); mesh("shell", np.concatenate(S), sc_, (gap * turnx, 0, 0))   # real always left
    dist = 60 + r["radius"] if "near" in sys.argv else r["metres"]; cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); side = 1 if "back" in sys.argv else -1; cam.location = (0, side * dist * .64, dist * .77) if "air" in sys.argv else (0, side * dist * .93, dist * .36); cam.rotation_euler = (Vector((0, 0, 0)) - cam.location).to_track_quat("-Z", "Y").to_euler(); cam.data.angle = 2 * math.atan(gap * 1.9 / dist); cam.data.clip_end = 2000; sc.camera = cam
    sun = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); sun.data.energy = 3; sun.rotation_euler = (.7, .3, .4); sc.collection.objects.link(sun); w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (1, .2, 1, 1); w.node_tree.nodes["Background"].inputs[1].default_value = .6
    sc.render.filepath = str(F / f"look_{cell}{'_near' if 'near' in sys.argv else ''}{'_air' if 'air' in sys.argv else ''}{'_back' if 'back' in sys.argv else ''}.png"); bpy.ops.render.render(write_still=True); print(cell, "triangles", len(cols), "->", len(sc_), flush=True)
