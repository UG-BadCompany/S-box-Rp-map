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

#line 1 "downtown.cs"
// Downtown corner of Foundry Street and Civic Avenue: three buildings, service alley, streetscape.
// Needs roads.cs data (.build/roads.json). Frames: a runs right along a facade seen from outside, d is outward, z is up.
const string S = "models/sbox/", MS = "materials/sbox/";
const string BRICK_A = "wall_brick_d", BRICK_B = "wall_brick_e", BRICK_C = "wall_brick_paint_02", BRICK_OLD = "wall_brick_b", STONE = MS + "wall/block_c.vmat", WALK = "conc_pol_pnt_01", PLAIN = "floor_painted_asphalt", TRIM = PLAIN, METAL = "metal_painted_c",
	PLASTER = MS + "wall/concrete_painted_a.vmat", GLASS = MS + "glass/glass_a.vmat", DARKGLASS = "glass_a", FROST = "glass_opaque_a", BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", CONCR = "concrete_pol_01",
	WOOD = MS + "trimsheets/wood/wood_trim_polished.vmat", BOARDS = "woodenflooringc", OLDBOARDS = "woodenflooringa", CHECK = MS + "floor/tile_b.vmat", WHITETILE = "floortilec", WALLTILE = MS + "wall/tile_a.vmat", CEIL = MS + "ceiling/ceiling_tiles_a.vmat",
	EMIT = MS + "fx/light_100.vmat", GRAVEL = "floor_gravel_a", DIRT = "floor_dirt_a", PANEL = MS + "wall/plaster_panelled_01.vmat", CORR = "corrugated_roof_a", TACTILE = "pavement_tactile_trim_a", WOODA = "wood_a", SMOOTH = MS + "ceiling/ceiling_plaster_01.vmat";
await Mats( BRICK_A, BRICK_B, BRICK_C, BRICK_OLD, STONE, WALK, PLAIN, METAL, PLASTER, GLASS, DARKGLASS, FROST, BITUMEN, ASPH, PAVER, CONCR, WOOD, BOARDS, OLDBOARDS, CHECK, WHITETILE, WALLTILE, CEIL, EMIT, GRAVEL, DIRT, PANEL, CORR, WOODA, SMOOTH, "roof_tile_a" );
await Models( $@"street_lamp_short oak_tree_3 street_bin star_bin street_cabinet_medium street_cabinet_small {S}street/street_cabinets/street_cabinet_large.vmdl {S}park/timber_park_bench/timber_park_bench.vmdl
{S}street/street_signs/sign_stop.vmdl {S}street/street_signs/sign_pole.vmdl metal_wheely_bin metalwheelybin02 metalwheelybin04 {S}street/wheelie_bin/wheelie_bin.vmdl {S}street/binbags/binbag_pile_a1.vmdl {S}street/binbags/binbag_pile_a2.vmdl bike_rack
aircon {S}industrial/aircon_unit_wall/aircon_unit_large_wall.vmdl {S}industrial/aircon_unit_wall/aircon_unit_medium_wall.vmdl aircon_unit_large_64x64_a electricalmeter electricalindustrialpanel1 junction_box_a satellite_dish2 {S}street/security_light/security_light.vmdl
{S}industrial/roof_vents/roof_vent_1.vmdl {S}industrial/roof_vents/roof_vent_2.vmdl {S}industrial/roof_vents/roof_vent_3.vmdl {S}industrial/roof_vents/roof_vent_4.vmdl {S}industrial/roof_vents/roof_vent_5.vmdl
{S}doors/doorframes/doorframe_single.vmdl {S}doors/doorframes/doorframe_metal_single.vmdl wooden_door_01b wooden_door_01c wooden_door_01d metal_door_01a metaldoor03a metaldoor04a {S}home/door_03/door_03.vmdl {S}doors/door_metal_b/door_metal_b.vmdl
{S}home/bentwood_chair/bentwood_chair.vmdl tablerounda coffeetablea {S}shop/cash_register/cash_register.vmdl {S}kitchen/kitchen_work_counter_04/kitchen_work_counter_04.vmdl {S}kitchen/kitchen_shelving/kitchen_shelving_01.vmdl fridge chestfreezer old_cooker microwave toaster pendant_light
{S}home/picture_frame_01/picture_frame_01.vmdl {S}home/picture_frame_02/picture_frame_02.vmdl {S}home/radiator/radiator.vmdl {S}home/umbrella_stand/umbrella_stand.vmdl {S}bathroom/toilet_a/toilet_a.vmdl {S}bathroom/sink/sink_01.vmdl {S}bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl
ceiling_aircon_a {S}industrial/fire_extinguisher/fire_extinguisher.vmdl consumerunit {S}home/upholstered_sofa/upholstered_sofa.vmdl {S}home/upholstered_armchair/upholstered_armchair.vmdl modern_shelving_wall_a1 {S}warehouse/cardboard_carton_01/cardboard_carton_01.vmdl {S}warehouse/cardboard_carton_02/cardboard_carton_02.vmdl
step_ladder_02 paint_can {S}warehouse/wooden_pallet/pallet.vmdl pavement_sewer_element_a trench_cover" );
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.2f; repeat[CHECK] = 2.6f; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[WALLTILE] = 2.4f;
var root = Root( "Downtown District" );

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
	B( "alu" ); var f = Fr( x, y, 0, -1 ); OB( f, PLAIN, -.62f, .62f, -.32f, .32f, z - .03f, z ); B( "emit" ); OB( f, EMIT, -.57f, .57f, -.27f, .27f, z - .034f, z - .028f ); if ( lamp ) { }
}
void Downpipe( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z0, float z1, string st = "pipe" )
{
	B( st ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .09f, z1 ), .05f ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .26f, z0 + .03f ), .05f ); for ( float z = z0 + 1.2f; z < z1; z += 2.4f ) { Tube( METAL, At( f, a, .09f, z ), At( f, a, .09f, z + .07f ), .062f ); OB( f, METAL, a - .08f, a + .08f, 0, .03f, z, z + .07f ); }
	OB( f, METAL, a - .17f, a + .17f, .0f, .24f, z1, z1 + .28f );
}
void Coping( Vector2[] path, float z, string st, string mat, float t = .35f, float over = .06f, bool closed = false ) { B( st ); Sweep( mat, new Vector2[] { new( -t - over, z ), new( over, z ), new( over, z + .09f ), new( -t / 2, z + .13f ), new( -t - over, z + .09f ), new( -t - over, z ) }, path, closed ); }
const float DH = 2.845f, HW = .711f;   // rough opening for the door kit

