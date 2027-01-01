"""Texture memory that belongs to one model or one building material alone, against how much of it is really seen.   python opt_rare.py
MB = whole textures that nothing else in the scene uses (upper bound, the engine streams). Shows what a replacement by something already in the map would free."""
import collections, json
from opt_count import draw, M, L, O, U
from opt_textures import T, V, mb, mats_of
geo = json.loads((O / "geo.json").read_text()); use = collections.Counter(r["Model"]["Path"] for r in draw); size = {p: max(b - a for a, b in zip(M[p]["mins"], M[p]["maxs"])) / U for p in use}
struct = {p for p in use if p in geo}; wearer = collections.defaultdict(set)   # texture -> props, or "material" for the structure
for p in use:
    for v in mats_of[p]:
        for _, t in V.get(v, {}).get("textures", []):
            if t in T: wearer[t].add(v if p in struct else p)
own = collections.Counter(); tex = collections.defaultdict(list)
for t, w in wearer.items():
    if len(w) == 1: k = next(iter(w)); own[k] += mb(T[t]); tex[k].append(T[t]["w"])
if __name__ == "__main__":
    tri = collections.Counter(); objs = collections.Counter()
    for r in draw:
        for v, _, n in geo.get(r["Model"]["Path"], []): tri[v] += n; objs[v] += 1
    props = [(mbs, use[p], p) for p, mbs in own.items() if p in use]; mats = [(mbs, tri[v], objs[v], v) for v, mbs in own.items() if v not in use]
    print("props with textures of their own:", len(props), round(sum(p[0] for p in props)), "MB; building materials:", len(mats), round(sum(m[0] for m in mats)), "MB")
    for lim in (1, 2, 3, 5): q = [p for p in props if p[1] <= lim]; print(f"   props used at most {lim} times: {len(q)} models, {round(sum(p[0] for p in q))} MB")
    for lim in (100, 400, 1000): q = [m for m in mats if m[1] <= lim]; print(f"   building materials on at most {lim} triangles: {len(q)}, {round(sum(m[0] for m in q))} MB")
    print("\nprops, best to replace (MB, uses, metres, textures)"); [print(f"   {a:5.1f} {n:4} {size[p]:5.1f} {sorted(tex[p], reverse=True)[:5]} {p}") for a, n, p in sorted(props, key=lambda x: -x[0] / x[1])[:45]]
    print("\nbuilding materials, best to replace (MB, triangles, objects)"); [print(f"   {a:5.1f} {n:6} {o:4} {v}") for a, n, o, v in sorted(mats, key=lambda x: -x[0] / (x[1] + 50))[:40]]
    small = [(a, n, p) for a, n, p in props if size[p] <= .7 and max(tex[p]) >= 2048]; print("\nsmall props (up to 0.7 m) with 2048 pictures:", len(small), round(sum(s[0] for s in small)), "MB", [(round(a, 1), n, p.rsplit('/', 1)[1]) for a, n, p in sorted(small, reverse=True)[:25]])
