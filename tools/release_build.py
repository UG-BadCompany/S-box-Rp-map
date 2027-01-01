"""LEAD ONLY. From the saved master to the finished play scene, in one go: bake, far versions, far windows, cheap water, save, compile, checks. Stops at the first error.
    python release_build.py [from <step>]       log: .build/release_build.log"""
import os, re, subprocess, sys, time
from pathlib import Path
T = Path(__file__).resolve().parent; B = T.parent / ".build"; LOG = B / "release_build.log"; os.environ["SB_FIRST"] = "1"
STEPS = [("bake", ["bake.py"]), ("far", ["far_all.py"]), ("early", ["far_windows.py", "make", "early", "install"]), ("water", ["sb.py", "cs", "water_play.cs"]), ("saved", ["sb.py", "cs", "living_saved.cs"]), ("save", ["sb.py", "cs", "save_play.cs"]), ("compile", ["sb.py", "cs", "compile_play.cs"]), ("lifts", ["sb.py", "cs", "lifts_check.cs"]), ("places", ["sb.py", "cs", "casino_places_check.cs"])]


def say(t):
    print(t, flush=True)
    with LOG.open("a", encoding="utf-8") as f: f.write(t + "\n")


if (B / "hold_off.txt").exists() and not (B / "hold.txt").exists(): (B / "hold_off.txt").rename(B / "hold.txt")
names = [n for n, _ in STEPS]; first = names.index(sys.argv[2]) if len(sys.argv) > 2 else 0
for name, cmd in STEPS[first:]:
    t = time.time()
    for attempt in range(6):
        r = subprocess.run([sys.executable, *cmd], cwd=T, capture_output=True, text=True, encoding="utf-8", errors="replace"); out = (r.stdout + r.stderr).strip()
        if cmd[0] != "sb.py" or not re.search("No running editor|content build is running", out) and not (name == "compile" and out != "compiled"): break   # "busy" once went by unseen (30 Dec)
        time.sleep(20)
    say(f"== {time.strftime('%H:%M:%S')} {name}, exit {r.returncode}, {time.time() - t:.0f} s\n{out[-1500:]}")
    if r.returncode or re.search(r"Traceback|error CS\d+", out): raise SystemExit("stopped at " + name)
