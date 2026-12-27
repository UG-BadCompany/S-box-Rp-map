"""Install every facepunch package the build scripts mention into the project.

Cloud.Load alone only mounts a package for the current session: after a restart its models are errors.
AssetSystem.InstallAsync installs into the project, and saved scenes then record the package reference.
Run after adding assets to any script, then rebuild and save.
"""
import json, re, sys
from sb import ROOT, call

catalog = json.loads((ROOT / "docs" / "facepunch_catalog.json").read_text("utf-8"))
known = {k.split(".", 1)[1] for k in catalog}
skip = {"gallery.cs", "kit_check.cs", "probe_api.cs"}
wanted = set()
for f in (ROOT / "tools").glob("*.cs"):
    if f.name in skip:
        continue
    text = f.read_text("utf-8-sig")
    wanted |= {w for s in re.findall(r'"([^"\n]*)"', text) for w in re.findall(r"[a-z0-9_]+", s) if w in known}
    wanted |= set(re.findall(r"facepunch\.([a-z0-9_]+)", text))
    wanted |= {w for block in re.findall(r'Models\(\s*@?"([^"]*)"', text) for w in block.split() if "/" not in w}
# Terrain materials are not in the model/material catalogue.
wanted |= set(re.findall(r'"(terrain_[a-z0-9_]+)"', (ROOT / "tools" / "world.cs").read_text("utf-8-sig")))
wanted |= {w for w in sys.argv[1:]}
script = """
var ids = Json.Deserialize<string[]>( @"%s" );
var gate = new SemaphoreSlim( 6 ); var bad = new List<string>(); var sw = System.Diagnostics.Stopwatch.StartNew();
await Task.WhenAll( ids.Select( async id => { await gate.WaitAsync( cancellationToken ); try { var a = await Editor.AssetSystem.InstallAsync( "facepunch." + id ); if ( a is null ) bad.Add( id ); } catch ( Exception e ) { bad.Add( id + ": " + e.Message ); } finally { gate.Release(); } } ) );
return new { requested = ids.Length, installed = Editor.AssetSystem.GetInstalledPackages().Count(), bad, seconds = sw.Elapsed.TotalSeconds };
""" % json.dumps(sorted(wanted)).replace('"', '""')
path = ROOT / ".build" / "_install.cs"
path.write_text(script, "utf-8")
code, out, err = call("run_csharp", {"path": str(path)})
print(out, err)
sys.exit(code)
