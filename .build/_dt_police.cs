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

#line 1 "dt_police.cs"
// Downtown block C2R1: Ironvale Police Headquarters, sally port and secure yard, motor pool garage, Capitol Avenue shops.
// Local block coordinates: x east and y north from the headquarters' south-west corner (world -392, -80). Frames: a runs right along a wall seen from outside, d is outward.
const float OX = -392, OY = -80;
const string S = "models/sbox/", MS = "materials/sbox/";
const string BRICK = "wall_brick_e", BRICK_R = "wall_brick_d", BRICK_P = "wall_brick_paint_02", PRE = "conc_pol_pnt_01", AGG = "concrete_aggregate", STONE = MS + "wall/block_c.vmat", PLAIN = "floor_painted_asphalt", TRIM = PRE, METAL = "metal_painted_c", CARPET = PLAIN,
	PLASTER = MS + "wall/concrete_painted_a.vmat", SMOOTH = MS + "ceiling/ceiling_plaster_01.vmat", GLASS = MS + "glass/glass_a.vmat", DARKGLASS = "glass_a", FROST = "glass_opaque_a", BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", CONCR = "concrete_pol_01",
	WOOD = MS + "trimsheets/wood/wood_trim_polished.vmat", BOARDS = "woodenflooringc", SLATE = "floor_tile_02", WHITETILE = "floortilec", CEIL = MS + "ceiling/ceiling_tiles_a.vmat", EMIT = MS + "fx/light_100.vmat", MESHM = "wired_glass_a", GRAVEL = "floor_gravel_a", CORR = "corrugated_roof_a", OLDBOARDS = "woodenflooringa";
await Mats( BRICK, BRICK_R, BRICK_P, PRE, AGG, STONE, PLAIN, METAL, PLASTER, SMOOTH, GLASS, DARKGLASS, FROST, BITUMEN, ASPH, PAVER, CONCR, WOOD, BOARDS, SLATE, WHITETILE, CEIL, EMIT, MESHM, GRAVEL, CORR, OLDBOARDS );
const string CHAIR = S + "office/office_chair/office_chair.vmdl", MCHAIR = S + "home/metal_chair/metal_chair.vmdl", MON = S + "office/computer_monitor_01/computer_monitor_01.vmdl", KEYB = S + "office/computer_keyboard/computer_keyboard.vmdl", PCU = S + "office/computer_drive_unit/computer_drive_unit.vmdl", LOCK = S + "industrial/lockers/locker_group_01.vmdl",
	TABLE = S + "home/wooden_table_02/wooden_table_02.vmdl", CTABLE = S + "home/cafeteria_table/cafeteria_table.vmdl", CBENCH = S + "home/cafeteria_bench/cafeteria_bench.vmdl", WC = S + "bathroom/toilet/toilet_02.vmdl", WCA = S + "bathroom/toilet_a/toilet_a.vmdl", BASIN = S + "bathroom/sink/sink_03.vmdl", SINK = S + "bathroom/sink/sink_01.vmdl", EXT = S + "industrial/fire_extinguisher/fire_extinguisher.vmdl",
	CCTV = S + "street/cctv/cctv.vmdl", TV = S + "home/tv/tv.vmdl", SOFA = S + "home/upholstered_sofa/upholstered_sofa.vmdl", ARM = S + "home/upholstered_armchair/upholstered_armchair.vmdl", CLOCK = S + "home/clock_01/clock_01.vmdl", BOX1 = S + "warehouse/cardboard_carton_01/cardboard_carton_01.vmdl", BOX2 = S + "warehouse/cardboard_carton_02/cardboard_carton_02.vmdl", REG = S + "shop/cash_register/cash_register.vmdl", LAMPD = S + "office/desk_lamp/desk_lamp.vmdl",
	FS = S + "doors/doorframes/doorframe_single.vmdl", FM = S + "doors/doorframes/doorframe_metal_single.vmdl", FD = S + "doors/doorframes/doorframe_metal_double.vmdl", INST = S + "doors/door_metal_a/door_metal_a.vmdl", STEEL = S + "doors/door_metal_b/door_metal_b.vmdl", OFF = "wooden_door_01d", SEC = "metaldoor04a", SECL = S + "street/security_light/security_light.vmdl", BINS = S + "street/wheelie_bin/wheelie_bin.vmdl", PIC1 = S + "home/picture_frame_01/picture_frame_01.vmdl", PIC2 = S + "home/picture_frame_02/picture_frame_02.vmdl",
	TYRE = S + "vehicles/wheels/car_tyre/tyre_with_rim.vmdl", DRUM = S + "warehouse/oil_drums/oil_drum_a.vmdl", COUNTER = S + "kitchen/kitchen_work_counter_04/kitchen_work_counter_04.vmdl", WUNIT = S + "industrial/aircon_unit_wall/aircon_unit_medium_wall.vmdl", BIKE = "bike_frame";
await Models( $@"{CHAIR} {MCHAIR} {MON} {KEYB} {PCU} {LOCK} {TABLE} {CTABLE} {CBENCH} {WC} {WCA} {BASIN} {SINK} {EXT} {CCTV} {TV} {SOFA} {ARM} {CLOCK} {BOX1} {BOX2} {REG} {LAMPD} {FS} {FM} {FD} {INST} {STEEL} {OFF} {SEC} {SECL} {BINS} {PIC1} {PIC2} {TYRE} {DRUM} {COUNTER} {WUNIT} {BIKE}
metaldoor03a oak_tree_3 office_desk wooden_desk_01 cabinetb cabinet_a3 modern_shelving_a6 weapon_crate weapon_crate_stacka storage_plastic_box_01 bench_plastic toolchest vista_car vista_van vista_pickup fridge microwave tablerounda aircon_unit_large_128x64_a aircon_unit_large_64x64_a satellite_dish2 electricalindustrialpanel1 electricalmeter
{S}industrial/roof_vents/roof_vent_1.vmdl {S}industrial/roof_vents/roof_vent_2.vmdl {S}industrial/roof_vents/roof_vent_4.vmdl metalwheelybin02 step_ladder_02 consumerunit bollard_classic paint_can" );
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.8f; repeat[SLATE] = 3.2f; repeat[WOOD] = 2; repeat[PRE] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[AGG] = 3.2f;
var root = Root( "Downtown Police" ); Vector3 L( float x, float y, float z ) => new( x + OX, y + OY, z ); Vector2 W( float x, float y ) => new( x + OX, y + OY );

// ---------- grouped geometry: "building|style" ----------
Color C( float r, float g, float b ) => new( r, g, b );
var styles = new Dictionary<string, (Color c, float smooth, bool solid)>
{
	["base"] = (Color.White, 0, true), ["brick"] = (C( .92f, .86f, .80f ), 0, true), ["buff"] = (C( .80f, .68f, .50f ), 0, true), ["buffrear"] = (C( .60f, .50f, .37f ), 0, true), ["pre"] = (C( .80f, .76f, .68f ), 0, true), ["agg"] = (C( .86f, .80f, .72f ), 0, true), ["greystone"] = (C( .62f, .61f, .58f ), 0, true), ["conc"] = (C( .72f, .71f, .68f ), 0, true), ["yard"] = (C( .62f, .61f, .58f ), 0, true),
	["white"] = (C( .86f, .85f, .82f ), 0, true), ["cwall"] = (C( .93f, .90f, .82f ), 0, true), ["cell"] = (C( .72f, .78f, .74f ), 0, true), ["grey"] = (C( .50f, .53f, .56f ), 0, true), ["sage"] = (C( .62f, .70f, .62f ), 0, true), ["tan"] = (C( .74f, .62f, .46f ), 0, true), ["blind"] = (C( .72f, .69f, .60f ), 0, true), ["void"] = (C( .02f, .022f, .025f ), 0, false),
	["navy"] = (C( .035f, .07f, .16f ), 0, true), ["carpet"] = (C( .13f, .20f, .30f ), 0, true), ["carpetg"] = (C( .24f, .27f, .27f ), 0, true), ["terrazzo"] = (C( .80f, .78f, .74f ), 0, true), ["vinyl"] = (C( .78f, .80f, .76f ), 0, true), ["cloth"] = (C( .10f, .19f, .34f ), 0, true), ["cork"] = (C( .52f, .36f, .20f ), 0, true), ["map"] = (C( .55f, .64f, .52f ), 0, true), ["paper"] = (C( .95f, .94f, .90f ), 0, false),
	["bronze"] = (C( .13f, .11f, .09f ), 0, true), ["black"] = (C( .045f, .045f, .05f ), 0, true), ["alu"] = (C( .80f, .81f, .83f ), 0, true), ["steel"] = (C( .36f, .39f, .41f ), 0, true), ["green"] = (C( .06f, .13f, .10f ), 0, true), ["oxide"] = (C( .30f, .07f, .045f ), 0, true), ["cream"] = (C( .80f, .76f, .66f ), 0, true), ["yellow"] = (C( .85f, .55f, .06f ), 0, true), ["gold"] = (C( .72f, .50f, .14f ), 30, true),
	["glass"] = (Color.White, 0, true), ["pipe"] = (C( .42f, .43f, .43f ), 40, true), ["bars"] = (C( .30f, .34f, .36f ), 40, true), ["darkpipe"] = (C( .07f, .075f, .08f ), 40, true), ["cord"] = (C( .03f, .03f, .03f ), 40, false), ["flagblue"] = (C( .03f, .08f, .26f ), 60, false), ["flagred"] = (C( .45f, .05f, .05f ), 60, false),
	["emit"] = (C( 1f, .97f, .90f ), 0, false), ["red"] = (C( 1f, .07f, .03f ), 0, false), ["blue"] = (C( .05f, .2f, 1f ), 0, false), ["paint"] = (C( .92f, .92f, .88f ), 0, false), ["paintblue"] = (C( .1f, .22f, .5f ), 0, false), ["joint"] = (C( .30f, .29f, .27f ), 0, false), ["walk"] = (C( .60f, .59f, .56f ), 0, true), ["wood"] = (C( .80f, .66f, .5f ), 0, true), ["redpipe"] = (C( .55f, .05f, .03f ), 40, true),
	["pad"] = (C( .11f, .17f, .27f ), 0, true), ["card"] = (C( .62f, .47f, .30f ), 0, true),
};

var buckets = new Dictionary<string, List<(string, Vector3[], Vector2[])>>(); string bld = "A";
void B( string style ) { var k = bld + "|" + style; if ( !buckets.TryGetValue( k, out var l ) ) buckets[k] = l = new(); faces = l; }

(Vector3 o, Vector3 u, Vector3 n) Fr( float x, float y, float nx, float ny ) => (new Vector3( x + OX, y + OY, 0 ), new Vector3( -ny, nx, 0 ), new Vector3( nx, ny, 0 ));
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
// Model door and frame in a 1.42 x 2.845 opening. Leaf stands at `open` degrees; using it swings it shut (closed doors are 0).
void DoorAt( float x, float y, float z, float yaw, string leaf, string frame, float open, Color? tint = null )
{
	Put( frame, L( x, y, z ), yaw, doors, 1, null, true, tint ); var side = Rotation.FromYaw( yaw ).Left; var g = Put( leaf, L( x, y, z ) + side * .607f, yaw + open, doors, 1, null, true, tint );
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
void Top( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, L( x0, y0, z ), L( x1, y0, z ), L( x1, y1, z ), L( x0, y1, z ) );
void Under( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, L( x0, y1, z ), L( x1, y1, z ), L( x1, y0, z ), L( x0, y0, z ) );
void Holed( Action<float, float, float, float> q, float x0, float x1, float y0, float y1, float hx0, float hx1, float hy0, float hy1 ) { if ( hy0 > y0 ) q( x0, x1, y0, hy0 ); if ( y1 > hy1 ) q( x0, x1, hy1, y1 ); if ( hx0 > x0 ) q( x0, hx0, hy0, hy1 ); if ( x1 > hx1 ) q( hx1, x1, hy0, hy1 ); }
void Skirt( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, string st = "white" ) { B( st ); OB( f, PLAIN, a0, a1, 0, .018f, z, z + .13f ); }
void Troffer( float x, float y, float z, bool lamp, float radius = 6.5f, float power = 1.3f )
{
	B( "alu" ); var f = Fr( x, y, 0, -1 ); OB( f, PLAIN, -.62f, .62f, -.32f, .32f, z - .03f, z ); B( "emit" ); OB( f, EMIT, -.57f, .57f, -.27f, .27f, z - .034f, z - .028f ); if ( lamp ) Lamp( L( x, y, z - .55f ), radius, new Color( 1f, .95f, .86f ) * power, root );
}
void Downpipe( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z0, float z1, string st = "pipe" )
{
	B( st ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .09f, z1 ), .05f ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .26f, z0 + .03f ), .05f ); for ( float z = z0 + 1.2f; z < z1; z += 2.4f ) { Tube( METAL, At( f, a, .09f, z ), At( f, a, .09f, z + .07f ), .062f ); OB( f, METAL, a - .08f, a + .08f, 0, .03f, z, z + .07f ); }
	OB( f, METAL, a - .17f, a + .17f, .0f, .24f, z1, z1 + .28f );
}
void Coping( Vector2[] path, float z, string st, string mat, float t = .35f, float over = .06f, bool closed = false ) { B( st ); Sweep( mat, new Vector2[] { new( -t - over, z ), new( over, z ), new( over, z + .09f ), new( -t / 2, z + .13f ), new( -t - over, z + .09f ), new( -t - over, z ) }, path, closed ); }
const float DH = 2.845f, HW = .711f;   // rough opening for the door kit


