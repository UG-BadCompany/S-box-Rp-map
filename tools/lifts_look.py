"""All lift checks in one go: slits (rays from inside every cab, doors shut and open, every floor), fit, buttons.   python lifts_look.py"""
import subprocess, sys
from sb import ROOT
def run(*f): r = subprocess.run([sys.executable, "sb.py", "cs", *f], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8"); return (r.stdout + r.stderr).strip()
sys.stdout.reconfigure(encoding="utf-8")
for part in ("Hotel|Hospital|Marlowe", "Kessler", "Bank", "Sixty|Union", "Calloway|Freight"):
    (ROOT / ".build" / "lifts_slits.txt").write_text(part); print(run("lib.cs", "lifts_slits.cs"))
(ROOT / ".build" / "lifts_slits.txt").write_text(""); print(run("lib.cs", "lifts_fit.cs")); print(run("lifts_check.cs"))
