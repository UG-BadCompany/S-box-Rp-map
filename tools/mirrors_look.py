"""Pictures of the mirrors hung by mirrors.cs (reads .build/mirrors.json): python mirrors_look.py [count] [text in the path]
Without a text: one of every model and colour version, then one more of every area, up to count (default 12). With a text ("Cooper Court"): only places whose path contains it.
Stands 1.15 m from the wall, a little to the side, eye 1.65 m over the floor. -> docs/shots/mir_<n>.png"""
import json, math, subprocess, sys
from sb import ROOT

rows = json.loads((ROOT / ".build" / "mirrors.json").read_text("utf-8-sig"))["rows"]; n = int(sys.argv[1]) if len(sys.argv) > 1 else 12; text = sys.argv[2] if len(sys.argv) > 2 else ""
seen, pick = set(), []
for key in (lambda r: r["m"], lambda r: r["path"].split("/")[0], lambda r: "/".join(r["path"].split("/")[:2]), lambda r: tuple(r["p"])):
    for r in rows:
        if text in r["path"] and key(r) not in seen and r not in pick: seen.add(key(r)); pick.append(r)
args = []
for i, r in enumerate(pick[:n]):
    (x, y, z), (ox, oy) = r["p"], r["o"]; ex, ey = x + ox * 1.15 - oy * .28, y + oy * 1.15 + ox * .28; yaw = math.degrees(math.atan2(y - ey, x - ex))
    print(f"mir_{i}: {r['m']}  {r['path']}  {x:.1f},{y:.1f},{z:.1f}"); args.append(f"mir_{i}={ex:.2f},{ey:.2f},{yaw:.0f},z{z + 1.65:.2f},8")
sys.exit(subprocess.run([sys.executable, str(ROOT / "tools" / "eye.py")] + args).returncode)
