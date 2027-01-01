// Sable Cove: private natural beach below Sable Heights. Winding hillside path, private road gate, gravel car park, dunes with boardwalks,
// beach club on a low deck, cabanas, jetty with three boats. Helpers are the same as in heights.cs. Metres. Run: python sb.py cs lib.cs cove.cs
const string S = "models/sbox/", MS = "materials/sbox/";
const string BRICKH = "wall_brick_new", BRICK_A = "wall_brick_d", BRICK_B = "wall_brick_e", BRICK_C = "wall_brick_paint_02", BRICK_OLD = "wall_brick_b", STONE = MS + "wall/block_c.vmat", WALK = "conc_pol_pnt_01", PLAIN = "floor_painted_asphalt", TRIM = PLAIN, METAL = "metal_painted_c",
	PLASTER = MS + "wall/concrete_painted_a.vmat", GLASS = MS + "glass/glass_a.vmat", DARKGLASS = "glass_a", FROST = "glass_opaque_a", BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", FLAG = "floor_pavement_tile_a", SETTS = "stone_brick_tile_02", CONCR = "concrete_pol_01",
	WOOD = MS + "trimsheets/wood/wood_trim_polished.vmat", BOARDS = "woodenflooringc", OLDBOARDS = "woodenflooringa", CHEV = "woodenfloorchevrona", HERR = "woodfloorherringbonea", CHECK = MS + "floor/tile_b.vmat", WHITETILE = "floortilec", WALLTILE = MS + "wall/tile_a.vmat", CEIL = MS + "ceiling/ceiling_tiles_a.vmat", EMBOSS = MS + "ceiling/ceiling_plaster_04.vmat",
	EMIT = MS + "fx/light_100.vmat", DIRT = "floor_dirt_a", GRASS = "floor_grass_a", PANEL = MS + "wall/plaster_panelled_01.vmat", PANELW = MS + "wall/plaster_panelled_01b.vmat", WOODA = "wood_a", SMOOTH = MS + "ceiling/ceiling_plaster_01.vmat", STRIPE = "wallpaperstripes", PAPER_A = "wallpaperpatterna", PAPER_B = "wallpaperpatternb", PAPER_C = "wallpaperpatternc", FABRIC = "foama", TERRAZZO = "concrete_aggregate", SLATE = "roof_tile_a", GRAVEL = "floor_gravel_sand_a";
const string SOFA = S + "home/sofa/sofa.vmdl", SOFA2 = S + "home/upholstered_sofa/upholstered_sofa.vmdl", ARMCH = S + "home/upholstered_armchair/upholstered_armchair.vmdl", CHAIR = S + "home/bentwood_chair/bentwood_chair.vmdl", WCHAIR = S + "home/wooden_chair/wooden_chair_a.vmdl", TV = S + "home/tv/tv.vmdl", DLAMP = S + "office/desk_lamp/desk_lamp.vmdl",
	PIC1 = S + "home/picture_frame_01/picture_frame_01.vmdl", PIC2 = S + "home/picture_frame_02/picture_frame_02.vmdl", RADI = S + "home/radiator/radiator.vmdl", BATH = S + "bathroom/bathtub/bathtub_01.vmdl", WC = S + "bathroom/toilet_a/toilet_a.vmdl", SINK = S + "bathroom/sink/sink_01.vmdl", DRYER = S + "bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl", TOWEL = S + "bathroom/bathroomprops/towel_rail/towel_rail.vmdl",
	FR1 = S + "doors/doorframes/doorframe_single.vmdl", FRM = S + "doors/doorframes/doorframe_metal_single.vmdl", FR2 = S + "doors/doorframes/doorframe_double.vmdl", BENCH = S + "park/timber_park_bench/timber_park_bench.vmdl", EXTING = S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", SPOT = S + "office/studio_light_projector/studio_light_projector.vmdl",
	COUNTER = S + "kitchen/kitchen_work_counter_04/kitchen_work_counter_04.vmdl", SHELF = S + "kitchen/kitchen_shelving/kitchen_shelving_01.vmdl", TILL = S + "shop/cash_register/cash_register.vmdl", ACW = S + "industrial/aircon_unit_wall/aircon_unit_medium_wall.vmdl", SECL = S + "street/security_light/security_light.vmdl", PG = S + "playground/";
const string PINE = "pine_shrub_tall_a", HEDGE = "beech_hedge_40x128", PLB = "plasterbark", TERRA = "@pantile";
const string ROCK = "cliff_rock_c";
await Mats( STONE, PLAIN, METAL, PLASTER, GLASS, FROST, DARKGLASS, FLAG, CONCR, WOODA, BOARDS, OLDBOARDS, WHITETILE, WALLTILE, EMIT, SLATE, TERRAZZO, WALK, PLB, ROCK, DIRT, GRAVEL, ASPH );
await Models( $@"{ARMCH} {CHAIR} {WC} {SINK} {FR1} {FRM} {FR2} {TILL} {BENCH} wooden_door_01a wooden_door_01b wooden_door_01d tablerounda beech_hedge_40x128 summer_flowers_01 summer_flowers_02 summer_flowers_03 pine_shrub_tall_a pine_bush_regular_a grass_clump_a oak_tree_3 vista_car vista_pickup" );
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.2f; repeat[CHECK] = 3.0f; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[WALLTILE] = 2.4f; repeat[EMBOSS] = 2.4f; repeat[FABRIC] = 1.5f; repeat[STRIPE] = 1.6f; repeat[TERRAZZO] = 2f; repeat[GRASS] = 4f;
var root = Root( "Sable Cove" );
float panelZ = 43.2f; bool reveals = true;   // floor level that wainscot textures start from; switch for wall reveals

// ---------- grouped geometry: "building|style" ----------
var styles = new Dictionary<string, (Color c, float smooth, bool solid)>
{
	["base"] = (Color.White, 0, true), ["buff"] = (new Color( .80f, .66f, .47f ), 0, true), ["buffrear"] = (new Color( .58f, .47f, .34f ), 0, true), ["drain"] = (new Color( .45f, .45f, .44f ), 0, true), ["cwall"] = (new Color( 1f, .93f, .80f ), 0, true), ["blind"] = (new Color( .66f, .61f, .50f ), 0, true), ["void"] = (new Color( .02f, .022f, .025f ), 0, false), ["stone"] = (new Color( .80f, .75f, .66f ), 0, true), ["greystone"] = (new Color( .62f, .61f, .58f ), 0, true), ["lime"] = (new Color( .95f, .92f, .86f ), 0, true), ["conc"] = (new Color( .72f, .71f, .68f ), 0, true),
	["green"] = (new Color( .06f, .13f, .10f ), 0, true), ["cream"] = (new Color( .80f, .76f, .66f ), 0, true), ["black"] = (new Color( .045f, .045f, .05f ), 0, true), ["bronze"] = (new Color( .16f, .12f, .09f ), 0, true), ["alu"] = (new Color( .80f, .81f, .83f ), 0, true),
	["white"] = (new Color( .86f, .85f, .82f ), 0, true), ["wall"] = (new Color( 1f, .97f, .92f ), 0, true), ["sage"] = (new Color( .62f, .70f, .62f ), 0, true), ["oxide"] = (new Color( .30f, .07f, .045f ), 0, true), ["yellow"] = (new Color( .85f, .55f, .06f ), 0, true), ["soot"] = (new Color( .55f, .5f, .47f ), 0, true),
	["glass"] = (Color.White, 0, true), ["pipe"] = (new Color( .42f, .43f, .43f ), 40, true), ["darkpipe"] = (new Color( .07f, .075f, .08f ), 40, true), ["redpipe"] = (new Color( .55f, .05f, .03f ), 40, true), ["tank"] = (new Color( .42f, .30f, .22f ), 0, true), ["cord"] = (new Color( .03f, .03f, .03f ), 40, false),
	["emit"] = (new Color( 1f, .96f, .88f ), 0, false), ["red"] = (new Color( 1f, .07f, .03f ), 0, false), ["paint"] = (new Color( .92f, .92f, .88f ), 0, false), ["joint"] = (new Color( .30f, .29f, .27f ), 0, false), ["walk"] = (new Color( .60f, .59f, .56f ), 0, true), ["kerb"] = (new Color( .70f, .69f, .66f ), 0, true),
	["signgreen"] = (new Color( .0f, .22f, .11f ), 0, true), ["ramp"] = (new Color( .78f, .50f, .10f ), 0, true), ["brickh"] = (new Color( 1f, .90f, .84f ), 0, true), ["drape"] = (new Color( .74f, .66f, .50f ), 0, false), ["room"] = (new Color( .075f, .06f, .05f ), 0, false), ["roomlit"] = (new Color( .62f, .42f, .20f ), 0, false), ["burg"] = (new Color( .23f, .055f, .11f ), 0, true), ["burgwall"] = (new Color( .42f, .10f, .10f ), 0, true), ["navy"] = (new Color( .07f, .11f, .20f ), 0, true), ["seat"] = (new Color( .25f, .045f, .09f ), 0, true), ["gold"] = (new Color( .62f, .43f, .17f ), 0, true), ["goldr"] = (new Color( .62f, .43f, .17f ), 40, true), ["limer"] = (new Color( .95f, .92f, .86f ), 40, true), ["marble"] = (new Color( .90f, .86f, .80f ), 40, true), ["carpet"] = (new Color( .20f, .075f, .13f ), 0, true), ["carpetb"] = (new Color( .16f, .22f, .55f ), 0, true), ["copper"] = (new Color( .30f, .52f, .45f ), 0, true), ["copperr"] = (new Color( .30f, .52f, .45f ), 40, true), ["linen"] = (new Color( .93f, .91f, .87f ), 0, true), ["walnut"] = (new Color( .17f, .085f, .05f ), 0, true), ["lawn"] = (new Color( .80f, .95f, .62f ), 0, true), ["water"] = (new Color( .62f, .86f, .86f ), 0, false), ["pool"] = (new Color( .16f, .33f, .36f ), 40, true), ["bulb"] = (new Color( 1f, .74f, .40f ), 0, false), ["spray"] = (new Color( .9f, .96f, 1f ), 0, false), ["greenr"] = (new Color( .06f, .13f, .10f ), 40, true), ["emitw"] = (new Color( .95f, .88f, .72f ), 0, false), ["marbleflat"] = (new Color( .90f, .86f, .80f ), 0, true), ["curtain"] = (new Color( .30f, .03f, .06f ), 0, false), ["blackcloth"] = (new Color( .05f, .05f, .10f ), 0, false), ["neon"] = (new Color( 1f, .16f, .08f ), 0, false), ["pink"] = (new Color( .86f, .74f, .66f ), 0, true), ["terra"] = (new Color( 1f, .95f, .85f ), 0, true), ["blackwall"] = (new Color( .13f, .13f, .14f ), 0, true), ["rubber"] = (new Color( .55f, .25f, .16f ), 0, true), ["awning"] = (new Color( .10f, .20f, .15f ), 0, true), ["menu"] = (new Color( .05f, .055f, .05f ), 0, true),
};
var buckets = new Dictionary<string, List<(string, Vector3[], Vector2[])>>(); string bld = "A";
void B( string style ) { var k = bld + "|" + style; if ( !buckets.TryGetValue( k, out var l ) ) buckets[k] = l = new(); faces = l; }

(Vector3 o, Vector3 u, Vector3 n) Fr( float x, float y, float nx, float ny ) => (new Vector3( x, y, 0 ), new Vector3( -ny, nx, 0 ), new Vector3( nx, ny, 0 ));
Vector3 At( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z ) => f.o + f.u * a + f.n * d + Vector3.Up * z;
Vector3 V3( float x, float y, float z ) => new( x, y, z );
void FQ( (Vector3 o, Vector3 u, Vector3 n) f, string m, params Vector3[] q )
{	// q holds (a, d, z); texture is projected in the frame so angled walls keep their scale
	if ( m == PANEL || m == PANELW ) { float bz = panelZ; Face( m, q.Select( p => At( f, p.x, p.y, p.z ) ).ToArray(), q.Select( p => new Vector2( p.x + p.y, bz - p.z ) / 3.2512f ).ToArray() ); return; }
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
	if ( !reveals ) return; B( outStyle ); var rm = mo ?? mi ?? PLASTER;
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
void Troffer( float x, float y, float z, bool lamp, float radius = 6.5f, float power = 1.3f )
{
	B( "alu" ); var f = Fr( x, y, 0, -1 ); OB( f, PLAIN, -.62f, .62f, -.32f, .32f, z - .03f, z ); B( "emit" ); OB( f, EMIT, -.57f, .57f, -.27f, .27f, z - .034f, z - .028f ); if ( lamp ) Lamp( V3( x, y, z - .55f ), radius, new Color( 1f, .95f, .86f ) * power, root );
}
void Downpipe( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z0, float z1, string st = "pipe" )
{
	B( st ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .09f, z1 ), .05f ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .26f, z0 + .03f ), .05f ); for ( float z = z0 + 1.2f; z < z1; z += 2.4f ) { Tube( METAL, At( f, a, .09f, z ), At( f, a, .09f, z + .07f ), .062f ); OB( f, METAL, a - .08f, a + .08f, 0, .03f, z, z + .07f ); }
	OB( f, METAL, a - .17f, a + .17f, .0f, .24f, z1, z1 + .28f );
}
void Coping( Vector2[] path, float z, string st, string mat, float t = .35f, float over = .06f, bool closed = false ) { B( st ); Sweep( mat, new Vector2[] { new( -t - over, z ), new( over, z ), new( over, z + .09f ), new( -t / 2, z + .13f ), new( -t - over, z + .09f ), new( -t - over, z ) }, path, closed ); }
const float DH = 2.845f, HW = .711f;   // rough opening for the door kit

var panelLeaves = new List<(Vector3 hinge, Vector3 dir, float w, float h, float open, string style)>();



