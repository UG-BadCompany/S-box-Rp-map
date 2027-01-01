"""Looks through the baked models in use for faces with the engine's placeholder material (materials/dev, default, error) or none at all. Read only, no editor.
    python find_untextured.py        -> .build/untextured.txt, with place in metres and size"""
import json, re
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path
R = Path(__file__).resolve().parents[1]; A = R / "ironvale_county" / "Assets"; N = r"-?[\d.]+(?:[eE][-+]?\d+)?"; BAD = re.compile(r"materials/dev/|materials/default|error|reflectivity", re.I)


def one(m):
    p = A / m; out = []
    if not p.exists(): return m, out
    t = p.read_text("utf-8")
    if not BAD.search(t): return m, out
    a = [x.start() for x in re.finditer('_class = "RenderPrimitiveMesh"', t)]
    for i, s in enumerate(a):
        q = t[s:a[i + 1] if i + 1 < len(a) else len(t)]
        if 'name = "gone"' in q[:80]: continue
        j, k = q.index("position_3d"), q.index("face_vertices_stream_data"); g0 = q.index("face_groups", k); f0 = q.index("faces =", g0); groups = re.findall(r'"([^"]+)"', q[g0:f0]); v = [tuple(map(float, x)) for x in re.findall(rf"\[\s*({N}),\s*({N}),\s*({N})\s*\]", q[j:k])]
        for g, ids in re.findall(r"group_index = (\d+)\s*vertices =\s*\[([\d,\s]+)\]", q[f0:]):
            if int(g) < len(groups) and BAD.search(groups[int(g)]):
                c = [v[int(x)] for x in ids.replace(",", " ").split()]; lo = [min(p[d] for p in c) for d in range(3)]; hi = [max(p[d] for p in c) for d in range(3)]; out.append((groups[int(g)], lo, hi))
    return m, out


if __name__ == "__main__":
    s = json.loads((A / "scenes" / "ironvale_play.scene").read_text("utf-8")); used = {}

    def walk(o, base, path):
        x = [float(q) for q in str(o.get("Position", "0,0,0")).split(",")]; at = [b + p for b, p in zip(base, x)]; here = path + "/" + o.get("Name", "")   # baked parts carry no rotation of their own
        for c in o.get("Components") or []:
            mo = c.get("Model"); mo = mo.get("Path") or "" if isinstance(mo, dict) else str(mo)
            if str(c.get("__type", "")).endswith("ModelRenderer") and "models/ironvale/" in mo: used.setdefault(mo, []).append((at, here))
        for c in o.get("Children") or []: walk(c, at, here)
    for o in s["GameObjects"]: walk(o, [0, 0, 0], "")
    rows = []
    with ProcessPoolExecutor(6) as pool:
        for m, faces in pool.map(one, sorted(used), chunksize=40):
            for mat, lo, hi in faces:
                for at, path in used[m]: rows.append((max((hi[d] - lo[d]) / 39.37 for d in range(3)), f"{path[1:]}  at {', '.join(f'{(at[d] + (lo[d] + hi[d]) / 2) / 39.37:.1f}' for d in range(3))} m, size {' x '.join(f'{(hi[d] - lo[d]) / 39.37:.2f}' for d in range(3))}, {mat}, {m}"))
    rows.sort(reverse=True); (R / ".build" / "untextured.txt").write_text("\n".join(r for _, r in rows), "utf-8"); print(len(used), "models,", len(rows), "faces without a real material"); print("\n".join(r for _, r in rows[:25]))
