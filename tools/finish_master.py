"""LEAD ONLY. The steps after the last area script, in order, in the open master scene; stops at the first error. living.cs, the save and the bake come after this by hand.
    python finish_master.py [from <step>]        log: .build/finish_master.log"""
import os, re, subprocess, sys, time
from pathlib import Path
T = Path(__file__).resolve().parent; B = T.parent / ".build"; LOG = B / "finish_master.log"; os.environ["SB_FIRST"] = "1"
LIB = ["lib.cs"]; STEPS = [("fill", LIB + ["fill_gaps.cs"]), ("mend", LIB + ["mend_scene.cs"]), ("tiles", LIB + ["swap_tiles.cs"]), ("cars", LIB + ["swap_cars.cs"]), ("wrecks", LIB + ["wrecks_set.cs"]), ("planes", ["split_planes.cs"]),
         ("mirrors", LIB + ["mirrors.cs"]), ("mirrors_check", LIB + ["mirrors_check.cs"]), ("casino", ["casino_fill.cs"]), ("places", ["casino_places_check.cs"]), ("lifts", ["lifts_check.cs"]), ("broken", ["find_broken_faces.cs"]), ("cars_check", LIB + ["swap_cars_check.cs"])]


def say(t):
    print(t, flush=True)
    with LOG.open("a", encoding="utf-8") as f: f.write(t + "\n")


def run(files):
    for attempt in range(6):
        r = subprocess.run([sys.executable, "sb.py", "cs", *files], cwd=T, capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=900); out = (r.stdout + r.stderr).strip()
        if "No running editor" not in out: break   # a busy editor is missing from the list for a moment
        time.sleep(15)
    if r.returncode or re.search(r"Exception|error CS\d+|timed out", out[:600]): say(out[:1500]); raise SystemExit("stopped at " + files[-1])
    return out


names = [n for n, _ in STEPS]; first = names.index(sys.argv[2]) if len(sys.argv) > 2 else 0; (B / "split_planes_mode.txt").write_text("")
for name, files in STEPS[first:]:
    t = time.time(); n = 0
    while True:
        out = run(files); n += 1
        if name == "planes":
            a, b = re.search(r'"next": (\d+)', out), re.search(r'"of": (\d+)', out)
            if a and b and int(a[1]) < int(b[1]) and n < 60: continue
        if name == "cars_check" and '"done": false' in out.lower() and n < 40: continue
        break
    say(f"== {time.strftime('%H:%M:%S')} {name}, {n} runs, {time.time() - t:.0f} s\n{out[-900:]}")
