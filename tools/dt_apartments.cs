// Downtown residential quarter (blocks C1R4, C2R4), parking garage and construction site (C3R4).
// Every building is drawn in its own frame: street front on y = 0 facing -y, x to the right seen from the street, then turned into place by Site().
// `only` rebuilds a single part while working; leave it empty for a full build.
const string only = "";
const string S = "models/sbox/", MS = "materials/sbox/";
const string BRICK_D = "wall_brick_d", BRICK_E = "wall_brick_e", BRICK_B = "wall_brick_b", BRICK_N = "wall_brick_new", BRICK_P = "wall_brick_paint_02", STONE = MS + "wall/block_c.vmat", CMU = MS + "wall/block_a2.vmat", WALK = "conc_pol_pnt_01", PLAIN = "floor_painted_asphalt", METAL = "metal_painted_c",
	PLASTER = MS + "wall/concrete_painted_a.vmat", SMOOTH = MS + "ceiling/ceiling_plaster_01.vmat", GLASS = MS + "glass/glass_a.vmat", FROST = "glass_opaque_a", BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", CONCR = "concrete_pol_01", ROUGH = MS + "wall/concrete_rough_a.vmat",
	WOOD = MS + "trimsheets/wood/wood_trim_polished.vmat", BOARDS = "woodenflooringc", OLDBOARDS = "woodenflooringa", HERRING = "woodfloorherringbonea", CHECK = MS + "floor/tile_b.vmat", WHITETILE = "floortilec", WALLTILE = MS + "wall/tile_a.vmat", EMIT = MS + "fx/light_100.vmat", GRAVEL = "floor_gravel_a", DIRT = "floor_dirt_a", GRASS = "floor_grass_a",
	PAPER1 = "wallpaperpatterna", PAPER2 = "wallpaperstripes", PAPER3 = "wallpaperpatternc", CLOTH = "plasterbark", PLY = "chipboard_a", CORR = "corrugated_roof_a", WOODA = "wood_a", RUBBER = "floor_rough_asphalt";
await Mats( BRICK_D, BRICK_E, BRICK_B, BRICK_N, BRICK_P, STONE, CMU, WALK, PLAIN, METAL, PLASTER, SMOOTH, GLASS, FROST, BITUMEN, ASPH, PAVER, CONCR, ROUGH, WOOD, BOARDS, OLDBOARDS, HERRING, CHECK, WHITETILE, WALLTILE, EMIT, GRAVEL, DIRT, GRASS, PAPER1, PAPER2, PAPER3, CLOTH, PLY, CORR, WOODA, RUBBER );
const float DH = 2.845f, HW = .711f, G = 43.17f;   // rough opening for the door kit; ground-floor level
string K( string g ) => S + g + ".vmdl";
string FRAME = K( "doors/doorframes/doorframe_single" ), FRAMEM = K( "doors/doorframes/doorframe_metal_single" ), TOILET = K( "bathroom/toilet_a/toilet_a" ), SINK = K( "bathroom/sink/sink_01" ), TUB = K( "bathroom/bathtub/bathtub_02" ), SOFA = K( "home/sofa/sofa" ), SOFA2 = K( "home/upholstered_sofa/upholstered_sofa" ), ARM = K( "home/upholstered_armchair/upholstered_armchair" ),
	TV = K( "home/tv/tv" ), RTABLE = K( "home/wooden_table_01/wooden_table_01" ), TABLE = K( "home/wooden_table_02/wooden_table_02" ), CHAIR = K( "home/wooden_chair/wooden_chair_a" ), BENT = K( "home/bentwood_chair/bentwood_chair" ), BED1 = K( "home/metal_bed_frame_01/metal_bed_frame_01" ), MATT = K( "home/single_mattress/single_mattress" ), RAD = K( "home/radiator/radiator" ),
	PIC1 = K( "home/picture_frame_01/picture_frame_01" ), PIC2 = K( "home/picture_frame_02/picture_frame_02" ), DLAMP = K( "office/desk_lamp/desk_lamp" ), OCHAIR = K( "office/office_chair/office_chair" ), MON = K( "office/computer_monitor_01/computer_monitor_01" ), KEYB = K( "office/computer_keyboard/computer_keyboard" ), REG = K( "shop/cash_register/cash_register" ), BASKET = K( "shop/shopping_basket/shopping_basket" ),
	BENCH = K( "park/timber_park_bench/timber_park_bench" ), PBIN = K( "park/park_bin/park_bin" ), WHEELIE = K( "street/wheelie_bin/wheelie_bin" ), BAG1 = K( "street/binbags/binbag_pile_a1" ), BAG2 = K( "street/binbags/binbag_pile_a2" ), ACW = K( "industrial/aircon_unit_wall/aircon_unit_medium_wall" ), SEC = K( "street/security_light/security_light" ), CCTV = K( "street/cctv/cctv" ), FEX = K( "industrial/fire_extinguisher/fire_extinguisher" ), STRIP = K( "industrial/industrial_strip_light/industrial_strip_light" ),
	ROUNDA = K( "playground/roundabout/roundabout" ), SAND = K( "playground/sandpit/sandpit" ), PLANK = K( "playground/seesaw_plank/seesaw_plank" ), PSUP = K( "playground/seesaw_support/seesaw_support" ), SPRING = K( "playground/spring_rider/spring_rider" ), JERSEY = K( "street/concrete_barrier/concrete_barrier" ), CONE = K( "street/traffic_cone/traffic_cone" ), MIXER = K( "construction/cement_mixer/cement_mixer" ), PALLET = K( "warehouse/wooden_pallet/pallet" ), LINK = K( "street/chain_link_fence_panel_01/chain_link_fence_panel_01" ),
	NOENTRY = K( "street/street_signs/sign_no_entry" ), FIVE = K( "street/street_signs/sign_speed_5" ), CART = K( "warehouse/cardboard_carton_01/cardboard_carton_01" ), V1 = K( "industrial/roof_vents/roof_vent_1" ), V2 = K( "industrial/roof_vents/roof_vent_2" ), V4 = K( "industrial/roof_vents/roof_vent_4" ), DIRTP = K( "street/dirt_pile/dirt_pile_01" ), LOCKERS = K( "industrial/lockers/locker_group_01" );
await Models( string.Join( ' ', FRAME, FRAMEM, RAD, MON, KEYB, BASKET, WHEELIE, BAG1, BAG2, ACW, SEC, CCTV, FEX, STRIP, JERSEY, CONE, MIXER, PALLET, LINK, NOENTRY, FIVE, CART, V1, V2, V4, DIRTP, LOCKERS, K( "home/clock_01/clock_01" ) )
	+ " washingmachine microwave toaster wall_letter_box_body modern_shelving_wall_a1 modern_shelving_wall_b1 bike_rack bench_table_01 vista_car vista_van vista_pickup vista_truck wooden_door_01a wooden_door_01b wooden_door_01c wooden_door_01d metaldoor03a metaldoor04a metal_wheely_bin metalwheelybin02 step_ladder_02 paint_can aircon aircon_unit_large_64x64_a electricalmeter satellite_dish2 beech_hedge_40x64 beech_hedge_40x128 beech_bush_regular_small summer_flowers_01 summer_flowers_02 oak_tree_3 models/ironvale_kit/oak_tree_plaza_round.vmdl models/ironvale_kit/oak_tree_plaza_spread.vmdl models/ironvale_kit/oak_tree_plaza_young.vmdl ticket_machine parking_barrier plywood_stack pipe_stack square_metal_stack sheet_stack bulkbaga2 skip toolchest constructionzonesign dangersign01 office_desk book_01 fire_exit_light trench_cover" );
repeat[ASPH] = 4; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.2f; repeat[CHECK] = 2.6f; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[WALLTILE] = 2.4f; repeat[CLOTH] = 1.1f; repeat[PLY] = 2.4f; repeat[GRASS] = 3.6f; repeat[BRICK_N] = 2.5f; repeat[ROUGH] = 3.2f; repeat[RUBBER] = 3; repeat[HERRING] = 2.2f;
GameObject root = only == "" ? Root( "Downtown Apartments" ) : scene.Children.FirstOrDefault( g => g.Name == "Downtown Apartments" ) ?? Root( "Downtown Apartments" );

// ---------- grouped geometry: "part|style" inside the current building ----------
var styles = new Dictionary<string, (Color c, float smooth, bool solid)>();
void St( string k, float r, float g, float b, float smooth = 0, bool solid = true ) => styles[k] = (new Color( r, g, b ), smooth, solid);
St( "base", 1, 1, 1 ); St( "soot", .55f, .5f, .47f ); St( "red", .92f, .80f, .74f ); St( "brown", .60f, .47f, .40f ); St( "buff", .80f, .66f, .47f ); St( "cream", .80f, .76f, .66f ); St( "white", .86f, .85f, .82f ); St( "render", .88f, .84f, .74f ); St( "stone", .80f, .75f, .66f ); St( "greystone", .62f, .61f, .58f ); St( "lime", .95f, .92f, .86f ); St( "conc", .72f, .71f, .68f ); St( "darkconc", .50f, .50f, .49f );
St( "green", .06f, .13f, .10f ); St( "black", .045f, .045f, .05f ); St( "bronze", .16f, .12f, .09f ); St( "alu", .80f, .81f, .83f ); St( "oxide", .30f, .07f, .045f ); St( "blue", .07f, .14f, .24f ); St( "yellow", .85f, .55f, .06f ); St( "teal", .10f, .30f, .32f ); St( "brownstone", .42f, .27f, .20f );
St( "wall", 1.22f, 1.15f, 1.03f ); St( "hall", 1.02f, 1f, .85f ); St( "sage", .62f, .70f, .62f ); St( "sky", .66f, .74f, .80f ); St( "ochre", .86f, .72f, .48f ); St( "paper1", 1, 1, 1 ); St( "paper2", 1, 1, 1 ); St( "paper3", 1, 1, 1 ); St( "ceil", 1.18f, 1.15f, 1.08f ); St( "trim", 1.2f, 1.16f, 1.08f ); St( "darkwood", .30f, .17f, .10f ); St( "tilew", .92f, .94f, .92f );
St( "unit", .78f, .78f, .73f ); St( "unitg", .33f, .42f, .37f ); St( "unitb", .16f, .19f, .23f ); St( "glass", 1, 1, 1 ); St( "pipe", .42f, .43f, .43f, 40 ); St( "darkpipe", .07f, .075f, .08f, 40 ); St( "tank", .42f, .30f, .22f ); St( "emit", 1, .96f, .88f, 0, false ); St( "paint", .92f, .92f, .88f, 0, false ); St( "ypaint", .85f, .60f, .08f, 0, false ); St( "bpaint", .10f, .25f, .50f, 0, false );
St( "blind", .72f, .67f, .56f, 0, false ); St( "cur0", .62f, .55f, .43f, 0, false ); St( "cur1", .38f, .16f, .14f, 0, false ); St( "cur2", .22f, .30f, .36f, 0, false ); St( "cur3", .74f, .72f, .66f, 0, false ); St( "rug0", .42f, .16f, .13f, 0, false ); St( "rug1", .28f, .33f, .36f, 0, false ); St( "bedA", .80f, .78f, .72f, 30 ); St( "bedB", .22f, .30f, .40f, 30 ); St( "orange", .85f, .28f, .04f ); St( "ply", .75f, .62f, .45f ); St( "hoard", .10f, .22f, .34f ); St( "cabin", .55f, .60f, .60f ); St( "crane", .88f, .58f, .06f ); St( "rust", .36f, .20f, .13f ); St( "lawn", .82f, .98f, .55f ); St( "rubber", .36f, .13f, .085f ); St( "rubberg", .10f, .21f, .11f );
var inMat = new Dictionary<string, string> { ["paper1"] = PAPER1, ["paper2"] = PAPER2, ["paper3"] = PAPER3, ["tilew"] = WHITETILE };
string IM( string st ) => inMat.GetValueOrDefault( st, SMOOTH );

var buckets = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>(); string part = "a"; Vector3 xo = default; float xyaw = 0, xc = 1, xs = 0; GameObject home = root; var report = new List<string>(); int doorCount = 0, lampCount = 0, texts = 0;
void B( string style ) { var k = part + "|" + style; if ( !buckets.TryGetValue( k, out var l ) ) buckets[k] = l = new(); faces = l; }
Vector3 W3( Vector3 p ) => new( xo.x + p.x * xc - p.y * xs, xo.y + p.x * xs + p.y * xc, p.z );
Vector3 D3( Vector3 v ) => new( v.x * xc - v.y * xs, v.x * xs + v.y * xc, v.z );
bool Site( string name, float x, float y, float yaw )
{
	if ( only != "" && !name.StartsWith( only ) ) return false; cancellationToken.ThrowIfCancellationRequested();
	foreach ( var g in root.Children.Where( g => g.Name == name ).ToArray() ) g.DestroyImmediate();
	home = new GameObject( true, name ); home.Parent = root; home.Tags.Add( "world" ); xo = new Vector3( x, y, 0 ); xyaw = yaw; xc = MathF.Round( MathF.Cos( yaw * MathF.PI / 180 ), 5 ); xs = MathF.Round( MathF.Sin( yaw * MathF.PI / 180 ), 5 ); buckets.Clear(); part = "a"; return true;
}
// ---- furniture from the Ironvale kit (docs/KIT_GUIDE.md): P() takes the old names and places the piece of the current flat's taste. Flat() moves on to the next taste.
var tastes = new Dictionary<string, string[]>
{
	["sofa"] = new[] { "sofa_club", "sofa_tuxedo:charcoal", "sofa_loose:slate", "sofa_club:black", "sofa_tuxedo:teal", "sofa_loose:rust", "sofa_club:oxblood", "sofa_tuxedo", "sofa_loose:denim" }, ["arm"] = new[] { "armchair_lounge:grey", "armchair_club:black", "armchair_wing:wine", "armchair_tub:navy", "armchair_lounge:rust", "armchair_club:oxblood", "armchair_wing" },
	["low"] = new[] { "table_coffee_frame", "table_coffee_plank:dark", "table_coffee_oval", "table_coffee_frame:stone", "table_coffee_plank:grey", "table_coffee_frame:brass" }, ["table"] = new[] { "table_pedestal:black", "table_modern:black", "table_pedestal", "table_modern", "table_pedestal:navy" },
	["chair"] = new[] { "chair_bentwood", "chair_upholstered:tan", "chair_spindle:walnut", "chair_upholstered:grey", "chair_bentwood:black", "chair_ladder:dark", "chair_spindle:black", "chair_upholstered:wine" }, ["pic"] = new[] { "picture_blocks", "picture_sea:evening", "picture_trio:ink", "picture_hills", "picture_blocks:mono", "picture_sea:grey", "picture_trio", "picture_blocks:cool", "picture_hills:mist" },
	["bed2"] = new[] { "bed_iron_double", "bed_upholstered_double", "bed_panel_double:dark_plain", "bed_divan_double:dark_rust", "bed_upholstered_double:dark_plain", "bed_iron_double:grey_plain", "bed_panel_double:walnut_rust" }, ["ward"] = new[] { "wardrobe_slab:walnut", "wardrobe_panel:walnut", "wardrobe_slab:grey", "wardrobe_panel:navy", "wardrobe_slab" }, ["chest"] = new[] { "dresser_legs", "dresser_tall:dark", "dresser_wide:walnut", "dresser_legs:teak", "dresser_tall" },
	["fridge"] = new[] { "fridge_tall:steel", "fridge_retro:white", "fridge_tall:black", "fridge_retro:cream", "fridge_tall" }, ["cooker"] = new[] { "cooker_enamel", "cooker_enamel:black", "cooker_enamel:cream" }, ["tub"] = new[] { "bathtub_panel", "bathtub_panel:grey", "bathtub_panel:oak" }, ["shelf"] = new[] { "bookcase_wide:dark", "bookcase_ladder:walnut", "bookcase_wide", "bookcase_low", "bookcase_ladder" },
	["tv"] = new[] { "tv_trestle:dark", "tv_lowboard", "tv_old", "tv_trestle" }, ["rug"] = new[] { "rug_kilim", "rug_border", "rug_kilim:grey", "rug_border:navy", "rug_round:warm", "rug_border:grey" }, ["dlamp"] = new[] { "lamp_table_task", "lamp_table_vase:terra", "lamp_table_column", "lamp_table_vase" }, ["desk"] = new[] { "desk_writing", "desk_frame:walnut", "desk_pedestal:dark", "desk_frame" }, ["dchair"] = new[] { "chair_office_task", "chair_upholstered:tan", "chair_office_task:grey" }, ["single"] = new[] { "bed_iron_single:black_blue", "bed_divan_single:dark_grey", "bed_panel_single:dark_sage" },
};
int flatNo = 0; void Flat() => flatNo++;
string Pick( string key ) { var a = tastes[key]; return a[(flatNo + key.Length * 3 + 3) % a.Length]; }
GameObject Kt( string any, float x, float y, float z, float turn, float fwd = 0, float side = 0, bool solid = true, float near = 24 ) { float a = turn * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return KitAny( any, W3( new Vector3( x + c * fwd - s * side, y + s * fwd + c * side, z ) ), turn + xyaw + 90, home, near, solid ); }
GameObject Kit( string id, float x, float y, float z, float turn, float scale )
{
	if ( id == SOFA || id == SOFA2 ) return Kt( Pick( "sofa" ), x, y, z, turn, .04f );
	if ( id == ARM ) return Kt( Pick( "arm" ), x, y, z, turn );
	if ( id == RTABLE ) return Kt( new[] { "table_pedestal", "table_pedestal:black", "table_pedestal:navy" }[flatNo % 3], x, y, z, turn ); if ( id == TABLE ) return Kt( Pick( "table" ), x, y, z, turn );
	if ( id == CHAIR || id == BENT ) return Kt( Pick( "chair" ), x, y, z, turn );
	if ( id == OCHAIR ) return Kt( Pick( "dchair" ), x, y, z, turn );
	if ( id == PIC1 || id == PIC2 ) return Kt( Pick( "pic" ), x, y, z - 1.6f, turn, 0, 0, false );
	if ( id == TOILET ) return Kt( "toilet_close toilet_close:dark", x, y, z, turn, -.52f );
	if ( id == SINK ) return Kt( "basin_pedestal basin_pedestal:cream", x, y, z, turn );
	if ( id == TUB ) { var g = Kt( Pick( "tub" ), x, y, z, turn - 90 ); g.WorldScale = new Vector3( scale * 1.06f, scale < .9f ? .8f : 1, 1 ); return g; }
	if ( id == DLAMP ) return Kt( Pick( "dlamp" ), x, y, z, turn, 0, 0, false );
	if ( id == BED1 ) return Kt( Pick( "single" ), x, y, z, turn );
	if ( id == REG ) return Kt( "cash_register:black", x, y, z, turn, 0, 0, false );
	if ( id == BENCH ) return Kt( "bench_park_cast bench_timber_heavy bench_park_cast:green bench_timber_block:dark", x, y, z, turn, 0, 0, true, 60 );
	if ( id == PBIN ) return Kt( "bin_square bin_hooded:black bin_basket:black", x, y, z, turn, 0, 0, true, 60 );
	return id switch
	{
		"coffeetablea" => Kt( Pick( "low" ), x, y, z, turn ), "bed_frame_01" => Kt( Pick( "bed2" ), x, y, z, turn ), "wardrobe01" => Kt( Pick( "ward" ), x, y, z, turn, -.07f ), "cabinet_a3" => Kt( Pick( "chest" ), x, y, z, turn, .06f ), "fridge" => Kt( Pick( "fridge" ), x, y, z, turn ), "old_cooker" => Kt( Pick( "cooker" ), x, y, z, turn, -.07f ),
		"modern_shelving_a6" => Kt( Pick( "shelf" ), x, y, z, turn, .18f, .925f ), "wooden_desk_01" => Kt( Pick( "desk" ), x, y, z, turn ), "office_desk" => Kt( "desk_steel_pedestal", x, y, z, turn ), "bench_table_01" => Kt( "picnic_long:dark", x, y, z, turn - 90 ), "bike_rack" => Kt( "rack_hoops:black rack_wave", x, y, z, turn ), "wheelbarrow" => Kt( "wheelbarrow_garden wheelbarrow_garden:rust", x, y, z, turn ),
		_ => null
	};
}
GameObject P( string id, float x, float y, float z, float yaw = 0, float scale = 1, bool solid = true, Color? tint = null ) => Kit( id, x, y, z, yaw, scale ) ?? Put( id, W3( new Vector3( x, y, id.StartsWith( "vista_" ) ? z - .039f : z ) ), yaw + xyaw, home, scale, null, solid, tint );
void Li( float x, float y, float z, float radius, float power = 1.2f, Color? c = null ) { Lamp( W3( new Vector3( x, y, z ) ), radius, (c ?? new Color( 1f, .90f, .74f )) * power, home ); lampCount++; }
void Text( string s, Vector3 at, Vector3 outward, float cap, Color c, string font = "Poppins", int weight = 700 )
{
	var g = new GameObject( true, "Sign " + s ); g.Parent = home; g.WorldPosition = W3( at ) * U; g.WorldRotation = Rotation.LookAt( -D3( outward ), Vector3.Up ); var t = g.Components.Create<TextRenderer>();
	var sc = t.TextScope; sc.Text = s; sc.FontName = font; sc.FontWeight = weight; sc.FontSize = 128; sc.TextColor = c; t.TextScope = sc; t.Scale = cap * U / (.7f * 128); texts++;
}
void Hinge( GameObject g, float close ) { var d = g.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = close; d.OpenAwayFromPlayer = false; d.AutoClose = false; doorCount++; }
void Leaf( string leaf, float x, float y, float z, float yaw, float open, float scale, Color? tint, float swing = 95 ) { var g = P( leaf, x, y, z, yaw + open, scale, true, tint ); g.Tags.Add( "doorleaf" ); foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; Hinge( g, open == 0 ? swing : -open ); }
// Full-height entrance door kit in a 1.42 x 2.845 opening.
void DoorAt( float x, float y, float z, float yaw, string leaf, string frame, float open, Color? tint = null, float swing = 95 ) { P( frame, x, y, z, yaw, 1, true, tint ); float r = yaw * MathF.PI / 180; Leaf( leaf, x - MathF.Sin( r ) * .607f, y + MathF.Cos( r ) * .607f, z, yaw, open, 1, tint, swing ); }
var glazedLeaves = new List<(string style, Vector3 hinge, Vector3 dir, float w, float h, float open)>();

// ---------- helpers proven in downtown.cs ----------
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
void Top( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, V3( x0, y0, z ), V3( x1, y0, z ), V3( x1, y1, z ), V3( x0, y1, z ) );
void Under( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, V3( x0, y1, z ), V3( x1, y1, z ), V3( x1, y0, z ), V3( x0, y0, z ) );
void Downpipe( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z0, float z1, string st = "pipe" )
{
	B( st ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .09f, z1 ), .05f ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .26f, z0 + .03f ), .05f ); for ( float z = z0 + 1.2f; z < z1; z += 2.4f ) { Tube( METAL, At( f, a, .09f, z ), At( f, a, .09f, z + .07f ), .062f ); OB( f, METAL, a - .08f, a + .08f, 0, .03f, z, z + .07f ); }
	OB( f, METAL, a - .17f, a + .17f, .0f, .24f, z1, z1 + .28f );
}
void Coping( Vector2[] path, float z, string st, string mat, float t = .35f, float over = .06f, bool closed = false ) { B( st ); Sweep( mat, new Vector2[] { new( -t - over, z ), new( over, z ), new( over, z + .09f ), new( -t / 2, z + .13f ), new( -t - over, z + .09f ), new( -t - over, z ) }, path, closed ); }

