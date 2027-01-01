"""Outdoor placement rules on .build/place_objects.jsonl (from place_out_export.cs), roads.json and facing.json. place_rules.py [root regex] -> list of suspects, per area in .build/place_rules_<root>.txt"""
import json, math, re, sys, collections, pathlib
R = pathlib.Path(__file__).resolve().parents[1]; B = R / ".build"
F = json.loads((R / "tools" / "facing.json").read_text("utf-8-sig")); F.update(json.loads((B / "place_facing.json").read_text("utf-8")))
O = [json.loads(l) for l in open(B / "place_objects.jsonl", encoding="utf-8-sig")]
OUT = [o for o in O if o["open"] >= 3 and o["g"] > -900 and not re.match(r"light_(panel|downlight|flush|tube|louvre|track|schoolhouse|deep|dome|finned|globe|arms|ring|bowl|saucer|cone|basket|caged|wagon|float|rattan)", o["m"])]
roads = [{k.lower(): v for k, v in r.items()} for r in json.loads((B / "roads.json").read_text("utf-8-sig"))]
G = collections.defaultdict(list)
for r in roads:
    for q in r["pts"]: G[(int(q[0] // 20), int(q[1] // 20))].append((q, r))
def road(p, lim=20):
    """nearest road: distance from the carriageway edge (minus = on it), id, tangent, side (+1 = right of the tangent)"""
    best = None
    for i in (-1, 0, 1):
        for j in (-1, 0, 1):
            for q, r in G.get((int(p[0] // 20) + i, int(p[1] // 20) + j), ()):
                d = math.hypot(q[0] - p[0], q[1] - p[1]) - r["half"]
                if best is None or d < best[0]: best = (d, r, q)
    if not best or best[0] > lim: return None
    d, r, q = best; tx, ty = q[3], q[4]; dx, dy = p[0] - q[0], p[1] - q[1]; off = abs(tx * dy - ty * dx)
    return off - r["half"], r["id"], (tx, ty), 1 if tx * dy - ty * dx < 0 else -1, abs(q[2] - p[2])
def ang(a, b): return abs((a - b + 180) % 360 - 180)
def fr(o):
    f = F.get(o["m"], {}).get("front"); return None if f is None else (o["y"] + f) % 360
def dist(o, k):
    """free distance on side k of the front frame: front back left right (distances were measured in the model's own axes)"""
    f = F.get(o["m"], {}).get("front", 270); order = ["r", "b", "l", "f"]; i = int(round((f or 0) / 90)) % 4; return o[order[(i + {"front": 0, "back": 2, "left": 1, "right": 3}[k]) % 4]]
def near(o, rx, lim, pool=None):
    out = []
    for q in (pool or OUT):
        if q is o or not re.search(rx, q["m"]): continue
        d = math.dist(q["p"][:2], o["p"][:2])
        if d < lim and abs(q["p"][2] - o["p"][2]) < 1.5: out.append((d, q))
    return sorted(out, key=lambda t: t[0])
def bearing(a, b): return math.degrees(math.atan2(b[1] - a[1], b[0] - a[0])) % 360
hits = []
def say(o, rule, txt): hits.append((o["path"].split("/")[0], rule, o["m"], o, txt))
TREE = re.compile(r"oak_tree|weed_tree|tree_oak|palm_"); HEDGE = re.compile(r"hedge|wall|fence|bush", re.I); STREET = re.compile(r"^(lamp_street|bin_|bench_|parking_meter|hydrant|newsbox|phone|postbox|cabinet_|signal|sign_|bus_|rack_|planter|mailbox|telephone|street_|park_bin|star_bin|grit_bin|bollard|picnic|timber_park|old_bench|light_post|lamp_)")
if __name__ == "__main__":
    pat = re.compile(sys.argv[1] if len(sys.argv) > 1 else ".")
    grid = collections.defaultdict(list)
    for o in OUT: grid[(int(o["p"][0] // 5), int(o["p"][1] // 5))].append(o)
    def around(o): i, j = int(o["p"][0] // 5), int(o["p"][1] // 5); return [q for a in (-1, 0, 1) for b in (-1, 0, 1) for q in grid.get((i + a, j + b), ()) if q is not o]
    n = 0; D = [json.loads(l) for l in open(B / "place_doors.jsonl", encoding="utf-8-sig")]
    for o in OUT:
        if not pat.search(o["path"].split("/")[0]): continue
        n += 1; m, k, f = o["m"], F.get(o["m"], {}).get("kind", ""), fr(o); rd = road(o["p"]); A = around(o)
        if k in ("wallpiece",): k = "wall_piece"
        plant = re.match(r"tallgrass|grass_|oak_|weed_|beech|summer|budleja|palm|dune|agave|naupaka|pine|tall_weed|bird_of|crop_|tree_|rock|boulder|metal_fence|chain_link|fence_|gate_|telegraph", m)
        if o["g"] < o["wlo"][2] - .2 and not k == "wall_piece" and not re.match(r"light_wall|signal|sheave|wetsuit|curtain|roof_vent|flag_", m) and dist(o, "back")[0] > .1: say(o, "floating", f"{o['wlo'][2] - o['g']:.2f} m above {o['on']}")
        if rd and rd[0] < -.35 and rd[4] < 3 and not plant and not rd[1].startswith("t_") and not re.match(r"signal_|sign_mast|lamp_street|street_lamp|pavement_|light_fest|wire", m) and o["p"][2] - o["g"] < 2: say(o, "on carriageway", f"{-rd[0]:.1f} m inside {rd[1]}")
        if k == "seat" and f is not None:
            d, on = dist(o, "front"); bd, bon = dist(o, "back")
            tb = [q for q in A if re.match(r"table_|picnic|wooden_table|coffeetable|desk|spread|firebowl|fire_|firepit", q["m"]) and math.dist(q["p"], o["p"]) < 1.7]
            if d < 1.3 and not tb: say(o, "seat faces near thing", f"{d:.2f} m to {on}; behind {bd:.2f} {bon}")
            if tb and re.match(r"chair|bentwood|wooden_chair", m):
                t = min(tb, key=lambda q: math.dist(q["p"], o["p"])); a = ang(f, bearing(o["p"], t["p"]))
                if a > 60: say(o, "chair turned from table", f"{a:.0f} deg off {t['m']}")
        if k == "wall_piece" and f is not None:
            d, on = dist(o, "back"); ff = dist(o, "front")
            if d > .25: say(o, "wall piece without wall", f"back {d:.2f} {on}; front {ff[0]:.2f} {ff[1]}; left {dist(o, 'left')[0]:.2f} right {dist(o, 'right')[0]:.2f}")
        if k in ("machine",) and f is not None:
            d, on = dist(o, "front"); bd, bon = dist(o, "back")
            if d < .75: say(o, "no room in front", f"{d:.2f} m to {on}; back {bd:.2f} {bon}")
            elif rd and -.2 < rd[0] < 3.2 and rd[4] < 2 and re.match(r"phone|postbox|newsbox|cabinet_util|telephone|bus_shelter|parking_paystation|street_cab|mailbox", m):
                tx, ty = rd[2]; s = rd[3]; away = math.degrees(math.atan2(-tx * s, ty * s)) % 360   # from the road into the pavement
                a = ang(f, away)
                if re.match(r"bus_shelter|mailbox", m): a = 180 - a
                if a > 50: say(o, "turned from its walk", f"front {a:.0f} deg from right, {rd[1]} {rd[0]:.1f} m")
        if re.match(r"sign_(stop|speed|dead|no_entry|plate_large)", m) and rd:
            tx, ty = rd[2]; s = rd[3]; want = math.degrees(math.atan2(-ty * s, -tx * s)) % 360; a = ang(f, want)
            if a > 40 or rd[0] < 0 or rd[0] > 4: say(o, "traffic sign", f"{a:.0f} deg from facing the driver on its side of {rd[1]}, {rd[0]:.1f} m from the edge, front {f:.0f}")
        if k == "lamp_arm":
            if rd and rd[0] < 6: tx, ty = rd[2]; s = rd[3]; to = math.degrees(math.atan2(tx * s, -ty * s)) % 360; a = ang(f, to); (a > 30) and say(o, "lamp arm not over road", f"{a:.0f} deg off, {rd[1]} {rd[0]:.1f} m, front {f:.0f}")
            else: say(o, "lamp arm, no road", f"front {f:.0f}")
        if k == "vehicle" and m.startswith("vista_") and rd and rd[0] < 3.5 and rd[4] < 2 and not rd[1].startswith("t_"):
            tx, ty = rd[2]; s = rd[3]; t = math.degrees(math.atan2(ty * s, tx * s)) % 360; a = ang(f, t)
            if a > 12: say(o, "kerb vehicle", f"{a:.0f} deg from the driving direction, {rd[1]} {rd[0]:.1f} m from edge")
        if STREET.match(m):
            for q in A:
                if TREE.match(q["m"]) and math.dist(q["p"][:2], o["p"][:2]) < .9: say(o, "in a tree trunk", f"{q['m']} {math.dist(q['p'][:2], o['p'][:2]):.2f} m"); break
        if not plant:
            for q in A:
                if q["i"] > o["i"] and q["m"] == m and math.dist(q["p"], o["p"]) < .08: say(o, "twice", f"yaw {o['y']} and {q['y']}")
        if k == "bin" and f is not None:
            a, b = dist(o, "front"), dist(o, "back")
            if a[0] < .6 and a[0] + .25 < b[0]: say(o, "bin back to front", f"front {a[0]:.2f} {a[1]}; back {b[0]:.2f}")
            elif min(dist(o, "left")[0], dist(o, "right")[0]) + .3 < b[0] < 7 and b[0] > .6 and min(dist(o, "left")[0], dist(o, "right")[0]) < .5 and not re.search("wheel|bin", dist(o, "left")[1] + dist(o, "right")[1]): say(o, "bin sideways to wall", f"left {dist(o, 'left')} right {dist(o, 'right')} back {b[0]:.2f}")
        if k == "container" and dist(o, "front")[0] < 1.2: say(o, "container doors blocked", f"{dist(o, 'front')[0]:.2f} m to {dist(o, 'front')[1]}; other end {dist(o, 'back')[0]:.2f}")
        if m.startswith("vista_") and f is not None and not any(re.search(r"ollision|body|block$", dist(o, s)[1]) for s in ("front", "back", "left", "right")):
            a, b, l, r = dist(o, "front"), dist(o, "back"), dist(o, "left"), dist(o, "right")
            if min(a[0], b[0], l[0], r[0]) < .12: say(o, "vehicle touches something", f"front {a[0]:.2f} {a[1]}; back {b[0]:.2f} {b[1]}; left {l[0]:.2f} {l[1]}; right {r[0]:.2f} {r[1]}")
            if min(l[0], r[0]) < .45 and max(l[0], r[0]) < .7: say(o, "vehicle doors cannot open", f"left {l[0]:.2f} {l[1]}; right {r[0]:.2f} {r[1]}")
            if a[0] < 1 and b[0] < 1: say(o, "vehicle shut in", f"front {a[0]:.2f} {a[1]}; back {b[0]:.2f} {b[1]}")
        if re.match(r"lamp_|street_lamp|light_post", m):
            for q in A:
                if re.match(r"oak_tree|tree_oak|weed_tree_large|palm_", q["m"]) and math.dist(q["p"][:2], o["p"][:2]) < 2.2: say(o, "lamp in a tree", f"{q['m']} {math.dist(q['p'][:2], o['p'][:2]):.2f} m"); break
        if not plant and k != "wall_piece" and o["whi"][2] - o["wlo"][2] > .3 and not re.match(r"doorframe|wooden_door|metal_door|light_|metaldoor|signal|sign_mast|old_window|corrug|glass|bollard|mat_|lamp_street_arm$", m):
            for d in D:
                if abs(d["p"][0] - o["p"][0]) > 6 or abs(d["p"][1] - o["p"][1]) > 6 or not -1 < d["lo"][2] - o["wlo"][2] < .8 or d["path"].startswith(o["path"]) or o["path"].startswith(d["path"]): continue
                w, e = d["hi"][0] - d["lo"][0], d["hi"][1] - d["lo"][1]; pad = 1.0
                x0, x1, y0, y1 = (d["lo"][0] + .1, d["hi"][0] - .1, d["lo"][1] - pad, d["hi"][1] + pad) if w > e else (d["lo"][0] - pad, d["hi"][0] + pad, d["lo"][1] + .1, d["hi"][1] - .1)
                ix, iy = min(x1, o["whi"][0]) - max(x0, o["wlo"][0]), min(y1, o["whi"][1]) - max(y0, o["wlo"][1])
                if ix > .12 and iy > .12: say(o, "in front of a door", f"door {d['p'][0]:.2f},{d['p'][1]:.2f} {d['path'][-50:]}"); break
        KIND = r"(bench|bin|lamp|chair|picnic|hydrant|bollard|cabinet|sofa|armchair|table)"
        if o["kit"] and re.search(KIND, m) and not re.match(r"light|bollard_guard", m):
            for q in A:
                if not q["kit"] and math.dist(q["p"], o["p"]) < 5 and re.search(KIND, q["m"]) and re.search(KIND, q["m"]).group(1) == re.search(KIND, m).group(1): say(o, "kit and engine piece side by side", f"{q['m']} {math.dist(q['p'], o['p']):.1f} m, {q['p']}"); break
        if not plant and not re.match(r"parasol|awning|light_|tree_grate|stove_pipe|pavement|doorframe|wooden_door|metal_door|mat_|rug|corrug|old_window|cable_tray|books|roof_vent|fender|volley|sheave|fountain", m):
            for q in A:
                if q["i"] <= o["i"] or re.match(r"tallgrass|grass_|summer|parasol|awning|light_|tree_grate|stove_pipe|pavement|doorframe|wooden_door|metal_door|mat_|rug|corrug|old_window|cable_tray|books|roof_vent|fender|volley|sheave|fountain|oak|palm|weed|dune|cabana", q["m"]): continue
                v = [min(o["whi"][i], q["whi"][i]) - max(o["wlo"][i], q["wlo"][i]) for i in range(3)]
                if min(v) <= .05: continue
                va, vb = [(z["whi"][0] - z["wlo"][0]) * (z["whi"][1] - z["wlo"][1]) * (z["whi"][2] - z["wlo"][2]) for z in (o, q)]; sh = v[0] * v[1] * v[2] / max(min(va, vb), 1e-6)
                diag = abs((o["y"] + 45) % 90 - 45) > 15 or abs((q["y"] + 45) % 90 - 45) > 15
                if sh > (.55 if diag else .25): say(o, "two things in one place", f"{q['m']} at {q['p']} yaw {q['y']:.0f}, {sh * 100:.0f} % of the smaller")
        if abs(o["pr"][0]) > 25 or abs(o["pr"][1]) > 25:
            if not plant: say(o, "tilted", f"pitch {o['pr'][0]} roll {o['pr'][1]}")
    print(n, "outdoor props;", len(hits), "suspects"); c = collections.Counter((h[0], h[1]) for h in hits)
    for (a, r), v in sorted(c.items()): print(f"  {a}: {r} {v}")
    by = collections.defaultdict(list)
    for h in hits: by[h[0]].append(h)
    for a, hs in by.items():
        (B / f"place_rules_{a.replace(' ', '_')}.txt").write_text("\n".join(f"{r}\t{m}{':' + o['v'] if o['v'] else ''}\t{o['p'][0]:.2f},{o['p'][1]:.2f},{o['p'][2]:.2f}\tyaw {o['y']:.0f}\t{t}\t{o['path']}" for _, r, m, o, t in sorted(hs, key=lambda h: (h[1], h[2]))), "utf-8")
