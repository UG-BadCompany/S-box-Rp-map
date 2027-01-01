"""One-off edit, kept for reference: Sable Bay goes from wooded hillside through dry grass and scrub to dunes and sand (world.cs ground, nature.cs planting)."""
from sb import ROOT

T = ROOT / "tools"
w = (T / "world.cs").read_text("utf-8-sig").replace("\r\n", "\n")
if "Sable Bay ground:" not in w:
    k = "float rd = roadDist[o];"; i = w.index(k, w.index("// Beach town: forest floor turns to grass")); i = w.rindex("\n", 0, i) + 1
    w = w[:i] + '''			// Sable Bay ground: sand reaches up the hillside in tongues, then sandy grass, then dry meadow with bare earth and leaf litter under the groves.
			if ( x > 742 && x < 1150 && y > -1185 && y < -934 && slope < .62f && sand[o] < .3f + n * .5f )
			{
				float d = y - SableLine( x ), side = Smooth( 742, 800, x + n * 30 ) * Smooth( 1150, 1080, x + n * 30 ), t = Smooth( 158, 66, d + n * 46 + n2 * 30 ) * side;
				if ( t > .64f ) { a = 9; b = 0; f = Math.Clamp( Smooth( -.05f, .3f, n + n2 * .5f ) * .7f + (1 - t) * 1.4f, 0, .88f ); }
				else if ( t > .02f ) { a = 0; b = 9; f = Smooth( .02f, .64f, t + n * .25f ) * .6f; }
				else if ( side > .3f && d < 262 ) { a = 0; b = n2 > .05f ? 7 : 5; f = Smooth( -.02f, .38f, n * .9f + n2 * .4f ) * .5f; }
			}
''' + w[i:]
    (T / "world.cs").write_text(w, "utf-8", newline="\n")

n = (T / "nature.cs").read_text("utf-8-sig").replace("\r\n", "\n")
if "float BayShore(" not in n:
    n = n.replace("bool Try( string id, float x, float y, float sizeBias", '''// Metres inland of Sable Bay's waterline (the smooth part of SableLine in world.cs); 999 elsewhere.
float BayShore( float x, float y ) => x > 742 && x < 1150 && y < -930 ? y + 1190 - 74 * MathF.Pow( MathF.Min( 1.35f, MathF.Abs( x - 938 ) / 172 ), 2.2f ) : 999;
bool Try( string id, float x, float y, float sizeBias''', 1)
    k = "\tif ( tree && !shorePass && y < -640"; assert k in n
    n = n.replace(k, '''	if ( tree && !shorePass && BayShore( x, y ) is < 240 and var bay ) { float grown = Smooth( 74, 205, bay + Fbm( x / 44 + 3, y / 44, 3 ) * 70 ); if ( Hash( (int)MathF.Floor( x / 8 ) + 700, (int)MathF.Floor( y / 8 ) + 300 ) > grown ) return false; }
''' + k, 1)
    P = "models/ironvale_palms/"; k = "\tshorePass = false;\n"; i = n.rindex(k, 0, n.index("// 6. Ground cover beside the roads"))
    n = n[:i] + f'''	// 5d. Sable Bay: the same change from wood to sand, sparser and wilder than at the town: low windswept trees, scrub in drifts, then dune grass.
	for ( int k = 0; k < 90000; k++ )
	{{
		if ( (k & 4095) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = 742 + R01() * 408, y = -1175 + R01() * 235, bay = BayShore( x, y ); if ( bay < 46 || bay > 235 || slope[At( x, y )] > .75f || Ground( x, y ) > 60 ) continue;
		float up = Smooth( 60, 190, bay + Fbm( x / 44 + 3, y / 44, 3 ) * 50 ), drift = Smooth( -.12f, .2f, Fbm( x / 17 + 700, y / 13, 3 ) ), low = 1 - Smooth( .1f, .5f, up );
		if ( R01() > drift * (.5f + .5f * MathF.Sqrt( MathF.Max( 0, up * (1 - up) * 4 ) )) ) continue;
		if ( up > .22f && R01() < .022f ) {{ Try( Pick( ("oak_tree_3#young", 4), ("weed_tree_small", 2.5f), ("oak_tree_3#mature", up) ), x, y, .25f, 1.8f ); continue; }}
		Try( Pick( ("oak_tree_3#bush", 1.5f * up), ("budleja#shrub", 1.1f * up), ("pine_bush_low_a", 1.6f), ("pine_bush_regular_a", 1f), ("pine_bush_regular_b", .7f), ("{P}naupaka.vmdl", 1.5f * low * Smooth( .12f, .34f, Fbm( x / 9 + 50, y / 9, 2 ) )), ("{P}dune_grass.vmdl", .6f + 7f * low),
			("grass_clump_a", 2.6f), ("grass_clump_b", 2.4f), ("grass_clump_c", 2.6f), ("rock_scatter_pile_01", .05f), ("{P}agave.vmdl", .12f * low) ), x, y, .4f, .62f );
	}}
''' + n[i:]
    (T / "nature.cs").write_text(n, "utf-8", newline="\n")
print("ground", "Sable Bay ground:" in w, "thinning", "float BayShore(" in n, "scrub", "5d. Sable Bay" in n)