// ---------- lean building blocks ----------
// Box with only the named sides: F(ront) B(ack) L(eft, a0) R(ight, a1) T(op) D(own).
void OM( (Vector3 o, Vector3 u, Vector3 n) f, string m, string sides, float a0, float a1, float d0, float d1, float z0, float z1 )
{
	if ( a1 - a0 < .001f || z1 - z0 < .0005f || d1 - d0 < .0005f ) return;
	foreach ( char s in sides ) switch ( s )
		{
			case 'F': FQ( f, m, V3( a0, d1, z0 ), V3( a1, d1, z0 ), V3( a1, d1, z1 ), V3( a0, d1, z1 ) ); break; case 'B': FQ( f, m, V3( a1, d0, z0 ), V3( a0, d0, z0 ), V3( a0, d0, z1 ), V3( a1, d0, z1 ) ); break;
			case 'R': FQ( f, m, V3( a1, d1, z0 ), V3( a1, d0, z0 ), V3( a1, d0, z1 ), V3( a1, d1, z1 ) ); break; case 'L': FQ( f, m, V3( a0, d0, z0 ), V3( a0, d1, z0 ), V3( a0, d1, z1 ), V3( a0, d0, z1 ) ); break;
			case 'T': FQ( f, m, V3( a0, d1, z1 ), V3( a1, d1, z1 ), V3( a1, d0, z1 ), V3( a0, d0, z1 ) ); break; case 'D': FQ( f, m, V3( a0, d0, z0 ), V3( a1, d0, z0 ), V3( a1, d1, z0 ), V3( a0, d1, z0 ) ); break;
		}
}
void Bx( string m, float x0, float x1, float y0, float y1, float z0, float z1 ) => Box( m, V3( x0, y0, z0 ), V3( x1, y1, z1 ) );
void Tiles( Action<float, float, float, float> q, float x0, float x1, float y0, float y1, params (float x0, float x1, float y0, float y1)[] holes )
{
	var ys = holes.SelectMany( h => new[] { h.y0, h.y1 } ).Append( y0 ).Append( y1 ).Where( v => v >= y0 && v <= y1 ).Distinct().OrderBy( v => v ).ToArray();
	for ( int j = 0; j + 1 < ys.Length; j++ ) { float m = (ys[j] + ys[j + 1]) / 2, x = x0; foreach ( var h in holes.Where( h => h.y0 < m && h.y1 > m ).OrderBy( h => h.x0 ) ) { if ( h.x0 > x + .001f ) q( x, h.x0, ys[j], ys[j + 1] ); x = MathF.Max( x, h.x1 ); } if ( x < x1 - .001f ) q( x, x1, ys[j], ys[j + 1] ); }
}
int Hash( Vector3 v ) { v = W3( v ); return (int)(MathF.Abs( MathF.Sin( v.x * 12.9898f + v.y * 78.233f + v.z * 37.719f ) ) * 9973); }
// Window in an opening: 1 sash, 2 paired sash, 3 steel grid, 4 casement pair with toplight, 5 frosted, 6 wide sliding.
void Wn( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string fr, int kind, float T = .35f, bool drape = true )
{
	const float w = .06f, d1 = -.13f, d0 = -.21f; float mid = (z0 + z1) / 2, l = a0 + w, r = a1 - w; B( fr );
	OM( f, PLAIN, "FBR", a0, l, d0, d1, z0, z1 ); OM( f, PLAIN, "FBL", r, a1, d0, d1, z0, z1 ); OM( f, PLAIN, "FBD", l, r, d0, d1, z1 - w, z1 ); OM( f, PLAIN, "FBT", l, r, d0, d1 + .02f, z0, z0 + w );
	void V( float a, float h, float lo, float hi ) => OM( f, PLAIN, "FBLR", a - h, a + h, d0 + .01f, d1 - .005f, lo, hi ); void H( float z, float h ) => OM( f, PLAIN, "FBTD", l, r, d0 + .01f, d1 - .005f, z - h, z + h );
	if ( kind == 1 || kind == 2 ) H( mid, .03f ); if ( kind == 2 ) V( (a0 + a1) / 2, .04f, z0 + w, z1 - w );
	if ( kind == 3 ) { int c = Math.Max( 2, (int)MathF.Round( (a1 - a0) / .72f ) ), n = Math.Max( 2, (int)MathF.Round( (z1 - z0) / .72f ) ); for ( int i = 1; i < c; i++ ) V( l + (r - l) * i / c, i * 2 == c ? .03f : .014f, z0 + w, z1 - w ); for ( int i = 1; i < n; i++ ) H( z0 + (z1 - z0) * i / n, .014f ); }
	if ( kind == 4 ) { V( (a0 + a1) / 2, .035f, z0 + w, z1 - .5f ); H( z1 - .5f, .03f ); } if ( kind == 6 ) { V( a0 + (a1 - a0) * .5f, .04f, z0 + w, z1 - w ); }
	B( "glass" ); OM( f, kind == 5 ? FROST : GLASS, "FB", l, r, -.176f, -.17f, z0 + w, z1 - w ); B( "trim" ); OM( f, SMOOTH, "BTD", a0 - .06f, a1 + .06f, -T - .1f, -T + .001f, z0 - .03f, z0 + .005f );
	if ( !drape || kind is 3 or 5 ) return; int h7 = Hash( At( f, a0, 0, z0 ) ) % 9;
	if ( h7 < 3 ) { float[] dr = { .28f, .5f, .75f }; B( "blind" ); OM( f, PLAIN, "FB", l, r, -.262f, -.26f, z1 - (z1 - z0) * dr[h7], z1 - .02f ); }
	else if ( h7 < 7 )
	{	// a pair of curtains on a pole
		{ var q = At( f, (a0 + a1) / 2, -T - .015f, 0 ); float h = z1 + .12f - (z0 + .02f); bool full = h > 2.05f; var g = Kt( full ? "curtain_tied curtain_tied:wine curtain_tied:teal curtain_tied:white" : new[] { "curtain_pair", "curtain_pair:rust", "curtain_half:blue", "curtain_half:white" }[h7 - 3], q.x, q.y, z0 + .02f, MathF.Atan2( -f.n.y, -f.n.x ) * 180 / MathF.PI, 0, 0, false, 10 ); g.WorldScale = new Vector3( (a1 - a0 + .34f) / (full ? 2.08f : 2.04f), 1, h / (full ? 2.42f : 1.62f) ); }
		
	}
}
void SL( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string st, int head )
{
	B( st ); const string A = "FTDLR"; OM( f, PLASTER, A, a0 - .1f, a1 + .1f, -.13f, .07f, z0 - .1f, z0 );
	if ( head == 3 ) { OM( f, PLASTER, A, a0 - .06f, a1 + .06f, 0, .02f, z1, z1 + .14f ); return; }
	OM( f, PLASTER, A, a0 - .12f, a1 + .12f, 0, .035f, z1, z1 + .24f ); float c = (a0 + a1) / 2; if ( head == 1 ) OM( f, PLASTER, A, c - .09f, c + .09f, 0, .08f, z1 - .02f, z1 + .3f );
	if ( head == 2 ) { OM( f, PLASTER, A, a0 - .18f, a1 + .18f, 0, .16f, z1 + .24f, z1 + .32f ); foreach ( float a in new[] { a0 - .1f, a1 - .02f } ) OM( f, PLASTER, A, a, a + .12f, .035f, .13f, z1 + .06f, z1 + .24f ); B( st ); FQ( f, PLASTER, V3( a0 - .18f, .15f, z1 + .32f ), V3( a1 + .18f, .15f, z1 + .32f ), V3( c, .15f, z1 + .52f ) ); FQ( f, PLASTER, V3( a1 + .18f, .15f, z1 + .32f ), V3( a1 + .18f, 0, z1 + .32f ), V3( c, 0, z1 + .52f ), V3( c, .15f, z1 + .52f ) ); FQ( f, PLASTER, V3( a0 - .18f, 0, z1 + .32f ), V3( a0 - .18f, .15f, z1 + .32f ), V3( c, .15f, z1 + .52f ), V3( c, 0, z1 + .52f ) ); }
}
void Skirt( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z, params (float a0, float a1, float z0, float z1)[] ops )
{	// skirting on the inner face of an outer wall
	B( "trim" ); float a = a0; foreach ( var o in ops.Where( o => o.z0 < z + .1f && o.z1 > z + .1f ).OrderBy( o => o.a0 ) ) { OM( f, SMOOTH, "BT", a, o.a0, d - .018f, d, z, z + .12f ); a = MathF.Max( a, o.a1 ); } OM( f, SMOOTH, "BT", a, a1, d - .018f, d, z, z + .12f );
}
const float RH = .56f, RT = 2.38f;   // rough opening of an internal door: half width and height
// Partition from p to q; the outer finish faces the right-hand side of travel. Openings are (distance, half width, height).
void Pn( float x0, float y0, float x1, float y1, float z0, float z1, string so, string si, params (float s, float w, float h)[] ops )
{
	const float t = .14f; var e = new Vector2( x1 - x0, y1 - y0 ); float L = e.Length; e /= L; var f = Fr( x0 + e.y * t / 2, y0 - e.x * t / 2, e.y, -e.x ); var o4 = ops.Select( o => (o.s - o.w, o.s + o.w, z0, z0 + o.h) ).ToArray(); Wall( f, L, z0, z1, t, IM( so ), IM( si ), so, si, o4 );
	B( so ); OM( f, IM( so ), "LR", 0, L, -t, 0, z0, z1 ); B( "trim" ); float a = 0; foreach ( var o in ops.OrderBy( o => o.s ).Append( (L, 0f, 0f) ) ) { float b = o.Item1 - o.Item2 - (o.Item2 > 0 ? .06f : 0); OM( f, SMOOTH, "FT", a, b, 0, .016f, z0, z0 + .12f ); OM( f, SMOOTH, "BT", a, b, -t - .016f, -t, z0, z0 + .12f ); a = o.Item1 + o.Item2 + .06f; }
}
// Lining, architrave and (unless leaf is null) a hinged leaf in an internal opening on a partition running from (x0,y0) toward (x1,y1).
void Dr( float x0, float y0, float x1, float y1, float s, float z, string leaf = null, float open = 0, Color? tint = null, string st = "trim", float swing = 95 )
{
	const float t = .14f, c = .035f; var e = new Vector2( x1 - x0, y1 - y0 ).Normal; var f = Fr( x0 + e.y * t / 2, y0 - e.x * t / 2, e.y, -e.x ); B( st );
	OM( f, SMOOTH, "R", s - RH, s - RH + c, -t - .014f, .014f, z, z + RT - c ); OM( f, SMOOTH, "L", s + RH - c, s + RH, -t - .014f, .014f, z, z + RT - c ); OM( f, SMOOTH, "D", s - RH, s + RH, -t - .014f, .014f, z + RT - c, z + RT );
	foreach ( var (d0, d1, k) in new[] { (0f, .014f, "F"), (-t - .014f, -t, "B") } ) { OM( f, SMOOTH, k + "L", s - RH - .06f, s - RH + c, d0, d1, z, z + RT + .06f ); OM( f, SMOOTH, k + "R", s + RH - c, s + RH + .06f, d0, d1, z, z + RT + .06f ); OM( f, SMOOTH, k + "T", s - RH + c, s + RH - c, d0, d1, z + RT - c, z + RT + .06f ); }
	if ( leaf == null ) return; float yaw = MathF.Atan2( e.y, e.x ) * 180 / MathF.PI + 90; Leaf( leaf, x0 + e.x * (s - .497f), y0 + e.y * (s - .497f), z + .006f, yaw, open, .85f, tint, swing );
}
// Solid straight flight climbing along -d of the frame, with a dark nosing.
void Flight( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, int risers, float rise, float tread, string mat, string style, bool nose = true )
{
	float slope = rise / tread; for ( int i = 0; i < risers; i++ )
	{
		B( style ); float d0 = -i * tread, d1 = d0 - tread, zi = z + i * rise, zt = zi + rise; FQ( f, mat, V3( a0, d0, zi ), V3( a1, d0, zi ), V3( a1, d0, zt ), V3( a0, d0, zt ) ); if ( i == risers - 1 ) break;
		float b0 = z - d0 * slope - .17f, b1 = b0 + rise; FQ( f, mat, V3( a0, d0, zt ), V3( a1, d0, zt ), V3( a1, d1, zt ), V3( a0, d1, zt ) ); FQ( f, mat, V3( a0, d1, b1 ), V3( a1, d1, b1 ), V3( a1, d0, b0 ), V3( a0, d0, b0 ) );
		FQ( f, mat, V3( a1, d0, b0 ), V3( a1, d1, b1 ), V3( a1, d1, zt ), V3( a1, d0, zt ) ); FQ( f, mat, V3( a0, d1, b1 ), V3( a0, d0, b0 ), V3( a0, d0, zt ), V3( a0, d1, zt ) );
		if ( nose ) { B( "black" ); OM( f, METAL, "FT", a0 + .04f, a1 - .04f, d0 - .05f, d0 + .008f, zt - .025f, zt + .004f ); }
	}
}
// Dog-leg stair: landing 1.35 m deep at d = 0, flights behind it, half landings at the back. zf holds the floor levels it joins.
void Core( (Vector3 o, Vector3 u, Vector3 n) f, float W, float CD, float[] zf, string mat, string st )
{
	const float LD = 1.35f; float fw = W / 2 - .09f;
	for ( int k = 0; k + 1 < zf.Length; k++ )
	{
		float h = zf[k + 1] - zf[k]; int half = (int)MathF.Round( h / (h > 4 ? .385f : .36f) ); /* a tall ground floor gets one step less a flight, which leaves a landing of 1.25 m */ float tr = h > 4 ? .25f : .28f; float r = h / (2 * half), run = (half - 1) * tr, zl = zf[k] + half * r, b = -LD - run;
		var f1 = (At( f, 0, -LD, 0 ), f.u, f.n); var f2 = (At( f, W, b, 0 ), f.u * -1, f.n * -1); Flight( f1, 0, fw, zf[k], half, r, tr, mat, st ); Flight( f2, 0, fw, zl, half, r, tr, mat, st );
		B( st ); OM( f, mat, "FTD", 0, W, -CD, b, zl - .2f, zl - .001f ); OM( f, mat, "B", 0, W, -LD, -LD + .02f, zf[k + 1] - .3f, zf[k + 1] );
		B( "black" ); Rail( At( f, fw + .045f, -LD, zf[k] + r * .5f ), At( f, fw + .045f, b, zl - r * .5f ), 1f, .42f ); Rail( At( f, W - fw - .045f, b, zl + r * .5f ), At( f, W - fw - .045f, -LD, zf[k + 1] - r * .5f ), 1f, .42f );
	}
	Rail( At( f, .02f, -LD + .03f, zf[^1] ), At( f, fw + .05f, -LD + .03f, zf[^1] ), 1.05f, .16f );
}
// Round ceiling fitting, lit.
void CL( float x, float y, float zc, float radius = 0, float power = 1.2f, float r = .17f ) { KitAny( r > .2f ? "light_bowl_s light_bowl_s:bronze" : r < .15f ? "light_flush:white" : "light_flush:steel light_flush_drum:grey light_schoolhouse:black light_flush:bronze", W3( new Vector3( x, y, zc ) ), xyaw, home, 14, false ); if ( radius > 0 ) Li( x, y, zc - .45f, radius, power ); }
void Kitchen( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float len, float z, string st = "unit", bool upper = true )
{
	B( st ); OM( f, PLAIN, "FLR", a0, a0 + len, 0, .58f, z + .1f, z + .87f ); if ( upper ) OM( f, PLAIN, "FLRTD", a0, a0 + len, 0, .33f, z + 1.5f, z + 2.15f ); int n = (int)MathF.Round( len / .55f );
	B( "black" ); OM( f, PLAIN, "FLR", a0, a0 + len, 0, .52f, z, z + .1f ); for ( int i = 1; i < n; i++ ) { float a = a0 + len * i / n; OM( f, PLAIN, "F", a - .004f, a + .004f, .57f, .582f, z + .12f, z + .87f ); if ( upper ) OM( f, PLAIN, "F", a - .004f, a + .004f, .3f, .332f, z + 1.5f, z + 2.15f ); }
	B( "alu" ); for ( int i = 0; i < n; i++ ) { float a = a0 + len * (i + (i % 2 == 0 ? .82f : .18f)) / n; OM( f, METAL, "FLR", a - .008f, a + .008f, .58f, .605f, z + .62f, z + .78f ); }
	B( "darkwood" ); OM( f, WOOD, "FTLR", a0 - .01f, a0 + len + .01f, 0, .62f, z + .87f, z + .91f ); B( "tilew" ); OM( f, WHITETILE, "FT", a0, a0 + len, 0, .012f, z + .91f, z + 1.45f );
	float s = a0 + len * .5f; B( "alu" ); OM( f, METAL, "T", s - .42f, s + .42f, .08f, .54f, z + .90f, z + .914f ); B( "darkpipe" ); OM( f, METAL, "T", s - .36f, s + .02f, .14f, .48f, z + .90f, z + .917f ); B( "alu" ); Tube( METAL, At( f, s - .17f, .1f, z + .91f ), At( f, s - .17f, .1f, z + 1.14f ), .013f, -1, 6 ); Tube( METAL, At( f, s - .17f, .1f, z + 1.13f ), At( f, s - .17f, .3f, z + 1.11f ), .011f, -1, 6 );
}
void Rug( float x0, float x1, float y0, float y1, float z ) { bool ax = x1 - x0 >= y1 - y0; float l = MathF.Max( x1 - x0, y1 - y0 ), w = MathF.Min( x1 - x0, y1 - y0 ); var id = l > 3.6f ? Pick( "rug" ).Replace( "rug_kilim", "rug_border" ).Replace( "rug_round:warm", "rug_border" ) : Pick( "rug" ); var g = Kt( id, (x0 + x1) / 2, (y0 + y1) / 2, z, ax ? -90 : 0, 0, 0, false ); var s = g.Components.Get<ModelRenderer>().Model.Bounds.Size / U; g.WorldScale = new Vector3( Math.Clamp( l / s.x, .8f, 1.35f ), Math.Clamp( (s.x == s.y ? l : w) / s.y, .8f, 1.35f ), 1 ); }
void Letterboxes( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z, int cols, int rows )
{
	B( "alu" ); OM( f, METAL, "FTDLR", a, a + cols * .3f + .04f, 0, .16f, z, z + rows * .2f + .04f ); for ( int i = 0; i < cols; i++ ) for ( int j = 0; j < rows; j++ ) { float x = a + .03f + i * .3f, y = z + .03f + j * .2f; B( "bronze" ); OM( f, METAL, "F", x, x + .28f, .1f, .163f, y, y + .18f ); B( "black" ); OM( f, METAL, "F", x + .05f, x + .23f, .1f, .165f, y + .11f, y + .13f ); }
}
// Fire escape for players 0.81 m wide: a walkway along the wall and a stair lane outside it, both 0.97 m clear or more. Every flight goes from the start end (s = 0) to the far end;
// there you step into the walkway, go back and take the next one. The lane is open over the whole flight, so the head room is 2.1 m and more everywhere.
// zs: levels of the platforms; ground: level of the street; dir 1: flights rise towards a1, -1 towards a0; roof: level of the roof behind a last platform on top of the roof wall (0 = none), t: thickness of that wall.
const float ELAND = 1.1f, EMID = 1.16f, EOUT = 2.2f;
void FireEscape( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float[] zs, float ground, int dir, float roof = 0, float t = .45f )
{
	B( "black" ); float len = a1 - a0, run = len - 2 * ELAND; float S( float s ) => dir > 0 ? a0 + s : a1 - s; Vector3 E( float s, float d, float z ) => At( f, S( s ), d, z );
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
void Parapet( float W, float D, float R, float P, float T, string mat, string st, string cap, string capMat, params string[] skip )
{
	foreach ( var (f, l) in new[] { (Fr( 0, 0, 0, -1 ), W), (Fr( W, 0, 1, 0 ), D), (Fr( W, D, 0, 1 ), W), (Fr( 0, D, -1, 0 ), D) } ) Wall( f, l, R, P, T, mat, BRICK_B, st, "soot" ); Coping( new Vector2[] { new( 0, 0 ), new( W, 0 ), new( W, D ), new( 0, D ) }, P, cap, capMat, T, .06f, true );
}
void RoofKit( float x0, float x1, float y0, float y1, float R, int seed )
{
	var rn = new Random( seed ); float X() => x0 + (float)rn.NextDouble() * (x1 - x0); float Y() => y0 + (float)rn.NextDouble() * (y1 - y0); P( V1, X(), Y(), R ); P( V2, X(), Y(), R ); P( V4, X(), Y(), R ); P( "aircon_unit_large_64x64_a", X(), Y(), R, 90 * (seed % 4) ); if ( seed % 2 == 0 ) KitPut( "satellite_dish", W3( new Vector3( X(), Y(), R ) ), xyaw + 160, home );
}
void Bulkhead( float x0, float x1, float y0, float y1, float R, float h, string mat, string st, float doorX, string cap = "greystone" )
{	// stair head on the roof, door in its front wall
	var fs = new[] { (Fr( x0, y0, 0, -1 ), x1 - x0), (Fr( x1, y0, 1, 0 ), y1 - y0), (Fr( x1, y1, 0, 1 ), x1 - x0), (Fr( x0, y1, -1, 0 ), y1 - y0) }; for ( int i = 0; i < 4; i++ ) Wall( fs[i].Item1, fs[i].Item2, R - .02f, R + h, .2f, mat, SMOOTH, st, "hall", i == 0 ? new[] { (doorX - x0 - HW, doorX - x0 + HW, R + .02f, R + .02f + DH) } : Array.Empty<(float, float, float, float)>() );
	DoorAt( doorX, y0 + .1f, R + .02f, 90, "metaldoor04a", FRAMEM, 0, new Color( .35f, .4f, .4f ), -95 ); B( "ceil" ); Under( SMOOTH, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, R + h - .1f ); B( "base" ); Top( BITUMEN, x0, x1, y0, y1, R + h + .02f ); Coping( new Vector2[] { new( x0, y0 ), new( x1, y0 ), new( x1, y1 ), new( x0, y1 ) }, R + h, cap, PLASTER, .2f, .08f, true );
}
void End()
{
	foreach ( var (st, h0, d0, w, h, open) in glazedLeaves )
	{
		var hinge = W3( h0 ); var dir = D3( d0 ); faces = new(); var k = new GameObject( true, "Shop door" ); k.Parent = home; k.Tags.Add( "doorleaf" ); var f = (hinge.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float z = hinge.z;
		OB( f, PLAIN, 0, .1f, -.022f, .022f, z, z + h ); OB( f, PLAIN, w - .1f, w, -.022f, .022f, z, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z + h - .1f, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z, z + .26f ); OB( f, METAL, w - .075f, w - .05f, -.075f, .075f, z + .85f, z + 1.3f );
		var a = Flush( "Leaf", k, true, 0, styles[st].c ); OB( f, GLASS, .1f, w - .1f, -.004f, .004f, z + .26f, z + h - .1f ); var b = Flush( "Leaf glass", k, true ); a.Static = b.Static = false; var pa = a.GameObject.WorldPosition; var pb = b.GameObject.WorldPosition;
		k.WorldPosition = hinge * U; a.GameObject.WorldPosition = pa; b.GameObject.WorldPosition = pb; k.WorldRotation = Rotation.FromYaw( open ); Hinge( k, open == 0 ? 90 : -open );
	}
	glazedLeaves.Clear(); int before = faceTotal;
	foreach ( var (key, list) in buckets )
	{
		cancellationToken.ThrowIfCancellationRequested(); var st = key.Split( '|' )[1]; var s = styles[st];
		for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).Select( q => (q.m, q.p.Select( W3 ).ToArray(), q.uv) ).ToList(); Flush( key, home, s.solid, s.smooth, s.c, st is not ("glass" or "emit" or "paint" or "ypaint" or "bpaint" or "ceil" or "trim") ); }
	}
	report.Add( $"{home.Name}: {faceTotal - before} faces, {home.GetAllObjects( true ).Count()} objects, {home.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count()} lamps, t {clock.Elapsed.TotalSeconds:0.0}" ); buckets.Clear();
}

