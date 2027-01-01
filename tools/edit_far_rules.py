"""One-off record (29 Dec 2026): indoor pieces disappear at 90 m at the latest; kit_core.make() writes the same last level; the bake drops shadows of
small props and of light fittings (every shadow is another draw call)."""
from pathlib import Path

T = Path(__file__).resolve().parent


def edit(name, pairs):
    p = T / name; t = p.read_text("utf-8")
    for a, b in pairs:
        assert t.count(a) == 1, (name, t.count(a), a[:90])
        t = t.replace(a, b)
    p.write_text(t, "utf-8"); print(name, "done")


edit("kit_far.py", [
    ("def far(size):\n    \"\"\"size: largest side in metres -> threshold, or 0 for never.\"\"\"\n", '''INDOOR = re.compile(r"^(armchair|basin|bath|bed_|bookcase|cabinet_(file|steel|kitchen|med)|coat|cooker|desk|dresser|fridge|lamp_(table|floor|pendant|chandelier)|light_(?!post|pier|festoon|path|wall)|machine_|mat_|mirror|monitor|nightstand|picture|rug_|seat_theatre|shelf_|sofa_(?!teak)|toilet|tv_|wardrobe|xray|laptop|telephone|locker)")


def far(size, name=""):
    """size: largest side in metres -> threshold, or 0 for never."""
    if INDOOR.match(name): return round(min(90, 75 if size <= .35 else 90) * 3.4)
'''),
    ("f = far(size); i =", "f = far(size, p.stem); i ="),
])
edit("kit_core.py", [
    ("    p = MDL / f\"{name}.vmdl\"\n", '''    from kit_far import LINE, far   # last level without a mesh: the model disappears where it is only a few pixels high
    pts = [q[0] for l in k0.tris.values() for t in l for q in t] if (k0 := lods[0]) else []; gone = far(max(max(q[i] for q in pts) - min(q[i] for q in pts) for i in range(3)) / U, name)
    if gone: i = text.rindex('_class = "LODGroupList"'); j = text.index("] }, ", text.rindex("switch_threshold")) + 5; text = text[:j] + LINE.format(max(gone, switch[-1] * 1.25)) + text[j:]
    p = MDL / f"{name}.vmdl"
'''),
])
edit("bake_scene.cs", [
    ("await System.Threading.Tasks.Task.Delay( 200 );\nint left", '''// Small props and light fittings cast no shadow: nobody misses it, and each one is another draw call for the sun.
int unshadowed = 0; foreach ( var r in s.GetAllComponents<ModelRenderer>().ToArray() ) { if ( r.Model is null || r.RenderType == ModelRenderer.ShadowRenderType.Off ) continue; var n = r.Model.Name; if ( r.Bounds.Size.Length < 26 || n.Contains( "ironvale_kit/light_" ) && !n.Contains( "light_post" ) ) { r.RenderType = ModelRenderer.ShadowRenderType.Off; unshadowed++; } }
await System.Threading.Tasks.Task.Delay( 200 );
int left'''),
    ("return new { swapped, removed,", "return new { unshadowed, swapped, removed,"),
])
