#line 1 "world.cs"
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
// Beaches. Town Beach replaces the hump between Harbour Row and the sea; Sable Cove is cut into the cliff below Sable Heights.
// sand[] is 0..1 and also drives the ground material.
var sand = new float[N * N];
for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ )
{
	float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2; if ( y > -930 || y < -1190 ) continue; int o = j * N + i; float roll = Fbm( x / 34, y / 34, 3 );
	if ( x > -225 && x < 95 )
	{
		float line = -1032 + Fbm( x / 90, 7.7f, 2 ) * 9;   // where the sand meets sea level
		float z = y > line ? 8 + (y - line) * .052f + roll * .35f * Smooth( line, line + 25, y ) : 8 + (y - line) * (y > line - 45 ? .05f : .05f + (line - 45 - y) * .004f);
		z = Math.Clamp( z, -14, 13.2f ); float w = Smooth( -212, -178, x + roll * 8 ) * Smooth( 86, 62, x + roll * 8 ) * Smooth( -941, -950, y ) * Smooth( -1190, -1150, y );
		h[o] += (z - h[o]) * w; sand[o] = MathF.Max( sand[o], Smooth( .55f, .95f, w ) );
	}
	if ( x > 830 && x < 1030 )
	{
		float dx = (x - 930) / 66, dy = (y + 1090) / (y > -1090 ? 47 : 100), d = MathF.Sqrt( dx * dx + dy * dy ) + roll * .09f;
		float z = y > -1090 ? 8 + (y + 1090) * .085f + roll * .3f : 8 + (y + 1090) * (y > -1130 ? .075f : .075f + (-1130 - y) * .004f); z = Math.Clamp( z, -14, 12.4f );
		float w = Smooth( 1.02f, .8f, d ); if ( z > h[o] && y > -1090 ) w *= .999f; h[o] += (z - h[o]) * w; sand[o] = MathF.Max( sand[o], Smooth( .82f, 1f, w ) );
	}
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
	("dock", "Dock Approach", 4.6f, new[]{ (170f,-820f,12.6f), (172,-838,12.45f), (175,-858,12.25f) }),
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
	("t_north", "Kessler Bench Trail", 2.6f, new[]{ (800f,-297f,0f), (790,-240,0), (830,-190,0), (920,-165,0), (1035,-165,0) }),
	("t_far", "Eagle Trail", 2.2f, new[]{ (1018f,592f,0f), (1045,385,0) }),
	("civic", "Civic Avenue", 5.6f, new[]{ (-330f,-20f,43f), (-330,-100,43), (-330,-190,43), (-330,-300,43), (-330,-390,43) }),
	("strand", "Strand Street", 3.6f, new[]{ (-187f,-847f,18.3f), (-190,-863,15.6f), (-180,-879,14.2f), (-150,-880.5f,14), (-62,-880,14), (25,-880.5f,14), (50,-876,13.8f), (57,-862,13.2f), (56,-840,12.8f) }),
	("t_light", "Lighthouse Track", 2.2f, new[]{ (-188f,-868f,0f), (-222,-925,0), (-262,-956,0), (-298,-966,0), (-313,-990,0), (-287,-1012,0), (-248,-1030,0) }) };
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
		list.Add( (even[k], new Vector2( d.x, d.y ).Normal, !r.id.StartsWith( "t_" ) && r.id != "heights" && Sample( even[k].x, even[k].y ) - even[k].z > 15) );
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
Mark( "routes" );

