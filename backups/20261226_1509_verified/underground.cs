// Underground Network: city stair pavilion, storm drains, brick culvert, cistern, shelter, deep store hall, ramp and pump station.
// Needs tools/holes.json applied by world.cs. Metres, X east, Y north. Floor falls from 36.0 (city) to 29.5 (Foundry).
string L( string s ) => "materials/sbox/" + s + ".vmat";
string ROUGH = L( "wall/concrete_rough_a" ), PAINTC = L( "wall/concrete_painted_c" ), PAINTB = L( "wall/concrete_painted_b" ), CREAM = L( "wall/concrete_painted_a" ), GREENB = L( "wall/block_b" ), BLOCK = L( "wall/block_c2" ), BLOCKA = L( "wall/block_a" ), RUST = L( "trimsheets/metal/rust_trim" ), GLOW = L( "fx/light_100" ), GLASS = L( "glass/glass_a" ), CORR = L( "metal/corrugated_wall_b_rust_blend" ), DRAIN = L( "floor/floor_drain_a" );
const string BARE = "concretebare01blenddirt", BOARD = "concrete_ceiling", GRID = "concrete_c_damaged_hs", PANEL = "concrete_hs_01", TRIM = "concrete_trim_02", FLOOR = "floor_concrete_a", POL = "concrete_pol_01", BRICK = "wall_brick_e", BRICKR = "wall_brick_b", BRICKO = "wall_brick_older_bottom_dirt", BRICKD = "wall_brick_c", STONE = "stonebricktile01dirty", GALV = "metal_trim_galvanized", WHITE = "metal_trim_painted_01", PAINTM = "metal_painted_c", CHECKER = "steel_diamond_plate_blend_a", WATER = "materials/water/water_dark.vmat", ASPH = "floor_asphalt_b", BITU = "roof_bitumen_panels",
	LEAK = "decal_leak_a", STAIN = "decal_stain_a", LIQ = "decal_liquid_a", DIRT = "decal_dirt_a";
await Mats( ROUGH, PAINTC, PAINTB, CREAM, GREENB, BLOCK, BLOCKA, RUST, GLOW, GLASS, CORR, DRAIN, BARE, BOARD, GRID, PANEL, TRIM, FLOOR, POL, BRICK, BRICKR, BRICKO, BRICKD, STONE, GALV, WHITE, PAINTM, CHECKER, WATER, ASPH, BITU, LEAK, STAIN, LIQ, DIRT );
string IND = "models/sbox/industrial/", LOCK = IND + "lockers/locker_group_01.vmdl", EXT = IND + "fire_extinguisher/fire_extinguisher.vmdl", GAS = IND + "gas_cylinder/gas_cylinder_01a.vmdl", PARTS = IND + "parts_drawers/parts_drawers.vmdl", WHEEL = IND + "modular_pipe_kit/m_pipe_valve_wheel.vmdl", DRUM = "models/sbox/warehouse/oil_drums/oil_drum_a.vmdl", CRATE = "models/sbox/warehouse/woodencrates/woodencrate_01.vmdl", DOORA = "models/sbox/doors/door_metal_a/door_metal_a.vmdl", FRAME = "models/sbox/doors/doorframes/doorframe_metal_single.vmdl", FRAME2 = "models/sbox/doors/doorframes/doorframe_metal_double.vmdl", CHAIR = "models/sbox/home/metal_chair/metal_chair.vmdl", BED = "models/sbox/home/metal_bed_frame_01/metal_bed_frame_01.vmdl", MATT = "models/sbox/home/single_mattress/single_mattress.vmdl", PALLET = "models/sbox/warehouse/wooden_pallet/pallet.vmdl", LADDERM = IND + "metal_ladder_01/metal_ladder_01.vmdl";
await Models( string.Join( " ", LOCK, EXT, GAS, PARTS, WHEEL, DRUM, CRATE, DOORA, FRAME, FRAME2, CHAIR, BED, MATT, PALLET, LADDERM ) + " bulkhead_light electricalindustrialpanel1 electricalindustrialpanel2 electricalmeter junction_box_a street_cabinet_medium toolchest modern_shelving_a6 wooden_desk_01 old_bench storage_box_01 weapon_crate brick_scatter_01 debris_concrete_chunk_07 lantern water_drum_01 book_01 clipsign01 dangersign01 dangersign02 warehousenoticesign electricalleverold cablefloor01 wall_vent_a_32 ceiling_vent_a skip step_ladder_02 brickchunk01 fire_exit_light bollard square_metal_stack pipe_stack emergencystop aircon_unit_large_64x64_a" );
repeat[ROUGH] = 3.2f; repeat[ASPH] = 4; repeat[WATER] = 6; repeat[RUST] = 1.6f; repeat[GALV] = 1.6f; repeat[WHITE] = 2; repeat[STONE] = 2.4f;

var root = Root( "Underground Network" ); GameObject cur = root; int lamps = 0; var issues = new List<string>();
Vector3 V( float x, float y, float z ) => new( x, y, z );
var zUp = Vector3.Up;

