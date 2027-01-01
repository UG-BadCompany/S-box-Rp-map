"""Placement rules for indoor props: reads .build/indoor_objs.jsonl, indoor_marks.jsonl and tools/facing.json, writes .build/indoor_hits.jsonl and prints counts.
python indoor_rules.py [root name part] [rule] -> also prints the hits. Rules only find suspects: look before listing them as faults."""
import collections, json, math, sys
from sb import ROOT
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
FACE = json.loads((ROOT / "tools" / "facing.json").read_text("utf-8-sig"))
def load(n): return [json.loads(l) for l in open(ROOT / ".build" / n, encoding="utf-8-sig")]
ALL = load("indoor_objs.jsonl"); M = load("indoor_marks.jsonl"); BOTH = {"cash_register", "satellite_dish"}
def deg(a): return (a + 180) % 360 - 180
def rot(x, y, a): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); return x * c - y * s, x * s + y * c
for o in ALL:
    f = FACE.get(("engine/" if o["m"] in BOTH and not o["kit"] else "") + o["m"], {"front": -90 if o["kit"] else 0, "kind": "none"}); f = dict(f, front=deg(f["front"] if f["front"] is not None else 0)); o["k"] = f["kind"]; o["fr"] = deg(o["r"][1] + f["front"])
    lx, ly = (o["lo"][0] + o["hi"][0]) / 2 * o["s"], (o["lo"][1] + o["hi"][1]) / 2 * o["s"]; dx, dy = rot(lx, ly, o["r"][1]); o["c"] = (o["p"][0] + dx, o["p"][1] + dy)
    o["h"] = ((o["hi"][0] - o["lo"][0]) / 2 * o["s"], (o["hi"][1] - o["lo"][1]) / 2 * o["s"]); o["z0"], o["z1"] = o["wlo"][2], o["whi"][2]; o["root"] = o["path"].split("/")[0]; o["up"] = abs(o["r"][0]) < 10 and abs(o["r"][2]) < 10
    if o.get("side"):
        n = {-90: 0, 0: 1, 90: 2, 180: 3, -180: 3, 270: 0}.get(round(f["front"]), 0); q = o["side"]; o["w"] = {}
        for i, name in enumerate(("front", "left", "back", "right")): a, b = q[(n + i) % 4 * 2], q[(n + i) % 4 * 2 + 1]; o["w"][name] = dict(lo=a[0], hi=b[0], wall=min(a[2], b[2]), wlo=a[2], whi=b[2], on=a[1] if a[0] <= b[0] else b[1], won=a[3] if a[2] <= b[2] else b[3])
