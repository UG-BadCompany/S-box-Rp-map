"""LEAD ONLY. Everything between "bake.py is finished" and "play scene ready with shells". Reads the play scene and the kit as they are now.
    python far_all.py                 all phases
    python far_all.py from compile    goes on at a phase: scan open build kit patch compile check scene windows
    python far_all.py dry             scan, open, build and crash test only: writes nothing into Assets, needs no editor (works on the present play scene)
    python far_all.py off             takes the shells out again and undoes the patches of the baked parts; kit: python far_patch.py kit undo
Nobody else may use the editor or change models: .build/hold.txt must exist, and SB_FIRST=1 is set here. Every step prints a line at least every 20 s; without any progress for
8 minutes a step stops with a message. Times and results also go to .build/opt/far_all.log. After a stop: repair, then "from <phase>"."""
import json, os, shutil, subprocess, sys, threading, time
from pathlib import Path
os.environ["SB_FIRST"] = "1"
from opt_read import read, R, O   # noqa: E402
from sb import call   # noqa: E402
T, A, F = R / "tools", R / "ironvale_county" / "Assets", O / "far"; LOG = O / "far_all.log"; t0 = time.time(); lock = threading.Lock(); PHASES = "scan open build kit patch compile check scene windows".split()


def say(*a):
    with lock:
        line = f"{time.strftime('%H:%M:%S')} +{time.time() - t0:5.0f}s " + " ".join(map(str, a)); print(line, flush=True); open(LOG, "a", encoding="utf-8").write(line + "\n")


def script(*cmd, still=480):
    """Runs a python tool; shows the last line of a Blender log every 20 s; stops it when nothing moves any more."""
    name = " ".join(cmd); start = time.time(); out = O / f"_run_{abs(hash(name)) % 10 ** 8}.txt"; h = open(out, "w", encoding="utf-8"); p = subprocess.Popen([sys.executable, "-u", *cmd], cwd=T, stdout=h, stderr=subprocess.STDOUT); seen, moved, told = "", time.time(), time.time(); log = R / ".build" / "blender" / f"{Path(cmd[1]).stem if len(cmd) > 1 else 'x'}_{p.pid}.log"
    while p.poll() is None:
        time.sleep(1); src = log if cmd[0] == "blender_run.py" and log.exists() else out; text = src.read_text("utf-8", errors="replace").strip(); line = text.splitlines()[-1][:150] if text else ""
        if text != seen: seen, moved = text, time.time()
        if time.time() - told > 20: say("  ...", name, "|", line); told = time.time()
        if time.time() - moved > still: p.kill(); raise SystemExit(f"{name}: no progress for {still} s. If it was Blender, end its process by hand.")
    h.close(); text = out.read_text("utf-8", errors="replace").strip(); out.unlink(missing_ok=True)
    if p.returncode or "Traceback" in text: say(text[-1500:]); raise SystemExit(f"{name} failed")
    say("done", name, f"{time.time() - start:.0f} s |", text.splitlines()[-1][:230] if text else ""); return text


def cs(name):
    code, out, err = call("run_csharp", {"path": str(T / name)}, timeout=280)
    if code: raise SystemExit(f"{name} failed: {(err or out)[:900]}")
    return json.loads(out) if out.startswith("{") else out


def compile_(files, what):
    """files: paths under Assets, materials first."""
    files = [str(f).replace("\\", "/") for f in files]; (O / "compile.txt").write_text("\n".join(files), "utf-8"); best, moved, start = 10 ** 9, time.time(), time.time()
    while True:
        try: r = cs("far_compile.cs")
        except SystemExit as e:   # the editor is busy with its own content build: not an error as long as files move
            if "timed out" not in str(e) or time.time() - moved > 900: raise
            say("  compile", what, "editor busy, waiting"); time.sleep(20); continue
        say("  compile", what, f"{r['total'] - r['waiting']}/{r['total']}", f"here {r['compiledHere']}, by the editor {r['compiledByEditor']}", r["example"] or "")
        if not r["waiting"]: say("done compile", what, f"{time.time() - start:.0f} s"); return
        if r["waiting"] < best: best, moved = r["waiting"], time.time()
        if time.time() - moved > 480: raise SystemExit(f"compile {what}: {r['waiting']} files do not move, e.g. {r['example']}. Look at the editor's console; then: far_all.py from {what}")


def scan():
    for c in (["opt_scene.py"], ["opt_inventory.py", "models"], ["opt_inventory.py", "materials"], ["opt_inventory.py", "textures"], ["far_export.py"]): script(*c)
    n = sum(o["root"] == "Elevators" for o in json.loads((O / "far_objects.json").read_text())); say("objects under the root Elevators, left alone:", n)
    if not n and "dry" not in sys.argv: raise SystemExit("the play scene has no root \"Elevators\": is this the new bake?")


def open_(): script("blender_run.py", "far_open.py"); script("opt_indoor.py")


def build():
    """Two Blenders beside each other, each half of the cells; a half that stopped for time goes on."""
    err = []

    def half(i):
        try:
            text = script("blender_run.py", "far_build.py", "--", "all", "fresh", f"part={i}/2")
            while "STOPPED for time" in text: text = script("blender_run.py", "far_build.py", "--", "all", f"part={i}/2")
        except SystemExit as e: err.append(e)
    th = [threading.Thread(target=half, args=(i,)) for i in (0, 1)]; [t.start() for t in th]; [t.join() for t in th]
    if err: raise err[0]
    script("blender_run.py", "far_build.py", "--", "join")
    if "crash []" not in script("far_test.py"): raise SystemExit("a shell kills the compiler: see far_test.py")


