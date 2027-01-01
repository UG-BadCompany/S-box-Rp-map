// Corrow Highlands: lodge, two cabins, lake stair, jetty, overlook lay-by, campsite, fire lookout, trails.
// Run from tools: python sb.py cs lib.cs highlands.cs      Metres, X east, Y north. Site level 143.5, lake 124.
const string WD = "wood_trim_weathered_blend_01", PINE = "wood_trim_03", CEIL = "woodenceilinga", FLOORW = "woodenflooringc", SLATE = "roof_tile_a", SEAM = "roof_metal_panels_copper_hs", CORR = "corrugated_roof_a",
	ROCK = "cliff_rock_c", ROCK2 = "floor_rock_a", CONC = "materials/sbox/wall/concrete_rough_a.vmat", GLASS = "materials/sbox/glass/glass_a.vmat", IRON = "metal_painted_black_a_hs", GALV = "metal_trim_galvanized", TILE = "floortilec",
	WTILE = "materials/sbox/wall/tile_a.vmat", GRAVEL = "floor_gravel_sand_a", DIRT = "floor_dirt_a", ASH = "floor_gravel_a", CLOTH = "plasterbark", RUG = "wallpaperpatternc", ASPH = "floor_asphalt_b", PAINTM = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( WD, PINE, CEIL, FLOORW, SLATE, SEAM, CORR, ROCK, ROCK2, CONC, GLASS, IRON, GALV, TILE, WTILE, GRAVEL, DIRT, ASH, CLOTH, RUG, ASPH, PAINTM );
const string SB = "models/sbox/";
await Models( "old_window lantern pendant_light sconce_wall_light wooden_door_01a wooden_door_01c wooden_door_01e wooden_door_frame_single_01a bed_frame_01 mattress wardrobe01 wooden_desk_01 cabinet_a3 cabinetb coffeetablea tablerounda old_cooker fridge fryingpan largesaucepan chopping_board_01 toaster wooden_crate_01 wooden_crate_02 bench_table_01 metalwheelybin02 woodaxe water_drum_01 electricalmeter consumerunit lockershelf modern_shelving_wall_a1 storage_box_01 tallgrass_a tallgrass_b budleja rock_scatter_pile_01 rock_scatter_pile_05 watering_can_01 ladder"
	+ $" {SB}home/upholstered_sofa/upholstered_sofa.vmdl {SB}home/upholstered_armchair/upholstered_armchair.vmdl {SB}home/wooden_chair/wooden_chair.vmdl {SB}home/bentwood_chair/bentwood_chair.vmdl {SB}home/wooden_table_01/wooden_table_01.vmdl {SB}home/wooden_table_02/wooden_table_02.vmdl {SB}home/wooden_table_03/wooden_table_03.vmdl {SB}home/single_mattress/single_mattress.vmdl {SB}home/metal_bed_frame_01/metal_bed_frame_01.vmdl"
	+ $" {SB}home/radiator/radiator.vmdl {SB}home/picture_frame_01/picture_frame_01.vmdl {SB}home/picture_frame_02/picture_frame_02.vmdl {SB}home/umbrella_stand/umbrella_stand.vmdl {SB}bathroom/toilet_a/toilet_a.vmdl {SB}bathroom/bathtub/bathtub_01.vmdl {SB}bathroom/sink/sink_01.vmdl {SB}bathroom/bathroomprops/towel_rail/towel_rail.vmdl {SB}street/book_01/books_01.vmdl {SB}street/book_01/books_02.vmdl {SB}office/desk_lamp/desk_lamp.vmdl"
	+ $" {SB}park/timber_park_bench/timber_park_bench.vmdl {SB}park/park_bin/park_bin.vmdl {SB}industrial/gas_cylinder_tall/gas_cylinder_tall.vmdl {SB}industrial/fire_extinguisher/fire_extinguisher.vmdl" );
var root = Root( "Corrow Highlands" ); root.WorldPosition = new Vector3( 915, 600, 143.5f ) * U; var rng = new Random( 71 ); float R( float a, float b ) => a + (b - a) * (float)rng.NextDouble();
GameObject part = root; GameObject Part( string n ) { part = new GameObject( true, n ); part.Parent = root; part.WorldPosition = new Vector3( 915, 600, 143.5f ) * U; part.Tags.Add( "world" ); return part; }

// ---- face buckets: one mesh per finish
var finish = new Dictionary<string, (Color tint, bool solid, float smooth)> {
	["log0"] = (new( 1f, .80f, .58f ), true, 40), ["log1"] = (new( .90f, .70f, .49f ), true, 40), ["log2"] = (new( 1f, .87f, .68f ), true, 40), ["pole"] = (new( .82f, .68f, .52f ), true, 40), ["bark"] = (new( .42f, .35f, .30f ), true, 40),
	["trim"] = (new( .55f, .40f, .29f ), true, 0), ["deck"] = (new( .86f, .80f, .72f ), true, 0), ["pine"] = (new( .95f, .82f, .66f ), true, 0), ["barn"] = (new( .50f, .56f, .50f ), true, 0), ["green"] = (new( .24f, .36f, .29f ), true, 0),
	["stone"] = (new( 1.5f, 1.44f, 1.34f ), true, 0), ["mortar"] = (new( .72f, .70f, .66f ), true, 0), ["floor"] = (new( 1f, .92f, .82f ), true, 0), ["roof"] = (Color.White, true, 0), ["ceil"] = (new( 1f, .88f, .72f ), false, 0),
	["glass"] = (Color.White, true, 0), ["iron"] = (new( .5f, .5f, .5f ), true, 40), ["white"] = (Color.White, true, 0), ["ground"] = (Color.White, true, 40), ["loose"] = (Color.White, false, 40), ["cream"] = (new( .93f, .88f, .74f ), false, 0),
	["canvas"] = (new( .50f, .47f, .30f ), true, 50), ["quiltA"] = (new( .62f, .30f, .24f ), true, 60), ["quiltB"] = (new( .34f, .42f, .52f ), true, 60), ["linen"] = (new( .93f, .90f, .84f ), true, 60), ["tent2"] = (new( .66f, .33f, .16f ), true, 50), ["white2"] = (new( .82f, .80f, .74f ), true, 0), ["ember"] = (new( .35f, .33f, .32f ), true, 0), ["stained"] = (new( .43f, .30f, .23f ), true, 0) };
