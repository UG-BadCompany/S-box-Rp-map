"""LEAD ONLY, not run yet. The same views, the same way, before and after every step; perf_views.py's method with more views, day or night, and memory split.
    python opt_measure.py run <client pid> <label> [day|night] [part of a view name ...]      -> .build/opt/measure/<label>_<day|night>.json, raw numbers
    python opt_measure.py compare <label a> <label b> [day|night]                             differences per view
The pid is the second game client (sbox-cli --list shows it), the views are flown there with cam.cs, never in the editor. For the host's figures give the pid of the host.
Rules: 1920 x 1080 window on both, frame limit and vertical sync off (perf_overview's "LimitedBy" must not say so), same graphics preset (write its name into the label), editor
window minimised, card below 75 C, first a full round that is thrown away (textures and shaders load), then the round that counts. Three samples of 2 s, the middle one is used."""
import json, statistics, sys, time
from sb import ROOT
OUT = ROOT / ".build" / "opt" / "measure"; OUT.mkdir(parents=True, exist_ok=True)
VIEWS = {
    "Union Square": "-7300,-6200,1770/0,200,0", "Civic Avenue": "-13000,-14800,1770/-5,90,0", "Foundry St bank": "-13050,-6700,1770/-10,-48,0", "Bank tower inside": "-11417,-7300,3150/0,20,0",
    "Town Beach": "-1575,-38976,453/0,150,0", "Pier": "-5512,-41732,630/0,90,0", "Sable Heights": "39370,-33465,2739/0,180,0", "Birch Road": "-30827,17913,3020/0,180,0",
    "Foundry yard": "17900,-4300,1510/0,118,0", "Foundry Works": "17323,-8583,1498/0,190,0", "Blackpine forest": "-5512,-22047,3008/0,-60,0", "Lake cabins": "40787,28937,4990/0,150,0",
    "Casino hall": "-10370,-12504,1768/-3,310,0",
    "Casino tables": "-9669,-12913,1768/0,215,0",
    "Casino slots": "-9728,-12535,1768/0,215,0",
    "Casino lobby": "-10492,-11866,1768/-4,285,0",
    "Arcade corner a": "-5171,-36500,624/0,25,0",
    "Arcade corner b": "-4506,-36195,624/0,-155,0",
    "Beach to islands": "3500,-37500,560/1,-85,0", "Gun range": "-35535,-22760,2673/0,195,0", "Night club": "-7440,-4900,1420/3,160,0", "Fight club": "-19300,-10700,1560/2,60,0", "Mine haulage": "-31500,-36800,2670/0,0,0", "Island top": "13000,-104500,3700/6,-80,0",
    "Theater back row": "-6122,-8118,1815/-4,278,0",
    "Fuse dance floor": "-7480,-4760,1430/2,20,0", "Freight Room": "-11780,-2520,1770/2,160,0", "Mud bowl": "34300,1300,2950/4,200,0", "Mud park air": "39700,-7500,9000/28,95,0", "Snow summit": "670,12050,9790/6,60,0", "Merrow lighthouse": "9900,-99900,3950/2,120,0", "Air to the snow": "-13000,-5000,11000/8,40,0", "City overview": "-13000,-21500,12500/42,90,0", "Air 150 m over city": "-10900,-14200,7600/30,60,0", "Air whole map": "-39000,-47000,24000/25,45,0"}
