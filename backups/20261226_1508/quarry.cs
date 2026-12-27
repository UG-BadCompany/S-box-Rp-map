// Kessler Quarry: processing plant, workshop, site office, fuel and water, berms, spoil. Owns only the root of the same name.
// Clear build floor (keep empty): x 942..1042, y -386..-318, level z 22.2.
const float G = 22.2f;
const string ST = "metal_painted_c", RU = "metal_painted_c_rust", PL = "steel_diamond_plate_blend_a", RB = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat",
	CO = "materials/sbox/wall/concrete_rough_a.vmat", SL = "floor_concrete_a", GA = "floor_gravel_b", SA = "floor_gravel_sand_a", DI = "floor_gravel_a", RO = "floor_rock_a",
	CL = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", GL = "materials/sbox/glass/glass_a.vmat", PT = "materials/sbox/wall/concrete_painted_a.vmat",
	WA = "materials/water/water_dark.vmat", PW = "materials/sbox/wall/plaster_d.vmat", FT = "materials/sbox/floor/tile_a.vmat", CT = "materials/sbox/ceiling/ceiling_tiles_a.vmat", WD = "chipboard_a", LI = "materials/sbox/fx/light_100.vmat";
await Mats( ST, RU, PL, RB, CO, SL, GA, SA, DI, RO, CL, GL, PT, WA, PW, FT, CT, WD, LI );
repeat[ST] = 2.4f; repeat[RU] = 2.6f; repeat[PL] = 1.2f; repeat[RB] = 6; repeat[CO] = 3.2f; repeat[GA] = 2.2f; repeat[SA] = 2.2f; repeat[DI] = 3f; repeat[RO] = 2.2f; repeat[CL] = 2.4f; repeat[WA] = 9; repeat[WD] = 1.6f;
const string S = "models/sbox/";
const string DRUM = S + "warehouse/oil_drums/oil_drum_a.vmdl", LOCK = S + "industrial/lockers/locker_group_01.vmdl", PARTS = S + "industrial/parts_drawers/parts_drawers.vmdl", ILIGHT = S + "industrial/industrial_light/industrial_light.vmdl", STRIP = S + "industrial/industrial_strip_light/industrial_strip_light.vmdl",
	GAS = S + "industrial/gas_cylinder_tall/gas_cylinder_tall.vmdl", TYRE = S + "vehicles/wheels/car_tyre/tyre.vmdl", BIGW = S + "vehicles/wheels/tractor_wheel/tractor_wheel.vmdl", BARR = S + "street/concrete_barrier/concrete_barrier.vmdl", CONE = S + "street/traffic_cone/traffic_cone.vmdl",
	CHAIR = S + "office/office_chair/office_chair.vmdl", MON = S + "office/computer_monitor_01/computer_monitor_01.vmdl", KEYB = S + "office/computer_keyboard/computer_keyboard.vmdl", PC = S + "office/computer_drive_unit/computer_drive_unit.vmdl", PCH = S + "home/plastic_chair/plastic_chair.vmdl", FEX = S + "industrial/fire_extinguisher/fire_extinguisher.vmdl",
	JERRY = S + "industrial/petrol_can/petrol_can_01.vmdl", V1 = S + "industrial/roof_vents/roof_vent_1.vmdl", S20 = S + "street/street_signs/sign_speed_20.vmdl", SSTOP = S + "street/street_signs/sign_stop.vmdl", SLAD = S + "industrial/metal_ladder_01/metal_ladder_01.vmdl", PAL = S + "warehouse/wooden_pallet/pallet.vmdl", CONT = S + "warehouse/shipping_container/shipping_container_03.vmdl", MIX = S + "construction/cement_mixer/cement_mixer.vmdl";
