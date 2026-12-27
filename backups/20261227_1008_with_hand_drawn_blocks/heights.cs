// Sable Heights: gated seaside quarter. Gatehouse, modern villa, Mediterranean mansion (hidden cellar), classical stone house, penthouse block,
// boutique parade, promenade with lookout tower, tennis court and one empty estate plot. Frames as in dt_hotel.cs: a right along a facade, d outward, z up. Metres.
const string S = "models/sbox/", MS = "materials/sbox/";
const string BRICKH = "wall_brick_new", BRICK_A = "wall_brick_d", BRICK_B = "wall_brick_e", BRICK_C = "wall_brick_paint_02", BRICK_OLD = "wall_brick_b", STONE = MS + "wall/block_c.vmat", WALK = "conc_pol_pnt_01", PLAIN = "floor_painted_asphalt", TRIM = PLAIN, METAL = "metal_painted_c",
	PLASTER = MS + "wall/concrete_painted_a.vmat", GLASS = MS + "glass/glass_a.vmat", DARKGLASS = "glass_a", FROST = "glass_opaque_a", BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", FLAG = "floor_pavement_tile_a", SETTS = "stone_brick_tile_02", CONCR = "concrete_pol_01",
	WOOD = MS + "trimsheets/wood/wood_trim_polished.vmat", BOARDS = "woodenflooringc", OLDBOARDS = "woodenflooringa", CHEV = "woodenfloorchevrona", HERR = "woodfloorherringbonea", CHECK = MS + "floor/tile_b.vmat", WHITETILE = "floortilec", WALLTILE = MS + "wall/tile_a.vmat", CEIL = MS + "ceiling/ceiling_tiles_a.vmat", EMBOSS = MS + "ceiling/ceiling_plaster_04.vmat",
	EMIT = MS + "fx/light_100.vmat", DIRT = "floor_dirt_a", GRASS = "floor_grass_a", PANEL = MS + "wall/plaster_panelled_01.vmat", PANELW = MS + "wall/plaster_panelled_01b.vmat", WOODA = "wood_a", SMOOTH = MS + "ceiling/ceiling_plaster_01.vmat", STRIPE = "wallpaperstripes", PAPER_A = "wallpaperpatterna", PAPER_B = "wallpaperpatternb", PAPER_C = "wallpaperpatternc", FABRIC = "foama", TERRAZZO = "concrete_aggregate", SLATE = "roof_tile_a", GRAVEL = "floor_gravel_sand_a";
await Mats( BRICKH, BRICK_A, BRICK_B, BRICK_C, BRICK_OLD, STONE, WALK, PLAIN, METAL, PLASTER, GLASS, DARKGLASS, FROST, BITUMEN, ASPH, PAVER, FLAG, SETTS, CONCR, WOOD, BOARDS, OLDBOARDS, CHEV, HERR, CHECK, WHITETILE, WALLTILE, CEIL, EMBOSS, EMIT, DIRT, GRASS, PANEL, PANELW, WOODA, SMOOTH, STRIPE, PAPER_A, PAPER_B, PAPER_C, FABRIC, TERRAZZO, SLATE, GRAVEL );
const string SOFA = S + "home/sofa/sofa.vmdl", SOFA2 = S + "home/upholstered_sofa/upholstered_sofa.vmdl", ARMCH = S + "home/upholstered_armchair/upholstered_armchair.vmdl", CHAIR = S + "home/bentwood_chair/bentwood_chair.vmdl", WCHAIR = S + "home/wooden_chair/wooden_chair_a.vmdl", TV = S + "home/tv/tv.vmdl", DLAMP = S + "office/desk_lamp/desk_lamp.vmdl",
	PIC1 = S + "home/picture_frame_01/picture_frame_01.vmdl", PIC2 = S + "home/picture_frame_02/picture_frame_02.vmdl", RADI = S + "home/radiator/radiator.vmdl", BATH = S + "bathroom/bathtub/bathtub_01.vmdl", WC = S + "bathroom/toilet_a/toilet_a.vmdl", SINK = S + "bathroom/sink/sink_01.vmdl", DRYER = S + "bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl", TOWEL = S + "bathroom/bathroomprops/towel_rail/towel_rail.vmdl",
	FR1 = S + "doors/doorframes/doorframe_single.vmdl", FRM = S + "doors/doorframes/doorframe_metal_single.vmdl", FR2 = S + "doors/doorframes/doorframe_double.vmdl", BENCH = S + "park/timber_park_bench/timber_park_bench.vmdl", EXTING = S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", SPOT = S + "office/studio_light_projector/studio_light_projector.vmdl",
	COUNTER = S + "kitchen/kitchen_work_counter_04/kitchen_work_counter_04.vmdl", SHELF = S + "kitchen/kitchen_shelving/kitchen_shelving_01.vmdl", TILL = S + "shop/cash_register/cash_register.vmdl", ACW = S + "industrial/aircon_unit_wall/aircon_unit_medium_wall.vmdl", SECL = S + "street/security_light/security_light.vmdl", PG = S + "playground/";