// ---- buckets: name -> collision, smoothing, tint, shadows
var kinds = new Dictionary<string, (bool solid, float smooth, Color tint, bool shadow)> {
	["shell"] = (true, 40, Color.White, true), ["solid"] = (true, 0, Color.White, true), ["round"] = (true, 50, Color.White, true), ["trim"] = (false, 0, Color.White, false), ["pipe"] = (false, 50, Color.White, false),
	["green"] = (false, 50, new Color( .36f, .5f, .42f ), false), ["blue"] = (true, 50, new Color( .3f, .45f, .62f ), true), ["red"] = (false, 50, new Color( .62f, .16f, .12f ), false), ["yellow"] = (false, 0, new Color( .95f, .7f, .1f ), false), ["dark"] = (false, 0, new Color( .22f, .22f, .23f ), false), ["grey"] = (true, 0, new Color( .52f, .56f, .56f ), true),
	["glowc"] = (false, 0, new Color( .86f, .95f, 1f ), false), ["gloww"] = (false, 0, new Color( 1f, .78f, .48f ), false), ["glowr"] = (false, 0, new Color( 1f, .14f, .08f ), false), ["water"] = (false, 0, Color.White, false), ["decal"] = (false, 0, Color.White, false),
	["signb"] = (false, 0, new Color( .07f, .2f, .36f ), false), ["signg"] = (false, 0, new Color( .05f, .36f, .2f ), false), ["signw"] = (false, 0, new Color( .92f, .9f, .84f ), false) };
var bins = kinds.Keys.ToDictionary( k => k, k => new List<(string, Vector3[], Vector2[])>() );
void To( string bin, Action build ) { var keep = faces; faces = bins[bin]; build(); faces = keep; }
void Area( string name, Action build )
{
	cancellationToken.ThrowIfCancellationRequested();
	var go = new GameObject( true, name ); go.Parent = root; go.Tags.Add( "world" ); cur = go; build();
	foreach ( var (k, v) in kinds ) { if ( bins[k].Count == 0 ) continue; faces.AddRange( bins[k] ); bins[k].Clear(); Flush( name + " " + k, go, v.solid, v.smooth, v.tint, v.shadow ); }
}
// Face flipped so that it is visible from `see`.
void Fq( string m, Vector3 see, params Vector3[] p ) { if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), see ) < 0 ) p = p.Reverse().ToArray(); Face( m, p ); }

// ---- profiles: right floor corner, up and over to the left floor corner, then back along the floor
(List<Vector2> p, List<string> m, int top) Prof( List<Vector2> up, Func<float, string> wall, string floor, float ch )
{
	var p = new List<Vector2>( up ); var m = new List<string>(); for ( int i = 0; i + 1 < up.Count; i++ ) m.Add( wall( (up[i].y + up[i + 1].y) / 2 ) );
	int top = up.Count - 1; m.Add( floor );
	if ( ch > 0 ) { p.Add( new( -ch, 0 ) ); m.Add( floor ); p.Add( new( -ch, -.2f ) ); m.Add( floor ); p.Add( new( ch, -.2f ) ); m.Add( floor ); p.Add( new( ch, 0 ) ); m.Add( floor ); }
	return (p, m, top);
}
List<Vector2> RectUp( float w, float h, float c = 0 ) => c > 0 ? new() { new( w / 2, 0 ), new( w / 2, h - c ), new( w / 2 - c, h ), new( -w / 2 + c, h ), new( -w / 2, h - c ), new( -w / 2, 0 ) } : new() { new( w / 2, 0 ), new( w / 2, h ), new( -w / 2, h ), new( -w / 2, 0 ) };
List<Vector2> ArchUp( float w, float s, float h, int n = 12 ) { var l = new List<Vector2> { new( w / 2, 0 ) }; for ( int a = 0; a <= n; a++ ) { float t = a * MathF.PI / n; l.Add( new( w / 2 * MathF.Cos( t ), s + (h - s) * MathF.Sin( t ) ) ); } l.Add( new( -w / 2, 0 ) ); return l; }

