// Kessler Quarry: processing plant, workshop, site office, fuel and water, berms, spoil. Owns only the root of the same name.
// Clear build floor (keep empty): x 942..1042, y -386..-318, level z 22.2.
const float G = 22.2f;
const string ST = "metal_painted_c", RU = "metal_painted_c_rust", PL = "steel_diamond_plate_blend_a", RB = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat",
	CO = "materials/sbox/wall/concrete_rough_a.vmat", SL = "floor_concrete_a", GA = "floor_gravel_b", SA = "floor_gravel_sand_a", DI = "floor_gravel_a", RO = "floor_rock_a",
	CL = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", GL = "materials/sbox/glass/glass_a.vmat", PT = "materials/sbox/wall/concrete_painted_a.vmat",
	WA = "materials/water/water_dark.vmat", PW = "materials/sbox/wall/plaster_d.vmat", FT = "materials/sbox/floor/tile_a.vmat", CT = "materials/sbox/ceiling/ceiling_tiles_a.vmat", WD = "chipboard_a", LI = "materials/sbox/fx/light_100.vmat";
await Mats( ST, RU, PL, RB, CO, SL, GA, SA, DI, RO, CL, GL, PT, WA, PW, FT, CT, WD, LI );
repeat[ST] = 2.4f; repeat[RU] = 2.6f; repeat[PL] = 1.2f; repeat[RB] = 6; repeat[CO] = 3.2f; repeat[GA] = 2.2f; repeat[SA] = 2.2f; repeat[DI] = 3f; repeat[RO] = 2.2f; repeat[CL] = 2.4f; repeat[WA] = 9; repeat[WD] = 1.6f; repeat[FT] = 8;
const string S = "models/sbox/";
const string DRUM = S + "warehouse/oil_drums/oil_drum_a.vmdl", LOCK = S + "industrial/lockers/locker_group_01.vmdl", PARTS = S + "industrial/parts_drawers/parts_drawers.vmdl", ILIGHT = S + "industrial/industrial_light/industrial_light.vmdl", STRIP = S + "industrial/industrial_strip_light/industrial_strip_light.vmdl",
	GAS = S + "industrial/gas_cylinder_tall/gas_cylinder_tall.vmdl", TYRE = S + "vehicles/wheels/car_tyre/tyre.vmdl", BIGW = S + "vehicles/wheels/tractor_wheel/tractor_wheel.vmdl", BARR = S + "street/concrete_barrier/concrete_barrier.vmdl", CONE = S + "street/traffic_cone/traffic_cone.vmdl",
	CHAIR = S + "office/office_chair/office_chair.vmdl", MON = S + "office/computer_monitor_01/computer_monitor_01.vmdl", KEYB = S + "office/computer_keyboard/computer_keyboard.vmdl", PC = S + "office/computer_drive_unit/computer_drive_unit.vmdl", PCH = S + "home/plastic_chair/plastic_chair.vmdl", FEX = S + "industrial/fire_extinguisher/fire_extinguisher.vmdl",
	JERRY = S + "industrial/petrol_can/petrol_can_01.vmdl", V1 = S + "industrial/roof_vents/roof_vent_1.vmdl", S20 = S + "street/street_signs/sign_speed_20.vmdl", SSTOP = S + "street/street_signs/sign_stop.vmdl", SLAD = S + "industrial/metal_ladder_01/metal_ladder_01.vmdl", PAL = S + "warehouse/wooden_pallet/pallet.vmdl", CONT = S + "warehouse/shipping_container/shipping_container_06.vmdl", CRATE = S + "warehouse/woodencrates/woodencrate_01.vmdl", MIX = S + "construction/cement_mixer/cement_mixer.vmdl";
await Models( $"{DRUM} {LOCK} {PARTS} {ILIGHT} {STRIP} {GAS} {TYRE} {BIGW} {BARR} {CONE} {CHAIR} {MON} {KEYB} {PC} {PCH} {FEX} {JERRY} {V1} {S20} {SSTOP} {SLAD} {PAL} {CONT} {MIX} {CRATE}" );
await Models( "metaldoor02a metaldoor03a toolchest modern_shelving_a6 office_desk cabinet_a3 cabinetb fridge microwave water_drum_01 dangersign01 dangersign02 constructionzonesign signagedanger03 signagedanger04 electricalindustrialpanel1 electricalindustrialpanel2 metal_fence_panel ibc_water_tank vista_pickup vista_flatbed square_metal_stack2 pipe_stack sheet_stack step_ladder_02 skip aircon rock_scatter_pile_05 rockscatterpile06 rock_scatter_pile_01 signagenosmoking01 signageassemblypoint02 cardboardbox02 cardboardbox03 storage_box_01 book_01 models/sbox/home/cafeteria_table/cafeteria_table.vmdl paint_can oilcanbody bulkbaga2 wheelbarrow scrap_block street_cabinet_medium keepclearsign02" );
var root = Root( "Kessler Quarry" ); var rng = new Random( 4141 );
float Rn( float a, float b ) => a + (b - a) * (float)rng.NextDouble();
float Hash( int x, int y ) { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffff) / 65535f; }
float Noise( float x, float y ) { int i = (int)MathF.Floor( x ), j = (int)MathF.Floor( y ); float u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); return (Hash( i, j ) * (1 - u) + Hash( i + 1, j ) * u) * (1 - v) + (Hash( i, j + 1 ) * (1 - u) + Hash( i + 1, j + 1 ) * u) * v - .5f; }
Vector3 V( float x, float y, float z ) => new( x, y, z );

// ---- buckets: one mesh group per finish ----
var style = new Dictionary<string, (Color tint, float smooth, bool solid)> {
	["steel"] = (new Color( .47f, .51f, .52f ), 0, true), ["steelR"] = (new Color( .47f, .51f, .52f ), 40, true), ["rail"] = (new Color( .84f, .6f, .1f ), 0, true), ["mach"] = (new Color( .74f, .5f, .13f ), 0, true), ["machR"] = (new Color( .74f, .5f, .13f ), 40, true),
	["dark"] = (new Color( .16f, .17f, .18f ), 0, true), ["darkR"] = (new Color( .2f, .2f, .21f ), 40, false), ["plate"] = (Color.White, 0, true), ["belt"] = (new Color( .42f, .42f, .42f ), 0, true), ["conc"] = (new Color( .74f, .8f, .88f ), 0, true), ["clad"] = (new Color( .60f, .66f, .62f ), 0, true), ["roof"] = (new Color( .42f, .46f, .47f ), 0, true),
	["plain"] = (Color.White, 0, true), ["glass"] = (Color.White, 0, true), ["stone"] = (Color.White, 60, true), ["agg"] = (new Color( .74f, .72f, .68f ), 60, true), ["berm"] = (new Color( .8f, .8f, .8f ), 50, true), ["bits"] = (new Color( .74f, .72f, .68f ), 0, false), ["rock"] = (new Color( 1, .97f, .92f ), 32, true), ["cream"] = (new Color( .84f, .81f, .7f ), 0, true), ["white"] = (new Color( .86f, .87f, .87f ), 0, true), ["blue"] = (new Color( .13f, .27f, .43f ), 40, true), ["tank"] = (new Color( .8f, .8f, .76f ), 40, true), ["shut"] = (new Color( .55f, .6f, .64f ), 0, true), ["red"] = (new Color( .6f, .1f, .07f ), 0, true), ["mark"] = (new Color( .85f, .62f, .1f ), 0, false), ["water"] = (Color.White, 0, false) };
var buckets = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
void To( string b, Action act ) { int n = faces.Count; act(); if ( !buckets.TryGetValue( b, out var l ) ) buckets[b] = l = new(); l.AddRange( faces.GetRange( n, faces.Count - n ) ); faces.RemoveRange( n, faces.Count - n ); }
GameObject group = null; var log = new List<string>();
GameObject Group( string name, Action act )
{
	cancellationToken.ThrowIfCancellationRequested(); var go = new GameObject( true, name ); go.Parent = root; go.Tags.Add( "world" ); int f0 = faceTotal; double t0 = clock.Elapsed.TotalSeconds; group = go; act();
	foreach ( var (b, l) in buckets ) { var s = style[b]; for ( int i = 0; i < l.Count; i += 4500 ) { faces.AddRange( l.GetRange( i, Math.Min( 4500, l.Count - i ) ) ); Flush( $"{name} {b}", go, s.solid, s.smooth, s.tint, b != "glass" && b != "water" && b != "bits" && b != "mark" ); } }
	buckets.Clear(); log.Add( $"{name}: {faceTotal - f0} f, {clock.Elapsed.TotalSeconds - t0:0.0} s" ); return go;
}

