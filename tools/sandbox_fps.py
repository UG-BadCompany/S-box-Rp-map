"""Steady frame rate of the published map in Sandbox, with the player standing (no pictures, the map's own clock running). python sandbox_fps.py [hide] name=x,y,z/pitch,yaw ...
"hide" switches the casino add-on's machines off first (this run only), to see what they cost."""
import subprocess, sys, time
from sb import ROOT
from perf_views_lib import run
B = ROOT / ".build"; PID = (B / "client.pid").read_text().strip(); a = sys.argv[1:]


def cs(text):
    p = B / "_sf.cs"; p.write_text(text, "utf-8"); return subprocess.run([sys.executable, "client.py", PID, "cs", str(p)], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8", errors="replace").stdout.strip()


hide = a and a[0] == "hide"; a = a[1:] if hide else a
print(cs(f'''var s = Game.ActiveScene; foreach ( var d in s.Components.GetAll<Component>( FindMode.EverythingInSelfAndDescendants ).Where( q => q.GetType().Name == "IronvaleDayNight" ) ) d.Enabled = true; int n = 0; var t = TypeLibrary.GetType( "HrItem" )?.TargetType; foreach ( var c in s.Components.GetAll<Component>( FindMode.EverythingInSelfAndDescendants ).Where( q => q.GetType() == t ).ToArray() ) {{ c.GameObject.Enabled = {"false" if hide else "true"}; n++; }} return "machines " + n + " {"off" if hide else "on"}";'''))
for item in a:
    name, rest = item.split("=", 1); pos, ang = rest.split("/"); x, y, z = pos.split(","); pitch, yaw = ang.split(",")
    cs(f'''var p = Game.ActiveScene.GetAllComponents<PlayerController>().First( q => !q.IsProxy ); p.WorldPosition = new Vector3( {x}f, {y}f, {z}f ) * 39.37008f; p.EyeAngles = new Angles( {pitch}f, {yaw}f, 0 ); return 1;'''); time.sleep(5); q = []
    for _ in range(3): q.append(run(PID, "perf_overview")); time.sleep(1.2)
    q = sorted((r for r in q if isinstance(r, dict)), key=lambda r: r["Fps"]); m = q[len(q) // 2]; print(f'{name:18} fps {m["Fps"]:.0f} ({q[0]["Fps"]:.0f}-{q[-1]["Fps"]:.0f})  cpu {m["CpuWork"]["AvgMs"]:.1f}  gpu {m["Gpu"]["AvgMs"]:.1f}  draws {m["DrawCalls"]}  {m["LimitedBy"]}', flush=True)
