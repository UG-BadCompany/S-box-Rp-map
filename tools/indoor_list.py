"""Narrows .build/indoor_rooms.json to rooms people can be in (a prop, a door or a lamp in them) and folds equal floors: python indoor_list.py [building part]
Writes .build/indoor_todo.json (rooms with "twin": id of the equal room one floor up or down that stands for it). Seen marks: .build/indoor_seen.json"""
import collections, json, math, sys
from sb import ROOT
B = ROOT / ".build"; rooms = json.loads((B / "indoor_rooms.json").read_text("utf-8")); M = [json.loads(l) for l in open(B / "indoor_marks.jsonl", encoding="utf-8-sig")]
D = collections.defaultdict(list)
for m in M:
    if m["k"] in ("door", "lamp"): p = m["c"] if m["k"] == "door" else m["p"]; D[(int(p[0] // 10), int(p[1] // 10))].append((m["k"], p))
def inside(r, p, k): b = r["box"]; g = .9 if k == "door" else .3; return b[0] - g <= p[0] <= b[2] + g and b[1] - g <= p[1] <= b[3] + g and (-.3 < p[2] - 1.05 - r["z"] < .5 if k == "door" else .5 < p[2] - r["z"] < r["high"] + .3)
keep = []
for r in rooms:
    b = r["box"]; near = [q for i in range(int(b[0] // 10) - 1, int(b[2] // 10) + 2) for j in range(int(b[1] // 10) - 1, int(b[3] // 10) + 2) for q in D.get((i, j), ())]
    r["doors"] = sum(k == "door" and inside(r, p, k) for k, p in near); r["lamps"] = sum(k == "lamp" and inside(r, p, k) for k, p in near)
    if r["area"] >= 1.5 and r["views"] and (r["props"] or r["doors"] or r["lamps"]): keep.append(r)
keep = [r for r in keep if not (r["area"] < 12 and not r["doors"] and any(.4 < r["z"] - q["z"] < 1.5 and q["box"][0] - .6 <= r["c"][0] <= q["box"][2] + .6 and q["box"][1] - .6 <= r["c"][1] <= q["box"][3] + .6 for q in rooms))]  # counter tops
keep = [r for r in keep if r["doors"] or not r["kinds"] or not all(m.startswith(("curtain", "light_", "plant")) for m, n in r["kinds"])]  # rooms behind upper windows, for show only
first = {}
for r in keep:
    k = (r["own"].split("/")[0], round(r["c"][0]), round(r["c"][1]), round(r["area"] / 3), tuple(sorted(m for m, n in r["kinds"][:4]))); r["twin"] = first.get(k); first.setdefault(k, r["id"])
(B / "indoor_todo.json").write_text(json.dumps(keep), "utf-8"); t = collections.defaultdict(lambda: [0, 0, 0, 0])
for r in keep: q = t[r["own"] if len(sys.argv) > 1 and sys.argv[1] in r["own"] else r["own"].split("/")[0]]; q[0] += 1; q[1] += r["twin"] is not None; q[2] += len(r["views"]) if r["twin"] is None else 0; q[3] += not r["props"]
print(len(keep), "rooms, twins", sum(r["twin"] is not None for r in keep), "views", sum(len(r["views"]) for r in keep if r["twin"] is None))
for k, v in sorted(t.items()): print(f"{k:44s} rooms {v[0]:4d} same as another floor {v[1]:4d} views to take {v[2]:4d} without props {v[3]}")
