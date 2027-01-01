"""Capture genuine editor-camera screenshots: shoot.py name=x,y,z/pitch,yaw,roll ... -> docs/shots/name.png"""
import json, os, re, shutil, sys, time
from pathlib import Path
from sb import ROOT, call

OUT = ROOT / "docs" / "shots"
OUT.mkdir(parents=True, exist_ok=True)


def pace(gap=2.0):
    """At least two seconds between any two pictures of all agents together: on 29 Dec 2026 batches of 12 views filled 18 GB and the graphics card gave up."""
    mark = ROOT / ".build" / "last_shot.txt"; gap = 1.0 if os.environ.get("SB_FIRST") else gap
    while mark.exists() and 0 <= time.time() - mark.stat().st_mtime < gap: time.sleep(.2)
    mark.touch()


if len(sys.argv) > 9 and not os.environ.get("SB_FIRST"): raise SystemExit("at most 8 views per call, and look at them before the next call")
for item in sys.argv[1:]:
    name, view = item.split("=")
    pos, ang = view.split("/")
    pace()
    code, out, err = call("call_tools", {"calls": [
        {"name": "set_editor_camera", "arguments": {"position": pos, "angles": ang}},
        {"name": "editor_camera_screenshot", "arguments": {"width": 1280, "height": 720}},
        {"name": "editor_camera_screenshot", "arguments": {"width": 1280, "height": 720}}]})  # first frame warms streaming
    files = re.findall(r"[A-Za-z]:[^\r\n\"]+?\.(?:png|jpg|jpeg|webp)", out)
    if not files:
        print(name, "FAILED", code, out[-400:], err[-400:]); continue
    src = Path(files[-1].replace("\\\\", "\\"))
    dst = OUT / (name + src.suffix)
    shutil.copyfile(src, dst)
    print(dst)
