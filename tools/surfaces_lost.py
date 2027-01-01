"""Did the baked models lose faces on the way? Files only, no editor.
Every corner in a baked model text belongs to a face. A corner that no face uses is the trace of a lost one: that is how the roof of the farmhouse went missing (30 Dec 2026:
far_patch.py merge skipped every face of five corners and more, because the engine writes those over several lines).
    python surfaces_lost.py            all baked models that the last bake uses; writes .build/surfaces_lost.json; exit code 1 if anything is missing"""
import collections, json, re, sys
from pathlib import Path
R = Path(__file__).resolve().parents[1]; A = R / "ironvale_county" / "Assets"; NUM = r"(-?[\d.]+(?:[eE][-+]?\d+)?)"
VERTS = re.compile(r"vertices =\s*\[([\d,\s]+)\]"); VEC = re.compile(rf"\[\s*{NUM},\s*{NUM},\s*{NUM},?\s*\]")


def parts(t):
    a = [m.start() for m in re.finditer(r'_class = "RenderPrimitiveMesh"', t)]
    for i, s in enumerate(a):
        q = t[s:a[i + 1] if i + 1 < len(a) else len(t)]; j, k = q.index("position_3d"), q.index("face_vertices_stream_data"); f = re.search(r"\bfaces =", q[k:])
        yield [tuple(map(float, v)) for v in VEC.findall(q[j:k])], [[int(x) for x in v.split(",") if x.strip()] for v in VERTS.findall(q[k + f.start():])]


def lost(t):
    """(corners, corners without a face, faces, largest box of a run of lost corners in metres, its middle in model space)"""
    n = no = nf = 0; best = (0, None)
    for p, f in parts(t):
        used = {v for x in f for v in x}; n += len(p); nf += len(f); free = [i for i in range(len(p)) if i not in used]; no += len(free); run = []
        for i in free + [None]:
            if run and (i is None or i != run[-1] + 1):
                q = [p[r] for r in run]; d = [max(v[e] for v in q) - min(v[e] for v in q) for e in range(3)]; s = max(d) / 39.37
                if s > best[0]: best = (s, [sum(v[e] for v in q) / len(q) for e in range(3)])
                run = []
            if i is not None: run.append(i)
    return n, no, nf, best


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8"); use = collections.defaultdict(list)
    for o in json.loads((R / ".build" / "opt" / "far_objects.json").read_text()):
        if o["model"].startswith("models/ironvale/") and o["model"].split("/")[2] not in ("palms", "letters", "lettering"): use[o["model"]].append(o)
    rows, by = [], collections.defaultdict(lambda: [0, 0, 0])
    for m, objs in use.items():
        p = A / m
        if not p.exists(): print("no source", m); continue
        n, no, nf, (size, mid) = lost(p.read_text("utf-8")); b = by[objs[0]["root"]]; b[0] += 1
        if no: b[1] += 1; b[2] += no; o = objs[0]; rows.append(dict(model=m, root=o["root"], path=o["path"], lost=no, corners=n, size=round(size, 2), at=[round((mid[e] + o["pos"][e]) / 39.37, 1) for e in range(3)]))
    rows.sort(key=lambda r: -r["size"]); (R / ".build" / "surfaces_lost.json").write_text(json.dumps(rows))
    print(len(use), "baked models,", len(rows), "with lost corners,", sum(r["lost"] for r in rows), "corners")
    for k, v in sorted(by.items(), key=lambda q: -q[1][2]):
        if v[1]: print(f"   {k:28} {v[1]:4} of {v[0]:4} models, {v[2]:6} corners")
    for r in rows[:25]: print(f"   {r['size']:6} m at {r['at']} {r['path']} {r['model'].split('/')[-1]}")
    sys.exit(bool(rows))
