// Downtown block C3R3, the finance block: Ironvale National Bank (1931, 15 storeys), Kessler Tower (19 storeys), 60 Market (7 storeys),
// Exchange Court between them, a loading bay with truck court, and a small car park. Metres. Frames: a runs right along a face seen from outside, d outward, z up.
const string S = "models/sbox/", MS = "materials/sbox/";
const string STONE = MS + "wall/block_c.vmat", WALK = "conc_pol_pnt_01", PLAIN = "floor_painted_asphalt", TRIM = PLAIN, METAL = "metal_painted_c", PLASTER = MS + "wall/concrete_painted_a.vmat", GLASS = MS + "glass/glass_a.vmat", SPAN = "glass_a_hs", FROST = "glass_opaque_a",
	BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", CONCR = "concrete_pol_01", WOOD = MS + "trimsheets/wood/wood_trim_polished.vmat", CHECK = MS + "floor/tile_b.vmat", GRANITE = "concrete_aggregate", HERR = "woodfloorherringbonea",
	CEIL = MS + "ceiling/ceiling_tiles_a.vmat", EMIT = MS + "fx/light_100.vmat", DIRT = "floor_dirt_a", GRASS = "floor_grass_a", PANEL = MS + "wall/plaster_panelled_01.vmat", SMOOTH = MS + "ceiling/ceiling_plaster_01.vmat", CARPET = "wallpaperpatternc", BLOCK = MS + "wall/concrete_rough_a.vmat", WALLTILE = MS + "wall/tile_a.vmat";
const string CHAIR = S + "office/office_chair/office_chair.vmdl", MON = S + "office/computer_monitor_01/computer_monitor_01.vmdl", KEYB = S + "office/computer_keyboard/computer_keyboard.vmdl", PC = S + "office/computer_drive_unit/computer_drive_unit.vmdl", DLAMP = S + "office/desk_lamp/desk_lamp.vmdl",
	SOFA = S + "home/upholstered_sofa/upholstered_sofa.vmdl", ARM = S + "home/upholstered_armchair/upholstered_armchair.vmdl", CLOCK = S + "home/clock_01/clock_01.vmdl", CCTV = S + "street/cctv/cctv.vmdl", TABLE = S + "home/wooden_table_02/wooden_table_02.vmdl", TOILET = S + "bathroom/toilet_a/toilet_a.vmdl", SINK = S + "bathroom/sink/sink_02.vmdl",
	EXT = S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", PALLET = S + "warehouse/wooden_pallet/pallet.vmdl", CART1 = S + "warehouse/cardboard_carton_01/cardboard_carton_01.vmdl", CART2 = S + "warehouse/cardboard_carton_02/cardboard_carton_02.vmdl", BENCH = S + "park/timber_park_bench/timber_park_bench.vmdl", MDOOR = "metaldoor03a", MFRAME = S + "doors/doorframes/doorframe_metal_single.vmdl", WFRAME = S + "doors/doorframes/doorframe_single.vmdl", CHAIR2 = S + "home/metal_chair/metal_chair.vmdl";
await Mats( STONE, WALK, PLAIN, METAL, PLASTER, GLASS, SPAN, FROST, BITUMEN, ASPH, PAVER, CONCR, WOOD, CHECK, GRANITE, HERR, CEIL, EMIT, DIRT, GRASS, PANEL, SMOOTH, CARPET, BLOCK, WALLTILE );
await Models( string.Join( " ", CHAIR, MON, KEYB, PC, DLAMP, SOFA, ARM, CLOCK, CCTV, TABLE, TOILET, SINK, EXT, PALLET, CART1, CART2, BENCH, MDOOR, MFRAME, WFRAME, CHAIR2 ) + $@" metaldoor04a wooden_door_01d wooden_door_01b office_desk cabinet_a3 cabinetb modern_shelving_a6 coffeetablea wooden_desk_01 aircon_unit_large_128x64_a aircon_unit_large_64x64_a models/ironvale_kit/oak_tree_plaza_round.vmdl models/ironvale_kit/oak_tree_plaza_spread.vmdl models/ironvale_kit/oak_tree_plaza_young.vmdl beech_bush_medium pine_bush_regular_a fridge microwave
	{S}industrial/roof_vents/roof_vent_1.vmdl {S}industrial/roof_vents/roof_vent_2.vmdl {S}industrial/roof_vents/roof_vent_4.vmdl {S}street/parking_bollard/parking_bollard.vmdl {S}industrial/lockers/locker_group_01.vmdl vista_car vista_pickup vista_truck street_bin street_lamp_short metalwheelybin02 metalwheelybin04 {S}street/security_light/security_light.vmdl electricalindustrialpanel1 satellite_dish2 {S}home/picture_frame_02/picture_frame_02.vmdl" );
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[CHECK] = 5; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[GRANITE] = 2.4f; repeat[CARPET] = 1.6f; repeat[WALLTILE] = 2.4f;
var root = Root( "Downtown Finance" );
var styles = new Dictionary<string, (Color c, float smooth, bool solid)>
{
	["base"] = (Color.White, 0, true), ["lime"] = (new Color( 1f, .95f, .84f ), 0, true), ["limetrim"] = (new Color( .74f, .69f, .58f ), 0, true), ["granite"] = (new Color( .30f, .29f, .30f ), 0, true), ["marble"] = (new Color( .90f, .86f, .78f ), 0, true), ["spandrel"] = (new Color( .13f, .17f, .16f ), 0, true), ["bronze"] = (new Color( .23f, .15f, .08f ), 0, true), ["gold"] = (new Color( .62f, .42f, .14f ), 0, true),
	["copper"] = (new Color( .25f, .42f, .36f ), 0, true), ["conc"] = (new Color( .72f, .71f, .68f ), 0, true), ["precast"] = (new Color( .90f, .85f, .76f ), 0, true), ["precast2"] = (new Color( .56f, .52f, .46f ), 0, true), ["black"] = (new Color( .045f, .045f, .05f ), 0, true), ["dark"] = (new Color( .12f, .125f, .135f ), 0, true), ["alu"] = (new Color( .62f, .64f, .67f ), 0, true), ["steel"] = (new Color( .50f, .52f, .54f ), 40, true),
	["white"] = (new Color( .86f, .85f, .82f ), 0, true), ["wall"] = (new Color( 1f, .97f, .92f ), 0, true), ["core"] = (new Color( .78f, .77f, .74f ), 0, true), ["blind"] = (new Color( .74f, .71f, .62f ), 0, false), ["glass"] = (Color.White, 0, true), ["tint"] = (new Color( .45f, .60f, .66f ), 0, true), ["span"] = (new Color( .75f, .9f, 1f ), 0, true), ["emit"] = (new Color( 1f, .96f, .88f ), 0, false), ["red"] = (new Color( 1f, .07f, .03f ), 0, false),
	["screen"] = (new Color( .20f, .34f, .46f ), 0, false), ["paint"] = (new Color( .92f, .92f, .88f ), 0, false), ["yellow"] = (new Color( .85f, .55f, .06f ), 0, true), ["wood"] = (new Color( .85f, .62f, .42f ), 0, true), ["carpet"] = (new Color( .35f, .40f, .48f ), 0, true), ["green"] = (new Color( .06f, .13f, .10f ), 0, true), ["pave"] = (new Color( .95f, .92f, .88f ), 0, true), ["floor"] = (new Color( .92f, .90f, .86f ), 0, true), ["band"] = (new Color( .42f, .41f, .41f ), 0, true), ["walk"] = (new Color( .60f, .59f, .56f ), 0, true), ["water"] = (new Color( .10f, .18f, .20f ), 0, true), ["round"] = (new Color( .70f, .72f, .74f ), 40, true), ["shutter"] = (new Color( .55f, .57f, .58f ), 0, true)
};
var buckets = new Dictionary<string, List<(string, Vector3[], Vector2[])>>(); string bld = "A";
void B( string style ) { var k = bld + "|" + style; if ( !buckets.TryGetValue( k, out var l ) ) buckets[k] = l = new(); faces = l; }

(Vector3 o, Vector3 u, Vector3 n) Fr( float x, float y, float nx, float ny ) => (new Vector3( x, y, 0 ), new Vector3( -ny, nx, 0 ), new Vector3( nx, ny, 0 ));
Vector3 At( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z ) => f.o + f.u * a + f.n * d + Vector3.Up * z;
Vector3 V3( float x, float y, float z ) => new( x, y, z );
void FQ( (Vector3 o, Vector3 u, Vector3 n) f, string m, params Vector3[] q )
{	// q holds (a, d, z); texture is projected in the frame so angled walls keep their scale
	float r = repeat.GetValueOrDefault( m, 3.2512f ), ou = Vector3.Dot( f.o, f.u ), on = Vector3.Dot( f.o, f.n ); var k = Vector3.Cross( q[1] - q[0], q[2] - q[0] ); float x = MathF.Abs( k.x ), y = MathF.Abs( k.y ), z = MathF.Abs( k.z );
	Face( m, q.Select( p => At( f, p.x, p.y, p.z ) ).ToArray(), q.Select( p => z >= x && z >= y ? new Vector2( p.x + ou, p.y + on ) / r : y >= x ? new Vector2( p.x + ou, -p.z ) / r : new Vector2( p.y + on, -p.z ) / r ).ToArray() );
}
void OB( (Vector3 o, Vector3 u, Vector3 n) f, string m, float a0, float a1, float d0, float d1, float z0, float z1 )
{
	if ( a1 - a0 < .001f || d1 - d0 < .001f || z1 - z0 < .001f ) return;
	FQ( f, m, V3( a0, d1, z0 ), V3( a1, d1, z0 ), V3( a1, d1, z1 ), V3( a0, d1, z1 ) ); FQ( f, m, V3( a1, d0, z0 ), V3( a0, d0, z0 ), V3( a0, d0, z1 ), V3( a1, d0, z1 ) );
	FQ( f, m, V3( a1, d1, z0 ), V3( a1, d0, z0 ), V3( a1, d0, z1 ), V3( a1, d1, z1 ) ); FQ( f, m, V3( a0, d0, z0 ), V3( a0, d1, z0 ), V3( a0, d1, z1 ), V3( a0, d0, z1 ) );
	FQ( f, m, V3( a0, d1, z1 ), V3( a1, d1, z1 ), V3( a1, d0, z1 ), V3( a0, d0, z1 ) ); FQ( f, m, V3( a0, d0, z0 ), V3( a1, d0, z0 ), V3( a1, d1, z0 ), V3( a0, d1, z0 ) );
}
void Wall( (Vector3 o, Vector3 u, Vector3 n) f, float L, float z0, float z1, float t, string mo, string mi, string outStyle, string inStyle, params (float a0, float a1, float z0, float z1)[] ops )
{
	var As = ops.SelectMany( o => new[] { o.a0, o.a1 } ).Append( 0 ).Append( L ).Distinct().OrderBy( v => v ).ToArray(); var Zs = ops.SelectMany( o => new[] { o.z0, o.z1 } ).Append( z0 ).Append( z1 ).Distinct().Where( v => v >= z0 && v <= z1 ).OrderBy( v => v ).ToArray();
	for ( int j = 0; j + 1 < Zs.Length; j++ )
	{
		float lo = Zs[j], hi = Zs[j + 1], mid = (lo + hi) / 2, start = float.NaN;
		for ( int i = 0; i < As.Length; i++ )
		{
			bool solid = i + 1 < As.Length && !ops.Any( o => (As[i] + As[i + 1]) / 2 > o.a0 && (As[i] + As[i + 1]) / 2 < o.a1 && mid > o.z0 && mid < o.z1 );
			if ( solid && float.IsNaN( start ) ) start = As[i];
			if ( !solid && !float.IsNaN( start ) )
			{
				float e = As[i]; if ( mo != null ) { B( outStyle ); FQ( f, mo, V3( start, 0, lo ), V3( e, 0, lo ), V3( e, 0, hi ), V3( start, 0, hi ) ); }
				if ( mi != null ) { B( inStyle ); FQ( f, mi, V3( e, -t, lo ), V3( start, -t, lo ), V3( start, -t, hi ), V3( e, -t, hi ) ); }
				start = float.NaN;
			}
		}
	}
	B( outStyle ); var rm = mo ?? mi;
	foreach ( var o in ops )
	{
		void Reveal( string r, float p, float q )
		{
			FQ( f, r, V3( o.a0, p, o.z0 - .004f ), V3( o.a1, p, o.z0 - .004f ), V3( o.a1, q, o.z0 - .004f ), V3( o.a0, q, o.z0 - .004f ) ); FQ( f, r, V3( o.a0, q, o.z1 ), V3( o.a1, q, o.z1 ), V3( o.a1, p, o.z1 ), V3( o.a0, p, o.z1 ) );
			FQ( f, r, V3( o.a0, p, o.z0 ), V3( o.a0, q, o.z0 ), V3( o.a0, q, o.z1 ), V3( o.a0, p, o.z1 ) ); FQ( f, r, V3( o.a1, q, o.z0 ), V3( o.a1, p, o.z0 ), V3( o.a1, p, o.z1 ), V3( o.a1, q, o.z1 ) );
		}
		bool split = mo != null && mi != null && t > .25f; B( outStyle ); Reveal( rm, 0, split ? -.2f : -t ); if ( split ) { B( inStyle ); Reveal( mi, -.2f, -t ); }
	}
}
// Mitred moulding: profile is (outward, z) from the bottom, round the outside, to the top. Outward is on the right of the path.
void Sweep( string m, Vector2[] prof, Vector2[] path, bool closed = false )
{
	int n = path.Length; Vector2 Nor( int i ) { var e = (path[(i + 1) % n] - path[i % n]).Normal; return new Vector2( e.y, -e.x ); }
	var mit = Enumerable.Range( 0, n ).Select( i => { bool a = closed || i > 0, b = closed || i < n - 1; var n0 = a ? Nor( (i + n - 1) % n ) : Nor( i ); var n1 = b ? Nor( i ) : n0; return (n0 + n1) / (1 + Vector2.Dot( n0, n1 )); } ).ToArray();
	Vector3 P( int i, Vector2 q ) { var p = path[i % n] + mit[i % n] * q.x; return new Vector3( p.x, p.y, q.y ); }
	float r = repeat.GetValueOrDefault( m, 3.2512f ), along = 0;
	for ( int i = 0; i < (closed ? n : n - 1); i++ )
	{
		float len = (path[(i + 1) % n] - path[i]).Length, v = 0;
		for ( int j = 0; j + 1 < prof.Length; j++ ) { float h = (prof[j + 1] - prof[j]).Length; Face( m, new[] { P( i, prof[j] ), P( i + 1, prof[j] ), P( i + 1, prof[j + 1] ), P( i, prof[j + 1] ) }, new[] { new Vector2( along, -v ) / r, new Vector2( along + len, -v ) / r, new Vector2( along + len, -v - h ) / r, new Vector2( along, -v - h ) / r } ); v += h; }
		along += len;
	}
	if ( !closed ) foreach ( int i in new[] { 0, n - 1 } ) for ( int j = 1; j + 1 < prof.Length; j++ ) { var c = P( i, new Vector2( 0, prof[0].y ) ); if ( j == prof.Length - 1 ) break; var tri = new[] { c, P( i, prof[j] ), P( i, prof[j + 1] ) }; if ( Vector3.Cross( tri[1] - tri[0], tri[2] - tri[0] ).Length < .0004f ) continue; Face( m, i == 0 ? tri : tri.Reverse().ToArray() ); }
}
void Tube( string m, Vector3 a, Vector3 b, float r0, float r1 = -1, int seg = 10, bool caps = true )
{
	if ( r1 < 0 ) r1 = r0; var f = (b - a).Normal; var up = MathF.Abs( f.z ) > .9f ? Vector3.Forward : Vector3.Up; var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal; float len = (b - a).Length, rep = repeat.GetValueOrDefault( m, 3.25f );
	Vector3 P( Vector3 o, float rad, int i ) { float t = i * MathF.Tau / seg; return o + (r * MathF.Cos( t ) + w * MathF.Sin( t )) * rad; }
	float circ = MathF.Tau * MathF.Max( r0, r1 );
	for ( int i = 0; i < seg; i++ ) { float u0 = circ * i / seg / rep, u1 = circ * (i + 1) / seg / rep; if ( r1 > .001f && r0 > .001f ) Face( m, new[] { P( a, r0, i + 1 ), P( a, r0, i ), P( b, r1, i ), P( b, r1, i + 1 ) }, new Vector2[] { new( u1, 0 ), new( u0, 0 ), new( u0, -len / rep ), new( u1, -len / rep ) } ); else if ( r0 > .001f ) Face( m, new[] { P( a, r0, i + 1 ), P( a, r0, i ), b }, new Vector2[] { new( u1, 0 ), new( u0, 0 ), new( u0, -len / rep ) } ); }
	if ( !caps ) return;
	if ( r1 > .001f ) Face( m, Enumerable.Range( 0, seg ).Select( i => P( b, r1, seg - i ) ).ToArray() ); if ( r0 > .001f ) Face( m, Enumerable.Range( 0, seg ).Select( i => P( a, r0, i ) ).ToArray() );
}
void Lathe( string m, Vector3 c, int seg, params (float r, float z)[] p ) { for ( int i = 0; i + 1 < p.Length; i++ ) if ( MathF.Abs( p[i + 1].z - p[i].z ) > .0005f ) Tube( m, c + Vector3.Up * p[i].z, c + Vector3.Up * p[i + 1].z, p[i].r, p[i + 1].r, seg, false ); if ( p[^1].r > .001f ) Tube( m, c + Vector3.Up * (p[^1].z - .0006f), c + Vector3.Up * p[^1].z, p[^1].r, p[^1].r, seg, true ); }
GameObject textRoot = new GameObject( true, "Signs" ); textRoot.Parent = root; int texts = 0;
void Text( string s, Vector3 at, Vector3 outward, float cap, Color c, string font = "Poppins", int weight = 700 )
{
	var g = new GameObject( true, "Sign " + s ); g.Parent = textRoot; g.WorldPosition = at * U; g.WorldRotation = Rotation.LookAt( -outward, Vector3.Up ); var t = g.Components.Create<TextRenderer>();
	var sc = t.TextScope; sc.Text = s; sc.FontName = font; sc.FontWeight = weight; sc.FontSize = 128; sc.TextColor = c; t.TextScope = sc; t.Scale = cap * U / (.7f * 128); texts++;
}
var doors = new GameObject( true, "Doors" ); doors.Parent = root; int doorCount = 0;
void Hinge( GameObject g, float close ) { var d = g.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = close; d.OpenAwayFromPlayer = false; d.AutoClose = false; doorCount++; }
// Glazed screen between two points on plan: stall riser, posts, transom lights.
void Screen( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z0, float z1, float stall, float transom, int n, string st, string stallMat, string stallStyle )
{
	const float p = .035f; if ( stall > 0 ) { B( stallStyle ); OB( f, stallMat, a0, a1, d - .09f, d + .05f, z0, z0 + stall ); B( st ); OB( f, PLAIN, a0, a1, d - .1f, d + .09f, z0 + stall, z0 + stall + .05f ); }
	B( st ); float b = z0 + (stall > 0 ? stall + .05f : 0); OB( f, PLAIN, a0, a1, d - p, d + p, z1 - .07f, z1 ); if ( transom > 0 ) OB( f, PLAIN, a0, a1, d - p, d + p, transom - .03f, transom + .03f ); if ( stall <= 0 ) OB( f, PLAIN, a0, a1, d - p, d + p, z0, z0 + .09f );
	for ( int i = 0; i <= n; i++ ) { float a = a0 + (a1 - a0) * i / n; OB( f, PLAIN, MathF.Max( a - p, a0 ), MathF.Min( a + p, a1 ), d - p - .012f, d + p + .012f, b, z1 ); }
	B( "glass" ); OB( f, GLASS, a0, a1, d - .004f, d + .004f, b, z1 );
}
void Rail( Vector3 a, Vector3 b, float h = 1.05f, float gap = .13f, bool mid = false )
{
	Bar( METAL, a + Vector3.Up * h, b + Vector3.Up * h, .045f, .045f ); Bar( METAL, a + Vector3.Up * .1f, b + Vector3.Up * .1f, .03f, .012f ); if ( mid ) Bar( METAL, a + Vector3.Up * h * .55f, b + Vector3.Up * h * .55f, .035f, .012f );
	int n = Math.Max( 1, (int)((b - a).Length / gap) ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, i / (float)n ); bool post = i == 0 || i == n; Bar( METAL, p, p + Vector3.Up * h, post ? .04f : .014f, post ? .04f : .014f ); }
}
void Board( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z, float w, float h, string st, Color ink, params (string s, float dz, float cap)[] lines )
{
	B( st ); OB( f, PLAIN, a - w / 2, a + w / 2, d - .02f, d, z - h / 2, z + h / 2 ); B( "black" ); foreach ( int s in new[] { -1, 1 } ) OB( f, METAL, a + s * w * .4f - .004f, a + s * w * .4f + .004f, d - .014f, d - .006f, z + h / 2, z + h / 2 + .35f ); foreach ( var (s, dz, cap) in lines ) Text( s, At( f, a, d + .008f, z + dz ), f.n, cap, ink );
}
// Lift shafts (tools/lifts.cs): every floor and ceiling between z0 and z1 is left open over them.
var shafts = new List<(float x0, float x1, float y0, float y1, float z0, float z1)> { (-305.13f, -302.87f, -217.95f, -215.9f, 43f, 94.2f), (-252.73f, -250.47f, -211.25f, -209.2f, 43f, 116.9f), (-299.33f, -297.07f, -264.95f, -262.9f, 43f, 68f) };
void Beside( float x0, float x1, float y0, float y1, float z, Action<float, float, float, float> q )
{
	foreach ( var s in shafts )
	{
		if ( x0 > s.x1 - .001f || x1 < s.x0 + .001f || y0 > s.y1 - .001f || y1 < s.y0 + .001f || z < s.z0 || z > s.z1 ) continue;
		if ( y0 < s.y0 ) Beside( x0, x1, y0, s.y0, z, q ); if ( y1 > s.y1 ) Beside( x0, x1, s.y1, y1, z, q ); float c = MathF.Max( y0, s.y0 ), d = MathF.Min( y1, s.y1 ); if ( x0 < s.x0 ) Beside( x0, s.x0, c, d, z, q ); if ( x1 > s.x1 ) Beside( s.x1, x1, c, d, z, q ); return;
	}
	q( x0, x1, y0, y1 );
}
void Top( string m, float x0, float x1, float y0, float y1, float z ) => Beside( x0, x1, y0, y1, z, ( a, b, c, d ) => Quad( m, V3( a, c, z ), V3( b, c, z ), V3( b, d, z ), V3( a, d, z ) ) );
void Under( string m, float x0, float x1, float y0, float y1, float z ) => Beside( x0, x1, y0, y1, z, ( a, b, c, d ) => Quad( m, V3( a, d, z ), V3( b, d, z ), V3( b, c, z ), V3( a, c, z ) ) );
void Holed( Action<float, float, float, float> q, float x0, float x1, float y0, float y1, float hx0, float hx1, float hy0, float hy1 ) { if ( hy0 > y0 ) q( x0, x1, y0, hy0 ); if ( y1 > hy1 ) q( x0, x1, hy1, y1 ); if ( hx0 > x0 ) q( x0, hx0, hy0, hy1 ); if ( x1 > hx1 ) q( hx1, x1, hy0, hy1 ); }
void Skirt( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, string st = "white" ) { B( st ); OB( f, PLAIN, a0, a1, 0, .018f, z, z + .13f ); }
void Coping( Vector2[] path, float z, string st, string mat, float t = .35f, float over = .06f, bool closed = false ) { B( st ); Sweep( mat, new Vector2[] { new( -t - over, z ), new( over, z ), new( over, z + .09f ), new( -t / 2, z + .13f ), new( -t - over, z + .09f ), new( -t - over, z ) }, path, closed ); }
const float DH = 2.845f, HW = .711f;   // rough opening for the door kit

