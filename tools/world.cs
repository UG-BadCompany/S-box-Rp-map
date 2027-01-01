// Ironvale County: terrain, erosion, road carving and tunnel holes.
// Run in scenes/ironvale_county.scene. Authoring units are metres; engine units are inches.
// Layout constants mirror docs/WORLD_LAYOUT.md. Also writes .build/roads.json for the road builder.
const float U = 39.37008f, S = 2560f, H = 340f, SEA = 8f;
const int N = 2048;
const float CELL = S / N;
var scene = Editor.SceneEditorSession.Active.Scene;
if ( scene.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "Open scenes/ironvale_county.scene first" );
var timer = System.Diagnostics.Stopwatch.StartNew();
var log = new List<string>();
void Mark( string t ) => log.Add( $"{t} {timer.Elapsed.TotalSeconds:0.0}s" );

float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
float Noise( float x, float y )
{
	int ix = (int)MathF.Floor( x ), iy = (int)MathF.Floor( y ); float fx = x - ix, fy = y - iy;
	fx = fx * fx * fx * (fx * (fx * 6 - 15) + 10); fy = fy * fy * fy * (fy * (fy * 6 - 15) + 10);
	float a = Hash( ix, iy ), b = Hash( ix + 1, iy ), c = Hash( ix, iy + 1 ), d = Hash( ix + 1, iy + 1 );
	return (a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy) * 2 - 1;
}
float Fbm( float x, float y, int o ) { float s = 0, a = .5f; for ( int i = 0; i < o; i++ ) { s += Noise( x, y ) * a; (x, y) = (x * 1.6f + y * 1.2f + 17.3f, y * 1.6f - x * 1.2f + 9.1f); a *= .5f; } return s; }
float Ridged( float x, float y, int o ) { float s = 0, a = .5f, w = 1; for ( int i = 0; i < o; i++ ) { float n = 1 - MathF.Abs( Noise( x, y ) ); n *= n * w; w = Math.Clamp( n * 1.8f, 0, 1 ); s += n * a; (x, y) = (x * 1.6f + y * 1.2f + 5.7f, y * 1.6f - x * 1.2f + 3.3f); a *= .5f; } return s; }

// name, centre, radii, floor elevation, floor relief
var basins = new (string n, float x, float y, float rx, float ry, float z, float relief)[] {
	("Downtown", -330, -180, 330, 280, 42, 1.0f), ("Industrial", 440, -150, 300, 240, 36, .6f),
	("Waterfront", 120, -850, 470, 160, 12, .8f), ("Suburbs", -760, 560, 300, 260, 74, 5f),
	("Rural", 80, 800, 380, 250, 96, 9f), ("Highlands", 850, 700, 230, 190, 140, 12f),
	("Quarry", 960, -330, 210, 210, 66, 2f), ("Badlands", -880, -700, 300, 250, 58, 6f) };
// Ridges that keep neighbouring regions out of sight of each other: points, crest, half-width.
var ridges = new (Vector2[] p, float h, float w)[] {
	(new Vector2[]{ new(80,330), new(66,0), new(52,-250), new(90,-470) }, 128, 78),
	(new Vector2[]{ new(-1080,190), new(-620,235), new(-240,300), new(80,330) }, 182, 105),
	(new Vector2[]{ new(-350,330), new(-310,700), new(-350,1220) }, 158, 82),
	(new Vector2[]{ new(-1200,40), new(-790,-20), new(-725,-430), new(-430,-640), new(-430,-760) }, 172, 92),
	(new Vector2[]{ new(780,330), new(730,40), new(715,-330), new(790,-640) }, 142, 72),
	(new Vector2[]{ new(90,-470), new(430,-520), new(790,-640), new(1240,-700) }, 104, 66),
	(new Vector2[]{ new(80,330), new(430,400), new(780,330), new(1240,250) }, 178, 100),
	(new Vector2[]{ new(-430,-640), new(-100,-590), new(90,-470) }, 100, 70),
	(new Vector2[]{ new(540,560), new(520,900), new(600,1240) }, 176, 85) };

float SegDist( Vector2 p, Vector2 a, Vector2 b, out float t ) { var d = b - a; t = Math.Clamp( Vector2.Dot( p - a, d ) / d.LengthSquared, 0, 1 ); return (p - a - d * t).Length; }

float[] h = new float[N * N];
await System.Threading.Tasks.Task.Run( () => System.Threading.Tasks.Parallel.For( 0, N, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 10 }, j =>
{
	for ( int i = 0; i < N; i++ )
	{
		float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2;
		float wx = x + Fbm( x / 210, y / 210, 4 ) * 70, wy = y + Fbm( x / 210 + 40, y / 210 - 11, 4 ) * 70;
		float rug = Ridged( wx / 430, wy / 430, 6 ), fine = Fbm( x / 60, y / 60, 5 );
		float v = 74 + rug * 78 + fine * 9;
		float inside = 0;
		foreach ( var b in basins )
		{
			float d = MathF.Sqrt( (wx - b.x) * (wx - b.x) / (b.rx * b.rx) + (wy - b.y) * (wy - b.y) / (b.ry * b.ry) );
			float w = 1 - Smooth( .82f, 1.42f, d );
			float floor = b.z + Fbm( x / 150, y / 150, 3 ) * b.relief * 2;
			v += (floor - v) * w; inside = MathF.Max( inside, w );
		}
		foreach ( var r in ridges )
		{
			float best = 1e9f; for ( int k = 0; k + 1 < r.p.Length; k++ ) best = MathF.Min( best, SegDist( new Vector2( wx, wy ), r.p[k], r.p[k + 1], out _ ) );
			float q = Math.Clamp( best / r.w, 0, 3 );
			float crest = r.h * (.84f + rug * .3f) + fine * 10;
			float w = MathF.Exp( -q * q * 1.15f );
			if ( crest > v ) v += (crest - v) * w;
		}
		// Broken secondary spurs keep valley walls from reading as smooth curtains.
		v += (Ridged( wx / 125, wy / 125, 4 ) - .38f) * 34 * (1 - Smooth( .45f, 1f, inside ));
		// Northern rim climbs out of the playable world; the south falls to open sea.
		float edge = MathF.Max( MathF.Max( x - 1120, -1120 - x ), y - 1110 );
		v += Smooth( 0, 160, edge ) * (55 + rug * 60) * Smooth( -1000, -800, y );
		float coast = -1010 + Fbm( x / 170, 3.1f, 4 ) * 65;
		v += (-14 - v) * Smooth( coast + 26, coast - 95, y );
		// Glacial lake in the highlands.
		float lk = MathF.Sqrt( (wx - 900) * (wx - 900) / (120f * 120) + (wy - 745) * (wy - 745) / (82f * 82) );
		v += (112 - v) * (1 - Smooth( .55f, 1.12f, lk ));
		// Quarry: benched excavation, 11 m lifts with a haul bench between each.
		float qd = MathF.Sqrt( (wx - 985) * (wx - 985) + (wy - 345 * -1) * (wy - 345 * -1) * 1.25f ) + Fbm( x / 45, y / 45, 3 ) * 14;
		if ( qd < 178 ) { float f = (178 - qd) / 23f; int step = (int)f; float pit = 66 - 11 * MathF.Min( 4, step + Smooth( 0, .28f, f - step ) ); v = MathF.Min( v, pit + fine * .7f ); }
		// Badlands: resistant strata step the slopes.
		float bl = 1 - Smooth( 330, 480, MathF.Sqrt( (x + 880) * (x + 880) + (y + 700) * (y + 700) ) );
		if ( bl > 0 && v > 66 ) { float band = 13, t = v / band + fine * .25f, f = MathF.Floor( t ); float st = (f + Smooth( .55f, .95f, t - f ) - fine * .25f) * band; v += (st - v) * bl * .8f; }
		h[j * N + i] = v;
	}
} ) );
Mark( "shape" );

