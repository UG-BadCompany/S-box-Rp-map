"""Reads .build/lamp_leaks.txt (written by lamp_leaks.cs): which lamps light other rooms or the outside through walls, floors and ground, and the radius that stops it.
    python lamp_table.py [rows]        prints the table and writes .build/lamp_plan.txt for lamp_fix.cs: id x y z radius new-radius factor
The plan: the largest radius at which nothing foreign gets more than LIMIT, as long as the lamp's own room keeps its light; the loss is made up by a brighter lamp (at most BRIGHTER)."""
import collections, json, sys
from pathlib import Path

GLARE = 1.8                 # strongest light (night) at the middle surface of a room
LIMIT, INSIDE = .03, 5      # strength of a foreign patch outside at night (night ambient light is .07); in other rooms, which have lamps, so many times more
KEEP, FAR, BRIGHTER = .75, .50, 1.25      # share of the lamp's own light that must stay in its room, the same for its far surfaces, and the most it may be made brighter
B = Path(__file__).resolve().parents[1] / ".build"
L = [json.loads(l) for l in (B / "lamp_leaks.txt").read_text("utf-8-sig").splitlines() if l.strip()]
fall = lambda d, r: max(0, 1 / max(d, .3) ** 2 - 1 / r ** 2)

for l in L:
    own = sorted(tuple(map(float, q.split())) for q in l["own"]); foreign = [(float(a), float(b) / (INSIDE if o == "in" else 1), c, o + " " + by) for a, b, c, o, by in (q.split(" ", 4) for q in l["leak"])]
    light = lambda r: sum(fall(d, r) * c for d, c in own if d > .5) or 1e-9; far = own[int(len(own) * .8)][0] if own else 0; mid = own[len(own) // 2][0] if own else 0
    k = l["lum"] * l["gain"]; worst = lambda r, f, near=0: max([(k * f * fall(d, r) * c, p, by) for d, c, p, by in foreign if d >= near] or [(0, "", "")]); edge = max(2, mid * 1.3)      # what lies nearer than that no radius can spare
    l["before"], l["where"], l["by"] = worst(l["r"], 1, edge); l["close"] = worst(l["r"], 1)[0]; best = (l["before"], l["r"], 1); l["outdoor"] = l["open"] > 38 or "Street Light" in l["path"]
    if l["before"] > LIMIT and not l["outdoor"] and not l["fitted"] and own:
        for i in range(1, 27):
            r = l["r"] * (1 - i * .025); kept = light(r) / light(l["r"]); f = min(BRIGHTER, 1 / kept)
            if r < 2 or kept < KEEP or fall(far, l["r"]) and fall(far, r) * f / fall(far, l["r"]) < FAR: break
            best = (worst(r, f, edge)[0], r, f)
            if best[0] <= LIMIT: break
    l["after"], l["R"], l["f"] = best; l["glare"] = 1
    if own and not l["outdoor"] and not l["fitted"]:
        q = own[int(len(own) * .6)]; l["glare"] = max(.45, min(1, GLARE * max(q[0], .7) ** 2 / (k * l["f"]))); l["glare"] = l["glare"] if l["glare"] < .9 else 1; l["f"] *= l["glare"]; l["after"] *= l["glare"]

if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    print(len(L), "lamps,", sum(not l["listed"] for l in L), "not in the day and night lists")
    print("lamps under the open sky, left alone:", sum(l["outdoor"] for l in L)); L = [l for l in L if not l["outdoor"]]; g = collections.defaultdict(list)
    for th in (.02, .04, .08, .16, .32): print(f"  foreign patch above {th}: now {sum(l['before'] > th for l in L)}, with the plan {sum(l['after'] > th for l in L)}")
    for l in L: g[l["path"].split("/")[0]].append(l)
    for r, v in sorted(g.items(), key=lambda q: -sum(l["before"] > LIMIT for l in q[1])): print(f"{r:27} lamps {len(v):4}  leaking {sum(l['before'] > LIMIT for l in v):4} > {sum(l['after'] > LIMIT for l in v):4}   worst {max(l['before'] for l in v):.3f} > {max(l['after'] for l in v):.3f}")
    for l in sorted(L, key=lambda l: -l["after"])[:int(sys.argv[1]) if len(sys.argv) > 1 else 40]: print(l["path"][:52], l["kind"], l["x"], l["y"], l["z"], f"r {l['r']} > {l['R']:.1f} x{l['f']:.2f} lum {l['lum']} patch {l['before']:.3f} > {l['after']:.3f} at {l['where']} {l['by'][:44]}")
    (B / "lamp_plan.txt").write_text("\n".join(f"{l['id']} {l['x']} {l['y']} {l['z']} {l['r']:.3f} {l['R']:.3f} {l['f']:.3f}" for l in L if l["R"] < l["r"] - .01 or l["glare"] < 1), "utf-8")
    print("plan:", sum(l["R"] < l["r"] - .01 for l in L), "lamps smaller,", sum(l["glare"] < 1 for l in L), "weaker because their room is small")
