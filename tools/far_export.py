"""Step 1 of the far versions: the baked structure as plain triangles, from the compiled models (files only). Needs opt_scene.py and opt_inventory.py.
Writes to .build/opt: geo.bin (9 floats a triangle, model space, inches), geo.json {model: [[material, first triangle, triangles], ...]}, far_objects.json (every
drawn object: model, kind, root, place, world box centre and radius, tint, moves) and swatch.json (average colour of every material).   python far_export.py"""
import json, os, time
from pathlib import Path
from opt_views import draw, world   # gives every object its ball
from opt_count import M, O, STRUCT
from opt_read import read
t0 = time.time(); keep = lambda p: STRUCT(p) and not p.startswith("models/ironvale/palms/")
names = sorted({r["Model"]["Path"] for r in draw if keep(r["Model"]["Path"])}); b = O / "_geo.jsonl.bin"
if b.exists(): b.unlink()
got = read("g", [M[n]["file"] for n in names], "geo"); os.replace(b, O / "geo.bin"); geo, at = {}, 0
for n, g in zip(names, got):
    if "error" in g: raise SystemExit((n, g))
    q = geo[n] = []
    for mat, k in g["draws"]: q.append([mat, at, k]); at += k
(O / "geo.json").write_text(json.dumps(geo)); print("models", len(names), "triangles", at, "MB", (O / "geo.bin").stat().st_size >> 20)
rows = [dict(id=r["id"], model=r["Model"]["Path"], kind=r["kind"], root=r["root"], path=r["path"], pos=r["pos"], rot=r["rot"], scale=r["scale"], ball=[round(v, 1) for v in r["ball"][0]] + [round(r["ball"][1], 1)], tint=r.get("Tint"), moves=r["moves"], shadow=r["RenderType"]) for r in draw]
(O / "far_objects.json").write_text(json.dumps(rows))
V = json.loads((O / "materials.json").read_text()); T = json.loads((O / "textures.json").read_text()); sw = {}
for n, m in V.items():
    tex = dict(m.get("textures", [])); vec = dict(m.get("vectors", [])); c = next((T[tex[k]]["average"] for k in ("g_tColor", "g_tColorA", "g_tColor1", "g_tColorB") if tex.get(k) in T), [.5, .5, .5]); t = vec.get("g_vColorTint") or vec.get("g_vColorTintA") or (vec.get("g_flTintColorA") if max((vec.get("TextureTintMaskA") or [1])[:3]) > .5 else None) or [1, 1, 1]   # blend materials name their tint differently: copper roofs had turned grey from afar
    dull = .3 if "roof_metal_panels_a1_copper" in n else 1   # bare copper mirrors the sky and has no colour of its own light: as matt far paint it was twice as bright and pink (docs/shots/workshop/w6_lake.png)
    sw[n] = {"color": [round(max(0, min(1, a * b * dull)), 4) for a, b in zip(c, t)], "shader": m.get("shader", ""), "has": any(k.startswith("g_tColor") for k in tex)}
(O / "swatch.json").write_text(json.dumps(sw)); print("materials", len(sw), "without a colour picture", [n for n, s in sw.items() if not s["has"]][:9]); print("seconds", round(time.time() - t0))
used = sorted({m for q in geo.values() for m, _, _ in q}); print(len(used), "materials in the structure; special:", [n for n in used if any(k in n for k in ("fence", "chain", "grate", "mesh", "glass", "decal", "overlay", "water", "foliage", "leaf", "ivy", "net", "emissive", "lit", "glow")) or sw.get(n, {}).get("shader", "").split("/")[-1] not in ("standard.shader", "complex.shader", "blendable.shader")])
