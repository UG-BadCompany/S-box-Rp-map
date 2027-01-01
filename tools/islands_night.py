"""Night pictures of the islands from the editor: python islands_night.py name=x,y,z/pitch,yaw,roll ... (inches, as shoot.py). Daylight comes back even if a picture fails."""
import subprocess, sys
from sb import ROOT

f = ROOT / ".build" / "islands_night.txt"; cs = lambda s: (f.write_text(s, "utf-8"), subprocess.run([sys.executable, "sb.py", "cs", "islands_night.cs"]))
try: cs("on"); subprocess.run([sys.executable, "shoot.py", *sys.argv[1:]])
finally: cs("off")