NIGHT = '''var c = Game.ActiveScene.GetAllComponents<Component>().FirstOrDefault( q => q.GetType().Name == "IronvaleDayNight" ) ?? Game.ActiveScene.Components.GetAll( FindMode.EverythingInSelfAndDescendants ).FirstOrDefault( q => q.GetType().Name == "IronvaleDayNight" );
if ( c is null ) return "no day and night script here: only day can be measured"; c.Enabled = false; c.GetType().GetMethod( "Preview" ).Invoke( c, new object[] { HOURf, new Vector3( EYE ) } ); return "hour HOUR";'''
STATS = '''var s = Sandbox.Diagnostics.PerformanceStats.LastSecond; var f = typeof( Sandbox.Diagnostics.FrameStats ); var cur = f.GetProperties( System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic ).FirstOrDefault( p => p.PropertyType == f )?.GetValue( null ) ?? f.GetFields( System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic ).FirstOrDefault( p => p.FieldType == f )?.GetValue( null );
var o = new Dictionary<string, double>(); if ( cur is null ) return o; foreach ( var n in new[] { "ObjectsRendered", "ObjectsPreCull", "ObjectsCulledByScreenSize", "ObjectsCulledByOcclusion", "TrianglesRendered", "DrawCalls", "UnshadowedLightsInView", "ShadowMaps", "TexturePoolUsedBytes", "TexturePoolLimitBytes", "PendingStreamingRequests" } ) { var p = f.GetProperty( n ); if ( p is not null ) o[n] = Convert.ToDouble( p.GetValue( cur ) ); } return o;'''


def cs(pid, name, text):
    from perf_views_lib import run
    p = ROOT / ".build" / "opt" / f"_m_{name}.cs"; p.write_text(text, "utf-8"); return run(pid, "run_csharp", {"path": str(p)})


if sys.argv[1] == "run":
    from perf_views_lib import camera, run
    pid, label = sys.argv[2:4]; when = "night" if "night" in sys.argv[4:] else "day"; part = [a.lower() for a in sys.argv[4:] if a not in ("day", "night")]; res = {}
    for name, view in VIEWS.items():
        if part and not any(q in name.lower() for q in part): continue
        camera(pid, view); eye = ", ".join(v + "f" for v in view.split("/")[0].split(",")); note = cs(pid, "hour", NIGHT.replace("HOUR", "22" if when == "night" else "12").replace("EYE", eye)); time.sleep(6); rows = []
        for _ in range(3):
            p = run(pid, "perf_overview"); time.sleep(2)
            if isinstance(p, dict): rows.append(p)
        if not rows: print(name, "no answer"); continue
        m = sorted(rows, key=lambda p: p["Fps"])[len(rows) // 2]; r = res[name] = dict(fps=round(m["Fps"], 1), cpu=round(m["CpuWork"]["AvgMs"], 2), gpu=round(m["Gpu"]["AvgMs"], 2), p99=round(m["Frame"]["P99Ms"], 1), draws=m["DrawCalls"], tris=m["Triangles"], vram=round(m["Memory"]["VideoMemory"]["UsedMiB"]), limit=m["LimitedBy"], all=[round(p["Fps"]) for p in rows], stats=cs(pid, "stats", STATS), hour=str(note)[:80])
        print(f"{name:20}", {k: v for k, v in r.items() if k != "stats"}, flush=True)
    f = OUT / f"{label}_{when}.json"; f.write_text(json.dumps(res, indent=1)); print("written", f)
else:
    a, b = sys.argv[2:4]; when = "night" if "night" in sys.argv[4:] else "day"; A, B = (json.loads((OUT / f"{q}_{when}.json").read_text()) for q in (a, b)); print(f"{'view':20} {'frame ms':>18} {'gpu ms':>16} {'cpu ms':>16} {'draws':>18} {'thousand tris':>16} {'video MB':>14}")
    for n in [n for n in A if n in B]: x, y = A[n], B[n]; print(f"{n:20} {1000 / x['fps']:8.1f} -> {1000 / y['fps']:6.1f} {x['gpu']:6.1f} -> {y['gpu']:5.1f} {x['cpu']:6.1f} -> {y['cpu']:5.1f} {x['draws']:8} -> {y['draws']:6} {x['tris'] // 1000:6} -> {y['tris'] // 1000:5} {x['vram']:5} -> {y['vram']:5}")
    d = [1000 / A[n]["fps"] - 1000 / B[n]["fps"] for n in A if n in B]; print("median gain in ms a frame", round(statistics.median(d), 2), "worst view", round(min(d), 2))
