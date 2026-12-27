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

#line 1 "ru_gal.cs"
var root = Root( "Harlan Flats" );
var rows = new[]{ "wood_a wood_trim_01 wood_trim_02 wood_trim_03 wood_trim_painted wood_trim_weathered_blend_01 wood_trim_weathered_blend_02 plasterbark brokenplanktrima woodenceilinga woodenflooringa woodenflooringb woodenflooringc wood_blend_wood_wetrotten_a_hs",
"chipboard_a sbox/floor/wooden_flooring_a sbox/floor/wooden_flooring_b sbox/floor/wooden_flooring_b2 sbox/floor/wooden_flooring_c sbox/floor/wooden_flooring_c_dirty sbox/trimsheets/wood/wood_trim_painted sbox/trimsheets/wood/wood_trim_polished sbox/trimsheets/wood/plywood_trim_painted woodtrimpolished roof_tile_a corrugated_roof_a roof_metal_panels_a1_hs roof_metal_panels_copper_hs",
"floor_dirt_a floor_dirt_b floor_dirt_c floor_dirt_d floor_gravel_a floor_gravel_b floor_gravel_sand_a grass_mud_blend_01a grassmudblend01b grassmudblend01c floor_grass_a floorgrassb trash_a foama",
"metal_painted_c metal_painted_c_rust metal_painted_c_rust2 metal_trim_painted_01 metal_trim_painted_02 metal_trim_galvanized metal_trim_01 sbox/metal/corrugated_wall_b_rust_blend stone_brick_tile_01 wall_brick_c wallpaperpatterna wallpaperpatternb wallpaperpatternc wallpaperstripes" };
var outp = new List<string>(); float z = 172;
foreach ( var row in rows ) { float x = 40;
  foreach ( var id0 in row.Split(' ') ) { var id = id0.Contains('/') ? "materials/"+id0+".vmat" : id0;
    try { await Mats(id); Face( id, new[]{ new Vector3(x,690,z), new Vector3(x+3,690,z), new Vector3(x+3,690,z+3), new Vector3(x,690,z+3)}, new[]{ new Vector2(0,1),new Vector2(1,1),new Vector2(1,0),new Vector2(0,0)} ); outp.Add(id+" "+matCache[id].ShaderName); } catch(Exception e){ outp.Add("BAD "+id+e.Message); }
    x += 3.2f; }
  z -= 3.2f; }
Flush("m",root,false);
string A(string p) => string.Join(' ', p.Split(' ').Select(q=>"models/sbox/"+q+"/"+q[(q.LastIndexOf('/')+1)..]+".vmdl"));
var mr = new[]{ "old_cooker fridge washingmachine wardrobe01 wooden_desk_01 cabinet_a3 cabinetb bed_frame_01 bed_frame_02 mattress modern_shelving_a6 chestfreezer microwave "+A("home/sofa home/upholstered_sofa home/upholstered_armchair home/tv home/wooden_chair home/wooden_table_01 home/wooden_table_02 home/wooden_table_03 home/single_mattress home/metal_bed_frame_01 home/radiator kitchen/kitchen_work_counter_03 kitchen/kitchen_work_counter_04"),
 A("bathroom/toilet_a bathroom/bathroomprops/towel_rail home/clock_01 home/picture_frame_01 home/picture_frame_02 home/bentwood_chair shop/cash_register shop/trolley park/timber_park_bench vehicles/wheels/tractor_wheel warehouse/wooden_pallet industrial/wall_light industrial/ceiling_light industrial/light_bulb_fitting kitchen/kitchen_shelving")+" models/sbox/bathroom/toilet/toilet_01.vmdl models/sbox/bathroom/bathtub/bathtub_01.vmdl models/sbox/bathroom/sink/sink_01.vmdl models/sbox/bathroom/sink/sink_02.vmdl models/sbox/kitchen/kitchen_shelving/kitchen_shelving_01.vmdl models/sbox/industrial/petrol_can/petrol_can_01.vmdl models/sbox/warehouse/oil_drums/oil_drum_a.vmdl models/sbox/warehouse/woodencrates/woodencrate_01.vmdl models/sbox/office/desk_lamp/desk_lamp.vmdl models/sbox/industrial/metal_ladder_01/metal_ladder_01.vmdl models/sbox/street/book_01/books_01.vmdl models/sbox/construction/step_ladder/step_ladder_01.vmdl models/sbox/vehicles/wheels/car_tyre/tyre.vmdl",
 "vista_hay_bale_1 vista_hay_bale_2 vista_farm_hay_03 vista_farm_fence_01 vista_farm_fence_02 low_wood_fence_beam_1 low_wood_fence_beam_2 bench_table_01 old_bench tablerounda coffeetablea wooden_crate wooden_crate_01 wooden_crate_02 rake01 woodaxe wheelbarrow water_drum_01 weapon_crate_soft ladder wooden_door_01a wooden_door_01b wooden_door_01c wooden_door_01d wooden_door_01e old_window lantern pendant_light sconce_wall_light electricalmeter ceilingfana satellite_dish2",
 "vista_pickup vista_truck vista_flatbed vista_van pickup_dev summer_flowers_01 summer_flowers_02 summer_flowers_03 summer_flowers_04 beech_hedge_40x128 beech_hedge_96x128 beech_bush_regular_small beech_shrub_wide_small tallgrass_a tallgrass_b tallgrass_c grass_clump_a grass_weeds_01 yellow_weed_flower large_weed_clump telegraph_pole vista_farm_silo" };
float X = 60; foreach ( var row in mr ) { float y = 690;
  Quad("chipboard_a", new(X-4,y-60,149.98f),new(X+3,y-60,149.98f),new(X+3,y+4,149.98f),new(X-4,y+4,149.98f)); Flush("floor",root,false);
  foreach ( var id in row.Split(' ') ) { cancellationToken.ThrowIfCancellationRequested(); try { await Models(id); } catch { outp.Add("BAD "+id); continue; } var b = modelCache[id].Bounds; y -= b.Maxs.y/U;
    var g = Put(id,new Vector3(X,y,150-b.Mins.z/U),0,root,1,null,false); outp.Add($"{System.IO.Path.GetFileNameWithoutExtension(id)} [{b.Mins.x:0},{b.Mins.y:0},{b.Mins.z:0}..{b.Maxs.x:0},{b.Maxs.y:0},{b.Maxs.z:0}] p{modelCache[id].Physics?.Parts.Count??0} y{y:0.0}"); y += b.Mins.y/U - .35f; }
  X += 40; }
return string.Join("\n",outp);