// ---- walls seen from inside: a on the left, b on the right
void Wall( string m, Vector2 a, Vector2 b, float z0, float z1, IEnumerable<(float u, List<Vector2> up, float zf)> holes, float uvz = float.NaN )
{
	float len = (b - a).Length, rep = repeat.GetValueOrDefault( m, 3.2512f ), zb = float.IsNaN( uvz ) ? z0 : uvz; var d = (b - a) / len;
	void Piece( float u0, float za0, float zb0, float u1, float za1, float zb1 )
	{
		if ( u1 - u0 < .002f || MathF.Max( zb0 - za0, zb1 - za1 ) < .002f ) return;
		Vector3 P( float u, float z ) => V( a.x + d.x * u, a.y + d.y * u, z ); Vector2 T( float u, float z ) => new Vector2( u, -(z - zb) ) / rep;
		Face( m, new[] { P( u0, za0 ), P( u1, za1 ), P( u1, zb1 ), P( u0, zb0 ) }, new[] { T( u0, za0 ), T( u1, za1 ), T( u1, zb1 ), T( u0, zb0 ) } );
	}
	float at = 0;
	foreach ( var (u, up, zf) in holes.OrderBy( h => h.u ) )
	{
		float hw = up[0].x; Piece( at, z0, z1, u - hw, z0, z1 ); Piece( u - hw, z0, zf, u + hw, z0, zf ); at = u + hw;
		for ( int i = up.Count - 1; i > 0; i-- ) { var p = up[i]; var q = up[i - 1]; Piece( u + p.x, zf + p.y, z1, u + q.x, zf + q.y, z1 ); }
	}
	Piece( at, z0, z1, len, z0, z1 );
}
// Ring of solid trim following a profile: offsets o0..o1 out from the profile, depths d0..d1 along the axis.
void Ring( string m, Func<Vector2, float, Vector3> map, List<Vector2> up, float o0, float o1, float d0, float d1 )
{
	Vector2 N( int i ) { Vector2 e( int k ) { var v = up[k + 1] - up[k]; return new Vector2( v.y, -v.x ).Normal; } if ( i == 0 ) return e( 0 ); if ( i == up.Count - 1 ) return e( i - 1 ); var a = e( i - 1 ); var b = e( i ); var s = (a + b).Normal; return s / MathF.Max( .5f, Vector2.Dot( s, a ) ); }
	for ( int i = 0; i + 1 < up.Count; i++ )
	{
		if ( (up[i + 1] - up[i]).Length < .001f ) continue;
		var a0 = up[i] + N( i ) * o0; var a1 = up[i] + N( i ) * o1; var b0 = up[i + 1] + N( i + 1 ) * o0; var b1 = up[i + 1] + N( i + 1 ) * o1; var mid = (a0 + a1 + b0 + b1) / 4;
		var ax = map( mid, d1 ) - map( mid, d0 ); var ou = map( mid + (a1 - a0), d0 ) - map( mid, d0 );
		Fq( m, ax, map( a0, d1 ), map( a1, d1 ), map( b1, d1 ), map( b0, d1 ) ); Fq( m, -ax, map( a0, d0 ), map( a1, d0 ), map( b1, d0 ), map( b0, d0 ) );
		Fq( m, ou, map( a1, d0 ), map( a1, d1 ), map( b1, d1 ), map( b1, d0 ) ); Fq( m, -ou, map( a0, d0 ), map( a0, d1 ), map( b0, d1 ), map( b0, d0 ) );
	}
}
// Axis-aligned room seen from inside; openings are (side, world x or y of the centre, profile, floor z).
void Room( float x0, float y0, float x1, float y1, float z0, float z1, string wall, string floor, string ceil, (char s, float c, List<Vector2> up, float zf)[] open, string surround = null, bool check = true )
{
	To( "shell", () =>
	{
		foreach ( var (s, a, b) in new[] { ('N', new Vector2( x0, y1 ), new Vector2( x1, y1 )), ('E', new Vector2( x1, y1 ), new Vector2( x1, y0 )), ('S', new Vector2( x1, y0 ), new Vector2( x0, y0 )), ('W', new Vector2( x0, y0 ), new Vector2( x0, y1 )) } )
			Wall( wall, a, b, z0, z1, open.Where( o => o.s == s ).Select( o => (s == 'N' ? o.c - x0 : s == 'E' ? y1 - o.c : s == 'S' ? x1 - o.c : o.c - y0, o.up, o.zf) ) );
		if ( floor != null ) Quad( floor, V( x0, y0, z0 ), V( x1, y0, z0 ), V( x1, y1, z0 ), V( x0, y1, z0 ) );
		if ( ceil != null ) Quad( ceil, V( x0, y1, z1 ), V( x1, y1, z1 ), V( x1, y0, z1 ), V( x0, y0, z1 ) );
	} );
	if ( surround != null ) To( "solid", () => { foreach ( var o in open ) Ring( surround, ( q, d ) => o.s switch { 'N' => V( o.c + q.x, y1 - d, o.zf + q.y ), 'S' => V( o.c + q.x, y0 + d, o.zf + q.y ), 'E' => V( x1 - d, o.c + q.x, o.zf + q.y ), _ => V( x0 + d, o.c + q.x, o.zf + q.y ) }, o.up, 0, .28f, 0, .07f ); } );
	if ( check ) for ( int i = 0; i <= 8; i++ ) for ( int j = 0; j <= 8; j++ ) { float g = Ground( x0 + (x1 - x0) * i / 8, y0 + (y1 - y0) * j / 8 ) - z1; if ( g < 1.5f ) { issues.Add( $"room {x0:0},{y0:0} cover {g:0.0}" ); i = 9; break; } }
}

