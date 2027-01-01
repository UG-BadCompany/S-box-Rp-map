"""One-off record (29 Dec 2026): letters_mesh.py hands only crash-tested letter models over to Assets; the bake drops displays and test roots."""
from pathlib import Path

T = Path(__file__).resolve().parent
p = T / "letters_mesh.py"; t = p.read_text("utf-8")
if "handed over" not in t:
    t = t.rstrip("\n") + '''
if len(sys.argv) < 2:   # normal run: new models go into Assets only after the resource compiler has survived them outside the editor
    import shutil
    from test_letters import sweep
    HOME = ASSETS / "models" / "ironvale" / "letters"; HOME.mkdir(parents=True, exist_ok=True); fresh = [MOD / n for n in sorted(used) if not (HOME / n).exists()]; bad = sweep(fresh)
    if bad: print("CRASH:", [q.name for q in bad]); raise SystemExit(1)
    for q in fresh: shutil.copyfile(q, HOME / q.name)
    print("handed over", len(fresh), "of", len(used))
'''
    p.write_text(t, "utf-8"); print("letters_mesh.py done")
p = T / "bake_scene.cs"; t = p.read_text("utf-8"); a = 's.Children.Where( g => g.Name == "Block" )'
if a in t: p.write_text(t.replace(a, 's.Children.Where( g => g.Name == "Block" || g.Name.Contains( "Display" ) || g.Name.EndsWith( " Test" ) )'), "utf-8"); print("bake_scene.cs done")
