"""Shows groups of kit_work models in the hall and renders each: python kit_work_look.py prefix "model:version:yaw model ..." ["group two" ...]; no groups = clear."""
import re, subprocess, sys
from sb import ROOT
g = sys.argv[2:]; (ROOT / ".build" / "kit_work_show.txt").write_text("\n".join(g), "utf-8"); T = ROOT / "tools"
r = subprocess.run([sys.executable, "sb.py", "cs", "lib.cs", "kit_work_show.cs"], cwd=T, capture_output=True, text=True, encoding="utf-8", errors="replace"); t = (r.stdout + r.stderr).replace("\\n", "\n"); print(t[:5000])
c = [f"{sys.argv[1]}{i}={x},{y},90,z{z},{p}" for i, (x, y, z, p) in enumerate(re.findall(r"CAM ([-\d.]+) ([-\d.]+) ([-\d.]+) (\d+)", t))]
if c: subprocess.run([sys.executable, "eye.py"] + c, cwd=T)
