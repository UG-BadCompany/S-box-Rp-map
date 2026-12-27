// Ironvale County vegetation and scattered rock. Run: python sb.py cs lib.cs nature.cs
// Trees, shrubs, reeds and rocks are painted into Sandbox.Clutter.ClutterGridSystem (GPU instanced, saved in the scene,
// trunk collision near the camera). Everything painted belongs to this script: it is cleared and rebuilt on every run.
// Safe to re-run after other areas change: anything standing on the terrain is traced and avoided.
const float DENSITY = 1f;          // tree and shrub multiplier
const float SEA = 8f, LAKE = 124f;
const int SEED = 40817;

float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
float Noise( float x, float y )
{
	int ix = (int)MathF.Floor( x ), iy = (int)MathF.Floor( y ); float fx = x - ix, fy = y - iy;
	fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
	float a = Hash( ix, iy ), b = Hash( ix + 1, iy ), c = Hash( ix, iy + 1 ), d = Hash( ix + 1, iy + 1 );
	return (a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy) * 2 - 1;
}
float Fbm( float x, float y, int o ) { float s = 0, a = .5f; for ( int i = 0; i < o; i++ ) { s += Noise( x, y ) * a; (x, y) = (x * 1.6f + y * 1.2f + 17.3f, y * 1.6f - x * 1.2f + 9.1f); a *= .5f; } return s; }

// ---- Terrain fields on a 2.5 m grid: height, slope, dampness (hollows positive), cliff above, distance to carriageway edge.
var roadPts = new List<Vector2>();
const int G = 1024; const float GC = 2.5f;
var hf = new float[G * G]; var slope = new float[G * G]; var damp = new float[G * G]; var foot = new float[G * G]; var road = new float[G * G];
var roadsFile = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) );
int At( float x, float y ) => Math.Clamp( (int)((y + 1280) / GC), 0, G - 1 ) * G + Math.Clamp( (int)((x + 1280) / GC), 0, G - 1 );
await Task.Run( () =>
{
	for ( int j = 0; j < G; j++ ) for ( int i = 0; i < G; i++ ) hf[j * G + i] = Ground( (i + .5f) * GC - 1280, (j + .5f) * GC - 1280 );
	float H( int i, int j ) => hf[Math.Clamp( j, 0, G - 1 ) * G + Math.Clamp( i, 0, G - 1 )];
	for ( int j = 0; j < G; j++ ) for ( int i = 0; i < G; i++ )
	{
		float gx = (H( i + 1, j ) - H( i - 1, j )) / (2 * GC), gy = (H( i, j + 1 ) - H( i, j - 1 )) / (2 * GC);
		slope[j * G + i] = MathF.Sqrt( gx * gx + gy * gy );
		damp[j * G + i] = Math.Clamp( ((H( i + 8, j ) + H( i - 8, j ) + H( i, j + 8 ) + H( i, j - 8 )) / 4 - H( i, j )) / 5f, -1, 1 );
	}
	for ( int j = 0; j < G; j++ ) for ( int i = 0; i < G; i++ )
	{
		float best = 0, z = H( i, j );
		for ( int k = 0; k < 12; k++ ) { float a = k * MathF.PI / 6; for ( int s = 3; s <= 9; s += 3 ) best = MathF.Max( best, (H( i + (int)(MathF.Cos( a ) * s), j + (int)(MathF.Sin( a ) * s) ) - z) / (s * GC) ); }
		foot[j * G + i] = best;
	}
	Array.Fill( road, 60f );
	using var doc = System.Text.Json.JsonDocument.Parse( roadsFile );
	foreach ( var r in doc.RootElement.EnumerateArray() )
	{
		float half = r.GetProperty( "half" ).GetSingle();
		foreach ( var p in r.GetProperty( "pts" ).EnumerateArray() )
		{
			if ( p[5].GetSingle() > .5f ) continue;   // the ground above a bore is free
			float px = p[0].GetSingle(), py = p[1].GetSingle(); roadPts.Add( new Vector2( px, py ) ); int ci = (int)((px + 1280) / GC), cj = (int)((py + 1280) / GC), R = 26;
			for ( int j = Math.Max( 0, cj - R ); j <= Math.Min( G - 1, cj + R ); j++ ) for ( int i = Math.Max( 0, ci - R ); i <= Math.Min( G - 1, ci + R ); i++ )
			{
				// Distance is taken from the far side of the cell, so a position anywhere in it is at least this far away.
				float dx = (i + .5f) * GC - 1280 - px, dy = (j + .5f) * GC - 1280 - py, d = MathF.Sqrt( dx * dx + dy * dy ) - half - 1.8f;
				if ( d < road[j * G + i] ) road[j * G + i] = d;
			}
		}
	}
} );
var sites = new[] { (-68f, -950f, 150f, 92f), (930f, -1085f, 52f, 40f), (-248f, -1036f, 13f, 12f), (-167f, -672f, 5f, 5f), (-203f, -702f, 5f, 5f), (455f, 542f, 4f, 4f), (-361f, -921f, 3f, 3f), (-888f, 859f, 14f, 14f), (717f, 946f, 7f, 7f), (933f, 438f, 4f, 4f), (-830f, -925f, 45f, 30f), (-750f, -983f, 14f, 10f), (718f, 660f, 9f, 9f), (801f, 829f, 9f, 9f), (864f, 847f, 9f, 11f), (912f, 848f, 9f, 11f), (1082f, 743f, 8f, 8f), (769f, 656f, 9f, 9f), (981f, 794f, 9f, 9f), (1034f, 700f, 11f, 9f), (1064f, 612f, 12f, 14f), (1035f, 740f, 15f, 18f), (955f, 851f, 6f, 6f), (866f, 832f, 3f, 10f), (912f, 832f, 3f, 10f), (739f, 871f, 3f, 3f), (940f, -840f, 95f, 85f), (-800f, 935f, 42f, 34f), (-513f, 862f, 34f, 28f), (430f, 290f, 42f, 34f), (795f, 1008f, 40f, 26f), (960f, -165f, 70f, 32f), (1045f, 380f, 30f, 25f), (-130f, -575f, 38f, 28f), (915f, 607f, 45f, 33f), (940f, 657f, 25f, 33f), (985f, 621f, 8f, 8f), (768f, 787f, 8f, 8f), (-866f, -735f, 22f, 16f), (-815f, -935f, 14f, 14f), (-330f, -190f, 215f, 215f), (-850f, 655f, 75f, 38f), (-850f, 455f, 75f, 38f), (345f, -235f, 75f, 60f), (515f, -255f, 55f, 60f), (-10f, 880f, 70f, 40f), (392f, -44f, 84f, 46f), (-277f, -135f, 42f, 36f), (-850f, 560f, 75f, 40f), (210f, -915f, 80f, 70f), (985f, -345f, 80f, 80f), (70f, 730f, 70f, 42f),
	(-900f, -770f, 65f, 45f), (915f, 600f, 45f, 24f), (-195f, -135f, 14f, 14f), (262f, -105f, 38f, 26f) };
