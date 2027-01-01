"""Completes three engine glasses of the cloud folder. The folder holds the material of one release and the pictures of another, so the published map had
wired_glass_a (cabin and house doors), glass_b (fridge doors) and glass_c (microwaves, washing machines) without pictures. The matching material of the same
Facepunch release lies in the engine's own download store; this puts it back beside its pictures. Editor closed. Run before every upload:
    python fix_cloud_glass.py          repair where needed        python fix_cloud_glass.py check      only look (exit code 1 = pictures missing)
    python fix_cloud_glass.py to DIR   puts the three materials and their pictures into DIR as well (test in an installed Workshop item)"""
import shutil, sys
from pathlib import Path
from opt_read import read
from sb import ENGINE, PROJECT
C = PROJECT / ".sbox" / "cloud"; STORE = ENGINE / "download" / "assets" / "materials" / "glass"; NAMES = ("wired_glass_a", "glass_b", "glass_c")
pics = lambda f: [t + "_c" for _, t in read("v", [str(f)], "glass")[0].get("textures", [])]; missing = lambda f: [t for t in pics(f) if not (C / t).exists()]
bad = 0
for n in NAMES:
    f = C / "materials" / "glass" / f"{n}.vmat_c"; m = missing(f)
    if m and "check" not in sys.argv:
        good = [s for s in sorted(STORE.glob(f"{n}.*.vmat_c")) if not missing(s)]
        if good: shutil.copyfile(good[0], f); m = missing(f); print(n, "replaced by", good[0].name)
    bad += bool(m); print(n, "MISSING " + ", ".join(m) if m else "complete")
    if "to" in sys.argv:
        D = Path(sys.argv[sys.argv.index("to") + 1])
        for t in [f"materials/glass/{n}.vmat_c", *pics(f)]: (D / t).parent.mkdir(parents=True, exist_ok=True); shutil.copyfile(C / t, D / t)
sys.exit(bool(bad))
