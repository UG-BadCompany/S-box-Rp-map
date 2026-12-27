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

#line 1 "dt_retail.cs"
// Downtown Retail. C2R3: Foundry Arcade (former Holloway's department store), lock-ups, court. C1R3: Capitol Market Hall, shop row, alley, car park.
// Run: python sb.py cs lib.cs dt_retail.cs   Helpers up to "SITE DATA" are copied from downtown.cs.
const string S = "models/sbox/", MS = "materials/sbox/";
const string BRICK_A = "wall_brick_d", BRICK_B = "wall_brick_e", BRICK_C = "wall_brick_paint_02", BRICK_OLD = "wall_brick_b", STONE = MS + "wall/block_c.vmat", WALK = "conc_pol_pnt_01", PLAIN = "floor_painted_asphalt", TRIM = PLAIN, METAL = "metal_painted_c",
	PLASTER = MS + "wall/concrete_painted_a.vmat", GLASS = MS + "glass/glass_a.vmat", DARKGLASS = "glass_a", FROST = "glass_opaque_a", BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", CONCR = "concrete_pol_01",
	WOOD = MS + "trimsheets/wood/wood_trim_polished.vmat", BOARDS = "woodenflooringc", OLDBOARDS = "woodenflooringa", CHECK = MS + "floor/tile_b.vmat", WHITETILE = "floortilec", WALLTILE = MS + "wall/tile_a.vmat", CEIL = MS + "ceiling/ceiling_tiles_a.vmat",
	EMIT = MS + "fx/light_100.vmat", DIRT = "floor_dirt_a", CORR = "corrugated_roof_a", WOODA = "wood_a", SMOOTH = MS + "ceiling/ceiling_plaster_01.vmat", GRASS = "floor_grass_a";