const string PINE = "pine_shrub_tall_a", HEDGE = "beech_hedge_40x128", PLB = "plasterbark";
await Mats( PLB );
await Models( $@"{ARMCH} {CHAIR} {WCHAIR} {TV} {DLAMP} {PIC1} {PIC2} {BATH} {WC} {SINK} {TOWEL} {FR1} {FRM} {FR2} {BENCH} {TILL} {SECL} {SOFA2}
	wooden_door_01a wooden_door_01b wooden_door_01d metaldoor03a metaldoor04a wardrobe01 wooden_desk_01 cabinet_a3 coffeetablea tablerounda fridge pendant_light sconce_wall_light star_bin oak_tree_3 weed_tree_small {HEDGE} beech_hedge_40x64 beech_bush_regular_small beech_shrub_tall_small beech_shrub_wide_small summer_flowers_01 summer_flowers_02 summer_flowers_03 {PINE} pine_shrub_wide book_01
	aircon_unit_large_64x64_a metalwheelybin02 vista_car vista_pickup bollard_classic electricalmeter electricalindustrialpanel1 consumerunit modern_shelving_a6 street_bin".Replace( "star_bin ", "" ) );
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.2f; repeat[CHECK] = 3.0f; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[WALLTILE] = 2.4f; repeat[EMBOSS] = 2.4f; repeat[FABRIC] = 1.5f; repeat[STRIPE] = 1.6f; repeat[TERRAZZO] = 2f; repeat[GRASS] = 4f;
var root = Root( "Sable Heights" );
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
foreach ( var (k, r, g, b, sm, sol) in new[] { ("render", .93f, .91f, .87f, 0f, true), ("sand", .93f, .80f, .62f, 0f, true), ("terrac", 1f, .60f, .42f, 0f, true), ("ashlar", .86f, .80f, .69f, 0f, true), ("dark", .30f, .29f, .28f, 0f, true), ("oak", .62f, .43f, .27f, 0f, true), ("teak", .48f, .29f, .17f, 0f, true), ("slate", .42f, .45f, .52f, 0f, true), ("softw", .92f, .90f, .85f, 70f, true), ("softg", .36f, .38f, .40f, 70f, true), ("softb", .16f, .25f, .36f, 70f, true), ("softo", .55f, .24f, .12f, 70f, true), ("softgr", .22f, .33f, .24f, 70f, true), ("poolb", .30f, .72f, .80f, 0f, true), ("wine", .13f, .02f, .03f, 40f, false), ("bottle", .03f, .09f, .05f, 40f, false), ("brass", .75f, .54f, .24f, 0f, true), ("steel", .62f, .64f, .66f, 0f, true), ("lawn2", .62f, .86f, .44f, 0f, true), ("clay", .72f, .33f, .22f, 0f, true), ("booka", .42f, .10f, .08f, 0f, false), ("bookb", .10f, .20f, .30f, 0f, false), ("bookc", .55f, .42f, .22f, 0f, false), ("bookd", .13f, .24f, .15f, 0f, false), ("screen", .25f, .55f, .75f, 0f, false), ("asph", .62f, .62f, .64f, 0f, true) } ) styles[k] = (new Color( r, g, b ), sm, sol);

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
	Face( m, q.ToArray(), q.Select( w => new Vector2( Vector3.Dot( w, u ), -Vector3.Dot( w - q[0], v ) ) / r ).ToArray() );
}
void Hip( float x0, float x1, float y0, float y1, float z, float over, float pitch, string m, string st, string fascia )
{
	x0 -= over; x1 += over; y0 -= over; y1 += over; bool lx = x1 - x0 >= y1 - y0; float hw = MathF.Min( x1 - x0, y1 - y0 ) / 2, zr = z + hw * pitch, cx = (x0 + x1) / 2, cy = (y0 + y1) / 2; var r0 = lx ? V3( x0 + hw, cy, zr ) : V3( cx, y0 + hw, zr ); var r1 = lx ? V3( x1 - hw, cy, zr ) : V3( cx, y1 - hw, zr );
	Vector3 a = V3( x0, y0, z ), b = V3( x1, y0, z ), c = V3( x1, y1, z ), d = V3( x0, y1, z ); B( st );
	if ( lx ) { RoofFace( m, a, b, r1, r0 ); RoofFace( m, c, d, r0, r1 ); RoofFace( m, b, c, r1 ); RoofFace( m, d, a, r0 ); } else { RoofFace( m, a, b, r0 ); RoofFace( m, b, c, r1, r0 ); RoofFace( m, c, d, r1 ); RoofFace( m, d, a, r0, r1 ); }
	foreach ( var (p, q) in new[] { (a, r0), (b, lx ? r1 : r0), (c, r1), (d, lx ? r0 : r1), (r0, r1) } ) if ( (q - p).Length > .05f ) Bar( m, p + Vector3.Up * .02f, q + Vector3.Up * .02f, .24f, .1f );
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
	B( "water" ); Top( GLASS, x0, x1, southEdge ? y0 - .3f : y0, y1, zt - .06f ); B( "render" ); const float e = .32f; Bx( PLASTER, x0 - e, x1 + e, y1 - .04f, y1 + e, zt, zt + .05f ); Bx( PLASTER, x0 - e, x0 + .04f, y0, y1 - .04f, zt, zt + .05f ); Bx( PLASTER, x1 - .04f, x1 + e, y0, y1 - .04f, zt, zt + .05f ); if ( !southEdge ) Bx( PLASTER, x0 - e, x1 + e, y0 - e, y0 + .04f, zt, zt + .05f );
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

// ================= 1. Villa Maris: glass and stone, x 851..893, y -911.4..-874 =================
{
	const float F = 69.5f, C = 72.8f, L2 = 73.1f, C2 = 76.1f, GF = 68.16f; fr_ = "black"; tr_ = null; dt_ = walnut;
	bld = "Villa base"; B( "dark" ); FV( FrS( 'S', -910, 862, 893 ), SETTS, 0, 4, 0, 67.8f, F ); FV( FrS( 'S', -910, 862, 893 ), SETTS, 24, 31, 0, 67.8f, F ); FV( FrS( 'S', -910, 862, 893 ), SETTS, 4, 24, 0, 67.8f, F - .08f ); FV( FrS( 'E', 893, -910, -874 ), SETTS, 0, 36, 0, 67.8f, F ); FV( FrS( 'N', -874, 862, 893 ), SETTS, 0, 31, 0, 67.8f, F ); FV( FrS( 'W', 862, -910, -892 ), SETTS, 0, 18, 0, 67.8f, F ); FV( FrS( 'W', 862, -877, -874 ), SETTS, 0, 3, 0, 67.8f, F );
	B( "render" ); foreach ( var (a, b, c, d) in new[] { (862f, 893f, -877f, -874f), (884f, 893f, -892f, -877f), (862f, 893f, -902f, -892f), (862f, 866f, -910f, -902f), (886f, 893f, -910f, -902f), (866f, 886f, -910f, -909.7f) } ) Top( TERRAZZO, a, b, c, d, c == -910f && d == -909.7f ? F - .08f : F );
	Pool( 866, 886, -909.7f, -902, F, 68.15f, true ); B( "dark" ); Bx( SETTS, 865, 887, -911.6f, -911.35f, 67.8f, 68.5f ); Bx( SETTS, 865, 865.25f, -911.35f, -910, 67.8f, 68.5f ); Bx( SETTS, 886.75f, 887, -911.35f, -910, 67.8f, 68.5f ); B( "water" ); Top( GLASS, 865.25f, 886.75f, -911.35f, -910, 68.42f ); FV( FrS( 'S', -910.02f, 866, 886 ), GLASS, 0, 20, 0, 68.42f, F - .08f );
	Flight( Fr( 870, -874 + 7 * .34f, 0, 1 ), 0, 4, PV, 8, (F - PV) / 8, .34f, TERRAZZO, "render" ); Flight( Fr( 893 + 7 * .34f, -898, 1, 0 ), 0, 2.4f, PV - .04f, 8, (F - PV + .04f) / 8, .34f, TERRAZZO, "render" );
	foreach ( var (a, b) in new[] { (V3( 892.9f, -909.9f, F ), V3( 892.9f, -898.1f, F )), (V3( 892.9f, -895.5f, F ), V3( 892.9f, -874.1f, F )), (V3( 862.1f, -909.9f, F ), V3( 865.6f, -909.9f, F )), (V3( 886.4f, -909.9f, F ), V3( 892.9f, -909.9f, F )), (V3( 862.1f, -892.4f, F ), V3( 862.1f, -909.9f, F )), (V3( 862.1f, -874.1f, F ), V3( 865.9f, -874.1f, F )), (V3( 870.1f, -874.1f, F ), V3( 892.9f, -874.1f, F )) } ) GR( a, b );
	// ground floor
	bld = "Villa ground"; const float W0 = 72.95f; Ex( 'S', -892, 862, 884, F - .1f, W0, STONE, "greystone", PLASTER, "linen", .35f, O( 's', 863, 872.6f, F, 72.6f, 2 ), O( 's', 873.4f, 883.2f, F, 72.6f, 2 ) );
	Ex( 'E', 884, -892, -877, F - .1f, W0, STONE, "greystone", PLASTER, "linen", .35f, O( 'g', -891, -886, F, 72.6f, 3 ), O( 'w', -883, -879, F + 1.1f, F + 2.5f, 3 ) ); Ex( 'N', -877, 862, 884, F - .1f, W0, STONE, "greystone", PLASTER, "linen", .35f, O( 'D', 867.6f, 867.6f, F ), O( 'g', 869.4f, 870.2f, F, F + DH ), O( 'w', 871.4f, 872.8f, F + 1.7f, F + 2.5f, 1, FROST ), O( 'w', 875, 883, F + 1.15f, F + 2.3f, 5 ) );
	Ex( 'W', 862, -892, -877, 67.8f, W0, PLASTER, "white", PLASTER, "linen", .35f, O( 'd', -889, -889, F, 0, 1, "metaldoor03a" ) );
	Pt( 'N', -884.5f, 862.35f, 883.65f, F - .1f, C, PLASTER, "linen", PLASTER, "linen", O( 'o', 865, 869.4f, F, F + 2.75f ), O( 'o', 875, 882, F, F + 2.75f ) ); Pt( 'E', 870.6f, -884.42f, -877.35f, F - .1f, C, PLASTER, "linen", PLASTER, "linen", O( 'd', -881, -881, F, 0, 1, "wooden_door_01d" ) ); Pt( 'E', 873.6f, -884.42f, -877.35f, F - .1f, C, PLASTER, "linen", PLASTER, "linen" );
	B( "base" ); Top( HERR, 862.3f, 883.8f, -891.8f, -884.5f, F + .012f ); Top( BOARDS, 862.3f, 870.6f, -884.5f, -877.2f, F + .012f ); Top( WHITETILE, 870.6f, 873.6f, -884.5f, -877.2f, F + .012f ); B( "render" ); Top( TERRAZZO, 873.6f, 883.8f, -884.5f, -877.2f, F + .012f ); B( "render" ); Holed( ( a, b, c, d ) => Under( PLASTER, a, b, c, d, C ), 862.3f, 883.7f, -891.7f, -877.3f, 862.35f, 864.15f, -883.95f, -878.35f );
	Flight( Fr( 864.1f, -878.6f, 0, 1 ), 0, 1.75f, F + .012f, 20, (L2 - F) / 20, .28f, BOARDS, "base" ); GR( V3( 864.18f, -878.3f, L2 ), V3( 864.18f, -883.9f, L2 ) ); GR( V3( 862.36f, -878.3f, L2 ), V3( 864.18f, -878.3f, L2 ) ); B( "black" ); Rail( V3( 864.14f, -878.9f, F + .2f ), V3( 864.14f, -883.5f, L2 - .15f ), .95f, .3f ); Lip( 862.35f, 864.15f, -883.95f, -878.35f, C, L2, "white" );
	// garage for three cars
	bld = "Villa garage"; Ex( 'N', -877, 851, 862, 67.8f, 73.2f, STONE, "greystone", PLASTER, "white", .35f, O( 'G', 851.7f, 854.6f, GF, GF + 2.7f ), O( 'G', 855.05f, 857.95f, GF, GF + 2.7f ), O( 'G', 858.4f, 861.3f, GF, GF + 2.7f ) ); Ex( 'W', 851, -892, -877, 67.8f, 73.2f, STONE, "greystone", PLASTER, "white", .35f, O( 'w', -889, -880, GF + 2.9f, GF + 3.7f, 5 ) ); Ex( 'S', -892, 851, 862, 67.8f, 73.2f, STONE, "greystone", PLASTER, "white", .35f, O( 'd', 853, 853, GF, 0, 1, "metaldoor04a", 0 ), O( 'w', 855.5f, 860.5f, GF + 2.9f, GF + 3.7f, 3 ) );
	B( "conc" ); Top( CONCR, 851.3f, 861.7f, -891.7f, -877, GF ); B( "white" ); Under( PLASTER, 851.3f, 862, -891.7f, -877.3f, C ); Bx( CONCR, 860.4f, 861.65f, -890, -888, GF, F ); Flight( Fr( 860.4f - 7 * .28f, -888, -1, 0 ), 0, 2, GF, 8, (F - GF) / 8, .28f, CONCR, "conc" ); B( "black" ); Rail( V3( 860.4f, -887.96f, F ), V3( 861.6f, -887.96f, F ), 1, .2f );
	B( "lawn2" ); Top( GRASS, 851.3f, 860, -891.7f, -877.3f, 73.12f ); Coping( Ring4( 851, 862, -892, -877 ), 73.2f, "alu", PLAIN, .35f, .05f, true );
	// upper floor: white frame that oversails terrace, entrance and outdoor kitchen
	bld = "Villa upper"; const float UB = 72.85f, UT = 76.4f; B( "oak" ); foreach ( var (a, b, c, d) in new[] { (860f, 889f, -894.5f, -892f), (860f, 889f, -877f, -876.2f), (884f, 889f, -892f, -877f) } ) Under( WOODA, a, b, c, d, UB );
	Ex( 'S', -894.5f, 860, 889, UB, UT, PLASTER, "render", PLASTER, "linen", .35f, O( 's', 861, 868.2f, L2, L2 + 2.75f, 1 ), O( 'w', 870.6f, 873.6f, L2 + 1.2f, L2 + 2.6f, 2, FROST ), O( 's', 876.2f, 888.2f, L2, L2 + 2.75f, 2 ) ); Ex( 'N', -876.2f, 860, 889, UB, UT, PLASTER, "render", PLASTER, "linen", .35f, O( 'g', 861.4f, 867.6f, L2 + .25f, L2 + 2.75f, 4 ), O( 'w', 871, 877.6f, L2 + .8f, L2 + 2.5f, 3 ), O( 'w', 880.4f, 887, L2 + .8f, L2 + 2.5f, 3 ) );
	Ex( 'E', 889, -894.5f, -876.2f, UB, UT, PLASTER, "render", PLASTER, "linen", .35f, O( 'g', -893.4f, -886.6f, L2, L2 + 2.75f, 3 ), O( 'g', -884, -882.8f, L2, L2 + 2.75f, 1 ) ); Ex( 'W', 860, -894.5f, -876.2f, UB, UT, PLASTER, "render", PLASTER, "linen", .35f, O( 'w', -885.4f, -880, L2 + .3f, L2 + 2.6f, 4 ) );
	B( "render" ); Bx( PLASTER, 859.9f, 889.1f, -896.3f, -894.5f, UB, L2 - .01f ); GR( V3( 860, -896.2f, L2 ), V3( 889, -896.2f, L2 ) ); GR( V3( 860.05f, -894.5f, L2 ), V3( 860.05f, -896.2f, L2 ) ); GR( V3( 888.95f, -896.2f, L2 ), V3( 888.95f, -894.5f, L2 ) ); B( "teak" ); Top( BOARDS, 860, 889, -896.2f, -894.4f, L2 );
	Pt( 'E', 869, -894.15f, -876.55f, L2 - .1f, C2, PLASTER, "linen", PLASTER, "linen", O( 'o', -884.2f + .08f, -882.6f - .08f, L2, L2 + 2.6f ) ); Pt( 'N', -886, 860.35f, 868.92f, L2 - .1f, C2, PLASTER, "linen", PLASTER, "linen", O( 'o', 864.6f, 868, L2, L2 + 2.6f ) ); Pt( 'N', -882.6f, 869.08f, 888.65f, L2 - .1f, C2, PLASTER, "linen", PLASTER, "linen", O( 'd', 873, 873, L2, 0, 1, "wooden_door_01d" ), O( 'd', 884, 884, L2, 0, 1, "wooden_door_01d" ) );
	Pt( 'N', -884.2f, 869.08f, 888.65f, L2 - .1f, C2, PLASTER, "linen", PLASTER, "linen", O( 'd', 870.8f, 870.8f, L2, 0, 1, "wooden_door_01d" ), O( 'd', 878, 878, L2, 0, 1, "wooden_door_01d" ) ); Pt( 'E', 875, -894.15f, -884.28f, L2 - .1f, C2, PLASTER, "linen", WHITETILE, "base", O( 'd', -886.4f, -886.4f, L2, 0, 1, "wooden_door_01d" ) ); Pt( 'E', 879, -882.52f, -876.55f, L2 - .1f, C2, PLASTER, "linen", PLASTER, "linen" );
	B( "base" ); Holed( ( a, b, c, d ) => Top( BOARDS, a, b, c, d, L2 ), 860.2f, 888.8f, -894.3f, -876.4f, 862.35f, 864.15f, -883.95f, -878.35f ); Top( WHITETILE, 869.08f, 874.92f, -894.2f, -884.28f, L2 + .012f ); B( "render" ); Under( PLASTER, 860.2f, 888.8f, -894.3f, -876.4f, C2 );
	Bx( PLASTER, 859.2f, 889.8f, -895.9f, -875.4f, UT, UT + .3f ); B( "alu" ); Bx( METAL, 859.14f, 889.86f, -895.96f, -875.34f, UT + .3f, UT + .36f ); B( "base" ); Top( BITUMEN, 859.6f, 889.4f, -895.5f, -875.8f, UT + .37f ); B( "steel" ); foreach ( float y in new[] { -893.9f, -877f } ) Tube( METAL, V3( 888.3f, y, F ), V3( 888.3f, y, UB ), .11f, -1, 14 );
	Stack( 859, -889.4f, 1.3f, 3, 73.1f, 78f, SETTS, "dark" ); B( "navy" ); for ( int i = 0; i < 8; i++ ) { float x = 868 + i * 1.9f; Quad( PLAIN, V3( x, -890, UT + .5f ), V3( x + 1.7f, -890, UT + .5f ), V3( x + 1.7f, -887, UT + 1.1f ), V3( x, -887, UT + 1.1f ) ); Quad( PLAIN, V3( x, -887, UT + 1.1f ), V3( x + 1.7f, -887, UT + 1.1f ), V3( x + 1.7f, -890, UT + .5f ), V3( x, -890, UT + .5f ) ); } Put( "aircon_unit_large_64x64_a", V3( 885, -881, UT + .36f ), 0, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 2. Casa Alondra: Mediterranean mansion, x 972..1006, y -899..-881, raised basement, loggia and pool terrace to the south =================
{
	const float X0 = 972, X1 = 1006, Y0 = -899, Y1 = -881, F = 70.6f, C = 74.2f, L2 = 74.6f, C2 = 77.8f, EV = 78.15f, T = .4f, BF = 68.12f, BC = 70.34f; fr_ = "walnut"; tr_ = "ashlar"; dt_ = walnut; panelZ = F;
	bld = "Casa base"; foreach ( var (s, c, a, b) in new[] { ('N', Y1, X0, X1), ('S', Y0, X0, X1), ('E', X1, Y0, Y1), ('W', X0, Y0, Y1) } ) { Ex( s, c, a, b, 67.8f, F, STONE, "ashlar", null, "ashlar", 0 ); B( "ashlar" ); OF( FrS( s, c, a, b ), PLASTER, 0, b - a, 0, .09f, F - .16f, F + .06f ); }
	bld = "Casa walls"; (char, float, float, float, float, int, string, float) Wn( float c, float z, float w = 1.5f ) => O( 'w', c - w / 2, c + w / 2, z + .75f, z + 2.85f, 2 );
	Ex( 'N', Y1, X0, X1, F, C + .2f, PLASTER, "sand", PLASTER, "cream", T, Wn( 977.6f, F ), Wn( 981.2f, F ), O( 'D', 989, 989, F ), O( 'g', 986.2f, 987.1f, F, F + DH ), O( 'g', 990.9f, 991.4f, F, F + DH ), Wn( 997, F ), Wn( 1002, F ) ); Ex( 'S', Y0, X0, X1, F, C + .2f, PLASTER, "sand", PLASTER, "cream", T, O( 'D', 978, 978, F ), Wn( 974.6f, F ), Wn( 981.6f, F ), O( 'D', 989, 989, F ), O( 'D', 1000, 1000, F ), Wn( 996.4f, F ), Wn( 1003.6f, F ) );
	Ex( 'E', X1, Y0, Y1, F, C + .2f, PLASTER, "sand", PLASTER, "cream", T, Wn( -896, F ), Wn( -892.5f, F ), Wn( -885.5f, F ) ); Ex( 'W', X0, Y0, Y1, F, C + .2f, PLASTER, "sand", PLASTER, "cream", T, Wn( -896.4f, F ), Wn( -892.8f, F ) ); B( "ashlar" ); foreach ( float y in new[] { -887.6f, -884f } ) { var f = FrS( 'W', X0, Y0, Y1 ); float a = Y1 - y; OF( f, PLASTER, a - .87f, a + .87f, 0, .07f, F + .6f, F + 3.0f ); B( "walnut" ); OF( f, WOODA, a - .75f, a + .75f, .07f, .11f, F + .75f, F + 2.85f ); B( "ashlar" ); }
	Ex( 'N', Y1, X0, X1, C + .2f, EV, PLASTER, "sand", PLASTER, "cream", T, Wn( 975.2f, L2 ), Wn( 981, L2 ), O( 'w', 987.4f, 990.6f, L2 + .3f, L2 + 2.85f, 3 ), Wn( 997, L2 ), Wn( 1002, L2 ) ); Ex( 'S', Y0, X0, X1, C + .2f, EV, PLASTER, "sand", PLASTER, "cream", T, Wn( 975, L2 ), O( 'D', 979.4f, 979.4f, L2 ), O( 'D', 989, 989, L2 ), O( 'D', 998.6f, 998.6f, L2 ), Wn( 1003, L2 ) );
	Ex( 'E', X1, Y0, Y1, C + .2f, EV, PLASTER, "sand", PLASTER, "cream", T, Wn( -894, L2 ), Wn( -885, L2 ) ); Ex( 'W', X0, Y0, Y1, C + .2f, EV, PLASTER, "sand", PLASTER, "cream", T, Wn( -894, L2 ), Wn( -885, L2, 1f ) ); B( "ashlar" ); Sweep( PLASTER, new Vector2[] { new( 0, C + .1f ), new( .08f, C + .12f ), new( .12f, C + .3f ), new( 0, C + .36f ) }, Ring4( X0, X1, Y0, Y1 ), true );
	foreach ( var (x, nx) in new[] { (X0, 1), (X1, -1) } ) foreach ( var (y, ny) in new[] { (Y0, 1), (Y1, -1) } ) for ( int i = 0; i < 13; i++ ) { float z = F + .1f + i * .57f, w = i % 2 == 0 ? .7f : .45f, w2 = i % 2 == 0 ? .45f : .7f; if ( z > C - .2f && z < C + .4f ) continue; Bx( PLASTER, nx > 0 ? x - .05f : x - w, nx > 0 ? x + w : x + .05f, ny > 0 ? y - .05f : y, ny > 0 ? y : y + .05f, z, z + .5f ); Bx( PLASTER, nx > 0 ? x - .05f : x, nx > 0 ? x : x + .05f, ny > 0 ? y : y - w2, ny > 0 ? y + w2 : y, z, z + .5f ); }
	bld = "Casa roof"; Hip( X0, X1, Y0, Y1, EV + .2f, .75f, .42f, SLATE, "terrac", "ashlar" ); B( "teak" ); foreach ( var (f, L) in new[] { (FrS( 'N', Y1, X0, X1 ), 34f), (FrS( 'S', Y0, X0, X1 ), 34f), (FrS( 'E', X1, Y0, Y1 ), 18f), (FrS( 'W', X0, Y0, Y1 ), 18f) } ) for ( float a = .3f; a < L; a += .8f ) OF( f, WOODA, a - .06f, a + .06f, 0, .62f, EV - .22f, EV - .03f );
	// corner lookout above the kitchen
	Ex( 'N', -881.5f, 999.5f, 1005.5f, 78.6f, 83.2f, PLASTER, "sand", null, "sand", .3f ); foreach ( var f in new[] { FrS( 'N', -881.5f, 999.5f, 1005.5f ), FrS( 'S', -887.5f, 999.5f, 1005.5f ), FrS( 'E', 1005.5f, -887.5f, -881.5f ), FrS( 'W', 999.5f, -887.5f, -881.5f ) } ) { if ( f.n.y < .5f ) { B( "sand" ); FV( f, PLASTER, 0, 6, 0, 78.4f, 83.2f ); } Arcade( f, 0, 6, new[] { 1.4f, 3f, 4.6f }, .6f, 83.2f, 84.7f, 85.9f, .3f, PLASTER, "sand" ); B( "ashlar" ); OF( f, PLASTER, -.08f, 6.08f, 0, .1f, 83.1f, 83.3f ); } B( "base" ); Top( FLAG, 999.6f, 1005.4f, -887.4f, -881.6f, 83.2f ); Hip( 999.5f, 1005.5f, -887.5f, -881.5f, 86.1f, .6f, .45f, SLATE, "terrac", "ashlar" );
	Stack( 974, -894, .9f, 1.5f, 78.2f, 83.2f, PLASTER, "sand" ); Stack( 1004, -896, .9f, 1.5f, 78.2f, 82.4f, PLASTER, "sand" );
	// ground floor rooms, grand stair
	bld = "Casa ground"; const float yi0 = Y0 + T, yi1 = Y1 - T, xi0 = X0 + T, xi1 = X1 - T; Pt( 'E', 984, yi0, yi1, F - .1f, C, PLASTER, "cream", PLASTER, "cream", O( 'o', -896.6f, -893.4f, F, F + 2.9f, 1, "walnut" ), O( 'd', -886.4f, -886.4f, F, 0, 1, "wooden_door_01b" ) ); Pt( 'E', 994, yi0, yi1, F - .1f, C, PLASTER, "cream", PLASTER, "cream", O( 'o', -896.6f, -893.4f, F, F + 2.9f, 1, "walnut" ) );
	Pt( 'N', -890, xi0, 983.92f, F - .1f, C, PANELW, "walnut", PLASTER, "cream" ); Pt( 'N', -890, 994.08f, xi1, F - .1f, C, PLASTER, "cream", PLASTER, "cream", O( 'o', 996.6f, 999.6f, F, F + 2.7f, 1, "walnut" ) ); Pt( 'E', 974.3f, -889.92f, yi1, BF, C, PLASTER, "burgwall", PLASTER, "conc", O( 'o', -884.62f, -883.3f, F, F + 2.42f ) );
	B( "base" ); Top( HERR, xi0 - .1f, 984, yi0 - .1f, -890, F ); Top( CHEV, 974.3f, 984, -890, yi1 + .1f, F ); Holed( ( a, b, c, d ) => Top( CONCR, a, b, c, d, F ), xi0 - .1f, 974.3f, -890, yi1 + .1f, xi0 - .1f, 974.22f, -888.7f, -885.2f ); B( "marbleflat" ); Top( CHECK, 984, 994, yi0 - .1f, yi1 + .1f, F ); B( "base" ); Top( HERR, 994, xi1 + .1f, yi0 - .1f, -890, F ); B( "terrac" ); Top( FLAG, 994, xi1 + .1f, -890, yi1 + .1f, F );
	B( "linen" ); Holed( ( a, b, c, d ) => Under( PLASTER, a, b, c, d, C ), xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, 991.6f, 994, -890.65f, -884.2f );
	Flight( Fr( 993.92f, -884.4f, 0, 1 ), 0, 2.25f, F, 23, (L2 - F) / 23, .28f, TERRAZZO, "marbleflat" ); B( "black" ); Rail( V3( 991.72f, -884.7f, F + .2f ), V3( 991.72f, -890.3f, L2 - .15f ), .95f, .2f, true ); Rail( V3( 991.55f, -890.6f, L2 ), V3( 991.55f, -884.15f, L2 ), 1f, .2f, true ); Rail( V3( 991.55f, -884.15f, L2 ), V3( 993.9f, -884.15f, L2 ), 1f, .2f, true ); Lip( 991.6f, 994, -890.65f, -884.2f, C, L2, "walnut" );
	// upper floor
	bld = "Casa upper"; Pt( 'E', 984, yi0, yi1, L2 - .1f, C2, PLASTER, "cream", PLASTER, "cream", O( 'd', -895, -895, L2, 0, 1, "wooden_door_01b" ) ); Pt( 'E', 994, yi0, yi1, L2 - .1f, C2, PLASTER, "cream", PLASTER, "cream", O( 'd', -895, -895, L2, 0, 1, "wooden_door_01b" ), O( 'd', -882.55f, -882.55f, L2, 0, 1, "wooden_door_01b" ) ); Pt( 'N', -889, xi0, 983.92f, L2 - .1f, C2, WHITETILE, "base", PLASTER, "cream", O( 'd', 981.6f, 981.6f, L2, 0, 1, "wooden_door_01b" ) ); Pt( 'N', -889, 994.08f, xi1, L2 - .1f, C2, PLASTER, "cream", PLASTER, "cream" );
	B( "base" ); Holed( ( a, b, c, d ) => Top( BOARDS, a, b, c, d, L2 ), xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, 991.6f, 994, -890.65f, -884.2f ); Top( WHITETILE, xi0, 983.92f, -888.92f, yi1, L2 + .012f ); B( "linen" ); Under( PLASTER, xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, C2 );
	// basement shell: cellar and strong room, reached only by the hidden stair
	bld = "Casa cellar"; Ex( 'W', X0 + .1f, Y0, Y1, BF, BC, null, "ashlar", BRICK_OLD, "base", .3f ); Ex( 'S', Y0 + .1f, X0, 984, BF, BC, null, "ashlar", BRICK_OLD, "base", .3f ); Pt( 'E', 984, yi0, yi1, BF, BC, null, "conc", BRICK_OLD, "base" ); Pt( 'N', -890, 974.2f, 983.92f, BF, BC, CONCR, "conc", BRICK_OLD, "base", O( 'o', 978.4f, 979.8f, BF, BF + 2.08f, 1, "steel" ) ); Ex( 'N', yi1 + .02f, 974.3f, 984, BF, BC, null, "conc", CONCR, "conc", .02f ); Ex( 'E', 974.4f, -889.92f, yi1, BF, BC, CONCR, "conc", null, "conc", 0 );
	B( "base" ); Top( FLAG, xi0 - .1f, 984, yi0 - .1f, yi1, BF ); Under( BRICK_OLD, xi0 - .1f, 984, yi0 - .1f, -890, BC ); B( "conc" ); Under( CONCR, 974.4f, 984, -890, yi1, BC ); Holed( ( a, b, c, d ) => Under( CONCR, a, b, c, d, BC ), xi0, 974.22f, -890, yi1, xi0, 974.22f, -888.7f, -885.2f ); Lip( xi0, 974.22f, -888.7f, -885.2f, BC, F, "conc" ); Flight( Fr( xi0, -888.58f, 0, -1 ), 0, 1.78f, BF, 14, (F - BF) / 14, .26f, SETTS, "base" );
	// entrance steps, loggia, pool terrace
	bld = "Casa terrace"; B( "ashlar" ); Bx( STONE, 984.6f, 993.4f, Y1, -878.5f, 67.8f, F - .01f ); B( "marbleflat" ); Top( FLAG, 984.6f, 993.4f, Y1, -878.5f, F ); Flight( Fr( 992, -878.5f + 13 * .32f, 0, 1 ), 0, 6, PV, 14, (F - PV) / 14, .32f, TERRAZZO, "marbleflat" ); foreach ( float x in new[] { 985.2f, 992f } ) for ( int i = 0; i < 4; i++ ) { B( "ashlar" ); Bx( STONE, x, x + .8f, -878.5f + i * 1.08f, -878.5f + (i + 1) * 1.08f, 67.8f, F + .5f - i * .62f ); Bx( PLASTER, x - .06f, x + .86f, -878.5f + i * 1.08f, -878.5f + (i + 1) * 1.08f + .04f, F + .5f - i * .62f, F + .6f - i * .62f ); }
	foreach ( float x in new[] { 984.75f, 993.25f } ) Balus( V3( x, Y1 - 0f, F ), V3( x, -878.7f, F ), "ashlar", 1, 2.4f );
	{ var f = FrS( 'N', -878.6f, 985.6f, 992.4f ); Arcade( f, 0, 6.8f, new[] { 3.4f }, 1.7f, F, F + 2f, F + 4.4f, .45f, PLASTER, "sand" ); foreach ( var g in new[] { FrS( 'E', 992.4f, Y1, -878.6f ), FrS( 'W', 985.6f, Y1, -878.6f ) } ) Arcade( g, 0, 2.4f, new[] { 1.2f }, .8f, F, F + 2.2f, F + 4.4f, .45f, PLASTER, "sand" ); Hip( 985.6f, 992.4f, -881f, -878.6f, F + 4.6f, .35f, .5f, SLATE, "terrac", "ashlar" ); }
	const float LY = -904, PT = 69.55f; B( "ashlar" ); FV( FrS( 'S', LY, 974, 1004 ), STONE, 0, 30, 0, 67.8f, F ); FV( FrS( 'E', 1004, LY, Y0 ), STONE, 0, 5, 0, 67.8f, F ); FV( FrS( 'W', 974, LY, Y0 ), STONE, 0, 5, 0, 67.8f, F ); B( "terrac" ); Top( FLAG, 974, 1004, LY, Y0 + .02f, F ); Arcade( FrS( 'S', LY, 974, 1004 ), 0, 30, new[] { 2.4f, 6f, 9.6f, 15f, 20.4f, 24f, 27.6f }, 1.35f, F, F + 1.75f, F + 3.6f, .45f, PLASTER, "sand" ); foreach ( var g in new[] { FrS( 'E', 1004, LY + .45f, Y0 ), FrS( 'W', 974, LY + .45f, Y0 ) } ) Arcade( g, 0, 4.55f, new[] { 2.2f }, 1.35f, F, F + 1.75f, F + 3.6f, .45f, PLASTER, "sand" );
	B( "teak" ); Under( WOODA, 974, 1004, LY, Y0, F + 3.6f ); B( "ashlar" ); Bx( PLASTER, 973.85f, 1004.15f, LY - .15f, Y0, F + 3.6f, L2 - .02f ); B( "terrac" ); Top( FLAG, 973.9f, 1004.1f, LY - .1f, Y0 + .02f, L2 ); Balus( V3( 974.1f, LY + .1f, L2 ), V3( 1003.9f, LY + .1f, L2 ), "ashlar" ); Balus( V3( 1003.9f, LY + .1f, L2 ), V3( 1003.9f, Y0, L2 ), "ashlar", 1.05f, 5 ); Balus( V3( 974.1f, Y0, L2 ), V3( 974.1f, LY + .1f, L2 ), "ashlar", 1.05f, 5 );
	B( "ashlar" ); FV( FrS( 'S', -916.8f, 974, 1004 ), STONE, 0, 30, 0, 67.8f, PT ); FV( FrS( 'E', 1004, -916.8f, LY ), STONE, 0, 12.8f, 0, 67.8f, PT ); FV( FrS( 'W', 974, -916.8f, LY ), STONE, 0, 12.8f, 0, 67.8f, PT ); B( "terrac" ); Holed( ( a, b, c, d ) => Top( FLAG, a, b, c, d, PT ), 974, 1004, -916.8f, LY, 980, 998, -915, -908.6f ); Pool( 980, 998, -915, -908.6f, PT, 68.15f );
	Flight( Fr( 986, LY - 5 * .32f, 0, -1 ), 0, 6, PT, 6, (F - PT) / 6, .32f, TERRAZZO, "marbleflat" ); Balus( V3( 1003.8f, -916.6f, PT ), V3( 1003.8f, LY - .2f, PT ), "ashlar" ); Balus( V3( 974.2f, -906.4f, PT ), V3( 974.2f, -916.6f, PT ), "ashlar" ); Balus( V3( 974.2f, -916.6f, PT ), V3( 1003.8f, -916.6f, PT ), "ashlar" ); Flight( Fr( 974 - 7 * .32f, -904.1f, -1, 0 ), 0, 2f, PV - .04f, 8, (PT - PV + .04f) / 8, .32f, TERRAZZO, "marbleflat" );
	// coach house, three cars
	bld = "Casa garage"; const float GF = 68.2f; Ex( 'E', 967, -892, -876, 67.8f, 72, PLASTER, "sand", PLASTER, "white", .35f, O( 'G', -891, -887.6f, GF, GF + 2.7f, 1, "teak" ), O( 'G', -885.7f, -882.3f, GF, GF + 2.7f, 1, "teak" ), O( 'G', -880.4f, -877, GF, GF + 2.7f, 1, "teak" ) ); Ex( 'W', 958, -892, -876, 67.8f, 72, PLASTER, "sand", PLASTER, "white", .35f, O( 'w', -889, -887.6f, GF + 1.2f, GF + 2.5f, 2 ), O( 'w', -880.4f, -879, GF + 1.2f, GF + 2.5f, 2 ) ); Ex( 'N', -876, 958, 967, 67.8f, 72, PLASTER, "sand", PLASTER, "white", .35f, O( 'd', 962.5f, 962.5f, GF, 0, 1, "wooden_door_01b" ) ); Ex( 'S', -892, 958, 967, 67.8f, 72, PLASTER, "sand", PLASTER, "white", .35f );
	B( "conc" ); Top( CONCR, 958.2f, 967, -891.8f, -876.2f, GF ); B( "white" ); Under( PLASTER, 958.2f, 966.8f, -891.8f, -876.2f, 71.7f ); Hip( 958, 967, -892, -876, 72.2f, .5f, .42f, SLATE, "terrac", "ashlar" );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 3. Ashcombe House: classical stone house, x 872..906, y -800..-784, portico to the south, coach house on the motor court =================
{
	const float X0 = 872, X1 = 906, Y0 = -800, Y1 = -784, F = 69f, C = 72.8f, L2 = 73.2f, C2 = 76.6f, EV = 77.3f, T = .45f; fr_ = "cream"; tr_ = "lime"; dt_ = cream2; panelZ = F; const float yi0 = Y0 + T, yi1 = Y1 - T, xi0 = X0 + T, xi1 = X1 - T;
	(char, float, float, float, float, int, string, float) Wn( float c, float z, float h ) => O( 'W', c - .65f, c + .65f, z + .7f, z + h, 1 ); var fx = new[] { 874.2f, 877.4f, 880.6f, 897.4f, 900.6f, 903.8f };
	bld = "Ashcombe walls"; foreach ( var (s, c, a, b) in new[] { ('N', Y1, X0, X1), ('S', Y0, X0, X1), ('E', X1, Y0, Y1), ('W', X0, Y0, Y1) } )
	{
		bool ax = s is 'N' or 'S'; var pos = ax ? fx : new[] { -797.4f, -793.8f, -790.2f, -786.6f }; Ex( s, c, a, b, 67.8f, C + .2f, STONE, "lime", PANELW, "linen", T, pos.Select( p => Wn( p, F, 3.1f ) ).Concat( ax ? new[] { O( 'D', 889, 889, F ), O( 'g', 886.6f, 887.2f, F, F + DH ), O( 'g', 890.8f, 891.4f, F, F + DH ) } : Array.Empty<(char, float, float, float, float, int, string, float)>() ).ToArray() );
		Ex( s, c, a, b, C + .2f, EV, STONE, "lime", PLASTER, "linen", T, pos.Select( p => Wn( p, L2, 2.7f ) ).Concat( ax ? new[] { Wn( 885.6f, L2, 2.7f ), s == 'S' ? O( 'D', 889, 889, L2 ) : Wn( 889, L2, 2.7f ), Wn( 892.4f, L2, 2.7f ) } : Array.Empty<(char, float, float, float, float, int, string, float)>() ).ToArray() );
		var f = FrS( s, c, a, b ); B( "lime" ); foreach ( float q in new[] { .4f, b - a - .4f } ) { OF( f, PLASTER, q - .4f, q + .4f, 0, .13f, F + .1f, EV - .75f ); OF( f, PLASTER, q - .48f, q + .48f, 0, .2f, EV - 1.05f, EV - .75f ); }
	}
	B( "lime" ); var rg = Ring4( X0, X1, Y0, Y1 ); Sweep( PLASTER, new Vector2[] { new( 0, 67.8f ), new( .14f, 67.8f ), new( .14f, F - .1f ), new( .05f, F ), new( 0, F + .02f ) }, rg, true ); Sweep( PLASTER, new Vector2[] { new( 0, C + .05f ), new( .1f, C + .08f ), new( .1f, C + .3f ), new( 0, C + .4f ) }, rg, true ); Sweep( PLASTER, new Vector2[] { new( 0, EV - .7f ), new( .08f, EV - .65f ), new( .08f, EV - .35f ), new( .5f, EV - .18f ), new( .55f, EV + .05f ), new( .6f, EV + .12f ), new( 0, EV + .2f ) }, rg, true );
	for ( float a = .3f; a < 34; a += .7f ) foreach ( var f in new[] { FrS( 'N', Y1, X0, X1 ), FrS( 'S', Y0, X0, X1 ) } ) OF( f, PLASTER, a - .09f, a + .09f, .06f, .4f, EV - .36f, EV - .18f );
	bld = "Ashcombe roof"; Hip( X0, X1, Y0, Y1, EV + .3f, .3f, .62f, SLATE, "slate", "lime" ); foreach ( float x in new[] { 877.4f, 883f, 895f, 900.6f } ) foreach ( var (y, s) in new[] { (Y0 + .9f, 'S'), (Y1 - .9f, 'N') } )
	{	// dormers
		var f = FrS( s, y, x - .8f, x + .8f ); float z = EV + .9f; B( "lime" ); OB( f, PLASTER, 0, .22f, -2.4f, 0, z, z + 1.6f ); OB( f, PLASTER, 1.38f, 1.6f, -2.4f, 0, z, z + 1.6f ); OB( f, PLASTER, .22f, 1.38f, -.4f, -.05f, z, z + .2f ); WinC( f, .22f, 1.38f, z + .2f, z + 1.6f, "cream", 2, .1f ); B( "lime" ); FQ( f, PLASTER, V3( -.1f, .05f, z + 1.6f ), V3( 1.7f, .05f, z + 1.6f ), V3( .8f, .05f, z + 2.2f ) ); B( "slate" ); FQ( f, SLATE, V3( -.15f, -3.6f, z + 1.58f ), V3( -.15f, .1f, z + 1.58f ), V3( .8f, .1f, z + 2.24f ), V3( .8f, -3.6f, z + 2.24f ) ); FQ( f, SLATE, V3( 1.75f, .1f, z + 1.58f ), V3( 1.75f, -3.6f, z + 1.58f ), V3( .8f, -3.6f, z + 2.24f ), V3( .8f, .1f, z + 2.24f ) );
	}
	Stack( 879, -792, 1.6f, .9f, EV + 2, EV + 7, STONE, "lime" ); Stack( 899, -792, 1.6f, .9f, EV + 2, EV + 7, STONE, "lime" );
	// portico with balcony
	bld = "Ashcombe portico"; B( "lime" ); Bx( STONE, 882.6f, 895.4f, -804.4f, Y0, 67.8f, F - .01f ); B( "marbleflat" ); Top( FLAG, 882.6f, 895.4f, -804.4f, Y0 + .02f, F ); Flight( Fr( 883, -804.4f - 4 * .36f, 0, -1 ), 0, 12, PV, 5, (F - PV) / 5, .36f, TERRAZZO, "marbleflat" );
	foreach ( float x in new[] { 883.6f, 887f, 891f, 894.4f } ) { B( "lime" ); Bx( PLASTER, x - .5f, x + .5f, -804.2f, -803.2f, F, F + .22f ); Bx( PLASTER, x - .46f, x + .46f, -804.16f, -803.24f, L2 - .72f, L2 - .55f ); B( "limer" ); Lathe( PLASTER, V3( x, -803.7f, F ), 18, (.46f, .22f), (.46f, .32f), (.38f, .42f), (.31f, 3.3f), (.42f, 3.48f) ); }
	B( "lime" ); Bx( PLASTER, 882.9f, 895.1f, -804.3f, Y0, L2 - .55f, L2 - .02f ); Sweep( PLASTER, new Vector2[] { new( 0, L2 - .22f ), new( .22f, L2 - .12f ), new( .26f, L2 + .02f ), new( 0, L2 + .03f ) }, new Vector2[] { new( 882.9f, Y0 ), new( 882.9f, -804.3f ), new( 895.1f, -804.3f ), new( 895.1f, Y0 ) } ); B( "base" ); Top( FLAG, 882.9f, 895.1f, -804.3f, Y0 + .02f, L2 ); Balus( V3( 883, -804.1f, L2 ), V3( 895, -804.1f, L2 ), "lime" ); Balus( V3( 895, -804.1f, L2 ), V3( 895, Y0, L2 ), "lime", 1.05f, 5 ); Balus( V3( 883, Y0, L2 ), V3( 883, -804.1f, L2 ), "lime", 1.05f, 5 );
	{ var f = FrS( 'S', Y0 - .02f, 883.6f, 894.4f ); B( "lime" ); OF( f, PLASTER, 0, 10.8f, 0, .3f, EV + .1f, EV + .5f ); FQ( f, PLASTER, V3( .2f, .2f, EV + .5f ), V3( 10.6f, .2f, EV + .5f ), V3( 5.4f, .2f, EV + 2.9f ) ); Bar( PLASTER, At( f, -.1f, .15f, EV + .55f ), At( f, 5.4f, .15f, EV + 3.05f ), .5f, .3f ); Bar( PLASTER, At( f, 10.9f, .15f, EV + .55f ), At( f, 5.4f, .15f, EV + 3.05f ), .5f, .3f ); Tube( PLASTER, At( f, 5.4f, .2f, EV + 1.35f ), At( f, 5.4f, .28f, EV + 1.35f ), .55f, .5f, 20 ); B( "slate" ); foreach ( int s in new[] { -1, 1 } ) { var p = new[] { V3( 5.4f + s * 5.7f, .35f, EV + .6f ), V3( 5.4f + s * 5.7f, -5f, EV + .6f ), V3( 5.4f, -5f, EV + 3.2f ), V3( 5.4f, .35f, EV + 3.2f ) }; FQ( f, SLATE, s > 0 ? p : p.Reverse().ToArray() ); } }
	// rooms, all empty: ballroom west, hall with stair, drawing room and kitchen east
	bld = "Ashcombe ground"; Pt( 'E', 883.5f, yi0, yi1, F - .1f, C, PANELW, "linen", PANELW, "linen", O( 'D', -787.4f, -787.4f, F ) ); Pt( 'E', 894.5f, yi0, yi1, F - .1f, C, PANELW, "linen", PANELW, "linen", O( 'D', -796, -796, F ), O( 'd', -787.6f, -787.6f, F ) ); Pt( 'N', -791.6f, 894.58f, xi1, F - .1f, C, PLASTER, "linen", PANELW, "linen", O( 'd', 896.4f, 896.4f, F ) );
	B( "base" ); Top( HERR, xi0 - .1f, 883.5f, yi0 - .1f, yi1 + .1f, F ); Top( CHEV, 894.5f, xi1 + .1f, yi0 - .1f, -791.6f, F ); B( "marbleflat" ); Top( CHECK, 883.5f, 894.5f, yi0 - .2f, yi1 + .2f, F ); B( "render" ); Top( TERRAZZO, 894.5f, xi1 + .1f, -791.6f, yi1 + .1f, F ); B( "linen" ); Holed( ( a, b, c, d ) => Under( SMOOTH, a, b, c, d, C ), xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, 883.58f, 885.95f, -797.2f, -790.4f );
	Flight( Fr( 883.6f, -797, 0, -1 ), 0, 2.25f, F, 24, (L2 - F) / 24, .28f, TERRAZZO, "marbleflat" ); B( "black" ); Rail( V3( 885.82f, -796.7f, F + .2f ), V3( 885.82f, -790.8f, L2 - .15f ), .95f, .2f, true ); Rail( V3( 886, -797.25f, L2 ), V3( 886, -790.45f, L2 ), 1, .2f, true ); Rail( V3( 883.62f, -797.25f, L2 ), V3( 886, -797.25f, L2 ), 1, .2f, true ); Lip( 883.58f, 885.95f, -797.2f, -790.4f, C, L2, "linen" );
	bld = "Ashcombe upper"; Pt( 'E', 883.5f, yi0, yi1, L2 - .1f, C2, PLASTER, "linen", PLASTER, "linen", O( 'd', -787, -787, L2 ), O( 'd', -798.45f, -798.45f, L2 ) ); Pt( 'E', 894.5f, yi0, yi1, L2 - .1f, C2, PLASTER, "linen", PLASTER, "linen", O( 'd', -787, -787, L2 ), O( 'd', -796, -796, L2 ) ); Pt( 'N', -792, xi0, 883.42f, L2 - .1f, C2, PLASTER, "linen", PLASTER, "linen" ); Pt( 'N', -792, 894.58f, xi1, L2 - .1f, C2, PLASTER, "linen", PLASTER, "linen" );
	B( "base" ); Holed( ( a, b, c, d ) => Top( BOARDS, a, b, c, d, L2 ), xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, 883.58f, 885.95f, -797.2f, -790.4f ); B( "linen" ); Under( SMOOTH, xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, C2 );
	bld = "Ashcombe terrace"; B( "lime" ); Bx( STONE, 880, 898, Y1, -778, 67.8f, F - .01f ); B( "base" ); Top( FLAG, 880, 898, Y1 - .02f, -778, F ); Flight( Fr( 892, -778 + 4 * .36f, 0, 1 ), 0, 6, PV, 5, (F - PV) / 5, .36f, TERRAZZO, "marbleflat" ); Balus( V3( 886, -778.2f, F ), V3( 880.2f, -778.2f, F ), "lime" ); Balus( V3( 897.8f, -778.2f, F ), V3( 892, -778.2f, F ), "lime" ); Balus( V3( 880.2f, -778.2f, F ), V3( 880.2f, Y1, F ), "lime" ); Balus( V3( 897.8f, Y1, F ), V3( 897.8f, -778.2f, F ), "lime" );
	bld = "Ashcombe coach house"; const float GF = 68.2f; Ex( 'E', 862, -822, -804, 67.8f, 72.2f, STONE, "lime", PLASTER, "white", .4f, O( 'G', -821.2f, -817.8f, GF, GF + 2.8f, 1, "green" ), O( 'G', -816.9f, -813.5f, GF, GF + 2.8f, 1, "green" ), O( 'G', -812.5f, -809.1f, GF, GF + 2.8f, 1, "green" ), O( 'G', -808.2f, -804.8f, GF, GF + 2.8f, 1, "green" ) ); Ex( 'W', 852, -822, -804, 67.8f, 72.2f, STONE, "lime", PLASTER, "white", .4f, O( 'W', -818, -816.7f, GF + 1.1f, GF + 2.7f ), O( 'W', -809.3f, -808, GF + 1.1f, GF + 2.7f ) );
	Ex( 'N', -804, 852, 862, 67.8f, 72.2f, STONE, "lime", PLASTER, "white", .4f, O( 'd', 857, 857, GF ) ); Ex( 'S', -822, 852, 862, 67.8f, 72.2f, STONE, "lime", PLASTER, "white", .4f, O( 'W', 856.3f, 857.7f, GF + 1.1f, GF + 2.7f ) ); B( "conc" ); Top( CONCR, 852.2f, 862, -821.8f, -804.2f, GF ); B( "white" ); Under( PLASTER, 852.2f, 861.8f, -821.8f, -804.2f, 71.9f ); Hip( 852, 862, -822, -804, 72.4f, .35f, .6f, SLATE, "slate", "lime" ); B( "lime" ); Bx( PLASTER, 856.1f, 857.9f, -813.9f, -812.1f, 74.6f, 76.6f ); B( "copperr" ); Lathe( METAL, V3( 857, -813, 76.6f ), 12, (1.2f, 0), (.95f, .4f), (.5f, .8f), (.08f, 1.1f), (.02f, 2f) );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 4. The Meridian: four storeys, x 906..938, y -907..-881 =================
const float MF = 68.3f, MH = 3.6f;
{
	fr_ = "black"; tr_ = null; dt_ = walnut; const float T = .35f; const float roofZ = MF + 4 * MH, coreT = roofZ + 2.95f;
	for ( int k = 0; k < 4; k++ )
	{
		float z = MF + k * MH, zc = z + 3.2f, zt = z + MH; var (x0, x1, y0) = k == 0 ? (910f, 934f, -903f) : k == 3 ? (910.5f, 933.5f, -901f) : (908f, 936f, -905f); const float y1 = -881f; bld = $"Meridian {k}"; float w = (x1 - x0 - 3.2f) / 3; string mo = k == 0 ? STONE : k == 3 ? WOODA : PLASTER, so = k == 0 ? "dark" : k == 3 ? "oak" : "render", wl = k == 3 ? "linen" : "white";
		Ex( 'S', y0, x0, x1, z - (k == 0 ? .5f : .35f), zt - .35f, mo, so, PLASTER, wl, T, Enumerable.Range( 0, 3 ).Select( i => O( 's', x0 + .8f + i * (w + .8f), x0 + .8f + i * (w + .8f) + w, z, z + 2.9f, 1 ) ).ToArray() );
		foreach ( var (s, c) in new[] { ('E', x1), ('W', x0) } ) Ex( s, c, y0, y1, z - (k == 0 ? .5f : .35f), zt - .35f, mo, so, PLASTER, wl, T, O( 'g', y0 + 1, y0 + 7.5f, z, z + 2.9f, 3 ), O( 'w', -888.4f, -884.4f, z + .9f, z + 2.6f, 3 ) );
		Ex( 'N', y1, x0, x1, z - (k == 0 ? .5f : .35f), zt - .35f, mo, so, PLASTER, wl, T, k == 0 ? new[] { O( 'D', 913.4f, 913.4f, z ), O( 'g', 910.6f, 911.8f, z, z + DH ), O( 'g', 915, 916.6f, z, z + DH ), O( 'w', 928, 932, z + .9f, z + 2.6f, 3 ) } : new[] { O( 'w', x0 + 1.6f, x0 + 6f, z + .7f, z + 2.6f, 3 ), O( 'w', x1 - 6f, x1 - 1.6f, z + .7f, z + 2.6f, 3 ), O( 'w', 919, 920.8f, z + 2.35f, z + 3.2f, 1, FROST ) } );
		var ap = k < 3; B( k == 0 ? "render" : "base" ); Holed( ( a, b, c, d ) => Top( k == 0 ? TERRAZZO : k == 3 ? CHEV : BOARDS, a, b, c, d, z ), x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, 918.1f, 921.7f, -886.7f, -881.3f ); B( wl ); Holed( ( a, b, c, d ) => Under( PLASTER, a, b, c, d, zc ), x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, 918.1f, 921.7f, -886.7f, -881.3f );
		if ( k > 0 ) { Pt( 'E', 916, -890.42f, -881.35f, z - .1f, zc, PLASTER, wl, PLASTER, wl ); Pt( 'E', 928, -890.42f, -881.35f, z - .1f, zc, PLASTER, wl, PLASTER, wl ); }
		Pt( 'N', -890.5f, x0 + T, x1 - T, z - .1f, zc, PLASTER, wl, PLASTER, wl, k == 0 ? new[] { O( 'D', 922, 922, z ) } : new[] { O( 'D', 922, 922, z ), O( 'd', 913.6f, 913.6f, z, 0, 1, "wooden_door_01d" ), O( 'o', 929.2f, 932.6f, z, z + 2.7f ) } );
		if ( k > 0 ) Pt( 'N', -885.6f, x0 + T, 915.92f, z - .1f, zc, WHITETILE, "base", PLASTER, wl, O( 'd', 914.6f, 914.6f, z, 0, 1, "wooden_door_01d" ) );
		// white slab bands and balconies
		B( "render" ); var (b0, b1, bs) = k == 0 ? (909.4f, 934.6f, -903.6f) : k == 3 ? (908f, 936f, -905f) : (906f, 938f, -907f); float bn = k is 1 or 2 ? k == 1 ? -893f : -899f : y1 + .15f;
		if ( k > 0 ) { Bx( PLASTER, b0, b1, bs, y0, z - .4f, z - .012f ); Bx( PLASTER, b0, x0, y0, bn, z - .4f, z - .012f ); Bx( PLASTER, x1, b1, y0, bn, z - .4f, z - .012f ); B( "base" ); Top( FLAG, b0, b1, bs, y0 + .1f, z ); Top( FLAG, b0, x0 + .1f, y0, bn, z ); Top( FLAG, x1 - .1f, b1, y0, bn, z ); GR( V3( b0 + .08f, bs + .08f, z ), V3( b1 - .08f, bs + .08f, z ) ); GR( V3( b0 + .08f, bn, z ), V3( b0 + .08f, bs + .08f, z ) ); GR( V3( b1 - .08f, bs + .08f, z ), V3( b1 - .08f, bn, z ) ); GR( V3( x0, bn - .05f, z ), V3( b0 + .08f, bn - .05f, z ) ); GR( V3( b1 - .08f, bn - .05f, z ), V3( x1, bn - .05f, z ) ); }
		B( "render" ); foreach ( var (s, c, a, b) in new[] { ('N', y1, x0, x1), ('E', x1, y0, y1), ('W', x0, y0, y1), ('S', y0, x0, x1) } ) OB( FrS( s, c, a, b ), PLASTER, -.15f, b - a + .15f, -.35f, .15f, zt - .36f, zt - .005f );
	}
	bld = "Meridian core"; (char, float, float, float, float, int, string, float)[] sd = Enumerable.Range( 0, 5 ).Select( k => O( 'd', 919.9f, 919.9f, MF + k * MH, 0, 1, "metaldoor03a" ) ).ToArray(); dt_ = cream2;
	Pt( 'N', -886.7f, 918.02f, 926.08f, MF - .1f, coreT, PLASTER, "linen", WOODA, "oak", sd ); foreach ( float x in new[] { 918.1f, 921.7f, 926f } ) Pt( 'E', x, -886.62f, -881.35f, MF - .1f, coreT, PLASTER, "linen", PLASTER, "linen" ); Ex( 'N', -881, 918.02f, 926.08f, roofZ - .01f, coreT, PLASTER, "render", PLASTER, "linen", T );
	B( "conc" ); Top( CONCR, 918.1f, 921.7f, -886.7f, -881.3f, MF ); for ( int k = 0; k < 4; k++ ) Turn( 918.2f, 921.6f, -886.6f, -881.36f, MF + k * MH, MH / 20, 1 ); B( "black" ); Rail( V3( 918.2f, -885.22f, roofZ ), V3( 919.85f, -885.22f, roofZ ), 1, .25f ); B( "render" ); Bx( PLASTER, 917.6f, 926.5f, -887.2f, -880.6f, coreT, coreT + .3f ); B( "linen" ); Under( PLASTER, 918.1f, 926, -886.7f, -881.2f, coreT - .01f );
	for ( int k = 0; k < 4; k++ ) { float z = MF + k * MH; var f = FrS( 'S', -886.78f, 921.9f, 926 ); foreach ( float a in new[] { 1.05f, 3.0f } ) { B( "steel" ); OF( f, METAL, a - .75f, a - .55f, 0, .06f, z, z + 2.3f ); OF( f, METAL, a + .55f, a + .75f, 0, .06f, z, z + 2.3f ); OF( f, METAL, a - .75f, a + .75f, 0, .06f, z + 2.12f, z + 2.35f ); B( "alu" ); FV( f, METAL, a - .55f, a - .005f, .02f, z, z + 2.12f ); FV( f, METAL, a + .005f, a + .55f, .02f, z, z + 2.12f ); } }
	bld = "Meridian roof"; const float RX0 = 910.5f, RX1 = 933.5f, RY0 = -901f; B( "render" ); foreach ( var (a, b, c, d) in new[] { (909.3f, 934.7f, -902.6f, RY0), (909.3f, RX0, RY0, -880f), (RX1, 934.7f, RY0, -880f), (RX0, RX1, -881f, -880f) } ) Bx( PLASTER, a, b, c, d, roofZ - .36f, roofZ - .012f ); B( "teak" ); Holed( ( a, b, c, d ) => Top( BOARDS, a, b, c, d, roofZ ), 909.3f, 934.7f, -902.6f, -880f, 918.02f, 926.08f, -886.78f, -881f );
	GR( V3( 909.5f, -902.4f, roofZ ), V3( 934.5f, -902.4f, roofZ ) ); GR( V3( 934.5f, -902.4f, roofZ ), V3( 934.5f, -880.2f, roofZ ) ); GR( V3( 909.5f, -880.2f, roofZ ), V3( 909.5f, -902.4f, roofZ ) ); GR( V3( 917.6f, -880.2f, roofZ ), V3( 909.5f, -880.2f, roofZ ) ); GR( V3( 934.5f, -880.2f, roofZ ), V3( 926.5f, -880.2f, roofZ ) );
	// entrance canopy
	bld = "Meridian 0"; B( "render" ); Bx( PLASTER, 910, 917.4f, -881, -877, MF + 3f, MF + 3.3f ); B( "oak" ); Under( WOODA, 910, 917.4f, -881, -877, MF + 2.99f ); B( "steel" ); foreach ( float x in new[] { 910.4f, 917f } ) Tube( METAL, V3( x, -877.4f, 68 ), V3( x, -877.4f, MF + 3 ), .08f, -1, 12 ); B( "render" ); Bx( TERRAZZO, 909, 918.4f, -881, -876.4f, 67.9f, MF - .005f );
}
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
return new { faceTotal, counts, texts, doorCount, lampCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };

