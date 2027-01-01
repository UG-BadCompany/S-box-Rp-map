"""Clean pictures of the published map in Sandbox, 1920 x 1080, without hands, tool gun and display: python workshop_shots.py name=x,y,z/pitch,yaw@hour ...  eye position in metres. -> docs/shots/workshop/name.png  At most 5 a call."""
import subprocess, sys, time
from sb import ROOT
B = ROOT / ".build"; PID = (B / "client.pid").read_text().strip(); (ROOT / "docs" / "shots" / "workshop").mkdir(parents=True, exist_ok=True)


def cs(text):
    p = B / "_ws_shot.cs"; p.write_text(text, "utf-8"); return subprocess.run([sys.executable, "client.py", PID, "cs", str(p)], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8", errors="replace").stdout.strip()


for item in sys.argv[1:6]:
    name, rest = item.split("=", 1); view, hour = rest.split("@"); pos, ang = view.split("/"); x, y, z = pos.split(","); pitch, yaw = ang.split(",")
    move = f'''var s = Game.ActiveScene; var p = s.GetAllComponents<PlayerController>().First( q => !q.IsProxy ); var at = new Vector3( {x}f, {y}f, {z}f ) * 39.37008f; p.WorldPosition = at - Vector3.Up * 64; if ( p.Body.IsValid() ) {{ p.Body.Velocity = 0; p.Body.MotionEnabled = false; }} p.EyeAngles = new Angles( {pitch}f, {yaw}f, 0 );'''
    cs(move + f'''var d = s.Components.GetAll<Component>( FindMode.EverythingInSelfAndDescendants ).First( q => q.GetType().Name == "IronvaleDayNight" ); d.Enabled = false; d.GetType().GetMethod( "Preview" ).Invoke( d, new object[] {{ {hour}f, at }} ); return 1;'''); time.sleep(5)
    # an own camera with Sandbox's picture settings; whatever hangs on the player is left out
    print(name, cs(move + f'''var main = s.Camera; var hidden = new List<GameObject>(); foreach ( var r in s.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ) ) if ( r.GameObject.Tags.Has( "viewmodel" ) || r.GameObject.Root == p.GameObject.Root || main.GameObject.IsAncestor( r.GameObject ) ) {{ hidden.Add( r.GameObject ); }} foreach ( var g in p.GameObject.Children.Where( q => q.Name is "crowbar" or "usp" or "physgun" or "toolgun" or "FlashLight" ).Where( q => q.Enabled ) ) hidden.Add( g );   // the tool gun carries a blue lamp
foreach ( var g in hidden ) g.Enabled = false; await Task.Delay( 150 );
main.WorldPosition = at; main.WorldRotation = Rotation.From( {pitch}f, {yaw}f, 0 ); float fov = main.FieldOfView; main.FieldOfView = 75; var b = new Bitmap( 1920, 1080 ); for ( int i = 0; i < 3; i++ ) main.RenderToBitmap( b, false ); System.IO.File.WriteAllBytes( @"{ROOT}\\docs\\shots\\workshop\\{name}.png", b.ToPng() ); main.FieldOfView = fov; foreach ( var g in hidden ) if ( g.IsValid() ) g.Enabled = true; return hidden.Count + " hidden";'''), flush=True)
# give the player back: a frozen body floats and does not ride elevators, and the map's clock stood still
print(cs('''var s = Game.ActiveScene; var p = s.GetAllComponents<PlayerController>().First( q => !q.IsProxy ); if ( p.Body.IsValid() ) p.Body.MotionEnabled = true; s.Components.GetAll<Component>( FindMode.EverythingInSelfAndDescendants ).First( q => q.GetType().Name == "IronvaleDayNight" ).Enabled = true; return "player and clock back";'''))
