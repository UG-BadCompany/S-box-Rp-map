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

#line 1 "dtc_gal.cs"
const string S = "models/sbox/", MS = "materials/sbox/";
var ids = new[]{ MS+"wall/block_a.vmat", MS+"wall/block_a2.vmat", MS+"wall/block_b.vmat", MS+"wall/block_c.vmat", MS+"wall/block_c2.vmat", MS+"wall/block_c3.vmat", "stonebricktile","stonebricktile2","stone_brick_tile_01","stone_brick_tile_02","wall_gravel_slab_a","concrete_pol_01","conc_pol_pnt_01","floor_painted_asphalt", MS+"wall/concrete_painted_a.vmat", MS+"wall/plaster_b.vmat", MS+"wall/plaster_c.vmat", MS+"wall/plaster_d.vmat", "plaster_f",
 "roof_metal_panels_copper_hs","roof_metal_panels_a1_hs","roof_tile_a","floortilec","floor_tile_02", MS+"floor/tile_a.vmat", MS+"floor/tile_a2.vmat", MS+"floor/tile_b.vmat", MS+"floor/tile_c.vmat","floor_pavement_tile_a","pavement_tile_01","woodfloorherringbonea","woodenfloorchevrona","woodenflooringb","woodenceilinga","wood_a", MS+"wall/plaster_panelled_01.vmat", MS+"wall/plaster_panelled_01b.vmat","wallpaperpatterna","wallpaperpatternbold","wallpaperstripes", MS+"trimsheets/wood/wood_trim_polished.vmat","floorgrassb","floor_grass_a","concrete_polished_02_blend","wall_brick_new","wall_brick_d" };
await Mats( ids ); await Mats("floor_asphalt_b");
var root = Root( "Downtown Civic" ); int i = 0;
void T( string s, Vector3 at, float cap ) { var g = new GameObject( true, "t" ); g.Parent = root; g.WorldPosition = at * U; g.WorldRotation = Rotation.LookAt( new Vector3( 0, 1, 0 ), Vector3.Up ); var t = g.Components.Create<TextRenderer>(); var sc = t.TextScope; sc.Text = s; sc.FontName = "Poppins"; sc.FontWeight = 700; sc.FontSize = 128; sc.TextColor = Color.Yellow; t.TextScope = sc; t.Scale = cap * U / 90; }
foreach ( var id in ids ) { float x = -400 + (i % 12) * 3.6f, z = 43.2f + (i / 12) * 4; Box( id, new( x, -120, z ), new( x + 3.3f, -119, z + 3.4f ) ); T( System.IO.Path.GetFileNameWithoutExtension( id ), new( x + 1.6f, -120.05f, z + 3.6f ), .2f ); i++; } Flush( "sw", root );
var ms = $@"office_desk wooden_desk_01 wooden_desk_02 {S}office/office_chair/office_chair.vmdl {S}home/wooden_chair/wooden_chair.vmdl {S}home/wooden_chair/wooden_chair_a.vmdl {S}home/clock_01/clock_01.vmdl {S}home/wooden_table_01/wooden_table_01.vmdl {S}home/wooden_table_02/wooden_table_02.vmdl {S}home/wooden_table_03/wooden_table_03.vmdl {S}doors/doorframes/doorframe_double.vmdl {S}doors/door_a/door_a.vmdl {S}doors/door_b/door_b.vmdl {S}home/door_03/door_03.vmdl wooden_door_01a wooden_door_01b wooden_door_01c wooden_door_01d wooden_door_01e {S}doors/doorframes/doorframe_single.vmdl wooden_door_frame_double_01a wooden_door_frame_double_02a sconce_wall_light {S}industrial/wall_light/wall_light.vmdl lantern bench_table_01 old_bench {S}park/park_bin/park_bin.vmdl beech_hedge_40x128 beech_hedge_40x64 summer_flowers_01 summer_flowers_02 summer_flowers_03 summer_flowers_04 tree_oak_small_a tree_oak_medium_a oak_tree_3 beech_shrub_wide_small beech_bush_regular_small pine_bush_low_a modern_shelving_a6 cabinet_a3 cabinetb {S}home/tv/tv.vmdl {S}office/desk_lamp/desk_lamp.vmdl {S}office/computer_monitor_01/computer_monitor_01.vmdl {S}office/computer_keyboard/computer_keyboard.vmdl {S}bathroom/sink/sink_01.vmdl {S}bathroom/sink/sink_02.vmdl {S}bathroom/toilet_a/toilet_a.vmdl {S}bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl fire_alarm_a fire_exit_light bollard_classic {S}street/book_01/books_01.vmdl {S}street/book_01/books_03.vmdl lamp_post_lamp_01 lamp_post_pole_base lamp_post_pole_bottom lamp_post_pole_top iron_fence_128 iron_fence_post {S}home/picture_frame_03/picture_frame_03.vmdl {S}street/cctv_globe/cctv_globe.vmdl modern_shelving_wall_b1 ceilingfana {S}home/upholstered_sofa/upholstered_sofa.vmdl {S}home/upholstered_armchair/upholstered_armchair.vmdl {S}park/timber_park_bench/timber_park_bench.vmdl advertising_board";
await Models( ms ); var o = new List<string>(); float X = -400, Y = -128; int n = 0;
foreach ( var (id, m) in modelCache ) { var b = m.Bounds; float w = MathF.Max( b.Size.y, 24 ) / U + .5f; if ( X + w > -345 ) { X = -400; Y -= 9; } var g = Put( id, new Vector3( X + w / 2, Y, 43.3f - b.Mins.z / U ), 0, root ); g.WorldRotation = Rotation.FromYaw( -90 ); T( (n++).ToString(), new( X + w / 2, Y - 1.5f, 43.4f ), .25f ); X += w; o.Add( $"{n - 1} {System.IO.Path.GetFileNameWithoutExtension( id )} min {b.Mins.x:0},{b.Mins.y:0},{b.Mins.z:0} size {b.Size.x:0}x{b.Size.y:0}x{b.Size.z:0} ph{m.Physics?.Parts.Count ?? 0} @({X - w / 2:0.0},{Y})" ); }
Box( "floor_asphalt_b", new( -402, -175, 43 ), new( -343, -121, 43.29f ) ); Flush( "fl", root );
return string.Join( "\n", o );
