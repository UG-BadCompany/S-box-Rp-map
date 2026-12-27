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

#line 1 "hl_gal.cs"
var root = Root( "Corrow Highlands" );
var outp = new List<string>();
var rows = new[]{ "wood_a wood_trim_03 wood_trim_weathered_blend_01 plasterbark woodenceilinga woodenflooringa woodenflooringb woodenflooringc wood_blend_wood_wetrotten_a_hs sbox/floor/wooden_flooring_b2 sbox/floor/wooden_flooring_c_dirty",
"roof_tile_a corrugated_roof_a roof_metal_panels_a1_hs roof_metal_panels_copper_hs roof_bitumen_panels stone_brick_tile_01 stone_brick_tile_02 stonebricktile2 stonebricktile stonebricktiledirty floor_rock_a",
"cliff_rock_a cliff_rock_b cliff_rock_c wall_gravel_slab_a floor_gravel_a floor_gravel_b floor_gravel_sand_a floor_dirt_a floor_dirt_c sbox/wall/block_c2 sbox/wall/wallpaper_a",
"woodtrimpolished sbox/trimsheets/wood/wood_trim_polished metal_painted_black_a_hs sbox/glass/glass_a foama floor_tile_02 floortilec sbox/floor/tile_b sbox/wall/tile_a glass_dotted_a metal_painted_c_rust" };
float z = 144f; int rr=0;
foreach ( var row in rows ) { float x = 895;
  foreach ( var id0 in row.Split(' ') ) { var id = id0.Contains('/') ? "materials/"+id0+".vmat" : id0;
    try { await Mats(id); Face( id, new[]{ new Vector3(x,610,z), new Vector3(x+3.25f,610,z), new Vector3(x+3.25f,610,z+3.25f), new Vector3(x,610,z+3.25f)}, new[]{ new Vector2(0,1),new Vector2(1,1),new Vector2(1,0),new Vector2(0,0)} ); outp.Add($"r{rr} {id0} {matCache[id].ShaderName}"); } catch(Exception e){ outp.Add("BAD "+id0); }
    x += 3.4f; }
  z += 3.4f; rr++; }
Flush("m",root,false);
string A(string p) => string.Join(' ', p.Split(' ').Select(q=>"models/sbox/"+q+"/"+q[(q.LastIndexOf('/')+1)..]+".vmdl"));
var mr = new[]{
 A("home/sofa home/upholstered_sofa home/upholstered_armchair home/wooden_chair home/wooden_table_01 home/wooden_table_02 home/wooden_table_03 home/bentwood_chair")+" coffeetablea tablerounda bed_frame_01 mattress "+A("home/single_mattress home/metal_bed_frame_01")+" wardrobe01 wooden_desk_01",
 "wooden_desk_02 cabinet_a3 cabinetb modern_shelving_a6 modern_shelving_wall_a1 modern_shelving_wall_b1 old_cooker fridge chestfreezer "+A("kitchen/kitchen_work_counter_03 kitchen/kitchen_work_counter_04 bathroom/toilet_a home/radiator")+" models/sbox/bathroom/toilet/toilet_01.vmdl models/sbox/bathroom/toilet/toilet_02.vmdl models/sbox/bathroom/bathtub/bathtub_01.vmdl models/sbox/bathroom/sink/sink_01.vmdl models/sbox/bathroom/sink/sink_02.vmdl models/sbox/bathroom/bathroomprops/towel_rail/towel_rail.vmdl lockershelf",
 "wooden_door_01a wooden_door_01b wooden_door_01c wooden_door_01d wooden_door_01e wooden_door_frame_single_01a wooden_door_frame_single_02a wooden_door_frame_double_01a old_window lantern pendant_light sconce_wall_light bulkhead_light ceilingfana electricalmeter consumerunit bench_table_01 old_bench "+A("park/timber_park_bench park/park_bin")+" metal_wheely_bin metalwheelybin02 street_bin",
 "woodaxe ibc_water_tank water_drum_01 wooden_crate wooden_crate_01 wooden_crate_02 low_wood_fence_beam_1 low_wood_fence_beam_2 plywood_stack wheelbarrow "+A("industrial/gas_cylinder_tall industrial/gas_cylinder_fat industrial/fire_extinguisher home/clock_01 home/picture_frame_01 home/picture_frame_02 home/picture_frame_03 office/desk_lamp")+" models/sbox/warehouse/oil_drums/oil_drum_a.vmdl models/sbox/warehouse/woodencrates/woodencrate_01.vmdl models/sbox/street/book_01/books_01.vmdl models/sbox/street/book_01/books_02.vmdl fryingpan largesaucepan chopping_board_01 kitchen_utensils_a_ladle toaster watering_can_01 models/sbox/kitchen/beer_keg/beer_cask.vmdl models/sbox/home/umbrella_stand/umbrella_stand.vmdl models/sbox/street/street_signs/sign_plate_parking_arrow.vmdl models/sbox/street/street_signs/sign_pole.vmdl models/sbox/street/street_signs/sign_dead_end.vmdl logo_johnsmill_a sign_rail storage_box_01 lamp_post_lamp_01 door_knob_a models/sbox/doors/door_a/door_handle_01a.vmdl" };
float X = 880; foreach ( var row in mr ) { float y = 606;
  foreach ( var id in row.Split(' ') ) { cancellationToken.ThrowIfCancellationRequested(); try { await Models(id); } catch { outp.Add("BAD "+id); continue; } var b = modelCache[id].Bounds; y -= b.Maxs.y/U;
    Put(id,new Vector3(X,y,143.55f-b.Mins.z/U),0,root,1,null,false); outp.Add($"{System.IO.Path.GetFileNameWithoutExtension(id)} [{b.Mins.x:0},{b.Mins.y:0},{b.Mins.z:0}..{b.Maxs.x:0},{b.Maxs.y:0},{b.Maxs.z:0}] p{modelCache[id].Physics?.Parts.Count??0} y{y:0.0}"); y += b.Mins.y/U - .3f; }
  X += 20; }
outp.Add("swim "+typeof(WaterVolume).IsSubclassOf(typeof(Component)));
return string.Join("\n",outp);
