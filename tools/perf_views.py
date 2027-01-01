"""Frame cost on the joined test client from fixed viewpoints: perf_views.py <client pid> [part of a view name ...]. Three samples each; prints raw numbers."""
import json, subprocess, sys, time
from sb import CLI, ROOT

pid = sys.argv[1]
VIEWS = {
    "Union Square": "-7300,-6200,1770/0,200,0", "Civic Avenue": "-13000,-14800,1770/-5,90,0", "Foundry St bank": "-13050,-6700,1770/-10,-48,0",
    "Apartments": "-16300,-12600,1770/-5,-160,0", "Tower roof": "-9900,-8200,5000/12,150,0", "City overview": "-13000,-21500,12500/42,90,0",
    "Foundry yard": "17900,-4300,1510/0,118,0", "Port approach": "6880,-33700,560/2,-95,0",
    "Town Beach": "-1575,-38976,453/0,150,0", "Strand Street": "-6890,-34646,622/0,0,0", "Pier": "-5512,-41732,630/0,90,0", "Sable Cove": "36024,-44291,433/0,80,0",
    "Sable Heights": "39370,-33465,2739/0,180,0", "Birch Road": "-30827,17913,3020/0,180,0", "Harlan village": "0,32480,3901/0,90,0", "Blackpine forest": "-5512,-22047,3008/0,-60,0", "Lake cabins": "40787,28937,4990/0,150,0", "Foundry Works": "17323,-8583,1498/0,190,0"}


def run(tool, args=None):
    r = subprocess.run([str(CLI), "--connect", pid, "--call", tool, json.dumps(args or {})], capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=60)
    try:
        return json.loads(r.stdout)
    except ValueError:
        return r.stdout.strip() or r.stderr.strip()


for name, view in VIEWS.items():
    if sys.argv[2:] and not any(q.lower() in name.lower() for q in sys.argv[2:]):
        continue
    (ROOT / ".build" / "cam.txt").write_text(view, "utf-8")
    run("run_csharp", {"path": str(ROOT / "tools" / "cam.cs")})
    time.sleep(3)
    rows = []
    for _ in range(3):
        p = run("perf_overview")
        if not isinstance(p, dict):
            rows.append(str(p)[:80]); continue
        rows.append(f"{p['Fps']:.0f}fps cpu {p['CpuWork']['AvgMs']:.1f} gpu {p['Gpu']['AvgMs']:.1f} p99 {p['Frame']['P99Ms']:.1f}ms")
        last = p
        time.sleep(1)
    print(f"{name:16} | {' | '.join(rows)} | draws {last['DrawCalls']} tris {last['Triangles']} vram {last['Memory']['VideoMemory']['UsedMiB']:.0f} MiB limit {last['LimitedBy']}", flush=True)