var buckets = new Dictionary<string, List<(string, Vector3[], Vector2[])>>(); int groups = 0;
void Done( string name )
{
	foreach ( var (k, list) in buckets ) for ( int i = 0; i < list.Count; i += 4500 )
	{
		cancellationToken.ThrowIfCancellationRequested(); faces.AddRange( list.Skip( i ).Take( 4500 ) ); var f = finish[k]; Flush( $"{name} {k}", part, f.solid, f.smooth, f.tint, k is not ("glass" or "loose") ); groups++;
	}
	buckets.Clear();
}
Vector3 FO = default; float FA = 0; void Frame( float x, float y, float z, float deg = 0 ) { FO = new( x, y, z ); FA = deg; }
Vector3 W( Vector3 v ) { float a = FA * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return FO + new Vector3( v.x * c - v.y * s, v.x * s + v.y * c, v.z ); }
void E( string b, string m, Vector3 outward, Vector3[] p, Vector2[] uv )
{
	if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), outward ) < 0 ) { p = p.Reverse().ToArray(); uv = uv.Reverse().ToArray(); }
	if ( !buckets.TryGetValue( b, out var l ) ) buckets[b] = l = new(); l.Add( (m, p.Select( W ).ToArray(), uv) );
}
// planar face in local axes
void Flat( string b, string m, Vector3 outward, float rep, params Vector3[] p ) { float ax = MathF.Abs( outward.x ), ay = MathF.Abs( outward.y ), az = MathF.Abs( outward.z ); E( b, m, outward, p, p.Select( v => (az >= ax && az >= ay ? new Vector2( v.x, -v.y ) : ax >= ay ? new Vector2( v.y, -v.z ) : new Vector2( v.x, -v.z )) / rep ).ToArray() ); }
void BoxL( string b, string m, Vector3 lo, Vector3 hi, float rep = 3.2512f )
{
	Vector3 V( int i ) => new( (i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z ); void Q( Vector3 n, int a, int c, int d, int e ) => Flat( b, m, n, rep, V( a ), V( c ), V( d ), V( e ) );
	Q( Vector3.Down, 0, 2, 3, 1 ); Q( Vector3.Up, 4, 5, 7, 6 ); Q( new( 0, -1, 0 ), 0, 1, 5, 4 ); Q( new( 0, 1, 0 ), 3, 2, 6, 7 ); Q( new( -1, 0, 0 ), 2, 0, 4, 6 ); Q( new( 1, 0, 0 ), 1, 3, 7, 5 );
}
(float lo, float hi) Band( string m ) => m == WD ? (.118f, .518f) : m == PINE ? (.12f, .505f) : (0f, 1f);
// a sawn face: grain along a0->b0, kept inside the clean band of the trim sheet
void Grain( string b, string m, Vector3 n, Vector3 a0, Vector3 b0, Vector3 b1, Vector3 a1 )
{
	float len = (b0 - a0).Length / 3.2512f; var (lo, hi) = Band( m ); float w = MathF.Min( MathF.Max( (a1 - a0).Length, (b1 - b0).Length ) / 3.2512f, hi - lo ), v = R( lo, hi - w ), u = R( 0, 1 );
	E( b, m, n, new[] { a0, b0, b1, a1 }, new Vector2[] { new( u, v ), new( u + len, v ), new( u + len, v + w ), new( u, v + w ) } );
}
void Beam( string b, string m, Vector3 a, Vector3 c, float w, float h, Vector3? up = null, bool caps = true, bool under = true )
{
	var f = (c - a).Normal; var u0 = up ?? (MathF.Abs( f.z ) > .95f ? new Vector3( 0, 1, 0 ) : Vector3.Up); var r = Vector3.Cross( f, u0 ).Normal; var t = Vector3.Cross( r, f ).Normal; r *= w / 2; t *= h / 2;
	Grain( b, m, t, a - r + t, c - r + t, c + r + t, a + r + t ); if ( under ) Grain( b, m, -t, a - r - t, c - r - t, c + r - t, a + r - t );
	Grain( b, m, r, a + r - t, c + r - t, c + r + t, a + r + t ); Grain( b, m, -r, a - r - t, c - r - t, c - r + t, a - r + t );
	if ( caps ) { Grain( b, m, -f, a - r - t, a + r - t, a + r + t, a - r + t ); Grain( b, m, f, c - r - t, c + r - t, c + r + t, c - r + t ); }
}
void Log( string b, Vector3 a, Vector3 c, float rad, int n = 10, string m = WD, float taper = 1, bool caps = true, string capB = null )
{
	var f = (c - a).Normal; var r = Vector3.Cross( f, MathF.Abs( f.z ) > .9f ? new Vector3( 0, 1, 0 ) : Vector3.Up ).Normal; var t = Vector3.Cross( r, f ).Normal; float ph = R( 0, 6.28f ), len = (c - a).Length / 3.2512f, u = R( 0, 1 ); var (lo, hi) = Band( m );
	float circ = MathF.Min( rad * 6.283f / 3.2512f, hi - lo ), v = R( lo, hi - circ ); Vector3 D( int i ) { float q = ph + i % n * 6.28318f / n; return r * MathF.Cos( q ) + t * MathF.Sin( q ); }
	for ( int i = 0; i < n; i++ ) { var p = D( i ); var q = D( i + 1 ); float v0 = v + circ * i / n, v1 = v + circ * (i + 1) / n; E( b, m, p + q, new[] { a + p * rad, c + p * rad * taper, c + q * rad * taper, a + q * rad }, new Vector2[] { new( u, v0 ), new( u + len, v0 ), new( u + len, v1 ), new( u, v1 ) } ); }
	if ( !caps ) return;
	foreach ( var (o, sgn, k) in new[] { (a, -1f, 1f), (c, 1f, taper) } ) E( capB ?? b, capB is null ? m : PINE, f * sgn, Enumerable.Range( 0, n ).Select( i => o + D( i ) * rad * k ).ToArray(), Enumerable.Range( 0, n ).Select( i => { float q = ph + i * 6.28318f / n; return new Vector2( u + MathF.Cos( q ) * rad * .25f, .3f + MathF.Sin( q ) * rad * .25f ); } ).ToArray() );
}
string AnyLog() => "log" + rng.Next( 3 );
Vector3 V2( Vector2 o, Vector2 d, float s, float n, float z ) => new( o.x + d.x * s - d.y * n, o.y + d.y * s + d.x * n, z );   // s along the wall, n to its left
IEnumerable<(float a, float b)> Runs( float a, float b, IEnumerable<(float a, float b)> holes ) { float at = a; foreach ( var h in holes.OrderBy( q => q.a ) ) { if ( h.a > at + .01f ) yield return (at, MathF.Min( h.a, b )); at = MathF.Max( at, h.b ); } if ( b > at + .01f ) yield return (at, b); }
const float CRS = .27f;
void LogWall( Vector2 o, Vector2 d, float len, float z0, int courses, (float a, float b, int k0, int k1)[] open, float e0 = .38f, float e1 = .38f, Func<int, float> trim = null )
{
	for ( int k = 0; k < courses; k++ )
	{
		float z = z0 + (k + .5f) * CRS, t = trim?.Invoke( k ) ?? 0; float a = trim is null || t <= 0 ? -e0 + R( -.05f, .05f ) : t, b = trim is null || t <= 0 ? len + e1 + R( -.05f, .05f ) : len - t; if ( b - a < .3f ) break; string fin = AnyLog();
		foreach ( var (s, q) in Runs( a, b, open.Where( w => k >= w.k0 && k < w.k1 ).Select( w => (w.a, w.b) ) ) ) Log( fin, V2( o, d, s, 0, z ), V2( o, d, q, 0, z ), .15f, 10 );
	}
}
// lining and architrave round an opening
void Casing( string b, Vector2 o, Vector2 d, float s0, float s1, float z0, float z1, float depth, bool sill, float arch = .11f )
{
	var up = new Vector3( -d.y, d.x, 0 ); float t = .045f;
	foreach ( float s in new[] { s0 - t / 2, s1 + t / 2 } ) Beam( b, WD, V2( o, d, s, 0, z0 ), V2( o, d, s, 0, z1 ), t, depth, up );
	Beam( b, WD, V2( o, d, s0 - t, 0, z1 + t / 2 ), V2( o, d, s1 + t, 0, z1 + t / 2 ), depth, t ); if ( sill ) Beam( b, WD, V2( o, d, s0 - .09f, 0, z0 - t / 2 ), V2( o, d, s1 + .09f, 0, z0 - t / 2 ), depth + .1f, t );
	foreach ( int q in new[] { -1, 1 } )
	{
		float n = q * (depth / 2 + .012f); foreach ( float s in new[] { s0 - arch / 2, s1 + arch / 2 } ) Beam( b, WD, V2( o, d, s, n, z0 - (sill ? t : 0) ), V2( o, d, s, n, z1 ), arch, .028f, up );
		Beam( b, WD, V2( o, d, s0 - arch - .03f, n, z1 + arch / 2 ), V2( o, d, s1 + arch + .03f, n, z1 + arch / 2 ), .034f, arch + .02f );
	}
}
// vertical boarding, both faces, clipped to top(s)
void Boards( string b, string m, Vector2 o, Vector2 d, float len, float z0, Func<float, float> top, (float a, float b, float z0, float z1)[] open, float thick, float bw = .16f, bool batten = false, string inner = null )
{
	int n = (int)MathF.Ceiling( len / bw ); bw = len / n; var cuts = new SortedSet<float>( Enumerable.Range( 0, n + 1 ).Select( i => i * bw ) ); foreach ( var h in open ) { cuts.Add( h.a ); cuts.Add( h.b ); } var c = cuts.ToArray();
	for ( int i = 0; i + 1 < c.Length; i++ )
	{
		float s0 = c[i], s1 = c[i + 1]; if ( s1 - s0 < .004f ) continue; float mid = (s0 + s1) / 2, t0 = top( s0 ), t1 = top( s1 ); if ( MathF.Max( t0, t1 ) < z0 + .02f ) continue;
		foreach ( var (a, q) in Runs( z0, MathF.Max( t0, t1 ), open.Where( w => mid > w.a && mid < w.b ).Select( w => (w.z0, w.z1) ) ) ) foreach ( int side in new[] { -1, 1 } )
		{
			float n0 = side * thick / 2, bev = MathF.Min( .008f, (s1 - s0) / 4 ), n1 = n0 - side * .009f; float Z( float s ) => MathF.Max( a, MathF.Min( q, t0 + (t1 - t0) * (s - s0) / (s1 - s0) ) ); var nn = V2( default, d, 0, side, 0 ); var bk = side < 0 || inner is null ? b : inner; var mt = bk == inner ? PINE : m;
			Grain( bk, mt, nn, V2( o, d, s0 + bev, n0, a ), V2( o, d, s0 + bev, n0, Z( s0 + bev ) ), V2( o, d, s1 - bev, n0, Z( s1 - bev ) ), V2( o, d, s1 - bev, n0, a ) );
			Grain( bk, mt, nn, V2( o, d, s0, n1, a ), V2( o, d, s0, n1, Z( s0 ) ), V2( o, d, s0 + bev, n0, Z( s0 + bev ) ), V2( o, d, s0 + bev, n0, a ) ); Grain( bk, mt, nn, V2( o, d, s1 - bev, n0, a ), V2( o, d, s1 - bev, n0, Z( s1 - bev ) ), V2( o, d, s1, n1, Z( s1 ) ), V2( o, d, s1, n1, a ) );
			if ( batten && side < 0 && Z( s0 ) > a + .05f && i > 0 && !open.Any( w => MathF.Abs( s0 - w.a ) < .03f || MathF.Abs( s0 - w.b ) < .03f ) ) { float z1 = Z( s0 ), nb = n0 - .014f; Grain( bk, mt, nn, V2( o, d, s0 - .014f, nb, a ), V2( o, d, s0 - .014f, nb, z1 ), V2( o, d, s0 + .014f, nb, z1 ), V2( o, d, s0 + .014f, nb, a ) ); foreach ( int w in new[] { -1, 1 } ) Grain( bk, mt, nn, V2( o, d, s0 + w * .014f, nb, a ), V2( o, d, s0 + w * .014f, nb, z1 ), V2( o, d, s0 + w * .036f, n0, z1 ), V2( o, d, s0 + w * .036f, n0, a ) ); }
		}
	}
}
// coursed rubble: individual bevelled stones over a mortar bed. o = lower left seen from outside
void Rubble( Vector3 o, Vector3 u, Vector3 n, float w, float h, float scale = 1, Func<float, float, bool> skip = null )
{
	var up = Vector3.Up; if ( skip is null ) Flat( "mortar", CONC, n, 3.2f, o, o + u * w, o + u * w + up * h, o + up * h );
	for ( float z = 0; z < h - .02f; )
	{
		float rh = MathF.Min( R( .17f, .36f ) * scale, h - z ); if ( h - z - rh < .1f ) rh = h - z;
		for ( float x = 0; x < w - .02f; )
		{
			float rw = MathF.Min( rh * R( 1.0f, 2.3f ), w - x ); if ( w - x - rw < .12f ) rw = w - x; float mx = x + rw / 2, mz = z + rh / 2;
			if ( skip is null || !skip( mx, mz ) )
			{
				float g = .013f, d = R( .035f, .085f ) * MathF.Sqrt( scale ), c = d * R( .5f, .9f ); Vector3 P( float a, float b, float t ) => o + u * a + up * b + n * t; float J() => R( -.014f, .014f );
				var A = new[] { P( x + g, z + g, -.01f ), P( x + rw - g, z + g, -.01f ), P( x + rw - g, z + rh - g, -.01f ), P( x + g, z + rh - g, -.01f ) }; var B = new[] { P( x + g + c + J(), z + g + c + J(), d + J() ), P( x + rw - g - c + J(), z + g + c + J(), d + J() ), P( x + rw - g - c + J(), z + rh - g - c + J(), d + J() ), P( x + g + c + J(), z + rh - g - c + J(), d + J() ) };
				string m = rng.Next( 3 ) == 0 ? ROCK2 : ROCK; var ou = new Vector2( R( 0, 1 ), R( 0, 1 ) ); Vector2 T( Vector3 v ) => ou + new Vector2( Vector3.Dot( v - o, u ), -(v - o).z ) / 1.7f; void F( Vector3 nn, params Vector3[] p ) => E( "stone", m, nn, p, p.Select( T ).ToArray() );
				F( n, B ); F( n - up, A[0], A[1], B[1], B[0] ); F( n + u, A[1], A[2], B[2], B[1] ); F( n + up, A[2], A[3], B[3], B[2] ); F( n - u, A[3], A[0], B[0], B[3] );
			}
			x += rw;
		}
		z += rh;
	}
}
void Slab( Vector3 lo, Vector3 hi ) { string m = ROCK2; BoxL( "stone", m, lo, hi, 1.9f ); }
void StoneBox( Vector3 lo, Vector3 hi, string sides = "nsew", bool quoins = true )
{
	float w = hi.x - lo.x, l = hi.y - lo.y, h = hi.z - lo.z;
	if ( sides.Contains( 's' ) ) Rubble( lo, new( 1, 0, 0 ), new( 0, -1, 0 ), w, h ); if ( sides.Contains( 'n' ) ) Rubble( new( hi.x, hi.y, lo.z ), new( -1, 0, 0 ), new( 0, 1, 0 ), w, h );
	if ( sides.Contains( 'e' ) ) Rubble( new( hi.x, lo.y, lo.z ), new( 0, 1, 0 ), new( 1, 0, 0 ), l, h ); if ( sides.Contains( 'w' ) ) Rubble( new( lo.x, hi.y, lo.z ), new( 0, -1, 0 ), new( -1, 0, 0 ), l, h );
	if ( !quoins ) return;
	foreach ( var (cx, sx, cs) in new[] { (lo.x, -1, 'w'), (hi.x, 1, 'e') } ) foreach ( var (cy, sy, ct) in new[] { (lo.y, -1, 's'), (hi.y, 1, 'n') } )
	{
		if ( !sides.Contains( cs ) || !sides.Contains( ct ) ) continue; int i = 0;
		for ( float z = lo.z; z < hi.z - .05f; i++ ) { float q = MathF.Min( R( .24f, .34f ), hi.z - z ), a = (i & 1) == 0 ? .42f : .22f, c = (i & 1) == 0 ? .22f : .42f, px = R( .075f, .1f ), py = R( .075f, .1f ); a = MathF.Min( a, w * .45f ); c = MathF.Min( c, l * .45f );
			float x0 = cx + sx * px, x1 = cx - sx * a, y0 = cy + sy * py, y1 = cy - sy * c; BoxL( "stone", rng.Next( 2 ) == 0 ? ROCK : ROCK2, new( MathF.Min( x0, x1 ), MathF.Min( y0, y1 ), z + .008f ), new( MathF.Max( x0, x1 ), MathF.Max( y0, y1 ), z + q - .008f ), R( 1.5f, 2.1f ) ); z += q; }
	}
}
// gable roof, ridge along local y; zr = underside of decking at the ridge
void GableRoof( float cx, float half, float zr, float tan, float y0, float y1, string kind, float step, float rw, float rh, int only = 0, string raft = "trim" )
{
	float cs = 1 / MathF.Sqrt( 1 + tan * tan ), sn = tan * cs, L = half / cs;
	foreach ( int s in new[] { -1, 1 } )
	{
		if ( only != 0 && s != only ) continue; var n = new Vector3( s * sn, 0, cs ); Vector3 P( float d, float y, float lift ) => new Vector3( cx + s * (half - d * cs), y, zr - half * tan + d * sn ) + n * lift; float len = y1 - y0;
		E( "ceil", CEIL, -n, new[] { P( 0, y0, 0 ), P( 0, y1, 0 ), P( L, y1, 0 ), P( L, y0, 0 ) }, new Vector2[] { new( 0, 0 ), new( len / 3.25f, 0 ), new( len / 3.25f, L / 3.25f ), new( 0, L / 3.25f ) } );
		if ( kind == SLATE )
		{
			const float C = .4064f; for ( int i = 0; i * C < L; i++ )
			{
				float d0 = i * C, d1 = MathF.Min( L, d0 + C ), v0 = .117f + .125f * (8 - i % 8), v1 = v0 - .125f * (d1 - d0) / C, u = i % 8 == 0 ? 0 : 0; float l0 = i == 0 ? .085f : .09f, l1 = .09f - .032f * (d1 - d0) / C;
				E( "roof", SLATE, n, new[] { P( d0, y0, l0 ), P( d0, y1, l0 ), P( d1, y1, l1 ), P( d1, y0, l1 ) }, new Vector2[] { new( u, v0 ), new( u + len / 3.25f, v0 ), new( u + len / 3.25f, v1 ), new( u, v1 ) } );
				var dn = new Vector3( s * cs, 0, -sn ); E( "roof", SLATE, dn, new[] { P( d0, y0, i == 0 ? 0 : .055f ), P( d0, y1, i == 0 ? 0 : .055f ), P( d0, y1, l0 ), P( d0, y0, l0 ) }, new Vector2[] { new( 0, .05f ), new( len / 3.25f, .05f ), new( len / 3.25f, .06f ), new( 0, .06f ) } );
			}
		}
		else
		{
			float a = -.05f; E( "roof", kind, n, new[] { P( a, y0, .06f ), P( a, y1, .06f ), P( L, y1, .06f ), P( L, y0, .06f ) }, new Vector2[] { new( 0, 0 ), new( len / 3.25f, 0 ), new( len / 3.25f, -(L - a) / 3.25f ), new( 0, -(L - a) / 3.25f ) } );
			E( "roof", kind, -n, new[] { P( a, y0, .05f ), P( a, y1, .05f ), P( .1f, y1, .05f ), P( .1f, y0, .05f ) }, new Vector2[] { new( 0, 0 ), new( len / 3.25f, 0 ), new( len / 3.25f, .05f ), new( 0, .05f ) } );
			if ( kind == SEAM ) for ( float y = y0 + .02f; y < y1; y += .4064f ) { var A = P( a, y, .075f ); var B = P( L, y, .075f ); var o = new Vector3( 0, .012f, 0 ); var h = n * .018f; foreach ( var (nn, p) in new[] { (n, new[] { A - o + h, B - o + h, B + o + h, A + o + h }), (new Vector3( 0, 1, 0 ), new[] { A + o - h, B + o - h, B + o + h, A + o + h }), (new Vector3( 0, -1, 0 ), new[] { A - o - h, B - o - h, B - o + h, A - o + h }) } ) E( "roof", SEAM, nn, p, new Vector2[] { new( .05f, 0 ), new( .05f, L / 3.25f ), new( .08f, L / 3.25f ), new( .08f, 0 ) } ); }
		}
		for ( float y = y0 + .1f; y < y1 - .05f; y += step ) Beam( raft, WD, P( .03f, y, -rh / 2 ), P( L, y, -rh / 2 ), rw, rh, n );
		Beam( raft, WD, P( -.02f, y0, -.06f ), P( -.02f, y1, -.06f ), .035f, .2f, n );
		foreach ( var (y, q) in new[] { (y0, -1), (y1, 1) } ) { Beam( raft, WD, P( -.05f, y + q * .025f, -.055f ), P( L, y + q * .025f, -.055f ), .05f, .27f, n ); }
	}
	if ( only == 0 ) foreach ( int s in new[] { -1, 1 } ) Beam( kind == SLATE ? "iron" : "roof", kind == SLATE ? IRON : kind == CORR ? GALV : kind, new( cx + s * .11f, y0 - .03f, zr + .115f - .11f * tan * .5f ), new( cx + s * .11f, y1 + .03f, zr + .115f - .11f * tan * .5f ), .26f, .025f, new Vector3( s * sn, 0, cs ) );
}
GameObject P3( string id, float x, float y, float z, float yaw = 0, float scale = 1, Color? tint = null, bool solid = true ) => Put( id, W( new Vector3( x, y, z - (id.EndsWith( "upholstered_armchair.vmdl" ) ? .039f * scale : 0) ) ), FA + yaw, part, scale, null, solid, tint );   // that model has 4 cm of air under its feet
string S( string dir, string n ) => $"{SB}{dir}/{n}.vmdl";
Color doorGreen = new( .23f, .34f, .28f ), brown = new( .45f, .33f, .25f ), winTint = new( .55f, .45f, .36f );
// window model fitted to an opening s0..s1, z0..z1 in a wall
void Window( Vector2 o, Vector2 d, float s0, float s1, float z0, float z1, Color? tint = null )
{
	var g = Put( "old_window", W( V2( o, d, (s0 + s1) / 2, 0, z0 ) ), FA + MathF.Atan2( d.y, d.x ) * 57.29578f - 90, part, 1, null, true, tint ?? winTint ); g.WorldScale = new Vector3( .84f, (s1 - s0 - .016f) * U / 56, (z1 - z0 - .02f) * U / 76 ); g.WorldPosition += Vector3.Up * .01f * U;
	foreach ( int q in new[] { -1, 1 } ) Flat( "glass", GLASS, V2( default, d, 0, q, 0 ), 2, V2( o, d, s0 + .06f, q * .004f, z0 + .06f ), V2( o, d, s1 - .06f, q * .004f, z0 + .06f ), V2( o, d, s1 - .06f, q * .004f, z1 - .06f ), V2( o, d, s0 + .06f, q * .004f, z1 - .06f ) );
}
// leaves stand open; using one swings it shut (same method as downtown.cs)
int doorCount = 0; void Hinge( GameObject g, float close ) { foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; var d = g.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = close; d.OpenAwayFromPlayer = false; d.AutoClose = false; doorCount++; }
// door frame and leaf (clear width about 1.05 m at .86)
void Door( Vector2 o, Vector2 d, float s, float z, float swing, string leaf, Color tint, float k = .86f, bool flip = false, Color? frame = null )
{
	float yaw = MathF.Atan2( d.y, d.x ) * 57.29578f - 90; Put( "wooden_door_frame_single_01a", W( V2( o, d, s, .05f * k, z ) ), FA + yaw, part, k, null, true, frame ?? brown );
	float h = (flip ? -1 : 1) * 23.8f * k / U; Hinge( Put( leaf, W( V2( o, d, s + h, -.01f, z + .012f ) ), FA + yaw + swing + (flip ? 180 : 0), part, k, null, true, tint ), -swing );
	Log( "iron", V2( o, d, s, 0, z - .5f ), V2( o, d, s, 0, z - .49f ), .004f, 3, IRON );
}
void Text( string s, Vector3 at, Vector3 outward, float cap, Color c, int weight = 600 )
{
	var g = new GameObject( true, "Lettering" ); g.Parent = part; g.WorldPosition = at * U; g.WorldRotation = Rotation.LookAt( -outward, Vector3.Up ); var t = g.Components.Create<TextRenderer>(); t.TextScope = new TextRendering.Scope( s, c, 96, "Roboto", weight ); t.Scale = cap * U / 68f;
}
var warm = new Color( 1f, .78f, .52f );
// kit models in the frame of the place; their front looks along local -y at yaw 0. The first version of a model is its default and is written without a name
GameObject K3( string choices, float x, float y, float z, float yaw = 0, float near = 12, bool solid = true ) => KitAny( choices, W( new Vector3( x, y, z ) ), FA + yaw, part, near, solid );
// every place sets its own lamps, beds and stove before it is built
string lampLow = "light_schoolhouse:black light_flush:bronze", lampHung = "light_caged light_dome", lampWall = "light_wall_lantern light_wall_lantern:bronze", bedOne = "bed_log_single", bedTwo = "bed_log_double", stoveKind = "stove_box";
void Pendant( float x, float y, float ztop, float drop, float radius, float power ) { if ( drop < .3f ) K3( lampLow, x, y, ztop, 0, 14, false ); else HangAny( lampHung, W( new Vector3( x, y, ztop ) ), drop + .45f, part, FA, 14 ); Lamp( W( new( x, y, ztop - drop - .45f ) ), radius, warm * power, part ); }
void Sconce( Vector2 o, Vector2 d, float s, float n, float z, float radius, float power ) { K3( lampWall, V2( o, d, s, n, z ).x, V2( o, d, s, n, z ).y, z, MathF.Atan2( d.y, d.x ) * 57.29578f + (n > 0 ? 180 : 0), 12, false ); Lamp( W( V2( o, d, s, n + MathF.Sign( n ) * .32f, z - .35f ) ), radius, warm * power, part ); }
// routed timber sign on two posts, readable from both sides if back is given
void Sign( float x, float y, float z, float yaw, string[] lines, float width = 1.7f, float cap = .13f, bool back = false, float clear = 1.0f )
{
	var (fo, fa) = (FO, FA); Frame( x, y, z, yaw ); float h = lines.Length * cap * 1.75f + .16f; foreach ( int s in new[] { -1, 1 } ) { Log( "pole", new( s * (width / 2 + .02f), 0, -.6f ), new( s * (width / 2 + .02f), 0, clear + h + .14f ), .06f, 8 ); }
	int nb = Math.Max( 1, (int)MathF.Round( h / .24f ) ); for ( int i = 0; i < nb; i++ ) Beam( "stained", WD, new( -width / 2 - .06f, -.075f, clear + (i + .5f) * h / nb ), new( width / 2 + .06f, -.075f, clear + (i + .5f) * h / nb ), .045f, h / nb - .006f );
	for ( int i = 0; i < lines.Length; i++ ) Text( lines[i], W( new( 0, -.102f, clear + h - .08f - (i + .5f) * cap * 1.75f ) ), W( new( 0, -1, 0 ) ) - W( default ), cap * (i == 0 ? 1.12f : .86f), new Color( .93f, .88f, .74f ) );
	if ( back ) { for ( int i = 0; i < nb; i++ ) Beam( "stained", WD, new( -width / 2 - .06f, .075f, clear + (i + .5f) * h / nb ), new( width / 2 + .06f, .075f, clear + (i + .5f) * h / nb ), .045f, h / nb - .006f ); for ( int i = 0; i < lines.Length; i++ ) Text( lines[i], W( new( 0, .102f, clear + h - .08f - (i + .5f) * cap * 1.75f ) ), W( new( 0, 1, 0 ) ) - W( default ), cap * (i == 0 ? 1.12f : .86f), new Color( .93f, .88f, .74f ) ); }
	(FO, FA) = (fo, fa);
}
string markerPost = "signpost_name signpost_name:grey";
void Marker( float x, float y, float yaw, string text, bool blaze = true )
{
	var (fo, fa) = (FO, FA); Frame( x, y, Ground( x, y ), yaw ); if ( text is null ) K3( "signpost_stake signpost_stake:grey signpost_stake:barn", 0, 0, 0, 0, 40 );
	else { K3( markerPost, 0, 0, 0, 0, 40 ); Text( text, W( new( .05f, -.098f, 1.08f ) ), W( new( 0, -1, 0 ) ) - W( default ), .075f, new Color( .93f, .88f, .74f ) ); }
	(FO, FA) = (fo, fa);
}
// Scrub and loose stones along the feet of a building and the edges of a path, so that nothing meets the ground in a hard line. A spot is left out when anything is
// built there already (steps, decks, doors, tanks), found with a trace; places are world metres.
var tuft = new Random( 77 ); float Tf( float a, float b ) => a + (b - a) * (float)tuft.NextDouble(); int tufts = 0;
void Tuft( float x, float y, GameObject g, string kinds, bool free = false )
{
	float z = Ground( x, y ); if ( !free && scene.Trace.Sphere( .3f * U, new Vector3( x, y, z + .5f ) * U, new Vector3( x, y, z + 1.5f ) * U ).RunAll().Any( t => t.GameObject?.Components.Get<Terrain>( true ) is null ) ) return;
	var k = kinds.Split( ' ' ); var id = k[tuft.Next( k.Length )]; bool rock = id.StartsWith( "rock" ); Put( id, new Vector3( x, y, z - (rock ? .05f : .03f) ), Tf( 0, 360 ), g, rock ? Tf( .5f, .95f ) : id == "budleja" ? Tf( .4f, .7f ) : Tf( .5f, .85f ), null, false ); tufts++;
}
void Feet( Vector3 c, float yaw, float hx, float hy, GameObject g, string kinds, float every = 1.6f )
{	// round a rectangle hx, hy about c; closer together at the corners than along the walls
	var r = Rotation.FromYaw( yaw ); float len = 4 * (hx + hy); for ( float s = Tf( 0, every ); s < len; s += every * Tf( .55f, 1.5f ) )
	{
		float q = s, o = Tf( .42f, .85f ); var p = q < 2 * hx ? new Vector3( -hx + q, -hy - o, 0 ) : (q -= 2 * hx) < 2 * hy ? new Vector3( hx + o, -hy + q, 0 ) : (q -= 2 * hy) < 2 * hx ? new Vector3( hx - q, hy + o, 0 ) : new Vector3( -hx - o, hy - (q - 2 * hx), 0 );
		var w = c + r * p; Tuft( w.x, w.y, g, kinds );
	}
}
// surface strip draped on the ground
List<Vector2> Resample( Vector2[] c, float step )
{
	var o = new List<Vector2>(); var q = new List<Vector2> { c[0] * 2 - c[1] }; q.AddRange( c ); q.Add( c[^1] * 2 - c[^2] );
	for ( int k = 1; k + 2 < q.Count; k++ ) { int n = Math.Max( 2, (int)((q[k + 1] - q[k]).Length / step) ); for ( int i = 0; i < n; i++ ) { float t = i / (float)n; Vector2 a = q[k - 1], b = q[k], d = q[k + 1], e = q[k + 2]; o.Add( (b * 2 + (d - a) * t + (a * 2 - b * 5 + d * 4 - e) * t * t + (b * 3 - a - d * 3 + e) * t * t * t) * .5f ); } }
	o.Add( c[^1] ); return o;
}
void Trail( string m, Vector2[] c, float width, float lift = .05f, float wob = .14f, float rep = 3.25f )
{
	var l = Resample( c, .625f ); int n = Math.Max( 3, (int)MathF.Ceiling( width / .5f ) ); float along = 0; Vector3[] last = null; float lastA = 0;
	for ( int k = 0; k < l.Count; k++ )
	{
		var t = (l[Math.Min( k + 1, l.Count - 1 )] - l[Math.Max( k - 1, 0 )]).Normal; var r = new Vector2( t.y, -t.x ); if ( k > 0 ) along += (l[k] - l[k - 1]).Length; float wl = width / 2 + R( -wob, wob ), wr = width / 2 + R( -wob, wob );
		if ( k == 0 || k == l.Count - 1 ) { wl *= .55f; wr *= .55f; }
		var row = new List<Vector3>(); void A( float off, float up ) { var p = l[k] + r * off; row.Add( new( p.x, p.y, Ground( p.x, p.y ) + up ) ); }
		if ( k > 1 && k < l.Count - 2 && k % 5 == 0 && tuft.NextDouble() < .75 ) { float o = (k / 5 % 2 == 0 ? wl + .12f : -wr - .12f); var e0 = l[k] - r * o; Tuft( e0.x, e0.y, part, "tallgrass_a tallgrass_b rock_scatter_pile_05", false ); }   // the edge is broken up by tufts and stones
		A( -wl - .3f, -.07f ); for ( int i = 0; i <= n; i++ ) A( -wl + (wl + wr) * i / n, lift * (i == 0 || i == n ? .55f : 1) ); A( wr + .3f, -.07f );
		if ( last != null ) for ( int i = 0; i + 1 < row.Count; i++ ) { var p = new[] { last[i], last[i + 1], row[i + 1], row[i] }; var (fo, fa) = (FO, FA); Frame( 0, 0, 0 ); E( "ground", m, Vector3.Up, p, p.Select( v => new Vector2( v.x, -v.y ) / rep ).ToArray() ); (FO, FA) = (fo, fa); }
		last = row.ToArray();
	}
}
// post and rail between two points (post tops follow the line)
void Rail( string b, Vector3 a, Vector3 c, float h = 1.0f, bool endPosts = true, float every = 1.9f, bool balusters = false, float postDown = .1f )
{
	int n = Math.Max( 1, (int)MathF.Round( (c - a).WithZ( 0 ).Length / every ) ); var up = Vector3.Up;
	for ( int i = endPosts ? 0 : 1; i <= (endPosts ? n : n - 1); i++ ) { var p = Vector3.Lerp( a, c, i / (float)n ); Beam( b, WD, p - up * postDown, p + up * (h + .03f), .09f, .09f ); }
	Beam( b, WD, a + up * h, c + up * h, .12f, .05f ); Beam( b, WD, a + up * (h * .16f), c + up * (h * .16f), .05f, .08f );
	if ( !balusters ) Beam( b, WD, a + up * (h * .58f), c + up * (h * .58f), .05f, .09f );
	else { int m = (int)((c - a).WithZ( 0 ).Length / .13f); for ( int i = 1; i < m; i++ ) { var p = Vector3.Lerp( a, c, i / (float)m ); Beam( b, WD, p + up * (h * .17f), p + up * (h - .02f), .035f, .035f, null, false ); } }
}
void DeckX( string b, float x0, float x1, float y0, float y1, float z, float bw = .14f ) { int n = (int)MathF.Round( (y1 - y0) / bw ); bw = (y1 - y0) / n; for ( int i = 0; i < n; i++ ) { float y = y0 + (i + .5f) * bw, j = R( -.012f, .012f ); Beam( b, WD, new( x0 + j, y, z - .02f + R( -.0015f, .0015f ) ), new( x1 + j, y, z - .02f ), bw - .008f, .04f ); } }
void DeckY( string b, float x0, float x1, float y0, float y1, float z, float bw = .14f ) { int n = (int)MathF.Round( (x1 - x0) / bw ); bw = (x1 - x0) / n; for ( int i = 0; i < n; i++ ) { float x = x0 + (i + .5f) * bw, j = R( -.012f, .012f ); Beam( b, WD, new( x, y0 + j, z - .02f + R( -.0015f, .0015f ) ), new( x, y1 + j, z - .02f ), bw - .008f, .04f ); } }
// open-riser stair flight; a = nosing line of the floor below, dir = plan direction, first tread one riser up
void Flight( string b, Vector3 a, Vector2 dir, int risers, float rise, float going, float width, bool closed = false )
{
	var d = new Vector3( dir.x, dir.y, 0 ); var s = new Vector3( -dir.y, dir.x, 0 ); for ( int i = 1; i < risers; i++ ) { var c = a + d * ((i - .5f) * going) + Vector3.Up * (rise * i - .025f); Beam( b, WD, c - s * (width / 2), c + s * (width / 2), going + .03f, .05f ); if ( closed ) { var k = a + d * ((i - 1) * going + .02f) + Vector3.Up * (rise * (i - .5f) - .025f); Beam( b, WD, k - s * (width / 2 - .02f), k + s * (width / 2 - .02f), .02f, rise ); } }
	foreach ( int q in new[] { -1, 1 } ) Beam( b, WD, a + s * (q * (width / 2 + .025f)) + Vector3.Up * (.03f) - d * .05f, a + s * (q * (width / 2 + .025f)) + d * ((risers - 1) * going + .1f) + Vector3.Up * (rise * (risers - .45f) + .0f), .05f, .3f );
}


// beds: head at local -x of yaw 0
void DoubleBed( float x, float y, float z, float yaw ) => K3( bedTwo, x, y, z, yaw + 90 );
void SingleBed( float x, float y, float z, float yaw ) => K3( bedOne, x, y, z, yaw + 90 );

// ============================================================ 1. Corrow Lodge. Local x east, y north (to the lake), z 0 = ground floor
const float LX = 932, LY = 604.5f, FLR = 144.05f, HW = 5.2f, LEN = 12f, TAN = .84f, ZR = 8.2f, LOFT = 2.95f;
{
	Part( "Corrow Lodge" ); lampHung = "light_wagon light_wagon:grey"; lampLow = "light_flush:bronze"; lampWall = "light_wall_lantern"; bedTwo = "bed_log_double:navy"; bedOne = "bed_log_single:wool"; Frame( LX, LY, FLR ); float g = 143.5f - FLR; Vector2 E1 = new( 1, 0 ), N1 = new( 0, 1 );
	float Under( float x ) => ZR - MathF.Abs( x ) * TAN;
	// plinth and floors
	StoneBox( new( -HW - .16f, -.16f, g - .5f ), new( HW + .16f, LEN + .16f, -.03f ) );
	BoxL( "floor", FLOORW, new( -HW - .1f, -.1f, -.1f ), new( HW + .1f, LEN + .1f, 0 ) ); BoxL( "white", TILE, new( 1.16f, .16f, -.02f ), new( HW - .15f, 4.36f, .008f ), 2.6f );
	// log walls
	LogWall( new( -HW, 0 ), E1, HW * 2, 0, 13, new[] { (4.55f, 5.85f, 0, 9), (.9f, 2.1f, 3, 9), (8.0f, 8.7f, 6, 9) } );
	LogWall( new( -HW, 0 ), E1, HW * 2, 13 * CRS, 17, new[] { (4.6f, 5.8f, 2, 8) }, 0, 0, k => HW - (Under( 0 ) - .2f - (13 + k + 1) * CRS) / TAN );
	LogWall( new( HW, 0 ), N1, LEN, .135f, 13, new[] { (6.0f, 7.2f, 3, 9), (10.55f, 11.55f, 3, 9), (7.95f, 9.85f, 0, 9) } );
	LogWall( new( -HW, 0 ), N1, LEN, .135f, 13, new[] { (2.0f, 3.2f, 3, 9), (6.6f, 7.8f, 3, 9), (9.6f, 10.8f, 3, 9) } );
	foreach ( int s in new[] { -1, 1 } ) Beam( "trim", WD, new( s * HW, 0, .07f ), new( s * HW, LEN, .07f ), .26f, .15f );
	Boards( "pine", PINE, new( -HW, 0 ), E1, HW * 2, 13 * CRS - .1f, s => Under( s - HW ) - .04f, new[] { (4.6f, 5.8f, 15 * CRS, 21 * CRS) }, .05f );
	foreach ( var (a, b, k0) in new[] { (4.55f, 5.85f, 0), (.9f, 2.1f, 3), (8.0f, 8.7f, 6) } ) Casing( "trim", new( -HW, 0 ), E1, a, b, k0 * CRS, 9 * CRS, .37f, k0 > 0 );
	Casing( "trim", new( -HW, 0 ), E1, 4.6f, 5.8f, 15 * CRS, 21 * CRS, .37f, true );
	foreach ( var (a, b) in new[] { (6.0f, 7.2f), (10.55f, 11.55f) } ) { Casing( "trim", new( HW, 0 ), N1, a, b, .135f + 3 * CRS, .135f + 9 * CRS, .37f, true ); Window( new( HW, 0 ), N1, a, b, .135f + 3 * CRS, .135f + 9 * CRS ); }
	foreach ( var (a, b) in new[] { (2.0f, 3.2f), (6.6f, 7.8f), (9.6f, 10.8f) } ) { Casing( "trim", new( -HW, 0 ), N1, a, b, .135f + 3 * CRS, .135f + 9 * CRS, .37f, true ); Window( new( -HW, 0 ), N1, a, b, .135f + 3 * CRS, .135f + 9 * CRS ); }
	Window( new( -HW, 0 ), E1, .9f, 2.1f, 3 * CRS, 9 * CRS ); Window( new( -HW, 0 ), E1, 8.0f, 8.7f, 6 * CRS, 9 * CRS ); Window( new( -HW, 0 ), E1, 4.6f, 5.8f, 15 * CRS, 21 * CRS );
	Door( new( -HW, 0 ), E1, 5.2f, 0, 100, "wooden_door_01e", doorGreen, .86f, true );
	// glazed lake gable
	float gy = LEN; foreach ( float x in new[] { -4.85f, -3.05f, -1.13f, 1.13f, 3.05f, 4.85f } ) Beam( "trim", WD, new( x, gy, 0 ), new( x, gy, 3.45f ), .2f, .24f );
	Beam( "trim", WD, new( -HW - .1f, gy, 3.48f ), new( HW + .1f, gy, 3.48f ), .28f, .3f ); Beam( "trim", WD, new( -4.95f, gy, 2.52f ), new( 4.95f, gy, 2.52f ), .2f, .16f );
	foreach ( int s in new[] { -1, 1 } )
	{
		LogWall( new( s < 0 ? -4.9f : 1.2f, gy ), E1, 3.7f, 0, 2, new (float, float, int, int)[0], 0, 0 ); Beam( "trim", WD, new( s * 1.1f, gy, .59f ), new( s * 4.95f, gy, .59f ), .34f, .09f );
		foreach ( var (a, b) in new[] { (1.23f, 2.95f), (3.15f, 4.75f) } )
		{
			float lo = MathF.Min( s * a, s * b ), hi = MathF.Max( s * a, s * b ), m = (lo + hi) / 2; foreach ( int q in new[] { -1, 1 } ) { Flat( "glass", GLASS, new( 0, q, 0 ), 2, new( lo, gy + q * .004f, .63f ), new( hi, gy + q * .004f, .63f ), new( hi, gy + q * .004f, 2.44f ), new( lo, gy + q * .004f, 2.44f ) ); Flat( "glass", GLASS, new( 0, q, 0 ), 2, new( lo, gy + q * .004f, 2.6f ), new( hi, gy + q * .004f, 2.6f ), new( hi, gy + q * .004f, 3.35f ), new( lo, gy + q * .004f, 3.35f ) ); }
			Beam( "trim", WD, new( m, gy, .63f ), new( m, gy, 3.35f ), .055f, .08f, null, false ); Beam( "trim", WD, new( lo, gy, 1.85f ), new( hi, gy, 1.85f ), .07f, .045f, null, false ); foreach ( float x in new[] { lo, hi } ) Beam( "trim", WD, new( x, gy, .63f ), new( x, gy, 3.35f ), .06f, .1f, null, false );
		}
	}
	foreach ( int q in new[] { -1, 1 } ) Flat( "glass", GLASS, new( 0, q, 0 ), 2, new( -1.03f, gy + q * .004f, 2.6f ), new( 1.03f, gy + q * .004f, 2.6f ), new( 1.03f, gy + q * .004f, 3.35f ), new( -1.03f, gy + q * .004f, 3.35f ) ); Beam( "trim", WD, new( 0, gy, 2.6f ), new( 0, gy, 3.35f ), .06f, .08f, null, false );
	Hinge( Put( "wooden_door_01a", W( new( -1.03f, gy + .02f, .012f ) ), FA - 90 + 180 + 78, part, .86f, null, true, doorGreen ), -78 ); Hinge( Put( "wooden_door_01a", W( new( 1.03f, gy + .02f, .012f ) ), FA - 90 - 78, part, .86f, null, true, doorGreen ), 78 );
	Beam( "trim", WD, new( -1.05f, gy, .005f ), new( 1.05f, gy, .005f ), .24f, .03f );
	var mull = new[] { -4.4f, -3.05f, -1.55f, 0, 1.55f, 3.05f, 4.4f };
	for ( int i = 0; i + 1 < mull.Length; i++ ) { float a = mull[i], b = mull[i + 1]; foreach ( int q in new[] { -1, 1 } ) { float y = gy + q * .004f; Flat( "glass", GLASS, new( 0, q, 0 ), 2, new( a, y, 3.64f ), new( b, y, 3.64f ), new( b, y, MathF.Max( 3.65f, Under( b ) - .3f ) ), new( a, y, MathF.Max( 3.65f, Under( a ) - .3f ) ) ); } }
	foreach ( float x in mull[1..^1] ) Beam( "trim", WD, new( x, gy, 3.6f ), new( x, gy, Under( x ) - .2f ), x == 0 ? .2f : .11f, .16f ); Beam( "trim", WD, new( -2.45f, gy, 5.55f ), new( 2.45f, gy, 5.55f ), .13f, .1f );
	foreach ( int s in new[] { -1, 1 } ) Beam( "trim", WD, new( s * 5.1f, gy, Under( 5.1f ) - .24f ), new( 0, gy, Under( 0 ) - .24f ), .16f, .2f );
	// roof, trusses
	GableRoof( 0, HW + .95f, ZR, TAN, -.95f, LEN + 5.1f, SLATE, .74f, .085f, .15f );
	void Truss( float y, bool tie ) { float rr = .13f, k = .36f; Log( "log1", new( -HW - .12f, y, 3.52f ), new( HW + .12f, y, 3.52f ), .15f, 10 ); foreach ( int s in new[] { -1, 1 } ) { Log( "log0", new( s * (HW + .1f), y, Under( HW + .1f ) - k ), new( 0, y, Under( 0 ) - k ), rr, 10 ); Log( "log2", new( 0, y, 4.1f ), new( s * 2.55f, y, Under( 2.55f ) - k ), .09f, 8 ); } Log( "log1", new( 0, y, 3.6f ), new( 0, y, Under( 0 ) - k ), .13f, 10 );
		foreach ( float x in new[] { -4.75f, 0, 4.75f } ) foreach ( int q in new[] { -1, 1 } ) BoxL( "iron", IRON, new( x - .16f, y + q * .15f - .006f, 3.52f ), new( x + .16f, y + q * .15f + .006f, 3.72f ) ); }
	foreach ( float y in new[] { 5.75f, 7.35f, 10.45f, LEN + 4.1f } ) Truss( y, true ); Log( "log1", new( 0, -.9f, Under( 0 ) - .3f ), new( 0, LEN + 5.05f, Under( 0 ) - .3f ), .14f, 10 );
	foreach ( int s in new[] { -1, 1 } ) Log( "log0", new( s * HW, LEN - .3f, 3.62f ), new( s * HW, LEN + 4.95f, 3.62f ), .15f, 10 );
	// veranda
	float vy = LEN + 4.1f; StoneBox( new( -HW - .16f, LEN + .16f, g - .5f ), new( HW + .16f, vy + .3f, -.13f ), "new" ); DeckY( "deck", -HW - .3f, HW + .3f, LEN + .17f, vy + .42f, 0 ); Beam( "trim", WD, new( -HW - .28f, vy + .4f, -.12f ), new( HW + .28f, vy + .4f, -.12f ), .04f, .17f );
	foreach ( float x in new[] { -HW, -1.75f, 1.75f, HW } ) { Log( "log1", new( x, vy, 0 ), new( x, vy, 3.5f ), .15f, 12 ); Slab( new( x - .24f, vy - .24f, -.02f ), new( x + .24f, vy + .24f, .1f ) ); if ( MathF.Abs( x ) < 5 ) foreach ( int q in new[] { -1, 1 } ) Log( "log2", new( x, vy, 2.75f ), new( x + q * .75f, vy, 3.55f ), .07f, 8 ); else Log( "log2", new( x, vy, 2.75f ), new( x - MathF.Sign( x ) * .75f, vy, 3.55f ), .07f, 8 ); }
	foreach ( int s in new[] { -1, 1 } ) { Log( "log2", new( s * HW, LEN + .35f, 0 ), new( s * HW, LEN + .35f, 3.5f ), .11f, 10 ); LogRail( new( s * (HW - .1f), vy, 0 ), new( s * 1.9f, vy, 0 ) ); LogRail( new( s * HW, vy - .1f, 0 ), new( s * HW, LEN + .45f, 0 ) ); }
	void LogRail( Vector3 a, Vector3 b ) { var up = Vector3.Up; Log( "pole", a + up * .98f, b + up * .98f, .055f, 8 ); Log( "pole", a + up * .16f, b + up * .16f, .045f, 8 ); int n = (int)((b - a).Length / .15f); for ( int i = 1; i < n; i++ ) { var p = Vector3.Lerp( a, b, i / (float)n ); Log( "pole", p + up * .16f, p + up * .98f, .021f, 6, WD, 1, false ); } }
	// steps: lake side and front door
	for ( int i = 0; i < 2; i++ ) { Slab( new( -1.5f - i * .12f, vy + .4f + i * .34f, g - .4f ), new( 1.5f + i * .12f, vy + .4f + (i + 1) * .34f + .02f, -.185f * (i + 1) ) ); Slab( new( -1.35f - i * .1f, -1.55f - (i + 1) * .34f, g - .4f ), new( 1.35f + i * .1f, -1.55f - i * .34f + .02f, -.185f * (i + 1) ) ); }
	StoneBox( new( -1.35f, -1.55f, g - .4f ), new( 1.35f, -.17f, -.07f ), "sew", false ); Slab( new( -1.42f, -1.62f, -.07f ), new( 1.42f, -.1f, -.005f ) );
	// front porch hood under the south gable
	foreach ( int s in new[] { -1, 1 } ) { Log( "log1", new( s * 1.2f, -1.42f, 0 ), new( s * 1.2f, -1.42f, 2.72f ), .11f, 10 ); Log( "log0", new( s * 1.2f, -1.65f, 2.72f ), new( s * 1.2f, 0, 2.72f ), .1f, 10 ); } Log( "log0", new( -1.5f, -1.42f, 2.86f ), new( 1.5f, -1.42f, 2.86f ), .1f, 10 );
	GableRoof( 0, 1.75f, 3.86f, .56f, -1.95f, -.1f, SLATE, .6f, .07f, .1f );
	Beam( "stained", WD, new( -1.05f, -1.56f, 2.9f ), new( 1.05f, -1.56f, 2.9f ), .05f, .3f ); Text( "CORROW LODGE", W( new( 0, -1.592f, 2.9f ) ), new( 0, -1, 0 ), .17f, new Color( .95f, .88f, .70f ), 700 );
	// chimney: fireplace, breast, outside stack
	float cy = 8.9f; { float x0 = HW - .72f, x1 = HW + 1.05f;
		StoneBox( new( HW + .05f, cy - .95f, g - .5f ), new( x1, cy + .95f, 2.5f ) ); foreach ( int s in new[] { -1, 1 } ) Rubble( s < 0 ? new( x1, cy - .95f, 2.5f ) : new( x1, cy + .6f, 2.5f ), new( 0, 1, 0 ), new( .3f, 0, .95f ), .35f, .02f );
		Slab( new( HW + .05f, cy - 1.0f, 2.48f ), new( x1 + .05f, cy + 1.0f, 2.58f ) ); StoneBox( new( HW + .05f, cy - .62f, 2.5f ), new( x1 - .12f, cy + .62f, 9.15f ) ); Slab( new( HW - .06f, cy - .74f, 9.15f ), new( x1 - .01f, cy + .74f, 9.29f ) );
		foreach ( float q in new[] { -.3f, .3f } ) { Log( "stone", new( HW + .5f, cy + q, 9.28f ), new( HW + .5f, cy + q, 9.72f ), .15f, 12, CONC, .85f ); }
		foreach ( int s in new[] { -1, 1 } ) StoneBox( s < 0 ? new( x0, cy - .95f, 0 ) : new( x0, cy + .5f, 0 ), s < 0 ? new( HW + .06f, cy - .5f, .95f ) : new( HW + .06f, cy + .95f, .95f ), "nsw" );
		StoneBox( new( x0, cy - .95f, .95f ), new( HW + .06f, cy + .95f, 3.7f ), "nsw" ); Slab( new( x0 - .02f, cy - .97f, 3.7f ), new( HW + .06f, cy + .97f, 3.76f ) ); Flat( "stone", ROCK2, Vector3.Down, 1.7f, new( x0, cy - .5f, .95f ), new( HW + .06f, cy - .5f, .95f ), new( HW + .06f, cy + .5f, .95f ), new( x0, cy + .5f, .95f ) );
		Flat( "ember", ROCK2, new( -1, 0, 0 ), 1.7f, new( HW + .04f, cy - .5f, 0 ), new( HW + .04f, cy + .5f, 0 ), new( HW + .04f, cy + .5f, .95f ), new( HW + .04f, cy - .5f, .95f ) );
		Beam( "trim", WD, new( x0 - .1f, cy - 1.12f, 1.24f ), new( x0 - .1f, cy + 1.12f, 1.24f ), .28f, .14f ); Slab( new( x0 - .5f, cy - 1.05f, 0 ), new( HW + .05f, cy + 1.05f, .07f ) );
		for ( int i = 0; i < 5; i++ ) Log( i < 3 ? "ember" : "bark", new( HW - .45f + (i % 3) * .13f, cy - .3f + R( -.04f, .04f ), .2f + i / 3 * .1f ), new( HW - .42f + (i % 3) * .11f, cy + .3f, .2f + i / 3 * .1f ), .055f, 8 ); foreach ( float q in new[] { -.24f, .24f } ) { Beam( "iron", IRON, new( HW - .6f, cy + q, .13f ), new( HW - .1f, cy + q, .13f ), .025f, .025f ); Beam( "iron", IRON, new( HW - .58f, cy + q, .07f ), new( HW - .58f, cy + q, .42f ), .025f, .025f ); }
		Lamp( W( new( HW - .75f, cy, .5f ) ), 3.2f, new Color( 1f, .45f, .16f ) * 1.6f, part ); P3( "lantern", x0 - .1f, cy + .85f, 1.31f, 180, 1, null, false ); P3( S( "home/picture_frame_01", "picture_frame_01" ), x0 - .115f, cy, 2.05f, 180, 1.3f, null, false ); foreach ( int i in new[] { 0, 1, 2 } ) P3( S( "street/book_01", i == 1 ? "books_02" : "books_01" ), x0 - .1f, cy - .85f + i * .06f, 1.31f + (i == 1 ? .1f : .152f), 180, 1, null, false ); }
	// loft floor, joists, guard rails, stair
	{
		var pcs = new[] { new Vector3[] { new( -HW + .14f, .14f, 0 ), new( .2f, 5.6f, 0 ) }, new Vector3[] { new( .2f, .14f, 0 ), new( HW - .14f, 4.4f, 0 ) } };
		foreach ( var q in pcs ) { BoxL( "floor", FLOORW, new( q[0].x, q[0].y, LOFT - .035f ), new( q[1].x, q[1].y, LOFT ) ); Flat( "ceil", CEIL, Vector3.Down, 3.25f, new( q[0].x, q[0].y, LOFT - .04f ), new( q[1].x, q[0].y, LOFT - .04f ), new( q[1].x, q[1].y, LOFT - .04f ), new( q[0].x, q[1].y, LOFT - .04f ) ); }
		for ( float x = -4.6f; x < 5; x += .8f ) Log( "log2", new( x, .1f, LOFT - .14f ), new( x, x < .3f ? 5.6f : 4.4f, LOFT - .14f ), .09f, 8 ); Log( "log1", new( -HW, 5.55f, LOFT - .22f ), new( .25f, 5.55f, LOFT - .22f ), .14f, 10 ); Beam( "trim", WD, new( .24f, 4.38f, LOFT - .13f ), new( .24f, 5.62f, LOFT - .13f ), .06f, .24f ); Beam( "trim", WD, new( .2f, 4.44f, LOFT - .13f ), new( HW - .1f, 4.44f, LOFT - .13f ), .06f, .24f ); Beam( "trim", WD, new( -HW + .1f, 5.61f, LOFT - .05f ), new( .27f, 5.61f, LOFT - .05f ), .03f, .1f );
		Log( "log0", new( -1.18f, 5.5f, 0 ), new( -1.18f, 5.5f, LOFT - .3f ), .13f, 12 );
		Rail( "trim", new( -HW + .2f, 5.5f, LOFT ), new( .18f, 5.5f, LOFT ), 1.0f, true, 1.8f, true ); Rail( "trim", new( .28f, 4.32f, LOFT ), new( HW - .35f, 4.32f, LOFT ), 1.0f, true, 2f, true );
		Flight( "trim", new( 3.95f, 5.0f, 0 ), new( -1, 0 ), 16, LOFT / 16, .25f, 1.02f, true ); { var a = new Vector3( 3.9f, 5.56f, .1f ); var b = new Vector3( .3f, 5.56f, .1f + LOFT * 15 / 16 ); Rail( "trim", a, b, .95f, true, 1.9f, true ); }
	}
	// partitions
	Boards( "pine", PINE, new( -1.12f, .15f ), N1, 3.7f, 0, s => LOFT - .04f, new[] { (0f, 0f, 0f, 0f) }, .1f ); Boards( "pine", PINE, new( 1.1f, .15f ), N1, 4.25f, 0, s => LOFT - .04f, new[] { (1.1f, 2.31f, 0f, 2.42f) }, .1f ); Boards( "pine", PINE, new( 1.05f, 4.4f ), E1, 4.02f, 0, s => LOFT - .04f, new[] { (0f, 0f, 0f, 0f) }, .1f );
	Casing( "trim", new( 1.1f, .15f ), N1, 1.1f, 2.31f, 0, 2.42f, .13f, false ); Door( new( 1.1f, .15f ), N1, 1.705f, 0, 100, "wooden_door_01c", new Color( .62f, .48f, .36f ) );
	// wainscot tiling in the bathroom
	foreach ( var (n, p, q) in new[] { (new Vector3( -1, 0, 0 ), new Vector3( HW - .17f, .16f, 0 ), new Vector3( HW - .17f, 4.34f, 0 )), (new Vector3( 0, -1, 0 ), new Vector3( 1.16f, 4.335f, 0 ), new Vector3( HW - .17f, 4.335f, 0 )), (new Vector3( 0, 1, 0 ), new Vector3( 1.16f, .17f, 0 ), new Vector3( HW - .17f, .17f, 0 )) } ) { var up = Vector3.Up; Flat( "white", TILE, n, 1.6f, p, q, q + up * 1.3f, p + up * 1.3f ); Beam( "trim", WD, p + up * 1.32f + n * .01f, q + up * 1.32f + n * .01f, .05f, .05f ); }
	P3( S( "bathroom/bathtub", "bathtub_01" ), 4.1f, .72f, .01f, 0 ); P3( S( "bathroom/toilet_a", "toilet_a" ), 4.45f, 2.55f, .01f, 180 ); P3( S( "bathroom/sink", "sink_01" ), 2.9f, 4.31f, .01f, -90 ); P3( S( "bathroom/bathroomprops/towel_rail", "towel_rail" ), 5.02f, 3.6f, 1.15f, 180, 1, null, false ); P3( S( "home/radiator", "radiator" ), 1.75f, 4.27f, .01f, -90 );
	Beam( "trim", WD, new( 2.55f, 4.32f, 1.95f ), new( 3.25f, 4.32f, 1.95f ), .03f, .05f ); Beam( "trim", WD, new( 2.55f, 4.32f, 1.4f ), new( 3.25f, 4.32f, 1.4f ), .03f, .05f ); foreach ( float x in new[] { 2.53f, 3.27f } ) Beam( "trim", WD, new( x, 4.32f, 1.38f ), new( x, 4.32f, 1.97f ), .05f, .03f ); Flat( "white", GALV, new( 0, -1, 0 ), 9, new( 2.55f, 4.325f, 1.42f ), new( 3.25f, 4.325f, 1.42f ), new( 3.25f, 4.325f, 1.93f ), new( 2.55f, 4.325f, 1.93f ) );
	// kitchen
	{
		float x0 = -HW + .16f, x1 = x0 + .62f; BoxL( "trim", IRON, new( x0, .95f, 0 ), new( x1 - .06f, 4.25f, .1f ) ); BoxL( "pine", PINE, new( x0, .95f, .1f ), new( x1 - .02f, 4.25f, .86f ), 9 );
		for ( int i = 0; i < 6; i++ ) { float a = .97f + i * .545f; Boards( "green", PINE, new( x1 - .005f, a ), N1, .53f, .13f, s => .66f, new[] { (0f, 0f, 0f, 0f) }, .024f, .13f ); Beam( "green", WD, new( x1 - .005f, a, .76f ), new( x1 - .005f, a + .53f, .76f ), .024f, .15f ); Log( "iron", new( x1 + .03f, a + .2f, .76f ), new( x1 + .03f, a + .33f, .76f ), .008f, 5, IRON ); Log( "iron", new( x1 + .03f, a + (i % 2 == 0 ? .47f : .06f), .5f ), new( x1 + .03f, a + (i % 2 == 0 ? .47f : .06f), .62f ), .008f, 5, IRON ); }
		foreach ( var (a, b) in new[] { (.92f, 2.25f), (2.95f, 4.28f) } ) BoxL( "trim", CEIL, new( x0, a, .86f ), new( x1 + .03f, b, .905f ), 1.6f ); BoxL( "trim", CEIL, new( x0, 2.25f, .86f ), new( x0 + .1f, 2.95f, .905f ), 1.6f );
		BoxL( "white", CONC, new( x0 + .1f, 2.25f, .66f ), new( x1 + .05f, 2.95f, .7f ) ); foreach ( var (a, b) in new[] { (new Vector3( x0 + .1f, 2.25f, .7f ), new Vector3( x0 + .14f, 2.95f, .91f )), (new Vector3( x1 + .01f, 2.25f, .7f ), new Vector3( x1 + .05f, 2.95f, .91f )), (new Vector3( x0 + .14f, 2.25f, .7f ), new Vector3( x1 + .01f, 2.29f, .91f )), (new Vector3( x0 + .14f, 2.91f, .7f ), new Vector3( x1 + .01f, 2.95f, .91f )) } ) BoxL( "white", PAINTM, a, b, 14 );
		Log( "iron", new( x0 + .06f, 2.6f, .9f ), new( x0 + .06f, 2.6f, 1.14f ), .013f, 8, GALV ); Log( "iron", new( x0 + .06f, 2.6f, 1.14f ), new( x0 + .26f, 2.6f, 1.12f ), .011f, 8, GALV );
		P3( "old_cooker", -2.45f, .56f, .01f, 90 ); P3( "fridge", -1.62f, .52f, .01f, 90 ); P3( "toaster", x0 + .25f, 3.9f, .905f, 0, .62f ); P3( "chopping_board_01", x0 + .32f, 1.75f, .905f, 85 ); P3( "largesaucepan", -2.62f, .5f, 1.07f, 0 ); P3( "wooden_crate_02", x0 + .25f, 1.2f, .905f, 0 );
		foreach ( float z in new[] { 1.5f, 1.85f } ) { Beam( "trim", WD, new( x0 + .13f, 3.45f, z ), new( x0 + .13f, 4.75f, z ), .24f, .035f ); foreach ( float y in new[] { 3.6f, 4.6f } ) Beam( "iron", IRON, new( x0 + .22f, y, z - .02f ), new( x0 + .02f, y, z - .2f ), .02f, .02f ); }
		P3( "fryingpan", x0 + .13f, 3.7f, 1.52f, 40 ); P3( "largesaucepan", x0 + .13f, 4.1f, 1.52f, 0 ); P3( "storage_box_01", x0 + .13f, 4.5f, 1.52f, 0 ); P3( "watering_can_01", x0 + .13f, 4.0f, 1.87f, 60 ); P3( "wooden_crate_01", -3.4f, .42f, .01f, 90 );
		P3( S( "industrial/fire_extinguisher", "fire_extinguisher" ), -1.28f, 3.2f, .5f, 0 );
	}
	P3( "consumerunit", 1.03f, 3.6f, 1.6f, 180 ); P3( S( "home/umbrella_stand", "umbrella_stand" ), .88f, .42f, .01f ); for ( int i = 0; i < 5; i++ ) Log( "iron", new( -1.05f, .7f + i * .28f, 1.75f ), new( -.95f, .7f + i * .28f, 1.79f ), .012f, 6, IRON ); Beam( "trim", WD, new( -1.05f, .55f, 1.75f ), new( -1.05f, 2.0f, 1.75f ), .03f, .12f );
	// main room
	K3( "rug_border", 2.2f, 8.9f, .002f, 90 ); K3( "sofa_club:oxblood", 1.0f, 8.9f, .012f, 90 ); P3( "coffeetablea", 2.35f, 8.9f, .012f, 0 ); K3( "armchair_wing", 2.9f, 10.95f, 0, 28 ); K3( "armchair_club", 2.75f, 6.75f, 0, 150 );
	P3( S( "street/book_01", "books_01" ), 2.3f, 8.6f, .555f, 20, 1, null, false ).WorldRotation = Rotation.From( 0, 20, 90 );
	K3( "table_farmhouse:dark", -3.2f, 8.7f, 0, 90 ); foreach ( var (x, y, a) in new[] { (-3.95f, 8.3f, 0f), (-3.95f, 9.15f, 4f), (-2.45f, 8.3f, 176f), (-2.4f, 9.1f, 183f), (-3.2f, 7.45f, 92f), (-3.15f, 10.0f, -88f) } ) KitPut( "chair_ladderback", W( new( x, y, 0 ) ), FA + a + 90, part ); P3( "lantern", -3.2f, 8.75f, .76f, 30, 1, null, false );
	P3( "cabinet_a3", -4.72f, 11.3f, 0, 0 ); P3( "cabinetb", -4.75f, 6.05f, 0, 0 ); P3( S( "home/picture_frame_02", "picture_frame_02" ), -HW + .16f, 8.7f, 1.7f, 0, 1.6f, null, false ); foreach ( int i in new[] { 0, 1, 2, 3, 4 } ) P3( S( "street/book_01", i % 2 == 0 ? "books_01" : "books_02" ), -4.72f, 11.05f + i * .06f, .82f + (i % 2 == 0 ? .152f : .1f), 0, 1, null, false );
	Pendant( -3.2f, 8.7f, Under( 3.2f ) - .1f, 3.05f, 6.5f, 1.5f ); Pendant( 1.6f, 9.1f, Under( 1.6f ) - .2f, 3.6f, 7.5f, 1.7f ); Pendant( -3.3f, 2.6f, LOFT - .05f, .35f, 5.5f, 1.3f ); Pendant( 3.1f, 2.2f, LOFT - .05f, .3f, 4.8f, 1.1f ); Pendant( 0, 2.4f, LOFT - .05f, .3f, 4.5f, 1f );
	// loft
	DoubleBed( -3.0f, 2.0f, LOFT, 0 );
	SingleBed( 2.9f, 3.2f, LOFT, 180 );
	P3( "wooden_desk_01", 1.5f, .48f, LOFT, 90 ); P3( S( "home/bentwood_chair", "bentwood_chair" ), 1.5f, 1.05f, LOFT, -90 ); P3( S( "office/desk_lamp", "desk_lamp" ), 1.95f, .42f, LOFT + .87f, 60 ); P3( "cabinet_a3", -1.6f, .4f, LOFT, 90 ); Pendant( 0, 2.6f, Under( 0 ) - .45f, 2.2f, 7, 1.4f );
	// veranda furniture, services
	foreach ( var (x, a) in new[] { (-4.0f, 170f), (-2.7f, 190f), (2.5f, 174f), (3.8f, 186f) } ) K3( "chair_log:bark", x, LEN + .85f, 0, a ); K3( "table_slab", -3.35f, LEN + 1.2f, 0 ); K3( "table_slab", 3.15f, LEN + 1.25f, 0, 70 ); K3( "canoe_stand:red", 7.6f, 6.5f, g + .02f, 88 ); K3( "barrel_half", 4.75f, LEN + .7f, 0 ); Sconce( new( -HW, LEN ), E1, 3.95f, .14f, 2.95f, 6, 1.2f ); Sconce( new( -HW, LEN ), E1, 6.45f, .14f, 2.95f, 6, 1.2f ); Sconce( new( -HW, 0 ), E1, 6.45f, -.17f, 2.3f, 6, 1.1f );
	P3( "electricalmeter", -HW - .17f, .6f, 1.6f, 180 ); foreach ( float y in new[] { 4.3f, 4.75f } ) P3( S( "industrial/gas_cylinder_tall", "gas_cylinder_tall" ), -HW - .55f, y, g, 180 ); BoxL( "mortar", CONC, new( -HW - .95f, 3.95f, g - .2f ), new( -HW - .2f, 5.1f, g + .04f ) );
	Done( "Lodge" );
}

string wood = "logpile_long logpile_long:grey logpile_long:dark";
void Woodpile( Vector3 o, float len, float high = 1, float depth = .42f ) { if ( len < 1.5f ) { K3( wood.Replace( "_long", "_short" ), o.x + len / 2, o.y + depth / 2, o.z ); return; } K3( wood, o.x + (len > 2.9f ? 1.05f : len / 2), o.y + depth / 2, o.z ); if ( len > 2.9f ) K3( wood.Replace( "_long", "_short" ), o.x + 2.7f, o.y + depth / 2, o.z ); }
string postKind = "light_post_timber:black";
void LampPost( float x, float y, float yaw, float power = 1.5f ) { Frame( x, y, Ground( x, y ), yaw ); K3( postKind, 0, 0, 0, 180, 60 ); Lamp( W( new( 0, .5f, 2.6f ) ), 9, warm * power, part ); }

// ============================================================ 2a. Heron cabin: furnished A-frame. ridge along local y, front to the lake
const float AX = 952, AY = 607.5f;
{
	Part( "Heron Cabin (furnished)" ); lampHung = "light_float"; lampLow = "light_schoolhouse light_schoolhouse:green"; lampWall = "light_wall_lantern:bronze"; bedTwo = "bed_panel_double:white_sage"; wood = "logpile_long"; Frame( AX, AY, 144.0f, -7 ); float g = -.55f, hw = 3.35f, len = 7.4f, zr = 6.3f, tan = 1.72f; Vector2 E1 = new( 1, 0 ), N1 = new( 0, 1 ); float Und( float x ) => zr - MathF.Abs( x ) * tan;
	StoneBox( new( -hw - .1f, 0, g - .5f ), new( hw + .1f, len, -.12f ) ); BoxL( "floor", FLOORW, new( -hw - .05f, 0, -.12f ), new( hw + .05f, len, 0 ) );
	GableRoof( 0, 3.95f, zr, tan, -.75f, len + 1.5f, SEAM, .92f, .08f, .16f ); foreach ( int q in new[] { -1, 1 } ) Beam( "trim", WD, new( q * (hw + .02f), -.6f, -.02f ), new( q * (hw + .02f), len + 1.4f, -.02f ), .16f, .24f ); Beam( "trim", WD, new( 0, -.6f, Und( 0 ) - .3f ), new( 0, len + 1.4f, Und( 0 ) - .3f ), .12f, .22f );
	// back gable (south, entrance) and lake gable
	var back = new[] { (hw - .605f, hw + .605f, 0f, 2.42f), (hw - .5f, hw + .5f, 3.55f, 4.65f) };
	Boards( "barn", WD, new( -hw, .06f ), E1, hw * 2, -.1f, s => Und( s - hw ) - .02f, back, .12f, .17f, true, "pine" ); Casing( "trim", new( -hw, .06f ), E1, back[0].Item1, back[0].Item2, 0, 2.42f, .17f, false ); Casing( "trim", new( -hw, .06f ), E1, back[1].Item1, back[1].Item2, 3.55f, 4.65f, .17f, true ); Window( new( -hw, .06f ), E1, back[1].Item1, back[1].Item2, 3.55f, 4.65f ); Door( new( -hw, .06f ), E1, hw, 0, -100, "wooden_door_01e", new( .34f, .11f, .08f ) );
	float fy = len - .06f; var fo = new[] { (hw - 1.75f, hw - .1f, .55f, 2.35f), (hw + .1f, hw + 1.31f, 0f, 2.42f), (hw - 1.05f, hw - .06f, 2.75f, 3.8f), (hw + .06f, hw + 1.05f, 2.75f, 3.8f) };
	Boards( "barn", WD, new( hw, fy ), new( -1, 0 ), hw * 2, -.1f, s => Und( s - hw ) - .02f, fo.Select( q => (hw * 2 - q.Item2, hw * 2 - q.Item1, q.Item3, q.Item4) ).ToArray(), .12f, .17f, true, "pine" );
	for ( int i = 0; i < fo.Length; i++ ) { var q = fo[i]; Casing( "trim", new( -hw, fy ), E1, q.Item1, q.Item2, q.Item3, q.Item4, .17f, i != 1 ); if ( i == 1 ) continue; foreach ( int e in new[] { -1, 1 } ) Flat( "glass", GLASS, new( 0, e, 0 ), 2, new( q.Item1 - hw, fy + e * .004f, q.Item3 ), new( q.Item2 - hw, fy + e * .004f, q.Item3 ), new( q.Item2 - hw, fy + e * .004f, q.Item4 ), new( q.Item1 - hw, fy + e * .004f, q.Item4 ) ); float m = (q.Item1 + q.Item2) / 2 - hw; Beam( "trim", WD, new( m, fy, q.Item3 ), new( m, fy, q.Item4 ), .045f, .07f, null, false ); Beam( "trim", WD, new( q.Item1 - hw, fy, (q.Item3 + q.Item4) / 2 ), new( q.Item2 - hw, fy, (q.Item3 + q.Item4) / 2 ), .07f, .04f, null, false ); }
	Door( new( -hw, fy ), E1, hw + .705f, 0, -100, "wooden_door_01e", new( .34f, .11f, .08f ) );
	// collar ties and a knee wall of shelves
	foreach ( float y in new[] { .75f, 2.6f, 4.45f, 6.3f } ) { Beam( "trim", WD, new( -(zr - 2.75f) / tan, y, 2.75f ), new( (zr - 2.75f) / tan, y, 2.75f ), .1f, .18f ); }
	foreach ( int q in new[] { -1, 1 } ) { Boards( "pine", PINE, new( q * 2.95f, .13f ), N1, len - .26f, 0, s => 1.08f, new[] { (0f, 0f, 0f, 0f) }, .04f ); BoxL( "trim", CEIL, new( q > 0 ? 2.68f : -3.05f, .13f, 1.08f ), new( q > 0 ? 3.05f : -2.68f, len - .13f, 1.12f ), 1.6f ); }
	// deck toward the lake
	StoneBox( new( -2.9f, len + .02f, g - .5f ), new( 2.9f, len + 1.9f, -.14f ), "new", false ); DeckX( "deck", -3.0f, 3.0f, len + .01f, len + 2.05f, -.01f ); Rail( "trim", new( -2.9f, len + 1.95f, 0 ), new( .1f, len + 1.95f, 0 ), .98f ); foreach ( int q in new[] { -1, 1 } ) Rail( "trim", new( q * 2.92f, len + 1.6f, 0 ), new( q * 2.92f, len + 1.95f, 0 ), .98f );
	Rail( "trim", new( 1.5f, len + 1.95f, 0 ), new( 2.9f, len + 1.95f, 0 ), .98f ); for ( int i = 0; i < 2; i++ ) { Slab( new( .05f, len + 2.0f + i * .32f, g - .4f ), new( 1.55f, len + 2.36f + i * .32f, -.18f * (i + 1) ) ); Slab( new( -.95f, -1.15f - (i + 1) * .32f, g - .4f ), new( .95f, -1.13f - i * .32f, -.18f * (i + 1) ) ); } Slab( new( -1.0f, -1.15f, g - .4f ), new( 1.0f, .0f, -.012f ) );
	// furniture
	DoubleBed( -1.65f, 1.35f, 0, 0 ); P3( "cabinetb", -2.35f, 2.65f, 0, 0, .8f ); P3( "lantern", -2.35f, 2.65f, 1.0f, 40, 1, null, false ); P3( S( "home/wooden_table_01", "wooden_table_01" ), 1.75f, 5.3f, 0, 0 ); K3( "chair_ladderback:red", 1.72f, 4.55f, 0, 178 ); K3( "chair_ladderback:red", 1.95f, 6.15f, 0, -5 ); P3( "largesaucepan", 1.8f, 5.35f, .94f );
	K3( "armchair_lounge", -1.75f, 5.95f, 0, 55 ); K3( "rug_round", -.4f, 4.5f, .002f, 20 ); P3( "wardrobe01", 2.15f, .62f, 0, 90, .82f ); P3( S( "home/picture_frame_01", "picture_frame_01" ), 2.905f, 4.5f, .72f, 180, .8f, null, false );
	for ( int i = 0; i < 7; i++ ) P3( S( "street/book_01", i % 3 == 0 ? "books_02" : "books_01" ), -2.8f, 4.0f + i * .055f, 1.12f + (i % 3 == 0 ? .1f : .152f), 0, 1, null, false ); P3( "watering_can_01", 2.85f, 6.2f, 1.12f, 30 );
	// wood stove on a stone hearth, flue through the roof
	{ var c = new Vector3( 2.05f, 3.1f, 0 ); Slab( c + new Vector3( -.62f, -.55f, 0 ), c + new Vector3( .72f, .55f, .07f ) ); K3( "stove_potbelly", c.x, c.y, .07f, -90 ); for ( float z = 4.2f; z > 0; z -= 1 ) K3( "stove_pipe", c.x + .04f, c.y, z, 0, 0, false ); K3( "stove_pipe_cap", c.x + .04f, c.y, 5.18f, 0, 0, false ); K3( "logpile_short", c.x + .1f, c.y + .95f, 0 ); }
	// kitchenette
	BoxL( "pine", PINE, new( -2.9f, 3.25f, .08f ), new( -2.4f, 3.85f, .86f ), 9 ); BoxL( "trim", CEIL, new( -2.92f, 3.2f, .86f ), new( -2.37f, 3.9f, .9f ), 1.6f ); P3( "fryingpan", -2.62f, 3.55f, .9f, 30 );
	Pendant( .1f, 3.3f, 2.66f, .2f, 6, 1.5f ); Sconce( new( -hw, 0 ), E1, hw + .95f, -.02f, 2.3f, 5, 1f ); Sconce( new( -hw, len ), E1, hw - 1.95f, .02f, 2.3f, 5, .9f );
	Text( "HERON", W( new( 0, -.035f, 2.72f ) ), W( new( 0, -1, 0 ) ) - W( default ), .2f, new Color( .93f, .88f, .74f ) ); Done( "A-frame" );
}

// ============================================================ 2b. Osprey cabin: empty, board and batten, long low roof with porch. local x along the ridge, front (north) = +y
const float BX = 938, BY = 582;
{
	Part( "Osprey Cabin (empty)" ); lampHung = "light_dome:navy"; lampLow = "light_flush:white"; lampWall = "lantern_barn:black"; float g = -.42f, L = 8.4f, D = 5.4f, eave = 2.75f; Vector2 E1 = new( 1, 0 ), N1 = new( 0, 1 );
	Frame( BX, BY, 143.95f ); float hx = L / 2, hy = D / 2, tn = .52f, zrr = eave + .2f + hy * tn; float Und( float y ) => zrr - MathF.Abs( y ) * tn;
	StoneBox( new( -hx - .08f, -hy - .08f, g - .5f ), new( hx + .08f, hy + .08f, -.1f ) ); BoxL( "floor", CEIL, new( -hx, -hy, -.1f ), new( hx, hy, 0 ) );
	Frame( BX, BY, 143.95f, 90 ); GableRoof( 0, hy + .45f, zrr, tn, -hx - .5f, hx + .5f, CORR, .7f, .06f, .13f ); Frame( BX, BY, 143.95f );
	// walls; front wall drawn from the outside so battens face out
	var front = new[] { (3.0f, 4.21f, 0f, 2.42f), (.9f, 2.1f, .8f, 2.42f), (5.6f, 6.8f, .8f, 2.42f) }; float top0 = Und( hy ) - .02f;
	Boards( "stained", WD, new( hx, hy ), new( -1, 0 ), L, -.1f, s => top0, front, .13f, .2f, true, "pine" ); Boards( "stained", WD, new( -hx, -hy ), E1, L, -.1f, s => top0, new[] { (2.2f, 3.4f, .8f, 2.42f), (6.0f, 6.9f, 1.4f, 2.42f) }, .13f, .2f, true, "pine" );
	Boards( "stained", WD, new( hx, -hy ), N1, D, -.1f, s => Und( s - hy ) - .02f, new[] { (2.1f, 3.3f, .8f, 2.42f) }, .13f, .2f, true, "pine" ); Boards( "stained", WD, new( -hx, hy ), new( 0, -1 ), D, -.1f, s => Und( s - hy ) - .02f, new[] { (2.1f, 3.3f, .8f, 2.42f) }, .13f, .2f, true, "pine" );
	void Win( Vector2 o, Vector2 d, float a, float b, float z0, float z1 ) { Casing( "trim", o, d, a, b, z0, z1, .19f, true ); Window( o, d, a, b, z0, z1 ); }
	Win( new( hx, hy ), new( -1, 0 ), .9f, 2.1f, .8f, 2.42f ); Win( new( hx, hy ), new( -1, 0 ), 5.6f, 6.8f, .8f, 2.42f ); Win( new( -hx, -hy ), E1, 2.2f, 3.4f, .8f, 2.42f ); Win( new( -hx, -hy ), E1, 6.0f, 6.9f, 1.4f, 2.42f ); Win( new( hx, -hy ), N1, 2.1f, 3.3f, .8f, 2.42f ); Win( new( -hx, hy ), new( 0, -1 ), 2.1f, 3.3f, .8f, 2.42f );
	Casing( "trim", new( hx, hy ), new( -1, 0 ), 3.0f, 4.21f, 0, 2.42f, .19f, false ); Door( new( hx, hy ), new( -1, 0 ), 3.605f, 0, 100, "wooden_door_01e", new( .20f, .30f, .38f ), .86f, true );
	foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { Beam( "trim", WD, new( a * (hx + .08f), b * hy, -.1f ), new( a * (hx + .08f), b * hy, Und( hy ) ), .03f, .16f, new Vector3( 0, 1, 0 ) ); Beam( "trim", WD, new( a * hx, b * (hy + .08f), -.1f ), new( a * hx, b * (hy + .08f), Und( hy ) ), .16f, .03f, new Vector3( 0, 1, 0 ) ); }
	foreach ( float x in new[] { -2.1f, 0, 2.1f } ) { Beam( "trim", WD, new( x, -hy, eave ), new( x, hy, eave ), .1f, .18f ); Beam( "trim", WD, new( x, 0, eave ), new( x, 0, Und( 0 ) - .12f ), .1f, .1f ); } Beam( "trim", WD, new( -hx, 0, Und( 0 ) - .2f ), new( hx, 0, Und( 0 ) - .2f ), .08f, .2f );
	Boards( "pine", PINE, new( 1.95f, -hy + .07f ), N1, D - .14f, 0, s => Und( s + .07f - hy ) - .03f, new[] { (2.9f, 4.11f, 0f, 2.42f) }, .1f ); Casing( "trim", new( 1.95f, -hy + .07f ), N1, 2.9f, 4.11f, 0, 2.42f, .14f, false );
	// porch lean-to on the front
	float py = hy + 2.15f, pz = 2.52f; Vector3 Pr( float x, float t, float l ) => new Vector3( x, hy + .3f + t * 2.15f, 2.94f - t * .42f + l ); foreach ( float x in new[] { -hx + .1f, -1.4f, 1.4f, hx - .1f } ) { Log( "pole", new( x, py, -.1f ), new( x, py, pz - .1f ), .075f, 10 ); Beam( "trim", WD, new( x, py, 1.9f ), new( x + (x > hx - .5f ? -.5f : .5f), py, pz - .1f ), .06f, .08f ); }
	Beam( "trim", WD, new( -hx - .3f, py, pz - .06f ), new( hx + .3f, py, pz - .06f ), .1f, .16f ); for ( float x = -hx; x <= hx + .01f; x += .7f ) Beam( "trim", WD, new( x, hy, 2.93f ), Pr( x, 1.05f, -.02f ), .05f, .1f );
	{ float a = -hx - .45f, b = hx + .45f; Vector3 A = Pr( a, -.14f, .06f ), B = Pr( b, -.14f, .06f ), C = Pr( b, 1.12f, .06f ), Q = Pr( a, 1.12f, .06f ); E( "roof", CORR, Vector3.Up, new[] { A, B, C, Q }, new Vector2[] { new( 0, 0 ), new( (b - a) / 3.25f, 0 ), new( (b - a) / 3.25f, .84f ), new( 0, .84f ) } ); var dn = new Vector3( 0, 0, .03f ); E( "ceil", CEIL, Vector3.Down, new[] { A - dn, B - dn, C - dn, Q - dn }, new Vector2[] { new( 0, 0 ), new( (b - a) / 3.25f, 0 ), new( (b - a) / 3.25f, .84f ), new( 0, .84f ) } ); Beam( "trim", WD, Q - dn, C - dn, .03f, .12f ); Beam( "trim", WD, A - dn, Q - dn, .03f, .12f ); Beam( "trim", WD, B - dn, C - dn, .03f, .12f ); }
	StoneBox( new( -hx - .05f, hy + .06f, g - .5f ), new( hx + .05f, py + .1f, -.12f ), "new", false ); DeckY( "deck", -hx - .1f, hx + .1f, hy + .07f, py + .22f, 0 ); Slab( new( -.4f, py + .2f, g - .4f ), new( 1.6f, py + .58f, -.2f ) );
	Rail( "trim", new( -hx + .1f, py, 0 ), new( -.5f, py, 0 ), .95f, false ); Rail( "trim", new( 1.7f, py, 0 ), new( hx - .1f, py, 0 ), .95f, false );
	Pendant( -1f, 0, eave - .08f, .2f, 6.5f, 1.5f ); Pendant( 3.0f, 0, Und( 0 ) - .3f, 1.0f, 5, 1.2f ); Sconce( new( hx, hy ), new( -1, 0 ), 4.6f, -.08f, 2.25f, 5, 1f ); P3( "electricalmeter", hx + .08f, 1.2f, 1.6f, 0 ); P3( "consumerunit", -hx + .075f, 1.9f, 1.6f, 0 );
	Text( "OSPREY", W( new( .6f, hy + .1f, 2.68f ) ), new( 0, 1, 0 ), .16f, new Color( .93f, .88f, .74f ) ); K3( "bench_plank_rustic:grey", -2.6f, hy + .5f, 0, 180 ); K3( "oars_leaning", 3.9f, hy + .55f, 0, 180 ); Done( "Osprey" );
}

// ============================================================ 6. Site: drive, forecourt, water tank, wood shed, bins, lamps
{
	Part( "Lodge Grounds" ); wood = "logpile_long logpile_long:pine logpile_long:grey"; Frame( 0, 0, 0 );
	// one gravel surface: drive from the end of Lodge Road, opening into the forecourt
	{
		var up = new Vector2[] { new( 876.5f, 611.2f ), new( 881, 609.3f ), new( 888, 608.0f ), new( 900, 607.6f ), new( 912, 607.8f ), new( 919, 606.5f ), new( 924, 602.6f ), new( 929, 601.9f ), new( 936, 602.0f ), new( 943, 602.4f ), new( 948, 602.2f ), new( 952, 600.0f ), new( 953.6f, 596.5f ) }; var dn = new Vector2[] { new( 873.8f, 604.6f ), new( 879, 602.0f ), new( 886, 601.6f ), new( 899, 601.9f ), new( 912, 601.6f ), new( 919, 599.6f ), new( 923, 595.4f ), new( 928, 592.2f ), new( 935, 591.2f ), new( 942, 591.2f ), new( 947, 591.6f ), new( 951, 593.2f ), new( 953.4f, 595.9f ) };
		var a = Resample( up, 1 ); var b = Resample( dn, 1 ); int n = 90; Vector2 At( List<Vector2> l, float t ) { float q = t * (l.Count - 1); int i = Math.Min( (int)q, l.Count - 2 ); return Vector2.Lerp( l[i], l[i + 1], q - i ); }
		Vector3 V( int i, int j ) { var A = At( a, i / (float)n ); var B = At( b, i / (float)n ); var d = (B - A).Normal; float jit = MathF.Sin( i * 1.7f ) * .12f + MathF.Sin( i * .61f ) * .18f; Vector2 q = j == 0 ? A - d * (.35f + jit) : j == 9 ? B + d * (.35f + jit) : Vector2.Lerp( A - d * jit, B + d * jit, (j - 1) / 7f ); return new( q.x, q.y, Ground( q.x, q.y ) + (j is 0 or 9 ? -.06f : j is 1 or 8 ? .035f : .055f) ); }
		for ( int i = 0; i < n; i++ ) for ( int j = 0; j < 9; j++ ) { var q = new[] { V( i, j ), V( i + 1, j ), V( i + 1, j + 1 ), V( i, j + 1 ) }; E( "ground", GRAVEL, Vector3.Up, q, q.Select( v => new Vector2( v.x, -v.y ) / 3.25f ).ToArray() ); }
	}
	// parking stops, lodge path, sign
	for ( int i = 0; i < 4; i++ ) { float x = 925.6f + i * 3.1f; K3( i % 2 == 0 ? "log_kerb" : "log_kerb:grey", x + 1.1f, 592.65f, 143.5f, R( -2, 2 ) ); }
	Trail( GRAVEL, new Vector2[] { new( 943.0f, 602.2f ), new( 942.6f, 608 ), new( 942.4f, 615 ), new( 943.5f, 621.5f ), new( 946.5f, 628 ), new( 949.4f, 634 ), new( 951.2f, 638.6f ) }, 1.5f ); Trail( GRAVEL, new Vector2[] { new( 932, 623.4f ), new( 936, 624.6f ), new( 943.6f, 623.6f ) }, 1.4f, .042f ); Trail( GRAVEL, new Vector2[] { new( 951.8f, 605.9f ), new( 951.3f, 603.6f ), new( 950.6f, 601.2f ) }, 1.5f, .042f ); Trail( GRAVEL, new Vector2[] { new( 938.6f, 587.7f ), new( 938.5f, 590.2f ), new( 938.4f, 592.4f ) }, 1.4f, .042f );
	Sign( 885.5f, 611.8f, 143.5f, -62, new[] { "CORROW LAKESIDE", "Lodge  -  Cabins  -  Jetty", "Lookout trail  -  Campsite" }, 2.7f, .17f, true );
	Sign( 945.6f, 603.8f, 143.5f, 0, new[] { "TO THE LAKE", "Steep steps. Hold the rail." }, 1.5f, .1f );
	// stave water tank on a braced stand
	{
		Frame( 955.4f, 587.2f, 143.45f, 12 ); K3( "water_tank_stave", 0, 0, 0 );
	}
	// wood shed beside the lodge drive
	{
		Frame( 919.0f, 612.6f, 143.5f, 0 ); foreach ( float x in new[] { -1.9f, 0, 1.9f } ) { Log( "pole", new( x, -.55f, -.5f ), new( x, -.55f, 2.25f ), .07f, 8 ); Log( "pole", new( x, .55f, -.5f ), new( x, .55f, 1.85f ), .07f, 8 ); Beam( "trim", WD, new( x, -.95f, 2.38f ), new( x, .95f, 1.7f + .1f ), .07f, .1f ); } foreach ( var (y, z) in new[] { (-.55f, 2.12f), (.55f, 1.78f) } ) Beam( "trim", WD, new( -2.2f, y, z ), new( 2.2f, y, z ), .06f, .12f );
		Boards( "trim", WD, new( 2.0f, .63f ), new( -1, 0 ), 4f, .05f, s => 1.75f, new[] { (0f, 0f, 0f, 0f) }, .03f, .15f ); { var A = new Vector3( -2.3f, -1.0f, 2.47f ); var B = new Vector3( 2.3f, -1.0f, 2.47f ); var C = new Vector3( 2.3f, 1.0f, 1.85f ); var Q = new Vector3( -2.3f, 1.0f, 1.85f ); E( "roof", CORR, Vector3.Up, new[] { A, B, C, Q }, new Vector2[] { new( 0, 0 ), new( 1.4f, 0 ), new( 1.4f, .64f ), new( 0, .64f ) } ); var d = Vector3.Up * .025f; E( "ceil", CEIL, Vector3.Down, new[] { A - d, B - d, C - d, Q - d }, new Vector2[] { new( 0, 0 ), new( 1.4f, 0 ), new( 1.4f, .64f ), new( 0, .64f ) } ); }
		foreach ( float y in new[] { -.3f, .3f } ) Log( "pole", new( -1.85f, y, .06f ), new( 1.85f, y, .06f ), .06f, 8 ); Woodpile( new( -1.8f, -.42f, .12f ), 1.72f, 1.5f ); Woodpile( new( .1f, -.42f, .12f ), 1.72f, 1.15f ); 
		K3( "axe_stump", -.6f, -2.1f, 0, 20 ); K3( "logpile_heap", .7f, -2.5f, 0 ); K3( "wheelbarrow_garden:rust", 2.1f, -1.9f, 0, 25 );
	}
	Frame( 0, 0, 143.5f ); StoneBox( new( 944.6f, 588.6f, -.4f ), new( 948.4f, 588.8f, 1.1f ), "nsew", false ); K3( "bin_bearproof", 945.6f, 589.35f, .06f, 180 ); K3( "bin_bearproof:rust", 947.1f, 589.35f, .06f, 178 ); BoxL( "mortar", CONC, new( 944.6f, 588.8f, -.3f ), new( 948.4f, 590.6f, .06f ) ); K3( "bin_bearproof:grey", 924.4f, 605.0f, .02f, 0 ); K3( "picnic_long:dark", 926.3f, 626.4f, Ground( 926.3f, 626.4f ) - 143.5f, 12 );
	LampPost( 922.4f, 604.2f, 180 ); LampPost( 944.8f, 606.0f, -90 ); LampPost( 896.5f, 609.0f, 180 ); Done( "Grounds" );
}

// ============================================================ 4. Lake stair, jetty, rowing boat, water volume
const float WATERZ = 124f, DECKZ = 124.85f;
{
	Part( "Lake Stair" ); Frame( 0, 0, 0 ); const float xl = 951.2f, run = 11 * .28f, w = 1.25f; const int FL = 8, RI = 12; float xr = xl + run + .02f, z0 = Ground( xl, 638.4f ) + .12f, rise = (z0 - DECKZ) / (FL * RI);
	float yk = 640.2f; var ys = new float[FL]; for ( int k = 0; k < FL; k++ ) { float zlow = z0 - (k + 1) * RI * rise, xlow = k % 2 == 0 ? xr : xl; float y = k == 0 ? 641.2f : ys[k - 1] + 1.45f; while ( y < 662 && MathF.Max( Ground( xlow, y - .6f ), Ground( (xl + xr) / 2, y - .6f ) - RI * rise / 2 ) > zlow - .28f ) y += .05f; ys[k] = y; }
	void Post( float x, float y, float top ) { float g = Ground( x, y ); Beam( "trim", WD, new( x, y, MathF.Min( g, WATERZ + 2 ) - .7f ), new( x, y, top ), .13f, .13f ); if ( top - g > .5f && g > WATERZ - .3f ) BoxL( "mortar", CONC, new( x - .17f, y - .17f, g - .5f ), new( x + .17f, y + .17f, g + .06f ) ); }
	void Platform( float x0, float x1, float y0, float y1, float z ) { DeckX( "deck", x0, x1, y0, y1, z ); foreach ( float y in new[] { y0 + .06f, y1 - .06f } ) Beam( "trim", WD, new( x0, y, z - .13f ), new( x1, y, z - .13f ), .06f, .18f ); foreach ( float x in new[] { x0 + .03f, x1 - .03f } ) Beam( "trim", WD, new( x, y0, z - .13f ), new( x, y1, z - .13f ), .06f, .18f ); }
	const float lw = 1.35f;
	// top platform
	Platform( xl - lw, xl, 638.2f, ys[0] + w / 2 + .05f, z0 ); Rail( "trim", new( xl - lw + .05f, 638.3f, z0 ), new( xl - lw + .05f, ys[0] + w / 2, z0 ) ); Rail( "trim", new( xl - lw + .05f, ys[0] + w / 2, z0 ), new( xl, ys[0] + w / 2, z0 ), 1, false ); Rail( "trim", new( xl - .05f, 638.3f, z0 ), new( xl - .05f, ys[0] - w / 2 - .08f, z0 ) );
	foreach ( float x in new[] { xl - lw + .05f, xl - .05f } ) foreach ( float y in new[] { 640.2f, ys[0] + w / 2 } ) Post( x, y, z0 - .1f );
	for ( int k = 0; k < FL; k++ )
	{
		bool right = k % 2 == 0; float z = z0 - k * RI * rise, zb = z - RI * rise, y = ys[k], xs = right ? xl : xr, xe = right ? xr : xl; var dir = new Vector2( right ? -1 : 1, 0 );   // flight is built from its foot upwards
		Flight( "trim", new( xe, y, zb ), dir, RI, rise, .28f, w ); foreach ( int q in new[] { -1, 1 } ) Rail( "trim", new( xe, y + q * (w / 2 + .1f), zb + .12f ), new( xs, y + q * (w / 2 + .1f), z + .02f ), .98f, true, 1.7f );
		float y1 = k + 1 < FL ? ys[k + 1] : y + 2.4f, a = right ? xe : xe - lw, b = right ? xe + lw : xe, ox = right ? b - .05f : a + .05f, yy0 = y - w / 2 - .06f, yy1 = y1 + w / 2 + .06f;
		if ( k + 1 < FL ) { Platform( a, b, yy0, yy1, zb ); Rail( "trim", new( ox, yy0 + .05f, zb ), new( ox, yy1 - .05f, zb ) ); Rail( "trim", new( ox, yy0 + .05f, zb ), new( xe, yy0 + .05f, zb ), 1, false ); Rail( "trim", new( ox, yy1 - .05f, zb ), new( xe, yy1 - .05f, zb ), 1, false ); if ( y1 - y > w + .5f ) Rail( "trim", new( xe, y + w / 2 + .12f, zb ), new( xe, y1 - w / 2 - .12f, zb ), 1, false );
			foreach ( float x in new[] { a + .05f, b - .05f } ) foreach ( float yq in new[] { yy0 + .08f, yy1 - .08f } ) Post( x, yq, zb - .1f ); }
		cancellationToken.ThrowIfCancellationRequested();
	}
	Done( "Stair" );

	// jetty: starts at the foot of the last flight
	Part( "Jetty" ); float jx = xl - .95f, jy = ys[FL - 1] - w / 2 - .06f, je = 684f, jw = 1.9f; DeckX( "deck", jx - jw / 2, jx + jw / 2, jy, je - 5, DECKZ, .145f ); DeckX( "deck", jx - 3.6f, jx + 3.6f, je - 5, je, DECKZ, .145f );
	void Pile( float x, float y, float top ) { Log( "pole", new( x, y, Ground( x, y ) - 1.2f ), new( x, y, top ), .115f, 10, WD, .92f ); }
	for ( float y = jy + .3f; y < je - 5; y += 2.6f ) { foreach ( int q in new[] { -1, 1 } ) Pile( jx + q * (jw / 2 + .02f), y, DECKZ + ((int)((y - jy) / 2.6f) % 3 == 1 ? .75f : -.02f) ); Beam( "trim", WD, new( jx - jw / 2 - .15f, y + .15f, DECKZ - .27f ), new( jx + jw / 2 + .15f, y + .15f, DECKZ - .27f ), .1f, .2f ); if ( Ground( jx, y ) < 121.5f ) foreach ( int q in new[] { -1, 1 } ) Beam( "trim", WD, new( jx - q * jw / 2, y + .2f, DECKZ - .35f ), new( jx + q * jw / 2, y + .2f, DECKZ - 2.3f ), .06f, .14f ); }
	foreach ( float x in new[] { jx - jw / 2 + .12f, jx, jx + jw / 2 - .12f } ) Beam( "trim", WD, new( x, jy, DECKZ - .11f ), new( x, je - 5, DECKZ - .11f ), .08f, .14f );
	foreach ( float x in new[] { -3.5f, -1.2f, 1.2f, 3.5f } ) { foreach ( float y in new[] { je - 4.8f, je - 2.5f, je - .15f } ) Pile( jx + x, y, DECKZ + (MathF.Abs( x ) > 3 && y != je - 2.5f ? .8f : -.04f) ); Beam( "trim", WD, new( jx + x, je - 5, DECKZ - .13f ), new( jx + x, je, DECKZ - .13f ), .09f, .18f ); } foreach ( float y in new[] { je - 4.95f, je - 2.5f, je - .05f } ) Beam( "trim", WD, new( jx - 3.6f, y, DECKZ - .27f ), new( jx + 3.6f, y, DECKZ - .27f ), .08f, .2f );
	// foot of the stair to deck: guard on the outer corner, rope posts on the head
	Rail( "trim", new( jx - jw / 2 + .05f, jy + .05f, DECKZ ), new( jx - jw / 2 + .05f, jy + 2.6f, DECKZ ) ); Rail( "trim", new( jx - jw / 2 + .05f, jy + .05f, DECKZ ), new( jx + jw / 2 - .05f, jy + .05f, DECKZ ), 1, false );
	void Rope( Vector3 a, Vector3 b, float sag ) { Vector3 q = a; for ( int i = 1; i <= 8; i++ ) { float u = i / 8f; var c = Vector3.Lerp( a, b, u ) - Vector3.Up * (sag * 4 * u * (1 - u)); Log( "canvas", q, c, .013f, 5, RUG, 1, false ); q = c; } } foreach ( int q in new[] { -1, 1 } ) Rope( new( jx + q * 3.5f, je - 4.8f, DECKZ + .7f ), new( jx + q * 3.5f, je - .15f, DECKZ + .7f ), .22f );
	K3( "bench_log_split:grey", jx - 1.9f, je - 1.0f, DECKZ, 0 ); K3( "crate_slat:grey", jx - 3.0f, je - 3.9f, DECKZ, 15 ); K3( "rope_coil_old", jx + 2.6f, je - 4.4f, DECKZ ); K3( "rod_rack", jx - 3.2f, je - 4.65f, DECKZ, 180 );
	// lantern post
	{ float x = jx + 3.5f, y = je - 2.5f; Log( "pole", new( x, y, Ground( x, y ) - 1 ), new( x, y, DECKZ + 2.6f ), .1f, 10, WD, .85f ); Beam( "trim", WD, new( x + .06f, y, DECKZ + 2.45f ), new( x - .55f, y, DECKZ + 2.45f ), .06f, .08f ); P3( "lantern", x - .47f, y, DECKZ + 1.93f, 40, 1.15f, null, false ); Lamp( new( x - .47f, y, DECKZ + 1.75f ), 8, warm * 1.4f, part ); }
	// swim ladder on the west side of the head, climbable
	{ float x = jx - 3.68f, y = je - 2.0f; foreach ( float q in new[] { -.24f, .24f } ) Log( "iron", new( x, y + q, WATERZ - 1.6f ), new( x, y + q, DECKZ + .85f ), .02f, 8, GALV ); for ( float z = WATERZ - 1.5f; z < DECKZ; z += .28f ) Log( "iron", new( x, y - .24f, z ), new( x, y + .24f, z ), .016f, 6, GALV ); foreach ( float q in new[] { -.24f, .24f } ) Log( "iron", new( x, y + q, DECKZ + .85f ), new( x + .32f, y + q, DECKZ + .02f ), .02f, 8, GALV );
		var g = new GameObject( true, "Ladder climb volume" ); g.Parent = part; g.WorldPosition = new Vector3( x - .1f, y, (WATERZ - 1.6f + DECKZ + .5f) / 2 ) * U; g.WorldRotation = Rotation.FromYaw( 0 ); g.Tags.Add( "ladder" ); var c = g.Components.Create<BoxCollider>(); c.Scale = new Vector3( .3f, .5f, DECKZ + .5f - WATERZ + 1.6f ) * U; c.IsTrigger = true; c.Static = true; }
	foreach ( var (x, y) in new[] { (jx + 1.05f - .12f, jy + 9f), (jx + 3.45f, je - 3.6f) } ) { Log( "iron", new( x, y, DECKZ ), new( x, y, DECKZ + .1f ), .03f, 8, GALV ); Log( "iron", new( x, y - .13f, DECKZ + .11f ), new( x, y + .13f, DECKZ + .11f ), .025f, 8, GALV ); }
	Done( "Jetty" );
	// rowing boat
	{
		Frame( jx + 2.05f, jy + 10.5f, WATERZ - .20f, 84 ); K3( "boat_rowing_clinker", 0, 0, 0, 90 );
		var bow = W( new( 1.80f, 0, .66f ) ); Frame( 0, 0, 0 ); Rope( bow, new( jx + .93f, jy + 9f + 3.6f, DECKZ + .0f ), .25f ); Done( "Boat" );
	}
	// Swimming and buoyancy come from the WaterBody in roads.cs.
}

// ============================================================ 5a. Corrow Pass overlook lay-by
{
	Part( "Corrow Overlook" ); Frame( 0, 0, 0 );
	using var rd = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) );
	var pass = rd.RootElement.EnumerateArray().First( q => q.GetProperty( "id" ).GetString() == "pass" ).GetProperty( "pts" ).EnumerateArray().Select( q => q.EnumerateArray().Select( v => v.GetSingle() ).ToArray() ).Select( v => (p: new Vector3( v[0], v[1], v[2] ), n: new Vector2( -v[4], v[3] )) ).ToArray();
	// j counts road samples (2 m) from k0. A gravel terrace runs behind the guardrail, then the paved lay-by where the rail stops; it ends before the natural hump.
	int k0 = Enumerable.Range( 0, pass.Length ).First( q => pass[q].p.x > 822 ) - 8; const float half = 4f, PAVE = 8f, END = 13.2f;
	Vector3 At( float i, float off, float up = 0 ) { i += k0; int a = (int)i; var u = pass[a]; var v = pass[Math.Min( a + 1, pass.Length - 1 )]; float f = i - a; var q = Vector3.Lerp( u.p, v.p, f ); var n = Vector2.Lerp( u.n, v.n, f ); return new( q.x + n.x * off, q.y + n.y * off, q.z + up ); }
	float Outer( float j ) => j < 1.2f ? 7.4f + 2.4f * j / 1.2f : j < 11.2f ? 9.8f : 9.8f - 4.4f * (j - 11.2f) / (END - 11.2f);
	void Pave( string m, float j0, float j1, float inner, float rep ) { int n = (int)MathF.Ceiling( (j1 - j0) * 4 ); for ( int i = 0; i < n; i++ ) { float a = j0 + (j1 - j0) * i / n, b = j0 + (j1 - j0) * (i + 1) / n; for ( int c = 0; c < 6; c++ ) { Vector3 V( float t, int q ) => At( t, inner + (Outer( t ) - inner) * q / 6f, (q == 0 && inner < 5 ? -.004f : .035f) - .008f * q ); var q4 = new[] { V( a, c ), V( b, c ), V( b, c + 1 ), V( a, c + 1 ) }; E( "ground", m, Vector3.Up, q4, q4.Select( v => new Vector2( v.x, -v.y ) / rep ).ToArray() ); } } }
	Pave( GRAVEL, 0, PAVE, 5.75f, 3.25f ); Pave( ASPH, PAVE, END, half - .12f, 4 );
	{ float at = 0; while ( at < PAVE - .01f ) { float e = MathF.Min( at + 1, PAVE ); Beam( "trim", WD, At( at, 5.72f, -.08f ), At( e, 5.72f, -.08f ), .1f, .3f ); at = e; } }
	for ( int i = 0; i < 3; i++ ) { float j = 8.25f + i * 1.45f; var a = At( j, half + 1.2f, .035f ); var b = At( j + .25f, MathF.Min( half + 5.4f, Outer( j + .25f ) - .1f ), .012f ); var d = (b - a).Normal; var w = new Vector3( -d.y, d.x, 0 ) * .05f; E( "cream", PAINTM, Vector3.Up, new[] { a - w, a + w, b + w, b - w }, new Vector2[] { new( .4f, .4f ), new( .42f, .4f ), new( .42f, .6f ), new( .4f, .6f ) } ); }
	// rubble retaining wall with a capped parapet along the outer edge
	void Wall( Vector3 a, Vector3 b )
	{
		var u = (b - a).WithZ( 0 ).Normal; var n = new Vector3( -u.y, u.x, 0 ); float len = (b - a).WithZ( 0 ).Length, lo = MathF.Min( MathF.Min( Ground( a.x + n.x, a.y + n.y ), Ground( b.x + n.x, b.y + n.y ) ) - .6f, a.z - .4f ), top = MathF.Max( a.z, b.z ) + .72f; var ob = b + n * .42f;
		Rubble( new( ob.x, ob.y, lo ), -u, n, len, top - lo, 1.15f ); Rubble( new( a.x, a.y, a.z - .35f ), u, -n, len, top - a.z + .35f ); var m = n * .21f; Beam( "stone", ROCK2, (a + m).WithZ( top + .05f ) - u * .06f, (b + m).WithZ( top + .05f ) + u * .06f, .56f, .1f );
		Rubble( new( a.x + n.x * .42f, a.y + n.y * .42f, lo ), -n, -u, .42f, top - lo ); Rubble( new( b.x, b.y, lo ), n, u, .42f, top - lo );
	}
	Wall( At( 0, 5.75f, -.05f ), At( 0, 7.5f, -.05f ) ); for ( float j = 0; j < END - .05f; ) { float e = j < 1.1f ? 1.2f : MathF.Min( j + 1, j < 11.1f ? 11.2f : END ); Wall( At( j, Outer( j ) - .08f, -.05f ), At( e, Outer( e ) - .08f, -.05f ) ); j = e; }
	{
		var n = pass[k0 + 5].n; float yaw = MathF.Atan2( n.y, n.x ) * 57.29578f; foreach ( float j in new[] { 2.3f, 6.2f } ) { var c = At( j, 7.0f, .03f ); P3( S( "park/timber_park_bench", "timber_park_bench" ), c.x, c.y, c.z, yaw ); } var b = At( 7.5f, 6.4f, .03f ); P3( S( "park/park_bin", "park_bin" ), b.x, b.y, b.z, yaw );
		var i1 = At( 4.25f, 9.2f, .03f ); Sign( i1.x, i1.y, i1.z, yaw - 90, new[] { "CORROW LAKE", "Glacial lake, 12 m deep", "Water level 124 m" }, 1.25f, .1f, false, .62f );
		var s1 = At( -3.0f, 6.6f ); Sign( s1.x, s1.y, Ground( s1.x, s1.y ), MathF.Atan2( pass[k0].n.y, pass[k0].n.x ) * 57.29578f - 180 + 12, new[] { "SCENIC OVERLOOK", "Lookout trail 180 m" }, 1.9f, .15f, true, 1.9f );
	}
	Done( "Overlook" );
}

