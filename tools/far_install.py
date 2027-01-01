"""LEAD ONLY, not run yet: brings the results of the far scripts into the project. Nobody else may use the editor meanwhile (.build/hold.txt, SB_FIRST=1).
    python far_install.py tests      copies the three test models to Assets/models/ironvale_opt_test, waits for the compile and reads back what the compiler made of them
Shells and everything else: far_all.py"""
import shutil, sys, time
from pathlib import Path
from opt_read import read, R, O
A = R / "ironvale_county" / "Assets"; F = O / "far"; what = sys.argv[1]


def copy(files, d):
    d.mkdir(parents=True, exist_ok=True); n = 0; out = []
    for f in files:
        t = d / f.name; out.append(t)
        if not t.exists() or t.read_bytes() != f.read_bytes(): shutil.copyfile(f, t); n += 1
    print(d.name, "files", len(out), "new", n, flush=True); return out


def wait(files, seconds=1500):
    end = time.time() + seconds; c = lambda f: f.with_name(f.name + "_c")
    while True:
        w = [f for f in files if not c(f).exists() or c(f).stat().st_mtime < f.stat().st_mtime]; print(len(files) - len(w), "/", len(files), "compiled", flush=True)
        if not w: return
        if time.time() > end: raise SystemExit(f"not compiled: {[f.name for f in w[:5]]}")
        time.sleep(8)


if what == "tests":
    files = copy(sorted((O / "test_models").glob("*.vmdl")), A / "models" / "ironvale_opt_test"); copy([F / n for n in ("far_color.png", "far_rough.png", "far.vmat")], A / "materials" / "ironvale_far"); wait(files, 300)
    for f, d in zip(files, read("m", [str(f) + "_c" for f in files], "test")): print(f.stem, "levels the renderer has:", d.get("lods"), "switch", d.get("switch"), "meshes (level bits, group bits, draws)", [(m["lod"], m["group"], len(m["draws"])) for m in d.get("meshes", [])], "default groups", d.get("groups"), d.get("error", ""))
    print("wanted: dot 4 levels; hidden 4 levels and the mesh with level bit 8 outside the default groups; shell 2 or 3 levels, none with bit 1")
else: raise SystemExit("use far_all.py (shells: python far_all.py, off: python far_all.py off)")