// ---------- extra helpers ----------
// Box without its back face, for trim standing on a wall.
void OF( (Vector3 o, Vector3 u, Vector3 n) f, string m, float a0, float a1, float d0, float d1, float z0, float z1 )
{
	FQ( f, m, V3( a0, d1, z0 ), V3( a1, d1, z0 ), V3( a1, d1, z1 ), V3( a0, d1, z1 ) ); FQ( f, m, V3( a1, d1, z0 ), V3( a1, d0, z0 ), V3( a1, d0, z1 ), V3( a1, d1, z1 ) ); FQ( f, m, V3( a0, d0, z0 ), V3( a0, d1, z0 ), V3( a0, d1, z1 ), V3( a0, d0, z1 ) );
	FQ( f, m, V3( a0, d1, z1 ), V3( a1, d1, z1 ), V3( a1, d0, z1 ), V3( a0, d0, z1 ) ); FQ( f, m, V3( a0, d0, z0 ), V3( a1, d0, z0 ), V3( a1, d1, z0 ), V3( a0, d1, z0 ) );
}
void FV( (Vector3 o, Vector3 u, Vector3 n) f, string m, float a0, float a1, float d, float z0, float z1 ) => FQ( f, m, V3( a0, d, z0 ), V3( a1, d, z0 ), V3( a1, d, z1 ), V3( a0, d, z1 ) );
// Closed-off window: frame, glass, blind, curtains and a dim or lit room tone right behind. About 12 faces.
void WinC( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string frame, int panes = 1, float set = .16f )
{
	const float w = .06f; float d = -set, mid = z0 + (z1 - z0) * .52f; B( frame ); FV( f, PLAIN, a0, a0 + w, d, z0, z1 ); FV( f, PLAIN, a1 - w, a1, d, z0, z1 ); FV( f, PLAIN, a0 + w, a1 - w, d, z1 - w, z1 ); FV( f, PLAIN, a0 + w, a1 - w, d, z0, z0 + w * 1.4f ); FV( f, PLAIN, a0 + w, a1 - w, d - .01f, mid - .03f, mid + .03f );
	for ( int i = 1; i < panes; i++ ) { float a = a0 + (a1 - a0) * i / panes; FV( f, PLAIN, a - .045f, a + .045f, d + .005f, z0 + w, z1 - w ); }
	var c = At( f, a0, 0, z0 ); int h = (int)(MathF.Abs( c.x * 7.31f + c.y * 13.7f + c.z * 5.13f ) * 10) % 12; B( "glass" ); FV( f, DARKGLASS, a0 + w, a1 - w, d - .03f, z0 + w, z1 - w );
	float[] drop = { 0, .3f, .12f, .55f, 0, .22f, .96f, .3f, .15f, 0, .42f, .2f }; float g = (a1 - a0) * (h % 3 == 0 ? .3f : h % 3 == 1 ? .2f : .46f); if ( drop[h] > 0 ) { B( "blind" ); FV( f, PLAIN, a0 + w, a1 - w, d - .06f, z1 - w - (z1 - z0) * drop[h] * .9f, z1 - w ); }
	B( "drape" ); FV( f, STRIPE, a0, a0 + g, d - .11f, z0, z1 ); FV( f, STRIPE, a1 - g, a1, d - .11f, z0, z1 ); bool lit = h is 2 or 8; B( lit ? "roomlit" : "room" ); FV( f, lit ? EMIT : PLAIN, a0, a1, d - .225f, z0, z1 );
}
void SillC( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string st, float head = .26f, bool key = false )
{
	B( st ); OF( f, PLASTER, a0 - .12f, a1 + .12f, 0, .08f, z0 - .13f, z0 ); FV( f, PLASTER, a0, a1, -.16f, z0 - .001f, z0 + .02f ); OF( f, PLASTER, a0 - .12f, a1 + .12f, 0, .04f, z1, z1 + head ); if ( key ) { float c = (a0 + a1) / 2; OF( f, PLASTER, c - .11f, c + .11f, .0f, .09f, z1 - .02f, z1 + head + .08f ); }
}
// Inside faces only, in bands from the floor up: material and style per band. Openings are cut out, reveals stay with the outer wall.
void Lining( (Vector3 o, Vector3 u, Vector3 n) f, float L, float z0, (string m, string st, float top)[] bands, params (float, float, float, float)[] ops )
{
	reveals = false; float z = z0; foreach ( var (m, st, top) in bands ) { Wall( f, L, z, top, 0, m, null, st, st, ops ); z = top; } reveals = true;
}
void Crown( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, string st = "linen", float s = 1 ) { B( st ); OF( f, PLASTER, a0, a1, 0, .16f * s, z - .1f * s, z ); OF( f, PLASTER, a0, a1, 0, .08f * s, z - .22f * s, z - .1f * s ); }
void Skirt2( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, string st = "linen" ) { B( st ); OF( f, PLAIN, a0, a1, 0, .02f, z, z + .16f ); }
Color warm = new( 1f, .82f, .58f ), soft = new( 1f, .92f, .80f ); int lampCount = 0;
void LampAt( float x, float y, float z, float r, float p, Color? c = null ) { Lamp( V3( x, y, z ), r, (c ?? warm) * p, root ); lampCount++; }
void Bulb( Vector3 c, float r, string st = "bulb" ) { B( st ); Lathe( EMIT, c, 6, (r * .35f, -r), (r, -.2f * r), (r * .8f, r * .6f), (.001f, r) ); }
void Chandelier( float x, float y, float zc, float z, float r, int arms )
{
	var c = V3( x, y, z ); B( "goldr" ); Tube( METAL, c, V3( x, y, zc ), .018f, -1, 6, false ); Lathe( METAL, V3( x, y, zc - .06f ), 10, (.1f, 0), (.16f, .06f) ); Lathe( METAL, c - Vector3.Up * .5f, 10, (.01f, 0), (.12f, .1f), (.05f, .25f), (.16f, .42f), (.05f, .6f), (.03f, .9f) );
	for ( int i = 0; i < arms; i++ ) { float t = MathF.Tau * i / arms; var q = c + V3( MathF.Cos( t ) * r, MathF.Sin( t ) * r, -.1f ); B( "goldr" ); Bar( METAL, c + Vector3.Up * -.2f, q, .025f, .025f ); Lathe( METAL, q, 6, (.03f, -.03f), (.09f, .03f) ); Bulb( q + Vector3.Up * .13f, .075f ); }
	B( "goldr" ); for ( int i = 0; i < 16; i++ ) { float t = MathF.Tau * i / 16, t2 = MathF.Tau * (i + 1) / 16; Bar( METAL, c + V3( MathF.Cos( t ) * r, MathF.Sin( t ) * r, -.1f ), c + V3( MathF.Cos( t2 ) * r, MathF.Sin( t2 ) * r, -.1f ), .03f, .05f ); }
}
// Draped cloth between a0 and a1, folds seen from both sides if asked.
void Folds( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z0, float z1, string st, float pitch = .28f, bool both = false, float deep = .1f )
{
	B( st ); int n = Math.Max( 2, (int)MathF.Round( (a1 - a0) / pitch ) * 2 ); for ( int i = 0; i < n; i++ ) { float x0 = a0 + (a1 - a0) * i / n, x1 = a0 + (a1 - a0) * (i + 1) / n, e0 = d + (i % 2) * deep, e1 = d + ((i + 1) % 2) * deep; FQ( f, FABRIC, V3( x0, e0, z0 ), V3( x1, e1, z0 ), V3( x1, e1, z1 ), V3( x0, e0, z1 ) ); if ( both ) FQ( f, FABRIC, V3( x1, e1, z0 ), V3( x0, e0, z0 ), V3( x0, e0, z1 ), V3( x1, e1, z1 ) ); }
}
// Pair of leaves in a 2.64 x 2.845 opening; yaw 90 for walls along x, 0 for walls along y.
void DoubleDoor( float x, float y, float z, float yaw, string leaf, float open, Color? tint = null )
{
	Put( FR2, V3( x, y, z ), yaw, doors, 1, null, true, tint ); var side = Rotation.FromYaw( yaw ).Left;
	foreach ( int s in new[] { 1, -1 } ) { var g = Put( leaf, V3( x, y, z ) + side * (1.2f * s), yaw + (s > 0 ? open : 180 - open), doors, 1, null, true, tint ); foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; Hinge( g, open == 0 ? 95 * s : -open * s ); }
}
// Door that belongs to a closed-off part: no hinge.
void Locked( float x, float y, float z, float yaw, string leaf, string frame, Color? tint = null ) { Put( frame, V3( x, y, z ), yaw, doors, 1, null, false, tint ); Put( leaf, V3( x, y, z ) + Rotation.FromYaw( yaw ).Left * .607f, yaw, doors, 1, null, true, tint ); }
void Balus( Vector3 a, Vector3 b, string st = "lime", float h = 1.05f, float pier = 3.4f )
{
	var dir = (b - a).Normal; var f = (a.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float L = (b - a).Length, z = a.z; B( st ); OB( f, PLASTER, 0, L, -.13f, .13f, z, z + .16f ); OB( f, PLASTER, 0, L, -.15f, .15f, z + h - .14f, z + h );
	int n = Math.Max( 1, (int)MathF.Round( L / pier ) ); for ( int i = 0; i <= n; i++ ) { float p = L * i / n; OB( f, PLASTER, p - .2f, p + .2f, -.2f, .2f, z, z + h + .06f ); if ( i == n ) break; float q0 = p + .2f, q1 = L * (i + 1) / n - .2f; int k = Math.Max( 1, (int)((q1 - q0) / .3f) ); for ( int j = 0; j < k; j++ ) { float c = q0 + (q1 - q0) * (j + .5f) / k; foreach ( var (s0, s1, s2, s3) in new[] { (-1, 1, 1, 1), (1, -1, -1, -1) } ) FQ( f, PLASTER, V3( c + s0 * .06f, s2 * .06f, z + .16f ), V3( c + s1 * .06f, s2 * .06f, z + .16f ), V3( c + s1 * .06f, s2 * .06f, z + h - .14f ), V3( c + s0 * .06f, s2 * .06f, z + h - .14f ) ); FQ( f, PLASTER, V3( c + .06f, .06f, z + .16f ), V3( c + .06f, -.06f, z + .16f ), V3( c + .06f, -.06f, z + h - .14f ), V3( c + .06f, .06f, z + h - .14f ) ); FQ( f, PLASTER, V3( c - .06f, -.06f, z + .16f ), V3( c - .06f, .06f, z + .16f ), V3( c - .06f, .06f, z + h - .14f ), V3( c - .06f, -.06f, z + h - .14f ) ); } }
}
void Tree( float x, float y, float z, float s, float yaw ) { Put( "oak_tree_3", V3( x, y, z ), yaw, root, s, null, true ); }
void Planter( float x0, float x1, float y0, float y1, float z, float h, string st, bool hedge = true )
{
	B( st ); var f = Fr( x0, y0, 0, -1 ); float w = x1 - x0, t = y1 - y0; OB( f, PLASTER, 0, w, -.14f, 0, z, z + h ); OB( f, PLASTER, 0, w, -t, -t + .14f, z, z + h ); OB( f, PLASTER, 0, .14f, -t + .14f, -.14f, z, z + h ); OB( f, PLASTER, w - .14f, w, -t + .14f, -.14f, z, z + h ); B( "base" ); Top( DIRT, x0 + .14f, x1 - .14f, y0 + .14f, y1 - .14f, z + h - .06f );
	if ( !hedge ) return; bool alongX = w > t; float len = MathF.Max( w, t ) - .3f; int n = Math.Max( 1, (int)MathF.Round( len / 3.4f ) ); if ( len < 2.6f ) { Put( "beech_hedge_40x64", V3( (x0 + x1) / 2, (y0 + y1) / 2, z + h - .1f ), alongX ? 90 : 0, root, MathF.Min( 1, len / 2.1f ), null, false ); return; }
	for ( int i = 0; i < n; i++ ) { float c = .15f + len * (i + .5f) / n; Put( "beech_hedge_40x128", alongX ? V3( x0 + c, (y0 + y1) / 2, z + h - .1f ) : V3( (x0 + x1) / 2, y0 + c, z + h - .1f ), alongX ? 90 : 0, root, len / n / 3.6f, null, false ); }
}
var walnut = new Color( .13f, .065f, .04f ); var cream2 = new Color( .92f, .88f, .80f );
var gild = new Color( .93f, .80f, .50f );
repeat[PLB] = 1.1f;
foreach ( var (k, r, g, b, sm, sol) in new[] { ("render", .93f, .91f, .87f, 0f, true), ("sand", .96f, .84f, .66f, 0f, true), ("terrac", 2.6f, 1.25f, .72f, 0f, true), ("deck", .72f, .66f, .58f, 0f, true), ("ashlar", .86f, .80f, .69f, 0f, true), ("dark", .30f, .29f, .28f, 0f, true), ("oak", .52f, .39f, .27f, 0f, true), ("teak", .48f, .29f, .17f, 0f, true), ("slate", .42f, .45f, .52f, 0f, true), ("softw", .92f, .90f, .85f, 70f, true), ("softg", .36f, .38f, .40f, 70f, true), ("softb", .16f, .25f, .36f, 70f, true), ("softo", .55f, .24f, .12f, 70f, true), ("softgr", .22f, .33f, .24f, 70f, true), ("poolb", .30f, .72f, .80f, 0f, true), ("wine", .13f, .02f, .03f, 40f, false), ("bottle", .03f, .09f, .05f, 40f, false), ("brass", .75f, .54f, .24f, 0f, true), ("steel", .62f, .64f, .66f, 0f, true), ("lawn2", .62f, .86f, .44f, 0f, true), ("clay", .78f, .40f, .26f, 0f, true), ("booka", .42f, .10f, .08f, 0f, false), ("bookb", .10f, .20f, .30f, 0f, false), ("bookc", .55f, .42f, .22f, 0f, false), ("bookd", .13f, .24f, .15f, 0f, false), ("screen", .035f, .10f, .14f, 0f, false), ("asph", .62f, .62f, .64f, 0f, true) } ) styles[k] = (new Color( r, g, b ), sm, sol);

// ---------- helpers of this district ----------
const float PV = 68.12f; string fr_ = "black", tr_ = null; Color? dt_ = null;
void Bx( string m, float x0, float x1, float y0, float y1, float z0, float z1 ) => OB( Fr( x0, y0, 0, -1 ), m, 0, x1 - x0, -(y1 - y0), 0, z0, z1 );
(Vector3 o, Vector3 u, Vector3 n) FrS( char s, float c, float s0, float s1 ) => s switch { 'N' => Fr( s1, c, 0, 1 ), 'S' => Fr( s0, c, 0, -1 ), 'E' => Fr( c, s0, 1, 0 ), _ => Fr( c, s1, -1, 0 ) };
// Opening in world coordinates along the wall. Kinds: w window, W sash window, g fixed glazing, s sliding glazing with a 1.8 m gap, d door, D double door, G raised garage door, o plain opening.
(char k, float a, float b, float z0, float z1, int n, string st, float op) O( char k, float a, float b, float z0, float z1 = 0, int n = 1, string st = null, float op = 95 ) => (k, a, b, z0, z1, n, st, op);
// Wall facing side s (N, S, E, W) with its outer face at c; mo/so outside material and style, mi/si inside.
void Ex( char s, float c, float s0, float s1, float z0, float z1, string mo, string so, string mi, string si, float t, params (char k, float a, float b, float z0, float z1, int n, string st, float op)[] ops )
{
	var f = FrS( s, c, s0, s1 ); bool flip = s is 'N' or 'W', ax = s is 'N' or 'S'; float sg = s is 'N' or 'E' ? 1 : -1, cc = c - sg * t / 2; var h = new List<(float, float, float, float)>();
	foreach ( var o in ops ) { float m = (o.a + o.b) / 2, a = o.a, b = o.b, zt = o.z1; if ( o.k is 'd' or 'D' ) { float w = o.k == 'd' ? HW : 1.32f; a = m - w; b = m + w; zt = o.z0 + DH; } h.Add( flip ? (s1 - b, s1 - a, o.z0, zt) : (a - s0, b - s0, o.z0, zt) ); }
	Wall( f, s1 - s0, z0, z1, t, mo, mi, so, si, h.ToArray() );
	for ( int i = 0; i < ops.Length; i++ )
	{
		var o = ops[i]; var (a0, a1, y0, y1) = h[i]; float m = (o.a + o.b) / 2, am = (a0 + a1) / 2;
		if ( o.k == 'd' ) { var id = o.st ?? "wooden_door_01a"; DoorAt( ax ? m : cc, ax ? cc : m, y0, ax ? 90 : 0, id, id.StartsWith( "metal" ) ? FRM : FR1, o.op, dt_ ); }
		if ( o.k == 'D' ) DoubleDoor( ax ? m : cc, ax ? cc : m, y0, ax ? 90 : 0, o.st ?? "wooden_door_01a", o.op, dt_ );
		if ( o.k is 'w' or 'W' ) { Win( f, a0, a1, y0, y1, fr_, o.st ?? GLASS, o.n, o.k == 'W', MathF.Min( .14f, t * .4f ) ); if ( tr_ != null ) SillC( f, a0, a1, y0, y1, tr_, .26f, o.k == 'W' ); }
		if ( o.k == 'g' ) Screen( f, a0, a1, -t / 2, y0, y1, 0, 0, o.n, fr_, PLAIN, fr_ );
		if ( o.k == 's' ) { Screen( f, a0, am - .9f, -t / 2, y0, y1, 0, 0, o.n, fr_, PLAIN, fr_ ); Screen( f, am + .9f, a1, -t / 2, y0, y1, 0, 0, o.n, fr_, PLAIN, fr_ ); B( fr_ ); OB( f, PLAIN, am - .9f, am + .9f, -t / 2 - .035f, -t / 2 + .035f, y1 - .07f, y1 ); }
		if ( o.k == 'G' )
		{
			float hh = y1 - y0; B( o.st ?? "oak" ); for ( int q = 0; q < 4; q++ ) OB( f, WOODA, a0 + .02f, a1 - .02f, -t - .3f - (q + 1) * hh / 4 + .01f, -t - .3f - q * hh / 4, y1 + .06f, y1 + .1f );
			B( "black" ); OB( f, METAL, a0 - .06f, a0, -t - .3f - hh, -t, y1 + .04f, y1 + .12f ); OB( f, METAL, a1, a1 + .06f, -t - .3f - hh, -t, y1 + .04f, y1 + .12f ); OB( f, PLAIN, a0, a0 + .06f, -t, 0, y0, y1 ); OB( f, PLAIN, a1 - .06f, a1, -t, 0, y0, y1 ); OB( f, PLAIN, a0, a1, -t, 0, y1 - .06f, y1 );
		}
		if ( o.k == 'o' && o.st != null ) { B( o.st ); foreach ( var (p, q) in new[] { (0f, .025f), (-t - .025f, -t) } ) { OB( f, PLAIN, a0 - .12f, a0, p, q, y0, y1 ); OB( f, PLAIN, a1, a1 + .12f, p, q, y0, y1 ); OB( f, PLAIN, a0 - .14f, a1 + .14f, p, q, y1, y1 + .14f ); } }
	}
}
void Pt( char s, float c, float s0, float s1, float z0, float z1, string m1, string st1, string m2, string st2, params (char k, float a, float b, float z0, float z1, int n, string st, float op)[] ops ) => Ex( s, c + (s is 'N' or 'E' ? .08f : -.08f), s0, s1, z0, z1, m1, st1, m2, st2, .16f, ops );
void Lip( float x0, float x1, float y0, float y1, float z0, float z1, string st ) { B( st ); FV( FrS( 'N', y0, x0, x1 ), PLAIN, 0, x1 - x0, 0, z0, z1 ); FV( FrS( 'S', y1, x0, x1 ), PLAIN, 0, x1 - x0, 0, z0, z1 ); FV( FrS( 'E', x0, y0, y1 ), PLAIN, 0, y1 - y0, 0, z0, z1 ); FV( FrS( 'W', x1, y0, y1 ), PLAIN, 0, y1 - y0, 0, z0, z1 ); }
void GR( Vector3 a, Vector3 b, float h = 1.05f ) { var d = (b - a).Normal; var f = (a.WithZ( 0 ), d, Vector3.Cross( d, Vector3.Up )); float L = (b - a).Length, z = a.z; B( "glass" ); OB( f, GLASS, .03f, L - .03f, -.006f, .006f, z + .07f, z + h - .03f ); B( "steel" ); OB( f, METAL, 0, L, -.04f, .04f, z, z + .08f ); OB( f, METAL, 0, L, -.025f, .025f, z + h - .04f, z + h ); }
void RoofFace( string m, params Vector3[] p )
{
	var q = p.ToList(); if ( (q[^1] - q[^2]).Length < .01f ) q.RemoveAt( q.Count - 1 ); var u = (q[1] - q[0]).Normal; var n = Vector3.Cross( q[1] - q[0], q[2] - q[0] ).Normal; var v = Vector3.Cross( n, u ); float r = repeat.GetValueOrDefault( m, 3.25f );
	if ( m == TERRA )
	{	// pantiles: clay bed with a raised roll every 0.3 m, cut to the outline
		Face( PLASTER, q.ToArray(), q.Select( w => new Vector2( Vector3.Dot( w, u ), -Vector3.Dot( w - q[0], v ) ) / 3.25f ).ToArray() ); float len = (q[1] - q[0]).Length; var fl = q.Select( w => new Vector2( Vector3.Dot( w - q[0], u ), Vector3.Dot( w - q[0], v ) ) ).ToArray();
		for ( float a = .15f; a < len; a += .3f )
		{
			float hi = 0; for ( int i = 1; i < fl.Length; i++ ) { var e = fl[i]; var g = fl[(i + 1) % fl.Length]; if ( MathF.Abs( g.x - e.x ) > .001f && a >= MathF.Min( e.x, g.x ) && a <= MathF.Max( e.x, g.x ) ) hi = MathF.Max( hi, MathX.Lerp( e.y, g.y, (a - e.x) / (g.x - e.x) ) ); } if ( hi < .3f ) continue;
			Vector3 K( float s, float up, float t ) => q[0] + u * (a + s) + n * up + v * t; Quad( PLASTER, K( -.09f, .002f, 0 ), K( 0, .085f, 0 ), K( 0, .085f, hi ), K( -.09f, .002f, hi ) ); Quad( PLASTER, K( 0, .085f, 0 ), K( .09f, .002f, 0 ), K( .09f, .002f, hi ), K( 0, .085f, hi ) ); Face( PLASTER, new[] { K( -.09f, .002f, 0 ), K( .09f, .002f, 0 ), K( 0, .085f, 0 ) } );
		}
		return;
	}
	Face( m, q.ToArray(), q.Select( w => new Vector2( Vector3.Dot( w, u ), -Vector3.Dot( w - q[0], v ) ) / r ).ToArray() );
}
void Hip( float x0, float x1, float y0, float y1, float z, float over, float pitch, string m, string st, string fascia )
{
	x0 -= over; x1 += over; y0 -= over; y1 += over; bool lx = x1 - x0 >= y1 - y0; float hw = MathF.Min( x1 - x0, y1 - y0 ) / 2, zr = z + hw * pitch, cx = (x0 + x1) / 2, cy = (y0 + y1) / 2; var r0 = lx ? V3( x0 + hw, cy, zr ) : V3( cx, y0 + hw, zr ); var r1 = lx ? V3( x1 - hw, cy, zr ) : V3( cx, y1 - hw, zr );
	Vector3 a = V3( x0, y0, z ), b = V3( x1, y0, z ), c = V3( x1, y1, z ), d = V3( x0, y1, z ); B( st );
	if ( lx ) { RoofFace( m, a, b, r1, r0 ); RoofFace( m, c, d, r0, r1 ); RoofFace( m, b, c, r1 ); RoofFace( m, d, a, r0 ); } else { RoofFace( m, a, b, r0 ); RoofFace( m, b, c, r1, r0 ); RoofFace( m, c, d, r1 ); RoofFace( m, d, a, r0, r1 ); }
	foreach ( var (p, q) in new[] { (a, r0), (b, lx ? r1 : r0), (c, r1), (d, lx ? r0 : r1), (r0, r1) } ) if ( (q - p).Length > .05f ) Bar( m == TERRA ? PLASTER : m, p + Vector3.Up * .02f, q + Vector3.Up * .02f, .24f, .1f );
	B( fascia ); Under( PLASTER, x0, x1, y0, y1, z - .22f ); Sweep( PLASTER, new Vector2[] { new( 0, z - .22f ), new( .03f, z - .22f ), new( .12f, z - .1f ), new( .13f, z + .02f ), new( 0, z + .03f ) }, new Vector2[] { new( x0, y1 ), new( x0, y0 ), new( x1, y0 ), new( x1, y1 ) }, true );
}
// Row of round arches between a0 and a1; piers fill what is left.
void Arcade( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float[] cs, float r, float z0, float spring, float z1, float t, string m, string st )
{
	B( st ); float s = a0; foreach ( var c in cs.Append( a1 + r ) ) { OB( f, m, s, c - r, -t, 0, z0, z1 ); s = c + r; }
	const int N = 10; foreach ( var c in cs ) for ( int i = 0; i < N; i++ )
	{
		float p = MathF.PI * i / N, q = MathF.PI * (i + 1) / N, x0 = c - r * MathF.Cos( p ), x1 = c - r * MathF.Cos( q ), y0 = spring + r * MathF.Sin( p ), y1 = spring + r * MathF.Sin( q );
		FQ( f, m, V3( x0, 0, y0 ), V3( x1, 0, y1 ), V3( x1, 0, z1 ), V3( x0, 0, z1 ) ); FQ( f, m, V3( x1, -t, y1 ), V3( x0, -t, y0 ), V3( x0, -t, z1 ), V3( x1, -t, z1 ) ); FQ( f, m, V3( x0, -t, y0 ), V3( x1, -t, y1 ), V3( x1, 0, y1 ), V3( x0, 0, y0 ) );
	}
	foreach ( var c in cs ) foreach ( float e in new[] { c - r, c + r } ) OB( f, m, e - .06f, e + .06f, -t - .04f, .04f, spring - .12f, spring );
}
void Pool( float x0, float x1, float y0, float y1, float zt, float zb, bool southEdge = false )
{
	B( "poolb" ); FV( FrS( 'S', y1, x0, x1 ), WALLTILE, 0, x1 - x0, 0, zb, zt ); FV( FrS( 'N', y0, x0, x1 ), WALLTILE, 0, x1 - x0, 0, zb, southEdge ? zt - .08f : zt ); FV( FrS( 'W', x1, y0, y1 ), WALLTILE, 0, y1 - y0, 0, zb, zt ); FV( FrS( 'E', x0, y0, y1 ), WALLTILE, 0, y1 - y0, 0, zb, zt ); Top( WALLTILE, x0, x1, y0, y1, zb );
	for ( int i = 0; i < 4; i++ ) Bx( WALLTILE, x1 - 2.4f, x1, y1 - 1.6f + i * .4f, y1 - 1.2f + i * .4f, zb, zb + (zt - zb) * (i + 1) / 5 );
	B( "water" ); Top( GLASS, x0, x1, southEdge ? y0 - .3f : y0, y1, zt - .06f ); B( "render" ); const float e = .32f; Bx( PLB, x0 - e, x1 + e, y1 - .04f, y1 + e, zt, zt + .05f ); Bx( PLB, x0 - e, x0 + .04f, y0, y1 - .04f, zt, zt + .05f ); Bx( PLB, x1 - .04f, x1 + e, y0, y1 - .04f, zt, zt + .05f ); if ( !southEdge ) Bx( PLB, x0 - e, x1 + e, y0 - e, y0 + .04f, zt, zt + .05f );
}
// Dog-leg stair in a shaft: q = 1 climbs north first (door on the south), q = -1 climbs south first (door on the north).
void Turn( float x0, float x1, float y0, float y1, float z, float r, int q, string st = "conc", string mat = CONCR )
{
	const float tr = .28f, lw = 1.6f; float zl = z + 10 * r, zt = z + 20 * r, ys = q > 0 ? y0 + 1.35f : y1 - 1.35f, ye = ys + q * 9 * tr, xa = q > 0 ? x0 + lw + .03f : x1 - lw - .03f, xb = q > 0 ? x1 - lw - .03f : x0 + lw + .03f;
	if ( q > 0 ) { Flight( Fr( x0, ys, 0, -1 ), 0, lw, z, 10, r, tr, mat, st ); Flight( Fr( x1, ye, 0, 1 ), 0, lw, zl, 10, r, tr, mat, st ); } else { Flight( Fr( x1, ys, 0, 1 ), 0, lw, z, 10, r, tr, mat, st ); Flight( Fr( x0, ye, 0, -1 ), 0, lw, zl, 10, r, tr, mat, st ); }
	B( st ); if ( q > 0 ) { Bx( mat, x0, x1, ye, y1, zl - .2f, zl - .001f ); Bx( mat, x0, x1, y0, ys, zt - .2f, zt ); } else { Bx( mat, x0, x1, y0, ye, zl - .2f, zl - .001f ); Bx( mat, x0, x1, ys, y1, zt - .2f, zt ); }
	B( "black" ); Rail( V3( xa, ys, z + r * .5f ), V3( xa, ye, zl - r * .5f ), .95f, .4f ); Rail( V3( xb, ye, zl + r * .5f ), V3( xb, ys, zt - r * .5f ), .95f, .4f );
}
void Stack( float x, float y, float w, float d, float z0, float z1, string m, string st ) { B( st ); Bx( m, x - w / 2, x + w / 2, y - d / 2, y + d / 2, z0, z1 ); B( "ashlar" ); Bx( PLASTER, x - w / 2 - .1f, x + w / 2 + .1f, y - d / 2 - .1f, y + d / 2 + .1f, z1, z1 + .14f ); B( "clay" ); foreach ( float o in new[] { -.28f, .28f } ) Tube( PLASTER, V3( w > d ? x + o : x, w > d ? y : y + o, z1 + .14f ), V3( w > d ? x + o : x, w > d ? y : y + o, z1 + .6f ), .13f, .1f, 8 ); }
Vector2[] Ring4( float x0, float x1, float y0, float y1 ) => new Vector2[] { new( x0, y1 ), new( x0, y0 ), new( x1, y0 ), new( x1, y1 ) };

void EWall( char s, float c, float a, float b, float h, string m, string st, string cap, float z0 = 66.2f )
{
	bool ax = s is 'N' or 'S'; var f = FrS( s, c, a, b ); float L = b - a, zt = 68.1f + h; B( st ); OB( f, m, 0, L, -.15f, .15f, z0, zt ); B( cap ); OB( f, PLASTER, 0, L, -.21f, .21f, zt, zt + .09f ); int n = Math.Max( 1, (int)MathF.Round( L / 6.5f ) );
	for ( int i = 0; i <= n; i++ ) { float p = Math.Clamp( L * i / n, .25f, L - .25f ); B( st ); OB( f, m, p - .25f, p + .25f, -.25f, .25f, z0, zt + .22f ); B( cap ); OB( f, PLASTER, p - .32f, p + .32f, -.32f, .32f, zt + .22f, zt + .33f ); }
}// ================= 10. Furniture helpers =================
// Upholstered block with rounded shoulders, in a frame (a right, d outward).
void SoftF( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d0, float d1, float z0, float z1, float r, string st )
{
	B( st ); Vector2[] Rg( float i ) { float a = a0 + i, b = a1 - i, c = -d1 + i, d = -d0 - i, k = r * .7f; return new Vector2[] { new( a + k, c ), new( b - k, c ), new( b, c + k ), new( b, d - k ), new( b - k, d ), new( a + k, d ), new( a, d - k ), new( a, c + k ) }; }
	var lv = new[] { (Rg( r * .3f ), z0), (Rg( 0 ), z0 + r * .5f), (Rg( 0 ), z1 - r), (Rg( r * .3f ), z1 - r * .3f), (Rg( r ), z1) }; Vector3 P( Vector2 q, float z ) => At( f, q.x, -q.y, z );
	for ( int l = 0; l + 1 < lv.Length; l++ ) for ( int i = 0; i < 8; i++ ) { int j = (i + 1) % 8; Quad( PLB, P( lv[l].Item1[i], lv[l].Item2 ), P( lv[l].Item1[j], lv[l].Item2 ), P( lv[l + 1].Item1[j], lv[l + 1].Item2 ), P( lv[l + 1].Item1[i], lv[l + 1].Item2 ) ); } Face( PLB, lv[^1].Item1.Select( q => P( q, z1 ) ).ToArray() );
}
(Vector3 o, Vector3 u, Vector3 n) FY( float x, float y, float yaw ) { var q = Rotation.FromYaw( yaw ); return (V3( x, y, 0 ), q.Left, q.Forward); }
void Sofa( float x, float y, float yaw, float z, float w, string st, string pil = "softo" )
{
	var f = FY( x, y, yaw ); float h = w / 2; B( "black" ); OB( f, PLAIN, -h + .08f, h - .08f, -.4f, .4f, z, z + .12f ); SoftF( f, -h, h, -.48f, .48f, z + .1f, z + .3f, .05f, st ); SoftF( f, -h, h, -.5f, -.24f, z + .28f, z + .82f, .1f, st ); foreach ( int s in new[] { -1, 1 } ) SoftF( f, s < 0 ? -h : h - .2f, s < 0 ? -h + .2f : h, -.3f, .48f, z + .28f, z + .6f, .07f, st );
	int n = Math.Max( 1, (int)MathF.Round( (w - .4f) / .8f ) ); float c = (w - .4f) / n; for ( int i = 0; i < n; i++ ) SoftF( f, -h + .2f + i * c + .005f, -h + .2f + (i + 1) * c - .005f, -.24f, .5f, z + .29f, z + .46f, .06f, st ); if ( n > 1 ) SoftF( f, -h + .24f, -h + .68f, -.26f, -.08f, z + .45f, z + .8f, .08f, pil );
}
void BedC( float x, float y, float yaw, float z, float w, string head, string cover )
{
	var f = FY( x, y, yaw ); float h = w / 2; SoftF( f, -h - .25f, h + .25f, .01f, .13f, z + .1f, z + 1.35f, .05f, head ); B( "walnut" ); OB( f, WOODA, -h, h, .13f, 2.15f, z + .1f, z + .32f ); SoftF( f, -h + .02f, h - .02f, .14f, 2.12f, z + .32f, z + .56f, .06f, "softw" ); SoftF( f, -h - .03f, h + .03f, .8f, 2.17f, z + .3f, z + .62f, .07f, cover ); foreach ( int s in new[] { -1, 1 } ) { SoftF( f, s * h / 2 - .36f, s * h / 2 + .36f, .16f, .62f, z + .55f, z + .74f, .08f, "softw" ); B( "walnut" ); float a = s * (h + .42f); OB( f, WOODA, a - .25f, a + .25f, .02f, .44f, z + .12f, z + .5f ); B( "brass" ); OB( f, METAL, a - .06f, a + .06f, .44f, .455f, z + .33f, z + .35f ); Tube( METAL, At( f, a, .22f, z + .5f ), At( f, a, .22f, z + .74f ), .015f, -1, 6 ); B( "bulb" ); Lathe( EMIT, At( f, a, .22f, z + .72f ), 10, (.13f, 0), (.1f, .2f) ); }
}
void Rug( float x0, float x1, float y0, float y1, float z, string a, string b ) { B( a ); Bx( PLB, x0, x1, y0, y1, z + .012f, z + .026f ); B( b ); Bx( PLB, x0 + .18f, x1 - .18f, y0 + .18f, y1 - .18f, z + .013f, z + .029f ); B( a ); Bx( PLB, x0 + .26f, x1 - .26f, y0 + .26f, y1 - .26f, z + .014f, z + .032f ); }
void TableC( float x0, float x1, float y0, float y1, float z, float h, string top, string topMat, string leg ) { B( top ); Bx( topMat, x0, x1, y0, y1, z + h - .045f, z + h ); B( leg ); foreach ( float x in new[] { x0 + .08f, x1 - .14f } ) foreach ( float y in new[] { y0 + .08f, y1 - .14f } ) Bx( METAL, x, x + .06f, y, y + .06f, z, z + h - .045f ); }
void Diners( float x0, float x1, float y0, float y1, float z, int n ) { for ( int i = 0; i < n; i++ ) { float x = x0 + (x1 - x0) * (i + .5f) / n; Put( CHAIR, V3( x, y0 - .1f, z ), 90, root ); Put( CHAIR, V3( x, y1 + .1f, z ), -90, root ); } }
void Art( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z, float w, float h, string c1, string c2, string c3, string fr = "black" ) { int md = (int)MathF.Abs( f.o.x * 3 + f.o.y * 7 + a * 5 + z ) % 3; float mx( float t ) => md == 1 ? -t : t; float my( float t ) => md == 2 ? -t : t; B( fr ); OF( f, PLAIN, a - w / 2 - .04f, a + w / 2 + .04f, 0, .04f, z - h / 2 - .04f, z + h / 2 + .04f ); B( c1 ); FV( f, PLB, a - w / 2, a + w / 2, .042f, z - h / 2, z + h / 2 ); B( c2 ); FV( f, PLB, a + w * MathF.Min( mx( -.34f ), mx( .1f ) ), a + w * MathF.Max( mx( -.34f ), mx( .1f ) ), .044f, z + h * MathF.Min( my( -.5f ), my( .12f ) ), z + h * MathF.Max( my( -.5f ), my( .12f ) ) ); B( c3 ); FV( f, PLB, a + w * MathF.Min( mx( .02f ), mx( .36f ) ), a + w * MathF.Max( mx( .02f ), mx( .36f ) ), .046f, z + h * MathF.Min( my( -.16f ), my( .3f ) ), z + h * MathF.Max( my( -.16f ), my( .3f ) ) ); }
void KRun( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, string st, bool uppers, float sink )
{
	B( "black" ); OB( f, PLAIN, a0, a1, 0, .54f, z, z + .1f ); B( st ); OB( f, PLAIN, a0, a1, 0, .58f, z + .1f, z + .88f ); int n = Math.Max( 1, (int)MathF.Round( (a1 - a0) / .6f ) ); float w = (a1 - a0) / n; for ( int i = 0; i < n; i++ ) { OF( f, PLAIN, a0 + i * w + .006f, a0 + (i + 1) * w - .006f, .58f, .6f, z + .11f, z + .86f ); B( "brass" ); OF( f, METAL, a0 + (i + .5f) * w - .1f, a0 + (i + .5f) * w + .1f, .6f, .625f, z + .78f, z + .795f ); B( st ); }
	B( "marbleflat" ); OB( f, TERRAZZO, a0 - .01f, a1 + .01f, 0, .64f, z + .88f, z + .92f ); if ( uppers ) { B( st ); OB( f, PLAIN, a0, a1, 0, .34f, z + 1.45f, z + 2.3f ); for ( int i = 0; i < n; i++ ) OF( f, PLAIN, a0 + i * w + .006f, a0 + (i + 1) * w - .006f, .34f, .36f, z + 1.46f, z + 2.29f ); B( "bulb" ); OB( f, EMIT, a0 + .1f, a1 - .1f, .1f, .14f, z + 1.435f, z + 1.45f ); }
	B( "steel" ); OF( f, METAL, sink - .36f, sink + .36f, .1f, .52f, z + .915f, z + .926f ); Tube( METAL, At( f, sink, .08f, z + .92f ), At( f, sink, .08f, z + 1.24f ), .016f, -1, 6 ); Tube( METAL, At( f, sink, .08f, z + 1.23f ), At( f, sink, .28f, z + 1.2f ), .014f, -1, 6 ); B( "black" ); float hob = sink + 1.8f < a1 - .4f ? sink + 1.8f : sink - 1.8f; OF( f, PLAIN, hob - .38f, hob + .38f, .08f, .56f, z + .92f, z + .93f ); OF( f, PLAIN, hob - .29f, hob + .29f, .6f, .612f, z + .2f, z + .72f );
}
void Books( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z, float h ) { var bk = new[] { "booka", "bookb", "bookc", "bookd", "linen" }; int i = (int)MathF.Abs( z * 37 + a0 * 11 ); for ( float a = a0; a < a1 - .05f; ) { float w = .06f + i * 7 % 5 * .035f; if ( a + w > a1 ) w = a1 - a; B( bk[i * 3 % 5] ); OF( f, PLAIN, a, a + w - .004f, d - .17f, d, z, z + h * (.68f + i * 5 % 4 * .07f) ); a += w; i++; if ( i % 9 == 0 ) a += .14f; } }
void Shelf( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, float h, float dp )
{
	B( "walnut" ); FV( f, WOODA, a0, a1, .012f, z, z + h ); OB( f, WOODA, a0, a0 + .04f, 0, dp, z, z + h ); OB( f, WOODA, a1 - .04f, a1, 0, dp, z, z + h ); OB( f, WOODA, a0, a1, 0, dp + .03f, z + h - .1f, z + h ); OB( f, WOODA, a0, a1, 0, dp, z, z + .1f ); int n = (int)MathF.Round( (h - .2f) / .37f ); float p = (h - .2f) / n; for ( int i = 0; i < n; i++ ) { if ( i > 0 ) { B( "walnut" ); OB( f, WOODA, a0 + .04f, a1 - .04f, 0, dp - .01f, z + .1f + i * p - .025f, z + .1f + i * p ); } Books( f, a0 + .05f, a1 - .05f, dp - .05f, z + .1f + i * p, p - .03f ); }
}
void Fire( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z, string st, bool lit ) { B( st ); OF( f, PLASTER, a - .95f, a - .6f, 0, .22f, z, z + 1.15f ); OF( f, PLASTER, a + .6f, a + .95f, 0, .22f, z, z + 1.15f ); OF( f, PLASTER, a - .95f, a + .95f, 0, .24f, z + .9f, z + 1.2f ); OF( f, PLASTER, a - 1.08f, a + 1.08f, 0, .34f, z + 1.2f, z + 1.27f ); OB( f, PLASTER, a - 1f, a + 1f, 0, .6f, z, z + .035f ); B( "black" ); FV( f, PLAIN, a - .6f, a + .6f, .02f, z, z + .9f ); if ( lit ) { B( "walnut" ); foreach ( float o in new[] { -.2f, 0, .2f } ) Tube( WOODA, At( f, a + o - .22f, .12f, z + .1f + .04f * MathF.Abs( o ) ), At( f, a + o + .22f, .16f, z + .13f ), .045f, -1, 6 ); B( "bulb" ); OF( f, EMIT, a - .3f, a + .3f, .04f, .06f, z + .08f, z + .2f ); } }
void Dl( float z, params float[] xy ) { for ( int i = 0; i < xy.Length; i += 2 ) { B( "steel" ); Bx( PLAIN, xy[i] - .1f, xy[i] + .1f, xy[i + 1] - .1f, xy[i + 1] + .1f, z - .012f, z ); B( "emit" ); Bx( EMIT, xy[i] - .075f, xy[i] + .075f, xy[i + 1] - .075f, xy[i + 1] + .075f, z - .016f, z - .01f ); } }
void Pot( float x, float y, float z, string st = "blackwall", float s = .5f ) { B( st ); Lathe( PLASTER, V3( x, y, z ), 12, (.2f, 0), (.27f, .5f), (.29f, .52f), (.22f, .53f) ); Put( PINE, V3( x, y, z + .5f ), x * 61 % 360, root, s, null, false ); }
void Car( float x, float y, float z, float yaw, Color c, string id = "vista_car" ) { Put( id, V3( x, y, z - (id == "vista_pickup" ? .039f : 0) ), yaw, root, 1, null, false, c ); var g = new GameObject( true, "Car collision" ); g.Parent = root; g.WorldPosition = V3( x, y, z + .7f ) * U; g.WorldRotation = Rotation.FromYaw( yaw ); g.Tags.Add( "world" ); var bc = g.Components.Create<BoxCollider>(); bc.Scale = new Vector3( 4.7f, 1.7f, 1.35f ) * U; bc.Static = true; }
void Lounger( float x, float y, float yaw, float z ) { var f = FY( x, y, yaw ); B( "teak" ); OB( f, WOODA, -.34f, .34f, -.95f, .95f, z + .2f, z + .27f ); foreach ( int s in new[] { -1, 1 } ) foreach ( float d in new[] { -.8f, .75f } ) OB( f, WOODA, s * .3f - .03f, s * .3f + .03f, d, d + .06f, z, z + .2f ); SoftF( f, -.32f, .32f, -.4f, .93f, z + .27f, z + .37f, .04f, "softw" ); B( "softw" ); FQ( f, PLB, V3( -.32f, -.38f, z + .37f ), V3( .32f, -.38f, z + .37f ), V3( .32f, -.95f, z + .8f ), V3( -.32f, -.95f, z + .8f ) ); FQ( f, PLB, V3( .32f, -.42f, z + .28f ), V3( -.32f, -.42f, z + .28f ), V3( -.32f, -1.0f, z + .76f ), V3( .32f, -1.0f, z + .76f ) ); }
void Barrel( Vector3 a, Vector3 dir ) { B( "teak" ); Tube( WOODA, a, a + dir * .22f, .27f, .33f, 12 ); Tube( WOODA, a + dir * .22f, a + dir * .66f, .33f, .33f, 12, false ); Tube( WOODA, a + dir * .66f, a + dir * .88f, .33f, .27f, 12 ); B( "darkpipe" ); foreach ( float t in new[] { .12f, .27f, .58f, .73f } ) Tube( METAL, a + dir * t, a + dir * (t + .04f), t is .12f or .73f ? .31f : .337f, -1, 12, false ); }
void Rack( (Vector3 o, Vector3 u, Vector3 n) f, float L, float z, float h ) { int nx = (int)(L / .42f), nz = (int)(h / .34f); B( "walnut" ); for ( int i = 0; i <= nx; i++ ) OB( f, WOODA, L * i / nx - .012f, L * i / nx + .012f, 0, .3f, z, z + nz * .34f ); for ( int j = 0; j <= nz; j++ ) OB( f, WOODA, 0, L, 0, .29f, z + j * .34f, z + j * .34f + .02f ); for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < nz; j++ ) for ( int q = 0; q < 3; q++ ) { if ( (i * 5 + j * 3 + q * 7) % 8 == 0 ) continue; var c = At( f, L * (i + .22f + q * .28f) / nx, .06f, z + j * .34f + .065f ); B( (i + j + q) % 3 == 0 ? "wine" : "bottle" ); Tube( PLAIN, c, c + f.n * .19f, .042f, -1, 6, false ); Tube( PLAIN, c + f.n * .19f, c + f.n * .3f, .04f, .015f, 6 ); } }
void Pend( float x, float y, float zc, float z, string st = "brass" ) { B( "cord" ); Tube( METAL, V3( x, y, z + .2f ), V3( x, y, zc ), .008f, -1, 5, false ); B( st ); Lathe( METAL, V3( x, y, z ), 12, (.2f, 0), (.12f, .16f), (.02f, .24f) ); Bulb( V3( x, y, z + .03f ), .07f ); }
void BathSet( float tx, float ty, float tyaw, float wx, float wy, float wyaw, float z, params (float x, float y, float yaw)[] sinks ) { Put( BATH, V3( tx, ty, z ), tyaw, root ); Put( WC, V3( wx, wy, z ), wyaw, root ); foreach ( var (x, y, yaw) in sinks ) { Put( SINK, V3( x, y, z ), yaw, root ); var f = FY( x, y, yaw ); B( "brass" ); OF( f, METAL, -.36f, .36f, 0, .02f, z + 1.25f, z + 2.1f ); B( "alu" ); FV( f, METAL, -.33f, .33f, .022f, z + 1.28f, z + 2.07f ); } }

