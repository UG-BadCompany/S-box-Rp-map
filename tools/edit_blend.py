"""One-off edit, kept for reference: lets the forest thin out into scrub, dune grass and sand towards the beach town (world.cs ground, nature.cs planting)."""
from sb import ROOT

T = ROOT / "tools"
w = (T / "world.cs").read_text("utf-8-sig").replace("\r\n", "\n")
a = w.index("// Beach town: the ground between the buildings"); a = w.rindex("\n", 0, a) + 1
b = w.index("float rd = roadDist[o];", a); b = w.rindex("\n", 0, b) + 1
w = w[:a] + '''			// Beach town: forest floor turns to grass, sandy grass and then pale sand with patches of dune grass, over about 90 m and in ragged tongues.
			if ( x > -330 && x < 380 && y > -990 && y < -745 && slope < .6f && sand[o] < .3f + n * .5f && !(x > -196 && x < 66 && y < -939.5f) )
			{
				float town = Smooth( -772, -868, y + n * 34 + n2 * 20 ) * Smooth( -318, -238, x + n * 36 ) * Smooth( 366, 300, x + n * 30 ) * Smooth( .6f, .3f, slope );
				if ( town > .62f ) { a = 9; b = 0; f = Math.Clamp( Smooth( -.02f, .34f, n * .8f + n2 * .5f ) * .62f + (1 - town) * 1.5f, 0, .85f ); }
				else if ( town > .02f ) { a = 0; b = 9; f = Smooth( .02f, .62f, town + n * .2f ) * .62f; }
			}
''' + w[b:]
(T / "world.cs").write_text(w, "utf-8", newline="\n")

n = (T / "nature.cs").read_text("utf-8-sig").replace("\r\n", "\n")
if "float Inland(" not in n:
    n = n.replace("bool shorePass = false;\n", '''bool shorePass = false;
// 0 at the beach town, 1 in the closed forest behind it: trees thin out over about 120 m, in tongues and clearings.
float Inland( float x, float y ) { float near = Smooth( 470, 350, MathF.Abs( x - 20 ) ) * Smooth( -640, -700, y ); return 1 - near * (1 - Smooth( -866, -690, y + Fbm( x / 52 + 9, y / 52, 3 ) * 96 )); }
''', 1)
    n = n.replace("\tif ( !shorePass && OnBeach( x, y ) ) return false;\n", '''\tif ( !shorePass && OnBeach( x, y ) ) return false;
	if ( tree && !shorePass && y < -640 && MathF.Abs( x - 20 ) < 470 ) { float inland = Inland( x, y ); if ( Hash( (int)MathF.Floor( x / 7 ) + 900, (int)MathF.Floor( y / 7 ) + 400 ) > inland * inland ) return false; }
''', 1)
    P = "models/ironvale_palms/"
    n = n.replace('["pine_shrub_tall_b#tree"]', f'["{P}naupaka.vmdl"] = (1f, .7f, 1.5f, .04f, .7f), ["{P}dune_grass.vmdl"] = (.5f, .8f, 1.5f, .04f, .5f), ["{P}agave.vmdl"] = (.8f, .7f, 1.3f, .03f, .6f), ["pine_shrub_tall_b#tree"]', 1)
    n = n.replace("\tshorePass = false;\n", f'''	// 5c. Coastal scrub between forest and town: wind-shaped low trees and bushes first, then sea shrubs and dune grass, in patches with sand between.
	for ( int k = 0; k < 90000; k++ )
	{{
		if ( (k & 4095) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = -330 + R01() * 700, y = -945 + R01() * 235, inl = Inland( x, y ); if ( inl > .93f || OnBeach( x, y ) || slope[At( x, y )] > .6f ) continue;
		float patch = Smooth( -.02f, .3f, Fbm( x / 15 + 300, y / 15, 3 ) ), low = Smooth( .55f, .12f, inl );   // low = near the sand
		if ( R01() > patch * (.25f + .75f * MathF.Sqrt( MathF.Max( 0, inl * (1 - inl) * 4 ) ) + low * .3f) ) continue;
		if ( R01() < .035f * (1 - low) + .006f ) {{ Try( Pick( ("oak_tree_3#young", 3), ("weed_tree_small", 3), ("weed_tree_large#slim", 1.2f), ("oak_tree_3#mature", 1.2f * inl) ), x, y, .35f, 1.6f ); continue; }}
		Try( Pick( ("oak_tree_3#bush", 1.6f * (1 - low)), ("budleja#shrub", 1.4f * (1 - low)), ("pine_bush_low_a", 1.4f), ("pine_bush_regular_a", 1f), ("large_weed_clump", .5f * (1 - low)), ("{P}naupaka.vmdl", (.2f + 2.6f * low) * Smooth( .12f, .34f, Fbm( x / 9 + 50, y / 9, 2 ) )), ("{P}dune_grass.vmdl", .8f + 7f * low),
			("grass_clump_a", 2.2f), ("grass_clump_b", 2f), ("grass_clump_c", 2.4f), ("{P}agave.vmdl", .25f * low) ), x, y, .4f, .62f );
	}}
	shorePass = false;
''', 1)
(T / "nature.cs").write_text(n, "utf-8", newline="\n")
print("ground", "ragged tongues" in w, "thinning", "float Inland(" in n, "scrub", "5c. Coastal scrub" in n)
