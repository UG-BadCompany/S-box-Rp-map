"""Guard rails near trails (roads.json) and painted ground paths (ground_paths.json). Needs .build/rails.txt from rails_check.cs.   python rails_near.py"""
import json, math
from pathlib import Path
T = Path(__file__).resolve().parent; B = T.parent / ".build"
rail = [tuple(map(float, l.split())) for l in (B / "rails.txt").read_text("utf-8-sig").splitlines()]
g = lambda r, k: next(v for a, v in r.items() if a.lower() == k)


def check(name, pts, half):
    d, q, p = min((math.dist(p[:2], q[:2]), q, p) for p in pts for q in rail)
    if d < half + 1.2: print(f"{name}: rail {d:.1f} m from the middle at {q}, half width {half}")


for r in json.loads((B / "roads.json").read_text("utf-8-sig")):
    if g(r, "id").startswith("t_"): check(g(r, "id"), g(r, "pts"), g(r, "half"))
for i, w in enumerate(json.loads((T / "ground_paths.json").read_text("utf-8-sig"))):
    P = []
    for a, b in zip(w["pts"], w["pts"][1:]):
        n = max(1, int(math.dist(a, b) / .5)); P += [[a[0] + (b[0] - a[0]) * k / n, a[1] + (b[1] - a[1]) * k / n] for k in range(n + 1)]
    check(f"path {i} of {w['src']} ({w['m']})", P, w["half"])
