"""Room tour: python indoor_see.py "<building part>" [count] [cap] -> takes the next views (6 at most a call to this script) of rooms not seen yet, one sheet of 3 x 2: docs/shots/pl_r_<tag>_<n>.png, single pictures pl_r_<id>_<k>.png.
Prints room ids with size and props. Order: rooms in reading order; each room up to `cap` views (default 3). Seen views are kept in .build/indoor_seen.json. Rooms that equal one on another floor are left out ("twin")."""
import json, re, shutil, subprocess, sys
from sb import ROOT
from indoor_shots import shots
B = ROOT / ".build"; O = ROOT / "docs" / "shots"; part = sys.argv[1]; n = min(6, int(sys.argv[2]) if len(sys.argv) > 2 else 6); cap = int(sys.argv[3]) if len(sys.argv) > 3 else 3
R = json.loads((B / "indoor_todo.json").read_text("utf-8")); SF = B / "indoor_seen.json"; S = json.loads(SF.read_text("utf-8")) if SF.exists() else {}
key = lambda r, k: f"{r['own'].split('/')[0]}|{r['c'][0]:.0f},{r['c'][1]:.0f},{r['z']:.1f}|{k}"
todo = [(r, k) for r in R if part in r["own"] and r["twin"] is None for k in range(min(cap if r["props"] else 1, len(r["views"]))) if key(r, k) not in S]; now = todo[:n]
if not now: print("all seen:", part); sys.exit()
got = shots([(*r["views"][k][:3], 14, r["views"][k][3]) for r, k in now]); tag = re.sub(r"\W+", "", part).lower()[:14] or "all"; num = sum(1 for _ in O.glob(f"pl_r_{tag}_s*.png")); j = [str(O / f"pl_r_{tag}_s{num}.png")]
for i, (r, k) in enumerate(now):
    if i not in got: continue
    p = O / f"pl_r_{r['id']}_{k}.png"; shutil.copyfile(got[i], p); v = r["views"][k]; j += [str(p), f"{r['id']}.{k} {v[0]:.0f},{v[1]:.0f},{v[2]:.0f} {v[3]:.0f}"]; S[key(r, k)] = f"s{num}"
SF.write_text(json.dumps(S), "utf-8"); J = B / "indoor_job_see.txt"; J.write_text("|".join(j), "utf-8")
print(subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", str(ROOT / "tools" / "indoor_sheet3.ps1"), str(J)], capture_output=True, text=True).stderr[-300:], j[0].split("\\")[-1], "left", len(todo) - len(got))
last = None
for r, k in now:
    if r["id"] != last: print(f"{r['id']} {r['own']} z {r['z']} {r['area']} m2 h {r['high']} doors {r['doors']} lamps {r['lamps']} props {r['props']}: " + " ".join(f"{m}:{c}" for m, c in r["kinds"][:7])); last = r["id"]