// ---- primitives ----
void QuadN( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n ) { if ( Vector3.Dot( Vector3.Cross( b - a, c - a ), n ) < 0 ) (b, d) = (d, b); Quad( m, a, b, c, d ); }
void Two( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { Quad( m, a, b, c, d ); Quad( m, d, c, b, a ); }
void Prism( string m, Vector2[] s, Vector3 a, Vector3 b, Vector3 up )
{
	Extrude( m, s, a, b, up ); var f = (b - a).Normal; var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal;
	Face( m, s.Select( q => a + r * q.x + w * q.y ).ToArray() ); Face( m, s.Select( q => b + r * q.x + w * q.y ).Reverse().ToArray() );
}
Vector3 UpFor( Vector3 a, Vector3 b ) => MathF.Abs( (b - a).Normal.z ) > .95f ? Vector3.Forward : Vector3.Up;
void Beam( string m, Vector3 a, Vector3 b, float w, float h ) => Prism( m, new Vector2[] { new( -w / 2, -h / 2 ), new( w / 2, -h / 2 ), new( w / 2, h / 2 ), new( -w / 2, h / 2 ) }, a, b, UpFor( a, b ) );
Vector2[] Ring( float r, int seg ) => Enumerable.Range( 0, seg ).Select( i => new Vector2( MathF.Cos( i * MathF.Tau / seg ), MathF.Sin( i * MathF.Tau / seg ) ) * r ).ToArray();
void Cyl( string m, Vector3 a, Vector3 b, float r, int seg = 12, bool caps = true ) { if ( caps ) Prism( m, Ring( r, seg ), a, b, UpFor( a, b ) ); else Extrude( m, Ring( r, seg ), a, b, UpFor( a, b ) ); }
void Cone( string m, Vector3 a, Vector3 b, float ra, float rb, int seg )
{
	var f = (b - a).Normal; var r = Vector3.Cross( f, UpFor( a, b ) ).Normal; var w = Vector3.Cross( r, f ).Normal;
	for ( int i = 0; i < seg; i++ ) { float t = i * MathF.Tau / seg, u = (i + 1) * MathF.Tau / seg; var d = r * MathF.Cos( t ) + w * MathF.Sin( t ); var e = r * MathF.Cos( u ) + w * MathF.Sin( u ); if ( rb < .001f ) { var tri = new[] { a + d * ra, a + e * ra, b }; if ( Vector3.Dot( Vector3.Cross( tri[1] - tri[0], tri[2] - tri[0] ), d ) < 0 ) Array.Reverse( tri ); Face( m, tri ); } else QuadN( m, a + d * ra, a + e * ra, b + e * rb, b + d * rb, d + e ); }
}
// Box in a local right-handed frame.
void Block( string m, Vector3 o, Vector3 ax, Vector3 ay, Vector3 az, Vector3 lo, Vector3 hi )
{
	Vector3 C( int i ) => o + ax * ((i & 1) == 0 ? lo.x : hi.x) + ay * ((i & 2) == 0 ? lo.y : hi.y) + az * ((i & 4) == 0 ? lo.z : hi.z);
	foreach ( var (a, b, c, d) in new[] { (0, 2, 3, 1), (4, 5, 7, 6), (0, 1, 5, 4), (3, 2, 6, 7), (2, 0, 4, 6), (1, 3, 7, 5) } ) Quad( m, C( a ), C( b ), C( c ), C( d ) );
}
// Real trapezoidal sheeting, both faces, with rectangular openings (x0,x1,z0,z1 in sheet coordinates).
void Corr( string m, Vector3 o, Vector3 along, Vector3 up, Vector3 n, float len, Func<float, float> bottom, Func<float, float> top, (float x0, float x1, float z0, float z1)[] holes = null, float pitch = .25f, float depth = .035f, bool inside = true )
{
	holes ??= Array.Empty<(float, float, float, float)>(); var xs = new SortedSet<float>();
	for ( float x = 0; x < len; x += pitch ) foreach ( float k in new[] { 0, .36f, .5f, .86f } ) if ( x + k * pitch < len ) xs.Add( x + k * pitch ); xs.Add( len ); foreach ( var h in holes ) { xs.Add( h.x0 ); xs.Add( h.x1 ); }
	float D( float x ) { float q = x / pitch - MathF.Floor( x / pitch ); return depth * (q < .36f ? 0 : q < .5f ? (q - .36f) / .14f : q < .86f ? 1 : 1 - (q - .86f) / .14f); }
	var l = xs.ToArray();
	for ( int i = 0; i + 1 < l.Length; i++ )
	{
		float a = l[i], b = l[i + 1], c = (a + b) / 2; if ( b - a < .004f ) continue;
		var cuts = holes.Where( h => c > h.x0 && c < h.x1 ).OrderBy( h => h.z0 ).ToArray(); float? low = null;
		void Piece( Func<float, float> z0, Func<float, float> z1 )
		{
			if ( z1( c ) - z0( c ) < .01f ) return; Vector3 P( float x, float z ) => o + along * x + up * z + n * D( x );
			var p = new[] { P( a, z0( a ) ), P( b, z0( b ) ), P( b, z1( b ) ), P( a, z1( a ) ) }; float r = repeat.GetValueOrDefault( m, 3.25f ); var uv = new[] { new Vector2( a, -z0( a ) ) / r, new Vector2( b, -z0( b ) ) / r, new Vector2( b, -z1( b ) ) / r, new Vector2( a, -z1( a ) ) / r };
			bool flip = Vector3.Dot( Vector3.Cross( along, up ), n ) < 0; var pr = p.Reverse().ToArray(); var ur = uv.Reverse().ToArray();
			if ( !flip || inside ) Face( m, p, uv ); if ( flip || inside ) Face( m, pr, ur );
		}
		foreach ( var h in cuts ) { float? lo = low; float hz = h.z0; Piece( x => lo ?? bottom( x ), x => MathF.Min( hz, top( x ) ) ); low = h.z1; }
		float? last = low; Piece( x => last ?? bottom( x ), top );
	}
}
// Flat wall of real thickness with openings and reveals. o is the outer bottom corner, n points outward.
void Wall( string mo, string mi, string mr, Vector3 o, Vector3 along, Vector3 n, float len, float h, float thick, (float x0, float x1, float z0, float z1)[] holes = null, string bo = null, string bi = null, bool ends = true )
{
	holes ??= Array.Empty<(float, float, float, float)>(); var xs = new SortedSet<float> { 0, len }; foreach ( var q in holes ) { xs.Add( q.x0 ); xs.Add( q.x1 ); }
	Vector3 P( float x, float z, float d ) => o + along * x + Vector3.Up * z - n * d; var l = xs.ToArray();
	void Out( string b, Action a ) { if ( b is null ) a(); else To( b, a ); }
	for ( int i = 0; i + 1 < l.Length; i++ )
	{
		float a = l[i], b = l[i + 1], c = (a + b) / 2, z = 0;
		void Piece( float z0, float z1 ) { if ( z1 - z0 < .005f ) return; Out( bo, () => QuadN( mo, P( a, z0, 0 ), P( b, z0, 0 ), P( b, z1, 0 ), P( a, z1, 0 ), n ) ); Out( bi, () => QuadN( mi, P( a, z0, thick ), P( b, z0, thick ), P( b, z1, thick ), P( a, z1, thick ), n * -1 ) ); }
		foreach ( var q in holes.Where( q => c > q.x0 && c < q.x1 ).OrderBy( q => q.z0 ) ) { Piece( z, q.z0 ); z = q.z1; } Piece( z, h );
	}
	Out( bo, () =>
	{
		foreach ( var q in holes )
		{
			QuadN( mr, P( q.x0, q.z0, 0 ), P( q.x0, q.z1, 0 ), P( q.x0, q.z1, thick ), P( q.x0, q.z0, thick ), along ); QuadN( mr, P( q.x1, q.z0, 0 ), P( q.x1, q.z1, 0 ), P( q.x1, q.z1, thick ), P( q.x1, q.z0, thick ), along * -1 );
			if ( q.z1 < h - .01f ) QuadN( mr, P( q.x0, q.z1, 0 ), P( q.x1, q.z1, 0 ), P( q.x1, q.z1, thick ), P( q.x0, q.z1, thick ), Vector3.Down ); if ( q.z0 > .01f ) QuadN( mr, P( q.x0, q.z0, 0 ), P( q.x1, q.z0, 0 ), P( q.x1, q.z0, thick ), P( q.x0, q.z0, thick ), Vector3.Up );
		}
		if ( ends ) { QuadN( mr, P( 0, 0, 0 ), P( 0, h, 0 ), P( 0, h, thick ), P( 0, 0, thick ), along * -1 ); QuadN( mr, P( len, 0, 0 ), P( len, h, 0 ), P( len, h, thick ), P( len, 0, thick ), along ); }
		for ( int i = 0; i + 1 < l.Length; i++ ) if ( !holes.Any( q => q.z1 > h - .01f && l[i] >= q.x0 - .001f && l[i + 1] <= q.x1 + .001f ) ) QuadN( mr, P( l[i], h, 0 ), P( l[i + 1], h, 0 ), P( l[i + 1], h, thick ), P( l[i], h, thick ), Vector3.Up );
	} );
}
void Window( string b, Vector3 o, Vector3 along, Vector3 up, float w, float h, int cols, int rows, float bar = .06f )
{
	To( b, () => { for ( int i = 0; i <= cols; i++ ) Beam( ST, o + along * (w * i / cols), o + along * (w * i / cols) + up * h, bar, bar ); for ( int j = 0; j <= rows; j++ ) Beam( ST, o + up * (h * j / rows) - along * bar / 2, o + up * (h * j / rows) + along * (w + bar / 2), bar * 1.02f, bar * 1.02f ); } );
	To( "glass", () => Two( GL, o, o + along * w, o + along * w + up * h, o + up * h ) );
}
void Rail( Vector3 a, Vector3 b, bool toe = true, float every = 1.6f )
{
	float len = (b - a).Length; int n = Math.Max( 1, (int)MathF.Round( len / every ) );
	To( "rail", () => { for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, i / (float)n ); Beam( ST, p, p + Vector3.Up * 1.08f, .045f, .045f ); } Beam( ST, a + Vector3.Up * 1.1f, b + Vector3.Up * 1.1f, .05f, .05f ); Beam( ST, a + Vector3.Up * .58f, b + Vector3.Up * .58f, .035f, .035f ); if ( toe ) Beam( ST, a + Vector3.Up * .09f, b + Vector3.Up * .09f, .012f, .14f ); } );
}
void Stairs( Vector3 a, Vector3 b, float w, bool left = true, bool right = true )
{
	var h = (b - a).WithZ( 0 ); var f = h.Normal; var r = Vector3.Cross( f, Vector3.Up ); float dz = b.z - a.z; int n = Math.Max( 1, (int)MathF.Ceiling( dz / .2f ) ); float go = h.Length / n;
	To( "plate", () => { for ( int i = 1; i <= n; i++ ) Block( PL, a + f * (go * (i - 1)) + Vector3.Up * (dz * i / n), f, r * -1, Vector3.Up, V( -.02f, -w / 2, -.045f ), V( go + .02f, w / 2, 0 ) ); } );
	To( "steel", () => { foreach ( int s in new[] { -1, 1 } ) Beam( ST, a + r * (s * (w / 2 + .03f)) + Vector3.Up * .02f, b + r * (s * (w / 2 + .03f)) - Vector3.Up * .08f, .05f, .28f ); } );
	if ( left ) Rail( a - r * (w / 2 + .03f), b - r * (w / 2 + .03f), false, 1.4f ); if ( right ) Rail( a + r * (w / 2 + .03f), b + r * (w / 2 + .03f), false, 1.4f );
}
void Deck( float x0, float x1, float y0, float y1, float z, (float x0, float x1, float y0, float y1)[] holes = null )
{
	holes ??= Array.Empty<(float, float, float, float)>(); var xs = new SortedSet<float> { x0, x1 }; var ys = new SortedSet<float> { y0, y1 }; foreach ( var h in holes ) { xs.Add( Math.Clamp( h.x0, x0, x1 ) ); xs.Add( Math.Clamp( h.x1, x0, x1 ) ); ys.Add( h.y0 ); ys.Add( h.y1 ); }
	var X = xs.ToArray(); var Y = ys.ToArray();
	To( "plate", () => { for ( int i = 0; i + 1 < X.Length; i++ ) for ( int j = 0; j + 1 < Y.Length; j++ ) { float cx = (X[i] + X[i + 1]) / 2, cy = (Y[j] + Y[j + 1]) / 2; if ( !holes.Any( h => cx > h.x0 && cx < h.x1 && cy > h.y0 && cy < h.y1 ) ) Box( PL, V( X[i], Y[j], z - .05f ), V( X[i + 1], Y[j + 1], z ) ); } } );
}
// Door leaf standing open; pressing use swings it by `close` degrees to shut. y is the leaf width.
void Leaf( string id, Vector3 at, float yaw, float close, float width, float height ) { var g = Put( id, at, yaw, group ); g.WorldScale = new Vector3( height, width, height ); var d = g.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = close; d.OpenAwayFromPlayer = false; d.AutoClose = false; }
void Text( string s, Vector3 at, float yaw, float size, Color c ) { var go = new GameObject( true, "Lettering" ); go.Parent = group; go.WorldPosition = at * U; go.WorldRotation = Rotation.FromYaw( yaw + 180 ); var t = go.Components.Create<TextRenderer>(); t.Text = s; t.FontSize = 64; t.FontWeight = 700; t.Scale = size * U / 64f; t.Color = c; }
void Board( Vector3 at, float yaw, float w, float h, string bucket, string text, float size, Color ink, bool posts = true )
{
	var n = Rotation.FromYaw( yaw ).Forward; var s = Vector3.Cross( Vector3.Up, n );
	To( bucket, () => Block( ST, at, n, s, Vector3.Up, V( -.02f, -w / 2, -h / 2 ), V( .02f, w / 2, h / 2 ) ) );
	To( "steel", () => { foreach ( int k in new[] { -1, 1 } ) if ( posts ) { var p = at + s * (k * w * .36f) - n * .06f; Beam( ST, V( p.x, p.y, Ground( p.x, p.y ) - .4f ), p + Vector3.Up * (h / 2 - .05f), .07f, .07f ); } } );
	Text( text, at + n * .035f, yaw, size, ink );
}
// Faceted quarried rock: a sphere cut by random planes.
(Vector3[] v, int[][] f) Ico( int sub )
{
	float t = 1.618034f; var v = new List<Vector3> { new( -1, t, 0 ), new( 1, t, 0 ), new( -1, -t, 0 ), new( 1, -t, 0 ), new( 0, -1, t ), new( 0, 1, t ), new( 0, -1, -t ), new( 0, 1, -t ), new( t, 0, -1 ), new( t, 0, 1 ), new( -t, 0, -1 ), new( -t, 0, 1 ) }; v = v.Select( q => q.Normal ).ToList();
	var f = "0,11,5 0,5,1 0,1,7 0,7,10 0,10,11 1,5,9 5,11,4 11,10,2 10,7,6 7,1,8 3,9,4 3,4,2 3,2,6 3,6,8 3,8,9 4,9,5 2,4,11 6,2,10 8,6,7 9,8,1".Split( ' ' ).Select( q => q.Split( ',' ).Select( int.Parse ).ToArray() ).ToList();
	for ( int k = 0; k < sub; k++ ) { var mid = new Dictionary<(int, int), int>(); int M( int a, int b ) { var key = a < b ? (a, b) : (b, a); if ( !mid.TryGetValue( key, out int i ) ) { i = v.Count; v.Add( ((v[a] + v[b]) / 2).Normal ); mid[key] = i; } return i; } f = f.SelectMany( q => { int a = M( q[0], q[1] ), b = M( q[1], q[2] ), c = M( q[2], q[0] ); return new[] { new[] { q[0], a, c }, new[] { q[1], b, a }, new[] { q[2], c, b }, new[] { a, b, c } }; } ).ToList(); }
	return (v.ToArray(), f.ToArray());
}
var ico = new[] { Ico( 0 ), Ico( 1 ), Ico( 2 ) };
void Rock( string m, Vector3 at, float r, int sub )
{
	var cuts = Enumerable.Range( 0, 7 + sub * 2 ).Select( _ => (n: new Vector3( Rn( -1, 1 ), Rn( -1, 1 ), Rn( -1, 1 ) ).Normal, h: Rn( .5f, .85f )) ).ToArray(); float sx = Rn( .85f, 1.3f ), sy = Rn( .75f, 1.1f ), sz = Rn( .6f, .95f ); var rot = Rotation.From( Rn( -15, 15 ), Rn( 0, 360 ), Rn( -15, 15 ) );
	var p = ico[sub].v.Select( d => { float k = 1; foreach ( var c in cuts ) { float q = Vector3.Dot( d, c.n ); if ( q > .05f ) k = MathF.Min( k, c.h / q ); } var e = d * k * r * Rn( .985f, 1.015f ); return at + rot * new Vector3( e.x * sx, e.y * sy, e.z * sz ); } ).ToArray();
	foreach ( var f in ico[sub].f ) Face( m, new[] { p[f[0]], p[f[1]], p[f[2]] } );
}
// Loose heap at its angle of repose with slumps, rilling and a ragged toe.
void Heap( string m, float cx, float cy, float baseZ, float h, float rad, int seed, float ex = 1, float yaw = 0, bool stones = true, float grain = .11f )
{
	const int A = 48, K = 15; float ca = MathF.Cos( yaw ), sa = MathF.Sin( yaw );
	Vector3 P( int a, int k )
	{
		float t = (a % A) * MathF.Tau / A, c = MathF.Cos( t ), s = MathF.Sin( t ), q = k / (float)K, lobe = 1 + .16f * Noise( c * 1.7f + seed, s * 1.7f ) + .1f * Noise( c * 5 + seed, s * 5 );
		float r = q * rad * lobe * (1 + (q > .9f ? .12f * Noise( t * 9, seed ) : 0)), lx = c * r * ex, ly = s * r, x = cx + lx * ca - ly * sa, y = cy + lx * sa + ly * ca;
		float z = baseZ + h * (q < .08f ? .955f : (1 - q) * (1.035f - .22f * q * (1 - q) * 2)) + (k is > 0 and < K ? h * .05f * Noise( x * .55f + seed, y * .55f ) + .16f * Noise( x * 1.9f, y * 1.9f ) : 0);
		return V( x, y, k == K ? Ground( x, y ) - .25f : MathF.Max( z, Ground( x, y ) - .2f ) );
	}
	To( m == GA || m == SA ? "agg" : "stone", () => { for ( int a = 0; a < A; a++ ) { Face( m, new[] { P( 0, 0 ), P( a, 1 ), P( a + 1, 1 ) } ); for ( int k = 1; k < K; k++ ) Quad( m, P( a, k ), P( a, k + 1 ), P( a + 1, k + 1 ), P( a + 1, k ) ); } } );
	if ( stones ) To( "bits", () => { for ( int i = 0; i < 130; i++ ) { float t = Rn( 0, MathF.Tau ), r = rad * Rn( .93f, 1.13f ) * (1 + .1f * Noise( MathF.Cos( t ) * 1.7f + seed, MathF.Sin( t ) * 1.7f )), lx = MathF.Cos( t ) * r * ex, ly = MathF.Sin( t ) * r, x = cx + lx * ca - ly * sa, y = cy + lx * sa + ly * ca, g = Rn( .5f, 1.5f ) * grain; Rock( m, V( x, y, Ground( x, y ) + g * .2f ), g, 0 ); } } );
}
void Trestle( Vector3 l, Vector3 r, float foot )
{
	var s = (r - l).WithZ( 0 ).Normal; float h = l.z - foot, sp = h * .11f; var L = (l - s * sp).WithZ( foot ); var R = (r + s * sp).WithZ( foot ); int n = Math.Max( 1, (int)MathF.Round( h / 2.8f ) );
	To( "steel", () =>
	{
		IBeam( ST, L, l, s, .2f, .2f ); IBeam( ST, R, r, s, .2f, .2f ); Beam( ST, l, r, .16f, .2f );
		for ( int i = 0; i < n; i++ ) { var a = Vector3.Lerp( L, l, i / (float)n ); var b = Vector3.Lerp( R, r, i / (float)n ); var c = Vector3.Lerp( L, l, (i + 1f) / n ); var d = Vector3.Lerp( R, r, (i + 1f) / n ); if ( i > 0 ) Beam( ST, a, b, .1f, .1f ); Beam( ST, a, d, .07f, .07f ); if ( h > 3 ) Beam( ST, b, c, .068f, .068f ); }
		foreach ( var p in new[] { L, R } ) Box( ST, p - V( .2f, .2f, 0 ), p + V( .2f, .2f, .025f ) );
	} );
	To( "conc", () => { foreach ( var p in new[] { L, R } ) Box( CO, p + V( -.4f, -.4f, -.8f ), p + V( .4f, .4f, 0 ) ); } );
}
// Troughed belt conveyor in a lattice gantry. a and b are the belt centre line at tail and head.
void Conveyor( Vector3 a, Vector3 b, float bw, int walk, float truss, float walkFrom, float[] trestles, string cargo )
{
	var f = (b - a).Normal; var r = Vector3.Cross( f, Vector3.Up ).Normal; var w = Vector3.Cross( r, f ); float L = (b - a).Length, hw = bw / 2 + .22f, D = 1.0f; Vector3 P( float t, float x, float z ) => a + f * t + r * x + w * z;
	To( "steel", () =>
	{
		foreach ( int s in new[] { -1, 1 } ) { Beam( ST, P( 0, s * hw, -.16f ), P( truss, s * hw, -.16f ), .08f, .22f ); Beam( ST, P( truss, s * hw, -.1f ), P( L, s * hw, -.1f ), .1f, .1f ); Beam( ST, P( truss, s * hw, -.1f - D ), P( L - .8f, s * hw, -.1f - D ), .1f, .1f ); Beam( ST, P( L - .8f, s * hw, -.1f - D ), P( L, s * hw, -.1f ), .08f, .08f ); }
		int n = (int)MathF.Round( (L - .8f - truss) / 1.8f ); float bay = (L - .8f - truss) / n;
		for ( int i = 0; i <= n; i++ )
		{
			float t = truss + bay * i; foreach ( int s in new[] { -1, 1 } ) { Beam( ST, P( t, s * hw, -.1f ), P( t, s * hw, -.1f - D ), .07f, .07f ); if ( i < n ) Beam( ST, P( t + (i % 2 == 0 ? 0 : bay), s * hw, -.1f - D ), P( t + (i % 2 == 0 ? bay : 0), s * hw, -.1f ), .06f, .06f ); }
			Beam( ST, P( t, -hw, -.1f - D ), P( t, hw, -.1f - D ), .07f, .07f ); if ( i < n ) Beam( ST, P( t, -hw, -.1f - D ), P( t + bay, hw, -.1f - D ), .05f, .05f );
			if ( walk != 0 && t >= walkFrom ) { Beam( ST, P( t, walk * hw, -.62f ), P( t, walk * (hw + 1.12f), -.62f ), .06f, .1f ); Beam( ST, P( t, walk * hw, -1.05f ), P( t, walk * (hw + 1.0f), -.66f ), .05f, .05f ); }
		}
		for ( float t = .8f; t < L - .4f; t += 1.25f ) Beam( ST, P( t, -hw, -.2f ), P( t, hw, -.2f ), .07f, .05f );
	} );
	To( "darkR", () =>
	{
		for ( float t = .8f; t < L - .4f; t += 1.25f ) { float c = bw * .19f, e = bw * .5f; Cyl( ST, P( t, -c, -.075f ), P( t, c, -.075f ), .05f, 6, false ); Cyl( ST, P( t + .06f, c, -.07f ), P( t + .06f, e + .04f, .1f ), .05f, 6 ); Cyl( ST, P( t + .06f, -c, -.07f ), P( t + .06f, -e - .04f, .1f ), .05f, 6 ); }
		for ( float t = 2; t < L - 1; t += 3.75f ) Cyl( ST, P( t, -hw + .05f, -.62f ), P( t, hw - .05f, -.62f ), .05f, 6 );
		foreach ( float t in new[] { 0f, L } ) { Cyl( RB, P( t, -bw / 2, -.3f ), P( t, bw / 2, -.3f ), .3f, 16 ); Cyl( ST, P( t, -hw - .12f, -.3f ), P( t, hw + .12f, -.3f ), .06f, 8 ); }
	} );
	To( "belt", () =>
	{
		float c = bw * .19f, e = bw * .5f; Extrude( RB, new Vector2[] { new( -e, .115f ), new( -c, -.022f ), new( c, -.022f ), new( e, .115f ), new( e, .135f ), new( c, 0 ), new( -c, 0 ), new( -e, .135f ) }, P( 0, 0, 0 ), P( L, 0, 0 ), Vector3.Up );
		Beam( RB, P( .1f, 0, -.58f ), P( L - .2f, 0, -.58f ), bw, .02f );
	} );
	To( "steel", () => { foreach ( int s in new[] { -1, 1 } ) Block( ST, P( .3f, s * bw * .36f, .1f ), f, r * -1, w, V( 0, -.012f, 0 ), V( 3.2f, .012f, .42f ) ); foreach ( float t in new[] { 0f, L } ) foreach ( int s in new[] { -1, 1 } ) Block( ST, P( t, s * (hw + .02f), -.3f ), f, r * -1, w, V( -.35f, -.02f, -.16f ), V( .35f, .02f, .16f ) ); } );
	To( "mach", () => { Block( ST, P( L - .1f, -walk * (hw + .4f) - (walk == 0 ? hw + .4f : 0), -.32f ), f, r * -1, w, V( -.28f, -.25f, -.24f ), V( .28f, .25f, .24f ) ); } );
	To( "machR", () => { float s = walk == 0 ? -1 : -walk; Cyl( ST, P( L - .35f, s * (hw + .4f), -.32f ), P( L - 1.2f, s * (hw + .4f), -.32f ), .19f, 12 ); } );
	if ( cargo != null ) To( "agg", () =>
	{
		int n = (int)((L - 1.4f) / .45f); Vector3 C( int i, int k ) { float t = 1 + i * .45f, x = (k - 2) * bw * .19f; float z = k is 0 or 4 ? .05f : (k == 2 ? .19f : .13f) + .09f * Noise( t * 1.6f, k * 3.1f + L ); return P( t, x * (1 + .15f * Noise( t * 2, k )), z ); }
		for ( int i = 0; i < n; i++ ) for ( int k = 0; k < 4; k++ ) QuadN( cargo, C( i, k ), C( i, k + 1 ), C( i + 1, k + 1 ), C( i + 1, k ), w );
	} );
	if ( walk != 0 )
	{
		To( "plate", () => Block( PL, P( walkFrom, walk * (hw + .59f), -.57f ), f, r * -1, w, V( 0, -.51f, -.02f ), V( L - walkFrom + .1f, .51f, .02f ) ) );
		Rail( P( walkFrom, walk * (hw + 1.1f), -.55f ), P( L + .1f, walk * (hw + 1.1f), -.55f ), true, 1.8f ); if ( b.z < G + 12 ) { Rail( P( L + .08f, walk * (hw + .1f), -.55f ), P( L + .08f, walk * (hw + 1.1f), -.55f ) ); var e = P( walkFrom - .06f, walk * (hw + .6f), -.55f ); float gz = Ground( e.x, e.y ), k = (e.z - gz + .9f) / 3.2512f; Put( SLAD, V( e.x, e.y, gz + k * 1.6256f ), MathF.Atan2( f.y, f.x ) * 180 / MathF.PI, group, k ); }
	}
	foreach ( float t in trestles ) { var p = P( t, 0, 0 ); Trestle( P( t, -hw, -.2f - D ), P( t, hw, -.2f - D ), Ground( p.x, p.y ) + .12f ); }
}
// Tapered plate hopper or chute between two rectangles, with outside stiffeners.
void Funnel( string b, float x0, float x1, float y0, float y1, float zt, float X0, float X1, float Y0, float Y1, float zb, int ribs )
{
	var t = new[] { V( x0, y0, zt ), V( x1, y0, zt ), V( x1, y1, zt ), V( x0, y1, zt ) }; var q = new[] { V( X0, Y0, zb ), V( X1, Y0, zb ), V( X1, Y1, zb ), V( X0, Y1, zb ) };
	To( b, () =>
	{
		for ( int i = 0; i < 4; i++ )
		{
			int j = (i + 1) % 4; Two( RU, q[i], q[j], t[j], t[i] ); Beam( ST, t[i], t[j], .1f, .12f ); var n = Vector3.Cross( q[j] - q[i], t[i] - q[i] ).Normal * .045f;
			for ( int k = 0; k <= ribs; k++ ) { float u = ribs == 0 ? 0 : k / (float)ribs; Beam( ST, Vector3.Lerp( q[i], q[j], u ) + n, Vector3.Lerp( t[i], t[j], u ) + n, .06f, .06f ); }
		}
	} );
}
void Barriers( Vector3 a, Vector3 b, bool ground = false ) { var d = b - a; int n = (int)(d.Length / 2.46f); float yaw = MathF.Atan2( d.y, d.x ) * 180 / MathF.PI; for ( int i = 0; i < n; i++ ) { var p = Vector3.Lerp( a, b, (i + .5f) / n ); if ( ground ) p.z = Ground( p.x, p.y ) - .02f; Put( BARR, p, yaw + Rn( -1.2f, 1.2f ), group, 1, ground ? null : Rotation.LookAt( d.Normal ) ); } }

