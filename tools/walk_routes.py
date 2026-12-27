"""Writes .build/walk.txt for walk_test.cs from the routes the area scripts recorded. All walkers run at the same time, up to 60 s."""
import json
from sb import ROOT

B = ROOT / ".build"
lines = []
load = lambda name: json.loads((B / name).read_text("utf-8-sig"))


def add(name, pts):
    out = [pts[0]]
    for p in pts[1:]:
        if abs(p[0] - out[-1][0]) + abs(p[1] - out[-1][1]) > 1.2 or p is pts[-1]:
            out.append(p)
    lines.append(name + "|" + ";".join(f"{p[0]:.2f},{p[1]:.2f},{p[2] if isinstance(p[2], str) else format(p[2], '.2f')}" for p in out))


for q in load("cave_paths.json"):
    add("cave " + q["name"], q["pts"])
for q in load("mine_paths.json"):
    q = {k.lower(): v for k, v in q.items()}
    if q["walk"]:
        add("mine " + q["id"], q["p"])
for q in load("birch_routes.json")[:6]:
    add("birch " + q["name"], q["pts"])
for r in load("roads.json"):
    if r["id"] in ("t_forest", "t_mine", "t_cove", "t_bowl"):
        add("trail " + r["id"], [p[:2] + ["g"] for p in r["pts"][5:75]])
add("village street", [(2, 850, "g"), (1, 868, "g"), (-3, 886.5, "g")])
add("beach into lake", [(1034, 735, "g"), (1020, 735, "g"), (1000, 735, "g")])
(B / "walk.txt").write_text("\n".join(lines), "utf-8")
print(len(lines), "routes")
