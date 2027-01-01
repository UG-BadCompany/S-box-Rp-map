"""Tests the models of kit_tree.py or kit_wrecks.py outside the editor and copies only the sound ones into Assets.   python kit_tree_install.py trees|wrecks [model ...]"""
import shutil, sys
from test_letters import sweep, R

S = R / ".build" / {"trees": "kit_tree", "wrecks": "kit_wreck"}[sys.argv[1]]; A = R / "ironvale_county" / "Assets"; D, T = A / "models" / "ironvale_kit", A / "materials" / "ironvale_kit"; same = lambda a, b: b.exists() and a.read_bytes() == b.read_bytes()
files = [S / f"{n}.vmdl" for n in sys.argv[2:]] or sorted(S.glob("*.vmdl")); files = [f for f in files if not same(f, D / f.name)]; bad = sweep(files); print("CRASH, not copied:", [f.name for f in bad])
for f in sorted((S / "materials").glob("*")) if (S / "materials").exists() else []:   # pictures before the materials that use them
    if not same(f, T / f.name): shutil.copyfile(f, T / f.name); print("material", f.name)
for f in files:
    if f in bad: continue
    q = R / ".build" / "kit_owner" / f"{f.stem}.txt"; q.write_text("kit_tree.py" if sys.argv[1] == "trees" else "kit_wrecks.py", "utf-8"); shutil.copyfile(f, D / f.name)
print("copied", [f.stem for f in files if f not in bad])
