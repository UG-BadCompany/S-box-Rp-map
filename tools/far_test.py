"""Feeds the shells of far_build.py to the stand-alone compiler (test_letters.crashes): does any of them kill it?   python far_test.py [most]
With a number: also writes each shell once as single meshes of that many triangles and tests those, to find how big one mesh may be."""
import re, subprocess, sys, time
from pathlib import Path
from test_letters import crashes
F = Path(__file__).resolve().parents[1] / ".build" / "opt" / "far"; t0 = time.time(); bad = []
files = sorted(F.glob("cell_*.vmdl"))
from concurrent.futures import ThreadPoolExecutor
with ThreadPoolExecutor(2) as pool: res = list(pool.map(lambda f: crashes(f.read_text("utf-8"), "far_" + f.stem), files))
print("shells tested", len(files), "crash", [f.name for f, b in zip(files, res) if b], "seconds", round(time.time() - t0))