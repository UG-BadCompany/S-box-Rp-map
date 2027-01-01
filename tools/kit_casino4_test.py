"""Crash test of the Meridian models only, nothing is copied: python kit_casino4_test.py"""
from concurrent.futures import ThreadPoolExecutor
from sb import ROOT
from test_letters import crashes
f = sorted((ROOT / ".build" / "kit_casino").glob("*meridian*.vmdl"))
with ThreadPoolExecutor(6) as p: r = list(p.map(lambda x: crashes(x.read_text("utf-8"), x.stem), f))
print("tested", len(f), "crash", [x.stem for x, b in zip(f, r) if b])