// ================= Tip ramp, primary hopper and crusher =================
const float YC = -306.5f; float tip = G + 5f;
Group( "Primary crusher", () =>
{
	// Haul ramp of compacted fill held by interlocking concrete blocks
	const float rx0 = 889, rx1 = 916, rx2 = 929, ry0 = -311, ry1 = -302; float Top( float x ) => x < rx1 ? 22.9f + (tip - 22.9f) * Math.Clamp( (x - rx0) / (rx1 - rx0), 0, 1 ) : tip;
	To( "stone", () =>
	{
		for ( float x = rx0 - 3; x < rx2 - .3f; x += 1.25f ) for ( int j = 0; j < 8; j++ )
		{
			Vector3 Q( float X, int k ) { X = MathF.Min( X, rx2 - .3f ); float y = ry0 + .35f + k * (ry1 - ry0 - .7f) / 8; float z = Top( X ) + .07f * Noise( X * .8f, y * .8f ) - (k is 2 or 6 ? .05f : 0); return V( X, y, X < rx0 ? Ground( X, y ) - .1f + MathF.Max( 0, X - rx0 + 1.25f ) * .06f : MathF.Max( z, Ground( X, y ) + .03f ) ); }
			Quad( DI, Q( x, j ), Q( x + 1.25f, j ), Q( x + 1.25f, j + 1 ), Q( x, j + 1 ) );
		}
	} );
	To( "conc", () =>
	{
		void Lego( Vector3 c, bool alongX, float len ) { float g = .012f, t = .4f + Rn( -.015f, .015f ); var h = alongX ? V( len / 2 - g, t, .4f - g ) : V( t, len / 2 - g, .4f - g ); Box( CO, c - h, c + h ); }
		for ( int row = 0; row < 8; row++ )
		{
			float z = G - .3f + row * .8f, off = row % 2 * -.8f; if ( z > tip + .3f ) break;
			for ( float x = rx0 + off; x < rx2; x += 1.6f )
			{
				float a = MathF.Max( x, rx0 ), b = MathF.Min( x + 1.6f, rx2 ), c = (a + b) / 2; if ( b - a < .2f || z > Top( c ) - .05f ) continue;
				foreach ( float y in new[] { ry0, ry1 } ) if ( z + .8f > Ground( c, y ) ) Lego( V( c, y, z + .4f ), true, b - a );
			}
			if ( z < tip - .4f ) for ( float y = ry0 + .4f + off; y < ry1 - .4f; y += 1.6f ) { float a = MathF.Max( y, ry0 + .4f ), b = MathF.Min( y + 1.6f, ry1 - .4f ); if ( b - a > .1f ) Lego( V( rx2 - .4f, (a + b) / 2, z + .4f ), false, b - a ); }
		}
		Box( CO, V( rx2 - 1.1f, -309.4f, tip - .2f ), V( rx2 - .5f, -303.6f, tip + .42f ) );   // wheel stop at the tipping edge
	} );
	Barriers( V( 905, ry0 + .55f, Top( 905 ) + .02f ), V( rx1, ry0 + .55f, tip + .02f ) ); Barriers( V( 905, ry1 - .55f, Top( 905 ) + .02f ), V( rx1, ry1 - .55f, tip + .02f ) );
	Barriers( V( rx1, ry0 + .55f, tip ), V( rx2 - 1, ry0 + .55f, tip ) ); Barriers( V( rx1, ry1 - .55f, tip ), V( rx2 - 1, ry1 - .55f, tip ) );
	// Hopper, grizzly, feeder
	Funnel( "mach", 929.3f, 935.4f, -309.7f, -303.3f, G + 5.35f, 931.2f, 935.1f, -307.4f, -305.6f, G + 3.45f, 5 );
	To( "mach", () => { Block( RU, V( 928.55f, YC, tip + .1f ), V( 1, 0, .06f ).Normal, V( 0, 1, 0 ), Vector3.Up, V( 0, -3.2f, 0 ), V( 1.2f, 3.2f, .04f ) );
		foreach ( float y in new[] { -309.75f, -303.25f } ) Box( RU, V( 929.3f, y - .03f, G + 5.35f ), V( 935.4f, y + .03f, G + 6.3f ) ); Box( RU, V( 935.37f, -309.75f, G + 5.35f ), V( 935.43f, -303.25f, G + 6.5f ) );
		Box( RU, V( 930.9f, -307.55f, G + 2.75f ), V( 937.1f, -305.45f, G + 3.4f ) ); for ( float x = 931.4f; x < 937; x += .8f ) foreach ( float y in new[] { -307.6f, -305.4f } ) Box( ST, V( x - .03f, y - .05f, G + 2.7f ), V( x + .03f, y + .05f, G + 3.45f ) ); } );
	To( "steel", () => { foreach ( float x in new[] { 929.9f, 935f } ) foreach ( float y in new[] { -309.3f, -303.7f } ) { IBeam( ST, V( x, y, G + .3f ), V( x, y, G + 4.78f ), Vector3.Forward, .25f, .25f ); } foreach ( float y in new[] { -309.3f, -303.7f } ) { Beam( ST, V( 929.9f, y, G + .5f ), V( 935, y, G + 3.6f ), .08f, .08f ); IBeam( ST, V( 929.9f, y, G + 3.7f ), V( 935, y, G + 3.7f ), Vector3.Up, .25f, .18f ); } foreach ( float x in new[] { 931.3f, 935f } ) IBeam( ST, V( x, -309.3f, G + 2.5f ), V( x, -303.7f, G + 2.5f ), Vector3.Up, .3f, .2f ); foreach ( float x in new[] { 931.3f, 935f } ) foreach ( float y in new[] { -307.4f, -305.6f } ) Cyl( ST, V( x, y, G + 2.62f ), V( x, y, G + 2.8f ), .1f, 8 ); } );
	To( "conc", () => { foreach ( float x in new[] { 929.95f, 935f } ) foreach ( float y in new[] { -309.3f, -303.7f } ) Box( CO, V( x - .42f, y - .42f, G - .5f ), V( x + .42f, y + .42f, G + .3f ) ); foreach ( int s in new[] { -1, 1 } ) Box( CO, V( 936.9f, YC + s * 1.5f - .42f, G - .6f ), V( 941.2f, YC + s * 1.5f + .42f, G + 2.15f ) ); Box( CO, V( 929.6f, -311.6f, G - .4f ), V( 943.6f, -301.4f, G + .14f ) ); } );
	To( "rock", () => { for ( int i = 0; i < 70; i++ ) { float x = Rn( 930.7f, 935f ), y = Rn( -308.8f, -304.2f ); Rock( RO, V( x, y, G + 4.3f + Rn( -.35f, .35f ) + MathF.Abs( y - YC ) * .22f ), Rn( .25f, .55f ), 1 ); } } );
	// Jaw crusher: ribbed side frames, twin flywheels, belt drive
	To( "mach", () =>
	{
		var prof = new Vector2[] { new( -1.55f, 0 ), new( 1.5f, 0 ), new( 1.75f, .5f ), new( 1.45f, 1.5f ), new( .9f, 2.25f ), new( -.25f, 2.35f ), new( -.6f, 1.75f ), new( -1.75f, 1.75f ), new( -1.8f, .9f ) };
		Prism( RU, prof.Select( q => new Vector2( -q.x, q.y ) ).Reverse().ToArray(), V( 938.9f, YC + .95f, G + 2.15f ), V( 938.9f, YC - .95f, G + 2.15f ), Vector3.Up );
		foreach ( int s in new[] { -1, 1 } ) { for ( int i = 0; i < 6; i++ ) { float x = 937.5f + i * .55f; Box( ST, V( x - .025f, YC + s * 1.02f - .08f, G + 2.15f ), V( x + .025f, YC + s * 1.02f + .08f, G + 3.75f ) ); } Box( ST, V( 937.2f, YC + s * 1.02f - .09f, G + 2.9f ), V( 940.4f, YC + s * 1.02f + .09f, G + 2.96f ) ); Box( ST, V( 937, YC + s * 1.3f - .4f, G + 2.15f ), V( 940.9f, YC + s * 1.3f + .4f, G + 2.24f ) ); }
		Box( RU, V( 936.8f, YC - .95f, G + 3.6f ), V( 938, YC + .95f, G + 4.6f ) );
		Block( ST, V( 940.35f, YC - 1.62f, G + 3.3f ), V( .78f, 0, -.62f ).Normal, V( 0, 1, 0 ), V( .62f, 0, .78f ).Normal, V( -1.5f, -.1f, -.55f ), V( 1.35f, .1f, .55f ) );
	} );
	To( "darkR", () => { foreach ( int s in new[] { -1, 1 } ) { var c = V( 939.2f, YC, G + 3.85f ); Cyl( ST, c + V( 0, s * 1.16f, 0 ), c + V( 0, s * 1.44f, 0 ), .92f, 24 ); Cyl( ST, c + V( 0, s * 1.44f, 0 ), c + V( 0, s * 1.56f, 0 ), .22f, 12 ); } } );
	To( "red", () => { foreach ( int s in new[] { 1 } ) for ( int k = 0; k < 6; k++ ) { float t = k * MathF.PI / 3; var c = V( 939.2f, YC + s * 1.455f, G + 3.85f ); Beam( ST, c + V( MathF.Cos( t ), 0, MathF.Sin( t ) ) * .22f, c + V( MathF.Cos( t ), 0, MathF.Sin( t ) ) * .8f, .1f, .03f ); } } );
	To( "blue", () => { Cyl( ST, V( 941.55f, YC - 1.45f, G + 2.6f ), V( 941.55f, YC - .3f, G + 2.6f ), .34f, 14 ); } ); To( "steel", () => Box( ST, V( 941f, YC - 1.75f, G + 2.05f ), V( 942.05f, YC - .2f, G + 2.26f ) ) );
	// Crusher house
	const float hx0 = 936.2f, hx1 = 943.2f, hy0 = -311.2f, hy1 = -301.8f; float eave = G + 9.6f;
	To( "steel", () =>
	{
		foreach ( float x in new[] { hx0, 939.7f, hx1 } ) foreach ( float y in new[] { hy0, hy1 } ) { float t = y == hy0 ? eave : eave + 1; IBeam( ST, V( x, y, G + .1f ), V( x, y, t ), Vector3.Forward, .26f, .24f ); Box( ST, V( x - .22f, y - .22f, G + .13f ), V( x + .22f, y + .22f, G + .17f ) ); }
		foreach ( float x in new[] { hx0, 939.7f, hx1 } ) IBeam( ST, V( x, hy0 - .3f, eave - .03f ), V( x, hy1 + .3f, eave + 1.03f ), Vector3.Up, .3f, .18f );
		foreach ( float y in new[] { hy0, hy1 } ) foreach ( float z in new[] { 5.1f, 7.3f, 9.4f } ) Beam( ST, V( hx0, y, G + z ), V( hx1, y, G + z ), .12f, .16f );
		foreach ( float x in new[] { hx0, hx1 } ) foreach ( float z in new[] { 5.1f, 7.3f, 9.4f } ) if ( z > 6 || x == hx1 ) Beam( ST, V( x, hy0, G + z ), V( x, hy1, G + z ), .12f, .16f );
		Beam( ST, V( hx0, hy1, G + 2.4f ), V( 939.7f, hy1, G + 5 ), .08f, .08f ); Beam( ST, V( 939.7f, hy1, G + 2.4f ), V( hx0, hy1, G + 5 ), .078f, .078f );
		for ( int i = 0; i < 6; i++ ) { float k = i / 5f, y = hy0 + (hy1 - hy0) * k; Beam( ST, V( hx0 - .4f, y, eave + k + .2f ), V( hx1 + .4f, y, eave + k + .2f ), .08f, .14f ); }
		foreach ( float y0 in new[] { hy0 + .1f, -304.5f } ) { foreach ( float x in new[] { hx0, 939.7f, hx1 } ) Beam( ST, V( x, y0, G + 2.3f ), V( x, y0 + 2.4f, G + 2.3f ), .12f, .16f ); foreach ( float y in new[] { y0, y0 + 2.4f } ) Beam( ST, V( hx0, y, G + 2.3f ), V( hx1, y, G + 2.3f ), .1f, .16f ); foreach ( float x in new[] { hx0 + .1f, hx1 } ) { float y = y0 < -308 ? y0 + 2.4f : y0; Beam( ST, V( x, y, G + .06f ), V( x, y, G + 2.3f ), .1f, .1f ); } }
	} );
	To( "clad", () =>
	{
		Corr( RU, V( hx0, hy0 - .16f, 0 ), V( 1, 0, 0 ), Vector3.Up, V( 0, -1, 0 ), hx1 - hx0, x => G + 7.1f, x => eave ); Corr( RU, V( hx0, hy1 + .16f, 0 ), V( 1, 0, 0 ), Vector3.Up, V( 0, 1, 0 ), hx1 - hx0, x => G + 5f, x => eave + 1, new[] { (1.2f, 5.8f, G + 6.4f, G + 7.4f) } );
		Corr( RU, V( hx1 + .16f, hy0, 0 ), V( 0, 1, 0 ), Vector3.Up, V( 1, 0, 0 ), hy1 - hy0, x => G + 5f, x => eave + x / (hy1 - hy0) ); Corr( RU, V( hx0 - .16f, hy0, 0 ), V( 0, 1, 0 ), Vector3.Up, V( -1, 0, 0 ), hy1 - hy0, x => G + 7.2f, x => eave + x / (hy1 - hy0) );
	} );
	Window( "steel", V( hx0 + 1.2f, hy1 + .16f, G + 6.4f ), V( 1, 0, 0 ), Vector3.Up, 4.6f, 1, 5, 1 );
	To( "roof", () => { var up = V( 0, hy1 - hy0, 1 ).Normal; Corr( RU, V( hx0 - .5f, hy0 - .5f, eave + .25f ), V( 1, 0, 0 ), up, Vector3.Cross( V( 1, 0, 0 ), up ), hx1 - hx0 + 1, x => 0, x => 10.45f ); } );
	Deck( hx0, hx1, hy0 + .1f, hy0 + 2.5f, G + 2.4f ); Deck( hx0, hx1, -304.5f, -302.1f, G + 2.4f );
	Rail( V( hx0, hy0 + .12f, G + 2.4f ), V( hx1, hy0 + .12f, G + 2.4f ) ); Rail( V( hx0 + .05f, hy0 + .1f, G + 2.4f ), V( hx0 + .05f, hy0 + 2.5f, G + 2.4f ) ); Rail( V( 941.6f, hy0 + 2.5f, G + 2.4f ), V( hx1, hy0 + 2.5f, G + 2.4f ) ); Rail( V( hx1, hy0 + 1.3f, G + 2.4f ), V( hx1, hy0 + 2.5f, G + 2.4f ) );
	Rail( V( hx0, -302.1f, G + 2.4f ), V( hx1, -302.1f, G + 2.4f ) ); Rail( V( 941.6f, -304.5f, G + 2.4f ), V( hx1, -304.5f, G + 2.4f ) ); Rail( V( hx1, -304.5f, G + 2.4f ), V( hx1, -303.3f, G + 2.4f ) ); Rail( V( hx0 + .05f, -304.5f, G + 2.4f ), V( hx0 + .05f, -302.1f, G + 2.4f ) );
	Stairs( V( 946.6f, hy0 + .74f, G ), V( hx1, hy0 + .74f, G + 2.4f ), 1.1f ); Stairs( V( 946.6f, -302.72f, G ), V( hx1, -302.72f, G + 2.4f ), 1.1f );
	Lamp( V( 939.7f, -304.4f, G + 7.2f ), 11, new Color( 1, .9f, .72f ) * 2, group ); Put( ILIGHT, V( 939.7f, -304.6f, G + 9.4f ), 0, group, 1, null, false );
	Put( "dangersign01", V( hx1 + .35f, -302.7f, G + 1.6f ), 0, group, 1, null, false ); To( "steel", () => { Beam( ST, V( hx1 + .3f, -302.7f, G ), V( hx1 + .3f, -302.7f, G + 1.75f ), .05f, .05f ); } );
	// Raised control cabin overlooking the hopper
	const float qx0 = 930.2f, qx1 = 934.2f, qy0 = -301.1f, qy1 = -298.3f; float qz = G + 5.4f; var X = V( 1, 0, 0 ); var Y = V( 0, 1, 0 );
	To( "steel", () => { foreach ( float x in new[] { qx0 + .1f, qx1 - .1f } ) foreach ( float y in new[] { qy0 + .1f, qy1 - .1f } ) { Beam( ST, V( x, y, G ), V( x, y, qz - .2f ), .16f, .16f ); } foreach ( float y in new[] { qy0 + .1f, qy1 - .1f } ) { Beam( ST, V( qx0 + .1f, y, G + .3f ), V( qx1 - .1f, y, qz - .3f ), .07f, .07f ); Beam( ST, V( qx1 - .1f, y, G + .3f ), V( qx0 + .1f, y, qz - .3f ), .068f, .068f ); } Box( ST, V( qx0 - 1.3f, qy0 - .05f, qz - .22f ), V( qx1 + .05f, qy1 + .05f, qz - .02f ) ); Beam( ST, V( qx0 - 1.2f, qy0 + .05f, G ), V( qx0 - 1.2f, qy0 + .05f, qz - .2f ), .12f, .12f ); Beam( ST, V( qx0 - 1.2f, qy1 - .05f, G ), V( qx0 - 1.2f, qy1 - .05f, qz - .2f ), .12f, .12f ); } );
	To( "conc", () => { foreach ( float x in new[] { qx0 - 1.2f, qx0 + .1f, qx1 - .1f } ) foreach ( float y in new[] { qy0 + .1f, qy1 - .1f } ) Box( CO, V( x - .3f, y - .3f, G - .5f ), V( x + .3f, y + .3f, G + .12f ) ); } );
	void CW( Vector3 o, Vector3 al, Vector3 n, float len, params (float, float, float, float)[] h ) => Wall( CL, ST, ST, o, al, n, len, 2.45f, .08f, h, "white", "white" );
	CW( V( qx0, qy0, qz ), X, Y * -1, 4, (.3f, 3.7f, .95f, 2.1f) ); CW( V( qx1, qy0, qz ), Y, X, 2.8f, (.3f, 2.5f, .95f, 2.1f) ); CW( V( qx0, qy1, qz ), X, Y, 4 ); CW( V( qx0, qy0, qz ), Y, X * -1, 2.8f, (1.35f, 2.45f, 0, 2.15f) );
	Window( "dark", V( qx0 + .3f, qy0 + .04f, qz + .95f ), X, Vector3.Up, 3.4f, 1.15f, 3, 1 ); Window( "dark", V( qx1 - .04f, qy0 + .3f, qz + .95f ), Y, Vector3.Up, 2.2f, 1.15f, 2, 1 );
	To( "plain", () => { Quad( FT, V( qx0, qy0, qz ), V( qx1, qy0, qz ), V( qx1, qy1, qz ), V( qx0, qy1, qz ) ); Quad( CT, V( qx0, qy1, qz + 2.45f ), V( qx1, qy1, qz + 2.45f ), V( qx1, qy0, qz + 2.45f ), V( qx0, qy0, qz + 2.45f ) ); } );
	To( "roof", () => Box( RU, V( qx0 - .3f, qy0 - .45f, qz + 2.47f ), V( qx1 + .3f, qy1 + .2f, qz + 2.6f ) ) );
	Deck( qx0 - 1.3f, qx0, qy0 - .05f, qy1 + .05f, qz ); Rail( V( qx0 - 1.25f, qy0, qz ), V( qx0 - .05f, qy0, qz ) ); Rail( V( qx0 - 1.25f, qy1, qz ), V( qx0 - .05f, qy1, qz ) ); Rail( V( qx0 - 1.27f, qy0, qz ), V( qx0 - 1.27f, qy0 + 1.35f, qz ) );
	{ float gx = 921.6f; Stairs( V( gx, -299.0f, Ground( gx, -299 ) ), V( qx0 - 1.3f, -299.0f, qz ), .95f ); }
	Leaf( "metaldoor03a", V( qx0 + .02f, qy0 + 2.42f, qz ), 100, -100, .88f, .78f ); Put( "office_desk", V( 932.4f, qy0 + .62f, qz ), 90, group ); Put( MON, V( 932.2f, qy0 + .6f, qz + .81f ), 90, group, 1, null, false ); Put( KEYB, V( 932.2f, qy0 + .95f, qz + .81f ), 90, group, 1, null, false ); Put( CHAIR, V( 932.2f, qy0 + 1.55f, qz ), -80, group ); Put( "electricalindustrialpanel1", V( 932.6f, qy1 - .08f, qz + 1.35f ), -90, group, 1, null, false );
	KitPut( "light_tube", V( 932.2f, -299.7f, qz + 2.45f ), 0, group, "grey", 1, null, false ); Lamp( V( 932.2f, -299.7f, qz + 2.05f ), 4.5f, new Color( 1, .93f, .82f ) * 1.3f, group );
} );

