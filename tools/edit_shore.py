"""One-off edit, kept for reference: turns the rectangular beach in world.cs into a natural bay, and lets nature.cs plant its dunes."""
import re
from sb import ROOT

T = ROOT / "tools"
w = (T / "world.cs").read_text("utf-8-sig").replace("\r\n", "\n")
start = w.index("// Beaches. Town Beach replaces")
end = w.index("// Droplet", start) if "// Droplet" in w[start:] else w.index("\n// Roads: control points", start)
new = '''// Beaches. Town Beach is a crescent bay from the lighthouse headland to the port slipway, where a hump used to hide the sea from Harbour Row.
// Sable Cove is cut into the cliff below Sable Heights. sand[] 0..1 drives the ground material; shore[] is metres inland of the waterline.
var sand = new float[N * N]; var shore = new float[N * N]; var dune = new float[N * N]; Array.Fill( shore, 999f );
var bay = new (float x, float y)[] { (-260f, -1072f), (-215, -1064), (-185, -1046), (-150, -1029), (-100, -1012), (-50, -1002), (0, -998), (45, -995), (80, -988), (105, -981), (130, -975) };
float Bay( float x ) { int k = 0; while ( k + 2 < bay.Length && x > bay[k + 1].x ) k++; float t = Math.Clamp( (x - bay[k].x) / (bay[k + 1].x - bay[k].x), 0, 1 ); float m0 = k > 0 ? (bay[k + 1].y - bay[k - 1].y) / (bay[k + 1].x - bay[k - 1].x) : 0, m1 = k + 2 < bay.Length ? (bay[k + 2].y - bay[k].y) / (bay[k + 2].x - bay[k].x) : 0, l = bay[k + 1].x - bay[k].x, t2 = t * t, t3 = t2 * t; return (2 * t3 - 3 * t2 + 1) * bay[k].y + (t3 - 2 * t2 + t) * l * m0 + (3 * t2 - 2 * t3) * bay[k + 1].y + (t3 - t2) * l * m1; }
for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ )
{
	float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2; if ( y > -925 || y < -1200 ) continue; int o = j * N + i; float roll = Fbm( x / 34, y / 34, 3 ), big = Fbm( x / 75 + 4, y / 75, 2 );
	if ( x > -245 && x < 125 )
	{
		float cusp = MathF.Sin( x * .23f + Fbm( x / 60, 2.2f, 2 ) * 5 ) * 1.6f * (.4f + MathF.Abs( Fbm( x / 85, 9.1f, 2 ) ) * 1.6f);   // wave-cut scallops
		float line = Bay( x ) + Fbm( x / 48, 5.5f, 3 ) * 9 + cusp, d = y - line, back = MathF.Max( 20, -942 - line ), t = d / back, z;
		if ( d >= 0 )
		{
			z = 8 + 4.4f * (t < .3f ? t * 1.45f : .435f + (t - .3f) * .807f) + MathF.Exp( -MathF.Pow( (d - 19 - big * 9) / 5, 2 ) ) * .28f;                      // wet foreshore, storm berm, dry sand
			z += (Fbm( x / 17, y / 12, 3 ) * .5f + big * .5f) * Smooth( 4, 22, d ) * Smooth( 1.02f, .8f, t );
			float dn = MathF.Max( Smooth( 56, 76, x + roll * 14 ), Smooth( -176, -196, x + roll * 14 ) ) * Smooth( 17, 33, d + roll * 14 ); dune[o] = dn;
			z += dn * (.5f + MathF.Pow( MathF.Max( 0, .5f + Fbm( x / 13 + 7, y / 9, 3 ) * 1.25f ), 1.5f ) * 2.3f);
		}
		else z = 8 + (d > -32 ? d * .062f : -1.98f + (d + 32) * (.062f + MathF.Max( 0, -d - 50 ) * .0022f)) + MathF.Exp( -MathF.Pow( (d + 37 + big * 16) / 8, 2 ) ) * (.8f + roll);   // shelf with a broken sandbar
		z = Math.Clamp( z, -14, 15.5f );
		float top = x > 64 || x < -192 ? -950 + Fbm( x / 21, 1.3f, 3 ) * 22 : -941;   // beside the town the sand ends in a ragged edge, not at a wall
		float a = Smooth( -226, -192, x + roll * 26 ) * Smooth( 108, 88, x + roll * 9 ) * Smooth( top, top - 11, y ) * Smooth( -1200, -1150, y );
		h[o] += (z - h[o]) * a; sand[o] = MathF.Max( sand[o], Smooth( .25f, .9f, a + roll * .22f ) * (a > .02f ? 1 : 0) ); shore[o] = d;
	}
	if ( x > 830 && x < 1030 )
	{
		float line = -1086 - 11 * MathF.Pow( (x - 930) / 48, 2 ) + Fbm( x / 22, 3.7f, 3 ) * 7, l = y - line;
		float dx = (x - 930 - big * 10) / 66, dy = (y + 1090) / (y > -1090 ? 47 : 100), d = MathF.Sqrt( dx * dx + dy * dy ) + roll * .2f + Fbm( x / 9, y / 9, 2 ) * .05f;
		float z = l > 0 ? 8 + (l < 9 ? l * .11f : .99f + (l - 9) * .062f) + (Fbm( x / 11, y / 9, 3 ) * .45f) * Smooth( 3, 12, l ) : 8 + (l > -30 ? l * .075f : -2.25f + (l + 30) * (.075f + MathF.Max( 0, -l - 40 ) * .004f)); z = Math.Clamp( z, -14, 12.4f );
		float a = Smooth( 1.02f, .8f, d ); h[o] += (z - h[o]) * a; if ( a > .3f ) { sand[o] = MathF.Max( sand[o], Smooth( .82f, 1f, a ) ); shore[o] = l; }
	}
}

'''
w = w[:start] + new + w[end:].lstrip("\n")
# The step at the sea wall only where the wall stands.
w = w.replace("if ( x < -200 || x > 80 || y > -941.6f || y < -985 ) continue;", "if ( x < -198 || x > 74 || y > -941.6f || y < -975 ) continue;")
w = w.replace("w = Smooth( -200, -186, x ) * Smooth( 80, 68, x );", "w = Smooth( -198, -190, x ) * Smooth( 74, 66, x );")
a = w.rindex("\n", 0, w.index("if ( sand[o] > .08f + n * .25f )")) + 1; b = w.rindex("\n", 0, w.index("float rd = roadDist[o];", a)) + 1
w = w[:a] + '''\t\t\tif ( sand[o] > .04f && sand[o] > .3f + n * .5f && slope < .8f )
			{
				float d = shore[o], pebble = Smooth( 3.2f, 0, MathF.Abs( d - 11 - n2 * 14 ) ) * Smooth( -.05f, .3f, n );
				if ( d < 3.5f + n * 5 ) { a = 9; b = 6; f = Smooth( 5 + n * 5, -14, d ) * .6f; }                             // wet sand and shallows
				else if ( dune[o] > .25f ) { a = 9; b = 0; f = Smooth( -.12f, .3f, n + n2 * .5f ) * Smooth( .2f, .7f, dune[o] ) * .92f; }   // marram-grown dunes
				else { a = 9; b = 4; f = MathF.Max( pebble * .5f, Math.Clamp( n * .25f, 0, .12f ) ); }                          // dry sand with a pebbly strand line
			}
''' + w[b:]
(T / "world.cs").write_text(w, "utf-8")

