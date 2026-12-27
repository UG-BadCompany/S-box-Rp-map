"""What costs what in one view: hides one part at a time on the test client. blame.py <pid> "x,y,z/p,y,r" """
import sys, time
import perf_views_lib as lib
pid, view = sys.argv[1:3]
lib.camera(pid, view); time.sleep(2)
base = None
for mode in ["none", "indoor"] + ["root:" + n for n in ("Downtown Streets", "Downtown Apartments", "Downtown Halls", "Downtown Hotel and Square", "Downtown Finance", "Downtown Retail", "Downtown Civic", "Downtown Police", "Downtown Medical", "Downtown District", "Road Network", "Industrial District")] + ["none"]:
    n = lib.hide(pid, mode); time.sleep(2.2)
    if not str(n).strip().isdigit():
        raise SystemExit(f"hide failed: {str(n)[:300]}")
    p = lib.run(pid, "perf_overview")
    if base is None: base = p
    print(f"{mode:32} hidden {str(n):>6} draws {p['DrawCalls']:6} ({p['DrawCalls'] - base['DrawCalls']:+6}) cpu {p['CpuWork']['AvgMs']:5.1f} gpu {p['Gpu']['AvgMs']:5.1f} fps {p['Fps']:.0f}", flush=True)