// ---------- block helpers ----------
GameObject P( string id, float x, float y, float z, float yaw, float scale = 1, Color? tint = null, bool solid = true ) => Put( id, L( x, y, z ), yaw, root, scale, null, solid, tint );
(float, float, float, float) Dr( float c, float z ) => (c - HW, c + HW, z, z + DH);
void PH( float y, float xa, float xb, float z0, float z1, string sS, string sN, params (float a, float b, float lo, float hi)[] ops ) => Wall( Fr( xa, y - .1f, 0, -1 ), xb - xa, z0, z1, .2f, PLAIN, PLAIN, sS, sN, ops.Select( o => (o.a - xa, o.b - xa, o.lo, o.hi) ).ToArray() );
void PV( float x, float ya, float yb, float z0, float z1, string sE, string sW, params (float a, float b, float lo, float hi)[] ops ) => Wall( Fr( x + .1f, ya, 1, 0 ), yb - ya, z0, z1, .2f, PLAIN, PLAIN, sE, sW, ops.Select( o => (o.a - ya, o.b - ya, o.lo, o.hi) ).ToArray() );
void DrH( float x, float y, float z, string leaf, float open, Color? t = null ) => DoorAt( x, y, z, 90, leaf, leaf == OFF ? FS : FM, open, t );
void DrV( float x, float y, float z, string leaf, float open, Color? t = null ) => DoorAt( x, y, z, 0, leaf, leaf == OFF ? FS : FM, open, t );
void Dado( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, string st, params (float a, float b)[] gaps ) { float at = a0; foreach ( var g in gaps.Append( (a: a1, b: a1) ) ) { B( st ); OB( f, PLAIN, at, g.a, 0, .014f, z, z + 1.1f ); B( "black" ); OB( f, PLAIN, at, g.a, 0, .02f, z, z + .1f ); at = g.b; } }
void Lights( float z, params (float x, float y)[] at ) { foreach ( var (x, y) in at ) Troffer( x, y, z, false ); }
void Lit( float x, float y, float z, float r, float p, bool warm = false ) => Lamp( L( x, y, z ), r, (warm ? new Color( 1f, .82f, .58f ) : new Color( 1f, .95f, .86f )) * p, root );
void Bars( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z0, float z1, float gap = .125f, float r = .0125f )
{
	int n = Math.Max( 1, (int)MathF.Round( (a1 - a0) / gap ) ); for ( int i = 1; i < n; i++ ) { float a = a0 + (a1 - a0) * i / n; Tube( METAL, At( f, a, d, z0 ), At( f, a, d, z1 ), r, -1, 6, false ); }
	foreach ( float z in new[] { z0, z0 + (z1 - z0) * .47f, z1 - .06f } ) OB( f, METAL, a0, a1, d - .02f, d + .02f, z, z + .06f ); OB( f, METAL, a0, a0 + .05f, d - .025f, d + .025f, z0, z1 ); OB( f, METAL, a1 - .05f, a1, d - .025f, d + .025f, z0, z1 );
}
// Sliding barred door or gate: drawn open or shut, one press moves it to the other place.
void Slide( string name, (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z0, float z1, float shift, bool open, string st, Action<(Vector3 o, Vector3 u, Vector3 n), float, float, float> draw )
{
	faces = new(); float s = open ? shift : 0; draw( f, a0 + s, a1 + s, d ); var k = new GameObject( true, name ); k.Parent = doors; k.WorldPosition = At( f, a0 + s, d, z0 ) * U; var m = Flush( "Leaf", k, true, 0, styles[st].c ); m.Static = false; var p = m.GameObject.WorldPosition; k.WorldPosition = At( f, a0 + s, d, z0 ) * U; m.GameObject.WorldPosition = p;
	var c = k.Components.Create<Sandbox.Mapping.Door>(); c.Mode = Sandbox.Mapping.Door.DoorMode.Sliding; c.SlideOffset = f.u * (open ? -shift : shift) * U; c.Speed = 60; c.AutoClose = false; c.OpenAwayFromPlayer = false; doorCount++;
}
void CellDoor( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z, float shift, bool open ) => Slide( "Cell door", f, a0, a1, d, z, z + 2.3f, shift, open, "bars", ( g, p, q, e ) => { Bars( g, p, q, e, z + .02f, z + 2.3f, .12f ); OB( g, METAL, p, p + .2f, e - .05f, e + .05f, z + .95f, z + 1.25f ); } );
void Stair( float xa, float xb, float ys, float yEnd, int dir, float z, int n, float r )
{
	int h = n / 2; const float tr = .28f; float run = (h - 1) * tr, w = (xb - xa - .3f) / 2, zl = z + h * r, wd = xb - xa, y1 = ys + dir * run;
	if ( dir > 0 ) { Flight( Fr( xa, ys, 0, -1 ), 0, w, z, h, r, tr, CONCR, "conc" ); Flight( Fr( xb, y1, 0, 1 ), 0, w, zl, h, r, tr, CONCR, "conc" ); B( "conc" ); OB( Fr( xa, yEnd, 0, -1 ), CONCR, 0, wd, 0, yEnd - y1, zl - .2f, zl - .001f ); }
	else { Flight( Fr( xb, ys, 0, 1 ), 0, w, z, h, r, tr, CONCR, "conc" ); Flight( Fr( xa, y1, 0, -1 ), 0, w, zl, h, r, tr, CONCR, "conc" ); B( "conc" ); OB( Fr( xa, y1, 0, -1 ), CONCR, 0, wd, 0, y1 - yEnd, zl - .2f, zl - .001f ); }
	float x1 = dir > 0 ? xa + w + .04f : xb - w - .04f, x2 = dir > 0 ? xb - w - .04f : xa + w + .04f; B( "black" ); Rail( L( x1, ys, z + r * .5f ), L( x1, y1, zl - r * .5f ), 1f, .28f ); Rail( L( x2, y1, zl + r * .5f ), L( x2, ys, z + n * r - r * .5f ), 1f, .28f );
	float hw = dir > 0 ? xa + .07f : xb - .07f; Tube( METAL, L( hw, ys, z + .95f + r ), L( hw, y1, zl + .95f ), .02f, -1, 8 );
}
void Roller( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, float t, float drop = .3f )
{	// rolled-up shutter: guides, coil box behind the head, last slats and bottom bar
	B( "alu" ); foreach ( float a in new[] { a0 - .1f, a1 } ) OB( f, METAL, a, a + .1f, -.02f, .07f, z0 - .05f, z1 ); OB( f, METAL, a0 - .1f, a1 + .1f, -.02f, .07f, z1, z1 + .14f ); OB( f, METAL, a0 - .12f, a1 + .12f, -t - .5f, -t, z1 - .02f, z1 + .5f );
	for ( float z = z1 - drop; z < z1 - .01f; z += .1f ) { FQ( f, METAL, V3( a0, -.16f, z ), V3( a1, -.16f, z ), V3( a1, -.12f, z + .05f ), V3( a0, -.12f, z + .05f ) ); FQ( f, METAL, V3( a0, -.12f, z + .05f ), V3( a1, -.12f, z + .05f ), V3( a1, -.16f, z + .1f ), V3( a0, -.16f, z + .1f ) ); FQ( f, METAL, V3( a1, -.17f, z ), V3( a0, -.17f, z ), V3( a0, -.17f, z + .1f ), V3( a1, -.17f, z + .1f ) ); } OB( f, METAL, a0, a1, -.19f, -.11f, z1 - drop - .08f, z1 - drop );
	B( "yellow" ); foreach ( float a in new[] { a0 - .45f, a1 + .45f } ) Tube( METAL, At( f, a, .4f, z0 - .1f ), At( f, a, .4f, z0 + 1.05f ), .08f, -1, 12 );
}
void Star( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z, float r, int pts, string st )
{	// seven-point badge with a raised centre
	B( st ); var c = At( f, a, d + r * .16f, z ); Vector3 Q( int i ) { float t = MathF.PI / 2 + i * MathF.PI / pts, q = i % 2 == 0 ? r : r * .62f; return At( f, a + MathF.Cos( t ) * q, d, z + MathF.Sin( t ) * q ); } for ( int i = 0; i < pts * 2; i++ ) Face( METAL, new[] { c, Q( i ), Q( i + 1 ) } );
	for ( int i = 0; i < pts; i++ ) { var q = Q( i * 2 ); Tube( METAL, q, q + f.n * r * .06f, r * .07f, -1, 8 ); }
	B( "navy" ); Tube( METAL, At( f, a, d, z ), At( f, a, d + r * .2f, z ), r * .42f, -1, 24 ); B( st ); Tube( METAL, At( f, a, d, z ), At( f, a, d + r * .235f, z ), r * .2f, -1, 16 );
}
void Desk( float x, float y, float z, float yaw, bool pc = false, float jit = 0 )
{
	var q = Rotation.FromYaw( yaw ); var f = q.Forward; var l = q.Left; P( "office_desk", x, y, z, yaw ); P( MON, x - f.x * .12f + l.x * .35f, y - f.y * .12f + l.y * .35f, z + .81f, yaw - 8, 1, null, false ); B( "tan" ); OB( (L( x, y, 0 ), l, f), PLAIN, .08f, .56f, .2f, .37f, z + .81f, z + .835f ); P( CHAIR, x + f.x * 1.0f + l.x * .2f, y + f.y * 1.0f + l.y * .2f, z, yaw + 180 + jit );
	B( "paper" ); var g = (L( x, y, 0 ) - Vector3.Up * 0, l, f); OB( g, PLAIN, -.75f, -.45f, .0f, .21f, z + .812f, z + .83f ); OB( g, PLAIN, -.4f, -.19f, .1f, .4f, z + .812f, z + .822f ); if ( pc ) P( PCU, x - l.x * .6f, y - l.y * .6f, z, yaw, 1, null, false );
}
void Shelf( float x, float y, float z, float yaw, int boxes, string st = "card" )
{	// steel archive rack 1.85 m wide, 2.1 m tall, with boxes; (x, y) is the back centre, facing yaw
	var q = Rotation.FromYaw( yaw ); var f = (L( x, y, 0 ), q.Left, q.Forward); B( "steel" ); foreach ( float a in new[] { -.95f, .91f } ) foreach ( float d in new[] { .02f, .44f } ) OB( f, METAL, a, a + .04f, d, d + .04f, z, z + 2.1f ); var rnd = new Random( (int)(x * 31 + y * 17) ); for ( int s = 0; s < 4; s++ ) { float h = z + .12f + s * .62f; B( "steel" ); OB( f, METAL, -.95f, .95f, .02f, .48f, h - .03f, h ); B( st ); for ( float a = -.88f; a < .6f && boxes > 0; a += .44f ) if ( rnd.NextDouble() < .82 ) { float w = .36f + (float)rnd.NextDouble() * .04f; OB( f, PLAIN, a, a + w, .06f, .45f, h, h + .2f + (float)rnd.NextDouble() * .16f ); boxes--; } }
}
void Notice( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z, float w, float h, int sheets, string st = "cork" )
{
	B( "wood" ); OB( f, WOOD, a - w / 2 - .04f, a + w / 2 + .04f, 0, .03f, z - h / 2 - .04f, z + h / 2 + .04f ); B( st ); OB( f, PLAIN, a - w / 2, a + w / 2, .03f, .034f, z - h / 2, z + h / 2 ); B( "paper" ); var r = new Random( (int)(a * 91 + z * 7) ); for ( int i = 0; i < sheets; i++ ) { float pw = .14f + (float)r.NextDouble() * .1f, ph = pw * 1.35f, px = a - w / 2 + .06f + (w - pw - .12f) * ((i % 5) + .5f * (float)r.NextDouble()) / 4.5f, pz = z - h / 2 + .05f + (h - ph - .1f) * (float)r.NextDouble(); OB( f, PLAIN, px, px + pw, .034f, .037f + i * .0006f, pz, pz + ph ); }
}
void Car( string id, float x, float y, float z, float yaw, Color? tint, bool police, float len, float wid, float hgt, float roof )
{
	P( id, x, y, z, yaw, 1, tint, false ); var g = new GameObject( true, "Vehicle body" ); g.Parent = root; g.WorldPosition = L( x, y, z ) * U; g.WorldRotation = Rotation.FromYaw( yaw ); g.Tags.Add( "world" ); foreach ( var (c, s) in new[] { (new Vector3( 0, 0, hgt * .33f ), new Vector3( len, wid, hgt * .5f )), (new Vector3( roof, 0, hgt * .72f ), new Vector3( len * .45f, wid * .86f, hgt * .5f )) } ) { var b = g.Components.Create<BoxCollider>(); b.Center = c * U; b.Scale = s * U; b.Static = true; }
	if ( !police ) return; var q = Rotation.FromYaw( yaw ); var f = (L( x, y, 0 ), q.Left, q.Forward); B( "black" ); OB( f, METAL, -.56f, .56f, roof - .14f, roof + .14f, z + hgt, z + hgt + .05f ); B( "red" ); OB( f, PLAIN, .06f, .54f, roof - .12f, roof + .12f, z + hgt + .05f, z + hgt + .14f ); B( "blue" ); OB( f, PLAIN, -.54f, -.06f, roof - .12f, roof + .12f, z + hgt + .05f, z + hgt + .14f );
	foreach ( int s in new[] { -1, 1 } ) Text( "POLICE", L( x, y, z + hgt * .46f ) + q.Left * s * (wid / 2 + .012f) + q.Forward * -.1f, q.Left * s, .19f, new Color( .03f, .06f, .2f ) );
}

// ================= Ironvale Police Headquarters: 50 x 35 m, three storeys =================
const float F = 43.2f, L2 = 47.6f, L3 = 51.6f, R = 55.6f, CG = 46.5f, CU = 50.6f, T = .35f, HX = 50, HY = 35;
{
	bld = "X"; var fs = Fr( 0, 0, 0, -1 ); var fe = Fr( HX, 0, 1, 0 ); var fn = Fr( HX, HY, 0, 1 ); var fw = Fr( 0, HY, -1, 0 );
	var ops = new List<(float a0, float a1, float z0, float z1)>[4]; for ( int i = 0; i < 4; i++ ) ops[i] = new(); var fr = new[] { fs, fe, fn, fw }; var ln = new[] { HX, HY, HX, HY };
	var jobs = new List<(int f, float a0, float a1, float z0, float z1, int panes, int kind)>(); void Op( int f, float a0, float a1, float z0, float z1, int panes, int kind ) { ops[f].Add( (a0, a1, z0, z1) ); jobs.Add( (f, a0, a1, z0, z1, panes, kind) ); }
	for ( int f = 0; f < 4; f++ ) for ( int i = 0; i < (int)(ln[f] / 5); i++ ) foreach ( float l in new[] { L2, L3 } )
	{
		float c = 5 * i + 2.5f; if ( f == 0 && i == 7 || f == 3 && i == 0 || f == 1 && l == L2 && i >= 2 && i <= 4 || f == 2 && i == 9 ) continue; Op( f, c - 1.75f, c + 1.75f, l + .9f, l + 2.85f, 3, 0 );
	}
	foreach ( int i in new[] { 0, 1, 2 } ) Op( 0, 5 * i + .8f, 5 * i + 4.2f, F + 1.95f, F + 2.95f, 3, i == 2 ? 1 : 0 ); foreach ( int i in new[] { 3, 4, 5, 6, 8, 9 } ) Op( 0, 5 * i + .8f, 5 * i + 4.2f, F + .95f, F + 2.95f, 3, 0 ); Op( 0, 36.7f, 38.3f, 44.4f, 54.4f, 1, 3 );
	foreach ( int i in new[] { 0, 1, 5, 6 } ) Op( 1, 5 * i + .8f, 5 * i + 4.2f, F + .95f, F + 2.95f, 3, 0 ); ops[1].Add( (10.5f, 24.5f, F, 50.5f) );
	foreach ( int i in new[] { 0, 1, 2 } ) Op( 2, 5 * i + .8f, 5 * i + 4.2f, F + 1.95f, F + 2.95f, 3, 0 ); ops[2].Add( Dr( 50 - 6.25f, F ) ); ops[2].Add( Dr( 50 - 30.5f, F ) );
	Op( 3, 35 - 28.4f + .9f, 35 - 25.4f, F + 1.95f, F + 2.95f, 2, 1 ); Op( 3, 35 - 24.2f, 35 - 20.8f, F + 1.95f, F + 2.95f, 3, 1 ); Op( 3, 35 - 17.1f, 35 - 15.5f, F + .95f, F + 2.95f, 1, 0 ); foreach ( float y in new[] { 0f, 5f } ) Op( 3, 35 - y - 4.1f, 35 - y - .9f, F + 1.95f, F + 2.95f, 3, 0 ); Op( 3, 1.7f, 3.3f, 44.4f, 54.4f, 1, 3 );
	for ( int i = 0; i < 4; i++ ) Wall( fr[i], ln[i], 42.4f, R, T, BRICK, PLAIN, "brick", "cwall", ops[i].ToArray() );
	foreach ( var (fi, a0, a1, z0, z1, panes, kind) in jobs )
	{
		var f = fr[fi]; if ( kind == 3 ) { B( "bronze" ); OB( f, PLAIN, a0, a1, -.24f, -.14f, z0, z0 + .08f ); OB( f, PLAIN, a0, a1, -.24f, -.14f, z1 - .08f, z1 ); foreach ( float a in new[] { a0, (a0 + a1) / 2 - .035f, a1 - .07f } ) OB( f, PLAIN, a, a + .07f, -.24f, -.12f, z0, z1 ); foreach ( float z in new[] { 45.27f, 46.6f, 47.85f, 49.47f, 50.9f, 52.1f, 53.47f } ) OB( f, PLAIN, a0, a1, -.23f, -.13f, z, z + .12f ); B( "glass" ); OB( f, GLASS, a0, a1, -.194f, -.188f, z0, z1 ); B( "pre" ); foreach ( float a in new[] { a0 - .35f, a1 } ) OB( f, PRE, a, a + .35f, 0, .3f, F - .4f, R - .9f ); OB( f, PRE, a0, a1, -.05f, .2f, z0 - .9f, z0 ); continue; }
		Win( f, a0, a1, z0, z1, "bronze", kind == 1 ? FROST : GLASS, panes, false, .2f ); B( "pre" ); OB( f, PRE, a0 - .1f, a1 + .1f, -.08f, .12f, z0 - .12f, z0 );
		if ( z0 > L2 ) { OB( f, PRE, a0 - .1f, a1 + .1f, 0, .34f, z1, z1 + .14f ); B( "agg" ); OB( f, AGG, a0, a1, 0, .07f, z0 - 1.3f, z0 - .12f ); } else OB( f, PRE, a0 - .1f, a1 + .1f, 0, .1f, z1, z1 + .14f );
		if ( kind == 1 || z1 - z0 < 1.2f && z0 < L2 ) { B( "bars" ); for ( float a = a0 + .14f; a < a1; a += .16f ) Tube( METAL, At( f, a, -.07f, z0 ), At( f, a, -.07f, z1 ), .011f, -1, 6, false ); }
		else { int h = (int)(MathF.Abs( a0 * 7.3f + z0 * 5.1f + fi * 3 ) * 10) % 5; if ( h < 3 ) { B( "blind" ); float zb = z1 - .06f - (z1 - z0) * new[] { .22f, .5f, .34f }[h]; OB( f, PLAIN, a0 + .06f, a1 - .06f, -.325f, -.322f, zb, z1 - .03f ); } }
	}
	// structure read on the outside: precast piers, floor bands, plinth, deep splayed crown
	for ( int f = 0; f < 4; f++ )
	{
		int n = (int)(ln[f] / 5); B( "pre" ); for ( int i = 0; i <= n; i++ ) { float a = 5 * i, w0 = i == 0 ? 0 : a - .4f, w1 = i == n ? a : a + .4f; if ( i == 0 || i == n ) { w0 = i == 0 ? -.44f : a - .5f; w1 = i == 0 ? .5f : a + .44f; } if ( f == 1 && (i == 3 || i == 4) ) continue; if ( f == 2 && i is 3 or 4 or 5 && f == 2 && a > 14.6f && a < 24.4f ) { OB( fr[f], PRE, w0, w1, 0, .45f, 47.75f, R - .9f ); continue; } OB( fr[f], PRE, w0, w1, 0, .45f, F - .6f, R - .9f ); OB( fr[f], PRE, w0 - .05f, w1 + .05f, 0, .52f, F - .6f, F + .5f ); }
		foreach ( float l in new[] { L2 - .42f, L3 - .42f } ) for ( int i = 0; i < n; i++ ) { if ( f == 1 && i >= 2 && i <= 4 && l < 48 || f == 0 && i == 7 || f == 3 && i == 0 ) continue; OB( fr[f], PRE, 5 * i + .4f, 5 * i + 4.6f, 0, .16f, l, l + .3f ); }
		for ( int i = 0; i < n; i++ ) { if ( f == 1 && i >= 2 && i <= 4 || f == 2 && (i >= 3 && i <= 4 || i == 8) ) continue; OB( fr[f], PRE, 5 * i + .4f, 5 * i + 4.6f, 0, .1f, F - .6f, F + .42f ); }
	}
	B( "pre" ); Sweep( PRE, new Vector2[] { new( 0, R - .95f ), new( .5f, R - .95f ), new( 1.0f, R - .3f ), new( 1.0f, R + 1.0f ), new( -.35f, R + 1.0f ), new( -.35f, R - .1f ) }, new[] { W( 0, 0 ), W( HX, 0 ), W( HX, HY ), W( 0, HY ) }, true );
	B( "joint" ); for ( int f = 0; f < 4; f++ ) for ( float a = 2.5f; a < ln[f]; a += 2.5f ) OB( fr[f], PLAIN, a - .012f, a + .012f, .99f, 1.004f, R - .3f, R + 1f ); B( "bronze" ); Sweep( METAL, new Vector2[] { new( 1.0f, R + 1.0f ), new( 1.03f, R + .92f ), new( 1.05f, R + .92f ), new( 1.05f, R + 1.04f ), new( -.4f, R + 1.04f ), new( -.4f, R + .95f ) }, new[] { W( 0, 0 ), W( HX, 0 ), W( HX, HY ), W( 0, HY ) }, true );
	// entrance front: two-storey glazed hall, free piers, canopy and sign slab above the crown
	Shop( fe, 10.5f, 24.5f, F, F + 3.35f, 15.9f, 19.1f, 0, 0, "bronze", PRE, "pre", 0, 100 ); Screen( fe, 10.5f, 24.5f, -.18f, F + 3.35f, 50.5f, 0, 48.6f, 8, "bronze", PRE, "pre" );
	B( "pre" ); foreach ( float a in new[] { 15f, 20f } ) { OB( fe, PRE, a - .4f, a + .4f, .1f, .75f, F - .6f, R - .9f ); OB( fe, PRE, a - .46f, a + .46f, .06f, .81f, F - .6f, F + .3f ); } OB( fe, PRE, 10.4f, 24.6f, 0, .5f, 50.5f, R - .95f );
	OB( fe, PRE, 9.4f, 25.6f, 0, 1.72f, 46.72f, 47.75f ); B( "bronze" ); OB( fe, METAL, 9.36f, 25.64f, 0, 1.76f, 47.75f, 47.81f ); B( "alu" ); OB( fe, METAL, 9.6f, 25.4f, .1f, 1.6f, 46.69f, 46.72f ); B( "emit" ); foreach ( float a in new[] { 11.2f, 13.4f, 16.2f, 18.8f, 21.6f, 23.8f } ) OB( fe, EMIT, a - .12f, a + .12f, .95f, 1.19f, 46.683f, 46.691f );
	Text( "IRONVALE POLICE HEADQUARTERS", At( fe, 17.5f, 1.735f, 47.25f ), fe.n, .56f, new Color( .05f, .07f, .12f ), "Poppins", 700 );
	B( "pre" ); OB( fe, PRE, 10.2f, 24.8f, -.7f, 1.12f, R - .3f, R + 3.0f ); B( "bronze" ); OB( fe, METAL, 10.14f, 24.86f, -.76f, 1.18f, R + 3.0f, R + 3.08f ); B( "navy" ); OB( fe, PLAIN, 10.6f, 24.4f, 1.12f, 1.16f, R + .1f, R + 2.6f ); Star( fe, 12.4f, 1.17f, R + 1.35f, 1.0f, 7, "gold" ); Text( "POLICE", At( fe, 18.6f, 1.19f, R + 1.35f ), fe.n, 1.35f, new Color( .93f, .93f, .9f ), "Poppins", 800 );
	Text( "CITY OF IRONVALE  ·  PUBLIC SAFETY BUILDING  ·  1978", At( fs, 27.5f, 1.015f, R + .35f ), fs.n, .42f, new Color( .22f, .19f, .15f ), "Poppins", 600 );
	// blank north bays: louvres, services
	B( "steel" ); foreach ( float a in new[] { 27.5f, 32.5f, 37.5f } ) { OB( fn, METAL, a - 1.1f, a + 1.1f, 0, .06f, F + 2.0f, F + 3.0f ); for ( int i = 0; i < 8; i++ ) FQ( fn, METAL, V3( a - 1f, .15f, F + 2.06f + i * .115f ), V3( a + 1f, .15f, F + 2.06f + i * .115f ), V3( a + 1f, .06f, F + 2.16f + i * .115f ), V3( a - 1f, .06f, F + 2.16f + i * .115f ) ); }
	Put( "electricalindustrialpanel1", At( fn, 41.6f, .02f, F + 1.5f ), 90, root ); foreach ( float a in new[] { 40.6f, 40.2f } ) Put( "electricalmeter", At( fn, a - .2f, .02f, F + 1.5f ), 90, root, 1.2f ); B( "pipe" ); Tube( METAL, At( fn, 41.6f, .07f, F + 1.8f ), At( fn, 41.6f, .07f, L2 - .5f ), .035f, -1, 8 ); Downpipe( fn, 15.0f - 1.2f, F, R - 1.4f ); Downpipe( fn, 34.2f, F, R - 1.4f ); Downpipe( fw, 9.2f, F, R - 1.4f ); Downpipe( fw, 24.2f, F, R - 1.4f );
	DrH( 6.25f, HY - T / 2, F, SEC, 100, new Color( .3f, .36f, .45f ) ); DrH( 30.5f, HY - T / 2, F, INST, 100 ); B( "pre" ); OB( fn, PRE, 42.8f, 44.7f, 0, 1.1f, F + 3.05f, F + 3.2f ); Text( "STAFF ONLY", At( fn, 43.75f, 1.11f, F + 3.125f ), fn.n, .09f, new Color( .05f, .07f, .12f ) ); Put( SECL, At( fn, 42.3f, 0, F + 3.4f ), 0, root );
	foreach ( var (f, a, z) in new[] { (fe, 9.7f, 46.2f), (fn, 45.3f, 46.9f), (fs, .7f, 47.0f), (fn, 14.4f, 46.9f) } ) Put( CCTV, At( f, a, .5f, z ), 0, root, 1.3f, Rotation.LookAt( f.n ) );
}
cancellationToken.ThrowIfCancellationRequested();
{	// ---------- floors, ceilings, cores ----------
	bld = "G"; B( "vinyl" ); Top( WHITETILE, .1f, 35, 15, 17.5f, F ); Top( WHITETILE, 5, 7.5f, 17.5f, 34.98f, F ); Top( WHITETILE, .1f, 5, 17.5f, 28, F ); B( "terrazzo" ); Top( AGG, 35, 49.98f, 10, 25, F ); B( "carpet" ); Top( CARPET, 15, 35, .1f, 15, F ); B( "carpetg" ); Top( CARPET, .1f, 15, .1f, 15, F ); Top( CARPET, 40, 49.9f, .1f, 10, F ); Top( CARPET, 35, 49.9f, 25, 34.9f, F ); B( "conc" ); Top( CONCR, 7.5f, 35, 17.5f, 34.98f, F ); Top( CONCR, 35, 40, .1f, 10, F ); Top( CONCR, .1f, 5, 28, 34.9f, F );
	B( "base" ); foreach ( var (a, b, c, d) in new[] { (.1f, 35f, .1f, 17.5f), (.1f, 7.5f, 17.5f, 28f), (5f, 7.5f, 28f, 34.9f), (25f, 35f, 17.5f, 34.9f), (40f, 49.9f, .1f, 10f), (35f, 42.5f, 10f, 25f), (35f, 49.9f, 25f, 34.9f), (7.5f, 25f, 28f, 34.9f) } ) Under( CEIL, a, b, c, d, CG ); B( "white" ); Under( SMOOTH, 7.5f, 25, 17.5f, 28, CG ); Under( SMOOTH, 35, 40, 5.6f, 10, L2 - .2f ); Under( SMOOTH, .1f, 5, 28, 29.85f, L2 - .2f );
	bld = "U"; B( "vinyl" ); Top( WHITETILE, .1f, 35, 15, 17.5f, L2 ); Top( WHITETILE, .1f, 5, 17.5f, 28, L2 ); Top( WHITETILE, 35, 42.5f, 10, 25, L2 ); Top( WHITETILE, .1f, 15, .1f, 15, L2 ); B( "carpet" ); Top( CARPET, 15, 35, .1f, 15, L2 ); Top( CARPET, 35, 49.9f, 25, 34.9f, L2 ); B( "base" ); Top( BOARDS, 40, 49.9f, .1f, 10, L2 ); B( "conc" ); Top( CONCR, 5, 35, 17.5f, 34.9f, L2 ); Top( CONCR, 35, 40, 5.6f, 10, L2 ); Top( CONCR, .1f, 5, 28, 29.85f, L2 );
	B( "base" ); foreach ( var (a, b, c, d) in new[] { (.1f, 35f, .1f, 28f), (5f, 35f, 28f, 34.9f), (35f, 49.9f, 10f, 34.9f), (40f, 49.9f, .1f, 10f) } ) Under( CEIL, a, b, c, d, CU ); B( "white" ); Under( SMOOTH, 35, 40, 5.6f, 10, L3 - .2f ); Under( SMOOTH, .1f, 5, 28, 29.85f, L3 - .2f );
	B( "white" ); OB( Fr( 42.5f, 10, 1, 0 ), SMOOTH, .1f, 14.9f, -.3f, .02f, CG - .1f, L2 + .06f ); B( "black" ); Rail( L( 42.42f, 10.1f, L2 + .06f ), L( 42.42f, 24.9f, L2 + .06f ), 1.05f, .13f );
	bld = "T"; B( "conc" ); foreach ( var (a, b, c, d) in new[] { (.1f, 35f, .1f, 28f), (5f, 35f, 28f, 34.9f), (35f, 49.9f, 10f, 34.9f), (40f, 49.9f, .1f, 10f), (35f, 40f, 5.6f, 10f), (.1f, 5f, 28f, 29.85f) } ) { B( "conc" ); Top( CONCR, a, b, c, d, L3 ); if ( b - a < 5.1f && d - c < 5 ) continue; B( "white" ); Under( SMOOTH, a, b, c, d, R - .25f ); }
	bld = "R"; B( "base" ); foreach ( var (a, b, c, d) in new[] { (.1f, 35f, .1f, 28f), (5f, 35f, 28f, 34.9f), (35f, 49.9f, 10f, 34.9f), (40f, 49.9f, .1f, 10f), (35f, 40f, 5.6f, 10f), (.1f, 5f, 28f, 29.85f) } ) Top( BITUMEN, a, b, c, d, R );
	bld = "S"; foreach ( float z in new[] { L2, L3, R } ) { B( "conc" ); OB( Fr( 35, 5.6f, 0, -1 ), CONCR, .1f, 4.9f, -.12f, -.002f, z - .2f, z - .002f ); OB( Fr( 5, 29.85f, 0, 1 ), CONCR, .1f, 4.9f, -.12f, -.002f, z - .2f, z - .002f ); }
	foreach ( var (z, n, r) in new[] { (F, 26, 4.4f / 26), (L2, 24, 4f / 24), (L3, 24, 4f / 24) } ) { Stair( 35.1f, 39.9f, 5.6f, T, -1, z, n, r ); Stair( T, 4.9f, 29.85f, HY - T, 1, z, n, r ); }
	var dA = new[] { Dr( 37.5f, F ), Dr( 37.5f, L2 ), Dr( 37.5f, L3 ) }; PH( 10, 35, 40, F - .05f, R, "cwall", "cwall", dA ); foreach ( float z in new[] { F, L2, L3 } ) DrH( 37.5f, 10, z, "metaldoor03a", 95 ); PV( 40, 0, 10, F - .05f, R, "cwall", "cwall" ); PV( 35, 0, 10, F - .05f, R, "cwall", "cwall" );
	PV( 5, 28, 35, F - .05f, R, "cwall", "cwall", Dr( 28.95f, F ) ); DrV( 5, 28.95f, F, "metaldoor03a", -95 ); PH( 28, 0, 5, F - .05f, R, "cwall", "cwall", Dr( 2.5f, L2 ), Dr( 2.5f, L3 ) ); foreach ( float z in new[] { L2, L3 } ) DrH( 2.5f, 28, z, "metaldoor03a", -95 );
	int fl = 1; foreach ( float z in new[] { F, L2, L3 } ) { Text( $"{fl}", L( 39.2f, 9.885f, z + 1.9f ), new Vector3( 0, -1, 0 ), .4f, new Color( .1f, .16f, .3f ) ); Text( $"{fl++}", L( 4.3f, 28.115f, z + 1.9f ), new Vector3( 0, 1, 0 ), .4f, new Color( .1f, .16f, .3f ) ); Troffer( 37.5f, 8, z == F ? L2 - .2f : z == L2 ? L3 - .2f : R - .02f, false ); }
	// roof penthouses over both stairs
	bld = "R"; foreach ( var (x0, x1, y0, y1, south) in new[] { (34.8f, 40.2f, .1f, 10.2f, false), (.1f, 5.2f, 27.8f, 34.9f, true) } )
	{
		float c = south ? 2.5f : 37.5f; var d = Dr( 0, R + .02f ); Wall( Fr( x0, y0, 0, -1 ), x1 - x0, R - .2f, R + 3.1f, .2f, BRICK, SMOOTH, "brick", "cwall", south ? new[] { (c - x0 - HW, c - x0 + HW, d.Item3, d.Item4) } : Array.Empty<(float, float, float, float)>() ); Wall( Fr( x1, y1, 0, 1 ), x1 - x0, R - .2f, R + 3.1f, .2f, BRICK, SMOOTH, "brick", "cwall", south ? Array.Empty<(float, float, float, float)>() : new[] { (x1 - c - HW, x1 - c + HW, d.Item3, d.Item4) } );
		Wall( Fr( x1, y0, 1, 0 ), y1 - y0, R - .2f, R + 3.1f, .2f, BRICK, SMOOTH, "brick", "cwall" ); Wall( Fr( x0, y1, -1, 0 ), y1 - y0, R - .2f, R + 3.1f, .2f, BRICK, SMOOTH, "brick", "cwall" ); DrH( c, south ? y0 + .1f : y1 - .1f, R + .02f, SEC, south ? -100 : 100, new Color( .3f, .36f, .45f ) );
		B( "white" ); Under( SMOOTH, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, R + 3.02f ); B( "base" ); Top( BITUMEN, x0, x1, y0, y1, R + 3.12f ); Coping( new[] { W( x0, y0 ), W( x1, y0 ), W( x1, y1 ), W( x0, y1 ) }, R + 3.06f, "bronze", METAL, .2f, .1f, true ); Troffer( c, south ? 29.2f : 8, R + 3.02f, false );
	}
	B( "black" ); Rail( L( 37.4f, 5.62f, R ), L( 39.9f, 5.62f, R ) ); Rail( L( T, 29.83f, R ), L( 2.6f, 29.83f, R ) );
}
cancellationToken.ThrowIfCancellationRequested();
{	// ---------- ground floor partitions ----------
	bld = "G"; const float Z = F - .05f, C1 = CG + .05f; string cw = "cwall";
	PH( 10, 40, 50, Z, CU + .05f, cw, cw, Dr( 45, F ), Dr( 41.3f, L2 ) ); DrH( 45, 10, F, OFF, -95 ); DrH( 41.3f, 10, L2, OFF, -95 );
	PH( 25, 35, 50, Z, CU + .05f, cw, cw, Dr( 37.2f, F ), Dr( 37.2f, L2 ) ); DrH( 37.2f, 25, F, SEC, 95 ); DrH( 37.2f, 25, L2, OFF, 95 );
	PV( 35, 10, 25, Z, CU + .05f, cw, cw, Dr( 16.25f, F ), Dr( 16.25f, L2 ) ); DrV( 35, 16.25f, F, SEC, -95 ); DrV( 35, 16.25f, L2, "metaldoor03a", -95 ); PV( 35, 25, 35, Z, CU + .05f, cw, "grey" );
	PH( 15, 0, 15, Z, C1, cw, cw, Dr( 2.5f, F ), Dr( 6.5f, F ), Dr( 10.5f, F ) ); DrH( 2.5f, 15, F, INST, -95 ); DrH( 6.5f, 15, F, OFF, -95 ); DrH( 10.5f, 15, F, INST, -95 );
	var gl = new[] { (15.4f, 18.4f, F + 1, F + 2.5f), (18.7f, 21.7f, F + 1, F + 2.5f), (22.2f, 24.4f, F, F + 2.5f), (24.9f, 28f, F + 1, F + 2.5f), (28.4f, 31.4f, F + 1, F + 2.5f), (31.8f, 34f, F, F + 2.5f) };
	foreach ( var (z, zt) in new[] { (F, C1), (L2, CU + .05f) } ) { bld = z == F ? "G" : "U"; PH( 15, 15, 35, z - .05f, zt, cw, cw, gl.Select( o => (o.Item1, o.Item2, o.Item3 - F + z, o.Item4 - F + z) ).ToArray() ); foreach ( var o in gl ) if ( o.Item3 > F ) Screen( Fr( 0, 15, 0, -1 ), o.Item1, o.Item2, 0, z + 1, z + 2.5f, 0, 0, 2, "bronze", PRE, "pre" ); else { B( "bronze" ); foreach ( float a in new[] { o.Item1, o.Item2 - .05f } ) OB( Fr( 0, 14.9f, 0, -1 ), PLAIN, a, a + .05f, -.22f, .02f, z, z + 2.5f ); OB( Fr( 0, 14.9f, 0, -1 ), PLAIN, o.Item1, o.Item2, -.22f, .02f, z + 2.45f, z + 2.5f ); } }
	bld = "G"; PH( 17.5f, 0, 35, Z, C1, cw, cw, (5.1f, 7.4f, F, F + 2.7f), Dr( 27.2f, F ) ); DrH( 27.2f, 17.5f, F, INST, 95 );
	PV( 15, 0, 15, Z, C1, cw, cw, Dr( 4.5f, F ) ); DrV( 15, 4.5f, F, OFF, -95 ); PH( 9, 0, 15, Z, C1, cw, cw ); PV( 5, 9, 15, Z, C1, "grey", cw, (10.6f, 13.2f, F + 1.1f, F + 2.1f) ); PV( 8, 9, 15, Z, C1, cw, "grey", (10.6f, 13.2f, F + 1.1f, F + 2.1f) );
	foreach ( float x in new[] { 5f, 8f } ) { B( "black" ); var f = Fr( x, 0, 1, 0 ); foreach ( var (a, b, lo, hi) in new[] { (10.55f, 13.25f, 1.05f, 1.11f), (10.55f, 13.25f, 2.09f, 2.15f), (10.55f, 10.61f, 1.1f, 2.1f), (13.19f, 13.25f, 1.1f, 2.1f) } ) OB( f, PLAIN, a, b, -.115f, .115f, F + lo, F + hi ); B( "glass" ); OB( f, DARKGLASS, 10.6f, 13.2f, -.006f, .006f, F + 1.1f, F + 2.1f ); }
	PV( 5, 17.5f, 28, Z, C1, cw, cw, Dr( 19.2f, F ) ); DrV( 5, 19.2f, F, "metaldoor03a", -95 );
	PV( 7.5f, 17.5f, 35, Z, C1, "cell", cw, (22.4f, 23.6f, F, F + 2.35f), Dr( 31.6f, F ) ); DrV( 7.5f, 31.6f, F, INST, 95 );
	PV( 25, 17.5f, 35, Z, C1, cw, "cell", (22.4f, 23.6f, F, F + 2.35f), Dr( 31.6f, F ) ); DrV( 25, 31.6f, F, INST, -95 ); PH( 28, 7.5f, 25, Z, C1, "cell", "grey" ); PV( 15, 28, 35, Z, C1, "grey", "grey" );
	Dado( Fr( 0, 17.4f, 0, -1 ), .4f, 34.9f, F, "navy", (5.1f, 7.4f), (26.4f, 28f) ); Dado( Fr( 35, 15.1f, 0, 1 ), 20.1f, 34.6f, F, "navy", (23.7f, 25.3f), (27.7f, 29.3f), (31.7f, 33.3f) ); Dado( Fr( 5.1f, 17.6f, 1, 0 ), 0, 17, F, "navy", (.85f, 2.4f), (10.55f, 12.15f) ); Dado( Fr( 7.4f, 34.6f, -1, 0 ), 0, 17, F, "navy", (2.2f, 3.8f), (10.95f, 12.25f) );
	// ---------- cell block ----------
	bld = "C"; var south = Fr( 0, 21.6f, 0, 1 ); var north = Fr( 0, 24.4f, 0, -1 ); // south row a = -x, north row a = x
	foreach ( float x in new[] { 16.25f, 19.17f, 22.08f } ) PV( x, 17.5f, 21.62f, Z, C1, "cell", "cell" ); foreach ( float x in new[] { 10.417f, 13.333f, 16.25f, 19.167f, 22.083f } ) PV( x, 24.38f, 28, Z, C1, "cell", "cell" );
	int cell = 1; void Front( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d0, float shift, bool open, string no )
	{	// barred front with a sliding gate and a steel header
		B( "bars" ); if ( d0 - a0 > .1f ) Bars( f, a0, d0, 0, F, F + 2.36f ); if ( a1 - d0 - 1.1f > .1f ) Bars( f, d0 + 1.1f, a1, 0, F, F + 2.36f ); OB( f, METAL, a0, a1, -.04f, .13f, F + 2.36f, F + 2.5f ); B( "cell" ); OB( f, SMOOTH, a0, a1, -.05f, .05f, F + 2.5f, C1 ); CellDoor( f, d0, d0 + 1.1f, .085f, F, shift, open ); Text( no, At( f, d0 + .55f, .06f, F + 2.8f ), f.n, .22f, new Color( .1f, .14f, .2f ) );
	}
	void Bunk( float x, float y, float len, bool upper ) { foreach ( float z in upper ? new[] { .45f, 1.55f } : new[] { .45f } ) { var f = Fr( x, y, 0, -1 ); B( "steel" ); OB( f, METAL, 0, .78f, -len, 0, F + z - .06f, F + z ); B( "pad" ); OB( f, PLAIN, .03f, .75f, -len + .03f, -.03f, F + z, F + z + .1f ); OB( f, PLAIN, .1f, .68f, -len + .06f, -len + .42f, F + z + .1f, F + z + .17f ); B( "steel" ); foreach ( float d in new[] { -len + .1f, -.16f } ) OB( f, METAL, .7f, .76f, d, d + .06f, z < 1 ? F : F + .45f, F + z - .06f ); } }
	var nx = new[] { 7.6f, 10.417f, 13.333f, 16.25f, 19.167f, 22.083f, 24.9f }; for ( int i = 0; i < 6; i++ ) { float a = nx[i] + (i == 0 ? 0 : .1f), b = nx[i + 1] - (i == 5 ? 0 : .1f); Front( north, a, b, b - 1.15f, -1.15f, i % 2 == 1, $"{cell++}" ); Bunk( a, 25.8f, 2.05f, i % 2 == 0 ); P( WC, b - .5f, 27.42f, F, -90 ); P( BASIN, b - 1.2f, 27.9f, F, -90 ); }
	var sx = new[] { 16.35f, 19.17f, 22.08f, 24.9f }; for ( int i = 0; i < 3; i++ ) { float a = sx[i] + (i == 0 ? 0 : .1f), b = sx[i + 1] - (i == 2 ? 0 : .1f); Front( south, -b, -a, -a - 1.15f, -1.15f, i != 1, $"{cell++}" ); Bunk( b - .78f, 17.62f, 2.05f, i == 1 ); P( WC, a + .5f, 18.1f, F, 90 ); P( BASIN, a + 1.2f, 17.6f, F, 90 ); }
	Front( south, -16.15f, -7.6f, -12.4f, -1.15f, true, "HOLDING" ); B( "steel" ); OB( Fr( 7.6f, 17.6f, 0, 1 ), METAL, -8.4f, -1.4f, 0, .45f, F + .42f, F + .47f ); for ( float x = 9.2f; x < 16; x += 1.65f ) OB( Fr( x, 17.6f, 0, 1 ), METAL, -.05f, .05f, .05f, .4f, F, F + .42f ); P( WC, 8.1f, 18.1f, F, 90 ); P( BASIN, 7.6f, 19.6f, F, 0 );
	Slide( "Cell block gate", Fr( 25.15f, 0, 1, 0 ), 22.4f, 23.6f, 0, F, F + 2.35f, 1.25f, true, "bars", ( g, p, q, e ) => { Bars( g, p, q, e, F + .02f, F + 2.35f, .12f ); OB( g, METAL, p, p + .2f, e - .05f, e + .05f, F + .95f, F + 1.25f ); } ); Slide( "Cell block gate", Fr( 7.35f, 0, -1, 0 ), -23.6f, -22.4f, 0, F, F + 2.35f, 1.25f, true, "bars", ( g, p, q, e ) => { Bars( g, p, q, e, F + .02f, F + 2.35f, .12f ); OB( g, METAL, p, p + .2f, e - .05f, e + .05f, F + .95f, F + 1.25f ); } );
	B( "yellow" ); Top( PLAIN, 7.6f, 24.9f, 21.9f, 21.98f, F + .004f ); Top( PLAIN, 7.6f, 24.9f, 24.02f, 24.1f, F + .004f ); Text( "CELL BLOCK", L( 25.12f, 23, F + 2.75f ), new Vector3( 1, 0, 0 ), .24f, new Color( .1f, .14f, .2f ) ); Text( "CELL BLOCK", L( 7.38f, 23, F + 2.75f ), new Vector3( -1, 0, 0 ), .24f, new Color( .1f, .14f, .2f ) );
	Lights( CG, (10.5f, 23), (16.2f, 23), (21.9f, 23) ); foreach ( float x in new[] { 9f, 11.9f, 14.8f, 17.7f, 20.6f, 23.5f } ) { B( "emit" ); OB( Fr( x, 26.4f, 0, -1 ), EMIT, -.3f, .3f, -.08f, .08f, CG - .05f, CG - .002f ); } foreach ( float x in new[] { 11f, 17.7f, 20.6f, 23.5f } ) OB( Fr( x, 19.4f, 0, -1 ), EMIT, -.3f, .3f, -.08f, .08f, CG - .05f, CG - .002f );
	Put( CCTV, L( 7.65f, 21.9f, 45.9f ), 0, root );
}
cancellationToken.ThrowIfCancellationRequested();
{	// ---------- ground floor rooms ----------
	bld = "G"; var ink = new Color( .07f, .1f, .18f ); var pale = new Color( .93f, .93f, .9f );
	// lobby: front desk, badge wall, seating
	var dk = Fr( 38.4f, 17.7f, 1, 0 ); B( "wood" ); OB( dk, WOOD, 0, 5.6f, -.12f, 0, F + .1f, F + 1.1f ); OB( dk, WOOD, -.06f, 5.66f, -.62f, .1f, F + 1.1f, F + 1.15f ); B( "black" ); OB( dk, PLAIN, .03f, 5.57f, -.1f, -.03f, F, F + .1f ); B( "navy" ); for ( int i = 0; i < 4; i++ ) OB( dk, PLAIN, .12f + i * 1.38f, 1.34f + i * 1.38f, 0, .02f, F + .22f, F + .98f ); B( "white" ); OB( dk, PLAIN, .05f, 5.55f, -.75f, -.12f, F + .74f, F + .78f ); B( "wood" ); foreach ( float a in new[] { 0f, 5.5f } ) OB( dk, WOOD, a, a + .1f, -.78f, -.12f, F, F + 1.1f );
	B( "alu" ); for ( int i = 0; i <= 4; i++ ) OB( dk, METAL, i * 1.39f, i * 1.39f + .04f, -.03f, .01f, F + 1.15f, F + 2.15f ); OB( dk, METAL, 0, 5.6f, -.03f, .01f, F + 2.15f, F + 2.19f ); B( "glass" ); for ( int i = 0; i < 4; i++ ) OB( dk, GLASS, i * 1.39f + .04f, i * 1.39f + 1.39f, -.013f, -.007f, F + 1.32f, F + 2.15f );
	foreach ( float y in new[] { 19.1f, 21.9f } ) { P( MON, 37.95f, y, F + .78f, 180, .85f, null, false ); P( KEYB, 37.72f, y, F + .78f, 180, 1, null, false ); P( CHAIR, 36.8f, y + .1f, F, 12 ); } Text( "RECEPTION", At( dk, 2.8f, .025f, F + .6f ), dk.n, .24f, pale );
	var bk = Fr( 35.1f, 17.6f, 1, 0 ); B( "wood" ); OB( bk, WOOD, .1f, 7.1f, 0, .04f, F + .1f, CG - .05f ); Star( bk, 1.3f, .045f, F + 2.2f, .55f, 7, "gold" ); Text( "IRONVALE POLICE", At( bk, 4.4f, .06f, F + 2.4f ), bk.n, .34f, new Color( .95f, .9f, .74f ) ); Text( "SERVICE  ·  INTEGRITY  ·  VALLEY", At( bk, 4.4f, .06f, F + 1.92f ), bk.n, .13f, new Color( .95f, .9f, .74f ) );
	for ( int i = 0; i < 6; i++ ) P( MCHAIR, 42.6f + i * .68f, 24.45f, F, -90 ); P( "bench_plastic", 47.9f, 11.1f, F, 90 ); Notice( Fr( 50, 24.9f, 0, -1 ), -4.6f, F + 1.75f, 2.4f, 1.1f, 9 ); Notice( Fr( 50, 10.1f, 0, 1 ), 2.1f, F + 1.75f, 1.6f, 1.1f, 6 );
	Text( "RECORDS & PERMITS", L( 45, 10.12f, F + 3.05f ), new Vector3( 0, 1, 0 ), .17f, ink ); Text( "STAIRS  ·  ALL FLOORS", L( 37.5f, 10.12f, F + 3.05f ), new Vector3( 0, 1, 0 ), .13f, ink ); Text( "DISPATCH", L( 37.2f, 24.88f, F + 3.05f ), new Vector3( 0, -1, 0 ), .17f, ink ); Text( "AUTHORISED PERSONNEL", L( 35.12f, 16.25f, F + 3.05f ), new Vector3( 1, 0, 0 ), .1f, ink );
	Star( Fr( 50, 24.9f, 0, -1 ), -4.2f, .01f, 48.9f, .9f, 7, "gold" ); Text( "TO THOSE WHO SERVED", L( 45.8f, 24.88f, 47.5f ), new Vector3( 0, -1, 0 ), .24f, ink, "Georgia" ); B( "navy" ); OB( Fr( 43.9f, 17.5f, 0, -1 ), PLAIN, 0, 4.6f, -1.1f, 1.1f, F + .001f, F + .012f );
	Lights( CG, (37, 12.2f), (40.5f, 12.2f), (37, 21), (40.5f, 17.5f), (40.5f, 22.5f) ); Lights( CU, (45, 13), (45, 17.5f), (45, 22), (48, 15), (48, 20) );
	// records and permits
	var rc = Fr( 40.2f, 6.3f, 0, 1 ); B( "wood" ); OB( rc, WOOD, -9.4f, -1.4f, -.5f, 0, F + 1.02f, F + 1.07f ); B( "tan" ); OB( rc, PLAIN, -9.4f, -1.4f, -.42f, -.06f, F, F + 1.02f ); for ( int i = 0; i < 3; i++ ) { P( MON, 43 + i * 2.6f, 6.0f, F + 1.07f, -90, .8f, null, false ); P( CHAIR, 43 + i * 2.6f, 4.9f, F, 90 + i * 9 ); } foreach ( float x in new[] { 41.4f, 43.4f } ) Shelf( x, T + .02f, F, 90, 14 ); for ( int i = 0; i < 5; i++ ) P( "cabinetb", 40.35f, 1.0f + i * .47f, F, 0 ); Text( "PERMITS   REPORTS   LOST PROPERTY", L( 45, 5.88f, F + .55f ) + new Vector3( 0, .43f, 0 ), new Vector3( 0, 1, 0 ), .13f, ink ); Lights( CG, (43, 3), (47, 3), (43, 8), (47, 8) );
	// bullpen
	int j = 0; foreach ( float x in new[] { 19.2f, 25.2f, 31.2f } ) foreach ( float y in new[] { 3.6f, 8.4f } ) { Desk( x + .52f, y, F, 0, j % 2 == 0, 7 * j ); Desk( x - .52f, y, F, 180, false, -9 * j++ ); B( "grey" ); OB( Fr( x, y, 1, 0 ), PLAIN, -1, 1, -.02f, .02f, F + .5f, F + 1.35f ); } for ( int i = 0; i < 6; i++ ) P( "cabinetb", 34.65f, 8.2f + i * .47f, F, 180 ); Notice( Fr( 15.1f, 0, 1, 0 ), 9.6f, F + 1.7f, 3f, 1.3f, 12 ); P( CLOCK, 34.9f, 5.2f, F + 2.4f, 180, .3f ); Text( "PATROL DIVISION", L( 15.12f, 9.6f, F + 2.75f ), new Vector3( 1, 0, 0 ), .22f, ink );
	Lights( CG, (18, 3.5f), (22, 3.5f), (28, 3.5f), (32, 3.5f), (18, 8.5f), (22, 8.5f), (28, 8.5f), (32, 8.5f), (20, 12.8f), (25, 12.8f), (30, 12.8f), (4, 16.25f), (12, 16.25f), (20, 16.25f), (28, 16.25f), (33, 16.25f), (6.25f, 21), (6.25f, 27), (6.25f, 32.5f) );
	// briefing room
	B( "white" ); var wb = Fr( T, 4.7f, 1, 0 ); OB( wb, PLAIN, -1.9f, 1.9f, 0, .03f, F + .85f, F + 1.85f ); B( "alu" ); OB( wb, METAL, -1.95f, 1.95f, 0, .05f, F + .8f, F + .85f ); OB( wb, METAL, -1.95f, 1.95f, 0, .05f, F + 1.85f, F + 1.88f ); foreach ( var (s, dy, z) in new[] { ("A WATCH  0600 - 1400", .9f, 1.6f), ("B WATCH  1400 - 2200", .9f, 1.4f), ("C WATCH  2200 - 0600", .9f, 1.2f), ("ROUTE 9 SPEED CHECKS", -.95f, 1.5f), ("HARBOUR ROW - FOOT PATROL", -.95f, 1.3f) } ) Text( s, L( T + .035f, 4.7f + dy, F + z ), new Vector3( 1, 0, 0 ), .085f, new Color( .08f, .14f, .4f ), "Poppins", 500 );
	B( "wood" ); var le = Fr( 2.7f, 4.7f, 1, 0 ); OB( le, WOOD, -.35f, .35f, -.25f, .2f, F, F + 1.1f ); OB( le, WOOD, -.42f, .42f, -.32f, .28f, F + 1.1f, F + 1.16f ); foreach ( float x in new[] { 5.6f, 7.2f, 8.8f, 10.4f } ) for ( int i = 0; i < 6; i++ ) P( MCHAIR, x, 1.9f + i * .8f + (i > 2 ? 1.1f : 0), F, 180 + (i * 13 + x * 7) % 11 - 5 ); P( "cabinet_a3", 12.9f, 8.6f, F, -90 ); P( TV, 12.9f, 8.55f, F + .81f, -90 ); Star( Fr( 15, 8.9f, 0, -1 ), -8, .01f, F + 2.2f, .5f, 7, "gold" ); Lights( CG, (3, 3), (3, 6.4f), (7.5f, 3), (7.5f, 6.4f), (12, 3), (12, 6.4f) );
	// interview rooms with observation between
	foreach ( var (x, y) in new[] { (2.6f, 11.8f), (11.4f, 11.8f) } ) { P( TABLE, x, y, F, 0 ); P( MCHAIR, x - .95f, y + .2f, F, 4 ); P( MCHAIR, x + .95f, y - .3f, F, 176 ); P( MCHAIR, x + .95f, y + .45f, F, 190 ); Lights( CG, (x, y) ); B( "steel" ); OB( Fr( x, y, 0, -1 ), METAL, -.12f, .12f, -.06f, .06f, F + .94f, F + .99f ); } Put( CCTV, L( T + .05f, 9.4f, F + 2.7f ), 0, root ); B( "steel" ); OB( Fr( 5.12f, 11.9f, 1, 0 ), METAL, -1.4f, 1.4f, 0, .45f, F + .72f, F + .76f ); P( MON, 5.4f, 12.6f, F + .76f, 0, .8f, null, false ); P( MON, 5.4f, 11.6f, F + .76f, 0, .8f, null, false ); P( CHAIR, 6.4f, 12f, F, 170 ); Lights( CG, (6.5f, 11.8f) );
	Text( "INTERVIEW 1", L( 2.5f, 15.12f, F + 3.05f ), new Vector3( 0, 1, 0 ), .13f, ink ); Text( "OBSERVATION", L( 6.5f, 15.12f, F + 3.05f ), new Vector3( 0, 1, 0 ), .13f, ink ); Text( "INTERVIEW 2", L( 10.5f, 15.12f, F + 3.05f ), new Vector3( 0, 1, 0 ), .13f, ink ); Text( "BRIEFING ROOM", L( 15.12f, 4.5f, F + 3.05f ), new Vector3( 1, 0, 0 ), .15f, ink );
	// locker room with washroom
	for ( int i = 0; i < 2; i++ ) P( LOCK, .62f, 18.1f + i * 1.55f, F, 0, 1, new Color( .55f, .65f, .8f ) ); for ( int i = 0; i < 3; i++ ) P( LOCK, 4.62f, 21.9f + i * 1.55f, F, 180, 1, new Color( .55f, .65f, .8f ) ); P( CBENCH, 2.6f, 22.2f, F, 0 ); PH( 25.2f, 0, 5, F - .05f, CG + .05f, "cwall", "cwall", (3.2f, 4.5f, F, F + 2.4f) ); foreach ( float y in new[] { 26.0f, 27.3f } ) P( WCA, .9f, y, F, 0 ); B( "steel" ); OB( Fr( T, 26.65f, 0, -1 ), METAL, 0, 1.6f, -.02f, .02f, F + .15f, F + 2f ); P( SINK, 4.9f, 27.2f, F, 180 ); P( SINK, 4.9f, 26.4f, F, 180 ); Text( "LOCKERS", L( 5.12f, 19.2f, F + 3.05f ), new Vector3( 1, 0, 0 ), .15f, ink ); Lights( CG, (2.6f, 20), (2.6f, 23.6f), (2.6f, 26.6f) );
	// booking: counter, height chart, holding bench, prints
	var bc = Fr( 28.6f, 24.2f, 1, 0 ); B( "tan" ); OB( bc, PLAIN, 0, 5.4f, -.12f, 0, F, F + 1.15f ); B( "wood" ); OB( bc, WOOD, -.05f, 5.45f, -.6f, .1f, F + 1.15f, F + 1.2f ); B( "white" ); OB( bc, PLAIN, 0, 5.4f, -.8f, -.12f, F + .76f, F + .8f ); B( "tan" ); OB( bc, PLAIN, 0, .1f, -.8f, -.12f, F, F + 1.15f ); OB( bc, PLAIN, 5.3f, 5.4f, -.8f, -.12f, F, F + 1.15f ); foreach ( float y in new[] { 25.6f, 28f } ) { P( MON, 28.2f, y, F + .8f, 180, .85f, null, false ); P( KEYB, 27.95f, y, F + .8f, 180, 1, null, false ); P( CHAIR, 27.1f, y, F, 5 ); } Text( "BOOKING", At( bc, 2.7f, .012f, F + .65f ), bc.n, .3f, ink );
	var hc = Fr( 34.9f, 24, -1, 0 ); B( "white" ); OB( hc, PLAIN, -2.6f, 1.2f, 0, .012f, F, F + 2.3f ); B( "black" ); for ( int i = 0; i < 9; i++ ) { float h = 1.22f + i * .1016f; OB( hc, PLAIN, -2.6f, 1.2f, .012f, .022f, F + h, F + h + (i % 3 == 0 ? .014f : .005f) ); } foreach ( var (s, h) in new[] { ("4'0", 1.24f), ("5'0", 1.545f), ("6'0", 1.85f) } ) foreach ( float a in new[] { -2.3f, .95f } ) Text( s, At( hc, a, .03f, F + h + .06f ), hc.n, .08f, new Color( .05f, .05f, .05f ) );
	B( "steel" ); OB( Fr( 34.9f, 29.4f, -1, 0 ), METAL, -2.6f, 1.6f, 0, .45f, F + .42f, F + .48f ); foreach ( float a in new[] { -2.4f, -.5f, 1.4f } ) OB( Fr( 34.9f, 29.4f, -1, 0 ), METAL, a, a + .06f, .05f, .4f, F, F + .42f ); B( "bars" ); Tube( METAL, L( 34.8f, 27.9f, F + .85f ), L( 34.8f, 31.9f, F + .85f ), .02f, -1, 8 ); P( "wooden_desk_01", 32.8f, 18.1f, F, 90 ); P( MON, 33.2f, 18.05f, F + .86f, 90, .8f, null, false ); B( "black" ); OB( Fr( 32.3f, 18.1f, 0, 1 ), METAL, -.15f, .15f, -.1f, .15f, F + .86f, F + 1.05f ); Notice( Fr( 25.1f, 0, 1, 0 ), 27.4f, F + 1.7f, 1.8f, 1.1f, 8 ); P( "cabinetb", 25.35f, 25.6f, F, 0 ); P( "cabinetb", 25.35f, 26.07f, F, 0 );
	Text( "EVIDENCE", L( 25.12f, 31.6f, F + 3.05f ), new Vector3( 1, 0, 0 ), .16f, ink ); Text( "SALLY PORT", L( 30.5f, 34.63f, F + 3.05f ), new Vector3( 0, -1, 0 ), .16f, ink ); Text( "ARMOURY", L( 7.38f, 31.6f, F + 3.05f ), new Vector3( -1, 0, 0 ), .16f, ink ); Lights( CG, (28, 20.5f), (32, 20.5f), (28, 26), (32, 26), (28, 31.5f), (32, 31.5f) );
	// evidence store
	foreach ( float x in new[] { 16.2f, 18.2f, 20.2f, 22.2f } ) { Shelf( x, 28.12f, F, 90, 14 ); if ( x < 21 ) Shelf( x, 34.63f, F, -90, 12 ); } Shelf( 15.12f, 31.4f, F, 0, 14 ); P( TABLE, 21.2f, 31.3f, F, 90 ); P( BOX2, 20.8f, 31.3f, F + .94f, 20, .7f, null, false ); P( BIKE, 23.2f, 34.2f, F + .35f, 0, 1, null, false ); P( "storage_plastic_box_01", 23.6f, 28.7f, F, 80 ); Lights( CG, (17.5f, 31.4f), (22.3f, 31.4f) );
	// armoury: mesh cage with issue hatch, rifle racks, ammunition
	var ca = Fr( 10.2f, 28.1f, -1, 0 ); B( "bars" ); Bars( ca, -6.55f, -4.9f, 0, F, CG, .14f ); Bars( ca, -3.7f, -2.2f, 0, F, CG, .14f ); Bars( ca, -2.2f, 0, 0, F + 1.1f, CG, .14f ); OB( ca, METAL, -4.9f, -3.7f, -.03f, .03f, F + 2.3f, CG ); B( "steel" ); OB( ca, METAL, -2.2f, 0, -.35f, .35f, F + 1.05f, F + 1.1f ); OB( ca, METAL, -2.2f, 0, -.05f, .05f, F, F + 1.05f ); Slide( "Armoury gate", ca, -4.9f, -3.7f, -.09f, F, F + 2.3f, 1.25f, true, "bars", ( g, p, q, e ) => Bars( g, p, q, e, F + .02f, F + 2.3f, .12f ) );
	void Rifle( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z ) { B( "black" ); OB( f, METAL, a - .012f, a + .012f, .1f, .13f, z + .62f, z + 1.02f ); OB( f, METAL, a - .02f, a + .02f, .08f, .15f, z + .3f, z + .62f ); OB( f, METAL, a - .018f, a + .018f, .15f, .21f, z + .36f, z + .43f ); OB( f, METAL, a - .015f, a + .015f, .15f, .3f, z + .47f, z + .52f ); OB( f, METAL, a - .02f, a + .02f, .06f, .17f, z, z + .22f ); OB( f, METAL, a - .015f, a + .015f, .09f, .13f, z + .2f, z + .32f ); }
	var rk = Fr( 14.9f, 34.5f, -1, 0 ); B( "steel" ); OB( rk, METAL, .3f, 5.9f, 0, .3f, F + .45f, F + .5f ); OB( rk, METAL, .3f, 5.9f, 0, .06f, F + 1.18f, F + 1.26f ); OB( rk, METAL, .3f, 5.9f, 0, .3f, F + 1.75f, F + 1.8f ); foreach ( float a in new[] { .3f, 3.08f, 5.86f } ) OB( rk, METAL, a, a + .04f, 0, .32f, F, F + 2.1f ); for ( int i = 0; i < 18; i++ ) if ( i % 7 != 4 ) Rifle( rk, .55f + i * .3f, F + .5f ); B( "green" ); for ( int i = 0; i < 9; i++ ) OB( rk, METAL, .5f + i * .58f, .9f + i * .58f, .04f, .26f, F + 1.8f, F + 2.0f ); P( "weapon_crate_stacka", 12.6f, 29.0f, F, 90, .8f ); P( "weapon_crate", 11.6f, 34.2f, F, 0 ); P( LOCK, 14, 34.4f, F, -90 ); Lights( CG, (8.8f, 31.6f), (12.6f, 31.6f) );
	// dispatch
	foreach ( float x in new[] { 39.6f, 42.4f, 45.2f } ) { P( "office_desk", x, 33.4f, F, -90 ); foreach ( float dx in new[] { -.42f, .42f } ) P( MON, x + dx, 33.65f, F + .81f, -90 + dx * 30, .95f, null, false ); P( KEYB, x, 33.05f, F + .81f, -90, 1, null, false ); P( CHAIR, x, 32.2f, F, 90 + x ); } B( "map" ); var mp = Fr( 50 - T, 30, -1, 0 ); OB( mp, PLAIN, -.35f, .35f, 0, .03f, F + 1, F + 2.6f ); Desk( 44.5f, 28.4f, F, 180, true ); Notice( Fr( 50, 25.1f, 0, 1 ), 5, F + 1.75f, 3.4f, 1.4f, 0, "map" ); Text( "IRONVALE COUNTY  -  UNIT STATUS", L( 45, 25.16f, F + 2.3f ), new Vector3( 0, 1, 0 ), .11f, ink ); B( "red" ); foreach ( var (dx, z) in new[] { (.4f, 1.5f), (-.9f, 1.9f), (1.2f, 1.3f), (-.2f, 1.75f) } ) OB( Fr( 45 + dx, 25.14f, 0, 1 ), PLAIN, -.03f, .03f, 0, .01f, F + z, F + z + .06f ); P( "cabinetb", 35.4f, 33.5f, F, 0 ); P( "cabinetb", 35.4f, 33f, F, 0 ); Lights( CG, (38, 28), (42.5f, 28), (47, 28), (38, 32), (42.5f, 32), (47, 32) );
	foreach ( var (x, y, w) in new[] { (14.6f, 17.18f, -90f), (35.6f, 10.32f, 90f), (25.32f, 24.4f, 0f) } ) P( EXT, x, y, F + .8f, w );
	// ---------- lamps, ground ----------
	Lit( 45.5f, 17.5f, 48.5f, 12, 1.6f ); Lit( 37.5f, 18, 46, 9, 1.2f ); Lit( 25, 7.5f, 45.9f, 16, 1.9f ); Lit( 6, 7, 46, 11, 1.4f ); Lit( 3.8f, 23, 45.9f, 10, 1.2f ); Lit( 16.2f, 23, 45.6f, 12, 1.5f ); Lit( 30, 26, 46, 12, 1.5f ); Lit( 15, 31.6f, 45.9f, 9, 1.2f ); Lit( 43.5f, 5, 46, 10, 1.3f ); Lit( 43, 30, 46, 11, 1.4f );
}
cancellationToken.ThrowIfCancellationRequested();
{	// ---------- second floor ----------
	bld = "U"; const float z = L2, Z = L2 - .05f, C2 = CU + .05f; string cw = "cwall"; var ink = new Color( .07f, .1f, .18f );
	PH( 15, 0, 15, Z, C2, cw, cw, Dr( 7.5f, z ) ); DrH( 7.5f, 15, z, OFF, -95 ); PV( 15, 0, 15, Z, C2, cw, cw ); PH( 17.5f, 5, 35, Z, C2, cw, cw, (18.7f, 21.3f, z, z + 2.9f) ); PV( 5, 17.5f, 28, Z, C2, cw, cw, (21.4f, 24f, z, z + 2.9f) ); Put( FD, L( 20, 17.5f, z ), 90, doors ); Put( FD, L( 5, 22.7f, z ), 0, doors );
	Dado( Fr( 0, 17.4f, 0, -1 ), 5.1f, 34.9f, z, "navy", (18.6f, 21.4f) ); Dado( Fr( 35, 15.1f, 0, 1 ), 20.1f, 34.6f, z, "navy", (26.7f, 28.3f) );
	int j = 0; foreach ( float x in new[] { 19.5f, 28.5f } ) foreach ( float y in new[] { 3.6f, 8.6f } ) { Desk( x + .52f, y, z, 0, true, 6 * j ); Desk( x - .52f, y, z, 180, false, -11 * j++ ); } Notice( Fr( 15.1f, 0, 1, 0 ), 6, z + 1.75f, 4.2f, 1.5f, 14 ); Text( "CRIMINAL INVESTIGATIONS", L( 15.12f, 6, z + 2.75f ), new Vector3( 1, 0, 0 ), .18f, ink ); B( "red" ); var eb = Fr( 15.1f, 0, 1, 0 ); foreach ( var (a0, z0, a1, z1) in new[] { (4.6f, 1.4f, 5.8f, 2.1f), (5.8f, 2.1f, 7.2f, 1.5f), (5.8f, 2.1f, 6.1f, 1.2f) } ) Tube( PLAIN, At( eb, a0, .045f, z + z0 ), At( eb, a1, .045f, z + z1 ), .004f, -1, 4, false ); for ( int i = 0; i < 5; i++ ) P( "cabinetb", 34.65f, 2 + i * .47f, z, 180 ); Shelf( 34.88f, 7, z, 180, 14 );
	Lights( CU, (18, 3.6f), (24, 3.6f), (30, 3.6f), (18, 8.6f), (24, 8.6f), (30, 8.6f), (24, 12.8f), (4, 16.25f), (12, 16.25f), (20, 16.25f), (28, 16.25f), (2.5f, 23), (37, 12.5f), (40, 17.5f), (37, 22.5f) );
	// break room
	P( COUNTER, 3, 1.05f, z + .02f, 90, .8f ); P( "fridge", .8f, 13.9f, z, 0 ); P( "cabinet_a3", .6f, 11.9f, z, 0 ); P( "microwave", .6f, 11.9f, z + .81f, 0 ); int t = 0; foreach ( var (x, y) in new[] { (5.5f, 5f), (10, 4.4f), (10.6f, 9.6f), (5.2f, 9.4f) } ) { P( "tablerounda", x, y, z, 0 ); for ( int i = 0; i < 3; i++ ) { float w = 25 + 40 * t + 120 * i; var q = Rotation.FromYaw( w ).Forward; P( MCHAIR, x + q.x * .8f, y + q.y * .8f, z, w + 180 ); } t++; } P( SOFA, 14.3f, 6, z, 180 ); P( TV, 14.4f, 10.2f, z + .81f, 180 ); P( "cabinet_a3", 14.6f, 10.2f, z, 180 ); Text( "BREAK ROOM", L( 7.5f, 15.12f, z + 3.0f - .05f ), new Vector3( 0, 1, 0 ), .1f, ink ); Lights( CU, (4, 4), (10, 4), (4, 10), (10, 10) );
	// chief's office
	P( "wooden_desk_01", 46.4f, 5, z, 180 ); P( CHAIR, 47.6f, 5, z, 176 ); P( MON, 46.4f, 5.6f, z + .86f, 10, .8f, null, false ); P( LAMPD, 46.4f, 4.3f, z + .86f, 30, 1, null, false ); foreach ( float y in new[] { 4.3f, 5.8f } ) P( ARM, 44.2f, y, z, y > 5 ? -12 : 10 ); P( SOFA, 40.9f, 4, z, 0 ); P( "cabinet_a3", 40.45f, 7.2f, z, 0 ); P( PIC1, 40.1f, 4, z + 1.7f, 0 ); P( PIC2, 40.1f, 6, z + 1.7f, 0 ); Star( Fr( 50, 9.9f, 0, -1 ), -3.4f, .01f, z + 1.9f, .5f, 7, "gold" ); Shelf( 48.6f, 9.88f, z, -90, 16, "oxide" ); Text( "CHIEF OF POLICE", L( 41.3f, 10.12f, z + 2.94f ), new Vector3( 0, 1, 0 ), .08f, ink ); Lights( CU, (43, 3), (47, 3), (43, 7.5f), (47, 7.5f) );
	B( "navy" ); OB( Fr( 43, 5, 0, -1 ), PLAIN, -1.2f, 2.4f, -1.9f, 1.9f, z + .001f, z + .012f );
	// conference room
	foreach ( float x in new[] { 41.4f, 44.8f } ) P( CTABLE, x, 30, z, 90 ); for ( int i = 0; i < 5; i++ ) { P( CHAIR, 40.3f + i * 1.4f, 31.2f, z, -90 + i * 5 ); P( CHAIR, 40.3f + i * 1.4f, 28.8f, z, 90 - i * 4 ); } B( "white" ); OB( Fr( 35.1f, 30, 1, 0 ), PLAIN, -1.6f, 1.6f, 0, .03f, z + .9f, z + 2.5f ); Text( "CONFERENCE", L( 37.2f, 24.88f, z + 2.94f ), new Vector3( 0, -1, 0 ), .08f, ink ); Lights( CU, (39, 28.5f), (44, 28.5f), (48, 28.5f), (39, 32), (44, 32), (48, 32) );
	// training hall, left clear for players
	B( "grey" ); foreach ( float x in new[] { 12f, 20f, 28f } ) { OB( Fr( x, 26, 0, -1 ), SMOOTH, -.25f, .25f, -.25f, .25f, z, CU ); } Lights( CU, (9, 21.5f), (16, 21.5f), (24, 21.5f), (31, 21.5f), (9, 30.5f), (16, 30.5f), (24, 30.5f), (31, 30.5f) ); Text( "TRAINING HALL", L( 20, 17.38f, z + 2.94f ), new Vector3( 0, -1, 0 ), .06f, ink );
	Lit( 25, 7.5f, 50.2f, 14, 1.7f ); Lit( 7.5f, 7.5f, 50.2f, 11, 1.4f ); Lit( 18, 25, 49.9f, 19, 2f ); Lit( 43, 30, 50.2f, 11, 1.4f ); Lit( 44, 5, 50.2f, 10, 1.3f, true );
	// ---------- third floor: open shell for players ----------
	bld = "T"; B( "white" ); foreach ( float x in new[] { 8.75f, 17.5f, 26.25f, 35f } ) { OB( Fr( x, 17.5f, 0, -1 ), SMOOTH, -.28f, .28f, -.28f, .28f, L3, R - .65f ); } foreach ( float x in new[] { 8.75f, 17.5f, 26.25f, 35f, 42.5f } ) OB( Fr( x, x is 35f ? 10.1f : T, 0, 1 ), SMOOTH, -.15f, .15f, 0, x is 35f ? 24.5f : 34.3f, R - .65f, R - .24f ); OB( Fr( T, 17.5f, 0, -1 ), SMOOTH, 0, 49.3f, -.2f, .2f, R - .8f, R - .24f );
	foreach ( float x in new[] { 4.5f, 13f, 22f, 30.5f, 38.8f, 46.3f } ) foreach ( float y in new[] { 6f, 13f, 22f, 26.5f } ) { if ( x == 38.8f && y < 11 ) continue; Troffer( x, y, R - .6f, false ); B( "cord" ); foreach ( float d in new[] { -.5f, .5f } ) Tube( METAL, L( x + d, y, R - .6f ), L( x + d, y, R - .25f ), .005f, -1, 4, false ); }
	Lit( 13, 15.5f, 53.9f, 21, 2.2f ); Lit( 38, 15.5f, 53.9f, 21, 2.2f ); P( "step_ladder_02", 33.6f, 12, L3, 40 ); P( "paint_can", 33, 11.2f, L3, 0 );
	// ---------- roof plant, mast and aerials ----------
	bld = "R"; P( "aircon_unit_large_128x64_a", 20, 9, R, 0 ); P( "aircon_unit_large_128x64_a", 25, 9, R, 0 ); P( "aircon_unit_large_64x64_a", 29, 9, R, 0 ); foreach ( var (id, x, y) in new[] { (1, 10f, 8f), (2, 14f, 20f), (4, 30f, 22f), (1, 43f, 28f), (2, 45f, 6f) } ) P( S + $"industrial/roof_vents/roof_vent_{id}.vmdl", x, y, R, 0 );
	B( "alu" ); var du = Fr( 18, 12, 0, -1 ); OB( du, METAL, 0, 12, -.4f, .4f, R + .4f, R + 1.0f ); for ( float a = .4f; a < 12; a += 2.4f ) OB( du, METAL, a, a + .06f, -.44f, .44f, R, R + .4f ); foreach ( float a in new[] { 2f, 7f, 11f } ) OB( du, METAL, a - .3f, a + .3f, .4f, 2.4f, R + .42f, R + .95f ); for ( float a = 1.2f; a < 12; a += 1.2f ) OB( du, METAL, a, a + .04f, -.43f, .43f, R + .37f, R + 1.03f );
	Vector3 mst = L( 22, 27, R ); float MW( float h ) => 1.0f - .62f * h / 11; Vector3 Leg( int i, float h ) { float w = MW( h ) * .7f, a = MathF.PI / 4 + i * MathF.PI / 2; return mst + new Vector3( MathF.Cos( a ) * w, MathF.Sin( a ) * w, h ); } B( "alu" ); for ( int i = 0; i < 4; i++ ) { Bar( METAL, Leg( i, 0 ), Leg( i, 11 ), .07f, .07f ); for ( int k = 0; k < 9; k++ ) { float h0 = k * 11f / 9, h1 = (k + 1) * 11f / 9; Bar( METAL, Leg( i, h0 ), Leg( (i + 1) % 4, h1 ), .035f, .035f ); Bar( METAL, Leg( i, h1 ), Leg( (i + 1) % 4, h1 ), .035f, .035f ); } } B( "conc" ); OB( Fr( 22, 27, 0, -1 ), CONCR, -1.1f, 1.1f, -1.1f, 1.1f, R, R + .16f );
	B( "white" ); foreach ( var (dx, dy, h) in new[] { (.7f, 0f, 7f), (0f, -.8f, 8.4f) } ) { var c = mst + new Vector3( dx, dy, h ); var n = new Vector3( dx, dy, 0 ).Normal; Tube( METAL, c - n * .3f, c, .06f, .5f, 16 ); Tube( METAL, c, c + n * .16f, .5f, .5f, 16 ); } B( "pipe" ); Tube( METAL, mst + Vector3.Up * 11, mst + Vector3.Up * 15.5f, .035f, .012f, 8 ); foreach ( var (x, y, h) in new[] { (10f, 30f, 5f), (13f, 31f, 6.5f), (31f, 31f, 5.5f), (46f, 31f, 4.5f) } ) { Tube( METAL, L( x, y, R ), L( x, y, R + h ), .03f, .01f, 8 ); Tube( METAL, L( x, y, R ), L( x, y, R + .5f ), .06f, -1, 8 ); } B( "red" ); Tube( EMIT, mst + Vector3.Up * 15.5f, mst + Vector3.Up * 15.65f, .06f, -1, 8 ); P( "satellite_dish2", 16, 30.5f, R + 1, 200 ); B( "pipe" ); Tube( METAL, L( 16, 30.5f, R ), L( 16, 30.5f, R + 1.2f ), .04f, -1, 8 );
	B( "greystone" ); for ( float x = 7.5f; x < 34; x += .62f ) Top( PAVER, x, x + .58f, 25.2f, 25.8f, R + .03f );
}
cancellationToken.ThrowIfCancellationRequested();

{	// ================= Secure yard, sally port, motor pool garage =================
	bld = "Y"; const float A = 43.1f, FL = 43.16f; var ink = new Color( .07f, .1f, .18f ); var pale = new Color( .93f, .93f, .9f );
	B( "base" ); for ( float x = -28; x < 47.4f; x += 12.6f ) for ( float y = 33; y < 80.4f; y += 11.875f ) Top( ASPH, x, MathF.Min( x + 12.6f, 47.5f ), y, MathF.Min( y + 11.875f, 80.5f ), A ); Top( ASPH, -9, 0, -.5f, 16.5f, A ); Top( ASPH, -9, 0, 16.5f, 33, A ); B( "greystone" ); Top( PAVER, 50, 51.95f, 0, 35, 43.142f ); Top( PAVER, 47.5f, 51.95f, 35, 47, 43.142f ); Top( PAVER, 0, 50, -.55f, 0, 43.142f ); Top( PAVER, -28.6f, -9, -.55f, 0, 43.142f );
	B( "yard" ); OB( Fr( 47.5f, 47, 0, -1 ), CONCR, 0, 3.6f, -.15f, 0, 42.8f, 43.3f );
	// sally port
	{
		const float x0 = 25.5f, x1 = 35.5f, y0 = 35, y1 = 46.4f, RS = 47.4f; var n = Fr( x1, y1, 0, 1 ); var w = Fr( x0, y1, -1, 0 ); var e = Fr( x1, y0, 1, 0 );
		Wall( n, 10, 42.6f, RS + .6f, .3f, BRICK, PRE, "brick", "cwall", (2.5f, 7.9f, FL, 46.9f) ); Wall( w, 11.4f, 42.6f, RS + .6f, .3f, BRICK, SMOOTH, "brick", "cwall", (3.2f, 6.2f, 45.6f, 46.4f) ); Wall( e, 11.4f, 42.6f, RS + .6f, .3f, BRICK, SMOOTH, "brick", "cwall", (5.2f, 8.2f, 45.6f, 46.4f) ); Win( w, 3.2f, 6.2f, 45.6f, 46.4f, "bronze", FROST, 3, false, .1f ); Win( e, 5.2f, 8.2f, 45.6f, 46.4f, "bronze", FROST, 3, false, .1f );
		B( "pre" ); foreach ( var (f, l) in new[] { (n, 10f), (w, 11.4f), (e, 11.4f) } ) { OB( f, PRE, -.1f, l + .1f, -.36f, .12f, RS + .45f, RS + .7f ); foreach ( float a in new[] { -.05f, l - .5f } ) OB( f, PRE, a, a + .55f, 0, .12f, 42.6f, RS + .45f ); }
		B( "conc" ); Top( CONCR, x0 + .1f, x1 - .1f, y0, y1 + .2f, FL ); B( "white" ); Under( CORR, x0 + .1f, x1 - .1f, y0, y1 - .1f, RS - .1f ); B( "steel" ); foreach ( float y in new[] { 38f, 41f, 44f } ) IBeam( METAL, L( x0 + .3f, y, RS - .3f ), L( x1 - .3f, y, RS - .3f ), Vector3.Up, .34f, .2f ); B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0 + .3f, y1 - .1f, RS );
		Roller( n, 2.5f, 7.9f, FL, 46.9f, .3f ); Text( "SALLY PORT", At( n, 5.2f, .13f, 47.45f ), n.n, .3f, pale ); B( "yellow" ); foreach ( float x in new[] { 27.7f, 32.9f } ) Top( PLAIN, x - .05f, x + .05f, 36.2f, y1 - .3f, FL + .006f ); Lights( RS - .5f, (30.5f, 39.5f), (30.5f, 43) ); Lit( 30.5f, 41, 46.4f, 10, 1.5f ); Put( CCTV, At( n, 1.6f, .1f, 47.0f ), 0, root, 1.3f, Rotation.LookAt( n.n ) );
		B( "steel" ); OB( Fr( x0 + .3f, 37.6f, 1, 0 ), METAL, 0, 3f, 0, .42f, FL + .42f, FL + .47f ); foreach ( float a in new[] { .1f, 2.8f } ) OB( Fr( x0 + .3f, 37.6f, 1, 0 ), METAL, a, a + .08f, .05f, .4f, FL, FL + .42f ); P( EXT, 35.1f, 37, FL + .8f, 180 );
	}
	// perimeter wall with piers and coping
	void YWall( (Vector3 o, Vector3 u, Vector3 n) f, float l ) { Wall( f, l, 42.5f, 45.9f, .28f, BRICK, BRICK, "brick", "brick" ); B( "pre" ); OB( f, PRE, 0, l, -.34f, .06f, 45.9f, 46.02f ); OB( f, PRE, 0, l, 0, .06f, 42.5f, 43.5f ); int n = Math.Max( 1, (int)MathF.Round( l / 4.6f ) ); for ( int i = 0; i <= n; i++ ) { float a = .25f + (l - .5f) * i / n; B( "brick" ); OB( f, BRICK, a - .25f, a + .25f, -.4f, .12f, 42.5f, 46.1f ); B( "pre" ); OB( f, PRE, a - .3f, a + .3f, -.45f, .17f, 46.1f, 46.24f ); } }
	var wc = Fr( -28.3f, 54, -1, 0 ); var wd1 = Fr( 27, 80.2f, 0, 1 ); var wd2 = Fr( 47.5f, 80.2f, 0, 1 ); var wr = Fr( 47.5f, 35.5f, 1, 0 ); YWall( wc, 21 ); YWall( wd1, 29 ); YWall( wd2, 13.5f ); YWall( wr, 44.7f ); YWall( Fr( -9, .6f, 0, -1 ), 1.3f ); YWall( Fr( -1.5f, .6f, 0, -1 ), 1.05f );
	void Pales( (Vector3 o, Vector3 u, Vector3 n) f, float p, float q, float e, float z0, float h ) { Bars( f, p, q, e, z0, z0 + h, .15f, .012f ); OB( f, METAL, p, q, e - .03f, e + .03f, z0 + .1f, z0 + .3f ); }
	Slide( "Depot Street gate", Fr( 0, 79.6f, 0, -1 ), 27, 34, 0, A + .05f, A + 2.6f, 7.2f, true, "black", ( g, p, q, e ) => Pales( g, p, q, e, A + .05f, 2.5f ) ); B( "steel" ); OB( Fr( 0, 79.6f, 0, -1 ), METAL, 27, 41.3f, -.04f, .04f, A - .02f, A + .012f );
	foreach ( var (hx, s) in new[] { (-7.6f, 1), (-1.6f, -1) } ) { faces = new(); var k = new GameObject( true, "Service lane gate" ); k.Parent = doors; var f = Fr( hx, .8f, 0, -1 ); Pales( f, s > 0 ? 0 : -2.95f, s > 0 ? 2.95f : 0, 0, A + .06f, 2.4f ); var m = Flush( "Leaf", k, true, 0, styles["black"].c ); m.Static = false; var p = m.GameObject.WorldPosition; k.WorldPosition = L( hx, .8f, A ) * U; m.GameObject.WorldPosition = p; k.WorldRotation = Rotation.FromYaw( 90 * s ); Hinge( k, -90 * s ); }
	Text( "POLICE VEHICLES ONLY", At( wd1, 4, .13f, 45.2f ), wd1.n, .22f, pale ); Text( "SECURE COMPOUND  ·  NO PUBLIC ACCESS", At( wd2, 7, .13f, 45.2f ), wd2.n, .16f, pale ); Text( "SECURE COMPOUND", At( wc, 10.5f, .13f, 45.2f ), wc.n, .2f, pale );
	B( "darkpipe" ); foreach ( var (x, y) in new[] { (26f, 78.4f), (35.2f, 78.6f) } ) { Tube( METAL, L( x, y, A ), L( x, y, A + 1.2f ), .05f, -1, 8 ); OB( Fr( x, y, 0, 1 ), METAL, -.12f, .12f, -.08f, .1f, A + 1.1f, A + 1.45f ); }
	// bays, arrows, vehicles
	B( "paint" ); for ( int i = 0; i <= 9; i++ ) Top( PLAIN, 41.8f, 47, 50.4f + i * 2.8f - .05f, 50.4f + i * 2.8f + .05f, A + .008f ); for ( int i = 0; i <= 8; i++ ) Top( PLAIN, 1 + i * 2.8f - .05f, 1 + i * 2.8f + .05f, 74.6f, 79.6f, A + .008f ); for ( int i = 0; i <= 5; i++ ) Top( PLAIN, -26.8f + i * 2.9f - .05f, -26.8f + i * 2.9f + .05f, 48.6f, 53.6f, A + .008f );
	for ( int i = 0; i < 10; i++ ) Top( PLAIN, 27.4f, 33.6f, 47.2f + i * .55f, 47.4f + i * .55f, A + .008f );
	foreach ( var (i, y) in new[] { (0, 51.8f), (1, 54.6f), (3, 60.2f), (6, 68.6f) } ) Car( "vista_car", 44.4f, y, A, i % 2 == 0 ? 180 : 0, C( .9f, .92f, .95f ), true, 4.8f, 1.76f, 1.47f, -.25f ); Car( "vista_van", 44.3f, 71.4f, A, 180, C( .8f, .84f, .9f ), true, 5.1f, 1.9f, 1.89f, -.3f ); Car( "vista_pickup", 5.2f, 77, A, -90, C( .16f, .19f, .24f ), false, 5.5f, 1.98f, 1.8f, .1f ); Car( "vista_car", 13.6f, 77.1f, A, -90, C( .9f, .92f, .95f ), true, 4.8f, 1.76f, 1.47f, -.25f );
	Car( "vista_car", -25.3f, 51, A, -90, C( .45f, .1f, .08f ), false, 4.8f, 1.76f, 1.47f, -.25f ); Car( "vista_pickup", -19.5f, 50.9f, A, -87, C( .5f, .46f, .36f ), false, 5.5f, 1.98f, 1.8f, .1f ); Text( "VEHICLE IMPOUND", L( -20, 53.9f, 45.4f ), new Vector3( 0, -1, 0 ), .3f, pale );
	P( "metalwheelybin02", 9, 36.3f, A, 90 ); P( BINS, 11.2f, 36.0f, A, 90 ); P( BINS, 12.1f, 36.0f, A, 84 ); foreach ( float x in new[] { 26.2f, 34.8f } ) P( "bollard_classic", x, 47.6f, A, 0 );
	foreach ( var (x, y, w) in new[] { (46.6f, 49.6f, 180f), (-1.2f, 76.4f, 0f) } ) { B( "pipe" ); Lathe( METAL, L( x, y, A ), 10, (.14f, 0), (.14f, .3f), (.07f, .34f), (.05f, 6.2f) ); var q = Rotation.FromYaw( w ).Forward; B( "black" ); Bar( METAL, L( x, y, A + 6.2f ), L( x, y, A + 6.2f ) + q * .9f, .3f, .12f ); B( "emit" ); var c = L( x, y, A + 6.13f ) + q * .55f; Quad( EMIT, c + new Vector3( -.25f, .12f, 0 ), c + new Vector3( .25f, .12f, 0 ), c + new Vector3( .25f, -.12f, 0 ), c + new Vector3( -.25f, -.12f, 0 ) ); Lit( x + q.x * 2.5f, y, A + 5.6f, 17, 1.5f, true ); }
	// corner plaza: flags and planting
	int fg = 0; foreach ( float y in new[] { 38.2f, 41, 43.8f } ) { B( "alu" ); Lathe( METAL, L( 49.4f, y, 43.14f ), 12, (.22f, 0), (.22f, .12f), (.07f, .16f), (.035f, 9f), (.07f, 9.06f), (.01f, 9.2f) ); string st = fg++ == 1 ? "flagred" : "flagblue"; B( st ); for ( int i = 0; i < 10; i++ ) { Vector3 Q( int k, float z ) => L( 49.4f + .05f + k * .2f, y + MathF.Sin( k * .75f + fg ) * .14f * k / 6, 50.6f + z - k * .035f ); var v = new[] { Q( i, 0 ), Q( i + 1, 0 ), Q( i + 1, 1.35f ), Q( i, 1.35f ) }; Face( PLAIN, v ); Face( PLAIN, v.Reverse().ToArray() ); } }
	B( "agg" ); OB( Fr( 48.3f, 46, 1, 0 ), AGG, -1.6f, .4f, -.3f, .3f, 43.1f, 44.5f ); B( "navy" ); OB( Fr( 48.3f, 46, 1, 0 ), PLAIN, -1.45f, .25f, .3f, .32f, 43.5f, 44.35f ); Text( "END OF WATCH", L( 48.63f, 45.4f, 44.05f ), new Vector3( 1, 0, 0 ), .13f, pale, "Georgia" ); P( "oak_tree_3", 49.0f, 53, 42.95f, 40, .5f, null, false );

	// ---------- motor pool garage, 26 x 26 m clear span ----------
	bld = "M"; {
		const float x0 = -28.3f, x1 = -2, y0 = 54, y1 = 80.3f, RG = 49.2f, PG = 50.1f, len = 26.3f, bay = 5.26f; var w = Fr( x0, y1, -1, 0 ); var n = Fr( x1, y1, 0, 1 ); var e = Fr( x1, y0, 1, 0 ); var s = Fr( x0, y0, 0, -1 );
		var big = Enumerable.Range( 0, 5 ).Select( i => (bay * (i + .5f) - 1.6f, bay * (i + .5f) + 1.6f, 45.2f, 48.2f) ).ToArray(); var high = big.Select( o => (o.Item1, o.Item2, 47.0f, 48.2f) ).ToArray(); var eo = new[] { (5.7f, 10.1f, FL, 47.7f), (10.95f, 15.35f, FL, 47.7f), Dr( 18.4f, FL ) };
		foreach ( var (f, o) in new[] { (w, big), (n, big), (s, high) } ) { Wall( f, len, 42.5f, RG, .35f, BRICK, BRICK_P, "brick", "cream", o ); foreach ( var (a0, a1, z0, z1) in o ) { Win( f, a0, a1, z0, z1, "bronze", FROST, 4, false, .16f ); if ( z0 < 46 ) { B( "bronze" ); foreach ( float z in new[] { 46.2f, 47.2f } ) OB( f, PLAIN, a0, a1, -.25f, -.15f, z - .02f, z + .02f ); } B( "pre" ); OB( f, PRE, a0 - .1f, a1 + .1f, -.1f, .1f, z0 - .13f, z0 ); OB( f, PRE, a0 - .15f, a1 + .15f, 0, .06f, z1, z1 + .25f ); } } Wall( e, len, 42.5f, RG, .35f, BRICK, BRICK_P, "brick", "cream", eo );
		foreach ( var f in new[] { w, n, e, s } ) { Wall( f, len, RG, PG, .35f, BRICK, BRICK, "brick", "brick" ); B( "pre" ); OB( f, PRE, 0, len, 0, .1f, RG - .3f, RG - .05f ); for ( int i = 0; i <= 5; i++ ) { float a = i * bay; float p = i == 0 ? 0 : a - .3f, q = i == 5 ? a : a + .3f; B( "brick" ); OB( f, BRICK, p, q, 0, .2f, 42.5f, PG ); B( "pre" ); OB( f, PRE, p - .04f, q + .04f, 0, .26f, 42.5f, 43.6f ); } } Coping( new[] { W( x0, y0 ), W( x1, y0 ), W( x1, y1 ), W( x0, y1 ) }, PG, "pre", PRE, .35f, .24f, true );
		foreach ( var (a0, a1, z0, z1) in eo.Take( 2 ) ) Roller( e, a0, a1, FL, 47.7f, .35f ); DrV( x1 - .175f, y0 + 18.4f, FL, SEC, -100, new Color( .3f, .36f, .45f ) ); B( "conc" ); OB( e, CONCR, 5.4f, 15.65f, 0, 1, 42.8f, FL - .002f ); Text( "MOTOR POOL", At( e, 10.52f, .22f, 48.4f ), e.n, .5f, pale ); Text( "1", At( e, 4.5f, .02f, 46.6f ), e.n, .6f, pale ); Text( "2", At( e, 16.6f, .02f, 46.6f ), e.n, .6f, pale ); Text( "IRONVALE POLICE  ·  FLEET SERVICES", At( w, len / 2, .025f, 48.7f ), w.n, .26f, pale );
		B( "conc" ); Top( CONCR, x0 + .1f, x1 - .05f, y0 + .1f, y1 - .1f, FL ); B( "white" ); Under( CORR, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, RG - .05f ); B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, RG ); B( "steel" ); for ( int i = 1; i < 5; i++ ) { float y = y0 + i * bay; IBeam( METAL, L( x0 + .35f, y, RG - .42f ), L( x1 - .35f, y, RG - .42f ), Vector3.Up, .7f, .3f ); foreach ( float x in new[] { x0 + .5f, x1 - .5f } ) IBeam( METAL, L( x, y, FL ), L( x, y, RG - .75f ), Vector3.Right, .3f, .22f ); } for ( float x = x0 + 3; x < x1 - 1; x += 3.4f ) Bar( METAL, L( x, y0 + .35f, RG - .13f ), L( x, y1 - .35f, RG - .13f ), .08f, .12f );
		foreach ( float x in new[] { -23f, -15f, -7f } ) foreach ( float y in new[] { 57f, 62.2f, 67.4f, 72.6f, 77.6f } ) { B( "alu" ); OB( Fr( x, y, 0, -1 ), METAL, -.9f, .9f, -.12f, .12f, 48.3f, 48.36f ); B( "emit" ); OB( Fr( x, y, 0, -1 ), EMIT, -.86f, .86f, -.09f, .09f, 48.28f, 48.302f ); B( "cord" ); foreach ( float d in new[] { -.8f, .8f } ) Tube( METAL, L( x + d, y, 48.36f ), L( x + d, y, RG - .06f ), .006f, -1, 4, false ); } Lit( -15, 60.5f, 47.6f, 19, 2.2f ); Lit( -15, 74, 47.6f, 19, 2f );
		// two-post lift with a patrol car, bench and stores along the north wall
		foreach ( float y in new[] { 74.4f, 77.6f } ) { B( "redpipe" ); OB( Fr( -23.6f, y, 0, -1 ), METAL, -.16f, .16f, -.14f, .14f, FL, FL + 3.4f ); B( "steel" ); OB( Fr( -23.6f, y, 0, -1 ), METAL, -.35f, .35f, -.3f, .3f, FL, FL + .03f ); foreach ( int k in new[] { -1, 1 } ) Bar( METAL, L( -23.6f, y, FL + 1.72f ), L( -23.6f + k * 1.3f, 76 + (y > 76 ? .55f : -.55f), FL + 1.72f ), .1f, .1f ); } B( "redpipe" ); OB( Fr( -23.6f, 76, 1, 0 ), METAL, -1.75f, 1.75f, -.12f, .12f, FL + 3.4f, FL + 3.55f ); Car( "vista_car", -23.6f, 76, FL + 1.78f, 0, C( .9f, .92f, .95f ), true, 4.8f, 1.76f, 1.47f, -.25f );
		foreach ( float x in new[] { -18f, -16.7f } ) P( "toolchest", x, 79.6f, FL, -90 ); B( "wood" ); OB( Fr( -15.6f, 79.9f, 0, -1 ), WOOD, 0, 4.2f, -.05f, .7f, FL + .84f, FL + .92f ); B( "steel" ); foreach ( float a in new[] { .1f, 2.05f, 4f } ) OB( Fr( -15.6f, 79.9f, 0, -1 ), METAL, a, a + .08f, 0, .62f, FL, FL + .84f ); OB( Fr( -15.6f, 79.9f, 0, -1 ), METAL, .1f, 4.1f, .05f, .6f, FL + .25f, FL + .28f ); for ( int i = 0; i < 4; i++ ) P( TYRE, -10.2f + (i % 2) * .85f, 79.4f, FL + .12f + i / 2 * .25f, 0, 1, null, true ); foreach ( float x in new[] { -7.6f, -6.9f } ) P( DRUM, x, 79.4f, FL, x * 50 ); P( EXT, -2.5f, 70.8f, FL + .9f, 180 ); P( "electricalindustrialpanel1", -2.35f, 57.5f, FL + 1.5f, 180 ); B( "yellow" ); Top( PLAIN, x0 + .4f, x1 - .4f, 72.9f, 73.02f, FL + .006f );
		P( "aircon_unit_large_64x64_a", -20, 60, RG, 0 ); P( S + "industrial/roof_vents/roof_vent_4.vmdl", -12, 70, RG, 0 ); P( S + "industrial/roof_vents/roof_vent_1.vmdl", -8, 60, RG, 0 );
	}
}
cancellationToken.ThrowIfCancellationRequested();
{	// ================= Capitol Avenue: bail bonds, pawn shop with flats above, and a unit to let =================
	bld = "N"; const float FN = 43.2f, SH = 46.3f, CN = 46.75f, UP = 47.2f, RN = 50.7f, PN = 51.6f, x0 = -28.3f, x1 = -9, yb = 18, t = .35f; var gold = new Color( .95f, .84f, .5f ); var pale = new Color( .94f, .92f, .86f );
	var w = Fr( x0, yb, -1, 0 ); var s = Fr( x0, 0, 0, -1 ); var e = Fr( x1, 0, 1, 0 ); var n = Fr( x1, yb, 0, 1 ); (float, float, float, float) Up( float a ) => (a - .6f, a + .6f, UP + .75f, UP + 2.65f);
	var wu = new[] { 1.8f, 4.8f, 7.8f, 10.8f, 13.6f, 16.2f }.Select( Up ).ToArray(); var su = new[] { 2.2f, 5.8f, 9.6f, 13.4f, 17.1f }.Select( Up ).ToArray(); var eu = new[] { 2.2f, 6f, 10.4f, 15.2f }.Select( Up ).ToArray(); var ew = new[] { (6.2f, 7.4f, 45f, 46f), (16f, 17.2f, 45f, 46f) };
	Wall( w, 18, 42.5f, RN, t, BRICK_R, PLAIN, "base", "cwall", wu.Append( (.7f, 9.3f, FN, SH) ).Append( (10.7f, 17.2f, FN, SH) ).ToArray() ); Wall( s, 19.3f, 42.5f, RN, t, BRICK_R, PLAIN, "base", "cwall", su.Append( (.9f, 5.1f, FN + .6f, SH) ).ToArray() ); Wall( e, 18, 42.5f, RN, t, BRICK_R, PLAIN, "buffrear", "cwall", eu.Concat( ew ).Append( Dr( 4.2f, FN ) ).Append( Dr( 13, FN ) ).ToArray() ); Wall( n, 19.3f, 42.5f, RN, t, BRICK_R, PLAIN, "buffrear", "cwall" );
	foreach ( var (f, l) in new[] { (w, 18f), (s, 19.3f), (e, 18f), (n, 19.3f) } ) Wall( f, l, RN, PN, t, BRICK_R, BRICK_R, "base", "buffrear" );
	foreach ( var (f, list, st) in new[] { (w, wu, "pre"), (s, su, "pre"), (e, eu, "greystone") } ) foreach ( var (a0, a1, z0, z1) in list ) { Win( f, a0, a1, z0, z1, "green", DARKGLASS ); SillLintel( f, a0, a1, z0, z1, st, PRE, .26f, .12f, st == "pre" ); } foreach ( var (a0, a1, z0, z1) in ew ) { Win( e, a0, a1, z0, z1, "green", FROST, 1, false ); SillLintel( e, a0, a1, z0, z1, "greystone", PRE, .2f ); }
	Shop( w, .7f, 9.3f, FN, SH, 4.1f, 5.9f, 1.1f, .55f, "oxide", PLAIN, "oxide", CN, 95 ); Shop( w, 10.7f, 17.2f, FN, SH, 11.1f, 12.9f, 0, .55f, "green", PLAIN, "green", CN, 95 ); Screen( s, .9f, 5.1f, -.18f, FN + .6f, SH, 0, FN + 2.5f, 2, "green", PLAIN, "green" );
	foreach ( var (f, a0, a1, st) in new[] { (w, .3f, 9.7f, "oxide"), (w, 10.3f, 17.6f, "green"), (s, .4f, 5.6f, "green") } ) { B( st ); OB( f, PLAIN, a0, a1, 0, .14f, SH - .02f, 47.02f ); OB( f, PLAIN, a0 - .05f, a1 + .05f, 0, .28f, 47.02f, 47.12f ); OB( f, PLAIN, a0, a1, .14f, .165f, SH + .02f, SH + .07f ); if ( f == s ) { OB( f, PLAIN, a0, a1, 0, .08f, FN - .1f, FN + .5f ); OB( f, PLAIN, a0, a1, -.1f, .14f, FN + .5f, FN + .6f ); } else foreach ( float a in new[] { a0, a1 - .32f } ) { OB( f, PLAIN, a, a + .32f, 0, .12f, FN - .1f, SH ); OB( f, PLAIN, a - .02f, a + .34f, 0, .16f, FN - .1f, FN + .35f ); } }
	var str = new[] { W( x0, yb ), W( x0, 0 ), W( x1, 0 ) }; B( "pre" ); Sweep( PRE, new Vector2[] { new( 0, 50.35f ), new( .08f, 50.38f ), new( .08f, 50.75f ), new( .3f, 50.85f ), new( .45f, 51.0f ), new( .45f, 51.12f ), new( 0, 51.2f ) }, str ); for ( float a = .3f; a < 18; a += .6f ) OB( w, PRE, a - .08f, a + .08f, .06f, .3f, 50.55f, 50.84f ); for ( float a = .3f; a < 19.2f; a += .6f ) OB( s, PRE, a - .08f, a + .08f, .06f, .3f, 50.55f, 50.84f ); Coping( new[] { W( x0, 0 ), W( x1, 0 ), W( x1, yb ), W( x0, yb ) }, PN, "pre", PRE, t, .06f, true );
	Text( "CAPITOL PAWN & LOAN", At( w, 5, .155f, 46.68f ), w.n, .33f, gold, "Georgia" ); Text( "A-1 BAIL BONDS", At( w, 13.95f, .155f, 46.68f ), w.n, .36f, pale ); Text( "BAIL BONDS  24 HRS", At( s, 3, .155f, 46.68f ), s.n, .28f, pale ); Text( "GUNS  ·  GOLD  ·  GUITARS  ·  TOOLS", At( s, 12.4f, .02f, 45.6f ), s.n, .38f, new Color( .92f, .88f, .78f, .75f ), "Georgia" ); Text( "WE BUY ANYTHING", At( s, 12.4f, .02f, 44.8f ), s.n, .3f, new Color( .92f, .88f, .78f, .75f ), "Georgia" );
	B( "black" ); Bar( METAL, At( w, 9.95f, 0, 48.6f ), At( w, 9.95f, 1.1f, 48.6f ), .04f, .04f ); B( "gold" ); foreach ( var (d, z) in new[] { (.55f, 48.35f), (.95f, 48.35f), (.75f, 48.0f) } ) Lathe( METAL, At( w, 9.95f, d, z - .16f ), 14, (.02f, 0), (.11f, .03f), (.16f, .1f), (.17f, .17f), (.16f, .24f), (.11f, .31f), (.02f, .34f) );
	B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, .1f, yb - .1f, RN ); Top( WHITETILE, x0 + .1f, x1 - .05f, .1f, 8, FN ); Top( OLDBOARDS, x0 + .1f, x1 - .05f, 8, yb - .1f, FN ); Under( CEIL, x0 + .1f, x1 - .1f, .1f, yb - .1f, CN ); PH( 8, x0 + .1f, x1 - .1f, FN - .05f, CN + .05f, "sage", "tan" ); foreach ( float y in new[] { 4.2f, 13f } ) DrV( x1 - .175f, y, FN, SEC, -100, new Color( .35f, .42f, .4f ) );
	// bail bonds: waiting area, two desks, back office and washroom
	PV( -15.5f, .2f, 8, FN - .05f, CN + .05f, "cwall", "sage", Dr( 4.4f, FN ) ); DrV( -15.5f, 4.4f, FN, OFF, -95 ); Desk( -19.2f, 2.2f, FN, 0, true ); Desk( -19.2f, 6.1f, FN, 0, true, 14 ); foreach ( float y in new[] { 1.7f, 2.7f, 5.6f, 6.6f } ) P( MCHAIR, -20.8f, y, FN, 0 ); P( SOFA, -24.6f, .95f, FN, 90 ); P( "cabinetb", -15.95f, 7.3f, FN, 180 ); P( "cabinetb", -15.95f, 6.8f, FN, 180 ); Notice( Fr( -15.6f, 0, -1, 0 ), -1.8f, FN + 1.8f, 2, 1.1f, 7 ); Text( "GET OUT TODAY", L( -20, 7.88f, FN + 2.4f ), new Vector3( 0, -1, 0 ), .28f, new Color( .5f, .08f, .06f ) );
	PV( -12f, .2f, 2.9f, FN - .05f, CN + .05f, "cwall", "cwall", Dr( 1.7f, FN ) ); DrV( -12, 1.7f, FN, "metaldoor03a", -95 ); PH( 2.9f, -12.1f, x1 - .1f, FN - .05f, CN + .05f, "cwall", "cwall" ); P( WCA, -9.9f, 1.0f, FN, 180 ); P( SINK, -10.9f, 2.8f, FN, -90 ); P( TABLE, -13.6f, 7.0f, FN, 90 ); Lights( CN, (-25, 4), (-20, 4), (-12.5f, 5.5f), (-10.6f, 1.6f) ); Lit( -22, 4, 46.2f, 10, 1.4f, true );
	// pawn shop: caged counter, glass cases, stock racks, back store
	PV( -14.5f, 8, yb - .2f, FN - .05f, CN + .05f, "cwall", "tan", Dr( 16.4f, FN ) ); DrV( -14.5f, 16.4f, FN, INST, 95 ); var pc = Fr( -17.6f, 8.1f, -1, 0 ); B( "wood" ); OB( pc, WOOD, -7.4f, 0, -.55f, 0, FN, FN + .5f ); OB( pc, WOOD, -7.4f, 0, -.55f, 0, FN + .98f, FN + 1.02f ); B( "alu" ); for ( int i = 0; i <= 5; i++ ) foreach ( float d in new[] { -.03f, -.55f } ) OB( pc, METAL, -7.4f + i * 1.476f, -7.38f + i * 1.476f, d, d + .02f, FN + .5f, FN + .98f ); B( "glass" ); OB( pc, GLASS, -7.38f, -.02f, -.02f, -.014f, FN + .5f, FN + .98f ); B( "gold" ); for ( int i = 0; i < 22; i++ ) Lathe( METAL, At( pc, -7.1f + i * .32f, -.25f - (i % 3) * .08f, FN + .5f ), 6, (.05f, 0), (.05f, .02f), (.02f, .03f), (.015f, .1f) ); B( "bars" ); Bars( pc, -7.4f, 0, -.28f, FN + 1.7f, CN, .16f ); P( REG, -17.3f, 11.4f, FN + 1.02f, 180 ); P( CHAIR, -15.9f, 10.6f, FN, 175 );
	foreach ( float x in new[] { -25.2f, -22.8f, -20.4f } ) Shelf( x, 17.63f, FN, -90, 14, x < -24 ? "steel" : x < -22 ? "oxide" : "card" ); foreach ( float x in new[] { -24.6f, -22 } ) Shelf( x, 8.12f, FN, 90, 12, x < -23 ? "black" : "steel" ); P( TV, -22.8f, 17.35f, FN + 2.1f, -90 ); P( BIKE, -26.3f, 10.4f, FN + .35f, 60, 1, null, false ); B( "wood" ); for ( int i = 0; i < 4; i++ ) { var g = Fr( -14.62f, 9.6f + i * .75f, -1, 0 ); Tube( WOOD, At( g, 0, .0f, FN + 1.95f ), At( g, 0, .07f, FN + 1.95f ), .19f, -1, 16 ); Tube( WOOD, At( g, 0, .0f, FN + 2.2f ), At( g, 0, .07f, FN + 2.2f ), .14f, -1, 16 ); OB( g, WOOD, -.025f, .025f, .02f, .06f, FN + 2.2f, FN + 2.85f ); }
	foreach ( float y in new[] { 10.2f, 12.4f } ) Shelf( -14.38f, y, FN, 0, 10 ); Lights( CN, (-25, 12.8f), (-20.5f, 12.8f), (-16.2f, 11.5f), (-11.8f, 13) ); Lit( -21.5f, 13, 46.2f, 11, 1.5f, true );
	// unit to let: single storey, 18.6 x 14.4 m clear, roller door to the service lane
	{
		const float y0 = 18, y1 = 33, RU = 48.7f, PU = 49.8f; var fw = Fr( x0, y1, -1, 0 ); var fe = Fr( x1, y0, 1, 0 ); var fn = Fr( x1, y1, 0, 1 );
		Wall( fw, 15, 42.5f, RU, .3f, BRICK_P, PLAIN, "buff", "cwall", (.9f, 14.1f, FN, 46.9f) ); Wall( fe, 15, 42.5f, RU, .3f, BRICK_P, PLAIN, "buffrear", "cwall", (8f, 12.4f, FN, 47.0f), Dr( 3.6f, FN ) ); Wall( fn, 19.3f, 42.5f, RU, .3f, BRICK_P, PLAIN, "buffrear", "cwall" ); Wall( Fr( x0, y0, 0, 1 ), 0.001f, FN, FN + .01f, .1f, null, null, "cwall", "cwall" ); B( "cwall" ); FQ( Fr( x1 - .1f, y0 + .02f, 0, 1 ), PLAIN, V3( 0, 0, FN - .1f ), V3( 19.1f, 0, FN - .1f ), V3( 19.1f, 0, RU ), V3( 0, 0, RU ) );
		foreach ( var (f, l) in new[] { (fw, 15f), (fe, 15f), (fn, 19.3f) } ) Wall( f, l, RU, PU, .3f, BRICK_P, BRICK_P, "buff", "buffrear" ); Coping( new[] { W( x1, y0 ), W( x1, y1 ), W( x0, y1 ), W( x0, y0 ) }, PU, "alu", METAL, .3f, .05f );
		Shop( fw, .9f, 14.1f, FN, 46.9f, 6.2f, 8.8f, 0, .35f, "alu", STONE, "greystone", 48.4f, 100 ); B( "conc" ); OB( fw, PRE, .5f, 14.5f, 0, 1.3f, 46.98f, 47.14f ); B( "alu" ); OB( fw, METAL, .48f, 14.52f, 1.3f, 1.34f, 46.92f, 47.2f ); B( "greystone" ); foreach ( float a in new[] { 0f, 14.1f } ) OB( fw, STONE, a, a + .9f, 0, .1f, FN - .5f, 46.98f ); B( "navy" ); OB( fw, PLAIN, 1.2f, 13.8f, 0, .08f, 47.6f, 48.8f ); Text( "UNIT TO LET", At( fw, 7.5f, .095f, 48.35f ), fw.n, .5f, pale ); Text( "270 SQ M  ·  VEHICLE ACCESS AT REAR", At( fw, 7.5f, .095f, 47.85f ), fw.n, .2f, pale );
		B( "conc" ); Top( CONCR, x0 + .1f, x1 - .05f, y0, y1 - .1f, FN ); B( "white" ); Under( SMOOTH, x0 + .1f, x1 - .1f, y0, y1 - .1f, RU - .3f ); foreach ( float x in new[] { -23.5f, -18.7f, -13.9f } ) OB( Fr( x, y0, 0, 1 ), SMOOTH, -.15f, .15f, 0, 14.8f, RU - .7f, RU - .3f ); B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0, y1 - .1f, RU );
		Roller( fe, 8, 12.4f, FN, 47.0f, .3f ); DrV( x1 - .15f, y0 + 3.6f, FN, SEC, -100, new Color( .35f, .42f, .4f ) ); foreach ( float x in new[] { -25.8f, -21.1f, -16.3f, -11.6f } ) foreach ( float y in new[] { 21.5f, 25.5f, 29.5f } ) Troffer( x, y, RU - .32f, false ); Lit( -18.6f, 25, 47f, 16, 2f ); P( "consumerunit", x1 - .31f, 24, FN + 1.7f, 180 ); P( "aircon_unit_large_64x64_a", -16, 27, RU, 0 );
	}
	Downpipe( e, .4f, 43.1f, RN - .3f ); Downpipe( e, 17.4f, 43.1f, RN - .3f ); Downpipe( s, 18.9f, 43.1f, 50f ); Put( WUNIT, At( e, 9.4f, -.02f, 46.3f ), -90, root ); for ( int i = 0; i < 3; i++ ) Put( "electricalmeter", At( e, 8f + i * .32f, .02f, 44.8f ), 0, root, 1.15f ); P( "metalwheelybin02", -8.2f, 9.4f, 43.1f, 0 ); P( BINS, -8.5f, 16.4f, 43.1f, 0 ); Put( SECL, At( e, 11.4f, 0, 46.6f ), -90, root );
	P( "aircon_unit_large_64x64_a", -18, 9, RN, 0 ); P( S + "industrial/roof_vents/roof_vent_2.vmdl", -13, 5, RN, 0 ); P( "satellite_dish2", -11, 14, RN + 1, 200 ); B( "pipe" ); Tube( METAL, L( -11, 14, RN ), L( -11, 14, RN + 1.2f ), .04f, -1, 8 ); B( "brick" ); OB( Fr( -24, 16.2f, 0, -1 ), BRICK_R, 0, 1.6f, -.45f, .45f, RN, RN + 2.2f ); B( "pre" ); OB( Fr( -24, 16.2f, 0, -1 ), PRE, -.08f, 1.68f, -.53f, .53f, RN + 2.2f, RN + 2.34f );
}
cancellationToken.ThrowIfCancellationRequested();

