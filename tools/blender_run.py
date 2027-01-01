"""Runs a Python script inside the installed Blender (Microsoft Store version) without a window, and prints its log.

    python blender_run.py script.py [args ...]

The Store version starts only through its launcher, which returns at once and shows no output. So the script runs under a small wrapper that
sends everything it prints, and any error, to a log file, and writes a last line when it is finished."""
import os, subprocess, sys, time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
LAUNCHER = Path(os.environ["LOCALAPPDATA"]) / "Microsoft" / "WindowsApps" / "blender-launcher.exe"


def run(script, args=(), timeout=600):
    work = ROOT / ".build" / "blender"; work.mkdir(parents=True, exist_ok=True)
    tag = f"{Path(script).stem}_{os.getpid()}"; log, wrap = work / f"{tag}.log", work / f"{tag}_wrap.py"
    log.write_text("", "utf-8")
    wrap.write_text(f"""import runpy, sys, traceback
f = open(r"{log}", "a", encoding="utf-8", buffering=1); sys.stdout = sys.stderr = f
sys.argv = [r"{Path(script).resolve()}"] + {list(args)!r}; sys.path.insert(0, r"{Path(script).resolve().parent}")
code = 0
try: runpy.run_path(sys.argv[0], run_name="__main__")
except SystemExit as e: code = e.code or 0
except BaseException: traceback.print_exc(); code = 1
print("BLENDER_DONE", code); f.flush()
""", "utf-8")
    subprocess.Popen([str(LAUNCHER), "--background", "--factory-startup", "--python", str(wrap)])
    end = time.time() + timeout
    while time.time() < end:
        text = log.read_text("utf-8", errors="replace")
        if "BLENDER_DONE" in text:
            body, code = text.rsplit("BLENDER_DONE", 1); wrap.unlink(missing_ok=True); return int(code.strip() or 0), body
        time.sleep(.4)
    return 124, log.read_text("utf-8", errors="replace") + "\nno answer from Blender in time"


if __name__ == "__main__":
    code, text = run(sys.argv[1], sys.argv[2:]); print(text); sys.exit(code)
