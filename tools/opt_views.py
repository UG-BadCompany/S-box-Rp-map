"""Estimate, from files, of what each fixed viewpoint has to draw: parts (object x material) and triangles at the level the renderer would pick.
    python opt_views.py [px width, default 1920] [low]        (opt_scene.py and opt_inventory.py first)
Uses the renderer's own rules: view cone, size cull (r.sizecull .25 %, low preset .5 %), level choice (gpu_driven_cull.slangh; low preset x .5).
NOT in it: occlusion, terrain, clutter plants, shadows, levels the engine makes itself for models without levels. So it compares plans, it is no frame rate.
Plans, each on top of the one before: now = files as they are. dot = kit models get a last level that works (far_patch.py kit: one tiny triangle, shorter distances for
pieces that stand only indoors). far = shells for the structure (far_build.py, far_patch.py pieces). zero = the same if the last level can hold nothing at all
(variant "hidden", not proved). script = the zone script also hides engine props in closed rooms beyond 60 m (extra)."""
import collections, json, math, re, sys
from pathlib import Path
from opt_count import draw, L, M, R, O, U
PX = int(sys.argv[1]) if len(sys.argv) > 1 else 1920; LOW = "low" in sys.argv; FOV = 80; T = math.tan(math.radians(FOV / 2)); CULL = (.005 if LOW else .0025) * T; BIAS = .5 if LOW else 1.0
sys.path.insert(0, str(R / "tools"))
VIEWS = {   # x,y,z/pitch,yaw,roll in inches, as perf_views.py; the last ones are new (task: tower, woods, air, whole map)
    "Union Square": "-7300,-6200,1770/0,200,0", "Civic Avenue": "-13000,-14800,1770/-5,90,0", "Foundry St bank": "-13050,-6700,1770/-10,-48,0", "Apartments": "-16300,-12600,1770/-5,-160,0", "Tower roof": "-9900,-8200,5000/12,150,0",
    "City overview": "-13000,-21500,12500/42,90,0", "Foundry yard": "17900,-4300,1510/0,118,0", "Port approach": "6880,-33700,560/2,-95,0", "Town Beach": "-1575,-38976,453/0,150,0", "Strand Street": "-6890,-34646,622/0,0,0",
    "Pier": "-5512,-41732,630/0,90,0", "Sable Cove": "36024,-44291,433/0,80,0", "Sable Heights": "39370,-33465,2739/0,180,0", "Birch Road": "-30827,17913,3020/0,180,0", "Harlan village": "0,32480,3901/0,90,0",
    "Blackpine forest": "-5512,-22047,3008/0,-60,0", "Lake cabins": "40787,28937,4990/0,150,0", "Foundry Works": "17323,-8583,1498/0,190,0", "Bank tower inside": "-11417,-7300,3150/0,20,0", "Air 150 m over city": "-10900,-14200,7600/30,60,0", "Air whole map": "-39000,-47000,24000/25,45,0"}


def rot(q, v):
    x, y, z, w = q; vx, vy, vz = v; tx, ty, tz = 2 * (y * vz - z * vy), 2 * (z * vx - x * vz), 2 * (x * vy - y * vx); return (vx + w * tx + y * tz - z * ty, vy + w * ty + z * tx - x * tz, vz + w * tz + x * ty - y * tx)


def world(r):
    """Centre and radius of the world box, in inches: what the renderer measures distance and size from."""
    m, q, s = r["m"], r["rot"], r["scale"]; c = [(a + b) / 2 * k for a, b, k in zip(m["mins"], m["maxs"], s)]; h = [(b - a) / 2 * abs(k) for a, b, k in zip(m["mins"], m["maxs"], s)]
    ax = [rot(q, e) for e in ((1, 0, 0), (0, 1, 0), (0, 0, 1))]; e = [sum(abs(ax[i][k]) * h[i] for i in range(3)) for k in range(3)]; w = rot(q, c); return [p + d for p, d in zip(r["pos"], w)], math.sqrt(sum(k * k for k in e))


def level(sw, n, d, scale):
    if n <= 1: return 0
    metric = 50 / (min(1, .5 / max(1, d * T)) * PX * BIAS)
    for i in range(len(sw) - 1, 0, -1):
        if 0 < sw[i] * scale < metric: return i
    return 0


J = lambda n: json.loads((O / n).read_text()) if (O / n).exists() else {}
S = J("open.json"); share = J("indoor_models.json"); cells = {k: v for k, v in J("far/cells.json").items() if "ids" in v}; piece = J("far/pieces.json")
from far_patch import reach, SW, lifts
LIFT = lifts()


