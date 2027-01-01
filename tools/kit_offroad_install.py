"""Tests the models in .build/kit_offroad in the stand-alone resource compiler (test_letters.crashes) and copies only sound ones to Assets.
python kit_offroad_install.py [name ...]      python kit_offroad_install.py test   tests only, copies nothing (use this while others work in the editor)"""
import sys
from concurrent.futures import ThreadPoolExecutor
from sb import ROOT, PROJECT
from test_letters import crashes

args = [a for a in sys.argv[1:] if a != "test"]; dry = "test" in sys.argv; src = ROOT / ".build" / "kit_offroad"; dst = PROJECT / "Assets" / "models" / "ironvale_kit"
files = [f for f in sorted(src.glob("*.vmdl")) if not args or f.stem in args]
with ThreadPoolExecutor(6) as p: bad = list(p.map(lambda f: crashes(f.read_text("utf-8"), f.stem), files))
for f, b in zip(files, bad):
    t = dst / f.name; new = f.read_text("utf-8"); same = t.exists() and t.read_text("utf-8") == new
    if not b and not same and not dry: t.write_text(new, "utf-8")
    print(f.stem, f.stat().st_size // 1024, "KB", "CRASHES, not installed" if b else "unchanged" if same else "sound, not copied" if dry else "installed")