// ============================================================ 5b. Trails with markers
var lookTrail = new Vector2[] { new( 838.6f, 630.4f ), new( 834, 634.5f ), new( 829.5f, 640.5f ), new( 823, 651 ), new( 816, 661 ), new( 807, 671 ), new( 798, 680 ), new( 790, 689 ), new( 783, 697 ), new( 778.5f, 708 ), new( 775, 719 ), new( 770.5f, 733 ), new( 767, 745 ), new( 764, 758 ), new( 763.6f, 770 ), new( 765.2f, 777.5f ) };
var campTrail = new Vector2[] { new( 949.6f, 633.4f ), new( 955, 629.6f ), new( 962, 625.5f ), new( 970, 622.6f ), new( 978, 621.5f ) };
{
	Part( "Trails" ); Trail( DIRT, lookTrail, 1.25f, .1f ); Trail( DIRT, campTrail, 1.2f, .08f );
	foreach ( var (i, t) in new[] { (1, "LOOKOUT"), (5, null), (9, "LOOKOUT"), (12, null) } ) { var a = lookTrail[i]; var d = (lookTrail[i + 1] - a).Normal; var q = a + new Vector2( d.y, -d.x ) * 1.35f; Marker( q.x, q.y, MathF.Atan2( d.y, d.x ) * 57.29578f - 90 + (t is null ? 0 : -25), t ); }
	Marker( 953.0f, 633.0f, -40, "CAMP" ); Marker( 966.5f, 625.6f, 0, null ); Marker( 947.2f, 632.6f, 25, "JETTY" ); Done( "Trails" );
}

