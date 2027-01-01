"""LEAD ONLY. Everything between the last area script and the finished play scene without waiting in between: area scripts, checks, finish_master.py, lamps, save, backup, release_build.py.
The editor must be open with the master as the active scene, not in play mode. Stops at the first fault.
    python release_chain.py <backup name> [area script ...]        log: .build/release_chain.log"""
import filecmp, os, re, shutil, subprocess, sys, time
from pathlib import Path
T = Path(__file__).resolve().parent; R = T.parent; B = R / ".build"; LOG = B / "release_chain.log"; os.environ["SB_FIRST"] = "1"
SC = R / "ironvale_county" / "Assets" / "scenes"; start = time.time()


def say(t):
    print(t, flush=True)
    with LOG.open("a", encoding="utf-8") as f: f.write(t + "\n")


def py(*args, tail=700, bad=r"Traceback|Exception|error CS\d+|timed out|No running editor"):
    t = time.time(); r = subprocess.run([sys.executable, *args], cwd=T, capture_output=True, text=True, encoding="utf-8", errors="replace"); out = (r.stdout + r.stderr).strip()
    say(f"== {time.strftime('%H:%M:%S')} +{time.time() - start:.0f}s {' '.join(args)}, exit {r.returncode}, {time.time() - t:.0f} s\n{out[-tail:]}")
    if r.returncode or re.search(bad, out): raise SystemExit("stopped at " + " ".join(args))
    return out


def cs(*files, **k): return py("sb.py", "cs", *files, **k)


if len(sys.argv) < 2: raise SystemExit(__doc__)
back = R / "backups" / sys.argv[1]
if back.exists(): raise SystemExit(f"{back} exists already")
state = cs(str(B / "_sess.cs"))
if '"IsPlaying": false' not in state or not re.search(r"ironvale_county\.scene .*active True", state): raise SystemExit("the master is not the active scene, or the editor is in play mode")
for a in sys.argv[2:]: cs("lib.cs", a)
if sys.argv[2:]:
    cs("lib.cs", "swap_cars.cs"); walk = cs("lib.cs", "escape_walk.cs", tail=2500)
    if walk.count("up ok / down ok") < 8: raise SystemExit("a fire escape cannot be climbed")
    ways = cs("lib.cs", "sec_walk.cs", tail=4000)
    if ways.count("open ok / back ok") < 29: raise SystemExit("a secret route is blocked")
cs("lib.cs", "brand.cs")   # the area scripts of today remove the Aether signs
py("finish_master.py", tail=1500); cs("lib.cs", "leftovers.cs"); cs("lib.cs", "no_vehicles.cs"); cs("lib.cs", "drive.cs"); cs("lib.cs", "club_music.cs"); cs("lib.cs", "room_sound.cs", bad=r"Traceback|Exception|error CS\d+|timed out|No running editor|not compiled yet")
py("signs_all.py", tail=1500); py("lamps_all.py", tail=1500)
py("living_lamps.py")
for n in range(60):
    left = re.search(r'"waiting": (\d+)', cs("living_compile.cs"))
    if left and left[1] == "0": break
    time.sleep(10)
else: raise SystemExit("lamp materials do not finish compiling")
cs("lib.cs", "living.cs"); cs("living_saved.cs"); cs("leaf_light.cs"); cs("cinema_check.cs"); t = time.time(); cs("save.cs")
back.mkdir(parents=True)
for n in ("ironvale_county.scene", "ironvale_county.scene_d"):
    if (SC / n).stat().st_mtime < t - 2: raise SystemExit(n + " was not written by the save")
    shutil.copy2(SC / n, back / n)
    if not filecmp.cmp(SC / n, back / n, shallow=False): raise SystemExit(n + ": the copy differs")
say(f"master saved and copied to {back}")
py("release_build.py", tail=2500); say(f"READY after {(time.time() - start) / 60:.1f} minutes")
