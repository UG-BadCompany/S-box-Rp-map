"""Eye-level renders without guessing ground heights: python eye.py name=x,y,yaw[,height] ... (metres; default eye 1.7 m)
name=x,y,yaw,z88.5[,pitch] for an exact height (indoors, underground), or name=@roadid,share to stand on a road or trail and look along it."""
import array, json, math, subprocess, sys
from sb import ROOT

U = 39.37008
h = array.array("f"); h.frombytes((ROOT / ".build" / "height.f32").read_bytes())
roads = {}
for r in json.loads((ROOT / ".build" / "roads.json").read_text("utf-8-sig")):
    r = {k.lower(): v for k, v in r.items()}; roads[r["id"]] = r["pts"]


def ground(x, y): return h[int((y + 1280) / 1.25) * 2048 + int((x + 1280) / 1.25)]


out = []
for a in sys.argv[1:]:
    name, v = a.split("="); pitch = 0
    if v[0] == "@":
        rid, share = v[1:].split(","); p = roads[rid]; i = min(int(len(p) * float(share)), len(p) - 7)
        x, y = p[i][:2]; yaw = math.degrees(math.atan2(p[i + 6][1] - y, p[i + 6][0] - x)); eye = 1.7
    else:
        q = v.split(","); x, y, yaw = map(float, q[:3]); eye = 1.7; pitch = float(q[4]) if len(q) > 4 else 0
        if len(q) > 3: eye = float(q[3][1:]) - ground(x, y) if q[3][0] == "z" else float(q[3])
    out.append(f"{name}={x * U:.0f},{y * U:.0f},{(ground(x, y) + eye) * U:.0f}/{pitch:.0f},{yaw:.0f},0")
sys.exit(subprocess.run([sys.executable, str(ROOT / "tools" / "shoot.py")] + out).returncode)
