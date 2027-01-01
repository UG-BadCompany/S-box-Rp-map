"""Pictures of the PLAY scene at an hour, without play mode, everything put back in the same editor call (as living_preview.py does it for the master).
    python far_windows_look.py HOUR name=x,y,z/pitch,yaw ...      metres; at most 6 views; pictures docs/shots/NAME_HOUR.png. Never save the scene in between."""
import re, shutil, sys
from pathlib import Path
import living_preview as lp
from sb import ROOT, call
HEAD = 'var sc = Editor.SceneEditorSession.Active.Scene; if ( sc.Source?.ResourcePath != "scenes/ironvale_play.scene" || Game.IsPlaying ) throw new Exception( "open the play scene" ); using var scope = sc.Push();\n'; lp.HEAD = HEAD; U = lp.U
hour, views = float(sys.argv[1]), sys.argv[2:8]
# the state before, kept by separate code: which lamps, windows, glass and sky were on
KEEP = """var ty = TypeLibrary.GetType( "IronvaleDayNight" ).TargetType; var c = sc.GetAllObjects( false ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType() == ty ); bool un = Editor.SceneEditorSession.Active.HasUnsavedChanges; string Sum() { var l = (List<PointLight>)ty.GetProperty( "Lights" ).GetValue( c ); var p = (List<GameObject>)ty.GetProperty( "Panes" ).GetValue( c ); return $"lights on {l.Count( q => q.IsValid() && q.Enabled )}, panes on {p.Count( q => q.IsValid() && q.Enabled )}"; }\n"""
for v in views:
    name, q = v.split("="); a, b = q.split("/"); x, y, z = map(float, a.split(",")); pitch, yaw = map(float, b.split(",")[:2]); shot = {"name": "editor_camera_screenshot", "arguments": {"width": 1600, "height": 900}}
    on = KEEP + f'var before = Sum(); ty.GetMethod( "Preview" ).Invoke( c, new object[] {{ {hour}f, new Vector3( {x * U:.0f}, {y * U:.0f}, {z * U:.0f} ) }} ); return "before " + before + " | " + ty.GetMethod( "Report" ).Invoke( c, null ) + " | now " + Sum();'
    back = KEEP + 'ty.GetMethod( "Restore" ).Invoke( c, null ); Editor.SceneEditorSession.Active.HasUnsavedChanges = false; return "put back " + Sum();'
    lp.pace(); code, out, err = call("call_tools", {"calls": [lp.script("fon", on), {"name": "set_editor_camera", "arguments": {"position": f"{x * U:.0f},{y * U:.0f},{z * U:.0f}", "angles": f"{pitch:.0f},{yaw:.0f},0"}}, shot, shot, lp.script("fback", back)]})
    files = [f.replace("\\\\", "\\") for f in re.findall(r"[A-Za-z]:[^\r\n\"]+?\.(?:png|jpg|jpeg|webp)", out)]
    if files: dst = ROOT / "docs" / "shots" / f"{name}_{sys.argv[1].replace('.', '')}{Path(files[-1]).suffix}"; shutil.copyfile(files[-1], dst); print(dst)
    print("  ".join(l.strip()[:400] for l in out.splitlines() if "before " in l or "put back" in l) or f"FAILED {code} {err[-400:]} {out[-400:]}")
