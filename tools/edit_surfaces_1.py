"""One-time edit of the surface agent: soft edges on gravel yards, haul road tracks, road ends, crusher ramp, palm beds on slopes."""
import shutil
from sb import ROOT

T = ROOT / "tools"; B = ROOT / "backups" / "20261229_surfaces"


def edit(name, *pairs):
    f = T / name; raw = f.read_bytes(); s = raw.decode("utf-8-sig"); nl = "\r\n" if "\r\n" in s else "\n"; s = s.replace("\r\n", "\n")
    if not (B / name).exists(): shutil.copyfile(f, B / name)
    for a, b in pairs:
        assert s.count(a) == 1, (name, s.count(a), a[:70]); s = s.replace(a, b)
    f.write_bytes((b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + s.replace("\n", nl).encode("utf-8")); print(name, "ok")


LIT = "materials/ironvale_palms/bed_litter.vmat"
if __name__ == "__main__":
    edit("roads.cs",
         ('SANDY = "floor_gravel_sand_a", STOP', f'SANDY = "floor_gravel_sand_a", LITTER = "{LIT}", STOP'),
         ("await Mats( GRAVEL, SANDY,", "await Mats( LITTER, GRAVEL, SANDY,"),
         # a road that stops on open ground gets a slope at its end as well, not an open underside
         ("""	// Bores
	for ( int k = 0; k < l.Length; )""",
          """	foreach ( var (k, dir) in new[] { (0, -1), (l.Length - 1, 1) } ) if ( !near[k] && !l[k].tun && !town )
	{	// end slope: a road that stops on open ground must not show its underside
		var on = new Vector3( l[k].t.x, l[k].t.y, 0 ) * dir * .5f; Vector3 E( int i ) => i is 0 or 4 ? At( k, (i - 2) / 2f * (half + .5f), -.32f ) : At( k, (i - 2) * half, Rise( (i - 2) * half ) ); Vector3 D( int i ) => i is 0 or 4 ? E( i ) : E( i ) + on - Vector3.Up * .32f;
		for ( int i = 0; i < 4; i++ ) { if ( i > 0 ) Upward( road.id == "ramp" ? GRAVEL : ASPHALT, D( i ), E( i ), D( i + 1 ) ); if ( i < 3 ) Upward( road.id == "ramp" ? GRAVEL : ASPHALT, E( i ), E( i + 1 ), D( i + 1 ) ); } Flush( $"{road.id} end", root, true, 30 );
	}
	// Bores
	for ( int k = 0; k < l.Length; )"""),
         # the tongue of gravel lies on whatever is higher, road or ground, and its rim and the wheel tracks fade out
         ("return EdgeAt( r, end - v * reach / 2, off ) + Vector3.Up * (.026f - .036f * MathF.Pow( v, 5 )); }",
          "var e = EdgeAt( r, end - v * reach / 2, off ); return e.WithZ( MathF.Max( e.z + .026f - .036f * MathF.Pow( v, 5 ), Ground( e.x, e.y ) + (j < B ? .03f : 0) ) ); }"),
         ("""Flush( "Gravel over the asphalt", root, false, 30, null, false );
""", """Flush( "Gravel over the asphalt", root, false, 30, null, false );
	Vector3 Rim( int i, float d ) { float off = -half + 2 * half * i / A, reach = 7.6f + Wave( off ) * 1.9f - MathF.Abs( off ) * .22f; return EdgeAt( r, end - (reach + d) / 2, off ) + Vector3.Up * .03f; } for ( int i = 0; i < A; i++ ) foreach ( var (d0, d1, v0, v1) in new[] { (-1.1f, -.3f, .2f, .98f), (-.3f, 1.3f, .98f, .06f) } ) { float u0 = i * 2 * half / A / 2, u1 = (i + 1) * 2 * half / A / 2; Face( LITTER, new[] { Rim( i, d0 ), Rim( i + 1, d0 ), Rim( i + 1, d1 ), Rim( i, d1 ) }.Reverse().ToArray(), new Vector2[] { new( u0, v0 ), new( u1, v0 ), new( u1, v1 ), new( u0, v1 ) }.Reverse().ToArray() ); }
"""),
         ("""Vector3 Q( float q, int k ) => EdgeAt( r, end - q / 2, at + Wave( q * .23f + at ) * .14f + k * W( q ) ) + Vector3.Up * (k == 0 ? .008f : -.004f); if ( s > 13 && Wave( s * 1.9f + at * 3 ) > .35f ) continue;
		foreach ( int k in new[] { -1, 1 } ) Upward( GRAVEL, Q( s, 0 ), Q( s + .7f, 0 ), Q( s + .7f, k ), Q( s, k ) );""",
          """Vector3 Q( float q, int k ) => EdgeAt( r, end - q / 2, at + Wave( q * .23f + at ) * .14f + k * W( q ) * 1.15f ) + Vector3.Up * .012f; float V( float q ) => .82f * Math.Clamp( (27 - q) / 16, .12f, 1 ) * Smooth( 4, 7, q );   // dust and grit, thin and see-through: densest in the middle of the track, nothing at its sides
		foreach ( int k in new[] { -1, 1 } ) { var f = new[] { Q( s, 0 ), Q( s + .7f, 0 ), Q( s + .7f, k ), Q( s, k ) }; var uv = new Vector2[] { new( s / 2 + at, V( s ) ), new( (s + .7f) / 2 + at, V( s + .7f ) ), new( (s + .7f) / 2 + at, .04f ), new( s / 2 + at, .04f ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Face( LITTER, f, uv ); }"""),
         ('Flush( "Dirt from the trucks", root, false, 0, new Color( .8f, .77f, .72f ), false );', 'Flush( "Dirt from the trucks", root, false, 0, new Color( .72f, .66f, .58f ), false );'))
    edit("quarry.cs",
         ("MathF.Max( 0, X - rx0 + 1.25f ) * .06f : z ); }\n			Quad( DI,", "MathF.Max( 0, X - rx0 + 1.25f ) * .06f : MathF.Max( z, Ground( X, y ) + .03f ) ); }\n			Quad( DI,"))
    edit("palms.cs",
         ("if ( c != 'S' || MathF.Abs( z - last ) > .12f ) break;", "if ( c != 'S' || MathF.Abs( z - last ) > .12f || MathF.Abs( z - z0 ) > .16f + .05f * d ) break;   // a bed stays on level ground and does not climb a slope\n			"))
