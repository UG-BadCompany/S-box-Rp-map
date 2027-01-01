"""Up to 8 eye-level pictures, one by one at the common pace, plus a contact sheet: place_look.py sheet name=x,y,yaw[,height|zLEVEL[,pitch]] ... (metres, as eye.py; name=@road,share looks along a road, a third value adds to the yaw).
Pictures docs/shots/pl_o_<name>.png, sheet docs/shots/pl_o_sheet_<sheet>.jpg"""
import array, json, math, re, shutil, sys
from pathlib import Path
import subprocess
from sb import ROOT, call
U = 39.37008; h = array.array("f"); h.frombytes((ROOT / ".build" / "height.f32").read_bytes())
roads = {r.get("id") or r.get("Id"): (r.get("pts") or r.get("Pts")) for r in json.loads((ROOT / ".build" / "roads.json").read_text("utf-8-sig"))}
def ground(x, y): return h[int((y + 1280) / 1.25) * 2048 + int((x + 1280) / 1.25)]
V = []
for a in sys.argv[2:]:
    n, v = a.split("="); pitch = 0; eye = 1.7
    if v[0] == "@":
        q = v[1:].split(","); p = roads[q[0]]; i = min(int(len(p) * float(q[1])), len(p) - 7); x, y = p[i][:2]; yaw = math.degrees(math.atan2(p[i + 6][1] - y, p[i + 6][0] - x)) + (float(q[2]) if len(q) > 2 else 0); z = max(p[i][2], ground(x, y)) + 1.7
    else:
        q = v.split(","); x, y, yaw = map(float, q[:3]); pitch = float(q[4]) if len(q) > 4 else 0; z = ground(x, y) + 1.7
        if len(q) > 3: z = float(q[3][1:]) if q[3][0] == "z" else ground(x, y) + float(q[3])
    V.append((n, f"{x * U:.0f},{y * U:.0f},{z * U:.0f}", f"{pitch:.0f},{yaw:.0f},0"))
if len(V) > 8: raise SystemExit("at most 8 views per call, and look at them before the next call")
S = ROOT / "docs" / "shots"; done = []
for n, p, a in V:   # one picture at a time through shoot.py, which keeps two seconds between the pictures of all agents
    r = subprocess.run([sys.executable, str(ROOT / "tools" / "shoot.py"), f"pl_o_{n}={p}/{a}"], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8", errors="replace")
    if "FAILED" in r.stdout or r.returncode: print(r.stdout[-300:], r.stderr[-300:]); break   # editor gone: stop, never keep trying
    done.append(n)
subprocess.run(["powershell", "-NoProfile", "-File", str(ROOT / "tools" / "inspect_sheet.ps1"), "-Out", "pl_o_sheet_" + sys.argv[1], "-Cols", "3" if len(done) > 4 else "2", "-Names", ",".join("pl_o_" + n for n in done)], capture_output=True); print("sheet", sys.argv[1], done)