// ============================================================ 5c. Campsite
{
	const float CX = 985.5f, CY = 621f; Part( "Campsite" ); Frame( 0, 0, 0 );
	{ const int n = 26; Vector3 V( int i, float r, float up ) { float a = i % n * 6.28318f / n, k = 1 + .1f * MathF.Sin( a * 3 + 1 ) + .06f * MathF.Sin( a * 7 ); float x = CX + MathF.Cos( a ) * r * k, y = CY + MathF.Sin( a ) * r * k * .85f; return new( x, y, Ground( x, y ) + up ); }
		var rs = new[] { .02f, 1.2f, 2.4f, 3.6f, 4.6f, 5.0f }; for ( int j = 0; j + 1 < rs.Length; j++ ) for ( int i = 0; i < n; i++ ) { var p = new[] { V( i, rs[j], j >= 4 ? .03f : .055f ), V( i + 1, rs[j], j >= 4 ? .03f : .055f ), V( i + 1, rs[j + 1], j == 4 ? -.07f : j == 3 ? .03f : .055f ), V( i, rs[j + 1], j == 4 ? -.07f : j == 3 ? .03f : .055f ) }; E( "ground", DIRT, Vector3.Up, p, p.Select( v => new Vector2( v.x, -v.y ) / 3.25f ).ToArray() ); } }
	Frame( CX, CY, Ground( CX, CY ) + .05f );
	// fire ring
	K3( "fire_ring", 0, 0, 0 ); K3( "cook_tripod", 0, 0, 0, 15 ); Lamp( W( new( 0, 0, .55f ) ), 7, new Color( 1f, .48f, .18f ) * 1.6f, part );
	foreach ( var (a, kind) in new[] { (20f, "bench_log_whole"), (145f, "bench_log_split"), (262f, "bench_log_whole:grey") } ) { float q = a * MathF.PI / 180, x = MathF.Cos( q ) * 2, y = MathF.Sin( q ) * 2; K3( kind, x, y, Ground( CX + x, CY + y ) - FO.z + .02f, a - 90 ); }
	// two tents, open towards the fire: one lived in, one just pitched
	void Pitch( string tent, float x, float y, float yaw, string bag, string pack )
	{
		var (fo, fa) = (FO, FA); var o = W( new( x, y, 0 ) ); Frame( o.x, o.y, Ground( o.x, o.y ) + .04f, yaw ); K3( tent, 0, 0, 0 ); K3( bag, -.42f, .15f, .02f, 3 ); K3( pack, .55f, .55f, .02f, -20 ); (FO, FA) = (fo, fa);
	}
	Pitch( "tent_ridge", -3.6f, 3.3f, 48, "sleeping_bag:red", "rucksack_canvas" ); Pitch( "tent_dome:navy", 3.9f, 3.0f, -52, "sleeping_bag:turq", "rucksack:sand" ); { var o = W( new( -3.0f, 1.9f, 0 ) ); P3( "lantern", -3.0f, 1.9f, Ground( o.x, o.y ) - FO.z, 0, .8f, null, false ); }
	K3( "chair_camp", 1.4f, 2.35f, .02f, 330 ); K3( "camp_cooler_steel:sky", 2.3f, 1.9f, .03f, 40 ); K3( "cook_set", -1.9f, -.75f, .03f, 50 ); K3( "stool_camp", -1.35f, 1.9f, .02f );
	Frame( CX, CY, 0 ); float Gz( float x, float y ) => Ground( CX + x, CY + y ); K3( "picnic_long", 4.4f, -2.8f, Gz( 4.4f, -2.8f ) + .02f, 28 ); K3( "bin_bearproof", -4.6f, -2.4f, Gz( -4.6f, -2.4f ), 100 ); K3( "logpile_long:dark", -2.4f, -4.4f, Gz( -2.4f, -4.4f ), 180 );
	K3( "axe_stump:red", -.6f, -4.2f, Gz( -.6f, -4.2f ), 200 ); Sign( CX - 5.6f, CY + .6f, Gz( -5.6f, .6f ), -78, new[] { "HERON POINT CAMP", "Fires in the ring only" }, 1.6f, .11f );
	LampPost( CX - 5.3f, CY - 1.4f, -60, 1.1f ); Done( "Camp" );
}

