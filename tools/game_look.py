"""Pictures from the RUNNING game (true_test.py or Sandbox), with the day and night script at work: python game_look.py name=x,y,z/pitch,yaw@hour ...   metres. -> docs/shots/name.png
The hour is held with TestHour, so sun, skybox, lamps and haze are what players get. At most 6 a call. Ends with the clock running again."""
import subprocess, sys, time
from sb import CLI, ROOT
from perf_views_lib import run
B = ROOT / ".build"; PID = (B / "client.pid").read_text().strip()


def cs(text, name="gl"):
    p = B / f"_{name}.cs"; p.write_text(text, "utf-8"); return run(PID, "run_csharp", {"path": str(p)})


CAM = '''var s = Game.ActiveScene; var go = s.Children.FirstOrDefault( g => g.Name == "Test Camera" ); if ( go is null ) { go = new GameObject( true, "Test Camera" ); go.NetworkMode = NetworkMode.Never; var c0 = go.Components.Create<CameraComponent>(); c0.IsMainCamera = true; c0.Priority = 1000; c0.FieldOfView = 80; c0.ZFar = 120000; }
go.WorldPosition = new Vector3( AT ) * 39.37008f; go.WorldRotation = Rotation.From( PITCHf, YAWf, 0 ); var d = s.Components.GetAll<Component>( FindMode.EverythingInSelfAndDescendants ).First( q => q.GetType().Name == "IronvaleDayNight" ); d.Enabled = true; d.GetType().GetMethod( "TestHour" ).Invoke( d, new object[] { HOURf } );'''
for item in sys.argv[1:7]:
    name, rest = item.split("=", 1); view, hour = rest.split("@"); pos, ang = view.split("/"); pitch, yaw = ang.split(",")[:2]
    head = CAM.replace("AT", ", ".join(v + "f" for v in pos.split(","))).replace("PITCH", pitch).replace("YAW", yaw).replace("HOUR", hour)
    cs(head + " return 1;"); time.sleep(4.5)
    print(name, cs(head + f''' var c = go.Components.Get<CameraComponent>(); var b = new Bitmap( 1280, 720 ); for ( int i = 0; i < 3; i++ ) c.RenderToBitmap( b, false ); System.IO.File.WriteAllBytes( @"{ROOT}\\docs\\shots\\{name}.png", b.ToPng() ); return (string)d.GetType().GetMethod( "Report" ).Invoke( d, null );'''), flush=True)
cs(CAM.split("go.WorldPosition")[0] + ' var d = s.Components.GetAll<Component>( FindMode.EverythingInSelfAndDescendants ).First( q => q.GetType().Name == "IronvaleDayNight" ); d.GetType().GetMethod( "TestHour" ).Invoke( d, new object[] { -1f } ); return 1;')
