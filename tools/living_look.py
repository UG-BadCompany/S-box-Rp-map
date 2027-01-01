"""Helpers of living_preview.py: camera places in metres (as eye.py) above the measured ground."""
import array
from sb import ROOT

U = 39.37008
h = array.array("f"); h.frombytes((ROOT / ".build" / "height.f32").read_bytes())


def ground(x, y): return h[int((y + 1280) / 1.25) * 2048 + int((x + 1280) / 1.25)]


def parse(a):
    name, v = a.split("="); q = v.split(","); x, y, yaw = map(float, q[:3]); z = ground(x, y) + 1.7; pitch = float(q[4]) if len(q) > 4 else 0
    if len(q) > 3: z = float(q[3][1:]) if q[3][0] == "z" else ground(x, y) + float(q[3])
    return name, x, y, z, pitch, yaw
