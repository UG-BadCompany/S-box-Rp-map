"""First or second drive through the city in Sandbox, every frame timed with what the engine loads meanwhile. python stutter_run.py <label>
Paths in metres. The player's own camera is switched off meanwhile: two cameras at once double the engine's buffers (over 5.15 GB on the 6 GB card), which spoiled the runs of 30 Dec 2026. Result: .build/opt/measure/run_<label>.json"""
import json, subprocess, sys
from sb import ROOT
from perf_views_lib import run
B = ROOT / ".build"; PID = (B / "client.pid").read_text().strip(); O = B / "opt" / "measure"
RUNS = {"civic": ((-330, -400, 44.8), (-330, 20, 44.8), 20), "market": ((-540, -290, 44.8), (-120, -290, 44.8), 20)}
out = {}
for name, (a, b, v) in RUNS.items():
    f = (O / f"_frames_{name}.txt").as_posix(); vec = lambda p: "new Vector3( " + ", ".join(f"{q}f" for q in p) + " ) * 39.37f"
    p = B / "_stut.cs"; p.write_text(f'''var own = Game.ActiveScene.Camera; if ( own.IsValid() && own.GameObject.Name != "Test Camera" ) own.Enabled = false; var cam = Game.ActiveScene.Children.FirstOrDefault( g => g.Name == "Test Camera" ); if ( cam is null ) {{ cam = new GameObject( true, "Test Camera" ); cam.NetworkMode = NetworkMode.Never; var c = cam.Components.Create<CameraComponent>(); c.IsMainCamera = true; c.Priority = 1000; c.FieldOfView = 80; c.ZFar = 120000; }}
var a = {vec(a)}; var b = {vec(b)}; cam.WorldRotation = Rotation.LookAt( b - a ); cam.WorldPosition = a; double len = (b - a).Length / 39.37, t = 0, last = -1; var w = System.Diagnostics.Stopwatch.StartNew(); var rows = new List<string>(); double before = 0; int g2 = GC.CollectionCount( 2 );
while ( t < 1 && w.Elapsed.TotalSeconds < 40 ) {{ await Task.Delay( 1 ); double now = RealTime.NowDouble; if ( now == last ) continue; double e = w.Elapsed.TotalMilliseconds; t = e / 1000 * {v} / len; cam.WorldPosition = Vector3.Lerp( a, b, MathF.Min( (float)t, 1 ) ); if ( last >= 0 ) rows.Add( FormattableString.Invariant( $"{{t:0.0000}} {{e - before:0.00}} {{GC.CollectionCount( 2 ) - g2}}" ) ); last = now; before = e; }}
cam.Destroy(); if ( own.IsValid() ) own.Enabled = true; System.IO.File.WriteAllLines( "{f}", rows ); return rows.Count;''', "utf-8")
    r = subprocess.run([sys.executable, "client.py", PID, "cs", str(p)], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8", errors="replace").stdout.strip()
    rows = [l.split() for l in open(f)] if r.isdigit() else []
    if not rows: print(name, "FAILED", r[:300]); continue
    ms = [float(q[1]) for q in rows]; s = sorted(ms); worst = sorted(rows, key=lambda q: -float(q[1]))[:8]; low = s[int(len(s) * .99):]
    out[name] = dict(frames=len(s), middle_fps=round(1000 / s[len(s) // 2]), low1_fps=round(1000 * len(low) / sum(low)), p99_fps=round(1000 / s[int(len(s) * .99)]), longest_ms=round(s[-1], 1), over25=sum(q > 25 for q in s), over50=sum(q > 50 for q in s), lost_ms=round(sum(max(0, q - 17) for q in s)), worst=[(q[0], q[1]) for q in worst], gen2=rows[-1][2])
    print(name, out[name], flush=True)
O.mkdir(exist_ok=True); (O / f"run_{sys.argv[1]}.json").write_text(json.dumps(out))

