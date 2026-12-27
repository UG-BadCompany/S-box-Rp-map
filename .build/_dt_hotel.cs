#line 1 "lib.cs"
// Shared builder library, joined in front of build scripts by `sb.py cs lib.cs <script>`.
// Metres in, inches out. Faces are wound counter-clockwise seen from outside.
const float U = 39.37008f;
var scene = Editor.SceneEditorSession.Active.Scene;
if ( scene.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "Open scenes/ironvale_county.scene first" );
using var sceneScope = scene.Push();
var clock = System.Diagnostics.Stopwatch.StartNew();
var matCache = new Dictionary<string, Material>(); var modelCache = new Dictionary<string, Model>();
// Install into the project (not just this session), so the saved scene keeps working after a restart.
async Task<T> Installed<T>( string id ) where T : Resource { await Editor.AssetSystem.InstallAsync( "facepunch." + id ); return await Cloud.Load<T>( "facepunch." + id ); }
async Task Mats( params string[] ids ) { foreach ( var id in ids ) { var m = id.Contains( '/' ) ? Material.Load( id ) : await Installed<Material>( id ); if ( m is null || m.IsError ) throw new Exception( "material " + id ); matCache[id] = m; } }
async Task Models( string ids ) { foreach ( var id in ids.Split( new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries ) ) { var m = id.Contains( '/' ) ? Model.Load( id ) : await Installed<Model>( id ); if ( m is null || m.IsError ) throw new Exception( "model " + id ); modelCache[id] = m; } }
GameObject Root( string name ) { foreach ( var g in scene.GetAllObjects( true ).Where( g => g.Name == name && g.Parent == scene ).ToArray() ) g.DestroyImmediate(); var go = new GameObject( true, name ); go.Tags.Add( "world" ); go.NetworkMode = NetworkMode.Never; return go; }