foreach ( var (k, r, g, b, sm, sol) in new[] { ("thatch", .78f, .66f, .46f, 0f, true), ("board", .80f, .70f, .57f, 0f, true), ("rockr", .92f, .86f, .78f, 50f, true), ("rockw", .56f, .53f, .49f, 50f, true), ("canvas", .93f, .91f, .86f, 0f, false), ("hullw", .90f, .90f, .88f, 0f, true), ("hulln", .06f, .11f, .22f, 0f, true), ("hullr", .28f, .05f, .04f, 0f, true), ("pile", .46f, .38f, .31f, 0f, true), ("sandy", .88f, .78f, .60f, 0f, true) } ) styles[k] = (new Color( r, g, b ), sm, sol);
float N2( float x, float y ) { float h = MathF.Sin( x * 12.9898f + y * 78.233f ) * 43758.547f; return h - MathF.Floor( h ); }
void Up4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { if ( Vector3.Cross( b - a, d - a ).z < 0 ) Quad( m, d, c, b, a ); else Quad( m, a, b, c, d ); }
float MaxG( float x0, float x1, float y0, float y1 ) { float h = -99; for ( float x = x0; x <= x1 + .01f; x += .8f ) for ( float y = y0; y <= y1 + .01f; y += .8f ) h = MathF.Max( h, Ground( x, y ) ); return h; }
// Level or sloping strip along a polyline: top, solid sides, optional kerbs. Points carry their own height.
void Strip( Vector3[] p, float hw, string m, string st, float skirt, string kerb = null )
{
	var side = p.Select( ( q, i ) => { var d = (p[Math.Min( i + 1, p.Length - 1 )] - p[Math.Max( i - 1, 0 )]).WithZ( 0 ).Normal; return new Vector3( -d.y, d.x, 0 ); } ).ToArray(); float r = repeat.GetValueOrDefault( m, 3.25f ), at = 0;
	for ( int i = 0; i + 1 < p.Length; i++ )
	{
		var a = p[i] - side[i] * hw; var b = p[i + 1] - side[i + 1] * hw; var c = p[i + 1] + side[i + 1] * hw; var d = p[i] + side[i] * hw; float l = (p[i + 1] - p[i]).Length; B( st ); var dn = Vector3.Up * skirt;
		Face( m, new[] { a, b, c, d }, new Vector2[] { new( at / r, hw / r ), new( (at + l) / r, hw / r ), new( (at + l) / r, -hw / r ), new( at / r, -hw / r ) } ); Quad( m, a - dn, b - dn, b, a ); Quad( m, c - dn, d - dn, d, c );
		if ( kerb != null ) { B( kerb ); foreach ( int s in new[] { -1, 1 } ) { var e0 = p[i] + side[i] * (s * (hw + .08f)) + Vector3.Up * .02f; var e1 = p[i + 1] + side[i + 1] * (s * (hw + .08f)) + Vector3.Up * .02f; Bar( WALK, e0 - Vector3.Up * .12f, e1 - Vector3.Up * .12f, .16f, .3f ); } } at += l;
	}
}
void Wire( Vector3 a, Vector3 b, float h = 1.05f, float gap = 1.6f )
{	// post and cable rail: the cables are close enough to stop a player
	B( "black" ); int n = Math.Max( 1, (int)MathF.Round( (b - a).Length / gap ) ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, i / (float)n ); Bar( METAL, p, p + Vector3.Up * h, .045f, .045f ); } foreach ( float z in new[] { .2f, .42f, .64f, .86f } ) Bar( METAL, a + Vector3.Up * z, b + Vector3.Up * z, .012f, .012f ); B( "teak" ); Bar( WOODA, a + Vector3.Up * h, b + Vector3.Up * h, .09f, .05f );
}

