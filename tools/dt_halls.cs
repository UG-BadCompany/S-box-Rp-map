// Downtown Halls: C4R4 Ironvale Convention Center, C3R1 Calloway Yard warehouse lofts, C4R1 public library, garage and filling station.
// Run from tools: python sb.py cs lib.cs dt_halls.cs
// To rebuild one block only, write A, B or C (or a mix) into .build/dt_halls_parts.txt; without that file everything is rebuilt.
// Frames: a runs right along a facade seen from outside, d is outward, z is up. Metres.

const string S = "models/sbox/", MS = "materials/sbox/";
const string BRICK_A = "wall_brick_d", BRICK_B = "wall_brick_e", BRICK_C = "wall_brick_paint_02", BRICK_OLD = "wall_brick_b", STONE = MS + "wall/block_c.vmat", WALK = "conc_pol_pnt_01", PLAIN = "floor_painted_asphalt", TRIM = PLAIN, METAL = "metal_painted_c",
	PLASTER = MS + "wall/concrete_painted_a.vmat", GLASS = MS + "glass/glass_a.vmat", DARKGLASS = "glass_a", FROST = "glass_opaque_a", BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", CONCR = "concrete_pol_01",
	WOOD = MS + "trimsheets/wood/wood_trim_polished.vmat", BOARDS = "woodenflooringc", OLDBOARDS = "woodenflooringa", CHECK = MS + "floor/tile_b.vmat", WHITETILE = "floortilec", WALLTILE = MS + "wall/tile_a.vmat", CEIL = MS + "ceiling/ceiling_tiles_a.vmat",
	EMIT = MS + "fx/light_100.vmat", GRAVEL = "floor_gravel_a", DIRT = "floor_dirt_a", PANEL = MS + "wall/plaster_panelled_01.vmat", CORR = "corrugated_roof_a", TACTILE = "pavement_tactile_trim_a", WOODA = "wood_a", SMOOTH = MS + "ceiling/ceiling_plaster_01.vmat";