// ================= Screening tower =================
const float tx0 = 971.5f, tx1 = 980.5f, ty0 = -310.5f, ty1 = -302.5f, L1 = 5.2f, L2 = 8.4f, L3 = 11.3f, L4 = 15.3f;
Group( "Screening tower", () =>
{
	var X = V( 1, 0, 0 ); var Y = V( 0, 1, 0 ); float tm = 976f;
	To( "conc", () => { Box( CO, V( tx0 - 1.2f, ty0 - 2.6f, G - .4f ), V( tx1 + 1.2f, ty1 + 1.2f, G + .14f ) ); foreach ( float x in new[] { tx0, tm, tx1 } ) foreach ( float y in new[] { ty0, ty1 } ) Box( CO, V( x - .45f, y - .45f, G ), V( x + .45f, y + .45f, G + .4f ) ); } );
	To( "steel", () =>
	{
		foreach ( float x in new[] { tx0, tm, tx1 } ) foreach ( float y in new[] { ty0, ty1 } ) { IBeam( ST, V( x, y, G + .4f ), V( x, y, G + (y == ty0 ? L4 : L4 + .9f) ), Vector3.Forward, .32f, .3f, .016f, .024f ); Box( ST, V( x - .28f, y - .28f, G + .4f ), V( x + .28f, y + .28f, G + .44f ) ); }
		foreach ( float z in new[] { L1, L2, L3 } )
		{
			foreach ( float y in new[] { ty0, ty1 } ) IBeam( ST, V( tx0, y, G + z - .22f ), V( tx1, y, G + z - .22f ), Vector3.Up, .32f, .18f ); foreach ( float x in new[] { tx0, tx1 } ) IBeam( ST, V( x, ty0, G + z - .22f ), V( x, ty1, G + z - .22f ), Vector3.Up, .32f, .18f );
			foreach ( float y in new[] { -308.3f, -304.7f } ) IBeam( ST, V( tx0, y, G + z - .2f ), V( tx1, y, G + z - .2f ), Vector3.Up, .28f, .14f );
			for ( float x = tx0 + 1.5f; x < tx1 - 1; x += 1.5f ) { Beam( ST, V( x, ty0, G + z - .13f ), V( x, -308.3f, G + z - .13f ), .07f, .14f ); Beam( ST, V( x, -304.7f, G + z - .13f ), V( x, ty1, G + z - .13f ), .07f, .14f ); }
		}
		void X4( Vector3 a, Vector3 b, float z0, float z1 ) { Beam( ST, a.WithZ( G + z0 ), b.WithZ( G + z1 ), .09f, .09f ); Beam( ST, b.WithZ( G + z0 ), a.WithZ( G + z1 ), .088f, .088f ); }
		X4( V( tx0, ty0, 0 ), V( tm, ty0, 0 ), .5f, L1 - .4f ); X4( V( tm, ty1, 0 ), V( tx1, ty1, 0 ), L1, L2 - .4f ); X4( V( tx0, ty1, 0 ), V( tm, ty1, 0 ), L1, L2 - .4f ); X4( V( tx1, ty0, 0 ), V( tx1, ty1, 0 ), L1, L2 - .4f ); X4( V( tx0, ty0, 0 ), V( tx0, ty1, 0 ), L1, L2 - .4f ); X4( V( tx0, ty0, 0 ), V( tm, ty0, 0 ), L1, L2 - .4f );
		foreach ( float x in new[] { tx0, tm, tx1 } ) IBeam( ST, V( x, ty0 - .5f, G + L4 - .06f ), V( x, ty1 + .5f, G + L4 + .96f ), Vector3.Up, .3f, .18f ); for ( int i = 0; i < 6; i++ ) { float k = i / 5f, y = ty0 + (ty1 - ty0) * k; Beam( ST, V( tx0 - .5f, y, G + L4 + .9f * k + .2f ), V( tx1 + .5f, y, G + L4 + .9f * k + .2f ), .08f, .14f ); }
		foreach ( float z in new[] { 9.9f, 13.2f } ) { Beam( ST, V( tx0, ty1, G + z ), V( tx1, ty1, G + z ), .1f, .14f ); Beam( ST, V( tx1, ty0, G + z ), V( tx1, ty1, G + z ), .1f, .14f ); if ( z < 11 || z > 13.4f ) Beam( ST, V( tx0, ty0, G + z ), V( tx0, ty1, G + z ), .1f, .14f ); }
		Beam( ST, V( tx0, ty0, G + 13.4f ), V( tx1, ty0, G + 13.4f ), .1f, .14f );
	} );
	// Stairs on the south face
	float ya = -311.2f, yb = -312.25f; Deck( 979.2f, tx1 + .1f, yb - .5f, ty0 - .1f, G + L1 ); Deck( 973.6f, 975f, yb - .5f, ty0 - .1f, G + L2 ); Deck( 978.8f, tx1 + .1f, ya - .55f, ty0 - .1f, G + L3 );
	Stairs( V( 972.2f, ya, G + .06f ), V( 979.2f, ya, G + L1 ), .92f ); Stairs( V( 979.2f, yb, G + L1 ), V( 975f, yb, G + L2 ), .92f ); Stairs( V( 975f, ya, G + L2 ), V( 978.8f, ya, G + L3 ), .92f );
	Rail( V( tx1 + .06f, yb - .5f, G + L1 ), V( tx1 + .06f, ty0, G + L1 ) ); Rail( V( 979.2f, yb - .5f, G + L1 ), V( tx1 + .06f, yb - .5f, G + L1 ) ); Rail( V( 973.64f, yb - .5f, G + L2 ), V( 973.64f, ty0, G + L2 ) ); Rail( V( 973.64f, yb - .5f, G + L2 ), V( 975f, yb - .5f, G + L2 ) ); Rail( V( tx1 + .06f, ya - .55f, G + L3 ), V( tx1 + .06f, ty0, G + L3 ) ); Rail( V( 978.8f, ya - .55f, G + L3 ), V( tx1 + .06f, ya - .55f, G + L3 ) );
	To( "steel", () => { foreach ( var (x, y, z) in new[] { (tx1 + .05f, yb - .45f, L1), (979.25f, yb - .45f, L1), (973.65f, yb - .45f, L2), (974.95f, yb - .45f, L2), (tx1 + .05f, ya - .5f, L3) } ) Beam( ST, V( x, y, G + .06f ), V( x, y, G + z - .05f ), .12f, .12f ); foreach ( var (x0, x1, y0, z) in new[] { (979.2f, tx1, yb, L1), (973.6f, 975f, yb, L2), (978.8f, tx1, ya, L3) } ) foreach ( float x in new[] { x0 + .06f, x1 } ) Beam( ST, V( x, y0 - .45f, G + z - .12f ), V( x, ty0, G + z - .12f ), .08f, .14f ); } );
	// Decks with cut-outs for the screen and chutes
	var well = (973.6f, 979.4f, -308.2f, -304.8f); Deck( tx0, tx1, ty0 - .1f, ty1, G + L1, new[] { (973.4f, 979.5f, -307.9f, -305.1f) } ); Deck( tx0, tx1, ty0 - .1f, ty1, G + L2, new[] { well } ); Deck( tx0, tx1, ty0 - .1f, ty1, G + L3, new[] { (tx0, 976.3f, -307.6f, -305.66f) } );
	foreach ( var (z, x0, x1, y0, y1) in new[] { (L1, 973.4f, 979.5f, -307.9f, -305.1f), (L2, 973.6f, 979.4f, -308.2f, -304.8f) } ) { Rail( V( x0, y0, G + z ), V( x1, y0, G + z ) ); Rail( V( x0, y1, G + z ), V( x1, y1, G + z ) ); Rail( V( x0, y0, G + z ), V( x0, y1, G + z ) ); Rail( V( x1, y0, G + z ), V( x1, y1, G + z ) ); }
	Rail( V( 973.6f, -307.6f, G + L3 ), V( 976.3f, -307.6f, G + L3 ) ); Rail( V( 973.6f, -305.68f, G + L3 ), V( 976.3f, -305.68f, G + L3 ) ); Rail( V( 976.3f, -307.6f, G + L3 ), V( 976.3f, -305.68f, G + L3 ) );
	Rail( V( tx0, ty0, G + L1 ), V( 979.2f, ty0, G + L1 ) ); Rail( V( tx0, ty1, G + L1 ), V( tx1, ty1, G + L1 ) ); Rail( V( tx0, ty0, G + L1 ), V( tx0, ty1, G + L1 ) ); Rail( V( tx1, ty0, G + L1 ), V( tx1, ty1, G + L1 ) );
	Rail( V( 975, ty0, G + L2 ), V( tx1, ty0, G + L2 ) ); Rail( V( tx0, ty0, G + L2 ), V( 973.6f, ty0, G + L2 ) ); Rail( V( tx0, ty0, G + L3 ), V( 978.8f, ty0, G + L3 ) );
	// Inclined vibrating screen on springs
	var sf = V( 5.6f, 0, -1.25f ).Normal; var su = Vector3.Cross( sf, V( 0, 1, 0 ) ); var so = V( 973.8f, YC, G + 10.05f );
	To( "mach", () =>
	{
		foreach ( int s in new[] { -1, 1 } ) { Block( RU, so, sf, Y, su, V( 0, s * 1.2f - .02f, -.75f ), V( 5.7f, s * 1.2f + .02f, .55f ) ); for ( float x = .4f; x < 5.6f; x += .62f ) Block( ST, so, sf, Y, su, V( x - .03f, s * 1.27f - .05f, -.7f ), V( x + .03f, s * 1.27f + .05f, .5f ) ); Block( ST, so, sf, Y, su, V( 0, s * 1.27f - .06f, .5f ), V( 5.7f, s * 1.27f + .06f, .58f ) ); }
		Block( RU, so, sf, Y, su, V( -.04f, -1.2f, -.75f ), V( 0, 1.2f, .55f ) ); Block( ST, so, sf, Y, su, V( 2.4f, -1.45f, .58f ), V( 3.2f, 1.45f, .72f ) );
	} );
	To( "machR", () => Cyl( ST, so + sf * 2.8f + su * .98f - Y * 1.35f, so + sf * 2.8f + su * .98f + Y * 1.35f, .27f, 14 ) );
	To( "dark", () => { foreach ( float z in new[] { .1f, -.3f } ) for ( float x = .1f; x < 5.6f; x += .16f ) Block( ST, so, sf, Y, su, V( x, -1.18f, z ), V( x + .07f, 1.18f, z + .03f ) ); } );
	To( "stone", () => { for ( int i = 0; i < 9; i++ ) for ( int j = 0; j < 4; j++ ) { Vector3 Q( int a, int b ) => so + sf * (.2f + a * .5f) + Y * (-1.1f + b * .55f) + su * (.2f + .12f * Noise( a * 1.3f, b * 1.7f ) - a * .012f); Quad( GA, Q( i, j ), Q( i + 1, j ), Q( i + 1, j + 1 ), Q( i, j + 1 ) ); } } );
	To( "steel", () => { foreach ( float x in new[] { 1f, 4.7f } ) foreach ( int s in new[] { -1, 1 } ) { var p = so + sf * x + Y * (s * 1.55f) - su * .35f; Beam( ST, V( p.x, p.y, G + L2 - .1f ), p - Vector3.Up * .4f, .16f, .16f ); Block( ST, p, X, Y, Vector3.Up, V( -.18f, s > 0 ? -.35f : -.15f, .03f ), V( .18f, s > 0 ? .15f : .35f, .08f ) ); } } );
	To( "darkR", () => { foreach ( float x in new[] { 1f, 4.7f } ) foreach ( int s in new[] { -1, 1 } ) { var p = so + sf * x + Y * (s * 1.55f) - su * .35f; for ( int k = 0; k < 5; k++ ) Cyl( ST, p + Vector3.Up * (-.39f + k * .085f), p + Vector3.Up * (-.34f + k * .085f), .11f, 10 ); } } );
	// Head chute from the feed belt, then the three product chutes
	Funnel( "mach", 973f, 975.3f, -307.25f, -305.78f, G + 12.35f, 973.9f, 975f, -307.2f, -305.8f, G + 10.75f, 2 );
	To( "mach", () => { Box( RU, V( 975.25f, -307.4f, G + 12.3f ), V( 975.31f, -305.68f, G + 13.7f ) ); foreach ( float y in new[] { -307.4f, -305.73f } ) Box( RU, V( 973.4f, y, G + 12.35f ), V( 975.28f, y + .05f, G + 13.7f ) ); Box( RU, V( 973.4f, -307.4f, G + 13.7f ), V( 975.31f, -305.68f, G + 13.75f ) ); } );
	foreach ( var (x0, x1, cx, cy) in new[] { (973.65f, 975.5f, 974.5f, -306.5f), (975.52f, 977.4f, 976.4f, -306f), (977.42f, 979.35f, 978.4f, -306.5f) } ) { Funnel( "mach", x0, x1, -307.85f, -305.15f, G + L2 - .45f, cx - .32f, cx + .32f, cy - .32f, cy + .32f, G + 4.7f, 2 ); To( "mach", () => { foreach ( var (a, b) in new[] { (V( -.32f, -.32f, 0 ), V( .32f, -.3f, 0 )), (V( -.32f, .3f, 0 ), V( .32f, .32f, 0 )), (V( -.32f, -.32f, 0 ), V( -.3f, .32f, 0 )), (V( .3f, -.32f, 0 ), V( .32f, .32f, 0 )) } ) Box( RU, a + V( cx, cy, G + 3.75f ), b + V( cx, cy, G + 4.75f ) ); } ); }
	// Cladding around the dusty upper half; the south side stays open to the stairs
	To( "clad", () =>
	{
		Corr( RU, V( tx0, ty1 + .2f, 0 ), X, Vector3.Up, Y, 9, x => G + L2 - .3f, x => G + L4 + .9f, new[] { (1.2f, 3.6f, G + 12.1f, G + 13.1f), (5.4f, 7.8f, G + 12.1f, G + 13.1f) } ); Corr( RU, V( tx1 + .2f, ty0, 0 ), Y, Vector3.Up, X, 8, x => G + L2 - .3f, x => G + L4 + x / 8 * .9f, new[] { (2.8f, 5.2f, G + 12.1f, G + 13.1f) } );
		Corr( RU, V( tx0 - .2f, ty0, 0 ), Y, Vector3.Up, X * -1, 8, x => G + L2 - .3f, x => G + L4 + x / 8 * .9f, new[] { (2.2f, 6.05f, G + 10.6f, G + 13.6f) } ); Corr( RU, V( tx0, ty0 - .2f, 0 ), X, Vector3.Up, Y * -1, 9, x => G + 13.4f, x => G + L4 );
	} );
	Window( "steel", V( tx0 + 1.2f, ty1 + .2f, G + 12.1f ), X, Vector3.Up, 2.4f, 1, 3, 1 ); Window( "steel", V( tx0 + 5.4f, ty1 + .2f, G + 12.1f ), X, Vector3.Up, 2.4f, 1, 3, 1 ); Window( "steel", V( tx1 + .2f, ty0 + 2.8f, G + 12.1f ), Y, Vector3.Up, 2.4f, 1, 3, 1 );
	To( "roof", () => { var up = V( 0, 8, .9f ).Normal; Corr( RU, V( tx0 - .6f, ty0 - .7f, G + L4 + .2f ), X, up, Vector3.Cross( X, up ), 10.2f, x => 0, x => 9.4f ); } );
	Lamp( V( 978, -308.8f, G + 14 ), 10, new Color( 1, .9f, .72f ) * 1.8f, group ); Put( ILIGHT, V( 978, -308.8f, G + L4 + .1f ), 0, group, 1, null, false );
	Put( "electricalindustrialpanel1", V( tx0 + .2f, -303.6f, G + L1 + 1.4f ), 0, group, 1, null, false ); To( "steel", () => { foreach ( float y in new[] { -303.7f, -302.8f } ) Beam( ST, V( tx0 + .17f, y, G + L1 ), V( tx0 + .17f, y, G + L1 + 1.9f ), .05f, .05f ); } );
	Board( V( 976, ty0 - .3f, G + 14.35f ), -90, 7.6f, 1.15f, "white", "KESSLER AGGREGATES", .62f, new Color( .08f, .14f, .2f ), false );
	Put( "signagedanger03", V( 972f, -311.83f, G + 1.5f ), -90, group, 1, null, false );
} );

