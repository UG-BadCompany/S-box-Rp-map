"""Theatre seats and court pews become kit models (X23 in docs/ISSUES.md). Runs once."""
from edit_repairs_a import *

t = rd("dt_hotel.cs"); L = t.split("\n"); a = [i for i, l in enumerate(L) if l.lstrip().startswith("void Seat( float x, float y, float z ) { var f = SIn( x, y )")]; b = [i for i, l in enumerate(L) if l.lstrip().startswith("for ( int r = 0; r < 14; r++ ) { float y = -207.3f - r * 1.12f")]
assert len(a) == len(b) == 1, (a, b)
L[a[0]] = "\t// rows of kit seats, facing the stage in the south"
L[b[0]] = '\tfor ( int r = 0; r < 14; r++ ) { float y = -207.3f - r * 1.12f, z = Rake( y - .3f ); foreach ( var (sx, n) in new[] { (-165.4f, 4), (-159.9f, 11), (-152.45f, 11), (-142.65f, 4) } ) KitPut( n == 4 ? "seat_theatre_four" : "seat_theatre_eleven", V3( sx + n * .28f, y, z ), 0, root ); }'
wr("dt_hotel.cs", "\n".join(L))
edit("dt_hotel.cs", [('B( "seat" ); for ( float a = .5f; a < IW - .5f; a += .62f ) { OF( f, FABRIC, a, a + .52f, d - .3f, d - .18f, z + .3f, z + 1.0f ); } }', 'for ( int k = 0; k < 4; k++ ) KitPut( "seat_theatre_eleven", At( f, IW / 2 + (k - 1.5f) * 6.2f, d - .1f, z ), 0, root ); }')])
t = rd("dt_civic.cs"); i = t.index("void Pew( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z )"); j = t.index("void Chandelier( float x, float y, float z, float top", i)
wr("dt_civic.cs", t[:i] + """void Pew( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z )
{	// kit pews side by side; the model is 3.50 wide and is stretched a little to fill the length
	float w = a1 - a0; int n = Math.Max( 1, (int)MathF.Round( w / 3.5f ) ); float yaw = MathF.Atan2( f.n.y, f.n.x ) * 57.29578f + 90;
	for ( int i = 0; i < n; i++ ) KitPut( "pew_timber", At( f, a0 + w * (i + .5f) / n, d + .27f, z ), yaw, root ).WorldScale = new Vector3( w / n / 3.5f, 1, 1 );
}
""" + t[j:]); print("pews")
