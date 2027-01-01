"""Fronts of models: indoor_show.py picture model model ... (best 8). Sets them in the air at yaw 0, 90, 180, 270 (rows from the top), shoots from -y and a little above, clears again."""
import subprocess, sys
from sb import ROOT
f = ROOT / ".build" / "indoor_show.txt"; T = ROOT / "tools"
def cs(t):
    f.write_text(t); r = subprocess.run([sys.executable, "sb.py", "cs", "indoor_show.cs"], cwd=T, capture_output=True, text=True, encoding="utf-8", errors="replace"); print(r.stdout.strip(), r.stderr.strip()[-400:])
try:
    cs(" ".join(sys.argv[2:])); print(subprocess.run([sys.executable, "shoot.py", f"{sys.argv[1]}=0,{(200 - 9) * 39.37:.0f},{(500 + 1.9) * 39.37:.0f}/12,90,0"], cwd=T, capture_output=True, text=True).stdout.strip())
finally:
    cs("")
