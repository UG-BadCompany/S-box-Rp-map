"""Views in metres. Straight down: top.py name=x,y,height_over_ground   Look from one point at another: name=x,y,h>x2,y2,h2 (heights over the ground; zNN = exact height)"""
import math, subprocess, sys
from eye_ground import ground, U, ROOT

out = []
for a in sys.argv[1:]:
    name, v = a.split("=")
    def P(s):
        x, y, h = s.split(","); x, y = float(x), float(y); return x, y, float(h[1:]) if h[0] == "z" else ground(x, y) + float(h)
    if ">" in v:
        e, t = map(P, v.split(">")); d = [t[i] - e[i] for i in range(3)]
        yaw = math.degrees(math.atan2(d[1], d[0])); pitch = -math.degrees(math.atan2(d[2], math.hypot(d[0], d[1])))
    else:
        e, yaw, pitch = P(v), 90, 89
    out.append(f"{name}={e[0] * U:.0f},{e[1] * U:.0f},{e[2] * U:.0f}/{pitch:.1f},{yaw:.1f},0")
sys.exit(subprocess.run([sys.executable, str(ROOT / "tools" / "shoot.py")] + out).returncode)