// Harlan farm land: another script places the fields and fences, so only a rare tree here.
bool Farm( float x, float y ) => x > -150 && x < 250 && y > 640 && y < 860;
float Site( float x, float y ) { float d = 1e9f; foreach ( var (cx, cy, hx, hy) in sites ) d = MathF.Min( d, MathF.Max( MathF.Abs( x - cx ) - hx, MathF.Abs( y - cy ) - hy ) ); return d; }

// ---- Species. r = spacing radius in metres, sink = metres pushed into the ground, tilt = share of the ground slope followed.
var spec = new Dictionary<string, (float r, float lo, float hi, float sink, float tilt)>
{
	["oak_tree_3#veteran"] = (3.1f, 1.65f, 2.15f, .16f, 0), ["oak_tree_3#mature"] = (2.9f, 1.05f, 1.7f, .1f, 0), ["oak_tree_3#young"] = (2.5f, .5f, 1f, .06f, 0),
	["weed_tree_large#tall"] = (1.7f, 1.1f, 1.75f, .06f, 0), ["weed_tree_large#slim"] = (1.7f, .55f, 1.05f, .05f, 0), ["weed_tree_small"] = (1f, .8f, 2.2f, .03f, 0),
	["pine_shrub_tall_b#tree"] = (1.7f, 1.7f, 2.7f, .06f, 0), ["pine_shrub_tall_a#tree"] = (1.6f, 1.6f, 2.5f, .05f, 0), ["pine_shrub_tall_b"] = (2.4f, 1.3f, 2.6f, .06f, 0), ["pine_shrub_tall_a"] = (1.8f, 1.1f, 2.4f, .05f, 0),
	["budleja#shrub"] = (.62f, 1.3f, 2.7f, .03f, .3f), ["large_weed_clump"] = (.9f, .7f, 1.6f, .03f, .7f), ["oak_tree_3#bush"] = (2f, .2f, .42f, .08f, 0),
	["beech_bush_regular_medium_a"] = (1.5f, .7f, 1.3f, .08f, .6f), ["beech_bush_regular_small"] = (1.1f, .7f, 1.4f, .05f, .6f),
	["beech_bush_small"] = (1.6f, .7f, 1.2f, .08f, .6f), ["beech_shrub_tall_small"] = (1.5f, .8f, 1.4f, .05f, .3f), 
	["pine_bush_low_a"] = (1.5f, .6f, 1.2f, .08f, .7f), ["pine_bush_regular_a"] = (.9f, .6f, 1.3f, .05f, .6f), ["pine_bush_regular_b"] = (1f, .6f, 1.2f, .05f, .6f),
	["tallgrass_a"] = (.55f, .55f, .95f, .04f, .3f), ["tallgrass_b"] = (.55f, .6f, 1f, .04f, .3f), ["tallgrass_c"] = (.5f, .6f, 1.1f, .04f, .3f),
	["grass_clump_a"] = (.75f, .7f, 1.5f, 0, 1), ["grass_clump_b"] = (.7f, .7f, 1.5f, 0, 1), ["grass_clump_c"] = (.3f, .8f, 1.8f, 0, 1), ["dock_weed_clump"] = (.35f, .7f, 1.4f, .01f, .6f), ["budleja"] = (.6f, .6f, 1.2f, .02f, .4f),
	["rock_scatter_01"] = (.9f, 2f, 8f, 0, .8f), ["rock_scatter_02"] = (.9f, 2f, 9f, 0, .8f), ["rock_scatter_03"] = (.9f, 2f, 9f, 0, .8f),
	["rock_scatter_pile_01"] = (1f, 1f, 2.6f, .02f, 1), ["rock_scatter_pile_04"] = (1f, 1f, 2.6f, .02f, 1), ["rock_scatter_pile_05"] = (1.4f, .9f, 1.8f, .02f, 1)
};
string ModelOf( string id ) => id.Split( '#' )[0];   // the part after # is a size class of the same model
await Models( string.Join( ' ', spec.Keys.Select( ModelOf ).Distinct() ) );
bool IsTree( string id ) => id.Contains( "tree" ) || id.Contains( "shrub_tall_" ) && id.StartsWith( "pine" );
bool IsRock( string id ) => id.StartsWith( "rock" );

