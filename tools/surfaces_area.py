"""Does the game show every surface of the master? Compares the area of each baked, compiled model with the meshes it was made from. Run it after every bake and far_all.py, with the MASTER open:
    python sb.py cs surfaces_area.cs ; python far_export.py ; python blender_run.py surfaces_area.py      (far_export.py: only if the compiled models are newer than .build/opt/geo.json)
Exit code 1 if a model lost more than 0.05 m2. This is how the roof of the farmhouse and 1,800 m2 of roofs, gables and fences had gone missing (30 Dec 2026)."""
import json, sys
import numpy as np
from pathlib import Path
B = Path(__file__).resolve().parents[1] / ".build"; O = B / "opt"; sys.stdout.reconfigure(encoding="utf-8"); G = O / ("geo_before.json" if "before" in sys.argv else "geo.json")
geo = json.loads(G.read_text()); path = {o["model"]: o["path"] for o in json.loads((O / "far_objects.json").read_text())}; a = np.memmap(O / "geo.bin", "<f4", "r"); rows = []; n = skipped = 0
for l in (B / "surfaces_area.txt").read_text("utf-8-sig").splitlines():
    m, area = l.rsplit(" ", 1)
    if m not in geo: skipped += 1; continue
    have = 0.0; n += 1
    for _, at, k in geo[m]: t = np.array(a[at * 9:(at + k) * 9], dtype=np.float64).reshape(-1, 3, 3); have += np.linalg.norm(np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]), axis=1).sum() / 2 / 1550.0031
    if float(area) - have > .05: rows.append((float(area) - have, float(area), path.get(m, "?"), m))
rows.sort(reverse=True); print(n, "models compared,", skipped, "not in the export,", len(rows), "with missing surface,", round(sum(r[0] for r in rows), 1), "m2")
for r in rows[:40]: print(f"{r[0]:8.2f} of {r[1]:8.2f} m2  {r[2]}  {r[3]}")
sys.exit(int(bool(rows)))