// Droplet hydraulic erosion: gullies and debris fans, so slopes are not raw noise.
await System.Threading.Tasks.Task.Run( () =>
{
	var rng = new Random( 7117 );
	for ( int d = 0; d < 420000; d++ )
	{
		if ( (d & 8191) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float px = 2 + (float)rng.NextDouble() * (N - 5), py = 2 + (float)rng.NextDouble() * (N - 5), dx = 0, dy = 0, sp = 1, water = 1, sed = 0;
		for ( int k = 0; k < 64; k++ )
		{
			int ix = (int)px, iy = (int)py; float u = px - ix, w = py - iy; int o = iy * N + ix;
			float a = h[o], b = h[o + 1], c = h[o + N], e = h[o + N + 1];
			float gx = (b - a) * (1 - w) + (e - c) * w, gy = (c - a) * (1 - u) + (e - b) * u;
			float z = a * (1 - u) * (1 - w) + b * u * (1 - w) + c * (1 - u) * w + e * u * w;
			if ( z < SEA ) break;
			dx = dx * .12f - gx * .88f; dy = dy * .12f - gy * .88f; float l = MathF.Sqrt( dx * dx + dy * dy ); if ( l < 1e-5f ) break; dx /= l; dy /= l;
			px += dx; py += dy; if ( px < 2 || py < 2 || px >= N - 3 || py >= N - 3 ) break;
			int jx = (int)px, jy = (int)py; float s = px - jx, t = py - jy; int q = jy * N + jx;
			float z2 = h[q] * (1 - s) * (1 - t) + h[q + 1] * s * (1 - t) + h[q + N] * (1 - s) * t + h[q + N + 1] * s * t, dz = z2 - z;
			float cap = MathF.Max( -dz, .02f ) * sp * water * 3.2f;
			if ( sed > cap || dz > 0 )
			{
				float dep = dz > 0 ? MathF.Min( dz, sed ) : (sed - cap) * .3f; sed -= dep;
				h[o] += dep * (1 - u) * (1 - w); h[o + 1] += dep * u * (1 - w); h[o + N] += dep * (1 - u) * w; h[o + N + 1] += dep * u * w;
			}
			else
			{
				float er = MathF.Min( (cap - sed) * .09f, -dz ); sed += er; er /= 9;
				for ( int yy = -1; yy <= 1; yy++ ) for ( int xx = -1; xx <= 1; xx++ ) h[o + yy * N + xx] -= er;
			}
			sp = MathF.Sqrt( MathF.Max( 0, sp * sp - dz * 2 ) ); sp = MathF.Min( sp, 6 ); water *= .985f;
		}
	}
} );
Mark( "erosion" );
// Beaches. Town Beach is a crescent bay from the lighthouse headland to the port slipway, where a hump used to hide the sea from Harbour Row.
// Sable Cove is cut into the cliff below Sable Heights. sand[] 0..1 drives the ground material; shore[] is metres inland of the waterline.
var sand = new float[N * N]; var shore = new float[N * N]; var dune = new float[N * N]; Array.Fill( shore, 999f );
var bay = new (float x, float y)[] { (-260f, -1072f), (-215, -1064), (-185, -1046), (-150, -1029), (-100, -1012), (-50, -1002), (0, -998), (45, -995), (80, -989), (105, -986), (130, -988), (165, -993), (205, -996), (245, -999), (280, -1008), (315, -1032) };   // east of x 125: Surfside Beach, on the old port frontage
float Bay( float x ) { int k = 0; while ( k + 2 < bay.Length && x > bay[k + 1].x ) k++; float t = Math.Clamp( (x - bay[k].x) / (bay[k + 1].x - bay[k].x), 0, 1 ); float m0 = k > 0 ? (bay[k + 1].y - bay[k - 1].y) / (bay[k + 1].x - bay[k - 1].x) : 0, m1 = k + 2 < bay.Length ? (bay[k + 2].y - bay[k].y) / (bay[k + 2].x - bay[k].x) : 0, l = bay[k + 1].x - bay[k].x, t2 = t * t, t3 = t2 * t; return (2 * t3 - 3 * t2 + 1) * bay[k].y + (t3 - 2 * t2 + t) * l * m0 + (3 * t2 - 2 * t3) * bay[k + 1].y + (t3 - t2) * l * m1; }
for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ )
{
	float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2; if ( y > -925 || y < -1200 ) continue; int o = j * N + i; float roll = Fbm( x / 34, y / 34, 3 ), big = Fbm( x / 75 + 4, y / 75, 2 );
	if ( x > -245 && x < 312 )
	{
		float cusp = MathF.Sin( x * .23f + Fbm( x / 60, 2.2f, 2 ) * 5 ) * 1.6f * (.4f + MathF.Abs( Fbm( x / 85, 9.1f, 2 ) ) * 1.6f);   // wave-cut scallops
		float line = Bay( x ) + Fbm( x / 48, 5.5f, 3 ) * 9 + cusp, d = y - line, back = MathF.Max( 20, -942 - line ), t = d / back, z;
		if ( d >= 0 )
		{
			z = 8 + 4.4f * (t < .3f ? t * 1.45f : .435f + (t - .3f) * .807f) + MathF.Exp( -MathF.Pow( (d - 19 - big * 9) / 5, 2 ) ) * .28f;                      // wet foreshore, storm berm, dry sand
			z += (Fbm( x / 17, y / 12, 3 ) * .5f + big * .5f) * Smooth( 4, 22, d ) * Smooth( 1.02f, .8f, t );
			float dn = MathF.Max( Smooth( 256, 274, x + roll * 14 ), Smooth( -176, -196, x + roll * 14 ) ) * Smooth( 17, 33, d + roll * 14 ); dune[o] = dn;
			z += dn * (.5f + MathF.Pow( MathF.Max( 0, .5f + Fbm( x / 13 + 7, y / 9, 3 ) * 1.25f ), 1.5f ) * 2.3f);
		}
		else z = 8 + (d > -32 ? d * .062f : -1.98f + (d + 32) * (.062f + MathF.Max( 0, -d - 50 ) * .0022f)) + MathF.Exp( -MathF.Pow( (d + 37 + big * 16) / 8, 2 ) ) * (.8f + roll);   // shelf with a broken sandbar
		z = Math.Clamp( z, -14, 15.5f );
		float top = x > 74 && x < 146 ? -941 - 32 * Smooth( 78, 95, x + roll * 12 ) * Smooth( 143, 124, x + roll * 12 ) + roll * 6 : x > 262 || x < -192 ? -950 + Fbm( x / 21, 1.3f, 3 ) * 22 : -941;   // x 88..130 is the marina yard   // beside the town the sand ends in a ragged edge, not at a wall
		float a = Smooth( -226, -192, x + roll * 26 ) * Smooth( 303, 280, x + roll * 9 ) * Smooth( top, top - 11, y ) * Smooth( -1200, -1150, y );
		h[o] += (z - h[o]) * a; sand[o] = MathF.Max( sand[o], Smooth( .25f, .9f, a + roll * .22f ) * (a > .02f ? 1 : 0) ); shore[o] = d;
	}
	// The coastal hill between the beach and the port becomes a low grassy bluff, and the port gets its own basin (Port Sable, moved 235 m east).
	if ( x > 262 && x < 680 )
	{
		float bluff = 10.5f + 15.5f * MathF.Exp( -MathF.Pow( (x - 324) / 23, 2 ) ) * Smooth( -1085, -1035, y ) + roll * 2.2f, basin = 12.2f - 26.2f * Smooth( -988, -1030, y );
		float cap = bluff + (basin - bluff) * Smooth( 343, 362, x ); if ( x > 540 ) cap += (x - 540) * (.62f + (x - 540) * .0055f) + roll * 5 * Smooth( 540, 570, x );
		h[o] += (MathF.Min( h[o], cap ) - h[o]) * Smooth( -925, -945, y ) * Smooth( 262, 284, x ) * Smooth( 680, 650, x );
	}
}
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

