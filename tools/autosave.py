"""Saves the master scene every ten minutes and keeps three rotating backups, one every half hour.

Every entry in .build/autosave.log says OK or FAILED with the reason, judged by the file on disk.
"""
import re
import shutil
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SCENE = ROOT / "ironvale_county/Assets/scenes/ironvale_county.scene"
LOG = ROOT / ".build/autosave.log"


def note(text):
    with LOG.open("a", encoding="utf-8") as f:
        f.write(time.strftime("%H:%M ") + text + "\n")


KNOWN = {}


def missing():
    """Names the areas that lost more than a third of their built meshes since the last good save (a script stopped half way)."""
    r = subprocess.run([sys.executable, "sb.py", "cs", str(ROOT / ".build/_root_meshes.cs")], cwd=ROOT / "tools",
                       capture_output=True, text=True, timeout=540)
    now = {n: int(m) for n, m in re.findall(r'"([^":]+): \d+ objects, (\d+) meshes', r.stdout)}
    if not now:
        return ["count failed: " + " ".join((r.stdout + " " + r.stderr).split())[-200:]]
    bad = [f"{n}: {m} -> {now.get(n, 0)}" for n, m in KNOWN.items() if m > 9 and now.get(n, 0) < m * .67]
    if not bad:
        KNOWN.update(now)
    return bad


def save():
    try:
        bad = missing()
    except subprocess.TimeoutExpired:
        bad = ["count failed: no answer within 9 minutes"]
    if bad:
        note("FAILED not saved, areas incomplete: " + "; ".join(bad))
        return False
    before = SCENE.stat().st_mtime
    try:
        r = subprocess.run([sys.executable, "sb.py", "cs", "save.cs"], cwd=ROOT / "tools",
                           capture_output=True, text=True, timeout=540)
        said = " ".join((r.stdout + " " + r.stderr).split())[-300:]
    except subprocess.TimeoutExpired:
        said = "no answer within 9 minutes"
    ok = SCENE.stat().st_mtime > before
    note(("OK " if ok else "FAILED ") + said)
    return ok


def backup(slot):
    folder = ROOT / "backups" / f"autosave_{slot}"
    folder.mkdir(parents=True, exist_ok=True)
    for name in (SCENE.name, SCENE.name + "_d"):
        shutil.copy2(SCENE.with_name(name), folder / name)
    note(f"backup in {folder.name}")


if __name__ == "__main__":
    if not save():
        raise SystemExit("first save refused, see the log")
    backup(0)
    good = 0
    for _ in range(36):
        time.sleep(600)
        if save():
            good += 1
            if good % 3 == 0:
                backup(good // 3 % 3)
