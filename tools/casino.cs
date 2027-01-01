// The Meridian casino, block C3R4 (the former Foundry Point site), Market Street and Union Avenue. Run: python sb.py cs lib.cs casino.cs
// Scene roots: "Casino" and "Casino Places". Helpers down to THE MERIDIAN are copied from dt_hotel.cs, the end (flush, FitAll) too.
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
await Models( $@"{FR1} {FRM} {FR2} {SECL} {S}industrial/roof_vents/roof_vent_4.vmdl wooden_door_01b wooden_door_01d metaldoor03a metaldoor04a oak_tree_3 beech_hedge_40x128 beech_bush_regular_small summer_flowers_01 summer_flowers_02 summer_flowers_03 aircon_unit_large_128x64_a metalwheelybin02 metalwheelybin04 vista_car vista_pickup" );
const string CARPET = "materials/ironvale_kit/kit_casino_carpet.vmat"; await Mats( CARPET ); repeat[CARPET] = 2f;
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.2f; repeat[CHECK] = 3.0f; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[WALLTILE] = 2.4f; repeat[EMBOSS] = 2.4f; repeat[FABRIC] = 1.5f; repeat[STRIPE] = 1.6f; repeat[TERRAZZO] = 2f; repeat[GRASS] = 4f;
const string SHEETLIT = "materials/ironvale_kit/kit_casino_mer_lit.vmat", SHEETGLOW = "materials/ironvale_kit/kit_casino_mer_glow.vmat", GILT = "materials/ironvale_kit/kit_casino_mer_gold.vmat"; await Mats( SHEETLIT, SHEETGLOW, GILT );   // the sheet of kit_casino4.py
var root = Root( "Casino" );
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
// Lift shafts (tools/lifts.cs): every floor and ceiling between z0 and z1 is left open over them.
var shafts = new List<(float x0, float x1, float y0, float y1, float z0, float z1)> { (-199.38f, -194.42f, -213.45f, -211.4f, 43f, 80.5f) };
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
void Troffer( float x, float y, float z, bool lamp, float radius = 6.5f, float power = 1.3f )
{
	if ( bld.Contains( "Hotel" ) ) KitPut( "light_louvre", V3( x, y, z ), 0, root, "warm", 1, null, false ); else KitPut( "light_panel", V3( x, y, z ), 0, root, null, 1, null, false );
	if ( lamp ) Lamp( V3( x, y, z - .55f ), radius, new Color( 1f, .95f, .86f ) * power, root );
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
void Chandelier( float x, float y, float zc, float z, float r, int arms, string kind = null )
{	// zc ceiling, z height of the lights, r radius: picks the kit model nearest in size
	HangAny( kind ?? (r >= 1 ? "light_arms_grand" : r >= .7f ? "light_arms" : "light_arms_small"), V3( x, y, zc ), zc - z + .5f, root );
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

// ==================================================== THE MERIDIAN ====================================================
// Local metres: X 0..38 east, Y 0..56 north, from the south-west corner at world (-276, -356). Market Street is north (Y 56), Union Avenue east (X 38).
// Walls, floors, ceilings, stairs and roofs are built here; everything else is a kit model (kit_casino2.py). No games: the add-on brings them, see docs/ADDON_PLACES.md.
const float OX = -276, OY = -356, F = 43.2f, CG = 47.6f, F2 = 48f, C2 = 52.6f, R1 = 53.1f, CH = 48.2f, R0 = 49.2f, CB = 46.2f, GR = 43.08f;
const string PAINT = "materials/ironvale_kit/kit_plastic_white.vmat"; await Mats( PAINT ); repeat[PAINT] = 2f;   // clean painted plaster
Vector3 P( float x, float y, float z ) => new( x + OX, y + OY, z );
(Vector3 o, Vector3 u, Vector3 n) Fl( float x, float y, float nx, float ny ) => Fr( x + OX, y + OY, nx, ny );
void Tp( string m, float x0, float x1, float y0, float y1, float z ) => Top( m, x0 + OX, x1 + OX, y0 + OY, y1 + OY, z );
void Un( string m, float x0, float x1, float y0, float y1, float z ) => Under( m, x0 + OX, x1 + OX, y0 + OY, y1 + OY, z );
void Bx( string m, float x0, float x1, float y0, float y1, float z0, float z1 ) => Box( m, P( x0, y0, z0 ), P( x1, y1, z1 ) );
void Lay( string m, float x0, float x1, float y0, float y1, float z ) { for ( float x = x0; x < x1 - .01f; x += 10 ) for ( float y = y0; y < y1 - .01f; y += 10 ) Tp( m, x, MathF.Min( x + 10, x1 ), y, MathF.Min( y + 10, y1 ), z ); }
// Kit model at local metres; a version the model calls "default" may be named too.
GameObject K( string id, float x, float y, float z, float yaw, string v = null, bool solid = true ) { var m = Model.Load( $"models/ironvale_kit/{id}.vmdl" ); if ( v is not null && !Enumerable.Range( 0, m.MaterialGroupCount ).Any( i => m.GetMaterialGroupName( i ) == v ) ) v = null; return KitPut( id, P( x, y, z ), yaw, root, v, 1, null, solid ); }
void Stretch( GameObject g, float x, float y = 1, float z = 1 ) => g.WorldScale = new Vector3( x, y, z );
void RailM( float x0, float y0, float x1, float y1, float z, string id = "rail_panel_ring", float unit = 1.5f, string v = null ) { float L = MathF.Sqrt( (x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0) ), yaw = MathF.Atan2( y1 - y0, x1 - x0 ) * 57.29578f; int n = Math.Max( 1, (int)MathF.Round( L / unit ) ); for ( int i = 0; i < n; i++ ) { float t = (i + .5f) / n; Stretch( K( id, x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, z, yaw, v ), L / n / unit ); } }
// Every opening stands in one list; rooms and outer walls cut out what lies in their planes. alongX: the wall runs along X and c is its Y.
var openings = new List<(bool alongX, float c, float t, float a0, float a1, float z0, float z1, string m, string st, string fm, string fst)>();
void Op( bool alongX, float c, float t, float a0, float a1, float z0, float z1, string m = PAINT, string st = "linen", string fm = null, string fst = null ) => openings.Add( (alongX, c, t, a0, a1, z0, z1, m, st, fm ?? m, fst ?? st) );
void Dr( bool alongX, float c, float t, float at, float z, string leaf, string frame, Color tint, float open = 0 ) { Op( alongX, c, t, at - HW, at + HW, z, z + DH, PAINT, "linen", CONCR, "conc" ); var p = alongX ? P( at, c, z ) : P( c, at, z ); DoorAt( p.x, p.y, z, alongX ? 90 : 0, leaf, frame, open, tint ); }
// Polished doors, models: frame and leaves; side +1 swings to the left of the wall's direction (north, or west), -1 to the other side.
void Polished( bool alongX, float c, float at, float z, bool two, int side, float open )
{
	float b0 = alongX ? 0 : 90; K( two ? "door_polished_frame_double" : "door_polished_frame", alongX ? at : c, alongX ? c : at, z, b0 ); var u = alongX ? V3( 1, 0, 0 ) : V3( 0, 1, 0 ); var m = Model.Load( "models/ironvale_kit/door_polished_leaf.vmdl" ); if ( m is null || m.IsError ) throw new Exception( "door_polished_leaf" );
	foreach ( int s in two ? new[] { -1, 1 } : new[] { -1 } ) { var g = new GameObject( false, "Polished door" ); g.Parent = doors; g.WorldPosition = ((alongX ? P( at, c, z + .012f ) : P( c, at, z + .012f )) + u * (s * (two ? 1.240f : .630f))) * U; float turn = open * side * -s; g.WorldRotation = Rotation.FromYaw( b0 + (s > 0 ? 180 : 0) + turn ); g.WorldScale = new Vector3( two ? .985f : 1, 1, 1 ); g.Tags.Add( "world" ); g.Components.Create<ModelRenderer>().Model = m; var cl = g.Components.Create<ModelCollider>(); cl.Model = m; cl.Static = false; g.Enabled = true; Hinge( g, open == 0 ? 92 * side * -s : -turn ); }
}
void DrP( bool alongX, float c, float at, float z, int side ) { Op( alongX, c, .2f, at - HW, at + HW, z, z + DH, PAINT, "linen", CONCR, "conc" ); Polished( alongX, c, at, z, false, side, 0 ); }
void DrP2( bool alongX, float c, float at, float z, int side, float open = 0 ) { Op( alongX, c, .2f, at - 1.32f, at + 1.32f, z, z + DH, PAINT, "linen", CONCR, "conc" ); Polished( alongX, c, at, z, true, side, open ); }
(float, float, float, float)[] Cut( bool alongX, float s, float lo, float hi, bool flip, float z0, float z1 ) => openings.Where( o => o.alongX == alongX && MathF.Abs( o.c - s ) < o.t / 2 + .03f && o.a1 > lo + .01f && o.a0 < hi - .01f && o.z1 > z0 && o.z0 < z1 ).Select( o => { float a = MathF.Max( o.a0, lo ), b = MathF.Min( o.a1, hi ); return flip ? (hi - b, hi - a, o.z0, o.z1) : (a - lo, b - lo, o.z0, o.z1); } ).ToArray();
// Room: four inside faces in bands, floor and ceiling. sides: letters of the walls to draw.
void Room( string b, float x0, float x1, float y0, float y1, float z0, float zc, (string m, string st, float top)[] bands, string fm, string fst, string cm, string cst, string sides = "SNWE" )
{
	bld = b;
	if ( sides.Contains( 'S' ) ) Lining( Fl( x1, y0, 0, 1 ), x1 - x0, z0, bands, Cut( true, y0, x0, x1, true, z0, zc ) ); if ( sides.Contains( 'N' ) ) Lining( Fl( x0, y1, 0, -1 ), x1 - x0, z0, bands, Cut( true, y1, x0, x1, false, z0, zc ) );
	if ( sides.Contains( 'W' ) ) Lining( Fl( x0, y0, 1, 0 ), y1 - y0, z0, bands, Cut( false, x0, y0, y1, false, z0, zc ) ); if ( sides.Contains( 'E' ) ) Lining( Fl( x1, y1, -1, 0 ), y1 - y0, z0, bands, Cut( false, x1, y0, y1, true, z0, zc ) );
	if ( fm is not null ) { B( fst ); Lay( fm, x0, x1, y0, y1, z0 ); } if ( cm is not null ) { B( cst ); Un( cm, x0, x1, y0, y1, zc ); }
}
// Skirting, dado cap and cornice along the free lengths of a room's walls (openings left out): wall finish.
void Trim( string b, float x0, float x1, float y0, float y1, float z0, float zc, float dado, string st, bool crown = true )
{
	bld = b; foreach ( var (f, L, ops) in new[] { (Fl( x1, y0, 0, 1 ), x1 - x0, Cut( true, y0, x0, x1, true, z0, zc )), (Fl( x0, y1, 0, -1 ), x1 - x0, Cut( true, y1, x0, x1, false, z0, zc )), (Fl( x0, y0, 1, 0 ), y1 - y0, Cut( false, x0, y0, y1, false, z0, zc )), (Fl( x1, y1, -1, 0 ), y1 - y0, Cut( false, x1, y0, y1, true, z0, zc )) } )
	{
		void Strip( float za, float zb, float d, string s2 ) { float at = 0; B( s2 ); foreach ( var o in ops.Where( o => o.Item3 < zb && o.Item4 > za ).OrderBy( o => o.Item1 ).Append( (L, L, 0f, 0f) ) ) { if ( o.Item1 - at > .06f ) OF( f, PLAIN, at + .001f, o.Item1 - .001f, 0, d, za, zb ); at = MathF.Max( at, o.Item2 ); } }
		Strip( z0, z0 + .15f, .02f, st ); if ( dado > 0 ) Strip( z0 + dado - .03f, z0 + dado + .04f, .03f, "gold" ); if ( crown ) { Strip( zc - .12f, zc, .12f, st ); Strip( zc - .24f, zc - .19f, .03f, "gold" ); }
	}
}
// Lower wall in the style of the kit: gilded skirting with a thin light line, lacquer fields in gilded frames, gilded cap. cell = tone of the sheet; skip = lengths covered by portals and bars (local metres of the building).
void Dado( string b, float x0, float x1, float y0, float y1, string cell, params (char side, float a, float b)[] skip )
{
	bld = b; float cu = cell switch { "burgundy" => 288, "black" => 352, "emerald" => 608, "night" => 736, _ => 992 };
	foreach ( var (side, f, L, ops) in new[] { ('S', Fl( x1, y0, 0, 1 ), x1 - x0, Cut( true, y0, x0, x1, true, F, F + 3 )), ('N', Fl( x0, y1, 0, -1 ), x1 - x0, Cut( true, y1, x0, x1, false, F, F + 3 )), ('W', Fl( x0, y0, 1, 0 ), y1 - y0, Cut( false, x0, y0, y1, false, F, F + 3 )), ('E', Fl( x1, y1, -1, 0 ), y1 - y0, Cut( false, x1, y0, y1, true, F, F + 3 )) } )
	{
		float Loc( float v ) => side switch { 'S' => x1 - v, 'N' => v - x0, 'W' => v - y0, _ => y1 - v };
		var gaps = ops.Where( o => o.Item3 < F + 1f ).Select( o => (a: o.Item1 - .10f, b: o.Item2 + .10f) ).Concat( skip.Where( q => q.side == side ).Select( q => (a: MathF.Min( Loc( q.a ), Loc( q.b ) ), b: MathF.Max( Loc( q.a ), Loc( q.b ) )) ) ).OrderBy( q => q.a ).Append( (a: L, b: L) ); float at = 0;
		foreach ( var q in gaps )
		{
			float s = at, e = q.a; at = MathF.Max( at, q.b ); if ( e - s < .3f ) continue;
			B( "mergold" ); OF( f, GILT, s, e, 0, .045f, F + .005f, F + .15f ); OF( f, GILT, s, e, 0, .042f, F + 1.05f, F + 1.15f );
			B( "merglow" ); Face( SHEETGLOW, new[] { At( f, s, .044f, F + .151f ), At( f, e, .044f, F + .151f ), At( f, e, .022f, F + .185f ), At( f, s, .022f, F + .185f ) }, new[] { new Vector2( 0, 238 ), new Vector2( 512, 238 ), new Vector2( 512, 210 ), new Vector2( 0, 210 ) }.Select( v => v / 1024 ).ToArray() );
			int n = Math.Max( 1, (int)MathF.Round( (e - s) / 1.3f ) ); float w = (e - s) / n;
			for ( int i = 0; i < n; i++ )
			{
				float a = s + i * w + .07f, c = s + (i + 1) * w - .07f, lo = F + .27f, hi = F + .97f; if ( c - a < .12f ) continue; B( "mergold" ); OF( f, GILT, a, c, 0, .032f, lo, lo + .028f ); OF( f, GILT, a, c, 0, .032f, hi - .028f, hi ); OF( f, GILT, a, a + .028f, 0, .030f, lo + .028f, hi - .028f ); OF( f, GILT, c - .028f, c, 0, .030f, lo + .028f, hi - .028f );
				B( "merlit" ); Face( SHEETLIT, new[] { At( f, a + .028f, .012f, lo + .028f ), At( f, c - .028f, .012f, lo + .028f ), At( f, c - .028f, .012f, hi - .028f ), At( f, a + .028f, .012f, hi - .028f ) }, new[] { new Vector2( cu - 9, 489 ), new Vector2( cu + 9, 489 ), new Vector2( cu + 9, 471 ), new Vector2( cu - 9, 471 ) }.Select( v => v / 1024 ).ToArray() );
			}
		}
	}
}
void Outer( string b, (Vector3 o, Vector3 u, Vector3 n) f, float L, float z0, float z1, string m, string st, bool alongX, float c, float lo, bool flip ) { bld = b; Lining( f, L, z0, new[] { (m, st, z1) }, Cut( alongX, c, lo, lo + L, flip, z0, z1 ) ); }

styles["mergold"] = styles["merlit"] = styles["merglow"] = (Color.White, 0, false); styles["champ"] = (new Color( .80f, .68f, .48f ), 0, true); styles["burgdeep"] = (new Color( .30f, .055f, .075f ), 0, true); styles["nightwall"] = (new Color( .10f, .15f, .26f ), 0, true); styles["ivory"] = (new Color( .90f, .85f, .74f ), 0, true); styles["darkstone"] = (new Color( .10f, .10f, .11f ), 0, true); styles["boh"] = (new Color( .74f, .75f, .72f ), 0, true); styles["bohlow"] = (new Color( .34f, .42f, .42f ), 0, true); styles["ceilnight"] = (new Color( .20f, .15f, .15f ), 0, true); styles["neong"] = (new Color( 1f, .62f, .16f ), 0, false); styles["velvet"] = (new Color( .20f, .02f, .035f ), 0, true); styles["lane"] = (new Color( .90f, .90f, .86f ), 0, false);
styles["brickbuff"] = (new Color( .82f, .72f, .58f ), 0, true); styles["mark"] = (new Color( .20f, .022f, .04f ), 0, false); styles["markgold"] = (new Color( .85f, .62f, .26f ), 0, false); styles["marksocket"] = (new Color( .55f, .42f, .20f ), 0, false); styles["green2"] = (new Color( .10f, .22f, .17f ), 0, true); styles["asph"] = (Color.White, 0, true); styles["cove"] = (new Color( 1f, .70f, .36f ), 0, false);
var places = new List<(string kind, int no, Vector3 at, float yaw, float high, string lamp)>(); var ivoryInk = new Color( .95f, .90f, .78f ); var goldInk = new Color( .93f, .74f, .36f ); var bohTint = new Color( .55f, .58f, .56f );

// ---------------------------------------------------------------- openings and doors
Op( true, 55.8f, .4f, 7.95f, 11.05f, F, F + 3.3f, PLASTER, "ivory", TERRAZZO, "darkstone" ); Op( false, .2f, .4f, 46.45f, 49.55f, F, F + 3.3f, PLASTER, "ivory", TERRAZZO, "darkstone" );   // street door, valet door
Op( true, 44.1f, 0, 13.2f, 20f, F, CG ); Op( true, 40f, .3f, 13.6f, 19.6f, F, F + 3.6f, WOODA, "walnut", CARPET, "base" );                       // lobby to passage, passage to hall
Op( false, 20.1f, .2f, 40.6f, 43.8f, F, F + 3.3f, WOODA, "walnut", CARPET, "base" ); Op( true, 40f, .3f, 26f, 34f, F, F + 3.6f, WOODA, "walnut", CARPET, "base" ); Op( true, 48f, 0, 23.6f, 37.6f, F, CG );
Op( true, 48f, 0, .4f, 20f, F2, C2 ); Op( true, 48f, 0, 23.6f, 37.6f, F2, C2 );                                         // function hall is one room round the stair
Op( true, 44f, .2f, .9f, 3.9f, F + 1.02f, F + 2.35f, WOODA, "walnut" ); foreach ( float x in new[] { 7.75f, 10.3f } ) Op( true, 44f, .2f, x - .65f, x + .65f, F + 1.01f, F + 2.30f, WOODA, "walnut" ); Op( false, 13.1f, .2f, 41.35f, 42.65f, F + 1.01f, F + 2.30f, WOODA, "walnut" );
DrP( true, 44f, 5.15f, F, -1 ); foreach ( float z in new[] { F, F2 } ) DrP( false, 20.1f, 48.95f, z, 1 ); Dr( false, 20.1f, .2f, 48.95f, R1 + .02f, "metaldoor04a", FRM, new Color( .4f, .42f, .4f ) );
Dr( true, 40f, .3f, 8.6f, F, "metaldoor03a", FRM, bohTint ); Dr( true, 33.1f, .2f, 9.6f, F, "metaldoor03a", FRM, bohTint ); Op( false, 4.5f, .2f, 36.2f, 37.8f, F, F + 2.35f, METAL, "alu" );      // cage to count room, security to count room, vault
Op( false, 11.1f, .2f, 28.6f, 32.2f, F + 1.05f, F + 2.45f, METAL, "bronze" ); Dr( false, 2.5f, .2f, 28.4f, F, "metaldoor03a", FRM, bohTint ); DrP( false, 2.5f, 21.4f, F, -1 );
DrP( false, 11.1f, 11.1f, F, 1 ); DrP( false, 11.1f, 18.6f, F, 1 ); Dr( true, 9.4f, .2f, 1.4f, F, "metaldoor03a", FRM, bohTint ); DrP2( true, 9.4f, 14.1f, F, -1 ); DrP2( true, 9.4f, 31.5f, F, -1, 92 );
Dr( false, 11.1f, .2f, 5.6f, F, "metaldoor03a", FRM, bohTint ); Op( true, .2f, .4f, 1.4f, 5.4f, F, F + 2.95f, METAL, "bronze", CONCR, "conc" ); Dr( true, .2f, .4f, 8.6f, F, "metaldoor04a", FRM, bohTint ); Dr( false, 37.8f, .4f, 17.6f, F, "metaldoor03a", FRM, new Color( .25f, .18f, .12f ) );
var upWin = new List<(bool alongX, float at)>(); for ( int i = 0; i < 10; i++ ) if ( i != 5 ) { Op( true, 55.8f, .4f, 1.0f + i * 3.8f, 2.8f + i * 3.8f, F2 + .6f, F2 + 3.7f, PLASTER, "ivory" ); upWin.Add( (true, 1.9f + i * 3.8f) ); } for ( int i = 0; i < 4; i++ ) { float y = 41.1f + i * 4; Op( false, 37.8f, .4f, y, y + 1.8f, F2 + .6f, F2 + 3.7f, PLASTER, "ivory" ); upWin.Add( (false, y + .9f) ); }
cancellationToken.ThrowIfCancellationRequested();

// ---------------------------------------------------------------- rooms
(string, string, float)[] Bands( string low, string lst, float h, string up, string ust, float zc ) => new[] { (low, lst, F + h), (up, ust, zc) }; (string, string, float)[] One( string m, string st, float zc ) => new[] { (m, st, zc) };
var lobbyW = Bands( WOODA, "walnut", 1.1f, STRIPE, "champ", CG ); var hallW = Bands( WOODA, "walnut", 1.1f, STRIPE, "burgdeep", CH ); var loungeW = Bands( WOODA, "walnut", 1.1f, STRIPE, "nightwall", CG ); var highW = Bands( WOODA, "walnut", 1.1f, STRIPE, "green2", CG ); var back = Bands( PAINT, "bohlow", 1.2f, PAINT, "boh", CB ); var tiles = Bands( WHITETILE, "linen", 2.1f, PAINT, "ivory", CB );
Room( "Lobby", .4f, 20f, 44.1f, 55.6f, F, CG, lobbyW, CHECK, "marbleflat", EMBOSS, "ivory" ); Room( "Lobby", 13.2f, 20f, 40.15f, 44.1f, F, CG, lobbyW, CHECK, "marbleflat", EMBOSS, "ivory", "SWE" ); Trim( "Lobby", .4f, 20f, 44.1f, 55.6f, F, CG, 1.1f, "walnut" );
Room( "Lounge", 20.2f, 37.6f, 40.15f, 48f, F, CG, loungeW, CARPET, "base", PLAIN, "ceilnight" ); Room( "Lounge", 23.6f, 37.6f, 48f, 55.6f, F, CG, loungeW, CARPET, "base", PLAIN, "ceilnight", "NWE" ); Trim( "Lounge", 20.2f, 37.6f, 40.15f, 48f, F, CG, 1.1f, "walnut" ); Trim( "Lounge", 23.6f, 37.6f, 48f, 55.6f, F, CG, 1.1f, "walnut" );
Room( "Hall", 11.2f, 37.6f, 9.5f, 39.85f, F, CH, hallW, CARPET, "base", null, null ); B( "ceilnight" ); Un( PLAIN, 11.2f, 37.6f, 9.5f, 39.85f, CH + .55f ); Trim( "Hall", 11.2f, 37.6f, 9.5f, 39.85f, F, CH, 1.1f, "walnut", false );
Room( "High room", 17.2f, 37.6f, .4f, 9.3f, F, CG, highW, CARPET, "base", null, null ); B( "ceilnight" ); Un( PLAIN, 17.2f, 37.6f, .4f, 9.3f, CG + .30f ); Trim( "High room", 17.2f, 37.6f, .4f, 9.3f, F, CG, 1.1f, "walnut", false );
Room( "Back rooms", .4f, 6f, 40.15f, 43.9f, F, CB, back, BOARDS, "base", PAINT, "linen" ); Room( "Back rooms", 6.2f, 13f, 40.15f, 43.9f, F, CB, back, BOARDS, "base", CEIL, "linen" ); Room( "Back rooms", 4.6f, 11f, 33.2f, 39.85f, F, CB, back, CHECK, "linen", CEIL, "linen" ); Room( "Back rooms", .4f, 4.4f, 33.2f, 39.85f, F, CB, One( METAL, "alu", CB ), CONCR, "conc", METAL, "alu" );
Room( "Back rooms", 2.6f, 11f, 27.2f, 33f, F, CB, back, BOARDS, "base", CEIL, "linen" ); Room( "Back rooms", 2.6f, 11f, 20.2f, 27f, F, CB, back, CHECK, "linen", CEIL, "linen" ); Room( "Back rooms", 2.6f, 11f, 14.9f, 20f, F, CB, tiles, WHITETILE, "linen", PAINT, "linen" ); Room( "Back rooms", 2.6f, 11f, 9.5f, 14.7f, F, CB, tiles, WHITETILE, "linen", PAINT, "linen" );
Room( "Back rooms", .4f, 2.4f, 9.5f, 33f, F, CB, back, CONCR, "conc", CEIL, "linen" ); Room( "South rooms", .4f, 11f, .4f, 9.3f, F, F + 4f, One( PAINT, "boh", F + 4f ), CONCR, "conc", PAINT, "linen" ); Room( "South rooms", 11.2f, 17f, .4f, 9.3f, F, CB, tiles, WHITETILE, "linen", CEIL, "linen" );
var upW = new[] { (WOODA, "walnut", F2 + 1f), (STRIPE, "champ", C2) }; Room( "Function hall", .4f, 37.6f, 40.15f, 48f, F2, C2, upW, HERR, "base", PAINT, "linen" ); Room( "Function hall", .4f, 20f, 48f, 55.6f, F2, C2, upW, HERR, "base", PAINT, "linen", "NWE" ); Room( "Function hall", 23.6f, 37.6f, 48f, 55.6f, F2, C2, upW, HERR, "base", PAINT, "linen", "NWE" );
Trim( "Function hall", .4f, 37.6f, 40.15f, 48f, F2, C2, 1f, "walnut" ); Trim( "Function hall", .4f, 20f, 48f, 55.6f, F2, C2, 1f, "walnut" ); Trim( "Function hall", 23.6f, 37.6f, 48f, 55.6f, F2, C2, 1f, "walnut" );
Room( "Stair", 20.2f, 23.4f, 48.15f, 55.6f, F, R1 + 3f, One( PAINT, "linen", R1 + 3f ), CONCR, "conc", PAINT, "linen" );
bld = "Reveals"; foreach ( var o in openings.Where( o => o.t > .01f ) )
{
	float d = o.t / 2; Vector3 W( float a, float s, float z ) => o.alongX ? P( a, o.c + s, z ) : P( o.c - s, a, z );
	B( o.fst ); Quad( o.fm, W( o.a0, -d, o.z0 + .001f ), W( o.a1, -d, o.z0 + .001f ), W( o.a1, d, o.z0 + .001f ), W( o.a0, d, o.z0 + .001f ) ); B( o.st ); Quad( o.m, W( o.a0, d, o.z1 ), W( o.a1, d, o.z1 ), W( o.a1, -d, o.z1 ), W( o.a0, -d, o.z1 ) );
	Quad( o.m, W( o.a0, -d, o.z0 ), W( o.a0, d, o.z0 ), W( o.a0, d, o.z1 ), W( o.a0, -d, o.z1 ) ); Quad( o.m, W( o.a1, d, o.z0 ), W( o.a1, -d, o.z0 ), W( o.a1, -d, o.z1 ), W( o.a1, d, o.z1 ) );
}
cancellationToken.ThrowIfCancellationRequested();

// ---------------------------------------------------------------- stairs: ground, function hall, roof; steel stairs outside
{
	bld = "Stair"; const float y0 = 49.9f, tr = .28f, run = 13 * tr;
	foreach ( var (z, r) in new[] { (F, (F2 - F) / 28), (F2, (R1 + .02f - F2) / 28) } )
	{
		float zl = z + 14 * r, zt = z + 28 * r; Flight( Fl( 20.2f, y0, 0, -1 ), 0, 1.5f, z, 14, r, tr, CONCR, "conc" ); Flight( Fl( 23.4f, y0 + run, 0, 1 ), 0, 1.5f, zl, 14, r, tr, CONCR, "conc" ); B( "conc" ); Bx( CONCR, 20.2f, 23.4f, y0 + run, 55.6f, zl - .2f, zl ); Bx( CONCR, 20.2f, 23.4f, 48.15f, y0, zt - .2f, zt );
		Stretch( K( "rail_stair_house", 21.73f, y0, z + r, 90 ), 1, 1, 13 * r / 2.23f ); Stretch( K( "rail_stair_house", 21.87f, y0 + run, zl + r, 270 ), 1, 1, 13 * r / 2.23f );
	}
	RailM( 20.22f, y0 - .03f, 21.72f, y0 - .03f, R1 + .02f );
	bld = "Steel stairs"; const float t1 = .26f; float r1 = (R1 - R0) / 22; Flight( Fl( 24.5f, 39.8f, -1, 0 ), 0, 1.2f, R0, 22, r1, t1, METAL, "bronze" ); float xt = 24.5f + 21 * t1; B( "bronze" ); Bx( METAL, xt, 31.5f, 38.6f, 40.3f, R1 - .12f, R1 + .004f ); foreach ( float x in new[] { xt + .1f, 31.3f } ) Bx( METAL, x, x + .12f, 38.65f, 38.77f, R0, R1 - .12f );
	K( "rail_stair_roof", 24.5f, 38.62f, R0 + r1, 0, "bronze" ); RailM( xt, 38.62f, 31.5f, 38.62f, R1, v: "bronze" ); RailM( 31.47f, 38.64f, 31.47f, 39.84f, R1, v: "bronze" );
	const float t2 = .27f; float r2 = (R0 - GR) / 36, xa = 25.2f, xb = xa + 17 * t2, xc = xb + 1.3f, xd = xc + 17 * t2, zm = GR + 18 * r2; Flight( Fl( xa, -.08f, -1, 0 ), 0, 1.25f, GR, 18, r2, t2, METAL, "bronze" ); Flight( Fl( xc, -.08f, -1, 0 ), 0, 1.25f, zm, 18, r2, t2, METAL, "bronze" ); B( "bronze" ); Bx( METAL, xb, xc, -1.33f, -.08f, zm - .1f, zm ); Bx( METAL, xd, 37.2f, -1.33f, .4f, R0 - .1f, R0 + .006f );
	foreach ( var (x, z) in new[] { (xb + .1f, zm), (xc - .1f, zm), (xd + .1f, R0), (37.1f, R0) } ) Bx( METAL, x - .06f, x + .06f, -1.32f, -1.2f, 42.9f, z - .1f ); K( "rail_stair_yard", xa, -1.31f, GR + r2, 0, "bronze" ); K( "rail_stair_yard", xc, -1.31f, zm + r2, 0, "bronze" ); RailM( xb, -1.31f, xc, -1.31f, zm, v: "bronze" ); RailM( xd, -1.31f, 37.18f, -1.31f, R0, v: "bronze" ); RailM( 37.18f, -1.29f, 37.18f, .0f, R0, v: "bronze" );
}
cancellationToken.ThrowIfCancellationRequested();

// ---------------------------------------------------------------- outside: walls, piers, cornices, roofs
{
	bld = "Front outside"; var N = Fl( 38, 56, 0, 1 ); var E = Fl( 38, 40, 1, 0 ); var W = Fl( 0, 56, -1, 0 ); const float PT = 54.2f, PH = 50.2f;
	Outer( bld, N, 38, 43.15f, PT, PLASTER, "ivory", true, 55.8f, 0, true ); Outer( bld, E, 16, 43.15f, PT, PLASTER, "ivory", false, 37.8f, 40, false ); Outer( bld, W, 16, 43.0f, PT, PLASTER, "ivory", false, .2f, 40, true );
	void Plinth( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1 ) { B( "darkstone" ); OB( f, TERRAZZO, a0, a1, -.02f, .06f, 42.8f, 43.75f ); } Plinth( N, -.06f, 26.95f ); Plinth( N, 30.05f, 38.06f ); Plinth( E, 0, 16 ); Plinth( W, 0, 6.45f ); Plinth( W, 9.55f, 16 );
	void Pier( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z1, float w = .28f ) { B( "ivory" ); OF( f, PLASTER, a - w, a + w, 0, .22f, 43.75f, z1 ); B( "darkstone" ); OB( f, TERRAZZO, a - w - .03f, a + w + .03f, 0, .27f, 42.8f, 43.75f ); B( "gold" ); OF( f, METAL, a - .05f, a + .05f, .22f, .25f, 44.4f, z1 - .4f ); }
	for ( int i = 0; i <= 10; i++ ) Pier( N, Math.Clamp( i * 3.8f, .28f, 37.72f ), 53.4f ); for ( int i = 0; i <= 4; i++ ) { Pier( E, Math.Clamp( i * 4f, .28f, 15.72f ), 53.4f ); if ( i != 2 ) Pier( W, Math.Clamp( i * 4f, .28f, 15.72f ), 53.4f ); }
	void Niche( (Vector3 o, Vector3 u, Vector3 n) f, float a, float w, float z0, float z1, string st ) { B( "bronze" ); OF( f, METAL, a - w / 2, a + w / 2, 0, .06f, z0, z1 ); B( st ); FV( f, PLAIN, a - w / 2 + .09f, a + w / 2 - .09f, .065f, z0 + .09f, z1 - .09f ); B( "gold" ); for ( int k = 0; k < 5; k++ ) OF( f, METAL, a + (k - 2) * w * .17f - .035f, a + (k - 2) * w * .17f + .035f, .06f, .09f, z0 + .22f + .16f * MathF.Abs( k - 2 ), z1 - .22f ); OF( f, METAL, a - w / 2 + .14f, a + w / 2 - .14f, .06f, .08f, z1 - .19f, z1 - .15f ); }
	B( "ivory" ); OF( W, PLASTER, 7.72f, 8.28f, 0, .22f, 48.15f, 53.4f ); B( "gold" ); OF( W, METAL, 7.95f, 8.05f, .22f, .25f, 48.4f, 52.1f ); for ( int i = 0; i < 4; i++ ) Niche( W, 2 + i * 4, 1.9f, 48.75f, 51.85f, i % 2 == 0 ? "velvet" : "nightwall" );
	foreach ( var (y, v, one, two) in new[] { (54f, "red", "DINNER SHOW", "FRIDAY AND SATURDAY"), (42f, "navy", "THE LOUNGE", "MUSIC FROM NINE") } ) { K( "case_poster_lit", 0, y, 44.0f, 270, v ); Text( one, P( -.135f, y, 44.90f ), V3( -1, 0, 0 ), .115f, goldInk, "Georgia" ); Text( two, P( -.135f, y, 44.52f ), V3( -1, 0, 0 ), .068f, ivoryInk, "Georgia" ); }
	{ var bw = Fl( 0, 40, -1, 0 ); for ( int i = 0; i <= 12; i++ ) { float a = .3f + i * 3.28f; B( "ivory" ); OF( bw, PLASTER, a - .25f, a + .25f, 0, .14f, 43.75f, 49.75f ); B( "darkstone" ); OB( bw, TERRAZZO, a - .29f, a + .29f, 0, .18f, 42.8f, 43.75f ); if ( i < 3 ) Niche( bw, a + 1.64f, 2.1f, 44.6f, 48.6f, i == 1 ? "nightwall" : "velvet" ); } B( "bronze" ); OF( bw, METAL, 0, 40, 0, .10f, 49.4f, 49.7f ); B( "neong" ); OF( bw, EMIT, .3f, 10.6f, .10f, .13f, 49.52f, 49.57f ); var bs = Fl( 0, 0, 0, -1 ); foreach ( float a in new[] { .3f, 6.7f, 12.2f, 16.6f, 21f } ) { B( "ivory" ); OF( bs, PLASTER, a - .25f, a + .25f, 0, .12f, 42.8f, 49.75f ); } }
	foreach ( var (f, L) in new[] { (N, 38f), (E, 16f), (W, 16f) } ) { B( "bronze" ); OF( f, METAL, 0, L, 0, .10f, 47.55f, 48.15f ); B( "gold" ); OF( f, METAL, 0, L, .10f, .12f, 47.6f, 47.66f ); OF( f, METAL, 0, L, .10f, .12f, 48.04f, 48.1f ); B( "ivory" ); OF( f, PLASTER, 0, L, 0, .30f, 53.4f, 53.75f ); OF( f, PLASTER, 0, L, 0, .16f, 53.75f, 54.2f ); B( "neong" ); OF( f, EMIT, .3f, L - .3f, .30f, .33f, 53.55f, 53.60f ); }
	Coping( new Vector2[] { new( OX + 38, OY + 40 ), new( OX + 38, OY + 56 ), new( OX, OY + 56 ), new( OX, OY + 40 ) }, 54.2f, "ivory", PLASTER, .4f, .18f );
	foreach ( var (ax, at) in upWin ) { if ( ax ) K( "window_tall_fan", at, 56, F2 + .6f, 180 ); else K( "window_tall_fan", 38, at, F2 + .6f, 90 ); }
	foreach ( var (x, v) in new[] { (1.9f, "red"), (5.7f, "red"), (13.3f, "red"), (24.7f, "navy"), (28.5f, "navy"), (36.0f, "navy") } ) K( "window_show_velvet", x, 56, 43.95f, 180, v ); foreach ( var (y, v) in new[] { (42f, "navy"), (50f, "navy") } ) K( "window_show_velvet", 38, y, 43.95f, 90, v );
	void Poster( bool ax, float at, string one, string two, string v ) { var n = ax ? V3( 0, 1, 0 ) : V3( 1, 0, 0 ); var p = ax ? P( at, 56, 0 ) : P( 38, at, 0 ); if ( ax ) K( "case_poster_lit", at, 56, 44.2f, 180, v ); else K( "case_poster_lit", 38, at, 44.2f, 90, v ); Text( one, p + n * .135f + V3( 0, 0, 45.10f ), n, .115f, goldInk, "Georgia" ); Text( two, p + n * .135f + V3( 0, 0, 44.72f ), n, .068f, ivoryInk, "Georgia" ); }
	Poster( true, 17.1f, "POKER ROOM", "OPEN EVERY NIGHT", "green" ); Poster( true, 20.9f, "THE LOUNGE", "MUSIC FROM NINE", "navy" ); Poster( true, 32.3f, "DINNER SHOW", "FRIDAY AND SATURDAY", "red" ); Poster( false, 46f, "THE MERIDIAN", "OPEN ALL HOURS", "red" ); Poster( false, 54f, "GRAND WHEEL", "SPIN AT MIDNIGHT", "green" );
	B( "base" ); Tp( BITUMEN, .4f, 20f, 40.3f, 55.6f, R1 ); Tp( BITUMEN, 23.6f, 37.6f, 40.3f, 55.6f, R1 ); Tp( BITUMEN, 20f, 23.6f, 40.3f, 47.8f, R1 ); foreach ( var (f, L) in new[] { (Fl( .4f, 55.6f, 0, -1 ), 37.2f), (Fl( .4f, 40, 1, 0 ), 15.6f), (Fl( 37.6f, 55.6f, -1, 0 ), 15.6f) } ) { B( "greystone" ); FV( f, PLASTER, 0, L, 0, R1, PT ); }
	bld = "Roofs"; Outer( bld, Fl( 20f, 55.6f, -1, 0 ), 7.8f, R1, R1 + 3.2f, PLASTER, "greystone", false, 20.1f, 47.8f, true ); foreach ( var (f, L) in new[] { (Fl( 20f, 47.8f, 0, -1 ), 3.6f), (Fl( 23.6f, 47.8f, 1, 0 ), 7.8f), (Fl( 23.6f, 55.6f, 0, 1 ), 3.6f) } ) { B( "greystone" ); FV( f, PLASTER, 0, L, 0, R1, R1 + 3.2f ); } B( "ivory" ); Bx( PLASTER, 19.88f, 23.72f, 47.68f, 55.72f, R1 + 3.2f, R1 + 3.34f );
	// back of the front block above the hall roof, parapet open where the steel stair arrives
	B( "greystone" ); var sf = Fl( 0, 39.85f, 0, -1 ); FV( sf, PLASTER, 0, 38, 0, R0, R1 ); foreach ( var (a, b) in new[] { (0f, 30.1f), (31.4f, 38f) } ) OB( sf, PLASTER, a, b, -.45f, 0, R1, PT );
	bld = "Hall outside"; var HE = Fl( 38, 0, 1, 0 ); Outer( bld, HE, 40, 43.15f, PH, PLASTER, "ivory", false, 37.8f, 0, false ); foreach ( var (a, b) in new[] { (0f, 16.88f), (18.32f, 40f) } ) { B( "darkstone" ); OB( HE, TERRAZZO, a, b, -.02f, .06f, 42.8f, 43.75f ); }
	for ( int i = 0; i < 10; i++ ) { Pier( HE, Math.Clamp( i * 4f, .28f, 40 ), 49.4f ); if ( i == 4 ) continue; float c = i * 4 + 2f; if ( i % 2 == 1 ) { K( "case_poster_lit", 38, c, 44.2f, 90, i % 4 == 1 ? "navy" : "red" ); var (s1, s2) = i switch { 1 => ("HIGH TABLES", "BY INVITATION"), 3 => ("THE LOUNGE", "MUSIC FROM NINE"), 5 => ("DINNER SHOW", "FRIDAY AND SATURDAY"), 7 => ("POKER ROOM", "OPEN EVERY NIGHT"), _ => ("THE MERIDIAN", "OPEN ALL HOURS") }; Text( s1, P( 38.135f, c, 45.10f ), V3( 1, 0, 0 ), .115f, goldInk, "Georgia" ); Text( s2, P( 38.135f, c, 44.72f ), V3( 1, 0, 0 ), .068f, ivoryInk, "Georgia" ); } B( "bronze" ); OF( HE, METAL, c - 1.1f, c + 1.1f, 0, .05f, 47.2f, 48.8f ); B( i % 2 == 0 ? "velvet" : "nightwall" ); FV( HE, PLAIN, c - 1f, c + 1f, .055f, 47.3f, 48.7f ); B( "gold" ); for ( int k = 0; k < 5; k++ ) OF( HE, METAL, c - .84f + k * .4f, c - .76f + k * .4f, .05f, .08f, 47.45f + .15f * MathF.Abs( k - 2 ), 48.55f ); }
	B( "bronze" ); OF( HE, METAL, 0, 40, 0, .10f, 49.4f, 49.7f ); B( "neong" ); OF( HE, EMIT, .3f, 39.7f, .10f, .13f, 49.52f, 49.57f ); Outer( bld, Fl( 0, 40, -1, 0 ), 40, 42.7f, PH, BRICK_C, "brickbuff", false, .2f, 0, true ); Outer( bld, Fl( 0, 0, 0, -1 ), 38, 42.7f, PH, BRICK_C, "brickbuff", true, .2f, 0, false );
	Coping( new Vector2[] { new( OX, OY + 40 ), new( OX, OY ), new( OX + 35.8f, OY ) }, PH, "greystone", PLASTER, .4f, .1f ); Coping( new Vector2[] { new( OX + 37.1f, OY ), new( OX + 38, OY ), new( OX + 38, OY + 40 ) }, PH, "greystone", PLASTER, .4f, .1f );
	B( "greystone" ); foreach ( var (f, L) in new[] { (Fl( 37.6f, .4f, 0, 1 ), 37.2f), (Fl( .4f, .4f, 1, 0 ), 39.45f), (Fl( 37.6f, 39.85f, -1, 0 ), 39.45f) } ) FV( f, PLASTER, 0, L, 0, R0, PH ); B( "base" ); Lay( BITUMEN, .4f, 37.6f, .4f, 39.85f, R0 );
}
foreach ( var (x, y, s) in new[] { (8f, 26f, 0f), (16f, 11.6f, 90f), (30f, 22f, 0f) } ) Put( "aircon_unit_large_128x64_a", P( x, y, R0 ), s, root ); foreach ( var (x, y) in new[] { (24f, 30f), (32f, 12f), (9f, 45f) } ) Put( S + "industrial/roof_vents/roof_vent_4.vmdl", P( x, y, y > 40 ? R1 : R0 ), 0, root ); K( "duct_roof", 11.8f, 26f, R0, 0 ); K( "duct_roof", 16f, 15.6f, R0, 90, "grey" ); K( "duct_roof", 33.8f, 22f, R0, 0 );
cancellationToken.ThrowIfCancellationRequested();

// ---------------------------------------------------------------- entrances and neon signs
void Leaves( float cx, float cy, (Vector3 o, Vector3 u, Vector3 n) f )
{
	float yaw = MathF.Atan2( f.u.y, f.u.x ) * 57.29578f; foreach ( int s in new[] { -1, 1 } ) { var m = Model.Load( "models/ironvale_kit/entrance_leaf.vmdl" ); var g = new GameObject( false, "Entrance door" ); g.Parent = doors; g.WorldPosition = (P( cx, cy, F + .015f ) + f.u * (1.055f * s)) * U; g.WorldRotation = Rotation.FromYaw( s < 0 ? yaw : yaw + 180 ); g.Tags.Add( "world" ); g.Components.Create<ModelRenderer>().Model = m; var c = g.Components.Create<ModelCollider>(); c.Model = m; c.Static = false; g.Enabled = true; Hinge( g, s < 0 ? 92 : -92 ); }
}
{
	var N = Fl( 38, 56, 0, 1 ); var W = Fl( 0, 56, -1, 0 ); K( "entrance_glazed", 9.5f, 55.8f, F, 180 ); Leaves( 9.5f, 55.8f, N ); K( "entrance_glazed", .2f, 48f, F, 270 ); Leaves( .2f, 48f, W ); bld = "Front outside"; B( "darkstone" ); Bx( TERRAZZO, 7.9f, 11.1f, 56f, 56.55f, 42.9f, 43.19f );
	K( "canopy_street_deco", 9.5f, 56.23f, 46.8f, 180 ); Text( "THE MERIDIAN", P( 9.5f, 58.575f, 47.1f ), V3( 0, 1, 0 ), .25f, goldInk, "Georgia" );
	K( "sign_blade_neon", 37.45f, 56.28f, 45.9f, 180 ); foreach ( int s in new[] { 1, -1 } ) { var n = V3( s, 0, 0 ); for ( int i = 0; i < 8; i++ ) Text( "MERIDIAN"[i].ToString(), P( 37.45f + s * .215f, 57.155f, 54.75f - i * .98f ), n, .62f, new Color( 1f, .78f, .36f ), "Georgia" ); Text( "CASINO", P( 37.45f + s * .215f, 57.155f, 46.45f ), n, .19f, new Color( .55f, .85f, 1f ) ); }
	K( "sign_panel_neon", 9.5f, 56.24f, 52.22f, 180 ); Text( "CASINO", P( 9.5f, 56.355f, 52.72f ), V3( 0, 1, 0 ), .46f, new Color( 1f, .80f, .40f ), "Georgia" ); K( "sign_panel_neon", -.24f, 48f, 52.22f, 270 ); Text( "CASINO", P( -.355f, 48f, 52.72f ), V3( -1, 0, 0 ), .46f, new Color( 1f, .80f, .40f ), "Georgia" );
	K( "canopy_valet_deco", -.02f, 45.4f, 43.12f, 270 ); LampAt( OX - 4.4f, OY + 45.6f, 46.1f, 12, 1.7f ); Text( "THE MERIDIAN CASINO", P( -4.66f, 51.215f, 47.06f ), V3( 0, 1, 0 ), .25f, goldInk, "Georgia" ); Text( "THE MERIDIAN", P( -9.325f, 45.4f, 47.06f ), V3( -1, 0, 0 ), .26f, goldInk, "Georgia" );
}

// ---------------------------------------------------------------- lobby, coat check, cage
{
	bld = "Lobby"; B( "gold" ); foreach ( var (x0, x1, y0, y1) in new[] { (1.2f, 19.2f, 44.9f, 44.98f), (1.2f, 19.2f, 54.7f, 54.78f), (1.2f, 1.28f, 44.98f, 54.7f), (19.12f, 19.2f, 44.98f, 54.7f) } ) Tp( METAL, x0, x1, y0, y1, F + .005f );
	foreach ( var (x, y) in new[] { (6.3f, 47.3f), (6.3f, 52.4f), (14f, 47.3f), (14f, 52.4f) } ) K( "column_fluted_lobby", x, y, F, 0 );
	B( "ivory" ); foreach ( float y in new[] { 47.3f, 52.4f } ) Bx( PAINT, .4f, 20f, y - .2f, y + .2f, CG - .25f, CG ); foreach ( float x in new[] { 6.3f, 14f } ) foreach ( var (a, b) in new[] { (44.1f, 47.1f), (47.5f, 52.2f), (52.6f, 55.6f) } ) Bx( PAINT, x - .2f, x + .2f, a, b, CG - .25f, CG );

	K( "ceiling_meridian_lobby", 10.2f, 47.875f, CG - .135f, 0, null, false ); Stretch( K( "chandelier_meridian_grand", 10.15f, 49.85f, CG - .01f, 0, null, false ), .9f, .9f, .80f ); Dado( "Lobby", .4f, 20f, 44.1f, 55.6f, "burgundy" ); K( "wallpanel_meridian_low_one", 6.1f, 55.6f, F + 1.16f, 0 ); K( "wallpanel_meridian_low_one", 13.3f, 55.6f, F + 1.16f, 0 ); K( "floor_meridian_compass", 10.15f, 49.85f, F, 0, null, false ); K( "portal_meridian_casino", 16.6f, 40.15f, F, 180 ); K( "cage_meridian_lobby", 9.02f, 44.1f, F, 180 ); K( "wallpanel_meridian_low", 20f, 52.75f, F + 1.16f, 270 ); K( "wallpanel_meridian_low", .4f, 52.75f, F + 1.16f, 90 ); LampAt( OX + 10.2f, OY + 50f, F + 3.4f, 12, 1.5f ); LampAt( OX + 16.6f, OY + 43f, F + 3.3f, 8, 1f );
	K( "counter_hatch_stone", 2.4f, 44f, F + 1.07f, 180 ); foreach ( float x in new[] { 7.75f, 10.3f } ) K( "window_cashier", x, 44f, F + 1.05f, 180 ); K( "window_cashier", 13.1f, 42f, F + 1.05f, 90 );
	K( "board_name_coats", 2.4f, 44.1f, F + 2.50f, 180 );
	foreach ( float x in new[] { 6.55f, 9.02f, 11.5f } ) K( "stanchion_meridian_velvet", x, 45.95f, F, 90 ); foreach ( var (x, y, r, id, v) in new[] { (2.0f, 53.8f, 325f, "armchair_club", "oxblood"), (1.4f, 51.6f, 0f, "armchair_wing", "wine"), (18.6f, 54.4f, 215f, "armchair_club", "oxblood"), (16.4f, 54.7f, 270f, "armchair_wing", "wine"), (18.9f, 51.8f, 180f, "armchair_tub", "stone") } ) K( id, x, y, F, r + 90, v );
	K( "table_side_tripod", 1.5f, 52.75f, F, 0 ); K( "table_coffee_oval", 17.3f, 53.1f, F, 20 ); K( "plant_palm", 1.2f, 45.3f, F, 0 ); K( "plant_palm", 19.0f, 46.8f, F, 40 ); K( "plant_fig", 12.6f, 54.9f, F, 0 ); K( "rug_border", 9.5f, 53.75f, F + .002f, 90, null, false ); K( "bin_square", 6.35f, 55.2f, F, 180 );
	foreach ( var (x, y, n) in new[] { (.42f, 45.4f, V3( 1, 0, 0 )), (19.98f, 47.2f, V3( -1, 0, 0 )) } ) WallLight( "light_wall_half", P( x, y, F + 2.3f ), n, "bronze" );
	Text( "LOUNGE", P( 19.97f, 42.2f, F + 3.65f ), V3( -1, 0, 0 ), .20f, goldInk, "Georgia" ); Text( "MERIDIAN ROOM", P( 19.93f, 48.95f, F + 3.20f ), V3( -1, 0, 0 ), .12f, goldInk, "Georgia" );
	K( "rail_coats", 2.4f, 41f, F, 0 ); K( "rail_coats", 2.4f, 42.2f, F, 0, "warm" ); foreach ( float x in new[] { 7.75f, 10.3f } ) { K( "desk_cashier", x, 43.2f, F, 0, x > 9 ? "teak" : null ); K( "chair_office_task", x, 42.45f, F, 180, x > 9 ? "navy" : null ); } K( "cabinet_steel_doors", 7.0f, 40.17f, F, 180 ); K( "cabinet_file_four", 11.9f, 40.17f, F, 180 );
}

// ---------------------------------------------------------------- lounge: bar, stage, tables
{
	bld = "Lounge"; for ( int i = 0; i < 4; i++ ) { K( "bar_counter_fluted", 25.95f, 49.5f + i * 1.6f, F, 90 ); K( "bar_back_lit", 23.6f, 49.5f + i * 1.6f, F, 90 ); } K( "cash_register", 24.0f, 53.4f, F + .94f, 90, "black" ); K( "taps_beer", 25.9f, 51.6f, F + 1.10f, 90 ); K( "machine_espresso", 24.0f, 50f, F + .94f, 90, "black" );
	string[] sv = { "navy", "cream", "tan" }; for ( int i = 0; i < 6; i++ ) K( "stool_bar_barrel", 26.95f, 49.3f + i * 1.0f, F, 270 + (i * 37 % 24 - 12), sv[i % 3] ); for ( int i = 0; i < 3; i++ ) HangAny( "light_cone", P( 25.95f, 49.9f + i * 1.9f, CG ), 1.9f, root );
	K( "stage_lounge", 34.88f, 53.74f, F, 0 ); K( "speaker_stack", 32.62f, 52.3f, F + .36f, 14 ).WorldScale = .55f; K( "stool_round", 35.0f, 53.5f, F + .36f, 0, "black" ); K( "speaker_stack", 37.12f, 52.3f, F + .36f, -14 ).WorldScale = .55f; K( "rig_spots", 34.85f, 51.5f, CG, 180, "warm", false ); LampAt( OX + 34.85f, OY + 52.4f, F + 3.1f, 6.5f, 2.2f );
	foreach ( var (x, y, t, c, v) in new[] { (30.2f, 49.4f, "table_cafe_round", "armchair_tub", "navy"), (34.6f, 48.8f, "table_cafe_cast", "armchair_lounge", "teal"), (35.4f, 44.4f, "table_cafe_round", "armchair_tub", "navy"), (22.2f, 46.6f, "table_cafe_cast", "armchair_tub", "stone") } ) { K( t, x, y, F, 0, "dark" ); foreach ( float a in x < 24 ? new[] { 0f, 180 } : new[] { 200f, 310, 80 } ) { float g = a * MathF.PI / 180; K( c, x + MathF.Cos( g ) * 1.02f, y + MathF.Sin( g ) * 1.02f, F, a + 270, v ); } }
	foreach ( var (x, y, n) in new[] { (37.58f, 42.6f, V3( -1, 0, 0 )), (37.58f, 49f, V3( -1, 0, 0 )) } ) WallLight( "light_wall_half", P( x, y, F + 2.2f ), n, "bronze" ); B( "cove" ); K( "bar_meridian_canopy", 23.6f, 51.9f, F + 3.10f, 90 ); K( "ceiling_meridian_stars", 31.2f, 47.6f, CG, 0, null, false ); foreach ( var (a, b, y) in new[] { (21f, 37f, 41f), (27.4f, 31.6f, 54.9f) } ) Un( EMIT, a, b, y, y + .05f, CG - .008f ); LampAt( OX + 30.6f, OY + 47.4f, F + 3.4f, 12.5f, 1.25f ); K( "plant_fig", 27.9f, 55.0f, F, 30 ); K( "painting_gilt", 21.9f, 47.99f, F, 0, "city" ); foreach ( float y in new[] { 45.8f, 51.0f } ) if ( y < 50 ) K( "wallpanel_meridian_blue", 37.6f, y, F + 1.16f, 270 ); K( "wallpanel_meridian_blue", 29.6f, 55.6f, F + 1.16f, 0 ); Dado( "Lounge", 20.2f, 37.6f, 40.15f, 48f, "night" ); Dado( "Lounge", 23.6f, 37.6f, 48f, 55.6f, "night", ('W', 48f, 55.6f), ('S', 23.6f, 37.6f), ('N', 31.9f, 37.6f), ('E', 51.6f, 55.6f) );
}
cancellationToken.ThrowIfCancellationRequested();

// ---------------------------------------------------------------- gaming hall and high-roller room: free places for the add-on
void Mark( float x, float y, float w, float d, float yaw )
{	// inlay in the carpet: gold line, red field, brass floor socket at the back
	float r = yaw * MathF.PI / 180; var fx = V3( MathF.Round( MathF.Cos( r ) ), MathF.Round( MathF.Sin( r ) ), 0 ); var c = P( x, y, F ); float hx = (MathF.Abs( fx.x ) > .5f ? d : w) / 2, hy = (MathF.Abs( fx.x ) > .5f ? w : d) / 2; B( "markgold" ); Quad( PLAIN, c + V3( -hx, -hy, .004f ), c + V3( hx, -hy, .004f ), c + V3( hx, hy, .004f ), c + V3( -hx, hy, .004f ) ); B( "mark" ); hx -= .035f; hy -= .035f; Quad( FABRIC, c + V3( -hx, -hy, .008f ), c + V3( hx, -hy, .008f ), c + V3( hx, hy, .008f ), c + V3( -hx, hy, .008f ) );
	if ( w > 2.8f ) { B( "markgold" ); foreach ( var (ax, ay, bx, by) in new[] { (-1f, -1f, 1f, -1f), (1f, -1f, 1f, 1f), (1f, 1f, -1f, 1f), (-1f, 1f, -1f, -1f) } ) { var a = c + V3( ax * 1.12f, ay * 1.12f, .012f ); var e = c + V3( bx * 1.12f, by * 1.12f, .012f ); var q = V3( -(e - a).Normal.y, (e - a).Normal.x, 0 ) * .02f; Quad( PLAIN, a - q, e - q, e + q, a + q ); } }
	var s = c - fx * (d / 2 - .14f); B( "marksocket" ); Quad( METAL, s + V3( -.07f, -.07f, .012f ), s + V3( .07f, -.07f, .012f ), s + V3( .07f, .07f, .012f ), s + V3( -.07f, .07f, .012f ) );
}
void Place( string kind, float x, float y, float yaw, float high, string lamp ) { var (w, d) = kind switch { "slot" => (.8f, .8f), "table" => (3f, 3f), "wheel" => (2.5f, 1.5f), "cabinet" => (.9f, .9f), "cashier" => (2.2f, 1.4f), _ => (1.6f, 2.2f) }; places.Add( (kind, places.Count( p => p.kind == kind ) + 1, P( x, y, F ), yaw, high, lamp) ); Mark( x, y, w, d, yaw ); }
{
	bld = "Hall"; string[] shade = { "chandelier_meridian_drum", "chandelier_meridian_long", "chandelier_meridian_halo" }; int n = 0;
	// islands of 2 x 5 slot places, three across and two deep; tables in two rows with the dealers' pit between them; the wheel at the south wall
	foreach ( float y in new[] { 35.2f, 31.0f } ) foreach ( float x in new[] { 15.4f, 24.4f, 33.4f } ) foreach ( int s in new[] { 1, -1 } ) for ( int i = 0; i < 5; i++ ) Place( "slot", x + (i - 2) * .8f, y + s * .4f, s > 0 ? 90 : 270, 5, "no" );
	foreach ( float y in new[] { 25.2f, 17.4f } ) foreach ( float x in new[] { 15.2f, 21.3f, 27.5f, 33.6f } ) { Place( "table", x, y, y > 20 ? 90 : 270, 5, "yes, lowest point 3.30" ); K( shade[n++ % 3], x, y, CH, 0, null, false ); }
	Place( "wheel", 23f, 10.35f, 90, 5, "no" ); Place( "cashier", 23.1f, 39.05f, 270, 2.78f, "no" ); bld = "High room"; foreach ( var (x, y) in new[] { (23.6f, 4.9f), (32.4f, 4.6f) } ) { Place( "table", x, y, 90, 4.4f, "yes, lowest point 2.70" ); K( x < 30 ? "chandelier_meridian_long" : "chandelier_meridian_drum", x, y, CG, 0, null, false ); }
	bld = "Hall"; foreach ( var (x, y, id, v) in new[] { (18.3f, 28.8f, "column_meridian_onyx", "gold"), (30.5f, 28.8f, "column_meridian_onyx", "gold"), (18.3f, 13.4f, "column_meridian_palm", "gold"), (30.5f, 13.4f, "column_meridian_palm", "gold") } ) K( id, x, y, F, 0, v );
	B( "walnut" ); foreach ( float y in new[] { 13.4f, 28.8f } ) Bx( WOODA, 11.2f, 37.6f, y - .25f, y + .25f, F + 4.62f, CH ); foreach ( float x in new[] { 18.3f, 30.5f } ) foreach ( var (a, b) in new[] { (9.5f, 13.15f), (13.65f, 28.55f), (29.05f, 39.85f) } ) Bx( WOODA, x - .25f, x + .25f, a, b, F + 4.62f, CH );
		// the coffered ceiling, one model per bay between the beams; undersides of the ribs at CH, so the free height stays 5.00 m
		void C4( string id, float x, float y, float yaw = 0 ) => K( id, x, y, CH, yaw, null, false );
		C4( "ceiling_meridian_corner_s", 14.615f, 11.315f ); C4( "ceiling_meridian_mid_s", 24.4f, 11.315f ); C4( "ceiling_meridian_corner_s_b", 34.185f, 11.315f ); C4( "ceiling_meridian_side", 14.615f, 21.1f ); C4( "ceiling_meridian_side", 34.185f, 21.1f, 180 ); C4( "ceiling_meridian_end", 24.4f, 16.147f ); C4( "ceiling_meridian_end", 24.4f, 26.053f );
		C4( "ceiling_meridian_flank", 19.736f, 21.1f ); C4( "ceiling_meridian_flank", 29.064f, 21.1f ); C4( "ceiling_meridian_dome", 24.4f, 21.1f ); C4( "ceiling_meridian_corner_n", 14.615f, 34.46f ); C4( "ceiling_meridian_mid_n", 24.4f, 34.46f ); C4( "ceiling_meridian_corner_n_b", 34.185f, 34.46f ); C4( "ceiling_meridian_beams", 24.4f, 24.675f );
		Stretch( K( "chandelier_meridian_grand", 24.4f, 21.1f, CH + .38f, 0, null, false ), 1, 1, .85f ); Stretch( K( "statue_meridian_sphere", 24.4f, 21.1f, F, 0 ), .94f, .94f, .94f ); foreach ( float x in new[] { 19.9f, 28.9f } ) K( "sign_meridian_slots", x, 33.1f, CH, 0 ); K( "sign_meridian_tables", 24.4f, 28.8f, CH - .392f, 0 );
		K( "portal_meridian_hall", 16.6f, 39.85f, F, 0 ); K( "portal_meridian_lounge", 30f, 39.85f, F, 0 ); K( "cage_meridian_front", 23.1f, 39.85f, F, 0 ); K( "stage_meridian_wheel", 23f, 9.5f, F, 180 ); K( "portal_meridian_high", 31.5f, 9.5f, F, 180 );
		const float DZ = F + 1.16f; K( "wallpanel_meridian_pair", 37.6f, 13f, DZ, 270 ); K( "wallpanel_meridian_four", 37.6f, 25.4f, DZ, 270 ); K( "wallpanel_meridian_pair", 37.6f, 35f, DZ, 270 ); K( "wallpanel_meridian_lattice", 11.2f, 14.85f, DZ, 90 ); K( "wallpanel_meridian_pair", 11.2f, 23.9f, DZ, 90 ); K( "wallpanel_meridian_one", 11.2f, 35.3f, DZ, 90 );
		K( "wallpanel_meridian_lattice", 18.4f, 9.5f, DZ, 180 ); K( "wallpanel_meridian_one", 27.5f, 9.5f, DZ, 180 ); K( "wallpanel_meridian_lattice", 35.6f, 9.5f, DZ, 180 ); K( "wallpanel_meridian_lattice", 35.95f, 39.85f, DZ, 0 );
		// red runners from both entrances past the cage and down to the tables
		var run = new[] { (12.4f, 36.6f, 36.95f, 38.25f), (15.3f, 17.9f, 38.2f, 39.8f), (28.7f, 31.3f, 38.2f, 39.8f), (19.0f, 21.4f, 28.7f, 37f), (27.4f, 29.8f, 28.7f, 37f), (19.0f, 29.8f, 27.8f, 28.9f) };
		B( "markgold" ); foreach ( var (a, b, c, d) in run ) Tp( PLAIN, a, b, c, d, F + .0025f ); B( "mark" ); foreach ( var (a, b, c, d) in run ) Tp( FABRIC, a + .06f, b - .06f, c + .06f, d - .06f, F + .005f );
		foreach ( var (x, y, r, p) in new[] { (23f, 13.0f, 9f, 1.2f), (24.4f, 21.2f, 10f, 1.1f), (23.1f, 36.9f, 9f, 1.1f), (24.4f, 29.6f, 10f, 1.0f) } ) LampAt( OX + x, OY + y, F + 3.2f, r, p );
	foreach ( var (x, y) in new[] { (17.6f, 21.4f), (31.2f, 21.4f), (17.6f, 34f), (31.2f, 34f) } ) LampAt( OX + x, OY + y, F + 4f, 12.5f, 1.35f );
	K( "stand_meridian_host", 22.3f, 21.3f, F, 270 ); K( "window_meridian_watch", 11.2f, 30.4f, F + 1.05f, 90 ); Dado( "Hall", 11.2f, 37.6f, 9.5f, 39.85f, "burgundy", ('S', 20.5f, 25.5f), ('S', 29.4f, 33.6f), ('N', 13.1f, 34.35f) );
	bld = "Glass"; B( "glass" ); Quad( GLASS, P( 11.09f, 32.2f, F + 1.05f ), P( 11.09f, 28.6f, F + 1.05f ), P( 11.09f, 28.6f, F + 2.45f ), P( 11.09f, 32.2f, F + 2.45f ) );
	foreach ( var (y, s) in new[] { (11.1f, "GENTLEMEN"), (18.6f, "LADIES") } ) Text( s, P( 11.235f, y, F + 3.20f ), V3( 1, 0, 0 ), .11f, goldInk, "Georgia" ); Text( "STAFF ONLY", P( 14.1f, 9.535f, F + 3.20f ), V3( 0, 1, 0 ), .10f, goldInk, "Georgia" ); Text( "EXIT", P( 37.565f, 17.6f, F + 3.1f ), V3( -1, 0, 0 ), .14f, new Color( .45f, 1f, .6f ) );
	K( "plant_palm", 12.1f, 39f, F, 0 ); K( "plant_palm", 36.7f, 39f, F, 60 ); K( "plant_palm", 36.7f, 10.5f, F, 20 ); K( "plant_fig", 12.0f, 20.2f, F, 0 ); foreach ( var (x, y) in new[] { (12.4f, 26.6f), (36.9f, 20.6f) } ) K( "bin_meridian_gold", x < 20 ? 11.5f : 37.3f, x < 20 ? 27.4f : 19.0f, F, 0 ); 
	bld = "High room"; foreach ( float y in new[] { 2f, 3.6f } ) { K( "bar_counter_fluted", 19f, y, F, 90, "green" ); K( "bar_back_lit", 17.2f, y, F, 90, "green" ); } foreach ( float y in new[] { 1.8f, 2.8f, 3.8f } ) K( "stool_bar_barrel", 19.95f, y, F, 270, "oxblood" ); LampAt( OX + 27.6f, OY + 4.8f, F + 3.3f, 13, 1.35f );
	foreach ( var (x, y, r) in new[] { (36.6f, 8.1f, 215f), (28f, 1.2f, 90f) } ) K( "armchair_wing", x, y, F, r + 90, "green" ); K( "wallpanel_meridian_low_one", 31.0f, .4f, F + 1.16f, 180 ); K( "sofa_club", 32.4f, .95f, F, 180, "black" ); K( "table_side_tripod", 33.75f, .8f, F, 0 ); K( "ceiling_meridian_high", 27.4f, 4.85f, CG, 0, null, false ); K( "wallpanel_meridian_low_one", 37.6f, 4.85f, F + 1.16f, 270 ); K( "wallpanel_meridian_low_one", 27.6f, 9.3f, F + 1.16f, 0 ); K( "wallpanel_meridian_low_one", 24.5f, .4f, F + 1.16f, 180 ); Dado( "High room", 17.2f, 37.6f, .4f, 9.3f, "emerald", ('W', 1.1f, 4.5f) ); foreach ( var (x, y, nx, ny) in new[] { (22f, .42f, 0f, 1f), (27.6f, .42f, 0f, 1f), (35.4f, .42f, 0f, 1f), (22f, 9.28f, 0f, -1f), (24.8f, 9.28f, 0f, -1f) } ) WallLight( "light_wall_half", P( x, y, F + 2.2f ), V3( nx, ny, 0 ), "bronze" ); K( "plant_fig", 36.9f, 1.1f, F, 0 );
}
cancellationToken.ThrowIfCancellationRequested();

// ---------------------------------------------------------------- back of house
{
	bld = "Back rooms"; K( "door_vault", 4.5f, 37f, F, 90 ); K( "table_meeting", 7.9f, 35.7f, F, 0 ); foreach ( float x in new[] { 7.3f, 8.5f } ) K( "chair_office_task", x, 36.85f, F, 0, x > 8 ? "grey" : null ); K( "cabinet_steel_doors", 10.98f, 37.9f, F, 270 ); K( "cabinet_steel_doors", 10.98f, 36.9f, F, 270, "green" ); K( "cabinet_file_lateral", 6.0f, 33.22f, F, 180 );
	foreach ( float y in new[] { 34.3f, 35.75f, 38.7f } ) K( "boxes_deposit", .42f, y, F, 90 ); K( "trolley_platform", 2.6f, 34.4f, F, 80, "grey" ); Troffer( OX + 2.4f, OY + 36.6f, CB, false ); Troffer( OX + 7.8f, OY + 36f, CB, false ); Troffer( OX + 9.6f, OY + 42f, CB, false ); Troffer( OX + 3.2f, OY + 41.6f, CB, false ); LampAt( OX + 7.4f, OY + 39.2f, CB - .6f, 10, 1.4f );
	K( "wall_monitors", 5.5f, 32.99f, F + 1.15f, 0 ); K( "desk_open_modern", 4.7f, 31.6f, F, 0, "dark" ); K( "desk_open_modern", 7.0f, 31.6f, F, 0, "dark" ); foreach ( float x in new[] { 4.7f, 7f } ) { K( "chair_office_manager", x, 30.7f, F, 180 ); K( "monitor_screen", x + .3f, 31.75f, F + .74f, 0, "on" ); K( "keyboard_desk", x + .3f, 31.45f, F + .74f, 0 ); } K( "locker_row_two", 7.2f, 27.21f, F, 180 ); Troffer( OX + 6.6f, OY + 30f, CB, true, 7, .9f );
	K( "locker_row", 4.7f, 26.99f, F, 0 ); K( "locker_row", 6.25f, 26.99f, F, 0, "red" ); K( "bench_changing", 5.5f, 25.6f, F, 0 ); K( "table_restaurant_long", 8.6f, 22.6f, F, 90 ); foreach ( var (x, y, r, id) in new[] { (7.8f, 22.2f, 90f, "chair_stack_ply"), (7.8f, 23f, 90f, "chair_stack_shell"), (9.4f, 22.2f, 270f, "chair_stack_ply"), (9.4f, 23f, 270f, "chair_stack_ply") } ) K( id, x, y, F, r ); K( "fridge_tall", 10.6f, 25.2f, F, 270, "steel" ); K( "table_prep_steel", 10.55f, 24.0f, F, 270 ).WorldScale = new Vector3( .6f, .9f, 1 );
	void Toilets( float y0, float y1, bool north, string v )
	{
		float w = north ? y1 : y0, yaw = north ? 0 : 180; for ( int i = 0; i < 3; i++ ) { float x = 3.27f + i * 1.25f; K( "toilet_close", x, w, F, yaw ); K( "cubicle_toilet", x, w, F, yaw, v ); } foreach ( float x in new[] { 8.2f, 9.3f } ) { K( "basin_cabinet", x, w, F, yaw, "navy" ); K( "mirror_arch", x, w, F + .05f, yaw ); } K( "bin_square", 10.6f, north ? w - .4f : w + .4f, F, yaw ); Troffer( OX + 6.5f, OY + (y0 + y1) / 2, CB, false );
	}
	Toilets( 9.5f, 14.7f, true, "navy" ); Toilets( 14.9f, 20f, false, "green" ); LampAt( OX + 6.8f, OY + 16.6f, CB - .5f, 10.5f, 1.15f ); foreach ( float y in new[] { 13f, 20f, 27f, 31.6f } ) K( "light_tube", 1.4f, y, CB, 90, null, false ); Troffer( OX + 6.8f, OY + 23.4f, CB, false );
	K( "pallet_timber", 9.6f, 2.9f, F, 90 ); K( "crate_packing", 9.6f, 2.8f, F + .15f, 85 ); K( "crate_slatted", 9.55f, 2.75f, F + .85f, 70 ); K( "sack_truck", 10.5f, 7.6f, F, 270 ); K( "rack_workshop", .42f, 7.6f, F, 90 ); K( "rack_workshop", .42f, 6.0f, F, 90, "grey" ); foreach ( var (y, id, v) in new[] { (1.4f, "shelf_shop_bottles", "black"), (2.5f, "shelf_shop_bulk", "grey"), (3.6f, "shelf_shop_bottles", "foam") } ) K( id, 16.98f, y, F, 270, v ); K( "fridge_tall", 11.6f, 1.0f, F, 90, "steel" ); K( "fridge_tall", 11.6f, 1.8f, F, 90, "white" ); K( "table_prep_steel", 14.1f, 2.6f, F, 0 ); K( "drum_plastic", 11.7f, 3.0f, F, 0 );
	foreach ( var (x, y, z) in new[] { (3.4f, 4.8f, F + 4f), (8f, 4.8f, F + 4f), (14f, 5f, CB) } ) K( "light_tube", x, y, z, 0, null, false ); LampAt( OX + 9.6f, OY + 5f, F + 2.9f, 10, 1.2f ); K( "extinguisher_wall", 6.4f, 9.29f, F, 0 ); K( "extinguisher_wall", 37.59f, 19.2f, F, 270 ); K( "extinguisher_wall", 23.61f, 48.6f, F2, 90 ); K( "door_roller_up", 3.4f, .4f, F, 180 );
	bld = "Function hall"; B( "linen" ); foreach ( float x in new[] { 7.6f, 15.2f, 28.6f, 33f } ) Bx( PAINT, x - .2f, x + .2f, 40.15f, 55.6f, C2 - .35f, C2 ); foreach ( var (x, y) in new[] { (4f, 47.9f), (11.4f, 47.9f), (18f, 43.8f), (25.6f, 47f), (30.8f, 47.9f), (35.3f, 47.9f) } ) K( "light_flush_drum", x, y, C2, 0, null, false ); LampAt( OX + 9.8f, OY + 47.6f, C2 - .8f, 14, 1.3f ); LampAt( OX + 30f, OY + 47.2f, C2 - .8f, 12.5f, 1.2f ); K( "light_wall_ship", 21.8f, 55.59f, F2 + 1.2f, 0, null, false ); K( "light_wall_ship", 21.8f, 55.59f, R1 + 2f, 0, null, false ); LampAt( OX + 21.8f, OY + 54.4f, F2 - .2f, 7, 1f );
}

// ---------------------------------------------------------------- forecourt: valet loop, car park, planting
{
	bld = "Forecourt"; B( "asph" ); Lay( ASPH, -43.8f, 0, 29.7f, 56.4f, GR ); Lay( ASPH, -1.5f, 0, -24.4f, 29.7f, GR );
	B( "walk" ); Bx( WALK, -2.2f, 0, 40.4f, 52.4f, 42.8f, 43.19f ); B( "kerb" ); Bx( WALK, -2.36f, -2.2f, 40.24f, 52.56f, 42.8f, 43.19f ); Bx( WALK, -2.2f, 0, 40.24f, 40.4f, 42.8f, 43.19f ); Bx( WALK, -2.2f, 0, 52.4f, 52.56f, 42.8f, 43.19f ); B( "burgdeep" ); Tp( FABRIC, -2.1f, -.02f, 46.7f, 49.3f, 43.196f );
	// island inside the loop: kerb, planting bed; it also carries the canopy's two columns
	B( "kerb" ); Bx( WALK, -16f, -8.4f, 39.2f, 39.38f, 42.8f, 43.24f ); Bx( WALK, -16f, -8.4f, 51.4f, 51.58f, 42.8f, 43.24f ); Bx( WALK, -16f, -15.82f, 39.38f, 51.4f, 42.8f, 43.24f ); Bx( WALK, -8.58f, -8.4f, 39.38f, 51.4f, 42.8f, 43.24f ); B( "walk" ); Tp( WALK, -9.9f, -8.58f, 39.38f, 51.4f, 43.2f ); B( "base" ); Tp( DIRT, -15.82f, -9.9f, 39.38f, 51.4f, 43.2f );
	foreach ( float x in new[] { -15.25f, -10.5f } ) foreach ( float y in new[] { 42.1f, 45.4f, 48.7f } ) Put( "beech_hedge_40x128", P( x, y, 43.12f ), 0, root, .85f, null, false ); foreach ( float y in new[] { 39.95f, 50.85f } ) Put( "beech_hedge_40x128", P( -12.87f, y, 43.12f ), 90, root, .95f, null, false );
	K( "planter_bowl", -12.87f, 45.4f, 43.2f, 0 ); Put( "beech_bush_regular_small", P( -12.87f, 45.4f, 43.62f ), 0, root, .8f, null, false ); foreach ( var (x, y) in new[] { (-14.0f, 42.0f), (-11.8f, 43.1f), (-13.9f, 47.4f), (-11.7f, 48.9f) } ) Put( "beech_bush_regular_small", P( x, y, 43.18f ), x * 90, root, .75f, null, false ); foreach ( var (x, y, k) in new[] { (-12.6f, 41.7f, "summer_flowers_01"), (-14.0f, 44.4f, "summer_flowers_02"), (-11.6f, 45.6f, "summer_flowers_03"), (-12.9f, 48.6f, "summer_flowers_01"), (-14.1f, 49.4f, "summer_flowers_03") } ) Put( k, P( x, y, 43.2f ), x * 40, root, 1, null, false );
	B( "lane" ); void Ln( float x0, float x1, float y0, float y1 ) => Tp( PLAIN, x0, x1, y0, y1, GR + .008f ); foreach ( var (y0, y1) in new[] { (51f, 55.9f), (40.2f, 45f), (30f, 34.8f) } ) for ( int i = 0; i <= 6; i++ ) { float x = -42.9f + i * 2.7f; Ln( x - .05f, x + .05f, y0, y1 ); } void Arrow( float x, float y, float dx, float dy ) { var d = V3( dx, dy, 0 ); var s = V3( -dy, dx, 0 ); var c = P( x, y, GR + .008f ); Quad( PLAIN, c - d * 1.1f - s * .08f, c + d * .3f - s * .08f, c + d * .3f + s * .08f, c - d * 1.1f + s * .08f ); Face( PLAIN, new[] { c + d * .3f - s * .32f, c + d * 1.1f, c + d * .3f + s * .32f } ); } Arrow( -18.2f, 46, 0, -1 ); Arrow( -12.3f, 34, 1, 0 ); Arrow( -5.6f, 37.4f, 0, 1 ); Arrow( -12.3f, 53.8f, -1, 0 );
	foreach ( var (x, y, id, yaw, c) in new[] { (-41.55f, 53.4f, "vista_car", 90f, new Color( .10f, .10f, .12f )), (-33.45f, 53.5f, "vista_car", -90f, new Color( .42f, .06f, .07f )), (-36.15f, 42.6f, "vista_pickup", 90f, new Color( .60f, .60f, .58f )), (-30.75f, 32.3f, "vista_car", 90f, new Color( .12f, .20f, .30f )) } ) { Put( id, P( x, y, id == "vista_pickup" ? GR - .03f : GR + .01f ), yaw, root, 1, null, false, c ); var g = new GameObject( true, "Car collision" ); g.Parent = root; g.WorldPosition = P( x, y, 43.8f ) * U; g.Tags.Add( "world" ); var bc = g.Components.Create<BoxCollider>(); bc.Scale = new Vector3( 1.7f, 4.7f, 1.35f ) * U; bc.Static = true; }
	void LowWall( float x0, float x1, float y0, float y1 ) { B( "darkstone" ); Bx( TERRAZZO, x0, x1, y0, y1, 42.7f, 43.9f ); B( "ivory" ); Bx( PLASTER, x0 - .04f, x1 + .04f, y0 - .04f, y1 + .04f, 43.9f, 44f ); } LowWall( -43.85f, -24.3f, 56.1f, 56.4f ); LowWall( -16.3f, -.4f, 56.1f, 56.4f ); LowWall( -43.85f, -43.55f, 29.7f, 56.06f ); foreach ( float x in new[] { -24.6f, -16.0f } ) { B( "ivory" ); Bx( PLASTER, x - .3f, x + .3f, 55.95f, 56.55f, 42.7f, 45f ); K( "light_pier", x, 56.25f, 45f, 0, "bronze" ); }
	Text( "CASINO PARKING", P( -28f, 56.415f, 43.72f ), V3( 0, 1, 0 ), .2f, goldInk, "Georgia" ); foreach ( var (x, y) in new[] { (-24.6f, 42.6f), (-43f, 48.2f) } ) K( "light_post_twin", x, y, GR, 90 );
	K( "lectern_timber", -.7f, 51.2f, 43.19f, 270 ); foreach ( float y in new[] { 45.2f, 50.3f } ) { K( "pot_tall", -.6f, y, 43.19f, 0 ); Put( "beech_bush_regular_small", P( -.6f, y, 43.85f ), y * 30, root, .5f, null, false ); } K( "bench_timber_block", -.6f, 42.2f, 43.19f, 270, "dark" ); RailM( -1.62f, 29.9f, -.05f, 29.9f, GR, "fence_steel_bay", 2 );
}
// ---------------------------------------------------------------- yard: loading, staff cars, the free fenced plot
{
	bld = "Yard"; B( "asph" ); Lay( ASPH, 0, 24, -24.4f, 0, GR ); Tp( ASPH, 24, 38.35f, -1.9f, 0, GR ); B( "base" ); Lay( GRAVEL, 24, 38.35f, -24.4f, -1.9f, GR );
	void YWall( float x0, float x1, float y0, float y1 ) { B( "brickbuff" ); Bx( BRICK_C, x0, x1, y0, y1, 42.7f, 45.3f ); B( "greystone" ); Bx( PLASTER, x0 - .05f, x1 + .05f, y0 - .05f, y1 + .05f, 45.3f, 45.42f ); } YWall( -1.5f, 15.6f, -24.4f, -24.1f ); YWall( 23.9f, 38.05f, -24.4f, -24.1f ); YWall( 38.05f, 38.35f, -24.4f, 0 ); foreach ( float x in new[] { 15.9f, 23.6f } ) { B( "greystone" ); Bx( PLASTER, x - .3f, x + .3f, -24.55f, -23.95f, 42.7f, 45.7f ); }
	K( "gate_yard_leaf", 16.25f, -23.9f, GR, 84 ); K( "gate_yard_leaf", 23.25f, -23.9f, GR, 96 );
	// the plot: 13.8 x 22 m of level gravel, fence with an opening of 4 m to the yard
	RailM( 24, -24f, 24, -12f, GR, "fence_steel_bay", 2 ); RailM( 24, -8f, 24, -2f, GR, "fence_steel_bay", 2 ); RailM( 24, -2f, 38, -2f, GR, "fence_steel_bay", 2 );
	B( "lane" ); for ( int i = 0; i <= 3; i++ ) Tp( PLAIN, 11.95f + i * 2.7f, 12.05f + i * 2.7f, -6.4f, -1.4f, GR + .008f ); Put( "metalwheelybin02", P( 6.8f, -.7f, GR ), 0, root ); Put( "metalwheelybin04", P( 10.6f, -.7f, GR ), 0, root ); K( "pallet_wood", .4f, -8f, GR, 80 ); K( "pallet_stack", .3f, -9.7f, GR, 90 ); Put( SECL, P( 9.8f, 0, F + 3.6f ), 180, root );
	K( "canopy_dock_steel", 3.4f, 0, F + 3.2f, 0 ); Text( "DELIVERIES", P( 3.4f, -1.642f, F + 3.26f ), V3( 0, -1, 0 ), .10f, ivoryInk ); foreach ( float x in new[] { 1.0f, 5.8f } ) K( "bollard_guard", x, -.4f, GR, 0 ); B( "conc" ); Face( CONCR, new[] { P( 1.2f, -1.4f, GR ), P( 5.6f, -1.4f, GR ), P( 5.6f, 0, F ), P( 1.2f, 0, F ) } ); foreach ( var (x, k) in new[] { (1.2f, -1), (5.6f, 1) } ) { var t = new[] { P( x, -1.4f, GR ), P( x, 0, F ), P( x, 0, GR ) }; Face( CONCR, k < 0 ? t : t.Reverse().ToArray() ); }
	bld = "Forecourt"; B( "walk" ); Tp( WALK, 38, 38.5f, 0, 56.5f, 43.152f ); Tp( WALK, 0, 38, 56, 56.5f, 43.152f );
}

// ---------------------------------------------------------------- places for the add-on: a root of their own, empty objects
var placeRoot = Root( "Casino Places" ); placeRoot.Tags.Remove( "world" ); var sheet = new System.Text.StringBuilder(); var inv = System.Globalization.CultureInfo.InvariantCulture;
foreach ( var p in places )
{
	var g = new GameObject( true, $"addon_{p.kind}_{p.no:00}" ); g.Parent = placeRoot; g.WorldPosition = p.at * U; g.WorldRotation = Rotation.FromYaw( p.yaw ); g.WorldScale = 1; g.Tags.Add( "addon_place" ); g.Tags.Add( p.kind ); g.NetworkMode = NetworkMode.Never;
	var i = g.WorldPosition; sheet.Append( string.Join( "\t", g.Name, p.kind, p.at.x.ToString( "0.000", inv ), p.at.y.ToString( "0.000", inv ), p.at.z.ToString( "0.000", inv ), i.x.ToString( "0.0", inv ), i.y.ToString( "0.0", inv ), i.z.ToString( "0.0", inv ), p.yaw.ToString( "0", inv ), p.high.ToString( "0.00", inv ), p.lamp ) + "\n" );
}
System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/places_casino.tsv" ), sheet.ToString() );

var counts = new Dictionary<string, int>(); var parents = new Dictionary<string, GameObject>();
foreach ( var (key, list) in buckets )
{
	cancellationToken.ThrowIfCancellationRequested(); var part = key.Split( '|' ); var s = styles[part[1]]; counts[part[0]] = counts.GetValueOrDefault( part[0] ) + list.Count; if ( !parents.TryGetValue( part[0], out var pg ) ) { pg = parents[part[0]] = new GameObject( true, part[0] ); pg.Parent = root; }
	for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).ToList(); Flush( part[1], pg, s.solid, s.smooth, s.c, part[1] is not ("mergold" or "merlit" or "merglow" or "glass" or "emit" or "bulb" or "neon" or "joint" or "paint" or "room" or "roomlit" or "drape" or "blind") ); }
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
string fitted = FitAll( "Casino" );
return new { fitted, faceTotal, counts, texts, doorCount, lampCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };

