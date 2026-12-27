"""Capture genuine editor-camera screenshots: shoot.py name=x,y,z/pitch,yaw,roll ... -> docs/shots/name.png"""
import json, re, shutil, sys
from pathlib import Path
from sb import ROOT, call

OUT = ROOT / "docs" / "shots"
OUT.mkdir(parents=True, exist_ok=True)
for item in sys.argv[1:]:
    name, view = item.split("=")
    pos, ang = view.split("/")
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
