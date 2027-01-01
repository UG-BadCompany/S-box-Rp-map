"""Pictures of the club lights without play mode: python club_look.py name=x,y,z,yaw,pitch,SWITCHES,MOOD,COLOURS,SPEED,seconds[,hour of the day] ...  (metres; SWITCHES 1 on + 2 strobe + 4 lasers + 8 movers + 16 haze). Puts everything back at the end."""
import subprocess, sys
from sb import ROOT
U = 39.37; txt = ROOT / ".build" / "club_look.txt"; mark = ROOT / ".build" / "club_night.txt"


def run():
    r = subprocess.run([sys.executable, "sb.py", "cs", "club_look.cs"], capture_output=True, text=True, encoding="utf-8"); return (r.stdout + r.stderr).strip()


try:
    for a in sys.argv[1:]:
        n, v = a.split("="); x, y, z, yaw, pitch, *s = v.split(","); hour = s.pop(5) if len(s) > 5 else ""; mark.touch() if hour else None; txt.write_text(f"show {' '.join(s)} {x} {y} {z} {hour}".strip()); print(run()); subprocess.run([sys.executable, "shoot.py", f"{n}={float(x) * U:.0f},{float(y) * U:.0f},{float(z) * U:.0f}/{pitch},{yaw},0"])
finally: txt.write_text("off"); print(run()); mark.unlink(missing_ok=True)