await Models( $"{DRUM} {LOCK} {PARTS} {ILIGHT} {STRIP} {GAS} {TYRE} {BIGW} {BARR} {CONE} {CHAIR} {MON} {KEYB} {PC} {PCH} {FEX} {JERRY} {V1} {S20} {SSTOP} {SLAD} {PAL} {CONT} {MIX}" );
await Models( "metaldoor02a metaldoor03a toolchest modern_shelving_a6 office_desk cabinet_a3 cabinetb fridge microwave water_drum_01 dangersign01 dangersign02 constructionzonesign signagedanger03 signagedanger04 electricalindustrialpanel1 electricalindustrialpanel2 metal_fence_panel ibc_water_tank vista_pickup vista_flatbed square_metal_stack2 pipe_stack sheet_stack step_ladder_02 skip aircon rock_scatter_pile_05 rockscatterpile06 rock_scatter_pile_01 paint_can oilcanbody bulkbaga2 wheelbarrow scrap_block street_cabinet_medium keepclearsign02 crate_stack_01" );
var root = Root( "Kessler Quarry" ); var rng = new Random( 4141 );
float Rn( float a, float b ) => a + (b - a) * (float)rng.NextDouble();
float Hash( int x, int y ) { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffff) / 65535f; }
float Noise( float x, float y ) { int i = (int)MathF.Floor( x ), j = (int)MathF.Floor( y ); float u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); return (Hash( i, j ) * (1 - u) + Hash( i + 1, j ) * u) * (1 - v) + (Hash( i, j + 1 ) * (1 - u) + Hash( i + 1, j + 1 ) * u) * v - .5f; }
Vector3 V( float x, float y, float z ) => new( x, y, z );