// ---- swept tunnels
(Vector3 p, Vector3 t)[] Route( float z0, float z1, float step, params (float x, float y)[] c )
{
	var d = new List<Vector2>(); var q = c.Select( a => new Vector2( a.x, a.y ) ).ToArray(); d.Add( q[0] );
	for ( int i = 1; i + 1 < q.Length; i++ ) { var u = (q[i - 1] - q[i]); var v = (q[i + 1] - q[i]); float r = MathF.Min( 7, MathF.Min( u.Length, v.Length ) * .48f ); var a = q[i] + u.Normal * r; var b = q[i] + v.Normal * r; for ( int k = 0; k <= 12; k++ ) { float t = k / 12f; d.Add( a * (1 - t) * (1 - t) + q[i] * 2 * t * (1 - t) + b * t * t ); } }
	d.Add( q[^1] ); float len = 0; for ( int i = 1; i < d.Count; i++ ) len += (d[i] - d[i - 1]).Length;
	int n = Math.Max( 1, (int)MathF.Round( len / step ) ); var pts = new List<Vector2> { d[0] }; float at = 0, next = len / n;
	for ( int i = 1; i < d.Count; i++ ) { float e = (d[i] - d[i - 1]).Length; while ( pts.Count < n && at + e >= next - 1e-4f ) { pts.Add( d[i - 1] + (d[i] - d[i - 1]) * ((next - at) / e) ); next += len / n; } at += e; }
	pts.Add( d[^1] );
	return pts.Select( ( p, i ) => { var t = i == 0 ? q[1] - q[0] : i == pts.Count - 1 ? q[^1] - q[^2] : pts[i + 1] - pts[i - 1]; t = t.Normal; return (V( p.x, p.y, z0 + (z1 - z0) * i / (pts.Count - 1) ), V( t.x, t.y, 0 )); } ).ToArray();
}
Vector3 On( (Vector3 p, Vector3 t)[] r, float i, float x, float z ) { int k = Math.Clamp( (int)i, 0, r.Length - 2 ); float f = i - k; var p = r[k].p + (r[k + 1].p - r[k].p) * f; var t = (r[k].t + (r[k + 1].t - r[k].t) * f).Normal; return p + V( t.y, -t.x, 0 ) * x + zUp * z; }
void Tunnel( (Vector3 p, Vector3 t)[] r, (List<Vector2> p, List<string> m, int top) f, bool check = true )
{
	float run = 0;
	To( "shell", () =>
	{
		for ( int i = 0; i + 1 < r.Length; i++ )
		{
			float len = (r[i + 1].p - r[i].p).Length, along = 0;
			for ( int a = 0; a < f.p.Count; a++ )
			{
				var p = f.p[a]; var q = f.p[(a + 1) % f.p.Count]; float e = (q - p).Length; if ( e < .001f ) continue; string m = f.m[a]; float rep = repeat.GetValueOrDefault( m, 3.2512f ); if ( a == f.top ) along = 0;
				Vector2 T( float s, float w ) => a > f.top - 1 ? new Vector2( s, w ) / rep : new Vector2( s, -w ) / rep;
				Face( m, new[] { On( r, i, q.x, q.y ), On( r, i + 1, q.x, q.y ), On( r, i + 1, p.x, p.y ), On( r, i, p.x, p.y ) }, new[] { T( run, along + e ), T( run + len, along + e ), T( run + len, along ), T( run, along ) } ); along += e;
			}
			run += len;
			if ( check ) { float hi = f.p.Max( v => v.y ), g = MathF.Min( Ground( r[i].p.x, r[i].p.y ), MathF.Min( Ground( On( r, i, 2, 0 ).x, On( r, i, 2, 0 ).y ), Ground( On( r, i, -2, 0 ).x, On( r, i, -2, 0 ).y ) ) ) - r[i].p.z - hi; if ( g < 1.5f ) issues.Add( $"tunnel at {r[i].p.x:0},{r[i].p.y:0} cover {g:0.0}" ); }
		}
		if ( f.p.Count > f.top + 1 ) foreach ( var (i, s) in new[] { (0, 1), (r.Length - 1, -1) } ) { float c = f.p[^1].x; Fq( FLOOR, r[i].t * s, On( r, i, -c, 0 ), On( r, i, c, 0 ), On( r, i, c, -.2f ), On( r, i, -c, -.2f ) ); }   // channel stop ends
	} );
}
void Cap( (Vector3 p, Vector3 t)[] r, bool end, List<Vector2> up, string m ) => To( "shell", () => { int i = end ? r.Length - 1 : 0; var c = On( r, i, 0, .6f ); for ( int a = 0; a < up.Count; a++ ) { var p = up[a]; var q = up[(a + 1) % up.Count]; if ( (p - q).Length > .001f ) Fq( m, r[i].t * (end ? -1 : 1), c, On( r, i, p.x, p.y ), On( r, i, q.x, q.y ) ); } } );
void Ribs( (Vector3 p, Vector3 t)[] r, List<Vector2> up, float every, string m, float proud, float width, float from = 1 ) => To( "solid", () => { for ( float i = from; i < r.Length - 1.2f; i += every ) { float k = i; Ring( m, ( q, d ) => On( r, k, q.x, q.y ) + r[(int)k].t * d, up, -proud, .02f, -width / 2, width / 2 ); } } );
void Stream( (Vector3 p, Vector3 t)[] r, float c ) => To( "water", () => { for ( int i = 0; i + 1 < r.Length; i++ ) Quad( WATER, On( r, i, -c, -.09f ), On( r, i, c, -.09f ), On( r, i + 1, c, -.09f ), On( r, i + 1, -c, -.09f ) ); } );

