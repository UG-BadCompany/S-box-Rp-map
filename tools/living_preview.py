"""Shows the living systems in the editor without play mode, and puts everything back in the same editor call.
  python living_preview.py signals:SECOND[,SECOND...]  name=x,y,yaw[,height|,zNN][,pitch] ...   traffic lights at these seconds of the 72 s cycle (counted at Granite Street)
  python living_preview.py day:HOUR[,HOUR...]          name=x,y,yaw...                          time of day, 0 to 24, with all lamps as they would burn near the camera
Pictures: docs/shots/NAME_SECOND.png or NAME_HOUR.png. Views in metres, as in eye.py. living.cs must have been run.
One picture per editor call, two seconds apart, at most 8 per run: many at once once filled the graphics card."""
import re, shutil, sys, time
from pathlib import Path
from living_look import U, parse
from sb import ROOT, call

HEAD = 'var sc = Editor.SceneEditorSession.Active.Scene; if ( sc.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "open the master scene" ); using var scope = sc.Push();\n'
FIND = 'var ty = TypeLibrary.GetType( "%s" ).TargetType; var c = sc.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType() == ty );\n'
KEEP = 'System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/living_preview_state.txt" )'
LISTS = 'var all = ((List<ModelRenderer>)ty.GetProperty( "Heads" ).GetValue( c )).Concat( (List<ModelRenderer>)ty.GetProperty( "Walks" ).GetValue( c ) ).ToArray();\n'
BACK_SIGNALS = FIND % "IronvaleSignals" + LISTS + f'var old = System.IO.File.ReadAllLines( {KEEP} ); for ( int i = 0; i < all.Length; i++ ) if ( all[i].IsValid() ) all[i].MaterialGroup = old[i] == "" ? null : old[i]; ty.GetMethod( "OnEnabled", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic ).Invoke( c, null ); return "put back";'
BACK_DAY = """string bad = ""; var ty = TypeLibrary.GetType( "IronvaleDayNight" )?.TargetType; var c = sc.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).FirstOrDefault( q => q.GetType() == ty );
try { ty.GetMethod( "Restore" ).Invoke( c, null ); } catch ( Exception e ) { bad = " but the script failed: " + (e.InnerException ?? e).Message; }
// whatever the script did: the fixed daylight of world.cs, by separate code
var sky = sc.GetAllComponents<SkyBox2D>().First(); var sun = sc.GetAllComponents<DirectionalLight>().First(); var fog = sc.GetAllComponents<GradientFog>().First();
sky.SkyMaterial = Material.Load( "materials/skybox/skybox_day_01.vmat" ); sky.Tint = Color.White; sun.WorldRotation = new Rotation( -0.377024651f, 0.129820004f, 0.867097318f, 0.298565537f ); sun.LightColor = new Color( 1.6f, 1.488f, 1.312f, 1.6f ); sun.SkyColor = new Color( .5f, .54f, .58f, 1 ); fog.Color = new Color( .67f, .89f, 1.05f, .8f );
int off = 0; if ( c is not null ) foreach ( var l in ((List<PointLight>)ty.GetProperty( "Lights" ).GetValue( c )).Cast<Light>().Concat( (List<SpotLight>)ty.GetProperty( "Spots" ).GetValue( c ) ) ) if ( l.IsValid() && !l.Enabled && l.GameObject.Root.Name != "Living Map" && !l.Tags.Has( "room_lamp" ) ) { l.Enabled = true; off++; } return "put back" + bad + (off > 0 ? " lamps switched on by hand " + off : "");"""


def script(name, text):
    p = ROOT / ".build" / f"_living_{name}.cs"; p.write_text(HEAD + text, "utf-8"); return {"name": "run_csharp", "arguments": {"path": str(p)}}


def pace(gap=2.0):
    """The same rule as shoot.py: two seconds between any two pictures of all agents together."""
    mark = ROOT / ".build" / "last_shot.txt"
    while mark.exists() and 0 <= time.time() - mark.stat().st_mtime < gap: time.sleep(.2)
    mark.touch()


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8", errors="replace"); mode, values = sys.argv[1].split(":"); values = values.split(","); views = [parse(a) for a in sys.argv[2:]]
    if len(values) * len(views) > 8: raise SystemExit("at most 8 pictures per run")
    shot = {"name": "editor_camera_screenshot", "arguments": {"width": 1280, "height": 720}}
    for value in values:
        for name, x, y, z, pitch, yaw in views:
            cam = {"name": "set_editor_camera", "arguments": {"position": f"{x * U:.0f},{y * U:.0f},{z * U:.0f}", "angles": f"{pitch:.0f},{yaw:.0f},0"}}
            if mode == "signals":
                on = FIND % "IronvaleSignals" + LISTS + f'System.IO.File.WriteAllLines( {KEEP}, all.Select( r => r.IsValid() ? r.MaterialGroup ?? "" : "" ) ); ty.GetMethod( "Refresh" ).Invoke( c, new object[] {{ 7200.0 + {float(value)} }} ); return "second {value}";'; back = script("back", BACK_SIGNALS)
            else:
                on = FIND % "IronvaleDayNight" + f'try {{ ty.GetMethod( "Preview" ).Invoke( c, new object[] {{ {float(value)}f, new Vector3( {x * U:.0f}, {y * U:.0f}, {z * U:.0f} ) }} ); return ty.GetMethod( "Report" ).Invoke( c, null ); }} catch ( Exception e ) {{ return "hour FAILED " + (e.InnerException ?? e); }}'; back = script("back", BACK_DAY)
            pace(); code, out, err = call("call_tools", {"calls": [script("on", on), cam, shot, shot, back]})
            files = [f.replace("\\\\", "\\") for f in re.findall(r"[A-Za-z]:[^\r\n\"]+?\.(?:png|jpg|jpeg|webp)", out)]
            if files: dst = ROOT / "docs" / "shots" / f"{name}_{value.replace('.', '')}{Path(files[-1]).suffix}"; shutil.copyfile(files[-1], dst); print(dst)
            print("  ".join(l.strip()[:500] for l in out.splitlines() if "hour " in l or "put back" in l) or f"FAILED {code} {err[-300:]}")
            if "put back" not in out: print("NOT put back, again:", call("run_csharp", back["arguments"])[1:])
