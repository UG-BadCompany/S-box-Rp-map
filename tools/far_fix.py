"""LEAD ONLY, and only when nobody measures frame rates: finds shells with holes or layers and replaces just those.
    python far_fix.py check       all installed shells against the real cells, one core, about 15 minutes; prints the list (.build/opt/far/faults.json)
    python far_fix.py build       builds the listed cells again into .build/opt/far (one core) and checks them; prints before -> after
    python far_fix.py install     needs .build/hold.txt: copies them to Assets, compiles only them, moves the shells in the play scene, compiles the play scene
Real parts are not touched: a new shell keeps a switch distance that fits the parts installed (far_build.py "keep", cells_installed.json)."""
import json, os, shutil, sys
os.environ["SB_FIRST"] = "1"
from far_all import A, F, R, compile_, say, scene, script   # noqa: E402
LIST = F / "faults.json"; what = sys.argv[1]


def faulty(v):
    """More than 2 % of the rays or 40 rays (90 m2) through a level, or more than 5 m2 of layers."""
    return any(v.get(f"share{l}", 0) > 2 or v.get(f"hole{l}", 0) >= 40 or v.get(f"layers{l}", 0) > 5 for l in (1, 2))


def until(*cmd, word="STOPPED for time"):
    text = script(*cmd)
    while word in text: text = script(*[c for c in cmd if c != "fresh"])


if what == "check":
    until("blender_run.py", "far_check.py", "--", "all", "fresh", "old"); r = json.loads((F / "check_old.json").read_text()); bad = {k: v for k, v in r.items() if faulty(v)}; LIST.write_text(json.dumps(bad, indent=0))
    for k, v in sorted(bad.items(), key=lambda q: -max(q[1].get("hole1", 0), q[1].get("layers1", 0))): say(f"{k:8} {v['root']:26} holes {v.get('hole1', 0)} / {v.get('hole2', 0)} rays ({v.get('share1', 0)} / {v.get('share2', 0)} %)  layers {v.get('layers1', 0)} / {v.get('layers2', 0)} m2  first hole {(v['where'].get('1') or v['where'].get('2') or ['-'])[0]}")
    say(len(r), "checked,", len(bad), "faulty:", sum(max(v.get("share1", 0), v.get("share2", 0)) > 2 for v in bad.values()), "with holes,", sum(max(v.get("layers1", 0), v.get("layers2", 0)) > 5 for v in bad.values()), "with layers")
elif what == "build":
    old = json.loads(LIST.read_text())
    if "all" in sys.argv: old = json.loads((F / "check_old.json").read_text()); LIST.write_text(json.dumps(old, indent=0))   # after a change of the generator
    names = list(old)
    for i in range(0, len(names), 25):   # small portions: each saves its result
        script("blender_run.py", "far_build.py", "--", *names[i:i + 25], "keep"); script("blender_run.py", "far_check.py", "--", *names[i:i + 25])
    new = json.loads((F / "check.json").read_text()); left = [k for k in names if faulty(new[k])]
    for k in names: say(f"{k:8}", " ".join(f"{a} {old[k].get(a, 0)} -> {new[k].get(a, 0)}" for a in ("hole1", "hole2", "layers1", "layers2", "tone")), "STILL FAULTY" if k in left else "")
    say("built", len(names), "still faulty", len(left), left)
else:
    if not (R / ".build" / "hold.txt").exists(): raise SystemExit("first write .build/hold.txt")
    names = [k for k in json.loads(LIST.read_text()) if (F / f"cell_{k}.vmdl").exists()]; now = json.loads((F / "cells.json").read_text()); was = json.loads((F / "cells_installed.json").read_text()); d = A / "models" / "ironvale" / "far"
    off = [k for k in now if k not in names and "at" in now[k] and now[k].get("at") != was.get(k, {}).get("at")]
    if off: raise SystemExit(f"cells.json holds new places for cells that are not in the list: {off[:6]}")
    back = R / "backups" / "far_shells_before_fix"; back.mkdir(parents=True, exist_ok=True)
    for k in names:
        if not (back / f"cell_{k}.vmdl").exists(): shutil.copyfile(d / f"cell_{k}.vmdl", back / f"cell_{k}.vmdl")
        shutil.copyfile(F / f"cell_{k}.vmdl", d / f"cell_{k}.vmdl")
    from far_patch import whole
    m = A / "materials" / "ironvale_far"; [shutil.copyfile(F / n, m / n) for n in ("far_color.png", "far_rough.png", "far.vmat")]; crops = whole(); script("far_patch.py", "whole", "write")   # new colours lie behind the old ones. Crops and the long decks of planks are not in the shells: two levels, the second out of reach, because the engine thins out models without levels by itself and dropped the planks of the pier
    compile_(["materials/ironvale_far/far.vmat"], "material"); compile_(crops, "crops"); compile_([f"models/ironvale/far/cell_{k}.vmdl" for k in names], "shells"); scene(); shutil.copyfile(F / "fields.json", F / "fields_installed.json"); shutil.copyfile(F / "cells.json", F / "cells_installed.json"); say("installed", len(names))