// ---- round things
void Rev( string m, Vector3 o, Vector3 ax, (float r, float d)[] pr, int n = 14 )
{
	ax = ax.Normal; var u = Vector3.Cross( ax, MathF.Abs( ax.z ) > .9f ? V( 1, 0, 0 ) : zUp ).Normal; var w = Vector3.Cross( ax, u ); float rep = repeat.GetValueOrDefault( m, 3.2512f ), run = 0;
	Vector3 P( float a, float r, float d ) => o + ax * d + (u * MathF.Cos( a ) + w * MathF.Sin( a )) * r;
	for ( int k = 0; k + 1 < pr.Length; k++ )
	{
		var (r0, d0) = pr[k]; var (r1, d1) = pr[k + 1]; float s = MathF.Sqrt( (r1 - r0) * (r1 - r0) + (d1 - d0) * (d1 - d0) ), R = MathF.Max( r0, r1 );
		for ( int i = 0; i < n; i++ )
		{
			float a = i * MathF.Tau / n, b = (i + 1) * MathF.Tau / n; var see = P( (a + b) / 2, 1, 0 ) - o; var nrm = see * (d1 - d0) - ax * (r1 - r0);
			var p = r0 < .001f ? new[] { P( a, r0, d0 ), P( b, r1, d1 ), P( a, r1, d1 ) } : r1 < .001f ? new[] { P( a, r0, d0 ), P( b, r0, d0 ), P( a, r1, d1 ) } : new[] { P( a, r0, d0 ), P( b, r0, d0 ), P( b, r1, d1 ), P( a, r1, d1 ) };
			var t = r0 < .001f ? new[] { new Vector2( a * R, run ), new( b * R, run + s ), new( a * R, run + s ) } : r1 < .001f ? new[] { new Vector2( a * R, run ), new( b * R, run ), new( a * R, run + s ) } : new[] { new Vector2( a * R, run ), new( b * R, run ), new( b * R, run + s ), new( a * R, run + s ) };
			if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), nrm ) < 0 ) { p = p.Reverse().ToArray(); t = t.Reverse().ToArray(); }
			Face( m, p, t.Select( v => v / rep ).ToArray() );
		}
		run += s;
	}
}
void Pipe( string m, float r, IEnumerable<Vector3> line, float flange = 0, int n = 10, float bend = 0 )
{
	var l = line.ToList();
	if ( bend > 0 ) { var o = new List<Vector3> { l[0] }; for ( int i = 1; i + 1 < l.Count; i++ ) { var a = l[i] + (l[i - 1] - l[i]).Normal * bend; var b = l[i] + (l[i + 1] - l[i]).Normal * bend; for ( int k = 0; k <= 4; k++ ) { float t = k / 4f; o.Add( a * (1 - t) * (1 - t) + l[i] * 2 * t * (1 - t) + b * t * t ); } } o.Add( l[^1] ); l = o; }
	float rep = repeat.GetValueOrDefault( m, 3.2512f ), run = 0; Vector3 u = default; var rings = new List<(Vector3[] v, float s)>();
	for ( int i = 0; i < l.Count; i++ )
	{
		var t = ((i + 1 < l.Count ? (l[i + 1] - l[i]).Normal : 0) + (i > 0 ? (l[i] - l[i - 1]).Normal : 0)).Normal; if ( i == 0 ) u = Vector3.Cross( t, MathF.Abs( t.z ) > .9f ? V( 1, 0, 0 ) : zUp ).Normal; else run += (l[i] - l[i - 1]).Length;
		u = (u - t * Vector3.Dot( u, t )).Normal; var w = Vector3.Cross( t, u ); var p = l[i]; rings.Add( (Enumerable.Range( 0, n ).Select( k => p + (u * MathF.Cos( k * MathF.Tau / n ) + w * MathF.Sin( k * MathF.Tau / n )) * r ).ToArray(), run) );
	}
	for ( int i = 0; i + 1 < rings.Count; i++ ) for ( int k = 0; k < n; k++ ) { int e = (k + 1) % n; float c = r * MathF.Tau / n; Face( m, new[] { rings[i].v[k], rings[i].v[e], rings[i + 1].v[e], rings[i + 1].v[k] }, new[] { new Vector2( rings[i].s, k * c ) / rep, new Vector2( rings[i].s, (k + 1) * c ) / rep, new Vector2( rings[i + 1].s, (k + 1) * c ) / rep, new Vector2( rings[i + 1].s, k * c ) / rep } ); }
	if ( flange > 0 ) { float next = flange / 2, s = 0; for ( int i = 1; i < l.Count; i++ ) { float e = (l[i] - l[i - 1]).Length; var t = (l[i] - l[i - 1]).Normal; while ( next < s + e ) { Rev( m, l[i - 1] + t * (next - s - .05f), t, new[] { (r, 0f), (r * 1.32f, 0f), (r * 1.32f, .1f), (r, .1f) }, n ); next += flange; } s += e; } }
}
IEnumerable<Vector3> Along( (Vector3 p, Vector3 t)[] r, float x, float z, float a = 0, float b = 1e9f ) { b = MathF.Min( b, r.Length - 1 ); yield return On( r, a, x, z ); for ( int i = (int)a + 1; i < b; i++ ) yield return On( r, i, x, z ); yield return On( r, b, x, z ); }
void Tray( (Vector3 p, Vector3 t)[] r, float x, float z, float w = .34f ) => To( "trim", () => { for ( int i = 0; i + 1 < r.Length; i++ ) { Quad( GALV, On( r, i, x - w / 2, z ), On( r, i, x + w / 2, z ), On( r, i + 1, x + w / 2, z ), On( r, i + 1, x - w / 2, z ) ); Quad( GALV, On( r, i, x + w / 2, z ), On( r, i, x - w / 2, z ), On( r, i + 1, x - w / 2, z ), On( r, i + 1, x + w / 2, z ) ); foreach ( int s in new[] { -1, 1 } ) Bar( GALV, On( r, i, x + s * w / 2, z + .035f ), On( r, i + 1, x + s * w / 2, z + .035f ), .012f, .07f ); } } );

