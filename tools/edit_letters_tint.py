"""One-off record (29 Dec 2026): all sign letters share one white material; the colour is the renderer's tint (233 materials took 10 s each to compile)."""
from pathlib import Path

T = Path(__file__).resolve().parent


def edit(name, pairs):
    p = T / name; t = p.read_text("utf-8")
    for a, b in pairs:
        assert t.count(a) == 1, (name, t.count(a), a[:90])
        t = t.replace(a, b)
    p.write_text(t, "utf-8"); print(name, "done")


edit("letters_mesh.py", [
    ("m = vmat(color); body", "m = vmat((1, 1, 1)); body"),
    ('"door": door, "texts": len(part)})', '"door": door, "tint": list(color), "texts": len(part)})'),
    ("used = {e[\"model\"]", "for q in MAT.glob(\"ink_*\"):   # the one white ink stays\n    if not q.name.startswith(\"ink_ffffff\"): q.unlink()\nused = {e[\"model\"]"),
])
edit("bake_scene.cs", [
    ("r.Model = model; r.RenderType = ModelRenderer.ShadowRenderType.Off;", "r.Model = model; var ink = P( \"tint\" ).EnumerateArray().Select( x => x.GetSingle() ).ToArray(); r.Tint = new Color( ink[0], ink[1], ink[2] ); r.RenderType = ModelRenderer.ShadowRenderType.Off;"),
])
edit("bake.py", [
    ("    result = cs(\"bake_text.cs\")\n    print(result, flush=True)\n    if not (isinstance(result, dict) and result.get(\"partial\")):\n        break\n", "    print(cs(\"letters_export.cs\"), flush=True)\n    import blender_run\n    code, log = blender_run.run(str(ROOT / \"tools\" / \"letters_mesh.py\"))\n    print(log.strip()[-400:], flush=True)\n    if code: raise SystemExit(\"letters_mesh.py failed\")\n    for _ in range(40):\n        state = cs(\"compile_letters.cs\"); print(state, flush=True)\n        if not state[\"waiting\"]: break\n        time.sleep(8)\n    break\n"),
    ("models |= {f\"materials/ironvale_signs/signs_{t}.vmat\" for t in (WORK / \"sheets.txt\").read_text(\"utf-8-sig\").split()}   # a sign without its sheet would be blank\n", "models.add(\"materials/ironvale_letters/ink_ffffff.vmat\")   # letters without their ink would be blank\n"),
])
p = T.parent / ".build" / "_letters_look.cs"; t = p.read_text("utf-8")
if "tint" not in t:
    t = t.replace("r.Model = m; n++;", "r.Model = m; var c = e.GetProperty( \"tint\" ).EnumerateArray().Select( v => v.GetSingle() ).ToArray(); r.Tint = new Color( c[0], c[1], c[2] ); n++;"); p.write_text(t, "utf-8"); print("look script done")
