"""python chk_shore.py N   -> N views from 6 m out on the lake towards its shore, all round; prints eye.py arguments (files only)"""
import math, sys
from chk_water import g
n = int(sys.argv[1]); out = []
for k in range(n):
    a = 2 * math.pi * k / n; r = 0
    while g(919 + math.cos(a) * r, 740 + math.sin(a) * r) < 124: r += .5
    r -= 9; x, y = 919 + math.cos(a) * r, 740 + math.sin(a) * r; out.append(f"chk_sh{k:02d}={x:.1f},{y:.1f},{math.degrees(a):.0f},z125.7")
print(" ".join(out), file=sys.stderr)
