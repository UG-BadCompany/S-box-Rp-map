"""What fills the video memory of the running game: every allocation with its name. python vram_look.py <label>   -> .build/opt/measure/vram_<label>.tsv and a table"""
import collections, re, subprocess, sys
from sb import ROOT
B = ROOT / ".build"; PID = (B / "client.pid").read_text().strip(); T = B / "opt" / "measure" / f"vram_{sys.argv[1]}.tsv"; T.parent.mkdir(exist_ok=True)
(B / "_vram.cs").write_text(f'''var F = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic; var t = typeof( GameObject ).Assembly.GetType( "Sandbox.Diagnostics.GpuMemoryMap" ); var m = t.GetMethod( "Capture", F ).Invoke( null, null ); object G( object o, string n ) => o.GetType().GetField( n, F )?.GetValue( o ) ?? o.GetType().GetProperty( n, F )?.GetValue( o );
var rows = new List<string>(); int nb = 0; foreach ( var b in G( m, "Blocks" ) as System.Collections.IEnumerable ) {{ nb++; foreach ( var a in G( b, "Allocations" ) as System.Collections.IEnumerable ) rows.Add( "p\\t" + G( a, "Kind" ) + "\\t" + G( a, "Size" ) + "\\t" + G( a, "Name" ) ); }} foreach ( var a in G( m, "Dedicated" ) as System.Collections.IEnumerable ) rows.Add( "d\\t" + G( a, "Kind" ) + "\\t" + G( a, "Size" ) + "\\t" + G( a, "Name" ) );
System.IO.File.WriteAllLines( @"{T}", rows ); return new {{ blocks = nb, blockMB = (long)G( m, "BlockBytes" ) >> 20, usedMB = (long)G( m, "UsedBytes" ) >> 20, dedicatedMB = (long)G( m, "DedicatedBytes" ) >> 20, driverMB = (long)G( m, "DriverUsage" ) >> 20, budgetMB = (long)G( m, "DriverBudget" ) >> 20 }};''', "utf-8")
print(subprocess.run([sys.executable, "client.py", PID, "cs", str(B / "_vram.cs")], capture_output=True, text=True, encoding="utf-8", errors="replace").stdout)
kind, name, n = collections.Counter(), collections.Counter(), collections.Counter()
for l in T.read_text("utf-8").splitlines():
    _, k, s, a = (l.split("\t") + ["", ""])[:4]; s = int(s) / 1048576; kind[k] += s; a = re.sub(r"[0-9a-f]{8,}", "#", a); g = "/".join(a.split("/")[:3]) if "/" in a else re.sub(r"\d+", "n", a); name[(k, g)] += s; n[(k, g)] += 1
print({k: round(v) for k, v in kind.items()})
for g, s in name.most_common(34): print(f"{s:7.0f} MB {n[g]:6}  {g[0]:13} {g[1][:110]}")