// Roads: control points in metres, z is the finished surface. half = carriageway half-width.
var routes = new (string id, string name, float half, (float x, float y, float z)[] p)[] {
	("r9n", "Route 9 North", 7.4f, new[]{ (-330f,-20f,43f), (-334,20,43.2f), (-345,60,46), (-400,150,54), (-470,250,60), (-530,350,65), (-610,430,70), (-700,490,73.5f), (-760,560,75) }),
	("r9e", "Route 9 East", 7.4f, new[]{ (-120f,-180f,43f), (-50,-186,43), (30,-196,42.5f), (110,-190,41), (190,-172,38.5f), (290,-155,37), (440,-150,36.5f) }),
	("haul", "Kessler Haul Road", 5.4f, new[]{ (440f,-150f,36.5f), (560,-160,40), (640,-205,48.5f), (715,-262,57.5f), (775,-292,63.5f), (815,-300,66.5f) }),
	("freight", "Freight Way", 5.4f, new[]{ (440f,-150f,36.5f), (446,-250,36.5f), (440,-350,37), (405,-450,35), (340,-540,29), (270,-640,20), (215,-730,14), (170,-820,12.6f) }),
	("orchard", "Orchard Road", 4.2f, new[]{ (-760f,560f,75f), (-640,625,78), (-520,660,84), (-410,690,91), (-300,715,96), (-190,755,98), (-60,790,97.5f), (80,800,97.5f) }),
	("pass", "Corrow Pass", 4.0f, new[]{ (80f,800f,97.5f), (220,850,101), (340,905,109), (440,880,118), (520,800,127), (600,720,135), (680,640,142), (760,610,144), (850,625,143) }),
	("dry", "Dry Fork Road", 4.4f, new[]{ (-500f,-240f,43f), (-530,-256,43), (-548,-266.5f,43.5f), (-575,-282,45.5f), (-600,-296,48), (-670,-345,55.5f), (-745,-430,62), (-790,-540,61), (-880,-700,60) }),
	("coast", "Breaker Road", 4.4f, new[]{ (170f,-820f,12.6f), (20,-845,13), (-140,-850,16), (-290,-835,22), (-430,-800,32), (-580,-765,44), (-740,-745,54), (-880,-700,60) }),
	("main", "Foundry Street", 5.6f, new[]{ (-500f,-240f,43f), (-400,-215,43), (-330,-190,43), (-220,-180,43), (-120,-180,43) }),
	("ramp", "Kessler Pit Ramp", 5.0f, Enumerable.Range( 0, 13 ).Select( i => { float k = i / 12f, a = (163.5f + 200 * k) * MathF.PI / 180, q = 177 - 95 * k; return (985 + q * MathF.Cos( a ), -345 + q * MathF.Sin( a ) / 1.118f, 66.5f - 44.2f * (177 * k - 47.5f * k * k) / 129.5f); } ).ToArray()),
	("dock", "Dock Approach", 4.6f, new[]{ (235f,-829f,12.8f), (275,-843,12.5f), (325,-850,12.35f), (372,-846,12.3f), (393,-843,12.3f), (405,-847,12.28f), (410,-858,12.25f) }),
	("farm", "Harlan Farm Drive", 3.2f, new[]{ (80f,800f,97.5f), (82,785,97.3f), (84,766,97.05f) }),
	("mesa", "Mesa Yard Road", 4.0f, new[]{ (-880f,-700f,60f), (-892,-718,59.7f), (-900,-737,59.55f) }),
	("lodge", "Lodge Road", 3.6f, new[]{ (850f,625f,143f), (863,614,143.3f), (880,605,143.5f) }),
	("mill", "Mill Avenue", 5.0f, new[]{ (-530f,10f,43f), (-530,-90,43), (-530,-190,43), (-530,-290,43), (-530,-390,43) }),
	("depot", "Depot Street", 5.0f, new[]{ (-530f,10f,43f), (-430,10,43), (-330,10,43), (-228,10,43), (-130,10,43) }),
	("granite", "Granite Street", 5.0f, new[]{ (-530f,-390f,43f), (-430,-390,43), (-330,-390,43), (-228,-390,43), (-130,-390,43) }),
	("canal", "Canal Street", 5.0f, new[]{ (-530f,-90f,43f), (-430,-90,43), (-330,-90,43), (-228,-90,43), (-130,-90,43) }),
	("market", "Market Street", 5.0f, new[]{ (-530f,-290f,43f), (-430,-290,43), (-330,-290,43), (-228,-290,43), (-130,-290,43) }),
	("capitol", "Capitol Avenue", 5.0f, new[]{ (-430f,10f,43f), (-430,-90,43), (-430,-190,43), (-430,-290,43), (-430,-390,43) }),
	("union", "Union Avenue", 5.0f, new[]{ (-228f,10f,43f), (-228,-90,43), (-228,-190,43), (-228,-290,43), (-228,-390,43) }),
	("exchange", "Exchange Avenue", 5.0f, new[]{ (-130f,10f,43f), (-130,-90,43), (-130,-190,43), (-130,-290,43), (-130,-390,43) }),
	("alder", "Alder Court", 3.6f, new[]{ (-760f,560f,75f), (-757,600,75), (-768,632,75), (-800,655,75), (-860,656,75), (-918,655,75) }),
	("birch", "Birch Road", 3.6f, new[]{ (-760f,560f,75f), (-757,515,75), (-768,480,75), (-800,456,75), (-860,455,75), (-918,455,75) }),
	("works", "Works Road", 4.6f, new[]{ (280f,-235f,36.5f), (345,-235,36.5f), (445,-235,36.5f), (560,-235,36.5f) }),
	("village", "Chapel Road", 3.6f, new[]{ (0f,796.5f,97.5f), (0,830,97.5f), (0,908,97.5f) }),
	("row", "Harbour Row", 3.6f, new[]{ (-60f,-848f,14.4f), (-62,-866,14.1f), (-65,-906,14f) }),
	("fern", "Fernhollow Lane", 3.6f, new[]{ (-760f,560f,75f), (-790,561,75), (-850,560,75), (-918,557,75) }),
	("gate", "Foundry Gate", 4.6f, new[]{ (440f,-150f,36.5f), (440,-120,36.5f), (440,-88,36.55f) }),
	("heights", "Sable Heights Drive", 4.6f, new[]{ (170f,-820f,12.6f), (235,-829,12.8f), (310,-823,15), (420,-815,24), (540,-812,35.5f), (660,-820,47.5f), (760,-835,57.5f), (850,-850,65.5f), (940,-850,68), (1003,-850,68) }),
	("crest", "Crest Lane", 3.8f, new[]{ (940f,-850f,68f), (940,-805,68), (928,-766,68) }),
	// Off-road trails: ids start with t_, heights are worked out from the ground, see below.
	("t_hollow", "Hollow Trail", 2.3f, new[]{ (-918f,655f,0f), (-945,700,0), (-930,770,0), (-885,840,0), (-830,890,0), (-795,940,0), (-780,1000,0) }),
	("t_bowl", "Sinkhole Track", 2.2f, new[]{ (-520f,660f,0f), (-545,720,0), (-560,780,0), (-530,830,0), (-513,862,0) }),
	("t_ridge", "Old Ridge Trail", 2.6f, new[]{ (575f,-166f,0f), (430,290,0), (285,700,0), (250,862,0) }),
	("t_shore", "Lakeshore Track", 2.4f, new[]{ (684f,638f,0f), (712,690,0), (735,745,0), (768,815,0), (830,862,0), (910,874,0), (992,850,0), (1052,792,0), (1064,720,0), (1045,650,0), (1018,592,0), (976,579,0) }),
	("t_behind", "North Pass Trail", 2.2f, new[]{ (768f,815f,0f), (795,1002,0) }),
	("t_forest", "Blackpine Road", 2.6f, new[]{ (-330f,-392f,0f), (-130,-575,0), (0,-846,0) }),
	("t_mine", "Copperhead Mine Road", 2.8f, new[]{ (-800f,-727f,0f), (-812,-790,0), (-818,-860,0), (-815,-912,0) }),
	("t_loop", "Rattlesnake Loop", 2.4f, new[]{ (-885f,-700f,0f), (-980,-665,0), (-1080,-700,0), (-1120,-800,0), (-1080,-900,0), (-980,-945,0), (-880,-915,0), (-818,-868,0) }),
	("t_cove", "Smugglers Track", 2.2f, new[]{ (-290f,-836f,0f), (-315,-890,0), (-345,-940,0), (-340,-982,0) }),
	("t_down", "Cove Footpath", 1.05f, new[]{ (-340f,-982f,0f), (-337,-1002,0), (-338,-1014,0), (-329,-1022,0), (-315,-1025.5f,0), (-304,-1026.5f,0), (-297.5f,-1031.5f,0), (-304,-1037.5f,0), (-324,-1040,0), (-342,-1040.5f,0), (-349.5f,-1045.5f,0), (-342,-1050.5f,0), (-326,-1053,0), (-313,-1054.5f,0), (-307.5f,-1058.5f,0), (-315,-1062,0), (-338,-1061.5f,0), (-356,-1058,0), (-368,-1053.4f,0) }),   // hairpins down the slope to the sea cave; there were stairs before
	("t_north", "Kessler Bench Trail", 2.6f, new[]{ (800f,-297f,0f), (790,-240,0), (830,-190,0), (920,-165,0), (1019,-165,0) }),
	("t_far", "Eagle Trail", 2.2f, new[]{ (1018f,592f,0f), (1045,385,0) }),
	("civic", "Civic Avenue", 5.6f, new[]{ (-330f,-20f,43f), (-330,-100,43), (-330,-190,43), (-330,-300,43), (-330,-390,43) }),
	("strand", "Strand Street", 3.6f, new[]{ (-187f,-847f,18.3f), (-190,-863,15.6f), (-180,-879,14.2f), (-150,-880.5f,14), (-62,-880,14), (25,-880.5f,14), (50,-876,13.8f), (57,-862,13.2f), (56,-840,12.8f) }),
	("t_light", "Lighthouse Track", 2.2f, new[]{ (-188f,-868f,0f), (-222,-925,0), (-262,-956,0), (-298,-966,0), (-313,-990,0), (-287,-1012,0), (-248,-1030,0) }),
	("cove", "Sable Bay Road", 3.4f, new[]{ (800.4f,-849f,60.6f), (801,-859,60.05f), (802,-880,58.4f), (799,-930,53.4f), (806,-975,48.8f), (836,-1010,44), (890,-1035,38), (950,-1050,31.8f), (996,-1062,27), (1012,-1078,24.6f), (1000,-1093,22.4f), (960,-1102,18.6f), (915,-1112,14.6f), (880,-1120,13.4f) }),
	("palm", "Palm Avenue", 4.6f, new[]{ (170f,-820f,12.6f), (172,-838,12.45f), (175,-858,12.3f), (175,-888,12.3f), (175,-924,12.3f) }), ("surf", "Surfside Drive", 3.6f, new[]{ (175f,-888f,12.3f), (215,-888,12.3f), (250,-888,12.3f), (286,-888,12.3f) }) };
// Trails given by two or more far points find their own way: A* over a 10 m grid, where steep steps cost far more than distance.
List<(float x, float y, float z)> Wander( (float x, float y, float z)[] stops )
{
	const int G = 256; const float C = 10; var gh = new float[G * G]; for ( int j = 0; j < G; j++ ) for ( int i = 0; i < G; i++ ) gh[j * G + i] = h[Math.Min( N - 1, j * 8 + 4 ) * N + Math.Min( N - 1, i * 8 + 4 )];
	bool Closed( int i, int j ) { float x = i * C - 1275, y = j * C - 1275, z = gh[j * G + i]; return z < 9.5f || x > 735 && x < 1068 && y > 628 && y < 868 && z < 127.5f || x > -170 && x < 262 && y > 625 && y < 858 || x > 290 && x < 490 && y > -100 && y < 15 || x > -560 && x < -100 && y > -405 && y < 40 || (x - 985) * (x - 985) + (y + 345) * (y + 345) < 185 * 185; }
	var steps = new (int a, int b)[] { (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1), (2, 1), (2, -1), (-2, 1), (-2, -1), (1, 2), (1, -2), (-1, 2), (-1, -2) }; var path = new List<(float x, float y, float z)> { stops[0] };
	for ( int leg = 0; leg + 1 < stops.Length; leg++ )
	{
		int Cell( float v ) => Math.Clamp( (int)((v + 1280) / C), 0, G - 1 ); int start = Cell( stops[leg].y ) * G + Cell( stops[leg].x ), goal = Cell( stops[leg + 1].y ) * G + Cell( stops[leg + 1].x );
		var cost = new float[G * G]; Array.Fill( cost, 1e9f ); var from = new int[G * G]; var open = new PriorityQueue<int, float>(); cost[start] = 0; open.Enqueue( start, 0 );
		while ( open.TryDequeue( out int at, out _ ) )
		{
			if ( at == goal ) break; int i = at % G, j = at / G;
			foreach ( var (a, b) in steps )
			{
				int x = i + a, y = j + b; if ( x < 3 || y < 3 || x >= G - 3 || y >= G - 3 ) continue; int to = y * G + x; float len = MathF.Sqrt( a * a + b * b ) * C;
				float grade = MathF.Abs( gh[to] - gh[at] ) / len, wall = Closed( x, y ) && (new Vector2( x - goal % G, y - goal / G ).Length > 5 && new Vector2( x - start % G, y - start / G ).Length > 7) ? 40 : 0;
				float c = cost[at] + len * (1 + MathF.Pow( grade / .12f, 3 ) + wall); if ( c >= cost[to] ) continue; cost[to] = c; from[to] = at; open.Enqueue( to, c + new Vector2( x - goal % G, y - goal / G ).Length * C );
			}
		}
		var cells = new List<int>(); for ( int at = goal; at != start; at = from[at] ) cells.Add( at ); cells.Reverse();
		var q = cells.Select( c => new Vector2( c % G * C - 1275, c / G * C - 1275 ) ).ToList(); for ( int pass = 0; pass < 2; pass++ ) { var s = q.ToList(); for ( int k = 1; k + 1 < q.Count; k++ ) q[k] = (s[k - 1] + s[k] * 2 + s[k + 1]) / 4; }
		for ( int k = 1; k + 1 < q.Count; k += 2 ) path.Add( (q[k].x, q[k].y, 0) ); path.Add( stops[leg + 1] );
	}
	return path;
}
foreach ( var id in new[] { "t_ridge", "t_behind", "t_forest", "t_far" } ) { int k = Array.FindIndex( routes, r => r.id == id ); routes[k] = (routes[k].id, routes[k].name, routes[k].half, Wander( routes[k].p ).ToArray()); }
var samples = new Dictionary<string, List<(Vector3 p, Vector2 t, bool tunnel)>>();
float Sample( float x, float y ) { float fx = Math.Clamp( (x + S / 2) / CELL - .5f, 0, N - 2 ), fy = Math.Clamp( (y + S / 2) / CELL - .5f, 0, N - 2 ); int i = (int)fx, j = (int)fy; float u = fx - i, w = fy - j; int o = j * N + i; return h[o] * (1 - u) * (1 - w) + h[o + 1] * u * (1 - w) + h[o + N] * (1 - u) * w + h[o + N + 1] * u * w; }
foreach ( var r in routes )
{
	var raw = new List<Vector3>(); var c = r.p.Select( q => new Vector3( q.x, q.y, q.z ) ).ToList();
	c.Insert( 0, c[0] * 2 - c[1] ); c.Add( c[^1] * 2 - c[^2] );
	for ( int k = 1; k + 2 < c.Count; k++ ) for ( int q = 0; q < 60; q++ )
	{
		float t = q / 60f; Vector3 a = c[k - 1], b = c[k], d = c[k + 1], e = c[k + 2];
		raw.Add( (b * 2 + (d - a) * t + (a * 2 - b * 5 + d * 4 - e) * t * t + (b * 3 - a - d * 3 + e) * t * t * t) * .5f );
	}
	raw.Add( c[^2] );
	var even = new List<Vector3> { raw[0] }; float carry = 0;
	for ( int k = 1; k < raw.Count; k++ )
	{
		var a = raw[k - 1]; var seg = raw[k] - a; float len = seg.WithZ( 0 ).Length, at = 2 - carry;
		while ( at <= len ) { even.Add( a + seg * (at / len) ); at += 2; }
		carry = len - (at - 2);
	}
	var list = new List<(Vector3, Vector2, bool)>();
	for ( int k = 0; k < even.Count; k++ )
	{
		var d = even[Math.Min( k + 1, even.Count - 1 )] - even[Math.Max( k - 1, 0 )];
		list.Add( (even[k], new Vector2( d.x, d.y ).Normal, !r.id.StartsWith( "t_" ) && r.id != "heights" && r.id != "cove" && Sample( even[k].x, even[k].y ) - even[k].z > 15) );
	}
	// Keep only bores longer than 40 m and close short daylight gaps.
	for ( int pass = 0; pass < 2; pass++ ) for ( int k = 0; k < list.Count; )
	{
		int e = k; while ( e < list.Count && list[e].Item3 == list[k].Item3 ) e++;
		bool tun = list[k].Item3; int min = tun ? 20 : 16;
		if ( e - k < min && k > 0 && e < list.Count && tun == (pass == 1) ) for ( int q = k; q < e; q++ ) list[q] = (list[q].Item1, list[q].Item2, !tun);
		k = e;
	}
	samples[r.id] = list;
}
// Road ends arrive at the level of the road they join. Only the last metres change, so nothing further along the road moves; roads.cs fits the surfaces to each other.
void Settle( string id, bool atStart, string onto, float over )
{
	var l = samples[id]; int n = l.Count; var end = l[atStart ? 0 : n - 1].p; float best = 1e9f, z = end.z; var o = samples[onto];
	for ( int k = 0; k + 1 < o.Count; k++ ) { float d = SegDist( new Vector2( end.x, end.y ), new Vector2( o[k].p.x, o[k].p.y ), new Vector2( o[k + 1].p.x, o[k + 1].p.y ), out float t ); if ( d < best ) { best = d; z = o[k].p.z + (o[k + 1].p.z - o[k].p.z) * t; } }
	for ( int k = 0; k < n && k * 2 < over; k++ ) { int q = atStart ? k : n - 1 - k; l[q] = (l[q].p.WithZ( l[q].p.z + (z - end.z) * (1 - Smooth( 0, over, k * 2 )) ), l[q].t, l[q].tunnel); }
}
Settle( "row", true, "coast", 10 ); Settle( "strand", true, "coast", 14 ); Settle( "strand", false, "coast", 12 ); Settle( "village", true, "orchard", 10 );
{	// The Pit Ramp leaves the haul road level and eases into its grade over the first 14 m; three points more at its head close the corner.
	var l = samples["ramp"]; const int M = 40; float z0 = samples["haul"][^1].p.z + .02f, drop = z0 - l[M].p.z, sum = 0, at = 0; for ( int k = 0; k < M; k++ ) sum += Smooth( 3, 14, k * 2 + 1 );
	for ( int k = 0; k < M; k++ ) { l[k] = (l[k].p.WithZ( z0 - drop * at / sum ), l[k].t, l[k].tunnel); at += Smooth( 3, 14, k * 2 + 1 ); }
	var (p, t, _) = l[0]; for ( int k = 1; k <= 3; k++ ) l.Insert( 0, (p - new Vector3( t.x, t.y, 0 ) * (k * 1.8f), t, false) );
}
Mark( "routes" );