// ================= brick tenements: walk-ups with stoops, and corner houses with a shop below =================
void Tenement( string name, float X, float Y, float yaw, float W, float D, int n, string br, string bs, string ts, bool stoop, string shop, int head, int crown, bool bay, bool fire, string fr, string num, int fur, Color doorc )
{
	if ( !Site( name, X, Y, yaw ) ) return;
	bool side = shop != null; const float T = .35f, cy = 6.2f, CD = 5.2f, cb = cy + CD + .1f; float F0 = stoop ? 44.17f : G; var zf = new float[n + 1]; zf[0] = F0; for ( int k = 1; k <= n; k++ ) zf[k] = zf[k - 1] + (k == 1 && side ? 4.2f : 3.3f); float R = zf[n], Pz = R + .95f;
	var f0 = Fr( 0, 0, 0, -1 ); var fe = Fr( W, 0, 1, 0 ); var fn = Fr( W, D, 0, 1 ); var fw = Fr( 0, D, -1, 0 ); const float w2 = .56f; float bc = 8.2f, bw = 1.45f;
	var fc = side ? new[] { 1.75f, 4.9f, 7.6f, 10.6f, 13.9f } : bay ? new[] { 1.75f, 4.6f } : new[] { 1.75f, 4.6f, 7.0f, 9.4f }; var rc = side ? new[] { 2.6f, 6.6f, 10f, 13.6f } : new[] { 2.6f, 6.4f, 9.2f }; var sc = side ? new[] { 2.2f, 5f, 8.4f, 11.6f, 15.6f } : Array.Empty<float>();
	int wk = bay ? 1 : head == 0 ? 2 : 1; var oF = new List<(float, float, float, float)>(); var oE = oF.ToList(); var oN = oF.ToList(); var wins = new List<((Vector3, Vector3, Vector3) f, float a, float b, float z, float zt, int kind, int hd)>();
	for ( int k = 0; k < n; k++ )
	{
		float z = zf[k] + .8f, zt = z + 1.8f; if ( k > 0 || !side ) foreach ( var c in fc ) if ( k > 0 || c > 2 ) { oF.Add( (c - w2, c + w2, z, zt) ); wins.Add( (f0, c - w2, c + w2, z, zt, wk, head) ); }
		if ( bay ) oF.Add( (bc - bw, bc + bw, zf[k], zf[k] + 2.75f) );
		if ( k > 0 ) foreach ( var c in sc ) { bool b = c == 5f; float h = b ? .4f : w2, s = b ? z + .5f : z; oE.Add( (c - h, c + h, s, zt) ); wins.Add( (fe, c - h, c + h, s, zt, b ? 5 : wk, head) ); }
		foreach ( var c in rc ) if ( k > 0 || !side || c != 10f ) { float s = k == 0 && side ? z + .5f : z; oN.Add( (W - c - w2, W - c + w2, s, zt) ); wins.Add( (fn, W - c - w2, W - c + w2, s, zt, 1, 0) ); }
	}
	oF.Add( (1.75f - HW, 1.75f + HW, F0, F0 + DH) ); float sh = F0 + 3.15f; if ( side ) { oF.Add( (3.7f, W - .7f, F0, sh) ); oE.Add( (.8f, 7.2f, F0, sh) ); oN.Add( (W - 10 - HW, W - 10 + HW, F0, F0 + DH) ); oE.Add( (9f, 11.6f, F0 + 1.7f, F0 + 2.9f) ); wins.Add( (fe, 9f, 11.6f, F0 + 1.7f, F0 + 2.9f, 5, 0) ); }
	part = "x"; Wall( f0, W, 42.6f, R, T, br, SMOOTH, bs, "wall", oF.ToArray() ); Wall( fe, D, 42.6f, R, T, side ? br : BRICK_B, SMOOTH, side ? bs : "soot", "wall", oE.ToArray() ); part = "r"; Wall( fn, W, 42.6f, R, T, BRICK_B, SMOOTH, "soot", "wall", oN.ToArray() ); Wall( fw, D, 42.6f, R, T, BRICK_B, SMOOTH, "soot", "wall" );
	foreach ( var (f, a, b, z, zt, kind, hd) in wins ) { part = f == fn ? "r" : "x"; Wn( f, a, b, z, zt, fr, kind, T ); SL( f, a, b, z, zt, f == fn ? "greystone" : ts, f == fn ? 0 : hd ); }
	part = "roof"; Parapet( W, D, R, Pz, T, br, bs, ts, PLASTER );
	// street mouldings
	part = "x"; var line = side ? new Vector2[] { new( 0, 0 ), new( W, 0 ), new( W, D ) } : new Vector2[] { new( 0, 0 ), new( W, 0 ) }; B( ts );
	if ( side || crown != 1 ) Sweep( PLASTER, new Vector2[] { new( 0, zf[1] - .22f ), new( .06f, zf[1] - .19f ), new( .06f, zf[1] - .05f ), new( .14f, zf[1] + .02f ), new( .14f, zf[1] + .1f ), new( 0, zf[1] + .14f ) }, line ); Sweep( PLASTER, new Vector2[] { new( 0, zf[n - 1] + .52f ), new( .05f, zf[n - 1] + .54f ), new( .05f, zf[n - 1] + .66f ), new( 0, zf[n - 1] + .69f ) }, bay ? new Vector2[] { new( 0, 0 ), new( bc - bw - .05f, 0 ) } : line );
	var fl = side ? new[] { (f0, W), (fe, D) } : new[] { (f0, W) };
	if ( crown == 0 )
	{
		Sweep( PLASTER, new Vector2[] { new( 0, R - .62f ), new( .07f, R - .62f ), new( .07f, R - .5f ), new( .04f, R - .48f ), new( .04f, R - .1f ), new( .1f, R - .05f ), new( .1f, R ), new( .48f, R + .02f ), new( .48f, R + .14f ), new( .54f, R + .18f ), new( .62f, R + .32f ), new( .62f, R + .38f ), new( 0, R + .46f ) }, line );
		foreach ( var (f, l) in fl ) { int m = (int)(l / .74f); for ( int i = 0; i <= m; i++ ) { float a = .16f + (l - .32f) * i / m; OM( f, PLASTER, "FLR", a - .07f, a + .07f, .04f, .4f, R - .18f, R ); OM( f, PLASTER, "FDLR", a - .055f, a + .055f, .04f, .2f, R - .42f, R - .18f ); } }
	}
	else if ( crown == 1 )
	{	// corbelled brick table and a stepped gable with a date stone
		B( bs ); foreach ( var (f, l) in fl ) { for ( int i = 0; i < 3; i++ ) OM( f, br, "FDT", 0, l, 0, .05f + i * .05f, R - .2f + i * .16f, R - .04f + i * .16f ); for ( float a = .1f; a < l - .3f; a += .46f ) OM( f, br, "FDLR", a, a + .23f, 0, .1f, R - .55f, R - .2f ); }
		OB( f0, br, W / 2 - 2f, W / 2 + 2f, -T, .06f, Pz, Pz + .55f ); OB( f0, br, W / 2 - 1.2f, W / 2 + 1.2f, -T, .06f, Pz + .55f, Pz + 1.05f ); B( ts ); foreach ( var (h, z) in new[] { (2f, Pz + .55f), (1.2f, Pz + 1.05f) } ) OB( f0, PLASTER, W / 2 - h - .08f, W / 2 + h + .08f, -T - .06f, .14f, z, z + .1f ); OM( f0, PLASTER, "FTDLR", W / 2 - .7f, W / 2 + .7f, .06f, .09f, Pz + .1f, Pz + .5f ); Text( num.Split( '|' )[1], At( f0, W / 2, .1f, Pz + .3f ), f0.n, .22f, new Color( .2f, .16f, .12f ), "Georgia" );
	}
	else
	{	// dentil course under a plain projecting cornice
		Sweep( PLASTER, new Vector2[] { new( 0, R - .35f ), new( .06f, R - .33f ), new( .06f, R - .08f ), new( .32f, R - .02f ), new( .32f, R + .1f ), new( .38f, R + .16f ), new( 0, R + .24f ) }, line ); foreach ( var (f, l) in fl ) for ( float a = .08f; a < l - .15f; a += .32f ) OM( f, PLASTER, "FDLR", a, a + .16f, .05f, .17f, R - .24f, R - .08f );
	}
	// base, entrance and stoop
	string[] nm = num.Split( '|' ); B( ts ); OM( f0, PLASTER, "FTLR", .75f, 1.0f, 0, .12f, F0, F0 + DH + .1f ); OM( f0, PLASTER, "FTLR", 2.5f, 2.75f, 0, .12f, F0, F0 + DH + .1f ); OM( f0, PLASTER, "FTDLR", .68f, 2.82f, 0, .16f, F0 + DH + .02f, F0 + DH + .38f ); OM( f0, PLASTER, "FTDLR", .58f, 2.92f, 0, .3f, F0 + DH + .38f, F0 + DH + .5f ); Text( nm[0], At( f0, 1.75f, .17f, F0 + DH + .2f ), f0.n, .2f, new Color( .12f, .10f, .08f ), "Georgia" );
	DoorAt( 1.75f, T / 2, F0, 90, stoop ? "wooden_door_01a" : "wooden_door_01c", FRAME, 0, doorc ); foreach ( float a in new[] { .62f, 2.88f } ) { B( "darkpipe" ); Lathe( METAL, At( f0, a, .13f, F0 + 1.95f ), 8, (.02f, 0), (.07f, .05f), (.08f, .3f), (.02f, .4f) ); B( "emit" ); Lathe( EMIT, At( f0, a, .13f, F0 + 1.9f ), 6, (.03f, 0), (.05f, .05f) ); }
	if ( stoop )
	{
		B( ts ); OM( f0, PLASTER, "FT", 2.75f, W, 0, .06f, 42.9f, F0 - .06f ); OM( f0, PLASTER, "FT", 0, .75f, 0, .06f, 42.9f, F0 - .06f ); Flight( Fr( .8f, -2.2f, 0, -1 ), 0, 1.9f, 43.15f, 6, .17f, .28f, PLASTER, ts ); B( ts ); OB( f0, PLASTER, .8f, 2.7f, 0, .8f, 42.9f, F0 ); foreach ( float a in new[] { .55f, 2.7f } ) { OB( f0, PLASTER, a, a + .25f, 0, .85f, 42.9f, F0 + .12f ); OB( f0, PLASTER, a, a + .25f, .85f, 2.2f, 42.9f, 43.45f ); OB( f0, PLASTER, a - .04f, a + .29f, 1.9f, 2.24f, 43.45f, 43.95f ); }
		B( "black" ); foreach ( float a in new[] { .67f, 2.83f } ) { Rail( V3( a, -.05f, F0 + .1f ), V3( a, -.8f, F0 + .1f ), .85f, .16f ); Rail( V3( a, -.8f, F0 + .1f ), V3( a, -2.05f, 43.4f ), .85f, .16f ); }
		foreach ( var c in fc ) if ( c > 2 ) { B( fr ); OM( f0, PLAIN, "FTLR", c - .5f, c + .5f, .05f, .075f, 43.25f, 43.85f ); B( "glass" ); OM( f0, FROST, "F", c - .44f, c + .44f, .05f, .08f, 43.3f, 43.8f ); }
		B( "base" ); Top( PAVER, 0, W, -2.2f, 0, 43.148f ); B( "greystone" ); Bx( PLASTER, 3.1f, W - .05f, -2.2f, -2.0f, 43f, 43.33f ); B( "black" ); foreach ( var (ra, rb) in fire ? new[] { (3.15f, 8.7f), (10.1f, W - .1f) } : new[] { (3.15f, W - .1f) } ) Rail( V3( ra, -2.1f, 43.33f ), V3( rb, -2.1f, 43.33f ), .85f, .15f );   /* gap at the foot of the fire escape */ Rail( V3( W - .08f, -2.1f, 43.15f ), V3( W - .08f, -.05f, 43.15f ), 1.05f, .15f );
		B( "base" ); Bx( DIRT, 3.2f, 6.3f, -1.95f, -.9f, 43.1f, 43.2f ); P( "beech_hedge_40x64", 4.7f, -1.45f, 43.16f, 90, .8f ); P( "summer_flowers_0" + (1 + n % 2), 5.8f, -1.2f, 43.2f, 40, .8f, false ); P( WHEELIE, W - .6f, -.55f, 43.15f, 180 ); P( WHEELIE, W - 1.35f, -.55f, 43.15f, -176 );
	}
	else { B( ts ); OM( f0, PLASTER, "FTLR", 0, .75f, 0, .06f, 42.9f, F0 + .5f ); if ( side ) OM( fe, PLASTER, "FT", 7.3f, D, 0, .06f, 42.9f, F0 + .5f ); }
	if ( bay ) for ( int k = 0; k < n; k++ )
		{	// canted bay window, one storey at a time
			const float d = .85f, q = .8f; float z = zf[k], zt = z + 2.75f, z0 = k == 0 ? 42.9f : z - .55f; float x0 = bc - bw - .1f, x1 = bc + bw + .1f; var pts = new[] { new Vector2( x0, 0 ), new Vector2( x0 + q, -d ), new Vector2( x1 - q, -d ), new Vector2( x1, 0 ) };
			for ( int i = 0; i < 3; i++ ) { var e = (pts[i + 1] - pts[i]); float L = e.Length; e /= L; var f = Fr( pts[i].x, pts[i].y, e.y, -e.x ); float h = i == 1 ? .62f : .36f; var o = (L / 2 - h, L / 2 + h, z + .7f, z + 2.5f); part = "x"; Wall( f, L, z0, zt, .25f, k == 0 ? PLASTER : br, SMOOTH, k == 0 ? ts : bs, "wall", o ); Wn( f, o.Item1, o.Item2, o.Item3, o.Item4, fr, i == 1 ? 2 : 1, .25f, false ); B( "trim" ); { var (a0, a1, w0, w1) = o; OB( f, SMOOTH, a0 - .05f, a0 + .02f, -.262f, -.205f, w0 - .05f, w1 + .05f ); OB( f, SMOOTH, a1 - .02f, a1 + .05f, -.262f, -.205f, w0 - .05f, w1 + .05f ); OB( f, SMOOTH, a0 + .02f, a1 - .02f, -.262f, -.205f, w0 - .05f, w0 + .02f ); OB( f, SMOOTH, a0 + .02f, a1 - .02f, -.262f, -.205f, w1 - .02f, w1 + .05f ); } B( ts ); OM( f, PLASTER, "FTD", 0, L, 0, .05f, z + .58f, z + .7f ); OM( f, PLASTER, "FTD", 0, L, 0, .05f, z + 2.5f, z + 2.68f ); }
			B( "base" ); Face( BOARDS, new[] { V3( x0, 0, z ), V3( x0 + q, -d, z ), V3( x1 - q, -d, z ), V3( x1, 0, z ) } ); Face( BOARDS, new[] { V3( x0 + .2f, .36f, z + .001f ), V3( x0 + .2f, -.01f, z + .001f ), V3( x1 - .2f, -.01f, z + .001f ), V3( x1 - .2f, .36f, z + .001f ) } ); B( "ceil" ); Face( SMOOTH, new[] { V3( x1, .02f, zt - .02f ), V3( x1 - q, -d, zt - .02f ), V3( x0 + q, -d, zt - .02f ), V3( x0, .02f, zt - .02f ) } );
			B( "trim" ); foreach ( var (a, b) in new[] { (x0 + .09f, x0 + .2f), (x1 - .2f, x1 - .09f) } ) Bx( SMOOTH, a, b, -.02f, T + .012f, z + .002f, zt - .05f ); Bx( SMOOTH, x0 + .09f, x1 - .09f, -.02f, T + .012f, zt - .05f, zt + .02f );   // lined opening between room and bay, no raw brick
	if ( k == n - 1 ) { B( ts ); Sweep( PLASTER, new Vector2[] { new( 0, zt - .02f ), new( .12f, zt + .02f ), new( .12f, zt + .14f ), new( .2f, zt + .2f ), new( .2f, zt + .28f ), new( -.6f, zt + .5f ) }, pts ); B( "pipe" ); Face( METAL, new[] { V3( x0, 0, zt + .4f ), V3( x0 + q, -d + .3f, zt + .4f ), V3( x1 - q, -d + .3f, zt + .4f ), V3( x1, 0, zt + .4f ) } ); }
		}
	if ( fire ) { part = "fe"; FireEscape( f0, 3.2f, 8.9f, Enumerable.Range( 1, n - 1 ).Select( k => zf[k] + .62f ).ToArray(), 43.15f, -1 ); }
	Downpipe( fn, .4f, 43.05f, R - .4f ); Downpipe( f0, W - .18f, F0 - 1, R - .7f, "darkpipe" ); for ( int i = 0; i < 4; i++ ) P( "electricalmeter", W - 5f + i * .3f, D + .02f, 44.6f, 90, 1.1f );

	// ---- inside ----
	string[] boards = { BOARDS, OLDBOARDS, HERRING }; string[] tint = { "sage", "wall", "ochre", "sky", "wall" };
	for ( int k = 0; k <= n; k++ )
	{
		part = "i" + k / 3; float z = zf[k]; var hole = (.35f, 3.15f, cy + 1.35f, cy + CD); bool top = k == n; B( "base" );
		if ( k == 0 ) { Top( CHECK, .1f, 3.25f, .1f, cb, z ); Top( side ? WHITETILE : BOARDS, 3.25f, W - .1f, .1f, D - .1f, z ); Top( side ? CONCR : BOARDS, .1f, 3.25f, cb, D - .1f, z ); continue; }
		Tiles( ( a, b, c, d ) => Top( top ? BITUMEN : boards[(k + n) % 3], a, b, c, d, z ), .1f, W - .1f, .1f, D - .1f, hole ); if ( !top ) { B( "base" ); Top( CHECK, .35f, 3.18f, cy, cy + 1.35f, z + .004f ); } B( "ceil" ); Tiles( ( a, b, c, d ) => Under( SMOOTH, a, b, c, d, z - .3f ), .1f, W - .1f, .1f, D - .1f, hole );
	}
	part = "core"; Core( Fr( .35f, cy, 0, -1 ), 2.8f, CD, zf, CONCR, "conc" ); part = "roof"; Bulkhead( .05f, 3.4f, cy - .2f, cb + .1f, R, 2.95f, BRICK_B, "soot", 1.75f ); RoofKit( 4.5f, W - 2, 2, D - 2, R, n + (int)MathF.Abs( X ) );
	for ( int k = 0; k < n; k++ )
	{
		part = "i" + k / 3; float z = zf[k], c = zf[k + 1] - .02f, ce = zf[k + 1] - .3f; string s1 = tint[(k + (int)MathF.Abs( X )) % 5], s2 = tint[(k + 2 + (int)MathF.Abs( X )) % 5]; bool shopk = side && k == 0; bool fA = fur == 1 && k == 1, fB = fur == 1 && k == 2; if ( fA ) s2 = "paper1"; if ( fB ) s1 = "paper2";
		CL( 1.75f, cy + .7f, ce, 0, 1, .12f ); P( FEX, .52f, cy + .9f, z + .9f, 180, 1, false );
		if ( shopk )
		{	// party wall between the stair and the shop, back room
			Pn( 3.25f, .3f, 3.25f, cb, z, c, "wall", "hall" ); Pn( .3f, cb, 3.32f, cb, z, c, "hall", "wall" ); Pn( 3.18f, 12.2f, W - .3f, 12.2f, z, c, "wall", "wall", (3.2f, RH, RT) ); Pn( 3.25f, 12.2f, 3.25f, cb, z, c, "wall", "wall" ); Dr( 3.18f, 12.2f, W - .3f, 12.2f, 3.2f, z, "wooden_door_01d", 88 );
			Letterboxes( Fr( .35f, 4.6f, 1, 0 ), 0, z + 1.1f, 4, 3 ); CL( 1.75f, 2.4f, ce, 0, 1, .12f ); continue;
		}
		if ( k == 0 )
		{
			Pn( 3.25f, .3f, 3.25f, 14f, z, c, s2, "hall", (2.1f, RH, RT), (6.6f, RH, RT), (12.45f, RH, RT) ); Dr( 3.25f, .3f, 3.25f, 14f, 2.1f, z, "wooden_door_01c", 0, doorc ); Dr( 3.25f, .3f, 3.25f, 14f, 6.6f, z, "wooden_door_01c", 0, doorc ); Dr( 3.25f, .3f, 3.25f, 14f, 12.45f, z );
			Letterboxes( Fr( .35f, 4.6f, 1, 0 ), 0, z + 1.1f, 4, 2 ); CL( 1.75f, 2.4f, ce, 0, 1, .12f );
		}
		else
		{
			Pn( 3.25f, 6.1f, 3.25f, 14f, z, c, s2, "hall", (.75f, RH, RT), (6.65f, RH, RT) ); Dr( 3.25f, 6.1f, 3.25f, 14f, .75f, z, "wooden_door_01c", 0, doorc ); Dr( 3.25f, 6.1f, 3.25f, 14f, 6.65f, z, fA ? "wooden_door_01b" : null, 80 );
			Pn( .3f, 6.12f, 3.32f, 6.12f, z, c, s1, "hall", (1.4f, RH, RT) ); Dr( .3f, 6.12f, 3.32f, 6.12f, 1.4f, z, "wooden_door_01c", 0, doorc, "trim", -95 );
			Pn( 3.25f, .3f, 3.25f, 6.05f, z, c, s1, s1, (4.8f, .6f, 2.4f) ); Pn( .3f, 4.4f, 3.18f, 4.4f, z, c, s1, s1, (1.4f, RH, RT) ); Dr( .3f, 4.4f, 3.18f, 4.4f, 1.4f, z, fB ? "wooden_door_01b" : null, -80 ); CL( 1.75f, 2.4f, ce, 0, 1, .12f );
		}
		Pn( .3f, cb, 3.18f, cb, z, c, "hall", s2 ); Pn( 3.32f, 6.12f, W - .3f, 6.12f, z, c, s1, s2 ); Pn( W - 2.75f, 3.85f, W - 2.75f, 6.05f, z, c, "tilew", s1 ); Pn( W - 2.82f, 3.85f, W - .3f, 3.85f, z, c, s1, "tilew", (1.3f, RH, RT) ); Dr( W - 2.82f, 3.85f, W - .3f, 3.85f, 1.3f, z, fB ? "wooden_door_01b" : null, 80 );
		Pn( .3f, 14.05f, 4.97f, 14.05f, z, c, s2, s2, (3.75f, RH, RT) ); Dr( .3f, 14.05f, 4.95f, 14.05f, 3.75f, z, fA ? "wooden_door_01b" : null, 85 ); Pn( 4.9f, 14.05f, 4.9f, D - .3f, z, c, s2, s2 ); B( "base" ); Top( WHITETILE, .35f, 3.18f, cb + .07f, 13.98f, z + .004f ); Top( WHITETILE, W - 2.68f, W - .35f, 3.92f, 6.05f, z + .004f );
		foreach ( var f in new[] { f0, fn, fe, fw } ) Skirt( f, T, f == f0 || f == fn ? W - T : D - T, -T, z, (f == f0 ? oF : f == fn ? oN : f == fe ? oE : new()).ToArray() );
		var kf = Fr( W - 2.9f, 6.05f, 0, -1 ); var kr = Fr( W - (fA ? 1.25f : 1f), 6.19f, 0, 1 ); string un = k % 3 == 0 ? "unit" : k % 3 == 1 ? "unitg" : "unitb"; Kitchen( Fr( fB ? 5.7f : 4.9f, 6.05f, 0, -1 ), 0, fB ? 1.45f : W - 2.9f - 4.9f, z, un ); Kitchen( kr, 0, 3.3f, z, un );
		CL( W / 2 + 1.3f, 2.6f, ce, k == n - 2 ? 15f : 0, 1.9f ); CL( W / 2 + 1.5f, 9.6f, ce, k == n - 2 ? 16f : 0, 2f ); CL( 2.6f, 16f, ce ); CL( 1.8f, 12.8f, ce, 0, 1, .12f ); CL( W - 1.5f, 5f, ce, 0, 1, .12f );
		P( TOILET, .92f, 13.4f, z, 0 ); P( SINK, .36f, 12.3f, z, 0 ); if ( k % 2 == 1 ) { P( TOILET, W - .92f, 5.6f, z, 180 ); P( SINK, W - .36f, 4.4f, z, 180 ); }
		if ( fA )
		{	// long-settled family flat at the rear
			Flat(); Rug( 6.2f, 9.2f, 12f, 14.6f, z + .004f ); P( SOFA2, 7.6f, 15.6f, z, -90 ); P( ARM, 5.7f, 13.6f, z, 0 ); P( "coffeetablea", 7.7f, 13.6f, z, 90 ); Kt( Pick( "tv" ), W - .7f, 13.3f, z, 180 ); P( "modern_shelving_a6", W - .37f, 16.6f, z, 180 ); P( RTABLE, 6.05f, 9.6f, z, 0 ); for ( int i = 0; i < 4; i++ ) P( CHAIR, 6.05f + .68f * MathF.Cos( i * 1.571f + .3f ), 9.6f + .68f * MathF.Sin( i * 1.571f + .3f ), z, i * 90 + 197 );
			P( "bed_frame_01", 1.7f, 15.95f, z, 0, .7f ); P( "wardrobe01", 4.35f, 15.95f, z, 180 ); P( "cabinet_a3", 3.4f, D - .6f, z, -90 ); P( PIC1, W - .355f, 10.6f, z + 1.6f, 180 ); P( PIC2, 4.97f, 15.8f, z + 1.65f, 0 ); P( PIC1, 3.33f, 9.2f, z + 1.6f, 0 ); P( RAD, 9.2f, D - .42f, z, -90 ); P( "fridge", W - .72f, 6.75f, z, 90 ); P( "old_cooker", W - 4.96f, 6.6f, z, 90 ); P( "microwave", W - 1.4f, 6.5f, z + .91f, 90 ); P( "toaster", W - 3.9f, 6.5f, z + .91f, 90 ); P( TUB, 2.2f, 13.58f, z, 180, .85f );
			P( DLAMP, 3.4f, D - .6f, z + .81f, -90 );
		}
		if ( fB )
		{	// student flat at the front
			Flat(); P( SOFA, W - 1.2f, 1.45f, z, 180 ); P( "coffeetablea", W - 2.6f, 1.6f, z, 0 ); Rug( W - 4.4f, W - 1.9f, .4f, 2.8f, z + .004f ); P( "wooden_desk_01", 4f, 1.6f, z, 0 ); P( OCHAIR, 4.8f, 1.6f, z, 190 ); P( MON, 3.85f, 1.75f, z + .86f, 0, .8f ); P( KEYB, 4.12f, 1.7f, z + .87f, 0 ); P( DLAMP, 3.85f, 1.15f, z + .86f, 20 ); Kt( "tv_old tv_old:oak", 5.75f, .8f, z, 75 );
			P( BED1, 1.5f, 1.0f, z, 0 ); P( "modern_shelving_wall_b1", .36f, 2.5f, z, 0 ); P( BENT, 2.75f, 3.7f, z, 200 ); P( RTABLE, 5.1f, 4.1f, z, 0, .85f ); P( BENT, 5.1f, 3.35f, z, 90 ); P( BENT, 4.35f, 4.3f, z, 10 ); P( "fridge", 7.6f, 5.65f, z, -90 ); P( "old_cooker", 5.3f, 5.65f, z, -90 ); P( PIC2, 7.2f, .37f, z + 3f, 90 ); P( PIC1, 3.33f, 2.9f, z + 1.7f, 0 ); P( TUB, W - 1.75f, 5.58f, z, 0, .72f ); P( CART, 2.8f, 5.6f, z + .13f, 20 ); P( "microwave", 6.0f, 5.8f, z + .91f, -90 );
		}
	}
	if ( side )
	{	// ---- shopfront and shop ----
		part = "shop"; var (sty, ink, title, sub) = shop switch { "laundry" => ("teal", new Color( .95f, .95f, .9f ), "SUDS LAUNDRETTE", "WASH  ·  DRY  ·  FOLD"), "grocery" => ("green", new Color( .95f, .85f, .5f ), "CAPITOL GROCERY", "FRUIT  ·  DELI  ·  TOBACCO"), _ => ("oxide", new Color( .93f, .88f, .78f ), "GRANITE ARMS", "SPORTING ARMS  ·  REPAIRS") }; float z = F0, fz = sh + .02f;
		Shop( f0, 3.7f, W - .7f, z, sh, 8.2f, 10.7f, 1.0f, .5f, sty, PLAIN, sty, zf[1] - .3f, 0 ); Screen( fe, .8f, 7.2f, -.18f, z, sh, .5f, z + 2.5f, 4, sty, PLAIN, sty );
		foreach ( var (f, a0, a1) in new[] { (f0, 3.35f, W - .3f), (fe, .4f, 7.6f) } ) { B( sty ); OM( f, PLAIN, "FTDLR", a0, a1, 0, .12f, fz, fz + .62f ); OM( f, PLAIN, "FTDLR", a0 - .05f, a1 + .05f, 0, .26f, fz + .62f, fz + .74f ); foreach ( float a in new[] { a0, a1 - .33f } ) { OM( f, PLAIN, "FLR", a, a + .33f, 0, .1f, z - .05f, fz ); OM( f, PLAIN, "FTLR", a - .02f, a + .35f, 0, .14f, z - .05f, z + .3f ); } }
		Text( title, At( f0, (3.05f + W) / 2, .135f, fz + .31f ), f0.n, .34f, ink, "Georgia" ); Text( sub, At( fe, 4f, .135f, fz + .31f ), fe.n, .24f, ink, "Georgia" ); foreach ( float a in new[] { 5.2f, 8.2f, 11.2f, 14.2f } ) { B( "black" ); Tube( METAL, At( f0, a, .1f, fz + .95f ), At( f0, a, .55f, fz + .98f ), .015f, -1, 6 ); Tube( METAL, At( f0, a, .62f, fz + .86f ), At( f0, a, .5f, fz + .99f ), .11f, .03f, 10 ); }
		foreach ( var (x, y) in new[] { (6.5f, 3.6f), (12f, 3.6f), (6.5f, 8.6f), (12f, 8.6f) } ) { P( STRIP, x, y, zf[1] - .3f, 0, 1.4f, false ).WorldRotation = Rotation.From( 0, xyaw, 180 ); B( "emit" ); Bx( EMIT, x - 1f, x + 1f, y - .05f, y + .05f, zf[1] - .53f, zf[1] - .5f ); } Li( 9.4f, 6.4f, zf[1] - .9f, 14, shop == "let" ? .7f : 2f ); CL( 9, 15, zf[1] - .3f );
		DoorAt( 10, D - T / 2, z, 90, "metaldoor04a", FRAMEM, 0, new Color( .35f, .42f, .4f ), -95 ); P( SEC, 11.6f, D, z + 3.1f, 0 ); foreach ( var f in new[] { f0, fn, fe } ) Skirt( f, T, f == fe ? D - T : W - T, -T, z, (f == f0 ? oF : f == fn ? oN : oE).ToArray() ); P( ACW, 13.5f, D - .02f, z + 3.2f, 0 );
		if ( shop == "laundry" )
		{
			for ( int i = 0; i < 9; i++ ) P( "washingmachine", 3.8f, 2.2f + i * .78f, z + .12f, 0 ); B( "conc" ); Bx( CONCR, 3.32f, 4.2f, 1.7f, 9.0f, z, z + .12f ); for ( int i = 0; i < 8; i++ ) P( "washingmachine", 7.6f + i * .78f, 11.66f, z + .12f, -90 ); B( "conc" ); Bx( CONCR, 7.15f, 13.5f, 11.25f, 12.1f, z, z + .12f );
			B( "teal" ); Bx( PLAIN, 3.32f, 3.36f, 1.7f, 9f, z + 1.2f, z + 1.3f ); foreach ( float y in new[] { 4.6f, 7.4f } ) { B( "unit" ); Bx( PLAIN, 7.6f, 11.6f, y - .5f, y + .5f, z + .84f, z + .9f ); B( "alu" ); foreach ( float x in new[] { 7.8f, 11.4f } ) foreach ( float s in new[] { -.4f, .4f } ) Bar( METAL, V3( x, y + s, z ), V3( x, y + s, z + .84f ), .05f, .05f ); P( BASKET, 8.4f, y, z + .9f, 20 ); P( BASKET, 10.6f, y + .1f, z + .9f, 100 ); }
			foreach ( float y in new[] { 3.2f, 5.6f, 8.2f } ) P( BENCH, W - 1f, y, z, 180 ); P( K( "home/clock_01/clock_01" ), 3.33f, 10.2f, z + 2.3f, 0, .3f ); Text( "NO DYEING  ·  LAST WASH 9 PM", V3( 10.3f, 12.12f, z + 2.1f ), V3( 0, -1, 0 ), .11f, new Color( .1f, .3f, .32f ) ); Text( "PLEASE CHECK POCKETS", V3( 3.34f, 5.4f, z + 1.8f ), V3( 1, 0, 0 ), .12f, new Color( .1f, .3f, .32f ) );
		}
		if ( shop == "grocery" )
		{
			for ( int j = 0; j < 3; j++ ) for ( int i = 0; i < 3; i++ ) Kt( "shelf_shop_gondola shelf_shop_gondola:green shelf_shop_gondola:navy", 6.2f + j * 2.5f, 5.22f + i * 1.22f, z, 0, 0, 0, true, 4 );
			P( REG, 13.3f, 2.4f, z + .97f, 180 ); var ct = Fr( 13f, 3.6f, -1, 0 ); B( "green" ); OM( ct, PLAIN, "FBLR", 0, 2.4f, -.7f, 0, z, z + .93f ); B( "base" ); OB( ct, WOOD, -.05f, 2.45f, -.76f, .06f, z + .93f, z + .97f ); for ( int i = 0; i < 3; i++ ) P( "fridge", 3.75f, 6f + i * .92f, z, 0 ); foreach ( var y in new[] { 9.1f, 10.7f } ) Kt( y < 10 ? "shelf_shop_produce:green" : "shelf_shop_produce:pale", W - .85f, y, z, 180 ); P( BASKET, 11.9f, 2.6f, z, 0 );
		}
		// shop "let": fitted out by gunstore.cs (root "Gun Store")
	}
	End();
}
Tenement( "C1 corner - Suds Laundrette", -504.5f, -299.5f, 180, 16, 18, 4, BRICK_E, "base", "lime", false, "laundry", 1, 0, false, false, "cream", "1 MILL ST|1911", 0, new Color( .3f, .4f, .42f ) );
Tenement( "C1 walk-up 12 Market", -493.5f, -301.7f, 180, 11, 18, 4, BRICK_D, "red", "brownstone", true, null, 2, 0, false, true, "black", "12|1898", 1, new Color( .22f, .30f, .26f ) );
Tenement( "C1 walk-up 14 Market", -482.5f, -301.7f, 180, 11, 18, 4, BRICK_N, "base", "stone", true, null, 1, 1, false, true, "cream", "14|1902", 0, new Color( .42f, .16f, .13f ) );
Tenement( "C2 corner - Capitol Grocery", -404.5f, -299.5f, 180, 16, 18, 4, BRICK_P, "buff", "greystone", false, "grocery", 0, 1, false, false, "bronze", "2 CAPITOL|1926", 0, new Color( .25f, .3f, .4f ) );
Tenement( "C2 walk-up 22 Market", -393.5f, -301.7f, 180, 11, 18, 4, BRICK_D, "brown", "brownstone", true, null, 2, 0, true, false, "black", "22|1894", 0, new Color( .2f, .22f, .3f ) );
Tenement( "C2 walk-up 24 Market", -382.5f, -301.7f, 180, 11, 18, 4, BRICK_N, "red", "lime", true, null, 1, 2, true, false, "white", "24|1896", 0, new Color( .35f, .14f, .1f ) );
Tenement( "C2 walk-up 26 Market", -371.5f, -301.7f, 180, 11, 18, 5, BRICK_E, "base", "stone", true, null, 0, 1, false, true, "green", "26|1905", 0, new Color( .2f, .32f, .24f ) );
Tenement( "C2 corner - Granite to let", -356.1f, -380.5f, 0, 16, 18, 3, BRICK_D, "base", "lime", false, "let", 1, 2, false, false, "white", "3 GRANITE|1919", 0, new Color( .35f, .3f, .2f ) );