const string SANDM = "materials/ironvale_cove/cove_sand.vmat";   // written and registered below
// ---------- kit models (docs/KIT_GUIDE.md); "id" or "id:version" ----------
GameObject Kit( string what, float x, float y, float z, float yaw, float scale = 1, bool solid = true ) { var q = what.Split( ':' ); return KitPut( q[0], V3( x, y, z ), yaw, root, q.Length > 1 ? q[1] : null, scale, null, solid ); }
// Lays a piece on the sand: tilted with the ground over `span` metres, sunk a little.
GameObject Lie( GameObject g, float sink = .03f, float span = .8f )
{
	var p = g.WorldPosition / U; float h = 0; for ( int i = -1; i <= 1; i++ ) for ( int j = -1; j <= 1; j++ ) h += Ground( p.x + i * span, p.y + j * span ) / 9; var n = V3( (Ground( p.x - span, p.y ) - Ground( p.x + span, p.y )) / (2 * span), (Ground( p.x, p.y - span ) - Ground( p.x, p.y + span )) / (2 * span), 1 ).Normal;
	var f = g.WorldRotation.Forward; g.WorldRotation = Rotation.LookAt( (f - n * Vector3.Dot( f, n )).Normal, n ); g.WorldPosition = V3( p.x, p.y, h - sink ) * U; return g;
}
GameObject Sand( string what, float x, float y, float yaw, float sink = .03f, float scale = 1, float span = .8f, bool solid = true ) => Lie( Kit( what, x, y, 0, yaw, scale, solid ), sink, span );
// Dune fence along a line: bays of 2.4 m that follow the ground; letters: o whole, w worn, _ a gap where people or the wind got through.
void Fence( float xa, float ya, float xb, float yb, string bays )
{
	var d = (V3( xb, yb, 0 ) - V3( xa, ya, 0 )).Normal; for ( int i = 0; i < bays.Length; i++ ) { if ( bays[i] == '_' ) continue; var a = V3( xa, ya, 0 ) + d * (2.4f * i); var b = a + d * 2.4f; var s = V3( -d.y, d.x, 0 ); a += s * (.16f * Wob( i * 1.3f, 3 )); b += s * (.16f * Wob( i * 1.3f + 1.3f, 3 )); a.z = Ground( a.x, a.y ) - .04f; b.z = Ground( b.x, b.y ) - .04f;
		var g = Kit( bays[i] == 'w' ? "fence_dune_worn" : "fence_dune", 0, 0, 0, 0 ); g.WorldPosition = (a + b) / 2 * U; g.WorldRotation = Rotation.LookAt( (b - a).Normal, Vector3.Up ); }
}
// ---------- laid boards ----------
string Shade( float a, float b ) => N2( a * 3.1f, b * 1.7f ) switch { < .36f => "silva", < .72f => "silvb", _ => "silvc" };
void Slat( Vector3 a, Vector3 b, Vector3 c, Vector3 d, float seed ) { B( Shade( seed, a.y + a.x ) ); float l = (b - a).Length / 3.25f, w = (d - a).Length / 3.25f, u = N2( seed, 3 ), v = N2( seed, 9 ); Face( WOODA, new[] { a, b, c, d }, new Vector2[] { new( u, v ), new( u + l, v ), new( u + l, v - w ), new( u, v - w ) } ); }
// Boards over a rectangle, laid along x or along y, butt joints staggered, dark joists below.
void Boards( float x0, float x1, float y0, float y1, float z, bool alongX = true, float pitch = .24f )
{
	B( "under" ); Top( PLAIN, x0, x1, y0, y1, z - .028f ); float w = alongX ? y1 - y0 : x1 - x0, l = alongX ? x1 - x0 : y1 - y0; int n = Math.Max( 1, (int)MathF.Round( w / pitch ) ); float p = w / n;
	for ( int i = 0; i < n; i++ ) { float s = l > 5 ? 1.2f + 3f * N2( i * 1.9f, x0 + y0 ) : l; for ( float t = 0; t < l - .01f; ) { float e = MathF.Min( l, t + s ); if ( l - e < .5f ) e = l; float a = t + (t > 0 ? .004f : 0), b = e - (e < l ? .004f : 0), c = i * p + .006f, d = (i + 1) * p - .006f; if ( alongX ) Slat( V3( x0 + a, y0 + c, z ), V3( x0 + b, y0 + c, z ), V3( x0 + b, y0 + d, z ), V3( x0 + a, y0 + d, z ), i + e ); else Slat( V3( x0 + d, y0 + a, z ), V3( x0 + d, y0 + b, z ), V3( x0 + c, y0 + b, z ), V3( x0 + c, y0 + a, z ), i + e ); t = e; s = 4.2f; } }
}
// Boards laid across a winding walk; the points carry their heights.
void Across2( Vector3[] p, float hw, float pitch = .24f )
{
	var at = new float[p.Length]; for ( int i = 1; i < p.Length; i++ ) at[i] = at[i - 1] + (p[i] - p[i - 1]).Length; (Vector3 c, Vector3 n) K( float s ) { int i = 1; while ( i < p.Length - 1 && at[i] < s ) i++; float t = Math.Clamp( (s - at[i - 1]) / (at[i] - at[i - 1]), 0, 1 ); Vector3 D( int k ) => (p[Math.Min( k + 1, p.Length - 1 )] - p[Math.Max( k - 1, 0 )]).WithZ( 0 ).Normal; var d = Vector3.Lerp( D( i - 1 ), D( i ), t ).Normal; return (Vector3.Lerp( p[i - 1], p[i], t ), V3( -d.y, d.x, 0 )); }
	int n = Math.Max( 1, (int)MathF.Round( at[^1] / pitch ) ); for ( int i = 0; i < n; i++ ) { var (a, na) = K( at[^1] * i / n + .006f ); var (b, nb) = K( at[^1] * (i + 1) / n - .006f ); float o = hw + .025f * N2( i, 5 ), q = hw + .025f * N2( i, 8 ); Slat( a + na * q, a - na * o, b - nb * o, b + nb * q, i * .77f ); }
}
// Sand blown against both sides of a walk, here and there a tongue of it over the boards.
void Drifts( Vector3[] p, float hw, int seed )
{
	B( "blown" ); for ( int sd = -1; sd <= 1; sd += 2 ) { Vector3 P( int i, int j ) { var d = (p[Math.Min( i + 1, p.Length - 1 )] - p[Math.Max( i - 1, 0 )]).WithZ( 0 ).Normal; var n = V3( -d.y, d.x, 0 ) * sd; float w = Wob( i * 1.1f, seed + sd ), over = MathF.Max( 0, w - .1f ) * .5f; var q = p[i] + n * (j switch { 0 => hw - .02f - over, 1 => hw + .05f, 2 => hw + .5f + .12f * w, _ => hw + 1.05f + .4f * w }); float g = Ground( q.x, q.y ), z = p[i].z; return q.WithZ( j switch { 0 => z + (over > 0 ? .006f : -.03f), 1 => z + (over > 0 ? .012f : -.02f - .05f * MathF.Max( 0, -w )), 2 => MathF.Max( g + .015f, MathX.Lerp( g, z, .5f ) ), _ => g - .04f } ); }
		for ( int i = 0; i + 1 < p.Length; i++ ) { if ( p[i].z - Ground( p[i].x, p[i].y ) > .75f || p[i + 1].z - Ground( p[i + 1].x, p[i + 1].y ) > .75f ) continue; for ( int j = 0; j < 3; j++ ) Up4( SANDM, P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) ); } }
}
styles["weedline"] = (new Color( .13f, .14f, .07f ), 0, false); styles["drift"] = (new Color( .62f, .57f, .50f ), 40, true); styles["gravel"] = (new Color( .95f, .90f, .82f ), 0, true); styles["asphalt"] = (new Color( .78f, .78f, .80f ), 0, true); styles["blue"] = (new Color( .05f, .16f, .42f ), 0, false); styles["pile"] = (new Color( .45f, .41f, .34f ), 0, true); styles["old"] = (new Color( .40f, .36f, .32f ), 0, true);
// Sand for drifts: a mesh material on the terrain's own sand image, made once and registered.

{
	var file = System.IO.Path.Combine( Project.Current.GetAssetsPath(), SANDM ); if ( !System.IO.File.Exists( file ) ) { System.IO.Directory.CreateDirectory( System.IO.Path.GetDirectoryName( file ) ); System.IO.File.WriteAllText( file, "// Generated by tools/cove.cs\n\nLayer0\n{\n\tshader \"shaders/complex.shader\"\n\n\tTextureColor \"materials/ironvale_terrain/ironvale_sand_color.png\"\n\tTextureNormal \"materials/ironvale_terrain/ironvale_sand_normal.png\"\n\tTextureRoughness \"materials/ironvale_terrain/ironvale_sand_rough.png\"\n\tg_flMetalness \"0.000\"\n}\n" ); }
	var asset = Editor.AssetSystem.RegisterFile( file ); if ( asset is not null && !asset.IsCompiledAndUpToDate ) asset.Compile( true ); await Mats( SANDM );
}
styles["silva"] = (new Color( .45f, .46f, .43f ), 0, true); styles["silvb"] = (new Color( .40f, .41f, .38f ), 0, true); styles["silvc"] = (new Color( .51f, .52f, .485f ), 0, true); styles["under"] = (new Color( .34f, .335f, .31f ), 0, true); styles["ember"] = (new Color( 1f, .30f, .05f ), 0, false);
repeat[SANDM] = 4f; styles["blown"] = (Color.White, 60, true); styles["trod"] = (new Color( .84f, .80f, .74f ), 0, false); styles["film"] = (Color.White, 60, false); styles["soil"] = (new Color( .62f, .52f, .42f ), 0, true); styles["cedar"] = (new Color( .47f, .48f, .40f ), 0, true); styles["pile"] = (new Color( .41f, .43f, .37f ), 0, true); styles["bin"] = (new Color( .20f, .24f, .22f ), 0, true);
float Wob( float a, int k ) => MathF.Sin( a * .83f + k * 1.7f ) * .5f + MathF.Sin( a * 2.1f + k * 4.3f ) * .3f + MathF.Sin( a * 4.7f + k ) * .2f;
// Sand leaning against an edge: runs along a line, high at the edge (height zi) and dying out on the ground to the left of the direction of travel.
void Bank( float xa, float ya, float xb, float yb, float zi, float wide, int seed )
{
	var a = V3( xa, ya, 0 ); var d = V3( xb, yb, 0 ) - a; float len = d.Length; d /= len; var n = V3( -d.y, d.x, 0 ); int m = Math.Max( 2, (int)MathF.Ceiling( len / .7f ) ); B( "blown" );
	Vector3 P( int i, int j ) { float t = i / (float)m, u = j / 4f, fade = MathF.Min( 1, MathF.Min( i, m - i ) / 2f + .15f ), w = wide * (.75f + .35f * Wob( t * len, seed )) * (.5f + .5f * fade); var p = a + d * (len * t) + n * (w * u - .06f); float g = Ground( p.x, p.y ), top = MathX.Lerp( g + .02f, MathF.Max( g + .02f, zi - .05f - .12f * (1 + Wob( t * len, seed + 3 )) * .5f ), fade ), k = (1 - u) * (1 - u) * (1 + 2 * u); return p.WithZ( u > .99f ? g - .03f : MathX.Lerp( g + .012f, top, k ) ); }
	for ( int i = 0; i < m; i++ ) for ( int j = 0; j < 4; j++ ) Up4( SANDM, P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) );
}
// The same sand carried a little way in over the paving: rows of (distance inwards, height), ragged at the inner end.
void Lap( float xa, float ya, float xb, float yb, int seed, params (float off, float z)[] rows )
{
	var a = V3( xa, ya, 0 ); var d = V3( xb, yb, 0 ) - a; float len = d.Length; d /= len; var n = V3( -d.y, d.x, 0 ); int m = Math.Max( 2, (int)MathF.Ceiling( len / .45f ) ); B( "film" ); Vector3 P( int i, int j ) { float t = i / (float)m * len, off = rows[j].off; if ( j == rows.Length - 1 ) off = rows[j - 1].off + (off - rows[j - 1].off) * MathF.Max( .06f, .5f + .75f * Wob( t * 1.3f, seed ) ); return (a + d * t - n * off).WithZ( rows[j].z ); }
	for ( int i = 0; i < m; i++ ) for ( int j = 0; j + 1 < rows.Length; j++ ) Up4( SANDM, P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) );
}
// A planted group: plants close together round a centre, tall ones in the middle.
int planted = 0; void Grove( float x, float y, float r, string ids, int seed, float scale = 1 )
{
	var id = ids.Split( ' ' ); for ( int i = 0; i < id.Length; i++ ) { float a = seed * 1.3f + i * 2.4f, q = i == 0 ? 0 : r * (.55f + .45f * N2( seed, i )); float px = x + q * MathF.Cos( a ), py = y + q * MathF.Sin( a ); var m = id[i] switch { "b" => "pine_bush_regular_a", "p" => PINE, "g" => "grass_clump_a", "1" => "summer_flowers_01", "2" => "summer_flowers_02", _ => "summer_flowers_03" }; float k = id[i] switch { "g" => .55f, "p" => .85f, "b" => .8f, _ => 1f } * scale * (.88f + .24f * N2( i, seed )); Color? tone = null; if ( id[i] == "g" ) tone = new Color( 1f, .95f, .78f ); Put( m, V3( px, py, Ground( px, py ) - .05f ), a * 57, root, k, null, false, tone ); planted++; }
}

// ================= 1. Road line (Sable Bay Road), read from the road network =================
var rdoc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ).RootElement.EnumerateArray().ToList();
System.Text.Json.JsonElement Jp( System.Text.Json.JsonElement e, string key ) => e.EnumerateObject().First( q => q.Name.Equals( key, StringComparison.OrdinalIgnoreCase ) ).Value; string Jid( System.Text.Json.JsonElement e ) => Jp( e, "id" ).GetString();
int order = 0; Vector3[] road = null; foreach ( var e in rdoc ) { if ( Jid( e ).StartsWith( "t_" ) ) continue; if ( Jid( e ) == "cove" ) road = Jp( e, "pts" ).EnumerateArray().Select( q => new Vector3( q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle() + .003f * order ) ).ToArray(); order++; }
const float RH = 3.4f; (float d, int i) Near( float x, float y ) { float bd = 1e9f; int bi = 0; for ( int i = 0; i < road.Length; i++ ) { float d = (road[i] - V3( x, y, 0 )).WithZ( 0 ).Length; if ( d < bd ) { bd = d; bi = i; } } return (bd, bi); }
// signed distance to the carriageway centre, with the road height there
(float s, float z, Vector3 t, Vector3 c) Across( float x, float y ) { var (_, i) = Near( x, y ); i = Math.Clamp( i, 1, road.Length - 2 ); var t = (road[i + 1] - road[i - 1]).WithZ( 0 ).Normal; var n = V3( -t.y, t.x, 0 ); var d = V3( x, y, 0 ) - road[i].WithZ( 0 ); return (Vector3.Dot( d, n ), road[i].z + (road[i + 1].z - road[i - 1].z) / 4f * Vector3.Dot( d, t ) / 2f * 0, t, road[i]); }

