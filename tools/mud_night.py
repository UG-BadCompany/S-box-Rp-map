"""Night pictures from the editor: python mud_night.py x,y,z name=x,y,yaw[,height[,pitch]] ...   (views as in eye.py; x,y,z in metres = where the lamps are chosen for). Daylight comes back even if a picture fails."""
import subprocess, sys
from sb import ROOT
f = ROOT / ".build" / "mud_night.txt"; cs = lambda s: (f.write_text(s, "utf-8"), subprocess.run([sys.executable, "sb.py", "cs", "mud_night.cs"]))
try: cs("on " + sys.argv[1].replace(",", " ")); subprocess.run([sys.executable, "eye.py", *sys.argv[2:]])
finally: cs("off")