// ---------- glazed door leaves, each its own hinged object ----------
foreach ( var (st, hinge, dir, w, h, open) in glazedLeaves )
{
	faces = new(); var k = new GameObject( true, "Glass door" ); k.Parent = doors; var f = (hinge.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float z = hinge.z;
	OB( f, PLAIN, 0, .1f, -.022f, .022f, z, z + h ); OB( f, PLAIN, w - .1f, w, -.022f, .022f, z, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z + h - .1f, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z, z + .26f ); OB( f, METAL, w - .075f, w - .05f, -.075f, .075f, z + .85f, z + 1.3f );
	var a = Flush( "Leaf", k, true, 0, styles[st].c ); OB( f, GLASS, .1f, w - .1f, -.004f, .004f, z + .26f, z + h - .1f ); var b = Flush( "Leaf glass", k, true ); a.Static = b.Static = false; var pa = a.GameObject.WorldPosition; var pb = b.GameObject.WorldPosition;
	k.WorldPosition = hinge * U; a.GameObject.WorldPosition = pa; b.GameObject.WorldPosition = pb; k.WorldRotation = Rotation.FromYaw( open ); Hinge( k, -open );
}
var counts = new Dictionary<string, int>(); var names = new Dictionary<string, string> { ["X"] = "HQ exterior", ["S"] = "HQ stairs", ["G"] = "HQ ground floor", ["C"] = "HQ cells", ["U"] = "HQ second floor", ["T"] = "HQ third floor", ["R"] = "HQ roof", ["Y"] = "Secure yard", ["M"] = "Motor pool", ["N"] = "Capitol Avenue shops" }; var parents = names.ToDictionary( p => p.Key, p => { var g = new GameObject( true, p.Value ); g.Parent = root; return g; } );
foreach ( var (key, list) in buckets )
{
	cancellationToken.ThrowIfCancellationRequested(); var part = key.Split( '|' ); var s = styles[part[1]]; counts[part[0]] = counts.GetValueOrDefault( part[0] ) + list.Count;
	for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).ToList(); Flush( part[1], parents[part[0]], s.solid, s.smooth, s.c, part[1] is not ("glass" or "emit" or "joint" or "paint" or "red" or "paper") ); }
}
return new { faceTotal, counts, objects = root.GetAllObjects( true ).Count(), texts, doorCount, lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