// ================= 2. Garden path down the hillside: gravel between timber edges, laid along the gentlest line =================
var rt = new (float x, float y)[] { (930.00f, -922.00f), (930.00f, -925.90f), (930.07f, -929.81f), (930.87f, -933.41f), (932.66f, -937.32f), (934.67f, -941.34f), (936.61f, -945.33f), (937.45f, -948.92f), (935.86f, -951.95f), (932.60f, -954.54f), (928.68f, -956.66f), (924.67f, -958.67f), (920.67f, -960.67f), (916.67f, -962.67f), (912.67f, -964.67f), (908.66f, -966.67f), (904.67f, -968.72f), (901.08f, -971.13f), (897.99f, -974.00f), (895.00f, -977.00f), (891.98f, -979.95f), (888.59f, -982.55f), (884.69f, -984.61f), (881.08f, -985.79f), (878.00f, -986.00f), (873.97f, -986.07f), (870.60f, -986.91f), (867.00f, -989.00f), (863.40f, -991.09f), (860.03f, -991.93f), (856.92f, -991.79f), (853.31f, -990.60f), (849.41f, -988.87f), (846.02f, -988.07f), (843.03f, -988.34f), (840.69f, -991.03f), (842.13f, -994.00f), (845.00f, -997.00f), (848.02f, -999.95f), (851.40f, -1002.54f), (855.32f, -1004.66f), (859.33f, -1006.67f), (863.33f, -1008.67f), (867.33f, -1010.67f), (871.33f, -1012.67f), (875.33f, -1014.67f), (879.33f, -1016.67f), (883.33f, -1018.67f), (887.33f, -1020.67f), (891.33f, -1022.67f), (895.33f, -1024.67f), (899.33f, -1026.67f), (903.33f, -1028.67f), (907.33f, -1030.67f), (911.34f, -1032.67f), (915.33f, -1034.61f), (918.89f, -1035.82f), (921.74f, -1037.73f), (921.84f, -1041.33f), (921.10f, -1045.53f), (920.60f, -1048.00f), (920.89f, -1051.65f), (923.44f, -1054.48f), (926.90f, -1055.79f), (930.00f, -1056.00f), (934.00f, -1056.00f), (938.00f, -1056.00f), (942.02f, -1056.07f), (945.40f, -1056.87f), (949.32f, -1058.66f), (953.33f, -1060.67f), (957.33f, -1062.67f), (961.33f, -1064.67f), (965.33f, -1066.67f), (969.33f, -1068.67f), (973.34f, -1070.67f), (977.33f, -1072.72f), (980.54f, -1075.13f), (980.63f, -1078.98f), (977.79f, -1081.74f), (974.01f, -1083.99f), (971.33f, -1085.34f), (967.40f, -1087.13f), (964.02f, -1087.93f), (961.00f, -1088.00f), (957.00f, -1088.00f), (953.00f, -1088.00f), (949.00f, -1088.00f), (945.98f, -1088.07f), (942.60f, -1088.87f), (938.68f, -1090.66f), (936.00f, -1092.00f), (933.32f, -1093.34f), (929.40f, -1095.13f), (926.02f, -1095.93f), (923.00f, -1096.00f), (919.00f, -1096.00f), (915.00f, -1096.00f), (912.00f, -1096.00f), (909.00f, -1096.00f), (906.00f, -1096.00f), (903.00f, -1096.00f), (900.00f, -1096.00f), (897.00f, -1096.00f), (894.00f, -1096.00f), (890.00f, -1096.00f), (886.01f, -1096.00f), (882.92f, -1096.21f), (879.33f, -1097.39f), (875.34f, -1099.33f), (872.65f, -1100.66f), (868.79f, -1102.77f), (866.58f, -1105.63f), (866.36f, -1109.01f), (866.40f, -1110.95f) }; var way = new List<Vector2>(); for ( int i = 0; i + 1 < rt.Length; i++ ) { var a = new Vector2( rt[i].x, rt[i].y ); var b = new Vector2( rt[i + 1].x, rt[i + 1].y ); int n = Math.Max( 1, (int)MathF.Round( (b - a).Length / 1.5f ) ); for ( int k = 0; k < n; k++ ) way.Add( Vector2.Lerp( a, b, k / (float)n ) ); } way.Add( new Vector2( rt[^1].x, rt[^1].y ) ); for ( int s = 0; s < 10; s++ ) { var q = way.ToArray(); for ( int i = 2; i + 2 < way.Count; i++ ) way[i] = (q[i - 1] + q[i] * 2 + q[i + 1]) / 4; }
const float PH = 1.15f; Vector2 Nr( int i ) { var d = (way[Math.Min( i + 1, way.Count - 1 )] - way[Math.Max( i - 1, 0 )]).Normal; return new Vector2( -d.y, d.x ); }
bool[] onRoad = way.Select( q => Near( q.x, q.y ).d < RH + .15f ).ToArray(); float[] pz = new float[way.Count]; for ( int i = 0; i < way.Count; i++ ) { var (s, z, _, _) = Across( way[i].x, way[i].y ); pz[i] = onRoad[i] ? z + .02f : Ground( way[i].x, way[i].y ) + .08f; } pz[0] = 68.17f; pz[^1] = road[^1].z; pz[1] = MathF.Max( pz[1], 68.1f );
for ( int s = 0; s < 40; s++ ) { var q = pz.ToArray(); for ( int i = 1; i + 1 < pz.Length; i++ ) if ( !onRoad[i] ) q[i] = MathF.Max( Ground( way[i].x, way[i].y ) + (s < 30 ? -.22f : .06f), (pz[i - 1] + 2 * pz[i] + pz[i + 1]) / 4 ); pz = q; }
(Vector3 l, Vector3 r) Edge( int i ) { var n = Nr( i ); var l = way[i] + n * PH; var r = way[i] - n * PH; float Side( Vector2 q ) { float g = Ground( q.x, q.y ); return MathF.Max( g + .04f, MathX.Lerp( pz[i], g + .08f, .4f ) ); } bool near = Near( way[i].x, way[i].y ).d < RH + 1.6f; return (V3( l.x, l.y, near ? MathF.Max( pz[i], Ground( l.x, l.y ) + .03f ) : Side( l ) ), V3( r.x, r.y, near ? MathF.Max( pz[i], Ground( r.x, r.y ) + .03f ) : Side( r ) )); }
bld = "Path"; float at0 = 0; for ( int i = 0; i + 1 < way.Count; i++ )
{
	if ( onRoad[i] || onRoad[i + 1] || way[i].y > -925.1f ) continue; bld = "Path " + i / 75; var (al, ar) = Edge( i ); var (bl, br) = Edge( i + 1 ); var ac = V3( way[i].x, way[i].y, pz[i] ); var bc = V3( way[i + 1].x, way[i + 1].y, pz[i + 1] ); float l = (bc - ac).Length; const float R = 3.25f; B( "gravel" ); var dn = Vector3.Up * .7f;
	Face( GRAVEL, new[] { ar, br, bc, ac }, new Vector2[] { new( at0 / R, PH / R ), new( (at0 + l) / R, PH / R ), new( (at0 + l) / R, 0 ), new( at0 / R, 0 ) } ); Face( GRAVEL, new[] { ac, bc, bl, al }, new Vector2[] { new( at0 / R, 0 ), new( (at0 + l) / R, 0 ), new( (at0 + l) / R, -PH / R ), new( at0 / R, -PH / R ) } ); B( "pile" ); foreach ( var (p, q) in new[] { (al, bl), (br, ar) } ) { Quad( WOODA, q - dn, p - dn, p, q ); Bar( WOODA, p + Vector3.Up * -.05f, q + Vector3.Up * -.05f, .07f, .2f ); } at0 += l;
}
// short ramps on to the carriageway, and zebra markings
foreach ( int i in Enumerable.Range( 1, way.Count - 2 ) ) if ( onRoad[i] != onRoad[i + 1] ) { int a = onRoad[i] ? i + 1 : i, b = onRoad[i] ? i : i + 1; var (al, ar) = Edge( a ); if ( onRoad[i] ) (al, ar) = (ar, al); var ab = Across( way[b].x, way[b].y ); float sg = MathF.Sign( Across( way[a].x, way[a].y ).s ); Vector3 Shore( Vector3 q ) { var k = Across( q.x, q.y ); return q - V3( -k.t.y, k.t.x, 0 ) * (k.s - sg * (RH - .1f)); } var bl = Shore( al ).WithZ( ab.c.z + .02f ); var br = Shore( ar ).WithZ( ab.c.z + .02f ); bld = "Crossings"; B( "gravel" ); Up4( GRAVEL, al, bl, br, ar ); B( "kerb" ); Bar( WALK, bl, br, .2f, .08f ); }
bld = "Crossings"; var cross = new List<Vector3>(); for ( int i = 1; i < way.Count - 1; i++ ) if ( onRoad[i] ) { int j = i; while ( j + 1 < way.Count && onRoad[j + 1] ) j++; var mid = (way[i] + way[j]) / 2; var k = Across( mid.x, mid.y ); var n = V3( -k.t.y, k.t.x, 0 ); float along = Vector3.Dot( V3( mid.x, mid.y, 0 ) - k.c.WithZ( 0 ), k.t ); var (_, ix) = Near( mid.x, mid.y ); float sl = (road[ix + 1].z - road[ix - 1].z) / (road[ix + 1] - road[ix - 1]).WithZ( 0 ).Length; cross.Add( k.c + k.t * along ); B( "paint" ); for ( float o = -RH + .35f; o < RH - .4f; o += .95f ) { Vector3 K( float u, float v ) => (k.c + k.t * (along + u) + n * v).WithZ( k.c.z + sl * (along + u) + .07f * (1 - MathF.Abs( v ) / RH) + .022f ); Up4( PLAIN, K( -1.25f, o ), K( 1.25f, o ), K( 1.25f, o + .5f ), K( -1.25f, o + .5f ) ); } i = j; }
foreach ( var c in cross ) foreach ( int s in new[] { -1, 1 } ) { var k = Across( c.x, c.y ); var p = c + V3( -k.t.y, k.t.x, 0 ) * (s * 4.7f) + k.t * (s * 1.9f); Kit( "sign_crossing_timber", p.x, p.y, Ground( p.x, p.y ), MathF.Atan2( k.t.y, k.t.x ) * 57.29578f + 90 ); }

// low lamps, benches at the bends, planting beside the path
int lampNo = 0; float run = 0, nextLamp = 5; for ( int i = 1; i < way.Count; i++ ) { run += (way[i] - way[i - 1]).Length; if ( run < nextLamp || Near( way[i].x, way[i].y ).d < 6 ) continue; nextLamp = run + 21; int s = lampNo % 2 == 0 ? 1 : -1; var nn = Nr( i ) * s; var p = way[i] + nn * (PH + .3f); float g = Ground( p.x, p.y ); Kit( "light_path_teak", p.x, p.y, g, MathF.Atan2( -nn.y, -nn.x ) * 57.29578f + 90 ); if ( lampNo++ % 3 == 1 ) LampAt( p.x, p.y, g + 1.4f, 9, 1.1f ); }
foreach ( float t in new[] { .12f, .29f, .43f, .70f, .88f } )
{
	int i = (int)(way.Count * t); while ( i > 5 && Near( way[i].x, way[i].y ).d < 11 ) i--; var n = Nr( i ); if ( Ground( way[i].x + n.x * 3, way[i].y + n.y * 3 ) > Ground( way[i].x - n.x * 3, way[i].y - n.y * 3 ) ) n = -n; var p = way[i] + n * (PH + 1.25f); float z = MathF.Max( pz[i] - .02f, MaxG( p.x - 1, p.x + 1, p.y - 1, p.y + 1 ) + .03f ); var f = (V3( p.x, p.y, 0 ), V3( -n.y, n.x, 0 ), V3( n.x, n.y, 0 )); bld = "Path seats"; B( "gravel" ); OB( f, GRAVEL, -1.3f, 1.3f, -1.3f, .75f, z - 1.2f, z ); B( "pile" ); OB( f, WOODA, -1.36f, 1.36f, .75f, .85f, z - 1.2f, z + .03f ); float yaw = MathF.Atan2( n.y, n.x ) * 180 / MathF.PI; KitAny( "bench_timber_heavy bench_timber_heavy:silver bench_stone_block:sand bench_timber_block:grey", V3( p.x, p.y, z ), yaw + 90, root, 90 ); foreach ( int k in new[] { -1, 1 } ) { var q = p + new Vector2( -n.y, n.x ) * (k * 1.9f); Put( k > 0 ? PINE : "pine_bush_regular_a", V3( q.x, q.y, Ground( q.x, q.y ) - .05f ), 60 * i, root, k > 0 ? .8f : .7f, null, false ); }
}
bool Clear( float x, float y, float pathGap, float roadGap ) => Near( x, y ).d > roadGap && way.Min( q => (q - new Vector2( x, y )).Length ) > pathGap;
// planting: dense groups framing the first bends, looser further down, then left to the wild hillside until the lot
{
	float gone = 0, total = 0; for ( int i = 1; i < way.Count; i++ ) total += (way[i] - way[i - 1]).Length; int k = 0; var spots = new[] { (9f, 1, "b b 1"), (13f, -1, "b b 2"), (24f, 1, "p b 1 3"), (31f, -1, "b b 3"), (45f, -1, "p b 2"), (52f, 1, "b 1"), (72f, 1, "b b"), (100f, -1, "b"), (134f, 1, "b"), (total - 22, 1, "b"), (total - 9, -1, "b b 1") };
	for ( int i = 1; i < way.Count && k < spots.Length; i++ ) { gone += (way[i] - way[i - 1]).Length; if ( gone < spots[k].Item1 ) continue; var (_, sd, ids) = spots[k++]; var p = way[i] + Nr( i ) * (sd * (PH + 2.1f)); if ( Clear( p.x, p.y, PH + 1.1f, 6 ) ) Grove( p.x, p.y, 1.15f, ids, k ); }
}
{	// the way in from the promenade: stone piers and a paved threshold, as at the estate's own gates
	bld = "Path entrance"; foreach ( int sd in new[] { -1, 1 } ) { float x = 930 + sd * 2.55f; const float y = -923.35f; B( "lime" ); Bx( STONE, x - .36f, x + .36f, y - .36f, y + .36f, 66.8f, 70.15f ); Bx( PLASTER, x - .46f, x + .46f, y - .46f, y + .46f, 70.15f, 70.31f ); Bx( PLASTER, x - .42f, x + .42f, y - .42f, y + .42f, 68, 68.42f ); Kit( "light_pier:bronze", x, y, 70.31f, 0 ); }
	B( "base" ); Bx( FLAG, 928.8f, 931.2f, -925.7f, -922.25f, 67.4f, 68.19f ); B( "kerb" ); Bx( WALK, 928.55f, 928.8f, -925.7f, -922.7f, 67.4f, 68.21f ); Bx( WALK, 931.2f, 931.45f, -925.7f, -922.7f, 67.4f, 68.21f ); Text( "BEACH PATH", V3( 927.45f, -922.97f, 69.55f ), V3( 0, 1, 0 ), .066f, new Color( .16f, .12f, .08f ), "Georgia" );
}
// the wild trees of the slope belong to nature.cs
foreach ( int s in new[] { -1, 1 } ) for ( int i = 0; i < 2; i++ ) { float y = -926.2f - i * 3.4f, x = 930 + s * 3.1f; if ( Clear( x, y, 2.1f, 5 ) ) Put( HEDGE, V3( x, y, Ground( x, y ) - .1f ), 0, root, .9f, null, true ); }
cancellationToken.ThrowIfCancellationRequested();

