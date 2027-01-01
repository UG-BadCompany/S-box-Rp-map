"""python casino_look.py "slot_twin slot_twin:azure@90 / table_poker" [top.py views ...]   shows kit models on the coastal plain (slab top z 12.7, x from 80, rows from y -790 north) and takes pictures"""
import subprocess, sys
from sb import ROOT
(ROOT / ".build" / "casino_show.txt").write_text(sys.argv[1], "utf-8"); T = ROOT / "tools"
r = subprocess.run([sys.executable, "sb.py", "cs", "lib.cs", "casino_show.cs"], cwd=T, capture_output=True, text=True, encoding="utf-8"); print(r.stdout, r.stderr[-600:])
if sys.argv[2:] and not r.returncode: subprocess.run([sys.executable, "top.py", *sys.argv[2:]], cwd=T)