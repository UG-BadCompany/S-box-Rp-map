"""What costs what in one view: hides one part at a time on the test client. blame.py <pid> <view name part or "x,y,z/p,y,r"> [mode ...]
Modes: indoor, small, far (props over 150 m away), root:<name>. Default: small, far, indoor and the biggest roots in the list below."""
import re, sys, time
import perf_views_lib as lib
from sb import ROOT
pid, view, *modes = sys.argv[1:]
if "/" not in view:
    view = next(v for k, v in re.findall(r'"([^"]+)": "([-\d.,/]+)"', (ROOT / "tools" / "perf_views.py").read_text("utf-8-sig")) if view.lower() in k.lower())
modes = modes or ["far", "small", "indoor", "root:Downtown Streets", "root:Downtown Apartments", "root:Road Network"]
lib.camera(pid, view); time.sleep(3)
base = None
for mode in ["none"] + modes + ["none"]:
    n = lib.hide(pid, mode); time.sleep(2.5)
    if not str(n).strip().isdigit():
        raise SystemExit(f"hide failed: {str(n)[:300]}")
    p = lib.run(pid, "perf_overview")
    if base is None: base = p
    print(f"{mode:30} hidden {str(n):>6} draws {p['DrawCalls']:6} ({p['DrawCalls'] - base['DrawCalls']:+6}) p50 cpu {p['CpuWork']['P50Ms']:5.1f} gpu {p['Gpu']['P50Ms']:5.1f} vram {p['Memory']['VideoMemory']['UsedMiB']:.0f}/{p['Memory']['VideoMemory']['BudgetMiB']:.0f}", flush=True)