// ================= Conveyors =================
Group( "Feed conveyor", () => { Conveyor( V( 936.2f, YC, G + .95f ), V( 974.1f, YC, G + 12.6f ), .9f, -1, 7.4f, 14f, new[] { 14.5f, 22f, 30f }, GA );
	To( "steel", () => { foreach ( float x in new[] { 936.6f, 941.8f, 943.0f } ) foreach ( int s in new[] { -1, 1 } ) Beam( ST, V( x, YC + s * .67f, G + .06f ), V( x, YC + s * .67f, G + .85f + (x - 936.2f) * .3f ), .09f, .09f ); } );
	// flight up to the gantry walkway
	var f = (V( 974.1f, YC, 12.6f ) - V( 936.2f, YC, .95f )).Normal; var w = Vector3.Cross( Vector3.Cross( f, Vector3.Up ).Normal, f ); var p = V( 936.2f, YC, G + .95f ) + f * 14 - w * .55f; Stairs( V( p.x - 4.9f, YC + 1.24f, G ), V( p.x, YC + 1.24f, p.z ), 1.04f ); Stairs( V( 975.35f, YC + 1.3f, G + L3 ), V( 974.22f, YC + 1.3f, G + 12.04f ), .84f, false, false ); } );
Group( "Product conveyors", () =>
{
	Conveyor( V( 974.5f, -307f, G + 3.2f ), V( 974.9f, -282.6f, G + 8.6f ), .8f, -1, 4.8f, 5.4f, new[] { 9.5f, 16f }, SA );
	Conveyor( V( 976.1f, -306.4f, G + 3.2f ), V( 993.6f, -283.3f, G + 9.4f ), .8f, 0, 5.2f, 99, new[] { 10f, 19.5f }, GA );
	Conveyor( V( 977.9f, -306.5f, G + 3.2f ), V( 1016.8f, -306.5f, G + 9.8f ), .8f, 1, 3.6f, 4.2f, new[] { 8f, 17f, 28f }, GA );
	To( "steel", () => { foreach ( var (x, y) in new[] { (973.9f, -306.8f), (975.1f, -306.8f), (977.2f, -306.6f), (978.2f, -307.1f), (978.2f, -305.9f), (980.4f, -307.12f), (980.4f, -305.88f) } ) Beam( ST, V( x, y, G + .06f ), V( x, y, G + 3f ), .1f, .1f ); } );
} );
Group( "Stockpiles", () =>
{
	Heap( SA, 974.95f, -281.6f, G, 6.7f, 8.4f, 11, 1, 0, true, .05f ); Heap( GA, 994.1f, -282.6f, G, 7.5f, 9.7f, 23 ); Heap( GA, 1017.6f, -306.5f, G, 7.9f, 10.2f, 37, 1, 0, true, .16f );
	// reclaimed dregs and a half-loaded face beside the coarse pile
	Heap( DI, 1036.5f, -291.5f, G, 2.7f, 4.6f, 51, 1.7f, .5f ); Heap( RO, 1028f, -284f, G, 3.1f, 4.9f, 57, 1.3f, 1.1f, false );
	To( "rock", () => { for ( int i = 0; i < 16; i++ ) { float t = Rn( 0, 6.28f ), r = Rn( 3.2f, 6.2f ); float x = 1028 + MathF.Cos( t ) * r, y = -284 + MathF.Sin( t ) * r, s = Rn( .25f, .7f ); Rock( RO, V( x, y, Ground( x, y ) + s * .25f ), s, 1 ); } } );
	To( "conc", () => { for ( int i = 0; i < 7; i++ ) for ( int k = 0; k < 2; k++ ) { float y = -299.5f + i * 1.62f + k * .4f; if ( k == 1 && i == 6 ) continue; Box( CO, V( 1006.6f, y, G - .1f + k * .8f ), V( 1007.4f, y + 1.59f, G + .69f + k * .8f ) ); } } );
	Board( V( 1012, -318.2f + 1.6f, G + 1.7f ), -90, 1.7f, .7f, "white", "40 mm", .42f, Color.Black ); Board( V( 984.6f, -290f, G + 1.6f ), -60, 1.7f, .7f, "white", "20 mm", .42f, Color.Black ); Board( V( 966.6f, -289.5f, G + 1.6f ), -90, 1.7f, .7f, "white", "0-4 mm", .36f, Color.Black );
} );

