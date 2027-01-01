"""Tests changed scripts and glass inside the installed Workshop item, without an upload.  python item_test.py put | back | check
put: our scripts and the completed glass into the item folder. back: the published version again. check: does the folder equal the published version?"""
import filecmp, shutil, subprocess, sys
from sb import ROOT, PROJECT
W = __import__("pathlib").Path(r"C:\Program Files (x86)\Steam\steamapps\workshop\content\590830\3865743157"); PUB = ROOT / "backups" / "20261230_release_public" / "scripts"; G = ROOT / "backups" / "20261230_next" / "before" / "item_glass"
if sys.argv[1] == "put":
    for f in (PROJECT / "Assets" / "scripts").glob("*.csx"): shutil.copyfile(f, W / "scripts" / f.name)
    subprocess.run([sys.executable, "fix_cloud_glass.py", "to", str(W)])
elif sys.argv[1] == "back":
    names = {f.name for f in PUB.glob("*.csx")}
    for f in PUB.glob("*.csx"): shutil.copyfile(f, W / "scripts" / f.name)
    for f in (PROJECT / "Assets" / "scripts").glob("*.csx"):
        if f.name not in names: (W / "scripts" / f.name).unlink(missing_ok=True)
    for f in G.glob("*.vmat_c"): shutil.copyfile(f, W / "materials" / "glass" / f.name)
    for n in (G / "added.txt").read_text("ascii").split():
        for d in ("materials", "textures"): (W / d / "glass" / n).unlink(missing_ok=True)
print("scripts differ:", [f.name for f in PUB.glob("*.csx") if not filecmp.cmp(f, W / "scripts" / f.name, False)], "extra:", [f.name for f in (W / "scripts").iterdir() if not (PUB / f.name).exists()], "glass differs:", [f.name for f in G.glob("*.vmat_c") if not filecmp.cmp(f, W / "materials" / "glass" / f.name, False)], "added pictures left:", [n for n in (G / "added.txt").read_text("ascii").split() if (W / "textures" / "glass" / n).exists() or (W / "materials" / "glass" / n).exists()])
