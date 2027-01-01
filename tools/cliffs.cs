// Fallen blocks at the foot of the most visible cliffs and beside the tunnel portals. Models: kit_rock.py. Root: "Cliffs".
// Run after world.cs and before nature.cs: python sb.py cs lib.cs cliffs.cs
// Nothing is placed within 12 m (plus the size of the piece) of roads, trails, sites, holes, portals or anything built: see tools/mountain_keep.bin.
const int KN = 1024; const float KC = 2.5f; const int WANT_BLOCKS = 150;
float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
float Noise( float x, float y ) { int ix = (int)MathF.Floor( x ), iy = (int)MathF.Floor( y ); float fx = x - ix, fy = y - iy; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy); float a = Hash( ix, iy ), b = Hash( ix + 1, iy ), c = Hash( ix, iy + 1 ), d = Hash( ix + 1, iy + 1 ); return (a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy) * 2 - 1; }
var rng = new Random( 90210 ); float R( float a, float b ) => a + (b - a) * (float)rng.NextDouble();
string tools = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools" );

// ---- Distance to finished things on the 2.5 m grid, and to the nearest open road or trail (how well a spot is seen).
var mouths = new List<(Vector3 at, Vector2 into, float half)>(); var keep = new float[KN * KN]; var seen = new float[KN * KN]; Array.Fill( keep, 99f ); Array.Fill( seen, 999f );
{
	var raw = System.IO.File.ReadAllBytes( tools + "/mountain_keep.bin" ); for ( int k = 0; k < keep.Length; k++ ) if ( raw[k] != 0 ) keep[k] = 7;   // outlines count as 7 m away already: they are measured, roads are lines
	int C( float v ) => Math.Clamp( (int)((v + 1280) / KC), 0, KN - 1 );
	void Disc( float x, float y, float half ) { int n = (int)(half / KC) + 1; for ( int j = C( y ) - n; j <= C( y ) + n; j++ ) for ( int i = C( x ) - n; i <= C( x ) + n; i++ ) if ( i >= 0 && j >= 0 && i < KN && j < KN && new Vector2( (i + .5f) * KC - 1280 - x, (j + .5f) * KC - 1280 - y ).Length < half + 1.8f ) keep[j * KN + i] = 0; }
	using var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( tools + "/../.build/roads.json" ) );
	foreach ( var r in doc.RootElement.EnumerateArray() )
	{
		float half = r.GetProperty( "half" ).GetSingle(); var p = r.GetProperty( "pts" ).EnumerateArray().Select( q => q.EnumerateArray().Select( v => v.GetSingle() ).ToArray() ).ToArray();
		for ( int k = 0; k < p.Length; k++ )
		{
			if ( p[k][5] < .5f ) { Disc( p[k][0], p[k][1], half ); seen[C( p[k][1] ) * KN + C( p[k][0] )] = 0; }
			if ( k > 0 && p[k][5] != p[k - 1][5] ) { bool enter = p[k][5] > .5f; var g = enter ? p[k] : p[k - 1]; mouths.Add( (new Vector3( g[0], g[1], g[2] ), new Vector2( g[3], g[4] ) * (enter ? 1 : -1), half) ); }
			if ( k > 0 && p[k][5] != p[k - 1][5] ) Disc( p[k][0], p[k][1], half + 14 );   // portals
		}
	}
	foreach ( var f in System.IO.Directory.GetFiles( tools, "holes*.json" ) ) foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( f ) ).RootElement.EnumerateArray() ) Disc( e.GetProperty( "x" ).GetSingle(), e.GetProperty( "y" ).GetSingle(), MathF.Max( e.GetProperty( "hx" ).GetSingle(), e.GetProperty( "hy" ).GetSingle() ) + 8 );
	foreach ( var map in new[] { keep, seen } ) for ( int pass = 0; pass < 2; pass++ ) for ( int q = 0; q < KN * KN; q++ )
	{
		int k = pass == 0 ? q : KN * KN - 1 - q, i = k % KN, j = k / KN, s = pass == 0 ? -1 : 1; void Near( int a, int b, float w ) { if ( a >= 0 && b >= 0 && a < KN && b < KN ) map[k] = MathF.Min( map[k], map[b * KN + a] + w ); }
		Near( i + s, j, KC ); Near( i, j + s, KC ); Near( i + s, j + s, KC * 1.4142f ); Near( i - s, j + s, KC * 1.4142f );
	}
}
int At( float x, float y ) => Math.Clamp( (int)((y + 1280) / KC), 0, KN - 1 ) * KN + Math.Clamp( (int)((x + 1280) / KC), 0, KN - 1 );
Vector2 Fall( float x, float y, float e ) => new( (Ground( x - e, y ) - Ground( x + e, y )) / (2 * e), (Ground( x, y - e ) - Ground( x, y + e )) / (2 * e) );   // points downhill, length = slope

