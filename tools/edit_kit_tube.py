"""One-off record: the grain runs along poles and bars, not round them (29 Dec 2026). Models pick it up when their kit script runs again."""
from pathlib import Path

p = Path(__file__).resolve().parent / "kit_core.py"; t = p.read_text("utf-8")
a = "        bmesh.ops.recalc_face_normals(bm, faces=bm.faces); self._add(bm, mat, sharp=50)\n"; assert t.count(a) == 1
t = t.replace(a, '''        bmesh.ops.recalc_face_normals(bm, faces=bm.faces); run = pts[-1] - pts[0]; long = sum((q - o).length for o, q in zip(pts, pts[1:])); along = None
        if not closed and run.length > .7 * long:   # grain along a more or less straight bar: u follows it, v goes across
            w = run.normalized(); p1 = w.orthogonal().normalized(); p2 = w.cross(p1)
            along = lambda c, n: (c.dot(w), c.dot(p2) if abs(n.dot(p1)) >= abs(n.dot(p2)) else c.dot(p1)) if abs(n.dot(w)) < .8 else (c.dot(p1), c.dot(p2))
        self._add(bm, mat, uv=along, sharp=50)
''')
p.write_text(t, "utf-8"); print("done")
