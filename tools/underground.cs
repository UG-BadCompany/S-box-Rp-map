// Underground Network: city stair pavilion, storm drains, brick culvert, cistern, shelter, deep store hall, ramp and pump station.
// Needs tools/holes.json applied by world.cs. Metres, X east, Y north. Floor falls from 36.0 (city) to 29.5 (Foundry).
string L( string s ) => "materials/sbox/" + s + ".vmat";
string ROUGH = L( "wall/concrete_rough_a" ), PAINTC = L( "wall/concrete_painted_c" ), PAINTB = L( "wall/concrete_painted_b" ), CREAM = L( "wall/concrete_painted_a" ), GREENB = L( "wall/block_b" ), BLOCK = L( "wall/block_c2" ), BLOCKA = L( "wall/block_a" ), BLOCKA2 = L( "wall/block_a2" ), BLOCKC = L( "wall/block_c" ), RUST = L( "trimsheets/metal/rust_trim" ), GLOW = L( "fx/light_100" ), GLASS = L( "glass/glass_a" ), CORR = L( "metal/corrugated_wall_b_rust_blend" ), DRAIN = L( "floor/floor_drain_a" );
const string BARE = "concretebare01blenddirt", BOARD = "concrete_ceiling", GRID = "concrete_c_damaged_hs", PANEL = "concrete_hs_01", TRIM = "concrete_trim_02", FLOOR = "floor_concrete_a", POL = "concrete_pol_01", BRICK = "wall_brick_e", BRICKR = "wall_brick_b", BRICKO = "wall_brick_older_bottom_dirt", BRICKD = "wall_brick_c", STONE = "stonebricktile01dirty", GALV = "metal_trim_galvanized", WHITE = "metal_trim_painted_01", PAINTM = "metal_painted_c", CHECKER = "steel_diamond_plate_blend_a", WATER = "materials/sbox/glass/glass_a.vmat", ASPH = "floor_asphalt_b", BITU = "roof_bitumen_panels",
	LEAK = "decal_leak_a", STAIN = "decal_stain_a", LIQ = "decal_liquid_a", DIRT = "decal_dirt_a";
await Mats( ROUGH, PAINTC, PAINTB, CREAM, GREENB, BLOCK, BLOCKA, BLOCKA2, BLOCKC, RUST, GLOW, GLASS, CORR, DRAIN, BARE, BOARD, GRID, PANEL, TRIM, FLOOR, POL, BRICK, BRICKR, BRICKO, BRICKD, STONE, GALV, WHITE, PAINTM, CHECKER, WATER, ASPH, BITU, LEAK, STAIN, LIQ, DIRT );
string IND = "models/sbox/industrial/", LOCK = IND + "lockers/locker_group_01.vmdl", EXT = IND + "fire_extinguisher/fire_extinguisher.vmdl", GAS = IND + "gas_cylinder/gas_cylinder_01a.vmdl", PARTS = IND + "parts_drawers/parts_drawers.vmdl", WHEEL = IND + "modular_pipe_kit/m_pipe_valve_wheel.vmdl", DRUM = "models/sbox/warehouse/oil_drums/oil_drum_a.vmdl", CRATE = "models/sbox/warehouse/woodencrates/woodencrate_01.vmdl", DOORA = "models/sbox/doors/door_metal_a/door_metal_a.vmdl", FRAME = "models/sbox/doors/doorframes/doorframe_metal_single.vmdl", FRAME2 = "models/sbox/doors/doorframes/doorframe_metal_double.vmdl", CHAIR = "models/sbox/home/metal_chair/metal_chair.vmdl", BED = "models/sbox/home/metal_bed_frame_01/metal_bed_frame_01.vmdl", MATT = "models/sbox/home/single_mattress/single_mattress.vmdl", PALLET = "models/sbox/warehouse/wooden_pallet/pallet.vmdl", BOLL = "models/sbox/street/parking_bollard/parking_bollard.vmdl", LADDERM = IND + "metal_ladder_01/metal_ladder_01.vmdl";
await Models( string.Join( " ", LOCK, EXT, GAS, PARTS, WHEEL, DRUM, CRATE, DOORA, FRAME, FRAME2, CHAIR, BED, MATT, PALLET, LADDERM, BOLL ) + " bulkhead_light electricalindustrialpanel1 electricalindustrialpanel2 electricalmeter junction_box_a street_cabinet_medium toolchest modern_shelving_a6 wooden_desk_01 old_bench storage_box_01 weapon_crate brick_scatter_01 debris_concrete_chunk_07 lantern water_drum_01 book_01 clipsign01 dangersign01 dangersign02 warehousenoticesign electricalleverold cablefloor01 wall_vent_a_32 ceiling_vent_a skip step_ladder_02 brickchunk01 fire_exit_light square_metal_stack pipe_stack emergencystop aircon_unit_large_64x64_a" );
repeat[ROUGH] = 3.2f; repeat[BRICK] = repeat[BRICKR] = repeat[BRICKO] = repeat[BRICKD] = 2.3f; repeat[ASPH] = 4; repeat[WATER] = 6; repeat[RUST] = 1.6f; repeat[GALV] = 1.6f; repeat[WHITE] = 2; repeat[STONE] = 2.4f;

var root = Root( "Underground Network" ); GameObject cur = root; int lamps = 0; var issues = new List<string>();
Vector3 V( float x, float y, float z ) => new( x, y, z );
var zUp = Vector3.Up;

