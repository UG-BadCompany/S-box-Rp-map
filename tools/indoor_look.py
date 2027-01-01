"""Pictures of single props: python indoor_look.py <tag> "model x y" "x y z~" ... -> docs/shots/pl_i_<tag>_s<n>.png (four to a sheet).
Finds the prop nearest to x y (of that model, if named; optional third number = z), stands on its most open side about 2.6 m away, slightly turned, and looks at it. The label gives the model, its yaw and the camera."""
import math, re, shutil, subprocess, sys
from sb import ROOT, call
tag = sys.argv[1]; args = sys.argv[2:]; sys.argv = sys.argv[:1]
import indoor_rules as R
U = 39.37008; O = ROOT / "docs" / "shots"; V = []
for a in args:
    q = a.split(); m = q.pop(0) if not re.match(r"^-?[\d.]+$", q[0]) else ""; f = list(map(float, q)); c = [o for o in R.I if m in o["m"] and (len(f) < 3 or abs(o["p"][2] - f[2]) < 1)]
    o = min(c, key=lambda o: math.dist(o["p"][:2], f[:2])); side = {"front": 0, "left": 90, "back": 180, "right": -90}; w = {n: min(o["w"][n]["wall"], 4) + (.6 if n == "front" else 0) for n in side}
    n = max(w, key=w.get); d = min(max(o["h"]) + 2.2, max(o["w"][n]["wall"] + (o["h"][1] if n in ("front", "back") else o["h"][0]) - .3, 1.0)); t = math.radians(o["fr"] + side[n] + (22 if o["w"][n]["wall"] > 1.6 else 0)); x, y = o["c"][0] + math.cos(t) * d, o["c"][1] + math.sin(t) * d
    base = o["z0"] - max(0, min(o["floor"], 1.3)); z = base + 1.75; zc = (o["z0"] + o["z1"]) / 2; V.append((x, y, z, math.degrees(math.atan2(o["c"][1] - y, o["c"][0] - x)), math.degrees(math.atan2(z - zc, d)) * .75, f"{o['m']} {o['p'][0]:.1f},{o['p'][1]:.1f},{o['p'][2]:.1f} y{o['r'][1]:.0f} from {n}"))
jobs = []
from indoor_shots import shots
got = shots([(v[0], v[1], v[2], v[4], v[3]) for v in V])
for i, v in enumerate(V):
    if i % 4 == 0: jobs.append([str(O / f"pl_i_{tag}_s{i // 4}.png")])
    if i in got: p = O / f"pl_i_{tag}_{i}.png"; shutil.copyfile(got[i], p); jobs[-1] += [str(p), f"{i}: {v[5]}"]
jobs = [j for j in jobs if len(j) > 1]
J = ROOT / ".build" / f"indoor_job_{tag}.txt"; J.write_text("\n".join("|".join(j) for j in jobs), "utf-8")
print(len(jobs), "sheets", subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", str(ROOT / "tools" / "indoor_sheet.ps1"), str(J)], capture_output=True, text=True).stderr[-300:])
