"""Looks at every indoor prop of an area: python indoor_tour.py <tag> plan "<root name>" [x0 x1 y0 y1] -> plans the views (indoor_tour.cs) and saves .build/indoor_views_<tag>.txt;
python indoor_tour.py <tag> shoot [first last] -> renders them, four to a sheet: docs/shots/pl_i_<tag>_s<n>.png, single pictures pl_i_<tag>_<view>.png;
python indoor_tour.py <tag> list <view> [<view> ...] -> props in a view from left to right with their place in the picture (px of 1280)."""
import json, math, re, shutil, subprocess, sys
from pathlib import Path
from sb import ROOT, call
U = 39.37008; B = ROOT / ".build"; OUT = ROOT / "docs" / "shots"; tag, what = sys.argv[1:3]; V = B / f"indoor_views_{tag}.txt"; HALF = math.tan(math.radians(38.3))
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
def objs(): return [json.loads(l) for l in open(B / "indoor_objs.jsonl", encoding="utf-8-sig")]
A = dict(police="Downtown Police", medical="Downtown Medical", civic="Downtown Civic", hotel="Downtown Hotel", finance="Downtown Finance", retail="Downtown Retail", halls="Downtown Halls", district="Downtown District", apts="Downtown Apartments", town="Harbour Town", row="Harbour Row",
         surf="Surfside", cove="Sable Cove", heights="Sable Heights", alder="Alder Court", fern="Fernhollow", birch="Birch Road", village="Harlan Village", flats="Harlan Flats", eastw="Works East", indus="Industrial District", foundry="Foundry Works", port="Port Sable",
         lake="Corrow Lake", high="Corrow Highlands", hidden="Hidden Places", under="Underground Network", bad="Badlands", mine="Copperhead Mine", caves="Caves", quarry="Kessler Quarry", beach="Town Beach", camp="Beach Campground")
def targets(tag, root):
    import indoor_rules as R
    skip = ("door", "lamp", "plant", "rug", "curtain"); lines = []
    for o in R.I:
        if root not in o["root"] or not (o["k"] not in skip or o["kit"] and o["m"].startswith(("lamp_", "plant_", "light_table", "light_floor"))): continue
        f = min([o["z0"] - max(o["floor"], 0)] + [q["z0"] - max(q["floor"], 0) for d, q in R.near(o, 2.5, None, 1.8) if q["k"] not in skip and q["z0"] - q["floor"] > o["z0"] - 2.2]); lines.append(f"{o['i']} {o['c'][0]:.2f} {o['c'][1]:.2f} {(o['z0'] + o['z1']) / 2:.2f} {f:.2f}")
    (B / f"indoor_targets_{tag}.txt").write_text("\n".join(lines))
if what == "plan":
    sys.argv = sys.argv[:1]; tags = list(A) if tag == "all" else tag.split(",")
    for t in tags: targets(t, A[t])
    (B / "indoor_tags.txt").write_text(" ".join(tags)); r = subprocess.run([sys.executable, "sb.py", "cs", "indoor_tour.cs"], cwd=ROOT / "tools", capture_output=True, text=True); print(r.stdout[-6000:], r.stderr[-500:])
    print({t: (len(L), sum(int(l.split()[4]) >= 3 for l in L)) for t in tags for L in [(B / f"indoor_views_{t}.txt").read_text().splitlines()]})
elif what == "shoot":  # shoot 3 7 12 ... = these views, at most 8
    L = V.read_text().splitlines(); jobs = []; ids = list(map(int, sys.argv[3:]))
    from indoor_shots import shots
    vs = [(i, *map(float, L[i].split()[:4])) for i in ids]; got = shots([(x, y, z, 12, w) for i, x, y, z, w in vs])
    for k, (i, x, y, z, w) in enumerate(vs):
        if k % 4 == 0: j = [str(OUT / f"pl_i_{tag}_v{i}.png")]
        if k in got: p = OUT / f"pl_i_{tag}_{i}.png"; shutil.copyfile(got[k], p); j += [str(p), f"{tag} {i}: {x:.1f},{y:.1f},{z:.1f} yaw {w:.0f}"]
        if (k % 4 == 3 or k == len(vs) - 1) and len(j) > 1: jobs.append("|".join(j))
    J = B / f"indoor_job_{tag}.txt"; J.write_text("\n".join(jobs), "utf-8"); r = subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", str(ROOT / "tools" / "indoor_sheet.ps1"), str(J)], capture_output=True, text=True); print(len(jobs), "sheets of", tag, r.stdout[-300:], r.stderr[-300:])
elif what == "list":
    import indoor_rules as R
    L = V.read_text().splitlines()
    for i in map(int, sys.argv[3:]):
        x, y, z, yaw = map(float, L[i].split()[:4]); print(f"## view {i}: {x} {y} {z} yaw {yaw:.0f}"); rows = []
        for o in R.I:
            dx, dy = R.rot(o["c"][0] - x, o["c"][1] - y, -yaw)
            if o["k"] in ("door", "lamp") and not o["m"].startswith(("lamp_", "light_table", "light_floor")) or dx < .4 or dx > 8 or abs(dy / dx) > HALF: continue
            zc = (o["z0"] + o["z1"]) / 2 - z
            if abs(zc) > 2.2: continue
            c, s = math.cos(math.radians(12)), math.sin(math.radians(12)); f = dx * c - zc * s; u = dx * s + zc * c; rows.append((640 - dy / f / HALF * 640, 360 - u / f / HALF * 640, dx, o))
        ids = {int(q) for q in L[i].split()[5].split(",")}
        for px, py, dx, o in sorted(rows, key=lambda t: t[0]): print(f"  {px:5.0f},{py:4.0f} {dx:4.1f}m {'seen' if o['i'] in ids else '    '} {o['m']:24s} {o['p'][0]:.2f},{o['p'][1]:.2f},{o['p'][2]:.2f} yaw {o['r'][1]:.0f} front {o['fr']:.0f}  {'/'.join(o['path'].split('/')[1:-1])}")