var natural0 = (float[])h.Clone();
// Level development pads (centre, half extents, finished level) with soft batters.
// Newer sites come first, so that they can never move the ground under older ones. NaN level: the average of the ground there.
var pads = new[]{ (866f,-1122f,20f,11f,13.4f), (109f,-912f,17f,57f,12.2f), (210f,-890f,82f,41f,12.2f), (-248f,-1036f,12f,11f,float.NaN), (-70f,-903f,146f,38f,14f), (940f,-840f,95f,85f,68f), (-800f,935f,42f,34f,float.NaN), (-513f,862f,34f,28f,float.NaN), (430f,290f,42f,34f,float.NaN), (795f,1008f,40f,26f,float.NaN), (960f,-165f,70f,32f,float.NaN), (1045f,380f,30f,25f,float.NaN), (-130f,-575f,38f,28f,float.NaN), (-330f,-190f,215f,215f,43f), (-850f,655f,75f,38f,75f), (-850f,455f,75f,38f,75f), (345f,-235f,75f,60f,36.5f), (515f,-255f,55f,60f,36.5f), (-10f,880f,70f,40f,97.5f), (-70f,-905f,75f,36f,14f), (392f,-44f,84f,46f,36.5f), (-277f,-135f,42f,36f,43f), (-850f,560f,75f,40f,75f), (445f,-915f,80f,70f,12.2f), (985f,-345f,50f,45f,22.2f), (70f,730f,70f,42f,97f), (-900f,-770f,65f,45f,59.5f), (915f,600f,45f,24f,143.5f), (-195f,-135f,14f,14f,43f), (262f,-105f,38f,26f,36.5f) };
foreach ( var (cx, cy, hx, hy, level) in pads )
{
	float pz = level; if ( float.IsNaN( pz ) ) { float sum = 0; int c = 0; for ( float y = -hy; y <= hy; y += 4 ) for ( float x = -hx; x <= hx; x += 4 ) { sum += Sample( cx + x, cy + y ); c++; } pz = MathF.Round( sum / c, 1 ); log.Add( $"site {cx},{cy} level {pz}" ); }
	for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ )
	{
		float dx = MathF.Abs( (i + .5f) * CELL - S / 2 - cx ) - hx, dy = MathF.Abs( (j + .5f) * CELL - S / 2 - cy ) - hy;
		float d = MathF.Sqrt( MathF.Max( 0, dx ) * MathF.Max( 0, dx ) + MathF.Max( 0, dy ) * MathF.Max( 0, dy ) );
		if ( d < 34 ) h[j * N + i] += (pz - h[j * N + i]) * (1 - Smooth( 2, 34, d ));
	}
}
// Trails follow the smoothed ground, limited to a grade a truck can climb, and join other roads at their level.
const float TRAIL_GRADE = .17f; var trailReport = new List<string>();
foreach ( var r in routes.Where( r => r.id.StartsWith( "t_" ) ) )
{
	var l = samples[r.id]; int n = l.Count; var z = l.Select( s => Sample( s.p.x, s.p.y ) ).ToArray(); var ground = (float[])z.Clone();
	for ( int pass = 0; pass < 2; pass++ ) { var q = (float[])z.Clone(); for ( int k = 0; k < n; k++ ) { float sum = 0; int c = 0; for ( int m = Math.Max( 0, k - 8 ); m <= Math.Min( n - 1, k + 8 ); m++ ) { sum += q[m]; c++; } z[k] = sum / c; } }
	float floor = r.id is "t_shore" ? 127.4f : r.id == "t_cove" ? 9.6f : r.id == "t_down" ? 8.95f : -99; float step = TRAIL_GRADE * 2;
	var lo = (float[])z.Clone(); var hi = (float[])z.Clone();
	for ( int k = 1; k < n; k++ ) { lo[k] = MathF.Min( lo[k], lo[k - 1] + step ); hi[k] = MathF.Max( hi[k], hi[k - 1] - step ); } for ( int k = n - 2; k >= 0; k-- ) { lo[k] = MathF.Min( lo[k], lo[k + 1] + step ); hi[k] = MathF.Max( hi[k], hi[k + 1] - step ); }
	for ( int k = 0; k < n; k++ ) z[k] = MathF.Max( floor, (lo[k] + hi[k]) / 2 );
	foreach ( int end in new[] { 0, n - 1 } )
	{
		float best = 14, pin = float.NaN; string onto = null; float reach = 0; foreach ( var o in routes ) { if ( o.id == r.id || o.id.StartsWith( "t_" ) && Array.IndexOf( routes, o ) > Array.IndexOf( routes, r ) ) continue; foreach ( var s in samples[o.id] ) { float d = (s.p - l[end].p).WithZ( 0 ).Length; if ( d < best && !s.tunnel ) { best = d; pin = s.p.z; onto = o.id; reach = o.half + 3; } } }
		int flat = 0;   // on a paved road the trail stays level with it as far as the shoulder and only then takes up its own grade
			if ( onto is not (null or "granite" or "civic" or "alder" or "strand") && !onto.StartsWith( "t_" ) ) for ( ; flat < 14; flat++ ) { var q = l[end == 0 ? flat : n - 1 - flat].p; float near = 1e9f, zn = 0; foreach ( var s in samples[onto] ) { float d = (s.p - q).WithZ( 0 ).Length; if ( d < near ) { near = d; zn = s.p.z; } } if ( near > reach ) break; pin = zn - .1f; }
			if ( !float.IsNaN( pin ) ) for ( int k = 0; k < n; k++ ) { float d = MathF.Max( 0, MathF.Abs( k - end ) - flat ) * step; z[k] = Math.Clamp( z[k], pin - d, pin + d ); }
	}
	for ( int k = 0; k < n; k++ ) l[k] = (l[k].p.WithZ( z[k] ), l[k].t, false);
	trailReport.Add( $"{r.id}: {n * 2} m, deepest cut {Enumerable.Range( 0, n ).Max( k => ground[k] - z[k] ):0.0} m, highest fill {Enumerable.Range( 0, n ).Max( k => z[k] - ground[k] ):0.0} m, steepest {Enumerable.Range( 1, n - 1 ).Max( k => MathF.Abs( z[k] - z[k - 1] ) ) * 50:0.0} %" );
}
// Carve cuttings and embankments. Where several roads meet, the nearest wins, blended by distance.
var roadDist = new float[N * N]; Array.Fill( roadDist, 1e9f );
var roadZ = new float[N * N]; var trail = new bool[N * N]; var hole = new bool[N * N]; var pavedDist = new float[N * N]; Array.Fill( pavedDist, 1e9f ); var pavedZ = new float[N * N];
foreach ( var r in routes ) foreach ( var (p, t, tun) in samples[r.id] )
{
	if ( tun ) continue;
	int R = (int)(46 / CELL), ci = (int)((p.x + S / 2) / CELL), cj = (int)((p.y + S / 2) / CELL);
	for ( int j = Math.Max( 0, cj - R ); j <= Math.Min( N - 1, cj + R ); j++ ) for ( int i = Math.Max( 0, ci - R ); i <= Math.Min( N - 1, ci + R ); i++ )
	{
		float x = (i + .5f) * CELL - S / 2 - p.x, y = (j + .5f) * CELL - S / 2 - p.y;
		float d = MathF.Sqrt( x * x + y * y ) - r.half; int o = j * N + i;
		bool dirt = r.id.StartsWith( "t_" ); if ( d < roadDist[o] ) { roadDist[o] = d; roadZ[o] = p.z; trail[o] = dirt; }
		if ( !dirt && r.id is not ("granite" or "civic" or "alder") && d < pavedDist[o] ) { pavedDist[o] = d; pavedZ[o] = p.z; }
	}
}
for ( int o = 0; o < h.Length; o++ )
{
	float d = roadDist[o]; if ( d > 45 ) continue;
	// Where a trail meets a road, the road keeps its bed and shoulder, and the trail takes over within the next metres.
	float join = 1; if ( trail[o] && pavedDist[o] < 9 ) { join = Smooth( 2.6f, 9, pavedDist[o] ); if ( pavedDist[o] < 2.6f ) { trail[o] = false; roadDist[o] = d = pavedDist[o]; roadZ[o] = pavedZ[o]; } }
	float z = roadZ[o] - (trail[o] ? 0 : .12f), n = Fbm( o % N * .09f, o / N * .09f, 3 ); if ( trail[o] && join < 1 ) z = pavedZ[o] - .12f + (z - pavedZ[o] + .12f) * join;
	float shoulder = trail[o] ? .5f : 2.6f, away = MathF.Max( 0, d - shoulder );
	float cut = z + away * (.95f + n * .5f) + away * away * .012f, fill = z - away * (.52f + n * .12f);
	{ float bx = (o % N + .5f) * CELL - S / 2, by = (o / N + .5f) * CELL - S / 2; if ( bx > 770 && bx < 1050 && by < -872 ) { cut = z + away * (.46f + n * .16f); fill = z - away * (.40f + n * .1f); } }   // Sable Bay Road lies softly in its hillside
	float natural = h[o], v = Math.Clamp( natural, fill, cut );
	h[o] = d <= shoulder ? z + (trail[o] ? (n * .16f - (MathF.Abs( d + 1.3f ) < .55f ? .07f : 0)) * join : 0) : v + (natural - v) * Smooth( 34, 45, d );
}
// Portals: open the terrain where a bore meets daylight.
var portals = new List<object>();
foreach ( var r in routes )
{
	var l = samples[r.id];
	for ( int k = 1; k < l.Count; k++ ) if ( l[k].tunnel != l[k - 1].tunnel )
	{
		bool enter = l[k].tunnel; var at = enter ? l[k] : l[k - 1]; var dir = enter ? at.t : at.t * -1;
		var side = new Vector2( -dir.y, dir.x );
		int pi = (int)((at.p.x + S / 2) / CELL), pj = (int)((at.p.y + S / 2) / CELL), PR = 40;
		for ( int j = Math.Max( 0, pj - PR ); j < Math.Min( N, pj + PR ); j++ ) for ( int i = Math.Max( 0, pi - PR ); i < Math.Min( N, pi + PR ); i++ )
		{
			var rel = new Vector2( (i + .5f) * CELL - S / 2 - at.p.x, (j + .5f) * CELL - S / 2 - at.p.y ); float a = Vector2.Dot( rel, dir ), b = MathF.Abs( Vector2.Dot( rel, side ) );
			if ( a > .6f && a < 46 && b < 34 ) { int o = j * N + i; h[o] = MathF.Max( h[o], MathF.Min( natural0[o], at.p.z + 9.4f + a * 1.25f ) ); }
		}
		for ( float a = -1.3f; a <= 1.9f; a += .3f ) for ( float b = -(r.half + .8f); b <= r.half + .8f; b += .3f )
		{
			var q = new Vector2( at.p.x, at.p.y ) + dir * a + side * b; int i = (int)((q.x + S / 2) / CELL), j = (int)((q.y + S / 2) / CELL);
			hole[j * N + i] = true;
		}
		portals.Add( new { route = r.id, x = at.p.x, y = at.p.y, z = at.p.z, dx = dir.x, dy = dir.y } );
	}
}
// Town Beach starts about 1.5 m below the promenade, at the foot of the sea wall (y -941).
for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ ) { float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2; if ( x < -198 || x > 74 || y > -941.6f || y < -975 ) continue; int o = j * N + i; float cap = 12.45f - (-942 - y) * .035f, w = Smooth( -198, -190, x ) * Smooth( 74, 66, x ); h[o] += (MathF.Min( h[o], cap ) - h[o]) * w; if ( y < -943 ) sand[o] = MathF.Max( sand[o], w ); }
// Yards laid on the ground: here it stood a hand's breadth through the surface (check of 30 Dec).
void Press( float x0, float x1, float y0, float y1, float top ) { for ( int j = 0; j < N; j++ ) { float y = (j + .5f) * CELL - S / 2; if ( y < y0 || y > y1 ) continue; for ( int i = 0; i < N; i++ ) { float x = (i + .5f) * CELL - S / 2; if ( x >= x0 && x <= x1 ) h[j * N + i] = MathF.Min( h[j * N + i], top ); } } }
Press( -964, -836, -815.5f, -725.5f, 59.44f );
// ---- Mountains. Runs after all carving, so routes, sites and beds stay as they are; it only reworks slopes where nothing is built.
// Fluting out, a few big gullies between buttresses, blocks along joints, tilted strata with ledges, aprons of talus.
const bool MOUNTAIN_TEST = false;     // true: only the mountain above Port Sable's tunnel is reworked
var talus = new float[N * N]; var rockiness = new float[N * N]; var beforeMountains = (float[])h.Clone();
{
	int KN = 1024; const float KC = 2.5f; var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 10, CancellationToken = cancellationToken };
	void Rows( Action<int> f ) => System.Threading.Tasks.Parallel.For( 0, N, opt, f );
	float PX( int i ) => (i + .5f) * CELL - S / 2;
	// Distance to anything finished: 0..12 m means "leave exactly as it is". Built outlines come from mountain_keep.cs (first byte map: built here; second map: roof of what lies below ground).
	var keepFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/mountain_keep.bin" ); var raw = System.IO.File.ReadAllBytes( keepFile ); if ( raw.Length != KN * KN * 3 ) throw new Exception( "mountain_keep.bin: run mountain_keep.cs" );
	var kd = new float[KN * KN]; for ( int k = 0; k < kd.Length; k++ ) kd[k] = raw[k] != 0 ? 0 : 99;
	for ( int pass = 0; pass < 2; pass++ ) for ( int q = 0; q < KN * KN; q++ )
	{
		int k = pass == 0 ? q : KN * KN - 1 - q, i = k % KN, j = k / KN, s1 = pass == 0 ? -1 : 1; void Near( int a, int b, float w ) { if ( a >= 0 && b >= 0 && a < KN && b < KN ) kd[k] = MathF.Min( kd[k], kd[b * KN + a] + w ); }
		Near( i + s1, j, KC ); Near( i, j + s1, KC ); Near( i + s1, j + s1, KC * 1.4142f ); Near( i - s1, j + s1, KC * 1.4142f );
	}
	var quiet = new (float, float, float, float)[] { (-185, -660, 60, 60), (-360, -980, 40, 70), (-790, -950, 80, 50), (890, 745, 200, 140) };   // Blackpine cave, cove, mine and lake: the whole areas that site_check.py watches
	var dist = new float[N * N]; var cover = new float[N * N];
	Rows( j => { for ( int i = 0; i < N; i++ )
	{
		int o = j * N + i; float x = PX( i ), y = PX( j ), fx = Math.Clamp( (x + 1280) / KC - .5f, 0, KN - 1.01f ), fy = Math.Clamp( (y + 1280) / KC - .5f, 0, KN - 1.01f ); int a = (int)fx, b = (int)fy; float u = fx - a, w = fy - b;
		float built = kd[b * KN + a] * (1 - u) * (1 - w) + kd[b * KN + a + 1] * u * (1 - w) + kd[(b + 1) * KN + a] * (1 - u) * w + kd[(b + 1) * KN + a + 1] * u * w;
		float d = MathF.Min( roadDist[o], built + 5 ); foreach ( var p in pads ) { float dx = MathF.Max( 0, MathF.Abs( x - p.Item1 ) - p.Item3 ), dy = MathF.Max( 0, MathF.Abs( y - p.Item2 ) - p.Item4 ); d = MathF.Min( d, MathF.Sqrt( dx * dx + dy * dy ) - 22 ); }
		foreach ( var (qx, qy, qhx, qhy) in quiet ) { float dx = MathF.Max( 0, MathF.Abs( x - qx ) - qhx ), dy = MathF.Max( 0, MathF.Abs( y - qy ) - qhy ); d = MathF.Min( d, MathF.Sqrt( dx * dx + dy * dy ) + 9 ); }
		dist[o] = d; cover[o] = -99; for ( int bb = Math.Max( 0, b - 2 ); bb <= Math.Min( KN - 1, b + 3 ); bb++ ) for ( int aa = Math.Max( 0, a - 2 ); aa <= Math.Min( KN - 1, a + 3 ); aa++ ) { int k = KN * KN + (bb * KN + aa) * 2, v = raw[k] | raw[k + 1] << 8; if ( v > 0 ) cover[o] = MathF.Max( cover[o], v * .01f - 60 + 3 ); }
	} } );
	foreach ( var holeFile in System.IO.Directory.GetFiles( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools" ), "holes*.json" ).Where( f => !f.EndsWith( "holes_secrets.json" ) ) ) foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( holeFile ) ).RootElement.EnumerateArray() )
	{
		float hx = e.GetProperty( "x" ).GetSingle(), hy = e.GetProperty( "y" ).GetSingle(), hw = e.GetProperty( "hx" ).GetSingle(), hd = e.GetProperty( "hy" ).GetSingle(); int R = (int)((MathF.Max( hw, hd ) + 40) / CELL), ci = (int)((hx + S / 2) / CELL), cj = (int)((hy + S / 2) / CELL);
		for ( int j = Math.Max( 0, cj - R ); j <= Math.Min( N - 1, cj + R ); j++ ) for ( int i = Math.Max( 0, ci - R ); i <= Math.Min( N - 1, ci + R ); i++ ) { float dx = MathF.Max( 0, MathF.Abs( PX( i ) - hx ) - hw ), dy = MathF.Max( 0, MathF.Abs( PX( j ) - hy ) - hd ); dist[j * N + i] = MathF.Min( dist[j * N + i], MathF.Sqrt( dx * dx + dy * dy ) - 2 ); }
	}
	foreach ( var r in routes ) { var l = samples[r.id]; for ( int k = 0; k < l.Count; k++ )
	{
		bool mouth = k > 0 && l[k].tunnel != l[k - 1].tunnel; if ( !l[k].tunnel && !mouth ) continue; var at = l[k].p; int R = (int)((r.half + 48) / CELL), ci = (int)((at.x + S / 2) / CELL), cj = (int)((at.y + S / 2) / CELL);
		var gate = mouth ? (l[k].tunnel ? l[k] : l[k - 1]) : l[k]; var dir = l[k].tunnel ? gate.t : gate.t * -1;
		for ( int j = Math.Max( 0, cj - R ); j <= Math.Min( N - 1, cj + R ); j++ ) for ( int i = Math.Max( 0, ci - R ); i <= Math.Min( N - 1, ci + R ); i++ )
		{
			int o = j * N + i; float x = PX( i ), y = PX( j ); if ( (x - at.x) * (x - at.x) + (y - at.y) * (y - at.y) < (r.half + 10) * (r.half + 10) ) cover[o] = MathF.Max( cover[o], at.z + 12 );
			if ( !mouth ) continue; var rel = new Vector2( x - gate.p.x, y - gate.p.y ); float a = Vector2.Dot( rel, dir ), b = MathF.Abs( rel.x * -dir.y + rel.y * dir.x ), ea = MathF.Max( 0, MathF.Max( -a - 12, a - 10 ) ), eb = MathF.Max( 0, b - r.half - 14 ); dist[o] = MathF.Min( dist[o], 12 + MathF.Sqrt( ea * ea + eb * eb ) * 1.125f );
		}
	} }
	float[] Blur( float[] src, float metres )
	{
		float sg = metres / CELL; int r = Math.Max( 1, (int)MathF.Round( (MathF.Sqrt( 4 * sg * sg + 1 ) - 1) / 2 ) ); var a = (float[])src.Clone(); var b = new float[N * N]; float inv = 1f / (2 * r + 1);
		for ( int pass = 0; pass < 6; pass++ )   // each pass blurs along rows and turns the map, so three of them go each way
		{
			var from = a; var to = b; Rows( j => { double sum = 0; int o = j * N; for ( int k = -r; k <= r; k++ ) sum += from[o + Math.Clamp( k, 0, N - 1 )]; for ( int i = 0; i < N; i++ ) { to[i * N + j] = (float)(sum * inv); sum += from[o + Math.Min( N - 1, i + r + 1 )] - from[o + Math.Max( 0, i - r )]; } } ); (a, b) = (b, a);
		}
		return a;
	}
	Vector2 Grad( float[] a, int i, int j ) => new( (a[j * N + Math.Min( N - 1, i + 1 )] - a[j * N + Math.Max( 0, i - 1 )]) / (2 * CELL), (a[Math.Min( N - 1, j + 1 ) * N + i] - a[Math.Max( 0, j - 1 ) * N + i]) / (2 * CELL) );
	float Cell( float x, float y )   // value of the nearest scattered point: one number for a whole block of rock
	{
		int ix = (int)MathF.Floor( x ), iy = (int)MathF.Floor( y ); float best = 9, v = 0;
		for ( int b = -1; b <= 1; b++ ) for ( int a = -1; a <= 1; a++ ) { float dx = ix + a + Hash( ix + a, iy + b ) - x, dy = iy + b + Hash( ix + a + 911, iy + b - 377 ) - y, d = dx * dx + dy * dy; if ( d < best ) { best = d; v = Hash( ix + a - 5113, iy + b + 71 ); } }
		return v;
	}
	float Region( float x, float y ) => MOUNTAIN_TEST ? Smooth( 40, 70, x ) * Smooth( 330, 300, x ) * Smooth( -860, -845, y ) * Smooth( -590, -620, y ) : 1;
	float Desert( float x, float y ) => 1 - Smooth( 330, 480, MathF.Sqrt( (x + 880) * (x + 880) + (y + 700) * (y + 700) ) );
	await System.Threading.Tasks.Task.Run( () =>
	{
		var big = Blur( h, 8 ); var broad = Blur( h, 22 ); var steep = rockiness; var foot = new float[N * N]; var g1 = new float[N * N];
		Rows( j => { for ( int i = 0; i < N; i++ )
		{
			int o = j * N + i; float x = PX( i ), y = PX( j ), ds = Desert( x, y ), slope = Grad( big, i, j ).Length; foot[o] = slope; float st = steep[o] = Smooth( .40f, .80f, slope ) * Smooth( 9.5f, 14, h[o] ) * Region( x, y ); if ( st <= 0 || dist[o] <= 12 ) { g1[o] = h[o]; continue; }
			float n1 = Fbm( x / 150 + 3, y / 150, 3 ), n2 = Fbm( x / 48 + 70, y / 48, 3 ), n3 = Fbm( x / 14 + 11, y / 14, 3 ), v = h[o] + (big[o] - h[o]) * st * (.94f - .5f * ds);
			float wx = x + Fbm( x / 85, y / 85 + 9, 3 ) * 44, wy = y + Fbm( x / 85 + 31, y / 85, 3 ) * 44, r1 = Smooth( .66f, 1, 1 - MathF.Abs( Noise( wx / 84, wy / 84 ) ) ), r2 = Smooth( .76f, 1, 1 - MathF.Abs( Noise( wx / 37 + 5, wy / 37 ) ) );
			v -= (r1 * MathF.Sqrt( r1 ) * 15 + r2 * 4.5f * Math.Clamp( .5f + n1 * 1.5f, 0, 1 )) * st * (1 - .6f * ds);
			float notch = Cell( (x + n3 * 6) / 17, (y + n2 * 8) / 17 ); g1[o] = v - notch * notch * 7 * Smooth( 1.5f, 7, big[o] - broad[o] ) * (1 - ds);
		} } );
		var g2 = Blur( g1, 7 ); var g3 = new float[N * N];
		Rows( j => { for ( int i = 0; i < N; i++ )
		{
			int o = j * N + i; float st = steep[o]; if ( st <= 0 || dist[o] <= 12 ) { g3[o] = g1[o]; continue; }
			float x = PX( i ), y = PX( j ), ds = Desert( x, y ), n1 = Fbm( x / 150 + 3, y / 150, 3 ), n2 = Fbm( x / 48 + 70, y / 48, 3 ), n3 = Fbm( x / 14 + 11, y / 14, 3 );
			var g = Grad( g2, i, j ); float l = g.Length + .05f, off = ((Cell( (x + n3 * 7) / 25, (y + n2 * 14) / 25 ) - .5f) * 8.5f + (Cell( (x + n3 * 4) / 9.5f + 40, (y + n3 * 3) / 9.5f ) - .5f) * 4.2f + n3 * 1.6f) * st * Smooth( 12, 30, dist[o] );
			float sx = Math.Clamp( i + g.x / l * off / CELL, 0, N - 2 ), sy = Math.Clamp( j + g.y / l * off / CELL, 0, N - 2 ); int a = (int)sx, b = (int)sy; float u = sx - a, w = sy - b; int q0 = b * N + a; float v = g1[q0] * (1 - u) * (1 - w) + g1[q0 + 1] * u * (1 - w) + g1[q0 + N] * (1 - u) * w + g1[q0 + N + 1] * u * w;
			float dip = (x * .10f + y * .055f) * (1 - ds) + n1 * 7;
			void Beds( float thick, float share, int seed )
			{
				float t = (v + dip) / thick + Fbm( x / 260 + seed, y / 260, 2 ) * .9f, f = t - MathF.Floor( t ), edge = .34f + .3f * Hash( (int)MathF.Floor( t ), seed ), q = f < edge ? f / edge * .20f : .20f + (f - edge) / (1 - edge) * .80f;
				v += (q - f) * thick * share * Math.Clamp( .55f + .45f * ds + Fbm( x / 75 + seed, y / 75, 2 ) * 1.5f, 0, 1 ) * st;
			}
			Beds( 19, 1.0f, 0 ); Beds( 7, .75f, 41 ); g3[o] = v;
		} } );
		var g4 = Blur( g3, 10 ); var g5 = Blur( g3, 3 );
		Rows( j => { for ( int i = 0; i < N; i++ )
		{
			int o = j * N + i; float m = Smooth( 12, 30, dist[o] ); if ( m <= 0 ) continue; float x = PX( i ), y = PX( j ), n3 = Fbm( x / 14 + 11, y / 14, 3 ), old = h[o];
			float fill = Region( x, y ) * MathF.Max( 0, g4[o] - g3[o] - .5f ) * Smooth( .2f, .5f, foot[o] ) * Smooth( 1.5f, .7f, Grad( g5, i, j ).Length ) * (.85f + n3 * .5f), v = old + (g3[o] + fill + n3 * .5f * steep[o] - old) * m;
			if ( v < old && v < cover[o] ) v = MathF.Min( old, MathF.Max( v, cover[o] ) ); h[o] = v; talus[o] = fill * m;
		} } );
	} );
	int touched = 0; float most = 0, close = 0; for ( int o = 0; o < h.Length; o++ ) { float d = MathF.Abs( h[o] - beforeMountains[o] ); if ( d > .05f ) touched++; most = MathF.Max( most, d ); if ( dist[o] <= 12 ) close = MathF.Max( close, d ); }
	log.Add( $"mountains: {touched * 100f / h.Length:0.0} % of the ground reworked, at most {most:0.0} m, beside finished things {close:0.000} m" );
}
Mark( "mountains" );
// Openings for underground entrances: [{ "x":, "y":, "hx":, "hy": }] in metres, axis aligned.
// Every tools/holes*.json counts, one file per agent.
foreach ( var holeFile in System.IO.Directory.GetFiles( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools" ), "holes*.json" ) ) foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( holeFile ) ).RootElement.EnumerateArray() )
{
	float G( string k ) => e.GetProperty( k ).GetSingle(); float hx0 = G( "x" ), hy0 = G( "y" ), hw0 = G( "hx" ), hd0 = G( "hy" );
	for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ ) if ( MathF.Abs( (i + .5f) * CELL - S / 2 - hx0 ) <= hw0 && MathF.Abs( (j + .5f) * CELL - S / 2 - hy0 ) <= hd0 ) hole[j * N + i] = true;
}
Mark( "carve" );
// Ground under the gravel, dirt and farm ways that area scripts lay on the terrain (ground_paths.json, written by make_ground_paths.py): colour only.
var wayFade = new float[N * N]; var wayKind = new byte[N * N]; Array.Fill( wayFade, 9f );   // 0 at the edge of the way, 1 where the grass has taken over
{
	var wayFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/ground_paths.json" );
	if ( System.IO.File.Exists( wayFile ) ) foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( wayFile ) ).RootElement.EnumerateArray() )
	{
		byte kind = e.GetProperty( "m" ).GetString() switch { "gravel" => 1, "dirt" => 2, _ => 3 }; float half = e.GetProperty( "half" ).GetSingle(), fade = e.GetProperty( "fade" ).GetSingle(), reach = half + .4f + fade * 1.8f; var p = e.GetProperty( "pts" ).EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).ToArray();
		for ( int k = 0; k + 1 < p.Length; k++ )
		{
			int G( float v ) => Math.Clamp( (int)((v + S / 2) / CELL), 0, N - 1 );
			for ( int j = G( MathF.Min( p[k].y, p[k + 1].y ) - reach ); j <= G( MathF.Max( p[k].y, p[k + 1].y ) + reach ); j++ ) for ( int i = G( MathF.Min( p[k].x, p[k + 1].x ) - reach ); i <= G( MathF.Max( p[k].x, p[k + 1].x ) + reach ); i++ )
			{
				float d = (SegDist( new Vector2( (i + .5f) * CELL - S / 2, (j + .5f) * CELL - S / 2 ), p[k], p[k + 1], out _ ) - half - .4f) / fade; int o = j * N + i; if ( d < wayFade[o] ) { wayFade[o] = d; wayKind[o] = kind; }
			}
		}
	}
}
float Outside( float x, float y, float x0, float x1, float y0, float y1 ) { float a = MathF.Max( MathF.Max( x0 - x, x - x1 ), 0 ), b = MathF.Max( MathF.Max( y0 - y, y - y1 ), 0 ); return a + b > 0 ? MathF.Sqrt( a * a + b * b ) : MathF.Max( MathF.Max( x0 - x, x - x1 ), MathF.Max( y0 - y, y - y1 ) ); }
var tilled = new (float x0, float x1, float y0, float y1)[] { (-7, 59, 645, 685), (70, 148, 645, 685), (157, 226, 646, 684) }; var suburbs = new (float x0, float x1, float y0, float y1)[] { (-906, -776, 520, 600), (-906, -796, 616, 695), (-906, -784, 416, 495) };

