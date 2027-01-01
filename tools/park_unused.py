"""With the editor CLOSED: moves files nobody refers to out of Assets into backups/parked_<date>, keeping their folders.
Candidates given as arguments stay where they are."""
import re
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
A = ROOT / "ironvale_county/Assets"
if "sbox-dev.exe" in subprocess.run(["tasklist", "/fi", "imagename eq sbox-dev.exe"], capture_output=True, text=True).stdout:
    sys.exit("the editor is still running: nothing moved")
MODELS = ["slot_twin", "slot_curve", "slot_lever", "table_blackjack", "table_roulette", "table_poker", "rack_chips", "wheel_money",
          "stool_gaming", "stool_slot", "table_air_hockey", "window_show_drapes"]
cand = [f"models/ironvale_kit/{m}.vmdl" for m in MODELS]
for pat in ("models/ironvale_kit/crag_*.vmdl", "models/ironvale_test/*.vmdl", "models/ironvale_opt_test/*.vmdl", "materials/ironvale_kit/kit_casino_screen_*.vmat",
            "materials/ironvale_kit/kit_casino_felt_*.vmat", "materials/ironvale_kit/kit_casino_print*.vmat", "materials/ironvale_kit/kit_casino_wall_paint.vmat",
            "materials/ironvale_kit/kit_casino_atlas*.png", "materials/ironvale_terrain/ironvale_ground.vmat", "shaders/ironvale_terrain.shader"):
    cand += [p.relative_to(A).as_posix() for p in A.glob(pat)]
# Check first with ripgrep that no scene, model, material or script outside this list names a candidate; a fixed name in KEEP stays.
used = set(sys.argv[1:])
dest = ROOT / "backups" / time.strftime("parked_%Y%m%d_%H%M")
moved = 0
size = 0
for c in dict.fromkeys(cand):
    if c in used:
        print("kept, still used:", c)
        continue
    base = A / c
    for f in base.parent.glob(base.name + "*"):
        if f.name in (base.name, base.name + "_c", base.name + ".meta"):
            t = dest / f.relative_to(A)
            t.parent.mkdir(parents=True, exist_ok=True)
            size += f.stat().st_size
            f.rename(t)
            moved += 1
print("moved", moved, "files,", round(size / 1e6, 1), "MB, to", dest.name)
