"""One-time edit of the surface agent: python edit_surfaces_5.py   heights.cs: the verge ends on the wall line again (undoes that part of edit_surfaces_4) and gets an earth side down to the lower garden lawn."""
from edit_surfaces_1 import T

f = T / "heights.cs"; s = f.read_bytes().decode("utf-8"); a = "(sd > 0 ? 1 : 0) + (sd < 0 ? -.42f : .02f)"; assert s.count(a) == 3, s.count(a)
s = s.replace(a, "(sd > 0 ? 1 : 0) + .02f")
b = "		bool Cut( float m ) => sd < 0"; assert s.count(b) == 1
s = s.replace(b, "		if ( sd < 0 ) { B( \"lawn2\" ); Wall4( GRASS, V3( p.x, wall + .02f, MathF.Max( LW, p.z + .1f ) ), V3( q.x, wall + .02f, MathF.Max( LW, q.z + .1f ) ), .45f ); }\n" + b)
f.write_bytes(s.encode("utf-8")); print("heights.cs ok")
