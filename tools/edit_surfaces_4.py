"""One-time edit of the surface agent, second look after edit_surfaces_3: python edit_surfaces_4.py heights rural"""
import sys
from edit_surfaces_1 import edit, T

if "rural" in sys.argv:   # neighbouring crop rows share their cross lines, so no slit opens between them
    edit("rural.cs", ("float At( int i ) => s + (e - s) * i / seg;", "float At( int i ) => i == 0 ? s : i == seg ? e : L * i / seg;"))
if "heights" in sys.argv:   # the verge reaches under the garden wall and meets the lawn behind it beside the gates
    f = T / "heights.cs"; n = f.read_text("utf-8-sig").count("(sd > 0 ? 1 : 0) + .02f"); assert n == 3, n
    a = "(sd > 0 ? 1 : 0) + .02f"; raw = f.read_bytes(); f.write_bytes(raw.replace(a.encode(), b"(sd > 0 ? 1 : 0) + (sd < 0 ? -.42f : .02f)")); print("heights.cs ok")