// ================= stair module: two flats on each landing, used by the courtyard block and the balcony terrace =================
// c is the stair centre; wf / wr are front and rear window centres; endL / endR give the gable windows.
void Module( string name, float X, float Y, float yaw, float L, float D, float c, int n, float H, float[] wf, float[] wr, bool endL, bool endR, string br, string bs, string ts, string fr, int kind, float ww, string crown, string num, bool balcony, int seed )
{
	if ( !Site( name, X, Y, yaw ) ) return;
	const float T = .35f, CD = 5.2f; var zf = Enumerable.Range( 0, n + 1 ).Select( k => G + k * H ).ToArray(); float R = zf[n], Pz = R + .8f; var f0 = Fr( 0, 0, 0, -1 ); var fe = Fr( L, 0, 1, 0 ); var fn = Fr( L, D, 0, 1 ); var fw = Fr( 0, D, -1, 0 ); var ge = new[] { 2.6f, D - 2.6f };
	var oF = new List<(float, float, float, float)>(); var oN = oF.ToList(); var oE = oF.ToList(); var oW = oF.ToList(); var wins = new List<((Vector3, Vector3, Vector3) f, float a, float b, float z, float zt, int kind)>();
	void Add( List<(float, float, float, float)> o, (Vector3, Vector3, Vector3) f, float a, float h, float z, float zt, int kd ) { o.Add( (a - h, a + h, z, zt) ); wins.Add( (f, a - h, a + h, z, zt, kd) ); }
	for ( int k = 0; k < n; k++ )
	{
		float z = zf[k] + .85f, zt = zf[k] + 2.5f; foreach ( var a in wf ) Add( oF, f0, a, ww, z, zt, kind ); foreach ( var a in wr ) Add( oN, fn, L - a, .6f, z, zt, kind == 6 ? 4 : kind );
		if ( balcony ) foreach ( int s in new[] { -1, 1 } ) oF.Add( (c + s * 3.4f - .56f, c + s * 3.4f + .56f, zf[k], zf[k] + RT) );
		if ( k > 0 ) Add( oF, f0, c, .5f, zf[k] + 1f, zt, 5 ); if ( endL ) foreach ( var a in ge ) Add( oW, fw, D - a, .6f, z, zt, kind == 6 ? 4 : kind ); if ( endR ) foreach ( var a in ge ) Add( oE, fe, a, .6f, z, zt, kind == 6 ? 4 : kind );
	}
	oF.Add( (c - HW, c + HW, G, G + DH) ); part = "x"; Wall( f0, L, 42.6f, R, T, br, SMOOTH, bs, "wall", oF.ToArray() ); if ( endR ) Wall( fe, D, 42.6f, R, T, br, SMOOTH, bs, "wall", oE.ToArray() ); else Wall( fe, D, 42.6f, R, T, null, SMOOTH, "wall", "wall" ); if ( endL ) Wall( fw, D, 42.6f, R, T, br, SMOOTH, bs, "wall", oW.ToArray() ); else Wall( fw, D, 42.6f, R, T, null, SMOOTH, "wall", "wall" ); part = "r"; Wall( fn, L, 42.6f, R, T, br, SMOOTH, bs, "wall", oN.ToArray() );
	foreach ( var (f, a, b, z, zt, kd) in wins ) { part = f == fn ? "r" : "x"; Wn( f, a, b, z, zt, fr, kd, T ); SL( f, a, b, z, zt, ts, crown == "stone" ? 0 : 3 ); }
	part = "roof"; Parapet( L, D, R, Pz, T, br, bs, ts, PLASTER ); part = "x"; var all = new Vector2[] { new( 0, 0 ), new( L, 0 ), new( L, D ), new( 0, D ) }; B( ts );
	if ( crown == "stone" ) { Sweep( PLASTER, new Vector2[] { new( 0, R - .3f ), new( .1f, R - .26f ), new( .1f, R - .06f ), new( .3f, R ), new( .3f, R + .14f ), new( 0, R + .24f ) }, all, true ); Sweep( PLASTER, new Vector2[] { new( 0, zf[1] - .1f ), new( .06f, zf[1] - .08f ), new( .06f, zf[1] + .12f ), new( 0, zf[1] + .15f ) }, all, true ); }
	else { Sweep( PLASTER, new Vector2[] { new( 0, R - .25f ), new( .08f, R - .25f ), new( .08f, R + .05f ), new( 0, R + .05f ) }, all, true ); }
	// base course, interrupted at the door
	foreach ( var (f, a, b) in new[] { (f0, 0f, c - .95f), (f0, c + .95f, L), (fn, 0f, L) } ) OM( f, PLASTER, "FTLR", a, b, 0, .05f, 42.8f, G + .45f ); if ( endL ) OM( fw, PLASTER, "FT", 0, D, 0, .05f, 42.8f, G + .45f ); if ( endR ) OM( fe, PLASTER, "FT", 0, D, 0, .05f, 42.8f, G + .45f );
	// entrance with canopy
	OM( f0, PLASTER, "FTLR", c - 1f, c - HW, 0, .14f, G - .1f, G + DH + .3f ); OM( f0, PLASTER, "FTLR", c + HW, c + 1f, 0, .14f, G - .1f, G + DH + .3f ); OM( f0, PLASTER, "FD", c - HW, c + HW, 0, .14f, G + DH, G + DH + .3f ); OB( f0, PLASTER, c - 1.35f, c + 1.35f, 0, 1.15f, G + DH + .3f, G + DH + .44f ); B( "pipe" ); OM( f0, METAL, "FDLR", c - 1.37f, c + 1.37f, 0, 1.18f, G + DH + .42f, G + DH + .5f ); B( "emit" ); OM( f0, EMIT, "D", c - .2f, c + .2f, .4f, .7f, G + DH + .295f, G + DH + .3f );
	Text( num, At( f0, c, .15f, G + DH + .15f ), f0.n, .17f, new Color( .15f, .14f, .12f ), "Georgia" ); DoorAt( c, T / 2, G, 90, "wooden_door_01c", FRAME, 0, seed % 2 == 0 ? new Color( .16f, .28f, .3f ) : new Color( .36f, .14f, .1f ) );
	if ( balcony ) for ( int k = 0; k < n; k++ ) foreach ( int s in new[] { -1, 1 } )
			{
				float a0 = s < 0 ? c - 7.2f : c + 2.6f, a1 = a0 + 4.6f, z = zf[k]; part = "x"; float m = c + s * 3.4f; Pn0( m, z ); if ( k == 0 ) { B( ts ); OB( f0, PAVER, a0, a1, 0, 1.6f, 43.05f, G ); continue; }
				B( ts ); OB( f0, PLASTER, a0, a1, -.02f, 1.5f, z - .22f, z - .01f ); B( fr ); Rail( V3( a0 + .05f, -1.45f, z ), V3( a1 - .05f, -1.45f, z ), 1.05f, .13f ); Rail( V3( a0 + .05f, -.03f, z ), V3( a0 + .05f, -1.45f, z ), 1.05f, .13f ); Rail( V3( a1 - .05f, -.03f, z ), V3( a1 - .05f, -1.45f, z ), 1.05f, .13f ); B( seed % 2 == 0 ? "teal" : "ochre" ); OM( f0, PLAIN, "FB", a0 + .06f, a1 - .06f, 1.47f, 1.485f, z + .12f, z + .95f );
			}
	void Pn0( float m, float z ) { B( fr ); OM( f0, PLAIN, "FBR", m - .56f, m - .5f, -.2f, -.1f, z, z + RT ); OM( f0, PLAIN, "FBL", m + .5f, m + .56f, -.2f, -.1f, z, z + RT ); OM( f0, PLAIN, "FBD", m - .5f, m + .5f, -.2f, -.1f, z + RT - .06f, z + RT ); glazedLeaves.Add( (fr, At( f0, m - .5f, -.15f, z + .012f ), f0.u, 1.0f, RT - .09f, 0) ); }
	Downpipe( fn, .4f, 43.05f, R - .4f, "darkpipe" ); Downpipe( fn, L - .4f, 43.05f, R - .4f, "darkpipe" ); for ( int i = 0; i < 4; i++ ) P( "electricalmeter", c - .5f + i * .3f, D + .02f, 44.6f, 90, 1.1f );
	// inside
	string[] boards = { BOARDS, OLDBOARDS, HERRING }; string[] tint = { "wall", "sage", "sky", "wall", "ochre" }; var hole = (c - 1.4f, c + 1.4f, T + 1.35f, T + CD);
	for ( int k = 0; k <= n; k++ ) { part = "i" + k / 4; B( "base" ); if ( k == 0 ) { Top( boards[seed % 3], .1f, L - .1f, .05f, D - .1f, G ); Top( WHITETILE, c - 1.4f, c + 1.4f, .02f, T + CD, G + .003f ); continue; } Tiles( ( a, b, e, g ) => Top( k == n ? BITUMEN : boards[(k + seed) % 3], a, b, e, g, zf[k] ), .1f, L - .1f, .1f, D - .1f, hole ); if ( k < n ) { B( "base" ); Top( WHITETILE, c - 1.4f, c + 1.4f, T, T + 1.35f, zf[k] + .003f ); } B( "ceil" ); Tiles( ( a, b, e, g ) => Under( SMOOTH, a, b, e, g, zf[k] - .3f ), .1f, L - .1f, .1f, D - .1f, hole ); }
	part = "core"; Core( Fr( c - 1.4f, T, 0, -1 ), 2.8f, CD, zf, CONCR, "conc" ); part = "roof"; Bulkhead( c - 1.7f, c + 1.7f, .1f, T + CD + .3f, R, 2.95f, br, bs, c, ts ); RoofKit( L > c + 5 ? c + 3 : 2, L > c + 5 ? L - 2 : c - 3, 3, D - 2, R, seed );
	Letterboxes( Fr( c - 1.35f, T + 1.3f, 1, 0 ), 0, G + 1.2f, 3, 3 );
	for ( int k = 0; k < n; k++ )
	{
		part = "i" + k / 4; float z = zf[k], t = zf[k + 1] - .02f, ce = zf[k + 1] - .3f, e = T + CD + .1f; string sl = tint[(k + seed) % 5], sr = tint[(k + seed + 2) % 5]; bool fu = seed == 7 && k == 1; if ( fu ) sr = "paper3";
		Pn( c + 1.47f, T - .05f, c + 1.47f, e, z, t, sr, "hall", (.75f, RH, RT) ); Dr( c + 1.47f, T - .05f, c + 1.47f, e, .75f, z, "wooden_door_01c", 0 ); Pn( c - 1.47f, e, c - 1.47f, T - .05f, z, t, sl, "hall", (e - T - .7f, RH, RT) ); Dr( c - 1.47f, e, c - 1.47f, T - .05f, e - T - .7f, z, "wooden_door_01c", 0, null, "trim", -95 );
		Pn( c - 1.5f, e, c + 1.5f, e, z, t, "hall", sl ); Pn( c, e, c, D - T + .05f, z, t, sr, sl ); CL( c, T + .7f, ce, 0, 1, .12f ); if ( k == n - 2 ) Li( c, D / 2 + 1.6f, ce - .5f, 19, 2.4f );
		foreach ( int s in new[] { -1, 1 } )
		{	// bathroom beside the stair, bedroom at the far end, kitchen on the party wall
			float bx = c + s * 1.54f, b2 = c + s * 4.1f, far = s < 0 ? T : L - T, w = MathF.Abs( far - c ); string st = s < 0 ? sl : sr; void Side( float p, float y0, float y1, params (float, float, float)[] o ) { if ( s > 0 ) Pn( p, y0, p, y1, z, t, st, "tilew", o ); else Pn( p, y1, p, y0, z, t, st, "tilew", o ); }
			Side( b2, 3.1f, e ); float xa = MathF.Min( bx, b2 ), xb = MathF.Max( bx, b2 ); if ( s > 0 ) xb += .07f; else xa -= .07f; float sb = s > 0 ? 1.28f : 1.35f; Pn( xa, 3.1f, xb, 3.1f, z, t, st, "tilew", (sb, RH, RT) ); Dr( xa, 3.1f, xb, 3.1f, sb, z, fu && s > 0 ? "wooden_door_01b" : null, 80 ); if ( s > 0 ) Pn( c + 1.4f, e, b2 + .07f, e, z, t, "tilew", st ); else Pn( b2 - .07f, e, c - 1.4f, e, z, t, "tilew", st ); B( "base" ); Top( WHITETILE, xa, xb, 3.17f, e - .07f, z + .004f );
			P( TOILET, s > 0 ? b2 - .62f : b2 + .62f, 5.05f, z, s > 0 ? 180 : 0 ); P( SINK, s > 0 ? bx + .01f : bx - .01f, 4.9f, z, s > 0 ? 0 : 180 ); CL( (bx + b2) / 2, 4.3f, ce, 0, 1, .12f );
			if ( w > 7.6f ) { float p = far - s * 3.9f, ym = D / 2 + .2f, qa = MathF.Min( p - s * .07f, far ), qb = MathF.Max( p - s * .07f, far ), sd = s > 0 ? .87f : 3.1f; Pn( qa, ym, qb, ym, z, t, st, st, (sd, RH, RT) ); Dr( qa, ym, qb, ym, sd, z, fu && s > 0 ? "wooden_door_01b" : null, 80 ); Pn( p, ym - .07f, p, D - T + .05f, z, t, st, st ); CL( (p + far) / 2, D - 2.6f, ce ); }
			var kf = s > 0 ? Fr( c + .07f, e + .4f, 1, 0 ) : Fr( c - .07f, D - T - .3f, -1, 0 ); Kitchen( kf, 0, MathF.Min( 3.2f, D - T - e - .8f ), z, k % 2 == 0 ? "unit" : "unitg" ); CL( c + s * 4.4f, D - 2.8f, ce, 0 ); CL( c + s * (w > 7.6f ? 6.2f : 4.4f), 1.9f, ce );
		}
		foreach ( var (f, o, l) in new[] { (f0, oF, L), (fn, oN, L), (fe, oE, D), (fw, oW, D) } ) Skirt( f, T, l - T, -T, z, o.ToArray() );
		if ( fu )
		{	// tidy modern flat with a balcony
			Flat(); P( SOFA2, L - 1f, 3.2f, z, 180 ); P( "coffeetablea", L - 2.5f, 3.2f, z, 0 ); Rug( L - 3.9f, L - 1.7f, 1.8f, 4.7f, z + .004f ); Kt( Pick( "tv" ), L - 5.58f, 3.3f, z, 0 ); P( TABLE, c + 3.3f, 8.6f, z, 0 ); foreach ( var (x, y, w) in new[] { (-.8f, -.4f, 0f), (-.8f, .5f, 0f), (.8f, -.4f, 180f), (.8f, .5f, 180f) } ) P( CHAIR, c + 3.3f + x, 8.6f + y, z, w );
			P( "bed_frame_01", L - 1.55f, D - 2.2f, z, 180, .7f ); P( "wardrobe01", L - 3.75f, D - 3.4f, z, 0 ); P( "fridge", c + .5f, D - .85f, z, 0 ); P( TUB, c + 3.66f, 4.02f, z, 90, .78f ); P( "modern_shelving_wall_b1", c + 6.2f, D - .37f, z, -90 ); P( PIC2, L - .36f, 3.2f, z + 1.7f, 180 ); P( PIC1, c + 1.55f, 2.4f, z + 1.6f, 0 );
		}
	}
	End();
}
// Cooper Court: four stairs round a court open to Granite Street
Module( "C1 Cooper Court west wing", -489.5f, -380.5f, 90, 23, 12, 11.5f, 4, 3.2f, new[] { 1.9f, 4.6f, 7.4f, 15.6f, 18.4f, 21.2f }, new[] { 2.2f, 5.4f, 8.8f, 14.2f, 17.6f, 20.9f }, true, false, BRICK_N, "red", "lime", "white", 2, .62f, "stone", "COURT A", false, 1 );
Module( "C1 Cooper Court east wing", -465.5f, -357.5f, -90, 23, 12, 11.5f, 4, 3.2f, new[] { 1.9f, 4.6f, 7.4f, 15.6f, 18.4f, 21.2f }, new[] { 2.2f, 5.4f, 8.8f, 14.2f, 17.6f, 20.9f }, false, true, BRICK_N, "red", "lime", "white", 2, .62f, "stone", "COURT D", false, 2 );
Module( "C1 Cooper Court north-west", -501.5f, -357.5f, 0, 24, 13, 16, 4, 3.2f, new[] { 13.2f, 19.2f, 22f }, new[] { 2.4f, 6f, 9.6f, 13f, 18f, 21.6f }, true, false, BRICK_N, "red", "lime", "white", 2, .62f, "stone", "COURT B", false, 3 );
Module( "C1 Cooper Court north-east", -477.5f, -357.5f, 0, 24, 13, 8, 4, 3.2f, new[] { 2f, 4.8f, 10.8f }, new[] { 2.4f, 6f, 11f, 14.4f, 18f, 21.6f }, false, true, BRICK_N, "red", "lime", "white", 2, .62f, "stone", "COURT C", false, 4 );
// Mill Street terrace and Granite Terrace: post-war blocks with balconies
Module( "C1 Mill Terrace 1", -520.5f, -340.5f, -90, 20, 11, 10, 3, 3.1f, new[] { 1.6f, 4.9f, 15.1f, 18.4f }, new[] { 2f, 5.4f, 8.4f, 11.6f, 14.6f, 18f }, true, false, BRICK_P, "render", "conc", "alu", 6, .85f, "flat", "21 MILL ST", true, 6 );
Module( "C1 Mill Terrace 2", -520.5f, -360.5f, -90, 20, 11, 10, 3, 3.1f, new[] { 1.6f, 4.9f, 15.1f, 18.4f }, new[] { 2f, 5.4f, 8.4f, 11.6f, 14.6f, 18f }, false, true, BRICK_P, "render", "conc", "alu", 6, .85f, "flat", "23 MILL ST", true, 5 );
for ( int i = 0; i < 3; i++ ) Module( $"C2 Granite Terrace {i + 1}", -420.5f + i * 20, -380.5f, 0, 20, 11, 10, 4, 3.1f, new[] { 1.6f, 4.9f, 15.1f, 18.4f }, new[] { 2f, 5.4f, 8.4f, 11.6f, 14.6f, 18f }, i == 0, i == 2, BRICK_P, "buff", "conc", "alu", 6, .85f, "flat", $"{41 + i * 2} GRANITE", true, 7 + i );

