// Sable Heights: gated seaside quarter. Gatehouse, modern villa, Mediterranean mansion (hidden cellar), classical stone house, penthouse block,
// boutique parade, promenade with a pergola terrace, tennis court and one empty estate plot. Frames as in dt_hotel.cs: a right along a facade, d outward, z up. Metres.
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
const string PINE = "pine_shrub_tall_a", HEDGE = "beech_hedge_40x128", PLB = "plasterbark", TERRA = "@pantile";
await Mats( PLB );
await Models( $@"{ARMCH} {CHAIR} {WCHAIR} {TV} {DLAMP} {PIC1} {PIC2} {BATH} {WC} {SINK} {TOWEL} {FR1} {FRM} {FR2} {BENCH} {TILL} {SECL} {SOFA2}
	wooden_door_01a wooden_door_01b wooden_door_01d metaldoor03a metaldoor04a wardrobe01 wooden_desk_01 cabinet_a3 coffeetablea tablerounda fridge pendant_light sconce_wall_light star_bin oak_tree_3 models/ironvale_kit/oak_tree_street_round.vmdl weed_tree_small {HEDGE} beech_hedge_40x64 beech_bush_regular_small beech_shrub_tall_small beech_shrub_wide_small summer_flowers_01 summer_flowers_02 summer_flowers_03 {PINE} pine_shrub_wide book_01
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
{	// zc ceiling, z height of the lights. Casa Miralta: iron candle rings; Ashcombe: branched brass
	bool casa = bld.StartsWith( "Casa" ); HangAny( casa ? r >= .9f ? "light_ring" : "light_ring_small" : r >= .8f ? "light_arms" : "light_arms_small", V3( x, y, zc ), zc - z + .5f, root );
}
// Light fixtures are kit models (kit_light.py). n = direction away from the wall.
void WallLight( string id, Vector3 at, Vector3 n, string version = null, float scale = 1 ) => KitPut( id, at, MathF.Atan2( n.y, n.x ) * 57.29578f + 90, root, version, scale, null, false );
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

// ================= 1. Villa Maris: glass and stone, x 851..893, y -911.4..-874 =================
{
	const float F = 69.5f, C = 72.8f, L2 = 73.1f, C2 = 76.1f, GF = 68.16f; fr_ = "black"; tr_ = null; dt_ = walnut;
	bld = "Villa base"; B( "dark" ); FV( FrS( 'S', -910, 862, 893 ), SETTS, 0, 4, 0, 67.8f, F ); FV( FrS( 'S', -910, 862, 893 ), SETTS, 24, 31, 0, 67.8f, F ); FV( FrS( 'S', -910, 862, 893 ), SETTS, 4, 24, 0, 67.8f, F - .08f ); FV( FrS( 'E', 893, -910, -874 ), SETTS, 0, 36, 0, 67.8f, F ); FV( FrS( 'N', -874, 862, 893 ), SETTS, 0, 31, 0, 67.8f, F ); FV( FrS( 'W', 862, -910, -892 ), SETTS, 0, 18, 0, 67.8f, F ); FV( FrS( 'W', 862, -877, -874 ), SETTS, 0, 3, 0, 67.8f, F );
	B( "render" ); foreach ( var (a, b, c, d) in new[] { (862f, 893f, -877f, -874f), (884f, 893f, -892f, -877f), (862f, 893f, -902f, -892f), (862f, 866f, -910f, -902f), (886f, 893f, -910f, -902f), (866f, 886f, -910f, -909.7f) } ) Top( TERRAZZO, a, b, c, d, c == -910f && d == -909.7f ? F - .08f : F );
	Pool( 866, 886, -909.7f, -902, F, 68.15f, true ); B( "dark" ); Bx( SETTS, 865, 887, -911.6f, -911.35f, 67.8f, 68.5f ); Bx( SETTS, 865, 865.25f, -911.35f, -910, 67.8f, 68.5f ); Bx( SETTS, 886.75f, 887, -911.35f, -910, 67.8f, 68.5f ); B( "water" ); Top( GLASS, 865.25f, 886.75f, -911.35f, -910, 68.42f ); B( "poolb" ); FV( FrS( 'S', -910.02f, 866, 886 ), WALLTILE, 0, 20, 0, 68.3f, F - .08f );
	Flight( Fr( 870, -874 + 7 * .34f, 0, 1 ), 0, 4, PV, 8, (F - PV) / 8, .34f, TERRAZZO, "render" ); Flight( Fr( 893 + 7 * .34f, -898, 1, 0 ), 0, 2.4f, PV - .04f, 8, (F - PV + .04f) / 8, .34f, TERRAZZO, "render" );
	foreach ( var (a, b) in new[] { (V3( 892.9f, -909.9f, F ), V3( 892.9f, -898.1f, F )), (V3( 892.9f, -895.5f, F ), V3( 892.9f, -874.1f, F )), (V3( 862.1f, -909.9f, F ), V3( 865.6f, -909.9f, F )), (V3( 886.4f, -909.9f, F ), V3( 892.9f, -909.9f, F )), (V3( 862.1f, -892.4f, F ), V3( 862.1f, -909.9f, F )), (V3( 862.1f, -874.1f, F ), V3( 865.9f, -874.1f, F )), (V3( 870.1f, -874.1f, F ), V3( 892.9f, -874.1f, F )) } ) GR( a, b );
	// ground floor
	bld = "Villa ground"; const float W0 = 72.95f; Ex( 'S', -892, 862, 884, F - .1f, W0, STONE, "greystone", PLB, "linen", .35f, O( 's', 863, 872.6f, F, 72.6f, 2 ), O( 's', 873.4f, 883.2f, F, 72.6f, 2 ) );
	Ex( 'E', 884, -892, -877, F - .1f, W0, STONE, "greystone", PLB, "linen", .35f, O( 'g', -891, -886, F, 72.6f, 3 ), O( 'w', -883, -879, F + 1.1f, F + 2.5f, 3 ) ); Ex( 'N', -877, 862, 884, F - .1f, W0, STONE, "greystone", PLB, "linen", .35f, O( 'D', 867.6f, 867.6f, F ), O( 'g', 869.4f, 870.2f, F, F + DH ), O( 'w', 871.4f, 872.8f, F + 1.7f, F + 2.5f, 1, FROST ), O( 'w', 875, 883, F + 1.15f, F + 2.3f, 5 ) );
	Ex( 'W', 862, -892, -877, 67.8f, W0, PLB, "white", PLB, "linen", .35f, O( 'd', -889, -889, F, 0, 1, "metaldoor03a" ) );
	Pt( 'N', -884.5f, 862.35f, 883.65f, F - .1f, C, PLB, "linen", PLB, "linen", O( 'o', 865, 869.4f, F, F + 2.75f ), O( 'o', 875, 882, F, F + 2.75f ) ); Pt( 'E', 870.6f, -884.42f, -877.35f, F - .1f, C, PLB, "linen", PLB, "linen", O( 'd', -881, -881, F, 0, 1, "wooden_door_01d" ) ); Pt( 'E', 873.6f, -884.42f, -877.35f, F - .1f, C, PLB, "linen", PLB, "linen" );
	B( "base" ); Top( HERR, 862.3f, 883.8f, -891.8f, -884.5f, F + .012f ); Top( BOARDS, 862.3f, 870.6f, -884.5f, -877.2f, F + .012f ); Top( WHITETILE, 870.6f, 873.6f, -884.5f, -877.2f, F + .012f ); B( "render" ); Top( TERRAZZO, 873.6f, 883.8f, -884.5f, -877.2f, F + .012f ); B( "render" ); Holed( ( a, b, c, d ) => Under( PLB, a, b, c, d, C ), 862.3f, 883.7f, -891.7f, -877.3f, 862.35f, 864.15f, -883.95f, -878.35f );
	Flight( Fr( 864.1f, -878.6f, 0, 1 ), 0, 1.75f, F + .012f, 20, (L2 - F) / 20, .28f, BOARDS, "base" ); GR( V3( 864.18f, -878.3f, L2 ), V3( 864.18f, -883.9f, L2 ) ); GR( V3( 862.36f, -878.3f, L2 ), V3( 864.18f, -878.3f, L2 ) ); B( "black" ); Rail( V3( 864.14f, -878.9f, F + .2f ), V3( 864.14f, -883.5f, L2 - .15f ), .95f, .3f ); Lip( 862.35f, 864.15f, -883.95f, -878.35f, C, L2, "white" );
	// garage for three cars
	bld = "Villa garage"; Ex( 'N', -877, 851, 862, 67.8f, 73.2f, STONE, "greystone", PLB, "white", .35f, O( 'G', 851.7f, 854.6f, GF, GF + 2.7f ), O( 'G', 855.05f, 857.95f, GF, GF + 2.7f ), O( 'G', 858.4f, 861.3f, GF, GF + 2.7f ) ); Ex( 'W', 851, -892, -877, 67.8f, 73.2f, STONE, "greystone", PLB, "white", .35f, O( 'w', -889, -880, GF + 2.9f, GF + 3.7f, 5 ) ); Ex( 'S', -892, 851, 862, 67.8f, 73.2f, STONE, "greystone", PLB, "white", .35f, O( 'd', 853, 853, GF, 0, 1, "metaldoor04a", 0 ), O( 'w', 855.5f, 860.5f, GF + 2.9f, GF + 3.7f, 3 ) );
	B( "conc" ); Top( CONCR, 851.3f, 861.7f, -891.7f, -877, GF ); B( "white" ); Under( PLB, 851.3f, 862, -891.7f, -877.3f, C ); Bx( CONCR, 860.4f, 861.65f, -890, -888, GF, F ); Flight( Fr( 860.4f - 7 * .28f, -888, -1, 0 ), 0, 2, GF, 8, (F - GF) / 8, .28f, CONCR, "conc" ); B( "black" ); Rail( V3( 860.4f, -887.96f, F ), V3( 861.6f, -887.96f, F ), 1, .2f );
	B( "lawn2" ); Top( GRASS, 851.3f, 860, -891.7f, -877.3f, 73.12f ); Coping( Ring4( 851, 862, -892, -877 ), 73.2f, "alu", PLAIN, .35f, .05f, true );
	// upper floor: white frame that oversails terrace, entrance and outdoor kitchen
	bld = "Villa upper"; const float UB = 72.85f, UT = 76.4f; B( "oak" ); foreach ( var (a, b, c, d) in new[] { (860f, 889f, -894.5f, -892f), (860f, 889f, -877f, -876.2f), (884f, 889f, -892f, -877f) } ) Under( WOODA, a, b, c, d, UB );
	Ex( 'S', -894.5f, 860, 889, UB, UT, PLB, "render", PLB, "linen", .35f, O( 's', 861, 868.2f, L2, L2 + 2.75f, 1 ), O( 'w', 870.6f, 873.6f, L2 + 1.2f, L2 + 2.6f, 2, FROST ), O( 's', 876.2f, 888.2f, L2, L2 + 2.75f, 2 ) ); Ex( 'N', -876.2f, 860, 889, UB, UT, PLB, "render", PLB, "linen", .35f, O( 'g', 861.4f, 867.6f, L2 + .25f, L2 + 2.75f, 4 ), O( 'w', 871, 877.6f, L2 + .8f, L2 + 2.5f, 3 ), O( 'w', 880.4f, 887, L2 + .8f, L2 + 2.5f, 3 ) );
	Ex( 'E', 889, -894.5f, -876.2f, UB, UT, PLB, "render", PLB, "linen", .35f, O( 'g', -893.4f, -886.6f, L2, L2 + 2.75f, 3 ), O( 'g', -884, -882.8f, L2, L2 + 2.75f, 1 ) ); Ex( 'W', 860, -894.5f, -876.2f, UB, UT, PLB, "render", PLB, "linen", .35f, O( 'w', -885.4f, -880, L2 + .3f, L2 + 2.6f, 4 ) );
	B( "render" ); Bx( PLB, 859.9f, 889.1f, -896.3f, -894.5f, UB, L2 - .01f ); GR( V3( 860, -896.2f, L2 ), V3( 889, -896.2f, L2 ) ); GR( V3( 860.05f, -894.5f, L2 ), V3( 860.05f, -896.2f, L2 ) ); GR( V3( 888.95f, -896.2f, L2 ), V3( 888.95f, -894.5f, L2 ) ); B( "deck" ); Top( OLDBOARDS, 860, 889, -896.2f, -894.4f, L2 );
	Pt( 'E', 869, -894.15f, -876.55f, L2 - .1f, C2, PLB, "linen", PLB, "linen", O( 'o', -884.2f + .08f, -882.6f - .08f, L2, L2 + 2.6f ) ); Pt( 'N', -886, 860.35f, 868.92f, L2 - .1f, C2, PLB, "linen", PLB, "linen", O( 'o', 864.6f, 868, L2, L2 + 2.6f ) ); Pt( 'N', -882.6f, 869.08f, 888.65f, L2 - .1f, C2, PLB, "linen", PLB, "linen", O( 'd', 873, 873, L2, 0, 1, "wooden_door_01d" ), O( 'd', 884, 884, L2, 0, 1, "wooden_door_01d" ) );
	Pt( 'N', -884.2f, 869.08f, 888.65f, L2 - .1f, C2, PLB, "linen", PLB, "linen", O( 'd', 870.8f, 870.8f, L2, 0, 1, "wooden_door_01d", -95 ), O( 'd', 878, 878, L2, 0, 1, "wooden_door_01d", -95 ) ); Pt( 'E', 875, -894.15f, -884.28f, L2 - .1f, C2, PLB, "linen", WHITETILE, "base", O( 'd', -886.4f, -886.4f, L2, 0, 1, "wooden_door_01d" ) ); Pt( 'E', 879, -882.52f, -876.55f, L2 - .1f, C2, PLB, "linen", PLB, "linen" );
	B( "base" ); Holed( ( a, b, c, d ) => Top( BOARDS, a, b, c, d, L2 ), 860.2f, 888.8f, -894.3f, -876.4f, 862.35f, 864.15f, -883.95f, -878.35f ); Top( WHITETILE, 869.08f, 874.92f, -894.2f, -884.28f, L2 + .012f ); B( "render" ); Under( PLB, 860.2f, 888.8f, -894.3f, -876.4f, C2 );
	Bx( PLASTER, 859.2f, 889.8f, -895.9f, -875.4f, UT, UT + .3f ); B( "alu" ); Bx( METAL, 859.14f, 889.86f, -895.96f, -875.34f, UT + .3f, UT + .36f ); B( "base" ); Top( BITUMEN, 859.6f, 889.4f, -895.5f, -875.8f, UT + .37f ); B( "steel" ); foreach ( float y in new[] { -893.9f, -877f } ) Tube( METAL, V3( 888.3f, y, F ), V3( 888.3f, y, UB ), .11f, -1, 14 );
	Stack( 859, -889.4f, 1.3f, 3, 73.1f, 78f, SETTS, "dark" ); B( "navy" ); for ( int i = 0; i < 8; i++ ) { float x = 868 + i * 1.9f; Quad( PLAIN, V3( x, -890, UT + .5f ), V3( x + 1.7f, -890, UT + .5f ), V3( x + 1.7f, -887, UT + 1.1f ), V3( x, -887, UT + 1.1f ) ); Quad( PLAIN, V3( x, -887, UT + 1.1f ), V3( x + 1.7f, -887, UT + 1.1f ), V3( x + 1.7f, -890, UT + .5f ), V3( x, -890, UT + .5f ) ); } Put( "aircon_unit_large_64x64_a", V3( 885, -881, UT + .36f ), 0, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 2. Casa Alondra: Mediterranean mansion, x 972..1006, y -899..-881, raised basement, loggia and pool terrace to the south =================
{
	const float X0 = 972, X1 = 1006, Y0 = -899, Y1 = -881, F = 70.6f, C = 74.2f, L2 = 74.6f, C2 = 77.8f, EV = 78.15f, T = .4f, BF = 68.12f, BC = 70.34f; fr_ = "walnut"; tr_ = "ashlar"; dt_ = walnut; panelZ = F;
	bld = "Casa base"; foreach ( var (s, c, a, b) in new[] { ('N', Y1, X0, X1), ('S', Y0, X0, X1), ('E', X1, Y0, Y1), ('W', X0, Y0, Y1) } ) { Ex( s, c, a, b, 67.8f, F, STONE, "ashlar", null, "ashlar", 0 ); B( "ashlar" ); OF( FrS( s, c, a, b ), PLASTER, 0, b - a, 0, .09f, F - .16f, F + .06f ); }
	bld = "Casa walls"; (char, float, float, float, float, int, string, float) Wn( float c, float z, float w = 1.5f ) => O( 'w', c - w / 2, c + w / 2, z + .75f, z + 2.85f, 2 );
	Ex( 'N', Y1, X0, X1, F, C + .2f, PLB, "sand", PLB, "cream", T, Wn( 977.6f, F ), Wn( 981.2f, F ), O( 'D', 989, 989, F ), O( 'g', 986.2f, 987.1f, F, F + DH ), O( 'g', 990.9f, 991.4f, F, F + DH ), Wn( 997, F ), Wn( 1002, F ) ); Ex( 'S', Y0, X0, X1, F, C + .2f, PLB, "sand", PLB, "cream", T, O( 'D', 978, 978, F ), Wn( 974.6f, F ), Wn( 981.6f, F ), O( 'D', 989, 989, F ), O( 'D', 1000, 1000, F ), Wn( 996.4f, F ), Wn( 1003.6f, F ) );
	Ex( 'E', X1, Y0, Y1, F, C + .2f, PLB, "sand", PLB, "cream", T, Wn( -896, F ), Wn( -892.5f, F ), Wn( -885.5f, F ) ); Ex( 'W', X0, Y0, Y1, F, C + .2f, PLB, "sand", PLB, "cream", T, Wn( -896.4f, F ), Wn( -892.8f, F ) ); B( "ashlar" ); foreach ( float y in new[] { -887.6f, -884f } ) { var f = FrS( 'W', X0, Y0, Y1 ); float a = Y1 - y; OF( f, PLASTER, a - .87f, a + .87f, 0, .07f, F + .6f, F + 3.0f ); B( "walnut" ); OF( f, WOODA, a - .75f, a + .75f, .07f, .11f, F + .75f, F + 2.85f ); B( "ashlar" ); }
	Ex( 'N', Y1, X0, X1, C + .2f, EV, PLB, "sand", PLB, "cream", T, Wn( 975.2f, L2 ), Wn( 981, L2 ), O( 'w', 987.4f, 990.6f, L2 + .3f, L2 + 2.85f, 3 ), Wn( 997, L2 ), Wn( 1002, L2 ) ); Ex( 'S', Y0, X0, X1, C + .2f, EV, PLB, "sand", PLB, "cream", T, Wn( 975, L2 ), O( 'D', 979.4f, 979.4f, L2 ), O( 'D', 989, 989, L2 ), O( 'D', 998.6f, 998.6f, L2 ), Wn( 1003, L2 ) );
	Ex( 'E', X1, Y0, Y1, C + .2f, EV, PLB, "sand", PLB, "cream", T, Wn( -894, L2 ), Wn( -885, L2 ) ); Ex( 'W', X0, Y0, Y1, C + .2f, EV, PLB, "sand", PLB, "cream", T, Wn( -894, L2 ), Wn( -885, L2, 1f ) ); B( "ashlar" ); Sweep( PLASTER, new Vector2[] { new( 0, C + .1f ), new( .08f, C + .12f ), new( .12f, C + .3f ), new( 0, C + .36f ) }, Ring4( X0, X1, Y0, Y1 ), true );
	foreach ( var (x, nx) in new[] { (X0, 1), (X1, -1) } ) foreach ( var (y, ny) in new[] { (Y0, 1), (Y1, -1) } ) for ( int i = 0; i < 13; i++ ) { float z = F + .1f + i * .57f, w = i % 2 == 0 ? .7f : .45f, w2 = i % 2 == 0 ? .45f : .7f; if ( z > C - .2f && z < C + .4f ) continue; Bx( PLASTER, nx > 0 ? x - .05f : x - w, nx > 0 ? x + w : x + .05f, ny > 0 ? y - .05f : y, ny > 0 ? y : y + .05f, z, z + .5f ); Bx( PLASTER, nx > 0 ? x - .05f : x, nx > 0 ? x : x + .05f, ny > 0 ? y : y - w2, ny > 0 ? y + w2 : y, z, z + .5f ); }
	bld = "Casa roof"; Hip( X0, X1, Y0, Y1, EV + .2f, .75f, .42f, TERRA, "clay", "ashlar" ); B( "teak" ); foreach ( var (f, L) in new[] { (FrS( 'N', Y1, X0, X1 ), 34f), (FrS( 'S', Y0, X0, X1 ), 34f), (FrS( 'E', X1, Y0, Y1 ), 18f), (FrS( 'W', X0, Y0, Y1 ), 18f) } ) for ( float a = .3f; a < L; a += .8f ) OF( f, WOODA, a - .06f, a + .06f, 0, .62f, EV - .22f, EV - .03f );
	// corner lookout above the kitchen
	Ex( 'N', -881.5f, 999.5f, 1005.5f, 78.6f, 83.2f, PLB, "sand", null, "sand", .3f ); foreach ( var f in new[] { FrS( 'N', -881.5f, 999.5f, 1005.5f ), FrS( 'S', -887.5f, 999.5f, 1005.5f ), FrS( 'E', 1005.5f, -887.5f, -881.5f ), FrS( 'W', 999.5f, -887.5f, -881.5f ) } ) { if ( f.n.y < .5f ) { B( "sand" ); FV( f, PLB, 0, 6, 0, 78.4f, 83.2f ); } Arcade( f, 0, 6, new[] { 1.4f, 3f, 4.6f }, .6f, 83.2f, 84.7f, 85.9f, .3f, PLB, "sand" ); B( "ashlar" ); OF( f, PLASTER, -.08f, 6.08f, 0, .1f, 83.1f, 83.3f ); } B( "base" ); Top( FLAG, 999.6f, 1005.4f, -887.4f, -881.6f, 83.2f ); Hip( 999.5f, 1005.5f, -887.5f, -881.5f, 86.1f, .6f, .45f, TERRA, "clay", "ashlar" );
	Stack( 974, -894, .9f, 1.5f, 78.2f, 83.2f, PLB, "sand" ); Stack( 1004, -896, .9f, 1.5f, 78.2f, 82.4f, PLB, "sand" );
	// ground floor rooms, grand stair
	bld = "Casa ground"; const float yi0 = Y0 + T, yi1 = Y1 - T, xi0 = X0 + T, xi1 = X1 - T; Pt( 'E', 984, yi0, yi1, F - .1f, C, PLB, "cream", PLB, "cream", O( 'o', -896.6f, -893.4f, F, F + 2.9f, 1, "walnut" ), O( 'd', -886.4f, -886.4f, F, 0, 1, "wooden_door_01b" ) ); Pt( 'E', 994, yi0, yi1, F - .1f, C, PLB, "cream", PLB, "cream", O( 'o', -896.6f, -893.4f, F, F + 2.9f, 1, "walnut" ) );
	Pt( 'N', -890, xi0, 983.92f, F - .1f, C, PANELW, "walnut", PLB, "cream" ); Pt( 'N', -890, 994.08f, xi1, F - .1f, C, PLB, "cream", PLB, "cream", O( 'o', 996.6f, 999.6f, F, F + 2.7f, 1, "walnut" ) ); Pt( 'E', 974.3f, -889.92f, yi1, BF, C, PLB, "burgwall", PLASTER, "conc", O( 'o', -884.62f, -883.3f, F, F + 2.42f ) );
	B( "base" ); Top( HERR, xi0 - .1f, 984, yi0 - .1f, -890, F ); Top( CHEV, 974.3f, 984, -890, yi1 + .1f, F ); Holed( ( a, b, c, d ) => Top( CONCR, a, b, c, d, F ), xi0 - .1f, 974.3f, -890, yi1 + .1f, xi0 - .1f, 974.22f, -889.9f, -885.2f ); B( "marbleflat" ); Top( CHECK, 984, 994, yi0 - .1f, yi1 + .1f, F ); B( "base" ); Top( HERR, 994, xi1 + .1f, yi0 - .1f, -890, F ); B( "terrac" ); Top( FLAG, 994, xi1 + .1f, -890, yi1 + .1f, F );
	B( "linen" ); Holed( ( a, b, c, d ) => Under( PLB, a, b, c, d, C ), xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, 991.6f, 994, -890.65f, -884.2f );
	Flight( Fr( 993.92f, -884.4f, 0, 1 ), 0, 2.25f, F, 23, (L2 - F) / 23, .28f, TERRAZZO, "marbleflat" ); B( "black" ); Rail( V3( 991.72f, -884.7f, F + .2f ), V3( 991.72f, -890.3f, L2 - .15f ), .95f, .2f, true ); Rail( V3( 991.55f, -890.6f, L2 ), V3( 991.55f, -884.15f, L2 ), 1f, .2f, true ); Rail( V3( 991.55f, -884.15f, L2 ), V3( 993.9f, -884.15f, L2 ), 1f, .2f, true ); Lip( 991.6f, 994, -890.65f, -884.2f, C, L2, "walnut" );
	// upper floor
	bld = "Casa upper"; Pt( 'E', 984, yi0, yi1, L2 - .1f, C2, PLB, "cream", PLB, "cream", O( 'd', -895, -895, L2, 0, 1, "wooden_door_01b" ) ); Pt( 'E', 994, yi0, yi1, L2 - .1f, C2, PLB, "cream", PLB, "cream", O( 'd', -895, -895, L2, 0, 1, "wooden_door_01b" ), O( 'd', -882.55f, -882.55f, L2, 0, 1, "wooden_door_01b" ) ); Pt( 'N', -889, xi0, 983.92f, L2 - .1f, C2, WHITETILE, "base", PLB, "cream", O( 'd', 981.6f, 981.6f, L2, 0, 1, "wooden_door_01b" ) ); Pt( 'N', -889, 994.08f, xi1, L2 - .1f, C2, PLB, "cream", PLB, "cream" );
	B( "base" ); Holed( ( a, b, c, d ) => Top( BOARDS, a, b, c, d, L2 ), xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, 991.6f, 994, -890.65f, -884.2f ); Top( WHITETILE, xi0, 983.92f, -888.92f, yi1, L2 + .012f ); B( "linen" ); Under( PLB, xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, C2 );
	// basement shell: cellar and strong room, reached only by the hidden stair
	bld = "Casa cellar"; Ex( 'W', X0 + .1f, Y0, Y1, BF, BC, null, "ashlar", BRICK_OLD, "base", .3f ); Ex( 'S', Y0 + .1f, X0, 984, BF, BC, null, "ashlar", BRICK_OLD, "base", .3f ); Pt( 'E', 984, yi0, yi1, BF, BC, null, "conc", BRICK_OLD, "base" ); Pt( 'N', -890, 974.2f, 983.92f, BF, BC, CONCR, "conc", BRICK_OLD, "base", O( 'o', 978.4f, 979.8f, BF, BF + 2.08f, 1, "steel" ) ); Ex( 'N', yi1 + .02f, 974.3f, 984, BF, BC, null, "conc", CONCR, "conc", .02f ); Ex( 'E', 974.4f, -889.92f, yi1, BF, BC, CONCR, "conc", null, "conc", 0 );
	B( "base" ); Top( FLAG, xi0 - .1f, 984, yi0 - .1f, yi1, BF ); Under( BRICK_OLD, xi0 - .1f, 984, yi0 - .1f, -890, BC ); B( "conc" ); Under( CONCR, 974.4f, 984, -890, yi1, BC ); Holed( ( a, b, c, d ) => Under( CONCR, a, b, c, d, BC ), xi0, 974.22f, -890, yi1, xi0, 974.22f, -889.9f, -885.2f ); Lip( xi0, 974.22f, -889.9f, -885.2f, BC, F, "conc" ); Flight( Fr( xi0, -888.58f, 0, -1 ), 0, 1.78f, BF, 14, (F - BF) / 14, .26f, SETTS, "base" );
	// entrance steps, loggia, pool terrace
	bld = "Casa terrace"; B( "ashlar" ); Bx( STONE, 984.6f, 993.4f, Y1, -878.5f, 67.8f, F - .01f ); B( "marbleflat" ); Top( FLAG, 984.6f, 993.4f, Y1, -878.5f, F ); Flight( Fr( 992, -878.5f + 13 * .32f, 0, 1 ), 0, 6, PV, 14, (F - PV) / 14, .32f, TERRAZZO, "marbleflat" ); foreach ( float x in new[] { 985.2f, 992f } ) for ( int i = 0; i < 4; i++ ) { B( "ashlar" ); Bx( STONE, x, x + .8f, -878.5f + i * 1.08f, -878.5f + (i + 1) * 1.08f, 67.8f, F + .5f - i * .62f ); Bx( PLASTER, x - .06f, x + .86f, -878.5f + i * 1.08f, -878.5f + (i + 1) * 1.08f + .04f, F + .5f - i * .62f, F + .6f - i * .62f ); }
	foreach ( float x in new[] { 984.75f, 993.25f } ) Balus( V3( x, Y1 - 0f, F ), V3( x, -878.7f, F ), "ashlar", 1, 2.4f );
	{ var f = FrS( 'N', -878.6f, 985.6f, 992.4f ); Arcade( f, 0, 6.8f, new[] { 3.4f }, 1.7f, F, F + 2f, F + 4.4f, .45f, PLB, "sand" ); foreach ( var g in new[] { FrS( 'E', 992.4f, Y1, -878.6f ), FrS( 'W', 985.6f, Y1, -878.6f ) } ) Arcade( g, 0, 2.4f, new[] { 1.2f }, .8f, F, F + 2.2f, F + 4.4f, .45f, PLB, "sand" ); Hip( 985.6f, 992.4f, -881f, -878.6f, F + 4.6f, .35f, .5f, TERRA, "clay", "ashlar" ); }
	const float LY = -904, PT = 69.55f; B( "ashlar" ); FV( FrS( 'S', LY, 974, 1004 ), STONE, 0, 30, 0, 67.8f, F ); FV( FrS( 'E', 1004, LY, Y0 ), STONE, 0, 5, 0, 67.8f, F ); FV( FrS( 'W', 974, LY, Y0 ), STONE, 0, 5, 0, 67.8f, F ); B( "terrac" ); Top( FLAG, 974, 1004, LY, Y0 + .02f, F ); Arcade( FrS( 'S', LY, 974, 1004 ), 0, 30, new[] { 2.4f, 6f, 9.6f, 15f, 20.4f, 24f, 27.6f }, 1.35f, F, F + 1.75f, F + 3.6f, .45f, PLB, "sand" ); foreach ( var g in new[] { FrS( 'E', 1004, LY + .45f, Y0 ), FrS( 'W', 974, LY + .45f, Y0 ) } ) Arcade( g, 0, 4.55f, new[] { 2.2f }, 1.35f, F, F + 1.75f, F + 3.6f, .45f, PLB, "sand" );
	B( "teak" ); Under( WOODA, 974, 1004, LY, Y0, F + 3.588f ); B( "ashlar" ); Bx( PLASTER, 973.85f, 1004.15f, LY - .15f, Y0, F + 3.6f, L2 - .02f ); B( "terrac" ); Top( FLAG, 973.9f, 1004.1f, LY - .1f, Y0 + .02f, L2 ); Balus( V3( 974.1f, LY + .1f, L2 ), V3( 1003.9f, LY + .1f, L2 ), "ashlar" ); Balus( V3( 1003.9f, LY + .1f, L2 ), V3( 1003.9f, Y0, L2 ), "ashlar", 1.05f, 5 ); Balus( V3( 974.1f, Y0, L2 ), V3( 974.1f, LY + .1f, L2 ), "ashlar", 1.05f, 5 );
	B( "ashlar" ); FV( FrS( 'S', -916.8f, 974, 1004 ), STONE, 0, 30, 0, 67.8f, PT ); FV( FrS( 'E', 1004, -916.8f, LY ), STONE, 0, 12.8f, 0, 67.8f, PT ); FV( FrS( 'W', 974, -916.8f, LY ), STONE, 0, 12.8f, 0, 67.8f, PT ); B( "terrac" ); Holed( ( a, b, c, d ) => Top( FLAG, a, b, c, d, PT ), 974, 1004, -916.8f, LY, 980, 998, -915, -908.6f ); Pool( 980, 998, -915, -908.6f, PT, 68.15f );
	Flight( Fr( 986, LY - 5 * .32f, 0, -1 ), 0, 6, PT, 6, (F - PT) / 6, .32f, TERRAZZO, "marbleflat" ); Balus( V3( 1003.8f, -916.6f, PT ), V3( 1003.8f, LY - .2f, PT ), "ashlar" ); Balus( V3( 974.2f, -906.4f, PT ), V3( 974.2f, -916.6f, PT ), "ashlar" ); Balus( V3( 974.2f, -916.6f, PT ), V3( 1003.8f, -916.6f, PT ), "ashlar" ); Flight( Fr( 974 - 7 * .32f, -904.1f, -1, 0 ), 0, 2f, PV - .04f, 8, (PT - PV + .04f) / 8, .32f, TERRAZZO, "marbleflat" );
	// coach house, three cars
	bld = "Casa garage"; const float GF = 68.2f; Ex( 'E', 967, -892, -876, 67.8f, 72, PLB, "sand", PLB, "white", .35f, O( 'G', -891, -887.6f, GF, GF + 2.7f, 1, "teak" ), O( 'G', -885.7f, -882.3f, GF, GF + 2.7f, 1, "teak" ), O( 'G', -880.4f, -877, GF, GF + 2.7f, 1, "teak" ) ); Ex( 'W', 958, -892, -876, 67.8f, 72, PLB, "sand", PLB, "white", .35f, O( 'w', -889, -887.6f, GF + 1.2f, GF + 2.5f, 2 ), O( 'w', -880.4f, -879, GF + 1.2f, GF + 2.5f, 2 ) ); Ex( 'N', -876, 958, 967, 67.8f, 72, PLB, "sand", PLB, "white", .35f, O( 'd', 962.5f, 962.5f, GF, 0, 1, "wooden_door_01b" ) ); Ex( 'S', -892, 958, 967, 67.8f, 72, PLB, "sand", PLB, "white", .35f );
	B( "conc" ); Top( CONCR, 958.2f, 967, -891.8f, -876.2f, GF ); B( "white" ); Under( PLB, 958.2f, 966.8f, -891.8f, -876.2f, 71.7f ); Hip( 958, 967, -892, -876, 72.2f, .5f, .42f, TERRA, "clay", "ashlar" );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 3. Ashcombe House: classical stone house, x 872..906, y -800..-784, portico to the south, coach house on the motor court =================
{
	const float X0 = 872, X1 = 906, Y0 = -800, Y1 = -784, F = 69f, C = 72.8f, L2 = 73.2f, C2 = 76.6f, EV = 77.3f, T = .45f; fr_ = "cream"; tr_ = "lime"; dt_ = cream2; panelZ = F; const float yi0 = Y0 + T, yi1 = Y1 - T, xi0 = X0 + T, xi1 = X1 - T;
	(char, float, float, float, float, int, string, float) Wn( float c, float z, float h ) => O( 'W', c - .65f, c + .65f, z + .7f, z + h, 1 ); var fx = new[] { 874.2f, 877.4f, 880.6f, 897.4f, 900.6f, 903.8f };
	bld = "Ashcombe walls"; foreach ( var (s, c, a, b) in new[] { ('N', Y1, X0, X1), ('S', Y0, X0, X1), ('E', X1, Y0, Y1), ('W', X0, Y0, Y1) } )
	{
		bool ax = s is 'N' or 'S'; var pos = ax ? fx : new[] { -797.4f, -793.8f, -790.2f, -786.6f }; Ex( s, c, a, b, 67.8f, C + .2f, STONE, "lime", PANELW, "linen", T, pos.Select( p => Wn( p, F, 3.1f ) ).Concat( ax ? new[] { O( 'D', 889, 889, F ), O( 'g', 886.6f, 887.2f, F, F + DH ), O( 'g', 890.8f, 891.4f, F, F + DH ) } : Array.Empty<(char, float, float, float, float, int, string, float)>() ).ToArray() );
		Ex( s, c, a, b, C + .2f, EV, STONE, "lime", PLB, "linen", T, pos.Select( p => Wn( p, L2, 2.7f ) ).Concat( ax ? new[] { Wn( 885.6f, L2, 2.7f ), s == 'S' ? O( 'D', 889, 889, L2 ) : Wn( 889, L2, 2.7f ), Wn( 892.4f, L2, 2.7f ) } : Array.Empty<(char, float, float, float, float, int, string, float)>() ).ToArray() );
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
	bld = "Ashcombe ground"; Pt( 'E', 883.5f, yi0, yi1, F - .1f, C, PANELW, "linen", PANELW, "linen", O( 'D', -787.4f, -787.4f, F ) ); Pt( 'E', 894.5f, yi0, yi1, F - .1f, C, PANELW, "linen", PANELW, "linen", O( 'D', -796, -796, F ), O( 'd', -787.6f, -787.6f, F ) ); Pt( 'N', -791.6f, 894.58f, xi1, F - .1f, C, PLB, "linen", PANELW, "linen", O( 'd', 896.4f, 896.4f, F ) );
	B( "base" ); Top( HERR, xi0 - .1f, 883.5f, yi0 - .1f, yi1 + .1f, F ); Top( CHEV, 894.5f, xi1 + .1f, yi0 - .1f, -791.6f, F ); B( "marbleflat" ); Top( CHECK, 883.5f, 894.5f, yi0 - .2f, yi1 + .2f, F ); B( "render" ); Top( TERRAZZO, 894.5f, xi1 + .1f, -791.6f, yi1 + .1f, F ); B( "linen" ); Holed( ( a, b, c, d ) => Under( PLB, a, b, c, d, C ), xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, 883.58f, 885.95f, -797.2f, -790.4f );
	Flight( Fr( 883.6f, -797, 0, -1 ), 0, 2.25f, F, 24, (L2 - F) / 24, .28f, TERRAZZO, "marbleflat" ); B( "black" ); Rail( V3( 885.82f, -796.7f, F + .2f ), V3( 885.82f, -790.8f, L2 - .15f ), .95f, .2f, true ); Rail( V3( 886, -797.25f, L2 ), V3( 886, -790.45f, L2 ), 1, .2f, true ); Rail( V3( 883.62f, -797.25f, L2 ), V3( 886, -797.25f, L2 ), 1, .2f, true ); Lip( 883.58f, 885.95f, -797.2f, -790.4f, C, L2, "linen" );
	bld = "Ashcombe upper"; Pt( 'E', 883.5f, yi0, yi1, L2 - .1f, C2, PLB, "linen", PLB, "linen", O( 'd', -787, -787, L2 ), O( 'd', -798.45f, -798.45f, L2 ) ); Pt( 'E', 894.5f, yi0, yi1, L2 - .1f, C2, PLB, "linen", PLB, "linen", O( 'd', -787, -787, L2 ), O( 'd', -796, -796, L2 ) ); Pt( 'N', -792, xi0, 883.42f, L2 - .1f, C2, PLB, "linen", PLB, "linen" ); Pt( 'N', -792, 894.58f, xi1, L2 - .1f, C2, PLB, "linen", PLB, "linen" ); Pt( 'E', 899, -791.93f, yi1, L2 - .1f, C2, WHITETILE, "base", PLB, "linen", O( 'd', -788.6f, -788.6f, L2 ) ); B( "base" ); Top( WHITETILE, 899, xi1 + .1f, -792, yi1 + .1f, L2 + .008f );
	B( "base" ); Holed( ( a, b, c, d ) => Top( BOARDS, a, b, c, d, L2 ), xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, 883.58f, 885.95f, -797.2f, -790.4f ); B( "linen" ); Under( PLB, xi0 - .1f, xi1 + .1f, yi0 - .1f, yi1 + .1f, C2 );
	bld = "Ashcombe terrace"; B( "lime" ); Bx( STONE, 880, 898, Y1, -778, 67.8f, F - .01f ); B( "base" ); Top( FLAG, 880, 898, Y1 - .02f, -778, F ); Flight( Fr( 892, -778 + 4 * .36f, 0, 1 ), 0, 6, PV, 5, (F - PV) / 5, .36f, TERRAZZO, "marbleflat" ); Balus( V3( 886, -778.2f, F ), V3( 880.2f, -778.2f, F ), "lime" ); Balus( V3( 897.8f, -778.2f, F ), V3( 892, -778.2f, F ), "lime" ); Balus( V3( 880.2f, -778.2f, F ), V3( 880.2f, Y1, F ), "lime" ); Balus( V3( 897.8f, Y1, F ), V3( 897.8f, -778.2f, F ), "lime" );
	bld = "Ashcombe coach house"; const float GF = 68.2f; Ex( 'E', 862, -822, -804, 67.8f, 72.2f, STONE, "lime", PLB, "white", .4f, O( 'G', -821.2f, -817.8f, GF, GF + 2.8f, 1, "green" ), O( 'G', -816.9f, -813.5f, GF, GF + 2.8f, 1, "green" ), O( 'G', -812.5f, -809.1f, GF, GF + 2.8f, 1, "green" ), O( 'G', -808.2f, -804.8f, GF, GF + 2.8f, 1, "green" ) ); Ex( 'W', 852, -822, -804, 67.8f, 72.2f, STONE, "lime", PLB, "white", .4f, O( 'W', -818, -816.7f, GF + 1.1f, GF + 2.7f ), O( 'W', -809.3f, -808, GF + 1.1f, GF + 2.7f ) );
	Ex( 'N', -804, 852, 862, 67.8f, 72.2f, STONE, "lime", PLB, "white", .4f, O( 'd', 857, 857, GF ) ); Ex( 'S', -822, 852, 862, 67.8f, 72.2f, STONE, "lime", PLB, "white", .4f, O( 'W', 856.3f, 857.7f, GF + 1.1f, GF + 2.7f ) ); B( "conc" ); Top( CONCR, 852.2f, 862, -821.8f, -804.2f, GF ); B( "white" ); Under( PLB, 852.2f, 861.8f, -821.8f, -804.2f, 71.9f ); Hip( 852, 862, -822, -804, 72.4f, .35f, .6f, SLATE, "slate", "lime" ); B( "lime" ); Bx( PLASTER, 856.1f, 857.9f, -813.9f, -812.1f, 74.6f, 76.6f ); B( "copperr" ); Lathe( METAL, V3( 857, -813, 76.6f ), 12, (1.2f, 0), (.95f, .4f), (.5f, .8f), (.08f, 1.1f), (.02f, 2f) );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 4. The Meridian: four storeys, x 906..938, y -907..-881 =================
const float MF = 68.3f, MH = 3.6f;
{
	fr_ = "black"; tr_ = null; dt_ = walnut; const float T = .35f; const float roofZ = MF + 4 * MH, coreT = roofZ + 2.95f;
	for ( int k = 0; k < 4; k++ )
	{
		float z = MF + k * MH, zc = z + 3.2f, zt = z + MH; var (x0, x1, y0) = k == 0 ? (910f, 934f, -903f) : k == 3 ? (910.5f, 933.5f, -901f) : (908f, 936f, -905f); const float y1 = -881f; bld = $"Meridian {k}"; float w = (x1 - x0 - 3.2f) / 3; string mo = k == 0 ? STONE : k == 3 ? WOODA : PLB, so = k == 0 ? "dark" : k == 3 ? "oak" : "render", wl = k == 3 ? "linen" : "white";
		Ex( 'S', y0, x0, x1, z - (k == 0 ? .5f : .35f), zt - .35f, mo, so, PLB, wl, T, Enumerable.Range( 0, 3 ).Select( i => O( 's', x0 + .8f + i * (w + .8f), x0 + .8f + i * (w + .8f) + w, z, z + 2.9f, 1 ) ).ToArray() );
		foreach ( var (s, c) in new[] { ('E', x1), ('W', x0) } ) Ex( s, c, y0, y1, z - (k == 0 ? .5f : .35f), zt - .35f, mo, so, PLB, wl, T, O( 'g', y0 + 1, y0 + 7.5f, z, z + 2.9f, 3 ), O( 'w', -888.4f, -884.4f, z + .9f, z + 2.6f, 3 ) );
		Ex( 'N', y1, x0, x1, z - (k == 0 ? .5f : .35f), zt - .35f, mo, so, PLB, wl, T, k == 0 ? new[] { O( 'D', 913.4f, 913.4f, z ), O( 'g', 910.6f, 911.8f, z, z + DH ), O( 'g', 915, 916.6f, z, z + DH ), O( 'w', 928, 932, z + .9f, z + 2.6f, 3 ) } : new[] { O( 'w', x0 + 1.6f, x0 + 6f, z + .7f, z + 2.6f, 3 ), O( 'w', x1 - 6f, x1 - 1.6f, z + .7f, z + 2.6f, 3 ), O( 'w', 919, 920.8f, z + 2.35f, z + 3.2f, 1, FROST ) } );
		var ap = k < 3; B( k == 0 ? "render" : "base" ); Holed( ( a, b, c, d ) => Top( k == 0 ? TERRAZZO : k == 3 ? CHEV : BOARDS, a, b, c, d, z ), x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, 918.1f, 921.7f, -886.7f, -881.3f ); B( wl ); Holed( ( a, b, c, d ) => Under( PLB, a, b, c, d, zc ), x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, 918.1f, 921.7f, -886.7f, -881.3f );
		if ( k > 0 ) { Pt( 'E', 916, -890.42f, -881.35f, z - .1f, zc, PLB, wl, PLB, wl ); Pt( 'E', 928, -890.42f, -881.35f, z - .1f, zc, PLB, wl, PLB, wl ); }
		Pt( 'N', -890.5f, x0 + T, x1 - T, z - .1f, zc, PLB, wl, PLB, wl, k == 0 ? new[] { O( 'D', 922, 922, z ) } : new[] { O( 'D', 922, 922, z ), O( 'd', 913.6f, 913.6f, z, 0, 1, "wooden_door_01d" ), O( 'o', 929.2f, 932.6f, z, z + 2.7f ) } );
		if ( k > 0 ) Pt( 'N', -885.6f, x0 + T, 915.92f, z - .1f, zc, WHITETILE, "base", PLB, wl, O( 'd', 914.6f, 914.6f, z, 0, 1, "wooden_door_01d" ) );
		// white slab bands and balconies
		B( "render" ); var (b0, b1, bs) = k == 0 ? (909.4f, 934.6f, -903.6f) : k == 3 ? (908f, 936f, -905f) : (906f, 938f, -907f); float bn = k is 1 or 2 ? k == 1 ? -893f : -899f : y1 + .15f;
		if ( k > 0 ) { Bx( PLB, b0, b1, bs, y0, z - .385f, z - .012f ); Bx( PLB, b0, x0, y0, bn, z - .385f, z - .012f ); Bx( PLB, x1, b1, y0, bn, z - .385f, z - .012f ); B( "base" ); Top( FLAG, b0, b1, bs, y0 + .1f, z ); Top( FLAG, b0, x0 + .1f, y0, bn, z ); Top( FLAG, x1 - .1f, b1, y0, bn, z ); GR( V3( b0 + .08f, bs + .08f, z ), V3( b1 - .08f, bs + .08f, z ) ); GR( V3( b0 + .08f, bn, z ), V3( b0 + .08f, bs + .08f, z ) ); GR( V3( b1 - .08f, bs + .08f, z ), V3( b1 - .08f, bn, z ) ); GR( V3( x0, bn - .05f, z ), V3( b0 + .08f, bn - .05f, z ) ); GR( V3( b1 - .08f, bn - .05f, z ), V3( x1, bn - .05f, z ) ); }
		B( "render" ); foreach ( var (s, c, a, b) in new[] { ('N', y1, x0, x1), ('E', x1, y0, y1), ('W', x0, y0, y1), ('S', y0, x0, x1) } ) OB( FrS( s, c, a, b ), PLB, -.15f, b - a + .15f, -.335f, .15f, zt - .36f, zt - .015f );
	}
	bld = "Meridian core"; (char, float, float, float, float, int, string, float)[] sd = Enumerable.Range( 0, 5 ).Select( k => O( 'd', 919.9f, 919.9f, MF + k * MH, 0, 1, "metaldoor03a", -95 ) ).ToArray(); dt_ = cream2;
	Pt( 'N', -886.7f, 918.02f, 926.08f, MF - .1f, coreT, PLB, "linen", WOODA, "oak", sd ); foreach ( float x in new[] { 918.1f, 921.7f, 926f } ) Pt( 'E', x, -886.62f, -881.35f, MF - .1f, coreT, PLB, "linen", PLB, "linen" ); Ex( 'N', -881, 918.02f, 926.08f, roofZ - .01f, coreT, PLB, "render", PLB, "linen", T );
	B( "conc" ); Top( CONCR, 918.1f, 921.7f, -886.7f, -881.3f, MF ); for ( int k = 0; k < 4; k++ ) Turn( 918.2f, 921.6f, -886.6f, -881.36f, MF + k * MH, MH / 20, 1 ); B( "black" ); Rail( V3( 918.2f, -885.22f, roofZ ), V3( 919.85f, -885.22f, roofZ ), 1, .25f ); B( "render" ); Bx( PLB, 917.6f, 926.5f, -887.2f, -880.6f, coreT, coreT + .3f ); B( "linen" ); Under( PLB, 918.1f, 926, -886.7f, -881.2f, coreT - .01f );
	for ( int k = 0; k < 4; k++ ) { float z = MF + k * MH; var f = FrS( 'S', -886.78f, 921.9f, 926 ); foreach ( float a in new[] { 1.05f, 3.0f } ) { B( "steel" ); OF( f, METAL, a - .75f, a - .55f, 0, .06f, z, z + 2.3f ); OF( f, METAL, a + .55f, a + .75f, 0, .06f, z, z + 2.3f ); OF( f, METAL, a - .75f, a + .75f, 0, .06f, z + 2.12f, z + 2.35f ); B( "alu" ); FV( f, METAL, a - .55f, a - .005f, .02f, z, z + 2.12f ); FV( f, METAL, a + .005f, a + .55f, .02f, z, z + 2.12f ); } }
	bld = "Meridian roof"; const float RX0 = 910.5f, RX1 = 933.5f, RY0 = -901f; B( "render" ); foreach ( var (a, b, c, d) in new[] { (909.3f, 934.7f, -902.6f, RY0), (909.3f, RX0, RY0, -880f), (RX1, 934.7f, RY0, -880f), (RX0, RX1, -881f, -880f) } ) Bx( PLB, a, b, c, d, roofZ - .36f, roofZ - .012f ); B( "deck" ); Holed( ( a, b, c, d ) => Top( OLDBOARDS, a, b, c, d, roofZ ), 909.3f, 934.7f, -902.6f, -880f, 918.02f, 926.08f, -886.78f, -881f );
	GR( V3( 909.5f, -902.4f, roofZ ), V3( 934.5f, -902.4f, roofZ ) ); GR( V3( 934.5f, -902.4f, roofZ ), V3( 934.5f, -880.2f, roofZ ) ); GR( V3( 909.5f, -880.2f, roofZ ), V3( 909.5f, -902.4f, roofZ ) ); GR( V3( 917.6f, -880.2f, roofZ ), V3( 909.5f, -880.2f, roofZ ) ); GR( V3( 934.5f, -880.2f, roofZ ), V3( 926.5f, -880.2f, roofZ ) );
	// entrance canopy
	bld = "Meridian 0"; B( "render" ); Bx( PLB, 910, 917.4f, -881, -877, MF + 3f, MF + 3.3f ); B( "oak" ); Under( WOODA, 910, 917.4f, -881, -877, MF + 2.99f ); B( "steel" ); foreach ( float x in new[] { 910.4f, 917f } ) Tube( METAL, V3( x, -877.4f, 68 ), V3( x, -877.4f, MF + 3 ), .08f, -1, 12 ); B( "render" ); Bx( TERRAZZO, 909, 918.4f, -881, -876.4f, 67.9f, MF - .005f );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 5. Grounds: roads edges, lawns, walls, drives =================
var rdoc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ).RootElement.EnumerateArray().ToList();
System.Text.Json.JsonElement Jp( System.Text.Json.JsonElement e, string key ) => e.EnumerateObject().First( q => q.Name.Equals( key, StringComparison.OrdinalIgnoreCase ) ).Value;
int hAt = rdoc.FindIndex( e => Jp( e, "id" ).GetString() == "heights" ), cAt = rdoc.FindIndex( e => Jp( e, "id" ).GetString() == "crest" );
Vector3[] RoadPts( int i ) => Jp( rdoc[i], "pts" ).EnumerateArray().Select( q => new Vector3( q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle() + .003f * i ) ).ToArray();
var drv = RoadPts( hAt ).OrderBy( q => q.x ).ToArray(); var crs = RoadPts( cAt ).OrderBy( q => q.y ).ToArray();
Vector3 Dr( float x ) { if ( x >= drv[^1].x ) return drv[^1].WithX( x ); int i = Math.Max( 1, Array.FindIndex( drv, q => q.x >= x ) ); return Vector3.Lerp( drv[i - 1], drv[i], (x - drv[i - 1].x) / (drv[i].x - drv[i - 1].x) ); }
float Cx( float y ) { if ( y >= crs[^1].y ) return crs[^1].x; int i = Math.Max( 1, Array.FindIndex( crs, q => q.y >= y ) ); return MathX.Lerp( crs[i - 1].x, crs[i].x, Math.Clamp( (y - crs[i - 1].y) / (crs[i].y - crs[i - 1].y), 0, 1 ) ); }
void Up4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { if ( Vector3.Cross( b - a, d - a ).z < 0 ) Quad( m, d, c, b, a ); else Quad( m, a, b, c, d ); }
void Wall4( string m, Vector3 a, Vector3 b, float drop ) { Quad( m, a - Vector3.Up * drop, b - Vector3.Up * drop, b, a ); Quad( m, b - Vector3.Up * drop, a - Vector3.Up * drop, a, b ); }
const float LW = 68.05f, WS = -858.6f, WN = -841.2f; var gatesS = new[] { (890.5f, 895.5f), (912f, 917f), (930f, 935f), (944.5f, 951.5f), (973.5f, 978.5f), (997.5f, 1002.5f) };
bld = "Street"; for ( float x = 846; x < 1003; x += 2 )
{
	float xm = x + 1; foreach ( int sd in new[] { -1, 1 } )
	{
		if ( sd > 0 && (xm > 933.8f && xm < 946.5f || xm > 946) ) continue; bool cut = sd < 0 && gatesS.Any( g => xm > g.Item1 - .3f && xm < g.Item2 + .3f ); var p = Dr( x ); var q = Dr( x + 2 ); float u = cut ? .025f : .13f, wall = sd < 0 ? WS : WN; Vector3 E( Vector3 c, float o, float up ) => c + V3( 0, sd * o, up );
		B( "kerb" ); Up4( WALK, E( p, 4.62f, u ), E( q, 4.62f, u ), E( q, 4.82f, u ), E( p, 4.82f, u ) ); Wall4( WALK, E( p, 4.62f, u ), E( q, 4.62f, u ), .4f ); if ( cut ) continue;
		B( "base" ); Up4( FLAG, E( p, 4.82f, u ), E( q, 4.82f, u ), E( q, 6.9f, u ), E( p, 6.9f, u ) ); B( "lawn2" ); Up4( GRASS, E( p, 6.9f, u ), E( q, 6.9f, u ), V3( q.x, wall - sd * 1.5f * (sd > 0 ? 1 : 0) + .02f, MathF.Max( LW, q.z + .1f ) ), V3( p.x, wall - sd * 1.5f * (sd > 0 ? 1 : 0) + .02f, MathF.Max( LW, p.z + .1f ) ) ); if ( sd > 0 ) Up4( GRASS, V3( p.x, wall - 1.48f, LW ), V3( q.x, wall - 1.48f, LW ), V3( q.x, wall + .02f, LW ), V3( p.x, wall + .02f, LW ) );
		if ( sd < 0 ) { B( "lawn2" ); Wall4( GRASS, V3( p.x, wall + .02f, MathF.Max( LW, p.z + .1f ) ), V3( q.x, wall + .02f, MathF.Max( LW, q.z + .1f ) ), .45f ); }
		bool Cut( float m ) => sd < 0 ? m < 846 || m > 1003 || gatesS.Any( g => m > g.Item1 - .3f && m < g.Item2 + .3f ) : m < 846 || m > 1003 || m > 933.8f; foreach ( var (e, side) in new[] { (p, -1), (q, 1) } ) if ( Cut( xm + side * 2 ) ) { float far = wall - sd * 1.5f * (sd > 0 ? 1 : 0) + .02f, zf = MathF.Max( LW, e.z + .1f ); Vector3 a0 = E( e, 4.62f, u ), a1 = E( e, 6.9f, u ), a2 = V3( e.x, far, zf ), a3 = V3( e.x, sd > 0 ? wall + .02f : far, sd > 0 ? LW : zf ); foreach ( var (h0, h1, st, mt) in new[] { (a0, a1, "kerb", WALK), (a1, a2, "kerb", WALK), (a2, a3, "kerb", WALK) } ) if ( MathF.Abs( h1.y - h0.y ) > .01f ) { B( st ); Wall4( mt, h0, h1, .75f ); } }
	}
}
foreach ( var (ga, gb) in gatesS ) { float a = 846 + 2 * MathF.Floor( (ga - .3f - 846 + 1) / 2 ), b = 846 + 2 * MathF.Ceiling( (gb + .3f - 846 - 1) / 2 ); bool walk = b - a > 6; B( walk ? "base" : "asph" ); var p = Dr( a ); var q = Dr( b ); string m = walk ? FLAG : SETTS; for ( int i = 0; i < 3; i++ ) { Vector3 K( Vector3 c, int j ) { float t = j / 3f; return V3( c.x, MathX.Lerp( c.y - 4.82f, WS - .4f, t ), MathX.Lerp( c.z + .025f, 68.1f, t ) ); } Up4( m, K( p, i ), K( q, i ), K( q, i + 1 ), K( p, i + 1 ) ); Wall4( m, K( p, i ), K( p, i + 1 ), .75f ); Wall4( m, K( q, i ), K( q, i + 1 ), .75f ); } }
for ( float y = -845; y < -758; y += 3 ) foreach ( int sd in new[] { -1, 1 } )
{
	if ( sd > 0 && y < -838 ) continue; float ca = Cx( y ), cb = Cx( y + 3 ); bool cut = sd < 0 && y > -817.5f && y < -810.5f; float u = 68f + .003f * cAt + (cut ? .025f : .13f); if ( y < -842 && sd < 0 ) { continue; }
	B( "kerb" ); Up4( WALK, V3( ca + sd * 3.84f, y, u ), V3( cb + sd * 3.84f, y + 3, u ), V3( cb + sd * 4.04f, y + 3, u ), V3( ca + sd * 4.04f, y, u ) ); Wall4( WALK, V3( ca + sd * 3.84f, y, u ), V3( cb + sd * 3.84f, y + 3, u ), .3f ); B( cut ? "asph" : "base" ); Up4( cut ? SETTS : FLAG, V3( ca + sd * 4.04f, y, u ), V3( cb + sd * 4.04f, y + 3, u ), V3( cb + sd * 5.9f, y + 3, u ), V3( ca + sd * 5.9f, y, u ) ); B( "kerb" ); Wall4( WALK, V3( ca + sd * 5.9f, y, u ), V3( cb + sd * 5.9f, y + 3, u ), .45f ); Wall4( WALK, V3( ca + sd * 3.84f, y, u ), V3( ca + sd * 5.9f, y, u ), .45f ); Wall4( WALK, V3( cb + sd * 3.84f, y + 3, u ), V3( cb + sd * 5.9f, y + 3, u ), .45f );
}
bld = "Lawns"; B( "lawn2" ); void Lay2( string m, float a, float b, float c, float d, float z, float s = 12 ) { int nx = Math.Max( 1, (int)MathF.Ceiling( (b - a) / s ) ), ny = Math.Max( 1, (int)MathF.Ceiling( (d - c) / s ) ); for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) Top( m, a + (b - a) * i / nx, a + (b - a) * (i + 1) / nx, c + (d - c) * j / ny, c + (d - c) * (j + 1) / ny, z ); }
Lay2( GRASS, 844, 935.5f, -925, WS, LW ); Lay2( GRASS, 960.5f, 1034, -925, WS, LW ); Lay2( GRASS, 935.5f, 960.5f, -909, WS, LW ); for ( float y = WN; y < -757; y += 3 ) { float ca = Cx( y + 1.5f ); Lay2( GRASS, 844, ca - 5.7f, y, MathF.Min( y + 3, -756.5f ), LW, 24 ); if ( y + 3 > -838 ) Lay2( GRASS, ca + 5.7f, 1034, MathF.Max( y, -838 ), MathF.Min( y + 3, -756.5f ), LW, 24 ); }
B( "base" ); { float z = Dr( 945 ).z + .13f; Bx( FLAG, 944.8f, 946.5f, -845.35f, -838, 67.8f, z ); float w = Dr( 934 ).z + .13f; Bx( FLAG, 933.6f, 935.4f, -845.35f, -841.6f, 67.4f, w ); }
// boundary walls: panel, coping, piers
void EWall( char s, float c, float a, float b, float h, string m, string st, string cap, float z0 = 66.2f )
{
	bool ax = s is 'N' or 'S'; var f = FrS( s, c, a, b ); float L = b - a, zt = 68.1f + h; B( st ); OB( f, m, 0, L, -.15f, .15f, z0, zt ); B( cap ); OB( f, PLASTER, 0, L, -.21f, .21f, zt, zt + .09f ); int n = Math.Max( 1, (int)MathF.Round( L / 6.5f ) );
	for ( int i = 0; i <= n; i++ ) { float p = Math.Clamp( L * i / n, .25f, L - .25f ); B( st ); OB( f, m, p - .25f, p + .25f, -.25f, .25f, z0, zt + .22f ); B( cap ); OB( f, PLASTER, p - .32f, p + .32f, -.32f, .32f, zt + .22f, zt + .33f ); }
}
void Gate( char s, float c, float a, float b, string st, string cap, string m )
{	// two piers and open steel leaves folded back into the plot
	bool ax = s is 'N' or 'S'; int into = s is 'S' or 'E' ? 1 : -1; foreach ( var (p, d) in new[] { (a, 1), (b, -1) } )
	{
		float x = ax ? p : c, y = ax ? c : p; B( st ); Bx( m, x - .4f, x + .4f, y - .4f, y + .4f, 66.4f, 70.6f ); B( cap ); Bx( PLASTER, x - .5f, x + .5f, y - .5f, y + .5f, 70.6f, 70.78f ); Lathe( PLASTER, V3( x, y, 70.78f ), 10, (.14f, 0), (.26f, .16f), (.27f, .32f), (.14f, .5f), (.01f, .56f) );
		float w = (b - a) / 2 - .45f; var o = ax ? V3( x + d * .45f, y + into * .3f, 68.2f ) : V3( x + into * .3f, y + d * .45f, 68.2f ); var u = ax ? V3( 0, into, 0 ) : V3( into, 0, 0 ); B( "black" ); foreach ( float z in new[] { .08f, 1.0f, 1.75f } ) Bar( METAL, o + Vector3.Up * z, o + u * w + Vector3.Up * z, .04f, .05f ); int n = (int)(w / .16f); for ( int i = 0; i <= n; i++ ) { float t = i / (float)n; Bar( METAL, o + u * (w * t), o + u * (w * t) + Vector3.Up * (1.9f + .35f * (1 - t)), i == 0 || i == n ? .05f : .018f, i == 0 || i == n ? .05f : .018f ); }
	}
}
bld = "Walls"; EWall( 'S', WS, 846, 890, 1.35f, SETTS, "dark", "render" ); EWall( 'S', WS, 896, 899.8f, 1.35f, SETTS, "dark", "render" ); EWall( 'S', WS, 900.2f, 911.5f, 1f, PLB, "render", "render" ); EWall( 'S', WS, 917.5f, 929.5f, 1f, PLB, "render", "render" ); EWall( 'S', WS, 935.5f, 943, 1f, PLB, "render", "render" ); EWall( 'S', WS, 953, 973, 1.6f, PLB, "sand", "ashlar" ); EWall( 'S', WS, 979, 997, 1.6f, PLB, "sand", "ashlar" ); EWall( 'S', WS, 1003, 1032, 1.6f, PLB, "sand", "ashlar" );
EWall( 'N', WN, 846, 874.5f, 1.3f, STONE, "lime", "lime" ); EWall( 'N', WN, 890.4f, 934, 1.3f, STONE, "lime", "lime" ); Gate( 'N', WS, 890.4f, 895.6f, "dark", "render", SETTS ); Gate( 'N', WS, 911.9f, 917.1f, "render", "render", PLB ); Gate( 'N', WS, 929.9f, 935.1f, "render", "render", PLB ); Gate( 'N', WS, 973.4f, 978.6f, "sand", "ashlar", PLB ); Gate( 'N', WS, 997.4f, 1002.6f, "sand", "ashlar", PLB ); Gate( 'W', 933.2f, -816.6f, -811.4f, "lime", "lime", STONE );
foreach ( var (a, b) in new[] { (-840.8f, -817.4f), (-810.6f, -798f) } ) EWall( 'E', 932.8f, a, b, 1.3f, STONE, "lime", "lime", 67.8f );
// drives and forecourts
bld = "Drives"; B( "asph" ); Lay2( SETTS, 890.6f, 895.4f, -862, WS - .4f, 68.1f ); Lay2( SETTS, 850, 897, -874, -862, 68.1f ); Lay2( SETTS, 850, 862, -877, -874, 68.1f ); B( "terrac" ); foreach ( float x in new[] { 973.6f, 997.6f } ) Lay2( SETTS, x, x + 4.8f, -862, WS - .4f, 68.1f ); B( "ashlar" ); Lay2( FLAG, 967, 1008, -876, -862, 68.1f ); Lay2( FLAG, 967, 972, -892, -876, 68.1f ); B( "render" ); Lay2( PAVER, 904, 940, -876.4f, -862, 68.1f ); foreach ( float x in new[] { 912.1f, 930.1f } ) Lay2( PAVER, x, x + 4.8f, -862, WS - .4f, 68.1f );
B( "base" ); Lay2( FLAG, 944.5f, 951.5f, -911, WS - .4f, 68.1f ); B( "lime" ); Lay2( GRAVEL, 862, 916, -822.5f, -804, 68.1f ); Lay2( GRAVEL, 916, 935.2f, -816.4f, -811.6f, 68.1f ); Lay2( GRAVEL, 887.6f, 890.4f, -841.3f, -822.5f, 68.1f ); { var p = Dr( 887.6f ); var q = Dr( 890.4f ); Flight( Fr( 890.4f, WN - .1f + 0f, 0, 1 ) with { Item1 = V3( 887.6f, q.y + 6.7f, 0 ), Item2 = V3( 1, 0, 0 ), Item3 = V3( 0, -1, 0 ) }, 0, 2.8f, q.z + .13f, 6, (68.1f - q.z - .13f) / 6, .5f, TERRAZZO, "marbleflat" ); B( "lime" ); } Lay2( GRAVEL, 882, 896, -776.6f, -758.5f, 68.1f ); Lay2( GRAVEL, 868, 910, -768.4f, -765.6f, 68.09f );
B( "paint" ); for ( int i = 0; i <= 6; i++ ) Top( PLAIN, 919.4f + i * 2.6f, 919.5f + i * 2.6f, -876, -871, 68.108f );
void Kerb2( float a, float b, float c, float d, float z = 68.2f ) { B( "kerb" ); Bx( WALK, a - .15f, b + .15f, c - .15f, c, 67.9f, z ); Bx( WALK, a - .15f, b + .15f, d, d + .15f, 67.9f, z ); Bx( WALK, a - .15f, a, c, d, 67.9f, z ); Bx( WALK, b, b + .15f, c, d, 67.9f, z ); }
// turning circle at the end of the drive, service lane behind the parade
bld = "Street"; { var c = V3( 1010.5f, -850, 68.09f ); B( "base" ); Vector3 K( int i, float r, float z ) => V3( c.x + r * MathF.Cos( i * MathF.Tau / 40 ), c.y + r * MathF.Sin( i * MathF.Tau / 40 ), z ); for ( int i = 0; i < 40; i++ ) { B( "base" ); Up4( ASPH, K( i, 3.2f, c.z ), K( i, 8.6f, c.z - .02f ), K( i + 1, 8.6f, c.z - .02f ), K( i + 1, 3.2f, c.z ) ); B( "kerb" ); Quad( WALK, K( i, 3.2f, 68f ), K( i + 1, 3.2f, 68f ), K( i + 1, 3.2f, 68.3f ), K( i, 3.2f, 68.3f ) ); Up4( WALK, K( i, 3f, 68.3f ), K( i, 3.2f, 68.3f ), K( i + 1, 3.2f, 68.3f ), K( i + 1, 3f, 68.3f ) ); B( "lawn2" ); Face( GRASS, new[] { K( i, 3f, 68.28f ), K( i + 1, 3f, 68.28f ), c.WithZ( 68.4f ) } ); if ( MathF.Cos( (i + .5f) * MathF.Tau / 40 ) > -.8f && !(MathF.Sin( (i + .5f) * MathF.Tau / 40 ) > .8f && MathF.Cos( (i + .5f) * MathF.Tau / 40 ) < .3f) ) { B( "kerb" ); Quad( WALK, K( i + 1, 8.6f, 67.9f ), K( i, 8.6f, 67.9f ), K( i, 8.6f, 68.2f ), K( i + 1, 8.6f, 68.2f ) ); Up4( WALK, K( i, 8.6f, 68.2f ), K( i, 10.2f, 68.2f ), K( i + 1, 10.2f, 68.2f ), K( i + 1, 8.6f, 68.2f ) ); Quad( WALK, K( i, 10.2f, 67.9f ), K( i + 1, 10.2f, 67.9f ), K( i + 1, 10.2f, 68.2f ), K( i, 10.2f, 68.2f ) ); } } }
KitPut( "oak_tree_street_round", V3( 1010.5f, -850, 68.3f ), 30, root ); B( "asph" ); Lay2( ASPH, 1002.6f, 1009.4f, -842, -816, 68.085f ); Lay2( ASPH, 949.8f, 1002.6f, -826, -818.5f, 68.085f );

// ================= 6. Entrance: gate piers, raised barriers, gatehouse =================
{
	bld = "Gatehouse"; const float GX = 880, F = 68.2f; var c = Dr( GX ); fr_ = "black"; tr_ = "lime"; dt_ = walnut;
	foreach ( int sd in new[] { -1, 1 } )
	{
		float y = c.y + sd * 7.4f; B( "lime" ); Bx( STONE, GX - .7f, GX + .7f, y - .7f, y + .7f, 65.8f, 71.6f ); Bx( PLASTER, GX - .85f, GX + .85f, y - .85f, y + .85f, 71.6f, 71.85f ); Bx( PLASTER, GX - .78f, GX + .78f, y - .78f, y + .78f, 68.3f, 68.5f ); KitPut( "light_pier", V3( GX, y, 71.85f ), 0, root, null, 1.5f );
		var o = V3( GX + .3f, c.y + sd * 5.15f, c.z + .15f ); for ( int i = 0; i <= 26; i++ ) { float t = i / 26f; Bar( METAL, o + V3( t * 4.4f, 0, 0 ), o + V3( t * 4.4f, 0, 2.1f + .7f * t * t ), i % 26 == 0 ? .08f : .022f, i % 26 == 0 ? .08f : .022f ); } foreach ( float z in new[] { .05f, 1.1f, 2f } ) Bar( METAL, o + V3( 0, 0, z ), o + V3( 4.4f, 0, z ), .05f, .06f );
		B( "steel" ); var h = V3( GX - 2.2f, c.y + sd * 4.95f, c.z ); Bx( METAL, h.x - .17f, h.x + .17f, h.y - .17f, h.y + .17f, h.z, h.z + 1.05f ); for ( int i = 0; i < 6; i++ ) { var u = V3( 0, -sd * .26f, .965f ); B( i % 2 == 0 ? "red" : "white" ); Bar( PLAIN, h + Vector3.Up * .95f + u * (i * .65f), h + Vector3.Up * .95f + u * ((i + 1) * .65f), .06f, .1f ); }
	}
	B( "lime" ); { var f = FrS( 'W', 871.5f, -862.6f, -856.4f ); OB( f, STONE, 0, 6.2f, -.5f, 0, 65.8f, 69.1f ); OB( f, PLASTER, -.1f, 6.3f, -.6f, .1f, 69.1f, 69.25f ); Text( "SABLE HEIGHTS", At( f, 3.1f, .02f, 68.35f ), f.n, .46f, new Color( .17f, .13f, .08f ), "Georgia" ); Text( "PRIVATE ROAD   VISITORS CALL AT THE LODGE", At( f, 3.1f, .02f, 67.75f ), f.n, .13f, new Color( .17f, .13f, .08f ), "Georgia" ); }
	const float x0 = 876, x1 = 883, y0 = -840.6f, y1 = -833.6f, C = 71.2f; Ex( 'S', y0, x0, x1, 66.8f, C + .2f, STONE, "lime", PLB, "linen", .35f, O( 'd', 881.6f, 881.6f, F, 0, 1, "wooden_door_01b" ), O( 'w', 877, 880, F + .9f, F + 2.3f, 3 ) ); Ex( 'W', x0, y0, y1, 66.8f, C + .2f, STONE, "lime", PLB, "linen", .35f, O( 'w', -839.4f, -837.4f, F + .9f, F + 2.3f, 2 ) ); Ex( 'E', x1, y0, y1, 66.8f, C + .2f, STONE, "lime", PLB, "linen", .35f, O( 'w', -839.4f, -837.4f, F + .9f, F + 2.3f, 2 ) ); Ex( 'N', y1, x0, x1, 66.8f, C + .2f, STONE, "lime", PLB, "linen", .35f, O( 'w', 878.5f, 880.5f, F + 1.2f, F + 2.3f, 2 ) );
	B( "base" ); Top( BOARDS, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, F ); B( "linen" ); Under( PLB, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, C ); Hip( x0, x1, y0, y1, C + .35f, .5f, .75f, SLATE, "slate", "lime" ); Bx( STONE, 880.6f, 884.4f, y0 - 1.2f, y0, 66.4f, F - .02f ); Flight( Fr( 884.4f + 7 * .3f, y0 - 1.2f, 1, 0 ), 0, 1.2f, Dr( 885 ).z + .13f, 8, (F - Dr( 885 ).z - .13f) / 8, .3f, TERRAZZO, "marbleflat" );
	B( "walnut" ); Bx( WOODA, 877, 880.2f, -839.9f, -839.3f, F, F + .95f ); Bx( WOODA, 876.4f, 876.9f, -836.6f, -834.2f, F, F + 2.1f ); B( "black" ); foreach ( float x in new[] { 877.5f, 878.5f, 879.5f } ) { Bx( PLAIN, x - .3f, x + .3f, -839.75f, -839.7f, F + 1.05f, F + 1.42f ); } B( "screen" ); foreach ( float x in new[] { 877.5f, 878.5f, 879.5f } ) FV( FrS( 'N', -839.695f, x - .28f, x + .28f ), EMIT, 0, .56f, 0, F + 1.07f, F + 1.4f ); Put( WCHAIR, V3( 878.5f, -838.6f, F ), -90, root ); LampAt( 879.5f, -837, F + 2.6f, 6, 1.3f );
}

// ================= 7. Boutique parade: x 950..998, y -838..-826 =================
{
	const float F = 68.45f, CL = 72.4f, L2 = 72.9f, P = 77.6f, y0 = -838, y1 = -826, T = .35f, D = y1 - y0; panelZ = F; bld = "Parade paving"; B( "base" ); Lay2( TERRAZZO, 946.8f, 1002.4f, -844.9f, y0, 68.42f, 6 ); Lay2( TERRAZZO, 946.8f, 950, y0, -825.8f, 68.42f, 6 ); B( "greystone" ); foreach ( var (a, b, c, d) in new[] { (946.6f, 1002.6f, -845.25f, -844.9f), (946.45f, 946.8f, -845.25f, -825.6f), (1002.4f, 1002.75f, -845.25f, -826f) } ) Bx( WALK, a, b, c, d, 67.8f, 68.43f ); for ( float x = 949.9f; x < 1002; x += 6 ) Top( SETTS, x, x + .3f, -844.9f, y0, 68.424f ); B( "kerb" ); Bx( WALK, 946.8f, 950, -825.8f, -825.4f, 67.8f, 68.26f );
	int no = 0; foreach ( var (nm, shop) in new[] { ("CAFE MARINA", "navy"), ("VERNE & DAUGHTERS  JEWELLERS", "bronze"), ("TO LET", "black"), ("TO LET", "burg") } )
	{
		float a = 950 + 12 * no, b = a + 12, L = 12; no++; bld = $"Parade {no}"; var f = Fr( a, y0, 0, -1 ); var n = Fr( b, y1, 0, 1 ); (float, float, float, float)[] so = { (.7f, 11.3f, F, F + 3.3f) }; var win = new[] { 2f, 4.67f, 7.33f, 10f }.Select( c => (c - .65f, c + .65f, L2 + .7f, L2 + 2.9f) ).ToArray(); Wall( f, L, 67.4f, L2, T, STONE, null, "lime", "lime", so ); Wall( f, L, L2, P, T, STONE, null, "lime", "lime", win );
		(float, float, float, float)[] ro = { (2 - HW, 2 + HW, F, F + DH), (4.2f, 7.4f, F, F + 3.1f) }; Wall( n, L, 67.4f, P, T, PLB, null, "render", "render", ro.Concat( new[] { 2.5f, 6f, 9.5f }.Select( c => (c - .5f, c + .5f, L2 + .8f, L2 + 2.6f) ) ).ToArray() ); foreach ( float c in new[] { 2.5f, 6f, 9.5f } ) WinC( n, c - .5f, c + .5f, L2 + .8f, L2 + 2.6f, "cream" );
		if ( no == 1 ) Wall( Fr( a, y1, -1, 0 ), D, 67.4f, P, T, STONE, null, "lime", "lime", (4.5f, 10.8f, F, F + 3.3f) ); if ( no == 4 ) Wall( Fr( b, y0, 1, 0 ), D, 67.4f, P, T, STONE, null, "lime", "lime" ); Shop( f, .7f, 11.3f, F, F + 3.3f, 4.7f, 7.3f, 1.2f, .35f, shop, no % 2 == 0 ? STONE : PLAIN, no % 2 == 0 ? "dark" : shop, CL, 100 ); if ( no == 1 ) { var w = Fr( a, y1, -1, 0 ); Screen( w, 4.5f, 6.9f, -.18f, F, F + 3.3f, .35f, F + 2.5f, 2, shop, PLAIN, shop ); Screen( w, 8.7f, 10.8f, -.18f, F, F + 3.3f, .35f, F + 2.5f, 1, shop, PLAIN, shop ); B( shop ); OB( w, PLAIN, 6.9f, 8.7f, -.23f, -.13f, F + 2.46f, F + 2.54f ); }
		foreach ( var (p, q, z, zt) in win ) { WinC( f, p, q, z, zt, "bronze", 2 ); SillC( f, p, q, z, zt, "lime", .3f, true ); B( "black" ); Rail( At( f, p - .1f, .22f, z - .02f ), At( f, q + .1f, .22f, z - .02f ), .55f, .16f ); } B( "lime" ); foreach ( float q in new[] { .35f, 11.65f } ) { OF( f, PLASTER, q - .35f, q + .35f, 0, .16f, F - .1f, L2 - .3f ); OF( f, PLASTER, q - .42f, q + .42f, 0, .22f, L2 - .6f, L2 - .3f ); OF( f, PLASTER, q - .3f, q + .3f, 0, .1f, L2 + .25f, P - .9f ); } B( shop ); OF( f, PLAIN, .7f, 11.3f, 0, .08f, F + 3.32f, F + 3.95f ); Text( nm, At( f, 6, .1f, F + 3.63f ), f.Item3, no == 2 ? .2f : .28f, new Color( .93f, .80f, .52f ), "Georgia" );
		(string, string, float)[] fin = { (PLB, "linen", CL) }; Lining( Fr( b - T, y0 + T, 0, 1 ), 12 - 2 * T, F, fin, (.7f - T, 11.3f - T, F, F + 3.3f) ); Lining( (V3( a + T, y1 - T, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )), 12 - 2 * T, F, fin, ro.Select( q => (12 - T - q.Item2, 12 - T - q.Item1, q.Item3, q.Item4) ).ToArray() ); Lining( Fr( a + T, y0 + T, 1, 0 ), D - 2 * T, F, fin, no == 1 ? new[] { (D - T - 10.8f, D - T - 4.5f, F, F + 3.3f) } : Array.Empty<(float, float, float, float)>() ); Lining( (V3( b - T, y1 - T, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), D - 2 * T, F, fin );
		B( "base" ); if ( no == 1 ) Top( CHECK, a + .1f, b - .1f, y0 + .02f, y1 - .02f, F ); else if ( no == 2 ) Top( HERR, a + .1f, b - .1f, y0 + .02f, y1 - .02f, F ); else Top( TERRAZZO, a + .1f, b - .1f, y0 + .02f, y1 - .02f, F ); B( "linen" ); Under( PLB, a + T, b - T, y0 + T, y1 - T, CL ); for ( int i = 0; i < 9; i++ ) { var c = V3( a + 2.4f + i % 3 * 3.6f, y0 + 2.6f + i / 3 * 3.4f, CL ); if ( no == 1 ) { if ( i % 3 > 0 ) HangAny( "light_globe", c, .55f, root ); } else if ( no == 2 ) KitPut( "light_track", c, 0, root, "brass", 1, null, false ); else KitPut( "light_downlight", c, 0, root, null, 1.6f, null, false ); } LampAt( a + 6, -832, CL - .9f, 9.5f, 1.8f, soft );
		DoorAt( b - 2, y1 - T / 2, F, 90, "metaldoor04a", FRM, 0, new Color( .3f, .3f, .3f ) ); foreach ( var (q, d, an) in new[] { (4.22f, V3( -1, 0, 0 ), -105f), (7.38f, V3( 1, 0, 0 ), 105f) } ) panelLeaves.Add( (At( n, q, -.04f, F ), d, 1.56f, 3.06f, an, "black") ); B( "conc" ); Bx( CONCR, b - 7.6f, b - 1, y1, y1 + 1.1f, 67.8f, F - .02f ); Bx( CONCR, b - 7.6f, b - 1, y1 + 1.1f, y1 + 1.5f, 67.8f, 68.26f ); Put( SECL, At( n, 3.4f, 0, F + 3.3f ), 0, root );
	}
	bld = "Parade roof"; B( "render" ); foreach ( var (fi, li) in new[] { (Fr( 950 + T, y0 + T, 1, 0 ), D - 2 * T), (Fr( 998 - T, y1 - T, -1, 0 ), D - 2 * T), (Fr( 998 - T, y0 + T, 0, 1 ), 48 - 2 * T), (Fr( 950 + T, y1 - T, 0, -1 ), 48 - 2 * T) } ) FQ( fi, PLB, V3( 0, 0, P - .6f ), V3( li, 0, P - .6f ), V3( li, 0, P ), V3( 0, 0, P ) );   // inner side of the roof wall
	var rg = Ring4( 950, 998, y0, y1 ); B( "lime" ); Sweep( PLASTER, new Vector2[] { new( 0, L2 - .28f ), new( .14f, L2 - .24f ), new( .24f, L2 - .05f ), new( .24f, L2 + .1f ), new( 0, L2 + .18f ) }, rg, true ); Sweep( PLASTER, new Vector2[] { new( 0, P - .95f ), new( .1f, P - .9f ), new( .1f, P - .6f ), new( .42f, P - .42f ), new( .46f, P - .16f ), new( 0, P - .08f ) }, rg, true ); Coping( rg, P, "lime", PLASTER, T, .06f, true ); B( "base" ); Top( BITUMEN, 950.2f, 997.8f, y0 + .2f, y1 - .2f, P - .6f ); for ( float a = .3f; a < 48; a += .6f ) { B( "lime" ); OF( FrS( 'S', y0, 950, 998 ), PLASTER, a - .09f, a + .09f, .08f, .36f, P - .74f, P - .46f ); } foreach ( float x in new[] { 957f, 981f, 992f } ) Put( "aircon_unit_large_64x64_a", V3( x, -830.5f, P - .6f ), 0, root ); foreach ( float x in new[] { 963.4f, 985f } ) Put( "metalwheelybin02", V3( x, -824.8f, 68.09f ), 0, root ); Put( "electricalindustrialpanel1", V3( 974, -825.98f, 69.8f ), 90, root );
	// awnings, planters, cafe terrace
	bld = "Parade front"; foreach ( var (a, b, st) in new[] { (950.8f, 954.5f, "navy"), (957.5f, 961.2f, "navy") } ) { var f = Fr( a, y0, 0, -1 ); B( st ); float w = b - a; FQ( f, PLB, V3( 0, 1.5f, F + 2.55f ), V3( w, 1.5f, F + 2.55f ), V3( w, .09f, F + 3.25f ), V3( 0, .09f, F + 3.25f ) ); FQ( f, FABRIC, V3( 0, .09f, F + 3.24f ), V3( w, .09f, F + 3.24f ), V3( w, 1.5f, F + 2.54f ), V3( 0, 1.5f, F + 2.54f ) ); B( "linen" ); OB( f, PLB, 0, w, 1.49f, 1.505f, F + 2.33f, F + 2.56f ); }
	foreach ( var (x, y) in new[] { (948.4f, -842.4f), (948.4f, -836f), (948.4f, -832f), (952.6f, -842.2f), (960f, -842.2f) } ) { Put( "tablerounda", V3( x, y, 68.42f ), 0, root, .9f ); for ( int i = 0; i < 2; i++ ) { var q = Rotation.FromYaw( x * 31 + 180 * i ).Forward; Put( CHAIR, V3( x, y, 68.42f ) + q * .7f, x * 31 + 180 * i + 180, root ); } B( "steel" ); Tube( METAL, V3( x, y, 68.42f ), V3( x, y, 71f ), .025f, -1, 6 ); B( "linen" ); for ( int i = 0; i < 8; i++ ) { var p = V3( x + 1.4f * MathF.Cos( i * MathF.Tau / 8 ), y + 1.4f * MathF.Sin( i * MathF.Tau / 8 ), 70.6f ); var q = V3( x + 1.4f * MathF.Cos( (i + 1) * MathF.Tau / 8 ), y + 1.4f * MathF.Sin( (i + 1) * MathF.Tau / 8 ), 70.6f ); var c = V3( x, y, 71.1f ); Face( PLB, new[] { p, q, c } ); Face( PLB, new[] { c, q, p } ); } }
	foreach ( float x in new[] { 965f, 971f, 977f, 983f, 989f, 995f } ) { Planter( x - .55f, x + .55f, -839.6f, -838.5f, 68.42f, .6f, "blackwall", false ); Put( PINE, V3( x, -839.05f, 68.95f ), x * 47 % 360, root, .62f, null, false ); } foreach ( float x in new[] { 956f, 968f, 980f, 992f } ) { Planter( x - 1.6f, x + 1.6f, -844.4f, -843.5f, 68.42f, .45f, "greystone" ); } foreach ( float x in new[] { 974f, 986f } ) Put( BENCH, V3( x, -843.2f, 68.42f ), 90, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 8. Promenade and belvedere terrace with its pergola =================
{
	bld = "Promenade"; const float PZ = 68.16f, TZ = 72.8f, X0 = 935.5f, X1 = 960.5f, YS = -925, YN = -911; B( "base" ); foreach ( var (a, b) in new[] { (846f, X0), (X1, 1032f) } ) { Lay2( FLAG, a, b, -922.2f, -918.6f, PZ ); B( "kerb" ); Bx( WALK, a, b, -918.6f, -918.4f, 67.9f, PZ + .02f ); Bx( WALK, a, b, -922.6f, -922.2f, 67.9f, PZ + .02f ); B( "base" ); } Lay2( FLAG, X0, X1, YS, YN, 68.12f );
	for ( float x = 846; x < 1031; x += 15.5f ) { float b = MathF.Min( x + 15.5f, 1032 ); if ( x < X0 && b > X0 ) b = X0; else if ( x > X0 && x < X1 ) { x = X1; b = x + 10f; } if ( x < 930 && b > 930 ) { Balus( V3( x, -922.4f, PZ ), V3( 928f, -922.4f, PZ ), "lime", 1.0f, 5.2f ); Balus( V3( 932f, -922.4f, PZ ), V3( b, -922.4f, PZ ), "lime", 1.0f, 5.2f ); } /* gap: head of the Sable Cove path */ else Balus( V3( x, -922.4f, PZ ), V3( b, -922.4f, PZ ), "lime", 1.0f, 5.2f ); if ( b == X0 ) x = X1 - 15.5f; }
	foreach ( float x in new[] { 854f, 874f, 894f, 914f, 928f, 970f, 990f, 1010f, 1026f } ) { Put( BENCH, V3( x, -918.95f, PZ ), -90, root ); if ( x is 874f or 914f or 990f or 1026f ) Put( "street_bin", V3( x + 1.8f, -918.95f, PZ ), 0, root ); }
	bld = "Belvedere"; var fn = FrS( 'N', YN, X0, X1 ); Arcade( fn, 0, 25, new[] { 12.5f }, 1.8f, 67.8f, 69.9f, TZ - .02f, .5f, STONE, "lime" ); foreach ( var g in new[] { FrS( 'E', X1, YS, YN - .5f ), FrS( 'W', X0, YS, YN - .5f ) } ) Arcade( g, 0, 13.5f, new[] { g.n.x > 0 ? 4.6f : 3.9f, g.n.x > 0 ? 9.6f : 8.9f }, 1.7f, 67.8f, 69.9f, TZ - .02f, .5f, STONE, "lime" ); Ex( 'S', YS, X0, X1, 67.8f, TZ - .02f, STONE, "lime", STONE, "lime", .5f ); B( "linen" ); Under( PLB, X0, X1, YS, YN, 72.3f );
	foreach ( float x in new[] { 941.7f, 954.3f } ) foreach ( float y in new[] { -915.5f, -920.5f } ) { B( "limer" ); Lathe( PLASTER, V3( x, y, 68.12f ), 16, (.4f, 0), (.4f, .25f), (.31f, .35f), (.27f, 3.8f), (.42f, 4f), (.42f, 4.18f) ); } B( "base" ); Top( FLAG, X0, X1, YS, YN + .02f, TZ ); B( "lime" ); Sweep( PLASTER, new Vector2[] { new( 0, TZ - .3f ), new( .16f, TZ - .2f ), new( .16f, TZ - .02f ), new( 0, TZ ) }, Ring4( X0, X1, YS, YN ), true );
	float rr = (TZ - PV) / 28; Flight( Fr( 945.5f, YN, 1, 0 ), 0, 2.2f, PV, 28, rr, .3f, TERRAZZO, "marbleflat" ); Flight( Fr( 950.5f, YN + 2.2f, -1, 0 ), 0, 2.2f, PV, 28, rr, .3f, TERRAZZO, "marbleflat" ); foreach ( var (a, b) in new[] { (X0, 937.4f), (958.6f, X1) } ) { B( "lime" ); Bx( STONE, a, b, YN, YN + 2.2f, 67.8f, TZ - .01f ); B( "base" ); Top( FLAG, a, b, YN - .02f, YN + 2.2f, TZ ); }
	{ var f = FrS( 'N', YN + 2.18f, X0, X1 ); B( "lime" ); foreach ( int s in new[] { 0, 1 } ) { var p = s == 0 ? new[] { V3( 1.9f, 0, 67.9f ), V3( 10f, 0, 67.9f ), V3( 1.9f, 0, TZ - .22f ) } : new[] { V3( 15f, 0, 67.9f ), V3( 23.1f, 0, 67.9f ), V3( 23.1f, 0, TZ - .22f ) }; FQ( f, STONE, p ); } }
	B( "black" ); Rail( V3( 945.3f, YN + 2.1f, PV + .2f ), V3( 937.4f, YN + 2.1f, TZ ), 1, .22f, true ); Rail( V3( 950.7f, YN + 2.1f, PV + .2f ), V3( 958.6f, YN + 2.1f, TZ ), 1, .22f, true ); foreach ( var (a, b) in new[] { (X0 + .15f, 937.3f), (958.7f, X1 - .15f) } ) Balus( V3( b, YN + 2.05f, TZ ), V3( a, YN + 2.05f, TZ ), "lime", 1.05f, 2 ); Balus( V3( 958.4f, YN - .15f, TZ ), V3( 937.6f, YN - .15f, TZ ), "lime" ); Balus( V3( X0 + .15f, YN + 1.9f, TZ ), V3( X0 + .15f, YS + .15f, TZ ), "lime" ); Balus( V3( X1 - .15f, YS + .15f, TZ ), V3( X1 - .15f, YN + 1.9f, TZ ), "lime" ); Balus( V3( X0 + .3f, YS + .15f, TZ ), V3( X1 - .3f, YS + .15f, TZ ), "lime" );
	// pergola: ten stone columns, teak beams and slats, open on all sides; the lounge under it looks south over the bay
	bld = "Pergola"; const float gx0 = 940.6f, gx1 = 955.4f, gy0 = -923.7f, gy1 = -916.3f, HZ = TZ + 2.85f;
	for ( int i = 0; i < 5; i++ ) foreach ( float y in new[] { gy0, gy1 } ) { float x = gx0 + (gx1 - gx0) * i / 4; B( "lime" ); Bx( PLASTER, x - .26f, x + .26f, y - .26f, y + .26f, TZ, TZ + .3f ); Bx( PLASTER, x - .22f, x + .22f, y - .22f, y + .22f, HZ - .1f, HZ ); B( "limer" ); Lathe( PLASTER, V3( x, y, TZ + .3f ), 16, (.2f, 0), (.16f, .08f), (.145f, 2.2f), (.2f, 2.36f), (.2f, 2.45f) ); }
	B( "teak" ); foreach ( float y in new[] { gy0, gy1 } ) foreach ( int s in new[] { -1, 1 } ) Bx( WOODA, gx0 - .75f, gx1 + .75f, y + s * .1f - .035f, y + s * .1f + .035f, HZ, HZ + .24f );
	for ( float x = gx0 - .45f; x < gx1 + .5f; x += .74f ) Bx( WOODA, x - .035f, x + .035f, gy0 - .7f, gy1 + .7f, HZ + .16f, HZ + .36f ); for ( float y = gy0 - .5f; y < gy1 + .55f; y += .31f ) Bx( WOODA, gx0 - .7f, gx1 + .7f, y - .025f, y + .025f, HZ + .36f, HZ + .41f );
	foreach ( var (id, x, y, yaw, version) in new (string, float, float, float, string)[] {
		("firebowl_stone", 948, -920.3f, 0, null), ("sofa_teak_low", 948, -917.55f, 0, null), ("sofa_teak_low", 944.95f, -920.3f, 90, null), ("sofa_teak_low", 951.05f, -920.3f, -90, null), ("table_side_teak", 946.45f, -917.6f, 20, null), ("table_side_teak", 949.6f, -917.5f, -35, null), ("table_side_teak", 945, -921.75f, 75, null),
		("chair_rope_round", 942.2f, -918.2f, 28, null), ("chair_rope_round", 942.1f, -922, 62, "navy"), ("chair_rope_round", 953.9f, -918.1f, -24, null), ("chair_rope_round", 953.8f, -922.1f, -66, "navy"), ("lounger_teak", 937.9f, -920.6f, 8, null), ("lounger_teak", 939.2f, -920.9f, -4, null), ("lounger_teak", 957.6f, -920.8f, 3, null), ("table_side_teak", 958.7f, -920.2f, 0, null),
		("planter_bowl", 936.7f, -923.8f, 0, null), ("planter_bowl", 959.3f, -923.8f, 0, null), ("plant_palm", 941.6f, -916.4f, 15, null), ("plant_palm", 954.5f, -916.4f, 200, null), ("lantern_teak", 946.7f, -921.9f, 12, null), ("lantern_teak", 949.4f, -922.3f, 40, null), ("lantern_teak", 940.4f, -919.4f, 0, null) } ) KitPut( id, V3( x, y, TZ ), yaw, root, version );
	foreach ( float x in new[] { 943.6f, 948f, 952.4f } ) HangAny( "light_rattan", V3( x, -920, HZ + .16f ), .7f, root ); LampAt( 948, -920.2f, TZ + 2.15f, 9, 1.1f ); LampAt( 948, -920.3f, TZ + .75f, 5, .8f, new Color( 1f, .55f, .22f ) );
	LampAt( 948, -914, 71.6f, 9, 1.3f );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 9. Tennis court, pocket garden, estate plot =================
{
	bld = "Tennis"; const float cx = 960, cy = -790; B( "signgreen" ); Lay2( CONCR, 951, 969, -808, -772, 68.1f ); B( "navy" ); Lay2( CONCR, cx - 5.485f, cx + 5.485f, cy - 11.885f, cy + 11.885f, 68.104f ); B( "paint" ); void Ln( float a, float b, float c, float d ) => Top( PLAIN, cx + a, cx + b, cy + c, cy + d, 68.108f ); foreach ( float x in new[] { -5.485f, -4.115f, 4.065f, 5.435f } ) Ln( x, x + .05f, -11.885f, 11.885f ); foreach ( float y in new[] { -11.885f, 11.835f } ) Ln( -5.485f, 5.485f, y, y + .05f ); foreach ( float y in new[] { -6.4f, 6.35f } ) Ln( -4.115f, 4.115f, y, y + .05f ); Ln( -.025f, .025f, -6.4f, 6.4f );
	B( "black" ); foreach ( int s in new[] { -1, 1 } ) Tube( METAL, V3( cx + s * 6.4f, cy, 68.1f ), V3( cx + s * 6.4f, cy, 69.2f ), .05f, -1, 8 ); B( "cord" ); for ( float z = 68.2f; z < 69.05f; z += .12f ) Bar( METAL, V3( cx - 6.4f, cy, z ), V3( cx + 6.4f, cy, z ), .01f, .01f ); for ( float x = -6.3f; x < 6.4f; x += .3f ) Bar( METAL, V3( cx + x, cy, 68.12f ), V3( cx + x, cy, 69.06f ), .01f, .01f ); B( "paint" ); Bx( PLAIN, cx - 6.4f, cx + 6.4f, cy - .01f, cy + .01f, 69.02f, 69.12f );
	B( "green" ); foreach ( var (p, q) in new[] { (V3( 951, -808, 68.1f ), V3( 951, -772, 68.1f )), (V3( 969, -808, 68.1f ), V3( 969, -772, 68.1f )), (V3( 951, -772, 68.1f ), V3( 969, -772, 68.1f )), (V3( 951, -808, 68.1f ), V3( 958.6f, -808, 68.1f )), (V3( 961.4f, -808, 68.1f ), V3( 969, -808, 68.1f )) } ) Rail( p, q, 2.8f, .4f, true ); foreach ( float y in new[] { -800f, -780f } ) Put( BENCH, V3( 951.9f, y, 68.1f ), 0, root ); B( "base" ); Lay2( FLAG, 958.6f, 961.4f, -818.5f, -808, 68.1f );
	// empty estate plot for players: 43 x 53 m of level lawn, wall, double gate, service pillar
	bld = "Estate plot"; EWall( 'S', -816.5f, 986, 1002.6f, 1.1f, PLB, "render", "lime", 67.8f ); EWall( 'S', -816.5f, 1009.6f, 1031, 1.1f, PLB, "render", "lime", 67.8f ); EWall( 'W', 985.8f, -816.3f, -761, 1.1f, PLB, "render", "lime", 67.8f ); EWall( 'E', 1031.2f, -816.3f, -761, 1.1f, PLB, "render", "lime", 67.8f ); EWall( 'N', -760.8f, 986, 1031, 1.1f, PLB, "render", "lime", 67.8f ); Gate( 'S', -816.5f, 1002.8f, 1009.4f, "render", "lime", PLB ); B( "base" ); Lay2( GRAVEL, 1002.8f, 1009.4f, -816.3f, -806, 68.09f );
	B( "white" ); { var f = Fr( 994f, -817.2f, 0, -1 ); OB( f, PLAIN, 0, 3.4f, -.06f, 0, 69.5f, 71.2f ); B( "navy" ); OB( f, PLAIN, 0, 3.4f, 0, .01f, 70.7f, 71.2f ); B( "teak" ); foreach ( float a in new[] { .15f, 3.25f } ) OB( f, WOODA, a - .06f, a + .06f, -.18f, -.06f, 67.9f, 71.3f ); Text( "ESTATE PLOT 5", At( f, 1.7f, .02f, 70.95f ), f.Item3, .2f, Color.White, "Georgia" ); Text( "43 x 53 m   BUILD YOUR OWN HOUSE", At( f, 1.7f, .01f, 70.2f ), f.Item3, .1f, new Color( .1f, .12f, .2f ), "Poppins" ); } KitPut( "cabinet_utility_slim", V3( 1001.8f, -817.1f, 68.05f ), 0, root );   // supply pillar of the plot, on the ground against the wall
}

// ================= 10. Furniture helpers =================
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
	var f = FY( x, y, yaw ); float h = w / 2; SoftF( f, -h - .25f, h + .25f, .01f, .13f, z + .1f, z + 1.35f, .05f, head ); B( "walnut" ); OB( f, WOODA, -h, h, .13f, 2.15f, z + .1f, z + .32f ); SoftF( f, -h + .02f, h - .02f, .14f, 2.12f, z + .32f, z + .56f, .06f, "softw" ); SoftF( f, -h - .03f, h + .03f, .8f, 2.17f, z + .3f, z + .62f, .07f, cover ); foreach ( int s in new[] { -1, 1 } ) { SoftF( f, s * h / 2 - .36f, s * h / 2 + .36f, .16f, .62f, z + .55f, z + .74f, .08f, "softw" ); B( "walnut" ); float a = s * (h + .42f); OB( f, WOODA, a - .25f, a + .25f, .02f, .44f, z + .12f, z + .5f ); B( "brass" ); OB( f, METAL, a - .06f, a + .06f, .44f, .455f, z + .33f, z + .35f ); KitPut( ((int)(MathF.Abs( x ) / 7) % 3) switch { 0 => "light_table_drum", 1 => "light_table_jug", _ => "light_table_reading" }, At( f, a, .23f, z + .502f ), yaw, root, null, 1, null, false ); }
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
void Dl( float z, params float[] xy ) { for ( int i = 0; i < xy.Length; i += 2 ) KitPut( "light_downlight", V3( xy[i], xy[i + 1], z ), 0, root, bld.StartsWith( "Casa" ) ? "brass" : bld.StartsWith( "Meridian" ) ? "black" : null, 1.6f, null, false ); }
void Pot( float x, float y, float z, string st = "blackwall", float s = .5f ) { B( st ); Lathe( PLASTER, V3( x, y, z ), 12, (.2f, 0), (.27f, .5f), (.29f, .52f), (.22f, .53f) ); Put( PINE, V3( x, y, z + .5f ), x * 61 % 360, root, s, null, false ); }
void Car( float x, float y, float z, float yaw, Color c, string id = "vista_car" ) { Put( id, V3( x, y, z - (id == "vista_pickup" ? .039f : 0) ), yaw, root, 1, null, false, c ); var g = new GameObject( true, "Car collision" ); g.Parent = root; g.WorldPosition = V3( x, y, z + .7f ) * U; g.WorldRotation = Rotation.FromYaw( yaw ); g.Tags.Add( "world" ); var bc = g.Components.Create<BoxCollider>(); bc.Scale = new Vector3( 4.7f, 1.7f, 1.35f ) * U; bc.Static = true; }
void Lounger( float x, float y, float yaw, float z ) { var f = FY( x, y, yaw ); B( "teak" ); OB( f, WOODA, -.34f, .34f, -.95f, .95f, z + .2f, z + .27f ); foreach ( int s in new[] { -1, 1 } ) foreach ( float d in new[] { -.8f, .75f } ) OB( f, WOODA, s * .3f - .03f, s * .3f + .03f, d, d + .06f, z, z + .2f ); SoftF( f, -.32f, .32f, -.4f, .93f, z + .27f, z + .37f, .04f, "softw" ); B( "softw" ); FQ( f, PLB, V3( -.32f, -.38f, z + .37f ), V3( .32f, -.38f, z + .37f ), V3( .32f, -.95f, z + .8f ), V3( -.32f, -.95f, z + .8f ) ); FQ( f, PLB, V3( .32f, -.42f, z + .28f ), V3( -.32f, -.42f, z + .28f ), V3( -.32f, -1.0f, z + .76f ), V3( .32f, -1.0f, z + .76f ) ); }
void Barrel( Vector3 a, Vector3 dir ) { B( "teak" ); Tube( WOODA, a, a + dir * .22f, .27f, .33f, 12 ); Tube( WOODA, a + dir * .22f, a + dir * .66f, .33f, .33f, 12, false ); Tube( WOODA, a + dir * .66f, a + dir * .88f, .33f, .27f, 12 ); B( "darkpipe" ); foreach ( float t in new[] { .12f, .27f, .58f, .73f } ) Tube( METAL, a + dir * t, a + dir * (t + .04f), t is .12f or .73f ? .31f : .337f, -1, 12, false ); }
void Rack( (Vector3 o, Vector3 u, Vector3 n) f, float L, float z, float h ) { int nx = (int)(L / .42f), nz = (int)(h / .34f); B( "walnut" ); for ( int i = 0; i <= nx; i++ ) OB( f, WOODA, L * i / nx - .012f, L * i / nx + .012f, 0, .3f, z, z + nz * .34f ); for ( int j = 0; j <= nz; j++ ) OB( f, WOODA, 0, L, 0, .29f, z + j * .34f, z + j * .34f + .02f ); for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < nz; j++ ) for ( int q = 0; q < 3; q++ ) { if ( (i * 5 + j * 3 + q * 7) % 8 == 0 ) continue; var c = At( f, L * (i + .22f + q * .28f) / nx, .06f, z + j * .34f + .065f ); B( (i + j + q) % 3 == 0 ? "wine" : "bottle" ); Tube( PLAIN, c, c + f.n * .19f, .042f, -1, 6, false ); Tube( PLAIN, c + f.n * .19f, c + f.n * .3f, .04f, .015f, 6 ); } }
void Pend( float x, float y, float zc, float z, string st = "brass" ) => HangAny( st == "black" ? "light_cone:black" : bld.StartsWith( "Casa" ) ? "light_basket:brown" : bld.StartsWith( "Ashcombe" ) ? "light_drum" : bld.StartsWith( "Meridian" ) ? "light_globe:black" : bld.StartsWith( "Parade" ) ? "light_float:clear" : "light_rattan", V3( x, y, zc ), zc - z, root );
void BathSet( float tx, float ty, float tyaw, float wx, float wy, float wyaw, float z, params (float x, float y, float yaw)[] sinks ) { Put( BATH, V3( tx, ty, z ), tyaw, root ); Put( WC, V3( wx, wy, z ), wyaw, root ); foreach ( var (x, y, yaw) in sinks ) { Put( SINK, V3( x, y, z ), yaw, root ); KitPut( "mirror_villa", V3( x, y, z ) - Rotation.FromYaw( yaw ).Forward * .016f, yaw + 90, root, bld.StartsWith( "Villa" ) ? "black" : bld.StartsWith( "Ashcombe" ) ? "walnut" : bld.StartsWith( "Meridian" ) ? "steel" : null, 1, null, false ); } }

// ================= 11. Villa Maris, furnished =================
{
	const float F = 69.512f, L2 = 73.1f; bld = "Villa living"; { var w = FrS( 'S', -884.58f, 869.5f, 874.9f ); B( "walnut" ); OB( w, WOODA, 0, 5.4f, 0, .05f, F, 72.8f ); OB( w, WOODA, .5f, 4.9f, .05f, .5f, F + .25f, F + .55f ); B( "black" ); OB( w, PLAIN, 1.4f, 4f, .06f, .12f, F + .95f, F + 2.4f ); B( "navy" ); FV( w, PLAIN, 1.45f, 3.95f, .125f, F + 1f, F + 2.35f ); }
	Rug( 870, 874.6f, -890.4f, -886.1f, F, "softw", "softg" ); Sofa( 872.2f, -889.9f, 90, F, 3.4f, "softg" ); Sofa( 869.9f, -887.6f, 0, F, 1.1f, "softo" ); Sofa( 874.6f, -887.6f, 180, F, 1.1f, "softo" ); TableC( 871.4f, 873, -888.4f, -887.5f, F, .36f, "marbleflat", TERRAZZO, "black" ); TableC( 876.2f, 880.6f, -888.9f, -887.7f, F, .75f, "walnut", WOODA, "black" ); Diners( 876.2f, 880.6f, -888.9f, -887.7f, F, 4 ); foreach ( float x in new[] { 877.2f, 878.4f, 879.6f } ) Pend( x, -888.3f, 72.8f, F + 1.75f, "black" ); Art( FrS( 'E', 862.36f, -887.8f, -884.8f ), 1.5f, F + 1.7f, 1.8f, 1.3f, "linen", "navy", "copper" ); Pot( 883, -885.2f, F ); Pot( 863, -891.4f, F, "render" );
	bld = "Villa kitchen"; KRun( FrS( 'S', -877.35f, 874.4f, 883.6f ), 0, 9.2f, F, "cream", false, 4.6f ); { var t = FrS( 'E', 873.68f, -884.3f, -877.9f ); B( "walnut" ); OB( t, WOODA, 0, 4.4f, 0, .62f, F, F + 2.4f ); B( "black" ); for ( int i = 1; i < 6; i++ ) OF( t, PLAIN, i * .73f - .006f, i * .73f + .006f, .62f, .626f, F + .05f, F + 2.38f ); OF( t, PLAIN, 1.6f, 2.15f, .62f, .635f, F + .9f, F + 1.5f ); } B( "blackwall" ); Bx( PLAIN, 876.7f, 880.9f, -881.6f, -880.8f, F, F + .88f ); B( "marbleflat" ); Bx( TERRAZZO, 876.5f, 881.1f, -882, -880.6f, F + .88f, F + .94f ); foreach ( float x in new[] { 877.4f, 878.8f, 880.2f } ) { B( "darkpipe" ); Lathe( METAL, V3( x, -882.25f, F ), 10, (.2f, 0), (.18f, .03f), (.03f, .05f), (.03f, .64f) ); SoftF( FY( x, -882.25f, 0 ), -.19f, .19f, -.18f, .18f, F + .64f, F + .74f, .04f, "softo" ); Pend( x, -881.3f, 72.8f, F + 1.75f ); }
	bld = "Villa living"; Put( WC, V3( 872.1f, -877.95f, F ), -90, root ); Put( SINK, V3( 873.5f, -882.8f, F ), 180, root ); Art( FrS( 'W', 870.5f, -884.3f, -882.2f ), 1.05f, F + 1.6f, 1.1f, 1.5f, "copper", "linen", "oxide" ); Pot( 870, -877.9f, F ); Dl( 72.8f, 864.5f, -886.5f, 867.5f, -886.5f, 867.5f, -890, 872, -886, 872, -890.5f, 882, -886.5f, 882, -890.5f, 866.5f, -880, 868.8f, -880, 875.5f, -879, 878.8f, -879, 882.2f, -879, 872, -880 );
	LampAt( 867.5f, -888, 72, 8, 1.6f, soft ); LampAt( 877.5f, -888.3f, 72, 8, 1.7f, soft ); LampAt( 878.8f, -880.5f, 72, 7, 1.5f, soft ); LampAt( 867.8f, -880.2f, 72, 6, 1.2f, soft ); Car( 853.1f, -881.6f, 68.17f, 90, new Color( .02f, .025f, .03f ) ); Car( 859.9f, -881.6f, 68.17f, 90, new Color( .45f, .03f, .02f ) ); Dl( 72.8f, 853, -882, 856.5f, -882, 860, -882, 856.5f, -888 ); LampAt( 856.5f, -883.5f, 71.8f, 10, 1.6f, soft ); { var g = FrS( 'N', -891.65f, 854, 860.2f ); B( "steel" ); OB( g, METAL, .3f, 3.6f, 0, .55f, 68.16f, 69.06f ); B( "oak" ); OB( g, WOODA, .25f, 3.65f, 0, .6f, 69.06f, 69.12f ); }
	bld = "Villa bedrooms"; Sofa( 860.95f, -890.6f, 0, L2, 2.6f, "softb" ); { var w = FrS( 'W', 868.9f, -893.8f, -887 ); B( "walnut" ); OB( w, WOODA, 1.6f, 5.2f, 0, .4f, L2 + .2f, L2 + .5f ); B( "black" ); OB( w, PLAIN, 2.3f, 4.5f, 0, .06f, L2 + .85f, L2 + 2.1f ); } Rug( 861.8f, 864.4f, -892.6f, -888.6f, L2, "softb", "softw" ); TableC( 862.6f, 863.6f, -891.3f, -889.9f, L2, .36f, "walnut", WOODA, "black" ); Put( "wooden_desk_01", V3( 868.2f, -879.2f, L2 ), 180, root ); Put( WCHAIR, V3( 867.2f, -879.2f, L2 ), 0, root ); Put( DLAMP, V3( 868.3f, -878.7f, L2 + .76f ), 180, root );
	BedC( 878.9f, -879.4f, 180, L2, 1.6f, "softg", "softgr" ); BedC( 888.62f, -879.4f, 180, L2, 1.6f, "softo", "softg" ); foreach ( float x in new[] { 869.5f, 879.5f } ) { Put( "wardrobe01", V3( x, -877.8f, L2 ), 0, root ); Rug( x + 3.6f, x + 6.4f, -881.2f, -877.4f, L2, "softg", "softw" ); } BedC( 883.6f, -884.3f, -90, L2, 2f, "softb", "softg" ); Rug( 881.6f, 885.6f, -888.2f, -885.2f, L2, "softw", "softb" ); foreach ( float y in new[] { -889.4f, -890.8f, -892.2f } ) Put( "wardrobe01", V3( 875.5f, y, L2 ), 0, root ); Sofa( 887.2f, -891.6f, 180, L2, 1.8f, "softw" ); Art( FrS( 'S', -884.3f, 885.6f, 888.6f ), 1.6f, L2 + 1.6f, 1.2f, 1.2f, "navy", "linen", "gold" );
	BathSet( 872.1f, -893.3f, 0, 869.65f, -888.2f, 0, L2 + .012f, (869.1f, -890, 0), (869.1f, -891.1f, 0) ); B( "alu" ); Put( TOWEL, V3( 874.9f, -890, L2 + 1.1f ), 180, root, 1, null, false ); Dl( 76.1f, 864.6f, -890, 866, -881, 874, -879.4f, 884, -879.4f, 874, -883.4f, 881, -883.4f, 880, -889, 885, -889, 872, -889 ); LampAt( 865.5f, -886.6f, 75.4f, 8.5f, 1.5f, soft ); LampAt( 878.9f, -883.4f, 75.4f, 8, 1.2f, soft ); LampAt( 882.5f, -889.5f, 75.2f, 7.5f, 1.4f, soft );
	bld = "Villa terrace"; foreach ( float x in new[] { 868f, 870.2f, 874.6f, 876.8f, 881f, 883.2f } ) Lounger( x, -900.1f, -90, 69.5f ); foreach ( float y in new[] { -881.4f, -885.6f } ) { Sofa( 887.6f, y, y < -884 ? 90 : -90, 69.5f, 2.6f, "softw", "softb" ); } TableC( 886.7f, 888.5f, -884, -883, 69.5f, .38f, "oak", WOODA, "black" ); foreach ( float x in new[] { 863f, 865f, 890.4f, 891.8f } ) Pot( x, -893.4f - (x > 880 ? 14 : 0), 69.5f, "blackwall", .65f );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 12. Casa Alondra, furnished, with the bookcase that opens =================
{
	const float F = 70.6f, C = 74.2f, L2 = 74.6f, C2 = 77.8f, BF = 68.12f, BC = 70.34f; bld = "Casa library"; { var w = FrS( 'E', 974.38f, -889.9f, -881.4f ); Shelf( w, 0, 1.75f, F, 2.95f, .35f ); Shelf( w, 1.75f, 3.5f, F, 2.95f, .35f ); Shelf( w, 3.5f, 5.27f, F, 2.95f, .35f ); Shelf( w, 6.61f, 8.5f, F, 2.95f, .35f ); B( "walnut" ); OB( w, WOODA, 5.27f, 6.61f, 0, .35f, F + 2.42f, F + 2.95f ); OB( w, WOODA, 0, 8.5f, 0, .42f, F + 2.95f, F + 3.12f ); }
	{ var w = FrS( 'N', -889.92f, 974.8f, 983.9f ); for ( int i = 0; i < 3; i++ ) Shelf( w, .15f + i * 1.6f, 1.75f + i * 1.6f, F, 2.95f, .35f ); Art( w, 7f, F + 2.1f, 1.7f, 1.2f, "signgreen", "gold", "walnut", "gold" ); } Rug( 976.6f, 982.4f, -888.4f, -883.6f, F, "burg", "gold" ); TableC( 978.6f, 981.2f, -888.7f, -887.6f, F, .78f, "walnut", WOODA, "walnut" ); Put( WCHAIR, V3( 979.9f, -889.2f, F + .03f ), 90, root ); Put( DLAMP, V3( 981f, -888.2f, F + .78f ), 120, root ); Put( "book_01", V3( 979.4f, -888.1f, F + .78f ), 30, root, 1, null, false ); foreach ( var (x, y, w) in new[] { (979f, -882.6f, -60f), (982.2f, -883f, -130f) } ) Put( SOFA2, V3( x, y, F + .012f ), w, root, .8f ); Chandelier( 979.6f, -885.8f, C, F + 2.6f, .6f, 6 ); LampAt( 979.6f, -885.8f, F + 2.7f, 7.5f, 1.4f );
	B( "joint" ); for ( int i = 0; i < 7; i++ ) { float t0 = (-86 + i * 12) * MathF.PI / 180, t1 = (-86 + (i + 1) * 12) * MathF.PI / 180; Vector3 K( float r, float t ) => V3( 974.73f + r * MathF.Cos( t ), -883.3f + r * MathF.Sin( t ), F + .006f ); Up4( PLAIN, K( 1.2f, t0 ), K( 1.235f, t0 ), K( 1.235f, t1 ), K( 1.2f, t1 ) ); }   // the clue: a worn arc on the parquet
	bld = "Casa rooms"; { var w = FrS( 'S', -890.08f, 972.4f, 983.9f ); Fire( w, 5.8f, F, "marbleflat", true ); Art( w, 5.8f, F + 2.1f, 1.6f, 1.1f, "signgreen", "gold", "sage", "gold" ); Art( w, 2f, F + 1.8f, 1f, 1.4f, "burgwall", "gold", "linen", "gold" ); Art( w, 9.6f, F + 1.8f, 1f, 1.4f, "navy", "linen", "gold", "gold" ); } Rug( 975.4f, 981.2f, -894.6f, -891, F, "burg", "gold" ); Sofa( 978.2f, -894.3f, 90, F, 2.8f, "softgr", "softw" ); Sofa( 975.3f, -892.2f, 0, F, 1.1f, "softo", "softw" ); Sofa( 981.1f, -892.2f, 180, F, 1.1f, "softo", "softw" ); TableC( 977.3f, 979.1f, -892.9f, -892.1f, F, .42f, "walnut", WOODA, "brass" ); Chandelier( 978.2f, -893.5f, C, F + 2.5f, .8f, 8 ); LampAt( 978.2f, -893.8f, F + 2.7f, 8.5f, 1.6f );
	TableC( 999.2f, 1003.8f, -895.2f, -894, F, .76f, "walnut", WOODA, "walnut" ); Diners( 999.2f, 1003.8f, -895.2f, -894, F, 5 ); Chandelier( 1001.5f, -894.6f, C, F + 2.3f, .9f, 10 ); LampAt( 1001, -894.6f, F + 2.6f, 8, 1.6f ); Art( FrS( 'S', -890.08f, 1000, 1005.6f ), 2.8f, F + 1.9f, 2.2f, 1.3f, "sage", "signgreen", "gold", "gold" ); KRun( FrS( 'W', 1005.6f, -889.9f, -881.4f ), 0, 8.4f, F, "sage", false, 4.2f ); KRun( FrS( 'S', -881.4f, 998.2f, 1000.9f ), 0, 2.7f, F, "sage", true, 1.4f ); B( "sage" ); Bx( PLAIN, 999, 1002.4f, -886.2f, -885.3f, F, F + .88f ); B( "marbleflat" ); Bx( TERRAZZO, 998.8f, 1002.6f, -886.5f, -885, F + .88f, F + .94f ); Put( "fridge", V3( 994.5f, -888.6f, F ), 0, root ); foreach ( float x in new[] { 999.8f, 1001.6f } ) Pend( x, -885.75f, C, F + 1.8f ); LampAt( 1000, -885.6f, F + 2.9f, 7.5f, 1.5f );
	{ var w = FrS( 'E', 984.08f, -892.4f, -888.2f ); B( "walnut" ); OB( w, WOODA, 1f, 3.2f, 0, .42f, F + .78f, F + .83f ); foreach ( float a in new[] { 1.05f, 3.08f } ) OB( w, WOODA, a, a + .07f, .03f, .38f, F, F + .78f ); B( "gold" ); OF( w, METAL, 1.4f, 2.8f, 0, .05f, F + 1.15f, F + 2.7f ); B( "alu" ); FV( w, METAL, 1.48f, 2.72f, .055f, F + 1.23f, F + 2.62f ); } Chandelier( 988.2f, -889.5f, C2, 73f, 1f, 12 ); LampAt( 988.2f, -889.5f, 73, 9.5f, 1.7f ); Pot( 984.7f, -882.2f, F, "clay", .6f ); Pot( 984.7f, -897.8f, F, "clay", .6f );
	BedC( 976.8f, -889.1f, -90, L2, 2, "softgr", "softo" ); Rug( 974.8f, 978.8f, -893, -890, L2, "softo", "softw" ); foreach ( float y in new[] { -896.6f, -898f } ) Put( "wardrobe01", V3( 972.9f, y + .2f, L2 ), 0, root ); Sofa( 982, -897.7f, 90, L2, 1.8f, "softw" ); BathSet( 974.4f, -887.8f, 0, 983.3f, -882.6f, 180, L2 + .012f, (977.4f, -881.42f, -90), (978.7f, -881.42f, -90) ); BedC( 1001, -889.1f, -90, L2, 1.7f, "softo", "softb" ); Put( "wardrobe01", V3( 1005.2f, -897, L2 ), 180, root ); BedC( 1001, -888.9f, 90, L2, 1.7f, "softb", "softgr" ); Put( "wardrobe01", V3( 1005.2f, -882.2f, L2 ), 180, root ); Put( "wooden_desk_01", V3( 994.6f, -886.6f, L2 ), 0, root ); KitPut( "chair_office_manager", V3( 995.45f, -886.6f, L2 ), -90, root ); Art( FrS( 'E', 984.08f, -892, -884 ), 4f, L2 + 1.6f, 2.6f, 1.4f, "burgwall", "gold", "navy", "gold" ); Dl( C2, 978, -893.6f, 978, -885, 1000, -894, 1000, -885, 989, -896, 986.5f, -884 ); LampAt( 978.5f, -892.6f, C2 - .7f, 8.5f, 1.3f ); LampAt( 1000, -889.4f, C2 - .7f, 9.5f, 1.3f );
	bld = "Casa cellar"; { var w = FrS( 'N', -898.5f, 974, 983.8f ); Rack( w, 9.8f, BF + .05f, 1.75f ); Rack( FrS( 'W', 983.88f, -898, -890.6f ), 7.2f, BF + .05f, 1.75f ); } TableC( 977, 979.4f, -895.4f, -894.4f, BF, .8f, "walnut", WOODA, "walnut" ); Put( WCHAIR, V3( 977.7f, -893.9f, BF ), -90, root ); Put( WCHAIR, V3( 978.7f, -895.9f, BF ), 90, root ); B( "bottle" ); foreach ( float x in new[] { 977.5f, 978f, 978.2f } ) Lathe( PLAIN, V3( x, -894.9f, BF + .8f ), 8, (.04f, 0), (.04f, .18f), (.014f, .24f), (.014f, .31f) ); for ( int i = 0; i < 4; i++ ) { B( "teak" ); Bx( WOODA, 972.6f, 973.45f, -897.9f + i * .82f - .3f, -897.9f + i * .82f + .3f, BF, BF + .2f ); Barrel( V3( 972.55f, -897.9f + i * .82f, BF + .5f ), V3( 1, 0, 0 ) ); } foreach ( float x in new[] { 975.2f, 981.4f } ) KitPut( "light_flush", V3( x, -893, BC ), 0, root, "bronze", 1, null, false ); LampAt( 978.4f, -893.6f, BC - .5f, 8, 1.4f );
	Text( "1928", V3( 979.1f, -890.135f, BC - .12f ), V3( 0, -1, 0 ), .09f, new Color( .9f, .7f, .35f ), "Georgia" ); bld = "Casa strong room"; { var w = FrS( 'S', -881.42f, 975, 983.6f ); B( "blackwall" ); OB( w, METAL, .4f, 4.6f, 0, .7f, BF, BF + .78f ); for ( int i = 0; i < 8; i++ ) { float a = .8f + i % 4 * .98f, z = BF + 1.02f + i / 4 * .55f; B( "black" ); OB( w, PLAIN, a - .42f, a + .42f, .02f, .1f, z, z + .5f ); B( "screen" ); FV( w, EMIT, a - .39f, a + .39f, .102f, z + .03f, z + .47f ); } } Put( WCHAIR, V3( 977.4f, -883, BF ), 90, root ); BedC( 983.98f, -883.2f, 180, BF, .9f, "softg", "softg" ); { var w = FrS( 'W', 983.98f, -889.7f, -885.4f ); B( "steel" ); for ( int j = 0; j < 4; j++ ) OB( w, METAL, .5f, 4, 0, .45f, BF + .2f + j * .5f, BF + .23f + j * .5f ); foreach ( float a in new[] { .5f, 3.96f } ) OB( w, METAL, a, a + .04f, .0f, .45f, BF, BF + 1.95f ); B( "brass" ); for ( int i = 0; i < 14; i++ ) OB( w, METAL, .8f + i % 7 * .2f, .96f + i % 7 * .2f, .1f, .36f, BF + .73f + i / 7 * .07f, BF + .79f + i / 7 * .07f ); B( "oxide" ); for ( int i = 0; i < 4; i++ ) OB( w, PLAIN, .8f + i * .7f, 1.35f + i * .7f, .06f, .4f, BF + 1.23f, BF + 1.5f ); } B( "alu" ); Bx( METAL, 974.5f, 975.3f, -888.6f, -887.6f, BF, BF + 1.3f ); B( "black" ); Tube( METAL, V3( 975.3f, -888.1f, BF + .8f ), V3( 975.36f, -888.1f, BF + .8f ), .1f, -1, 12 ); foreach ( float x in new[] { 978.2f, 979.8f } ) KitPut( "light_louvre", V3( x, -885.6f, BC ), 0, root, null, 1, null, false ); LampAt( 979, -885.6f, BC - .5f, 6.5f, 1.2f, new Color( .85f, .93f, 1f ) ); panelLeaves.Add( (V3( 978.44f, -890, BF ), V3( 1, 0, 0 ), 1.3f, 2.06f, 100, "steel") ); KitPut( "light_flush", V3( 973.3f, -882.2f, C ), 0, root, "bronze", 1, null, false );
	{	// bookcase leaf: closed it completes the shelves, used it swings into the library
		var hinge = V3( 974.73f, -883.31f, F + .015f ); var keep = faces; faces = new(); var kk = new GameObject( true, "Library bookcase" ); kk.Parent = doors; kk.Tags.Add( "sh_secret" ); var w = FrS( 'E', 974.39f, -884.61f, -883.31f ); var parts = new List<(string st, List<(string, Vector3[], Vector2[])> l)>(); var saved = buckets; buckets = new(); string sb = bld; bld = "L"; Shelf( w, .01f, 1.29f, F + .015f, 2.38f, .34f ); var made = new List<GameObject>(); foreach ( var (key, l) in buckets ) { faces = l; string st = key.Split( '|' )[1]; var mc = Flush( st, kk, st == "walnut", 0, styles[st].c ); mc.Static = false; mc.GameObject.Tags.Add( "sh_secret" ); made.Add( mc.GameObject ); } buckets = saved; bld = sb; faces = keep; var pos = made.Select( g => g.WorldPosition ).ToArray(); kk.WorldPosition = hinge * U; for ( int i = 0; i < made.Count; i++ ) made[i].WorldPosition = pos[i]; Hinge( kk, 130 );
	}
	bld = "Casa terrace"; foreach ( float x in new[] { 975.8f, 977.6f } ) foreach ( float y in new[] { -909.6f, -913f } ) if ( x < 977 ) Lounger( x + .3f, y, 0, 69.55f ); foreach ( float y in new[] { -909.4f, -911.4f, -913.4f } ) Lounger( 1001.4f, y, 180, 69.55f ); TableC( 998.8f, 1001.8f, -902.2f, -901.2f, F, .75f, "teak", WOODA, "teak" ); Diners( 998.8f, 1001.8f, -902.2f, -901.2f, F, 3 ); foreach ( float x in new[] { 975f, 983.6f, 994.4f, 1003f } ) Pot( x, -900.1f, F, "clay", .6f ); foreach ( float x in new[] { 986.2f, 991.8f } ) WallLight( "light_wall_lantern", V3( x, -878.6f, F + 2.25f ), V3( 0, 1, 0 ), "bronze" ); HangAny( "light_lantern_hung:bronze", V3( 989, -879.8f, 74.98f ), 1.2f, root ); LampAt( 989, -876.6f, F + 3f, 9, 1.3f );
	Car( 962.4f, -878.7f, 68.21f, 0, new Color( .55f, .53f, .48f ) ); foreach ( float y in new[] { -889.2f, -884f, -878.7f } ) KitPut( "light_tube", V3( 962.5f, y, 71.695f ), 0, root, null, 1, null, false ); LampAt( 962.6f, -884.6f, 70.9f, 9, 1.4f, soft );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 13. Ashcombe (empty), The Meridian (one flat furnished, two empty), shops =================
{
	const float F = 69f; bld = "Ashcombe ground"; Fire( FrS( 'E', 872.45f, -799.5f, -784.5f ), 7.5f, F, "marbleflat", false ); Fire( FrS( 'W', 905.55f, -799.5f, -791.7f ), 3.9f, F, "marbleflat", false ); KRun( FrS( 'W', 905.55f, -791.4f, -784.5f ), .1f, 6.8f, F, "cream", false, 3.2f ); KRun( FrS( 'N', -791.52f, 898.6f, 904.8f ), .1f, 6, F, "cream", true, 2.8f ); foreach ( float y in new[] { -795.6f, -788.4f } ) Chandelier( 878, y, 72.8f, F + 2.6f, .8f, 8 ); LampAt( 878, -792, F + 3, 11, 2 ); Chandelier( 890, -793, 72.8f, F + 2.7f, .9f, 10 ); LampAt( 890, -792, F + 3, 9.5f, 1.8f ); Chandelier( 900, -795.7f, 72.8f, F + 2.7f, .7f, 8 ); LampAt( 900, -792.5f, F + 3.1f, 9.5f, 1.8f ); foreach ( var (x, y) in new[] { (878f, -796f), (878f, -788f), (890f, -793f), (900f, -796f), (900f, -788f) } ) Pend( x, y, 76.6f, 75.7f ); LampAt( 880, -792, 75.6f, 11, 1.5f ); LampAt( 898, -792, 75.6f, 11, 1.5f ); bld = "Ashcombe upper"; BathSet( 904.4f, -789.5f, 90, 904.9f, -786.2f, 180, 73.208f, (901.73f, -784.47f, -90), (902.67f, -784.47f, -90) ); Pend( 896.7f, -788, 76.6f, 75.7f );
	bld = "Ashcombe coach house"; foreach ( float y in new[] { -819f, -815f, -811f, -807f } ) HangAny( "light_tube_hung:green", V3( 857, y, 71.895f ), .45f, root ); LampAt( 857, -813, 71, 11, 1.6f, soft ); bld = "Ashcombe portico"; { var c = V3( 889, -802.2f, 72.65f ); HangAny( "light_lantern_hung", c, 1.1f, root ); }
	for ( int k = 1; k < 4; k++ )
	{
		float z = MF + k * MH, x0 = k == 3 ? 910.85f : 908.35f, x1 = k == 3 ? 933.15f : 935.65f; bld = $"Meridian {k}"; KRun( FrS( 'W', x1, -890.3f, -881.4f ), .1f, 6.4f, z, k == 3 ? "blackwall" : "white", false, 2.6f ); BathSet( x0 + 1.1f, -884.9f, 0, x0 + .6f, -882.5f, 0, z + .008f, (x0 + 2.5f, -885.5f, 90) ); B( "base" ); Top( WHITETILE, x0, 915.92f, -885.5f, -881.36f, z + .008f ); Dl( z + 3.2f, x0 + 4, -888, x0 + 4, -883.5f, 922, -888.6f, x1 - 3, -886, x0 + 4, -894, 922, -894, x1 - 4, -894, x0 + 4, -899, 922, -899, x1 - 4, -899 ); LampAt( 922, -895.6f, z + 2.6f, 13, 1.9f, soft );
	}
	{
		float z = MF + 3 * MH; bld = "Meridian 3"; Rug( 913, 918.6f, -898.8f, -894, z, "softw", "softb" ); Sofa( 915.8f, -898.2f, 90, z, 3.2f, "softb", "softw" ); Sofa( 912.6f, -896, 0, z, 1.1f, "softo", "softw" ); TableC( 915, 916.6f, -896.6f, -895.8f, z, .36f, "marbleflat", TERRAZZO, "brass" ); { var w = FrS( 'S', -890.58f, 914.6f, 920.4f ); B( "walnut" ); OB( w, WOODA, .6f, 5f, 0, .42f, z + .2f, z + .5f ); B( "black" ); OB( w, PLAIN, 1.6f, 4f, 0, .06f, z + .95f, z + 2.3f ); } TableC( 926.4f, 930.4f, -896.4f, -895.2f, z, .75f, "walnut", WOODA, "brass" ); Diners( 926.4f, 930.4f, -896.4f, -895.2f, z, 4 ); Pend( 927.6f, -895.8f, z + 3.2f, z + 1.8f ); Pend( 929.2f, -895.8f, z + 3.2f, z + 1.8f ); BedC( 910.9f, -888, 0, z, 1.7f, "softg", "softb" ); Art( FrS( 'S', -890.58f, 924, 929 ), 2.4f, z + 1.7f, 1.9f, 1.4f, "gold", "navy", "linen" ); Pot( 932.3f, -900.2f, z );
		z = MF; bld = "Meridian 0"; { var w = FrS( 'N', -886.4f, 911, 916 ); B( "walnut" ); } B( "walnut" ); Bx( WOODA, 928.6f, 929.3f, -889.4f, -885, z, z + 1.05f ); B( "marbleflat" ); Bx( TERRAZZO, 928.5f, 929.5f, -889.5f, -884.9f, z + 1.05f, z + 1.1f ); Text( "THE MERIDIAN", V3( 922, -890.4f, z + 2.98f ), V3( 0, 1, 0 ), .15f, new Color( .75f, .55f, .25f ), "Poppins" ); Text( "THE MERIDIAN", V3( 913.7f, -876.98f, MF + 3.15f ), V3( 0, 1, 0 ), .19f, new Color( .12f, .12f, .13f ), "Poppins" ); Sofa( 911, -885.6f, 0, z, 2.4f, "softg", "softo" ); TableC( 912.2f, 913, -886.4f, -884.8f, z, .4f, "marbleflat", TERRAZZO, "brass" ); Pot( 917, -882.2f, z ); Pot( 927, -882.2f, z ); Dl( z + 3.2f, 913.5f, -884, 922, -888.6f, 931, -885, 914, -894, 922, -894, 930, -894, 914, -899, 922, -899, 930, -899 ); LampAt( 914.5f, -886.6f, z + 2.6f, 9, 1.6f, soft ); LampAt( 922, -897, z + 2.6f, 13, 1.9f, soft ); LampAt( 919.9f, -884, MF + 9, 12, 1.2f, soft );
		z = MF + 4 * MH; bld = "Meridian roof"; foreach ( float x in new[] { 912.5f, 914.8f, 929.2f, 931.5f } ) Lounger( x, -899.6f, -90, z ); Sofa( 922, -899.6f, 90, z, 2.8f, "softw", "softb" ); TableC( 921.2f, 922.8f, -898.4f, -897.6f, z, .38f, "oak", WOODA, "black" ); foreach ( var (a, b, c, d) in new[] { (910f, 910.9f, -897f, -889f), (933.1f, 934f, -897f, -889f) } ) Planter( a, b, c, d, z, .6f, "blackwall" );
	}
	const float S0 = 68.45f; bld = "Parade 1"; { var f = FrS( 'W', 960.6f, -835.2f, -829 ); B( "navy" ); OB( f, PLAIN, 0, 6, 0, .65f, S0, S0 + 1.0f ); B( "marbleflat" ); OB( f, TERRAZZO, -.05f, 6.05f, -.05f, .72f, S0 + 1.0f, S0 + 1.05f ); var w = FrS( 'W', 961.65f, -836, -828 ); B( "walnut" ); foreach ( float h in new[] { 1.5f, 2f, 2.5f } ) OB( w, WOODA, .8f, 7, 0, .28f, S0 + h, S0 + h + .035f ); for ( int i = 0; i < 24; i++ ) { B( i % 3 == 0 ? "linen" : i % 3 == 1 ? "navy" : "gold" ); Lathe( PLAIN, At( w, 1 + i % 8 * .75f, .14f, S0 + 1.535f + i / 8 * .5f ), 8, (.05f, 0), (.07f, .14f) ); } Put( TILL, At( f, 1, .3f, S0 + 1.05f ), 180, root ); } foreach ( var (x, y) in new[] { (952.6f, -835f), (952.6f, -828.6f), (953.4f, -831.8f) } ) { Put( "tablerounda", V3( x, y, S0 ), 0, root ); foreach ( int i in new[] { 0, 1 } ) { var q = Rotation.FromYaw( 30 + 180 * i ).Forward; Put( CHAIR, V3( x, y, S0 ) + q * .72f, 210 + 180 * i, root ); } Pend( x, y, 72.4f, S0 + 2f ); }
	bld = "Parade 2"; foreach ( var (x, y) in new[] { (964.6f, -834.6f), (971.4f, -834.6f), (966.4f, -830.4f), (969.6f, -830.4f) } ) { B( "walnut" ); Bx( WOODA, x - .7f, x + .7f, y - .35f, y + .35f, S0, S0 + .9f ); B( "navy" ); Top( PLB, x - .66f, x + .66f, y - .31f, y + .31f, S0 + .905f ); B( "glass" ); Bx( GLASS, x - .7f, x + .7f, y - .35f, y + .35f, S0 + .91f, S0 + 1.25f ); B( "brass" ); for ( int i = 0; i < 6; i++ ) Tube( METAL, V3( x - .5f + i * .2f, y, S0 + .91f ), V3( x - .5f + i * .2f, y, S0 + .97f + i % 3 * .04f ), .04f, .02f, 8 ); } { var w = FrS( 'E', 962.36f, -837, -827 ); var v = FrS( 'W', 973.64f, -837, -827 ); for ( int i = 0; i < 3; i++ ) { Art( w, 2 + i * 3, S0 + 1.8f, 1.5f, 1.6f, i == 1 ? "navy" : "linen", i == 0 ? "oxide" : "gold", "signgreen", "gold" ); Art( v, 2 + i * 3, S0 + 1.8f, 1.5f, 1.6f, i == 1 ? "burgwall" : "sage", "linen", i == 0 ? "navy" : "gold", "gold" ); } }
}
cancellationToken.ThrowIfCancellationRequested();

// ================= 14. Gardens, fountains, street lamps =================
{
	bld = "Gardens"; void Hd( bool ax, float c, float a, float b, float s = 1, float z = 68.05f ) { int n = Math.Max( 1, (int)MathF.Round( (b - a) / (s > .7f ? 4.5f : 3.4f) ) ); float w = (b - a) / n; for ( int i = 0; i < n; i++ ) { float p = a + (i + .5f) * w; Put( HEDGE, ax ? V3( p, c, z ) : V3( c, p, z ), ax ? 90 : 0, root, w / 3.6f, null, s > .7f ); } }
	Hd( false, 848.4f, -916, -861 ); Hd( true, -916.9f, 849, 899 ); Hd( false, 900.4f, -916, -861 ); Hd( false, 942.9f, -906, -861 ); Hd( false, 953.1f, -906, -861 ); Hd( true, -917.6f, 962, 1030 ); Hd( false, 1031.4f, -916, -861 ); Hd( false, 848.6f, -838, -759 ); Hd( true, -757.8f, 850, 916 ); Hd( false, 971.2f, -808, -772 ); Hd( true, -757.8f, 946, 984 );
	foreach ( int sx in new[] { -1, 1 } ) foreach ( int sy in new[] { -1, 1 } ) { float cx = 889 + sx * 13.6f, cy = -767 + sy * 5; Hd( true, cy - 2.6f, cx - 5, cx + 5, .5f ); Hd( true, cy + 2.6f, cx - 5, cx + 5, .5f ); Hd( false, cx - 5, cy - 2.2f, cy + 2.2f, .5f ); Hd( false, cx + 5, cy - 2.2f, cy + 2.2f, .5f ); B( "base" ); Top( DIRT, cx - 4.7f, cx + 4.7f, cy - 2.3f, cy + 2.3f, 68.07f ); Put( PINE, V3( cx, cy, 68.05f ), 40 * sx, root, .95f, null, false ); for ( int i = 0; i < 6; i += 2 ) Put( new[] { "summer_flowers_01", "summer_flowers_02", "summer_flowers_03" }[i % 3], V3( cx - 3.8f + i % 3 * 3.2f + (i > 2 ? 1 : 0), cy + (i < 3 ? -1.2f : 1.2f), 68.06f ), i * 71, root, 1, null, false ); }
	void Rim( float x, float y, float r, float h, string st ) { B( st ); for ( int i = 0; i < 28; i++ ) { float t0 = MathF.Tau * i / 28, t1 = MathF.Tau * (i + 1) / 28; Vector3 P( float q, float t, float z ) => V3( x + q * MathF.Cos( t ), y + q * MathF.Sin( t ), z ); float z0 = 68f, z1 = 68.1f + h; Quad( PLASTER, P( r, t0, z0 ), P( r, t1, z0 ), P( r, t1, z1 ), P( r, t0, z1 ) ); Quad( PLASTER, P( r - .4f, t1, z0 ), P( r - .4f, t0, z0 ), P( r - .4f, t0, z1 ), P( r - .4f, t1, z1 ) ); Quad( PLASTER, P( r - .4f, t0, z1 ), P( r, t0, z1 ), P( r, t1, z1 ), P( r - .4f, t1, z1 ) ); } }
	// kit fountains: the tiered one at half size for the great lawn, the round basin with its stone ball for the terrace; water and spray are drawn here
	void Pond( float x, float y, float r, float z ) { B( "water" ); Face( GLASS, Enumerable.Range( 0, 28 ).Select( i => V3( x + r * MathF.Cos( MathF.Tau * i / 28 ), y + r * MathF.Sin( MathF.Tau * i / 28 ), z ) ).ToArray() ); }
	void Fountain( float x, float y, bool tiers )
	{
		if ( !tiers ) { const float q = 1.4f; KitPut( "fountain_round", V3( x, y, 68.04f ), 0, root, "lime", q ); Pond( x, y, 1.345f * q, 68.04f + .38f * q ); return; }
		const float k = .52f, z = 68.04f; KitPut( "fountain_town", V3( x, y, z ), 0, root, null, k ); Pond( x, y, 5.21f * k, z + .6f * k ); Pond( x, y, 2.36f * k, z + 2.22f * k ); Pond( x, y, 1.18f * k, z + 3.62f * k );   // the moving water is made by fountains.cs
	}
	Fountain( 889, -813.4f, true ); Fountain( 989, -867.4f, false ); { B( "lime" ); foreach ( var (a, b, c, d) in new[] { (883.7f, 894.3f, -764.2f, -763.9f), (883.7f, 894.3f, -760.3f, -760f), (883.7f, 884f, -763.9f, -760.3f), (894f, 894.3f, -763.9f, -760.3f) } ) Bx( PLASTER, a, b, c, d, 67.9f, 68.6f ); B( "poolb" ); Top( WALLTILE, 884, 894, -763.9f, -760.3f, 68.13f ); B( "water" ); Top( GLASS, 884, 894, -763.9f, -760.3f, 68.5f ); }
	for ( float y = -838; y < -823; y += 4.6f ) foreach ( int s in new[] { -1, 1 } ) Put( PINE, V3( 889 + s * 2.6f, y, 68.05f ), y * 77 % 360, root, 1, null, false ); foreach ( float x in new[] { 875f, 879.4f, 898.6f, 903f } ) Put( PINE, V3( x, -801.4f, 68.05f ), x * 31 % 360, root, .9f, null, false ); foreach ( float x in new[] { 975f, 979f, 983f, 995f, 999f, 1003f } ) { Put( x % 4 > 2 ? PINE : "beech_bush_regular_small", V3( x, -879.4f, 68.05f ), x * 31 % 360, root, .9f, null, false ); Put( "summer_flowers_01", V3( x + 1.6f, -879f, 68.05f ), x * 70 % 360, root, 1, null, false ); } foreach ( float y in new[] { -895f, -889f, -884f } ) Put( "beech_shrub_tall_small", V3( 1009.5f, y, 68.05f ), y * 50 % 360, root, .7f, null, false );
	foreach ( float y in new[] { -872f, -880f, -888f, -896f } ) foreach ( int s in new[] { -1, 1 } ) { Put( "summer_flowers_02", V3( 948 + s * 4.4f, y, 68.06f ), y * 40 % 360, root, 1, null, false ); if ( y is -880f or -896f ) Put( BENCH, V3( 948 + s * 2.8f, y, 68.1f ), s > 0 ? 180 : 0, root ); }
	foreach ( var (x, y, s) in new[] { (855f, -866f + -3.5f + 7f, .01f), (853f, -902f, .9f), (857f, -912f, .75f), (897f, -905f, .7f), (904f, -911f, .85f), (921f, -913f, .7f), (940.5f, -884f, .6f), (965f, -899f, .8f), (965f, -911f, 1f), (1012f, -905f, 1.1f), (1022f, -893f, 1f), (1013f, -878f, .9f), (1024f, -872f, 1.05f), (1026f, -911f, .8f), (856f, -832f, 1f), (868f, -830f, .8f), (900f, -830f, .85f), (912f, -833f, 1f), (924f, -826f, .9f), (926f, -803f, 1.1f), (918f, -790f, 1f), (915f, -774f, .9f), (862f, -790f, 1.1f), (859f, -774f, .9f), (949f, -770f, .9f), (978f, -800f, 1f), (977f, -784f, .85f), (978f, -768f, 1.05f), (1021f, -838f, 1.1f), (1026f, -852f, .9f) } ) if ( s > .1f ) Tree( x, y, 68f, s, x * 53 % 360 );
	// lantern standards; every third one carries a light
	bld = "Street"; int ls = 0; foreach ( var (x, y, z) in new[] { (894f, -844f, 67.3f), (904f, -857f, 67.6f), (921.5f, -857f, 67.9f), (922f, -843.6f, 67.9f), (955f, -857f, 68.3f), (970f, -845f + .5f, 68.42f), (986f, -845f + .5f, 68.42f), (987f, -857f, 68.3f), (945.4f, -872f, 68.1f), (950.6f, -888f, 68.1f), (945.4f, -904f, 68.1f), (866f, -806f, 68.1f), (912f, -806f, 68.1f), (936f - 1.2f, -800f, 68.2f), (884f, -918f, 68.05f), (924f, -918f, 68.05f), (980f, -918f, 68.05f), (1016f, -918f, 68.05f) } )
	{ var c = V3( x, y, z ); KitPut( "light_post_lantern", c, x * 37 % 360, root, null, 1.15f ); if ( ls++ % 4 == 1 ) LampAt( x, y, z + 3.7f, 11, 1.1f ); }
	Car( 921.9f, -873.4f, 68.11f, 90, new Color( .1f, .12f, .14f ) ); Car( 929.7f, -873.4f, 68.11f, -90, new Color( .6f, .6f, .58f ) ); Car( 897f, -811.4f, 68.11f, 20, new Color( .05f, .12f, .09f ) ); foreach ( var f in new[] { FrS( 'W', 851, -892, -877 ), FrS( 'W', 958, -892, -876 ), FrS( 'W', 852, -822, -804 ) } ) { float a = f.Item1.x > 957 ? 7.6f : 3.4f; Put( "electricalmeter", At( f, a, 0, 69.6f ), 180, root, 1.1f ); Put( "consumerunit", At( f, a + .6f, 0, 69.6f ), 180, root, 1.1f ); }
}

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
	string[] faNot = { "light_wall", "light_post", "light_table", "light_floor", "light_pier", "light_path", "light_festoon", "light_downlight" }, faOnWall = { "light_wall", "lantern_box", "lantern_barn", "lantern_cylinder", "extinguisher_wall", "mailbox_wall", "hose_reel", "clock_facade" }, faBackX = { "hand_dryer", "consumer_unit", "electrical_meter", "electrical_industrial_panel" };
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
		bool onWall = kit && faOnWall.Any( id.StartsWith ), backX = !kit && faBackX.Any( id.StartsWith ), bottle = !kit && id == "fire_extinguisher"; if ( !onWall && !backX && !bottle ) continue;
		var back = onWall ? g.WorldRotation.Left : bottle ? g.WorldRotation.Forward : g.WorldRotation.Backward; var mid = p + Vector3.Up * r.Model.Bounds.Center.z * g.WorldScale.z - back * 1.5f; var w = FaRay( mid, mid + back * 16, g ); if ( !w.Hit || MathF.Abs( w.Normal.z ) > .5f ) continue; float off = w.Distance - 1.5f - (bottle ? r.Model.Bounds.Maxs.x * g.WorldScale.x : 0); if ( off < .8f ) continue;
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
string fitted = FitAll( "Sable Heights" );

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
string opened = SecretCuts( "Sable Heights" );
return new { opened, fitted, faceTotal, counts, texts, doorCount, lampCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };

