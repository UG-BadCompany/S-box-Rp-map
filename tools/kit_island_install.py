"""Tests the models in .build/kit_island in the stand-alone resource compiler (test_letters.crashes) and copies only sound ones to Assets.  python kit_island_install.py [name ...]"""
import sys
from concurrent.futures import ThreadPoolExecutor
from sb import ROOT, PROJECT
from test_letters import crashes

src = ROOT / ".build" / "kit_island"; dst = PROJECT / "Assets" / "models" / "ironvale_kit"
files = [f for f in sorted(src.glob("*.vmdl")) if not sys.argv[1:] or f.stem in sys.argv[1:]]
with ThreadPoolExecutor(6) as p: bad = list(p.map(lambda f: crashes(f.read_text("utf-8"), f.stem), files))
for f, b in zip(files, bad):
    t = dst / f.name; new = f.read_text("utf-8"); same = t.exists() and t.read_text("utf-8") == new
    if not b and not same: t.write_text(new, "utf-8")
    print(f.stem, f.stat().st_size // 1024, "KB", "CRASHES, not installed" if b else "unchanged" if same else "installed")




