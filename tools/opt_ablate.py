"""Test client only: what costs graphics time in a view? Switches one kind of thing off at a time and measures, then puts it back.
    python opt_ablate.py <client pid> <x,y,z/pitch,yaw,roll> [kind ...]"""
import statistics
import sys
import time

from perf_views_lib import camera, run
from sb import ROOT

pid, view, *kinds = sys.argv[1:]
KINDS = {
    "lamps": 'a.OfType<PointLight>().Cast<Component>().Concat( a.OfType<SpotLight>() )',
    "sun shadow": 'a.OfType<DirectionalLight>()',
    "water": 'a.Where( c => c.GetType().Name.Contains( "Water" ) )',
    "terrain": 'a.OfType<Terrain>()',
    "post effects": 'a.Where( c => c.GetType().BaseType?.Name is "PostProcess" or "BasePostProcess`1" || c.GetType().Name is "Bloom" or "AmbientOcclusion" or "Tonemapping" or "Sharpen" or "ScreenSpaceReflections" )',
    "fog and probes": 'a.Where( c => c.GetType().Name.Contains( "Fog" ) || c.GetType().Name.Contains( "Probe" ) )',
    "particles": 'a.Where( c => c.GetType().Name.Contains( "Particle" ) )',
    "models": 'a.OfType<ModelRenderer>()',
}


def cs(text):
    p = ROOT / ".build" / "opt" / "_ablate.cs"
    p.write_text(text, "utf-8")
    return run(pid, "run_csharp", {"path": str(p)})


def measure():
    time.sleep(4)
    rows = []
    for _ in range(3):
        p = run(pid, "perf_overview")
        if isinstance(p, dict):
            rows.append((p["Gpu"]["AvgMs"], p["Fps"], p["DrawCalls"]))
        time.sleep(1.2)
    return tuple(round(statistics.median(c), 1) for c in zip(*rows)) if rows else ("no answer",)


print("camera", camera(pid, view), flush=True)
time.sleep(4)
print("everything on: gpu ms, fps, draws", measure(), flush=True)
for k in kinds or KINDS:
    pick = f'var a = Game.ActiveScene.GetAllComponents<Component>().ToArray(); var hit = ({KINDS[k]}).Where( c => c.Enabled ).ToArray();'
    # remember what was on by a tag-free list kept in a file of ids, so that lamps that were off stay off
    n = cs(pick + ' System.IO.File.WriteAllText( @"' + str(ROOT / ".build" / "opt" / "_ablate.txt") + '", string.Join( "\\n", hit.Select( c => c.Id ) ) ); foreach ( var c in hit ) c.Enabled = false; return hit.Length;')
    print(f"without {k} ({n} off):", measure(), flush=True)
    cs('var ids = System.IO.File.ReadAllLines( @"' + str(ROOT / ".build" / "opt" / "_ablate.txt") + '" ).Where( l => l.Length > 0 ).Select( Guid.Parse ).ToHashSet(); int n = 0; foreach ( var c in Game.ActiveScene.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).Where( c => ids.Contains( c.Id ) ).ToArray() ) { c.Enabled = true; n++; } return n;')
print("everything back:", measure(), flush=True)
