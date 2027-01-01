"""The map in the REAL game, with the editor closed: a server without graphics loads the project from disk, the real game joins it. Nothing is uploaded.
    python true_test.py start      server and game up, waits until the map is loaded; pids in .build/server.pid and .build/client.pid
    python true_test.py stop       closes both and removes the test project file
Close the editor first (it needs the same graphics card and port). Then: opt_measure.py run <client pid> <label> day|night, client.py <pid> cs <file>.
How it works (found 2026-12-30): the project is an addon and has no start scene, so a second .sbproj of type "game" is put beside it for the test.
A map makes no lobby of its own, so one is opened over -mcp, and the server is marked as a developer's, as the editor does: otherwise the game looks for "local.ironvale_test" online."""
import json, subprocess, sys, time
from sb import CLI, ENGINE, ROOT
B = ROOT / ".build"; PROJ = ROOT / "ironvale_county" / "ironvale_test.sbproj"
CONFIG = {"Title": "Ironvale Test", "Type": "game", "Org": "local", "Ident": "ironvale_test", "Schema": 1, "IncludeSourceFiles": False, "PackageReferences": [], "Metadata": {"StartupScene": "scenes/ironvale_play.scene", "MaxPlayers": 8, "MinPlayers": 1}}
LOBBY = '''Networking.CreateLobby( new Sandbox.Network.LobbyConfig { MaxPlayers = 8, Privacy = Sandbox.Network.LobbyPrivacy.Private, Name = "IronvaleTest" } );
var F = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
var sys = typeof( Networking ).GetProperties( F ).FirstOrDefault( p => p.PropertyType.Name == "NetworkSystem" )?.GetValue( null ) ?? typeof( Networking ).GetFields( F ).First( p => p.FieldType.Name == "NetworkSystem" ).GetValue( null );
sys.GetType().GetProperty( "IsDeveloperHost", F ).SetValue( sys, true ); return Game.ActiveScene?.Name;'''
STATE = 'var s = Game.ActiveScene; return new { scene = s?.Name, objects = s?.GetAllObjects( false ).Count() ?? 0, bad = s?.GetAllComponents<ModelRenderer>().Count( r => r.Model is null || r.Model.IsError ) };'


def cs(pid, name, text):
    p = B / f"_tt_{name}.cs"; p.write_text(text, "utf-8")
    try: return subprocess.run([str(CLI), "--connect", str(pid), "--call", "run_csharp", json.dumps({"path": str(p)})], capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=90).stdout.strip()
    except subprocess.TimeoutExpired: return ""


def until(pid, name, text, word, seconds):
    end = time.time() + seconds
    while time.time() < end:
        out = cs(pid, name, text)
        if word(out): return out
        time.sleep(5)
    raise SystemExit(f"{name}: no answer in {seconds} s, last: {out[:300]}")


def stop():
    for f in ("client.pid", "server.pid"):
        p = B / f
        if p.exists(): subprocess.run(["taskkill", "/F", "/PID", p.read_text().strip()], capture_output=True); p.unlink()
    if PROJ.exists(): PROJ.unlink()


if sys.argv[1] == "stop": stop()
else:
    if "sbox-dev.exe" in subprocess.run(["tasklist"], capture_output=True, text=True).stdout: raise SystemExit("close the editor first")
    stop(); PROJ.write_text(json.dumps(CONFIG, indent=2), "ascii")
    s = subprocess.Popen([str(ENGINE / "sbox-server.exe"), "+game", str(PROJ), "+net_allow_local", "1", "+hostname", "IronvaleTest", "-mcp"], cwd=ENGINE, creationflags=subprocess.CREATE_NEW_CONSOLE); (B / "server.pid").write_text(str(s.pid))
    time.sleep(30); until(s.pid, "wait", "return Game.ActiveScene?.Name;", lambda o: "ironvale_play" in o, 180); print("server:", cs(s.pid, "lobby", LOBBY))
    c = subprocess.Popen([str(ENGINE / "sbox.exe"), "-joinlocal", "+instanceid", "1", "-sw", "-w", "1920", "-h", "1080", "-mcp"], cwd=ENGINE); (B / "client.pid").write_text(str(c.pid)); t = time.time()
    time.sleep(40); print("player:", until(c.pid, "state", STATE, lambda o: '"ironvale_play"' in o, 420), f"{time.time() - t:.0f} s")
