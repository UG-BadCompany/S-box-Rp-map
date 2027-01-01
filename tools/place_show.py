"""Front of engine models: place_show.py picture model model ... (up to 8). Shows them in the air at yaw 0, 90, 180, 270 (rows), shoots from -y, clears."""
import subprocess, sys, pathlib
R = pathlib.Path(__file__).resolve().parents[1]; T = R / "tools"; f = R / ".build" / "place_show.txt"
def cs(): print(subprocess.run([sys.executable, "sb.py", "cs", "place_show.cs"], cwd=T, capture_output=True, text=True).stdout.strip())
f.write_text(" ".join(sys.argv[2:])); cs()
print(subprocess.run([sys.executable, "shoot.py", f"{sys.argv[1]}=0,{-10.5 * 39.37:.0f},{400 * 39.37:.0f}/0,90,0"], cwd=T, capture_output=True, text=True).stdout.strip())
f.write_text("clear"); cs()