// ============================================================ 5d. Fire lookout tower, 15 m to the deck, dogleg stair inside the legs
{
	const float TX = 768, TY = 787, H = 15; float gmax = new[] { -4.4f, 4.4f }.SelectMany( a => new[] { -4.4f, 4.4f }.Select( b => Ground( TX + a, TY + b ) ) ).Append( Ground( TX, TY ) ).Max();
	Part( "Corrow Fire Lookout" ); lampHung = "light_globe:black"; lampLow = "light_flush"; bedOne = "bed_camp"; Frame( TX, TY, gmax + .12f ); float Gr( float x, float y ) => Ground( TX + x, TY + y ) - gmax - .12f; float HF( float z ) => 4.5f - 1.15f * z / H; Vector3 Leg( int a, int b, float z ) => new( a * HF( z ), b * HF( z ), z );
	foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { Beam( "stained", WD, Leg( a, b, Gr( a * 4.5f, b * 4.5f ) - .1f ), Leg( a, b, H - .3f ), .3f, .3f, new Vector3( 0, 1, 0 ) ); float g = Gr( a * 4.5f, b * 4.5f ); BoxL( "mortar", CONC, new( a * 4.52f - .42f, b * 4.52f - .42f, g - 1.0f ), new( a * 4.52f + .42f, b * 4.52f + .42f, g + .32f ) ); BoxL( "iron", GALV, new( a * 4.5f - .2f, b * 4.5f - .2f, g + .32f ), new( a * 4.5f + .2f, b * 4.5f + .2f, g + .36f ) ); }
	float[] lv = { .5f, 3.9f, 7.3f, 10.8f, H - .42f };
	for ( int i = 0; i < lv.Length; i++ ) for ( int f = 0; f < 4; f++ )
	{
		Vector3 C( int e, float z ) { float h = HF( z ); return f switch { 0 => new( e * h, -h, z ), 1 => new( h, e * h, z ), 2 => new( -e * h, h, z ), _ => new( -h, -e * h, z ) }; } var n = f switch { 0 => new Vector3( 0, -1, 0 ), 1 => new( 1, 0, 0 ), 2 => new( 0, 1, 0 ), _ => new( -1, 0, 0 ) };
		if ( i > 0 ) Beam( "stained", WD, C( -1, lv[i] ), C( 1, lv[i] ), .16f, .24f ); if ( i + 1 < lv.Length && !(f == 3 && i == 0) ) { Beam( "stained", WD, C( -1, lv[i] ) + n * .11f, C( 1, lv[i + 1] ) + n * .11f, .08f, .2f, null ); Beam( "stained", WD, C( 1, lv[i] ) + n * .19f, C( -1, lv[i + 1] ) + n * .19f, .08f, .2f, null ); var m = (C( -1, lv[i] ) + C( 1, lv[i + 1] )) / 2; BoxL( "iron", IRON, m + n * .15f - new Vector3( .12f, .12f, .12f ), m + n * .15f + new Vector3( .12f, .12f, .12f ) ); }
	}
	// stair core: x -2.15..2.15, lanes A y -3.0..-2.0 and B y -1.9..-.9
	const float RS = .1875f, GO = .28f, X0 = .98f, LX2 = 2.1f, yA = -2.45f, yB = -1.35f; const float SW = .98f; float ym = -1.9f;
	foreach ( float x in new[] { -LX2, -X0, X0, LX2 } ) foreach ( float y in new[] { -3.02f, -.78f } ) { bool west = x < 0; Beam( "trim", WD, new( x, y, Gr( x, y ) - .5f ), new( x, y, H - .25f ), .13f, .13f ); }
	for ( int j = 0; j < 10; j++ )
	{
		float z = j * 1.5f; bool A = j % 2 == 0; float y = A ? yA : yB; int d = A ? 1 : -1; Flight( "deck", new( -d * X0, y, z ), new( d, 0 ), 8, RS, GO, SW ); foreach ( int q in new[] { -1, 1 } ) Rail( "trim", new( -d * X0, y + q * .52f, z + .12f ), new( d * X0, y + q * .52f, z + 1.5f ), .95f, false, 3f );
		if ( j < 9 ) { float zl = z + 1.5f, a = d > 0 ? X0 : -LX2, b = d > 0 ? LX2 : -X0; DeckX( "deck", a, b, -2.98f, -.82f, zl ); foreach ( float yq in new[] { -2.98f, -.82f } ) Beam( "trim", WD, new( a - .05f, yq, zl - .13f ), new( b + .05f, yq, zl - .13f ), .06f, .18f ); foreach ( float x in new[] { a, b } ) Beam( "trim", WD, new( x, -3.0f, zl - .13f ), new( x, -.8f, zl - .13f ), .06f, .18f );
			float ox = d > 0 ? LX2 : -LX2, ix = d > 0 ? X0 : -X0; Rail( "trim", new( ox, -2.98f, zl ), new( ox, -.82f, zl ), .98f, false ); Rail( "trim", new( ix, -3.0f, zl ), new( ox, -3.0f, zl ), .98f, false, 3 ); Rail( "trim", new( ix, -.8f, zl ), new( ox, -.8f, zl ), .98f, false, 3 ); }
		if ( j % 2 == 1 && j < 9 ) foreach ( float x in new[] { -LX2, LX2 } ) { float h = HF( z + 1.3f ); Beam( "stained", WD, new( x, -h, z + 1.28f ), new( x, h, z + 1.28f ), .12f, .16f ); }
	}
	Slab( new( -LX2 - .1f, -3.1f, Gr( -1.5f, -2 ) - .5f ), new( -X0 + .02f, -.7f, .0f ) ); { float g = Gr( -2.6f, -2 ), at = 0; for ( int i = 1; -i * .19f > g - .05f && i < 6; i++ ) { Slab( new( -LX2 - .1f - i * .34f, -2.9f, g - .7f ), new( -LX2 - .08f - (i - 1) * .34f, -1.4f, -i * .19f ) ); at = i; } }
	// platform with stairwell opening x -.98..2.1, y -3.0..-.8
	const float P = 3.75f; DeckX( "deck", -P, P, -.8f, P, H ); DeckX( "deck", -P, -X0, -3.0f, -.8f, H ); DeckX( "deck", LX2, P, -3.0f, -.8f, H ); DeckX( "deck", -P, P, -P, -3.0f, H );
	foreach ( float y in new[] { -3.35f, -.72f, 1.3f, 3.35f } ) Beam( "stained", WD, new( -P, y, H - .27f ), new( P, y, H - .27f ), .16f, .22f ); for ( float x = -3.6f; x < 3.7f; x += .6f ) { if ( x > -X0 && x < LX2 ) { Beam( "trim", WD, new( x, -P, H - .1f ), new( x, -3.05f, H - .1f ), .06f, .13f ); Beam( "trim", WD, new( x, -.75f, H - .1f ), new( x, P, H - .1f ), .06f, .13f ); } else Beam( "trim", WD, new( x, -P, H - .1f ), new( x, P, H - .1f ), .06f, .13f ); }
	foreach ( var (a, b) in new[] { (new Vector3( -P, -P, H ), new Vector3( P, -P, H )), (new Vector3( P, -P, H ), new Vector3( P, P, H )), (new Vector3( P, P, H ), new Vector3( -P, P, H )), (new Vector3( -P, P, H ), new Vector3( -P, -P, H )) } ) { var i = new Vector3( -MathF.Sign( a.x + b.x ), -MathF.Sign( a.y + b.y ), 0 ) * .07f; Rail( "trim", a + i, b + i, 1.05f, true, 1.9f, true ); }
	Rail( "trim", new( -X0 + .02f, -.74f, H ), new( LX2 + .05f, -.74f, H ), 1.0f ); Rail( "trim", new( LX2 + .05f, -.74f, H ), new( LX2 + .05f, -3.05f, H ), 1.0f ); Rail( "trim", new( LX2 + .05f, -3.05f, H ), new( -X0 + .02f, -3.05f, H ), 1.0f ); Rail( "trim", new( -X0 + .02f, -3.05f, H ), new( -X0 + .02f, -1.95f, H ), 1.0f );
	cancellationToken.ThrowIfCancellationRequested(); Done( "Tower" );
	// cab: 4.4 x 3.0 m, windows all round, door on the west
	{
		float x0 = -2.2f, x1 = 2.2f, y0 = .05f, y1 = 2.95f; var N1 = new Vector2( 0, 1 ); BoxL( "floor", FLOORW, new( x0, y0, H + .001f ), new( x1, y1, H + .03f ) ); float hz = H + .03f, sill = .95f, head = 2.12f, topz = 2.42f;
		Frame( TX, TY, gmax + .12f + hz ); var sides = new[] { (o: new Vector2( x1, y0 ), d: new Vector2( -1, 0 ), len: x1 - x0), (o: new Vector2( x0, y0 ), d: new Vector2( 0, 1 ), len: y1 - y0), (o: new Vector2( x0, y1 ), d: new Vector2( 1, 0 ), len: x1 - x0), (o: new Vector2( x1, y1 ), d: new Vector2( 0, -1 ), len: y1 - y0) };
		for ( int f = 0; f < 4; f++ )
		{
			var (o, d, len) = sides[f]; o = o - new Vector2( -d.y, d.x ) * 0; bool dr = f == 1; float a0 = .7f, a1 = 1.91f; var hole = dr ? new[] { (a0, a1, 0f, 2.42f) } : new[] { (0f, 0f, 0f, 0f) }; Boards( "white2", WD, o, d, len, 0, s => sill, hole, .1f, .14f, false, "pine" );   // left normal points out
			var glazed = dr ? new[] { (.08f, a0 - .06f), (a1 + .06f, len - .08f) } : new[] { (.08f, len - .08f) }; foreach ( var (a, b) in glazed ) { Beam( "trim", WD, V2( o, d, a - .08f, 0, sill + .02f ), V2( o, d, b + .08f, 0, sill + .02f ), .18f, .05f ); int nb = Math.Max( 1, (int)MathF.Round( (b - a) / .72f ) ); foreach ( int q in new[] { -1, 1 } ) Flat( "glass", GLASS, V2( default, d, 0, q, 0 ), 2, V2( o, d, a, q * .004f, sill ), V2( o, d, b, q * .004f, sill ), V2( o, d, b, q * .004f, head ), V2( o, d, a, q * .004f, head ) ); var up = V2( default, d, 0, 1, 0 ); for ( int i = 0; i <= nb; i++ ) { float s = a + (b - a) * i / nb; Beam( "trim", WD, V2( o, d, s, 0, sill ), V2( o, d, s, 0, head ), .06f, .09f, up, false ); } Beam( "trim", WD, V2( o, d, a, 0, (sill + head) / 2 ), V2( o, d, b, 0, (sill + head) / 2 ), .06f, .035f, null, false ); }
			foreach ( var (a, b) in Runs( 0, len, dr ? new[] { (a0, a1) } : new (float, float)[0] ) ) Beam( "trim", WD, V2( o, d, a, 0, (head + topz) / 2 ), V2( o, d, b, 0, (head + topz) / 2 ), .13f, topz - head ); if ( dr ) { Casing( "trim", o, d, a0, a1, 0, 2.4f, .15f, false, .07f ); Door( o, d, (a0 + a1) / 2, 0, 95, "wooden_door_01e", doorGreen, .85f ); }
			Beam( "trim", WD, V2( o, d, 0, 0, 0 ), V2( o, d, 0, 0, topz ), .15f, .15f );
		}
		Beam( "trim", WD, new( x0 - .1f, y0, topz + .05f ), new( x1 + .1f, y0, topz + .05f ), .15f, .12f ); Beam( "trim", WD, new( x0 - .1f, y1, topz + .05f ), new( x1 + .1f, y1, topz + .05f ), .15f, .12f ); foreach ( float x in new[] { x0, x1 } ) Beam( "trim", WD, new( x, y0, topz + .05f ), new( x, y1, topz + .05f ), .15f, .12f );
		// hipped roof
		float ex = 2.95f, ey0 = -.7f, ey1 = 3.7f, my = 1.5f, ez = topz + .0f, rz = topz + 1.35f, rx = .75f; Vector3 A = new( -ex, ey0, ez ), B = new( ex, ey0, ez ), C = new( ex, ey1, ez ), D = new( -ex, ey1, ez ), R0 = new( -rx, my, rz ), R1 = new( rx, my, rz ); void Hip( Vector3 n, float uax, params Vector3[] q ) { E( "roof", SEAM, n, q, q.Select( v => uax > 0 ? new Vector2( v.x, -(v.z - ez) * 1.9f ) / 3.25f : new Vector2( v.y, -(v.z - ez) * 2f ) / 3.25f ).ToArray() ); var o = Vector3.Up * .05f; E( "ceil", CEIL, -n, q.Select( v => v - o ).ToArray(), q.Select( v => uax > 0 ? new Vector2( v.x, v.y ) / 3.25f : new Vector2( v.y, v.x ) / 3.25f ).ToArray() ); }
		Hip( new( 0, -1, 1.6f ), 1, A, B, R1, R0 ); Hip( new( 0, 1, 1.6f ), 1, C, D, R0, R1 ); Hip( new( 1, 0, 1.6f ), 0, B, C, R1 ); Hip( new( -1, 0, 1.6f ), 0, D, A, R0 ); foreach ( var (a, b) in new[] { (A, B), (B, C), (C, D), (D, A) } ) Beam( "trim", WD, a - Vector3.Up * .03f, b - Vector3.Up * .03f, .05f, .16f ); foreach ( var (a, b) in new[] { (A, R0), (D, R0), (B, R1), (C, R1), (R0, R1) } ) Beam( "roof", SEAM, a + Vector3.Up * .02f, b + Vector3.Up * .02f, .16f, .05f );
		Log( "iron", new( rx, my, rz - .1f ), new( rx, my, rz + 2.2f ), .02f, 6, GALV ); foreach ( float q in new[] { 1.0f, 1.4f, 1.8f } ) Log( "iron", new( rx - .35f, my, rz + q ), new( rx + .35f, my, rz + q ), .01f, 5, GALV );
		// fire finder on its stand, cot, desk
		K3( "fire_finder", .5f, 1.5f, 0 );
		SingleBed( 1.0f, 2.42f, 0, 180 ); P3( "wooden_desk_01", 1.2f, .42f, 0, 90, .8f ); K3( "chair_ladderback:dark", 1.2f, .95f, 0, 0 ); P3( S( "office/desk_lamp", "desk_lamp" ), 1.65f, .35f, .69f, 60 ); P3( "lantern", -1.95f, 2.5f, .68f, 0, .9f, null, false ); for ( int i = 0; i < 3; i++ ) P3( S( "street/book_01", "books_01" ), 1.05f + i * .06f, .3f, .845f, 90, 1, null, false ); P3( "cabinet_a3", -1.95f, 2.5f, 0, 0, .78f ); Pendant( -.4f, 1.5f, topz + 1.1f, 1.0f, 5.5f, 1.2f ); P3( S( "industrial/fire_extinguisher", "fire_extinguisher" ), -2.03f, .35f, .0f, 180 );
		K3( "radio_set", .62f, .40f, .69f, 172 ); Done( "Tower cab" );
	}
	Frame( 0, 0, 0 ); Sign( TX - 6.2f, TY - 6.0f, Ground( TX - 6.2f, TY - 6.0f ), -20, new[] { "CORROW LOOKOUT", "Elevation 151 m", "Max 8 on the stair" }, 1.7f, .12f ); Done( "Tower sign" );
}
foreach ( var (p, a, hx, hy) in new[] { (new Vector3( LX, LY + LEN / 2, 0 ), 0f, HW + .15f, LEN / 2 + .15f), (new Vector3( AX + .45f, AY + 3.7f, 0 ), -7f, 3.5f, 3.85f), (new Vector3( BX, BY, 0 ), 0f, 4.3f, 2.8f), (new Vector3( 955.4f, 587.2f, 0 ), 12f, 1.3f, 1.3f) } ) Feet( p, a, hx, hy, root, "tallgrass_a tallgrass_b tallgrass_a rock_scatter_pile_05" );
// ---- Settle: the last step of this script. From every sign, wall piece, ceiling lamp and standing piece it traces to the surface that carries it and sets it there,
// 1 to 2 cm in front of a wall, tight under a ceiling, on the ground. Moves are small; what finds nothing to hold on to is listed in the result. Same block in every script of this half.
List<string> Settle( GameObject under, bool dry = false, string leave = "" )
{
	var said = new List<string>(); var skipIds = leave.Split( '|', StringSplitOptions.RemoveEmptyEntries ).ToHashSet(); var lampsHere = under.GetComponentsInChildren<PointLight>( true ).ToArray(); int nText = 0, nWall = 0, nCeil = 0, nFoot = 0;
	string At( Vector3 v ) => $"{v.x / U:0.00},{v.y / U:0.00},{v.z / U:0.00}";
	SceneTraceResult Ray( Vector3 a, Vector3 b, GameObject self ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( self ).UseRenderMeshes( true ).Run();
	const string wallIds = " extinguisher_wall fire_extinguisher hand_dryer consumer_unit fire_exit_light electrical_meter electrical_industrial_panel_1 electrical_industrial_panel_2 clock_01 clock_facade trap_jaw rope_hank board_tools_shadow light_wall_swan light_wall_lantern light_wall_half light_wall_globe light_wall_picture light_wall_ship lantern_box lantern_barn lantern_cylinder whiteboard_wall whiteboard_blank board_cork board_cork_wide aircon_unit_large_wall ";
	var hungAs = new Dictionary<string, string> { ["light_tube"] = "light_tube_hung", ["light_schoolhouse"] = "light_globe", ["light_flush"] = "light_dome", ["light_flush_drum"] = "light_drum" };
	const string footIds = " satellite_dish bollard_guard bollard_steel timber_park_bench street_bin picnic_long picnic_round shower_teak lamp_globe_twin budleja lantern large_saucepan cook_set chair_log drum_steel drum_dented pallet_stack cable_reel car_door logpile_long rake_01 cardboard_carton_01 wooden_crate_02 sheet_stack scrap_block agave crate_slat tractor_wheel ";
	foreach ( var t in under.GetComponentsInChildren<TextRenderer>( true ).ToArray() )
	{
		cancellationToken.ThrowIfCancellationRequested(); var g = t.GameObject; string s = t.TextScope.Text ?? ""; if ( s.Trim().Length == 0 || skipIds.Contains( s ) ) continue; var front = g.WorldRotation.Backward; if ( MathF.Abs( front.z ) > .5f ) continue;
		var size = t.TextScope.Measure() * t.Scale * g.WorldScale.x; if ( size.x < .1f ) { said.Add( $"no size '{s}' {At( g.WorldPosition )}" ); continue; } var side = g.WorldRotation.Left; var up = g.WorldRotation.Up; float mid = t.HorizontalAlignment == TextRenderer.HAlignment.Left ? -.5f : t.HorizontalAlignment == TextRenderer.HAlignment.Right ? .5f : 0;
		(int hit, int cover, float top) Look( Vector3 o )
		{
			int hit = 0, cover = 0; float top = -99;
			for ( int i = -3; i <= 3; i++ ) for ( int j = -1; j <= 1; j++ ) { var q = o + side * size.x * (i / 6.12f + mid) + up * size.y * .294f * j; var r = Ray( q + front * .32f * U, q - front * .32f * U, g ); if ( !r.Hit || r.StartedSolid ) continue; hit++; float d = .32f - r.Distance / U; if ( d > .001f ) cover++; top = MathF.Max( top, d ); }
			return (hit, cover, top);
		}
		var p = g.WorldPosition; var a = Look( p ); if ( a.hit < 9 ) { said.Add( $"air '{s.Replace( "\n", " / " )}' {At( p )} yaw {g.WorldRotation.Yaw():0} hits {a.hit}" ); continue; }
		if ( a.cover == 0 && a.top > -.0225f || a.cover is > 0 and < 5 ) continue; var to = p;
		if ( a.cover is >= 5 and <= 8 ) foreach ( float k in new[] { .03f, -.03f, .06f, -.06f, .1f, -.1f, .14f, -.14f, .18f, -.18f } ) { var b = Look( p + up * k * U ); if ( b.hit > 14 && b.cover == 0 ) { to = p + up * k * U; a = b; break; } }
		to += front * (a.top + .012f) * U; nText++; said.Add( $"text '{s.Replace( "\n", " / " )}' {At( p )} cover {a.cover} top {a.top:0.000} -> {At( to )}" ); if ( !dry ) g.WorldPosition = to;
	}
	foreach ( var r in under.GetComponentsInChildren<ModelRenderer>( true ).Where( q => q.Model is not null && q.GetType() == typeof( ModelRenderer ) ).OrderBy( q => q.WorldPosition.z ).ToArray() )
	{
		cancellationToken.ThrowIfCancellationRequested(); var g = r.GameObject; string path = r.Model.ResourcePath ?? r.Model.Name ?? ""; string id = System.IO.Path.GetFileNameWithoutExtension( path ); bool kit = path.Contains( "ironvale_kit" ); if ( skipIds.Contains( id ) ) continue; var b = r.Model.Bounds; var x = g.WorldTransform; var c = x.PointToWorld( b.Center );
		if ( wallIds.Contains( " " + id + " " ) )
		{
			float hx = b.Size.x / 2, hy = b.Size.y / 2; var ways = kit ? new[] { (d: Vector3.Left, h: hy) } : hx < hy * .7f && id != "fire_extinguisher" ? new[] { (d: Vector3.Forward, h: hx), (d: Vector3.Backward, h: hx) } : hy < hx * .7f && id != "fire_extinguisher" ? new[] { (d: Vector3.Left, h: hy), (d: Vector3.Right, h: hy) } : new[] { (d: Vector3.Forward, h: hx), (d: Vector3.Backward, h: hx), (d: Vector3.Left, h: hy), (d: Vector3.Right, h: hy) };
			float best = 99; var go = Vector3.Zero; foreach ( var (d, h) in ways ) { var w = g.WorldRotation * d; var across = Vector3.Cross( Vector3.Up, w ).Normal * MathF.Max( 0, (MathF.Abs( d.x ) > .5f ? hy : hx) - .1f * U ) * g.WorldScale.x; foreach ( var (k, s) in new[] { (-.3f, 0f), (0f, 0f), (.3f, 0f), (0f, .9f), (0f, -.9f), (0f, .5f), (0f, -.5f), (.3f, .25f), (.3f, -.25f) } ) { var o = c + g.WorldRotation.Up * b.Size.z * k * g.WorldScale.x + across * s; var q = Ray( o, o + w * (h * g.WorldScale.x + (kit ? .9f : .45f) * U), g ); if ( q.Hit && !q.StartedSolid ) { float gap = q.Distance / U - h * g.WorldScale.x / U; if ( gap < best ) { best = gap; go = w; } } } }
			if ( best > 90 && id == "fire_exit_light" && Ray( c, c + Vector3.Up * 1.2f * U, g ) is { Hit: true, StartedSolid: false } roof ) { float gap = roof.Distance / U - b.Size.z / 2 / U; if ( gap > .02f ) { nCeil++; said.Add( $"exit sign {At( c )} to the ceiling, {gap:0.00} up" ); if ( !dry ) g.WorldPosition += Vector3.Up * (gap - .003f) * U; } }
			else if ( best > 90 ) said.Add( $"no wall {id} {At( c )} yaw {g.WorldRotation.Yaw():0}" ); else if ( best > .02f ) { nWall++; said.Add( $"wall {id} {At( c )} gap {best:0.000}" ); if ( !dry ) g.WorldPosition += go * (best - .004f) * U; }
		}
		else if ( id.StartsWith( "light_" ) && !g.Name.StartsWith( "wired" ) && b.Maxs.z < 3 && b.Mins.z < -.1f && !id.Contains( "festoon" ) && !id.Contains( "wall" ) )
		{
			var o = g.WorldPosition; float near = 99, on = 99; foreach ( var (dx, dy) in new[] { (0f, 0f), (.05f, 0f), (-.05f, 0f), (0f, .05f), (0f, -.05f) } ) { var a = o + new Vector3( dx, dy, -.04f ) * U; var q = Ray( a, a + Vector3.Up * 14 * U, g ); if ( !q.Hit || q.StartedSolid ) continue; float gap = q.Distance / U - .04f; near = MathF.Min( near, gap ); if ( dx == 0 && dy == 0 ) on = gap; }
			if ( near < .025f ) continue; if ( on > 4 || on > 1.5f && id is ("light_panel" or "light_louvre" or "light_downlight") ) { said.Add( $"no ceiling {id} {At( o )}{(on < 90 ? $" within 4 m ({on:0.0})" : "")}" ); continue; }
			float drop = -b.Mins.z / U; string to = id; float low = drop; if ( on > .6f && hungAs.TryGetValue( id, out var other ) ) id = other + "_s"; int cut = id.LastIndexOf( '_' ); if ( cut > 0 && id.Substring( cut ) is "_s" or "_m" or "_l" or "_x" ) foreach ( var k in new[] { "_s", "_m", "_l", "_x" } ) { var p = $"models/ironvale_kit/{id.Substring( 0, cut )}{k}.vmdl"; if ( Editor.AssetSystem.FindByPath( p ) is null ) continue; var m = Model.Load( p ); if ( m is null || m.IsError ) continue; float d = -m.Bounds.Mins.z / U; if ( MathF.Abs( d - drop - on ) < MathF.Abs( low - drop - on ) - .01f ) { low = d; to = id.Substring( 0, cut ) + k; } }
			float shift = on - low + drop; nCeil++; said.Add( $"ceiling {id} {At( o )} gap {on:0.00} -> {to}, body {(shift >= 0 ? "+" : "")}{shift:0.00}" ); if ( dry ) continue;
			var bottom = o + Vector3.Up * b.Mins.z; foreach ( var l in lampsHere ) { var v = l.WorldPosition - bottom; if ( v.WithZ( 0 ).Length < .3f * U && v.z > -.7f * U && v.z < (drop + .1f) * U ) l.WorldPosition += Vector3.Up * shift * U; }
			if ( !path.EndsWith( to + ".vmdl" ) ) { string mg = r.MaterialGroup; r.Model = Model.Load( $"models/ironvale_kit/{to}.vmdl" ); r.MaterialGroup = Enumerable.Range( 0, r.Model.MaterialGroupCount ).Any( i => r.Model.GetMaterialGroupName( i ) == mg ) ? mg : r.Model.GetMaterialGroupName( 0 ); if ( g.Components.Get<ModelCollider>() is { } mc ) mc.Model = r.Model; } g.WorldPosition = o + Vector3.Up * on * U;
		}
		else if ( footIds.Contains( " " + id + " " ) && g.WorldRotation.Up.z > .97f )
		{
			float gap = 99; foreach ( var (sx, sy) in new[] { (0f, 0f), (.35f, .35f), (-.35f, .35f), (.35f, -.35f), (-.35f, -.35f) } ) { var a = x.PointToWorld( new Vector3( b.Center.x + b.Size.x * sx, b.Center.y + b.Size.y * sy, b.Mins.z ) ) + Vector3.Up * .1f * U; var q = Ray( a, a - Vector3.Up * (id == "scrap_block" ? 2.1f : 1.1f) * U, g ); if ( q.Hit && !q.StartedSolid ) gap = MathF.Min( gap, q.Distance / U - .1f ); }
			if ( gap > 90 ) said.Add( $"no ground {id} {At( c )}" ); else if ( gap > .012f ) { nFoot++; said.Add( $"foot {id} {At( c )} gap {gap:0.000}" ); if ( !dry ) g.WorldPosition -= Vector3.Up * gap * U; }
		}
	}
	// an open door leaf that stands in a wall, a rail or furniture is turned back until it is free (hidden, sliding and cell doors stay as they are)
	foreach ( var d in under.GetComponentsInChildren<Sandbox.Mapping.Door>( true ).ToArray() )
	{
		var g = d.GameObject; string n = g.Name + " " + g.Parent?.Name; if ( n.Contains( "board" ) || n.Contains( "plywood" ) || n.Contains( "Dock" ) || n.Contains( "Cell" ) || n.Contains( "hidden" ) || MathF.Abs( d.TargetAngle ) < 40 ) continue; var r = g.GetComponentsInChildren<ModelRenderer>( true ).FirstOrDefault(); if ( r?.Model is null ) continue;
		var lb = r.Model.Bounds.Transform( g.WorldTransform.ToLocal( r.WorldTransform ) ); bool alongX = lb.Size.x > lb.Size.y; float lo = alongX ? lb.Mins.x : lb.Mins.y, hi = alongX ? lb.Maxs.x : lb.Maxs.y, free = MathF.Abs( lo ) > MathF.Abs( hi ) ? lo : hi, len = MathF.Abs( free ), off = alongX ? lb.Center.y : lb.Center.x; if ( len < 24 || len > 60 || lb.Size.z < 60 ) continue; var start = g.WorldRotation;
		string Stuck( float turn ) { var q = start * Rotation.FromYaw( turn ); Vector3 L( float a, float z ) => g.WorldPosition + q * ((alongX ? new Vector3( a, off, z ) : new Vector3( off, a, z )) * g.WorldScale); foreach ( float z in new[] { 5f, 20, 38, 60, 76 } ) { var h = scene.Trace.Ray( L( MathF.Sign( free ) * 8, lb.Mins.z + z ), L( MathF.Sign( free ) * (len - 1f), lb.Mins.z + z ) ).IgnoreGameObjectHierarchy( g ).Run(); if ( h.Hit ) return h.GameObject?.Name ?? "?"; } return null; }
		if ( Stuck( 0 ) is not string by ) continue; string done = "not freed"; for ( float turn = 3; turn <= 36; turn += 3 ) { float a = turn * MathF.Sign( d.TargetAngle ); if ( Stuck( a ) is not null ) continue; done = $"turned {a:0} of {d.TargetAngle:0}"; if ( !dry ) { g.WorldRotation = start * Rotation.FromYaw( a ); d.TargetAngle -= a; } break; }
		said.Add( $"door {g.Name} {At( g.WorldPosition )} stood in {by}: {done}" );
	}
	// two of the same plant grown into each other: the second goes
	var plants = new Dictionary<string, List<Vector3>>(); int twins = 0;
	foreach ( var r in under.GetComponentsInChildren<ModelRenderer>( true ).Where( q => q.Model is not null && q.GetType() == typeof( ModelRenderer ) ).ToArray() )
	{
		string id = System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ?? "" ); if ( !(id.StartsWith( "grass_" ) || id.StartsWith( "tall" ) || id.StartsWith( "beech_bush" ) || id.StartsWith( "budleja" ) || id.StartsWith( "summer_flowers" )) ) continue;
		if ( !plants.TryGetValue( id, out var own ) ) plants[id] = own = new(); if ( own.Any( q => (q - r.WorldPosition).Length < .45f * U ) ) { twins++; if ( !dry ) r.GameObject.DestroyImmediate(); } else own.Add( r.WorldPosition );
	}
	said.Insert( 0, $"Settle: {nText} signs, {nWall} wall pieces, {nCeil} ceiling lamps, {nFoot} standing pieces, {twins} twin plants{(dry ? " would be" : "")} set; {clock.Elapsed.TotalSeconds:0.0} s" ); return said;
}
var settled = Settle( root, false, "" );
return new { settled, tufts, faceTotal, groups, doorCount, objects = root.GetAllObjects( true ).Count(), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), bounds = $"{root.GetBounds().Mins / U} .. {root.GetBounds().Maxs / U}", s = clock.Elapsed.TotalSeconds };