def kit():
    script("far_patch.py", "kit", "write"); compile_([p.relative_to(A) for d in ("ironvale_kit", "ironvale_living") for p in sorted((A / "models" / d).glob("*.vmdl"))], "kit")


def shells(): return [k for k, v in json.loads((F / "cells.json").read_text()).items() if "ids" in v]


def patch():
    script("far_patch.py", "merge", "write"); script("far_patch.py", "pieces", "write"); script("far_patch.py", "whole", "write"); n = 0
    for f, d in [(F / x, A / "materials" / "ironvale_far") for x in ("far_color.png", "far_rough.png", "far.vmat")] + [(F / f"cell_{k}.vmdl", A / "models" / "ironvale" / "far") for k in shells()]:
        d.mkdir(parents=True, exist_ok=True); t = d / f.name
        if not t.exists() or t.read_bytes() != f.read_bytes(): shutil.copyfile(f, t); n += 1
    say("shell files copied", n)
    for x in ("cells_parts.json", "cells_installed.json"): shutil.copyfile(F / "cells.json", F / x)   # what far_fix.py starts from
    shutil.copyfile(F / "fields.json", F / "fields_installed.json")


def compile_all():
    compile_(["materials/ironvale_far/far.vmat"], "material"); compile_([f"models/ironvale/far/cell_{k}.vmdl" for k in shells()], "shells"); compile_(list(json.loads((O / "geo.json").read_text())), "pieces"); from far_patch import whole; compile_(whole(), "whole")


def check():
    """Reads the compiled files back: does every model have the levels it should have? Before the scene is touched."""
    P = json.loads((F / "pieces.json").read_text()); bad = []
    for n, d in zip(P, read("m", [A / (n + "_c") for n in P], "chk")):
        if d.get("lods") != 2 or any(m["lod"] & 2 and m["group"] & d["groups"] for m in d["meshes"]) or not any(m["lod"] & 1 and m["group"] & d["groups"] for m in d["meshes"]): bad.append(n)
    for k, d in zip(shells(), read("m", [A / f"models/ironvale/far/cell_{k}.vmdl_c" for k in shells()], "chk")):
        if d.get("lods", 0) < 2 or any(m["lod"] & 1 for m in d["meshes"]): bad.append("shell " + k)
    K = [p for p in sorted((A / "models" / "ironvale_kit").glob("*.vmdl")) if '"gone"' in p.read_text("utf-8")]
    for p, d in zip(K, read("m", [str(p) + "_c" for p in K], "chk")):
        if d.get("lods") != len(d.get("switch", [])) or any(m["lod"] >> (d["lods"] - 1) & 1 and m["group"] & d["groups"] for m in d["meshes"]): bad.append(p.stem)
    say("checked", len(P), "baked parts,", len(shells()), "shells,", len(K), "kit models; wrong:", len(bad), bad[:6])
    if bad: raise SystemExit("not going on: compile these again (touch the .vmdl), then far_all.py from compile")


def scene(mode="on"):
    (F / "mode.txt").write_text(mode)
    for _ in range(60):
        code, out, err = call("call_tool", {"name": "open_scene", "arguments": {"path": "scenes/ironvale_play.scene"}})
        if not code: break
        time.sleep(2)
    else: raise SystemExit(err or out)
    say(cs("far_scene.cs"))
    for i in range(80):
        if cs("compile_play.cs") == "compiled": break
        if i % 5 == 0: say("  play scene compile: waiting")
        time.sleep(3)
    else: raise SystemExit("the play scene does not compile: python far_all.py from scene")
    size = (A / "scenes" / "ironvale_play.scene_c").stat().st_size / 1048576; say(f"compiled play scene {size:.1f} MB")
    if size > 120: raise SystemExit("play scene too big: do not host it")



def windows():
    """Lit windows and light pools seen from afar at night (far_windows.py): reads the windows in the master, joins the day and night script of the play scene, saves, compiles."""
    script("far_windows.py", still=900)


if __name__ == "__main__":
    args = sys.argv[1:]; run = dict(scan=scan, open=open_, build=build, kit=kit, patch=patch, compile=compile_all, check=check, scene=scene, windows=windows); todo = ["scan", "open", "build"] if "dry" in args else PHASES[PHASES.index(args[1]):] if args[:1] == ["from"] else PHASES
    if "dry" not in args and not (R / ".build" / "hold.txt").exists(): raise SystemExit("first write .build/hold.txt, so that no agent uses the editor")
    if args == ["off"]: script("far_windows.py", "off"); scene("off"); script("far_patch.py", "pieces", "undo"); compile_(list(json.loads((F / "pieces.json").read_text())), "pieces"); sys.exit()
    err = []; side = None
    if "build" in todo and "kit" in todo:   # the kit compiles in the editor while Blender works beside it
        def aside():
            try: kit()
            except BaseException as e: err.append(e)
        side = threading.Thread(target=aside)
    for p in todo:
        if p == "kit" and side: say("waiting for the kit"); side.join()
        if err: raise err[0]
        if p == "kit" and side: continue
        say("==", p)
        if p == "build" and side: side.start()
        run[p]()
    say("READY in", round((time.time() - t0) / 60, 1), "minutes" if "dry" not in args else "minutes (dry: nothing installed)")
