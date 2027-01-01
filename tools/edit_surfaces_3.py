"""One-time edit of the surface agent. python edit_surfaces_3.py heights rural dt_apartments quarry : only the named scripts are changed (each edit asserts that its text is there once)."""
import sys
from edit_surfaces_1 import edit

E = {
    "heights": [
        # closed flanks wherever the pavement and verge stop: at gates, at the junction, at both ends
        ("	}\n}\nforeach ( var (a, b) in gatesS ) {",
         "		bool Cut( float m ) => sd < 0 ? m < 846 || m > 1003 || gatesS.Any( g => m > g.Item1 - .3f && m < g.Item2 + .3f ) : m < 846 || m > 1003 || m > 933.8f; foreach ( var (e, side) in new[] { (p, -1), (q, 1) } ) if ( Cut( xm + side * 2 ) ) { float far = wall - sd * 1.5f * (sd > 0 ? 1 : 0) + .02f, zf = MathF.Max( LW, e.z + .1f ); Vector3 a0 = E( e, 4.62f, u ), a1 = E( e, 6.9f, u ), a2 = V3( e.x, far, zf ), a3 = V3( e.x, sd > 0 ? wall + .02f : far, sd > 0 ? LW : zf ); foreach ( var (h0, h1, st, mt) in new[] { (a0, a1, \"kerb\", WALK), (a1, a2, \"kerb\", WALK), (a2, a3, \"kerb\", WALK) } ) if ( MathF.Abs( h1.y - h0.y ) > .01f ) { B( st ); Wall4( mt, h0, h1, .75f ); } }\n"
         "	}\n}\nforeach ( var (ga, gb) in gatesS ) { float a = 846 + 2 * MathF.Floor( (ga - .3f - 846 + 1) / 2 ), b = 846 + 2 * MathF.Ceiling( (gb + .3f - 846 - 1) / 2 );"),
        ("Up4( m, K( p, i ), K( q, i ), K( q, i + 1 ), K( p, i + 1 ) ); } }",
         "Up4( m, K( p, i ), K( q, i ), K( q, i + 1 ), K( p, i + 1 ) ); Wall4( m, K( p, i ), K( p, i + 1 ), .75f ); Wall4( m, K( q, i ), K( q, i + 1 ), .75f ); } }"),
        ("V3( cb + sd * 5.9f, y + 3, u ), V3( ca + sd * 5.9f, y, u ) ); B( \"kerb\" ); Wall4( WALK, V3( ca + sd * 5.9f, y, u ), V3( cb + sd * 5.9f, y + 3, u ), .2f );",
         "V3( cb + sd * 5.9f, y + 3, u ), V3( ca + sd * 5.9f, y, u ) ); B( \"kerb\" ); Wall4( WALK, V3( ca + sd * 5.9f, y, u ), V3( cb + sd * 5.9f, y + 3, u ), .45f ); Wall4( WALK, V3( ca + sd * 3.84f, y, u ), V3( ca + sd * 5.9f, y, u ), .45f ); Wall4( WALK, V3( cb + sd * 3.84f, y + 3, u ), V3( cb + sd * 5.9f, y + 3, u ), .45f );"),
    ],
    "rural": [
        ("seg = (int)MathF.Ceiling( L / 2.5f );", "seg = (int)MathF.Ceiling( L / 1.25f );"),
        ("y = alongX ? y0 + b : y0 + a; return Gp( x, y, up ); }",
         "y = alongX ? y0 + b : y0 + a; var v = Gp( x, y, up ); if ( up > 0 ) foreach ( var (dx, dy) in new[] { (.6f, 0f), (-.6f, 0f), (0f, .45f), (0f, -.45f) } ) v.z = MathF.Max( v.z, Gp( x + dx, y + dy, .02f ).z ); return v; }"),
    ],
    "dt_apartments": [("Top( CONCR, hl.Item1, hl.Item2, hl.Item3, hl.Item4, z - .6f );", "Top( CONCR, hl.Item1, hl.Item2, hl.Item3, hl.Item4, 43.06f );")],   # lift pit floor lay 40 cm under the terrain
    "quarry": [("y1 = -365.5f, F = 22.5f;", "y1 = -365.5f, F = 22.68f;")],
}
for n in sys.argv[1:]:
    edit(n + ".cs", *E[n])