var natural0 = (float[])h.Clone();
// Level development pads (centre, half extents, finished level) with soft batters.
// Newer sites come first, so that they can never move the ground under older ones. NaN level: the average of the ground there.
foreach ( var (cx, cy, hx, hy, level) in new[]{ (-248f,-1036f,12f,11f,float.NaN), (-70f,-903f,146f,38f,14f), (940f,-840f,95f,85f,68f), (-800f,935f,42f,34f,float.NaN), (-513f,862f,34f,28f,float.NaN), (430f,290f,42f,34f,float.NaN), (795f,1008f,40f,26f,float.NaN), (960f,-165f,70f,32f,float.NaN), (1045f,380f,30f,25f,float.NaN), (-130f,-575f,38f,28f,float.NaN), (-330f,-190f,215f,215f,43f), (-850f,655f,75f,38f,75f), (-850f,455f,75f,38f,75f), (345f,-235f,75f,60f,36.5f), (515f,-255f,55f,60f,36.5f), (-10f,880f,70f,40f,97.5f), (-70f,-905f,75f,36f,14f), (392f,-44f,84f,46f,36.5f), (-277f,-135f,42f,36f,43f), (-850f,560f,75f,40f,75f), (210f,-915f,80f,70f,12.2f), (985f,-345f,50f,45f,22.2f), (70f,730f,70f,42f,97f), (-900f,-770f,65f,45f,59.5f), (915f,600f,45f,24f,143.5f), (-195f,-135f,14f,14f,43f), (262f,-105f,38f,26f,36.5f) } )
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
	float floor = r.id is "t_shore" ? 127.4f : r.id == "t_cove" ? 9.6f : -99; float step = TRAIL_GRADE * 2;
	var lo = (float[])z.Clone(); var hi = (float[])z.Clone();
	for ( int k = 1; k < n; k++ ) { lo[k] = MathF.Min( lo[k], lo[k - 1] + step ); hi[k] = MathF.Max( hi[k], hi[k - 1] - step ); } for ( int k = n - 2; k >= 0; k-- ) { lo[k] = MathF.Min( lo[k], lo[k + 1] + step ); hi[k] = MathF.Max( hi[k], hi[k + 1] - step ); }
	for ( int k = 0; k < n; k++ ) z[k] = MathF.Max( floor, (lo[k] + hi[k]) / 2 );
	foreach ( int end in new[] { 0, n - 1 } )
	{
		float best = 14, pin = float.NaN; foreach ( var o in routes ) { if ( o.id == r.id || o.id.StartsWith( "t_" ) && Array.IndexOf( routes, o ) > Array.IndexOf( routes, r ) ) continue; foreach ( var s in samples[o.id] ) { float d = (s.p - l[end].p).WithZ( 0 ).Length; if ( d < best && !s.tunnel ) { best = d; pin = s.p.z; } } }
		if ( !float.IsNaN( pin ) ) for ( int k = 0; k < n; k++ ) { float d = MathF.Abs( k - end ) * step; z[k] = Math.Clamp( z[k], pin - d, pin + d ); }
	}
	for ( int k = 0; k < n; k++ ) l[k] = (l[k].p.WithZ( z[k] ), l[k].t, false);
	trailReport.Add( $"{r.id}: {n * 2} m, deepest cut {Enumerable.Range( 0, n ).Max( k => ground[k] - z[k] ):0.0} m, highest fill {Enumerable.Range( 0, n ).Max( k => z[k] - ground[k] ):0.0} m, steepest {Enumerable.Range( 1, n - 1 ).Max( k => MathF.Abs( z[k] - z[k - 1] ) ) * 50:0.0} %" );
}
// Carve cuttings and embankments. Where several roads meet, the nearest wins, blended by distance.
var roadDist = new float[N * N]; Array.Fill( roadDist, 1e9f );
var roadZ = new float[N * N]; var trail = new bool[N * N]; var hole = new bool[N * N];
foreach ( var r in routes ) foreach ( var (p, t, tun) in samples[r.id] )
{
	if ( tun ) continue;
	int R = (int)(46 / CELL), ci = (int)((p.x + S / 2) / CELL), cj = (int)((p.y + S / 2) / CELL);
	for ( int j = Math.Max( 0, cj - R ); j <= Math.Min( N - 1, cj + R ); j++ ) for ( int i = Math.Max( 0, ci - R ); i <= Math.Min( N - 1, ci + R ); i++ )
	{
		float x = (i + .5f) * CELL - S / 2 - p.x, y = (j + .5f) * CELL - S / 2 - p.y;
		float d = MathF.Sqrt( x * x + y * y ) - r.half; int o = j * N + i;
		if ( d < roadDist[o] ) { roadDist[o] = d; roadZ[o] = p.z; trail[o] = r.id.StartsWith( "t_" ); }
	}
}
for ( int o = 0; o < h.Length; o++ )
{
	float d = roadDist[o]; if ( d > 45 ) continue;
	float z = roadZ[o] - (trail[o] ? 0 : .12f), n = Fbm( o % N * .09f, o / N * .09f, 3 );
	float shoulder = trail[o] ? .5f : 2.6f, away = MathF.Max( 0, d - shoulder );
	float cut = z + away * (.95f + n * .5f) + away * away * .012f, fill = z - away * (.52f + n * .12f);
	float natural = h[o], v = Math.Clamp( natural, fill, cut );
	h[o] = d <= shoulder ? z + (trail[o] ? n * .16f - (MathF.Abs( d + 1.3f ) < .55f ? .07f : 0) : 0) : v + (natural - v) * Smooth( 34, 45, d );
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
// Sable Heights sea view: the hump south of the terraces slopes down to the cliff edge instead.
for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ )
{
	float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2; if ( y > -927 || y < -1120 || x < 770 || x > 1110 ) continue;
	float cap = 67.6f + Fbm( x * .05f, y * .05f, 3 ) * .8f - (-927 - y) * .15f, w = Smooth( 770, 815, x ) * Smooth( 1110, 1060, x ) * Smooth( -927, -935, y );
	int o = j * N + i; h[o] += (MathF.Min( h[o], cap ) - h[o]) * w;
}
// Town Beach starts about 1.5 m below the promenade, at the foot of the sea wall (y -941).
for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ ) { float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2; if ( x < -200 || x > 80 || y > -941.6f || y < -985 ) continue; int o = j * N + i; float cap = 12.45f - (-942 - y) * .035f, w = Smooth( -200, -186, x ) * Smooth( 80, 68, x ); h[o] += (MathF.Min( h[o], cap ) - h[o]) * w; if ( y < -943 ) sand[o] = MathF.Max( sand[o], w ); }
// Openings for underground entrances: [{ "x":, "y":, "hx":, "hy": }] in metres, axis aligned.
// Every tools/holes*.json counts, one file per agent.
foreach ( var holeFile in System.IO.Directory.GetFiles( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools" ), "holes*.json" ) ) foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( holeFile ) ).RootElement.EnumerateArray() )
{
	float G( string k ) => e.GetProperty( k ).GetSingle(); float hx0 = G( "x" ), hy0 = G( "y" ), hw0 = G( "hx" ), hd0 = G( "hy" );
	for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ ) if ( MathF.Abs( (i + .5f) * CELL - S / 2 - hx0 ) <= hw0 && MathF.Abs( (j + .5f) * CELL - S / 2 - hy0 ) <= hd0 ) hole[j * N + i] = true;
}
Mark( "carve" );

var ids = new[] { "terrain_grass_a", "terrain_grass_b", "terrain_cliff_a", "terrain_dirt_a_rocky", "terrain_gravel_a", "terrain_leaves", "terrain_riverbed", "terrain_dirt_b", "terrain_soil" };
var mats = new List<TerrainMaterial>(); foreach ( var id in ids ) { await Editor.AssetSystem.InstallAsync( "facepunch." + id ); var m = await Cloud.Load<TerrainMaterial>( "facepunch." + id ); if ( m is null ) throw new Exception( id ); mats.Add( m ); }
{ var m = ResourceLibrary.Get<TerrainMaterial>( "materials/ironvale_terrain/ironvale_sand.tmat" ); if ( m?.BCRTexture is null ) throw new Exception( "sand material is not compiled: run make_sand.py and register it" ); mats.Add( m ); }   // index 9
var hm = new ushort[N * N]; var cm = new uint[N * N]; const float LOW = -24;
await System.Threading.Tasks.Task.Run( () => System.Threading.Tasks.Parallel.For( 0, N, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 10 }, j =>
{
	for ( int i = 0; i < N; i++ )
	{
		int o = j * N + i; float x = (i + .5f) * CELL - S / 2, y = (j + .5f) * CELL - S / 2, z = h[o];
		hm[o] = (ushort)Math.Clamp( (z - LOW) / H * 65535, 0, 65535 );
		float gx = (h[j * N + Math.Min( N - 1, i + 1 )] - h[j * N + Math.Max( 0, i - 1 )]) / (2 * CELL), gy = (h[Math.Min( N - 1, j + 1 ) * N + i] - h[Math.Max( 0, j - 1 ) * N + i]) / (2 * CELL);
		float slope = MathF.Sqrt( gx * gx + gy * gy ), n = Fbm( x / 24, y / 24, 4 ), n2 = Fbm( x / 95 + 9, y / 95, 3 );
		float bl = 1 - Smooth( 300, 470, MathF.Sqrt( (x + 880) * (x + 880) + (y + 700) * (y + 700) ) + n * 60 ), qd = MathF.Sqrt( (x - 985) * (x - 985) + (y + 345) * (y + 345) ) + n * 20;
		int a = 0, b = 8; float f = Math.Clamp( .12f + n * .4f + n2 * .3f, 0, .42f ); // near-uniform grass
		if ( slope > .34f ) { a = 0; b = 5; f = Smooth( .34f, .6f, slope + n * .2f ); }              // wooded slope: leaf litter
		if ( z > 128 && slope > .3f ) { a = 5; b = 3; f = Smooth( 128, 175, z + n * 30 ); }                             // thin alpine soil
		if ( bl > .4f ) { a = 7; b = slope > .25f ? 3 : 4; f = Math.Clamp( .45f + n * 1.4f + slope, 0, 1 ); }            // badlands: dry dirt and gravel
		if ( slope > .72f + n * .18f ) { a = bl > .4f ? 3 : 5; b = 2; f = Smooth( .7f, 1.02f, slope + n * .25f ); }      // exposed rock
		if ( qd < 200 ) { a = 4; b = slope > .6f ? 2 : 3; f = slope > .6f ? 1 : Math.Clamp( .4f + n * 1.3f, 0, 1 ); }     // quarry
		if ( z < SEA + 2.2f + n * 1.2f ) { a = 4; b = 6; f = Smooth( SEA + 2, SEA - .5f, z ); }                           // shoreline
		if ( sand[o] > .08f + n * .25f )
			{
				if ( z < 8.7f + n * .5f ) { a = 9; b = 6; f = Smooth( 8.5f, 6.5f, z ) * .55f; }                              // wet sand and shallows
				else if ( slope > .75f ) { }                                                                                  // keep the rock face
				else if ( sand[o] < .6f ) { b = 9; f = Smooth( .1f, .6f, sand[o] ); }
				else { a = 9; b = 4; f = Math.Clamp( n * .22f, 0, .1f ); }
			}
			float rd = roadDist[o];
		if ( trail[o] ) { if ( rd < 1.5f + n * 1.4f ) { b = a; a = MathF.Abs( rd + 1.3f ) < .7f ? 4 : 7; f = Smooth( .3f, 1.7f, rd + n ); } }                          // dirt trail with worn wheel tracks
			else if ( rd < 3.4f + n * 1.6f ) { b = a; a = 4; f = Smooth( 1.6f, 3.6f, rd + n * 1.2f ); }                              // gravel shoulder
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
