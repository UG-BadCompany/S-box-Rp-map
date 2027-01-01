"""Pictures from a free camera in the running game (no player in view). python free_look.py name=x,y,z>tx,ty,tz ...   metres -> docs/shots/<name>.png"""
import subprocess, sys
from sb import ROOT
B = ROOT / ".build"; PID = (B / "client.pid").read_text().strip()
for a in sys.argv[1:]:
    n, r = a.split("="); p, t = r.split(">"); v = lambda s: "new Vector3( " + ", ".join(q + "f" for q in s.split(",")) + " ) * 39.37f"
    f = B / "_fl.cs"; f.write_text(f'''var go = new GameObject( true, "Look" ); go.NetworkMode = NetworkMode.Never; var c = go.Components.Create<CameraComponent>(); c.IsMainCamera = false; c.FieldOfView = 60; c.ZFar = 120000; go.WorldPosition = {v(p)}; go.WorldRotation = Rotation.LookAt( {v(t)} - go.WorldPosition ); var b = new Bitmap( 1600, 900 ); for ( int i = 0; i < 6; i++ ) {{ c.RenderToBitmap( b, false ); await Task.Delay( 250 ); }} System.IO.File.WriteAllBytes( @"{ROOT}\\docs\\shots\\{n}.png", b.ToPng() ); go.Destroy(); return "{n}";''', "utf-8")
    print(subprocess.run([sys.executable, "client.py", PID, "cs", str(f)], capture_output=True, text=True).stdout.strip())
