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
add("coast pier to pavilion", [(-140, -936, 14.2), (-140, -1000, 14.2), (-140, -1060, 14.2), (-140, -1098, 14.2)])
add("coast promenade", [(-182, -937, 14.2), (-150, -937, 14.2), (-112, -936, 14.2), (-108, -931, 14.2), (-98, -931, 14.2), (-62, -933, 14.2), (0, -933, 14.2), (40, -936, 14.2)])
add("coast town steps to sea", [(-62, -934, 14.2), (-62, -939, 14.2), (-62, -946, 12.4), (-60, -975, "g"), (-60, -1000, "g"), (-60, -1025, "g")])
add("coast out of the sea", [(-20, -1025, 8.5), (-20, -1000, 8.5), (-20, -975, "g"), (-20, -950, "g")])
add("coast strand street", [(-175, -880, 14), (-140, -880, 14), (-62, -880, 14), (20, -880, 14)])
add("coast hotel door", [(-159, -934, 14.2), (-159, -929, 14.2), (-159, -924, 14.2)])
add("coast town hall door", [(-137.8, -878, 14.1), (-137.8, -874, 14.2), (-137.8, -870, 14.2)])
# Sable Bay: the path line is read from cove.cs, in stretches short enough for the 60 s limit; then the jetty.
import re
line = re.search(r"var rt = new \(float x, float y\)\[\] \{(.*?)\};", (ROOT / "tools" / "cove.cs").read_text("utf-8-sig"), re.S).group(1)
rt = [(float(a), float(b), "g") for a, b in re.findall(r"\((-?[\d.]+)f, (-?[\d.]+)f\)", line)]
third = len(rt) // 3 + 1
for i in range(0, len(rt) - 1, third):
    add(f"sable bay path {i // third + 1}", rt[max(0, i - 1):i + third])
add("sable bay jetty", [(960, -1184, 10), (960, -1205, 10), (960, -1236, 10)])
add("village street", [(2, 850, "g"), (1, 868, "g"), (-3, 886.5, "g")])
add("beach into lake", [(1034, 735, "g"), (1020, 735, "g"), (1000, 735, "g")])
(B / "walk.txt").write_text("\n".join(lines), "utf-8")
print(len(lines), "routes")
