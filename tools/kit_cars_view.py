"""Quick look at a car without the editor: python blender_run.py kit_cars_view.py car_saloon [paint] [level]   -> .build/kit_plant/view_<name>.png (front and rear three-quarter views, Cycles on the processor)"""
import sys, math
want, paint, level = sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else "silver", int(sys.argv[3]) if len(sys.argv) > 3 else 0
sys.argv = ["kit_cars.py", "none"]
from kit_cars import *
import kit_cars

for o in list(bpy.data.objects): bpy.data.objects.remove(o)
k = CarKit(want, level); getattr(kit_cars, want)(k); img = bpy.data.images.load(str(TEX / "kit_car_color.png")); rimg = bpy.data.images.load(str(TEX / "kit_car_rough.png")); rimg.colorspace_settings.name = "Non-Color"
for slot, tris in k.tris.items():
    me = bpy.data.meshes.new(slot); me.from_pydata([tuple(c / U for c in v[0]) for t in tris for v in t], [], [(i, i + 1, i + 2) for i in range(0, len(tris) * 3, 3)]); uv = me.uv_layers.new(); nor = []
    for i, v in enumerate(v for t in tris for v in t): uv.data[i].uv = v[2]; nor.append(v[1])
    me.polygons.foreach_set("use_smooth", [True] * len(me.polygons)); me.normals_split_custom_set(nor); m = bpy.data.materials.new(slot); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; nt = m.node_tree
    if slot == "glass": b.inputs["Transmission Weight"].default_value = .9; b.inputs["Roughness"].default_value = .03; b.inputs["Base Color"].default_value = (.7, .8, .8, 1); b.inputs["IOR"].default_value = 1.05
    else:
        t = nt.nodes.new("ShaderNodeTexImage"); t.image = img; r = nt.nodes.new("ShaderNodeTexImage"); r.image = rimg; nt.links.new(r.outputs[0], b.inputs["Roughness"]); mix = nt.nodes.new("ShaderNodeVectorMath"); mix.operation = "MULTIPLY"; mix.inputs[1].default_value = PAINT[paint] if slot == "paint" else (1, 1, 1); nt.links.new(t.outputs[0], mix.inputs[0]); nt.links.new(mix.outputs[0], b.inputs["Base Color"])
    if slot != "glass": o_ = nt.nodes["Material Output"]; mx, tr, ge = nt.nodes.new("ShaderNodeMixShader"), nt.nodes.new("ShaderNodeBsdfTransparent"), nt.nodes.new("ShaderNodeNewGeometry"); nt.links.new(ge.outputs["Backfacing"], mx.inputs[0]); nt.links.new(b.outputs[0], mx.inputs[1]); nt.links.new(tr.outputs[0], mx.inputs[2]); nt.links.new(mx.outputs[0], o_.inputs[0])   # like the engine: backs are not drawn
    me.materials.append(m); bpy.context.collection.objects.link(bpy.data.objects.new(slot, me))
bpy.ops.mesh.primitive_plane_add(size=60); g = bpy.data.materials.new("g"); g.use_nodes = True; g.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.12, .12, .125, 1); g.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .9; bpy.context.object.data.materials.append(g)
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(48), 0, math.radians(35))); bpy.context.object.data.energy = 3.2; w = bpy.data.worlds.new("w"); bpy.context.scene.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.50, .62, .80, 1); w.node_tree.nodes["Background"].inputs[1].default_value = .8
s = bpy.context.scene; s.render.engine = "CYCLES"; s.cycles.samples = 24; s.cycles.use_denoising = False; s.render.resolution_x, s.render.resolution_y = 900, 520; s.view_settings.view_transform = "Standard"
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); bpy.context.collection.objects.link(cam); s.camera = cam; cam.data.lens = 34
for n, at, to in (("a", (3.6, -4.6, 1.7), (0, -.2, .7)), ("b", (-3.9, 4.5, 1.7), (0, .2, .75)), ("c", (5.6, 0, 1.5), (0, 0, .75))):
    cam.location = at; cam.rotation_euler = (Vector(to) - Vector(at)).to_track_quat("-Z", "Y").to_euler(); s.render.filepath = str(OUT / f"view_{want}_{n}.png"); bpy.ops.render.render(write_still=True)
print({q: len(t) for q, t in k.tris.items()})
