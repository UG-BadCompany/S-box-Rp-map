"""Reads the result files of the inspect_*.cs checks.  fights [min m2] [n] | tex [n] | top name x0 x1 y0 y1 (height histogram of reached cells)"""
import sys, glob, re, collections
from pathlib import Path
B = Path(__file__).resolve().parents[1] / ".build"
def files(): return [f for f in glob.glob(str(B / "inspect_faces_*.txt")) if not f.endswith("_at.txt")]
if sys.argv[1] == "fights":
    low, n = float(sys.argv[2]), int(sys.argv[3]); seen = set(); rows = []
    for f in files():
        for l in open(f, encoding="utf-8-sig"):
            if l.startswith("==="): break
            a, c, k, at = l.rstrip("\n").split("\t"); key = (k, at)
            if key in seen: continue
            seen.add(key); rows.append((float(a.split()[0]), c, k, at))
    rows.sort(reverse=True)
    only = sys.argv[4] if len(sys.argv) > 4 else ""
    rows = [r for r in rows if r[0] >= low and re.search(only, r[2])]
    print(len(rows), "groups")
    for a, c, k, at in rows[:n]:
        l, r = k.split("  X  "); lp, rp = l.split("/"), r.split("/"); short = l + " X " + (rp[-1] if lp[:-1] == rp[:-1] else r)
        print(f"{a:.2f} {c} {short} @ {' ; '.join(at.split(' ; ')[:2])}")
if sys.argv[1] == "tex":
    rows = set()
    for f in files():
        on = False
        for l in open(f, encoding="utf-8-sig"):
            if l.startswith("==="): on = True; continue
            if on: rows.add(l.rstrip())
    rows = sorted(rows, key=lambda l: -float(l.split("\t")[2].split()[0]))
    print(len(rows)); print("\n".join(rows[:int(sys.argv[2])]))
if sys.argv[1] == "top":
    x0, x1, y0, y1 = map(float, sys.argv[3:7]); h = collections.defaultdict(list)
    for l in open(B / f"inspect_reach_{sys.argv[2]}.csv", encoding="utf-8-sig"):
        x, y, z = map(float, l.split(","))
        if x0 <= x <= x1 and y0 <= y <= y1: h[round(z * 2) / 2].append((x, y))
    for z in sorted(h): v = h[z]; print(z, len(v), v[0], v[-1])
