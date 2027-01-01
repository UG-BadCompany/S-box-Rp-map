"""What did the models in bake_again.txt lose, and what will the new bake look like? Needs .build/surfaces_whole.txt (surfaces_whole.cs) and .build/opt (far_export.py).
Lists the missing area by building, then puts the whole geometry of the master into geo.bin / geo.json, so that see_through.py shows the state after the next bake.
    python surfaces_whole.py [write]      write = change geo.json (the old one is kept as geo_before.json; far_export.py makes both anew after a bake)"""
import array, collections, json, math, sys
from pathlib import Path
B = Path(__file__).resolve().parents[1] / ".build"; O = B / "opt"; U = 39.37008; sys.stdout.reconfigure(encoding="utf-8")
first = O / "geo_before.json"; geo = json.loads((first if first.exists() else O / "geo.json").read_text()); obj = {o["model"]: o for o in json.loads((O / "far_objects.json").read_text())}; M = {}; cur = None
for l in (B / "surfaces_whole.txt").read_text("utf-8-sig").splitlines():
    if l.startswith("model "): cur = M[l[6:]] = collections.defaultdict(list); mat = None
    elif l.startswith("mat "): mat = l[4:]
    else: cur[mat].append([float(v) for v in l.split()])


def cells(tris, flip=False):
    """area by direction"""
    h = collections.Counter()
    for t in tris:
        a, b, c = t[0:3], t[3:6], t[6:9]
        if flip: b, c = c, b
        e, f = [b[i] - a[i] for i in range(3)], [c[i] - a[i] for i in range(3)]; n = [e[1] * f[2] - e[2] * f[1], e[2] * f[0] - e[0] * f[2], e[0] * f[1] - e[1] * f[0]]; s = math.hypot(*n)
        if s > 1e-6: h[tuple(round(x / s, 1) + 0.0 for x in n)] += s / 2 / U / U
    return h


f = open(O / "geo.bin", "rb"); total = 0; rows = []; vote = collections.Counter(); size = (O / "geo.bin").stat().st_size // 36; new = {}
for m, mats in M.items():
    have = []
    for _, at, n in geo[m]: f.seek(at * 36); a = array.array("f"); a.frombytes(f.read(n * 36)); have += [a[i * 9:i * 9 + 9] for i in range(n)]
    whole = [t for l in mats.values() for t in l]; h = cells(have); w = {k: cells(whole, k) for k in (False, True)}; err = {k: sum(abs(h[d] - w[k][d]) for d in set(h) | set(w[k])) for k in w}; flip = err[True] < err[False]; vote[flip] += 1
    miss = {d: w[flip][d] - h[d] for d in w[flip] if w[flip][d] - h[d] > .02}; rows.append((sum(miss.values()), m, miss)); new[m] = (mats, flip)
print("winding turned:", dict(vote))
for a, m, miss in sorted(rows, reverse=True): o = obj[m]; print(f"{a:7.2f} m2 missing  {o['path']}  at {', '.join(f'{v / U:.0f}' for v in o['ball'][:3])}  facing " + ", ".join(f"{d} {v:.1f}" for d, v in sorted(miss.items(), key=lambda q: -q[1])[:4]))
print("in all", round(sum(r[0] for r in rows), 1), "m2 in", len(rows), "models")
if "write" in sys.argv:
    f.close(); first.exists() or first.write_text(json.dumps(geo)); out = open(O / "geo.bin", "ab")
    for m, (mats, flip) in new.items():
        q = geo[m] = []
        for mat, l in mats.items():
            a = array.array("f"); [a.extend(t if not flip else t[0:3] + t[6:9] + t[3:6]) for t in l]; out.write(a.tobytes()); q.append([mat, size, len(l)]); size += len(l)
    out.close(); (O / "geo.json").write_text(json.dumps(geo)); print("written; now python see_through.py")