// ---- Choose the spots. The blocks lie in groups: a noise picks stretches of cliff, other stretches stay bare.
var spots = new List<(string id, float x, float y, float z, float yaw, float tilt, float scale, string version)>(); var used = new List<(float x, float y, float r)>();
bool Room( float x, float y, float r ) { foreach ( var q in used ) if ( (q.x - x) * (q.x - x) + (q.y - y) * (q.y - y) < (q.r + r) * (q.r + r) ) return false; return true; }
bool Desert( float x, float y ) => (x + 880) * (x + 880) + (y + 700) * (y + 700) < 400 * 400;
int blocks = 0, feet = 0;
await Task.Run( () =>
{
	for ( int k = 0; k < 500000 && blocks < WANT_BLOCKS; k++ )
	{
		if ( (k & 4095) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = R( -1230, 1230 ), y = R( -1080, 1230 ), view = seen[At( x, y )]; if ( view > 90 || R( 0, 1 ) > Smooth( 95, 25, view ) || Noise( x / 26 + 60, y / 26 ) < .0f ) continue;
		var f = Fall( x, y, 3 ); if ( f.Length > .8f || f.Length < .08f ) continue; float above = 0; for ( int s = 1; s <= 4; s++ ) { float d = s * 6; above = MathF.Max( above, (Ground( x - f.x / f.Length * d, y - f.y / f.Length * d ) - Ground( x, y )) / d ); }
		if ( above < .95f ) continue; float big = MathF.Pow( R( 0, 1 ), 2.4f ), scale = .28f + big * 1.25f, r = 1.7f * scale; if ( keep[At( x, y )] < 13 + r || Ground( x, y ) < 11 || !Room( x, y, r ) || x > 690 && x < 1090 && y > 605 && y < 885 ) continue;   // the lake shore keeps its own rocks

		used.Add( (x, y, r) ); blocks++; spots.Add( (new[] { "boulder_big", "boulder_flat", "boulder_sharp" }[rng.Next( 3 )], x, y, Ground( x, y ) - .35f * scale, R( 0, 360 ), R( -14, 14 ), scale, Desert( x, y ) ? "pale" : Noise( x / 70, y / 70 + 5 ) > .1f ? "dark" : "default") );
	}
} );
// Fallen blocks at both feet of every tunnel portal: they close the notch between the headwall, the kerb and the hill. At least 1.4 m off the carriageway.
foreach ( var m in mouths ) foreach ( int side in new[] { -1, 1 } ) for ( int i = 0; i < 2; i++ )
{
	float scale = i == 0 ? R( .55f, .65f ) : R( .8f, 1.05f ), b = m.half + (i == 0 ? 2.9f : 5.2f) + R( 0, .3f ), a = i == 0 ? -.7f : -1.5f; float x = m.at.x + m.into.x * a - m.into.y * side * b, y = m.at.y + m.into.y * a + m.into.x * side * b;
	if ( Ground( x, y ) > m.at.z + .9f ) continue;   // on the steep bank a block would only stick out of the slope
	spots.Add( (i == 0 ? "boulder_sharp" : feet % 3 == 0 ? "boulder_flat" : "boulder_big", x, y, MathF.Min( Ground( x, y ), m.at.z + 2.2f ) - .35f * scale, R( 0, 360 ), R( -8, 8 ), scale, Desert( x, y ) ? "pale" : "dark") ); feet++;
}var root = Root( "Cliffs" ); var groups = new Dictionary<(int, int), GameObject>();
foreach ( var s in spots )
{
	var key = ((int)MathF.Floor( s.x / 160 ), (int)MathF.Floor( s.y / 160 )); if ( !groups.TryGetValue( key, out var g ) ) groups[key] = g = new GameObject( true, $"Rock {key.Item1},{key.Item2}" ) { Parent = root };
	KitPut( s.id, new Vector3( s.x, s.y, s.z ), 0, g, s.version == "default" ? null : s.version, s.scale, Rotation.FromYaw( s.yaw ) * Rotation.From( s.tilt, 0, s.tilt * .7f ) );
}
// The raised walkway of a bore starts with an open end just behind the headwall, and the sky showed through under it: a concrete step closes it at both sides of every portal.
{
	const string CONC = "materials/sbox/wall/concrete_rough_a.vmat"; await Mats( CONC ); repeat[CONC] = 3.2f;
	foreach ( var m in mouths ) foreach ( int side in new[] { -1, 1 } )
	{
		var f = new Vector3( m.into.x, m.into.y, 0 ); var q = new Vector3( f.y, -f.x, 0 ); float x0 = side > 0 ? m.half - .02f : -m.half - 1.02f, x1 = side > 0 ? m.half + 1.02f : -m.half + .02f; Vector3 V( int b ) => m.at + q * ((b & 1) == 0 ? x0 : x1) + f * ((b & 2) == 0 ? -.6f : .04f) + Vector3.Up * ((b & 4) == 0 ? -.35f : .2f);
		void Q( int a, int b, int c, int d ) => Quad( CONC, V( a ), V( b ), V( c ), V( d ) ); Q( 0, 1, 5, 4 ); Q( 3, 2, 6, 7 ); Q( 2, 0, 4, 6 ); Q( 1, 3, 7, 5 ); Q( 4, 5, 7, 6 );
	}
	Flush( "Walkway ends", root );
}return new { blocks, feet, groups = groups.Count, kinds = spots.GroupBy( s => s.id ).ToDictionary( q => q.Key, q => q.Count() ), nearest = spots.Count == 0 ? 0 : spots.Min( s => keep[At( s.x, s.y )] ), seconds = clock.Elapsed.TotalSeconds };