def plan(dot=None, structure=False):
    """model -> (levels, switch values) after the change; dot = what the last level costs, (1, 1) or (0, 0)."""
    out = {}
    for p, (lv, sw) in L.items():
        if dot and "/ironvale_kit/" in p:
            m = M[p]; size = max(b - a for a, b in zip(m["mins"], m["maxs"])) / U; n = p.rsplit("/", 1)[1][:-5]; f = 0 if n in LIFT else reach(n, size); real = len([l for l in lv if l != (0, 0) and l != (1, 1)])
            if f:
                lv, sw = lv[:real], sw[:real]
                if sw[-1] * 1.1 > f and real == 3: sw = [0, min(sw[1], f * .6), min(sw[2], f * .8)]
                out[p] = (lv + [dot], sw + [max(f, sw[-1] * 1.05)])
        elif structure and p in piece: out[p] = (lv + [dot], [0, piece[p]])
    return out


def run(plan, shells=False, script=False):
    out = {}; things = draw + ([dict(ball=(v["at"], v["radius"] * U), scale=[1], kind="shells", own=([(0, 0), (v["draws1"], v["far1"])] + ([(v["draws2"], v["far2"])] if v["far2"] else []), [0, v["metres"] * SW] + ([max(v["metres"] * 2.2, 480) * SW] if v["far2"] else []))) for v in cells.values()] if shells else [])
    for name, v in VIEWS.items():
        p, a = ([float(k) for k in q.split(",")] for q in v.split("/")); pt, yw = math.radians(a[0]), math.radians(a[1]); f = (math.cos(pt) * math.cos(yw), math.cos(pt) * math.sin(yw), -math.sin(pt)); l = (-math.sin(yw), math.cos(yw), 0); up = (f[1] * l[2] - f[2] * l[1], f[2] * l[0] - f[0] * l[2], f[0] * l[1] - f[1] * l[0])
        TV = T * 1080 / 1920; ch, cv = 1 / math.hypot(1, T), 1 / math.hypot(1, TV); g = collections.defaultdict(lambda: [0, 0, 0])
        for r in things:
            c, rad = r["ball"]; d = [q - k for q, k in zip(c, p)]; x = sum(i * j for i, j in zip(d, f))
            if x < -rad or (abs(sum(i * j for i, j in zip(d, l))) - x * T) * ch > rad or (abs(sum(i * j for i, j in zip(d, up))) - x * TV) * cv > rad: continue
            dist = math.sqrt(sum(k * k for k in d))
            if dist > rad and rad < CULL * dist: continue
            if script and r["kind"] == "engine props" and S[r["id"]] <= .12 and dist > 60 * U: continue
            lv, sw = r["own"] if "own" in r else plan.get(r["Model"]["Path"]) or L[r["Model"]["Path"]]; i = min(level(sw, len(lv), dist, max(abs(k) for k in r["scale"])), len(lv) - 1); q = g[r["kind"]]
            if lv[i][0]: q[0] += 1; q[1] += lv[i][0]; q[2] += lv[i][1]
        out[name] = {k: tuple(v) for k, v in g.items()}
    return out


for r in draw: r["ball"] = world(r)
if __name__ == "__main__":
    plans = {"now": run({}), "dot": run(plan((1, 1))), "far": run(plan((1, 1), True), True), "zero": run(plan((0, 0), True), True), "script": run(plan((0, 0), True), True, True)}
    print(f"{PX} px, {'low preset' if LOW else 'medium or better'}; parts (thousand triangles)\n{'view':22}" + "".join(f"{p:>16}" for p in plans) + "    now by kind (parts)")
    tot = lambda g: (sum(v[1] for v in g.values()), sum(v[2] for v in g.values()))
    for v in VIEWS: print(f"{v:22}" + "".join(f"{tot(q[v])[0]:8,} ({tot(q[v])[1] // 1000:5,})" for q in plans.values()) + "    " + ", ".join(f"{k} {n[1]}" for k, n in sorted(plans["now"][v].items(), key=lambda t: -t[1][1])))
    for w, n in ((0, "parts, all views"), (1, "triangles")): s = [sum(tot(q[v])[w] for v in VIEWS) for q in plans.values()]; print(f"{n:22}" + "".join(f"{k / s[0]:15.0%} " for k in s))
    (O / f"views_{PX}{'_low' if LOW else ''}.json").write_text(json.dumps(plans))