await Mats( BRICK_A, BRICK_B, BRICK_C, BRICK_OLD, STONE, WALK, PLAIN, METAL, PLASTER, GLASS, DARKGLASS, FROST, BITUMEN, ASPH, PAVER, CONCR, WOOD, BOARDS, OLDBOARDS, CHECK, WHITETILE, WALLTILE, CEIL, EMIT, DIRT, CORR, WOODA, SMOOTH, GRASS );
const string LADDER = S + "industrial/metal_ladder_01/metal_ladder_01.vmdl", MFRAME = S + "doors/doorframes/doorframe_metal_single.vmdl", WFRAME = S + "doors/doorframes/doorframe_single.vmdl", CHAIR = S + "home/bentwood_chair/bentwood_chair.vmdl", REG = S + "shop/cash_register/cash_register.vmdl", BENCH = S + "park/timber_park_bench/timber_park_bench.vmdl", EXT = S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", HBAY = S + "industrial/industrial_light/industrial_light.vmdl", PALLET = S + "warehouse/wooden_pallet/pallet.vmdl", CART1 = S + "warehouse/cardboard_carton_01/cardboard_carton_01.vmdl", CART2 = S + "warehouse/cardboard_carton_02/cardboard_carton_02.vmdl", WC = S + "bathroom/toilet_a/toilet_a.vmdl", SINK = S + "bathroom/sink/sink_01.vmdl", DRYER = S + "bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl", VENT = S + "industrial/roof_vents/roof_vent_", ARM = S + "home/upholstered_armchair/upholstered_armchair.vmdl", CLOCK = S + "home/clock_01/clock_01.vmdl", TV = S + "home/tv/tv.vmdl", BARBER = S + "home/dentist_chair/dentist_chair.vmdl";
await Models( $@"{MFRAME} {WFRAME} {CHAIR} {REG} {BENCH} {EXT} {HBAY} {PALLET} {CART1} {CART2} {WC} {SINK} {DRYER} {VENT}1.vmdl {VENT}2.vmdl {VENT}4.vmdl {ARM} {CLOCK} {TV} {BARBER} wooden_door_01b wooden_door_01d metal_door_01a metaldoor03a metaldoor04a
	pendant_light fridge chestfreezer old_cooker washingmachine toolchest wheelbarrow step_ladder_02 {LADDER} paint_can electricalindustrialpanel1 electricalmeter consumerunit aircon_unit_large_64x64_a aircon_unit_large_128x64_a {S}industrial/aircon_unit_wall/aircon_unit_large_wall.vmdl {S}street/security_light/security_light.vmdl
	{S}shop/trolley/trolley.vmdl {S}shop/shopping_basket/shopping_basket.vmdl {S}kitchen/kitchen_work_counter_04/kitchen_work_counter_04.vmdl {S}home/wooden_table_01/wooden_table_01.vmdl {S}home/wooden_table_03/wooden_table_03.vmdl {S}home/picture_frame_01/picture_frame_01.vmdl oak_tree_3 beech_hedge_40x64 street_bin metal_wheely_bin metalwheelybin02 metalwheelybin04 {S}street/binbags/binbag_pile_a1.vmdl
	vista_car vista_van vista_pickup vista_truck {S}office/office_chair/office_chair.vmdl wooden_desk_01 {S}industrial/lockers/locker_group_01.vmdl trench_cover {S}street/parking_bollard/parking_bollard.vmdl" );
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.2f; repeat[CHECK] = 2.6f; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[WALLTILE] = 2.4f;
var root = Root( "Downtown Retail" );

// ---------- grouped geometry: "building|style" ----------
var styles = new Dictionary<string, (Color c, float smooth, bool solid)>
{
	["base"] = (Color.White, 0, true), ["buff"] = (new Color( .80f, .66f, .47f ), 0, true), ["buffrear"] = (new Color( .58f, .47f, .34f ), 0, true), ["drain"] = (new Color( .45f, .45f, .44f ), 0, true), ["cwall"] = (new Color( 1f, .93f, .80f ), 0, true), ["blind"] = (new Color( .66f, .61f, .50f ), 0, true), ["void"] = (new Color( .02f, .022f, .025f ), 0, false), ["stone"] = (new Color( .80f, .75f, .66f ), 0, true), ["greystone"] = (new Color( .62f, .61f, .58f ), 0, true), ["lime"] = (new Color( .95f, .92f, .86f ), 0, true), ["conc"] = (new Color( .72f, .71f, .68f ), 0, true),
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

// ==================================================== SITE DATA ====================================================
foreach ( var (k, r, g, b) in new[] { ("granite", .13f, .135f, .15f), ("gold", .70f, .52f, .22f), ("iron", .34f, .45f, .40f), ("navy", .05f, .08f, .16f), ("mustard", .60f, .38f, .08f), ("teal", .05f, .20f, .21f), ("maroon", .26f, .04f, .05f), ("asph", .80f, .80f, .81f), ("lawn", .75f, .85f, .62f), ("paver", .84f, .81f, .76f), ("shutter", .46f, .50f, .52f), ("terrazzo", .88f, .84f, .76f), ("roofm", .42f, .46f, .47f), ("pinkbrick", .86f, .72f, .62f), ("creambrick", .95f, .88f, .74f), ("dinerwall", .84f, .88f, .84f),
	("pR", .27f, .06f, .05f), ("pG", .07f, .14f, .09f), ("pB", .07f, .11f, .19f), ("pY", .46f, .33f, .12f), ("pW", .60f, .56f, .47f), ("pK", .05f, .045f, .045f), ("pT", .22f, .13f, .07f), ("board", .62f, .50f, .36f) } ) styles[k] = (new Color( r, g, b ), 0, true);
styles["paintwall"] = (new Color( .80f, .765f, .69f ), 0, true); styles["verdi"] = (new Color( .22f, .42f, .35f ), 40, true); styles["stonecurve"] = (new Color( .95f, .92f, .86f ), 30, true); styles["awngreen"] = (new Color( .06f, .16f, .11f ), 0, false); styles["awncream"] = (new Color( .82f, .78f, .66f ), 0, false);
var rnd = new Random( 1926 ); float Rn( float a, float b ) => a + (float)rnd.NextDouble() * (b - a);
(Vector3 o, Vector3 u, Vector3 n) FL( float x0, float y0, float x1, float y1 ) { var e = V3( x1 - x0, y1 - y0, 0 ).Normal; return (V3( x0, y0, 0 ), e, V3( e.y, -e.x, 0 )); }
void Poly( string m, float z, bool up, params Vector2[] p ) { var q = p.Select( v => V3( v.x, v.y, z ) ); Face( m, (up ? q : q.Reverse()).ToArray() ); }
Vector2 P2( float x, float y ) => new( x, y );
// Arched head inside a rectangular opening: corner fill, soffit, archivolt.
void ArchHead( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float zt, float rise, string mat, string st, bool key = true, int seg = 10, float deep = .3f )
{
	B( st ); float c = (a0 + a1) / 2, r = (a1 - a0) / 2; float Z( float t ) => zt - rise + rise * MathF.Sin( t ); float A( float t ) => c - r * MathF.Cos( t ); float q0 = 1 + .22f / r;
	for ( int i = 0; i < seg; i++ )
	{
		float t0 = MathF.PI * i / seg, t1 = MathF.PI * (i + 1) / seg; FQ( f, mat, V3( A( t0 ), 0, Z( t0 ) ), V3( A( t1 ), 0, Z( t1 ) ), V3( A( t1 ), 0, zt ), V3( A( t0 ), 0, zt ) ); FQ( f, mat, V3( A( t0 ), -deep, Z( t0 ) ), V3( A( t1 ), -deep, Z( t1 ) ), V3( A( t1 ), 0, Z( t1 ) ), V3( A( t0 ), 0, Z( t0 ) ) );
		FQ( f, mat, V3( A( t1 ), -deep, Z( t1 ) ), V3( A( t0 ), -deep, Z( t0 ) ), V3( A( t0 ), -deep, zt ), V3( A( t1 ), -deep, zt ) );
		Vector3 O( float t, float s, float d ) => V3( c - r * s * MathF.Cos( t ), d, zt - rise + (rise + r * (s - 1)) * MathF.Sin( t ) ); FQ( f, mat, O( t0, 1, .05f ), O( t1, 1, .05f ), O( t1, q0, .05f ), O( t0, q0, .05f ) ); FQ( f, mat, O( t0, q0, .05f ), O( t1, q0, .05f ), O( t1, q0, 0 ), O( t0, q0, 0 ) ); FQ( f, mat, O( t0, 1, 0 ), O( t1, 1, 0 ), O( t1, 1, .05f ), O( t0, 1, .05f ) );
	}
	if ( key ) OB( f, mat, c - .13f, c + .13f, 0, .11f, zt - .08f, zt + .32f );
}
// Roller shutter at an opening: guides, housing inside, slats down to `down` above the sill (1 = shut).
void Roller( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, float t, float shut, string st = "shutter" )
{
	B( st ); foreach ( float a in new[] { a0, a1 - .1f } ) OB( f, METAL, a, a + .1f, -t + .02f, -t + .14f, z0, z1 ); OB( f, METAL, a0 - .1f, a1 + .1f, -t - .42f, -t - .001f, z1 - .05f, z1 + .42f );
	float zb = z1 - (z1 - z0) * shut, d = -t + .08f; for ( float z = zb + .1f; z < z1 - .001f; z += .12f ) { float zt = MathF.Min( z + .12f, z1 ), zm = (z + zt) / 2; FQ( f, METAL, V3( a0 + .1f, d, z ), V3( a1 - .1f, d, z ), V3( a1 - .1f, d + .035f, zm ), V3( a0 + .1f, d + .035f, zm ) ); FQ( f, METAL, V3( a0 + .1f, d + .035f, zm ), V3( a1 - .1f, d + .035f, zm ), V3( a1 - .1f, d, zt ), V3( a0 + .1f, d, zt ) ); }
	FQ( f, METAL, V3( a1 - .1f, d - .012f, zb ), V3( a0 + .1f, d - .012f, zb ), V3( a0 + .1f, d - .012f, z1 ), V3( a1 - .1f, d - .012f, z1 ) ); OB( f, METAL, a0 + .1f, a1 - .1f, d - .03f, d + .045f, zb, zb + .1f );
}
// Shelving against a wall (n points into the room) stocked with simple packaged goods or books.
void Shelves( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, float h, int n, float dep, string mat, string st, string[] goods, float w0, float w1, float h0, float h1, float fill = .88f )
{
	B( st ); int bay = Math.Max( 1, (int)MathF.Round( (a1 - a0) / 1.1f ) ); for ( int i = 0; i <= bay; i++ ) { float a = a0 + (a1 - a0) * i / bay; OB( f, mat, MathF.Max( a - .018f, a0 ), MathF.Min( a + .018f, a1 ), 0, dep, z, z + h ); }
	OB( f, mat, a0, a1, 0, .015f, z, z + h ); OB( f, mat, a0 - .02f, a1 + .02f, 0, dep + .02f, z + h, z + h + .04f );
	for ( int k = 0; k < n; k++ )
	{
		float zs = z + .1f + (h - .1f) * k / n; B( st ); OB( f, mat, a0, a1, .015f, dep, zs - .025f, zs ); float room = (h - .1f) / n - .06f;
		void Item( float a, float w, float hh, float dd ) { FQ( f, PLAIN, V3( a, dd, zs ), V3( a + w, dd, zs ), V3( a + w, dd, zs + hh ), V3( a, dd, zs + hh ) ); FQ( f, PLAIN, V3( a, dd, zs + hh ), V3( a + w, dd, zs + hh ), V3( a + w, dep * .08f, zs + hh ), V3( a, dep * .08f, zs + hh ) ); FQ( f, PLAIN, V3( a + w, dd, zs ), V3( a + w, dep * .08f, zs ), V3( a + w, dep * .08f, zs + hh ), V3( a + w, dd, zs + hh ) ); FQ( f, PLAIN, V3( a, dep * .08f, zs ), V3( a, dd, zs ), V3( a, dd, zs + hh ), V3( a, dep * .08f, zs + hh ) ); }
		if ( w1 < .14f ) { for ( float a = a0 + .03f; a < a1 - w1; ) { float w = Rn( w0, w1 ); if ( rnd.NextDouble() < fill ) { B( goods[rnd.Next( goods.Length )] ); Item( a, w, MathF.Min( Rn( h0, h1 ), room ), Rn( .7f, .8f ) * dep ); } a += w + .003f; } continue; }
		// shop goods stand in facings: a few of the same pack side by side, each with a label
		for ( float a = a0 + .04f; a < a1 - .1f; ) { float w = Rn( w0, w1 ) * .62f, hh = MathF.Min( Rn( h0, h1 ), room ), dd = Rn( .82f, .92f ) * dep; int run = rnd.Next( 2, 5 ); string g = goods[rnd.Next( goods.Length )], lab = g == "pW" ? "pR" : rnd.Next( 3 ) == 0 ? "pY" : "pW"; bool gap = rnd.NextDouble() > fill; for ( int i = 0; i < run && a + w < a1 - .03f; i++ ) { if ( !gap && !(i == run - 1 && rnd.Next( 3 ) == 0) ) { B( g ); Item( a, w, hh, dd ); B( lab ); FQ( f, PLAIN, V3( a + w * .08f, dd + .002f, zs + hh * .3f ), V3( a + w * .92f, dd + .002f, zs + hh * .3f ), V3( a + w * .92f, dd + .002f, zs + hh * .72f ), V3( a + w * .08f, dd + .002f, zs + hh * .72f ) ); } a += w + .01f; } a += .03f; }
	}
}
void Counter( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float dep, float z, string st, string topMat = WOOD, string topSt = "base", float h = 1f )
{
	B( st ); OB( f, PLAIN, a0, a1, -dep, 0, z + .1f, z + h ); OB( f, PLAIN, a0 + .04f, a1 - .04f, -dep + .04f, -.05f, z, z + .1f ); int n = Math.Max( 1, (int)((a1 - a0) / 1f) ); for ( int i = 0; i < n; i++ ) { float l = a0 + (a1 - a0) * i / n, r = a0 + (a1 - a0) * (i + 1) / n; OB( f, PLAIN, l + .08f, r - .08f, 0, .018f, z + .2f, z + h - .12f ); } B( topSt ); OB( f, topMat, a0 - .04f, a1 + .04f, -dep - .04f, .05f, z + h, z + h + .05f );
}
void Partition( float x0, float y0, float x1, float y1, float z, float zt, string sa, string sb, params (float a0, float a1, float z0, float z1)[] ops ) { var f = FL( x0, y0, x1, y1 ); f.o += f.n * .1f; Wall( f, (V3( x1 - x0, y1 - y0, 0 )).Length, z, zt, .2f, PLAIN, PLAIN, sa == "wall" ? "paintwall" : sa, sb == "wall" ? "paintwall" : sb, ops ); }
void PlantBox( float x0, float y0, float x1, float y1, float z, int hedges )
{
	var f = Fr( x0, y0, 0, -1 ); B( "conc" ); foreach ( var (a, b, c, d) in new[] { (x0, x1, y0, y0 + .18f), (x0, x1, y1 - .18f, y1), (x0, x0 + .18f, y0 + .18f, y1 - .18f), (x1 - .18f, x1, y0 + .18f, y1 - .18f) } ) Box( CONCR, V3( a, c, z - .2f ), V3( b, d, z + .5f ) );
	B( "base" ); Top( DIRT, x0 + .18f, x1 - .18f, y0 + .18f, y1 - .18f, z + .4f ); bool ew = x1 - x0 > y1 - y0; for ( int i = 0; i < hedges; i++ ) { float t = (i + .5f) / hedges; Put( "beech_hedge_40x64", V3( ew ? x0 + (x1 - x0) * t : (x0 + x1) / 2, ew ? (y0 + y1) / 2 : y0 + (y1 - y0) * t, z + .4f ), ew ? 90 : 0, root, .8f, null, false ); }
}
void Tree( float x, float y, float z, float s, string id = "oak_tree_3" )
{
	Put( id, V3( x, y, z - .05f ), x * 37 % 360, root, s, null, false ); var trunk = new GameObject( true, "Trunk" ); trunk.Parent = root; trunk.WorldPosition = V3( x, y, z ) * U; trunk.Tags.Add( "world" ); var cap = trunk.Components.Create<CapsuleCollider>(); cap.Start = Vector3.Zero; cap.End = Vector3.Up * 70; cap.Radius = 6; cap.Static = true;
}
void Stripe( float x0, float y0, float x1, float y1, float w, float z ) { var a = V3( x0, y0, z ); var b = V3( x1, y1, z ); var s = Vector3.Cross( Vector3.Up, (b - a).Normal ) * (w / 2); B( "paint" ); Quad( PLAIN, a - s, b - s, b + s, a + s ); }
void Awning( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, float drop, float reach, string sa, string sb )
{
	int n = Math.Max( 3, (int)((a1 - a0) / .42f) ); for ( int i = 0; i < n; i++ ) { float l = a0 + (a1 - a0) * i / n, r = a0 + (a1 - a0) * (i + 1) / n; B( i % 2 == 0 ? sa : sb ); FQ( f, PLAIN, V3( l, reach, z - drop ), V3( r, reach, z - drop ), V3( r, .02f, z ), V3( l, .02f, z ) ); FQ( f, PLAIN, V3( r, reach, z - drop - .02f ), V3( l, reach, z - drop - .02f ), V3( l, .02f, z - .02f ), V3( r, .02f, z - .02f ) ); FQ( f, PLAIN, V3( l, reach, z - drop - .24f ), V3( r, reach, z - drop - .24f ), V3( r, reach, z - drop ), V3( l, reach, z - drop ) ); FQ( f, PLAIN, V3( r, reach - .01f, z - drop - .24f ), V3( l, reach - .01f, z - drop - .24f ), V3( l, reach - .01f, z - drop ), V3( r, reach - .01f, z - drop ) ); }
	B( "black" ); foreach ( float a in new[] { a0 + .03f, a1 - .03f } ) Bar( METAL, At( f, a, .02f, z - drop - .02f ), At( f, a, reach, z - drop - .02f ), .025f, .025f );
}

// ================= FOUNDRY ARCADE, x -396..-340.1, y -264 up to Foundry Street, 4 storeys round a skylit atrium =================
float[] LV = { 43.18f, 48.36f, 52.53f, 56.70f, 60.87f };
const float AX0 = -396, AX1 = -340.1f, AY0 = -264, CX = -344.76f, CY = -205.2f, EY = -208.4f, VX0 = -376, VX1 = -360, VY0 = -253, VY1 = -232, UW = -380.3f, UE = -355.6f, YS = -257.4f, YN = -228.5f, YA = -246.8f, YB = -236.2f;
float NY( float x ) => -225 + (x + 396) * .38640f;
Vector2[] Cell( float x0, float x1, float y0, float ins = .1f ) => x1 > CX ? new[] { P2( x0, y0 ), P2( x1, y0 ), P2( x1, CY - (x1 - CX) * .6867f - ins ), P2( CX, CY - ins ), P2( x0, NY( x0 ) - ins ) } : new[] { P2( x0, y0 ), P2( x1, y0 ), P2( x1, NY( x1 ) - ins ), P2( x0, NY( x0 ) - ins ) };
{
	bld = "A"; float F = LV[0], R = LV[4], Par = R + 1.25f; const float T = .45f, G1 = 47.0f;
	var fs = FL( AX0, AY0, AX1, AY0 ); var fe = FL( AX1, AY0, AX1, EY ); var fc = FL( AX1, EY, CX, CY ); var fn = FL( CX, CY, AX0, -225 ); var fw = FL( AX0, -225, AX0, AY0 ); float Ls = AX1 - AX0, Le = EY - AY0, Lc = V3( CX - AX1, CY - EY, 0 ).Length, Ln = V3( AX0 - CX, -225 - CY, 0 ).Length, Lw = 39; const float PT = 5.3f;
	// kinds: D display, E main entrance, S shop door, R roller door, B blank panel
	void Facade( (Vector3 o, Vector3 u, Vector3 n) f, float L, float mg, string kinds )
	{
		int nb = kinds.Length; var ops = new List<(float, float, float, float)>(); float C( int k ) => mg + PT * (k + .5f);
		for ( int k = 0; k < nb; k++ ) { float c = C( k ); if ( kinds[k] != 'B' ) ops.Add( (c - 2.15f, c + 2.15f, F, G1) ); for ( int l = 1; l < 4; l++ ) ops.Add( (c - 1.8f, c + 1.8f, LV[l] + .75f, LV[l] + 3.3f) ); }
		Wall( f, L, 42.4f, R, T, STONE, PLAIN, "lime", "paintwall", ops.ToArray() ); Wall( f, L, R, Par, T, STONE, BRICK_OLD, "lime", "soot" );
		for ( int k = 0; k < nb; k++ )
		{
			float c = C( k ), a0 = c - 2.15f, a1 = c + 2.15f;
			if ( kinds[k] == 'D' ) Screen( f, a0, a1, -.2f, F - .03f, G1, .55f, F + 2.95f, 3, "bronze", PLAIN, "granite" );
			if ( kinds[k] is 'E' or 'S' ) Shop( f, a0, a1, F - .02f, G1, kinds[k] == 'E' ? c - 1.3f : c - .75f, kinds[k] == 'E' ? c + 1.3f : c + .75f, 0, kinds[k] == 'E' ? 0 : .55f, "bronze", PLAIN, "granite", 47.8f, 100 );
			if ( kinds[k] == 'R' ) Roller( f, a0, a1, F - .02f, G1, T, .16f );
			if ( kinds[k] == 'D' && k % 2 == 1 ) Awning( f, a0 - .1f, a1 + .1f, G1 + .1f, .75f, 1.25f, "awngreen", "awncream" );
			B( "lime" ); OB( f, PLASTER, a0 - .02f, a1 + .02f, 0, .09f, G1, G1 + .22f ); OB( f, PLASTER, c - .14f, c + .14f, 0, .17f, G1 - .02f, G1 + .34f );
			for ( int l = 1; l < 4; l++ )
			{
				float z = LV[l] + .75f, zt = LV[l] + 3.3f, b0 = c - 1.8f, b1 = c + 1.8f; Win( f, b0, b1, z, zt, "bronze", GLASS, 3, false, .24f ); B( "bronze" ); OB( f, PLAIN, b0 + .05f, b1 - .05f, -.31f, -.23f, z + 1.75f, z + 1.82f );
				if ( l > 1 ) { OB( f, PLAIN, b0, b1, -.01f, .05f, LV[l] - .75f, LV[l] + .62f ); for ( int i = 0; i < 3; i++ ) OB( f, PLAIN, b0 + .12f + i * 1.16f, b0 + 1.12f + i * 1.16f, .05f, .08f, LV[l] - .6f, LV[l] + .47f ); }
				B( "lime" ); OB( f, PLASTER, b0 - .04f, b1 + .04f, -.24f, .1f, z - .12f, z );
			}
			ArchHead( f, c - 1.8f, c + 1.8f, LV[3] + 3.3f, .8f, PLASTER, "lime" );
		}
		// piers: granite plinth, banded shaft, giant pilaster with base and capital
		for ( int k = 0; k <= nb; k++ )
		{
			float a = mg + PT * k, h = .5f; if ( k == 0 && mg < .8f || k == nb && L - a < .8f ) h = MathF.Min( .5f, MathF.Min( a, L - a ) - .01f );
			B( "granite" ); OB( f, PLAIN, a - h - .0f, a + h + .0f, 0, .16f, 42.6f, F + .85f ); B( "lime" ); for ( int i = 0; i < 4; i++ ) OB( f, STONE, a - h, a + h, 0, .11f, F + .88f + i * .79f, F + .88f + i * .79f + .75f );
			OB( f, STONE, a - .55f, a + .55f, 0, .3f, 48.55f, R - 1.35f ); OB( f, PLASTER, a - .62f, a + .62f, 0, .38f, 48.25f, 48.55f ); OB( f, PLASTER, a - .6f, a + .6f, 0, .36f, R - 1.35f, R - 1.25f ); OB( f, PLASTER, a - .66f, a + .66f, 0, .43f, R - 1.15f, R - .92f ); B( "gold" ); OB( f, PLAIN, a - .3f, a + .3f, .3f, .33f, R - 1.8f, R - 1.45f );
		}
	}
	Facade( fn, Ln, .965f, "SDDDEDDDDD" ); Facade( fe, Le, 1.3f, "BDDDDDDSDD" ); Facade( fw, Lw, .95f, "DSDDDRB" );
	// chamfered corner with its own entrance
	{
		float c = Lc / 2; Wall( fc, Lc, 42.4f, R, T, STONE, PLAIN, "lime", "paintwall", new[] { (c - 1.95f, c + 1.95f, F, G1) }.Concat( Enumerable.Range( 1, 3 ).Select( l => (c - 1.5f, c + 1.5f, LV[l] + .75f, LV[l] + 3.3f) ) ).ToArray() ); Wall( fc, Lc, R, Par, T, STONE, BRICK_OLD, "lime", "soot" );
		Shop( fc, c - 1.95f, c + 1.95f, F - .02f, G1, c - 1.25f, c + 1.25f, 0, 0, "bronze", PLAIN, "granite", 47.8f, 100 ); foreach ( float s in new[] { -1f, 1f } ) { B( "granite" ); OB( fc, PLAIN, c + s * 2.35f - .38f, c + s * 2.35f + .38f, 0, .16f, 42.6f, F + .85f ); B( "lime" ); OB( fc, STONE, c + s * 2.3f - .3f, c + s * 2.3f + .3f, 0, .3f, F + .85f, R - 1.35f ); OB( fc, PLASTER, c + s * 2.3f - .38f, c + s * 2.3f + .38f, 0, .43f, R - 1.35f, R - .92f ); }
		for ( int l = 1; l < 4; l++ ) { float z = LV[l] + .75f, zt = LV[l] + 3.3f; Win( fc, c - 1.5f, c + 1.5f, z, zt, "bronze", GLASS, 3, false, .24f ); B( "bronze" ); OB( fc, PLAIN, c - 1.45f, c + 1.45f, -.31f, -.23f, z + 1.75f, z + 1.82f ); if ( l > 1 ) OB( fc, PLAIN, c - 1.5f, c + 1.5f, -.01f, .06f, LV[l] - .75f, LV[l] + .62f ); B( "lime" ); OB( fc, PLASTER, c - 1.55f, c + 1.55f, -.24f, .1f, z - .12f, z ); }
		ArchHead( fc, c - 1.5f, c + 1.5f, LV[3] + 3.3f, .8f, PLASTER, "lime" );
	}
	// rear: plain brick, regular windows, loading openings
	{
		var ops = new List<(float, float, float, float)>(); for ( int l = 1; l < 4; l++ ) for ( int k = 0; k < 10; k++ ) { float c = 1.45f + PT * (k + .5f); ops.Add( (c - .95f, c + .95f, LV[l] + 1f, LV[l] + 3.1f) ); } int nu = ops.Count;
		ops.Add( (19.4f, 23f, F, F + 3.6f) ); ops.Add( (33f, 36f, F + 1f, F + 4.1f) ); ops.Add( (38.5f, 41.5f, F + 1f, F + 4.1f) ); ops.Add( (6.7f - HW, 6.7f + HW, F, F + DH) ); foreach ( float a in new[] { 9.8f, 13.6f, 48f, 52f } ) ops.Add( (a - .7f, a + .7f, F + 2f, F + 3.1f) );
		Wall( fs, Ls, 42.4f, R, T, BRICK_B, PLAIN, "base", "paintwall", ops.ToArray() ); Wall( fs, Ls, R, Par, T, BRICK_B, BRICK_OLD, "base", "soot" );
		for ( int i = 0; i < ops.Count; i++ ) { var (a0, a1, z0, z1) = ops[i]; if ( i < nu ) { Win( fs, a0, a1, z0, z1, "bronze", GLASS, 2, false, .14f ); B( "bronze" ); OB( fs, PLAIN, a0, a1, -.22f, -.13f, z0 + 1.3f, z0 + 1.36f ); SillLintel( fs, a0, a1, z0, z1, "conc", TRIM, .22f ); } if ( i >= nu + 4 ) { Win( fs, a0, a1, z0, z1, "bronze", FROST, 2, false, .14f ); SillLintel( fs, a0, a1, z0, z1, "conc", TRIM, .2f ); } }
		Roller( fs, 19.4f, 23f, F - .02f, F + 3.6f, T, .12f ); Roller( fs, 33f, 36f, F + 1f, F + 4.1f, T, .1f ); Roller( fs, 38.5f, 41.5f, F + 1f, F + 4.1f, T, 1 ); B( "darkpipe" ); foreach ( float a in new[] { 33f, 38.5f } ) foreach ( float b in new[] { a + .1f, a + 2.6f } ) OB( fs, PLAIN, b, b + .3f, 0, .16f, F + .35f, F + .95f );
		B( "yellow" ); foreach ( float a in new[] { 19f, 23.4f } ) Tube( METAL, At( fs, a, .5f, F - .1f ), At( fs, a, .5f, F + 1.05f ), .08f, -1, 14 ); B( "conc" ); OB( fs, METAL, 32.4f, 42.1f, 0, 2.2f, G1 + .75f, G1 + .9f ); B( "black" ); foreach ( float a in new[] { 32.5f, 37.2f, 42f } ) Bar( METAL, At( fs, a, .02f, G1 + 1.9f ), At( fs, a, 2.05f, G1 + .9f ), .04f, .04f );
		// steps to the dock level
		B( "conc" ); for ( int i = 0; i < 5; i++ ) OB( fs, CONCR, 30.2f + i * .3f, 32.9f, .0f, 1.25f, F - .3f, F - .06f + (i + 1) * .2118f ); OB( fs, CONCR, 31.7f, 43, 0, 1.25f, F - .3f, F + .999f ); B( "yellow" ); Rail( At( fs, 30.4f, 1.2f, F + .1f ), At( fs, 31.8f, 1.2f, F + 1f ), 1f, .5f ); Rail( At( fs, 31.8f, 1.2f, F + 1f ), At( fs, 32.9f, 1.2f, F + 1f ), 1f, .5f );
		DoorAt( AX0 + 6.7f, AY0 + T / 2, F, 90, "metaldoor04a", MFRAME, 0, new Color( .3f, .36f, .33f ) ); Text( "FIRE EXIT  KEEP CLEAR", At( fs, 6.7f, .02f, F + 3.2f ), fs.n, .12f, new Color( .9f, .88f, .8f ) ); Text( "GOODS IN", At( fs, 21.2f, .02f, F + 4.15f ), fs.n, .32f, new Color( .92f, .9f, .82f ) ); Text( "DOCK 1", At( fs, 34.5f, .02f, F + 4.65f ), fs.n, .22f, new Color( .92f, .9f, .82f ) ); Text( "DOCK 2", At( fs, 40f, .02f, F + 4.65f ), fs.n, .22f, new Color( .92f, .9f, .82f ) );
		foreach ( float a in new[] { .5f, 28f, 55.4f } ) Downpipe( fs, a, 43.05f, R - .4f ); Put( "electricalindustrialpanel1", At( fs, 45f, 0, 44.7f ), -90, root ); Put( S + "industrial/aircon_unit_wall/aircon_unit_large_wall.vmdl", At( fs, 27f, 0, 45.6f ), -90, root ); Put( S + "street/security_light/security_light.vmdl", At( fs, 24.6f, 0, 47.4f ), -90, root );
		Text( "HOLLOWAY'S", At( fs, 28f, .02f, R + .55f ), fs.n, .8f, new Color( .86f, .82f, .72f, .7f ), "Georgia" );
	}
	// belts, cornice, parapet
	var line = new[] { P2( AX1, AY0 ), P2( AX1, EY ), P2( CX, CY ), P2( AX0, -225 ), P2( AX0, AY0 ) };
	B( "lime" ); Sweep( PLASTER, new Vector2[] { new( 0, 47.62f ), new( .14f, 47.66f ), new( .14f, 47.86f ), new( .34f, 48.0f ), new( .4f, 48.14f ), new( .4f, 48.24f ), new( 0, 48.32f ) }, line );
	Sweep( PLASTER, new Vector2[] { new( 0, R - .92f ), new( .44f, R - .92f ), new( .44f, R - .45f ), new( .54f, R - .38f ), new( .54f, R - .22f ), new( 1.02f, R - .16f ), new( 1.02f, R + .04f ), new( 1.1f, R + .1f ), new( 1.2f, R + .28f ), new( 1.2f, R + .36f ), new( 0, R + .5f ) }, line );
	foreach ( var (f, l) in new[] { (fn, Ln), (fe, Le), (fw, Lw), (fc, Lc) } ) { int n = (int)(l / .75f); for ( int i = 0; i <= n; i++ ) { float a = .2f + (l - .4f) * i / n; OB( f, PLASTER, a - .1f, a + .1f, .5f, .92f, R - .38f, R - .16f ); } }
	Coping( line, Par, "lime", PLASTER, T ); Coping( new[] { P2( AX0, AY0 ), P2( AX1, AY0 ) }, Par, "greystone", TRIM, T );
	// attic panel, names, marquees
	{
		float c = .965f + PT * 4.5f; B( "lime" ); OB( fn, STONE, c - 7.6f, c + 7.6f, -.45f, .1f, Par - .75f, Par + 1.1f ); OB( fn, PLASTER, c - 7.8f, c + 7.8f, -.5f, .2f, Par + 1.1f, Par + 1.28f ); OB( fn, STONE, c - 3f, c + 3f, -.4f, .1f, Par + 1.28f, Par + 1.9f ); OB( fn, PLASTER, c - 3.15f, c + 3.15f, -.45f, .2f, Par + 1.9f, Par + 2.05f );
		Text( "HOLLOWAY & SONS", At( fn, c, .115f, Par + .3f ), fn.n, .85f, new Color( .25f, .21f, .16f ), "Georgia" ); Text( "1926", At( fn, c, .115f, Par + 1.58f ), fn.n, .36f, new Color( .25f, .21f, .16f ), "Georgia" );
		void Marquee( (Vector3 o, Vector3 u, Vector3 n) f, float a, float hw, float reach, string s ) { B( "bronze" ); OB( f, METAL, a - hw, a + hw, 0, reach, 47.0f, 47.12f ); OB( f, METAL, a - hw - .04f, a + hw + .04f, reach, reach + .06f, 46.86f, 47.5f ); foreach ( int q in new[] { -1, 1 } ) { OB( f, METAL, a + q * hw - .04f, a + q * hw + .04f, 0, reach, 46.86f, 47.5f ); Bar( METAL, At( f, a + q * hw * .8f, .05f, 49.4f ), At( f, a + q * hw * .8f, reach - .2f, 47.5f ), .03f, .03f ); } B( "emit" ); for ( float x = a - hw + .5f; x < a + hw - .3f; x += .9f ) OB( f, EMIT, x - .1f, x + .1f, reach * .5f - .1f, reach * .5f + .1f, 46.985f, 46.999f ); Text( s, At( f, a, reach + .075f, 47.18f ), f.n, .36f, new Color( 1f, .84f, .5f ), "Georgia" ); }
		Marquee( fn, c, 4.4f, 2.6f, "FOUNDRY ARCADE" ); Marquee( fc, Lc / 2, 2.5f, 2.1f, "ARCADE" );
		// blade sign on Civic Avenue
		var q0 = At( fe, Le - 1.2f, 0, 0 ); var bn = fe.u; B( "navy" ); OB( fe, METAL, Le - 1.36f, Le - 1.04f, .75f, 2.1f, 49.6f, 57.6f ); B( "gold" ); foreach ( float z in new[] { 49.5f, 57.6f } ) OB( fe, METAL, Le - 1.42f, Le - .98f, .69f, 2.16f, z, z + .1f ); B( "black" ); foreach ( float z in new[] { 50.2f, 57f } ) OB( fe, METAL, Le - 1.24f, Le - 1.16f, .2f, .75f, z, z + .08f );
		for ( int i = 0; i < 6; i++ ) foreach ( int s in new[] { -1, 1 } ) Text( "ARCADE"[i].ToString(), At( fe, Le - 1.2f + s * .175f, 1.42f, 56.8f - i * 1.27f ), fe.u * s, .82f, new Color( 1f, .84f, .5f ), "Georgia" );
	}
	// corner turret
	{
		var c = At( fc, Lc / 2, -3.3f, R ); B( "stonecurve" ); Lathe( PLASTER, c, 24, (2.8f, 0), (2.8f, 1.5f), (3.0f, 1.62f), (3.0f, 1.8f), (2.3f, 1.86f), (2.3f, 4.6f), (2.5f, 4.7f), (2.75f, 4.9f), (2.75f, 5.05f), (2.4f, 5.15f) ); B( "verdi" ); Lathe( METAL, c, 24, (2.42f, 5.13f), (2.42f, 5.4f), (2.3f, 6.1f), (1.95f, 6.85f), (1.4f, 7.45f), (.75f, 7.85f), (.6f, 7.95f), (.6f, 8.05f) ); Lathe( METAL, c, 12, (.5f, 8.04f), (.5f, 8.8f), (.68f, 8.86f), (.45f, 9.1f), (.12f, 9.5f), (.05f, 11.3f), (.0f, 11.35f) );
		for ( int i = 0; i < 8; i++ ) { float t = MathF.Atan2( fc.n.y, fc.n.x ) + i * MathF.PI / 4; var f = Fr( c.x, c.y, MathF.Cos( t ), MathF.Sin( t ) ); B( "lime" ); foreach ( int s in new[] { -1, 1 } ) OB( f, PLASTER, s * .78f - .13f, s * .78f + .13f, 2.1f, 2.42f, R + 1.85f, R + 4.6f ); if ( i % 4 == 0 && i == 0 ) { Put( CLOCK, At( f, 0, 2.3f, R + 3.25f ), t * 180 / MathF.PI, root ); continue; } B( "bronze" ); OB( f, PLAIN, -.62f, .62f, 2.2f, 2.34f, R + 2.2f, R + 4.3f ); B( "void" ); foreach ( int s in new[] { -1, 1 } ) OB( f, DARKGLASS, s * .29f - .26f, s * .29f + .26f, 2.3f, 2.35f, R + 2.3f, R + 4.2f ); }
	}
	cancellationToken.ThrowIfCancellationRequested();

	// ---- floors, ceilings, void edges ----
	bld = "I"; string[] gm = { BOARDS, CONCR, OLDBOARDS }; void Hole( Action<float, float, float, float> q ) => Holed( q, AX0 + .1f, AX1 - .1f, AY0 + .1f, YS, AX0 + T, -390.2f, AY0 + T, -259.7f );
	B( "base" ); Top( CONCR, AX0 + .1f, AX1 - .1f, AY0 + .02f, YS, F ); Poly( CONCR, F, true, P2( AX0 + .1f, YS ), P2( UW, YS ), P2( UW, YA ), P2( AX0 + .1f, YA ) ); Poly( BOARDS, F, true, P2( AX0 + .1f, YA ), P2( UW, YA ), P2( UW, YB ), P2( AX0 + .1f, YB ) ); Poly( CONCR, F, true, Cell( AX0 + .02f, UW, YB, .02f ) );
	Poly( OLDBOARDS, F, true, P2( UE, YS ), P2( AX1 - .1f, YS ), P2( AX1 - .1f, YA ), P2( UE, YA ) ); Poly( WHITETILE, F, true, P2( UE, YA ), P2( AX1 - .1f, YA ), P2( AX1 - .1f, YB ), P2( UE, YB ) ); Poly( BOARDS, F, true, Cell( UE, AX1 - .02f, YB, .02f ) ); Poly( WHITETILE, F, true, Cell( UW, -370.4f, YN, .02f ) ); Poly( OLDBOARDS, F, true, Cell( -365.4f, UE, YN, .02f ) );
	B( "terrazzo" ); Poly( CHECK, F, true, P2( UW, YS ), P2( UE, YS ), P2( UE, YN ), P2( UW, YN ) ); Poly( CHECK, F, true, Cell( -370.4f, -365.4f, YN, .02f ) );
	for ( int l = 1; l <= 4; l++ )
	{
		float z = LV[l]; string mu = l == 4 ? BITUMEN : l == 1 ? BOARDS : l == 2 ? OLDBOARDS : BOARDS, mr = l == 4 ? BITUMEN : l == 1 ? CHECK : mu; var west = Cell( AX0 + .1f, UW, YS ); var east = Cell( UE, AX1 - .1f, YS ); var north = Cell( UW, UE, YN );
		B( "base" ); Hole( ( a, b, c, d ) => Top( l == 4 ? BITUMEN : CONCR, a, b, c, d, z ) ); foreach ( var p in new[] { west, east, north } ) Poly( mu, z, true, p ); B( l == 1 ? "terrazzo" : "base" ); Top( mr, UW, VX0, YS, YN, z ); Top( mr, VX1, UE, YS, YN, z ); Top( mr, VX0, VX1, YS, VY0, z ); Top( mr, VX0, VX1, VY1, YN, z );
		float c0 = z - .55f; B( "white" ); Hole( ( a, b, c, d ) => Under( SMOOTH, a, b, c, d, c0 ) ); foreach ( var p in new[] { west, east, north } ) Poly( CEIL, c0, false, p ); Under( SMOOTH, UW, VX0, YS, YN, c0 ); Under( SMOOTH, VX1, UE, YS, YN, c0 ); Under( SMOOTH, VX0, VX1, YS, VY0, c0 ); Under( SMOOTH, VX0, VX1, VY1, YN, c0 );
		foreach ( var (f, len) in new[] { (Fr( VX1, VY0, 0, 1 ), 16f), (Fr( VX0, VY1, 0, -1 ), 16f), (Fr( VX0, VY0, 1, 0 ), 21f), (Fr( VX1, VY1, -1, 0 ), 21f) } ) { B( "cream" ); OB( f, PLASTER, -.06f, len + .06f, -.05f, .06f, z - .57f, z + .03f ); OB( f, PLASTER, -.1f, len + .1f, .06f, .11f, z - .16f, z + .0f ); OB( f, PLASTER, -.09f, len + .09f, .06f, .09f, z - .57f, z - .49f ); }
		// stair-hole edge
		B( "conc" ); OB( Fr( -390.2f, AY0 + T, -1, 0 ), TRIM, -3.85f, 0, -.02f, .01f, z - .56f, z ); OB( Fr( AX0 + T, -259.7f, 0, -1 ), TRIM, 0, 5.35f, -.02f, .0f, z - .56f, z );
	}
	// columns round the void
	var cols = new List<Vector2>(); foreach ( float y in new[] { -253.35f, -246f, -239f, -231.65f } ) { cols.Add( P2( VX0 - .35f, y ) ); cols.Add( P2( VX1 + .35f, y ) ); } foreach ( float x in new[] { -371f, -364.8f } ) { cols.Add( P2( x, VY1 + .35f ) ); cols.Add( P2( x, VY0 - .35f ) ); }
	for ( int l = 0; l < 4; l++ ) foreach ( var c in cols ) { var f = Fr( c.x, c.y, 0, -1 ); float z = LV[l], zt = LV[l + 1] - .55f; B( "white" ); OB( f, PLASTER, -.22f, .22f, -.22f, .22f, z, zt ); B( "cream" ); OB( f, PLASTER, -.27f, .27f, -.27f, .27f, z, z + .35f ); OB( f, PLASTER, -.27f, .27f, -.27f, .27f, zt - .42f, zt - .34f ); OB( f, PLASTER, -.33f, .33f, -.33f, .33f, zt - .16f, zt ); }
	// gallery balustrades with gaps at the stairs
	void Bal( float x0, float y0, float x1, float y1, float z ) { B( "black" ); Rail( V3( x0, y0, z ), V3( x1, y1, z ), 1.08f, .22f ); B( "base" ); Bar( WOOD, V3( x0, y0, z + 1.11f ), V3( x1, y1, z + 1.11f ), .08f, .05f ); }
	const float GX0 = -369.7f, GX1 = -366.3f, SY = -246.33f, SY2 = -244.3f;
	for ( int l = 1; l < 4; l++ )
	{
		float z = LV[l] + .03f; Bal( VX0, VY1, VX1, VY1, z );
		if ( l == 1 ) { Bal( -374f, VY0, GX0, VY0, z ); Bal( GX1, VY0, VX1, VY0, z ); Bal( VX0, VY0, VX0, VY1, z ); Bal( VX1, VY0, VX1, VY1, z ); }
		if ( l == 2 ) { Bal( VX0, VY0, -362f, VY0, z ); Bal( VX0, VY0, VX0, SY, z ); Bal( VX0, SY2, VX0, VY1, z ); Bal( VX1, VY0, VX1, VY1, z ); }
		if ( l == 3 ) { Bal( VX0, VY0, VX1, VY0, z ); Bal( VX0, VY0, VX0, VY1, z ); Bal( VX1, VY0, VX1, SY, z ); Bal( VX1, SY2, VX1, VY1, z ); }
	}
	// grand stair to the first gallery
	{
		float r = (LV[1] - F) / 30, tr = .31f, run = 14 * tr, y0 = VY0 + 2 * run + 1.8f; var f1 = Fr( GX1, y0, 0, 1 ); Flight( f1, 0, 3.4f, F, 15, r, tr, STONE, "terrazzo" ); float zl = F + 15 * r; B( "terrazzo" ); OB( Fr( GX0, y0 - run, 0, 1 ), STONE, -3.4f, 0, -1.8f, 0, zl - .28f, zl ); Flight( Fr( GX1, y0 - run - 1.8f, 0, 1 ), 0, 3.4f, zl, 15, r, tr, STONE, "terrazzo" );
		B( "white" ); foreach ( float x in new[] { GX0 + .3f, GX1 - .3f } ) OB( Fr( x, y0 - run - .9f, 0, -1 ), PLASTER, -.2f, .2f, -.35f, .35f, F, zl - .28f );
		foreach ( float x in new[] { GX0 + .06f, GX1 - .06f } ) { B( "black" ); Vector3 a = V3( x, y0, F + r * .5f ), b = V3( x, y0 - run, zl - r * .5f ), c = V3( x, y0 - run - 1.8f, zl + r * .5f ), d = V3( x, VY0, LV[1] - r * .5f ); Rail( a, b, 1.05f, .22f ); Rail( b, c, 1.05f, .22f ); Rail( c, d, 1.05f, .22f ); B( "base" ); foreach ( var (p, q) in new[] { (a, b), (b, c), (c, d) } ) Bar( WOOD, p + Vector3.Up * 1.08f, q + Vector3.Up * 1.08f, .08f, .05f ); B( "bronze" ); Lathe( PLAIN, a + Vector3.Up * -.08f, 10, (.12f, 0), (.12f, .1f), (.06f, .16f), (.06f, 1.1f), (.13f, 1.16f), (.16f, 1.3f), (.1f, 1.42f), (.02f, 1.46f) ); }
	}
	// gallery stairs beside the void
	foreach ( var (l, x0, x1) in new[] { (1, -375.9f, -374f), (2, -362f, -360.1f) } )
	{
		float r = (LV[l + 1] - LV[l]) / 24, tr = .29f; Flight( Fr( x0, VY0, 0, -1 ), 0, 1.9f, LV[l], 24, r, tr, STONE, "terrazzo" ); float z = LV[l + 1]; B( "terrazzo" ); OB( Fr( x0 - .1f, SY, 0, -1 ), STONE, l == 1 ? 0f : .1f, l == 1 ? 2f : 2.1f, SY - SY2, 0, z - .28f, z + .001f );
		float xo = l == 1 ? x1 - .05f : x0 + .05f, xi = l == 1 ? x0 + .05f : x1 - .05f; foreach ( float x in new[] { xo, xi } ) { B( "black" ); Vector3 a = V3( x, VY0, LV[l] + r * .5f ), b = V3( x, SY, z - r * .5f ); Rail( a, b, 1.05f, .22f ); B( "base" ); Bar( WOOD, a + Vector3.Up * 1.08f, b + Vector3.Up * 1.08f, .08f, .05f ); } Bal( xo, SY, xo, SY2, z ); Bal( x0, SY2, x1, SY2, z );
	}
	// skylight: kerb, ribs, glass, ties
	{
		float zk = R + .9f, zr = R + 4.4f, xm = -368; B( "cream" ); foreach ( var (a, b, c, d) in new[] { (VX0 - .3f, VX1 + .3f, VY0 - .3f, VY0), (VX0 - .3f, VX1 + .3f, VY1, VY1 + .3f), (VX0 - .3f, VX0, VY0, VY1), (VX1, VX1 + .3f, VY0, VY1) } ) Box( PLASTER, V3( a, c, R - .1f ), V3( b, d, zk ) );
		B( "glass" ); Quad( GLASS, V3( VX0, VY1, zk ), V3( VX0, VY0, zk ), V3( xm, VY0, zr ), V3( xm, VY1, zr ) ); Quad( GLASS, V3( VX1, VY0, zk ), V3( VX1, VY1, zk ), V3( xm, VY1, zr ), V3( xm, VY0, zr ) ); Face( GLASS, new[] { V3( VX0, VY0, zk ), V3( VX1, VY0, zk ), V3( xm, VY0, zr ) } ); Face( GLASS, new[] { V3( VX1, VY1, zk ), V3( VX0, VY1, zk ), V3( xm, VY1, zr ) } );
		B( "iron" ); for ( int i = 0; i <= 14; i++ ) { float y = VY0 + 21f * i / 14; foreach ( int s in new[] { -1, 1 } ) Bar( METAL, V3( xm + s * 8, y, zk - .02f ), V3( xm, y, zr - .02f ), .07f, i % 2 == 0 ? .2f : .1f ); if ( i % 2 == 0 && i is > 0 and < 14 ) { Bar( METAL, V3( VX0, y, zk ), V3( VX1, y, zk ), .05f, .05f ); foreach ( float t in new[] { 0f, -4f, 4f } ) Bar( METAL, V3( xm + t, y, zk ), V3( xm + t, y, zr - MathF.Abs( t ) / 8 * (zr - zk) - .1f ), .035f, .035f ); } }
		foreach ( float t in new[] { .25f, .5f, .75f } ) foreach ( int s in new[] { -1, 1 } ) Bar( METAL, V3( xm + s * 8 * (1 - t), VY0, zk + (zr - zk) * t ), V3( xm + s * 8 * (1 - t), VY1, zk + (zr - zk) * t ), .06f, .06f ); Bar( METAL, V3( xm, VY0, zr + .03f ), V3( xm, VY1, zr + .03f ), .2f, .14f );
		foreach ( float y in new[] { VY0, VY1 } ) foreach ( float t in new[] { -5f, -2.5f, 0f, 2.5f, 5f } ) Bar( METAL, V3( xm + t, y, zk ), V3( xm + t, y, zr - MathF.Abs( t ) / 8 * (zr - zk) ), .06f, .06f );
	}
	cancellationToken.ThrowIfCancellationRequested();

	// ---- walls inside: shop fronts on two levels, open suites above ----
	var ink = new Color( .95f, .86f, .62f ); (float, float, float, float) Op( float a0, float a1, float z, float h = 3.1f ) => (a0, a1, z, z + h);
	void Fronts( (Vector3 o, Vector3 u, Vector3 n) f, float L, int l, params (float a0, float a1, string st, string name, bool wide)[] un )
	{
		float z = LV[l], zt = LV[l + 1] - .54f; Wall( f, L, z - .02f, zt, .3f, PLAIN, PLAIN, "paintwall", "paintwall", un.Select( q => Op( q.a0 + .6f, q.a1 - .6f, z ) ).ToArray() );
		foreach ( var q in un ) { float c = (q.a0 + q.a1) / 2, w = q.wide ? 2.5f : 1.5f; Shop( f, q.a0 + .6f, q.a1 - .6f, z, z + 3.1f, c - w / 2, c + w / 2, 0, .45f, q.st, PLAIN, q.st, zt, 100 ); B( q.st ); OB( f, PLAIN, q.a0 + .35f, q.a1 - .35f, 0, .1f, z + 3.1f, z + 3.56f ); OB( f, PLAIN, q.a0 + .3f, q.a1 - .3f, 0, .16f, z + 3.56f, z + 3.62f ); foreach ( float a in new[] { q.a0 + .35f, q.a1 - .6f } ) { OB( f, PLAIN, a, a + .25f, 0, .08f, z, z + 3.1f ); OB( f, PLAIN, a - .02f, a + .27f, 0, .11f, z, z + .3f ); } Text( q.name, At( f, c, .115f, z + 3.33f ), f.n, .24f, ink, "Georgia" ); }
	}
	var iw = Fr( UW, YS, 1, 0 ); var ie = Fr( UE, YN, -1, 0 ); var ino = Fr( UW, YN, 0, -1 ); float hw2 = YA - YS;
	Fronts( iw, YN - YS, 0, (0, 10.6f, "green", "UNIT 1  TO LET", true), (10.6f, 21.2f, "maroon", "PAGE & HOLLOWAY  BOOKS", false), (21.2f, 28.9f, "navy", "UNIT 3  TO LET", false) );
	Fronts( ie, YN - YS, 0, (0, 7.7f, "bronze", "UNIT 8  CORNER STORE TO LET", true), (7.7f, 18.3f, "green", "CIVIC GROCERS", true), (18.3f, 28.9f, "teal", "UNIT 6  TO LET", true) );
	Fronts( Fr( UW, YN, 0, -1 ), 9.9f, 0, (0, 9.9f, "navy", "RAZOR & COMB  BARBERS", false) ); Fronts( Fr( -365.4f, YN, 0, -1 ), 9.8f, 0, (0, 9.8f, "mustard", "UNIT 5  TO LET", false) );
	Fronts( iw, YN - YS, 1, (0, 10.6f, "navy", "UNIT 11  TO LET", true), (10.6f, 21.2f, "teal", "BRIGHTWAVE  TV & RADIO", false), (21.2f, 28.9f, "maroon", "UNIT 13  TO LET", false) );
	Fronts( ie, YN - YS, 1, (0, 7.7f, "green", "UNIT 16  TO LET", false), (7.7f, 18.3f, "mustard", "UNIT 17  TO LET", true), (18.3f, 28.9f, "navy", "UNIT 18  TO LET", true) );
	Fronts( ino, UE - UW, 1, (0, 8.2f, "bronze", "UNIT 14  TO LET", false), (8.2f, 16.5f, "bronze", "TERRACE HALL  TO LET", true), (16.5f, 24.7f, "bronze", "UNIT 15  TO LET", false) );
	for ( int l = 0; l < 2; l++ )
	{
		float z = LV[l] - .02f, zt = LV[l + 1] - .54f; foreach ( float y in new[] { YA, YB } ) { Partition( AX0 + T - .05f, y, UW - .28f, y, z, zt, "wall", "wall" ); Partition( UE + .28f, y, AX1 - T + .05f, y, z, zt, "wall", "wall" ); }
		float yw = NY( UW ) - .4f, ye = NY( UE ) - .4f; Partition( UW - .15f, YN - .1f, UW - .15f, yw, z, zt, "wall", "wall" ); Partition( UE + .15f, YN - .1f, UE + .15f, ye, z, zt, "wall", "wall" );
		if ( l == 0 ) foreach ( var (x, s, st) in new[] { (-370.4f, 1, "navy"), (-365.4f, -1, "mustard") } )
			{	// entrance mall, glazed on both sides
				float yn = NY( x ) - .35f, len = yn - YN; var f = s > 0 ? Fr( x, YN, 1, 0 ) : Fr( x, yn, -1, 0 ); float o0 = s > 0 ? .9f : 1.2f, o1 = len - (s > 0 ? 1.2f : .9f); Wall( f, len, z, zt, .3f, PLAIN, PLAIN, "paintwall", "paintwall", (o0, o1, F + .5f, F + 3.1f) ); Screen( f, o0, o1, -.15f, F + .5f, F + 3.1f, 0, F + 2.4f, 5, st, PLAIN, st ); B( "cream" ); OB( f, PLASTER, 0, len, 0, .07f, F, F + .3f ); OB( f, PLASTER, 0, len, 0, .1f, zt - .25f, zt );
			}
	}
	// second floor: one open trading floor. third floor: three suites behind wide framed openings
	{
		float z = LV[3], zt = LV[4] - .54f; foreach ( var f in new[] { iw, ie } ) { var ops = new[] { Op( 2, 8, z, 2.95f ), Op( 11.5f, 17.5f, z, 2.95f ), Op( 21.8f, 27.2f, z, 2.95f ) }; Wall( f, YN - YS, z - .02f, zt, .3f, PLAIN, PLAIN, "paintwall", "paintwall", ops ); B( "base" ); foreach ( var (a0, a1, _, zz) in ops ) { OB( f, WOOD, a0 - .14f, a0, -.33f, .03f, z, zz + .14f ); OB( f, WOOD, a1, a1 + .14f, -.33f, .03f, z, zz + .14f ); OB( f, WOOD, a0, a1, -.33f, .03f, zz, zz + .14f ); } }
		Partition( UW - .15f, YN - .1f, UW - .15f, NY( UW ) - .4f, z - .02f, zt, "white", "white" ); Partition( UE + .15f, YN - .1f, UE + .15f, NY( UE ) - .4f, z - .02f, zt, "white", "white" ); Text( "WEST SUITE", At( iw, 14.5f, .02f, z + 3.35f ), iw.n, .2f, new Color( .2f, .16f, .1f ), "Georgia" ); Text( "EAST SUITE", At( ie, 14.5f, .02f, z + 3.35f ), ie.n, .2f, new Color( .2f, .16f, .1f ), "Georgia" );
	}
	// ---- south service strip ----
	{
		var fy = Fr( AX0 + T, YS, 0, 1 ); const float X0 = AX0 + T; float A( float x ) => -340.55f - x; var sf = Fr( -340.55f, YS, 0, 1 ); float sl = -340.55f - X0;   // faces the public side
		for ( int l = 0; l < 4; l++ )
		{
			float z = LV[l], zt = LV[l + 1] - .54f; var ops = l == 0 ? new[] { (A( -378.1f ), A( -380.1f ), z, z + 2.7f), (A( -372.6f ), A( -375f ), z, z + 2.8f), (A( -386.4f ) - HW, A( -386.4f ) + HW, z, z + DH), (A( -347f ) - HW, A( -347f ) + HW, z, z + DH) } : l == 1 ? new[] { (A( -378.1f ), A( -380.1f ), z, z + 2.7f), (A( -386.4f ) - HW, A( -386.4f ) + HW, z, z + DH), (A( -347f ) - HW, A( -347f ) + HW, z, z + DH) } : new[] { (A( -378.1f ), A( -380.1f ), z, z + 2.7f), (A( -366f ), A( -370f ), z, z + 2.8f), (A( -384f ), A( -388f ), z, z + 2.8f), (A( -346f ), A( -350f ), z, z + 2.8f) };
			Wall( sf, sl, z - .02f, zt, .2f, PLAIN, PLAIN, "paintwall", "paintwall", ops ); if ( l < 2 ) { DoorAt( -386.4f, YS - .1f, z, 90, "wooden_door_01d", WFRAME, l == 0 ? 0 : 95 ); DoorAt( -347f, YS - .1f, z, 90, "wooden_door_01d", WFRAME, 95 ); }
			// fire stair enclosure
			Partition( X0, -259.6f, -388.4f, -259.6f, z - .02f, zt + .55f, "wall", "wall", (-389.3f - X0 - HW, -389.3f - X0 + HW, z, z + DH) ); Partition( -388.3f, AY0 + T - .05f, -388.3f, -259.5f, z - .02f, zt + .55f, "wall", "wall" ); DoorAt( -389.3f, -259.6f, z, 90, "metaldoor03a", MFRAME, 95 ); Text( l == 0 ? "G" : l.ToString(), V3( -389.3f, -259.72f, z + 3.1f ), V3( 0, -1, 0 ), .35f, new Color( .15f, .2f, .18f ) ); Text( "STAIR", V3( -389.3f, -259.48f, z + 3.05f ), V3( 0, 1, 0 ), .16f, new Color( .1f, .3f, .16f ) );
			int half = l == 0 ? 15 : 12; float r = (LV[l + 1] - z) / (half * 2), tr = l == 0 ? .27f : .28f, run = (half - 1) * tr, zl = z + half * r, xl = -390.2f - run; Flight( Fr( -390.2f, AY0 + T, 1, 0 ), 0, 1.8f, z, half, r, tr, CONCR, "conc" ); Flight( Fr( xl, -259.7f, -1, 0 ), 0, 1.8f, zl, half, r, tr, CONCR, "conc" ); B( "conc" ); OB( Fr( X0, -259.7f, 0, -1 ), CONCR, 0, xl - X0, 0, 3.85f, zl - .2f, zl - .001f );
			B( "black" ); Rail( V3( -390.2f, AY0 + T + 1.84f, z + r * .5f ), V3( xl, AY0 + T + 1.84f, zl - r * .5f ), 1f, .28f ); Rail( V3( xl, -261.54f, zl + r * .5f ), V3( -390.2f, -261.54f, LV[l + 1] - r * .5f ), 1f, .28f );
		}
		// penthouse
		var ph = new[] { (FL( AX0 + .1f, AY0 + .25f, -388f, AY0 + .25f ), 7.9f), (FL( -388f, AY0 + .25f, -388f, -259.3f ), 4.45f), (FL( -388f, -259.3f, AX0 + .1f, -259.3f ), 7.9f), (FL( AX0 + .1f, -259.3f, AX0 + .1f, AY0 + .25f ), 4.45f) }; int pi = 0; foreach ( var (f, len) in ph ) Wall( f, len, R - .5f, R + 3f, .25f, BRICK_B, PLASTER, "base", "wall", pi++ == 1 ? new[] { (3.2f - HW, 3.2f + HW, R + .02f, R + .02f + DH) } : Array.Empty<(float, float, float, float)>() );
		DoorAt( -388.12f, AY0 + .25f + 3.2f, R + .02f, 0, "metaldoor04a", MFRAME, 100, new Color( .4f, .42f, .4f ) ); B( "white" ); Under( SMOOTH, AX0 + .1f, -388f, AY0 + .2f, -259.3f, R + 2.95f ); B( "base" ); Top( BITUMEN, AX0 + .05f, -387.95f, AY0 + .2f, -259.25f, R + 3.06f ); Coping( new[] { P2( AX0 + .1f, AY0 + .25f ), P2( -388f, AY0 + .25f ), P2( -388f, -259.3f ), P2( AX0 + .1f, -259.3f ) }, R + 3f, "greystone", TRIM, .25f, .08f, true ); B( "black" ); Rail( V3( -390.16f, AY0 + T, R ), V3( -390.16f, AY0 + T + 1.84f, R ) );
		// washrooms off the corridor
		Partition( -388.2f, -259.6f, -380.8f, -259.6f, F - .02f, LV[1] - .54f, "wall", "wall", (1.0f, 1.0f + 2 * HW, F, F + DH), (4.9f, 4.9f + 2 * HW, F, F + DH) ); Partition( -384.5f, AY0 + T - .05f, -384.5f, -259.6f, F - .02f, LV[1] - .54f, "wall", "wall" ); Partition( -380.7f, AY0 + T - .05f, -380.7f, -259.5f, F - .02f, LV[1] - .54f, "wall", "wall" );
		DoorAt( -388.2f + 1 + HW, -259.6f, F, 90, "wooden_door_01b", WFRAME, -88 ); DoorAt( -388.2f + 4.9f + HW, -259.6f, F, 90, "wooden_door_01b", WFRAME, -88 ); Text( "MEN", V3( -386.49f, -259.48f, F + 3.05f ), V3( 0, 1, 0 ), .18f, new Color( .15f, .13f, .1f ) ); Text( "WOMEN", V3( -382.6f, -259.48f, F + 3.05f ), V3( 0, 1, 0 ), .18f, new Color( .15f, .13f, .1f ) ); Text( "RESTROOMS", At( sf, A( -379.1f ), .02f, F + 2.95f ), sf.n, .2f, new Color( .2f, .16f, .1f ), "Georgia" ); Text( "GOODS & DELIVERIES", At( sf, A( -373.8f ), .02f, F + 3.05f ), sf.n, .16f, new Color( .2f, .16f, .1f ), "Georgia" );
		B( "base" ); Top( WHITETILE, -388.2f, -384.6f, AY0 + T, -259.7f, F + .008f ); Top( WHITETILE, -384.4f, -380.8f, AY0 + T, -259.7f, F + .008f );
		foreach ( float x in new[] { -388.2f, -384.4f } ) { Put( WC, V3( x + .75f, AY0 + T + .6f, F ), 90, root ); Put( WC, V3( x + 1.95f, AY0 + T + .6f, F ), 90, root ); var pf = Fr( x, AY0 + T, 0, 1 ); B( "sage" ); foreach ( float a in new[] { 1.33f, 2.55f } ) OB( Fr( x + a, AY0 + T, 1, 0 ), PLAIN, 0, 1.55f, -.015f, .015f, F + .15f, F + 2.05f ); B( "base" ); FQ( pf, WALLTILE, V3( 0, .012f, F ), V3( -3.6f, .012f, F ), V3( -3.6f, .012f, F + 1.9f ), V3( 0, .012f, F + 1.9f ) ); Put( SINK, V3( x + 3.6f, -261.2f, F ), 180, root ); Put( DRYER, V3( x + 3.6f, -260.2f, F + 1.25f ), 180, root ); Troffer( x + 1.8f, -261.3f, LV[1] - .55f, false ); }
		// receiving: ramp up to the dock level
		Partition( -377.9f, AY0 + T - .05f, -377.9f, YS - .1f, F - .02f, LV[1] - .54f, "wall", "wall" ); Partition( -351.9f, AY0 + T - .05f, -351.9f, YS - .1f, F - .02f, LV[1] - .54f, "wall", "wall", (4.7f - HW, 4.7f + HW, F + 1f, F + 1f + DH) ); DoorAt( -351.9f, AY0 + T - .05f + 4.7f, F + 1, 0, "metaldoor03a", MFRAME, 0 );
		B( "conc" ); float yb = AY0 + .1f, yt = YS - .18f; Quad( CONCR, V3( -372f, yb, F ), V3( -365f, yb, F + 1 ), V3( -365f, yt, F + 1 ), V3( -372f, yt, F ) ); Top( CONCR, -365f, -352f, yb, yt, F + 1 ); B( "yellow" ); foreach ( float y in new[] { AY0 + T + .05f, YS - .25f } ) Bar( METAL, V3( -372f, y, F + .1f ), V3( -365f, y, F + 1.1f ), .06f, .12f );
		OB( Fr( -351.8f, -260.3f, 1, 0 ), CONCR, 0, 1.7f, 0, 1.2f, F, F + 1f ); B( "conc" ); for ( int i = 0; i < 5; i++ ) OB( Fr( -351.8f, -260.3f, 1, 0 ), CONCR, 0, 1.7f, 1.2f + i * .3f, 1.5f + i * .3f, F, F + 1f - (i + 1) * .167f );
		Put( PALLET, V3( -354f, -259f, F + 1 ), 4, root ); Put( CART1, V3( -354f, -259f, F + 1.5f ), 14, root ); Put( CART2, V3( -353.3f, -261.7f, F + 1.25f ), 50, root ); Put( PALLET, V3( -363.6f, -258.6f, F + 1 ), 92, root ); Put( EXT, V3( -377.75f, -259.2f, F + 1 ), 0, root );
		Put( "wooden_desk_01", V3( -343.4f, -262.6f, F ), 90, root ); Put( S + "office/office_chair/office_chair.vmdl", V3( -343.4f, -261.6f, F ), -90, root ); Put( S + "industrial/lockers/locker_group_01.vmdl", V3( -340.85f, -259.8f, F ), 180, root ); Put( "electricalindustrialpanel1", V3( -346.5f, AY0 + T, F + 1.6f ), 90, root ); Put( "consumerunit", V3( -345.4f, AY0 + T, F + 1.7f ), 90, root );
	}
	cancellationToken.ThrowIfCancellationRequested();
	// lights: fittings everywhere, few real lamps with wide reach
	for ( int l = 0; l < 4; l++ ) { float c = LV[l + 1] - .55f; foreach ( float x in new[] { -391.5f, -384.5f, -351.6f, -344.4f } ) foreach ( float y in new[] { -254.5f, -249.5f, -244f, -239f, -232.5f } ) Troffer( x, y, c, false ); foreach ( float x in new[] { -376.6f, -372.6f, -363f, -359f } ) Troffer( x, x < -368 ? -224f : -220f, c, false ); Troffer( -351.6f, -224f, c, false ); Troffer( -345f, -224f, c, false ); Troffer( -349f, -214.5f, c, false ); foreach ( float x in new[] { -374f, -368f, -362f } ) Troffer( x, -255.3f, c, false ); foreach ( float x in new[] { -375f, -361f, -356.6f, -347f } ) Troffer( x, -260.6f, c, false ); Troffer( -384f, -258.5f, c, false ); Troffer( -389.3f, -260.8f, c, false ); }
	var warm = new Color( 1f, .92f, .78f ); foreach ( int l in new[] { 0, 2 } ) foreach ( var (x, y) in new[] { (-388f, -250f), (-387.6f, -234f), (-348f, -249f), (-348f, -224f), (-368f, -223.5f) } ) Lamp( V3( x, y, LV[l] + 3.5f ), 15, warm * 1.7f, root ); Lamp( V3( -368f, -260.3f, F + 3.9f ), 15, warm * 1.4f, root ); Lamp( V3( -389f, -261.4f, LV[2] + 1.5f ), 13, warm * 1.2f, root ); Lamp( V3( -368f, -243f, LV[2] ), 20, warm * .8f, root );
	// ---- roof ----
	foreach ( var (id, x, y, yaw) in new[] { ("aircon_unit_large_128x64_a", -386f, -247f, 0f), ("aircon_unit_large_128x64_a", -386f, -241f, 0f), ("aircon_unit_large_64x64_a", -350f, -252f, 90f), ("aircon_unit_large_64x64_a", -350f, -249f, 90f), (VENT + "1.vmdl", -384f, -232f, 0f), (VENT + "2.vmdl", -354f, -228f, 0f), (VENT + "4.vmdl", -372f, -224f, 0f), (VENT + "1.vmdl", -346f, -236f, 0f), (VENT + "4.vmdl", -356f, -260f, 0f), (VENT + "2.vmdl", -380f, -261f, 0f) } ) Put( id, V3( x, y, R ), yaw, root );
	B( "alu" ); OB( Fr( -386f, -244f, 1, 0 ), METAL, -6f, 6f, 1.9f, 2.6f, R + .35f, R + .95f ); for ( float a = -5.5f; a < 6; a += 2.2f ) OB( Fr( -386f, -244f, 1, 0 ), METAL, a, a + .06f, 1.85f, 2.65f, R, R + .35f ); OB( Fr( -350f, -250.5f, -1, 0 ), METAL, -4f, 4f, 1.6f, 2.2f, R + .3f, R + .85f ); for ( float a = -3.6f; a < 4; a += 1.9f ) OB( Fr( -350f, -250.5f, -1, 0 ), METAL, a, a + .06f, 1.55f, 2.25f, R, R + .3f );

	// ---- four furnished shops ----
	bld = "F"; string[] books = { "pR", "pG", "pB", "pT", "pW", "pK", "pY" }, tins = { "pR", "pG", "pY", "pW", "pB" };
	{	// Unit 2: bookshop
		var wl = Fr( AX0 + T, YA + .1f, 1, 0 ); var nb = Fr( UW - .3f, YB - .1f, 0, -1 ); var sb = Fr( UW - .3f, YA + .1f, 0, 1 ); foreach ( var f in new[] { nb, sb } ) { bool n = f.n.y < 0; Shelves( f, n ? -13.6f : 1f, n ? -7.4f : 7.2f, F, 2.5f, 6, .3f, WOOD, "base", books, .045f, .12f, .2f, .32f ); Shelves( f, n ? -6.6f : 8f, n ? -1f : 13.6f, F, 2.5f, 6, .3f, WOOD, "base", books, .045f, .12f, .2f, .32f ); }
		foreach ( float x in new[] { -392f, -389f } ) foreach ( int s in new[] { -1, 1 } ) Shelves( Fr( x, YA + 5.3f, s, 0 ), -2f, 2f, F, 1.5f, 4, .32f, WOOD, "base", books, .045f, .12f, .2f, .3f );
		Put( S + "home/wooden_table_01/wooden_table_01.vmdl", V3( -384.4f, -244.3f, F ), 0, root ); for ( int i = 0; i < 9; i++ ) { B( books[i % 7] ); OB( Fr( -384.8f + i % 3 * .36f, -244.7f + i / 3 * .36f, 0, -1 ), PLAIN, 0, .2f, -.28f, 0, F + .94f, F + 1f + i * 5 % 4 * .05f ); }
		var ct = Fr( -386.4f, -238.6f, 0, -1 ); Counter( ct, 0, 2.4f, .6f, F, "maroon" ); Put( REG, At( ct, .7f, -.3f, F + 1.05f ), 90, root ); foreach ( float y in new[] { -245.2f, -243.4f } ) Put( ARM, V3( -394.6f, y, F ), 0, root ); B( "maroon" ); OB( Fr( -393.9f, -244.3f, 0, -1 ), PLAIN, -1.5f, 1.7f, -1.7f, 1.7f, F + .001f, F + .012f );
	}
	{	// Unit 4: barbers
		var wl = Fr( UW + .1f, YN + .2f, 1, 0 ); B( "navy" ); OB( wl, PLAIN, 0, 9f, 0, .02f, F, F + 1f ); B( "base" ); OB( wl, WOOD, .8f, 8.2f, .02f, .42f, F + .82f, F + .88f ); for ( int i = 0; i < 3; i++ ) { float a = 1.9f + i * 2.6f; B( "base" ); OB( wl, WOOD, a - .62f, a + .62f, 0, .05f, F + 1.08f, F + 2.25f ); B( "alu" ); OB( wl, METAL, a - .55f, a + .55f, .05f, .056f, F + 1.15f, F + 2.18f ); B( "emit" ); OB( wl, EMIT, a - .5f, a + .5f, .03f, .09f, F + 2.3f, F + 2.36f ); Put( BARBER, At( wl, a, 1.5f, F ), 180, root ); B( tins[i] ); for ( int j = 0; j < 4; j++ ) OB( wl, PLAIN, a - .5f + j * .13f, a - .43f + j * .13f, .12f, .19f, F + .88f, F + 1.04f + j % 2 * .05f ); }
		for ( int i = 0; i < 4; i++ ) Put( CHAIR, V3( -371.4f, YN + 2.6f + i * .75f, F ), 180, root ); Put( S + "home/wooden_table_03/wooden_table_03.vmdl", V3( -371.5f, YN + 5.8f, F ), 0, root ); var ct = Fr( -374.4f, YN + 9.4f, 0, -1 ); Counter( ct, 0, 1.8f, .55f, F, "navy" ); Put( REG, At( ct, .9f, -.28f, F + 1.05f ), 90, root );
	}
	{	// Unit 7: grocers
		foreach ( float x in new[] { -351.2f, -348f, -344.8f } ) foreach ( int s in new[] { -1, 1 } ) Shelves( Fr( x, (YA + YB) / 2 + .4f, s, 0 ), -3f, 3f, F, 1.7f, 4, .42f, METAL, "white", tins, .12f, .4f, .16f, .34f ); Shelves( Fr( AX1 - 1.6f, YB - .1f, 0, -1 ), -12f, 0, F, 2.1f, 5, .45f, METAL, "white", tins, .14f, .45f, .16f, .34f );
		for ( int i = 0; i < 4; i++ ) Put( "chestfreezer", V3( -350.6f + i * 2.4f, YA + .62f, F ), 90, root ); foreach ( float y in new[] { -245.4f, -244.4f } ) Put( "fridge", V3( UE + .85f, y, F ), 0, root ); var ct = Fr( -354.2f, -238.4f, -1, 0 ); Counter( ct, -1.2f, 1.0f, .65f, F, "green", METAL, "alu" ); Put( REG, At( ct, 0, -.32f, F + 1.05f ), 180, root );
		for ( int i = 0; i < 3; i++ ) Put( S + "shop/trolley/trolley.vmdl", V3( -341.5f, -243.6f + i * .65f, F ), 90, root ); for ( int i = 0; i < 2; i++ ) Put( S + "shop/shopping_basket/shopping_basket.vmdl", V3( -353.6f, -236.8f, F + i * .1f ), 0, root );
	}
	{	// Unit 12: television and radio, upstairs
		float z = LV[1]; var nb = Fr( UW - .3f, YB - .1f, 0, -1 ); var sb = Fr( UW - .3f, YA + .1f, 0, 1 ); foreach ( float y in new[] { -243.8f, -239.2f } ) { var f = Fr( -391.5f, y, 0, -1 ); Counter( f, 0, 6f, .7f, z, "teal", WOOD, "base", .6f ); for ( int i = 0; i < 5; i++ ) Put( TV, At( f, .6f + i * 1.2f, -.35f, z + .65f ), y < -241 ? -90 : 90, root ); }
		Shelves( nb, -13f, -1, z, 2.2f, 4, .4f, WOOD, "base", new[] { "pK", "pT", "pW", "black" }, .25f, .6f, .16f, .4f, .8f ); var ct = Fr( -394f, -243f, 1, 0 ); Counter( ct, 0, 3f, .65f, z, "teal" ); Put( REG, At( ct, 1.5f, -.3f, z + 1.05f ), 0, root );
	}
	for ( int l = 0; l < 4; l++ ) { float z = LV[l]; if ( l < 2 ) foreach ( float y in new[] { YA, YB } ) { foreach ( int s in new[] { -1, 1 } ) { Skirt( Fr( AX0 + T, y + s * .1f, 0, s ), s > 0 ? -14.9f : 0, s > 0 ? 0 : 14.9f, z ); Skirt( Fr( UE + .3f, y + s * .1f, 0, s ), s > 0 ? -14.7f : 0, s > 0 ? 0 : 14.7f, z ); } } }
	// atrium wall: stone dado, clock over the grand stair, directory
	{
		var f = Fr( UE, YS, 0, 1 ); B( "lime" ); foreach ( var (a0, a1) in new[] { (0f, 16.9f), (19.5f, 22.4f) } ) { OB( f, STONE, a0, a1, 0, .05f, F, F + .95f ); OB( f, PLASTER, a0, a1, 0, .08f, F + .95f, F + 1.03f ); } Put( CLOCK, V3( -368f, YS + .01f, LV[2] - 2.0f ), 90, root );
		B( "navy" ); OB( f, PLAIN, 2.6f, 5f, .0f, .06f, F + 1.15f, F + 2.95f ); B( "base" ); foreach ( var (a0, a1, z0, z1) in new[] { (2.52f, 5.08f, 2.95f, 3.03f), (2.52f, 5.08f, 1.07f, 1.15f), (2.52f, 2.6f, 1.15f, 2.95f), (5f, 5.08f, 1.15f, 2.95f) } ) OB( f, WOOD, a0, a1, 0, .09f, F + z0, F + z1 );
		string[] dir = { "DIRECTORY", "3   WEST · NORTH · EAST SUITES", "2   TRADING FLOOR", "1   UNITS 11 - 18   TERRACE HALL", "G   UNITS 1 - 8   RESTROOMS" }; for ( int i = 0; i < dir.Length; i++ ) Text( dir[i], At( f, 3.8f, .07f, F + 2.72f - i * .33f ), f.n, i == 0 ? .16f : .085f, ink, "Georgia" );
		foreach ( var (x, y) in new[] { (-379.3f, -229.3f), (-356.6f, -229.3f) } ) { B( "lime" ); Lathe( PLASTER, V3( x, y, F ), 12, (.32f, 0), (.32f, .06f), (.24f, .1f), (.42f, .55f), (.46f, .58f), (.46f, .66f), (.38f, .67f) ); Put( "beech_hedge_40x64", V3( x, y, F + .62f ), 40, root, .42f, null, false ); }
	}
	foreach ( var (x, y, l) in new[] { (-380.2f, -257.0f, 0), (-355.8f, -257.0f, 1), (-380.2f, -257.0f, 2), (-355.8f, -257.0f, 3) } ) Put( EXT, V3( x < -368 ? UW + .12f : UE - .12f, y + .25f, LV[l] + .9f ), x < -368 ? 180 : 0, root );
	foreach ( var (x, y, w) in new[] { (-372.6f, -238f, 0f), (-363.4f, -238f, 0f), (-372.6f, -234f, 0f), (-363.4f, -234f, 0f) } ) Put( BENCH, V3( x, y, F ), w, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= C2R3 yard, Market Street lock-ups, Arcade Court =================
{
	bld = "Y"; const float G = 43.12f, F = 43.17f; B( "asph" ); void Lay( string mat, float x0, float x1, float y0, float y1, float z ) { for ( float x = x0; x < x1 - .01f; x += 8 ) for ( float y = y0; y < y1 - .01f; y += 8 ) Top( mat, x, MathF.Min( x + 8, x1 ), y, MathF.Min( y + 8, y1 ), z ); }
	Lay( ASPH, -420.5f, -396f, -280.5f, -247f, G ); Lay( ASPH, -396f, -340.1f, -280.5f, -264f, G ); B( "paver" ); float Ln2( float x ) => -231.6f + (x + 420.5f) * .2694f; Poly( PAVER, G + .02f, true, P2( -420.5f, -247 ), P2( -396, -247 ), P2( -396, Ln2( -396 ) ), P2( -420.5f, Ln2( -420.5f ) ) );
	B( "walk" ); foreach ( var f in new[] { FL( AX1, AY0, AX1, EY ), FL( AX1, EY, CX, CY ), FL( CX, CY, AX0, -225 ) } ) { float l = f.u.x == 0 ? 55.6f : f.u.x > -.9f ? 5.65f : 54.93f; FQ( f, WALK, V3( 0, .9f, 43.13f ), V3( l, .9f, 43.13f ), V3( l, -.02f, 43.17f ), V3( 0, -.02f, 43.17f ) ); }
	// lock-ups: six small units facing Market Street
	const float x0 = -402, w = 6.2f, yb = -275.2f, y0 = -280.45f, H = 46.9f; int nU = 8; float x1 = x0 + w * nU; var fs = Fr( x0, y0, 0, -1 ); var fb = Fr( x1, yb, 0, 1 ); var ops = Enumerable.Range( 0, nU ).Select( i => (i * w + .7f, i * w + 5.5f, F, F + 2.9f) ).ToArray();
	Wall( fs, w * nU, 42.4f, H + .5f, .3f, BRICK_C, PLASTER, "pinkbrick", "wall", ops ); Wall( fb, w * nU, 42.4f, H + .5f, .3f, BRICK_B, PLASTER, "base", "wall", Enumerable.Range( 0, nU ).Select( i => (i * w + 1.4f, i * w + 2.4f, F + 1.9f, F + 2.8f) ).ToArray() ); foreach ( var f in new[] { Fr( x1, y0, 1, 0 ), Fr( x0, yb, -1, 0 ) } ) Wall( f, yb - y0, 42.4f, H + .5f, .3f, BRICK_B, PLASTER, "base", "wall" );
	B( "base" ); Top( CONCR, x0 + .1f, x1 - .1f, y0 + .02f, yb - .1f, F ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0 + .1f, yb - .1f, H ); B( "white" ); Under( SMOOTH, x0 + .1f, x1 - .1f, y0 + .1f, yb - .1f, H - .3f ); Coping( new[] { P2( x0, y0 ), P2( x1, y0 ), P2( x1, yb ), P2( x0, yb ) }, H + .5f, "greystone", TRIM, .3f, .08f, true );
	float[] shut = { 1, .15f, 1, .55f, .12f, 1, .1f, 1 }; string[] nm = { "KEYS CUT", "LOCK-UP 2  TO LET", "SHOE REPAIRS", "LOCK-UP 4", "LOCK-UP 5  TO LET", "FRUIT", "LOCK-UP 7  TO LET", "UPHOLSTERY" }, cs = { "maroon", "shutter", "green", "shutter", "teal", "mustard", "shutter", "navy" };
	for ( int i = 0; i < nU; i++ )
	{
		var o = ops[i]; Roller( fs, o.Item1, o.Item2, F - .02f, F + 2.9f, .3f, shut[i], cs[i] ); B( "greystone" ); foreach ( float a in new[] { o.Item1 - .5f, o.Item2 } ) { OB( fs, TRIM, a, a + .5f, 0, .1f, 42.6f, H - .3f ); OB( fs, TRIM, a - .03f, a + .53f, 0, .15f, 42.6f, F + .35f ); } OB( fs, TRIM, i * w, (i + 1) * w, 0, .2f, H - .1f, H + .08f ); B( cs[i] == "shutter" ? "cream" : cs[i] ); OB( fs, PLAIN, o.Item1 + .02f, o.Item2 - .02f, 0, .07f, F + 2.95f, H - .15f ); Text( nm[i], At( fs, i * w + 3.1f, .085f, F + 3.27f ), fs.n, .26f, cs[i] == "shutter" ? new Color( .2f, .18f, .15f ) : new Color( .95f, .88f, .7f ), "Georgia" );
		Win( fb, i * w + 1.4f, i * w + 2.4f, F + 1.9f, F + 2.8f, "bronze", FROST, 1, false, .1f ); if ( i > 0 ) Partition( x0 + i * w, y0 + .25f, x0 + i * w, yb - .25f, F - .05f, H - .3f, "wall", "wall" ); Troffer( x0 + (i + .5f) * w, -277.8f, H - .3f, false );
	}
	// gates and yard wall either side of the lock-ups
	foreach ( var (a, b) in new[] { (-420.4f, -415f), (-406f, -402.1f) } ) { var f = Fr( a, -280.3f, 0, -1 ); Wall( f, b - a, 42.6f, 45.3f, .3f, BRICK_B, BRICK_B, "base", "base" ); B( "greystone" ); OB( f, TRIM, -.04f, b - a + .04f, -.35f, .05f, 45.3f, 45.42f ); } foreach ( float x in new[] { -414.75f, -406.25f, -351.9f, -340.4f } ) { var f = Fr( x, -280.3f, 0, -1 ); B( "base" ); OB( f, BRICK_B, -.28f, .28f, -.45f, .1f, 42.6f, 45.7f ); B( "greystone" ); OB( f, TRIM, -.34f, .34f, -.51f, .16f, 45.7f, 45.84f ); }
	{ var f = Fr( -420.4f, -247f, -1, 0 ); Wall( f, 33.3f, 42.6f, 45.3f, .3f, BRICK_B, BRICK_B, "base", "base" ); B( "greystone" ); OB( f, TRIM, -.04f, 33.34f, -.35f, .05f, 45.3f, 45.42f ); for ( int i = 0; i <= 6; i++ ) { float a = .3f + 32.7f * i / 6; B( "base" ); OB( f, BRICK_B, a - .25f, a + .25f, -.4f, .1f, 42.6f, 45.4f ); B( "greystone" ); OB( f, TRIM, a - .3f, a + .3f, -.45f, .15f, 45.4f, 45.52f ); } }
	{ var f = Fr( -340.2f, -280.2f, 1, 0 ); Wall( f, 16.1f, 42.6f, 45.3f, .3f, BRICK_B, BRICK_B, "base", "base" ); B( "greystone" ); OB( f, TRIM, -.04f, 16.1f, -.35f, .05f, 45.3f, 45.42f ); }
	B( "black" ); foreach ( var (x, y, dx, dy) in new[] { (-414.4f, -279.9f, .2f, 1f), (-406.6f, -279.9f, -.2f, 1f), (-351.5f, -279.9f, .1f, 1f), (-340.9f, -279.9f, -.1f, 1f) } ) { var d = V3( dx, dy, 0 ).Normal; Rail( V3( x, y, G + .05f ), V3( x, y, G + .05f ) + d * 3.6f, 2.1f, .15f, true ); }
	Text( "FOUNDRY ARCADE", V3( -418f, -280.33f, 44.6f ), V3( 0, -1, 0 ), .3f, new Color( .92f, .9f, .82f ), "Georgia" ); Text( "DELIVERIES", V3( -418f, -280.33f, 44.1f ), V3( 0, -1, 0 ), .22f, new Color( .92f, .9f, .82f ), "Georgia" );
	foreach ( float x in new[] { -363.2f, -359.8f, -357.7f, -354.3f } ) Stripe( x, -264.4f, x, -273.5f, .12f, G + .012f ); foreach ( float x in new[] { -376.8f, -372.8f } ) Stripe( x, -264.3f, x, -268f, .12f, G + .012f ); Put( "vista_truck", V3( -361.5f, -267.1f, G ), -90, root ); for ( int i = 0; i <= 8; i++ ) Stripe( -419.8f, -274.6f + i * 2.8f, -414.9f, -274.6f + i * 2.8f, .1f, G + .014f ); Put( "vista_van", V3( -417.3f, -270.4f, G ), 0, root, 1, null, true, new Color( .16f, .24f, .2f ) ); Put( "vista_car", V3( -417.2f, -259.2f, G ), 0, root, 1, null, true, new Color( .5f, .48f, .42f ) ); for ( int i = 0; i < 7; i++ ) Stripe( -400.6f + i * .7f, -263.2f, -399f + i * .7f, -260.4f, .14f, G + .014f ); B( "drain" ); OB( Fr( -411f, -279f, 1, 0 ), CONCR, 0, 31f, -.18f, .18f, 42.9f, G + .006f ); Text( "PERMIT PARKING", V3( -420.36f, -263.4f, 44.6f ), V3( 1, 0, 0 ), .26f, new Color( .92f, .9f, .82f ), "Georgia" ); Put( "vista_van", V3( -386.5f, -273.2f, G ), 0, root ); Put( "metal_wheely_bin", V3( -393f, -265.2f, G ), -90, root ); Put( "metalwheelybin02", V3( -386f, -265.2f, G ), -90, root ); Put( "metalwheelybin04", V3( -383f, -265.1f, G ), -88, root ); Put( S + "street/binbags/binbag_pile_a1.vmdl", V3( -380.6f, -265f, G ), 30, root ); Put( PALLET, V3( -350.4f, -265.4f, G ), 0, root ); Put( PALLET, V3( -350.4f, -265.4f, G + .21f ), 4, root ); Put( "trench_cover", V3( -368f, -270.5f, G + .002f ), 0, root );
	// Arcade Court
	float gz = G + .02f; foreach ( var (x, y) in new[] { (-416.4f, -243.4f), (-400.6f, -243.4f), (-416.4f, -236.2f) } ) { PlantBox( x - 1.6f, y - 1.6f, x + 1.6f, y + 1.6f, gz, 0 ); Tree( x, y, gz + .4f, .62f ); B( "base" ); foreach ( var (a, b, c, d) in new[] { (-1.95f, 1.95f, -1.95f, -1.6f), (-1.95f, 1.95f, 1.6f, 1.95f), (-1.95f, -1.6f, -1.6f, 1.6f), (1.6f, 1.95f, -1.6f, 1.6f) } ) Box( WOOD, V3( x + a, y + c, gz + .38f ), V3( x + b, y + d, gz + .46f ) ); }
	PlantBox( -412.6f, -246.8f, -404.2f, -245.4f, gz, 4 ); foreach ( var (x, y, yaw) in new[] { (-410.5f, -244.6f, 90f), (-406.3f, -244.6f, 90f), (-412f, -233f, -90f) } ) Put( BENCH, V3( x, y, gz ), yaw, root ); Put( "street_bin", V3( -408.4f, -244.6f, gz ), 90, root );
	{	// court clock on a stone base
		var c = V3( -408.4f, -237.5f, gz ); var f = Fr( c.x, c.y, 0, 1 ); B( "lime" ); foreach ( var (h, z0, z1) in new[] { (2.1f, 0f, .16f), (1.6f, .16f, .32f), (1.1f, .32f, .48f), (.5f, .48f, 1.5f), (.58f, 1.5f, 1.62f) } ) OB( f, h > 1 ? STONE : PLASTER, -h, h, -h, h, gz + z0, gz + z1 );
		B( "bronze" ); Lathe( METAL, c, 12, (.3f, 1.62f), (.24f, 1.8f), (.12f, 1.95f), (.1f, 3.7f), (.2f, 3.85f), (.24f, 3.95f) ); OB( f, METAL, -.62f, .62f, -.2f, .2f, gz + 3.95f, gz + 5.2f ); OB( f, METAL, -.7f, .7f, -.28f, .28f, gz + 5.2f, gz + 5.28f ); OB( f, METAL, -.45f, .45f, -.16f, .16f, gz + 5.28f, gz + 5.42f ); foreach ( int q in new[] { -1, 1 } ) Put( CLOCK, At( f, 0, q * .19f, gz + 4.58f ), q * 90, root, .68f );
		Text( "HOLLOWAY COURT", V3( -408.4f, -245.39f, gz + .26f ), V3( 0, 1, 0 ), .24f, new Color( .2f, .17f, .13f ), "Georgia" );
	}
	for ( int i = 0; i < 9; i++ ) Put( S + "street/parking_bollard/parking_bollard.vmdl", V3( -418.5f + i * 2.6f, Ln2( -418.5f + i * 2.6f ) - .5f, gz ), 0, root, 1.1f, null, true, new Color( .12f, .14f, .13f ) );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= CAPITOL MARKET HALL, x -484.5..-439.5, y -280.5..-251.5: one clear indoor build space =================
{
	bld = "H"; const float x0 = -484.5f, x1 = -439.5f, y0 = -280.5f, y1 = -251.5f, F = 43.17f, ZS = 52.0f, T = .45f, HS = 14.5f, RISE = 5.4f, YM = -266f; float RR = (HS * HS + RISE * RISE) / (2 * RISE), TH = MathF.Asin( HS / RR ), ZC = ZS + RISE - RR;
	var fs = Fr( x0, y0, 0, -1 ); var fe = Fr( x1, y0, 1, 0 ); var fn = Fr( x1, y1, 0, 1 ); var fw = Fr( x0, y1, -1, 0 );
	Vector3 Arc( float x, float t, float r ) => V3( x, YM + r * MathF.Sin( t ), ZC + r * MathF.Cos( t ) );
	void IronWin( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, int nx, int nz ) { B( "iron" ); OB( f, METAL, a0, a1, -.32f, -.24f, z0, z0 + .07f ); OB( f, METAL, a0, a1, -.32f, -.24f, z1 - .07f, z1 ); for ( int i = 0; i <= nx; i++ ) { float a = a0 + (a1 - a0) * i / nx, h = i == 0 || i == nx ? .04f : .02f; OB( f, METAL, MathF.Max( a - h, a0 ), MathF.Min( a + h, a1 ), -.31f, -.25f, z0, z1 ); } for ( int i = 1; i < nz; i++ ) { float z = z0 + (z1 - z0) * i / nz; OB( f, METAL, a0, a1, -.305f, -.255f, z - .02f, z + .02f ); } B( "glass" ); OB( f, GLASS, a0, a1, -.283f, -.277f, z0, z1 ); }
	const float WB = F + 1.7f, WT = F + 7.2f, NC = 32.5f; var so = new List<(float, float, float, float)>(); var no = so.ToList(); for ( int k = 0; k < 9; k++ ) { float c = 2.5f + 5 * k; if ( k != 4 ) so.Add( (c - 1.35f, c + 1.35f, WB, WT) ); if ( k > 4 && k != 6 ) no.Add( (c - 1.35f, c + 1.35f, WB, WT) ); }
	Wall( fs, 45, 42.4f, ZS + .1f, T, BRICK_OLD, BRICK_OLD, "base", "soot", so.Append( (20.5f, 24.5f, F, F + 4.6f) ).ToArray() ); Wall( fn, 45, 42.4f, ZS + .1f, T, BRICK_OLD, BRICK_OLD, "base", "soot", no.Append( (NC - 2.2f, NC + 2.2f, F, F + 4.6f) ).ToArray() );
	foreach ( var (f, l) in new[] { (fs, so), (fn, no) } ) foreach ( var (a0, a1, z0, z1) in l ) { IronWin( f, a0, a1, z0, z1, 3, 7 ); ArchHead( f, a0, a1, z1, .75f, PLASTER, "greystone", true, 8 ); B( "greystone" ); OB( f, TRIM, a0 - .15f, a1 + .15f, -.24f, .1f, z0 - .16f, z0 ); }
	// gables: wide door between smaller openings, arched light above
	foreach ( var (f, east) in new[] { (fe, true), (fw, false) } )
	{
		float dw = east ? 3f : 2.8f; var go = new[] { (14.5f - dw, 14.5f + dw, F, F + 5f), (5.4f, 7.9f, F, F + 3.4f), (21.1f, 23.6f, F, F + 3.4f), (1.6f, 3.4f, WB, F + 5.6f), (25.6f, 27.4f, WB, F + 5.6f) }; Wall( f, 29, 42.4f, ZS, T, BRICK_OLD, BRICK_OLD, "base", "soot", go );
		const int n = 20; float ro = RISE + .75f, wi = 9.2f, ri = 4.3f; Vector3 Ou( int i, float d ) { float t = -1 + 2f * i / n, q = (HS * HS + ro * ro) / (2 * ro), th = MathF.Asin( HS / q ) * t; return V3( 14.5f + q * MathF.Sin( th ), d, ZS + ro - q + q * MathF.Cos( th ) ); } Vector3 In( int i, float d, float g = 0 ) { float t = MathF.PI * i / n; return V3( 14.5f - (wi + g) * MathF.Cos( t ), d, ZS + .5f + (ri + g) * MathF.Sin( t ) ); }
		B( "base" ); FQ( f, BRICK_OLD, V3( 0, 0, ZS ), V3( 29, 0, ZS ), V3( 14.5f + wi, 0, ZS + .5f ), V3( 14.5f - wi, 0, ZS + .5f ) ); B( "soot" ); FQ( f, BRICK_OLD, V3( 29, -T, ZS ), V3( 0, -T, ZS ), V3( 14.5f - wi, -T, ZS + .5f ), V3( 14.5f + wi, -T, ZS + .5f ) );
		for ( int i = 0; i < n; i++ )
		{
			B( "base" ); FQ( f, BRICK_OLD, In( i, 0 ), In( i + 1, 0 ), Ou( i + 1, 0 ), Ou( i, 0 ) ); B( "soot" ); FQ( f, BRICK_OLD, In( i + 1, -T ), In( i, -T ), Ou( i, -T ), Ou( i + 1, -T ) );
			B( "greystone" ); FQ( f, TRIM, In( i, -T ), In( i + 1, -T ), In( i + 1, .06f ), In( i, .06f ) ); FQ( f, TRIM, In( i, .06f ), In( i + 1, .06f ), In( i + 1, .06f, .38f ), In( i, .06f, .38f ) ); FQ( f, TRIM, In( i, .06f, .38f ), In( i + 1, .06f, .38f ), In( i + 1, 0, .38f ), In( i, 0, .38f ) );
			var up = V3( 0, 0, .2f ); FQ( f, TRIM, Ou( i, .14f ) - up, Ou( i + 1, .14f ) - up, Ou( i + 1, .14f ) + up, Ou( i, .14f ) + up ); FQ( f, TRIM, Ou( i, .14f ) + up, Ou( i + 1, .14f ) + up, Ou( i + 1, -T - .08f ) + up, Ou( i, -T - .08f ) + up ); FQ( f, TRIM, Ou( i + 1, -T - .08f ) - up, Ou( i, -T - .08f ) - up, Ou( i, -T - .08f ) + up, Ou( i + 1, -T - .08f ) + up ); FQ( f, TRIM, Ou( i + 1, .14f ) - up, Ou( i, .14f ) - up, Ou( i, 0 ) - up, Ou( i + 1, 0 ) - up );
			B( "glass" ); FQ( f, GLASS, V3( 14.5f, -.28f, ZS + .5f ), In( i + 1, -.28f ), In( i, -.28f ) ); FQ( f, GLASS, V3( 14.5f, -.285f, ZS + .5f ), In( i, -.285f ), In( i + 1, -.285f ) );
			B( "iron" ); Vector3 W3( Vector3 q ) => At( f, q.x, q.y, q.z ); Vector3 Mid( int j, float s ) => Vector3.Lerp( V3( 14.5f, -.28f, ZS + .5f ), In( j, -.28f ), s ); if ( i % 2 == 0 && i > 0 ) Bar( METAL, W3( Mid( i, .28f ) ), W3( In( i, -.28f ) ), .07f, .09f ); foreach ( float s in new[] { .28f, .64f, .985f } ) Bar( METAL, W3( Mid( i, s ) ), W3( Mid( i + 1, s ) ), .07f, .07f );
		}
		B( "iron" ); OB( f, METAL, 14.5f - wi, 14.5f + wi, -.34f, -.22f, ZS + .5f, ZS + .62f ); B( "greystone" ); OB( f, TRIM, 14.5f - wi - .3f, 14.5f + wi + .3f, -.45f, .16f, ZS + .3f, ZS + .52f ); OB( f, STONE, 5f, 24f, 0, .1f, F + 5.75f, F + 7.35f ); OB( f, TRIM, 4.8f, 24.2f, 0, .22f, F + 7.35f, F + 7.55f ); OB( f, TRIM, 4.8f, 24.2f, 0, .16f, F + 5.6f, F + 5.75f ); OB( f, TRIM, 13.9f, 15.1f, -.2f, .3f, ZS + RISE + .45f, ZS + RISE + 1.7f );
		foreach ( float a in new[] { .55f, 4.4f, 9.6f, 19.4f, 24.6f, 28.45f } ) { bool end = a is < 1 or > 28; B( "base" ); OB( f, BRICK_OLD, a - .45f, a + .45f, 0, .32f, 42.6f, end ? ZS + .9f : F + 5.6f ); B( "greystone" ); OB( f, TRIM, a - .5f, a + .5f, 0, .38f, 42.6f, F + .7f ); OB( f, TRIM, a - .53f, a + .53f, -.1f, .42f, end ? ZS + .9f : F + 5.4f, end ? ZS + 1.2f : F + 5.6f ); }
		Text( east ? "CAPITOL MARKET HALL" : "MARKET HALL", At( f, 14.5f, .115f, F + 6.5f ), f.n, 1.0f, new Color( .2f, .17f, .13f ), "Georgia" );
		foreach ( var (a0, a1, z0, z1) in go.Skip( 3 ) ) { IronWin( f, a0, a1, z0, z1, 2, 5 ); ArchHead( f, a0, a1, z1, .5f, PLASTER, "greystone", true, 8 ); B( "greystone" ); OB( f, TRIM, a0 - .15f, a1 + .15f, -.24f, .1f, z0 - .16f, z0 ); }
		foreach ( var (a0, a1, z0, z1) in go.Skip( 1 ).Take( 2 ) ) { Shop( f, a0, a1, F - .02f, z1, (a0 + a1) / 2 - 1.19f, (a0 + a1) / 2 + 1.19f, 0, 0, "iron", PLAIN, "iron", z1, 100 ); B( "greystone" ); OB( f, TRIM, a0 - .2f, a1 + .2f, 0, .12f, z1, z1 + .35f ); }
		Roller( f, 14.5f - dw, 14.5f + dw, F - .02f, F + 5f, T, .08f, "iron" ); B( "greystone" ); OB( f, TRIM, 14.5f - dw - .3f, 14.5f + dw + .3f, 0, .12f, F + 5f, F + 5.45f ); B( "yellow" ); foreach ( int s in new[] { -1, 1 } ) Tube( METAL, At( f, 14.5f + s * (dw + .3f), .55f, F - .1f ), At( f, 14.5f + s * (dw + .3f), .55f, F + 1.05f ), .09f, -1, 14 );
	}
	foreach ( var (f, c, hw) in new[] { (fs, 22.5f, 2f), (fn, NC, 2.2f) } ) { Roller( f, c - hw, c + hw, F - .02f, F + 4.6f, T, .08f, "iron" ); B( "greystone" ); OB( f, TRIM, c - hw - .3f, c + hw + .3f, 0, .12f, F + 4.6f, F + 5.05f ); B( "yellow" ); foreach ( int s in new[] { -1, 1 } ) Tube( METAL, At( f, c + s * (hw + .3f), .5f, F - .1f ), At( f, c + s * (hw + .3f), .5f, F + 1.05f ), .08f, -1, 14 ); Text( f.n.y < 0 ? "MARKET STREET DOOR" : "FOUNDRY STREET DOOR", At( f, c, .13f, F + 4.82f ), f.n, .2f, new Color( .2f, .17f, .13f ), "Georgia" ); }
	// long sides: piers, plinth, corbels, gutter
	foreach ( var (f, from) in new[] { (fs, 0), (fn, 5) } ) { for ( int k = from; k <= 9; k++ ) { float a = Math.Clamp( 5f * k, .45f, 44.55f ); B( "base" ); OB( f, BRICK_OLD, a - .42f, a + .42f, 0, .3f, 42.6f, ZS - .75f ); B( "greystone" ); OB( f, TRIM, a - .48f, a + .48f, 0, .36f, 42.6f, F + .7f ); OB( f, TRIM, a - .5f, a + .5f, 0, .4f, ZS - .75f, ZS - .5f ); } float s0 = from * 5f - (from > 0 ? 3.2f : 0); B( "greystone" ); OB( f, TRIM, s0, 45, 0, .16f, ZS - .5f, ZS - .3f ); B( "base" ); for ( float a = s0 + .1f; a < 44.8f; a += .56f ) OB( f, BRICK_OLD, a, a + .28f, 0, .2f, ZS - .3f, ZS - .06f ); B( "iron" ); OB( f, METAL, s0, 45, .02f, .38f, ZS - .05f, ZS + .12f ); for ( int k = Math.Max( from, 1 ); k < 9; k += 2 ) Downpipe( f, 5f * k + .62f, 43.05f, ZS - .35f, "iron" ); }
	// barrel roof: metal skin, timber lining, glazed ridge monitor
	const int NA = 18; float Th( int i ) => -TH + 2 * TH * i / NA; for ( int i = 0; i < NA; i++ )
	{
		bool mid = i >= 7 && i < 11; float t0 = Th( i ), t1 = Th( i + 1 ), ro = RR + .16f, len = RR * (t1 - t0); for ( int k = 0; k < 9; k++ )
		{
			float a = x0 + T - .05f + (k == 0 ? 0 : 5 * k - .4f), b = k == 8 ? x1 - T + .05f : x0 + 5 * (k + 1); if ( mid && k is > 0 and < 8 ) continue; bool gl = i is 4 or 13 && k % 2 == 1;
			Vector2[] uv( float r ) => new Vector2[] { new( a, t0 * RR ), new( b, t0 * RR ), new( b, t1 * RR ), new( a, t1 * RR ) }.Select( q => q / r ).ToArray();
			if ( gl ) { B( "glass" ); Face( GLASS, new[] { Arc( a, t0, ro ), Arc( b, t0, ro ), Arc( b, t1, ro ), Arc( a, t1, ro ) }, uv( 2 ) ); Face( GLASS, new[] { Arc( a, t1, RR ), Arc( b, t1, RR ), Arc( b, t0, RR ), Arc( a, t0, RR ) }, uv( 2 ) ); continue; }
			B( "roofm" ); Face( CORR, new[] { Arc( a, t0, ro ), Arc( b, t0, ro ), Arc( b, t1, ro ), Arc( a, t1, ro ) }, uv( 3.25f ) ); B( "board" ); Face( BOARDS, new[] { Arc( a, t1, RR ), Arc( b, t1, RR ), Arc( b, t0, RR ), Arc( a, t0, RR ) }, uv( 2.4f ).Reverse().ToArray() );
		}
	}
	{
		float mx0 = x0 + 5, mx1 = x1 - 5, yh = RR * MathF.Sin( Th( 11 ) ), zb = Arc( 0, Th( 11 ), RR ).z, z1 = zb + 1.7f, zr = z1 + 1.5f; foreach ( int s in new[] { -1, 1 } )
		{
			var f = s < 0 ? Fr( mx0, YM - yh, 0, -1 ) : Fr( mx1, YM + yh, 0, 1 ); float l = mx1 - mx0; B( "iron" ); OB( f, METAL, -.1f, l + .1f, -.12f, .08f, zb - .1f, zb + .35f ); OB( f, METAL, -.15f, l + .15f, -.12f, .22f, z1 - .1f, z1 + .06f ); for ( int i = 0; i <= 28; i++ ) OB( f, METAL, l * i / 28 - .03f, l * i / 28 + .03f, -.08f, .03f, zb + .35f, z1 - .1f ); B( "glass" ); OB( f, GLASS, 0, l, -.03f, -.024f, zb + .35f, z1 - .1f );
			Vector3 e0 = V3( mx0 - .1f, YM + s * (yh + .3f), z1 + .02f ), e1 = V3( mx1 + .1f, YM + s * (yh + .3f), z1 + .02f ), r0 = V3( mx0 - .1f, YM, zr ), r1 = V3( mx1 + .1f, YM, zr ); B( "glass" ); if ( s < 0 ) Quad( GLASS, e0, e1, r1, r0 ); else Quad( GLASS, e1, e0, r0, r1 ); B( "iron" ); for ( int i = 0; i <= 28; i++ ) { float t = i / 28f; Bar( METAL, Vector3.Lerp( e0, e1, t ), Vector3.Lerp( r0, r1, t ), .05f, i % 4 == 0 ? .16f : .06f ); }
		}
		B( "iron" ); Bar( METAL, V3( mx0 - .1f, YM, zr + .04f ), V3( mx1 + .1f, YM, zr + .04f ), .25f, .1f ); foreach ( var (x, nx) in new[] { (mx0, -1), (mx1, 1) } ) { var f = Fr( x, YM - nx * yh, nx, 0 ); OB( f, METAL, 0, 2 * yh, -.06f, .03f, zb - .2f, z1 ); FQ( f, METAL, V3( 0, 0, z1 ), V3( 2 * yh, 0, z1 ), V3( yh, 0, zr ) ); FQ( f, METAL, V3( 2 * yh, -.05f, z1 ), V3( 0, -.05f, z1 ), V3( yh, -.05f, zr ) ); foreach ( float s in new[] { .25f, .5f, .75f } ) OB( f, METAL, 2 * yh * s - .04f, 2 * yh * s + .04f, .03f, .07f, zb, z1 ); }
	}
	// lattice arches, tie rods, purlins, wall posts with brackets
	for ( int k = 1; k < 9; k++ )
	{
		float x = x0 + 5 * k, ra = RR - .12f, rb = RR - .85f; B( "iron" ); const int seg = 18; for ( int i = 0; i < seg; i++ ) { float t0 = -TH + 2 * TH * i / seg, t1 = -TH + 2 * TH * (i + 1) / seg; Bar( METAL, Arc( x, t0, ra ), Arc( x, t1, ra ), .2f, .1f ); Bar( METAL, Arc( x, t0, rb ), Arc( x, t1, rb ), .2f, .1f ); Bar( METAL, Arc( x, t0, i % 2 == 0 ? ra : rb ), Arc( x, t1, i % 2 == 0 ? rb : ra ), .06f, .06f ); if ( i > 0 ) Bar( METAL, Arc( x, t0, ra ), Arc( x, t0, rb ), .05f, .05f ); }
		Bar( METAL, V3( x, y0 + T, ZS + .3f ), V3( x, y1 - T, ZS + .3f ), .045f, .045f ); foreach ( float s in new[] { -.55f, -.28f, 0f, .28f, .55f } ) Bar( METAL, V3( x, YM + RR * MathF.Sin( s * TH ), ZS + .3f ), Arc( x, s * TH, rb ), .03f, .03f );
		foreach ( int s in new[] { -1, 1 } ) { float y = YM + s * (HS - T - .13f); var f = Fr( x, y, 0, -s ); OB( f, METAL, -.12f, .12f, -.12f, .12f, F, ZS + .1f ); OB( f, METAL, -.2f, .2f, -.13f, .2f, F, F + .3f ); OB( f, METAL, -.2f, .2f, -.13f, .22f, ZS - .95f, ZS - .75f ); }
	}
	B( "iron" ); foreach ( int i in new[] { 1, 2, 3, 4, 5, 6, 7, 11, 12, 13, 14, 15, 16, 17 } ) Bar( METAL, Arc( x0 + T, Th( i ), RR - .05f ), Arc( x1 - T, Th( i ), RR - .05f ), .07f, .1f );
	// floor: jointed slab, painted plinth, services; everything else stays clear
	B( "conc" ); Top( CONCR, x0 + .02f, x1 - .02f, y0 + .02f, y1 - .02f, F ); B( "joint" ); for ( int k = 1; k < 9; k++ ) Quad( PLAIN, V3( x0 + 5 * k - .012f, y0 + T, F + .004f ), V3( x0 + 5 * k + .012f, y0 + T, F + .004f ), V3( x0 + 5 * k + .012f, y1 - T, F + .004f ), V3( x0 + 5 * k - .012f, y1 - T, F + .004f ) ); foreach ( float y in new[] { -273.2f, -266f, -258.8f } ) Quad( PLAIN, V3( x0 + T, y - .012f, F + .004f ), V3( x1 - T, y - .012f, F + .004f ), V3( x1 - T, y + .012f, F + .004f ), V3( x0 + T, y + .012f, F + .004f ) );
	foreach ( float x in new[] { -477f, -462f, -447f } ) foreach ( float y in new[] { -272.5f, -259.5f } ) { var g = Put( HBAY, V3( x, y, ZS - .15f ), 0, root, 1.25f, null, false ); g.Components.Get<ModelRenderer>().MaterialGroup = g.Components.Get<ModelRenderer>().Model.GetMaterialGroupName( 1 ); B( "cord" ); Tube( METAL, V3( x, y, ZS - .15f ), V3( x, y, Arc( 0, MathF.Asin( (y - YM) / RR ), RR ).z ), .02f, -1, 6, false ); } foreach ( float x in new[] { -475f, -462f, -449f } ) Lamp( V3( x, YM, ZS - .6f ), 19, new Color( 1f, .9f, .74f ) * 1.9f, root );
	Put( "electricalindustrialpanel1", V3( x0 + T, -276.6f + .9f, F + 1.6f ), 0, root ); Put( "consumerunit", V3( x0 + T, -274.6f, F + 1.7f ), 0, root ); foreach ( var (x, y, w) in new[] { (x0 + T + .12f, -256.6f, 180f), (x1 - T - .12f, -275.4f, 0f) } ) Put( EXT, V3( x, y, F + .9f ), w, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= shop row =================
// xa,ya west front corner; xb,yb east front corner; yk rear wall; ch = chamfer on the east corner.
((Vector3 o, Vector3 u, Vector3 n) f, float L, (Vector3 o, Vector3 u, Vector3 n) w, (Vector3 o, Vector3 u, Vector3 n) e, (Vector3 o, Vector3 u, Vector3 n) s, (Vector3 o, Vector3 u, Vector3 n) c, float Lc, float R) Row( string id, float xa, float ya, float xb, float yb, float yk, int st, string brick, string bst, string tst, string fst, int nw, float ww, bool openUp, float da, float dw, float ch, (float, float, float, float)[] west = null, (float, float, float, float)[] east = null, string floor = BOARDS, float back = 1.7f, bool arch = false, bool heavy = true )
{
	bld = id; const float F = 43.17f, L2 = 47.57f, H = 3.4f, T = .35f, SH = F + 3.35f; float R = L2 + H * (st - 1), Par = R + .95f; west ??= Array.Empty<(float, float, float, float)>(); east ??= Array.Empty<(float, float, float, float)>();
	var d0 = V3( xa - xb, ya - yb, 0 ).Normal; float bx = xb + d0.x * ch, by = yb + d0.y * ch, ey = yb - ch; var f = FL( bx, by, xa, ya ); float L = V3( xa - bx, ya - by, 0 ).Length; var w = FL( xa, ya, xa, yk ); var s = FL( xa, yk, xb, yk ); var e = FL( xb, yk, xb, ey ); var c = ch > 0 ? FL( xb, ey, bx, by ) : f; float Lc = ch > 0 ? V3( bx - xb, by - ey, 0 ).Length : 0; string rb = BRICK_OLD, rs = "soot";
	var up = new List<(float, float, float, float)>(); var upE = up.ToList(); var bk = up.ToList(); int ne = east.Length > 0 || ch > 0 ? (int)((ey - yk) / 3.2f) : 0; float We = ey - yk, Wx = xb - xa;
	for ( int k = 0; k < st - 1; k++ ) { float z = L2 + k * H + .72f; for ( int i = 0; i < nw; i++ ) { float a = L * (i + .5f) / nw; up.Add( (a - ww / 2, a + ww / 2, z, z + 1.95f) ); } for ( int i = 0; i < ne; i++ ) { float a = We * (i + .5f) / ne; upE.Add( (a - .6f, a + .6f, z, z + 1.95f) ); } for ( int i = 0; i < 2; i++ ) { float a = Wx * (i + .5f) / 2; bk.Add( (a - .55f, a + .55f, z + .1f, z + 1.75f) ); } }
	var glass = openUp ? GLASS : DARKGLASS; int per = nw; Wall( f, L, 42.4f, R, T, brick, PLAIN, bst, "paintwall", up.Append( (.55f, L - .55f, F, SH) ).ToArray() ); Wall( w, ya - yk, 42.4f, R, T, brick, PLAIN, bst, "paintwall", west ); Wall( e, We, 42.4f, R, T, brick, PLAIN, bst, "paintwall", upE.Concat( east ).ToArray() );
	bool rear = yk < -255; float wb = back > Wx / 2 ? 1.4f : Wx - 2.6f; Wall( s, Wx, 42.4f, R, T, rb, PLAIN, rs, "paintwall", rear ? bk.Append( (back - HW, back + HW, F, F + DH) ).Append( (wb, wb + 1.2f, F + 1.7f, F + 2.8f) ).ToArray() : Array.Empty<(float, float, float, float)>() );
	foreach ( var (q, l, m, sty) in new[] { (f, L, brick, bst), (w, ya - yk, brick, bst), (e, We, brick, bst), (s, Wx, rb, rs) } ) Wall( q, l, R, Par, T, m, BRICK_OLD, sty, "soot" );
	foreach ( var (q, list) in new[] { (f, up), (e, upE) } ) foreach ( var (a0, a1, z0, z1) in list ) { Win( q, a0, a1, z0, z1, "cream", glass, a1 - a0 > 1.7f ? 2 : 1 ); if ( arch ) { ArchHead( q, a0, a1, z1, .28f, TRIM, tst, true, 8, .16f ); B( tst ); OB( q, TRIM, a0 - .12f, a1 + .12f, -.16f, .08f, z0 - .12f, z0 ); } else SillLintel( q, a0, a1, z0, z1, tst, TRIM, .26f, .12f, heavy ); }
	if ( rear ) { foreach ( var (a0, a1, z0, z1) in bk ) { Win( s, a0, a1, z0, z1, "cream", glass ); SillLintel( s, a0, a1, z0, z1, "greystone", TRIM, .2f ); } Win( s, wb, wb + 1.2f, F + 1.7f, F + 2.8f, "cream", FROST, 1, false ); SillLintel( s, wb, wb + 1.2f, F + 1.7f, F + 2.8f, "greystone", TRIM, .2f ); DoorAt( xa + back, yk + T / 2, F, 90, "metaldoor04a", MFRAME, 100, new Color( .36f, .4f, .38f ) ); Downpipe( s, .35f, 43.05f, R - .2f ); Put( "electricalmeter", At( s, back + 1.2f, .02f, 44.8f ), -90, root, 1.15f ); }
	// shopfront, fascia, pilasters, string course, cornice
	Shop( f, .55f, L - .55f, F, SH, da - dw / 2, da + dw / 2, ch > 0 ? 0 : 1f, .5f, fst, PLAIN, fst, L2 - .42f, 100 ); B( fst ); OB( f, PLAIN, .15f, L - .15f, 0, .12f, SH - .02f, SH + .66f ); OB( f, PLAIN, .12f, L - .12f, 0, .2f, SH + .66f, SH + .73f ); OB( f, PLAIN, .08f, L - .08f, 0, .28f, SH + .73f, SH + .81f );
	foreach ( float a in new[] { .15f, L - .5f } ) { OB( f, PLAIN, a, a + .35f, 0, .1f, F - .1f, SH ); OB( f, PLAIN, a - .02f, a + .37f, 0, .14f, F - .1f, F + .32f ); OB( f, PLAIN, a - .02f, a + .37f, 0, .15f, SH - .16f, SH ); }
	var line = ch > 0 ? new[] { P2( xb, yk ), P2( xb, ey ), P2( bx, by ), P2( xa, ya ) } : new[] { P2( xb, yb ), P2( xa, ya ) }; if ( west.Length > 0 ) line = line.Append( P2( xa, yk ) ).ToArray(); if ( ch == 0 && east.Length > 0 ) line = line.Prepend( P2( xb, yk ) ).ToArray();
	if ( ch > 0 ) { Wall( c, Lc, 42.4f, R, T, brick, PLAIN, bst, "paintwall", Enumerable.Range( 0, st - 1 ).Select( k => (Lc / 2 - .7f, Lc / 2 + .7f, L2 + k * H + .72f, L2 + k * H + 2.67f) ).Append( (.4f, Lc - .4f, F, SH) ).ToArray() ); Wall( c, Lc, R, Par, T, brick, BRICK_OLD, bst, "soot" ); for ( int k = 0; k < st - 1; k++ ) { float z = L2 + k * H + .72f; Win( c, Lc / 2 - .7f, Lc / 2 + .7f, z, z + 1.95f, "cream", glass ); SillLintel( c, Lc / 2 - .7f, Lc / 2 + .7f, z, z + 1.95f, tst, TRIM ); } Shop( c, .4f, Lc - .4f, F, SH, .4f, Lc - .4f, 0, 0, fst, PLAIN, fst, L2 - .42f, 100 ); B( fst ); OB( c, PLAIN, 0, Lc, 0, .12f, SH - .02f, SH + .66f ); OB( c, PLAIN, 0, Lc, 0, .24f, SH + .66f, SH + .78f ); }
	B( tst ); Sweep( TRIM, new Vector2[] { new( 0, SH + .84f ), new( .08f, SH + .87f ), new( .08f, SH + .98f ), new( 0, SH + 1.03f ) }, line );
	if ( heavy ) { Sweep( TRIM, new Vector2[] { new( 0, R - .3f ), new( .07f, R - .3f ), new( .07f, R + .1f ), new( .4f, R + .14f ), new( .4f, R + .26f ), new( .5f, R + .4f ), new( .5f, R + .46f ), new( 0, R + .54f ) }, line ); int n = (int)(L / .6f); for ( int i = 0; i <= n; i++ ) { float a = .14f + (L - .28f) * i / n; OB( f, TRIM, a - .07f, a + .07f, .05f, .34f, R - .06f, R + .13f ); } } else { Sweep( TRIM, new Vector2[] { new( 0, R + .1f ), new( .1f, R + .13f ), new( .1f, R + .4f ), new( 0, R + .43f ) }, line ); Sweep( TRIM, new Vector2[] { new( 0, R - .3f ), new( .06f, R - .28f ), new( .06f, R - .18f ), new( 0, R - .16f ) }, line ); }
	var all = ch > 0 ? new[] { P2( xa, yk ), P2( xb, yk ), P2( xb, ey ), P2( bx, by ), P2( xa, ya ) } : new[] { P2( xa, yk ), P2( xb, yk ), P2( xb, yb ), P2( xa, ya ) }; Coping( all, Par, tst, TRIM, T, .05f, true );
	Vector2[] Ins( float q ) => ch > 0 ? new[] { P2( xa + q, yk + q ), P2( xb - q, yk + q ), P2( xb - q, ey - q ), P2( bx - q, by - q ), P2( xa + q, ya - q ) } : new[] { P2( xa + q, yk + q ), P2( xb - q, yk + q ), P2( xb - q, yb - q ), P2( xa + q, ya - q ) }; B( "base" ); Poly( floor, F, true, Ins( .03f ) ); Poly( BITUMEN, R, true, Ins( .1f ) ); if ( !openUp ) { B( "white" ); Poly( SMOOTH, L2 - .42f, false, Ins( .1f ) ); }
	Put( VENT + "1.vmdl", V3( xa + 2.4f, yk + 3f, R ), 0, root ); Put( VENT + "4.vmdl", V3( xb - 2.6f, yk + 4.6f, R ), 0, root ); return (f, L, w, e, s, c, Lc, R);
}
var cream = new Color( .95f, .88f, .7f );
// vacant unit with a room upstairs: stair along the west wall
void VacantFit( float xa, float ya, float xb, float yb, float yk, float ys, bool third )
{
	const float F = 43.17f, L2 = 47.57f; float T = .35f, hx0 = xa + T, hx1 = xa + 1.65f, r = (L2 - F) / 25, yt = ys - 24 * .26f; float Fy( float x ) => ya + (yb - ya) * (x - xa) / (xb - xa) - .1f;
	B( "base" ); Top( BOARDS, xa + .1f, xb - .1f, yk + .1f, yt, L2 ); Top( BOARDS, hx1, xb - .1f, yt, ys, L2 ); Poly( BOARDS, L2, true, P2( xa + .1f, ys ), P2( xb - .1f, ys ), P2( xb - .1f, Fy( xb - .1f ) ), P2( xa + .1f, Fy( xa + .1f ) ) );
	B( "white" ); float c = L2 - .42f; Under( SMOOTH, xa + .1f, xb - .1f, yk + .1f, yt, c ); Under( SMOOTH, hx1, xb - .1f, yt, ys, c ); Poly( SMOOTH, c, false, P2( xa + .1f, ys ), P2( xb - .1f, ys ), P2( xb - .1f, Fy( xb - .1f ) ), P2( xa + .1f, Fy( xa + .1f ) ) ); Poly( SMOOTH, L2 + 2.95f, false, P2( xa + .1f, yk + .1f ), P2( xb - .1f, yk + .1f ), P2( xb - .1f, Fy( xb - .1f ) ), P2( xa + .1f, Fy( xa + .1f ) ) );
	OB( Fr( hx1, yt, -1, 0 ), PLAIN, -(ys - yt), 0, -.02f, .02f, c, L2 ); OB( Fr( hx0, yt, 0, 1 ), PLAIN, -1.3f, 0, -.02f, .0f, c, L2 ); OB( Fr( hx0, ys, 0, -1 ), PLAIN, 0, 1.3f, -.02f, .0f, c, L2 );
	Flight( Fr( hx1 - .05f, ys, 0, 1 ), 0, 1.25f, F, 25, r, .26f, WOODA, "tank" ); B( "black" ); Rail( V3( hx1 - .1f, ys, F + r * .5f ), V3( hx1 - .1f, yt, L2 - r * .5f ), 1f, .2f ); Rail( V3( hx1, yt, L2 ), V3( hx1, ys + .02f, L2 ), 1.02f, .16f ); Rail( V3( hx0, ys + .02f, L2 ), V3( hx1, ys + .02f, L2 ), 1.02f, .16f );
	foreach ( var (y, z) in new[] { (yk + 3f, c), (yb - 3.4f, c), (yk + 3f, L2 + 2.95f), (yb - 3.6f, L2 + 2.95f) } ) Troffer( (hx1 + xb) / 2, y, z, false ); Lamp( V3( (hx1 + xb) / 2, (yk + yb) / 2, F + 3.2f ), 8.5f, new Color( 1f, .92f, .78f ) * 1.5f, root ); Lamp( V3( (hx1 + xb) / 2, (yk + yb) / 2, L2 + 2.3f ), 8.5f, new Color( 1f, .92f, .78f ) * 1.4f, root );
	Skirt( Fr( xb - T, yk + T, -1, 0 ), -(yb - yk - .9f), 0, F ); Skirt( Fr( xb - T, yk + T, -1, 0 ), -(yb - yk - .9f), 0, L2 ); Put( "consumerunit", V3( xb - T, yk + 1f, F + 1.7f ), 180, root );
}
{	// hardware store on the Mill Avenue corner, three storeys, open west side
	const float F = 43.17f; var west = new List<(float, float, float, float)> { (1f, 6.2f, F, F + 3.35f) }; for ( int k = 0; k < 2; k++ ) foreach ( float a in new[] { 1.4f, 4.1f, 6.8f } ) west.Add( (a - .55f, a + .55f, 48.29f + 3.4f * k, 50.24f + 3.4f * k) );
	var q = Row( "HW", -520.5f, -261.2f, -506f, -253.4f, -269.5f, 3, BRICK_B, "base", "stone", "green", 5, 1.15f, false, 8.1f, 2.6f, 0, west.ToArray(), null, OLDBOARDS, 8f, true );
	Screen( q.w, 1f, 6.2f, -.18f, F, F + 3.35f, .5f, F + 2.5f, 3, "green", PLAIN, "green" ); B( "green" ); OB( q.w, PLAIN, .6f, 6.6f, 0, .12f, F + 3.33f, F + 4.01f ); OB( q.w, PLAIN, .55f, 6.65f, 0, .24f, F + 4.01f, F + 4.12f ); foreach ( var (a0, a1, z0, z1) in west.Skip( 1 ) ) { Win( q.w, a0, a1, z0, z1, "cream", DARKGLASS ); ArchHead( q.w, a0, a1, z1, .28f, TRIM, "stone", true, 8, .16f ); }
	Text( "DUNMORE HARDWARE", At( q.f, q.L / 2, .135f, F + 3.68f ), q.f.n, .42f, cream, "Georgia" ); Text( "TOOLS · PAINT · TIMBER", At( q.w, 3.6f, .135f, F + 3.68f ), q.w.n, .28f, cream, "Georgia" ); Text( "DUNMORE & CO", At( q.w, 4.1f, .02f, 54.7f ), q.w.n, .62f, new Color( .9f, .86f, .75f, .7f ), "Georgia" );
	float y0 = -269.15f; var sb = Fr( -506.35f, y0, 0, 1 ); string[] box = { "pR", "pB", "pY", "pK", "pW", "pG", "board" }; Shelves( sb, 0.2f, 3.4f, F, 2.3f, 6, .42f, METAL, "alu", box, .1f, .34f, .1f, .28f ); Shelves( sb, 8.1f, 13.4f, F, 2.3f, 6, .42f, METAL, "alu", box, .1f, .34f, .1f, .28f );
	foreach ( float x in new[] { -516f, -513f } ) foreach ( int s in new[] { -1, 1 } ) Shelves( Fr( x, -264.9f, s, 0 ), -2f, 2f, F, 1.6f, 4, .42f, METAL, "alu", box, .1f, .34f, .1f, .3f );
	var ea = Fr( -506.35f, y0, -1, 0 ); B( "board" ); OB( ea, PLAIN, -9.4f, -1.6f, 0, .03f, F + .9f, F + 2.6f ); var tr = new Random( 5 ); for ( int i = 0; i < 26; i++ ) { float a = -9.1f + (i % 13) * .58f, z = F + (i < 13 ? 1.3f : 2.05f), h = .25f + (float)tr.NextDouble() * .3f; B( i % 3 == 0 ? "pR" : i % 3 == 1 ? "tank" : "pY" ); OB( ea, PLAIN, a - .016f, a + .016f, .04f, .07f, z - .12f, z - .12f + h * .7f ); B( "alu" ); OB( ea, METAL, a - .07f, a + .07f, .035f, .075f, z - .12f + h * .7f, z - .04f + h * .7f ); }
	var ct = Fr( -508.6f, -260.4f, -1, 0 ); Counter( ct, -3f, 0, .7f, F, "green" ); Put( REG, At( ct, -1.2f, -.35f, F + 1.05f ), 180, root ); Put( "toolchest", V3( -507.1f, -256.6f, F ), 180, root ); Put( "wheelbarrow", V3( -517.2f, -261.5f, F ), 28, root ); Put( LADDER, V3( -519.75f, -268.3f, F + 1.6f ), 0, root, 1, Rotation.From( 9, 0, 0 ) ); Put( "step_ladder_02", V3( -518.6f, -268f, F ), 0, root );
	for ( int i = 0; i < 12; i++ ) Put( "paint_can", V3( -518.9f + i % 4 * .27f, -264f - i / 4 * .3f, F + (i % 4 == 1 ? 0 : 0) ), i * 40, root ); foreach ( float x in new[] { -517f, -510.6f } ) foreach ( float y in new[] { -266.5f, -261.6f } ) Troffer( x, y, 47.15f, false ); Lamp( V3( -516f, -264.6f, F + 3.3f ), 9, new Color( 1f, .92f, .78f ) * 1.6f, root ); Lamp( V3( -509.6f, -262f, F + 3.3f ), 9, new Color( 1f, .92f, .78f ) * 1.6f, root );
}
{	// vacant, two storeys, cream brick
	var q = Row( "V2", -506, -253.4f, -497, -249.9f, -264, 2, BRICK_C, "creambrick", "conc", "maroon", 2, 2.6f, true, 3f, 1.7f, 0, null, null, BOARDS, 7f, false, false ); Text( "SHOP & LOFT TO LET", At( q.f, q.L / 2, .135f, 46.85f ), q.f.n, .36f, cream, "Georgia" ); VacantFit( -506, -253.4f, -497, -249.9f, -264, -255.9f, false ); Put( "step_ladder_02", V3( -498.2f, -257.6f, 43.17f ), 140, root );
}
{	// launderette on the alley corner
	const float F = 43.17f; var q = Row( "L", -497, -249.9f, -491, -248.4f, -264, 2, BRICK_A, "base", "greystone", "teal", 3, 1.05f, false, 1.6f, 1.6f, 0, null, new[] { (9.2f, 11.8f, F + .9f, F + 2.9f) }, WHITETILE, 4.6f ); Win( q.e, 9.2f, 11.8f, F + .9f, F + 2.9f, "cream", GLASS, 2, false ); SillLintel( q.e, 9.2f, 11.8f, F + .9f, F + 2.9f, "greystone", TRIM ); Text( "ALLEY WASH", At( q.f, q.L / 2, .135f, F + 3.68f ), q.f.n, .4f, cream, "Georgia" ); Text( "LAUNDERETTE", At( q.e, 10.5f, .02f, F + 3.5f ), q.e.n, .34f, new Color( .9f, .87f, .8f ), "Georgia" );
	for ( int i = 0; i < 8; i++ ) Put( "washingmachine", V3( -496.65f + .47f, -262.2f + i * .78f, F ), 0, root ); B( "alu" ); OB( Fr( -496.65f, -262.6f, 1, 0 ), METAL, 0, 6.3f, 0, .82f, F + .95f, F + .99f ); for ( int i = 0; i < 4; i++ ) { var f = Fr( -491.35f, -262.4f + i * 1.1f, -1, 0 ); B( "alu" ); OB( f, METAL, -1.02f, 0, 0, .7f, F, F + 1.95f ); B( "black" ); foreach ( float z in new[] { .5f, 1.4f } ) Tube( METAL, At( f, -.51f, .7f, F + z ), At( f, -.51f, .73f, F + z ), .27f, -1, 16 ); }
	Put( BENCH, V3( -494f, -257.2f, F ), 0, root ); Troffer( -494f, -261f, 47.15f, false ); Troffer( -494f, -254f, 47.15f, false ); Lamp( V3( -494f, -257f, F + 3.2f ), 9, new Color( 1f, .96f, .88f ) * 1.6f, root );
	Put( S + "industrial/aircon_unit_wall/aircon_unit_large_wall.vmdl", At( q.e, 3f, 0, 45.6f ), 0, root ); Put( S + "street/security_light/security_light.vmdl", At( q.e, 6.4f, 0, 47.2f ), 0, root );
}
{	// vacant, three storeys, beside the hall forecourt
	var q = Row( "V1", -461, -241f, -451.5f, -238.7f, -251.2f, 3, BRICK_A, "pinkbrick", "lime", "navy", 3, 1.25f, true, 3.4f, 1.7f, 0, new[] { (4.2f, 5.6f, 48.4f, 50.2f) }, null, OLDBOARDS ); Win( q.w, 4.2f, 5.6f, 48.4f, 50.2f, "cream", GLASS ); SillLintel( q.w, 4.2f, 5.6f, 48.4f, 50.2f, "lime", TRIM ); Text( "TO LET  WITH ROOM ABOVE", At( q.f, q.L / 2, .135f, 46.85f ), q.f.n, .33f, cream, "Georgia" ); VacantFit( -461, -241f, -451.5f, -238.7f, -251.2f, -243.4f, true ); Text( "SLEEP WELL AT THE HOLLOWAY COURT HOTEL", At( q.w, 5f, .02f, 53.2f ), q.w.n, .2f, new Color( .9f, .86f, .75f, .8f ), "Georgia" );
}
{	// diner on the Capitol Avenue corner
	const float F = 43.17f; var q = Row( "D", -451.5f, -238.7f, -439.5f, -235.8f, -251.2f, 2, BRICK_C, "dinerwall", "alu", "maroon", 3, 2.0f, false, 7.6f, 1.6f, 2.6f, null, new[] { (1.0f, 5.6f, F, F + 3.35f), (6.6f, 11.4f, F, F + 3.35f) }, CHECK, 1.7f, false, false );
	foreach ( var (a0, a1) in new[] { (1.0f, 5.6f), (6.6f, 11.4f) } ) Screen( q.e, a0, a1, -.18f, F, F + 3.35f, .5f, F + 2.5f, 3, "maroon", PLAIN, "maroon" ); B( "maroon" ); OB( q.e, PLAIN, .3f, 12.1f, 0, .12f, F + 3.33f, F + 4.01f ); OB( q.e, PLAIN, .3f, 12.1f, 0, .24f, F + 4.01f, F + 4.12f ); B( "alu" ); foreach ( var (f, l) in new[] { (q.f, q.L), (q.e, 12.6f), (q.c, q.Lc) } ) foreach ( float z in new[] { 3.42f, 3.9f } ) OB( f, METAL, .1f, l - .1f, .12f, .15f, F + z, F + z + .05f );
	Text( "CAPITOL DINER", At( q.f, q.L / 2, .135f, F + 3.68f ), q.f.n, .36f, cream ); Text( "CAPITOL DINER", At( q.e, 6.2f, .135f, F + 3.68f ), q.e.n, .36f, cream ); Text( "EAT", At( q.c, q.Lc / 2, .135f, F + 3.68f ), q.c.n, .38f, cream );
	{ var o = At( q.c, q.Lc / 2, 0, 0 ); var f = (V3( o.x, o.y, 0 ), q.c.u, q.c.n); B( "maroon" ); OB( f, METAL, -.13f, .13f, .3f, 1.5f, 48.2f, 53.4f ); B( "alu" ); OB( f, METAL, -.16f, .16f, .24f, 1.56f, 53.4f, 53.52f ); OB( f, METAL, -.16f, .16f, .24f, 1.56f, 48.1f, 48.2f ); OB( f, METAL, -.05f, .05f, 0, .3f, 52.6f, 52.7f ); OB( f, METAL, -.05f, .05f, 0, .3f, 48.9f, 49f ); for ( int i = 0; i < 5; i++ ) foreach ( int s in new[] { -1, 1 } ) Text( "DINER"[i].ToString(), At( f, s * .145f, .9f, 52.8f - i * 1f ), q.c.u * s, .62f, new Color( 1f, .93f, .75f ) ); }
	// counter, stools, booths, kitchen behind a pass
	float yk = -250.85f; Partition( -451.2f, -247.4f, -443.2f, -247.4f, F - .02f, 47.15f, "cream", "wall", (.9f, .9f + 2 * HW, F, F + DH), (3.2f, 6.6f, F + 1.1f, F + 2.1f) ); Partition( -443.2f, -247.5f, -443.2f, yk - .05f, F - .02f, 47.15f, "cream", "wall" ); Partition( -441.3f, -247.4f, -439.8f, -247.4f, F - .02f, 47.15f, "cream", "wall" ); DoorAt( -451.2f + .9f + HW, -247.4f, F, 90, "wooden_door_01d", WFRAME, 95 ); DoorAt( -442.25f, -247.4f, F, 90, "wooden_door_01b", WFRAME, 95 ); Partition( -443.3f, -247.4f, -442.95f, -247.4f, F - .02f, 47.15f, "cream", "wall" ); Partition( -441.54f, -247.4f, -441.2f, -247.4f, F - .02f, 47.15f, "cream", "wall" ); Partition( -443f, -247.4f, -441.4f, -247.4f, F + DH, 47.15f, "cream", "wall" );
	var ct = Fr( -449.6f, -245f, 0, 1 ); Counter( ct, -6.2f, 0, .62f, F, "maroon", METAL, "alu" ); Put( REG, At( ct, -.7f, -.3f, F + 1.05f ), -90, root ); for ( int i = 0; i < 7; i++ ) { var p = At( ct, -.6f - i * .85f, .55f, F ); B( "pipe" ); Lathe( METAL, p, 12, (.2f, 0), (.2f, .03f), (.04f, .05f), (.04f, .66f) ); B( "maroon" ); Lathe( PLAIN, p + Vector3.Up * .66f, 12, (.17f, 0), (.19f, .03f), (.19f, .08f), (.14f, .11f) ); }
	B( "alu" ); OB( Fr( -448f, -247.3f, 0, 1 ), METAL, -3.4f, 0, -.2f, .3f, F + 1.06f, F + 1.1f ); OB( Fr( -446.4f, -247.28f, 0, 1 ), METAL, -2.6f, 0, 0, .4f, F, F + .92f ); foreach ( var (s, a, z) in new[] { ("BURGER 5.50   CHILI 4.75   EGGS ALL DAY 4.25", 4.9f, 2.85f), ("PIE 2.75   COFFEE 1.50   SHAKES 3.25", 4.9f, 2.6f) } ) Text( s, V3( -451.2f + a, -247.285f, F + z ), V3( 0, 1, 0 ), .12f, new Color( .35f, .05f, .05f ) );
	{	// tiled counter wall, dado round the room, pictures
		var kf = Fr( -443.2f, -247.3f, 0, 1 ); B( "white" ); FQ( kf, WALLTILE, V3( 0, .012f, F ), V3( 4.75f, .012f, F ), V3( 4.75f, .012f, F + 1.06f ), V3( 0, .012f, F + 1.06f ) ); FQ( kf, WALLTILE, V3( 0, .012f, F + 1.06f ), V3( 1.3f, .012f, F + 1.06f ), V3( 1.3f, .012f, F + 2.2f ), V3( 0, .012f, F + 2.2f ) );
		var wf = Fr( -451.15f, -238.9f, 1, 0 ); B( "maroon" ); OB( wf, PLAIN, -8.3f, 0f, 0, .025f, F, F + 1f ); B( "alu" ); OB( wf, METAL, -8.3f, 0f, 0, .04f, F + 1f, F + 1.06f ); foreach ( float a in new[] { -1.6f, -3.4f, -5.2f } ) Put( S + "home/picture_frame_01/picture_frame_01.vmdl", At( wf, a, 0, F + 1.95f ), 0, root );
	}
	void Booth( float x, float y, bool alongY ) { foreach ( int s in new[] { -1, 1 } ) { var f = alongY ? Fr( x, y + s * .95f, 0, -s ) : Fr( x + s * .95f, y, -s, 0 ); B( "maroon" ); OB( f, PLAIN, -.6f, .6f, -.12f, .42f, F + .12f, F + .46f ); OB( f, PLAIN, -.6f, .6f, -.24f, -.08f, F + .12f, F + 1.12f ); B( "alu" ); OB( f, METAL, -.61f, .61f, -.25f, -.07f, F + 1.12f, F + 1.15f ); B( "black" ); OB( f, PLAIN, -.56f, .56f, -.2f, .36f, F, F + .12f ); } var t = Fr( x, y, alongY ? 1 : 0, alongY ? 0 : -1 ); B( "white" ); if ( alongY ) OB( Fr( x, y, 0, -1 ), PLAIN, -.58f, .58f, -.36f, .36f, F + .74f, F + .78f ); else OB( Fr( x, y, 0, -1 ), PLAIN, -.36f, .36f, -.58f, .58f, F + .74f, F + .78f ); B( "pipe" ); Lathe( METAL, V3( x, y, F ), 12, (.22f, 0), (.22f, .03f), (.04f, .05f), (.04f, .74f) ); }
	Booth( -440.6f, -245.4f, true ); Booth( -440.6f, -243f, true ); Booth( -440.6f, -240.6f, true ); Booth( -446.2f, -238.95f, false );
	Put( S + "kitchen/kitchen_work_counter_04/kitchen_work_counter_04.vmdl", V3( -446.6f, -249.3f, F + .02f ), 90, root, .75f ); foreach ( float x in new[] { -450.6f, -449.8f } ) Put( "old_cooker", V3( x, yk + .4f, F ), 90, root ); Put( "fridge", V3( -443.8f, yk + .6f, F ), 90, root ); Put( WC, V3( -440.5f, yk + .6f, F ), 90, root ); Put( SINK, V3( -443.1f, -249f, F ), 0, root );
	foreach ( var (x, y) in new[] { (-448f, -243.2f), (-444.6f, -243.2f), (-441f, -243.2f), (-448.4f, -239.8f) } ) { Put( "pendant_light", V3( x, y, F + 2.7f ), 0, root, 1.25f, null, false ); B( "cord" ); Tube( METAL, V3( x, y, F + 2.7f ), V3( x, y, 47.15f ), .006f, -1, 6, false ); B( "emit" ); Lathe( EMIT, V3( x, y, F + 2.37f ), 8, (.02f, 0), (.05f, .04f), (.03f, .09f) ); } Troffer( -447f, -249.2f, 47.15f, false ); Troffer( -441.4f, -249.2f, 47.15f, false ); Lamp( V3( -447.6f, -241.8f, F + 2.9f ), 8, new Color( 1f, .82f, .58f ) * 1.6f, root ); Lamp( V3( -442.4f, -243.6f, F + 2.9f ), 8, new Color( 1f, .82f, .58f ) * 1.5f, root ); Lamp( V3( -446f, -249.2f, F + 3.2f ), 6, new Color( 1f, .96f, .88f ) * 1.3f, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= C1R3 alley, car park, forecourt =================
{
	bld = "Z"; const float G = 43.12f; float NR( float x ) => x < -506 ? -261.2f + (x + 520.5f) * .5379f : x < -497 ? -253.4f + (x + 506) * .3889f : x < -491 ? -249.9f + (x + 497) * .25f : x < -484.5f ? -248.4f + (x + 491) * .2462f : x < -461 ? -246.8f + (x + 484.5f) * .2468f : -241f + (x + 461) * .2421f;
	B( "asph" ); void Lay( float a, float b, float c, float d ) { for ( float x = a; x < b - .01f; x += 8 ) for ( float y = c; y < d - .01f; y += 8 ) Top( ASPH, x, MathF.Min( x + 8, b ), y, MathF.Min( y + 8, d ), G ); }
	Lay( -520.5f, -484.5f, -280.5f, -269.5f ); Lay( -506f, -484.5f, -269.5f, -264f ); Poly( ASPH, G, true, P2( -491, -264 ), P2( -484.5f, -264 ), P2( -484.5f, -246.8f ), P2( -491, -248.4f ) ); B( "paver" ); Poly( PAVER, G + .02f, true, P2( -484.5f, -251.5f ), P2( -461, -251.5f ), P2( -461, -241f ), P2( -484.5f, -246.8f ) ); B( "drain" ); OB( Fr( -487.75f, -280.4f, 1, 0 ), CONCR, 0, 32.5f, -.18f, .18f, 42.9f, G + .006f );
	B( "walk" ); foreach ( var (xa, ya, xb, yb) in new[] { (-520.5f, -261.2f, -506f, -253.4f), (-506f, -253.4f, -497f, -249.9f), (-497f, -249.9f, -491f, -248.4f), (-461f, -241f, -439.5f, -235.8f) } ) { var f = FL( xb, yb, xa, ya ); float l = V3( xb - xa, yb - ya, 0 ).Length; FQ( f, WALK, V3( 0, .9f, 43.13f ), V3( l, .9f, 43.13f ), V3( l, -.03f, 43.165f ), V3( 0, -.03f, 43.165f ) ); }
	foreach ( var (f, a0, a1) in new[] { (Fr( -484.5f, -280.5f, 0, -1 ), 0f, 45f), (Fr( -439.5f, -280.5f, 1, 0 ), 0f, 45f), (Fr( -520.5f, -261.2f, -1, 0 ), 0f, 8.3f) } ) FQ( f, WALK, V3( a0, .9f, 43.13f ), V3( a1, .9f, 43.13f ), V3( a1, -.03f, 43.165f ), V3( a0, -.03f, 43.165f ) ); B( "conc" ); foreach ( float y in new[] { -266f } ) Top( CONCR, -486f, -484.4f, y - 3.3f, y + 3.3f, 43.155f );
	for ( int i = 0; i <= 9; i++ ) Stripe( -517.4f + i * 2.6f, -279.9f, -517.4f + i * 2.6f, -275.1f, .1f, G + .014f ); for ( int i = 0; i <= 4; i++ ) Stripe( -505.4f + i * 2.6f, -270.3f, -505.4f + i * 2.6f, -265.6f, .1f, G + .014f ); Stripe( -487.75f, -258f, -487.75f, -262f, .12f, G + .02f );
	// lapped joints under the public pavement, so no ground shows at the seam
	B( "walk" ); foreach ( var (xa, ya, xb, yb) in new[] { (-491f, -248.4f, -484.5f, -246.8f), (-484.5f, -246.8f, -461f, -241f), (-420.5f, -231.6f, -396f, -225f) } ) { var f = FL( xb, yb, xa, ya ); FQ( f, WALK, V3( -.1f, .7f, 43.126f ), V3( V3( xb - xa, yb - ya, 0 ).Length + .1f, .7f, 43.126f ), V3( V3( xb - xa, yb - ya, 0 ).Length + .1f, -.2f, 43.126f ), V3( -.1f, -.2f, 43.126f ) ); }
	Top( WALK, -491.5f, -484f, -281f, -280.4f, 43.115f ); Top( WALK, -420.6f, -340f, -281f, -280.3f, 43.115f ); Top( WALK, -521f, -520.4f, -276f, -269f, 43.115f ); Top( WALK, -421f, -420.4f, -247f, -231.6f, 43.126f );
	// low wall and hedge to both streets, bay stops
	foreach ( var (x0, y0, x1, y1) in new[] { (-520.4f, -280.4f, -491.4f, -280.1f), (-520.4f, -280.1f, -520.1f, -275.6f) } ) { B( "soot" ); Box( BRICK_OLD, V3( x0, y0, 42.6f ), V3( x1, y1, 43.95f ) ); B( "greystone" ); Box( TRIM, V3( x0 - .06f, y0 - .06f, 43.95f ), V3( x1 + .06f, y1 + .06f, 44.05f ) ); } B( "conc" ); for ( int i = 0; i < 9; i++ ) OB( Fr( -516.1f + i * 2.6f, -279.3f, 0, -1 ), CONCR, -.85f, .85f, -.08f, .08f, G, G + .12f );
	foreach ( var (id, x, y, yaw, c) in new[] { ("vista_car", -513.5f, -277.5f, 90f, new Color( .2f, .3f, .42f )), ("vista_pickup", -505.7f, -277.4f, 90f, new Color( .42f, .1f, .08f )), ("vista_car", -497.9f, -277.5f, -90f, new Color( .55f, .54f, .5f )), ("vista_van", -501.5f, -267.9f, 90f, new Color( .85f, .85f, .82f )) } ) Put( id, V3( x, y, G ), yaw, root, 1, null, true, c );
	Text( "CUSTOMER PARKING", V3( -506f, -280.42f, 43.55f ), V3( 0, -1, 0 ), .26f, new Color( .92f, .9f, .82f ), "Georgia" ); foreach ( var (id, x, y, w) in new[] { ("metal_wheely_bin", -490.2f, -262.6f, 0f), ("metalwheelybin02", -490.2f, -254.6f, 0f), ("metalwheelybin04", -508.6f, -270.3f, -90f) } ) Put( id, V3( x, y, G ), w, root ); Put( S + "street/binbags/binbag_pile_a1.vmdl", V3( -490.4f, -260.4f, G ), 60, root );
	foreach ( float x in new[] { -481.6f, -464.2f } ) { PlantBox( x - 1.3f, -249.4f, x + 1.3f, -246.8f + (x > -470 ? 3f : 1.2f), G + .02f, 0 ); Tree( x, -248f, G + .4f, .5f ); } Put( BENCH, V3( -478.8f, -250.6f, G + .02f ), 90, root ); Put( "street_bin", V3( -466.6f, -250.8f, G + .02f ), 90, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ---------- glazed door leaves, each its own hinged object ----------
foreach ( var (st, hinge, dir, w, h, open) in glazedLeaves )
{
	faces = new(); var k = new GameObject( true, "Shop door" ); k.Parent = doors; var f = (hinge.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float z = hinge.z;
	OB( f, PLAIN, 0, .1f, -.022f, .022f, z, z + h ); OB( f, PLAIN, w - .1f, w, -.022f, .022f, z, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z + h - .1f, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z, z + .26f ); OB( f, METAL, w - .075f, w - .05f, -.075f, .075f, z + .85f, z + 1.3f );
	var a = Flush( "Leaf", k, true, 0, styles[st].c ); OB( f, GLASS, .1f, w - .1f, -.004f, .004f, z + .26f, z + h - .1f ); var b = Flush( "Leaf glass", k, true ); a.Static = b.Static = false; var pa = a.GameObject.WorldPosition; var pb = b.GameObject.WorldPosition;
	k.WorldPosition = hinge * U; a.GameObject.WorldPosition = pa; b.GameObject.WorldPosition = pb; k.WorldRotation = Rotation.FromYaw( open ); Hinge( k, -open );
}
var counts = new Dictionary<string, int>(); var names = new Dictionary<string, string> { ["A"] = "Foundry Arcade facade", ["I"] = "Foundry Arcade interior", ["F"] = "Foundry Arcade shops", ["Y"] = "Arcade yard and court", ["H"] = "Capitol Market Hall", ["HW"] = "Hardware", ["V2"] = "Vacant loft", ["L"] = "Launderette", ["V1"] = "Vacant with room above", ["D"] = "Diner", ["Z"] = "Alley and car park" }; var parents = names.ToDictionary( p => p.Key, p => { var g = new GameObject( true, p.Value ); g.Parent = root; return g; } );
foreach ( var (key, list) in buckets )
{
	cancellationToken.ThrowIfCancellationRequested(); var part = key.Split( '|' ); var s = styles[part[1]]; counts[part[0]] = counts.GetValueOrDefault( part[0] ) + list.Count;
	for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).ToList(); Flush( part[1], parents[part[0]], s.solid, s.smooth, s.c, part[1] is not ("glass" or "emit" or "joint" or "paint" or "red") ); }
}
return new { faceTotal, counts, meshes = buckets.Count, texts, doorCount, objects = scene.GetAllObjects( true ).Count( g => g.Root == root ), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
