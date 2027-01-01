"""Terrain height in metres at x, y (nearest cell of .build/height.f32)."""
import array
from sb import ROOT

U = 39.37008
_h = array.array("f"); _h.frombytes((ROOT / ".build" / "height.f32").read_bytes())


def ground(x, y): return _h[int((y + 1280) / 1.25) * 2048 + int((x + 1280) / 1.25)]
