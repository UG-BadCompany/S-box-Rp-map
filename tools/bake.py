"""Bake the editable master scene into scenes/ironvale_play.scene, the version to play, host and publish.

Why: raw editable meshes make the join snapshot 413 MB, above the engine's 256 MB limit, so joining players get an empty map.
Usage: python bake.py [root name ...]   (no names: everything; unchanged models are reused)
"""
import json, shutil, sys, time
from sb import ROOT, PROJECT, call

WORK = ROOT / ".build" / "bake"; WORK.mkdir(parents=True, exist_ok=True)
SCENES = PROJECT / "Assets" / "scenes"


def cs(name):
    code, out, err = call("run_csharp", {"path": str(ROOT / "tools" / name)})
    if code:
        raise SystemExit(f"{name} failed: {(err or out)[:900]}")
    return json.loads(out) if out.startswith(("{", "[")) else out


def open_scene(path):
    for _ in range(90):  # a newly written scene takes a moment to be registered and compiled
        code, out, err = call("call_tool", {"name": "open_scene", "arguments": {"path": path}})
        if not code:
            return
        time.sleep(2)
    raise SystemExit(err or out)


start = time.time()
open_scene("scenes/ironvale_county.scene")
print("master saved:", cs("save.cs"), flush=True)
roots = sys.argv[1:] or [r["Name"] for r in cs("audit.cs") if r["meshes"] and r["Name"] != "Block"]  # loose shapes drawn by hand stay in the master only
if not sys.argv[1:]:
    for f in WORK.glob("*.json"):
        f.unlink()
for r in roots:
    (WORK / "root.txt").write_text(r, "utf-8")
    print(cs("bake_models.cs"), flush=True)
while True:  # works in slices, so that one call never exceeds the time limit
    result = cs("bake_text.cs")
    print(result, flush=True)
    if not (isinstance(result, dict) and result.get("partial")):
        break
models = {e["model"] for e in json.loads((WORK / "lettering.txt").read_text("utf-8-sig"))} | {e["model"] for f in WORK.glob("*.json") for e in json.loads(f.read_text("utf-8-sig"))}
deadline = time.time() + 1500
while True:
    waiting = [m for m in models if not (PROJECT / "Assets" / (m + "_c")).exists()]
    print(f"{len(models) - len(waiting)}/{len(models)} compiled", flush=True)
    if not waiting:
        break
    if time.time() > deadline:
        raise SystemExit(f"not compiled: {waiting[:5]}")
    time.sleep(10)
play = SCENES / "ironvale_play.scene"
code, out, err = call("call_tool", {"name": "close_scene", "arguments": {"scene": "scenes/ironvale_play.scene", "discardChanges": True}})
print("close old play scene:", (err or "ok")[:120], flush=True)  # an error is normal when it was not open
shutil.copyfile(SCENES / "ironvale_county.scene", play)
play.touch()
shutil.copyfile(SCENES / "ironvale_county.scene_d", SCENES / "ironvale_play.scene_d")
for _ in range(60):  # never open a stale compile of the previous copy
    state = cs("compile_play.cs")
    if state == "compiled":
        break
    time.sleep(3)
else:
    raise SystemExit(f"play scene: {state}")
open_scene("scenes/ironvale_play.scene")
print(cs("bake_scene.cs"), flush=True)
for _ in range(60):  # the game runs the compiled file, so it must be compiled again after the swap
    if cs("compile_play.cs") == "compiled":
        break
    time.sleep(3)
size = (SCENES / "ironvale_play.scene_c").stat().st_size / 1048576
print(f"compiled play scene: {size:.1f} MB")
if size > 120:
    raise SystemExit("play scene still carries raw geometry: do not host it")
print("seconds", round(time.time() - start))