var rng = new Random( SEED ); float R01() => (float)rng.NextDouble();
string Pick( params (string id, float w)[] set ) { float t = R01() * set.Sum( s => s.w ); foreach ( var (id, w) in set ) if ( (t -= w) <= 0 ) return id; return set[^1].id; }
var placed = new List<(string id, float x, float y, float scale, float yaw)>();
var taken = new Dictionary<(int, int), List<(float x, float y, float r)>>();
bool Free( float x, float y, float r )
{
	int cx = (int)MathF.Floor( x / 8 ), cy = (int)MathF.Floor( y / 8 );
	for ( int j = cy - 2; j <= cy + 2; j++ ) for ( int i = cx - 2; i <= cx + 2; i++ ) if ( taken.TryGetValue( (i, j), out var l ) ) foreach ( var o in l ) { float s = o.r + r; if ( (o.x - x) * (o.x - x) + (o.y - y) * (o.y - y) < s * s ) return false; }
	return true;
}
// Hard placement limits live here and nowhere else.
bool Try( string id, float x, float y, float sizeBias = .5f, float spacing = 1 )
{
	var s = spec[id]; if ( MathF.Abs( x ) > 1274 || MathF.Abs( y ) > 1274 ) return false;
	float scale = s.lo + (s.hi - s.lo) * Math.Clamp( sizeBias + (R01() + R01() - 1) * .5f, 0, 1 ), r = s.r * scale * spacing; int o = At( x, y ); float z = Ground( x, y );
	bool tree = IsTree( id ), rock = IsRock( id ), reed = id.StartsWith( "tallgrass" );
	bool cover = id.StartsWith( "grass_clump" ) || id == "dock_weed_clump";
	float edge = road[o], canopy = MathF.Max( 6.2f, id.StartsWith( "oak" ) ? 4.3f * scale + .5f : 0 );   // trunk at least 6 m off, and no crown over the carriageway
	if ( edge < (tree ? canopy : reed || cover ? 1.2f : 3f + (id.Contains( "wide" ) ? 2.4f * scale : id.Contains( "#shrub" ) ? .4f * scale : 0)) ) return false;
	if ( Site( x, y ) < (tree ? canopy : 3.5f) ) return false;
	if ( (tree || id.Contains( "#shrub" )) && x > 790 && x < 1080 && y < -920 && y > -1110 ) return false;   // Sable Heights sea view
	float gx = Ground( x + 1.25f, y ) - Ground( x - 1.25f, y ), gy = Ground( x, y + 1.25f ) - Ground( x, y - 1.25f );
	if ( slope[o] > .97f || gx * gx + gy * gy > 2.5f * 2.5f * (tree ? .85f : .95f) ) return false;
	if ( z < SEA + (reed ? .15f : 1.2f) ) return false;
	if ( (x - 900) * (x - 900) + (y - 745) * (y - 745) < 270 * 270 && z < LAKE + (reed ? -.12f : tree ? .9f : .4f) ) return false;
	if ( !Free( x, y, r ) ) return false;
	int cx = (int)MathF.Floor( x / 8 ), cy = (int)MathF.Floor( y / 8 ); if ( !taken.TryGetValue( (cx, cy), out var l ) ) taken[(cx, cy)] = l = new(); l.Add( (x, y, r) );
	placed.Add( (id, x, y, scale, R01() * 360) ); return true;
}

