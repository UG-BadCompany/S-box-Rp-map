"""Joins the pictures of a tour (or a list of picture numbers) to sheets: python indoor_sheets.py <tag> <first> <last>"""
import subprocess, sys
from sb import ROOT
tag, a, b = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]); O = ROOT / "docs" / "shots"; L = (ROOT / ".build" / f"indoor_views_{tag}.txt").read_text().splitlines(); jobs = []
for s in range(a, b, 4):
    j = [str(O / f"pl_i_{tag}_s{s // 4}.png")]
    for i in range(s, min(s + 4, b)):
        p = O / f"pl_i_{tag}_{i}.png"; x = L[i].split()
        if p.exists(): j += [str(p), f"{tag} {i}: {float(x[0]):.1f},{float(x[1]):.1f},{float(x[2]):.1f} yaw {x[3]}"]
    if len(j) > 1: jobs.append("|".join(j))
J = ROOT / ".build" / f"indoor_job_{tag}_m.txt"; J.write_text("\n".join(jobs), "utf-8")
print(len(jobs), subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", str(ROOT / "tools" / "indoor_sheet.ps1"), str(J)], capture_output=True, text=True).stderr[-300:])
