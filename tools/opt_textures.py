"""Texture memory of the play scene, computed from the compiled files (size x format x all smaller copies): what the card holds if every texture is loaded whole.
The engine streams textures (it may hold less): this is the upper bound, not a measurement.   python opt_textures.py"""
import collections, hashlib, json, sys
from pathlib import Path
from opt_count import draw, L, M, R, O, U
A = R / "ironvale_county"; T = json.loads((O / "textures.json").read_text()); V = json.loads((O / "materials.json").read_text()); BPP = {"1": .5, "27": .5, "20": 1, "21": 1, "2": 1, "4": 4, "28": 4}


def mb(t, cap=1 << 20):
    w, h, b = t["w"], t["h"], 0
    while max(w, h) > cap: w, h = max(1, w // 2), max(1, h // 2)
    for _ in range(max(1, t["mips"])): b += max(4, w) * max(4, h) * BPP.get(t["format"], 1); w, h = max(1, w // 2), max(1, h // 2)
    return b / 1048576


mats_of = {p: {d[0] for k in m["meshes"] for d in k["draws"]} | {v for g in m.get("skins", []) for v in g[1]} for p, m in M.items()}
near, uses = {}, collections.Counter()      # material -> objects; biggest object that wears it
for r in draw:
    for v in mats_of[r["Model"]["Path"]]: uses[v] += 1
who = collections.defaultdict(set)
for v, m in V.items():
    for _, t in m.get("textures", []):
        if t in T: who[t].add(v)
if __name__ == "__main__":
    folder = lambda p: "own" if "ironvale" in p else "engine or cloud"; tot = collections.Counter(); cap = collections.Counter()
    for p, t in T.items(): tot[folder(p)] += mb(t); [cap.update({c: mb(t, c)}) for c in (512, 1024, 2048)]
    print("textures", len(T), "MB whole", {k: round(v) for k, v in tot.items()}, "MB with the largest side capped", {k: round(v) for k, v in cap.items()})
    size = collections.Counter((max(t["w"], t["h"])) for t in T.values()); smb = collections.Counter(); [smb.update({max(t["w"], t["h"]): mb(t)}) for t in T.values()]; print("by largest side: count, MB", {k: (size[k], round(smb[k])) for k in sorted(size)})
    slot = collections.Counter(); [slot.update({n: mb(T[t])}) for m in V.values() for n, t in {(a, b) for a, b in m.get("textures", []) if b in T}]; print("by slot (shared ones counted per material)", [(k, round(v)) for k, v in slot.most_common(8)])
    print("\n30 textures that cost most"); [print(f"   {mb(t):5.1f} MB {t['w']}x{t['h']} f{t['format']} objects {sum(uses[v] for v in who[p]):5} materials {len(who[p]):3} {p}") for p, t in sorted(T.items(), key=lambda x: -mb(x[1]))[:30]]
    dup = collections.defaultdict(list)
    for p, t in T.items():
        n = max(64, int(mb(t) * 1048576 * .3)); b = Path(t["file"]).read_bytes(); dup[(t["w"], t["h"], t["format"], hashlib.md5(b[-min(n, len(b) // 2):]).hexdigest())].append(p)
    d = [(sum(mb(T[p]) for p in g[1:]), g) for g in dup.values() if len(g) > 1]; print("\nsame picture under several names:", len(d), "groups,", round(sum(x[0] for x in d), 1), "MB"); [print(f"   {a:5.1f} MB {len(g)}x {g[:3]}") for a, g in sorted(d, reverse=True)[:12]]
    few = [(mb(t), sum(uses[v] for v in who[p]), p) for p, t in T.items()]; print("\nMB in textures worn by 1 object:", round(sum(a for a, u, _ in few if u == 1)), " by 2 to 4:", round(sum(a for a, u, _ in few if 2 <= u <= 4)), " by none (only other colour versions):", round(sum(a for a, u, _ in few if u == 0)))
    by = collections.defaultdict(lambda: [0, 0, set()])
    for p, t in T.items():
        k = tuple(sorted(who[p])); by[k][0] += mb(t)
    rows = [(v[0], sum(uses[m] for m in k), k) for k, v in by.items()]; print("\n30 material groups that hold most memory for few objects (MB, objects, material)"); [print(f"   {a:5.1f} MB {u:5} objects {k[0]} {'+' + str(len(k) - 1) if len(k) > 1 else ''}") for a, u, k in sorted(rows, key=lambda x: -x[0] / (1 + x[1]) ** .5)[:30]]
    used = {Path(t["file"]).resolve() for t in T.values()}; un = [f for d in ("Assets", ".sbox/cloud") for f in (A / d).rglob("*.vtex_c") if f.resolve() not in used]; print("\ncompiled textures on disk that the scene does not use:", len(un), round(sum(f.stat().st_size for f in un) / 1048576), "MB; largest", [(f.stat().st_size >> 20, str(f.relative_to(A))) for f in sorted(un, key=lambda f: -f.stat().st_size)[:15]])
    mm = {str(Path(m["file"]).resolve()) for m in M.values()}; un = [f for f in (A / "Assets" / "models").rglob("*.vmdl_c") if str(f.resolve()) not in mm]; c = collections.Counter(); [c.update({f.parent.name: f.stat().st_size / 1048576}) for f in un]; print("compiled own models the scene does not use:", len(un), round(sum(c.values())), "MB", [(k, round(v)) for k, v in c.most_common(8)])
    print("model file MB in use by folder", collections.Counter({k: round(v) for k, v in sum((collections.Counter({p.split('/')[1] if 'ironvale' in p else 'engine or cloud': m['bytes'] / 1048576}) for p, m in M.items()), collections.Counter()).items()}))
