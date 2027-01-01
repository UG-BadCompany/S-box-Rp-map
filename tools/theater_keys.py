"""The theater panel with the REAL key E in the running game: python theater_keys.py [key ...] [pid=NUMBER]     default: screen lights pause play stop
The player is put in front of the panel and turned to the key, then press_key.ps1 presses E in the game's window."""
import subprocess, sys, time
from pathlib import Path
sys.argv, args = [sys.argv[0], "none"] + [a for a in sys.argv[1:] if a.startswith("pid=")], [a for a in sys.argv[1:] if not a.startswith("pid=")] or ["screen", "lights", "stop"]
from sandbox_test import cs, PID
HERE = Path(__file__).resolve().parent
BASE = '''var c = Our( "IronvaleTheater" ); var keys = (List<GameObject>)c.GetType().GetProperty( "PostButtons" ).GetValue( c ); GameObject Key( string n ) => keys.First( k => k.Name == "Cinema key " + n ); void Go( string n ) { var k = Key( n ); var mid = k.Components.Get<ModelRenderer>().Bounds.Center; var p = Key( "play" ).WorldPosition + Key( "play" ).WorldRotation * new Vector3( 0, -1, 0 ) * 35; Stand( p.WithZ( 44.2f * U + 1 ), mid ); } '''
for a in args:
    if a == "film": print("film", cs(BASE + 'c.GetType().GetMethod( "Ask" ).Invoke( c, new object[] { 10, "g4mHPeMGTJM" } ); await Task.Delay( 8000 ); return Say( c );')); continue
    if a.startswith("wait"): time.sleep(float(a[4:])); continue
    before = cs(BASE + f'Go( "{a}" ); await Task.Delay( 700 ); Go( "{a}" ); await Task.Delay( 300 ); return "looks at " + Hov() + " | " + Say( c );')
    r = subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", str(HERE / "press_key.ps1"), "-key", "E", "-processId", PID], capture_output=True, text=True).stdout.strip(); time.sleep(1.3)
    print(f"{a}: {r}\n   before: {before}\n   after:  {cs(BASE + 'return Say( c );')}", flush=True)
