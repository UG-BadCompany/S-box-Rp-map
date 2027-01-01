"""Pictures of the Meridian pieces without the editor: python blender_run.py kit_casino4_view.py model=x,y,z/tx,ty,tz ...   camera and target in metres -> .build/kit_casino/view_<model>.png (Cycles on the processor)"""
import sys
jobs = sys.argv[1:]; sys.argv = ["kit_casino4_view.py"]
from kit_casino4 import *

s = bpy.context.scene; s.render.engine = "CYCLES"; s.cycles.samples = 20; s.cycles.use_denoising = False; s.render.resolution_x, s.render.resolution_y = 960, 620; s.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("w"); s.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.30, .22, .15, 1); w.node_tree.nodes["Background"].inputs[1].default_value = .35
img = bpy.data.images.load(str(TEX / "kit_meridian_sheet.png")); img.reload(); mats = {}
for name, power in (("lit", 2 ** -.75), ("glow", 2 ** 1.5), ("gold", .1)):
    m = mats[name] = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; b = nt.nodes["Principled BSDF"]
    if name == "gold": b.inputs["Base Color"].default_value = (.78, .36, .055, 1); b.inputs["Metallic"].default_value = .8; b.inputs["Roughness"].default_value = .3; b.inputs["Emission Color"].default_value = (.6, .13, .003, 1); b.inputs["Emission Strength"].default_value = power
    else:
        t = nt.nodes.new("ShaderNodeTexImage"); t.image = img; nt.links.new(t.outputs[0], b.inputs["Base Color"]); q = nt.nodes.new("ShaderNodeVectorMath"); q.operation = "MULTIPLY"; nt.links.new(t.outputs[0], q.inputs[0]); nt.links.new(t.outputs[0], q.inputs[1]); nt.links.new(q.outputs[0], b.inputs["Emission Color"]); b.inputs["Emission Strength"].default_value = power; b.inputs["Roughness"].default_value = .4
    o_ = nt.nodes["Material Output"]; mx, tr, ge = nt.nodes.new("ShaderNodeMixShader"), nt.nodes.new("ShaderNodeBsdfTransparent"), nt.nodes.new("ShaderNodeNewGeometry"); nt.links.new(ge.outputs["Backfacing"], mx.inputs[0]); nt.links.new(b.outputs[0], mx.inputs[1]); nt.links.new(tr.outputs[0], mx.inputs[2]); nt.links.new(mx.outputs[0], o_.inputs[0])
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); s.camera = cam; cam.data.lens = 28
for j in jobs:
    name, v = j.split("="); at, to = [[float(q) for q in p.split(",")] for p in v.split("/")]
    for o in list(bpy.data.objects):
        if o is not cam: bpy.data.objects.remove(o)
    if cam.name not in bpy.context.collection.objects: bpy.context.collection.objects.link(cam)
    k = Kit(name, 0); MODELS[name](k)
    for slot, tris in k.tris.items():
        me = bpy.data.meshes.new(slot); me.from_pydata([tuple(c / U for c in v[0]) for t in tris for v in t], [], [(i, i + 1, i + 2) for i in range(0, len(tris) * 3, 3)]); uv = me.uv_layers.new()
        for i, v in enumerate(v for t in tris for v in t): uv.data[i].uv = (v[2][0], 1 + v[2][1])
        me.materials.append(mats[slot]); bpy.context.collection.objects.link(bpy.data.objects.new(slot, me))
    l = bpy.data.lights.new("l", "POINT"); l.energy = 260; l.shadow_soft_size = .3; l.color = (1, .85, .65); o = bpy.data.objects.new("l", l); o.location = [(a * 2 + b) / 3 for a, b in zip(at, to)]; bpy.context.collection.objects.link(o)
    cam.location = at; cam.rotation_euler = (Vector(to) - Vector(at)).to_track_quat("-Z", "Y").to_euler(); s.render.filepath = str(ROOT / ".build" / "kit_casino" / f"view_{name}.png"); bpy.ops.render.render(write_still=True); print(name, {q: len(t) for q, t in k.tris.items()})