// ================= Maintenance workshop =================
Group( "Maintenance workshop", () =>
{
	const float x0 = 896, x1 = 910, y0 = -351, y1 = -331, xr = 903, F = 22.42f, EH = 6.4f, RH = 1.7f; var X = V( 1, 0, 0 ); var Y = V( 0, 1, 0 ); var Z = Vector3.Up;
	float Gable( float d ) => F + EH + RH * (1 - MathF.Abs( d - 7 ) / 7);
	To( "conc", () => { Box( SL, V( x0 - .15f, y0 - .15f, F - 1.1f ), V( x1 + .15f, y1 + .15f, F ) );
		Quad( CO, V( x1 + .15f, y0 + 3, F - .002f ), V( x1 + 5.5f, y0 + 2.5f, G - .03f ), V( x1 + 5.5f, y1 + .5f, G - .03f ), V( x1 + .15f, y1, F - .002f ) ); } );
	// Portal frames
	To( "steelR", () => { } );
	To( "steel", () =>
	{
		for ( int i = 0; i < 5; i++ )
		{
			float y = y0 + .2f + i * 4.9f; foreach ( float x in new[] { x0 + .35f, x1 - .35f } ) { IBeam( ST, V( x, y, F ), V( x, y, F + EH - .1f ), X, .34f, .2f, .014f, .02f ); Box( ST, V( x - .24f, y - .18f, F ), V( x + .24f, y + .18f, F + .025f ) ); }
			foreach ( int s in new[] { -1, 1 } ) { var e = V( xr + s * 6.65f, y, F + EH - .22f ); var c = V( xr, y, F + EH + RH - .3f ); IBeam( ST, e, c, Z, .3f, .17f ); Prism( ST, new Vector2[] { new( 0, 0 ), new( 1.3f, 0 ), new( 0, -.8f ) }.Select( q => new Vector2( q.x, q.y ) ).Reverse().ToArray(), e + V( 0, s * .01f, -.05f ), e + V( 0, s * -.01f, -.05f ), Z ); }
		}
		foreach ( int s in new[] { -1, 1 } ) for ( int k = 0; k <= 5; k++ ) { float d = 6.95f * k / 5; var a = V( xr + s * d, y0 + .1f, F + EH + RH * (1 - d / 7) - .06f ); Beam( ST, a, a.WithY( y1 - .1f ), .06f, .16f ); }
		foreach ( float z in new[] { 2.9f, 4.9f, 6.2f } ) { Beam( ST, V( x0 + .12f, y0, F + z ), V( x0 + .12f, y1, F + z ), .06f, .14f ); if ( z > 5.4f ) Beam( ST, V( x1 - .12f, y0, F + z ), V( x1 - .12f, y1, F + z ), .06f, .14f ); foreach ( float y in new[] { y0 + .08f, y1 - .08f } ) Beam( ST, V( x0, y, F + z ), V( x1, y, F + z ), .06f, .14f ); }
		foreach ( float x in new[] { 899.8f, 906.2f } ) foreach ( float y in new[] { y0 + .22f, y1 - .22f } ) IBeam( ST, V( x, y, F ), V( x, y, F + 7.1f ), Y, .2f, .14f );
		foreach ( int s in new[] { 0, 3 } ) foreach ( float x in new[] { x0 + .35f } ) { float a = y0 + .2f + s * 4.9f; Cyl( ST, V( x, a, F + .3f ), V( x, a + 4.9f, F + 6 ), .02f, 6 ); Cyl( ST, V( x + .04f, a + 4.9f, F + .3f ), V( x + .04f, a, F + 6 ), .02f, 6 ); }
	} );
	// Blockwork plinth with sheeting over
	const float PH = 1.25f; (float, float, float, float)[] No = Array.Empty<(float, float, float, float)>();
	var dB = (5.45f, 9.75f, 0f, 5.3f); var dC = (10.25f, 14.55f, 0f, 5.3f); var dP = (16.4f, 17.65f, 0f, 2.75f);
	(float, float, float, float) Low( (float a, float b, float c, float d) q ) => (q.a, q.b, 0, MathF.Min( q.d, PH )); (float, float, float, float) Up( (float a, float b, float c, float d) q ) => (q.a, q.b, F + q.c, F + q.d);
	Wall( CO, CO, CO, V( x0 - .02f, y0, F ), Y, X * -1, 20, PH, .2f, No, "conc", "white" ); Wall( CO, CO, CO, V( x1 + .02f, y0, F ), Y, X, 20, PH, .2f, new[] { Low( dB ), Low( dC ), Low( dP ) }, "conc", "white" );
	Wall( CO, CO, CO, V( x0, y0 - .02f, F ), X, Y * -1, 14, PH, .2f, No, "conc", "white" ); Wall( CO, CO, CO, V( x0, y1 + .02f, F ), X, Y, 14, PH, .2f, No, "conc", "white" );
	var wW = new[] { (2.6f, 4.9f, F + 3.2f, F + 4.6f), (7.5f, 12.4f, F + 3.2f, F + 4.6f), (15.1f, 17.4f, F + 3.2f, F + 4.6f) }; var wG = new[] { (1.2f, 3.4f, F + 3.2f, F + 4.6f), (4.6f, 9.4f, F + 3.2f, F + 4.6f), (10.6f, 12.8f, F + 3.2f, F + 4.6f) }; var wA = new[] { (1.2f, 4.2f, F + 3.2f, F + 4.6f) };
	To( "clad", () =>
	{
		Corr( RU, V( x0, y0, 0 ), Y, Z, X * -1, 20, d => F + PH, d => F + EH, wW ); Corr( RU, V( x1, y0, 0 ), Y, Z, X, 20, d => F + PH, d => F + EH, new[] { Up( dB ), Up( dC ), Up( dP ) }.Concat( wA ).ToArray() );
		Corr( RU, V( x0, y0, 0 ), X, Z, Y * -1, 14, d => F + PH, Gable, wG ); Corr( RU, V( x0, y1, 0 ), X, Z, Y, 14, d => F + PH, Gable, wG );
	} );
	foreach ( var q in wW ) Window( "white", V( x0 - .01f, y0 + q.Item1, q.Item3 ), Y, Z, q.Item2 - q.Item1, 1.4f, (int)MathF.Round( (q.Item2 - q.Item1) / .8f ), 2 );
	foreach ( var q in wG ) foreach ( float y in new[] { y0 - .01f, y1 + .01f } ) Window( "white", V( x0 + q.Item1, y, q.Item3 ), X, Z, q.Item2 - q.Item1, 1.4f, (int)MathF.Round( (q.Item2 - q.Item1) / .8f ), 2 );
	Window( "white", V( x1 + .01f, y0 + 1.2f, F + 3.2f ), Y, Z, 3, 1.4f, 4, 2 );
	// Roof with translucent rooflights, ridge, gutters, vents
	foreach ( int s in new[] { -1, 1 } )
	{
		var up = V( -s * 7, 0, RH ).Normal; var o = V( xr + s * 7.35f, y0 - .4f, F + EH - .02f + .06f - .35f * RH / 7 ); float sl = V( 7.35f, 0, 7.35f * RH / 7 ).Length; var n = V( s * RH, 0, 7 ).Normal; var lights = new[] { (3.2f, 4.45f, 2f, 5.4f), (9.7f, 10.95f, 2f, 5.4f), (16.2f, 17.45f, 2f, 5.4f) };
		To( "roof", () => { Corr( RU, o, Y, up, n, 20.8f, d => 0, d => sl, lights ); Block( ST, V( xr, y0 - .4f, F + EH + RH + .1f ), V( s * 7, 0, -RH ).Normal, Y, s > 0 ? V( RH, 0, 7 ).Normal : V( -RH, 0, 7 ).Normal, V( 0, 0, 0 ), V( .4f, 20.8f, .025f ) ); } );
		To( "glass", () => { foreach ( var q in lights ) { var p = o + n * .02f; Two( GL, p + Y * q.Item1 + up * q.Item3, p + Y * q.Item2 + up * q.Item3, p + Y * q.Item2 + up * q.Item4, p + Y * q.Item1 + up * q.Item4 ); } } );
		To( "steel", () => { float gx = xr + s * 7.42f, z = F + EH - .1f; Box( ST, V( gx - .08f, y0 - .4f, z - .13f ), V( gx + .08f, y1 + .4f, z - .11f ) ); foreach ( int k in new[] { -1, 1 } ) Box( ST, V( gx + k * .08f - .01f, y0 - .4f, z - .13f ), V( gx + k * .08f + .01f, y1 + .4f, z + .03f ) ); foreach ( float y in new[] { y0 + .15f, y1 - .15f } ) { Cyl( ST, V( gx - s * .1f, y, G - .1f ), V( gx - s * .1f, y, z - .1f ), .05f, 10 ); } } );
		To( "steel", () => { foreach ( float y in new[] { y0 - .4f, y1 + .4f } ) Beam( ST, V( xr + s * 7.35f, y, F + EH - .03f ), V( xr, y, F + EH + RH + .04f ), .04f, .24f ); } );
	}
	foreach ( float y in new[] { -346f, -336f } ) Put( V1, V( xr, y, F + EH + RH + .1f ), 0, group );
	// Vehicle doors: one rolled up, one part lowered
	void Shutter( (float a, float b, float c, float d) q, float drop )
	{
		float a = y0 + q.a, b = y0 + q.b, top = F + q.d; var o = V( x1 - .28f, a, F + drop );
		To( "shut", () => { Corr( ST, V( x1 - .26f, a, F + drop ), Z, Y, X, top + .15f - F - drop, d => 0, d => q.b - q.a, null, .11f, .018f ); Beam( ST, V( x1 - .25f, a, F + drop ), V( x1 - .25f, b, F + drop ), .06f, .1f ); Box( ST, V( x1 - .7f, a - .12f, top + .02f ), V( x1 - .18f, b + .12f, top + .52f ) ); foreach ( float y in new[] { a, b } ) Box( ST, V( x1 - .32f, y - .07f, F ), V( x1 - .18f, y + .07f, top + .05f ) ); } );
		To( "rail", () => { foreach ( float y in new[] { a - .09f, b + .09f } ) Box( ST, V( x1 - .22f, y - .09f, F ), V( x1 + .06f, y + .09f, top + .1f ) ); Box( ST, V( x1 - .22f, a - .18f, top ), V( x1 + .06f, b + .18f, top + .18f ) ); } );
		To( "rail", () => { foreach ( float y in new[] { a - .2f, b + .2f } ) Cyl( ST, V( x1 + .55f, y, G - .3f ), V( x1 + .55f, y, F + 1.1f ), .085f, 12 ); } );
	}
	Shutter( dB, 4.75f ); Shutter( dC, 3.1f );
	To( "white", () => { float a = y0 + dP.Item1, b = y0 + dP.Item2; foreach ( float y in new[] { a, b } ) Box( ST, V( x1 - .2f, y - .05f, F ), V( x1 + .06f, y + .05f, F + 2.8f ) ); Box( ST, V( x1 - .2f, a - .05f, F + 2.75f ), V( x1 + .06f, b + .05f, F + 2.85f ) ); } );
	Leaf( "metaldoor02a", V( x1 - .02f, y0 + dP.Item2 - .06f, F ), 100, -100, .95f, 1 );
	Board( V( x1 + .13f, -341, F + 6.02f ), 0, 7.2f, .62f, "blue", "WORKSHOP", .42f, Color.White, false );
	To( "steel", () => Block( ST, V( x1, y0 + 17.02f, F + 3 ), X, Y, Z, V( 0, -1, 0 ), V( 1.1f, 1, .05f ) ) );
	Put( "dangersign02", V( x1 + .05f, y0 + 15.5f, F + 1.75f ), 0, group, 1, null, false ); Put( "dangersign01", V( x1 + .05f, y0 + 15.5f, F + 2.05f ), 0, group, 1, null, false ); Put( "signagenosmoking01", V( x1 + .05f, y0 + 18.4f, F + 1.9f ), 0, group, 1, null, false );
	// Travelling crane
	To( "rail", () =>
	{
		foreach ( float x in new[] { x0 + .95f, x1 - .95f } ) { IBeam( ST, V( x, y0 + .3f, F + 5.62f ), V( x, y1 - .3f, F + 5.62f ), Z, .3f, .16f ); float w = x < xr ? x0 + .35f : x1 - .35f; for ( int i = 0; i < 5; i++ ) { float y = y0 + .2f + i * 4.9f; Beam( ST, V( w, y, F + 5.38f ), V( x + (x < xr ? .12f : -.12f), y, F + 5.38f ), .14f, .16f ); } }
		foreach ( float y in new[] { -347.3f, -346.6f } ) IBeam( ST, V( x0 + .8f, y, F + 5.98f ), V( x1 - .8f, y, F + 5.98f ), Z, .36f, .16f ); foreach ( float x in new[] { x0 + .95f, x1 - .95f } ) Box( ST, V( x - .12f, -347.7f, F + 5.78f ), V( x + .12f, -346.2f, F + 5.96f ) );
		Box( ST, V( 901.6f, -347.45f, F + 5.45f ), V( 902.5f, -346.45f, F + 5.78f ) ); Box( ST, V( 901.95f, -347.05f, F + 3.05f ), V( 902.15f, -346.85f, F + 3.4f ) );
	} );
	To( "darkR", () => { foreach ( float d in new[] { -.05f, .05f } ) Cyl( ST, V( 902.05f + d, -346.95f, F + 3.3f ), V( 902.05f + d, -346.95f, F + 5.5f ), .012f, 5 ); Cyl( ST, V( 902.05f, -346.95f, F + 2.85f ), V( 902.05f, -346.95f, F + 3.1f ), .03f, 8 ); for ( int i = 0; i < 8; i++ ) { float t = i * .55f - .6f, u = t + .55f; Cyl( ST, V( 902.05f + MathF.Sin( t ) * .1f, -346.95f, F + 2.76f + MathF.Cos( t ) * .1f ), V( 902.05f + MathF.Sin( u ) * .1f, -346.95f, F + 2.76f + MathF.Cos( u ) * .1f ), .024f, 6 ); } } );
	To( "steel", () => { Beam( ST, V( 902.6f, -346.9f, F + 1.3f ), V( 902.6f, -346.9f, F + 5.5f ), .02f, .02f ); Box( ST, V( 902.54f, -346.95f, F + 1.0f ), V( 902.66f, -346.85f, F + 1.3f ) ); } );
	// Bay markings
	To( "mark", () => { foreach ( float y in new[] { -345.9f, -340.9f, -335.9f } ) Quad( PT, V( 899.4f, y - .05f, F + .012f ), V( 909.2f, y - .05f, F + .012f ), V( 909.2f, y + .05f, F + .012f ), V( 899.4f, y + .05f, F + .012f ) ); Quad( PT, V( 899.3f, -350, F + .012f ), V( 899.4f, -350, F + .012f ), V( 899.4f, -332, F + .012f ), V( 899.3f, -332, F + .012f ) ); } );
	// Fitters' bench along the west wall
	{ int k = 0; foreach ( float y in new[] { -344.7f, -342.86f, -340.6f, -338.76f } ) KitPut( "workbench_steel", V( x0 + .55f, y, F ), 90, group, new[] { null, "grey", null, "red" }[k++] ); }
	foreach ( var (y, v) in new[] { (-344.1f, "white"), (-339.6f, "green") } ) KitPut( "board_tools_shadow", V( x0 + .3f, y, F + 1.35f ), 90, group, v );
	void P( string id, float x, float y, float z, float yaw, float sc = 1, bool solid = true ) => Put( id, V( x, y, F + z ), yaw, group, sc, null, solid );
	P( PARTS, 896.57f, -343.2f, .90f + .34f, 0 ); P( PARTS, 896.57f, -342.55f, .90f + .34f, 4 ); P( "paint_can", 896.67f, -340.7f, .90f, 30 ); P( "paint_can", 896.52f, -340.4f, .90f, 80 ); P( JERRY, 896.62f, -339.6f, .90f, 100 ); P( "oilcanbody", 896.67f, -341.1f, .90f, 0 ); P( "cardboardbox02", 896.67f, -338.6f, .28f, 15 ); P( "storage_box_01", 896.67f, -344.9f, .28f, 90 ); P( "storage_box_01", 896.67f, -343.9f, .28f, 84 );
	P( "toolchest", 897.15f, -336.9f, 0, 0 ); P( "toolchest", 900.4f, -349.3f, 0, 90 ); P( LOCK, 897f, -335.4f, 0, 0 ); P( LOCK, 897f, -333.7f, 0, 0 );
	P( "modern_shelving_a6", 896.75f, -348.6f, 0, 0, 1.15f ); P( "modern_shelving_a6", 896.75f, -350.75f, 0, 0, 1.1f );
	foreach ( var (x, y) in new[] { (904.4f, -350.2f), (905.3f, -350.1f), (904.9f, -349.4f) } ) P( DRUM, x, y, 0, Rn( 0, 360 ) ); P( DRUM, 906.4f, -350.1f, 0, 50 );
	foreach ( float y in new[] { -332.0f, -332.5f } ) P( GAS, 899.3f + (y + 332) * .1f, y, 0, 20 ); To( "steel", () => Beam( ST, V( 898.9f, -331.6f, F + 1 ), V( 899.8f, -331.6f, F + 1 ), .04f, .04f ) );
	for ( int k = 0; k < 5; k++ ) Put( TYRE, V( 902.3f + Rn( -.03f, .03f ), -332.1f, F + .1f + k * .2f ), 0, group, 1, Rotation.From( 0, Rn( 0, 90 ), 90 ) ); for ( int k = 0; k < 3; k++ ) Put( TYRE, V( 903.1f, -332.1f, F + .1f + k * .2f ), 0, group, 1, Rotation.From( 0, Rn( 0, 90 ), 90 ) );
	Put( BIGW, V( 904.5f, -331.75f, F + .75f ), 0, group, 1, Rotation.From( 0, 0, 9 ) ); Put( BIGW, V( 906.2f, -331.75f, F + .75f ), 0, group, 1, Rotation.From( 20, 0, 9 ) );
	P( "step_ladder_02", 907.6f, -349.7f, 0, 60 ); P( PAL, 902.6f, -349.7f, 0, 4 ); P( CRATE, 902.6f, -349.7f, .15f, 6 ); P( FEX, 909.45f, -335.2f, .9f, 180, 1, false ); P( FEX, 909.45f, -345.7f, .9f, 180, 1, false ); P( "sheet_stack", 903.4f, -347.2f, .16f, 90 ); To( "plain", () => { foreach ( float x in new[] { 902.6f, 904.2f } ) Box( WD, V( x - .06f, -347.6f, F ), V( x + .06f, -346.8f, F + .16f ) ); } );
	P( "electricalindustrialpanel1", x0 + .22f, -337.2f, 1.6f, 0, 1, false ); KitPut( "wheelbarrow_garden", V( 901.2f, -333.0f, F ), 110, group, "steel" ); KitPut( "engine_block", V( 907.9f, -332.3f, F ), 100, group ); KitPut( "cable_drum_steel", V( 908.6f, -348.2f, F ), 60, group ); KitPut( "jerry_can", V( 898.6f, -350.7f, F ), 10, group, "red" );
	// Gearbox out on stands in the middle bay
	KitPut( "gearbox_stand", V( 903.4f, -338.4f, F ), 0, group );
	// Lights
	foreach ( float y in new[] { -346.0f, -336.2f } ) foreach ( float x in new[] { 900f, 906f } ) { Put( ILIGHT, V( x, y, F + 6.55f ), 0, group, 1, null, false ); Lamp( V( x, y, F + 5.2f ), 10, new Color( 1, .95f, .86f ) * 1.5f, group ); }
	// Outside: scrap skip, tyres, stock racks on the south and north ends
	Put( "skip", V( 902.5f, -354.2f, Ground( 902.5f, -354.2f ) ), 3, group ); Put( "scrap_block", V( 906.4f, -353.6f, Ground( 906.4f, -353.6f ) - .15f ), 40, group );
	for ( int k = 0; k < 4; k++ ) Put( TYRE, V( 908.9f, -352.6f, Ground( 908.9f, -352.6f ) + .1f + k * .2f ), 0, group, 1, Rotation.From( 0, k * 30, 90 ) );
	foreach ( var (id, x) in new[] { ("pipe_stack", 899.5f), ("square_metal_stack2", 901.4f), ("pipe_stack", 903f) } ) Put( id, V( x, -328.4f, Ground( x, -328.4f ) + .02f ), 0, group ); Put( "aircon", V( x1 + .3f, y0 + 1.2f, F + 5.2f ), -90, group, 1, null, false );
} );

