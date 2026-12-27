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

#line 1 "dt_civic.cs"
// Downtown block C2R2: Ironvale City Hall (domed rotunda, council chamber, mayor, clerk), Ironvale County Courthouse, civic plaza.
// Needs .build/roads.json. Frames: a runs right along a facade seen from outside, d is outward, z is up. Helpers come from downtown.cs.
const string S = "models/sbox/", MS = "materials/sbox/";
const string STONE = "conc_pol_pnt_01", GRANITE = "stonebricktile", BRICK = "wall_brick_d", PLAIN = "floor_painted_asphalt", TRIM = "conc_pol_pnt_01", METAL = "metal_painted_c", PLASTER = "plaster",
	GLASS = MS + "glass/glass_a.vmat", DARKGLASS = "glass_a", BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", CONCR = "concrete_pol_01", SLATE = "roof_tile_a", WOOD = "wood_a", HERRING = "woodfloorherringbonea",
	CHECK = MS + "floor/tile_b.vmat", MARBLE = "floortilec", WALLTILE = MS + "wall/tile_a.vmat", EMIT = MS + "fx/light_100.vmat", DIRT = "floor_dirt_a", GRASS = "floor_grass_a", WATER = "materials/water/water_dark.vmat", CARPET = "floor_painted_asphalt", BOARDS = "woodenflooringc", CEILT = MS + "ceiling/ceiling_tiles_a.vmat", FROST = "glass_opaque_a", GRAVEL = "floor_gravel_a";