await Mats( BRICK_A, BRICK_B, BRICK_C, BRICK_OLD, STONE, WALK, PLAIN, METAL, PLASTER, GLASS, DARKGLASS, FROST, BITUMEN, ASPH, PAVER, CONCR, WOOD, BOARDS, OLDBOARDS, CHECK, WHITETILE, WALLTILE, CEIL, EMIT, GRAVEL, DIRT, PANEL, CORR, WOODA, SMOOTH, "roof_tile_a" );
await Models( $@"street_lamp_short treeoakdrysmalla street_bin star_bin street_cabinet_medium street_cabinet_small {S}street/street_cabinets/street_cabinet_large.vmdl {S}park/timber_park_bench/timber_park_bench.vmdl
{S}street/street_signs/sign_stop.vmdl {S}street/street_signs/sign_pole.vmdl metal_wheely_bin metalwheelybin02 metalwheelybin04 {S}street/wheelie_bin/wheelie_bin.vmdl {S}street/binbags/binbag_pile_a1.vmdl {S}street/binbags/binbag_pile_a2.vmdl bike_rack
aircon {S}industrial/aircon_unit_wall/aircon_unit_large_wall.vmdl {S}industrial/aircon_unit_wall/aircon_unit_medium_wall.vmdl aircon_unit_large_64x64_a electricalmeter electricalindustrialpanel1 junction_box_a satellite_dish2 {S}street/security_light/security_light.vmdl
{S}industrial/roof_vents/roof_vent_1.vmdl {S}industrial/roof_vents/roof_vent_2.vmdl {S}industrial/roof_vents/roof_vent_3.vmdl {S}industrial/roof_vents/roof_vent_4.vmdl {S}industrial/roof_vents/roof_vent_5.vmdl
{S}doors/doorframes/doorframe_single.vmdl {S}doors/doorframes/doorframe_metal_single.vmdl wooden_door_01b wooden_door_01c wooden_door_01d metal_door_01a metaldoor03a metaldoor04a {S}home/door_03/door_03.vmdl {S}doors/door_metal_b/door_metal_b.vmdl
{S}home/bentwood_chair/bentwood_chair.vmdl tablerounda coffeetablea {S}shop/cash_register/cash_register.vmdl {S}kitchen/kitchen_work_counter_04/kitchen_work_counter_04.vmdl {S}kitchen/kitchen_shelving/kitchen_shelving_01.vmdl fridge chestfreezer old_cooker microwave toaster pendant_light
{S}home/picture_frame_01/picture_frame_01.vmdl {S}home/picture_frame_02/picture_frame_02.vmdl {S}home/radiator/radiator.vmdl {S}home/umbrella_stand/umbrella_stand.vmdl {S}bathroom/toilet_a/toilet_a.vmdl {S}bathroom/sink/sink_01.vmdl {S}bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl
ceiling_aircon_a {S}industrial/fire_extinguisher/fire_extinguisher.vmdl consumerunit {S}home/upholstered_sofa/upholstered_sofa.vmdl {S}home/upholstered_armchair/upholstered_armchair.vmdl modern_shelving_wall_a1 {S}warehouse/cardboard_carton_01/cardboard_carton_01.vmdl {S}warehouse/cardboard_carton_02/cardboard_carton_02.vmdl
step_ladder_02 paint_can {S}warehouse/wooden_pallet/pallet.vmdl pavement_sewer_element_a trench_cover" );
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.2f; repeat[CHECK] = 2.6f; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[WALLTILE] = 2.4f;
GameObject root = null, textRoot = null, doors = null;
// ---------- grouped geometry: "building|style" ----------
var styles = new Dictionary<string, (Color c, float smooth, bool solid)>
{
	["base"] = (Color.White, 0, true), ["buff"] = (new Color( .80f, .66f, .47f ), 0, true), ["teal"] = (new Color( .07f, .20f, .21f ), 0, true), ["teal2"] = (new Color( .50f, .66f, .66f ), 0, true), ["navy"] = (new Color( .035f, .06f, .12f ), 0, true), ["mustard"] = (new Color( .62f, .38f, .07f ), 0, true), ["sagebrick"] = (new Color( .47f, .53f, .49f ), 0, true), ["slate"] = (new Color( .20f, .22f, .25f ), 0, true), ["buffrear"] = (new Color( .58f, .47f, .34f ), 0, true), ["drain"] = (new Color( .45f, .45f, .44f ), 0, true), ["cwall"] = (new Color( 1f, .93f, .80f ), 0, true), ["blind"] = (new Color( .66f, .61f, .50f ), 0, true), ["void"] = (new Color( .02f, .022f, .025f ), 0, false), ["stone"] = (new Color( .80f, .75f, .66f ), 0, true), ["greystone"] = (new Color( .62f, .61f, .58f ), 0, true), ["lime"] = (new Color( .95f, .92f, .86f ), 0, true), ["conc"] = (new Color( .72f, .71f, .68f ), 0, true),
	["green"] = (new Color( .06f, .13f, .10f ), 0, true), ["cream"] = (new Color( .80f, .76f, .66f ), 0, true), ["black"] = (new Color( .045f, .045f, .05f ), 0, true), ["bronze"] = (new Color( .16f, .12f, .09f ), 0, true), ["alu"] = (new Color( .80f, .81f, .83f ), 0, true),
	["white"] = (new Color( .86f, .85f, .82f ), 0, true), ["wall"] = (new Color( 1f, .97f, .92f ), 0, true), ["sage"] = (new Color( .62f, .70f, .62f ), 0, true), ["oxide"] = (new Color( .30f, .07f, .045f ), 0, true), ["yellow"] = (new Color( .85f, .55f, .06f ), 0, true), ["soot"] = (new Color( .55f, .5f, .47f ), 0, true),
	["glass"] = (Color.White, 0, true), ["pipe"] = (new Color( .42f, .43f, .43f ), 40, true), ["darkpipe"] = (new Color( .07f, .075f, .08f ), 40, true), ["redpipe"] = (new Color( .55f, .05f, .03f ), 40, true), ["tank"] = (new Color( .42f, .30f, .22f ), 0, true), ["cord"] = (new Color( .03f, .03f, .03f ), 40, false),
	["emit"] = (new Color( 1f, .96f, .88f ), 0, false), ["red"] = (new Color( 1f, .07f, .03f ), 0, false), ["paint"] = (new Color( .92f, .92f, .88f ), 0, false), ["joint"] = (new Color( .30f, .29f, .27f ), 0, false), ["walk"] = (new Color( .60f, .59f, .56f ), 0, true), ["kerb"] = (new Color( .70f, .69f, .66f ), 0, true),
	["signgreen"] = (new Color( .0f, .22f, .11f ), 0, true), ["ramp"] = (new Color( .78f, .50f, .10f ), 0, true), ["awning"] = (new Color( .10f, .20f, .15f ), 0, true), ["menu"] = (new Color( .05f, .055f, .05f ), 0, true),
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
int texts = 0;
void Text( string s, Vector3 at, Vector3 outward, float cap, Color c, string font = "Poppins", int weight = 700 )
{
	var g = new GameObject( true, "Sign " + s ); g.Parent = textRoot; g.WorldPosition = at * U; g.WorldRotation = Rotation.LookAt( -outward, Vector3.Up ); var t = g.Components.Create<TextRenderer>();
	var sc = t.TextScope; sc.Text = s; sc.FontName = font; sc.FontWeight = weight; sc.FontSize = 128; sc.TextColor = c; t.TextScope = sc; t.Scale = cap * U / (.7f * 128); texts++;
}
int doorCount = 0;
void Hinge( GameObject g, float close ) { var d = g.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = close; d.OpenAwayFromPlayer = false; d.AutoClose = false; doorCount++; }
// Model door and frame in a 1.42 x 2.845 opening. Leaf stands at `open` degrees; using it swings it shut (closed doors are 0).
void DoorAt( float x, float y, float z, float yaw, string leaf, string frame, float open, Color? tint = null )
{
	Put( frame, V3( x, y, z ), yaw, doors, 1, null, true, tint ); var side = Rotation.FromYaw( yaw ).Left; var g = Put( leaf, V3( x, y, z ) + side * .607f, yaw + open, doors, 1, null, true, tint );
	foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; Hinge( g, open == 0 ? 95 : -open );
}
var glazedLeaves = new List<(string style, Vector3 hinge, Vector3 dir, float w, float h, float open)>();

// ---------- windows and shopfronts ----------
void Win( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string frame, string glass, int panes = 1, bool sash = true, float set = .16f )
{
	const float w = .055f; float d1 = -set, d0 = -set - .09f, mid = z0 + (z1 - z0) * .5f; B( frame );
	OB( f, PLAIN, a0, a0 + w, d0, d1, z0, z1 ); OB( f, PLAIN, a1 - w, a1, d0, d1, z0, z1 ); OB( f, PLAIN, a0 + w, a1 - w, d0, d1, z1 - w, z1 ); OB( f, PLAIN, a0 + w, a1 - w, d0, d1 + .02f, z0, z0 + w * 1.3f );
	int bays = panes; float bw = (a1 - a0 - 2 * w) / bays;
	if ( glass == DARKGLASS )
	{	// roller blinds at different heights, and a dark lining so the pane never opens onto a void
		var c = At( f, a0, 0, z0 ); int h = (int)(MathF.Abs( c.x * 7.3f + c.y * 13.7f + c.z * 5.1f ) * 10) % 10; float[] drop = { 0, .3f, 0, .55f, .4f, 0, .92f, .25f, .62f, 0 };
		if ( drop[h] > 0 && sash ) { B( "blind" ); float zb = z1 - w - (z1 - z0 - 2 * w) * drop[h]; OB( f, PLAIN, a0 + w, a1 - w, d1 - .0235f, d1 - .0215f, MathF.Max( zb, mid + .03f ), z1 - w ); if ( zb < mid ) OB( f, PLAIN, a0 + w, a1 - w, d1 - .068f, d1 - .066f, zb, mid - .05f ); }
		B( "void" ); FQ( f, PLAIN, V3( a0, d0 - .06f, z0 ), V3( a1, d0 - .06f, z0 ), V3( a1, d0 - .06f, z1 ), V3( a0, d0 - .06f, z1 ) );
	}
	for ( int i = 0; i < bays; i++ )
	{
		float l = a0 + w + bw * i, r = l + bw; if ( i > 0 ) { B( frame ); OB( f, PLAIN, l - .035f, l + .035f, d0, d1 + .01f, z0 + w, z1 - w ); }
		if ( sash )
		{	// two sashes, the lower one behind the upper
			B( frame ); OB( f, PLAIN, l, r, d0 + .045f, d1 - .005f, mid - .025f, mid + .03f ); OB( f, PLAIN, l, r, d0, d1 - .05f, mid - .055f, mid - .025f );
			foreach ( var (s0, s1, lo, hi, b) in new[] { (l, r, mid, z1 - w, d1 - .045f), (l, r, z0 + w, mid, d1 - .09f) } ) { OB( f, PLAIN, s0, s0 + .035f, b, b + .04f, lo, hi ); OB( f, PLAIN, s1 - .035f, s1, b, b + .04f, lo, hi ); }
			B( "glass" ); OB( f, glass, l + .03f, r - .03f, d1 - .03f, d1 - .024f, mid, z1 - w ); OB( f, glass, l + .03f, r - .03f, d1 - .075f, d1 - .069f, z0 + w, mid );
		}
		else { B( "glass" ); OB( f, glass, l, r, d1 - .05f, d1 - .044f, z0 + w, z1 - w ); }
	}
}
void SillLintel( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string style, string mat, float head = .26f, float ext = .12f, bool key = false )
{
	B( style ); OB( f, mat, a0 - ext, a1 + ext, -.16f, .075f, z0 - .11f, z0 ); OB( f, mat, a0 - ext + .03f, a1 + ext - .03f, -.02f, .04f, z0 - .16f, z0 - .11f );
	OB( f, mat, a0 - ext, a1 + ext, -.02f, .03f, z1, z1 + head ); if ( key ) { float c = (a0 + a1) / 2; OB( f, mat, c - .1f, c + .1f, -.02f, .075f, z1 - .03f, z1 + head + .06f ); }
}
// Glazed screen between two points on plan: stall riser, posts, transom lights.
void Screen( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z0, float z1, float stall, float transom, int n, string st, string stallMat, string stallStyle )
{
	const float p = .035f; if ( stall > 0 ) { B( stallStyle ); OB( f, stallMat, a0, a1, d - .09f, d + .05f, z0, z0 + stall ); B( st ); OB( f, PLAIN, a0, a1, d - .1f, d + .09f, z0 + stall, z0 + stall + .05f ); }
	B( st ); float b = z0 + (stall > 0 ? stall + .05f : 0); OB( f, PLAIN, a0, a1, d - p, d + p, z1 - .07f, z1 ); if ( transom > 0 ) OB( f, PLAIN, a0, a1, d - p, d + p, transom - .03f, transom + .03f ); if ( stall <= 0 ) OB( f, PLAIN, a0, a1, d - p, d + p, z0, z0 + .09f );
	for ( int i = 0; i <= n; i++ ) { float a = a0 + (a1 - a0) * i / n; OB( f, PLAIN, MathF.Max( a - p, a0 ), MathF.Min( a + p, a1 ), d - p - .012f, d + p + .012f, b, z1 ); }
	B( "glass" ); OB( f, GLASS, a0, a1, d - .004f, d + .004f, b, z1 );
}
// Shopfront inside an opening a0..a1; the entrance da0..da1 sits `rec` behind the glass line.
void Shop( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, float da0, float da1, float rec, float stall, string st, string stallMat, string stallStyle, float ceil, float open )
{
	const float d = -.18f; float tr = z0 + 2.5f, b = d - rec; int N( float w ) => Math.Max( 1, (int)MathF.Round( w / 1.75f ) );
	if ( da0 - a0 > .15f ) Screen( f, a0, da0, d, z0, z1, stall, tr, N( da0 - a0 ), st, stallMat, stallStyle ); if ( a1 - da1 > .15f ) Screen( f, da1, a1, d, z0, z1, stall, tr, N( a1 - da1 ), st, stallMat, stallStyle );
	if ( rec > 0 )
	{
		var l = (At( f, da0, d, 0 ), f.n * -1, f.u); var r = (At( f, da1, b, 0 ), f.n, f.u * -1);   // returns face into the lobby
		Screen( l, 0, rec, 0, z0, z1, stall, tr, 1, st, stallMat, stallStyle ); Screen( r, 0, rec, 0, z0, z1, stall, tr, 1, st, stallMat, stallStyle );
		B( "white" ); OB( f, PLASTER, da0 - .03f, da1 + .03f, b - .05f, -.28f, z1, ceil );
	}
	// entrance: leaf 1.05 m clear, optional second leaf or sidelights, transom above
	float w = da1 - da0; int leaves = w > 2.35f ? 2 : 1; float lw = 1.06f, m0 = da0 + (w - lw * leaves) / 2, m1 = m0 + lw * leaves; B( st );
	OB( f, PLAIN, da0, da1, b - .05f, b + .05f, tr - .04f, tr + .04f ); OB( f, PLAIN, da0, da1, b - .04f, b + .04f, z1 - .07f, z1 ); OB( f, PLAIN, m0 - .06f, m0, b - .05f, b + .05f, z0, z1 ); OB( f, PLAIN, m1, m1 + .06f, b - .05f, b + .05f, z0, z1 );
	B( "glass" ); OB( f, GLASS, da0, da1, b - .004f, b + .004f, tr + .04f, z1 - .07f );
	if ( m0 - .06f - da0 > .12f ) { Screen( f, da0, m0 - .06f, b, z0, tr, stall, 0, 1, st, stallMat, stallStyle ); Screen( f, m1 + .06f, da1, b, z0, tr, stall, 0, 1, st, stallMat, stallStyle ); } else { B( st ); OB( f, PLAIN, da0, m0 - .06f, b - .05f, b + .05f, z0, tr ); OB( f, PLAIN, m1 + .06f, da1, b - .05f, b + .05f, z0, tr ); }
	glazedLeaves.Add( (st, At( f, m0 + .01f, b, z0 + .012f ), f.u, lw - .02f, tr - .04f - z0 - .025f, open) ); if ( leaves == 2 ) glazedLeaves.Add( (st, At( f, m1 - .01f, b, z0 + .012f ), f.u * -1, lw - .02f, tr - .04f - z0 - .025f, -open) );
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
// Solid straight flight climbing along -d of the frame.
void Flight( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, int risers, float rise, float tread, string mat, string style )
{
	B( style ); float slope = rise / tread;
	for ( int i = 0; i < risers; i++ )
	{
		float d0 = -i * tread, d1 = d0 - tread, zi = z + i * rise, zt = zi + rise; FQ( f, mat, V3( a0, d0, zi ), V3( a1, d0, zi ), V3( a1, d0, zt ), V3( a0, d0, zt ) ); if ( i == risers - 1 ) break;
		float b0 = z - d0 * slope - .17f, b1 = b0 + rise; FQ( f, mat, V3( a0, d0, zt ), V3( a1, d0, zt ), V3( a1, d1, zt ), V3( a0, d1, zt ) ); FQ( f, mat, V3( a0, d1, b1 ), V3( a1, d1, b1 ), V3( a1, d0, b0 ), V3( a0, d0, b0 ) );
		FQ( f, mat, V3( a1, d0, b0 ), V3( a1, d1, b1 ), V3( a1, d1, zt ), V3( a1, d0, zt ) ); FQ( f, mat, V3( a0, d1, b1 ), V3( a0, d0, b0 ), V3( a0, d0, zt ), V3( a0, d1, zt ) );
		B( "black" ); OB( f, METAL, a0 + .04f, a1 - .04f, d0 - .05f, d0 + .012f, zt - .025f, zt + .004f ); B( style );
	}
}
void Top( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, V3( x0, y0, z ), V3( x1, y0, z ), V3( x1, y1, z ), V3( x0, y1, z ) );
void Under( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, V3( x0, y1, z ), V3( x1, y1, z ), V3( x1, y0, z ), V3( x0, y0, z ) );
void Holed( Action<float, float, float, float> q, float x0, float x1, float y0, float y1, float hx0, float hx1, float hy0, float hy1 ) { if ( hy0 > y0 ) q( x0, x1, y0, hy0 ); if ( y1 > hy1 ) q( x0, x1, hy1, y1 ); if ( hx0 > x0 ) q( x0, hx0, hy0, hy1 ); if ( x1 > hx1 ) q( hx1, x1, hy0, hy1 ); }
void Skirt( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, string st = "white" ) { B( st ); OB( f, PLAIN, a0, a1, 0, .018f, z, z + .13f ); }
// ---------- Ironvale's own models (docs/KIT_GUIDE.md). yaw is the way a piece looks; wall pieces stand with their back at x, y ----------
float YawOf( Vector3 n ) => MathF.Atan2( n.y, n.x ) * 180 / MathF.PI;
GameObject K( string choices, float x, float y, float z, float yaw, float near = 6, bool solid = true ) => KitAny( choices, new Vector3( x, y, z ), yaw + 90, root, near, solid );
var kit = new Dictionary<string, (string c, float back, float up)>
{
	["office_chair"] = ("chair_office_task:green chair_office_task", 0, 0), ["cash_register"] = ("cash_register:grey cash_register", 0, 0), ["timber_park_bench"] = ("bench_park_cast bench_park_cast:old", 0, 0), ["upholstered_sofa"] = ("sofa_tuxedo:teal sofa_club:oxblood", 0, 0), ["upholstered_armchair"] = ("armchair_wing armchair_club", 0, 0), ["wooden_chair"] = ("chair_spindle:walnut", 0, 0),
	["fire_extinguisher"] = ("extinguisher_wall", .07f, -.8f), ["pallet"] = ("pallet_timber pallet_timber:grey pallet_timber:teak", 0, 0), ["woodencrate_01"] = ("crate_slatted crate_slatted:grey crate_slatted:teak", 0, 0), ["woodencrate_02"] = ("crate_packing crate_packing:grey crate_packing:green", 0, 0), ["oil_drum_a"] = ("drum_steel:sky drum_plastic", 0, 0), ["park_bin"] = ("bin_square:red", 0, 0),
	["coffeetablea"] = ("table_coffee_frame:brass table_coffee_oval", 0, 0), ["toolchest"] = ("cabinet_tools cabinet_tools:navy", 0, 0),
};
GameObject Sub( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Rotation? rot = null, bool solid = true, Color? tint = null )
{	// engine furniture named in the lists below becomes ours
	if ( !kit.TryGetValue( id.Split( '/' ).Last().Replace( ".vmdl", "" ), out var k ) ) return Put( id, at, yaw, parent, scale, rot, solid, tint ); return KitAny( k.c, at - Rotation.FromYaw( yaw ).Forward * k.back + Vector3.Up * k.up, yaw + 90, parent, 5, solid );
}
void Troffer( float x, float y, float z, bool lamp, float radius = 6.5f, float power = 1.3f )
{
	KitPut( "light_panel", new Vector3( x, y, z ), 0, root, null, 1, null, false ); if ( lamp ) { }
}
void Downpipe( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z0, float z1, string st = "pipe" )
{
	B( st ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .09f, z1 ), .05f ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .26f, z0 + .03f ), .05f ); for ( float z = z0 + 1.2f; z < z1; z += 2.4f ) { Tube( METAL, At( f, a, .09f, z ), At( f, a, .09f, z + .07f ), .062f ); OB( f, METAL, a - .08f, a + .08f, 0, .03f, z, z + .07f ); }
	OB( f, METAL, a - .17f, a + .17f, .0f, .24f, z1, z1 + .28f );
}
void Coping( Vector2[] path, float z, string st, string mat, float t = .35f, float over = .06f, bool closed = false ) { B( st ); Sweep( mat, new Vector2[] { new( -t - over, z ), new( over, z ), new( over, z + .09f ), new( -t / 2, z + .13f ), new( -t - over, z + .09f ), new( -t - over, z ) }, path, closed ); }
const float DH = 2.845f, HW = .711f;   // rough opening for the door kit
const string COPPER = "roof_metal_panels_copper_hs", SEAM = "roof_metal_panels_a1_hs", RIB = MS + "metal/corrugated_wall_b_rust_blend.vmat", CMU = MS + "wall/block_a2.vmat", TERRAZZO = "floor_tile_02", HERR = "woodfloorherringbonea", GRASS = "floor_grass_a", DIAMOND = "steel_diamond_plate_blend_a", TIMBER = "wood_a";
await Mats( COPPER, SEAM, RIB, CMU, TERRAZZO, HERR, GRASS, TACTILE );
await Models( $@"{S}doors/doorframes/doorframe_metal_double.vmdl {S}doors/doorframes/doorframe_double.vmdl {S}industrial/industrial_light/industrial_light.vmdl {S}industrial/industrial_strip_light/industrial_strip_light.vmdl {S}industrial/wall_light/wall_light.vmdl sconce_wall_light fire_exit_light fireexitsign aircon_unit_large_128x64_a ticket_machine
{S}bathroom/sink/sink_02.vmdl {S}bathroom/bathroomprops/soap_dispenser/soap_dispenser.vmdl {S}street/parking_bollard/parking_bollard.vmdl {S}street/cctv/cctv.vmdl skip ibc_water_tank vista_car vista_pickup vista_van vista_truck beech_hedge_40x128 beech_bush_regular_small summer_flowers_01 oak_tree_3 models/ironvale_kit/oak_tree_plaza_round.vmdl models/ironvale_kit/oak_tree_plaza_spread.vmdl
{S}office/office_chair/office_chair.vmdl {S}office/computer_monitor_01/computer_monitor_01.vmdl {S}office/desk_lamp/desk_lamp.vmdl {S}office/computer_keyboard/computer_keyboard.vmdl office_desk {S}home/wooden_table_02/wooden_table_02.vmdl {S}home/wooden_chair/wooden_chair.vmdl {S}home/clock_01/clock_01.vmdl {S}home/plastic_chair/plastic_chair.vmdl
{S}street/book_01/books_01.vmdl {S}street/book_01/books_05.vmdl book_01 book_02 modern_shelving_a6 cabinet_a3 toolchest {S}industrial/parts_drawers/parts_drawers.vmdl {S}industrial/lockers/locker_group_01.vmdl {S}vehicles/wheels/car_tyre/tyre.vmdl {S}vehicles/wheels/car_tyre/tyre_with_rim.vmdl {S}industrial/gas_cylinder_tall/gas_cylinder_tall.vmdl {S}warehouse/oil_drums/oil_drum_a.vmdl
{S}warehouse/woodencrates/woodencrate_01.vmdl {S}warehouse/woodencrates/woodencrate_02.vmdl {S}kitchen/beer_keg/beer_cask.vmdl beer_bottle {S}kitchen/packaged_food/can_long.vmdl {S}kitchen/cola_can/cola_can.vmdl {S}shop/shopping_basket/shopping_basket.vmdl {S}street/postbox/postbox.vmdl {S}park/park_bin/park_bin.vmdl {S}street/traffic_cone/traffic_cone.vmdl" );
repeat[SEAM] = 3.2f; repeat[COPPER] = 3.2f; repeat[TERRAZZO] = 2.4f; repeat[HERR] = 2.4f; repeat[GRASS] = 4; repeat[TIMBER] = 1.6f; repeat[RIB] = 3.25f;
foreach ( var (k, r, g, b, s, so) in new[] { ("granite", .36f, .35f, .34f, 0f, true), ("truss", .13f, .23f, .25f, 0, true), ("deck", .74f, .76f, .77f, 0, true), ("roof", .52f, .55f, .57f, 0, true), ("hallwall", .84f, .83f, .79f, 0, true), ("dado", .20f, .23f, .26f, 0, true), ("acoustic", .30f, .24f, .19f, 0, true), ("floor", .80f, .79f, .77f, 0, true), ("line", .90f, .66f, .08f, 0, false), ("navy", .07f, .12f, .20f, 0, true), ("gold", .72f, .52f, .22f, 0, true), ("asph", .92f, .92f, .94f, 0, true), ("plaza", .74f, .72f, .68f, 0, true),
	("silver", .62f, .65f, .67f, 0, true), ("carpet", .22f, .08f, .08f, 0, true), ("canopy", .86f, .87f, .88f, 0, true), ("flute", .52f, .62f, .66f, 0, true), ("steelred", .42f, .08f, .05f, 0, true), ("brickred", 1f, .82f, .74f, 0, true), ("brickdark", .72f, .62f, .58f, 0, true), ("brickbuff", .92f, .74f, .50f, 0, true), ("innerbrick", .92f, .86f, .80f, 0, true), ("whitebrick", .90f, .88f, .84f, 0, true), ("iron", .09f, .11f, .11f, 40f, true), ("beam", .62f, .50f, .38f, 0, true), ("boards", .92f, .86f, .78f, 0, true), ("under", .56f, .47f, .38f, 0, true), ("grass", .9f, .95f, .85f, 0, true), ("neonr", 1f, .06f, .22f, 0, false), ("neonb", .08f, .35f, 1f, 0, false), ("neona", 1f, .42f, .05f, 0, false), ("copper", .34f, .56f, .47f, 0, true), ("books", .5f, .2f, .14f, 0, false), ("books2", .14f, .22f, .34f, 0, false), ("books3", .5f, .42f, .25f, 0, false), ("books4", .15f, .26f, .17f, 0, false), ("oak", .80f, .58f, .38f, 0, true), ("hose", .02f, .02f, .02f, 40f, false), ("stationred", .62f, .04f, .03f, 0, true), ("limesmooth", .95f, .92f, .86f, 40f, true), ("coppertrim", .30f, .46f, .40f, 0, true), ("copperdome", .34f, .56f, .47f, 40f, true), ("water", .35f, .6f, .65f, 0, false), ("steelgreen", .10f, .17f, .16f, 0, true), ("rubber", .05f, .05f, .05f, 40f, true) } ) styles[k] = (new Color( r, g, b ), s, so);

// ---------- block set-up ----------
var partFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/dt_halls_parts.txt" ); string parts = System.IO.File.Exists( partFile ) ? System.IO.File.ReadAllText( partFile ).Trim() : "ABC";
GameObject whole = parts.Length >= 3 ? null : scene.GetAllObjects( true ).FirstOrDefault( g => g.Name == "Downtown Halls" && g.Parent == scene ); whole ??= Root( "Downtown Halls" );
var report = new List<object>();
void Begin( string name ) { foreach ( var g in whole.Children.Where( c => c.Name == name ).ToArray() ) g.DestroyImmediate(); root = new GameObject( true, name ); root.Parent = whole; root.Tags.Add( "world" ); textRoot = new GameObject( true, "Signs" ); textRoot.Parent = root; doors = new GameObject( true, "Doors" ); doors.Parent = root; buckets.Clear(); glazedLeaves.Clear(); }
void End( string name )
{
	foreach ( var (st, hinge, dir, w, h, open) in glazedLeaves )
	{
		faces = new(); var k = new GameObject( true, "Glazed door" ); k.Parent = doors; var f = (Vector3.Zero + hinge.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float z = hinge.z;
		OB( f, PLAIN, 0, .1f, -.022f, .022f, z, z + h ); OB( f, PLAIN, w - .1f, w, -.022f, .022f, z, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z + h - .1f, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z, z + .26f ); OB( f, METAL, w - .075f, w - .05f, -.075f, .075f, z + .85f, z + 1.3f );
		var a = Flush( "Leaf", k, true, 0, styles[st].c ); OB( f, GLASS, .1f, w - .1f, -.004f, .004f, z + .26f, z + h - .1f ); var b = Flush( "Leaf glass", k, true ); a.Static = b.Static = false; var pa = a.GameObject.WorldPosition; var pb = b.GameObject.WorldPosition;
		k.WorldPosition = hinge * U; a.GameObject.WorldPosition = pa; b.GameObject.WorldPosition = pb; k.WorldRotation = Rotation.FromYaw( open ); Hinge( k, -open );
	}
	glazedLeaves.Clear(); int n = 0; var zones = new Dictionary<string, GameObject>();
	foreach ( var (key, list) in buckets )
	{
		cancellationToken.ThrowIfCancellationRequested(); if ( list.Count == 0 ) continue; var part = key.Split( '|' ); var s = styles[part[1]]; if ( !zones.TryGetValue( part[0], out var zone ) ) { zones[part[0]] = zone = new GameObject( true, part[0] ); zone.Parent = root; } n += list.Count;
		for ( int i = 0; i < list.Count; i += 4500 ) { faces = list.Skip( i ).Take( 4500 ).ToList(); Flush( part[1], zone, s.solid, s.smooth, s.c, part[1] is not ("glass" or "emit" or "joint" or "paint" or "red" or "line" or "neonr" or "neonb" or "neona" or "hose") ); }
	}
	buckets.Clear(); report.Add( new { name, faces = n, objects = scene.GetAllObjects( true ).Count( g => g.IsAncestor( root ) ), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = (int)clock.Elapsed.TotalSeconds } );
}
// Shared window with thin glazing bars and clear glass: rooms behind it are real.
void Sash( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, int nx, int ny, string frame, float set = .16f, string glass = GLASS, float w = .055f, float g = .03f )
{
	float d1 = -set, d0 = -set - .07f; void VB( float a, float b, float p, float q, float lo, float hi ) { FQ( f, PLAIN, V3( a, q, lo ), V3( b, q, lo ), V3( b, q, hi ), V3( a, q, hi ) ); FQ( f, PLAIN, V3( b, p, lo ), V3( a, p, lo ), V3( a, p, hi ), V3( b, p, hi ) ); FQ( f, PLAIN, V3( b, q, lo ), V3( b, p, lo ), V3( b, p, hi ), V3( b, q, hi ) ); FQ( f, PLAIN, V3( a, p, lo ), V3( a, q, lo ), V3( a, q, hi ), V3( a, p, hi ) ); }
	void HB( float a, float b, float p, float q, float lo, float hi ) { FQ( f, PLAIN, V3( a, q, lo ), V3( b, q, lo ), V3( b, q, hi ), V3( a, q, hi ) ); FQ( f, PLAIN, V3( b, p, lo ), V3( a, p, lo ), V3( a, p, hi ), V3( b, p, hi ) ); FQ( f, PLAIN, V3( a, q, hi ), V3( b, q, hi ), V3( b, p, hi ), V3( a, p, hi ) ); FQ( f, PLAIN, V3( a, p, lo ), V3( b, p, lo ), V3( b, q, lo ), V3( a, q, lo ) ); }
	B( frame ); VB( a0, a0 + w, d0, d1, z0, z1 ); VB( a1 - w, a1, d0, d1, z0, z1 ); HB( a0 + w, a1 - w, d0, d1, z0, z0 + w ); HB( a0 + w, a1 - w, d0, d1, z1 - w, z1 );
	for ( int i = 1; i < nx; i++ ) { float c = a0 + (a1 - a0) * i / nx; VB( c - g / 2, c + g / 2, d0 + .012f, d1 - .012f, z0 + w, z1 - w ); } for ( int i = 1; i < ny; i++ ) { float c = z0 + (z1 - z0) * i / ny; HB( a0 + w, a1 - w, d0 + .016f, d1 - .016f, c - g / 2, c + g / 2 ); }
	B( "glass" ); float m = (d0 + d1) / 2; FQ( f, glass, V3( a0 + w, m + .003f, z0 + w ), V3( a1 - w, m + .003f, z0 + w ), V3( a1 - w, m + .003f, z1 - w ), V3( a0 + w, m + .003f, z1 - w ) ); FQ( f, glass, V3( a1 - w, m - .003f, z0 + w ), V3( a0 + w, m - .003f, z0 + w ), V3( a0 + w, m - .003f, z1 - w ), V3( a1 - w, m - .003f, z1 - w ) );
}
// Arched head set into a rectangular opening: spandrels in wall material both sides, soffit, and a raised ring outside.
void Arch( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float zt, float rise, float t, string mo, string mi, string so, string si, string ring, string sr, float rw = .24f, float proj = .035f, int seg = 6 )
{
	float c = (a0 + a1) / 2, h = (a1 - a0) / 2; Vector2 P( int i ) { float q = MathF.PI * i / seg; if ( rise >= h * .8f ) return new( c - h * MathF.Cos( q ), zt - rise + rise * MathF.Sin( q ) ); float x = -h + 2 * h * i / seg, R = (h * h + rise * rise) / (2 * rise); return new( c + x, zt - R + MathF.Sqrt( R * R - x * x ) ); }
	Vector2 Out( int i ) { var p = P( i ); var a = P( Math.Max( i - 1, 0 ) ); var b = P( Math.Min( i + 1, seg ) ); var e = (b - a).Normal; return p + new Vector2( -e.y, e.x ) * rw; }
	for ( int i = 0; i < seg; i++ )
	{
		var p = P( i ); var q = P( i + 1 ); var op = Out( i ); var oq = Out( i + 1 ); B( so ); FQ( f, mo, V3( p.x, 0, p.y ), V3( q.x, 0, q.y ), V3( q.x, 0, zt + .001f ), V3( p.x, 0, zt + .001f ) ); FQ( f, mo, V3( p.x, -t, p.y ), V3( q.x, -t, q.y ), V3( q.x, 0, q.y ), V3( p.x, 0, p.y ) );
		if ( mi != null ) { B( si ); FQ( f, mi, V3( q.x, -t, q.y ), V3( p.x, -t, p.y ), V3( p.x, -t, zt + .001f ), V3( q.x, -t, zt + .001f ) ); }
		B( sr ); FQ( f, ring, V3( p.x, proj, p.y ), V3( q.x, proj, q.y ), V3( oq.x, proj, oq.y ), V3( op.x, proj, op.y ) ); FQ( f, ring, V3( op.x, proj, op.y ), V3( oq.x, proj, oq.y ), V3( oq.x, 0, oq.y ), V3( op.x, 0, op.y ) ); FQ( f, ring, V3( p.x, 0, p.y ), V3( q.x, 0, q.y ), V3( q.x, proj, q.y ), V3( p.x, proj, p.y ) );
	}
}
// A leaf that slides when used. Build it in its closed place; `shift` is where it goes when open.
void Slide( string name, Vector3 at, Vector3 shift, bool open, params (string style, bool solid, Action draw)[] bits )
{
	var k = new GameObject( true, name ); k.Parent = doors; k.WorldPosition = at * U; foreach ( var (st, so, draw) in bits ) { faces = new(); draw(); var m = Flush( st, k, so, 0, styles[st].c ); if ( m != null ) m.Static = false; }
	faces = new(); if ( open ) k.WorldPosition += shift * U; var d = k.Components.Create<Sandbox.Mapping.Door>(); d.Mode = Sandbox.Mapping.Door.DoorMode.Sliding; d.SlideOffset = (open ? shift * -1 : shift) * U; d.Speed = 90; d.AutoClose = false; doorCount++;
}
// Framed vertical-lift door behind an opening, with guides up the inside face of the wall.
void LiftDoor( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, float h, float t, bool open, string st, string no )
{
	float l = a0 - .12f, r = a1 + .12f, d1 = -t - .08f, d0 = d1 - .1f; int nc = Math.Max( 2, (int)MathF.Round( (a1 - a0) / 1.9f ) ); float w = (r - l) / nc;
	Slide( "Vehicle door " + no, At( f, (a0 + a1) / 2, d0, z ), Vector3.Up * (h - .25f), open, (st, true, () =>
	{
		for ( int i = 0; i <= nc; i++ ) OB( f, METAL, Math.Clamp( l + w * i - .06f, l, r - .12f ), Math.Clamp( l + w * i + .06f, l + .12f, r ), d0, d1, z, z + h + .1f ); foreach ( float q in new[] { 0f, h * .33f, h * .52f, h - .04f } ) OB( f, METAL, l, r, d0 + .01f, d1 - .01f, z + q, z + q + .14f );
		foreach ( var (q0, q1) in new[] { (.14f, h * .33f), (h * .52f + .14f, h - .04f) } ) { FQ( f, RIB, V3( l, d1 - .035f, z + q0 ), V3( r, d1 - .035f, z + q0 ), V3( r, d1 - .035f, z + q1 ), V3( l, d1 - .035f, z + q1 ) ); FQ( f, RIB, V3( r, d0 + .035f, z + q0 ), V3( l, d0 + .035f, z + q0 ), V3( l, d0 + .035f, z + q1 ), V3( r, d0 + .035f, z + q1 ) ); }
	}), ("glass", true, () => OB( f, GLASS, l + .06f, r - .06f, d0 + .045f, d0 + .055f, z + h * .33f + .14f, z + h * .52f )), ("yellow", false, () => OB( f, METAL, l, r, d0 - .004f, d1 + .004f, z + .002f, z + .12f )) );
	B( "black" ); foreach ( float a in new[] { l - .1f, r } ) { OB( f, METAL, a, a + .1f, d0 - .03f, -t, z, z + 2 * h ); } OB( f, METAL, l - .1f, r + .1f, d0 - .32f, -t, z + 2 * h, z + 2 * h + .26f );
	B( "yellow" ); foreach ( float a in new[] { a0 - .2f, a1 } ) OB( f, METAL, a, a + .2f, 0, .06f, z - .1f, z + 1.4f ); B( "black" ); OB( f, METAL, a0 - .2f, a1 + .2f, 0, .1f, z + h, z + h + .22f ); foreach ( float a in new[] { a0 - .2f, a1 } ) OB( f, METAL, a, a + .2f, 0, .06f, z + 1.4f, z + h );
}
void DoubleAt( float x, float y, float z, float yaw, string leaf, bool metal, float open, Color? tint = null )
{
	Put( S + (metal ? "doors/doorframes/doorframe_metal_double.vmdl" : "doors/doorframes/doorframe_double.vmdl"), V3( x, y, z ), yaw, doors, 1, null, true, tint ); var side = Rotation.FromYaw( yaw ).Left;
	foreach ( int s in new[] { 1, -1 } ) { var g = Put( leaf, V3( x, y, z ) + side * 1.215f * s, yaw + (s > 0 ? 0 : 180) + open * s, doors, 1, null, true, tint ); foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; Hinge( g, open == 0 ? 95 * s : -open * s ); }
}
void Lay( string m, float x0, float x1, float y0, float y1, float z, float cell = 12 ) { for ( float x = x0; x < x1 - .01f; x += cell ) for ( float y = y0; y < y1 - .01f; y += cell ) Top( m, x, MathF.Min( x + cell, x1 ), y, MathF.Min( y + cell, y1 ), z ); }
void Mark( float x0, float x1, float y0, float y1, float z, string st = "paint" ) { B( st ); Top( PLAIN, MathF.Min( x0, x1 ), MathF.Max( x0, x1 ), MathF.Min( y0, y1 ), MathF.Max( y0, y1 ), z ); }
void WellLit( GameObject g ) { var r = g.Components.Get<ModelRenderer>(); if ( r.Model.MaterialGroupCount > 1 ) r.MaterialGroup = r.Model.GetMaterialGroupName( 1 ); }
void Solid( Vector3 lo, Vector3 hi, float yaw = 0 ) { var g = new GameObject( true, "Collision" ); g.Parent = root; g.Tags.Add( "world" ); g.WorldPosition = (lo + hi) / 2 * U; g.WorldRotation = Rotation.FromYaw( yaw ); var c = g.Components.Create<BoxCollider>(); c.Scale = (hi - lo) * U; c.Static = true; }
void Car( string id, float x, float y, float z, float yaw, Color tint ) { Put( id, V3( x, y, z - (id == "vista_car" ? 0 : .039f) ), yaw, root, 1, null, false, tint ); var h = id == "vista_car" ? V3( 2.3f, .85f, .7f ) : id == "vista_truck" ? V3( 2.4f, 1.25f, 1.6f ) : V3( 2.5f, .92f, .9f ); Solid( V3( x, y, z + h.z ) - h, V3( x, y, z + h.z ) + h, yaw ); }
void Bollard( float x, float y, float z ) => KitPut( "bollard_guard", V3( x, y, z ), 0, root );
void Tree( float x, float y, float z, float s ) { Put( "oak_tree_3", V3( x, y, z ), x * 37 % 360, root, s, null, false ); var g = new GameObject( true, "Trunk" ); g.Parent = root; g.WorldPosition = V3( x, y, z ) * U; g.Tags.Add( "world" ); var cap = g.Components.Create<CapsuleCollider>(); cap.Start = Vector3.Zero; cap.End = Vector3.Up * 70; cap.Radius = 6; cap.Static = true; }
void WallLamp( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z, float yaw ) => KitPut( bld == "Court" || bld == "Night club" ? "light_wall_swan" : "light_wall_ship", At( f, a, 0, z ), YawOf( f.n ) + 90, root, bld == "Court" || bld == "Night club" ? null : "grey", 1, null, false );
void HiBay( float x, float y, float z ) => HangAny( bld == "Hall interior" ? "light_deep:red" : bld == "Garage" ? "light_finned:butter" : bld == "Boiler house" ? "light_deep" : "light_deep:grey", V3( x, y, z + .25f ), .95f, root );
void Strip( float x, float y, float z, float yaw = 0 ) => KitPut( "light_tube", V3( x, y, z + .1f ), yaw, root, "grey", 1, null, false );
Color Warm( float p ) => new Color( 1f, .86f, .66f ) * p; Color Cool( float p ) => new Color( 1f, .95f, .88f ) * p;


// =====================================================================================================================
// C4R4  IRONVALE CONVENTION CENTER: bowstring-truss hall 69.6 x 47 m, limestone foyer block on Market Street
// =====================================================================================================================
if ( parts.Contains( 'A' ) )
{
	Begin( "Ironvale Convention Center" ); bld = "Hall";
	const float F = 43.2f, X0 = -218.3f, X1 = -147.5f, YS = -362.6f, YF = -314.4f, YH = -315f, T = .6f, YM = -338.5f, ZB = F + 12.6f, RAD = 57.7f, ZC = F + 19.25f, ZE = F + 13.6f, PAR = .95f, LX = X1 - X0, LY = YF - YS, BAY = LX / 7;
	float RZ( float y ) { float d = y - YM; return ZC - (RAD - MathF.Sqrt( RAD * RAD - d * d )); }
	var west = Fr( X0, YF, -1, 0 ); var east = Fr( X1, YS, 1, 0 ); var south = Fr( X0, YS, 0, -1 );
	// ---- west gable to Union Avenue: seven tall windows between fluted piers
	float wp = LY / 7; var wo = new List<(float, float, float, float)>(); for ( int i = 0; i < 7; i++ ) wo.Add( (wp * (i + .5f) - 2.05f, wp * (i + .5f) + 2.05f, F + 1.4f, F + 11.4f) );
	Wall( west, LY, F - .6f, ZE, T, STONE, PLASTER, "lime", "hallwall", wo.ToArray() );
	foreach ( var (a0, a1, z0, z1) in wo )
	{
		Sash( west, a0, a1, z0, z0 + 4.3f, 4, 4, "bronze", .3f, GLASS, .08f, .045f ); Sash( west, a0, a1, z0 + 5.3f, z1, 4, 4, "bronze", .3f, GLASS, .08f, .045f ); B( "bronze" ); OB( west, METAL, a0, a1, -.42f, -.26f, z0 + 4.3f, z0 + 5.3f );
		for ( int k = 0; k < 4; k++ ) { float w = (a1 - a0) / 4, l = a0 + w * k; OB( west, METAL, l + .12f, l + w - .12f, -.26f, -.22f, z0 + 4.42f, z0 + 5.18f ); OB( west, METAL, l + .3f, l + w - .3f, -.22f, -.18f, z0 + 4.6f, z0 + 5.0f ); }
		B( "lime" ); OB( west, PLASTER, a0 - .1f, a1 + .1f, -.3f, .14f, z0 - .2f, z0 ); OB( west, PLASTER, a0 + .3f, a1 - .3f, 0, .05f, F + .95f, z0 - .32f );
	}
	void Pier( (Vector3 o, Vector3 u, Vector3 n) f, float c, float w, float z0, float z1, float d )
	{	// fluted deco pier with a stepped foot and a plain cap block
		B( "granite" ); OB( f, STONE, c - w / 2 - .06f, c + w / 2 + .06f, 0, d + .1f, z0 - .5f, z0 + .75f ); B( "lime" ); OB( f, STONE, c - w / 2, c + w / 2, 0, d, z0 + .75f, z1 ); int n = 4; float g = w / n; for ( int i = 0; i < n; i++ ) OB( f, PLASTER, c - w / 2 + g * i + .035f, c - w / 2 + g * (i + 1) - .035f, d, d + .06f, z0 + 1.0f, z1 - .55f );
		OB( f, PLASTER, c - w / 2 - .05f, c + w / 2 + .05f, d, d + .1f, z1 - .42f, z1 - .1f ); OB( f, PLASTER, c - w / 2 + .1f, c + w / 2 - .1f, d + .06f, d + .13f, z1 - .36f, z1 - .16f );
	}
	for ( int i = 0; i <= 7; i++ ) Pier( west, Math.Clamp( wp * i, .7f, LY - .7f ), 1.4f, F, F + 12.1f, .3f );
	B( "granite" ); for ( int i = 0; i < 7; i++ ) { float a = MathF.Max( wp * i, .7f ) + .76f, b = MathF.Min( wp * (i + 1), LY - .7f ) - .76f; OB( west, STONE, a, b, 0, .07f, F - .5f, F + .7f ); }
	B( "lime" ); OB( west, PLASTER, -.0f, LY, 0, .5f, F + 12.1f, F + 12.35f ); OB( west, PLASTER, 0, LY, 0, .36f, F + 12.35f, F + 12.7f );
	void Gable( (Vector3 o, Vector3 u, Vector3 n) f, string m, string st )
	{
		const int N = 28; for ( int i = 0; i < N; i++ )
		{
			float a = LY * i / N, b = LY * (i + 1) / N, p = RZ( YS + a ) + PAR, q = RZ( YS + b ) + PAR; B( st ); FQ( f, m, V3( a, 0, ZE ), V3( b, 0, ZE ), V3( b, 0, q ), V3( a, 0, p ) ); B( "hallwall" ); FQ( f, PLASTER, V3( b, -T, ZE ), V3( a, -T, ZE ), V3( a, -T, p ), V3( b, -T, q ) );
			B( "lime" ); FQ( f, PLASTER, V3( a, .14f, p ), V3( b, .14f, q ), V3( b, -T - .1f, q ), V3( a, -T - .1f, p ) ); FQ( f, PLASTER, V3( a, .14f, p - .4f ), V3( b, .14f, q - .4f ), V3( b, .14f, q ), V3( a, .14f, p ) ); FQ( f, PLASTER, V3( a, 0, p - .4f ), V3( b, 0, q - .4f ), V3( b, .14f, q - .4f ), V3( a, .14f, p - .4f ) );
			FQ( f, PLASTER, V3( b, -T - .1f, q - .2f ), V3( a, -T - .1f, p - .2f ), V3( a, -T - .1f, p ), V3( b, -T - .1f, q ) ); FQ( f, PLASTER, V3( a, .07f, p - .75f ), V3( b, .07f, q - .75f ), V3( b, .07f, q - .6f ), V3( a, .07f, p - .6f ) ); FQ( f, PLASTER, V3( a, .07f, p - .6f ), V3( b, .07f, q - .6f ), V3( b, 0, q - .6f ), V3( a, 0, p - .6f ) );
		}
	}
	Gable( west, STONE, "lime" ); Gable( east, BRICK_C, "buff" ); Text( "IRONVALE CONVENTION CENTER", At( west, LY / 2, .06f, F + 14.6f ), west.n, 1.15f, new Color( .13f, .11f, .09f ), "Georgia" ); Text( "HALL ONE", At( west, LY / 2, .06f, F + 17.2f ), west.n, .7f, new Color( .13f, .11f, .09f ), "Georgia" );
	// ---- east end: three vehicle doors with clerestory lights, two personnel doors
	float ep = LY / 5; var eo = new List<(float, float, float, float)>(); for ( int i = 0; i < 5; i++ ) eo.Add( (ep * (i + .5f) - 3.1f, ep * (i + .5f) + 3.1f, F + 7.9f, F + 11.6f) ); for ( int i = 1; i < 4; i++ ) eo.Add( (ep * (i + .5f) - 3.8f, ep * (i + .5f) + 3.8f, F, F + 6.4f) ); eo.Add( (6.6f - HW, 6.6f + HW, F, F + DH) ); eo.Add( (LY - 6.6f - HW, LY - 6.6f + HW, F, F + DH) );
	Wall( east, LY, F - .6f, ZE, T, BRICK_C, PLASTER, "buff", "hallwall", eo.ToArray() );
	for ( int i = 0; i < 5; i++ ) { var (a0, a1, z0, z1) = eo[i]; Sash( east, a0, a1, z0, z1, 6, 3, "bronze", .3f, GLASS, .08f, .045f ); SillLintel( east, a0, a1, z0, z1, "lime", PLASTER, .35f, .15f ); }
	for ( int i = 1; i < 4; i++ ) { float c = ep * (i + .5f); LiftDoor( east, c - 3.8f, c + 3.8f, F, 6.4f, T, i != 1, "navy", $"{i}" ); Text( $"{i}", At( east, c, .12f, F + 6.98f ), east.n, .55f, Color.White ); foreach ( int s in new[] { -1, 1 } ) { var p = At( east, c + s * 4.35f, .6f, F ); Bollard( p.x, p.y, F ); } }
	for ( int i = 0; i <= 5; i++ ) { float c = Math.Clamp( ep * i, .6f, LY - .6f ); B( "buff" ); OB( east, BRICK_C, c - .55f, c + .55f, 0, .22f, F - .5f, F + 12.1f ); B( "lime" ); OB( east, PLASTER, c - .6f, c + .6f, 0, .28f, F + 12.1f, F + 12.5f ); OB( east, PLASTER, c - .6f, c + .6f, 0, .27f, F - .5f, F + .5f ); }
	B( "lime" ); OB( east, PLASTER, 0, LY, 0, .2f, F + 12.5f, F + 12.8f ); foreach ( float a in new[] { 6.6f, LY - 6.6f } ) { var p = At( east, a, -T / 2, F ); DoorAt( p.x, p.y, F, 0, "metaldoor04a", S + "doors/doorframes/doorframe_metal_single.vmdl", 0, new Color( .3f, .34f, .4f ) ); WallLamp( east, a + 1.15f, F + 2.6f, 0 ); Put( "fire_exit_light", At( east, a, -T - .2f, F + DH + .1f ), 90, root, 1, null, false ); Sub( S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", At( east, a + 1.2f, -T - .12f, F + .8f ), 180, root ); }
	Text( "HALL ONE  VEHICLE ENTRANCE", At( east, LY / 2, .03f, F + 14.2f ), east.n, .8f, new Color( .16f, .13f, .1f ), "Poppins" );
	// ---- south side: piers at the trusses, high windows, one more vehicle door, three openings from the dock
	float[] tr = Enumerable.Range( 0, 8 ).Select( i => BAY * i ).ToArray(); var so = new List<(float, float, float, float)>(); for ( int i = 0; i < 7; i++ ) so.Add( (tr[i] + BAY / 2 - 2.9f, tr[i] + BAY / 2 + 2.9f, F + 8.6f, F + 11.6f) );
	float vc = tr[5] + BAY / 2; so.Add( (vc - 3.8f, vc + 3.8f, F, F + 6.4f) ); so.Add( (41.6f, 46.8f, F, F + 4.2f) ); so.Add( (tr[6] + BAY / 2 - HW, tr[6] + BAY / 2 + HW, F, F + DH) );
	Wall( south, LX, F - .6f, F + 14.8f, T, BRICK_C, PLASTER, "buff", "hallwall", so.ToArray() ); for ( int i = 0; i < 7; i++ ) { var (a0, a1, z0, z1) = so[i]; Sash( south, a0, a1, z0, z1, 6, 2, "bronze", .3f, GLASS, .08f, .045f ); SillLintel( south, a0, a1, z0, z1, "lime", PLASTER, .35f, .15f ); }
	LiftDoor( south, vc - 3.8f, vc + 3.8f, F, 6.4f, T, true, "navy", "4" ); Text( "4", At( south, vc, .12f, F + 6.98f ), south.n, .55f, Color.White ); foreach ( int s in new[] { -1, 1 } ) { var p = At( south, vc + s * 4.35f, .6f, F ); Bollard( p.x, p.y, F ); }
	{ var p = At( south, tr[6] + BAY / 2, -T / 2, F ); DoorAt( p.x, p.y, F, -90, "metaldoor04a", S + "doors/doorframes/doorframe_metal_single.vmdl", 0, new Color( .3f, .34f, .4f ) ); WallLamp( south, tr[6] + BAY / 2 + 1.2f, F + 2.6f, -90 ); }
	for ( int i = 0; i < 8; i++ ) { float c = Math.Clamp( tr[i], .6f, LX - .6f ); B( "buff" ); OB( south, BRICK_C, c - .55f, c + .55f, 0, .22f, F - .5f, F + 13.2f ); B( "lime" ); OB( south, PLASTER, c - .6f, c + .6f, 0, .28f, F + 13.2f, F + 13.5f ); OB( south, PLASTER, c - .6f, c + .6f, 0, .27f, F - .5f, F + .5f ); if ( i is > 0 and < 7 ) Downpipe( south, c + .85f, i < 5 ? F + 6.7f : F, F + 13.6f, "darkpipe" ); }
	B( "lime" ); OB( south, PLASTER, 0, LX, 0, .16f, F + 13.75f, F + 14f ); Coping( new Vector2[] { new( X0, YS ), new( X1, YS ) }, F + 14.8f, "lime", PLASTER, T );
	// ---- north wall of the hall, shared with the foyer (built in three lengths so each side gets its own finish)
	(Vector3, Vector3, Vector3) NF( float xb ) => Fr( xb, YF, 0, 1 ); const float CW = -201, CE = -165, WT = F + 9.0f, CT = F + 11.6f;
	var hallDoors = new[] { -192f, -183f, -174f }; float[] ho = hallDoors.Select( x => CE - x ).ToArray();
	Wall( NF( X1 ), X1 - CE, F - .3f, F + 14.8f, T, null, PLASTER, "hallwall", "hallwall" ); Wall( NF( CW ), CW - X0, F - .3f, F + 14.8f, T, null, PLASTER, "hallwall", "hallwall" );
	B( "wall" ); foreach ( var (xb, l) in new[] { (X1, X1 - CE), (CW, CW - X0) } ) { FQ( NF( xb ), PLASTER, V3( 0, 0, F - .3f ), V3( l, 0, F - .3f ), V3( l, 0, WT ), V3( 0, 0, WT ) ); B( "lime" ); FQ( NF( xb ), STONE, V3( 0, 0, WT ), V3( l, 0, WT ), V3( l, 0, F + 14.8f ), V3( 0, 0, F + 14.8f ) ); B( "wall" ); }
	Wall( NF( CE ), CE - CW, F - .3f, CT + .9f, T, PLASTER, PLASTER, "wall", "hallwall", ho.Select( a => (a - 1.32f, a + 1.32f, F, F + DH) ).Append( (6f, 30f, F + 5.6f, F + 7.4f) ).ToArray() ); Wall( NF( CE ), CE - CW, CT + .9f, F + 14.8f, T, STONE, PLASTER, "lime", "hallwall" );
	Sash( NF( CE ), 6, 30, F + 5.6f, F + 7.4f, 10, 1, "bronze", .2f, GLASS, .07f, .06f ); Coping( new Vector2[] { new( X1, YF ), new( X0, YF ) }, F + 14.8f, "lime", PLASTER, T ); foreach ( float x in hallDoors ) DoubleAt( x, YF - T / 2, F, 90, "metal_door_01a", true, x == -183 ? 100 : 0, new Color( .34f, .24f, .16f ) );
	cancellationToken.ThrowIfCancellationRequested();
	// ---- hall floor, dado, acoustic panels, inner piers
	float xi0 = X0 + T, xi1 = X1 - T, yi0 = YS + T, yi1 = YH; bld = "Hall interior"; B( "floor" ); Lay( CONCR, X0 + .02f, X1 - .02f, YS + .02f, YF + .02f, F );
	B( "joint" ); for ( float x = xi0 + 7.73f; x < xi1 - 1; x += 7.73f ) Top( PLAIN, x - .012f, x + .012f, yi0, yi1, F + .005f ); for ( float y = yi0 + 7.83f; y < yi1 - 1; y += 7.83f ) Top( PLAIN, xi0, xi1, y - .012f, y + .012f, F + .005f );
	Mark( xi0 + 3.0f, xi0 + 3.12f, yi0 + 3, yi1 - 3, F + .008f, "line" ); Mark( xi0 + 3, xi1 - 3, yi1 - 3.12f, yi1 - 3, F + .008f, "line" ); Mark( xi0 + 3, xi1 - 3, yi0 + 3, yi0 + 3.12f, F + .008f, "line" );
	void Dado( (Vector3 o, Vector3 u, Vector3 n) f, float l, params (float, float)[] cut ) { float at = 0; B( "dado" ); foreach ( var (p, q) in cut.OrderBy( c => c.Item1 ).Append( (l, l) ) ) { if ( p - at > .1f ) { OB( f, PLASTER, at, p, 0, .035f, F, F + 1.35f ); OB( f, METAL, at, p, 0, .07f, F + 1.35f, F + 1.42f ); } at = q; } }
	var iw = Fr( xi0, yi0, 1, 0 ); var ie = Fr( xi1, yi1, -1, 0 ); var isf = Fr( xi1, yi0, 0, 1 ); var inn = Fr( xi0, yi1, 0, -1 ); float li = xi1 - xi0, wi = yi1 - yi0;
	Dado( iw, wi ); Dado( ie, wi, eo.Skip( 5 ).Select( o => (LY - T - o.Item2 - .35f, LY - T - o.Item1 + .35f) ).ToArray() ); Dado( isf, li, so.Skip( 7 ).Select( o => (LX - T - o.Item2 - .35f, LX - T - o.Item1 + .35f) ).ToArray() ); Dado( inn, li, hallDoors.Select( x => (x - xi0 - 1.4f, x - xi0 + 1.4f) ).ToArray() );
	for ( int i = 0; i < 7; i++ )
	{	// ribbed acoustic panels on the north wall, split round the gallery window
		float a = tr[i] + .75f - T, b = tr[i + 1] - .75f - T; if ( i == 0 ) a = .3f; if ( i == 6 ) b = li - .3f; bool win = xi0 + b > CE - 30 && xi0 + a < CE - 6; B( "acoustic" ); foreach ( var (z0, z1) in win ? new[] { (F + 3.3f, F + 5.3f), (F + 7.7f, F + 12f) } : new[] { (F + 3.3f, F + 12f) } ) { FQ( inn, RIB, V3( a, .09f, z0 ), V3( b, .09f, z0 ), V3( b, .09f, z1 ), V3( a, .09f, z1 ) ); OB( inn, METAL, a - .03f, b + .03f, 0, .11f, z0 - .06f, z0 ); OB( inn, METAL, a - .03f, b + .03f, 0, .11f, z1, z1 + .06f ); foreach ( float q in new[] { a - .03f, b } ) OB( inn, METAL, q, q + .03f, 0, .11f, z0, z1 ); }
	}
	// ---- six bowstring trusses, purlins, bracing
	for ( int k = 1; k < 7; k++ )
	{
		cancellationToken.ThrowIfCancellationRequested(); float x = X0 + tr[k]; bld = k < 4 ? "Roof steel west" : "Roof steel east"; float Zt( float y ) => RZ( y ) - .46f; const int N = 16; float Y( int i ) => yi0 + (yi1 - yi0) * i / N; B( "hallwall" );
		foreach ( var (y0, y1) in new[] { (yi0, yi0 + .55f), (yi1 - .55f, yi1) } ) OB( Fr( x, y0, 0, -1 ), PLASTER, -.4f, .4f, -(y1 - y0), 0, F, ZB - .28f ); B( "dado" ); foreach ( var (y0, y1) in new[] { (yi0, yi0 + .58f), (yi1 - .58f, yi1) } ) OB( Fr( x, y0, 0, -1 ), PLASTER, -.43f, .43f, -(y1 - y0), 0, F, F + 1.42f );
		B( "truss" ); foreach ( float s in new[] { -.13f, .13f } ) Bar( METAL, V3( x + s, yi0, ZB ), V3( x + s, yi1, ZB ), .09f, .3f );
		for ( int i = 0; i < N; i++ )
		{
			var a = V3( x, Y( i ), Zt( Y( i ) ) ); var b = V3( x, Y( i + 1 ), Zt( Y( i + 1 ) ) ); foreach ( float s in new[] { -.13f, .13f } ) Bar( METAL, a + V3( s, 0, 0 ), b + V3( s, 0, 0 ), .09f, .28f ); if ( i > 0 ) Bar( METAL, V3( x, Y( i ), ZB ), a, .14f, .14f );
			bool left = i < N / 2; Bar( METAL, V3( x, Y( left ? i + 1 : i ), ZB ), V3( x, Y( left ? i : i + 1 ), Zt( Y( left ? i : i + 1 ) ) ), .12f, .12f );
			if ( i > 0 ) foreach ( var g in new[] { V3( x, Y( i ), ZB ), a } ) OB( Fr( x, g.y, 0, -1 ), METAL, -.19f, .19f, -.24f, .24f, g.z - .2f, g.z + .2f );
		}
		foreach ( float y in new[] { yi0 + .3f, yi1 - .3f } ) OB( Fr( x, y, 0, -1 ), METAL, -.3f, .3f, -.3f, .3f, ZB - .28f, ZB - .15f );
	}
	bld = "Roof deck"; B( "truss" ); for ( int j = 0; j <= 16; j++ ) { float y = yi0 + (yi1 - yi0) * j / 16; IBeam( METAL, V3( xi0, y, RZ( y ) - .19f ), V3( xi1, y, RZ( y ) - .19f ), Vector3.Up, .26f, .14f ); }
	foreach ( float y in new[] { YM - 11.75f, YM, YM + 11.75f } ) Bar( METAL, V3( xi0, y, ZB ), V3( xi1, y, ZB ), .12f, .16f );
	foreach ( int k in new[] { 0, 6 } ) for ( int j = 0; j < 4; j++ ) { float x0 = X0 + tr[k] + (k == 0 ? T : 0), x1 = X0 + tr[k + 1] - (k == 6 ? T : 0), y0 = yi0 + wi * j / 4, y1 = yi0 + wi * (j + 1) / 4; Bar( METAL, V3( x0, y0, RZ( y0 ) - .4f ), V3( x1, y1, RZ( y1 ) - .4f ), .07f, .07f ); Bar( METAL, V3( x0, y1, RZ( y1 ) - .42f ), V3( x1, y0, RZ( y0 ) - .42f ), .07f, .07f ); }
	const int RN = 32; for ( int k = 0; k < 7; k++ ) for ( int j = 0; j < RN; j++ )
	{
		float y0 = YS + T * .5f + (LY - T) * j / RN, y1 = YS + T * .5f + (LY - T) * (j + 1) / RN, z0 = RZ( y0 ), z1 = RZ( y1 ), xa = k == 0 ? X0 + .3f : X0 + tr[k], xb = k == 6 ? X1 - .3f : X0 + tr[k + 1]; bool light = k is 1 or 3 or 5 && j is >= 11 and <= 20;
		void Both( string mo, string mi, string s0, string s1, float a, float b ) { float r = 3.2f, u0 = (LY - T) * j / RN / r, u1 = (LY - T) * (j + 1) / RN / r; B( s0 ); Face( mo, new[] { V3( a, y0, z0 + .06f ), V3( b, y0, z0 + .06f ), V3( b, y1, z1 + .06f ), V3( a, y1, z1 + .06f ) }, new Vector2[] { new( a / r, -u0 ), new( b / r, -u0 ), new( b / r, -u1 ), new( a / r, -u1 ) } ); B( s1 ); Face( mi, new[] { V3( a, y1, z1 ), V3( b, y1, z1 ), V3( b, y0, z0 ), V3( a, y0, z0 ) }, new Vector2[] { new( a / r, -u1 ), new( b / r, -u1 ), new( b / r, -u0 ), new( a / r, -u0 ) } ); }
		if ( !light ) { Both( SEAM, RIB, "roof", "deck", xa, xb ); continue; } float m = (xa + xb) / 2; Both( SEAM, RIB, "roof", "deck", xa, m - 1.3f ); Both( SEAM, RIB, "roof", "deck", m + 1.3f, xb ); Both( FROST, FROST, "glass", "glass", m - 1.3f, m + 1.3f );
		B( "roof" ); foreach ( float q in new[] { m - 1.3f, m + 1.3f } ) Bar( METAL, V3( q, y0, z0 + .1f ), V3( q, y1, z1 + .1f ), .09f, .14f );
	}
	bld = "Hall interior"; B( "silver" ); foreach ( float y in new[] { YM - 17.6f, YM + 17.6f } )
	{	// ventilation mains between the bottom chords, with drum louvres
		Tube( METAL, V3( xi0 + .2f, y, ZB + .95f ), V3( xi1 - 1.5f, y, ZB + .95f ), .42f, -1, 14 ); for ( int k = 1; k < 7; k++ ) { B( "alu" ); Tube( METAL, V3( X0 + tr[k] - .06f, y, ZB + .95f ), V3( X0 + tr[k] + .06f, y, ZB + .95f ), .46f, -1, 14 ); B( "silver" ); float x = X0 + tr[k] - BAY / 2; Tube( METAL, V3( x, y, ZB + .6f ), V3( x, y, ZB + .1f ), .22f, .3f, 12 ); }
	}
	for ( int k = 1; k < 7; k++ ) foreach ( float y in new[] { YM - 15.4f, YM - 5.5f, YM + 5.5f, YM + 15.4f } ) HiBay( X0 + tr[k] + .13f, y, ZB - .4f );   // under the bottom chords of the trusses foreach ( float x in new[] { -209.2f, -192f, -174f, -156.6f } ) foreach ( float y in new[] { -350f, -327f } ) Lamp( V3( x, y, F + 10.2f ), 28, Cool( 5.5f ), root );
	for ( int i = 0; i < 3; i++ ) { Put( "fire_exit_light", V3( hallDoors[i], YH - .2f, F + DH + .12f ), 0, root, 1, null, false ); } foreach ( float x in new[] { -207.8f, -177.6f, -157.8f } ) Sub( S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", V3( x, yi1 - .7f, F + .8f ), -90, root ); Put( "electricalindustrialpanel1", V3( xi0 + 6, yi1 - .05f, F + 2.2f ), -90, root );
	Text( "HALL ONE   69 x 47 m   CLEAR HEIGHT 12.3 m", V3( -183, YH - .12f, F + 4.3f ), new Vector3( 0, -1, 0 ), .24f, new Color( .9f, .86f, .76f ) ); Text( "HALL ONE", V3( xi1 - .03f, YM, F + 15.3f ), new Vector3( -1, 0, 0 ), 1.3f, new Color( .2f, .22f, .25f ) );

	// ---- dock house on the service yard: raised platform, ramp down to the hall
	bld = "Dock"; { const float DX0 = -213, DX1 = -170, DY = -370.8f, DF = F + 1.1f, DT = F + 6.2f; var dS = Fr( DX0, DY, 0, -1 ); var dE = Fr( DX1, DY, 1, 0 ); var dW = Fr( DX0, YS, -1, 0 ); float dl = DX1 - DX0, dw = YS - DY; float[] dk = { 4f, 10f, 16f, 22f };
		Wall( dS, dl, F - .6f, DT, .35f, BRICK_C, PLASTER, "buff", "hallwall", dk.Select( c => (c - 1.5f, c + 1.5f, DF, DF + 3.3f) ).Append( (35.6f - HW, 35.6f + HW, F, F + DH) ).Append( (27.5f, 31.5f, F + 2.6f, F + 4.6f) ).ToArray() ); Wall( dE, dw, F - .6f, DT, .35f, BRICK_C, PLASTER, "buff", "hallwall" ); Wall( dW, dw, F - .6f, DT, .35f, BRICK_C, PLASTER, "buff", "hallwall", (dw / 2 - HW, dw / 2 + HW, DF, DF + DH) );
		Sash( dS, 27.5f, 31.5f, F + 2.6f, F + 4.6f, 4, 2, "bronze" ); SillLintel( dS, 27.5f, 31.5f, F + 2.6f, F + 4.6f, "lime", PLASTER ); Coping( new Vector2[] { new( DX0, YS ), new( DX0, DY ), new( DX1, DY ), new( DX1, YS ) }, DT, "lime", PLASTER ); B( "base" ); Top( BITUMEN, DX0 + .1f, DX1 - .1f, DY + .1f, YS, DT - .35f ); B( "deck" ); Under( RIB, DX0 + .3f, DX1 - .3f, DY + .3f, YS, DT - .6f );
		B( "floor" ); float rx0 = DX1 - 17.5f, rx1 = DX1 - 8f; Lay( CONCR, DX0 + .1f, rx0, DY + .1f, YS + .02f, DF ); Quad( CONCR, V3( rx0, DY + .1f, DF ), V3( rx1, DY + .1f, F + .002f ), V3( rx1, YS, F + .002f ), V3( rx0, YS, DF ) ); Top( CONCR, rx1, DX1 - .1f, DY + .1f, YS + .02f, F );
		B( "truss" ); for ( float a = 6.5f; a < dl; a += 6.5f ) IBeam( METAL, V3( DX0 + a, DY + .3f, DT - .82f ), V3( DX0 + a, YS, DT - .82f ), Vector3.Up, .4f, .18f );
		for ( int i = 0; i < 4; i++ )
		{
			float c = dk[i]; int I = i; Slide( "Dock door " + (i + 1), At( dS, c, -.4f, DF ), Vector3.Up * 1.75f, i == 1, ("silver", true, () => { OB( dS, METAL, c - 1.6f, c + 1.6f, -.45f, -.39f, DF, DF + 1.72f ); for ( int q = 0; q < 6; q++ ) foreach ( float d in new[] { -.39f, -.47f } ) OB( dS, METAL, c - 1.56f, c + 1.56f, d, d + .02f, DF + .06f + q * .28f, DF + .26f + q * .28f ); }) );
			B( "silver" ); OB( dS, METAL, c - 1.6f, c + 1.6f, -.55f, -.49f, DF + 1.74f, DF + 3.4f ); B( "rubber" ); foreach ( int s in new[] { -1, 1 } ) { OB( dS, METAL, c + s * 1.75f - .2f, c + s * 1.75f + .2f, 0, .4f, DF - .1f, DF + 3.5f ); OB( dS, METAL, c + s * 1.0f - .15f, c + s * 1.0f + .15f, 0, .3f, DF - .6f, DF - .05f ); } OB( dS, METAL, c - 1.95f, c + 1.95f, 0, .55f, DF + 3.5f, DF + 3.95f ); B( "yellow" ); OB( dS, METAL, c - 1.0f, c + 1.0f, -.6f, .12f, DF - .04f, DF + .012f ); Text( $"D{i + 1}", At( dS, c, .57f, DF + 3.72f ), dS.n, .3f, Color.White );
		}
		B( "conc" ); for ( int i = 0; i < 6; i++ ) OB( dW, CONCR, dw / 2 - .8f, dw / 2 + .8f, 0, 1.3f + (5 - i) * .3f, F - .1f + i * .183f, F + .083f + i * .183f ); B( "yellow" ); foreach ( float a in new[] { dw / 2 - .76f, dw / 2 + .76f } ) { Rail( At( dW, a, .05f, DF ), At( dW, a, 1.25f, DF ) ); Rail( At( dW, a, 1.3f, DF - .1f ), At( dW, a, 2.75f, F + .1f ) ); }
		var wd = At( dW, dw / 2, -.17f, DF ); DoorAt( wd.x, wd.y, DF, 180, "metaldoor04a", S + "doors/doorframes/doorframe_metal_single.vmdl", 0, new Color( .3f, .34f, .4f ) ); var sd = At( dS, 35.6f, -.17f, F ); DoorAt( sd.x, sd.y, F, -90, "metaldoor04a", S + "doors/doorframes/doorframe_metal_single.vmdl", -100, new Color( .3f, .34f, .4f ) );
		Rail( V3( rx0, YS - .1f, DF ), V3( rx1, YS - .1f, F ) ); foreach ( float a in new[] { 7f, 19f, 32f } ) Strip( DX0 + a, -366.6f, DT - 1.05f ); Lamp( V3( DX0 + 9, -366.6f, F + 4.6f ), 13, Cool( 1.7f ), root ); Lamp( V3( DX0 + 29, -366.6f, F + 4.4f ), 13, Cool( 1.7f ), root );
		Sub( S + "warehouse/wooden_pallet/pallet.vmdl", V3( -211.4f, -364f, DF ), 2, root ); Sub( S + "warehouse/wooden_pallet/pallet.vmdl", V3( -211.4f, -364f, DF + .145f ), 5, root ); Sub( S + "warehouse/woodencrates/woodencrate_02.vmdl", V3( -209f, -363.5f, DF ), 0, root ); foreach ( var a in new[] { 1.2f, 25f, 37.6f } ) WallLamp( dS, a, F + 4.4f, -90 );
	}
	cancellationToken.ThrowIfCancellationRequested();

	// ---- foyer block: central pavilion and two lower wings
	bld = "Foyer front"; const float YP = -302f, YW = -303.2f, PW = CE - CW; var pf = Fr( CE, YP, 0, 1 ); float bp = PW / 7; var po = Enumerable.Range( 0, 7 ).Select( i => (bp * (i + .5f) - 2.1f, bp * (i + .5f) + 2.1f, F, F + 10.6f) ).ToArray();
	Wall( pf, PW, F - .5f, F + 13.4f, T, STONE, PLASTER, "lime", "wall", po ); for ( int i = 0; i <= 7; i++ ) Pier( pf, Math.Clamp( bp * i, .5f, PW - .5f ), 1.0f, F, F + 11.5f, .35f );
	for ( int i = 0; i < 7; i++ )
	{
		var (a0, a1, _, z1) = po[i]; bool door = i is 1 or 3 or 5; if ( door ) Shop( pf, a0, a1, F, F + 3.55f, a0 + .75f, a1 - .75f, 0, 0, "bronze", PLAIN, "bronze", F + 3.6f, 95 ); else Screen( pf, a0, a1, -.18f, F, F + 3.55f, .4f, F + 2.5f, 3, "bronze", STONE, "granite" );
		B( "bronze" ); OB( pf, METAL, a0, a1, -.4f, -.05f, F + 3.55f, F + 4.55f ); for ( int k = 0; k < 6; k++ ) OB( pf, METAL, a0 + .1f + k * .68f, a0 + .62f + k * .68f, -.05f, 0, F + 4.0f, F + 4.45f ); Sash( pf, a0, a1, F + 4.55f, z1, 3, 5, "bronze", .14f, GLASS, .08f, .05f );
	}
	B( "bronze" ); OB( pf, METAL, .6f, PW - .6f, .0f, 2.35f, F + 3.62f, F + 3.95f ); OB( pf, METAL, .5f, PW - .5f, 2.35f, 2.42f, F + 3.52f, F + 4.05f ); foreach ( float a in new[] { .5f, PW - .57f } ) OB( pf, METAL, a, a + .07f, 0, 2.35f, F + 3.52f, F + 4.05f ); B( "gold" ); foreach ( float z in new[] { 3.6f, 3.78f, 3.96f } ) OB( pf, METAL, .48f, PW - .48f, 2.42f, 2.45f, F + z, F + z + .035f ); for ( int i = 0; i < 14; i++ ) KitPut( "light_downlight", At( pf, 1.6f + i * 2.52f, 1.24f, F + 3.619f ), 0, root, "brass", 1.6f, null, false );
	B( "lime" ); OB( pf, PLASTER, 0, PW, 0, .62f, F + 11.5f, F + 11.75f ); OB( pf, PLASTER, 0, PW, 0, .45f, F + 11.75f, F + 13.1f ); OB( pf, PLASTER, 0, PW, 0, .7f, F + 13.1f, F + 13.4f ); for ( float a = .3f; a < PW - .3f; a += .62f ) OB( pf, PLASTER, a, a + .34f, .45f, .58f, F + 12.9f, F + 13.1f );
	Text( "IRONVALE CONVENTION CENTER", At( pf, PW / 2, .47f, F + 12.35f ), pf.n, .82f, new Color( .12f, .1f, .08f ), "Georgia" );
	// stepped attic with ribs and a clock
	void Block4( string st, string m, float x0, float x1, float y0, float y1, float z0, float z1 ) { B( st ); var f = Fr( x0, y0, 0, -1 ); float l = x1 - x0, w = y1 - y0; OB( f, m, 0, l, -w, 0, z0, z1 ); }
	Block4( "lime", STONE, -194.5f, -171.5f, YP - 2.2f, YP - .05f, F + 13.4f, F + 14.9f ); Block4( "lime", PLASTER, -194.7f, -171.3f, YP - 2.3f, YP + .08f, F + 14.9f, F + 15.1f ); Block4( "lime", STONE, -188f, -178f, YP - 2f, YP + .1f, F + 15.1f, F + 17f ); Block4( "lime", PLASTER, -188.2f, -177.8f, YP - 2.1f, YP + .22f, F + 17f, F + 17.25f ); var at = Fr( -178, YP + .1f, 0, 1 );
	B( "lime" ); foreach ( float a in new[] { .4f, 1.1f, 1.8f, 2.5f, 7.2f, 7.9f, 8.6f, 9.3f } ) OB( at, PLASTER, a - .02f, a + .3f, 0, .1f, F + 13.45f, F + 16.8f ); KitPut( "clock_facade", At( at, 5, .02f, F + 15.45f ), 180, root, null, 1.5f );
	Coping( new Vector2[] { new( CE, YF ), new( CE, YP ), new( CW, YP ), new( CW, YF ) }, F + 13.4f, "lime", PLASTER, T );
	// pavilion returns above and in front of the wings
	foreach ( var (f, st) in new[] { (Fr( CW, YP, -1, 0 ), 1), (Fr( CE, YF, 1, 0 ), 0) } ) { float l = YP - YF, w = YP - YW; Wall( f, l, WT + .0f, F + 13.4f, .3f, STONE, PLASTER, "lime", "wall" ); float a0 = st == 1 ? 0 : l - w; Wall( (f.Item1 + f.Item2 * a0, f.Item2, f.Item3), w, F - .5f, WT, .3f, STONE, PLASTER, "lime", "wall" ); B( "lime" ); OB( f, PLASTER, 0, l, 0, .3f, F + 13.1f, F + 13.4f ); }
	B( "base" ); Top( BITUMEN, CW + .1f, CE - .1f, YF, YP - .1f, F + 12.6f );
	foreach ( bool w in new[] { true, false } )
	{
		bld = w ? "West wing" : "East wing"; float wx0 = w ? X0 : CE, wx1 = w ? CW : X1, wl = wx1 - wx0; var nf = Fr( wx1, YW, 0, 1 ); var sf = w ? Fr( X0, YW, -1, 0 ) : Fr( X1, YF, 1, 0 ); float sl = YW - YF, zg = w ? 1.6f : 1.0f;
		var no = new List<(float, float, float, float)>(); foreach ( float c in new[] { wl / 6, wl / 2, wl * 5 / 6 } ) no.Add( (c - 1.6f, c + 1.6f, F + 1f, F + 8.1f) ); var sd = new List<(float, float, float, float)>(); foreach ( float c in new[] { sl * .27f, sl * .73f } ) sd.Add( (c - 1.6f, c + 1.6f, F + 1f, F + 8.1f) );
		if ( w ) no.RemoveAt( 0 ); // the tower stands here
		foreach ( var (f, l, ops) in new[] { (nf, wl, no), (sf, sl, sd) } )
		{
			Wall( f, l, F - .5f, F + 10, .45f, STONE, PLASTER, "lime", "wall", ops.ToArray() );
			foreach ( var (a0, a1, z0, z1) in ops ) { Sash( f, a0, a1, z0, F + 3.7f, 3, 2, "bronze", .2f, w ? FROST : GLASS, .07f, .045f ); Sash( f, a0, a1, F + 5.3f, z1, 3, 2, "bronze", .2f, GLASS, .07f, .045f ); B( "bronze" ); OB( f, METAL, a0, a1, -.45f, -.16f, F + 3.7f, F + 5.3f ); for ( int k = 0; k < 3; k++ ) OB( f, METAL, a0 + .15f + k * 1.04f, a0 + .97f + k * 1.04f, -.16f, -.12f, F + 3.95f, F + 5.05f ); B( "lime" ); OB( f, PLASTER, a0 - .1f, a1 + .1f, -.2f, .12f, z0 - .18f, z0 ); OB( f, PLASTER, a0 - .28f, a0, 0, .1f, z0, z1 ); OB( f, PLASTER, a1, a1 + .28f, 0, .1f, z0, z1 ); OB( f, PLASTER, a0 - .28f, a1 + .28f, 0, .14f, z1, z1 + .4f ); }
			B( "granite" ); OB( f, STONE, 0, l, 0, .08f, F - .5f, F + .7f ); B( "lime" ); OB( f, PLASTER, 0, l, 0, .22f, F + 8.9f, F + 9.2f ); for ( float a = .3f; a < l - .3f; a += .9f ) OB( f, PLASTER, a, a + .45f, 0, .1f, F + 9.3f, F + 9.85f );
		}
		var cp = w ? new Vector2[] { new( CW, YW ), new( X0, YW ), new( X0, YF ) } : new Vector2[] { new( X1, YF ), new( X1, YW ), new( CE, YW ) }; Coping( cp, F + 10, "lime", PLASTER, .45f, .1f ); B( "base" ); Top( BITUMEN, wx0 + .1f, wx1 - .1f, YF, YW - .1f, WT + .02f );
		// inner wall to the foyer, floors, ceilings
		var fw = w ? Fr( CW, YW, -1, 0 ) : Fr( CE, YF, 1, 0 ); float Lc( float y ) => w ? YW - y : y - YF; var inOps = w ? new[] { (Lc( -306.4f ) - HW, Lc( -306.4f ) + HW, F, F + DH), (Lc( -311.9f ) - HW, Lc( -311.9f ) + HW, F, F + DH), (Lc( -312.9f ) - HW, Lc( -312.9f ) + HW, F + 4.55f, F + 4.55f + DH) } : new[] { (Lc( -304.6f ) - 6.4f, Lc( -304.6f ), F + 1.05f, F + 3.1f), (Lc( -312.8f ) - HW, Lc( -312.8f ) + HW, F, F + DH), (Lc( -312.9f ) - HW, Lc( -312.9f ) + HW, F + 4.55f, F + 4.55f + DH) };
		Wall( fw, sl, F - .3f, WT, .3f, PLASTER, PLASTER, "wall", "wall", inOps ); float ix0 = w ? X0 + .45f : CE - .3f + .3f, ix1 = w ? CW : X1 - .45f; B( "base" ); Top( w ? WHITETILE : BOARDS, wx0 - .02f, wx1 + .02f, YF, YW - .1f, F ); B( "white" ); Under( CEIL, wx0 + .1f, wx1 - .1f, YF, YW - .1f, F + 4.15f ); B( "boards" ); Top( BOARDS, wx0 - .02f, wx1 + .02f, YF, YW - .1f, F + 4.55f ); B( "white" ); Under( CEIL, wx0 + .1f, wx1 - .1f, YF, YW - .1f, F + 8.75f );
		float dx = w ? CW - .15f : CE + .15f; DoorAt( dx, -312.9f, F + 4.55f, 0, "wooden_door_01d", S + "doors/doorframes/doorframe_single.vmdl", w ? 95 : -95 ); for ( int k = 0; k < 6; k++ ) Troffer( wx0 + wl * (k % 3 + .5f) / 3, k < 3 ? -306.4f : -311.4f, F + 8.75f, false ); Lamp( V3( wx0 + wl / 2, -308.9f, F + 7.9f ), 11, Cool( 1.5f ), root ); for ( int k = 0; k < 4; k++ ) Troffer( wx0 + wl * (k % 2 + .5f) / 2, k < 2 ? -306.2f : -311.9f, F + 4.15f, false ); Lamp( V3( wx0 + wl / 2, w ? -308.9f : -308.4f, F + 3.3f ), 10, Cool( 1.2f ), root );
		foreach ( var (z, st) in new[] { (F + 4.55f, "white") } ) { Skirt( Fr( wx1 - .02f - (w ? .3f : .45f), YF, 0, 1 ), .0f, wl - .7f, z, st ); }
		if ( !w ) continue;
		// restrooms: two rooms, cubicles on the dividing wall
		Wall( Fr( X0 + .4f, -309.25f, 0, -1 ), wl - .6f, F - .02f, F + 4.15f, .2f, WALLTILE, WALLTILE, "base", "base" ); foreach ( float y in new[] { -306.4f, -311.9f } ) DoorAt( CW - .15f, y, F, 0, "wooden_door_01b", S + "doors/doorframes/doorframe_single.vmdl", 95 );
		foreach ( int s in new[] { 1, -1 } )
		{	// s = 1 north room (cubicles face north), s = -1 south room
			float yw = s > 0 ? -309.05f : -309.25f; for ( int k = 0; k <= 6; k++ ) { float x = X0 + 1.2f + k * 1.25f; B( "navy" ); OB( Fr( x, yw, 0, s ), PLAIN, -.02f, .02f, 0, 1.75f, F + .15f, F + 2.1f ); if ( k == 6 ) break; Put( S + "bathroom/toilet_a/toilet_a.vmdl", V3( x + .62f, yw + s * .55f, F ), s * 90, root ); OB( Fr( x + (s > 0 ? .3f : -.02f + .02f), yw + s * 1.75f, 0, s ), PLAIN, s > 0 ? 0 : -.3f, s > 0 ? .3f : 0, -.03f, 0, F + .15f, F + 2.1f ); }
			B( "alu" ); OB( Fr( X0 + 1.2f + (s > 0 ? 7.5f : 0), yw + s * 1.75f, 0, s ), METAL, 0, 7.5f, -.04f, .01f, F + 2.1f, F + 2.16f );
			float ys = s > 0 ? -309.05f : -309.25f; for ( int k = 0; k < 4; k++ ) { float x = CW - 1.9f - k * 1.3f; Put( S + "bathroom/sink/sink_02.vmdl", V3( x, ys, F ), s * 90, root ); Put( S + "bathroom/bathroomprops/soap_dispenser/soap_dispenser.vmdl", V3( x + .5f, ys, F + 1.25f ), s * 90, root ); B( "alu" ); OB( Fr( x, ys, 0, s ), GLASS, -.4f, .4f, .005f, .03f, F + 1.35f, F + 2.2f ); } Put( S + "bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl", V3( CW - .3f, s > 0 ? -304.6f : -309.95f, F + 1.25f ), 180, root );
			Text( s > 0 ? "WOMEN" : "MEN", V3( CW + .315f, s > 0 ? -307.6f : -310.75f, F + 1.75f ), new Vector3( 1, 0, 0 ), .13f, new Color( .14f, .12f, .1f ) );
		}
	}
	// ---- foyer interior
	bld = "Foyer interior"; B( "plaza" ); Lay( WHITETILE, CW - .05f, CE + .05f, YF, YP - .02f, F + .001f ); B( "granite" ); for ( float x = CW + 6; x < CE - 1; x += 6 ) Top( WHITETILE, x - .15f, x + .15f, YF, YP - T, F + .005f ); foreach ( float y in new[] { -306f, -311f } ) Top( WHITETILE, CW, CE, y - .15f, y + .15f, F + .006f );
	B( "white" ); Under( SMOOTH, CW, CE, YF, YP - .1f, F + 11.4f ); for ( float x = CW + PW / 7; x < CE - 1; x += PW / 7 ) OB( Fr( x, YP - T, 0, 1 ), PLASTER, -.25f, .25f, -(YP - T - YF), 0, F + 10.95f, F + 11.39f ); foreach ( var f in new[] { Fr( CW, YF, 1, 0 ), Fr( CE, YP - T, -1, 0 ) } ) { B( "white" ); OB( f, PLASTER, 0, YP - T - YF, 0, .16f, F + 10.6f, F + 10.95f ); }
	var gf = Fr( CE, -311.4f, 0, 1 ); B( "boards" ); Top( BOARDS, CW, CE, YF, -311.4f, F + 4.551f ); B( "white" ); Under( SMOOTH, CW, CE, YF, -311.4f, F + 4.15f ); B( "bronze" ); OB( gf, METAL, 0, PW, 0, .06f, F + 4.12f, F + 4.548f ); B( "gold" ); OB( gf, METAL, 0, PW, .06f, .08f, F + 4.3f, F + 4.34f );
	B( "white" ); foreach ( float x in new[] { -192.5f + 5, -178.5f } ) Tube( PLASTER, V3( x, -311.9f, F ), V3( x, -311.9f, F + 4.15f ), .26f, -1, 18, false ); B( "bronze" ); foreach ( float x in new[] { -187.5f, -178.5f } ) { Tube( METAL, V3( x, -311.9f, F ), V3( x, -311.9f, F + .22f ), .31f, -1, 18 ); Tube( METAL, V3( x, -311.9f, F + 3.95f ), V3( x, -311.9f, F + 4.15f ), .31f, .4f, 18, false ); }
	foreach ( var (x0, x1) in new[] { (CW, -197.2f), (-195f, -171f), (-168.8f, CE) } ) { B( "bronze" ); Rail( V3( x0 + .03f, -311.45f, F + 4.55f ), V3( x1 - .03f, -311.45f, F + 4.55f ), 1.08f, .14f ); }
	foreach ( float x in new[] { -195f, -168.8f } ) { var ff = Fr( x, -304.4f, 0, 1 ); Flight( ff, 0, 2.2f, F, 26, .175f, .28f, STONE, "lime" ); B( "bronze" ); foreach ( float a in new[] { .03f, 2.17f } ) Rail( At( ff, a, 0, F + .09f ), At( ff, a, -7f, F + 4.46f ), 1.0f, .16f ); }
	// ticket desk in front of the hatch, queue rail, information desk, seats, posters
	{ var td = Fr( CE, -304.6f, -1, 0 ); B( "bronze" ); OB( td, PLAIN, 0, 6.4f, 0, .5f, F, F + 1.0f ); B( "gold" ); for ( float a = .2f; a < 6.3f; a += .2f ) OB( td, METAL, a - .015f, a + .015f, .5f, .52f, F + .12f, F + .92f ); B( "granite" ); OB( td, STONE, -.08f, 6.48f, -.35f, .6f, F + 1.0f, F + 1.06f ); B( "bronze" ); foreach ( float a in new[] { 0f, 1.6f, 3.2f, 4.8f, 6.34f } ) OB( td, METAL, a, a + .06f, -.18f, -.12f, F + 1.06f, F + 3.1f ); B( "glass" ); for ( int k = 0; k < 4; k++ ) OB( td, GLASS, k * 1.6f + .06f, k * 1.6f + 1.6f, -.155f, -.145f, F + 1.32f, F + 2.7f );
		B( "navy" ); OB( td, PLAIN, -.1f, 6.5f, .0f, .34f, F + 3.15f, F + 3.75f ); Text( "TICKETS", At( td, 3.2f, .355f, F + 3.45f ), td.n, .34f, new Color( .95f, .86f, .62f ), "Georgia" ); for ( int k = 0; k < 4; k++ ) { var p = At( td, k * 1.6f + .8f, -1.1f, F ); Sub( S + "office/office_chair/office_chair.vmdl", p, 180 + k * 9 - 12, root ); if ( k % 2 == 0 ) Sub( S + "shop/cash_register/cash_register.vmdl", At( td, k * 1.6f + 1.2f, -.45f, F + 1.0f ).WithZ( F + 1.0f ), 0, root, .8f ); }
		B( "bronze" ); OB( td, PLAIN, 0, 6.4f, -.75f, -.35f, F + .9f, F + 1.0f ); foreach ( float x in new[] { CE - 1.7f, CE - 2.7f } ) for ( int k = 0; k < 4; k++ ) { float y = -305.4f - k * 1.9f; KitPut( "stanchion_rope", V3( x, y, F ), -90, root ); } }
	{ var id = Fr( -183, -309, 0, 1 ); B( "bronze" ); foreach ( var (a0, a1, d0, d1) in new[] { (-2.2f, 2.2f, 0f, .6f), (-2.2f, -1.7f, -1.2f, 0f), (1.7f, 2.2f, -1.2f, 0f) } ) { B( "bronze" ); OB( id, PLAIN, a0, a1, d0, d1, F, F + 1f ); B( "granite" ); OB( id, STONE, a0 - .05f, a1 + .05f, d0 - .02f, d1 + .05f, F + 1f, F + 1.05f ); } Text( "INFORMATION", At( id, 0, .62f, F + .55f ), id.n, .2f, new Color( .95f, .86f, .62f ), "Georgia" ); { var mp = At( id, .9f, .22f, F + 1.05f ); K( "monitor_flat", mp.x, mp.y, mp.z, -90, 4, false ); } { var cp = At( id, .3f, -.6f, F ); K( "stool_back", cp.x, cp.y, cp.z, 95 ); } }
	Text( "HALL ONE", V3( -183, YF + .04f, F + 3.45f ), new Vector3( 0, 1, 0 ), .34f, new Color( .3f, .2f, .1f ), "Georgia" ); Put( "ticket_machine", V3( CE - .57f, -303.6f, F ), 180, root ); foreach ( var (x, y, a) in new[] { (-190.6f, -304.4f, -90f), (-175.4f, -304.4f, -90f) } ) { Sub( S + "home/upholstered_sofa/upholstered_sofa.vmdl", V3( x, y, F ), a, root ); } Sub( S + "park/park_bin/park_bin.vmdl", V3( -188.2f, -303.2f, F ), 0, root );
	for ( int i = 0; i < 6; i++ )
	{	// stacked-disc deco pendants
		float x = CW + PW * (i % 3 * 2 + 1.5f) / 7 + (i % 3 == 2 ? -.0f : 0), y = i < 3 ? -305.4f : -309.2f; if ( i >= 3 ) continue; HangAny( "light_arms_grand:bronze", V3( x, y - 1.5f, F + 11.4f ), 3.4f, root ); Lamp( V3( x, y - 1.5f, F + 6.8f ), 15, Warm( 2.6f ), root );
	}
	for ( int i = 0; i < 6; i++ ) Troffer( CW + 4 + i * 5.6f, -312.9f, F + 4.15f, false );
	// tower pylon at the west end of the pavilion
	{ bld = "Tower"; const float tx0 = -204f, tx1 = -201f, ty0 = -306f, ty1 = -301.2f; Block4( "granite", STONE, tx0 - .1f, tx1 + .1f, ty0, ty1 + .1f, F - .5f, F + .8f ); Block4( "lime", STONE, tx0, tx1, ty0, ty1, F + .8f, F + 21f ); Block4( "lime", PLASTER, tx0 - .12f, tx1 + .12f, ty0 - .12f, ty1 + .12f, F + 21f, F + 21.35f ); Block4( "lime", STONE, tx0 + .4f, tx1 - .4f, ty0 + .5f, ty1 - .5f, F + 21.35f, F + 22.8f ); Block4( "lime", PLASTER, tx0 + .3f, tx1 - .3f, ty0 + .4f, ty1 - .4f, F + 22.8f, F + 23.05f ); Block4( "bronze", METAL, tx0 + 1.1f, tx1 - 1.1f, ty0 + 1.6f, ty1 - 1.6f, F + 23.05f, F + 25.4f );
		var tn = Fr( tx1, ty1, 0, 1 ); B( "lime" ); for ( int k = 0; k < 5; k++ ) OB( tn, PLASTER, .2f + k * .56f, .52f + k * .56f, 0, .12f, F + 1.2f, F + 20.4f ); foreach ( var (f, o) in new[] { (Fr( tx0, ty1, -1, 0 ), 0f), (Fr( tx1, ty0, 1, 0 ), 0f) } ) { B( "navy" ); OB( f, METAL, 1.2f, 3.6f, 0, .22f, F + 10.6f, F + 20.6f ); B( "gold" ); foreach ( float a in new[] { 1.1f, 3.6f } ) OB( f, METAL, a, a + .1f, 0, .27f, F + 10.5f, F + 20.7f ); OB( f, METAL, 1.1f, 3.7f, 0, .27f, F + 20.6f, F + 20.7f ); OB( f, METAL, 1.1f, 3.7f, 0, .27f, F + 10.5f, F + 10.6f ); string s = "CONVENTION"; bool low = f.Item3.x > 0; /* on this side the foyer roof (z 56.7) hides the lower part */ for ( int k = 0; k < 10; k++ ) Text( s[k].ToString(), At( f, 2.4f, .245f, F + 20.0f - k * (low ? .62f : .98f) ), f.Item3, low ? .43f : .66f, new Color( 1f, .93f, .74f ), "Georgia" ); }
	}
	// ---- roof plant, yard, forecourt
	bld = "Site"; Put( "aircon_unit_large_128x64_a", V3( -210, -309, WT + .02f ), 0, root ); Put( "aircon_unit_large_128x64_a", V3( -156, -309, WT + .02f ), 0, root ); foreach ( float x in new[] { -206f, -198f } ) Put( "aircon_unit_large_64x64_a", V3( x, -366.6f, F + 5.85f ), 0, root ); foreach ( var (x, id) in new[] { (-190f, 4), (-186f, 5), (-182f, 1) } ) Put( S + $"industrial/roof_vents/roof_vent_{id}.vmdl", V3( x, -366.6f, F + 5.85f ), 0, root );
	for ( int k = 0; k < 6; k++ ) { float x = X0 + tr[k] + BAY + (k % 2 == 0 ? 0 : 0); if ( k == 5 ) break; float z = RZ( YM ) + .06f; B( "silver" ); Tube( METAL, V3( x, YM, z ), V3( x, YM, z + .5f ), .45f, -1, 16, false ); Tube( METAL, V3( x, YM, z + .5f ), V3( x, YM, z + .8f ), .8f, .7f, 16 ); }
	B( "plaza" ); Lay( PAVER, -218.5f, -139.5f, -303.3f, -299.5f, 43.152f ); B( "asph" ); Lay( ASPH, X1, -139.5f, -380.5f, -303.3f, 43.13f ); Lay( ASPH, -218.5f, X1, -380.5f, -370.5f, 43.13f ); Lay( ASPH, DXE(), X1, -370.5f, YS + .1f, 43.13f ); Lay( ASPH, -218.5f, -213, -370.5f, YS + .1f, 43.13f ); float DXE() => -170f; B( "conc" ); Lay( CONCR, X1 - .01f, X1 + 4, YS, YF, 43.16f ); Lay( CONCR, X0 + vc - 5, X0 + vc + 5, YS - 4, YS + .01f, 43.16f ); Lay( CONCR, -213, -170, -374.5f, -370.7f, 43.16f );
	// yellow lanes, dock bays, van and skip, fence with two gates along Granite Street
	for ( int i = 0; i <= 4; i++ ) Mark( -212 + i * 6 - .06f, -212 + i * 6 + .06f, -380, -371.4f, 43.17f, "line" ); for ( int i = 0; i < 3; i++ ) { float y = YS + ep * (i + 1.5f); foreach ( int s in new[] { -1, 1 } ) Mark( X1 + .6f, -139.8f, y + s * 3.9f - .06f, y + s * 3.9f + .06f, 43.17f, "line" ); }
	Car( "vista_van", -209, -374.2f, 43.14f, 90, new Color( .85f, .86f, .88f ) ); Put( "skip", V3( -150.8f, -365.6f, 43.14f ), 0, root ); Put( "metalwheelybin02", V3( -155.6f, -363.9f, 43.14f ), 180, root ); Put( "metalwheelybin04", V3( -157.6f, -363.9f, 43.14f ), 180, root );
	{ var f = Fr( -218.5f, -380.3f, 0, -1 ); foreach ( var (a0, a1) in new[] { (0f, 5.2f), (31f, 46f), (59f, 78.8f) } ) { Wall( (f.o + f.u * a0, f.u, f.n), a1 - a0, 42.7f, 44.0f, .3f, BRICK_C, BRICK_C, "buff", "buff" ); B( "lime" ); OB( f, PLASTER, a0 - .04f, a1 + .04f, -.36f, .06f, 44.0f, 44.1f ); for ( float a = a0 + .3f; a < a1; a += (a1 - a0 - .6f) / MathF.Max( 1, MathF.Round( (a1 - a0) / 4 ) ) - .0001f ) { B( "buff" ); OB( f, BRICK_C, a - .3f, a + .3f, -.45f, .15f, 42.7f, 45.2f ); B( "lime" ); OB( f, PLASTER, a - .36f, a + .36f, -.51f, .21f, 45.2f, 45.32f ); } B( "black" ); Rail( At( f, a0 + .3f, -.15f, 44.0f ), At( f, a1 - .3f, -.15f, 44.0f ), 1.0f, .16f ); } }
	Text( "SERVICE YARD  DOCKS 1-4", V3( -178.3f, -380.315f, 43.6f ), new Vector3( 0, -1, 0 ), .145f, new Color( .15f, .13f, .1f ) );
	// chiller compound and generator
	{ B( "silver" ); foreach ( float x in new[] { -152.5f, -149.2f } ) Put( "aircon_unit_large_128x64_a", V3( x, -374.5f, 43.16f ), 90, root ); B( "conc" ); OB( Fr( -155, -377.4f, 0, -1 ), CONCR, 0, 8, -5.8f, 0, 43f, 43.165f ); B( "black" ); Rail( V3( -155, -371.6f, 43.16f ), V3( -147, -371.6f, 43.16f ), 1.9f, .16f, true ); Rail( V3( -155, -377.4f, 43.16f ), V3( -155, -371.6f, 43.16f ), 1.9f, .16f, true ); Rail( V3( -147, -371.6f, 43.16f ), V3( -147, -377.4f, 43.16f ), 1.9f, .16f, true ); }
	// planters with clipped hedges and flag poles in front of the wings
	foreach ( var (x0, x1) in new[] { (-217.8f, -205.6f), (-163.6f, -148f) } ) { var f = Fr( x0, -301.1f, 0, -1 ); B( "granite" ); OB( f, STONE, 0, x1 - x0, -1.4f, 0, 43.1f, 43.65f ); B( "base" ); Top( DIRT, x0 + .15f, x1 - .15f, -300.95f, -299.85f, 43.655f ); for ( float x = x0 + 1.9f; x < x1 - 1.7f; x += 3.5f ) Put( "beech_hedge_40x128", V3( x, -300.4f, 43.5f ), 90, root, .8f ); }
	foreach ( float x in new[] { -160f, -156f, -152f } ) { KitPut( "flag_pole", V3( x, -301.9f, 43.15f ), 180, root, x == -156 ? null : x < -156 ? "red" : "green" ); }
	End( "Ironvale Convention Center" );
}
cancellationToken.ThrowIfCancellationRequested();


// =====================================================================================================================
// C3R1  CALLOWAY YARD: three brick warehouses with open loft floors, boiler house and chimney round a paved court
// =====================================================================================================================
if ( parts.Contains( 'B' ) )
{
	Begin( "Calloway Yard" ); const float F = 43.2f, T = .5f, H0 = 4.55f, H = 4.2f; float FL( int k ) => F + (k == 0 ? 0 : H0 + (k - 1) * H);
	string MD = S + "doors/doorframes/doorframe_metal_single.vmdl"; var steel = new Color( .20f, .26f, .25f );
	(Vector3 o, Vector3 u, Vector3 n) Turn( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, int q ) { var o = f.o + f.u * a + f.n * d; return q == 1 ? (o, f.n * -1, f.u) : q == 2 ? (o, f.u * -1, f.n * -1) : (o, f.n, f.u * -1); }	// quarter turns to the left
	// Fire escape for players 0.81 m wide: a walkway along the wall and a stair lane outside it, both 0.97 m clear or more. Every flight goes from the start end (s = 0) to the far end;
// there you step into the walkway, go back and take the next one. The lane is open over the whole flight, so the head room is 2.1 m and more everywhere.
// zs: levels of the platforms; ground: level of the street; dir 1: flights rise towards a1, -1 towards a0; roof: level of the roof behind a last platform on top of the roof wall (0 = none), t: thickness of that wall.
const float ELAND = 1.1f, EMID = 1.16f, EOUT = 2.2f;
void FireEscape( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float[] zs, float ground, int dir, float roof = 0, float t = .45f )
{
	void OM( (Vector3 o, Vector3 u, Vector3 n) f, string m, string sides, float p0, float p1, float d0, float d1, float z0, float z1 )
	{
		foreach ( char c in sides ) switch ( c )
		{
			case 'F': FQ( f, m, V3( p0, d1, z0 ), V3( p1, d1, z0 ), V3( p1, d1, z1 ), V3( p0, d1, z1 ) ); break; case 'B': FQ( f, m, V3( p1, d0, z0 ), V3( p0, d0, z0 ), V3( p0, d0, z1 ), V3( p1, d0, z1 ) ); break;
			case 'R': FQ( f, m, V3( p1, d1, z0 ), V3( p1, d0, z0 ), V3( p1, d0, z1 ), V3( p1, d1, z1 ) ); break; case 'L': FQ( f, m, V3( p0, d0, z0 ), V3( p0, d1, z0 ), V3( p0, d1, z1 ), V3( p0, d0, z1 ) ); break;
			case 'T': FQ( f, m, V3( p0, d1, z1 ), V3( p1, d1, z1 ), V3( p1, d0, z1 ), V3( p0, d0, z1 ) ); break; case 'D': FQ( f, m, V3( p0, d0, z0 ), V3( p1, d0, z0 ), V3( p1, d1, z0 ), V3( p0, d1, z0 ) ); break;
		}
	}
	B( "iron" ); float len = a1 - a0, run = len - 2 * ELAND; float S( float s ) => dir > 0 ? a0 + s : a1 - s; Vector3 E( float s, float d, float z ) => At( f, S( s ), d, z );
	void Box3( string sides, float s0, float s1, float d0, float d1, float z0, float z1 ) => OM( f, METAL, sides, MathF.Min( S( s0 ), S( s1 ) ), MathF.Max( S( s0 ), S( s1 ) ), d0, d1, z0, z1 );
	void Grate( float s0, float s1, float d0, float d1, float z ) { int n = (int)MathF.Round( (d1 - d0) / .1f ); float p = (d1 - d0) / n; for ( int i = 0; i < n; i++ ) Box3( "TDFB", s0, s1, d0 + i * p + .012f, d0 + (i + 1) * p - .012f, z - .03f, z ); int c = Math.Max( 1, (int)MathF.Round( (s1 - s0) / 1.05f ) ); for ( int i = 0; i <= c; i++ ) { float s = s0 + .02f + (s1 - s0 - .04f) * i / c; Box3( "DLR", s - .02f, s + .02f, d0, d1, z - .09f, z - .03f ); } }
	void Stair( float s0, float z0, float s1, float z1, int n )
	{	// n risers; the last one is the platform itself
		float g = (s1 - s0) / (n - 1), r = (z1 - z0) / n; for ( int i = 1; i < n; i++ ) Box3( "TDLR", s0 + (i - 1) * g - .015f, s0 + i * g + .015f, EMID + .025f, EOUT - .045f, z0 + i * r - .03f, z0 + i * r );
		foreach ( float d in new[] { EMID + .018f, EOUT - .038f } )
		{
			var p = E( s0 - .02f, d, z0 + r * .55f ); var q = E( s1, d, z1 - r * .62f ); Bar( METAL, p, q, .014f, .2f ); var up = Vector3.Up * .95f; Bar( METAL, p + up, q + up, .035f, .035f ); Bar( METAL, p + up * .55f, q + up * .55f, .014f, .03f );
			int posts = 5; for ( int i = 0; i <= posts; i++ ) { var c = Vector3.Lerp( p, q, i / (float)posts ); Bar( METAL, c, c + up, .025f, .025f ); }
		}
	}
	var all = roof > 0 ? zs.Append( zs[^1] ).ToArray() : zs;
	for ( int k = 0; k < zs.Length; k++ )
	{
		float z = zs[k]; bool last = k == zs.Length - 1, onWall = last && roof > 0;
		Grate( 0, len, .03f, EMID, z ); Grate( 0, ELAND, EMID, EOUT - .02f, z ); Grate( len - ELAND, len, EMID, EOUT - .02f, z );
		Box3( "FBTDLR", 0, len, EOUT - .03f, EOUT, z - .17f, z ); Box3( "FBTD", ELAND, len - ELAND, EMID - .02f, EMID, z - .17f, z ); Box3( "FBD", 0, len, .0f, .03f, z - .17f, z ); foreach ( float s in new[] { 0f, len - .03f } ) Box3( "LRTD", s, s + .03f, .03f, EOUT - .03f, z - .17f, z - .001f ); foreach ( float s in new[] { ELAND, len - ELAND - .03f } ) Box3( "LRD", s, s + .03f, EMID, EOUT - .03f, z - .17f, z - .031f );
		foreach ( float s in new[] { .06f, len / 3, len * 2 / 3, len - .06f } ) { Bar( METAL, E( s, .02f, z - 1.15f ), E( s, s > 1 && s < len - 1 ? EMID - .03f : EOUT - .1f, z - .16f ), .05f, .05f ); Box3( "FTDLR", s - .05f, s + .05f, 0, .02f, z - 1.3f, z - 1f ); }
		Rail( E( .02f, EOUT - .015f, z ), E( len - .02f, EOUT - .015f, z ), 1.05f, .16f, true ); foreach ( float s in new[] { .015f, len - .015f } ) Rail( E( s, .05f, z ), E( s, EOUT - .02f, z ), 1.05f, .16f, true );
		Rail( E( ELAND + .02f, EMID - .01f, z ), E( len - ELAND, EMID - .01f, z ), 1.05f, .16f, true ); if ( last ) Rail( E( ELAND + .015f, EMID, z ), E( ELAND + .015f, EOUT - .03f, z ), 1.05f, .16f, true );
		if ( k > 0 ) Stair( ELAND, zs[k - 1], len - ELAND, z, (int)MathF.Ceiling( (z - zs[k - 1]) / .242f ) );
		if ( onWall )
		{	// over the roof wall and down to the roof
			float m = len / 2, w = .55f; foreach ( var (p, q) in new[] { (0f, m - w), (m + w, len) } ) Rail( E( p + .015f, .04f, z ), E( q - .015f, .04f, z ), 1.05f, .16f, true ); int n = (int)MathF.Ceiling( (z - roof) / .242f ); float r = (z - roof) / n, d0 = -t - .1f; Box3( "FBTDLR", m - w, m + w, d0, .03f, z - .035f, z );
			for ( int i = 1; i < n; i++ ) Box3( "TDFB", m - w, m + w, d0 - i * .27f - .015f, d0 - (i - 1) * .27f + .015f, z - i * r - .03f, z - i * r ); foreach ( float s in new[] { m - w - .01f, m + w + .01f } ) { var p = E( s, d0, z - r * .5f ); var q = E( s, d0 - (n - 1) * .27f, roof + r * .4f ); Bar( METAL, p, q, .014f, .2f ); Bar( METAL, p + Vector3.Up * .95f, q + Vector3.Up * .95f, .035f, .035f ); foreach ( var c in new[] { p, q } ) Bar( METAL, c, c + Vector3.Up * .95f, .025f, .025f ); Rail( E( s, 0, z ), E( s, d0, z ), .98f, .2f ); }
		}
	}
	int steps = (int)MathF.Ceiling( (zs[0] - ground) / .248f ); float foot = len - ELAND - (steps - 1) * .205f; Stair( foot, ground, len - ELAND, zs[0], steps ); Box3( "FTBLR", foot - .12f, foot + .2f, EMID, EOUT - .02f, ground - .1f, ground + .012f );
}
void Tank( float x, float y, float z )
	{
		var tk = V3( x, y, z ); B( "iron" ); foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { Bar( METAL, tk + V3( a * 1.3f, b * 1.3f, 0 ), tk + V3( a * 1.15f, b * 1.15f, 3.2f ), .16f, .16f ); Bar( METAL, tk + V3( a * 1.3f, -b * 1.3f, .2f ), tk + V3( a * 1.15f, b * 1.15f, 3f ), .04f, .04f ); Bar( METAL, tk + V3( -b * 1.3f, a * 1.3f, .2f ), tk + V3( b * 1.15f, a * 1.15f, 3f ), .04f, .04f ); }
		for ( float a = -1.7f; a < 1.8f; a += .56f ) Bar( METAL, tk + V3( a, -1.8f, 3.3f ), tk + V3( a, 1.8f, 3.3f ), .1f, .18f ); B( "tank" ); for ( int i = 0; i < 32; i++ ) { float t = i * MathF.Tau / 32, t2 = (i + .95f) * MathF.Tau / 32; Vector3 Q( float th, float h ) => tk + V3( 1.9f * MathF.Cos( th ), 1.9f * MathF.Sin( th ), h ); Face( BOARDS, new[] { Q( t, 3.4f ), Q( t2, 3.4f ), Q( t2, 7f ), Q( t, 7f ) }, new Vector2[] { new( 0, i * .1f ), new( 0, i * .1f + .08f ), new( 1.1f, i * .1f + .08f ), new( 1.1f, i * .1f ) } ); }
		B( "iron" ); Tube( METAL, tk + V3( 0, 0, 3.4f ), tk + V3( 0, 0, 7f ), 1.88f, -1, 32 ); for ( int i = 0; i < 8; i++ ) { float h = 3.55f + i * i * .025f + i * .3f; Tube( METAL, tk + V3( 0, 0, h ), tk + V3( 0, 0, h + .035f ), 1.915f, -1, 32 ); } Tube( METAL, tk, tk + V3( 0, 0, 3.4f ), .09f ); B( "pipe" ); Tube( METAL, tk + V3( 0, 0, 7f ), tk + V3( 0, 0, 8.3f ), 2.2f, .03f, 24 );
	}
	void Loft( string id, float x0, float x1, float y0, float y1, int n, string bm, string bs, char core, int[] nb, Func<char, int, int, char> kind )
	{
		cancellationToken.ThrowIfCancellationRequested(); string dk = bm == BRICK_C ? "buffrear" : "brickdark"; float RF = FL( n ), LXX = x1 - x0, LYY = y1 - y0; var fr = new Dictionary<char, ((Vector3 o, Vector3 u, Vector3 n) f, float l, int b)> { ['S'] = (Fr( x0, y0, 0, -1 ), LXX, nb[0]), ['E'] = (Fr( x1, y0, 1, 0 ), LYY, nb[1]), ['N'] = (Fr( x1, y1, 0, 1 ), LXX, nb[2]), ['W'] = (Fr( x0, y1, -1, 0 ), LYY, nb[3]) };
		char back = core == 'N' ? 'E' : core == 'E' ? 'S' : 'N';
		foreach ( var (sd, (f, l, b)) in fr )
		{
			float p = l / b;
			for ( int k = 0; k < n; k++ )
			{
				bld = id + " " + sd + (k < 2 ? " low" : k < 4 ? " mid" : " high"); float z = FL( k ), zt = FL( k + 1 ); var ops = new List<(float, float, float, float)>(); var todo = new List<(char k, float c, float hw, int i)>();
				for ( int i = 0; i < b; i++ )
				{
					float c = p * (i + .5f); char q = kind( sd, i, k ); bool covered = sd == core && c < 4.6f || sd == back && c > l - 11.9f; if ( covered && q != '-' ) q = k == 0 && sd == core ? '-' : 'b'; float hw = q is 's' or 'S' ? p / 2 - .5f : q == 'v' ? 1.7f : q == 'd' ? HW : 1.22f; if ( q == '-' ) continue; todo.Add( (q, c, hw, i) );
					if ( q == 'w' ) ops.Add( (c - hw, c + hw, z + .95f, z + 3.4f) ); else if ( q == 'h' ) ops.Add( (c - hw, c + hw, z + 2.1f, z + 3.4f) ); else if ( q is 's' or 'S' ) ops.Add( (c - hw, c + hw, F, F + 3.45f) ); else if ( q == 'v' ) ops.Add( (c - hw, c + hw, F, F + 3.5f) ); else if ( q == 'd' ) ops.Add( (c - hw, c + hw, z, z + DH) );
				}
				if ( sd == core && k == 0 ) ops.Add( (T + 1.75f - HW, T + 1.75f + HW, F, F + DH) );
				Wall( f, l, k == 0 ? F - .6f : z, zt, T, bm, BRICK_OLD, bs, "innerbrick", ops.ToArray() );
				foreach ( var (q, c, hw, i) in todo )
				{
					float a = c - hw, e = c + hw;
					if ( q == 'w' ) { Sash( f, a, e, z + .95f, z + 3.4f, 3, 4, "steelgreen", .2f ); Arch( f, a, e, z + 3.4f, .32f, T, bm, BRICK_OLD, bs, "innerbrick", bm, dk, .3f, .03f, 4 ); B( "greystone" ); OB( f, TRIM, a - .12f, e + .12f, -.2f, .09f, z + .82f, z + .95f ); }
					else if ( q == 'h' ) { Sash( f, a, e, z + 2.1f, z + 3.4f, 3, 2, "steelgreen", .2f, FROST ); Arch( f, a, e, z + 3.4f, .32f, T, bm, BRICK_OLD, bs, "innerbrick", bm, dk, .3f, .03f, 4 ); B( "greystone" ); OB( f, TRIM, a - .12f, e + .12f, -.2f, .09f, z + 1.97f, z + 2.1f ); B( dk ); OB( f, bm, a, e, 0, .03f, z + .95f, z + 1.8f ); }
					else if ( q == 'b' ) { B( dk ); OB( f, bm, a, e, 0, .02f, z + .95f, z + 3.05f ); B( "greystone" ); OB( f, TRIM, a - .12f, e + .12f, 0, .09f, z + .82f, z + .95f ); OB( f, TRIM, a - .12f, e + .12f, 0, .05f, z + 3.05f, z + 3.28f ); }
					else if ( q == 'S' ) Shop( f, a, e, F, F + 3.45f, c - .85f, c + .85f, 0, .5f, "steelgreen", PLAIN, "steelgreen", F + 3.8f, 95 ); else if ( q == 's' ) Screen( f, a, e, -.18f, F, F + 3.45f, .5f, F + 2.5f, 3, "steelgreen", PLAIN, "steelgreen" );
					else if ( q == 'd' ) { var g = At( f, c, -T / 2, z ); DoorAt( g.x, g.y, z, YawOf( f.n ), "metaldoor04a", MD, 95, steel ); B( "greystone" ); OB( f, TRIM, a - .15f, e + .15f, 0, .06f, z + DH, z + DH + .3f ); }
					else if ( q == 'v' )
					{
						B( "greystone" ); OB( f, TRIM, a - .25f, e + .25f, -.02f, .07f, F + 3.5f, F + 3.9f ); B( "iron" ); foreach ( float g in new[] { a, e - .06f } ) OB( f, METAL, g, g + .06f, -.3f, .03f, F, F + 3.5f ); OB( f, METAL, a - .2f, e + 3.7f, -T - .16f, -T - .08f, F + 3.62f, F + 3.74f );
						Slide( id + " loading door", At( f, c, -T - .1f, F ), f.u * 3.5f, true, ("steelgreen", true, () => { OB( f, TIMBER, a - .08f, e + .08f, -T - .16f, -T - .1f, F + .03f, F + 3.6f ); foreach ( float g in new[] { .05f, 1.65f, 3.35f } ) OB( f, METAL, a - .08f, e + .08f, -T - .19f, -T - .07f, F + g, F + g + .16f ); foreach ( float g in new[] { a - .08f, e - .08f } ) OB( f, METAL, g, g + .16f, -T - .185f, -T - .075f, F + .03f, F + 3.6f ); Bar( METAL, At( f, a, -T - .17f, F + .15f ), At( f, e, -T - .17f, F + 1.7f ), .04f, .14f ); }) );
					}
					if ( q is 's' or 'S' ) { B( "steelgreen" ); OB( f, METAL, a - .1f, e + .1f, 0, .1f, F + 3.43f, F + 3.95f ); OB( f, METAL, a - .15f, e + .15f, 0, .2f, F + 3.95f, F + 4.05f ); }
				}
			}
			// piers, belt course, corbelled cornice, parapet, base
			bld = id + " trim"; B( bs ); for ( int i = 0; i <= b; i++ ) { float c = Math.Clamp( p * i, .42f, l - .42f ); OB( f, bm, c - .42f, c + .42f, 0, .13f, F + .7f, RF - .25f ); } for ( int i = 0; i < 3; i++ ) OB( f, bm, -.05f * i, l + .05f * i, 0, .13f + .07f * i, RF - .25f + .17f * i, RF - .08f + .17f * i );
			Wall( f, l, RF, RF + 1.05f, .35f, bm, bm, bs, bs ); B( "greystone" ); OB( f, TRIM, 0, l, 0, .17f, FL( 1 ) - .22f, FL( 1 ) ); var gd = todoDoors( f, l, b, sd ).OrderBy( g => g.Item1 ).Append( (l, l) ); float at = 0; foreach ( var (g, h) in gd ) { if ( g - at > .1f ) OB( f, STONE, at, g, 0, .15f, F - .5f, F + .7f ); at = h; }
			IEnumerable<(float, float)> todoDoors( (Vector3 o, Vector3 u, Vector3 n) q, float l2, int b2, char s2 ) { for ( int i = 0; i < b2; i++ ) { float c = l2 / b2 * (i + .5f); char g = kind( s2, i, 0 ); if ( s2 == core && c < 4.6f || s2 == back && c > l2 - 11.9f ) continue; float h = g is 's' or 'S' ? l2 / b2 / 2 - .5f : g == 'v' ? 1.7f : g == 'd' ? HW : 0; if ( h > 0 ) yield return (c - h, c + h); } if ( s2 == core ) yield return (T + 1.75f - HW, T + 1.75f + HW); }
		}
		Coping( new Vector2[] { new( x0, y0 ), new( x1, y0 ), new( x1, y1 ), new( x0, y1 ) }, RF + 1.05f, "greystone", TRIM, .35f, .08f, true );
		// core in one corner: entry lobby and dogleg stair, then the goods lift
		var cf = core == 'N' ? Fr( x1 - T, y1 - T, 0, 1 ) : core == 'E' ? Fr( x1 - T, y0 + T, 1, 0 ) : Fr( x0 + T, y1 - T, -1, 0 ); float Lu = (core == 'N' ? LXX : LYY) - 2 * T, Ld = (core == 'N' ? LYY : LXX) - 2 * T; const float CW = 3.5f, S1 = -1.7f, S2 = -6.6f, S3 = -11f;
		var c0 = At( cf, 0, 0, 0 ); var c1 = At( cf, CW + .2f, S3 - .2f, 0 ); float bx0 = MathF.Min( c0.x, c1.x ), bx1 = MathF.Max( c0.x, c1.x ), by0 = MathF.Min( c0.y, c1.y ), by1 = MathF.Max( c0.y, c1.y );
		void SlabAt( float a0, float a1, float d0, float d1, float z, string mt, string st ) { B( st ); FQ( cf, mt, V3( a0, d1, z ), V3( a1, d1, z ), V3( a1, d0, z ), V3( a0, d0, z ) ); }
		void SoffitAt( float a0, float a1, float d0, float d1, float z, string mt, string st ) { B( st ); FQ( cf, mt, V3( a0, d0, z ), V3( a1, d0, z ), V3( a1, d1, z ), V3( a0, d1, z ) ); }
		for ( int k = 0; k <= n; k++ )
		{
			bld = id + " floor " + (k + 1); float z = FL( k ); var (mt, st) = k == 0 ? (CONCR, "floor") : k == n ? (BITUMEN, "base") : (OLDBOARDS, "boards"); float eo = k == n ? .17f : .1f; void Regions( Action<float, float, float, float> q ) { q( CW, Lu + eo, -Ld - eo, eo ); q( -eo, CW, -Ld - eo, S3 - .1f ); q( -eo, CW, S1, eo ); }
			Regions( ( a, b, c, d ) => SlabAt( a, b, c, d, z, mt, st ) ); if ( k == 0 ) SlabAt( -.1f, CW, S2 - .15f, S1, z, CONCR, "floor" ); if ( k > 0 ) { Regions( ( a, b, c, d ) => SoffitAt( a, b, c, d, z - .22f, BOARDS, "under" ) ); B( "greystone" ); FQ( cf, TRIM, V3( CW, S1, z - .22f ), V3( 0, S1, z - .22f ), V3( 0, S1, z ), V3( CW, S1, z ) ); }
			if ( k == n ) break;
			var pw = Turn( cf, CW + .2f, 0, 1 ); float ch = FL( k + 1 ) - .0f; Wall( pw, -S3 + .2f, z, ch, .2f, BRICK_OLD, PLASTER, "whitebrick", "hallwall", (.85f - HW, .85f + HW, z, z + DH), (7.4f, 10.4f, z, z + 2.7f) );
			var dv = Turn( cf, CW, S2, 2 ); Wall( dv, CW, z, ch, .2f, PLASTER, PLASTER, "hallwall", "hallwall" ); Wall( Turn( cf, CW + .2f, S3 - .2f, 2 ), CW + .2f, z, ch, .2f, BRICK_OLD, BRICK_OLD, "whitebrick", "innerbrick" );
			var dp = At( cf, CW + .1f, -.85f, z ); DoorAt( dp.x, dp.y, z, YawOf( cf.u ), "metaldoor03a", MD, k == 0 ? 95 : -95, steel ); if ( k == 0 ) { var ep = At( cf, 1.75f, T / 2, F ); DoorAt( ep.x, ep.y, F, YawOf( cf.n ), "metaldoor04a", MD, 95, steel ); }
			// stair
			int half = k == 0 ? 13 : 12; float run = (half - 1) * .28f, dm = S1 - run, zm = z + half * .175f; var f1 = (cf.o + cf.n * S1, cf.u, cf.n); Flight( f1, 0, 1.68f, z, half, .175f, .28f, CONCR, "conc" ); var f2 = Turn( cf, CW, dm, 2 ); Flight( f2, 0, 1.68f, zm, half, .175f, .28f, CONCR, "conc" ); B( "conc" ); OB( cf, CONCR, 0, CW, S2, dm, zm - .2f, zm - .001f );
			B( "iron" ); Rail( At( cf, 1.72f, S1, z + .09f ), At( cf, 1.72f, dm, zm - .09f ), 1f, .3f ); Rail( At( cf, 1.79f, dm, zm + .09f ), At( cf, 1.79f, S1, FL( k + 1 ) - .09f ), 1f, .3f ); if ( k == n - 1 ) Rail( At( cf, 0, S1 + .04f, RF ), At( cf, 1.75f, S1 + .04f, RF ), 1.05f, .14f );
			var tl = At( cf, CW / 2, S2 + .05f, zm + 2f ); Text( $"{k + 1}", At( cf, CW + .22f, -1.95f, z + 1.95f ), cf.u, .5f, new Color( .12f, .16f, .15f ) );
			// lintel of the goods lift; car, gates and buttons are built by lifts.cs
			B( "yellow" ); OB( pw, METAL, 7.3f, 10.5f, 0, .05f, z + 2.7f, z + 2.9f ); Text( "GOODS LIFT  2000 KG", At( pw, 8.9f, .06f, z + 2.8f ), pw.n, .12f, new Color( .05f, .05f, .05f ) );
			// columns, beams, joists, lights
			float ix0 = x0 + T, ix1 = x1 - T, iy0 = y0 + T, iy1 = y1 - T, zu = FL( k + 1 ) - .22f; int cx = Math.Max( 2, (int)MathF.Round( (ix1 - ix0) / 7.6f ) ), cy = Math.Max( 2, (int)MathF.Round( (iy1 - iy0) / 8f ) ); float sx = (ix1 - ix0) / cx, sy = (iy1 - iy0) / cy; bool In( float x, float y, float m ) => x > bx0 - m && x < bx1 + m && y > by0 - m && y < by1 + m;
			void BeamX( float y, float w, float h, float top ) { float a = ix0, b = ix1; if ( y > by0 - .02f && y < by1 + .02f ) { if ( bx0 < ix0 + .5f ) a = bx1; else b = bx0; } Bar( TIMBER, V3( a, y, top - h / 2 ), V3( b, y, top - h / 2 ), w, h ); } void BeamY( float x, float w, float h, float top ) { float a = iy0, b = iy1; if ( x > bx0 - .02f && x < bx1 + .02f ) { if ( by0 < iy0 + .5f ) a = by1; else b = by0; } Bar( TIMBER, V3( x, a, top - h / 2 ), V3( x, b, top - h / 2 ), w, h ); }
			B( "beam" ); for ( int j = 1; j < cy; j++ ) BeamX( iy0 + sy * j, .32f, .34f, zu - .18f ); for ( float x = ix0 + 1.27f; x < ix1 - .4f; x += 1.27f ) BeamY( x, .12f, .2f, zu );
			B( "iron" ); for ( int i = 1; i < cx; i++ ) for ( int j = 1; j < cy; j++ ) { float x = ix0 + sx * i, y = iy0 + sy * j; if ( In( x, y, .3f ) ) continue; Lathe( METAL, V3( x, y, z ), 8, (.2f, 0), (.2f, .12f), (.13f, .2f), (.12f, zu - .84f - z), (.24f, zu - .56f - z), (.24f, zu - .52f - z) ); }
			if ( id == "Freight House" && k == 0 ) continue; for ( int i = 0; i < cx; i++ ) for ( int j = 0; j < 2; j++ ) { float x = ix0 + sx * (i + .5f), y = iy0 + (iy1 - iy0) * (j == 0 ? .27f : .73f); if ( !In( x, y, .6f ) ) HiBay( x, y, zu - .25f ); } Lamp( V3( (x0 + x1) / 2 + .8f, (y0 + y1) / 2 + .8f, z + 3.1f ), 25, Warm( 2.6f ), root );
		}
		// roof house over stair and lift
		{ bld = id + " roof"; var a = At( cf, -T, T, 0 ); var b = At( cf, CW + .2f, S3 - .2f, 0 ); float hx0 = MathF.Min( a.x, b.x ), hx1 = MathF.Max( a.x, b.x ), hy0 = MathF.Min( a.y, b.y ), hy1 = MathF.Max( a.y, b.y ), ht = RF + 3.4f; var rw = Turn( cf, CW + .2f, T, 1 ); float len = T - S3 + .2f; Wall( rw, len, RF, ht, .2f, bm, PLASTER, bs, "hallwall", (T + .85f - HW, T + .85f + HW, RF, RF + DH) ); var dp = At( cf, CW + .1f, -.85f, RF ); DoorAt( dp.x, dp.y, RF, YawOf( cf.u ), "metaldoor04a", MD, 95, steel );
			Wall( (cf.o + cf.n * T - cf.u * T, cf.u, cf.n), CW + T + .2f, RF + 1, ht, .35f, bm, PLASTER, bs, "hallwall" ); Wall( Turn( cf, -T, S3 - .2f, 3 ), len, RF + 1, ht, .35f, bm, PLASTER, bs, "hallwall" ); Wall( Turn( cf, CW + .2f, S3 - .2f, 2 ), CW + T + .2f, RF, ht, .2f, bm, PLASTER, bs, "hallwall" ); Wall( Turn( cf, CW, S2, 2 ), CW, RF, ht, .2f, PLASTER, PLASTER, "hallwall", "hallwall" );
			B( "base" ); Top( BITUMEN, hx0 + .1f, hx1 - .1f, hy0 + .1f, hy1 - .1f, ht ); B( "white" ); Under( SMOOTH, hx0 + .1f, hx1 - .1f, hy0 + .1f, hy1 - .1f, ht - .15f ); Coping( new Vector2[] { new( hx0, hy0 ), new( hx1, hy0 ), new( hx1, hy1 ), new( hx0, hy1 ) }, ht, "greystone", TRIM, .3f, .08f, true ); }
	}
	styles["steelgreen"] = (new Color( .10f, .17f, .16f ), 0, true);
	// ---- the three warehouses
	Loft( "Calloway House", -319.9f, -289.9f, -38.5f, .5f, 5, BRICK_A, "brickred", 'E', new[] { 7, 9, 7, 9 }, ( s, i, k ) => k > 0 ? (s == 'S' && i == 1 && k == 2 ? 'd' : 'w') : s == 'W' ? (i == 0 ? 'S' : i < 6 ? (i == 4 ? 'S' : 's') : 'w') : s == 'N' ? (i == 6 || i == 2 ? 'S' : 's') : s == 'E' ? (i is 4 or 6 ? 'v' : 'w') : 'w' );
	Loft( "Freight House", -319.9f, -289.9f, -80.5f, -46.5f, 4, BRICK_B, "base", 'N', new[] { 7, 8, 7, 8 }, ( s, i, k ) => k > 0 ? (s == 'N' && i == 5 && k == 2 ? 'd' : 'w') : s == 'W' ? (i == 4 ? 'S' : 'h') : s == 'E' ? (i == 2 ? 'v' : 'b') : s == 'S' ? (i == 3 ? 'd' : 'h') : 'b' );
	Loft( "Union Store", -262f, -237.5f, -80.5f, -36.5f, 3, BRICK_C, "brickbuff", 'W', new[] { 6, 10, 6, 10 }, ( s, i, k ) => k > 0 ? 'w' : s == 'E' ? (i is 1 or 5 or 8 ? 'S' : 's') : s == 'S' ? 's' : s == 'W' ? (i is 4 or 6 or 8 ? 'v' : 'w') : 'w' );
	// ---- strong corner to the tunnel road: raised stone-dressed corner with clocks and a roof sign
	{ bld = "Corner tower"; float R = FL( 5 ), x0 = -319.9f, x1 = -315.5f, y0 = -3.9f, y1 = .5f; var fs = new[] { Fr( x0, y0, 0, -1 ), Fr( x1, y0, 1, 0 ), Fr( x1, y1, 0, 1 ), Fr( x0, y1, -1, 0 ) }; foreach ( var f in fs ) { Wall( f, 4.4f, R + 1.0f, R + 6.2f, .35f, BRICK_A, BRICK_A, "brickred", "brickred" ); B( "stone" ); foreach ( float a in new[] { 0f, 3.85f } ) for ( int i = 0; i < 9; i++ ) OB( f, STONE, a + (a > 0 && i % 2 == 0 ? .0f : 0), a + .55f, 0, .08f, R + 1.2f + i * .55f, R + 1.65f + i * .55f ); OB( f, TRIM, -.1f, 4.5f, 0, .3f, R + 6.0f, R + 6.3f ); OB( f, TRIM, -.2f, 4.6f, 0, .45f, R + 6.3f, R + 6.5f ); KitPut( "clock_facade", At( f, 2.2f, .012f, R + 3.9f ), YawOf( f.n ) + 90, root, null, 1.5f ); }
		B( "stone" ); foreach ( var f in new[] { fs[2], fs[3] } ) foreach ( float a in f.n.x < 0 ? new[] { 0f } : new[] { 3.85f } ) for ( int i = 0; i < 38; i++ ) OB( f, STONE, a, a + (i % 2 == 0 ? .55f : .42f), .13f, .2f, F + .75f + i * .55f, F + 1.2f + i * .55f );
		B( "copper" ); var ap = V3( (x0 + x1) / 2, (y0 + y1) / 2, R + 10.4f ); var q = new[] { V3( x0 - .45f, y0 - .45f, R + 6.5f ), V3( x1 + .45f, y0 - .45f, R + 6.5f ), V3( x1 + .45f, y1 + .45f, R + 6.5f ), V3( x0 - .45f, y1 + .45f, R + 6.5f ) }; for ( int i = 0; i < 4; i++ ) { var a = q[i]; var b = q[(i + 1) % 4]; Face( SEAM, new[] { a, b, ap }, new Vector2[] { new( 0, 0 ), new( 1.65f, 0 ), new( .83f, -1.4f ) } ); } B( "gold" ); Lathe( METAL, ap - V3( 0, 0, .15f ), 10, (.1f, 0), (.2f, .2f), (.05f, .4f), (.02f, 1.6f) );
		B( "iron" ); foreach ( float z in new[] { R + 2.2f, R + 4.75f } ) Bar( METAL, V3( -314.2f, .1f, z ), V3( -291.2f, .1f, z ), .1f, .14f ); for ( float x = -314f; x < -291; x += 2.85f ) { Bar( METAL, V3( x, .1f, R + 1.1f ), V3( x, .1f, R + 4.9f ), .1f, .1f ); Bar( METAL, V3( x, .05f, R + 4.6f ), V3( x, -2.4f, R + .05f ), .07f, .07f ); } B( "black" ); OB( Fr( -291f, .16f, 0, 1 ), METAL, 0, 23.4f, -.12f, 0, R + 2.25f, R + 4.7f ); foreach ( int s in new[] { 1, -1 } ) Text( "CALLOWAY YARD", V3( -302.7f, .1f + s * .14f, R + 3.5f ), V3( 0, s, 0 ), 1.75f, new Color( 1f, .80f, .42f ), "Poppins", 800 ); }
	foreach ( var (s, x, y, z, nx, ny, cap) in new[] { ("CALLOWAY & SONS", -319.9f, -19f, FL( 4 ) - .42f, -1f, 0f, .62f), ("DRY GOODS WAREHOUSE", -304.9f, .5f, FL( 4 ) - .42f, 0f, 1f, .62f), ("CALLOWAY FREIGHT HOUSE", -304.9f, -80.5f, FL( 3 ) - .42f, 0f, -1f, .6f), ("UNION STREET STORES", -237.5f, -58.5f, FL( 2 ) - .42f, 1f, 0f, .6f) } ) { var f = Fr( x, y, nx, ny ); float w = s.Length * cap * .47f + .5f; bld = "Signs"; B( "cream" ); OB( f, PLAIN, -w, w, .13f, .16f, z - .36f, z + .36f ); Text( s, At( f, 0, .17f, z ), f.n, cap * .82f, new Color( .12f, .11f, .10f ), "Georgia" ); }
	bld = "Roofscape"; Tank( -310f, -26f, FL( 5 ) ); Tank( -312.5f, -70f, FL( 4 ) ); Tank( -244.5f, -72f, FL( 3 ) ); foreach ( var (id, x, y, z) in new[] { (1, -300f, -14f, 5), (4, -304f, -30f, 5), (5, -302f, -66f, 4), (2, -297f, -74f, 4), (4, -250f, -50f, 3), (1, -243f, -60f, 3) } ) Put( S + $"industrial/roof_vents/roof_vent_{id}.vmdl", V3( x, y, FL( z ) ), 0, root ); foreach ( var (x, y, z) in new[] { (-314f, -13f, 5), (-300f, -58f, 4), (-255f, -62f, 3) } ) Put( "aircon_unit_large_64x64_a", V3( x, y, FL( z ) ), 0, root );
	bld = "Fire escapes"; // each lowest flight starts beside a window or between two shop fronts, clear of every door; all end on the roof
	void Escape( (Vector3 o, Vector3 u, Vector3 n) f, float a0, int n ) => FireEscape( f, a0, a0 + 6.4f, Enumerable.Range( 1, n - 1 ).Select( k => FL( k ) + .75f ).Append( FL( n ) + 1.22f ).ToArray(), 43.15f, 1, FL( n ), .35f );
	Escape( Fr( -319.9f, .5f, -1, 0 ), 28.5f, 5 ); Escape( Fr( -237.5f, -80.5f, 1, 0 ), 29.3f, 3 ); Escape( Fr( -289.9f, -80.5f, 1, 0 ), 12.6f, 4 );
	// ---- bridge over the alley, third floor
	{ bld = "Bridge"; float x = -319.9f + 30f / 7 * 1.5f, z = FL( 2 ), l = 8f; var w = Fr( x - 1.3f, -38.5f, -1, 0 ); var e = Fr( x + 1.3f, -46.5f, 1, 0 ); B( "boards" ); Top( OLDBOARDS, x - 1.3f, x + 1.3f, -47f, -38f, z + .004f ); foreach ( var f in new[] { w, e } ) { Wall( f, l, z - .3f, z + 3.1f, .08f, RIB, BOARDS, "steelgreen", "under", (.6f, 3.7f, z + 1.05f, z + 2.35f), (4.3f, 7.4f, z + 1.05f, z + 2.35f) ); Sash( f, .6f, 3.7f, z + 1.05f, z + 2.35f, 4, 2, "iron", .005f ); Sash( f, 4.3f, 7.4f, z + 1.05f, z + 2.35f, 4, 2, "iron", .005f ); B( "iron" ); foreach ( float h in new[] { -.35f, 3.05f } ) OB( f, METAL, 0, l, 0, .12f, z + h, z + h + .16f ); for ( int i = 0; i < 4; i++ ) Bar( METAL, At( f, i * 2f, .06f, z + (i % 2 == 0 ? -.2f : 3f) ), At( f, i * 2f + 2, .06f, z + (i % 2 == 0 ? 3f : -.2f) ), .08f, .08f ); }
		B( "iron" ); Under( METAL, x - 1.3f, x + 1.3f, -46.5f, -38.5f, z - .3f ); B( "under" ); Under( BOARDS, x - 1.3f, x + 1.3f, -46.5f, -38.5f, z + 2.9f ); B( "roof" ); foreach ( int s in new[] { -1, 1 } ) { var a = new[] { V3( x + s * 1.5f, -46.5f, z + 3.1f ), V3( x + s * 1.5f, -38.5f, z + 3.1f ), V3( x, -38.5f, z + 3.7f ), V3( x, -46.5f, z + 3.7f ) }; Face( SEAM, s > 0 ? a : a.Reverse().ToArray() ); } }
	// ---- boiler house and chimney on the Union and Depot corner
	{ bld = "Boiler house"; float x0 = -252.5f, x1 = -237.5f, y0 = -12.5f, y1 = .5f, zt = F + 6.6f; var fs = new[] { (Fr( x0, y0, 0, -1 ), 15f, 3), (Fr( x1, y0, 1, 0 ), 13f, 3), (Fr( x1, y1, 0, 1 ), 15f, 3), (Fr( x0, y1, -1, 0 ), 13f, 3) }; int si = 0;
		foreach ( var (f, l, b) in fs ) { bool south = si++ == 0; float p = l / b; var ops = Enumerable.Range( 0, b ).Select( i => south && i == 1 ? (p * 1.5f - 2.1f, p * 1.5f + 2.1f, F, F + 4.3f) : (p * (i + .5f) - 1.2f, p * (i + .5f) + 1.2f, F + 1f, F + 4.9f) ).ToArray(); Wall( f, l, F - .6f, zt, T, BRICK_A, BRICK_OLD, "brickred", "whitebrick", ops ); for ( int i = 0; i < b; i++ ) { var (a0, a1, za, zb) = ops[i]; if ( south && i == 1 ) { LiftDoor( f, a0, a1, F, 4.3f - .0f, T, false, "steelgreen", "B" ); continue; } Sash( f, a0, a1, za, zb, 3, 6, "steelgreen", .2f ); Arch( f, a0, a1, zb, 1.2f, T, BRICK_A, BRICK_OLD, "brickred", "whitebrick", STONE, "stone", .34f, .05f, 8 ); B( "stone" ); OB( f, TRIM, a0 - .15f, a1 + .15f, -.2f, .1f, za - .15f, za ); }
			B( "brickred" ); for ( int i = 0; i <= b; i++ ) { float c = Math.Clamp( p * i, .4f, l - .4f ); OB( f, BRICK_A, c - .4f, c + .4f, 0, .15f, F - .5f, zt - .5f ); } B( "stone" ); OB( f, TRIM, 0, l, 0, .22f, zt - .5f, zt - .25f ); Wall( f, l, zt, zt + 2.6f, .3f, BRICK_A, BRICK_A, "brickred", "brickred" ); }
		Coping( new Vector2[] { new( x0, y0 ), new( x1, y0 ), new( x1, y1 ), new( x0, y1 ) }, zt + 2.6f, "stone", TRIM, .3f, .1f, true ); B( "floor" ); Top( CONCR, x0 + .1f, x1 - .1f, y0 + .05f, y1 - .1f, F ); B( "deck" ); Under( RIB, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, F + 9.0f ); B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, F + 9.02f ); B( "truss" ); foreach ( float y in new[] { -9f, -6f, -3f } ) IBeam( METAL, V3( x0 + .3f, y, F + 8.75f ), V3( x1 - .3f, y, F + 8.75f ), Vector3.Up, .5f, .2f );
		HiBay( -249f, -6f, F + 8.5f ); HiBay( -241f, -6f, F + 8.5f ); Lamp( V3( -245, -6, F + 5 ), 13, Warm( 2f ), root ); Text( "BOILER HOUSE  1911", V3( -245, .53f, zt + 1.3f ), V3( 0, 1, 0 ), .62f, new Color( .9f, .84f, .7f ), "Georgia" ); Text( "BOILER HOUSE", V3( -237.47f, -6, zt + 1.3f ), V3( 1, 0, 0 ), .62f, new Color( .9f, .84f, .7f ), "Georgia" );
		var ch = V3( -256.2f, -7f, 43f ); B( "stone" ); OB( Fr( ch.x, ch.y, 0, -1 ), STONE, -1.9f, 1.9f, -1.9f, 1.9f, 42.6f, 45.2f ); B( "brickred" ); Tube( BRICK_A, ch + V3( 0, 0, 2.2f ), ch + V3( 0, 0, 30 ), 1.6f, 1.05f, 16, false ); B( "stone" ); foreach ( var (h, r) in new[] { (2.2f, 1.75f), (27.4f, 1.24f), (29.6f, 1.4f), (30f, 1.25f) } ) Tube( TRIM, ch + V3( 0, 0, h ), ch + V3( 0, 0, h + .35f ), r, -1, 16 ); B( "iron" ); foreach ( float h in new[] { 9f, 15f, 21f } ) Tube( METAL, ch + V3( 0, 0, h ), ch + V3( 0, 0, h + .12f ), 1.63f - .0198f * (h - 2.2f), -1, 16, false ); }
	// ---- court, alley, yard walls and gates
	bld = "Court"; B( "plaza" ); Lay( PAVER, -289.9f, -262f, -80.5f, .5f, 43.152f ); Lay( PAVER, -319.9f, -289.9f, -46.5f, -38.5f, 43.152f ); B( "asph" ); Lay( ASPH, -262f, -237.5f, -36.5f, .5f, 43.15f ); B( "drain" ); OB( Fr( -276, -80, 1, 0 ), CONCR, 0, 80, -.2f, .2f, 43f, 43.158f );
	foreach ( float y in new[] { -80.5f, .5f } )
	{	// iron gateway with a name arch
		foreach ( float x in new[] { -289.2f, -281f, -271f, -262.7f } ) { B( "brickred" ); OB( Fr( x, y, 0, -1 ), BRICK_A, -.45f, .45f, y < -1 ? -.9f : 0, y < -1 ? 0 : .9f, 42.7f, 46.6f ); B( "stone" ); OB( Fr( x, y, 0, -1 ), TRIM, -.55f, .55f, y < -1 ? -1f : -.1f, y < -1 ? .1f : 1f, 46.6f, 46.85f ); } float yc = y < -1 ? y + .45f : y - .45f; B( "iron" ); foreach ( var (a, b) in new[] { (-288.7f, -281.5f), (-270.5f, -263.2f) } ) Rail( V3( a, yc, 43.15f ), V3( b, yc, 43.15f ), 2.6f, .17f, true );
		Vector3 Ac( float t, float h ) => V3( -281 + 10 * t, yc, 47.4f + h + 1.3f * MathF.Sin( MathF.PI * t ) ); for ( int i = 0; i < 12; i++ ) foreach ( float h in new[] { 0f, .95f } ) Bar( METAL, Ac( i / 12f, h ), Ac( (i + 1) / 12f, h ), .06f, .08f ); foreach ( float x in new[] { -281f, -271f } ) Bar( METAL, V3( x, yc, 46.8f ), V3( x, yc, 48.35f ), .08f, .08f ); for ( int i = 0; i < 12; i++ ) { var q = new[] { Ac( i / 12f, 0 ), Ac( (i + 1) / 12f, 0 ), Ac( (i + 1) / 12f, .95f ), Ac( i / 12f, .95f ) }; Quad( METAL, q[0], q[1], q[2], q[3] ); Quad( METAL, q[3], q[2], q[1], q[0] ); }   // sheet between the bands, one letter after the other on it
		const string yardName = "CALLOWAY YARD"; int ys = y < -1 ? -1 : 1; for ( int i = 0; i < yardName.Length; i++ ) if ( yardName[i] != ' ' ) Text( yardName[i].ToString(), Ac( .5f - ys * (i - 6) * .058f, .475f ) + V3( 0, ys * .012f, 0 ), V3( 0, ys, 0 ), .5f, new Color( .95f, .82f, .5f ), "Georgia" );
	}
	Wall( Fr( -252.5f, .5f, 0, 1 ), 9.3f, 42.7f, 45.2f, .3f, BRICK_A, BRICK_A, "brickred", "brickred" ); B( "stone" ); OB( Fr( -252.5f, .5f, 0, 1 ), TRIM, 0, 9.3f, -.35f, .05f, 45.2f, 45.32f ); for ( int i = 0; i < 6; i++ ) Mark( -261.5f + i * 3 - .05f, -261.5f + i * 3 + .05f, -36, -31, 43.17f );
	Car( "vista_pickup", -257, -33.3f, 43.15f, 90, new Color( .35f, .1f, .08f ) ); Car( "vista_van", -251, -33.3f, 43.15f, 90, new Color( .8f, .8f, .78f ) );
	foreach ( var (x, y) in new[] { (-276f, -66f), (-276f, -22f) } ) { B( "greystone" ); foreach ( var (a0, a1, d0, d1) in new[] { (-1.6f, 1.6f, 1.3f, 1.6f), (-1.6f, 1.6f, -1.6f, -1.3f), (-1.6f, -1.3f, -1.3f, 1.3f), (1.3f, 1.6f, -1.3f, 1.3f) } ) OB( Fr( x, y, 0, -1 ), STONE, a0, a1, d0, d1, 43.1f, 43.6f ); B( "base" ); Top( DIRT, x - 1.3f, x + 1.3f, y - 1.3f, y + 1.3f, 43.5f ); KitPut( y < -40 ? "oak_tree_plaza_round" : "oak_tree_plaza_spread", V3( x, y, 43.45f ), MathF.Abs( y * 37 ) % 360, root ); foreach ( int s in new[] { -1, 1 } ) Sub( S + "park/timber_park_bench/timber_park_bench.vmdl", V3( x + s * 2.4f, y, 43.16f ), s > 0 ? 0 : 180, root ); }
	foreach ( var (m, x, y, a) in new[] { ("warehouse/woodencrates/woodencrate_02", -288.6f, -30f, 90f), ("warehouse/woodencrates/woodencrate_01", -288.9f, -27.8f, 8f), ("warehouse/wooden_pallet/pallet", -263.6f, -70.5f, 0f), ("warehouse/woodencrates/woodencrate_01", -263.2f, -53.6f, 4f) } ) Sub( S + m + ".vmdl", V3( x, y, 43.16f ), a, root ); Put( "metalwheelybin02", V3( -296f, -45.6f, 43.16f ), 0, root ); Put( "metalwheelybin04", V3( -299f, -45.6f, 43.16f ), 0, root ); foreach ( var (f, a) in new[] { (Fr( -289.9f, -38.5f, 1, 0 ), 10f), (Fr( -262f, -36.5f, -1, 0 ), 15f), (Fr( -262f, -36.5f, -1, 0 ), 33f), (Fr( -289.9f, -80.5f, 1, 0 ), 24f) } ) WallLamp( f, a, F + 4.1f, YawOf( f.n ) );
	// ---- ground floor of the freight house: the live music bar THE FREIGHT ROOM stands under its own root, tools/music_bar.cs (run it after this script). Only the words over its stage are here, for the signs system
	{ bld = "Freight Room"; Text( "THE FREIGHT ROOM", V3( -307.5f, -55.6f, F + 2.55f ), V3( 0, -1, 0 ), .5f, new Color( 1f, .2f, .35f ), "Poppins" ); }
	End( "Calloway Yard" );
}
cancellationToken.ThrowIfCancellationRequested();


// =====================================================================================================================
// C4R1  CARNEGIE LIBRARY with reading garden, DEPOT filling station with car wash, CANAL STREET tyre and repair garage
// =====================================================================================================================
if ( parts.Contains( 'C' ) )
{
	Begin( "Library and Station" ); const float F = 43.2f; string MD = S + "doors/doorframes/doorframe_metal_single.vmdl", WD = S + "doors/doorframes/doorframe_single.vmdl"; var rnd = new Random( 41 );
	void Case( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, int rows, float dp = .32f )
	{	// bookcases side by side, backs on the frame
		int c = Math.Max( 1, (int)((a1 - a0 + .05f) / 1f) ); for ( int i = 0; i < c; i++ ) KitAny( rows > 6 ? "case_books_tall case_books_mixed case_books_tall:teak case_books_mixed:teak" : "case_books_tall case_books_tall:teak case_books_tall:pale", At( f, a0 + (a1 - a0) * (i + .5f) / c, 0, z ), YawOf( f.n ) + 90, root, 4 );
	}
	// ---------------- library
	{
		const float X0 = -214.5f, X1 = -180, Y0 = -34, Y1 = .3f, T = .5f, WH = F + 9.6f, L2 = F + 4.55f; bld = "Library front"; var w = Fr( X0, Y1, -1, 0 ); var n = Fr( X1, Y1, 0, 1 ); var e = Fr( X1, Y0, 1, 0 ); var s = Fr( X0, Y0, 0, -1 ); float LW = Y1 - Y0, LN = X1 - X0;
		void Face4( (Vector3 o, Vector3 u, Vector3 n) f, float l, string zone, (float c, bool split)[] win, (float, float, float, float)[] extra = null )
		{
			bld = zone; var ops = win.Select( q => (q.c - 1.5f, q.c + 1.5f, F + 1.2f, F + 8f) ).ToArray(); Wall( f, l, F - .6f, WH, T, STONE, PLASTER, "stone", "wall", extra is null ? ops : ops.Concat( extra ).ToArray() );
			foreach ( var (c, split) in win )
			{
				float a = c - 1.5f, b = c + 1.5f; if ( split ) { Sash( f, a, b, F + 1.2f, F + 3.7f, 3, 3, "steelgreen", .2f ); Sash( f, a, b, F + 5.3f, F + 8f, 3, 4, "steelgreen", .2f ); B( "copper" ); OB( f, METAL, a, b, -.5f, -.16f, F + 3.7f, F + 5.3f ); for ( int i = 0; i < 3; i++ ) OB( f, METAL, a + .12f + i * .98f, a + .9f + i * .98f, -.16f, -.11f, F + 3.95f, F + 5.05f ); } else Sash( f, a, b, F + 1.2f, F + 8f, 3, 8, "steelgreen", .2f, GLASS, .07f, .035f );
				Arch( f, a, b, F + 8f, 1.5f, T, STONE, PLASTER, "stone", "wall", PLASTER, "lime", .38f, .07f, 10 ); B( "lime" ); OB( f, PLASTER, c - .2f, c + .2f, 0, .17f, F + 7.9f, F + 8.6f ); OB( f, PLASTER, a - .2f, b + .2f, -.2f, .13f, F + 1.0f, F + 1.2f ); foreach ( float q in new[] { a - .38f, b } ) { OB( f, PLASTER, q, q + .38f, 0, .07f, F + 1.2f, F + 6.4f ); OB( f, PLASTER, q - .05f, q + .43f, 0, .13f, F + 6.4f, F + 6.6f ); }
			}
			B( "granite" ); float at = 0; foreach ( var (g0, g1, z0, _) in (extra ?? Array.Empty<(float, float, float, float)>()).Where( g => g.Item3 < F + .1f ).OrderBy( g => g.Item1 ).Append( (l, l, 0f, 0f) ) ) { if ( g0 - at > .1f ) OB( f, STONE, at, g0, 0, .12f, F - .5f, F + .8f ); at = g1; }
			B( "lime" ); foreach ( float c in new[] { 0f, l - .7f } ) for ( int i = 0; i < 14; i++ ) OB( f, STONE, c, c + .7f, 0, .08f, F + .85f + i * .62f, F + 1.4f + i * .62f );
			OB( f, PLASTER, 0, l, 0, .1f, WH - .75f, WH - .55f );
		}
		float wp = LN / 6, ep = LW / 6; Face4( n, LN, "Library north", Enumerable.Range( 0, 6 ).Select( i => (wp * (i + .5f), false) ).ToArray() ); Face4( s, LN, "Library south", Enumerable.Range( 0, 6 ).Select( i => (wp * (i + .5f), true) ).ToArray() ); Face4( e, LW, "Library east", Enumerable.Range( 0, 6 ).Where( i => i != 3 ).Select( i => (ep * (i + .5f), i < 4) ).ToArray(), new[] { (ep * 3.5f - HW, ep * 3.5f + HW, F, F + DH) } );
		var doorsW = new[] { 13.55f, 17.15f, 20.75f }; Face4( w, LW, "Library front", new[] { (5.6f, false), (28.9f, true) }, doorsW.Select( c => (c - 1.25f, c + 1.25f, F, F + 3.5f) ).Concat( doorsW.Select( c => (c - 1.25f, c + 1.25f, F + 4.9f, F + 8f) ) ).ToArray() );
		foreach ( float c in doorsW ) { Shop( w, c - 1.25f, c + 1.25f, F, F + 3.5f, c - 1.25f, c + 1.25f, 0, 0, "bronze", PLAIN, "bronze", F + 3.6f, 95 ); Sash( w, c - 1.25f, c + 1.25f, F + 4.9f, F + 8f, 3, 4, "steelgreen", .2f ); Arch( w, c - 1.25f, c + 1.25f, F + 8f, 1.25f, T, STONE, PLASTER, "stone", "wall", PLASTER, "lime", .3f, .07f, 8 ); B( "lime" ); OB( w, PLASTER, c - 1.45f, c + 1.45f, 0, .2f, F + 3.5f, F + 3.9f ); OB( w, PLASTER, c - 1.45f, c + 1.45f, 0, .12f, F + 4.75f, F + 4.9f ); }
		// portico: four stone columns, entablature and pediment
		const float PC = 17.15f, PH = 6.6f; bld = "Library front"; foreach ( float c in new[] { PC - 5.5f, PC - 1.85f, PC + 1.85f, PC + 5.5f } ) { var p = At( w, c, 2.15f, F ); B( "limesmooth" ); Lathe( PLASTER, p, 20, (.62f, -.1f), (.62f, .18f), (.55f, .2f), (.58f, .3f), (.5f, .42f), (.46f, .5f), (.47f, 3.2f), (.4f, 7.7f), (.44f, 7.75f), (.44f, 7.85f), (.6f, 8.1f), (.62f, 8.2f) ); B( "lime" ); OB( w, PLASTER, c - .66f, c + .66f, 1.49f, 2.81f, F + 8.2f, F + 8.42f ); OB( w, PLASTER, c - .45f, c + .45f, 0, .22f, F, F + 8.42f ); }
		OB( w, PLASTER, PC - PH + .4f, PC + PH - .4f, 0, 2.65f, F + 8.42f, F + 9.6f ); OB( w, PLASTER, PC - PH + .1f, PC + PH - .1f, 0, 2.9f, F + 9.6f, F + 9.75f ); for ( float a = PC - PH + .4f; a < PC + PH - .5f; a += .4f ) OB( w, PLASTER, a, a + .22f, 2.65f, 2.82f, F + 9.42f, F + 9.6f ); Text( "IRONVALE PUBLIC LIBRARY", At( w, PC, 2.67f, F + 8.95f ), w.n, .46f, new Color( .14f, .12f, .1f ), "Georgia" );
		{ float a0 = PC - PH, a1 = PC + PH, zb = F + 9.75f, zp = F + 12.6f; B( "stone" ); FQ( w, STONE, V3( a0, 2.45f, zb ), V3( a1, 2.45f, zb ), V3( PC, 2.45f, zp ) ); B( "lime" ); foreach ( int q in new[] { -1, 1 } ) { var a = At( w, PC + q * (PH + .15f), 1.55f, zb + .1f ); var b = At( w, PC, 1.55f, zp + .12f ); Bar( PLASTER, a, b, 3.0f, .34f ); B( "copper" ); var g = new[] { V3( PC + q * (PH + .3f), 3.1f, zb + .25f ), V3( PC, 3.1f, zp + .32f ), V3( PC, -5f, zp + .32f ), V3( PC + q * (PH + .3f), -5f, zb + .25f ) }; FQ( w, SEAM, g ); FQ( w, SEAM, g.Reverse().ToArray() ); B( "lime" ); } KitPut( "clock_facade", At( w, PC, 2.46f, F + 10.85f ), 270, root, "green", 1.05f ); }
		// cornice, copper hipped roof, lantern
		bld = "Library roof"; B( "lime" ); var ring = new Vector2[] { new( X0, Y0 ), new( X1, Y0 ), new( X1, Y1 ), new( X0, Y1 ) }; Sweep( PLASTER, new Vector2[] { new( 0, WH - .3f ), new( .15f, WH - .25f ), new( .15f, WH ), new( .5f, WH + .1f ), new( .5f, WH + .3f ), new( .62f, WH + .5f ), new( -.6f, WH + .5f ) }, ring, true );
		{ float z0 = WH + .5f, z1 = z0 + 5.2f, i = 9.6f, o = .55f; var a = new[] { V3( X0 - o, Y0 - o, z0 ), V3( X1 + o, Y0 - o, z0 ), V3( X1 + o, Y1 + o, z0 ), V3( X0 - o, Y1 + o, z0 ) }; var b = new[] { V3( X0 + i, Y0 + i, z1 ), V3( X1 - i, Y0 + i, z1 ), V3( X1 - i, Y1 - i, z1 ), V3( X0 + i, Y1 - i, z1 ) }; float sl = MathF.Sqrt( 5.2f * 5.2f + 10.15f * 10.15f ) / 3.2f;
			for ( int k = 0; k < 4; k++ ) { var p = a[k]; var q = a[(k + 1) % 4]; float l = (q - p).Length / 3.2f, m = 10.15f / 3.2f; B( "copper" ); Face( SEAM, new[] { p, q, b[(k + 1) % 4], b[k] }, new Vector2[] { new( 0, 0 ), new( l, 0 ), new( l - m, -sl ), new( m, -sl ) } ); B( "coppertrim" ); Bar( METAL, p + V3( 0, 0, .05f ), b[k] + V3( 0, 0, .05f ), .22f, .14f ); Bar( METAL, b[k], b[(k + 1) % 4], .3f, .3f ); } B( "base" ); Top( BITUMEN, X0 + i, X1 - i, Y0 + i, Y1 - i, z1 );
			var c = V3( (X0 + X1) / 2, (Y0 + Y1) / 2, z1 ); B( "limesmooth" ); Lathe( PLASTER, c, 8, (2.6f, 0), (2.6f, .9f), (2.8f, 1f), (2.8f, 1.15f), (2.3f, 1.2f) ); for ( int k = 0; k < 8; k++ ) { float t = (k + .0f) * MathF.Tau / 8; Tube( PLASTER, c + V3( 2.15f * MathF.Cos( t ), 2.15f * MathF.Sin( t ), 1.15f ), c + V3( 2.15f * MathF.Cos( t ), 2.15f * MathF.Sin( t ), 4f ), .2f, -1, 8, false ); } B( "glass" ); Tube( FROST, c + V3( 0, 0, 1.2f ), c + V3( 0, 0, 4f ), 2f, -1, 8, false ); B( "limesmooth" ); Lathe( PLASTER, c + V3( 0, 0, 4f ), 8, (2.4f, 0), (2.7f, .2f), (2.7f, .35f) ); B( "copperdome" ); Lathe( PLASTER, c + V3( 0, 0, 4.35f ), 16, (2.6f, 0), (2.45f, .7f), (2.0f, 1.4f), (1.25f, 1.95f), (.35f, 2.25f), (.12f, 2.5f), (.05f, 4.2f), (.01f, 4.3f) ); }
		// ---- inside
		const float ix0 = X0 + T, ix1 = X1 - T, iy0 = Y0 + T, iy1 = Y1 - T, YR = -10.8f, YS = -23.1f, XV = -198f, CZ = F + 9.2f; bld = "Library floors"; B( "boards" ); Top( BOARDS, ix0 - .1f, ix1 + .1f, YR, iy1 + .1f, F ); Top( BOARDS, ix0 - .1f, ix1 + .1f, iy0 - .1f, YS, F ); B( "base" ); Top( CHECK, ix0 - .3f, ix1 + .1f, YS, YR, F );
		B( "white" ); Under( SMOOTH, ix0 - .1f, ix1 + .1f, iy0 - .1f, iy1 + .1f, CZ ); for ( int i = 1; i < 6; i++ ) { float x = X1 - wp * i; OB( Fr( x, YR + .1f, 0, -1 ), PLASTER, -.22f, .22f, -(iy1 - YR - .1f), 0, CZ - .45f, CZ - .001f ); } foreach ( float y in new[] { -7.3f, -3.8f } ) OB( Fr( ix0, y, 0, -1 ), PLASTER, 0, ix1 - ix0, -.15f, .15f, CZ - .3f, CZ - .002f );
		B( "boards" ); Top( BOARDS, ix0 - .1f, ix1 + .1f, iy0 - .1f, YS, L2 ); Top( BOARDS, XV, ix1 + .1f, YS, YR, L2 ); B( "white" ); Under( SMOOTH, ix0 - .1f, ix1 + .1f, iy0 - .1f, YS, L2 - .35f ); Under( SMOOTH, XV, ix1 + .1f, YS, YR, L2 - .35f ); OB( Fr( XV, YR, -1, 0 ), PLASTER, 0, YR - YS, 0, .08f, L2 - .4f, L2 - .002f );
		bld = "Library walls"; float Ax( float x ) => ix1 - x; Wall( Fr( ix1, YR + .1f, 0, 1 ), ix1 - ix0, F, CZ, .2f, PLASTER, PLASTER, "sage", "wall", (Ax( -207 ) - 1.32f, Ax( -207 ) + 1.32f, F, F + DH), (Ax( -186 ) - 1.32f, Ax( -186 ) + 1.32f, F, F + DH), (Ax( -194.5f ) - 1.6f, Ax( -194.5f ) + 1.6f, L2 + 1f, L2 + 3.6f), (Ax( -186 ) - 1.6f, Ax( -186 ) + 1.6f, L2 + 1f, L2 + 3.6f) );
		foreach ( float x in new[] { -194.5f, -186f } ) { Arch( Fr( ix1, YR + .1f, 0, 1 ), Ax( x ) - 1.6f, Ax( x ) + 1.6f, L2 + 3.6f, 1.2f, .2f, PLASTER, PLASTER, "sage", "wall", PLASTER, "lime", .2f, .05f, 8 ); B( "iron" ); Rail( V3( x - 1.6f, YR, L2 + 1f ), V3( x + 1.6f, YR, L2 + 1f ), .35f, .16f ); } foreach ( float x in new[] { -207f, -186f } ) DoubleAt( x, YR, F, 90, "wooden_door_01d", false, 95 );
		Wall( Fr( ix1, YS + .1f, 0, 1 ), ix1 - ix0, F, CZ, .2f, PLASTER, PLASTER, "wall", "wall", (Ax( -207 ) - 1.32f, Ax( -207 ) + 1.32f, F, F + DH), (Ax( -186 ) - 1.32f, Ax( -186 ) + 1.32f, F, F + DH), (Ax( -189 ) - 1.5f, Ax( -189 ) + 1.5f, L2, L2 + 3f) ); foreach ( float x in new[] { -207f, -186f } ) DoubleAt( x, YS, F, 90, "wooden_door_01d", false, 95 );
		{ var sf = Fr( -205f, -15.45f, -1, 0 ); Flight( sf, 0, 3f, F, 26, .175f, .28f, STONE, "lime" ); B( "iron" ); foreach ( float a in new[] { .06f, 2.94f } ) Rail( At( sf, a, 0, F + .09f ), At( sf, a, -7f, L2 - .09f ), 1f, .16f ); Rail( V3( XV + .05f, YR - .1f, L2 ), V3( XV + .05f, -15.4f, L2 ), 1.08f, .14f ); Rail( V3( XV + .05f, -18.5f, L2 ), V3( XV + .05f, YS + .1f, L2 ), 1.08f, .14f ); }
		var ed = At( e, ep * 3.5f, -T / 2, F ); DoorAt( ed.x, ed.y, F, 0, "metaldoor04a", MD, 0, new Color( .2f, .28f, .26f ) );
		// reading room: long oak tables with green lamps, wall cases; stacks behind; issue desk in the hall
		bld = "Library furniture"; for ( int i = 0; i < 6; i++ ) foreach ( float y in new[] { -7.4f, -3.4f } )
		{
			float x = X1 - wp * (i + .5f); if ( i == 0 && y < -5 || i == 4 && y < -5 ) continue; var f = Fr( x, y, 0, -1 ); K( "table_reading", x, y, F, 90 );
			foreach ( float a in new[] { -.8f, .8f } ) K( "lamp_desk_bank", x + a, y, F + .782f, 90, 1, false );
			foreach ( float a in new[] { -1f, .15f, 1.15f } ) foreach ( int d in new[] { -1, 1 } ) if ( rnd.Next( 6 ) > 0 ) Sub( S + "home/wooden_chair/wooden_chair.vmdl", At( f, a, d * .85f, F ), YawOf( f.n * -d ) + rnd.Next( -9, 9 ), root ); if ( i % 2 == 0 ) Put( "book_01", At( f, .1f, .2f, F + .81f ), rnd.Next( 360 ), root, 1, null, false );
		}
		var rs = Fr( ix1, YR + .1f, 0, 1 ); foreach ( var (a, b) in new[] { (.3f, 3.9f), (7.2f, 12.4f), (12.8f, 18.4f), (18.8f, 24.6f), (28f, 33.2f) } ) Case( rs, a, b, F, 7 ); for ( int i = 0; i < 7; i++ ) { float x = -211.5f + i * 3.1f + (i > 1 ? 1.4f : 0) + (i > 4 ? .3f : 0); Case( Fr( x, -32.6f, 1, 0 ), 0, 7f, F, 6 ); Case( Fr( x, -25.6f, -1, 0 ), 0, 7f, F, 6 ); }
		{ var d = Fr( -210.5f, -21.9f, 0, 1 ); d = Fr( -199.6f, -20.2f, 0, 1 ); B( "oak" ); OB( d, WOOD, 0, 5.4f, 0, .7f, F, F + 1.02f ); OB( d, WOOD, -.06f, 5.46f, -.1f, .8f, F + 1.02f, F + 1.08f ); for ( int i = 0; i < 5; i++ ) OB( d, WOOD, .1f + i * 1.06f, 1.0f + i * 1.06f, .7f, .73f, F + .18f, F + .9f ); { var mp = At( d, 1.5f, .22f, F + 1.08f ); K( "monitor_flat", mp.x, mp.y, mp.z, -90, 4, false ); } Sub( S + "office/office_chair/office_chair.vmdl", At( d, 1.6f, -.7f, F ), 90, root ); Text( "LOANS & RETURNS", At( d, 2.7f, .74f, F + .55f ), d.n, .15f, new Color( .95f, .85f, .6f ), "Georgia" ); }
		Text( "READING ROOM", V3( -207, YR - .12f, F + 3.25f ), V3( 0, -1, 0 ), .24f, new Color( .2f, .16f, .1f ), "Georgia" ); Text( "BOOK STACKS", V3( -207, YS + .12f, F + 3.25f ), V3( 0, 1, 0 ), .24f, new Color( .2f, .16f, .1f ), "Georgia" ); Text( "ASSEMBLY ROOMS", V3( -189, YS + .12f, L2 + 3.3f ), V3( 0, 1, 0 ), .22f, new Color( .2f, .16f, .1f ), "Georgia" );
		void Globe( float x, float y, float z, float top ) => HangAny( "light_arms light_bowl", V3( x, y, top ), top - z + .1f, root );
		foreach ( float x in new[] { -206f, -197f, -188f } ) Globe( x, -5.4f, F + 5.8f, CZ ); Globe( -208, -17, F + 5.8f, CZ ); Lamp( V3( -205, -5.4f, F + 6.2f ), 15, Warm( 2.4f ), root ); Lamp( V3( -189, -5.4f, F + 6.2f ), 15, Warm( 2.4f ), root ); Lamp( V3( -207.5f, -17, F + 6 ), 13, Warm( 2f ), root ); Lamp( V3( -189, -17, F + 3.2f ), 10, Warm( 1.5f ), root ); Lamp( V3( -197, -28.4f, F + 3.4f ), 18, Warm( 1.9f ), root ); Lamp( V3( -195, -27, L2 + 3.6f ), 19, Warm( 2.2f ), root );
		for ( int i = 0; i < 5; i++ ) { Troffer( -210f + i * 6.6f, -28.4f, L2 - .35f, false ); Troffer( -210f + i * 6.6f, -28.4f, CZ, false ); } foreach ( float x in new[] { -193f, -186f } ) { Troffer( x, -17, L2 - .35f, false ); Troffer( x, -17, CZ, false ); }
		foreach ( var (x, a) in new[] { (-196f, 0f), (-184f, 180f) } ) Sub( S + "home/upholstered_armchair/upholstered_armchair.vmdl", V3( x, -13f, F ), a, root ); Sub( "coffeetablea", V3( -190, -13f, F ), 90, root );
	}
	// ---------------- tyre and repair garage facing Canal Street
	{
		bld = "Garage"; const float X0 = -217.5f, X1 = -189.5f, Y0 = -80.3f, Y1 = -62.3f, T = .4f, ZT = F + 8.4f; var s = Fr( X0, Y0, 0, -1 ); var e = Fr( X1, Y0, 1, 0 ); var n = Fr( X1, Y1, 0, 1 ); var w = Fr( X0, Y1, -1, 0 ); float p = 28f / 5; var ops = new List<(float, float, float, float)>(); for ( int i = 0; i < 4; i++ ) ops.Add( (p * (i + .5f) - 2.1f, p * (i + .5f) + 2.1f, F, F + 3.9f) ); ops.Add( (p * 4 + .6f, p * 5 - .6f, F, F + 3.4f) ); for ( int i = 0; i < 5; i++ ) ops.Add( (p * (i + .5f) - 1.9f, p * (i + .5f) + 1.9f, F + 5.2f, F + 6.8f) );
		Wall( s, 28, F - .5f, ZT, T, BRICK_C, CMU, "whitebrick", "whitebrick", ops.ToArray() ); for ( int i = 0; i < 4; i++ ) { LiftDoor( s, p * (i + .5f) - 2.1f, p * (i + .5f) + 2.1f, F, 3.9f, T, i is 1 or 2, "stationred", $"G{i + 1}" ); Text( $"{i + 1}", At( s, p * (i + .5f), .12f, F + 4.15f ), s.n, .2f, Color.White ); } Shop( s, p * 4 + .6f, p * 5 - .6f, F, F + 3.4f, p * 4 + .6f, p * 4 + 2.4f, 0, .5f, "stationred", PLAIN, "stationred", F + 3.5f, 95 ); for ( int i = 5; i < 10; i++ ) Sash( s, ops[i].Item1, ops[i].Item2, F + 5.2f, F + 6.8f, 5, 2, "black", .15f );
		var so = new[] { 3f, 9f, 15f }.Select( c => (c - 1.7f, c + 1.7f, F + 4f, F + 6.6f) ).ToArray(); Wall( e, 18, F - .5f, ZT, T, BRICK_C, CMU, "whitebrick", "whitebrick", so ); Wall( w, 18, F - .5f, ZT, T, BRICK_C, CMU, "whitebrick", "whitebrick", so ); foreach ( var f in new[] { e, w } ) foreach ( var (a, b, z0, z1) in so ) { Sash( f, a, b, z0, z1, 4, 3, "black", .15f ); SillLintel( f, a, b, z0, z1, "conc", TRIM ); } Wall( n, 28, F - .5f, ZT, T, BRICK_C, CMU, "whitebrick", "whitebrick", (14 - HW, 14 + HW, F, F + DH) ); DoorAt( X1 - 14, Y1 - T / 2, F, 90, "metaldoor04a", MD, 0 );
		foreach ( var (f, l) in new[] { (s, 28f), (e, 18f), (n, 28f), (w, 18f) } ) { Wall( f, l, ZT, ZT + 1f, .3f, BRICK_C, BRICK_C, "whitebrick", "whitebrick" ); B( "stationred" ); foreach ( float z in new[] { 4.55f, 7.4f, 7.7f } ) OB( f, METAL, 0, l, 0, .06f, F + z, F + z + .14f ); B( "granite" ); if ( f.Item3.y > .5f ) { OB( f, STONE, 0, 14 - HW, 0, .05f, F - .4f, F + .4f ); OB( f, STONE, 14 + HW, l, 0, .05f, F - .4f, F + .4f ); } else if ( f.Item3.y > -.5f ) OB( f, STONE, 0, l, 0, .05f, F - .4f, F + .4f ); } Coping( new Vector2[] { new( X0, Y0 ), new( X1, Y0 ), new( X1, Y1 ), new( X0, Y1 ) }, ZT + 1f, "conc", TRIM, .3f, .08f, true );
		B( "whitebrick" ); OB( s, BRICK_C, 9f, 19f, -.3f, .15f, ZT + 1.1f, ZT + 2.6f ); B( "stationred" ); OB( s, METAL, 8.9f, 19.1f, -.35f, .2f, ZT + 2.6f, ZT + 2.75f ); OB( s, METAL, 9.4f, 18.6f, .15f, .2f, ZT + 1.35f, ZT + 2.35f ); Text( "CANAL ST TYRE & AUTO", At( s, 14, .22f, ZT + 1.85f ), s.n, .5f, new Color( .97f, .94f, .85f ) ); Text( "BRAKES   TYRES   REPAIRS   BAYS TO LET", At( s, 11.2f, .03f, F + 5.0f - .05f ), s.n, .22f, new Color( .5f, .05f, .03f ) );
		B( "floor" ); Lay( CONCR, X0 + .1f, X1 - .1f, Y0 + .02f, Y1 - .1f, F ); B( "deck" ); Under( RIB, X0 + .1f, X1 - .1f, Y0 + .1f, Y1 - .1f, ZT - .02f ); B( "base" ); Top( BITUMEN, X0 + .1f, X1 - .1f, Y0 + .1f, Y1 - .1f, ZT ); B( "truss" ); for ( int i = 1; i < 5; i++ ) IBeam( METAL, V3( X0 + p * i, Y0 + T, ZT - .35f ), V3( X0 + p * i, Y1 - T, ZT - .35f ), Vector3.Up, .6f, .22f );
		var ow = Fr( X0 + p * 4 - .1f, Y0 + T, -1, 0 ); ow = Fr( X0 + p * 4, -73.5f, -1, 0 ); Wall( ow, 6.4f, F, F + 3.6f, .15f, PLASTER, PLASTER, "white", "white", (1.5f - HW, 1.5f + HW, F, F + DH), (2.9f, 5.6f, F + 1f, F + 2.4f) ); Sash( ow, 2.9f, 5.6f, F + 1f, F + 2.4f, 2, 1, "black", .02f ); Wall( Fr( X1 - T, -73.5f, 0, 1 ), p - T, F, F + 3.6f, .15f, PLASTER, PLASTER, "white", "white" ); B( "white" ); Top( SMOOTH, X0 + p * 4, X1 - T, Y0 + T, -73.5f, F + 3.6f ); Under( CEIL, X0 + p * 4, X1 - T, Y0 + T, -73.5f, F + 3.45f ); DoorAt( X0 + p * 4 + .08f, -75f, F, 0, "wooden_door_01b", WD, -95 ); B( "stationred" ); OB( Fr( X1 - 1f, -75.2f, 0, -1 ), PLAIN, -2.6f, 0, 0, .6f, F, F + 1.02f ); Sub( S + "shop/cash_register/cash_register.vmdl", V3( X1 - 1.8f, -75.5f, F + 1.02f ), 90, root, .8f ); Troffer( X1 - 3, -77, F + 3.45f, true, 6, 1.2f );
		// first bay fitted out: two-post lift, tyre racks, tool chests; the other three are clear
		KitPut( "lift_two_post", V3( -214.7f, -73f, F ), 90, root ); foreach ( float x in new[] { -214.95f, -211.6f } ) K( "rack_tyres rack_tyres:red", x, Y1 - T - .02f, F, -90 );
		K( "workbench_tools:red", -208.4f, Y1 - T - .38f, F, -90 ); K( "rack_workshop", -206.6f, Y1 - T - .02f, F, -90 ); K( "cone_traffic", -209.6f, -77.6f, F, 10 ); K( "cone_traffic", -209.4f, -76.2f, F, 40, .1f );
		Sub( "toolchest", V3( X0 + .75f, -69.5f, F ), 0, root ); Sub( "toolchest", V3( X0 + .75f, -68.2f, F ), 0, root ); foreach ( var (x, y) in new[] { (-216.8f, -66.6f), (-216.8f, -65.7f) } ) Sub( S + "warehouse/oil_drums/oil_drum_a.vmdl", V3( x, y, F ), 0, root ); foreach ( float x in new[] { -214.7f, -206f, -197.5f } ) foreach ( float y in new[] { -75f, -67f } ) HiBay( x, y, ZT - .65f ); Lamp( V3( -210.5f, -70.5f, F + 5.4f ), 15, Cool( 2.3f ), root ); Lamp( V3( -198.5f, -69f, F + 5.4f ), 15, Cool( 2.3f ), root );
	}
	// ---------------- filling station
	{
		bld = "Station canopy"; const float CX0 = -163, CX1 = -144, CY0 = -29, CY1 = -6, CZ = F + 5.1f; var cs = new[] { (Fr( CX0, CY0, 0, -1 ), 19f), (Fr( CX1, CY0, 1, 0 ), 23f), (Fr( CX1, CY1, 0, 1 ), 19f), (Fr( CX0, CY1, -1, 0 ), 23f) }; B( "canopy" ); Under( SEAM, CX0, CX1, CY0, CY1, CZ ); Top( SEAM, CX0, CX1, CY0, CY1, CZ + .75f );
		foreach ( var (f, l) in cs ) { B( "canopy" ); OB( f, PLAIN, 0, l, -.12f, 0, CZ - .05f, CZ + 1f ); B( "stationred" ); OB( f, PLAIN, -.03f, l + .03f, 0, .035f, CZ + .12f, CZ + .5f ); B( "emit" ); OB( f, EMIT, 0, l, 0, .03f, CZ + .56f, CZ + .6f ); Text( "DEPOT FUEL", At( f, 4f, .05f, CZ + .31f ), f.Item3, .27f, Color.White ); }
		foreach ( float x in new[] { -158f, -149f } ) foreach ( float y in new[] { -23f, -12f } )
		{
			var f = Fr( x, y, 0, -1 ); B( "conc" ); OB( f, CONCR, -.65f, .65f, -3f, 3f, 43.1f, F + .15f ); B( "canopy" ); OB( f, METAL, -.2f, .2f, -.2f, .2f, F, CZ + .1f ); B( "stationred" ); OB( f, METAL, -.21f, .21f, -.21f, .21f, F + .15f, F + 1.3f );
			foreach ( float d in new[] { -1.7f, 1.7f } ) { KitPut( "pump_fuel", V3( x, y - d, F + .15f ), 90, root ); foreach ( int q in new[] { -1, 1 } ) Text( q > 0 ? "3.199" : "3.459", V3( x + q * .272f, y - d, F + 1.42f ), V3( q, 0, 0 ), .07f, new Color( .1f, .1f, .1f ) ); }
			foreach ( float d in new[] { -2.8f, 2.8f } ) Bollard( x, y - d, F + .15f ); Put( "star_bin", V3( x, y + .75f, F + .15f ), 0, root, .7f );
		}
		foreach ( float x in new[] { -160.5f, -153.5f, -146.5f } ) foreach ( float y in new[] { -25f, -17.5f, -10f } ) KitPut( "light_panel", V3( x, y, CZ ), 90, root, null, 1, null, false ); Lamp( V3( -153.5f, -23f, F + 4.4f ), 12, Cool( 1.5f ), root ); Lamp( V3( -153.5f, -11.5f, F + 4.4f ), 12, Cool( 1.5f ), root );
		// shop
		bld = "Station shop"; const float X0 = -175, X1 = -147, Y0 = -48, Y1 = -37, ZT = F + 4.2f, C = F + 3.4f; var n = Fr( X1, Y1, 0, 1 ); var s = Fr( X0, Y0, 0, -1 ); var e = Fr( X1, Y0, 1, 0 ); var w = Fr( X0, Y1, -1, 0 ); Wall( n, 28, F - .5f, ZT, .3f, BRICK_C, PLASTER, "whitebrick", "white", (2f, 20f, F, F + 2.95f), (23f, 26.6f, F + .9f, F + 2.6f) ); Shop( n, 2, 20, F, F + 2.95f, 9.4f, 12f, 0, .4f, "alu", PLAIN, "stationred", C, 95 ); Sash( n, 23, 26.6f, F + .9f, F + 2.6f, 3, 1, "alu", .1f );
		Wall( s, 28, F - .5f, ZT, .3f, BRICK_C, PLASTER, "whitebrick", "white", (6 - HW, 6 + HW, F, F + DH) ); DoorAt( X0 + 6, Y0 + .15f, F, -90, "metaldoor04a", MD, 0 ); Wall( e, 11, F - .5f, ZT, .3f, BRICK_C, PLASTER, "whitebrick", "white", (2f, 8.8f, F + .7f, F + 2.8f) ); Sash( e, 2, 8.8f, F + .7f, F + 2.8f, 4, 1, "alu", .1f ); Wall( w, 11, F - .5f, ZT, .3f, BRICK_C, PLASTER, "whitebrick", "white" );
		foreach ( var (f, l) in new[] { (n, 28f), (s, 28f), (e, 11f), (w, 11f) } ) { B( "canopy" ); OB( f, PLAIN, -.1f, l + .1f, -.2f, .1f, F + 3.45f, F + 4.7f ); B( "stationred" ); OB( f, PLAIN, -.12f, l + .12f, .1f, .13f, F + 3.6f, F + 3.95f ); } Text( "DEPOT STOP   FOOD  COFFEE", At( n, 11, .14f, F + 4.3f ), n.n, .42f, new Color( .55f, .04f, .03f ) ); B( "canopy" ); OB( n, PLAIN, 1.5f, 20.5f, .1f, 1.6f, F + 3.1f, F + 3.3f ); B( "base" ); Top( BITUMEN, X0, X1, Y0, Y1, ZT + .02f ); Top( WHITETILE, X0 + .05f, X1 - .05f, Y0 + .05f, Y1 - .02f, F ); B( "white" ); Under( CEIL, X0 + .1f, X1 - .1f, Y0 + .1f, Y1 - .1f, C );
		Wall( Fr( X0 + 7.3f, Y0 + .3f, 1, 0 ), 10.4f, F, C, .15f, PLASTER, PLASTER, "white", "white", (3f - HW, 3f + HW, F, F + DH) ); DoorAt( X0 + 7.22f, Y0 + 3.3f, F, 0, "wooden_door_01b", WD, 95 ); Put( S + "bathroom/toilet_a/toilet_a.vmdl", V3( X0 + 2, Y0 + .9f, F ), 90, root ); Put( S + "bathroom/sink/sink_02.vmdl", V3( X0 + .3f, Y0 + 2.6f, F ), 0, root ); for ( int i = 0; i < 3; i++ ) Put( S + "warehouse/cardboard_carton_01/cardboard_carton_01.vmdl", V3( X0 + 1f + i * 1.1f, Y1 - 1f, F + .3f ), i * 7, root );
		{ var d = Fr( X1 - 4.6f, Y1 - 2.4f, -1, 0 ); B( "stationred" ); OB( d, PLAIN, 0, 5f, 0, .7f, F, F + 1f ); B( "alu" ); OB( d, METAL, -.04f, 5.04f, -.05f, .75f, F + 1f, F + 1.05f ); Sub( S + "shop/cash_register/cash_register.vmdl", At( d, 1.4f, .3f, F + 1.05f ), 0, root, .85f ); Text( "PAY HERE", At( d, 2.5f, .72f, F + .6f ), d.n, .2f, Color.White ); for ( int i = 0; i < 6; i++ ) Put( "fridge", V3( X0 + 8.6f + i * .95f, Y0 + .72f, F ), 90, root ); }
		for ( int k = 0; k < 3; k++ ) for ( int r = 0; r < 3; r++ ) K( "shelf_shop_gondola shelf_shop_gondola:green shelf_shop_gondola:navy", X0 + 10.4f + k * 2.7f, Y0 + 4.05f + r * 1.25f, F, 0, 4 );
		K( "machine_espresso:turq", X1 - 4.95f, Y1 - 5.8f, F + 1.05f, 0, 5, false ); K( "stock_packets", X1 - 5.0f, Y1 - 2.95f, F + 1.05f, 180, 5, false ); K( "extinguisher_stand", X0 + 7.75f, Y1 - 1.0f, F, 0 );
		foreach ( float x in new[] { -164f, -158f, -152f } ) Troffer( x, -42, C, x == -158f, 11, 1.7f ); Troffer( -171.5f, -42, C, true, 7, 1.1f );
		Put( S + "industrial/roof_vents/roof_vent_4.vmdl", V3( -170, -43, ZT ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -156, -43, ZT ), 0, root ); Put( "ibc_water_tank", V3( -173.8f, -49.4f, 43.15f ), 0, root ); Put( "metalwheelybin02", V3( -164, -49.1f, 43.15f ), 180, root );
		// car wash tunnel, driven west to east
		bld = "Car wash"; const float WX0 = -173, WX1 = -146, WY0 = -59.2f, WY1 = -53.2f, WZ = F + 4.6f; var wn = Fr( WX1, WY1, 0, 1 ); var ws = Fr( WX0, WY0, 0, -1 ); var we = Fr( WX1, WY0, 1, 0 ); var ww = Fr( WX0, WY1, -1, 0 ); var go = Enumerable.Range( 0, 5 ).Select( i => (1f + i * 5.2f, 5.2f + i * 5.2f, F + 1f, F + 3.4f) ).ToArray(); foreach ( var f in new[] { wn, ws } ) { Wall( f, 27, F - .5f, WZ, .3f, BRICK_C, WALLTILE, "whitebrick", "base", go ); foreach ( var (a, b, z0, z1) in go ) Sash( f, a, b, z0, z1, 4, 1, "alu", .1f ); } foreach ( var f in new[] { we, ww } ) { Wall( f, 6, F - .5f, WZ, .3f, BRICK_C, WALLTILE, "whitebrick", "base", (1.1f, 4.9f, F, F + 3.5f) ); B( "stationred" ); OB( f, METAL, .9f, 5.1f, 0, .1f, F + 3.5f, F + 3.7f ); foreach ( float a in new[] { .9f, 4.9f } ) OB( f, METAL, a, a + .2f, 0, .1f, F, F + 3.5f ); }
		foreach ( var (f, l) in new[] { (wn, 27f), (we, 6f), (ws, 27f), (ww, 6f) } ) { B( "canopy" ); OB( f, PLAIN, -.1f, l + .1f, -.2f, .12f, F + 4.0f, F + 5.0f ); B( "neonb" ); OB( f, EMIT, 0, l, .12f, .14f, F + 4.08f, F + 4.14f ); } Text( "CAR WASH", At( wn, 13.5f, .13f, F + 4.55f ), wn.n, .5f, new Color( .08f, .2f, .5f ) ); Text( "CAR WASH", At( we, 3f, .13f, F + 4.55f ), we.n, .5f, new Color( .08f, .2f, .5f ) ); Text( "ENTER", At( ww, 3f, .13f, F + 4.55f ), ww.n, .5f, new Color( .08f, .2f, .5f ) ); B( "floor" ); Top( CONCR, WX0, WX1, WY0 + .05f, WY1 - .05f, 43.17f ); B( "base" ); Top( BITUMEN, WX0, WX1, WY0, WY1, WZ ); B( "deck" ); Under( RIB, WX0, WX1, WY0 + .1f, WY1 - .1f, WZ - .1f ); B( "drain" ); Top( METAL, WX0 + 1, WX1 - 1, -56.4f, -56f, 43.175f );
		foreach ( float x in new[] { -167.5f, -160f, -152.5f } ) KitPut( "carwash_brushes", V3( x, (WY0 + WY1) / 2, 43.17f ), 90, root, x < -165 ? null : x < -157 ? "navy" : "green" ); Lamp( V3( -159.5f, -56.2f, F + 3.6f ), 14, new Color( .8f, .9f, 1f ) * 1.4f, root ); foreach ( float x in new[] { -164f, -156f } ) Strip( x, -56.2f, WZ - .1f );
		// price pylon on the Depot and Exchange corner
		bld = "Pylon"; var py = Fr( -143.4f, -2.2f, 0, 1 ); foreach ( var f in new[] { py, Fr( -144.0f, -2.8f, 0, -1 ) } ) { } B( "conc" ); OB( py, CONCR, -.6f, 2.6f, -.9f, .3f, 43f, 43.4f ); B( "stationred" ); OB( py, METAL, -.3f, 2.3f, -.55f, 0, 43.4f, 53.2f ); B( "canopy" ); OB( py, METAL, -.2f, 2.2f, -.58f, .03f, 45.2f, 50.2f ); foreach ( int q in new[] { 0, 1 } ) { var f = q == 0 ? py : Fr( -145.4f, -2.75f, 0, -1 ); float d = .04f; int i = 0; Text( "DEPOT", At( f, 1f, d - .02f, 52.3f ), f.n, .5f, Color.White ); Text( "FUEL", At( f, 1f, d - .02f, 51.3f ), f.n, .5f, Color.White ); foreach ( var (g, v) in new[] { ("UNLEADED", "3.199"), ("PLUS", "3.459"), ("DIESEL", "3.659"), ("CAR WASH", "8.00") } ) { float z = 49.6f - i++ * 1.2f; Text( g, At( f, 1f, d, z + .22f ), f.n, .2f, new Color( .5f, .05f, .03f ) ); Text( v, At( f, 1f, d, z - .25f ), f.n, .42f, new Color( .08f, .08f, .08f ) ); } }
	}
	// ---------------- ground: station apron, drives, car park, reading garden
	bld = "Ground"; B( "asph" ); Lay( ASPH, -176, -139.5f, -61f, .5f, 43.13f ); Lay( ASPH, -186, -139.5f, -80.5f, -61f, 43.13f ); Lay( ASPH, -180, -176, -61f, .5f, 43.13f ); B( "conc" ); Lay( CONCR, CXA(), CXA() + 21, -30, -5, 43.142f ); float CXA() => -164f; Lay( CONCR, -175.5f, -146.5f, -37f, -34.9f, F ); OB( Fr( -175.5f, -34.9f, 0, 1 ), CONCR, -29f, 0, -.1f, .02f, 43f, F ); B( "walk" ); Lay( WALK, -218.5f, -186, -80.5f, -80.29f, 43.151f ); Lay( WALK, -189.5f, -186, -80.3f, -61f, 43.152f ); Lay( WALK, -218.5f, -217.4f, -80.3f, -61f, 43.151f ); B( "plaza" ); Lay( PAVER, -218.5f, -214.4f, -34.2f, .5f, 43.152f ); Lay( WALK, -214.5f, -180, .25f, .5f, 43.151f );
	for ( int i = 0; i <= 13; i++ ) { float x = -183.5f + i * 3; Mark( x - .05f, x + .05f, -66.2f, -61.4f, 43.146f ); if ( i < 13 ) Mark( x - .05f, x + .05f, -80.2f, -75.4f, 43.146f ); } foreach ( var (id, x, y, a, c) in new[] { ("vista_car", -178.9f, -63.8f, 90f, new Color( .12f, .2f, .35f )), ("vista_car", -166.9f, -77.8f, -90f, new Color( .5f, .5f, .52f )), ("vista_pickup", -154.9f, -63.8f, 90f, new Color( .3f, .32f, .2f )), ("vista_car", -151.6f, -24.2f, 90f, new Color( .55f, .08f, .06f )) } ) Car( id, x, y, 43.15f, a, c );
	{ B( "grass" ); void Lawn( float x0, float x1, float y0, float y1 ) { B( "grass" ); Top( GRASS, x0, x1, y0, y1, 43.2f ); B( "greystone" ); foreach ( var (a0, a1, b0, b1) in new[] { (x0, x1, y0, y0 + .15f), (x0, x1, y1 - .15f, y1), (x0, x0 + .15f, y0, y1), (x1 - .15f, x1, y0, y1) } ) OB( Fr( a0, b0, 0, -1 ), TRIM, 0, a1 - a0, -(b1 - b0), 0, 43f, 43.24f ); } B( "plaza" ); Lay( PAVER, -218.5f, -180, -61f, -34f, 43.151f ); Lawn( -217.5f, -201.5f, -58.8f, -49.5f ); Lawn( -217.5f, -201.5f, -46f, -36.5f ); Lawn( -197f, -181f, -58.8f, -49.5f ); Lawn( -197f, -181f, -46f, -36.5f );
		foreach ( var (x, y, k) in new[] { (-213f, -55f, .95f), (-206f, -41f, .85f), (-186f, -54f, .9f), (-191.5f, -40.5f, 1f) } ) Tree( x, y, 43.15f, k ); foreach ( float y in new[] { -57.7f, -37.6f } ) foreach ( float x in new[] { -215.4f, -211.7f, -208f, -204.3f, -194.3f, -190.6f, -186.9f, -183.2f } ) Put( "beech_hedge_40x128", V3( x, y, 43.2f ), 90, root, .95f ); foreach ( var (x, y, a) in new[] { (-206f, -48.9f, -90f), (-206f, -46.6f, 90f), (-192.5f, -48.9f, -90f), (-192.5f, -46.6f, 90f) } ) Sub( S + "park/timber_park_bench/timber_park_bench.vmdl", V3( x, y + (a < 0 ? .1f : 0), 43.16f ), a < 0 ? 90 : -90, root );
		var c = V3( -199.25f, -47.75f, 43.15f ); KitPut( "fountain_round", c, 0, root, "lime", 1.25f ); B( "water" ); Tube( GLASS, c + V3( 0, 0, .45f ), c + V3( 0, 0, .475f ), 1.67f, -1, 24 ); }
	foreach ( float x in new[] { -216.9f } ) foreach ( float y in new[] { -30f, -4.5f } ) KitPut( "light_post_globes", V3( x, y, 43.15f ), 90, root );
	End( "Library and Station" );
}
cancellationToken.ThrowIfCancellationRequested();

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
var settled = Settle( whole, false, "" );
faces = new(); foreach ( var (x, y, hx, hy) in new[] { (-299.3f, -36.2f, 2.8f, 2.5f), (-292.2f, -55.9f, 2.5f, 2.8f), (-252.6f, -38.8f, 2.8f, 2.5f) } ) Quad( CONCR, V3( x - hx, y - hy, 43.055f ), V3( x + hx, y - hy, 43.055f ), V3( x + hx, y + hy, 43.055f ), V3( x - hx, y + hy, 43.055f ) ); Flush( "Lift pits", root );   // bare ground under the cabs otherwise
return new { settled, faceTotal, texts, doorCount, report, seconds = clock.Elapsed.TotalSeconds };