// ================= Tannery Lofts: five-storey works converted to lofts, x -477.5..-439.5, y -321.5..-299.5 =================
void Loft()
{
	if ( !Site( "C1 Tannery Lofts", -439.5f, -299.5f, 180 ) ) return; const float W = 38, D = 22, T = .45f, y0 = 14.6f, CD = 6.9f; var zf = new[] { G, G + 4.8f, G + 8.9f, G + 13f, G + 17.1f, G + 21.2f }; int n = 5; float R = zf[5], Pz = R + 1f; var f0 = Fr( 0, 0, 0, -1 ); var fe = Fr( W, 0, 1, 0 ); var fn = Fr( W, D, 0, 1 ); var fw = Fr( 0, D, -1, 0 );
	var bx = Enumerable.Range( 0, 7 ).Select( i => 2.75f + i * (W - 5.5f) / 6 ).ToArray(); var by = new[] { 3.2f, 8.4f, 13.6f, 18.8f }; var os = new Dictionary<int, List<(float, float, float, float)>> { [0] = new(), [1] = new(), [2] = new(), [3] = new() }; var fs = new[] { f0, fe, fn, fw }; var ls = new[] { W, D, W, D }; var wins = new List<(int f, float a, float b, float z, float zt)>();
	for ( int k = 0; k < n; k++ )
	{
		float z = zf[k] + .85f, zt = zf[k + 1] - .75f; void A( int f, float a, float h ) { os[f].Add( (a - h, a + h, z, zt) ); wins.Add( (f, a - h, a + h, z, zt) ); }
		for ( int i = 0; i < 7; i++ ) { if ( k > 0 || i != 3 ) A( 0, bx[i], 1.85f ); if ( i != 3 && (k > 0 || i is not (1 or 5)) ) A( 2, bx[i], 1.6f ); } foreach ( var y in by ) { A( 3, y, 1.7f ); if ( k > 0 || y > 9 ) A( 1, y, 1.6f ); }
	}
	os[0].Add( (19 - HW, 19 + HW, G, G + DH) ); foreach ( int i in new[] { 1, 5 } ) os[2].Add( (bx[i] - 2.1f, bx[i] + 2.1f, G - .02f, G + 3.8f) );
	for ( int i = 0; i < 4; i++ ) { part = "x" + i; Wall( fs[i], ls[i], 42.6f, R, T, BRICK_B, BRICK_P, i == 2 ? "soot" : "base", "white", os[i].ToArray() ); foreach ( var w in wins.Where( w => w.f == i ) ) { Wn( fs[i], w.a, w.b, w.z, w.zt, "bronze", 3, T, false ); SL( fs[i], w.a, w.b, w.z, w.zt, "greystone", 0 ); } }
	// brick piers, corbel band, painted name
	part = "x0"; B( "base" ); foreach ( var (f, l, cs) in new[] { (f0, W, bx), (fw, D, by) } ) { var e = cs.Zip( cs.Skip( 1 ), ( a, b ) => (a + b) / 2 ).Prepend( .4f ).Append( l - .4f ); foreach ( var a in e ) { OM( f, BRICK_B, "FLRT", a - .38f, a + .38f, 0, .16f, 42.8f, R - .5f ); B( "greystone" ); OM( f, PLASTER, "FLRT", a - .44f, a + .44f, 0, .22f, 42.8f, G + .8f ); B( "base" ); } for ( int i = 0; i < 3; i++ ) OM( f, BRICK_B, "FDT", 0, l, 0, .08f + i * .06f, R - .5f + i * .2f, R - .3f + i * .2f ); }
	part = "roof"; Parapet( W, D, R, Pz, T, BRICK_B, "base", "greystone", PLASTER ); Text( "TANNERY LOFTS", At( f0, W / 2, .3f, R + .42f ), f0.n, .8f, new Color( .92f, .88f, .78f ), "Georgia" ); Text( "EST 1887   HIDES & LEATHER", At( fw, D / 2, .17f, zf[1] - .3f ), fw.n, .34f, new Color( .9f, .86f, .75f, .75f ), "Georgia" );
	B( "bronze" ); OM( f0, PLAIN, "FTDLR", 17.6f, 20.4f, 0, 1.3f, G + 3.2f, G + 3.4f ); Text( "5 MARKET", At( f0, 19, 1.32f, G + 3.3f ), f0.n, .14f, new Color( .95f, .85f, .55f ), "Poppins" ); DoorAt( 19, T / 2, G, 90, "metaldoor04a", FRAMEM, 0, new Color( .22f, .2f, .18f ) );
	for ( int k = 0; k <= n; k++ ) { part = "i" + k; var h = (17.6f, 20.4f, y0 + 1.35f, y0 + CD); if ( k == 0 ) { B( "conc" ); Top( CONCR, .1f, W - .1f, .02f, D - .02f, G ); continue; } B( "base" ); Tiles( ( a, b, c, e ) => Top( k == n ? BITUMEN : k % 2 == 0 ? BOARDS : OLDBOARDS, a, b, c, e, zf[k] ), .1f, W - .1f, .1f, D - .1f, h ); B( k == 1 ? "conc" : "ceil" ); Tiles( ( a, b, c, e ) => Under( SMOOTH, a, b, c, e, zf[k] - .35f ), .1f, W - .1f, .1f, D - .1f, h ); }
	part = "core"; Core( Fr( 17.6f, y0, 0, -1 ), 2.8f, CD, zf, CONCR, "conc" ); part = "roof"; Bulkhead( 17.3f, 20.7f, y0 - .2f, D - .1f, R, 3f, BRICK_B, "soot", 19 ); RoofKit( 22, W - 3, 4, D - 3, R, 4 ); P( "aircon_unit_large_64x64_a", 13, 17, R, 90 );
	for ( int k = 0; k < n; k++ )
	{
		part = "i" + k; float z = zf[k], c = zf[k + 1] - .02f, ce = zf[k + 1] - .35f; string a = k == 2 ? "sage" : "wall";
		if ( k == 0 ) { Pn( 17.5f, y0 - .1f, 17.5f, .4f, z, c, "wall", "hall" ); Pn( 20.5f, .4f, 20.5f, y0 - .1f, z, c, "wall", "hall" ); Letterboxes( Fr( 17.57f, 8, 1, 0 ), 0, z + 1.1f, 4, 3 ); CL( 19, 3.5f, ce, 0, 1, .12f ); CL( 19, 9, ce, 0, 1, .12f ); } else { Pn( 17.43f, y0 - .1f, 20.57f, y0 - .1f, z, c, "wall", "hall" ); Pn( 19, .4f, 19, y0 - .1f, z, c, a, "wall" ); CL( 19, y0 + .7f, ce, 0, 1, .12f ); }
		Pn( 17.5f, D - .4f, 17.5f, y0 - .1f, z, c, "wall", "hall", (D - .4f - y0 - .7f, RH, RT) ); Dr( 17.5f, D - .4f, 17.5f, y0 - .1f, D - .4f - y0 - .7f, z, "metaldoor03a", 0, null, "black", -95 ); Pn( 20.5f, y0 - .1f, 20.5f, D - .4f, z, c, a, "hall", (.8f, RH, RT) ); Dr( 20.5f, y0 - .1f, 20.5f, D - .4f, .8f, z, "metaldoor03a", 0, null, "black" );
		foreach ( float x in new[] { 6f, 11.8f, 26.2f, 32f } ) foreach ( float y in new[] { 7.4f, 14.6f } ) { B( "black" ); Tube( METAL, V3( x, y, z ), V3( x, y, ce - .4f ), .11f, -1, 10, false ); OM( Fr( x, y, 0, -1 ), METAL, "FBLRTD", -.22f, .22f, -.22f, .22f, z, z + .04f ); OM( Fr( x, y, 0, -1 ), METAL, "FBLRTD", -.24f, .24f, -.24f, .24f, ce - .45f, ce - .4f ); }
		foreach ( float y in new[] { 7.4f, 14.6f } ) foreach ( var (p, q) in new[] { (T, k == 0 ? 17.4f : y < 10 ? 18.9f : 17.4f), (k == 0 ? 20.6f : y < 10 ? 19.1f : 20.6f, W - T) } ) { B( "darkwood" ); OM( Fr( 0, y, 0, -1 ), WOOD, "FBD", p, q, -.14f, .14f, ce - .4f, ce ); }
		foreach ( float x in new[] { 9f, 29f } ) { foreach ( float y in new[] { 4f, 11f, 18f } ) { P( STRIP, x, y, ce, 0, 1.5f, false ).WorldRotation = Rotation.From( 0, xyaw, 180 ); B( "emit" ); Bx( EMIT, x - 1f, x + 1f, y - .06f, y + .06f, ce - .25f, ce - .22f ); } if ( k % 2 == 1 || k == 0 && x < 10 ) Li( k == 0 ? 19 : x, 10.5f, ce - .7f, k == 0 ? 22 : 18, 2.1f ); }
		var kf = Fr( 14.2f, D - T, 0, -1 ); if ( k > 0 ) { Kitchen( kf, 0, 3.1f, z, "unitb", false ); Kitchen( Fr( 20.7f, D - T, 0, -1 ), 0, 3.1f, z, "unitb", false ); }
	}
	{	// furnished loft: second floor, west end of the building
		part = "i2"; float z = zf[2]; Flat(); Rug( 26, 30.4f, 2.2f, 5.6f, z + .004f ); P( SOFA, 28.2f, 6.2f, z, -90, 1.1f ); P( ARM, 25.2f, 3.6f, z, 10 ); P( ARM, 31.2f, 3.4f, z, 170 ); P( "coffeetablea", 28.2f, 4.2f, z, 90 ); P( "bed_frame_01", 35.9f, 18.4f, z, 180, .75f ); Rug( 32.6f, 36.4f, 16.4f, 20.4f, z + .004f ); P( "wardrobe01", 32.5f, D - .85f, z, -90 ); P( "cabinet_a3", 37.2f, 16f, z, 180 ); P( DLAMP, 37.2f, 16f, z + .81f, 180 );
		P( TABLE, 24.6f, 10.8f, z, 90, 1.1f ); for ( int i = 0; i < 4; i++ ) P( BENT, 24f + (i % 2) * 1.2f, 10.8f + (i < 2 ? -1f : 1f), z, i < 2 ? 90 : -90 ); P( "wooden_desk_01", 37f, 9.4f, z, 180 ); P( OCHAIR, 36.1f, 9.4f, z, 10 ); P( MON, 37.1f, 9.4f, z + .86f, 180 ); foreach ( float y in new[] { 2.2f, 4.2f } ) P( "modern_shelving_a6", 19.1f, y, z, 0 ); P( "fridge", 26.5f, D - .85f, z, -90 ); P( "old_cooker", 25.4f, D - .88f, z, -90 ); P( PIC2, 19.09f, 7.8f, z + 1.7f, 0, 1.6f ); Kt( "tv_lowboard", 28.2f, .8f, z, 90 );
		Pn( 20.57f, 17.4f, 23.6f, 17.4f, z, zf[3] - .02f, "sage", "tilew" ); Pn( 23.6f, 17.4f, 23.6f, 20.4f, z, z + 2.7f, "sage", "tilew", (1.5f, RH, RT) ); Dr( 23.6f, 17.4f, 23.6f, 20.4f, 1.5f, z, "wooden_door_01b", 80 );
	}
	part = "x2"; foreach ( int i in new[] { 1, 5 } )
	{	// loading doors with roller shutters, rear yard
		float a = bx[i]; B( "alu" ); OM( fn, METAL, "FBTDLR", a - 2.2f, a + 2.2f, -.85f, -.35f, G + 3.5f, G + 4.05f ); foreach ( float s in new[] { a - 2.1f, a + 2f } ) OM( fn, METAL, "FBLR", s, s + .1f, -.4f, .05f, G, G + 3.8f ); for ( float z = G + 3f; z < G + 3.78f; z += .13f ) OM( fn, METAL, "FBTD", a - 2.05f, a + 2.05f, -.3f, -.25f, z, z + .11f ); B( "yellow" ); foreach ( float s in new[] { a - 2.45f, a + 2.45f } ) Tube( METAL, At( fn, s, .45f, 43f ), At( fn, s, .45f, G + 1.1f ), .08f, -1, 10 ); Text( $"UNIT {(i == 1 ? "B" : "A")}  LOADING", At( fn, a, .02f, G + 4.2f ), fn.n, .18f, new Color( .9f, .88f, .8f ) ); P( SEC, W - a, D, G + 4.3f, 0 );
	}
	part = "fe"; FireEscape( fe, 5.3f, 11.6f, new[] { zf[1] + .7f, zf[2] + .7f, zf[3] + .7f, zf[4] + .7f, Pz + .17f }, 43.07f, 1, R, T ); part = "x2"; Downpipe( fn, .5f, 43.05f, R - .4f ); Downpipe( fn, W - .5f, 43.05f, R - .4f );
	// timber water tank
	part = "roof"; var tk = V3( 9, 13, R ); B( "black" ); foreach ( int sx in new[] { -1, 1 } ) foreach ( int sy in new[] { -1, 1 } ) { Bar( METAL, tk + V3( sx * 1.05f, sy * 1.05f, 0 ), tk + V3( sx * 1.05f, sy * 1.05f, 2.6f ), .12f, .12f ); Bar( METAL, tk + V3( sx * 1.05f, -sy * 1.05f, .15f ), tk + V3( sx * 1.05f, sy * 1.05f, 2.4f ), .03f, .03f ); Bar( METAL, tk + V3( -sy * 1.05f, sx * 1.05f, .15f ), tk + V3( sy * 1.05f, sx * 1.05f, 2.4f ), .03f, .03f ); } OB( Fr( 9, 13, 0, -1 ), METAL, -1.6f, 1.6f, -1.6f, 1.6f, R + 2.6f, R + 2.75f );
	B( "tank" ); Tube( WOODA, tk + V3( 0, 0, 2.75f ), tk + V3( 0, 0, 5.8f ), 1.6f, -1, 24, false ); B( "black" ); for ( int i = 0; i < 6; i++ ) Tube( METAL, tk + V3( 0, 0, 2.95f + i * .5f ), tk + V3( 0, 0, 2.99f + i * .5f ), 1.62f, -1, 24, false ); B( "pipe" ); Tube( METAL, tk + V3( 0, 0, 5.8f ), tk + V3( 0, 0, 6.9f ), 1.85f, .02f, 24, true );
	End();
}
Loft();