// texture repeat in metres per material; anything unlisted repeats every 3.25 m (128 units)
var repeat = new Dictionary<string, float>();
var faces = new List<(string m, Vector3[] p, Vector2[] uv)>();
void Face( string m, Vector3[] p, Vector2[] uv = null )
{
	if ( uv is null )
	{
		var n = Vector3.Cross( p[1] - p[0], p[2] - p[0] ); float r = repeat.GetValueOrDefault( m, 3.2512f );
		float ax = MathF.Abs( n.x ), ay = MathF.Abs( n.y ), az = MathF.Abs( n.z );
		uv = p.Select( v => az >= ax && az >= ay ? new Vector2( v.x, -v.y ) / r : ax >= ay ? new Vector2( v.y, -v.z ) / r : new Vector2( v.x, -v.z ) / r ).ToArray();
	}
	faces.Add( (m, p, uv) );
}
void Quad( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) => Face( m, new[] { a, b, c, d } );
void Box( string m, Vector3 lo, Vector3 hi )
{
	Vector3 V( int i ) => new( (i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z );
	Quad( m, V( 0 ), V( 2 ), V( 3 ), V( 1 ) ); Quad( m, V( 4 ), V( 5 ), V( 7 ), V( 6 ) ); Quad( m, V( 0 ), V( 1 ), V( 5 ), V( 4 ) );
	Quad( m, V( 3 ), V( 2 ), V( 6 ), V( 7 ) ); Quad( m, V( 2 ), V( 0 ), V( 4 ), V( 6 ) ); Quad( m, V( 1 ), V( 3 ), V( 7 ), V( 5 ) );
}
// Extrude a closed 2D section (counter-clockwise looking back along the member) from a to b.
void Extrude( string m, Vector2[] s, Vector3 a, Vector3 b, Vector3 up )
{
	var f = (b - a).Normal; var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal; float len = (b - a).Length, at = 0, rep = repeat.GetValueOrDefault( m, 1f );
	Vector3 P( Vector3 o, Vector2 q ) => o + r * q.x + w * q.y;
	for ( int i = 0; i < s.Length; i++ )
	{
		var q = s[i]; var n = s[(i + 1) % s.Length]; float e = (n - q).Length;
		Face( m, new[] { P( a, q ), P( a, n ), P( b, n ), P( b, q ) }.Reverse().ToArray(), new[] { new Vector2( at, 0 ), new Vector2( at + e, 0 ), new Vector2( at + e, len ), new Vector2( at, len ) }.Reverse().Select( v => v / rep ).ToArray() ); at += e;
	}
}
// Rolled I/H section made of its three plates.
void IBeam( string m, Vector3 a, Vector3 b, Vector3 up, float depth, float width, float web = .012f, float flange = .018f )
{
	float d = depth / 2, w = width / 2, t = web / 2;
	Extrude( m, new Vector2[] { new( -w, -d ), new( w, -d ), new( w, -d + flange ), new( t, -d + flange ), new( t, d - flange ), new( w, d - flange ), new( w, d ), new( -w, d ), new( -w, d - flange ), new( -t, d - flange ), new( -t, -d + flange ), new( -w, -d + flange ) }, a, b, up );
}
void Bar( string m, Vector3 a, Vector3 b, float w, float h ) => Extrude( m, new Vector2[] { new( -w / 2, -h / 2 ), new( w / 2, -h / 2 ), new( w / 2, h / 2 ), new( -w / 2, h / 2 ) }, a, b, MathF.Abs( (b - a).Normal.z ) > .95f ? Vector3.Forward : Vector3.Up );
int faceTotal = 0;
MeshComponent Flush( string name, GameObject parent, bool solid = true, float smooth = 0, Color? tint = null, bool shadows = true )
{
	if ( faces.Count == 0 ) return null;
	var c = Vector3.Zero; foreach ( var f in faces ) c += f.p[0]; c /= faces.Count; c = new Vector3( MathF.Round( c.x ), MathF.Round( c.y ), MathF.Round( c.z ) );
	var go = new GameObject( false, name ); go.Parent = parent; go.WorldPosition = c * U; go.Tags.Add( "world" );
	var mesh = new PolygonMesh(); var weld = new Dictionary<(int, int, int), HalfEdgeMesh.VertexHandle>();
	foreach ( var (m, p, uv) in faces )
	{
		HalfEdgeMesh.VertexHandle[] v;
		if ( smooth > 0 ) v = p.Select( q => { var l = (q - c) * U; var k = ((int)MathF.Round( l.x * 8 ), (int)MathF.Round( l.y * 8 ), (int)MathF.Round( l.z * 8 )); if ( !weld.TryGetValue( k, out var h ) ) weld[k] = h = mesh.AddVertex( l ); return h; } ).ToArray();
		else v = mesh.AddVertices( p.Select( q => (q - c) * U ).ToArray() );
		var face = mesh.AddFace( v ); if ( !face.IsValid ) face = mesh.AddFace( mesh.AddVertices( p.Select( q => (q - c) * U ).ToArray() ) );
		mesh.SetFaceMaterial( face, matCache[m] ); mesh.SetFaceTextureCoords( face, uv );
	}
	var mc = go.Components.Create<MeshComponent>(); mc.Static = true; mc.SmoothingAngle = smooth; mc.Color = tint ?? Color.White;
	mc.Collision = solid ? MeshComponent.CollisionType.Mesh : MeshComponent.CollisionType.None; if ( !shadows ) mc.RenderType = ModelRenderer.ShadowRenderType.Off;
	mc.Mesh = mesh; go.Enabled = true; faceTotal += faces.Count; faces.Clear(); return mc;
}
GameObject Put( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Rotation? rot = null, bool solid = true, Color? tint = null )
{
	var m = modelCache[id]; var go = new GameObject( false, id ); go.Parent = parent; go.WorldPosition = at * U; go.WorldRotation = rot ?? Rotation.FromYaw( yaw ); go.WorldScale = scale; go.Tags.Add( "world" );
	var r = go.Components.Create<ModelRenderer>(); r.Model = m; if ( tint is Color t ) r.Tint = t;
	if ( solid && (m.Physics?.Parts.Count ?? 0) > 0 ) { var c = go.Components.Create<ModelCollider>(); c.Model = m; c.Static = true; }
	go.Enabled = true; return go;
}
PointLight Lamp( Vector3 at, float metres, Color c, GameObject parent, bool shadows = false )
{
	var go = new GameObject( true, "Lamp" ); go.Parent = parent; go.WorldPosition = at * U; var l = go.Components.Create<PointLight>(); l.Radius = metres * U; l.LightColor = c; l.Shadows = shadows; return l;
}
var heights = System.IO.File.ReadAllBytes( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/height.f32" ) );
float Ground( float x, float y )
{
	float fx = Math.Clamp( (x + 1280) / 1.25f - .5f, 0, 2046 ), fy = Math.Clamp( (y + 1280) / 1.25f - .5f, 0, 2046 ); int i = (int)fx, j = (int)fy; float u = fx - i, w = fy - j;
	float A( int a, int b ) => BitConverter.ToSingle( heights, (b * 2048 + a) * 4 );
	return A( i, j ) * (1 - u) * (1 - w) + A( i + 1, j ) * u * (1 - w) + A( i, j + 1 ) * (1 - u) * w + A( i + 1, j + 1 ) * u * w;
}

#line 1 "dt_hotel.cs"
// Downtown blocks C4R3 and C4R2: Ironvale Grand Hotel, the Alder Theatre, Market Row, hotel car park, and Union Square park.
// Frames as in downtown.cs: a runs right along a facade seen from outside, d is outward, z is up. Metres.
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
await Models( $@"{SOFA} {SOFA2} {ARMCH} {CHAIR} {WCHAIR} {TV} {DLAMP} {PIC1} {PIC2} {RADI} {BATH} {WC} {SINK} {DRYER} {TOWEL} {FR1} {FRM} {FR2} {BENCH} {EXTING} {SPOT} {COUNTER} {SHELF} {TILL} {ACW} {SECL} {S}home/umbrella_stand/umbrella_stand.vmdl
	wooden_door_01a wooden_door_01b wooden_door_01d wooden_door_01e metaldoor03a metaldoor04a {S}doors/door_metal_b/door_metal_b.vmdl bed_frame_01 mattress wardrobe01 wooden_desk_01 cabinet_a3 cabinetb coffeetablea tablerounda fridge old_cooker microwave pendant_light sconce_wall_light fire_exit_light street_bin star_bin park_bin2 bench_table_01 oak_tree_3 beech_hedge_40x128 beech_hedge_40x64 beech_bush_medium beech_bush_regular_small beech_shrub_tall_small summer_flowers_01 summer_flowers_02 summer_flowers_03 pine_shrub_wide
	aircon_unit_large_64x64_a aircon_unit_large_128x64_a {S}industrial/roof_vents/roof_vent_1.vmdl {S}industrial/roof_vents/roof_vent_2.vmdl {S}industrial/roof_vents/roof_vent_4.vmdl metal_wheely_bin metalwheelybin02 metalwheelybin04 {S}warehouse/wooden_pallet/pallet.vmdl {S}street/postbox/postbox.vmdl {S}park/park_bin/park_bin.vmdl consumerunit electricalmeter electricalindustrialpanel1
	{PG}roundabout/roundabout.vmdl {PG}sandpit/sandpit.vmdl {PG}seesaw_plank/seesaw_plank.vmdl {PG}seesaw_support/seesaw_support.vmdl {PG}spring_rider/spring_rider.vmdl vista_car vista_pickup bike_rack bollard_classic parking_barrier advertising_board".Replace( "park_bin2 ", "" ) );
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.2f; repeat[CHECK] = 3.0f; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[WALLTILE] = 2.4f; repeat[EMBOSS] = 2.4f; repeat[FABRIC] = 1.5f; repeat[STRIPE] = 1.6f; repeat[TERRAZZO] = 2f; repeat[GRASS] = 4f;
var root = Root( "Downtown Hotel and Square" );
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

// ================= Ironvale Grand Hotel: podium x -218..-172, y -242..-200; tower to y -217, eleven storeys =================
{
	const float x0 = -218, x1 = -172, y0 = -242, y1 = -200, yt = -217, F = 43.2f, CG = 49.4f, L2 = 50.2f, H = 3.35f, R = 80.35f, T = .4f, xw = -206, xe = -184, yc = -203; const int N = 9;
	var north = Fr( x1, y1, 0, 1 ); var west = Fr( x0, y1, -1, 0 ); var south = Fr( x0, y0, 0, -1 ); var east = Fr( x1, y0, 1, 0 );
	panelZ = F;
	// ---- podium shell
	bld = "Hotel front";
	var nw = new[] { 3f, 9f, 14.2f, 31.8f, 37f, 43f }; var nd = new[] { 18.6f, 23f, 27.4f }; float wz0 = F + .75f, wz1 = F + 5.1f, dz = F + 4.4f;
	var nops = nw.Select( a => (a - 1.2f, a + 1.2f, wz0, wz1) ).Concat( nd.Select( a => (a - 1.35f, a + 1.35f, F, dz) ) ).ToArray(); Wall( north, 46, 42.4f, L2, T, STONE, null, "lime", "lime", nops );
	var ww = new[] { 3.2f, 7.4f, 11.6f, 19.2f }; var wops = ww.Select( a => (a - 1.2f, a + 1.2f, wz0, wz1) ).Append( (14.3f, 16.5f, F, dz) ).Concat( new[] { 26f, 31.5f, 37f }.Select( a => (a - 1f, a + 1f, F + 2.6f, F + 4.6f) ) ).ToArray();
	bld = "Hotel sides"; Wall( west, 42, 42.4f, L2, T, STONE, null, "lime", "lime", wops );
	var sw = new[] { 15.6f, 20.4f, 30.8f, 35.6f }; var sops = sw.Select( a => (a - 1.2f, a + 1.2f, F + 1.0f, wz1) ).Concat( new[] { (23.6f, 27.6f, F, F + 3.7f), (5f - HW, 5f + HW, F, F + DH), (41.1f, 43.9f, F, F + 3.1f) } ).ToArray();
	Wall( south, 46, 42.4f, L2, T, BRICKH, null, "brickh", "lime", sops );
	var ew = new[] { 4.5f, 10.5f, 16.5f, 33.4f, 38.6f }; var eops = ew.Select( a => (a - 1.1f, a + 1.1f, F + 1.0f, wz1) ).ToArray(); Wall( east, 42, 42.4f, L2, T, BRICKH, null, "brickh", "lime", eops );
	void Tall( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1 )
	{	// tall window with a stone architrave, transom light and thin bars
		Win( f, a0, a1, z0, z1, "bronze", GLASS, 2, false, .2f ); B( "bronze" ); OB( f, PLAIN, a0, a1, -.3f, -.18f, z1 - 1.25f, z1 - 1.17f ); foreach ( float t in new[] { .33f, .66f } ) OB( f, PLAIN, a0, a1, -.26f, -.22f, z0 + (z1 - 1.25f - z0) * t, z0 + (z1 - 1.25f - z0) * t + .03f );
		B( "lime" ); OF( f, PLASTER, a0 - .22f, a0, 0, .09f, z0 - .1f, z1 ); OF( f, PLASTER, a1, a1 + .22f, 0, .09f, z0 - .1f, z1 ); OF( f, PLASTER, a0 - .32f, a1 + .32f, 0, .14f, z1, z1 + .3f ); OF( f, PLASTER, a0 - .42f, a1 + .42f, 0, .3f, z1 + .3f, z1 + .42f ); OF( f, PLASTER, a0 - .32f, a1 + .32f, 0, .16f, z0 - .24f, z0 - .1f ); float c = (a0 + a1) / 2; OF( f, PLASTER, c - .16f, c + .16f, 0, .22f, z1 - .06f, z1 + .3f );
	}
	bld = "Hotel front"; foreach ( var a in nw ) Tall( north, a - 1.2f, a + 1.2f, wz0, wz1 ); foreach ( var a in nd ) { Shop( north, a - 1.35f, a + 1.35f, F, dz, a - 1.35f, a + 1.35f, 0, .3f, "bronze", PLAIN, "bronze", dz + .3f, 100 ); B( "lime" ); OF( north, PLASTER, a - 1.7f, a - 1.35f, 0, .12f, F, dz ); OF( north, PLASTER, a + 1.35f, a + 1.7f, 0, .12f, F, dz ); OF( north, PLASTER, a - 1.75f, a + 1.75f, 0, .2f, dz, dz + .4f ); }
	bld = "Hotel sides"; foreach ( var a in ww ) Tall( west, a - 1.2f, a + 1.2f, wz0, wz1 ); Shop( west, 14.3f, 16.5f, F, dz, 14.3f, 16.5f, 0, .3f, "bronze", PLAIN, "bronze", dz + .3f, 100 ); B( "lime" ); OF( west, PLASTER, 13.9f, 14.3f, 0, .12f, F, dz ); OF( west, PLASTER, 16.5f, 16.9f, 0, .12f, F, dz ); OF( west, PLASTER, 13.8f, 17f, 0, .2f, dz, dz + .4f );
	foreach ( float a in new[] { 26f, 31.5f, 37f } ) { Win( west, a - 1, a + 1, F + 2.6f, F + 4.6f, "bronze", FROST, 2, false ); SillC( west, a - 1, a + 1, F + 2.6f, F + 4.6f, "lime" ); }
	foreach ( var a in sw ) Tall( south, a - 1.2f, a + 1.2f, F + 1.0f, wz1 ); foreach ( var a in ew ) Tall( east, a - 1.1f, a + 1.1f, F + 1.0f, wz1 );
	// plinth, string course, podium cornice
	bld = "Hotel front"; B( "greystone" ); void Plinth( (Vector3 o, Vector3 u, Vector3 n) f, float L, params (float a, float b)[] gaps ) { float s = 0; foreach ( var g in gaps.OrderBy( q => q.a ).Append( (L, L) ) ) { if ( g.Item1 - s > .02f ) OF( f, TRIM, s, g.Item1, 0, .08f, 42.4f, F + .5f ); s = g.Item2; } }
	Plinth( north, 46, nd.Select( a => (a - 1.75f, a + 1.75f) ).ToArray() ); Plinth( west, 42, (13.9f, 16.9f) ); Plinth( south, 46, (23.4f, 27.8f), (4.2f, 5.8f), (40.9f, 44.1f) ); Plinth( east, 42 );
	var ring = new Vector2[] { new( x0, y1 ), new( x0, y0 ), new( x1, y0 ), new( x1, y1 ) }; B( "lime" );
	Sweep( PLASTER, new Vector2[] { new( 0, L2 - 1.05f ), new( .08f, L2 - 1.05f ), new( .08f, L2 - .72f ), new( .2f, L2 - .6f ), new( .2f, L2 - .46f ), new( .52f, L2 - .4f ), new( .52f, L2 - .2f ), new( .6f, L2 - .1f ), new( .62f, L2 ), new( 0, L2 + .03f ) }, ring, true );
	foreach ( var (f, L) in new[] { (north, 46f), (west, 42f) } ) for ( float a = .3f; a < L; a += .62f ) OF( f, PLASTER, a - .1f, a + .1f, .08f, .42f, L2 - .6f, L2 - .42f );
	foreach ( var a in new[] { 6f, 12f, 34f, 40f } ) { OF( north, PLASTER, a - .45f, a + .45f, 0, .16f, F + .5f, L2 - 1.05f ); OF( north, PLASTER, a - .53f, a + .53f, 0, .22f, L2 - 1.4f, L2 - 1.18f ); }
	foreach ( var a in new[] { .5f, 45.5f } ) OF( north, PLASTER, a - .5f, a + .5f, 0, .16f, F + .5f, L2 - 1.05f );
	foreach ( var a in new[] { .55f, 5.3f, 9.5f, 21.4f, 23.6f, 28.7f, 34.2f, 41.4f } ) OF( west, PLASTER, a - .4f, a + .4f, 0, .14f, F + .5f, L2 - 1.05f );
	// ---- podium roof: garden terrace, front balcony
	bld = "Hotel terrace"; B( "base" ); Top( FLAG, x0 + .1f, x1 - .1f, y0 + .1f, yt + .1f, L2 ); Top( FLAG, xw, xe, yc - .1f, y1 - .05f, L2 );
	Balus( V3( x0 + .2f, yt - .2f, L2 ), V3( x0 + .2f, y0 + .2f, L2 ) ); Balus( V3( x0 + .2f, y0 + .2f, L2 ), V3( x1 - .2f, y0 + .2f, L2 ) ); Balus( V3( x1 - .2f, y0 + .2f, L2 ), V3( x1 - .2f, yt - .2f, L2 ) ); Balus( V3( xe - .2f, y1 - .2f, L2 ), V3( xw + .2f, y1 - .2f, L2 ) );
	foreach ( var (a, b, c, d) in new[] { (-216.8f, -215.6f, -240f, -232f), (-216.8f, -215.6f, -229f, -221f), (-211f, -203f, -240.8f, -239.6f), (-200f, -192f, -240.8f, -239.6f), (-189f, -183f, -240.8f, -239.6f), (-186.2f, -185f, -236f, -224f) } ) Planter( a, b, c, d, L2, .55f, "greystone" );
	foreach ( var (x, y) in new[] { (-212f, -224f), (-206.5f, -229f), (-212f, -234f), (-200.5f, -224.5f), (-195f, -229.5f) } )
	{
		Put( "tablerounda", V3( x, y, L2 ), 0, root ); for ( int i = 0; i < 3; i++ ) { float t = x * 31 + 120 * i; var q = Rotation.FromYaw( t ).Forward; Put( CHAIR, V3( x, y, L2 ) + q * .72f, t + 180, root ); }
		B( "alu" ); Tube( METAL, V3( x, y, L2 ), V3( x, y, L2 + 2.6f ), .025f, -1, 6 ); B( "burg" ); for ( int i = 0; i < 8; i++ ) { float t = MathF.Tau * i / 8, u2 = MathF.Tau * (i + 1) / 8; var a = V3( x + 1.5f * MathF.Cos( t ), y + 1.5f * MathF.Sin( t ), L2 + 2.15f ); var b = V3( x + 1.5f * MathF.Cos( u2 ), y + 1.5f * MathF.Sin( u2 ), L2 + 2.15f ); var c = V3( x, y, L2 + 2.65f ); Face( FABRIC, new[] { a, b, c } ); Face( FABRIC, new[] { c, b, a } ); }
	}
	// screened plant at the east end of the podium roof
	B( "bronze" ); foreach ( var (f, l) in new[] { (Fr( -184f, -238.6f, -1, 0 ), 0f), (Fr( -184f, -221.5f, -1, 0 ), 17f) } ) if ( l > 0 ) for ( float z = L2 + .15f; z < L2 + 2.1f; z += .22f ) OB( f, METAL, 0, l, -.05f, 0, z, z + .13f ); for ( float y = -238.5f; y < -221f; y += 2.83f ) OB( Fr( -184.05f, y, -1, 0 ), METAL, -.05f, .05f, -.12f, -.02f, L2, L2 + 2.2f );
	Put( "aircon_unit_large_128x64_a", V3( -178.5f, -226f, L2 ), 0, root ); Put( "aircon_unit_large_128x64_a", V3( -178.5f, -231f, L2 ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -178.5f, -236f, L2 ), 0, root ); B( "alu" ); OB( Fr( -182.2f, -221.8f, 1, 0 ), METAL, -15f, 0, 0, .8f, L2 + .3f, L2 + .9f ); foreach ( float y in new[] { -226f, -231f, -236f } ) OB( Fr( -181.6f, y, 0, -1 ), METAL, 0, 1.6f, -.3f, .3f, L2 + .4f, L2 + .85f );

	// ---- tower facades
	var fN1 = Fr( xw, y1, 0, 1 ); var fNc = Fr( xe, yc, 0, 1 ); var fN2 = Fr( x1, y1, 0, 1 ); var rW = Fr( xw, yc, 1, 0 ); var rE = Fr( xe, y1, -1, 0 ); var tS = Fr( x0, yt, 0, -1 ); var tE = Fr( x1, yt, 1, 0 ); var tW = west;
	var wing = new[] { 1.5f, 4.5f, 7.5f, 10.5f }; var mid = new[] { 2.2f, 6.6f, 11f, 15.4f, 19.8f }; var wW = new[] { 2.6f, 6.2f, 10.25f, 14f }; var wE = new[] { 3f, 6.75f, 10.8f, 14.4f }; var wS = new[] { 2.8f, 7.6f, 12.4f, 21.2f, 25.4f, 28.65f, 32.5f, 37.8f, 43f };
	var fronts = new[] { ("Tower north", fN1, 12f, wing, .575f, 1), ("Tower north", fNc, 22f, mid, .95f, 2), ("Tower north", fN2, 12f, wing, .575f, 1), ("Tower sides", tW, 17f, wW, .575f, 1), ("Tower sides", tE, 17f, wE, .575f, 1), ("Tower south", tS, 46f, wS, .575f, 1), ("Tower north", rW, 3f, new float[0], 0f, 1), ("Tower north", rE, 3f, new float[0], 0f, 1) };
	foreach ( var (part, f, L, at, hw, panes) in fronts )
	{
		cancellationToken.ThrowIfCancellationRequested(); bld = part; bool isS = part == "Tower south"; var up = new List<(float, float, float, float)>(); var g = new List<(float, float, float, float)>(); var stair = new List<(float, float, float, float)>();
		for ( int k = 0; k < N; k++ ) foreach ( var a in at ) { float z = L2 + k * H + .75f; var o = (a - hw, a + hw, z, z + 1.95f); if ( k == 0 ) { if ( isS && a is 21.2f or 25.4f ) continue; g.Add( isS && a == 28.65f ? (a - HW, a + HW, L2, L2 + DH) : o ); } else up.Add( o ); }
		if ( isS ) for ( int k = 1; k < N - 1; k++ ) { float z = L2 + k * H + 1.675f + .7f; stair.Add( (16.7f - .45f, 16.7f + .45f, z, z + 1.5f) ); }
		Wall( f, L, L2, L2 + H, T, BRICKH, SMOOTH, "brickh", "linen", g.ToArray() ); Wall( f, L, L2 + H, R, T, BRICKH, null, "brickh", "brickh", up.Concat( stair ).ToArray() );
		foreach ( var (a0, a1, z, zt) in g ) if ( zt - z < 2.5f ) { Win( f, a0, a1, z, zt, "cream", GLASS, panes ); SillC( f, a0, a1, z, zt, "lime", .28f, true ); B( "linen" ); OF( (f.o - f.n * T, f.u * -1, f.n * -1), PLAIN, -a1 - .1f, -a0 + .1f, 0, .12f, z - .06f, z ); }
		foreach ( var (a0, a1, z, zt) in up )
		{
			WinC( f, a0, a1, z, zt, "cream", panes ); int k = (int)((z - L2) / H); SillC( f, a0, a1, z, zt, "lime", k == N - 1 ? .4f : .26f, true );
			if ( part == "Tower north" && panes == 2 && k < N - 1 ) { B( "lime" ); OF( f, PLASTER, a0, a1, 0, .05f, zt + .4f, zt + 1.2f ); B( "copper" ); OF( f, PLAIN, a0 + .15f, a1 - .15f, .05f, .08f, zt + .52f, zt + 1.08f ); }
		}
		foreach ( var (a0, a1, z, zt) in stair ) { if ( zt >= R ) continue; Win( f, a0, a1, z, zt, "cream", FROST, 1, false ); SillC( f, a0, a1, z, zt, "lime", .2f ); }
	}
	// corner quoins and end pilasters
	bld = "Tower north"; B( "lime" );
	foreach ( var (f, a, s) in new[] { (fN1, 0f, 1), (fN1, 12f, -1), (fN2, 0f, 1), (fN2, 12f, -1), (tW, 0f, 1), (tE, 17f, -1) } ) for ( int i = 0; L2 + .3f + i * .56f < R - 1.2f; i++ ) { float z = L2 + .25f + i * .56f, w = i % 2 == 0 ? .78f : .5f; OF( f, PLASTER, s > 0 ? a - .05f : a - w, s > 0 ? a + w : a + .05f, 0, .06f, z, z + .5f ); }
	bld = "Tower south"; B( "lime" ); foreach ( var (f, a, s) in new[] { (tS, 0f, 1), (tS, 46f, -1), (tW, 17f, -1), (tE, 0f, 1) } ) for ( int i = 0; L2 + .3f + i * 1.12f < R - 1.2f; i++ ) { float z = L2 + .25f + i * 1.12f; OF( f, PLASTER, s > 0 ? a - .05f : a - .7f, s > 0 ? a + .7f : a + .05f, 0, .06f, z, z + .5f ); }
	bld = "Tower north"; B( "lime" ); for ( int i = 0; i <= 5; i++ ) { float a = i * 4.4f; float p0 = MathF.Max( 0, a - .4f ), p1 = MathF.Min( 22, a + .4f ); OF( fNc, PLASTER, p0, p1, 0, .12f, L2, R - 1.3f ); OF( fNc, PLASTER, p0, p1, 0, .2f, R - 1.7f, R - 1.3f ); }
	var tower = new Vector2[] { new( x0, y1 ), new( x0, yt ), new( x1, yt ), new( x1, y1 ), new( xe, y1 ), new( xe, yc ), new( xw, yc ), new( xw, y1 ) };
	foreach ( float z in new[] { L2 + H, L2 + 8 * H } ) Sweep( PLASTER, new Vector2[] { new( 0, z - .1f ), new( .1f, z - .08f ), new( .1f, z + .16f ), new( .24f, z + .24f ), new( .24f, z + .34f ), new( 0, z + .42f ) }, tower, true );
	Sweep( PLASTER, new Vector2[] { new( 0, R - .75f ), new( .1f, R - .75f ), new( .1f, R - .5f ), new( .22f, R - .42f ), new( .22f, R - .3f ), new( .75f, R - .22f ), new( .75f, R ), new( .86f, R + .12f ), new( .92f, R + .26f ), new( .92f, R + .34f ), new( 0, R + .42f ) }, tower, true );
	foreach ( var (f, L) in new[] { (fN1, 12f), (fNc, 22f), (fN2, 12f), (tW, 17f), (tE, 17f) } ) for ( float a = .35f; a < L; a += .75f ) OF( f, PLASTER, a - .11f, a + .11f, .1f, .62f, R - .5f, R - .24f );
	// ---- roof: slate mansards on the wings, sky terrace between them
	bld = "Hotel roof"; B( "base" ); Holed( ( a, b, c, d ) => Top( FLAG, a, b, c, d, R ), xw - .1f, xe + .1f, yt + .1f, yc - .05f, -203f, -199.6f, -216.6f, -211.4f );
	foreach ( var (a, b) in new[] { (x0, xw), (xe, x1) } )
	{
		var rect = new Vector2[] { new( a, y1 ), new( a, yt ), new( b, yt ), new( b, y1 ) }; B( "base" ); Sweep( SLATE, new Vector2[] { new( -.25f, R + .3f ), new( -.95f, R + 2.2f ), new( -1.5f, R + 4.2f ) }, rect, true ); B( "lime" ); Sweep( PLASTER, new Vector2[] { new( -.35f, R ), new( -.2f, R ), new( -.2f, R + .45f ), new( -.4f, R + .5f ) }, rect, true );
		B( "copper" ); Sweep( METAL, new Vector2[] { new( -1.45f, R + 4.1f ), new( -1.3f, R + 4.15f ), new( -1.3f, R + 4.4f ), new( -1.5f, R + 4.55f ), new( -2f, R + 4.5f ) }, rect, true ); B( "base" ); Top( BITUMEN, a + 1.4f, b - 1.4f, yt + 1.4f, y1 - 1.4f, R + 4.35f );
		foreach ( var (cx, cy) in new[] { (a + 1.9f, y1 - 1.9f), (b - 1.9f, y1 - 1.9f), (a + 1.9f, yt + 1.9f), (b - 1.9f, yt + 1.9f) } ) { B( "copperr" ); Lathe( METAL, V3( cx, cy, R + 4.4f ), 8, (.28f, 0), (.22f, .3f), (.09f, .5f), (.2f, .75f), (.03f, 1f), (.015f, 1.9f) ); }
		B( "copper" ); foreach ( float yy in new[] { y1 - 1.9f, yt + 1.9f } ) { Bar( METAL, V3( a + 1.9f, yy, R + 4.95f ), V3( b - 1.9f, yy, R + 4.95f ), .04f, .05f ); for ( float x = a + 2.4f; x < b - 1.9f; x += .5f ) Bar( METAL, V3( x, yy, R + 4.4f ), V3( x, yy, R + 5.15f ), .03f, .03f ); }
		void Dormer( (Vector3 o, Vector3 u, Vector3 n) f, float c )
		{
			float z = R + .9f, zt = z + 1.9f; B( "lime" ); OB( f, PLASTER, c - .85f, c - .55f, -1.8f, -.42f, z - .3f, zt ); OB( f, PLASTER, c + .55f, c + .85f, -1.8f, -.42f, z - .3f, zt ); OB( f, PLASTER, c - .55f, c + .55f, -1.0f, -.42f, z - .3f, z ); WinC( (f.o - f.n * .42f, f.u, f.n), c - .55f, c + .55f, z, zt, "cream", 1, .1f );
			B( "lime" ); FQ( f, PLASTER, V3( c - 1f, -.36f, zt ), V3( c + 1f, -.36f, zt ), V3( c, -.36f, zt + .7f ) ); B( "copper" ); foreach ( int s in new[] { -1, 1 } ) { var p = new[] { V3( c + s * 1.05f, -.3f, zt - .02f ), V3( c + s * 1.05f, -1.9f, zt - .02f ), V3( c, -1.9f, zt + .78f ), V3( c, -.3f, zt + .78f ) }; FQ( f, METAL, s > 0 ? p : p.Reverse().ToArray() ); } OB( f, METAL, c - 1.05f, c + 1.05f, -1.9f, -.3f, zt - .1f, zt - .02f );
		}
		foreach ( float c in new[] { 3.6f, 8.4f } ) { Dormer( Fr( b, y1, 0, 1 ), c ); Dormer( Fr( a, yt, 0, -1 ), c ); } var side = a == x0 ? Fr( a, y1, -1, 0 ) : Fr( b, yt, 1, 0 ); foreach ( float c in new[] { 3.8f, 8.5f, 13.2f } ) Dormer( side, c );
	}
	Put( "aircon_unit_large_64x64_a", V3( -212, -209, R + 4.35f ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -178, -209, R + 4.35f ), 0, root ); B( "alu" ); foreach ( float x in new[] { -212f, -178f } ) Lathe( METAL, V3( x, -204.5f, R + 4.35f ), 8, (.08f, 0), (.05f, 3f), (.03f, 6.5f), (.08f, 6.55f), (.01f, 6.7f) ); B( "burg" ); foreach ( float x in new[] { -212f, -178f } ) { var f = Fr( x, -204.5f, 0, -1 ); FV( f, PLAIN, .05f, 1.9f, .01f, R + 9.6f, R + 10.75f ); var g2 = Fr( x, -204.5f, 0, 1 ); FV( g2, PLAIN, -1.9f, -.05f, .01f, R + 9.6f, R + 10.75f ); }
	Balus( V3( xe - .3f, yc - .25f, R ), V3( xw + .3f, yc - .25f, R ), "lime", 1.15f, 4.3f ); Balus( V3( xw + .3f, yt + .25f, R ), V3( xe - .3f, yt + .25f, R ), "lime", 1.15f, 4.3f );
	{	// roof sign on a steel frame above the parapet
		B( "black" ); for ( float x = -203.6f; x <= -186.3f; x += 2.45f ) { Bar( METAL, V3( x, yc - .85f, R ), V3( x, yc - .85f, R + 4.5f ), .1f, .1f ); Bar( METAL, V3( x, yc - 2.7f, R ), V3( x, yc - .9f, R + 3.6f ), .07f, .07f ); } foreach ( float z in new[] { 1.7f, 2.9f, 4.4f } ) Bar( METAL, V3( -203.7f, yc - .85f, R + z ), V3( -186.3f, yc - .85f, R + z ), .08f, .08f );
		Text( "IRONVALE GRAND", V3( -195, yc - .72f, R + 3.0f ), V3( 0, 1, 0 ), 1.28f, new Color( 1f, .86f, .62f ), "Georgia", 700 );
	}
	// sky terrace: timber pergola, bar, seating
	B( "walnut" ); foreach ( float x in new[] { -192.6f, -189.4f, -186.2f } ) foreach ( float y in new[] { -215.4f, -209.6f } ) Bar( WOODA, V3( x, y, R ), V3( x, y, R + 2.7f ), .16f, .16f ); foreach ( float y in new[] { -215.4f, -209.6f } ) Bar( WOODA, V3( -193.2f, y, R + 2.8f ), V3( -185.6f, y, R + 2.8f ), .1f, .22f ); for ( float x = -193f; x < -185.6f; x += .6f ) Bar( WOODA, V3( x, -216f, R + 2.98f ), V3( x, -209f, R + 2.98f ), .06f, .14f );
	{ var f = Fr( -193f, -212.6f, -1, 0 ); OB( f, WOODA, -1.6f, 1.6f, -.6f, 0, R, R + 1.05f ); B( "marble" ); OB( f, TERRAZZO, -1.7f, 1.7f, -.7f, .12f, R + 1.05f, R + 1.11f ); }
	foreach ( var (x, y, w) in new[] { (-187.2f, -214.4f, 90f), (-190.4f, -210.6f, -90f) } ) Put( SOFA, V3( x, y, R ), w, root ); foreach ( var (x, y) in new[] { (-187.2f, -212.9f), (-190.4f, -212.1f) } ) Put( "coffeetablea", V3( x, y, R ), 90, root ); foreach ( var (x, y) in new[] { (-196.6f, -206.4f), (-188f, -206.2f) } ) { Put( "tablerounda", V3( x, y, R ), 0, root ); for ( int i = 0; i < 3; i++ ) { var q = Rotation.FromYaw( 40 + 120 * i ).Forward; Put( CHAIR, V3( x, y, R ) + q * .72f, 220 + 120 * i, root ); } }
	Planter( -204.9f, -203.9f, -211f, -204f, R, .6f, "greystone" ); Planter( -199.2f, -194.4f, -216.2f, -215.2f, R, .6f, "greystone" );

	// ---- porte-cochere and forecourt
	bld = "Porte-cochere"; B( "base" ); Top( SETTS, -218.6f, x1 + .1f, -200f, -189.2f, 43.14f ); Top( SETTS, -218.6f, x0 + .05f, y0 - .6f, -200f, 43.14f ); B( "lime" ); OB( Fr( -203f, -200f, 0, 1 ), TERRAZZO, -16f, 0, 0, 1.7f, 42.9f, F );
	const float cz = 47.95f; var pc = Fr( -187.5f, -200f, 0, 1 ); B( "lime" ); OB( pc, PLASTER, 0, 15, 0, 9.6f, cz, cz + .75f ); var pr = new Vector2[] { new( -202.5f, -200 ), new( -202.5f, -190.4f ), new( -187.5f, -190.4f ), new( -187.5f, -200 ) }.Reverse().ToArray();
	Sweep( PLASTER, new Vector2[] { new( 0, cz + .5f ), new( .12f, cz + .56f ), new( .3f, cz + .66f ), new( .34f, cz + .8f ), new( 0, cz + .86f ) }, pr ); Sweep( PLASTER, new Vector2[] { new( 0, cz ), new( .06f, cz ), new( .06f, cz + .12f ), new( 0, cz + .14f ) }, pr );
	foreach ( float a in new[] { .8f, 4.6f, 10.4f, 14.2f } ) { var c = At( pc, a, 8.7f, F ); B( "limer" ); Lathe( PLASTER, c, 18, (.44f, .5f), (.4f, .56f), (.38f, .62f), (.33f, cz - F - .35f), (.4f, cz - F - .28f), (.42f, cz - F - .2f) ); B( "lime" ); var q = Fr( c.x, c.y, 0, 1 ); OB( q, PLASTER, -.55f, .55f, -.55f, .55f, 43f, F + .5f ); OB( q, PLASTER, -.5f, .5f, -.5f, .5f, cz - .2f, cz ); }
	Balus( V3( -187.7f, -190.6f, cz + .75f ), V3( -202.3f, -190.6f, cz + .75f ), "lime", .85f, 3.6f ); Balus( V3( -187.7f, -199.6f, cz + .75f ), V3( -187.7f, -190.6f, cz + .75f ), "lime", .85f, 3 ); Balus( V3( -202.3f, -190.6f, cz + .75f ), V3( -202.3f, -199.6f, cz + .75f ), "lime", .85f, 3 );
	for ( int i = 0; i < 4; i++ ) for ( int j = 0; j < 3; j++ ) { float a = 1.95f + i * 3.7f, d = 1.8f + j * 2.9f; B( "linen" ); OB( pc, PLASTER, a - 1.5f, a + 1.5f, d - 1.15f, d + 1.15f, cz - .05f, cz ); B( "gold" ); OB( pc, METAL, a - .33f, a + .33f, d - .33f, d + .33f, cz - .12f, cz - .05f ); B( "bulb" ); OB( pc, EMIT, a - .27f, a + .27f, d - .27f, d + .27f, cz - .135f, cz - .12f ); }
	Text( "THE IRONVALE GRAND", V3( -195, -190.36f, cz + .3f ), V3( 0, 1, 0 ), .3f, new Color( .23f, .17f, .10f ), "Georgia" ); LampAt( -195, -194.5f, cz - .9f, 13, 2.2f ); B( "burg" ); OB( Fr( -193.5f, -200, 0, 1 ), FABRIC, 0, 3, 0, 5.2f, F - .05f, F + .012f );
	foreach ( var (a, b) in new[] { (-214.5f, -204.4f), (-185.6f, -175.5f) } ) { Planter( a, b, -191.7f, -190.2f, 43.1f, .45f, "greystone", false ); for ( float x = a + 1; x < b; x += 2.7f ) { Put( "beech_bush_regular_small", V3( x, -190.95f, 43.45f ), x * 77 % 360, root, .55f, null, false ); Put( x > -200 ? "summer_flowers_01" : "summer_flowers_03", V3( x + 1.3f, -190.95f, 43.5f ), x * 50 % 360, root, .9f, null, false ); } }
	foreach ( float x in new[] { -199.6f, -190.4f } ) { Planter( x - .5f, x + .5f, -199.6f, -198.6f, F, .7f, "bronze", false ); Put( "beech_shrub_tall_small", V3( x - .15f, -199.2f, F + .55f ), 40, root, .5f, null, false ); }

	// ---- stair core and lifts, ground to roof
	bld = "Hotel stair"; const float sx0 = -203f, sx1 = -199.6f, sy0 = -216.6f, sy1 = -211.4f; float top2 = R + 3f;
	{
		var iS = Fr( sx1, sy0 + .002f, 0, 1 ); var stairOps = new List<(float, float, float, float)>(); for ( int k = 1; k < N - 1; k++ ) { float z = L2 + k * H + 2.375f; stairOps.Add( (sx1 + 201.3f - .45f, sx1 + 201.3f + .45f, z, z + 1.5f) ); } Wall( iS, 3.4f, F - .1f, top2, .002f, SMOOTH, null, "linen", "linen", stairOps.ToArray() );
		Wall( Fr( sx0, sy1, 1, 0 ) with { Item1 = V3( sx0, sy0, 0 ) }, 5.2f, F - .1f, top2, .2f, SMOOTH, SMOOTH, "linen", "linen" ); Wall( (V3( sx1, sy1, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), 5.2f, F - .1f, top2, .2f, SMOOTH, SMOOTH, "linen", "linen" );
		var inN = Fr( sx0, sy1, 0, -1 ); float dc = 1.0f; Wall( inN, 3.4f, F - .1f, top2, .2f, SMOOTH, null, "linen", "linen", (dc - HW, dc + HW, F, F + DH), (dc - HW, dc + HW, L2, L2 + DH), (dc - HW, dc + HW, R + .02f, R + .02f + DH) );
		B( "conc" ); Top( CONCR, sx0 - .1f, sx1 + .1f, sy0 - .1f, sy1 + .1f, F ); B( "linen" ); Under( SMOOTH, sx0, sx1, sy0, sy1, top2 );
		void Turn( float z, float r ) { const float tr = .28f; float run = 9 * tr, zl = z + 10 * r, ys = -212.75f; Flight( Fr( sx1, ys, 0, 1 ), 0, 1.6f, z, 10, r, tr, CONCR, "conc" ); Flight( Fr( sx0, ys - run, 0, -1 ), 0, 1.6f, zl, 10, r, tr, CONCR, "conc" ); B( "conc" ); OB( Fr( sx0, ys - run, 0, 1 ), CONCR, -3.4f, 0, sy0 - ys + run, 0, zl - .2f, zl - .001f ); OB( Fr( sx0, sy1, 0, 1 ), CONCR, -3.4f, 0, ys - sy1, 0, z + 20 * r - .2f, z + 20 * r );
			B( "black" ); Rail( V3( sx1 - 1.63f, ys, z + r * .5f ), V3( sx1 - 1.63f, ys - run, zl - r * .5f ), .95f, .36f ); Rail( V3( sx0 + 1.63f, ys - run, zl + r * .5f ), V3( sx0 + 1.63f, ys, z + 20 * r - r * .5f ), .95f, .36f ); }
		Turn( F, .175f ); Turn( F + 3.5f, .175f ); for ( int k = 0; k < N; k++ ) Turn( L2 + k * H, H / 20 );
		B( "black" ); Rail( V3( sx1 - 1.65f, -212.72f, R ), V3( sx1, -212.72f, R ), 1, .3f );
		for ( int k = 0; k <= N; k++ ) { float z = L2 + k * H; Text( k == N ? "ROOF" : $"{k + 3}", V3( sx1 - .9f, sy1 - .02f, z + 1.75f ), V3( 0, -1, 0 ), k == N ? .2f : .42f, new Color( .3f, .1f, .08f ), "Georgia" ); if ( k is > 0 and < N ) Locked( sx0 + dc, sy1 - .06f, z, -90, "metaldoor03a", FRM, cream2 ); B( "alu" ); OF( inN, PLAIN, 2.2f, 2.8f, 0, .06f, z + 2.75f, z + 2.88f ); B( "emit" ); OF( inN, EMIT, 2.22f, 2.78f, .05f, .07f, z + 2.77f, z + 2.86f ); }
		foreach ( float z in new[] { 46.6f, 55f, 63.5f, 72f, 80.6f } ) LampAt( -201.3f, -213.4f, z + 2f, 8.5f, 1.5f, soft );
		DoorAt( sx0 + dc, sy1 + .1f, F, 90, "wooden_door_01d", FR1, 0, walnut ); foreach ( float z in new[] { F, L2 } ) Text( "STAIRS", V3( sx0 + dc, sy1 + .23f, z + (z == F ? 2.98f : 1.7f) ), V3( 0, 1, 0 ), .1f, new Color( .35f, .22f, .1f ), "Georgia" ); DoorAt( sx0 + dc, sy1 + .1f, L2, 90, "metaldoor03a", FRM, 0, cream2 ); DoorAt( sx0 + dc, sy1 + .1f, R + .02f, 90, "metaldoor04a", FRM, 95, new Color( .4f, .42f, .4f ) );
		// roof bulkhead
		foreach ( var (f, l) in new[] { (Fr( sx0 - .2f, sy1 + .2f, -1, 0 ), 5.6f), (Fr( sx1 + .2f, sy0 - .2f, 1, 0 ), 5.6f), (Fr( sx0 - .2f, sy0 - .2f, 0, -1 ), 3.8f) } ) Wall( f, l, R, top2, 0, BRICKH, null, "brickh", "brickh" ); Wall( Fr( sx1 + .2f, sy1 + .2f, 0, 1 ), 3.8f, R, top2, .2f, BRICKH, null, "brickh", "brickh", (3.6f - dc - HW, 3.6f - dc + HW, R + .02f, R + .02f + DH) );
		B( "base" ); Top( BITUMEN, sx0 - .2f, sx1 + .2f, sy0 - .2f, sy1 + .2f, top2 + .05f ); Coping( new Vector2[] { new( sx0 - .2f, sy1 + .2f ), new( sx0 - .2f, sy0 - .2f ), new( sx1 + .2f, sy0 - .2f ), new( sx1 + .2f, sy1 + .2f ) }, top2, "lime", PLASTER, .2f, .1f, true ); Put( SECL, V3( sx0 + 2.6f, sy1 + .2f, R + 2.6f ), 90, root );
	}
	void Lifts( float z, float x, bool sign )
	{	// lift fronts on the wall at y -211.2, facing north
		var f = Fr( x + 2.4f, -211.2f, 0, 1 ); foreach ( float a in new[] { 1.15f, 3.65f } ) { B( "gold" ); OF( f, METAL, a - .85f, a - .62f, 0, .07f, z, z + 2.5f ); OF( f, METAL, a + .62f, a + .85f, 0, .07f, z, z + 2.5f ); OF( f, METAL, a - .85f, a + .85f, 0, .09f, z + 2.3f, z + 2.62f ); B( "alu" ); FV( f, METAL, a - .62f, a - .006f, .02f, z, z + 2.3f ); FV( f, METAL, a + .006f, a + .62f, .02f, z, z + 2.3f ); B( "black" ); FV( f, PLAIN, a - .01f, a + .01f, .021f, z, z + 2.3f ); FV( f, PLAIN, a - .3f, a + .3f, .095f, z + 2.38f, z + 2.55f ); B( "gold" ); OF( f, METAL, a + 1.05f, a + 1.17f, 0, .03f, z + 1.1f, z + 1.32f ); }
		if ( sign ) Text( "LIFTS CLOSED - PLEASE USE THE STAIRS", At( f, 2.4f, .03f, z + 2.78f ), f.n, .075f, new Color( .35f, .22f, .1f ), "Georgia" );
	}

	// ---- ground floor
	bld = "Hotel lobby"; float xi0 = x0 + T, xi1 = x1 - T, yi0 = y0 + T, yi1 = y1 - T; var iN = (V3( x0, yi1, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )); (float, float, float, float)[] Flip( (float, float, float, float)[] o, float L ) => o.Select( q => (L - q.Item2, L - q.Item1, q.Item3, q.Item4) ).ToArray(); var inOps = Flip( nops, 46 );
	(string, string, float)[] pan = { (PANEL, "base", F + 1.5f), (STRIPE, "terra", CG) };
	(float, float, float, float)[] Sub( (float, float, float, float)[] o, float a0, float a1 ) => o.Where( q => q.Item2 > a0 && q.Item1 < a1 ).Select( q => (q.Item1 - a0, q.Item2 - a0, q.Item3, q.Item4) ).ToArray(); (Vector3, Vector3, Vector3) Sh( (Vector3 o, Vector3 u, Vector3 n) f, float a ) => (f.o + f.u * a, f.u, f.n);
	Lining( Sh( iN, 12.15f ), 21.7f, F, pan, Sub( inOps, 12.15f, 33.85f ) );
	B( "base" ); Holed( ( a, b, c, d ) => Top( CHECK, a, b, c, d, F ), xw, xe, -217f, y1 - .02f, sx0 - .1f, sx1 + .1f, sy0 - .1f, sy1 + .1f ); B( "linen" ); Holed( ( a, b, c, d ) => Under( EMBOSS, a, b, c, d, CG ), xw, xe, -221.6f, y1 - .1f, sx0 - .1f, sx1 + .1f, sy0 - .1f, sy1 + .1f );
	// cross walls between lobby and wings, each with a broad opening
	var wall1 = Fr( xw + .15f, -221.6f, 1, 0 ); (float, float, float, float)[] w1 = { (13.4f, 17.4f, F, F + 3.7f), (2.3f - HW, 2.3f + HW, F, F + DH) }; Wall( wall1, 21.2f, F, CG, .3f, null, null, "linen", "linen", w1 ); void Both( (Vector3 o, Vector3 u, Vector3 n) f, float L, float t, (string, string, float)[] a, (string, string, float)[] b, params (float, float, float, float)[] ops ) { Lining( f, L, F, a, ops ); Lining( (f.o + f.u * L - f.n * t, f.u * -1, f.n * -1), L, F, b, Flip( ops, L ) ); }
	(string, string, float)[] barWall = { (PANEL, "base", F + 1.5f), (PAPER_B, "base", CG) }; Both( wall1, 21.2f, .3f, pan, barWall, w1 );
	var wall2 = (V3( xe - .15f, yi1, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); (float, float, float, float)[] w2 = { (3.2f, 8.2f, F, F + 3.7f), (13.9f - HW, 13.9f + HW, F, F + DH), (19.4f - HW, 19.4f + HW, F, F + DH) }; Wall( wall2, 21.8f, F, CG, .3f, null, null, "linen", "linen", w2 ); (string, string, float)[] lounge = { (PANEL, "base", F + 1.5f), (PAPER_A, "base", CG) }; Both( wall2, 21.8f, .3f, pan, lounge, w2 );
	foreach ( var (f, a0, a1) in new[] { (wall1, 13.4f, 17.4f), (wall2, 3.2f, 8.2f) } ) foreach ( float d in new[] { 0f, -.42f } ) { B( "walnut" ); OB( f, WOODA, a0 - .3f, a0, d, d + .12f, F, F + 3.7f ); OB( f, WOODA, a1, a1 + .3f, d, d + .12f, F, F + 3.7f ); OB( f, WOODA, a0 - .4f, a1 + .4f, d - .02f, d + .16f, F + 3.7f, F + 4.1f ); }
	// back wall of the lobby with stair and lifts
	var bk = Fr( -190.4f, -211.2f, 0, 1 ); (float, float, float, float)[] bo = { (11.6f - HW, 11.6f + HW, F, F + DH) }; Lining( bk, 12.8f, F, pan, bo ); foreach ( var (f, L) in new[] { (Fr( -190.4f, -217f, 1, 0 ), 5.8f), ((V3( -203.2f, -211.2f, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), 5.8f), (Fr( -203.2f, -217f, 0, -1 ), 12.8f) } ) Lining( f, L, F, pan ); Lifts( F, -196.9f, true );
	foreach ( var (f, a, b) in new[] { (iN, 12.15f, 33.85f), (wall1, 0f, 21.2f), (wall2, 0f, 21.8f), (bk, 0f, 12.8f) } ) Crown( f, a, b, CG, "terra", 1.6f );
	// lobby columns and ceiling beams
	foreach ( float x in new[] { -202.2f, -187.8f } ) foreach ( float y in new[] { -203.6f, -208.4f } ) { B( "marble" ); Lathe( TERRAZZO, V3( x, y, F ), 20, (.42f, .55f), (.36f, .62f), (.32f, 5.3f) ); B( "walnut" ); OB( Fr( x, y, 0, -1 ), WOODA, -.45f, .45f, -.45f, .45f, F, F + .5f ); B( "goldr" ); Lathe( PLASTER, V3( x, y, F ), 20, (.45f, .5f), (.42f, .56f) ); Lathe( PLASTER, V3( x, y, F ), 16, (.32f, 5.25f), (.38f, 5.3f), (.34f, 5.4f), (.5f, 5.72f) ); B( "terra" ); OB( Fr( x, y, 0, -1 ), PLASTER, -.52f, .52f, -.52f, .52f, F + 5.72f, F + 5.85f ); }
	B( "terra" ); foreach ( float y in new[] { -203.6f, -208.4f } ) { OB( Fr( xw, y, 0, -1 ), PLASTER, 0, 22, -.3f, .3f, F + 5.85f, CG ); } foreach ( float x in new[] { -202.2f, -187.8f } ) OB( Fr( x, -200.4f, -1, 0 ), PLASTER, 0, 10.8f, -.3f, .3f, F + 5.86f, CG );
	Chandelier( -195, -206, CG, F + 4.4f, 1.25f, 12 ); LampAt( -195, -206, F + 3.9f, 15, 2.6f ); LampAt( -200, -219.3f, F + 4.6f, 9, 1.4f ); LampAt( -187.6f, -216.2f, F + 4.6f, 9, 1.4f ); Chandelier( -200, -219.3f, CG, F + 5.0f, .6f, 6 ); Chandelier( -187.5f, -216.3f, CG, F + 5.0f, .6f, 6 );
	{	// clock and sconces on the lobby back wall
		var c = At( bk, 6.3f, .02f, F + 4.4f ); B( "goldr" ); Tube( METAL, c, c + bk.n * .1f, .62f, .56f, 28 ); B( "linen" ); Tube( PLASTER, c + bk.n * .1f, c + bk.n * .105f, .5f, .5f, 28 ); B( "black" ); for ( int i = 0; i < 12; i++ ) { float t = MathF.Tau * i / 12; var d = bk.u * MathF.Sin( t ) + Vector3.Up * MathF.Cos( t ); Bar( METAL, c + bk.n * .11f + d * .38f, c + bk.n * .11f + d * .46f, .025f, .01f ); } Bar( METAL, c + bk.n * .12f, c + bk.n * .12f + (bk.u * -.5f + Vector3.Up * .86f) * .26f, .03f, .01f ); Bar( METAL, c + bk.n * .12f, c + bk.n * .12f + (bk.u * .87f + Vector3.Up * .5f) * .4f, .02f, .01f );
		foreach ( float a in new[] { .5f, 2.9f, 9.8f, 12.5f } ) Put( "sconce_wall_light", At( bk, a, 0, F + 2.7f ), 90, root ); foreach ( float a in new[] { 1.7f } ) Put( PIC1, At( bk, a, 0, F + 2.6f ), 90, root, 1.7f );
	}
	// rugs and seating
	foreach ( var (x, y, w, l) in new[] { (-198.6f, -205.9f, 2.6f, 3.6f), (-191.4f, -205.9f, 2.6f, 3.6f) } ) { B( "burg" ); OB( Fr( x, y, 0, -1 ), FABRIC, -w / 2, w / 2, -l / 2, l / 2, F, F + .012f ); B( "gold" ); OB( Fr( x, y, 0, -1 ), FABRIC, -w / 2 + .14f, w / 2 - .14f, -l / 2 + .14f, l / 2 - .14f, F + .01f, F + .016f ); B( "burg" ); OB( Fr( x, y, 0, -1 ), FABRIC, -w / 2 + .2f, w / 2 - .2f, -l / 2 + .2f, l / 2 - .2f, F + .012f, F + .02f ); Put( "coffeetablea", V3( x, y, F + .02f ), 0, root ); Put( SOFA, V3( x, y - 1.45f, F ), 90, root ); Put( ARMCH, V3( x - .75f, y + 1.5f, F ), -80, root ); Put( ARMCH, V3( x + .75f, y + 1.5f, F ), -100, root ); }


	// reception in the east wing
	bld = "Hotel reception"; B( "base" ); Top( CHEV, xe, xi1 + .05f, -211.4f, y1 - .02f, F ); B( "linen" ); Under( EMBOSS, xe, xi1 + .05f, -211.4f, y1 - .1f, CG ); var iE = (V3( xi1, y0, 0 ), V3( 0, 1, 0 ), V3( -1, 0, 0 )); iE = (V3( xi1, yi1, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); var ieOps = eops.Select( q => (42 - T - q.Item2, 42 - T - q.Item1, q.Item3, q.Item4) ).ToArray();
	Lining( Sh( iN, 34.15f ), 11.45f, F, lounge, Sub( inOps, 34.15f, 45.6f ) ); Lining( iE, 11f, F, lounge, Sub( ieOps, 0, 11f ) ); var rb = Fr( xi1, -211.4f, 0, 1 ); Lining( rb, 11.45f, F, lounge ); foreach ( var (f, l) in new[] { ((iN.Item1 + iN.Item2 * 34.15f, iN.Item2, iN.Item3), 11.45f), (iE, 11f), (rb, 11.45f) } ) Crown( f, 0, l, CG, "terra", 1.4f );
	{
		var f = (V3( -175.6f, -202.6f, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); B( "walnut" ); OB( f, WOODA, 0, 6.4f, -.7f, 0, F, F + 1.08f ); for ( int i = 0; i < 7; i++ ) OF( f, WOODA, .1f + i * .9f, .85f + i * .9f, 0, .025f, F + .24f, F + .94f ); B( "gold" ); OF( f, METAL, 0, 6.4f, 0, .04f, F, F + .1f ); B( "marble" ); OB( f, TERRAZZO, -.08f, 6.48f, -.78f, .1f, F + 1.08f, F + 1.14f );
		B( "walnut" ); var w = iE; OF( w, WOODA, 2.6f, 8.4f, 0, .3f, F, F + 3.1f ); OF( w, WOODA, 2.45f, 8.55f, 0, .4f, F + 3.1f, F + 3.3f ); B( "black" ); FV( w, PLAIN, 2.9f, 8.1f, .305f, F + 1.05f, F + 2.7f ); B( "walnut" ); for ( int i = 0; i <= 16; i++ ) OF( w, WOODA, 2.9f + i * .325f - .012f, 2.9f + i * .325f + .012f, .3f, .4f, F + 1.05f, F + 2.7f ); for ( int i = 0; i <= 5; i++ ) OF( w, WOODA, 2.9f, 8.1f, .3f, .4f, F + 1.05f + i * .33f - .012f, F + 1.05f + i * .33f + .012f );
		B( "gold" ); for ( int i = 0; i < 80; i++ ) if ( i * 7 % 5 != 0 ) FV( w, METAL, 3.03f + i % 16 * .325f, 3.09f + i % 16 * .325f, .35f, F + 1.12f + i / 16 * .33f, F + 1.26f + i / 16 * .33f );
		Text( "RECEPTION", At( w, 5.5f, .42f, F + 3.2f ), V3( -1, 0, 0 ), .12f, new Color( .95f, .78f, .42f ), "Georgia" ); Put( TILL, At( f, 5.6f, -.35f, F + 1.14f ), 0, root ); foreach ( float a in new[] { 1.1f, 3.2f } ) Put( DLAMP, At( f, a, -.35f, F + 1.14f ), 200, root );
		LampAt( -178.4f, -206, F + 4f, 11, 2f ); Chandelier( -180f, -206, CG, F + 4.6f, .85f, 8 );
	}
	Put( SOFA2, V3( -181.5f, -210.6f, F ), 90, root ); Put( "coffeetablea", V3( -181.5f, -209.2f, F ), 90, root ); Put( ARMCH, V3( -179.4f, -209.4f, F ), 150, root ); Put( ARMCH, V3( -182.6f, -201.6f, F ), -50, root ); Put( ARMCH, V3( -179.4f, -201.5f, F ), -130, root ); Put( "tablerounda", V3( -181f, -202.2f, F ), 0, root, .8f ); Put( PIC1, V3( -178f, -211.4f, F + 3.9f ), 90, root, 1.6f ); Put( PIC2, V3( -182f, -211.4f, F + 3.9f ), 90, root, 2f );

	// pre-function gallery
	bld = "Hotel gallery"; B( "carpet" ); Top( FABRIC, xw, xe, -221.6f, -217f, F );
	var pb = Fr( xi1, -221.6f, 0, 1 ); (float, float, float, float)[] pbo = { (17.6f - 1.32f, 17.6f + 1.32f, F, F + DH), (27.6f - 1.32f, 27.6f + 1.32f, F, F + DH), (39.6f - HW, 39.6f + HW, F, F + DH) }; Wall( pb, 45.2f, F, CG, .2f, null, null, "linen", "linen", pbo );
	Lining( Sh( pb, 11.75f ), 21.7f, F, pan, Sub( pbo, 11.75f, 33.45f ) ); Crown( pb, 11.75f, 33.45f, CG, "terra", 1.6f ); foreach ( float x in new[] { -190f, -200f } ) DoubleDoor( x, -221.7f, F, 90, "wooden_door_01a", 95, walnut ); Text( "BALLROOM", V3( -195, -221.57f, F + 2.3f ), V3( 0, 1, 0 ), .2f, new Color( .95f, .78f, .42f ), "Georgia" );
	foreach ( float x in new[] { -204.4f, -195f, -186.3f } ) Put( "sconce_wall_light", V3( x, -221.6f, F + 2.6f + (x == -195f ? .6f : 0) ), 90, root ); Put( BENCH, V3( -195, -217.6f, F ), -90, root );
	DoorAt( -206f, -219.3f, F, 0, "wooden_door_01a", FR1, 95, walnut );

	// bar and grill in the west wing
	bld = "Hotel bar"; B( "base" ); Top( CHEV, xi0 - .05f, xw, -221.7f, y1 - .02f, F ); B( "linen" ); Under( EMBOSS, xi0 - .05f, xw, -221.7f, y1 - .1f, CG ); var iW = (V3( xi0, y0, 0 ), V3( 0, 1, 0 ), V3( 1, 0, 0 )); var iwOps = wops.Select( q => (42 - q.Item2, 42 - q.Item1, q.Item3, q.Item4) ).ToArray();
	Lining( Sh( iN, .4f ), 11.45f, F, barWall, Sub( inOps, .4f, 11.85f ) ); Lining( Sh( iW, 20.4f ), 21.2f, F, barWall, Sub( iwOps, 20.4f, 41.6f ) ); Lining( Sh( pb, 33.75f ), 11.45f, F, barWall, Sub( pbo, 33.75f, 45.2f ) ); foreach ( var (f, a, b) in new[] { (iN, .4f, 11.85f), (iW, 20.4f, 41.6f), (pb, 33.75f, 45.2f) } ) Crown( f, a, b, CG, "walnut", 1.4f ); DoorAt( -212f, -221.7f, F, 90, "metaldoor03a", FRM, 95, cream2 );
	{	// bar counter on the east wall, south of the lobby opening
		var f = (V3( -208.6f, -209.6f, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); const float L = 8f; B( "walnut" ); OB( f, WOODA, 0, L, -.62f, 0, F, F + 1.06f ); for ( int i = 0; i < 8; i++ ) OF( f, WOODA, .1f + i * .985f, .9f + i * .985f, 0, .03f, F + .3f, F + .92f ); B( "marble" ); OB( f, TERRAZZO, -.1f, L + .1f, -.72f, .22f, F + 1.06f, F + 1.12f ); B( "goldr" ); Tube( METAL, At( f, 0, .18f, F + .22f ), At( f, L, .18f, F + .22f ), .025f, -1, 8 ); for ( float a = .3f; a < L; a += 1.85f ) Tube( METAL, At( f, a, 0, F + .22f ), At( f, a, .18f, F + .22f ), .015f, -1, 6 );
		var w = (V3( -206.15f, -209.4f, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); B( "walnut" ); OB( w, WOODA, .3f, 7.9f, 0, .5f, F, F + .95f ); OB( w, WOODA, .3f, 7.9f, 0, .1f, F + .95f, F + 3.2f ); OB( w, WOODA, .15f, 8.05f, 0, .5f, F + 3.2f, F + 3.45f ); foreach ( float a in new[] { .3f, 2.7f, 5.3f, 7.7f } ) OB( w, WOODA, a, a + .2f, .1f, .42f, F + .95f, F + 3.2f ); foreach ( float z in new[] { 1.5f, 2.05f, 2.6f } ) OB( w, WOODA, .5f, 7.7f, .1f, .36f, F + z, F + z + .03f ); B( "bulb" ); foreach ( float z in new[] { 1.5f, 2.05f, 2.6f } ) OB( w, EMIT, .55f, 7.65f, .1f, .115f, F + z + .05f, F + z + .07f );
		var bc = new[] { "green", "oxide", "goldr", "alu", "burg", "navy" }; for ( int i = 0; i < 66; i++ ) { float a = .72f + i % 22 * .32f, z = F + 1.53f + i / 22 * .55f; if ( MathF.Abs( a - 2.8f ) < .16f || MathF.Abs( a - 5.4f ) < .16f ) continue; float h = .26f + i * 7 % 4 * .025f; B( bc[i * 5 % 6] ); Lathe( PLAIN, At( w, a, .23f, z ), 6, (.04f, 0), (.04f, h * .6f), (.014f, h * .78f), (.014f, h) ); }
		foreach ( float a in new[] { .8f, 2.2f, 3.6f, 5f, 6.4f, 7.5f } ) { var c = At( f, a, .62f, F ); B( "darkpipe" ); Lathe( METAL, c, 10, (.22f, 0), (.2f, .03f), (.03f, .05f), (.03f, .7f) ); B( "burg" ); Lathe( FABRIC, c, 12, (.17f, .7f), (.19f, .74f), (.18f, .8f) ); }
		Put( TILL, At( f, 7.2f, -.4f, F + 1.12f ), 180, root ); B( "goldr" ); foreach ( float a in new[] { 3f, 3.2f, 3.4f } ) { Lathe( METAL, At( f, a, -.35f, F + 1.12f ), 8, (.04f, 0), (.025f, .05f), (.025f, .34f), (.035f, .36f), (.01f, .46f) ); }
		foreach ( float a in new[] { 1.2f, 3.2f, 5.2f, 7.1f } ) { var c = At( f, a, -.1f, F + 2.55f ); Put( "pendant_light", c, 0, root, 1.2f, null, false ); B( "cord" ); Tube( METAL, c, c.WithZ( CG ), .007f, -1, 6, false ); Bulb( c - Vector3.Up * .28f, .05f ); }
		Text( "THE COPPER ROOM", At( w, 4.1f, .53f, F + 3.325f ), V3( -1, 0, 0 ), .13f, new Color( .95f, .78f, .42f ), "Georgia" );
	}
	int bt = 0; foreach ( var (x, y) in new[] { (-215.6f, -202.3f), (-212.1f, -202.6f), (-208.6f, -202.4f), (-215.8f, -205.9f), (-212.2f, -206.2f), (-215.8f, -209.6f), (-212.4f, -210.2f), (-215.7f, -219.4f) } )
	{
		Put( "tablerounda", V3( x, y, F ), 0, root ); B( "linen" ); Lathe( PLASTER, V3( x, y, F + .79f ), 14, (.54f, -.22f), (.5f, .0f), (.5f, .012f) ); float t0 = 30 + 41 * bt++; for ( int i = 0; i < (bt % 3 == 0 ? 3 : 2); i++ ) { float t = t0 + (bt % 3 == 0 ? 120 : 180) * i; var q = Rotation.FromYaw( t ).Forward; Put( CHAIR, V3( x, y, F ) + q * .72f, t + 180, root ); }
		B( "goldr" ); Lathe( METAL, V3( x + .05f, y, F + .8f ), 8, (.05f, 0), (.02f, .02f), (.015f, .14f) ); Bulb( V3( x + .05f, y, F + 1.0f ), .045f );
	}
	LampAt( -212f, -205.4f, F + 3.6f, 10, 1.7f ); LampAt( -211.6f, -215.2f, F + 3.6f, 10, 1.9f ); foreach ( var (x, y) in new[] { (-212f, -205.4f), (-213.4f, -215.2f) } ) Chandelier( x, y, CG, F + 4.3f, .75f, 8 ); foreach ( var (x, y, w) in new[] { (-216.4f, -213.9f, 90f) } ) Put( S + "home/umbrella_stand/umbrella_stand.vmdl", V3( -217.2f, -217.2f, F ), w, root );
	foreach ( float a in new[] { 1.4f, 5.4f, 10.05f } ) Put( PIC1, At( Sh( pb, 33.75f ), a, 0, F + 2.4f ), 90, root, 1.3f );

	// kitchen
	bld = "Hotel service"; (string, string, float)[] tiled = { (WHITETILE, "base", F + 2.4f), (PLASTER, "white", CG) }; (string, string, float)[] plain = { (PLASTER, "linen", CG) };
	var kE = Fr( -205.8f, yi0, 1, 0 ); (float, float, float, float)[] ko = { (16.4f - HW, 16.4f + HW, F, F + DH) }; Wall( kE, 19.8f, F, CG, .2f, null, null, "linen", "linen", ko );
	(string, string, float)[] ball = { (PANELW, "base", F + 1.5f), (STRIPE, "terra", CG) }; Lining( kE, 19.8f, F, ball, ko ); Lining( (V3( -206f, -221.8f, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), 19.8f, F, tiled, Flip( ko, 19.8f ) ); Lining( Sh( iW, .4f ), 19.8f, F, tiled, Sub( iwOps, .4f, 20.2f ) );
	Lining( Fr( -206f, yi0, 0, 1 ), 11.6f, F, tiled, (12 - 5 - HW, 12 - 5 + HW, F, F + DH) ); var pbB = (V3( xi0, -221.8f, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )); var pbf = Flip( pbo, 45.2f ); Lining( pbB, 11.6f, F, tiled, Sub( pbf, 0, 11.6f ) );
	B( "base" ); Top( WHITETILE, xi0 - .05f, -206f + .1f, y0 + .02f, -221.7f, F ); B( "white" ); Under( CEIL, xi0 - .05f, -205.9f, y0 + .1f, -221.7f, F + 4.9f ); DoorAt( -205.9f, yi0 + 16.4f, F, 0, "metaldoor03a", FRM, 95, cream2 ); DoorAt( -213f, y0 + .2f, F, 90, "metaldoor04a", FRM, 0, new Color( .35f, .42f, .4f ) );
	foreach ( var (x, y) in new[] { (-212.5f, -227.4f), (-212.5f, -231.6f) } ) Put( COUNTER, V3( x, y, F + .02f ), 0, root, .85f ); for ( int i = 0; i < 4; i++ ) Put( "old_cooker", V3( -216.9f, -226.5f - i * .85f, F ), 0, root ); Put( "fridge", V3( -207f, -230.4f, F ), 180, root ); Put( "fridge", V3( -207f, -231.4f, F ), 180, root ); foreach ( float y in new[] { -234f, -236f } ) Put( SHELF, V3( -206.6f, y, F ), 180, root ); Put( SHELF, V3( -216.9f, -238.4f, F ), 0, root ); Put( "microwave", V3( -212.5f, -231f, F + .92f ), 0, root ); Put( SINK, V3( xi0, -233f, F ), 0, root ); Put( SINK, V3( xi0, -234f, F ), 0, root );
	B( "alu" ); OB( Fr( xi0, -230f, 1, 0 ), METAL, 0, 4.4f, 0, 1.1f, F + 2.1f, F + 2.45f ); OB( Fr( xi0, -230f, 1, 0 ), METAL, 1.6f, 2.8f, 0, .5f, F + 2.45f, F + 4.9f ); foreach ( float y in new[] { -225.5f, -231.5f, -237.5f } ) Troffer( -212f, y, F + 4.9f, false ); LampAt( -212f, -231f, F + 4f, 13, 1.8f, soft );

	// restrooms
	(string, string, float)[] rest = { (WHITETILE, "sage", F + 2.2f), (PLASTER, "linen", F + 3.2f) }; B( "base" ); Top( WHITETILE, xe, xi1 + .05f, -221.7f, -211.4f, F ); B( "white" ); Under( SMOOTH, xe, xi1 + .05f, -221.6f, -211.55f, F + 3.2f ); var iEr = Sh( iE, 11.2f ); Lining( iEr, 10f, F, rest ); Lining( Sh( pb, 0 ), 11.45f, F, rest ); Lining( (V3( xe + .15f, -211.6f, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )), 11.45f, F, rest );
	Wall( Fr( xi1, -216.4f, 0, 1 ), 11.45f, F, F + 3.2f, .2f, WHITETILE, WHITETILE, "sage", "sage" );
	foreach ( var (yb, s, door, nm) in new[] { (-216.4f, 1, -214.3f, "WOMEN"), (-221.6f, 1, -219.8f, "MEN") } )
	{
		DoorAt( xe, door, F, 0, "wooden_door_01d", FR1, 95, walnut ); Text( nm, V3( xe - .16f, door - 1.05f, F + 1.75f ), V3( -1, 0, 0 ), .1f, new Color( .95f, .78f, .42f ), "Georgia" );
		for ( int i = 0; i < 3; i++ ) { float x = -173.2f - i * 1.35f; Put( WC, V3( x, yb + .5f, F ), 90, root ); B( "navy" ); OB( Fr( x - .68f, yb, 0, 1 ), PLAIN, -.015f, .015f, 0, 1.6f, F + .15f, F + 2.05f ); OB( Fr( x - .68f, yb + 1.6f, 0, 1 ), PLAIN, -1.35f, -.98f, -.03f, 0, F + .15f, F + 2.05f ); }
		for ( int i = 0; i < 3; i++ ) Put( SINK, V3( -181.6f + i * .95f, yb, F ), 90, root ); B( "alu" ); OF( Fr( -178.9f, yb, 0, 1 ), METAL, 0, 3.4f, 0, .02f, F + 1.25f, F + 2.1f ); Put( DRYER, V3( -182.9f, yb, F + 1.3f ), 90, root ); Troffer( -178f, yb + 2.6f, F + 3.2f, false ); Troffer( -182f, yb + 2.6f, F + 3.2f, false );
	}
	LampAt( -178.5f, -216.4f, F + 2.6f, 9, 1.4f, soft );

	// ballroom: empty, 26.8 x 19.8 m, 6 m clear
	bld = "Hotel ballroom"; const float bx0 = -205.8f, bx1 = -179f, by0 = -241.6f, by1 = -221.8f; B( "base" ); Top( HERR, bx0 - .1f, bx1 + .1f, y0 + .02f, by1 + .1f, F ); B( "linen" ); Under( EMBOSS, bx0, bx1, by0, by1, CG );
	Lining( (V3( bx0, by1, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )), 26.8f, F, ball, Sub( pbf, 11.8f, 38.6f ) ); var bE = (V3( bx1, by1, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); (float, float, float, float)[] beo = { (9.9f - 1.32f, 9.9f + 1.32f, F, F + DH) }; Wall( bE, 19.8f, F, CG, .2f, null, null, "linen", "linen", beo ); Lining( bE, 19.8f, F, ball, beo ); DoubleDoor( bx1 + .1f, by1 - 9.9f, F, 0, "wooden_door_01a", 95, cream2 );
	var bS = Fr( bx1, by0, 0, 1 ); Lining( bS, 26.8f, F, ball, sops.Select( q => (39 - q.Item2, 39 - q.Item1, q.Item3, q.Item4) ).Where( q => q.Item2 > 0 && q.Item1 < 26.8f ).ToArray() ); var bN = (V3( bx0, by1, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 ));
	foreach ( var (f, l) in new[] { (bN, 26.8f), (bS, 26.8f), (bE, 19.8f), (kE, 19.8f) } ) { Crown( f, 0, l, CG, "terra", 1.6f ); Crown( f, 0, l, CG - .55f, "gold", .35f ); }
	foreach ( var (f, at) in new[] { (bN, new[] { .3f, 3.4f, 8.2f, 10.8f, 13.4f, 18.2f, 20.8f, 23.6f, 26.5f }), (bS, new[] { .3f, 5.8f, 10.4f, 16.4f, 21f, 25.4f }), (bE, new[] { 4f, 8f, 11.8f, 15.8f }), (kE, new[] { 4f, 8f, 12f, 14.7f }) } ) foreach ( float a in at ) { B( "terra" ); OF( f, PLASTER, a - .3f, a + .3f, 0, .11f, F, CG - .6f ); B( "gold" ); OF( f, PLASTER, a - .36f, a + .36f, 0, .17f, CG - 1f, CG - .62f ); OF( f, PLASTER, a - .34f, a + .34f, 0, .14f, F, F + .3f ); }
	B( "terra" ); for ( int i = 1; i < 4; i++ ) OB( Fr( bx0 + i * 6.7f, by0, -1, 0 ), PLASTER, -19.8f, 0, -.2f, .2f, CG - .2f, CG ); for ( int i = 1; i < 3; i++ ) OB( Fr( bx0, by0 + i * 6.6f, 0, -1 ), PLASTER, 0, 26.8f, -.2f, .2f, CG - .199f, CG );
	for ( int i = 0; i < 4; i++ ) for ( int j = 0; j < 3; j++ ) { var c = V3( bx0 + 3.35f + i * 6.7f, by0 + 3.3f + j * 6.6f, CG ); B( "goldr" ); Lathe( METAL, c, 20, (.02f, -.14f), (.55f, -.12f), (.62f, -.02f), (.62f, -.001f) ); B( "bulb" ); Tube( EMIT, c - Vector3.Up * .15f, c - Vector3.Up * .13f, .5f, .5f, 20 ); }
	foreach ( float x in new[] { -199.1f, -185.7f } ) LampAt( x, -231.7f, CG - 1.6f, 16, 2.6f );
	panelLeaves.Add( (At( south, 23.62f, -.05f, F ), V3( 1, 0, 0 ), 1.96f, 3.66f, -105, "green") ); panelLeaves.Add( (At( south, 27.58f, -.05f, F ), V3( -1, 0, 0 ), 1.96f, 3.66f, 105, "green") );

	// function room, empty
	bld = "Hotel function room"; (string, string, float)[] fr = { (PANELW, "base", F + 1.5f), (STRIPE, "sage", CG) }; B( "base" ); Top( BOARDS, -178.9f, xi1 + .05f, y0 + .02f, by1 + .1f, F ); B( "linen" ); Under( EMBOSS, -178.8f, xi1, by0, by1, CG ); Lining( Fr( -178.8f, by0, 1, 0 ), 19.8f, F, fr, Flip( beo, 19.8f ) ); Lining( Sh( iE, 21.4f ), 19.8f, F, fr, Sub( ieOps, 21.4f, 41.2f ) ); Lining( (V3( -178.8f, by1, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )), 6.4f, F, fr ); Lining( Fr( xi1, by0, 0, 1 ), 6.4f, F, fr, (46 - .4f - 43.9f, 46 - .4f - 41.1f, F, F + 3.1f) );
	foreach ( var (f, l) in new[] { (Fr( -178.8f, by0, 1, 0 ), 19.8f), (Sh( iE, 21.4f ), 19.8f) } ) Crown( f, 0, l, CG, "terra", 1.4f ); foreach ( float y in new[] { -225.5f, -231.7f, -237.9f } ) { var c = V3( -175.6f, y, CG ); B( "goldr" ); Lathe( METAL, c, 16, (.02f, -.14f), (.45f, -.12f), (.5f, -.001f) ); B( "bulb" ); Tube( EMIT, c - Vector3.Up * .15f, c - Vector3.Up * .13f, .4f, .4f, 16 ); } LampAt( -175.6f, -231.7f, CG - 1.6f, 13, 1.8f );
	panelLeaves.Add( (At( south, 41.12f, -.05f, F ), V3( 1, 0, 0 ), 1.36f, 3.06f, -105, "green") ); panelLeaves.Add( (At( south, 43.88f, -.05f, F ), V3( -1, 0, 0 ), 1.36f, 3.06f, 105, "green") );
	// rear signs, lights and services
	bld = "Hotel sides"; Text( "BALLROOM ENTRANCE", At( south, 25.6f, .02f, F + 4.15f ), V3( 0, -1, 0 ), .24f, new Color( .95f, .88f, .72f ), "Georgia" ); Text( "DELIVERIES", At( south, 5f, .02f, F + 3.2f ), V3( 0, -1, 0 ), .16f, new Color( .95f, .88f, .72f ), "Georgia" ); Text( "FUNCTION ROOM", At( south, 42.5f, .02f, F + 3.45f ), V3( 0, -1, 0 ), .16f, new Color( .95f, .88f, .72f ), "Georgia" ); foreach ( float a in new[] { 7f, 22.4f, 40f } ) Put( SECL, At( south, a, 0, F + 4.6f ), -90, root ); LampAt( -192.4f, -243.5f, F + 4.4f, 11, 1.5f );
	Text( "THE COPPER ROOM", At( west, 15.4f, .215f, dz + .2f ), V3( -1, 0, 0 ), .16f, new Color( .25f, .18f, .1f ), "Georgia" ); foreach ( var a in new[] { 1.5f, 12f, 39f } ) Downpipe( south, a, 43.1f, L2 - 1.4f ); for ( int i = 0; i < 4; i++ ) Put( "electricalmeter", At( east, 21f + i * .35f, .02f, 44.8f ), 0, root, 1.15f ); Put( "electricalindustrialpanel1", At( east, 22.9f, 0, 44.7f ), 0, root ); Downpipe( east, 20f, 43.1f, L2 - 1.4f ); Downpipe( east, 29f, 43.1f, L2 - 1.4f );
	cancellationToken.ThrowIfCancellationRequested();

	// ---- guest floor
	bld = "Guest floor"; const float G = L2, GC = L2 + 2.95f; panelZ = G; B( "carpet" ); void Plate( Action<float, float, float, float> q ) { q( x0 + .1f, sx0, yt + .1f, yc - .1f ); q( sx1, x1 - .1f, yt + .1f, yc - .1f ); q( sx0, sx1, sy1, yc - .1f ); q( x0 + .1f, xw - .1f, yc - .1f, y1 - .1f ); q( xe + .1f, x1 - .1f, yc - .1f, y1 - .1f ); } Plate( ( a, b, c, d ) => Top( FABRIC, a, b, c, d, G + .002f ) ); B( "linen" ); Plate( ( a, b, c, d ) => Under( SMOOTH, a, b, c, d, GC ) );
	(string, string, float)[] hall = { (PANELW, "base", G + 1.5f), (STRIPE, "cwall", GC) }; void LiningG( (Vector3 o, Vector3 u, Vector3 n) f, float L, (string m, string st, float top)[] b, params (float, float, float, float)[] ops ) => Lining( f, L, G, b, ops );
	(string, string, float)[] pA = { (PAPER_A, "base", GC) }, pC = { (PAPER_C, "cwall", GC) }, pS = { (STRIPE, "pink", GC) }, pW = { (PLASTER, "linen", GC) };
	var nd2 = new[] { -213.1f, -202.55f, -198.15f, -193.75f, -189.35f, -184.95f, -182.4f }; var sd2 = new[] { -214f, -209.2f, -204.2f, -187.2f, -182f, -176.7f };
	var cN = (V3( xi0, -209.2f, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )); var cS = Fr( xi1, -211.2f, 0, 1 ); (float, float, float, float) Dr( float a ) => (a - HW, a + HW, G, G + DH); var cNo = nd2.Select( x => Dr( x - xi0 ) ).ToArray(); var cSo = sd2.Select( x => Dr( xi1 - x ) ).Append( Dr( xi1 + 202f ) ).Append( (16f, 17.9f, G, G + 2.7f) ).ToArray();
	Wall( cN, 45.2f, G, GC, .15f, null, null, "linen", "linen", cNo ); LiningG( cN, 45.2f, hall, cNo ); Wall( cS, 45.2f, G, GC, .2f, null, null, "linen", "linen", cSo ); LiningG( cS, 45.2f, hall, cSo ); foreach ( var f in new[] { cN, cS } ) { Crown( f, 0, 45.2f, GC, "linen", .7f ); }
	var pasW = (V3( -190.3f, -211.4f, 0 ), V3( 0, -1, 0 ), V3( 1, 0, 0 )); var pasE = Fr( -188.4f, -216.6f, -1, 0 ) with { Item1 = V3( -188.4f, -216.6f, 0 ), Item2 = V3( 0, 1, 0 ) }; pasE = (V3( -188.4f, -211.4f, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); pasW = Fr( -190.3f, -216.6f, 1, 0 ); LiningG( pasW, 5.2f, hall ); LiningG( pasE, 5.2f, hall ); DoorAt( -189.35f, yt + .2f, G, 90, "wooden_door_01a", FR1, 95, cream2 ); Text( "GARDEN TERRACE", V3( -189.35f, -211.18f, G + 2.82f ), V3( 0, 1, 0 ), .075f, new Color( .35f, .22f, .1f ), "Georgia" ); Lifts( G, -196.9f, false );
	int rm = 301; void No( float x, bool n ) { Text( $"{rm++}", n ? V3( x + 1f, -209.22f, G + 1.7f ) : V3( x - 1f, -211.18f, G + 1.7f ), V3( 0, n ? -1 : 1, 0 ), .1f, new Color( .55f, .36f, .12f ), "Georgia" ); }
	for ( int i = 0; i < nd2.Length; i++ ) { bool open = i is 0 or 2 or 3 or 6; No( nd2[i], true ); if ( open ) DoorAt( nd2[i], -209.125f, G, 90, "wooden_door_01d", FR1, 95, walnut ); else Locked( nd2[i], -209.125f, G, 90, "wooden_door_01d", FR1, walnut ); }
	for ( int i = 0; i < sd2.Length; i++ ) { No( sd2[i], false ); if ( i == 2 ) DoorAt( sd2[i], -211.3f, G, -90, "wooden_door_01d", FR1, 95, walnut ); else Locked( sd2[i], -211.3f, G, -90, "wooden_door_01d", FR1, walnut ); }
	for ( float x = -215; x < -173; x += 6f ) { B( "gold" ); Lathe( METAL, V3( x, -210.2f, GC ), 12, (.02f, -.12f), (.17f, -.1f), (.2f, -.001f) ); B( "bulb" ); Tube( EMIT, V3( x, -210.2f, GC - .13f ), V3( x, -210.2f, GC - .11f ), .15f, -1, 12 ); }
	Put( "cabinet_a3", V3( -194.2f, -211f, G ), 90, root ); Put( "cabinet_a3", V3( -207f, -211f, G ), 90, root ); Put( PIC2, V3( -193.8f, -211.2f, G + 2f ), 90, root, 1.4f ); Put( "fire_exit_light", V3( -202f, -210.6f, GC - .18f ), 0, root );
	// room side of the corridor walls and all partitions
	var nWalls = new[] { -212f, -206.2f, -201.6f, -197.2f, -192.8f, -188.4f, -183.8f }; var papers = new[] { pC, pC, pA, pS, pA, pS, pA, pW }; var xsN = new[] { xi0, -212f, -206.2f, -201.6f, -197.2f, -192.8f, -188.4f, -183.8f, xi1 }; const float ph = .075f;
	void RoomShell( float a, float b, float yCor, float yWin, (string m, string st, float top)[] pp, (float, float, float, float)[] corOps, (float, float, float, float)[] winOps, float corA )
	{	// walls seen from inside one room; corridor and window openings are given in world x
		bool n = yWin > yCor; float x0r = a + (a == xi0 ? 0 : ph), x1r = b - (b == xi1 ? 0 : ph), L = x1r - x0r, D = MathF.Abs( yWin - yCor ); (float, float, float, float)[] Loc( (float, float, float, float)[] o, bool flip ) => o.Where( q => q.Item2 > x0r && q.Item1 < x1r ).Select( q => flip ? (x1r - q.Item2, x1r - q.Item1, q.Item3, q.Item4) : (q.Item1 - x0r, q.Item2 - x0r, q.Item3, q.Item4) ).ToArray();
		var fUp = Fr( x1r, n ? yCor : yWin, 0, 1 ); var fDn = (V3( x0r, n ? yWin : yCor, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )); LiningG( fUp, L, pp, Loc( n ? corOps : winOps, true ) ); LiningG( fDn, L, pp, Loc( n ? winOps : corOps, false ) ); float lo = MathF.Min( yCor, yWin ); LiningG( Fr( x0r, lo, 1, 0 ), D, pp, a == -212f ? new[] { (3.45f, 4.85f, G, G + 2.4f) } : Array.Empty<(float, float, float, float)>() ); LiningG( (V3( x1r, lo + D, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), D, pp );
		B( "linen" ); foreach ( var (f, l) in new[] { (fUp, L), (fDn, L), (Fr( x0r, lo, 1, 0 ), D), ((V3( x1r, lo + D, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), D) } ) { OF( f, PLASTER, 0, l, 0, .07f, GC - .1f, GC ); }
	}
	var corN = nd2.Select( x => (x - HW, x + HW, G, G + DH) ).ToArray(); var corS = sd2.Select( x => (x - HW, x + HW, G, G + DH) ).ToArray(); var winN = wing.Select( a => (xw - a, .575f) ).Concat( mid.Select( a => (xe - a, .95f) ) ).Concat( wing.Select( a => (x1 - a, .575f) ) ).Select( q => (q.Item1 - q.Item2, q.Item1 + q.Item2, G + .75f, G + 2.7f) ).ToArray(); var winS = wS.Select( a => (x0 + a - .575f, x0 + a + .575f, G + .75f, G + 2.7f) ).ToArray();
	void SideWin( bool westSide, float y0r, float y1r ) { foreach ( var a in westSide ? wW : wE ) { float y = westSide ? y1 - a : yt + a; if ( y < y0r || y > y1r ) continue; var f = westSide ? Fr( xi0, y, 1, 0 ) : Fr( xi1, y, -1, 0 ); Drape( f ); } }
	void Drape( (Vector3 o, Vector3 u, Vector3 n) f, float hw = .575f ) { Folds( f, -hw - .3f, -hw + .22f, .04f, G + .1f, G + 2.78f, "burg", .17f, true, .06f ); Folds( f, hw - .22f, hw + .3f, .04f, G + .1f, G + 2.78f, "burg", .17f, true, .06f ); B( "gold" ); OB( f, METAL, -hw - .4f, hw + .4f, .05f, .09f, G + 2.78f, G + 2.82f ); }
	// window walls of the wing rooms on the west and east faces need their own openings, so those faces are left to the tower wall lining
	for ( int i = 0; i < 8; i++ )
	{
		bool wingRoom = i is 0 or 1 or 7; float yW = (wingRoom ? y1 - T : yc - T) - .006f; if ( i == 0 ) { RoomShellSide( xi0, -212f, -209.05f, yW, pC, corN, winN, wW.Select( a => y1 - a ).ToArray(), true ); } else if ( i == 7 ) RoomShellSide( -183.8f, xi1, -209.05f, yW, pW, corN, winN, wE.Select( a => yt + a ).ToArray(), false ); else RoomShell( xsN[i], xsN[i + 1], -209.05f, yW, papers[i], corN, winN, 0 );
	}
	void RoomShellSide( float a, float b, float yCor, float yWin, (string m, string st, float top)[] pp, (float, float, float, float)[] corOps, (float, float, float, float)[] winOps, float[] sideY, bool isWest )
	{
		bool n = yWin > yCor; float x0r = a == xi0 ? a + .008f : a + ph, x1r = b == xi1 ? b - .008f : b - ph, L = x1r - x0r, D = MathF.Abs( yWin - yCor ), lo = MathF.Min( yCor, yWin ); (float, float, float, float)[] Loc( (float, float, float, float)[] o, bool flip ) => o.Where( q => q.Item2 > x0r && q.Item1 < x1r ).Select( q => flip ? (x1r - q.Item2, x1r - q.Item1, q.Item3, q.Item4) : (q.Item1 - x0r, q.Item2 - x0r, q.Item3, q.Item4) ).ToArray();
		var so = sideY.Where( y => y > lo && y < lo + D ).Select( y => isWest ? (y - .575f - lo, y + .575f - lo, G + .75f, G + 2.7f) : (lo + D - y - .575f, lo + D - y + .575f, G + .75f, G + 2.7f) ).ToArray();
		LiningG( Fr( x1r, n ? yCor : yWin, 0, 1 ), L, pp, Loc( n ? corOps : winOps, true ) ); LiningG( (V3( x0r, n ? yWin : yCor, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )), L, pp, Loc( n ? winOps : corOps, false ) ); LiningG( Fr( x0r, lo, 1, 0 ), D, pp, isWest ? so : Array.Empty<(float, float, float, float)>() ); LiningG( (V3( x1r, lo + D, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), D, pp, isWest ? b == -212f ? new[] { (D - 4.85f, D - 3.45f, G, G + 2.4f) } : Array.Empty<(float, float, float, float)>() : so );
	}
	RoomShellSide( xi0, -211.6f, -211.4f, yt + T + .006f, pA, corS, winS, wW.Select( a => y1 - a ).ToArray(), true ); RoomShell( -211.6f, -206.8f, -211.4f, yt + T + .006f, pS, corS, winS, 0 ); RoomShell( -206.8f, -203.25f + .075f, -211.4f, yt + T + .006f, pC, corS, winS, 0 ); RoomShell( -188.2f - .075f, -183f, -211.4f, yt + T + .006f, pS, corS, winS, 0 ); RoomShell( -183f, -177.7f, -211.4f, yt + T + .006f, pA, corS, winS, 0 ); RoomShellSide( -177.7f, xi1, -211.4f, yt + T + .006f, pC, corS, winS, wE.Select( a => yt + a ).ToArray(), false );
	foreach ( var (x, hw, n) in wing.Select( a => (xw - a, .575f, 1) ).Concat( mid.Select( a => (xe - a, .95f, 2) ) ).Concat( wing.Take( 0 ).Select( a => (x1 - a, .575f, 1) ) ) ) Drape( (V3( x, n == 2 ? yc - T : y1 - T, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )), hw ); foreach ( float a in wS ) if ( a is not (21.2f or 25.4f or 28.65f) ) Drape( Fr( x0 + a, yt + T, 0, 1 ) ); SideWin( true, -209f, -200f ); SideWin( true, -217f, -211.4f ); SideWin( false, -217f, -211.4f );
	void Bed( float x, float y, float yaw, string st = "burg" )
	{	// headboard on the -x side at yaw 0
		Put( "bed_frame_01", V3( x, y, G ), yaw, root, .68f ); Put( "mattress", V3( x, y, G + .27f ), yaw + 90, root, .66f ); var q = Rotation.FromYaw( yaw ); var f = (V3( x, y, 0 ), q.Left, q.Forward); B( "white" ); OB( f, PLAIN, -.76f, .76f, -.63f, 1.06f, G + .4f, G + .64f ); B( st ); OB( f, st == "navy" ? PLAIN : FABRIC, -.775f, .775f, .3f, .85f, G + .38f, G + .655f ); B( "white" ); foreach ( int s in new[] { -1, 1 } ) { OB( f, PLAIN, s * .37f - .3f, s * .37f + .3f, -1.0f, -.58f, G + .5f, G + .7f ); }
	}
	void Night( float x, float y, float yaw ) { var q = Rotation.FromYaw( yaw ); var f = (V3( x, y, 0 ), q.Left, q.Forward); B( "walnut" ); OB( f, WOODA, -.24f, .24f, 0, .4f, G, G + .55f ); B( "gold" ); OF( f, METAL, -.05f, .05f, .4f, .42f, G + .38f, G + .41f ); B( "goldr" ); Lathe( METAL, V3( x, y, G + .55f ) + q.Forward * .2f, 8, (.08f, 0), (.02f, .03f), (.02f, .24f) ); B( "bulb" ); Lathe( EMIT, V3( x, y, G + .75f ) + q.Forward * .2f, 10, (.13f, 0), (.09f, .17f) ); }
	void Bathroom( float x, float yd, float wdt, float dep, float sgn )
	{	// box beside the entrance: x is the outer partition, yd the corridor wall, sgn +1 when the room lies north of it; the door is in the wall along y
		float ya = MathF.Min( yd, yd + sgn * dep ), yb = MathF.Max( yd, yd + sgn * dep ), x2 = x + wdt; var e = Fr( x2, ya, 1, 0 ); float dc = dep / 2; Wall( e, dep, G, GC, .1f, STRIPE, WHITETILE, "pink", "base", (dc - HW, dc + HW, G, G + DH) ); var s = sgn > 0 ? Fr( x2, yb, 0, 1 ) : Fr( x, ya, 0, -1 ); Wall( s, wdt, G, GC, .1f, STRIPE, WHITETILE, "pink", "base" ); DoorAt( x2 - .05f, ya + dc, G, 0, "wooden_door_01d", FR1, -95, cream2 );
		B( "base" ); Top( WHITETILE, x, x2 - .1f, ya, yb, G + .008f ); FV( Fr( x + .004f, ya, 1, 0 ), WHITETILE, 0, dep, 0, G, G + 2.95f ); FV( sgn > 0 ? Fr( x2, ya + .004f, 0, 1 ) : (V3( x, yb - .004f, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )), WHITETILE, 0, wdt, 0, G, G + 2.95f );
		Put( WC, V3( x + .45f, sgn > 0 ? ya + .55f : yb - .55f, G ), -180, root, .85f ); Put( SINK, V3( x + .02f, sgn > 0 ? yb - .55f : ya + .55f, G ), 0, root, .9f ); B( "alu" ); FV( Fr( x + .01f, sgn > 0 ? yb - .9f : ya + .2f, 1, 0 ), METAL, 0, .7f, .01f, G + 1.2f, G + 2f ); B( "emit" ); OB( Fr( x + .01f, sgn > 0 ? yb - .85f : ya + .25f, 1, 0 ), EMIT, 0, .6f, 0, .05f, G + 2.08f, G + 2.14f );
	}
	// 304 and 305: double rooms over the entrance
	foreach ( var (a, st, pic) in new[] { (-201.525f, "burg", PIC1), (-197.125f, "navy", PIC2) } )
	{
		Bathroom( a, -209.05f, 1.95f, 2.2f, 1 ); Bed( a + 1.13f, -205.1f, 0, st ); Night( a + .01f, -204.05f, 0 ); Night( a + .01f, -206.2f, 0 ); Put( "wooden_desk_01", V3( a + 3.93f, -204.4f, G ), 180, root, .85f ); Put( WCHAIR, V3( a + 3.2f, -204.4f, G ), 0, root, .9f ); Put( DLAMP, V3( a + 3.95f, -203.9f, G + .73f ), 180, root ); Put( TV, V3( a + 3.93f, -204.8f, G + .73f ), 180, root, .8f ); Put( "wardrobe01", V3( a + 3.93f, -205.95f, G ), 180, root, .8f ); Put( pic, V3( a, -205.1f, G + 1.75f ), 0, root, 1.3f ); Put( RADI, V3( a + 2f, yc - T - .06f, G ), -90, root, .9f );
	}
	// 308: twin on the garden side
	{ float a = -206.725f; Put( "wardrobe01", V3( -203.55f, -214.1f, G ), 180, root, .8f ); Bed( a + 1.13f, -214.9f, 0, "navy" ); Night( a + .01f, -213.85f, 0 ); Put( ARMCH, V3( -204f, -215.8f, G ), 130, root, .9f ); Put( "cabinet_a3", V3( a + .2f, -212.6f, G ), 0, root ); Put( TV, V3( a + .22f, -212.6f, G + .81f ), 0, root, .8f ); Put( PIC1, V3( a, -214.9f, G + 1.8f ), 0, root ); }
	// 301: corner suite, sitting room and bedroom
	{
		var sw2 = Fr( -212f + ph, -209.05f, 1, 0 ); B( "linen" ); OB( sw2, PLASTER, 3.35f, 3.47f, -.17f, .02f, G, G + 2.4f ); OB( sw2, PLASTER, 4.83f, 4.95f, -.17f, .02f, G, G + 2.4f ); OB( sw2, PLASTER, 3.35f, 4.95f, -.17f, .02f, G + 2.38f, G + 2.5f ); // cased opening between the two rooms
		Bed( -207.5f, -204.5f, 180, "burg" ); Night( -206.3f, -203.4f, 180 ); Night( -206.3f, -205.6f, 180 ); Put( "wardrobe01", V3( -211.55f, -202.4f, G ), 0, root, .9f ); Bathroom( -211.925f, -209.05f, 3.4f, 2.45f, 1 ); Put( BATH, V3( -210.3f, -207.2f, G + .01f ), 0, root );
		Put( SOFA2, V3( -217.1f, -204.3f, G ), 0, root ); Put( "coffeetablea", V3( -215.8f, -204.3f, G ), 0, root ); Put( ARMCH, V3( -214.6f, -203.2f, G ), 200, root ); Put( ARMCH, V3( -214.6f, -205.4f, G ), 160, root ); Put( "wooden_desk_01", V3( -214.6f, -200.95f, G ), -90, root, .85f ); Put( WCHAIR, V3( -214.6f, -201.8f, G ), 90, root, .9f ); Put( DLAMP, V3( -214.1f, -200.9f, G + .73f ), -90, root ); Put( "cabinet_a3", V3( -216.6f, -208.75f, G ), 90, root ); Put( TV, V3( -216.6f, -208.75f, G + .81f ), 90, root, .9f ); B( "navy" ); OB( Fr( -215.6f, -204.3f, 0, -1 ), PLAIN, -1.4f, 1.4f, -1.6f, 1.6f, G + .003f, G + .014f );
	}
	foreach ( var (x, y, p) in new[] { (-214.8f, -205f, 1.5f), (-209f, -205f, 1.3f), (-197.3f, -205.6f, 1.6f), (-205f, -213.6f, 1.2f), (-178f, -205f, 1.5f), (-186f, -210.2f, 1.1f), (-209f, -210.2f, .8f) } ) LampAt( x, y, GC - .6f, x == -197.3f ? 7.5f : 7f, p, soft );
	Text( "SUITE TO LET", V3( -178f, -209.0f, G + 2.0f ), V3( 0, 1, 0 ), .16f, new Color( .35f, .22f, .1f ), "Georgia" );
}
cancellationToken.ThrowIfCancellationRequested();


// ================= Union Square: block C4R2, x -218.5..-139.5, y -169.9..-99.5. The Ironvale Water pavilion and its path are left alone =================
{
	const float X0 = -218.6f, X1 = -139.4f, Y0 = -169.95f, Y1 = -99.4f, LZ = 43.07f, PZ = 43.115f, fx = -166f, fy = -135.7f, bx = -151.5f, by = -114f;
	const float px0 = -200.65f, px1 = -189.35f, py0 = -142.95f, py1 = -128.45f, sx0 = -196.26f, sx1 = -193.74f;   // pavilion pad and path
	bld = "Square ground"; B( "lawn" );
	void Lawn( float a, float b, float c, float d ) { for ( float x = a; x < b - .01f; x += 13.2f ) for ( float y = c; y < d - .01f; y += 13.2f ) Top( GRASS, x, MathF.Min( x + 13.2f, b ), y, MathF.Min( y + 13.2f, d ), LZ ); }
	Lawn( X0, sx0, Y0, py0 ); Lawn( sx1, X1, Y0, py0 ); Lawn( X0, px0, py0, py1 ); Lawn( px1, X1, py0, py1 ); Lawn( X0, X1, py1, Y1 );
	// paths: slab with a stone edging, drawn as strips that stop where they meet
	void Path( float a, float b, float c, float d, bool alongX, string mat = PAVER )
	{
		B( "base" ); Top( mat, a, b, c, d, PZ ); B( "kerb" ); if ( alongX ) { foreach ( var (y0, y1) in new[] { (c - .16f, c), (d, d + .16f) } ) OB( Fr( a, y0, 0, -1 ), WALK, 0, b - a, -.16f, 0, 42.9f, PZ + .03f ); } else foreach ( var x in new[] { a - .16f, b } ) OB( Fr( x, c, 0, -1 ), WALK, 0, .16f, -(d - c), 0, 42.9f, PZ + .03f );
	}
	void Disc( float cx, float cy, float r, float z, string mat, string st, int seg = 40 ) { B( st ); Face( mat, Enumerable.Range( 0, seg ).Select( i => V3( cx + r * MathF.Cos( MathF.Tau * i / seg ), cy + r * MathF.Sin( MathF.Tau * i / seg ), z ) ).ToArray() ); }
	void Ring( float cx, float cy, float r0, float r1, float z0, float z1, string mat, string st, int seg = 40, Func<float, bool> skip = null )
	{
		B( st ); for ( int i = 0; i < seg; i++ ) { float t0 = MathF.Tau * i / seg, t1 = MathF.Tau * (i + 1) / seg; if ( skip != null && skip( (t0 + t1) / 2 * 180 / MathF.PI ) ) continue; Vector3 P( float r, float t, float z ) => V3( cx + r * MathF.Cos( t ), cy + r * MathF.Sin( t ), z ); Quad( mat, P( r0, t0, z1 ), P( r1, t0, z1 ), P( r1, t1, z1 ), P( r0, t1, z1 ) ); Quad( mat, P( r1, t0, z0 ), P( r1, t1, z0 ), P( r1, t1, z1 ), P( r1, t0, z1 ) ); Quad( mat, P( r0, t1, z0 ), P( r0, t0, z0 ), P( r0, t0, z1 ), P( r0, t1, z1 ) ); }
	}
	const float FR = 11f, chord = 10.72f; // plaza radius; paths 5 m wide meet it at this distance
	Path( X0, px0, -138.2f, -133.2f, true ); Path( px1, fx - chord, -138.2f, -133.2f, true ); Path( fx + chord, X1, -138.2f, -133.2f, true );
	Path( fx - 2f, fx + 2f, fy + 10.8f, Y1, false ); Path( -197f, -193f, py1, Y1, false ); Path( X0, -197.16f, -111f, -108f, true ); Path( -192.84f, fx - 2.16f, -119.4f, -116.4f, true ); Path( fx + 2.16f, bx - 5.5f, -115.5f, -112.5f, true ); Path( -211.2f, -208.2f, Y0, -138.36f, false );
	// flags beside the pavilion path so that it reads as a wide walk up to the door
	foreach ( var (a, b) in new[] { (sx0 - 1.3f, sx0), (sx1, sx1 + 1.3f) } ) { B( "base" ); Top( FLAG, a, b, Y0, py0, 43.09f ); } B( "kerb" ); foreach ( float x in new[] { sx0 - 1.46f, sx1 + 1.3f } ) OB( Fr( x, Y0, 0, -1 ), WALK, 0, .16f, -(py0 - Y0), 0, 42.9f, 43.13f );
	// fountain plaza
	Disc( fx, fy, FR, PZ + .004f, FLAG, "base", 48 ); Ring( fx, fy, FR, FR + .2f, 42.9f, PZ + .035f, WALK, "kerb", 64, t => MathF.Abs( MathF.Sin( t * MathF.PI / 180 ) ) < .235f || MathF.Abs( t - 90 ) < 11 ); Ring( fx, fy, 7.2f, 7.6f, PZ - .02f, PZ + .012f, SETTS, "greystone", 48 );
	bld = "Fountain"; Ring( fx, fy, 5.2f, 5.75f, 43f, 43.68f, PLASTER, "lime", 48 ); Ring( fx, fy, 5.1f, 5.9f, 43.68f, 43.8f, PLASTER, "lime", 48 ); Ring( fx, fy, 5.75f, 5.86f, 43f, 43.25f, PLASTER, "lime", 48 ); Disc( fx, fy, 5.22f, 43.2f, WALLTILE, "pool", 40 ); Disc( fx, fy, 5.21f, 43.6f, GLASS, "water", 40 );
	B( "limer" ); Lathe( PLASTER, V3( fx, fy, 43.1f ), 24, (1.3f, 0), (1.3f, .5f), (1.0f, .6f), (.75f, .8f), (.6f, 1.2f), (.7f, 1.45f), (1.5f, 1.62f), (2.25f, 1.86f), (2.45f, 2.05f), (2.45f, 2.15f), (2.3f, 2.16f) ); Lathe( PLASTER, V3( fx, fy, 45f ), 20, (.55f, 0), (.38f, .5f), (.34f, 1f), (.45f, 1.2f), (.95f, 1.36f), (1.2f, 1.52f), (1.25f, 1.64f), (1.12f, 1.66f) ); Lathe( PLASTER, V3( fx, fy, 46.5f ), 16, (.3f, 0), (.2f, .5f), (.34f, .66f), (.12f, .82f), (.3f, 1.05f), (.26f, 1.3f), (.05f, 1.5f), (.02f, 1.62f) );
	Disc( fx, fy, 2.36f, 45.22f, GLASS, "water", 24 ); Disc( fx, fy, 1.18f, 46.62f, GLASS, "water", 20 );
	B( "water" ); void Jet( Vector3 a, Vector3 dir, float vh, float vz, float t1, float w ) { var s = Vector3.Cross( dir, Vector3.Up ) * w; Vector3 P( float t ) => a + dir * (vh * t) + Vector3.Up * (vz * t - 4.9f * t * t); for ( int i = 0; i < 6; i++ ) { var p = P( t1 * i / 6 ); var q = P( t1 * (i + 1) / 6 ); Quad( FROST, p - s, p + s, q + s, q - s ); Quad( FROST, q - s, q + s, p + s, p - s ); } }
	B( "spray" ); for ( int i = 0; i < 12; i++ ) { var d = Rotation.FromYaw( i * 30 ).Forward; Jet( V3( fx, fy, 45.25f ) + d * 2.42f, d, .55f, .25f, .60f, .05f ); Jet( V3( fx, fy, 46.65f ) + d * 1.2f, d, .4f, .3f, .57f, .035f ); Jet( V3( fx, fy, 43.62f ) + d * 4.7f, d * -1, 1.9f, 5.6f, 1.02f, .025f ); }
	LampAt( fx, fy, 46.3f, 13, .9f );
	// bandstand
	bld = "Bandstand"; const float bz = 44.0f; Vector3 O8( float r, float k, float z ) => V3( bx + r * MathF.Cos( (k + .5f) * MathF.PI / 4 ), by + r * MathF.Sin( (k + .5f) * MathF.PI / 4 ), z );
	Disc( bx, by, 7.1f, PZ, FLAG, "base", 40 ); Ring( bx, by, 7.1f, 7.26f, 42.9f, PZ + .03f, WALK, "kerb", 40, t => MathF.Abs( t - 180 ) < 13 );
	for ( int k = 0; k < 8; k++ )
	{
		B( "brickh" ); Quad( BRICKH, O8( 4.6f, k, 43 ), O8( 4.6f, k + 1, 43 ), O8( 4.6f, k + 1, bz - .12f ), O8( 4.6f, k, bz - .12f ) ); B( "lime" ); Quad( PLASTER, O8( 4.75f, k, bz - .12f ), O8( 4.75f, k + 1, bz - .12f ), O8( 4.75f, k + 1, bz ), O8( 4.75f, k, bz ) ); Quad( PLASTER, O8( 4.6f, k, bz - .12f ), O8( 4.6f, k + 1, bz - .12f ), O8( 4.75f, k + 1, bz - .12f ), O8( 4.75f, k, bz - .12f ) );
		var c = O8( 4.35f, k, bz ); B( "greenr" ); Lathe( METAL, c, 12, (.16f, 0), (.16f, .12f), (.09f, .2f), (.075f, 2.9f), (.13f, 3f), (.17f, 3.12f) ); B( "green" ); if ( k != 3 ) Rail( O8( 4.35f, k, bz ), O8( 4.35f, k + 1, bz ), 1f, .16f ); Bar( METAL, O8( 4.35f, k, bz + 3.2f ), O8( 4.35f, k + 1, bz + 3.2f ), .16f, .3f );
		foreach ( float s in new[] { .12f, .88f } ) { var a = Vector3.Lerp( O8( 4.35f, k, bz + 3.05f ), O8( 4.35f, k + 1, bz + 3.05f ), s ); Bar( METAL, Vector3.Lerp( O8( 4.35f, k, bz + 2.55f ), O8( 4.35f, k + 1, bz + 2.55f ), s < .5f ? .015f : .985f ), a, .04f, .05f ); }
		var apex = V3( bx, by, bz + 5.6f ); B( "copper" ); Quad( SLATE, O8( 5.1f, k, bz + 3.3f ), O8( 5.1f, k + 1, bz + 3.3f ), O8( 2.6f, k + 1, bz + 4.35f ), O8( 2.6f, k, bz + 4.35f ) ); Face( SLATE, new[] { O8( 2.6f, k, bz + 4.35f ), O8( 2.6f, k + 1, bz + 4.35f ), apex } ); B( "linen" ); Face( WOODA, new[] { O8( 5.1f, k + 1, bz + 3.29f ), O8( 5.1f, k, bz + 3.29f ), V3( bx, by, bz + 3.9f ) } ); B( "green" ); Bar( METAL, O8( 5.12f, k, bz + 3.3f ), O8( 5.12f, k + 1, bz + 3.3f ), .06f, .14f );
	}
	B( "base" ); Face( BOARDS, Enumerable.Range( 0, 8 ).Select( k => O8( 4.75f, k, bz ) ).ToArray() ); B( "copperr" ); Lathe( METAL, V3( bx, by, bz + 5.45f ), 10, (.3f, 0), (.16f, .25f), (.22f, .5f), (.05f, .8f), (.015f, 1.6f) );
	{ var f = (V3( bx - 4.45f, by, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); B( "lime" ); for ( int i = 0; i < 5; i++ ) OB( f, PLASTER, -1.3f, 1.3f, -.2f, .3f * (5 - i), 43f, 43.1f + .15f * (i + 1) + .0f ); B( "green" ); foreach ( float a in new[] { -1.25f, 1.25f } ) { Rail( At( f, a, 1.45f, 43.25f ), At( f, a, .15f, bz ), .95f, .3f ); } }
	Chandelier( bx, by, bz + 3.8f, bz + 3.2f, .5f, 6 ); LampAt( bx, by, bz + 2.6f, 10, 1.7f );
	// founder's column on the west walk
	const float mx = -209.7f; bld = "Monument"; Disc( mx, -135.7f, 4.4f, PZ + .006f, FLAG, "base", 32 ); Ring( mx, -135.7f, 1.9f, 2.15f, 43f, 43.5f, PLASTER, "greystone", 32 ); Disc( mx, -135.7f, 1.92f, 43.42f, DIRT, "base", 24 ); B( "lime" ); { var f = Fr( mx, -135.7f, 0, -1 ); OB( f, PLASTER, -.75f, .75f, -.75f, .75f, 43f, 43.9f ); OB( f, STONE, -.55f, .55f, -.55f, .55f, 43.9f, 45.3f ); OB( f, PLASTER, -.68f, .68f, -.68f, .68f, 45.3f, 45.48f ); foreach ( int s in new[] { -1, 1 } ) Text( "HARLAN  1871", V3( mx + s * .56f, -135.7f, 44.75f ), V3( s, 0, 0 ), .1f, new Color( .25f, .2f, .14f ), "Georgia" ); Text( "FOUNDERS OF IRONVALE", V3( mx, -136.26f, 44.75f ), V3( 0, -1, 0 ), .06f, new Color( .25f, .2f, .14f ), "Georgia" ); }
	B( "limer" ); Lathe( PLASTER, V3( mx, -135.7f, 45.48f ), 20, (.5f, 0), (.5f, .12f), (.4f, .22f), (.33f, 4.6f), (.42f, 4.75f), (.5f, 4.95f), (.5f, 5.05f) ); B( "copperr" ); Lathe( METAL, V3( mx, -135.7f, 50.5f ), 14, (.35f, 0), (.2f, .15f), (.5f, .5f), (.55f, .8f), (.4f, 1.15f), (.1f, 1.4f), (.02f, 1.9f) );
	for ( int i = 0; i < 6; i++ ) { var d = Rotation.FromYaw( 30 + i * 60 ).Forward * 1.35f; Put( i % 2 == 0 ? "summer_flowers_01" : "summer_flowers_03", V3( mx, -135.7f, 43.42f ) + d, i * 77, root, .75f, null, false ); }

	// coffee kiosk
	bld = "Kiosk"; {
		const float kx = -183.2f, ky = -125.6f, w = 4.6f, dp = 3.4f, z = 43.15f, h = 3.0f; var f = Fr( kx, ky, 0, -1 ); B( "base" ); Top( FLAG, kx - 1.6f, kx + w + 1.6f, -133.2f, ky + dp + 1.6f, PZ ); B( "kerb" ); foreach ( float x in new[] { kx - 1.76f, kx + w + 1.6f } ) OB( Fr( x, -133.04f, 0, -1 ), WALK, 0, .16f, -(ky + dp + 1.6f + 133.04f), 0, 42.9f, PZ + .03f );
		Wall( f, w, z - .1f, z + h, .14f, WOODA, WOODA, "green", "linen", (.4f, 4.2f, z + 1.02f, z + 2.35f) ); Wall( Fr( kx + w, ky, 1, 0 ), dp, z - .1f, z + h, .14f, WOODA, WOODA, "green", "linen", (.7f, 2.1f, z + 1.1f, z + 2.3f) ); Wall( Fr( kx + w, ky + dp, 0, 1 ), w, z - .1f, z + h, .2f, WOODA, WOODA, "green", "linen", (1.2f - HW, 1.2f + HW, z, z + 2.7f) ); Wall( Fr( kx, ky + dp, -1, 0 ), dp, z - .1f, z + h, .14f, WOODA, WOODA, "green", "linen" ); Win( Fr( kx + w, ky, 1, 0 ), .7f, 2.1f, z + 1.1f, z + 2.3f, "cream", GLASS, 2, false, .05f );
		B( "base" ); Top( WHITETILE, kx + .05f, kx + w - .05f, ky + .05f, ky + dp - .05f, z ); B( "linen" ); Under( WOODA, kx, kx + w, ky, ky + dp, z + h ); B( "walnut" ); OB( f, WOODA, .3f, 4.3f, -.55f, .35f, z + .97f, z + 1.02f ); for ( float a = .1f; a < w; a += .3f ) { B( "green" ); OF( f, WOODA, a, a + .04f, 0, .03f, z, z + .95f ); }
		B( "copper" ); { var hip = new[] { V3( -.55f, .55f, z + h ), V3( w + .55f, .55f, z + h ), V3( w + .55f, -dp - .55f, z + h ), V3( -.55f, -dp - .55f, z + h ) }; var r0 = V3( 1.6f, -dp / 2, z + h + 1.15f ); var r1 = V3( w - 1.6f, -dp / 2, z + h + 1.15f ); FQ( f, SLATE, hip[0], hip[1], r1, r0 ); FQ( f, SLATE, hip[2], hip[3], r0, r1 ); Face( SLATE, new[] { At( f, hip[1].x, hip[1].y, hip[1].z ), At( f, hip[2].x, hip[2].y, hip[2].z ), At( f, r1.x, r1.y, r1.z ) } ); Face( SLATE, new[] { At( f, hip[3].x, hip[3].y, hip[3].z ), At( f, hip[0].x, hip[0].y, hip[0].z ), At( f, r0.x, r0.y, r0.z ) } ); B( "cream" ); OB( f, PLAIN, -.55f, w + .55f, -dp - .55f, .55f, z + h - .14f, z + h ); }
		B( "awning" ); FQ( f, FABRIC, V3( .2f, 1.35f, z + 2.15f ), V3( 4.4f, 1.35f, z + 2.15f ), V3( 4.4f, .02f, z + 2.6f ), V3( .2f, .02f, z + 2.6f ) ); FQ( f, FABRIC, V3( .2f, .02f, z + 2.59f ), V3( 4.4f, .02f, z + 2.59f ), V3( 4.4f, 1.35f, z + 2.14f ), V3( .2f, 1.35f, z + 2.14f ) ); FQ( f, FABRIC, V3( .2f, 1.36f, z + 1.97f ), V3( 4.4f, 1.36f, z + 1.97f ), V3( 4.4f, 1.36f, z + 2.15f ), V3( .2f, 1.36f, z + 2.15f ) );
		B( "cream" ); foreach ( var (g, l) in new[] { (f, w), (Fr( kx + w, ky, 1, 0 ), dp), (Fr( kx + w, ky + dp, 0, 1 ), w), (Fr( kx, ky + dp, -1, 0 ), dp) } ) { OF( g, PLAIN, -.03f, .11f, 0, .03f, z - .1f, z + h - .14f ); OF( g, PLAIN, l - .11f, l + .03f, 0, .03f, z - .1f, z + h - .14f ); } Text( "SQUARE COFFEE", At( f, w / 2, .57f, z + h - .07f ), f.n, .1f, new Color( .12f, .2f, .14f ), "Georgia" ); B( "menu" ); OB( f, PLAIN, 4.25f, 4.56f, .0f, .03f, z + 1.2f, z + 2.2f ); DoorAt( kx + w - 1.2f, ky + dp - .1f, z, 90, "wooden_door_01d", FR1, 95, new Color( .3f, .4f, .33f ) ); Put( TILL, At( f, 3.4f, -.3f, z + 1.02f ), -90, root, .9f ); Put( "fridge", V3( kx + .75f, ky + dp - .75f, z ), -90, root ); B( "green" ); OB( f, PLAIN, 1.25f, 2.5f, -3.2f, -2.7f, z, z + .9f ); B( "walnut" ); OB( f, WOODA, 1.22f, 2.53f, -3.22f, -2.66f, z + .9f, z + .94f ); LampAt( kx + w / 2, ky + 1f, z + 2.4f, 6, 1.4f ); B( "bulb" ); foreach ( float a in new[] { 1.2f, 3.4f } ) OB( f, EMIT, a - .1f, a + .1f, -1.4f, -1.2f, z + h - .03f, z + h - .005f );
		foreach ( var (x, y) in new[] { (-186.8f, -128.6f), (-176.2f, -128.8f), (-186.4f, -124.4f) } ) { B( "base" ); Top( FLAG, x - 1.4f, x + 1.4f, y - 1.3f, y + 1.3f, PZ - .01f ); Put( "bench_table_01", V3( x, y, PZ ), x * 3 % 30, root ); }
	}
	// public toilets, north-west corner
	bld = "Public toilets"; {
		const float tx = -215.5f, ty = -106f, w = 11f, dp = 5.2f, z = 43.15f, h = 3.1f; var f = Fr( tx, ty, 0, -1 ); var fe = Fr( tx + w, ty, 1, 0 ); var fn = Fr( tx + w, ty + dp, 0, 1 ); var fw = Fr( tx, ty + dp, -1, 0 ); B( "base" ); Top( FLAG, tx - .8f, tx + w + .8f, -107.84f, ty + .02f, PZ );
		(float, float, float, float)[] so = { (1.6f - HW, 1.6f + HW, z, z + DH), (9.4f - HW, 9.4f + HW, z, z + DH), (4.0f, 5.0f, z + 1.8f, z + 2.6f), (6.0f, 7.0f, z + 1.8f, z + 2.6f) }, no = { (1.5f, 3f, z + 1.9f, z + 2.6f), (8f, 9.5f, z + 1.9f, z + 2.6f) }; Wall( f, w, 42.5f, z + h, .3f, BRICKH, WALLTILE, "brickh", "base", so ); Wall( fn, w, 42.5f, z + h, .3f, BRICKH, WALLTILE, "brickh", "base", no ); Wall( fe, dp, 42.5f, z + h, .3f, BRICKH, WALLTILE, "brickh", "base" ); Wall( fw, dp, 42.5f, z + h, .3f, BRICKH, WALLTILE, "brickh", "base" ); foreach ( var o in so.Skip( 2 ) ) { Win( f, o.Item1, o.Item2, o.Item3, o.Item4, "cream", FROST, 1, false ); SillC( f, o.Item1, o.Item2, o.Item3, o.Item4, "lime", .2f ); } foreach ( var o in no ) { Win( fn, o.Item1, o.Item2, o.Item3, o.Item4, "cream", FROST, 2, false ); SillC( fn, o.Item1, o.Item2, o.Item3, o.Item4, "lime", .2f ); }
		Wall( Fr( tx + 5.6f, ty + .25f, 1, 0 ), dp - .5f, z, z + h, .2f, WALLTILE, WALLTILE, "base", "base" ); B( "base" ); Top( WHITETILE, tx + .05f, tx + w - .05f, ty + .02f, ty + dp - .05f, z ); B( "white" ); Under( SMOOTH, tx, tx + w, ty, ty + dp, z + h ); var pth = new Vector2[] { new( tx, ty + dp ), new( tx, ty ), new( tx + w, ty ), new( tx + w, ty + dp ) }; B( "lime" ); Sweep( PLASTER, new Vector2[] { new( 0, 42.6f ), new( .07f, 42.6f ), new( .07f, z + .02f ), new( 0, z + .06f ) }, pth, true ); Sweep( PLASTER, new Vector2[] { new( 0, z + h - .1f ), new( .1f, z + h - .05f ), new( .4f, z + h ), new( .46f, z + h + .16f ), new( .3f, z + h + .2f ) }, pth, true );
		B( "base" ); { float e = .42f, zz = z + h + .18f, rz = zz + 1.75f; FQ( f, SLATE, V3( -e, e, zz ), V3( w + e, e, zz ), V3( w - 2.4f, -dp / 2, rz ), V3( 2.4f, -dp / 2, rz ) ); FQ( f, SLATE, V3( w + e, -dp - e, zz ), V3( -e, -dp - e, zz ), V3( 2.4f, -dp / 2, rz ), V3( w - 2.4f, -dp / 2, rz ) ); FQ( f, SLATE, V3( w + e, e, zz ), V3( w + e, -dp - e, zz ), V3( w - 2.4f, -dp / 2, rz ) ); FQ( f, SLATE, V3( -e, -dp - e, zz ), V3( -e, e, zz ), V3( 2.4f, -dp / 2, rz ) ); B( "copper" ); Bar( METAL, At( f, 2.3f, -dp / 2, rz ), At( f, w - 2.3f, -dp / 2, rz ), .16f, .12f ); }
		foreach ( var (a, nm, s) in new[] { (1.6f, "WOMEN", 0), (9.4f, "MEN", 1) } )
		{
			DoorAt( tx + a, ty + .15f, z, 90, "wooden_door_01d", FR1, 95, new Color( .3f, .4f, .33f ) ); B( "cream" ); OB( f, PLAIN, a + .85f, a + 1.75f, 0, .03f, z + 1.55f, z + 1.85f ); Text( nm, At( f, a + 1.3f, .04f, z + 1.7f ), f.n, .1f, new Color( .1f, .18f, .13f ) );
			float b0 = s == 0 ? tx + .3f : tx + 5.6f, yb = ty + dp - .3f; for ( int i = 0; i < 3; i++ ) { float x = b0 + .85f + i * 1.45f; Put( WC, V3( x, yb - .5f, z ), -90, root ); B( "green" ); OB( Fr( x + .72f, yb, 0, -1 ), PLAIN, -.015f, .015f, 0, 1.6f, z + .15f, z + 2.05f ); OB( Fr( x + .72f, yb - 1.6f, 0, -1 ), PLAIN, -.42f, 0, -.03f, 0, z + .15f, z + 2.05f ); } foreach ( float x in new[] { 1.0f, 1.9f } ) Put( SINK, V3( s == 0 ? tx + 5.4f : tx + 5.6f, ty + .3f + x, z ), s == 0 ? 180 : 0, root ); Put( DRYER, V3( s == 0 ? tx + .3f : tx + w - .3f, ty + 1.6f, z + 1.3f ), s == 0 ? 0 : 180, root ); Troffer( b0 + 2.4f, ty + 2.4f, z + h, false );
		}
		LampAt( tx + 5.5f, ty + 2.3f, z + 2.6f, 8, 1.5f, soft ); Put( SECL, At( f, 5.5f, 0, z + 2.85f ), -90, root ); Text( "PUBLIC TOILETS", At( f, 5.5f, .02f, z + 1.35f ), f.n, .15f, new Color( .95f, .9f, .78f ), "Georgia" );
	}
	// playground, south-west: rubber surface, low rail, equipment
	bld = "Playground"; { const float gx = -204.3f, gy = -152.5f; B( "rubber" ); Top( TERRAZZO, -207.8f, -199.6f, -160.5f, -146f, PZ ); B( "kerb" ); foreach ( var (a, b, c, d) in new[] { (-207.96f, -199.44f, -160.66f, -160.5f), (-207.96f, -199.44f, -146f, -145.84f), (-207.96f, -207.8f, -160.5f, -146f), (-199.6f, -199.44f, -160.5f, -146f) } ) OB( Fr( a, c, 0, -1 ), WALK, 0, b - a, -(d - c), 0, 42.9f, PZ + .04f );
		Put( PG + "roundabout/roundabout.vmdl", V3( -203.9f, -149.2f, PZ ), 0, root ); Put( PG + "sandpit/sandpit.vmdl", V3( -201.4f, -158.6f, PZ ), 0, root ); Put( PG + "seesaw_support/seesaw_support.vmdl", V3( -205f, -154.6f, PZ ), 0, root ); Put( PG + "seesaw_plank/seesaw_plank.vmdl", V3( -205f, -154.6f, PZ + .46f ), 0, root, 1, Rotation.From( 0, 0, 12 ) ); foreach ( var (x, y) in new[] { (-201.6f, -153.4f), (-201.2f, -155.4f) } ) Put( PG + "spring_rider/spring_rider.vmdl", V3( x, y, PZ ), 200, root );
		B( "green" ); foreach ( var (a, b) in new[] { (V3( -208.0f, -160.7f, PZ ), V3( -199.4f, -160.7f, PZ )), (V3( -199.4f, -160.7f, PZ ), V3( -199.4f, -145.8f, PZ )), (V3( -208f, -145.8f, PZ ), V3( -199.4f, -145.8f, PZ )), (V3( -208f, -160.7f, PZ ), V3( -208f, -155f, PZ )), (V3( -208f, -152.8f, PZ ), V3( -208f, -145.8f, PZ )) } ) Rail( a, b, .95f, .3f ); }

	// perimeter: dwarf wall with piers and a bar rail, open at every path
	bld = "Square edge"; void Edge( Vector3 a, Vector3 b )
	{
		var dir = (b - a).Normal; var f = (a.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float L = (b - a).Length; B( "brickh" ); OB( f, BRICKH, 0, L, -.13f, .13f, 42.7f, 43.55f ); B( "lime" ); OB( f, PLASTER, -.02f, L + .02f, -.19f, .19f, 43.55f, 43.66f ); B( "black" ); foreach ( float z in new[] { 44.0f, 44.4f } ) Bar( METAL, At( f, 0, 0, z ), At( f, L, 0, z ), .035f, .035f ); int m = Math.Max( 1, (int)MathF.Round( L / 1.8f ) ); for ( int i = 1; i < m; i++ ) Bar( METAL, At( f, L * i / m, 0, 43.66f ), At( f, L * i / m, 0, 44.5f ), .04f, .04f );
		foreach ( float p in new[] { 0f, L } ) { B( "brickh" ); OB( f, BRICKH, p - .3f, p + .3f, -.3f, .3f, 42.7f, 44.75f ); B( "lime" ); OB( f, PLASTER, p - .38f, p + .38f, -.38f, .38f, 44.75f, 44.92f ); Lathe( PLASTER, At( f, p, 0, 44.92f ), 10, (.12f, 0), (.22f, .15f), (.24f, .28f), (.14f, .46f), (.01f, .52f) ); OB( f, PLASTER, p - .35f, p + .35f, -.35f, .35f, 42.7f, 43.3f ); }
	}
	float ey0 = Y0 + .55f, ey1 = Y1 - .5f, ex0 = X0 + .5f, ex1 = X1 - .5f; foreach ( var (a, b) in new[] { (ex0 + 1.8f, -212f), (-207.4f, -198.4f), (-191.6f, -181f), (-176f, -164f), (-159f, -143f) } ) Edge( V3( a, ey0, 0 ), V3( b, ey0, 0 ) ); foreach ( var (a, b) in new[] { (ex0, -198f), (-192f, -181f), (-181f, fx - 3f), (fx + 3f, -152f), (-152f, ex1 - 2f) } ) Edge( V3( a, ey1, 0 ), V3( b, ey1, 0 ) );
	foreach ( var (a, b) in new[] { (ey0 + 1.8f, -154f), (-154f, -139.2f), (-132.2f, -122f), (-122f, -112f), (-107f, ey1) } ) Edge( V3( ex0, a, 0 ), V3( ex0, b, 0 ) ); foreach ( var (a, b) in new[] { (ey0 + 1.8f, -154f), (-154f, -139.2f), (-132.2f, -118f), (-118f, ey1 - 2f) } ) Edge( V3( ex1, a, 0 ), V3( ex1, b, 0 ) );
	foreach ( int s in new[] { -1, 1 } ) Text( "UNION SQUARE", V3( -195 + s * 7.4f, ey0 - .2f, 43.58f - .25f ), V3( 0, -1, 0 ), .22f, new Color( .95f, .9f, .78f ), "Georgia" );
	// lamp standards with a lantern; only a few carry a light
	int ls = 0; bld = "Square lamps"; foreach ( var (x, y) in new[] { (-214f, -132.4f), (-204.4f, -139f), (-186.4f, -139f), (-180f, -132.4f), (-177.2f, -146f), (-154.8f, -146f), (-150f, -139f), (-143.5f, -132.4f), (-169f, -121f), (-163f, -106f), (-198.2f, -119f), (-191.8f, -106f), (-207.4f, -163.6f), (-198.3f, -164f), (-191.6f, -152f), (-159f, -119.4f) } )
	{
		var c = V3( x, y, LZ ); B( "greenr" ); Lathe( METAL, c, 12, (.24f, 0), (.24f, .1f), (.17f, .18f), (.15f, .7f), (.09f, .85f), (.06f, 1f), (.045f, 3.1f), (.09f, 3.2f), (.13f, 3.3f), (.05f, 3.34f) ); Lathe( METAL, c + Vector3.Up * 3.86f, 8, (.27f, 0), (.2f, .12f), (.05f, .22f), (.015f, .36f) ); B( "bulb" ); Lathe( EMIT, c + Vector3.Up * 3.34f, 8, (.12f, 0), (.2f, .5f) ); if ( ls++ % 4 == 1 ) LampAt( x, y, LZ + 3.4f, 12, 1.1f );
	}
	// trees: oak_tree_3 in several sizes, clear of the event lawn, the pavilion and the buildings
	foreach ( var (x, y, s) in new[] { (-214.6f, -164.6f, 1.35f), (-215.2f, -154f, 1.15f), (-214.8f, -144.6f, 1.3f), (-203.4f, -165.2f, 1.05f), (-202.4f, -142f, .8f), (-214.6f, -126.4f, 1.4f), (-206f, -122.4f, 1.2f), (-215f, -116.2f, 1.05f), (-202.2f, -104.6f, 1.25f), (-188.6f, -107.8f, 1.35f), (-180.2f, -103.8f, 1.15f), (-172.2f, -109.6f, 1.3f), (-176.6f, -114.2f, .95f), (-160.4f, -103.6f, 1.2f), (-143.6f, -103.8f, 1.35f), (-143f, -124.8f, 1.25f), (-156f, -125f, .95f), (-143.4f, -143.6f, 1.15f), (-143.2f, -164.6f, 1.3f), (-152.2f, -128.9f, .85f), (-184.4f, -143.6f, .9f), (-187.8f, -164.8f, 1.1f) } ) Tree( x, y, LZ, s, x * 53 % 360 );
	// hedges and beds
	foreach ( var (x, y, w) in new[] { (-206.6f, -131.9f, 90f), (-203f, -131.9f, 90f), (-186.6f, -131.6f, 90f), (-181.4f, -140f, 90f), (-152.6f, -132f, 90f), (-148.8f, -132f, 90f), (-206.4f, -139.7f, 90f), (-171.4f, -113.6f, 0f), (-169.5f, -104.4f, 0f), (-190.9f, -123.4f, 0f), (-190.9f, -113.6f, 0f), (-199.1f, -123.4f, 0f), (-199.1f, -115f, 0f) } ) Put( "beech_hedge_40x128", V3( x, y, LZ ), w, root, .85f );
	foreach ( var (x, y) in new[] { (fx - 9.2f, fy + 9.4f), (fx + 9.2f, fy + 9.4f), (fx - 9.4f, fy - 9.2f), (fx + 9.4f, fy - 9.2f) } ) { Ring( x, y, 1.9f, 2.05f, 42.9f, 43.3f, PLASTER, "greystone", 24 ); Disc( x, y, 1.92f, 43.24f, DIRT, "base", 24 ); Put( "beech_bush_regular_small", V3( x, y, 43.2f ), 0, root, .8f, null, false ); for ( int i = 0; i < 5; i++ ) { var d = Rotation.FromYaw( i * 72 ).Forward * 1.3f; Put( i % 2 == 0 ? "summer_flowers_01" : "summer_flowers_02", V3( x, y, 43.24f ) + d, i * 60, root, .8f, null, false ); } }
	// benches and bins facing the walks
	for ( int i = 0; i < 8; i++ ) { float t = i * 45 + 22.5f; if ( i is 1 or 2 ) t += i == 1 ? -8 : 8; var d = Rotation.FromYaw( t ).Forward; Put( BENCH, V3( fx, fy, PZ ) + d * 9.6f, t + 180, root ); }
	foreach ( var (x, y, w) in new[] { (-213.4f, -139f, 90f), (-183.4f, -139f, 90f), (-147f, -139f, 90f), (-146f, -132.4f, -90f), (-169f, -106f, 0f), (-163f, -112f, 180f), (-198.0f, -121.6f, 0f), (-192f, -110f, 180f), (-207.2f, -141.6f, 180f), (-198.6f, -148.6f, 180f), (-158.6f, -110.4f, -90f) } ) Put( BENCH, V3( x, y, LZ ), w, root );
	foreach ( var (x, y) in new[] { (-212f, -139f), (-181.8f, -139f), (-169f, -107.6f), (-156.6f, -132.6f), (-188f, -132.7f), (-198f, -119.9f) } ) Put( S + "park/park_bin/park_bin.vmdl", V3( x, y, LZ ), 0, root ); Put( S + "street/postbox/postbox.vmdl", V3( -141.4f, -139.6f, LZ + .3f ), 180, root );
}
cancellationToken.ThrowIfCancellationRequested();


// ================= The Alder Theatre, 1928: x -166..-139.7, y -240..-190.1 =================
{
	const float x0 = -166f, x1 = -139.7f, yF = -190.1f, yB = -240f, F = 43.2f, UP = 44.7f, P = 57f, AR = 55.6f, SR = 62f, T = .4f, ST = 44.2f, xi0 = x0 + T, xi1 = x1 - T, IW = 25.5f, ax = -152.85f, yR = -204.2f, yP = -228f, yS0 = -228.5f, yS1 = -239.6f; panelZ = F;
	var tn = Fr( x1, yF, 0, 1 ); const float FL = 26.3f, c0 = 13.15f, SPL = 47.4f; var none = Array.Empty<(float, float, float, float)>();
	(Vector3, Vector3, Vector3) SIn( float x, float y ) => (V3( x, y, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 ));   // wall seen looking north
	(Vector3, Vector3, Vector3) WIn( float x, float y ) => (V3( x, y, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 ));  // wall seen looking east, running south from y
	// ---- street front: recessed entrance, fluted piers, tall centre window, stepped parapet
	bld = "Theatre front"; (float, float, float, float)[] up = { (c0 - 3f, c0 + 3f, 50.2f, 54.8f), (2.9f, 4.3f, 50.6f, 53.8f), (22f, 23.4f, 50.6f, 53.8f) };
	Wall( tn, FL, 42.4f, SPL, 2.4f, PLASTER, null, "terra", "terra", (4.15f, 22.15f, F, F + 3.5f) ); Wall( tn, FL, SPL, P, T, PLASTER, null, "terra", "terra", up );
	WinC( tn, 2.9f, 4.3f, 50.6f, 53.8f, "bronze", 2 ); WinC( tn, 22f, 23.4f, 50.6f, 53.8f, "bronze", 2 ); foreach ( float a in new[] { 2.9f, 22f } ) { SillC( tn, a, a + 1.4f, 50.6f, 53.8f, "lime", .5f, true ); B( "lime" ); OF( tn, PLASTER, a - .1f, a + 1.5f, 0, .07f, 49.1f, 50.3f ); B( "gold" ); OF( tn, METAL, a + .15f, a + 1.25f, .07f, .1f, 49.3f, 50.1f ); }
	WinC( tn, c0 - 3f, c0 + 3f, 50.2f, 54.8f, "bronze", 6, .25f ); B( "gold" ); for ( int i = 1; i < 6; i++ ) OB( tn, METAL, c0 - 3f + i - .05f, c0 - 3f + i + .05f, -.25f, -.12f, 50.2f, 54.8f ); for ( int j = 1; j < 5; j++ ) OB( tn, METAL, c0 - 3f, c0 + 3f, -.24f, -.14f, 50.2f + j * .92f - .03f, 50.2f + j * .92f + .03f );
	B( "lime" ); foreach ( int s in new[] { -1, 1 } ) { foreach ( float o in new[] { 3.4f, 4.15f, 4.9f, 5.65f } ) OF( tn, PLASTER, c0 + s * o - .24f, c0 + s * o + .24f, 0, .3f - MathF.Abs( o - 4.5f ) * .06f, 48.6f, P + (o < 5 ? 1.3f : .4f) ); foreach ( float o in new[] { 7.2f, 7.8f, 12.2f, 12.8f } ) OF( tn, PLASTER, c0 + s * o - .2f, c0 + s * o + .2f, 0, .14f, 48.6f, P + .1f ); }
	OB( tn, PLASTER, c0 - 6.2f, c0 + 6.2f, -T, .1f, P, P + 1.0f ); OB( tn, PLASTER, c0 - 3.1f, c0 + 3.1f, -T, .26f, P + 1.0f, P + 2.1f ); OB( tn, PLASTER, c0 - 1.6f, c0 + 1.6f, -T, .2f, P + 2.1f, P + 2.8f ); B( "gold" ); OF( tn, METAL, c0 - 3.1f, c0 + 3.1f, 0, .32f, 55.2f, 55.4f ); for ( int i = 0; i < 9; i++ ) { float t = (i - 4) * 18 * MathF.PI / 180; Bar( METAL, At( tn, c0, .28f, P + 1.05f ), At( tn, c0 + MathF.Sin( t ) * 1.3f, .28f, P + 1.05f + MathF.Cos( t ) * 1.3f ), .07f, .06f ); }
	B( "lime" ); Sweep( PLASTER, new Vector2[] { new( 0, P - .5f ), new( .1f, P - .45f ), new( .1f, P - .2f ), new( .3f, P - .1f ), new( .3f, P + .1f ), new( -.4f, P + .14f ) }, new Vector2[] { new( x0, yF - 14f ), new( x0, yF - 13.9f ) }.Select( q => q ).Take( 0 ).Append( new Vector2( x1, yF ) ).Append( new Vector2( x0, yF ) ).ToArray() );
	B( "blackwall" ); foreach ( var (a, b) in new[] { (0f, 4.15f), (22.15f, FL) } ) { OF( tn, WALLTILE, a, b, 0, .05f, 42.4f, F + 3.5f ); B( "gold" ); OF( tn, METAL, a, b, 0, .08f, F + 3.45f, F + 3.6f ); B( "blackwall" ); }
	// poster cases beside the entrance and in the recess
	void Poster( (Vector3, Vector3, Vector3) f, float a, float d, string bg, Color ink, params (string s, float dz, float cap)[] t ) { B( "gold" ); OF( f, METAL, a - .72f, a + .72f, d, d + .1f, F + .75f, F + 2.95f ); B( bg ); FV( f, PLAIN, a - .62f, a + .62f, d + .105f, F + .85f, F + 2.85f ); foreach ( var (s, dz, cap) in t ) Text( s, At( f, a, d + .115f, F + 1.85f + dz ), f.Item3, cap, ink, "Georgia" ); }
	Poster( tn, 2.1f, .05f, "oxide", new Color( .95f, .83f, .55f ), ("COPPER", .55f, .17f), ("CANYON", .28f, .17f), ("A STORY OF THE", -.2f, .06f), ("BADLANDS", -.34f, .09f) ); Poster( tn, 24.2f, .05f, "navy", new Color( .93f, .88f, .74f ), ("LAST", .55f, .2f), ("FERRY", .25f, .2f), ("TO PORT SABLE", -.2f, .07f) );
	// marquee
	{
		const float m0 = c0 - 7.6f, m1 = c0 + 7.6f, mz = 46.95f; B( "oxide" ); OB( tn, PLAIN, m0, m1, 0, 2.3f, mz, mz + 1.45f ); B( "emitw" ); FV( tn, EMIT, m0 + .3f, m1 - .3f, 2.33f, mz + .25f, mz + 1.2f ); var ml = (At( tn, m1, 0, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); var mr = (At( tn, m0, 2.3f, 0 ), V3( 0, 1, 0 ), V3( 1, 0, 0 )); ml = (At( tn, m1, 2.3f, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); mr = (At( tn, m0, 0, 0 ), V3( 0, 1, 0 ), V3( 1, 0, 0 )); foreach ( var f in new[] { ml, mr } ) FV( f, EMIT, .25f, 2.05f, .03f, mz + .25f, mz + 1.2f );
		B( "gold" ); foreach ( float z in new[] { mz + .02f, mz + 1.27f } ) { OB( tn, METAL, m0 - .06f, m1 + .06f, 2.3f, 2.42f, z, z + .16f ); foreach ( var f in new[] { ml, mr } ) OB( f, METAL, 0, 2.3f, 0, .1f, z, z + .16f ); }
		for ( float a = m0 + .15f; a < m1; a += .32f ) foreach ( float z in new[] { mz + .1f, mz + 1.35f } ) { B( "bulb" ); FQ( tn, EMIT, V3( a - .045f, 2.44f, z - .045f ), V3( a + .045f, 2.44f, z - .045f ), V3( a + .045f, 2.44f, z + .045f ), V3( a - .045f, 2.44f, z + .045f ) ); } foreach ( var f in new[] { ml, mr } ) for ( float a = .2f; a < 2.2f; a += .32f ) foreach ( float z in new[] { mz + .1f, mz + 1.35f } ) FV( f, EMIT, a - .045f, a + .045f, .115f, z - .045f, z + .045f );
		for ( int i = 0; i < 14; i++ ) for ( int j = 0; j < 3; j++ ) OB( tn, EMIT, m0 + .6f + i * 1.077f - .07f, m0 + .6f + i * 1.077f + .07f, .35f + j * .75f, .49f + j * .75f, mz - .04f, mz ); var ink = new Color( .07f, .04f, .04f ); Text( "NOW SHOWING   COPPER CANYON", At( tn, c0, 2.345f, mz + .9f ), tn.n, .27f, ink, "Poppins" ); Text( "SATURDAY   IRONVALE CIVIC ORCHESTRA   7.30", At( tn, c0, 2.345f, mz + .47f ), tn.n, .17f, new Color( .55f, .05f, .04f ), "Poppins" ); foreach ( var f in new[] { ml, mr } ) Text( "ALDER", At( f, 1.15f, .045f, mz + .72f ), f.Item3, .34f, ink, "Poppins" );
		Text( "THE ALDER", At( tn, c0, 2.38f, mz + 1.86f ), tn.n, .62f, new Color( 1f, .32f, .16f ), "Georgia" ); B( "black" ); foreach ( float a in new[] { c0 - 2.6f, c0 - .9f, c0 + .9f, c0 + 2.6f } ) Bar( METAL, At( tn, a, 2.3f, mz + 1.4f ), At( tn, a, 2.3f, mz + 2.3f ), .05f, .05f ); Bar( METAL, At( tn, c0 - 3f, 2.3f, mz + 1.55f ), At( tn, c0 + 3f, 2.3f, mz + 1.55f ), .05f, .05f );
		foreach ( float a in new[] { c0 - 5.5f, c0 + 5.5f } ) Bar( METAL, At( tn, a, .2f, 50.2f ), At( tn, a, 2.1f, mz + 1.45f ), .05f, .05f ); LampAt( ax, yF + .5f, mz - .7f, 11, 1.9f );
	}
	{	// blade sign
		var bl = (At( tn, c0, .25f, 0 ), V3( 0, 1, 0 ), V3( 1, 0, 0 )); var bl2 = (At( tn, c0, 2.05f, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )); B( "oxide" ); OB( bl, PLAIN, 0, 1.8f, -.2f, .2f, 50.2f, 58.4f ); OB( bl, PLAIN, .2f, 1.6f, -.16f, .16f, 58.4f, 59.2f ); OB( bl, PLAIN, .5f, 1.3f, -.12f, .12f, 59.2f, 59.8f ); B( "gold" ); foreach ( float a in new[] { -.05f, 1.75f } ) OB( bl, METAL, a, a + .1f, -.23f, .23f, 50.1f, 58.5f );
		foreach ( var f in new[] { bl, bl2 } ) { for ( int i = 0; i < 5; i++ ) Text( "ALDER"[i].ToString(), At( f, .9f, .22f, 57.5f - i * 1.6f ), f.Item3, 1.0f, new Color( 1f, .86f, .55f ), "Georgia" ); B( "bulb" ); for ( float z = 50.4f; z < 58.3f; z += .36f ) foreach ( float a in new[] { .14f, 1.66f } ) FV( f, EMIT, a - .04f, a + .04f, .205f, z, z + .08f ); }
	}
	// ---- body: brick flanks, auditorium roof, stage house
	bld = "Theatre body"; var wF = Fr( x0, yF, -1, 0 ); var eF = Fr( x1, yB, 1, 0 ); (float, float, float, float)[] wo = { (45.4f - HW, 45.4f + HW, ST, ST + DH) }; float LA = yF - yS0;
	Wall( wF, LA, 42.4f, AR + 1f, T, BRICK_A, null, "brickh", "brickh" ); Wall( Sh2( wF, LA ), 11.5f, 42.4f, SR, T, BRICK_A, null, "brickh", "brickh", (45.4f - LA - HW, 45.4f - LA + HW, ST, ST + DH) ); Wall( Sh2( eF, 11.5f ), LA, 42.4f, AR + 1f, T, BRICK_A, null, "brickh", "brickh" ); Wall( eF, 11.5f, 42.4f, SR, T, BRICK_A, null, "brickh", "brickh" ); var sF = Fr( x0, yB, 0, -1 ); (float, float, float, float)[] sdo = { (17.4f, 21.4f, ST, ST + 3.9f) }; Wall( sF, FL, 42.4f, SR, T, BRICK_A, null, "brickh", "brickh", sdo );
	Wall( Fr( x1, yS0, 0, 1 ), FL, AR, SR, T, BRICK_A, null, "brickh", "brickh" ); (Vector3, Vector3, Vector3) Sh2( (Vector3 o, Vector3 u, Vector3 n) f, float a ) => (f.o + f.u * a, f.u, f.n);
	B( "lime" ); foreach ( var (f, L, h) in new[] { (wF, LA, AR + 1f), (Sh2( eF, 11.5f ), LA, AR + 1f) } ) { for ( float a = 3.2f; a < L - 1; a += 5.4f ) { B( "brickh" ); OF( f, BRICK_A, a - .35f, a + .35f, 0, .18f, 42.4f, h - .9f ); B( "lime" ); OF( f, PLASTER, a - .42f, a + .42f, 0, .26f, h - .9f, h - .7f ); } OF( f, PLASTER, 0, L, 0, .08f, 47.2f, 47.45f ); OF( f, PLASTER, 0, L, 0, .1f, h - .6f, h - .4f ); }
	for ( int i = 0; i < 4; i++ ) { var f = Sh2( eF, 11.5f ); float a = 5.9f + i * 5.4f; B( "greystone" ); OF( f, PLASTER, a - 1.3f, a + 1.3f, 0, .06f, 48.6f, 53.4f ); B( "brickh" ); OF( f, BRICK_B, a - 1.1f, a + 1.1f, .05f, .075f, 48.8f, 53.2f ); var g = Sh2( wF, LA - 28 + 1.6f ); }
	Coping( new Vector2[] { new( x0, yF - .4f ), new( x0, yS0 ), new( x0, yS0 - .01f ) }.Take( 2 ).ToArray(), AR + 1f, "lime", PLASTER, T, .08f ); Coping( new Vector2[] { new( x1, yS0 ), new( x1, yF - .4f ) }, AR + 1f, "lime", PLASTER, T, .08f ); Coping( new Vector2[] { new( x0, yS0 ), new( x0, yB ), new( x1, yB ), new( x1, yS0 ) }, SR, "lime", PLASTER, T, .1f, true );
	Text( "THE ALDER THEATRE", At( Sh2( eF, 0 ), 5.7f, .02f, 59.4f ), V3( 1, 0, 0 ), .52f, new Color( .92f, .87f, .74f, .8f ), "Georgia" ); Text( "PICTURES  -  VARIETY  -  CONCERTS", At( Sh2( eF, 0 ), 5.7f, .02f, 58f ), V3( 1, 0, 0 ), .24f, new Color( .92f, .87f, .74f, .7f ), "Georgia" ); Text( "ALDER", At( wF, 44.2f, .02f, 58.6f ), V3( -1, 0, 0 ), 1.6f, new Color( .92f, .87f, .74f, .8f ), "Georgia" );
	B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, yS0, yF - .3f, AR ); Top( BITUMEN, x0 + .1f, x1 - .1f, yB + .1f, yS0 + .1f, SR - .8f ); Wall( SIn( x0, yF - T ), FL, AR, P + 1, 0, BRICK_A, null, "brickh", "brickh" ); Put( "aircon_unit_large_128x64_a", V3( -160, -214, AR ), 0, root ); Put( "aircon_unit_large_128x64_a", V3( -160, -219, AR ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -147, -198, AR ), 0, root ); foreach ( var (id, x, y) in new[] { (1, -146f, -210f), (2, -150f, -216f), (4, -145f, -222f), (1, -153f, -234f), (4, -146f, -236f) } ) Put( S + $"industrial/roof_vents/roof_vent_{id}.vmdl", V3( x, y, y < -229 ? SR - .8f : AR ), 0, root ); foreach ( float a in new[] { 1.4f, 24.9f } ) Downpipe( sF, a, 43.1f, 60f ); foreach ( float a in new[] { 12f, 27.8f } ) Downpipe( wF, a, 43.1f, 54.4f );

	foreach ( var (f, L, w) in new[] { (sF, FL, 25.3f), (Sh2( wF, LA ), 11.5f, 10.5f), (eF, 11.5f, 10.5f) } ) { for ( float a = .5f; a < L; a += w ) { B( "brickh" ); OF( f, BRICK_A, a - .4f, a + .4f, 0, .2f, 42.4f, SR - 1.6f ); } B( "lime" ); OF( f, PLASTER, 0, L, 0, .3f, SR - 1.6f, SR - 1.3f ); OF( f, PLASTER, 0, L, 0, .24f, 49.1f, 49.4f ); }
	B( "cream" ); FV( sF, PLASTER, 2f, 24.3f, .015f, 51.2f, 56.6f ); B( "oxide" ); FV( sF, PLASTER, 2.2f, 24.1f, .02f, 51.4f, 56.4f ); Text( "IRONVALE GRAND", At( sF, 13.15f, .03f, 54.6f ), V3( 0, -1, 0 ), 1.45f, new Color( .93f, .87f, .72f ), "Georgia" ); Text( "BALLROOM  -  GRILL  -  ROOF GARDEN", At( sF, 13.15f, .03f, 52.6f ), V3( 0, -1, 0 ), .55f, new Color( .93f, .87f, .72f ), "Georgia" );
	// ---- entrance recess and foyer
	bld = "Theatre foyer"; B( "base" ); Top( CHECK, SX( 22.15f ), SX( 4.15f ), yF - 2.45f, yF + .02f, F - .02f ); Top( FLAG, x0, x1, yF, -189.2f, 43.13f ); float SX( float a ) => x1 - a; B( "bulb" ); for ( int i = 0; i < 9; i++ ) OB( tn, EMIT, 5.15f + i * 2 - .1f, 5.15f + i * 2 + .1f, -1.3f, -1.1f, F + 3.46f, F + 3.5f );
	var en = Fr( SX( 4.15f ), yF - 2.4f, 0, 1 ); foreach ( var (a0, d0, d1) in new[] { (0f, 1.6f, 4.2f), (12f, 13.8f, 16.4f) } ) Shop( en, a0, a0 + 6f, F, F + 3.5f, d0, d1, 0, .4f, "gold", WALLTILE, "blackwall", F + 3.6f, 100 );
	{	// box office bay between the two sets of doors
		B( "blackwall" ); Vector3[] bay = { V3( 6f, -.2f, 0 ), V3( 7.2f, .9f, 0 ), V3( 10.8f, .9f, 0 ), V3( 12f, -.2f, 0 ) }; for ( int i = 0; i < 3; i++ ) { var p = At( en, bay[i].x, bay[i].y, 0 ); var q = At( en, bay[i + 1].x, bay[i + 1].y, 0 ); var u = (q - p).Normal; var g = (p, u, Vector3.Cross( u, Vector3.Up )); float l = (q - p).Length; B( "blackwall" ); OB( g, WALLTILE, 0, l, -.12f, 0, F, F + 1.05f ); B( "gold" ); OB( g, METAL, -.02f, l + .02f, -.16f, .06f, F + 1.05f, F + 1.12f ); OB( g, METAL, 0, .06f, -.1f, 0, F + 1.12f, F + 2.7f ); OB( g, METAL, l - .06f, l, -.1f, 0, F + 1.12f, F + 2.7f ); B( "glass" ); OB( g, GLASS, .06f, l - .06f, -.05f, -.044f, F + 1.12f, F + 2.7f ); B( "oxide" ); OB( g, PLAIN, 0, l, -.14f, .04f, F + 2.7f, F + 3.5f ); if ( i == 1 ) Text( "BOX OFFICE", At( g, l / 2, .05f, F + 3.1f ), g.Item3, .26f, new Color( 1f, .86f, .55f ), "Georgia" ); }
		Put( TILL, At( en, 9.6f, .45f, F + 1.0f ), -90, root, .9f ); B( "walnut" ); OB( en, WOODA, 7.4f, 10.6f, .15f, .78f, F + .95f, F + 1.0f ); Wall( Fr( en.o.x - 6f, yF - 4.6f, 0, 1 ), 6f, F, F + 3.5f, .1f, SMOOTH, STRIPE, "linen", "burgwall", (1.4f - HW, 1.4f + HW, F, F + DH) ); foreach ( float a in new[] { 6f, 11.9f } ) Wall( Fr( en.o.x - a, yF - 4.7f, 1, 0 ), 2.25f, F, F + 3.5f, .1f, a == 6f ? STRIPE : SMOOTH, a == 6f ? SMOOTH : STRIPE, a == 6f ? "burgwall" : "linen", a == 6f ? "linen" : "burgwall" ); DoorAt( en.o.x - 7.4f, yF - 4.65f, F, 90, "wooden_door_01d", FR1, 95, walnut ); B( "linen" ); Under( SMOOTH, en.o.x - 12f, en.o.x - 6f, yF - 4.7f, yF - 1.4f, F + 3.45f ); B( "oxide" ); OB( Fr( en.o.x - 6f, yF - 4.6f, 0, 1 ), PLAIN, -.02f, 6.02f, -.12f, 2.2f, F + 3.5f, F + 3.62f );
	}
	const float FC = 47.95f; (string, string, float)[] foy = { (PANEL, "base", F + 1.5f), (STRIPE, "burgwall", FC) }; (string, string, float)[] foy2 = { (PANEL, "base", UP + 1.5f), (STRIPE, "burgwall", FC) }; var iF = SIn( xi0, yF - 2.42f ); Lining( iF, IW, F, foy, (IW - 21.75f, IW - 3.75f, F, F + 3.5f) ); (float, float, float, float)[] dro = { (4.1f - 1.32f, 4.1f + 1.32f, UP, UP + DH), (21.4f - 1.32f, 21.4f + 1.32f, UP, UP + DH) }; var fB = Fr( xi1, yR, 0, 1 );
	Lining( WIn( xi1, yF - 2.42f ), 6.4f, F, foy ); Lining( Fr( xi0, -198.9f, 1, 0 ), 6.4f, F, foy ); panelZ = UP; Lining( WIn( xi1, -198.9f ), 5.3f, F, foy2 ); Lining( Fr( xi0, yR, 1, 0 ), 5.3f, F, foy2 ); Lining( fB, IW, UP, foy2, dro ); panelZ = F;
	B( "carpet" ); Top( FABRIC, xi0, xi1, -198.95f, yF - 2.45f, F ); B( "linen" ); Under( EMBOSS, xi0, xi1, yR, yF - 2.4f, FC ); Flight( Fr( xi1, -198.9f, 0, 1 ), 0, IW, F, 9, 1.5f / 9, .32f, TERRAZZO, "marbleflat" ); B( "carpet" ); OB( Fr( xi1, -201.46f, 0, 1 ), FABRIC, 0, IW, yR + 201.46f - .3f, 0, UP - .3f, UP ); foreach ( var (a, b) in new[] { (2.6f, 5.6f), (19.9f, 22.9f) } ) for ( int i = 0; i < 9; i++ ) { float d = -i * .32f, z = F + (i + 1) * 1.5f / 9; OB( Fr( xi1, -198.9f, 0, 1 ), FABRIC, a, b, i == 8 ? d - .05f : d - .32f, d + .016f, z - 1.5f / 9, z + .012f ); }
	B( "gold" ); foreach ( float a in new[] { 2.4f, 5.8f, 12.75f, 19.7f, 23.1f } ) Rail( At( Fr( xi1, -198.9f, 0, 1 ), a, -.05f, F + .16f ), At( Fr( xi1, -198.9f, 0, 1 ), a, -2.6f, UP ), .92f, .6f );
	foreach ( var (f, l) in new[] { (iF, IW), (fB, IW), (WIn( xi1, yF - 2.42f ), 11.7f), (Fr( xi0, yR, 1, 0 ), 11.7f) } ) { Crown( f, 0, l, FC, "terra", 1.3f ); Crown( f, 0, l, FC - .3f, "gold", .35f ); } foreach ( var x in new[] { -161.5f, -144.2f } ) DoubleDoor( x, yR - .15f, UP, 90, "wooden_door_01b", 95, new Color( .15f, .035f, .025f ) );
	Chandelier( ax, -197, FC, FC - 1.1f, .95f, 10 ); foreach ( float x in new[] { -161f, -144.7f } ) Chandelier( x, -197, FC, FC - .95f, .6f, 6 ); LampAt( -159f, -198f, FC - 1.3f, 10, 1.8f ); LampAt( -146.5f, -198f, FC - 1.3f, 10, 1.8f );
	{	// concession counter on the west side
		var f = (V3( -163f, -193.4f, 0 ), V3( 0, -1, 0 ), V3( 1, 0, 0 )); f = Fr( -163f, -198.3f, 1, 0 ); B( "walnut" ); OB( f, WOODA, 0, 4.6f, -.6f, 0, F, F + 1.0f ); B( "marble" ); OB( f, TERRAZZO, -.06f, 4.66f, -.68f, .06f, F + 1.0f, F + 1.05f ); B( "glass" ); OB( f, GLASS, .3f, 2.4f, -.06f, -.05f, F + 1.05f, F + 1.5f ); OB( f, GLASS, .3f, 2.4f, -.55f, -.05f, F + 1.5f, F + 1.51f ); Put( TILL, At( f, 3.6f, -.3f, F + 1.05f ), 0, root, .9f ); var w = Fr( xi0, -198.3f, 1, 0 ); B( "walnut" ); OF( w, WOODA, 0, 4.6f, 0, .5f, F, F + .95f ); B( "menu" ); OF( w, PLAIN, .4f, 4.2f, 0, .05f, F + 1.75f, F + 2.8f ); foreach ( var (s, z) in new[] { ("POPCORN  1.50     SODA  1.00", 2.5f), ("ICE CREAM  1.75     COFFEE  1.25", 2.1f) } ) Text( s, At( w, 2.3f, .06f, F + z ), V3( 1, 0, 0 ), .11f, new Color( .95f, .88f, .7f ), "Georgia" ); Text( "REFRESHMENTS", At( w, 2.3f, .02f, F + 3.1f ), V3( 1, 0, 0 ), .2f, new Color( .95f, .78f, .42f ), "Georgia" ); B( "oxide" ); for ( int i = 0; i < 9; i++ ) Lathe( PLAIN, At( f, .5f + i * .22f, -.3f, F + 1.05f ), 8, (.06f, 0), (.085f, .2f) ); Put( "microwave", At( w, 3.8f, .25f, F + .95f ), 0, root );
	}
	Put( SOFA, V3( -141f, -195.4f, F ), 180, root ); foreach ( float y in new[] { -193.6f, -197.4f } ) Put( ARMCH, V3( -141.1f, y, F ), 180, root ); Put( "coffeetablea", V3( -142.4f, -195.4f, F ), 0, root ); foreach ( var (a, d) in new[] { (9f, 0f), (12.75f, 0f), (16.5f, 0f) } ) { var f = fB; B( "gold" ); OF( f, METAL, a - .65f, a + .65f, 0, .06f, UP + .9f, UP + 2.5f ); B( a == 12.75f ? "navy" : "oxide" ); FV( f, PLAIN, a - .56f, a + .56f, .065f, UP + .98f, UP + 2.42f ); Text( a == 9f ? "SPRING REVUE" : a == 12.75f ? "GRAND ORGAN" : "HARVEST BALL", At( f, a, .075f, UP + 1.8f ), V3( 0, 1, 0 ), .1f, new Color( .95f, .85f, .6f ), "Georgia" ); }

	// ---- auditorium: rake from 44.7 at the doors to 43.2 below the stage
	bld = "Auditorium"; const float yA = -204.4f, y1r = -206.2f, y2r = -223.4f, AC = 54.6f; float Rake( float y ) => y > y1r ? UP : y < y2r ? F : F + (UP - F) * (y - y2r) / (y1r - y2r);
	B( "carpet" ); Top( FABRIC, xi0, xi1, y1r, yA + .1f, UP ); Quad( FABRIC, V3( xi0, y2r, F ), V3( xi1, y2r, F ), V3( xi1, y1r, UP ), V3( xi0, y1r, UP ) ); Top( FABRIC, xi0, xi1, -226.1f, y2r, F );
	(string, string, float)[] aud = { (PANEL, "base", 46.1f), (STRIPE, "burgwall", 52.6f), (PLASTER, "terra", AC) }; panelZ = 43.2f; var aN = SIn( xi0, yA ); Lining( aN, IW, F, aud, dro.Select( q => (IW - q.Item2, IW - q.Item1, q.Item3, q.Item4) ).ToArray() ); var aE = WIn( xi1, yA ); var aW = Fr( xi0, yP, 1, 0 ); Lining( aE, 23.6f, F, aud ); Lining( aW, 23.6f, F, aud );
	foreach ( var f in new[] { aE, aW } ) { Crown( f, 0, 23.6f, AC, "terra", 2f ); Crown( f, 0, 23.6f, 52.7f, "gold", .6f ); foreach ( float a in new[] { 3f, 7.4f, 11.8f, 16.2f, 20.6f } ) { B( "terra" ); OF( f, PLASTER, a - .4f, a + .4f, 0, .18f, F, 52.4f ); B( "gold" ); OF( f, PLASTER, a - .46f, a + .46f, 0, .26f, 51.8f, 52.2f ); var q = At( f, a, .2f, 47.6f ); B( "goldr" ); Lathe( METAL, q + f.Item3 * .12f, 8, (.02f, -.25f), (.1f, 0) ); Bulb( q + f.Item3 * .12f + Vector3.Up * .14f, .12f ); } }
	B( "terra" ); Under( EMBOSS, xi0, xi1, yP, yA, AC ); { var c = V3( ax, -216f, AC ); B( "goldr" ); foreach ( var (r, z) in new[] { (7f, .0f), (5.4f, .28f), (3.8f, .56f) } ) { Lathe( PLASTER, c - Vector3.Up * (.3f + z), 40, (r - .5f, .0f), (r, .04f), (r + .15f, .3f) ); B( "bulb" ); for ( int i = 0; i < 40; i++ ) { float t = MathF.Tau * i / 40, t2 = MathF.Tau * (i + 1) / 40; Vector3 K( float rr, float tt ) => c + V3( rr * MathF.Cos( tt ), rr * MathF.Sin( tt ), -.3f - z - .012f ); Quad( EMIT, K( r - .52f, t2 ), K( r - .34f, t2 ), K( r - .34f, t ), K( r - .52f, t ) ); } B( "terra" ); Face( PLASTER, Enumerable.Range( 0, 40 ).Select( i => c + V3( (r - .5f) * MathF.Cos( -MathF.Tau * i / 40 ), (r - .5f) * MathF.Sin( -MathF.Tau * i / 40 ), -.3f - z ) ).ToArray() ); B( "goldr" ); } }
	// balcony: closed off above the rear stalls, seen from the stage
	{
		const float bzz = 48.3f; var f = Fr( xi1, -210f, 0, 1 ); f = SIn( xi0, -210f ); B( "terra" ); OB( f, PLASTER, 0, IW, -5.7f, 0, bzz, bzz + .35f ); OB( f, PLASTER, 0, IW, -.2f, .12f, bzz - .1f, bzz + 1.25f ); B( "gold" ); OF( f, PLASTER, 0, IW, .12f, .2f, bzz + 1.05f, bzz + 1.3f ); OF( f, PLASTER, 0, IW, .12f, .18f, bzz - .05f, bzz + .12f ); for ( float a = 1.3f; a < IW - 1; a += 2.55f ) { OF( f, PLASTER, a - .9f, a + .9f, .12f, .155f, bzz + .3f, bzz + .88f ); }
		for ( int r = 0; r < 4; r++ ) { float d = -1.2f - r * 1.1f, z = bzz + .35f + r * .42f; B( "carpet" ); OB( f, FABRIC, 0, IW, d - 1.1f, d + .3f, z - .3f, z ); B( "seat" ); for ( float a = .5f; a < IW - .5f; a += .62f ) { OF( f, FABRIC, a, a + .52f, d - .3f, d - .18f, z + .3f, z + 1.0f ); } } B( "black" ); foreach ( float a in new[] { 11f, 12.75f, 14.5f } ) OF( aN, PLAIN, a - .25f, a + .25f, 0, .03f, 52.9f, 53.4f ); B( "bulb" ); for ( float a = 2.1f; a < IW; a += 4.26f ) OB( f, EMIT, a - .25f, a + .25f, -3f, -2.5f, bzz - .14f, bzz - .1f ); B( "goldr" );
	}
	// seats
	void Seat( float x, float y, float z ) { var f = SIn( x, y ); B( "seat" ); FQ( f, FABRIC, V3( .04f, -.18f, z + .3f ), V3( .52f, -.18f, z + .3f ), V3( .52f, -.26f, z + 1f ), V3( .04f, -.26f, z + 1f ) ); FQ( f, FABRIC, V3( .52f, -.26f, z + .3f ), V3( .04f, -.26f, z + .3f ), V3( .04f, -.34f, z + 1f ), V3( .52f, -.34f, z + 1f ) ); FQ( f, FABRIC, V3( .04f, -.26f, z + 1f ), V3( .52f, -.26f, z + 1f ), V3( .52f, -.34f, z + 1f ), V3( .04f, -.34f, z + 1f ) ); OB( f, FABRIC, .05f, .51f, -.2f, .24f, z + .36f, z + .47f ); B( "walnut" ); OB( f, WOODA, -.02f, .04f, -.3f, .2f, z, z + .64f ); }
	for ( int r = 0; r < 14; r++ ) { float y = -207.3f - r * 1.12f, z = Rake( y - .3f ); foreach ( var (sx, n) in new[] { (-165.4f, 4), (-159.9f, 11), (-152.45f, 11), (-142.65f, 4) } ) { for ( int i = 0; i < n; i++ ) Seat( sx + i * .56f, y, z ); B( "walnut" ); OB( SIn( sx + n * .56f, y ), WOODA, -.02f, .04f, -.3f, .2f, z, z + .64f ); } }
	// proscenium, apron, steps
	bld = "Stage"; var pf = Fr( xi1, yP, 0, 1 ); const float o0 = 12.75f - 6.5f, o1 = 12.75f + 6.5f, oz = 51.4f; (float, float, float, float)[] po = { (o0, o1, ST - .05f, oz) }; Wall( pf, IW, F, SR - 1.2f, .5f, PLASTER, BRICK_OLD, "terra", "blackwall", po ); B( "gold" ); foreach ( var (e, d, w) in new[] { (0f, .32f, .3f), (.42f, .2f, .3f), (.84f, .1f, .25f) } ) { OF( pf, PLASTER, o0 - e - w, o0 - e, 0, d, ST, oz + e + w ); OF( pf, PLASTER, o1 + e, o1 + e + w, 0, d, ST, oz + e + w ); OF( pf, PLASTER, o0 - e, o1 + e, 0, d, oz + e, oz + e + w ); } OF( pf, PLASTER, 12.75f - 1.1f, 12.75f + 1.1f, 0, .5f, oz - .1f, oz + 1.6f ); Text( "A", At( pf, 12.75f, .51f, oz + .75f ), V3( 0, 1, 0 ), .8f, new Color( .3f, .16f, .06f ), "Georgia" ); foreach ( float a in new[] { 2.6f, 22.9f } ) { B( "burgwall" ); FV( pf, STRIPE, a - 1.6f, a + 1.6f, .03f, 46.2f, 52f ); B( "gold" ); foreach ( float q in new[] { a - 1.7f, a + 1.6f } ) OF( pf, PLASTER, q, q + .1f, 0, .08f, 46.1f, 52.1f ); OF( pf, PLASTER, a - 1.7f, a + 1.7f, 0, .08f, 52f, 52.1f ); OF( pf, PLASTER, a - 1.7f, a + 1.7f, 0, .08f, 46.1f, 46.2f ); } Crown( pf, 0, IW, AC, "terra", 2f );
	B( "base" ); Top( BOARDS, xi0, xi1, yS1, yP + .1f, ST ); Top( BOARDS, -163.2f, -142.5f, yP, -226f, ST ); B( "walnut" ); FV( SIn( xi0, -226f ).Item1 == default ? pf : Fr( -142.5f, -226f, 0, 1 ), WOODA, 0, 20.7f, 0, F, ST ); FV( Fr( -142.5f, -228f, 1, 0 ), WOODA, 0, 2, 0, F, ST ); FV( WIn( -163.2f, -226f ), WOODA, 0, 2, 0, F, ST ); B( "gold" ); OB( Fr( -142.5f, -226f, 0, 1 ), METAL, 0, 20.7f, -.12f, .05f, ST - .1f, ST + .012f );
	foreach ( float x in new[] { -161.2f, -142.7f } ) { Flight( Fr( x, -224.5f, 0, 1 ), 0, 1.7f, F, 6, 1f / 6, .3f, BOARDS, "base" ); B( "gold" ); Rail( V3( x == -161.2f ? x + .05f : x - 1.75f, -224.5f, F + .15f ), V3( x == -161.2f ? x + .05f : x - 1.75f, -226f, ST ), .92f, .5f ); }
	Folds( pf, o0 - .4f, o0 + 1.9f, -.95f, ST + .02f, oz + .2f, "curtain", .3f, true, .16f ); Folds( pf, o1 - 1.9f, o1 + .4f, -.95f, ST + .02f, oz + .2f, "curtain", .3f, true, .16f ); Folds( pf, o0 - .4f, o1 + .4f, -.7f, oz - 1.15f, oz + .3f, "curtain", .34f, true, .14f ); B( "gold" ); OB( pf, FABRIC, o0 - .4f, o1 + .4f, -.68f, -.5f, oz - 1.28f, oz - 1.12f );
	(string, string, float)[] sw2 = { (BRICK_OLD, "blackwall", SR - 1.2f) }; Lining( WIn( xi1, yS0 ), 11.1f, F, sw2 ); Lining( Fr( xi0, yS1, 1, 0 ), 11.1f, F, sw2, (yF - 45.4f - yS1 - HW, yF - 45.4f - yS1 + HW, ST, ST + DH) ); Lining( Fr( xi1, yS1, 0, 1 ), IW, F, sw2, sdo.Select( q => (IW + T - q.Item2, IW + T - q.Item1, q.Item3, q.Item4) ).ToArray() ); B( "blackwall" ); Under( SMOOTH, xi0, xi1, yS1, yS0, SR - 1.2f );
	foreach ( float d in new[] { -3.6f, -6.6f } ) { Folds( pf, .8f, 4.6f, d, ST + .02f, 53f, "blackcloth", .34f, true, .12f ); Folds( pf, IW - 4.6f, IW - .8f, d, ST + .02f, 53f, "blackcloth", .34f, true, .12f ); } B( "linen" ); OB( pf, PLAIN, 5.4f, IW - 5.4f, -10.4f, -10.36f, ST + 4.0f, 53f ); B( "black" ); OB( pf, METAL, 5.3f, IW - 5.3f, -10.44f, -10.32f, ST + 3.9f, ST + 4.0f ); B( "black" ); foreach ( float d in new[] { -2.2f, -5f, -8f } ) { Tube( METAL, At( pf, 3f, d, 52.6f ), At( pf, IW - 3f, d, 52.6f ), .03f, -1, 8 ); foreach ( float a in new[] { 5f, 10f, 15.5f, 20.5f } ) Tube( METAL, At( pf, a, d, 52.6f ), At( pf, a, d, SR - 1.2f ), .012f, -1, 4, false ); if ( d > -6 ) foreach ( float a in new[] { 7f, 11f, 14.5f, 18.5f } ) Put( SPOT, At( pf, a, d, 52.35f ), 0, root, 1, Rotation.From( 60, d > -3 ? -90 : 90, 0 ), false ); }
	Text( "STAGE DOOR", V3( x0 - .02f, yF - 43.9f, ST + 1.9f ), V3( -1, 0, 0 ), .15f, new Color( .95f, .88f, .72f ), "Georgia" ); DoorAt( x0 + .2f, yF - 45.4f, ST, 0, "metaldoor04a", FRM, 95, new Color( .35f, .42f, .4f ) ); LampAt( ax, -233.5f, 50.4f, 13, 2.2f, soft ); LampAt( ax, -223.5f, 51.5f, 15, 2f ); LampAt( ax, -211.5f, 50.6f, 14, 1.8f ); LampAt( ax, -206.8f, 47.6f, 11, 1.1f );
	// stage door steps in the alley, loading dock behind the stage
	bld = "Theatre body"; { float y = yF - 45.4f; B( "conc" ); OB( Fr( x0 - 1.5f, y - .9f, 0, -1 ), CONCR, 0, 1.5f, -1.8f, 0, 42.8f, ST ); Flight( Fr( x0, y + .9f + 1.4f, 0, 1 ), 0, 1.5f, 43.12f, 6, 1.08f / 6, .28f, CONCR, "conc" ); B( "black" ); Rail( V3( x0 - 1.45f, y + 2.3f, 43.3f ), V3( x0 - 1.45f, y + .9f, ST ), .95f, .3f ); Rail( V3( x0 - 1.45f, y + .9f, ST ), V3( x0 - 1.45f, y - .85f, ST ), 1f, .3f ); Rail( V3( x0 - 1.45f, y - .85f, ST ), V3( x0, y - .85f, ST ), 1f, .3f ); Put( SECL, V3( x0, y - 1.3f, ST + 2.9f ), 180, root ); }
	B( "conc" ); OB( sF, CONCR, 14.4f, 23f, 0, 2.4f, 42.8f, ST ); B( "yellow" ); OB( sF, PLAIN, 14.4f, 23f, 2.4f, 2.44f, ST - .25f, ST - .1f ); B( "conc" ); Flight( (At( sF, 12.72f, 0, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), 0, 2.4f, 43.12f, 6, 1.08f / 6, .28f, CONCR, "conc" ); B( "conc" ); OB( sF, CONCR, 14.1f, 14.41f, 0, 2.4f, 42.8f, ST ); B( "black" ); Rail( At( sF, 23f, .05f, ST ), At( sF, 23f, 2.35f, ST ) ); panelLeaves.Add( (At( sF, 17.42f, -.05f, ST ), V3( 1, 0, 0 ), 1.96f, 3.86f, -105, "oxide") ); panelLeaves.Add( (At( sF, 21.38f, -.05f, ST ), V3( -1, 0, 0 ), 1.96f, 3.86f, 105, "oxide") ); Text( "SCENERY DOCK", At( sF, 19.4f, .02f, ST + 4.3f ), V3( 0, -1, 0 ), .22f, new Color( .95f, .88f, .72f ), "Georgia" ); Put( SECL, At( sF, 16f, 0, ST + 4.4f ), -90, root );
}
cancellationToken.ThrowIfCancellationRequested();


// ================= Market Row: five empty shop units on Market Street, two storeys, x -218.5..-139.6, y -280.4..-268 =================
{
	const float F = 43.2f, y0 = -280.4f, y1 = -268f, CL = 47.1f, L2 = 47.7f, R = 52.2f, T = .35f; panelZ = F;
	var units = new[] { (-218.4f, -205.1f, BRICK_B, "base", "lime", "green"), (-205.1f, -191.8f, BRICKH, "brickh", "cream", "oxide"), (-191.8f, -178.5f, BRICK_C, "buff", "lime", "navy"), (-178.5f, -165.2f, BRICK_B, "base", "greystone", "green"), (-157.2f, -139.7f, BRICKH, "brickh", "lime", "navy") }; int no = 0;
	foreach ( var (a, b, mat, st, trim, shop) in units )
	{
		cancellationToken.ThrowIfCancellationRequested(); no++; bld = $"Market Row {no}"; float L = b - a, P = R + (no % 2 == 0 ? 1.7f : 1.1f), rec = 1.1f; bool corner = no == 5; var f = Fr( a, y0, 0, -1 ); var n = Fr( b, y1, 0, 1 ); var e = Fr( b, y0, 1, 0 ); var w = Fr( a, y1, -1, 0 ); const float D = y1 - y0; float d0 = L / 2 - 1.3f, d1 = L / 2 + 1.3f;
		int nw = corner ? 5 : 4; var win = Enumerable.Range( 0, nw ).Select( i => L * (i + .5f) / nw ).Select( c => (c - .7f, c + .7f, L2 + 1f, L2 + 3.1f) ).ToArray(); (float, float, float, float)[] so = { (.6f, L - .6f, F, F + 3.2f) }; Wall( f, L, 42.4f, L2, T, mat, null, st, st, so ); Wall( f, L, L2, P, T, mat, null, st, st, win );
		(float, float, float, float)[] ro = { (L / 2 - 1.6f, L / 2 + 1.6f, F, F + 3.2f), (1.7f - HW, 1.7f + HW, F, F + DH) }; var rw = new[] { 2.4f, L / 2, L - 2.4f }.Select( c => (c - .55f, c + .55f, L2 + 1f, L2 + 2.9f) ).ToArray(); Wall( n, L, 42.4f, L2, T, mat, null, st, st, ro ); Wall( n, L, L2, P, T, mat, null, st, st, rw ); foreach ( var g in new[] { e, w } ) Wall( g, D, 42.4f, P, T, mat, null, st, st );
		Shop( f, .6f, L - .6f, F, F + 3.2f, d0, d1, rec, .5f, shop, PLAIN, shop, CL, 100 ); foreach ( var (x0, x1, z, zt) in win ) { WinC( f, x0, x1, z, zt, "cream", 2 ); SillC( f, x0, x1, z, zt, trim, .32f, true ); } foreach ( var (x0, x1, z, zt) in rw ) { WinC( n, x0, x1, z, zt, "cream" ); SillC( n, x0, x1, z, zt, "greystone", .2f ); }
		B( shop ); OF( f, PLAIN, .15f, L - .15f, 0, .12f, F + 3.2f, F + 3.95f ); OF( f, PLAIN, .05f, L - .05f, 0, .3f, F + 3.95f, F + 4.12f ); foreach ( float q in new[] { .15f, L - .55f } ) { OF( f, PLAIN, q, q + .4f, 0, .1f, F - .4f, F + 3.2f ); OF( f, PLAIN, q - .03f, q + .43f, 0, .15f, F - .4f, F + .4f ); }
		var pth = new Vector2[] { new( a, y1 ), new( a, y0 ), new( b, y0 ), new( b, y1 ) }; if ( no is 2 or 3 or 4 ) pth = new Vector2[] { new( a, y0 ), new( b, y0 ) }; B( trim ); Sweep( PLASTER, new Vector2[] { new( 0, P - .8f ), new( .08f, P - .75f ), new( .08f, P - .5f ), new( .34f, P - .38f ), new( .36f, P - .2f ), new( 0, P - .12f ) }, pth ); Sweep( PLASTER, new Vector2[] { new( 0, L2 - .12f ), new( .07f, L2 - .1f ), new( .07f, L2 + .06f ), new( 0, L2 + .1f ) }, pth ); for ( float q = .3f; q < L; q += .55f ) OF( f, PLASTER, q - .08f, q + .08f, 0, .28f, P - .62f, P - .42f ); B( st ); foreach ( float q in new[] { .3f, L - .3f } ) OF( f, mat, q - .3f, q + .3f, 0, .08f, L2 + .1f, P - .8f );
		Coping( new Vector2[] { new( a, y1 ), new( a, y0 ), new( b, y0 ), new( b, y1 ) }, P, trim, PLASTER, T, .06f, true ); if ( no is 1 or 4 or 5 ) { foreach ( var g in no == 1 ? new[] { w } : no == 4 ? new[] { e } : new[] { e, w } ) for ( int i = 0; i < 3; i++ ) { float c = D * (i + .5f) / 3; B( trim ); OF( g, PLASTER, c - .9f, c + .9f, 0, .05f, L2 + .9f, L2 + 3.2f ); WinC( (g.o + g.n * .22f, g.u, g.n), c - .75f, c + .75f, L2 + 1.05f, L2 + 3.05f, "cream", 2 ); } }
		// one empty lit room per unit
		var iS = Fr( b - T, y0 + T, 0, 1 ); var iN2 = (V3( a + T, y1 - T, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )); float IL = L - 2 * T, ID = D - 2 * T; (string, string, float)[] fin = { (PLASTER, no % 2 == 0 ? "wall" : "linen", CL) }; Lining( iS, IL, F, fin, (.6f - T, L - .6f - T, F, F + 3.2f) ); Lining( iN2, IL, F, fin, ro.Select( q => (L - T - q.Item2, L - T - q.Item1, q.Item3, q.Item4) ).ToArray() ); Lining( Fr( a + T, y0 + T, 1, 0 ), ID, F, fin ); Lining( (V3( b - T, y1 - T, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), ID, F, fin );
		B( "base" ); Top( no % 2 == 0 ? OLDBOARDS : CONCR, a + .1f, b - .1f, y0 + .02f, y1 - .02f, F ); Under( CEIL, a + T, b - T, y0 + T, y1 - T, CL ); Top( BITUMEN, a + .1f, b - .1f, y0 + .1f, y1 - .1f, R ); foreach ( float q in new[] { .27f, .73f } ) foreach ( float y in new[] { y0 + 3.4f, y1 - 3.4f } ) Troffer( a + L * q, y, CL, false ); LampAt( (a + b) / 2, (y0 + y1) / 2, CL - .8f, corner ? 11 : 9.5f, 1.7f, soft ); Skirt( Fr( a + T, y0 + T, 1, 0 ), 0, ID, F ); Skirt( (V3( b - T, y1 - T, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )), 0, ID, F );
		Text( no switch { 1 => "UNIT 1  TO LET", 2 => "UNIT 2  TO LET", 3 => "UNIT 3  TO LET", 4 => "UNIT 4  TO LET", _ => "CORNER UNIT  TO LET" }, At( f, L / 2, .135f, F + 3.58f ), V3( 0, -1, 0 ), .34f, new Color( .95f, .9f, .75f ), "Georgia" ); if ( no == 3 ) Text( "MARKET ROW  1922", At( f, L / 2, .02f, P - 1.15f + .02f ), V3( 0, -1, 0 ), .2f, new Color( .3f, .22f, .14f ), "Georgia" );
		panelLeaves.Add( (At( n, L / 2 - 1.58f, -.04f, F ), V3( -1, 0, 0 ), 1.56f, 3.16f, -105, shop) ); panelLeaves.Add( (At( n, L / 2 + 1.58f, -.04f, F ), V3( 1, 0, 0 ), 1.56f, 3.16f, 105, shop) ); DoorAt( b - 1.7f, y1 - T / 2, F, 90, "metaldoor04a", FRM, 0, new Color( .35f, .42f, .4f ) ); Put( SECL, At( n, L / 2 + 2.2f, 0, F + 3.3f ), 90, root ); Put( ACW, At( n, L - 2.4f, -.02f, F + 3.2f ), 0, root ); Downpipe( n, .3f, 43.1f, R - .3f ); Put( "aircon_unit_large_64x64_a", V3( (a + b) / 2, y1 - 3f, R ), 0, root ); Put( S + "industrial/roof_vents/roof_vent_4.vmdl", V3( a + 2.5f, y0 + 4f, R ), 0, root );
	}
	{	// carriage arch over the drive between units 4 and 5
		bld = "Market Row 4"; const float a = -165.2f, b = -157.2f; foreach ( var f in new[] { Fr( a, y0 + .6f, 0, -1 ), Fr( b, y0 + 1.1f, 0, 1 ) } ) { Wall( f, 8f, 47.6f, 50.2f, 0, BRICKH, null, "brickh", "brickh" ); B( "lime" ); OF( f, PLASTER, 0, 8, 0, .08f, 47.6f, 47.85f ); OF( f, PLASTER, 3.7f, 4.3f, 0, .16f, 47.5f, 48.2f ); Text( "HOTEL AND THEATRE PARKING", At( f, 4, .02f, 48.9f ), f.n, .32f, new Color( .95f, .9f, .75f ), "Georgia" ); } B( "lime" ); OB( Fr( a, y0 + .5f, 0, -1 ), PLASTER, 0, 8, -.7f, .1f, 50.2f, 50.36f ); OB( Fr( a, y0 + .6f, 0, -1 ), PLASTER, 0, 8, -.5f, 0, 47.55f, 47.6f );
	}
	// ---- hotel car park and the alley between hotel and theatre
	bld = "Car park"; B( "base" ); void Lay( float x0, float x1, float yy0, float yy1 ) { for ( float x = x0; x < x1 - .01f; x += 13.2f ) for ( float y = yy0; y < yy1 - .01f; y += 8f ) Top( ASPH, x, MathF.Min( x + 13.2f, x1 ), y, MathF.Min( y + 8f, yy1 ), 43.12f ); }
	Lay( -218.6f, -139.5f, -268f, -242.6f ); Lay( -165.2f, -157.2f, -280.6f, -268f ); Lay( -172f, -166f, -242.6f, -189.4f ); Lay( -166f, -139.5f, -242.6f, -240f ); B( "conc" ); Top( CONCR, -218.6f, -172f, -242.65f, -242f, 43.13f );
	B( "paint" ); void Mark( float x0, float x1, float yy0, float yy1 ) => Top( PLAIN, x0, x1, yy0, yy1, 43.129f ); for ( int i = 0; i <= 17; i++ ) { float x = -211.4f + i * 2.7f; Mark( x - .05f, x + .05f, -254.6f, -249.6f ); Mark( x - .05f, x + .05f, -261f, -256f ); } for ( int i = 0; i <= 4; i++ ) { float x = -153.2f + i * 2.7f; Mark( x - .05f, x + .05f, -261f, -256f ); Mark( x - .05f, x + .05f, -254.6f, -249.6f ); }
	foreach ( var (a, b) in new[] { (-211.4f, -165.5f), (-153.2f, -142.4f) } ) { B( "kerb" ); OB( Fr( a, -256f, 0, -1 ), WALK, 0, b - a, -1.4f, 0, 42.9f, 43.27f ); B( "base" ); Top( DIRT, a + .15f, b - .15f, -255.85f, -254.75f, 43.28f ); for ( float x = a + 2.4f; x < b - 1; x += 7.6f ) { Tree( x, -255.3f, 43.2f, .72f, x * 41 % 360 ); if ( x + 3.8f < b - 1.5f ) Put( "beech_hedge_40x128", V3( x + 3.8f, -255.3f, 43.25f ), 90, root, .8f ); } }
	foreach ( var (x, y, id, yaw, c) in new[] { (-207.4f, -252f, "vista_car", 90f, new Color( .30f, .05f, .05f )), (-199.3f, -252.1f, "vista_car", -90f, new Color( .12f, .17f, .26f )), (-185.8f, -258.6f, "vista_pickup", 90f, new Color( .32f, .36f, .30f )), (-193.9f, -258.5f, "vista_car", 90f, new Color( .62f, .62f, .60f )), (-172.3f, -252.2f, "vista_car", 90f, new Color( .55f, .45f, .28f )), (-149.2f, -258.5f, "vista_car", -90f, new Color( .10f, .22f, .16f )) } ) { Put( id, V3( x, y, 43.13f ), yaw, root, 1, null, false, c ); var g = new GameObject( true, "Car collision" ); g.Parent = root; g.WorldPosition = V3( x, y, 43.8f ) * U; g.Tags.Add( "world" ); var bc = g.Components.Create<BoxCollider>(); bc.Scale = new Vector3( 1.7f, 4.7f, 1.35f ) * U; bc.Static = true; }
	foreach ( float x in new[] { -196f, -167f, -147f } ) { B( "darkpipe" ); Lathe( METAL, V3( x, -255.3f, 43.2f ), 10, (.2f, 0), (.2f, .5f), (.07f, .55f), (.05f, 6.4f) ); foreach ( int s in new[] { -1, 1 } ) { B( "black" ); OB( Fr( x, -255.3f + s * .9f, 0, -1 ), METAL, -.16f, .16f, -.35f, .35f, 49.5f, 49.64f ); Bar( METAL, V3( x, -255.3f, 49.5f ), V3( x, -255.3f + s * .7f, 49.56f ), .05f, .05f ); B( "bulb" ); OB( Fr( x, -255.3f + s * .9f, 0, -1 ), EMIT, -.12f, .12f, -.3f, .3f, 49.48f, 49.5f ); } } LampAt( -196f, -255.3f, 48.8f, 16, 1.3f ); LampAt( -157f, -252f, 48.8f, 16, 1.3f );
	// west edge wall with the Union Avenue entrance
	void Wal( float ya, float yb, float x, float nx ) { var f = nx < 0 ? Fr( x, yb, -1, 0 ) : Fr( x, ya, 1, 0 ); float L = yb - ya; B( "brickh" ); OB( f, BRICKH, 0, L, -.3f, 0, 42.6f, 44.2f ); B( "lime" ); OB( f, PLASTER, -.05f, L + .05f, -.36f, .06f, 44.2f, 44.32f ); foreach ( float a in new[] { .25f, L - .25f } ) { B( "brickh" ); OB( f, BRICKH, a - .3f, a + .3f, -.45f, .15f, 42.6f, 44.7f ); B( "lime" ); OB( f, PLASTER, a - .38f, a + .38f, -.53f, .23f, 44.7f, 44.86f ); } } Wal( -268f, -262f, -218.4f, -1 ); Wal( -255f, -242.8f, -218.4f, -1 ); Wal( -267.9f, -262f, -139.8f, 1 ); Wal( -255f, -243f, -139.8f, 1 );
	Put( "metalwheelybin02", V3( -216.8f, -243.6f, 43.13f ), 90, root ); Put( "metalwheelybin04", V3( -209.4f, -243.5f, 43.13f ), 88, root ); Put( "metal_wheely_bin", V3( -170.9f, -226f, 43.13f ), 0, root ); Put( "metalwheelybin02", V3( -170.8f, -214f, 43.13f ), 0, root ); Put( S + "warehouse/wooden_pallet/pallet.vmdl", V3( -207f, -243.2f, 43.13f ), 6, root ); Put( "bike_rack", V3( -183f, -243.3f, 43.13f ), 90, root ); foreach ( float y in new[] { -205f, -228f } ) { Put( SECL, V3( -166, y, 47.6f ), 180, root ); } LampAt( -169f, -216f, 46.8f, 13, 1.1f );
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

