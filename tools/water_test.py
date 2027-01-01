"""Measures the cheap water in play mode, on the host in the editor or on a joined client.  python water_test.py perf|look|script [client pid]     (the lead's queue: set SB_FIRST=1)
perf: draw calls and graphics time with real water everywhere, plain surfaces, and neither. look: pictures (docs/shots/water_*.png). script: walks the camera past the lake and says which water is on."""
import json, re, shutil, statistics, sys, time
from pathlib import Path
from sb import ROOT, call
import perf_views_lib as lib

sys.stdout.reconfigure(encoding="utf-8", errors="replace"); what = sys.argv[1]; pid = sys.argv[2] if len(sys.argv) > 2 else None
VIEWS = {"pier": "-5512,-41732,630/0,90,0", "lake": "40787,28937,4990/0,150,0", "lake_far": "24400,18900,7100/14,48,0", "lake_shore": "39000,24900,5010/3,115,0", "pool": "-6890,-23950,1965/12,-115,0"}
FIND = 's.GetAllObjects( false ).Where( g => g.Root?.Name == "Cheap Water" || g.Name is "Corrow Lake" or "Cavern pool" ).ToArray()'


def run(tool, args=None):
    if pid: return lib.run(pid, tool, args)
    out = call(tool, args)[1]
    try: return json.loads(out)
    except ValueError: return out


def cs(text):
    p = ROOT / ".build" / "_water_test.cs"; p.write_text("var s = Game.ActiveScene; if ( !Game.IsPlaying ) throw new Exception( \"not playing\" ); using var scope = s.Push();\n" + text, "utf-8"); return run("run_csharp", {"path": str(p)})


def view(name): (ROOT / ".build" / "cam.txt").write_text(VIEWS[name], "utf-8"); return run("run_csharp", {"path": str(ROOT / "tools" / "cam.cs")})


def mode(m):
    """real, plain, none: by hand, with the component asleep; auto: the component decides."""
    return cs('var a = ' + FIND + '; var c = s.GetAllObjects( false ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == "IronvaleWater" ); c.Enabled = false; ' + (
        'c.Enabled = true; ' if m == "auto" else f'foreach ( var g in a ) {{ bool real = g.Name is "Corrow Lake" or "Cavern pool"; if ( real ) g.Enabled = {str(m == "real").lower()}; else if ( g.Name.EndsWith( "surface" ) ) g.Enabled = {str(m == "plain").lower()}; else if ( g.Name.EndsWith( "swimming" ) ) g.Enabled = {str(m != "real").lower()}; }} ') +
        'await System.Threading.Tasks.Task.Delay( 700 ); return string.Join( ", ", a.Where( g => g.Active && g.Name != "Cheap Water" ).Select( g => g.Name ) );')


def measure():
    rows = []
    for _ in range(5):
        p = run("perf_overview")
        if isinstance(p, dict): rows.append((p["DrawCalls"], p["Gpu"]["AvgMs"], p["CpuWork"]["AvgMs"], p["Fps"], p["Triangles"]))
        time.sleep(1)
    return [round(statistics.median(c), 1) for c in zip(*rows)] if rows else ["no answer"]


if what == "perf":
    for v in ("pier", "lake"):
        view(v); time.sleep(4)
        for m in ("real", "plain", "none", "real", "plain"): on = mode(m); time.sleep(4); print(f"{v:5} {m:6} draws, graphics ms, processor ms, fps, triangles: {measure()}   on: {on}", flush=True)
    print(mode("auto"))
elif what == "look":
    for v in ("lake", "lake_shore", "lake_far", "pool"):
        view(v)
        for m in ("real", "plain"):
            mode(m); time.sleep(2.5); r = run("camera_screenshot", {"width": 1280, "height": 720}) if not pid else run("camera_screenshot", {})
            files = re.findall(r"[A-Za-z]:[^\r\n\"]+?\.png", str(r).replace("\\\\", "\\"))
            if files: shutil.copyfile(files[-1], ROOT / "docs" / "shots" / f"water_{v}_{m}.png"); print(f"water_{v}_{m}.png")
            else: print(v, m, str(r)[:300])
    print(mode("auto"))
else:
    print(mode("auto"))
    for d, z in ((400, 130), (120, 130), (95, 130), (85, 130), (95, 130), (102, 130), (110, 130), (0, 130), (0, 270), (0, 290), (0, 330), (0, 130), (500, 130)):
        (ROOT / ".build" / "cam.txt").write_text(f"{(1060 + d) * 39.37:.0f},{745 * 39.37:.0f},{z * 39.37:.0f}/0,180,0", "utf-8"); run("run_csharp", {"path": str(ROOT / "tools" / "cam.cs")}); time.sleep(1.4)
        print(f"{d:4} m from the edge, camera {z - 124:4} m above:", cs("var a = " + FIND + '; return string.Join( ", ", a.Where( g => g.Active && g.Name.StartsWith( "Corrow" ) ).Select( g => g.Name ) );'))