// ---- fittings
Rotation Out( Vector3 n ) => Rotation.LookAt( MathF.Abs( n.z ) > .9f ? V( 1, 0, 0 ) : zUp, n );   // model whose +Z leaves the surface
float Yaw( Vector3 n ) => MathF.Atan2( n.y, n.x ) * 180 / MathF.PI;
Color COOL = new( .84f, .94f, 1f ), WARM = new( 1f, .76f, .48f );
void Light( Vector3 at, float r, Color c, float k ) { Lamp( at, r, c * k, cur ); lamps++; }
void Strip( Vector3 at, Vector3 dir, float len, bool warm, float r, float k, bool lit = true )
{   // ceiling batten: housing, end brackets and diffuser
	dir = dir.Normal; To( "trim", () => { Bar( WHITE, at - dir * len / 2 + zUp * -.03f, at + dir * len / 2 + zUp * -.03f, .17f, .06f ); } );
	To( lit ? warm ? "gloww" : "glowc" : "grey", () => Bar( lit ? GLOW : PAINTM, at - dir * (len / 2 - .05f) + zUp * -.085f, at + dir * (len / 2 - .05f) + zUp * -.085f, .11f, .05f ) );
	if ( lit && r > 0 ) Light( at + zUp * -.45f, r, warm ? WARM : COOL, k );
}
void Bulkhead( Vector3 at, Vector3 n, float r, float k, bool warm = true ) { Put( "bulkhead_light", at, 0, cur, 1.3f, Out( n ), false ); To( warm ? "gloww" : "glowc", () => { var s = Vector3.Cross( zUp, n ).Normal; var c = at + n * .185f; Fq( GLOW, n, c - s * .09f - zUp * .05f, c + s * .09f - zUp * .05f, c + s * .09f + zUp * .05f, c - s * .09f + zUp * .05f ); } ); if ( r > 0 ) Light( at + n * .5f, r, warm ? WARM : COOL, k ); }
void Mark( string m, Vector3 at, Vector3 n, float w, float h ) => To( "decal", () => { var s = MathF.Abs( n.z ) > .9f ? V( 1, 0, 0 ) : Vector3.Cross( zUp, n ).Normal; var u = Vector3.Cross( n, s ).Normal; var o = at + n * .012f; Face( m, new[] { o - s * w / 2 - u * h / 2, o + s * w / 2 - u * h / 2, o + s * w / 2 + u * h / 2, o - s * w / 2 + u * h / 2 }, new[] { new Vector2( 0, 1 ), new( 1, 1 ), new( 1, 0 ), new( 0, 0 ) } ); } );
void Text( Vector3 at, Vector3 n, string t, float cap, Color c ) { var g = new GameObject( true, "Text" ); g.Parent = cur; g.WorldPosition = at * U; g.WorldRotation = Rotation.LookAt( -n, zUp ); var x = g.Components.Create<TextRenderer>(); x.Text = t; x.FontSize = 64; x.FontWeight = 600; x.Scale = cap * .843f; x.Color = c; }
void Sign( Vector3 at, Vector3 n, string t, float w, float h, float cap, string bin = "signb" ) { To( bin, () => { var s = Vector3.Cross( zUp, n ).Normal; Bar( PAINTM, at + n * .02f - s * w / 2, at + n * .02f + s * w / 2, .025f, h ); } ); Text( at + n * .045f, n, t, cap, bin == "signw" ? new Color( .06f, .06f, .07f ) : new Color( .95f, .95f, .92f ) ); }
void Wheel( Vector3 at, Vector3 n, float s = 1.6f ) => Put( WHEEL, at, 0, cur, s, Out( n ), false, new Color( .75f, .16f, .12f ) );
void Door( Vector3 at, Vector3 dir, float open = 100, float s = .85f, string sign = null )
{   // frame in the opening, leaf standing open; at = floor centre
	float yaw = Yaw( dir ); var side = V( -dir.y, dir.x, 0 ); Put( FRAME, at, yaw, cur, s ); Put( DOORA, at + side * (24.4f * s / U) + dir * .06f, yaw + open, cur, s );
	if ( sign != null ) Sign( at + zUp * 2.62f - dir * .02f, -dir, sign, 1.3f, .26f, .1f );
}
void Rail( Vector3 a, Vector3 b, float h = 1.05f ) { To( "trim", () => { float len = (b - a).Length; int n = Math.Max( 1, (int)MathF.Round( len / 1.2f ) ); for ( int i = 0; i <= n; i++ ) { var p = a + (b - a) * i / n; Bar( GALV, p, p + zUp * h, .05f, .05f ); } } ); To( "pipe", () => { foreach ( float z in new[] { h, h * .52f } ) Pipe( GALV, .024f, new[] { a + zUp * z, b + zUp * z }, 0, 8 ); } );
	var g = new GameObject( true, "Rail collision" ); g.Parent = cur; g.WorldPosition = ((a + b) / 2 + zUp * h / 2) * U; g.WorldRotation = Rotation.LookAt( b - a, zUp ); var c = g.Components.Create<BoxCollider>(); c.Scale = V( (b - a).Length, .06f, h ) * U; c.Static = true; }
