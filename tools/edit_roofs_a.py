"""One-time edit, 30 Dec: missing inner sides of roof walls, caps and turned faces found by see_through.py. python edit_roofs_a.py [check]     Originals in backups/20261230_roofs."""
import shutil, sys
from pathlib import Path
T = Path(__file__).resolve().parent; B = T.parent / "backups" / "20261230_roofs"

INNER = '''// Inner sides of a roof wall round a rectangle, facing the roof: single-sided walls are not drawn from behind. sides: which of W E S N
void Inner( float x0, float x1, float y0, float y1, float z0, float z1, string m, string st, string sides = "WESN" )
{
	B( st ); void Side( char c, (Vector3 o, Vector3 u, Vector3 n) f, float L ) { if ( sides.Contains( c ) ) FQ( f, m, V3( 0, 0, z0 ), V3( L, 0, z0 ), V3( L, 0, z1 ), V3( 0, 0, z1 ) ); }
	Side( 'W', Fr( x0, y0, 1, 0 ), y1 - y0 ); Side( 'E', Fr( x1, y1, -1, 0 ), y1 - y0 ); Side( 'S', Fr( x1, y0, 0, 1 ), x1 - x0 ); Side( 'N', Fr( x0, y1, 0, -1 ), x1 - x0 );
}
'''
E = {
    "dt_hotel.cs": [
        ("// Box without its back face, for trim standing on a wall.\n", INNER + "// Box without its back face, for trim standing on a wall.\n"),
        # Market Row, all five units
        ("Coping( new Vector2[] { new( a, y1 ), new( a, y0 ), new( b, y0 ), new( b, y1 ) }, P, trim, PLASTER, T, .06f, true );", "Coping( new Vector2[] { new( a, y1 ), new( a, y0 ), new( b, y0 ), new( b, y1 ) }, P, trim, PLASTER, T, .06f, true ); Inner( a + T, b - T, y0 + T, y1 - T, R, P, mat, st );"),
        # theatre: flanks and stage house; the wall behind the street front stood 1 m above its low wings
        ("Wall( SIn( x0, yF - T ), FL, AR, P + 1, 0, BRICK_A, null, \"brickh\", \"brickh\" );", "Wall( SIn( x0, yF - T ), FL, AR, P + .1f, 0, BRICK_A, null, \"brickh\", \"brickh\" ); Inner( x0 + T, x1 - T, yS0, yF - T, AR, AR + 1, BRICK_A, \"brickh\", \"WE\" ); Inner( x0 + T, x1 - T, yB + T, yS0 - T, SR - .8f, SR, BRICK_A, \"brickh\" );"),
        ("Wall( pf, IW, F, SR - 1.2f, .5f, PLASTER, PLASTER, \"terra\", \"black\", po );", "Wall( pf, IW, F, AR - .05f, .5f, PLASTER, PLASTER, \"terra\", \"black\", po ); Wall( pf, IW, AR - .05f, SR - 1.2f, .5f, null, PLASTER, \"terra\", \"black\" );   // above the auditorium roof only the stage side: the other stood before the brick outside\n\t"),
        # hotel tower: the wall was open at the top between cornice and mansard
        ("new( .92f, R + .34f ), new( 0, R + .42f ) }, tower, true );", "new( .92f, R + .34f ), new( 0, R + .42f ), new( -.3f, R + .42f ), new( -.3f, R ) }, tower, true );"),
    ],
    "heights.cs": [
        ("bld = \"Parade roof\"; var rg = Ring4( 950, 998, y0, y1 );", "bld = \"Parade roof\"; B( \"render\" ); foreach ( var (fi, li) in new[] { (Fr( 950 + T, y0 + T, 1, 0 ), D - 2 * T), (Fr( 998 - T, y1 - T, -1, 0 ), D - 2 * T), (Fr( 998 - T, y0 + T, 0, 1 ), 48 - 2 * T), (Fr( 950 + T, y1 - T, 0, -1 ), 48 - 2 * T) } ) FQ( fi, PLB, V3( 0, 0, P - .6f ), V3( li, 0, P - .6f ), V3( li, 0, P ), V3( 0, 0, P ) );   // inner side of the roof wall\n\tvar rg = Ring4( 950, 998, y0, y1 );"),
        ("Lay2( GRASS, ca + 5.7f, 1034, MathF.Max( y, -838 ),", "if ( y + 3 > -838 ) Lay2( GRASS, ca + 5.7f, 1034, MathF.Max( y, -838 ),"),
    ],
    "village.cs": [
        ("if ( !up ) p.Reverse(); Face( STEELP, p.ToArray() ); }", "if ( !up ) p.Reverse(); var mid = new Vector3( DW / 2, DD / 2, z ); for ( int i = 0; i < p.Count; i++ ) Face( STEELP, new[] { p[i], p[(i + 1) % p.Count], mid } ); }   // as triangles: the one face of 36 corners was lost, the diner had no roof\n\t"),
    ],
    "dt_apartments.cs": [
        ("OM( f, METAL, \"LRD\", a0, a1, .05f, 1.2f, z - .1f, z - .04f );", "if ( hole ) { OM( f, METAL, \"LTDF\", a0, cut, .05f, .5f, z - .1f, z - .04f ); OM( f, METAL, \"LRTD\", cut, a1, .05f, 1.2f, z - .1f, z - .04f ); } else OM( f, METAL, \"LRTD\", a0, a1, .05f, 1.2f, z - .1f, z - .04f );   // with a top, and open where the stair comes up"),
        ("Quad( CONCR, V3( x + dx, yb, zb ), V3( x + dx, ya, za ), V3( x + dx, ya, za + g ), V3( x + dx, yb, zb + g ) );", "Quad( CONCR, V3( x + dx, yb, ub ), V3( x + dx, ya, ua ), V3( x + dx, ya, za + g ), V3( x + dx, yb, zb + g ) );"),
    ],
    "dt_medical.cs": [
        ("// horizontal brows, plinth, joint lines and parapet\n", "// horizontal brows, plinth, joint lines and parapet\nCoping( new Vector2[] { new( -481.4f, Y0 ), new( -460.6f, Y0 ) }, 53.1f, \"alu\", METAL, T, .06f );   // over the glazed entrance the roof wall was open at the top\n"),
        ("Coping( tow, R + .9f, \"alu\", METAL, T, .05f );", "Coping( tow, R + .9f, \"alu\", METAL, T, .05f ); Coping( new Vector2[] { new( TX1, TY0 ), new( TX1, CY0 ) }, R + .9f, \"alu\", METAL, T, .05f ); Coping( new Vector2[] { new( TX1, CY1 ), new( TX1, TY1 ) }, R + .9f, \"alu\", METAL, T, .05f );"),
        ("Ext( s, c, Y0, Y1, 42.7f, E + .3f, T, BRICK_B, BRICK_OLD, \"base\", \"cream\", ops );", "Ext( s, c, Y0, Y1, 42.7f, E + .1f, T, BRICK_B, BRICK_OLD, \"base\", \"cream\", ops );"),
    ],
    "dt_civic.cs": [
        ("Top( BITUMEN, PX0 + .2f, PX1 - .2f, PY0, WY0 + .2f, R );", "Top( BITUMEN, PX0 + .2f, PX1 - .2f, PY0, WY0 + .2f, R );\n\tB( \"lime\" ); foreach ( var (a, b, c, d) in new[] { (X0, X0 + T, WY0, WY1), (X1 - T, X1, WY0, WY1), (X0 + T, PX0, WY0, WY0 + T), (PX1, X1 - T, WY0, WY0 + T), (X0 + T, PX0 + T, WY1 - T, WY1), (PX1 - T, X1 - T, WY1 - T, WY1), (PX0, PX0 + T, WY1, PY1), (PX1 - T, PX1, WY1, PY1), (PX0 + T, PX1 - T, PY1 - T, PY1) } ) Top( STONE, a, b, c, d, E );   // top of the roof wall"),
        ("Quad( CONCR, At( fN, 13.4f, 4.6f, 43.1f ), At( fN, 8.4f, 4.6f, 43.1f ), At( fN, 8.4f, -T, G + .002f ), At( fN, 13.4f, -T, G + .002f ) );", "Quad( CONCR, At( fN, 13.4f, -T, G + .002f ), At( fN, 8.4f, -T, G + .002f ), At( fN, 8.4f, 4.6f, 43.1f ), At( fN, 13.4f, 4.6f, 43.1f ) );"),
    ],
    "dt_finance.cs": [
        ("O( f, METAL, 0, 11, -.2f, 0, z - .2f, z + .25f, \"FB\" );", "O( f, METAL, 0, (MathF.Abs( f.n.x ) > .5f ? cy1 - cy0 : cx1 - cx0) + .4f, -.2f, 0, z - .2f, z + .25f, \"FKTB\" );"),
        ("O( f, METAL, 0, MathF.Abs( f.n.x ) > .5f ? 9.25f : 10.1f, -.2f, 0, TR + 3.05f, TR + 3.42f, \"FKB\" );", "O( f, METAL, 0, MathF.Abs( f.n.x ) > .5f ? 9.25f : 10.1f, -.2f, 0, TR + 3.05f, TR + 3.42f, \"FKTB\" );"),
    ],
    "waterfront.cs": [
        ("Box( PNT, V( 117.84f, -856, 11.8f ), V( 118, WN + 2.3f, D + .002f ) );", "Box( PNT, V( 117.84f, WN + 2.3f, 11.8f ), V( 118, -856, D + .002f ) );"),
    ],
}
out = {}
for n, pairs in E.items():
    raw = (T / n).read_bytes(); s = raw.decode("utf-8-sig"); nl = "\r\n" if "\r\n" in s else "\n"; s = s.replace("\r\n", "\n")
    for a, b in pairs:
        if s.count(a) != 1: sys.exit(f"{n}: found {s.count(a)} times: {a[:100]}")
        s = s.replace(a, b)
    out[n] = (b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + s.replace("\n", nl).encode("utf-8")
if "check" in sys.argv: sys.exit("all places found, nothing written")
B.mkdir(parents=True, exist_ok=True)
for n, b in out.items():
    if not (B / n).exists(): shutil.copyfile(T / n, B / n)
    (T / n).write_bytes(b); print(n, len(E[n]), "ok")
