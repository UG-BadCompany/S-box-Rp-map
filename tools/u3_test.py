"""Update 3 in the RUNNING game (true_test.py start: server + joined game, or Sandbox). python u3_test.py desk | music | both | ground | swim | bar | errors
desk: the light desk with the REAL key E (press_key.ps1); music: YouTube panel; both: does the server agree with the joined player; ground: what a wheel feels in the baked map; bar: stage switch; errors: exceptions in the log."""
import json, re, subprocess, sys, time
from pathlib import Path
want = sys.argv[1:] or ["desk"]; sys.argv = [sys.argv[0], "none"]
from sandbox_test import cs, PID, B
from perf_views_lib import run
from sb import ENGINE
HERE = Path(__file__).resolve().parent; HOST = (B / "server.pid").read_text().strip() if (B / "server.pid").exists() else None


def key():
    return subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", str(HERE / "press_key.ps1"), "-key", "E", "-processId", PID], capture_output=True, text=True).stdout.strip()


CLUB = '''var c = s.GetAllObjects( true ).Where( g => g.Name == "Fuse Lights" ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == "IronvaleClub" ); '''
MUSIC = '''var c = Our( "IronvaleClubMusic" ); '''
GO = '''var keys = (List<GameObject>)c.GetType().GetProperty( "Keys" ).GetValue( c ); var k = keys.First( g => g.IsValid() && g.Name == "NAME" ); var mid = k.Components.Get<ModelRenderer>().Bounds.Center; var at = new Vector3( FEET ) * U; Stand( at, mid ); '''


def press(find, name, feet):
    go = find + GO.replace("NAME", name).replace("FEET", feet); cs(go + "return 1;"); time.sleep(.8)
    before = cs(go + 'await Task.Delay( 300 ); return "looks at " + Hov() + " | " + Say( c );'); k = key(); time.sleep(1.2); print(f"{name}: {k}\n   before {before}\n   after  {cs(find + 'return Say( c );')}", flush=True)


for w in want:
    if w == "desk":
        for n in ("Key Party", "Key Strobe", "Key Colour", "Key Speed", "Key All on or off", "Key All on or off", "Key Blackout", "Key Cleaning", "Key Warm-up"): press(CLUB, n, "-166.45f, -117f, 34.45f")
    elif w == "music":
        press(MUSIC, "Music key play", "-166.6f, -114.55f, 34.45f")
        print("link", cs(MUSIC + '''c.GetType().GetMethod( "CloseEntry", F ).Invoke( c, null ); c.GetType().GetMethod( "Ask" ).Invoke( c, new object[] { 10, "g4mHPeMGTJM" } ); await Task.Delay( 9000 ); return Say( c );'''))
        print("on the dance floor", cs(MUSIC + '''Stand( new Vector3( -179f, -114f, 34.9f ) * U, new Vector3( -185, -114, 36 ) * U ); await Task.Delay( 4000 ); return Say( c );'''))
        print("page", cs(MUSIC + '''var p = c.GetType().GetField( "page", F ).GetValue( c ) as Sandbox.UI.WebPanel; return $"url {p?.Surface?.Url} size {p?.Surface?.Size}";'''))
        print("list", cs(MUSIC + '''await Task.Delay( 400 ); c.GetType().GetMethod( "Ask" ).Invoke( c, new object[] { 11, "g4mHPeMGTJM" } ); await Task.Delay( 900 ); return Say( c );'''))
        for n in ("Music key pause", "Music key play", "Music key next", "Music key stop"): press(MUSIC, n, "-166.6f, -114.55f, 34.45f"); time.sleep(2)
        print("own music", cs(CLUB + '''var l = (List<SoundHandle>)c.GetType().GetField( "loud", F ).GetValue( c ); return $"{l.Count} loops, playing {l.Count( h => h.IsPlaying )}, time {string.Join( " ", l.Select( h => h.Time.ToString( "0.0" ) ) )}, volume {string.Join( " ", l.Select( h => h.Volume.ToString( "0.00" ) ) )}";'''))
    elif w == "both":
        def host(t): p = B / "_uh.cs"; p.write_text('''var s = Game.ActiveScene; using var scope = s.Push(); const float U = 39.37008f; var F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic; Component Our( string n ) => s.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == n ); ''' + t, "utf-8"); return run(HOST, "run_csharp", {"path": str(p)})
        READ = '''return string.Join( " ", new[] { "Switches", "Mood", "Colours", "Speed" }.Select( n => n + "=" + c.GetType().GetProperty( n ).GetValue( c ) ) );'''; RM = '''return string.Join( " ", new[] { "VideoCode", "Paused", "Showing", "NextCodes", "DeskHolds" }.Select( n => n + "=" + c.GetType().GetProperty( n ).GetValue( c ) ) );'''
        cs('Stand( new Vector3( -166.45f, -117f, 34.45f ) * U, new Vector3( -168, -117, 35.4f ) * U ); return 1;'); time.sleep(1.5)
        for act in (11, 1, 5, 14, 10): cs(CLUB + f'c.GetType().GetMethod( "Ask" ).Invoke( c, new object[] {{ {act} }} ); return 1;'); time.sleep(1); a, b = host(CLUB + READ), cs(CLUB + READ); print("desk", act, "same" if a == b else "DIFFERENT", a, "|", b)
        for act, code in ((10, "g4mHPeMGTJM"), (11, "g4mHPeMGTJM"), (1, ""), (12, ""), (2, "")): cs(MUSIC + f'c.GetType().GetMethod( "Ask" ).Invoke( c, new object[] {{ {act}, "{code}" }} ); return 1;'); time.sleep(2); a, b = host(MUSIC + RM), cs(MUSIC + RM); print("music", act, "same" if a == b else "DIFFERENT", a, "|", b)
        cs('Stand( new Vector3( -320f, -180f, 43.3f ) * U, new Vector3( -300, -180, 44 ) * U ); return 1;'); time.sleep(1.5); cs(CLUB + 'c.GetType().GetMethod( "Ask" ).Invoke( c, new object[] { 14 } ); return 1;'); time.sleep(1); print("pressed from far away (must stay as it was):", host(CLUB + READ))
    elif w == "ground":
        P = {"downtown road": (-330, -262), "Route 9": (-60, -165), "beach": (-150, -1010), "quarry floor": (985, -345), "mud bowl": (905, 18), "green loop": (960, 60), "frozen pond": (95, 328.5), "snow summit": (17, 306), "farm field": (100, 640), "car wash": (-160, -56)}
        print(cs("var o = new List<string>(); " + " ".join(f'''{{ var tr = s.Trace.Ray( new Vector3( {x}f, {y}f, 400 ) * U, new Vector3( {x}f, {y}f, -20 ) * U ).WithoutTags( "player", "trigger", "water" ).Run(); o.Add( $"{n}: {{tr.Surface?.ResourceName}} on {{tr.GameObject?.Root.Name}} z {{tr.EndPosition.z / U:0.0}}" ); }}''' for n, (x, y) in P.items()) + ' o.Add( "fuel and wash areas: " + s.GetAllComponents<BoxCollider>().Count( b => b.IsTrigger && (b.GameObject.Tags.Has( "tw_gas" ) || b.GameObject.Tags.Has( "tw_carwash" )) ) ); return o;'))
    elif w == "bar":
        print(cs('''var c = s.GetAllObjects( true ).Where( g => g.Root.Name == "Music Bar" ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == "IronvaleClub" ); var keys = (List<GameObject>)c.GetType().GetProperty( "Keys" ).GetValue( c ); var m = keys[0].WorldPosition; Stand( new Vector3( m.x, m.y + 32, 43.2f * U ), m ); await Task.Delay( 700 ); var a = "looks at " + Hov() + " | " + Say( c ); c.GetType().GetMethod( "Ask" ).Invoke( c, new object[] { 0 } ); await Task.Delay( 900 ); return a + " -> " + Say( c );'''))
        print(cs('''return s.GetAllComponents<SoundPointComponent>().GroupBy( p => p.SoundEvent?.ResourceName ?? "MISSING" ).Select( g => $"{g.Count()}x {g.Key}" ).ToArray();'''))
    elif w == "errors":
        for f in ("sbox.log", "sbox-server.log"):
            p = ENGINE / "logs" / f
            if p.exists():
                bad = [q[:260] for q in p.read_text("utf-8", "replace").splitlines() if re.search(r"Exception|ironvale_\w+\.csx|budget exceeded|Device lost", q)]; print(f, len(bad)); [print("  ", b) for b in bad[:12]]
