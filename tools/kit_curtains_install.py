"""Tests the models of kit_curtains.py in the standalone compiler, then copies the sound ones into Assets. python kit_curtains_install.py"""
from sb import ROOT
from test_letters import sweep
src = ROOT / ".build" / "curtain_models"; dst = ROOT / "ironvale_county" / "Assets" / "models" / "ironvale_kit"
files = sorted(src.glob("curtain_*.vmdl")); bad = sweep(files); n = 0
for f in files:
    p = dst / f.name
    if f not in bad and (not p.exists() or p.read_bytes() != f.read_bytes()): p.write_bytes(f.read_bytes()); n += 1
print("tested", len(files), "crash", [b.name for b in bad], "copied", n)
