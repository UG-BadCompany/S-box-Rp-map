"""Pictures and frame rate of the PUBLISHED map inside Sandbox (sbox.exe +game facepunch.sandbox workshop://<id> -mcp, pid in .build/client.pid), through the player's own eyes.
    python sandbox_look.py name=x,y,z/pitch,yaw@hour ...     feet of the player in metres; hour "-" leaves the map's clock alone. At most 5 a call."""
import subprocess, sys, time
from sb import ROOT
from perf_views_lib import run
B = ROOT / ".build"; PID = (B / "client.pid").read_text().strip()


def cs(text):
    p = B / "_sl.cs"; p.write_text(text, "utf-8"); return subprocess.run([sys.executable, "client.py", PID, "cs", str(p)], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8", errors="replace").stdout.strip()


for item in sys.argv[1:6]:
    name, rest = item.split("=", 1); view, hour = rest.split("@"); pos, ang = view.split("/"); x, y, z = pos.split(","); pitch, yaw = ang.split(",")
    look = f'''var p = Game.ActiveScene.GetAllComponents<PlayerController>().First( q => !q.IsProxy ); p.WorldPosition = new Vector3( {x}f, {y}f, {z}f ) * 39.37008f; if ( p.Body.IsValid() ) p.Body.Velocity = 0; p.EyeAngles = new Angles( {pitch}f, {yaw}f, 0 );'''
    day = "" if hour == "-" else f'''var d = Game.ActiveScene.GetAllComponents<Component>().Concat( Game.ActiveScene.Components.GetAll<Component>( FindMode.EverythingInSelfAndDescendants ) ).First( q => q.GetType().Name == "IronvaleDayNight" ); d.Enabled = false; d.GetType().GetMethod( "Preview" ).Invoke( d, new object[] {{ {hour}f, p.WorldPosition }} );'''
    out = cs(look + day + 'return "ok";'); time.sleep(3.5); cs(look + 'return "ok";'); time.sleep(.6); q = run(PID, "perf_overview")
    (B / "pic.txt").write_text(name); pic = subprocess.run([sys.executable, "client.py", PID, "cs", str(B / "_pic.cs")], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8", errors="replace").stdout.strip()
    print(pic, out[:200], {"fps": round(q["Fps"]), "cpu": round(q["CpuWork"]["AvgMs"], 1), "gpu": round(q["Gpu"]["AvgMs"], 1), "draws": q["DrawCalls"], "limit": q["LimitedBy"]} if isinstance(q, dict) else q)