I = [o for o in ALL if o["inn"] and o["up"]]; G = collections.defaultdict(list)
for o in I: G[(int(o["c"][0] // 4), int(o["c"][1] // 4))].append(o)
def near(o, r, kinds=None, dz=1.6):
    x, y = o["c"]; n = int(r // 4) + 1; out = []
    for i in range(-n, n + 1):
        for j in range(-n, n + 1):
            for q in G.get((int(x // 4) + i, int(y // 4) + j), ()):
                if q is not o and (kinds is None or q["k"] in kinds) and abs(q["z0"] - o["z0"]) < dz: d = gap(o["c"], q); (out.append((d, q)) if d <= r else None)
    return sorted(out, key=lambda t: t[0])
def loc(p, q): return rot(p[0] - q["c"][0], p[1] - q["c"][1], -q["r"][1])  # p in q's own frame
def gap(p, q): u, v = loc(p, q); return math.hypot(max(0, abs(u) - q["h"][0]), max(0, abs(v) - q["h"][1]))
def closest(p, q): u, v = loc(p, q); a = max(-q["h"][0], min(q["h"][0], u)), max(-q["h"][1], min(q["h"][1], v)); x, y = rot(*a, q["r"][1]); return q["c"][0] + x, q["c"][1] + y
def ang(o, p): return abs(deg(math.degrees(math.atan2(p[1] - o["c"][1], p[0] - o["c"][0])) - o["fr"]))  # between o's front and the direction to p
def sat(a, b):  # penetration depth of two standing boxes, metres
    best = 9
    for r in (a["r"][1], b["r"][1]):
        for t in (r, r + 90):
            ux, uy = math.cos(math.radians(t)), math.sin(math.radians(t)); e = 0
            for q in (a, b): x1, y1 = rot(1, 0, q["r"][1]); x2, y2 = rot(0, 1, q["r"][1]); e += q["h"][0] * abs(x1 * ux + y1 * uy) + q["h"][1] * abs(x2 * ux + y2 * uy)
            best = min(best, e - abs((a["c"][0] - b["c"][0]) * ux + (a["c"][1] - b["c"][1]) * uy))
    return best
H = []
def hit(rule, o, more, other=None): H.append(dict(rule=rule, root=o["root"], path=o["path"], m=o["m"], k=o["k"], p=[round(v, 2) for v in o["p"]], yaw=round(o["r"][1]), fr=round(o["fr"]), more=more, other=other and other["m"], op=other and [round(v, 2) for v in other["p"]], oyaw=other and round(other["r"][1])))
BACK = {"cupboard", "toilet", "basin", "cooker", "fridge", "appliance", "wallpiece", "tv", "bed"}; TOP = {"table", "desk", "coffeetable"}
MOB = {"cupboard", "toilet", "basin", "cooker", "fridge", "appliance", "tv", "bed", "sofa", "armchair", "desk", "coffeetable", "nightstand", "table", "bath", "machine", "seat", "stool"}
for o in I:
    k, w = o["k"], o["w"]; m = o["m"]
    if k in BACK and not (k == "appliance" and o["z0"] - 0 and o["floor"] > .5 and k != "wallpiece"):
        b = min(o["back"][i][0] for i in range(5)) if k == "wallpiece" else w["back"]["wall"] if k != "bed" else min(w["back"]["wlo"], w["back"]["whi"]); s = {n: min(w[n]["lo"], w[n]["hi"]) for n in w}
        backd = min(b, s["back"]) if k != "wallpiece" else b; lim = .12 if k == "wallpiece" else .35
        if backd > lim:
            o2 = {n: s[n] for n in ("front", "left", "right") if s[n] < .15}; hit("back-free", o, f"back {backd:.2f} m from anything" + (f"; near: " + ", ".join(f"{n} {v:.2f} {w[n]['on']}" for n, v in o2.items()) if o2 else "; free standing"))
        if k == "wallpiece":
            far = [i for i in range(4) if o["back"][i][0] - b > .06]
            if far and b < .12: hit("wall-edge", o, f"{len(far)} of 4 corners without wall behind: " + " ".join(f"{q[0]:.2f} {q[1]}" for q in o["back"]))
    if k in ("cupboard", "cooker", "fridge", "basin", "toilet", "machine", "tv", "wallpiece", "till") or m in ("washing_machine", "machine_washer", "machine_dryer"):
        d, on = min((w["front"]["lo"], w["front"]["on"]), (w["front"]["hi"], w["front"]["on"])); need = .5 if k not in ("wallpiece", "till") else .12
        if d < need: hit("front-blocked", o, f"only {d:.2f} m in front, then {on}")
    if k in ("seat", "sofa", "armchair") and not m.startswith("seat_theatre"):
        t = near(o, .75 if k == "seat" else 1.6, TOP); d = min(w["front"]["lo"], w["front"]["hi"]); wl = w["front"]["wall"]
        if k == "seat" and t:
            q = t[0][1]; c = closest(o["c"], q); a = ang(o, c) if t[0][0] > .05 else ang(o, q["c"])
            if a > 60: hit("seat-away", o, f"{a:.0f} deg off the {q['m']} {t[0][0]:.2f} m away", q)
        elif wl < .7: hit("faces-wall", o, f"wall {w['front']['won']} {wl:.2f} m in front")
        elif d < .35 and w["front"]["on"]: hit("faces-thing", o, f"{w['front']['on']} {d:.2f} m in front")
    if k == "stool" and o["floor"] < .2 and not near(o, .9, TOP):
        if min(w[n]["lo"] for n in w) > .8: hit("stool-lost", o, "no counter or table within 0.8 m")
    if k in ("screen", "till"):
        c = [q for q in near(o, 1.7, {"seat", "stool"}, 1.3) if q[1]["z0"] < o["z0"] - .2]
        if c and k == "screen" and m != "computer_drive_unit":
            s = min(c, key=lambda t: math.dist(o["c"], t[1]["c"])); a = ang(o, s[1]["c"])
            if a > 65: hit("screen-away", o, f"{a:.0f} deg off the nearest seat {s[1]['m']} {math.dist(o['c'], s[1]['c']):.2f} m", s[1])
            under = [q for q in I if False]
        if o["down"] > .06 and o["down"] < 5: hit("hangs", o, f"{o['down']:.2f} m above {o['on']}")
    if k == "desk":
        c = near(o, .9, {"seat"}); n = [q for q in c if ang(o, q[1]["c"]) < 75]
        if c and not n: hit("desk-side", o, "chair only on the side without drawers", c[0][1])
        if w["front"]["wall"] < .5: hit("desk-wall", o, f"sitter's side {w['front']['wall']:.2f} m from {w['front']['won']}")
        if not c: hit("desk-nochair", o, "no chair")
    if k == "tv":
        s = [q for q in near(o, 6, {"sofa", "armchair", "bed", "seat"}, .9) if q[1]["root"] == o["root"]]
        if s:
            a = min(ang(o, q[1]["c"]) for q in s);
            if a > 55: hit("tv-away", o, f"{a:.0f} deg off every seat; nearest {s[0][1]['m']} {s[0][0]:.1f} m", s[0][1])
    if k == "nightstand" and m.startswith("nightstand"):
        b = near(o, .8, {"bed"})
        if not b: hit("nightstand-lost", o, "no bed within 0.8 m")
        else:
            q = b[0][1]; u, v = loc(o["c"], q); v = v if q["kit"] else -u
            if v < .3: hit("nightstand-foot", o, f"stands {v:.2f} m from the bed's middle, not at the head", q)
    if k == "bed" and o["kit"] and w["back"]["wall"] > .3 and min(w["left"]["wall"], w["right"]["wall"], w["front"]["wall"]) < .3: hit("bed-turned", o, f"head {w['back']['wall']:.2f} m off the wall, foot {w['front']['wall']:.2f}")
    if k == "bed" and max(min(w["left"]["lo"], w["left"]["hi"]), min(w["right"]["lo"], w["right"]["hi"])) < .45: hit("bed-noaccess", o, f"left {w['left']['lo']:.2f} {w['left']['on']}, right {w['right']['lo']:.2f} {w['right']['on']}")
    if m.startswith(("lamp_table", "light_table", "desk_lamp", "lamp_desk", "telephone", "monitor_flat", "monitor_tube", "laptop", "keyboard", "desk_papers", "microwave", "toaster", "cash_register")) and o["floor"] < .12 and o["z0"] - min([q["z0"] - max(0, min(q["floor"], 3)) for d, q in near(o, 3.5, MOB | {"door"}, 1.6)] or [o["z0"] - 1]) < .2: hit("on-floor", o, f"stands on the floor ({o['on']})")
    if (m.startswith(("lamp_table", "light_table", "desk_lamp", "lamp_desk", "telephone", "desk_papers", "microwave", "toaster", "stock_"))) and .06 < o["down"] < 5: hit("hangs", o, f"{o['down']:.2f} m above {o['on']}")
    if k in MOB and o["floor"] < .3 or k in ("cupboard", "sofa"):
        for n in w:
            if w[n]["wall"] < -.10 and w[n]["wall"] > -min(o["h"]) * 1.9: hit("in-wall", o, f"{n} side {-w[n]['wall']:.2f} m into {w[n]['won']}")
    if k == "curtain" and not m.startswith("curtain_ward"):
        if o["back"][4][0] < .12 and not any(t in (o["back"][4][1] or "").lower() for t in ("glass", "blind", "window", "pane")): hit("curtain-wall", o, f"solid {o['back'][4][1]} {o['back'][4][0]:.2f} m behind its middle")
    if o.get("cut") and k not in ("door", "lamp", "plant", "rug", "curtain", "bath"): hit("cut", o, o["cut"])
    if k == "rug" and min(w[n]["wall"] for n in w) < -.08: hit("rug-wall", o, " ".join(f"{n} {w[n]['wall']:.2f} {w[n]['won']}" for n in w))
    b5 = [q[0] for q in o["back"]]; hc = (o["z0"] + o["z1"]) / 2 - (o["z0"] - max(o["floor"], 0)); room = lambda a, b: a["root"] == b["root"] and a["path"].split("/")[1:2] == b["path"].split("/")[1:2]
    if k in ("cupboard", "fridge") and o["z1"] - o["z0"] > 1.4 and min(b5[0], b5[1]) < .3 and (b5[2] > b5[0] + .35 or b5[3] > b5[1] + .35 or any("glass" in (o["back"][i][1] or "") for i in (2, 3))): hit("window-behind", o, "upper half stands in front of an opening: " + " ".join(f"{q[0]:.2f} {q[1]}" for q in o["back"]))
    if k == "wallpiece" and o["floor"] < 6:
        lo, hi = (.05, 1.1) if m == "radiator" else (.25, 1.75) if "extinguisher" in m else (1.2, 2.3) if m.startswith(("picture", "mirror")) else (.5, 5)
        if not lo <= hc <= hi: hit("height", o, f"middle {hc:.2f} m above the floor")
    if k in ("sofa", "armchair"):
        t = [q for d, q in near(o, 3.2, {"coffeetable", "tv", "sofa", "armchair", "machine", "cooker"}) if room(o, q)]; a = [ang(o, q["c"]) for q in t if q["k"] in ("coffeetable", "tv")]
        if a and min(a) > 60: hit("group-away", o, f"coffee table or television {min(a):.0f} deg off its front")
        elif not t: hit("lonely", o, "no table, television or second seat within 3.2 m")
    if k == "table" and o["floor"] < .15 and o["z1"] - o["z0"] > .6 and max(o["h"]) > .35 and not near(o, .9, {"seat", "stool"}): hit("table-bare", o, "no seat")
    if k == "seat" and o["floor"] < .2 and not m.startswith(("seat_", "pew", "bench", "old_bench", "timber_park", "booth", "kickstool")) and not near(o, 1.0, TOP) and min(w[n]["wall"] for n in w) > .6 and not near(o, 1.3, {"seat", "bed", "machine", "screen"}): hit("seat-lonely", o, "in the open, nothing within a metre")
    if k == "stool" and o["floor"] < .2 and w["front"]["wall"] > .8 and min(w[n]["wall"] for n in w) < .45: hit("stool-turned", o, "counter at " + min(w, key=lambda n: w[n]["wall"]) + ", not in front")
seen = set()
for o in I:
    if o["k"] not in MOB: continue
    for d, q in near(o, 1.6, MOB):
        key = tuple(sorted((o["i"], q["i"])))
        if key in seen: continue
        seen.add(key); pen = sat(o, q); zz = min(o["z1"], q["z1"]) - max(o["z0"], q["z0"])
        if pen < .08 or zz < .08: continue
        ks = {o["k"], q["k"]}
        if ks & {"seat", "stool", "armchair"} and ks & {"table", "desk", "coffeetable", "machine"} and pen < .45: continue
        hit("overlap", o, f"{pen:.2f} m inside {q['m']} (height shared {zz:.2f})", q)
for d in M:
    if d["k"] != "door": continue
    cx, cy, cz = d["c"]; sx, sy, sz = d["s"]
    if sz < 1.6 or max(sx, sy) > 1.6: continue
    for j in range(-1, 2):
        for i in range(-1, 2):
            for q in G.get((int(cx // 4) + i, int(cy // 4) + j), ()):
                if q["k"] in ("rug", "lamp", "door", "curtain", "wallpiece", "plant") and not (q["k"] == "plant" and q["kit"]) or q["z0"] > cz + .6 or q["z1"] < cz - .8 or q["z1"] - q["z0"] < .12: continue
                n = (0, 1) if sx > sy else (1, 0)
                for sgn in (1, -1):
                    for off in (.35, .7):
                        if gap((cx + n[0] * sgn * off, cy + n[1] * sgn * off), q) < .12: hit("door-front", q, f"{off:.2f} m in front of the door at {cx:.2f},{cy:.2f}"); break
                    else: continue
                    break
if __name__ == "__main__":
    u = []; ks = set()
    for h in H:
        k = (h["rule"], h["path"], tuple(h["p"]), h["more"][:20])
        if k not in ks: ks.add(k); u.append(h)
    with open(ROOT / ".build" / "indoor_hits.jsonl", "w", encoding="utf-8") as f: f.writelines(json.dumps(h) + "\n" for h in u)
    a = sys.argv[1] if len(sys.argv) > 1 else ""; r = sys.argv[2] if len(sys.argv) > 2 else ""
    c = collections.Counter((h["root"], h["rule"]) for h in u); rules = sorted({h["rule"] for h in u}); print(len(I), "props;", len(u), "suspects;", collections.Counter(h["rule"] for h in u))
    if not a:
        for root in sorted({h["root"] for h in u}): print(f"{root:26s}", " ".join(f"{q}:{c[(root, q)]}" for q in rules if c[(root, q)]))
    else:
        for h in sorted(u, key=lambda h: (h["root"], h["rule"], h["m"], h["p"])):
            if a in h["root"] and (not r or r == h["rule"]): print(f"{h['rule']:13s} {'/'.join(h['path'].split('/')[1:-1])[:44]:44s} {h['m']:24s} {h['p']} y{h['yaw']} f{h['fr']} | {h['more']}" + (f" [{h['other']} {h['op']} y{h['oyaw']}]" if h["other"] else ""))
