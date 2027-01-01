"""Puts the indoor fault tables into docs/PLACEMENT.md, section "Indoors"; everything outside that section is kept as it is on disk at this moment.
Source: .build/indoor_faults/<nn>_<area>.txt. First line: area title | script owner. Then one fault a line, fields split by " | ": S | position | object and model | what is wrong | what is right | script | proof [| status]. Numbers I1.. follow the order of files and lines; a leading number is kept in .build/indoor_numbers.json so that it never changes.
Lines starting with # are left out. A line "note: ..." is printed under the table."""
import json, re, sys, time
from sb import ROOT
D = ROOT / ".build" / "indoor_faults"; N = ROOT / ".build" / "indoor_numbers.json"; P = ROOT / "docs" / "PLACEMENT.md"
num = json.loads(N.read_text("utf-8")) if N.exists() else {}; out = ["## Indoors", "", "Kept by the indoor inspector. S = seriousness: 1 absurd or blocking, 2 clearly wrong, 3 small. Positions and yaw as written in the scripts, world metres. Yaw = object yaw; kit models face yaw - 90, most engine models face yaw + 0 (`tools/facing.json`). Pictures: `docs/shots/pl_i_*.png`. Measured with `tools/indoor_export.cs`, `indoor_rules.py`; looked at with `indoor_tour.py`.", ""]; tot = {}
for f in sorted(D.glob("*.txt")):
    L = [l for l in f.read_text("utf-8-sig").splitlines() if l.strip() and l[0] != "#"]; out += [f"### {L[0].split(' | ')[0]}", "", "| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |", "|---|---|---|---|---|---|---|---|---|"]; notes = []; c = [0, 0, 0]; ids = []
    for l in L[1:]:
        if l.startswith("note:"): notes.append(l[5:].strip()); continue
        q = [x.strip() for x in l.split(" | ")]
        if len(q) not in (7, 8): print("BAD LINE", f.name, len(q), l[:110]); continue
        k = f.stem + "|" + q[1][:40] + "|" + q[2][:40]; num.setdefault(k, max(num.values(), default=0) + 1); ids.append(num[k]); c[int(q[0]) - 1] += 1; out.append(f"| I{num[k]} | {q[0]} | " + " | ".join(q[1:7]) + " | " + (q[7] if len(q) > 7 else "open") + " |")
    out.append(""); out += [x for n in notes for x in (n, "")]; tot[L[0].split(" | ")[0]] = (c, f"I{min(ids)} to I{max(ids)}" if ids else "none")
N.write_text(json.dumps(num, indent=0), "utf-8"); new = "\n".join(out).rstrip() + "\n"
for _ in range(20):
    old = P.read_text("utf-8-sig") if P.exists() else "# Placement faults\n\nThings that stand in the wrong place or face the wrong way. Indoors and Outdoors are kept by two inspectors; repairers set the status.\n\n"; stamp = P.stat().st_mtime if P.exists() else 0
    m = re.search(r"^## Indoors\b.*?(?=^## |\Z)", old, re.S | re.M)
    if m:  # keep a status that a repairer has written
        st = {a: b for a, b in re.findall(r"^\| (I\d+) \|.*\| ([^|]*) \|$", m.group(0), re.M)}; new2 = re.sub(r"^(\| (I\d+) \|.*\| )open \|$", lambda t: t.group(1) + st.get(t.group(2), "open") + " |", new, flags=re.M)
        text = old[:m.start()] + new2 + ("\n" if old[m.end():] else "") + old[m.end():]
    else: text = old.rstrip() + "\n\n" + new
    if (P.stat().st_mtime if P.exists() else 0) == stamp: P.write_text(text, "utf-8"); break
    time.sleep(.2)
for t, (c, r) in tot.items(): print(f"{t}: {sum(c)} faults (S1 {c[0]}, S2 {c[1]}, S3 {c[2]}), {r}")
