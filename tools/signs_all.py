"""Every text of the map as a real sign: census, design and models, compile, hang. Run it after the last area script and before living.cs, the save and bake.py. Safe to repeat.
    python signs_all.py          everything (3 to 10 minutes; unchanged signs keep their models)
    python signs_all.py off      takes all signs out again and brings the live texts back
Then look at .build/signs/sheet_*.png (all signs from the front) and .build/signs/signs.txt (kind, size, fit of each)."""
import json, subprocess, sys, time
from pathlib import Path
from sb import ROOT
T = ROOT / "tools"; B = ROOT / ".build" / "signs"; B.mkdir(parents=True, exist_ok=True)


def cs(name):
    r = subprocess.run([sys.executable, "sb.py", "cs", name], cwd=T, capture_output=True, text=True, encoding="utf-8", errors="replace")
    if r.returncode or not r.stdout.lstrip().startswith("{"): raise SystemExit(f"{name} failed: {(r.stdout + r.stderr)[:900]}")
    return json.loads(r.stdout)


off = "off" in sys.argv; (B / "mode.txt").write_text("off" if off else "on")
if not off:
    (B / "census_part.txt").unlink(missing_ok=True)
    while True:
        q = cs("signs_census.cs"); print("census", q["done"], "of", q["of"], flush=True)
        if not q["partial"]: break
    import blender_run
    code, log = blender_run.run(str(T / "signs_make.py"), ["sheet"], 1500); print(log.strip(), flush=True)
    if code: raise SystemExit("signs_make.py failed")
    end = time.time() + 2400
    while True:
        q = cs("signs_compile.cs"); print("compile", q, flush=True)
        if not q["waiting"]: break
        if time.time() > end: raise SystemExit("models do not finish compiling")
        time.sleep(5 if q["compiled"] else 45)   # the editor's own content build is at work: leave it alone for a while
q = cs("signs_place.cs"); print(json.dumps({k: v for k, v in q.items() if k != "live"}, ensure_ascii=False)); print("still live:", *q["live"], sep="\n  ")
