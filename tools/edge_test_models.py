"""Tests the models of kit_dry.py in the stand-alone compiler and copies only sound ones into Assets: python edge_test_models.py name ..."""
import sys
from sb import PROJECT, ROOT
from test_letters import crashes
for n in sys.argv[1:]:
    t = (ROOT / ".build" / "kit_dry" / f"{n}.vmdl").read_text("utf-8"); bad = crashes(t, n)
    if not bad: (PROJECT / "Assets/models/ironvale_kit" / f"{n}.vmdl").write_text(t, "utf-8")
    print(n, len(t) // 1024, "KB", "CRASHES, not installed" if bad else "sound, installed")