// ---------- shared helpers of this block ----------
// Box with chosen faces only: F outside, K inside, L/R low/high a, T top, B bottom.
void O( (Vector3 o, Vector3 u, Vector3 n) f, string m, float a0, float a1, float d0, float d1, float z0, float z1, string s )
{
	if ( a1 - a0 < .001f || z1 - z0 < .001f && s.IndexOfAny( new[] { 'F', 'K', 'L', 'R' } ) >= 0 ) return;
	foreach ( char c in s ) switch ( c )
	{
		case 'F': FQ( f, m, V3( a0, d1, z0 ), V3( a1, d1, z0 ), V3( a1, d1, z1 ), V3( a0, d1, z1 ) ); break;
		case 'K': FQ( f, m, V3( a1, d0, z0 ), V3( a0, d0, z0 ), V3( a0, d0, z1 ), V3( a1, d0, z1 ) ); break;
		case 'R': FQ( f, m, V3( a1, d1, z0 ), V3( a1, d0, z0 ), V3( a1, d0, z1 ), V3( a1, d1, z1 ) ); break;
		case 'L': FQ( f, m, V3( a0, d0, z0 ), V3( a0, d1, z0 ), V3( a0, d1, z1 ), V3( a0, d0, z1 ) ); break;
		case 'T': FQ( f, m, V3( a0, d1, z1 ), V3( a1, d1, z1 ), V3( a1, d0, z1 ), V3( a0, d0, z1 ) ); break;
		case 'B': FQ( f, m, V3( a0, d0, z0 ), V3( a1, d0, z0 ), V3( a1, d1, z0 ), V3( a0, d1, z0 ) ); break;
	}
}
void Pane( (Vector3 o, Vector3 u, Vector3 n) f, string m, float a0, float a1, float d, float z0, float z1 ) => O( f, m, a0, a1, d - .004f, d + .004f, z0, z1, "FK" );
(Vector3 o, Vector3 u, Vector3 n)[] Sides( float x0, float x1, float y0, float y1 ) => new[] { Fr( x1, y1, 0, 1 ), Fr( x1, y0, 1, 0 ), Fr( x0, y0, 0, -1 ), Fr( x0, y1, -1, 0 ) };   // N E S W
int Hash( float a, float b, float c ) => (int)(MathF.Abs( a * 7.31f + b * 13.7f + c * 5.13f ) * 10) % 10;
// Closed kit door in a 1.42 x 2.845 opening; swing +95 turns it towards +y (yaw 90) or -x (yaw 0).
void DoorC( float x, float y, float z, float yaw, string leaf, string frame, float swing, Color? tint = null )
{
	Put( frame, V3( x, y, z ), yaw, doors, 1, null, true, tint ); var g = Put( leaf, V3( x, y, z ) + Rotation.FromYaw( yaw ).Left * .607f, yaw, doors, 1, null, true, tint );
	foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; Hinge( g, swing );
}
var leavesG = new List<(string style, Vector3 hinge, Vector3 dir, float w, float h, float open, float swing)>();
// Pair of glazed doors, 2.12 m clear, with frame, transom light and head at z1. Width overall 2.3 m.
void Pair( (Vector3 o, Vector3 u, Vector3 n) f, float c, float d, float z0, float z1, string st, float open )
{
	float hd = z0 + 2.45f; B( st ); OB( f, PLAIN, c - 1.15f, c - 1.07f, d - .07f, d + .07f, z0, z1 ); OB( f, PLAIN, c + 1.07f, c + 1.15f, d - .07f, d + .07f, z0, z1 ); OB( f, PLAIN, c - 1.07f, c + 1.07f, d - .06f, d + .06f, hd, hd + .08f );
	if ( z1 - hd > .3f ) { OB( f, PLAIN, c - 1.07f, c + 1.07f, d - .06f, d + .06f, z1 - .08f, z1 ); OB( f, PLAIN, c - .03f, c + .03f, d - .05f, d + .05f, hd + .08f, z1 - .08f ); B( "glass" ); Pane( f, GLASS, c - 1.07f, c + 1.07f, d, hd + .08f, z1 - .08f ); }
	leavesG.Add( (st, At( f, c - 1.06f, d, z0 + .012f ), f.u, 1.045f, hd - z0 - .025f, open, 95) ); leavesG.Add( (st, At( f, c + 1.06f, d, z0 + .012f ), f.u * -1, 1.045f, hd - z0 - .025f, -open, -95) );
}
void Slab( float x0, float x1, float y0, float y1, float z, string mt, string st, string mu, string su, float hx0, float hx1, float hy0, float hy1, float plen )
{
	B( st ); Holed( ( a, b, c, d ) => Top( mt, a, b, c, d, z ), x0, x1, y0, y1, hx0, hx1, hy0, hy1 ); if ( mu != null ) { B( su ); Holed( ( a, b, c, d ) => Under( mu, a, b, c, d, z - plen ), x0, x1, y0, y1, hx0, hx1, hy0, hy1 ); }
	B( "conc" ); FQ( Fr( hx1, hy0, 0, 1 ), CONCR, V3( 0, 0, z - .25f ), V3( hx1 - hx0, 0, z - .25f ), V3( hx1 - hx0, 0, z ), V3( 0, 0, z ) ); Under( CONCR, hx0, hx1, hy0 - 1.35f, hy0, z - .25f );   // thin landing for headroom
}
// One storey of a dog-leg stair, shaft 2.8 wide: up along +y on the west side from ys, back along -y on the east side.
void StairRun( float sx, float ys, float sy1, float z, float H, int n, bool light = true )
{
	int half = n / 2; float r = H / n, run = (half - 1) * .28f, yb = ys + run, zl = z + half * r; const float tr = .28f, w = 1.3f;
	foreach ( var (f, zb) in new[] { (Fr( sx, ys, 0, -1 ), z), (Fr( sx + 2.8f, yb, 0, 1 ), zl) } )
	{
		B( "conc" ); for ( int i = 0; i < half; i++ ) { float d0 = -i * tr, zi = zb + i * r, zt = zi + r; O( f, CONCR, 0, w, d0, d0, zi, zt, "F" ); if ( i < half - 1 ) O( f, CONCR, 0, w, d0 - tr, d0, zt, zt, "T" ); }
		float ze = zb + (half - 1) * r; FQ( f, CONCR, V3( 0, -run, ze - .19f ), V3( w, -run, ze - .19f ), V3( w, 0, zb - .19f ), V3( 0, 0, zb - .19f ) );
		B( "black" ); for ( int i = 0; i < half - 1; i++ ) O( f, METAL, 0, w, -i * tr - .045f, -i * tr + .004f, zb + (i + 1) * r + .003f, zb + (i + 1) * r + .003f, "T" );
		Bar( METAL, At( f, w + .015f, .02f, zb - .02f ), At( f, w + .015f, -run - .02f, ze + .03f ), .03f, .42f ); foreach ( float h in new[] { .45f, .72f, 1.02f } ) Bar( METAL, At( f, w + .015f, 0, zb + r + h ), At( f, w + .015f, -run, ze + r + h ), .035f, .035f );
		foreach ( float t in new[] { 0f, .5f, 1f } ) { var p = At( f, w + .015f, -run * t, zb + (ze - zb) * t ); Bar( METAL, p, p + Vector3.Up * (1.02f + r), .04f, .04f ); }
	}
	B( "conc" ); O( Fr( sx, sy1, 0, -1 ), CONCR, 0, 2.8f, 0, sy1 - yb, zl - .2f, zl - .001f, "FTB" ); if ( light ) { KitPut( "light_wall_ship", V3( sx + 1.4f, sy1, zl + 2.16f ), 0, root, "grey", 1, null, false ); }
}
// ---------- Ironvale's own models (docs/KIT_GUIDE.md). yaw is the way a piece looks; wall pieces stand with their back at x, y ----------
GameObject K( string choices, float x, float y, float z, float yaw, float near = 6, bool solid = true ) => KitAny( choices, V3( x, y, z ), yaw + 90, root, near, solid );
var kit = new Dictionary<string, (string c, float back, float up)>
{
	[CHAIR] = ("chair_office_task chair_office_task:grey chair_office_task:navy", 0, 0), [CHAIR2] = ("chair_visitor_timber:dark chair_visitor_timber:brown", 0, 0), [SOFA] = ("sofa_club:black sofa_tuxedo:charcoal", 0, 0), [ARM] = ("armchair_club armchair_tub:navy", 0, 0), [DLAMP] = ("lamp_desk_bank", 0, 0), [TABLE] = ("table_restaurant_square:dark table_restaurant_square", 0, 0),
	["cabinet_a3"] = ("cabinet_file_lateral:sand cabinet_file_lateral cabinet_file_lateral:teak", .25f, 0), ["coffeetablea"] = ("table_coffee_frame table_coffee_oval", 0, 0), [BENCH] = ("bench_park_cast:old", 0, 0), ["street_bin"] = ("bin_square", 0, 0), [PALLET] = ("pallet_timber pallet_timber:teak", 0, 0), [EXT] = ("extinguisher_wall", .14f, -.8f),
	[S + "industrial/lockers/locker_group_01.vmdl"] = ("locker_row:green", .27f, 0), [S + "street/parking_bollard/parking_bollard.vmdl"] = ("bollard_steel:black", 0, 0),
};
GameObject Sub( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Rotation? rot = null, bool solid = true ) { if ( !kit.TryGetValue( id, out var k ) ) return Put( id, at, yaw, parent, scale, rot, solid ); return KitAny( k.c, at - Rotation.FromYaw( yaw ).Forward * k.back + Vector3.Up * k.up, yaw + 90, parent, 5, solid ); }
float Deck( GameObject desk ) => desk.Name switch { "desk_timber_clerk" => .761f, "desk_executive" => .773f, _ => .741f };
void Lights( float x0, float x1, float y0, float y1, float z, int nx, int ny, float w, float h, Func<float, float, bool> skip )
{	// fittings where people walk; on closed upper floors the panels stay part of the ceiling
	for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ )
	{
		float x = x0 + (x1 - x0) * (i + .5f) / nx, y = y0 + (y1 - y0) * (j + .5f) / ny; if ( skip( x, y ) ) continue;
		if ( z < 52.9f ) { KitPut( w > .8f ? "light_panel" : "light_flush", V3( x, y, z ), 0, root, w > .8f ? null : "steel", 1, null, false ); continue; }
		B( "alu" ); Under( PLAIN, x - w / 2 - .05f, x + w / 2 + .05f, y - h / 2 - .05f, y + h / 2 + .05f, z - .008f ); B( "emit" ); Under( EMIT, x - w / 2, x + w / 2, y - h / 2, y + h / 2, z - .016f );
	}
}
void Column( string m, string st, float x, float y, float r, float z0, float z1 ) { B( st ); O( Fr( x - r, y - r, 0, -1 ), m, 0, 2 * r, -2 * r, 0, z0, z1, "FKLR" ); }
void Flat( Vector3 p, float yaw, bool keys = true ) => KitAny( keys ? "monitor_flat monitor_flat:on monitor_flat:white" : "monitor_screen monitor_screen:on", p, yaw + 90, root, 4, false );
void Work( float x, float y, float z, float yaw, bool lamp = false )
{	// desk with the sitter on the yaw side
	var q = Rotation.FromYaw( yaw ).Forward; var r = Rotation.FromYaw( yaw ).Left; var p = V3( x, y, z ); int h = Hash( x, y, z ); float t = Deck( K( "desk_open_modern desk_open_modern:pale desk_open_modern:teak", x, y, z, yaw ) );
	KitAny( "chair_office_task chair_office_task:grey chair_office_task:green chair_office_task:navy", p + q * (.70f + h * .02f), yaw + 270 + (h - 5) * 7, root, 4 ); Flat( p - q * .02f + r * .22f + Vector3.Up * t, yaw + (h - 4) * 2 );
	if ( h % 3 != 0 ) KitAny( h % 2 == 0 ? "desk_papers desk_papers:navy desk_papers:teak" : "telephone_desk telephone_desk:grey laptop", p - r * .42f + Vector3.Up * t, yaw + 90 + h, root, 5, false );
}

const float F = 43.15f; var warm = new Color( 1f, .86f, .65f ); var cool = new Color( 1f, .96f, .9f );

