"""Counts what the engine must keep for the play scene (records = objects x mesh parts x detail levels, vertices of all copies). Counted from files, no frame rates.
    python opt3_count.py [scene name without ending, default ironvale_play]
Same table as backups/20261230_stutter/count_records.py, but finds the painted plants in the sectioned scene_d file of today."""
import struct
import sys

from sb import ROOT


def plants(b):
    """Model path: copies, from the clutter section of a scene_d file."""
    n = struct.unpack_from("<i", b, 4)[0]
    for k in range(n):
        off = struct.unpack_from("<q", b, 8 + 32 * k + 20)[0]
        v, m = struct.unpack_from("<ii", b, off)
        if v != 2 or not 0 < m < 1000: continue
        i = off + 8; cl = {}
        try:
            for _ in range(m):
                L = struct.unpack_from("<i", b, i)[0]; i += 4; p = b[i:i + L].decode(); i += L
                c = struct.unpack_from("<i", b, i)[0]; i += 4 + 33 * c
                if not p.startswith("models/"): raise ValueError
                cl[p] = c
        except (ValueError, struct.error, UnicodeDecodeError): continue
        return cl
    raise SystemExit("no painted plants found")


if __name__ == "__main__":
    name = sys.argv[1] if len(sys.argv) > 1 else "ironvale_play"
    src = (ROOT / "backups/20261230_stutter/count_records.py").read_text("utf-8")
    a = src.index("b=open("); e = src.index("print('plants'")
    src = src[:a] + f"cl=plants(open(A+r'\\Assets\\scenes\\{name}.scene_d','rb').read()); " + src[e:]
    exec(compile(src.replace("ironvale_play.scene'", name + ".scene'"), "count", "exec"))