// ================= A: corner brick building, 4 storeys, x -320..-302, y -176.5..-156.5 =================
{
	bld = "A"; const float x0 = -320, x1 = -302, y0 = -176.5f, y1 = -156.5f, c = 2.6f, F = 43.15f, L2 = 47.55f, H = 3.35f, R = 57.6f, P = 58.55f, T = .35f, SH = 46.4f;
	var south = Fr( x0 + c, y0, 0, -1 ); var west = Fr( x0, y1, -1, 0 ); var ch = Fr( x0, y0 + c, -.70710678f, -.70710678f ); var north = Fr( x1, y1, 0, 1 ); var east = Fr( x1, y0, 1, 0 );
	float LS = x1 - x0 - c, LW = y1 - y0 - c, LC = c * MathF.Sqrt( 2 );
	var sw = new[] { 1.55f, 4.65f, 7.7f, 10.75f, 13.85f }; var ww = new[] { 1.7f, 4.55f, 7.4f, 10.25f, 13.1f, 15.85f }; const float W2 = .575f;
	var upS = new List<(float, float, float, float)>(); var upW = upS.ToList(); var upC = upS.ToList(); var upN = upS.ToList(); var nn = new[] { 2.6f, 7.4f, 11.6f, 15.6f };
	for ( int k = 0; k < 3; k++ ) { float z = L2 + k * H + .72f; foreach ( var a in sw ) upS.Add( (a - W2, a + W2, z, z + 1.95f) ); foreach ( var a in ww ) upW.Add( (a - W2, a + W2, z, z + 1.95f) ); upC.Add( (LC / 2 - .75f, LC / 2 + .75f, z, z + 1.95f) ); foreach ( var a in nn ) upN.Add( (a - .5f, a + .5f, z + .05f, z + 1.75f) ); }
	Wall( south, LS, 42.4f, R, T, BRICK_A, PLASTER, "base", "wall", upS.Append( (.55f, 8.05f, F, SH) ).Append( (9.45f, 14.95f, F, SH) ).ToArray() );
	Wall( west, LW, 42.4f, R, T, BRICK_A, PLASTER, "base", "wall", upW.Append( (9.5f, 16.85f, F, SH) ).Append( (1.4f, 2.6f, 44.85f, 46.2f) ).Append( (4.2f, 5.6f, 44.85f, 46.2f) ).ToArray() );
	Wall( ch, LC, 42.4f, R, T, BRICK_A, PLASTER, "base", "wall", upC.Append( (.55f, LC - .55f, F, SH) ).ToArray() );
	Wall( north, x1 - x0, 42.4f, R, T, BRICK_OLD, PLASTER, "soot", "wall", upN.Append( (3.3f - HW, 3.3f + HW, F, F + DH) ).Append( (9.6f - HW, 9.6f + HW, F, F + DH) ).Append( (12.4f, 13.8f, 44.85f, 46.2f) ).ToArray() );
	Wall( east, y1 - y0, 42.4f, R, T, BRICK_OLD, PLASTER, "soot", "wall" );
	foreach ( var (f, l, m, s) in new[] { (south, LS, BRICK_A, "base"), (west, LW, BRICK_A, "base"), (ch, LC, BRICK_A, "base"), (north, x1 - x0, BRICK_OLD, "soot"), (east, y1 - y0, BRICK_OLD, "soot") } ) Wall( f, l, R, P, T, m, BRICK_OLD, s, "soot" );
	foreach ( var (a0, a1, z, zt) in upS ) { Win( south, a0, a1, z, zt, "cream", DARKGLASS ); SillLintel( south, a0, a1, z, zt, "stone", TRIM, .27f, .12f, true ); }
	foreach ( var (a0, a1, z, zt) in upW ) { Win( west, a0, a1, z, zt, "cream", DARKGLASS ); SillLintel( west, a0, a1, z, zt, "stone", TRIM, .27f, .12f, true ); }
	foreach ( var (a0, a1, z, zt) in upC ) { Win( ch, a0, a1, z, zt, "cream", DARKGLASS, 2 ); SillLintel( ch, a0, a1, z, zt, "stone", TRIM, .27f, .12f, true ); }
	foreach ( var (a0, a1, z, zt) in upN ) { Win( north, a0, a1, z, zt, "cream", DARKGLASS ); SillLintel( north, a0, a1, z, zt, "greystone", TRIM, .2f ); }
	foreach ( var (f, a0, a1) in new[] { (west, 1.4f, 2.6f), (west, 4.2f, 5.6f), (north, 12.4f, 13.8f) } ) { Win( f, a0, a1, 44.85f, 46.2f, "cream", FROST, 1, false ); SillLintel( f, a0, a1, 44.85f, 46.2f, "stone", TRIM, .2f ); B( "darkpipe" ); for ( float a = a0 + .12f; a < a1; a += .14f ) Tube( METAL, At( f, a, -.06f, 44.85f ), At( f, a, -.06f, 46.2f ), .009f, -1, 6, false ); }
	// shopfronts
	Shop( ch, .55f, LC - .55f, F, SH, .55f, LC - .55f, 0, .55f, "green", PLAIN, "green", 46.95f, 100 );
	Screen( south, .55f, 8.05f, -.18f, F, SH, .55f, F + 2.5f, 4, "green", PLAIN, "green" ); Screen( west, 9.5f, 16.85f, -.18f, F, SH, .55f, F + 2.5f, 4, "green", PLAIN, "green" );
	Shop( south, 9.45f, 14.95f, F, SH, 11.3f, 13.1f, 1.15f, .55f, "oxide", PLAIN, "oxide", 46.95f, 100 );
	foreach ( var (f, a0, a1, d0, d1, st) in new[] { (south, .55f, 8.05f, -1f, -1f, "green"), (west, 9.5f, 16.85f, -1f, -1f, "green"), (south, 9.45f, 14.95f, 11.3f, 13.1f, "oxide") } )
	{	// raised panels on the stall risers
		B( st ); float pw = 1.25f; int n = (int)((a1 - a0) / 1.5f); for ( int i = 0; i < n; i++ ) { float m = a0 + (a1 - a0) * (i + .5f) / n; if ( m + pw / 2 > d0 && m - pw / 2 < d1 ) continue; OB( f, PLAIN, m - pw / 2, m + pw / 2, -.13f, -.105f, F + .1f, F + .46f ); }
	}
	foreach ( var (f, a0, a1, st) in new[] { (south, .2f, 8.4f, "green"), (south, 9.1f, 15.3f, "oxide"), (west, 9.15f, 17.2f, "green"), (ch, .2f, LC - .2f, "green") } )
	{
		B( st ); OB( f, PLAIN, a0, a1, 0, .12f, SH - .02f, 47.05f ); OB( f, PLAIN, a0, a1, .12f, .145f, SH + .03f, SH + .08f ); OB( f, PLAIN, a0, a1, .12f, .145f, 46.95f, 47.0f );
		OB( f, PLAIN, a0 - .03f, a1 + .03f, 0, .2f, 47.05f, 47.12f ); OB( f, PLAIN, a0 - .06f, a1 + .06f, 0, .28f, 47.12f, 47.2f );
		foreach ( float a in new[] { a0, a1 - .33f } ) { OB( f, PLAIN, a, a + .33f, 0, .1f, F - .05f, SH ); OB( f, PLAIN, a - .02f, a + .35f, 0, .14f, F - .05f, F + .32f ); OB( f, PLAIN, a - .02f, a + .35f, 0, .15f, SH - .16f, SH ); OB( f, PLAIN, a + .07f, a + .26f, .1f, .115f, F + .5f, SH - .32f ); }
	}
	var street = new Vector2[] { new( x0, y1 ), new( x0, y0 + c ), new( x0 + c, y0 ), new( x1, y0 ) };
	B( "stone" ); Sweep( TRIM, new Vector2[] { new( 0, 47.24f ), new( .06f, 47.27f ), new( .06f, 47.4f ), new( .15f, 47.47f ), new( .15f, 47.55f ), new( 0, 47.6f ) }, street );
	Sweep( TRIM, new Vector2[] { new( 0, 53.74f ), new( .05f, 53.77f ), new( .05f, 53.93f ), new( 0, 53.97f ) }, street );
	Sweep( TRIM, new Vector2[] { new( 0, 42.5f ), new( .05f, 42.5f ), new( .05f, F + .0f ), new( 0, F + .02f ) }, new Vector2[] { new( x0, y1 ), new( x0, y1 - 9.1f ) } );
	// main cornice: architrave, frieze with brackets, crown
	Sweep( TRIM, new Vector2[] { new( 0, 56.95f ), new( .07f, 56.95f ), new( .07f, 57.08f ), new( .04f, 57.1f ), new( .04f, 57.5f ), new( .1f, 57.55f ), new( .1f, 57.6f ), new( .5f, 57.62f ), new( .5f, 57.74f ), new( .55f, 57.77f ), new( .62f, 57.87f ), new( .66f, 57.98f ), new( .66f, 58.03f ), new( 0, 58.12f ) }, street );
	foreach ( var (f, l) in new[] { (south, LS), (west, LW), (ch, LC) } ) { int n = (int)(l / .62f); for ( int i = 0; i <= n; i++ ) { float a = .16f + (l - .32f) * i / n; OB( f, TRIM, a - .07f, a + .07f, .04f, .42f, 57.42f, 57.6f ); OB( f, TRIM, a - .055f, a + .055f, .04f, .22f, 57.18f, 57.42f ); } }
	Coping( street, P, "stone", TRIM ); Coping( new Vector2[] { new( x1, y1 ), new( x0, y1 ) }, P, "greystone", TRIM );
	// signs
	Text( "CORNER GROUNDS", At( south, 4.3f, .135f, 46.73f ), south.n, .3f, new Color( .93f, .82f, .55f ), "Georgia" ); Text( "COFFEE & BAKERY", At( west, 13.2f, .135f, 46.73f ), west.n, .28f, new Color( .93f, .82f, .55f ), "Georgia" ); Text( "Corner Grounds", At( ch, LC / 2, .135f, 46.73f ), ch.n, .22f, new Color( .93f, .82f, .55f ), "Georgia" );
	Text( "SHOP TO LET", At( south, 12.2f, .135f, 46.73f ), south.n, .3f, new Color( .92f, .88f, .78f ), "Georgia" ); Text( "HARLAN BLOCK  1908", At( ch, LC / 2, .09f, 53.85f ), ch.n, .1f, new Color( .2f, .17f, .13f ), "Georgia" );
	Board( south, 7.1f, -.115f, F + 2.0f, .62f, .4f, "menu", new Color( .95f, .9f, .78f ), ("OPEN", .07f, .13f), ("7 AM - 6 PM", -.1f, .055f) );
	// interior: cafe with kitchen and washroom, small vacant shop with a store
	const float C = 46.95f, xi0 = x0 + T, xi1 = x1 - T, yi0 = y0 + T, yi1 = y1 - T, px = -308.5f, ky = -164.1f, sy = -161f;
	B( "base" ); Quad( CHECK, V3( x0 + c + .1f, y0 + .1f, F ), V3( px, y0 + .1f, F ), V3( px, ky, F ), V3( x0 + c + .1f, ky, F ) ); Quad( CHECK, V3( x0 + .1f, y0 + c + .1f, F ), V3( x0 + c + .1f, y0 + .1f, F ), V3( x0 + c + .1f, ky, F ), V3( x0 + .1f, ky, F ) );
	Top( WHITETILE, x0 + .1f, px, ky, y1 - .02f, F ); Top( OLDBOARDS, px, x1 - .1f, y0 + .02f, y1 - .02f, F );
	B( "white" ); Under( SMOOTH, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, C ); B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, R );
	var party = Fr( px, yi0 - .05f, -1, 0 ); party = (V3( px - .1f, yi1 + .05f, 0 ), party.u, party.n); Wall( party, yi1 - yi0 + .1f, F - .1f, C, .2f, PLASTER, PLASTER, "sage", "wall" );
	var kit = Fr( xi0 - .05f, ky, 0, -1 ); Wall( kit, px - xi0, F - .1f, C, .2f, PLASTER, PLASTER, "sage", "wall", (-309.75f - xi0 + .05f - HW, -309.75f - xi0 + .05f + HW, F, F + DH) ); DoorAt( -309.75f, ky + .1f, F, 90, "metaldoor03a", S + "doors/doorframes/doorframe_metal_single.vmdl", 95 );
	var sto = Fr( px, sy, 0, -1 ); Wall( sto, xi1 - px + .05f, F - .1f, C, .2f, PLASTER, PLASTER, "wall", "wall", (4.6f - HW, 4.6f + HW, F, F + DH) ); DoorAt( px + 4.6f, sy + .1f, F, 90, "wooden_door_01d", S + "doors/doorframes/doorframe_single.vmdl", 95 );
	DoorAt( x1 - 3.3f, y1 - T / 2, F, 90, "metaldoor04a", S + "doors/doorframes/doorframe_metal_single.vmdl", 0, new Color( .35f, .42f, .4f ) ); DoorAt( x1 - 9.6f, y1 - T / 2, F, 90, "metaldoor04a", S + "doors/doorframes/doorframe_metal_single.vmdl", -100, new Color( .35f, .42f, .4f ) );
	// wainscot and trim in the cafe
	var iW = Fr( xi0, y0 + c, 1, 0 ); var iE = Fr( px - .1f, yi1, -1, 0 ); float ln = yi1 - yi0;
	B( "green" ); OB( iE, PLAIN, yi1 - ky, ln, 0, .025f, F, F + 1.05f ); OB( iE, PLAIN, yi1 - ky, ln, 0, .05f, F + 1.05f, F + 1.1f ); OB( iE, PLAIN, yi1 - ky, ln, 0, .04f, F, F + .16f ); for ( float a = yi1 - ky + .1f; a + .8f < ln; a += .92f ) OB( iE, PLAIN, a, a + .78f, .025f, .04f, F + .26f, F + .95f );
	OB( kit, PLAIN, .05f, 9.0f, 0, .025f, F, F + 1.05f ); OB( kit, PLAIN, .05f, 9.0f, 0, .05f, F + 1.05f, F + 1.1f );
	B( "white" ); foreach ( var (f, a0, a1) in new[] { (iE, yi1 - ky, ln), (kit, .05f, px - xi0) } ) { OB( f, PLAIN, a0, a1, 0, .07f, C - .1f, C ); OB( f, PLAIN, a0, a1, 0, .035f, C - .18f, C - .1f ); }
	// counter: panelled front, timber top, glazed pastry case, back bar and menu board
	var ct = Fr( -317.2f, -166.55f, 0, -1 ); B( "green" ); OB( ct, PLAIN, 0, 6.3f, -.62f, 0, F + .1f, F + 1.0f ); OB( ct, PLAIN, .04f, 6.26f, -.58f, -.05f, F, F + .1f ); for ( int i = 0; i < 6; i++ ) OB( ct, PLAIN, .1f + i * 1.04f, 1f + i * 1.04f, 0, .02f, F + .22f, F + .88f );
	OB( Fr( -317.2f, -165.93f, -1, 0 ), PLAIN, -1.9f, 0, -.55f, 0, F, F + 1.0f );
	B( "base" ); OB( ct, WOOD, -.04f, 6.34f, -.68f, .06f, F + 1.0f, F + 1.05f ); OB( Fr( -317.2f, -165.87f, -1, 0 ), WOOD, -1.75f, 0, -.6f, .04f, F + 1.0f, F + 1.05f );
	B( "alu" ); foreach ( float a in new[] { 1.2f, 2.95f } ) OB( ct, METAL, a, a + .03f, -.55f, -.05f, F + 1.05f, F + 1.5f ); OB( ct, METAL, 1.2f, 2.98f, -.55f, -.05f, F + 1.05f, F + 1.075f ); OB( ct, METAL, 1.2f, 2.98f, -.55f, -.05f, F + 1.5f, F + 1.52f ); B( "glass" ); OB( ct, GLASS, 1.23f, 2.95f, -.06f, -.055f, F + 1.075f, F + 1.5f ); OB( ct, GLASS, 1.23f, 2.95f, -.5f, -.05f, F + 1.28f, F + 1.286f );
	B( "tank" ); for ( int i = 0; i < 14; i++ ) { float a = 1.35f + (i % 7) * .23f, z = F + (i < 7 ? 1.075f : 1.288f); Lathe( WOODA, At( ct, a, -.28f, z ), 8, (.055f, 0), (.08f, .03f), (.075f, .06f), (.03f, .085f) ); }
	Put( S + "shop/cash_register/cash_register.vmdl", At( ct, 4.6f, -.32f, F + 1.05f ), 90, root );
	var bar = Fr( -317.6f, ky, 0, -1 ); B( "green" ); OB( bar, PLAIN, 0, 6.6f, .025f, .5f, F, F + .88f ); B( "base" ); OB( bar, WOOD, 0, 6.6f, .025f, .54f, F + .88f, F + .93f ); for ( int i = 0; i < 2; i++ ) OB( bar, WOOD, .3f, 2.6f, .02f, .3f, F + 1.55f + i * .45f, F + 1.59f + i * .45f );
	B( "white" ); for ( int i = 0; i < 26; i++ ) Lathe( PLAIN, At( bar, .42f + (i % 13) * .165f, .16f, F + (i < 13 ? 1.59f : 2.04f) ), 8, (.03f, 0), (.045f, .09f), (.04f, .092f) );
	B( "alu" ); OB( bar, METAL, 3.0f, 3.95f, .06f, .48f, F + .97f, F + 1.36f ); OB( bar, METAL, 3.02f, 3.93f, .48f, .56f, F + .97f, F + 1.03f ); OB( bar, METAL, 3.05f, 3.9f, .1f, .44f, F + 1.36f, F + 1.42f ); B( "pipe" ); foreach ( float a in new[] { 3.25f, 3.7f } ) { Tube( METAL, At( bar, a, .53f, F + 1.17f ), At( bar, a, .53f, F + 1.26f ), .04f ); Tube( METAL, At( bar, a, .55f, F + 1.18f ), At( bar, a, .72f, F + 1.16f ), .012f ); }
	Put( "microwave", At( bar, 5.9f, .28f, F + .93f ), -90, root ); Put( "toaster", At( bar, 5.2f, .25f, F + .93f ), -90, root );
	B( "menu" ); OB( bar, PLAIN, 2.9f, 6.5f, .02f, .06f, F + 1.75f, F + 2.95f ); B( "base" ); OB( bar, WOOD, 2.84f, 6.56f, .02f, .075f, F + 2.95f, F + 3.01f ); OB( bar, WOOD, 2.84f, 6.56f, .02f, .075f, F + 1.69f, F + 1.75f );
	foreach ( var (s, a, z, h) in new[] { ("DRIP COFFEE  2.50     ESPRESSO  3.00", 4.7f, 2.72f, .1f), ("CAPPUCCINO  4.25     TEA  2.25", 4.7f, 2.48f, .1f), ("EGG & CHEESE ROLL  5.75", 4.7f, 2.24f, .1f), ("PIE OF THE DAY  4.50", 4.7f, 2.0f, .1f) } ) Text( s, At( bar, a, .068f, F + z ), bar.n, h, new Color( .93f, .9f, .82f ), "Georgia", 500 );
	int tb = 0; foreach ( var (x, y) in new[] { (-318.3f, -170.9f), (-315.6f, -174.7f), (-312.8f, -174.6f), (-310.2f, -174.5f), (-313.6f, -170.6f), (-318.4f, -168.3f) } )
	{
		Put( "tablerounda", V3( x, y, F ), 0, root ); float t0 = 20 + 37 * tb++; int n = tb % 2 == 0 ? 3 : 2; for ( int i = 0; i < n; i++ ) { float t = t0 + 360f / n * i; var q = Rotation.FromYaw( t ).Forward; Put( S + "home/bentwood_chair/bentwood_chair.vmdl", V3( x, y, F ) + q * .68f, t + 180 + (i * 17 % 25) - 10, root ); }
		B( "white" ); Lathe( PLAIN, V3( x + .12f, y - .1f, F + .787f ), 10, (.07f, 0), (.075f, .012f) ); Lathe( PLAIN, V3( x + .12f, y - .1f, F + .799f ), 10, (.025f, 0), (.04f, .07f) );
	}
	Put( S + "home/upholstered_sofa/upholstered_sofa.vmdl", V3( -309.15f, -170.3f, F ), 180, root ); Put( "coffeetablea", V3( -310.4f, -170.3f, F ), 0, root ); Put( S + "home/upholstered_armchair/upholstered_armchair.vmdl", V3( -311.6f, -169.6f, F ), -20, root );
	Put( S + "home/picture_frame_01/picture_frame_01.vmdl", V3( px - .1f, -171.2f, F + 1.9f ), 180, root ); Put( S + "home/picture_frame_02/picture_frame_02.vmdl", V3( px - .1f, -169.9f, F + 1.8f ), 180, root ); Put( S + "home/picture_frame_01/picture_frame_01.vmdl", V3( px - .1f, -174.1f, F + 1.9f ), 180, root );
	Put( S + "home/umbrella_stand/umbrella_stand.vmdl", V3( -316.4f, -175.6f, F ), 0, root ); Put( S + "home/radiator/radiator.vmdl", V3( px - .13f, -172.7f, F ), 180, root );
	foreach ( var (x, y, l) in new[] { (-316f, -166.9f, true), (-314.1f, -166.9f, false), (-312.2f, -166.9f, true), (-317.4f, -170.6f, true), (-314.2f, -172.6f, false), (-311.2f, -172.6f, true), (-315.4f, -174.6f, true) } )
	{
		float zp = F + 2.55f; Put( "pendant_light", V3( x, y, zp ), 0, root, 1.25f, null, false ); B( "cord" ); Tube( METAL, V3( x, y, zp ), V3( x, y, C ), .006f, -1, 6, false ); Lathe( METAL, V3( x, y, C - .03f ), 10, (.05f, 0), (.06f, .03f) ); B( "emit" ); Lathe( EMIT, V3( x, y, zp - .33f ), 8, (.02f, 0), (.05f, .04f), (.03f, .09f) ); if ( l ) { }
	}
	// kitchen and washroom
	Put( S + "kitchen/kitchen_work_counter_04/kitchen_work_counter_04.vmdl", V3( -314.2f, -160.6f, F + .02f ), 0, root, .8f ); Put( S + "kitchen/kitchen_shelving/kitchen_shelving_01.vmdl", V3( -319.2f, -161.6f, F ), 0, root ); Put( "fridge", V3( -309.05f, -160.4f, F ), 180, root ); Put( "chestfreezer", V3( -309.1f, -158.4f, F ), 180, root ); Put( "old_cooker", V3( -314.4f, ky + .62f, F ), 90, root ); Put( "old_cooker", V3( -313.6f, ky + .62f, F ), 90, root );
	B( "alu" ); var hood = Fr( -315f, ky + .2f, 0, 1 ); OB( hood, METAL, -2f, 0, 0, .95f, F + 2.0f, F + 2.3f ); OB( hood, METAL, -1.4f, -.6f, 0, .5f, F + 2.3f, C );
	var wc = Fr( -317f, y1 - T, -1, 0 ); Wall( (V3( -317.2f, y1 - T, 0 ), wc.u, wc.n), 2.8f, F - .1f, C, .2f, PLASTER, PLASTER, "wall", "wall", (1.4f - HW, 1.4f + HW, F, F + DH) ); Wall( Fr( xi0 - .05f, y1 - T - 2.8f, 0, -1 ), 2.65f, F - .1f, C, .2f, PLASTER, PLASTER, "wall", "wall" );
	DoorAt( -317.1f, y1 - T - 1.4f, F, 180, "wooden_door_01b", S + "doors/doorframes/doorframe_single.vmdl", 95 ); Put( S + "bathroom/toilet_a/toilet_a.vmdl", V3( -318.9f, -157.4f, F ), -90, root ); Put( S + "bathroom/sink/sink_01.vmdl", V3( xi0, -158.7f, F ), 0, root ); Troffer( -318.4f, -158.3f, C, true, 4, 1 );
	Troffer( -311.6f, -160.6f, C, true ); Troffer( -315.6f, -162f, C, true );
	// vacant shop A2
	Skirt( Fr( px, sy, 0, -1 ), 0, 3.85f, F ); Skirt( Fr( xi1, yi0, -1, 0 ), sy - yi1, 0, F ); Skirt( Fr( px + .1f, yi0, 1, 0 ), 0, sy - yi0, F ); Troffer( -305.4f, -171.5f, C, true ); Troffer( -305.4f, -166f, C, true ); Troffer( -305.4f, -159f, C, true, 5, 1 );
	Put( "step_ladder_02", V3( -307.4f, -162.6f, F ), 60, root ); Put( "paint_can", V3( -306.7f, -161.7f, F ), 10, root ); Put( "consumerunit", V3( px + .1f, -158.4f, F + 1.8f ), 0, root );
	// rear: fire escape, pipes, plant
	B( "black" ); float fx0 = 5.3f, fx1 = 9.7f;
	for ( int k = 0; k < 3; k++ )
	{
		float z = L2 + k * H + .55f; OB( north, METAL, fx0, fx1, .02f, .08f, z - .16f, z ); OB( north, METAL, fx0, fx1, 1.19f, 1.25f, z - .16f, z );
		bool hole = k > 0; for ( float d = .1f; d < 1.18f; d += .055f ) OB( north, METAL, hole && d > .5f ? fx0 + 3.1f : fx0, fx1, d, d + .008f, z - .035f, z ); for ( float a = fx0; a < fx1 + .01f; a += 1.1f ) { OB( north, METAL, a - .025f, a + .025f, .02f, 1.25f, z - .1f, z - .04f ); Bar( METAL, At( north, a, .02f, z - .95f ), At( north, a, 1.2f, z - .1f ), .035f, .035f ); }
		Rail( At( north, fx0, 1.22f, z ), At( north, fx1, 1.22f, z ), 1.05f, .14f, true ); Rail( At( north, fx0, .05f, z ), At( north, fx0, 1.22f, z ), 1.05f, .14f, true ); Rail( At( north, fx1, .05f, z ), At( north, fx1, 1.22f, z ), 1.05f, .14f, true );
		if ( k < 2 )
		{	// open-tread stair up to the next platform
			var a = At( north, fx1 - 1.1f, .85f, z ); var b = At( north, fx0 + .2f, .85f, z + H ); a = At( north, fx0 + .15f, .85f, z ); b = At( north, fx0 + 3.05f, .85f, z + H ); foreach ( float d in new[] { -.3f, .3f } ) { Bar( METAL, a + north.n * d, b + north.n * d, .012f, .17f ); Bar( METAL, a + north.n * d + Vector3.Up * .9f, b + north.n * d + Vector3.Up * .9f, .03f, .03f ); for ( int i = 0; i <= 4; i++ ) { var p = Vector3.Lerp( a, b, i / 4f ) + north.n * d; Bar( METAL, p, p + Vector3.Up * .9f, .02f, .02f ); } }
			for ( int i = 1; i < 16; i++ ) { var p = Vector3.Lerp( a, b, i / 16f ); var q = (V3( p.x, p.y, 0 ), north.u, north.n); OB( q, METAL, -.1f, .1f, -.29f, .29f, p.z - .02f, p.z ); }
		}
	}
	foreach ( float s in new[] { -.21f, .21f } ) { Bar( METAL, At( north, fx1 - .55f + s, 1.3f, 45.65f ), At( north, fx1 - .55f + s, 1.3f, L2 + 1.6f ), .035f, .012f ); Bar( METAL, At( north, fx1 - .55f + s, .1f, L2 + 2 * H + .55f ), At( north, fx1 - .55f + s, .1f, P + .9f ), .035f, .012f ); }
	for ( float z = 45.75f; z < L2 + 1.5f; z += .3f ) OB( north, METAL, fx1 - .76f, fx1 - .34f, 1.29f, 1.31f, z, z + .02f ); for ( float z = L2 + 2 * H + .85f; z < P + .8f; z += .3f ) OB( north, METAL, fx1 - .76f, fx1 - .34f, .09f, .11f, z, z + .02f );
	Downpipe( north, .7f, 43.1f, 57.1f ); Downpipe( north, 17.4f, 43.1f, 57.1f ); Downpipe( west, .35f, 43.1f, 56.4f, "darkpipe" );
	for ( int i = 0; i < 4; i++ ) { Put( "electricalmeter", At( north, 5.0f + i * .32f, .02f, 44.75f ), 90, root, 1.15f ); B( "pipe" ); Tube( METAL, At( north, 5.0f + i * .32f, .05f, 44.9f ), At( north, 5.0f + i * .32f, .05f, 45.4f ), .016f, -1, 6 ); }
	OB( north, METAL, 4.85f, 6.2f, 0, .1f, 45.4f, 45.52f ); Tube( METAL, At( north, 6.05f, .05f, 45.52f ), At( north, 6.05f, .05f, 47.6f ), .028f, -1, 8 ); Tube( METAL, At( north, 6.05f, .05f, 43.05f ), At( north, 6.05f, .05f, 45.4f ), .028f, -1, 8 ); Put( "junction_box_a", At( north, 8.2f, 0, 45.2f ), 0, root, 1, Rotation.LookAt( Vector3.Up, north.n ) );
	Put( S + "industrial/aircon_unit_wall/aircon_unit_medium_wall.vmdl", At( north, 13.1f, -.02f, 46.75f ), 0, root ); Put( S + "street/security_light/security_light.vmdl", At( north, 11.1f, 0, 46.4f ), 0, root ); { }
	B( "pipe" ); Tube( METAL, At( north, 14.6f, .16f, 46.6f ), At( north, 14.6f, .16f, P + .9f ), .13f, -1, 12 ); Tube( METAL, At( north, 14.6f, -.1f, 46.6f ), At( north, 14.6f, .16f, 46.6f ), .13f, -1, 12 ); Lathe( METAL, At( north, 14.6f, .16f, P + .9f ), 12, (.13f, 0), (.2f, .12f), (.2f, .2f), (.05f, .34f) );
	// roof: bulkhead, plant, upstand
	var bh = new[] { (Fr( -309f, -164.6f, 0, -1 ), 3.4f), (Fr( -305.6f, -164.6f, 1, 0 ), 3.6f), (Fr( -305.6f, -161f, 0, 1 ), 3.4f), (Fr( -309f, -161f, -1, 0 ), 3.6f) }; int bi = 0;
	foreach ( var (f, l) in bh ) Wall( f, l, R, R + 2.95f, .2f, BRICK_OLD, null, "soot", "soot", bi++ == 0 ? new[] { (1.7f - HW, 1.7f + HW, R + .02f, R + .02f + DH) } : Array.Empty<(float, float, float, float)>() ); DoorAt( -307.3f, -164.45f, R + .02f, 90, S + "doors/door_metal_b/door_metal_b.vmdl", S + "doors/doorframes/doorframe_metal_single.vmdl", 0 );
	B( "base" ); Top( BITUMEN, -309.1f, -305.5f, -164.7f, -160.9f, R + 2.98f ); Coping( new Vector2[] { new( -309f, -164.6f ), new( -305.6f, -164.6f ), new( -305.6f, -161f ), new( -309f, -161f ) }, R + 2.9f, "pipe", METAL, .2f, .08f, true );
	Put( "aircon_unit_large_64x64_a", V3( -314.5f, -162.5f, R ), 0, root ); Put( "aircon", V3( -311.4f, -160.2f, R + .2f ), 180, root ); foreach ( var (id, x, y) in new[] { (1, -316.8f, -167.5f), (2, -310.6f, -170f), (4, -305f, -170.5f), (5, -317.6f, -159f), (3, -312.8f, -172.5f) } ) Put( S + $"industrial/roof_vents/roof_vent_{id}.vmdl", V3( x, y, R ), 0, root ); Put( "satellite_dish2", V3( -303.2f, -162f, R + 1 ), 200, root );
	B( "conc" ); foreach ( var y in new[] { -160.35f, -160.05f } ) OB( Fr( -311.8f, y, 0, -1 ), TRIM, 0, .8f, -.05f, .05f, R, R + .2f );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= B: Meridian Trust, limestone, 5 storeys, x -302..-292, y -175.6..-157.5 =================
{
	bld = "B"; const float x0 = -302, x1 = -292, y0 = -175.6f, y1 = -157.5f, F = 43.15f, L2 = 47.75f, H = 3.4f, R = 61.35f, P = 62.35f, T = .4f;
	var south = Fr( x0, y0, 0, -1 ); var east = Fr( x1, y0, 1, 0 ); var north = Fr( x1, y1, 0, 1 ); var west = Fr( x0, y1, -1, 0 ); var bays = new[] { (.95f, 3.05f), (3.95f, 6.05f), (6.95f, 9.05f) };
	var ops = new List<(float, float, float, float)>(); for ( int k = 0; k < 4; k++ ) foreach ( var (a, b) in bays ) ops.Add( (a, b, L2 + k * H + .7f, L2 + k * H + 2.85f) );
	Wall( south, 10, 42.4f, R, T, STONE, PLASTER, "lime", "wall", ops.Append( (.95f, 3.35f, F + .7f, 46.55f) ).Append( (4.22f, 5.78f, F, 46.55f) ).Append( (6.65f, 9.05f, F + .7f, 46.55f) ).ToArray() ); Wall( south, 10, R, P, T, STONE, BRICK_B, "lime", "soot" );
	var nops = new List<(float, float, float, float)>(); for ( int k = 0; k < 4; k++ ) foreach ( var a in new[] { 2.2f, 5f, 7.8f } ) nops.Add( (a - .55f, a + .55f, L2 + k * H + .75f, L2 + k * H + 2.6f) );
	Wall( north, 10, 42.4f, R, T, BRICK_B, null, "base", "base", nops.Append( (5 - HW, 5 + HW, F, F + DH) ).ToArray() ); Wall( north, 10, R, P, T, BRICK_B, BRICK_B, "base", "soot" ); foreach ( var f in new[] { east, west } ) { Wall( f, y1 - y0, 42.4f, R, T, BRICK_B, null, "base", "base" ); Wall( f, y1 - y0, R, P, T, BRICK_B, BRICK_B, "base", "soot" ); }
	int kk = 0; foreach ( var (a0, a1, z, zt) in ops )
	{
		int lv = kk++ / 3; Win( south, a0, a1, z, zt, "bronze", DARKGLASS, 2, true, .24f ); B( "lime" ); OB( south, PLASTER, a0 - .05f, a1 + .05f, -.24f, .07f, z - .1f, z ); OB( south, PLASTER, a0, a1, -.02f, .025f, z - .62f, z - .16f ); OB( south, PLASTER, a0 + .14f, a1 - .14f, .025f, .05f, z - .54f, z - .24f );
		if ( lv < 3 ) OB( south, PLASTER, a0, a1, -.02f, .045f, zt, zt + .16f );
		else
		{	// arched heads on the top floor
			float c = (a0 + a1) / 2, r = (a1 - a0) / 2, rise = .55f; float Z( float t ) => zt - rise + rise * MathF.Sin( t ); float A( float t ) => c - r * MathF.Cos( t );
			for ( int i = 0; i < 12; i++ ) { float t0 = MathF.PI * i / 12, t1 = MathF.PI * (i + 1) / 12, q0 = 1.13f; FQ( south, PLASTER, V3( A( t0 ), 0, Z( t0 ) ), V3( A( t1 ), 0, Z( t1 ) ), V3( A( t1 ), 0, zt ), V3( A( t0 ), 0, zt ) ); FQ( south, PLASTER, V3( A( t0 ), -.3f, Z( t0 ) ), V3( A( t1 ), -.3f, Z( t1 ) ), V3( A( t1 ), 0, Z( t1 ) ), V3( A( t0 ), 0, Z( t0 ) ) );
				Vector3 O( float t, float s, float d ) => V3( c - r * s * MathF.Cos( t ), d, zt - rise + (rise + r * (s - 1)) * MathF.Sin( t ) ); FQ( south, PLASTER, O( t0, 1, .05f ), O( t1, 1, .05f ), O( t1, q0, .05f ), O( t0, q0, .05f ) ); FQ( south, PLASTER, O( t0, q0, .05f ), O( t1, q0, .05f ), O( t1, q0, 0 ), O( t0, q0, 0 ) ); FQ( south, PLASTER, O( t0, 1, 0 ), O( t1, 1, 0 ), O( t1, 1, .05f ), O( t0, 1, .05f ) ); }
			OB( south, PLASTER, c - .13f, c + .13f, 0, .11f, zt - .08f, zt + .3f );
		}
	}
	// giant pilasters, base, belt courses, cornice, parapet
	B( "lime" ); foreach ( var (a, b) in new[] { (.12f, .72f), (3.22f, 3.78f), (6.22f, 6.78f), (9.28f, 9.88f) } ) { OB( south, STONE, a, b, 0, .14f, L2 + .25f, R - 1.0f ); OB( south, PLASTER, a - .05f, b + .05f, 0, .2f, L2, L2 + .25f ); OB( south, PLASTER, a - .04f, b + .04f, 0, .19f, R - 1.0f, R - .9f ); OB( south, PLASTER, a - .07f, b + .07f, 0, .24f, R - .9f, R - .68f ); }
	var line = new Vector2[] { new( x0, y0 ), new( x1, y0 ) }; Sweep( PLASTER, new Vector2[] { new( 0, 47.3f ), new( .1f, 47.34f ), new( .1f, 47.5f ), new( .24f, 47.6f ), new( .24f, 47.72f ), new( 0, 47.78f ) }, line );
	Sweep( PLASTER, new Vector2[] { new( 0, R - .68f ), new( .22f, R - .68f ), new( .22f, R - .3f ), new( .3f, R - .24f ), new( .3f, R - .12f ), new( .66f, R - .08f ), new( .66f, R + .08f ), new( .74f, R + .2f ), new( .78f, R + .3f ), new( 0, R + .4f ) }, line ); for ( float a = .1f; a < 9.9f; a += .3f ) OB( south, PLASTER, a, a + .16f, .28f, .42f, R - .24f, R - .1f );
	Sweep( PLASTER, new Vector2[] { new( 0, 42.5f ), new( .1f, 42.5f ), new( .1f, F + .42f ), new( 0, F + .5f ) }, new Vector2[] { new( x0, y0 ), new( x0 + 4.05f, y0 ) } ); Sweep( PLASTER, new Vector2[] { new( 0, 42.5f ), new( .1f, 42.5f ), new( .1f, F + .42f ), new( 0, F + .5f ) }, new Vector2[] { new( x0 + 5.95f, y0 ), new( x1, y0 ) } );
	OB( south, PLASTER, 3.0f, 7.0f, 0, .1f, R + .42f, P + .55f ); OB( south, PLASTER, 2.9f, 7.1f, -.45f, .18f, P + .55f, P + .7f ); OB( south, STONE, 3.0f, 7.0f, -T, 0, P, P + .55f );
	Coping( line, P, "lime", PLASTER, T ); Coping( new Vector2[] { new( x1, y0 ), new( x1, y1 ), new( x0, y1 ), new( x0, y0 ) }, P, "greystone", TRIM, T );
	// entrance surround, display windows, lanterns
	B( "lime" ); foreach ( var (a, b) in new[] { (3.72f, 4.22f), (5.78f, 6.28f) } ) { OB( south, PLASTER, a, b, 0, .2f, F - .3f, 46.6f ); OB( south, PLASTER, a - .05f, b + .05f, 0, .26f, F - .3f, F + .4f ); OB( south, PLASTER, a - .05f, b + .05f, 0, .28f, 46.6f, 46.75f ); }
	OB( south, PLASTER, 3.7f, 6.3f, 0, .22f, 46.75f, 47.12f ); OB( south, PLASTER, 3.6f, 6.4f, 0, .42f, 47.12f, 47.26f ); OB( south, CONCR, 4.22f, 5.78f, -.4f, .05f, F - .2f, F + .005f );
	Text( "MERIDIAN TRUST", At( south, 5, .235f, 46.93f ), south.n, .15f, new Color( .16f, .13f, .1f ), "Georgia" ); Text( "1924", At( south, 5, .115f, P + .1f ), south.n, .32f, new Color( .3f, .26f, .2f ), "Georgia" );
	foreach ( var (a0, a1) in new[] { (.95f, 3.35f), (6.65f, 9.05f) } ) { Win( south, a0, a1, F + .7f, 46.55f, "bronze", GLASS, 2, false, .22f ); B( "lime" ); OB( south, PLASTER, a0 - .08f, a1 + .08f, -.22f, .1f, F + .58f, F + .7f ); B( "bronze" ); OB( south, PLAIN, a0, a1, -.32f, -.2f, F + 2.45f, F + 2.52f ); }
	B( "bronze" ); OB( south, PLAIN, 4.22f, 5.78f, -.32f, -.2f, F + 2.76f, F + 2.86f ); B( "glass" ); OB( south, GLASS, 4.22f, 5.78f, -.27f, -.264f, F + 2.86f, 46.55f );
	foreach ( int s in new[] { -1, 1 } ) { var g = Put( S + "home/door_03/door_03.vmdl", At( south, 5 + s * .765f, -.26f, F + .01f ), 0, doors, 1, Rotation.FromYaw( s > 0 ? -90 : 90 ) ); B( "darkpipe" ); Lathe( METAL, At( south, 5 + s * 1.03f, .36f, 45.6f ), 10, (.02f, 0), (.09f, .06f), (.11f, .42f), (.13f, .45f), (.03f, .58f) ); OB( south, METAL, 5 + s * 1.03f - .03f, 5 + s * 1.03f + .03f, .2f, .3f, 45.75f, 45.85f ); }
	// lobby behind the glass, so no window looks into a void
	const float yb = y0 + 3.4f; B( "base" ); Top( WHITETILE, x0 + .1f, x1 - .1f, y0 + .02f, yb, F ); B( "white" ); Under( PLASTER, x0 + .1f, x1 - .1f, y0 + .1f, yb, 46.9f ); B( "wall" ); FQ( Fr( x0, yb, 0, -1 ), PANEL, V3( .1f, 0, F ), V3( 9.9f, 0, F ), V3( 9.9f, 0, F + 3.75f ), V3( .1f, 0, F + 3.75f ) );
	FQ( Fr( x0 + T, y0, 1, 0 ), PLASTER, V3( 0, 0, F ), V3( 3.4f, 0, F ), V3( 3.4f, 0, 46.9f ), V3( 0, 0, 46.9f ) ); FQ( Fr( x1 - T, yb, -1, 0 ), PLASTER, V3( 0, 0, F ), V3( 3.4f, 0, F ), V3( 3.4f, 0, 46.9f ), V3( 0, 0, 46.9f ) );
	Put( S + "home/upholstered_armchair/upholstered_armchair.vmdl", V3( -300.4f, -173.2f, F ), -60, root ); Put( S + "home/upholstered_armchair/upholstered_armchair.vmdl", V3( -293.6f, -173.2f, F ), -120, root ); Troffer( -299.6f, -173.8f, 46.9f, false ); Troffer( -294.4f, -173.8f, 46.9f, false ); { }
	// party wall sign, rear and roof
	Text( "IRONVALE DRY GOODS", At( east, 9.4f, .02f, 59.8f ), east.n, .95f, new Color( .88f, .84f, .74f, .62f ), "Georgia" ); Text( "HARDWARE  ·  LINENS  ·  BOOTS", At( east, 9.4f, .02f, 58.3f ), east.n, .45f, new Color( .88f, .84f, .74f, .5f ), "Georgia" );
	foreach ( var (a0, a1, z, zt) in nops ) { Win( north, a0, a1, z, zt, "bronze", DARKGLASS ); SillLintel( north, a0, a1, z, zt, "greystone", TRIM, .2f ); }
	DoorAt( x0 + 5, y1 - .2f, F, 90, "metal_door_01a", S + "doors/doorframes/doorframe_metal_single.vmdl", 0, new Color( .3f, .22f, .2f ) ); Downpipe( north, .4f, 43.1f, 60.7f ); Put( S + "industrial/aircon_unit_wall/aircon_unit_large_wall.vmdl", At( north, 8.3f, -.02f, 44.4f ), 0, root ); Put( S + "industrial/aircon_unit_wall/aircon_unit_medium_wall.vmdl", At( north, 8.3f, -.02f, 46.6f ), 0, root ); Put( "electricalindustrialpanel1", At( north, 2.4f, 0, 44.5f ), 90, root );
	B( "pipe" ); foreach ( float a in new[] { 2.5f, 2.65f, 2.8f } ) Tube( METAL, At( north, a - .35f, .06f, 44.85f ), At( north, a - .35f, .06f, 48.2f ), .022f, -1, 8 ); Tube( METAL, At( north, 8.8f, .1f, 45.9f ), At( north, 8.8f, .1f, P + .1f ), .03f, -1, 8 );
	B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, R );
	// timber water tank on a steel stand
	var tk = V3( -297, -162.3f, R ); B( "black" ); foreach ( int sx in new[] { -1, 1 } ) foreach ( int sy2 in new[] { -1, 1 } ) { Bar( METAL, tk + V3( sx * 1.05f, sy2 * 1.05f, 0 ), tk + V3( sx * 1.05f, sy2 * 1.05f, 2.3f ), .12f, .12f ); Bar( METAL, tk + V3( sx * 1.05f, -sy2 * 1.05f, .15f ), tk + V3( sx * 1.05f, sy2 * 1.05f, 2.1f ), .03f, .03f ); Bar( METAL, tk + V3( -sy2 * 1.05f, sx * 1.05f, .15f ), tk + V3( sy2 * 1.05f, sx * 1.05f, 2.1f ), .03f, .03f ); }
	for ( float a = -1.5f; a < 1.6f; a += .5f ) Bar( METAL, tk + V3( a, -1.65f, 2.36f ), tk + V3( a, 1.65f, 2.36f ), .08f, .14f ); foreach ( int s in new[] { -1, 1 } ) Bar( METAL, tk + V3( -1.6f, s * 1.05f, 2.22f ), tk + V3( 1.6f, s * 1.05f, 2.22f ), .1f, .16f );
	B( "tank" ); for ( int i = 0; i < 36; i++ ) { float t = i * 10 * MathF.PI / 180, t2 = (i + .94f) * 10 * MathF.PI / 180; Vector3 Q( float th, float z ) => tk + V3( 1.6f * MathF.Cos( th ), 1.6f * MathF.Sin( th ), z ); Face( BOARDS, new[] { Q( t, 2.44f ), Q( t2, 2.44f ), Q( t2, 5.5f ), Q( t, 5.5f ) }, new Vector2[] { new( 0, i * .1f ), new( 0, i * .1f + .08f ), new( .95f, i * .1f + .08f ), new( .95f, i * .1f ) } ); }
	B( "black" ); Tube( METAL, tk + V3( 0, 0, 2.44f ), tk + V3( 0, 0, 5.5f ), 1.585f, -1, 36, true ); for ( int i = 0; i < 8; i++ ) { float z = 2.55f + i * i * .02f + i * .27f; Tube( METAL, tk + V3( 0, 0, z ), tk + V3( 0, 0, z + .03f ), 1.612f, -1, 36, true ); } B( "pipe" ); Tube( METAL, tk + V3( 0, 0, 5.5f ), tk + V3( 0, 0, 6.5f ), 1.85f, .02f, 24, true );
	B( "pipe" ); Tube( METAL, tk + V3( 0, 0, 0 ), tk + V3( 0, 0, 2.4f ), .07f ); Put( "aircon_unit_large_64x64_a", V3( -299.4f, -170.6f, R ), 90, root ); Put( S + "industrial/roof_vents/roof_vent_1.vmdl", V3( -294.2f, -168.4f, R ), 0, root ); Put( S + "industrial/roof_vents/roof_vent_2.vmdl", V3( -293.6f, -172, R ), 0, root );
	B( "alu" ); OB( Fr( -295.6f, -170.4f, 0, -1 ), METAL, 0, 1.1f, -.5f, .5f, R, R + .4f ); OB( Fr( -295.6f, -170.4f, 0, -1 ), METAL, -.04f, 1.14f, -.54f, .54f, R + .4f, R + .46f );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= C: mid-century commercial building, 3 storeys, x -292..-270, y -174..-154 =================
{
	bld = "C"; const float x0 = -292, x1 = -270, y0 = -174, y1 = -154, F = 43.04f, L2 = 47.24f, L3 = 50.54f, R = 53.84f, P = 54.7f, T = .3f, ys = -169.5f, yn = -164.9f, cx = -288.2f, xi0 = x0 + T, xi1 = x1 - T, yi0 = y0 + T, yi1 = y1 - T;
	var south = Fr( x0, y0, 0, -1 ); var east = Fr( x1, y0, 1, 0 ); var north = Fr( x1, y1, 0, 1 ); var west = Fr( x0, y1, -1, 0 );
	var so = new List<(float, float, float, float)> { (.85f, 3.05f, F, 46.2f), (4.6f, 21.4f, F, 46.2f), (1.1f, 2.8f, 47.9f, 53.0f), (4.9f, 21.1f, L2 + .95f, L2 + 2.5f), (4.9f, 21.1f, L3 + .95f, L3 + 2.5f) };
	Wall( south, 22, 42.3f, R, T, BRICK_C, SMOOTH, "buff", "cwall", so.ToArray() );
	var no = new List<(float, float, float, float)>(); foreach ( float l in new[] { L2, L3 } ) foreach ( float a in new[] { 2.5f, 6.5f, 10.5f, 14.5f, 20f } ) no.Add( (a - .8f, a + .8f, l + .95f, l + 2.5f) ); int nUp = no.Count; no.Add( (3f, 6f, F, F + 3f) ); no.Add( (12.6f - HW, 12.6f + HW, F, F + DH) );
	Wall( north, 22, 42.3f, R, T, BRICK_C, SMOOTH, "buffrear", "cwall", no.ToArray() );
	var eo = new List<(float, float, float, float)>(); foreach ( float l in new[] { L2, L3 } ) foreach ( float a in new[] { 3f, 8f, 13f, 17.5f } ) eo.Add( (a - .8f, a + .8f, l + .95f, l + 2.5f) ); foreach ( float a in new[] { 14f, 17.5f } ) eo.Add( (a - .8f, a + .8f, F + 1.9f, F + 3.1f) ); Wall( east, 20, 42.3f, R, T, BRICK_C, SMOOTH, "buff", "cwall", eo.ToArray() ); Wall( west, 20, 42.3f, R, T, BRICK_C, SMOOTH, "buffrear", "cwall" );
	foreach ( var (f, l, st) in new[] { (south, 22f, "buff"), (east, 20f, "buff"), (north, 22f, "buffrear"), (west, 20f, "buffrear") } ) Wall( f, l, R, P, T, BRICK_C, BRICK_C, st, "buffrear" );
	foreach ( var (f, list) in new[] { (north, no.Take( nUp ).ToList()), (east, eo) } ) foreach ( var (a0, a1, z, zt) in list ) { Win( f, a0, a1, z, zt, "alu", GLASS, 2, false, .1f ); B( "alu" ); OB( f, PLAIN, a0, a1, -.2f, -.09f, z + .5f, z + .55f ); SillLintel( f, a0, a1, z, zt, "conc", TRIM, .18f, .08f ); }
	B( "black" ); OB( east, METAL, 3.9f, 11.1f, 0, .06f, 43.95f, 46.65f ); B( "cream" ); OB( east, PLAIN, 4f, 11f, .06f, .075f, 44.05f, 46.55f ); Text( "HARLAN FLATS", At( east, 7.5f, .085f, 45.85f ), east.n, .52f, new Color( .16f, .22f, .17f ), "Georgia" ); Text( "FARM & FEED SUPPLY", At( east, 7.5f, .085f, 45.13f ), east.n, .3f, new Color( .5f, .1f, .06f ), "Georgia" ); Text( "WEST THROUGH THE TUNNEL", At( east, 7.5f, .085f, 44.55f ), east.n, .17f, new Color( .16f, .22f, .17f ), "Georgia" );
	// ribbon windows inside projecting concrete frames
	foreach ( float l in new[] { L2, L3 } )
	{
		float z = l + .95f, zt = l + 2.5f; Win( south, 4.9f, 21.1f, z, zt, "alu", GLASS, 12, false, .08f ); B( "alu" ); OB( south, PLAIN, 4.95f, 21.05f, -.17f, -.07f, z + .48f, z + .53f );
		B( "conc" ); OB( south, TRIM, 4.72f, 21.28f, -.05f, .28f, zt, zt + .14f ); OB( south, TRIM, 4.72f, 21.28f, -.05f, .28f, z - .14f, z ); OB( south, TRIM, 4.72f, 4.9f, -.05f, .28f, z, zt ); OB( south, TRIM, 21.1f, 21.28f, -.05f, .28f, z, zt );
	}
	// stair bay: stone-clad pier with one tall window
	B( "greystone" ); foreach ( var (a0, a1, z0, z1) in new[] { (0f, .85f, F - .4f, 53.0f), (3.05f, 3.9f, F - .4f, 53.0f), (.85f, 1.1f, 47.9f, 53f), (2.8f, 3.05f, 47.9f, 53f), (0f, 3.9f, 53f, P), (.85f, 3.05f, 46.2f, 47.9f) } ) OB( south, STONE, a0, a1, 0, .12f, z0, z1 );
	B( "alu" ); OB( south, PLAIN, 1.1f, 2.8f, -.18f, -.06f, 47.9f, 48f ); OB( south, PLAIN, 1.1f, 2.8f, -.18f, -.06f, 52.9f, 53f ); foreach ( float a in new[] { 1.1f, 1.92f, 2.72f } ) OB( south, PLAIN, a, a + .08f, -.18f, -.04f, 48f, 52.9f ); for ( float z = 48.9f; z < 52.8f; z += .98f ) OB( south, PLAIN, 1.1f, 2.8f, -.16f, -.08f, z, z + .05f ); B( "glass" ); OB( south, GLASS, 1.18f, 2.72f, -.125f, -.119f, 48f, 52.9f );
	B( "conc" ); Sweep( TRIM, new Vector2[] { new( 0, R + .02f ), new( .07f, R + .02f ), new( .07f, R + .3f ), new( 0, R + .32f ) }, new Vector2[] { new( x0 + 3.9f, y0 ), new( x1, y0 ), new( x1, y1 ) } ); Coping( new Vector2[] { new( x0, y0 ), new( x1, y0 ), new( x1, y1 ), new( x0, y1 ) }, P, "alu", METAL, T, .05f, true );
	// shopfront, canopy
	B( "conc" ); OB( south, TRIM, 3.9f, 11.8f, 0, .06f, F - .4f, F + .1f ); OB( south, TRIM, 14.4f, 22f, 0, .06f, F - .4f, F + .1f ); Shop( south, 4.6f, 21.4f, F, 46.2f, 11.8f, 14.4f, 1.3f, .35f, "alu", STONE, "greystone", 46.75f, 100 ); Shop( south, .85f, 3.05f, F, 46.2f, .85f, 3.05f, 0, 0, "alu", STONE, "greystone", 46.75f, 100 );
	B( "conc" ); OB( south, TRIM, 4.3f, 21.9f, 0, 1.55f, 46.5f, 46.66f ); B( "alu" ); OB( south, METAL, 4.28f, 21.92f, 1.55f, 1.6f, 46.44f, 46.72f ); OB( south, METAL, 4.26f, 4.3f, 0, 1.6f, 46.44f, 46.72f ); OB( south, METAL, 21.9f, 21.94f, 0, 1.6f, 46.44f, 46.72f );
	OB( south, PLASTER, 4.6f, 21.4f, -.3f, 0, 46.2f, 46.21f ); B( "darkpipe" ); foreach ( float a in new[] { 5.2f, 10.6f, 15.6f, 21f } ) { Tube( METAL, At( south, a, 0, 47.75f ), At( south, a, 1.35f, 46.68f ), .014f, -1, 6 ); Lathe( METAL, At( south, a, 1.35f, 46.66f ), 8, (.04f, 0), (.03f, .05f) ); } B( "emit" ); for ( float a = 6; a < 21; a += 2.35f ) OB( south, EMIT, a - .09f, a + .09f, .7f, .88f, 46.492f, 46.499f );
	{ } { }
	Board( south, 7.3f, -.11f, F + 1.7f, 1.5f, 1.0f, "white", new Color( .62f, .05f, .03f ), ("FOR LEASE", .24f, .17f), ("UNIT 1 - RETAIL OR SHOP", -.05f, .07f), ("340 SQ M  REAR LOADING", -.25f, .07f) ); Text( "214 FOUNDRY", At( south, 1.95f, .13f, 46.75f ), south.n, .19f, new Color( .12f, .12f, .12f ), "Poppins" );
	// floors with the stair well left open
	B( "conc" ); Top( CONCR, x0 + .1f, x1 - .1f, y0 + .02f, y1 - .02f, F ); foreach ( var (z, m, st) in new[] { (L2, BOARDS, "base"), (L3, CONCR, "conc"), (R, BITUMEN, "base") } )
	{
		B( st ); Holed( ( a, b, c, d ) => Top( m, a, b, c, d, z ), x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, x0 + .1f, cx + .1f, ys, yn + .1f ); bool raw = z == R; B( raw ? "conc" : "base" ); Holed( ( a, b, c, d ) => Under( raw ? SMOOTH : CEIL, a, b, c, d, z - .48f ), x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, x0 + .1f, cx + .1f, ys, yn + .1f );
		B( "conc" ); FQ( Fr( cx, ys, 0, 1 ), TRIM, V3( -.1f, 0, z - .48f ), V3( 3.6f, 0, z - .48f ), V3( 3.6f, 0, z ), V3( -.1f, 0, z ) );
	}
	// stair core
	foreach ( var (z, zt, door) in new[] { (F, L2 - .48f, false), (L2, L3 - .48f, true), (L3, R - .48f, true) } )
	{
		var e = Fr( cx + .1f, yi0 - .05f, 1, 0 ); float l = yn - yi0 + .25f, m = 1.9f; Wall( e, l, z - .02f, zt + .46f, .2f, SMOOTH, SMOOTH, "cwall", "cwall", door ? new[] { (m - HW, m + HW, z, z + DH) } : Array.Empty<(float, float, float, float)>() ); if ( door ) DoorAt( cx, yi0 - .05f + m, z, 0, "metaldoor03a", S + "doors/doorframes/doorframe_metal_single.vmdl", -95 );
		Wall( Fr( cx + .1f, yn + .2f, 0, 1 ), cx - xi0 + .15f, z - .02f, zt + .46f, .2f, SMOOTH, SMOOTH, "cwall", "cwall" );
	}
	foreach ( var (z, n, r) in new[] { (F, 24, .175f), (L2, 20, .165f), (L3, 20, .165f) } )
	{
		int half = n / 2; const float tr = .28f; float run = (half - 1) * tr, zl = z + half * r; Flight( Fr( xi0, ys, 0, -1 ), 0, 1.65f, z, half, r, tr, CONCR, "conc" ); Flight( Fr( cx - .1f, ys + run, 0, 1 ), 0, 1.65f, zl, half, r, tr, CONCR, "conc" );
		B( "conc" ); OB( Fr( xi0, yn, 0, -1 ), CONCR, 0, cx - .1f - xi0, 0, yn - ys - run, zl - .2f, zl - .001f );
		B( "black" ); Rail( V3( xi0 + 1.69f, ys, z + r * .5f ), V3( xi0 + 1.69f, ys + run, zl - r * .5f ), 1f, .28f ); Rail( V3( cx - 1.79f, ys + run, zl + r * .5f ), V3( cx - 1.79f, ys, z + n * r - r * .5f ), 1f, .28f );
		Tube( METAL, V3( xi0 + .07f, ys, z + .95f + r ), V3( xi0 + .07f, ys + run, zl + .95f ), .02f, -1, 8 );
		{ } Troffer( -290, -171.2f, z == F ? L2 - .48f : z + 2.82f, false );
	}
	{ } { }
	Put( S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", V3( cx - .22f, -170.2f, F + .8f ), 180, root ); Text( "2", V3( cx - .115f, -170.6f, L2 + 1.9f ), new Vector3( -1, 0, 0 ), .45f, new Color( .15f, .2f, .18f ) ); Text( "3", V3( cx - .115f, -170.6f, L3 + 1.9f ), new Vector3( -1, 0, 0 ), .45f, new Color( .15f, .2f, .18f ) );
	// ground floor unit: sales floor, back room with washroom, loading door
	var bk = Fr( cx + .1f, -162.5f, 0, -1 ); Wall( bk, xi1 - cx - .05f, F - .05f, L2 - .02f, .2f, SMOOTH, SMOOTH, "cwall", "cwall", (9.2f - HW, 9.2f + HW, F, F + DH) ); DoorAt( cx + .1f + 9.2f, -162.4f, F, 90, "wooden_door_01d", S + "doors/doorframes/doorframe_single.vmdl", 95 );
	Skirt( bk, 0, 8.45f, F, "black" ); Skirt( bk, 9.95f, xi1 - cx - .1f, F, "black" ); Skirt( Fr( xi1, yi0, -1, 0 ), -11.2f, 0, F, "black" ); Skirt( Fr( cx + .1f, yi0, 1, 0 ), 0, 11.2f, F, "black" );
	B( "cwall" ); foreach ( float x in new[] { -282.2f, -276.2f } ) { var f = Fr( x, -167.8f, 0, -1 ); OB( f, SMOOTH, -.2f, .2f, -.2f, .2f, F, L2 - .1f ); B( "black" ); OB( f, PLAIN, -.215f, .215f, -.215f, .215f, F, F + .13f ); B( "cwall" ); foreach ( float z in new[] { L2, L3 } ) OB( f, SMOOTH, -.2f, .2f, -.2f, .2f, z, z + 2.9f ); }
	foreach ( float x in new[] { -285f, -279f, -273f } ) foreach ( float y in new[] { -170.7f, -165.3f } ) Troffer( x, y, L2 - .48f, true, 6.5f, 1.15f ); foreach ( float x in new[] { -286f, -279f, -273f } ) Troffer( x, -158.3f, L2 - .48f, true, 6.5f, 1.1f );
	Put( "ceiling_aircon_a", V3( -279f, -168f, L2 - .47f ), 0, root, 1, Rotation.From( 180, 0, 0 ) );
	Wall( Fr( -289.1f, yi1 - 2.9f, 1, 0 ), 2.95f, F - .05f, L2 - .02f, .2f, SMOOTH, SMOOTH, "cwall", "cwall", (1.4f - HW, 1.4f + HW, F, F + DH) ); Wall( Fr( xi0 - .05f, yi1 - 2.9f, 0, -1 ), 2.65f, F - .05f, L2 - .02f, .2f, SMOOTH, SMOOTH, "cwall", "cwall" ); DoorAt( -289.2f, yi1 - 1.5f, F, 0, "wooden_door_01b", S + "doors/doorframes/doorframe_single.vmdl", -95 );
	Put( S + "bathroom/toilet_a/toilet_a.vmdl", V3( -290.9f, -154.9f, F ), -90, root ); Put( S + "bathroom/sink/sink_01.vmdl", V3( xi0, -156.3f, F ), 0, root ); Put( S + "bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl", V3( xi0, -155.5f, F + 1.2f ), 0, root ); Troffer( -290.5f, -155.8f, L2 - .48f, true, 4, .9f );
	Put( "consumerunit", V3( -286f, -162.3f, F + 1.7f ), 90, root ); Put( S + "warehouse/wooden_pallet/pallet.vmdl", V3( -271.2f, -161.3f, F ), 5, root ); Put( S + "warehouse/cardboard_carton_01/cardboard_carton_01.vmdl", V3( -271.1f, -161.4f, F + .5f ), 12, root ); Put( S + "warehouse/cardboard_carton_02/cardboard_carton_02.vmdl", V3( -271.4f, -160.1f, F + .26f ), 40, root );
	// upper floors: store and washroom partition behind the stair, columns, light
	foreach ( float z in new[] { L2, L3 } )
	{
		float ce = z + 2.82f; Wall( Fr( cx + .1f, yn + .1f, 1, 0 ), yi1 - yn, z - .02f, ce, .2f, SMOOTH, SMOOTH, "cwall", "cwall", (3f - HW, 3f + HW, z, z + 2.81f) ); DoorAt( cx, yn + 3.1f, z, 0, "wooden_door_01d", S + "doors/doorframes/doorframe_single.vmdl", -95 );
		foreach ( float x in new[] { -285f, -279f, -273f } ) foreach ( float y in new[] { -170.7f, -165f, -158f } ) Troffer( x, y, ce, x != -279f && y != -165f || x == -279f && y == -165f, 7, 1.1f ); Troffer( -290, -159.5f, ce, true, 5, .9f );
		Skirt( Fr( cx + .1f, yi0, 1, 0 ), 2.7f, 11.05f, z, "black" ); Put( S + "home/radiator/radiator.vmdl", V3( -280, yi0 + .03f, z ), 90, root ); Put( S + "home/radiator/radiator.vmdl", V3( -274, yi0 + .03f, z ), 90, root );
	}
	// rear: loading door, meters, plant
	B( "alu" ); foreach ( float a in new[] { 2.88f, 6f } ) OB( north, METAL, a, a + .12f, -.02f, .06f, F - .1f, F + 3.1f ); OB( north, METAL, 2.88f, 6.12f, -.02f, .06f, F + 3f, F + 3.12f ); OB( north, METAL, 2.85f, 6.15f, -.75f, -.3f, F + 3f, F + 3.5f );
	for ( float z = F + 2.8f; z < F + 2.99f; z += .1f ) { FQ( north, METAL, V3( 3, -.16f, z ), V3( 6, -.16f, z ), V3( 6, -.12f, z + .05f ), V3( 3, -.12f, z + .05f ) ); FQ( north, METAL, V3( 3, -.12f, z + .05f ), V3( 6, -.12f, z + .05f ), V3( 6, -.16f, z + .1f ), V3( 3, -.16f, z + .1f ) ); FQ( north, METAL, V3( 6, -.17f, z ), V3( 3, -.17f, z ), V3( 3, -.17f, z + .1f ), V3( 6, -.17f, z + .1f ) ); } OB( north, METAL, 3, 6, -.19f, -.11f, F + 2.72f, F + 2.8f );
	B( "yellow" ); foreach ( float a in new[] { 2.5f, 6.5f } ) Tube( METAL, At( north, a, .45f, F - .1f ), At( north, a, .45f, F + 1.05f ), .08f, -1, 14 ); B( "conc" ); OB( north, CONCR, 2.4f, 6.6f, 0, 1f, F - .4f, F - .001f );
	DoorAt( x1 - 12.6f, y1 - T / 2, F, 90, "metaldoor04a", S + "doors/doorframes/doorframe_metal_single.vmdl", 0, new Color( .4f, .42f, .45f ) ); Text( "UNIT 1  DELIVERIES", At( north, 4.5f, .07f, F + 3.3f ), north.n, .13f, new Color( .12f, .12f, .12f ), "Poppins" );
	Put( S + "industrial/aircon_unit_wall/aircon_unit_large_wall.vmdl", At( north, 9.2f, -.02f, F + 1.2f ), 0, root ); Put( S + "street/security_light/security_light.vmdl", At( north, 7.4f, 0, 46.7f ), 0, root ); { } Downpipe( north, .35f, 43.05f, 53.3f ); Downpipe( north, 16.4f, 43.05f, 53.3f ); Downpipe( east, 19.6f, 43.05f, 53.3f );
	for ( int i = 0; i < 3; i++ ) { Put( "electricalmeter", At( north, 17.6f + i * .32f, .02f, 44.7f ), 90, root, 1.15f ); B( "pipe" ); Tube( METAL, At( north, 17.6f + i * .32f, .05f, 44.85f ), At( north, 17.6f + i * .32f, .05f, 47f ), .016f, -1, 6 ); } Put( "electricalindustrialpanel1", At( north, 18.9f, 0, 44.6f ), 90, root ); B( "pipe" ); Tube( METAL, At( north, 19f, .06f, 44.95f ), At( north, 19f, .06f, 49.9f ), .03f, -1, 8 ); Tube( METAL, At( north, 19f, .06f, 47f ), At( north, 14f, .06f, 47f ), .02f, -1, 8 );
	// roof: stair penthouse and plant
	var ph = new[] { (Fr( x0 + .02f, -172.2f, 0, -1 ), 4.1f), (Fr( x0 + 4.12f, -172.2f, 1, 0 ), 7.7f), (Fr( x0 + 4.12f, -164.5f, 0, 1 ), 4.1f), (Fr( x0 + .02f, -164.5f, -1, 0 ), 7.7f) }; int pi = 0;
	foreach ( var (f, l) in ph ) Wall( f, l, R - .5f, R + 3f, .25f, BRICK_C, SMOOTH, "buff", "cwall", pi++ == 1 ? new[] { (1.4f - HW, 1.4f + HW, R + .02f, R + .02f + DH) } : Array.Empty<(float, float, float, float)>() );
	DoorAt( x0 + 4f, -170.8f, R + .02f, 0, "metaldoor04a", S + "doors/doorframes/doorframe_metal_single.vmdl", 100, new Color( .45f, .47f, .5f ) ); B( "white" ); Under( PLASTER, x0 + .05f, x0 + 4.1f, -172.15f, -164.55f, R + 2.95f ); B( "base" ); Top( BITUMEN, x0, x0 + 4.2f, -172.3f, -164.4f, R + 3.1f ); Coping( new Vector2[] { new( x0 + .02f, -172.2f ), new( x0 + 4.12f, -172.2f ), new( x0 + 4.12f, -164.5f ), new( x0 + .02f, -164.5f ) }, R + 3f, "alu", METAL, .25f, .1f, true );
	B( "conc" ); Top( CONCR, xi0, cx, -171.95f, ys, R + .012f ); B( "black" ); Rail( V3( xi0, ys - .04f, R ), V3( xi0 + 1.7f, ys - .04f, R ) ); Rail( V3( xi0 + 1.7f, ys - .04f, R ), V3( xi0 + 1.7f, ys, R ), 1.05f, 1 ); { } Troffer( -290, -170.8f, R + 2.95f, false );
	Put( "aircon_unit_large_64x64_a", V3( -276f, -160.5f, R ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -279f, -160.5f, R ), 0, root ); foreach ( var (id, x, y) in new[] { (1, -284f, -158.5f), (4, -274f, -168f), (2, -280f, -167.5f), (2, -286f, -166f), (5, -272.5f, -157.5f) } ) Put( S + $"industrial/roof_vents/roof_vent_{id}.vmdl", V3( x, y, R ), 0, root );
	B( "alu" ); OB( Fr( -281.5f, -161f, 0, -1 ), METAL, -2.6f, 1.55f, -.3f, .3f, R + .35f, R + .85f ); foreach ( float a in new[] { -2.3f, -.8f, .8f } ) OB( Fr( -281.5f, -161f, 0, -1 ), METAL, a, a + .06f, -.33f, .33f, R, R + .35f ); OB( Fr( -281.5f, -161f, 0, -1 ), METAL, -2.75f, -2.15f, -.36f, .36f, R, R + .9f );
	// skylight kerbs with patent glazing
	foreach ( float x in new[] { -282.5f, -277f } ) { var f = Fr( x, -171f, 0, -1 ); B( "alu" ); OB( f, METAL, -1.1f, 1.1f, -.7f, .7f, R, R + .3f ); B( "glass" ); FQ( f, DARKGLASS, V3( -1.1f, .7f, R + .3f ), V3( 1.1f, .7f, R + .3f ), V3( 1.1f, 0, R + .7f ), V3( -1.1f, 0, R + .7f ) ); FQ( f, DARKGLASS, V3( -1.1f, 0, R + .7f ), V3( 1.1f, 0, R + .7f ), V3( 1.1f, -.7f, R + .3f ), V3( -1.1f, -.7f, R + .3f ) ); B( "alu" ); FQ( f, METAL, V3( 1.1f, .7f, R + .3f ), V3( 1.1f, -.7f, R + .3f ), V3( 1.1f, 0, R + .7f ) ); FQ( f, METAL, V3( -1.1f, -.7f, R + .3f ), V3( -1.1f, .7f, R + .3f ), V3( -1.1f, 0, R + .7f ) ); for ( float a = -1.1f; a < 1.2f; a += .55f ) { Bar( METAL, At( f, a, .7f, R + .31f ), At( f, a, 0, R + .72f ), .04f, .03f ); Bar( METAL, At( f, a, -.7f, R + .31f ), At( f, a, 0, R + .72f ), .04f, .03f ); } }
}
cancellationToken.ThrowIfCancellationRequested();

// ---------- extra helpers for the Union Avenue, Canal Street and lot sides ----------
const string METALDOOR = "metaldoor04a", MFRAME = S + "doors/doorframes/doorframe_metal_single.vmdl", WFRAME = S + "doors/doorframes/doorframe_single.vmdl", TILES = "roof_tile_a";
void Grid( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string st, int nx, int nz, float set = .2f, string glass = GLASS )
{	// steel multi-pane window
	const float w = .06f; float d = -set; B( st ); OB( f, PLAIN, a0, a0 + w, d - .05f, d + .03f, z0, z1 ); OB( f, PLAIN, a1 - w, a1, d - .05f, d + .03f, z0, z1 ); OB( f, PLAIN, a0 + w, a1 - w, d - .05f, d + .03f, z0, z0 + w ); OB( f, PLAIN, a0 + w, a1 - w, d - .05f, d + .03f, z1 - w, z1 );
	for ( int i = 1; i < nx; i++ ) { float a = a0 + (a1 - a0) * i / nx, h = i % 3 == 0 ? .035f : .016f; OB( f, PLAIN, a - h, a + h, d - .035f, d + .02f, z0 + w, z1 - w ); } for ( int j = 1; j < nz; j++ ) { float z = z0 + (z1 - z0) * j / nz; OB( f, PLAIN, a0 + w, a1 - w, d - .028f, d + .014f, z - .016f, z + .016f ); }
	B( "glass" ); OB( f, glass, a0 + w, a1 - w, d - .008f, d - .002f, z0 + w, z1 - w );
}
void Arch( (Vector3 o, Vector3 u, Vector3 n) f, string wall, string ws, string trim, string ts, float a0, float a1, float zt, float rise, float depth )
{	// fills the corners of a square opening so that it reads as a segmental arch, with a raised ring and keystone
	float c = (a0 + a1) / 2, r = (a1 - a0) / 2; const int n = 14; float A( float t ) => c - r * MathF.Cos( t ); float Z( float t ) => zt - rise + rise * MathF.Sin( t );
	for ( int i = 0; i < n; i++ )
	{
		float t0 = MathF.PI * i / n, t1 = MathF.PI * (i + 1) / n, q = 1 + .34f / r; B( ws ); FQ( f, wall, V3( A( t0 ), 0, Z( t0 ) ), V3( A( t1 ), 0, Z( t1 ) ), V3( A( t1 ), 0, zt ), V3( A( t0 ), 0, zt ) ); FQ( f, wall, V3( A( t1 ), -depth, Z( t1 ) ), V3( A( t0 ), -depth, Z( t0 ) ), V3( A( t0 ), -depth, zt ), V3( A( t1 ), -depth, zt ) ); FQ( f, wall, V3( A( t0 ), -depth, Z( t0 ) ), V3( A( t1 ), -depth, Z( t1 ) ), V3( A( t1 ), 0, Z( t1 ) ), V3( A( t0 ), 0, Z( t0 ) ) );
		Vector3 O( float t, float s, float d ) => V3( c - r * s * MathF.Cos( t ), d, zt - rise + (rise + r * (s - 1)) * MathF.Sin( t ) ); B( ts ); FQ( f, trim, O( t0, 1, .06f ), O( t1, 1, .06f ), O( t1, q, .06f ), O( t0, q, .06f ) ); FQ( f, trim, O( t0, q, .06f ), O( t1, q, .06f ), O( t1, q, 0 ), O( t0, q, 0 ) ); FQ( f, trim, O( t0, 1, 0 ), O( t1, 1, 0 ), O( t1, 1, .06f ), O( t0, 1, .06f ) );
	}
	OB( f, trim, c - .2f, c + .2f, 0, .13f, zt - .05f, zt + .5f );
}
void Roller( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float h, float drop, string st = "alu" )
{	// vehicle opening with guides, housing and a raised shutter
	B( st ); OB( f, METAL, a0 - .12f, a0, -.02f, .07f, z0 - .1f, z0 + h + .12f ); OB( f, METAL, a1, a1 + .12f, -.02f, .07f, z0 - .1f, z0 + h + .12f ); OB( f, METAL, a0, a1, -.02f, .07f, z0 + h, z0 + h + .12f ); OB( f, METAL, a0 - .15f, a1 + .15f, -.95f, -.42f, z0 + h - .02f, z0 + h + .55f );
	int n = Math.Max( 2, (int)(drop / .11f) ); float zb = z0 + h - n * .11f; for ( int i = 0; i < n; i++ ) { float z = zb + i * .11f; FQ( f, METAL, V3( a0, -.17f, z ), V3( a1, -.17f, z ), V3( a1, -.13f, z + .055f ), V3( a0, -.13f, z + .055f ) ); FQ( f, METAL, V3( a0, -.13f, z + .055f ), V3( a1, -.13f, z + .055f ), V3( a1, -.17f, z + .11f ), V3( a0, -.17f, z + .11f ) ); }
	FQ( f, METAL, V3( a1, -.18f, zb ), V3( a0, -.18f, zb ), V3( a0, -.18f, z0 + h ), V3( a1, -.18f, z0 + h ) ); OB( f, METAL, a0, a1, -.2f, -.11f, zb - .09f, zb );
}
void Ramp( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, float len )
{
	B( "conc" ); FQ( f, CONCR, V3( a0, len, z0 ), V3( a1, len, z0 ), V3( a1, 0, z1 ), V3( a0, 0, z1 ) ); FQ( f, CONCR, V3( a1, len, z0 ), V3( a1, 0, z0 ), V3( a1, 0, z1 ) ); FQ( f, CONCR, V3( a0, 0, z0 ), V3( a0, len, z0 ), V3( a0, 0, z1 ) );
}
void Skylight( float x, float y, float R )
{
	var f = Fr( x, y, 0, -1 ); B( "alu" ); OB( f, METAL, -1.1f, 1.1f, -.7f, .7f, R, R + .3f ); B( "glass" ); FQ( f, DARKGLASS, V3( -1.1f, .7f, R + .3f ), V3( 1.1f, .7f, R + .3f ), V3( 1.1f, 0, R + .7f ), V3( -1.1f, 0, R + .7f ) ); FQ( f, DARKGLASS, V3( -1.1f, 0, R + .7f ), V3( 1.1f, 0, R + .7f ), V3( 1.1f, -.7f, R + .3f ), V3( -1.1f, -.7f, R + .3f ) );
	B( "alu" ); FQ( f, METAL, V3( 1.1f, .7f, R + .3f ), V3( 1.1f, -.7f, R + .3f ), V3( 1.1f, 0, R + .7f ) ); FQ( f, METAL, V3( -1.1f, -.7f, R + .3f ), V3( -1.1f, .7f, R + .3f ), V3( -1.1f, 0, R + .7f ) ); for ( float a = -1.1f; a < 1.2f; a += .55f ) { Bar( METAL, At( f, a, .7f, R + .31f ), At( f, a, 0, R + .72f ), .04f, .03f ); Bar( METAL, At( f, a, -.7f, R + .31f ), At( f, a, 0, R + .72f ), .04f, .03f ); }
}
void Vents( float R, params (int id, float x, float y)[] v ) { foreach ( var (id, x, y) in v ) Put( S + $"industrial/roof_vents/roof_vent_{id}.vmdl", V3( x, y, R ), 0, root ); }
(Vector3 o, Vector3 u, Vector3 n) Sh( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d = 0 ) => (f.o + f.u * a + f.n * d, f.u, f.n);
void Fascia( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float F, float z, string st )
{	// timber shopfront surround: pilasters, signband, cornice
	B( st ); OB( f, PLAIN, a0, a1, 0, .12f, z - .02f, z + .62f ); OB( f, PLAIN, a0, a1, .12f, .145f, z + .03f, z + .08f ); OB( f, PLAIN, a0 - .03f, a1 + .03f, 0, .2f, z + .62f, z + .69f ); OB( f, PLAIN, a0 - .06f, a1 + .06f, 0, .28f, z + .69f, z + .77f );
	foreach ( float a in new[] { a0, a1 - .33f } ) { OB( f, PLAIN, a, a + .33f, 0, .1f, F - .05f, z ); OB( f, PLAIN, a - .02f, a + .35f, 0, .14f, F - .05f, F + .32f ); OB( f, PLAIN, a - .02f, a + .35f, 0, .15f, z - .16f, z ); }
}
void Poster( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z, string st, Color ink, params (string s, float dz, float cap)[] lines )
{
	B( "black" ); OB( f, METAL, a - .62f, a + .62f, 0, .07f, z - .9f, z + .9f ); B( st ); OB( f, PLAIN, a - .55f, a + .55f, .07f, .078f, z - .83f, z + .83f ); foreach ( var (s, dz, cap) in lines ) Text( s, At( f, a, .088f, z + dz ), f.n, cap, ink, "Georgia" );
}

// ================= T: Delmar Theatre, Foundry Street and Union Avenue, x -263.3..-237.5, y -170.7..-147.5 =================
{
	bld = "T"; const float x0 = -263.3f, x1 = -237.5f, y0 = -170.7f, y1 = -147.5f, F = 43.2f, C1 = 47.3f, R = 53.4f, P = 54.2f, T = .35f, xl = -246f, CA = 52.7f; var east = Fr( x1, y0, 1, 0 ); var south = Fr( x0, y0, 0, -1 ); var north = Fr( x1, y1, 0, 1 ); var west = Fr( x0, y1, -1, 0 ); float LE = y1 - y0, LS = x1 - x0; const string neon = "oxide";
	Wall( east, LE, 42.4f, R, T, PLASTER, SMOOTH, "cream", "cwall", (6.6f, 16.6f, F, 46.6f), (8.6f, 9.9f, 49.2f, 52.7f), (13.3f, 14.6f, 49.2f, 52.7f) );
	Wall( south, LS, 42.4f, R, T, BRICK_B, SMOOTH, "base", "cwall", (13.3f - HW, 13.3f + HW, F, F + DH) ); Wall( north, LS, 42.4f, R, T, BRICK_OLD, SMOOTH, "soot", "cwall" ); Wall( west, LE, 42.4f, R, T, BRICK_OLD, SMOOTH, "soot", "cwall", (16.5f, 20.5f, F, F + 3.8f), (8f - HW, 8f + HW, F, F + DH) );
	foreach ( var (f, l, m, s) in new[] { (east, LE, PLASTER, "cream"), (south, LS, BRICK_B, "base"), (north, LS, BRICK_OLD, "soot"), (west, LE, BRICK_OLD, "soot") } ) Wall( f, l, R, P, T, m, BRICK_OLD, s, "soot" ); Coping( new Vector2[] { new( x0, y0 ), new( x1, y0 ), new( x1, y1 ), new( x0, y1 ) }, P, "greystone", TRIM, T, .06f, true );
	// facade: stepped centre, fins, speed lines, polished base
	foreach ( var (a0, a1) in new[] { (8.6f, 9.9f), (13.3f, 14.6f) } ) Grid( east, a0, a1, 49.2f, 52.7f, "bronze", 2, 7, .16f, DARKGLASS ); B( "void" ); foreach ( float a in new[] { 8.6f, 13.3f } ) FQ( east, PLAIN, V3( a, -.3f, 49.2f ), V3( a + 1.3f, -.3f, 49.2f ), V3( a + 1.3f, -.3f, 52.7f ), V3( a, -.3f, 52.7f ) );
	B( "cream" ); OB( east, PLASTER, 5.4f, 17.8f, -T, .1f, P, P + 1.1f ); OB( east, PLASTER, 7.8f, 15.4f, -T, .16f, P + 1.1f, P + 2f ); foreach ( float a in new[] { 6f, 7.1f, 8.2f, 10.3f, 12.9f, 15f, 16.1f, 17.2f } ) OB( east, PLASTER, a - .15f, a + .15f, 0, .3f, 48.2f, a > 8 && a < 15.2f ? P + 2.25f : P + 1.35f );
	B( neon ); foreach ( var (a0, a1) in new[] { (.3f, 5.2f), (18f, 22.9f) } ) for ( int i = 0; i < 3; i++ ) OB( east, PLAIN, a0, a1, 0, .07f, 50.2f + i * .42f, 50.38f + i * .42f ); foreach ( var (a0, a1) in new[] { (8.35f, 10.15f), (13.05f, 14.85f) } ) { OB( east, PLAIN, a0, a1, 0, .05f, 52.8f, 53.8f ); OB( east, PLAIN, a0, a1, 0, .05f, 48.3f, 49.1f ); }
	B( "greystone" ); foreach ( var (a0, a1) in new[] { (0f, 6.6f), (16.6f, LE) } ) { OB( east, STONE, a0, a1, 0, .08f, F - .5f, F + .9f ); OB( east, PLASTER, a0, a1, 0, .12f, F + .9f, F + 1f ); }
	Shop( east, 6.6f, 16.6f, F, 46.6f, 10.25f, 12.95f, 1.5f, .5f, "bronze", STONE, "greystone", 47.1f, 100 );
	// marquee with letterboards, neon lines and a lamp-studded soffit
	B( "cream" ); OB( east, PLASTER, 5.2f, 18f, 0, 3.3f, 47.2f, 48.2f ); B( "bronze" ); OB( east, METAL, 5.12f, 18.08f, 0, 3.38f, 47.1f, 47.22f ); OB( east, METAL, 5.12f, 18.08f, 0, 3.38f, 48.18f, 48.3f ); B( "white" ); OB( east, PLAIN, 5.7f, 17.5f, 3.3f, 3.33f, 47.32f, 48.08f ); B( "red" ); OB( east, EMIT, 5.1f, 18.1f, 3.38f, 3.41f, 48.21f, 48.27f ); OB( east, EMIT, 5.1f, 18.1f, 3.38f, 3.41f, 47.13f, 47.19f );
	B( "emit" ); for ( int i = 0; i < 11; i++ ) for ( int j = 0; j < 3; j++ ) OB( east, EMIT, 5.9f + i * 1.13f, 6.02f + i * 1.13f, .5f + j * 1.15f, .62f + j * 1.15f, 47.06f, 47.1f );
	Text( "HALL AND STAGE FOR RENT", At( east, 11.6f, 3.342f, 47.87f ), east.n, .24f, new Color( .08f, .07f, .06f ), "Poppins" ); Text( "ENQUIRE WITHIN - ALL TRADES WELCOME", At( east, 11.6f, 3.342f, 47.5f ), east.n, .17f, new Color( .55f, .06f, .04f ), "Poppins" );
	foreach ( int s in new[] { -1, 1 } ) { float a = s < 0 ? 5.2f : 18f; B( "white" ); OB( east, PLAIN, MathF.Min( a, a + s * .03f ), MathF.Max( a, a + s * .03f ), .5f, 2.9f, 47.32f, 48.08f ); Text( "DELMAR", At( east, a + s * .042f, 1.7f, 47.7f ), east.u * s, .36f, new Color( .55f, .06f, .04f ), "Georgia" ); }
	// vertical blade sign
	B( neon ); OB( east, PLAIN, 11.42f, 11.78f, .25f, 1.75f, 49f, 58.2f ); B( "cream" ); OB( east, PLAIN, 11.36f, 11.84f, .15f, 1.85f, 58.2f, 58.4f ); OB( east, PLAIN, 11.36f, 11.84f, .15f, 1.85f, 48.85f, 49f ); OB( east, PLAIN, 11.5f, 11.7f, .5f, 1.5f, 58.4f, 59.1f ); B( "emit" ); foreach ( float a in new[] { 11.405f, 11.78f } ) foreach ( float d in new[] { .32f, 1.64f } ) OB( east, EMIT, a, a + .015f, d, d + .04f, 49.2f, 58f ); B( "bronze" ); foreach ( float z in new[] { 50f, 53f, 55.8f } ) OB( east, METAL, 11.55f, 11.65f, 0, .3f, z, z + .1f );
	for ( int i = 0; i < 6; i++ ) foreach ( int s in new[] { -1, 1 } ) Text( "DELMAR"[i].ToString(), At( east, 11.6f + s * .2f, 1f, 57.1f - i * 1.42f ), east.u * s, .85f, new Color( .98f, .9f, .72f ), "Georgia" );
	Poster( east, 3.2f, 45.3f, "cream", new Color( .45f, .06f, .04f ), ("SATURDAY", .5f, .12f), ("BARN", .15f, .22f), ("DANCE", -.2f, .22f), ("8 PM", -.55f, .1f) ); Poster( east, 20f, 45.3f, "signgreen", new Color( .95f, .88f, .7f ), ("THE", .55f, .09f), ("LONG", .25f, .23f), ("TUNNEL", -.1f, .2f), ("COMING SOON", -.6f, .08f) );
	// Foundry Street flank: pilasters, blind panels, painted sign, stage door
	B( "base" ); foreach ( float a in new[] { .35f, 5.1f, 9.9f, 16.2f, 20.8f, 25.45f } ) OB( south, BRICK_B, a - .35f, a + .35f, 0, .16f, F - .5f, R - .5f ); B( "greystone" ); OB( south, TRIM, 0, LS, 0, .22f, R - .5f, R - .3f ); OB( south, TRIM, 0, LS, 0, .3f, R - .3f, R - .18f ); foreach ( var (a0, a1) in new[] { (0f, 12.5f), (14.1f, LS) } ) OB( south, STONE, a0, a1, 0, .2f, F - .5f, F + .55f );
	foreach ( var (a0, a1) in new[] { (.95f, 4.5f), (5.7f, 9.3f), (16.8f, 20.2f), (21.4f, 24.9f) } ) { SillLintel( south, a0 + .4f, a1 - .4f, 44.4f, 47.4f, "greystone", TRIM, .3f, .12f, true ); B( "soot" ); OB( south, BRICK_OLD, a0 + .4f, a1 - .4f, 0, .015f, 44.4f, 47.4f ); }
	Poster( south, 18.5f, 45.7f, "oxide", new Color( .95f, .88f, .7f ), ("DELMAR", .5f, .16f), ("STAGE", .1f, .2f), ("PICTURES", -.25f, .13f), ("SINCE 1931", -.6f, .07f) ); Poster( south, 23.15f, 45.7f, "cream", new Color( .1f, .16f, .2f ), ("TOWN", .45f, .2f), ("MEETING", .1f, .15f), ("ALL WELCOME", -.4f, .08f) ); Text( "DELMAR", At( south, 13.05f, .03f, 50.9f ), south.n, .92f, new Color( .92f, .88f, .76f, .8f ), "Georgia" ); Text( "PICTURES  ·  STAGE  ·  DANCE", At( south, 13.05f, .03f, 49.7f ), south.n, .22f, new Color( .92f, .88f, .76f, .7f ), "Georgia" );
	DoorAt( x0 + 13.3f, y0 + T / 2, F, 90, METALDOOR, MFRAME, 0, new Color( .4f, .12f, .1f ) ); DoorAt( x0 + T / 2, y1 - 8f, F, 0, METALDOOR, MFRAME, 0, new Color( .35f, .36f, .36f ) ); Roller( west, 16.5f, 20.5f, F, 3.8f, .5f ); Ramp( west, 16.4f, 20.6f, 43.02f, F, 1.1f ); Text( "STAGE LOADING", At( west, 18.5f, .02f, F + 4.3f ), west.n, .22f, new Color( .85f, .82f, .74f ) ); Put( S + "street/security_light/security_light.vmdl", At( west, 14.8f, 0, 47.2f ), 90, root ); Downpipe( west, 1f, 43.1f, 53 ); Downpipe( west, 22.4f, 43.1f, 53 ); Downpipe( north, 24.9f, 43.1f, 53 );
	// a pad between the curved pavement and the straight wall
	B( "walk" ); Top( WALK, x0 - .1f, x1, y0 - 1.75f, y0 + .02f, 43.143f );
	// interior
	B( "base" ); Top( CHECK, xl, x1 - .02f, y0 + .02f, y1 - .02f, F ); Top( BOARDS, x0 + .02f, xl, y0 + .02f, y1 - .02f, F ); B( "cwall" ); Under( SMOOTH, xl, x1 - .1f, y0 + .1f, y1 - .1f, C1 ); Under( SMOOTH, x0 + .1f, xl, y0 + .1f, y1 - .1f, CA ); B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, R );
	var part = Fr( xl + .1f, y0 + T - .05f, 1, 0 ); float LP = LE - 2 * T + .1f; Wall( part, LP, F - .05f, CA, .2f, PLASTER, SMOOTH, "sage", "cwall", (4.6f, 7f, F, F + 2.7f), (15.6f, 18f, F, F + 2.7f) );
	foreach ( var (a0, a1) in new[] { (4.6f, 7f), (15.6f, 18f) } ) foreach ( var (f, lo, hi) in new[] { (part, a0, a1), (Fr( xl - .1f, y0 + T - .05f + LP, -1, 0 ), LP - a1, LP - a0) } ) { B( "base" ); OB( f, WOOD, lo - .14f, lo, 0, .03f, F, F + 2.84f ); OB( f, WOOD, hi, hi + .14f, 0, .03f, F, F + 2.84f ); OB( f, WOOD, lo, hi, 0, .03f, F + 2.7f, F + 2.84f ); }
	B( "oxide" ); foreach ( var (a0, a1) in new[] { (0f, 4.46f), (7.14f, 15.46f), (18.14f, LP) } ) { OB( part, PLAIN, a0, a1, 0, .03f, F, F + 1.1f ); OB( part, PLAIN, a0, a1, 0, .06f, F + 1.1f, F + 1.16f ); }
	var box = Fr( xl + 1.3f, -161.2f, 1, 0 ); B( "base" ); OB( box, WOOD, 0, 4.2f, -.7f, 0, F, F + 1.02f ); OB( box, WOOD, -.05f, 4.25f, -.75f, .06f, F + 1.02f, F + 1.07f ); B( "oxide" ); for ( int i = 0; i < 4; i++ ) OB( box, PLAIN, .12f + i * 1.02f, 1.02f + i * 1.02f, 0, .015f, F + .15f, F + .9f ); Put( S + "shop/cash_register/cash_register.vmdl", At( box, 2.1f, -.35f, F + 1.07f ), 180, root ); Board( part, 11.3f, .1f, F + 2.45f, 2.6f, .5f, "menu", new Color( .95f, .88f, .7f ), ("TICKETS", 0, .22f) );
	foreach ( float y in new[] { -168.5f, -150f } ) Put( S + "home/upholstered_sofa/upholstered_sofa.vmdl", V3( xl + .75f, y, F ), 0, root ); foreach ( float y in new[] { -167f, -159.2f, -151.4f } ) Troffer( -241.8f, y, C1, false );
	// auditorium: wainscot, pilasters, ceiling beams, stage with proscenium and curtains
	float xi = x0 + T, LA = xl - .1f - xi; var iS = Fr( xl - .1f, y0 + T, 0, 1 ); B( "base" ); foreach ( var (a0, a1) in new[] { (0f, 3f), (4.6f, LA) } ) { OB( iS, WOOD, a0, a1, 0, .03f, F, F + 1.25f ); OB( iS, WOOD, a0, a1, 0, .06f, F + 1.25f, F + 1.32f ); }
	B( "cream" ); foreach ( float a in new[] { .3f, 6f, 11.2f, LA - .3f } ) OB( iS, PLASTER, a - .25f, a + .25f, 0, .18f, F, CA ); foreach ( float y in new[] { -166.5f, -162f, -157.5f } ) OB( Fr( xi, y, 0, -1 ), PLASTER, 0, LA, -.2f, .2f, CA - .45f, CA ); foreach ( float y in new[] { -162f, -157.5f } ) { OB( Fr( xi, y, 1, 0 ), PLASTER, -.25f, .25f, 0, .18f, F, CA - .45f ); }
	var stg = Fr( xi, -152.4f, 0, -1 ); B( "base" ); OB( stg, BOARDS, 0, LA, -4.6f, 0, F, F + 1 ); OB( stg, WOOD, 0, LA, 0, .05f, F + .9f, F + 1.005f ); foreach ( float a in new[] { 4.2f, LA - 5.7f } ) for ( int i = 0; i < 4; i++ ) OB( stg, WOOD, a, a + 1.5f, .05f + i * .28f, .05f + (i + 1) * .28f, F, F + .8f - i * .2f );
	B( "cream" ); foreach ( var (a0, a1) in new[] { (0f, 1.7f), (LA - 1.7f, LA) } ) OB( stg, PLASTER, a0, a1, -.5f, 0, F + 1f, CA ); OB( stg, PLASTER, 1.7f, LA - 1.7f, -.5f, 0, F + 6.8f, CA ); B( "base" ); foreach ( var (a0, a1) in new[] { (1.5f, 1.7f), (LA - 1.7f, LA - 1.5f) } ) OB( stg, WOOD, a0, a1, 0, .08f, F + 1, F + 6.8f ); OB( stg, WOOD, 1.5f, LA - 1.5f, 0, .08f, F + 6.8f, F + 7f );
	B( "oxide" ); foreach ( var (a0, a1) in new[] { (1.7f, 3.9f), (LA - 3.9f, LA - 1.7f) } ) for ( int i = 0; i < 14; i++ ) { float a = a0 + (a1 - a0) * i / 14, b = a0 + (a1 - a0) * (i + 1) / 14, d = i % 2 == 0 ? -.75f : -.92f, e = i % 2 == 0 ? -.92f : -.75f; FQ( stg, PLAIN, V3( a, d, F + 1.03f ), V3( b, e, F + 1.03f ), V3( b, e, F + 7.6f ), V3( a, d, F + 7.6f ) ); FQ( stg, PLAIN, V3( b, e - .02f, F + 1.03f ), V3( a, d - .02f, F + 1.03f ), V3( a, d - .02f, F + 7.6f ), V3( b, e - .02f, F + 7.6f ) ); }
	for ( int i = 0; i < 40; i++ ) { float a = 1.7f + (LA - 3.4f) * i / 40, b = 1.7f + (LA - 3.4f) * (i + 1) / 40, d = i % 2 == 0 ? -.62f : -.7f, e = i % 2 == 0 ? -.7f : -.62f; FQ( stg, PLAIN, V3( a, d, F + 5.9f ), V3( b, e, F + 5.9f ), V3( b, e, F + 7.4f ), V3( a, d, F + 7.4f ) ); }
	foreach ( float x in new[] { -260f, -254.7f, -249.4f } ) foreach ( float y in new[] { -168.6f, -164.2f, -159.8f, -155.2f } ) Troffer( x, y, CA, false );
	// roof: stage tower and plant
	foreach ( var (f, l) in new[] { (Fr( x0 + .6f, -153f, 0, -1 ), 16.6f), (Fr( x0 + 17.2f, -153f, 1, 0 ), 5f), (Fr( x0 + 17.2f, -148f, 0, 1 ), 16.6f), (Fr( x0 + .6f, -148f, -1, 0 ), 5f) } ) Wall( f, l, R, R + 3.4f, .25f, BRICK_OLD, null, "soot", "soot" ); B( "base" ); Top( BITUMEN, x0 + .6f, x0 + 17.2f, -153, -148, R + 3.42f ); Coping( new Vector2[] { new( x0 + .6f, -153 ), new( x0 + 17.2f, -153 ), new( x0 + 17.2f, -148 ), new( x0 + .6f, -148 ) }, R + 3.4f, "greystone", TRIM, .25f, .06f, true );
	Put( "aircon_unit_large_64x64_a", V3( -254f, -160f, R ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -250.5f, -160f, R ), 0, root ); Vents( R, (1, -259f, -165f), (4, -244f, -163f), (2, -246f, -156f) );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= W: Union Motor Works, x -259.9..-237.5, y -147.5..-126, single storey =================
{
	bld = "W"; const float x0 = -259.9f, x1 = -237.5f, y0 = -147.5f, y1 = -126f, F = 43.18f, C = 48.6f, R = 49.1f, P = 50f, T = .3f; var east = Fr( x1, y0, 1, 0 ); var west = Fr( x0, y1, -1, 0 ); var south = Fr( x0, y0, 0, -1 ); var north = Fr( x1, y1, 0, 1 ); float L = y1 - y0, LX = x1 - x0; var bays = new[] { 5.9f, 11.2f, 16.5f };
	Wall( east, L, 42.4f, P, T, WALLTILE, SMOOTH, "white", "cwall", bays.Select( a => (a, a + 4.2f, F, F + 4) ).Append( (.7f, 4.7f, F, F + 3f) ).ToArray() ); Wall( west, L, 42.4f, P, T, BRICK_OLD, SMOOTH, "soot", "cwall", (19.7f - HW, 19.7f + HW, F, F + DH) ); Wall( south, LX, 42.4f, P, T, BRICK_OLD, SMOOTH, "soot", "cwall" ); Wall( north, LX, 42.4f, P, T, BRICK_OLD, SMOOTH, "soot", "cwall" );
	Coping( new Vector2[] { new( x0, y0 ), new( x1, y0 ), new( x1, y1 ), new( x0, y1 ) }, P, "alu", METAL, T, .06f, true ); foreach ( float a in bays ) { Roller( east, a, a + 4.2f, F, 4, .55f, "green" ); B( "yellow" ); }
	foreach ( float a in new[] { 5.45f, 10.65f, 15.95f, 21.15f } ) Tube( METAL, At( east, a, .32f, F - .1f ), At( east, a, .32f, F + .95f ), .08f, -1, 12 ); for ( int i = 0; i < 3; i++ ) Text( (i + 1).ToString(), At( east, bays[i] + 2.1f, .02f, 47.62f ), east.n, .3f, new Color( .06f, .13f, .1f ) );
	Shop( east, .7f, 4.7f, F, F + 3, 3.3f, 4.62f, 0, .7f, "green", WALLTILE, "white", 46.3f, 100 );
	B( "green" ); OB( east, PLAIN, 0, L, 0, .05f, 47.95f, 48.12f ); OB( east, PLAIN, 0, L, 0, .05f, 48.2f, 48.26f ); OB( east, PLAIN, 0, L, 0, .05f, 49.55f, 49.72f ); B( "white" ); OB( east, PLASTER, .3f, 5.1f, 0, 1.3f, 46.35f, 46.5f ); B( "green" ); OB( east, PLAIN, .28f, 5.12f, 1.3f, 1.34f, 46.32f, 46.53f );
	Text( "UNION MOTOR WORKS", At( east, 13.2f, .02f, 48.9f ), east.n, .55f, new Color( .5f, .06f, .04f ), "Poppins", 800 ); Text( "OFFICE", At( east, 2.7f, 1.352f, 46.425f ), east.n, .1f, new Color( .95f, .9f, .8f ) );
	// corner pylon with a stacked sign
	B( "cream" ); OB( east, PLASTER, 5.0f, 5.35f, 0, 1f, 46.6f, 53.4f ); B( "green" ); OB( east, PLAIN, 4.96f, 5.39f, 0, 1.05f, 53.4f, 53.55f ); for ( int i = 0; i < 5; i++ ) foreach ( int s in new[] { -1, 1 } ) Text( "MOTOR"[i].ToString(), At( east, 5.175f + s * .19f, .52f, 52.8f - i * .85f ), east.u * s, .5f, new Color( .5f, .06f, .04f ), "Poppins", 800 );
	// interior: one clear workshop, glazed office by the door
	B( "conc" ); Top( CONCR, x0 + .02f, x1 - .02f, y0 + .02f, y1 - .02f, F ); B( "cwall" ); Under( SMOOTH, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, C ); B( "base" ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, R );
	B( "greystone" ); foreach ( float y in new[] { -142.2f, -136.85f, -131.5f } ) { IBeam( METAL, V3( x0 + T, y, C - .28f ), V3( x1 - T, y, C - .28f ), Vector3.Up, .5f, .24f ); foreach ( float x in new[] { x0 + T + .15f, x1 - T - .15f } ) if ( x < -240 || y > -142 ) IBeam( METAL, V3( x, y, F ), V3( x, y, C - .5f ), Vector3.Right, .26f, .24f ); }
	Wall( Fr( -242.2f, -142.6f, -1, 0 ), 4.65f, F - .05f, C, .2f, SMOOTH, SMOOTH, "cwall", "cwall", (3.4f - HW, 3.4f + HW, F, F + DH), (.4f, 2.3f, F + 1, F + 2.4f) ); Wall( Fr( x1 - T + .05f, -142.6f, 0, 1 ), 4.4f, F - .05f, C, .2f, SMOOTH, SMOOTH, "cwall", "cwall", (.8f, 3.5f, F + 1, F + 2.4f) ); Grid( Fr( -242.2f, -142.6f, -1, 0 ), .4f, 2.3f, F + 1, F + 2.4f, "green", 2, 1, .08f ); Grid( Fr( x1 - T + .05f, -142.6f, 0, 1 ), .8f, 3.5f, F + 1, F + 2.4f, "green", 3, 1, .08f );
	DoorAt( -242.1f, -146f, F, 0, "wooden_door_01d", WFRAME, -95 ); B( "base" ); Under( CEIL, -242.1f, x1 - .1f, y0 + .1f, -142.7f, F + 3.25f ); Put( "modern_shelving_wall_a1", V3( -241.95f, -143.5f, F ), 0, root );
	B( "paint" ); foreach ( float a in bays ) foreach ( float e in new[] { -.25f, 4.4f } ) Top( PLAIN, x1 - 9f, x1 - 1.2f, y0 + a + e, y0 + a + e + .1f, F + .004f ); foreach ( float x in new[] { -254.8f, -247.5f } ) foreach ( float y in new[] { -145f, -139.5f, -134.2f, -128.7f } ) Troffer( x, y, C, false ); foreach ( float y in new[] { -139.5f, -134.2f, -128.7f } ) Troffer( -240.6f, y, C, false ); Troffer( -239.9f, -145, F + 3.25f, false );
	Skirt( Fr( x0 + T, y0 + T, 1, 0 ), 2.6f, L - .6f, F, "green" ); DoorAt( x0 + T / 2, y1 - 19.7f, F, 0, METALDOOR, MFRAME, 0, new Color( .35f, .42f, .4f ) ); Put( S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", V3( x0 + T + .1f, -142.9f, F + .8f ), 0, root ); Put( "consumerunit", V3( x0 + T, -141.2f, F + 1.7f ), 0, root );
	foreach ( float x in new[] { -254.5f, -248.7f, -242.9f } ) Skylight( x, -134f, R ); Put( "aircon", V3( -256f, -142f, R ), 0, root ); Vents( R, (1, -250f, -143f), (3, -245f, -128.5f) ); Downpipe( Fr( x0, y1, -1, 0 ), 21.1f, 43.1f, 49 );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= O: Canal House, 1960s offices, six storeys, x -259.9..-237.5, y -126..-99.5 =================
{
	bld = "O"; const float x0 = -259.9f, x1 = -237.5f, y0 = -126f, y1 = -99.5f, F = 43.2f, L2 = 47.7f, H = 3.5f, R = 65.2f, P = 66.1f, T = .3f; var east = Fr( x1, y0, 1, 0 ); var west = Fr( x0, y1, -1, 0 ); var south = Fr( x0, y0, 0, -1 ); var north = Fr( x1, y1, 0, 1 ); float LE = y1 - y0, LN = x1 - x0;
	(float, float, float, float)[] Bands( float l ) => Enumerable.Range( 0, 5 ).Select( k => (.8f, l - .8f, L2 + k * H + .95f, L2 + k * H + 3f) ).ToArray();
	Wall( east, LE, 42.4f, P, T, PLASTER, SMOOTH, "conc", "cwall", Bands( LE ).Append( (1.2f, LE - 1.2f, F, 46.9f) ).ToArray() ); Wall( north, LN, 42.4f, P, T, PLASTER, SMOOTH, "conc", "cwall", Bands( LN ).Append( (1.2f, LN - 1.2f, F, 46.9f) ).ToArray() );
	var so = new List<(float, float, float, float)>(); var wo = so.ToList(); for ( int k = 1; k < 5; k++ ) { float z = L2 + k * H + .95f; foreach ( float a in new[] { 4.5f, 11.2f, 17.9f } ) so.Add( (a - 1, a + 1, z, z + 1.7f) ); if ( k > 2 ) foreach ( float a in new[] { 4.5f, 10.3f, 16.2f, 22f } ) wo.Add( (a - 1, a + 1, z, z + 1.7f) ); }
	Wall( south, LN, 42.4f, P, T, PLASTER, SMOOTH, "conc", "cwall", so.ToArray() ); Wall( west, LE, 42.4f, P, T, PLASTER, SMOOTH, "conc", "cwall", wo.ToArray() ); foreach ( var (f, l) in new[] { (south, so), (west, wo) } ) foreach ( var (a0, a1, z, zt) in l ) { Win( f, a0, a1, z, zt, "alu", DARKGLASS, 2, true, .1f ); B( "conc" ); OB( f, TRIM, a0 - .06f, a1 + .06f, -.1f, .06f, z - .1f, z ); }
	Coping( new Vector2[] { new( x0, y0 ), new( x1, y0 ), new( x1, y1 ), new( x0, y1 ) }, P, "alu", METAL, T, .06f, true );
	foreach ( var (f, l) in new[] { (east, LE), (north, LN) } )
	{	// precast fins, teal spandrels, glazing with blinds at mixed heights
		int n = (int)MathF.Round( (l - 1.6f) / 1.5f ); float w = (l - 1.6f) / n;
		for ( int k = 0; k < 5; k++ )
		{
			float z = L2 + k * H, z0 = z + .95f, z1 = z + 3f; B( "alu" ); OB( f, PLAIN, .8f, l - .8f, -.25f, -.12f, z0, z0 + .06f ); OB( f, PLAIN, .8f, l - .8f, -.25f, -.12f, z1 - .06f, z1 ); OB( f, PLAIN, .8f, l - .8f, -.24f, -.14f, z0 + .55f, z0 + .6f ); B( "glass" ); OB( f, k == 0 ? GLASS : DARKGLASS, .8f, l - .8f, -.2f, -.194f, z0 + .06f, z1 - .06f );
			if ( k > 0 ) { B( "void" ); FQ( f, PLAIN, V3( .8f, -.3f, z0 ), V3( l - .8f, -.3f, z0 ), V3( l - .8f, -.3f, z1 ), V3( .8f, -.3f, z1 ) ); B( "blind" ); for ( int i = 0; i < n; i++ ) { int h = (i * 7 + k * 5 + (int)l * 3) % 11; float dr = h < 5 ? 0 : (h - 4) * .3f; if ( dr > 0 ) OB( f, PLAIN, .8f + i * w + .1f, .8f + (i + 1) * w - .1f, -.19f, -.186f, z1 - .06f - MathF.Min( dr, 1.9f ), z1 - .06f ); } }
			B( "teal" ); OB( f, PLAIN, .8f, l - .8f, 0, .03f, z1 + .06f, z + H + .9f > P - .7f ? R + .1f : z + H + .9f ); if ( k == 0 ) OB( f, PLAIN, .8f, l - .8f, 0, .03f, 47.4f, z0 - .05f ); B( "conc" ); OB( f, TRIM, .8f, l - .8f, -.12f, .09f, z0 - .05f, z0 + .02f );
		}
		B( "conc" ); for ( int i = 0; i <= n; i++ ) { float a = .8f + i * w; OB( f, PLASTER, a - .09f, a + .09f, -.18f, .42f, 47.35f, P - .2f ); }
	}
	B( "conc" ); OB( east, PLASTER, 0, LE, 0, 1.3f, 47.05f, 47.35f ); OB( north, PLASTER, -1.3f, LN, 0, 1.3f, 47.05f, 47.35f ); B( "emit" ); for ( float a = 1.6f; a < LE; a += 2.4f ) OB( east, EMIT, a - .09f, a + .09f, .6f, .78f, 47.04f, 47.052f ); for ( float a = 1.4f; a < LN; a += 2.4f ) OB( north, EMIT, a - .09f, a + .09f, .6f, .78f, 47.04f, 47.052f );
	Shop( east, 1.2f, LE - 1.2f, F, 46.9f, 11.9f, 14.6f, 1.4f, 0, "alu", STONE, "greystone", 47.2f, 100 ); Shop( north, 1.2f, LN - 1.2f, F, 46.9f, 9.8f, 12.5f, 1.2f, 0, "alu", STONE, "greystone", 47.2f, 100 );
	Text( "CANAL HOUSE", At( east, 13.25f, 1.32f, 47.2f ), east.n, .17f, new Color( .1f, .1f, .1f ) ); Text( "CANAL HOUSE", At( north, 11.15f, 1.32f, 47.2f ), north.n, .17f, new Color( .1f, .1f, .1f ) ); foreach ( int i in Enumerable.Range( 0, 11 ) ) if ( i != 5 ) Text( "CANAL HOUSE"[i].ToString(), At( north, 6.2f + i * 1.05f, -.6f, P + 1.35f ), north.n, .95f, new Color( .86f, .2f, .1f ) );
	B( "black" ); foreach ( float z in new[] { P + .55f, P + 2.1f } ) Bar( METAL, At( north, 5.5f, -.72f, z ), At( north, 17.4f, -.72f, z ), .06f, .06f ); for ( float a = 5.6f; a < 17.5f; a += 2.35f ) { Bar( METAL, At( north, a, -.72f, R ), At( north, a, -.72f, P + 2.15f ), .06f, .06f ); Bar( METAL, At( north, a, -2.2f, R ), At( north, a, -.75f, P + 1.9f ), .05f, .05f ); }
	// floors, core stair to the open first floor, lifts
	const float xi0 = x0 + T, cx = xi0 + 3.5f, ys = -122f, yn = -117.35f, rise = 4.5f / 26, tr = .28f, run = 12 * tr, zl = F + 13 * rise;
	B( "lime" ); Top( CONCR, x0 + .02f, x1 - .02f, y0 + .02f, y1 - .02f, F ); B( "conc" ); Holed( ( a, b, c, d ) => Top( CONCR, a, b, c, d, L2 ), x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, x0 + .1f, cx + .1f, ys, yn + .1f ); B( "base" ); Holed( ( a, b, c, d ) => Under( CEIL, a, b, c, d, 47.25f ), x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, x0 + .1f, cx + .1f, ys, yn + .1f ); Under( CEIL, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, L2 + 3.05f ); Top( BITUMEN, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, R );
	B( "conc" ); FQ( Fr( cx, ys, 0, 1 ), TRIM, V3( -.1f, 0, 47.25f ), V3( 3.7f, 0, 47.25f ), V3( 3.7f, 0, L2 ), V3( -.1f, 0, L2 ) );
	foreach ( var (z, zt) in new[] { (F, L2 - .02f), (L2, L2 + 3.05f) } ) { Wall( Fr( cx + .1f, y0 + T - .05f, 1, 0 ), yn - y0 - T + .25f, z - .02f, zt, .2f, SMOOTH, SMOOTH, "teal2", "cwall", (1.9f - HW, 1.9f + HW, z, z + DH) ); DoorAt( cx, y0 + T - .05f + 1.9f, z, 0, "metaldoor03a", MFRAME, 95 ); Wall( Fr( cx + .1f, yn + .2f, 0, 1 ), cx - xi0 + .15f, z - .02f, zt, .2f, SMOOTH, SMOOTH, "teal2", "cwall" ); }
	Flight( Fr( xi0, ys, 0, -1 ), 0, 1.65f, F, 13, rise, tr, CONCR, "conc" ); Flight( Fr( cx - .1f, ys + run, 0, 1 ), 0, 1.65f, zl, 13, rise, tr, CONCR, "conc" ); B( "conc" ); OB( Fr( xi0, yn, 0, -1 ), CONCR, 0, cx - .1f - xi0, 0, yn - ys - run, zl - .2f, zl - .001f );
	B( "black" ); Rail( V3( xi0 + 1.69f, ys, F + rise * .5f ), V3( xi0 + 1.69f, ys + run, zl - rise * .5f ), 1f, .28f ); Rail( V3( cx - 1.79f, ys + run, zl + rise * .5f ), V3( cx - 1.79f, ys, L2 - rise * .5f ), 1f, .28f ); Rail( V3( xi0, ys - .04f, L2 ), V3( xi0 + 1.7f, ys - .04f, L2 ) );
	var lift = Fr( cx, yn + .2f, 0, 1 ); B( "alu" ); foreach ( var (z, h) in new[] { (F, 2.2f), (L2, 2.2f) } ) { OB( lift, METAL, .75f, .87f, 0, .05f, z, z + h + .12f ); OB( lift, METAL, 2.63f, 2.75f, 0, .05f, z, z + h + .12f ); OB( lift, METAL, .87f, 2.63f, 0, .05f, z + h, z + h + .12f ); OB( lift, METAL, .87f, 1.745f, 0, .02f, z, z + h ); OB( lift, METAL, 1.755f, 2.63f, 0, .02f, z, z + h ); } Text( "LIFT OUT OF SERVICE", At( lift, 1.75f, .03f, F + 1.55f ), lift.n, .05f, new Color( .5f, .05f, .04f ) );
	foreach ( var (z, zt) in new[] { (F, 47.25f), (L2, L2 + 3.05f) } ) foreach ( float x in new[] { -251.5f, -244f } ) foreach ( float y in new[] { -118.2f, -108.2f } ) { B( "conc" ); Tube( SMOOTH, V3( x, y, z ), V3( x, y, zt ), .27f, -1, 18, false ); B( "black" ); Tube( PLAIN, V3( x, y, z ), V3( x, y, z + .12f ), .285f, -1, 18 ); }
	foreach ( float z in new[] { 47.25f, L2 + 3.05f } ) foreach ( float x in new[] { -253.6f, -247.7f, -241f } ) foreach ( float y in new[] { -122.8f, -113.2f, -103.6f } ) Troffer( x, y, z, false ); Troffer( -257.8f, -124f, 47.25f, false ); Troffer( -257.8f, -124f, L2 + 3.05f, false ); Board( Fr( cx + .1f, y0 + T, 1, 0 ), 6f, .1f, F + 2f, 1.5f, .9f, "menu", new Color( .92f, .92f, .88f ), ("CANAL HOUSE", .26f, .11f), ("1  OPEN PLAN SUITE", 0, .07f), ("2  OPEN PLAN SUITE", -.18f, .07f) );
	// roof plant room
	foreach ( var (f, l) in new[] { (Fr( -256.5f, -120, 0, -1 ), 8f), (Fr( -248.5f, -120, 1, 0 ), 9f), (Fr( -248.5f, -111, 0, 1 ), 8f), (Fr( -256.5f, -111, -1, 0 ), 9f) } ) { Wall( f, l, R, R + 3.2f, .2f, PLASTER, null, "conc", "conc" ); B( "alu" ); for ( float z = R + 1; z < R + 2.4f; z += .16f ) OB( f, METAL, l * .25f, l * .75f, 0, .06f, z, z + .05f ); } B( "base" ); Top( BITUMEN, -256.5f, -248.5f, -120, -111, R + 3.22f ); Coping( new Vector2[] { new( -256.5f, -120 ), new( -248.5f, -120 ), new( -248.5f, -111 ), new( -256.5f, -111 ) }, R + 3.2f, "alu", METAL, .2f, .06f, true );
	Put( "aircon_unit_large_64x64_a", V3( -243.5f, -118, R ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -243.5f, -112.5f, R ), 0, root ); Vents( R, (1, -245f, -123f), (2, -240f, -106f) );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= M: Canal Street Market Hall, clear-span shed for player building, x -292..-260, y -144..-99.5 =================
{
	bld = "M"; const float x0 = -292f, x1 = -260f, y0 = -144f, y1 = -99.5f, F = 43.17f, E = 51.7f, rh = 5.5f, T = .4f, xm = -276f; var north = Fr( x1, y1, 0, 1 ); var south = Fr( x0, y0, 0, -1 ); var west = Fr( x0, y1, -1, 0 ); var east = Fr( x1, y0, 1, 0 ); float LY = y1 - y0;
	var gn = new[] { (2.6f, 8.8f, F + 1.3f, F + 6.4f), (23.2f, 29.4f, F + 1.3f, F + 6.4f) }; var gs = new[] { (16.4f, 21.4f, F + 1.5f, F + 5.8f), (24.4f, 29.4f, F + 1.5f, F + 5.8f) }; var gw = new[] { 26.6f, 32.7f, 38.8f }.Select( a => (a, a + 3.8f, F + 2f, F + 6.2f) ).ToArray();
	Wall( north, 32, 42.4f, E, T, BRICK_B, BRICK_C, "base", "cwall", gn.Append( (12.75f, 19.25f, F, F + 5f) ).Append( (10.75f - HW, 10.75f + HW, F, F + DH) ).Append( (21.25f - HW, 21.25f + HW, F, F + DH) ).ToArray() ); Wall( south, 32, 42.4f, E, T, BRICK_OLD, BRICK_C, "soot", "cwall", gs.Append( (8f, 14f, F, F + 4.8f) ).Append( (4f - HW, 4f + HW, F, F + DH) ).ToArray() ); Wall( west, LY, 42.4f, E, T, BRICK_OLD, BRICK_C, "soot", "cwall", gw ); Wall( east, LY, 42.4f, E, T, BRICK_OLD, BRICK_C, "soot", "cwall" );
	foreach ( var (a0, a1, z0, z1) in gn ) { Grid( north, a0, a1, z0, z1, "green", 6, 6, .24f ); Arch( north, BRICK_B, "base", TRIM, "stone", a0, a1, z1, 1.5f, T ); B( "stone" ); OB( north, TRIM, a0 - .15f, a1 + .15f, -.2f, .12f, z0 - .16f, z0 ); } foreach ( var (a0, a1, z0, z1) in gs ) { Grid( south, a0, a1, z0, z1, "green", 5, 5, .24f ); B( "greystone" ); OB( south, TRIM, a0 - .15f, a1 + .15f, -.2f, .1f, z0 - .16f, z0 ); OB( south, TRIM, a0 - .15f, a1 + .15f, -.02f, .04f, z1, z1 + .3f ); } foreach ( var (a0, a1, z0, z1) in gw ) { Grid( west, a0, a1, z0, z1, "green", 4, 5, .24f ); B( "greystone" ); OB( west, TRIM, a0 - .12f, a1 + .12f, -.2f, .1f, z0 - .16f, z0 ); OB( west, TRIM, a0 - .12f, a1 + .12f, -.02f, .04f, z1, z1 + .3f ); }
	// stepped gables with stone copings
	foreach ( var (f, m, s, c) in new[] { (north, BRICK_B, "base", "stone"), (south, BRICK_OLD, "soot", "greystone") } ) { float zb = E; foreach ( var (a0, a1, zt) in new[] { (0f, 32f, 52.9f), (3.2f, 28.8f, 54.9f), (8.8f, 23.2f, 56.9f), (12.4f, 19.6f, 58.7f) } ) { B( s ); OB( f, m, a0, a1, -T, 0, zb, zt ); B( c ); OB( f, TRIM, a0 - .07f, a1 + .07f, -T - .08f, .1f, zt, zt + .14f ); zb = zt + .14f; } }
	B( "base" ); foreach ( float a in new[] { .4f, 9.35f, 22.65f, 31.6f } ) OB( north, BRICK_B, a - .36f, a + .36f, 0, .22f, F - .5f, 52.4f ); B( "stone" ); foreach ( float a in new[] { .4f, 9.35f, 22.65f, 31.6f } ) { OB( north, TRIM, a - .44f, a + .44f, 0, .3f, F - .5f, F + .6f ); OB( north, TRIM, a - .44f, a + .44f, 0, .3f, 52.4f, 52.62f ); } foreach ( var (a0, a1) in new[] { (12.15f, 12.75f), (19.25f, 19.85f) } ) OB( north, TRIM, a0, a1, -.1f, .16f, F - .2f, F + 5.02f ); OB( north, TRIM, 12.05f, 19.95f, -.1f, .24f, F + 5.02f, F + 5.6f ); OB( north, TRIM, 11.9f, 20.1f, -.05f, .4f, F + 5.6f, F + 5.75f );
	B( "cream" ); OB( north, PLAIN, 9.72f, 22.28f, 0, .07f, 50.35f, 51.55f ); B( "stone" ); foreach ( float z in new[] { 50.25f, 51.55f } ) OB( north, TRIM, 9.71f, 22.29f, 0, .13f, z, z + .1f ); Text( "CANAL STREET MARKET", At( north, 16, .085f, 50.95f ), north.n, .62f, new Color( .1f, .2f, .15f ), "Georgia" ); Text( "HALL TO LET", At( north, 16, .255f, F + 5.31f ), north.n, .26f, new Color( .3f, .1f, .06f ), "Georgia" ); Text( "1911", At( north, 16, .02f, 57.95f ), north.n, .5f, new Color( .85f, .8f, .7f ), "Georgia" );
	{	// clock
		var c = At( north, 16, 0, 54.4f ); var o = north.n; B( "stone" ); Tube( TRIM, c, c + o * .16f, 1.25f, -1, 28 ); B( "white" ); Tube( PLAIN, c + o * .16f, c + o * .18f, 1.05f, -1, 28 ); B( "black" ); for ( int i = 0; i < 12; i++ ) { float t = i * MathF.PI / 6; var d = north.u * MathF.Sin( t ) + Vector3.Up * MathF.Cos( t ); Bar( PLAIN, c + o * .185f + d * .8f, c + o * .185f + d * .97f, .05f, .01f ); } foreach ( var (t, r) in new[] { (-1.05f, .55f), (.32f, .82f) } ) { var d = north.u * MathF.Sin( t ) + Vector3.Up * MathF.Cos( t ); Bar( PLAIN, c + o * .2f - d * .12f, c + o * .2f + d * r, .06f, .02f ); }
	}
	Roller( north, 12.75f, 19.25f, F, 5, .6f, "green" ); Roller( south, 8, 14, F, 4.8f, .6f, "green" ); Ramp( south, 7.8f, 14.2f, 43.02f, F, 1.2f ); Ramp( south, 3.2f, 4.8f, 43.02f, F, .8f ); foreach ( float a in new[] { 7.55f, 14.45f } ) { B( "yellow" ); Tube( METAL, At( south, a, .4f, 42.9f ), At( south, a, .4f, 44.1f ), .09f, -1, 12 ); } foreach ( float a in new[] { 12.45f, 19.55f } ) { B( "darkpipe" ); Lathe( METAL, At( north, a, .42f, 43.12f ), 12, (.14f, 0), (.14f, .1f), (.1f, .12f), (.08f, .85f), (.11f, .88f), (.02f, 1f) ); }
	DoorAt( x1 - 10.75f, y1 - T / 2, F, 90, METALDOOR, MFRAME, -100, new Color( .12f, .22f, .17f ) ); DoorAt( x1 - 21.25f, y1 - T / 2, F, 90, METALDOOR, MFRAME, 0, new Color( .12f, .22f, .17f ) ); DoorAt( x0 + 4, y0 + T / 2, F, 90, METALDOOR, MFRAME, 0, new Color( .3f, .32f, .32f ) ); Text( "MARKET HALL  LOADING", At( south, 11, .02f, F + 5.3f ), south.n, .24f, new Color( .85f, .82f, .74f ) );
	Put( S + "street/security_light/security_light.vmdl", At( south, 15.4f, 0, 47.9f ), 180, root ); foreach ( float a in new[] { 25.4f, 44.1f } ) Downpipe( west, a, 43.1f, 51.4f );
	// roof: corrugated slopes with patent glazing in every bay
	const int nb = 6; float by0 = y0 + T, bw = (y1 - y0 - 2 * T) / nb, W = 16.15f; Vector3 RP( int s, float t, float y, float dz ) => V3( xm + s * W * (1 - t), y, E + .12f + rh * t + dz );
	void Slope( string m, int s, float t0, float t1, float ya, float yb, float dz, bool up ) { var q = new[] { RP( s, t0, ya, dz ), RP( s, t0, yb, dz ), RP( s, t1, yb, dz ), RP( s, t1, ya, dz ) }; Face( m, (s > 0) == up ? q : q.Reverse().ToArray() ); }
	foreach ( int s in new[] { -1, 1 } ) for ( int i = 0; i < nb; i++ )
	{
		float ya = by0 + i * bw, yb = ya + bw, ga = ya + 1.5f, gb = yb - 1.5f; foreach ( var (t0, t1, a, b) in new[] { (0f, .42f, ya, yb), (.74f, 1f, ya, yb), (.42f, .74f, ya, ga), (.42f, .74f, gb, yb) } ) { B( "slate" ); Slope( CORR, s, t0, t1, a, b, 0, true ); B( "cream" ); Slope( BOARDS, s, t0, t1, a, b, -.12f, false ); }
		B( "glass" ); Slope( GLASS, s, .42f, .74f, ga, gb, 0, true ); B( "alu" ); for ( int j = 0; j <= 5; j++ ) { float y = ga + (gb - ga) * j / 5; Bar( METAL, RP( s, .42f, y, -.03f ), RP( s, .74f, y, -.03f ), .05f, .12f ); } foreach ( float t in new[] { .42f, .74f } ) Bar( METAL, RP( s, t, ga, -.03f ), RP( s, t, gb, -.03f ), .08f, .16f );
	}
	B( "alu" ); Bar( METAL, V3( xm, by0, E + rh + .16f ), V3( xm, y1 - T, E + rh + .16f ), .5f, .08f ); B( "pipe" ); foreach ( int s in new[] { -1, 1 } ) Bar( METAL, V3( xm + s * 16.1f, y0 + .1f, E + .02f ), V3( xm + s * 16.1f, y1 - .1f, E + .02f ), .22f, .16f );
	// steel trusses on brick piers, purlins
	B( "green" ); for ( int i = 1; i < nb; i++ )
	{
		float y = by0 + i * bw, zb = E - .3f; float Zt( float x ) => E - .1f + rh * (1 - MathF.Abs( x - xm ) / W); IBeam( METAL, V3( x0 + T, y, zb ), V3( x1 - T, y, zb ), Vector3.Up, .22f, .2f ); foreach ( int s in new[] { -1, 1 } ) IBeam( METAL, V3( xm + s * 15.6f, y, Zt( xm + 15.6f ) ), V3( xm, y, Zt( xm ) ), Vector3.Up, .24f, .2f );
		for ( int j = 0; j <= 8; j++ ) { float x = xm - 12.48f + j * 3.12f; Bar( METAL, V3( x, y, zb ), V3( x, y, Zt( x ) ), .09f, .09f ); if ( j < 8 ) { float xb = x + 3.12f; if ( j < 4 ) Bar( METAL, V3( xb, y, zb ), V3( x, y, Zt( x ) ), .08f, .08f ); else Bar( METAL, V3( x, y, zb ), V3( xb, y, Zt( xb ) ), .08f, .08f ); } }
	}
	foreach ( int s in new[] { -1, 1 } ) foreach ( float t in new[] { .12f, .27f, .41f, .75f, .88f } ) Bar( METAL, RP( s, t, by0, -.22f ), RP( s, t, y1 - T, -.22f ), .08f, .16f );
	B( "cwall" ); for ( int i = 1; i < nb; i++ ) { float y = by0 + i * bw; OB( Fr( x0 + T, y, 1, 0 ), BRICK_C, -.4f, .4f, 0, .35f, F, E - .42f ); OB( Fr( x1 - T, y, -1, 0 ), BRICK_C, -.4f, .4f, 0, .35f, F, E - .42f ); }
	B( "conc" ); Top( CONCR, x0 + .02f, x1 - .02f, y0 + .02f, y1 - .02f, F ); B( "green" ); foreach ( var f in new[] { Fr( x0 + T, y0 + T, 1, 0 ), Fr( x1 - T, y1 - T, -1, 0 ) } ) OB( f, PLAIN, 0, LY - 2 * T, 0, .012f, F, F + 1.3f );
	for ( int i = 0; i < 4; i++ ) foreach ( float x in new[] { -284f, -268f } ) { float y = by0 + bw * (1 + i * 4f / 3), zp = 49.4f; y = by0 + bw * (i + 1) + (i > 1 ? bw : 0); Put( "pendant_light", V3( x, y, zp ), 0, root, 2.2f, null, false ); B( "cord" ); Tube( METAL, V3( x, y, zp ), V3( x, y, E - .4f ), .012f, -1, 6, false ); B( "emit" ); Lathe( EMIT, V3( x, y, zp - .56f ), 8, (.03f, 0), (.09f, .06f), (.05f, .14f) ); }
	Put( "electricalindustrialpanel1", V3( x1 - T, -141.5f, F + 1.4f ), 180, root ); Put( S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", V3( x1 - T - .1f, -140.6f, F + .8f ), 180, root ); Put( S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", V3( x1 - T - .1f, -101.5f, F + .8f ), 180, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= H: Canal Court, flats over shops, Civic Avenue and Canal Street, x -320..-292.1, y -124..-99.5 =================
{
	bld = "H"; const float x0 = -320f, x1 = -292.1f, y0 = -124f, y1 = -99.5f, F = 43.2f, L2 = 47.5f, H = 3.2f, E = 57.1f, M = 60f, T = .35f, C = 46.95f, SZ = 46.4f; var west = Fr( x0, y1, -1, 0 ); var north = Fr( x1, y1, 0, 1 ); var south = Fr( x0, y0, 0, -1 ); var east = Fr( x1, y0, 1, 0 ); float LW = y1 - y0, LN = x1 - x0; const string BS = "sagebrick";
	var ow = new[] { 5.2f, 19.3f }; var on = new[] { 6f, 21.9f }; List<(float, float, float, float)> Ups( params float[] at ) { var l = new List<(float, float, float, float)>(); for ( int k = 0; k < 3; k++ ) foreach ( float a in at ) l.Add( (a - .55f, a + .55f, L2 + k * H + .75f, L2 + k * H + 2.55f) ); return l; }
	var uw = Ups( 1.8f, 9.3f, 12.25f, 15.2f, 22.7f ); var un = Ups( 1.8f, 10.4f, 13.95f, 17.5f, 26.1f ); var us = Ups( 3f, 8.2f, 13.4f, 18.6f, 23.8f );
	Wall( west, LW, 42.4f, E, T, BRICK_C, SMOOTH, BS, "cwall", uw.Append( (.9f, 10.9f, F, SZ) ).Append( (13.6f, 23.6f, F, SZ) ).ToArray() ); Wall( north, LN, 42.4f, E, T, BRICK_C, SMOOTH, BS, "cwall", un.Append( (.9f, 9.1f, F, SZ) ).Append( (11.3f, 13.5f, F, SZ) ).Append( (16.4f, 27f, F, SZ) ).ToArray() ); Wall( south, LN, 42.4f, E, T, BRICK_OLD, SMOOTH, "soot", "cwall", us.Append( (5f, 8.4f, F, F + 3.2f) ).Append( (18.4f - HW, 18.4f + HW, F, F + DH) ).ToArray() ); Wall( east, LW, 42.4f, E, T, BRICK_OLD, SMOOTH, "soot", "cwall" );
	foreach ( var (f, l, st) in new[] { (west, uw, "lime"), (north, un, "lime"), (south, us, "greystone") } ) foreach ( var (a0, a1, z, zt) in l ) { Win( f, a0, a1, z, zt, "white", DARKGLASS ); SillLintel( f, a0, a1, z, zt, st, TRIM, .22f, .1f, st == "lime" ); }
	// canted bays through three floors
	void Oriel( (Vector3 o, Vector3 u, Vector3 n) f, float a )
	{
		const float hw = 1.5f, fw = .85f, dp = .75f; float cl = MathF.Sqrt( (hw - fw) * (hw - fw) + dp * dp ), zb = L2 + .35f, zt = E - .7f; var p = new[] { At( f, a - hw, 0, 0 ), At( f, a - fw, dp, 0 ), At( f, a + fw, dp, 0 ), At( f, a + hw, 0, 0 ) };
		(Vector3 o, Vector3 u, Vector3 n) Side( int i ) { var u = (p[i + 1] - p[i]).Normal; return (p[i], u, V3( u.y, -u.x, 0 )); }
		for ( int i = 0; i < 3; i++ )
		{
			var s = Side( i ); float l = (p[i + 1] - p[i]).Length; var ops = new List<(float, float, float, float)>(); for ( int k = 0; k < 3; k++ ) ops.Add( (.14f, l - .14f, L2 + k * H + .85f, L2 + k * H + 2.5f) ); Wall( s, l, zb, zt, .2f, PLAIN, null, "lime", "lime", ops.ToArray() );
			foreach ( var (a0, a1, z, z1) in ops ) { Win( s, a0, a1, z, z1, "white", DARKGLASS, i == 1 ? 2 : 1, true, .06f ); B( "lime" ); OB( s, PLAIN, 0, l, 0, .06f, z - .1f, z ); OB( s, PLAIN, .1f, l - .1f, 0, .03f, z - .7f, z - .2f ); }
		}
		B( "lime" ); foreach ( var (z, o) in new[] { (zb, .1f), (zt, .14f) } ) for ( int i = 0; i < 3; i++ ) { var s = Side( i ); OB( s, PLAIN, -.05f, (p[i + 1] - p[i]).Length + .05f, -.05f, o, z - .1f, z + .12f ); }
		Face( PLAIN, p.Select( q => q.WithZ( zt + .1f ) ).ToArray() ); Face( PLAIN, p.Reverse().Select( q => q.WithZ( zb - .02f ) ).ToArray() ); B( "slate" ); var top = At( f, a, 0, E - .15f ); for ( int i = 0; i < 3; i++ ) Face( TILES, new[] { p[i].WithZ( zt + .12f ), p[i + 1].WithZ( zt + .12f ), top } );
	}
	foreach ( float a in ow ) Oriel( west, a ); foreach ( float a in on ) Oriel( north, a );
	var line = new Vector2[] { new( x1, y1 ), new( x0, y1 ), new( x0, y0 ), new( x1, y0 ) }; B( "lime" ); Sweep( TRIM, new Vector2[] { new( 0, 47.24f ), new( .08f, 47.27f ), new( .08f, 47.4f ), new( .18f, 47.46f ), new( .18f, 47.54f ), new( 0, 47.6f ) }, line ); Sweep( TRIM, new Vector2[] { new( 0, E - .5f ), new( .08f, E - .48f ), new( .08f, E - .2f ), new( .4f, E - .1f ), new( .4f, E + .05f ), new( .5f, E + .2f ), new( .5f, E + .27f ), new( -.2f, E + .3f ) }, line, true ); foreach ( var (f, l) in new[] { (west, LW), (north, LN) } ) for ( float a = .3f; a < l; a += .55f ) OB( f, TRIM, a - .07f, a + .07f, .06f, .32f, E - .3f, E - .1f );
	// quoins
	foreach ( var (f, l) in new[] { (west, LW), (north, LN) } ) foreach ( bool r in new[] { false, true } ) for ( int i = 0; i < 24; i++ ) { float w = i % 2 == 0 ? .5f : .32f, z = 47.62f + i * .37f; if ( z > E - .9f ) break; OB( f, TRIM, r ? l - w : 0, r ? l : w, 0, .035f, z, z + .34f ); }
	// mansard with dormers, chimneys
	B( "slate" ); Sweep( TILES, new Vector2[] { new( -.12f, E + .28f ), new( -1.25f, M ) }, line, true ); B( "lime" ); Sweep( TRIM, new Vector2[] { new( -1.25f, M - .05f ), new( -1.12f, M - .05f ), new( -1.12f, M + .1f ), new( -1.4f, M + .12f ) }, line, true ); B( "base" ); Top( BITUMEN, x0 + 1.2f, x1 - 1.2f, y0 + 1.2f, y1 - 1.2f, M + .06f );
	void Dormer( (Vector3 o, Vector3 u, Vector3 n) f, float a )
	{
		var g = Sh( f, a, -.35f ); float z0 = E + .45f, z1 = E + 2.2f; B( "lime" ); OB( g, PLAIN, -.8f, -.6f, -1.3f, 0, z0 - .2f, z1 ); OB( g, PLAIN, .6f, .8f, -1.3f, 0, z0 - .2f, z1 ); OB( g, PLAIN, -.6f, .6f, -.3f, 0, z0 - .2f, z0 ); OB( g, PLAIN, -.9f, .9f, -1.4f, .1f, z1, z1 + .14f ); Win( g, -.6f, .6f, z0, z1, "white", DARKGLASS, 1, true, .08f );
		B( "lime" ); FQ( g, PLAIN, V3( -.9f, .1f, z1 + .14f ), V3( .9f, .1f, z1 + .14f ), V3( 0, .1f, z1 + .62f ) ); B( "slate" ); FQ( g, TILES, V3( .95f, .14f, z1 + .12f ), V3( .95f, -1.9f, z1 + .12f ), V3( 0, -1.9f, z1 + .66f ), V3( 0, .14f, z1 + .66f ) ); FQ( g, TILES, V3( -.95f, -1.9f, z1 + .12f ), V3( -.95f, .14f, z1 + .12f ), V3( 0, .14f, z1 + .66f ), V3( 0, -1.9f, z1 + .66f ) );
	}
	foreach ( float a in new[] { 5.2f, 12.25f, 19.3f } ) Dormer( west, a ); foreach ( float a in new[] { 6f, 13.95f, 21.9f } ) Dormer( north, a );
	foreach ( var (x, y) in new[] { (-316f, -121.6f), (-303f, -121.6f), (-295f, -103.5f) } ) { var f = Fr( x, y, 0, -1 ); B( "soot" ); OB( f, BRICK_OLD, -.9f, .9f, -.35f, .35f, M - 1.5f, M + 2.1f ); B( "greystone" ); OB( f, TRIM, -1f, 1f, -.45f, .45f, M + 2.1f, M + 2.25f ); B( "tank" ); foreach ( float a in new[] { -.55f, 0, .55f } ) Lathe( PLAIN, V3( x + a, y, M + 2.25f ), 10, (.16f, 0), (.12f, .5f), (.15f, .54f), (.15f, .62f) ); }
	Vents( M + .06f, (2, -308f, -110f), (1, -300f, -113f) ); Put( "satellite_dish2", V3( -317f, -118f, M + .06f ), 200, root );
	// shopfronts and residents' entrance
	Shop( west, .9f, 10.9f, F, SZ, 5.0f, 6.8f, 1.1f, .5f, "navy", PLAIN, "navy", C, 100 ); Screen( west, 13.6f, 23.6f, -.18f, F, SZ, .5f, F + 2.5f, 6, "navy", PLAIN, "navy" ); Screen( north, 16.4f, 27f, -.18f, F, SZ, .5f, F + 2.5f, 6, "navy", PLAIN, "navy" ); Shop( north, .9f, 9.1f, F, SZ, 4.1f, 5.9f, 1.1f, .5f, "mustard", PLAIN, "mustard", C, 100 ); Shop( north, 11.3f, 13.5f, F, SZ, 11.3f, 13.5f, 0, 0, "bronze", PLAIN, "bronze", C, 100 );
	Fascia( west, .55f, 11.25f, F, SZ, "navy" ); Fascia( west, 13.25f, 23.95f, F, SZ, "navy" ); Fascia( north, 16.05f, 27.35f, F, SZ, "navy" ); Fascia( north, .55f, 9.45f, F, SZ, "mustard" ); B( "lime" ); foreach ( float a in new[] { 10.75f, 13.55f } ) OB( north, PLASTER, a, a + .5f, 0, .22f, F - .1f, 46.6f ); OB( north, PLASTER, 10.6f, 14.2f, 0, .34f, 46.6f, 47.15f );
	var gold = new Color( .93f, .82f, .55f ); Text( "UNIT 3  TO LET", At( west, 5.9f, .135f, 46.72f ), west.n, .3f, gold, "Georgia" ); Text( "CORNER PREMISES", At( west, 18.6f, .135f, 46.72f ), west.n, .3f, gold, "Georgia" ); Text( "CORNER PREMISES", At( north, 21.7f, .135f, 46.72f ), north.n, .3f, gold, "Georgia" ); Text( "UNIT 4  TO LET", At( north, 5f, .135f, 46.72f ), north.n, .28f, new Color( .12f, .1f, .08f ), "Georgia" ); Text( "CANAL COURT", At( north, 12.4f, .355f, 46.87f ), north.n, .2f, new Color( .16f, .13f, .1f ), "Georgia" );
	Roller( south, 5, 8.4f, F, 3.2f, .4f ); Ramp( south, 4.9f, 8.5f, 43.03f, F, 1.2f ); Text( "UNIT 3  REAR", At( south, 6.7f, .02f, F + 3.6f ), south.n, .16f, new Color( .85f, .82f, .74f ) ); DoorAt( x0 + 18.4f, y0 + T / 2, F, 90, METALDOOR, MFRAME, 0, new Color( .3f, .22f, .2f ) ); foreach ( float a in new[] { .4f, 15.9f, 27.3f } ) Downpipe( south, a, 43.1f, 56.3f ); Downpipe( west, 12.25f, 43.1f, 56.2f, "darkpipe" );
	for ( int i = 0; i < 6; i++ ) Put( "electricalmeter", At( south, 20.2f + i * .32f, .02f, 44.75f ), 90, root, 1.15f ); B( "pipe" ); OB( south, METAL, 20f, 22f, 0, .1f, 45.3f, 45.42f ); Tube( METAL, At( south, 21, .05f, 45.4f ), At( south, 21, .05f, 50.4f ), .03f, -1, 8 ); Put( S + "industrial/aircon_unit_wall/aircon_unit_medium_wall.vmdl", At( south, 11.2f, -.02f, 46.4f ), 180, root ); Put( S + "street/security_light/security_light.vmdl", At( south, 9.5f, 0, 47f ), 180, root );
	// interiors
	const float pa = -306.2f, pb = -303f, yb = -112f; B( "base" ); Top( OLDBOARDS, x0 + .02f, pa, y0 + .02f, y1 - .02f, F ); Top( CHECK, pa, pb, yb, y1 - .02f, F ); Top( WHITETILE, pb, x1 - .02f, yb, y1 - .02f, F ); B( "cwall" ); Under( SMOOTH, x0 + .1f, x1 - .1f, y0 + .1f, y1 - .1f, C );
	Wall( Fr( pa, y1 - T + .05f, -1, 0 ), LW - 2 * T + .1f, F - .05f, C, .2f, SMOOTH, PLASTER, "cwall", "sage" ); Wall( Fr( pb, y1 - T + .05f, -1, 0 ), y1 - T - yb + .1f, F - .05f, C, .2f, PLASTER, SMOOTH, "sage", "cwall" ); Wall( Fr( x1 - T + .05f, yb, 0, 1 ), x1 - T - pa, F - .05f, C, .2f, SMOOTH, null, "cwall", "cwall", (12f - HW, 12f + HW, F, F + DH) ); DoorAt( x1 - T + .05f - 12f, yb - .1f, F, 90, "wooden_door_01b", WFRAME, 0 );
	Skirt( Fr( pa, y1 - T, -1, 0 ), 0, LW - 2 * T, F ); Skirt( Fr( x1 - T, y1 - T, -1, 0 ), 0, 11.9f, F ); Skirt( Fr( pb + .2f, yb, 1, 0 ), 0, 11.9f, F ); B( "bronze" ); var post = Fr( pa + .2f, -106.5f, 1, 0 ); OB( post, METAL, 0, 1.6f, 0, .14f, F + .9f, F + 1.7f ); B( "black" ); for ( int i = 1; i < 5; i++ ) OB( post, PLAIN, i * .32f - .005f, i * .32f + .005f, .14f, .142f, F + .92f, F + 1.68f ); for ( int j = 1; j < 4; j++ ) OB( post, PLAIN, .02f, 1.58f, .14f, .142f, F + .9f + j * .2f, F + .91f + j * .2f );
	foreach ( float y in new[] { -107.8f, -116f } ) { var f = Fr( -313f, y, 0, -1 ); B( "cream" ); Tube( METAL, V3( -313, y, F ), V3( -313, y, C ), .1f, -1, 14, false ); OB( f, METAL, -.2f, .2f, -.2f, .2f, F, F + .06f ); OB( f, METAL, -.2f, .2f, -.2f, .2f, C - .1f, C ); } foreach ( float x in new[] { -316.5f, -309.6f } ) foreach ( float y in new[] { -103.5f, -111.8f, -120f } ) Troffer( x, y, C, false ); foreach ( float x in new[] { -299.5f, -295.2f } ) Troffer( x, -106f, C, false ); Troffer( -304.6f, -105, C, false ); Put( "consumerunit", V3( pa - .2f, -121.5f, F + 1.7f ), 180, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ---------- one broad light per room ----------
foreach ( var (x, y, z, r, p, w) in new[] {
	(-314f, -170.4f, 45.9f, 12f, 2.6f, .55f), (-313.5f, -160.5f, 45.9f, 9f, 2f, .8f), (-305.4f, -168f, 45.3f, 14f, 2f, .85f), (-297f, -173.9f, 46.1f, 6f, 1.5f, .6f),
	(-279f, -168f, 45.2f, 15f, 2.4f, .86f), (-279f, -158.2f, 45.2f, 13f, 1.9f, .86f), (-279f, -163f, 48.8f, 18f, 2.3f, .86f), (-279f, -163f, 52.1f, 18f, 2.3f, .86f), (-290f, -170.9f, 49.6f, 10f, 2f, .8f),
	(-299f, -152f, 47.5f, 22f, 2.6f, .55f), (-241.9f, -163.5f, 45.5f, 15f, 2f, .7f), (-254.6f, -161.5f, 50.6f, 19f, 4.4f, .7f), (-248.7f, -134.2f, 46.1f, 19f, 3.2f, .88f), (-247.7f, -113.2f, 45.3f, 20f, 2.6f, .88f), (-247.7f, -113.2f, 49.3f, 20f, 2.4f, .88f), (-257.9f, -121f, 46.6f, 7f, 1.4f, .85f),
	(-276f, -132f, 48.6f, 24f, 5f, .72f), (-276f, -111f, 48.6f, 24f, 5f, .72f), (-313f, -111.8f, 45.3f, 18f, 2.7f, .8f), (-299.5f, -105.8f, 45.4f, 12f, 1.4f, .8f) } )
	Lamp( V3( x, y, z ), r, new Color( 1f, .84f + (w - .55f) * .3f, w ) * p, root );

// ================= Streets: kerb line, pavement, alley, furniture =================
var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ); int oi = 0; float liftM = 0, liftC = 0; var main = new List<(Vector3 p, Vector2 t)>();
foreach ( var e in doc.RootElement.EnumerateArray() )
{
	System.Text.Json.JsonElement G( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value; var id = G( "id" ).GetString(); if ( id == "civic" ) liftC = .003f * oi;
	if ( id == "main" ) { liftM = .003f * oi; foreach ( var a in G( "pts" ).EnumerateArray() ) { var v = a.EnumerateArray().Select( x => x.GetSingle() ).ToArray(); if ( v[0] > -345 && v[0] < -225 && MathF.Abs( v[1] + 185 ) < 20 ) main.Add( (V3( v[0], v[1], v[2] + .003f * oi ), new Vector2( v[3], v[4] )) ); } } oi++;
}
{
	bld = "S"; const float half = 5.6f, RC = 5f, civicX = -330 + half; Vector3 Off( int i, float o ) => V3( main[i].p.x - main[i].t.y * o, main[i].p.y + main[i].t.x * o, main[i].p.z );
	Vector3 Foundry( float x, float o ) { for ( int i = 0; i + 1 < main.Count; i++ ) { var a = Off( i, o ); var b = Off( i + 1, o ); if ( x >= a.x && x <= b.x ) return Vector3.Lerp( a, b, (x - a.x) / (b.x - a.x) ); } return Off( main.Count - 1, o ); }
	var cen = Foundry( civicX + RC, half + RC ); int ti = Enumerable.Range( 0, main.Count ).OrderBy( i => (Off( i, half + RC ) - cen).Length ).First(); var tn = new Vector2( -main[ti].t.y, main[ti].t.x ); float zc = 43 + liftC, ang1 = MathF.Atan2( -tn.y, -tn.x ); if ( ang1 < 0 ) ang1 += MathF.Tau;
	const float bx = -320, by = -176.5f, ch = 2.6f;
	// nodes: kerb point at road level, matching back-of-pavement point with its level
	var N = new List<(Vector3 k, Vector3 b)>(); float yArc = cen.y;
	for ( float y = -99; y > by + ch; y -= 1.5f ) N.Add( (V3( civicX, y, zc ), V3( y > -147.8f ? -320.9f : bx, y, y > -148.6f || y < -156.2f ? 43.13f : 43.036f )) );
	N.Add( (V3( civicX, by + ch, zc ), V3( bx, by + ch, 43.13f )) ); int m = 10; var arc = new List<Vector3> { V3( civicX, (by + ch + yArc) / 2, zc ) };
	for ( int i = 0; i <= m; i++ ) { float t = MathF.PI + (ang1 - MathF.PI) * i / m; var p = cen + V3( MathF.Cos( t ) * RC, MathF.Sin( t ) * RC, 0 ); p.z = zc + (main[ti].p.z - zc) * i / m; arc.Add( p ); }
	for ( int i = 0; i < arc.Count; i++ ) { float t = (i + 1f) / arc.Count; N.Add( (arc[i], V3( bx + ch * t, by + ch * (1 - t), 43.13f )) ); }
	float Front( float x ) => x < -302 ? by + (x + 320) / 18 * .9f : x < -292 ? -175.6f + (x + 302) / 10 * 1.6f : -174f; float FZ( float x ) => x < -302 ? 43.13f : x < -292 ? 43.13f - (x + 302) / 10 * .11f : 43.02f;
	for ( float x = arc[^1].x + 1.5f; x < -263.8f; x += 1.5f ) { var k = Foundry( x, half ); float xb = MathF.Max( x, bx + ch ); N.Add( (k, V3( xb, Front( xb ), FZ( xb ) )) ); }
	var last = Foundry( -263.6f, half ); N.Add( (last, V3( -263.6f, -174, 43.02f )) ); int jump = N.Count; { float full = -174 - last.y; N.Add( (last, V3( -263.6f, last.y + 2.6f, last.z + .025f + (43.02f - last.z - .025f) * 2.6f / full )) ); } for ( float x = -262.1f; x < -236; x += 1.5f ) { var k = Foundry( x, half ); N.Add( (k, k + V3( 0, 2.6f, .19f )) ); }
	float xRampF = arc[^1].x + 2.2f, yRampC = by + ch - 1f;
	float Up( Vector3 k ) { bool low = MathF.Abs( k.x - civicX ) < .1f && (MathF.Abs( k.y - yRampC ) < 1.5f || MathF.Abs( k.y + 152.4f ) < 2.8f) || k.y < -174 && (MathF.Abs( k.x - xRampF ) < 1.4f || MathF.Abs( k.x + 266.8f ) < 2.6f); return low ? .025f : .15f; }
	Vector3 K( int i, float s ) { var (k, b) = N[i]; k.z += Up( k ); var h = (b - k).WithZ( 0 ); float len = h.Length; return Vector3.Lerp( k, b, MathF.Min( s / len, 1 ) ); }
	for ( int i = 0; i + 1 < N.Count; i++ )
	{
		if ( i + 1 == jump ) continue; Vector3 a = K( i, 0 ), b = K( i + 1, 0 ), a1 = K( i, .16f ), b1 = K( i + 1, .16f ), a2 = K( i, 1.15f ), b2 = K( i + 1, 1.15f ), a3 = N[i].b, b3 = N[i + 1].b; void Up4( string mat, Vector3 p, Vector3 q, Vector3 r, Vector3 s ) { if ( Vector3.Cross( q - p, r - p ).z < 0 ) (q, s) = (s, q); if ( (p - s).Length < .005f || (p - q).Length < .005f ) { Face( mat, new[] { p, q, r } ); return; } Face( mat, new[] { p, q, r, s } ); }
		B( "kerb" ); Quad( WALK, V3( a.x, a.y, N[i].k.z - .12f ), V3( b.x, b.y, N[i + 1].k.z - .12f ), b, a ); Up4( WALK, a, b, b1, a1 ); bool ramp = Up( N[i].k ) < .1f && Up( N[i + 1].k ) < .1f, car = ramp && (MathF.Abs( N[i].k.y + 152.4f ) < 3.2f || MathF.Abs( N[i].k.x + 266.8f ) < 3f);
		B( ramp && !car ? "ramp" : car ? "walk" : "base" ); Up4( ramp ? WALK : PAVER, a1, b1, b2, a2 ); B( "walk" ); Up4( WALK, a2, b2, b3, a3 );
		B( "joint" ); void Line( Vector3 p, Vector3 q ) { var e = (q - p).Normal * 1; var s = new Vector3( -e.y, e.x, 0 ).Normal * .007f; var up = Vector3.Up * .006f; if ( (q - p).Length > .1f ) Up4( PLAIN, p - s + up, q - s + up, q + s + up, p + s + up ); } Line( a2, a3 ); Line( a2, b2 ); foreach ( float t in new[] { .36f, .7f } ) Line( Vector3.Lerp( a2, a3, t ), Vector3.Lerp( b2, b3, t ) );
	}
	// asphalt under the corner between both carriageways and the kerb arc
	B( "base" ); var tip = V3( civicX - .4f, Foundry( civicX, half ).y - .4f, 42.985f ); for ( int i = 1; i + 1 < arc.Count; i++ ) Face( ASPH, new[] { tip, arc[i + 1].WithZ( arc[i + 1].z - .012f ), arc[i].WithZ( arc[i].z - .012f ) } );
	// crossings and stop lines
	B( "paint" ); float Crown( float o ) => .07f * (1 - MathF.Abs( o ) / half) + .016f; for ( float o = -5.1f; o < 5; o += 1.05f ) { float z0 = zc + Crown( o ), z1 = zc + Crown( o + .5f ); float y = yRampC; if ( o < 0 && o + .5f > 0 ) continue; Quad( PLAIN, V3( -330 + o, y - 1.5f, z0 ), V3( -330 + o + .5f, y - 1.5f, z1 ), V3( -330 + o + .5f, y + 1.5f, z1 ), V3( -330 + o, y + 1.5f, z0 ) ); }
	for ( float o = -5.1f; o < 5; o += 1.05f ) { if ( o < 0 && o + .5f > 0 ) continue; Vector3 Q( float x, float q ) => Foundry( x, q ) + Vector3.Up * Crown( q ); Quad( PLAIN, Q( xRampF - 1.5f, o ), Q( xRampF + 1.5f, o ), Q( xRampF + 1.5f, o + .5f ), Q( xRampF - 1.5f, o + .5f ) ); }
	Quad( PLAIN, V3( -335.3f, yRampC + 2.9f, zc + .022f ), V3( -330.3f, yRampC + 2.9f, zc + .084f ), V3( -330.3f, yRampC + 3.35f, zc + .084f ), V3( -335.3f, yRampC + 3.35f, zc + .022f ) ); { Vector3 Q( float x, float q ) => Foundry( x, q ) + Vector3.Up * Crown( q ); Quad( PLAIN, Q( xRampF + 2.9f, .3f ), Q( xRampF + 3.35f, .3f ), Q( xRampF + 3.35f, 5.3f ), Q( xRampF + 2.9f, 5.3f ) ); }
	// alley, side lane and yard
	B( "base" ); void Lay( string mat, float x0, float x1, float y0, float y1, float z0, float z1 ) { for ( float x = x0; x < x1 - .01f; x += 6 ) for ( float y = y0; y < y1 - .01f; y += 6 ) { float X = MathF.Min( x + 6, x1 ), Y = MathF.Min( y + 6, y1 ); float Z( float q ) => z0 + (z1 - z0) * (q - y0) / (y1 - y0); Quad( mat, V3( x, y, Z( y ) ), V3( X, y, Z( y ) ), V3( X, Y, Z( Y ) ), V3( x, Y, Z( Y ) ) ); } }
	Lay( ASPH, -320, -302, -156.55f, -148.5f, 43.035f, 43.035f ); Lay( ASPH, -302, -292, -157.55f, -148.5f, 43.035f, 43.035f ); Lay( ASPH, -292, -263.6f, -154.05f, -148.5f, 43.035f, 43.035f ); Lay( ASPH, -270.05f, -263.6f, -174, -154.05f, 43.02f, 43.035f ); Lay( ASPH, -319.7f, -292.05f, -148.5f, -123.95f, 43.035f, 43.035f ); Lay( ASPH, -292.05f, -263.6f, -148.5f, -143.95f, 43.035f, 43.035f ); Lay( ASPH, -263.6f, -259.85f, -147.6f, -143.95f, 43.035f, 43.035f );
	B( "drain" ); OB( Fr( -320, -151.6f, 0, -1 ), CONCR, 0, 56.4f, -.18f, .18f, 42.9f, 43.041f ); B( "conc" ); foreach ( var (a0, a1) in new[] { (0f, 6f), (10.4f, 26.7f) } ) OB( Fr( -263.6f, -174.2f, 1, 0 ), TRIM, a0, a1, 0, .31f, 42.6f, 43.19f );
	// brick yard wall with piers, coping and a gateway
	foreach ( var (a0, a1) in new[] { (-319.6f, -299.6f), (-293.2f, -292.05f) } )
	{
		var f = Fr( a0, -148.4f, 0, -1 ); float l = a1 - a0; Wall( f, l, 42.6f, 45.1f, .25f, BRICK_OLD, BRICK_OLD, "soot", "soot" ); B( "greystone" ); OB( f, TRIM, -.03f, l + .03f, -.3f, .05f, 45.1f, 45.2f ); int n = Math.Max( 1, (int)MathF.Round( l / 4.4f ) );
		for ( int i = 0; i <= n; i++ ) { float a = .22f + (l - .44f) * i / n; B( "soot" ); OB( f, BRICK_OLD, a - .22f, a + .22f, -.36f, .11f, 42.6f, 45.35f ); B( "greystone" ); OB( f, TRIM, a - .27f, a + .27f, -.41f, .16f, 45.35f, 45.45f ); }
	}
	B( "black" ); foreach ( var (g, dir) in new[] { (V3( -299.55f, -148.3f, 43.1f ), V3( -.25f, 1, 0 )), (V3( -293.25f, -148.3f, 43.1f ), V3( .08f, 1, 0 )) } ) { var d = dir.Normal; Rail( g, g + d * 3.3f, 2.0f, .14f, true ); }
	{	// car park on Civic Avenue: dwarf wall with railings, marked bays
		var f = Fr( -319.45f, -124.1f, -1, 0 ); B( "soot" ); OB( f, BRICK_OLD, 0, 24.1f, -.25f, 0, 42.6f, 43.75f ); B( "greystone" ); OB( f, TRIM, 0, 24.1f, -.3f, .05f, 43.75f, 43.83f ); for ( int i = 0; i <= 5; i++ ) { float a = .25f + i * 4.72f; B( "soot" ); OB( f, BRICK_OLD, a - .22f, a + .22f, -.35f, .1f, 42.6f, 45.2f ); B( "greystone" ); OB( f, TRIM, a - .27f, a + .27f, -.4f, .15f, 45.2f, 45.3f ); }
		B( "black" ); for ( int i = 0; i < 5; i++ ) Rail( At( f, .5f + i * 4.72f, -.125f, 43.83f ), At( f, 4.72f + i * 4.72f, -.125f, 43.83f ), 1.15f, .16f ); B( "paint" ); for ( int i = 0; i <= 7; i++ ) { float y = -146.2f + i * 2.9f; Top( PLAIN, -318.9f, -313.9f, y - .05f, y + .05f, 43.045f ); Top( PLAIN, -299.2f, -294.2f, y - .05f, y + .05f, 43.045f ); }
		B( "greystone" ); for ( int i = 0; i < 7; i++ ) { float y = -144.75f + i * 2.9f; OB( Fr( -318.6f, y, 1, 0 ), TRIM, -.9f, .9f, -.1f, .1f, 43.0f, 43.15f ); OB( Fr( -293.9f, y, 1, 0 ), TRIM, -.9f, .9f, -.1f, .1f, 43.0f, 43.15f ); }
	}
	Text( "CAR PARK", V3( -303.6f, -148.42f, 44.4f ), new Vector3( 0, -1, 0 ), .26f, new Color( .9f, .87f, .78f ), "Poppins" );
	// alley contents
	Put( "metalwheelybin02", V3( -304.2f, -155.4f, 43.035f ), 90, root ); Put( "metalwheelybin04", V3( -314.6f, -155.2f, 43.035f ), 86, root ); Put( "metal_wheely_bin", V3( -283.1f - 5, -152.9f, 43.035f ), 92, root ); foreach ( var (x, y, w) in new[] { (-316.4f, -155.6f, 100f), (-317.2f, -155.7f, 80f), (-296f, -156.7f, 95f) } ) Put( S + "street/wheelie_bin/wheelie_bin.vmdl", V3( x, y, 43.035f ), w, root );
	Put( S + "street/binbags/binbag_pile_a1.vmdl", V3( -302.6f, -155.2f, 43.035f ), 30, root ); Put( S + "street/binbags/binbag_pile_a2.vmdl", V3( -312.9f, -155.3f, 43.035f ), 100, root ); Put( S + "warehouse/wooden_pallet/pallet.vmdl", V3( -278.4f, -152.6f, 43.035f ), 4, root ); Put( S + "warehouse/wooden_pallet/pallet.vmdl", V3( -278.45f, -152.62f, 43.245f ), 9, root ); Put( S + "warehouse/cardboard_carton_01/cardboard_carton_01.vmdl", V3( -300f, -156.8f, 43.4f ), 70, root ); Put( "trench_cover", V3( -308f, -150.6f, 43.037f ), 0, root );
	// lamps, trees, benches, bins, cabinets
	Vector3 Pave( float x, float s ) { int i = Enumerable.Range( 0, N.Count - 1 ).First( q => N[q].k.y < -174 && N[q].k.x <= x && N[q + 1].k.x > x ); return Vector3.Lerp( K( i, s ), K( i + 1, s ), (x - N[i].k.x) / (N[i + 1].k.x - N[i].k.x) ); }
	Vector3 PaveC( float y, float s ) { int i = Enumerable.Range( 0, N.Count - 1 ).First( q => N[q].k.y >= y && N[q + 1].k.y < y ); return Vector3.Lerp( K( i, s ), K( i + 1, s ), (N[i].k.y - y) / (N[i].k.y - N[i + 1].k.y) ); }
	foreach ( float x in new[] { -305f, -285.5f, -258f, -240f } ) Put( "street_lamp_short", Pave( x, .65f ), -90, root ); foreach ( float y in new[] { -164f, -142f, -118f } ) Put( "street_lamp_short", PaveC( y, .65f ), 180, root );
	foreach ( var p in new[] { Pave( -294.4f, 1.05f ), Pave( -283.4f, 1.05f ), PaveC( -159.6f, 1.05f ), PaveC( -134f, 1.05f ), PaveC( -110f, 1.05f ) } )
	{
		var f = Fr( p.x, p.y, 0, -1 ); B( "base" ); Top( DIRT, p.x - .55f, p.x + .55f, p.y - .55f, p.y + .55f, p.z + .015f ); B( "darkpipe" ); foreach ( var (a0, a1, d0, d1) in new[] { (-.6f, .6f, .53f, .6f), (-.6f, .6f, -.6f, -.53f), (-.6f, -.53f, -.53f, .53f), (.53f, .6f, -.53f, .53f) } ) OB( f, METAL, a0, a1, d0, d1, p.z - .1f, p.z + .05f );
		Put( "oak_tree_3", p - Vector3.Up * .04f, MathF.Abs( p.x * 37 + p.y * 53 ) % 360, root, (5.6f + MathF.Abs( p.x + p.y ) % 1f) / (modelCache["oak_tree_3"].Bounds.Size.z / U), null, false );
		var trunk = new GameObject( true, "Trunk" ); trunk.Parent = root; trunk.WorldPosition = p * U; trunk.Tags.Add( "world" ); var cap = trunk.Components.Create<CapsuleCollider>(); cap.Start = Vector3.Zero; cap.End = Vector3.Up * 70; cap.Radius = 6; cap.Static = true;
	}
	var bench = S + "park/timber_park_bench/timber_park_bench.vmdl"; Put( bench, Pave( -300.6f, .95f ), 90, root ); Put( bench, Pave( -276f, .95f ), 90, root ); Put( bench, PaveC( -162f, .95f ), 0, root ); Put( "street_bin", Pave( -302.2f, .75f ), -90, root ); Put( "street_bin", Pave( -274.4f, .75f ), -90, root ); Put( "star_bin", PaveC( -166f, .7f ), 180, root );
	Put( "street_cabinet_medium", PaveC( -157.4f, 3.95f ), 180, root ); Put( S + "street/street_cabinets/street_cabinet_large.vmdl", V3( -260f, -171.15f, 43.14f ), -90, root ); Put( "street_cabinet_small", V3( -261.8f, -171.15f, 43.14f ), -90, root ); Put( "bike_rack", Pave( -288.6f, .8f ), 90, root ); foreach ( float x in new[] { -308f, -283f, -256f } ) Put( "pavement_sewer_element_a", Pave( x, -.02f ).WithZ( Foundry( x, half ).z + .004f ), -90, root );
	// parking meters, hydrant
	foreach ( float x in new[] { -311f, -303.6f, -298.6f, -287.2f, -272.6f } ) { var p = Pave( x, .45f ); B( "darkpipe" ); Lathe( METAL, p, 10, (.07f, 0), (.07f, .03f), (.03f, .04f), (.03f, 1.05f), (.05f, 1.06f), (.085f, 1.16f), (.09f, 1.3f), (.075f, 1.42f), (.02f, 1.48f) ); B( "alu" ); OB( Fr( p.x, p.y, 0, 1 ), METAL, -.045f, .045f, .075f, .092f, p.z + 1.27f, p.z + 1.36f ); }
	var hy = Pave( -308.6f, .75f ); B( "redpipe" ); Lathe( METAL, hy, 14, (.15f, 0), (.15f, .05f), (.105f, .06f), (.105f, .5f), (.135f, .51f), (.135f, .56f), (.12f, .57f), (.105f, .66f), (.05f, .72f), (.03f, .73f), (.03f, .78f) ); foreach ( var d in new[] { V3( 1, 0, 0 ), V3( -1, 0, 0 ), V3( 0, -1, 0 ) } ) { var o = hy + Vector3.Up * .4f; Tube( METAL, o + d * .08f, o + d * .16f, .055f, -1, 12 ); Tube( METAL, o + d * .16f, o + d * .19f, .065f, -1, 12 ); Tube( METAL, o + d * .19f, o + d * .215f, .02f, -1, 6 ); }
	// signal pole with two mast arms, street names, pedestrian heads
	var am = arc[arc.Count / 2]; var sp = V3( am.x, am.y, 0 ) + (V3( cen.x, cen.y, 0 ) - V3( am.x, am.y, 0 )).Normal * 1.1f; sp.z = 43.13f; B( "pipe" ); Lathe( METAL, sp, 14, (.2f, 0), (.2f, .06f), (.13f, .08f), (.1f, 6.4f), (.03f, 6.5f) );
	foreach ( var (dir, len, face) in new[] { (V3( -1, 0, 0 ), 6.6f, V3( 0, -1, 0 )), (V3( 0, -1, 0 ), 8.2f, V3( -1, 0, 0 )) } )
	{
		B( "pipe" ); var o = sp + Vector3.Up * 5.75f; Tube( METAL, o, o + dir * len + Vector3.Up * .35f, .075f, .04f, 12 ); foreach ( float t in new[] { len - .35f, len - 3.3f } ) Head( o + dir * t + Vector3.Up * (.35f * t / len - .15f), face );
		var sg = o + dir * 2.2f + Vector3.Up * .12f; var f = (V3( sg.x, sg.y, 0 ) + face * .09f, V3( -face.y, face.x, 0 ), face); B( "signgreen" ); OB( f, PLAIN, -.85f, .85f, -.01f, .01f, sg.z - .55f, sg.z - .16f ); B( "pipe" ); foreach ( float a in new[] { -.6f, .6f } ) OB( f, METAL, a - .02f, a + .02f, -.03f, 0, sg.z - .5f, sg.z + .05f ); Text( face.y < 0 ? "Foundry St" : "Civic Ave", V3( sg.x, sg.y, sg.z - .355f ) + face * .115f, face, .17f, Color.White, "Poppins", 600 ); Text( face.y < 0 ? "Foundry St" : "Civic Ave", V3( sg.x, sg.y, sg.z - .355f ) + face * .065f, face * -1, .17f, Color.White, "Poppins", 600 );
	}
	void Head( Vector3 top, Vector3 face )
	{
		var f = (V3( top.x, top.y, 0 ) + face * .1f, V3( -face.y, face.x, 0 ), face); B( "black" ); OB( f, METAL, -.17f, .17f, -.1f, .1f, top.z - 1.08f, top.z ); OB( f, METAL, -.28f, .28f, -.115f, -.1f, top.z - 1.2f, top.z + .12f );
		for ( int i = 0; i < 3; i++ ) { var c = V3( top.x, top.y, top.z - .19f - i * .35f ) + face * .2f; B( i == 0 ? "red" : "darkpipe" ); Tube( i == 0 ? EMIT : METAL, c, c + face * .02f, .125f, -1, 14 ); B( "darkpipe" ); var r = V3( -face.y, face.x, 0 ); for ( int j = 0; j < 8; j++ ) { float t0 = MathF.PI * (-.1f + 1.2f * j / 8), t1 = MathF.PI * (-.1f + 1.2f * (j + 1) / 8); Vector3 Q( float t, float d ) => c + (r * MathF.Cos( t ) + Vector3.Up * MathF.Sin( t )) * .15f + face * d; Face( METAL, new[] { Q( t0, 0 ), Q( t1, 0 ), Q( t1, .22f ), Q( t0, .22f ) } ); Face( METAL, new[] { Q( t0, .22f ), Q( t1, .22f ), Q( t1, 0 ), Q( t0, 0 ) } ); } }
	}
	foreach ( var face in new[] { V3( -1, 0, 0 ), V3( 0, -1, 0 ) } ) { var f = (V3( sp.x, sp.y, 0 ) + face * .2f, V3( -face.y, face.x, 0 ), face); B( "black" ); OB( f, METAL, -.22f, .22f, -.1f, .1f, 45.7f, 46.14f ); OB( f, METAL, -.07f, .07f, -.1f, .03f, 44.1f, 44.32f ); B( "red" ); OB( f, EMIT, -.05f, .05f, .1f, .105f, 45.82f, 46.04f ); foreach ( float a in new[] { -.11f, .09f } ) OB( f, EMIT, a, a + .025f, .1f, .105f, 45.86f, 46.06f ); }
	// regulatory signs
	void Plate( Vector3 p, Vector3 face, float w, float h, float z, (string s, float dz, float cap, Color c)[] lines, string st = "white" ) { B( "pipe" ); Tube( METAL, p, p + Vector3.Up * (z + h / 2 + .05f), .03f, -1, 8 ); var f = (V3( p.x, p.y, 0 ) + face * .035f, V3( -face.y, face.x, 0 ), face); B( st ); OB( f, PLAIN, -w / 2, w / 2, 0, .006f, p.z + z - h / 2, p.z + z + h / 2 ); foreach ( var (s, dz, cap, c) in lines ) Text( s, p + face * .046f + Vector3.Up * (z + dz), face, cap, c, "Poppins", 700 ); }
	var ink = new Color( .05f, .05f, .05f ); var red2 = new Color( .7f, .05f, .04f ); Plate( Pave( -254f, .6f ), V3( 1, 0, 0 ), .6f, .75f, 2.35f, new[] { ("SPEED", .26f, .08f, ink), ("LIMIT", .13f, .08f, ink), ("25", -.12f, .24f, ink) } ); Plate( Pave( -270.6f, .5f ), V3( 0, -1, 0 ), .32f, .45f, 2.2f, new[] { ("NO", .13f, .07f, red2), ("PARKING", .02f, .04f, red2), ("ALLEY", -.1f, .045f, red2) } ); Plate( PaveC( -148.6f, .5f ), V3( -1, 0, 0 ), .32f, .45f, 2.2f, new[] { ("NO", .13f, .07f, red2), ("PARKING", .02f, .04f, red2), ("ALLEY", -.1f, .045f, red2) } );
	Put( S + "street/street_signs/sign_stop.vmdl", V3( -269.2f, -174.9f, 43.0f ), 90, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ---------- glazed door leaves, each its own hinged object ----------
foreach ( var (st, hinge, dir, w, h, open) in glazedLeaves )
{
	faces = new(); var k = new GameObject( true, "Shop door" ); k.Parent = doors; var f = (Vector3.Zero + hinge.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float z = hinge.z;
	OB( f, PLAIN, 0, .1f, -.022f, .022f, z, z + h ); OB( f, PLAIN, w - .1f, w, -.022f, .022f, z, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z + h - .1f, z + h ); OB( f, PLAIN, .1f, w - .1f, -.022f, .022f, z, z + .26f ); OB( f, METAL, w - .075f, w - .05f, -.075f, .075f, z + .85f, z + 1.3f );
	var a = Flush( "Leaf", k, true, 0, styles[st].c ); OB( f, GLASS, .1f, w - .1f, -.004f, .004f, z + .26f, z + h - .1f ); var b = Flush( "Leaf glass", k, true ); a.Static = b.Static = false; var pa = a.GameObject.WorldPosition; var pb = b.GameObject.WorldPosition;
	k.WorldPosition = hinge * U; a.GameObject.WorldPosition = pa; b.GameObject.WorldPosition = pb; k.WorldRotation = Rotation.FromYaw( open ); Hinge( k, -open );
}
var counts = new Dictionary<string, int>(); var names = new Dictionary<string, string> { ["A"] = "Harlan Block", ["B"] = "Meridian Trust", ["C"] = "214 Foundry", ["T"] = "Delmar Theatre", ["W"] = "Union Motor Works", ["O"] = "Canal House", ["M"] = "Canal Street Market Hall", ["H"] = "Canal Court", ["S"] = "Streetscape" }; var parents = names.ToDictionary( p => p.Key, p => { var g = new GameObject( true, p.Value ); g.Parent = root; return g; } );
foreach ( var (key, list) in buckets )
{
	cancellationToken.ThrowIfCancellationRequested(); var part = key.Split( '|' ); var s = styles[part[1]]; counts[part[0]] = counts.GetValueOrDefault( part[0] ) + list.Count;
	for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).ToList(); Flush( part[1], parents[part[0]], s.solid, s.smooth, s.c, part[1] is not ("glass" or "emit" or "joint" or "paint" or "red") ); }
}
return new { faceTotal, counts, meshes = buckets.Count, texts, doorCount, lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