// ================= Site office =================
Group( "Site office", () =>
{
	const float x0 = 1044, x1 = 1053.8f, y0 = -300f, y1 = -295.7f, F = 22.95f, H = 2.6f; var X = V( 1, 0, 0 ); var Y = V( 0, 1, 0 ); var Z = Vector3.Up; float L = x1 - x0, W = y1 - y0;
	To( "steel", () => { foreach ( float y in new[] { y0 + .06f, y1 - .06f } ) Beam( ST, V( x0, y, F - .13f ), V( x1, y, F - .13f ), .12f, .22f ); foreach ( float x in new[] { x0 + .06f, x1 - .06f } ) Beam( ST, V( x, y0, F - .13f ), V( x, y1, F - .13f ), .12f, .22f ); } );
	To( "conc", () => { foreach ( float x in new[] { x0 + .4f, 1047.3f, 1050.5f, x1 - .4f } ) foreach ( float y in new[] { y0 + .3f, y1 - .3f } ) Box( CO, V( x - .25f, y - .25f, G - .4f ), V( x + .25f, y + .25f, F - .24f ) ); } );
	var door = (4.0f, 5.17f, 0f, 2.12f); var w1 = (1.1f, 2.9f, .95f, 2.05f); var w2 = (6.4f, 8.6f, .95f, 2.05f);
	Wall( CL, ST, ST, V( x0, y0, F ), X, Y * -1, L, H, .1f, new[] { door, w1, w2 }, "cream", "white" ); Wall( CL, ST, ST, V( x0, y1, F ), X, Y, L, H, .1f, new[] { (1.1f, 2.9f, .95f, 2.05f), (7.2f, 8.4f, 1.2f, 2.05f) }, "cream", "white" );
	Wall( CL, ST, ST, V( x0, y0, F ), Y, X * -1, W, H, .1f, null, "cream", "white" ); Wall( CL, ST, ST, V( x1, y0, F ), Y, X, W, H, .1f, new[] { (1.3f, 3.1f, .95f, 2.05f) }, "cream", "white" );
	Window( "white", V( x0 + 1.1f, y0 + .05f, F + .95f ), X, Z, 1.8f, 1.1f, 2, 1 ); Window( "white", V( x0 + 6.4f, y0 + .05f, F + .95f ), X, Z, 2.2f, 1.1f, 2, 1 ); Window( "white", V( x0 + 1.1f, y1 - .05f, F + .95f ), X, Z, 1.8f, 1.1f, 2, 1 ); Window( "white", V( x0 + 7.2f, y1 - .05f, F + 1.2f ), X, Z, 1.2f, .85f, 1, 1 ); Window( "white", V( x1 - .05f, y0 + 1.3f, F + .95f ), Y, Z, 1.8f, 1.1f, 2, 1 );
	To( "blue", () => { foreach ( float x in new[] { x0, x1 } ) foreach ( float y in new[] { y0, y1 } ) Box( ST, V( x - .06f, y - .06f, F - .25f ), V( x + .06f, y + .06f, F + H + .02f ) ); Box( ST, V( x0 - .22f, y0 - .3f, F + H ), V( x1 + .22f, y0 - .2f, F + H + .22f ) ); Box( ST, V( x0 - .22f, y1 + .2f, F + H ), V( x1 + .22f, y1 + .3f, F + H + .22f ) ); foreach ( float x in new[] { x0 - .22f, x1 + .12f } ) Box( ST, V( x, y0 - .3f, F + H ), V( x + .1f, y1 + .3f, F + H + .22f ) ); } );
	To( "roof", () => Box( RU, V( x0 - .2f, y0 - .28f, F + H + .02f ), V( x1 + .2f, y1 + .28f, F + H + .14f ) ) );
	To( "plain", () => { Quad( FT, V( x0, y0, F ), V( x1, y0, F ), V( x1, y1, F ), V( x0, y1, F ) ); Quad( CT, V( x0, y1, F + H - .03f ), V( x1, y1, F + H - .03f ), V( x1, y0, F + H - .03f ), V( x0, y0, F + H - .03f ) ); } );
	Wall( ST, ST, ST, V( x0 + 5.95f, y0 + .1f, F ), Y, X * -1, W - .2f, H - .04f, .08f, new[] { (2.6f, 3.6f, 0f, 2.1f) }, "white", "white", false );
	To( "white", () => { foreach ( float y in new[] { y0 + .12f, y1 - .12f } ) Box( ST, V( x0 + .1f, y - .015f, F ), V( x0 + 3.95f, y + .015f, F + .1f ) ); foreach ( float z in new[] { 0f } ) { Box( ST, V( x0 + 3.95f, y0 - .02f, F ), V( x0 + 4.0f, y0 + .12f, F + 2.17f ) ); Box( ST, V( x0 + 5.17f, y0 - .02f, F ), V( x0 + 5.22f, y0 + .12f, F + 2.17f ) ); Box( ST, V( x0 + 3.95f, y0 - .02f, F + 2.12f ), V( x0 + 5.22f, y0 + .12f, F + 2.17f ) ); } } );
	Leaf( "metaldoor02a", V( x0 + 4.03f, y0 - .02f, F ), -10, 100, .93f, .77f );
	// Steps, landing, canopy
	Deck( x0 + 3.5f, x0 + 5.6f, y0 - 1.35f, y0, F ); To( "steel", () => { foreach ( float x in new[] { x0 + 3.55f, x0 + 5.55f } ) foreach ( float y in new[] { y0 - 1.3f, y0 - .1f } ) Beam( ST, V( x, y, G - .1f ), V( x, y, F - .07f ), .07f, .07f ); Block( ST, V( x0 + 4.6f, y0, F + 2.36f ), X, Y, Z, V( -.95f, -1.15f, 0 ), V( .95f, 0, .05f ) ); } );
	Stairs( V( x0 + 4.55f, y0 - 2.35f, Ground( x0 + 4.55f, y0 - 2.35f ) ), V( x0 + 4.55f, y0 - 1.35f, F ), 1.3f ); Rail( V( x0 + 3.5f, y0 - 1.32f, F ), V( x0 + 3.5f, y0 - .1f, F ) ); Rail( V( x0 + 5.6f, y0 - 1.32f, F ), V( x0 + 5.6f, y0 - .1f, F ) );
	void P( string id, float x, float y, float z, float yaw, float sc = 1, bool solid = true ) => Put( id, V( x0 + x, y0 + y, F + z ), yaw, group, sc, null, solid );
	// Office: two desks, files, plans
	P( "office_desk", 1.55f, 3.62f, 0, 90 ); P( MON, 1.2f, 3.75f, .81f, -90, 1, false ); P( KEYB, 1.2f, 3.3f, .81f, -90, 1, false ); P( PC, 2.2f, 3.7f, 0, -90 ); P( CHAIR, 1.3f, 2.55f, 0, 80 );
	P( "office_desk", 1.55f, .68f, 0, 90 ); P( MON, 1.9f, .5f, .81f, 90, 1, false ); P( KEYB, 1.9f, .95f, .81f, 90, 1, false ); P( CHAIR, 1.9f, 1.7f, 0, -95 ); P( "cabinetb", .4f, 1.7f, 0, 0 ); P( "cabinetb", .4f, 2.2f, 0, 0 ); P( "cabinet_a3", 3.6f, 3.92f, 0, -90 ); P( "book_01", 3.4f, 3.95f, .82f, 20, 1, false );
	KitPut( "survey_tripod", V( x0 + 3.4f, y0 + .75f, F ), 40, group ); KitPut( "survey_stakes", V( x0 + 2.9f, y0 + .35f, F ), 180, group ); P( "water_drum_01", 5.55f, 3.9f, 0, 0, .8f ); P( FEX, 5.75f, .9f, .9f, 180, 1, false );
	To( "white", () => { Box( ST, V( x0 + .1f, y0 + 1.25f, F + 1.05f ), V( x0 + .125f, y0 + 3.05f, F + 2.15f ) ); } ); Text( "KESSLER PIT  -  BENCH PLAN\nLIFT 4   RL 22.2 m\nBLAST  THU 14:00\nHAUL ROAD 20 km/h", V( x0 + .15f, y0 + 2.15f, F + 1.62f ), 0, .13f, new Color( .08f, .12f, .35f ) );
	// Mess room
	P( S + "home/cafeteria_table/cafeteria_table.vmdl", 8.1f, 1.45f, 0, 90, .8f ); P( PCH, 7.4f, 2.6f, 0, -90 ); P( PCH, 8.6f, 2.55f, 0, -80 ); P( PCH, 8.0f, .8f, 0, 95 ); P( "fridge", 9.35f, 3.8f, 0, -90, .9f ); P( LOCK, 6.35f, .25f, 0, 0, .85f );
	To( "plain", () => Box( WD, V( x0 + 6.6f, y1 - .68f, F + .84f ), V( x0 + 8.8f, y1 - .1f, F + .88f ) ) ); To( "white", () => Box( ST, V( x0 + 6.62f, y1 - .64f, F ), V( x0 + 8.78f, y1 - .1f, F + .84f ) ) ); To( "steel", () => { for ( int i = 1; i < 4; i++ ) Box( ST, V( x0 + 6.62f + i * .54f - .006f, y1 - .648f, F + .1f ), V( x0 + 6.62f + i * .54f + .006f, y1 - .64f, F + .8f ) ); } ); P( "microwave", 7f, W - .36f, .88f, -90 );
	P( "cardboardbox03", 8.35f, W - .4f, .88f, 12 );
	foreach ( float x in new[] { 2.9f, 7.9f } ) { KitPut( "light_tube", V( x0 + x, y0 + W / 2, F + H - .03f ), 90, group, "grey", 1, null, false ); Lamp( V( x0 + x, y0 + W / 2, F + H - .45f ), 5.5f, new Color( 1, .96f, .88f ) * 1.2f, group ); }
	Put( "aircon", V( x1 + .18f, y0 + .75f, F + 1.5f ), -90, group, 1, null, false );
	Board( V( x0 + 7.5f, y0 - .04f, F + 2.32f ), -90, 2.6f, .36f, "blue", "SITE OFFICE", .24f, Color.White, false );
	Put( "signageassemblypoint02", V( x0 + 3.2f, y0 - .03f, F + 1.6f ), -90, group, 1, null, false );
	// Parking and gas store
	Put( "vista_pickup", V( 1057.8f, -299.2f, Ground( 1057.8f, -299.2f ) - .039f ), 86, group, 1, null, false ); Barriers( V( 1043.4f, -293.4f, 0 ), V( 1056, -292.8f, 0 ), true );
} );

// ================= Services =================
Group( "Fuel point", () =>
{
	const float x0 = 912, x1 = 921, y0 = -371, y1 = -365.5f, F = 22.68f; var X = V( 1, 0, 0 );
	To( "conc", () => { Box( SL, V( x0, y0, F - 1 ), V( x1, y1, F ) ); foreach ( var (a, b) in new[] { (V( x0, y0, F ), V( x1, y0 + .2f, F + .85f )), (V( x0, y1 - .2f, F ), V( x1, y1, F + .85f )), (V( x0, y0 + .2f, F ), V( x0 + .2f, y1 - .2f, F + .85f )), (V( x1 - .2f, y0 + .2f, F ), V( x1, y1 - .2f, F + .85f )) } ) Box( CO, a, b );
		Box( SL, V( 921, -370.5f, F - .8f ), V( 923.8f, -366, G + .08f ) ); } );
	KitPut( "tank_fuel_bunded", V( 916.5f, -368.25f, F ), 0, group );
	Put( SLAD, V( 915.7f, -366.98f, F + 1.62f ), 90, group );
	KitPut( "fuel_pump", V( 921.95f, -368.25f, G + .08f ), 90, group, "butter" );
	To( "rail", () => { foreach ( var (x, y) in new[] { (923.4f, -370f), (923.4f, -366.5f) } ) Cyl( ST, V( x, y, G - .3f ), V( x, y, G + 1.1f ), .08f, 12 ); } );
	Board( V( 921.04f, -366.6f, F + .45f ), 0, 1.5f, .5f, "white", "DIESEL", .32f, new Color( .7f, .05f, .03f ), false ); Put( "signagenosmoking01", V( 921.05f, -370.2f, F + .45f ), 0, group, 1, null, false );
	Put( "ibc_water_tank", V( 917.2f, -363.9f, Ground( 917.2f, -363.9f ) ), 2, group ); foreach ( var (x, y) in new[] { (918.6f, -363.7f), (919.25f, -364f), (918.8f, -364.4f) } ) Put( DRUM, V( x, y, Ground( x, y ) - .01f ), Rn( 0, 300 ), group );
} );
Group( "Water and power", () =>
{
	// Dust-suppression tank
	var c = V( 948, -286.6f, 0 ); To( "conc", () => Cyl( CO, c.WithZ( G - .6f ), c.WithZ( G + .28f ), 2.65f, 32 ) );
	To( "tank", () => { Cyl( ST, c.WithZ( G + .28f ), c.WithZ( G + 4.6f ), 2.3f, 32, false ); Cone( ST, c.WithZ( G + 4.6f ), c.WithZ( G + 5.15f ), 2.36f, 0, 32 ); Cyl( ST, c.WithZ( G + 5f ), c.WithZ( G + 5.35f ), .3f, 14 ); } );
	To( "steelR", () => { foreach ( float z in new[] { .32f, 1.4f, 2.5f, 3.55f, 4.56f } ) for ( int i = 0; i < 32; i++ ) { float a = i * MathF.Tau / 32, b = a + MathF.Tau / 32; Beam( ST, c + V( MathF.Cos( a ) * 2.32f, MathF.Sin( a ) * 2.32f, G + z ), c + V( MathF.Cos( b ) * 2.32f, MathF.Sin( b ) * 2.32f, G + z ), .05f, .07f ); }
		Cyl( ST, V( 949.6f, -289.3f, G + .5f ), V( 949.6f, -288.2f, G + .5f ), .09f, 12 ); Cyl( ST, V( 949.6f, -289.3f, G + .59f ), V( 949.6f, -289.3f, G - .3f ), .09f, 12 ); Cyl( ST, V( 946.3f, -288.95f, G - .3f ), V( 946.3f, -288.95f, G + 5.4f ), .06f, 10 ); Cyl( ST, V( 946.3f, -289.01f, G + 5.36f ), V( 946.9f, -288.1f, G + 5.0f ), .06f, 10 ); } );
	Put( SLAD, V( 948, -289.02f, G + 1.7f ), -90, group ); Put( SLAD, V( 948, -289.02f, G + 3.55f ), -90, group ); Text( "NON-POTABLE\nWATER", V( 950.36f, -287f, G + 2.9f ), 0, .25f, new Color( .1f, .2f, .4f ) );
	// Fenced transformer
	const float x0 = 953.3f, y0 = -290.6f; float pw = 3.2512f, z = 22.42f; To( "conc", () => Box( SL, V( x0 - .3f, y0 - .3f, G - .6f ), V( x0 + 3 * pw + .3f, y0 + 2 * pw + .3f, z ) ) );
	for ( int i = 0; i < 3; i++ ) { if ( i != 1 ) Put( "metal_fence_panel", V( x0 + (i + .5f) * pw, y0, z ), 0, group ); Put( "metal_fence_panel", V( x0 + (i + .5f) * pw, y0 + 2 * pw, z ), 0, group ); } for ( int j = 0; j < 2; j++ ) foreach ( float x in new[] { x0, x0 + 3 * pw } ) Put( "metal_fence_panel", V( x, y0 + (j + .5f) * pw, z ), 90, group );
	Put( "metal_fence_panel", V( x0 + pw + .5f, y0 + 1.55f, z ), 72, group );
	To( "steel", () => { for ( int i = 0; i < 4; i++ ) foreach ( int j in new[] { 0, 2 } ) Box( ST, V( x0 + i * pw - .04f, y0 + j * pw - .04f, z ), V( x0 + i * pw + .04f, y0 + j * pw + .04f, z + 2.35f ) ); foreach ( float x in new[] { x0, x0 + 3 * pw } ) Box( ST, V( x - .04f, y0 + pw - .04f, z ), V( x + .04f, y0 + pw + .04f, z + 2.35f ) ); } );
	To( "steel", () => { var o = V( 956.4f, -286.8f, z ); Box( ST, o + V( -.85f, -.55f, .15f ), o + V( .85f, .55f, 1.75f ) ); Box( ST, o + V( -.95f, -.65f, 1.75f ), o + V( .95f, .65f, 1.83f ) ); foreach ( int s in new[] { -1, 1 } ) for ( int i = 0; i < 11; i++ ) Box( ST, o + V( -.75f + i * .145f, s > 0 ? .55f : -.95f, .35f ), o + V( -.72f + i * .145f, s > 0 ? .95f : -.55f, 1.55f ) ); Box( ST, o + V( -.8f, -.4f, 0 ), o + V( .8f, -.25f, .15f ) ); Box( ST, o + V( -.8f, .25f, 0 ), o + V( .8f, .4f, .15f ) ); } );
	To( "red", () => { foreach ( float d in new[] { -.5f, 0, .5f } ) for ( int k = 0; k < 4; k++ ) Cyl( ST, V( 956.4f + d, -286.8f, z + 1.83f + k * .1f ), V( 956.4f + d, -286.8f, z + 1.89f + k * .1f ), .1f - k * .012f, 10 ); } ); To( "steelR", () => { foreach ( float d in new[] { -.5f, 0, .5f } ) Cyl( ST, V( 956.4f + d, -286.8f, z + 1.83f ), V( 956.4f + d, -286.8f, z + 2.4f ), .03f, 8 ); Cyl( ST, V( 957.7f, -287.3f, z + 1.95f ), V( 957.7f, -286.2f, z + 1.95f ), .22f, 14 ); } );
	foreach ( float y in new[] { -288.7f, -287.6f, -286.5f } ) Put( "street_cabinet_medium", V( 961.6f, y, z ), 180, group, 1.15f );
	Put( "dangersign01", V( x0 + .6f, y0 - .07f, z + 1.4f ), -90, group, 1, null, false ); Put( "signagedanger03", V( x0 + 2 * pw + .7f, y0 - .07f, z + 1.4f ), -90, group, 1, null, false );
	// Cable tray on posts to the tower
	To( "steel", () => { var a = V( 962.4f, -289.3f, G + 4.3f ); var b = V( 971.2f, -302.2f, G + 4.3f ); Beam( ST, a, b, .4f, .06f ); for ( int i = 0; i <= 4; i++ ) { var p = Vector3.Lerp( a, b, i / 4f ); if ( i < 4 ) Beam( ST, p.WithZ( G - .3f ), p, .12f, .12f ); } Beam( ST, V( 962, -288.7f, z + 1.5f ), V( 962, -288.7f, G + 4.3f ), .2f, .08f ); Beam( ST, V( 962, -288.7f, G + 4.3f ), V( 962.5f, -289.4f, G + 4.3f ), .3f, .06f ); } );
	To( "darkR", () => { var a = V( 962.4f, -289.3f, G + 4.37f ); var b = V( 971.2f, -302.2f, G + 4.37f ); foreach ( float d in new[] { -.12f, -.04f, .05f, .13f } ) Cyl( RB, a + V( d, d * .6f, 0 ), b + V( d, d * .6f, 0 ), .032f, 6 ); } );
} );
Group( "Floodlights", () =>
{
	foreach ( var (x, y, yaw, lit) in new[] { (944.5f, -313.8f, -50f, true), (1001f, -297f, -100f, true), (1042f, -311.5f, 220f, true), (950f, -391.5f, 65f, true), (914f, -327.5f, -60f, false) } )
	{
		float g = Ground( x, y ), top = g + 13; var f = Rotation.FromYaw( yaw ).Forward; var s = Vector3.Cross( Vector3.Up, f ); To( "conc", () => Box( CO, V( x - .7f, y - .7f, g - .8f ), V( x + .7f, y + .7f, g + .35f ) ) );
		To( "steelR", () => { Cyl( ST, V( x, y, g + .35f ), V( x, y, g + .39f ), .32f, 16 ); Cone( ST, V( x, y, g + .39f ), V( x, y, top ), .17f, .08f, 14 ); } );
		To( "steel", () => { Beam( ST, V( x, y, top - .1f ) - s * 1.25f, V( x, y, top - .1f ) + s * 1.25f, .1f, .1f ); Box( ST, V( x - .12f, y - .12f, g + 1.1f ), V( x + .12f, y + .12f, g + 1.6f ) ); } );
		var d = (f - Vector3.Up * .75f).Normal; var u = Vector3.Cross( d, s ).Normal; if ( u.z < 0 ) u = u * -1; var sd = Vector3.Cross( u, d );
		foreach ( float k in new[] { -1f, -.34f, .34f, 1f } ) { var p = V( x, y, top + .12f ) + s * k + f * .1f; To( "dark", () => { Block( ST, p, d, sd, u, V( -.16f, -.24f, -.18f ), V( .06f, .24f, .18f ) ); Block( ST, p, d, sd, u, V( -.02f, -.27f, -.21f ), V( .1f, -.24f, .21f ) ); Block( ST, p, d, sd, u, V( -.02f, .24f, -.21f ), V( .1f, .27f, .21f ) ); Block( ST, p, d, sd, u, V( -.02f, -.27f, .18f ), V( .14f, .27f, .21f ) ); } ); To( "plain", () => { var q = p + d * .07f; QuadN( LI, q - sd * .22f - u * .16f, q + sd * .22f - u * .16f, q + sd * .22f + u * .16f, q - sd * .22f + u * .16f, d ); } ); }
		if ( lit ) { var go = new GameObject( true, "Floodlight" ); go.Parent = group; go.WorldPosition = (V( x, y, top + .1f ) + f * .4f) * U; go.WorldRotation = Rotation.LookAt( d ); var l = go.Components.Create<SpotLight>(); l.Radius = 42 * U; l.ConeInner = 35; l.ConeOuter = 62; l.LightColor = new Color( 1, .94f, .82f ) * 4; l.Shadows = false; }
	}
} );
Group( "Weighbridge", () =>
{
	const float x0 = 1044, x1 = 1060, y0 = -315.7f, y1 = -312.4f; float z = G + .38f;
	To( "conc", () => { foreach ( var (a, b) in new[] { (x0 - 3.2f, x0), (x1 + 3.2f, x1) } ) { var p = new[] { V( a, y0, G - .3f ), V( b, y0, G - .3f ), V( b, y0, z ), V( a, y0, G ) }; QuadN( CO, p[0], p[1], p[2], p[3], V( 0, -1, 0 ) ); var q = p.Select( w => w.WithY( y1 ) ).ToArray(); QuadN( CO, q[0], q[1], q[2], q[3], V( 0, 1, 0 ) ); QuadN( CO, p[3], p[2], q[2], q[3], Vector3.Up ); } } );
	To( "plate", () => { for ( int i = 0; i < 4; i++ ) Box( PL, V( x0 + i * 4 + .015f, y0, z - .05f ), V( x0 + i * 4 + 3.985f, y1, z ) ); } ); To( "steel", () => { foreach ( float y in new[] { y0 + .15f, y1 - .15f } ) Beam( ST, V( x0, y, z - .2f ), V( x1, y, z - .2f ), .2f, .3f ); } );
	To( "rail", () => { foreach ( float y in new[] { y0 + .1f, y1 - .1f } ) { Beam( ST, V( x0, y, z + .24f ), V( x1, y, z + .24f ), .1f, .16f ); for ( float x = x0 + .2f; x <= x1; x += 1.95f ) Box( ST, V( x - .05f, y - .05f, z ), V( x + .05f, y + .05f, z + .2f ) ); } } );
	To( "steel", () => { Box( ST, V( 1051.9f, -311.7f, G - .2f ), V( 1052.1f, -311.5f, G + 1.5f ) ); Box( ST, V( 1051.75f, -311.85f, G + 1.5f ), V( 1052.25f, -311.35f, G + 2.1f ) ); } ); To( "dark", () => Box( ST, V( 1051.8f, -311.87f, G + 1.62f ), V( 1052.2f, -311.85f, G + 1.98f ) ) ); Text( "24 860 kg", V( 1052, -311.9f, G + 1.8f ), -90, .085f, new Color( 1, .25f, .1f ) );
	Board( V( 1041.6f, -311.2f, G + 2.1f ), 0, 1.7f, .8f, "blue", "WEIGHBRIDGE\nSTOP - AWAIT TICKET", .16f, Color.White );
	Put( S20, V( 1073.1f, -340.1f, Ground( 1073.1f, -340.1f ) - .05f ), -60, group ); Put( SSTOP, V( 1064.3f, -311.4f, Ground( 1064.3f, -311.4f ) - .05f ), 0, group );
	Board( V( 1062.5f, -321.5f, G + 1.9f ), -80, 2.6f, 1.9f, "white", "KESSLER PIT\nALL VISITORS REPORT TO OFFICE\nHARD HATS AND HI-VIS\nHAUL TRUCKS HAVE PRIORITY\nMAX 20 km/h", .135f, new Color( .08f, .1f, .12f ) );
	foreach ( var (x, y) in new[] { (1040.4f, -316f), (1040.4f, -312.2f), (1063.7f, -316f), (1063.7f, -312.2f) } ) Put( CONE, V( x, y, Ground( x, y ) ), Rn( 0, 90 ), group );
} );