// ================= A: Ironvale National Bank, 1931. Bays of 3.6 m; tiers of 7, 5, 3 and 1 bays =================
{
	const float x0 = -319.5f, x1 = -289.5f, y0 = -229, y1 = -199, M = 47.55f, L2 = 51.95f, H = 3.6f, T1 = 62.75f, T2 = 84.35f, T3 = 95.15f, T4 = 101.75f, W = .6f;
	const float cx0 = -308.7f, cx1 = -300.3f, cy0 = -218.2f, cy1 = -209.8f, sx = -308.45f, ys = -216.6f, sn = -211.15f, dc = 1.65f;
	void BlindM( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z0, float z1 ) { var p = At( f, a0, 0, z0 ); float[] drop = { 0, .3f, 0, .55f, 0, 0, .95f, .25f, .62f, 0 }; float k = drop[Hash( p.x, p.y, p.z )]; if ( k > 0 ) { B( "blind" ); Pane( f, PLAIN, a0, a1, d, z1 - (z1 - z0) * k, z1 ); } }
	// one face of one office tier: continuous piers with ribs, recessed windows, relief spandrels
	void Tier( (Vector3 o, Vector3 u, Vector3 n) f, int nb, float z0, int fl, bool door )
	{
		float L = 4.8f + 3.6f * nb, zt = z0 + fl * H; const float win = 2.3f;
		for ( int p = 0; p <= nb; p++ )
		{
			float a0 = p == 0 ? 0 : 3.05f + 3.6f * (p - 1) + win, a1 = p == nb ? L : 3.05f + 3.6f * p; B( "lime" ); O( f, STONE, a0, a1, 0, 0, z0, zt, "F" ); if ( p > 0 ) O( f, STONE, a0, a1, -.4f, 0, z0, zt, "L" ); if ( p < nb ) O( f, STONE, a0, a1, -.4f, 0, z0, zt, "R" );
			foreach ( float c in p == 0 ? new[] { .75f, 2.15f } : p == nb ? new[] { L - 2.15f, L - .75f } : new[] { (a0 + a1) / 2 } ) { O( f, STONE, c - .3f, c + .3f, 0, .16f, z0, zt, "FLR" ); O( f, STONE, c - .13f, c + .13f, .16f, .26f, z0, zt, "FLR" ); }
			B( "wall" ); O( f, PLASTER, a0, a1, -W, -.4f, z0, zt, (p > 0 ? "L" : "") + (p < nb ? "R" : "") + "K" );
		}
		for ( int b = 0; b < nb; b++ ) for ( int k = 0; k < fl; k++ )
		{
			float a0 = 3.05f + 3.6f * b, a1 = a0 + win, c = (a0 + a1) / 2, z = z0 + k * H, zs = z + .85f, zh = z + 3.05f; bool dr = door && k == 0 && b == nb / 2;
			if ( dr ) { Pair( f, c, -.36f, z + .02f, zh, "bronze", 0 ); zs = z + .02f; B( "limetrim" ); O( f, PLAIN, a0, a1, -W, 0, z - .1f, z + .02f, "T" ); }
			else
			{
				if ( k == 0 ) { B( "limetrim" ); O( f, PLAIN, a0, a1, -.42f, 0, z - .1f, z + .012f, "T" ); } B( "spandrel" ); O( f, PLAIN, a0, a1, -.3f, -.24f, k == 0 ? z : z - H + 3.05f, zs - .12f, "F" ); float zb = k == 0 ? z + .1f : z - H + 3.2f, zc = zs - .24f;
				if ( k == 0 || k == fl - 1 && b % 2 == nb / 2 % 2 ) { for ( int q = 0; q < 3; q++ ) { float g0 = a0 + .1f + q * .7f; var A = V3( g0, -.24f, zb ); var C = V3( g0 + .7f, -.24f, zb ); var D = V3( g0 + .35f, -.24f, zc ); var E = V3( g0 + .35f, -.08f, zb + (zc - zb) * .35f ); FQ( f, PLAIN, A, C, E ); FQ( f, PLAIN, C, D, E ); FQ( f, PLAIN, D, A, E ); } }
				else foreach ( float g in new[] { -.7f, 0f, .7f } ) O( f, PLAIN, c + g - .11f, c + g + .11f, -.24f, -.15f, zb, zc, "FLRT" );
				B( "limetrim" ); O( f, PLAIN, a0, a1, -.4f, -.1f, zs - .12f, zs, "FTB" ); B( "wall" ); O( f, PLASTER, a0, a1, -W, -.4f, z, zs, "KT" );
				B( "bronze" ); O( f, PLAIN, a0, a0 + .07f, -.42f, -.32f, zs, zh, "FRK" ); O( f, PLAIN, a1 - .07f, a1, -.42f, -.32f, zs, zh, "FLK" ); O( f, PLAIN, a0, a1, -.42f, -.31f, zs, zs + .08f, "FTK" ); O( f, PLAIN, a0, a1, -.42f, -.31f, zh - .08f, zh, "FBK" );
				foreach ( float g in new[] { -.38f, .38f } ) O( f, PLAIN, c + g - .03f, c + g + .03f, -.41f, -.31f, zs, zh, "FLRK" ); O( f, PLAIN, a0, a1, -.4f, -.33f, zs + .52f, zs + .57f, "FTBK" ); B( "glass" ); Pane( f, GLASS, a0 + .05f, a1 - .05f, -.365f, zs + .05f, zh - .05f ); BlindM( f, a0 + .03f, a1 - .03f, -.45f, zs, zh );
			}
			B( "limetrim" ); O( f, PLAIN, a0, a1, -.4f, -.24f, zh, zh + .1f, "FB" ); if ( k == fl - 1 ) { B( "spandrel" ); O( f, PLAIN, a0, a1, -.3f, -.26f, zh + .1f, z + H, "F" ); }
			B( "wall" ); O( f, PLASTER, a0, a1, -W, -.4f, zh, z + H, "KB" );
		}
		// parapet with stepped finials over the piers
		B( "lime" ); O( f, STONE, 0, L, -.4f, 0, zt, zt + 1.15f, "FK" ); B( "limetrim" ); O( f, PLAIN, 0, L, -.46f, .05f, zt + 1.15f, zt + 1.27f, "FKTB" ); O( f, PLAIN, 0, L, 0, .06f, zt + .02f, zt + .14f, "FTB" );
		for ( int p = 0; p <= nb; p++ ) foreach ( float c in p == 0 ? new[] { .75f, 2.15f } : p == nb ? new[] { L - 2.15f, L - .75f } : new[] { 2.4f + 3.6f * p } ) { bool main = p > 0 && p < nb; float hh = main ? 1.9f : 2.3f; B( "lime" ); O( f, STONE, c - .3f, c + .3f, -.45f, .16f, zt, zt + hh, "FKLRT" ); O( f, STONE, c - .13f, c + .13f, .16f, .26f, zt, zt + hh - .3f, "FLRT" ); B( "limetrim" ); O( f, PLAIN, c - .17f, c + .17f, -.3f, .1f, zt + hh, zt + hh + .35f, "FKLRT" ); }
	}
	int ti = 0; foreach ( var (inset, nb, z0, fl) in new[] { (0f, 7, L2, 3), (3.6f, 5, T1, 6), (7.2f, 3, T2, 3) } )
	{
		bld = "AF" + ti++; int si = 0; foreach ( var f in Sides( x0 + inset, x1 - inset, y0 + inset, y1 - inset ) ) Tier( f, nb, z0, fl, inset > 0 && si++ == 2 );
	}
	// ---------- storeys above the hall ----------
	for ( int k = 0; k < 12; k++ )
	{
		bld = "AI" + k / 3; float z = L2 + k * H, i = (k < 3 ? 0 : k < 9 ? 3.6f : 7.2f) + .5f, zc = z + H - .5f; bool top = k == 2 || k == 8 || k == 11; float bi = top ? i : i;
		Slab( x0 + i, x1 - i, y0 + i, y1 - i, z, k % 3 == 1 ? HERR : CONCR, k % 3 == 1 ? "base" : "conc", null, "white", sx, sx + 2.8f, ys, sn, .5f ); B( "white" ); Holed( ( a, b, c, d ) => Under( SMOOTH, a, b, c, d, zc ), x0 + i, x1 - i, y0 + i, y1 - i, sx, sx + 2.8f, ys - 1.35f, sn );
		Lights( x0 + i, x1 - i, y0 + i, y1 - i, zc, k < 3 ? 7 : k < 9 ? 5 : 3, k < 3 ? 7 : k < 9 ? 5 : 3, .9f, .9f, ( x, y ) => x > cx0 - .6f && x < cx1 + .6f && y > cy0 - .6f && y < cy1 + .6f );
	}
	foreach ( var (inset, zt) in new[] { (0f, T1), (3.6f, T2), (7.2f, T3) } ) { bld = "AF" + (inset == 0 ? 0 : inset < 4 ? 1 : 2); B( "band" ); float q = inset + 3.6f; Holed( ( a, b, c, d ) => Top( PAVER, a, b, c, d, zt ), x0 + inset + .3f, x1 - inset - .3f, y0 + inset + .3f, y1 - inset - .3f, x0 + q + .1f, x1 - q - .1f, y0 + q + .1f, y1 - q - .1f ); }
	// columns carrying the set-back tiers
	bld = "AI0"; foreach ( var (ix, iy) in new[] { (6f, 6f), (13.2f, 4.4f), (16.8f, 4.4f), (24f, 6f), (6f, 13.2f), (24f, 13.2f), (6f, 24f), (24f, 24f), (13.2f, 25.6f), (16.8f, 25.6f) } ) Column( PLASTER, "wall", x0 + ix, y0 + iy, .32f, L2, T1 - .5f );
	// ---------- core and stair, street to crown ----------
	bld = "AC"; foreach ( var (z0, z1, m, st) in new[] { (F, L2, PANEL, "marble"), (L2, T3, PLASTER, "core") } )
	{
		B( st ); O( Fr( cx1, cy1, 0, 1 ), m, 0, 8.4f, 0, 0, z0, z1, "F" ); O( Fr( cx1, cy0, 1, 0 ), m, 0, 8.4f, 0, 0, z0, z1, "F" ); O( Fr( cx0, cy1, -1, 0 ), m, 0, 8.4f, 0, 0, z0, z1, "F" );
	}
	B( "core" ); foreach ( var (f, l) in new[] { (Fr( sx, sn, 0, -1 ), 2.8f), (Fr( sx, cy0 + .25f, 1, 0 ), 6.8f), (Fr( sx + 2.8f, sn, -1, 0 ), 6.8f) } ) O( f, PLASTER, 0, l, 0, 0, F, T3, "F" );
	var lev = new List<(float z, float h, int n)> { (F, 4.4f, 26), (M, 4.4f, 26) }; for ( int k = 0; k < 12; k++ ) lev.Add( (L2 + k * H, H, 22) );
	var sf = Fr( cx0, cy0, 0, -1 ); int li = 0; foreach ( var (z, h, n) in lev )
	{
		StairRun( sx, ys, sn, z, h, n, z < 90 ); Wall( sf, 8.4f, z, z + h, .25f, li == 0 ? PANEL : PLASTER, PLASTER, li == 0 ? "marble" : "core", "core", (dc - HW, dc + HW, z, z + DH), (4.1f, 5.3f, z, z + 2.2f), (6.3f, 7.5f, z, z + 2.2f) ); DoorC( cx0 + dc, cy0 + .125f, z, 90, MDOOR, MFRAME, -95, new Color( .55f, .5f, .45f ) );
		Text( li == 0 ? "G" : li == 1 ? "M" : (li + 1).ToString(), At( sf, 3.05f, .02f, z + 1.75f ), sf.n, .32f, new Color( .3f, .2f, .1f ), "Georgia" ); li++;
	}
		// ---------- crown: lantern room, stepped top, spire ----------
	bld = "AF3"; { int si = 0; foreach ( var f in Sides( cx0, cx1, cy0, cy1 ) )
	{
		bool door = si++ == 2; Wall( f, 8.4f, T3, T4, .25f, STONE, PLASTER, "lime", "wall", (2.4f, 6f, T3 + (door ? .02f : .9f), T3 + 5.2f) ); B( "lime" ); foreach ( float c in new[] { .5f, 1.75f, 6.65f, 7.9f } ) { O( f, STONE, c - .3f, c + .3f, 0, .3f, T3, T4 + .5f, "FLRTK" ); O( f, STONE, c - .13f, c + .13f, .3f, .42f, T3, T4 - .5f, "FLRT" ); }
		if ( door ) { Pair( f, 4.2f, -.12f, T3 + .02f, T3 + 5.2f, "bronze", 0 ); B( "glass" ); foreach ( var (a, b) in new[] { (2.4f, 3.05f), (5.35f, 6f) } ) Pane( f, GLASS, a, b, -.12f, T3 + .02f, T3 + 5.2f ); } else { B( "glass" ); Pane( f, GLASS, 2.4f, 6, -.12f, T3 + .9f, T3 + 5.2f ); }
		B( "bronze" ); for ( float a = 2.4f; a < 6.1f; a += .6f ) if ( !door || a < 2.9f || a > 5.5f ) O( f, PLAIN, a - .035f, a + .035f, -.18f, .08f, T3 + .02f, T3 + 5.2f, "FLRK" ); foreach ( float g in new[] { .5f, .68f } ) O( f, PLAIN, 2.4f, 6, -.16f, -.02f, T3 + 5.2f * g, T3 + 5.2f * g + .08f, "FTBK" );
		B( "copper" ); for ( int q = 0; q < 6; q++ ) O( f, METAL, 2.45f + q * .6f, 2.95f + q * .6f, 0, .12f, T3 + 5.35f, T4 - .15f, "FLRTB" );
	} }
	B( "conc" ); Holed( ( a, b, c, d ) => Top( CONCR, a, b, c, d, T3 ), cx0 + .1f, cx1 - .1f, cy0 + .02f, cy1 - .1f, sx, sx + 2.8f, ys, sn ); B( "white" ); Under( SMOOTH, cx0 + .1f, cx1 - .1f, cy0 + .1f, cy1 - .1f, T4 - .3f ); B( "black" ); Rail( V3( sx + 2.85f, ys, T3 ), V3( sx + 2.85f, sn, T3 ), 1.05f, .4f, true ); Rail( V3( sx, ys - .03f, T3 ), V3( sx + 1.35f, ys - .03f, T3 ), 1.05f, .4f, true );
	{
		float mx = (cx0 + cx1) / 2, myy = (cy0 + cy1) / 2, z = T4; foreach ( var (h, r, st) in new[] { (.7f, 4.35f, "limetrim"), (1.2f, 3.6f, "lime"), (1.2f, 2.8f, "lime"), (1.3f, 2.0f, "copper"), (1.4f, 1.35f, "copper") } )
		{
			foreach ( var f in Sides( mx - r, mx + r, myy - r, myy + r ) ) { B( st ); O( f, st == "copper" ? METAL : STONE, 0, 2 * r, 0, 0, z, z + h, "F" ); if ( st == "lime" ) foreach ( float g in new[] { .2f, .5f, .8f } ) O( f, STONE, 2 * r * g - .22f, 2 * r * g + .22f, 0, .2f, z, z + h + .35f, "FLRTK" ); if ( st == "copper" ) for ( float a = .3f; a < 2 * r; a += .45f ) O( f, METAL, a - .04f, a + .04f, 0, .07f, z, z + h, "FLR" ); }
			B( st == "limetrim" ? "limetrim" : st ); Top( st == "copper" ? METAL : PLAIN, mx - r, mx + r, myy - r, myy + r, z + h ); if ( st == "limetrim" ) Under( PLAIN, mx - r, mx + r, myy - r, myy + r, z ); z += h;
		}
		B( "gold" ); Lathe( METAL, V3( mx, myy, z ), 8, (.9f, 0), (.9f, .3f), (.55f, .5f), (.5f, 1.6f), (.7f, 1.7f), (.35f, 2.0f), (.2f, 4.5f), (.28f, 4.6f), (.12f, 4.8f), (.03f, 9f) ); B( "red" ); Lathe( EMIT, V3( mx, myy, z + 9 ), 8, (.03f, 0), (.09f, .06f), (.03f, .16f) );
	}
	// ---------- banking hall storey, outside ----------
	bld = "AH"; const float hz = 50.55f; // head of the tall windows
	void Hall( (Vector3 o, Vector3 u, Vector3 n) f, string types )
	{	// t tall window, u upper window only, b both a low and an upper window, d service door + upper, e side entrance, p main portal
		const float win = 2.3f; float L = 30;
		for ( int p = 0; p <= 7; p++ )
		{
			float a0 = p == 0 ? 0 : 3.05f + 3.6f * (p - 1) + win, a1 = p == 7 ? L : 3.05f + 3.6f * p; B( "lime" ); O( f, STONE, a0, a1, 0, 0, F - .5f, L2, "F" ); if ( p > 0 ) O( f, STONE, a0, a1, -.45f, 0, F, hz, "L" ); if ( p < 7 ) O( f, STONE, a0, a1, -.45f, 0, F, hz, "R" ); B( "marble" ); O( f, PLASTER, a0, a1, -W, -.45f, F, L2 - .4f, "K" + (p > 0 ? "L" : "") + (p < 7 ? "R" : "") );
			B( "granite" ); O( f, GRANITE, a0, a1, 0, .14f, F - .5f, F + 1.15f, "FLRT" ); B( "lime" ); foreach ( float c in p == 0 ? new[] { .75f, 2.15f } : p == 7 ? new[] { L - 2.15f, L - .75f } : new[] { (a0 + a1) / 2 } ) { O( f, STONE, c - .3f, c + .3f, 0, .12f, F + 1.15f, L2 - .6f, "FLR" ); B( "limetrim" ); O( f, PLAIN, c - .38f, c + .38f, 0, .22f, L2 - 1.35f, L2 - .6f, "FLRB" ); for ( int q = 0; q < 3; q++ ) O( f, PLAIN, c - .26f + q * .2f, c - .14f + q * .2f, .22f, .27f, L2 - 1.25f, L2 - .7f, "FLRB" ); B( "lime" ); }
		}
		for ( int b = 0; b < 7; b++ )
		{
			float a0 = 3.05f + 3.6f * b, a1 = a0 + win, c = (a0 + a1) / 2; char t = types[b]; void Solid( float z0, float z1 ) { B( "lime" ); O( f, STONE, a0, a1, -.3f, -.12f, z0, z1, "FTB" ); B( "marble" ); O( f, PLASTER, a0, a1, -W, -.4f, z0, z1, "KTB" ); }
			void Lite( float z0, float z1, int cols, int rows )
			{
				B( "limetrim" ); O( f, PLAIN, a0 - .06f, a1 + .06f, -.45f, .06f, z0 - .14f, z0, "FTBLR" ); B( "bronze" ); O( f, PLAIN, a0, a0 + .1f, -.5f, -.34f, z0, z1, "FRK" ); O( f, PLAIN, a1 - .1f, a1, -.5f, -.34f, z0, z1, "FLK" ); O( f, PLAIN, a0, a1, -.5f, -.33f, z0, z0 + .12f, "FTK" ); O( f, PLAIN, a0, a1, -.5f, -.33f, z1 - .12f, z1, "FBK" );
				for ( int i = 1; i < cols; i++ ) { float a = a0 + win * i / cols; O( f, PLAIN, a - .035f, a + .035f, -.48f, -.32f, z0, z1, "FLRK" ); } for ( int j = 1; j < rows; j++ ) { float z = z0 + (z1 - z0) * j / rows; O( f, PLAIN, a0, a1, -.46f, -.35f, z - .03f, z + .03f, "FTBK" ); } B( "glass" ); Pane( f, GLASS, a0 + .05f, a1 - .05f, -.4f, z0 + .05f, z1 - .05f );
			}
			float up = M + .95f;
			if ( t == 't' ) { Solid( F - .5f, F + 1.4f ); Lite( F + 1.4f, hz, 3, 6 ); B( "spandrel" ); O( f, PLAIN, a0, a1, -.36f, -.26f, F + 4.1f, F + 4.75f, "FTBK" ); B( "gold" ); for ( int q = 0; q < 5; q++ ) O( f, METAL, a0 + .16f + q * .42f, a0 + .46f + q * .42f, -.26f, -.2f, F + 4.2f, F + 4.65f, "FLRTB" ); }
			if ( t == 'u' ) { Solid( F - .5f, up ); Lite( up, hz, 3, 2 ); } if ( t == 'b' ) { Solid( F - .5f, F + 1.3f ); Lite( F + 1.3f, F + 3.3f, 3, 2 ); Solid( F + 3.3f, up ); Lite( up, hz, 3, 2 ); }
			if ( t == 'd' ) { Solid( F + DH, up ); Lite( up, hz, 3, 2 ); B( "lime" ); foreach ( var (p, q, s) in new[] { (a0, c - HW, "R"), (c + HW, a1, "L") } ) { O( f, STONE, p, q, -W, -.12f, F - .5f, F + DH, "FK" + s ); } var w = At( f, c, -.35f, F ); DoorC( w.x, w.y, F, MathF.Abs( f.n.y ) > .5f ? 90 : 0, "metaldoor04a", MFRAME, 95, new Color( .3f, .24f, .18f ) ); }
			if ( t == 'e' || t == 'p' ) { Pair( f, c, -.4f, F + .01f, F + 3.2f, "bronze", t == 'p' && b == 3 || t == 'e' ? 100 : 0 ); B( "spandrel" ); O( f, PLAIN, a0, a1, -.5f, -.2f, F + 3.2f, F + 3.9f, "FTBK" ); B( "gold" ); for ( int q = 0; q < 5; q++ ) O( f, METAL, a0 + .16f + q * .42f, a0 + .46f + q * .42f, -.2f, -.13f, F + 3.3f, F + 3.8f, "FLRTB" ); Lite( F + 4.0f, hz, 3, 4 ); B( "granite" ); O( f, GRANITE, a0, a1, -W, .14f, F - .3f, F + .012f, "FT" ); }
			B( "limetrim" ); O( f, PLAIN, a0, a1, -.45f, -.05f, hz, hz + .2f, "FB" ); B( "lime" ); O( f, STONE, a0, a1, -.4f, 0, hz + .2f, L2, "FB" ); B( "marble" ); O( f, PLASTER, a0, a1, -W, -.4f, hz, L2 - .4f, "KB" );
		}
	}
	var sd = Sides( x0, x1, y0, y1 ); Hall( sd[0], "ttppptt" ); Hall( sd[1], "beutett".Replace( "u", "t" ) ); Hall( sd[2], "uudbbbb".Replace( "d", "d" ) ); Hall( sd[3], "tttttuu" );
	var ring = new Vector2[] { new( x0, y0 ), new( x1, y0 ), new( x1, y1 ), new( x0, y1 ) }; B( "limetrim" ); Sweep( PLAIN, new Vector2[] { new( 0, L2 - .62f ), new( .3f, L2 - .6f ), new( .3f, L2 - .4f ), new( .42f, L2 - .3f ), new( .42f, L2 - .12f ), new( 0, L2 + .02f ) }, ring, true ); Sweep( PLAIN, new Vector2[] { new( .0f, L2 + .02f ), new( .2f, L2 + .02f ), new( .2f, L2 + .22f ), new( 0, L2 + .26f ) }, ring, true );
	// main portal: projecting stepped frame with the name over three pairs of doors
	{
		var f = sd[0]; const float p0 = 9.2f, p1 = 20.8f; foreach ( var (k, dp, zt) in new[] { (0f, .55f, 51.0f), (.45f, .8f, 50.6f) } ) { foreach ( var (a, b) in new[] { (p0 + k, p0 + 1.25f - k * .4f), (p1 - 1.25f + k * .4f, p1 - k) } ) { B( "granite" ); O( f, GRANITE, a, b, 0, dp + .06f, F - .5f, F + 1.15f, "FLRT" ); B( "lime" ); O( f, STONE, a, b, 0, dp, F + 1.15f, zt, "FLRT" ); } }
		B( "lime" ); O( f, STONE, p0, p1, 0, .55f, hz + .1f, 52.3f, "FLRTB" ); B( "limetrim" ); O( f, PLAIN, p0 - .15f, p1 + .15f, 0, .75f, 52.3f, 52.55f, "FLRTB" ); O( f, PLAIN, p0 + 2.2f, p1 - 2.2f, -.1f, .6f, 52.55f, 53.3f, "FLRTK" ); O( f, PLAIN, p0 + 4f, p1 - 4f, -.1f, .66f, 53.3f, 53.9f, "FLRTK" ); B( "gold" ); O( f, METAL, p0 + .5f, p1 - .5f, .55f, .58f, hz + .2f, hz + .26f, "FTB" ); O( f, METAL, p0 + .5f, p1 - .5f, .55f, .58f, 52.05f, 52.11f, "FTB" );
		Text( "IRONVALE NATIONAL BANK", At( f, 15, .59f, 51.4f ), f.n, .5f, new Color( .30f, .20f, .09f ), "Georgia" ); Text( "1931", At( f, 15, .69f, 53.55f ), f.n, .32f, new Color( .30f, .20f, .09f ), "Georgia" ); KitPut( "clock_facade", At( f, 15, -.3f, 49.05f ), MathF.Atan2( f.n.y, f.n.x ) * 180 / MathF.PI + 90, root, null, 1.25f, null, false );
		foreach ( float a in new[] { 12.7f + .55f, 16.3f + .45f } ) KitPut( "light_wall_lantern", At( f, a, 0, F + 3.2f ), MathF.Atan2( f.n.y, f.n.x ) * 180 / MathF.PI + 90, root, "bronze", 1.8f, null, false );
		B( "limetrim" ); O( sd[3], PLAIN, 9.2f, 20.8f, 0, .27f, L2 - 1.42f, L2 - .56f, "FKTBLR" ); O( sd[1], PLAIN, 4.6f, 11f, 0, .27f, L2 - 1.24f, L2 - .56f, "FKTBLR" );   // name stones
		Text( "IRONVALE NATIONAL BANK", At( sd[3], 15, .3f, L2 - .98f ), sd[3].n, .5f, new Color( .30f, .20f, .09f ), "Georgia" ); Text( "NATIONAL BANK BUILDING  OFFICES", At( sd[1], 4.2f + 3.6f, .3f, L2 - 1.0f ), sd[1].n, .2f, new Color( .30f, .20f, .09f ), "Georgia" );
	}
	// ---------- banking hall, inside ----------
	bld = "AG"; B( "base" ); Top( CHECK, x0 + .4f, x1 - .4f, y0 + .4f, y1 - .4f, F ); B( "white" ); Holed( ( a, b, c, d ) => Under( SMOOTH, a, b, c, d, L2 - .4f ), x0 + .4f, x1 - .4f, y0 + .4f, y1 - .4f, sx, sx + 2.8f, cy0 + .25f, sn );
	B( "marble" ); foreach ( float a in new[] { 6f, 9.6f, 13.2f, 16.8f, 20.4f, 24f } ) foreach ( var (p, q) in a > 11 && a < 19 ? new[] { (0f, 10.3f), (18.7f, 29f) } : new[] { (0f, 29f) } ) O( Fr( x0 + a - .3f, y0 + .5f, 1, 0 ), PLASTER, p, q, 0, .6f, L2 - .95f, L2 - .4f, "FKB" ); foreach ( float b in new[] { 13.2f, 20.4f, 24f, 26.6f } ) foreach ( var (p, q) in b < 14 ? new[] { (0f, 10.3f), (18.7f, 29f) } : new[] { (0f, 29f) } ) O( Fr( x0 + .5f, y0 + b, 0, -1 ), PLASTER, p, q, -.3f, .3f, L2 - .85f, L2 - .4f, "FKB" );
	B( "gold" ); foreach ( float b in new[] { 13.2f, 20.4f, 24f, 26.6f } ) foreach ( float s in new[] { -.3f, .3f } ) foreach ( var (p, q) in b < 14 ? new[] { (0f, 10.3f), (18.7f, 29f) } : new[] { (0f, 29f) } ) O( Fr( x0 + .5f, y0 + b + s, 0, -1 ), METAL, p, q, -.012f, .012f, L2 - .87f, L2 - .8f, "FKB" );
	foreach ( var (a, b) in new[] { (6f, 24f), (9.6f, 24f), (20.4f, 24f), (24f, 24f), (6f, 16.8f), (24f, 16.8f) } )
	{
		var p = V3( x0 + a, y0 + b, F ); var f = Fr( p.x, p.y, 0, -1 ); bool low = b < 12; B( "granite" ); O( f, GRANITE, -.62f, .62f, -.62f, .62f, F, F + .35f, "FKLRT" ); B( "marble" ); Lathe( PLASTER, p, 14, (.58f, .35f), (.52f, .5f), (.46f, .55f), (.42f, 7.2f) ); B( "gold" ); Lathe( METAL, p, 14, (.46f, 7.15f), (.5f, 7.22f), (.44f, 7.34f) ); B( "marble" ); O( f, PLASTER, -.55f, .55f, -.55f, .55f, F + 7.34f, F + 7.62f, "FKLRB" ); O( f, PLASTER, -.68f, .68f, -.68f, .68f, F + 7.62f, L2 - .85f, "FKLRB" );
	}
	// deco pendants
	foreach ( var (a, b, on) in new[] { (15f, 24.4f, true), (3.4f, 18.6f, true), (26.6f, 18.6f, true), (7.8f, 26.6f, false), (22.2f, 26.6f, false) } )
	{
		var p = V3( x0 + a, y0 + b, F + 4.9f ); KitPut( "light_bowl_l", p.WithZ( L2 - .4f ), 0, root, "bronze", 1.6f, null, false ); if ( on ) Lamp( p + Vector3.Up * .1f, 15, warm * 2.6f, root );
	}
	// core front: clock, name and two writing desks; brass directory
	var cn = Fr( cx1, cy1, 0, 1 ); B( "granite" ); O( cn, GRANITE, 0, 8.4f, 0, .06f, F, F + 1.1f, "FTLR" ); B( "gold" ); O( cn, METAL, 0, 8.4f, 0, .08f, F + 1.1f, F + 1.16f, "FTLR" ); foreach ( float a in new[] { .5f, 1.1f, 7.3f, 7.9f } ) O( cn, METAL, a - .05f, a + .05f, 0, .05f, F + 1.16f, L2 - .95f, "FLR" ); B( "granite" ); O( cn, GRANITE, 1.7f, 6.7f, 0, .08f, F + 2.2f, F + 5.9f, "FTBLR" ); B( "gold" ); O( cn, METAL, 1.6f, 6.8f, 0, .1f, F + 5.9f, F + 6.02f, "FTBLR" ); O( cn, METAL, 1.6f, 6.8f, 0, .1f, F + 2.08f, F + 2.2f, "FTBLR" );
	for ( int q = 0; q < 13; q++ ) { float t0 = MathF.PI * q / 13 + .06f, t1 = MathF.PI * (q + 1) / 13 - .06f, r = 1.95f + (q % 2) * .35f; FQ( cn, METAL, V3( 4.2f + .75f * MathF.Cos( t0 ), .1f, F + 3.45f + .75f * MathF.Sin( t0 ) ), V3( 4.2f + r * MathF.Cos( t0 ), .1f, F + 3.45f + r * MathF.Sin( t0 ) ), V3( 4.2f + r * MathF.Cos( t1 ), .1f, F + 3.45f + r * MathF.Sin( t1 ) ), V3( 4.2f + .75f * MathF.Cos( t1 ), .1f, F + 3.45f + .75f * MathF.Sin( t1 ) ) ); }
	KitPut( "clock_facade", At( cn, 4.2f, .1f, F + 3.5f ), MathF.Atan2( cn.n.y, cn.n.x ) * 180 / MathF.PI + 90, root, null, .8f, null, false ); Text( "INDUSTRY   THRIFT   HONOR", At( cn, 4.2f, .1f, F + 2.55f ), cn.n, .2f, new Color( .85f, .62f, .25f ), "Georgia" );
	foreach ( float x in new[] { -307.2f, -301.8f } ) K( "desk_bank_writing", x, -206.4f, F, 90 );
	// teller line facing east
	{
		var f = Fr( -314.2f, -215.2f, 1, 0 ); const float L = 14.5f; B( "granite" ); O( f, GRANITE, 0, L, -.62f, 0, F, F + .16f, "FKLR" ); O( f, GRANITE, -.03f, L + .03f, -.75f, .12f, F + 1.08f, F + 1.14f, "FKLRTB" ); B( "marble" ); O( f, PANEL, 0, L, -.6f, .03f, F + .16f, F + 1.08f, "FKLR" ); B( "gold" ); O( f, METAL, 0, L, .03f, .05f, F + .9f, F + .95f, "FTB" ); O( f, METAL, 0, L, .03f, .05f, F + .22f, F + .26f, "FTB" );
		for ( int i = 0; i <= 8; i++ ) { float a = i * L / 8; B( "marble" ); O( f, PLASTER, MathF.Max( a - .17f, 0 ), MathF.Min( a + .17f, L ), -.32f, .06f, F + 1.14f, F + 2.75f, "FKLR" ); if ( i == 8 ) break; float m0 = a + .17f, m1 = a + L / 8 - .17f; B( "gold" ); for ( float g = m0 + .1f; g < m1; g += .15f ) if ( MathF.Abs( g - (m0 + m1) / 2 ) > .33f ) O( f, METAL, g - .008f, g + .008f, -.12f, -.1f, F + 1.14f, F + 2.3f, "FKLR" ); O( f, METAL, m0, m1, -.13f, -.09f, F + 2.3f, F + 2.36f, "FKTB" ); foreach ( int s in new[] { -1, 1 } ) O( f, METAL, (m0 + m1) / 2 + s * .33f - .02f, (m0 + m1) / 2 + s * .33f + .02f, -.13f, -.09f, F + 1.14f, F + 2.3f, "FKLR" ); B( "bronze" ); O( f, METAL, (m0 + m1) / 2 - .17f, (m0 + m1) / 2 + .17f, .05f, .08f, F + 2.42f, F + 2.76f, "FKLRB" ); Text( (i + 1).ToString(), At( f, (m0 + m1) / 2, .09f, F + 2.58f ), f.n, .16f, new Color( .85f, .62f, .25f ), "Georgia" ); if ( i % 2 == 0 ) { var p = At( f, (m0 + m1) / 2, -1.15f, F ); K( "stool_back stool_back:teal", p.x, p.y, p.z, 10 ); K( "monitor_screen", At( f, m0 + .25f, -.50f, 0 ).x, At( f, m0 + .25f, 0, 0 ).y, F + 1.14f, 170, 4, false ); } }
		B( "bronze" ); O( f, METAL, -.05f, L + .05f, -.36f, .09f, F + 2.75f, F + 2.95f, "FKLRTB" ); B( "gold" ); for ( float a = .2f; a < L; a += .5f ) O( f, METAL, a, a + .3f, .09f, .12f, F + 2.79f, F + 2.91f, "FTBLR" ); foreach ( float y in new[] { -203.5f, -207.1f, -210.7f, -214.3f } ) { Sub( "cabinet_a3", V3( -318.65f, y + .2f, F ), 0, root ); }
		B( "gold" ); var rt = Fr( -318.9f, -215.2f, 0, -1 ); B( "marble" ); O( rt, PANEL, 0, 3.4f, -.5f, 0, F, F + 1.08f, "FKR" ); B( "granite" ); O( rt, GRANITE, 0, 3.45f, -.55f, .05f, F + 1.08f, F + 1.14f, "FKRTB" ); 
	}
	// queue ropes
	foreach ( float x in new[] { -312.5f, -311.2f } ) for ( int i = 0; i < 4; i++ ) KitPut( "stanchion_rope", V3( x, -203.4f - i * 1.9f, F ), -90, root, "green" );
	// east side: account desks and a waiting group
	foreach ( float y in new[] { -204.2f, -208.6f, -213f } ) { K( "desk_executive desk_executive:brown", -293.0f, y, F, 0 ); K( "chair_office_manager chair_office_manager:green", -292.05f, y, F, 175 ); foreach ( float s in new[] { -.55f, .55f } ) Sub( CHAIR2, V3( -294.2f, y + s, F ), s * 20, root ); Sub( DLAMP, V3( -293.1f, y + .68f, F + .773f ), 10, root, 1, null, false ); K( "monitor_flat monitor_tube:grey", -293.0f, y - .45f, F + .773f, 0, 3, false ); }
	Sub( SOFA, V3( -299.4f, -207.2f, F ), 0, root ); Sub( SOFA, V3( -299.4f, -212.4f, F ), 0, root ); Sub( "coffeetablea", V3( -298.2f, -207.2f, F ), 0, root ); Sub( ARM, V3( -297.0f, -209.8f, F ), 180, root );
	// ---------- mezzanine and the rooms under it ----------
	const float my = -218.9f; B( "base" ); foreach ( var (a, b, c, d) in new[] { (x0 + .5f, cx0, y0 + .5f, my), (cx1, x1 - .5f, y0 + .5f, my), (cx0, cx1, y0 + .5f, cy0) } ) { B( "base" ); Top( HERR, a, b, c, d, M ); B( "white" ); Under( SMOOTH, a, b, c, d, M - .45f ); }
	B( "conc" ); O( Fr( sx + 2.8f, cy0 + .02f, 0, 1 ), CONCR, 0, 2.8f, 0, 0, M - .45f, M, "F" ); Top( CONCR, sx, sx + 2.8f, cy0, ys, M ); Under( CONCR, sx, sx + 2.8f, cy0, ys, M - .2f ); FQ( Fr( sx + 2.8f, ys, 0, 1 ), CONCR, V3( 0, 0, M - .2f ), V3( 2.8f, 0, M - .2f ), V3( 2.8f, 0, M ), V3( 0, 0, M ) );
	foreach ( var (a, b) in new[] { (x0 + .5f, cx0), (cx1, x1 - .5f) } ) { var f = Fr( b, my, 0, 1 ); B( "marble" ); O( f, PLASTER, 0, b - a, -.2f, .04f, M - .5f, M + .06f, "FTKB" ); B( "gold" ); O( f, METAL, 0, b - a, .04f, .07f, M - .4f, M - .34f, "FTB" ); B( "bronze" ); O( f, METAL, 0, b - a, -.12f, -.02f, M + 1.0f, M + 1.08f, "FKTB" ); O( f, METAL, 0, b - a, -.1f, -.04f, M + .14f, M + .2f, "FKTB" ); for ( float g = .1f; g < b - a; g += .3f ) O( f, METAL, g - .012f, g + .012f, -.085f, -.055f, M + .06f, M + 1.0f, "FKLR" ); }
	// screen between hall and tower lobby, then rooms south of the lobby
	Wall( Fr( cx1, my - .15f, 0, -1 ), x1 - .55f - cx1, F, M - .45f, .2f, PANEL, PANEL, "marble", "marble", (.8f, 3.4f, F + .9f, F + 3f), (4.2f, 6.0f, F, F + 3f), (6.8f, 9.6f, F + .9f, F + 3f) ); { var f = Fr( cx1, my - .25f, 0, -1 ); B( "glass" ); Pane( f, GLASS, .8f, 3.4f, 0, F + .9f, F + 3 ); Pane( f, GLASS, 6.8f, 9.6f, 0, F + .9f, F + 3 ); B( "bronze" ); foreach ( float a in new[] { .8f, 1.67f, 2.53f, 3.4f, 6.8f, 7.73f, 8.67f, 9.6f } ) O( f, METAL, a - .03f, a + .03f, -.05f, .05f, F + .9f, F + 3, "FKLR" ); }
	var rn = Fr( x1 - .55f, -222.9f, 0, 1 ); float RX( float x ) => x1 - .55f - x; Wall( rn, RX( -309.3f ), F, M - .45f, .2f, PANEL, PLASTER, "marble", "wall", (RX( -306.2f ) - HW, RX( -306.2f ) + HW, F, F + DH), (RX( -300f ) - HW, RX( -300f ) + HW, F, F + DH), (RX( -293.6f ) - HW, RX( -293.6f ) + HW, F, F + DH) );
	foreach ( float x in new[] { -306.2f, -300f, -293.6f } ) DoorC( x, -223f, F, 90, "wooden_door_01d", WFRAME, -95, new Color( .42f, .27f, .17f ) ); foreach ( float x in new[] { -303.2f, -296.8f } ) { var f = Fr( x, y0 + .55f, 1, 0 ); Wall( f, 5.4f, F, M - .45f, .15f, PLASTER, PLASTER, "wall", "wall" ); }
	foreach ( var (s, x) in new[] { ("STAFF", -306.2f), ("MEETING", -300f), ("MANAGER", -293.6f) } ) Text( s, V3( x + 1.15f, -222.88f, F + 1.6f ), new Vector3( 0, 1, 0 ), .09f, new Color( .3f, .2f, .1f ), "Georgia" );
	K( "desk_executive:teak", -293.4f, -226.6f, F, -90 ); K( "chair_office_manager:red", -293.4f, -227.55f, F, 85 ); K( "monitor_flat", -293.75f, -226.6f, F + .773f, -90, 4, false ); K( "telephone_desk", -293.1f, -226.75f, F + .773f, -80, 4, false ); Sub( ARM, V3( -294.2f, -225.1f, F ), -100, root ); foreach ( float y in new[] { -227.9f, -226.88f } ) K( "case_books_tall case_books_mixed", -296.71f, y, F, 0 ); Sub( DLAMP, V3( -292.75f, -226.5f, F + .773f ), -100, root, 1, null, false ); KitPut( "table_meeting", V3( -300f, -225.9f, F ), 0, root ); foreach ( float x in new[] { -300.7f, -299.3f } ) foreach ( float s in new[] { -1f, 1f } ) K( "chair_visitor_cantilever", x, -225.9f + s * .95f, F, -s * 90, .1f );
	Sub( S + "industrial/lockers/locker_group_01.vmdl", V3( -303.6f, -226.2f, F ), 180, root ); Put( "fridge", V3( -309.4f, -224.4f, F ), 0, root ); B( "wall" ); O( Fr( -309.77f, y0 + .55f, 1, 0 ), PLASTER, 0, -222.7f - y0 - .55f, 0, 0, F, M - .45f, "F" );   // the staff room side of the vault wall
 Sub( TABLE, V3( -305f, -226.6f, F ), 0, root ); Lights( -309, -290.2f, -228, -219.5f, M - .45f, 6, 2, .9f, .45f, ( x, y ) => false ); Text( "OFFICES", At( sf, 5.8f, .03f, F + 3.1f ), sf.n, .2f, new Color( .3f, .2f, .1f ), "Georgia" ); Text( "STAIR", At( sf, dc, .03f, F + 3.1f ), sf.n, .16f, new Color( .3f, .2f, .1f ), "Georgia" );
	Lamp( V3( -298, -221f, F + 2.9f ), 13, warm * 1.7f, root ); Lamp( V3( -304.5f, -222.5f, M + 2.6f ), 17, warm * 1.8f, root );
	// ---------- vault ----------
	{
		const float vx0 = -318.4f, vx1 = -309.9f, vy0 = -228f, vy1 = -220.1f, vz = F + 3.1f, R = 1.28f, cz = F + 1.3f, ca = 2.9f; var f = Fr( -309.1f, -219.5f, 0, 1 ); const float hw = 1.6f, hh = 3.0f;
		B( "conc" ); O( Fr( -309.3f, -222.9f, 1, 0 ), PLASTER, 0, 3.4f, 0, 0, F, M - .45f, "F" ); B( "granite" ); foreach ( var (a, b, z0, z1) in new[] { (0f, ca - hw, F, M - .45f), (ca + hw, 9.9f, F, M - .45f), (ca - hw, ca + hw, F + hh, M - .45f) } ) O( f, GRANITE, a, b, 0, 0, z0, z1, "F" ); O( Fr( -309.1f, -222.9f, 1, 0 ), GRANITE, 0, 3.4f, 0, 0, F, M - .45f, "F" );
		var iv = Fr( vx0, vy1, 0, -1 ); float Ia( float a ) => -309.1f - a - vx0; B( "steel" ); foreach ( var (a, b, z0, z1) in new[] { (0f, Ia( ca + hw ), F, vz), (Ia( ca - hw ), vx1 - vx0, F, vz), (Ia( ca + hw ), Ia( ca - hw ), F + hh, vz) } ) O( iv, METAL, a, b, 0, 0, z0, z1, "F" );
		var an = Enumerable.Range( 0, 36 ).Select( i => i * MathF.Tau / 36 ).Concat( new[] { (hw, F + hh - cz), (-hw, F + hh - cz), (-hw, F - cz), (hw, F - cz) }.Select( q => (MathF.Atan2( q.Item2, q.Item1 ) + MathF.Tau) % MathF.Tau ) ).OrderBy( v => v ).ToList(); an.Add( an[0] + MathF.Tau );
		Vector2 Sq( float t ) { float c = MathF.Cos( t ), s = MathF.Sin( t ), k = 99; if ( MathF.Abs( c ) > .0001f ) k = MathF.Min( k, hw / MathF.Abs( c ) ); if ( s > .0001f ) k = MathF.Min( k, (F + hh - cz) / s ); if ( s < -.0001f ) k = MathF.Min( k, (F - cz) / s ); return new Vector2( c * k, s * k ); }
		for ( int i = 0; i + 1 < an.Count; i++ )
		{
			float t0 = an[i], t1 = an[i + 1]; if ( t1 - t0 < .001f ) continue; Vector3 P( float t, float r, float d ) => V3( ca + r * MathF.Cos( t ), d, cz + r * MathF.Sin( t ) ); Vector3 Q( float t, float d ) { var q = Sq( t ); return V3( ca + q.x, d, cz + q.y ); }
			B( "steel" ); if ( (Q( t0, 0 ) - P( t0, R, 0 )).Length > .03f || (Q( t1, 0 ) - P( t1, R, 0 )).Length > .03f ) { FQ( f, METAL, P( t0, R, 0 ), Q( t0, 0 ), Q( t1, 0 ), P( t1, R, 0 ) ); FQ( f, METAL, P( t1, R, -.6f ), Q( t1, -.6f ), Q( t0, -.6f ), P( t0, R, -.6f ) ); }
			B( "round" ); FQ( f, METAL, P( t0, R, -.6f ), P( t0, R, 0 ), P( t1, R, 0 ), P( t1, R, -.6f ) ); if ( MathF.Sin( (t0 + t1) / 2 ) > -.78f ) { FQ( f, METAL, P( t0, R, .07f ), P( t0, R + .17f, .07f ), P( t1, R + .17f, .07f ), P( t1, R, .07f ) ); FQ( f, METAL, P( t0, R + .17f, .07f ), P( t0, R + .17f, 0 ), P( t1, R + .17f, 0 ), P( t1, R + .17f, .07f ) ); FQ( f, METAL, P( t1, R, .07f ), P( t1, R, 0 ), P( t0, R, 0 ), P( t0, R, .07f ) ); }
		}
		B( "dark" ); O( f, METAL, ca - .84f, ca + .84f, -.62f, -.28f, F, F + .3f, "FTK" );
		B( "conc" ); O( Fr( vx0, vy1, 1, 0 ), BLOCK, vy0 - vy1, 0, 0, 0, F, vz, "F" ); O( Fr( vx1, vy1, -1, 0 ), BLOCK, 0, vy1 - vy0, 0, 0, F, vz, "F" ); O( Fr( vx1, vy0, 0, 1 ), BLOCK, 0, vx1 - vx0, 0, 0, F, vz, "F" ); B( "conc" ); Under( SMOOTH, vx0, vx1, vy0, vy1, vz ); B( "dark" ); Top( CONCR, vx0, vx1, vy0, vy1, F + .006f );
		void Boxes( (Vector3 o, Vector3 u, Vector3 n) g, float L ) { int n = (int)((L - .1f) / 1.4f); for ( int i = 0; i < n; i++ ) KitPut( "boxes_deposit", At( g, L / 2 + (i - (n - 1) / 2f) * 1.4f, 0, F ), MathF.Atan2( g.n.y, g.n.x ) * 180 / MathF.PI + 90, root ); }
		Boxes( Fr( vx0, vy0, 1, 0 ), vy1 - vy0 ); Boxes( Fr( vx1, vy1, -1, 0 ), vy1 - vy0 ); Boxes( Fr( vx1 - .4f, vy0, 0, 1 ), vx1 - vx0 - .8f );
		K( "desk_timber_clerk:dark", -314.2f, -224.4f, F, 90 ); K( "lamp_desk_bank", -314.7f, -224.5f, F + .761f, 90, 4, false ); Sub( CHAIR2, V3( -314.2f, -223.65f, F ), -84, root ); Lights( vx0 + 1, vx1 - 1, vy0 + 1, vy1 - 1, vz, 3, 2, 1.1f, .3f, ( x, y ) => false ); Lamp( V3( -314.1f, -224.2f, F + 2.7f ), 7, cool * 1.5f, root ); Text( "SAFE DEPOSIT VAULT", At( f, ca, .02f, F + 3.45f ), f.n, .2f, new Color( .85f, .62f, .25f ), "Georgia" );
		// the round door itself, on a hinge like every other door
		faces = new(); var k = new GameObject( true, "Vault door" ); k.Parent = doors; Vector3 C( float d ) => At( f, ca, d, cz ); var hinge = At( f, ca + R + .1f, .1f, cz );
		Tube( METAL, C( -.24f ), C( -.04f ), 1.12f, 1.17f, 36 ); Tube( METAL, C( -.04f ), C( .16f ), 1.25f, 1.25f, 36 ); Tube( METAL, C( .16f ), C( .2f ), 1.0f, .95f, 36 ); Tube( METAL, C( .2f ), C( .24f ), .3f, .3f, 20 ); for ( int i = 0; i < 16; i++ ) { float t = i * MathF.Tau / 16; var d = f.u * MathF.Cos( t ) + Vector3.Up * MathF.Sin( t ); Tube( METAL, C( -.14f ) + d * 1.08f, C( -.14f ) + d * 1.22f, .05f, .05f, 10 ); if ( i % 2 == 0 ) Tube( METAL, C( .2f ) + d * .3f, C( .2f ) + d * .92f, .035f, .035f, 8 ); Tube( METAL, C( .16f ) + d * 1.12f, C( .19f ) + d * 1.12f, .05f, .05f, 8 ); }
		foreach ( var (r, o) in new[] { (.42f, 0f) } ) { for ( int i = 0; i < 20; i++ ) { float t0 = i * MathF.Tau / 20, t1 = (i + 1) * MathF.Tau / 20; Vector3 D( float t ) => C( .42f ) + (f.u * MathF.Cos( t ) + Vector3.Up * MathF.Sin( t )) * r; Bar( METAL, D( t0 ), D( t1 ), .045f, .045f ); } for ( int i = 0; i < 5; i++ ) { float t = i * MathF.Tau / 5; Bar( METAL, C( .42f ), C( .42f ) + (f.u * MathF.Cos( t ) + Vector3.Up * MathF.Sin( t )) * (r + .14f), .035f, .035f ); } Tube( METAL, C( .2f ), C( .46f ), .07f, .07f, 12 ); }
		foreach ( float z in new[] { -.55f, .55f } ) Bar( METAL, C( .2f ) + Vector3.Up * z, hinge + f.n * .1f + Vector3.Up * z, .14f, .1f ); Tube( METAL, hinge - Vector3.Up * .85f, hinge + Vector3.Up * .85f, .09f, .09f, 14 );
		var mesh = Flush( "Vault door leaf", k, true, 40, new Color( .66f, .68f, .70f ) ); mesh.Static = false; var wp = mesh.GameObject.WorldPosition; k.WorldPosition = hinge * U; mesh.GameObject.WorldPosition = wp; k.WorldRotation = Rotation.FromYaw( 112 ); Hinge( k, -112 );
	}
	// upper-floor light, plant on the terraces
	Lamp( V3( -304.5f, -205.5f, L2 + 2 * H + 1.2f ), 21, cool * 1.5f, root ); Lamp( V3( -304.5f, -206.5f, T1 + 2 * H ), 17, cool * 1.4f, root ); Lamp( V3( -304.5f, -213, T2 + 2 * H ), 20, warm * 1.5f, root );
	Put( "aircon_unit_large_64x64_a", V3( x0 + 2, y0 + 7, T1 ), 90, root ); Put( "aircon_unit_large_64x64_a", V3( x0 + 2, y0 + 9.4f, T1 ), 90, root ); Put( S + "industrial/roof_vents/roof_vent_1.vmdl", V3( x1 - 1.1f, y0 + 5, T1 ), 0, root ); Put( S + "industrial/roof_vents/roof_vent_2.vmdl", V3( x1 - 5.6f, y0 + 8, T2 ), 0, root ); KitPut( "satellite_dish", V3( x1 - 8.4f, y1 - 8.4f, T3 ), 200, root );
	Put( CCTV, At( sd[0], 9.0f, .02f, F + 4.2f ), 90, root, 1, null, false ); bld = "AH"; B( "granite" ); foreach ( float a in new[] { 7.4f, 22.6f } ) { var f = sd[0]; O( f, GRANITE, a - .75f, a + .75f, .5f, 1.6f, F, F + .62f, "FLRKT" ); B( "base" ); O( f, DIRT, a - .65f, a + .65f, .6f, 1.5f, F, F + .63f, "T" ); B( "granite" ); Put( "pine_bush_regular_a", At( f, a, 1.05f, F + .6f ), a * 40, root, .9f, null, false ); }
}
cancellationToken.ThrowIfCancellationRequested();

