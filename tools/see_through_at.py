"""Details to see_through.py: python see_through_at.py "<part of path>" [min m2]      the planes whose back shows, each with place, size, material, visible area and what lies behind."""
import collections, contextlib, io, sys
arg, least = sys.argv[1], float(sys.argv[2]) if len(sys.argv) > 2 else .15; most = int(sys.argv[3]) if len(sys.argv) > 3 else 40; sys.argv = ["see_through.py", "list"]
with contextlib.redirect_stdout(io.StringIO()): import see_through as S
G = collections.defaultdict(list)
for t in S.T:
    o, m, _ = S.draws[t["d"]]
    if arg not in o["path"] or "lo" not in t: continue
    n = tuple(round(x, 1) + 0 for x in t["n"]); d = round(sum(a * b for a, b in zip(t["n"], t["p"][0])), 1); G[o["path"], m.split("/")[-1][:-5], o["tint"], n, d].append(t)
rows = []
for (path, m, tint, n, d), l in G.items():
    by = [sum(t["by"][k] for t in l) for k in range(33)]; a = max(by)
    if a < least: continue
    lo, hi = [min(t["lo"][k] for t in l) for k in range(3)], [max(t["hi"][k] for t in l) for k in range(3)]; b = collections.Counter()
    for t in l: b["ground" if t["s"] < 0 else S.draws[t["s"]][1].split("/")[-1][:-5]] += t["area"]
    rows.append((a, f"{a:6.2f} m2 n{n} x {lo[0]:.2f}..{hi[0]:.2f} y {lo[1]:.2f}..{hi[1]:.2f} z {lo[2]:.2f}..{hi[2]:.2f} {m} tint {tint[:20]} dirs {sum(x > .05 for x in by)} (top {by[0]:.2f}, 70 {max(by[1:9]):.2f}, 45 {max(by[9:17]):.2f}, 30 {max(by[17:25]):.2f}, 15 {max(by[25:]):.2f}) behind {max(t['worst'] for t in l):.1f} > {b.most_common(1)[0][0]} | {path}"))
for _, r in sorted(rows, reverse=True)[:most]: print(r)