var ids = new[] { "terrain_grass_a", "terrain_grass_b", "ironvale_rock", "terrain_dirt_a_rocky", "terrain_gravel_a", "terrain_leaves", "terrain_riverbed", "terrain_dirt_b", "terrain_soil" };
var mats = new List<TerrainMaterial>(); foreach ( var id in ids ) { if ( id.StartsWith( "ironvale_" ) ) { var ours = ResourceLibrary.Get<TerrainMaterial>( $"materials/ironvale_terrain/{id}.tmat" ); if ( ours?.BCRTexture is null ) throw new Exception( id + " is not compiled: run make_rock.py and compile_ground.cs" ); mats.Add( ours ); continue; } await Editor.AssetSystem.InstallAsync( "facepunch." + id ); var m = await Cloud.Load<TerrainMaterial>( "facepunch." + id ); if ( m is null ) throw new Exception( id ); mats.Add( m ); }
{ var m = ResourceLibrary.Get<TerrainMaterial>( "materials/ironvale_terrain/ironvale_sand.tmat" ); if ( m?.BCRTexture is null ) throw new Exception( "sand material is not compiled: run make_sand.py and register it" ); mats.Add( m ); }   // index 9
foreach ( var own in new[] { "ironvale_scree" } ) { var m = ResourceLibrary.Get<TerrainMaterial>( $"materials/ironvale_terrain/{own}.tmat" ); if ( m?.BCRTexture is null ) throw new Exception( own + " is not compiled: run make_rock.py and compile_ground.cs" ); mats.Add( m ); }   // index 10
var hm = new ushort[N * N]; var cm = new uint[N * N]; const float LOW = -24;
await System.Threading.Tasks.Task.Run( () => System.Threading.Tasks.Parallel.For( 0, N, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 10 }, j =>
{
	for ( int i = 0; i < N; i++ )
	{
		int o = j * N + i; float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2, z = h[o];
		hm[o] = (ushort)Math.Clamp( (z - LOW) / H * 65535, 0, 65535 );
		float gx = (h[j * N + Math.Min( N - 1, i + 1 )] - h[j * N + Math.Max( 0, i - 1 )]) / (2 * CELL), gy = (h[Math.Min( N - 1, j + 1 ) * N + i] - h[Math.Max( 0, j - 1 ) * N + i]) / (2 * CELL);
		float slope = MathF.Sqrt( gx * gx + gy * gy ), n = Fbm( x / 24, y / 24, 4 ), n2 = Fbm( x / 95 + 9, y / 95, 3 );
		float bl = MathF.Max( 1 - Smooth( 300, 470, MathF.Sqrt( (x + 880) * (x + 880) + (y + 700) * (y + 700) ) + n * 60 ), Smooth( -1085, -1165, x + n * 60 ) * Smooth( -300, -400, y + n * 70 ) * Smooth( -1130, -1060, y ) ),   /* the west rim is as dry as the country behind it (edge.cs) */ qd = MathF.Sqrt( (x - 985) * (x - 985) + (y + 345) * (y + 345) ) + n * 20;
		int a = 0, b = 8; float f = Math.Clamp( .12f + n * .4f + n2 * .3f, 0, .42f ); // near-uniform grass
		if ( slope > .34f ) { a = 0; b = 5; f = Smooth( .34f, .6f, slope + n * .2f ); }              // wooded slope: leaf litter
		if ( z > 128 && slope > .3f ) { a = 1; b = 10; f = Smooth( 135, 185, z + n * 40 ); }                             // thin alpine soil
		if ( bl > .4f ) { a = 10; b = 9; f = slope > .4f ? 0 : Math.Clamp( .22f + n * .8f + n2 * 1.1f, 0, .62f ); }            // badlands: dry dirt and gravel
		if ( slope > .72f + n * .18f ) { a = bl > .4f ? 10 : 5; b = 2; f = Smooth( .7f, 1.02f, slope + n * .25f ); }      // exposed rock
			if ( rockiness[o] > .02f )   // mountainsides: soil and dry grass on ledges, scree on talus, rock where it is steep; wide, ragged changes
			{
				float fine0 = Fbm( x / 6.5f + 31, y / 6.5f, 3 ), raw0 = slope + n * .42f + fine0 * .30f, rock = Smooth( .50f, 1.02f, raw0 ), loose = Smooth( .25f, 1.6f, talus[o] + n * .9f );
				int soil = loose > .5f ? 10 : bl > .4f ? 10 : z > 150 + n * 40 ? 10 : n2 + n * .4f > .04f ? 1 : n2 + n * .4f > -.2f ? 0 : 5;
				if ( rock > .985f ) { a = 2; b = 10; f = Smooth( 1.25f, 1.0f, raw0 ) * Smooth( -.05f, .4f, fine0 + n * .5f ) * .45f; } else if ( rock > .05f || loose > .5f ) { a = soil; b = 2; f = rock; }   // grit gathers in the hollows of the rock
			}
		if ( qd < 200 ) { a = 4; b = slope > .6f ? 2 : 3; f = slope > .6f ? 1 : Math.Clamp( .4f + n * 1.3f, 0, 1 ); }     // quarry
		if ( z < SEA + 2.2f + n * 1.2f ) { a = 4; b = 6; f = Smooth( SEA + 2, SEA - .5f, z ); }                           // shoreline
			if ( x > -196 && x < 66 && y < -939.5f && y > -951 ) { a = 9; b = 4; f = Math.Clamp( n * .25f, 0, .12f ); }   // sand banks up against the sea wall
			else if ( sand[o] > .04f && sand[o] > .3f + n * .5f && slope < .8f )
			{
				float d = shore[o], pebble = Smooth( 3.2f, 0, MathF.Abs( d - 11 - n2 * 14 ) ) * Smooth( -.05f, .3f, n );
				if ( d < 3.5f + n * 5 ) { a = 9; b = 6; f = Smooth( 5 + n * 5, -14, d ) * .6f; }                             // wet sand and shallows
				else if ( dune[o] > .25f ) { a = 9; b = 0; f = Smooth( -.12f, .3f, n + n2 * .5f ) * Smooth( .2f, .7f, dune[o] ) * .92f; }   // marram-grown dunes
				else { a = 9; b = 4; f = MathF.Max( pebble * (x > 742 ? .08f : .5f), Math.Clamp( n * .25f, 0, .12f ) ); }                          // dry sand with a pebbly strand line
			}
			// Beach town: forest floor turns to grass, sandy grass and then pale sand with patches of dune grass, over about 90 m and in ragged tongues.
			if ( x > -330 && x < 380 && y > -990 && y < -745 && slope < .85f && (sand[o] < .04f || sand[o] < .3f + n * .5f) && !(x > -196 && x < 66 && y < -939.5f) )
			{
				int i0 = Math.Max( 0, i - 4 ), i1 = Math.Min( N - 1, i + 4 ), j0 = Math.Max( 0, j - 4 ), j1 = Math.Min( N - 1, j + 4 ); float wx = (h[j * N + i1] - h[j * N + i0]) / (8 * CELL), wy = (h[j1 * N + i] - h[j0 * N + i]) / (8 * CELL), wide = MathF.Sqrt( wx * wx + wy * wy );   // the slope over 10 m: the exact one jumps from cell to cell and gave blocky patches
					float town = Smooth( -772, -868, y + n * 34 + n2 * 20 ) * Smooth( -318, -238, x + n * 36 ) * Smooth( 366, 300, x + n * 30 ) * Smooth( .62f, .3f, wide + Fbm( x / 6.5f + 31, y / 6.5f, 3 ) * .12f );
				// f is the share of grass in both zones, and they run into each other: a change at one value of town drew hard seams through the campground
				if ( town > .02f )
				{
					float inTown = Math.Clamp( Smooth( -.02f, .34f, n * .8f + n2 * .5f ) * .62f + (1 - town) * 1.5f, 0, .85f - .6f * Smooth( -212, -190, x ) * Smooth( 152, 138, x ) * Smooth( -838, -862, y ) );   // between the town's paving only a thin veil of grass: full patches looked like dark green blots
					float edgeOfTown = 1 - Smooth( .02f, .62f, town + n * .2f ) * .62f; a = 9; b = 0; f = edgeOfTown + (inTown - edgeOfTown) * Smooth( .46f, .84f, town + n * .15f );
				}
			}
			// Sable Bay ground: sand reaches up the hillside in tongues, then sandy grass, then dry meadow with bare earth and leaf litter under the groves.
			if ( x > 742 && x < 1150 && y > -1185 && y < -934 && slope < .62f && (sand[o] < .04f || sand[o] < .3f + n * .5f) )
			{
				float d = y - SableLine( x ), side = Smooth( 742, 800, x + n * 30 ) * Smooth( 1150, 1080, x + n * 30 ), t = Smooth( 158, 66, d + n * 46 + n2 * 30 ) * side;
				if ( t > .02f ) { float low = Math.Clamp( Smooth( -.05f, .3f, n + n2 * .5f ) * .7f + (1 - t) * 1.4f, 0, .88f ), up = 1 - Smooth( .02f, .64f, t + n * .25f ) * .6f; a = 9; b = 0; f = up + (low - up) * Smooth( .5f, .84f, t + n * .12f ); }
				else if ( side > .3f && d < 262 ) { a = 0; b = n2 > .05f ? 7 : 5; f = Smooth( -.02f, .38f, n * .9f + n2 * .4f ) * .5f; }
			}
			// Lays material m over what is there with strength w. The two-material format keeps the stronger of the old pair.
			void Lay( int m, float w ) { if ( w < .03f ) return; if ( a == m ) { f *= 1 - w; return; } if ( b == m ) { f = MathF.Max( f, w ); return; } b = f > .5f ? b : a; a = m; f = 1 - w; }
			float fine = Fbm( x / 6.5f + 31, y / 6.5f, 3 ); float Mottle( float mean ) => Math.Clamp( mean + fine * .9f + n * .3f, 0, .92f );   // patchy cover instead of an even coat, which showed its outline
			if ( x > -960 && x < -725 && y > 370 && y < 740 )   // lawns of the three suburb streets run out into the leaf litter of the forest
			{
				float d = 99; foreach ( var q in suburbs ) d = MathF.Min( d, Outside( x, y, q.x0, q.x1, q.y0, q.y1 ) ); Lay( 0, Smooth( 21, 0, d + n * 15 + fine * 5 ) * Smooth( .8f, .45f, slope ) );
			}
			if ( x > -45 && x < 265 && y > 605 && y < 725 )   // farm fields: soil thins out into dry grass, dry grass into the meadow
			{
				float d = 99; foreach ( var q in tilled ) d = MathF.Min( d, Outside( x, y, q.x0, q.x1, q.y0, q.y1 ) ); Lay( 1, Smooth( 22, 2, d + n * 14 + fine * 6 ) * Mottle( .5f ) ); Lay( 7, Smooth( 4.2f, -.8f, d + fine * 6 + n * 2 ) * Mottle( .8f ) );
			}
			if ( x > -585 && x < -75 && y > -445 && y < 65 )   // dry grass along the outside of the downtown wall
			{
				float d = Outside( x, y, -539.6f, -120.4f, -399.6f, 19.6f ); if ( d > -1.5f ) Lay( 1, Smooth( 13, .5f, d + n * 10 + fine * 6 ) * Mottle( .56f ) );
			}
			if ( wayFade[o] < 1.8f )
			{
				float d = wayFade[o], w = Smooth( 1.35f, .1f, d + fine * .9f + n * .3f ); int kind = wayKind[o];
				if ( kind == 1 ) { if ( d < .1f ) { a = 7; b = 9; f = Math.Clamp( .15f + fine * .5f, 0, .35f ); } else Lay( 7, w * Mottle( .7f ) ); }
				else if ( kind == 2 ) Lay( 7, w * Mottle( .8f ) );
				else Lay( 7, w * Mottle( .62f ) );
			}
			float rd = roadDist[o];
				{	// Shoulders and dirt trails. Their share fades to nothing before they end, so the edge follows the noise and not the terrain cells. On sand they are a thin veil of pale gravel.
					int under = f > .5f ? b : a; float mouth = MathF.Sqrt( (x + 193) * (x + 193) + (y + 878) * (y + 878) );   // campground entrance: sand, no track across it
					if ( trail[o] ) { float e = rd + n * .9f + fine * .9f; if ( e < 1.7f && !(under == 9 && mouth < 17 + n * 6) ) { if ( under == 9 ) { a = 9; b = 7; f = (1 - Smooth( -1.6f, 1.6f, e )) * .55f; } else { b = under; a = MathF.Abs( rd + 1.3f ) < .7f ? 4 : 7; f = Smooth( .1f, 1.6f, e ); } } }   // worn wheel tracks
					else if ( a == 9 && b == 0 && f < .97f ) f *= Smooth( -.5f, 2.6f, rd + n * 1.3f + fine * 1.3f );   // town: the grass thins out towards the asphalt and leaves sand
					else if ( under == 9 ) { float e = rd + n * 1.1f + fine * 1.1f; if ( e < 1.5f ) { a = 9; b = 4; f = (1 - Smooth( -.3f, 1.4f, e )) * .42f; } }
					else { float e = rd + n * 1.5f + fine * 1.2f; if ( e < 2.7f ) { b = under; a = 4; f = Smooth( .5f, 2.6f, e ); } }
				}
		// Cave mouths: the floor of the cave runs out into the ground in a ragged fan.
		foreach ( var (mx, my, mr, mat) in new[] { (-377f, -1053f, 19f, 9), (-359.5f, -920.5f, 6.5f, 7), (-166, -674.5f, 7f, 7), (-203.2f, -704.5f, 7f, 7), (453.6f, 540, 7.5f, 7) } ) { float md = MathF.Sqrt( (x - mx) * (x - mx) + (y - my) * (y - my) ); if ( md < mr * 1.5f && slope < 1.1f ) Lay( mat, Smooth( mr * 1.15f, mr * .45f, md + n * mr * .45f + fine * mr * .25f ) ); }
		cm[o] = new CompactTerrainMaterial { BaseTextureId = (byte)a, OverlayTextureId = (byte)b, BlendFactor = (byte)(f * 255), IsHole = hole[o] }.Packed;
	}
} ) );
Mark( "splat" );

