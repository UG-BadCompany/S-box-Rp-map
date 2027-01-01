"""Frame rate while moving, on the joined test client: the camera goes along a street at a set speed and every frame is timed.
    python opt_run.py name=x0,y0,z0>x1,y1,z1@speed_m_s ...      positions in inches; prints average, the slowest 1 % and the longest frame. Up to 25 s a run."""
import subprocess, sys, time
from sb import ROOT
B = ROOT / ".build"; PID = (B / "client.pid").read_text().strip()


def cs(text, name="_run.cs"):
    p = B / name; p.write_text(text, "utf-8"); return subprocess.run([sys.executable, "client.py", PID, "cs", str(p)], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8", errors="replace").stdout.strip()


for item in sys.argv[1:]:
    name, rest = item.split("=", 1); path, speed = rest.split("@"); a, b = path.split(">"); f = lambda v: "new Vector3( " + ", ".join(q + "f" for q in v.split(",")) + " )"
    print(name, cs(f'''var cam = Game.ActiveScene.Children.FirstOrDefault( g => g.Name == "Test Camera" ); if ( cam is null ) return "no test camera: run cam.cs";
var a = {f(a)}; var b = {f(b)}; float len = (b - a).Length, v = {speed}f * 39.37f, t = 0; cam.WorldRotation = Rotation.LookAt( b - a ); cam.WorldPosition = a; await Task.Delay( 500 );
var ms = new List<double>(); var w = System.Diagnostics.Stopwatch.StartNew(); double frame = -1;
while ( w.Elapsed.TotalSeconds < 25 && t < 1 ) {{ await Task.Delay( 1 ); double now = RealTime.NowDouble; double e = w.Elapsed.TotalMilliseconds; t = (float)(e / 1000 * v / len); cam.WorldPosition = Vector3.Lerp( a, b, MathF.Min( t, 1 ) ); if ( now != frame ) {{ frame = now; ms.Add( RealTime.Delta * 1000 ); }} }}
if ( ms.Count < 20 ) return "too few frames " + ms.Count; var s = ms.OrderBy( q => q ).ToArray(); double k = s[s.Length / 2] < 1 ? 1000 : 1; return new {{ seconds = w.Elapsed.TotalSeconds.ToString( "0.0" ), metres = (len / 39.37f * MathF.Min( t, 1 )).ToString( "0" ), samples = s.Length, middleFps = (1000 / (s[s.Length / 2] * k)).ToString( "0" ), slowest1percentFps = (1000 / (s[(int)(s.Length * .99)] * k)).ToString( "0" ), longestMs = (s[^1] * k).ToString( "0.0" ), over25ms = s.Count( q => q * k > 25 ) }};'''), flush=True)