// ================= Marlowe House: ten-storey apartment house, x -366.1..-340.1, y -321.5..-299.5 =================
void Tower()
{
	if ( !Site( "C2 Marlowe House", -340.1f, -299.5f, 180 ) ) return; const float W = 26, D = 22, T = .4f, yc = 9.65f, yd = 11.6f, CD = 5.35f; const int n = 10; var zf = new float[n + 1]; zf[0] = G; for ( int k = 1; k <= n; k++ ) zf[k] = zf[k - 1] + (k == 1 ? 4.6f : 3.15f); float R = zf[n], Pz = R + 1.1f, Z1 = zf[1];
	var f0 = Fr( 0, 0, 0, -1 ); var fe = Fr( W, 0, 1, 0 ); var fn = Fr( W, D, 0, 1 ); var fw = Fr( 0, D, -1, 0 ); var fs = new[] { f0, fe, fn, fw }; var ls = new[] { W, D, W, D }; var cx = new[] { 2.1f, 5f, 8.4f, 11.3f, 14.7f, 17.6f, 21f, 23.9f }; var cr = new[] { 2.1f, 5.6f, 9.4f, 16.6f, 20.4f, 23.9f }; var cy = new[] { 2.4f, 6.4f, 10.7f, 15f, 19.2f };
	var os = new[] { new List<(float, float, float, float)>(), new(), new(), new() }; var wins = new List<(int f, float a, float z, float zt)>(); for ( int k = 1; k < n; k++ ) { float z = zf[k] + .75f, zt = zf[k] + 2.5f; void A( int f, float a ) { os[f].Add( (a - .62f, a + .62f, z, zt) ); wins.Add( (f, a, z, zt) ); } foreach ( var a in cx ) A( 0, a ); foreach ( var a in cr ) A( 2, a ); foreach ( var a in cy ) { A( 1, a ); A( 3, D - a ); } }
	float sh = G + 3.5f; var g0 = new List<(float, float, float, float)> { (.9f, 7.7f, G, sh), (18.3f, 25.1f, G, sh), (11.2f, 14.8f, G, sh) }; var g3 = new List<(float, float, float, float)> { (D - 7.5f, D - .9f, G, sh), (D - 14.5f, D - 8.7f, G + .8f, sh), (D - 20.8f, D - 15.7f, G + .8f, sh) }; var g2 = new List<(float, float, float, float)> { (13 - HW, 13 + HW, G, G + DH), (3f, 6f, G + 1.8f, sh), (20f, 23f, G + 1.8f, sh) }; var g1 = new List<(float, float, float, float)> { (17f - HW, 17f + HW, G, G + DH) };
	var gs = new[] { g0, g1, g2, g3 }; for ( int i = 0; i < 4; i++ ) { part = "x" + i; bool st = i is 0 or 3; Wall( fs[i], ls[i], 42.6f, Z1, T, st ? STONE : BRICK_E, SMOOTH, st ? "lime" : "base", "wall", gs[i].ToArray() ); Wall( fs[i], ls[i], Z1, R, T, BRICK_E, SMOOTH, i == 2 ? "soot" : "buff", "wall", os[i].ToArray() ); }
	foreach ( var (i, a, z, zt) in wins ) { part = "x" + i; var f = fs[i]; Wn( f, a - .62f, a + .62f, z, zt, "bronze", 2, T ); B( "lime" ); OM( f, PLASTER, "FTDLR", a - .7f, a + .7f, -.13f, .07f, z - .1f, z ); if ( i != 2 ) { OM( f, PLASTER, "F", a - .62f, a + .62f, 0, .012f, z - 1.28f, z - .1f ); B( "greystone" ); OM( f, PLASTER, "FTLR", a - .42f, a + .42f, .01f, .05f, z - 1.05f, z - .35f ); } else OM( f, PLASTER, "FTDLR", a - .7f, a + .7f, 0, .03f, zt, zt + .18f ); }
	// brick piers rising through the parapet, stone caps, belt courses
	foreach ( var (i, ps) in new[] { (0, new[] { .5f, 6.7f, 13f, 19.3f, 25.5f }), (1, new[] { .5f, 8.55f, 12.85f, 21.5f }), (3, new[] { .5f, 9.15f, 13.45f, 21.5f }) } ) { part = "x" + i; foreach ( var a in ps ) { float w = .42f; B( "buff" ); OM( fs[i], BRICK_E, "FLR", a - w, a + w, 0, .24f, Z1 + .5f, Pz + .5f ); B( "lime" ); OM( fs[i], PLASTER, "FTDLRB", a - w - .06f, a + w + .06f, -T, .3f, Pz + .5f, Pz + .9f ); OM( fs[i], PLASTER, "FTLRB", a - w + .1f, a + w - .1f, -T + .1f, .2f, Pz + .9f, Pz + 1.4f ); } }
	var loop = new Vector2[] { new( 0, 0 ), new( W, 0 ), new( W, D ), new( 0, D ) }; part = "x0"; B( "lime" ); Sweep( PLASTER, new Vector2[] { new( 0, Z1 - .3f ), new( .12f, Z1 - .26f ), new( .12f, Z1 - .05f ), new( .32f, Z1 + .05f ), new( .32f, Z1 + .2f ), new( .24f, Z1 + .24f ), new( .24f, Z1 + .5f ), new( 0, Z1 + .54f ) }, loop, true ); Sweep( PLASTER, new Vector2[] { new( 0, zf[8] - .1f ), new( .28f, zf[8] - .04f ), new( .28f, zf[8] + .16f ), new( 0, zf[8] + .24f ) }, loop, true ); Sweep( PLASTER, new Vector2[] { new( 0, R - .3f ), new( .1f, R - .25f ), new( .1f, R - .05f ), new( .4f, R + .05f ), new( .4f, R + .2f ), new( 0, R + .3f ) }, loop, true ); Sweep( WALK, new Vector2[] { new( .07f, 42.6f ), new( .07f, G + .3f ), new( 0, G + .36f ) }, new Vector2[] { new( 0, D ), new( 0, 7.6f ) } );
	part = "roof"; Parapet( W, D, R, Pz, T, BRICK_E, "buff", "lime", PLASTER ); OB( f0, BRICK_E, 9.6f, 16.4f, -T, .1f, Pz, Pz + 1.6f ); B( "lime" ); OB( f0, PLASTER, 9.5f, 16.5f, -T - .08f, .2f, Pz + 1.6f, Pz + 1.8f ); Text( "MARLOWE HOUSE", At( f0, 13, .34f, Pz + .75f ), f0.n, .62f, new Color( .95f, .92f, .82f ), "Georgia" );
	// ground floor glazing, canopy
	part = "x0"; Shop( f0, .9f, 7.7f, G, sh, 5f, 7.4f, .9f, .45f, "bronze", STONE, "lime", Z1 - .3f, 0 ); Shop( f0, 18.3f, 25.1f, G, sh, 18.6f, 21f, .9f, .45f, "bronze", STONE, "lime", Z1 - .3f, 0 ); Shop( f0, 11.2f, 14.8f, G, sh, 11.8f, 14.2f, 0, 0, "bronze", STONE, "lime", Z1 - .3f, 0 ); Screen( fw, D - 7.5f, D - .9f, -.18f, G, sh, .45f, G + 2.5f, 4, "bronze", STONE, "lime" ); foreach ( var (a, b, z, zt) in g3.Skip( 1 ) ) { Wn( fw, a, b, z, zt, "bronze", 3, T ); SL( fw, a, b, z, zt, "lime", 0 ); } foreach ( var (a, b, z, zt) in g2.Skip( 1 ) ) { Wn( fn, a, b, z, zt, "bronze", 5, T ); SL( fn, a, b, z, zt, "greystone", 0 ); }
	B( "bronze" ); OM( f0, PLAIN, "FTDLR", 10.6f, 15.4f, 0, 2.6f, G + 3.55f, G + 3.95f ); B( "lime" ); OM( f0, PLASTER, "FTD", 10.6f, 15.4f, 2.58f, 2.64f, G + 3.62f, G + 3.88f ); B( "emit" ); foreach ( float a in new[] { 11.6f, 13f, 14.4f } ) OM( f0, EMIT, "D", a - .15f, a + .15f, 1f, 1.3f, G + 3.54f, G + 3.56f ); Text( "MARLOWE HOUSE", At( f0, 13, 2.66f, G + 3.75f ), f0.n, .2f, new Color( .2f, .15f, .1f ), "Georgia" ); B( "darkpipe" ); foreach ( float a in new[] { 10.9f, 15.1f } ) Tube( METAL, At( f0, a, 2.4f, G + 3.95f ), At( f0, a, 0, G + 5.2f ), .02f, -1, 6 );
	Text( "CORNER UNIT TO LET", At( f0, 4.3f, .015f, sh + .22f ), f0.n, .24f, new Color( .2f, .16f, .1f ), "Georgia" ); DoorAt( 13, D - T / 2, G, 90, "metaldoor04a", FRAMEM, 0, new Color( .3f, .3f, .28f ), -95 ); DoorAt( W - T / 2, 17, G, 0, "metaldoor04a", FRAMEM, 0, new Color( .3f, .3f, .28f ), 95 );
	// floors
	string[] boards = { HERRING, BOARDS, OLDBOARDS }; var hole = (11.6f, 14.4f, yd + 1.4f, yd + .05f + CD); /* shaft of the lift, built by lifts.cs; the top ceiling stays closed */ var shaft = (8.9f, 11.4f, yd + .07f, yd + 2.1f); part = "i0"; B( "base" ); Tiles( ( a, b, c, e ) => Top( CHECK, a, b, c, e, G ), 8.5f, 17.5f, .05f, D - .02f, shaft ); B( "conc" ); Top( CONCR, .1f, 8.5f, .05f, D - .1f, G ); Top( CONCR, 17.5f, W - .1f, .05f, D - .1f, G );
	for ( int k = 1; k <= n; k++ ) { part = "i" + k / 4; B( "base" ); Tiles( ( a, b, c, e ) => Top( k == n ? BITUMEN : boards[k % 3], a, b, c, e, zf[k] ), .1f, W - .1f, .1f, D - .1f, k == n ? new[] { hole } : new[] { hole, shaft } ); if ( k < n ) { B( "rug0" ); Top( CLOTH, 8.2f, 17.8f, yc + .07f, yd - .06f, zf[k] + .004f ); } B( "ceil" ); Tiles( ( a, b, c, e ) => Under( SMOOTH, a, b, c, e, zf[k] - .3f ), .1f, W - .1f, .1f, D - .1f, k == n ? new[] { hole } : new[] { hole, shaft } ); }
	part = "core"; Core( Fr( 11.6f, yd + .05f, 0, -1 ), 2.8f, CD, zf, CONCR, "conc" );
	for ( int k = 0; k < n; k++ )
	{
		part = "i" + k / 4; float z = zf[k], c = zf[k + 1] - .02f, ce = zf[k + 1] - .3f, e = yd + .05f + CD + .1f; string[] tn = { "wall", "sage", "wall", "sky", "ochre" }; string a = tn[k % 5], b = tn[(k + 2) % 5]; bool fu = k == 4; if ( fu ) a = "paper2";
		Pn( 11.5f, e, 11.5f, yd, z, c, b, "hall" ); Pn( 14.5f, yd, 14.5f, e, z, c, a, "hall" ); Pn( 11.43f, e, 14.57f, e, z, c, "hall", b );
		// opening of the lift; doors, cab and buttons are built by lifts.cs
		Pn( 8.1f, yd, 11.57f, yd, z, c, "hall", b, (1.95f, .6f, 2.2f) ); Pn( 14.43f, yd, 17.9f, yd, z, c, "hall", a );
		CL( 10, 10.6f, ce, 0 ); CL( 16, 10.6f, ce, 0 ); if ( k > 0 ) Text( $"{k + 1}", V3( 15.6f, yd - .08f, z + 1.9f ), V3( 0, -1, 0 ), .42f, new Color( .25f, .2f, .14f ), "Georgia" ); P( FEX, 17.4f, yd - .22f, z + .9f, 90 );
		if ( k == 0 )
		{
			Pn( 8.5f, yc + 2.02f, 8.5f, .35f, z, c, b, "hall" ); Pn( 17.5f, .35f, 17.5f, yd, z, c, a, "hall" ); Pn( 8.1f, D - .35f, 8.1f, yd - .07f, z, c, b, "hall" ); Pn( 17.9f, yd - .07f, 17.9f, D - .35f, z, c, a, "hall" ); Letterboxes( Fr( 17.43f, 6f, -1, 0 ), 0, z + .9f, 9, 5 ); var de = Fr( 8.57f, 7f, 1, 0 ); B( "darkwood" ); OM( de, WOOD, "FLRT", 0, 2.6f, .9f, 1.5f, z, z + 1.05f ); P( OCHAIR, 9f, 5.7f, z, 0 ); foreach ( float y in new[] { 2.4f, 4f } ) P( ARM, 16.7f, y, z, 180 ); P( "coffeetablea", 15.4f, 3.2f, z, 0 ); Rug( 11.4f, 14.6f, 1.6f, 8.6f, z + .004f ); CL( 13, 3f, ce, 13, 1.8f, .3f ); CL( 13, 7f, ce, 0, 1, .3f ); CL( 4.4f, 5, ce, 11, 1.5f, .25f ); CL( 4.4f, 14, ce, 0, 1.4f, .25f ); CL( 21.6f, 5, ce, 11, 1.5f, .25f ); CL( 21.6f, 14, ce, 0, 1.4f, .25f ); CL( 13, 19.4f, ce );
			foreach ( float x in new[] { 9.4f, 10.4f, 15.6f, 16.6f } ) P( "metalwheelybin02", x, 20.6f, z, -90, .8f ); continue;
		}
		Pn( .35f, yc, W - .35f, yc, z, c, a, b, (9.05f, RH, RT), (16.25f, RH, RT) ); foreach ( var (s, w) in new[] { (9.05f, 95f), (16.25f, 95f) } ) Dr( .35f, yc, W - .35f, yc, s, z, "wooden_door_01c", 0, new Color( .5f, .42f, .36f ), "trim", -95 );
		Pn( 8.1f, yc, 8.1f, yd + .07f, z, c, "hall", b, (1f, RH, RT) ); Dr( 8.1f, yc, 8.1f, yd + .07f, 1f, z, "wooden_door_01c", 0, new Color( .5f, .42f, .36f ), "trim" ); Pn( 17.9f, yd + .07f, 17.9f, yc, z, c, "hall", a, (1f, RH, RT) ); Dr( 17.9f, yd + .07f, 17.9f, yc, 1f, z, "wooden_door_01c", 0, new Color( .5f, .42f, .36f ), "trim" );
		Pn( 13, .35f, 13, yc, z, c, a, a ); Pn( 13, e, 13, D - .35f, z, c, a, b ); Pn( 8.8f, yd, 8.8f, yd + 2.4f, z, c, "conc", b ); Pn( 8.8f, yd + 2.4f, 11.5f, yd + 2.4f, z, c, "conc", b );
		foreach ( int s in new[] { -1, 1 } )
		{	// mirrored rooms: bedroom at the street corner, bathroom inside, rear bedroom
			float M( float x ) => s < 0 ? x : W - x; void V( float x, float p, float q, string so, string si, params (float, float, float)[] o ) => Pn( M( x ), p, M( x ), q, z, c, s < 0 ? so : si, s < 0 ? si : so, o ); void H( float y, float p, float q, string so, string si, params (float s, float, float)[] o ) => Pn( MathF.Min( M( p ), M( q ) ), y, MathF.Max( M( p ), M( q ) ), y, z, c, so, si, o.Select( v => (s < 0 ? v.s : q - p - v.s, v.Item2, v.Item3) ).ToArray() );
			string t = s < 0 ? a : a, t2 = s < 0 ? b : a; bool fd = fu && s < 0; V( 3.7f, .35f, 4.9f, t, t ); H( 4.9f, .35f, 3.77f, t, t, (2.6f, RH, RT) ); Dr( MathF.Min( M( .35f ), M( 3.77f ) ), 4.9f, 99, 4.9f, s < 0 ? 2.6f : .82f, z, fd ? "wooden_door_01b" : null, 80 );
			V( 5.4f, 7.1f, yc, "tilew", t ); V( 7.9f, 7.1f, yc, t, "tilew" ); H( 7.1f, 5.33f, 7.97f, t, "tilew", (1.3f, RH, RT) ); Dr( MathF.Min( M( 5.33f ), M( 7.97f ) ), 7.1f, 99, 7.1f, s < 0 ? 1.3f : 1.34f, z, fd ? "wooden_door_01b" : null, 80 ); B( "base" ); Top( WHITETILE, MathF.Min( M( 5.47f ), M( 7.83f ) ), MathF.Max( M( 5.47f ), M( 7.83f ) ), 7.17f, yc - .07f, z + .004f );
			H( 16.4f, .35f, 4.37f, t2, t2, (3.3f, RH, RT) ); Dr( MathF.Min( M( .35f ), M( 4.37f ) ), 16.4f, 99, 16.4f, s < 0 ? 3.3f : .72f, z ); V( 4.3f, 16.33f, D - .35f, t2, t2 );
			if ( fd || k < 3 ) { P( TOILET, M( 5.98f ), 9.1f, z, s < 0 ? 0 : 180 ); P( SINK, M( 5.48f ), 8f, z, s < 0 ? 0 : 180 ); } Kitchen( s < 0 ? Fr( 3.6f, yc - .07f, 0, -1 ) : Fr( W - 3.6f - 1.7f, yc - .07f, 0, -1 ), s < 0 ? -2.6f : .1f, 2.6f + (s < 0 ? fd ? .95f : 1.6f : 1.4f), z, k % 2 == 0 ? "unitb" : "unit" ); Kitchen( s < 0 ? Fr( 12.93f, 21.4f, -1, 0 ) : Fr( 13.07f, 17.3f, 1, 0 ), 0, 3.2f, z, "unitg" );
			CL( M( 9.6f ), 3.6f, ce, k % 4 == (s < 0 ? 1 : 3) ? 17 : 0, 2f ); CL( M( 2f ), 2.6f, ce ); CL( M( 8f ), 18.4f, ce, k % 4 == (s < 0 ? 3 : 1) && k < 9 ? 17 : 0, 2f ); CL( M( 2.4f ), 13f, ce ); CL( M( 6.6f ), 8.3f, ce, 0, 1, .12f );
		}
		for ( int i = 0; i < 4; i++ ) Skirt( fs[i], T, ls[i] - T, -T, z );
		if ( fu )
		{	// furnished: fifth-floor corner flat over Market and Civic
			Flat(); Rug( 7.4f, 11.2f, 1.6f, 4.6f, z + .004f ); P( SOFA2, 9.3f, 5.3f, z, -90, 1.05f ); P( ARM, 12f, 3f, z, 180 ); P( "coffeetablea", 9.3f, 3.6f, z, 90 ); Kt( Pick( "tv" ), 9.8f, .8f, z, 90 ); P( TABLE, 1.4f, 7.2f, z, 90 ); foreach ( var (x, y, w) in new[] { (.95f, 6.4f, 90f), (1.9f, 6.4f, 90f), (.95f, 8f, -90f), (1.9f, 8f, -90f) } ) P( BENT, x, y, z, w ); P( "bed_frame_01", 1.6f, 2.5f, z, 0, .72f ); P( "wardrobe01", 1.2f, 4.4f, z, -90 ); P( "modern_shelving_wall_a1", 12.9f, 6.6f, z, 180 ); P( PIC2, 12.92f, 4.6f, z + 1.7f, 180, 1.4f ); P( PIC1, 3.79f, 2.2f, z + 1.6f, 0 ); P( RAD, 5f, .43f, z, 90 ); P( "fridge", 5.0f, 9.05f, z, -90 ); P( TUB, 7.46f, 8.76f, z, 90, .75f ); P( "microwave", 1.7f, 9.3f, z + .91f, -90 ); P( BENT, 12.2f, 8.4f, z, 160 );
		}
	}
	// penthouse: stair head and an empty glazed roof room
	{
		part = "pent"; float z = R, h = 3.4f; var ph = new[] { (Fr( 7, 9, 0, -1 ), 12f), (Fr( 19, 9, 1, 0 ), 9.4f), (Fr( 19, 18.4f, 0, 1 ), 12f), (Fr( 7, 18.4f, -1, 0 ), 9.4f) }; var po = new[] { new[] { (.8f, 3.4f, z + .7f, z + 2.7f), (6 - HW, 6 + HW, z + .02f, z + .02f + DH), (8.6f, 11.2f, z + .7f, z + 2.7f) }, new[] { (1f, 3.6f, z + .7f, z + 2.7f), (5.6f, 8.2f, z + .7f, z + 2.7f) }, Array.Empty<(float, float, float, float)>(), new[] { (1f, 3.6f, z + .7f, z + 2.7f), (5.6f, 8.2f, z + .7f, z + 2.7f) } };
		for ( int i = 0; i < 4; i++ ) { Wall( ph[i].Item1, ph[i].Item2, z - .02f, z + h, .25f, BRICK_E, SMOOTH, "buff", "wall", po[i] ); foreach ( var (a, b, lo, hi) in po[i] ) if ( b - a > 2 ) { Wn( ph[i].Item1, a, b, lo, hi, "bronze", 3, .25f ); SL( ph[i].Item1, a, b, lo, hi, "lime", 0 ); } }
		DoorAt( 13, 9.12f, z + .02f, 90, "metaldoor04a", FRAMEM, 0, new Color( .3f, .3f, .28f ), -95 ); B( "ceil" ); Under( SMOOTH, 7.1f, 18.9f, 9.1f, 18.3f, z + h - .15f ); B( "base" ); Top( BITUMEN, 7, 19, 9, 18.4f, z + h + .02f ); B( "lime" ); Sweep( PLASTER, new Vector2[] { new( 0, z + h - .2f ), new( .25f, z + h - .1f ), new( .25f, z + h + .12f ), new( -.25f, z + h + .2f ) }, new Vector2[] { new( 7, 9 ), new( 19, 9 ), new( 19, 18.4f ), new( 7, 18.4f ) }, true ); B( "conc" ); Tiles( ( a, b, c, e ) => Top( CONCR, a, b, c, e, z + .015f ), 7.2f, 18.8f, 9.2f, 18.2f, hole ); CL( 10, 13, z + h - .15f, 10, 1.4f ); CL( 16, 13, z + h - .15f );
		B( "black" ); float hy = yd + .05f + CD; Rail( V3( 11.55f, 13f, z ), V3( 11.55f, hy, z ), 1.05f, .16f ); Rail( V3( 14.45f, 13f, z ), V3( 14.45f, hy, z ), 1.05f, .16f ); Rail( V3( 11.55f, hy, z ), V3( 14.45f, hy, z ), 1.05f, .16f );
		B( "buff" ); OB( Fr( 13, 15.6f, 0, -1 ), BRICK_E, -2.4f, 2.4f, -2f, 2f, z + h, z + h + 3f ); B( "lime" ); OB( Fr( 13, 15.6f, 0, -1 ), PLASTER, -2.6f, 2.6f, -2.2f, 2.2f, z + h + 3f, z + h + 3.25f ); B( "pipe" ); Tube( METAL, V3( 13, 15.6f, z + h + 3.25f ), V3( 13, 15.6f, z + h + 9f ), .07f, .03f, 8 ); P( "aircon_unit_large_64x64_a", 3.6f, 14f, R, 0 ); P( "aircon_unit_large_64x64_a", 3.6f, 17f, R, 0 ); P( V4, 22, 17, R ); P( V1, 23, 5, R );
	}
	End();
}
Tower();


// ================= C3R4: Civic Parkade, five decks, x -319.9..-277.7, y -380.5..-326.5 =================
void Garage()
{
	if ( !Site( "C3 Civic Parkade", 0, 0, 0 ) ) return; const float x0 = -319.9f, x1 = -277.7f, y0 = -380.5f, y1 = -326.5f, H = 3.1f, rx0 = -285.2f, rx1 = -278.3f, rN = -341f, rL = 27.8f, rS = rN - rL; float Z( int k ) => G + k * H;
	float RZ( float s ) => s < 3 ? s * .0625f : s < rL - 3 ? .1875f + (s - 3) * .125f : H - (rL - s) * .0625f;   // 12.5 % ramp, eased at both ends
	var fS = Fr( x0, y0, 0, -1 ); var fN = Fr( x1, y1, 0, 1 ); var fW = Fr( x0, y1, -1, 0 ); var fE = Fr( x1, y0, 1, 0 ); float LX = x1 - x0, LY = y1 - y0; var h1 = (-319.7f, -315.85f, -380.15f, -377.35f); var h2 = (-281.75f, -277.9f, -380.15f, -377.35f); var hr = (rx0, rx1, rS, rN);
	string[] band = { "teal", "ochre", "oxide", "blue", "green" };
	for ( int k = 0; k <= 4; k++ )
	{
		part = "d" + k; float z = Z( k ); B( k == 4 ? "darkconc" : "conc" ); var holes = k == 0 ? Array.Empty<(float, float, float, float)>() : new[] { h1, h2, hr };
		for ( float x = x0; x < x1 - .1f; x += LX / 4 ) for ( float y = y0; y < y1 - .1f; y += LY / 5 ) { var hc = holes.Select( h => (MathF.Max( h.Item1, x ), MathF.Min( h.Item2, x + LX / 4 ), MathF.Max( h.Item3, y ), MathF.Min( h.Item4, y + LY / 5 )) ).Where( h => h.Item2 > h.Item1 && h.Item4 > h.Item3 ).ToArray(); Tiles( ( a, b, c, d ) => Top( CONCR, a, b, c, d, z ), x, x + LX / 4, y, y + LY / 5, hc ); if ( k > 0 ) Tiles( ( a, b, c, d ) => Under( CONCR, a, b, c, d, z - .3f ), x, x + LX / 4, y, y + LY / 5, hc ); }
		B( "conc" ); if ( k > 0 )
		{
			var fr = Fr( rx0, rN, 0, -1 ); OM( fr, CONCR, "F", 0, rx1 - rx0, -.1f, 0, z - .3f, z ); fr = Fr( rx0, rS, 0, -1 ); OM( fr, CONCR, "B", 0, rx1 - rx0, 0, .1f, z - .3f, z ); fr = Fr( rx0, rS, -1, 0 ); OM( fr, CONCR, "FBTD", -rL, 0, 0, .16f, z - .3f, z + 1f );
			foreach ( float y in new[] { -372f, -364.2f, -356.4f, -348.6f, -340.8f, -333f } ) OM( Fr( x0, y, 0, -1 ), CONCR, "FBD", .2f, (y > -340 ? LX : rx0 - x0) - .2f, -.2f, .2f, z - .64f, z - .29f ); if ( k == 4 ) { OB( Fr( rx0, rN, 0, -1 ), CONCR, 0, rx1 - rx0, -.16f, 0, z - .3f, z + 1f ); }
			// spandrels with a drip and two tension cables
			foreach ( var (f, l, a, b) in new[] { (fS, LX, 5.6f, LX - 5.6f), (fN, LX, 0f, LX), (fW, LY, 0f, LY - 3.4f), (fE, LY, 3.4f, LY) } ) { if ( f == fE ) continue; B( "greystone" ); OB( f, PLASTER, a, b, -.22f, 0, z - .5f, z + (k == 4 ? 1.15f : .95f) ); B( band[k] ); OM( f, PLAIN, "FT", a, b, 0, .03f, z - .5f, z - .32f ); B( "conc" ); }
		}
		else { foreach ( var (f, a, b) in new[] { (fS, 5.6f, LX - 5.6f), (fN, 0f, LX), (fW, 0f, 1.5f), (fW, 9f, LY - 3.4f) } ) { B( "greystone" ); OB( f, PLASTER, a, b, -.22f, 0, 42.6f, z + .95f ); } }
		if ( k < 4 )
		{	// columns, level colours, stall markings, lights
			foreach ( var (x, y) in new[] { -372f, -364.2f, -356.4f, -348.6f, -340.8f, -333f }.SelectMany( y => new[] { (-319.45f, y), (-302.9f, y), (-286f, y) } ).Where( q => q.Item2 != -333f && q != (-286f, -372f) ) ) { var f = Fr( x, y, 0, -1 ); B( "conc" ); OM( f, CONCR, "FBLR", -.25f, .25f, -.25f, .25f, z, z + H - .6f ); B( band[k] ); OM( f, PLAIN, "FBLR", -.258f, .258f, -.258f, .258f, z + 1.2f, z + 1.9f ); if ( x == -302.9f && y is -356.4f or -372f or -340.8f ) foreach ( int s in new[] { -1, 1 } ) Text( k == 0 ? "G" : $"{k}", V3( x + s * .27f, y, z + 1.55f ), V3( s, 0, 0 ), .4f, new Color( .95f, .95f, .92f ) ); }
			for ( float y = -369; y < -330; y += 7.8f ) foreach ( float x in new[] { -311.2f, -294.5f } ) { B( "alu" ); Bx( METAL, x - .7f, x + .7f, y - .07f, y + .07f, z + H - .4f, z + H - .3f ); B( "emit" ); Bx( EMIT, x - .66f, x + .66f, y - .05f, y + .05f, z + H - .43f, z + H - .4f ); } Li( -311.2f, -355, z + 1.7f, 26, 2.8f ); Li( -293, -351, z + 1.7f, 26, 2.8f );
		}
		B( "paint" ); float t = z + .006f; foreach ( var (sx, sy) in new[] { (-319.2f, -369.4f), (-308.1f, -369.4f), (-302.6f, -369.4f), (-291.3f, -366.8f) } ) { if ( k == 4 && sx > -310 ) continue; for ( float y = sy; y < -337f; y += 2.6f ) Top( PLAIN, sx, sx + 5, y - .05f, y + .05f, t ); }
		if ( k < 4 ) foreach ( var (x, y, s) in new[] { (-311.2f, -350f, 1f), (-311.2f, -362f, 1f), (-294.5f, -350f, -1f), (-294.5f, -362f, -1f) } ) { Top( PLAIN, x - .07f, x + .07f, y - .8f, y + .8f, t ); var tip = V3( x, y + s * 1.5f, t ); Face( PLAIN, s > 0 ? new[] { V3( x - .35f, y + .8f, t ), V3( x + .35f, y + .8f, t ), tip } : new[] { V3( x + .35f, y - .8f, t ), V3( x - .35f, y - .8f, t ), tip } ); }
	}
	// ramps, stacked against the east side
	for ( int k = 0; k < 4; k++ )
	{
		part = "ramp"; float z = Z( k ); var ss = new[] { 0f, 3f, 8.5f, 14f, 19.5f, rL - 3, rL }; for ( int i = 0; i + 1 < ss.Length; i++ )
		{
			float a = ss[i], b = ss[i + 1], za = z + RZ( a ), zb = z + RZ( b ), ya = rN - a, yb = rN - b, lo = k == 0 ? z - .1f : -1; float ua = k == 0 ? lo : za - .28f, ub = k == 0 ? lo : zb - .28f; B( "conc" );
			Quad( ROUGH, V3( rx0, yb, zb ), V3( rx1, yb, zb ), V3( rx1, ya, za ), V3( rx0, ya, za ) ); if ( k > 0 ) Quad( CONCR, V3( rx0, ya, ua ), V3( rx1, ya, ua ), V3( rx1, yb, ub ), V3( rx0, yb, ub ) ); foreach ( var (x, dx) in new[] { (rx0, .15f), (rx1 - .15f, .15f) } ) { float g = .9f; Quad( CONCR, V3( x, ya, ua ), V3( x, yb, ub ), V3( x, yb, zb + g ), V3( x, ya, za + g ) ); Quad( CONCR, V3( x + dx, yb, ub ), V3( x + dx, ya, ua ), V3( x + dx, ya, za + g ), V3( x + dx, yb, zb + g ) ); Quad( CONCR, V3( x, yb, zb + g ), V3( x + dx, yb, zb + g ), V3( x + dx, ya, za + g ), V3( x, ya, za + g ) ); if ( i == 0 ) Quad( CONCR, V3( x + dx, ya, za ), V3( x, ya, za ), V3( x, ya, za + g ), V3( x + dx, ya, za + g ) ); if ( i == ss.Length - 2 ) Quad( CONCR, V3( x, yb, zb ), V3( x + dx, yb, zb ), V3( x + dx, yb, zb + g ), V3( x, yb, zb + g ) ); }
			float m = (rx0 + rx1) / 2; B( "ypaint" ); Quad( PLAIN, V3( m - .06f, yb, zb + .008f ), V3( m + .06f, yb, zb + .008f ), V3( m + .06f, ya, za + .008f ), V3( m - .06f, ya, za + .008f ) );
		}
		if ( k == 0 ) { B( "conc" ); OM( Fr( rx0, rS, 0, -1 ), CONCR, "F", 0, rx1 - rx0, -.1f, 0, z, z + H - .3f ); }
		B( "emit" ); foreach ( float s in new[] { 7f, 14f, 21f } ) if ( k < 3 ) Bx( EMIT, rx1 - .35f, rx1 - .3f, rN - s - .6f, rN - s + .6f, z + RZ( s ) + 2f, z + RZ( s ) + 2.1f );
	}
	// east wall: brick with tall barred slots following the ramps
	{
		part = "east"; var o = new List<(float, float, float, float)>(); for ( float a = 5.5f; a < LY - 2; a += 3.9f ) for ( int k = 0; k < 4; k++ ) o.Add( (a, a + 1.5f, Z( k ) + 1.35f, Z( k ) + 2.65f) ); Wall( fE, LY, 42.6f, Z( 4 ) + 1.15f, .3f, BRICK_E, CONCR, "base", "conc", o.ToArray() ); B( "black" ); foreach ( var (a0, a1, lo, hi) in o ) for ( float a = a0 + .25f; a < a1; a += .25f ) OM( fE, METAL, "FBLR", a - .015f, a + .015f, -.17f, -.13f, lo, hi ); Coping( new Vector2[] { new( x1, y0 ), new( x1, y1 ) }, Z( 4 ) + 1.15f, "greystone", PLASTER, .3f );
	}
	// brick stair towers on both Granite corners
	foreach ( int s in new[] { -1, 1 } )
	{
		part = s < 0 ? "sw" : "se"; float T4 = Z( 4 ) + 3.1f, ox = s < 0 ? x0 : x1 - 5.6f, fx = s < 0 ? -314.4f : -283.2f, land = s < 0 ? -315.17f : -282.43f; var zf = Enumerable.Range( 0, 5 ).Select( Z ).ToArray(); Core( s < 0 ? Fr( -314.5f, -380.15f, 1, 0 ) : Fr( -283.1f, -377.35f, -1, 0 ), 2.8f, 5.2f, zf, CONCR, "conc" );
		var so = new List<(float, float, float, float)> { (land - ox - .6f, land - ox + .6f, G, G + 2.5f) }; for ( int k = 0; k < 5; k++ ) if ( k > 0 ) so.Add( (land - ox - .5f, land - ox + .5f, Z( k ) + 1f, Z( k ) + 2.4f) ); Wall( Fr( ox, y0, 0, -1 ), 5.6f, 42.6f, T4, .3f, BRICK_E, SMOOTH, "base", "hall", so.ToArray() ); foreach ( var (a, b, lo, hi) in so.Skip( 1 ) ) { Wn( Fr( ox, y0, 0, -1 ), a, b, lo, hi, "bronze", 3, .3f ); SL( Fr( ox, y0, 0, -1 ), a, b, lo, hi, "greystone", 0 ); }
		var outer = s < 0 ? Fr( x0, y0 + 3.4f, -1, 0 ) : Fr( x1, y0, 1, 0 ); if ( s < 0 ) Wall( outer, 3.4f, 42.6f, T4, .2f, BRICK_E, SMOOTH, "base", "hall" ); else { Wall( outer, 3.4f, Z( 4 ) + 1.1f, T4, .2f, BRICK_E, SMOOTH, "base", "hall" ); } Wall( Fr( ox + 5.6f, y0 + 3.4f, 0, 1 ), 5.6f, G - .1f, T4, .25f, BRICK_E, SMOOTH, "base", "hall" );
		var inner = s < 0 ? Fr( fx, y0, 1, 0 ) : Fr( fx, y0 + 3.4f, -1, 0 ); Wall( inner, 3.4f, G - .1f, T4, .15f, BRICK_E, SMOOTH, "base", "hall", Enumerable.Range( 0, 5 ).Select( k => (1.05f, 2.35f, Z( k ), Z( k ) + 2.4f) ).ToArray() );
		B( "base" ); Top( BITUMEN, ox, ox + 5.6f, y0, y0 + 3.4f, T4 - .05f ); B( "ceil" ); Under( SMOOTH, ox + .1f, ox + 5.5f, y0 + .1f, y0 + 3.3f, T4 - .3f ); Coping( new Vector2[] { new( ox, y0 ), new( ox + 5.6f, y0 ), new( ox + 5.6f, y0 + 3.4f ), new( ox, y0 + 3.4f ) }, T4, "greystone", PLASTER, .25f, .06f, true ); for ( int k = 0; k < 5; k++ ) { CL( land, -378.8f, k == 4 ? T4 - .3f : Z( k + 1 ) - .3f ); Text( k == 4 ? "ROOF" : k == 0 ? "GROUND" : $"LEVEL {k}", V3( fx + (s < 0 ? .02f : -.02f), y0 + 1.7f, Z( k ) + 2.62f ), V3( s < 0 ? 1 : -1, 0, 0 ), .16f, new Color( .95f, .93f, .85f ) ); } Li( land, -378.8f, Z( 2 ) + 1.8f, 11, 1.4f );
		Text( "STAIRS", V3( land, y0 - .02f, G + 2.75f ), V3( 0, -1, 0 ), .2f, new Color( .95f, .93f, .85f ) );
	}
	// Civic Avenue entrance: island, raised barriers, ticket posts, height bar
	{
		part = "gate"; float yc = -331.75f; B( "conc" ); Bx( CONCR, -318.4f, -314.2f, yc - .35f, yc + .35f, G - .05f, G + .15f ); foreach ( var (x, y, d) in new[] { (-316.6f, yc - .1f, -1f), (-315.2f, yc + .1f, 1f) } ) { B( "yellow" ); Bx( METAL, x - .17f, x + .17f, y - .14f, y + .14f, G + .15f, G + 1.15f ); B( "paint" ); var a = V3( x + .22f, y, G + 1.0f ); Bar( METAL, a, a + V3( 0, d * .45f, 1.35f ), .05f, .09f ); }
		P( "ticket_machine", -318.1f, yc + .02f, G + .15f, -90, .8f ); B( "bronze" ); OB( fW, PLAIN, 1.3f, 9.2f, 0, .2f, Z( 1 ) - .5f, Z( 1 ) + .95f ); Text( "CIVIC PARKADE", V3( x0 - .22f, yc, Z( 1 ) + .45f ), V3( -1, 0, 0 ), .55f, new Color( .97f, .95f, .88f ) ); Text( "PUBLIC PARKING  24 H", V3( x0 - .22f, yc, Z( 1 ) - .1f ), V3( -1, 0, 0 ), .24f, new Color( .95f, .8f, .3f ) );
		B( "yellow" ); Tube( METAL, V3( x0 - .4f, yc - 3.4f, G + 2.45f ), V3( x0 - .4f, yc + 3.4f, G + 2.45f ), .05f, -1, 8 ); Text( "MAX HEIGHT 2.4 m", V3( x0 - .46f, yc, G + 2.45f ), V3( -1, 0, 0 ), .09f, new Color( .05f, .05f, .05f ) ); B( "black" ); foreach ( float y in new[] { yc - 3f, yc + 3f } ) Bar( METAL, V3( x0 - .4f, y, G + 2.5f ), V3( x0 - .15f, y, Z( 1 ) - .4f ), .02f, .02f );
		foreach ( float y in new[] { -335.6f, -327.9f } ) { B( "yellow" ); Tube( METAL, V3( x0 - .35f, y, 43 ), V3( x0 - .35f, y, G + 1f ), .09f, -1, 10 ); } P( NOENTRY, x0 - .3f, -327.4f, 43.15f, 180 ); P( FIVE, -314f, -336.4f, G, 180, .8f );
		foreach ( int f in new[] { 0, 1 } ) { B( "blue" ); var fr = f == 0 ? Fr( x0, y0 + 3.4f, -1, 0 ) : Fr( x0, y0, 0, -1 ); float a = f == 0 ? 1.7f : 2.2f; OB( fr, PLAIN, a - 1.05f, a + 1.05f, 0, .15f, Z( 4 ) - .4f, Z( 4 ) + 2.2f ); Text( "P", At( fr, a, .17f, Z( 4 ) + .9f ), fr.n, 1.6f, Color.White ); }
		Text( "ROOF DECK - SPACE TO LET", V3( -312f, -326.74f, Z( 4 ) + .6f ), V3( 0, -1, 0 ), .3f, new Color( .2f, .2f, .2f ) );
	}
	var cars = new (string id, float x, float y, int k, float r, float g, float b, float w)[] { ("vista_car", -316.6f, -352.5f, 0, .5f, .06f, .05f, 180), ("vista_van", -316.5f, -360.3f, 0, .85f, .85f, .83f, 0), ("vista_car", -305.6f, -357.7f, 0, .12f, .2f, .35f, 180), ("vista_pickup", -300f, -347.3f, 0, .25f, .27f, .28f, 0), ("vista_car", -288.8f, -355.1f, 0, .7f, .7f, .68f, 180), ("vista_car", -316.6f, -344.7f, 1, .15f, .16f, .17f, 0), ("vista_car", -305.6f, -365.5f, 1, .62f, .55f, .4f, 0), ("vista_van", -300f, -360.3f, 1, .2f, .33f, .3f, 180), ("vista_car", -288.8f, -344.7f, 1, .3f, .04f, .08f, 0), ("vista_car", -316.6f, -365.5f, 2, .75f, .76f, .78f, 180), ("vista_pickup", -300f, -355.1f, 2, .42f, .1f, .06f, 0), ("vista_car", -305.6f, -342.1f, 3, .08f, .15f, .12f, 180) };
	foreach ( var c in cars ) { part = "park"; P( c.id, c.x, c.y, Z( c.k ) + .01f, c.w, 1, true, new Color( c.r, c.g, c.b ) ); }
	P( FEX, -302.6f, -348.3f, G + .9f, -90 ); foreach ( var (x, y) in new[] { (-303f, -372f), (-303f, -338f) } ) { part = "roof"; float z = Z( 4 ); B( "darkpipe" ); Tube( METAL, V3( x, y, z ), V3( x, y, z + 4.6f ), .06f, -1, 8 ); OB( Fr( x, y, 0, -1 ), METAL, -.8f, .8f, -.14f, .14f, z + 4.6f, z + 4.7f ); B( "emit" ); Bx( EMIT, x - .75f, x + .75f, y - .1f, y + .1f, z + 4.58f, z + 4.6f ); }
	End();
}
Garage();

