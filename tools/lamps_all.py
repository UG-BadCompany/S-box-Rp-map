"""All lamp corrections in the right order, on the open master scene: python lamps_all.py [living]
After the last area script and before the bake. With "living" it goes on with living.cs and living_saved.cs, which must follow in any case (they store links to the lamps).
Safe to run again: lamps that were fitted before are left alone, the room lamps are made new."""
import subprocess, sys
from pathlib import Path

T = Path(__file__).resolve().parent


def run(*a):
    r = subprocess.run([sys.executable, *a], cwd=T, capture_output=True, text=True, encoding="utf-8", errors="replace"); out = (r.stdout + r.stderr).strip(); print(f"--- {' '.join(a)}\n{out[-3500:]}", flush=True)
    if r.returncode: raise SystemExit("stopped")
    return out


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8", errors="replace"); mark = T.parent / ".build" / "lamp_leaks_at.txt"; mark.unlink(missing_ok=True)
    run("sb.py", "cs", "lib.cs", "lamp_add.cs")
    while "done" not in run("sb.py", "cs", "lamp_leaks.cs"): pass
    run("lamp_table.py", "6"); run("sb.py", "cs", "lamp_fix.cs")
    if "living" in sys.argv: run("sb.py", "cs", "lib.cs", "living.cs"); run("sb.py", "cs", "living_saved.cs")
