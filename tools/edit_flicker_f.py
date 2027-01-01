"""One-time edit, 30 Dec: the faded edge of a way overlaps the way by 4 mm instead of 2 cm, which drew a pale line along it."""
from pathlib import Path

T = Path(__file__).resolve().parent
WAY = [("P( j, b1 - .02f ), P( i, b0 - .02f ) );", "P( j, b1 - .004f ), P( i, b0 - .004f ) );"), ("P( j, a1 + .02f ), P( i, a0 + .02f ) );", "P( j, a1 + .004f ), P( i, a0 + .004f ) );")]
E = {"rural.cs": WAY, "village.cs": WAY, "camp.cs": [("P( j, k * (Hw( j, k ) - .02f) ), P( i, k * (Hw( i, k ) - .02f) )", "P( j, k * (Hw( j, k ) - .004f) ), P( i, k * (Hw( i, k ) - .004f) )"), ("P( i + 1, 1, -.02f ), P( i, 1, -.02f )", "P( i + 1, 1, -.004f ), P( i, 1, -.004f )")]}
out = {}
for n, pairs in E.items():
    s = (T / n).read_bytes().decode("utf-8")
    for a, b in pairs:
        assert s.count(a) == 1, (n, s.count(a), a); s = s.replace(a, b)
    out[n] = s
for n, s in out.items(): (T / n).write_bytes(s.encode("utf-8"))
print("ok")