// ================= 3. Private gate near the top of the road, and the car park =================
{
	bld = "Road gate"; int gi = Array.FindIndex( road, q => q.y < -862 ); var k = Across( road[gi].x, road[gi].y ); var c = road[gi]; var n = V3( -k.t.y, k.t.x, 0 ); foreach ( int s in new[] { -1, 1 } )
	{
		var p = c + n * (s * 5.3f); float g = MathF.Min( Ground( p.x, p.y ), c.z ); var f = (p.WithZ( 0 ), n, k.t); B( "lime" ); OB( f, STONE, -.42f, .42f, -.42f, .42f, g - 1, c.z + 2.1f ); OB( f, PLASTER, -.52f, .52f, -.52f, .52f, c.z + 2.1f, c.z + 2.26f ); Kit( "light_pier:bronze", p.x, p.y, c.z + 2.26f, 0 );
		B( "lime" ); OB( f, STONE, s > 0 ? .42f : -3.6f, s > 0 ? 3.6f : -.42f, -.2f, .2f, g - 1.4f, c.z + 1.05f ); OB( f, PLASTER, s > 0 ? .42f : -3.66f, s > 0 ? 3.66f : -.42f, -.26f, .26f, c.z + 1.05f, c.z + 1.14f );
		var o = c + n * (s * 4.75f) + k.t * .5f; B( "pile" ); for ( int j = 0; j < 5; j++ ) Bar( WOODA, o + Vector3.Up * (.32f + j * .26f), o + k.t * 3.9f + Vector3.Up * (.32f + j * .26f), .05f, .13f ); foreach ( float t in new[] { 0f, 1.95f, 3.9f } ) Bar( WOODA, o + k.t * t + Vector3.Up * .22f, o + k.t * t + Vector3.Up * 1.48f, .1f, .08f ); Bar( WOODA, o + Vector3.Up * .32f, o + k.t * 3.9f + Vector3.Up * 1.36f, .045f, .1f ); Text( "SABLE COVE", At( f, 0, -.43f, c.z + 1.72f ), -k.t, .066f, new Color( .16f, .12f, .08f ), "Georgia" );
	}
	{ var p = c + n * 7.1f - k.t * .24f; var f = (p.WithZ( 0 ), -n, -k.t); Text( "PRIVATE BEACH   RESIDENTS AND GUESTS", At( f, -.25f, .02f, c.z + .84f ), -k.t, .066f, new Color( .16f, .12f, .08f ), "Georgia" ); } LampAt( c.x + 5, c.y, c.z + 3, 8, 1 );
}
// ---- paved parking lot on the level pad; its surface is drawn to the road's own end section, so there is no lip
const float PX0 = 846.2f, PX1 = 885.8f, PY0 = -1132.8f, PY1 = -1111.2f; float PZ0 = road[^1].z; Vector3 rEnd = road[^1], rDir = (road[^1] - road[^4]).WithZ( 0 ).Normal;
float LotZ( float x, float y )
{
	var d = V3( x, y, 0 ) - rEnd.WithZ( 0 ); float along = Vector3.Dot( d, rDir ), side = MathF.Abs( Vector3.Dot( d, V3( -rDir.y, rDir.x, 0 ) ) ), crown = .07f * MathF.Max( 0, 1 - side / RH ); if ( along >= 0 ) return PZ0 + crown * Math.Clamp( 1 - along / 4, 0, 1 );
	var k = Across( x, y ); float s = MathF.Abs( k.s ), z = k.c.z; if ( s < RH - .25f ) return z + .07f * (1 - s / RH) - .02f; return MathX.Lerp( z - .004f, PZ0, Math.Clamp( (s - RH) / 3.5f, 0, 1 ) );
}
{
{	// Flared joint between Sable Heights Drive, which climbs across the opening, and the bay road. Both edges are measured on the built roads.
	bld = "Road joint"; styles["flare"] = (Color.White, 0, true); B( "flare" ); const int FLX = 16, FLY = 14; repeat[ASPH] = 4;
	float Hit( float x, float y ) => scene.Trace.Ray( new Vector3( x, y, 75 ) * U, new Vector3( x, y, 50 ) * U ).Run().EndPosition.z / U;
	var ja = new Vector3[FLX + 1]; var jb = new Vector3[FLX + 1];
	for ( int i = 0; i <= FLX; i++ ) { float k = i / (float)FLX, xa = MathX.Lerp( 793.6f, 806.8f, k ), ya = -842.35f - (xa - 800) * .19f - 4.35f, xb = MathX.Lerp( 797.75f, 804.35f, k ), yb = -861.5f; ja[i] = new Vector3( xa, ya, Hit( xa, ya ) + .012f ); jb[i] = new Vector3( xb, yb, Hit( xb, yb ) + .012f ); }
	Vector3 J( int i, int j ) { float t = j / (float)FLY, s = t * t * (3 - 2 * t), side = MathF.Pow( t, .55f ); return new Vector3( MathX.Lerp( ja[i].x, jb[i].x, side ), MathX.Lerp( ja[i].y, jb[i].y, t ), MathX.Lerp( ja[i].z, jb[i].z, t * .6f + s * .4f ) ); }
	for ( int j = 0; j < FLY; j++ ) for ( int i = 0; i < FLX; i++ ) Quad( ASPH, J( i, j + 1 ), J( i + 1, j + 1 ), J( i + 1, j ), J( i, j ) );
	var drop = Vector3.Up * .7f; for ( int j = 0; j < FLY; j++ ) { var p = J( 0, j ); var q = J( 0, j + 1 ); Quad( ASPH, q, p, p - drop, q - drop ); p = J( FLX, j ); q = J( FLX, j + 1 ); Quad( ASPH, p, q, q - drop, p - drop ); }
}
	bld = "Parking lot"; B( "asphalt" ); const int NX = 40, NY = 22; Vector3 G( int i, int j ) { float x = MathX.Lerp( PX0, PX1, i / (float)NX ), y = MathX.Lerp( PY0, PY1, j / (float)NY ); return V3( x, y, LotZ( x, y ) ); } for ( int i = 0; i < NX; i++ ) for ( int j = 0; j < NY; j++ ) Quad( ASPH, G( i, j ), G( i + 1, j ), G( i + 1, j + 1 ), G( i, j + 1 ) );
	void Ln( float xa, float xb, float ya, float yb, string st = "paint" ) { B( st ); int n = Math.Max( 1, (int)MathF.Ceiling( MathF.Max( xb - xa, yb - ya ) / (xb < 876 ? 6f : 1f) ) ); bool lx = xb - xa > yb - ya; for ( int i = 0; i < n; i++ ) { float a = lx ? MathX.Lerp( xa, xb, i / (float)n ) : xa, b = lx ? MathX.Lerp( xa, xb, (i + 1f) / n ) : xb, c = lx ? ya : MathX.Lerp( ya, yb, i / (float)n ), d = lx ? yb : MathX.Lerp( ya, yb, (i + 1f) / n ); float u = st == "paint" ? .02f : .012f; Quad( PLAIN, V3( a, c, LotZ( a, c ) + u ), V3( b, c, LotZ( b, c ) + u ), V3( b, d, LotZ( b, d ) + u ), V3( a, d, LotZ( a, d ) + u ) ); } }
	const float N0 = -1116.3f, N1 = -1111.5f, S0 = -1130.9f, S1 = -1126.1f; void Row( float x, int n, float ya, float yb ) { for ( int i = 0; i <= n; i++ ) Ln( x + i * 2.55f - .065f, x + i * 2.55f + .065f, ya, yb ); }
	Row( 848.3f, 6, N0, N1 ); Row( 868.6f, 4, N0, N1 ); Row( 848.3f, 5, S0, S1 ); Row( 871.6f, 5, S0, S1 );   // 6 + 4 + 5 + 5 = 20 ordinary bays
	const float AX = 861.05f; Ln( AX, AX + 3.6f, S0, S1, "blue" ); Ln( AX - .05f, AX + .05f, S0, S1 ); Ln( AX + 3.55f, AX + 3.65f, S0, S1 ); { // accessible bay with its symbol and a hatched transfer strip
		var o = V3( AX + 1.8f, -1128.4f, 0 ); B( "paint" ); Vector3 K( float u, float v ) => V3( o.x + u, o.y + v, LotZ( o.x + u, o.y + v ) + .024f ); void Bit( float u0, float v0, float u1, float v1, float w ) { var d = new Vector2( u1 - u0, v1 - v0 ).Normal * w / 2; Quad( PLAIN, K( u0 + d.y, v0 - d.x ), K( u1 + d.y, v1 - d.x ), K( u1 - d.y, v1 + d.x ), K( u0 - d.y, v0 + d.x ) ); } for ( int i = 0; i < 14; i++ ) { float t = 2.2f + i * .31f, q = t + .31f; Bit( .52f * MathF.Cos( t ), -.35f + .52f * MathF.Sin( t ), .52f * MathF.Cos( q ), -.35f + .52f * MathF.Sin( q ), .13f ); } Bit( -.1f, .75f, -.05f, -.1f, .16f ); Bit( -.05f, .3f, .4f, .3f, .12f ); Bit( -.05f, -.1f, .45f, -.1f, .14f ); Bit( .45f, -.1f, .7f, -.7f, .14f ); Face( PLAIN, Enumerable.Range( 0, 10 ).Select( i => K( -.12f + .16f * MathF.Cos( i * MathF.Tau / 10 ), 1.02f + .16f * MathF.Sin( i * MathF.Tau / 10 ) ) ).ToArray() ); for ( int i = 0; i < 6; i++ ) Bit( 1.9f, -2.3f + i * .75f, 3f, -1.75f + i * .75f, .12f ); }
	for ( float y = -1125.6f; y < -1116.6f; y += 1f ) Ln( 865.1f, 867.7f, y, y + .5f ); foreach ( var (x, y, w) in new[] { (872f, -1123.4f, 1), (855f, -1119f, -1) } ) { B( "paint" ); Vector3 K( float u, float v ) => V3( x + u * -w, y + v, LotZ( x - u * w, y + v ) + .014f ); Up4( PLAIN, K( -1.4f, -.08f ), K( .4f, -.08f ), K( .4f, .08f ), K( -1.4f, .08f ) ); var t = new[] { K( .35f, -.35f ), K( 1.1f, 0 ), K( .35f, .35f ) }; Face( PLAIN, Vector3.Cross( t[1] - t[0], t[2] - t[0] ).z > 0 ? t : t.Reverse().ToArray() ); }
	// kerbs with dropped openings for the road, the hill path and the beach walk; paved footway along the south edge
	B( "base" ); Lay3( PX0 + .2f, 885.8f, PY0 + .2f, -1131.2f ); void Lay3( float a, float b, float c, float d ) { int n = (int)MathF.Ceiling( (b - a) / 6 ); for ( int i = 0; i < n; i++ ) Top( FLAG, MathX.Lerp( a, b, i / (float)n ), MathX.Lerp( a, b, (i + 1f) / n ), c, d, PZ0 + .02f ); } void Kb( float a, float b, float c, float d, float h = .14f ) { B( "kerb" ); Bx( WALK, a, b, c, d, 12.9f, PZ0 + h ); }
	Kb( PX0 - .1f, 865f, PY1 - .1f, PY1 + .12f ); Kb( 867.8f, PX1 + .1f, PY1 - .1f, PY1 + .12f ); Kb( PX0 - .1f, PX0 + .12f, PY0, PY1 ); Kb( PX0 - .1f, PX1 + .1f, PY0 - .12f, PY0 + .1f ); Kb( PX0 + .1f, 865.1f, -1131.2f, -1131.02f ); Kb( 868f, PX1 - .4f, -1131.2f, -1131.02f ); Kb( PX1 - .1f, PX1 + .12f, -1116.1f + .9f, PY1 ); Kb( PX1 - .1f, PX1 + .12f, -1130.9f, -1125.6f );
	B( "pile" ); for ( float x = PX0; x < PX1; x += 3.05f ) if ( x < 871 || x > 879 ) Bx( WOODA, x - .08f, x + .08f, PY0 - .5f, PY0 - .34f, 12.9f, PZ0 + .75f ); for ( float y = PY0; y < PY1 + 1; y += 3.05f ) Bx( WOODA, PX0 - .5f, PX0 - .34f, y - .08f, y + .08f, 12.9f, PZ0 + .75f );
	void Car2( float x, float y, float yaw, Color t, string id ) { Put( id, V3( x, y, PZ0 + .01f ), yaw, root, 1, null, false, t ); var g = new GameObject( true, "Car collision" ); g.Parent = root; g.WorldPosition = V3( x, y, PZ0 + .7f ) * U; g.WorldRotation = Rotation.FromYaw( yaw ); g.Tags.Add( "world" ); var bc = g.Components.Create<BoxCollider>(); bc.Scale = new Vector3( 4.7f, 1.7f, 1.35f ) * U; bc.Static = true; } Car2( 883.0f, -1128.5f, 90, new Color( .07f, .1f, .13f ), "vista_car" ); Car2( 877.95f, -1128.6f, -90, new Color( .55f, .53f, .47f ), "vista_car" ); Car2( 877.5f, -1114f, 90, new Color( .2f, .27f, .24f ), "vista_pickup" );   // nearest the walk to the club
		int ln = 0; foreach ( var (x, y, sy) in new[] { (880.6f, -1110.6f, -1f), (856f, -1110.6f, -1f), (858f, -1133.4f, 1f), (879.4f, -1133.4f, 1f) } ) { Kit( ln % 2 == 0 ? "light_post_timber" : "light_post_timber:black", x, y, PZ0, sy < 0 ? 0 : 180 ); if ( ln++ != 1 ) LampAt( x, y + sy * .7f, PZ0 + 2.7f, 12, 1.3f ); }
	{ const float x = 887.2f, y = -1112.6f; Kit( "sign_timber_wide", x, y, PZ0, 90 ); var f = FrS( 'E', x + .04f, y - 1.3f, y + 1.3f ); Text( "SABLE BAY PARKING", At( f, 1.3f, .075f, PZ0 + 2.17f ), f.n, .17f, new Color( .95f, .92f, .84f ), "Poppins" ); Text( "RESIDENTS AND GUESTS", At( f, 1.3f, .075f, PZ0 + 1.85f ), f.n, .1f, new Color( .95f, .92f, .84f ), "Poppins" ); Text( "BEACH AND CLUB ON FOOT", At( f, 1.3f, .075f, PZ0 + 1.5f ), f.n, .1f, new Color( .95f, .80f, .5f ), "Poppins" ); }
	// planting beds behind the north and west kerbs, timber at the back
	void Bed( float a, float b, float c, float d ) { B( "soil" ); int nx = Math.Max( 1, (int)((b - a) / 2) ), ny = Math.Max( 1, (int)((d - c) / 1.6f) ); Vector3 E( int i, int j ) { float x = MathX.Lerp( a, b, i / (float)nx ), y = MathX.Lerp( c, d, j / (float)ny ); return V3( x, y, Ground( x, y ) + .06f + .05f * N2( i, j ) ); } for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) Up4( DIRT, E( i, j ), E( i + 1, j ), E( i + 1, j + 1 ), E( i, j + 1 ) ); }
	void Sleeper( float xa, float ya, float xb, float yb ) { int n = Math.Max( 1, (int)((V3( xb, yb, 0 ) - V3( xa, ya, 0 )).Length / 2.4f) ); B( "cedar" ); for ( int i = 0; i < n; i++ ) { var p = Vector3.Lerp( V3( xa, ya, 0 ), V3( xb, yb, 0 ), i / (float)n ); var q = Vector3.Lerp( V3( xa, ya, 0 ), V3( xb, yb, 0 ), (i + .98f) / n ); Bar( WOODA, p.WithZ( Ground( p.x, p.y ) + .05f ), q.WithZ( Ground( q.x, q.y ) + .05f ), .16f, .3f ); } }
	Bed( 846.4f, 864.4f, PY1 + .1f, -1109.2f ); Bed( 868.4f, 885.4f, PY1 + .1f, -1109.2f ); Sleeper( 846.4f, -1109.15f, 864.4f, -1109.15f ); Sleeper( 868.4f, -1109.15f, 885.4f, -1109.15f ); foreach ( var (x, y, g, k) in new[] { (849f, -1110.1f, "b b", 1), (854.6f, -1110f, "b 1", 2), (861.6f, -1110.1f, "p b 2", 3), (870.6f, -1110f, "p b 1", 4), (876.4f, -1110.1f, "b 3", 5), (883.2f, -1110f, "b b", 6) } ) Grove( x, y, .75f, g, k, .85f ); foreach ( var (x, y, k) in new[] { (843.9f, -1115f, 7), (843.6f, -1126f, 8) } ) Grove( x, y, 1f, "b", k );
	// blown sand: banked against the seaward kerb and the corners, with thin tongues over footway and bays
	bld = "Lot sand"; Bank( 872.2f, -1132.95f, 846.4f, -1132.95f, PZ0 + .22f, 1.9f, 4 ); Bank( 846.05f, -1132.6f, 846.05f, -1113f, PZ0 + .16f, 1.5f, 7 ); Lap( 872.2f, -1132.95f, 846.4f, -1132.95f, 4, (-.04f, PZ0 + .16f), (.24f, PZ0 + .152f), (1.15f, PZ0 + .026f) ); Lap( 846.05f, -1132.6f, 846.05f, -1113f, 7, (-.04f, PZ0 + .16f), (.26f, PZ0 + .152f), (1.3f, PZ0 + .007f) ); Bank( 885.95f, -1125.7f, 885.95f, -1130.8f, PZ0 + .1f, 1.2f, 9 );
	// where path, lot and boardwalk meet: map, bin, bike rack
		Kit( "sign_map_timber", 881.3f, -1133.2f, PZ0, 180 ); Text( "SABLE BAY   YOU ARE HERE", V3( 881.3f, -1133.14f, PZ0 + 1.88f ), V3( 0, 1, 0 ), .05f, new Color( .95f, .92f, .84f ), "Poppins" ); Kit( "bin_slatted:grey", 883.9f, -1133.3f, PZ0 + .02f, 180 );
		bld = "Beach corner"; B( "base" ); Bx( FLAG, 871.4f, 878.6f, -1134.9f, -1132.7f, 12.9f, PZ0 + .02f ); Bank( 878.7f, -1134.95f, 871.3f, -1134.95f, PZ0 + .08f, 1.3f, 23 ); Kit( "rack_hoops", 873.3f, -1133.85f, PZ0 + .02f, 0 ); Kit( "rack_hoops", 876.5f, -1133.85f, PZ0 + .02f, 0 ); Kit( "bike_basket", 872.72f, -1133.85f, PZ0 + .02f, 4 ); Kit( "bike_basket:sage", 873.95f, -1133.8f, PZ0 + .02f, 183 ); Kit( "bicycle_cruiser:foam", 876.55f, -1133.9f, PZ0 + .02f, -3 );
		Fence( 848.2f, -1135.6f, 869.8f, -1136.4f, "oowo_owoo" );   // keeps feet off the dune grass between the lot and the sea
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 4. The Cove Club: drawn at its own origin, then moved into the dune hollow =================
void Moved( Action build, Vector3 d )
{
	var was = buckets.ToDictionary( q => q.Key, q => q.Value.Count ); var old = new HashSet<GameObject>( root.GetAllObjects( true ) ); build(); foreach ( var (key, l) in buckets ) for ( int i = was.GetValueOrDefault( key ); i < l.Count; i++ ) l[i] = (l[i].Item1, l[i].Item2.Select( q => q + d ).ToArray(), l[i].Item3);
	foreach ( var g in root.GetAllObjects( true ).Where( g => !old.Contains( g ) && old.Contains( g.Parent ) ).ToArray() ) g.WorldPosition += d * U;
}
const float CX0 = 905, CX1 = 919, CY0 = -1075f, CY1 = -1065f, CF = 10f, CC = CF + 3.15f, C2F = CF + 3.5f, C2C = CF + 6.5f; const float NX0 = 913, NX1 = 927, NY0 = -1149, NY1 = -1139; float hz = MaxG( NX0 - 1.8f, NX1 + 1.2f, NY0 - 2.6f, NY1 + 1.5f ) + .05f, tz = MathF.Min( hz - .16f, MaxG( NX0 - 1.2f, NX1 + 3.4f, NY0 - 7.6f, NY0 - 2.6f ) + .3f );
void ClubShell()
{
	fr_ = "black"; tr_ = null; dt_ = walnut; const float T = .3f; bld = "Club house"; Ex( 'S', CY0, CX0, CX1, CF - .1f, CF + 3.3f, STONE, "lime", PLB, "linen", T, O( 's', CX0 + .5f, CX0 + 6.7f, CF, CF + 2.8f, 1 ), O( 's', CX0 + 7.3f, CX1 - .5f, CF, CF + 2.8f, 1 ) ); Ex( 'W', CX0, CY0, CY1, CF - .1f, CF + 3.3f, STONE, "lime", PLB, "linen", T, O( 'g', CY0 + .6f, CY0 + 4.6f, CF, CF + 2.8f, 2 ) ); Ex( 'E', CX1, CY0, CY1, CF - .1f, CF + 3.3f, STONE, "lime", PLB, "linen", T, O( 'g', CY0 + .6f, CY0 + 4f, CF, CF + 2.8f, 2 ), O( 'd', CY0 + 5.4f, CY0 + 5.4f, CF ) ); Ex( 'N', CY1, CX0, CX1, CF - .1f, CF + 3.3f, STONE, "lime", PLB, "linen", T, O( 'w', CX0 + 8.6f, CX0 + 9.8f, CF + 1.9f, CF + 2.6f, 2 ), O( 'd', CX0 + 7.25f, CX0 + 7.25f, CF ), O( 'w', CX1 - 2.6f, CX1 - 1.6f, CF + 1.9f, CF + 2.6f, 1, FROST ) );
	Pt( 'E', CX1 - 3.2f, CY1 - 3.1f, CY1 - T, CF - .1f, CC, PLB, "linen", WHITETILE, "base" ); Pt( 'N', CY1 - 3.1f, CX1 - 3.28f, CX1 - T, CF - .1f, CC, PLB, "linen", WHITETILE, "base", O( 'd', CX1 - 2f, CX1 - 2f, CF, 0, 1, "wooden_door_01d" ) );
	const float hx0 = CX0 + .3f, hy0 = CY1 - 2f; float hx1 = CX0 + 6.45f; B( "render" ); Top( TERRAZZO, CX0 + .1f, CX1 - .1f, CY0 + .02f, CY1 - .1f, CF ); B( "base" ); Top( WHITETILE, CX1 - 3.12f, CX1 - T, CY1 - 3.02f, CY1 - T, CF + .01f ); B( "linen" ); Holed( ( a, b, c, d ) => Under( PLB, a, b, c, d, CC ), CX0 + .1f, CX1 - .1f, CY0 + .1f, CY1 - .1f, hx0, hx1, hy0, CY1 - .3f );
	Flight( Fr( CX0 + 1.5f, hy0 + .04f, -1, 0 ) with { Item1 = V3( CX0 + 1.5f, CY1 - .3f, 0 ) }, 0, 1.64f, CF, 20, .175f, .26f, BOARDS, "base" ); Rail( V3( CX0 + 1.7f, hy0 + .1f, CF + .2f ), V3( CX0 + 6.2f, hy0 + .1f, C2F - .1f ), .95f, .25f ); Lip( hx0, hx1, hy0, CY1 - .3f, CC, C2F, "linen" ); GR( V3( hx0, hy0 - .04f, C2F ), V3( hx1, hy0 - .04f, C2F ) ); GR( V3( hx0 + .04f, CY1 - .32f, C2F ), V3( hx0 + .04f, hy0, C2F ) );
	bld = "Club upper"; const float UX = CX0 + 9.4f; Ex( 'S', CY0, CX0 - .9f, UX, CF + 3.15f, C2C + .25f, PLB, "render", PLB, "linen", T, O( 's', CX0 + .1f, UX - .8f, C2F, C2F + 2.7f, 2 ) ); Ex( 'W', CX0 - .9f, CY0, CY1, CF + 3.15f, C2C + .25f, PLB, "render", PLB, "linen", T, O( 'g', CY0 + 1, CY0 + 6, C2F, C2F + 2.7f, 3 ) ); Ex( 'N', CY1, CX0 - .9f, UX, CF + 3.15f, C2C + .25f, PLB, "render", PLB, "linen", T, O( 'w', CX0 + .2f, CX0 + 3.4f, C2F + .9f, C2F + 2.5f, 3 ), O( 'w', CX0 + 6.4f, CX0 + 8.6f, C2F + .9f, C2F + 2.5f, 2 ) ); Ex( 'E', UX, CY0, CY1, CF + 3.15f, C2C + .25f, PLB, "render", PLB, "linen", T, O( 'd', CY0 + 2f, CY0 + 2f, C2F ), O( 'g', CY0 + 3.4f, CY0 + 7.4f, C2F, C2F + 2.7f, 2 ) );
	B( "oak" ); Under( WOODA, CX0 - .9f, CX0, CY0, CY1, CF + 3.15f ); B( "base" ); Holed( ( a, b, c, d ) => Top( BOARDS, a, b, c, d, C2F ), CX0 - .8f, UX - .1f, CY0 + .1f, CY1 - .1f, hx0, hx1, hy0, CY1 - .3f ); B( "linen" ); Under( PLB, CX0 - .8f, UX - .1f, CY0 + .1f, CY1 - .1f, C2C ); B( "render" ); Bx( PLB, CX0 - 1.9f, UX + .8f, CY0 - 1.7f, CY1 + .5f, C2C + .25f, C2C + .5f ); B( "oak" ); Under( WOODA, CX0 - 1.88f, UX + .78f, CY0 - 1.68f, CY0, C2C + .245f ); B( "alu" ); Bx( METAL, CX0 - 1.95f, UX + .85f, CY0 - 1.75f, CY1 + .55f, C2C + .5f, C2C + .56f );
	B( "render" ); Bx( PLB, UX, CX1 + .15f, CY0 - .15f, CY1 + .15f, CF + 3.15f, C2F - .02f ); Bx( PLB, CX0 - .9f, UX, CY0 - 1.3f, CY0, CF + 3.15f, C2F - .02f ); B( "deck" ); Top( OLDBOARDS, UX, CX1 + .1f, CY0 - .1f, CY1 + .1f, C2F ); Top( OLDBOARDS, CX0 - .9f, UX, CY0 - 1.3f, CY0 + .02f, C2F ); GR( V3( UX, CY0 - .1f, C2F ), V3( CX1 + .05f, CY0 - .1f, C2F ) ); GR( V3( CX1 + .05f, CY0 - .1f, C2F ), V3( CX1 + .05f, CY1 + .1f, C2F ) ); GR( V3( CX1 + .05f, CY1 + .1f, C2F ), V3( UX, CY1 + .1f, C2F ) ); GR( V3( CX0 - .85f, CY0 - 1.24f, C2F ), V3( UX, CY0 - 1.24f, C2F ) ); GR( V3( CX0 - .85f, CY0, C2F ), V3( CX0 - .85f, CY0 - 1.24f, C2F ) ); GR( V3( UX - .02f, CY0 - 1.24f, C2F ), V3( UX - .02f, CY0 - .1f, C2F ) );

	bld = "Club interior"; { var f = FrS( 'W', CX0 + 8.3f, CY1 - 3.7f, CY1 - .8f ); B( "teak" ); OB( f, WOODA, 0, 2.9f, -.6f, 0, CF, CF + 1.02f ); for ( int i = 0; i < 5; i++ ) OF( f, WOODA, .06f + i * .57f, .53f + i * .57f, 0, .025f, CF + .15f, CF + .92f ); B( "marbleflat" ); OB( f, TERRAZZO, -.06f, 2.96f, -.68f, .14f, CF + 1.02f, CF + 1.08f ); var w = FrS( 'W', CX1 - 3.28f, CY1 - 3.05f, CY1 - .35f ); B( "walnut" ); OB( w, WOODA, 0, 2.7f, 0, .45f, CF, CF + .92f ); foreach ( float z in new[] { 1.35f, 1.8f, 2.25f } ) OB( w, WOODA, 0, 2.7f, 0, .26f, CF + z, CF + z + .035f ); foreach ( var (sa, sz, v) in new[] { (.7f, 0, ""), (2f, 0, ":dark"), (.75f, 1, ":dark"), (1.95f, 1, ""), (1.35f, 2, "") } ) { var c = At( w, sa, .13f, CF + 1.385f + sz * .45f ); Kit( "bottles_bar_row" + v, c.x, c.y, c.z, -90 ); } Put( TILL, At( f, 2.5f, -.35f, CF + 1.08f ), 0, root, .9f ); foreach ( float a in new[] { 1.8f, 2.55f } ) { var c = At( f, a, .34f, CF ); Kit( "stool_bar_timber", c.x, c.y, CF, a * 30 ); HangAny( "light_rattan", V3( c.x - .1f, c.y, CC ), 1f, root ); } }
		Kit( "sofa_teak_low", 907.2f, -1069.25f, CF + .012f, 0 ); Kit( "chair_rope_round", 906.1f, -1071.9f, CF + .012f, 70 ); Kit( "chair_rope_round:white", 908.7f, -1071.7f, CF + .012f, -62 ); Kit( "table_teak_low:dark", 907.4f, -1071f, CF + .012f, 3 ); Kit( "rug_border:sand", 907.4f, -1070.9f, CF, 0, 1, false ); Put( WC, V3( CX1 - .85f, CY1 - .85f, CF + .01f ), 180, root ); Put( SINK, V3( CX1 - 3.12f, CY1 - 1f, CF + .01f ), 0, root );
		Kit( "table_teak_round", 916.6f, -1072.6f, CF, 20 ); Kit( "chair_teak_dining", 916.1f, -1071.75f, CF, 28 ); Kit( "chair_teak_dining", 917.2f, -1073.4f, CF, 214 );
	Dl( CC, 907, -1072, 911, -1072, 915, -1072, 911, -1069, 917.3f, -1066.6f ); Dl( C2C, 906.4f, -1072, 911.6f, -1072, 906.4f, -1068.4f, 911.6f, -1068.4f ); LampAt( 909.4f, -1071.4f, CF + 2.5f, 8, 1.7f, soft ); LampAt( 914.6f, -1068.8f, CF + 2.5f, 6, 1.3f ); LampAt( 909.4f, -1070.6f, C2F + 2.3f, 8.5f, 1.7f, soft ); LampAt( 912, -1078.4f, CF + 2.6f, 8.5f, 1.1f );
	Text( "THE COVE CLUB", V3( 909.6f, CY0 - 1.32f, CF + 3.31f ), V3( 0, -1, 0 ), .2f, new Color( .12f, .16f, .2f ), "Georgia" );

}
Moved( ClubShell, V3( NX0 - CX0, NY0 - CY0, hz - CF ) );
{	// low decks on short posts: house deck, and a lower terrace a step or two down to the sand
		bld = "Club deck"; void Hem( char s, float e, float f, float g, float z ) { B( "pile" ); int n = Math.Max( 1, (int)MathF.Round( (g - f) / 2.4f ) ); for ( int i = 0; i < n; i++ ) { float a = MathX.Lerp( f, g, i / (float)n ), b = MathX.Lerp( f, g, (i + 1f) / n ); bool ax = s is 'N' or 'S'; float lo = MathF.Min( Ground( ax ? a : e, ax ? e : a ), Ground( ax ? b : e, ax ? e : b ) ) - .35f; OB( FrS( s, e, a, b ), WOODA, 0, b - a, -.08f, 0, lo, z - .036f ); } }
		void Deck( float a, float b, float c, float d, float z, bool hole = false ) { if ( hole ) Holed( ( p, q, r, s ) => Boards( p, q, r, s, z, q - p > 3 ), a, b, c, d, NX0 + .1f, NX1 - .1f, NY0 + .1f, NY1 - .1f ); else Boards( a, b, c, d, z ); Hem( 'S', c, a, b, z ); Hem( 'N', d, a, b, z ); Hem( 'W', a, c, d, z ); Hem( 'E', b, c, d, z ); }
	Deck( NX0 - 2f, NX1 + 1.2f, NY0 - 2.6f, NY1 + 1.5f, hz - .02f, true ); Deck( NX0 - 2f, NX1 + 3.4f, NY0 - 7.6f, NY0 - 2.6f, tz ); Deck( 916.4f, 924.4f, NY1 + 1.5f, NY1 + 4.3f, hz - .02f ); Deck( NX1 + 1.2f, 932.2f, NY0 - 2.6f, -1145.7f, hz - .02f ); B( "lime" ); foreach ( var (s, e, f, g) in new[] { ('S', NY0, NX0, NX1), ('N', NY1, NX0, NX1), ('W', NX0, NY0, NY1), ('E', NX1, NY0, NY1) } ) FV( FrS( s, e, f, g ), STONE, 0, g - f, .01f, 9.5f, hz );
	{ float gs = Ground( 921, NY0 - 8.2f ); float st = (gs + tz) / 2; Boards( NX0 + 3f, NX1 - 2f, NY0 - 8.05f, NY0 - 7.6f, st ); Hem( 'S', NY0 - 8.05f, NX0 + 3f, NX1 - 2f, st ); Hem( 'W', NX0 + 3f, NY0 - 8.05f, NY0 - 7.6f, st ); Hem( 'E', NX1 - 2f, NY0 - 8.05f, NY0 - 7.6f, st ); }
	if ( hz - tz > .3f ) { float st = (hz + tz) / 2; Boards( NX0 - 2f, NX1 + 1.2f, NY0 - 3.05f, NY0 - 2.6f, st ); Hem( 'S', NY0 - 3.05f, NX0 - 2f, NX1 + 1.2f, st ); }
		// one long table, one small one, and a quiet corner to sit low; doors (x 916.6, 923.4) and the ways to the sand stay free
		Kit( "table_teak_dining", 920.1f, -1153.7f, tz, 0 ); foreach ( var (x, y, w) in new[] { (919.65f, -1152.95f, 3f), (920.55f, -1152.85f, -9f), (919.7f, -1154.5f, 176f), (920.5f, -1154.62f, 196f), (918.85f, -1153.7f, 88f), (921.35f, -1153.65f, -90f) } ) Kit( "chair_teak_dining", x, y, tz, w );
		Kit( "table_teak_round:silver", 913.9f, -1153f, tz, 12 ); Kit( "chair_teak_dining:silver", 914.65f, -1152.7f, tz, -70 ); Kit( "chair_teak_dining:silver", 913.5f, -1153.85f, tz, 158 ); Kit( "parasol_square_timber:sand", 912.75f, -1152.7f, tz, 4 );
		Kit( "sofa_teak_low", 926.9f, -1152.25f, tz, 0 ); Kit( "table_teak_low", 926.8f, -1153.5f, tz, 2 ); Kit( "chair_rope_round", 925.1f, -1153.5f, tz, 78 ); Kit( "chair_rope_round:foam", 928.5f, -1153.75f, tz, -72 ); Kit( "parasol_square_timber", 929.2f, -1152.5f, tz, 0 ); Kit( "lantern_teak", 925.4f, -1152.1f, tz, 20 ); Kit( "lantern_teak:silver", 925.75f, -1152.25f, tz, 50, .8f );
		foreach ( var (x, y, v) in new[] { (927.35f, NY0 - .75f, ":sand"), (923.55f, NY1 + .75f, "") } ) { Kit( "planter_bowl" + v, x, y, hz - .02f, 0 ); Put( "pine_bush_regular_a", V3( x, y, hz + .4f ), x * 61 % 360, root, .5f, null, false ); }
	// landward front: cedar slats, pergola porch with the name, bench
	bld = "Club front"; { var f = FrS( 'N', NY1, NX0, NX1 ); B( "cedar" ); for ( float a = .06f; a < 14; a += .17f ) { float x = NX1 - a; if ( x > 919.2f && x < 921.4f || x > 921.45f && x < 922.95f || x > 924.2f && x < 925.6f ) continue; OF( f, WOODA, a - .06f, a + .06f, 0, .045f, hz, hz + 3.08f ); } foreach ( float z in new[] { hz + 2.75f, hz + 1.72f } ) foreach ( var (xa, xb) in new[] { (921.42f, 922.98f), (924.17f, 925.63f) } ) OF( f, WOODA, NX1 - xb, NX1 - xa, 0, .06f, z, z + .12f ); OF( f, WOODA, 5.9f, 7.7f, 0, .07f, hz + 2.9f, hz + 3.05f ); }
	{ const float xa = 916.7f, xb = 924.1f; float yb = NY1 + 4.05f, zt = hz + 2.75f; B( "cedar" ); foreach ( float x in new[] { xa, 920.4f - 1.5f, 920.4f + 1.5f, xb } ) Bx( WOODA, x - .08f, x + .08f, yb - .08f, yb + .08f, hz - .02f, zt ); Bx( WOODA, xa - .35f, xb + .35f, yb - .06f, yb + .06f, zt, zt + .26f ); for ( float x = xa; x <= xb + .01f; x += .62f ) Bx( WOODA, x - .035f, x + .035f, NY1 + .05f, yb + .45f, zt + .26f, zt + .42f ); Text( "THE COVE CLUB", V3( 920.4f, yb + .075f, zt + .125f ), V3( 0, 1, 0 ), .16f, new Color( .95f, .92f, .84f ), "Georgia" ); Kit( "bench_timber_heavy", 914.6f, NY1 + .42f, hz - .02f, 0 ); Kit( "basket_towels:foam", 916.05f, NY1 + .4f, hz - .02f, 15 ); }
	// service side: concrete yard behind a cedar screen, bins, meter box, outdoor unit; the same screen carries the beach showers on its south face
	bld = "Club service"; { float g = hz - .03f; B( "conc" ); Bx( CONCR, NX1 + 1.2f, 932.2f, -1145.7f, NY1 + 1.5f, 10.6f, g ); void Fence2( char s, float c, float a, float b ) { var f = FrS( s, c, a, b ); float L = b - a; B( "cedar" ); for ( float q = .09f; q < L; q += .16f ) OB( f, WOODA, q - .07f, MathF.Min( q + .07f, L ), -.02f, .02f, g + .06f, g + 1.95f ); foreach ( float z in new[] { .3f, 1.6f } ) OB( f, WOODA, 0, L, -.07f, -.02f, g + z, g + z + .09f ); for ( float q = .06f; q < L + .1f; q += MathF.Max( 1.6f, (L - .12f) / 2 ) ) OB( f, WOODA, q - .06f, q + .06f, -.11f, .01f, g - .4f, g + 2f ); }
		Fence2( 'N', NY1 + 1.45f, 929.7f, 932.2f ); Fence2( 'E', 932.15f, -1145.7f, NY1 + 1.5f ); Fence2( 'S', -1145.7f, 928.4f, 932.2f ); Kit( "bin_hooded", 931.7f, -1139.1f, g, -90 ); Kit( "bin_hooded:navy", 931.7f, -1139.8f, g, -90 );
		var w = FrS( 'E', NX1, NY0, NY1 ); B( "alu" ); OF( w, METAL, 8.7f, 9.25f, 0, .2f, hz + 1.05f, hz + 1.85f ); Tube( METAL, At( w, 8.97f, .08f, hz ), At( w, 8.97f, .08f, hz + 1.05f ), .03f, -1, 6, false ); B( "white" ); OB( w, PLAIN, 7.2f, 8.1f, .12f, .5f, hz + .25f, hz + .95f ); B( "black" ); Tube( METAL, At( w, 7.55f, .5f, hz + .6f ), At( w, 7.55f, .51f, hz + .6f ), .25f, -1, 14 ); B( "conc" ); OB( w, CONCR, 7.1f, 8.2f, .05f, .55f, hz - .04f, hz + .24f );
			Kit( "shower_teak", 929.55f, -1146.38f, hz - .02f, 0 ); Kit( "shower_teak:silver", 931.05f, -1146.38f, hz - .02f, 0 ); Kit( "bench_timber_heavy:silver", 931.85f, -1149.3f, hz - .02f, 90 ); Kit( "basket_towels", 931.85f, -1148f, hz - .02f, 80 ); }

		// sand and dune grass against base and deck; Bank slopes away to the left of its line, Lap runs in to the right
		bld = "Club sand"; Bank( 910.9f, NY1 + 1.55f, 916.3f, NY1 + 1.55f, hz + .06f, 2.4f, 11 ); Bank( 910.95f, NY0 - 7.4f, 910.95f, NY1 + 1.6f, hz - .1f, 1.7f, 12 ); Bank( 924.5f, NY1 + 1.55f, 932.1f, NY1 + 1.55f, hz, 2.2f, 13 ); Bank( 932.25f, NY1 + 1.5f, 932.25f, NY0 - 2.4f, hz + .02f, 1.8f, 14 );
		Bank( 915.9f, NY0 - 7.65f, 911f, NY0 - 7.65f, tz + .05f, 1.8f, 15 ); Bank( 930.4f, NY0 - 7.65f, 925.1f, NY0 - 7.65f, tz + .05f, 1.9f, 16 ); Bank( 925f, NY0 - 8.1f, 916f, NY0 - 8.1f, (Ground( 921, NY0 - 8.2f ) + tz) / 2 + .04f, 1.5f, 17 );
		Lap( 911f, NY1 + 1.5f, 916.3f, NY1 + 1.5f, 11, (-.05f, hz + .004f), (.5f, hz - .014f) ); Lap( 911f, NY0 - 7.5f, 911f, NY0 - 2.7f, 12, (-.05f, tz + .012f), (.6f, tz + .005f) ); Lap( 911f, NY0 - 2.5f, 911f, NY1 + 1.5f, 18, (-.05f, hz + .002f), (.55f, hz - .014f) ); Lap( 924.6f, NY1 + 1.5f, 929.6f, NY1 + 1.5f, 13, (-.05f, hz + .002f), (.5f, hz - .014f) ); Lap( 915.6f, NY0 - 7.6f, 911f, NY0 - 7.6f, 15, (-.05f, tz + .012f), (.7f, tz + .005f) ); Lap( 930.3f, NY0 - 7.6f, 925f, NY0 - 7.6f, 19, (-.05f, tz + .012f), (.6f, tz + .005f) );
	foreach ( var (x, y, r, g, k) in new[] { (913.2f, NY1 + 3f, .95f, "b b 1", 31), (910f, -1141.4f, .8f, "b", 32), (909.6f, -1148f, .8f, "", 33), (926.9f, NY1 + 3f, .95f, "b 1", 34), (933.4f, -1142f, .8f, "b", 35), (931.5f, -1152.5f, .9f, "b b", 36) } ) if ( g != "" ) Grove( x, y, r, g, k );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 5. Boardwalks: lot to club through the dunes, club to jetty across the sand =================
var decks = new List<Vector2>(); void Walkway( string name, (float x, float y)[] c, float? z0, float? z1, float hw )
{
	var p = new List<Vector2>(); for ( int i = 0; i + 1 < c.Length; i++ ) { Vector2 C( int k ) { k = Math.Clamp( k, 0, c.Length - 1 ); return new Vector2( c[k].x, c[k].y ); } var (a, b, d, e) = (C( i - 1 ), C( i ), C( i + 1 ), C( i + 2 )); int n = Math.Max( 2, (int)((d - b).Length / 1.6f) ); for ( int k = 0; k < n; k++ ) { float t = k / (float)n; p.Add( (b * 2 + (d - a) * t + (a * 2 - b * 5 + d * 4 - e) * t * t + (b * 3 - a - d * 3 + e) * t * t * t) * .5f ); } } p.Add( new Vector2( c[^1].x, c[^1].y ) ); decks.AddRange( p );
	float Gm( int i ) { float g = -99; foreach ( float u in new[] { -hw, 0, hw } ) foreach ( float v in new[] { -hw, 0, hw } ) g = MathF.Max( g, Ground( p[i].x + u, p[i].y + v ) ); return g + .055f; } var z = Enumerable.Range( 0, p.Count ).Select( Gm ).ToArray(); if ( z0 is float s0 ) z[0] = s0; if ( z1 is float s1 ) z[^1] = s1; for ( int it = 0; it < 24; it++ ) { var q = z.ToArray(); for ( int i = 1; i + 1 < z.Length; i++ ) q[i] = MathF.Max( Gm( i ), (z[i - 1] + 2 * z[i] + z[i + 1]) / 4 ); z = q; }
		bld = name; void Run( int e, int d ) { for ( int k = 0; k < 3 && k < z.Length; k++ ) z[e + d * k] = MathX.Lerp( Ground( p[e + d * k].x, p[e + d * k].y ) + .012f, z[e + d * k], k / 3f ); } if ( z0 is null ) Run( 0, 1 ); if ( z1 is null ) Run( z.Length - 1, -1 );   // a free end runs out level with the sand
		var q3 = p.Select( ( q, i ) => V3( q.x, q.y, z[i] ) ).ToArray(); Strip( q3.Select( q => q - Vector3.Up * .028f ).ToArray(), hw - .03f, PLAIN, "under", .5f ); Across2( q3, hw ); Drifts( q3, hw, name.Length + c.Length );
}
const float JX = 960f, JW = 1.35f, JY0 = -1181, JY1 = -1238, JZ = 9.5f; Walkway( "Dune boardwalk", new[] { (885.7f, -1132f), (889.4f, -1132f), (895f, -1130.4f), (901.6f, -1129.8f), (908f, -1131.2f), (913f, -1134f), (916.45f, -1136f) }, PZ0 + .02f, hz - .025f, 1.1f ); Walkway( "Beach boardwalk", new[] { (930.3f, -1154.8f), (936.4f, -1157f), (943f, -1163.6f), (951.4f, -1168f), (957.6f, -1174f), (960f, -1181.1f) }, tz - .01f, JZ - .005f, 1.1f );
Walkway( "Beach boardwalk", new[] { (911.2f, -1154.6f), (906f, -1156.8f), (900.6f, -1160.2f), (896f, -1164.4f) }, tz - .01f, null, .6f ); Walkway( "Beach boardwalk", new[] { (952.4f, -1167.8f), (959f, -1165.6f), (966f, -1165.4f), (972.4f, -1166.6f) }, Ground( 952.4f, -1167.8f ) + .06f, null, .6f ); Walkway( "Beach boardwalk", new[] { (941.6f, -1161.6f), (943f, -1158.6f), (944.6f, -1156.6f) }, Ground( 941.6f, -1161.6f ) + .06f, null, .6f );
Fence( 890.4f, -1128.4f, 901.4f, -1127.6f, "owoo" ); Fence( 902.6f, -1127.8f, 911f, -1130.8f, "oww" ); Fence( 933.6f, -1151.4f, 941.6f, -1149f, "owo" ); Fence( 948.4f, -1148.4f, 964f, -1150.6f, "oo_owo" );   // along the walk and behind the fire bowl
cancellationToken.ThrowIfCancellationRequested();

// ================= 6. Jetty and boats =================
{
	bld = "Jetty"; Boards( JX - JW, JX + JW, JY1, JY0, JZ ); Boards( JX - 7.5f, JX + 7.5f, JY1 - 3.4f, JY1, JZ, false ); B( "under" ); Under( PLAIN, JX - JW, JX + JW, JY1, JY0, JZ - .06f ); Under( PLAIN, JX - 7.5f, JX + 7.5f, JY1 - 3.4f, JY1, JZ - .06f ); B( "pile" ); foreach ( float x in new[] { JX - JW + .1f, JX + JW - .1f } ) { Bx( WOODA, x - .1f, x + .1f, JY1, JY0, JZ - .38f, JZ - .08f ); Bx( WOODA, x - .07f, x + .07f, JY1, JY0 - 1.2f, JZ, JZ + .09f ); } foreach ( float y in new[] { JY1 - .15f, JY1 - 3.25f } ) Bx( WOODA, JX - 7.5f, JX + 7.5f, y - .1f, y + .1f, JZ - .38f, JZ - .08f ); Bx( WOODA, JX - 7.5f, JX + 7.5f, JY1 - 3.4f, JY1 - 3.26f, JZ, JZ + .09f );
	void Pile( float x, float y, float up ) { B( "pile" ); Tube( WOODA, V3( x, y, Ground( x, y ) - 1 ), V3( x, y, JZ + up ), .15f, -1, 9 ); } int pn = 0; for ( float y = JY0 - 2f; y > JY1; y -= 4.6f ) foreach ( int s in new[] { -1, 1 } ) Pile( JX + s * (JW + .14f), y, (pn++ / 2 + (s > 0 ? 1 : 0)) % 3 == 0 ? .7f : -.1f ); foreach ( float x in new[] { -7.6f, -3.8f, 3.8f, 7.6f } ) foreach ( float y in new[] { JY1 + .1f, JY1 - 3.5f } ) Pile( JX + x, y, -.1f );
	Kit( "boat_cabin_cruiser", JX - .7f, JY1 - 5.35f, 7.48f, 90 ); Kit( "boat_launch_varnished", JX - 2.85f, JY1 + 5.9f, 7.64f, 181 ); Kit( "boat_rowing_clinker:varnished", JX + 2.5f, JY1 + 4.4f, 7.8f, 177 );
	foreach ( var (x, y, w, v) in new[] { (JX - 3.8f, JY1 - 3.05f, 200f, ""), (JX + 3.3f, JY1 - 3.05f, 150f, ":dark"), (JX - 1.1f, JY1 + 7.6f, 90f, ""), (JX + 1.1f, JY1 + 3.4f, -90f, ":dark") } ) Kit( "post_mooring" + v, x, y, JZ, w );
	bld = "Jetty"; void Rope( Vector3 a, Vector3 b ) { B( "cord" ); for ( int i = 0; i < 5; i++ ) { Vector3 Q( int k ) { float t = k / 5f; return Vector3.Lerp( a, b, t ) - Vector3.Up * .9f * t * (1 - t); } Bar( METAL, Q( i ), Q( i + 1 ), .025f, .025f ); } } foreach ( var (a, b) in new[] { (V3( JX - 3.8f, JY1 - 3.05f, JZ + .6f ), V3( JX - 4.7f, JY1 - 4.3f, 8.95f )), (V3( JX + 3.3f, JY1 - 3.05f, JZ + .6f ), V3( JX + 2.6f, JY1 - 4.6f, 9.1f )), (V3( JX - 1.1f, JY1 + 7.6f, JZ + .6f ), V3( JX - 2.75f, JY1 + 8.4f, 8.85f )), (V3( JX + 1.1f, JY1 + 3.4f, JZ + .6f ), V3( JX + 2.45f, JY1 + 5.9f, 8.55f )) } ) Rope( a, b );
		int jl = 0; foreach ( var (x, y, w) in new[] { (JX - JW + .12f, -1186f, 90f), (JX + JW - .12f, -1199f, -90f), (JX - JW + .12f, -1212f, 90f), (JX + JW - .12f, -1225f, -90f), (JX - 7.2f, JY1 - 3f, 90f), (JX + 7.2f, JY1 - 3f, -90f) } ) { Kit( "light_path_teak:silver", x, y, JZ, w ); if ( jl++ % 2 == 0 ) LampAt( x, y, JZ + 1.4f, 8, 1f ); }
	B( "steel" ); foreach ( float y in new[] { JY1 - 1.5f, JY1 - 1.05f } ) Bar( METAL, V3( JX + 7.62f, y, 6.4f ), V3( JX + 7.62f, y, JZ + .8f ), .04f, .04f ); for ( float z = 6.6f; z < JZ; z += .3f ) Bar( METAL, V3( JX + 7.62f, JY1 - 1.5f, z ), V3( JX + 7.62f, JY1 - 1.05f, z ), .035f, .035f ); Kit( "lifebuoy_post", JX - 7.05f, JY1 - .4f, JZ, 0 );
		Kit( "sign_timber_wide", JX + 5.9f, JY1 - 3.05f, JZ, 0 ); Text( "SABLE COVE", V3( JX + 5.9f, JY1 - 3.165f, JZ + 1.76f ), V3( 0, -1, 0 ), .2f, new Color( .95f, .92f, .84f ), "Georgia" ); Kit( "sign_timber_post", JX + 1.68f, JY0 + .16f, JZ, 180 ); Text( "PRIVATE JETTY", V3( JX + 1.68f, JY0 + .252f, JZ + 1.27f ), V3( 0, 1, 0 ), .06f, new Color( .95f, .92f, .84f ), "Georgia" );
		Kit( "locker_deck_teak:silver", JX - 5.2f, JY1 - .55f, JZ, 0 );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 7. On the sand: two quiet groups by the side walks, the middle and both ends open =================
{
	// west: two cabanas on the walk, loungers and a pair of rope chairs towards the water
	void Hut( string v, float x, float y, float yaw ) { float g = MathF.Max( MaxG( x - 1.2f, x + 1.2f, y - 1.2f, y + 1.2f ), Ground( x, y ) ); Kit( "cabana_linen" + v, x, y, g - .02f, yaw ); }
	float HutZ( float x, float y ) => MaxG( x - 1.2f, x + 1.2f, y - 1.2f, y + 1.2f ) - .02f + .16f;
	Hut( "", 896.4f, -1168.2f, 4 ); Kit( "daybed_woven", 896.4f, -1167.75f, HutZ( 896.4f, -1168.2f ), 4 ); Kit( "table_side_teak", 897.7f, -1168.6f, HutZ( 896.4f, -1168.2f ), 20 );
	Hut( ":sand", 888.4f, -1166.6f, 15 ); { float z = HutZ( 888.4f, -1166.6f ); Kit( "lounger_teak:silver", 887.75f, -1166.4f, z, 15 ); Kit( "lounger_teak:silver", 889.15f, -1166.75f, z, 12 ); Kit( "lantern_teak:white", 888.5f, -1165.6f, z, 40 ); }
	Sand( "lounger_teak", 894.3f, -1175.1f, -3 ); Sand( "lounger_teak", 896.6f, -1175.5f, 7 ); Sand( "parasol_square_timber", 895.5f, -1174.6f, 8, .05f ); Sand( "table_side_teak", 895.35f, -1175.7f, 30 ); Sand( "basket_towels:navy", 893.55f, -1174.3f, 60, .03f, 1, .3f );
	Sand( "chair_rope_round:navy", 903.2f, -1176.6f, 24 ); Sand( "chair_rope_round:navy", 905.3f, -1176.9f, -20 ); Sand( "table_side_teak:silver", 904.25f, -1176.5f, 5, .03f, 1, .3f );
	// east: one cabana with a sofa, and a round bed further along
	Hut( ":painted", 974.4f, -1169.6f, -5 ); { float z = HutZ( 974.4f, -1169.6f ); Kit( "sofa_teak_low:silver", 974.4f, -1168.75f, z, -5 ); Kit( "table_teak_low:silver", 974.3f, -1170.05f, z, -2 ); Kit( "lantern_teak:silver", 975.75f, -1168.6f, z, 10 ); }
	Sand( "lounger_teak:sand", 973.3f, -1177.4f, -8 ); Sand( "lounger_teak:sand", 975.5f, -1177.2f, 4 ); Sand( "table_side_teak", 974.35f, -1177.1f, 14, .03f, 1, .3f ); Sand( "parasol_square_timber:sand", 976.75f, -1176.8f, -6, .05f );
	Sand( "daybed_woven:white", 984.2f, -1176f, 12 ); Sand( "parasol_square_timber", 985.9f, -1175.4f, 10, .05f ); Sand( "basket_towels:foam", 982.8f, -1175.4f, -30, .03f, 1, .3f );
}
{	// fire bowl in the lee of the dune fence, benches on the land side, open to the sea
	const float x = 946.5f, y = -1153.5f; float g = Ground( x, y ); Sand( "firebowl_stone", x, y, 0, .04f ); foreach ( float w in new[] { 52f, -34f } ) { var d = Rotation.FromYaw( 90 + w ).Forward; var p = V3( x, y, 0 ) + d * 2.15f; Kit( "bench_curved_stone", p.x, p.y, (Ground( p.x, p.y ) + g) / 2 - .02f, w ); } Sand( "chair_rope_round:white", 948.9f, -1155.6f, 229, .03f, 1, .4f );
	bld = "Embers"; B( "ember" ); Lathe( EMIT, V3( x, y, g + .37f ), 9, (.24f, 0), (.17f, .05f), (.02f, .08f) ); LampAt( x, y, g + 1f, 7, 1.7f, new Color( 1f, .55f, .22f ) );
}
// what the sea leaves: rocks where the bay ends and the slope runs out, trunks and weed along the last tide line (z about 8.35)
float Tide( float x ) { float y = -1168; while ( y > -1206 && Ground( x, y ) > 8.35f ) y -= .2f; return y; }
foreach ( var (id, x, y, w, k, s) in new[] { ("tall", 861.2f, -1183.4f, 20f, 1.15f, .15f), ("group", 864.6f, -1181.9f, 200f, 1f, .1f), ("flat", 858.4f, -1186.6f, 70f, 1.25f, .12f), ("flat", 867.4f, -1186.4f, 150f, .8f, .15f), ("group", 853.8f, -1181.6f, 40f, 1.2f, .12f),
	("tall", 1006.4f, -1185.6f, 110f, 1.25f, .2f), ("group", 1003.2f, -1183.4f, 10f, 1.1f, .1f), ("flat", 1010.6f, -1183.2f, 30f, 1.35f, .15f), ("flat", 1001.2f, -1188.6f, 95f, .75f, .15f), ("tall", 1014.4f, -1187.8f, 250f, .9f, .25f),
	("group", 878.2f, -1106.3f, 130f, .9f, .12f), ("flat", 899.6f, -1112.6f, 160f, 1f, .16f) } ) Sand( "rock_beach_" + id, x, y, w, s, k );
foreach ( var (id, x, up, w, s) in new[] { ("driftwood_log", 911.6f, .9f, 6f, .02f), ("driftwood_fork", 881.6f, 1.6f, 195f, .02f), ("driftwood_root", 936.4f, 1.8f, 24f, .06f), ("driftwood_fork", 994.6f, .8f, 14f, .03f), ("driftwood_log", 869.8f, 2.2f, 168f, .06f) } ) Sand( id, x, Tide( x ) + up, w, s );
foreach ( var (id, x) in new[] { ("thin", 873.8f), ("long", 878.6f), ("thin", 888.6f), ("heap", 900.4f), ("long", 907.2f), ("thin", 915.6f), ("long", 926.8f), ("heap", 933.4f), ("thin", 952.4f), ("long", 967.4f), ("thin", 978.6f), ("heap", 989.8f), ("long", 997.4f) } ) { float e = Tide( x + 1 ) - Tide( x - 1 ); Sand( "wrack_" + id + (x > 930 && x < 980 ? ":dry" : ""), x, Tide( x ), MathF.Atan2( e, 2 ) * 57.3f, -.004f, 1, .8f, false ); }
Sand( "boat_rowing_clinker:faded", 947.4f, -1180.9f, 14, .10f, 1, 1.2f );   // pulled up beyond the tide beside the jetty
// ================= 8. The secret: the smugglers' launch, half swallowed by a dune at the quiet eastern end =================
{
		const float wx = 1000.4f, wy = -1131.8f; float g = Ground( wx, wy + 2.6f ), z = g - .76f + .5f; var o = V3( wx, wy, 0 ) + Rotation.FromYaw( 82 ).Forward * 2.8f; Kit( "boat_wreck", o.x, o.y, g - .76f, 172 ); Kit( "chest_gold", wx + .22f, wy + 1.75f, z + .01f, -8 );
	Text( "S.H.  1928", V3( wx - .005f, wy - .035f, g + .1f ), V3( -.139f, -.990f, 0 ), .11f, new Color( .85f, .78f, .6f ), "Georgia" ); Kit( "lantern_teak:silver", wx + .75f, wy + 2.5f, z + .01f, 30, .7f ); LampAt( wx, wy + 2.2f, g + 1.1f, 4, 1f ); foreach ( var (dx, dy, s) in new[] { (-1.9f, 1f, .6f), (1.8f, 3.4f, .7f), (-1.7f, 4.6f, .7f), (.6f, 6.6f, .65f), (2.3f, -.2f, .5f) } ) Put( "grass_clump_a", V3( wx + dx, wy + dy, Ground( wx + dx, wy + dy ) - .05f ), dx * 90, root, s, null, false, new Color( 1f, .93f, .72f ) );
}
LampAt( 920.4f, NY1 + 2.6f, hz + 2.55f, 7.5f, 1.2f ); LampAt( cross.Count > 0 ? cross[0].x : 921, cross.Count > 0 ? cross[0].y : -1044, (cross.Count > 0 ? cross[0].z : 35) + 3.4f, 8, 1f );
cancellationToken.ThrowIfCancellationRequested();

// ---------- glazed and boarded door leaves, each its own hinged object ----------
foreach ( var (st, hinge, dir, w, h, open) in glazedLeaves )
{
	faces = new(); var k = new GameObject( true, "Shop door" ); k.Parent = doors; var f = (Vector3.Zero + hinge.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float z = hinge.z;
	OB( f, PLAIN, 0, .1f, -.022f, .022f, z, z + h ); OB( f, PLAIN, w - .1f, w, -.022f, .022f, z, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z + h - .1f, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z, z + .26f ); OB( f, METAL, w - .075f, w - .05f, -.075f, .075f, z + .85f, z + 1.3f );
	var a = Flush( "Leaf", k, true, 0, styles[st].c ); OB( f, GLASS, .1f, w - .1f, -.004f, .004f, z + .26f, z + h - .1f ); var b = Flush( "Leaf glass", k, true ); a.Static = b.Static = false; var pa = a.GameObject.WorldPosition; var pb = b.GameObject.WorldPosition;
	k.WorldPosition = hinge * U; a.GameObject.WorldPosition = pa; b.GameObject.WorldPosition = pb; k.WorldRotation = Rotation.FromYaw( open ); Hinge( k, -open );
}
foreach ( var (hinge, dir, w, h, open, st) in panelLeaves )
{
	faces = new(); var k = new GameObject( true, "Loading door" ); k.Parent = doors; var f = (hinge.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float z = hinge.z + .02f; OB( f, PLAIN, 0, w, -.03f, .03f, z, z + h - .04f );
	for ( int i = 0; i < 2; i++ ) for ( int j = 0; j < 3; j++ ) foreach ( float d in new[] { .03f, -.045f } ) OB( f, PLAIN, .12f + i * (w - .16f) / 2, i * (w - .16f) / 2 + (w - .16f) / 2, d, d + .015f, z + .14f + j * (h - .2f) / 3, z + (j + 1) * (h - .2f) / 3 ); OB( f, METAL, w - .12f, w - .08f, -.1f, .1f, z + .9f, z + 1.25f );
	var a = Flush( "Leaf", k, true, 0, styles[st].c ); a.Static = false; var pa = a.GameObject.WorldPosition; k.WorldPosition = hinge * U; a.GameObject.WorldPosition = pa; k.WorldRotation = Rotation.FromYaw( open ); Hinge( k, -open );
}
var counts = new Dictionary<string, int>(); var parents = new Dictionary<string, GameObject>();
foreach ( var (key, list) in buckets )
{
	cancellationToken.ThrowIfCancellationRequested(); var part = key.Split( '|' ); var s = styles[part[1]]; counts[part[0]] = counts.GetValueOrDefault( part[0] ) + list.Count; if ( !parents.TryGetValue( part[0], out var pg ) ) { pg = parents[part[0]] = new GameObject( true, part[0] ); pg.Parent = root; }
	for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).ToList(); Flush( part[1], pg, s.solid, s.smooth, s.c, part[1] is not ("glass" or "emit" or "bulb" or "neon" or "joint" or "paint" or "room" or "roomlit" or "drape" or "blind") ); }
}
// ---- FitAll (the same text in every area script): sets hanging lights on the ceiling above them, wall pieces on the wall behind them, and turns open door leaves clear of
// what they stand in. It measures with rays, so it works for every place in the script. Lamps (the light itself) stay where they are. Returns what it did.
string FitAll( string faRoot )
{
	int faLights = 0, faWall = 0, faDoors = 0; var faTop = scene.Children.FirstOrDefault( g => g.Name == faRoot ); if ( faTop is null ) return "no root " + faRoot;
	SceneTraceResult FaRay( Vector3 a, Vector3 b, GameObject not ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( not ).UseRenderMeshes( true ).Run();
	Model FaKit( string id ) { var path = $"models/ironvale_kit/{id}.vmdl"; if ( Editor.AssetSystem.FindByPath( path ) is null ) return null; var m = Model.Load( path ); return m is null || m.IsError ? null : m; }
	var faHung = new Dictionary<string, string> { ["light_tube"] = "light_tube_hung", ["light_schoolhouse"] = "light_globe", ["light_flush"] = "light_dome", ["light_flush_drum"] = "light_drum" };
	string[] faNot = { "light_wall", "light_post", "light_table", "light_floor", "light_pier", "light_path", "light_festoon", "light_downlight" }, faOnWall = { "light_wall", "lantern_box", "lantern_barn", "lantern_cylinder", "extinguisher_wall", "mailbox_wall", "hose_reel", "clock_facade" }, faBackX = { "hand_dryer", "consumerunit", "electricalmeter", "electricalindustrialpanel" };
	foreach ( var r in faTop.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
	{
		var g = r.GameObject; if ( r.Model is null || g.WorldRotation.Up.z < .995f ) continue; var path = r.Model.ResourcePath ?? ""; var id = System.IO.Path.GetFileNameWithoutExtension( path ); bool kit = path.Contains( "ironvale_kit" ); var p = g.WorldPosition;
		if ( kit && id.StartsWith( "light_" ) && !faNot.Any( id.StartsWith ) )
		{
			var h = FaRay( p - Vector3.Up * 2, p + Vector3.Up * 240, g ); if ( !h.Hit ) foreach ( var (a, b) in new[] { (40, 0), (-40, 0), (0, 40), (0, -40), (70, 70), (-70, -70) } ) { h = FaRay( p + new Vector3( a, b, -2 ), p + new Vector3( a, b, 240 ), g ); if ( h.Hit ) break; }
			if ( !h.Hit || (h.GameObject?.Name ?? "").StartsWith( "light_" ) ) continue; float gap = h.Distance - 2; if ( gap < .6f || gap > 170 ) continue;
			float want = -r.Model.Bounds.Mins.z * g.WorldScale.z + gap; var stem = id.Length > 2 && id[^2] == '_' && "smlx".Contains( id[^1] ) ? id[..^2] : gap > 16 && faHung.TryGetValue( id, out var other ) ? other : null;
			if ( stem is not null && gap > 4 )
			{	// the family has several lengths: take the one that ends nearest to where the light hangs now
				var best = new[] { "_s", "_m", "_l", "_x" }.Select( q => FaKit( stem + q ) ).Where( m => m is not null ).OrderBy( m => MathF.Abs( -m.Bounds.Mins.z * g.WorldScale.z - want ) ).FirstOrDefault();
				if ( best is not null && best != r.Model ) { var skin = r.MaterialGroup; r.Model = best; r.MaterialGroup = skin is not null && Enumerable.Range( 0, best.MaterialGroupCount ).Any( i => best.GetMaterialGroupName( i ) == skin ) ? skin : best.GetMaterialGroupName( 0 ); }
			}
			g.WorldPosition = p.WithZ( p.z + gap - .15f ); faLights++; continue;
		}
		bool onWall = kit && faOnWall.Any( id.StartsWith ), backX = !kit && faBackX.Any( id.StartsWith ); if ( !onWall && !backX ) continue;
		var back = onWall ? g.WorldRotation.Left : g.WorldRotation.Backward; var mid = p + Vector3.Up * r.Model.Bounds.Center.z * g.WorldScale.z - back * 1.5f; var w = FaRay( mid, mid + back * 16, g ); if ( !w.Hit || MathF.Abs( w.Normal.z ) > .5f ) continue; float off = w.Distance - 1.5f; if ( off < .8f ) continue;
		g.WorldPosition = p + back * (off - .4f); faWall++;
	}
	foreach ( var d in faTop.Components.GetAll<Sandbox.Mapping.Door>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
	{
		var g = d.GameObject; if ( g.Name.Contains( "plywood" ) || g.Name.Contains( "board" ) || g.Name.Contains( "Dock" ) || g.Name.Contains( "ell " ) || MathF.Abs( d.TargetAngle ) < 40 ) continue; var r = g.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).FirstOrDefault(); if ( r?.Model is null ) continue;
		var lb = r.Model.Bounds.Transform( g.WorldTransform.ToLocal( r.WorldTransform ) ); bool alongX = lb.Size.x > lb.Size.y; float lo = alongX ? lb.Mins.x : lb.Mins.y, hi = alongX ? lb.Maxs.x : lb.Maxs.y, free = MathF.Abs( lo ) > MathF.Abs( hi ) ? lo : hi, len = MathF.Abs( free ), side = alongX ? lb.Center.y : lb.Center.x; if ( len < 24 || len > 60 || lb.Size.z < 60 ) continue; var start = g.WorldRotation;
		bool Blocked( float turn ) { var q = start * Rotation.FromYaw( turn ); Vector3 L( float t, float z ) => g.WorldPosition + q * ((alongX ? new Vector3( t, side, z ) : new Vector3( side, t, z )) * g.WorldScale); foreach ( float z in new[] { 5f, 20, 38, 60, 76 } ) if ( scene.Trace.Ray( L( MathF.Sign( free ) * 14, lb.Mins.z + z ), L( MathF.Sign( free ) * (len - 1f), lb.Mins.z + z ) ).IgnoreGameObjectHierarchy( g ).Run().Hit ) return true; return false; }
		if ( !Blocked( 0 ) ) continue; for ( float turn = 3; turn <= 36; turn += 3 ) { float t = turn * MathF.Sign( d.TargetAngle ); if ( Blocked( t ) ) continue; g.WorldRotation = start * Rotation.FromYaw( t ); d.TargetAngle -= t; faDoors++; break; }
	}
	// two of the same plant grown into each other: the second one goes
	var faPlants = new Dictionary<(string, int, int), List<Vector3>>(); int faTwins = 0;
	foreach ( var r in faTop.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
	{
		var id = System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? "" ); if ( !(id.StartsWith( "grass_" ) || id.StartsWith( "tall" ) || id.StartsWith( "beech_bush" ) || id.StartsWith( "summer_flowers" ) || id.StartsWith( "dock_weed" )) ) continue; var p = r.WorldPosition; int x = (int)MathF.Floor( p.x / 24 ), y = (int)MathF.Floor( p.y / 24 ); bool twin = false;
		for ( int a = -1; a < 2; a++ ) for ( int b = -1; b < 2; b++ ) if ( faPlants.TryGetValue( (id, x + a, y + b), out var l ) && l.Any( q => (q - p).Length < 20 ) ) twin = true;
		if ( twin ) { r.GameObject.DestroyImmediate(); faTwins++; continue; } if ( !faPlants.TryGetValue( (id, x, y), out var own ) ) faPlants[(id, x, y)] = own = new(); own.Add( p );
	}
	return $"{faLights} lights to the ceiling, {faWall} pieces to the wall, {faDoors} door leaves turned, {faTwins} twin plants removed";
}
string fitted = FitAll( "Sable Cove" );
return new { fitted, faceTotal, counts, texts, doorCount, lampCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };

