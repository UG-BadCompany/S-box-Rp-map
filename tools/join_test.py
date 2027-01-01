"""Does a joined player see the same as the host? Needs true_test.py start (server + joined game). python join_test.py
Changes the state on the server (theater, range, clock, elevator) and compares both sides; then the joined player asks the theater for something himself."""
import json, re, sys, time
from sb import ROOT
from perf_views_lib import run
B = ROOT / ".build"; HOST, GUEST = ((B / f).read_text().strip() for f in ("server.pid", "client.pid"))
HEAD = '''var s = Game.ActiveScene; using var scope = s.Push(); const float U = 39.37008f; var F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
Component Our( string n ) => s.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == n ); string Get( Component c, params string[] n ) => string.Join( " ", n.Select( x => { var v = c.GetType().GetProperty( x, F ).GetValue( c ); return x + "=" + (v is double d ? d.ToString( "0.0" ) : v); } ) );
GameObject Lift() => s.GetAllObjects( true ).First( g => g.Name == "Lift Sixty Market" ); GameObject Cab() => Lift().Children.First( g => g.Name == "Cab" ); '''
READ = {
    "theater": 'return Get( Our( "IronvaleTheater" ), "ScreenDown", "VideoCode", "Showing", "Paused", "LightsTurned" );',
    "range": 'return Get( Our( "IronvaleRange" ), "Marks", "RunnerOn", "RunnerSpeed", "PistolShow", "RifleShow" );',
    "clock": 'return Get( Our( "IronvaleClockControl" ), "Custom", "Stopped", "Blackout", "AnchorHour" );',
    "elevator": 'return $"cab {Cab().WorldPosition.z / U:0.0} m";',
}
n = 0; faults = []


def cs(pid, text):
    global n; n += 1; p = B / f"_join{n % 4}.cs"; p.write_text(HEAD + text, "utf-8"); return str(run(pid, "run_csharp", {"path": str(p)})).strip()


def same(what, step, wait=2.0):
    time.sleep(wait); a, b = cs(HOST, READ[what]), cs(GUEST, READ[what]); ok = a == b and "xception" not in a and a != ""
    print("same " if ok else "DIFFERENT", f"{what}, {step}:", a if ok else f"\n   host  {a}\n   guest {b}", flush=True)
    if not ok: faults.append(f"{what}, {step}")


print("host ", cs(HOST, 'return $"{s.Name}, host {Networking.IsHost}, objects {s.GetAllObjects( false ).Count()}";'))
print("guest", cs(GUEST, 'return $"{s.Name}, host {Networking.IsHost}, objects {s.GetAllObjects( false ).Count()}, bad models {s.GetAllComponents<ModelRenderer>().Count( r => r.Model is null || r.Model.IsError )}";'))
for w in READ: same(w, "at the start", 0)
for act in (0, 1, 2):
    print("range", act, cs(HOST, f'var c = Our( "IronvaleRange" ); c.GetType().GetMethod( "Press", F ).Invoke( c, new object[] {{ {act}, RealTime.GlobalNow }} ); return "pressed";')); same("range", f"button {act}")
cs(HOST, 'var t = Our( "IronvaleDayNight" ).GetType().Assembly.GetTypes().First( q => q.Name == "IronvaleTime" ); t.GetMethod( "Night" ).Invoke( null, null ); return 1;'); same("clock", "night asked for")
before = cs(GUEST, READ["elevator"]); cs(HOST, 'Lift().Components.GetAll<Sandbox.Mapping.Button>( FindMode.EverythingInSelfAndDescendants ).First( b => b.GameObject.Name == "Go3" ).TurnOn(); return 1;'); same("elevator", "sent to floor 3", 14)
if cs(GUEST, READ["elevator"]) == before: faults.append("the elevator did not move for the guest"); print("the elevator did not move for the guest:", before)
seen = cs(GUEST, READ["theater"])
cs(GUEST, 'var c = Our( "IronvaleTheater" ); c.GetType().GetMethod( "Ask", F ).Invoke( c, new object[] { 10, "g4mHPeMGTJM" } ); return 1;'); same("theater", "the guest starts a film", 6)
if cs(HOST, READ["theater"]) == seen: faults.append("the guest's film did not reach the host"); print("the guest's film did not reach the host")
print("FAULTS: " + "; ".join(faults) if faults else "no differences")