// ---- buckets: name -> collision, smoothing, tint, shadows
var kinds = new Dictionary<string, (bool solid, float smooth, Color tint, bool shadow)> {
	["shell"] = (true, 40, Color.White, true), ["solid"] = (true, 0, Color.White, true), ["round"] = (true, 50, Color.White, true), ["trim"] = (false, 0, Color.White, false), ["pipe"] = (false, 50, Color.White, false),
	["cover"] = (false, 0, Color.White, true), ["green"] = (false, 50, new Color( .36f, .5f, .42f ), false), ["blue"] = (true, 50, new Color( .3f, .45f, .62f ), true), ["red"] = (false, 50, new Color( .62f, .16f, .12f ), false), ["yellow"] = (false, 0, new Color( .95f, .7f, .1f ), false), ["dark"] = (false, 0, new Color( .22f, .22f, .23f ), false), ["grey"] = (true, 0, new Color( .52f, .56f, .56f ), true),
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

bool skin = true; var above = new Dictionary<string, string> { [PAINTC] = CREAM, [BLOCK] = BLOCKC, [BLOCKA] = BLOCKA2, [BRICKO] = BRICK };
// ---- walls seen from inside: a on the left, b on the right
void Wall( string m, Vector2 a, Vector2 b, float z0, float z1, IEnumerable<(float u, List<Vector2> up, float zf)> holes, float uvz = float.NaN )
{
	float len = (b - a).Length, rep = repeat.GetValueOrDefault( m, 3.2512f ), zb = float.IsNaN( uvz ) ? z0 : uvz; var d = (b - a) / len;
	void Piece( float u0, float za0, float zb0, float u1, float za1, float zb1 )
	{
		if ( u1 - u0 < .002f || MathF.Max( zb0 - za0, zb1 - za1 ) < .002f ) return;
		if ( above.TryGetValue( m, out var hi ) && MathF.Min( zb0, zb1 ) > zb + rep + .01f )
		{   // painted dado and dirt line belong to the bottom lift only
			float cut = zb + rep; if ( MathF.Max( za0, za1 ) < cut ) { Piece( u0, za0, cut, u1, za1, cut ); za0 = za1 = cut; }
			Wallp( hi, u0, za0, zb0, u1, za1, zb1 ); return;
		}
		Wallp( m, u0, za0, zb0, u1, za1, zb1 );
	}
	void Wallp( string m, float u0, float za0, float zb0, float u1, float za1, float zb1 )
	{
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
	if ( skin ) To( "cover", () =>
	{
		float up = check ? .3f : 0; if ( check ) Quad( FLOOR, V( x0 - .3f, y0 - .3f, z1 + .3f ), V( x1 + .3f, y0 - .3f, z1 + .3f ), V( x1 + .3f, y1 + .3f, z1 + .3f ), V( x0 - .3f, y1 + .3f, z1 + .3f ) );
		Wall( FLOOR, new Vector2( x1 + .3f, y0 - .3f ), new Vector2( x1 + .3f, y1 + .3f ), z0 - .2f, z1 + up, open.Where( o => o.s == 'E' ).Select( o => (o.c - y0 + .3f, o.up, o.zf) ) );
		Wall( FLOOR, new Vector2( x0 - .3f, y0 - .3f ), new Vector2( x1 + .3f, y0 - .3f ), z0 - .2f, z1 + up, open.Where( o => o.s == 'S' ).Select( o => (o.c - x0 + .3f, o.up, o.zf) ) );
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
		for ( int i = 0; skin && i + 1 < r.Length; i++ ) for ( int a = 0; a < f.top; a++ )
		{   // outer skin, 0.25 m outside the lining
			Vector2 O( Vector2 q ) => new( q.x * (1 + .5f / (f.p[0].x * 2)), q.y < .01f ? -.3f : q.y + .25f ); var p = O( f.p[a] ); var q = O( f.p[a + 1] ); if ( (p - q).Length < .001f ) continue;
			int I = i; To( "cover", () => Quad( FLOOR, On( r, I, p.x, p.y ), On( r, I + 1, p.x, p.y ), On( r, I + 1, q.x, q.y ), On( r, I, q.x, q.y ) ) );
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
void Light( Vector3 at, float r, Color c, float k ) { Lamp( at, r * 1.15f, c * k * 1.55f, cur ); lamps++; }
GameObject Kit( string choices, Vector3 at, float yaw = 0, float near = 12, bool solid = true ) => KitAny( choices, at, yaw, cur, near, solid );   // kit model, front along -y at yaw 0
void Strip( Vector3 at, Vector3 dir, float len, bool warm, float r, float k, bool lit = true ) { Kit( "light_tube:grey", at, Yaw( dir ), 1, false ); if ( lit && r > 0 ) Light( at + zUp * -.45f, r, warm ? WARM : COOL, k ); }
void Bulkhead( Vector3 at, Vector3 n, float r, float k, bool warm = true ) { if ( n.z < -.9f ) Kit( "light_mine_cage", at, 0, 1, false ); else Kit( warm ? "light_wall_ship:grey" : "light_wall_ship:red", at, Yaw( n ) + 90, 1, false ); if ( r > 0 ) Light( at + n * .5f, r, warm ? WARM : COOL, k ); }
void Mark( string m, Vector3 at, Vector3 n, float w, float h ) => To( "decal", () => { var s = MathF.Abs( n.z ) > .9f ? V( 1, 0, 0 ) : Vector3.Cross( zUp, n ).Normal; var u = Vector3.Cross( n, s ).Normal; var o = at + n * .012f; Face( m, new[] { o - s * w / 2 - u * h / 2, o + s * w / 2 - u * h / 2, o + s * w / 2 + u * h / 2, o - s * w / 2 + u * h / 2 }, new[] { new Vector2( 0, 1 ), new( 1, 1 ), new( 1, 0 ), new( 0, 0 ) } ); } );
void Text( Vector3 at, Vector3 n, string t, float cap, Color c ) { var g = new GameObject( true, "Text" ); g.Parent = cur; g.WorldPosition = at * U; g.WorldRotation = Rotation.LookAt( -n, zUp ); var x = g.Components.Create<TextRenderer>(); x.Text = t; x.FontSize = 64; x.FontWeight = 600; x.Scale = cap * .843f; x.Color = c; }
void Sign( Vector3 at, Vector3 n, string t, float w, float h, float cap, string bin = "signb" ) { cap = MathF.Min( cap, (w - .08f) / (t.Split( '\n' ).Max( q => q.Length ) * .83f) ); To( bin, () => { var s = Vector3.Cross( zUp, n ).Normal; Bar( PAINTM, at + n * .02f - s * w / 2, at + n * .02f + s * w / 2, .025f, h ); } ); Text( at + n * .045f, n, t, cap, bin == "signw" ? new Color( .06f, .06f, .07f ) : new Color( .95f, .95f, .92f ) ); }
void Wheel( Vector3 at, Vector3 n, float s = 1.6f ) => Put( WHEEL, at, 0, cur, s, Out( n ), false, new Color( .75f, .16f, .12f ) );
void Door( Vector3 at, Vector3 dir, float open = 100, float s = .85f, string sign = null )
{   // frame in the opening, leaf standing open; at = floor centre
	float yaw = Yaw( dir ); var side = V( -dir.y, dir.x, 0 ); Put( FRAME, at, yaw, cur, s ); var leaf = Put( DOORA, at + side * (24.4f * s / U) + dir * .06f, yaw + open, cur, s );
	foreach ( var c in leaf.Components.GetAll<ModelCollider>() ) c.Static = false; var h = leaf.Components.Create<Sandbox.Mapping.Door>(); h.TargetAngle = -open; h.OpenAwayFromPlayer = false; h.AutoClose = false;
	if ( sign != null ) Sign( at + zUp * 2.62f - dir * .31f, -dir, sign, 1.3f, .26f, .1f );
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
var probes = new List<(GameObject parent, Vector3 at, BBox box, int pri)>();
void VolumeDsp( float x0, float y0, float x1, float y1, float z0, float z1, string preset, bool probe = true )
{
	if ( probe ) { var c = V( (x0 + x1) / 2, (y0 + y1) / 2, z0 + (z1 - z0) * .55f ); probes.Add( (cur, c, new BBox( (V( x0 - .2f, y0 - .2f, z0 - .3f ) - c) * U, (V( x1 + .2f, y1 + .2f, z1 + .3f ) - c) * U), 2) ); }
	var g = new GameObject( true, "Reverb " + preset ); g.Parent = cur; g.WorldPosition = V( (x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2 ) * U; var h = V( MathF.Abs( x1 - x0 ), MathF.Abs( y1 - y0 ), z1 - z0 ) * U / 2; var d = g.Components.Create<DspVolume>();
	d.SceneVolume = new Sandbox.Volumes.SceneVolume { Type = Sandbox.Volumes.SceneVolume.VolumeTypes.Box, Box = new BBox( -h, h ) }; d.Dsp = preset;
}
void TunnelDsp( (Vector3 p, Vector3 t)[] r, string preset ) { for ( int i = 0; i + 1 < r.Length; i += 6 ) { var s = r.Skip( i ).Take( 7 ).Select( q => q.p ).ToArray(); VolumeDsp( s.Min( p => p.x ), s.Min( p => p.y ) - 1.5f, s.Max( p => p.x ), s.Max( p => p.y ) + 1.5f, s.Min( p => p.z ) - .5f, s.Max( p => p.z ) + 3.5f, preset, false ); }
	var m = r[r.Length / 2].p + zUp * 1.7f; probes.Add( (cur, m, new BBox( (V( r.Min( q => q.p.x ), r.Min( q => q.p.y ) - 2.2f, r.Min( q => q.p.z ) - .3f ) - m) * U, (V( r.Max( q => q.p.x ), r.Max( q => q.p.y ) + 2.2f, r.Max( q => q.p.z ) + 3.3f ) - m) * U), 1) ); }
void Pump( Vector3 at, float yaw ) => Kit( at.x < 0 ? "pump_end_suction" : "pump_end_suction:green", at, yaw, 1 );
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
	skin = false; Room( x0 + t, y0 + t, x1 - t, y1 - t, z0, z1, inner, null, null, O(), null, false ); skin = true;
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
var none = new (char s, float c, List<Vector2> up, float zf)[0];
var doorUp = RectUp( 1.21f, 2.42f );
(Vector3 p, Vector3 t)[] Straight( float x0, float y0, float x1, float y1, float z ) => new[] { (V( x0, y0, z ), V( x1 - x0, y1 - y0, 0 ).Normal), (V( x1, y1, z ), V( x1 - x0, y1 - y0, 0 ).Normal) };
void Link( float x0, float y0, float x1, float y1, float z, List<Vector2> up, string m = null ) => Tunnel( Straight( x0, y0, x1, y1, z ), Prof( up, _ => m ?? ROUGH, FLOOR, 0 ), false );
var N = V( 0, 1, 0 ); var S = V( 0, -1, 0 ); var E = V( 1, 0, 0 ); var W = V( -1, 0, 0 );

// ---------------------------------------------------------------- 1. City pavilion and service level
Area( "City access pavilion", () =>
{
	const float zt = 43.15f, x0 = -196.45f, y0 = -137.6f, X0 = -199.1f, Y0 = -141.2f, X1 = -190.9f, Y1 = -129.8f, top = 46.75f;
	Slab( STONE, X0 - 1.4f, Y0 - 1.6f, X1 + 1.4f, Y1 + 1.2f, 42.6f, zt, x0, y0 + 1.45f, x0 + 2.9f, y0 + 5.6f );
	To( "solid", () => { foreach ( var (a, b, c, d) in new[] { (X0 - 1.55f, Y0 - 1.75f, X1 + 1.55f, Y0 - 1.6f), (X0 - 1.55f, Y1 + 1.2f, X1 + 1.55f, Y1 + 1.35f), (X0 - 1.55f, Y0 - 1.6f, X0 - 1.4f, Y1 + 1.2f), (X1 + 1.4f, Y0 - 1.6f, X1 + 1.55f, Y1 + 1.2f) } ) Box( TRIM, V( a, b, 42.4f ), V( c, d, zt + .02f ) ); } );
	House( X0, Y0, X1, Y1, .35f, zt, top, BRICKR, PAINTC, new[] { ('S', -195f, 1.21f, zt, zt + 2.42f), ('S', -197.5f, 1.3f, zt + 1.5f, zt + 2.7f), ('S', -192.5f, 1.3f, zt + 1.5f, zt + 2.7f), ('W', -138.4f, 1.8f, zt + 1.6f, zt + 2.8f), ('W', -134f, 1.8f, zt + 1.6f, zt + 2.8f), ('E', -138.4f, 1.8f, zt + 1.6f, zt + 2.8f), ('E', -134f, 1.8f, zt + 1.6f, zt + 2.8f), ('N', -195f, 2.4f, zt + 1.6f, zt + 2.8f) }, .55f );
	Window( -197.5f, Y0 + .16f, true, 1.3f, zt + 1.5f, zt + 2.7f, S ); Window( -192.5f, Y0 + .16f, true, 1.3f, zt + 1.5f, zt + 2.7f, S ); Window( -195, Y1 - .16f, true, 2.4f, zt + 1.6f, zt + 2.8f, N );
	foreach ( float y in new[] { -138.4f, -134f } ) { Window( y, X0 + .16f, false, 1.8f, zt + 1.6f, zt + 2.8f, W ); Window( y, X1 - .16f, false, 1.8f, zt + 1.6f, zt + 2.8f, E ); }
	To( "solid", () =>
	{
		void Band( string m, float o, float za, float zb, float gap0 = 0, float gap1 = 0 ) { if ( gap1 > gap0 ) { Box( m, V( X0 - o, Y0 - o, za ), V( gap0, Y0 + .01f, zb ) ); Box( m, V( gap1, Y0 - o, za ), V( X1 + o, Y0 + .01f, zb ) ); } else Box( m, V( X0 - o, Y0 - o, za ), V( X1 + o, Y0 + .01f, zb ) ); Box( m, V( X0 - o, Y1 - .01f, za ), V( X1 + o, Y1 + o, zb ) ); Box( m, V( X0 - o, Y0, za ), V( X0 + .01f, Y1, zb ) ); Box( m, V( X1 - .01f, Y0, za ), V( X1 + o, Y1, zb ) ); }
		Band( TRIM, .07f, zt, zt + .55f, -195.72f, -194.28f ); Band( TRIM, .09f, zt + 3.05f, zt + 3.25f ); Band( TRIM, .14f, top + .5f, top + .64f );
		foreach ( float x in new[] { X0, X1 } ) foreach ( float y in new[] { Y0, Y1 } ) { float sx = x == X0 ? -.1f : .1f, sy = y == Y0 ? -.1f : .1f; Box( BRICKR, V( MathF.Min( x + sx, x - sx * 6 ), MathF.Min( y + sy, y - sy * 6 ), zt + .55f ), V( MathF.Max( x + sx, x - sx * 6 ), MathF.Max( y + sy, y - sy * 6 ), zt + 3.05f ) ); }
		Box( BITU, V( X0 + .3f, Y0 + .3f, top ), V( X1 - .3f, Y1 - .3f, top + .18f ) );                       // roof deck behind the parapet
		foreach ( var (a, b, c, d) in new[] { (X0 + .28f, Y0 + .28f, X1 - .28f, Y0 + .36f), (X0 + .28f, Y1 - .36f, X1 - .28f, Y1 - .28f), (X0 + .28f, Y0 + .3f, X0 + .36f, Y1 - .3f), (X1 - .36f, Y0 + .3f, X1 - .28f, Y1 - .3f) } ) Box( TRIM, V( a, b, top ), V( c, d, top + .62f ) );
		Box( TRIM, V( -196.5f, Y0 - 1.1f, zt + 2.72f ), V( -193.5f, Y0 + .05f, zt + 2.88f ) );               // canopy
		Quad( CREAM, V( X0 + .3f, Y1 - .3f, top - .01f ), V( X1 - .3f, Y1 - .3f, top - .01f ), V( X1 - .3f, Y0 + .3f, top - .01f ), V( X0 + .3f, Y0 + .3f, top - .01f ) );
	} );
	To( "trim", () => { foreach ( float x in new[] { -196.35f, -193.65f } ) Bar( GALV, V( x, Y0 - 1.0f, zt + 2.74f ), V( x, Y0, zt + 3.4f ), .04f, .04f ); foreach ( float y in new[] { -139.5f, -131.2f } ) Bar( GALV, V( X1 + .16f, y, zt ), V( X1 + .16f, y, top + .5f ), .1f, .1f ); } );
	Put( "aircon_unit_large_64x64_a", V( -197, -132.4f, top + .18f ), 90, cur ); To( "pipe", () => { foreach ( float y in new[] { -137f, -135.6f } ) { Pipe( GALV, .14f, new[] { V( -192.6f, y, top + .1f ), V( -192.6f, y, top + 1.0f ) } ); Rev( GALV, V( -192.6f, y, top + 1.0f ), zUp, new[] { (.14f, 0f), (.27f, .05f), (.27f, .14f), (0f, .26f) } ); } } );
	Door( V( -195, Y0 + .17f, zt ), N, 100 ); Sign( V( -195, Y0 - .1f, zt + 3.42f ), S, "IRONVALE WATER  ·  SERVICE ACCESS 1", 5.2f, .42f, .19f );
	Sign( V( -193.6f, Y0 - .03f, zt + 1.85f ), S, "TUNNEL ACCESS\nto Foundry pump station\n460 m", .8f, .5f, .07f, "signw" );
	Bulkhead( V( -195.95f, Y0 - .02f, zt + 2.35f ), S, 6, 2.2f ); Bulkhead( V( -194.05f, Y0 - .02f, zt + 2.35f ), S, 0, 0 );
	Rail( V( x0 + 1.45f, y0 + 1.42f, zt ), V( x0 + 2.95f, y0 + 1.42f, zt ) ); Rail( V( x0 - .04f, y0 + 1.42f, zt ), V( x0 - .04f, y0 + 5.65f, zt ) ); Rail( V( x0 + 2.94f, y0 + 1.42f, zt ), V( x0 + 2.94f, y0 + 5.65f, zt ) ); Rail( V( x0, y0 + 5.65f, zt ), V( x0 + 2.9f, y0 + 5.65f, zt ) );
	Strip( V( -195, -139.6f, top - .02f ), E, 1.5f, false, 8, 2f ); Strip( V( -195, -132.6f, top - .02f ), E, 1.5f, false, 8, 1.8f );
	Put( "street_cabinet_medium", V( -198.45f, -136.2f, zt ), 0, cur ); Put( "electricalindustrialpanel1", V( -198.74f, -139.6f, zt + 1.4f ), 0, cur ); Put( EXT, V( -194.05f, Y0 + .42f, zt + .85f ), 90, cur, 1, null, false ); Put( "clipsign01", V( -196.3f, Y0 + .37f, zt + 1.6f ), 0, cur, 1, null, false );
	Put( BOLL, V( -197.6f, Y0 - 1.2f, zt ), 0, cur ); Put( BOLL, V( -192.4f, Y0 - 1.2f, zt ), 0, cur );
	To( "solid", () => { for ( float y = -170.5f; y < Y0 - 1.8f; y += 1.5f ) { float e = MathF.Min( y + 1.5f, Y0 - 1.75f ), a = MathF.Max( Ground( -196.1f, y ), Ground( -193.9f, y ) ) + .06f, b = MathF.Max( Ground( -196.1f, e ), Ground( -193.9f, e ) ) + .06f; if ( e > Y0 - 2 ) b = zt; if ( y < -170 ) a = 43.15f; Quad( STONE, V( -196.1f, y, a ), V( -193.9f, y, a ), V( -193.9f, e, b ), V( -196.1f, e, b ) ); foreach ( int s in new[] { -1, 1 } ) { float x = -195 + s * 1.17f; Bar( TRIM, V( x, y, a - .05f ), V( x, e, b - .05f ), .14f, .18f ); } } } );
	// stair shaft and landing door
	Stairs( x0, y0, zt, .17875f );
	Room( x0, y0, x0 + 2.9f, y0 + 5.6f, 36, 42.6f, BLOCKA, FLOOR, null, new[] { ('E', -136.88f, doorUp, 36f) }, TRIM, false );
	Bulkhead( V( x0 + .01f, y0 + 5.0f, 42 ), E, 7, 1.15f, false ); Bulkhead( V( x0 + .01f, y0 + .6f, 40.2f ), E, 7, 1.15f, false ); Bulkhead( V( x0 + .01f, y0 + 5.0f, 38.4f ), E, 7, 1.15f, false ); Bulkhead( V( x0 + 2.89f, y0 + .5f, 38.7f ), W, 0, 0, false );
	To( "green", () => { foreach ( float y in new[] { 5.4f, 5.15f } ) Pipe( PAINTM, .06f, new[] { V( x0 + 1.45f - (y - 5.15f), y0 + 5.5f, 36 ), V( x0 + 1.45f - (y - 5.15f), y0 + 5.5f, zt - .3f ) }, 2.6f ); } );
	Text( V( x0 + 1.45f, y0 + 5.58f, 41 ), S, "UP  STREET", .16f, new Color( .1f, .1f, .1f ) ); Sign( V( x0 + .02f, y0 + 1.1f, 37.9f ), E, "SERVICE LEVEL\nEL 36.0", .9f, .4f, .11f );
	Mark( LEAK, V( x0 + 2.89f, y0 + 4.4f, 40.8f ), W, 1.6f, 2.2f ); Mark( LEAK, V( x0 + .01f, y0 + 3, 37.8f ), E, 2, 2.4f );
	VolumeDsp( X0, Y0, X1, Y1, 36, 46.6f, "concrete.small" );
} );
Area( "Service lobby", () =>
{
	Link( -193.55f, -136.88f, -193.1f, -136.88f, 36, doorUp ); Door( V( -193.3f, -136.88f, 36 ), E, 98 );
	Room( -193.1f, -139.8f, -186.1f, -133.8f, 36, 39, GREENB, POL, BARE, new[] { ('W', -136.88f, doorUp, 36f), ('E', -136.8f, RectUp( 2.6f, 2.7f, .3f ), 36f), ('N', -190.5f, doorUp, 36f) }, TRIM );
	Link( -190.5f, -133.8f, -190.5f, -133.3f, 36, doorUp ); Door( V( -190.5f, -133.55f, 36 ), N, 105, .85f, "ELECTRICAL" );
	Strip( V( -191, -136.8f, 38.98f ), E, 1.5f, false, 7, 1.9f ); Strip( V( -188, -136.8f, 38.98f ), E, 1.5f, false, 7, 1.9f );
	Put( LOCK, V( -192.4f, -139.5f, 36 ), 90, cur ); Put( LOCK, V( -190.5f, -139.5f, 36 ), 90, cur ); Put( "old_bench", V( -188.4f, -139.2f, 36 ), 180, cur ); Put( EXT, V( -186.6f, -139f, 36.9f ), 180, cur, 1, null, false ); Put( "wooden_desk_01", V( -187.6f, -134.2f, 36 ), -90, cur ); Put( CHAIR, V( -187.6f, -135f, 36 ), 80, cur ); Put( "book_01", V( -187.3f, -134.2f, 36.89f ), 25, cur );
	Sign( V( -187.6f, -133.82f, 37.95f ), S, "IRONVALE STORM TRUNK\nLobby  -  Junction 1  -  Pump chamber\nBrick culvert  -  Storm cistern\nValve house  -  Foundry Deep Store", 2f, .85f, .085f );
	Sign( V( -186.12f, -139.08f, 38.2f ), W, "FOUNDRY 450 m  >", 1.25f, .26f, .1f, "signg" ); Mark( LIQ, V( -189, -138f, 36 ), zUp, 1.6f, 1.3f ); Mark( LEAK, V( -192, -133.82f, 37.8f ), S, 1.4f, 2 );
	To( "green", () => { foreach ( float z in new[] { 38.6f, 38.35f } ) Pipe( PAINTM, .07f, new[] { V( -193, -139.65f, z ), V( -186.3f, -139.65f, z ) }, 2.2f ); } ); VolumeDsp( -193.1f, -139.8f, -186.1f, -127.9f, 36, 39, "room.empty.small" );
	// switch room
	Room( -193.1f, -133.3f, -186.1f, -127.9f, 36, 39, CREAM, CHECKER, BARE, new[] { ('S', -190.5f, doorUp, 36f) }, TRIM );
	void Board( float x, float y, Vector3 n, int k ) { var s = Vector3.Cross( zUp, n ); for ( int i = 0; i < k; i++ ) Kit( "panel_locker", V( x, y, 36 ) + s * i * .8f + n * .31f, Yaw( n ) + 90, .1f ); }
	Board( -188.0f, -127.92f, S, 3 ); Board( -186.12f, -129.3f, W, 3 );
	Tray( Straight( -193.1f, -128.3f, -186.1f, -128.3f, 36 ), 0, 2.55f ); To( "pipe", () => { for ( int i = 0; i < 3; i++ ) Pipe( PAINTM, .03f, new[] { V( -188 + i * .8f, -128.3f, 38.0f ), V( -188 + i * .8f, -128.3f, 38.55f ) }, 0, 6 );   /* one down to each cubicle */ } );
	Strip( V( -190.5f, -130.6f, 38.98f ), E, 1.5f, false, 8, .3f );   /* gloomy: the neon over the club door (club.cs) has to stand out */ Put( "dangersign01", V( -191.6f, -133.28f, 37.6f ), 90, cur, 1.2f, null, false ); Put( "cablefloor01", V( -192, -132, 36.01f ), 20, cur, .7f, null, false ); Put( "electricalleverold", V( -193.06f, -130.6f, 37.4f ), 0, cur, 1.8f, null, false ); Put( "toolchest", V( -192.7f, -129.2f, 36 ), 0, cur );
	Bulkhead( V( -193.08f, -131.6f, 38.2f ), E, 0, 0, false );
} );
Area( "Service corridor", () =>
{
	var r = Route( 36, 35.4f, 2, (-186.1f, -136.8f), (-177, -136.8f), (-169, -128), (-160, -128) ); var up = RectUp( 2.6f, 2.7f, .3f );
	Tunnel( r, Prof( up, z => z > 2.3f ? BARE : BLOCKA, FLOOR, 0 ) ); Ribs( r, up, 3, TRIM, .09f, .3f, 1.5f ); Tray( r, .98f, 2.05f, .3f );
	To( "green", () => { Pipe( PAINTM, .09f, Along( r, -1.12f, 2.0f ), 3 ); Pipe( PAINTM, .06f, Along( r, -1.14f, 1.72f ), 3 ); } ); To( "pipe", () => { Pipe( PAINTM, .04f, Along( r, -1.17f, 1.5f ), 0, 8 ); Pipe( PAINTM, .025f, Along( r, 1.0f, 2.1f ), 0, 6 ); Pipe( PAINTM, .03f, Along( r, .9f, 2.1f ), 0, 6 ); } );
	for ( int i = 2; i < r.Length - 1; i += 4 ) Strip( On( r, i, 0, 2.68f ), r[i].t, 1.2f, false, i % 8 == 2 ? 8 : 0, 1.3f, i != 10 );
	Mark( LEAK, On( r, 4.4f, 1.29f, 1.3f ), V( -r[4].t.y, r[4].t.x, 0 ), 1.6f, 2 ); Mark( STAIN, On( r, 9, .4f, .0f ), zUp, 1.8f, 1.8f ); TunnelDsp( r, "tunnel.small" );
} );

// ---------------------------------------------------------------- 2. Junction 1 and the storm trunk
var arch = ArchUp( 3.6f, 1.7f, 3.1f );
Area( "Junction chamber 1", () =>
{
	const float z = 35.4f; Room( -160, -133.5f, -148, -122.5f, z, 40, ROUGH, FLOOR, BOARD, new[] { ('W', -128f, RectUp( 2.6f, 2.7f, .3f ), z), ('E', -128f, arch, z), ('S', -156.5f, ArchUp( 1.5f, .675f, 1.425f, 8 ), z), ('N', -151.5f, ArchUp( 1.9f, .855f, 1.805f, 8 ), z) }, TRIM );
	Culvert( V( -156.5f, -133.5f, z ), S, 1.5f, ROUGH ); Culvert( V( -151.5f, -122.5f, z ), N, 1.9f, ROUGH );
	To( "solid", () => { for ( float x = -157; x < -148; x += 3 ) Box( TRIM, V( x - .2f, -133.5f, 39.55f ), V( x + .2f, -122.5f, 40.01f ) ); Box( TRIM, V( -148.8f, -133.5f, z ), V( -148, -130.4f, z + 1.1f ) ); Box( TRIM, V( -160, -124.2f, z ), V( -156, -122.5f, z + .45f ) ); } );
	To( "solid", () => { for ( float x = -155; x < -148; x += .9f ) Face( DRAIN, new[] { V( x, -128.25f, z + .012f ), V( x + .88f, -128.25f, z + .012f ), V( x + .88f, -127.75f, z + .012f ), V( x, -127.75f, z + .012f ) }, new[] { new Vector2( 0, 1 ), new( 1, 1 ), new( 1, 0 ), new( 0, 0 ) } ); } );
	Rungs( V( -158, -122.5f, z + .45f ), S, 4.1f ); Text( V( -154.4f, -122.52f, z + 2.9f ), S, "J1", .7f, new Color( .12f, .12f, .12f, .85f ) ); Sign( V( -148.02f, -124.8f, z + 2 ), W, "PUMP CHAMBER 45 m", 1.5f, .3f, .11f );
	To( "blue", () => { Pipe( PAINTM, .3f, new[] { V( -160, -131.8f, z + 3.4f ), V( -153, -131.8f, z + 3.4f ), V( -153, -131.8f, z + .4f ), V( -153, -133.6f, z + .4f ) }, 2.4f, 14, .5f ); } ); Wheel( V( -153, -131.45f, z + 1.35f ), N, 2.2f );
	To( "solid", () => { Box( TRIM, V( -153.4f, -132.2f, z ), V( -152.6f, -131.4f, z + .12f ) ); } );
	Strip( V( -155.5f, -128, 39.5f ), N, 1.5f, false, 11, 2.4f ); Strip( V( -150, -128, 39.5f ), N, 1.5f, false, 0, 0 );
	Mark( LEAK, V( -156.5f, -133.48f, z + 2.6f ), N, 1.8f, 2.2f ); Mark( DIRT, V( -159.98f, -125.4f, z + .6f ), E, 2.6f, 1.3f ); Mark( LEAK, V( -148.02f, -131.7f, z + 2.8f ), W, 2.4f, 3 ); Mark( LIQ, V( -156.4f, -130.6f, z ), zUp, 3, 2.4f );
	Put( DRUM, V( -159.3f, -132.8f, z ), 20, cur ); Put( CRATE, V( -157.4f, -125.0f, z ), 12, cur, .8f ); Put( DRUM, V( -159.3f, -131.9f, z ), 70, cur ); VolumeDsp( -160, -133.5f, -148, -122.5f, z, 40, "chamber.medium" );
} );
void Trunk( (Vector3 p, Vector3 t)[] r, int dead )
{
	Tunnel( r, Prof( arch, z => z < .8f ? ROUGH : BARE, FLOOR, .3f ) ); Stream( r, .3f ); Ribs( r, arch, 4, ROUGH, .12f, .35f, 2 ); Tray( r, 1.5f, 1.95f, .3f );
	To( "pipe", () => { Pipe( PAINTM, .03f, Along( r, 1.45f, 2.02f ), 0, 6 ); Pipe( PAINTM, .02f, Along( r, 1.55f, 2.02f ), 0, 6 ); } ); To( "blue", () => Pipe( PAINTM, .13f, Along( r, -1.6f, 1.55f ), 4 ) );
	for ( int i = 1; i < r.Length - 1; i += 4 ) { bool lit = i != dead; var rt = V( r[i].t.y, -r[i].t.x, 0 ); Strip( On( r, i, 0, 3.08f ), r[i].t, 1.1f, true, lit && i % 8 == 1 ? 9 : 0, 1.8f, lit ); }
	for ( int i = 3; i < r.Length - 1; i += 5 ) { var rt = V( r[i].t.y, -r[i].t.x, 0 ); Mark( LEAK, On( r, i + .5f, i % 2 == 0 ? 1.79f : -1.79f, 1 ), i % 2 == 0 ? -rt : rt, 1.5f, 1.6f ); }
	TunnelDsp( r, "tunnel.medium" );
}
Area( "Storm trunk A", () => { var r = Route( 35.4f, 34.5f, 2, (-148, -128), (-138, -128), (-122, -112), (-112, -112) ); Trunk( r, 9 ); To( "solid", () => { foreach ( int i in new[] { 5, 14 } ) { var c = On( r, i, 0, .012f ); var t = r[i].t; var s = V( t.y, -t.x, 0 ); Fq( CHECKER, zUp, c - t * .5f - s * .5f, c + t * .5f - s * .5f, c + t * .5f + s * .5f, c - t * .5f + s * .5f ); } } ); Sign( On( r, 8, 1.72f, 1.2f ), V( -r[8].t.y, r[8].t.x, 0 ), "< CITY   PUMPS >", 1.2f, .24f, .1f, "signg" ); } );

// ---------------------------------------------------------------- 3. Pump chamber
Area( "Pump chamber", () =>
{
	const float z = 34.5f; Room( -112, -119, -97, -106, z, 40, PAINTC, POL, BARE, new[] { ('W', -112f, arch, z), ('E', -110f, arch, z), ('S', -110f, ArchUp( 1.5f, .675f, 1.425f, 8 ), z) }, TRIM );
	Culvert( V( -110, -119, z ), S, 1.5f, ROUGH );
	To( "solid", () => { foreach ( float x in new[] { -108.2f, -104.5f, -100.8f } ) { Box( ROUGH, V( x - .25f, -106.4f, z ), V( x + .25f, -106, 39.4f ) ); Box( ROUGH, V( x - .25f, -119, z ), V( x + .25f, -118.6f, 39.4f ) ); Box( ROUGH, V( x - .25f, -119, 39.35f ), V( x + .25f, -106, 40.01f ) ); } } );
	foreach ( float x in new[] { -106.4f, -103.2f, -100f } )
	{
		Pump( V( x, -116.2f, z ), -90 );
		To( "blue", () => { Pipe( PAINTM, .16f, new[] { V( x, -117.55f, z + .72f ), V( x, -117.9f, z + .72f ), V( x, -117.9f, z + 3.4f ) }, 1.4f, 12, .2f ); Pipe( PAINTM, .13f, new[] { V( x, -117.1f, z + 1.1f ), V( x, -117.1f, z + 3.05f ), V( x, -118.3f, z + 3.05f ) }, 1.5f, 12, .25f ); } );
		Wheel( V( x, -117.72f, z + 2.1f ), N, 1.9f ); Text( V( x, -118.985f, z + 4.2f ), N, "P" + (int)MathF.Round( (x + 109.6f) / 3.2f ), .4f, new Color( .93f, .9f, .8f ) );
	}
	To( "blue", () => { Pipe( PAINTM, .28f, new[] { V( -112, -117.9f, z + 3.4f ), V( -97, -117.9f, z + 3.4f ) }, 2.5f, 16 ); Pipe( PAINTM, .22f, new[] { V( -97, -118.35f, z + 2.9f ), V( -108.5f, -118.35f, z + 2.9f ) }, 0, 14 ); } );
	To( "yellow", () => { Quad( PAINTM, V( -108.4f, -114.55f, z + .006f ), V( -98.2f, -114.55f, z + .006f ), V( -98.2f, -114.45f, z + .006f ), V( -108.4f, -114.45f, z + .006f ) ); } );
	Rail( V( -108.4f, -114.4f, z ), V( -104.2f, -114.4f, z ) ); Rail( V( -102.6f, -114.4f, z ), V( -98.2f, -114.4f, z ) );
	// control desk and starter cabinets on the north wall
	foreach ( float x in new[] { -107.4f, -106.6f, -105.2f } ) Kit( "panel_locker:sand", V( x, -106.32f, z ), 0, .1f );
	Kit( "panel_desk:sand", V( -102.2f, -106.45f, z ), 0 ); Put( CHAIR, V( -102.6f, -107.5f, z ), 95, cur ); Put( "clipsign01", V( -101.6f, -106.03f, z + 1.7f ), 180, cur, 1, null, false );  Put( "toolchest", V( -99.8f, -106.5f, z ), -90, cur ); Put( EXT, V( -98.6f, -106.2f, z + .9f ), -90, cur, 1, null, false );
	Sign( V( -104.5f, -106.42f, z + 3.3f ), S, "PUMP CHAMBER 1\nEAR PROTECTION REQUIRED", 3.2f, .75f, .2f );
	foreach ( float x in new[] { -109.9f, -102.6f, -98.9f } ) Strip( V( x, -112.2f, 39.98f ), E, 1.5f, false, x == -98.9f ? 0 : 12, 2.6f ); Strip( V( -106.3f, -112.2f, 39.98f ), E, 1.5f, false, 0, 0 ); Bulkhead( V( -111.98f, -116.2f, z + 2.5f ), E, 6, 1.4f );
	Mark( LIQ, V( -103, -113, z ), zUp, 2.6f, 2.2f ); Mark( LEAK, V( -97.02f, -114.6f, z + 3 ), W, 2.4f, 3.2f ); Mark( LEAK, V( -111.98f, -108, z + 3.4f ), E, 2.2f, 3 ); VolumeDsp( -112, -119, -97, -106, z, 40, "concrete.large" );
} );
Area( "Storm trunk B", () => { var r = Route( 34.5f, 33.7f, 2, (-97, -110), (-88, -110), (-76, -102), (-66, -102) ); Trunk( r, 5 ); Put( "debris_concrete_chunk_07", On( r, 5.4f, 1.3f, 0 ), 40, cur ); Put( "brickchunk01", On( r, 5.7f, 1.0f, .02f ), 10, cur, 1, null, false ); } );

// ---------------------------------------------------------------- 4. Old brick culvert, shaft chamber, alcove and the 1961 shelter
var old = ArchUp( 3.0f, 1.55f, 3.0f );
Area( "Lining change", () =>
{
	const float z = 33.7f; Room( -66, -105, -61.5f, -99, z, 38.4f, ROUGH, FLOOR, null, new[] { ('W', -102f, arch, z), ('E', -102f, old, z) }, null );
	To( "shell", () => { Quad( BOARD, V( -66, -99, 38.4f ), V( -61.5f, -99, 38.4f ), V( -61.5f, -100.3f, 38.4f ), V( -66, -100.3f, 38.4f ) ); Quad( BOARD, V( -66, -101.2f, 38.4f ), V( -61.5f, -101.2f, 38.4f ), V( -61.5f, -105, 38.4f ), V( -66, -105, 38.4f ) ); Quad( BOARD, V( -66, -100.3f, 38.4f ), V( -64.2f, -100.3f, 38.4f ), V( -64.2f, -101.2f, 38.4f ), V( -66, -101.2f, 38.4f ) ); Quad( BOARD, V( -63.3f, -100.3f, 38.4f ), V( -61.5f, -100.3f, 38.4f ), V( -61.5f, -101.2f, 38.4f ), V( -63.3f, -101.2f, 38.4f ) ); } );
	Shaftlet( -63.75f, -100.75f, 38.4f, 3, BRICKO ); Rungs( V( -63.75f, -100.32f + 1.3f, z ), S, 4.6f );
	To( "solid", () => { Ring( BRICK, ( q, d ) => V( -61.5f - d, -102 + q.x, z + q.y ), old, 0, .36f, 0, .1f ); Ring( ROUGH, ( q, d ) => V( -66 + d, -102 + q.x, z + q.y ), arch, 0, .3f, 0, .08f ); } );
	Sign( V( -61.52f, -99.56f, z + 1.9f ), W, "1912 CULVERT\nListed structure\nNo hot works", .9f, .5f, .08f, "signw" ); Bulkhead( V( -65.98f, -104.2f, z + 2.9f ), E, 8, 2f ); Put( "water_drum_01", V( -62.2f, -104.4f, z ), 0, cur ); Put( "step_ladder_02", V( -64, -104.4f, z ), 10, cur ); Mark( LEAK, V( -63.8f, -104.98f, z + 2.6f ), N, 3, 3 );
	VolumeDsp( -66, -105, -61.5f, -99, z, 38.4f, "chamber.small" );
} );
void Brickwork( (Vector3 p, Vector3 t)[] r, int seed )
{
	Tunnel( r, Prof( old, z => z < .5f ? BRICKD : z < 1.6f ? BRICKO : BRICK, STONE, .22f ) ); Stream( r, .22f ); Ribs( r, old, 5, BRICKR, .11f, .36f, 2.5f );
	To( "pipe", () => { Pipe( RUST, .055f, Along( r, 1.4f, 2.05f ), 3, 8 ); } ); To( "trim", () => { for ( int i = 1; i < r.Length; i += 2 ) Bar( RUST, On( r, i, 1.5f, 1.97f ), On( r, i, 1.28f, 1.97f ), .04f, .02f ); } );
	for ( int i = 3; i < r.Length - 1; i += 5 ) { var rt = V( r[i].t.y, -r[i].t.x, 0 ); Bulkhead( On( r, i, -1.44f, 1.95f ), rt, 7.5f, 1.7f ); }
	for ( int i = 1; i < r.Length - 1; i += 3 ) { var rt = V( r[i].t.y, -r[i].t.x, 0 ); bool right = (i + seed) % 2 == 0; Mark( i % 2 == 0 ? DIRT : LEAK, On( r, i + .5f, right ? 1.49f : -1.49f, .78f ), right ? -rt : rt, 1.5f, 1.5f ); }
	To( "solid", () => { for ( int i = 4; i < r.Length - 2; i += 6 ) { var a = On( r, i, .24f, .012f ); var s = V( r[i].t.y, -r[i].t.x, 0 ); Fq( CHECKER, zUp, a - s * .5f, a + s * .02f, a + s * .02f + r[i].t * .9f, a - s * .5f + r[i].t * .9f ); } } ); TunnelDsp( r, "tunnel.large" );
}
Area( "Brick culvert west", () => { var r = Route( 33.7f, 32.9f, 2, (-61.5f, -102), (-54, -102), (-43, -108), (-29, -108) ); Brickwork( r, 0 ); Put( "brick_scatter_01", On( r, 9.5f, 1.0f, .01f ), 30, cur, .8f, null, false ); } );
Area( "Old shaft chamber", () =>
{
	const float z = 32.9f; var alc = ArchUp( 2.2f, 1.5f, 2.5f ); Room( -29, -112, -19, -101, z, 38.8f, BRICKO, STONE, null, new[] { ('W', -108f, old, z), ('E', -104f, old, z), ('S', -26.9f, alc, z) }, BRICK );
	// shallow brick jack arches on steel joists, with the old shaft in the middle bay
	To( "shell", () => { for ( int b = 0; b < 5; b++ ) { float x0 = -29 + b * 2, x1 = x0 + 2; for ( int k = 0; k < 6; k++ ) { float a = k / 6f, c = (k + 1) / 6f; float Z( float t ) => 38.45f + .35f * MathF.Sin( t * MathF.PI ); Quad( BRICK, V( x0 + a * 2, -101, Z( a ) ), V( x0 + c * 2, -101, Z( c ) ), V( x0 + c * 2, -112, Z( c ) ), V( x0 + a * 2, -112, Z( a ) ) ); } } } );
	To( "trim", () => { for ( int b = 1; b < 5; b++ ) IBeam( RUST, V( -29 + b * 2, -112, 38.32f ), V( -29 + b * 2, -101, 38.32f ), zUp, .3f, .16f ); } );
	To( "solid", () => { Box( BRICKR, V( -29, -101.7f, z ), V( -28.3f, -101, 38.5f ) ); Box( BRICKR, V( -19.7f, -112, z ), V( -19, -111.3f, 38.5f ) ); Box( BRICKR, V( -29, -112, z ), V( -28.3f, -111.3f, 38.5f ) ); Box( BRICKR, V( -19.7f, -101.7f, z ), V( -19, -101, 38.5f ) ); } );
	To( "round", () => { Rev( BRICKR, V( -23.6f, -106.4f, z ), zUp, new[] { (1.35f, 0f), (1.35f, .75f), (1.0f, .75f), (1.0f, .3f) }, 20 ); Rev( CHECKER, V( -23.6f, -106.4f, z + .3f ), zUp, new[] { (1.0f, 0f), (0f, .001f) }, 20 ); Rev( STONE, V( -23.6f, -106.4f, z + .75f ), zUp, new[] { (1.42f, -.1f), (1.42f, .02f), (.95f, .02f), (.95f, -.1f) }, 20 ); } );
	To( "water", () => Rev( WATER, V( -23.6f, -106.4f, z + .55f ), zUp, new[] { (1.0f, 0f), (0f, .001f) }, 20 ) );
	To( "pipe", () => { Pipe( RUST, .11f, new[] { V( -23.6f, -106.4f, z + .5f ), V( -23.6f, -106.4f, z + 4.4f ), V( -23.6f, -101, z + 4.4f ) }, 1.8f, 12, .3f ); } ); Wheel( V( -23.6f, -106.27f, z + 1.6f ), N, 2 );
	Rungs( V( -21, -101, z ), S, 5.2f ); Sign( V( -24, -111.98f, z + 3.4f ), N, "OLD SHAFT  1912", 1.8f, .34f, .16f, "signw" ); Bulkhead( V( -28.98f, -104.4f, z + 2.8f ), E, 9, 2 ); Bulkhead( V( -19.02f, -108.6f, z + 2.8f ), W, 9, 1.8f );
	Mark( LEAK, V( -22, -111.98f, z + 2.6f ), N, 2.4f, 3 ); Mark( DIRT, V( -28.98f, -104, z + .7f ), E, 3, 1.4f ); Mark( LEAK, V( -19.02f, -110, z + 3 ), W, 2, 3 ); Put( DRUM, V( -20.2f, -110.6f, z ), 0, cur, 1, null, true, new Color( .7f, .6f, .5f ) ); Kit( "pallet_broken:grey", V( -21.8f, -111.1f, z ), 12 ); Kit( "valve_wheel:rust", V( -27.4f, -102.6f, z ), 25 );
	VolumeDsp( -29, -112, -19, -101, z, 38.8f, "chamber.large" );
	// bricked store alcove: the shelter door is round the corner, out of sight of the chamber
	Link( -26.9f, -112, -26.9f, -112.6f, z, alc, BRICK ); Room( -28.4f, -116.6f, -25.4f, -112.6f, z, 35.7f, BRICKO, STONE, BRICK, new[] { ('N', -26.9f, alc, z), ('E', -115.4f, doorUp, z) } );
	Kit( "crate_box:grey", V( -27.8f, -115.9f, z ), 98 ); Kit( "crate_box:olive", V( -27.75f, -114.9f, z ), 76 ); Kit( "crate_slat:olive", V( -27.8f, -115.8f, z + .62f ), 30 ); Kit( "barrel_oak:grey", V( -27.9f, -113.6f, z ), 0 ); Put( "square_metal_stack", V( -26, -113, z ), 90, cur, .6f ); Mark( DIRT, V( -27, -116.58f, z + .7f ), N, 2.6f, 1.4f ); Mark( STAIN, V( -26, -115, z ), zUp, 1.6f, 1.8f );
} );
Area( "Shelter 4 (hidden)", () =>
{
	const float z = 32.9f; Link( -25.4f, -115.4f, -24.9f, -115.4f, z, doorUp ); Door( V( -25.2f, -115.4f, z ), E, 100 );
	var r = Route( z, z, 1.5f, (-24.9f, -115.4f), (-20.6f, -115.4f), (-17.6f, -118.4f), (-13.5f, -118.4f) ); var up = RectUp( 1.6f, 2.42f ); To( "shell", () => Wall( GRID, new Vector2( -24.9f, -116.2f ), new Vector2( -24.9f, -114.6f ), z, z + 2.42f, new[] { (.8f, doorUp, z) } ) ); Tunnel( r, Prof( up, _ => GRID, FLOOR, 0 ) );
	To( "gloww", () => { } ); Bulkhead( On( r, 5, 0, 2.41f ), -zUp, 5, 1.0f ); To( "pipe", () => Pipe( RUST, .04f, Along( r, .74f, 2.2f ), 2, 8 ) ); Mark( LEAK, On( r, 2.4f, -.79f, 1.2f ), S, 1.4f, 2 );
	Room( -13.5f, -122.4f, -2, -114.4f, z, 35.8f, PAINTC, POL, GRID, new[] { ('W', -118.4f, up, z) }, TRIM );
	To( "solid", () => { foreach ( float x in new[] { -10.4f, -6.2f } ) { Box( GRID, V( x - .2f, -122.4f, 35.45f ), V( x + .2f, -114.4f, 35.81f ) ); Box( GRID, V( x - .2f, -114.7f, z ), V( x + .2f, -114.4f, 35.5f ) ); Box( GRID, V( x - .2f, -122.4f, z ), V( x + .2f, -122.1f, 35.5f ) ); } Box( BLOCK, V( -6.3f, -122.4f, z ), V( -6.1f, -119.2f, 35.8f ) ); } );
	foreach ( float x in new[] { -12, -8.3f } ) Kit( "bed_bunk:wool", V( x, -121.75f, z ), -90, .1f );
	Put( "modern_shelving_a6", V( -9.6f, -114.72f, z ), -90, cur ); foreach ( float x in new[] { -5.4f, -4.4f } ) Put( "weapon_crate", V( x + .2f, -122f, z ), 0, cur ); Kit( "radio_set:grey", V( -2.5f, -118.45f, z + .87f ), -90 ); Kit( "jerry_can", V( -2.6f, -120.4f, z ), 80 ); Kit( "jerry_can", V( -2.55f, -120.0f, z ), 95, .1f ); Put( "water_drum_01", V( -2.5f, -121.8f, z ), 0, cur ); Put( "water_drum_01", V( -2.5f, -121.1f, z ), 0, cur ); Put( GAS, V( -5.8f, -120, z ), 0, cur );
	Put( "wooden_desk_01", V( -2.45f, -117.4f, z ), 180, cur ); Put( CHAIR, V( -3.3f, -117.4f, z ), 10, cur ); Put( "lantern", V( -2.5f, -116.8f, z + .87f ), 0, cur ); Put( "book_01", V( -2.6f, -117.5f, z + .89f ), 70, cur ); 
	Light( V( -2.9f, -116.8f, z + 1.4f ), 5, WARM, 1.8f ); Strip( V( -8.3f, -118.2f, 35.78f ), E, 1.2f, true, 8, 1.4f ); Bulkhead( V( -13.48f, -116.2f, z + 2.2f ), E, 0, 0 );
	Text( V( -8.3f, -114.42f, z + 2.3f ), S, "SHELTER 4", .22f, new Color( .94f, .9f, .8f ) ); Sign( V( -2.02f, -119.6f, z + 1.8f ), W, "CIVIL DEFENCE 1961\nCapacity 40\nRation water: 4 litres a day", 1.3f, .55f, .085f, "signw" ); Mark( LEAK, V( -12, -114.42f, z + 1.7f ), S, 2, 2.4f ); Mark( LIQ, V( -7.6f, -117, z ), zUp, 1.6f, 1.4f );
	To( "pipe", () => Pipe( GALV, .16f, new[] { V( -13.4f, -115.1f, 35.2f ), V( -2.1f, -115.1f, 35.2f ) }, 3, 12 ) ); VolumeDsp( -13.5f, -122.4f, -2, -114.4f, z, 35.8f, "concrete.small" );
} );
Area( "Brick culvert east", () => { var r = Route( 32.9f, 32.05f, 2, (-19, -104), (-10, -104), (4, -92), (16, -92) ); Brickwork( r, 1 ); } );

// ---------------------------------------------------------------- 5. Storm cistern and the lost workshop behind the baffle
var gal = RectUp( 3.8f, 3f, .35f );
Area( "Storm cistern", () =>
{
	const float z = 30.85f, zp = 32.05f, top = 37.5f; Room( 16, -102, 42, -82, z, top, ROUGH, FLOOR, BOARD, new[] { ('W', -92f, old, zp), ('E', -94f, gal, zp), ('N', 38.6f, doorUp, z), ('S', 22f, ArchUp( 2.4f, 1.08f, 2.28f, 8 ), z + .3f), ('S', 34f, ArchUp( 2.4f, 1.08f, 2.28f, 8 ), z + .3f) }, null );
	Culvert( V( 22, -102, z + .3f ), S, 2.4f, ROUGH ); Culvert( V( 34, -102, z + .3f ), S, 2.4f, ROUGH );
	foreach ( float x in new[] { 21.2f, 26.4f, 31.6f, 36.8f } ) foreach ( float y in new[] { -98.6f, -92, -85.4f } ) { if ( y == -92 && x is < 22 or > 36 && y == -92 ) continue; To( "round", () => Rev( ROUGH, V( x, y, z ), zUp, new[] { (.72f, 0f), (.72f, .25f), (.45f, .4f), (.45f, 5.3f), (.6f, 5.5f), (1.25f, 6.35f), (1.25f, 6.66f) }, 18 ) ); Mark( DIRT, V( x, y, z + .02f ), zUp, 2.4f, 2.4f ); }
	To( "solid", () =>
	{
		foreach ( var (x0, x1, yc, d) in new[] { (16f, 18.2f, -92f, 1), (39.8f, 42f, -94f, -1) } ) { Box( TRIM, V( x0, yc - 2.4f, z ), V( x1, yc + 2.4f, zp ) ); for ( int k = 1; k < 7; k++ ) { float a = d > 0 ? x1 + (k - 1) * .3f : x0 - k * .3f; Box( TRIM, V( a, yc - 1.4f, z ), V( a + .3f, yc + 1.4f, zp - k * 1.2f / 7 ) ); } }
		Box( ROUGH, V( 37.2f, -83.75f, z ), V( 42, -83.35f, top ) );                                         // baffle wall
		foreach ( float y in new[] { -98.6f, -92, -85.4f } ) Box( ROUGH, V( 16, y - .3f, top - .4f ), V( 42, y + .3f, top + .01f ) );
		Box( TRIM, V( 16, -102, z ), V( 42, -101.7f, z + .3f ) );
	} );
	foreach ( var (x, yc, d) in new[] { (18.2f, -92f, 1), (39.8f, -94f, -1) } ) foreach ( int s in new[] { -1, 1 } ) { float e = x + d * 1.8f, y = yc + s * 1.42f; Rail( V( x, yc + s * 1.45f, zp ), V( x, yc + s * 2.4f, zp ) ); Rail( V( x, yc + s * 2.37f, zp ), V( x - d * 2.2f, yc + s * 2.37f, zp ) ); To( "pipe", () => { foreach ( float h in new[] { .95f, .5f } ) Pipe( GALV, .024f, new[] { V( x, y, zp + h ), V( e, y, z + h + .17f ) }, 0, 8 ); } ); To( "trim", () => Bar( GALV, V( e, y, z ), V( e, y, z + 1.12f ), .05f, .05f ) ); }
	To( "water", () => { for ( float x = 20.3f; x < 37.4f; x += 5.7f ) for ( float y = -101.7f; y < -84; y += 6 ) Quad( WATER, V( x, y, z + .07f ), V( x + 5.7f, y, z + .07f ), V( x + 5.7f, MathF.Min( y + 6, -83.8f ), z + .07f ), V( x, MathF.Min( y + 6, -83.8f ), z + .07f ) ); } );
	To( "solid", () => { foreach ( var (a, b, c, d) in new[] { (20.1f, -101.7f, 20.3f, -83.6f), (37.4f, -101.7f, 37.6f, -83.6f), (20.1f, -83.8f, 37.6f, -83.6f) } ) Box( TRIM, V( a, b, z ), V( c, d, z + .12f ) ); } );
	To( "dark", () => { for ( int i = 1; i < 7; i++ ) Box( PAINTM, V( 16, -100.2f, z + i * .9f - .012f ), V( 16.02f, i % 2 == 0 ? -99.3f : -99.7f, z + i * .9f + .012f ) ); } ); for ( int i = 1; i < 7; i++ ) Text( V( 16.05f, -99.0f, z + i * .9f ), E, (30.85f + i * .9f).ToString( "0.0" ), .15f, new Color( .1f, .1f, .1f ) );
	Text( V( 29, -82.03f, z + 4.2f ), S, "STORM CISTERN 2", .75f, new Color( .12f, .12f, .12f, .8f ) ); Sign( V( 16.03f, -89.2f, zp + 1.7f ), E, "DANGER\nMay flood without warning", 1.4f, .5f, .13f, "signw" ); Sign( V( 41.97f, -91.4f, zp + 1.7f ), W, "VALVE HOUSE 45 m >", 1.5f, .3f, .11f, "signg" );
	foreach ( var (x, y, lit) in new[] { (23.8f, -95.3f, true), (23.8f, -88.7f, false), (34.2f, -95.3f, false), (34.2f, -88.7f, true), (29f, -95.3f, false), (29f, -88.7f, false) } ) Strip( V( x, y, top - .02f ), E, 1.8f, false, lit ? 14 : 0, 2.6f, x != 29 );
	Bulkhead( V( 16.02f, -94.4f, zp + 2.3f ), E, 7, 1.6f ); Bulkhead( V( 41.98f, -96.6f, zp + 2.3f ), W, 7, 1.6f ); To( "pipe", () => { Pipe( RUST, .2f, new[] { V( 41.7f, -101.6f, z + 4.6f ), V( 41.7f, -84.2f, z + 4.6f ) }, 3, 14 ); } );
	foreach ( var (x, y, n) in new[] { (24f, -82.02f, S), (34f, -82.02f, S), (28f, -101.98f, N), (39f, -101.98f, N) } ) { Mark( LEAK, V( x, y, z + 3.4f ), n, 3, 3.6f ); Mark( DIRT, V( x + 2, y, z + .8f ), n, 3.2f, 1.6f ); } foreach ( float y in new[] { -99f, -86f } ) { Mark( LEAK, V( 16.02f, y, z + 3.4f ), E, 3, 3.6f ); Mark( LEAK, V( 41.98f, y, z + 3.4f ), W, 3, 3.6f ); }
	Put( "debris_concrete_chunk_07", V( 38.2f, -85, z ), 60, cur ); VolumeDsp( 16, -102, 42, -82, z, top, "cavern.large" );
} );
Area( "Lost workshop (hidden)", () =>
{
	const float z = 30.85f; Link( 38.6f, -82, 38.6f, -81.4f, z, doorUp ); Door( V( 38.6f, -81.7f, z ), N, 112 );
	Room( 35.4f, -81.4f, 41.8f, -76.8f, z, 33.6f, BLOCK, FLOOR, BARE, new[] { ('S', 38.6f, doorUp, z) }, TRIM );
	Put( "wooden_desk_01", V( 36, -78.6f, z ), 0, cur ); Put( CHAIR, V( 36.8f, -78.5f, z ), 190, cur ); Put( "lantern", V( 36, -79.2f, z + .87f ), 30, cur ); Put( "book_01", V( 36.1f, -78.4f, z + .89f ), 100, cur ); Kit( "bed_camp:sand", V( 40.5f, -77.35f, z ), 90 ); Kit( "kettle_camp:steel", V( 36.05f, -78.0f, z + .87f ), 30 ); Kit( "radio_old", V( 35.95f, -78.85f, z + .87f ), 90 ); Put( "toolchest", V( 41.4f, -80, z ), 180, cur ); Put( PARTS, V( 35.56f, -80.6f, z + 1.3f ), 0, cur ); Put( "modern_shelving_a6", V( 36.9f, -76.82f, z ), -90, cur ); Put( "storage_box_01", V( 37.5f, -77.05f, z + 1.21f ), 10, cur ); Put( "clipsign01", V( 35.42f, -78.2f, z + 1.7f ), -90, cur, 1, null, false ); Put( DRUM, V( 41.3f, -78.9f, z ), 0, cur );
	Light( V( 36.4f, -79.2f, z + 1.5f ), 6, WARM, 2.2f ); Strip( V( 38.8f, -79, 33.58f ), E, 1.2f, true, 0, 0, false ); Text( V( 41.78f, -79.6f, z + 2.1f ), W, "NIGHT SHIFT  1974 - 1983\nR. HALE   T. OKORO   M. VANCE", .1f, new Color( .15f, .13f, .12f ) ); Mark( LEAK, V( 37, -76.82f, z + 1.6f ), S, 2, 2.4f ); Mark( STAIN, V( 38.6f, -79.6f, z ), zUp, 2, 2 ); To( "pipe", () => Pipe( RUST, .07f, new[] { V( 35.5f, -76.95f, 33.3f ), V( 41.7f, -76.95f, 33.3f ) }, 2, 10 ) ); VolumeDsp( 35.4f, -81.4f, 41.8f, -76.8f, z, 33.6f, "room.empty.small" );
} );

// ---------------------------------------------------------------- 6. Pipe gallery, valve house, segmental tunnel, substation
Area( "Pipe gallery", () =>
{
	var r = Route( 32.05f, 31.15f, 2, (42, -94), (52, -94), (66, -104), (80, -104) ); Tunnel( r, Prof( gal, z => z > 2.7f ? BARE : PANEL, CHECKER, 0 ) ); Ribs( r, gal, 4, TRIM, .1f, .3f, 1.5f );
	To( "blue", () => { Pipe( PAINTM, .26f, Along( r, 1.45f, .55f ), 4, 14 ); Pipe( PAINTM, .2f, Along( r, 1.5f, 1.2f ), 4, 12 ); } ); To( "green", () => { Pipe( PAINTM, .13f, Along( r, 1.55f, 1.7f ), 4 ); Pipe( PAINTM, .1f, Along( r, 1.6f, 2.05f ), 4 ); } ); To( "red", () => Pipe( PAINTM, .07f, Along( r, -1.7f, 2.2f ), 3 ) );
	To( "solid", () => { for ( int i = 1; i < r.Length - 1; i += 2 ) { Bar( RUST, On( r, i, 1.12f, 0 ), On( r, i, 1.12f, 2.25f ), .06f, .06f ); foreach ( float z in new[] { .25f, .96f, 1.54f, 1.92f } ) Bar( RUST, On( r, i, 1.1f, z ), On( r, i, 1.9f, z ), .05f, .05f ); } } );
	Tray( r, -1.65f, 1.85f, .36f ); Tray( r, -1.65f, 1.5f, .36f ); To( "pipe", () => { foreach ( float x in new[] { -1.75f, -1.68f, -1.6f, -1.54f } ) { Pipe( PAINTM, .025f, Along( r, x, 1.89f ), 0, 6 ); Pipe( PAINTM, .022f, Along( r, x + .02f, 1.54f ), 0, 6 ); } } );
	foreach ( int i in new[] { 4, 11, 17 } ) { var s = V( r[i].t.y, -r[i].t.x, 0 ); Wheel( On( r, i, 1.17f, .55f ), -s, 2.2f ); To( "blue", () => Rev( PAINTM, On( r, i, 1.45f, .55f ) - r[i].t * .25f, r[i].t, new[] { (.27f, 0f), (.4f, .04f), (.4f, .46f), (.27f, .5f) }, 14 ) ); }
	for ( int i = 2; i < r.Length - 1; i += 4 ) Strip( On( r, i, -.3f, 2.98f ), r[i].t, 1.4f, false, i % 8 == 2 ? 9 : 0, 1.9f, i != 14 ); Sign( On( r, 6, -1.86f, 1.1f ), V( r[6].t.y, -r[6].t.x, 0 ), "BLUE  raw water\nGREEN  treated\nRED  fire main", .9f, .42f, .08f, "signw" ); Mark( LIQ, On( r, 12, -.3f, 0 ), zUp, 1.6f, 1.6f ); TunnelDsp( r, "metallic.medium" );
} );
var seg = ArchUp( 3.4f, 1.3f, 3.2f, 14 );
Area( "Valve house", () =>
{
	const float z = 31.15f; Room( 80, -110, 93, -98.5f, z, 36.6f, BLOCK, POL, BARE, new[] { ('W', -104f, gal, z), ('E', -101.5f, seg, z) }, TRIM );
	To( "solid", () => { foreach ( float x in new[] { 84.3f, 88.7f } ) { Box( TRIM, V( x - .25f, -110, 36 ), V( x + .25f, -98.5f, 36.61f ) ); foreach ( float y in new[] { -109.8f, -98.7f } ) Box( TRIM, V( x - .25f, y - .2f, z ), V( x + .25f, y + .2f, 36.1f ) ); } for ( float x = 81.6f; x < 92; x += 2.6f ) Box( TRIM, V( x - .3f, -108.2f, z ), V( x + .3f, -107.4f, z + .55f ) ); } );
	To( "blue", () => { Pipe( PAINTM, .5f, new[] { V( 80, -107.8f, z + 1.05f ), V( 93, -107.8f, z + 1.05f ) }, 2.6f, 20 ); foreach ( float x in new[] { 83f, 86.4f, 89.8f } ) { Rev( PAINTM, V( x - .45f, -107.8f, z + 1.05f ), E, new[] { (.5f, 0f), (.72f, .05f), (.72f, .15f), (.58f, .2f), (.58f, .7f), (.72f, .75f), (.72f, .85f), (.5f, .9f) }, 20 ); Rev( PAINTM, V( x, -107.8f, z + 1.5f ), zUp, new[] { (.36f, 0f), (.36f, .3f), (.42f, .3f), (.42f, .38f), (.2f, .45f), (.12f, .5f), (.12f, 1f), (0f, 1f) }, 16 ); } } );
	foreach ( float x in new[] { 83f, 86.4f, 89.8f } ) { Wheel( V( x, -107.8f, z + 2.55f ), zUp, 3.4f ); Sign( V( x, -107.08f, z + .95f ), N, "V-0" + (int)((x - 79.6f) / 3.4f + .5f), .4f, .18f, .1f, "signw" ); }
	Rail( V( 81.4f, -106.4f, z ), V( 85.4f, -106.4f, z ) ); Rail( V( 87, -106.4f, z ), V( 91.4f, -106.4f, z ) );
	To( "red", () => Pipe( PAINTM, .1f, new[] { V( 80.2f, -98.8f, z + 3.6f ), V( 92.8f, -98.8f, z + 3.6f ), V( 92.8f, -98.8f, z + .4f ) }, 2, 12, .25f ) ); Put( "modern_shelving_a6", V( 83.3f, -98.55f, z ), -90, cur ); Put( "toolchest", V( 86.8f, -99, z ), -90, cur ); Put( GAS, V( 90.2f, -98.85f, z ), 0, cur ); Put( GAS, V( 90.5f, -98.85f, z ), 90, cur ); Put( "pipe_stack", V( 82, -101, z ), 90, cur, .8f ); Put( EXT, V( 80.2f, -101.4f, z + .9f ), 0, cur, 1, null, false );
	Strip( V( 82.2f, -103.5f, 36.58f ), N, 1.6f, false, 0, 0 ); Strip( V( 86.5f, -103.5f, 36.58f ), N, 1.6f, false, 13, 2.7f ); Strip( V( 91, -103.5f, 36.58f ), N, 1.6f, false, 0, 0 ); Bulkhead( V( 80.02f, -108.8f, z + 2.8f ), E, 7, 1.5f );
	Sign( V( 86.5f, -98.52f, z + 3 ), S, "VALVE HOUSE\nFoundry trunk main isolation", 3, .7f, .18f ); Mark( LEAK, V( 92.98f, -106, z + 3 ), W, 2.6f, 3.4f ); Mark( LIQ, V( 88, -105.4f, z ), zUp, 2, 1.8f ); VolumeDsp( 80, -110, 93, -98.5f, z, 36.6f, "concrete.medium" );
} );
void Segmental( (Vector3 p, Vector3 t)[] r )
{
	Tunnel( r, Prof( seg, _ => PANEL, FLOOR, .25f ) ); Stream( r, .25f ); Ribs( r, seg, 1, TRIM, .05f, .12f, 1 );
	To( "pipe", () => { Pipe( GALV, .16f, Along( r, -1.42f, 2.05f ), 3, 12 ); Pipe( PAINTM, .03f, Along( r, 1.6f, 1.5f ), 0, 6 ); Pipe( PAINTM, .03f, Along( r, 1.6f, 1.6f ), 0, 6 ); } );
	for ( int i = 2; i < r.Length - 1; i += 3 ) { var s = V( r[i].t.y, -r[i].t.x, 0 ); Bulkhead( On( r, i, 1.55f, 2.05f ), -s, i % 2 == 0 ? 8 : 0, 1.25f, false ); } for ( int i = 2; i < r.Length; i += 4 ) { var s = V( r[i].t.y, -r[i].t.x, 0 ); Mark( LEAK, On( r, i + .4f, i % 8 == 2 ? 1.69f : -1.69f, .7f ), i % 8 == 2 ? -s : s, 1.2f, 1.3f ); } TunnelDsp( r, "tunnel.medium" );
}
Area( "Segmental tunnel west", () => Segmental( Route( 31.15f, 30.45f, 2, (93, -101.5f), (102, -101.5f), (114, -90), (124, -90) ) ) );
Area( "Substation", () =>
{
	const float z = 30.45f; Room( 124, -96, 134, -85, z, 34.6f, CREAM, POL, BARE, new[] { ('W', -90f, seg, z), ('E', -92.5f, seg, z) }, TRIM );
	foreach ( float x in new[] { 126.4f, 130.4f } ) Kit( "transformer_yard", V( x, -86.4f, z ), 0, .1f );
	To( "pipe", () => { foreach ( float u in new[] { -.7f, 0, .7f } ) Pipe( RUST, .02f, new[] { V( 126.4f + u, -86.65f, z + 2.64f ), V( 126.4f + u, -86.65f, z + 3.1f ), V( 130.4f + u, -86.65f, z + 3.1f ), V( 130.4f + u, -86.65f, z + 2.64f ) }, 0, 6, .1f ); } );
	Rail( V( 124.6f, -88, z ), V( 133, -88, z ) ); Rail( V( 133, -88, z ), V( 133, -85.1f, z ) ); Put( "dangersign01", V( 128.4f, -88.05f, z + .85f ), -90, cur, 1.4f, null, false ); Put( "dangersign02", V( 125.6f, -85.03f, z + 2.6f ), -90, cur, 1.6f, null, false );
	for ( int i = 0; i < 7; i++ ) { float x = 125.3f + i * .85f; Kit( "panel_locker:foam", V( x, -95.68f, z ), 180, .1f ); To( i % 2 == 0 ? "gloww" : "glowr", () => Box( GLOW, V( x - .02f, -95.40f, z + 1.90f ), V( x + .02f, -95.375f, z + 1.94f ) ) ); }
	Tray( Straight( 124, -95.6f, 134, -95.6f, z ), 0, 3.0f, .45f ); Sign( V( 129, -95.97f, z + 3.55f ), N, "SUBSTATION F2   11 kV / 400 V", 3.2f, .34f, .16f ); Strip( V( 126.5f, -91.5f, 34.58f ), E, 1.5f, false, 10, 2.4f ); Strip( V( 131.5f, -91.5f, 34.58f ), E, 1.5f, false, 0, 0 ); Bulkhead( V( 133.98f, -87, z + 2.8f ), W, 6, 1.5f, false ); Mark( LEAK, V( 124.02f, -93.4f, z + 2.6f ), E, 1.8f, 2.6f ); Put( EXT, V( 133.8f, -89.8f, z + .9f ), 180, cur, 1, null, false ); VolumeDsp( 124, -96, 134, -85, z, 34.6f, "metallic.small" );
} );
Area( "Segmental tunnel east", () => { var r = Route( 30.45f, 29.5f, 2, (134, -92.5f), (143, -92.5f), (155, -104), (167, -104) ); Segmental( r ); Sign( On( r, 3, -1.66f, 1.1f ), V( r[3].t.y, -r[3].t.x, 0 ), "< CITY   DEEP STORE >", 1.3f, .24f, .1f, "signg" ); } );

// ---------------------------------------------------------------- 7. Foundry Deep Store: the build hall
Area( "Foundry Deep Store", () =>
{
	const float z = 29.5f, top = 37.6f, X0 = 167, X1 = 211, Y0 = -122, Y1 = -95; var veh = RectUp( 6.1f, 4.4f );
	To( "shell", () =>
	{
		var op = new (char s, float c, List<Vector2> up, float zf)[] { ('W', -104, seg, z), ('E', -113.05f, veh, z), ('E', -99, RectUp( 2.2f, 2.48f ), z) };
		foreach ( var (s, a, b) in new[] { ('N', new Vector2( X0, Y1 ), new Vector2( X1, Y1 )), ('E', new Vector2( X1, Y1 ), new Vector2( X1, Y0 )), ('S', new Vector2( X1, Y0 ), new Vector2( X0, Y0 )), ('W', new Vector2( X0, Y0 ), new Vector2( X0, Y1 )) } ) Wall( GRID, a, b, z, top, op.Where( o => o.s == s ).Select( o => (s == 'E' ? Y1 - o.c : o.c - Y0, o.up, o.zf) ) );
		for ( float x = X0; x < X1; x += 5.5f ) for ( float y = Y0; y < Y1; y += 6.75f ) Quad( POL, V( x, y, z ), V( x + 5.5f, y, z ), V( x + 5.5f, y + 6.75f, z ), V( x, y + 6.75f, z ) ); Quad( BOARD, V( X0, Y1, top ), V( X1, Y1, top ), V( X1, Y0, top ), V( X0, Y0, top ) );
	} );
	To( "solid", () =>
	{
		for ( float x = X0 + 5.5f; x < X1 - 1; x += 5.5f ) { Box( ROUGH, V( x - .35f, Y0, 36.65f ), V( x + .35f, Y1, top + .01f ) ); foreach ( int s in new[] { 0, 1 } ) { float y0 = s == 0 ? Y0 : Y1 - .65f; Box( ROUGH, V( x - .4f, y0, z ), V( x + .4f, y0 + .65f, 36.7f ) ); Box( TRIM, V( x - .48f, s == 0 ? Y0 : Y1 - .73f, z ), V( x + .48f, s == 0 ? Y0 + .73f : Y1, z + .18f ) ); } }
		Ring( TRIM, ( q, d ) => V( X1 - d, -113.05f + q.x, z + q.y ), veh, 0, .4f, 0, .12f ); Ring( TRIM, ( q, d ) => V( X0 + d, -104 + q.x, z + q.y ), seg, 0, .3f, 0, .1f );
		Box( GALV, V( X1 - .55f, -116.4f, z + 4.45f ), V( X1 - .02f, -109.7f, z + 5.1f ) ); foreach ( float y in new[] { -116.25f, -109.85f } ) Box( GALV, V( X1 - .2f, y - .08f, z ), V( X1 - .02f, y + .08f, z + 4.5f ) );   // shutter box and guides
	} );
	To( "cover", () => { Quad( FLOOR, V( X0 - .3f, Y0 - .3f, top + .3f ), V( X1 + .3f, Y0 - .3f, top + .3f ), V( X1 + .3f, Y1 + .3f, top + .3f ), V( X0 - .3f, Y1 + .3f, top + .3f ) ); Wall( FLOOR, new Vector2( X0 - .3f, Y0 - .3f ), new Vector2( X1 + .3f, Y0 - .3f ), z - .2f, top + .3f, none.Select( o => (0f, o.up, 0f) ) ); Wall( FLOOR, new Vector2( X1 + .3f, Y0 - .3f ), new Vector2( X1 + .3f, Y1 + .3f ), z - .2f, top + .3f, new[] { (-113.05f - Y0 + .3f, veh, z), (-99 - Y0 + .3f, RectUp( 2.2f, 2.48f ), z) } ); } );
	// haunches where beams meet columns
	To( "solid", () => { for ( float x = X0 + 5.5f; x < X1 - 1; x += 5.5f ) foreach ( int s in new[] { -1, 1 } ) { float y = s < 0 ? Y0 + .65f : Y1 - .65f; var a = V( x - .35f, y, 35.7f ); var b = V( x + .35f, y, 35.7f ); var c = V( x + .35f, y - s * 1.0f, 36.66f ); var d = V( x - .35f, y - s * 1.0f, 36.66f ); var i = V( 0, -s, -1 ); Fq( ROUGH, i, a, b, c, d ); Fq( ROUGH, W, a, d, V( a.x, y, 36.66f ) ); Fq( ROUGH, E, b, c, V( b.x, y, 36.66f ) ); } } );
	To( "yellow", () => { void Line( float a, float b, float c, float d ) => Quad( PAINTM, V( a, b, z + .006f ), V( c, b, z + .006f ), V( c, d, z + .006f ), V( a, d, z + .006f ) ); Line( X0 + 1.6f, Y0 + 1.6f, X1 - 1.6f, Y0 + 1.72f ); Line( X0 + 1.6f, Y1 - 1.72f, X1 - 1.6f, Y1 - 1.6f ); Line( X0 + 1.6f, Y0 + 1.72f, X0 + 1.72f, Y1 - 1.72f ); Line( X1 - 1.72f, -109.6f, X1 - 1.6f, Y1 - 1.72f ); Line( X1 - 1.72f, Y0 + 1.72f, X1 - 1.6f, -116.4f ); } );
	To( "dark", () => { for ( float x = X0 + 5.5f; x < X1 - 1; x += 5.5f ) Quad( PAINTM, V( x - .012f, Y0 + .8f, z + .003f ), V( x + .012f, Y0 + .8f, z + .003f ), V( x + .012f, Y1 - .8f, z + .003f ), V( x - .012f, Y1 - .8f, z + .003f ) ); foreach ( float y in new[] { -115.25f, -108.5f, -101.75f } ) Quad( PAINTM, V( X0 + .1f, y - .012f, z + .003f ), V( X1 - .1f, y - .012f, z + .003f ), V( X1 - .1f, y + .012f, z + .003f ), V( X0 + .1f, y + .012f, z + .003f ) ); } );
	int bay = 1; for ( float x = X0 + 5.5f; x < X1 - 1; x += 5.5f, bay++ ) { Text( V( x, Y1 - .66f, z + 3.2f ), S, "N" + bay, .42f, new Color( .12f, .12f, .12f ) ); Text( V( x, Y0 + .66f, z + 3.2f ), N, "S" + bay, .42f, new Color( .12f, .12f, .12f ) ); To( "yellow", () => { foreach ( float y in new[] { Y0 + .655f, Y1 - .655f } ) Fq( PAINTM, y < -108 ? N : S, V( x - .4f, y, z + .9f ), V( x + .4f, y, z + .9f ), V( x + .4f, y, z + 1.1f ), V( x - .4f, y, z + 1.1f ) ); } ); }
	for ( float x = X0 + 2.75f; x < X1; x += 5.5f ) foreach ( float y in new[] { -117.6f, -108.5f, -99.4f } ) { bool lit = (int)((x - X0) / 5.5f) % 2 == 0; HangAny( "light_tube_hung:grey", V( x, y, top ), .5f, cur, 0, 1 ); if ( lit ) Light( V( x, y, 36.6f ), 16, COOL, 3.2f ); }
	To( "pipe", () => { Pipe( GALV, .36f, new[] { V( X0 + .1f, Y1 - 1.2f, 35.9f ), V( X1 - .1f, Y1 - 1.2f, 35.9f ) }, 2.75f, 18 ); } ); To( "red", () => { Pipe( PAINTM, .08f, new[] { V( X0 + .1f, Y0 + .85f, 35.4f ), V( X1 - .1f, Y0 + .85f, 35.4f ) }, 2.75f ); } ); Tray( Straight( X0, Y0 + .9f, X1, Y0 + .9f, z ), 0, 5.2f, .4f );
	for ( float x = X0 + 2.75f; x < X1; x += 11 ) { Mark( LEAK, V( x, Y1 - .012f, z + 5 ), S, 3.4f, 4.6f ); Mark( LEAK, V( x + 5.5f, Y0 + .012f, z + 5 ), N, 3.4f, 4.6f ); Mark( DIRT, V( x + 5.5f, Y1 - .012f, z + .9f ), S, 4, 1.8f ); Mark( DIRT, V( x, Y0 + .012f, z + .9f ), N, 4, 1.8f ); } Mark( LEAK, V( X0 + .012f, -115, z + 5 ), E, 4, 4.6f ); Mark( STAIN, V( 200, -112, z ), zUp, 3, 3 ); Mark( STAIN, V( 180, -104, z ), zUp, 2.6f, 2.6f );
	Text( V( X0 + .02f, -113.4f, z + 5.2f ), E, "FOUNDRY DEEP STORE", .85f, new Color( .12f, .12f, .12f, .85f ) ); Sign( V( X1 - .02f, -104.4f, z + 3.2f ), W, "BUILD BAY\nClear height 7.1 m\nFloor load 40 kPa", 2.6f, 1.2f, .22f ); Sign( V( X1 - .02f, -99, z + 2.95f ), W, "STAIRS TO SURFACE", 2.2f, .3f, .15f, "signg" ); Sign( V( X0 + .02f, -101.0f, z + 2.4f ), E, "STORM TRUNK\nto city 400 m", 1.6f, .5f, .13f, "signg" ); Text( V( X1 - .02f, -113.05f, z + 5.5f ), W, "VEHICLE RAMP   5 mph", .3f, new Color( .12f, .12f, .12f ) );
	// supplies stay against the walls
	foreach ( var (x, y) in new[] { (169.6f, Y0 + .55f), (175.2f, Y0 + .55f), (186.2f, Y1 - .5f) } ) { bool s = y < -108; foreach ( float u in new[] { -.42f, .42f } ) Kit( "panel_locker:olive", V( x + u, s ? Y0 + .31f : Y1 - .31f, z ), s ? 180 : 0, .1f ); }
	Kit( "pallet_stack:grey", V( 191.6f, Y0 + .8f, z ), 0 ); Kit( "pallet_broken", V( 193.4f, Y0 + .9f, z ), 20 ); Kit( "cable_reel:teak", V( 189.4f, Y0 + .8f, z ), 8 ); Kit( "crate_box:olive", V( 183.4f, Y1 - .55f, z ), 4 ); Kit( "drum_steel:sky", V( 204.1f, Y0 + .5f, z ), 0 ); Put( "square_metal_stack", V( 197.2f, Y0 + .6f, z ), 0, cur ); Put( "toolchest", V( 180.8f, Y1 - .45f, z ), -90, cur ); Put( "toolchest", V( 181.9f, Y1 - .45f, z ), -90, cur ); Put( DRUM, V( 202.4f, Y0 + .5f, z ), 0, cur ); Put( DRUM, V( 203.2f, Y0 + .55f, z ), 40, cur ); Put( EXT, V( X1 - .2f, -101.4f, z + .9f ), 180, cur, 1, null, false );
	for ( int i = 0; i <= 10; i++ ) for ( int j = 0; j <= 8; j++ ) { float g = Ground( X0 + 4.4f * i, Y0 + 27f * j / 8 ) - top; if ( g < 1f ) issues.Add( $"hall cover {g:0.0} at {X0 + 4.4f * i:0},{Y0 + 27f * j / 8:0}" ); }
	VolumeDsp( X0, Y0, X1, Y1, z, top, "concrete.large" );
} );
Area( "Foundry pump room", () =>
{
	const float z = 29.5f; var dbl = RectUp( 2.2f, 2.48f ); Link( 211, -99, 214, -99, z, dbl, BLOCKA ); Put( FRAME2, V( 212.5f, -99, z ), 0, cur, .87f );
	Room( 214, -104.6f, 231, -94, z, 34, PAINTC, POL, BARE, new[] { ('W', -99f, dbl, z), ('E', -100.88f, doorUp, z) }, TRIM );
	Link( 231, -100.88f, 234, -100.88f, z, doorUp, BLOCKA ); Door( V( 231.2f, -100.88f, z ), E, 95 );
	To( "solid", () => { foreach ( float x in new[] { 218.2f, 222.5f, 226.8f } ) { Box( ROUGH, V( x - .2f, -104.6f, 33.45f ), V( x + .2f, -94, 34.01f ) ); Box( ROUGH, V( x - .2f, -94.35f, z ), V( x + .2f, -94, 33.5f ) ); } Box( TRIM, V( 217, -104.6f, z ), V( 228.6f, -104.4f, z + .5f ) ); } );
	foreach ( float x in new[] { 220.3f, 224.6f } ) { Pump( V( x, -102.6f, z ), -90 ); To( "blue", () => { Pipe( PAINTM, .16f, new[] { V( x, -103.5f, z + 1.1f ), V( x, -103.5f, z + 3.1f ), V( x, -104.2f, z + 3.1f ) }, 1.3f, 12, .3f ); } ); Wheel( V( x, -103.32f, z + 2.1f ), N, 2 ); }
	To( "blue", () => Pipe( PAINTM, .24f, new[] { V( 214, -104.2f, z + 3.1f ), V( 231, -104.2f, z + 3.1f ) }, 2.6f, 14 ) ); foreach ( float x in new[] { 216.1f, 228.9f } ) Kit( "tank_pressure:sky", V( x, -95.3f, z ), 0, .1f );
	Rail( V( 218.8f, -100.9f, z ), V( 226.2f, -100.9f, z ) ); Put( "wooden_desk_01", V( 222.5f, -94.8f, z ), -90, cur ); Put( CHAIR, V( 222.5f, -95.7f, z ), 80, cur ); Put( LOCK, V( 219.2f, -94.25f, z ), -90, cur ); Put( LOCK, V( 225.25f, -94.25f, z ), -90, cur ); Put( EXT, V( 230.8f, -99.4f, z + .9f ), 180, cur, 1, null, false );
	Strip( V( 220.3f, -98.6f, 33.98f ), E, 1.6f, false, 10, 2.2f ); Strip( V( 227.6f, -98.6f, 33.98f ), E, 1.6f, false, 9, 2 ); Strip( V( 216, -98.6f, 33.98f ), E, 1.6f, false, 0, 0 ); Sign( V( 214.02f, -101.6f, z + 2.2f ), E, "< DEEP STORE", 1.4f, .3f, .14f, "signg" ); Sign( V( 230.98f, -98.2f, z + 2.4f ), W, "FOUNDRY PUMP STATION\nEL 29.5", 1.7f, .5f, .12f ); Mark( LIQ, V( 223, -100.1f, z ), zUp, 2, 1.7f ); Mark( LEAK, V( 214.02f, -96.4f, z + 2.4f ), E, 2, 3 ); VolumeDsp( 214, -104.6f, 231, -94, z, 34, "concrete.medium" );
} );

// ---------------------------------------------------------------- 8. Foundry surface: pump station, ramp cut and forecourt
Area( "Foundry pump station", () =>
{
	const float zt = 36.65f, x0 = 234, y0 = -101.6f, X0 = 231.3f, Y0 = -105, X1 = 243.4f, Y1 = -93.2f, eN = 40.4f, eS = 41.5f;
	Slab( FLOOR, X0 - .9f, Y0 - 1.3f, X1 + .9f, Y1 + .9f, 36.1f, zt, x0, y0 + 1.45f, x0 + 2.9f, y0 + 5.6f );
	// block base, profiled cladding, monopitch roof
	House( X0, Y0, X1, Y1, .3f, zt, eN, CORR, BLOCKA, new[] { ('S', 235f, 1.21f, zt, zt + 2.42f), ('S', 240f, 3.0f, zt, zt + 3.0f), ('E', -101f, 2.4f, zt + 1.7f, zt + 2.8f), ('E', -96.6f, 2.4f, zt + 1.7f, zt + 2.8f), ('N', -0f + 234.6f, 2.4f, zt + 1.7f, zt + 2.8f), ('N', 240f, 2.4f, zt + 1.7f, zt + 2.8f), ('W', -103.2f, 1.6f, zt + 1.7f, zt + 2.8f) } );
	Window( -101, X1 - .14f, false, 2.4f, zt + 1.7f, zt + 2.8f, E ); Window( -96.6f, X1 - .14f, false, 2.4f, zt + 1.7f, zt + 2.8f, E ); Window( 234.6f, Y1 - .14f, true, 2.4f, zt + 1.7f, zt + 2.8f, N ); Window( 240, Y1 - .14f, true, 2.4f, zt + 1.7f, zt + 2.8f, N ); Window( -103.2f, X0 + .14f, false, 1.6f, zt + 1.7f, zt + 2.8f, W );
	To( "solid", () =>
	{
		void B( float a, float b, float c, float d ) => Box( BLOCK, V( a, b, zt ), V( c, d, zt + 1.3f ) ); B( X0 - .12f, Y0 - .12f, 234.3f, Y0 + .01f ); B( 235.7f, Y0 - .12f, 238.35f, Y0 + .01f ); B( 241.65f, Y0 - .12f, X1 + .12f, Y0 + .01f ); B( X0 - .12f, Y1 - .01f, X1 + .12f, Y1 + .12f ); B( X0 - .12f, Y0, X0 + .01f, Y1 ); B( X1 - .01f, Y0, X1 + .12f, Y1 );
		void C( float a, float b, float c, float d ) => Box( TRIM, V( a, b, zt + 1.3f ), V( c, d, zt + 1.38f ) ); C( X0 - .16f, Y0 - .16f, 234.3f, Y0 + .01f ); C( 235.7f, Y0 - .16f, 238.35f, Y0 + .01f ); C( 241.65f, Y0 - .16f, X1 + .16f, Y0 + .01f ); C( X0 - .16f, Y1 - .01f, X1 + .16f, Y1 + .16f ); C( X0 - .16f, Y0, X0 + .01f, Y1 ); C( X1 - .01f, Y0, X1 + .16f, Y1 );
		// clerestory above the eaves: south wall, raking ends
		Fq( CORR, S, V( X0, Y0, eN ), V( X1, Y0, eN ), V( X1, Y0, eS ), V( X0, Y0, eS ) ); Fq( BLOCKA, N, V( X0, Y0 + .3f, eN ), V( X1, Y0 + .3f, eN ), V( X1, Y0 + .3f, eS ), V( X0, Y0 + .3f, eS ) );
		foreach ( var (x, n) in new[] { (X0, W), (X1, E) } ) { Fq( CORR, n, V( x, Y0, eN ), V( x, Y1, eN ), V( x, Y0, eS ) ); float i = x - n.x * .3f; Fq( BLOCKA, -n, V( i, Y0, eN ), V( i, Y1, eN ), V( i, Y0, eS ) ); }
		float R( float y ) => eN + (eS - eN) * (Y1 - y) / (Y1 - Y0); Vector3 P( float x, float y, float h ) => V( x, y, R( y ) + h ); float a0 = X0 - .5f, a1 = X1 + .5f, b0 = Y0 - .9f, b1 = Y1 + .5f;
		Fq( CORR, zUp, P( a0, b0, .22f ), P( a1, b0, .22f ), P( a1, b1, .22f ), P( a0, b1, .22f ) ); Fq( CORR, -zUp, P( a0, b0, 0 ), P( a1, b0, 0 ), P( a1, b1, 0 ), P( a0, b1, 0 ) );
		foreach ( var (p, q, n) in new[] { ((a0, b0), (a1, b0), S), ((a0, b1), (a1, b1), N), ((a0, b0), (a0, b1), W), ((a1, b0), (a1, b1), E) } ) Fq( TRIM, n, P( p.Item1, p.Item2, -.06f ), P( q.Item1, q.Item2, -.06f ), P( q.Item1, q.Item2, .28f ), P( p.Item1, p.Item2, .28f ) );
		for ( float x = X0 + 2.4f; x < X1; x += 2.42f ) IBeam( GALV, P( x, Y1 - .3f, -.13f ), P( x, Y0 + .3f, -.13f ), zUp, .24f, .14f );
	} );
	// roller shutter, closed
	To( "trim", () => { Box( GALV, V( 238.4f, Y0 - .3f, zt + 2.95f ), V( 241.6f, Y0 + .02f, zt + 3.4f ) ); } ); To( "grey", () => { for ( float z = zt; z < zt + 2.98f; z += .11f ) { Fq( PAINTM, S + zUp * .4f, V( 238.5f, Y0 + .1f, z ), V( 241.5f, Y0 + .1f, z ), V( 241.5f, Y0 + .14f, z + .11f ), V( 238.5f, Y0 + .14f, z + .11f ) ); } Quad( PAINTM, V( 241.5f, Y0 + .16f, zt ), V( 238.5f, Y0 + .16f, zt ), V( 238.5f, Y0 + .16f, zt + 3 ), V( 241.5f, Y0 + .16f, zt + 3 ) ); } );
	Door( V( 235, Y0 + .15f, zt ), N, 100 ); Sign( V( 237, Y0 - .03f, zt + 4.15f ), S, "FOUNDRY PUMP STATION", 5.8f, .55f, .3f ); Sign( V( 236.7f, Y0 - .03f, zt + 1.9f ), S, "Deep Store\nand storm trunk\nstairs inside", .95f, .55f, .1f, "signw" ); Bulkhead( V( 235, Y0 - .02f, zt + 2.8f ), S, 6, 2, false ); Bulkhead( V( 240, Y0 - .02f, zt + 3.75f ), S, 0, 0, false );
	Rail( V( x0 + 1.45f, y0 + 1.42f, zt ), V( x0 + 2.95f, y0 + 1.42f, zt ) ); Rail( V( x0 - .04f, y0 + 1.42f, zt ), V( x0 - .04f, y0 + 5.65f, zt ) ); Rail( V( x0 + 2.94f, y0 + 1.42f, zt ), V( x0 + 2.94f, y0 + 5.65f, zt ) ); Rail( V( x0, y0 + 5.65f, zt ), V( x0 + 2.9f, y0 + 5.65f, zt ) );
	Strip( V( 235.4f, -99, eN + .05f ), N, 1.5f, false, 9, 2.2f ); Strip( V( 240.6f, -99, eN + .05f ), N, 1.5f, false, 9, 2.2f ); Pump( V( 240.4f, -97.6f, zt ), 90 ); To( "blue", () => { Pipe( PAINTM, .15f, new[] { V( 240.4f, -96.7f, zt + 1.1f ), V( 240.4f, -96.7f, zt + 2.6f ), V( 240.4f, -93.6f, zt + 2.6f ) }, 1.4f, 12, .3f ); } ); Put( "toolchest", V( 242.7f, -98.8f, zt ), 180, cur ); Put( "electricalindustrialpanel1", V( 231.62f, -100.2f, zt + 1.4f ), 0, cur ); Put( EXT, V( 233.7f, Y0 + .4f, zt + .9f ), 90, cur, 1, null, false ); Put( PALLET, V( 242, -102.6f, zt ), 0, cur ); Put( "street_cabinet_medium", V( 245.6f, -96, 36.5f ), 0, cur );
	Stairs( x0, y0, zt, .17875f ); Room( x0, y0, x0 + 2.9f, y0 + 5.6f, 29.5f, 36.1f, BLOCKA, FLOOR, null, new[] { ('W', -100.88f, doorUp, 29.5f) }, TRIM, false );
	Bulkhead( V( x0 + 2.89f, y0 + 5f, 35.5f ), W, 7, 1.15f, false ); Bulkhead( V( x0 + 2.89f, y0 + .6f, 33.7f ), W, 7, 1.15f, false ); Bulkhead( V( x0 + 2.89f, y0 + 5f, 31.9f ), W, 7, 1.15f, false ); Sign( V( x0 + 2.88f, y0 + 1.1f, 31.4f ), W, "PUMP ROOM\nEL 29.5", .9f, .4f, .11f ); To( "red", () => Pipe( PAINTM, .07f, new[] { V( x0 + 1.45f, y0 + 5.5f, 29.5f ), V( x0 + 1.45f, y0 + 5.5f, zt - .2f ) }, 2.4f ) ); Mark( LEAK, V( x0 + .01f, y0 + 4, 33 ), E, 1.8f, 2.4f ); VolumeDsp( X0, Y0, X1, Y1, 29.5f, 41, "concrete.small" );
} );
Area( "Vehicle ramp", () =>
{
	const float g = 36.62f, y0 = -116.1f, y1 = -110, yk = -110.9f, xt = 292, xp = 248; float Rz( float x ) { float d = xt - x; return 36.65f - (d < 0 ? 0 : d < 4 ? d * .059f : d < 60.6f ? .236f + (d - 4) * .118f : d < 64.6f ? 6.915f + (d - 60.6f) * .05875f : 7.15f); } float Cz( float x ) => MathF.Min( 36.1f, Rz( x ) + 4.4f );
	var xs = new List<float> { 211 }; for ( float x = 213; x < 292; x += 2 ) xs.Add( x ); xs.Add( 248 ); xs.Add( 292 ); xs = xs.Distinct().OrderBy( x => x ).ToList();
	To( "shell", () =>
	{
		for ( int i = 0; i + 1 < xs.Count; i++ )
		{
			float a = xs[i], b = xs[i + 1], za = Rz( a ), zb = Rz( b ); bool cov = b <= xp + .01f; float ta = cov ? Cz( a ) : g - .38f, tb = cov ? Cz( b ) : g - .38f;
			Fq( FLOOR, zUp, V( a, y0, za ), V( b, y0, zb ), V( b, yk, zb ), V( a, yk, za ) ); Fq( TRIM, S, V( a, yk, za - .02f ), V( b, yk, zb - .02f ), V( b, yk, zb + .16f ), V( a, yk, za + .16f ) ); Fq( TRIM, zUp, V( a, yk, za + .16f ), V( b, yk, zb + .16f ), V( b, y1, zb + .16f ), V( a, y1, za + .16f ) );
			if ( MathF.Max( ta - za, tb - zb ) > .02f ) { Fq( ROUGH, N, V( a, y0, za ), V( b, y0, zb ), V( b, y0, MathF.Max( tb, zb ) ), V( a, y0, ta ) ); Fq( ROUGH, S, V( a, y1, za ), V( b, y1, zb ), V( b, y1, MathF.Max( tb, zb ) ), V( a, y1, ta ) ); }
			{ int I = i; To( "cover", () => { Quad( FLOOR, V( a, y0 - .25f, za - .5f ), V( b, y0 - .25f, zb - .5f ), V( b, y0 - .25f, MathF.Max( zb, tb ) + .2f ), V( a, y0 - .25f, MathF.Max( za, ta ) + .2f ) ); if ( cov ) Quad( FLOOR, V( a, y0 - .3f, ta + .2f ), V( b, y0 - .3f, tb + .2f ), V( b, y1 + .3f, tb + .2f ), V( a, y1 + .3f, ta + .2f ) ); } ); }
			if ( cov ) { Fq( BOARD, -zUp, V( a, y0, ta ), V( b, y0, tb ), V( b, y1, tb ), V( a, y1, ta ) ); float gr = MathF.Min( Ground( b, y0 - 1 ), Ground( b, y1 + 1 ) ); if ( gr - tb < .25f && b < 244 ) issues.Add( $"ramp cover {gr - tb:0.00} at {b:0}" ); }
		}
		foreach ( var (x, n) in new[] { (211f, W), (292f, E) } ) Fq( TRIM, n, V( x, yk, Rz( x ) ), V( x, y1, Rz( x ) ), V( x, y1, Rz( x ) + .16f ), V( x, yk, Rz( x ) + .16f ) );
	} );
	To( "yellow", () => { for ( int i = 0; i + 1 < xs.Count; i++ ) { float a = xs[i], b = xs[i + 1]; Fq( PAINTM, S, V( a, yk - .006f, Rz( a ) + .02f ), V( b, yk - .006f, Rz( b ) + .02f ), V( b, yk - .006f, Rz( b ) + .15f ), V( a, yk - .006f, Rz( a ) + .15f ) ); } } );
	To( "dark", () => { for ( float x = 232; x < 291; x += .6f ) Fq( PAINTM, zUp, V( x, y0 + .4f, Rz( x ) + .004f ), V( x + .05f, y0 + .4f, Rz( x + .05f ) + .004f ), V( x + .05f, yk - .4f, Rz( x + .05f ) + .004f ), V( x, yk - .4f, Rz( x ) + .004f ) ); } );   // grip grooves
	To( "solid", () =>
	{
		// portal deck, headwall and verges covering the terrain opening
		Box( TRIM, V( 244.4f, -119.1f, 36.1f ), V( xp + .02f, -107, g ) ); Box( ROUGH, V( xp - .4f, -119.1f, g ), V( xp + .02f, -107, g + 1.05f ) ); Box( TRIM, V( xp - .5f, -119.2f, g + 1.05f ), V( xp + .12f, -106.9f, g + 1.2f ) );
		foreach ( int s in new[] { 0, 1 } )
		{
			float a = s == 0 ? -119.1f : y1, b = s == 0 ? y0 : -107, e = s == 0 ? y0 : y1, d = s == 0 ? -1 : 1; Box( FLOOR, V( xp, s == 0 ? a : a + .03f, 35.9f ), V( 291.98f, s == 0 ? b - .03f : b, g ) );
			float p0 = MathF.Min( e, e + d * .3f ), p1 = MathF.Max( e, e + d * .3f ); Box( ROUGH, V( xp, p0, g - .4f ), V( 288.5f, p1, g + .55f ) ); Box( TRIM, V( xp, p0 - .06f, g + .55f ), V( 288.6f, p1 + .06f, g + .65f ) );
			for ( float x = 252; x < 289; x += 4 ) { float z = Rz( x ); if ( g - z > .8f ) Box( TRIM, V( x - .15f, MathF.Min( e, e - d * .07f ), z ), V( x + .15f, MathF.Max( e, e - d * .07f ), g + .5f ) ); }
			for ( float x = 213; x < 247; x += 4 ) { float z = Rz( x ); Box( TRIM, V( x - .15f, MathF.Min( e, e - d * .07f ), z ), V( x + .15f, MathF.Max( e, e - d * .07f ), Cz( x ) ) ); }
			Box( TRIM, V( 288.5f, p0 - .1f, g - .3f ), V( 289, p1 + .1f, g + 1.2f ) );
		}
	} );
	foreach ( int s in new[] { 0, 1 } ) { float y = s == 0 ? y0 - .15f : y1 + .15f; Rail( V( 250, y, g + .65f ), V( 288, y, g + .65f ), .5f ); }
	for ( float x = 214; x < 247; x += 5.5f ) Strip( V( x, -113.2f, Cz( x ) - .01f ), E, 1.4f, false, (int)((x - 214) / 5.5f) % 2 == 0 ? 11 : 0, 2.2f ); Tray( Straight( 211, y1 - .3f, 226, y1 - .3f, 29.5f ), 0, 3.6f, .36f ); for ( float x = 253; x < 284; x += 10 ) Bulkhead( V( x, y0 + .01f, MathF.Min( g - .3f, Rz( x ) + 2.6f ) ), N, 6, 1.4f, false );
	Sign( V( xp + .04f, -113.05f, g + .52f ), E, "MAX HEIGHT 4.2 m", 3.4f, .5f, .3f, "signw" ); Sign( V( xp + .04f, -108.4f, g + .52f ), E, "DEEP STORE", 2.2f, .5f, .26f ); To( "yellow", () => Fq( PAINTM, E, V( xp + .03f, y0, 36.1f ), V( xp + .03f, y1, 36.1f ), V( xp + .03f, y1, 36.32f ), V( xp + .03f, y0, 36.32f ) ) );
	To( "solid", () => { for ( float y = y0; y < y1 - .1f; y += .61f ) Face( DRAIN, new[] { V( 228, y, 29.515f ), V( 228.6f, y, 29.515f ), V( 228.6f, MathF.Min( y + .61f, y1 ), 29.515f ), V( 228, MathF.Min( y + .61f, y1 ), 29.515f ) }, new[] { new Vector2( 0, 1 ), new( 1, 1 ), new( 1, 0 ), new( 0, 0 ) } ); } );
	for ( float x = 217; x < 288; x += 8 ) { float z = Rz( x ), t = x < xp ? Cz( x ) : g; float h = MathF.Min( 2.8f, t - z ); if ( h > .7f ) { Mark( LEAK, V( x, y0 + .001f, t - h / 2 ), N, 2.4f, h ); Mark( LEAK, V( x + 3, y1 - .001f, t - h / 2 ), S, 2.4f, h - .2f ); } } VolumeDsp( 211, y0, xp, y1, 29.5f, 36.1f, "tunnel.large" );
} );
Area( "Foundry forecourt", () =>
{
	const float g = 36.65f; float Gm( float y ) { float m = 0; for ( float x = 293; x <= 300.2f; x += .9f ) m = MathF.Max( m, Ground( x, y ) ); return m; }
	To( "solid", () =>
	{
		Box( ASPH, V( 292, -119.1f, 36.1f ), V( 304, -106.5f, g ) ); foreach ( var (a, b, c, d) in new[] { (292f, -106.5f, 304.2f, -106.3f), (304f, -119.1f, 304.2f, -106.5f), (292f, -119.3f, 293f, -119.1f), (300f, -119.3f, 304.2f, -119.1f) } ) Box( TRIM, V( a, b, 36.1f ), V( c, d, g + .12f ) );
		float zr = 36.99f, ya = -147.8f; float Tilt( float q ) => -.044f * (1 - Math.Clamp( (q - ya) / 5, 0, 1 )); for ( float y = ya; y < -119.2f; y += 2 ) { float e = MathF.Min( y + 2, -119.1f ); float Z( float q ) { float k = Math.Clamp( (q - ya) / 5, 0, 1 ), m = Math.Clamp( (-119.1f - q) / 4, 0, 1 ), h = Gm( q ) + .07f; h = zr + (h - zr) * k; return g + (h - g) * m; } float za = Z( y ), zb = Z( e ); Quad( ASPH, V( 293, y, za ), V( 300, y, za + Tilt( y ) ), V( 300, e, zb + Tilt( e ) ), V( 293, e, zb ) ); foreach ( float x in new[] { 292.92f, 300.08f } ) if ( y > ya + 1.5f ) Bar( TRIM, V( x, y, za - .08f ), V( x, e, zb - .08f ), .16f, .36f ); }
		Box( STONE, V( 244.4f, -107, 36.2f ), V( 292, -105.5f, 36.63f ) ); Box( STONE, V( 230.4f, -108, 36.2f ), V( 244.4f, -106.3f, 36.64f ) );
	} );
	To( "yellow", () => { Quad( PAINTM, V( 292.2f, -116, g + .006f ), V( 292.5f, -116, g + .006f ), V( 292.5f, -111, g + .006f ), V( 292.2f, -111, g + .006f ) ); } );
	foreach ( float y in new[] { -117.2f, -109.2f } ) Put( BOLL, V( 292.6f, y, g ), 0, cur ); Sign( V( 300.9f, -121, 38.6f ), S, "FOUNDRY DEEP STORE\nVehicle ramp  <  4.2 m\nPump station on foot", 2.4f, 1f, .19f ); To( "trim", () => { foreach ( float x in new[] { 299.9f, 301.9f } ) Bar( GALV, V( x, -120.94f, 36.2f ), V( x, -120.94f, 39.1f ), .07f, .07f ); } );
	To( "solid", () => { foreach ( float x in new[] { 247.4f, 270f } ) { Bar( GALV, V( x, -105.2f, 36.3f ), V( x, -105.2f, 42.5f ), .12f, .12f ); Bar( GALV, V( x, -105.2f, 42.4f ), V( x, -107.6f, 42.55f ), .1f, .1f ); } } ); foreach ( float x in new[] { 247.4f, 270f } ) { To( "trim", () => Bar( PAINTM, V( x, -107.2f, 42.5f ), V( x, -108.1f, 42.56f ), .3f, .1f ) ); To( "glowc", () => Quad( GLOW, V( x - .1f, -107.3f, 42.45f ), V( x - .1f, -108, 42.5f ), V( x + .1f, -108, 42.5f ), V( x + .1f, -107.3f, 42.45f ) ) ); Light( V( x, -107.7f, 42 ), 11, COOL, 2 ); }
	Put( "skip", V( 250.5f, -96, 36.5f ), 90, cur ); Put( "pipe_stack", V( 249.2f, -101.5f, 36.5f ), 0, cur );
} );
foreach ( var (parent, at, box, pri) in probes )
{   // local reflections and ambient; without these every metal surface mirrors the sky
	var g = new GameObject( false, "Reflection probe" ); g.Parent = parent; g.WorldPosition = at * U; var e = g.Components.Create<EnvmapProbe>(); e.Mode = EnvmapProbe.EnvmapProbeMode.Realtime; e.UpdateStrategy = EnvmapProbe.CubemapDynamicUpdate.OnEnabled; e.Resolution = EnvmapProbe.CubemapResolution.Small; e.Bounds = box; e.Priority = pri; e.Feathering = .02f; e.ZNear = 4; g.Enabled = true;
}
// ---- SecretCuts (the same text in every area script that uses it; source tools/secret_cuts.txt): openings for the hidden places, listed in tools/secret_cuts.json.
// "cut": that box (metres) is taken out of the script's own still meshes; secrets_more.cs closes every edge. "clear": the script's models of that name in the box go.
// Safe to repeat: what is already open stays open. Change the list, never the copies of this block.
string SecretCuts( string scRoot )
{
	var scTop = scene.Children.FirstOrDefault( g => g.Name == scRoot ); var scFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/secret_cuts.json" ); if ( scTop is null || !System.IO.File.Exists( scFile ) ) return "no secret cuts";
	int scFaces = 0, scGone = 0, scMeshes = 0;
	bool ScMoves( GameObject g ) { for ( ; g is not null && g is not Scene; g = g.Parent ) if ( g.Components.Get<Sandbox.Mapping.Door>( FindMode.EverythingInSelf ) is not null ) return true; return false; }
	List<List<(Vector3 p, Vector2 t)>> ScConvex( List<(Vector3 p, Vector2 t)> f )
	{
		var done = new List<List<(Vector3, Vector2)>>(); var n = Vector3.Zero; for ( int i = 1; i + 1 < f.Count; i++ ) n += Vector3.Cross( f[i].p - f[0].p, f[i + 1].p - f[0].p ); n = n.Normal; var r = f.ToList();
		float Turn( List<(Vector3 p, Vector2 t)> q, int i ) => Vector3.Dot( Vector3.Cross( q[i].p - q[(i + q.Count - 1) % q.Count].p, q[(i + 1) % q.Count].p - q[i].p ), n );
		if ( Enumerable.Range( 0, r.Count ).All( i => Turn( r, i ) > -1e-5f ) ) { done.Add( r ); return done; }
		for ( int guard = 0; r.Count > 3 && guard < 400; guard++ )
		{
			int ear = -1; for ( int i = 0; i < r.Count && ear < 0; i++ ) { if ( Turn( r, i ) <= 1e-7f ) continue; var (a, b, c) = (r[(i + r.Count - 1) % r.Count].p, r[i].p, r[(i + 1) % r.Count].p); if ( !r.Any( q => (q.p - a).Length > 1e-4f && (q.p - b).Length > 1e-4f && (q.p - c).Length > 1e-4f && Vector3.Dot( Vector3.Cross( b - a, q.p - a ), n ) > 0 && Vector3.Dot( Vector3.Cross( c - b, q.p - b ), n ) > 0 && Vector3.Dot( Vector3.Cross( a - c, q.p - c ), n ) > 0 ) ) ear = i; }
			if ( ear < 0 ) break; done.Add( new() { r[(ear + r.Count - 1) % r.Count], r[ear], r[(ear + 1) % r.Count] } ); r.RemoveAt( ear );
		}
		if ( r.Count >= 3 ) done.Add( r ); return done;
	}
	foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( scFile ) ).RootElement.EnumerateArray() )
	{
		if ( e.GetProperty( "root" ).GetString() != scRoot ) continue; var b = e.GetProperty( "box" ).EnumerateArray().Select( x => x.GetSingle() ).ToArray(); var lo = new Vector3( b[0], b[1], b[2] ); var hi = new Vector3( b[3], b[4], b[5] );
		if ( e.TryGetProperty( "clear", out var what ) )
		{
			foreach ( var r in scTop.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).ToArray() ) { var p = r.WorldPosition / U; if ( p.x > lo.x && p.y > lo.y && p.z > lo.z && p.x < hi.x && p.y < hi.y && p.z < hi.z && (r.Model?.ResourcePath ?? "").Contains( what.GetString() ) && !ScMoves( r.GameObject ) ) { r.GameObject.DestroyImmediate(); scGone++; } }
			continue;
		}
		var planes = new (Vector3 n, float d)[] { (new( 1, 0, 0 ), hi.x), (new( -1, 0, 0 ), -lo.x), (new( 0, 1, 0 ), hi.y), (new( 0, -1, 0 ), -lo.y), (new( 0, 0, 1 ), hi.z), (new( 0, 0, -1 ), -lo.z) }; var box = new BBox( lo * U, hi * U );
		foreach ( var mc in scTop.Components.GetAll<MeshComponent>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
		{
			if ( mc.Mesh is null || mc.Model is null || !mc.Model.Bounds.Transform( mc.WorldTransform ).Overlaps( box ) || ScMoves( mc.GameObject ) ) continue; cancellationToken.ThrowIfCancellationRequested();
			var m = mc.Mesh; var to = mc.WorldTransform; var old = new List<HalfEdgeMesh.FaceHandle>(); var fresh = new List<(Material m, List<(Vector3 p, Vector2 t)> f)>();
			foreach ( var f in m.FaceHandles )
			{
				var pos = m.GetFaceVertexPositions( f, to ).Select( v => v / U ).ToArray(); if ( pos.Length < 3 || planes.Any( q => pos.All( v => Vector3.Dot( v, q.n ) >= q.d - .0015f ) ) ) continue;
				var uv = m.GetFaceTextureCoords( f ).ToArray(); if ( uv.Length != pos.Length ) uv = new Vector2[pos.Length]; var keep = new List<List<(Vector3 p, Vector2 t)>>(); bool hit = false;
				foreach ( var part in ScConvex( pos.Select( ( v, i ) => (v, uv[i]) ).ToList() ) )
				{
					var rest = part; var mine = new List<List<(Vector3 p, Vector2 t)>>();
					foreach ( var (n, d) in planes )
					{
						var o = new List<(Vector3 p, Vector2 t)>(); var i2 = new List<(Vector3 p, Vector2 t)>(); float S( Vector3 v ) => Vector3.Dot( v, n ) - d;
						if ( rest.All( q => S( q.p ) <= .0015f ) ) continue; if ( rest.All( q => S( q.p ) >= -.0015f ) ) { mine.Add( rest ); rest = null; break; }
						for ( int i = 0; i < rest.Count; i++ ) { var q = rest[i]; var w = rest[(i + 1) % rest.Count]; float sq = S( q.p ), sw = S( w.p ); if ( sq >= 0 ) o.Add( q ); if ( sq <= 0 ) i2.Add( q ); if ( sq * sw < 0 ) { float k = sq / (sq - sw); var c = (q.p + (w.p - q.p) * k, q.t + (w.t - q.t) * k); o.Add( c ); i2.Add( c ); } }
						if ( o.Count >= 3 ) mine.Add( o ); if ( i2.Count < 3 ) { rest = null; break; } rest = i2;
					}
					if ( rest is null ) keep.Add( part ); else { hit = true; keep.AddRange( mine ); }
				}
				if ( !hit ) continue; old.Add( f ); foreach ( var k in keep ) { var ar = Vector3.Zero; for ( int i = 1; i + 1 < k.Count; i++ ) ar += Vector3.Cross( k[i].p - k[0].p, k[i + 1].p - k[0].p ); if ( ar.Length > 2e-5f ) fresh.Add( (m.GetFaceMaterial( f ), k) ); }
			}
			if ( old.Count == 0 ) continue; m.RemoveFaces( old ); scFaces += old.Count; scMeshes++;
			foreach ( var (mat, k) in fresh ) { var h = m.AddFace( m.AddVertices( k.Select( q => to.PointToLocal( q.p * U ) ).ToArray() ) ); if ( !h.IsValid ) continue; m.SetFaceMaterial( h, mat ); m.SetFaceTextureCoords( h, k.Select( q => q.t ).ToArray() ); }
			mc.Mesh = m; mc.RebuildMesh();
		}
	}
	return $"{scFaces} faces opened in {scMeshes} meshes, {scGone} models cleared";
}
string opened = SecretCuts( "Underground Network" );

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
return new { opened, settled, faceTotal, lamps, probes = probes.Count, issues = issues.Distinct().Take( 20 ), seconds = clock.Elapsed.TotalSeconds };
