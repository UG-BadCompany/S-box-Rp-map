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

#line 1 "wf_probe.cs"
var outp = new List<string>();
for ( float y = -800; y >= -1060; y -= 10 ) outp.Add( y + ": " + string.Join( " ", new[]{100,120,140,160,175,190,210,230,250,270,290,310}.Select( x => Ground( x, y ).ToString("0.0") ) ) );
foreach ( var id in "skip pallet_dev crate_stack_01 pipe_stack models/sbox/warehouse/shipping_container/shipping_container_01.vmdl models/sbox/warehouse/shipping_container/shipping_container_02.vmdl models/sbox/warehouse/shipping_container/shipping_container_03.vmdl models/sbox/warehouse/shipping_container/shipping_container_04.vmdl models/sbox/warehouse/shipping_container/shipping_container_05.vmdl models/sbox/warehouse/shipping_container/shipping_container_06.vmdl models/sbox/warehouse/shipping_container/shipping_container_open.vmdl models/sbox/warehouse/wooden_pallet/pallet.vmdl models/sbox/warehouse/oil_drums/oil_drum_a.vmdl models/sbox/warehouse/woodencrates/woodencrate_01.vmdl models/sbox/warehouse/woodencrates/woodencrate_02.vmdl models/sbox/street/chain_link_fence_panel_01/chain_link_fence_panel_01.vmdl models/sbox/street/chain_link_fence_panel_02/chain_link_fence_panel_02.vmdl models/sbox/street/chain_link_fence_panel_03/chain_link_fence_panel_03.vmdl models/sbox/street/concrete_barrier/concrete_barrier.vmdl models/sbox/street/security_light/security_light.vmdl models/sbox/street/street_signs/sign_speed_5.vmdl models/sbox/street/street_signs/sign_stop.vmdl models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl models/sbox/industrial/industrial_light/industrial_light.vmdl models/sbox/industrial/wall_light/wall_light.vmdl models/sbox/office/office_chair/office_chair.vmdl models/sbox/office/computer_monitor_01/computer_monitor_01.vmdl models/sbox/industrial/lockers/locker_group_01.vmdl models/sbox/doors/door_metal_a/door_metal_a.vmdl models/sbox/doors/door_metal_b/door_metal_b.vmdl models/sbox/doors/doorframes/doorframe_metal_single.vmdl models/sbox/industrial/fire_extinguisher/fire_extinguisher.vmdl models/sbox/industrial/metal_ladder_01/metal_ladder_01.vmdl models/sbox/industrial/metal_ladder_01/metal_ladder_02.vmdl metaldoor02a metaldoor03a metaldoor04a office_desk warehousenoticesign waterbase_sign dangersign01 dangersign02 signagedanger03 signagekeepclear01 signagenoparking01 signageassemblypoint02 cctvsign01 old_bench bench_table_01 dock_weed_clump ibc_water_tank bulkbaga2 vista_truck vista_flatbed vista_pickup vista_van street_lamp_tall parking_barrier models/sbox/shop/security_shutter/security_shutter_curtain_128.vmdl models/sbox/shop/security_shutter/security_shutter_box_middle.vmdl cablefloor01 wooden_crate_01 weapon_crate storage_box_01 water_drum_01 forklift_down_dev models/sbox/industrial/gas_cylinder/gas_cylinder_01a.vmdl models/sbox/street/traffic_cone/traffic_cone.vmdl models/sbox/warehouse/cardboard_carton_01/cardboard_carton_01.vmdl models/sbox/office/desk_lamp/desk_lamp.vmdl models/sbox/home/clock_01/clock_01.vmdl step_ladder_02 windowframe_metal_b windowframe_metal_c windowframe_metal_a pendant_light industrial_light_fixture bulkhead_light".Split(' ') ) {
  try { await Models( id ); var m = modelCache[id]; var b = m.Bounds; var names = string.Join(",", Enumerable.Range(0,m.Materials.Length).Select(i=>System.IO.Path.GetFileNameWithoutExtension(m.Materials[i]?.Name))); outp.Add( $"{System.IO.Path.GetFileNameWithoutExtension(id)} {b.Size.x:0}x{b.Size.y:0}x{b.Size.z:0} m {b.Mins.x:0},{b.Mins.y:0},{b.Mins.z:0} p{m.Physics?.Parts.Count??0} mg{m.MaterialGroupCount} {names}" ); } catch ( Exception e ) { outp.Add( "BAD " + id ); } }
foreach ( var g in scene.Children ) outp.Add( g.Name + " " + g.Children.Count );
return string.Join( "\n", outp );