// ================= C3R4: Foundry Point construction site =================
void Works()
{
	if ( !Site( "C3 Foundry Point site", 0, 0, 0 ) ) return; const float x0 = -267.5f, x1 = -240.5f, y0 = -337.5f, y1 = -303.1f, sx = -255.4f, sy = -327.3f; float[] L = { 43.2f, 47f, 50.6f, 54.2f, 57.8f }; const float bx = 6.75f, by = 6.88f, yp = y0 + 3 * by; var hs = (sx, sx + 2.8f, sy + 1.35f, sy + 5.6f); var hl = (sx + 3.05f, sx + 5.65f, sy, sy + 5.6f);
	part = "ground"; B( "base" ); Tiles( ( a, b, c, d ) => { for ( float x = a; x < b - .01f; x += 12 ) for ( float y = c; y < d - .01f; y += 12 ) Top( GRAVEL, x, MathF.Min( x + 12, b ), y, MathF.Min( y + 12, d ), 43.06f ); }, -319.8f, -237.6f, y0 - 42.9f, -299.6f, (-319.8f, -277.5f, y0 - 42.9f, -326.4f), (x0, x1, y0, y1) ); Top( DIRT, -273, -242, -376, -345, 43.075f );
	for ( int k = 0; k <= 4; k++ )
	{
		part = "s" + k; float z = L[k], ye = k == 4 ? yp : y1; B( "conc" ); var hh = k == 0 ? new[] { hl } : new[] { hs, hl }; Tiles( ( a, b, c, d ) => Top( k % 2 == 0 ? CONCR : ROUGH, a, b, c, d, z ), x0, x1, y0, ye, hh ); if ( k > 0 ) Tiles( ( a, b, c, d ) => Under( ROUGH, a, b, c, d, z - .26f ), x0, x1, y0, ye, hh ); foreach ( var (f, l) in new[] { (Fr( x0, y0, 0, -1 ), x1 - x0), (Fr( x1, y0, 1, 0 ), ye - y0), (Fr( x1, ye, 0, 1 ), x1 - x0), (Fr( x0, ye, -1, 0 ), ye - y0) } ) OM( f, ROUGH, "F", 0, l, -.1f, 0, k == 0 ? 42.8f : z - .26f, z ); if ( k == 0 ) Top( CONCR, hl.Item1, hl.Item2, hl.Item3, hl.Item4, 43.06f );
		for ( int i = 0; i <= 4; i++ ) for ( int j = 0; j <= 5; j++ )
			{
				float x = Math.Clamp( x0 + i * bx, x0 + .3f, x1 - .3f ), y = Math.Clamp( y0 + j * by, y0 + .3f, y1 - .3f ); var f = Fr( x, y, 0, -1 ); if ( k == 4 && y > yp - .1f || i == 2 && j == 2 ) continue; float top = k == 4 ? z + (j == 0 ? 2.9f : .12f) : L[k + 1] - .25f; if ( k == 3 && y > yp + 7 ) top = z + 2.2f; B( "conc" ); OM( f, ROUGH, "FBLRT", -.25f, .25f, -.25f, .25f, z, top );
				if ( k == 4 || k == 3 && y > yp + 7 ) { B( "rust" ); foreach ( float u in new[] { -.18f, 0, .18f } ) foreach ( float v in new[] { -.18f, .18f } ) Bar( METAL, V3( x + u, y + v, top ), V3( x + u, y + v, top + .95f ), .022f, .022f ); OM( f, METAL, "FBLR", -.2f, .2f, -.2f, .2f, top + .35f, top + .375f ); } else if ( k > 0 && k < 4 && i % 4 != 0 ) { B( "conc" ); OM( f, ROUGH, "FBLRD", -.7f, .7f, -.7f, .7f, L[k + 1] - .4f, L[k + 1] - .25f ); }
			}
		// guard rails on the open south and east edges
		B( "yellow" ); if ( k > 0 ) foreach ( var (a, b) in new[] { (V3( x0, y0 + .1f, z ), V3( -262.4f, y0 + .1f, z )), (V3( -259.4f, y0 + .1f, z ), V3( x1, y0 + .1f, z )), (V3( x1 - .1f, y0, z ), V3( x1 - .1f, ye, z )), (V3( x1, ye - .1f, z ), V3( x0, ye - .1f, z )) } ) { if ( a.y > ye - .2f && a.x == x1 && k < 4 ) continue; Rail( a, b, 1.1f, 2.4f, true ); }
		if ( k > 0 ) { B( "yellow" ); Rail( V3( sx + 3.05f, sy - .05f, z ), V3( sx + 5.65f, sy - .05f, z ), 1.1f, .3f, true ); }
		if ( k < 4 ) foreach ( var (x, y) in new[] { (x0 + 7, y0 + 9f), (x1 - 7, y1 - 9f) } ) { B( "black" ); Bar( METAL, V3( x, y, L[k + 1] - .27f ), V3( x, y, L[k + 1] - .6f ), .02f, .02f ); B( "emit" ); Bx( EMIT, x - .6f, x + .6f, y - .05f, y + .05f, L[k + 1] - .68f, L[k + 1] - .6f ); if ( k % 2 == 0 && x < -255 || k % 2 == 1 && x > -255 ) Li( x, y, L[k + 1] - 1f, 22, 1.8f ); }
	}
	part = "core"; Core( Fr( sx, sy, 0, -1 ), 2.8f, 5.6f, L, ROUGH, "conc" ); foreach ( var (a, b, c, d) in new[] { (sx - .22f, sx, sy, sy + 5.8f), (sx + 2.8f, sx + 3.05f, sy, sy + 5.8f), (sx + 5.65f, sx + 5.87f, sy, sy + 5.8f), (sx - .22f, sx + 5.87f, sy + 5.6f, sy + 5.82f) } ) { B( "conc" ); Bx( ROUGH, a, b, c, d, L[0] - .6f, L[4] + 1.15f ); }
	// falsework: plywood deck on props where the next pour goes
	part = "false"; B( "ply" ); Bx( PLY, x0, x1, yp, yp + 7, L[4] - .3f, L[4] - .26f ); B( "darkwood" ); for ( float y = yp + .4f; y < yp + 7; y += 1.2f ) Bx( WOODA, x0, x1, y - .05f, y + .05f, L[4] - .48f, L[4] - .3f ); B( "orange" ); for ( float x = x0 + 1; x < x1; x += 2.1f ) for ( float y = yp + .4f; y < yp + 7; y += 2.4f ) Tube( METAL, V3( x, y, L[3] ), V3( x, y, L[4] - .48f ), .035f, -1, 5, false ); B( "rust" ); for ( float x = x0 + .4f; x < x1; x += .8f ) Bar( METAL, V3( x, yp - .1f, L[4] - .2f ), V3( x, yp + 6.8f, L[4] - .2f ), .02f, .02f ); for ( float y = yp + .3f; y < yp + 7; y += .8f ) Bar( METAL, V3( x0 + .1f, y, L[4] - .18f ), V3( x1 - .1f, y, L[4] - .18f ), .02f, .02f );
	// scaffolding on the Market Street and west faces
	void Scaffold( (Vector3 o, Vector3 u, Vector3 n) f, float len, float top )
	{
		int m = (int)MathF.Round( len / 2.4f ); float st = len / m; B( "alu" ); var lifts = new[] { L[0] + 1.9f, L[1], L[1] + 1.8f, L[2], L[2] + 1.8f, L[3], L[3] + 1.8f, L[4] }.Where( z => z < top ).ToArray();
		for ( int i = 0; i <= m; i++ ) foreach ( float d in new[] { .2f, 1.4f } ) { Tube( METAL, At( f, i * st, d, 43.08f ), At( f, i * st, d, top ), .026f, -1, 5, false ); OM( f, METAL, "FLRT", i * st - .08f, i * st + .08f, d - .08f, d + .08f, 43.05f, 43.09f ); }
		foreach ( float z in lifts ) { bool main = L.Contains( z ); B( "alu" ); foreach ( float d in new[] { .2f, 1.4f } ) { Tube( METAL, At( f, -.2f, d, z - .08f ), At( f, len + .2f, d, z - .08f ), .024f, -1, 5, false ); if ( main && d > 1 ) foreach ( float r in new[] { .55f, 1.05f } ) Tube( METAL, At( f, -.2f, d, z + r ), At( f, len + .2f, d, z + r ), .024f, -1, 5, false ); } for ( int i = 0; i <= m; i++ ) Tube( METAL, At( f, i * st, .1f, z - .13f ), At( f, i * st, 1.5f, z - .13f ), .024f, -1, 5, false ); if ( main ) { B( "ply" ); for ( int b = 0; b < 5; b++ ) OM( f, WOODA, "FBTDLR", -.1f, len + .1f, .02f + b * .28f, .28f + b * .28f, z - .045f, z ); OM( f, WOODA, "FBT", -.1f, len + .1f, 1.42f, 1.45f, z, z + .16f ); } }
		B( "alu" ); for ( int i = 0; i < m; i += 3 ) for ( int j = 0; j + 1 < lifts.Length; j++ ) Tube( METAL, At( f, (i + j % 2) * st, 1.45f, lifts[j] ), At( f, (i + 1 - j % 2) * st, 1.45f, lifts[j + 1] ), .022f, -1, 5, false );
	}
	part = "scafN"; var sn = Fr( x1, y1, 0, 1 ); Scaffold( sn, x1 - x0, L[3] + 2.4f ); B( "hoard" ); OB( sn, METAL, 7, 20, 1.5f, 1.54f, L[2] - .1f, L[2] + 3f ); Text( "FOUNDRY POINT", At( sn, 13.5f, 1.56f, L[2] + 1.95f ), sn.n, .85f, new Color( .95f, .93f, .85f ) ); Text( "HOMES + STUDIOS  ·  FLOORS OPEN TO FIT OUT", At( sn, 13.5f, 1.56f, L[2] + .75f ), sn.n, .32f, new Color( .95f, .7f, .2f ) ); part = "scafW"; Scaffold( Fr( x0, y1, -1, 0 ), y1 - y0, L[4] + 1.3f );
	// goods hoist on the south edge
	part = "hoist"; B( "crane" ); foreach ( float u in new[] { -.3f, .3f } ) foreach ( float v in new[] { -.3f, .3f } ) Bar( METAL, V3( -263.4f + u, y0 - 1.1f + v, 43.1f ), V3( -263.4f + u, y0 - 1.1f + v, L[4] + 3f ), .06f, .06f ); for ( float z = 43.3f; z < L[4] + 2.8f; z += .9f ) { foreach ( float v in new[] { -.3f, .3f } ) { Bar( METAL, V3( -263.7f, y0 - 1.1f + v, z ), V3( -263.1f, y0 - 1.1f + v, z + .8f ), .025f, .025f ); Bar( METAL, V3( -263.4f + v, y0 - 1.4f, z ), V3( -263.4f + v, y0 - .8f, z + .8f ), .025f, .025f ); } }
	{ var hf = Fr( -262.4f, y0 - .05f, 0, -1 ); float z = L[1]; B( "crane" ); OB( hf, METAL, 0, 3f, .05f, 2.1f, z - .15f, z ); Rail( V3( -262.4f, y0 - 2.1f, z ), V3( -259.4f, y0 - 2.1f, z ), 1.1f, .3f, true ); Rail( V3( -262.35f, y0 - .1f, z ), V3( -262.35f, y0 - 2.1f, z ), 1.1f, .3f, true ); Rail( V3( -259.45f, y0 - .1f, z ), V3( -259.45f, y0 - 2.1f, z ), 1.1f, .3f, true ); foreach ( float a in new[] { .05f, 2.95f } ) foreach ( float d in new[] { .1f, 2.05f } ) Bar( METAL, At( hf, a, d, z ), At( hf, a, d, z + 2.3f ), .06f, .06f ); OB( hf, METAL, 0, 3f, .05f, 2.1f, z + 2.3f, z + 2.36f ); B( "yellow" ); foreach ( int k in new[] { 2, 3, 4 } ) Rail( V3( -262.4f, y0 + .1f, L[k] ), V3( -259.4f, y0 + .1f, L[k] ), 1.1f, .5f, true ); }
	// tower crane
	{
		part = "crane"; float cx = -282, cy = -313, h = 33, b = .8f; B( "conc" ); Bx( ROUGH, cx - 2.6f, cx + 2.6f, cy - 2.6f, cy + 2.6f, 42.8f, 43.9f ); B( "crane" ); void Lat( Vector3 a, Vector3 e, float w, float step, bool tri ) { var dir = (e - a).Normal; float len = (e - a).Length; var u = MathF.Abs( dir.z ) > .9f ? V3( 1, 0, 0 ) : V3( 0, 1, 0 ); var v = MathF.Abs( dir.z ) > .9f ? V3( 0, 1, 0 ) : V3( 0, 0, 1 ); var cs = tri ? new[] { u * -w, u * w, v * w * 1.8f } : new[] { u * -w - v * w, u * w - v * w, u * w + v * w, u * -w + v * w }; foreach ( var c in cs ) Bar( METAL, a + c, e + c, .13f, .13f ); int m = (int)(len / step); for ( int i = 0; i < m; i++ ) for ( int j = 0; j < cs.Length; j++ ) { var p = a + dir * (i * len / m); var q = a + dir * ((i + 1) * len / m); var c1 = cs[j]; var c2 = cs[(j + 1) % cs.Length]; Bar( METAL, p + c1, q + c2, .06f, .06f ); Bar( METAL, q + c1, q + c2, .06f, .06f ); } }
		float t = 43.9f + h; Lat( V3( cx, cy, 43.9f ), V3( cx, cy, t ), b, 1.7f, false ); OB( Fr( cx, cy, 0, -1 ), METAL, -1.3f, 1.3f, -1.3f, 1.3f, t, t + .5f ); Lat( V3( cx + 1, cy, t + 1 ), V3( cx + 42, cy, t + 1 ), .6f, 2.1f, true ); Lat( V3( cx - 1, cy, t + 1 ), V3( cx - 14, cy, t + 1 ), .6f, 2.1f, true ); Lat( V3( cx, cy, t + .5f ), V3( cx, cy, t + 7 ), .5f, 1.6f, false ); B( "black" ); foreach ( var (a, z) in new[] { (26f, 2f), (40f, 2f), (-13f, 2f) } ) Bar( METAL, V3( cx, cy, t + 7 ), V3( cx + a, cy, t + z ), .05f, .05f ); B( "conc" ); for ( int i = 0; i < 4; i++ ) Bx( ROUGH, cx - 13.6f + i * .85f, cx - 12.85f + i * .85f, cy - .7f, cy + .7f, t - 1.4f, t + 1.1f );
		B( "white" ); OB( Fr( cx + 1.6f, cy - 1.7f, 0, -1 ), METAL, -.9f, .9f, -.75f, .75f, t - .6f, t + 1.6f ); B( "glass" ); OM( Fr( cx + 1.6f, cy - 1.7f, 0, -1 ), GLASS, "FLR", -.93f, .93f, -.4f, .78f, t + .3f, t + 1.4f ); B( "black" ); Bar( METAL, V3( cx + 22, cy, t + .8f ), V3( cx + 22, cy, 64.2f ), .03f, .03f ); B( "yellow" ); Tube( METAL, V3( cx + 22, cy, 63.6f ), V3( cx + 22, cy, 64.2f ), .22f, .08f, 8 ); foreach ( int s in new[] { -1, 1 } ) Bar( METAL, V3( cx + 22, cy, 63.6f ), V3( cx + 22 + s * 1.4f, cy, 62.1f ), .02f, .02f ); B( "rust" ); for ( int i = 0; i < 8; i++ ) Bar( METAL, V3( cx + 19, cy - .2f + i % 4 * .12f, 61.9f + i / 4 * .1f ), V3( cx + 25, cy - .2f + i % 4 * .12f, 61.9f + i / 4 * .1f ), .06f, .06f );
	}
	// site cabins, two storeys, against the parkade
	for ( int i = 0; i < 5; i++ )
	{
		part = "cabins"; int up = i / 3; float cx = -318.6f + (i % 3) * 6.35f, cz = 43.25f + up * 2.75f; var f = Fr( cx + 6.1f, -323.1f, 0, 1 ); string st = i % 2 == 0 ? "cabin" : "hoard"; var ops = new[] { (1.0f, 2.1f, cz + .1f, cz + 2.3f), (3.1f, 5.1f, cz + 1f, cz + 2.1f) }; Wall( f, 6.1f, cz, cz + 2.65f, .1f, METAL, SMOOTH, st, "wall", ops ); Wall( Fr( cx, -325.6f, 0, -1 ), 6.1f, cz, cz + 2.65f, .1f, METAL, SMOOTH, st, "wall" ); Wall( Fr( cx, -323.1f, -1, 0 ), 2.5f, cz, cz + 2.65f, .1f, METAL, SMOOTH, st, "wall" ); Wall( Fr( cx + 6.1f, -325.6f, 1, 0 ), 2.5f, cz, cz + 2.65f, .1f, METAL, SMOOTH, st, "wall" );
		B( "darkconc" ); Bx( RUBBER, cx, cx + 6.1f, -325.6f, -323.1f, cz, cz + .1f ); B( st ); Bx( CORR, cx - .05f, cx + 6.15f, -325.65f, -323.05f, cz + 2.6f, cz + 2.7f ); B( "white" ); foreach ( float a in new[] { 0f, 5.98f } ) OM( f, METAL, "FLR", a, a + .12f, 0, .03f, cz, cz + 2.65f ); Wn( f, 3.1f, 5.1f, cz + 1f, cz + 2.1f, "white", 6, .1f, false ); CL( cx + 3, -324.3f, cz + 2.58f ); B( "alu" ); OM( Fr( cx + 5.1f, -323.05f, 0, 1 ), METAL, "FBLRT", -.02f, .02f, -1.05f, 0, cz + .1f, cz + 2.3f );
		if ( i == 0 ) { P( "office_desk", cx + 1.2f, -324.6f, cz + .1f, 90 ); P( OCHAIR, cx + 1.2f, -323.9f, cz + .1f, -100 ); P( MON, cx + 1.2f, -324.9f, cz + .92f, 90 ); } if ( i == 1 ) { P( LOCKERS, cx + .5f, -324.55f, cz + .1f, 0 ); P( BENT, cx + 3f, -324.8f, cz + .1f, 90 ); P( TABLE, cx + 3f, -324f, cz + .1f, 90, .8f ); }
	}
	Li( -309, -322.4f, 46.6f, 14, 1.4f ); part = "cabins"; B( "alu" ); OB( Fr( -318.6f, -323.05f, 0, -1 ), METAL, 0, 12.5f, -1.15f, 0, 45.88f, 45.95f ); Rail( V3( -318.6f, -321.95f, 45.95f ), V3( -307.3f, -321.95f, 45.95f ), 1.1f, .3f, true ); Rail( V3( -318.6f, -323f, 45.95f ), V3( -318.6f, -321.95f, 45.95f ), 1.1f, .3f, true ); foreach ( float x in new[] { -318.5f, -312.4f, -306.2f } ) Bar( METAL, V3( x, -322f, 43.06f ), V3( x, -322f, 45.9f ), .08f, .08f ); Flight( Fr( -302.44f, -321.95f, 1, 0 ), -1.1f, 0, 43.06f, 15, .1927f, .26f, METAL, "alu" ); Rail( V3( -302.44f, -321.95f, 43.2f ), V3( -306.08f, -321.95f, 45.95f ), 1f, .4f );
	// hoardings and gates
	void Hoard( float ax, float ay, float bx2, float by2, string txt = null )
	{
		part = "hoard"; var e = new Vector2( bx2 - ax, by2 - ay ); float l = e.Length; e /= l; var f = Fr( ax, ay, e.y, -e.x ); B( "hoard" ); OM( f, METAL, "FLR", 0, l, -.03f, 0, 43.12f, 45.45f ); B( "ply" ); OM( f, PLY, "B", 0, l, -.03f, 0, 43.12f, 45.45f ); B( "white" ); OM( f, PLAIN, "F", 0, l, -.02f, .004f, 43.12f, 43.5f ); OM( f, WOODA, "FBTD", -.02f, l + .02f, -.1f, .06f, 45.45f, 45.52f ); B( "ply" ); for ( float a = .1f; a < l; a += 2.44f ) { OM( f, WOODA, "BLR", a - .05f, a + .05f, -.13f, -.03f, 43.05f, 45.45f ); Bar( WOODA, At( f, a, -.1f, 44.9f ), At( f, a, -1.2f, 43.08f ), .05f, .08f ); }
		for ( float a = 1.22f; a < l; a += 2.44f ) { B( "black" ); OM( f, PLAIN, "F", a - .004f, a + .004f, 0, .002f, 43.5f, 45.45f ); } if ( txt != null ) Text( txt, At( f, l / 2, .02f, 44.6f ), f.n, .5f, new Color( .93f, .92f, .86f ) );
	}
	Hoard( -319.85f, -299.6f, -319.85f, -326.3f, "FOUNDRY POINT" ); Hoard( -300.2f, -299.6f, -319.85f, -299.6f, "CONSIDERATE BUILDERS" ); Hoard( -237.6f, -299.6f, -292.4f, -299.6f, "FOUNDRY POINT   COMING SOON   62 HOMES + STUDIOS" ); Hoard( -237.6f, -380.4f, -237.6f, -299.6f, "HARLAN & SONS CONTRACTORS" ); Hoard( -277.5f, -380.4f, -260.2f, -380.4f, "FOUNDRY POINT" ); Hoard( -252.3f, -380.4f, -237.6f, -380.4f );
	foreach ( var (gx, gy, s, w) in new[] { (-300.1f, -299.9f, -1f, 80f), (-292.5f, -299.9f, -1f, 100f), (-260.1f, -380.1f, 1f, 80f), (-252.4f, -380.1f, 1f, 100f) } ) { float a = (w - 90) * MathF.PI / 180; P( LINK, gx + (gx is -300.1f or -260.1f ? .4f : -.4f), gy + s * 1.7f, 43.08f, gx is -300.1f or -260.1f ? 10 * s : -10 * s ); }
	P( "constructionzonesign", -292.2f, -299.5f, 44.8f, 90 ); P( "dangersign01", -291.4f, -299.5f, 44.8f, 90 ); P( "constructionzonesign", -260.6f, -380.5f, 44.8f, -90 ); P( "dangersign01", -251.8f, -380.5f, 44.8f, -90 );
	// materials and plant, kept to the edges so floors and the south plot stay free
	part = "stuff"; P( "vista_truck", -273.6f, -334, 43.06f, 90, 1, true, new Color( .75f, .4f, .08f ) ); P( "skip", -272.4f, -304.8f, 43.06f, 90 ); foreach ( var (x, y) in new[] { (-288.2f, -302f), (-286.4f, -302f), (-288.2f, -304.2f) } ) P( "plywood_stack", x, y, 43.06f, 5 ); P( "pipe_stack", -276, -302, 43.06f, 90 ); P( "square_metal_stack", -277, -303, 43.06f, 85 ); P( "sheet_stack", -279.4f, -302.2f, 43.06f, 90 ); foreach ( var (x, y) in new[] { (-304f, -301.4f), (-305.6f, -301.5f), (-307.2f, -301.3f) } ) P( "bulkbaga2", x, y, 43.06f, x * 9 % 30 );
	foreach ( var (x, y) in new[] { (-310f, -301.5f), (-311.7f, -301.4f), (-313.4f, -301.5f), (-310f, -303.2f) } ) { P( PALLET, x, y, 43.06f, 2 ); B( "red" ); Bx( BRICK_D, x - .5f, x + .5f, y - .55f, y + .55f, 43.27f, 44.1f ); } P( MIXER, -270.8f, -342, 43.06f, 40 ); P( "wheelbarrow", -271.6f, -344, 43.06f, 200 ); P( DIRTP, -274, -346, 43.06f ); P( "toolchest", x0 + 1, y0 + 1.2f, L[1], 0 ); P( "step_ladder_02", x1 - 2, y1 - 2, L[1], 30 ); P( "wheelbarrow", x0 + 2, y1 - 2.5f, L[2], 70 ); P( "bulkbaga2", x1 - 1.6f, y0 + 2, L[3], 0 ); for ( int i = 0; i < 4; i++ ) P( JERSEY, -276.4f, -339.5f - i * 2.6f, 43.06f, 90 ); foreach ( var (x, y) in new[] { (-300.6f, -303f), (-292f, -303f), (-260.6f, -377f), (-252f, -377f), (-271f, -339f) } ) P( CONE, x, y, 43.06f );
	for ( int i = 0; i < 2; i++ ) { var f = Fr( -297.6f + i * 1.35f, -324f, 0, 1 ); B( "teal" ); OM( f, METAL, "FBLR", -.55f, .55f, -1.1f, 0, 43.1f, 45.3f ); B( "white" ); OB( f, METAL, -.58f, .58f, -1.13f, .03f, 45.3f, 45.42f ); OM( f, METAL, "F", -.4f, .4f, 0, .012f, 43.2f, 45.15f ); }
	End();
}
// Works();   the Foundry Point site gave way to The Meridian casino (casino.cs); its code lives on in backups/20261229_before_casino/foundry_point_site.cs

