"""Numbers of the text census (signs_census.cs): what texts there are, how big, on what. python signs_look.py  -> .build/signs/summary.txt"""
import json, collections
from pathlib import Path

B = Path(__file__).resolve().parents[1] / ".build" / "signs"; C = collections.Counter


def load():
    return [json.loads(l) for l in (B / "census.jsonl").read_text("utf-8-sig").splitlines() if l.strip()]


def inside(x, y, p):
    c = False
    for i in range(len(p)):
        a, b = p[i], p[i - 1]
        if (a[1] > y) != (b[1] > y) and x < (b[0] - a[0]) * (y - a[1]) / (b[1] - a[1]) + a[0]: c = not c
    return c


def faces(r):
    """[(points, normal, material, object, model)] of everything near a text, once."""
    if "_f" in r: return r["_f"]
    out = []
    for q in r["polys"]:
        for m, ps in q["mats"].items():
            for f in ps:
                p = [f[i:i + 3] for i in range(0, len(f), 3)]; n = [0, 0, 0]
                for i in range(len(p)):   # Newell
                    a, b = p[i], p[(i + 1) % len(p)]
                    n[0] += (a[1] - b[1]) * (a[2] + b[2]); n[1] += (a[2] - b[2]) * (a[0] + b[0]); n[2] += (a[0] - b[0]) * (a[1] + b[1])
                l = (n[0] ** 2 + n[1] ** 2 + n[2] ** 2) ** .5
                if l < 1e-4: continue
                out.append((p, [v / l for v in n], m, q["name"], q["model"]))
    r["_f"] = out; return out


def depth(r, x, y):
    """Surfaces met by a line through (x, y), front to back: (depth, nz, material, object, model)."""
    out = []
    for p, n, m, o, k in faces(r):
        if abs(n[2]) < .02 or not inside(x, y, p): continue
        a = p[0]; out.append((round(a[2] - (n[0] * (x - a[0]) + n[1] * (y - a[1])) / n[2], 2), round(n[2], 2), m, o, k))
    return sorted(out, key=lambda t: t[0])


if __name__ == "__main__":
    R = load(); o = open(B / "summary.txt", "w", encoding="utf-8"); say = lambda *a: print(*a, file=o)
    say(len(R))
    for k in ("root", "font", "weight", "hal", "val", "bb", "on", "signed"): say(k, C(r[k] for r in R).most_common(70))
    say("door", sum(1 for r in R if r["door"])); say("lines", C(r["text"].count("\n") for r in R))
    say("flat", C("floor" if abs(r["front"][2]) > .7 else "wall" for r in R))
    say("cap cm", sorted(C(round(r["size"] * .72 * 2.54 / 2) * 2 for r in R).items()))
    for r in R: r["z"] = depth(r, .013, .017)
    first = lambda r: next((z for z in r["z"] if z[0] > -.3), (99, 0, "none", "", ""))
    say("first", C(round(first(r)[0] * 4) / 4 for r in R).most_common(20)); say("mat", C(first(r)[2].split("/")[-1] for r in R).most_common(50))
    say("nz", C(first(r)[1] for r in R).most_common(8)); g = collections.defaultdict(list)
    for r in R: g[r["root"]].append(r)
    for k, v in g.items(): say("##", k, len(v), " ; ".join(f"{t.replace(chr(10), ' / ')}*{n}" if n > 1 else t.replace(chr(10), " / ") for t, n in C(r["text"] for r in v).most_common()))