n = (T / "nature.cs").read_text("utf-8-sig").replace("\r\n", "\n")
n = n.replace("(-68f, -950f, 150f, 92f)", "(-68f, -903f, 150f, 39f)")
if "bool shorePass" not in n:
    n = n.replace("// Hard placement limits live here and nowhere else.\n", "// Hard placement limits live here and nowhere else. The town beach stays open except during its own dune step.\nbool shorePass = false;\nbool OnBeach( float x, float y ) => x > -205 && x < 98 && y < -941 && y > -1075;\n")
    n = n.replace("\tif ( Site( x, y ) < (tree ? canopy : 3.5f) ) return false;\n", "\tif ( Site( x, y ) < (tree ? canopy : 3.5f) ) return false;\n\tif ( !shorePass && OnBeach( x, y ) ) return false;\n")
    n = n.replace("\t// 6. Ground cover beside the roads", '''\t// 5b. Dunes at both ends of the town beach: marram in tufts, a few low bushes at the back.
	shorePass = true;
	for ( int k = 0; k < 26000; k++ )
	{
		float x = k % 2 == 0 ? 58 + R01() * 44 : -222 + R01() * 46, y = -938 - R01() * 75, z = Ground( x, y ), n = Fbm( x / 8 + 60, y / 8, 3 ); if ( z < 10.6f || z > 16 || R01() > Smooth( -.12f, .32f, n ) * Smooth( 10.6f, 12f, z ) ) continue;
		Try( Pick( ("tallgrass_a", 3), ("tallgrass_b", 3), ("grass_clump_a", 2), ("grass_clump_c", 1.5f), ("pine_bush_low_a", y > -958 ? .25f : 0) ), x, y, .35f, .75f );
	}
	shorePass = false;
	// 6. Ground cover beside the roads''')
(T / "nature.cs").write_text(n, "utf-8")

s = (T / "make_sand.py").read_text("utf-8")
if "NoTiling" not in s:
    (T / "make_sand.py").write_text(s.replace('"Metalness": 0', '"Metalness": 0, "NoTiling": True'), "utf-8")
c = (T / "site_check.py").read_text("utf-8-sig")
if "slipway" not in c:
    (T / "site_check.py").write_text(c.replace('"lake": (890', '"slipway": (118, -960, 14, 32), "harbour row": (-54, -924, 60, 16), "lake": (890'), "utf-8")
print("ok", "bay" in w, "shorePass" in n)
