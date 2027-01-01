"""Where does a flying player look through a building, because a face is missing or only its back is there? Files only, no editor.
Needs .build/opt/geo.bin, geo.json, far_objects.json, materials.json (far_export.py after a bake).
    python see_through.py            looks (some minutes), then lists       python see_through.py list       lists again
33 directions: straight down, and 70, 45, 30, 15 degrees from 8 sides, a picture point every 10 cm. Writes .build/see_through.tsv (triangles) and .build/see_through.txt (places by building)."""
import collections, json, math, subprocess, sys
from pathlib import Path
R = Path(__file__).resolve().parents[1]; B = R / ".build"; O = B / "opt"; EXE = O / "see_through.exe"; TSV = B / "see_through.tsv"
BELOW = {"Underground Network", "Tunnels", "Caves", "Copperhead Mine", "Elevators"}   # not seen from outside
PX = "0.1"


def both(path):
    try: t = Path(path).read_bytes()
    except OSError: return False
    return b"F_RENDER_BACKFACES" in t


obj = json.loads((O / "far_objects.json").read_text()); geo = json.loads((O / "geo.json").read_text()); mats = json.loads((O / "materials.json").read_text()); two = {m for m, v in mats.items() if both(v["file"])}; draws = []
for o in obj:
    if o["model"] not in geo or o["root"] in BELOW: continue
    for m, at, n in geo[o["model"]]:
        if "decal" in m or "tallgrass" in m or "bed_litter" in m or "overlay" in mats.get(m, {}).get("shader", ""): continue
        kind = 1 if "glass" in m and "opaque" not in m else 2 if m in two or "water" in m else 0
        draws.append((o, m, [at, n, kind, int(o["root"] == "Road Network")] + o["pos"] + o["rot"] + o["scale"]))
if "list" not in sys.argv:
    print("two-sided materials:", sorted(two & {d[1] for d in draws}))
    L = O / "_see_draws.txt"; L.write_text("\n".join("\t".join(repr(float(v)) for v in d[2]) for d in draws))
    r = subprocess.run([r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe", "/nologo", "/optimize", "/platform:x64", f"/out:{EXE}", str(Path(__file__).with_suffix(".cs"))], capture_output=True, text=True)
    if r.returncode: raise SystemExit(r.stdout)
    EXE.with_name("see_through.exe.config").write_text('<?xml version="1.0"?><configuration><runtime><gcAllowVeryLargeObjects enabled="true"/><gcServer enabled="true"/></runtime></configuration>')
    subprocess.run([str(EXE), str(O / "geo.bin"), str(L), str(B / "height.f32"), PX, str(TSV)], check=True)

T = []
for l in TSV.read_text().splitlines():
    v = l.split("\t"); p = [float(x) for x in v[6:15]]; q = [p[0:3], p[3:6], p[6:9]]; a, b, c = q; e, f = [b[i] - a[i] for i in range(3)], [c[i] - a[i] for i in range(3)]; n = [e[1] * f[2] - e[2] * f[1], e[2] * f[0] - e[0] * f[2], e[0] * f[1] - e[1] * f[0]]; s = math.hypot(*n) or 1
    T.append(dict(d=int(v[0]), s=int(v[1]), area=float(v[2]), dirs=int(v[3]), gap=float(v[4]), worst=float(v[5]), p=q, n=[x / s for x in n], at=[float(x) for x in v[15:21]], by=[float(x) for x in v[21:]]))
# join triangles of one building that lie within 30 cm of each other
par = list(range(len(T)))


def top(i):
    while par[i] != i: par[i] = par[par[i]]; i = par[i]
    return i


cell = collections.defaultdict(list)
for i, t in enumerate(T):
    if t["area"] < .02: continue
    lo, hi = t["at"][:3], t["at"][3:]; t["lo"], t["hi"] = lo, hi; root = draws[t["d"]][0]["root"]; size = 4
    for x in range(int(lo[0] // size), int((hi[0] + .3) // size) + 1):
        for y in range(int(lo[1] // size), int((hi[1] + .3) // size) + 1): cell[root, x, y].append(i)
for l in cell.values():
    for a in range(len(l)):
        for b in range(a):
            A, C = T[l[a]], T[l[b]]
            if all(A["lo"][k] - .3 < C["hi"][k] and C["lo"][k] - .3 < A["hi"][k] for k in range(3)): par[top(l[a])] = top(l[b])
G = collections.defaultdict(list)
for i, t in enumerate(T):
    if "lo" in t: G[top(i)].append(t)
rows = []
for g in G.values():
    by = [sum(t["by"][k] for t in g) for k in range(33)]; area = max(by)
    if area < .1: continue
    lo, hi = [min(t["lo"][k] for t in g) for k in range(3)], [max(t["hi"][k] for t in g) for k in range(3)]; m = collections.Counter(); nn = collections.Counter(); beyond = collections.Counter()
    for t in g: m[draws[t["d"]][1].split("/")[-1][:-5]] += t["area"]; nn[tuple(int(round(x)) for x in t["n"])] += t["area"]; beyond["ground" if t["s"] == -1 else "nothing" if t["s"] == -2 else draws[t["s"]][0]["root"] + "/" + draws[t["s"]][1].split("/")[-1][:-5]] += t["area"]
    rows.append((area, draws[g[0]["d"]][0]["root"], lo, hi, sum(b > .05 for b in by), sum(t["gap"] * t["area"] for t in g) / sum(t["area"] for t in g), max(t["worst"] for t in g), m, nn, beyond, len(g), collections.Counter(draws[t["d"]][0]["path"] for t in g).most_common(1)[0][0]))
rows.sort(key=lambda r: -r[0]); per = collections.defaultdict(list)
for r in rows: per[r[1]].append(r)
out = [f"{len(rows)} places of 0.1 m2 and more"]
for name, l in sorted(per.items(), key=lambda q: -sum(r[0] for r in q[1])):
    out.append(f"\n== {name}: {len(l)} places, {sum(r[0] for r in l):.1f} m2")
    for a, _, lo, hi, nd, gap, worst, m, nn, bey, k, path in l: out.append(f"{a:7.2f} m2 | {', '.join(f'{(p + q) / 2:.1f}' for p, q in zip(lo, hi))} | size {' x '.join(f'{q - p:.2f}' for p, q in zip(lo, hi))} | from {nd} of 33 | behind {gap:.1f} m, most {worst:.1f} | {', '.join(x for x, _ in m.most_common(3))} | faces {' '.join(str(x) for x, _ in nn.most_common(3))} | seen instead: {', '.join(x for x, _ in bey.most_common(2))} | {k} triangles | {path}")
(B / "see_through.txt").write_text("\n".join(out), "utf-8"); print("\n".join(o for o in out if o.startswith("\n==") or o.startswith(str(len(rows)))))
