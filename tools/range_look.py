"""Pictures of the gun range in its own metres: python range_look.py name=u,v,z/pitch,yaw ...
u: metres towards the targets (firing line at 84), v: to the right as seen from the shooters is NEGATIVE v (v grows to the left when looking at the targets... see range.cs), z above the sea, yaw 0 = towards the targets, 90 = towards +v."""
import math, subprocess, sys

A = 195; c, s = math.cos(math.radians(A)), math.sin(math.radians(A)); out = []
for q in sys.argv[1:]:
    name, r = q.split("="); p, t = r.split("/"); u, v, z = map(float, p.split(",")); pitch, yaw = map(float, t.split(","))
    out.append(f"{name}={(-830 + u * c - v * s) * 39.37:.0f},{(-540 + u * s + v * c) * 39.37:.0f},{z * 39.37:.0f}/{pitch:.0f},{(A + yaw) % 360:.0f},0")
sys.exit(subprocess.run([sys.executable, "shoot.py", *out]).returncode)