// ================= Settlement lagoon, spoil, boulders and edge berms =================
Group( "Settlement lagoon", () =>
{
	const float cx = 928, cy = -384.2f, a = 9.5f, b = 5.6f; const int N = 56; float water = G + .55f;
	Vector3 P( int i, float o, float z, bool drop ) { float t = i % N * MathF.Tau / N, w = 1 + .07f * Noise( MathF.Cos( t ) * 2 + 9, MathF.Sin( t ) * 2 ); float x = cx + MathF.Cos( t ) * (a * w + o), y = cy + MathF.Sin( t ) * (b * w + o), g = Ground( x, y ); return V( x, y, drop ? g - .3f : MathF.Max( z + .12f * Noise( x * .9f, y * .9f ), g - .1f ) ); }
	To( "stone", () => { var pr = new[] { (-1.5f, G - .4f, true), (-.7f, G + .55f, false), (.1f, G + 1.1f, false), (.7f, G + 1.15f, false), (1.6f, G + .5f, false), (2.5f, 0f, true) }; for ( int i = 0; i < N; i++ ) for ( int k = 0; k < 5; k++ ) Quad( DI, P( i, pr[k].Item1, pr[k].Item2, pr[k].Item3 ), P( i, pr[k + 1].Item1, pr[k + 1].Item2, pr[k + 1].Item3 ), P( i + 1, pr[k + 1].Item1, pr[k + 1].Item2, pr[k + 1].Item3 ), P( i + 1, pr[k].Item1, pr[k].Item2, pr[k].Item3 ) ); } );
	To( "water", () => { for ( int i = 0; i < N; i++ ) Face( WA, new[] { V( cx, cy, water ), P( i, -.2f, 0, false ).WithZ( water ), P( i + 1, -.2f, 0, false ).WithZ( water ) } ); } );
	// Sump pump and discharge line
	var p0 = V( 932.5f, -376.9f, Ground( 932.5f, -376.9f ) ); To( "blue", () => { Cyl( ST, p0 + V( -.5f, 0, .5f ), p0 + V( .3f, 0, .5f ), .22f, 14 ); Cyl( ST, p0 + V( .4f, 0, .5f ), p0 + V( .7f, 0, .5f ), .32f, 16 ); } ); To( "steel", () => { foreach ( float y in new[] { -.3f, .3f } ) Beam( ST, p0 + V( -.8f, y, .06f ), p0 + V( .9f, y, .06f ), .1f, .12f ); Box( ST, p0 + V( -.6f, -.3f, .12f ), p0 + V( .7f, .3f, .2f ) ); } );
	To( "darkR", () => { var l = new[] { p0 + V( .7f, 0, .5f ), p0 + V( 1.1f, -.4f, .7f ), V( 933.2f, -378.6f, G + 1.45f ), V( 932.6f, -380.2f, G + 1.0f ), V( 932.2f, -381.4f, water - .3f ) }; for ( int i = 0; i + 1 < l.Length; i++ ) Cyl( RB, l[i], l[i + 1], .09f, 10 ); } );
	To( "steelR", () => { var q = p0 + V( .55f, 0, .82f ); var l = new[] { q, q.WithZ( G + 1.2f ), V( 926.5f, -374.3f, G + 1.2f ) }; for ( int i = 0; i + 1 < l.Length; i++ ) Cyl( ST, l[i], l[i + 1], .06f, 10 ); Cyl( ST, l[2], V( 926.5f, -374.3f, G - .2f ), .06f, 10 ); } );
	Board( V( 939.6f, -377.4f, G + 1.5f ), 20, 1.3f, .75f, "white", "DANGER\nDEEP WATER\nAND SILT", .14f, new Color( .7f, .05f, .03f ) );
} );
var rampDoc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) );
var ramp = new List<Vector3>(); foreach ( var e in rampDoc.RootElement.EnumerateArray() ) { System.Text.Json.JsonElement Get( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value; if ( Get( "id" ).GetString() is "ramp" or "haul" ) foreach ( var q in Get( "pts" ).EnumerateArray() ) { var a = q.EnumerateArray().Select( v => v.GetSingle() ).ToArray(); ramp.Add( V( a[0], a[1], a[2] ) ); } }
float RampDist( float x, float y ) { float d = 1e9f; foreach ( var p in ramp ) d = MathF.Min( d, (p.x - x) * (p.x - x) + (p.y - y) * (p.y - y) ); return MathF.Sqrt( d ); }
var keep = new[] { (886f, 947f, -314f, -297f), (893f, 918f, -357f, -326f), (909f, 926f, -374f, -361f), (916f, 942f, -393f, -374f), (942f, 1042f, -386f, -318f), (944f, 965f, -292f, -282f), (965f, 1033f, -318f, -271f), (1039f, 1066f, -318f, -290f), (1040f, 1090f, -345f, -300f), (920f, 936f, -302f, -296f), (946f, 954f, -396f, -386f) };
bool Clear( float x, float y, float m ) => !keep.Any( k => x > k.Item1 - m && x < k.Item2 + m && y > k.Item3 - m && y < k.Item4 + m ) && RampDist( x, y ) > 7 + m;
Group( "Spoil and boulders", () =>
{
	int big = 0;
	for ( int i = 0; i < 150; i++ )
	{
		float t = i * MathF.Tau / 150, r = 30; var d = V( MathF.Cos( t ), MathF.Sin( t ), 0 ); while ( r < 120 && Ground( 980 + d.x * r, -337 + d.y * r ) < 23.6f ) r += .6f; if ( r > 118 ) continue;
		if ( Hash( i, 7 ) > .42f ) for ( int k = 0; k < 3; k++ ) { float q = r + Rn( -4.5f, 1.2f ), x = 980 + d.x * q + Rn( -2, 2 ), y = -337 + d.y * q + Rn( -2, 2 ), s = k == 0 ? Rn( .55f, 1.45f ) : Rn( .22f, .55f ); if ( !Clear( x, y, s + .4f ) ) continue; To( "rock", () => Rock( RO, V( x, y, Ground( x, y ) + s * .28f ), s, k == 0 ? 2 : 1 ) ); big++; }
		if ( i % 6 == 2 ) { float q = r - .5f, x = 980 + d.x * q, y = -337 + d.y * q; if ( Clear( x, y, 4 ) ) Heap( DI, x, y, Ground( x, y ) - .5f, Rn( 1.6f, 2.8f ), Rn( 3.2f, 4.4f ), 100 + i, Rn( 1.2f, 1.9f ), t + MathF.PI / 2, false ); }
		if ( i % 3 == 0 ) { float q = r - Rn( 2, 6 ), x = 980 + d.x * q, y = -337 + d.y * q; if ( Clear( x, y, 1 ) ) Put( i % 2 == 0 ? "rock_scatter_pile_05" : "rockscatterpile06", V( x, y, Ground( x, y ) + .02f ), Rn( 0, 360 ), group, Rn( 1, 1.6f ), null, false ); }
	}
	log.Add( $"boulders {big}" );
	foreach ( var (x, y) in new[] { (1008f, -297.5f), (985.5f, -290.5f), (1026f, -300f), (966.5f, -280f) } ) Put( "rock_scatter_pile_01", V( x, y, Ground( x, y ) + .02f ), Rn( 0, 360 ), group, 1.4f, null, false );
	Barriers( V( 943.5f, -390, 0 ), V( 946.5f, -390.5f, 0 ), true );
} );
// Windrow berms along the exposed edges of the lower two benches
Group( "Bench berms", () =>
{
	foreach ( var (level, seed) in new[] { (32.2f, 3), (43.2f, 5) } )
	{
		const int N = 420; var R = new float[N]; for ( int i = 0; i < N; i++ ) { float t = i * MathF.Tau / N, r = 45; while ( r < 190 && Ground( 980 + MathF.Cos( t ) * r, -337 + MathF.Sin( t ) * r ) < level ) r += .5f; R[i] = r; }
		var sm = Enumerable.Range( 0, N ).Select( i => Enumerable.Range( -3, 7 ).Select( k => R[(i + k + N) % N] ).OrderBy( v => v ).ElementAt( 3 ) ).ToArray(); var rr = Enumerable.Range( 0, N ).Select( i => Enumerable.Range( -2, 5 ).Average( k => sm[(i + k + N) % N] ) + 2f ).ToArray();
		Vector3 C( int i, float o ) { float t = i % N * MathF.Tau / N; return V( 980 + MathF.Cos( t ) * (rr[i % N] + o), -337 + MathF.Sin( t ) * (rr[i % N] + o), 0 ); }
		bool Ok( int i ) { i = (i + N) % N; var p = C( i, 0 ); float g = Ground( p.x, p.y ); var q = C( i, 3.5f ); return rr[i] < 150 && MathF.Abs( rr[(i + 1) % N] - rr[i] ) < 2.5f && RampDist( p.x, p.y ) > 9 && MathF.Abs( g - Ground( q.x, q.y ) ) < 1.8f && g > level - .8f && g < level + 3.5f; }
		var ok = Enumerable.Range( 0, N ).Select( Ok ).ToArray(); var h = Enumerable.Range( 0, N + 1 ).Select( i => { if ( !ok[i % N] ) return 0f; int m = 0; while ( m < 3 && ok[(i - m - 1 + N) % N] && ok[(i + m + 1) % N] ) m++; return m / 3f * (1f + .8f * Noise( i * .35f, seed )); } ).ToArray();
		Vector3 P( int i, int k ) { float[] o = { -1.5f, -.75f, -.12f, .2f, .85f, 1.6f }; float[] z = { -.3f, .5f, 1, .98f, .45f, -.3f }; float hh = h[i % N]; var p = C( i, o[k] + .7f * Noise( i % N * .9f, (k == 3 ? 2 : k) * 3 ) ); /* same offset for both lines of the crest, or they cross */ if ( k is 0 or 5 || hh < .02f ) { float low = 999; for ( int a = -2; a <= 2; a++ ) for ( int b = -2; b <= 2; b++ ) low = MathF.Min( low, Ground( p.x + a * .9f, p.y + b * .9f ) ); return p.WithZ( low - .4f ); } /* the foot reaches below the lowest ground near it, so it cannot hang over a bench lip */ return p.WithZ( Ground( p.x, p.y ) + (k is 0 or 5 ? -1.1f : z[k] * hh + .55f * Noise( p.x * 1.1f, p.y * 1.1f ) * hh - (hh < .02f ? .3f : 0)) ); }
		To( "rock", () => { for ( int i = 0; i < N; i++ ) if ( h[i] > .5f && Hash( i, seed ) > .72f ) { var q = C( i, Rn( -1.2f, 1.8f ) ); float s = Rn( .25f, .7f ); Rock( RO, q.WithZ( Ground( q.x, q.y ) + s * .3f + .1f ), s, 1 ); } } ); To( "berm", () => { for ( int i = 0; i < N; i++ ) if ( h[i] > 0 || h[(i + 1) % N] > 0 ) for ( int k = 0; k < 5; k++ ) Quad( DI, P( i, k ), P( i, k + 1 ), P( i + 1, k + 1 ), P( i + 1, k ) ); } );
		log.Add( $"berm {level}: {h.Count( v => v > 0 )} of {N}" );
	}
} );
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
return new { settled, faceTotal, log, seconds = clock.Elapsed.TotalSeconds };