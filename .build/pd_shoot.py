"""local views: name=x,y,z/pitch,yaw  (metres, block coords)"""
import subprocess, sys
a = []
for i in sys.argv[1:]:
    n, v = i.split("="); p, r = v.split("/"); x, y, z = map(float, p.split(","))
    a.append(f"dtp_{n}={(x-392)*39.37:.0f},{(y-80)*39.37:.0f},{z*39.37:.0f}/{r},0")
subprocess.run([sys.executable, "shoot.py", *a], cwd=r"C:\Users\thoma\Desktop\buildrp map\tools")
