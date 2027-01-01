"""Everything within r metres of a point: python indoor_near.py x y [r] [z] ... offline, from .build/indoor_objs.jsonl"""
import math, sys
a = list(map(float, sys.argv[1:])); sys.argv = sys.argv[:1]
import indoor_rules as R
x, y = a[:2]; r = a[2] if len(a) > 2 else 2
for o in sorted(R.ALL, key=lambda o: math.dist(o["c"], (x, y))):
    d = math.dist(o["c"], (x, y))
    if d > r: break
    if len(a) > 3 and abs(o["z0"] - a[3]) > 1.8: continue
    print(f"{d:4.1f} {o['m']:24s} {o['v'] or '':8s} {o['p'][0]:.2f},{o['p'][1]:.2f},{o['p'][2]:.2f} yaw {o['r'][1]:.0f} front {o['fr']:.0f} half {o['h'][0]:.2f}x{o['h'][1]:.2f} z {o['z0']:.2f}..{o['z1']:.2f} " + (" ".join(f"{n[0]}{v['lo']:.2f}/{v['wall']:.2f}" for n, v in o["w"].items()) if o.get("w") else "") + "  " + "/".join(o["path"].split("/")[1:2]))
