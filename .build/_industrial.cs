#line 1 "lib.cs"
// Shared builder library, joined in front of build scripts by `sb.py cs lib.cs <script>`.
// Metres in, inches out. Faces are wound counter-clockwise seen from outside.
const float U = 39.37008f;
var scene = Editor.SceneEditorSession.Active.Scene;
if ( scene.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "Open scenes/ironvale_county.scene first" );
using var sceneScope = scene.Push();
var clock = System.Diagnostics.Stopwatch.StartNew();
var matCache = new Dictionary<string, Material>(); var modelCache = new Dictionary<string, Model>();
async Task Mats( params string[] ids ) { foreach ( var id in ids ) { var m = id.Contains( '/' ) ? Material.Load( id ) : await Cloud.Load<Material>( "facepunch." + id ); if ( m is null || m.IsError ) throw new Exception( "material " + id ); matCache[id] = m; } }
async Task Models( string ids ) { foreach ( var id in ids.Split( new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries ) ) { var m = id.Contains( '/' ) ? Model.Load( id ) : await Cloud.Load<Model>( "facepunch." + id ); if ( m is null || m.IsError ) throw new Exception( "model " + id ); modelCache[id] = m; } }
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

#line 1 "industrial.cs"
// Foundry Gate industrial site: portal-frame warehouse (working shop + clear build hall) and its yard.
// Run from tools: python sb.py cs lib.cs industrial.cs
const string MP = "metal_painted_c", GALV = "materials/sbox/trimsheets/metal/metal_trim_galvanized.vmat", CMU = "materials/sbox/wall/block_a2.vmat", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat";
const string FLOOR = "concrete_pol_01", CONC = "floor_concrete_a", ROUGH = "materials/sbox/wall/concrete_rough_a.vmat", ASPH = "floor_asphalt_b", GLASS = "materials/sbox/glass/glass_a.vmat", GRP = "glass_opaque_a", GLOW = "materials/sbox/fx/light_100.vmat";
const string PLASTER = "materials/sbox/ceiling/ceiling_plaster_01.vmat", CEIL = "materials/sbox/ceiling/ceiling_tiles_a.vmat", WOOD = "chipboard_a", GRAVEL = "floor_gravel_a", WORN = "floor_old_asphalt", ROUGHA = "floor_rough_asphalt", SOIL = "floor_dirt_a";
await Mats( MP, GALV, CMU, RIB, FLOOR, CONC, ROUGH, ASPH, GLASS, GRP, GLOW, PLASTER, CEIL, WOOD, GRAVEL, WORN, ROUGHA, SOIL, "decal_asphalt_crack_line", "decal_asphalt_hole_a", "decal_asphalt_patch_line", "decal_sewer_plate_a", "decal_liquid_a", "decal_tire_mark_a", "decal_stain_a", "decal_asphalt_patch_a", "decal_asphalt_patch_b", "decal_leak_a", "decal_dirt_a" );
repeat[ASPH] = 4; repeat[WORN] = 4; repeat[ROUGHA] = 4; repeat[SOIL] = 2.5f; repeat[MP] = 2.4f; repeat[CEIL] = 1.2f; repeat[WOOD] = 1.6f; repeat[ROUGH] = 3.2f; repeat[FLOOR] = 4.1f;
string K( string g ) => "models/sbox/" + g + ".vmdl";
string PALLET = K( "warehouse/wooden_pallet/pallet" ), DRUM = K( "warehouse/oil_drums/oil_drum_a" ), CRATE1 = K( "warehouse/woodencrates/woodencrate_01" ), CRATE2 = K( "warehouse/woodencrates/woodencrate_02" ), CART1 = K( "warehouse/cardboard_carton_01/cardboard_carton_01" ), CART2 = K( "warehouse/cardboard_carton_02/cardboard_carton_02" );
string HIBAY = K( "industrial/industrial_light/industrial_light" ), STRIP = K( "industrial/industrial_strip_light/industrial_strip_light" ), EXT = K( "industrial/fire_extinguisher/fire_extinguisher" ), LOCK1 = K( "industrial/lockers/locker_group_01" ), LOCK2 = K( "industrial/lockers/locker_group_02" ), LADDER = K( "industrial/metal_ladder_01/metal_ladder_01" ), DRAWERS = K( "industrial/parts_drawers/parts_drawers" ), WALLLIGHT = K( "industrial/wall_light/wall_light" );
string COWL = K( "industrial/roof_vents/roof_vent_4" ), FLUE = K( "industrial/roof_vents/roof_vent_5" ), GAS = K( "industrial/gas_cylinder/gas_cylinder_01a" ), GAS2 = K( "industrial/gas_cylinder/gas_cylinder_02a" ), GASB = K( "industrial/gas_cylinder_tall/gas_cylinder_tall" ), MIXER = K( "construction/cement_mixer/cement_mixer" ), STEPS = K( "construction/step_ladder/step_ladder_01" );
string JERSEY = K( "street/concrete_barrier/concrete_barrier" ), WHEELIE = K( "street/wheelie_bin/wheelie_bin" ), CONE = K( "street/traffic_cone/traffic_cone" ), S5 = K( "street/street_signs/sign_speed_5" ), STOP = K( "street/street_signs/sign_stop" ), CABL = K( "street/street_cabinets/street_cabinet_large" ), GRIT = K( "street/grit_bin/grit_bin" ), CCTV = K( "street/cctv/cctv" ), ALARM = K( "street/intruder_alarm_1/intruder_alarm_1" ), SEC = K( "street/security_light/security_light" );
string CO3 = K( "warehouse/shipping_container/shipping_container_03" ), CO4 = K( "warehouse/shipping_container/shipping_container_04" ), COPEN = K( "warehouse/shipping_container/shipping_container_open" );
string CHAIR = K( "office/office_chair/office_chair" ), MON = K( "office/computer_monitor_01/computer_monitor_01" ), KEYB = K( "office/computer_keyboard/computer_keyboard" ), PC = K( "office/computer_drive_unit/computer_drive_unit" ), DLAMP = K( "office/desk_lamp/desk_lamp" ), RAD = K( "home/radiator/radiator" ), CLOCK = K( "home/clock_01/clock_01" ), MCHAIR = K( "home/metal_chair/metal_chair" ), COUNTER = K( "kitchen/kitchen_work_counter_03/kitchen_work_counter_03" ), KSHELF = K( "kitchen/kitchen_shelving/kitchen_shelving_01" ), DOORFR = K( "doors/doorframes/doorframe_metal_single" );
await Models( "corrugated_wall_a_128 corrugated_windowframe_a_128 windowframe_metal_a metaldoor02a metaldoor03a metaldoor04b electricalindustrialpanel1 electricalindustrialpanel2 cable_tray_a cable_tray_support_a aircon_unit_large_128x64_a aircon_unit_large_64x64_a street_lamp_short street_cabinet_medium skip ibc_water_tank bulkbaga2 pipe_stack square_metal_stack square_metal_stack2 square_metal_stack_flat sheet_stack plywood_stack toolchest office_desk modern_shelving_a6 cabinet_a3 metal_wheely_bin metalwheelybin03 scrap_block wooden_crate water_drum_01 pavement_sewer_element_a temporary_barrier wheelbarrow vista_truck vista_flatbed vista_car vista_pickup vista_van shippingcontainer shippingcontainer02 shippingcontainer05 warehousenoticesign dangersign01 dangersign02 cctvsign01 fireexitsign fire_exit_light fire_alarm_bell signageassemblypoint02 signagedanger04 signagenoparking01 signagenosmoking01 noparkingsign03 signagekeepclear01 emergencystop electricallever tall_weed_1 grass_weeds_01 metal_fence_panel metal_fence_post beech_hedge_40x128 weed_tree_small catwalk_ladder "
	+ string.Join( ' ', PALLET, DRUM, CRATE1, CRATE2, CART1, CART2, HIBAY, STRIP, EXT, LOCK1, LOCK2, LADDER, DRAWERS, WALLLIGHT, COWL, FLUE, GAS, GAS2, GASB, MIXER, STEPS, JERSEY, WHEELIE, CONE, S5, STOP, CABL, GRIT, CCTV, ALARM, SEC, CO3, CO4, COPEN, CHAIR, MON, KEYB, PC, DLAMP, RAD, CLOCK, MCHAIR, COUNTER, KSHELF, DOORFR ) );
var root = Root( "Industrial District" );
GameObject Kid( string n ) { var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); return g; }
var gShell = Kid( "Warehouse shell" ); var gShop = Kid( "Workshop fit-out" ); var gHall = Kid( "Build hall" ); var gYard = Kid( "Yard" );
var rnd = new Random( 41 ); float R( float a, float b ) => a + (float)rnd.NextDouble() * (b - a);

// ---- geometry batches: one tint per batch, emitted at the end in spatial chunks
var batch = new Dictionary<string, (GameObject p, Color t, bool solid, bool shadow, float smooth, List<(string m, Vector3[] p, Vector2[] uv)> f)>();
void Def( string k, GameObject p, Color t, bool solid = true, bool shadow = true, float smooth = 0 ) => batch[k] = (p, t, solid, shadow, smooth, new());
void In( string k, Action build ) { var keep = faces.ToList(); faces.Clear(); build(); batch[k].f.AddRange( faces ); faces.Clear(); faces.AddRange( keep ); }
Color C( float r, float g, float b ) => new Color( r, g, b );
Def( "Blockwork", gShell, C( .70f, .75f, 1.0f ) ); Def( "Office front", gShell, C( 1.25f, 1.34f, 1.88f ) ); Def( "Portal frame", gShell, C( .42f, .50f, .54f ) ); Def( "Purlins and girts", gShell, C( .72f, .74f, .76f ), false );
Def( "Dark trim", gShell, C( .13f, .15f, .17f ) ); Def( "Roof sheeting", gShell, C( .50f, .54f, .56f ) ); Def( "Roof liner", gShell, C( .80f, .82f, .82f ), false, false ); Def( "Gable sheeting", gShell, C( .74f, .77f, .77f ) );
Def( "Rainwater", gShell, C( .20f, .22f, .24f ), true, true, 40 ); Def( "Shutters", gShell, C( .56f, .60f, .63f ) ); Def( "Safety yellow", gShell, C( .93f, .66f, .06f ) ); Def( "Glazing", gShell, Color.White, true, false ); Def( "Glow", gShell, C( .80f, .88f, .95f ), false, false ); Def( "Rooflights", gShell, C( .80f, .88f, .86f ), true, false );
Def( "Floor slab", gShell, C( .92f, .92f, .92f ) ); Def( "Joints", gShell, C( .22f, .22f, .22f ), false, false ); Def( "Floor marks", gShell, C( .90f, .68f, .10f ), false, false );
Def( "Plaster", gShop, C( .98f, .97f, .94f ) ); Def( "Office finishes", gShop, Color.White ); Def( "Office carpet", gShop, C( .50f, .58f, .70f ) ); Def( "Office skirting", gShop, C( .34f, .38f, .42f ) );
Def( "Ductwork", gShop, C( .80f, .82f, .84f ), true, true, 40 ); Def( "Red pipework", gShop, C( .62f, .08f, .06f ), false, true, 40 ); Def( "Blue pipework", gShop, C( .16f, .34f, .58f ), false, true, 40 ); Def( "Racking blue", gShop, C( .10f, .24f, .46f ) ); Def( "Racking orange", gShop, C( .90f, .36f, .06f ) ); Def( "Bench tops", gShop, C( .82f, .70f, .55f ) );
Def( "Machine green", gShop, C( .30f, .42f, .36f ), true, true, 40 ); Def( "Machine cream", gShop, C( .82f, .80f, .72f ), true, true, 40 ); Def( "Machine grey", gShop, C( .50f, .52f, .53f ), true, true, 40 ); Def( "Bright steel", gShop, C( .80f, .81f, .83f ), true, true, 40 ); Def( "Weld curtain", gShop, C( .55f, .13f, .05f ) ); Def( "Black rubber", gShop, C( .07f, .07f, .08f ) );
Def( "Asphalt", gYard, Color.White ); Def( "Bollards", gYard, C( .93f, .66f, .06f ), true, true, 40 ); Def( "Bollard bands", gYard, C( .06f, .06f, .07f ), false, true, 40 ); Def( "Lane bays A", gYard, C( .98f, .98f, .96f ), false, false ); Def( "Lane bays B", gYard, C( .88f, .88f, .87f ), false, false ); Def( "Lane bays C", gYard, C( .80f, .80f, .80f ), false, false ); Def( "Lane joints", gYard, C( .10f, .10f, .10f ), false, false ); Def( "Worn asphalt", gYard, C( .50f, .50f, .52f ), false, false ); Def( "Dark patches", gYard, C( .95f, .95f, .97f ), false, false ); Def( "Patch decals", gYard, C( .55f, .56f, .60f ), false, false ); Def( "Soil", gYard, C( .75f, .75f, .72f ) ); Def( "Asphalt reinstated", gYard, C( .80f, .80f, .82f ), false, false ); Def( "Aprons", gYard, C( .95f, .95f, .94f ) ); Def( "Kerbs", gYard, C( .85f, .85f, .83f ) ); Def( "White lines", gYard, C( .86f, .86f, .82f ), false, false ); Def( "Yellow lines", gYard, C( .88f, .64f, .10f ), false, false ); Def( "Yard steel", gYard, C( .18f, .24f, .28f ) ); Def( "Sign board", gYard, C( .10f, .20f, .30f ) ); Def( "Wear", gYard, Color.White, false, false ); Def( "Timber", gYard, C( .70f, .58f, .42f ) ); Def( "Gravel", gYard, Color.White );

// ---- shape helpers
void Prism( string m, Vector2[] s, Vector3 a, Vector3 b, Vector3 up )
{
	Extrude( m, s, a, b, up ); var f = (b - a).Normal; var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal;
	Face( m, s.Select( q => a + r * q.x + w * q.y ).ToArray() ); Face( m, s.Reverse().Select( q => b + r * q.x + w * q.y ).ToArray() );
}
Vector2[] Ring( float rad, int n = 12 ) => Enumerable.Range( 0, n ).Select( i => new Vector2( MathF.Cos( i * MathF.Tau / n ), MathF.Sin( i * MathF.Tau / n ) ) * rad ).ToArray();
void Tube( string m, float rad, int n, params Vector3[] p )
{
	var path = new List<Vector3> { p[0] };   // corners become short swept bends
	for ( int i = 1; i + 1 < p.Length; i++ ) { float d = MathF.Min( rad * 3, MathF.Min( (p[i] - p[i - 1]).Length, (p[i + 1] - p[i]).Length ) * .45f ); Vector3 a = p[i] + (p[i - 1] - p[i]).Normal * d, b = p[i] + (p[i + 1] - p[i]).Normal * d; int q = rad > .08f ? 5 : 2; for ( int k = 0; k <= q; k++ ) { float u = k / (float)q; path.Add( Vector3.Lerp( Vector3.Lerp( a, p[i], u ), Vector3.Lerp( p[i], b, u ), u ) ); } }
	path.Add( p[^1] ); for ( int i = 0; i + 1 < path.Count; i++ ) { var d = (path[i + 1] - path[i]).Normal; Prism( m, Ring( rad, n ), path[i] - d * (i > 0 ? rad * .15f : 0), path[i + 1] + d * (i + 2 < path.Count ? rad * .15f : 0), MathF.Abs( d.z ) > .9f ? Vector3.Forward : Vector3.Up ); }
}
void Stick( string m, Vector3 a, Vector3 b, float w, float h ) => Prism( m, new Vector2[] { new( -w / 2, -h / 2 ), new( w / 2, -h / 2 ), new( w / 2, h / 2 ), new( -w / 2, h / 2 ) }, a, b, MathF.Abs( (b - a).Normal.z ) > .95f ? Vector3.Forward : Vector3.Up );
void Plate( string m, Vector3[] poly, Vector3 t ) { Face( m, poly.Select( v => v + t / 2 ).ToArray() ); Face( m, poly.Reverse().Select( v => v - t / 2 ).ToArray() ); }
// Convex solid between two matching rings; faces are oriented away from its centre.
void Loft( string m, Vector3[] a, Vector3[] b ) { var c = Vector3.Zero; foreach ( var v in a.Concat( b ) ) c += v; c /= a.Length + b.Length; void O( params Vector3[] f ) { var mid = f.Aggregate( Vector3.Zero, ( s, v ) => s + v ) / f.Length; if ( Vector3.Dot( Vector3.Cross( f[1] - f[0], f[2] - f[0] ), mid - c ) < 0 ) Array.Reverse( f ); Face( m, f ); } O( a.ToArray() ); O( b.ToArray() ); for ( int i = 0; i < a.Length; i++ ) { int j = (i + 1) % a.Length; O( a[i], a[j], b[j], b[i] ); } }
Vector3[] RectZ( float x0, float y0, float x1, float y1, float z ) => new Vector3[] { new( x0, y0, z ), new( x1, y0, z ), new( x1, y1, z ), new( x0, y1, z ) };
// Box with every edge chamfered: reads as a casting or folded cabinet, not a block.
void Cham( string m, float x0, float y0, float z0, float x1, float y1, float z1, float b )
{
	float[] lo = { x0, y0, z0 }, hi = { x1, y1, z1 }; var c = new Vector3( x0 + x1, y0 + y1, z0 + z1 ) / 2; Vector3 V( int axis, int[] s ) { var q = new float[3]; for ( int i = 0; i < 3; i++ ) q[i] = s[i] > 0 ? hi[i] - (i == axis ? 0 : b) : lo[i] + (i == axis ? 0 : b); return new( q[0], q[1], q[2] ); }
	void O( params Vector3[] f ) { var mid = f.Aggregate( Vector3.Zero, ( s, v ) => s + v ) / f.Length; if ( Vector3.Dot( Vector3.Cross( f[1] - f[0], f[2] - f[0] ), mid - c ) < 0 ) Array.Reverse( f ); Face( m, f ); }
	int[] S( int a, int sa, int q, int sq, int r, int sr ) { var s = new int[3]; s[a] = sa; s[q] = sq; s[r] = sr; return s; }
	for ( int a = 0; a < 3; a++ ) { int q = (a + 1) % 3, r = (a + 2) % 3; foreach ( int sa in new[] { -1, 1 } ) { O( V( a, S( a, sa, q, -1, r, -1 ) ), V( a, S( a, sa, q, 1, r, -1 ) ), V( a, S( a, sa, q, 1, r, 1 ) ), V( a, S( a, sa, q, -1, r, 1 ) ) ); foreach ( int sq in new[] { -1, 1 } ) O( V( a, S( a, sa, q, sq, r, -1 ) ), V( a, S( a, sa, q, sq, r, 1 ) ), V( q, S( a, sa, q, sq, r, 1 ) ), V( q, S( a, sa, q, sq, r, -1 ) ) ); } }
	foreach ( int sx in new[] { -1, 1 } ) foreach ( int sy in new[] { -1, 1 } ) foreach ( int sz in new[] { -1, 1 } ) { var s = new[] { sx, sy, sz }; O( V( 0, s ), V( 1, s ), V( 2, s ) ); }
}
// Spoked handwheel about any axis
void Wheel( string m, Vector3 c, Vector3 axis, float rad, float bar = .012f, int spokes = 3 ) { var u = Vector3.Cross( axis, MathF.Abs( axis.z ) > .9f ? Vector3.Forward : Vector3.Up ).Normal; var v = Vector3.Cross( axis, u ).Normal; Vector3 Q( float a, float k ) => c + (u * MathF.Cos( a ) + v * MathF.Sin( a )) * k; for ( int i = 0; i < 18; i++ ) Tube( m, bar, 6, Q( i * MathF.Tau / 18 - .02f, rad ), Q( (i + 1) * MathF.Tau / 18 + .02f, rad ) ); for ( int i = 0; i < spokes; i++ ) Tube( m, bar * .8f, 6, c, Q( i * MathF.Tau / spokes + .5f, rad ) ); Tube( m, bar * 2.2f, 10, c - axis * bar * 2, c + axis * bar * 2 ); }
// Concrete-filled steel tube bollard: flange, domed cap, two black bands
void Bollard( Vector3 at )
{
	In( "Bollards", () => { Tube( MP, .07f, 16, at, at + Vector3.Up * 1.08f ); Loft( MP, Ring( .07f, 16 ).Select( q => at + new Vector3( q.x, q.y, 1.08f ) ).ToArray(), Ring( .035f, 16 ).Select( q => at + new Vector3( q.x, q.y, 1.125f ) ).ToArray() ); Box( MP, at + new Vector3( -.12f, -.12f, 0 ), at + new Vector3( .12f, .12f, .065f ) ); } );
	In( "Bollard bands", () => { foreach ( float z in new[] { .72f, .92f } ) Tube( MP, .072f, 16, at + Vector3.Up * z, at + Vector3.Up * (z + .09f) ); } );
}
// Author a machine around the origin (operator side -Y), then set it down with a heading.
void Machine( Vector3 at, float yaw, Action build ) { var n0 = batch.ToDictionary( q => q.Key, q => q.Value.f.Count ); build(); var rot = Rotation.FromYaw( yaw ); foreach ( var (k, b) in batch ) for ( int i = n0[k]; i < b.f.Count; i++ ) { var f = b.f[i]; b.f[i] = (f.m, f.p.Select( q => at + rot * q ).ToArray(), f.uv); } }
void Slab( string m, float x0, float y0, float x1, float y1, float z, float cell = 12 ) { for ( float x = x0; x < x1 - .01f; x += cell ) for ( float y = y0; y < y1 - .01f; y += cell ) { float X = MathF.Min( x + cell, x1 ), Y = MathF.Min( y + cell, y1 ); Quad( m, new( x, y, z ), new( X, y, z ), new( X, Y, z ), new( x, Y, z ) ); } }
void Flat( string m, Vector3 c, float w, float l, float yaw ) { var r = Rotation.FromYaw( yaw ); Vector3 a = r.Forward * l / 2, b = r.Left * w / 2; Face( m, new[] { c - a - b, c + a - b, c + a + b, c - a + b }, new Vector2[] { new( 0, 1 ), new( 0, 0 ), new( 1, 0 ), new( 1, 1 ) } ); }