// ---- buckets: one mesh group per finish ----
var style = new Dictionary<string, (Color tint, float smooth, bool solid)> {
	["steel"] = (new Color( .47f, .51f, .52f ), 0, true), ["steelR"] = (new Color( .47f, .51f, .52f ), 40, true), ["rail"] = (new Color( .84f, .6f, .1f ), 0, true), ["mach"] = (new Color( .74f, .5f, .13f ), 0, true), ["machR"] = (new Color( .74f, .5f, .13f ), 40, true),
	["dark"] = (new Color( .16f, .17f, .18f ), 0, true), ["darkR"] = (new Color( .2f, .2f, .21f ), 40, false), ["plate"] = (Color.White, 0, true), ["belt"] = (new Color( .42f, .42f, .42f ), 0, true), ["conc"] = (new Color( .86f, .85f, .82f ), 0, true), ["clad"] = (new Color( .60f, .66f, .62f ), 0, true), ["roof"] = (new Color( .42f, .46f, .47f ), 0, true),
	["plain"] = (Color.White, 0, true), ["glass"] = (Color.White, 0, true), ["stone"] = (Color.White, 60, true), ["bits"] = (new Color( .92f, .92f, .9f ), 0, false), ["rock"] = (new Color( 1, .97f, .92f ), 32, true), ["cream"] = (new Color( .84f, .81f, .7f ), 0, true), ["white"] = (new Color( .86f, .87f, .87f ), 0, true), ["blue"] = (new Color( .13f, .27f, .43f ), 40, true), ["tank"] = (new Color( .8f, .8f, .76f ), 40, true), ["shut"] = (new Color( .55f, .6f, .64f ), 0, true), ["red"] = (new Color( .6f, .1f, .07f ), 0, true), ["mark"] = (new Color( .85f, .62f, .1f ), 0, false), ["water"] = (Color.White, 0, false) };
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
			QuadN( mr, P( q.x0, q.z1, 0 ), P( q.x1, q.z1, 0 ), P( q.x1, q.z1, thick ), P( q.x0, q.z1, thick ), Vector3.Down ); if ( q.z0 > .01f ) QuadN( mr, P( q.x0, q.z0, 0 ), P( q.x1, q.z0, 0 ), P( q.x1, q.z0, thick ), P( q.x0, q.z0, thick ), Vector3.Up );
		}
		if ( ends ) { QuadN( mr, P( 0, 0, 0 ), P( 0, h, 0 ), P( 0, h, thick ), P( 0, 0, thick ), along * -1 ); QuadN( mr, P( len, 0, 0 ), P( len, h, 0 ), P( len, h, thick ), P( len, 0, thick ), along ); }
		QuadN( mr, P( 0, h, 0 ), P( len, h, 0 ), P( len, h, thick ), P( 0, h, thick ), Vector3.Up );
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
void Text( string s, Vector3 at, float yaw, float size, Color c ) { var go = new GameObject( true, "Lettering" ); go.Parent = group; go.WorldPosition = at * U; go.WorldRotation = Rotation.FromYaw( yaw ); var t = go.Components.Create<TextRenderer>(); t.Text = s; t.FontSize = 64; t.FontWeight = 700; t.Scale = size * U / 64f; t.Color = c; }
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
	To( "stone", () => { for ( int a = 0; a < A; a++ ) { Face( m, new[] { P( 0, 0 ), P( a, 1 ), P( a + 1, 1 ) } ); for ( int k = 1; k < K; k++ ) Quad( m, P( a, k ), P( a, k + 1 ), P( a + 1, k + 1 ), P( a + 1, k ) ); } } );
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
			if ( walk != 0 && t >= walkFrom ) { Beam( ST, P( t, walk * hw, -.62f ), P( t, walk * (hw + .82f), -.62f ), .06f, .1f ); Beam( ST, P( t, walk * hw, -1.05f ), P( t, walk * (hw + .74f), -.66f ), .05f, .05f ); }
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
	if ( cargo != null ) To( "stone", () =>
	{
		int n = (int)((L - 1.4f) / .45f); Vector3 C( int i, int k ) { float t = 1 + i * .45f, x = (k - 2) * bw * .19f; float z = k is 0 or 4 ? .05f : (k == 2 ? .19f : .13f) + .09f * Noise( t * 1.6f, k * 3.1f + L ); return P( t, x * (1 + .15f * Noise( t * 2, k )), z ); }
		for ( int i = 0; i < n; i++ ) for ( int k = 0; k < 4; k++ ) QuadN( cargo, C( i, k ), C( i, k + 1 ), C( i + 1, k + 1 ), C( i + 1, k ), w );
	} );
	if ( walk != 0 )
	{
		To( "plate", () => Block( PL, P( walkFrom, walk * (hw + .46f), -.57f ), f, r * -1, w, V( 0, -.36f, -.02f ), V( L - walkFrom + .1f, .36f, .02f ) ) );
		Rail( P( walkFrom, walk * (hw + .8f), -.55f ), P( L + .1f, walk * (hw + .8f), -.55f ), true, 1.8f );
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
			Vector3 Q( float X, int k ) { X = MathF.Min( X, rx2 - .3f ); float y = ry0 + .35f + k * (ry1 - ry0 - .7f) / 8; float z = Top( X ) + .07f * Noise( X * .8f, y * .8f ) - (k is 2 or 6 ? .05f : 0); return V( X, y, X < rx0 ? Ground( X, y ) - .1f + MathF.Max( 0, X - rx0 + 1.25f ) * .06f : z ); }
			Quad( DI, Q( x, j ), Q( x + 1.25f, j ), Q( x + 1.25f, j + 1 ), Q( x, j + 1 ) );
		}
	} );
	To( "conc", () =>
	{
		void Lego( Vector3 c, bool alongX, float len ) { float g = .012f, t = .4f + Rn( -.015f, .015f ); var h = alongX ? V( len / 2 - g, t, .4f - g ) : V( t, len / 2 - g, .4f - g ); Box( CO, c - h, c + h ); }
		for ( int row = 0; row < 8; row++ )
		{
			float z = G - .3f + row * .8f; if ( z > tip + .3f ) break; float off = row % 2 * .8f;
			for ( float x = rx0 + off; x < rx2 - .5f; x += 1.6f ) { float need = Top( x + .8f ) + .3f; if ( z > need - .35f ) continue; if ( row > 0 || true ) { if ( z + .8f > Ground( x + .8f, ry0 ) ) Lego( V( x + .8f, ry0, z + .4f ), true, 1.6f ); if ( z + .8f > Ground( x + .8f, ry1 ) ) Lego( V( x + .8f, ry1, z + .4f ), true, 1.6f ); } }
			if ( z < tip - .5f ) for ( float y = ry0 + .4f + off * .5f; y < ry1 - .5f; y += 1.6f ) Lego( V( rx2 - .4f, y + .8f, z + .4f ), false, 1.6f );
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
	To( "steel", () => { foreach ( float x in new[] { 929.9f, 935f } ) foreach ( float y in new[] { -309.3f, -303.7f } ) { IBeam( ST, V( x, y, G + .3f ), V( x, y, G + 5.25f ), Vector3.Forward, .25f, .25f ); } foreach ( float y in new[] { -309.3f, -303.7f } ) { Beam( ST, V( 929.9f, y, G + .5f ), V( 935, y, G + 3.6f ), .08f, .08f ); IBeam( ST, V( 929.9f, y, G + 3.7f ), V( 935, y, G + 3.7f ), Vector3.Up, .25f, .18f ); } foreach ( float x in new[] { 931.3f, 935f } ) IBeam( ST, V( x, -309.3f, G + 2.5f ), V( x, -303.7f, G + 2.5f ), Vector3.Up, .3f, .2f ); foreach ( float x in new[] { 931.3f, 935f } ) foreach ( float y in new[] { -307.4f, -305.6f } ) Cyl( ST, V( x, y, G + 2.62f ), V( x, y, G + 2.8f ), .1f, 8 ); } );
	To( "conc", () => { foreach ( float x in new[] { 929.95f, 935f } ) foreach ( float y in new[] { -309.3f, -303.7f } ) Box( CO, V( x - .42f, y - .42f, G - .5f ), V( x + .42f, y + .42f, G + .3f ) ); foreach ( int s in new[] { -1, 1 } ) Box( CO, V( 936.9f, YC + s * 1.5f - .42f, G - .6f ), V( 941.2f, YC + s * 1.5f + .42f, G + 2.15f ) ); Box( CO, V( 929.6f, -311.6f, G - .4f ), V( 943.6f, -301.4f, G + .06f ) ); } );
	To( "rock", () => { for ( int i = 0; i < 34; i++ ) { float x = Rn( 931.2f, 934.6f ), y = Rn( -308.4f, -304.6f ); Rock( RO, V( x, y, G + 4.15f + Rn( -.2f, .35f ) + MathF.Abs( y - YC ) * .22f ), Rn( .25f, .55f ), 1 ); } } );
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
		foreach ( float x in new[] { hx0, 939.7f, hx1 } ) foreach ( float y in new[] { hy0, hy1 } ) { float t = y == hy0 ? eave : eave + 1; IBeam( ST, V( x, y, G + .1f ), V( x, y, t ), Vector3.Forward, .26f, .24f ); Box( ST, V( x - .22f, y - .22f, G + .06f ), V( x + .22f, y + .22f, G + .1f ) ); }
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
	Stairs( V( 946.6f, hy0 + .72f, G ), V( hx1, hy0 + .72f, G + 2.4f ), .95f ); Stairs( V( 946.6f, -302.72f, G ), V( hx1, -302.72f, G + 2.4f ), .95f );
	Lamp( V( 939.7f, -304.4f, G + 7.2f ), 11, new Color( 1, .9f, .72f ) * 2, group ); Put( ILIGHT, V( 939.7f, -304.6f, G + 9.4f ), 0, group, 1, null, false );
	Put( "dangersign01", V( hx1 + .35f, -302.7f, G + 1.6f ), 0, group, 1, null, false ); To( "steel", () => { Beam( ST, V( hx1 + .3f, -302.7f, G ), V( hx1 + .3f, -302.7f, G + 1.75f ), .05f, .05f ); } );
	// Raised control cabin overlooking the hopper
	const float qx0 = 930.2f, qx1 = 934.2f, qy0 = -301.1f, qy1 = -298.3f; float qz = G + 5.4f; var X = V( 1, 0, 0 ); var Y = V( 0, 1, 0 );
	To( "steel", () => { foreach ( float x in new[] { qx0 + .1f, qx1 - .1f } ) foreach ( float y in new[] { qy0 + .1f, qy1 - .1f } ) { Beam( ST, V( x, y, G ), V( x, y, qz - .2f ), .16f, .16f ); } foreach ( float y in new[] { qy0 + .1f, qy1 - .1f } ) { Beam( ST, V( qx0 + .1f, y, G + .3f ), V( qx1 - .1f, y, qz - .3f ), .07f, .07f ); Beam( ST, V( qx1 - .1f, y, G + .3f ), V( qx0 + .1f, y, qz - .3f ), .068f, .068f ); } Box( ST, V( qx0 - 1.3f, qy0 - .05f, qz - .22f ), V( qx1 + .05f, qy1 + .05f, qz - .02f ) ); Beam( ST, V( qx0 - 1.2f, qy0 + .05f, G ), V( qx0 - 1.2f, qy0 + .05f, qz - .2f ), .12f, .12f ); Beam( ST, V( qx0 - 1.2f, qy1 - .05f, G ), V( qx0 - 1.2f, qy1 - .05f, qz - .2f ), .12f, .12f ); } );
	To( "conc", () => { foreach ( float x in new[] { qx0 - 1.2f, qx0 + .1f, qx1 - .1f } ) foreach ( float y in new[] { qy0 + .1f, qy1 - .1f } ) Box( CO, V( x - .3f, y - .3f, G - .5f ), V( x + .3f, y + .3f, G + .12f ) ); } );
	void CW( Vector3 o, Vector3 al, Vector3 n, float len, params (float, float, float, float)[] h ) => Wall( CL, PW, ST, o, al, n, len, 2.45f, .08f, h, "white", "plain" );
	CW( V( qx0, qy0, qz ), X, Y * -1, 4, (.3f, 3.7f, .95f, 2.1f) ); CW( V( qx1, qy0, qz ), Y, X, 2.8f, (.3f, 2.5f, .95f, 2.1f) ); CW( V( qx0, qy1, qz ), X, Y, 4 ); CW( V( qx0, qy0, qz ), Y, X * -1, 2.8f, (1.35f, 2.45f, 0, 2.15f) );
	Window( "dark", V( qx0 + .3f, qy0 + .04f, qz + .95f ), X, Vector3.Up, 3.4f, 1.15f, 3, 1 ); Window( "dark", V( qx1 - .04f, qy0 + .3f, qz + .95f ), Y, Vector3.Up, 2.2f, 1.15f, 2, 1 );
	To( "plain", () => { Quad( FT, V( qx0, qy0, qz ), V( qx1, qy0, qz ), V( qx1, qy1, qz ), V( qx0, qy1, qz ) ); Quad( CT, V( qx0, qy1, qz + 2.45f ), V( qx1, qy1, qz + 2.45f ), V( qx1, qy0, qz + 2.45f ), V( qx0, qy0, qz + 2.45f ) ); } );
	To( "roof", () => Box( RU, V( qx0 - .3f, qy0 - .45f, qz + 2.47f ), V( qx1 + .3f, qy1 + .2f, qz + 2.6f ) ) );
	Deck( qx0 - 1.3f, qx0, qy0 - .05f, qy1 + .05f, qz ); Rail( V( qx0 - 1.25f, qy0, qz ), V( qx0 - .05f, qy0, qz ) ); Rail( V( qx0 - 1.25f, qy1, qz ), V( qx0 - .05f, qy1, qz ) ); Rail( V( qx0 - 1.27f, qy0, qz ), V( qx0 - 1.27f, qy0 + 1.35f, qz ) );
	{ float gx = 921.6f; Stairs( V( gx, -299.0f, Ground( gx, -299 ) ), V( qx0 - 1.3f, -299.0f, qz ), .95f ); }
	Put( "metaldoor03a", V( qx0 + .02f, qy0 + 2.42f, qz ), 118, group, .8f ); Put( "office_desk", V( 932.4f, qy0 + .62f, qz ), 90, group ); Put( MON, V( 932.2f, qy0 + .6f, qz + .81f ), 90, group, 1, null, false ); Put( KEYB, V( 932.2f, qy0 + .95f, qz + .81f ), 90, group, 1, null, false ); Put( CHAIR, V( 932.2f, qy0 + 1.55f, qz ), -80, group ); Put( "electricalindustrialpanel1", V( 932.6f, qy1 - .08f, qz + 1.35f ), -90, group, 1, null, false );
	Put( STRIP, V( 932.2f, -299.7f, qz + 2.3f ), 0, group, 1, null, false ); Lamp( V( 932.2f, -299.7f, qz + 2.05f ), 4.5f, new Color( 1, .93f, .82f ) * 1.3f, group );
} );

// ================= Screening tower =================
const float tx0 = 971.5f, tx1 = 980.5f, ty0 = -310.5f, ty1 = -302.5f, L1 = 5.2f, L2 = 8.4f, L3 = 11.3f, L4 = 15.3f;
Group( "Screening tower", () =>
{
	var X = V( 1, 0, 0 ); var Y = V( 0, 1, 0 ); float tm = 976f;
	To( "conc", () => { Box( CO, V( tx0 - 1.2f, ty0 - 2.6f, G - .4f ), V( tx1 + 1.2f, ty1 + 1.2f, G + .06f ) ); foreach ( float x in new[] { tx0, tm, tx1 } ) foreach ( float y in new[] { ty0, ty1 } ) Box( CO, V( x - .45f, y - .45f, G ), V( x + .45f, y + .45f, G + .4f ) ); } );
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
		X4( V( tx0, ty0, 0 ), V( tm, ty0, 0 ), .5f, L1 - .4f ); X4( V( tm, ty1, 0 ), V( tx1, ty1, 0 ), L1, L2 - .4f ); X4( V( tx0, ty1, 0 ), V( tm, ty1, 0 ), L1, L2 - .4f ); X4( V( tx1, ty0, 0 ), V( tx1, ty1, 0 ), L1, L2 - .4f ); X4( V( tx0, ty0, 0 ), V( tx0, ty1, 0 ), L1, L2 - .4f ); X4( V( tm, ty0, 0 ), V( tx1, ty0, 0 ), L1, L2 - .4f );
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
	var well = (973.6f, 979.4f, -308.2f, -304.8f); Deck( tx0, tx1, ty0 - .1f, ty1, G + L1, new[] { (973.4f, 979.5f, -307.9f, -305.1f) } ); Deck( tx0, tx1, ty0 - .1f, ty1, G + L2, new[] { well } ); Deck( tx0, tx1, ty0 - .1f, ty1, G + L3, new[] { (tx0, 976.3f, -307.6f, -305.4f) } );
	foreach ( var (z, x0, x1, y0, y1) in new[] { (L1, 973.4f, 979.5f, -307.9f, -305.1f), (L2, 973.6f, 979.4f, -308.2f, -304.8f) } ) { Rail( V( x0, y0, G + z ), V( x1, y0, G + z ) ); Rail( V( x0, y1, G + z ), V( x1, y1, G + z ) ); Rail( V( x0, y0, G + z ), V( x0, y1, G + z ) ); Rail( V( x1, y0, G + z ), V( x1, y1, G + z ) ); }
	Rail( V( 973.6f, -307.6f, G + L3 ), V( 976.3f, -307.6f, G + L3 ) ); Rail( V( 973.6f, -305.4f, G + L3 ), V( 976.3f, -305.4f, G + L3 ) ); Rail( V( 976.3f, -307.6f, G + L3 ), V( 976.3f, -305.4f, G + L3 ) );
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
	Funnel( "mach", 973f, 975.3f, -307.35f, -305.65f, G + 12.35f, 973.9f, 975f, -307.2f, -305.8f, G + 10.75f, 2 );
	To( "mach", () => { Box( RU, V( 975.25f, -307.4f, G + 12.3f ), V( 975.31f, -305.6f, G + 13.7f ) ); foreach ( float y in new[] { -307.4f, -305.65f } ) Box( RU, V( 973.4f, y, G + 12.35f ), V( 975.28f, y + .05f, G + 13.7f ) ); Box( RU, V( 973.4f, -307.4f, G + 13.7f ), V( 975.31f, -305.6f, G + 13.75f ) ); } );
	foreach ( var (x0, x1, cx, cy) in new[] { (973.65f, 975.5f, 974.5f, -306.5f), (975.52f, 977.4f, 976.4f, -306f), (977.42f, 979.35f, 978.4f, -306.5f) } ) { Funnel( "mach", x0, x1, -307.85f, -305.15f, G + L2 - .45f, cx - .32f, cx + .32f, cy - .32f, cy + .32f, G + 4.7f, 2 ); To( "mach", () => { foreach ( var (a, b) in new[] { (V( -.32f, -.32f, 0 ), V( .32f, -.3f, 0 )), (V( -.32f, .3f, 0 ), V( .32f, .32f, 0 )), (V( -.32f, -.32f, 0 ), V( -.3f, .32f, 0 )), (V( .3f, -.32f, 0 ), V( .32f, .32f, 0 )) } ) Box( RU, a + V( cx, cy, G + 3.75f ), b + V( cx, cy, G + 4.75f ) ); } ); }
	// Cladding around the dusty upper half; the south side stays open to the stairs
	To( "clad", () =>
	{
		Corr( RU, V( tx0, ty1 + .2f, 0 ), X, Vector3.Up, Y, 9, x => G + L2 - .3f, x => G + L4 + .9f, new[] { (1.2f, 3.6f, G + 12.1f, G + 13.1f), (5.4f, 7.8f, G + 12.1f, G + 13.1f) } ); Corr( RU, V( tx1 + .2f, ty0, 0 ), Y, Vector3.Up, X, 8, x => G + L2 - .3f, x => G + L4 + x / 8 * .9f, new[] { (2.8f, 5.2f, G + 12.1f, G + 13.1f) } );
		Corr( RU, V( tx0 - .2f, ty0, 0 ), Y, Vector3.Up, X * -1, 8, x => G + L2 - .3f, x => G + L4 + x / 8 * .9f, new[] { (2.2f, 5.75f, G + 10.6f, G + 13.6f) } ); Corr( RU, V( tx0, ty0 - .2f, 0 ), X, Vector3.Up, Y * -1, 9, x => G + 13.4f, x => G + L4 );
	} );
	Window( "steel", V( tx0 + 1.2f, ty1 + .2f, G + 12.1f ), X, Vector3.Up, 2.4f, 1, 3, 1 ); Window( "steel", V( tx0 + 5.4f, ty1 + .2f, G + 12.1f ), X, Vector3.Up, 2.4f, 1, 3, 1 ); Window( "steel", V( tx1 + .2f, ty0 + 2.8f, G + 12.1f ), Y, Vector3.Up, 2.4f, 1, 3, 1 );
	To( "roof", () => { var up = V( 0, 8, .9f ).Normal; Corr( RU, V( tx0 - .6f, ty0 - .7f, G + L4 + .2f ), X, up, Vector3.Cross( X, up ), 10.2f, x => 0, x => 9.4f ); } );
	Lamp( V( 978, -308.8f, G + 14 ), 10, new Color( 1, .9f, .72f ) * 1.8f, group ); Put( ILIGHT, V( 978, -308.8f, G + L4 + .1f ), 0, group, 1, null, false );
	Put( "electricalindustrialpanel1", V( tx0 + .2f, -303.6f, G + L1 + 1.4f ), 0, group, 1, null, false ); To( "steel", () => { foreach ( float y in new[] { -303.7f, -302.8f } ) Beam( ST, V( tx0 + .17f, y, G + L1 ), V( tx0 + .17f, y, G + L1 + 1.9f ), .05f, .05f ); } );
	Board( V( 976, ty0 - .3f, G + 14.35f ), -90, 7.6f, 1.15f, "white", "KESSLER AGGREGATES", .62f, new Color( .08f, .14f, .2f ), false );
	Put( "signagedanger03", V( 972f, -311.83f, G + 1.5f ), -90, group, 1, null, false );
} );

// ================= Conveyors =================
Group( "Feed conveyor", () => { Conveyor( V( 936.2f, YC, G + .95f ), V( 974.1f, YC, G + 12.6f ), .9f, -1, 7.4f, 9f, new[] { 12f, 20.5f, 29.5f }, GA );
	To( "steel", () => { foreach ( float x in new[] { 936.6f, 941.8f, 943.0f } ) foreach ( int s in new[] { -1, 1 } ) Beam( ST, V( x, YC + s * .67f, G + .06f ), V( x, YC + s * .67f, G + .85f + (x - 936.2f) * .3f ), .09f, .09f ); } );
	// flight up to the gantry walkway
	var f = (V( 974.1f, YC, 12.6f ) - V( 936.2f, YC, .95f )).Normal; var w = Vector3.Cross( Vector3.Cross( f, Vector3.Up ).Normal, f ); var p = V( 936.2f, YC, G + .95f ) + f * 9 - w * .55f; Stairs( V( p.x - 3.4f, YC + 1.13f, G ), V( p.x, YC + 1.13f, p.z ), .72f ); } );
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
	Board( V( 1012, -318.2f + 1.6f, G + 1.7f ), -90, 1.7f, .7f, "white", "40 mm", .42f, Color.Black ); Board( V( 984.6f, -290f, G + 1.6f ), -60, 1.7f, .7f, "white", "20 mm", .42f, Color.Black ); Board( V( 966.6f, -289.5f, G + 1.6f ), -90, 1.7f, .7f, "white", "0-4 mm", .42f, Color.Black );
} );
return new { faceTotal, log, seconds = clock.Elapsed.TotalSeconds };
