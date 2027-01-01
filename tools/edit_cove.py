"""One-off edit, kept for reference: replaces the cliff-bound Sable Cove by a hillside running down to a wide beach. Exact, local replacements only."""
from sb import ROOT

T = ROOT / "tools"
w = (T / "world.cs").read_text("utf-8-sig").replace("\r\n", "\n")


def cut(text, start, end, new):
    a = text.index(start); b = text.index(end, a)
    assert text.count(start) == 1, start
    return text[:a] + new + text[b:]


w = cut(w, "\tif ( x > 830 && x < 1030 )\n", "}\n\n// Roads: control points", "")
w = w.replace("}\n\n// Roads: control points", '''}
// Sable Bay: below Sable Heights the land runs down from the terraces (z 68) as a grassy hillside to dunes and a wide beach. No cliff.
float SableLine( float x ) => -1190 + 74 * MathF.Pow( MathF.Min( 1.35f, MathF.Abs( x - 938 ) / 172 ), 2.2f ) + Fbm( x / 52, 3.7f, 3 ) * 9 + MathF.Sin( x * .21f + Fbm( x / 60, 8.2f, 2 ) * 5 ) * 1.3f;
for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ )
{
	float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2; if ( x < 735 || x > 1160 || y > -848 || y < -1279 ) continue; int o = j * N + i;
	float roll = Fbm( x / 34, y / 34, 3 ), big = Fbm( x / 85 + 4, y / 85, 3 );
	// The knoll west of the estate comes down, so that the beach road has a shoulder to run on.
	if ( x < 850 && y > -985 ) { float cap = 60.5f - MathF.Max( 0, -875 - y ) * .1f + roll * 1.6f + MathF.Max( 0, 790 - x ) * .35f; h[o] += (MathF.Min( h[o], cap ) - h[o]) * Smooth( 742, 786, x ) * Smooth( -849, -860, y ); }
	if ( y > -927 ) continue;
	float line = SableLine( x ), d = y - line, top = -929 - line, z;
	if ( d >= 0 )
	{
		float beach = 8 + (d < 17 ? d * .1f : 1.7f + (d - 17) * .058f) + MathF.Exp( -MathF.Pow( (d - 21 - big * 9) / 5, 2 ) ) * .28f + (Fbm( x / 17, y / 12, 3 ) * .45f + big * .4f) * Smooth( 4, 22, d );
		float dn = Smooth( 47, 60, d + roll * 16 ) * Smooth( 92, 74, d + roll * 16 ); dune[o] = dn; beach = MathF.Min( beach, 12.6f + roll * .3f ) + dn * (.4f + MathF.Pow( MathF.Max( 0, .5f + Fbm( x / 13 + 7, y / 9, 3 ) * 1.25f ), 1.5f ) * 2f);
		float t = Math.Clamp( (d - 66) / (top - 66), 0, 1 ), hill = 12.8f + 55.2f * (.55f * t + .45f * t * t * (3 - 2 * t)) + (big * 9 + roll * 2.4f) * t * (1 - t) * 4 * Smooth( 0, .15f, t );   // spurs and shallow gullies
		z = beach + (hill - beach) * Smooth( 58, 84, d );
	}
	else z = 8 + (d > -34 ? d * .06f : -2.04f + (d + 34) * (.06f + MathF.Max( 0, -d - 42 ) * .005f)) + MathF.Exp( -MathF.Pow( (d + 34 + big * 14) / 8, 2 ) ) * (.7f + roll);
	z = Math.Clamp( z, -14, 69 );
	float a = Smooth( 748, 812, x + roll * 24 ) * Smooth( 1142, 1068, x + roll * 24 ) * Smooth( -927, -936, y ); h[o] += (z - h[o]) * a;
	if ( a > .05f && d < 78 + roll * 14 ) { sand[o] = MathF.Max( sand[o], Smooth( .3f, .85f, a + roll * .2f ) * Smooth( 82, 66, d + roll * 16 ) ); shore[o] = d; }
}

// Roads: control points''', 1)
w = cut(w, "// Sable Heights sea view: the hump", "// Town Beach starts about 1.5 m below", "")
w = w.replace("(-287,-1012,0), (-248,-1030,0) }) };", '''(-287,-1012,0), (-248,-1030,0) }),
	("cove", "Sable Bay Road", 3.4f, new[]{ (800f,-842.4f,61.4f), (802,-880,58.4f), (799,-930,53.4f), (806,-975,48.8f), (836,-1010,44), (890,-1035,38), (950,-1050,31.8f), (996,-1062,27), (1012,-1078,24.6f), (1000,-1093,22.4f), (960,-1102,18.6f), (915,-1112,14.6f), (880,-1120,13.4f) }) };''')
w = w.replace("level) in new[]{ (-248f,-1036f,", "level) in new[]{ (866f,-1122f,20f,11f,13.4f), (-248f,-1036f,", 1)
(T / "world.cs").write_text(w, "utf-8")

n = (T / "nature.cs").read_text("utf-8-sig").replace("\r\n", "\n")
n = n.replace("(935f, -977f, 11f, 55f), (937f, -976f, 36f, 33f), (941f, -1046f, 13f, 15f), (929f, -1092f, 56f, 38f), ", "(866f, -1122f, 21f, 12f), ")
n = n.replace("x > 790 && x < 1080 && y < -920 && y > -1110 ) return false;   // Sable Heights sea view", "x > 832 && x < 1062 && y < -920 && y > -1270 ) return false;   // Sable Heights sea view and beach")
n = n.replace("\tshorePass = false;\n", '''	for ( int k = 0; k < 30000; k++ )   // the dune belt behind Sable Bay
	{
		float x = 770 + R01() * 340, y = -1060 - R01() * 110, z = Ground( x, y ), n = Fbm( x / 8 + 60, y / 8, 3 ); if ( z < 11.4f || z > 17 || R01() > Smooth( -.12f, .32f, n ) * Smooth( 11.4f, 12.6f, z ) * Smooth( 17, 15, z ) ) continue;
		Try( Pick( ("tallgrass_c", .5f), ("grass_clump_a", 4), ("grass_clump_b", 4), ("grass_clump_c", 5), ("dock_weed_clump", .4f), ("pine_bush_low_a", .12f) ), x, y, .3f, .55f );
	}
	shorePass = false;
''', 1)
(T / "nature.cs").write_text(n, "utf-8")
for text, key in ((w, "Sable Bay: below"), (w, '"cove", "Sable Bay Road"'), (w, "(866f,-1122f,20f"), (n, "the dune belt behind Sable Bay"), (n, "sea view and beach")):
    print(key, key in text)
print("old blocks gone", "x > 830 && x < 1030" not in w and "sea view: the hump" not in w)
