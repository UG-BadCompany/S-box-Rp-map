"""Pictures of the real game (true_test.py must be running): python true_look.py name=x,y,z/pitch,yaw,roll@hour ...   -> docs/shots/name.png. Positions in inches. At most 6 per call."""
import subprocess, sys, time
from sb import ROOT
B = ROOT / ".build"; PID = (B / "client.pid").read_text().strip()


def cs(path): return subprocess.run([sys.executable, "client.py", PID, "cs", str(path)], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8", errors="replace").stdout.strip()


for item in sys.argv[1:7]:
    name, rest = item.split("=", 1); view, hour = rest.split("@"); (B / "cam.txt").write_text(view); (B / "pic.txt").write_text(name)
    (B / "_tl_hour.cs").write_text(f'var c = Game.ActiveScene.Components.GetAll<IronvaleDayNight>( FindMode.EverythingInSelfAndDescendants ).First(); c.Enabled = false; c.Preview( {float(hour)}f, Game.ActiveScene.Camera.WorldPosition ); return c.Report();', "utf-8")
    cs(ROOT / "tools" / "cam.cs"); note = cs(B / "_tl_hour.cs"); time.sleep(4); print(cs(B / "_pic.cs"), note[:120])