using ( scene.Push() )
{
	foreach ( var g in scene.Children.Where( g => g.Name is "Ironvale Terrain" ).ToArray() ) g.DestroyImmediate();
	var go = new GameObject( false, "Ironvale Terrain" ); go.Tags.Add( "world" );
	go.WorldPosition = new Vector3( -S / 2, -S / 2, LOW ) * U;
	var st = new TerrainStorage(); st.SetResolution( N ); st.TerrainSize = S * U; st.TerrainHeight = H * U;
	st.HeightMap = hm; st.ControlMap = cm; st.Materials = mats;
	// The storage must be its own .terrain asset: an in-memory one saves as a null reference and the ground vanishes on reload.
	var file = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "terrain", "ironvale.terrain" ); System.IO.Directory.CreateDirectory( System.IO.Path.GetDirectoryName( file ) );
	var asset = Editor.AssetSystem.FindByPath( "terrain/ironvale.terrain" ) ?? Editor.AssetSystem.CreateResource( "terrain", file );
	if ( asset is null || !asset.SaveToDisk( st ) ) throw new Exception( "terrain asset was not written" );
	st = ResourceLibrary.Get<TerrainStorage>( "terrain/ironvale.terrain" ) ?? throw new Exception( "terrain asset did not load" );
	if ( st.HeightMap is null || st.HeightMap.Length != N * N || st.HeightMap[N * 900 + 900] != hm[N * 900 + 900] ) throw new Exception( "terrain asset does not match" );
	var tr = go.Components.Create<Terrain>(); tr.RenderType = ModelRenderer.ShadowRenderType.On; tr.Storage = st; tr.TerrainSize = S * U; tr.TerrainHeight = H * U; tr.EnableCollision = true;
	go.Enabled = true; tr.Create(); tr.SyncGPUTexture(); tr.UpdateMaterialsBuffer();
}
Mark( "terrain" );
var dir0 = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build" ); System.IO.Directory.CreateDirectory( dir0 );
System.IO.File.WriteAllText( dir0 + "/roads.json", Json.Serialize( routes.Select( r => new { r.id, r.name, r.half, pts = samples[r.id].Select( s => new[] { s.p.x, s.p.y, s.p.z, s.t.x, s.t.y, s.tunnel ? 1f : 0f } ) } ) ) );
var bytes = new byte[N * N * 4]; Buffer.BlockCopy( h, 0, bytes, 0, bytes.Length ); System.IO.File.WriteAllBytes( dir0 + "/height.f32", bytes );
// Steepest sustained grade per route is a hard acceptance check (8% highways, 12% mountain road).
return new { log, trailReport, portals, grades = routes.Select( r => new { r.id, metres = samples[r.id].Count * 2, tunnel = samples[r.id].Count( s => s.tunnel ) * 2, maxGradePct = Enumerable.Range( 5, samples[r.id].Count - 5 ).Max( k => MathF.Abs( samples[r.id][k].p.z - samples[r.id][k - 5].p.z ) * 10 ) } ) };
