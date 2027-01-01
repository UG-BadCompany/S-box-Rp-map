"""Tests the models that kit_plant.py wrote into .build/kit_plant/ outside the editor and copies only the sound ones into Assets.   python kit_plant_install.py [model ...]"""
import shutil, sys
from test_letters import sweep, R

S = R / ".build" / "kit_plant"; D = R / "ironvale_county" / "Assets" / "models" / "ironvale_kit"
files = [S / f"{n}.vmdl" for n in sys.argv[1:]] or sorted(S.glob("*.vmdl")); files = [f for f in files if not (D / f.name).exists() or (D / f.name).read_bytes() != f.read_bytes()]
bad = sweep(files); print("CRASH, not copied:", [f.name for f in bad])
for f in files:
    if f not in bad: shutil.copyfile(f, D / f.name)
print("copied", [f.stem for f in files if f not in bad])