// Only oak_tree_3 and the weed_tree models serve as broadleaf trees. All tree_oak_* models (green, dry and dead) have dark leaves with no
// light transmission and turn blue under the sky lighting; a tint does not cure it. Variety comes from size classes, stands and tall shrubs.
// ---- Regions
var basins = new (float x, float y, float rx, float ry, float keep)[] {   // keep = share of the wild tree cover left on the valley floor
	(-330, -180, 330, 280, .03f), (440, -150, 300, 240, .04f), (120, -850, 470, 160, .06f), (-760, 560, 300, 260, .16f), (80, 800, 380, 250, .05f), (850, 700, 230, 190, .75f) };
float Bad( float x, float y ) => 1 - Smooth( 330, 500, MathF.Sqrt( (x + 880) * (x + 880) + (y + 700) * (y + 700) ) + Fbm( x / 60, y / 60, 3 ) * 90 );
float Quarry( float x, float y ) => MathF.Sqrt( (x - 985) * (x - 985) + (y + 345) * (y + 345) );
// Tree cover 0..1 for the temperate part of the county.
float Wood( float x, float y )
{
	int o = At( x, y ); float s = slope[o], z = hf[o];
	float v = .5f + Fbm( x / 190, y / 190, 3 ) * .95f + Fbm( x / 46 + 31, y / 46, 3 ) * .6f + damp[o] * .22f;
	v += Smooth( .1f, .3f, s ) * .3f - Smooth( .68f, .92f, s ) * .55f;
	v -= Smooth( 125, 205, z + Fbm( x / 80, y / 80, 2 ) * 30 ) * .85f + Smooth( 22, 9, z ) * .6f;
	float keep = 1; foreach ( var b in basins ) { float d = MathF.Sqrt( (x - b.x) * (x - b.x) / (b.rx * b.rx) + (y - b.y) * (y - b.y) / (b.ry * b.ry) ) + Fbm( x / 70, y / 70, 2 ) * .16f; keep = MathF.Min( keep, b.keep + (1 - b.keep) * Smooth( .72f, 1.02f, d ) ); }
	keep = MathF.Max( keep, Smooth( .22f, .38f, s ) );
	return Smooth( .36f, .7f, v ) * keep * Smooth( 192, 240, Quarry( x, y ) );
}

