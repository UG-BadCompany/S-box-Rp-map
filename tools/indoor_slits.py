"""python indoor_slits.py prepare | show : room places for indoor_slits.cs, and its hits grouped by place."""
import collections, json, re, sys
from sb import ROOT
B = ROOT / ".build"; T = json.loads((B / "indoor_todo.json").read_text("utf-8"))
if sys.argv[1] == "prepare":
    L = [f"{r['id']} {v[0]} {v[1]} {v[2]} {r['z']}" for r in T if r["twin"] is None for v in r["views"][:2]]; (B / "indoor_slit_in.txt").write_text("\n".join(L)); (B / "indoor_slits_at.txt").write_text("0"); print(len(L), "places")
else:
    BOX = {r["id"]: r["box"] for r in T}; g = collections.defaultdict(list)
    for l in open(B / "indoor_slits.txt", encoding="utf-8-sig"):
        f = l.rstrip("\n").split("\t")
        if re.search(r"fence|pale|picket|forest|plank|slat|rail|log|thatch|crate|deck|board|Rock|bars|grille|post|shed w|old\b|grey\b", f[4]): continue
        b = BOX[int(f[0])]; q = [float(c) for c in f[1].split(",")]
        if not (b[0] - .9 <= q[0] <= b[2] + .9 and b[1] - .9 <= q[1] <= b[3] + .9): continue
        p = [float(q) for q in f[1].split(",")]; k = next((k for k in g if abs(k[0] - p[0]) < .15 and abs(k[1] - p[1]) < .15 and abs(k[2] - p[2]) < 2), (p[0], p[1], p[2])); g[k].append((p[2], f))
    by = collections.defaultdict(list)
    for k, v in g.items(): by[v[0][1][4].split("/")[0].replace("between ", "")].append((k, v))
    print(len(g), "places")
    for r, L in sorted(by.items()):
        print("##", r, len(L)); [print("  %.2f,%.2f z %s | %s | %s | %s" % (k[0], k[1], " ".join(sorted({"%.1f" % q[0] for q in v})), v[0][1][2], v[0][1][3], v[0][1][4])) for k, v in sorted(L)[:int(sys.argv[2]) if len(sys.argv) > 2 else 12]]
