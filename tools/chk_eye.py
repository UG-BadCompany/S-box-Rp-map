"""Like eye.py, but @road,share[,turn] stands at the height of the road itself (right in tunnels): python chk_eye.py id,share[,turn] ... -> chk_r_ID_SHARE.png"""
import json, math, subprocess, sys
from sb import ROOT
U = 39.37008; roads = {}
for r in json.loads((ROOT / ".build" / "roads.json").read_text("utf-8-sig")):
    r = {k.lower(): v for k, v in r.items()}; roads[r["id"]] = r["pts"]
out = []
for a in sys.argv[1:]:
    q = a.split(","); p = roads[q[0]]; i = min(int(len(p) * float(q[1])), len(p) - 7); x, y, z = p[i][:3]; yaw = math.degrees(math.atan2(p[i + 6][1] - y, p[i + 6][0] - x)) + (float(q[2]) if len(q) > 2 else 0)
    out.append(f"chk_r_{q[0]}_{int(float(q[1]) * 100):02d}{'b' if len(q) > 2 else ''}={x * U:.0f},{y * U:.0f},{(z + 1.7) * U:.0f}/0,{yaw:.0f},0"); print(out[-1].split('=')[0], round(x), round(y), round(z, 1))
sys.exit(subprocess.run([sys.executable, str(ROOT / "tools" / "shoot.py")] + out, stdout=subprocess.DEVNULL).returncode)