float SegDist( float x, float y, float ax, float ay, float bx, float by ) { float dx = bx - ax, dy = by - ay, t = Math.Clamp( ((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy), 0, 1 ); dx = ax + dx * t - x; dy = ay + dy * t - y; return MathF.Sqrt( dx * dx + dy * dy ); }
float Blackpine( float x, float y )
{
	float d = MathF.Min( SegDist( x, y, -290, -440, -130, -575 ), SegDist( x, y, -130, -575, -15, -790 ) ) + Fbm( x / 65 + 20, y / 65, 3 ) * 70;
	return Smooth( 190, 120, d ) * Smooth( 9, 14, hf[At( x, y )] );
}
await Task.Run( () =>
{
	int darts = (int)(400000 * DENSITY);
	// 1. Woodland canopy. Species follow size-class noise, so stands differ from each other.
	for ( int k = 0; k < darts; k++ )
	{
		if ( (k & 4095) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = R01() * 2540 - 1270, y = R01() * 2540 - 1270, bad = Bad( x, y ); int o = At( x, y );
		if ( R01() < bad )
		{
			// Badlands: isolated survivors, mostly along the dry washes.
			float n = Fbm( x / 90 + 5, y / 90, 3 ); if ( R01() > .012f + Smooth( .1f, .6f, damp[o] + n * .5f ) * .09f ) continue;
			Try( Pick( ("pine_shrub_tall_b", 3), ("pine_shrub_tall_a", 3), ("weed_tree_small", 2), ("oak_tree_3#young", .7f) ), x, y, .3f, 1.5f ); continue;
		}
		float w = Wood( x, y ) * (Farm( x, y ) ? .12f : 1); if ( R01() > w ) continue;
		float z = hf[o], high = Smooth( 120, 180, z ), stand = Fbm( x / 75 + 60, y / 75, 2 ) + .5f, open = 1 - w;
		// Two slow noises split the woods into stands: old oak, mixed, slim regrowth and scrubby thicket.
		float regrow = Smooth( .05f, .45f, Fbm( x / 58 - 90, y / 58 + 12, 2 ) ), old = Smooth( .45f, .75f, stand ) * (1 - high) * (1 - regrow * .8f);
		var id = Pick( ("oak_tree_3#veteran", .25f + old * 3.2f), ("oak_tree_3#mature", 2.3f * (1 - high * .7f) * (1 - regrow * .7f)), ("oak_tree_3#young", .9f + open * .8f + regrow * .5f),
			("weed_tree_large#tall", (.7f + regrow * 3f) * (1 - high * .5f)), ("weed_tree_large#slim", .5f + regrow * 1.5f + open * .6f), ("weed_tree_small", .3f + open * .5f + regrow * .5f),
			("pine_shrub_tall_b", .1f + high * 3f), ("pine_shrub_tall_a", .05f + high * 1.4f), ("oak_tree_3#bush", .35f + open * .6f), ("budleja#shrub", .5f + open * .6f) );
		Try( id, x, y, .5f + damp[o] * .3f - high * .35f, .72f + R01() * .55f + open * .5f );
	}
	// 1b. Blackpine: a dense dark forest on both sides of Blackpine Road, between downtown and the coast road.
	for ( int k = 0; k < 150000; k++ )
	{
		if ( (k & 4095) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = -560 + R01() * 780, y = -860 + R01() * 480, p = Blackpine( x, y ); if ( R01() > p ) continue;
		float pines = Smooth( -.25f, .2f, Fbm( x / 70 + 140, y / 70, 2 ) );   // pine stands with pockets of old broadleaf
		if ( k < 95000 ) Try( Pick( ("pine_shrub_tall_b#tree", 2.6f * pines), ("pine_shrub_tall_a#tree", 1.6f * pines), ("weed_tree_large#tall", 2.4f), ("oak_tree_3#mature", 1.4f * (1.1f - pines)), ("oak_tree_3#veteran", .8f * (1.1f - pines)) ), x, y, .55f, .62f );
		else if ( Fbm( x / 14 + 77, y / 14, 2 ) > -.1f ) Try( Pick( ("pine_bush_low_a", 2), ("pine_bush_regular_a", 2), ("pine_bush_regular_b", 2), ("large_weed_clump", 1), ("weed_tree_small", 1), ("rock_scatter_pile_01", .25f) ), x, y, .4f, .6f );
	}
	int trees = placed.Count;
	// 2. Lone field and roadside trees in the open valleys.
	for ( int k = 0; k < 5200 * DENSITY; k++ )
	{
		float x = R01() * 2500 - 1250, y = R01() * 2500 - 1250; int o = At( x, y ); if ( R01() < Bad( x, y ) || Quarry( x, y ) < 215 || slope[o] > .35f || Farm( x, y ) && R01() > .15f ) continue;
		float rd = road[o], n = Fbm( x / 38 + 80, y / 38, 2 ); if ( R01() > (rd < 26 ? .5f : .1f) * Smooth( -.1f, .35f, n ) ) continue;
		Try( Pick( ("oak_tree_3#veteran", 1.5f), ("oak_tree_3#mature", 3), ("oak_tree_3#young", 1.5f), ("weed_tree_large#tall", 1.2f), ("oak_tree_3#bush", .8f) ), x, y, .6f, 1.4f );
	}
	// 3. Farmland hedgerows round irregular fields in the rural basin, with the odd standard oak and gateways.
	var seeds = new List<Vector2>(); for ( int j = -4; j <= 4; j++ ) for ( int i = -5; i <= 5; i++ ) seeds.Add( new Vector2( 80 + (i + (Hash( i + 40, j + 7 ) - .5f) * .75f) * 96, 800 + (j + (Hash( i + 9, j + 70 ) - .5f) * .75f) * 88 ) );
	for ( int k = 0; k < 120000; k++ )
	{
		float x = 80 + (R01() * 2 - 1) * 400, y = 800 + (R01() * 2 - 1) * 270; float e = (x - 80) * (x - 80) / (400f * 400) + (y - 800) * (y - 800) / (270f * 270); if ( e > 1 || slope[At( x, y )] > .3f || Farm( x, y ) ) continue;
		float a = 1e9f, b = 1e9f; Vector2 pa = default, pb = default; var q = new Vector2( x + Fbm( x / 40, y / 40, 2 ) * 7, y + Fbm( x / 40 + 9, y / 40, 2 ) * 7 );
		foreach ( var s in seeds ) { float d = (s - q).Length; if ( d < a ) { b = a; pb = pa; a = d; pa = s; } else if ( d < b ) { b = d; pb = s; } }
		if ( b - a > 1.7f || Fbm( (pa.x + pb.x) / 50, (pa.y + pb.y) / 50, 1 ) < -.22f || Noise( x / 9, y / 9 ) > .62f ) continue;
		if ( R01() < .045f ) Try( Pick( ("oak_tree_3#mature", 3), ("oak_tree_3#veteran", 1), ("weed_tree_large#tall", 1) ), x, y, .6f, .9f );
		else Try( Pick( ("budleja#shrub", 5), ("oak_tree_3#bush", 1.6f), ("large_weed_clump", .8f), ("beech_bush_regular_medium_a", .8f) ), x, y, .55f, .5f );
	}
	// 4. Understorey: thickest on wood edges, lighter under closed canopy, pine scrub on the high ground, dry scrub in the badlands.
	for ( int k = 0; k < 190000 * DENSITY; k++ )
	{
		if ( (k & 4095) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = R01() * 2540 - 1270, y = R01() * 2540 - 1270, bad = Bad( x, y ); int o = At( x, y ); if ( Quarry( x, y ) < 200 ) continue;
		float n = Fbm( x / 17 + 200, y / 17, 3 );
		if ( R01() < bad )
		{
			if ( R01() > .03f + Smooth( .05f, .5f, n + damp[o] * .4f ) * .16f ) continue;
			Try( Pick( ("pine_bush_low_a", 2), ("pine_bush_regular_a", 3), ("pine_bush_regular_b", 2), ("weed_tree_small", .8f) ), x, y, .3f, 1.3f ); continue;
		}
		if ( Farm( x, y ) && R01() > .15f ) continue;
		float w = Wood( x, y ), edgeW = w * (1 - w) * 4, high = Smooth( 125, 185, hf[o] );
		if ( R01() > (edgeW * .5f + w * .13f + high * .1f + .012f) * Smooth( -.15f, .35f, n ) ) continue;
		Try( R01() < high ? Pick( ("pine_bush_low_a", 2), ("pine_bush_regular_a", 2), ("pine_bush_regular_b", 2), ("pine_shrub_tall_a", 1) )
			: Pick( ("budleja#shrub", 5), ("large_weed_clump", 1.2f), ("oak_tree_3#bush", 1.8f), ("weed_tree_small", 2), ("beech_bush_regular_medium_a", .5f), ("beech_bush_regular_small", .5f), ("beech_bush_small", .3f), ("beech_shrub_tall_small", .4f) ), x, y, .5f, .75f );
	}
	// 5. Reeds and tall grass: lake margin first, then the sheltered parts of the shore.
	for ( int k = 0; k < 90000; k++ )
	{
		float a = R01() * MathF.Tau, d = 60 + R01() * 190, x = 900 + MathF.Cos( a ) * d, y = 745 + MathF.Sin( a ) * d, z = Ground( x, y );
		if ( z > LAKE + 1.7f || Fbm( x / 13, y / 13, 2 ) < -.02f + Smooth( LAKE + .3f, LAKE + 1.7f, z ) * .3f ) continue;
		Try( Pick( ("tallgrass_a", 2), ("tallgrass_b", 2), ("tallgrass_c", 1) ), x, y, .55f, .85f );
	}
	for ( int k = 0; k < 150000; k++ )
	{
		float x = R01() * 2500 - 1250, y = -1120 + R01() * 330, z = Ground( x, y ); if ( z > SEA + 2.6f || slope[At( x, y )] > .4f ) continue;
		if ( Fbm( x / 24, y / 24, 3 ) < .16f + Smooth( SEA + 1, SEA + 2.6f, z ) * .3f ) continue;
		Try( Pick( ("tallgrass_a", 1), ("tallgrass_b", 2), ("tallgrass_c", 2) ), x, y, .4f, 1.1f );
	}
	// 6. Ground cover beside the roads, where players see the ground from close up. A streamed ClutterComponent would cover
	// everything, but it only saves its ClutterDefinition when that is an asset file, so this is painted too.
	for ( int k = 0; k < 700000; k++ )
	{
		if ( (k & 4095) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		var rp = roadPts[rng.Next( roadPts.Count )]; float x = rp.x + (R01() * 2 - 1) * 32, y = rp.y + (R01() * 2 - 1) * 32; int o = At( x, y ); if ( road[o] > 24 || slope[o] > .6f || Quarry( x, y ) < 200 || Farm( x, y ) && road[o] > 6 ) continue;
		float n = Fbm( x / 11 + 400, y / 11, 3 ), bad = Bad( x, y ); if ( R01() > Smooth( -.2f, .3f, n ) * Smooth( 24, 8, road[o] ) * (1 - bad * .93f) ) continue;
		Try( Pick( ("grass_clump_a", 3), ("grass_clump_b", 3), ("grass_clump_c", 2), ("dock_weed_clump", .5f), ("tallgrass_c", .12f), ("budleja", .15f) ), x, y, .5f, 1 );
	}
	// 7. Rock: talus under steep faces, coarser close to the face; a little loose stone in the badlands.
	for ( int k = 0; k < 420000; k++ )
	{
		if ( (k & 4095) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = R01() * 2540 - 1270, y = R01() * 2540 - 1270; int o = At( x, y ); if ( Quarry( x, y ) < 196 ) continue;
		float n = Fbm( x / 21 + 300, y / 21, 3 ), f = Smooth( .66f, 1.05f, foot[o] ) * Smooth( .9f, .5f, slope[o] ), bad = Bad( x, y );
		if ( R01() > (f * .75f + bad * .05f) * Smooth( -.1f, .4f, n ) ) continue;
		float big = MathF.Pow( R01(), 2.2f );
		Try( Pick( ("rock_scatter_01", 2), ("rock_scatter_02", 2), ("rock_scatter_03", 2), ("rock_scatter_pile_01", 2), ("rock_scatter_pile_04", 1.5f), ("rock_scatter_pile_05", .5f) ), x, y, big, .8f );
	}
} );

// ---- Paint. Whatever already stands on the terrain (buildings, decks, props) is found by a trace and left clear.
var root = Root( "Nature" );
var sys = scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); sys.ClearAllPainted(); sys.Flush();
var entries = modelCache.Keys.ToDictionary( id => id, id => new Sandbox.Clutter.ClutterEntry { Model = modelCache[id], EnablePhysics = (modelCache[id].Physics?.Parts.Count ?? 0) > 0 } );
var terrain = scene.GetAllComponents<Terrain>().First().GameObject;
// Footprints of everything other scripts have built, on a 1 m grid. Large merged meshes are entered face by face, so a long
// path does not clear its whole bounding box. Roads come from roads.json; tunnels are below ground.
var built = new HashSet<(int, int)>(); int builtParts = 0;
void Occupy( BBox b )
{
	var lo = b.Mins / U; var hi = b.Maxs / U; float g = Ground( (lo.x + hi.x) / 2, (lo.y + hi.y) / 2 ); if ( hi.z < g - .3f || lo.z > g + 12 ) return;
	if ( hi.x - lo.x > 200 || hi.y - lo.y > 200 ) return; builtParts++;
	for ( int j = (int)MathF.Floor( lo.y ); j <= (int)MathF.Floor( hi.y ); j++ ) for ( int i = (int)MathF.Floor( lo.x ); i <= (int)MathF.Floor( hi.x ); i++ ) built.Add( (i, j) );
}
foreach ( var other in scene.Children.Where( c => c.Name is not ("Nature" or "Ironvale Terrain" or "Road Network" or "Tunnels" or "Environment" or "Spawn Point" or "editor_camera") ).ToArray() )
{
	cancellationToken.ThrowIfCancellationRequested();
	foreach ( var r in other.GetComponentsInChildren<ModelRenderer>( true ) ) if ( r.Model is not null ) Occupy( r.Bounds );
	foreach ( var m in other.GetComponentsInChildren<MeshComponent>( true ) )
	{
		var b = m.GetWorldBounds(); if ( m.Mesh is null || b.Size.x < 12 * U && b.Size.y < 12 * U ) { Occupy( b ); continue; }
		foreach ( var f in m.Mesh.FaceHandles ) Occupy( BBox.FromPoints( m.Mesh.GetFaceVertexPositions( f, m.WorldTransform ) ) );
	}
}
bool Built( float x, float y, float r ) { for ( float b = -r; b <= r; b += 1 ) for ( float a = -r; a <= r; a += 1 ) if ( built.Contains( ((int)MathF.Floor( x + a ), (int)MathF.Floor( y + b )) ) ) return true; return false; }
var counts = new SortedDictionary<string, int>(); int blocked = 0, missed = 0, seen = 0;
var rocks = new GameObject( true, "Boulder collision" ) { Parent = root }; rocks.Tags.Add( "world" ); int solidRocks = 0;
foreach ( var (id, x, y, scale, yaw) in placed )
{
	if ( (seen++ & 4095) == 0 ) cancellationToken.ThrowIfCancellationRequested();
	if ( Built( x, y, IsTree( id ) ? 3 : 1 ) ) { blocked++; continue; }
	var s = spec[id]; float z = Ground( x, y ); var at = new Vector3( x, y, z ) * U;
	var tr = scene.Trace.Ray( at + Vector3.Up * 60 * U, at - Vector3.Up * 2 * U ).Radius( (IsTree( id ) ? 1.6f : .5f) * U ).Run();
	if ( tr.Hit && tr.GameObject != terrain ) { blocked++; continue; }
	if ( !tr.Hit ) missed++;
	float e = 1.5f; var n = new Vector3( Ground( x - e, y ) - Ground( x + e, y ), Ground( x, y - e ) - Ground( x, y + e ), 2 * e ).Normal;
	var up = Vector3.Lerp( Vector3.Up, n, s.tilt ).Normal; if ( IsTree( id ) ) up = (Vector3.Up + new Vector3( Hash( (int)(x * 7), 1 ) - .5f, Hash( (int)(y * 7), 2 ) - .5f, 0 ) * .2f).Normal;
	var rot = Rotation.FromToRotation( Vector3.Up, up ) * Rotation.FromYaw( yaw );
	if ( id is "rock_scatter_01" or "rock_scatter_02" or "rock_scatter_03" ) rot *= Rotation.From( (Hash( (int)(x * 9), 3 ) - .5f) * 50, 0, (Hash( (int)(y * 9), 4 ) - .5f) * 50 );
	var model = ModelOf( id ); sys.Paint( entries[model], at - Vector3.Up * s.sink * scale * U, rot, scale );
	counts[model] = counts.GetValueOrDefault( model ) + 1;
	if ( id.StartsWith( "rock_scatter_0" ) && scale > 4.5f ) { var c = rocks.Components.Create<SphereCollider>(); c.Static = true; c.Center = at; c.Radius = modelCache[id].Bounds.Size.Length * .27f * scale; solidRocks++; }
}
sys.Flush();
return new { total = sys.Storage.TotalCount, trees = counts.Where( c => IsTree( c.Key ) ).Sum( c => c.Value ), counts, blocked, builtParts, builtCells = built.Count, missed, solidRocks, seconds = clock.Elapsed.TotalSeconds };
