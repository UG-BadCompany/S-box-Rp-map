"""PLACEMENT.md I90, I91 (bay windows of the Market Street walk-ups) and I93 (wall tiles in Harbour Town). Runs once. Backups: dt_apartments_before_I90.cs, harbour2_before_I92.cs."""
import re
from edit_repairs_a import *

edit("dt_apartments.cs", [
    # the window frames reach 21 cm deep, so an 18 cm wall left 3 cm of them open at the back
    ("Wall( f, L, z0, zt, .18f, k == 0 ? PLASTER : br,", "Wall( f, L, z0, zt, .25f, k == 0 ? PLASTER : br,"),
    ("	if ( k == n - 1 ) { B( ts ); Sweep( PLASTER, new Vector2[] { new( 0, zt - .02f ), new( .12f, zt + .02f )",
     "	B( \"trim\" ); foreach ( var (a, b) in new[] { (x0 + .09f, x0 + .2f), (x1 - .2f, x1 - .09f) } ) Bx( SMOOTH, a, b, -.02f, T + .012f, z + .002f, zt - .05f ); Bx( SMOOTH, x0 + .09f, x1 - .09f, -.02f, T + .012f, zt - .05f, zt + .02f );   // lined opening between room and bay, no raw brick\n"
     "	if ( k == n - 1 ) { B( ts ); Sweep( PLASTER, new Vector2[] { new( 0, zt - .02f ), new( .12f, zt + .02f )"),
])
t = rd("harbour2.cs"); L = t.split("\n"); n = 0
for i, l in enumerate(L):
    if re.search(r"\b(Rm|Sk)\(", l) and "TILEW" in l and "Plinth( \"coral\", TILEW" not in l: n += l.count("TILEW"); L[i] = l.replace("TILEW", "WTILE")
t = "\n".join(L)
for a, b in [('TILEC = "floor_pavement_tile_a",', 'TILEC = "floor_pavement_tile_a", WTILE = "floortilec",'), ("TILEB, TILEW, GRAVEL, VERGE,", "TILEB, TILEW, WTILE, GRAVEL, VERGE,"), ("repeat[TILEW] = 2.4f;", "repeat[TILEW] = 2.4f; repeat[WTILE] = 1.2f;")]:
    assert t.count(a) == 1, (t.count(a), a); t = t.replace(a, b)
wr("harbour2.cs", t); print("harbour2 wall tiles", n)