// ---- setting out
const float P = 3.2512f; const float X0 = 318, Y0 = -34.26f, F = 36.62f, G = 36.58f, PL = 1.05f, T1 = PL + P, H = PL + 2 * P;
float X1 = X0 + 20 * P, Y1 = Y0 + 9 * P, YC = Y0 + 4.5f * P, SPAN = 4.5f * P; const float PITCH = .105f;
float RoofZ( float y ) => F + H + .06f + (SPAN - MathF.Abs( y - YC )) * PITCH;
var south = new Vector3( X0, Y0, F ); var walls = new[] {   // origin at the left end seen with x or y increasing, along, outward, yaw, lower panels, upper windows
	(o: new Vector3( X0, Y0, F ), a: new Vector3( 1, 0, 0 ), n: new Vector3( 0, -1, 0 ), yaw: -90f, low: "ooodsswppwdpOOOOwppp", up: "pwpwpwpppppwpppppwpp"),
	(o: new Vector3( X0, Y1, F ), a: new Vector3( 1, 0, 0 ), n: new Vector3( 0, 1, 0 ), yaw: 90f, low: "pppppdwwppwpwpsspdpp", up: "ppwpwpwpwpwpwpwpwpwp"),
	(o: new Vector3( X0, Y0, F ), a: new Vector3( 0, 1, 0 ), n: new Vector3( -1, 0, 0 ), yaw: 180f, low: "qqpwdpwpp", up: "ppwpppwpp"),
	(o: new Vector3( X1, Y0, F ), a: new Vector3( 0, 1, 0 ), n: new Vector3( 1, 0, 0 ), yaw: 0f, low: "ppwssspdp", up: "pwppppwpp") };
Vector3 At( int w, float s, float d, float z ) => walls[w].o + walls[w].a * s + walls[w].n * d + Vector3.Up * z;
void WBox( string m, int w, float s0, float s1, float d0, float d1, float z0, float z1 ) { var a = At( w, s0, d0, z0 ); var b = At( w, s1, d1, z1 ); Box( m, Vector3.Min( a, b ), Vector3.Max( a, b ) ); }
// Blockwork keeps whole courses: the texture's clean 10-course band repeats up the wall.
void BlockBox( Vector3 lo, Vector3 hi, float baseZ )
{
	for ( float z = lo.z; z < hi.z - .001f; )
	{
		float cyc = MathF.Floor( (z - baseZ) / 2.032f + .0005f ), top = MathF.Min( hi.z, baseZ + (cyc + 1) * 2.032f ), z0 = z;
		void S( float ax, float ay, float bx, float by ) { float u0 = (ax + ay) / P, u1 = (bx + by) / P; Vector2 T( float u, float q ) => new( u, .97f - (q - baseZ - cyc * 2.032f) / P ); Face( CMU, new Vector3[] { new( ax, ay, z0 ), new( bx, by, z0 ), new( bx, by, top ), new( ax, ay, top ) }, new[] { T( u0, z0 ), T( u1, z0 ), T( u1, top ), T( u0, top ) } ); }
		S( lo.x, lo.y, hi.x, lo.y ); S( hi.x, hi.y, lo.x, hi.y ); S( lo.x, hi.y, lo.x, lo.y ); S( hi.x, lo.y, hi.x, hi.y ); z = top;
	}
	Quad( ROUGH, new( lo.x, lo.y, hi.z ), new( hi.x, lo.y, hi.z ), new( hi.x, hi.y, hi.z ), new( lo.x, hi.y, hi.z ) ); Quad( ROUGH, new( lo.x, hi.y, lo.z ), new( hi.x, hi.y, lo.z ), new( hi.x, lo.y, lo.z ), new( lo.x, lo.y, lo.z ) );
}
void WBlock( int w, float s0, float s1, float d0, float d1, float z0, float z1 ) { var a = At( w, s0, d0, z0 ); var b = At( w, s1, d1, z1 ); BlockBox( Vector3.Min( a, b ), Vector3.Max( a, b ), F ); }
// Glazed steel window in a cladding panel opening (1.42 x 1.93 m)
void Window( Vector3 at, float yaw )
{
	Put( "windowframe_metal_a", at, yaw, gShell, 1, null, true, C( .30f, .33f, .36f ) );
	var r = Rotation.FromYaw( yaw ); Vector3 L( float d, float y, float z ) => at + r.Forward * d + r.Left * y + Vector3.Up * z;
	In( "Glazing", () => { foreach ( int s in new[] { 1, -1 } ) { var q = new[] { L( .012f * s, -.68f, .95f ), L( .012f * s, .68f, .95f ), L( .012f * s, .68f, 2.80f ), L( .012f * s, -.68f, 2.80f ) }; var uv = new Vector2[] { new( .3f, .6f ), new( .7f, .6f ), new( .7f, .3f ), new( .3f, .3f ) }; Face( GLASS, s > 0 ? q : q.Reverse().ToArray(), uv ); } } );
	In( "Dark trim", () => { Stick( MP, L( 0, 0, .93f ), L( 0, 0, 2.82f ), .045f, .05f ); foreach ( float z in new[] { 1.55f, 2.2f } ) Stick( MP, L( 0, -.69f, z ), L( 0, .69f, z ), .05f, .045f ); Stick( MP, L( .1f, -.8f, .90f ), L( .1f, .8f, .90f ), .16f, .035f ); Stick( MP, L( .08f, -.8f, 2.88f ), L( .08f, .8f, 2.88f ), .12f, .03f ); } );
}
void Text( string s, Vector3 at, float yaw, float metresHigh, Color c, GameObject parent, int weight = 700 )
{
	var go = new GameObject( true, "Sign text" ); go.Parent = parent; go.WorldPosition = at * U; go.WorldRotation = Rotation.FromYaw( yaw + 180 ); var t = go.Components.Create<TextRenderer>();
	t.TextScope = new TextRendering.Scope( s, c, 128, "Roboto", weight ); t.Scale = metresHigh * U / 128f;
}

// ---- wall cladding, plinths, doors, shutters
Color[] tierLow = { C( .24f, .34f, .42f ), C( .26f, .36f, .44f ), C( .23f, .33f, .405f ) }, tierUp = { C( .80f, .82f, .81f ), C( .77f, .79f, .79f ), C( .83f, .84f, .83f ) };
int shutterNo = 1;
for ( int w = 0; w < 4; w++ )
{
	cancellationToken.ThrowIfCancellationRequested(); var W = walls[w]; int n = W.low.Length;
	for ( int i = 0; i < n; i++ )
	{
		float s = (i + .5f) * P, s0 = i * P, s1 = s0 + P; char lo = W.low[i], up = W.up[i];
		Put( up == 'w' ? "corrugated_windowframe_a_128" : "corrugated_wall_a_128", At( w, s, 0, T1 ), W.yaw, gShell, 1, null, true, tierUp[rnd.Next( 3 )] ); if ( up == 'w' ) Window( At( w, s, .02f, T1 ), W.yaw );
		if ( lo is 'p' or 'w' or 'q' ) { Put( lo == 'w' ? "corrugated_windowframe_a_128" : "corrugated_wall_a_128", At( w, s, 0, PL ), W.yaw, gShell, 1, null, true, tierLow[rnd.Next( 3 )] ); if ( lo == 'w' ) Window( At( w, s, .02f, PL ), W.yaw ); In( "Blockwork", () => WBlock( w, s0, s1, -.2f, .13f, -.3f, PL - .03f ) ); In( "Dark trim", () => { WBox( MP, w, s0, s1, 0, .19f, PL - .03f, PL ); WBox( MP, w, s0, s1, .085f, .10f, PL, PL + .09f ); } ); }
		if ( lo == 'd' )
		{   // masonry door bay: 1.42 x 2.84 m structural opening
			float d0 = s - .711f, d1 = s + .711f; const float dh = 2.845f;
			In( "Blockwork", () => { WBlock( w, s0, d0, -.2f, .13f, -.3f, T1 - .04f ); WBlock( w, d1, s1, -.2f, .13f, -.3f, T1 - .04f ); WBlock( w, d0, d1, -.2f, .13f, dh, T1 - .04f ); } );
			In( "Dark trim", () => { WBox( MP, w, s0, s1, -.02f, .19f, T1 - .04f, T1 ); WBox( MP, w, d0 - .15f, d1 + .15f, .10f, .15f, dh, dh + .16f ); WBox( MP, w, d0 - .35f, d1 + .35f, .13f, 1.05f, dh + .34f, dh + .40f ); WBox( MP, w, d0 - .35f, d1 + .35f, .99f, 1.05f, dh + .24f, dh + .40f ); foreach ( float q in new[] { d0 - .3f, d1 + .3f } ) Stick( MP, At( w, q, .13f, dh + .9f ), At( w, q, 1f, dh + .4f ), .035f, .035f ); } );
			Put( DOORFR, At( w, s, .02f, 0 ), W.yaw, gShell, 1, null, true, C( .30f, .33f, .36f ) );
			bool open = (w == 0); var r = Rotation.FromYaw( W.yaw ); var hinge = At( w, s, .02f, .01f ) + r.Left * .59f;
			Put( "metaldoor02a", hinge, W.yaw + (open ? -98 : 0), gShell, 1, null, true, w == 0 ? C( .22f, .38f, .52f ) : C( .55f, .60f, .62f ) );
			In( "Aprons", () => WBox( CONC, w, d0 - .3f, d1 + .3f, .13f, 1.4f, -.3f, -.015f ) );
			Put( WALLLIGHT, At( w, d0 - .45f, .17f, 2.45f ), W.yaw, gShell ); if ( w != 0 ) Put( "fireexitsign", At( w, s, .155f, dh + .08f ), W.yaw, gShell );
			Put( "fire_exit_light", At( w, s, -.32f, dh + .22f ), W.yaw + 90, gShell ); Put( EXT, At( w, d0 - .45f, -.30f, .75f ), W.yaw + 180, gShell );
		}
		if ( (lo == 's' || lo == 'O') && (i == 0 || W.low[i - 1] != lo || (lo == 'O' && i % 2 == 0)) )
		{
			int wide = lo == 'O' ? 2 : W.low.Skip( i ).TakeWhile( c => c == lo ).Count(); float a = s0 + .12f, b = s0 + wide * P - .12f; bool open = lo == 'O';
			In( "Portal frame", () => { foreach ( float q in new[] { a, b } ) WBox( MP, w, q - .11f, q + .11f, -.32f, .05f, -.3f, T1 ); WBox( MP, w, s0, s0 + wide * P, -.30f, .02f, T1 - .16f, T1 + .02f ); } );
			In( "Shutters", () =>
			{
				float bottom = open ? T1 - .42f : .03f, ci = -.02f;
				for ( float z = bottom + .09f; z < T1 - .1f; z += .125f ) { var A = At( w, a + .1f, ci, z ); var B = At( w, b - .1f, ci, z ); var o = W.n; float t = MathF.Min( z + .125f, T1 );
					void Slat( Vector3 dir, float sg ) { Vector3 q0 = dir * .020f, q1 = dir * .036f; var up1 = Vector3.Up; Vector3[] L0 = { A + q0, A + q1 + up1 * .03f, A + q1 + up1 * .095f, A + q0 + up1 * .125f }, L1 = { B + q0, B + q1 + up1 * .03f, B + q1 + up1 * .095f, B + q0 + up1 * .125f }; for ( int k = 0; k < 3; k++ ) { var f = new[] { L0[k], L1[k], L1[k + 1], L0[k + 1] }; if ( Vector3.Dot( Vector3.Cross( f[1] - f[0], f[2] - f[0] ), dir ) < 0 ) Array.Reverse( f ); Face( MP, f ); } }
					Slat( o, 1 ); Slat( -o, -1 ); }
				foreach ( float q in new[] { a, b } ) { WBox( MP, w, q - .13f, q + .13f, .05f, .16f, -.02f, T1 + .1f ); }                                   // guides
				var sec = new Vector2[] { new( 0, 0 ), new( .52f, 0 ), new( .52f, .34f ), new( .30f, .62f ), new( 0, .62f ) }; var h0 = At( w, s0 - .12f, .05f, T1 - .06f ); var h1 = At( w, s0 + wide * P + .12f, .05f, T1 - .06f );
				if ( Vector3.Dot( Vector3.Cross( (h1 - h0).Normal, Vector3.Up ), W.n ) < 0 ) (h0, h1) = (h1, h0); Prism( MP, sec, h0, h1, Vector3.Up );   // housing hood
			} );
			In( "Dark trim", () => { WBox( MP, w, a + .1f, b - .1f, -.07f, .06f, open ? T1 - .44f : -.01f, open ? T1 - .33f : .12f ); foreach ( float q in new[] { s0 - .13f, s0 + wide * P + .13f } ) WBox( MP, w, q - .03f, q + .03f, .04f, .60f, T1 - .08f, T1 + .59f ); } );
			In( "Safety yellow", () => { foreach ( float q in new[] { a, b } ) WBox( MP, w, q - .135f, q + .135f, .045f, .167f, .05f, 1.25f ); } );
			foreach ( float q in new[] { a - .55f, b + .55f } ) if ( !(open && ((i == 12 && q > s) || (i == 14 && q < s))) ) Bollard( At( w, q, .95f, -.04f ) );
			if ( open && i == 12 ) Bollard( At( w, s0 + 2 * P, .95f, -.04f ) );
			Text( $"{shutterNo++}", At( w, s0 + wide * P / 2, .585f, T1 + .12f ), W.yaw, .46f, C( .95f, .95f, .93f ), gShell );
			Put( "electricallever", At( w, b + .75f, -.26f, 1.5f ), W.yaw + 180, gShell ); In( "Purlins and girts", () => WBox( MP, w, b + .73f, b + .77f, -.25f, -.21f, 1.7f, T1 ) );
		}
		// girts behind the sheeting, broken at openings
		In( "Purlins and girts", () =>
		{
			void Girt( float z ) => WBox( MP, w, s0, s1, -.20f, -.02f, z - .035f, z + .035f );
			if ( lo is 'p' or 'q' ) Girt( 2.7f ); if ( lo == 'w' ) { Girt( PL + .85f ); Girt( PL + 2.93f ); } if ( lo is not 's' and not 'O' and not 'd' ) Girt( T1 ); if ( up == 'p' ) Girt( T1 + 1.65f ); else { Girt( T1 + .85f ); } Girt( T1 + 2.93f );
			if ( up == 'w' ) foreach ( float q in new[] { s - .75f, s + .75f } ) WBox( MP, w, q - .03f, q + .03f, -.20f, -.02f, T1 + .85f, T1 + 2.93f ); if ( lo == 'w' ) foreach ( float q in new[] { s - .75f, s + .75f } ) WBox( MP, w, q - .03f, q + .03f, -.20f, -.02f, PL + .85f, PL + 2.93f );
		} );
		if ( lo is not 's' and not 'O' ) In( "Dark trim", () => WBox( MP, w, s0, s1, .07f, .115f, T1 - .07f, T1 + .07f ) );   // band between the two colours
	}
	In( "Dark trim", () => { foreach ( float q in new[] { 0, n * P } ) WBox( MP, w, q - .13f, q + .13f, .02f, .135f, PL - .02f, H + .05f ); } );   // corner flashing
}
// blockwork above and beside the projecting office front, closing the shell at the wall line
In( "Blockwork", () => { WBlock( 0, 0, 3 * P, -.2f, .1f, 3.05f, T1 - .04f ); } );
In( "Dark trim", () => WBox( MP, 0, 0, 3 * P, -.02f, .16f, T1 - .04f, T1 ) );
In( "Gable sheeting", () =>
{
	foreach ( float x in new[] { X0, X1 } ) for ( int k = 0; k < 18; k++ )
	{   // sheeted gable triangles, ribs in line with the panels below, visible both sides
		float a = Y0 + k * P / 2, b = a + P / 2, zb = F + H - .02f; int s = x == X0 ? -1 : 1; Vector3 V( float y, float z, float d ) => new( x + s * d, y, z );
		foreach ( int side in new[] { 1, -1 } ) { float d = side > 0 ? .05f : .02f; var q = new[] { V( a, zb, d ), V( b, zb, d ), V( b, RoofZ( b ), d ), V( a, RoofZ( a ), d ) }; if ( s * side < 0 ) Array.Reverse( q ); Face( RIB, q ); }
	}
} );
In( "Dark trim", () => { foreach ( float x in new[] { X0 - .09f, X1 + .09f } ) { Box( MP, new( x - .035f, Y0, F + H - .07f ), new( x + .035f, Y1, F + H + .05f ) ); foreach ( int s in new[] { -1, 1 } ) Stick( MP, new( x, YC + s * (SPAN + .32f), RoofZ( Y0 ) - .10f - .32f * PITCH ), new( x, YC, RoofZ( YC ) - .08f ), .11f, .34f ); } } );

