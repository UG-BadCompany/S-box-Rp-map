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

#line 1 "q_gal.cs"
var root = Root( "Kessler Quarry" );
var mats = "floor_gravel_a floor_gravel_b floor_gravel_sand_a floor_rock_a cliff_rock_a cliff_rock_b cliff_rock_c concrete_aggregate|metal_painted_c metal_painted_c_rust metal_painted_c_rust2 metal_trim_01 metal_trim_02 metal_trim_galvanized metal_trim_painted_01 materials/sbox/trimsheets/metal/rust_trim.vmat|steel_diamond_plate_blend_a materials/sbox/floor/floor_steel_diamond_plate_blend_a.vmat materials/sbox/metal/corrugated_wall_b_rust_blend.vmat corrugated_roof_a materials/sbox/trimsheets/rubber/rubber_trim_01.vmat metal_painted_black_a_hs roof_metal_panels_a1_hs decal_tire_mark_a|materials/sbox/wall/concrete_painted_a.vmat concrete_a_moss_hs concreterough concrete_pol_01 floor_concrete_a wall_gravel_slab_a materials/sbox/wall/block_a.vmat floor_dirt_a".Split( '|' );
for ( int r = 0; r < mats.Length; r++ ) { var ids = mats[r].Split( ' ' ); await Mats( ids ); for ( int k = 0; k < ids.Length; k++ ) { float x = 957 + k * 4.2f, y = -345 + r * 16; var a = new Vector3( x, y, 22.4f ); Face( ids[k], new[] { a, a + new Vector3( 4, 0, 0 ), a + new Vector3( 4, 0, 4 ), a + new Vector3( 0, 0, 4 ) }, new[] { new Vector2( 0, 1 ), new Vector2( 1, 1 ), new Vector2( 1, 0 ), new Vector2( 0, 0 ) } ); } }
Flush( "mats", root );
var rows = new[] {
 "models/sbox/street/dirt_pile/dirt_pile_01.vmdl models/sbox/street/dirt_pile/dirt_pile_02.vmdl models/sbox/street/dirt_pile/dirt_pile_strt_01.vmdl dirt_mound_b terrain_embankment_a2 terrain_embankment_a3 terrain_embankment_a4 terrain_embankment_a5 rock_scatter_pile_02 rock_scatter_pile_03 rock_scatter_pile_05 rockscatterpile06 rock_scatter_02 rock_scatter_03 debris_concrete_chunk_01 debris_concrete_chunk_07 debris_concrete_chunk_12 debris_concrete_chunk_20 models/sbox/street/concrete_barrier/concrete_barrier.vmdl models/sbox/vehicles/wheels/tractor_wheel/tractor_wheel.vmdl",
 "catwalk_ladder catwalk_ladder_a railing industrial_stair_step_a railing_mid_a_64 models/sbox/industrial/metal_ladder_01/metal_ladder_01.vmdl models/sbox/construction/cement_mixer/cement_mixer.vmdl models/sbox/warehouse/oil_drums/oil_drum_a.vmdl models/sbox/industrial/lockers/locker_group_01.vmdl models/sbox/industrial/parts_drawers/parts_drawers.vmdl models/sbox/kitchen/kitchen_shelving/kitchen_shelving_01.vmdl models/sbox/industrial/industrial_light/industrial_light.vmdl models/sbox/office/studio_light_projector/studio_light_projector.vmdl models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl models/sbox/street/security_light/security_light.vmdl scrap_block scrap_ball toolchest models/sbox/industrial/gas_cylinder_tall/gas_cylinder_tall.vmdl",
 "electricalindustrialpanel1 electricenclosureoldbasket 3phaseunit streetcabinetold electricallever dangersign01 dangersign02 constructionzonesign clipsign01 signagedanger03 signagedanger04 signageassemblypoint02 fold_const_sign keepclearsign02 warehousenoticesign models/sbox/street/street_signs/sign_speed_20.vmdl models/sbox/street/street_signs/sign_stop.vmdl models/sbox/street/street_signs/sign_roadworks.vmdl aircon_unit_large_128x64_b waterbase_sign",
 "office_desk models/sbox/office/office_chair/office_chair.vmdl models/sbox/office/computer_monitor_01/computer_monitor_01.vmdl models/sbox/office/computer_keyboard/computer_keyboard.vmdl models/sbox/office/computer_drive_unit/computer_drive_unit.vmdl cabinet_a3 cabinetb modern_shelving_a6 fridge microwave water_drum_01 models/sbox/home/plastic_chair/plastic_chair.vmdl metaldoor02a metaldoor03a metaldoor04a metal_door_01a models/sbox/doors/doorframes/doorframe_metal_single.vmdl models/sbox/doors/door_metal_a/door_metal_a.vmdl windowframe_metal_a windowframe_metal_c ceiling_halogen models/sbox/industrial/fire_extinguisher/fire_extinguisher.vmdl",
 "metal_beam_a_128 metal_beam_a_bracket_out pipe_a_128 pipe_a_valve_area models/sbox/industrial/modular_pipe_kit/m_pipe_l.vmdl square_metal_stack2 sheet_stack pipe_stack models/sbox/industrial/corrugated_metal_panel_01/corrugated_metal_panel_01.vmdl models/sbox/shop/security_shutter/security_shutter_curtain_128.vmdl models/sbox/shop/security_shutter/security_shutter_box_middle.vmdl models/sbox/vehicles/wheels/car_tyre/tyre.vmdl ladder step_ladder_02 models/sbox/street/traffic_cone/traffic_cone.vmdl models/sbox/warehouse/shipping_container/shipping_container_open.vmdl models/sbox/industrial/petrol_can/petrol_can_01.vmdl" };
var outp = new List<string>(); var bad = new List<string>();
for ( int r = 0; r < rows.Length; r++ )
{
	float x = 940, y = -390 + r * 8;
	foreach ( var id in rows[r].Split( ' ' ) )
	{
		try { await Models( id ); } catch ( Exception e ) { bad.Add( id ); continue; }
		var b = modelCache[id].Bounds; float w = b.Size.x / U; x += w / 2 + .3f;
		var go = Put( id, new Vector3( x - b.Center.x / U, y - b.Center.y / U, 22.35f - b.Mins.z / U ), 0, root, 1, null, false ); x += w / 2 + .3f;
		outp.Add( $"{id.Split( '/' )[^1]} [{b.Mins.x:0},{b.Mins.y:0},{b.Mins.z:0}..{b.Maxs.x:0},{b.Maxs.y:0},{b.Maxs.z:0}] p{modelCache[id].Physics?.Parts.Count ?? 0} @{x - w / 2 - .3f:0}" );
	}
}
return new { bad, outp, s = clock.Elapsed.TotalSeconds };
