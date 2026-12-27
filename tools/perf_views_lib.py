"""Helpers for measuring on a joined test client."""
import json, subprocess
from sb import CLI, ROOT


def run(pid, tool, args=None):
    r = subprocess.run([str(CLI), "--connect", pid, "--call", tool, json.dumps(args or {})], capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=90)
    try:
        return json.loads(r.stdout)
    except ValueError:
        return r.stdout.strip() or r.stderr.strip()


def script(pid, name):
    return run(pid, "run_csharp", {"path": str(ROOT / "tools" / name)})


def camera(pid, view):
    (ROOT / ".build" / "cam.txt").write_text(view, "utf-8")
    return script(pid, "cam.cs")


def hide(pid, mode):
    (ROOT / ".build" / "hide.txt").write_text(mode, "utf-8")
    return script(pid, "hide.cs")