// ---- portal frames
for ( int k = 0; k <= 10; k++ )
{
	float x = X0 + k * 2 * P + (k == 0 ? .36f : k == 10 ? -.36f : 0); float yL = Y0 + .47f, yR = Y1 - .47f; float drop = .43f;
	In( "Portal frame", () =>
	{
		foreach ( int s in new[] { -1, 1 } )
		{
			float y = s < 0 ? yL : yR; float zt = RoofZ( y ) - drop; IBeam( MP, new( x, y, F ), new( x, y, zt + .2f ), Vector3.Left, .53f, .21f, .014f, .022f );
			Box( MP, new( x - .17f, y - .33f, F ), new( x + .17f, y + .33f, F + .025f ) ); foreach ( int bx in new[] { -1, 1 } ) foreach ( int by in new[] { -1, 1 } ) Box( MP, new( x + bx * .13f - .018f, y + by * .29f - .018f, F + .025f ), new( x + bx * .13f + .018f, y + by * .29f + .018f, F + .075f ) );
			IBeam( MP, new( x, y, zt ), new( x, YC, RoofZ( YC ) - drop ), Vector3.Up, .457f, .19f, .012f, .018f );
			// haunch: tapered web with its own bottom flange, end plate and stiffeners
			float yi = y - s * .27f, ye = y - s * 3.3f; Vector3 h0 = new( x, yi, RoofZ( yi ) - drop - .2f ), h1 = new( x, yi, RoofZ( yi ) - drop - .66f ), h2 = new( x, ye, RoofZ( ye ) - drop - .24f ); var tri = new[] { h1, h2, h0 }; if ( Vector3.Cross( tri[1] - tri[0], tri[2] - tri[0] ).x < 0 ) Array.Reverse( tri ); Plate( MP, tri, new Vector3( .014f, 0, 0 ) );
			Stick( MP, h1, h2, .19f, .02f ); Box( MP, new( x - .11f, MathF.Min( yi, yi - s * .03f ), h1.z - .06f ), new( x + .11f, MathF.Max( yi, yi - s * .03f ), h0.z + .46f ) );
			foreach ( float q in new[] { h1.z, h0.z + .3f } ) Box( MP, new( x - .1f, y - .245f, q - .008f ), new( x + .1f, y + .245f, q + .008f ) );
		}
		Box( MP, new( x - .11f, YC - .025f, RoofZ( YC ) - drop - .42f ), new( x + .11f, YC + .025f, RoofZ( YC ) - drop + .22f ) );
	} );
}
In( "Portal frame", () => { foreach ( float x in new[] { X0 + .36f, X1 - .36f } ) foreach ( int j in new[] { 1, 3, 6, 7 } ) { if ( x < 330 && j == 6 ) continue; if ( x > 330 && j == 7 ) continue; float y = Y0 + j * P; IBeam( MP, new( x, y, F ), new( x, y, RoofZ( y ) - .6f ), Vector3.Forward, .25f, .15f ); Box( MP, new( x - .17f, y - .12f, F ), new( x + .17f, y + .12f, F + .02f ) ); } } );
In( "Purlins and girts", () =>
{
	for ( int s = -1; s <= 1; s += 2 ) for ( int j = 0; j < 10; j++ )
	{   // cold-rolled purlins with sag rods
		float y = YC + s * (.35f + j * 1.55f); float z = RoofZ( y ) - .11f; Extrude( MP, new Vector2[] { new( -.035f, -.09f ), new( .035f, -.09f ), new( .035f, -.08f ), new( -.028f, -.08f ), new( -.028f, .08f ), new( .035f, .08f ), new( .035f, .09f ), new( -.035f, .09f ) }, new( X0 + .1f, y, z ), new( X1 - .1f, y, z ), Vector3.Up );
	}
	for ( int k = 0; k < 10; k++ ) for ( int s = -1; s <= 1; s += 2 ) { float x = X0 + (k * 2 + 1) * P; Stick( MP, new( x, YC + s * .35f, RoofZ( YC ) - .16f ), new( x, YC + s * 14.2f, RoofZ( YC + 14.2f ) - .12f ), .016f, .016f ); }
	// cross-bracing: roof plane and walls in the end bays, bay 6 of the north wall
	void X( Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { Stick( MP, a, c, .07f, .07f ); Stick( MP, b, d, .07f, .012f ); }
	foreach ( int k in new[] { 0, 9 } )
	{
		float a = X0 + k * 2 * P + (k == 0 ? .45f : .1f), b = X0 + (k + 1) * 2 * P - (k == 9 ? .45f : .1f);
		for ( int q = 0; q < 4; q++ ) { float ya = Y0 + .8f + q * 6.9f, yb = ya + 6.9f; X( new( a, ya, RoofZ( ya ) - .45f ), new( b, ya, RoofZ( ya ) - .47f ), new( b, yb, RoofZ( yb ) - .45f ), new( a, yb, RoofZ( yb ) - .47f ) ); }
		X( new( a, Y1 - .47f, F + .2f ), new( b, Y1 - .47f, F + .2f ), new( b, Y1 - .45f, F + 6.6f ), new( a, Y1 - .45f, F + 6.6f ) ); X( new( a, Y0 + .47f, F + (k == 0 ? T1 + .1f : .2f) ), new( b, Y0 + .47f, F + (k == 0 ? T1 + .1f : .2f) ), new( b, Y0 + .45f, F + 6.6f ), new( a, Y0 + .45f, F + 6.6f ) );
	}
} );

// ---- roof: real trapezoidal sheet, rooflights, ridge vent, cowls
float ribPitch = (X1 - X0 + .3f) / 196; float eaveOut = SPAN + .30f;
bool Light( float x ) { float q = (x - X0) / P; int b = (int)MathF.Floor( q ); return b % 4 == 2 && q - b > .3f && q - b < .72f; }
for ( int s = -1; s <= 1; s += 2 ) for ( int i = 0; i < 196; i++ )
{
	float x = X0 - .15f + i * ribPitch; float[] px = { 0, .20f, .235f, .29f, ribPitch }, pz = { 0, 0, .035f, .035f, 0 }; float ye = YC + s * eaveOut, yr = YC + s * .02f; float ze = RoofZ( Y0 ) - .30f * PITCH, zr = RoofZ( YC ); bool lit = Light( x + .1f );
	for ( int q = 0; q < 4; q++ )
	{
		var a = new Vector3( x + px[q], ye, ze + pz[q] ); var b = new Vector3( x + px[q + 1], ye, ze + pz[q + 1] ); var c = new Vector3( b.x, yr, zr + pz[q + 1] ); var d = new Vector3( a.x, yr, zr + pz[q] ); var f = new[] { a, b, c, d }; if ( s > 0 ) Array.Reverse( f );
		In( "Roof sheeting", () => Face( MP, f ) ); var g = f.Reverse().Select( v => v - Vector3.Up * .012f ).ToArray(); In( "Roof liner", () => Face( MP, g ) );
	}
	if ( !lit || Light( x - ribPitch + .1f ) ) continue;
	int run = 1; while ( Light( x + run * ribPitch + .1f ) ) run++; float x0 = x, x1 = x + run * ribPitch, yA = YC + s * 12.6f, yB = YC + s * 2.2f; Vector3 V( float X, float y, float up ) => new( X, y, RoofZ( y ) + up );
	In( "Rooflights", () => { var f = new[] { V( x0, yA, .07f ), V( x1, yA, .07f ), V( x1, yB, .07f ), V( x0, yB, .07f ) }; if ( s > 0 ) Array.Reverse( f ); Face( GRP, f ); } );
	In( "Dark trim", () => { Stick( MP, V( x0, yA, .05f ), V( x0, yB, .05f ), .06f, .07f ); Stick( MP, V( x1, yA, .05f ), V( x1, yB, .05f ), .06f, .07f ); Stick( MP, V( x0, yA, .05f ), V( x1, yA, .05f ), .07f, .06f ); Stick( MP, V( x0, yB, .05f ), V( x1, yB, .05f ), .07f, .06f ); } );
	In( "Glow", () => { var f = new[] { V( x0, yA, -.03f ), V( x1, yA, -.03f ), V( x1, yB, -.03f ), V( x0, yB, -.03f ) }; if ( s < 0 ) Array.Reverse( f ); Face( GLOW, f ); } );
}
In( "Dark trim", () =>
{
	float zr = RoofZ( YC ); foreach ( int s in new[] { -1, 1 } ) Stick( MP, new( X0 - .15f, YC + s * .17f, zr + .02f ), new( X1 + .15f, YC + s * .17f, zr + .02f ), .36f, .05f );   // ridge capping
	for ( int k = 1; k < 9; k += 2 )
	{   // four louvred ridge ventilators
		float a = X0 + k * 2 * P + 1, b = a + 2 * P + 3.6f; foreach ( int s in new[] { -1, 1 } ) { for ( int q = 0; q < 4; q++ ) Stick( MP, new( a, YC + s * (.52f + q % 2 * .02f), zr + .08f + q * .11f ), new( b, YC + s * .5f, zr + .08f + q * .11f ), .03f, .07f ); foreach ( float x in new[] { a, (a + b) / 2, b } ) Stick( MP, new( x, YC + s * .5f, zr - .05f ), new( x, YC + s * .5f, zr + .5f ), .08f, .08f ); }
		Prism( MP, new Vector2[] { new( -.78f, .44f ), new( .78f, .44f ), new( .78f, .50f ), new( 0, .66f ), new( -.78f, .50f ) }, new( a - .15f, YC, zr ), new( b + .15f, YC, zr ), Vector3.Up ); foreach ( float x in new[] { a, b } ) Box( MP, new( x - .02f, YC - .5f, zr - .05f ), new( x + .02f, YC + .5f, zr + .46f ) ); Box( MP, new( a, YC - .4f, zr + .02f ), new( b, YC + .4f, zr + .06f ) );
	}
	foreach ( int s in new[] { -1, 1 } ) Box( MP, new( X0 - .1f, s < 0 ? Y0 - .13f : Y1 + .09f, F + H - .12f ), new( X1 + .1f, s < 0 ? Y0 - .09f : Y1 + .13f, F + H + .02f ) );   // eaves closure
} );
foreach ( var (x, y) in new[] { (326f, -27f), (334f, -13f), (339.5f, -27f), (352f, -11f), (365f, -28f), (377f, -12f) } ) Put( COWL, new( x, y, RoofZ( y ) - .02f ), 0, gShell, 1.5f ); Put( FLUE, new( 341.6f, -8.5f, RoofZ( -8.5f ) - .04f ), 0, gShell, 1.4f );

In( "Roof liner", () => Quad( MP, new( X0, YC - .3f, RoofZ( YC ) - .035f ), new( X0, YC + .3f, RoofZ( YC ) - .035f ), new( X1, YC + .3f, RoofZ( YC ) - .035f ), new( X1, YC - .3f, RoofZ( YC ) - .035f ) ) );
// ---- gutters, downpipes, hoppers
In( "Rainwater", () =>
{
	foreach ( int s in new[] { -1, 1 } )
	{
		float y = YC + s * (SPAN + .36f), z = RoofZ( Y0 ) - .12f; var sec = new Vector2[] { new( -.12f, -.09f ), new( .12f, -.09f ), new( .12f, .08f ), new( .10f, .08f ), new( .10f, -.07f ), new( -.10f, -.07f ), new( -.10f, .08f ), new( -.12f, .08f ) }; Extrude( MP, sec, new( X0 - .2f, y, z ), new( X1 + .2f, y, z ), Vector3.Up ); foreach ( float x in new[] { X0 - .2f, X1 + .2f } ) Box( MP, new( x - .01f, y - .12f, z - .09f ), new( x + .01f, y + .12f, z + .08f ) );
		foreach ( float at in s < 0 ? new[] { 4 * P - .5f, 12 * P - .55f, 16 * P + .55f, 20 * P - .5f } : new[] { .5f, 4 * P - .5f, 8 * P - .5f, 12 * P - .5f, 16 * P + .55f, 20 * P - .5f } )
		{
			float x = X0 + at, wy = s < 0 ? Y0 - .22f : Y1 + .22f; Box( MP, new( x - .16f, MathF.Min( wy - s * .06f, wy + s * .16f ), z - .42f ), new( x + .16f, MathF.Max( wy - s * .06f, wy + s * .16f ), z - .09f ) );
			Tube( MP, .055f, 10, new( x, wy, z - .4f ), new( x, wy, F + .28f ), new( x, wy + s * .22f, F + .1f ) ); foreach ( float q in new[] { 1.3f, 3.2f, 5.2f, 6.8f } ) Box( MP, new( x - .09f, wy - .075f, F + q ), new( x + .09f, wy + .075f, F + q + .04f ) );
		}
	}
} );

// ---- canopy over the open vehicle doors
In( "Portal frame", () => { for ( int k = 0; k <= 4; k++ ) { float s = 12 * P + k * P; var a = At( 0, s, .1f, T1 + .85f ); var b = At( 0, s, 2.7f, T1 + .70f ); IBeam( MP, a, b, Vector3.Up, .2f, .1f, .008f, .012f ); Stick( MP, At( 0, s, .1f, T1 + 2.1f ), At( 0, s, 2.2f, T1 + .85f ), .045f, .045f ); WBox( MP, 0, s - .1f, s + .1f, .08f, .11f, T1 + .7f, T1 + 2.25f ); } foreach ( float d in new[] { .7f, 1.6f, 2.6f } ) WBox( MP, 0, 12 * P - .1f, 16 * P + .1f, d - .04f, d + .04f, T1 + .86f, T1 + .94f ); } );
In( "Roof sheeting", () => { for ( int i = 0; i < 40; i++ ) { float s = 12 * P - .2f + i * .335f; float[] ps = { 0, .2f, .235f, .29f, .335f }, pz = { 0, 0, .03f, .03f, 0 }; for ( int q = 0; q < 4; q++ ) { var f = new[] { At( 0, s + ps[q], 2.9f, T1 + .84f + pz[q] ), At( 0, s + ps[q + 1], 2.9f, T1 + .84f + pz[q + 1] ), At( 0, s + ps[q + 1], .08f, T1 + 1.02f + pz[q + 1] ), At( 0, s + ps[q], .08f, T1 + 1.02f + pz[q] ) }; Face( MP, f ); Face( MP, f.Reverse().Select( v => v - Vector3.Up * .012f ).ToArray() ); } } } );
In( "Dark trim", () => WBox( MP, 0, 12 * P - .25f, 16 * P + .25f, 2.88f, 2.95f, T1 + .70f, T1 + .92f ) );

// ---- floor
In( "Floor slab", () => { Slab( FLOOR, X0 - .02f, Y0 - .13f, X1 + .13f, Y1 + .13f, F, 8.2f ); } );
In( "Joints", () => { for ( int k = 1; k < 20; k++ ) if ( k % 2 == 0 ) Slab( MP, X0 + k * P - .006f, Y0 + .1f, X0 + k * P + .006f, Y1 - .1f, F + .003f, 40 ); for ( int j = 1; j < 5; j++ ) Slab( MP, X0 + .2f, Y0 + j * 5.85f - .006f, X1 - .2f, Y0 + j * 5.85f + .006f, F + .003f, 70 ); } );
float XP = X0 + 8 * P;   // partition line between shop and hall
In( "Blockwork", () =>
{
	foreach ( var (a, b) in new[] { (Y0 + .85f, -23f), (-17f, Y1 - .85f) } ) { BlockBox( new( XP - .1f, a, F ), new( XP + .1f, b, F + 2.84f ), F ); }
	foreach ( float y in new[] { -23f, -17f } ) BlockBox( new( XP - .2f, y - .2f, F ), new( XP + .2f, y + .2f, F + 2.84f ), F );
} );
In( "Dark trim", () => { foreach ( var (a, b) in new[] { (Y0 + .85f, -22.8f), (-17.2f, Y1 - .85f) } ) Box( MP, new( XP - .14f, a, F + 2.84f ), new( XP + .14f, b, F + 2.90f ) ); } );
In( "Safety yellow", () => { foreach ( float y in new[] { -23.0f, -17.0f } ) Box( MP, new( XP - .21f, y - .21f, F + .02f ), new( XP + .21f, y + .21f, F + 1.2f ) ); } );
In( "Floor marks", () =>
{
	void L( float ax, float ay, float bx, float by ) => Slab( MP, MathF.Min( ax, bx ) - .05f, MathF.Min( ay, by ) - .05f, MathF.Max( ax, bx ) + .05f, MathF.Max( ay, by ) + .05f, F + .012f, 30 );
	L( 328.2f, -23.2f, XP - 2.2f, -23.2f ); L( 320, -17.4f, XP - .3f, -17.4f ); L( 333.6f, -33f, 333.6f, -23.2f ); L( XP + .9f, -33.2f, XP + .9f, -6 ); L( XP + .9f, -6, X1 - 1, -6 ); L( X1 - 1, -33.2f, X1 - 1, -6 );
} );

// ---- interior lights
for ( int k = 0; k < 10; k++ ) foreach ( float dy in new[] { -7.2f, 7.2f } )
{
	float x = X0 + (k * 2 + 1) * P, y = YC + dy, z = RoofZ( y ) - .22f; Put( HIBAY, new( x, y, z ), 0, k < 4 ? gShop : gHall, 1, null, false ); In( "Glow", () => Face( GLOW, Ring( .24f, 14 ).Select( q => new Vector3( x + q.x, y - q.y, z - .93f ) ).ToArray() ) );
	if ( k % 2 == 0 || k == 9 ) Lamp( new( x, y, F + 6.2f ), 15, new Color( 1f, .95f, .86f ) * 2.6f, k < 4 ? gShop : gHall );
}

// ---- office: projecting masonry front, plastered inside
float OX0 = X0 + .02f, OX1 = X0 + 3 * P, OY0 = Y0 - 2.3f, OY1 = -28.6f; const float CH = 2.72f;
var fr = new List<(float a, float b, float z0, float z1)> { (1.0f, 2.9f, .95f, 2.35f), (3.7f, 5.6f, .95f, 2.35f), (7.35f, 8.77f, 0, 2.845f) };   // front openings along x
In( "Office front", () =>
{
	void Run( float a, float b, float z0, float z1 ) => BlockBox( new( OX0 + a, OY0, F + z0 ), new( OX0 + b, OY0 + .2f, F + z1 ), F );
	float L = OX1 - OX0, at = 0; foreach ( var o in fr ) { Run( at, o.a, -.3f, 3.45f ); if ( o.z0 > 0 ) Run( o.a, o.b, -.3f, o.z0 ); Run( o.a, o.b, o.z1, 3.45f ); at = o.b; } Run( at, L, -.3f, 3.45f );
	BlockBox( new( OX0, OY0 + .2f, F - .3f ), new( OX0 + .2f, Y0 - .1f, F + 3.45f ), F ); BlockBox( new( OX1 - .2f, OY0 + .2f, F - .3f ), new( OX1, Y0 - .1f, F + 3.45f ), F );
} );
In( "Dark trim", () =>
{
	Box( MP, new( OX0 - .08f, OY0 - .08f, F + 3.45f ), new( OX1 + .08f, OY0 + .28f, F + 3.55f ) ); foreach ( float x in new[] { OX0 - .08f, OX1 - .28f } ) Box( MP, new( x, OY0 + .28f, F + 3.45f ), new( x + .36f, Y0 - .1f, F + 3.55f ) );
	foreach ( var o in fr.Take( 2 ) )
	{
		float a = OX0 + o.a, b = OX0 + o.b, z0 = F + o.z0, z1 = F + o.z1, y = OY0 + .09f; Box( MP, new( a - .06f, OY0 - .09f, z0 - .06f ), new( b + .06f, OY0 + .2f, z0 ) ); foreach ( float x in new[] { a + .03f, (a + b) / 2, b - .03f } ) Stick( MP, new( x, y, z0 ), new( x, y, z1 ), .06f, .06f ); foreach ( float z in new[] { z0 + .03f, z1 - .42f, z1 - .03f } ) Stick( MP, new( a, y, z ), new( b, y, z ), .06f, .055f );
		In( "Glazing", () => { var q = new Vector3[] { new( a, y, z0 ), new( b, y, z0 ), new( b, y, z1 ), new( a, y, z1 ) }; var uv = new Vector2[] { new( .3f, .6f ), new( .7f, .6f ), new( .7f, .3f ), new( .3f, .3f ) }; Face( GLASS, q, uv ); Face( GLASS, q.Reverse().Select( v => v + new Vector3( 0, .012f, 0 ) ).ToArray(), uv ); } );
		for ( int k = 1; k < 9; k++ ) Tube( MP, .009f, 6, new( a + (b - a) * k / 9, OY0 + .02f, z0 ), new( a + (b - a) * k / 9, OY0 + .02f, z1 ) );   // security bars
	}
	float dx = OX0 + 8.06f; Box( MP, new( dx - 1.2f, OY0 - 1.15f, F + 3.02f ), new( dx + 1.2f, OY0, F + 3.09f ) ); Box( MP, new( dx - 1.2f, OY0 - 1.2f, F + 2.93f ), new( dx + 1.2f, OY0 - 1.13f, F + 3.12f ) );
	Slab( MP, OX0 + .2f, OY0 + .2f, OX1 - .2f, Y0 - .1f, F + 3.15f );
} );
{
	float dx = OX0 + 8.06f; Put( DOORFR, new( dx, OY0 + .08f, F ), -90, gShell, 1, null, true, C( .30f, .33f, .36f ) ); Put( "metaldoor03a", new( dx + .59f, OY0 + .08f, F + .01f ), -90 - 100, gShell, 1, null, true, C( .22f, .38f, .52f ) );
	In( "Aprons", () => Box( CONC, new( dx - 1.2f, OY0 - 1.7f, F - .3f ), new( dx + 1.2f, OY0, F - .015f ) ) ); In( "Black rubber", () => Box( MP, new( dx - .55f, OY0 - .9f, F - .015f ), new( dx + .55f, OY0 - .15f, F ) ) );
	Put( WALLLIGHT, new( dx - 1.05f, OY0 - .06f, F + 2.45f ), -90, gShell ); Text( "SITE OFFICE", new( OX0 + 3.3f, OY0 - .03f, F + 2.98f ), -90, .34f, C( .12f, .18f, .24f ), gShell );
}
// interior linings
float ix0 = OX0 + .27f, ix1 = OX1 - .22f, iy0 = OY0 + .24f, iy1 = OY1 - .1f;
In( "Office finishes", () => { In( "Office carpet", () => Slab( CONC, ix0, iy0, ix1, iy1, F + .012f, 6 ) ); for ( float x = ix0; x < ix1; x += 4 ) Quad( CEIL, new( x, iy1, F + CH ), new( MathF.Min( x + 4, ix1 ), iy1, F + CH ), new( MathF.Min( x + 4, ix1 ), iy0, F + CH ), new( x, iy0, F + CH ) ); } );
In( "Plaster", () =>
{
	// each lining box is pierced where its wall is; plaster uses a mid-band of its texture so no edge stains repeat
	void PB( Vector3 lo, Vector3 hi ) { int at = faces.Count; Box( PLASTER, lo, hi ); for ( int i = at; i < faces.Count; i++ ) { var f = faces[i]; faces[i] = (f.m, f.p, f.p.Select( v => new Vector2( (v.x + v.y) / 4f, .70f - (v.z - F) / 6f ) ).ToArray()); } }
	float at = ix0 - OX0; foreach ( var o in fr ) { PB( new( OX0 + at, iy0 - .04f, F ), new( OX0 + o.a, iy0, F + CH ) ); if ( o.z0 > 0 ) PB( new( OX0 + o.a, iy0 - .04f, F ), new( OX0 + o.b, iy0, F + o.z0 ) ); if ( o.z1 < CH ) PB( new( OX0 + o.a, iy0 - .04f, F + o.z1 ), new( OX0 + o.b, iy0, F + CH ) ); at = o.b; } PB( new( OX0 + at, iy0 - .04f, F ), new( ix1, iy0, F + CH ) );
	PB( new( ix0 - .06f, iy0, F ), new( ix0, OY1 + .1f, F + 3.0f ) );                                                  // west lining
	PB( new( ix1, iy0, F ), new( ix1 + .02f, Y0 - .1f, F + CH ) ); PB( new( ix1, Y0 - .1f, F ), new( ix1 + .2f, OY1 + .1f, F + 3.0f ) );  // east wall, inside the shop from the shell line on
	PB( new( X0 + 2 * P - .2f, Y0 + .12f, F ), new( X0 + 2 * P + .2f, Y0 + .84f, F + CH ) );
	float dn = ix1 - 1.5f, wa = ix0 + 2.2f, wb = ix0 + 5.2f; PB( new( ix0, OY1 - .1f, F ), new( wa, OY1 + .1f, F + 3 ) ); PB( new( wa, OY1 - .1f, F ), new( wb, OY1 + .1f, F + 1 ) ); PB( new( wa, OY1 - .1f, F + 2.3f ), new( wb, OY1 + .1f, F + 3 ) ); PB( new( wb, OY1 - .1f, F ), new( dn - .711f, OY1 + .1f, F + 3 ) ); PB( new( dn - .711f, OY1 - .1f, F + 2.845f ), new( dn + .711f, OY1 + .1f, F + 3 ) ); PB( new( dn + .711f, OY1 - .1f, F ), new( ix1, OY1 + .1f, F + 3 ) );
	Put( DOORFR, new( dn, OY1, F ), 90, gShop, 1, null, true, C( .36f, .40f, .43f ) ); Put( "metaldoor03a", new( dn - .59f, OY1, F + .01f ), 90 - 95, gShop, 1, null, true, C( .62f, .66f, .68f ) );
	In( "Glazing", () => { var q = new Vector3[] { new( wb, OY1, F + 1 ), new( wa, OY1, F + 1 ), new( wa, OY1, F + 2.3f ), new( wb, OY1, F + 2.3f ) }; var uv = new Vector2[] { new( .3f, .6f ), new( .7f, .6f ), new( .7f, .3f ), new( .3f, .3f ) }; Face( GLASS, q, uv ); Face( GLASS, q.Reverse().ToArray(), uv ); } );
	In( "Office skirting", () => { foreach ( float x in new[] { wa + .025f, (wa + wb) / 2, wb - .025f } ) Stick( MP, new( x, OY1, F + 1 ), new( x, OY1, F + 2.3f ), .05f, .22f ); foreach ( float z in new[] { 1.02f, 2.28f } ) Stick( MP, new( wa, OY1, F + z ), new( wb, OY1, F + z ), .24f, .05f ); foreach ( var (a, b) in new[] { (ix0, dn - .72f), (dn + .72f, ix1) } ) { Box( MP, new( a, OY1 - .12f, F ), new( b, OY1 - .1f, F + .12f ) ); Box( MP, new( a, OY1 + .1f, F ), new( b, OY1 + .12f, F + .12f ) ); } Box( MP, new( ix0, iy0, F ), new( ix0 + .02f, iy1, F + .12f ) ); Box( MP, new( ix1 - .02f, iy0, F ), new( ix1, iy1, F + .12f ) ); Box( MP, new( ix0, iy0, F ), new( OX0 + 7.34f, iy0 + .02f, F + .12f ) ); } );
} );
In( "Office finishes", () => { Box( WOOD, new( ix0 - .06f, Y0 + .1f, F + 3.0f ), new( ix1 + .2f, OY1 + .1f, F + 3.06f ) ); } );
{
	float z = F + .015f; foreach ( float y in new[] { -34.6f, -31.2f } ) foreach ( float x in new[] { 320.8f, 324.8f } ) Put( STRIP, new( x, y, F + CH - .005f ), 0, gShop, 1, Rotation.From( 0, 0, 180 ), false ); Lamp( new( 322.8f, -32.8f, F + 2.3f ), 7, new Color( 1f, .96f, .88f ) * 1.1f, gShop );
	Put( "office_desk", new( 320.4f, iy0 + .75f, z ), 90, gShop ); Put( CHAIR, new( 320.5f, iy0 + 1.75f, z ), -70, gShop ); Put( MON, new( 320.1f, iy0 + .55f, z + .78f ), 80, gShop ); Put( KEYB, new( 320.2f, iy0 + 1.0f, z + .79f ), 90, gShop ); Put( PC, new( 321.0f, iy0 + .5f, z ), 90, gShop ); Put( DLAMP, new( 319.5f, iy0 + .45f, z + .78f ), 40, gShop );
	Put( "office_desk", new( 323.7f, iy0 + .75f, z ), 90, gShop ); Put( CHAIR, new( 323.5f, iy0 + 1.8f, z ), -110, gShop ); Put( MON, new( 323.3f, iy0 + .55f, z + .78f ), 95, gShop ); Put( KEYB, new( 323.4f, iy0 + 1.0f, z + .79f ), 92, gShop );
	Put( "cabinet_a3", new( ix0 + .25f, -32.6f, z ), 0, gShop, 1, null, true, C( .75f, .77f, .78f ) ); Put( LOCK2, new( ix1 - .3f, -31.4f, z ), 180, gShop ); Put( LOCK1, new( ix1 - .3f, -33.0f, z ), 180, gShop ); Put( RAD, new( 322.0f, iy0 + .08f, z + .06f ), 90, gShop );
	Put( CLOCK, new( ix0 + .01f, -34.6f, F + 2.15f ), 0, gShop, .22f ); Put( "warehousenoticesign", new( ix0 + .01f, -30.3f, F + 1.65f ), 0, gShop ); Put( "signagenosmoking01", new( ix1 - .01f, -34.6f, F + 1.7f ), 180, gShop ); Put( "modern_shelving_a6", new( ix0 + .02f, -31.6f, z ), 0, gShop ); Put( CART2, new( ix0 + .25f, -31.1f, z + 1.22f + .19f ), 85, gShop, .75f ); foreach ( float x in new[] { 319.4f, 320.4f } ) Put( MCHAIR, new( x, OY1 - .6f, z ), -90, gShop ); Put( "water_drum_01", new( 321.6f, OY1 - .45f, z ), 0, gShop, .75f ); Put( CART2, new( ix0 + .3f, -32.6f, z + 1.02f ), 90, gShop, .8f );
	foreach ( var (x, y, id) in new[] { (320.0f, -31f, CART1), (321.3f, -30.6f, CART2), (323f, -31.4f, CRATE2), (325.4f, -30.4f, CART1) } ) Put( id, new( x, y, F + 3.06f + (id == CART1 ? .30f : id == CART2 ? .25f : .01f) ), R( -12, 12 ), gShop );
	foreach ( float x in new[] { ix0, ix0 + 3.1f, ix0 + 6.2f, ix1 + .14f } ) In( "Safety yellow", () => Stick( MP, new( x, OY1 + .04f, F + 3.06f ), new( x, OY1 + .04f, F + 4.1f ), .045f, .045f ) ); In( "Safety yellow", () => { foreach ( float h in new[] { 3.6f, 4.1f } ) { Stick( MP, new( ix0, OY1 + .04f, F + h ), new( ix1 + .14f, OY1 + .04f, F + h ), .045f, .045f ); Stick( MP, new( ix1 + .14f, OY1 + .04f, F + h ), new( ix1 + .14f, Y0 + .8f, F + h ), .045f, .045f ); } } );
}

// ---- overhead travelling crane in the shop
In( "Portal frame", () => { foreach ( float y in new[] { Y0 + 1.15f, Y1 - 1.15f } ) { IBeam( MP, new( X0 + .5f, y, F + 5.0f ), new( XP - .2f, y, F + 5.0f ), Vector3.Up, .36f, .17f ); for ( int k = 0; k <= 4; k++ ) { float x = X0 + k * 2 * P + (k == 0 ? .36f : 0); int s = y < YC ? -1 : 1; float yc = y + s * .42f; Box( MP, new( x - .09f, MathF.Min( yc, y - s * .1f ), F + 4.62f ), new( x + .09f, MathF.Max( yc, y - s * .1f ), F + 4.82f ) ); } } } );
In( "Safety yellow", () =>
{
	float x = 337.4f; foreach ( float dx in new[] { -.55f, .55f } ) Box( MP, new( x + dx - .13f, Y0 + 1.0f, F + 5.38f ), new( x + dx + .13f, Y1 - 1.0f, F + 5.93f ) ); foreach ( float y in new[] { Y0 + 1.15f, Y1 - 1.15f } ) Box( MP, new( x - 1.3f, y - .13f, F + 5.20f ), new( x + 1.3f, y + .13f, F + 5.45f ) );
	Box( MP, new( x - .75f, -20.9f, F + 5.93f ), new( x + .75f, -19.7f, F + 6.08f ) );
} );
In( "Machine grey", () => { float x = 337.4f; Tube( MP, .2f, 14, new( x - .5f, -20.3f, F + 6.28f ), new( x + .5f, -20.3f, F + 6.28f ) ); Box( MP, new( x + .5f, -20.55f, F + 6.05f ), new( x + .78f, -20.05f, F + 6.5f ) ); foreach ( float d in new[] { -.08f, .08f } ) Tube( MP, .009f, 6, new( x + d, -20.3f, F + 6.1f ), new( x + d, -20.3f, F + 3.3f ) ); Box( MP, new( x - .16f, -20.42f, F + 2.95f ), new( x + .16f, -20.18f, F + 3.3f ) ); Tube( MP, .03f, 8, new( x, -20.3f, F + 2.95f ), new( x, -20.3f, F + 2.8f ), new( x + .1f, -20.3f, F + 2.68f ), new( x, -20.3f, F + 2.6f ), new( x - .1f, -20.3f, F + 2.7f ) ); } );
Text( "SWL 5 T", new( 337.4f - .69f, -14f, F + 5.65f ), 180, .32f, C( .06f, .06f, .06f ), gShop );

// ---- pallet racking on the north wall of the shop
In( "Racking blue", () => { for ( int k = 0; k <= 4; k++ ) { float x = 319.6f + k * 2.75f; foreach ( float y in new[] { -7.25f, -6.2f } ) { Box( MP, new( x - .045f, y - .04f, F ), new( x + .045f, y + .04f, F + 4.3f ) ); Box( MP, new( x - .08f, y - .08f, F ), new( x + .08f, y + .08f, F + .012f ) ); } for ( int q = 0; q < 6; q++ ) Stick( MP, new( x, q % 2 == 0 ? -7.25f : -6.2f, F + .25f + q * .65f ), new( x, q % 2 == 0 ? -6.2f : -7.25f, F + .9f + q * .65f ), .03f, .03f ); } } );
In( "Racking orange", () => { for ( int k = 0; k < 4; k++ ) foreach ( float z in new[] { 1.65f, 3.2f } ) foreach ( float y in new[] { -7.25f, -6.2f } ) { float x = 319.6f + k * 2.75f; Box( MP, new( x + .045f, y - .025f, F + z - .12f ), new( x + 2.705f, y + .025f, F + z ) ); } } );
for ( int k = 0; k < 4; k++ ) for ( int l = 0; l < 3; l++ ) for ( int h = 0; h < 2; h++ )
{
	if ( rnd.NextDouble() < .13 ) continue; float z = F + (l == 0 ? 0 : l == 1 ? 1.65f : 3.2f), x = 320.3f + k * 2.75f + h * 1.32f; Put( PALLET, new( x, -6.72f, z + .005f ), 0, gShop, .72f ); float t = z + .155f;
	switch ( rnd.Next( 5 ) ) { case 0: Put( CRATE1, new( x, -6.72f, t + .01f ), 0, gShop, .92f ); break; case 1: Put( CART1, new( x, -6.72f, t + .30f ), 90, gShop ); if ( l != 1 ) Put( CART2, new( x + .05f, -6.7f, t + .85f ), 80, gShop ); break; case 2: Put( DRUM, new( x, -6.95f, t ), 0, gShop, .8f ); break; case 3: Put( "wooden_crate", new( x - .1f, -6.75f, t ), 5, gShop, 1.1f ); break; default: Put( CART2, new( x - .2f, -6.9f, t + .25f ), 4, gShop ); Put( CART2, new( x + .15f, -6.45f, t + .25f ), 92, gShop, .8f ); break; }
}
// ---- benches along the partition
void Bench( float x, float y, float len, float yaw )
{
	var r = Rotation.FromYaw( yaw ); Vector3 L( float a, float b, float z ) => new Vector3( x, y, F + z ) + r.Forward * a + r.Left * b;
	In( "Bench tops", () => Stick( WOOD, L( 0, -len / 2, .90f ), L( 0, len / 2, .90f ), .78f, .06f ) ); In( "Machine grey", () => { foreach ( float b in new[] { -len / 2 + .1f, len / 2 - .1f } ) foreach ( float a in new[] { -.33f, .33f } ) Stick( MP, L( a, b, 0 ), L( a, b, .87f ), .06f, .06f ); Stick( MP, L( 0, -len / 2 + .05f, .25f ), L( 0, len / 2 - .05f, .25f ), .66f, .03f ); foreach ( float a in new[] { -.33f, .33f } ) Stick( MP, L( a, -len / 2 + .1f, .82f ), L( a, len / 2 - .1f, .82f ), .05f, .08f ); } );
}
Bench( XP - .62f, -13.5f, 2.6f, 180 ); Bench( XP - .62f, -10.5f, 2.6f, 180 ); Bench( XP - .62f, -26.2f, 2.8f, 180 );
foreach ( float y in new[] { -13.9f, -13.2f, -10.8f } ) Put( DRAWERS, new( XP - .26f, y, F + 1.75f ), 180, gShop ); Put( "toolchest", new( XP - .5f, -15.5f, F ), 180, gShop ); Put( "toolchest", new( XP - .5f, -28.6f, F ), 180, gShop, 1, null, true, C( .55f, .62f, .75f ) ); Put( CART2, new( XP - .6f, -11.1f, F + .93f + .25f ), 12, gShop, .7f ); Put( "modern_shelving_a6", new( XP - .12f, -31.2f, F + .0f ), 180, gShop, 1.0f );
In( "Machine green", () => { foreach ( float y in new[] { -12.6f, -25.3f } ) { Box( MP, new( XP - .98f, y - .1f, F + .93f ), new( XP - .55f, y + .1f, F + 1.0f ) ); Box( MP, new( XP - 1.0f, y - .09f, F + 1.0f ), new( XP - .93f, y + .09f, F + 1.13f ) ); Box( MP, new( XP - .82f, y - .09f, F + 1.0f ), new( XP - .62f, y + .09f, F + 1.13f ) ); Tube( MP, .014f, 6, new( XP - 1.2f, y, F + 1.03f ), new( XP - .98f, y, F + 1.03f ) ); } } );
// ---- machine line: centre lathe, pillar drill, vertical bandsaw (centre bay, under the crane)
Machine( new( 330.9f, -19.2f, F ), 0, () =>
{
	In( "Black rubber", () => { Box( MP, new( -1.33f, -.27f, 0 ), new( -.47f, .27f, .08f ) ); Box( MP, new( .69f, -.27f, 0 ), new( 1.33f, .27f, .08f ) ); Box( MP, new( -1.2f, -.318f, 1.14f ), new( -.86f, -.3f, 1.34f ) ); foreach ( float x in new[] { -.78f, -.68f, -.58f } ) Tube( MP, .02f, 10, new( x + .03f, -.36f, 1.04f ), new( x + .03f, -.40f, 1.04f ) ); } );
	In( "Machine green", () =>
	{
		Cham( MP, -1.3f, -.3f, .08f, -.5f, .3f, .82f, .03f ); Cham( MP, .72f, -.3f, .08f, 1.3f, .3f, .82f, .03f ); Cham( MP, -.62f, -.17f, .78f, 1.32f, .17f, .985f, .02f ); Cham( MP, -1.3f, -.3f, .80f, -.5f, .3f, 1.42f, .05f );
		Loft( MP, RectZ( .80f, -.15f, 1.12f, .15f, 1.0f ), RectZ( .85f, -.085f, 1.08f, .085f, 1.20f ) ); Tube( MP, .085f, 16, new( .78f, 0, 1.22f ), new( 1.13f, 0, 1.22f ) ); Cham( MP, .02f, -.36f, .66f, .50f, -.18f, .985f, .025f );
		Box( MP, new( -.5f, .37f, .66f ), new( 1.3f, .385f, 1.5f ) ); Stick( MP, new( -.5f, .33f, 1.54f ), new( 1.3f, .33f, 1.54f ), .12f, .015f ); foreach ( float x in new[] { -.45f, .4f, 1.25f } ) Box( MP, new( x - .02f, .385f, .3f ), new( x + .02f, .42f, 1.5f ) ); foreach ( float x in new[] { -.45f, 1.25f } ) Box( MP, new( x - .02f, .28f, .3f ), new( x + .02f, .42f, .36f ) );
	} );
	In( "Machine cream", () => { Cham( MP, -1.44f, -.27f, .28f, -1.29f, .27f, 1.44f, .05f ); Cham( MP, -1.24f, -.25f, 1.41f, -.56f, .25f, 1.49f, .03f ); Box( MP, new( -.82f, -.306f, 1.18f ), new( -.54f, -.298f, 1.32f ) ); } );
	In( "Bright steel", () =>
	{
		Box( MP, new( -.5f, -.42f, .60f ), new( .72f, .37f, .63f ) ); foreach ( float y in new[] { -.42f, .355f } ) Box( MP, new( -.5f, y, .60f ), new( .72f, y + .015f, .68f ) );
		foreach ( float y in new[] { -.115f, .115f } ) Prism( MP, new Vector2[] { new( -.035f, -.01f ), new( .035f, -.01f ), new( .012f, .022f ), new( -.012f, .022f ) }, new( -.5f, y, .985f ), new( 1.31f, y, .985f ), Vector3.Up );
		Cham( MP, 0, -.25f, 1.0f, .46f, .22f, 1.055f, .012f ); Cham( MP, .11f, -.21f, 1.05f, .35f, .14f, 1.10f, .012f ); Cham( MP, .17f, -.17f, 1.10f, .30f, -.04f, 1.215f, .012f ); Stick( MP, new( .235f, -.05f, 1.20f ), new( .205f, .0f, 1.21f ), .02f, .02f );
		Tube( MP, .145f, 24, new( -.5f, 0, 1.22f ), new( -.385f, 0, 1.22f ) ); for ( int k = 0; k < 3; k++ ) { float a = k * 2.094f + .5f; var d = new Vector3( 0, MathF.Cos( a ), MathF.Sin( a ) ); Stick( MP, new Vector3( -.355f, 0, 1.22f ) + d * .035f, new Vector3( -.355f, 0, 1.22f ) + d * .125f, .05f, .035f ); }
		Tube( MP, .034f, 14, new( -.40f, 0, 1.22f ), new( .70f, 0, 1.22f ) ); Loft( MP, Ring( .034f, 10 ).Select( q => new Vector3( .78f, q.x, 1.22f + q.y ) ).ToArray(), Ring( .008f, 10 ).Select( q => new Vector3( .695f, q.x, 1.22f + q.y ) ).ToArray() );
		foreach ( float z in new[] { .72f, .80f } ) Tube( MP, .014f, 8, new( -.5f, -.235f, z ), new( 1.25f, -.235f, z ) ); Wheel( MP, new( .13f, -.40f, .83f ), new Vector3( 0, 1, 0 ), .10f ); Wheel( MP, new( .23f, -.31f, 1.075f ), new Vector3( 0, 1, 0 ), .05f, .008f ); Tube( MP, .012f, 6, new( .23f, -.31f, 1.075f ), new( .23f, -.2f, 1.075f ) ); Wheel( MP, new( 1.19f, 0, 1.22f ), new Vector3( 1, 0, 0 ), .09f ); Tube( MP, .015f, 8, new( 1.1f, 0, 1.22f ), new( 1.19f, 0, 1.22f ) );
		foreach ( float x in new[] { -.78f, -.68f, -.58f } ) { Tube( MP, .022f, 10, new( x, -.29f, .94f ), new( x, -.33f, .94f ) ); Tube( MP, .009f, 6, new( x, -.325f, .94f ), new( x + .03f, -.38f, 1.04f ) ); } foreach ( float x in new[] { -1.12f, -1.03f, -.94f } ) Tube( MP, .018f, 8, new( x, -.315f, 1.28f ), new( x, -.33f, 1.28f ) );
	} );
	In( "Safety yellow", () => { for ( int k = 0; k < 7; k++ ) { Vector3 V( int i ) { float a = -.35f + i * .40f; return new( -.42f, -MathF.Cos( a ) * .20f, 1.22f + MathF.Sin( a ) * .20f ); } var a0 = V( k ); var a1 = V( k + 1 ); var w = new Vector3( .11f, 0, 0 ); var f = new[] { a0 - w, a0 + w, a1 + w, a1 - w }; Face( MP, f ); Face( MP, f.Reverse().ToArray() ); } } );
	In( "Red pipework", () => Tube( MP, .024f, 12, new( -1.03f, -.315f, 1.19f ), new( -1.03f, -.35f, 1.19f ) ) );
	In( "Machine grey", () => { Tube( MP, .012f, 8, new( -.6f, .24f, 1.4f ), new( -.6f, .24f, 1.85f ), new( -.15f, .05f, 1.9f ) ); Loft( MP, Ring( .04f, 12 ).Select( q => new Vector3( -.13f + q.x, .04f + q.y, 1.90f ) ).ToArray(), Ring( .09f, 12 ).Select( q => new Vector3( -.10f + q.x, .02f + q.y, 1.78f ) ).ToArray() ); } );
} );
Machine( new( 335.6f, -21.5f, F ), 90, () =>
{
	In( "Machine green", () =>
	{
		Cham( MP, -.27f, -.42f, 0, .27f, .28f, .09f, .02f ); Loft( MP, Ring( .12f, 16 ).Select( q => new Vector3( q.x, .1f + q.y, .09f ) ).ToArray(), Ring( .08f, 16 ).Select( q => new Vector3( q.x, .1f + q.y, .20f ) ).ToArray() );
		Tube( MP, .092f, 16, new( 0, .1f, .90f ), new( 0, .1f, 1.08f ) ); Loft( MP, new Vector3[] { new( -.07f, .04f, .91f ), new( .07f, .04f, .91f ), new( .07f, .04f, 1.03f ), new( -.07f, .04f, 1.03f ) }, new Vector3[] { new( -.05f, -.24f, .98f ), new( .05f, -.24f, .98f ), new( .05f, -.24f, 1.03f ), new( -.05f, -.24f, 1.03f ) } );
		Cham( MP, -.14f, -.38f, 1.52f, .14f, .24f, 1.86f, .045f ); Tube( MP, .075f, 16, new( 0, -.24f, 1.42f ), new( 0, -.24f, 1.55f ) );
	} );
	In( "Machine cream", () => { var oct = new Vector2[] { new( -.12f, -.46f ), new( .12f, -.46f ), new( .18f, -.36f ), new( .18f, .38f ), new( .12f, .50f ), new( -.12f, .50f ), new( -.18f, .38f ), new( -.18f, -.36f ) }; Loft( MP, oct.Select( q => new Vector3( q.x, q.y, 1.86f ) ).ToArray(), oct.Select( q => new Vector3( q.x, q.y, 2.0f ) ).ToArray() ); Loft( MP, oct.Select( q => new Vector3( q.x, q.y, 2.0f ) ).ToArray(), oct.Select( q => new Vector3( q.x * .75f, q.y * .9f, 2.05f ) ).ToArray() ); } );
	In( "Machine grey", () => { Tube( MP, .105f, 18, new( 0, .36f, 1.52f ), new( 0, .36f, 1.86f ) ); for ( float z = 1.56f; z < 1.83f; z += .035f ) Tube( MP, .113f, 18, new( 0, .36f, z ), new( 0, .36f, z + .012f ) ); Box( MP, new( -.05f, .2f, 1.6f ), new( .05f, .3f, 1.76f ) ); Box( MP, new( .1f, .30f, 1.62f ), new( .15f, .42f, 1.74f ) ); Cham( MP, -.08f, -.33f, 1.055f, .08f, -.15f, 1.09f, .008f ); foreach ( float y in new[] { -.33f, -.20f } ) Cham( MP, -.07f, y, 1.09f, .07f, y + .04f, 1.13f, .006f ); } );
	In( "Bright steel", () =>
	{
		Tube( MP, .055f, 18, new( 0, .1f, .15f ), new( 0, .1f, 1.58f ) ); Box( MP, new( .05f, .092f, .22f ), new( .064f, .108f, 1.5f ) ); Tube( MP, .215f, 28, new( 0, -.24f, 1.03f ), new( 0, -.24f, 1.055f ) ); Tube( MP, .035f, 14, new( 0, -.24f, 1.33f ), new( 0, -.24f, 1.43f ) ); Loft( MP, Ring( .036f, 12 ).Select( q => new Vector3( q.x, -.24f + q.y, 1.33f ) ).ToArray(), Ring( .016f, 12 ).Select( q => new Vector3( q.x, -.24f + q.y, 1.25f ) ).ToArray() ); Tube( MP, .006f, 6, new( 0, -.24f, 1.26f ), new( 0, -.24f, 1.15f ) );
		Tube( MP, .035f, 12, new( .12f, -.24f, 1.62f ), new( .21f, -.24f, 1.62f ) ); for ( int k = 0; k < 3; k++ ) { float a = k * 2.094f + .4f; Tube( MP, .009f, 6, new( .195f, -.24f, 1.62f ), new( .235f, -.24f + .22f * MathF.Cos( a ), 1.62f + .22f * MathF.Sin( a ) ) ); } Tube( MP, .012f, 6, new( -.08f, .1f, .98f ), new( -.17f, .1f, .98f ) ); Tube( MP, .009f, 6, new( -.165f, .1f, .98f ), new( -.165f, -.0f, .90f ) );
		foreach ( float x in new[] { -.2f, .2f } ) foreach ( float y in new[] { -.35f, .21f } ) Tube( MP, .016f, 6, new( x, y, .09f ), new( x, y, .11f ) );
	} );
	In( "Black rubber", () => { for ( int k = 0; k < 3; k++ ) { float a = k * 2.094f + .4f; var e = new Vector3( .235f, -.24f + .22f * MathF.Cos( a ), 1.62f + .22f * MathF.Sin( a ) ); Tube( MP, .02f, 10, e - Vector3.Forward * .02f, e + Vector3.Forward * .025f ); } Box( MP, new( -.09f, -.388f, 1.62f ), new( .09f, -.378f, 1.78f ) ); foreach ( float x in new[] { -.12f, .12f } ) Box( MP, new( x - .012f, -.36f, .09f ), new( x + .012f, -.0f, .094f ) ); Tube( MP, .012f, 6, new( .12f, .36f, 1.62f ), new( .12f, .30f, 1.45f ), new( .06f, .19f, 1.2f ), new( .06f, .19f, .1f ) ); } );
	In( "Safety yellow", () => { for ( int k = 0; k < 6; k++ ) { Vector3 V( int i, float z ) { float a = MathF.PI * (1.1f + i * .133f); return new( MathF.Cos( a ) * .10f, -.24f + MathF.Sin( a ) * .10f, z ); } var f = new[] { V( k, 1.22f ), V( k + 1, 1.22f ), V( k + 1, 1.42f ), V( k, 1.42f ) }; Face( MP, f ); Face( MP, f.Reverse().ToArray() ); } } );
	In( "Red pipework", () => Tube( MP, .022f, 12, new( -.04f, -.388f, 1.70f ), new( -.04f, -.42f, 1.70f ) ) );
} );
Machine( new( 339.4f, -19.3f, F ), 90, () =>
{
	In( "Black rubber", () => { Box( MP, new( -.38f, -.24f, 0 ), new( .38f, .24f, .06f ) ); Box( MP, new( .24f, -.165f, 1.12f ), new( .38f, -.135f, 1.36f ) ); Box( MP, new( -.34f, -.03f, 1.22f ), new( -.27f, .03f, 1.27f ) ); foreach ( float z in new[] { .46f, 1.72f } ) Tube( MP, .022f, 10, new( -.27f, z > 1 ? -.21f : -.29f, z ), new( -.27f, z > 1 ? -.25f : -.33f, z ) ); Tube( MP, .014f, 6, new( .31f, .13f, 1.2f ), new( .31f, .2f, 1.0f ), new( .20f, .32f, .5f ) ); } );
	In( "Machine green", () => { Cham( MP, -.43f, -.27f, .06f, .43f, .27f, .86f, .035f ); Cham( MP, .19f, -.14f, .82f, .43f, .14f, 1.78f, .035f ); Tube( MP, .375f, 32, new( 0, -.19f, 1.72f ), new( 0, .19f, 1.72f ) ); Loft( MP, RectZ( -.36f, -.16f, .02f, .12f, .85f ), RectZ( -.46f, -.22f, -.06f, .18f, .985f ) ); } );
	In( "Machine cream", () => { foreach ( float z in new[] { .46f, 1.72f } ) { Tube( MP, .335f, 32, new( 0, z > 1 ? -.19f : -.27f, z ), new( 0, z > 1 ? -.215f : -.295f, z ) ); Tube( MP, .11f, 20, new( 0, z > 1 ? -.21f : -.29f, z ), new( 0, z > 1 ? -.235f : -.315f, z ) ); } } );
	In( "Bright steel", () => { Cham( MP, -.68f, -.36f, .985f, .10f, .32f, 1.02f, .008f ); Box( MP, new( -.312f, -.012f, 1.01f ), new( -.307f, .012f, 1.5f ) ); Cham( MP, -.53f, -.35f, 1.02f, -.48f, .31f, 1.08f, .008f ); Tube( MP, .014f, 8, new( -.68f, -.375f, .99f ), new( .10f, -.375f, .99f ) ); Tube( MP, .02f, 8, new( 0, 0, 2.08f ), new( 0, 0, 2.18f ) ); Wheel( MP, new( 0, 0, 2.18f ), Vector3.Up, .09f, .01f ); Tube( MP, .02f, 10, new( .31f, -.165f, 1.31f ), new( .31f, -.18f, 1.31f ) ); } );
	In( "Safety yellow", () => Cham( MP, -.35f, -.045f, 1.27f, -.265f, .045f, 1.60f, .01f ) ); In( "Red pipework", () => Tube( MP, .03f, 12, new( .31f, -.165f, 1.20f ), new( .31f, -.20f, 1.20f ) ) );
	In( "Machine grey", () => { Tube( MP, .12f, 18, new( .1f, .26f, .42f ), new( .1f, .56f, .42f ) ); for ( float y = .30f; y < .52f; y += .035f ) Tube( MP, .128f, 18, new( .1f, y, .42f ), new( .1f, y + .012f, .42f ) ); Box( MP, new( .02f, .3f, 0 ), new( .18f, .52f, .32f ) ); } );
	In( "Bench tops", () => Box( WOOD, new( -.44f, -.2f, 1.02f ), new( -.33f, .12f, 1.06f ) ) );
} );
// a beam on trestles, being fabricated: end plates, stiffeners and a clamp
In( "Machine grey", () => { foreach ( float x in new[] { 329.6f, 332.6f } ) { Stick( MP, new( x, -26.1f, F + .72f ), new( x, -25.1f, F + .72f ), .09f, .09f ); foreach ( float y in new[] { -26.0f, -25.2f } ) foreach ( float d in new[] { -.24f, .24f } ) Stick( MP, new( x, y, F + .70f ), new( x + d, y + (y < -25.6f ? -.08f : .08f), F ), .045f, .045f ); foreach ( float y in new[] { -26.04f, -25.16f } ) Stick( MP, new( x - .15f, y, F + .28f ), new( x + .15f, y, F + .28f ), .03f, .03f ); } } );
In( "Portal frame", () => { IBeam( MP, new( 328.7f, -25.6f, F + .97f ), new( 333.5f, -25.6f, F + .97f ), Vector3.Up, .40f, .18f ); foreach ( float x in new[] { 328.68f, 333.5f } ) Box( MP, new( x, -25.72f, F + .72f ), new( x + .02f, -25.48f, F + 1.22f ) ); foreach ( float x in new[] { 329.9f, 331.1f, 332.3f } ) Box( MP, new( x, -25.685f, F + .79f ), new( x + .01f, -25.515f, F + 1.15f ) ); } );
In( "Safety yellow", () => { Stick( MP, new( 332.6f, -25.70f, F + .62f ), new( 332.6f, -25.70f, F + .95f ), .02f, .035f ); Stick( MP, new( 332.6f, -25.70f, F + .63f ), new( 332.6f, -25.55f, F + .63f ), .02f, .035f ); } );
In( "Floor marks", () => { foreach ( var (a, b, c, d) in new[] { (328.9f, -20.5f, 332.9f, -18.0f), (334.5f, -22.8f, 336.8f, -20.4f), (338.2f, -20.7f, 340.7f, -18.0f) } ) { Slab( MP, a, b, c, b + .07f, F + .012f, 20 ); Slab( MP, a, d - .07f, c, d, F + .012f, 20 ); Slab( MP, a, b, a + .07f, d, F + .012f, 20 ); Slab( MP, c - .07f, b, c, d, F + .012f, 20 ); } } );
// ---- welding bay in the north-east corner of the shop
In( "Machine grey", () => { foreach ( var (x, y) in new[] { (334.6f, -9.4f), (336.9f, -9.4f), (339.2f, -9.4f), (334.6f, -5.8f) } ) Stick( MP, new( x, y, F ), new( x, y, F + 2.1f ), .05f, .05f ); Stick( MP, new( 334.6f, -9.4f, F + 2.1f ), new( 339.2f, -9.4f, F + 2.1f ), .04f, .04f ); Stick( MP, new( 334.6f, -9.4f, F + 2.1f ), new( 334.6f, -5.8f, F + 2.1f ), .04f, .04f ); Box( MP, new( 336f, -7.6f, F + .82f ), new( 338f, -6.6f, F + .87f ) ); foreach ( float x in new[] { 336.1f, 337.9f } ) foreach ( float y in new[] { -7.5f, -6.7f } ) Stick( MP, new( x, y, F ), new( x, y, F + .82f ), .08f, .08f ); } );
In( "Weld curtain", () => { for ( int k = 0; k < 14; k++ ) { float x = 334.65f + k * .235f; Box( MP, new( x, -9.42f - k % 2 * .02f, F + .2f ), new( x + .25f, -9.41f - k % 2 * .02f, F + 2.06f ) ); } for ( int k = 0; k < 15; k++ ) { float y = -9.35f + k * .235f; Box( MP, new( 334.58f + k % 2 * .02f, y, F + .2f ), new( 334.59f + k % 2 * .02f, y + .25f, F + 2.06f ) ); } } );
Put( GAS, new( 339.0f, -5.9f, F ), 20, gShop ); Put( GAS2, new( 339.25f, -5.9f, F ), 80, gShop ); Put( GASB, new( 338.4f, -5.85f, F ), 0, gShop, .9f ); Put( "square_metal_stack2", new( 335.3f, -7.5f, F ), 0, gShop ); Put( EXT, new( 341.1f, Y1 - .3f, F + .8f ), -90, gShop ); Put( "signagedanger04", new( 334.5f, -7f, F + 1.5f ), 180, gShop );
In( "Machine grey", () => { Box( MP, new( 337.0f, -7.35f, F + .87f ), new( 337.6f, -6.9f, F + .93f ) ); Stick( MP, new( 336.4f, -7.4f, F + .9f ), new( 337.3f, -6.8f, F + .9f ), .06f, .06f ); } ); In( "Racking blue", () => { Box( MP, new( 340.2f, -6.6f, F + .12f ), new( 340.8f, -5.7f, F + .85f ) ); Box( MP, new( 340.25f, -6.55f, F + .85f ), new( 340.75f, -5.75f, F + .9f ) ); } );
// drums, ibc, material by the west wall
foreach ( var (x, y) in new[] { (319.6f, -13.6f), (319.6f, -12.8f), (320.35f, -13.2f), (320.4f, -12.4f) } ) Put( DRUM, new( x, y, F + .17f ), R( 0, 360 ), gShop, 1, null, true, x < 320 ? C( .45f, .6f, .9f ) : null as Color? ); In( "Machine grey", () => { Box( MP, new( 319.1f, -14.2f, F ), new( 320.95f, -11.9f, F + .165f ) ); } );
Put( "ibc_water_tank", new( 319.9f, -15.6f, F ), 90, gShop ); Put( "plywood_stack", new( 320.2f, -10.2f, F ), 0, gShop ); Put( STEPS, new( 327.8f, -10.2f, F ), 30, gShop ); Put( MIXER, new( 332.4f, -11.4f, F ), -40, gShop, 1.25f ); Put( "wheelbarrow", new( 330.8f, -12.8f, F ), 150, gShop ); Put( "pipe_stack", new( 329.0f, -28.5f, F ), 0, gShop );
Put( KSHELF, new( 319.3f, -26.2f, F ), 0, gShop ); Put( KSHELF, new( 319.3f, -24.6f, F ), 0, gShop ); foreach ( float z in new[] { .329f, .888f, 1.823f } ) foreach ( float y in new[] { -26.5f, -25.9f, -24.9f, -24.3f } ) if ( rnd.NextDouble() < .8 ) Put( CART2, new( 319.3f, y, F + z + .19f ), R( -5, 5 ), gShop, .75f, null, false );
// a job on the floor: palletised crates awaiting dispatch beside the shutter
foreach ( var (x, y) in new[] { (341.4f, -30.6f), (341.4f, -32.6f) } ) { Put( PALLET, new( x, y, F ), 0, gShop, .85f ); Put( CRATE1, new( x, y, F + .19f ), 0, gShop ); }

// ---- building services
In( "Ductwork", () =>
{
	float y = -14.2f, z = F + 7.35f; Tube( MP, .30f, 18, new( 321f, y, z ), new( 341.6f, y, z ), new( 341.6f, Y1 + .95f, z - .9f ), new( 341.6f, Y1 + 1.6f, F + 5.0f ) ); for ( float x = 322; x < 341; x += 1.6f ) Tube( MP, .315f, 18, new( x - .03f, y, z ), new( x + .03f, y, z ) );
	foreach ( float x in new[] { 323.5f, 327.5f, 331.5f, 335.5f, 339.5f } ) { Box( MP, new( x - .4f, y - .22f, z - .40f ), new( x + .4f, y + .22f, z - .2f ) ); }
	float cx = 341.6f, cy = Y1 + 2.3f; Tube( MP, .75f, 20, new( cx, cy, F + 4.0f ), new( cx, cy, F + 5.6f ) ); for ( int k = 0; k < 20; k++ ) { float a = k * MathF.Tau / 20, b = (k + 1) * MathF.Tau / 20; Vector3 V( float t, float r, float h ) => new( cx + MathF.Cos( t ) * r, cy + MathF.Sin( t ) * r, F + h ); Quad( MP, V( a, .16f, 2.2f ), V( b, .16f, 2.2f ), V( b, .75f, 4.0f ), V( a, .75f, 4.0f ) ); }   // extraction cyclone outside
	Tube( MP, .16f, 12, new( cx, cy, F + 2.25f ), new( cx, cy, F + 1.45f ) ); Tube( MP, .24f, 16, new( cx, cy, F + 5.6f ), new( cx, cy, F + 8.6f ) ); foreach ( int k in new[] { 0, 1, 2, 3 } ) { float a = k * MathF.PI / 2 + .78f; Stick( MP, new( cx + MathF.Cos( a ) * .95f, cy + MathF.Sin( a ) * .95f, F - .05f ), new( cx + MathF.Cos( a ) * .78f, cy + MathF.Sin( a ) * .78f, F + 4.4f ), .08f, .08f ); }
} );
In( "Machine grey", () => { for ( float x = 322; x < 341; x += 3.2f ) foreach ( float d in new[] { -.3f, .3f } ) Stick( MP, new( x, -14.2f + d, F + 7.35f ), new( x, -14.2f + d, RoofZ( -14.2f ) - .1f ), .012f, .012f ); Box( MP, new( 341.1f, Y1 + 1.8f, F - .03f ), new( 342.1f, Y1 + 2.8f, F + 1.45f ) ); } );
In( "Red pipework", () =>
{
	float y = YC + 1.0f, z = RoofZ( y ) - .74f; Tube( MP, .055f, 10, new( X0 + .5f, y, z ), new( X1 - .5f, y, z ) ); for ( int k = 0; k < 10; k++ ) { float x = X0 + (k * 2 + 1.35f) * P; foreach ( int s in new[] { -1, 1 } ) { Vector3 e = new( x, YC + s * 11.5f, RoofZ( YC + s * 11.5f ) - .74f ); var o = new Vector3( x, y, z ); Tube( MP, .024f, 6, o, e ); for ( int q = 1; q < 5; q++ ) { var h = Vector3.Lerp( o, e, q / 4.2f ); Tube( MP, .016f, 6, h, h - Vector3.Up * .12f ); } } }
	Tube( MP, .055f, 10, new( XP + .5f, y, z ), new( XP + .5f, Y1 - .35f, RoofZ( Y1 - .35f ) - .9f ), new( XP + .5f, Y1 - .35f, F + .1f ) );
} );
In( "Blue pipework", () => { float z = F + 4.0f; Tube( MP, .03f, 8, new( X0 + .5f, Y1 - .9f, z ), new( XP - .35f, Y1 - .9f, z ), new( XP - .35f, -24f, z ) ); foreach ( float y in new[] { -9f, -12f, -15f, -25f } ) { if ( y < -24 ) continue; Tube( MP, .018f, 6, new( XP - .22f, y, z ), new( XP - .22f, y, F + 1.35f ) ); } } );
for ( int k = 0; k < 19; k++ ) { float x = X0 + 1.9f + k * P; Put( "cable_tray_a", new( x, Y1 - .72f, F + 4.45f ), 0, k < 7 ? gShop : gHall, 1, null, false ); Put( "cable_tray_support_a", new( x - 1.5f, Y1 - .72f, F + 4.44f ), 0, k < 7 ? gShop : gHall, 1, null, false ); }
In( "Black rubber", () => { for ( int k = 0; k < 4; k++ ) Tube( MP, .014f + k % 2 * .006f, 6, new( X0 + .4f, Y1 - .84f + k * .075f, F + 4.50f ), new( X1 - 1.5f, Y1 - .84f + k * .075f, F + 4.50f ) ); } );
void Board( float x, float y, float yaw, GameObject p ) { var r = Rotation.FromYaw( yaw ).Left; for ( int k = 0; k < 4; k++ ) Put( k % 2 == 0 ? "electricalindustrialpanel1" : "electricalindustrialpanel2", new Vector3( x, y, F + 1.5f ) + r * (k * .92f + (k % 2 == 1 ? .25f : 0)), yaw, p ); In( "Purlins and girts", () => { for ( int k = 0; k < 4; k++ ) { var a = new Vector3( x, y, F + 1.9f ) + r * (k * .92f + .15f) + Rotation.FromYaw( yaw ).Forward * .06f; Tube( MP, .022f, 6, a, a.WithZ( F + 4.45f ) ); } } ); }
In( "Blockwork", () => { BlockBox( new( 345.3f, Y1 - .5f, F ), new( 349.6f, Y1 - .25f, F + 2.44f ), F ); } ); Board( 349.0f, Y1 - .5f, -90, gHall ); Put( "dangersign02", new( 347.4f, Y1 - .51f, F + 2.2f ), -90, gHall );
Board( XP - .1f, -20.5f + 14.2f - .2f, 180, gShop ); Put( "fire_alarm_bell", new( XP + .12f, -24, F + 2.4f ), 0, gHall, 1, Rotation.LookAt( Vector3.Up, Vector3.Forward ) );
Text( "BAY A   CLEAR HEIGHT 6.6 m", new( XP + .115f, -28.5f, F + 2.1f ), 0, .32f, C( .15f, .18f, .2f ), gHall ); Put( EXT, new( XP + .2f, -23.6f, F + .8f ), 0, gHall );

// ---- outside wall services and signage
In( "Sign board", () => { WBox( MP, 0, 6.2f * P, 10.8f * P, .10f, .19f, T1 + .95f, T1 + 2.35f ); } ); In( "Dark trim", () => { foreach ( float z in new[] { T1 + .92f, T1 + 2.33f } ) WBox( MP, 0, 6.2f * P - .04f, 10.8f * P + .04f, .1f, .22f, z, z + .05f ); } );
Text( "IRONVALE FABRICATION", At( 0, 8.5f * P, .205f, T1 + 1.78f ), -90, .92f, C( .95f, .95f, .92f ), gShell ); Text( "STEELWORK  ·  STORAGE  ·  UNIT HIRE", At( 0, 8.5f * P, .205f, T1 + 1.2f ), -90, .36f, C( .93f, .70f, .16f ), gShell );
void Louvre( int w, float s, float z, float wid, float h ) => In( "Dark trim", () => { WBox( MP, w, s - wid / 2, s + wid / 2, .08f, .10f, z, z + h ); foreach ( float q in new[] { s - wid / 2, s + wid / 2 } ) WBox( MP, w, q - .04f, q + .04f, .08f, .2f, z - .04f, z + h + .04f ); foreach ( float q in new[] { z - .04f, z + h } ) WBox( MP, w, s - wid / 2, s + wid / 2, .08f, .2f, q, q + .04f ); for ( float q = z + .06f; q < z + h - .03f; q += .1f ) Stick( MP, At( w, s - wid / 2, .14f, q ), At( w, s + wid / 2, .14f, q ), .09f, .018f ); } );
Louvre( 0, 8 * P, 2.0f, 1.3f, 1.1f ); Louvre( 1, 3.5f * P, 2.0f, 1.6f, 1.2f ); Louvre( 1, 9 * P, 5.1f, 1.4f, 1.1f ); Louvre( 2, 5.5f * P, 5.2f, 1.6f, 1.2f ); Louvre( 3, 3.9f * P, 5.3f, 1.8f, 1.2f );
foreach ( var (w, s) in new[] { (0, 5f * P), (0, 10.95f * P), (0, 16.9f * P), (1, 15f * P), (3, 4.5f * P) } ) Put( SEC, At( w, s, .3f, w == 0 && s > 30 ? 6.6f : 5.6f ), walls[w].yaw, gShell, 1.5f ); foreach ( var (w, s) in new[] { (0, .4f), (0, 19.6f * P), (3, 8.7f * P) } ) Put( CCTV, At( w, s, .22f, 6.4f ), walls[w].yaw, gShell, 1.3f ); Put( "cctvsign01", At( 0, 18.2f * P, .10f, 2.3f ), -90, gShell ); Put( ALARM, At( 0, 2.5f * P, .1f, 6.3f ), -90, gShell, 1.2f, Rotation.LookAt( Vector3.Up, new Vector3( 0, -1, 0 ) ) );
foreach ( float s in new[] { 11.45f * P, 16.8f * P } ) Put( "signagekeepclear01", At( 0, s, .10f, 2.6f ), -90, gShell, 2 ); Put( "warehousenoticesign", At( 0, 11.5f * P, .10f, 1.9f ), -90, gShell );
In( "Purlins and girts", () =>
{   // surface conduits and gas/water services on the walls
	foreach ( var (w, s, top) in new[] { (0, 18.5f * P, 6.0f), (1, 13.5f * P, 6.4f), (2, 7.6f * P, 5.6f), (3, 7.0f * P, 5.0f) } ) { foreach ( float d in new[] { 0f, .12f } ) Tube( MP, .024f, 6, At( w, s + d, .17f, .2f ), At( w, s + d, .17f, top - d * 3 ), At( w, s + d + 2.2f, .17f, top - d * 3 ) ); WBox( MP, w, s - .28f, s + .40f, .13f, .34f, 1.0f, 1.75f ); }
	Tube( MP, .045f, 8, At( 2, 2.6f * P, .3f, -.1f ), At( 2, 2.6f * P, .3f, 1.0f ), At( 2, 2.6f * P, .0f, 1.3f ) );
} );
Put( "aircon_unit_large_128x64_a", new( X0 - 2.1f, -31.2f, G + .15f ), 90, gYard ); Put( "aircon_unit_large_64x64_a", new( X0 - 1.6f, -26.6f, G + .15f ), 180, gYard ); In( "Aprons", () => { Box( CONC, new( X0 - 4.2f, -33.6f, G - .3f ), new( X0 - .1f, -25.2f, G + .15f ) ); Box( CONC, new( 340.2f, Y1 + 1f, G - .3f ), new( 343, Y1 + 3.6f, G + .02f ) ); } );
In( "Purlins and girts", () => { foreach ( float d in new[] { 0, .13f } ) Tube( MP, .035f, 8, new( X0 - 1.0f, -30.2f + d, G + 1.2f ), new( X0 - .3f, -30.2f + d, G + 1.2f ), new( X0 - .3f, -30.2f + d, G + 2.6f ), new( X0 - .02f, -30.2f + d, G + 2.6f ) ); } );
// caged cat ladder to the roof on the west gable
In( "Safety yellow", () =>
{
	float y = -7.6f, x = X0 - .42f; float top = RoofZ( y ) + 1.1f; foreach ( float d in new[] { -.23f, .23f } ) { Tube( MP, .024f, 8, new( x, y + d, F ), new( x, y + d, top ) ); foreach ( float z in new[] { .8f, 3f, 5.2f, 7.2f } ) Stick( MP, new( x, y + d, F + z ), new( X0 - .06f, y + d, F + z ), .04f, .012f ); } for ( float z = F + .3f; z < top - .6f; z += .28f ) Tube( MP, .012f, 6, new( x, y - .23f, z ), new( x, y + .23f, z ) );
	Vector3 V( int k, float z ) { float a = MathF.PI * k / 6; return new( x - MathF.Sin( a ) * .72f, y - .36f * MathF.Cos( a ), z ); } for ( float z = F + 2.4f; z <= top; z += .95f ) for ( int k = 0; k < 6; k++ ) Stick( MP, V( k, z ), V( k + 1, z ), .008f, .05f ); for ( int k = 1; k < 6; k++ ) Stick( MP, V( k, F + 2.4f ), V( k, top ), .035f, .008f );
} );

// ---- yard surfaces
float YX0 = 310.9f, YX1 = 473.1f, YY0 = -84.2f, YY1 = -.4f;
In( "Asphalt", () =>
{
	Slab( ASPH, YX0, YY0, YX1, Y0 - .1f, G ); Slab( ASPH, X1 + .1f, Y0 - .1f, YX1, YY1, G );
	float[] rx = { 435.4f, 440, 444.6f }, rz = { 36.565f, 36.635f, 36.565f }; for ( int k = 0; k < 2; k++ ) Quad( ASPH, new( rx[k], -88.05f, rz[k] ), new( rx[k + 1], -88.05f, rz[k + 1] ), new( rx[k + 1], YY0, G ), new( rx[k], YY0, G ) );
	Face( ASPH, new Vector3[] { new( 435.4f, -88.05f, 36.565f ), new( 435.4f, YY0, G ), new( 433.2f, YY0, G ) } ); Face( ASPH, new Vector3[] { new( 444.6f, -88.05f, 36.565f ), new( 447.4f, YY0, G ), new( 444.6f, YY0, G ) } );
} );
In( "Gravel", () => { Slab( GRAVEL, YX0, Y1 + .1f, X1 + .1f, YY1, G - .02f ); Slab( GRAVEL, YX0, Y0 - .1f, X0 - .1f, Y1 + .1f, G - .02f ); } );
In( "Aprons", () =>
{
	for ( int k = 0; k < 13; k++ ) for ( int j = 0; j < 2; j++ ) { float a = 328.6f + k * 4.2f; Box( CONC, new( a, Y0 - 8.35f + j * 4.15f, G - .2f ), new( a + 4.18f, Y0 - 8.35f + (j + 1) * 4.13f, G + .02f ) ); }
	for ( int k = 0; k < 3; k++ ) for ( int j = 0; j < 2; j++ ) Box( CONC, new( X1 + .15f + j * 4.2f, -26.6f + k * 4.2f, G - .2f ), new( X1 + .15f + (j + 1) * 4.18f, -26.6f + (k + 1) * 4.18f, G + .02f ) );
	Box( CONC, new( X0 + 14 * P, Y1 + .13f, G - .3f ), new( X0 + 16 * P, YY1, G + .02f ) ); Box( CONC, new( OX0 - .1f, OY0 - 2.0f, G - .3f ), new( 328.5f, OY0 - .02f, G + .02f ) );
} );
In( "Kerbs", () =>
{
	void Kb( float ax, float ay, float bx, float by ) { bool h = MathF.Abs( ax - bx ) > MathF.Abs( ay - by ); float n = MathF.Max( 1, MathF.Round( (h ? bx - ax : by - ay) / 6 ) ); for ( int k = 0; k < n; k++ ) { float t0 = k / n, t1 = (k + 1) / n; Vector3 a = new( ax + (bx - ax) * t0, ay + (by - ay) * t0, 0 ), b = new( ax + (bx - ax) * t1, ay + (by - ay) * t1, 0 ); Box( ROUGH, new( a.x - (h ? 0 : .075f), a.y - (h ? .075f : 0), G - .35f ), new( b.x + (h ? 0 : .075f), b.y + (h ? .075f : 0), G + .11f ) ); } }
	Kb( YX0, YY0, 433.2f, YY0 ); Kb( 447.4f, YY0, YX1, YY0 ); Kb( YX0, YY0, YX0, YY1 ); Kb( YX1, YY0, YX1, YY1 ); Kb( YX0, YY1, YX1, YY1 );
} );
In( "Dark trim", () => { for ( int k = 0; k < 22; k++ ) Box( MP, new( 328.7f + k * 2.48f, Y0 - 8.62f, G - .05f ), new( 328.7f + k * 2.48f + 2.46f, Y0 - 8.40f, G + .012f ) ); } );   // channel drain
void Mark( string g, float ax, float ay, float bx, float by, float w = .1f ) => In( g, () => { var a = new Vector3( ax, ay, G + .016f ); var b = new Vector3( bx, by, G + .016f ); var d = (b - a).Normal; var n = new Vector3( -d.y, d.x, 0 ) * w / 2; Quad( MP, a - n, b - n, b + n, a + n ); } );
// staff parking on the south fence, 2.5 x 5 m bays
for ( int k = 0; k <= 16; k++ ) Mark( "White lines", 326 + k * 2.5f, -83.6f, 326 + k * 2.5f, -78.6f );
{
	var cars = new[] { (1, "vista_car"), (2, "vista_pickup"), (4, "vista_car"), (7, "vista_van"), (8, "vista_car"), (12, "vista_pickup") }; Color?[] ct = { C( .55f, .60f, .68f ), null, C( .45f, .10f, .09f ), null, C( .22f, .25f, .28f ), C( .30f, .38f, .46f ) }; int n = 0;
	foreach ( var (k, id) in cars ) Put( id, new( 327.25f + k * 2.5f + R( -.12f, .12f ), -81.0f + R( -.2f, .2f ), G - modelCache[id].Bounds.Mins.z / U ), (n % 2 == 0 ? 90 : -90) + R( -1.5f, 1.5f ), gYard, 1, null, false, ct[n++] );
	for ( int k = 0; k < 16; k += 3 ) In( "Safety yellow", () => { } );
}
// HGV bay parallel to the south fence with an articulated flatbed part-loaded
foreach ( float y in new[] { -83.4f, -79.2f } ) Mark( "Yellow lines", 384, y, 404, y, .14f ); foreach ( float x in new[] { 384f, 404f } ) Mark( "Yellow lines", x, -83.4f, x, -79.2f, .14f );
Put( "vista_truck", new( 400.2f, -81.3f, G ), 0, gYard, 1, null, false ); Put( "vista_flatbed", new( 398.9f, -81.3f, G + .05f ), 0, gYard, 1, null, false );
{
	void Hull( float ax, float bx, float z0, float z1 ) { var go = new GameObject( true, "Lorry collision" ); go.Parent = gYard; go.WorldPosition = new Vector3( (ax + bx) / 2, -81.3f, G + (z0 + z1) / 2 ) * U; go.Tags.Add( "world" ); var b = go.Components.Create<BoxCollider>(); b.Scale = new Vector3( bx - ax, 2.45f, z1 - z0 ) * U; b.Static = true; }
	Hull( 389.6f, 399.1f, .05f, 1.03f ); Hull( 399.4f, 402.6f, .1f, 3.2f ); float bed = G + 1.045f; Put( CRATE2, new( 391f, -81.3f, bed ), 90, gYard ); Put( CRATE2, new( 392.4f, -81.3f, bed ), 90, gYard ); Put( "square_metal_stack", new( 395.6f, -80.8f, bed + .1f ), 90, gYard ); Put( "square_metal_stack2", new( 395.6f, -81.35f, bed + .1f ), 90, gYard ); Put( "pipe_stack", new( 395.6f, -81.95f, bed + .1f ), 90, gYard ); In( "Timber", () => { foreach ( float x in new[] { 394.4f, 396.8f } ) Box( WOOD, new( x - .05f, -82.4f, bed ), new( x + .05f, -80.2f, bed + .1f ) ); } );
}
// container stand on the east side, doors facing the yard
{
	string[] col = { CO3, "shippingcontainer02", "shippingcontainer05", CO4, "shippingcontainer", CO3, "shippingcontainer02" }; for ( int k = 0; k < 7; k++ ) { if ( k == 4 ) { Put( COPEN, new( 466.4f, -76 + k * 3.3f, G ), 180, gYard ); continue; } Put( col[k], new( 466.4f + R( -.12f, .12f ), -76 + k * 3.3f, G ), 180 + R( -.6f, .6f ), gYard ); if ( k is 0 or 1 or 5 ) Put( col[(k + 3) % 7], new( 466.4f + R( -.1f, .1f ), -76 + k * 3.3f, G + 2.853f ), 180, gYard ); }
	Mark( "Yellow lines", 462.0f, -78.2f, 462.0f, -54.2f, .12f ); Put( CRATE1, new( 468.4f, -76 + 4 * 3.3f, G + .16f ), 6, gYard ); Put( PALLET, new( 465.6f, -76 + 4 * 3.3f, G + .15f ), 0, gYard, .85f );
}
// hatched keep-clear in front of the open doors
{
	float a = X0 + 12 * P, b = X0 + 16 * P, y1 = Y0 - 8.9f, y0 = y1 - 4.2f; Mark( "Yellow lines", a, y0, b, y0, .12f ); Mark( "Yellow lines", a, y1, b, y1, .12f ); Mark( "Yellow lines", a, y0, a, y1, .12f ); Mark( "Yellow lines", b, y0, b, y1, .12f ); for ( float x = a - 3.2f; x < b - .1f; x += 1.6f ) { float x1 = MathF.Max( x, a ), x2 = MathF.Min( x + 4.2f, b ); Mark( "Yellow lines", x1, y0 + (x1 - x), x2, y0 + (x2 - x), .16f ); }
}
// open-air build plot: reinforced slab with corner posts, kept empty
In( "Aprons", () => { for ( int i = 0; i < 6; i++ ) for ( int j = 0; j < 4; j++ ) Box( CONC, new( 402 + i * 5.0f, -27 + j * 5.0f, G - .2f ), new( 402 + i * 5.0f + 4.98f, -27 + j * 5.0f + 4.98f, G + .03f ) ); } );
foreach ( float x in new[] { 401.6f, 432.4f } ) foreach ( float y in new[] { -27.4f, -6.6f } ) Bollard( new( x, y, G - .05f ) );
In( "Sign board", () => Box( MP, new( 408.9f, -4.25f, G + 1.0f ), new( 411.9f, -4.18f, G + 2.1f ) ) ); In( "Yard steel", () => { foreach ( float x in new[] { 409.2f, 411.6f } ) Box( MP, new( x - .04f, -4.18f, G - .3f ), new( x + .04f, -4.1f, G + 2.15f ) ); } );
Text( "PLOT C", new( 410.4f, -4.27f, G + 1.75f ), -90, .38f, C( .95f, .95f, .92f ), gYard ); Text( "Open slab 30 x 20 m", new( 410.4f, -4.27f, G + 1.33f ), -90, .22f, C( .93f, .70f, .16f ), gYard, 500 );
// trailer stands on the north-east side
for ( int k = 0; k <= 5; k++ ) Mark( "White lines", 441 + k * 4f, -16.5f, 441 + k * 4f, -2.5f, .12f ); foreach ( int k in new[] { 0, 3 } )
{
	float x = 443 + k * 4f; Put( "vista_flatbed", new( x, -14.2f, G + .05f ), -90, gYard, 1, null, false ); var go = new GameObject( true, "Trailer collision" ); go.Parent = gYard; go.WorldPosition = new Vector3( x, -9.4f, G + .55f ) * U; go.Tags.Add( "world" ); var bc = go.Components.Create<BoxCollider>(); bc.Scale = new Vector3( 2.45f, 9.6f, .97f ) * U; bc.Static = true;
	In( "Yard steel", () => { foreach ( float d in new[] { -.7f, .7f } ) { Stick( MP, new( x + d, -12.3f, G ), new( x + d, -12.3f, G + .85f ), .12f, .12f ); Box( MP, new( x + d - .16f, -12.46f, G ), new( x + d + .16f, -12.14f, G + .04f ) ); } } );
}
// service trenches cut and reinstated, and a worn turning circle in a slightly different asphalt
In( "Asphalt reinstated", () => { Slab( ASPH, 344, -62.0f, 427, -60.9f, G + .008f ); Slab( ASPH, 392f, -42.4f, 393.1f, -2f, G + .008f ); } );
// gate lane: centre line, give-way at the road
for ( float y = -83; y < -60; y += 5 ) Mark( "White lines", 440, y, 440, y + 2.4f, .1f ); for ( int k = 0; k < 6; k++ ) Mark( "White lines", 440.4f + k * .72f, -83.6f, 440.8f + k * .72f, -83.6f, .22f );
// heavy-duty concrete lane: gate to the dock apron, then the container stand, laid in bays with sealed joints
void Bays( float x0, float y0, float x1, float y1, int nx, int ny )
{
	float dx = (x1 - x0) / nx, dy = (y1 - y0) / ny; for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) In( rnd.Next( 7 ) switch { 0 or 1 => "Lane bays C", 2 or 3 or 4 => "Lane bays B", _ => "Lane bays A" }, () => Slab( CONC, x0 + i * dx, y0 + j * dy, x0 + (i + 1) * dx, y0 + (j + 1) * dy, G + .008f, 40 ) );
	In( "Lane joints", () => { for ( int i = 0; i <= nx; i++ ) Slab( MP, x0 + i * dx - .02f, y0, x0 + i * dx + .02f, y1, G + .0115f, 80 ); for ( int j = 0; j <= ny; j++ ) Slab( MP, x0, y0 + j * dy - .02f, x1, y0 + j * dy + .02f, G + .0115f, 120 ); } );
}
Bays( 435.4f, YY0 + .1f, 444.6f, -51.7f, 2, 7 ); Bays( 328.7f, -51.7f, 444.6f, -42.75f, 25, 2 ); Bays( 447.6f, -80f, 462.4f, -51.7f, 3, 6 ); Bays( 440.8f, -17f, 461.2f, -1.2f, 5, 3 );
In( "Worn asphalt", () => { Slab( WORN, 325.6f, -78.6f, 366.4f, -72.4f, G + .006f ); Slab( WORN, 396, -40f, 434, -30f, G + .006f ); Slab( WORN, 451, -46f, 470, -20f, G + .006f ); Slab( WORN, 384.6f, -13f, 398f, -3.2f, G + .006f ); } );
In( "Dark patches", () => { foreach ( var (a, b, c, d) in new[] { (351f, -69.5f, 356.4f, -65.2f), (356.4f, -67.6f, 360f, -65.2f), (402f, -57.5f, 409f, -54.2f), (418f, -76f, 424f, -70.5f), (394f, -31f, 399.5f, -28f), (437.5f, -38f, 443f, -31f), (319f, -56f, 324f, -47f), (452f, -30f, 460f, -27f), (376f, -72f, 380.4f, -66f) } ) Slab( ROUGHA, a, b, c, d, G + .010f ); } );
// drainage: channel along the lane, gullies and inspection covers
var gullies = new[] { (345f, -64f), (370f, -64f), (398f, -66.5f), (424f, -64f), (448f, -30f), (398f, -34f), (449f, -24f), (322f, -44f), (366.9f, -78f) };
In( "Dark trim", () =>
{
	for ( int k = 0; k < 42; k++ ) { float x = 329 + k * 2.5f; Box( MP, new( x, -52.02f, G - .05f ), new( x + 2.48f, -51.78f, G + .014f ) ); }
	foreach ( var (x, y) in gullies ) { foreach ( var (a, b, c, d) in new[] { (-.3f, -.3f, .3f, -.24f), (-.3f, .24f, .3f, .3f), (-.3f, -.24f, -.24f, .24f), (.24f, -.24f, .3f, .24f) } ) Box( MP, new( x + a, y + b, G - .03f ), new( x + c, y + d, G + .016f ) ); for ( int k = 0; k < 7; k++ ) Box( MP, new( x - .215f + k * .066f, y - .24f, G - .03f ), new( x - .185f + k * .066f, y + .24f, G + .014f ) ); }
} );
In( "Lane joints", () => { foreach ( var (x, y) in gullies ) Slab( MP, x - .26f, y - .26f, x + .26f, y + .26f, G + .0112f, 2 ); } );
// lane markings: edge lines, direction arrows, walkway from the car park, painted words
void Arrow( float x, float y, float yaw, int turn = 0 )
{
	var r = Rotation.FromYaw( yaw ); Vector3 L( float f, float l ) => new Vector3( x, y, G + .016f ) + r.Forward * f + r.Left * l; void T( params Vector3[] q ) { if ( Vector3.Cross( q[1] - q[0], q[2] - q[0] ).z < 0 ) Array.Reverse( q ); In( "White lines", () => Face( MP, q ) ); }
	if ( turn == 0 ) { T( L( -2, .09f ), L( -2, -.09f ), L( .9f, -.09f ), L( .9f, .09f ) ); T( L( .8f, .5f ), L( .8f, -.5f ), L( 2.1f, 0 ) ); return; }
	float t = turn; T( L( -2, .09f * t ), L( -2, -.09f * t ), L( .9f, -.09f * t ), L( .7f, .09f * t ) ); T( L( .7f, .09f * t ), L( .9f, -.09f * t ), L( .9f, .9f * t ), L( .7f, .9f * t ) ); T( L( .3f, .85f * t ), L( 1.3f, .85f * t ), L( .8f, 1.9f * t ) );
}
Arrow( 442.4f, -75, 90 ); Arrow( 437.6f, -72, -90 ); Arrow( 442.4f, -58.5f, 90, 1 ); Arrow( 437.6f, -61, -90 ); Arrow( 424, -45, 180 ); Arrow( 420, -49.5f, 0 ); Arrow( 396, -45, 180 ); Arrow( 392, -49.5f, 0 ); Arrow( 350, -49.5f, 0 );
for ( float x = 335; x < 434; x += 5 ) if ( x < 350 || x > 374 ) Mark( "White lines", x, -47.2f, x + 2.4f, -47.2f, .12f );
foreach ( float x in new[] { 435.7f, 444.3f } ) Mark( "Yellow lines", x, YY0 + .4f, x, x < 440 ? -52.3f : -43.2f, .12f ); Mark( "Yellow lines", 336f, -51.4f, 435.7f, -51.4f, .12f ); Mark( "Yellow lines", 384f, -43.1f, 444.3f, -43.1f, .12f );
for ( int k = 0; k < 9; k++ ) Mark( "White lines", 330.4f, -51.2f + k * .98f, 333.4f, -51.2f + k * .98f, .5f ); foreach ( float x in new[] { 330.4f, 333.4f } ) Mark( "White lines", x, -72f, x, -52.2f, .1f );
void Painted( string s, float x, float y, float yaw, float h ) { var go = new GameObject( true, "Road text" ); go.Parent = gYard; go.WorldPosition = new Vector3( x, y, G + .022f ) * U; go.WorldRotation = Rotation.LookAt( Vector3.Down, Rotation.FromYaw( yaw ).Forward ); var t = go.Components.Create<TextRenderer>(); t.TextScope = new TextRendering.Scope( s, C( .86f, .86f, .82f ), 128, "Roboto", 800 ); t.Scale = h * U / 128f; }
Painted( "5 MPH", 442.1f, -67.5f, 90, 1.05f ); Painted( "SLOW", 406f, -45f, 180, 1.5f ); Painted( "WALKWAY", 331.9f, -62f, 90, .55f ); Painted( "LORRIES ONLY", 394f, -77.6f, 90, .9f );
// kerbed planted islands, with the yard lamps standing in them
void Island( float x0, float y0, float x1, float y1, float rad, bool hedge )
{
	var o = new List<Vector3>(); foreach ( var (cx, cy, a0) in new[] { (x1 - rad, y1 - rad, 0f), (x0 + rad, y1 - rad, 90f), (x0 + rad, y0 + rad, 180f), (x1 - rad, y0 + rad, 270f) } ) for ( int k = 0; k <= 5; k++ ) { float a = (a0 + k * 18) * MathF.PI / 180; o.Add( new( cx + MathF.Cos( a ) * rad, cy + MathF.Sin( a ) * rad, G ) ); }
	In( "Kerbs", () => { for ( int k = 0; k < o.Count; k++ ) { var a = o[k]; var b = o[(k + 1) % o.Count]; if ( (b - a).Length < .02f ) continue; Stick( ROUGH, a, b, .15f, .28f ); } } ); In( "Soil", () => Face( SOIL, o.Select( v => v + Vector3.Up * .09f ).ToArray() ) );
	float w = x1 - x0, h = y1 - y0; for ( int k = 0; k < w * h * .55f; k++ ) Put( k % 5 == 0 ? "tall_weed_1" : "grass_weeds_01", new( R( x0 + .5f, x1 - .5f ), R( y0 + .5f, y1 - .5f ), G + .08f ), R( 0, 360 ), gYard, R( .55f, .95f ), null, false );
	if ( hedge ) { bool longX = w > h; float len = longX ? w : h; var hb = modelCache["beech_hedge_40x128"].Bounds; bool along = hb.Size.x > hb.Size.y; for ( float q = 1.9f; q < len - 1.6f; q += 3.25f ) { float yaw = longX == along ? 0 : 90; var off = Rotation.FromYaw( yaw ) * hb.Center.WithZ( 0 ) / U; Put( "beech_hedge_40x128", new Vector3( longX ? x0 + q : (x0 + x1) / 2, longX ? (y0 + y1) / 2 : y0 + q, G + .06f ) - off, yaw, gYard ); } }
}
Island( 368.6f, -83.9f, 372.2f, -76.2f, 1.2f, true ); Island( 319.6f, -83.9f, 323.4f, -76.2f, 1.2f, true ); Island( 407.5f, -83.9f, 430.5f, -80.6f, 1.2f, true ); Island( 427.2f, -58.6f, 433.6f, -53.4f, 1.9f, false ); Island( 446.6f, -49.5f, 450.2f, -36f, 1.5f, true );
foreach ( var (x, y) in new[] { (427.6f, -53.0f), (434.1f, -53.0f), (434.1f, -59.0f), (446.2f, -50.0f) } ) Bollard( new( x, y, G - .05f ) );
foreach ( var (x, y) in new[] { (X1 + .9f, Y0 - .9f), (X1 + .9f, Y0 + .8f), (X1 - 1.0f, Y0 - .9f), (X0 - .7f, OY0 - .7f), (OX1 + .12f, OY0 - .7f), (X1 + .9f, Y1 + .6f) } ) Bollard( new( x, y, G - .05f ) );
// working clutter at the doors, clear of every opening
foreach ( var (x, y, n) in new[] { (373.4f, -35.7f, 6), (375.5f, -35.7f, 3) } ) for ( int h = 0; h < n; h++ ) Put( PALLET, new( x, y, G + .02f + h * .171f ), 90 + R( -3, 3 ), gYard, .85f );
Put( PALLET, new( 377.9f, -35.8f, G + .02f ), 90, gYard, .85f ); Put( CRATE2, new( 377.9f, -35.8f, G + .20f ), 0, gYard, .85f ); Put( "ibc_water_tank", new( 380.2f, -35.6f, G + .02f ), 90, gYard ); foreach ( var (x, y) in new[] { (342.9f, -35.2f), (343.7f, -35.3f), (343.3f, -35.95f) } ) Put( DRUM, new( x, y, G + .02f ), R( 0, 360 ), gYard, 1, null, true, x > 343.5f ? C( .85f, .45f, .3f ) : null as Color? );
Put( WHEELIE, new( 346.6f, -35.2f, G + .02f ), -90, gYard ); Put( WHEELIE, new( 347.5f, -35.2f, G + .02f ), -88, gYard, 1, null, true, C( .45f, .5f, .55f ) ); Put( "wheelbarrow", new( 339.0f, -35.5f, G + .02f ), 100, gYard );
// a surfacing repair, coned off
foreach ( var (x, y) in new[] { (408.2f, -65.2f), (411.4f, -65.4f), (411.6f, -68.4f), (408.0f, -68.6f), (409.8f, -64.6f) } ) Put( CONE, new( x, y, G ), R( 0, 90 ), gYard ); foreach ( var (x, y, yaw) in new[] { (408.9f, -69.4f, 90f), (411.0f, -69.4f, 92f) } ) Put( "temporary_barrier", new( x, y, G ), yaw, gYard ); Put( "bulkbaga2", new( 413.6f, -66.8f, G ), 20, gYard ); Put( MIXER, new( 413.4f, -68.6f, G ), 30, gYard, 1.25f );
// one trailer stands loaded
Put( "shippingcontainer02", new( 455f, -9.6f, G + 1.09f ), -90, gYard );
// wear: patches, tyre marks, stains
In( "Patch decals", () => { float z = G + .0125f; foreach ( var (x, y, w, m, yaw) in new[] { (384f, -58f, 3.4f, "decal_asphalt_patch_a", 8f), (421f, -56.4f, 2.8f, "decal_asphalt_patch_a", 95f), (454f, -40f, 3.6f, "decal_asphalt_patch_a", 3f), (340f, -68f, 2.6f, "decal_asphalt_patch_a", 45f), (362f, -57f, 2.6f, "decal_asphalt_patch_b", 80f), (400f, -72f, 2.4f, "decal_asphalt_patch_b", 10f), (464f, -34f, 3f, "decal_asphalt_patch_b", 150f), (415f, -36f, 2.6f, "decal_asphalt_patch_b", 40f) } ) { z += .0003f; Flat( m, new( x, y, z ), w, w, yaw ); } } );
In( "Wear", () =>
{
	float z = G + .0135f; void D( string m, float x, float y, float w, float l, float yaw ) { z += .00012f; Flat( m, new( x, y, z ), w, l, yaw ); }
	D( "decal_asphalt_hole_a", 409.8f, -66.9f, 2.2f, 2.2f, 30 ); foreach ( var (x, y) in new[] { (358f, -62.5f), (404f, -61.4f), (440f, -47.2f), (424f, -30.5f), (456f, -24f), (326.5f, -56f), (389f, -49f) } ) D( "decal_sewer_plate_a", x, y, .82f, .82f, 0 );
	for ( int k = 0; k < 34; k++ ) { float x = R( 322, 470 ), y = R( -77, -20 ); if ( x < 400 && y > -40 ) y -= 30; if ( x > 400 && x < 434 && y > -29 ) y = R( -40, -30 ); float s = R( 2.4f, 5.5f ); D( "decal_asphalt_crack_line", x, y, s, s, R( 0, 360 ) ); }
	foreach ( var (a, b, n) in new[] { (360.3f, -39f, 7), (366.8f, -40f, 7), (334.3f, -39f, 6), (440f, -78f, 6), (395f, -80.8f, 7), (346f, -81f, 9), (333f, -81f, 6), (358f, -81f, 6), (450f, -8f, 5), (380f, -47f, 7), (412f, -48f, 6), (455f, -65f, 7) } ) for ( int k = 0; k < n; k++ ) { float s = R( .5f, 2.2f ); D( k % 3 == 0 ? "decal_liquid_a" : "decal_stain_a", a + R( -4, 4 ), b + R( -1.6f, 1.6f ), s, s, R( 0, 360 ) ); }
	// paired tyre tracks through the real turning paths; doubled so rubber builds up on the bends
	void Track( float cx, float cy, float rad, float a0, float a1 ) { foreach ( float o in new[] { -.95f, .95f } ) foreach ( int pass in new[] { 0, 1, 2 } ) { float q = rad + o + pass * .13f; int n = 12; z += .00012f; for ( int k = 0; k < n; k++ ) { float u = (a0 + (a1 - a0) * k / n) * MathF.PI / 180, v = (a0 + (a1 - a0) * (k + 1) / n) * MathF.PI / 180; Vector3 V( float a, float w ) => new( cx + MathF.Cos( a ) * (q + w), cy + MathF.Sin( a ) * (q + w), z ); Face( "decal_tire_mark_a", new[] { V( u, -.17f ), V( u, .17f ), V( v, .17f ), V( v, -.17f ) }, new Vector2[] { new( 0, k / (float)n ), new( 1, k / (float)n ), new( 1, (k + 1f) / n ), new( 0, (k + 1f) / n ) } ); } } }
	Track( 431, -56, 11.4f, 0, 88 ); Track( 431, -56.8f, 7.2f, 4, 92 ); Track( 374.6f, -45.5f, 7.8f, 95, 190 ); Track( 372, -40, 12, 200, 262 ); Track( 388, -58, 14, 20, 130 ); Track( 402, -66, 12, 60, 170 ); Track( 352, -56, 14, 40, 110 ); Track( 338, -52, 9, 60, 150 );
	foreach ( var (x, y, l, yaw) in new[] { (360.3f, -38.5f, 9f, 90f), (366.6f, -38f, 9f, 88f), (442.2f, -70f, 14f, 90f), (437.8f, -66f, 14f, 90f), (405f, -45f, 14f, 1f), (400f, -49.6f, 14f, 179f), (345f, -48f, 10f, 3f), (455f, -20f, 9f, 88f) } ) { var side = Rotation.FromYaw( yaw ).Left * .95f; foreach ( int s in new[] { -1, 1 } ) for ( int q = 0; q < 2; q++ ) D( "decal_tire_mark_a", x + side.x * s + q * .06f, y + side.y * s + q * .06f, .36f, l, yaw ); }
	z = F + .005f; foreach ( var (x, y, w, l, yaw) in new[] { (358f, -28f, 1.9f, 9f, 86f), (367f, -26f, 1.9f, 9f, 98f), (334f, -29f, 1.9f, 7f, 92f) } ) { z += .0006f; Flat( "decal_tire_mark_a", new( x, y, z ), w, l, yaw ); } foreach ( var (x, y, w) in new[] { (331f, -22f, 1.4f), (340f, -22.2f, 1.2f), (320.6f, -13f, 2.2f), (352f, -14f, 1.6f), (371f, -21f, 1.8f) } ) { z += .0006f; Flat( "decal_stain_a", new( x, y, z ), w, w, w * 90 ); }
} );
// east side: waste and scrap by the closed shutter's far end
Put( "skip", new( 389.8f, -5.2f, G ), 0, gYard ); Put( "metal_wheely_bin", new( 385.4f, -8.9f, G + .02f ), 0, gYard ); Put( "metalwheelybin03", new( 385.4f, -7.3f, G + .02f ), 4, gYard ); Put( WHEELIE, new( 384.4f, -10.9f, G ), 0, gYard ); Put( "scrap_block", new( 389.6f, -5.2f, G + .45f ), 8, gYard, .8f ); In( "Timber", () => { for ( int k = 0; k < 24; k++ ) Box( WOOD, new( 384 + k * .4f, -2.6f, G + .1f ), new( 384.36f + k * .4f, -2.56f, G + 1.9f ) ); foreach ( float z in new[] { .5f, 1.5f } ) Box( WOOD, new( 384, -2.56f, G + z ), new( 393.6f, -2.5f, G + z + .1f ) ); for ( int k = 0; k < 5; k++ ) Box( WOOD, new( 384 + k * 2.37f, -2.56f, G ), new( 384.1f + k * 2.37f, -2.46f, G + 1.95f ) ); } );
// steel stock and pallets in the west yard next to shutter 1
In( "Timber", () => { foreach ( float x in new[] { 314.2f, 316.6f } ) for ( int k = 0; k < 6; k++ ) Box( WOOD, new( x - .06f, -58 + k * 2.6f, G ), new( x + .06f, -56.4f + k * 2.6f, G + .12f ) ); } );
foreach ( var (y, id) in new[] { (-57.2f, "square_metal_stack"), (-54.6f, "pipe_stack"), (-52f, "square_metal_stack2"), (-49.4f, "square_metal_stack_flat"), (-46.8f, "sheet_stack"), (-44.2f, "pipe_stack") } ) foreach ( float d in new[] { -.45f, 0, .42f } ) Put( id, new( 315.4f, y + d * (id == "sheet_stack" ? .95f : .7f), G + .12f ), 90, gYard );
for ( int k = 0; k < 3; k++ ) for ( int h = 0; h < 5 + k * 2; h++ ) Put( PALLET, new( 313.2f + R( -.04f, .04f ), -66 + k * 2.1f, G + h * .171f ), R( -3, 3 ), gYard, .85f );
Put( "ibc_water_tank", new( 313.2f, -70.2f, G ), 0, gYard ); Put( "ibc_water_tank", new( 313.2f, -71.9f, G ), 180, gYard ); Put( "bulkbaga2", new( 315.4f, -70.3f, G ), 30, gYard ); Put( "bulkbaga2", new( 315.3f, -71.9f, G ), 75, gYard ); foreach ( float y in new[] { -60.2f, -73.6f } ) foreach ( float x in new[] { 312.7f, 315.2f, 317.6f } ) Put( JERSEY, new( x, y, G ), 0, gYard );
Put( GRIT, new( 340.6f, Y0 - .75f, G + .02f ), -90, gYard ); Put( "signageassemblypoint02", new( 311.0f, -78, G + 1.7f ), 0, gYard, 2.5f );
// electricity intake kiosk in its own fenced pen, north-west
Put( CABL, new( 313.2f, -20f, G ), 0, gYard ); Put( "street_cabinet_medium", new( 313.2f, -18.4f, G ), 0, gYard ); Put( "dangersign02", new( 313.48f, -20f, G + 1.1f ), 0, gYard );
// lamp posts, arms over the yard
foreach ( var (x, y, yaw) in new[] { (330f, -84.8f + .9f, 90f), (370.4f, -82.9f, 90f), (419f, -83.2f, 90f), (430.2f, -55.6f, 180f), (472.4f, -40f, 180f), (472.4f, -12f, 180f), (311.5f, -62f, 0f), (420f, -1.0f, -90f), (396f, -1.0f, -90f) } ) { Put( "street_lamp_short", new( x, y, G ), yaw, gYard ); }
foreach ( var (x, y) in new[] { (370.4f, -80.2f), (419f, -80.4f) } ) Lamp( new( x, y, G + 6.8f ), 14, new Color( 1f, .84f, .60f ) * 1.2f, gYard );
// ---- perimeter fence, open sliding gate, gate signs
{
	// steel palisade: open pales, so the site reads through it at any distance
	const float S = 3.2512f; float fx = 310.72f, fy = -84.72f; int nx = 50, ny = 26; float g0 = fx + 38 * S, g1 = fx + 42 * S, fb = G - .10f;
	for ( int k = 0; k < nx; k++ ) { float x = fx + (k + .5f) * S; if ( k is < 38 or > 41 ) Put( "metal_fence_panel", new( x, fy, fb ), 0, gYard ); Put( "metal_fence_panel", new( x, fy + ny * S, fb ), 180, gYard ); }
	for ( int k = 0; k < ny; k++ ) { Put( "metal_fence_panel", new( fx, fy + (k + .5f) * S, fb ), -90, gYard ); Put( "metal_fence_panel", new( fx + nx * S, fy + (k + .5f) * S, fb ), 90, gYard ); }
	for ( int k = 0; k <= nx; k++ ) { if ( k is < 38 or > 42 ) Put( "metal_fence_post", new( fx + k * S, fy + .05f, fb ), 0, gYard ); Put( "metal_fence_post", new( fx + k * S, fy + ny * S - .05f, fb ), 180, gYard ); } for ( int k = 1; k < ny; k++ ) { Put( "metal_fence_post", new( fx + .05f, fy + k * S, fb ), -90, gYard ); Put( "metal_fence_post", new( fx + nx * S - .05f, fy + k * S, fb ), 90, gYard ); }
	In( "Yard steel", () =>
	{
		foreach ( float x in new[] { g0, g1 } ) Box( MP, new( x - .11f, fy - .11f, G - .3f ), new( x + .11f, fy + .11f, G + 2.75f ) ); float a = g1 + .3f, b = g1 + 11.6f, y = fy + .28f; foreach ( float z in new[] { .18f, 2.3f } ) Stick( MP, new( a, y, G + z ), new( b, y, G + z ), .08f, .1f ); for ( float x = a; x <= b + .01f; x += .1413f ) Stick( MP, new( x, y, G + .2f ), new( x, y, G + 2.42f ), .022f, .022f ); for ( int k = 0; k <= 4; k++ ) { float x = a + (b - a) * k / 4; Stick( MP, new( x, y, G + .18f ), new( x, y, G + 2.3f ), .08f, .08f ); if ( k < 4 ) Stick( MP, new( x, y, G + .2f ), new( x + (b - a) / 4, y, G + 2.28f ), .03f, .04f ); }
		Box( MP, new( g0 - .1f, y - .03f, G - .05f ), new( b, y + .03f, G + .012f ) ); Box( MP, new( g1 + .35f, y + .25f, G ), new( g1 + .95f, y + .65f, G + .85f ) );
	} );
	Put( S5, new( g0 - .7f, fy - .5f, G - .1f ), -90, gYard ); Put( STOP, new( 445.3f, fy + 1.1f, G ), 90, gYard ); Put( "warehousenoticesign", new( g0 - 3.0f, fy - .07f, G + 1.5f ), -90, gYard, 1.5f ); Put( "noparkingsign03", new( g1 + 2.6f, fy - .07f, G + 1.5f ), -90, gYard, 1.3f ); Put( "cctvsign01", new( g1 + 4.6f, fy - .07f, G + 1.5f ), -90, gYard, 1.6f ); foreach ( float x in new[] { g0 + .35f, g1 - .35f } ) Bollard( new( x, fy - .7f, G - .05f ) );
	// tenant board outside the gate
	In( "Sign board", () => { Box( MP, new( 427.6f, -86.3f, G + .8f ), new( 431.6f, -86.2f, G + 2.9f ) ); } ); In( "Yard steel", () => { foreach ( float x in new[] { 427.9f, 431.3f } ) Box( MP, new( x - .05f, -86.2f, G - .4f ), new( x + .05f, -86.1f, G + 2.95f ) ); Box( MP, new( 427.55f, -86.34f, G + 2.88f ), new( 431.65f, -86.16f, G + 2.95f ) ); } );
	Text( "FOUNDRY GATE", new( 429.6f, -86.32f, G + 2.52f ), -90, .40f, C( .95f, .95f, .92f ), gYard ); Text( "INDUSTRIAL ESTATE", new( 429.6f, -86.32f, G + 2.15f ), -90, .25f, C( .93f, .70f, .16f ), gYard ); Text( "Unit 1   Ironvale Fabrication", new( 429.6f, -86.32f, G + 1.68f ), -90, .2f, C( .92f, .92f, .9f ), gYard, 500 ); Text( "Unit 2   Bay to let, 36 x 26 m", new( 429.6f, -86.32f, G + 1.36f ), -90, .2f, C( .92f, .92f, .9f ), gYard, 500 );
}
// weeds collect at the fence line and behind the containers
for ( int k = 0; k < 46; k++ ) { bool side = k % 3 == 0; float x = side ? (k % 2 == 0 ? 310.55f : 473.45f) : R( 312, 472 ), y = side ? R( -83, -2 ) : (k % 2 == 0 ? -84.45f : -.1f); if ( x > 430 && x < 460 && y < -80 ) continue; Put( k % 4 == 0 ? "tall_weed_1" : "grass_weeds_01", new( x, y, 36.5f ), side ? 0 : 90, gYard, R( .7f, 1.2f ), null, false ); }

// ---- emit
int meshes = 0;
foreach ( var (k, b) in batch )
{
	cancellationToken.ThrowIfCancellationRequested(); float cell = b.f.Count > 2500 ? 33 : 90;
	foreach ( var g in b.f.GroupBy( q => ((int)MathF.Floor( (q.p[0].x - 310) / cell ), b.f.Count > 6000 ? (int)MathF.Floor( (q.p[0].y + 90) / 45 ) : 0) ) ) foreach ( var part in g.Chunk( 5000 ) ) { faces.Clear(); faces.AddRange( part ); Flush( k, b.p, b.solid, b.smooth, b.t, b.shadow ); meshes++; }
}
return new { faceTotal, meshes, objects = root.GetAllObjects( true ).Count(), lamps = root.GetComponentsInChildren<PointLight>().Count(), seconds = clock.Elapsed.TotalSeconds };
