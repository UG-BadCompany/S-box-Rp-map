import sys, time
import perf_views_lib as lib
pid = sys.argv[1]
VIEWS = {"Civic Avenue": "-13000,-14800,1770/-5,90,0", "Union Square": "-7300,-6200,1770/0,200,0", "City overview": "-13000,-21500,12500/42,90,0"}
for mode in ("report", "lamps", "plants"):
    (lib.ROOT / ".build" / "hide.txt").write_text(mode, "utf-8")
    r = lib.script(pid, "nature_test.cs")
    print(mode, r if mode == "report" else {k: r[k] for k in ("plants", "lamps")} if isinstance(r, dict) else str(r)[:300], flush=True)
    for name, v in VIEWS.items():
        lib.camera(pid, v); time.sleep(3)
        p = lib.run(pid, "perf_overview")
        print(f"   {name:14} draws {p['DrawCalls']:6} tris {p['Triangles']:8} cpu {p['CpuWork']['AvgMs']:5.1f} gpu {p['Gpu']['AvgMs']:5.1f} fps {p['Fps']:.0f}", flush=True)