await Mats( STONE, GRANITE, BRICK, PLAIN, METAL, GLASS, DARKGLASS, BITUMEN, ASPH, PAVER, CONCR, SLATE, WOOD, HERRING, CHECK, MARBLE, WALLTILE, EMIT, DIRT, GRASS, WATER, BOARDS, CEILT, FROST, GRAVEL );
await Models( $@"{S}doors/doorframes/doorframe_double.vmdl {S}doors/doorframes/doorframe_single.vmdl {S}doors/door_b/door_b.vmdl {S}doors/doorframes/doorframe_metal_single.vmdl metaldoor04a office_desk wooden_desk_01 wooden_desk_02 {S}office/office_chair/office_chair.vmdl {S}home/wooden_chair/wooden_chair_a.vmdl {S}home/clock_01/clock_01.vmdl
{S}home/wooden_table_02/wooden_table_02.vmdl {S}home/wooden_table_03/wooden_table_03.vmdl cabinet_a3 cabinetb modern_shelving_a6 {S}office/desk_lamp/desk_lamp.vmdl {S}office/computer_monitor_01/computer_monitor_01.vmdl {S}office/computer_keyboard/computer_keyboard.vmdl {S}bathroom/sink/sink_02.vmdl {S}bathroom/toilet_a/toilet_a.vmdl
{S}bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl {S}street/book_01/books_01.vmdl {S}home/picture_frame_01/picture_frame_01.vmdl {S}home/picture_frame_02/picture_frame_02.vmdl {S}home/picture_frame_03/picture_frame_03.vmdl {S}home/upholstered_sofa/upholstered_sofa.vmdl {S}home/upholstered_armchair/upholstered_armchair.vmdl coffeetablea
{S}home/radiator/radiator.vmdl {S}industrial/fire_extinguisher/fire_extinguisher.vmdl fire_exit_light {S}park/timber_park_bench/timber_park_bench.vmdl {S}park/park_bin/park_bin.vmdl bollard_classic beech_hedge_40x128 beech_hedge_40x64 beech_bush_regular_small beech_shrub_wide_small summer_flowers_01 summer_flowers_02 summer_flowers_03 summer_flowers_04 oak_tree_3
aircon_unit_large_64x64_a {S}industrial/roof_vents/roof_vent_1.vmdl {S}industrial/roof_vents/roof_vent_4.vmdl {S}industrial/roof_vents/roof_vent_5.vmdl vista_car vista_pickup {S}street/security_light/security_light.vmdl electricalmeter electricalindustrialpanel1 consumerunit" );
repeat[ASPH] = 4; repeat[CONCR] = 3.2f; repeat[MARBLE] = 2.4f; repeat[CHECK] = 2.6f; repeat[STONE] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2; repeat[WALLTILE] = 2.4f; repeat[WOOD] = 1.6f; repeat[CEILT] = 1.22f; repeat[GRANITE] = 3.2f; repeat[WATER] = 3;
matCache["walltile"] = matCache[MARBLE]; repeat["walltile"] = .9f; matCache[PLASTER] = matCache[METAL]; repeat[PLASTER] = 200;   // smooth paint: the same material with its blotches spread out
var root = Root( "Downtown Civic" );

// ---------- grouped geometry: "area|style" ----------
var styles = new Dictionary<string, (Color c, float smooth, bool solid)>
{
	["base"] = (Color.White, 0, true), ["lime"] = (new Color( .93f, .87f, .77f ), 0, true), ["limeS"] = (new Color( .93f, .87f, .77f ), 45, true), ["limed"] = (new Color( .80f, .74f, .64f ), 0, true), ["granite"] = (new Color( .74f, .72f, .70f ), 0, true), ["step"] = (new Color( .74f, .71f, .66f ), 0, true), ["stepd"] = (new Color( .58f, .56f, .53f ), 0, true),
	["copper"] = (new Color( .30f, .50f, .43f ), 0, true), ["copperS"] = (new Color( .30f, .50f, .43f ), 60, true), ["copperd"] = (new Color( .22f, .39f, .33f ), 30, true), ["gold"] = (new Color( .78f, .55f, .20f ), 45, true), ["bronze"] = (new Color( .15f, .115f, .085f ), 0, true), ["bronzeS"] = (new Color( .20f, .15f, .10f ), 45, true), ["black"] = (new Color( .045f, .045f, .05f ), 0, true),
	["white"] = (new Color( .95f, .93f, .88f ), 0, true), ["whiteS"] = (new Color( .95f, .93f, .88f ), 45, true), ["cream"] = (new Color( 1f, .88f, .68f ), 0, true), ["creamS"] = (new Color( 1f, .88f, .68f ), 45, true), ["sage"] = (new Color( .60f, .68f, .60f ), 0, true), ["blue"] = (new Color( .52f, .62f, .70f ), 0, true), ["rose"] = (new Color( .72f, .52f, .44f ), 0, true),
	["oak"] = (new Color( .31f, .185f, .10f ), 0, true), ["oakd"] = (new Color( .22f, .115f, .06f ), 0, true), ["marbleg"] = (new Color( .14f, .24f, .20f ), 0, true), ["marblegS"] = (new Color( .16f, .27f, .22f ), 45, true), ["marbler"] = (new Color( .40f, .17f, .12f ), 0, true), ["red"] = (new Color( .36f, .05f, .05f ), 0, true), ["green"] = (new Color( .07f, .20f, .13f ), 0, true),
	["glass"] = (Color.White, 0, true), ["void"] = (new Color( .02f, .022f, .025f ), 0, false), ["emit"] = (new Color( 1f, .93f, .80f ), 0, false), ["emitS"] = (new Color( 1f, .93f, .80f ), 60, false), ["joint"] = (new Color( .60f, .56f, .49f ), 0, false), ["alu"] = (new Color( .72f, .73f, .74f ), 0, true), ["pipe"] = (new Color( .42f, .43f, .43f ), 40, true),
	["flagr"] = (new Color( .62f, .04f, .06f ), 60, false), ["flagw"] = (new Color( .92f, .92f, .90f ), 60, false), ["flagb"] = (new Color( .03f, .07f, .24f ), 60, false), ["flagg"] = (new Color( .04f, .25f, .14f ), 60, false), ["water"] = (Color.White, 0, false), ["jet"] = (new Color( .85f, .93f, 1f ), 45, false), ["paint"] = (new Color( .85f, .85f, .81f ), 0, false), ["brick"] = (new Color( 1f, .96f, .93f ), 0, true),
};
const float DH = 2.845f, HW = .711f;   // rough opening for the single door kit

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
void Coping( Vector2[] path, float z, string st, string mat, float t = .35f, float over = .06f, bool closed = false ) { B( st ); Sweep( mat, new Vector2[] { new( -t - over, z ), new( over, z ), new( over, z + .09f ), new( -t / 2, z + .13f ), new( -t - over, z + .09f ), new( -t - over, z ) }, path, closed ); }


// ================= shared helpers for civic architecture =================
const float D2R = MathF.PI / 180;
Vector3 Pol( float cx, float cy, float r, float deg, float z ) => new( cx + r * MathF.Cos( deg * D2R ), cy + r * MathF.Sin( deg * D2R ), z );
(Vector3 o, Vector3 u, Vector3 n) FP( float cx, float cy, float r, float deg, bool inward ) { float c = MathF.Cos( deg * D2R ), s = MathF.Sin( deg * D2R ); return Fr( cx + r * c, cy + r * s, inward ? -c : c, inward ? -s : s ); }
// Surface of revolution. The profile runs from the bottom, round the visible side, to the top.
void Rev( string m, float cx, float cy, (float r, float z)[] p, int seg, bool inward = false, bool planar = false, float a0 = 0, float a1 = 360 )
{
	float rep = repeat.GetValueOrDefault( m, 3.2512f ), v = 0, rm = p.Max( q => q.r ), st = (a1 - a0) / seg;
	for ( int j = 0; j + 1 < p.Length; j++ )
	{
		float h = MathF.Sqrt( (p[j + 1].r - p[j].r) * (p[j + 1].r - p[j].r) + (p[j + 1].z - p[j].z) * (p[j + 1].z - p[j].z) ); if ( h < .0005f ) continue;
		for ( int i = 0; i < seg; i++ )
		{
			float t0 = a0 + st * i, t1 = t0 + st, u0 = t0 * D2R * rm / rep, u1 = t1 * D2R * rm / rep;
			var q = new List<Vector3> { Pol( cx, cy, p[j].r, t0, p[j].z ), Pol( cx, cy, p[j].r, t1, p[j].z ), Pol( cx, cy, p[j + 1].r, t1, p[j + 1].z ), Pol( cx, cy, p[j + 1].r, t0, p[j + 1].z ) }; var w = new List<Vector2> { new( u0, -v / rep ), new( u1, -v / rep ), new( u1, -(v + h) / rep ), new( u0, -(v + h) / rep ) };
			if ( p[j].r < .001f ) { q.RemoveAt( 1 ); w.RemoveAt( 1 ); } else if ( p[j + 1].r < .001f ) { q.RemoveAt( 3 ); w.RemoveAt( 3 ); }
			if ( inward ) { q.Reverse(); w.Reverse(); } Face( m, q.ToArray(), planar ? null : w.ToArray() );
		}
		v += h;
	}
}
void ArcWall( string m, float cx, float cy, float r, float z0, float z1, float step, bool inward, params (float c, float half, float z0, float z1)[] ops )
{
	var zs = ops.SelectMany( o => new[] { o.z0, o.z1 } ).Append( z0 ).Append( z1 ).Where( z => z >= z0 && z <= z1 ).Distinct().OrderBy( z => z ).ToArray(); int n = (int)MathF.Round( 360 / step );
	float Wrap( float a ) { a %= 360; return a > 180 ? a - 360 : a < -180 ? a + 360 : a; }
	for ( int i = 0; i < n; i++ )
	{
		float mid = (i + .5f) * step, lo = float.NaN;
		for ( int j = 0; j < zs.Length; j++ )
		{
			bool solid = j + 1 < zs.Length && !ops.Any( o => MathF.Abs( Wrap( mid - o.c ) ) < o.half && (zs[j] + zs[j + 1]) / 2 > o.z0 && (zs[j] + zs[j + 1]) / 2 < o.z1 );
			if ( solid && float.IsNaN( lo ) ) lo = zs[j]; if ( !solid && !float.IsNaN( lo ) ) { Rev( m, cx, cy, new[] { (r, lo), (r, zs[j]) }, 1, inward, false, i * step, (i + 1) * step ); lo = float.NaN; }
		}
	}
}
// Box without its back face, for relief on a wall.
void OB5( (Vector3 o, Vector3 u, Vector3 n) f, string m, float a0, float a1, float d1, float z0, float z1 )
{
	if ( a1 - a0 < .004f || z1 - z0 < .004f ) return;
	FQ( f, m, V3( a0, d1, z0 ), V3( a1, d1, z0 ), V3( a1, d1, z1 ), V3( a0, d1, z1 ) ); FQ( f, m, V3( a1, d1, z0 ), V3( a1, 0, z0 ), V3( a1, 0, z1 ), V3( a1, d1, z1 ) ); FQ( f, m, V3( a0, 0, z0 ), V3( a0, d1, z0 ), V3( a0, d1, z1 ), V3( a0, 0, z1 ) );
	FQ( f, m, V3( a0, d1, z1 ), V3( a1, d1, z1 ), V3( a1, 0, z1 ), V3( a0, 0, z1 ) ); FQ( f, m, V3( a0, 0, z0 ), V3( a1, 0, z0 ), V3( a1, d1, z0 ), V3( a0, d1, z0 ) );
}
// Fills the corners above an arched head inside a rectangular opening; front face at df, back face at db.
void ArchFill( (Vector3 o, Vector3 u, Vector3 n) f, string m, string st, float c, float hw, float zs, float zt, float df, float db, bool back = true, int seg = 12 )
{
	float rise = zt - zs - .04f; float Z( float t ) => zs + rise * MathF.Sin( t ); float A( float t ) => c - hw * MathF.Cos( t ); B( st );
	for ( int i = 0; i < seg; i++ )
	{
		float t0 = MathF.PI * i / seg, t1 = MathF.PI * (i + 1) / seg; FQ( f, m, V3( A( t0 ), df, Z( t0 ) ), V3( A( t1 ), df, Z( t1 ) ), V3( A( t1 ), df, zt ), V3( A( t0 ), df, zt ) );
		FQ( f, m, V3( A( t0 ), db, Z( t0 ) ), V3( A( t1 ), db, Z( t1 ) ), V3( A( t1 ), df, Z( t1 ) ), V3( A( t0 ), df, Z( t0 ) ) ); if ( back ) FQ( f, m, V3( A( t1 ), db, Z( t1 ) ), V3( A( t0 ), db, Z( t0 ) ), V3( A( t0 ), db, zt ), V3( A( t1 ), db, zt ) );
	}
}
// Raised band round an arch with keystone.
void Archivolt( (Vector3 o, Vector3 u, Vector3 n) f, string m, string st, float c, float hw, float zs, float zt, float w, float d, bool key = true, int seg = 12 )
{
	float rise = zt - zs - .04f; B( st ); Vector3 O( float t, float e, float dd ) => V3( c - (hw + e) * MathF.Cos( t ), dd, zs + (rise + e) * MathF.Sin( t ) );
	for ( int i = 0; i < seg; i++ ) { float t0 = MathF.PI * i / seg, t1 = MathF.PI * (i + 1) / seg; FQ( f, m, O( t0, 0, d ), O( t1, 0, d ), O( t1, w, d ), O( t0, w, d ) ); FQ( f, m, O( t0, w, d ), O( t1, w, d ), O( t1, w, 0 ), O( t0, w, 0 ) ); FQ( f, m, O( t0, 0, 0 ), O( t1, 0, 0 ), O( t1, 0, d ), O( t0, 0, d ) ); }
	if ( key ) OB5( f, m, c - .13f, c + .13f, d + .06f, zt - .08f, zt + w + .1f );
}
// Casement window: frame, mullions, transoms and one pane.
void CWin( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string st, int bays, float[] bars, float set = .24f, string glass = GLASS )
{
	const float w = .065f; float d1 = -set, d0 = -set - .09f; B( st ); OB( f, PLAIN, a0, a0 + w, d0, d1, z0, z1 ); OB( f, PLAIN, a1 - w, a1, d0, d1, z0, z1 ); OB( f, PLAIN, a0 + w, a1 - w, d0, d1, z1 - w, z1 ); OB( f, PLAIN, a0 + w, a1 - w, d0, d1 + .03f, z0, z0 + w * 1.4f );
	for ( int i = 1; i < bays; i++ ) { float a = a0 + (a1 - a0) * i / bays; OB( f, PLAIN, a - .03f, a + .03f, d0 + .01f, d1 + .015f, z0 + w, z1 - w ); } foreach ( var z in bars ) OB( f, PLAIN, a0 + w, a1 - w, d0 + .02f, d1, z - .025f, z + .025f );
	B( "glass" ); OB( f, glass, a0 + w, a1 - w, d1 - .05f, d1 - .044f, z0 + w, z1 - w ); if ( glass == DARKGLASS ) { B( "void" ); FQ( f, PLAIN, V3( a0, d0 - .05f, z0 ), V3( a1, d0 - .05f, z0 ), V3( a1, d0 - .05f, z1 ), V3( a0, d0 - .05f, z1 ) ); }
}
void Casing( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string st, float w = .14f, float d = .04f, bool sill = true )
{	// trim round an opening; f faces the viewer
	B( st ); OB5( f, PLASTER, a0 - w, a0, d, z0 - (sill ? .05f : 0), z1 ); OB5( f, PLASTER, a1, a1 + w, d, z0 - (sill ? .05f : 0), z1 ); OB5( f, PLASTER, a0 - w - .03f, a1 + w + .03f, d + .02f, z1, z1 + w + .02f ); if ( sill ) OB5( f, PLASTER, a0 - w - .03f, a1 + w + .03f, d + .06f, z0 - .1f, z0 - .04f );
}
void TriPed( (Vector3 o, Vector3 u, Vector3 n) f, string m, float c, float hw, float z, float h, float d )
{
	FQ( f, m, V3( c - hw + .1f, d * .45f, z ), V3( c + hw - .1f, d * .45f, z ), V3( c, d * .45f, z + h - .03f ) ); foreach ( int s in new[] { -1, 1 } ) Bar( m, At( f, c + s * hw, d * .5f, z + .04f ), At( f, c, d * .5f, z + h + .04f ), d, .09f );
}
void Balus( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float dc, float z, float h, string st, params float[] peds )
{
	B( st ); OB( f, TRIM, a0, a1, dc - .16f, dc + .16f, z, z + .16f ); OB( f, TRIM, a0, a1, dc - .17f, dc + .17f, z + h - .14f, z + h ); foreach ( var p in peds ) { OB( f, TRIM, p - .28f, p + .28f, dc - .22f, dc + .22f, z, z + h - .001f ); OB( f, TRIM, p - .33f, p + .33f, dc - .27f, dc + .27f, z + h, z + h + .1f ); }
	B( st + "S" ); for ( float a = a0 + .16f; a < a1; a += .34f ) { if ( peds.Any( p => MathF.Abs( p - a ) < .36f ) ) continue; var q = At( f, a, dc, z + .16f ); float e = h - .3f; Tube( TRIM, q, q + Vector3.Up * e, .09f, .05f, 5, false ); }
}
void DoubleAt( float x, float y, float z, float yaw, float openL, float openR )
{
	Put( S + "doors/doorframes/doorframe_double.vmdl", V3( x, y, z ), yaw, doors ); var side = Rotation.FromYaw( yaw ).Left;
	foreach ( var (s, w, o) in new[] { (1.212f, yaw, openL), (-1.212f, yaw + 180, -openR) } ) { var g = Put( S + "doors/door_b/door_b.vmdl", V3( x, y, z ) + side * s, w + o, doors ); foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; Hinge( g, o == 0 ? (s > 0 ? 95 : -95) : -o ); }
}
void OakDoor( float x, float y, float z, float yaw, float open ) => DoorAt( x, y, z, yaw, S + "doors/door_b/door_b.vmdl", S + "doors/doorframes/doorframe_single.vmdl", open );
const float DW = 1.321f;   // half opening for the double kit
// Plain rectangular room lining: floor, ceiling, cornice, skirting, optional panelled dado. Gaps are doorways given in world coordinates.
void Room( float x0, float x1, float y0, float y1, float zf, float zc, string fm, string fs, string cm, float dado, string ds, params (char side, float c, float half)[] gaps )
{
	B( fs ); Top( fm, x0, x1, y0, y1, zf ); B( "white" ); Under( cm, x0, x1, y0, y1, zc ); if ( cm != CEILT ) Sweep( PLASTER, new Vector2[] { new( 0, zc - .3f ), new( .03f, zc - .3f ), new( .03f, zc - .2f ), new( .1f, zc - .14f ), new( .16f, zc - .05f ), new( .2f, zc ) }, new Vector2[] { new( x0, y0 ), new( x0, y1 ), new( x1, y1 ), new( x1, y0 ) }, true );
	foreach ( var (s, f, l) in new[] { ('S', Fr( x1, y0, 0, 1 ), x1 - x0), ('N', Fr( x0, y1, 0, -1 ), x1 - x0), ('E', Fr( x1, y1, -1, 0 ), y1 - y0), ('W', Fr( x0, y0, 1, 0 ), y1 - y0) } )
	{
		var cut = gaps.Where( g => g.side == s ).Select( g => (a: s == 'S' ? x1 - g.c : s == 'N' ? g.c - x0 : s == 'E' ? y1 - g.c : g.c - y0, g.half) ).OrderBy( g => g.a ).ToList(); float at = 0; cut.Add( (l + 9, 9) );
		foreach ( var (a, h) in cut )
		{
			float e = MathF.Min( a - h, l ); if ( e - at > .05f )
			{
				B( ds ); string m = dado > 0 ? WOOD : PLASTER; OB5( f, m, at, e, .035f, zf, zf + .16f );
				if ( dado > 0 ) { B( ds + "d" ); FQ( f, m, V3( at, .012f, zf + .16f ), V3( e, .012f, zf + .16f ), V3( e, .012f, zf + dado ), V3( at, .012f, zf + dado ) ); B( ds ); OB5( f, m, at, e, .055f, zf + dado, zf + dado + .055f ); int n = Math.Max( 1, (int)MathF.Round( (e - at) / .95f ) ); float w = (e - at) / n; for ( int i = 0; i < n; i++ ) OB5( f, m, at + w * i + .1f, at + w * (i + 1) - .1f, .032f, zf + .27f, zf + dado - .1f ); }
			}
			at = a + h;
		}
	}
}
void Desk( float x, float y, float z, float yaw, string id = "wooden_desk_02", bool pc = true )
{
	var fw = Rotation.FromYaw( yaw ).Forward; var o = V3( x, y, z ); Put( id, o, yaw, root ); Put( S + "office/office_chair/office_chair.vmdl", o + fw * .78f, yaw + 172, root ); if ( pc ) { Put( S + "office/computer_monitor_01/computer_monitor_01.vmdl", o - fw * .02f + Vector3.Up * .864f, yaw + 6, root ); }
}
// Bench pew facing +n.
void Pew( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z )
{
	B( "oak" ); OB( f, WOOD, a0, a1, d, d + .45f, z + .4f, z + .45f ); OB( f, WOOD, a0, a1, d - .05f, d, z + .25f, z + .95f ); OB( f, WOOD, a0, a1, d - .07f, d + .03f, z + .95f, z + 1f ); B( "oakd" ); foreach ( var a in new[] { a0, (a0 + a1) / 2, a1 } ) OB( f, WOOD, a - .035f, a + .035f, d - .06f, d + .44f, z, z + (a == a0 || a == a1 ? .66f : .4f) );
}
void Chandelier( float x, float y, float z, float top, float r, int n )
{
	B( "gold" ); Tube( METAL, V3( x, y, z + .5f ), V3( x, y, top ), .018f, -1, 6, false ); Lathe( METAL, V3( x, y, top - .1f ), 12, (.04f, 0), (.16f, .06f), (.16f, .1f) ); Rev( METAL, x, y, new[] { (.02f, z - .3f), (.1f, z - .22f), (.05f, z - .1f), (.12f, z + .05f), (.05f, z + .25f), (.02f, z + .5f) }, 10 );
	Rev( METAL, x, y, new[] { (r - .03f, z - .03f), (r + .03f, z - .03f), (r + .03f, z + .03f), (r - .03f, z + .03f), (r - .03f, z - .03f) }, 16 ); for ( int i = 0; i < n; i++ ) { float a = 360f * i / n; if ( i % 2 == 0 ) { Tube( METAL, Pol( x, y, .08f, a, z ), Pol( x, y, r, a, z ), .012f, -1, 5, false ); Tube( METAL, Pol( x, y, .04f, a, z + .45f ), Pol( x, y, r, a, z + .02f ), .008f, -1, 4, false ); } var p = Pol( x, y, r, a, z ); B( "gold" ); Tube( METAL, p, p + Vector3.Up * .07f, .045f, .05f, 5, false ); B( "emitS" ); Rev( EMIT, p.x, p.y, new[] { (.05f, z + .06f), (.1f, z + .16f), (0f, z + .27f) }, 6 ); B( "gold" ); }
}
void Flag( Vector3 p, float h, Vector3 dir, float w, float ht, int kind )
{	// flying flag on a tapered pole; kind 0 stars and stripes, 1 county, 2 city
	B( "whiteS" ); Tube( METAL, p, p + Vector3.Up * h, .075f, .035f, 12, true ); B( "gold" ); Rev( METAL, p.x, p.y, new[] { (.0f, p.z + h - .02f), (.09f, p.z + h + .06f), (.09f, p.z + h + .1f), (0f, p.z + h + .19f) }, 10 ); B( "bronzeS" ); Rev( METAL, p.x, p.y, new[] { (.2f, p.z), (.2f, p.z + .08f), (.11f, p.z + .16f), (.09f, p.z + .3f) }, 14 );
	var perp = V3( -dir.y, dir.x, 0 ); float top = p.z + h - .15f; const int N = 12;
	Vector3 C( float s, float t ) => V3( p.x, p.y, top - t * ht ) + dir * (.06f + s * w) + perp * (MathF.Sin( s * 7.5f + t * .9f ) * .13f * (.25f + s) * w * .5f) - Vector3.Up * (s * s * .16f * ht + .04f * MathF.Sin( s * 6 ));
	void Cell( string st, float s0, float s1, float t0, float t1 ) { B( st ); var q = new[] { C( s0, t1 ), C( s1, t1 ), C( s1, t0 ), C( s0, t0 ) }; var uv = new Vector2[] { new( s0, t1 ), new( s1, t1 ), new( s1, t0 ), new( s0, t0 ) }; Face( PLAIN, q, uv ); Face( PLAIN, q.Reverse().Select( v => v + perp * .0f ).ToArray(), uv.Reverse().ToArray() ); }
	for ( int i = 0; i < N; i++ )
	{
		float s0 = i / (float)N, s1 = (i + 1f) / N; if ( kind == 0 ) for ( int j = 0; j < 13; j++ ) Cell( j < 7 && i < 5 ? "flagb" : j % 2 == 0 ? "flagr" : "flagw", s0, s1, j / 13f, (j + 1) / 13f );
		else for ( int j = 0; j < 6; j++ ) Cell( kind == 1 ? (i < 3 || i > 8 ? "flagg" : MathF.Abs( j - 2.5f ) < 1.6f && MathF.Abs( i - 5.5f ) < 1.2f ? "gold" : "flagw") : (j < 2 || j > 3 ? "flagb" : "gold"), s0, s1, j / 6f, (j + 1) / 6f );
	}
	if ( kind == 0 ) { B( "flagw" ); for ( int r = 0; r < 5; r++ ) for ( int k = 0; k < 6; k++ ) { float s = .035f + k * .066f, t = .05f + r * .105f; foreach ( int sd in new[] { -1, 1 } ) { var q = new[] { C( s, t + .02f ), C( s + .02f, t + .02f ), C( s + .02f, t - .02f ), C( s, t - .02f ) }.Select( v => v + perp * (.012f * -sd) ).ToArray(); Face( PLAIN, sd > 0 ? q : q.Reverse().ToArray() ); } } }
}
void IndoorFlag( float x, float y, float z, string a, string b )
{	// furled flag on a floor stand
	B( "gold" ); Rev( METAL, x, y, new[] { (.2f, z), (.2f, z + .04f), (.06f, z + .1f), (.02f, z + .16f), (.018f, z + 2.35f), (.05f, z + 2.4f), (0f, z + 2.52f) }, 10 ); for ( int i = 0; i < 12; i++ ) { B( i % 3 == 0 ? b : a ); float t0 = i * 30, t1 = t0 + 30, r0 = i % 2 == 0 ? .05f : .12f, r1 = i % 2 == 0 ? .12f : .05f; Face( PLAIN, new[] { Pol( x, y, r0 * 1.7f, t0, z + .75f ), Pol( x, y, r1 * 1.7f, t1, z + .75f ), Pol( x, y, r1 * .6f, t1, z + 2.25f ), Pol( x, y, r0 * .6f, t0, z + 2.25f ) } ); }
}
void Seal( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z, float r, string ring, string field, string l1, string l2 )
{	// round county seal: rim, field and a mountain over water
	var c = At( f, a, d, z ); B( ring ); Tube( METAL, c, c + f.n * .05f, r, -1, 40 ); B( field ); Tube( PLAIN, c + f.n * .05f, c + f.n * .058f, r * .9f, -1, 40 ); B( ring ); Tube( METAL, c + f.n * .058f, c + f.n * .064f, r * .66f, -1, 40 ); B( "cream" ); Tube( PLAIN, c + f.n * .064f, c + f.n * .068f, r * .62f, -1, 40 );
	var g = (At( f, a, d + .07f, 0 ), f.u, f.n); B( "green" ); FQ( g, PLAIN, V3( -r * .5f, 0, z - r * .12f ), V3( r * .12f, 0, z - r * .12f ), V3( -r * .16f, 0, z + r * .36f ) ); FQ( g, PLAIN, V3( -r * .05f, .002f, z - r * .12f ), V3( r * .52f, .002f, z - r * .12f ), V3( r * .22f, .002f, z + r * .24f ) ); B( "flagb" ); foreach ( float q in new[] { .2f, .32f, .44f } ) OB( g, PLAIN, -r * (.62f - q * .6f), r * (.62f - q * .6f), 0, .004f, z - r * q - r * .03f, z - r * q + r * .03f );
	Text( l1, At( f, a, d + .075f, z + r * .77f ), f.n, r * .11f, new Color( .93f, .8f, .45f ), "Georgia" ); Text( l2, At( f, a, d + .075f, z - r * .77f ), f.n, r * .11f, new Color( .93f, .8f, .45f ), "Georgia" );
}
// Fluted column with Attic base and Ionic capital; volutes face +/- the axis n.
void Column( float x, float y, float z0, float z1, float r, Vector3 n, string st )
{
	B( st ); var f = Fr( x, y, n.x, n.y ); OB( f, TRIM, -r * 1.42f, r * 1.42f, -r * 1.42f, r * 1.42f, z0, z0 + r * .42f ); B( st + "S" ); float b = z0 + r * .42f, top = z1 - r * .95f; Rev( TRIM, x, y, new[] { (r * 1.38f, b), (r * 1.42f, b + r * .16f), (r * 1.36f, b + r * .32f), (r * 1.14f, b + r * .36f), (r * 1.12f, b + r * .5f), (r * 1.24f, b + r * .56f), (r * 1.24f, b + r * .72f), (r * 1.06f, b + r * .8f), (r, b + r * .95f) }, 24 );
	const int F0 = 20; B( st ); float s0 = b + r * .95f; float R( float t ) => r * (1 - .16f * MathF.Pow( t, 1.6f )); var lv = new[] { 0f, .35f, .7f, 1f }; float rep = repeat[TRIM];
	for ( int k = 0; k + 1 < lv.Length; k++ ) for ( int i = 0; i < F0; i++ )
	{
		float za = s0 + (top - s0) * lv[k], zb = s0 + (top - s0) * lv[k + 1], ra = R( lv[k] ), rb = R( lv[k + 1] ), w = 360f / F0; var an = new[] { 0f, .16f, .36f, .8f, 1f }; var dp = new[] { 1f, 1f, .925f, .925f, 1f }; an = new[] { 0f, .2f, .42f, .78f, 1f };
		for ( int j = 0; j < 4; j++ ) { float t0 = (i + an[j]) * w, t1 = (i + an[j + 1]) * w; Face( TRIM, new[] { Pol( x, y, ra * dp[j], t0, za ), Pol( x, y, ra * dp[j + 1], t1, za ), Pol( x, y, rb * dp[j + 1], t1, zb ), Pol( x, y, rb * dp[j], t0, zb ) }, new Vector2[] { new( t0 * D2R * r / rep, -za / rep ), new( t1 * D2R * r / rep, -za / rep ), new( t1 * D2R * r / rep, -zb / rep ), new( t0 * D2R * r / rep, -zb / rep ) } ); }
	}
	float rt = r * .84f; B( st + "S" ); Rev( TRIM, x, y, new[] { (rt, top), (rt * 1.1f, top + r * .06f), (rt * 1.1f, top + r * .14f), (rt, top + r * .18f), (rt * 1.02f, top + r * .3f), (rt * 1.3f, top + r * .52f), (rt * 1.3f, top + r * .6f) }, 24 );
	foreach ( int s in new[] { -1, 1 } ) { float zc = top + r * .38f, a = s * r * 1.02f; foreach ( var (rr, dd) in new[] { (.36f, 1.02f), (.25f, 1.07f), (.12f, 1.12f) } ) Tube( TRIM, At( f, a, -r * dd, zc ), At( f, a, r * dd, zc ), r * rr, -1, 16 ); }
	B( st ); OB( f, TRIM, -r * 1.02f, r * 1.02f, -r * .98f, r * .98f, top + r * .56f, top + r * .72f ); OB( f, TRIM, -r * 1.22f, r * 1.22f, -r * 1.12f, r * 1.12f, top + r * .72f, z1 );
}
void Hip( float x0, float x1, float y0, float y1, float z, float rise, string m, string st )
{	// hipped roof, ridge along the longer side; courses follow the eaves
	bool alongX = x1 - x0 > y1 - y0; float h = MathF.Min( x1 - x0, y1 - y0 ) / 2, sl = MathF.Sqrt( h * h + rise * rise ), r = repeat.GetValueOrDefault( m, 3.2512f ); var a = alongX ? V3( x0 + h, (y0 + y1) / 2, z + rise ) : V3( (x0 + x1) / 2, y0 + h, z + rise ); var b = alongX ? V3( x1 - h, (y0 + y1) / 2, z + rise ) : V3( (x0 + x1) / 2, y1 - h, z + rise );
	Vector3 A = V3( x0, y0, z ), Bb = V3( x1, y0, z ), C = V3( x1, y1, z ), D = V3( x0, y1, z ); B( st );
	void P( Vector3 e0, Vector3 e1, params Vector3[] up ) { var u = (e1 - e0).Normal; Vector2 T( Vector3 v ) => new( Vector3.Dot( v - e0, u ) / r, -(v.z - z) / rise * sl / r ); var q = new[] { e0, e1 }.Concat( up ).ToArray(); Face( m, q, q.Select( T ).ToArray() ); }
	if ( alongX ) { P( A, Bb, b, a ); P( Bb, C, b ); P( C, D, a, b ); P( D, A, a ); } else { P( A, Bb, a ); P( Bb, C, b, a ); P( C, D, b ); P( D, A, a, b ); }
	B( "copper" ); Bar( METAL, a, b, .3f, .14f ); foreach ( var (p, q) in alongX ? new[] { (A, a), (D, a), (Bb, b), (C, b) } : new[] { (A, a), (Bb, a), (C, b), (D, b) } ) Bar( METAL, p, q, .22f, .12f );
}


// ================= IRONVALE CITY HALL =================
const float S0 = 43.15f;
{
	const float cx = -374.5f, yc = -120.5f, F = 44.65f, L2 = 49.75f, C1 = 49.25f, C2 = 54.2f, R = 54.9f, E = 55.12f, X0 = -405.5f, X1 = -343.5f, WY0 = -134, WY1 = -107, PX0 = cx - 10.5f, PX1 = cx + 10.5f, PY0 = -136, PY1 = -101.5f, QY0 = -140.5f, T = .5f, AH = 1.663f;
	var warm = new Color( 1f, .86f, .66f );
	// ---- facades ----
	void Facade( string area, (Vector3 o, Vector3 u, Vector3 n) f, float L, bool ends, float[] pil, params (float c, char g, char u)[] bays )
	{
		bld = area; var ops = new List<(float, float, float, float)>(); float e0 = ends ? -.07f : 0, e1 = ends ? L + .07f : L; var solid = new List<(float c, float hw)>();
		foreach ( var (c, g, u) in bays )
		{
			if ( g == 'w' ) ops.Add( (c - .85f, c + .85f, F + .85f, F + 4f) ); if ( g is 'd' or 'm' ) ops.Add( (c - DW, c + DW, F, F + 4.35f) ); if ( g == 's' ) ops.Add( (c - 1.4f, c + 1.4f, 48f, 53f) ); else if ( u == 'w' ) ops.Add( (c - .8f, c + .8f, L2 + .85f, L2 + 3.3f) );
			if ( g != 'n' && g != 's' ) solid.Add( (c, g is 'd' or 'm' ? DW : .85f) );
		}
		Wall( f, L, 42.5f, E, T, STONE, PLASTER, "lime", "cream", ops.ToArray() );
		// banded rustication, broken at the openings
		B( "lime" ); for ( int k = 0; k < 8; k++ )
		{
			float z0 = F + .1f + k * .555f, z1 = z0 + .5f, at = e0; foreach ( var b in bays.Where( b => b.g is not 'n' ).OrderBy( b => b.c ).Append( (c: 1e6f, g: 'x', u: 'n') ) )
			{
				float hw = b.g is 'd' or 'm' ? DW : b.g == 's' ? 1.4f : .85f, top = b.g is 'd' or 'm' ? F + 4.35f : b.g == 's' ? 99 : F + 4f, bot = b.g is 'w' or 'b' ? F + .7f : b.g == 's' ? 47.8f : 0; if ( b.g != 'x' && (z1 < bot + .03f || z0 > top - .03f) ) continue; float e = MathF.Min( b.c - hw, e1 ); if ( b.g != 'x' ) { OB5( f, STONE, at, e, .07f, z0, z1 ); at = b.c + hw; } else OB5( f, STONE, at, e1, .07f, z0, z1 );
			}
		}
		foreach ( var (c, g, u) in bays )
		{
			if ( g == 'w' ) { ArchFill( f, STONE, "lime", c, .85f, F + 3.2f, F + 4f, .07f, -.2f ); Archivolt( f, STONE, "lime", c, .85f, F + 3.2f, F + 4f, .24f, .13f ); CWin( f, c - .85f, c + .85f, F + .85f, F + 4f, "bronze", 2, new[] { F + 1.95f, F + 3.15f } ); B( "lime" ); OB5( f, STONE, c - 1.05f, c + 1.05f, .16f, F + .7f, F + .85f ); }
			if ( g == 'b' ) { B( "limed" ); FQ( f, STONE, V3( c - .85f, .012f, F + .85f ), V3( c + .85f, .012f, F + .85f ), V3( c + .85f, .012f, F + 4f ), V3( c - .85f, .012f, F + 4f ) ); ArchFill( f, STONE, "lime", c, .85f, F + 3.2f, F + 4f, .07f, .012f, false ); Archivolt( f, STONE, "lime", c, .85f, F + 3.2f, F + 4f, .24f, .13f ); B( "lime" ); OB5( f, STONE, c - 1.05f, c + 1.05f, .16f, F + .7f, F + .85f ); OB5( f, STONE, c - .5f, c + .5f, .05f, F + 1.25f, F + 2.9f ); }
			if ( g is 'd' or 'm' )
			{
				ArchFill( f, STONE, "lime", c, DW, F + 3.1f, F + 4.35f, .07f, -.2f, true, 16 ); Archivolt( f, STONE, "lime", c, DW, F + 3.1f, F + 4.35f, .28f, .15f, true, 16 ); CWin( f, c - DW, c + DW, F + DH, F + 4.35f, "bronze", 4, Array.Empty<float>(), .2f ); B( "limed" ); OB( f, STONE, c - DW, c + DW, -T, .1f, F - .2f, F + .004f );
				var p = At( f, c, -.3f, F + .005f ); float yaw = MathF.Atan2( -f.n.y, -f.n.x ) / D2R; bool open = g == 'd' || MathF.Abs( c - 10.5f ) < 1; DoubleAt( p.x, p.y, p.z, yaw, open ? 92 : 0, open ? 92 : 0 );
			}
			if ( g == 's' ) { ArchFill( f, STONE, "lime", c, 1.4f, 51.65f, 53f, .06f, -.2f, true, 16 ); Archivolt( f, STONE, "lime", c, 1.4f, 51.65f, 53f, .24f, .12f, true, 16 ); CWin( f, c - 1.4f, c + 1.4f, 48f, 53f, "bronze", 4, new[] { 49.2f, 50.4f, 51.6f } ); B( "lime" ); OB5( f, STONE, c - 1.7f, c + 1.7f, .18f, 47.84f, 48f ); }
			else if ( u is 'w' or 'b' )
			{
				float z0 = L2 + .85f, z1 = L2 + 3.3f; if ( u == 'w' ) CWin( f, c - .8f, c + .8f, z0, z1, "bronze", 2, new[] { z0 + 1.65f } ); else { B( "limed" ); FQ( f, STONE, V3( c - .8f, .012f, z0 ), V3( c + .8f, .012f, z0 ), V3( c + .8f, .012f, z1 ), V3( c - .8f, .012f, z1 ) ); }
				B( "lime" ); OB5( f, STONE, c - 1.02f, c - .8f, .08f, z0, z1 ); OB5( f, STONE, c + .8f, c + 1.02f, .08f, z0, z1 ); OB5( f, STONE, c - 1.02f, c + 1.02f, .08f, z1, z1 + .22f ); OB5( f, STONE, c - 1.15f, c + 1.15f, .24f, z1 + .22f, z1 + .33f ); OB5( f, STONE, c - 1.12f, c + 1.12f, .2f, z0 - .13f, z0 ); foreach ( int q in new[] { -1, 1 } ) OB5( f, STONE, c + q * .9f - .09f, c + q * .9f + .09f, .14f, z0 - .4f, z0 - .13f );
				if ( Array.FindIndex( bays, b => b.c == c ) % 2 == bays.Length / 2 % 2 ) TriPed( f, STONE, c, 1.15f, z1 + .3f, .42f, .26f );
			}
		}
		// giant-order pilasters and fine ashlar joints on the upper storey
		B( "lime" ); foreach ( var a in pil ) { OB5( f, STONE, a - .3f, a + .3f, .15f, L2 + .6f, 53.0f ); OB5( f, STONE, a - .37f, a + .37f, .21f, L2 + .06f, L2 + .6f ); OB5( f, STONE, a - .34f, a + .34f, .19f, 52.86f, 52.94f ); OB5( f, STONE, a - .36f, a + .36f, .2f, 53.0f, 53.14f ); OB5( f, STONE, a - .41f, a + .41f, .25f, 53.14f, 53.36f ); }
		B( "joint" ); int row = 0; for ( float z = L2 + .1f; z < 53.3f; z += .55f, row++ )
		{
			float at = 0; foreach ( var b in bays.Where( b => b.g == 's' || b.u is 'w' or 'b' ).OrderBy( b => b.c ).Append( (c: 1e6f, g: 'x', u: 'n') ) ) { float hw = b.g == 's' ? 1.7f : 1.18f; bool hit = b.g == 'x' || z > (b.g == 's' ? 47.8f : L2 + .4f) && z < L2 + 4.1f; if ( !hit ) continue; float e = MathF.Min( b.c - hw, L ); if ( e > at ) FQ( f, PLAIN, V3( at, .012f, z ), V3( e, .012f, z ), V3( e, .012f, z + .018f ), V3( at, .012f, z + .018f ) ); at = b.c + hw; }
		}
		// inside trim
		var inn = (f.o - f.n * T, f.u * -1, f.n * -1); foreach ( var (c, g, u) in bays ) { if ( g == 'w' ) Casing( inn, -c - .85f, -c + .85f, F + .85f, F + 4f, "white" ); if ( g != 's' && u == 'w' ) Casing( inn, -c - .8f, -c + .8f, L2 + .85f, L2 + 3.3f, "white" ); if ( g == 's' ) Casing( inn, -c - 1.4f, -c + 1.4f, 48f, 53f, "white" ); }
	}
	float[] cs5 = { 2.25f, 6.25f, 10.25f, 14.25f, 18.25f }, p5 = { .4f, 4.25f, 8.25f, 12.25f, 16.25f, 20.1f }, p7 = { .4f, 3.86f, 7.71f, 11.57f, 15.43f, 19.29f, 23.14f, 26.6f };
	var w5 = cs5.Select( c => (c, 'w', 'w') ).ToArray(); var e7 = Enumerable.Range( 0, 7 ).Select( i => (c: 13.5f + (i - 3) * 3.857f, i) ).ToArray();
	var fSE = Fr( PX1, WY0, 0, -1 ); var fSW = Fr( X0, WY0, 0, -1 ); var fE = Fr( X1, WY0, 1, 0 ); var fW = Fr( X0, WY1, -1, 0 ); var fNE = Fr( X1, WY1, 0, 1 ); var fNW = Fr( PX0, WY1, 0, 1 ); var fS = Fr( PX0, PY0, 0, -1 ); var fN = Fr( PX1, PY1, 0, 1 );
	Facade( "CH South", fSE, 20.5f, true, p5, w5 ); Facade( "CH South", fSW, 20.5f, true, p5, w5 ); Facade( "CH North", fNE, 20.5f, true, p5, w5 ); Facade( "CH North", fNW, 20.5f, true, p5, w5 );
	Facade( "CH East", fE, 27, false, p7, e7.Select( b => (b.c, b.i == 3 ? 'd' : 'w', 'w') ).ToArray() ); Facade( "CH West", fW, 27, false, p7, e7.Select( b => (b.c, b.i is > 1 and < 5 ? 'b' : 'w', b.i is > 1 and < 5 ? 'b' : 'w') ).ToArray() );
	Facade( "CH South", fS, 21, true, new[] { .5f, 4.5f, 8.5f, 12.5f, 16.5f, 20.5f }, (2.5f, 'w', 'w'), (6.5f, 'm', 'w'), (10.5f, 'm', 'w'), (14.5f, 'm', 'w'), (18.5f, 'w', 'w') );
	Facade( "CH North", fN, 21, true, new[] { .45f, 5.2f, 8.3f, 12.7f, 15.8f, 20.55f }, (2.8f, 'w', 'w'), (10.5f, 's', 'n'), (18.2f, 'w', 'w') );
	Facade( "CH South", Fr( PX1, PY0, 1, 0 ), 2, false, Array.Empty<float>() ); Facade( "CH South", Fr( PX0, WY0, -1, 0 ), 2, false, Array.Empty<float>() ); Facade( "CH North", Fr( PX1, WY1, 1, 0 ), 5.5f, false, new[] { 5.05f } ); Facade( "CH North", Fr( PX0, PY1, -1, 0 ), 5.5f, false, new[] { .45f } );
	cancellationToken.ThrowIfCancellationRequested();

	// ---- continuous mouldings ----
	bld = "CH Mouldings"; Vector2[] body = { new( X0, WY0 ), new( PX0, WY0 ), new( PX0, PY0 ), new( PX1, PY0 ), new( PX1, WY0 ), new( X1, WY0 ), new( X1, WY1 ), new( PX1, WY1 ), new( PX1, PY1 ), new( PX0, PY1 ), new( PX0, WY1 ), new( X0, WY1 ) }; var crown = body.ToArray(); crown[2] = new( PX0, QY0 ); crown[3] = new( PX1, QY0 );
	var broken = body[9..].Concat( body[..9] ).Prepend( new Vector2( cx - 1.72f, PY1 ) ).Append( new Vector2( cx + 1.72f, PY1 ) ).ToArray();   // string courses stop at the tall stair window
	B( "granite" ); Sweep( GRANITE, new Vector2[] { new( 0, 42.6f ), new( .2f, 42.6f ), new( .2f, F - .22f ), new( .1f, F - .16f ) }, body, true ); B( "lime" ); Sweep( TRIM, new Vector2[] { new( .1f, F - .16f ), new( .17f, F - .13f ), new( .17f, F - .04f ), new( .0f, F + .06f ) }, body, true );
	Sweep( TRIM, new Vector2[] { new( 0, 49.12f ), new( .09f, 49.16f ), new( .09f, 49.34f ), new( .2f, 49.44f ), new( .24f, 49.54f ), new( .24f, 49.62f ), new( 0, 49.72f ) }, broken ); Sweep( TRIM, new Vector2[] { new( 0, L2 + .44f ), new( .05f, L2 + .47f ), new( .05f, L2 + .55f ), new( 0, L2 + .58f ) }, broken );
	Sweep( TRIM, new Vector2[] { new( 0, 53.36f ), new( .1f, 53.36f ), new( .1f, 53.58f ), new( .13f, 53.6f ), new( .13f, 53.82f ), new( .2f, 53.9f ), new( .2f, 53.95f ), new( .07f, 53.97f ), new( .07f, 54.42f ), new( .16f, 54.48f ), new( .16f, 54.62f ), new( .52f, 54.66f ), new( .52f, 54.82f ), new( .58f, 54.86f ), new( .67f, 54.98f ), new( .7f, 55.06f ), new( .7f, 55.1f ), new( 0, 55.18f ) }, crown, true );
	for ( int i = 0; i < crown.Length; i++ ) { var a = crown[i]; var b = crown[(i + 1) % crown.Length]; var d = (b - a).Normal; var f = Fr( a.x, a.y, d.y, -d.x ); float l = (b - a).Length; for ( float q = -.1f; q < l + .05f; q += .4f ) OB5( f, TRIM, q, q + .2f, .4f, 54.47f, 54.63f ); }
	// parapet balustrades (the portico gable stands in the middle)
	bld = "CH Parapet"; Balus( fSE, .6f, 20.6f, -.2f, 55.15f, .95f, "lime", p5.Skip( 1 ).Append( 20.3f ).ToArray() ); Balus( fSW, 0, 20f, -.2f, 55.15f, .95f, "lime", p5.Take( 5 ).Append( .2f ).ToArray() ); Balus( fE, .36f, 26.64f, -.2f, 55.15f, .95f, "lime", p7[1..7] ); Balus( fW, .36f, 26.64f, -.2f, 55.15f, .95f, "lime", p7[1..7] ); Balus( fNE, .1f, 20.5f, -.2f, 55.15f, .95f, "lime", p5.Take( 5 ).ToArray() ); Balus( fNW, 0f, 20.4f, -.2f, 55.15f, .95f, "lime", p5.Skip( 1 ).ToArray() ); Balus( fN, .04f, 20.96f, -.2f, 55.15f, .95f, "lime", .3f, 5.2f, 8.3f, 12.7f, 15.8f, 20.7f ); Balus( Fr( PX1, WY1, 1, 0 ), 0, 5.14f, -.2f, 55.15f, .95f, "lime" ); Balus( Fr( PX0, PY1, -1, 0 ), .36f, 5.5f, -.2f, 55.15f, .95f, "lime" );
	B( "base" ); Top( BITUMEN, X0 + .2f, X1 - .2f, WY0 + .2f, WY1 - .2f, R ); Top( BITUMEN, PX0 + .2f, PX1 - .2f, WY1 - .2f, PY1 - .2f, R ); Top( BITUMEN, PX0 + .2f, PX1 - .2f, PY0, WY0 + .2f, R );
	Hip( X0 + 1.1f, PX0 + 1.4f, WY0 + 1.1f, WY1 - 1.1f, R + .15f, 2.7f, SLATE, "base" ); Hip( PX1 - 1.4f, X1 - 1.1f, WY0 + 1.1f, WY1 - 1.1f, R + .15f, 2.7f, SLATE, "base" ); B( "copper" ); foreach ( var (a, b) in new[] { (X0 + 1.05f, PX0 + 1.4f), (PX1 - 1.4f, X1 - 1.05f) } ) OB( Fr( a, WY1 - 1.05f, 0, 1 ), METAL, a - b, 0, -24.9f, 0, R, R + .16f );
	foreach ( var (x, y) in new[] { (-380.5f, -106.5f), (-368.5f, -106.5f) } ) Put( "aircon_unit_large_64x64_a", V3( x, y, R ), 0, root ); foreach ( var (id, x, y) in new[] { (1, -376.5f, -105f), (4, -372f, -105.6f), (5, -374f, -108.6f) } ) Put( S + $"industrial/roof_vents/roof_vent_{id}.vmdl", V3( x, y, R ), 0, root );

	// ---- portico: six Ionic columns, coffered soffit, pediment, copper roof ----
	bld = "CH Portico"; var ps = Fr( cx, QY0, 0, -1 ); B( "step" ); OB( Fr( cx, PY0, 0, -1 ), STONE, -10.75f, 10.75f, .0f, 5.2f, 42.6f, F ); B( "stepd" ); for ( int i = -5; i < 5; i++ ) OB( Fr( cx, PY0, 0, -1 ), PLAIN, i * 2f + .985f, i * 2f + 1.0f, .1f, 5.2f, F, F + .003f );
	for ( int i = 0; i < 6; i++ ) Column( cx - 10 + i * 4, QY0 + .55f, F, 53.36f, .47f, V3( 0, -1, 0 ), "lime" ); B( "lime" ); OB( ps, STONE, -10.5f, 10.5f, -.95f, 0, 53.36f, E ); foreach ( int s in new[] { -1, 1 } ) OB( Fr( cx + s * 10.02f, QY0 + .95f, 0, 1 ), STONE, -.48f, .48f, 0, 3.6f, 53.36f, E );
	B( "white" ); Under( PLASTER, PX0 + .9f, PX1 - .9f, QY0 + .9f, PY0, 54.3f ); B( "lime" ); for ( int i = 1; i < 5; i++ ) OB( Fr( cx - 10 + i * 4, PY0, 0, -1 ), STONE, -.35f, .35f, 0, 3.6f, 53.6f, 54.31f ); for ( int i = 0; i < 5; i++ ) { var c = Fr( cx - 8 + i * 4, -137.85f, 0, -1 ); B( "limed" ); foreach ( var (a0, a1, d0, d1) in new[] { (-1.65f, 1.65f, 1.3f, 1.6f), (-1.65f, 1.65f, -1.7f, -1.4f), (-1.65f, -1.35f, -1.4f, 1.3f), (1.35f, 1.65f, -1.4f, 1.3f) } ) OB( c, STONE, a0, a1, d0, d1, 54.12f, 54.3f ); }
	foreach ( int s in new[] { -1, 0, 1 } ) { float x = cx + s * 4, y = -138.2f; B( "bronzeS" ); Tube( METAL, V3( x, y, 51.4f ), V3( x, y, 54.3f ), .016f, -1, 6, false ); Rev( METAL, x, y, new[] { (.03f, 50.18f), (.24f, 50.3f), (.24f, 50.36f) }, 8 ); Rev( METAL, x, y, new[] { (.27f, 51.1f), (.27f, 51.16f), (.1f, 51.36f), (.03f, 51.5f) }, 8 ); for ( int i = 0; i < 8; i++ ) Tube( METAL, Pol( x, y, .24f, i * 45, 50.34f ), Pol( x, y, .27f, i * 45, 51.12f ), .012f, -1, 4, false ); B( "emitS" ); Rev( EMIT, x, y, new[] { (.05f, 50.42f), (.13f, 50.5f), (.13f, 50.85f), (.04f, 50.95f) }, 8 ); }
	Text( "IRONVALE CITY HALL", At( ps, 0, .1f, 54.19f ), ps.n, .3f, new Color( .16f, .13f, .1f ), "Georgia" );
	const float RISE = 2.05f; float yB = yc - 8.2f; B( "limed" ); FQ( ps, STONE, V3( -10.4f, -.25f, E ), V3( 10.4f, -.25f, E ), V3( 0, -.25f, E + RISE ) ); B( "lime" );
	foreach ( int s in new[] { -1, 1 } ) { var a = V3( cx + s * 11.2f, 0, E + .08f ); var b = V3( cx, 0, E + RISE + .14f ); foreach ( var (y, w, dz, h) in new[] { (QY0 - .02f, .5f, -.1f, .3f), (QY0 - .2f, .9f, .12f, .16f), (QY0 - .28f, 1.06f, .24f, .1f) } ) Bar( TRIM, a.WithY( y ) + Vector3.Up * dz, b.WithY( y ) + Vector3.Up * dz, w, h ); }
	Seal( ps, 0, -.25f, E + .88f, .62f, "gold", "green", "IRONVALE", "1887" ); B( "lime" ); foreach ( int s in new[] { -1, 1 } ) { for ( int i = 0; i < 5; i++ ) { float a = s * (1.35f + i * .95f), h = .95f - i * .19f; Rev( TRIM, cx + a, QY0 + .24f, new[] { (.14f + h * .1f, E + .02f), (.24f * h + .06f, E + h * .45f), (.05f, E + h * .95f) }, 8, false, false, 180, 360 ); } }
	B( "copper" ); foreach ( int s in new[] { -1, 1 } ) { var e = V3( cx + s * 11.25f, 0, E + .36f ); var t = V3( cx, 0, E + RISE + .46f ); var q = new[] { e.WithY( QY0 - .82f ), e.WithY( yB ), t.WithY( yB ), t.WithY( QY0 - .82f ) }; if ( s < 0 ) q = q.Reverse().ToArray(); Face( METAL, q ); for ( float y = QY0 - .3f; y < yB; y += .62f ) Bar( METAL, e.WithY( y ) + Vector3.Up * .02f, t.WithY( y ) + Vector3.Up * .02f, .045f, .06f ); B( "lime" ); Quad( STONE, s > 0 ? e.WithY( PY0 ).WithZ( R ) : e.WithY( yB ).WithZ( R ), s > 0 ? e.WithY( yB ).WithZ( R ) : e.WithY( PY0 ).WithZ( R ), s > 0 ? e.WithY( yB ) : e.WithY( PY0 ), s > 0 ? e.WithY( PY0 ) : e.WithY( yB ) ); B( "copper" ); }
	Bar( METAL, V3( cx, QY0 - .8f, E + RISE + .5f ), V3( cx, yB, E + RISE + .5f ), .24f, .12f );
	// broad steps, cheek walls with lanterns, ramp
	bld = "CH Steps"; var st = Fr( cx, PY0 - 5.2f, 0, -1 ); for ( int i = 0; i < 9; i++ ) { float d = i * .34f, z = F - .15f * (i + 1); B( "step" ); FQ( st, STONE, V3( -8.4f, d, z ), V3( 8.4f, d, z ), V3( 8.4f, d, z + .15f ), V3( -8.4f, d, z + .15f ) ); FQ( st, STONE, V3( -8.4f, d + .34f, z ), V3( 8.4f, d + .34f, z ), V3( 8.4f, d, z ), V3( -8.4f, d, z ) ); B( "stepd" ); OB5( st, PLAIN, -8.4f, 8.4f, d + .012f, z + .11f, z + .152f ); } B( "step" ); FQ( st, STONE, V3( -8.4f, 3.06f, S0 - .1f ), V3( 8.4f, 3.06f, S0 - .1f ), V3( 8.4f, 3.06f, S0 + .15f ), V3( -8.4f, 3.06f, S0 + .15f ) );
	foreach ( int s in new[] { -1, 1 } )
	{
		float m = s * 9.55f; B( "granite" ); OB( st, GRANITE, m - 1.15f, m + 1.15f, -.05f, 3.6f, 42.6f, F - .12f ); B( "lime" ); OB( st, STONE, m - 1.22f, m + 1.22f, -.05f, 3.68f, F - .12f, F + .06f ); var q = At( st, m, 2.4f, F + .06f ); OB( Fr( q.x, q.y, 0, -1 ), STONE, -.42f, .42f, -.42f, .42f, q.z, q.z + .5f );
		B( "bronzeS" ); Rev( METAL, q.x, q.y, new[] { (.3f, q.z + .5f), (.3f, q.z + .58f), (.16f, q.z + .72f), (.09f, q.z + 1.0f), (.075f, q.z + 2.6f), (.13f, q.z + 2.68f), (.07f, q.z + 2.8f) }, 14 ); foreach ( var (dx, dz) in new[] { (0f, 3.0f), (-.5f, 2.62f), (.5f, 2.62f) } ) { B( "bronzeS" ); if ( dx != 0 ) Tube( METAL, q + V3( 0, 0, 2.45f ), q + V3( dx, 0, dz - .16f ), .025f, -1, 6 ); Rev( METAL, q.x + dx, q.y, new[] { (.03f, q.z + dz - .2f), (.11f, q.z + dz - .12f) }, 10 ); B( "emitS" ); Rev( EMIT, q.x + dx, q.y, new[] { (.1f, q.z + dz - .12f), (.19f, q.z + dz ), (.2f, q.z + dz + .08f), (.13f, q.z + dz + .22f), (0f, q.z + dz + .27f) }, 12 ); }
		B( "bronze" ); foreach ( float a in new[] { s * 2.8f } ) { Bar( METAL, At( st, a, -.1f, F + .92f ), At( st, a, 3.06f, S0 + .92f ), .05f, .05f ); for ( int i = 0; i < 4; i++ ) { float d = -.1f + i * 1.03f; int k = Math.Clamp( (int)MathF.Ceiling( d / .34f ), 0, 9 ); var b = At( st, a, d, F - .15f * k ); Tube( METAL, b, b.WithZ( F + .92f - MathF.Max( 0, (d + .1f) / 3.16f ) * 1.5f ), .022f, -1, 6 ); } }
	}
	B( "step" ); { float a0 = -363.6f, a1 = -346.2f, y0 = -138.1f, y1 = -136.2f; Quad( STONE, V3( a0, y0, F - .002f ), V3( a1, y0, S0 ), V3( a1, y1, S0 ), V3( a0, y1, F - .002f ) ); B( "granite" ); Quad( GRANITE, V3( a0, y0, 42.6f ), V3( a1, y0, 42.6f ), V3( a1, y0, S0 ), V3( a0, y0, F ) ); Quad( GRANITE, V3( a1, y1, 42.6f ), V3( a0, y1, 42.6f ), V3( a0, y1, F ), V3( a1, y1, S0 ) ); B( "bronze" ); foreach ( var y in new[] { y0 + .05f, y1 - .05f } ) { Rail( V3( a0 + .15f, y, F ), V3( a1, y, S0 ), 1f, 1.45f, true ); B( "lime" ); Bar( TRIM, V3( a0, y, F + .04f ), V3( a1, y, S0 + .04f ), .16f, .16f ); B( "bronze" ); } }
	Balus( Fr( PX0 - .25f, PY0, -1, 0 ), .1f, 5.1f, -.2f, F, 1.0f, "lime", .3f, 4.85f ); Balus( Fr( PX1 + .25f, -141.2f, 1, 0 ), .05f, 3.0f, -.2f, F, 1.0f, "lime", .3f, 2.75f );
	// east entrance on Civic Avenue
	bld = "CH East"; var es = Fr( X1, yc, 1, 0 ); for ( int i = 0; i < 10; i++ ) { float d0 = i == 0 ? 0 : .95f + (i - 1) * .27f, d1 = .95f + i * .27f, z = F - i * .15f; if ( i == 9 ) break; B( "step" ); OB( es, STONE, -2f, 2f, d0, d1, 42.9f, z ); B( "stepd" ); OB5( Fr( X1 + d1, yc, 1, 0 ), PLAIN, -2f, 2f, .012f, z - .04f, z + .002f ); }
	foreach ( int s in new[] { -1, 1 } ) { B( "granite" ); OB( es, GRANITE, s * 2.25f - .25f, s * 2.25f + .25f, 0, 3.3f, 42.6f, F - .75f ); B( "lime" ); OB( es, STONE, s * 2.25f - .3f, s * 2.25f + .3f, 0, 3.36f, F - .75f, F - .62f ); OB5( es, STONE, s * 1.95f - .3f, s * 1.95f + .3f, .22f, F, F + 4.45f ); OB5( es, STONE, s * 1.95f - .36f, s * 1.95f + .36f, .3f, F + 4.2f, F + 4.4f ); B( "bronze" ); Rail( At( es, s * 2.25f, .3f, F - .62f ), At( es, s * 2.25f, .95f, F - .62f ), 1.55f, .16f ); Bar( METAL, At( es, s * 2.25f, .95f, F + .93f ), At( es, s * 2.25f, 3.2f, S0 + 1.1f ), .045f, .045f ); Tube( METAL, At( es, s * 2.25f, 3.2f, F - .62f ), At( es, s * 2.25f, 3.2f, S0 + 1.1f ), .02f, -1, 6 ); }
	B( "lime" ); OB5( es, STONE, -2.4f, 2.4f, .3f, F + 4.45f, F + 4.62f ); Text( "MUNICIPAL OFFICES", At( es, 0, .18f, F + 4.86f ), es.n, .19f, new Color( .16f, .13f, .1f ), "Georgia" );
	cancellationToken.ThrowIfCancellationRequested();

	// ---- clock stage, drum, dome and lantern ----
	bld = "CH Dome"; const float A1 = 61.1f, DR0 = 7.1f, DI = 6.2f, SP = 66.9f; foreach ( var (nx, ny) in new[] { (0, -1), (1, 0), (0, 1), (-1, 0) } )
	{
		var f = Fr( cx + nx * 8.1f, yc + ny * 8.1f, nx, ny ); B( "lime" ); FQ( f, STONE, V3( -8.1f, 0, R ), V3( 8.1f, 0, R ), V3( 8.1f, 0, A1 ), V3( -8.1f, 0, A1 ) ); foreach ( int s in new[] { -1, 1 } ) { foreach ( float a in new[] { 7.45f, 3.3f } ) { OB5( f, STONE, s * a - .5f, s * a + .5f, .16f, 56.4f, 60.2f ); OB5( f, STONE, s * a - .56f, s * a + .56f, .22f, 60.0f, 60.2f ); OB5( f, STONE, s * a - .56f, s * a + .56f, .22f, 56.2f, 56.55f ); } OB5( f, STONE, s * 5.38f - 1.1f, s * 5.38f + 1.1f, .05f, 57.2f, 59.5f ); B( "limed" ); OB5( f, STONE, s * 5.38f - .85f, s * 5.38f + .85f, .052f, 57.45f, 59.25f ); B( "lime" ); }
		// clock face: stone ring, enamel dial, bronze numerals and hands at ten past ten
		var c = At( f, 0, 0, 59.3f ); float R1 = 1.2f; B( "limeS" ); Tube( TRIM, c, c + f.n * .16f, R1 + .3f, -1, 40 ); B( "bronze" ); Tube( METAL, c + f.n * .16f, c + f.n * .2f, R1 + .17f, -1, 40 ); B( "white" ); Tube( PLASTER, c + f.n * .2f, c + f.n * .208f, R1, -1, 40 ); B( "emit" ); Tube( EMIT, c + f.n * .2f, c + f.n * .206f, R1 + .02f, -1, 40 );
		B( "black" ); Vector3 K( float ang, float r, float w, float d ) { float s = MathF.Sin( ang * D2R ), k = MathF.Cos( ang * D2R ); return c + f.n * d + f.u * (s * r + k * w) + Vector3.Up * (k * r - s * w); } void Hand( float ang, float r0, float r1, float w, float d ) => Face( PLAIN, new[] { K( ang, r0, -w, d ), K( ang, r0, w, d ), K( ang, r1, w, d ), K( ang, r1, -w, d ) } );
		for ( int i = 0; i < 60; i++ ) if ( i % 5 == 0 ) { Hand( i * 6, i % 15 == 0 ? .8f : .88f, 1.1f, i % 15 == 0 ? .055f : .035f, .214f ); } else Hand( i * 6, 1.04f, 1.1f, .009f, .214f ); Hand( 305, -.18f, .62f, .05f, .224f ); Hand( 60, -.22f, .98f, .032f, .232f ); Tube( METAL, c + f.n * .2f, c + f.n * .245f, .08f, -1, 12 );
	}
	var sq = new Vector2[] { new( cx - 8.1f, yc - 8.1f ), new( cx + 8.1f, yc - 8.1f ), new( cx + 8.1f, yc + 8.1f ), new( cx - 8.1f, yc + 8.1f ) }; B( "lime" ); Sweep( TRIM, new Vector2[] { new( 0, 60.2f ), new( .2f, 60.24f ), new( .2f, 60.5f ), new( .5f, 60.6f ), new( .5f, 60.78f ), new( .62f, 60.95f ), new( .62f, 61.02f ), new( 0, A1 ) }, sq, true ); Sweep( TRIM, new Vector2[] { new( 0, R ), new( .18f, R ), new( .18f, 56.1f ), new( 0, 56.2f ) }, sq, true );
	Top( TRIM, cx - 8.1f, cx + 8.1f, yc - 8.1f, yc + 8.1f, A1 ); B( "limeS" ); Rev( TRIM, cx, yc, new[] { (DR0 + .55f, A1 - .02f), (DR0 + .55f, A1 + .5f), (DR0 + .45f, A1 + .6f), (DR0, A1 + .66f) }, 64 );
	foreach ( int sx in new[] { -1, 1 } ) foreach ( int sy in new[] { -1, 1 } ) { float x = cx + sx * 7.15f, y = yc + sy * 7.15f; B( "lime" ); OB( Fr( x, y, 0, -1 ), TRIM, -.5f, .5f, -.5f, .5f, A1 - .05f, A1 + .9f ); B( "limeS" ); Rev( TRIM, x, y, new[] { (.2f, A1 + .9f), (.14f, A1 + 1.1f), (.4f, A1 + 1.45f), (.46f, A1 + 1.75f), (.3f, A1 + 1.95f), (.34f, A1 + 2.05f), (.1f, A1 + 2.3f), (.0f, A1 + 2.55f) }, 14 ); }
	var dw = Enumerable.Range( 0, 16 ).Select( k => (k * 22.5f, 5.625f, 62.5f, 65.1f) ).ToArray(); B( "limeS" ); ArcWall( STONE, cx, cy: yc, DR0, A1, SP, 5.625f, false, dw ); B( "creamS" ); ArcWall( PLASTER, cx, yc, DI, 61.4f, SP, 5.625f, true, dw );
	for ( int k = 0; k < 16; k++ )
	{
		float a = k * 22.5f; var f = FP( cx, yc, DR0 * MathF.Cos( 5.625f * D2R ), a, false ); float hw = DR0 * MathF.Sin( 5.625f * D2R ); B( "lime" ); foreach ( int s in new[] { -1, 1 } ) { var p = Pol( cx, yc, DR0, a + s * 5.625f, 0 ); var q = Pol( cx, yc, DI, a + s * 5.625f, 0 ); if ( s > 0 ) Quad( STONE, p.WithZ( 62.5f ), q.WithZ( 62.5f ), q.WithZ( 65.1f ), p.WithZ( 65.1f ) ); else Quad( STONE, q.WithZ( 62.5f ), p.WithZ( 62.5f ), p.WithZ( 65.1f ), q.WithZ( 65.1f ) ); }
		Rev( STONE, cx, yc, new[] { (DR0, 62.5f), (DI, 62.5f) }, 1, false, true, a - 5.625f, a + 5.625f ); Rev( STONE, cx, yc, new[] { (DI, 65.1f), (DR0, 65.1f) }, 1, false, true, a - 5.625f, a + 5.625f ); ArchFill( f, STONE, "lime", 0, hw, 64.4f, 65.1f, .0f, -.3f, true, 8 ); CWin( f, -hw, hw, 62.5f, 65.1f, "bronze", 2, new[] { 63.6f }, .35f ); B( "lime" ); OB5( f, STONE, -hw - .08f, hw + .08f, .14f, 62.34f, 62.5f );
		var cc = Pol( cx, yc, DR0 + .22f, a + 11.25f, 0 ); B( "limeS" ); Rev( TRIM, cc.x, cc.y, new[] { (.34f, A1 + .6f), (.34f, A1 + .75f), (.27f, A1 + .85f), (.25f, A1 + 1.2f), (.215f, 65.2f), (.26f, 65.26f), (.23f, 65.3f), (.33f, 65.45f), (.33f, 65.6f) }, 12 );
	}
	B( "limeS" ); Rev( TRIM, cx, yc, new[] { (DR0, 65.58f), (DR0 + .5f, 65.6f), (DR0 + .5f, 65.95f), (DR0 + .42f, 66f), (DR0 + .42f, 66.3f), (DR0 + .95f, 66.4f), (DR0 + .95f, 66.6f), (DR0 + 1.1f, 66.8f), (DR0 + 1.1f, 66.88f), (DR0 + .2f, 67f) }, 64 ); for ( int i = 0; i < 64; i++ ) { B( "lime" ); OB5( FP( cx, yc, DR0 + .42f, i * 5.625f, false ), TRIM, -.13f, .13f, .4f, 66.2f, 66.42f ); }
	(float r, float z)[] Dm( float r, float h, float z, int n, float end ) => Enumerable.Range( 0, n + 1 ).Select( i => { float t = end * i / n * D2R; return (r * MathF.Cos( t ), z + h * MathF.Sin( t )); } ).ToArray(); const float DB = 67.7f, OR = 6.95f, OH = 7.1f;
	B( "limeS" ); Rev( TRIM, cx, yc, new[] { (DR0 + .2f, 67f), (DR0 + .2f, 67.55f), (DR0 + .3f, 67.62f), (DR0 + .3f, 67.7f), (OR - .1f, 67.72f) }, 64 ); B( "copperS" ); var dp = Dm( OR, OH, DB, 11, 78 ); Rev( METAL, cx, yc, dp, 48 );
	B( "copperd" ); for ( int k = 0; k < 16; k++ ) { float a = k * 22.5f; for ( int i = 0; i < 11; i++ ) { float w0 = .16f / dp[i].r / D2R * (.45f + .55f * dp[i].r / OR), w1 = .16f / dp[i + 1].r / D2R * (.45f + .55f * dp[i + 1].r / OR); float e = .1f; Vector3 G( int j, float w, float o ) => Pol( cx, yc, dp[j].r + o * dp[j].r / OR, a + w, dp[j].z + o * (dp[j].z - DB) / OH ); Quad( METAL, G( i, -w0, e ), G( i, w0, e ), G( i + 1, w1, e ), G( i + 1, -w1, e ) ); Quad( METAL, G( i, w0, e ), G( i, w0, -.02f ), G( i + 1, w1, -.02f ), G( i + 1, w1, e ) ); Quad( METAL, G( i, -w0, -.02f ), G( i, -w0, e ), G( i + 1, -w1, e ), G( i + 1, -w1, -.02f ) ); } }
	float LZ = dp[^1].z, LR = dp[^1].r; B( "limeS" ); Rev( TRIM, cx, yc, new[] { (LR + .3f, LZ - .15f), (LR + .35f, LZ + .05f), (LR + .35f, LZ + .3f), (LR + .1f, LZ + .36f), (1.15f, LZ + .4f) }, 32 ); var lo = Enumerable.Range( 0, 8 ).Select( k => (k * 45f, 11.25f, LZ + .75f, LZ + 2.55f) ).ToArray(); ArcWall( STONE, cx, yc, 1.15f, LZ + .3f, LZ + 3f, 11.25f, false, lo ); ArcWall( PLASTER, cx, yc, 1.0f, LZ - .3f, LZ + 3f, 11.25f, true, lo );
	for ( int k = 0; k < 8; k++ ) { var q = Pol( cx, yc, 1.22f, k * 45 + 22.5f, 0 ); B( "limeS" ); Rev( TRIM, q.x, q.y, new[] { (.15f, LZ + .4f), (.12f, LZ + .55f), (.1f, LZ + 2.6f), (.16f, LZ + 2.75f) }, 8 ); B( "emit" ); var f = FP( cx, yc, 1.05f, k * 45, false ); FQ( f, EMIT, V3( -.23f, 0, LZ + .75f ), V3( .23f, 0, LZ + .75f ), V3( .23f, 0, LZ + 2.55f ), V3( -.23f, 0, LZ + 2.55f ) ); }
	B( "limeS" ); Rev( TRIM, cx, yc, new[] { (1.15f, LZ + 2.72f), (1.42f, LZ + 2.76f), (1.42f, LZ + 2.95f), (1.6f, LZ + 3.08f), (1.6f, LZ + 3.16f), (1.2f, LZ + 3.2f) }, 32 ); B( "copperS" ); Rev( METAL, cx, yc, new[] { (1.35f, LZ + 3.18f), (1.3f, LZ + 3.5f), (1.05f, LZ + 3.95f), (.6f, LZ + 4.35f), (.2f, LZ + 4.6f), (.12f, LZ + 4.8f) }, 24 ); B( "gold" ); Rev( METAL, cx, yc, new[] { (.12f, LZ + 4.8f), (.3f, LZ + 5f), (.36f, LZ + 5.2f), (.3f, LZ + 5.42f), (.08f, LZ + 5.6f), (.05f, LZ + 6.2f), (.12f, LZ + 6.3f), (.03f, LZ + 6.45f), (0f, LZ + 7.8f) }, 14 );
	// inner dome with gilded ribs
	bld = "CH Rotunda"; B( "creamS" ); var di = Dm( DI, 5.7f, SP, 9, 80 ); Rev( PLASTER, cx, yc, di, 48, true ); B( "gold" ); for ( int k = 0; k < 16; k++ ) for ( int i = 0; i < 9; i++ ) { var a = Pol( cx, yc, di[i].r - .03f, k * 22.5f + 11.25f, di[i].z - .02f ); var b = Pol( cx, yc, di[i + 1].r - .03f, k * 22.5f + 11.25f, di[i + 1].z - .02f ); Bar( METAL, a, b, .1f, .07f ); } foreach ( int i in new[] { 1, 4, 7, 9 } ) Rev( METAL, cx, yc, new[] { (di[i].r + .02f, di[i].z - .06f), (di[i].r - .07f, di[i].z - .06f), (di[i].r - .07f, di[i].z + .06f), (di[i].r + .02f, di[i].z + .06f) }, 48, true );
	B( "emitS" ); Rev( EMIT, cx, yc, new[] { (1.05f, LZ + 2.5f), (0f, LZ + 2.5f) }, 24, true, true );
	cancellationToken.ThrowIfCancellationRequested();

	// ================= rotunda =================
	(float, float, float, float)[] ro = new[] { 0f, 90f, 180f, 270f }.SelectMany( a => new[] { (a, 12f, F, F + 3.8f), (a, 12f, L2, L2 + 3.75f) } ).ToArray(); B( "creamS" ); ArcWall( PLASTER, cx, yc, 8, F, 54.3f, 6, true, ro ); B( "marblegS" ); ArcWall( CONCR, cx, yc, 7.985f, F, F + .95f, 6, true, ro ); B( "whiteS" ); 
	for ( int k = 0; k < 4; k++ ) { Rev( TRIM, cx, yc, new[] { (7.99f, F + .95f), (7.93f, F + .97f), (7.93f, F + 1.05f), (7.99f, F + 1.07f) }, 11, true, false, 12 + k * 90, 78 + k * 90 ); Rev( TRIM, cx, yc, new[] { (7.99f, F), (7.94f, F), (7.94f, F + .2f), (7.99f, F + .22f) }, 11, true, false, 12 + k * 90, 78 + k * 90 ); Rev( TRIM, cx, yc, new[] { (7.99f, L2), (7.95f, L2), (7.95f, L2 + .2f), (7.99f, L2 + .22f) }, 11, true, false, 12 + k * 90, 78 + k * 90 ); }
	B( "white" ); Rev( MARBLE, cx, yc, new[] { (8f, F), (7.3f, F) }, 60, false, true ); Rev( MARBLE, cx, yc, new[] { (7.0f, F), (4.7f, F) }, 60, false, true ); Rev( MARBLE, cx, yc, new[] { (4.3f, F), (0f, F) }, 60, false, true ); B( "marbleg" ); Rev( CONCR, cx, yc, new[] { (7.3f, F), (7.0f, F) }, 60, false, true ); Rev( PLAIN, cx, yc, new[] { (4.7f, F), (4.3f, F) }, 60, false, true );
	for ( int k = 0; k < 16; k++ ) { float a = k * 22.5f, l = k % 4 == 0 ? 4.1f : k % 2 == 0 ? 3.1f : 1.9f, z = F + (k % 4 == 0 ? .009f : k % 2 == 0 ? .007f : .005f); foreach ( int s in new[] { -1, 1 } ) { B( s > 0 ? (k % 2 == 0 ? "marbler" : "marbleg") : "gold" ); var p = new[] { V3( cx, yc, z ), Pol( cx, yc, l, a, z ), Pol( cx, yc, .85f, a + s * 11.25f, z ) }; Face( PLAIN, s > 0 ? p : p.Reverse().ToArray() ); } } B( "gold" ); Tube( METAL, V3( cx, yc, F ), V3( cx, yc, F + .012f ), .55f, -1, 32 );
	for ( int k = 0; k < 12; k++ )
	{
		float a = 15 + k * 30; var p = Pol( cx, yc, 5.75f, a, 0 ); B( "marblegS" ); Rev( CONCR, p.x, p.y, new[] { (.26f, F + .42f), (.25f, F + 2f), (.215f, 48.75f) }, 12 ); B( "whiteS" ); Rev( TRIM, p.x, p.y, new[] { (.38f, F + .16f), (.38f, F + .27f), (.3f, F + .3f), (.27f, F + .42f) }, 12 ); Rev( TRIM, p.x, p.y, new[] { (.26f, 48.74f), (.22f, 48.82f), (.34f, 49.1f), (.34f, 49.14f) }, 12 ); B( "white" ); var f = FP( cx, yc, 5.75f, a, true ); OB( f, TRIM, -.38f, .38f, -.38f, .38f, F, F + .16f ); OB( f, TRIM, -.36f, .36f, -.36f, .36f, 49.14f, 49.27f );
		B( "creamS" ); Rev( TRIM, p.x, p.y, new[] { (.33f, L2), (.33f, L2 + .14f), (.225f, L2 + .34f), (.19f, 53.05f), (.31f, 53.34f), (.31f, 53.5f) }, 12 ); var w = FP( cx, yc, 7.97f, a, true ); B( "white" ); OB5( w, PLASTER, -.3f, .3f, .1f, F + 1.07f, 49.1f ); OB5( w, PLASTER, -.36f, .36f, .15f, 48.95f, 49.25f ); OB5( w, PLASTER, -.28f, .28f, .09f, L2 + .22f, 53.6f ); OB5( w, PLASTER, -.34f, .34f, .13f, 53.6f, 53.8f );
		var at = FP( cx, yc, DI, a, true ); OB5( at, PLASTER, -.3f, .3f, .1f, 54.7f, 60.4f ); OB5( at, PLASTER, -.36f, .36f, .15f, 60.15f, 60.45f ); var pn = FP( cx, yc, DI * MathF.Cos( 12 * D2R ) + .02f, a + 15, true ); B( "gold" ); foreach ( var (a0, a1, z0, z1) in new[] { (-.95f, .95f, 55.3f, 55.36f), (-.95f, .95f, 59.6f, 59.66f), (-.95f, -.89f, 55.36f, 59.6f), (.89f, .95f, 55.36f, 59.6f) } ) OB5( pn, METAL, a0, a1, .06f, z0, z1 );
	}
	B( "whiteS" ); Rev( PLASTER, cx, yc, new[] { (8f, C1), (6.15f, C1), (6.1f, C1 - .06f), (5.45f, C1 - .06f), (5.4f, C1 + .1f), (5.32f, C1 + .14f), (5.32f, C1 + .32f), (5.22f, C1 + .4f), (5.22f, L2), (5.45f, L2) }, 60, true ); B( "white" ); Rev( MARBLE, cx, yc, new[] { (8f, L2), (5.45f, L2) }, 60, false, true ); B( "marbleg" ); Rev( CONCR, cx, yc, new[] { (6.45f, L2 + .004f), (6.3f, L2 + .004f) }, 60, false, true );
	B( "bronzeS" ); for ( int i = 0; i < 120; i++ ) { var p = Pol( cx, yc, 5.36f, i * 3, L2 ); Tube( METAL, p, p + Vector3.Up * 1.0f, i % 10 == 0 ? .03f : .012f, -1, i % 10 == 0 ? 6 : 3, false ); } foreach ( var (z, r) in new[] { (L2 + .1f, .015f), (L2 + .84f, .012f) } ) Rev( METAL, cx, yc, new[] { (5.36f + r, z - r), (5.36f + r, z + r), (5.36f - r, z + r), (5.36f - r, z - r), (5.36f + r, z - r) }, 60 ); B( "oak" ); Rev( WOOD, cx, yc, new[] { (5.36f, L2 + 1f), (5.42f, L2 + 1f), (5.43f, L2 + 1.05f), (5.36f, L2 + 1.07f), (5.29f, L2 + 1.05f), (5.3f, L2 + 1f), (5.36f, L2 + 1f) }, 60 );
	B( "whiteS" ); Rev( PLASTER, cx, yc, new[] { (8f, 54.2f), (6.1f, 54.2f), (6.1f, 53.5f), (5.45f, 53.5f), (5.45f, 53.75f), (5.38f, 53.78f), (5.38f, 54.05f), (5.2f, 54.18f), (5.2f, 54.36f), (5.12f, 54.44f), (DI, 54.7f) }, 60, true ); B( "creamS" ); ArcWall( PLASTER, cx, yc, DI, 54.7f, 60.5f, 6, true ); B( "whiteS" ); Rev( PLASTER, cx, yc, new[] { (DI, 60.4f), (DI - .12f, 60.46f), (DI - .12f, 60.8f), (DI - .4f, 60.92f), (DI - .4f, 61.1f), (DI - .5f, 61.2f), (DI, 61.42f) }, 60, true ); Rev( PLASTER, cx, yc, new[] { (DI, 66.2f), (DI - .1f, 66.25f), (DI - .1f, 66.5f), (DI - .35f, 66.65f), (DI - .35f, 66.8f), (DI, 66.95f) }, 60, true );
	// barrel openings between rotunda and wings
	float ch = 8 * MathF.Cos( 12 * D2R );
	foreach ( var (a, dep) in new[] { (0f, 2.675f - T), (180f, 2.675f - T), (90f, 9 - ch - .3f), (270f, 9 - ch - .3f) } ) foreach ( var (z, zt) in new[] { (F, F + 3.8f), (L2, L2 + 3.75f) } )
	{
		var f = FP( cx, yc, ch, a, true ); B( "cream" ); FQ( f, PLASTER, V3( -AH, 0, z ), V3( -AH, -dep, z ), V3( -AH, -dep, zt ), V3( -AH, 0, zt ) ); FQ( f, PLASTER, V3( AH, -dep, z ), V3( AH, 0, z ), V3( AH, 0, zt ), V3( AH, -dep, zt ) ); FQ( f, PLASTER, V3( -AH, -dep, zt ), V3( AH, -dep, zt ), V3( AH, 0, zt ), V3( -AH, 0, zt ) );
		B( "white" ); FQ( f, MARBLE, V3( -AH, .2f, z ), V3( AH, .2f, z ), V3( AH, -dep - T - .05f, z ), V3( -AH, -dep - T - .05f, z ) ); ArchFill( f, PLASTER, "cream", 0, AH, zt - 1.4f, zt, .0f, -.25f, true, 16 ); Archivolt( f, PLASTER, "white", 0, AH, zt - 1.4f, zt, .2f, .07f, true, 16 ); B( "white" ); foreach ( int s in new[] { -1, 1 } ) { OB5( f, PLASTER, s * (AH + .1f) - .1f, s * (AH + .1f) + .1f, .07f, z, zt - 1.4f ); OB5( f, PLASTER, s * (AH + .1f) - .15f, s * (AH + .1f) + .15f, .12f, zt - 1.5f, zt - 1.38f ); }
	}
	Chandelier( cx, yc, 52.4f, LZ + 2.4f, 1.25f, 16 ); Lamp( V3( cx, yc, 51.6f ), 15, warm * 3.2f, root ); Lamp( V3( cx, yc, 62.5f ), 13, warm * 3f, root );
	foreach ( var a in new[] { 45f, 135f, 225f, 315f } ) { var f = FP( cx, yc, 7.1f, a, true ); B( "marbleg" ); OB( f, CONCR, -.95f, .95f, -.24f, .24f, F + .4f, F + .47f ); B( "white" ); foreach ( int s in new[] { -1, 1 } ) OB( f, TRIM, s * .7f - .1f, s * .7f + .1f, -.2f, .2f, F, F + .4f ); }

	// ================= party walls and floors =================
	bld = "CH Inner"; var wE = Fr( PX1, WY0, 1, 0 ); var wW = Fr( PX0, WY1, -1, 0 ); Wall( wE, 27, F - .02f, C2 + .1f, T, PLASTER, PLASTER, "cream", "cream", (13.5f - AH, 13.5f + AH, F, F + 3.8f), (13.5f - AH, 13.5f + AH, L2, L2 + 3.75f) ); Wall( wW, 27, F - .02f, C2 + .1f, T, PLASTER, PLASTER, "cream", "cream", (13.5f - DW, 13.5f + DW, F, F + DH), (13.5f - AH, 13.5f + AH, L2, L2 + 3.75f) );
	ArchFill( wE, PLASTER, "cream", 13.5f, AH, F + 2.4f, F + 3.8f, 0, -.25f, true, 16 ); Archivolt( wE, PLASTER, "white", 13.5f, AH, F + 2.4f, F + 3.8f, .2f, .06f, true, 16 ); foreach ( var f in new[] { wE, wW } ) { ArchFill( f, PLASTER, "cream", 13.5f, AH, L2 + 2.35f, L2 + 3.75f, 0, -.25f, true, 16 ); Archivolt( f, PLASTER, "white", 13.5f, AH, L2 + 2.35f, L2 + 3.75f, .2f, .06f, true, 16 ); }
	DoubleAt( PX0 + .25f, yc, F + .004f, 180, 92, 92 ); var nS = Fr( PX0 + .5f, yc - 9, 0, -1 ); var nN = Fr( PX1 - .5f, yc + 9, 0, 1 ); foreach ( var f in new[] { nS, nN } ) { Wall( f, 20, F - .02f, C2 + .1f, .3f, PLASTER, null, "cream", "cream", (10 - AH, 10 + AH, F, F + 3.8f), (10 - AH, 10 + AH, L2, L2 + 3.75f) ); foreach ( var (z, zt) in new[] { (F, F + 3.8f), (L2, L2 + 3.75f) } ) { ArchFill( f, PLASTER, "cream", 10, AH, zt - 1.4f, zt, 0, -.25f, false, 16 ); Archivolt( f, PLASTER, "white", 10, AH, zt - 1.4f, zt, .2f, .06f, true, 16 ); } }
	float vx0 = PX0 + T, vx1 = PX1 - T, vy0 = PY0 + T, vy1 = yc - 9;
	// vestibule and Founders' Room above
	bld = "CH Vestibule"; Room( vx0, vx1, vy0, vy1, F, C1, CHECK, "base", PLASTER, .72f, "oak", ('N', cx, AH + .2f), ('S', cx, DW + .15f), ('S', cx - 4, DW + .15f), ('S', cx + 4, DW + .15f) ); Room( vx0, vx1, vy0, vy1, L2, C2, HERRING, "base", PLASTER, .72f, "oak", ('N', cx, AH + .2f) );
	var sd = Fr( cx + 6.4f, -131.2f, -1, 0 ); B( "oak" ); OB( sd, WOOD, -1.1f, 1.1f, -.6f, 0, F, F + 1.05f ); OB( sd, WOOD, -1.18f, 1.18f, -.68f, .08f, F + 1.05f, F + 1.1f ); for ( int i = 0; i < 3; i++ ) OB5( sd, WOOD, -1.02f + i * .7f, -.42f + i * .7f, .03f, F + .15f, F + .92f ); Text( "INFORMATION", At( sd, 0, .035f, F + .82f ), sd.n, .1f, new Color( .85f, .65f, .3f ), "Georgia" ); Put( S + "office/office_chair/office_chair.vmdl", V3( cx + 7.6f, -131.2f, F ), 180, root ); Put( S + "office/computer_monitor_01/computer_monitor_01.vmdl", V3( cx + 6.85f, -130.6f, F + 1.1f ), 20, root );
	Board( Fr( vx0, -132.6f, 1, 0 ), 0, .05f, F + 2.1f, 2.6f, 1.7f, "green", new Color( .93f, .87f, .66f ), ("DIRECTORY", .62f, .15f), ("CITY CLERK   -   EAST WING", .32f, .085f), ("COUNCIL CHAMBER   -   WEST WING", .1f, .085f), ("MAYOR   -   UPPER FLOOR, EAST", -.12f, .085f), ("PUBLIC GALLERY   -   UPPER, WEST", -.34f, .085f), ("RESTROOMS   -   REAR HALL", -.56f, .085f) );
	Pew( Fr( cx - 6.6f, vy1, 0, -1 ), -1.6f, 1.6f, .1f, F ); IndoorFlag( cx - 2.6f, -130.1f, F, "flagr", "flagw" ); IndoorFlag( cx + 2.6f, -130.1f, F, "flagg", "flagw" ); Chandelier( cx, -132.5f, C1 - 1.35f, C1, .55f, 8 ); Chandelier( cx, -132.5f, C2 - 1.3f, C2, .55f, 8 ); Lamp( V3( cx, -132.7f, F + 3.4f ), 10, warm * 1.6f, root ); Lamp( V3( cx, -132.7f, L2 + 3.3f ), 10, warm * 1.4f, root );
	foreach ( float x in new[] { cx - 6.5f, cx + 6.5f } ) { Put( S + "home/upholstered_sofa/upholstered_sofa.vmdl", V3( x, -130.1f, L2 ), -90, root ); Put( "coffeetablea", V3( x, -131.6f, L2 ), 90, root ); foreach ( int s in new[] { -1, 1 } ) Put( S + "home/upholstered_armchair/upholstered_armchair.vmdl", V3( x + s * 1.9f, -131.8f, L2 ), s > 0 ? 180 : 0, root ); Put( S + "home/picture_frame_01/picture_frame_01.vmdl", V3( x, vy1, L2 + 2f ), -90, root, 1.5f ); foreach ( int s in new[] { -1, 1 } ) Put( S + "home/picture_frame_02/picture_frame_02.vmdl", V3( x + s * 1.5f, vy1, L2 + 1.9f ), -90, root ); }
	// stair hall with imperial stair
	bld = "CH Stair"; float sy0 = yc + 9, sy1 = PY1 - T, ye = -108.2f, yl = ye + 14 * .29f; const float SW = 5.2f; B( "white" ); Top( MARBLE, cx - SW, cx + SW, sy0, sy1, F ); Top( MARBLE, cx - SW, cx + SW, sy0, ye, L2 ); Under( PLASTER, cx - SW, cx + SW, sy0, ye, C1 ); Under( PLASTER, cx - SW, cx + SW, sy0, sy1, C2 ); FQ( Fr( cx, ye, 0, 1 ), PLASTER, V3( -SW, 0, C1 ), V3( SW, 0, C1 ), V3( SW, 0, L2 ), V3( -SW, 0, L2 ) ); OB5( Fr( cx, ye, 0, 1 ), PLASTER, -SW, SW, .05f, L2 - .12f, L2 );
	Sweep( PLASTER, new Vector2[] { new( 0, C2 - .4f ), new( .05f, C2 - .4f ), new( .05f, C2 - .26f ), new( .18f, C2 - .12f ), new( .28f, C2 ) }, new Vector2[] { new( cx - SW, sy0 ), new( cx - SW, sy1 ), new( cx + SW, sy1 ), new( cx + SW, sy0 ) }, true );
	Flight( Fr( cx - 1.9f, ye, 0, -1 ), 0, 3.8f, F, 15, .17f, .29f, MARBLE, "white" ); Flight( Fr( cx - 2.1f, yl, 0, 1 ), 0, SW - 2.1f, F + 2.55f, 15, .17f, .29f, MARBLE, "white" ); Flight( Fr( cx + SW, yl, 0, 1 ), 0, SW - 2.1f, F + 2.55f, 15, .17f, .29f, MARBLE, "white" ); B( "white" ); OB( Fr( cx, sy1, 0, -1 ), MARBLE, -SW, SW, 0, sy1 - yl, F + 2.3f, F + 2.549f );
	B( "red" ); for ( int i = 0; i < 15; i++ ) { float y = ye + i * .29f, z = F + i * .17f; var f = Fr( cx, y, 0, -1 ); FQ( f, CARPET, V3( -1.1f, .016f, z ), V3( 1.1f, .016f, z ), V3( 1.1f, .016f, z + .177f ), V3( -1.1f, .016f, z + .177f ) ); if ( i < 14 ) FQ( f, CARPET, V3( -1.1f, .016f, z + .177f ), V3( 1.1f, .016f, z + .177f ), V3( 1.1f, -.275f, z + .177f ), V3( -1.1f, -.275f, z + .177f ) ); } Top( CARPET, cx - 1.1f, cx + 1.1f, yl - .02f, sy1 - .5f, F + 2.555f );
	B( "bronze" ); foreach ( int s in new[] { -1, 1 } ) { Rail( V3( cx + s * 1.86f, ye, F + .12f ), V3( cx + s * 1.86f, yl, F + 2.5f ), .95f, .15f ); Rail( V3( cx + s * 2.16f, yl, F + 2.67f ), V3( cx + s * 2.16f, ye, L2 - .05f ), .95f, .15f ); Bar( METAL, V3( cx + s * 1.86f, yl, F + 3.45f ), V3( cx + s * 2.16f, yl, F + 3.62f ), .045f, .045f ); } Rail( V3( cx - 2.16f, ye - .06f, L2 ), V3( cx + 2.16f, ye - .06f, L2 ), 1.05f, .14f );
	foreach ( int s in new[] { -1, 1 } ) { Wall( s > 0 ? Fr( cx + SW, sy1 + .02f, -1, 0 ) : Fr( cx - SW, sy0 - .02f, 1, 0 ), sy1 - sy0 + .04f, F - .02f, C2 + .1f, .2f, PLASTER, PLASTER, "cream", "cream", s > 0 ? new[] { (8.42f - HW, 8.42f + HW, F, F + DH), (8.42f - HW, 8.42f + HW, L2, L2 + DH) } : new[] { (1.12f - HW, 1.12f + HW, F, F + DH), (1.12f - HW, 1.12f + HW, L2, L2 + DH) } ); foreach ( float z in new[] { F, L2 } ) OakDoor( cx + s * (SW + .1f), sy0 + 1.1f, z + .004f, s > 0 ? 0 : 180, 90 ); }
	Text( "WOMEN", V3( cx + SW - .012f, sy0 + 2.15f, F + 1.7f ), V3( -1, 0, 0 ), .11f, new Color( .3f, .2f, .1f ), "Georgia" ); Text( "MEN", V3( cx - SW + .012f, sy0 + 2.15f, F + 1.7f ), V3( 1, 0, 0 ), .11f, new Color( .3f, .2f, .1f ), "Georgia" );
	Lamp( V3( cx, -107f, 53f ), 12, warm * 1.8f, root ); Lamp( V3( cx, -109.6f, F + 3.6f ), 9, warm * 1.2f, root ); Chandelier( cx, -106.2f, 52.6f, C2, .5f, 8 );
	// restrooms, and staff rooms above
	foreach ( int s in new[] { -1, 1 } )
	{
		float a = s < 0 ? vx0 : cx + SW + .2f, b = s < 0 ? cx - SW - .2f : vx1, wx = s < 0 ? a : b; char ds = s < 0 ? 'E' : 'W'; bld = "CH Restrooms"; Room( a, b, sy0, sy1, F, F + 3.9f, CHECK, "base", CEILT, 0, "white", (ds, sy0 + 1.1f, HW) ); var f = Fr( wx, sy0, -s, 0 ); float dir = f.u.y; B( "white" ); { var g = s < 0 ? Fr( a, sy0, 1, 0 ) : Fr( b, sy1, -1, 0 ); float l = sy1 - sy0; FQ( g, "walltile", V3( 0, .012f, F ), V3( l, .012f, F ), V3( l, .012f, F + 1.6f ), V3( 0, .012f, F + 1.6f ) ); }
		for ( int i = 0; i < 4; i++ ) { float y = sy1 - .12f - i * 1.15f; B( "sage" ); OB( Fr( wx, y, 0, -1 ), PLASTER, s < 0 ? 0 : -1.6f, s < 0 ? 1.6f : 0, -.015f, .015f, F + .18f, F + 2.05f ); if ( i < 3 ) { var h = Fr( wx - s * 1.6f, y - 1.02f, -s, 0 ); float o = s < 0 ? 0 : -.92f; OB( h, PLASTER, o - (s < 0 ? .1f : 0), o + (s < 0 ? .1f : 0) + .3f, -.015f, .015f, F + .18f, F + 2.05f ); Put( S + "bathroom/toilet_a/toilet_a.vmdl", V3( wx - s * .56f, y - .58f, F ), s < 0 ? 0 : 180, root ); } }
		for ( int i = 0; i < 3; i++ ) { float y = sy0 + 2.6f + i * .95f; Put( S + "bathroom/sink/sink_02.vmdl", V3( wx, y, F ), s < 0 ? 0 : 180, root ); B( "alu" ); OB( Fr( wx, y, -s, 0 ), METAL, -.34f, .34f, .0f, .015f, F + 1.23f, F + 2.12f ); B( "glass" ); OB( Fr( wx, y, -s, 0 ), DARKGLASS, -.31f, .31f, .03f, .036f, F + 1.26f, F + 2.09f ); } Put( S + "bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl", V3( wx, sy0 + 1.4f, F + 1.2f ), s < 0 ? 0 : 180, root ); Troffer( (a + b) / 2, -106.5f, F + 3.9f, true, 6, 1.1f );
		bld = "CH Upper"; Room( a, b, sy0, sy1, L2, C2, HERRING, "base", PLASTER, 0, "white", (ds, sy0 + 1.1f, HW) ); if ( s < 0 ) { foreach ( float y in new[] { -103f, -105.2f, -107.4f } ) Put( "modern_shelving_a6", V3( a, y - .9f, L2 ), 0, root ); Desk( b - 1.2f, -104f, L2, 180, "office_desk" ); } else { Desk( b - 2.2f, -104.4f, L2, 0 ); Put( "cabinetb", V3( b - .3f, -107.6f, L2 ), 180, root ); Put( "cabinet_a3", V3( b - .3f, -108.8f, L2 ), 180, root ); }
		Troffer( (a + b) / 2, -106.5f, C2, false );
	}
	cancellationToken.ThrowIfCancellationRequested();

	// ================= east wing =================
	float ex0 = PX1, ex1 = X1 - T, ey0 = WY0 + T, ey1 = WY1 - T, cS = -122, cN = -119; var coS = Fr( ex0 - .05f, cS - .2f, 0, -1 ); var coN = Fr( ex0 - .05f, cN, 0, -1 ); float O( float x ) => x - ex0 + .05f;
	bld = "CH East ground"; Wall( coS, 20.1f, F - .02f, C1 + .02f, .2f, PLASTER, PLASTER, "sage", "cream", (O( -357 ) - DW, O( -357 ) + DW, F, F + DH) ); Wall( coN, 20.1f, F - .02f, C1 + .02f, .2f, PLASTER, PLASTER, "cream", "cream", (O( -353 ) - DW, O( -353 ) + DW, F, F + DH) ); DoubleAt( -357, cS - .1f, F + .004f, -90, 92, 92 ); DoubleAt( -353, cN + .1f, F + .004f, 90, 92, 92 );
	Room( ex0, ex1, cS, cN, F, C1, MARBLE, "white", PLASTER, 1.0f, "oak", ('W', yc, AH + .2f), ('E', yc, DW + .15f), ('S', -357, DW + .1f), ('N', -353, DW + .1f) ); Text( "CITY CLERK", V3( -357, cS + .012f, F + 3.15f ), V3( 0, 1, 0 ), .16f, new Color( .3f, .2f, .1f ), "Georgia" ); Text( "SUITE 104   TO LET", V3( -353, cN - .012f, F + 3.15f ), V3( 0, -1, 0 ), .14f, new Color( .3f, .2f, .1f ), "Georgia" );
	Pew( Fr( -347.6f, cS, 0, 1 ), -1.4f, 1.4f, .1f, F ); Pew( Fr( -361.6f, cN, 0, -1 ), -1.3f, 1.3f, .1f, F ); Put( S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", V3( -350.6f, cS + .13f, F + .8f ), 90, root ); foreach ( var x in new[] { -350.2f, -360f } ) Put( S + "home/picture_frame_02/picture_frame_02.vmdl", V3( x, cN, F + 1.9f ), -90, root ); foreach ( var x in new[] { -359.5f, -348.5f } ) Chandelier( x, yc, C1 - 1.1f, C1, .34f, 6 );
	// clerk's public hall
	Room( ex0, ex1, ey0, cS - .2f, F, C1, CHECK, "base", PLASTER, .72f, "oak", ('N', -357, DW + .1f) ); var ck = Fr( ex0, -128f, 0, 1 ); B( "oak" ); { var c = Fr( -346.3f, -128f, 0, 1 ); float L = 17.6f; OB( c, WOOD, 0, L, -.62f, 0, F, F + 1.02f ); int n = 16; for ( int i = 0; i < n; i++ ) OB5( c, WOOD, L * i / n + .1f, L * (i + 1) / n - .1f, .03f, F + .18f, F + .88f ); OB5( c, WOOD, 0, L, .05f, F, F + .14f ); B( "marbleg" ); OB( c, CONCR, -.05f, L, -.72f, .1f, F + 1.02f, F + 1.07f ); B( "oak" ); for ( int i = 0; i <= 8; i++ ) OB( c, WOOD, L * i / 8 - .04f, L * i / 8 + .04f, -.35f, -.27f, F + 1.07f, F + 2.3f ); OB( c, WOOD, -.04f, L, -.37f, -.25f, F + 2.3f, F + 2.62f ); B( "glass" ); for ( int i = 0; i < 8; i++ ) { bool w = i % 2 == 0; OB( c, GLASS, L * i / 8 + .04f, L * (i + 1) / 8 - .04f, -.315f, -.305f, F + (w ? 1.07f : 1.45f), F + 2.3f ); } for ( int i = 0; i < 4; i++ ) Text( new[] { "4  ELECTIONS", "3  TAX & LICENSES", "2  RECORDS", "1  PERMITS" }[i], At( c, L * (i * 2 + 1.5f) / 8, -.24f, F + 2.46f ), c.n, .13f, new Color( .88f, .68f, .32f ), "Georgia" ); }
	for ( int i = 0; i < 4; i++ ) { float x = -361.8f + i * 4.4f; Desk( x, -130.4f, F, -90 ); } foreach ( float x in new[] { -363.2f, -359.7f, -355.5f, -351.5f, -347.6f } ) { Put( "cabinet_a3", V3( x + 1.6f, ey0 + .22f, F ), 90, root ); } Put( "cabinetb", V3( ex1 - .25f, -131.5f, F ), 180, root ); Put( "cabinetb", V3( ex1 - .25f, -132.1f, F ), 180, root );
	Pew( Fr( -350f, cS - .2f, 0, -1 ), -2, 2, .1f, F ); Pew( Fr( -361.6f, cS - .2f, 0, -1 ), -1.6f, 1.6f, .1f, F ); { B( "oak" ); var t = Fr( -354f, -125.1f, 0, -1 ); OB( t, WOOD, -1.1f, 1.1f, -.3f, .3f, F + 1.02f, F + 1.06f ); foreach ( int s in new[] { -1, 1 } ) OB( t, WOOD, s * 1f - .04f, s * 1f + .04f, -.25f, .25f, F, F + 1.02f ); }
	foreach ( var x in new[] { -359.5f, -354f, -348.5f } ) Chandelier( x, -126f, C1 - 1.2f, C1, .5f, 8 ); foreach ( var x in new[] { -359.5f, -348.5f } ) Troffer( x, -130.8f, C1, false ); Lamp( V3( -358.8f, -126.6f, F + 3.5f ), 11, warm * 1.5f, root ); Lamp( V3( -349.2f, -126.6f, F + 3.5f ), 11, warm * 1.5f, root );
	// vacant suite 104
	Room( ex0, ex1, cN + .2f, ey1, F, C1, BOARDS, "base", CEILT, 0, "white", ('S', -353, DW + .1f) ); foreach ( var x in new[] { -360.6f, -354f, -347.4f } ) foreach ( var y in new[] { -116.2f, -110f } ) Troffer( x, y, C1, false ); Lamp( V3( -359, -113f, F + 3.5f ), 11, warm * 1.5f, root ); Lamp( V3( -349, -113f, F + 3.5f ), 11, warm * 1.5f, root ); foreach ( var a in cs5 ) Put( S + "home/radiator/radiator.vmdl", V3( X1 - a, ey1 - .03f, F ), -90, root );
	// upper floor
	bld = "CH East upper"; Wall( coS, 20.1f, L2 - .02f, C2 + .02f, .2f, PLASTER, PLASTER, "cream", "cream", (O( -359 ) - HW, O( -359 ) + HW, L2, L2 + DH) ); Wall( coN, 20.1f, L2 - .02f, C2 + .02f, .2f, PLASTER, PLASTER, "cream", "cream", (O( -359.6f ) - HW, O( -359.6f ) + HW, L2, L2 + DH), (O( -349.5f ) - DW, O( -349.5f ) + DW, L2, L2 + DH) ); OakDoor( -359, cS - .1f, L2 + .004f, -90, 92 ); OakDoor( -359.6f, cN + .1f, L2 + .004f, 90, 92 ); DoubleAt( -349.5f, cN + .1f, L2 + .004f, 90, 92, 92 );
	Room( ex0, ex1, cS, cN, L2, C2, HERRING, "base", PLASTER, 1.0f, "oak", ('W', yc, AH + .2f), ('S', -359, HW), ('N', -359.6f, HW), ('N', -349.5f, DW + .1f) ); B( "red" ); Top( CARPET, ex0 + .5f, ex1 - .6f, yc - .7f, yc + .7f, L2 + .008f ); Text( "OFFICE OF THE MAYOR", V3( -359, cS + .012f, L2 + 3.1f ), V3( 0, 1, 0 ), .14f, new Color( .3f, .2f, .1f ), "Georgia" ); Text( "COMMITTEE ROOM", V3( -359.6f, cN - .012f, L2 + 3.1f ), V3( 0, -1, 0 ), .13f, new Color( .3f, .2f, .1f ), "Georgia" ); Text( "SUITE 204   TO LET", V3( -349.5f, cN - .012f, L2 + 3.15f ), V3( 0, -1, 0 ), .13f, new Color( .3f, .2f, .1f ), "Georgia" );
	Put( S + "home/upholstered_armchair/upholstered_armchair.vmdl", V3( ex1 - .8f, yc, L2 ), 180, root ); foreach ( var x in new[] { -355.8f, -352.4f, -346.2f } ) Put( S + "home/picture_frame_01/picture_frame_01.vmdl", V3( x, cS, L2 + 2f ), 90, root ); Lamp( V3( -355, yc, L2 + 3.2f ), 11, warm * 1.3f, root ); foreach ( var x in new[] { -359.5f, -348.5f } ) Chandelier( x, yc, C2 - 1f, C2, .34f, 6 );
	const float mx = -354f; Wall( Fr( mx, cS - .15f, -1, 0 ), cS - .15f - ey0 + .05f, L2 - .02f, C2 + .02f, .2f, PLASTER, PLASTER, "cream", "rose", (2.6f - HW, 2.6f + HW, L2, L2 + DH) ); OakDoor( mx + .1f, cS - 2.75f, L2 + .004f, 0, 92 );
	Room( ex0, mx, ey0, cS - .2f, L2, C2, HERRING, "base", PLASTER, .72f, "oak", ('N', -359, HW), ('E', cS - 2.75f, HW) ); Desk( mx - 2.4f, -128.2f, L2, 0, "wooden_desk_01" ); Put( S + "home/upholstered_sofa/upholstered_sofa.vmdl", V3( ex0 + .6f, -125.4f, L2 ), 0, root ); Put( S + "home/upholstered_armchair/upholstered_armchair.vmdl", V3( ex0 + .8f, -128.2f, L2 ), 0, root ); Put( S + "home/upholstered_armchair/upholstered_armchair.vmdl", V3( ex0 + .8f, -130f, L2 ), 0, root ); Put( "coffeetablea", V3( ex0 + 2f, -126.6f, L2 ), 0, root ); Put( "cabinetb", V3( mx - .3f, -130.4f, L2 ), 180, root ); Put( "cabinetb", V3( mx - .3f, -131f, L2 ), 180, root ); Put( S + "home/picture_frame_03/picture_frame_03.vmdl", V3( mx - .3f, -130.7f, L2 + 1.25f ), 180, root ); Chandelier( -359, -127.8f, C2 - 1.1f, C2, .5f, 8 );
	// mayor's office
	Room( mx + .2f, ex1, ey0, cS - .2f, L2, C2, HERRING, "base", PLASTER, .72f, "oak", ('W', cS - 2.75f, HW) ); B( "green" ); Top( CARPET, -351.8f, -345.4f, -131.4f, -124.6f, L2 + .008f ); B( "gold" ); Holed( ( a, b, c, d ) => Top( PLAIN, a, b, c, d, L2 + .011f ), -351.6f, -345.6f, -131.2f, -124.8f, -351.5f, -345.7f, -131.1f, -124.9f ); Desk( -347.2f, -128f, L2, 0, "wooden_desk_01", false ); Put( S + "office/desk_lamp/desk_lamp.vmdl", V3( -347.2f, -127.3f, L2 + .865f ), 60, root ); foreach ( float y in new[] { -127.2f, -128.8f } ) Put( S + "home/upholstered_armchair/upholstered_armchair.vmdl", V3( -349.6f, y, L2 ), 0, root ); IndoorFlag( ex1 - .5f, -126.1f, L2, "flagr", "flagw" ); IndoorFlag( ex1 - .5f, -129.9f, L2, "flagg", "flagw" );
	Seal( Fr( ex1, -128f, -1, 0 ), 0, .0f, L2 + 2.2f, .0001f, "gold", "green", "", "" ); { var bk = Fr( mx + .2f, -131f, 1, 0 ); B( "oak" ); OB( bk, WOOD, -1.9f, 1.9f, 0, .36f, L2, L2 + .08f ); foreach ( float a in new[] { -1.9f, -.65f, .6f, 1.86f } ) OB( bk, WOOD, a, a + .04f, 0, .36f, L2, L2 + 2.5f ); for ( int k = 0; k < 6; k++ ) OB( bk, WOOD, -1.9f, 1.9f, 0, .36f, L2 + .08f + k * .48f, L2 + .11f + k * .48f ); OB( bk, WOOD, -1.98f, 1.98f, 0, .42f, L2 + 2.5f, L2 + 2.6f ); var rnd = new Random( 7 ); string[] bs = { "red", "green", "flagb", "oakd", "marbler", "bronze" }; for ( int k = 0; k < 5; k++ ) for ( float a = -1.84f; a < 1.8f; ) { float w = .07f + (float)rnd.NextDouble() * .12f, h = .26f + (float)rnd.NextDouble() * .1f; bool post = MathF.Abs( a + .63f ) < .06f || MathF.Abs( a - .62f ) < .06f; if ( !post && rnd.Next( 9 ) > 0 ) { B( bs[rnd.Next( 6 )] ); OB5( Fr( mx + .24f, -131f, 1, 0 ), PLAIN, a, a + w - .003f, .22f, L2 + .11f + k * .48f, L2 + .11f + k * .48f + h ); } a += w; } }
	Put( S + "home/upholstered_sofa/upholstered_sofa.vmdl", V3( -349f, cS - .75f, L2 ), -90, root ); Put( S + "home/picture_frame_01/picture_frame_01.vmdl", V3( -349f, cS - .2f, L2 + 2f ), -90, root, 1.4f ); Chandelier( -348.8f, -128f, C2 - 1.2f, C2, .6f, 10 ); Lamp( V3( -353.5f, -127.8f, L2 + 3.2f ), 13, warm * 1.6f, root );
	// committee room, and vacant suite 204
	const float kx = -355.2f; Wall( Fr( kx, ey1 + .05f, -1, 0 ), ey1 - cN + .0f, L2 - .02f, C2 + .02f, .2f, PLASTER, PLASTER, "cream", "cream" ); Room( ex0, kx, cN + .2f, ey1, L2, C2, HERRING, "base", PLASTER, .72f, "oak", ('S', -359.6f, HW) ); { var t = Fr( -359.6f, -112.6f, 0, -1 ); B( "oak" ); OB( t, WOOD, -.75f, .75f, -2.6f, 2.6f, L2 + .72f, L2 + .78f ); foreach ( float d in new[] { -1.8f, 1.8f } ) OB( t, WOOD, -.4f, .4f, d - .06f, d + .06f, L2, L2 + .72f ); OB( t, WOOD, -.04f, .04f, -1.8f, 1.8f, L2 + .3f, L2 + .42f ); foreach ( int s in new[] { -1, 1 } ) for ( int i = 0; i < 4; i++ ) Put( S + "home/wooden_chair/wooden_chair_a.vmdl", V3( -359.6f + s * 1.1f, -114.5f + i * 1.25f, L2 ), s > 0 ? 180 : 0, root ); }
	Chandelier( -359.6f, -112.6f, C2 - 1.2f, C2, .6f, 10 ); Room( kx + .2f, ex1, cN + .2f, ey1, L2, C2, BOARDS, "base", CEILT, 0, "white", ('S', -349.5f, DW + .1f) ); foreach ( var x in new[] { -352.4f, -346.8f } ) foreach ( var y in new[] { -116.2f, -110f } ) Troffer( x, y, C2, false ); Lamp( V3( -355.1f, -112.8f, L2 + 3.3f ), 14, warm * 1.6f, root );
	cancellationToken.ThrowIfCancellationRequested();

	// ================= west wing: council chamber, two storeys high =================
	bld = "CH Council"; float wx0 = X0 + T, wx1 = PX0; Room( wx0, wx1, ey0, ey1, F, C2, HERRING, "base", PLASTER, .72f, "oak", ('E', yc, DW + .15f) ); B( "red" ); Top( CARPET, -399.4f, wx1 - .05f, yc - .85f, yc + .85f, F + .008f ); Top( CARPET, -398.9f, -395.6f, yc - 7.5f, yc + 7.5f, F + .006f );
	B( "white" ); for ( int i = 1; i < 4; i++ ) { float x = wx0 + i * 5f; OB( Fr( x, ey1, 0, 1 ), PLASTER, -.22f, .22f, ey0 - ey1, 0, C2 - .42f, C2 + .01f ); } for ( int i = 1; i < 6; i++ ) { float y = ey0 + i * 4.333f; OB( Fr( wx0, y, 0, -1 ), PLASTER, 0, 20, -.2f, .2f, C2 - .36f, C2 + .01f ); }
	{
		// public gallery
		float gx = wx1 - 3.5f; B( "base" ); Top( HERRING, gx, wx1, ey0, ey1, L2 ); B( "white" ); Under( PLASTER, gx, wx1, ey0, ey1, C1 + .02f ); var g = Fr( gx, ey1, -1, 0 ); float gl = ey1 - ey0; B( "oak" ); OB( g, WOOD, 0, gl, -.12f, 0, C1 - .06f, L2 + 1.0f ); OB( g, WOOD, 0, gl, -.2f, .08f, L2 + 1.0f, L2 + 1.07f ); OB5( g, WOOD, 0, gl, .06f, C1 - .06f, C1 + .14f ); for ( int i = 0; i < 20; i++ ) OB5( g, WOOD, gl * i / 20 + .12f, gl * (i + 1) / 20 - .12f, .03f, L2 + .0f, L2 + .84f );
		foreach ( float y in new[] { -132f, -127.4f, -123.4f, -117.6f, -113.6f, -109f } ) { B( "creamS" ); Rev( TRIM, gx + .35f, y, new[] { (.26f, F), (.26f, F + .12f), (.2f, F + .2f), (.17f, F + .34f), (.145f, C1 - .32f), (.19f, C1 - .28f), (.16f, C1 - .22f), (.27f, C1 - .04f), (.27f, C1 + .02f) }, 14 ); }
		foreach ( int s in new[] { -1, 1 } ) foreach ( float d in new[] { 1.0f, 2.3f } ) Pew( Fr( wx1, yc + s * 7.4f, -1, 0 ), -4.6f, 4.6f, d - .85f, L2 ); B( "red" ); Top( CARPET, gx + .3f, wx1, yc - 1.4f, yc + 1.4f, L2 + .008f );
		// dais, curved bench, staff table, lectern
		B( "oak" ); OB( Fr( wx0, yc, 1, 0 ), WOOD, -6.8f, 6.8f, 0, 5.3f, F, F + .45f ); B( "red" ); Top( CARPET, wx0, wx0 + 5.2f, yc - 6.7f, yc + 6.7f, F + .458f ); foreach ( int s in new[] { -1, 1 } ) for ( int i = 0; i < 2; i++ ) { B( "oak" ); OB( Fr( wx0, yc + s * (6.8f + .15f + i * .3f), 1, 0 ), WOOD, -.15f, .15f, .4f, 2.4f, F, F + .3f - i * .15f ); }
		float bx = -396.2f, br = 6.3f; for ( int i = 0; i < 14; i++ ) { float a = 180 - 49 + 7 * i + 3.5f; var f = FP( bx, yc, br * MathF.Cos( 3.5f * D2R ), a, true ); float hw = br * MathF.Sin( 3.5f * D2R ); B( "oak" ); OB( f, WOOD, -hw, hw, -.08f, 0, F + .45f, F + 1.42f ); B( "oakd" ); OB5( f, WOOD, -hw + .07f, hw - .07f, .03f, F + .6f, F + 1.28f ); B( "oak" ); OB( f, WOOD, -hw - .03f, hw + .03f, -.72f, .06f, F + 1.42f, F + 1.47f ); OB( f, WOOD, -hw - .01f, hw + .01f, -.62f, -.55f, F + .45f, F + 1.42f ); }
		string[] nm = { "WARD 1", "WARD 2", "WARD 3", "MAYOR", "WARD 4", "WARD 5", "CLERK" }; for ( int i = 0; i < 7; i++ ) { float a = 180 - 42 + 14 * i; var p = Pol( bx, yc, br + 1.2f, a, F + .46f ); Put( S + "office/office_chair/office_chair.vmdl", p, a + 180, root ); var f = FP( bx, yc, br, a, true ); B( "bronze" ); OB( f, METAL, -.2f, .2f, -.12f, -.09f, F + 1.47f, F + 1.57f ); Text( nm[i], At( f, 0, -.082f, F + 1.52f ), f.n, .05f, new Color( .95f, .85f, .55f ), "Poppins" ); B( "black" ); Tube( METAL, At( f, .3f, -.3f, F + 1.47f ), At( f, .3f, -.18f, F + 1.75f ), .008f, .014f, 6 ); }
		var bw = Fr( wx0, yc, 1, 0 ); B( "oakd" ); OB5( bw, WOOD, -5.6f, 5.6f, .07f, F + .45f, F + 6.6f ); B( "oak" ); OB5( bw, WOOD, -5.8f, 5.8f, .2f, F + 6.6f, F + 6.85f ); foreach ( float a in new[] { -5.3f, -3.2f, 3.2f, 5.3f } ) { OB5( bw, WOOD, a - .2f, a + .2f, .16f, F + .45f, F + 6.4f ); OB5( bw, WOOD, a - .27f, a + .27f, .22f, F + 6.35f, F + 6.6f ); } foreach ( float a in new[] { -4.25f, 4.25f } ) for ( int k = 0; k < 3; k++ ) OB5( bw, WOOD, a - .7f, a + .7f, .11f, F + .8f + k * 1.9f, F + 2.4f + k * 1.9f ); B( "red" ); OB5( bw, CARPET, -2.8f, 2.8f, .09f, F + .9f, F + 6.3f ); Seal( bw, 0, .09f, F + 4.6f, 1.2f, "gold", "green", "CITY OF IRONVALE", "FOUNDED 1887" ); IndoorFlag( wx0 + .7f, yc - 3.2f, F + .455f, "flagr", "flagw" ); IndoorFlag( wx0 + .7f, yc + 3.2f, F + .455f, "flagg", "flagw" );
		Put( S + "home/wooden_table_02/wooden_table_02.vmdl", V3( -397.6f, yc + 3f, F ), 0, root ); Put( S + "home/wooden_table_02/wooden_table_02.vmdl", V3( -397.6f, yc - 3f, F ), 0, root ); foreach ( float y in new[] { -3.5f, -2.5f, 2.5f, 3.5f } ) Put( S + "home/wooden_chair/wooden_chair_a.vmdl", V3( -396.7f, yc + y, F ), 180, root ); { var l = Fr( -397.5f, yc, -1, 0 ); B( "oak" ); OB( l, WOOD, -.3f, .3f, -.4f, 0, F, F + 1.1f ); OB5( l, WOOD, -.22f, .22f, .025f, F + .15f, F + 1f ); OB( l, WOOD, -.36f, .36f, -.48f, .08f, F + 1.1f, F + 1.15f ); }
		// bar rail and public pews
		foreach ( int s in new[] { -1, 1 } ) { var r = Fr( -394.6f, yc + s * 5.2f, 1, 0 ); B( "oak" ); OB( r, WOOD, -4.2f, 4.2f, -.05f, .05f, F + .78f, F + .86f ); OB( r, WOOD, -4.2f, 4.2f, -.03f, .03f, F + .08f, F + .16f ); for ( int i = 0; i <= 28; i++ ) { float a = -4.2f + 8.4f * i / 28; bool post = i % 7 == 0; OB( r, WOOD, a - (post ? .06f : .02f), a + (post ? .06f : .02f), post ? -.06f : -.02f, post ? .06f : .02f, F, F + (post ? .95f : .78f) ); } for ( int k = 0; k < 4; k++ ) Pew( Fr( -392.3f + k * 1.15f, yc + s * 5.2f, -1, 0 ), -4.1f, 4.1f, 0, F ); }
		foreach ( float y in new[] { yc - 6.5f, yc + 6.5f } ) { Chandelier( -396.5f, y, 50.6f, C2, 1.15f, 14 ); Lamp( V3( -396f, y, 50.9f ), 14, warm * 2.1f, root ); }
	}
}
cancellationToken.ThrowIfCancellationRequested();


// ================= IRONVALE COUNTY COURTHOUSE =================
{
	const float X0 = -419.8f, X1 = -398, Y0 = -203, Y1 = -153, G = 43.75f, T = .45f, CO = 51.1f, WT = 52.5f, x0 = X0 + T, x1 = X1 - T, y0 = Y0 + T, y1 = Y1 - T, LS = -183, LN = -173, SX = -413.8f; var warm = new Color( 1f, .87f, .68f );
	var fE = Fr( X1, Y0, 1, 0 ); var fW = Fr( X0, Y1, -1, 0 ); var fS = Fr( X0, Y0, 0, -1 ); var fN = Fr( X1, Y1, 0, 1 ); const float Z0 = G + 1.5f, Z1 = G + 6.1f;
	void Front( string area, (Vector3 o, Vector3 u, Vector3 n) f, float L, bool ends, float[] pil, (float c, char k)[] bays, params (float a0, float a1, float z0, float z1)[] extra )
	{	// k: t tall arched window, d tall with drawn blinds, r door, l low window with a dark light above
		bld = area; var ops = extra.ToList(); foreach ( var (c, k) in bays ) { if ( k is 't' or 'd' ) ops.Add( (c - .95f, c + .95f, Z0, Z1) ); if ( k == 'r' ) ops.Add( (c - DW, c + DW, G, G + 4.6f) ); if ( k == 'l' ) { ops.Add( (c - .8f, c + .8f, G + 1f, G + 2.9f) ); ops.Add( (c - .95f, c + .95f, G + 3.9f, Z1) ); } }
		Wall( f, L, 42.5f, WT, T, BRICK, PLASTER, "brick", "cream", ops.ToArray() );
		foreach ( var (c, k) in bays )
		{
			if ( k == 'r' ) { ArchFill( f, STONE, "lime", c, DW, G + 3.3f, G + 4.6f, .0f, -.2f, true, 16 ); Archivolt( f, STONE, "lime", c, DW, G + 3.3f, G + 4.6f, .3f, .12f, true, 16 ); foreach ( int s in new[] { -1, 1 } ) OB5( f, STONE, c + s * (DW + .15f) - .15f, c + s * (DW + .15f) + .15f, .12f, G, G + 3.3f ); CWin( f, c - DW, c + DW, G + DH, G + 4.6f, "green", 4, Array.Empty<float>(), .2f ); var p = At( f, c, -.28f, G + .004f ); DoubleAt( p.x, p.y, p.z, MathF.Atan2( -f.n.y, -f.n.x ) / D2R, 92, 92 ); B( "limed" ); OB( f, STONE, c - DW, c + DW, -T, .1f, G - .2f, G + .003f ); continue; }
			float lo = k == 'l' ? G + 3.9f : Z0; ArchFill( f, BRICK, "brick", c, .95f, Z1 - .95f, Z1, 0, -.2f ); Archivolt( f, STONE, "lime", c, .95f, Z1 - .95f, Z1, .25f, .09f ); foreach ( int s in new[] { -1, 1 } ) OB5( f, STONE, c + s * 1.08f - .14f, c + s * 1.08f + .14f, .11f, Z1 - 1.1f, Z1 - .92f );
			CWin( f, c - .95f, c + .95f, lo, Z1, "green", 3, k == 'l' ? new[] { Z1 - .95f } : new[] { Z0 + 1.2f, Z0 + 2.4f, Z1 - .95f }, .22f, k == 't' ? GLASS : DARKGLASS ); B( "lime" ); OB5( f, STONE, c - 1.2f, c + 1.2f, .16f, lo - .16f, lo ); if ( k == 'l' ) { CWin( f, c - .8f, c + .8f, G + 1f, G + 2.9f, "green", 2, new[] { G + 2.1f }, .22f ); B( "lime" ); OB5( f, STONE, c - 1f, c + 1f, .14f, G + .86f, G + 1f ); OB5( f, STONE, c - 1f, c + 1f, .1f, G + 2.9f, G + 3.15f ); } else { OB5( f, STONE, c - .95f, c + .95f, .05f, G + .55f, Z0 - .3f ); }
			if ( k is 't' ) Casing( (f.o - f.n * T, f.u * -1, f.n * -1), -c - .95f, -c + .95f, Z0, Z1, "white" ); if ( k == 'l' ) Casing( (f.o - f.n * T, f.u * -1, f.n * -1), -c - .8f, -c + .8f, G + 1f, G + 2.9f, "white" );
		}
		foreach ( var a in pil ) { B( "brick" ); OB5( f, BRICK, a - .42f, a + .42f, .18f, G + .9f, 50.7f ); B( "lime" ); OB5( f, STONE, a - .5f, a + .5f, .26f, G + .2f, G + .9f ); OB5( f, STONE, a - .5f, a + .5f, .26f, 50.7f, 50.85f ); OB5( f, STONE, a - .46f, a + .46f, .22f, 50.85f, 51.05f ); OB5( f, STONE, a - .56f, a + .56f, .32f, 51.05f, 51.2f ); }
	}
	float[] tall = { 3f, 7.6f, 12.2f, 16.8f, 33.2f, 37.8f, 42.4f, 47f }, pl = { .55f, 5.3f, 9.9f, 14.5f, 19.1f, 30.9f, 35.5f, 40.1f, 44.7f, 49.45f };
	Front( "CO East", fE, 50, false, pl, tall.Select( c => (c, 't') ).Append( (25f, 'r') ).ToArray(), (21.8f - .7f, 21.8f + .7f, G + 1.2f, G + 3.4f), (28.2f - .7f, 28.2f + .7f, G + 1.2f, G + 3.4f) ); foreach ( float c in new[] { 21.8f, 28.2f } ) { CWin( fE, c - .7f, c + .7f, G + 1.2f, G + 3.4f, "green", 2, new[] { G + 2.4f }, .22f ); B( "lime" ); OB5( fE, STONE, c - .95f, c + .95f, .14f, G + 1.05f, G + 1.2f ); OB5( fE, STONE, c - .92f, c + .92f, .1f, G + 3.4f, G + 3.65f ); }
	Front( "CO West", fW, 50, false, pl, new[] { 3f, 7.6f, 12.2f, 16.8f }.Select( c => (c, 't') ).Concat( new[] { 22f, 28f, 33.2f, 37.8f, 42.4f, 47f }.Select( c => (c, 'l') ) ).ToArray() );
	Front( "CO South", fS, 21.8f, true, new[] { .55f, 5.5f, 10.9f, 16.3f, 21.25f }, new[] { (3f, 'd'), (8.2f, 'd'), (13.6f, 'd'), (18.8f, 'd') } ); Front( "CO North", fN, 21.8f, true, new[] { .55f, 5.9f, 15.9f, 21.25f }, new[] { (3.2f, 't'), (18.6f, 't') }, (8.5f, 13.3f, 43.2f, 47.9f) );
	// plinth, courses, cornice, parapet, slate roof
	bld = "CO Roof"; Vector2[] ring = { new( X0, Y0 ), new( X1, Y0 ), new( X1, Y1 ), new( X0, Y1 ) }; B( "granite" ); foreach ( var (f, L, cuts) in new[] { (fE, 50f, new[] { (25 - DW - .3f, 25 + DW + .3f) }), (fW, 50f, Array.Empty<(float, float)>()), (fS, 21.8f, Array.Empty<(float, float)>()), (fN, 21.8f, new[] { (8.2f, 13.6f) }) } ) { float at = f.n.y != 0 ? -.14f : 0, end = f.n.y != 0 ? L + .14f : L; foreach ( var (a, b) in cuts ) { OB5( f, GRANITE, at, a, .14f, 42.6f, G + .1f ); at = b; } OB5( f, GRANITE, at, end, .14f, 42.6f, G + .1f ); }
	B( "lime" ); Sweep( TRIM, new Vector2[] { new( 0, 51.2f ), new( .2f, 51.2f ), new( .2f, 51.4f ), new( .26f, 51.44f ), new( .1f, 51.5f ), new( .1f, 51.86f ), new( .24f, 51.94f ), new( .24f, 52.06f ), new( .6f, 52.1f ), new( .6f, 52.26f ), new( .74f, 52.42f ), new( .74f, 52.48f ), new( 0, 52.55f ) }, ring, true );
	foreach ( var (f, L) in new[] { (fE, 50f), (fW, 50f), (fS, 21.8f), (fN, 21.8f) } ) { B( "lime" ); for ( float a = .1f; a < L - .1f; a += .62f ) OB5( f, TRIM, a, a + .26f, .5f, 51.92f, 52.09f ); Wall( f, L, WT, 53.25f, .3f, BRICK, BRICK, "brick", "brick" ); } Coping( new Vector2[] { ring[0], ring[1], ring[2], ring[3] }, 53.25f, "lime", TRIM, .3f, .08f, true );
	B( "base" ); Top( BITUMEN, X0 + .1f, X1 - .1f, Y0 + .1f, Y1 - .1f, 52.6f ); Hip( X0 + 1f, X1 - 1f, Y0 + 1f, Y1 - 1f, 52.7f, 4.3f, SLATE, "base" ); B( "lime" ); foreach ( float y in new[] { -196.5f, -160f } ) { OB( Fr( -414.8f, y, 0, -1 ), BRICK, -.5f, .5f, -.8f, .8f, 52.6f, 58.2f ); OB( Fr( -414.8f, y, 0, -1 ), TRIM, -.6f, .6f, -.9f, .9f, 58.2f, 58.4f ); }
	{	// cupola
		float ux = (X0 + X1) / 2, uy = -178, z = 56.2f; B( "lime" ); OB( Fr( ux, uy, 0, -1 ), STONE, -1.7f, 1.7f, -1.7f, 1.7f, z - .9f, z + 1.1f ); OB( Fr( ux, uy, 0, -1 ), TRIM, -1.85f, 1.85f, -1.85f, 1.85f, z + 1.1f, z + 1.25f ); for ( int i = 0; i < 8; i++ ) { var f = FP( ux, uy, 1.25f, i * 45 + 22.5f, false ); B( "lime" ); foreach ( int s in new[] { -1, 1 } ) OB( f, TRIM, s * .42f - .1f, s * .42f + .1f, -.12f, .06f, z + 1.25f, z + 3.4f ); B( "green" ); for ( int k = 0; k < 9; k++ ) FQ( f, PLAIN, V3( -.33f, .02f, z + 1.35f + k * .22f ), V3( .33f, .02f, z + 1.35f + k * .22f ), V3( .33f, -.1f, z + 1.6f + k * .22f ), V3( -.33f, -.1f, z + 1.6f + k * .22f ) ); }
		B( "limeS" ); Rev( TRIM, ux, uy, new[] { (1.3f, z + 3.35f), (1.62f, z + 3.42f), (1.62f, z + 3.58f), (1.2f, z + 3.66f) }, 16 ); B( "copperS" ); Rev( METAL, ux, uy, new[] { (1.5f, z + 3.6f), (1.42f, z + 4.05f), (1.1f, z + 4.55f), (.6f, z + 4.95f), (.12f, z + 5.15f) }, 16 ); B( "gold" ); Rev( METAL, ux, uy, new[] { (.1f, z + 5.1f), (.2f, z + 5.3f), (.1f, z + 5.5f), (.03f, z + 5.6f), (0f, z + 6.6f) }, 10 );
	}
	// east portico on the plaza
	bld = "CO Portico"; var pf = Fr( X1, -178, 1, 0 ); const float D = 3.3f, PH = 50.3f; B( "step" ); OB( pf, STONE, -5.6f, 5.6f, .1f, D, 42.6f, G ); for ( int i = 1; i < 4; i++ ) { OB( pf, STONE, -5.6f - i * .0f, 5.6f, D, D + i * .36f, 42.6f, G - i * .15f ); B( "stepd" ); OB5( Fr( X1 + D + (i - 1) * .36f, -178, 1, 0 ), PLAIN, -5.6f, 5.6f, .012f, G - (i - 1) * .15f - .04f, G - (i - 1) * .15f + .002f ); B( "step" ); }
	foreach ( float a in new[] { -4.8f, -1.75f, 1.75f, 4.8f } ) { var p = At( pf, a, D - .6f, 0 ); Column( p.x, p.y, G, PH, .4f, V3( 1, 0, 0 ), "lime" ); } B( "lime" ); OB( pf, STONE, -5.3f, 5.3f, D - 1f, D - .15f, PH, 51.2f ); foreach ( int s in new[] { -1, 1 } ) OB( pf, STONE, s * 4.87f - .43f, s * 4.87f + .43f, 0, D - 1f, PH, 51.2f ); OB( pf, TRIM, -5.6f, 5.6f, 0, D + .15f, 51.2f, 51.36f ); for ( float a = -5.2f; a < 5.2f; a += .5f ) OB( pf, TRIM, a, a + .22f, D - .15f, D + .05f, 51.04f, 51.2f );
	B( "white" ); FQ( pf, PLASTER, V3( -4.5f, 0, 50.9f ), V3( 4.5f, 0, 50.9f ), V3( 4.5f, D - 1f, 50.9f ), V3( -4.5f, D - 1f, 50.9f ) ); Text( "COUNTY COURTHOUSE", At( pf, 0, D - .13f, 50.74f ), pf.n, .3f, new Color( .16f, .13f, .1f ), "Georgia" );
	B( "limed" ); FQ( pf, STONE, V3( -5.4f, D - .3f, 51.36f ), V3( 5.4f, D - .3f, 51.36f ), V3( 0, D - .3f, 53.1f ) ); B( "lime" ); foreach ( int s in new[] { -1, 1 } ) foreach ( var (d, w, dz, h) in new[] { (D - .1f, .5f, 0f, .22f), (D, .75f, .16f, .14f) } ) Bar( TRIM, At( pf, s * 5.75f, d, 51.4f + dz ), At( pf, 0, d, 53.26f + dz ), w, h ); Seal( pf, 0, D - .3f, 52.05f, .5f, "gold", "green", "", "" );
	B( "copper" ); foreach ( int s in new[] { -1, 1 } ) { var q = new[] { At( pf, s * 5.8f, D + .4f, 51.62f ), At( pf, s * 5.8f, -.2f, 51.62f ), At( pf, 0, -.2f, 53.5f ), At( pf, 0, D + .4f, 53.5f ) }; Face( METAL, s > 0 ? q : q.Reverse().ToArray() ); }
	B( "step" ); { float xa = X1 + .5f, xb = X1 + 2.1f, ya = -172.4f, yb = -165.8f; Quad( STONE, V3( xa, ya, G ), V3( xb, ya, G ), V3( xb, yb, S0 ), V3( xa, yb, S0 ) ); B( "granite" ); Quad( GRANITE, V3( xb, ya, 42.8f ), V3( xb, yb, 42.8f ), V3( xb, yb, S0 ), V3( xb, ya, G ) ); B( "bronze" ); Rail( V3( xb - .05f, ya + .2f, G ), V3( xb - .05f, yb, S0 ), 1f, 1.2f, true ); }
	// vehicle door and apron on the service yard
	bld = "CO North"; B( "alu" ); foreach ( float a in new[] { 8.38f, 13.3f } ) OB( fN, METAL, a, a + .12f, -.05f, .07f, 43f, 47.9f ); OB( fN, METAL, 8.38f, 13.42f, -.05f, .07f, 47.9f, 48.02f ); OB( fN, METAL, 8.4f, 13.4f, -.95f, -.45f, 47.75f, 48.4f ); for ( float z = 47.35f; z < 47.9f; z += .1f ) OB( fN, METAL, 8.5f, 13.3f, -.2f, -.15f + (z * 10 % 2 < 1 ? .02f : 0), z, z + .095f ); B( "step" ); Quad( CONCR, At( fN, 13.4f, 4.6f, 43.1f ), At( fN, 8.4f, 4.6f, 43.1f ), At( fN, 8.4f, -T, G + .002f ), At( fN, 13.4f, -T, G + .002f ) ); foreach ( var (a, s) in new[] { (8.4f, 1), (13.4f, -1) } ) { var q = new[] { At( fN, a, 0, 42.8f ), At( fN, a, 4.6f, 42.8f ), At( fN, a, 4.6f, 43.1f ), At( fN, a, 0, G - .05f ) }; Face( CONCR, s > 0 ? q : q.Reverse().ToArray() ); } B( "bronzeS" ); foreach ( float a in new[] { 7.9f, 13.9f } ) Tube( METAL, At( fN, a, .55f, 43f ), At( fN, a, .55f, 44.2f ), .09f, -1, 12 );
	Text( "COUNTY HALL   LOADING", At( fN, 10.9f, .1f, 48.35f ), fN.n, .24f, new Color( .9f, .87f, .78f ), "Poppins" ); Put( S + "street/security_light/security_light.vmdl", At( fN, 7.2f, .0f, 48f ), 0, root );
	cancellationToken.ThrowIfCancellationRequested();

	// ---- inside: party walls ----
	bld = "CO Inner"; var wS = Fr( x0 - .02f, LS - .2f, 0, -1 ); var wN = Fr( x0 - .02f, LN, 0, -1 ); float W = x1 - x0 + .04f; float A( float x ) => x - x0 + .02f; const float courtX = -406f, hallX = -409f; Wall( wS, W, G - .05f, CO + .02f, .2f, PLASTER, PLASTER, "cream", "cream", (A( courtX ) - DW, A( courtX ) + DW, G, G + DH), (A( -416.8f ) - HW, A( -416.8f ) + HW, G, G + DH) ); Wall( wN, W, G - .05f, CO + .02f, .2f, PLASTER, PLASTER, "cream", "cream", (A( hallX ) - DW, A( hallX ) + DW, G, G + DH) ); DoubleAt( courtX, LS - .1f, G + .004f, -90, 92, 92 ); OakDoor( -416.8f, LS - .1f, G + .004f, -90, 92 ); DoubleAt( hallX, LN + .1f, G + .004f, -90, 92, 92 );
	// lobby
	bld = "CO Lobby"; const float LX = -413.6f; Room( LX, x1, LS, LN, G, CO, CHECK, "base", PLASTER, 1.1f, "oak", ('E', -178, DW + .15f), ('S', courtX, DW + .1f), ('N', hallX, DW + .1f), ('W', -181.6f, HW + .55f) ); var wR = Fr( LX - .2f, LN + .02f, -1, 0 ); Wall( Fr( LX, LS - .02f, 1, 0 ), LN - LS + .04f, G - .05f, CO + .02f, .2f, PLASTER, PLASTER, "cream", "cream", (1.42f - HW - .4f, 1.42f + HW + .4f, G, G + DH) ); Room( x0, LX - .2f, LS, -180.2f, G, G + 3.3f, CHECK, "white", CEILT, 0, "white", ('E', -181.6f, HW + .4f), ('S', -416.8f, HW), ('N', -418f, HW), ('N', -415.2f, HW) );
	Wall( Fr( x0 - .02f, -180.2f, 0, -1 ), LX - .16f - x0, G - .05f, G + 3.32f, .2f, PLASTER, PLASTER, "cream", "cream", (1.39f - HW, 1.39f + HW, G, G + DH), (4.19f - HW, 4.19f + HW, G, G + DH) ); OakDoor( -418f, -180.1f, G + .004f, 90, 92 ); OakDoor( -415.2f, -180.1f, G + .004f, 90, 92 ); Wall( Fr( -416.7f, -180.02f, 1, 0 ), 7.04f, G - .05f, G + 3.32f, .16f, PLASTER, PLASTER, "cream", "cream" );
	foreach ( var (a, b, wx) in new[] { (x0, -416.86f, x0), (-416.7f, LX - .2f, LX - .2f) } ) { Room( a, b, -180f, LN, G, G + 3.3f, CHECK, "base", CEILT, 0, "white", ('S', a < -417 ? -418f : -415.2f, HW) ); int s = wx == x0 ? 0 : 180; foreach ( float y in new[] { -173.7f, -175.1f } ) { Put( S + "bathroom/toilet_a/toilet_a.vmdl", V3( wx + (s == 0 ? .56f : -.56f), y, G ), s, root ); B( "sage" ); OB( Fr( wx, y - .68f, 0, -1 ), PLASTER, s == 0 ? 0 : -1.4f, s == 0 ? 1.4f : 0, -.015f, .015f, G + .18f, G + 2.05f ); } foreach ( float y in new[] { -177.2f, -178.1f } ) { Put( S + "bathroom/sink/sink_02.vmdl", V3( wx, y, G ), s, root ); B( "alu" ); OB( Fr( wx, y, s == 0 ? 1 : -1, 0 ), METAL, -.3f, .3f, 0, .02f, G + 1.25f, G + 2.05f ); } Troffer( (a + b) / 2, -176.8f, G + 3.3f, false ); }
	Troffer( -416.6f, -181.6f, G + 3.3f, false ); Lamp( V3( -416.6f, -179.2f, G + 2.9f ), 7, warm * 1.4f, root ); B( "cream" ); Under( PLASTER, x0, LX - .2f, LS, LN, CO );
	Text( "COURTROOM ONE", V3( courtX, LS + .012f, G + 3.3f ), V3( 0, 1, 0 ), .22f, new Color( .3f, .2f, .1f ), "Georgia" ); Text( "COUNTY HALL", V3( hallX, LN - .012f, G + 3.3f ), V3( 0, -1, 0 ), .22f, new Color( .3f, .2f, .1f ), "Georgia" ); Text( "RESTROOMS  -  JUDGE'S CHAMBERS", V3( LX + .012f, -181.58f, G + 3.15f ), V3( 1, 0, 0 ), .09f, new Color( .3f, .2f, .1f ), "Georgia" ); Seal( Fr( LX, -176.9f, 1, 0 ), 0, 0, G + 4.4f, 1.1f, "gold", "green", "IRONVALE COUNTY", "JUSTICE FOR ALL" );
	{ var d = Fr( LX + 2.1f, -176.9f, 1, 0 ); B( "oak" ); OB( d, WOOD, -1.7f, 1.7f, -.65f, 0, G, G + 1.05f ); OB( d, WOOD, -1.78f, 1.78f, -.72f, .08f, G + 1.05f, G + 1.1f ); for ( int i = 0; i < 4; i++ ) OB5( d, WOOD, -1.6f + i * .82f, -.86f + i * .82f, .03f, G + .15f, G + .92f ); Put( S + "office/office_chair/office_chair.vmdl", V3( LX + .85f, -176.9f, G ), 0, root ); Put( S + "office/computer_monitor_01/computer_monitor_01.vmdl", V3( LX + 1.75f, -176.2f, G + 1.1f ), 190, root ); }
	Pew( Fr( -401.4f, LS, 0, 1 ), -1.6f, 1.6f, .1f, G ); Pew( Fr( -402.6f, LN, 0, -1 ), -2.4f, 2.4f, .1f, G ); Chandelier( -405.4f, -178, 48.9f, CO, .9f, 12 ); Lamp( V3( -405.4f, -178, 48.2f ), 12, warm * 2.1f, root );
	// courtroom
	bld = "CO Court"; float c0 = SX + .2f, cy0 = y0, cy1 = LS - .2f, m = (c0 + x1) / 2; Wall( Fr( SX + .2f, y0 - .02f, 1, 0 ), cy1 - y0 + .04f, G - .05f, CO + .02f, .2f, PLASTER, PLASTER, "cream", "cream", (3.4f - HW, 3.4f + HW, G, G + DH), (13.2f - HW, 13.2f + HW, G, G + DH) ); OakDoor( SX + .1f, y0 + 3.38f, G + .004f, 180, 92 ); OakDoor( SX + .1f, y0 + 13.18f, G + .004f, 180, 92 );
	Room( c0, x1, cy0, cy1, G, CO, HERRING, "base", PLASTER, 1.3f, "oak", ('N', courtX, DW + .1f), ('W', y0 + 3.38f, HW), ('W', y0 + 13.18f, HW) ); B( "white" ); for ( int i = 1; i < 5; i++ ) { float y = cy0 + (cy1 - cy0) * i / 5; OB( Fr( c0, y, 0, -1 ), PLASTER, 0, x1 - c0, -.2f, .2f, CO - .38f, CO + .01f ); }
	B( "cream" ); foreach ( float c in new[] { 8.2f, 13.6f, 18.8f } ) FQ( Fr( X0, cy0, 0, 1 ), PLASTER, V3( -c - 1f, .012f, Z0 - .05f ), V3( -c + 1f, .012f, Z0 - .05f ), V3( -c + 1f, .012f, Z1 + .05f ), V3( -c - 1f, .012f, Z1 + .05f ) );
	{
		B( "oak" ); var b = Fr( m, cy0, 0, 1 ); OB( b, WOOD, -4.4f, 4.4f, 0, 3.4f, G, G + .5f ); foreach ( int s in new[] { -1, 1 } ) OB( b, WOOD, s * 4.65f - .25f, s * 4.65f + .25f, .3f, 1.9f, G, G + .25f ); B( "oakd" ); OB5( b, WOOD, -3.6f, 3.6f, .08f, G + .5f, G + 5.4f ); B( "oak" ); OB5( b, WOOD, -3.8f, 3.8f, .24f, G + 5.4f, G + 5.65f ); foreach ( float a in new[] { -3.35f, -1.6f, 1.6f, 3.35f } ) OB5( b, WOOD, a - .18f, a + .18f, .17f, G + .5f, G + 5.4f ); foreach ( float a in new[] { -2.47f, 2.47f } ) for ( int k = 0; k < 2; k++ ) OB5( b, WOOD, a - .55f, a + .55f, .12f, G + .8f + k * 2.3f, G + 2.8f + k * 2.3f ); Seal( b, 0, .08f, G + 4.1f, .85f, "gold", "green", "IRONVALE COUNTY", "1911" );
		B( "red" ); Top( CARPET, m - 4.3f, m + 4.3f, cy0 + .1f, cy0 + 2.3f, G + .506f ); B( "oak" ); OB( b, WOOD, -2.6f, 2.6f, 2.75f, 2.85f, G + .5f, G + 1.62f ); OB( b, WOOD, -2.7f, 2.7f, 2.1f, 2.95f, G + 1.62f, G + 1.68f ); foreach ( int s in new[] { -1, 1 } ) OB( b, WOOD, s * 2.55f - .05f, s * 2.55f + .05f, 2.1f, 2.75f, G + .5f, G + 1.62f ); B( "oakd" ); for ( int i = 0; i < 5; i++ ) OB5( Fr( m, cy0 + 2.85f, 0, 1 ), WOOD, -2.45f + i * 1f, -1.55f + i * 1f, .03f, G + .62f, G + 1.5f ); Put( S + "office/office_chair/office_chair.vmdl", V3( m, cy0 + 1.45f, G + .505f ), 90, root ); IndoorFlag( m - 3.95f, cy0 + .4f, G + .505f, "flagr", "flagw" ); IndoorFlag( m + 3.95f, cy0 + .4f, G + .505f, "flagg", "flagw" ); Text( "HON. R. M. CALDER", At( b, 0, 2.955f, G + 1.65f ), b.n, .05f, new Color( .9f, .75f, .4f ), "Georgia" );
		// witness box, clerk, jury, counsel, bar
		B( "oak" ); { var w = Fr( m + 3.6f, cy0 + 3.4f, 0, 1 ); OB( w, WOOD, -.75f, .75f, 0, 1.4f, G, G + .3f ); OB( w, WOOD, -.75f, .75f, 1.32f, 1.4f, G + .3f, G + 1.15f ); OB( w, WOOD, .67f, .75f, 0, 1.32f, G + .3f, G + 1.15f ); Put( S + "home/wooden_chair/wooden_chair_a.vmdl", V3( m + 3.6f, cy0 + 4.0f, G + .3f ), 90, root ); } Desk( m - 1.2f, cy0 + 4.2f, G, -90 );
		{ var j = Fr( x1, cy0 + 8.2f, -1, 0 ); B( "oak" ); OB( j, WOOD, -2.7f, 2.7f, 0, 1.15f, G, G + .4f ); OB( j, WOOD, -2.7f, 2.7f, 1.15f, 2.2f, G, G + .2f ); OB( j, WOOD, -2.7f, 2.7f, 2.2f, 2.28f, G, G + 1.0f ); OB( j, WOOD, -2.75f, 2.75f, 2.16f, 2.32f, G + 1.0f, G + 1.05f ); for ( int i = 0; i < 6; i++ ) { float y = cy0 + 8.2f - 2.2f + i * .88f; Put( S + "home/wooden_chair/wooden_chair_a.vmdl", V3( x1 - .55f, y, G + .4f ), 180, root ); Put( S + "home/wooden_chair/wooden_chair_a.vmdl", V3( x1 - 1.6f, y, G + .2f ), 180, root ); } }
		foreach ( int s in new[] { -1, 1 } ) { float x = m - .6f + s * 2.6f; B( "oak" ); var t = Fr( x, cy0 + 9.6f, 0, -1 ); OB( t, WOOD, -1.1f, 1.1f, -.45f, .45f, G + .74f, G + .8f ); foreach ( int q in new[] { -1, 1 } ) OB( t, WOOD, q * .95f - .05f, q * .95f + .05f, -.35f, .35f, G, G + .74f ); foreach ( int q in new[] { -1, 1 } ) Put( S + "home/wooden_chair/wooden_chair_a.vmdl", V3( x + q * .5f, cy0 + 10.45f, G ), -90, root ); Text( s < 0 ? "DEFENSE" : "COUNTY", At( t, 0, .46f, G + .77f ), t.n, .04f, new Color( .9f, .75f, .4f ), "Poppins" ); }
		foreach ( var (a0, a1) in new[] { (c0 + .05f, m - .7f), (m + .7f, x1 - .05f) } ) { var r = Fr( a0, cy0 + 11.8f, 0, -1 ); float l = a1 - a0; B( "oak" ); OB( r, WOOD, 0, l, -.06f, .06f, G + .8f, G + .88f ); OB( r, WOOD, 0, l, -.03f, .03f, G + .08f, G + .16f ); for ( int i = 0; i <= 24; i++ ) { bool post = i % 6 == 0; float a = l * i / 24, h = post ? .06f : .02f; OB( r, WOOD, a - h, a + h, -h, h, G, G + (post ? .96f : .8f) ); } } foreach ( int s in new[] { -1, 1 } ) for ( int k = 0; k < 4; k++ ) Pew( Fr( m + s * 3.5f, cy0 + 13.6f + k * 1.2f, 0, -1 ), -2.4f, 2.4f, 0, G );
		foreach ( float y in new[] { cy0 + 5.5f, cy0 + 13.6f } ) { Chandelier( m, y, 48.8f, CO, .95f, 12 ); Lamp( V3( m, y, 48.5f ), 13, warm * 2.1f, root ); }
	}
	// judge's chambers and jury room
	bld = "CO Chambers"; float jy = -194f, jx = SX; Wall( Fr( x0 - .02f, jy, 0, -1 ), jx - x0 + .04f, G - .05f, G + 3.32f, .2f, PLASTER, PLASTER, "cream", "cream" ); Room( x0, jx, y0, jy, G, G + 3.3f, HERRING, "base", PLASTER, .8f, "oak", ('E', y0 + 3.38f, HW) ); Room( x0, jx, jy + .2f, cy1, G, G + 3.3f, HERRING, "base", PLASTER, .8f, "oak", ('E', y0 + 13.18f, HW), ('N', -416.8f, HW) );
	Desk( -417f, -200.4f, G, 90, "wooden_desk_01", false ); Put( S + "home/upholstered_sofa/upholstered_sofa.vmdl", V3( -416.6f, jy - .55f, G ), -90, root ); Put( "cabinetb", V3( x0 + .3f, -195.2f, G ), 0, root ); { var t = Fr( -416.7f, -189f, 0, -1 ); B( "oak" ); OB( t, WOOD, -.6f, .6f, -1.8f, 1.8f, G + .72f, G + .78f ); foreach ( int s in new[] { -1, 1 } ) { OB( t, WOOD, -.35f, .35f, s * 1.4f - .05f, s * 1.4f + .05f, G, G + .72f ); for ( int i = 0; i < 3; i++ ) Put( S + "home/wooden_chair/wooden_chair_a.vmdl", V3( -416.7f + s * .95f, -190.2f + i * 1.2f, G ), s > 0 ? 180 : 0, root ); } } Troffer( -416.7f, -198f, G + 3.3f, false ); Troffer( -416.7f, -189f, G + 3.3f, false ); Lamp( V3( -416.7f, -193.9f, G + 2.9f ), 9, warm * 1.5f, root );
	// county hall: empty build space
	bld = "CO Hall"; B( "base" ); Top( CONCR, x0, x1, LN + .2f, y1, G ); B( "white" ); Under( PLASTER, x0, x1, LN + .2f, y1, CO ); foreach ( var (f, l, d0, d1) in new[] { (Fr( x1, LN + .2f, 0, 1 ), x1 - x0, x1 - hallX - DW, x1 - hallX + DW), (Fr( x0, y1, 0, -1 ), x1 - x0, -410.8f - x0 - .5f, -406.5f - x0), (Fr( x1, y1, -1, 0 ), y1 - LN - .2f, -1f, -1f), (Fr( x0, LN + .2f, 1, 0 ), y1 - LN - .2f, -1f, -1f) } ) { if ( d0 > 0 ) { OB5( f, PLASTER, 0, d0, .025f, G, G + .2f ); OB5( f, PLASTER, d1, l, .025f, G, G + .2f ); } else OB5( f, PLASTER, 0, l, .025f, G, G + .2f ); }
	B( "bronze" ); for ( int i = 1; i < 5; i++ ) { float y = LN + .2f + (y1 - LN - .2f) * i / 5; IBeam( METAL, V3( x0, y, CO - .3f ), V3( x1, y, CO - .3f ), Vector3.Up, .5f, .24f ); } foreach ( float x in new[] { -415.5f, -408.7f, -401.9f } ) foreach ( float y in new[] { -169f, -161.2f, -155.4f } ) Troffer( x, y, CO - .56f, false ); foreach ( float x in new[] { -413.8f, -403.6f } ) Lamp( V3( x, -163.2f, 49.6f ), 15, warm * 2.4f, root );
}
cancellationToken.ThrowIfCancellationRequested();


// ================= civic plaza, grounds and service yard =================
{
	var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ); var back = new List<Vector2>();
	foreach ( var e in doc.RootElement.EnumerateArray() ) { System.Text.Json.JsonElement J( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value; if ( J( "id" ).GetString() != "main" ) continue; foreach ( var a in J( "pts" ).EnumerateArray() ) { var v = a.EnumerateArray().Select( x => x.GetSingle() ).ToArray(); if ( v[0] > -435 && v[0] < -325 ) { var t = new Vector2( v[3], v[4] ); if ( t.x < 0 ) t = -t; back.Add( new Vector2( v[0] - t.y * 10.05f, v[1] + t.x * 10.05f ) ); } } }
	back = back.OrderBy( p => p.x ).ToList(); float Back( float x ) { for ( int i = 0; i + 1 < back.Count; i++ ) if ( x >= back[i].x && x <= back[i + 1].x ) return MathX.Lerp( back[i].y, back[i + 1].y, (x - back[i].x) / (back[i + 1].x - back[i].x) ); return x < back[0].x ? back[0].y : back[^1].y; }
	const float EX = -340.05f, WX = -420.55f, cx = -374.5f, fy = -163.5f; const float P = 43.15f;
	void Slab( string m, float xa, float xb, float ya, float yb, float z ) { for ( float x = xa; x < xb - .01f; x += 3 ) { float e = MathF.Min( x + 3, xb ), a = MathF.Max( ya, Back( x ) ), b = MathF.Max( ya, Back( e ) ), c = MathF.Max( yb, Back( e ) ), d = MathF.Max( yb, Back( x ) ); if ( c - b < .01f && d - a < .01f ) continue; Quad( m, V3( x, a, z ), V3( e, b, z ), V3( e, c, z ), V3( x, d, z ) ); } }
	bld = "Plaza";
	for ( float x = -397.5f; x < EX - .1f; x += 6 ) for ( float y = -207f; y < -140.5f; y += 6 ) { float e = MathF.Min( x + 5.6f, EX ), t = MathF.Min( y + 5.6f, -140.5f ); B( "base" ); Slab( PAVER, x, e, y, t, P ); B( "stepd" ); Slab( STONE, x, MathF.Min( x + 6, EX ), t, MathF.Min( y + 6, -140.5f ), P ); if ( e < EX ) Slab( STONE, e, MathF.Min( e + .4f, EX ), y, t, P ); }
	B( "base" ); Slab( PAVER, -419.9f, -397.5f, -215, -202.9f, P ); Slab( PAVER, WX, -419.7f, -216, -153, P ); Slab( PAVER, -364f, EX, -140.5f, -136.1f, P ); Slab( PAVER, -405f, -385f, -140.5f, -137.2f, P ); Slab( PAVER, X( 0 ), EX, -140.5f, -140.4f, P ); float X( float o ) => -386 + o;
	// lawns and beds against the buildings
	void Bed( float x0, float x1, float y0, float y1, string soil, float h = .28f ) { B( "granite" ); foreach ( var (a, b, c, d) in new[] { (x0, x1, y0, y0 + .22f), (x0, x1, y1 - .22f, y1), (x0, x0 + .22f, y0 + .22f, y1 - .22f), (x1 - .22f, x1, y0 + .22f, y1 - .22f) } ) OB( Fr( a, d, 0, -1 ), GRANITE, 0, b - a, 0, d - c, 42.9f, P + h ); B( "base" ); Top( soil, x0 + .2f, x1 - .2f, y0 + .2f, y1 - .2f, P + h - .06f ); }
	void Hedge( float x0, float x1, float y, float z ) { int n = Math.Max( 1, (int)MathF.Round( (x1 - x0) / 3.3f ) ); for ( int i = 0; i < n; i++ ) Put( "beech_hedge_40x128", V3( x0 + (x1 - x0) * (i + .5f) / n, y, z ), 90, root ); }
	void Flowers( float x0, float x1, float y0, float y1, float z, int n, int seed ) { var r = new Random( seed ); for ( int i = 0; i < n; i++ ) Put( $"summer_flowers_0{r.Next( 1, 4 )}", V3( x0 + (x1 - x0) * (float)r.NextDouble(), y0 + (y1 - y0) * (float)r.NextDouble(), z ), r.Next( 360 ), root, 1.2f + .5f * (float)r.NextDouble(), null, false ); }
	void Tree( float x, float y, float z, float k ) { Put( "oak_tree_3", V3( x, y, z ), x * 53 % 360, root, k, null, false ); var g = new GameObject( true, "Trunk" ); g.Parent = root; g.WorldPosition = V3( x, y, z ) * U; g.Tags.Add( "world" ); var c = g.Components.Create<CapsuleCollider>(); c.Start = Vector3.Zero; c.End = Vector3.Up * 90; c.Radius = 8; c.Static = true; }
	Bed( -363.2f, -344.2f, -136f, -134.2f, DIRT ); Hedge( -362.8f, -344.6f, -135.1f, P + .2f ); Bed( -405.3f, -385.6f, -137f, -134.2f, DIRT ); Hedge( -405f, -386f, -134.95f, P + .2f ); Flowers( -404.8f, -386.2f, -136.6f, -135.9f, P + .22f, 16, 3 );
	B( "base" ); Slab( GRASS, -420.5f, EX, -106.8f, -99.55f, P - .04f ); Slab( GRASS, EX - 3.2f, EX, -118.1f, -106.8f, P - .04f ); Slab( GRASS, EX - 3.2f, EX, -134f, -122.9f, P - .04f ); foreach ( float x in new[] { -401f, -392f, -357f, -348f } ) Tree( x, -102.6f, P - .1f, .62f ); foreach ( float y in new[] { -130.5f, -126.2f, -114.8f, -110.5f } ) Put( "beech_bush_regular_small", V3( -341.9f, y, P - .05f ), y * 31 % 360, root, .8f, null, false );
	// four raised planters with seat edges
	foreach ( int sx in new[] { -1, 1 } ) foreach ( int sy in new[] { -1, 1 } ) { float x = cx + sx * 13.2f - (sx < 0 ? 0 : 0), y = fy + sy * 9.5f; Bed( x - 5.2f, x + 5.2f, y - 3f, y + 3f, GRASS, .5f ); Tree( x + sx * 1.6f, y, P + .4f, .72f ); foreach ( int q in new[] { -1, 1 } ) Put( "beech_hedge_40x64", V3( x + q * 4.2f, y, P + .42f ), 0, root, .8f ); Flowers( x - 3f, x + 3f, y - 2.3f, y + 2.3f, P + .44f, 9, sx * 3 + sy + 9 ); }
	// fountain: moulded basin, two bowls, falling water
	bld = "Fountain"; B( "step" ); Rev( STONE, cx, fy, new[] { (5.7f, P - .1f), (5.7f, P + .15f), (4.3f, P + .15f) }, 48, false, true ); B( "limeS" ); Rev( TRIM, cx, fy, new[] { (4.95f, P + .15f), (4.95f, P + .28f), (4.75f, P + .34f), (4.75f, P + .62f), (4.95f, P + .7f), (4.95f, P + .82f), (4.85f, P + .86f), (4.35f, P + .86f), (4.35f, P + .2f) }, 48 ); B( "stepd" ); Rev( STONE, cx, fy, new[] { (4.4f, P + .2f), (0f, P + .2f) }, 48, false, true ); B( "water" ); Rev( WATER, cx, fy, new[] { (4.36f, P + .66f), (0f, P + .66f) }, 48, false, true );
	B( "limeS" ); Rev( TRIM, cx, fy, new[] { (1.1f, P + .2f), (1.1f, P + .8f), (.6f, P + .95f), (.42f, P + 1.2f), (.38f, P + 1.7f), (.6f, P + 1.85f), (1.5f, P + 2.05f), (2.05f, P + 2.3f), (2.1f, P + 2.42f), (1.95f, P + 2.42f), (1.6f, P + 2.26f) }, 32 ); Rev( TRIM, cx, fy, new[] { (.4f, P + 2.2f), (.3f, P + 2.5f), (.2f, P + 3.1f), (.35f, P + 3.2f), (.85f, P + 3.36f), (1.02f, P + 3.5f), (.92f, P + 3.52f), (.7f, P + 3.44f) }, 24 ); Rev( TRIM, cx, fy, new[] { (.16f, P + 3.4f), (.13f, P + 3.7f), (.22f, P + 3.85f), (.1f, P + 4.05f), (.04f, P + 4.1f) }, 14 ); B( "water" ); Rev( WATER, cx, fy, new[] { (1.98f, P + 2.38f), (.3f, P + 2.38f) }, 32, false, true ); Rev( WATER, cx, fy, new[] { (.94f, P + 3.49f), (.1f, P + 3.49f) }, 24, false, true );
	B( "jet" ); for ( int i = 0; i < 16; i++ ) { float a = i * 22.5f; for ( int k = 0; k < 5; k++ ) { float t0 = k / 5f, t1 = (k + 1) / 5f; Vector3 W( float t ) => Pol( cx, fy, 2.08f + t * .55f, a, P + 2.42f - t * t * 1.74f ); Tube( PLAIN, W( t0 ), W( t1 ), .022f, -1, 4, false ); } if ( i % 2 == 0 ) for ( int k = 0; k < 4; k++ ) { float t0 = k / 4f, t1 = (k + 1) / 4f; Vector3 W( float t ) => Pol( cx, fy, 1.0f + t * .4f, a, P + 3.5f - t * t * 1.1f ); Tube( PLAIN, W( t0 ), W( t1 ), .016f, -1, 3, false ); } } Tube( PLAIN, V3( cx, fy, P + 4.1f ), V3( cx, fy, P + 5f ), .05f, .02f, 6 );
	// flagpoles by Civic Avenue
	bld = "Plaza"; foreach ( var (y, k, h) in new[] { (-158.5f, 1, 10.5f), (-163.5f, 0, 12f), (-168.5f, 2, 10.5f) } ) { B( "granite" ); OB( Fr( -345.2f, y, 1, 0 ), GRANITE, -.8f, .8f, -.8f, .8f, 42.9f, P + .35f ); B( "lime" ); OB( Fr( -345.2f, y, 1, 0 ), STONE, -.86f, .86f, -.86f, .86f, P + .35f, P + .45f ); Flag( V3( -345.2f, y, P + .45f ), h, V3( -.35f, .94f, 0 ).Normal, 2.7f, 1.5f, k ); }
	// miners' memorial facing the fountain
	{ float my = -184.5f; var f = Fr( cx, my, 0, 1 ); B( "step" ); OB( f, STONE, -4f, 4f, -1.8f, 1.8f, 42.9f, P + .15f ); OB( f, STONE, -3.5f, 3.5f, -1.3f, 1.3f, P + .15f, P + .3f ); B( "granite" ); OB( f, GRANITE, -1.1f, 1.1f, -.8f, .8f, P + .3f, P + 1.9f ); B( "lime" ); OB( f, TRIM, -1.2f, 1.2f, -.9f, .9f, P + 1.9f, P + 2.05f ); foreach ( int s in new[] { -1, 1 } ) { B( "granite" ); OB( f, GRANITE, s * 2.2f - 1.1f, s * 2.2f + 1.1f, -.3f, .3f, P + .3f, P + 1.5f ); B( "lime" ); OB( f, TRIM, s * 2.2f - 1.15f, s * 2.2f + 1.15f, -.36f, .36f, P + 1.5f, P + 1.6f ); }
		B( "granite" ); { float z0 = P + 2.05f, z1 = P + 6.6f, a = .62f, b = .38f; var lo = new[] { V3( cx - a, my - a, z0 ), V3( cx + a, my - a, z0 ), V3( cx + a, my + a, z0 ), V3( cx - a, my + a, z0 ) }; var hi = new[] { V3( cx - b, my - b, z1 ), V3( cx + b, my - b, z1 ), V3( cx + b, my + b, z1 ), V3( cx - b, my + b, z1 ) }; for ( int i = 0; i < 4; i++ ) { int j = (i + 1) % 4; Quad( STONE, lo[i], lo[j], hi[j], hi[i] ); Face( STONE, new[] { hi[i], hi[j], V3( cx, my, z1 + .7f ) } ); } } var gold = new Color( .86f, .66f, .3f ); foreach ( int s in new[] { 1, -1 } ) { var g = Fr( cx, my, 0, s ); B( "bronze" ); OB( g, METAL, -.85f, .85f, .8f, .83f, P + .65f, P + 1.7f ); Text( "IN MEMORY OF THE", At( g, 0, .84f, P + 1.5f ), g.n, .07f, gold, "Georgia" ); Text( "41 MINERS", At( g, 0, .84f, P + 1.27f ), g.n, .17f, gold, "Georgia" ); Text( "KESSLER PIT  -  MARCH 9, 1932", At( g, 0, .84f, P + 1.02f ), g.n, .055f, gold, "Georgia" ); Text( "THEY LIT THIS CITY", At( g, 0, .84f, P + .84f ), g.n, .06f, gold, "Georgia" ); } }
	// globe standards, benches, bins
	var posts = new[] { (-387.5f, -146f), (-361.5f, -146f), (-393f, -158f), (-393f, -169f), (-352.5f, -148.5f), (-349f, -178.5f), (-364f, -184f), (-385f, -189f) }; int pi = 0; foreach ( var (x, y) in posts )
	{
		B( "bronzeS" ); Rev( METAL, x, y, new[] { (.24f, P), (.24f, P + .1f), (.15f, P + .3f), (.1f, P + .7f), (.07f, P + .85f), (.05f, P + 3.1f), (.11f, P + 3.2f), (.06f, P + 3.35f) }, 10 ); foreach ( int s in new[] { -1, 1 } ) { Tube( METAL, V3( x, y, P + 2.75f ), V3( x + s * .45f, y, P + 3.0f ), .022f, -1, 5 ); B( "emitS" ); Rev( EMIT, x + s * .45f, y, new[] { (.08f, P + 3.0f), (.17f, P + 3.16f), (.12f, P + 3.32f), (0f, P + 3.38f) }, 10 ); B( "bronzeS" ); } B( "emitS" ); Rev( EMIT, x, y, new[] { (.09f, P + 3.35f), (.2f, P + 3.54f), (.14f, P + 3.72f), (0f, P + 3.8f) }, 10 ); if ( pi++ < 2 ) Lamp( V3( x, y - 1f, P + 4.2f ), 13, new Color( 1f, .84f, .6f ) * 1.4f, root );
	}
	var bench = S + "park/timber_park_bench/timber_park_bench.vmdl"; foreach ( int s in new[] { -1, 1 } ) { foreach ( float y in new[] { -2.1f, 2.1f } ) Put( bench, V3( cx + s * 7.1f, fy + y, P ), s > 0 ? 180 : 0, root ); Put( bench, V3( cx + s * 13f, fy + 13.6f, P ), 90, root ); Put( bench, V3( cx + s * 13f, fy - 13.6f, P ), -90, root ); Put( S + "park/park_bin/park_bin.vmdl", V3( cx + s * 7.1f, fy, P ), 0, root ); }
	for ( float x = -384f; x < -343f; x += 3.4f ) Put( "bollard_classic", V3( x, Back( x ) + .7f, P ), 0, root );
	// service yard behind the courthouse and staff parking on the west side
	bld = "Yard"; B( "base" ); Slab( ASPH, WX, -397.5f, -153.0f, -137.2f, 43.1f ); Slab( ASPH, WX, -405.75f, -137.2f, -106.8f, 43.1f ); B( "paint" ); for ( int i = 0; i < 9; i++ ) Quad( PLAIN, V3( WX + .3f, -134.6f + i * 2.9f, 43.112f ), V3( WX + 5.3f, -134.6f + i * 2.9f, 43.112f ), V3( WX + 5.3f, -134.48f + i * 2.9f, 43.112f ), V3( WX + .3f, -134.48f + i * 2.9f, 43.112f ) ); B( "limed" ); for ( int i = 0; i < 8; i++ ) OB( Fr( WX + .8f, -133.1f + i * 2.9f, 1, 0 ), CONCR, -.85f, .85f, -.08f, .08f, 43.1f, 43.22f ); foreach ( var (i, id) in new[] { (0, "vista_car"), (2, "vista_pickup"), (5, "vista_car") } ) Put( id, V3( WX + 3.1f, -133.1f + i * 2.9f, 43.1f ), 180, root );
	foreach ( var y in new[] { -112f, -111.4f, -110.8f } ) Put( "electricalmeter", V3( -405.72f, y, 44.4f ), 180, root );
}
cancellationToken.ThrowIfCancellationRequested();


// ================= merge everything =================
{
	var parents = new Dictionary<string, GameObject>(); var counts = new Dictionary<string, int>();
	foreach ( var (key, list) in buckets )
	{
		cancellationToken.ThrowIfCancellationRequested(); if ( list.Count == 0 ) continue; var part = key.Split( '|' ); var s = styles[part[1]]; if ( !parents.TryGetValue( part[0], out var pg ) ) { pg = new GameObject( true, part[0] ); pg.Parent = root; parents[part[0]] = pg; }
		counts[part[0]] = counts.GetValueOrDefault( part[0] ) + list.Count; for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).ToList(); Flush( part[1], pg, s.solid, s.smooth, s.c, part[1] is not ("glass" or "emit" or "emitS" or "joint" or "paint" or "water" or "jet" or "void") ); }
	}
	return new { faceTotal, counts, texts, doorCount, objects = root.GetAllObjects( true ).Count(), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
}
