"""Night pictures of the gun range from the editor: python range_night.py name=u,v,z/pitch,yaw ...   (see range_look.py). Daylight comes back even if a picture fails."""
import subprocess, sys
from sb import ROOT

f = ROOT / ".build" / "range_night.txt"; cs = lambda s: (f.write_text(s, "utf-8"), subprocess.run([sys.executable, "sb.py", "cs", "range_night.cs"]))
try: cs("on"); subprocess.run([sys.executable, "range_look.py", *sys.argv[1:]])
finally: cs("off")
