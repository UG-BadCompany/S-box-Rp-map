"""Shared by indoor_tour.py and indoor_look.py: takes pictures of a list of (x, y, z, pitch, yaw in metres and degrees) at the common pace of shoot.py:
three views to an editor call, two seconds between any two calls of all agents (.build/last_shot.txt), at most 6 to 8 views a run. Stops at the first sign of trouble in the editor log.
(On 2026-12-29 a batch of 12 views killed the graphics device.)"""
import re, time
from pathlib import Path
from sb import ROOT, call
U = 39.37008; LOG = Path(r"C:\Program Files (x86)\Steam\steamapps\common\sbox\logs\sbox-dev.log"); MARK = ROOT / ".build" / "last_shot.txt"
def pace(gap=2.0):
    while MARK.exists() and 0 <= time.time() - MARK.stat().st_mtime < gap: time.sleep(.2)
    MARK.touch()
def log_since(pos):
    try:
        n = LOG.stat().st_size
        with open(LOG, "rb") as f: f.seek(pos if pos <= n else 0); return n, f.read().decode("utf-8", "replace")
    except OSError: return pos, ""
def shots(V):
    if len(V) > 8: raise SystemExit("at most 8 views per run, and look at them before the next run")
    got = {}; pos, _ = log_since(10 ** 12)
    for s in range(0, len(V), 3):
        pace(); part = V[s:s + 3]; calls = []
        for x, y, z, p, w in part: calls += [{"name": "set_editor_camera", "arguments": {"position": f"{x * U:.0f},{y * U:.0f},{z * U:.0f}", "angles": f"{p:.0f},{w:.0f},0"}}] + [{"name": "editor_camera_screenshot", "arguments": {"width": 1280, "height": 720}}] * 2
        code, out, err = call("call_tools", {"calls": calls}, 120)
        files = [q.replace("\\\\", "\\") for q in re.findall(r"[A-Za-z]:[^\r\n\"]+?\.(?:png|jpg|jpeg|webp)", out)]; pos, new = log_since(pos)
        for k in range(len(files) // 2): got[s + k] = files[2 * k + 1]
        if len(files) < 2 * len(part) or "constant region is full" in new or "DEVICE_LOST" in new: print("STOPPED at view", s, (err or out)[-200:].replace("\n", " ")); break
        m = [int(a or b) for a, b in re.findall(r"over its budget \((\d+) MiB|budget exceeded: (\d+) MiB", new)]
        if m: print("video memory", max(m), "MiB")
    return got
