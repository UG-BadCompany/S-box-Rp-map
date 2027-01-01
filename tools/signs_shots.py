"""Pictures of signs: the camera stands so many metres in front of a text, a little to the side.   python signs_shots.py name=TEXT,metres[,side degrees[,number[,height above the sign in m]]] ...   ("dry" first: only prints)"""
import math, subprocess, sys
from signs_look import load
from sb import ROOT
R = load(); out = []; args = sys.argv[1:]; dry = args[0] == "dry"
for a in args[dry:]:
    name, v = a.split("=", 1); q = v.split(","); d = float(q[1]) * 39.37; side = float(q[2]) if len(q) > 2 else 15; n = int(q[3]) if len(q) > 3 else 0; up = float(q[4]) * 39.37 if len(q) > 4 else 0
    f = [r for r in R if r["text"].replace("\n", " ").startswith(q[0])]
    if not f: print("no text", q[0]); continue
    r = f[n % len(f)]; c, s = math.cos(math.radians(side)), math.sin(math.radians(side)); x = [r["at"][i] + d * (r["front"][i] * c + r["right"][i] * s) for i in range(3)]; x[2] += up; t = [r["at"][i] - x[i] for i in range(3)]
    out.append(f"{name}={x[0]:.0f},{x[1]:.0f},{x[2]:.0f}/{-math.degrees(math.atan2(t[2], math.hypot(t[0], t[1]))):.0f},{math.degrees(math.atan2(t[1], t[0])):.0f},0"); print(len(f), r["root"], out[-1])
if not dry: subprocess.run([sys.executable, str(ROOT / "tools" / "shoot.py")] + out)