void Rungs( Vector3 foot, Vector3 n, float h ) => To( "trim", () => { var s = Vector3.Cross( zUp, n ).Normal * .22f; foreach ( int k in new[] { -1, 1 } ) Bar( RUST, foot + s * k + n * .14f, foot + s * k + n * .14f + zUp * h, .05f, .02f ); for ( float z = .25f; z < h; z += .3f ) Bar( RUST, foot - s + n * .14f + zUp * z, foot + s + n * .14f + zUp * z, .025f, .025f ); for ( float z = .5f; z < h; z += 1.6f ) foreach ( int k in new[] { -1, 1 } ) Bar( RUST, foot + s * k + zUp * z, foot + s * k + n * .14f + zUp * z, .03f, .03f ); } );
void Shaftlet( float x, float y, float z, float h, string m ) { Room( x - .45f, y - .45f, x + .45f, y + .45f, z, z + h, m, null, CHECKER, new (char, float, List<Vector2>, float)[0], null, false ); }
void Culvert( Vector3 at, Vector3 dir, float w, string m )
{   // barred side drain: short bore, bars, black end
	var up = ArchUp( w, w * .45f, w * .95f, 8 ); var r = new[] { (at, dir), (at + dir * 3, dir), (at + dir * 6 + zUp * .1f, dir) }; Tunnel( r, Prof( up, _ => m, FLOOR, 0 ), false ); Cap( r, true, up, BRICKD );
	To( "solid", () => { for ( float x = -w / 2 + .14f; x < w / 2; x += .15f ) { float h = w * .45f + w * .5f * MathF.Sqrt( MathF.Max( 0, 1 - 4 * x * x / w / w ) ); Bar( RUST, On( r, .06f, x, -.02f ), On( r, .06f, x, h ), .03f, .03f ); } Bar( RUST, On( r, .06f, -w / 2, w * .4f ), On( r, .06f, w / 2, w * .4f ), .05f, .02f ); } );
	Mark( DIRT, at - dir * .001f - zUp * .3f, -dir, w, .7f );
}
void VolumeDsp( float x0, float y0, float x1, float y1, float z0, float z1, string preset )
{
	var g = new GameObject( true, "Reverb " + preset ); g.Parent = cur; g.WorldPosition = V( (x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2 ) * U; var h = V( MathF.Abs( x1 - x0 ), MathF.Abs( y1 - y0 ), z1 - z0 ) * U / 2; var d = g.Components.Create<DspVolume>();
	d.SceneVolume = new Sandbox.Volumes.SceneVolume { Type = Sandbox.Volumes.SceneVolume.VolumeTypes.Box, Box = new BBox( -h, h ) }; d.Dsp = preset;
}
void TunnelDsp( (Vector3 p, Vector3 t)[] r, string preset ) { for ( int i = 0; i + 1 < r.Length; i += 6 ) { var s = r.Skip( i ).Take( 7 ).Select( q => q.p ).ToArray(); VolumeDsp( s.Min( p => p.x ), s.Min( p => p.y ) - 1.5f, s.Max( p => p.x ), s.Max( p => p.y ) + 1.5f, s.Min( p => p.z ) - .5f, s.Max( p => p.z ) + 3.5f, preset ); } }
void Pump( Vector3 at, float yaw )
{   // end-suction pump on a plinth: motor, coupling guard, volute, risers
	var f = Rotation.FromYaw( yaw ).Forward; var s = V( -f.y, f.x, 0 ); void B( string m, float a0, float a1, float b0, float b1, float z0, float z1 ) { var c = at + f * (a0 + a1) / 2 + zUp * (z0 + z1) / 2; Bar( m, c - f * (a1 - a0) / 2, c + f * (a1 - a0) / 2, b1 - b0, z1 - z0 ); }
	To( "solid", () => { B( TRIM, -1.25f, 1.15f, -.5f, .5f, 0, .22f ); B( GALV, -1.05f, .95f, -.36f, .36f, .22f, .32f ); } );
	To( "blue", () => { Rev( PAINTM, at - f * 1.0f + zUp * .72f, f, new[] { (0f, 0f), (.24f, 0f), (.3f, .06f), (.3f, .2f), (.33f, .2f), (.33f, .24f), (.3f, .24f), (.3f, .42f), (.33f, .42f), (.33f, .46f), (.3f, .46f), (.3f, .78f), (.2f, .86f), (.1f, .9f), (.1f, 1.2f), (.26f, 1.24f), (.44f, 1.3f), (.44f, 1.56f), (.3f, 1.62f), (.2f, 1.7f), (.2f, 1.86f), (.28f, 1.86f), (.28f, 1.94f), (0f, 1.94f) }, 16 ); } );
	To( "trim", () => B( GALV, -.72f, -.5f, -.12f, .12f, 1.0f, 1.16f ) );
}
void Stairs( float x0, float y0, float zt, float h )
{   // four flights of ten risers in a 2.9 x 5.6 m shaft; the top landing is the building slab
	float w = 1.32f, lx = 2.9f, land = 1.45f, tread = .3f;
	for ( int f = 0; f < 4; f++ )
	{
		float z = zt - f * 10 * h; bool north = f % 2 == 0; float a = north ? x0 : x0 + lx - w, b = a + w;
		To( "solid", () =>
		{
			for ( int k = 1; k < 10; k++ )
			{
				float ya = north ? y0 + land + (k - 1) * tread : y0 + 5.6f - land - k * tread, top = z - k * h; Box( TRIM, V( a, ya, top - .3f ), V( b, ya + tread, top ) );
			}
			if ( f < 3 ) { float top = z - 10 * h; Box( FLOOR, V( x0, north ? y0 + 5.6f - land : y0, top - .22f ), V( x0 + lx, north ? y0 + 5.6f : y0 + land, top ) ); }
		} );
		To( "yellow", () => { for ( int k = 0; k < 10; k++ ) { float e = north ? y0 + land + k * tread : y0 + 5.6f - land - k * tread, top = z - k * h + .004f; float y1 = north ? e - .05f : e + .05f; Quad( PAINTM, V( a + .06f, MathF.Min( e, y1 ), top ), V( b - .06f, MathF.Min( e, y1 ), top ), V( b - .06f, MathF.Max( e, y1 ), top ), V( a + .06f, MathF.Max( e, y1 ), top ) ); } } );
		float ys = north ? y0 + land : y0 + 5.6f - land, ye = north ? y0 + 5.6f - land : y0 + land, inner = north ? b + .02f : a - .02f, wall = north ? a + .06f : b - .06f;
		To( "trim", () => { for ( int k = 0; k <= 3; k++ ) { var p = V( inner, ys + (ye - ys) * k / 3, z - 10 * h * k / 3 ); Bar( GALV, p - zUp * .25f, p + zUp * 1f, .045f, .045f ); } } );
		To( "pipe", () => { foreach ( float r in new[] { 1f, .55f } ) Pipe( GALV, .022f, new[] { V( inner, ys, z + r ), V( inner, ye, z - 10 * h + r ) }, 0, 8 ); Pipe( GALV, .022f, new[] { V( wall, ys, z + .95f ), V( wall, ye, z - 10 * h + .95f ) }, 0, 8 ); } );
	}
}
// Two-skin above-ground walls with openings (side, centre, width, sill, head).
void House( float x0, float y0, float x1, float y1, float t, float z0, float z1, string outer, string inner, (char s, float c, float w, float a, float b)[] open, float eave = 0 )
{
	(char, float, List<Vector2>, float)[] O() => open.Select( o => (o.s, o.c, RectUp( o.w, o.b - o.a ), o.a) ).ToArray();
	Room( x0 + t, y0 + t, x1 - t, y1 - t, z0, z1, inner, null, null, O(), null, false );
	To( "shell", () =>
	{
		foreach ( var (s, a, b) in new[] { ('N', new Vector2( x1, y1 ), new Vector2( x0, y1 )), ('E', new Vector2( x1, y0 ), new Vector2( x1, y1 )), ('S', new Vector2( x0, y0 ), new Vector2( x1, y0 )), ('W', new Vector2( x0, y1 ), new Vector2( x0, y0 )) } )
			Wall( outer, a, b, z0, z1 + eave, open.Where( o => o.s == s ).Select( o => (s == 'N' ? x1 - o.c : s == 'E' ? o.c - y0 : s == 'S' ? o.c - x0 : y1 - o.c, RectUp( o.w, o.b - o.a ), o.a) ) );
		foreach ( var o in open )
		{
			bool ns = o.s is 'N' or 'S'; float d0 = o.s switch { 'N' => y1 - t, 'S' => y0, 'E' => x1 - t, _ => x0 }; Vector3 P( float c, float d, float z ) => ns ? V( o.c + c, d, z ) : V( d, o.c + c, z ); float h = o.w / 2, d1 = d0 + t; var cx = P( h, d0, 0 ) - P( 0, d0, 0 );
			Fq( TRIM, cx, P( -h, d0, o.a ), P( -h, d1, o.a ), P( -h, d1, o.b ), P( -h, d0, o.b ) ); Fq( TRIM, -cx, P( h, d0, o.a ), P( h, d1, o.a ), P( h, d1, o.b ), P( h, d0, o.b ) );
			Fq( TRIM, -zUp, P( -h, d0, o.b ), P( h, d0, o.b ), P( h, d1, o.b ), P( -h, d1, o.b ) ); Fq( TRIM, zUp, P( -h, d0, o.a ), P( h, d0, o.a ), P( h, d1, o.a ), P( -h, d1, o.a ) );
		}
	} );
}
void Slab( string m, float x0, float y0, float x1, float y1, float z0, float z1, float hx0, float hy0, float hx1, float hy1 ) => To( "solid", () => { Box( m, V( x0, y0, z0 ), V( x1, hy0, z1 ) ); Box( m, V( x0, hy1, z0 ), V( x1, y1, z1 ) ); Box( m, V( x0, hy0, z0 ), V( hx0, hy1, z1 ) ); Box( m, V( hx1, hy0, z0 ), V( x1, hy1, z1 ) ); } );
void Window( float c, float d, bool ns, float w, float a, float b, Vector3 n )
{   // steel louvred window: frame, mullion, glazing below, louvres above
	Vector3 P( float u, float z, float k = 0 ) => (ns ? V( c + u, d, z ) : V( d, c + u, z )) + n * k; float h = w / 2, mid = a + (b - a) * .62f;
	To( "dark", () => { foreach ( float z in new[] { a + .03f, mid, b - .03f } ) Bar( PAINTM, P( -h, z ), P( h, z ), .07f, .06f ); for ( int i = 0; i <= 3; i++ ) { float u = -h + .03f + (w - .06f) * i / 3; Bar( PAINTM, P( u, a ), P( u, b ), .06f, .05f ); } for ( float z = mid + .1f; z < b - .06f; z += .09f ) Fq( PAINTM, n + zUp, P( -h, z, .05f ), P( h, z, .05f ), P( h, z + .08f, -.04f ), P( -h, z + .08f, -.04f ) ); } );
	To( "shell", () => { Fq( GLASS, n, P( -h, a ), P( h, a ), P( h, mid ), P( -h, mid ) ); Fq( GLASS, -n, P( -h, a, -.01f ), P( h, a, -.01f ), P( h, mid, -.01f ), P( -h, mid, -.01f ) ); } );
}
//#AREAS
return new { faceTotal, lamps, issues = issues.Distinct().Take( 20 ), seconds = clock.Elapsed.TotalSeconds };