// ================= G: Kessler Tower, 19 storeys. Two slabs split by a recessed slot; the north slab stops at 14 =================
{
	const float x0 = -267, x1 = -238.5f, s0 = -223.5f, s1 = -204, n0 = -202.5f, n1 = -193.5f, L1 = 49.65f, H = 3.8f, TN = 99.05f, TR = 118.05f, gl = -195.9f, CL = .85f;
	const float cx0 = -257.5f, cx1 = -248, cy0 = -219, cy1 = -209, sx = -257.25f, ys = -217.4f, sn = -211.95f, dc = 1.65f;
	void CW( (Vector3 o, Vector3 u, Vector3 n) f, float L, float z0, float z1, bool fins, int door )
	{	// continuous glazing behind mullions at 1.5 m; door = first of two modules left open on the lowest floor
		int n = (int)MathF.Round( (L - 1.5f) / 1.5f ), fl = (int)MathF.Round( (z1 - z0) / H ); float a0 = .75f, a1 = L - .75f, ds = a0 + 1.5f * door, zp = z1 + 1.2f;
		B( "tint" ); if ( door < 0 ) Pane( f, GLASS, a0, a1, -.12f, z0, zp ); else { Pane( f, GLASS, a0, ds, -.12f, z0, z0 + 2.95f ); Pane( f, GLASS, ds + 3, a1, -.12f, z0, z0 + 2.95f ); Pane( f, GLASS, a0, a1, -.12f, z0 + 2.95f, zp ); }
		B( "alu" ); for ( int i = 0; i <= n; i++ ) { float a = a0 + 1.5f * i, z = door >= 0 && i == door + 1 ? z0 + 2.95f : z0; O( f, METAL, a - .035f, a + .035f, -.26f, fins ? .32f : .06f, z, zp, "FLRK" ); }
		B( "dark" ); foreach ( var (p, q, r, s) in new[] { (.2f, a0, a0, "L"), (a1, L - .2f, a1, "R") } ) { O( f, METAL, p, q, -.22f, -.2f, z0 - .7f, zp, "FK" ); if ( s == "L" ) O( f, METAL, r, r + .1f, -.2f, 0, z0, zp, "L" ); else O( f, METAL, r - .1f, r, -.2f, 0, z0, zp, "R" ); }
		for ( int k = 0; k <= fl; k++ )
		{
			float z = z0 + k * H, lo = k == 0 ? z : z - CL, hi = k == fl ? zp : z + .12f; B( "dark" ); if ( k == 0 && door >= 0 ) { O( f, PLAIN, a0, ds, -.24f, -.2f, lo, hi, "FKT" ); O( f, PLAIN, ds + 3, a1, -.24f, -.2f, lo, hi, "FKT" ); } else O( f, PLAIN, a0, a1, -.24f, -.2f, lo, hi, "FKT" );
			B( "alu" ); if ( fins ) foreach ( float t in new[] { lo, hi } ) { if ( t == z0 || t == zp || k == 0 && door >= 0 ) continue; O( f, METAL, a0, a1, -.12f, -.02f, t - .03f, t + .03f, "FTB" ); }
			else if ( k > 0 ) { O( f, METAL, a0, a1, -.12f, .1f, z - .8f, z + .1f, "FTB" ); if ( k < fl ) O( f, METAL, a0, a1, .06f, .62f, z - .84f, z - .8f, "FTB" ); }
			if ( k == fl ) { O( f, METAL, 0, L, -.3f, .08f, zp, zp + .14f, "FKTBLR" ); break; }
			if ( z == L1 || z == L1 + H || z == L1 + 2 * H ) continue; for ( int i = 0; i < n; i++ ) { int h = Hash( f.o.x * .3f + i * 1.7f, f.o.y * .2f + i * .9f, z + i ); if ( h < 3 ) { B( "blind" ); Pane( f, PLAIN, a0 + 1.5f * i + .05f, a0 + 1.5f * i + 1.45f, -.3f, z + H - CL - (h == 0 ? 2.6f : h == 1 ? 1.4f : .8f), z + H - CL ); } }
		}
	}
	var E = Fr( x1, s0, 1, 0 ); var Ws = Fr( x0, s1, -1, 0 ); var So = Fr( x0, s0, 0, -1 ); var En = Fr( x1, n0, 1, 0 ); var Wn = Fr( x0, n1, -1, 0 ); var No = Fr( x1, n1, 0, 1 ); var Nu = Fr( x1, s1, 0, 1 );
	bld = "GF0"; CW( So, 28.5f, L1, TR, true, 15 ); bld = "GF1"; CW( E, 19.5f, L1, TR, true, -1 ); bld = "GF2"; CW( Ws, 19.5f, L1, TR, true, -1 ); bld = "GF3"; CW( No, 28.5f, L1, TN, false, -1 ); CW( En, 9, L1, TN, false, -1 ); CW( Wn, 9, L1, TN, false, -1 ); CW( Nu, 28.5f, TN, TR, true, 8 );
	B( "dark" ); foreach ( var (f, a, b) in new[] { (E, 19.5f, 21f), (Wn, 9f, 10.5f) } ) { O( f, METAL, a, b, -1.22f, -1.2f, F, TN + 1.2f, "FK" ); foreach ( var (p, q) in new[] { (a - .21f, a), (b, b + .21f) } ) O( f, METAL, p, q, -.22f, -.2f, L1, TN + 1.2f, "FK" ); O( f, METAL, a - .1f, a, -1.2f, 0, F + 5.8f, TN + 1.2f, "R" ); O( f, METAL, b, b + .1f, -1.2f, 0, F + 5.8f, TN + 1.2f, "L" ); B( "alu" ); for ( float z = L1; z < TN; z += H ) O( f, METAL, a, b, -1.2f, -1.05f, z - .1f, z + .1f, "FTB" ); B( "dark" ); }
	// deep frame round the top of the taller slab, and the name
	B( "alu" ); foreach ( var (f, l) in new[] { (So, 28.5f), (E, 19.5f), (Nu, 28.5f), (Ws, 19.5f) } ) O( f, METAL, 0, l, -.3f, .42f, TR + 1.34f, TR + 1.9f, "FKTB" ); foreach ( var f in new[] { Nu, So } ) Text( "KESSLER", At( f, 14.25f, .33f, TR - .6f ), f.n, 2.1f, new Color( .97f, .97f, .97f ), "Poppins", 700 ); Text( "KESSLER", At( Ws, 9.75f, .33f, TR - .6f ), Ws.n, 1.7f, new Color( .97f, .97f, .97f ) ); Text( "KESSLER", At( E, 9.75f, .33f, TR - .6f ), E.n, 1.7f, new Color( .97f, .97f, .97f ) );
	// ---------- floor plates ----------
	const float e = .2f; for ( int k = 0; k < 18; k++ )
	{
		bld = "GI" + k / 5; float z = L1 + k * H, zc = z + H - CL; bool nor = k < 13; string mt = k == 0 ? CARPET : CONCR, st = k == 0 ? "carpet" : "conc"; float r = x1 - e, l = x0 + e;
		Slab( l, r, s0 + e, nor ? s1 : s1 - e, z, mt, st, null, "white", sx, sx + 2.8f, ys, sn, CL ); B( "base" ); Holed( ( a, b, c, d ) => Under( CEIL, a, b, c, d, zc ), l, r, s0 + e, nor ? s1 : s1 - e, sx, sx + 2.8f, ys - 1.35f, sn );
		if ( nor ) foreach ( var (a, b, c, d) in new[] { (x0 + 1.2f, x1 - 1.2f, s1, n0), (l, r, n0, n1 - e) } ) { B( st ); Top( mt, a, b, c, d, z ); B( "base" ); Under( CEIL, a, b, c, d, zc ); }
		Lights( l, r, s0 + e, nor ? n1 - e : s1 - e, zc, 7, nor ? 7 : 5, 1.2f, .3f, ( x, y ) => x > cx0 - .8f && x < cx1 + .8f && y > cy0 - .4f && y < cy1 + .4f );
	}
	bld = "GC"; foreach ( var (x, y, top) in new[] { (-264.8f, -221.3f, TR), (-240.7f, -221.3f, TR), (-264.8f, -213.8f, TR), (-240.7f, -213.8f, TR), (-264.8f, -206.2f, TR), (-240.7f, -206.2f, TR), (-257.2f, -206.2f, TR), (-248.3f, -206.2f, TR), (-264.8f, -196.6f, TN), (-240.7f, -196.6f, TN), (-257.2f, -196.6f, TN), (-248.3f, -196.6f, TN) } ) Column( WALK, "white", x, y, .3f, F, top - .3f );
	// ---------- core ----------
	foreach ( var (z0, z1, m, st) in new[] { (F, L1, STONE, "marble"), (L1, TR + 3.6f, PLASTER, "core") } ) { B( st ); { var g = Fr( cx1, cy1, 0, 1 ); foreach ( var (a, b) in new[] { (0f, .7f), (1.9f, 3f), (4.2f, 5.3f), (6.5f, 7.6f), (8.8f, 9.5f) } ) O( g, m, a, b, 0, 0, z0, z1, "F" ); foreach ( float a in new[] { .7f, 3f, 5.3f, 7.6f } ) if ( z0 < L1 ) O( g, m, a, a + 1.2f, 0, 0, z0 + 2.2f, z1, "F" ); else for ( int k = 0; k < 18; k++ ) O( g, m, a, a + 1.2f, 0, 0, L1 + k * H + 2.2f, k == 17 ? z1 : L1 + (k + 1) * H, "F" ); } O( Fr( cx1, cy0, 1, 0 ), m, 0, 10, 0, 0, z0, z1, "F" ); O( Fr( cx0, cy1, -1, 0 ), m, 0, 10, 0, 0, z0, z1, "F" ); }
	B( "core" ); foreach ( var (f, l) in new[] { (Fr( sx, sn, 0, -1 ), 2.8f), (Fr( sx, cy0 + .25f, 1, 0 ), 6.8f), (Fr( sx + 2.8f, sn, -1, 0 ), 6.8f) } ) O( f, PLASTER, 0, l, 0, 0, F, TR + 3.6f, "F" );
	var sf = Fr( cx0, cy0, 0, -1 ); var nf = Fr( cx1, cy1, 0, 1 ); StairRun( sx, ys, sn, F, 3.25f, 20 ); StairRun( sx, ys, sn, F + 3.25f, 3.25f, 20 ); B( "conc" ); OB( Fr( sx, ys, 0, 1 ), CONCR, -2.8f, 0, -1.35f, 0, F + 3.05f, F + 3.25f );
	Wall( sf, 9.5f, F, L1, .25f, STONE, PLASTER, "marble", "core", (dc - HW, dc + HW, F, F + DH) ); DoorC( cx0 + dc, cy0 + .125f, F, 90, MDOOR, MFRAME, -95, new Color( .5f, .52f, .55f ) ); Text( "STAIR", At( sf, dc, .03f, F + 3.1f ), sf.n, .16f, new Color( .1f, .1f, .1f ) );
	for ( int k = 0; k <= 18; k++ )
	{
		float z = L1 + k * H; if ( k < 18 ) { StairRun( sx, ys, sn, z, H, 24 ); Wall( sf, 9.5f, z, z + H, .25f, PLASTER, PLASTER, "core", "core", (dc - HW, dc + HW, z, z + DH) ); DoorC( cx0 + dc, cy0 + .125f, z, 90, MDOOR, MFRAME, -95, new Color( .5f, .52f, .55f ) ); Text( (k + 2).ToString(), At( sf, 3.1f, .02f, z + 1.75f ), sf.n, .35f, new Color( .2f, .22f, .25f ) ); }
	}
	// ---------- roofs ----------
	bld = "GR"; Slab( x0 + e, x1 - e, s0 + e, s1 - e, TR, BITUMEN, "base", null, null, sx, sx + 2.8f, ys, sn, .5f ); B( "pave" ); Top( PAVER, x0 + e, x1 - e, n0, n1 - e, TN ); Top( PAVER, x0 + 1.2f, x1 - 1.2f, s1 - e, n0, TN ); { float z = TR + 3.6f; Wall( sf, 9.5f, TR, z, .25f, PLASTER, PLASTER, "core", "core", (dc - HW, dc + HW, TR + .02f, TR + .02f + DH) ); DoorC( cx0 + dc, cy0 + .125f, TR + .02f, 90, "metaldoor04a", MFRAME, -95, new Color( .5f, .52f, .55f ) ); B( "white" ); Under( SMOOTH, cx0, cx1, cy0, cy1, z - .15f ); B( "base" ); Top( BITUMEN, cx0 - .2f, cx1 + .2f, cy0 - .2f, cy1 + .2f, z + .1f ); B( "alu" ); foreach ( var f in Sides( cx0 - .2f, cx1 + .2f, cy0 - .2f, cy1 + .2f ) ) O( f, METAL, 0, (MathF.Abs( f.n.x ) > .5f ? cy1 - cy0 : cx1 - cx0) + .4f, -.2f, 0, z - .2f, z + .25f, "FKTB" ); B( "black" ); Rail( V3( sx + 2.75f, ys, TR ), V3( sx + 2.75f, sn, TR ), 1.05f, .4f, true ); Rail( V3( sx, ys - .03f, TR ), V3( sx + 1.35f, ys - .03f, TR ), 1.05f, .4f, true ); }
	{	// louvred plant screen with a gap facing the stair door, plant, mast
		int si = 0; foreach ( var f in Sides( -264.2f, -241.3f, -221.3f, -206.4f ) ) { float l = si % 2 == 0 ? 22.9f : 14.9f; foreach ( var (a, b) in si++ == 2 ? new[] { (0f, 7.2f), (10f, l) } : new[] { (0f, l) } ) { B( "alu" ); for ( float z = TR + 1.5f; z < TR + 5; z += .3f ) FQ( f, METAL, V3( a, .1f, z ), V3( b, .1f, z ), V3( b, -.1f, z + .22f ), V3( a, -.1f, z + .22f ) ); for ( float z = TR + 1.5f; z < TR + 5; z += .3f ) FQ( f, METAL, V3( b, .1f, z ), V3( a, .1f, z ), V3( a, -.1f, z + .22f ), V3( b, -.1f, z + .22f ) ); int n = (int)MathF.Ceiling( (b - a) / 2.5f ); B( "dark" ); for ( int i = 0; i <= n; i++ ) { float p = a + (b - a) * i / n; O( f, METAL, p - .05f, p + .05f, -.16f, -.06f, TR, TR + 5, "FKLR" ); } } }
		Put( "aircon_unit_large_128x64_a", V3( -245, -211, TR ), 90, root ); Put( "aircon_unit_large_128x64_a", V3( -245, -216, TR ), 90, root ); Put( "aircon_unit_large_128x64_a", V3( -261, -211, TR ), 90, root ); Put( "aircon_unit_large_64x64_a", V3( -261.4f, -216, TR ), 0, root ); B( "steel" ); foreach ( float y in new[] { -213.4f, -209f } ) Bar( METAL, V3( -262, y, TR + .55f ), V3( -258, y, TR + .55f ), .5f, .4f ); Bar( METAL, V3( -247.6f, -213.5f, TR + .55f ), V3( -243, -213.5f, TR + .55f ), .5f, .4f );
		var m = V3( -251, -211.5f, TR + 3.7f ); B( "steel" ); Tube( METAL, m, m + V3( 0, 0, 9 ), .16f, .11f, 10 ); Tube( METAL, m + V3( 0, 0, 9 ), m + V3( 0, 0, 16 ), .06f, .03f, 8 ); foreach ( float t in new[] { 0f, 2.1f, 4.2f } ) Bar( METAL, m + V3( 0, 0, 7 ), m + V3( MathF.Cos( t ) * 2, MathF.Sin( t ) * 2, 0 ), .02f, .02f ); B( "red" ); Lathe( EMIT, m + V3( 0, 0, 16 ), 8, (.03f, 0), (.1f, .08f), (.03f, .2f) );
	}
	// ---------- lobby ----------
	bld = "GL"; const float hd = 48.95f; B( "floor" ); Top( WALK, x0 + .1f, x1 - .1f, s0, gl, F ); B( "band" ); for ( float x = x0 + 2.4f; x < x1; x += 3 ) Top( WALK, x, x + .12f, s0 + .3f, gl - .1f, F + .004f ); for ( float y = s0 + 2; y < gl; y += 3 ) Top( WALK, x0 + .3f, x1 - .3f, y, y + .12f, F + .005f ); B( "white" ); Holed( ( a, b, c, d ) => Under( SMOOTH, a, b, c, d, hd ), x0 + .1f, x1 - .1f, s0, n1, sx, sx + 2.8f, cy0 + .25f, sn ); B( "alu" ); foreach ( var (f, l) in new[] { (So, 28.5f), (E, 19.5f), (Ws, 19.5f), (No, 28.5f), (En, 9f), (Wn, 9f) } ) O( f, METAL, 0, l, -.2f, .08f, hd - .1f, L1 + .1f, "FTBK" );
	var ln = Fr( x1, gl, 0, 1 ); var lw = Fr( x0, gl, -1, 0 ); var le = Fr( x1, s0, 1, 0 ); void Gz( (Vector3, Vector3, Vector3) f, float a0, float a1, float d ) => Screen( f, a0, a1, d, F, hd, 0, F + 2.49f, Math.Max( 1, (int)MathF.Round( (a1 - a0) / 2.4f ) ), "dark", PLAIN, "dark" );
	Gz( ln, .25f, 11.25f, 0 ); Pair( ln, 12.4f, 0, F, hd, "dark", 100 ); Gz( ln, 13.55f, 14.95f, 0 ); Pair( ln, 16.1f, 0, F, hd, "dark", 0 ); Gz( ln, 17.25f, 28.25f, 0 ); Gz( lw, 0, 11.95f, -.25f ); Pair( lw, 13.1f, -.25f, F, hd, "dark", 100 ); Gz( lw, 14.25f, 23.1f, -.25f ); Gz( le, 4.5f, 27.6f, -.25f );
	Wall( le, 4.5f, F - .4f, hd, .3f, STONE, PLASTER, "marble", "wall" ); Wall( Fr( x0, -219, -1, 0 ), 4.5f, F - .4f, hd, .3f, STONE, PLASTER, "marble", "wall" ); Wall( So, 28.5f, F - .4f, hd, .3f, STONE, PLASTER, "marble", "wall", (7 - HW, 7 + HW, F, F + DH) ); DoorC( -260, s0 + .15f, F, 90, MDOOR, MFRAME, 95 );
	B( "granite" ); foreach ( var (f, a0, a1) in new[] { (ln, 0f, 28.5f), (lw, 0f, 23.1f), (le, 4.5f, 27.6f) } ) O( f, GRANITE, a0, a1, -.3f, .1f, F - .4f, F + .008f, "FT" ); B( "steel" ); foreach ( float x in new[] { -265.6f, -257.2f, -248.3f, -239.9f } ) Tube( METAL, V3( x, -194.4f, F ), V3( x, -194.4f, hd ), .34f, -1, 18, false );
	B( "alu" ); O( ln, METAL, 7.6f, 20.9f, 2.4f, 4.1f, F + 3.6f, F + 3.85f, "FTBLR" ); O( ln, METAL, 7.6f, 20.9f, 0, 2.4f, F + 3.66f, F + 3.8f, "TBLR" ); O( ln, METAL, 11.9f, 16.6f, 4.03f, 4.1f, F + 3.84f, F + 4.44f, "FKTLR" ); Text( "KESSLER TOWER", At( ln, 14.25f, 4.114f, F + 4.14f ), ln.n, .36f, new Color( .95f, .95f, .95f ) ); for ( float a = 8.6f; a < 20.6f; a += 1.9f ) KitPut( "light_downlight", At( ln, a, 1.1f, F + 3.655f ), 0, root, "black", 1.4f, null, false );
	Lights( x0 + 1, x1 - 1, -208, gl + .6f, hd, 8, 4, .35f, .35f, ( x, y ) => false ); Lights( x0 + 1, x1 - 1, -223, -219.4f, hd, 6, 1, 1.2f, .3f, ( x, y ) => false );
	B( "wood" ); foreach ( float s in new[] { cx0, cx1 } ) { var f = s == cx0 ? Fr( cx0, cy1, -1, 0 ) : Fr( cx1, cy0, 1, 0 ); for ( float a = .25f; a < 9.8f; a += .24f ) O( f, WOOD, a, a + .13f, 0, .07f, F + .1f, hd - .15f, "FLR" ); } B( "wood" ); O( nf, WOOD, 0, 9.5f, 0, .05f, F + 3.0f, F + 4.7f, "FTB" ); Text( "KESSLER", At( nf, 4.75f, .07f, F + 3.85f ), nf.n, .8f, new Color( .95f, .95f, .95f ) );
	{	// security desk, gates, seating
		var f = Fr( -255.6f, -203.2f, 0, -1 ); f = Fr( -249.9f, -202.6f, 0, 1 ); B( "granite" ); O( f, GRANITE, 0, 5.7f, -.12f, .1f, F, F + 1.12f, "FKLRT" ); O( f, GRANITE, 0, .22f, -1.7f, 0, F, F + 1.12f, "FKLRT" ); O( f, GRANITE, 5.48f, 5.7f, -1.7f, 0, F, F + 1.12f, "FKLRT" ); B( "wood" ); O( f, WOOD, .22f, 5.48f, -.85f, -.12f, F + .72f, F + .77f, "KTB" ); B( "emit" ); O( f, EMIT, .2f, 5.5f, .1f, .105f, F + .12f, F + .16f, "F" ); Text( "SECURITY", At( f, 2.85f, .11f, F + .68f ), f.n, .17f, new Color( .95f, .95f, .95f ) ); foreach ( float a in new[] { 1.5f, 4.1f } ) { Sub( CHAIR, At( f, a, -1.4f, F ), 90, root ); Flat( At( f, a, -.38f, F + .77f ), -90 ); }
		foreach ( float x in new[] { -257.6f, -256.35f, -255.1f, -253.85f, -252.6f, -251.35f, -250.1f, -248.85f, -247.6f } ) KitPut( "gate_speed", V3( x, -206.4f, F ), 90, root );
		foreach ( var (x, y, w) in new[] { (-264.4f, -201.2f, 0f), (-260.6f, -201.2f, 180f), (-244.6f, -201.2f, 0f), (-240.8f, -201.2f, 180f) } ) Sub( SOFA, V3( x, y, F ), w, root ); foreach ( float x in new[] { -262.5f, -242.7f } ) { Sub( "coffeetablea", V3( x, -201.2f, F ), 0, root ); foreach ( float a in new[] { -1.3f, 0f, 1.3f } ) K( "plant_fig:white plant_palm plant_snake:slate", x + a, -198.4f, F, a * 100, 3 ); }
		Lamp( V3( -262.5f, -205, F + 4.6f ), 14, cool * 1.7f, root ); Lamp( V3( -243f, -205, F + 4.6f ), 14, cool * 1.7f, root );
	}
	// ---------- furnished office on storey 2 ----------
	{
		float z = L1; for ( int i = 0; i < 5; i++ ) foreach ( int s in new[] { -1, 1 } ) Work( -262.3f + s * .52f, -221 + i * 2.0f, z, s > 0 ? 0 : 180 ); for ( int i = 0; i < 6; i++ ) foreach ( int s in new[] { -1, 1 } ) Work( -262.2f + i * 2.0f, -198.6f + s * .52f, z, s * 90 );
		B( "dark" ); O( Fr( -262.3f, -222, 1, 0 ), PLAIN, 0, 10, -.02f, .02f, z + .7f, z + 1.25f, "FKLRT" ); O( Fr( -263.2f, -198.6f, 0, -1 ), PLAIN, 0, 12, -.02f, .02f, z + .7f, z + 1.25f, "FKLRT" );
		void Room( (Vector3, Vector3, Vector3) f, float L, float d0 ) { foreach ( var (a, b) in new[] { (0f, d0), (d0 + 1.2f, 8f), (9.2f, L) } ) Screen( f, a, b, 0, z, z + 2.95f, 0, 0, Math.Max( 1, (int)((b - a) / 1.4f) ), "alu", PLAIN, "alu" ); foreach ( float q in new[] { d0, 8f } ) Screen( f, q, q + 1.2f, 0, z + 2.3f, z + 2.95f, 0, 0, 1, "alu", PLAIN, "alu" ); }
		Room( Fr( -245.6f, -205.3f, -1, 0 ), 12.1f, 2.6f ); foreach ( float y in new[] { -211.6f, -217.4f } ) Wall( Fr( -245.55f, y, 0, -1 ), 6.8f, z, z + 2.95f, .12f, PLASTER, PLASTER, "wall", "wall" ); Wall( Fr( -245.55f, -205.3f, 0, 1 ) is var q ? (q.Item1 + V3( 6.8f, 0, 0 ), q.Item2, q.Item3) : q, 6.8f, z, z + 2.95f, .12f, PLASTER, PLASTER, "wall", "wall" );
		KitPut( "table_meeting", V3( -242.3f, -208.6f, z ), 0, root, "white" ); foreach ( float x in new[] { -243.0f, -241.6f } ) foreach ( int s in new[] { -1, 1 } ) K( "chair_visitor_cantilever:navy", x, -208.6f + s * .97f, z, -s * 90, .1f ); K( "whiteboard_stand", -240.0f, -207.0f, z, 200 ); K( "desk_executive:black", -241.8f, -214.5f, z, 0 ); K( "chair_office_manager", -240.85f, -214.5f, z, 176 ); Flat( V3( -241.8f, -214.2f, z + .773f ), 0 ); foreach ( float s in new[] { -.5f, .5f } ) K( "chair_visitor_cantilever", -243.1f, -214.5f + s, z, s * 25 );
		Sub( SOFA, V3( -254.7f, -204.6f, z ), 90, root ); Sub( "coffeetablea", V3( -254.7f, -203.3f, z ), 90, root ); foreach ( float y in new[] { -217f, -215.7f, -214.4f } ) Sub( "cabinet_a3", V3( -257.75f, y, z ), 180, root ); B( "white" ); var kf = Fr( -254.5f, s0 + .3f, 0, 1 ); O( Fr( -249.4f, -219.62f, 0, -1 ), PLASTER, 0, 0, 0, 0, z, z, "" ); O( Fr( -251.6f, -222.6f, 0, -1 ), PLAIN, 0, 4.2f, -.6f, 0, z + .1f, z + .9f, "FKLR" ); B( "wood" ); O( Fr( -251.6f, -222.6f, 0, -1 ), WOOD, -.03f, 4.23f, -.63f, .03f, z + .9f, z + .94f, "FKLRTB" ); Put( "microwave", V3( -248.3f, -222.3f, z + .94f ), 90, root ); Put( "fridge", V3( -246.6f, -222.6f, z ), 90, root );
		Text( "OPEN OFFICE", At( nf, 4.75f, .02f, z + 2.75f ), nf.n, .12f, new Color( .2f, .22f, .25f ) );
	}
	foreach ( var (y, z, r, p) in new[] { (-201f, L1 + 2.2f, 17f, 1.5f), (-219.6f, L1 + H + 1.6f, 17f, 1.4f), (-201f, L1 + H * 2 + 1.4f, 17f, 1.4f), (-206f, L1 + H * 6, 22f, 1.3f), (-206f, L1 + H * 11, 22f, 1.3f), (-212f, L1 + H * 16, 22f, 1.3f) } ) Lamp( V3( -252.7f, y, z ), r, cool * p, root );
	// ================= loading bay on the south side, its roof is a terrace off storey 2 =================
	bld = "L"; const float lx0 = -262, lx1 = -238.6f, l0 = -238; var ls = Fr( lx0, l0, 0, -1 ); const float dk = F + 1.1f; var op = new[] { (.9f, 5.1f, F, F + 4.3f), (8.6f, 11.8f, dk, dk + 3.3f), (13.4f, 16.6f, dk, dk + 3.3f), (18.2f, 21.4f, dk, dk + 3.3f) };
	Wall( ls, lx1 - lx0, F - .4f, L1, .3f, BLOCK, BLOCK, "precast", "conc", op ); Wall( Fr( lx1, l0, 1, 0 ), 14.5f, F - .4f, L1, .3f, BLOCK, BLOCK, "precast", "conc", (2f, 6f, F + 3.6f, F + 4.8f), (8f, 12f, F + 3.6f, F + 4.8f) ); Wall( Fr( lx0, s0, -1, 0 ), 14.5f, F - .4f, L1, .3f, BLOCK, BLOCK, "precast", "conc", (3f, 7f, F + 3.6f, F + 4.8f) );
	foreach ( var (f, a) in new[] { (Fr( lx1, l0, 1, 0 ), 2f), (Fr( lx1, l0, 1, 0 ), 8f), (Fr( lx0, s0, -1, 0 ), 3f) } ) { B( "glass" ); Pane( f, FROST, a, a + 4, -.15f, F + 3.6f, F + 4.8f ); B( "dark" ); for ( int i = 0; i <= 4; i++ ) O( f, METAL, a + i - .03f, a + i + .03f, -.2f, -.08f, F + 3.6f, F + 4.8f, "FKLR" ); }
	B( "alu" ); foreach ( var (f, l) in new[] { (ls, lx1 - lx0), (Fr( lx1, l0, 1, 0 ), 14.3f), (Fr( lx0, s0 - .2f, -1, 0 ), 14.3f) } ) { O( f, METAL, -.1f, l + .1f, -.25f, .1f, L1 - .55f, L1 + .12f, "FTBK" ); for ( float a = 0; a < l; a += 1.95f ) O( f, METAL, a, a + .06f, -.12f, -.06f, L1, L1 + 1.1f, "FKLR" ); O( f, METAL, 0, l, -.13f, -.05f, L1 + 1.05f, L1 + 1.12f, "FKTB" ); B( "glass" ); Pane( f, GLASS, 0, l, -.09f, L1 + .15f, L1 + 1.02f ); B( "alu" ); }
	B( "conc" ); Top( CONCR, lx0 + .1f, -254.6f, l0, s0, F ); Top( CONCR, -254.6f, lx1 - .1f, l0, s0, dk ); O( Fr( -254.6f, s0, -1, 0 ), CONCR, 0, 14.5f, 0, 0, F, dk, "F" ); B( "white" ); Under( SMOOTH, lx0, lx1, l0, s0, L1 - .8f ); B( "band" ); Top( PAVER, lx0 + .1f, lx1 - .1f, l0 + .1f, s0 - .02f, L1 ); B( "yellow" ); O( Fr( -254.6f, s0 - 2, -1, 0 ), PLAIN, 0, 12.4f, -.12f, .005f, dk - .12f, dk + .004f, "FT" );
	for ( int i = 0; i < 6; i++ ) { B( "conc" ); O( Fr( -256.5f + i * .32f, s0 - .35f, -1, 0 ), CONCR, 0, 1.6f, -.32f - (i == 5 ? 0 : 0), 0, F, F + (i + 1) * dk / dk * 1.1f / 6, "FTLR" ); } B( "black" ); Rail( V3( -254.55f, s0 - 2.1f, dk ), V3( -254.55f, l0 + .4f, dk ), 1.05f, .5f, true );
	int oi = 0; foreach ( var (a, b, z, zt) in op )
	{
		B( "dark" ); O( ls, METAL, a - .12f, a, -.05f, .06f, z, zt + .12f, "FLR" ); O( ls, METAL, b, b + .12f, -.05f, .06f, z, zt + .12f, "FLR" ); O( ls, METAL, a, b, -.05f, .06f, zt, zt + .12f, "FB" ); B( "alu" ); O( ls, METAL, a - .1f, b + .1f, -.95f, -.31f, zt - .05f, zt + .6f, "FKTBLR" );
		float low = oi == 3 ? z : zt - .45f; B( "shutter" ); for ( float q = low; q < zt - .01f; q += .11f ) { O( ls, METAL, a, b, -.33f, -.26f, q, q + .095f, "FKT" ); } if ( oi > 0 ) { B( "black" ); foreach ( float c in new[] { a + .1f, b - .35f } ) O( ls, PLAIN, c, c + .25f, 0, .14f, z - .5f, z - .08f, "FLRTB" ); B( "yellow" ); O( ls, PLAIN, a, b, 0, .02f, z - .06f, z, "F" ); Text( oi.ToString(), At( ls, (a + b) / 2, .03f, zt + .62f ), ls.n, .5f, new Color( .1f, .1f, .1f ) ); } oi++;
	}
	Text( "DELIVERIES", At( ls, 3, .03f, F + 4.95f ), ls.n, .32f, new Color( .1f, .1f, .1f ) ); Lights( lx0 + 1, lx1 - 1, l0 + 1, s0 - 1, L1 - .8f, 5, 3, 1.4f, .2f, ( x, y ) => false ); Lamp( V3( -250, -231, L1 - 1.5f ), 15, cool * 1.7f, root ); Put( S + "industrial/roof_vents/roof_vent_1.vmdl", V3( -240.5f, -236, L1 ), 0, root );
	K( "sack_truck:green", -240.0f, -228.4f, dk, 160 ); K( "trolley_platform", -244.5f, -224.6f, dk, 10 ); foreach ( var (x, y, id) in new[] { (-240.2f, -225f, PALLET), (-240.2f, -226.6f, PALLET), (-240.2f, -225f, CART1), (-240.4f, -226.7f, CART2) } ) Sub( id, V3( x, y, dk + (id == PALLET ? 0 : .145f) - (id == PALLET ? 0 : modelCache[id].Bounds.Mins.z / U) ), 5, root ); Put( "electricalindustrialpanel1", V3( lx0 + .3f, -226, F + 1.6f ), 0, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= M: 60 Market, 1968 precast, 7 storeys, bays of 3.5 m =================
{
	const float x0 = -319.5f, x1 = -277.5f, y0 = -280.5f, y1 = -256, L1 = 47.95f, H = 3.5f, TR = 68.95f, gc = 47.3f, gf = -277.9f, cx0 = -303.4f, cx1 = -293.6f, cy0 = -265.2f, sx = -303.15f, ys = -263.6f, sn = -258.15f, dc = 1.65f;
	var sd = Sides( x0, x1, y0, y1 ); for ( int s = 0; s < 4; s++ )
	{
		bld = "MF" + s; var f = sd[s]; int n = s % 2 == 0 ? 12 : 7; float L = n * 3.5f; B( "precast" );
		for ( int i = 0; i <= n; i++ )
		{
			float a = i * 3.5f, p = a - .17f, q = a + .17f; if ( i == 0 ) (p, q) = (s % 2 == 0 ? -.72f : 0, .3f); if ( i == n ) (p, q) = (L - .3f, s % 2 == 0 ? L + .72f : L); O( f, PLASTER, p, q, 0, .72f, L1 - .65f, TR + 1.1f, "FLRB" ); if ( i > 0 && i < n ) O( f, PLASTER, a - .1f, a + .1f, .72f, .8f, L1 - .65f, TR + 1.1f, "FLR" );
		}
		B( "tint" ); Pane( f, GLASS, 0, L, -.1f, L1, TR ); B( "dark" ); for ( int i = 0; i <= n * 2; i++ ) O( f, METAL, MathF.Max( 0, i * 1.75f - .04f ), MathF.Min( L, i * 1.75f + .04f ), -.2f, 0, L1, TR, "FLRK" );
		for ( int k = 0; k <= 6; k++ )
		{
			float z = L1 + k * H; B( "precast" ); if ( k < 6 ) { O( f, WALK, 0, L, .45f, .45f, z + .1f, z + .95f, "F" ); FQ( f, WALK, V3( 0, -.05f, z + 1.0f ), V3( 0, .45f, z + .95f ), V3( L, .45f, z + .95f ), V3( L, -.05f, z + 1.0f ) ); }
			else { O( f, PLASTER, 0, L, -.35f, .5f, z + .1f, z + 1.1f, "FK" ); O( f, PLASTER, 0, L, -.4f, .85f, z + 1.1f, z + 1.3f, "FKTBLR" ); }
			if ( k > 0 ) { B( "precast2" ); FQ( f, WALK, V3( 0, -.05f, z - .4f ), V3( L, -.05f, z - .4f ), V3( L, .45f, z + .1f ), V3( 0, .45f, z + .1f ) ); } else { B( "precast2" ); O( f, WALK, 0, L, -.3f, .45f, gc, z + .1f, "FB" ); }
			if ( k == 6 ) break; B( "dark" ); O( f, METAL, 0, L, -.18f, -.02f, z + .98f, z + 1.05f, "FTK" ); O( f, METAL, 0, L, -.18f, -.02f, z + H - .47f, z + H - .4f, "FBK" ); B( "wall" ); O( f, PLASTER, 0, L, -.26f, -.05f, z, z + .98f, "KT" ); O( f, PLASTER, 0, L, -.26f, -.05f, z + H - .46f, z + H, "KB" );
			B( "blind" ); for ( int i = 0; i < n * 2; i++ ) { int h = Hash( f.o.x + i * 1.3f, f.o.y + i, z ); if ( h < 4 && k != 1 && k != 2 ) Pane( f, PLAIN, i * 1.75f + .06f, i * 1.75f + 1.69f, -.23f, z + H - .46f - (h == 0 ? 2f : h * .5f), z + H - .46f ); }
		}
	}
	for ( int k = 0; k < 6; k++ )
	{
		bld = "MI" + k / 2; float z = L1 + k * H, zc = z + H - .45f; Slab( x0 + .2f, x1 - .2f, y0 + .2f, y1 - .2f, z, CONCR, "conc", null, "white", sx, sx + 2.8f, ys, sn, .45f ); B( "base" ); Holed( ( a, b, c, d ) => Under( CEIL, a, b, c, d, zc ), x0 + .2f, x1 - .2f, y0 + .2f, y1 - .2f, sx, sx + 2.8f, ys - 1.35f, sn );
		Lights( x0 + .3f, x1 - .3f, y0 + .3f, y1 - .3f, zc, 10, 5, 1.2f, .3f, ( x, y ) => x > cx0 - .7f && x < cx1 + .7f && y > cy0 - .4f );
	}
	bld = "MC"; foreach ( float a in new[] { 7f, 14f, 28f, 35f } ) foreach ( float b in new[] { 7f, 16.5f } ) Column( WALK, "white", x0 + a, y0 + b, .28f, F, TR - .3f );
	foreach ( var (z0, z1, m, st) in new[] { (F, gc, STONE, "precast2"), (gc, TR + 3.2f, PLASTER, "core") } ) { B( st ); O( Fr( cx1, cy0, 1, 0 ), m, 0, 8.9f, 0, 0, z0, z1, "F" ); O( Fr( cx0, -256.3f, -1, 0 ), m, 0, 8.9f, 0, 0, z0, z1, "F" ); } B( "core" ); O( Fr( cx1, -256.3f, 0, 1 ), PLASTER, 0, 9.8f, 0, 0, L1, TR + 3.2f, "F" ); foreach ( var (f, l) in new[] { (Fr( sx, sn, 0, -1 ), 2.8f), (Fr( sx, cy0 + .25f, 1, 0 ), 6.8f), (Fr( sx + 2.8f, sn, -1, 0 ), 6.8f) } ) O( f, PLASTER, 0, l, 0, 0, F, TR + 3.2f, "F" );
	var sf = Fr( cx0, cy0, 0, -1 ); for ( int k = 0; k <= 7; k++ )
	{
		float z = k == 0 ? F : L1 + (k - 1) * H, h = k == 0 ? 4.8f : k == 7 ? 3.2f : H, o = k == 7 ? .02f : 0; if ( k < 7 ) { StairRun( sx, ys, sn, z, h, k == 0 ? 28 : 22 ); Text( (k + 1).ToString(), At( sf, 3.2f, .02f, z + 1.75f ), sf.n, .35f, new Color( .25f, .2f, .15f ) ); }
		var gaps = new List<(float, float, float, float)> { (dc - HW, dc + HW, z + o, z + o + DH) }; if ( k < 7 ) { gaps.Add( (4.6f, 5.8f, z, z + 2.2f) ); gaps.Add( (7f, 8.2f, z, z + 2.2f) ); } Wall( sf, 9.8f, z, z + h, .25f, k == 0 ? STONE : PLASTER, PLASTER, k == 0 ? "precast2" : "core", "core", gaps.ToArray() ); DoorC( cx0 + dc, cy0 + .125f, z + o, 90, k == 7 ? "metaldoor04a" : MDOOR, MFRAME, -95, new Color( .52f, .36f, .24f ) );
	}
	// roof
	bld = "MR"; Slab( x0 + .2f, x1 - .2f, y0 + .2f, y1 - .2f, TR, BITUMEN, "base", null, null, sx, sx + 2.8f, ys, sn, .4f ); B( "white" ); Under( SMOOTH, cx0, cx1, cy0, -256.3f, TR + 3.1f ); B( "base" ); Top( BITUMEN, cx0 - .15f, cx1 + .15f, cy0 - .15f, -256.1f, TR + 3.3f ); B( "alu" ); foreach ( var f in Sides( cx0 - .15f, cx1 + .15f, cy0 - .15f, -256.1f ) ) O( f, METAL, 0, MathF.Abs( f.n.x ) > .5f ? 9.25f : 10.1f, -.2f, 0, TR + 3.05f, TR + 3.42f, "FKTB" ); B( "black" ); Rail( V3( sx + 2.75f, ys, TR ), V3( sx + 2.75f, sn, TR ), 1.05f, .4f, true ); Rail( V3( sx, ys - .03f, TR ), V3( sx + 1.35f, ys - .03f, TR ), 1.05f, .4f, true );
	Put( "aircon_unit_large_128x64_a", V3( -287, -262, TR ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -283, -262, TR ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -309, -261, TR ), 0, root ); foreach ( var (id, x, y) in new[] { (1, -312f, -272f), (2, -290f, -274f), (4, -300f, -272f) } ) Put( S + $"industrial/roof_vents/roof_vent_{id}.vmdl", V3( x, y, TR ), 0, root ); B( "steel" ); Bar( METAL, V3( -294, -260.5f, TR + .6f ), V3( -288.8f, -260.5f, TR + .6f ), .6f, .45f );
	Text( "SIXTY MARKET", At( sd[2], 21, .512f, TR + .6f ), sd[2].n, .62f, new Color( .16f, .12f, .09f ), "Poppins" ); Text( "SIXTY MARKET", At( sd[1], 12.25f, .512f, TR + .6f ), sd[1].n, .62f, new Color( .16f, .12f, .09f ), "Poppins" );
	// ground storey: arcade on Market Street, two units either side of the lobby
	bld = "MG"; B( "conc" ); Top( CONCR, x0 + .1f, x1 - .1f, gf, y1 - .1f, F ); B( "pave" ); Top( PAVER, x0 - .4f, x1, y0, gf, F ); B( "white" ); Holed( ( a, b, c, d ) => Under( SMOOTH, a, b, c, d, gc ), x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, sx, sx + 2.8f, cy0 + .25f, sn ); B( "precast" ); foreach ( int i in new[] { 0, 3, 5, 7, 9, 12 } ) { float a = Math.Clamp( i * 3.5f, .35f, 41.65f ); O( sd[2], WALK, a - .35f, a + .35f, -.6f, .1f, F, gc, "FKLR" ); }
	var g = Fr( x0, gf, 0, -1 ); void Gz( (Vector3, Vector3, Vector3) f, float a0, float a1, float d, float stall ) => Screen( f, a0, a1, d, F, gc, stall, F + 2.49f, Math.Max( 1, (int)MathF.Round( (a1 - a0) / 1.75f ) ), "bronze", GRANITE, "granite" );
	foreach ( var (a0, c, a1, o) in new[] { (.3f, 8f, 16f, 100f), (16.2f, 21f, 25.8f, 100f), (26f, 34f, 41.7f, 0f) } ) { Gz( g, a0, c - 1.15f, 0, .4f ); Pair( g, c, 0, F, gc, "bronze", o ); Gz( g, c + 1.15f, a1, 0, .4f ); }
	foreach ( int s in new[] { 1, 3 } ) { var f = sd[s]; for ( int i = 0; i <= 7; i++ ) { float a = Math.Clamp( i * 3.5f, .3f, 24.2f ); B( "precast" ); O( f, WALK, a - .3f, a + .3f, -.45f, 0, F - .4f, gc, "FKLR" ); if ( i < 7 ) { float p = MathF.Max( a + .3f, s == 1 ? 2.6f : 0 ), q = MathF.Min( (i + 1) * 3.5f - .3f, s == 3 ? 21.9f : 24 ); if ( q - p > .4f ) Gz( f, p, q, -.2f, .4f ); } } }
	Wall( sd[0], 42, F - .4f, gc, .3f, BLOCK, PLASTER, "precast2", "wall", (6.2f, 9.8f, F, F + 3.4f), (32.2f, 35.8f, F, F + 3.4f), (13f - HW, 13f + HW, F, F + DH), (29.4f - HW, 29.4f + HW, F, F + DH) ); foreach ( float a in new[] { 13f, 29.4f } ) DoorC( x1 - a, y1 - .15f, F, 90, "metaldoor04a", MFRAME, 95, new Color( .35f, .3f, .26f ) );
	foreach ( float a in new[] { 6.2f, 32.2f } ) { var f = sd[0]; B( "shutter" ); for ( float q = F + 3; q < F + 3.39f; q += .11f ) O( f, METAL, a, a + 3.6f, -.24f, -.17f, q, q + .095f, "FKTB" ); B( "alu" ); O( f, METAL, a - .1f, a + 3.7f, -.95f, -.31f, F + 3.35f, F + 4.0f, "FKTBLR" ); foreach ( float c in new[] { a - .35f, a + 3.95f } ) { var bp = At( f, c, .5f, F ); K( "bollard_guard", bp.x, bp.y, bp.z, 90 ); } } Text( "UNIT 1", At( sd[0], 34, .02f, F + 3.7f ), sd[0].n, .25f, new Color( .9f, .88f, .8f ) ); Text( "UNIT 2", At( sd[0], 8, .02f, F + 3.7f ), sd[0].n, .25f, new Color( .9f, .88f, .8f ) );
	foreach ( float x in new[] { cx0, cx1 } ) Wall( Fr( x + .1f, gf, 1, 0 ), cy0 - gf, F, gc, .2f, PLASTER, PLASTER, "wall", "wall" ); B( "wood" ); foreach ( var f in new[] { Fr( cx0 + .1f, gf + .5f, 1, 0 ), (V3( cx1 - .1f, cy0 - .3f, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )) } ) for ( float a = 0; a < 11.6f; a += .3f ) O( f, WOOD, a, a + .2f, 0, .04f, F + .1f, gc - .6f, "FLR" );
	Lights( x0 + 1, -304, gf + .6f, y1 - 1, gc, 4, 5, 1.2f, .3f, ( x, y ) => false ); Lights( cx1 + .5f, x1 - 1, gf + .6f, y1 - 1, gc, 4, 5, 1.2f, .3f, ( x, y ) => false ); Lights( cx0 + 1, cx1 - 1, gf + .6f, cy0 - .6f, gc, 3, 3, .5f, .5f, ( x, y ) => false ); for ( float a = 3.5f; a < 42; a += 7 ) KitPut( "light_downlight", At( sd[2], a, -1.48f, gc ), 0, root, "black", 1.6f, null, false );
	Sub( SOFA, V3( -295.2f, -271, F ), 180, root ); Sub( ARM, V3( -295.2f, -268.8f, F ), 200, root ); Text( "SIXTY MARKET", At( sf, 4.9f, .03f, F + 3.35f ), sf.n, .32f, new Color( .16f, .12f, .09f ) ); Text( "SIXTY MARKET", At( sd[2], 21, .47f, gc + .38f ), sd[2].n, .38f, new Color( .16f, .12f, .09f ) ); Text( "TO LET", At( g, 12.5f, .06f, F + 3.2f ), g.n, .4f, new Color( .75f, .1f, .06f ) ); Text( "TO LET", At( g, 30, .06f, F + 3.2f ), g.n, .4f, new Color( .75f, .1f, .06f ) );
	foreach ( var (x, y, z, r) in new[] { (-311.6f, -267f, F + 3.4f, 15f), (-285.4f, -267f, F + 3.4f, 15f), (-298.5f, -270f, F + 4.9f, 18f), (-298.5f, -272f, L1 + H + 2f, 24f), (-298.5f, -272f, L1 + H * 4 + 1f, 24f) } ) Lamp( V3( x, y, z ), r, cool * 1.5f, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= P: Exchange Court, service lane, truck court, car park =================
{
	var line = new List<Vector2>(); var js = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) );
	foreach ( var r in js.RootElement.EnumerateArray() ) if ( r.GetProperty( "id" ).GetString() == "main" ) foreach ( var a in r.GetProperty( "pts" ).EnumerateArray() ) { var v = a.EnumerateArray().Select( q => q.GetSingle() ).ToArray(); if ( v[0] > -345 && v[0] < -215 && MathF.Abs( v[1] + 185 ) < 25 ) line.Add( new Vector2( v[0] + v[4] * 10.1f, v[1] - v[3] * 10.1f ) ); }
	line = line.OrderBy( p => p.x ).ToList(); float Edge( float x ) { for ( int i = 0; i + 1 < line.Count; i++ ) if ( x >= line[i].x && x <= line[i + 1].x ) return line[i].y + (line[i + 1].y - line[i].y) * (x - line[i].x) / (line[i + 1].x - line[i].x); return -194; }
	bld = "P0"; const float z = F; B( "pave" ); void Front( float a, float b, float y ) { int n = (int)MathF.Ceiling( (b - a) / 2.5f ); for ( int i = 0; i < n; i++ ) { float p = a + (b - a) * i / n, q = a + (b - a) * (i + 1) / n; Quad( PAVER, V3( p, y, z ), V3( q, y, z ), V3( q, Edge( q ), z ), V3( p, Edge( p ), z ) ); } }
	Front( -319.9f, -289.5f, -199 ); Front( -289.5f, -267, -205 ); Front( -267, -237.5f, -195.9f ); foreach ( var (a, b, c, d) in new[] { (-319.9f, -319.5f, -248f, -199f), (-289.5f, -267f, -229f, -205f), (-319.5f, -262f, -248f, -229f), (-267f, -262f, -229f, -223.5f), (-238.5f, -237.5f, -248f, -195.9f), (-277.5f, -276f, -280.5f, -256.2f) } ) for ( float y = c; y < d - .01f; y += 8 ) Top( PAVER, a, b, y, MathF.Min( y + 8, d ), z );
	B( "band" ); void Strip( float a, float b, float c, float d ) => Top( WALK, a, b, c, d, z + .006f ); foreach ( float x in new[] { -289.2f, -267.6f } ) Strip( x, x + .3f, -229, -199 ); for ( float y = -229; y < -198; y += 6 ) Strip( -288.9f, -267.6f, y, y + .3f ); foreach ( float y in new[] { -247.6f, -230.4f } ) Strip( -319, -263, y, y + .3f );
	B( "base" ); void Lay( float a, float b, float c, float d, float q ) { for ( float x = a; x < b - .01f; x += 8 ) for ( float y = c; y < d - .01f; y += 8 ) Top( ASPH, x, MathF.Min( x + 8, b ), y, MathF.Min( y + 8, d ), q ); } Lay( -319.9f, -237.5f, -256.2f, -248, 43.06f ); Lay( -262, -238.5f, -248, -238, 43.06f ); Lay( -276, -237.5f, -280.5f, -256.2f, 43.06f );
	B( "walk" ); O( Fr( -319.9f, -248, 0, -1 ), WALK, 0, 57.9f, -.16f, .02f, 43, z + .008f, "FT" ); O( Fr( -276, -280.5f, 1, 0 ), WALK, 0, 24.3f, -.16f, .02f, 43, z + .008f, "FT" ); O( Fr( -262, -238, -1, 0 ), WALK, 0, 0, 0, 0, 43, 43, "" ); O( Fr( -262, -248, 1, 0 ), WALK, 0, 10, -.16f, .02f, 43, z + .008f, "FT" );
	void Bed( float a, float b, float c, float d, float h, string top ) { foreach ( var f in Sides( a, b, c, d ) ) { float l = MathF.Abs( f.n.x ) > .5f ? d - c : b - a; B( "granite" ); O( f, GRANITE, 0, l, -.35f, 0, z, z + h, "FKT" ); } B( "base" ); Top( top, a + .3f, b - .3f, c + .3f, d - .3f, z + h - .07f ); }
	Vector3 T( float x, float y, float h ) => V3( x, y, z + h - .1f ); void Tree( float x, float y, float h, float s ) => KitPut( s > .9f ? (int)MathF.Abs( x ) % 2 == 0 ? "oak_tree_plaza_round" : "oak_tree_plaza_spread" : s > .82f ? "oak_tree_plaza_round" : "oak_tree_plaza_young", T( x, y, h ), x * 53 % 360, root, null, .92f + MathF.Abs( x * .37f + y * .19f ) % 1 * .16f );   // clear trunk: people walk under them
	Bed( -317.2f, -297.5f, -245.2f, -232.6f, .3f, GRASS ); Bed( -291.5f, -270, -245.2f, -232.6f, .3f, GRASS ); foreach ( var (x, y) in new[] { (-314f, -242f), (-306.5f, -235.5f), (-300.5f, -242.2f), (-288f, -235.6f), (-281f, -242.4f), (-273.4f, -236f) } ) Tree( x, y, .3f, .95f );
	foreach ( float y in new[] { -225.5f, -217.2f, -206.2f } ) { Bed( -287.6f, -284.6f, y - 1.5f, y + 1.5f, .48f, DIRT ); Tree( -286.1f, y, .48f, .85f ); foreach ( float s in new[] { -.8f, .8f } ) Put( "pine_bush_regular_a", T( -286.1f + s * .7f, y + s, .48f ), y * 31, root, .6f, null, false ); } foreach ( float y in new[] { -219.5f, -202.2f } ) { Bed( -271.8f, -268.8f, y - 1.5f, y + 1.5f, .48f, DIRT ); Tree( -270.3f, y, .48f, .8f ); }
	// fountain with a stainless spiral of coins and bars
	var c0 = V3( -278.3f, -212.2f, z ); KitPut( "fountain_town", c0, 0, root, "grey", .62f ); foreach ( var (r, h) in new[] { (3.22f, .372f), (1.46f, 1.376f), (.73f, 2.244f) } ) { B( "water" ); Tube( PLAIN, c0 + V3( 0, 0, h - .03f ), c0 + V3( 0, 0, h - .012f ), r, -1, 28 ); B( "glass" ); Tube( GLASS, c0 + V3( 0, 0, h - .008f ), c0 + V3( 0, 0, h ), r, -1, 28 ); }
	foreach ( var (x, y, w) in new[] { (-283.6f, -225.5f, 0f), (-283.6f, -217.2f, 0f), (-272.8f, -219.5f, 180f), (-272.8f, -206.8f, 180f), (-294.5f, -236f, 180f), (-294.5f, -242f, 180f) } ) Sub( BENCH, V3( x, y, z ), w, root ); foreach ( var (x, y, w) in new[] { (-283.4f, -221.3f, 0f), (-272.6f, -214.6f, 180f), (-294.4f, -231.6f, 90f), (-268.6f, -238.5f, 180f) } ) Put( "street_lamp_short", V3( x, y, z ), w, root ); foreach ( var (x, y) in new[] { (-283.5f, -210f), (-294.4f, -245.5f) } ) Sub( "street_bin", V3( x, y, z ), 0, root ); foreach ( float x in new[] { -286f, -282f, -278f, -274f, -270.2f } ) Sub( S + "street/parking_bollard/parking_bollard.vmdl", V3( x, Edge( x ) - .5f, z ), 0, root );
	{ var f = Fr( -279.5f, -200.4f, 0, 1 ); f = Fr( -276, -200.2f, 0, 1 ); B( "granite" ); O( f, GRANITE, 0, 4.4f, -.45f, 0, z, z + 1.15f, "FKLRT" ); Text( "EXCHANGE COURT", At( f, 2.2f, .012f, z + .62f ), f.n, .21f, new Color( .88f, .86f, .8f ), "Georgia" ); }
	// truck court and car park
	const float rp = 43.066f; B( "paint" ); for ( int i = 0; i < 9; i++ ) { float x = -272.5f + i * 2.7f + .0f; if ( i < 9 ) Top( PLAIN, x, x + .1f, -280f, -275, rp ); } for ( int i = 0; i < 9; i++ ) { float x = -272.5f + i * 2.7f; Top( PLAIN, x, x + .1f, -267.6f, -262.6f, rp ); } foreach ( float a in new[] { 8.6f, 11.8f, 13.4f, 16.6f, 18.2f, 21.4f } ) Top( PLAIN, -262 + a, -261.9f + a, -246, -238.2f, rp );
	var tint = new[] { new Color( .5f, .08f, .06f ), new Color( .75f, .76f, .78f ), new Color( .08f, .1f, .16f ), new Color( .85f, .84f, .8f ), new Color( .14f, .24f, .2f ), new Color( .3f, .31f, .33f ), new Color( .55f, .42f, .2f ) }; int ci = 0; foreach ( var (id, x, y, w) in new[] { ("vista_car", -271.1f, -277.5f, 90f), ("vista_pickup", -265.7f, -277.4f, -90f), ("vista_car", -260.3f, -277.5f, 91f), ("vista_car", -252.2f, -277.6f, -90f), ("vista_car", -268.4f, -265.1f, -89f), ("vista_car", -257.6f, -265f, 90f), ("vista_pickup", -254.9f, -265.2f, 90f) } ) { var p = V3( x, y, 43.06f ); Put( id, p - Vector3.Up * modelCache[id].Bounds.Mins.z / U, w, root, 1, null, false, tint[ci] ); var box = new GameObject( true, "Car body" ); box.Parent = root; box.WorldPosition = p * U + Vector3.Up * 28; box.WorldRotation = Rotation.FromYaw( w ); box.Tags.Add( "world" ); var bc = box.Components.Create<BoxCollider>(); bc.Scale = new Vector3( 186, 66, 52 ); bc.Static = true; ci++; }
	foreach ( var (a, b, c, d) in new[] { (-275.4f, -238f, -280.4f, -280f), (-238f, -237.6f, -280.4f, -258.5f), (-248.5f, -238.6f, -261f, -259.4f) } ) { B( "granite" ); foreach ( var f in Sides( a, b, c, d ) ) O( f, GRANITE, 0, MathF.Abs( f.n.x ) > .5f ? d - c : b - a, -.2f, 0, 43, z + .55f, "FT" ); } Top( DIRT, -248.3f, -238.8f, -260.8f, -259.6f, z + .5f ); foreach ( float x in new[] { -246f, -241f } ) KitPut( "oak_tree_plaza_young", V3( x, -260.2f, z + .4f ), x * 40, root, null, x < -244 ? 1f : .94f );
	foreach ( var (x, y, id) in new[] { (-264.4f, -229.5f, "metalwheelybin02"), (-264.4f, -232.4f, "metalwheelybin04") } ) Put( id, V3( x, y, z ), 0, root ); Put( "street_lamp_short", V3( -238.6f, -271, 43.06f ), 180, root ); Text( "TENANT PARKING", V3( -243.5f, -259.38f, z + .28f ), new Vector3( 0, 1, 0 ), .22f, new Color( .9f, .88f, .8f ) );
}

// ---------- glazed door leaves, each its own hinged object ----------
foreach ( var (st, hinge, dir, w, h, open, swing) in leavesG )
{
	faces = new(); var k = new GameObject( true, "Glazed door" ); k.Parent = doors; var f = (Vector3.Zero + hinge.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float z = hinge.z;
	OB( f, PLAIN, 0, .09f, -.022f, .022f, z, z + h ); OB( f, PLAIN, w - .09f, w, -.022f, .022f, z, z + h ); OB( f, PLAIN, .09f, w - .09f, -.022f, .022f, z + h - .09f, z + h ); OB( f, PLAIN, .09f, w - .09f, -.022f, .022f, z, z + .24f ); OB( f, METAL, w - .07f, w - .045f, -.075f, .075f, z + .8f, z + 1.5f );
	var a = Flush( "Leaf", k, true, 0, styles[st].c ); O( f, GLASS, .09f, w - .09f, -.004f, .004f, z + .24f, z + h - .09f, "FK" ); var b = Flush( "Leaf glass", k, true ); a.Static = b.Static = false; var pa = a.GameObject.WorldPosition; var pb = b.GameObject.WorldPosition;
	k.WorldPosition = hinge * U; a.GameObject.WorldPosition = pa; b.GameObject.WorldPosition = pb; k.WorldRotation = Rotation.FromYaw( open ); Hinge( k, open == 0 ? swing : -open );
}
var counts = new Dictionary<string, int>(); var names = new Dictionary<char, string> { ['A'] = "Ironvale National Bank", ['G'] = "Kessler Tower", ['M'] = "60 Market", ['L'] = "Loading bay", ['P'] = "Exchange Court" }; var parents = names.ToDictionary( p => p.Key, p => { var g = new GameObject( true, p.Value ); g.Parent = root; return g; } );
foreach ( var (key, list) in buckets )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( list.Count == 0 ) continue; var part = key.Split( '|' ); var s = styles[part[1]]; counts[part[0]] = counts.GetValueOrDefault( part[0] ) + list.Count;
	for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).ToList(); Flush( key, parents[key[0]], s.solid, s.smooth, s.c, part[1] is not ("glass" or "tint" or "emit" or "paint" or "red" or "blind") ); }
}
// ---- Settle: the last step of this script. From every sign, wall piece, ceiling lamp and standing piece it traces to the surface that carries it and sets it there,
// 1 to 2 cm in front of a wall, tight under a ceiling, on the ground. Moves are small; what finds nothing to hold on to is listed in the result. Same block in every script of this half.
List<string> Settle( GameObject under, bool dry = false, string leave = "" )
{
	var said = new List<string>(); var skipIds = leave.Split( '|', StringSplitOptions.RemoveEmptyEntries ).ToHashSet(); var lampsHere = under.GetComponentsInChildren<PointLight>( true ).ToArray(); int nText = 0, nWall = 0, nCeil = 0, nFoot = 0;
	string At( Vector3 v ) => $"{v.x / U:0.00},{v.y / U:0.00},{v.z / U:0.00}";
	SceneTraceResult Ray( Vector3 a, Vector3 b, GameObject self ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( self ).UseRenderMeshes( true ).Run();
	const string wallIds = " extinguisher_wall hand_dryer consumer_unit fire_exit_light electrical_meter electrical_industrial_panel_1 electrical_industrial_panel_2 clock_01 clock_facade trap_jaw rope_hank board_tools_shadow light_wall_swan light_wall_lantern light_wall_half light_wall_globe light_wall_picture light_wall_ship lantern_box lantern_barn lantern_cylinder whiteboard_wall whiteboard_blank board_cork board_cork_wide aircon_unit_large_wall ";
	var hungAs = new Dictionary<string, string> { ["light_tube"] = "light_tube_hung", ["light_schoolhouse"] = "light_globe", ["light_flush"] = "light_dome", ["light_flush_drum"] = "light_drum" };
	const string footIds = " satellite_dish bollard_guard bollard_steel timber_park_bench street_bin picnic_long picnic_round shower_teak lamp_globe_twin budleja lantern ";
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
	foreach ( var r in under.GetComponentsInChildren<ModelRenderer>( true ).Where( q => q.Model is not null && q.GetType() == typeof( ModelRenderer ) ).ToArray() )
	{
		cancellationToken.ThrowIfCancellationRequested(); var g = r.GameObject; string path = r.Model.ResourcePath ?? r.Model.Name ?? ""; string id = System.IO.Path.GetFileNameWithoutExtension( path ); bool kit = path.Contains( "ironvale_kit" ); if ( skipIds.Contains( id ) ) continue; var b = r.Model.Bounds; var x = g.WorldTransform; var c = x.PointToWorld( b.Center );
		if ( wallIds.Contains( " " + id + " " ) )
		{
			float hx = b.Size.x / 2, hy = b.Size.y / 2; var ways = kit ? new[] { (d: Vector3.Left, h: hy) } : hx < hy * .7f ? new[] { (d: Vector3.Forward, h: hx), (d: Vector3.Backward, h: hx) } : hy < hx * .7f ? new[] { (d: Vector3.Left, h: hy), (d: Vector3.Right, h: hy) } : new[] { (d: Vector3.Forward, h: hx), (d: Vector3.Backward, h: hx), (d: Vector3.Left, h: hy), (d: Vector3.Right, h: hy) };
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
		else if ( footIds.Contains( " " + id + " " ) )
		{
			float gap = 99; foreach ( var (sx, sy) in new[] { (0f, 0f), (.35f, .35f), (-.35f, .35f), (.35f, -.35f), (-.35f, -.35f) } ) { var a = x.PointToWorld( new Vector3( b.Center.x + b.Size.x * sx, b.Center.y + b.Size.y * sy, b.Mins.z ) ) + Vector3.Up * .1f * U; var q = Ray( a, a - Vector3.Up * 1.1f * U, g ); if ( q.Hit && !q.StartedSolid ) gap = MathF.Min( gap, q.Distance / U - .1f ); }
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
return new { settled, faceTotal, counts, objects = root.GetAllObjects( true ).Count(), meshes = buckets.Count, texts, doorCount, lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };

