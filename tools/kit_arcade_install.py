"""Tests the models that kit_arcade.py wrote into .build/kit_arcade outside the editor and copies only the sound ones into Assets.   python kit_arcade_install.py [model ...]"""
import shutil, sys
from test_letters import sweep, R

S = R / ".build" / "kit_arcade"; D = R / "ironvale_county" / "Assets" / "models" / "ironvale_kit"
files = [S / f"{n}.vmdl" for n in sys.argv[1:]] or sorted(S.glob("*.vmdl")); files = [f for f in files if not (D / f.name).exists() or (D / f.name).read_bytes() != f.read_bytes()]
bad = sweep(files); print("tested", len(files), "CRASH, not copied:", [f.name for f in bad])
for f in files:
    if f not in bad: shutil.copyfile(f, D / f.name)
print("copied", [f.stem for f in files if f not in bad])
