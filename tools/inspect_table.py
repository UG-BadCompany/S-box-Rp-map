"""Offline checks on .build/inspect_objects.jsonl (written by inspect_export.cs): duplicates, scales, lamps, text, sounds, strays, hand-built objects."""
import json, sys, math, collections
from pathlib import Path
B = Path(__file__).resolve().parents[1] / ".build"
O = [json.loads(l) for l in open(B / "inspect_objects.jsonl", encoding="utf-8-sig")]
def show(title, rows, n=25):
    print(f"\n## {title}: {len(rows)}")
    for r in rows[:n]: print("  ", r)
def at(o): return "%.1f,%.1f,%.1f" % tuple(o["p"])
what = sys.argv[1:] or ["dup", "lamp", "sound", "stray", "text"]
if "dup" in what:
    d = collections.defaultdict(list)
    for o in O:
        if "model" in o: d[(o["model"]["m"], *[round(v * 50) for v in o["p"]], *[round(v) % 360 for v in o["r"]])].append(o)
        if "light" in o: d[("light", *[round(v * 20) for v in o["p"]])].append(o)
        if "text" in o: d[("text " + str(o["text"]["t"]), *[round(v * 20) for v in o["p"]], round(o["r"][1]))].append(o)
    show("same thing at the same place", [f"{len(v)}x {k[0]} {v[0]['path']} at {at(v[0])}" for k, v in d.items() if len(v) > 1])
    d = collections.defaultdict(list)
    for o in O:
        if "model" in o: d[(o["model"]["m"], *[round(v * 10) for v in o["p"]])].append(o)
    show("same model within 10 cm, other angle", [f"{len(v)}x {k[0]} {v[0]['path']} at {at(v[0])} yaw {[q['r'][1] for q in v]}" for k, v in d.items() if len(v) > 1 and len({round(q['r'][1]) for q in v}) > 1], 40)
if "stray" in what:
    show("models without collision whose model has physics", [f"{c}x {k}" for k, c in collections.Counter((o["root"], o["n"]) for o in O if "model" in o and o["model"]["phys"] and "mcol" not in o and "bcol" not in o and "ccol" not in o).most_common()], 45)
    show("odd scale", [f"{o['path']} scale {o['s']} at {at(o)}" for o in O if not .5 <= o["s"] <= 2 and "model" in o], 25)
    show("empty objects (no parts, no children)", [f"{c}x {k}" for k, c in collections.Counter((o["root"], o["n"]) for o in O if o["kids"] == 0 and not any(k in o for k in ("mesh","model","light","text","sound","mcol","bcol","ccol","scol","door","other"))).most_common()], 30)
if "lamp" in what:
    L = [o for o in O if "light" in o]; M = [o for o in O if "model" in o]; T = [o for o in O if "mesh" in o]
    import re
    pat = re.compile(r"lamp|light|lantern|sconce|chandel|pendant|bulb|spot|flood|candle|torch|fluoresc|strip|neon", re.I)
    F = [o for o in M if pat.search(o["n"]) or pat.search(o["model"]["m"] or "")]
    G = collections.defaultdict(list)
    for o in L: G[(int(o["p"][0] // 6), int(o["p"][1] // 6))].append(o)
    def nearl(b, r):
        c = [(b[i] + b[i + 3]) / 2 for i in range(3)]; out = 99
        for i in range(-1, 2):
            for j in range(-1, 2):
                for l in G.get((int(c[0] // 6) + i, int(c[1] // 6) + j), ()):
                    q = l["p"]; out = min(out, math.dist([max(b[k], min(q[k], b[k + 3])) for k in range(3)], q))
        return out
    show("light fixture kinds", collections.Counter(o["n"] for o in F).most_common(), 60)
    dark = collections.Counter(); ex = {}
    for o in F:
        if nearl(o["model"]["b"], 3) > 2.5: dark[(o["root"], o["n"])] += 1; ex.setdefault((o["root"], o["n"]), at(o))
    show("fixtures without a light within 2.5 m", [f"{c}x {k} {ex[k]}" for k, c in dark.most_common()], 60)
if "sound" in what:
    show("sound zones", [f"{c}x {k}" for k, c in collections.Counter((o["n"], o["sound"]["sc"], o["sound"]["ty"]) for o in O if "sound" in o).most_common()], 60)
if "text" in what:
    show("texts", [f"{o['root']}|{o['text']['t']!r}" for o in O if "text" in o], 0)
    c = collections.defaultdict(set)
    for o in O:
        if "text" in o: c[o["root"]].add(str(o["text"]["t"]).replace("\n", " / "))
    for k, v in c.items(): print("\n#", k, "\n", " | ".join(sorted(v)))