// ================= courts, alleys, playground and gardens =================
void GW( float ax, float ay, float bx, float by, float h = 1.7f )
{	// brick garden wall with piers; the street side is on the right of travel
	var e = new Vector2( bx - ax, by - ay ); float l = e.Length; e /= l; var f = Fr( ax, ay, e.y, -e.x ); Wall( f, l, 42.7f, 43.1f + h, .25f, BRICK_D, BRICK_D, "base", "soot" ); B( "greystone" ); OM( f, PLASTER, "FBTD", -.02f, l + .02f, -.3f, .05f, 43.1f + h, 43.2f + h ); int n = Math.Max( 1, (int)MathF.Round( l / 5 ) ); for ( int i = 0; i <= n; i++ ) { float a = .22f + (l - .44f) * i / n; B( "base" ); OM( f, BRICK_D, "FBLR", a - .22f, a + .22f, -.34f, .09f, 42.7f, 43.3f + h ); B( "greystone" ); OM( f, PLASTER, "FBLRTD", a - .27f, a + .27f, -.39f, .14f, 43.3f + h, 43.42f + h ); }
}
void Tree( float x, float y, float s, float z = 43.05f ) => P( "oak_tree_3", x, y, z, x * 57 % 360, s );
void Line( float x0, float x1, float y0, float y1, float z ) { B( "paint" ); Top( PLAIN, x0, x1, y0, y1, z ); }
void Wash( float x, float y, float len, float z = 43 ) => Kt( "yard_line_long yard_line_long:green yard_line_long:white", x + len / 2, y, z, 90 );
void Grounds1()
{
	if ( !Site( "C1 courts and playground", 0, 0, 0 ) ) return; const float A = 43.07f; part = "g"; B( "base" ); Tiles( ( a, b, c, d ) => Top( ASPH, a, b, c, d, A ), -520.5f, -439.5f, -328, -299.5f, (-520.5f, -504.5f, -317.5f, -299.5f), (-504.5f, -482.5f, -319.7f, -299.5f), (-477.5f, -439.5f, -321.5f, -299.5f) ); B( "conc" ); foreach ( var (a, b, c, d) in new[] { (-520.5f, -439.5f, -328.2f, -328f) } ) Bx( PLASTER, a, b, c, d, 42.8f, 43.17f ); B( "darkconc" ); Top( CONCR, -480.2f, -479.8f, -322, -299.6f, A + .004f );
	foreach ( var (x, y, w) in new[] { (-489f, -320.7f, 180f), (-491.4f, -320.8f, 178f), (-507f, -318.6f, 182f), (-460f, -322.5f, 180f) } ) P( "metal_wheely_bin", x, y, A, w ); P( BAG1, -493.6f, -320.6f, A, 30 ); P( BAG2, -509.4f, -318.5f, A, 100 ); P( PALLET, -462.8f, -322.4f, A, 4 ); P( CART, -462.8f, -322.4f, A + .4f, 20 ); P( "vista_van", -447.5f, -325.2f, A, 180, 1, true, new Color( .75f, .74f, .7f ) ); P( SEC, -499f, -319.7f, 47.2f, 180 ); P( "trench_cover", -470, -325, A + .002f );
	// playground
	part = "play"; B( "rubber" ); Bx( PLAIN, -498.5f, -474.5f, -342.8f, -330.2f, 42.9f, 43.1f ); B( "rubberg" ); foreach ( var (x, y, r) in new[] { (-493f, -338.4f, 2.7f), (-478.5f, -333.6f, 2.2f) } ) Tube( PLAIN, V3( x, y, 43 ), V3( x, y, 43.106f ), r, -1, 24 ); float pz = 43.1f; Kt( "play_roundabout", -493, -338.4f, pz + .006f, 20 ); Kt( "play_sandpit:turq", -478.4f, -339.9f, pz, 0 ); Kt( "play_seesaw", -486.2f, -334.2f, pz, 0 ); Kt( "play_rider_tug:butter", -479.4f, -333.2f, pz, 200 ); Kt( "play_rider_seahorse:red", -477.4f, -334.4f, pz, 160 ); Kt( "play_swing_steel:red", -494.6f, -332.6f, pz, -90 );
	Kt( "play_slide_steel", -486.6f, -339.4f, pz, 0 );
	B( "green" ); foreach ( var (a, b) in new[] { (V3( -499, -343.2f, 43.05f ), V3( -474, -343.2f, 43.05f )), (V3( -474, -343.2f, 43.05f ), V3( -474, -329.8f, 43.05f )), (V3( -499, -329.8f, 43.05f ), V3( -499, -343.2f, 43.05f )), (V3( -474, -329.8f, 43.05f ), V3( -485.5f, -329.8f, 43.05f )), (V3( -487.3f, -329.8f, 43.05f ), V3( -499, -329.8f, 43.05f )) } ) Rail( a, b, 1.1f, .16f ); P( BENCH, -482.4f, -342.2f, pz, 90 ); P( BENCH, -490f, -342.2f, pz, 90 ); P( PBIN, -485.8f, -342.2f, pz ); Text( "COOPER COURT PLAY AREA", V3( -480, -329.74f, 43.75f ), V3( 0, 1, 0 ), .16f, new Color( .95f, .93f, .85f ) );
	Kt( "oak_tree_plaza_round", -505, -333, 43.05f, 40 ); Kt( "oak_tree_plaza_young", -506.5f, -341, 43.05f, 200 ); Kt( "oak_tree_plaza_spread", -470, -331.5f, 43.05f, 110 ); Wash( -470, -338, 8 ); Wash( -470, -341, 8 ); B( "base" ); Top( PAVER, -487.6f, -485.2f, -329.8f, -328, 43.09f ); Top( PAVER, -473.5f, -454, -344.4f, -343, 43.09f );
	// court lawn with paths, gate piers on Granite Street
	part = "court"; B( "base" ); Top( PAVER, -489.4f, -465.6f, -380.5f, -378, 43.13f ); Top( PAVER, -479, -476, -378, -361, 43.13f ); Top( PAVER, -489.4f, -465.6f, -361, -357.5f, 43.13f ); foreach ( var (a, b) in new[] { (-489.4f, -479f), (-476f, -465.6f) } ) Top( PAVER, a, b, -371, -367, 43.13f ); foreach ( var (a, b) in new[] { (-489.4f, -487f), (-468f, -465.6f) } ) { Top( PAVER, a, b, -378, -371, 43.13f ); Top( PAVER, a, b, -367, -361, 43.13f ); }
	B( "greystone" ); foreach ( var (a, b, c, d) in new[] { (-487f, -479f, -378f, -371f), (-476f, -468f, -378f, -371f), (-487f, -479f, -367f, -361f), (-476f, -468f, -367f, -361f) } ) foreach ( var (p, q, r, s) in new[] { (a, b, c, c + .12f), (a, b, d - .12f, d), (a, a + .12f, c + .12f, d - .12f), (b - .12f, b, c + .12f, d - .12f) } ) Bx( PLASTER, p, q, r, s, 42.9f, 43.2f ); Kt( "oak_tree_plaza_young", -483, -374.5f, 43.05f, 70 ); Kt( "oak_tree_plaza_round", -472, -364, 43.05f, 250 ); foreach ( var (x, y, w) in new[] { (-478.5f, -364.4f, 180f), (-476.5f, -373.6f, 0f) } ) P( BENCH, x, y, 43f, w ); foreach ( var (x, y) in new[] { (-486f, -376f), (-486f, -365f), (-469f, -376f) } ) P( "beech_hedge_40x64", x, y, 43.05f, 0 ); foreach ( var (x, y) in new[] { (-481f, -363f), (-474f, -376.6f), (-470.4f, -372.6f) } ) P( "summer_flowers_01", x, y, 43.05f, x * 31 % 360, 1, false ); P( "bike_rack", -467.6f, -359.2f, 43.13f, 180 );
	foreach ( float x in new[] { -489.1f, -479.6f, -475.4f, -465.9f } ) { B( "red" ); Bx( BRICK_N, x - .3f, x + .3f, -380.4f, -379.8f, 42.8f, 45.4f ); B( "lime" ); Bx( PLASTER, x - .38f, x + .38f, -380.48f, -379.72f, 45.4f, 45.55f ); Lathe( PLASTER, V3( x, -380.1f, 45.55f ), 10, (.1f, 0), (.22f, .1f), (.28f, .28f), (.22f, .46f), (.02f, .56f) ); } B( "black" ); Rail( V3( -488.8f, -380.1f, 43.15f ), V3( -479.9f, -380.1f, 43.15f ), 1.7f, .16f, true ); Rail( V3( -475.1f, -380.1f, 43.15f ), V3( -466.2f, -380.1f, 43.15f ), 1.7f, .16f, true ); B( "green" ); Bx( PLAIN, -479.3f, -475.7f, -380.14f, -380.06f, 45.5f, 46f ); foreach ( float x in new[] { -479.4f, -475.6f } ) Bar( METAL, V3( x, -380.1f, 45.5f ), V3( x, -380.1f, 46.05f ), .06f, .06f ); Text( "COOPER COURT", V3( -477.5f, -380.17f, 45.75f ), V3( 0, -1, 0 ), .26f, new Color( .93f, .84f, .55f ), "Georgia" );
	// service alley behind Mill Terrace, residents' parking on Capitol Avenue
	part = "yard"; B( "base" ); Top( PAVER, -509.5f, -501.5f, -380.5f, -344.5f, 43.1f ); Wash( -508.6f, -352, 6, 43.1f ); foreach ( var y in new[] { -371f, -369.6f, -368.2f, -349.5f, -348.1f } ) P( WHEELIE, -502.3f, y, 43.1f, 90 ); P( "bike_rack", -508.6f, -362, 43.1f ); B( "black" ); Rail( V3( -509.4f, -380.2f, 43.1f ), V3( -506.6f, -380.2f, 43.1f ), 1.8f, .15f, true ); Rail( V3( -504.4f, -380.2f, 43.1f ), V3( -501.6f, -380.2f, 43.1f ), 1.8f, .15f, true ); P( BENCH, -508.9f, -366, 43.1f, 0 ); P( "beech_bush_regular_small", -508.6f, -346.4f, 43.1f, 0, .7f, false );
	B( "base" ); Top( ASPH, -453.4f, -439.5f, -379.5f, -328.2f, A ); for ( float y = -377; y < -334; y += 2.7f ) Line( -453.2f, -448.4f, y - .05f, y + .05f, A + .006f ); GW( -439.6f, -379.5f, -439.6f, -358 ); GW( -439.6f, -350, -439.6f, -329 ); GW( -453.4f, -380.2f, -439.6f, -380.2f ); B( "base" ); foreach ( var (c, d) in new[] { (-378.8f, -359f), (-349f, -330f) } ) { Bx( DIRT, -442, -440, c, d, 43, 43.18f ); for ( float y = c + 1.5f; y < d; y += 4.2f ) P( "beech_hedge_40x128", -441, y + .6f, 43.15f, 0, .85f ); } foreach ( var (id, y, r, g, b) in new[] { ("vista_car", -369.9f, .2f, .3f, .42f), ("vista_car", -361.8f, .55f, .12f, .08f), ("vista_pickup", -353.7f, .7f, .68f, .6f), ("vista_car", -345.6f, .12f, .13f, .14f) } ) P( id, -450.8f, y, A, y > -360 ? 180 : 0, 1, true, new Color( r, g, b ) );
	End();
}
Grounds1();
void Grounds2()
{
	if ( !Site( "C2 courts and lock-ups", 0, 0, 0 ) ) return; const float A = 43.07f; part = "g"; B( "base" ); Tiles( ( a, b, c, d ) => Top( ASPH, a, b, c, d, A ), -420.5f, -340.1f, -340, -299.5f, (-420.5f, -404.5f, -317.5f, -299.5f), (-404.5f, -371.5f, -319.7f, -299.5f), (-366.1f, -340.1f, -321.5f, -299.5f) ); Top( ASPH, -360.5f, -356.1f, -380.5f, -340, A ); B( "darkconc" ); Top( CONCR, -369f, -368.6f, -322, -299.6f, A + .004f );
	foreach ( var (x, y, yw) in new[] { (-378f, -320.7f, 180f), (-380.4f, -320.8f, 178f), (-407f, -318.6f, 182f), (-364.4f, -322.8f, 180f) } ) P( "metal_wheely_bin", x, y, A, yw ); P( BAG1, -382.6f, -320.6f, A, 30 ); P( PALLET, -417.5f, -318.6f, A, 4 ); P( CART, -417.5f, -318.6f, A + .4f, 60 );
	// six lock-up garages facing the yard: small workshops for players
	part = "lock"; const float lx = -404, w = 3.7f, ly0 = -347, ly1 = -340.5f, z = 43.15f; var fl = Fr( lx + 6 * w, ly1, 0, 1 ); Wall( fl, 6 * w, 42.7f, z + 2.95f, .22f, BRICK_D, CMU, "red", "white", Enumerable.Range( 0, 6 ).Select( i => (i * w + .4f, i * w + 3.3f, z, z + 2.45f) ).ToArray() ); Wall( Fr( lx, ly0, 0, -1 ), 6 * w, 42.7f, z + 2.65f, .22f, BRICK_D, CMU, "red", "white" ); foreach ( var f in new[] { Fr( lx, ly1, -1, 0 ), Fr( lx + 6 * w, ly0, 1, 0 ) } ) Wall( f, ly1 - ly0, 42.7f, z + 2.7f, .22f, BRICK_D, CMU, "red", "white" ); for ( int i = 1; i < 6; i++ ) Wall( Fr( lx + i * w + .07f, ly0 + .1f, 1, 0 ), ly1 - ly0 - .2f, z - .1f, z + 2.7f, .14f, CMU, CMU, "white", "white" );
	B( "conc" ); Top( CONCR, lx, lx + 6 * w, ly0, ly1, z ); B( "pipe" ); Bx( CORR, lx - .15f, lx + 6 * w + .15f, ly0 - .2f, ly1 - .2f, z + 2.68f, z + 2.76f ); B( "greystone" ); OM( fl, PLASTER, "FBTDLR", -.05f, 6 * w + .05f, -.3f, .06f, z + 2.95f, z + 3.05f ); for ( int i = 0; i < 6; i++ ) { B( i % 2 == 0 ? "green" : "blue" ); float a = i * w; OM( fl, METAL, "FBTDLR", a + .42f, a + 3.28f, -2.3f, -.05f, z + 2.36f, z + 2.42f ); B( "white" ); OM( fl, PLAIN, "FLRD", a + .32f, a + 3.38f, 0, .04f, z + 2.45f, z + 2.58f ); Text( $"{6 - i}", At( fl, a + 1.85f, .03f, z + 2.76f ), fl.n, .2f, new Color( .95f, .93f, .85f ) ); CL( lx + a + w / 2, ly0 + 2, z + 2.68f, 0, 1, .12f ); } Li( lx + 3 * w, -343.8f, z + 2f, 14, 1.6f ); P( "toolchest", lx + .6f, ly0 + 1.4f, z, 0 );
	// shared garden between the lock-ups and Granite Terrace
	part = "garden"; B( "base" ); Top( PAVER, -420.4f, -360.6f, -369.5f, -367.6f, 43.1f ); Top( PAVER, -383, -381, -367.6f, -347.2f, 43.1f ); Top( PAVER, -381, -360.6f, -352, -350, 43.1f ); Tree( -414, -356, .85f ); Tree( -395, -360, .65f ); Tree( -375, -361, .75f ); Tree( -366, -345, .7f ); Wash( -412, -364, 9 ); Wash( -399, -353, 8 ); foreach ( var (x, y, t) in new[] { (-378f, -356f, 0f), (-384f, -363f, 180f) } ) P( BENCH, x + (t == 0 ? -2.2f : 0), y, 43f, t ); P( "bench_table_01", -371, -355.6f, 43f, 10 ); P( PBIN, -383.8f, -358, 43f );
	for ( int i = 0; i < 4; i++ ) { float x = -379 + i * 4.4f; B( "tank" ); foreach ( var (a, b, c, d) in new[] { (x, x + 3.6f, -349.2f, -349.12f), (x, x + 3.6f, -347.08f, -347f), (x, x + .08f, -349.12f, -347.08f), (x + 3.52f, x + 3.6f, -349.12f, -347.08f) } ) Bx( WOODA, a, b, c, d, 43, 43.45f ); B( "base" ); Top( DIRT, x + .08f, x + 3.52f, -349.12f, -347.08f, 43.36f ); P( i % 2 == 0 ? "summer_flowers_02" : "summer_flowers_01", x + 1f, -348.1f, 43.36f, i * 70, .9f, false ); P( "beech_bush_regular_small", x + 2.7f, -348.1f, 43.36f, i * 50, .32f, false ); }
	part = "walls"; GW( -420.4f, -317.6f, -420.4f, -324 ); GW( -420.4f, -331, -420.4f, -369.4f ); GW( -340.2f, -362.4f, -340.2f, -332 ); GW( -340.2f, -325, -340.2f, -321.6f ); foreach ( var (id, x, y, w2, r, g, b) in new[] { ("vista_car", -354f, -337.6f, 90f, .3f, .32f, .33f), ("vista_car", -350.8f, -337.6f, 90f, .6f, .57f, .5f), ("vista_van", -347.4f, -337.4f, 90f, .15f, .25f, .22f) } ) P( id, x, y, A, w2, 1, true, new Color( r, g, b ) ); for ( float x = -355.6f; x < -344; x += 3.3f ) Line( x - .05f, x + .05f, -339.8f, -335, A + .006f );
	End();
}
Grounds2();

//@NEXT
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
// screens, keyboards and table lamps go down onto the desk below them: the kit desks are lower than the old ones
int setDown = 0; foreach ( var r in root.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
{
	var id = System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? "" ); if ( !(id is "computer_monitor_01" or "computer_keyboard" || id.StartsWith( "lamp_table" )) ) continue; var g = r.GameObject; float foot = r.Bounds.Mins.z; var c = r.Bounds.Center.WithZ( foot + 2 );
	var h = scene.Trace.Ray( c, c + Vector3.Down * 14 ).IgnoreGameObjectHierarchy( g ).UseRenderMeshes( true ).Run(); if ( !h.Hit || h.StartedSolid ) continue; float gap = foot - h.EndPosition.z; if ( gap > .5f ) { g.WorldPosition += Vector3.Down * gap; setDown++; }
}
string fitted = $"{setDown} pieces set down on desks, " + FitAll( "Downtown Apartments" );
return new { fitted, report, faceTotal, doorCount, lampCount, texts, seconds = clock.Elapsed.TotalSeconds };
