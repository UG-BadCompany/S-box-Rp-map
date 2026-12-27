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

#line 1 "suburbs3.cs"
// Birch Road: an older working street. Semi-detached pair, two bungalows, a 1960s house, a house under renovation,
// a corner shop with a flat above, a row of lock-up garages and an allotment.
// The helper section is the one from suburbs2.cs with a mirror mode (Flip) added; each building is drawn in its own frame
// (x along the street, y into the plot, z = 0 at pad level) and moved into place by Close().
// Routes for the walking test are written to .build/birch_routes.json and read by birch_check.cs.
// Each house is drawn in its own frame (x along the street, y into the plot, z = 0 at pad level) and moved into place by Close().
const string WD = "materials/sbox/trimsheets/plastic/plastic_trim_clean_blend.vmat", FW = "materials/sbox/trimsheets/wood/plywood_trim_painted.vmat", PK = "materials/sbox/trimsheets/wood/wood_trim_painted.vmat", PL = "plasterbark", LIT = "materials/sbox/fx/light_100.vmat", OAK = "materials/sbox/floor/wooden_flooring_c.vmat", DARKWD = "materials/sbox/trimsheets/wood/wood_trim_polished.vmat",
	TL = "floortilec", ROOF = "roof_tile_a", FLATROOF = "materials/sbox/roof/roof_bitumen_panels.vmat", BRICK_A = "wall_brick_d", BRICK_B = "wall_brick_new", CC = "materials/sbox/ceiling/ceiling_plaster_01.vmat", SLAB = "concrete_aggregate", GRASS = "floor_grass_a",
	DIRT = "floor_dirt_a", GRAV = "floor_gravel_a", ASPH = "floor_asphalt_b", GL = "materials/sbox/glass/glass_a.vmat", GALV = "metal_trim_galvanized", PAVE = "floor_concrete_a";
const string HM = "models/sbox/home/", BT = "models/sbox/bathroom/", ST = "models/sbox/street/", OFF = "models/sbox/office/";
const string SOFA1 = HM + "sofa/sofa.vmdl", SOFA2 = HM + "upholstered_sofa/upholstered_sofa.vmdl", ARMCH = HM + "upholstered_armchair/upholstered_armchair.vmdl", CHAIR = HM + "wooden_chair/wooden_chair_a.vmdl", TABLE = HM + "wooden_table_02/wooden_table_02.vmdl", LOWT = HM + "wooden_table_03/wooden_table_03.vmdl",
	PIC1 = HM + "picture_frame_01/picture_frame_01.vmdl", PIC2 = HM + "picture_frame_02/picture_frame_02.vmdl", PIC3 = HM + "picture_frame_03/picture_frame_03.vmdl", PCHAIR = HM + "plastic_chair/plastic_chair.vmdl", WC = BT + "toilet_a/toilet_a.vmdl", SINK = BT + "sink/sink_01.vmdl", RAIL = BT + "bathroomprops/towel_rail/towel_rail.vmdl",
	DLAMP = OFF + "desk_lamp/desk_lamp.vmdl", OCHAIR = OFF + "office_chair/office_chair.vmdl", WBIN = ST + "wheelie_bin/wheelie_bin.vmdl", MIXER = "models/sbox/construction/cement_mixer/cement_mixer.vmdl", PALLET = "models/sbox/warehouse/wooden_pallet/pallet.vmdl", CONE = ST + "traffic_cone/traffic_cone.vmdl", DEAD = ST + "street_signs/sign_dead_end.vmdl", CARTON = "models/sbox/warehouse/cardboard_carton_01/cardboard_carton_01.vmdl";
await Mats( LIT, WD, FW, PK, PL, OAK, DARKWD, TL, ROOF, FLATROOF, BRICK_A, BRICK_B, CC, SLAB, GRASS, DIRT, GRAV, ASPH, GL, GALV, PAVE );
await Models( string.Join( " ", SOFA1, SOFA2, ARMCH, CHAIR, TABLE, LOWT, PIC1, PIC2, PIC3, PCHAIR, WC, SINK, RAIL, DLAMP, OCHAIR, WBIN, MIXER, PALLET, CONE, DEAD, CARTON ) );
await Models( "beech_hedge_40x32 weed_tree_small weed_tree_large wooden_door_01a wooden_door_01b wooden_door_01c wooden_door_01d wooden_door_01e wardrobe01 fridge old_cooker washingmachine microwave toaster cabinet_a3 modern_shelving_a6 modern_shelving_wall_b1 aircon electricalmeter consumerunit pendant_light sconce_wall_light switch double_socket_back_wall_socket satellite_dish2 bench_table_01 bench_plastic constructionzonesign beech_hedge_40x128 beech_bush_regular_small beech_bush_small beech_shrub_wide_small summer_flowers_01 summer_flowers_02 summer_flowers_03 grass_clump_a grass_clump_b tallgrass_c oak_tree_3 street_lamp_short telegraph_pole fence_panel_large fencing_feet plywood_stack pipe_stack wheelbarrow bulkbaga2 brick_group_01 vista_car vista_pickup toolchest books_x largesaucepan fryingpan chopping_board_01 storage_box_01 step_ladder_02 paint_can book_01 rake01 skip chestfreezer street_bin flourbag cardboard_box ibc_water_tank telephone_box_no_door brick_scatter_01 metal_wheely_bin".Replace( "books_x ", "" ) );
repeat[ROOF] = 1.9f; repeat[FLATROOF] = 2.4f; repeat[BRICK_A] = 2.5f; repeat[BRICK_B] = 2.5f; repeat[CC] = 2.6f; repeat[TL] = 1.7f; repeat[GRASS] = 3.6f; repeat[SLAB] = 2.2f; repeat[PL] = 1.1f; repeat[GALV] = 1.5f; repeat[OAK] = 2.6f; repeat[ASPH] = 4; repeat[PAVE] = 3;
var root = Root( "Birch Road" ); var rnd = new Random( 41 ); float R( float a, float b ) => a + (float)rnd.NextDouble() * (b - a);

// ---- buckets: faces sharing a tint and collision setting become one mesh
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadows)>(); var buckets = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
void Style( string k, float r, float g, float b, bool solid = true, float smooth = 0, bool shadows = true ) => styles[k] = (new Color( r, g, b ), solid, smooth, shadows);
void In( string k, Action build ) { int i = faces.Count; build(); if ( !buckets.TryGetValue( k, out var l ) ) buckets[k] = l = new(); l.AddRange( faces.GetRange( i, faces.Count - i ).Select( f => k == "walk" && f.m == SLAB ? (CC, f.p, f.uv) : f ) ); faces.RemoveRange( i, faces.Count - i ); }
var ops = new List<(string kind, bool ax, float c0, float c1, float s0, float s1, float z0, float z1, int units, int hinge, string leaf, string drape, float swing, Color? paint)>();
int fitFrom = 0; Vector3 org = default; float yaw = 0; GameObject home = root; float? mx = null;   // mx: reflect local x about mx / 2 (used by Flip)
Vector3 T( Vector3 v ) { if ( mx is float mq ) v.x = mq - v.x; float a = yaw * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return org + new Vector3( v.x * c - v.y * s, v.x * s + v.y * c, v.z ); }
void Open( string name, Vector3 at, float turn ) { org = at; yaw = turn; ops.Clear(); fitFrom = 0; home = new GameObject( true, name ); home.Parent = root; home.Tags.Add( "world" ); }
void Close()
{
	foreach ( var (k, l) in buckets.Where( b => b.Value.Count > 0 ).ToArray() )
	{
		cancellationToken.ThrowIfCancellationRequested(); var s = styles[k];
		for ( int i = 0; i < l.Count; i += 4500 ) { foreach ( var f in l.Skip( i ).Take( 4500 ) ) faces.Add( (f.m, f.p.Select( T ).ToArray(), f.uv) ); Flush( k, home, s.solid, s.smooth, s.tint, s.shadows ); }
	}
	buckets.Clear();
}
GameObject P( string id, float x, float y, float z, float turn, float scale = 1, bool solid = true, Color? tint = null, Rotation? rot = null ) => Put( id, T( new Vector3( x, y, z ) ), (mx is null ? turn : 180 - turn) + yaw, home, scale, rot is Rotation q ? Rotation.FromYaw( yaw ) * q : null, solid, tint );
void Light( float x, float y, float z, float metres, float power = 1 ) { }   // fittings only here; real lamps come from Glow

int doorCount = 0; string trim = "white"; Style( "white", 1, 1, 1 ); Style( "cream", .93f, .88f, .76f ); Style( "blue", .56f, .66f, .74f ); Style( "sage", .62f, .69f, .55f ); Style( "navy", .13f, .17f, .24f ); Style( "red", .42f, .11f, .09f ); Style( "natural", 1, 1, 1 ); Style( "lamp", 1, 1, 1, false, 0, false ); Style( "handle", .8f, .82f, .84f, false ); Style( "lip", .16f, .17f, .19f, false );
Style( "roofA", .95f, .82f, .72f ); Style( "roofB", .62f, .64f, .7f ); Style( "roofC", 1f, .72f, .55f ); Style( "glass", 1, 1, 1, true, 0, false ); Style( "ceiling", 1, 1, .98f );
Style( "wWarm", .98f, .93f, .82f ); Style( "wGrey", .84f, .87f, .9f ); Style( "wGreen", .78f, .86f, .75f ); Style( "wWhite", 1, 1, .97f ); Style( "wBlue", .68f, .8f, .92f ); Style( "wTerra", .93f, .76f, .62f );
Style( "carpet", .66f, .6f, .52f ); Style( "carpetB", .5f, .56f, .62f ); Style( "steel", .8f, .82f, .84f ); Style( "black", .06f, .06f, .07f ); Style( "cabA", .86f, .88f, .84f ); Style( "cabB", .3f, .4f, .44f ); Style( "top", .42f, .4f, .4f ); Style( "topB", .95f, .94f, .92f );
Style( "softW", 1, 1, 1, true, 70 ); Style( "softB", .3f, .42f, .58f, true, 70 ); Style( "softR", .62f, .27f, .2f, true, 70 ); Style( "softG", .42f, .52f, .38f, true, 70 ); Style( "curtA", .72f, .63f, .48f, false, 50 ); Style( "curtB", .4f, .5f, .58f, false, 50 ); Style( "rug", .5f, .2f, .16f ); Style( "rugB", .3f, .36f, .42f );
Style( "lawn", .82f, .98f, .55f ); Style( "fence", .82f, .72f, .62f ); Style( "tyre", .1f, .1f, .1f, false ); Style( "mail", .18f, .2f, .22f, true, 45 ); Style( "wire", .05f, .05f, .05f, false, 0, false ); Style( "mulch", .62f, .45f, .35f ); Style( "drive", 1.0f, .97f, .92f ); Style( "walk", .93f, .91f, .86f ); Style( "kerb", .7f, .68f, .64f ); Style( "sign", 1, 1, 1 );

// ---- drawing helpers
void Cap( string m, Vector3 a, Vector3 b, float w, float h )
{   // square bar with closed ends
	Bar( m, a, b, w, h ); var f = (b - a).Normal; var r = Vector3.Cross( f, MathF.Abs( f.z ) > .95f ? Vector3.Forward : Vector3.Up ).Normal; var u = Vector3.Cross( r, f ).Normal; r *= w / 2; u *= h / 2;
	Quad( m, a - r - u, a + r - u, a + r + u, a - r + u ); Quad( m, b - r + u, b + r + u, b + r - u, b - r - u );
}
void WUv( int from ) { for ( int i = from; i < faces.Count; i++ ) { var (m, p, _) = faces[i]; var a = p[1] - p[0]; var b = p[^1] - p[0]; if ( b.Length > a.Length ) (a, b) = (b, a); a = a.Normal; b = b.Normal; float o = R( 0, 3 ), v = R( .13f, .3f ); faces[i] = (m, p, p.Select( q => new Vector2( (Vector3.Dot( q - p[0], a ) + o) / 3.2512f, Math.Min( .5f, v + MathF.Abs( Vector3.Dot( q - p[0], b ) ) / 3.2512f ) ) ).ToArray()); } }
void Bx( string m, float x0, float x1, float y0, float y1, float z0, float z1 ) { int i = faces.Count; Box( m, new Vector3( MathF.Min( x0, x1 ), MathF.Min( y0, y1 ), z0 ), new Vector3( MathF.Max( x0, x1 ), MathF.Max( y0, y1 ), z1 ) ); if ( m is WD or DARKWD or FW ) WUv( i ); }
// Box against a wall plane: s runs along the wall, d out of it. ax = wall runs along x, c = plane coordinate, n = direction of d.
void Wb( string m, bool ax, float c, int n, float s0, float s1, float d0, float d1, float z0, float z1 ) { if ( ax ) Bx( m, s0, s1, c + n * d0, c + n * d1, z0, z1 ); else Bx( m, c + n * d0, c + n * d1, s0, s1, z0, z1 ); }
Vector3 Wp( bool ax, float c, int n, float s, float d, float z ) => ax ? new Vector3( s, c + n * d, z ) : new Vector3( c + n * d, s, z );
// Upholstery: box with softened top and vertical edges, smoothed.
void Soft( float x0, float x1, float y0, float y1, float z0, float z1, float r )
{
	Vector2[] Ring( float i ) { float a = x0 + i, b = x1 - i, c = y0 + i, d = y1 - i, k = r * .7f; return new Vector2[] { new( a + k, c ), new( b - k, c ), new( b, c + k ), new( b, d - k ), new( b - k, d ), new( a + k, d ), new( a, d - k ), new( a, c + k ) }; }
	var lv = new[] { (Ring( r * .3f ), z0), (Ring( 0 ), z0 + r * .5f), (Ring( 0 ), z1 - r), (Ring( r * .3f ), z1 - r * .3f), (Ring( r ), z1) };
	for ( int l = 0; l + 1 < lv.Length; l++ ) for ( int i = 0; i < 8; i++ ) { int j = (i + 1) % 8; var (a, za) = lv[l]; var (b, zb) = lv[l + 1]; Quad( PL, new Vector3( a[i], za ), new Vector3( a[j], za ), new Vector3( b[j], zb ), new Vector3( b[i], zb ) ); }
	Face( PL, lv[^1].Item1.Select( q => new Vector3( q, z1 ) ).ToArray() );
}

// ---- openings and walls
void Hole( string kind, bool ax, float c0, float c1, float s0, float s1, float z0, float z1, int units = 1, int hinge = 0, string leaf = "wooden_door_01c", string drape = null, float swing = 88, Color? paint = null ) => ops.Add( (kind, ax, c0, c1, s0, s1, z0, z1 + (kind is "D" or "F" or "O" or "S" ? .03f : 0), units, hinge, leaf, drape, swing, paint) );
// One wall surface with its openings cut out. n = direction the surface faces. tri = gable (left, right, base, rise).
void Skin( string bucket, string m, string mode, bool ax, float c, int n, float s0, float s1, float z0, float z1, (float a, float b, float z, float rise)? tri = null )
{
	var cut = ops.Where( o => o.ax == ax && c >= MathF.Min( o.c0, o.c1 ) - .03f && c <= MathF.Max( o.c0, o.c1 ) + .03f && o.s1 > s0 && o.s0 < s1 ).OrderBy( o => o.s0 ).ToArray();
	float Lo( float z ) => tri is { } t ? MathF.Max( s0, t.a + (t.b - t.a) / 2 * Math.Clamp( (z - t.z) / t.rise, 0, 1 ) ) : s0; float Hi( float z ) => tri is { } t ? MathF.Min( s1, t.b - (t.b - t.a) / 2 * Math.Clamp( (z - t.z) / t.rise, 0, 1 ) ) : s1;
	float Top( float s ) => tri is { } t ? MathF.Min( z1, t.z + t.rise * (1 - MathF.Abs( s - (t.a + t.b) / 2 ) / ((t.b - t.a) / 2)) ) : z1;
	const float H = .165f; bool lap = mode == "lap"; var zs = new List<float> { z0, z1 }; foreach ( var o in cut ) { zs.Add( o.z0 ); zs.Add( o.z1 ); }
	if ( lap ) for ( float z = z0 + H; z < z1 - .02f; z += H ) zs.Add( z );
	var zz = zs.Where( z => z >= z0 - .001f && z <= z1 + .001f ).OrderBy( z => z ).ToList(); for ( int i = zz.Count - 1; i > 0; i-- ) if ( zz[i] - zz[i - 1] < .002f ) zz.RemoveAt( i );
	bool fwd = ax == n < 0;
	void Put4( Vector3 a, Vector3 b, Vector3 d, Vector3 e, Vector2[] uv ) { var p = new List<Vector3> { a, b, d, e }; var u = uv?.ToList(); if ( (d - e).Length < .004f ) { p.RemoveAt( 3 ); u?.RemoveAt( 3 ); } if ( !fwd ) { p.Reverse(); u?.Reverse(); } Face( m, p.ToArray(), u?.ToArray() ); }
	if ( lap ) { var sh = styles[bucket]; styles[bucket + "~"] = (new Color( sh.tint.r * .5f, sh.tint.g * .5f, sh.tint.b * .52f ), false, 0, false); } if ( lap ) Skin( "lip", PL, "flat", ax, c - n * .008f, n, s0, s1, z0, z1, tri );
	In( bucket, () =>
	{
		for ( int i = 0; i + 1 < zz.Count; i++ )
		{
			float a = zz[i], b = zz[i + 1]; int row = (int)MathF.Floor( (a - z0 + .001f) / H ); float zc = z0 + row * H; bool butt = lap && a - zc < .003f; float Off( float z ) => lap ? .022f - .016f * Math.Clamp( (z - zc) / H, 0, 1 ) : 0; float jitter = (row * 7 % 11) * .37f, band = .14f + row * 5 % 7 * .045f;
			float la = Lo( a ), lb = Lo( b );
			void Piece( float ra, float rb )
			{
				if ( ra - la < .003f ) return;
				Vector2 Uv( float s, float z ) => new( (s + jitter) / 3.2512f, band + (zc + H - z) / 3.2512f );
				float low = butt && i > 0 ? a - .008f : a; Put4( Wp( ax, c, n, la, Off( a ), low ), Wp( ax, c, n, ra, Off( a ), low ), Wp( ax, c, n, rb, Off( b ), b ), Wp( ax, c, n, lb, Off( b ), b ), lap ? new[] { Uv( la, a ), Uv( ra, a ), Uv( rb, b ), Uv( lb, b ) } : null );
				if ( butt && i > 0 ) In( bucket + "~", () => Put4( Wp( ax, c, n, la, .029f, low ), Wp( ax, c, n, ra, .029f, low ), Wp( ax, c, n, ra, .027f, low + .011f ), Wp( ax, c, n, la, .027f, low + .011f ), null ) );
			}
			foreach ( var o in cut ) if ( o.z0 <= a + .003f && o.z1 >= b - .003f ) { Piece( MathF.Min( o.s0, Hi( a ) ), MathF.Min( o.s0, Hi( b ) ) ); la = MathF.Max( la, o.s1 ); lb = MathF.Max( lb, o.s1 ); }
			Piece( Hi( a ), Hi( b ) );
		}
		if ( mode == "batten" ) for ( float s = s0 + .2f; s < s1 - .05f; s += .4f )
		{
			float z = z0, end = Top( s ) - .02f; foreach ( var o in cut.Where( o => o.z1 > z0 && s > o.s0 - .12f && s < o.s1 + .12f ).OrderBy( o => o.z0 ) ) { if ( o.z0 - .05f > z + .05f ) Wb( WD, ax, c, n, s - .025f, s + .025f, 0, .02f, z, MathF.Min( end, o.z0 - .05f ) ); z = o.z1 + .12f; }
			if ( end > z + .05f ) Wb( WD, ax, c, n, s - .025f, s + .025f, 0, .02f, z, end );
		}
	} );
}
// Frames, sashes, glass, trim and leaves for every opening.
void Fit( bool brick, float inset = 0 )
{
	foreach ( var o in ops.Skip( fitFrom ).ToArray() )
	{
		if ( o.kind == "X" ) continue;
		float D = MathF.Abs( o.c1 - o.c0 ); int n = o.c1 > o.c0 ? 1 : -1; float a = o.s0, b = o.s1, z0 = o.z0, z1 = o.z1; bool ext = o.kind is "W" or "F" or "S" or "G" or "H";
		void B( string m, float s0, float s1, float d0, float d1, float y0, float y1 ) => Wb( m, o.ax, o.c0, n, s0, s1, d0, d1, y0, y1 );
		void Glass( float s0, float s1, float d, float y0, float y1 ) { int i = faces.Count; B( GL, s0, s1, d, d + .008f, y0, y1 ); for ( ; i < faces.Count; i++ ) faces[i] = (faces[i].m, faces[i].p, new Vector2[] { new( .3f, .3f ), new( .7f, .3f ), new( .7f, .7f ), new( .3f, .7f ) }); }
		void Sash( float s0, float s1, float d, float y0, float y1, float w = .045f, int grid = 0 )
		{
			In( trim, () => { B( WD, s0, s0 + w, d, d + .035f, y0, y1 ); B( WD, s1 - w, s1, d, d + .035f, y0, y1 ); B( WD, s0 + w, s1 - w, d, d + .035f, y0, y0 + w * 1.3f ); B( WD, s0 + w, s1 - w, d, d + .035f, y1 - w, y1 );
				for ( int g = 1; g < grid; g++ ) { float s = s0 + (s1 - s0) * g / grid; B( WD, s - .009f, s + .009f, d + .006f, d + .03f, y0 + w, y1 - w ); } if ( grid > 0 ) B( WD, s0 + w, s1 - w, d + .006f, d + .03f, (y0 + y1) / 2 - .009f, (y0 + y1) / 2 + .009f ); } );
			In( "glass", () => Glass( s0 + w, s1 - w, d + .014f, y0 + w, y1 - w ) );
		}
		In( trim, () =>
		{   // lining, then casing on each face
			B( WD, a, a + .02f, -.002f, D + .002f, z0, z1 ); B( WD, b - .02f, b, -.002f, D + .002f, z0, z1 ); B( WD, a, b, -.002f, D + .002f, z1 - .02f, z1 );
			if ( o.kind == "W" ) { B( WD, a, b, .02f, D + .045f, z0 - .005f, z0 + .02f ); B( WD, a - .1f, b + .1f, D, D + .045f, z0 - .02f, z0 + .02f ); B( WD, a - .07f, b + .07f, D, D + .015f, z0 - .1f, z0 - .02f ); }
			float foot = o.kind == "W" ? z0 : z0; float cw = .075f;
			if ( o.kind is not "G" and not "H" ) { B( WD, a - cw, a + .006f, D - .002f, D + .016f, foot, z1 + cw ); B( WD, b - .006f, b + cw, D - .002f, D + .016f, foot, z1 + cw ); B( WD, a, b, D - .002f, D + .016f, z1 - .006f, z1 + cw ); }
			if ( ext )
			{
				float w = brick ? .055f : .1f, pr = brick ? -.02f : -.036f; B( WD, a - w, a, pr, .02f, foot - (o.kind == "W" ? .0f : .1f), z1 + w ); B( WD, b, b + w, pr, .02f, foot - (o.kind == "W" ? .0f : .1f), z1 + w ); B( WD, a, b, pr, .02f, z1, z1 + w );
				if ( !brick ) B( WD, a - w - .03f, b + w + .03f, -.06f, 0, z1 + w, z1 + w + .03f );
			}
			else { B( WD, a - cw, a + .006f, -.016f, .002f, foot, z1 + cw ); B( WD, b - .006f, b + cw, -.016f, .002f, foot, z1 + cw ); B( WD, a, b, -.016f, .002f, z1 - .006f, z1 + cw ); }
		} );
		if ( o.kind == "W" )
		{
			if ( brick ) In( "kerb", () => B( CC, a - .08f, b + .08f, -.055f, .06f, z0 - .09f, z0 ) ); else In( trim, () => B( WD, a - .13f, b + .13f, -.075f, .04f, z0 - .05f, z0 ) );
			if ( brick ) In( "steel", () => B( CC, a - .12f, b + .12f, -.012f, .02f, z1 + .055f, z1 + .2f ) );
			float w = (b - a - .04f) / o.units, y0 = z0 + .02f, y1 = z1 - .02f, mid = (y0 + y1) / 2;
			for ( int u = 0; u < o.units; u++ )
			{
				float s0 = a + .02f + u * w, s1 = s0 + w; if ( u > 0 ) In( trim, () => B( WD, s0 - .03f, s0 + .03f, .03f, .13f, y0, y1 ) );
				if ( o.leaf == "fixed" || y1 - y0 < .8f ) Sash( s0, s1, .07f, y0, y1 ); else { Sash( s0, s1, .055f, mid - .02f, y1, .045f, o.leaf == "grid" ? 3 : 0 ); Sash( s0, s1, .092f, y0, mid + .025f, .045f, o.leaf == "grid" ? 3 : 0 ); }
			}
			if ( o.drape is string dr )
			{
				In( "black", () => B( PL, a - .28f, b + .28f, D + .085f, D + .105f, z1 + .13f, z1 + .15f ) );
				In( dr, () => { foreach ( var (l, r) in new[] { (a - .25f, a + (b - a) * .16f), (b - (b - a) * .16f, b + .25f) } ) { int k = Math.Max( 6, (int)((r - l) / .045f) ); for ( int i = 0; i < k; i++ ) { float Q( int j ) => D + .07f + (j % 2 == 0 ? 0 : .055f); float sa = l + (r - l) * i / k, sb = l + (r - l) * (i + 1) / k, lo = MathF.Min( z0 - .12f, z1 - 1.3f );
					var q = new[] { Wp( o.ax, o.c0, n, sa, Q( i ), lo ), Wp( o.ax, o.c0, n, sb, Q( i + 1 ), lo ), Wp( o.ax, o.c0, n, sb, Q( i + 1 ), z1 + .13f ), Wp( o.ax, o.c0, n, sa, Q( i ), z1 + .13f ) }; Face( PL, q ); Face( PL, q.Reverse().ToArray() ); } } } );
			}
		}
		if ( o.kind is "D" or "F" or "O" or "S" ) In( "natural", () => B( o.kind is "F" or "S" ? CC : OAK, a, b, 0, D, z0 - .05f, z0 ) );
		if ( o.kind is "D" or "F" )
		{   // leaf hung on its jamb, standing open into the c1 side unless swing is 0
			// (using it swings it shut); the handle rides on the leaf
			float hs = o.swing == 0 ? (o.hinge == 0 ? a + .025f : b - .025f) : o.hinge == 0 ? a - .035f : b + .035f, dir = o.hinge == 0 ? 1 : -1, wide = o.swing == 0 ? b - a - .05f : b - a + .01f; float d = o.swing == 0 ? D - .03f : D + .042f;
			Vector3 Along( float deg ) => Wp( o.ax, 0, n, dir * MathF.Cos( deg * MathF.PI / 180 ), MathF.Sin( deg * MathF.PI / 180 ), 0 ); float Turn( float deg ) { var q = Along( deg ); return MathF.Atan2( q.y, q.x ) * 180 / MathF.PI + 90; }
			var u = Along( o.swing ); var at = Wp( o.ax, o.c0, n, hs, d, z0 + .014f ); var g = P( o.leaf, at.x, at.y, at.z, mx is null ? Turn( o.swing ) : Turn( o.swing ) - 180, 1, true, o.kind == "F" ? o.paint : null ); g.WorldScale = new Vector3( 1, wide / 1.2f, (z1 - z0 - .045f) / 2.743f );
			foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; float rest = o.swing == 0 ? Turn( 95 ) - Turn( 0 ) : Turn( 0 ) - Turn( o.swing ); while ( rest > 180 ) rest -= 360; while ( rest < -180 ) rest += 360; var hinge = g.Components.Create<Sandbox.Mapping.Door>(); hinge.TargetAngle = mx is null ? rest : -rest; hinge.OpenAwayFromPlayer = false; hinge.AutoClose = false; doorCount++;
			var k = at + u * (wide - .08f) + Vector3.Up * .98f; var side = new Vector3( -u.y, u.x, 0 ); Cap( GALV, k - side * .075f, k + side * .075f, .02f, .02f ); foreach ( int q in new[] { -1, 1 } ) Cap( GALV, k + side * .072f * q, k + side * .072f * q - u * .11f, .018f, .022f );
			for ( int f = 0; f < faces.Count; f++ ) faces[f] = mx is null ? (faces[f].m, faces[f].p.Select( T ).ToArray(), faces[f].uv) : (faces[f].m, faces[f].p.Select( T ).Reverse().ToArray(), faces[f].uv.Reverse().ToArray()); var knob = Flush( "handle", g, false, 0, styles["handle"].tint ).GameObject; knob.WorldRotation = Rotation.Identity; knob.WorldScale = 1;
		}
		if ( o.kind == "S" ) { float m = (a + b) / 2; In( "steel", () => B( GALV, a, b, .03f, .15f, z0 - .02f, z0 + .004f ) ); Sash( a + .02f, m + .03f, .05f, z0 + .03f, z1 - .02f, .06f ); Sash( a + .1f, m + .1f, .1f, z0 + .03f, z1 - .02f, .06f ); }
		if ( o.kind == "G" )
		{   // closed sectional door: five panels with raised fields, the top one glazed
			float h = (z1 - z0 - .02f) / 4; int cols = Math.Max( 2, (int)MathF.Round( (b - a) / 1.2f ) ); float w = (b - a - .04f) / cols;
			for ( int r = 0; r < 4; r++ ) { float y = z0 + r * h; In( trim, () => B( WD, a + .02f, b - .02f, .1f, .14f, y + .004f, y + h - .004f ) );
				for ( int c = 0; c < cols; c++ ) { float s = a + .02f + c * w; if ( r < 3 ) In( trim, () => { B( WD, s + .09f, s + w - .09f, .088f, .1f, y + .08f, y + h - .08f ); B( WD, s + .13f, s + w - .13f, .08f, .088f, y + .12f, y + h - .12f ); } ); else { In( trim, () => { B( WD, s + .09f, s + w - .09f, .082f, .1f, y + .07f, y + .1f ); B( WD, s + .09f, s + w - .09f, .082f, .1f, y + h - .1f, y + h - .07f ); B( WD, s + .09f, s + .12f, .082f, .1f, y + .1f, y + h - .1f ); B( WD, s + w - .12f, s + w - .09f, .082f, .1f, y + .1f, y + h - .1f ); } ); In( "black", () => B( GL, s + .12f, s + w - .12f, .09f, .1f, y + .1f, y + h - .1f ) ); } } }
			In( "black", () => { B( PL, a + .02f, b - .02f, .1f, .15f, z0 - .01f, z0 + .006f ); B( PL, (a + b) / 2 - .09f, (a + b) / 2 + .09f, .05f, .08f, z0 + h * .5f, z0 + h * .5f + .02f ); } );
		}
		if ( o.kind == "H" )
		{   // raised door parked on its ceiling tracks
			float y = z1 + .16f, len = z1 - z0; In( trim, () => { for ( int r = 0; r < 4; r++ ) B( WD, a + .02f, b - .02f, D + .35f + r * len / 4, D + .34f + (r + 1) * len / 4, y, y + .04f ); } );
			In( "steel", () => { foreach ( float s in new[] { a - .03f, b + .03f } ) { B( GALV, s - .025f, s + .025f, D + .03f, D + .07f, z0, z1 ); B( GALV, s - .025f, s + .025f, D + .3f, D + .5f + len, y + .04f, y + .08f ); Cap( GALV, Wp( o.ax, o.c0, n, s, D + .05f, z1 ), Wp( o.ax, o.c0, n, s, D + .32f, y + .06f ), .05f, .04f ); } } );
		}
	}
	fitFrom = ops.Count;
}
// Inside faces of one room: walls with openings, skirting, floor and ceiling.
void Room( float x0, float y0, float x1, float y1, float z, float h, string wall, string floor, string ceil = "ceiling" )
{
	string wm = wall == "tile" ? TL : wall == "bare" ? BRICK_B : PL, wk = wall == "tile" ? "natural" : wall;
	foreach ( var (ax, c, n, s0, s1) in new[] { (true, y0, 1, x0, x1), (true, y1, -1, x0, x1), (false, x0, 1, y0, y1), (false, x1, -1, y0, y1) } )
	{
		Skin( wk, wm, "flat", ax, c, n, s0, s1, z, z + h ); float s = s0;
		void Skirt( float e ) { if ( e - s > .1f && floor != "conc" && wall is not "tile" and not "bare" ) In( "white", () => { Wb( WD, ax, c, n, s, e, 0, .013f, z, z + .1f ); } ); }
		foreach ( var o in ops.Where( o => o.ax == ax && c >= MathF.Min( o.c0, o.c1 ) - .03f && c <= MathF.Max( o.c0, o.c1 ) + .03f && o.z0 < z + .1f && o.z1 > z + .2f && o.s1 > s0 && o.s0 < s1 ).OrderBy( o => o.s0 ) ) { Skirt( o.s0 - .075f ); s = o.s1 + (o.kind == "X" ? 0 : .075f); }
		Skirt( s1 );
	}
	if ( floor != null ) In( floor is "carpet" or "carpetB" ? floor : "natural", () => Quad( floor == "tile" ? TL : floor == "conc" ? CC : floor == "oak" ? OAK : PL, new( x0, y0, z ), new( x1, y0, z ), new( x1, y1, z ), new( x0, y1, z ) ) );
	if ( ceil != null ) In( ceil, () => Quad( PL, new( x0, y1, z + h ), new( x1, y1, z + h ), new( x1, y0, z + h ), new( x0, y0, z + h ) ) );
}
void Bulb( float x, float y, float z, float metres = 5.5f, float power = 1.1f ) { In( "lamp", () => { Vector2[] C( float q ) => Enumerable.Range( 0, 16 ).Select( i => new Vector2( MathF.Cos( i * .3927f ), MathF.Sin( i * .3927f ) ) * q ).ToArray(); var a = new Vector3( x, y, z ); Extrude( WD, C( .19f ), a - Vector3.Up * .03f, a, Vector3.Forward ); Extrude( LIT, C( .165f ), a - Vector3.Up * .075f, a - Vector3.Up * .03f, Vector3.Forward ); Face( LIT, C( .165f ).Select( q => new Vector3( x + q.x, y + q.y, z - .075f ) ).Reverse().ToArray() ); Face( WD, C( .19f ).Select( q => new Vector3( x + q.x, y + q.y, z - .03f ) ).Reverse().ToArray() ); } ); Light( x, y, z - .35f, metres, power ); }

// ---- roofs
void Slope( string bucket, string m, float px, float py, float ux, float uy, float z0, float pitch, params float[] xy )
{
	var up = new Vector2( ux, uy ); float k = MathF.Sqrt( 1 + pitch * pitch ), r = repeat.GetValueOrDefault( m, 3.25f ); var pts = Enumerable.Range( 0, xy.Length / 2 ).Select( i => new Vector2( xy[i * 2], xy[i * 2 + 1] ) ).ToArray();
	float area = 0; for ( int i = 0; i < pts.Length; i++ ) { var a = pts[i]; var b = pts[(i + 1) % pts.Length]; area += a.x * b.y - b.x * a.y; } if ( area < 0 ) Array.Reverse( pts );
	float Dist( Vector2 q ) => (q.x - px) * ux + (q.y - py) * uy; var top = pts.Select( q => new Vector3( q.x, q.y, z0 + pitch * Dist( q ) ) ).ToArray();
	In( bucket, () => Face( m, top, pts.Select( q => new Vector2( (q.x * uy - q.y * ux) / r, -Dist( q ) * k / r ) ).ToArray() ) );
	In( trim, () => Face( PL, top.Select( q => q - Vector3.Up * .17f ).Reverse().ToArray() ) );
}
// Fascia, soffit and gutter along one eave. c = wall plane, n = outward.
void Eave( bool ax, float c, int n, float s0, float s1, float ov, float ze, float soff0 = 99, float soff1 = 99, params float[] spouts )
{
	if ( soff0 == 99 ) soff0 = s0; if ( soff1 == 99 ) soff1 = s1; float ground = .1f;
	In( trim, () => { Wb( WD, ax, c, n, s0, s1, ov - .025f, ov, ze - .19f, ze - .004f ); Wb( PL, ax, c, n, soff0, soff1, 0, ov - .02f, ze - .19f, ze - .175f ); } );
	In( trim, () =>
	{
		var a = Wp( ax, c, n, s0, ov, ze - .125f ); var b = Wp( ax, c, n, s1, ov, ze - .125f ); var f = (b - a).Normal; var outward = Wp( ax, 0, n, 0, 1, 0 ); if ( Vector3.Dot( Vector3.Cross( f, Vector3.Up ), outward ) < 0 ) (a, b) = (b, a);
		Extrude( PL, new Vector2[] { new( 0, 0 ), new( .085f, 0 ), new( .1f, .05f ), new( .12f, .1f ), new( .111f, .1f ), new( .091f, .05f ), new( .078f, .009f ), new( .008f, .009f ), new( .008f, .1f ), new( 0, .1f ) }, a, b, Vector3.Up );
		foreach ( float s in new[] { s0, s1 } ) Wb( PL, ax, c, n, s - .004f, s + .004f, ov, ov + .1f, ze - .125f, ze - .03f );
		foreach ( float s in spouts ) { var t = Wp( ax, c, n, s, ov + .05f, ze - .12f ); var w = Wp( ax, c, n, s, .07f, ze - .42f ); Cap( PL, t, w, .07f, .06f ); var g = w.WithZ( ground + .16f ); Cap( PL, w + Vector3.Up * .03f, g, .07f, .06f ); Cap( PL, g, g + outward * .32f - Vector3.Up * .1f, .07f, .06f ); foreach ( float z in new[] { ground + .6f, (w.z + ground) / 2 + .2f, w.z - .25f } ) Wb( PL, ax, c, n, s - .06f, s + .06f, 0, .11f, z, z + .025f ); }
	} );
}
void Rake( Vector3 a, Vector3 b ) => In( trim, () => Cap( PL, a - Vector3.Up * .1f, b - Vector3.Up * .1f, .03f, .2f ) );
void Ridge( string bucket, Vector3 a, Vector3 b, float pitch ) => In( bucket, () => { float w = .14f, d = w * pitch; Extrude( ROOF, new Vector2[] { new( -w, -d ), new( 0, -.02f ), new( w, -d ), new( w, -d + .025f ), new( 0, .025f ), new( -w, -d + .025f ) }, a, b, Vector3.Up ); } );
void Corner( float x, float y, int nx, int ny, float z0, float z1 ) => In( trim, () => { Bx( WD, x + nx * .034f, x - nx * .09f, y + ny * .034f, y, z0, z1 ); Bx( WD, x + nx * .034f, x, y, y - ny * .09f, z0, z1 ); } );
void Chimney( string m, float x0, float x1, float y0, float y1, float z0, float z1 )
{
	In( "natural", () => { Bx( m, x0, x1, y0, y1, z0, z1 ); Bx( m, x0 - .05f, x1 + .05f, y0 - .05f, y1 + .05f, z1, z1 + .09f ); Bx( m, x0 - .09f, x1 + .09f, y0 - .09f, y1 + .09f, z1 + .09f, z1 + .18f ); Bx( CC, x0 - .06f, x1 + .06f, y0 - .06f, y1 + .06f, z1 + .18f, z1 + .24f ); } );
	In( "red", () => { foreach ( float t in new[] { .3f, .7f } ) { float x = x0 + (x1 - x0) * (x1 - x0 > y1 - y0 ? t : .5f), y = y0 + (y1 - y0) * (x1 - x0 > y1 - y0 ? .5f : t); Extrude( CC, Enumerable.Range( 0, 10 ).Select( i => new Vector2( MathF.Cos( i * .6283f ), MathF.Sin( i * .6283f ) ) * .11f ).ToArray(), new( x, y, z1 + .2f ), new( x, y, z1 + .6f ), Vector3.Forward ); Bx( PL, x - .09f, x + .09f, y - .09f, y + .09f, z1 + .5f, z1 + .58f ); } } );
}

// ---- fitted joinery and furniture
void Doors( string k, bool ax, float c, int n, float s0, float s1, float d, float z0, float z1, bool drawer = false )
{
	int q = Math.Max( 1, (int)MathF.Round( (s1 - s0) / .48f ) ); float w = (s1 - s0) / q;
	for ( int i = 0; i < q; i++ )
	{
		float a = s0 + i * w + .004f, b = a + w - .008f; var parts = drawer ? new[] { (z0, z1 - .17f), (z1 - .165f, z1) } : new[] { (z0, z1) };
		foreach ( var (y0, y1) in parts ) { In( k, () => { Wb( WD, ax, c, n, a, b, d, d + .012f, y0, y1 ); if ( y1 - y0 > .25f ) { Wb( WD, ax, c, n, a, a + .06f, d + .012f, d + .02f, y0, y1 ); Wb( WD, ax, c, n, b - .06f, b, d + .012f, d + .02f, y0, y1 ); Wb( WD, ax, c, n, a + .06f, b - .06f, d + .012f, d + .02f, y0, y0 + .06f ); Wb( WD, ax, c, n, a + .06f, b - .06f, d + .012f, d + .02f, y1 - .06f, y1 ); } } );
			In( "steel", () => { if ( y1 - y0 < .25f ) Wb( GALV, ax, c, n, (a + b) / 2 - .06f, (a + b) / 2 + .06f, d + .035f, d + .045f, (y0 + y1) / 2 - .006f, (y0 + y1) / 2 + .006f ); else { float s = i % 2 == 0 ? b - .035f : a + .025f, y = z0 > 1.2f + 0 && !drawer ? y0 + .06f : y1 - .2f; Wb( GALV, ax, c, n, s, s + .01f, d + .035f, d + .045f, y, y + .13f ); } } ); }
	}
}
void Units( string k, string top, bool ax, float c, int n, float s0, float s1, float z, float sink = -99 )
{
	In( k, () => { Wb( WD, ax, c, n, s0, s1, 0, .57f, z + .1f, z + .86f ); } ); In( "black", () => Wb( PL, ax, c, n, s0, s1, 0, .51f, z, z + .1f ) ); Doors( k, ax, c, n, s0, s1, .57f, z + .11f, z + .85f, true );
	In( top, () => { if ( sink < -90 ) Wb( SLAB, ax, c, n, s0, s1, 0, .63f, z + .86f, z + .9f ); else { Wb( SLAB, ax, c, n, s0, sink - .28f, 0, .63f, z + .86f, z + .9f ); Wb( SLAB, ax, c, n, sink + .28f, s1, 0, .63f, z + .86f, z + .9f ); Wb( SLAB, ax, c, n, sink - .28f, sink + .28f, 0, .13f, z + .86f, z + .9f ); Wb( SLAB, ax, c, n, sink - .28f, sink + .28f, .53f, .63f, z + .86f, z + .9f ); } } );
	if ( sink > -90 ) In( "steel", () =>
	{
		Wb( GALV, ax, c, n, sink - .27f, sink + .27f, .14f, .52f, z + .861f, z + .866f ); foreach ( var (a, b, e, f) in new[] { (-.29f, .29f, .115f, .14f), (-.29f, .29f, .52f, .545f), (-.29f, -.265f, .14f, .52f), (.265f, .29f, .14f, .52f) } ) Wb( GALV, ax, c, n, sink + a, sink + b, e, f, z + .862f, z + .908f );
		var p = Wp( ax, c, n, sink, .07f, z + .9f ); var o = Wp( ax, 0, n, 0, 1, 0 ); Cap( GALV, p, p + Vector3.Up * .24f, .028f, .028f ); Cap( GALV, p + Vector3.Up * .24f, p + Vector3.Up * .29f + o * .08f, .024f, .024f ); Cap( GALV, p + Vector3.Up * .29f + o * .07f, p + Vector3.Up * .27f + o * .2f, .024f, .024f ); Cap( GALV, p + Vector3.Up * .28f + o * .195f, p + Vector3.Up * .22f + o * .2f, .024f, .024f );
	} );
}
void Uppers( string k, bool ax, float c, int n, float s0, float s1, float z ) { In( k, () => { Wb( WD, ax, c, n, s0, s1, 0, .31f, z + 1.42f, z + 2.14f ); Wb( WD, ax, c, n, s0 - .02f, s1 + .02f, 0, .35f, z + 2.14f, z + 2.19f ); } ); Doors( k, ax, c, n, s0, s1, .31f, z + 1.43f, z + 2.13f ); }
void Splash( bool ax, float c, int n, float s0, float s1, float z, float h = .5f ) => In( "natural", () => Wb( TL, ax, c, n, s0, s1, 0, .009f, z + .9f, z + .9f + h ) );
void Bed( bool ax, float c, int n, float s, float w, float z, string cover )
{   // headboard against the wall plane c
	float a = s - w / 2, b = s + w / 2; void Sf( float s0, float s1, float d0, float d1, float z0, float z1, float r ) { if ( ax ) Soft( s0, s1, MathF.Min( c + n * d0, c + n * d1 ), MathF.Max( c + n * d0, c + n * d1 ), z0, z1, r ); else Soft( MathF.Min( c + n * d0, c + n * d1 ), MathF.Max( c + n * d0, c + n * d1 ), s0, s1, z0, z1, r ); }
	In( "natural", () => { Wb( DARKWD, ax, c, n, a - .04f, b + .04f, .02f, .07f, z, z + 1.05f ); Wb( DARKWD, ax, c, n, a - .06f, b + .06f, .015f, .085f, z + 1.05f, z + 1.09f ); Wb( DARKWD, ax, c, n, a - .02f, b + .02f, .07f, 2.1f, z + .16f, z + .32f ); Wb( DARKWD, ax, c, n, a - .04f, b + .04f, 2.08f, 2.13f, z, z + .5f ); } );
	In( "softW", () => { Sf( a, b, .08f, 2.07f, z + .3f, z + .54f, .06f ); int q = w > 1.2f ? 2 : 1; for ( int i = 0; i < q; i++ ) { float m = a + (i + .5f) * w / q; Sf( m - .31f, m + .31f, .12f, .52f, z + .53f, z + .68f, .07f ); } } );
	In( cover, () => { Sf( a - .035f, b + .035f, .72f, 2.1f, z + .28f, z + .6f, .07f ); Sf( a - .04f, b + .04f, .62f, .86f, z + .5f, z + .625f, .05f ); } );
}
void Stand( bool ax, float c, int n, float s, float z, bool lamp = true ) { In( "natural", () => { Wb( DARKWD, ax, c, n, s - .22f, s + .22f, .02f, .4f, z + .1f, z + .52f ); Wb( DARKWD, ax, c, n, s - .24f, s + .24f, .01f, .43f, z + .52f, z + .55f ); foreach ( float q in new[] { -.2f, .17f } ) foreach ( float d in new[] { .04f, .35f } ) Wb( DARKWD, ax, c, n, s + q, s + q + .03f, d, d + .03f, z, z + .1f ); Wb( DARKWD, ax, c, n, s - .19f, s + .19f, .4f, .415f, z + .33f, z + .5f ); Wb( DARKWD, ax, c, n, s - .19f, s + .19f, .4f, .415f, z + .13f, z + .3f ); } ); if ( lamp ) { var p = Wp( ax, c, n, s, .2f, z + .552f ); P( DLAMP, p.x, p.y, p.z, 40, .9f, false ); } }
void Tub( float x, float y, float turn, float z )
{   // enamelled bath in a panelled surround, 1.9 x 0.9 m
	bool ax = MathF.Abs( MathF.Cos( turn * .01745f ) ) > .5f; float a = ax ? .97f : .45f, b = ax ? .45f : .97f, h = z + .56f; In( "white", () =>
	{
		foreach ( var (x0, x1, y0, y1) in new[] { (x - a, x + a, y - b, y - b + .02f), (x - a, x + a, y + b - .02f, y + b), (x - a, x - a + .02f, y - b, y + b), (x + a - .02f, x + a, y - b, y + b) } ) Bx( WD, x0, x1, y0, y1, z, h - .04f ); float r = .07f, d = .09f; foreach ( var (x0, x1, y0, y1) in new[] { (x - a - .01f, x + a + .01f, y - b - .01f, y - b + r), (x - a - .01f, x + a + .01f, y + b - r, y + b + .01f), (x - a - .01f, x - a + r, y - b + r, y + b - r), (x + a - r, x + a + .01f, y - b + r, y + b - r) } ) Bx( WD, x0, x1, y0, y1, h - .04f, h );
		int i = faces.Count; Vector3 T0( int k ) => new( x + (k is 0 or 3 ? -1 : 1) * (a - r), y + (k < 2 ? -1 : 1) * (b - r), h - .005f ); Vector3 B0( int k ) => new( x + (k is 0 or 3 ? -1 : 1) * (a - r - d), y + (k < 2 ? -1 : 1) * (b - r - d), z + .15f ); for ( int k = 0; k < 4; k++ ) { int j = (k + 1) % 4; Quad( WD, T0( j ), T0( k ), B0( k ), B0( j ) ); } Quad( WD, B0( 0 ), B0( 1 ), B0( 2 ), B0( 3 ) ); WUv( i );
	} );
	In( "steel", () => { float q = ax ? 1 : 0; var e = new Vector3( x - (ax ? a - .06f : 0), y - (ax ? 0 : b - .06f), h ); var o = new Vector3( q, 1 - q, 0 ); var w = new Vector3( 1 - q, q, 0 ); Cap( GALV, e, e + Vector3.Up * .12f, .035f, .035f ); Cap( GALV, e + Vector3.Up * .11f, e + Vector3.Up * .09f + o * .16f, .03f, .03f ); foreach ( int k in new[] { -1, 1 } ) { Cap( GALV, e + w * .12f * k, e + w * .12f * k + Vector3.Up * .07f, .03f, .03f ); Cap( GALV, e + w * (.12f * k - .035f) + Vector3.Up * .07f, e + w * (.12f * k + .035f) + Vector3.Up * .07f, .02f, .02f ); } } );
}
void Bathroom( float bx, float by, float bturn, float wx, float wy, float wturn, float sx, float sy, float sturn, float z )
{
	Tub( bx, by, bturn, z ); P( WC, wx, wy, z, wturn ); P( SINK, sx, sy, z, sturn, .92f ); float t = sturn * MathF.PI / 180; var u = new Vector3( MathF.Cos( t ), MathF.Sin( t ), 0 ); bool ax = MathF.Abs( u.x ) < .5f; int n = (ax ? u.y : u.x) > 0 ? 1 : -1; float c = ax ? sy : sx, s = ax ? sx : sy;
	In( "natural", () => { foreach ( var (a, b, e, f) in new[] { (-.29f, -.25f, 1.25f, 2f), (.25f, .29f, 1.25f, 2f), (-.25f, .25f, 1.25f, 1.29f), (-.25f, .25f, 1.96f, 2f) } ) Wb( DARKWD, ax, c, n, s + a, s + b, .004f, .03f, z + e, z + f ); } ); In( "steel", () => Wb( GL, ax, c, n, s - .25f, s + .25f, .006f, .014f, z + 1.29f, z + 1.96f ) );
	Light( (bx + sx) / 2, (by + sy) / 2, z + 2.1f, 1.5f, .3f );
}
void Steps( float x0, float x1, float y, float top, float ground, int n = -1 ) { int q = (int)MathF.Ceiling( (top - ground) / .175f ); float r = (top - ground) / q; In( "walk", () => { for ( int i = 1; i < q; i++ ) Bx( SLAB, x0, x1, y + n * (q - i) * .3f, y, ground - .1f, ground + i * r ); } ); }
void Meter( float x, float y, float turn, float z ) { P( "electricalmeter", x, y, z + 1.45f, turn, 1.2f ); P( "consumerunit", x, y, z + .95f, turn, 1.1f ); float t = turn * MathF.PI / 180; var o = new Vector3( MathF.Cos( t ), MathF.Sin( t ), 0 ) * .05f; In( "steel", () => { Cap( GALV, new Vector3( x, y, .1f ) + o, new Vector3( x, y, z + .8f ) + o, .05f, .05f ); Cap( GALV, new Vector3( x, y, z + 1.6f ) + o, new Vector3( x, y, z + 2.35f ) + o, .04f, .04f ); } ); }
void Condenser( float x, float y, float turn ) { In( "kerb", () => Bx( CC, x - .55f, x + .55f, y - .4f, y + .4f, .05f, .2f ) ); P( "aircon", x, y, .2f, turn, 1.2f ); }
void Porch( float x, float y, float turn, float z ) { P( "sconce_wall_light", x, y, z + 1.95f, turn, .62f, false ); float t = turn * MathF.PI / 180; Light( x + MathF.Cos( t ) * .4f, y + MathF.Sin( t ) * .4f, z + 1.9f, 3.2f, .7f ); }
void Fence( float x0, float y0, float x1, float y1, float h, string bucket, float z = .1f )
{   // posts, rails and dog-eared boards; the picket form (h < 1.2) leaves gaps
	var a = new Vector3( x0, y0, z ); var d = new Vector3( x1 - x0, y1 - y0, 0 ); float len = d.Length; d /= len; var side = new Vector3( -d.y, d.x, 0 ); bool low = h < 1.2f; int bays = Math.Max( 1, (int)MathF.Round( len / 2.4f ) ); float bay = len / bays, pitch = low ? .15f : .146f; string m = low ? PK : FW;
	In( bucket, () =>
	{
		void Slab( float s0, float s1, float o0, float o1, float zz0, float zz1 ) { int i = faces.Count; var v = new[] { a + d * s0 + side * o0, a + d * s1 + side * o0, a + d * s1 + side * o1, a + d * s0 + side * o1 }; Vector3 U1( int k, float q ) => v[k] + Vector3.Up * q; for ( int k = 0; k < 4; k++ ) { int j = (k + 1) % 4; Quad( m, U1( k, zz0 ), U1( j, zz0 ), U1( j, zz1 ), U1( k, zz1 ) ); } Quad( m, U1( 0, zz1 ), U1( 1, zz1 ), U1( 2, zz1 ), U1( 3, zz1 ) ); WUv( i ); }
		for ( int i = 0; i <= bays; i++ ) { Slab( i * bay - .05f, i * bay + .05f, -.05f, .05f, -.2f, h + .06f ); Slab( i * bay - .065f, i * bay + .065f, -.065f, .065f, h + .06f, h + .09f ); }
		foreach ( float r in low ? new[] { .2f, h - .22f } : new[] { .25f, h * .52f, h - .3f } ) Slab( 0, len, .02f, .06f, r, r + .085f );
		for ( float s = .06f; s + .09f < len; s += pitch )
		{
			float w = low ? .085f : .138f, t = h + R( -.012f, .012f ), b = R( .04f, .06f ); int i = faces.Count; float o0 = -.002f, o1 = .02f; Vector3 V( float q, float o, float zq ) => a + d * (s + q) + side * o + Vector3.Up * zq;
			var f = low ? new[] { V( 0, o0, b ), V( w, o0, b ), V( w, o0, t - .05f ), V( w / 2, o0, t ), V( 0, o0, t - .05f ) } : new[] { V( 0, o0, b ), V( w, o0, b ), V( w, o0, t - .03f ), V( w - .03f, o0, t ), V( .03f, o0, t ), V( 0, o0, t - .03f ) };
			var k = f.Select( q => q + side * (o1 - o0) ).Reverse().ToArray(); float ub = R( 0, 1 ), vb = R( .13f, .4f ); Vector2[] Uv( Vector3[] ps ) => ps.Select( q => new Vector2( ub + q.z / 3.25f, vb + Vector3.Dot( q - a - d * s, d ) / 3.25f ) ).ToArray(); Face( m, f, Uv( f ) ); Face( m, k, Uv( k ) );
			for ( int e = 1; e < f.Length; e++ ) { var p = f[e]; var q = f[(e + 1) % f.Length]; var g = new[] { q, p, p + side * (o1 - o0), q + side * (o1 - o0) }; Face( m, g, Uv( g ) ); }
		}
	} );
}
void Mailbox( float x, float y, float turn )
{
	float t = turn * MathF.PI / 180; var f = new Vector3( MathF.Cos( t ), MathF.Sin( t ), 0 ); var o = new Vector3( x, y, 0 ); In( "fence", () => { Bx( FW, x - .05f, x + .05f, y - .05f, y + .05f, 0, 1.08f ); Cap( PL, o + Vector3.Up * 1.06f - f * .2f, o + Vector3.Up * 1.06f + f * .28f, .1f, .05f ); } );
	var prof = new List<Vector2> { new( -.09f, 0 ), new( .09f, 0 ) }; for ( int i = 0; i <= 8; i++ ) { float a = i / 8f * MathF.PI; prof.Add( new( .09f * MathF.Cos( a ), .13f + .09f * MathF.Sin( a ) ) ); }
	var p0 = o + Vector3.Up * 1.09f - f * .2f; var p1 = p0 + f * .5f; var r = Vector3.Cross( f, Vector3.Up ); In( "mail", () => { Extrude( PL, prof.ToArray(), p0, p1, Vector3.Up ); Face( PL, prof.Select( q => p1 + r * q.x + Vector3.Up * q.y ).Reverse().ToArray() ); Face( PL, prof.Select( q => p0 + r * q.x + Vector3.Up * q.y ).ToArray() ); } );
	In( "red", () => Cap( PL, p0 + r * .1f + Vector3.Up * .1f + f * .3f, p0 + r * .1f + Vector3.Up * .3f + f * .3f, .012f, .05f ) );
}
void Bed2D( float x0, float x1, float y0, float y1 ) => In( "mulch", () => { Bx( DIRT, x0, x1, y0, y1, .05f, .17f ); } );
void Shrub( float x, float y, float s = 1 ) { if ( rnd.Next( 3 ) > 0 ) P( "beech_hedge_40x32", x, y, .12f, R( 0, 360 ), s * R( .6f, .85f ), false ); else P( "weed_tree_small", x, y, .12f, R( 0, 360 ), s * R( .4f, .55f ), false ); }
void Flowers( float x, float y ) => P( new[] { "summer_flowers_01", "summer_flowers_02", "summer_flowers_03" }[rnd.Next( 3 )], x, y, .16f, R( 0, 360 ), R( .7f, 1f ), false );

const float FF = .45f, LAWN = .12f;


// ---- extra pieces for this street
Style( "ochre", .74f, .62f, .42f ); Style( "stucco", 1, .95f, .86f ); Style( "bronze", .17f, .15f, .14f ); Style( "mustard", .74f, .6f, .36f ); Style( "forest", .24f, .36f, .28f ); Style( "cedar", .8f, .52f, .34f ); Style( "slate", .5f, .56f, .6f );
Style( "roofD", .7f, .75f, .72f ); Style( "roofE", 1f, .62f, .46f ); Style( "pool", .42f, .85f, .95f ); Style( "water", .55f, .9f, 1, false, 0, false ); Style( "stone", .86f, .82f, .74f ); Style( "wSand", .95f, .88f, .76f ); Style( "cabW", .97f, .97f, .95f ); Style( "marble", 1, 1, 1 );
const string PG = "models/sbox/playground/", MON = OFF + "computer_monitor_01/computer_monitor_01.vmdl", KEYB = OFF + "computer_keyboard/computer_keyboard.vmdl", BENCH = "models/sbox/park/timber_park_bench/timber_park_bench.vmdl", PBIN = "models/sbox/park/park_bin/park_bin.vmdl";
await Models( string.Join( " ", PG + "roundabout/roundabout.vmdl", PG + "sandpit/sandpit.vmdl", PG + "seesaw_plank/seesaw_plank.vmdl", PG + "seesaw_support/seesaw_support.vmdl", PG + "spring_rider/spring_rider.vmdl", MON, KEYB, BENCH, PBIN, "vista_van" ) );
// The lamp budget is small, so fittings are drawn everywhere and a few real lamps are placed by hand; they carry no shadows and light neighbouring rooms too.
void Glow( float x, float y, float z, float metres, float power = 1.3f ) => Lamp( T( new Vector3( x, y, z ) ), metres, new Color( 1f, .88f, .72f ) * power, home );
void Sheet( string k, string m, bool up, float z, float X0, float X1, float Y0, float Y1, float hx0, float hx1, float hy0, float hy1 ) => In( k, () => { foreach ( var (a, b, c, d) in new[] { (X0, hx0, Y0, Y1), (hx1, X1, Y0, Y1), (hx0, hx1, Y0, hy0), (hx0, hx1, hy1, Y1) } ) if ( b - a > .01f && d - c > .01f ) { if ( up ) Quad( m, new( a, c, z ), new( b, c, z ), new( b, d, z ), new( a, d, z ) ); else Quad( m, new( a, d, z ), new( b, d, z ), new( b, c, z ), new( a, c, z ) ); } } );
// Straight closed-riser stair climbing +y. open: side with the balustrade (-1 = x0, +1 = x1); the other side is a wall with a handrail.
void Stair( float x0, float x1, float ys, float f, float f2, float fc, int n, float go, int open, string wall = "wWhite" )
{
	float rise = (f2 - f) / n, xr = open > 0 ? x1 - .04f : x0 + .04f, xw = open > 0 ? x0 + .05f : x1 - .05f, h0 = f + rise + .9f;
	In( wall, () => { for ( int i = 0; i < n - 1; i++ ) Bx( PL, x0 + .001f, x1 - .001f, ys + i * go, ys + (i + 1) * go, f, f + (i + 1) * rise - .03f ); } );
	In( "natural", () => { for ( int i = 0; i < n - 1; i++ ) Bx( OAK, open < 0 ? x0 - .025f : x0, open > 0 ? x1 + .025f : x1, ys - .025f + i * go, ys + (i + 1) * go, f + (i + 1) * rise - .03f, f + (i + 1) * rise ); } );
	float top = fc - .1f - h0; In( "white", () => { Bx( WD, xr - .045f, xr + .045f, ys - .065f, ys + .025f, f, f + 1.1f ); Bx( WD, xr - .06f, xr + .06f, ys - .08f, ys + .04f, f + 1.1f, f + 1.135f ); for ( int i = 0; i < n - 1; i++ ) foreach ( float q in new[] { .065f, .19f } ) { float y = ys + i * go + q, hand = h0 + (y - ys) / go * rise; if ( hand < h0 + top ) Bx( WD, xr - .015f, xr + .015f, y - .015f, y + .015f, f + (i + 1) * rise, hand ); } } );
	In( "natural", () => { Cap( DARKWD, new( xr, ys, h0 ), new( xr, ys + top / rise * go, h0 + top ), .06f, .05f ); float l = (n - 2) * go; Cap( DARKWD, new( xw, ys + .1f, h0 + .05f ), new( xw, ys + .1f + l, h0 + .05f + l / go * rise ), .045f, .05f ); } );
}
// Trim and guard rails round the stair opening in the floor above.
void Well( float x0, float x1, float v0, float v1, float fc, float f2, int open, string wall = "wWhite" )
{
	float xo = open > 0 ? x1 : x0, xc = open > 0 ? x1 - .04f : x0 + .04f, xw = open > 0 ? x0 + .002f : x1 - .002f; In( "white", () =>
	{
		Bx( WD, open > 0 ? xo - .02f : xo, open > 0 ? xo : xo + .02f, v0, v1, fc - .02f, f2 + .015f ); Bx( WD, x0, x1, v0, v0 + .02f, fc - .02f, f2 + .015f ); Bx( WD, x0, x1, v1 - .02f, v1, fc - .02f, f2 + .015f );
		foreach ( float y in new[] { v0 + .03f, v1 - .03f } ) { Bx( WD, xc - .045f, xc + .045f, y - .045f, y + .045f, f2, f2 + 1 ); Bx( WD, xc - .06f, xc + .06f, y - .06f, y + .06f, f2 + 1, f2 + 1.035f ); }
		for ( float y = v0 + .13f; y < v1 - .08f; y += .12f ) Bx( WD, xc - .015f, xc + .015f, y - .015f, y + .015f, f2, f2 + .92f ); for ( float x = x0 + .1f; x < x1 - .06f; x += .12f ) Bx( WD, x - .015f, x + .015f, v0 + .015f, v0 + .045f, f2, f2 + .92f );
	} );
	In( "natural", () => { Cap( DARKWD, new( xc, v0, f2 + .94f ), new( xc, v1, f2 + .94f ), .06f, .05f ); Cap( DARKWD, new( x0, v0 + .03f, f2 + .94f ), new( x1, v0 + .03f, f2 + .94f ), .06f, .05f ); } );
	In( wall, () => { var a = new Vector3( xw, v1, fc - .01f ); var b = new Vector3( xw, v0, fc - .01f ); var up = Vector3.Up * (f2 - fc + .02f); if ( open > 0 ) Quad( PL, b, a, a + up, b + up ); else Quad( PL, a, b, b + up, a + up ); } );
}
// Hipped roof; ridge along the longer side.
void Hip( string key, float x0, float x1, float y0, float y1, float p, float k, float o, params float[] spouts )
{
	float zt = p + .17f, ze = zt - k * o, h = (y1 - y0) / 2, ym = (y0 + y1) / 2, zr = zt + k * h; Vector3 A = new( x0 + h, ym, zr ), B = new( x1 - h, ym, zr );
	Slope( key, ROOF, 0, y0, 0, 1, zt, k, x0 - o, y0 - o, x1 + o, y0 - o, B.x, ym, A.x, ym ); Slope( key, ROOF, 0, y1, 0, -1, zt, k, x1 + o, y1 + o, x0 - o, y1 + o, A.x, ym, B.x, ym ); Slope( key, ROOF, x0, 0, 1, 0, zt, k, x0 - o, y1 + o, x0 - o, y0 - o, A.x, ym ); Slope( key, ROOF, x1, 0, -1, 0, zt, k, x1 + o, y0 - o, x1 + o, y1 + o, B.x, ym );
	Eave( true, y0, -1, x0 - o, x1 + o, o, ze, x0 - o, x1 + o, spouts ); Eave( true, y1, 1, x0 - o, x1 + o, o, ze, x0 - o, x1 + o, spouts ); Eave( false, x0, -1, y0 - o, y1 + o, o, ze, y0, y1 ); Eave( false, x1, 1, y0 - o, y1 + o, o, ze, y0, y1 );
	Ridge( key, A, B, k ); foreach ( var (q, t) in new[] { (new Vector3( x0 - o, y0 - o, ze ), A), (new Vector3( x1 + o, y0 - o, ze ), B), (new Vector3( x0 - o, y1 + o, ze ), A), (new Vector3( x1 + o, y1 + o, ze ), B) } ) Ridge( key, q, t, k * .7f );
}
// Hipped at one end (side: -1 = x0, +1 = x1) and butting a taller wall at the other.
void HalfHip( string key, float x0, float x1, float y0, float y1, float p, float k, float o, int side, float spout )
{
	float zt = p + .17f, ze = zt - k * o, h = (y1 - y0) / 2, ym = (y0 + y1) / 2, xe = side < 0 ? x0 : x1, xw = side < 0 ? x1 : x0, xo = xe + side * o, xr = xe - side * h, zr = zt + k * h; Slope( key, ROOF, 0, y0, 0, 1, zt, k, xo, y0 - o, xw, y0 - o, xw, ym, xr, ym ); Slope( key, ROOF, 0, y1, 0, -1, zt, k, xo, y1 + o, xw, y1 + o, xw, ym, xr, ym ); Slope( key, ROOF, xe, 0, -side, 0, zt, k, xo, y0 - o, xo, y1 + o, xr, ym );
	float l = MathF.Min( xo, xw + side * .03f ), r = MathF.Max( xo, xw + side * .03f ); Eave( true, y0, -1, l, r, o, ze, l, r, spout ); Eave( true, y1, 1, l, r, o, ze, l, r, spout ); Eave( false, xe, side, y0 - o, y1 + o, o, ze, y0, y1 ); Ridge( key, new( xr, ym, zr ), new( xw, ym, zr ), k ); Ridge( key, new( xo, y0 - o, ze ), new( xr, ym, zr ), k * .7f ); Ridge( key, new( xo, y1 + o, ze ), new( xr, ym, zr ), k * .7f );
}
// Bracketed hood over a door in a wall facing -y.
void Hood( float xc, float y, float z, float w, bool gable, string roof )
{
	float d = .95f; if ( gable ) { float k = .7f; Slope( roof, ROOF, xc, 0, 1, 0, z + k * w / 2, k, xc - w / 2, y - d, xc, y - d, xc, y, xc - w / 2, y ); Slope( roof, ROOF, xc, 0, -1, 0, z + k * w / 2, k, xc, y - d, xc + w / 2, y - d, xc + w / 2, y, xc, y ); foreach ( int q in new[] { -1, 1 } ) Rake( new( xc + q * w / 2, y - d, z ), new( xc, y - d, z + k * w / 2 ) ); }
	else { Slope( roof, ROOF, 0, y - d, 0, 1, z - .02f, .35f, xc - w / 2, y - d, xc + w / 2, y - d, xc + w / 2, y, xc - w / 2, y ); In( trim, () => Bx( WD, xc - w / 2, xc + w / 2, y - d - .02f, y - d, z - .19f, z - .03f ) ); foreach ( int q in new[] { -1, 1 } ) Rake( new( xc + q * w / 2, y - d, z - .02f ), new( xc + q * w / 2, y, z + .31f ) ); }
	foreach ( int q in new[] { -1, 1 } ) In( trim, () => { float x = xc + q * (w / 2 - .12f); Bx( WD, x - .04f, x + .04f, y - .08f, y, z - .85f, z - .15f ); Bx( WD, x - .04f, x + .04f, y - d + .06f, y, z - .24f, z - .15f ); Cap( PL, new( x, y - .05f, z - .8f ), new( x, y - d + .15f, z - .22f ), .07f, .07f ); } );
}
void Plinth( string m, bool ax, float c, int n, float a, float b, float top, float d = -.004f ) => In( m == CC ? "kerb" : "natural", () => Wb( m, ax, c, n, a, b, -.1f, d, -.1f, top ) );
void Tv( bool ax, float c, int n, float s, float z ) { In( "natural", () => { Wb( DARKWD, ax, c, n, s - 1, s + 1, .02f, .45f, z + .08f, z + .48f ); Wb( DARKWD, ax, c, n, s - 1.04f, s + 1.04f, .01f, .48f, z + .48f, z + .52f ); Wb( DARKWD, ax, c, n, s - .95f, s + .95f, .04f, .42f, z, z + .08f ); } ); Doors( "cabW", ax, c, n, s - .98f, s + .98f, .45f, z + .1f, z + .46f ); In( "black", () => { Wb( WD, ax, c, n, s - .75f, s + .75f, .13f, .18f, z + .6f, z + 1.45f ); Wb( PL, ax, c, n, s - .3f, s + .3f, .08f, .3f, z + .52f, z + .54f ); Wb( PL, ax, c, n, s - .08f, s + .08f, .13f, .17f, z + .53f, z + .62f ); } ); }

// ---- extra pieces for Birch Road
Style( "dash", .93f, .87f, .74f ); Style( "bare", .8f, .74f, .7f ); Style( "old", .82f, .74f, .7f ); Style( "tin", .4f, .5f, .45f ); Style( "tarp", .12f, .3f, .62f ); Style( "hung", 1f, .62f, .48f ); Style( "ply", .95f, .84f, .66f ); Style( "tube", .72f, .74f, .76f ); Style( "post", .78f, .77f, .73f ); Style( "asph", 1, 1, 1 ); Style( "soil", .5f, .38f, .3f ); Style( "veg", .4f, .68f, .26f, false ); Style( "straw", .9f, .76f, .42f, false );
foreach ( var (k, r, g, b) in new[] { ("pk1", .75f, .18f, .13f), ("pk2", .95f, .74f, .2f), ("pk3", .2f, .42f, .66f), ("pk4", .3f, .55f, .28f), ("pk5", .92f, .9f, .84f) } ) Style( k, r, g, b, false );
// Everything built inside is reflected about x = m / 2; openings are private to the block.
void Flip( float m, Action build )
{
	var from = buckets.ToDictionary( b => b.Key, b => b.Value.Count ); ops.Clear(); fitFrom = 0; mx = m; build(); mx = null; ops.Clear(); fitFrom = 0;
	foreach ( var (k, l) in buckets ) for ( int i = from.GetValueOrDefault( k, 0 ); i < l.Count; i++ ) l[i] = (l[i].m, l[i].p.Select( v => new Vector3( m - v.x, v.y, v.z ) ).Reverse().ToArray(), l[i].uv.Reverse().ToArray());
}
var routes = new List<object>();
// Walking (or driving) test line in local coordinates: x, y, floor z, ...
void Route( string name, params float[] q ) => routes.Add( new { name, home = home.Name, pts = Enumerable.Range( 0, q.Length / 3 ).Select( i => T( new Vector3( q[i * 3], q[i * 3 + 1], q[i * 3 + 2] ) ) ).Select( v => new[] { v.x, v.y, v.z } ).ToArray() } );
void Tube( Vector3 a, Vector3 b, float r = .024f, string k = "tube", int n = 6 ) => In( k, () => Extrude( k == "tube" ? PL : FW, Enumerable.Range( 0, n ).Select( i => new Vector2( MathF.Cos( i * MathF.Tau / n ), MathF.Sin( i * MathF.Tau / n ) ) * r ).ToArray(), a, b, MathF.Abs( (b - a).Normal.z ) > .9f ? Vector3.Forward : Vector3.Up ) );
void Slab( string k, string m, float x0, float x1, float y0, float y1, float z0, float z1 ) => In( k, () => Bx( m, x0, x1, y0, y1, z0, z1 ) );
// Bath, toilet and basin along the wall at x = xw; n = +1 when that wall is on the left. The bath lies against y1.
void BathSet( float xw, int n, float y0, float y1, float z ) => Bathroom( xw + n * 1.02f, y1 - .46f, 0, xw + n * .44f, y0 + .38f, n > 0 ? 0 : 180, xw + n * .01f, y0 + 1.02f, n > 0 ? 0 : 180, z );
// Roof with its ridge along y (gable to the street) or along x.
void GableY( string key, float x0, float x1, float y0, float y1, float p, float k, float o, float r, params float[] spouts )
{
	float zt = p + .17f, ze = zt - k * o, xm = (x0 + x1) / 2, zr = zt + k * (xm - x0); Slope( key, ROOF, x0, 0, 1, 0, zt, k, x0 - o, y0 - r, xm, y0 - r, xm, y1 + r, x0 - o, y1 + r ); Slope( key, ROOF, x1, 0, -1, 0, zt, k, xm, y0 - r, x1 + o, y0 - r, x1 + o, y1 + r, xm, y1 + r );
	Eave( false, x0, -1, y0 - r, y1 + r, o, ze, y0 - r, y1 + r, spouts ); Eave( false, x1, 1, y0 - r, y1 + r, o, ze, y0 - r, y1 + r, spouts ); foreach ( float y in new[] { y0 - r, y1 + r } ) { Rake( new( x0 - o, y, ze ), new( xm, y, zr ) ); Rake( new( xm, y, zr ), new( x1 + o, y, ze ) ); } Ridge( key, new( xm, y0 - r, zr ), new( xm, y1 + r, zr ), k );
}
void GableX( string key, float x0, float x1, float y0, float y1, float p, float k, float o, float r, params float[] spouts )
{
	float zt = p + .17f, ze = zt - k * o, ym = (y0 + y1) / 2, zr = zt + k * (ym - y0); Slope( key, ROOF, 0, y0, 0, 1, zt, k, x0 - r, y0 - o, x1 + r, y0 - o, x1 + r, ym, x0 - r, ym ); Slope( key, ROOF, 0, y1, 0, -1, zt, k, x1 + r, y1 + o, x0 - r, y1 + o, x0 - r, ym, x1 + r, ym );
	Eave( true, y0, -1, x0 - r, x1 + r, o, ze, x0 - r, x1 + r, spouts ); Eave( true, y1, 1, x0 - r, x1 + r, o, ze, x0 - r, x1 + r, spouts ); foreach ( float x in new[] { x0 - r, x1 + r } ) { Rake( new( x, y0 - o, ze ), new( x, ym, zr ) ); Rake( new( x, ym, zr ), new( x, y1 + o, ze ) ); } Ridge( key, new( x0 - r, ym, zr ), new( x1 + r, ym, zr ), k );
}
void FlatRoof( float x0, float x1, float y0, float y1, float z, float o = .12f ) { Slab( "white", WD, x0 - o, x1 + o, y0 - o, y1 + o, z, z + .17f ); Slab( "roofB", FLATROOF, x0 - o + .03f, x1 + o - .03f, y0 - o + .03f, y1 + o - .03f, z + .17f, z + .2f ); }
void Stoop( float x0, float x1, float y, int n, float d, float top = FF ) { Slab( "walk", SLAB, x0, x1, y, y + n * d, 0, top ); Steps( x0, x1, y + n * d, top, LAWN, n ); }
Vector3 V3( float x, float y, float z ) => new( x, y, z );
string[] five = { "pk1", "pk2", "pk3", "pk4", "pk5" };

// ================================================================ 1. Semi-detached pair: No 2 furnished, No 4 empty
Open( "Semis 2 and 4", new Vector3( -819.5f, 467, 75 ), 0 );
{
	float f = FF, fc = f + 2.6f, f2 = f + 2.9f, p = f2 + 2.72f, W = 12, D = 9.4f, mid = f2 - .12f;
	void Half( bool full )
	{
		string dr = full ? "curtA" : null, w1 = full ? "wWarm" : "wWhite", w2 = full ? "wBlue" : "wWhite", w3 = full ? "wTerra" : "wWhite", no = full ? "No 2" : "No 4";
		Hole( "F", true, 0, .2f, 1.12f, 2.22f, f, f + 2.12f, 1, 1, "wooden_door_01b", null, 90, full ? new Color( .34f, .1f, .09f ) : new Color( .12f, .22f, .36f ) ); Hole( "W", true, -.8f, -.6f, 3.2f, 5.0f, f + .6f, f + 2.1f, 3, 0, null, dr ); Hole( "X", true, 0, .2f, 2.9f, 5.3f, f, f + 2.4f ); Hole( "W", true, 0, .2f, 3.2f, 5.0f, f2 + .8f, f2 + 2.1f, 2, 0, null, dr ); Hole( "W", true, 0, .2f, 1.25f, 1.95f, f2 + .9f, f2 + 2.1f );
		Hole( "W", false, 0, .2f, 3.1f, 3.8f, f2 + .7f, f2 + 1.9f ); Hole( "W", false, 0, .2f, 7.7f, 8.2f, f + 1.4f, f + 2.1f ); Hole( "F", true, D, D - .2f, 2.75f, 3.85f, f, f + 2.12f, 1, 0, "wooden_door_01a" ); Hole( "W", true, D, D - .2f, 4.2f, 5.4f, f + 1.05f, f + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 3.2f, 5.0f, f2 + .8f, f2 + 2.1f, 2, 0, null, dr ); Hole( "W", true, D, D - .2f, .9f, 1.55f, f2 + 1.4f, f2 + 2.1f );
		Hole( "D", false, 2.3f, 2.42f, 3.6f, 4.65f, f, f + 2.1f, 1, 1, "wooden_door_01a" ); Hole( "O", false, 2.3f, 2.42f, 5.5f, 6.55f, f, f + 2.1f ); Hole( "D", true, 6.7f, 6.82f, 1.1f, 2.15f, f, f + 2.1f, 1, 1, "wooden_door_01a" );
		Hole( "D", false, 2.3f, 2.42f, 3.3f, 4.35f, f2, f2 + 2.1f, 1, 1, "wooden_door_01a" ); Hole( "D", false, 2.3f, 2.42f, 5.5f, 6.55f, f2, f2 + 2.1f, 1, 0, "wooden_door_01a" ); Hole( "D", true, 6.7f, 6.82f, 1.1f, 2.15f, f2, f2 + 2.1f, 1, 1, "wooden_door_01a" );
		Fit( true );
		Room( .2f, .2f, 2.3f, 6.7f, f, 2.6f, w1, "oak", null ); Room( 2.42f, .2f, 5.9f, 5, f, 2.6f, w1, "carpet" ); Room( 2.9f, -.6f, 5.3f, .2f, f, 2.4f, w1, "carpet" ); Room( 2.42f, 5.12f, 5.9f, 9.2f, f, 2.6f, "wWhite", "tile" ); Room( .2f, 6.82f, 2.3f, 9.2f, f, 2.6f, "wWhite", "tile" );
		Room( .2f, .2f, 2.3f, 6.7f, f2, 2.6f, w1, null ); Room( 2.42f, .2f, 5.9f, 4.7f, f2, 2.6f, w2, "carpetB" ); Room( 2.42f, 4.82f, 5.9f, 9.2f, f2, 2.6f, w3, "carpet" ); Room( .2f, 6.82f, 2.3f, 9.2f, f2, 2.6f, "tile", "tile" );
		Stair( .2f, 1.25f, 2.05f, f, f2, fc, 16, .24f, 1, w1 ); Well( .2f, 1.25f, 1.65f, 5.65f, fc, f2, 1, w1 ); Sheet( "ceiling", PL, false, fc, .2f, 2.3f, .2f, 6.7f, .2f, 1.25f, 1.65f, 5.65f ); Sheet( "natural", OAK, true, f2, .2f, 2.3f, .2f, 6.7f, .2f, 1.25f, 1.65f, 5.65f );
		// brick below, roughcast above
		foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, 6f), (true, D, 1, 0f, 6f), (false, 0f, -1, 0f, D) } ) { Skin( "natural", BRICK_B, "flat", ax, c, n, a, b, 0, mid ); Skin( "dash", PL, "flat", ax, c, n, a, b, mid, p ); In( "kerb", () => Wb( CC, ax, c, n, a, b, 0, .045f, mid - .1f, mid + .03f ) ); }
		float zb = f + 2.5f, k = .45f; foreach ( var (ax, c, n, a, b) in new[] { (true, -.8f, -1, 2.7f, 5.5f), (false, 2.7f, -1, -.8f, 0f), (false, 5.5f, 1, -.8f, 0f) } ) Skin( "natural", BRICK_B, "flat", ax, c, n, a, b, 0, zb );
		Slope( "roofA", ROOF, 0, -.8f, 0, 1, zb + .17f, k, 2.5f, -1, 5.7f, -1, 5.7f, 0, 2.5f, 0 ); Eave( true, -.8f, -1, 2.5f, 5.7f, .2f, zb + .17f - k * .2f ); foreach ( float x in new[] { 2.5f, 5.7f } ) Rake( V3( x, -1, zb + .17f - k * .2f ), V3( x, 0, zb + .17f + k * .8f ) );
		In( "white", () => { Face( PL, new[] { V3( 2.7f, 0, zb ), V3( 2.7f, -.8f, zb ), V3( 2.7f, 0, zb + k * .8f ) } ); Face( PL, new[] { V3( 5.5f, -.8f, zb ), V3( 5.5f, 0, zb ), V3( 5.5f, 0, zb + k * .8f ) } ); } );
		Stoop( .85f, 2.35f, 0, -1, 1.1f ); Stoop( 2.55f, 4.1f, D, 1, .9f ); Hood( 1.6f, 0, f + 2.55f, 1.7f, false, "roofA" ); Porch( .75f, 0, -90, f ); Porch( 4.0f, D, 90, f ); Meter( -.03f, 1.2f, 180, f );
		// fitted kitchen and bathrooms
		string cab = full ? "sage" : "cabA", tp = full ? "top" : "topB"; Units( cab, tp, false, 5.9f, -1, 5.16f, 6.3f, f ); P( "old_cooker", 5.5f, 6.7f, f, 180 ); Units( cab, tp, false, 5.9f, -1, 7.1f, 9.16f, f, 8.2f ); Splash( false, 5.9f, -1, 5.12f, 9.2f, f ); Uppers( cab, false, 5.9f, -1, 5.16f, 6.3f, f ); P( "fridge", 2.8f, 7.6f, f, 0, .84f );
		P( WC, 1.05f, 8.65f, f, -90 ); P( SINK, .21f, 7.35f, f, 0, .8f ); BathSet( .2f, 1, 6.82f, 9.2f, f2 );
		Bulb( 1.75f, 1.2f, fc ); Bulb( 1.75f, 6.1f, fc ); Bulb( 4.1f, 2.6f, fc ); Bulb( 4, 7.2f, fc ); Bulb( 1.25f, 7.8f, fc ); Bulb( 1.7f, 3.8f, f2 + 2.6f ); Bulb( 4.1f, 2.4f, f2 + 2.6f ); Bulb( 4.1f, 7, f2 + 2.6f ); Bulb( 1.25f, 7.8f, f2 + 2.6f );
		Glow( 3.2f, 4.4f, fc - .4f, 8, 1.5f ); Glow( 3.2f, 5.2f, f2 + 2.2f, 8, 1.5f );
		Route( no + " front door, hall, kitchen, back door", 1.68f, -3, LAWN, 1.68f, -.6f, f, 1.7f, 1.8f, f, 1.77f, 2.6f, f, 1.78f, 6.02f, f, 3.6f, 6.02f, f, 4.2f, 6.9f, f, 4.2f, 8.4f, f, 3.33f, 8.5f, f, 3.3f, 9.9f, f, 3.3f, 12, LAWN );
		Route( no + " hall, living, bay", 1.78f, 4.12f, f, 3.4f, 4.05f, f, 4.0f, 3.5f, f, full ? 4.0f : 4.0f, full ? 3.4f : .3f, f ); Route( no + " hall, toilet", 1.75f, 6.05f, f, 1.62f, 6.3f, f, 1.62f, 7.6f, f );
		Route( no + " stair, landing, back bedroom", 1.71f, 1.5f, f, .72f, 1.5f, f, .72f, 6.14f, f2, 1.78f, 6.1f, f2, 4.2f, 6.05f, f2 ); Route( no + " landing, front bedroom", 1.8f, 5.9f, f2, 1.8f, 3.82f, f2, 3.6f, 3.8f, f2 ); Route( no + " landing, bathroom", 1.8f, 5.9f, f2, 1.62f, 6.2f, f2, 1.6f, 7.7f, f2 );
		if ( full )
		{
			P( SOFA1, 2.95f, 1.9f, f, 0 ); In( "rug", () => Bx( PL, 3.5f, 5.0f, .9f, 2.9f, f, f + .012f ) ); P( LOWT, 4.2f, 1.9f, f + .012f, 0, .8f ); Tv( false, 5.9f, -1, 1.9f, f ); P( PIC1, 2.425f, 1.9f, f + 1.6f, 0, 1.2f, false ); P( ARMCH, 5.2f, 4.2f, f, 215, .95f ); P( "microwave", 5.6f, 5.7f, f + .9f, 180 ); P( "toaster", 5.6f, 7.5f, f + .9f, 180 );
			Bed( false, 5.9f, -1, 2.2f, 1.5f, f2, "softB" ); Stand( false, 5.9f, -1, 1.15f, f2 ); Stand( false, 5.9f, -1, 3.25f, f2 ); P( "wardrobe01", 2.82f, 1.2f, f2, 0 ); P( PIC2, 5.875f, 2.2f, f2 + 1.65f, 180, 1.2f, false ); Bed( false, 5.9f, -1, 7.9f, 1, f2, "softR" ); Stand( false, 5.9f, -1, 7.05f, f2 ); P( "cabinet_a3", 2.65f, 8.2f, f2, 0 ); P( "modern_shelving_wall_b1", 2.43f, 7.6f, f2 + 1.3f, 0, 1, false );
		}
	}
	Half( true ); ops.Clear(); fitFrom = 0; Flip( W, () => Half( false ) );
	Hip( "roofA", 0, W, 0, D, p, .65f, .45f, .25f, W - .25f ); Chimney( BRICK_B, 5.45f, 6.55f, 4.2f, 5.2f, p + 2.2f, p + 4.3f );
}
Close();

// ================================================================ 2. Brick bungalow with a flat-roofed garage, furnished
Open( "Bungalow 6", new Vector3( -844, 467.5f, 75 ), 0 );
{
	float f = FF, p = f + 2.72f, W = 10.4f, D = 8, g = .25f, gp = 2.7f;
	Hole( "F", true, 0, .2f, 4.75f, 5.85f, f, f + 2.12f, 1, 0, "wooden_door_01d", null, 90, new Color( .2f, .34f, .2f ) ); Hole( "W", true, 0, .2f, .9f, 3.5f, f + .55f, f + 2.1f, 3, 0, null, "curtA" ); Hole( "W", true, 0, .2f, 7.2f, 9.4f, f + .8f, f + 2.1f, 2, 0, null, "curtB" ); Hole( "W", false, 0, .2f, 2.7f, 3.6f, f + .8f, f + 2.1f );
	Hole( "W", true, D, D - .2f, 7.4f, 9.2f, f + .8f, f + 2.1f, 2, 0, null, "curtB" ); Hole( "W", true, D, D - .2f, 4.9f, 5.6f, f + 1.4f, f + 2.1f ); Hole( "F", true, D, D - .2f, 2.9f, 4.0f, f, f + 2.12f, 1, 1, "wooden_door_01a" ); Hole( "W", true, D, D - .2f, .9f, 2.3f, f + 1.05f, f + 2.1f, 2 );
	Hole( "O", false, 4.3f, 4.18f, 1.7f, 3.2f, f, f + 2.2f ); Hole( "O", false, 4.3f, 4.18f, 4.25f, 5.3f, f, f + 2.1f ); Hole( "D", false, 6.3f, 6.42f, 2.7f, 3.75f, f, f + 2.1f, 1, 1 ); Hole( "D", false, 6.3f, 6.42f, 4.25f, 5.3f, f, f + 2.1f ); Hole( "D", true, 5.4f, 5.52f, 5.1f, 6.15f, f, f + 2.1f, 1, 1 );
	Hole( "H", true, 1, 1.2f, 10.95f, 13.55f, g, 2.25f ); Hole( "F", true, 7.8f, 7.6f, 11.2f, 12.3f, g, g + 2.05f, 1, 0, "wooden_door_01a" ); Hole( "W", false, 14.1f, 13.9f, 4, 5, g + 1.1f, g + 2 ); Fit( true );
	Room( 4.3f, .2f, 6.3f, 5.4f, f, 2.6f, "wSand", "oak" ); Room( .2f, .2f, 4.18f, 4, f, 2.6f, "wSand", "carpet" ); Room( .2f, 4.12f, 4.18f, 7.8f, f, 2.6f, "wGreen", "tile" ); Room( 6.42f, .2f, 10.2f, 3.9f, f, 2.6f, "wBlue", "carpetB" ); Room( 6.42f, 4.02f, 10.2f, 7.8f, f, 2.6f, "wWarm", "carpet" ); Room( 4.3f, 5.52f, 6.3f, 7.8f, f, 2.6f, "tile", "tile" ); Room( 10.6f, 1.2f, 13.9f, 7.6f, g, 2.35f, "wGrey", "conc" );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D), (false, W, 1, 0f, D) } ) Skin( "natural", BRICK_A, "flat", ax, c, n, a, b, 0, p ); foreach ( var (ax, c, n, a, b) in new[] { (true, 1f, -1, W, 14.1f), (true, 7.8f, 1, W, 14.1f), (false, 14.1f, 1, 1f, 7.8f) } ) Skin( "natural", BRICK_A, "flat", ax, c, n, a, b, 0, gp );
	Hip( "roofB", 0, W, 0, D, p, .45f, .5f, .3f, W - .3f ); FlatRoof( W + .15f, 14.1f, 1, 7.8f, gp ); Chimney( BRICK_A, -.55f, 0, .9f, 2.0f, 0, p + 2.4f );
	In( "white", () => { for ( int i = 0; i < 4; i++ ) Bx( WD, .8f, 3.6f, -.03f, 0, .3f + i * .165f, .3f + i * .165f + .155f ); } );   // boarded panel under the picture window
	Slab( "white", WD, 4.1f, 6.6f, -1.55f, 0, f + 2.4f, f + 2.56f ); Slab( "roofB", FLATROOF, 4.13f, 6.57f, -1.52f, 0, f + 2.56f, f + 2.59f ); foreach ( float x in new[] { 4.25f, 6.45f } ) { foreach ( float q in new[] { -.1f, .1f } ) Tube( V3( x + q * (x < 5 ? 1 : -1), -1.42f, f ), V3( x + q * (x < 5 ? 1 : -1), -1.42f, f + 2.4f ), .02f ); for ( int i = 0; i < 6; i++ ) Tube( V3( x - .1f, -1.42f, f + .2f + i * .38f ), V3( x + .1f, -1.42f, f + .38f + i * .38f ), .012f, "tube", 4 ); }
	Stoop( 4.1f, 6.6f, 0, -1, 1.55f ); Stoop( 2.7f, 4.2f, D, 1, .9f ); Porch( 6.1f, 0, -90, f ); Porch( 4.15f, D, 90, f ); Meter( -.03f, 5.6f, 180, f );
	Units( "cream", "top", false, .2f, 1, 4.16f, 5.4f, f ); P( "old_cooker", .6f, 5.82f, f, 0 ); Units( "cream", "top", false, .2f, 1, 6.24f, 7.14f, f ); Units( "cream", "top", true, 7.8f, -1, .2f, 2.6f, f, 1.6f ); Splash( false, .2f, 1, 4.12f, 7.8f, f ); Splash( true, 7.8f, -1, .2f, 2.6f, f, .15f ); Uppers( "cream", false, .2f, 1, 4.16f, 5.4f, f ); P( "fridge", 3.75f, 5.83f, f, 180, .8f ); BathSet( 4.3f, 1, 5.52f, 7.8f, f );
	Bulb( 5.3f, 1.4f, f + 2.6f ); Bulb( 5.3f, 4.2f, f + 2.6f ); Bulb( 2.2f, 2.1f, f + 2.6f ); Bulb( 2.2f, 6, f + 2.6f ); Bulb( 8.3f, 2, f + 2.6f ); Bulb( 8.3f, 5.9f, f + 2.6f ); Bulb( 5.3f, 6.5f, f + 2.6f ); Bulb( 12.25f, 5.8f, g + 2.35f ); Glow( 3.6f, 3.4f, f + 2.2f, 8, 1.5f ); Glow( 7, 4.6f, f + 2.2f, 8, 1.5f ); Glow( 12.25f, 5.2f, g + 1.9f, 6, 1.2f );
	In( "natural", () => { Bx( BRICK_A, .2f, .5f, .75f, 1.1f, f, f + 1.15f ); Bx( BRICK_A, .2f, .5f, 1.8f, 2.15f, f, f + 1.15f ); Bx( BRICK_A, .2f, .5f, 1.1f, 1.8f, f + .75f, f + 1.15f ); Bx( DARKWD, .2f, .56f, .68f, 2.22f, f + 1.15f, f + 1.21f ); } ); Slab( "black", PL, .2f, .23f, 1.1f, 1.8f, f, f + .75f ); Slab( "kerb", CC, .5f, .95f, .75f, 2.15f, f, f + .04f ); P( PIC1, .225f, 1.45f, f + 1.75f, 0, 1.1f, false );
	P( SOFA2, 2.3f, 3.45f, f, -90, .95f ); P( LOWT, 2.3f, 2.2f, f, 90, .8f ); P( ARMCH, 3.3f, .95f, f, 130, .9f ); var tt = P( TABLE, 1.9f, 5.35f, f, 0 ); tt.WorldScale = new Vector3( .65f, .55f, .8f ); P( CHAIR, 1.9f, 4.55f, f, 90, .92f ); P( CHAIR, 1.9f, 6.15f, f, -90, .92f ); P( "microwave", .5f, 4.7f, f + .9f, 0 ); P( "toaster", .5f, 6.7f, f + .9f, 0 );
	Bed( false, 10.2f, -1, 1.9f, 1.5f, f, "softG" ); Stand( false, 10.2f, -1, .85f, f ); Stand( false, 10.2f, -1, 2.95f, f ); P( "cabinet_a3", 6.65f, 1.2f, f, 0 ); Bed( false, 10.2f, -1, 6.9f, 1, f, "softR" ); Stand( false, 10.2f, -1, 6.05f, f ); P( "wardrobe01", 9.2f, 4.42f, f, 90 ); P( PIC2, 5.3f, 5.375f, f + 1.6f, -90, 1, false ); P( "toolchest", 13.5f, 6.9f, g, 180 ); P( "paint_can", 11, 6.9f, g, 0 );
	Bed2D( .1f, 4, -1, -.06f ); Bed2D( 6.8f, 10.2f, -1, -.06f ); foreach ( float x in new[] { .6f, 1.9f, 3.2f, 7.3f, 8.6f, 9.7f } ) { Shrub( x, -.55f, .65f ); Flowers( x + .6f, -.75f ); }
	Route( "No 6 front door, hall, kitchen, back door", 5.3f, -4, LAWN, 5.3f, -.8f, f, 5.3f, 1.5f, f, 5.3f, 4.78f, f, 3.5f, 4.78f, f, 2.78f, 4.8f, f, 2.78f, 6.7f, f, 3.42f, 6.74f, f, 3.42f, 8.4f, f, 3.42f, 11, LAWN );
	Route( "No 6 hall, living", 5.3f, 2.4f, f, 3.3f, 2.4f, f ); Route( "No 6 front bedroom", 5.3f, 3.22f, f, 7.6f, 3.2f, f ); Route( "No 6 back bedroom", 5.3f, 4.78f, f, 7.6f, 4.9f, f ); Route( "No 6 bathroom", 5.66f, 4.6f, f, 5.67f, 6.4f, f ); Slab( "walk", SLAB, 11, 12.5f, 7.8f, 8.7f, 0, g ); Route( "No 6 garage back door", 11.75f, 6, g, 11.75f, 9.5f, LAWN );
}
Close();

// ================================================================ 3. Weatherboard bungalow with a veranda and a detached garage, empty
Open( "Bungalow 8", new Vector3( -866.5f, 469.5f, 75 ), 0 );
{
	float f = FF, p = f + 2.72f, W = 11.5f, D = 7.4f, zt = p + .17f, k = .55f, kv = .2f, vd = 2.45f, r = .35f, zr = zt + k * D / 2, o = .45f;
	Hole( "F", true, 0, .2f, 4.4f, 5.5f, f, f + 2.12f, 1, 1, "wooden_door_01e", null, 90, new Color( .62f, .3f, .12f ) ); Hole( "W", true, 0, .2f, 1.2f, 3.4f, f + .6f, f + 2.1f, 2, 0, "grid" ); Hole( "W", true, 0, .2f, 7.6f, 9.8f, f + .6f, f + 2.1f, 2, 0, "grid" ); Hole( "W", false, 0, .2f, 1.2f, 2.6f, f + .8f, f + 2.1f, 1, 0, "grid" ); Hole( "F", true, D, D - .2f, 4.6f, 5.7f, f, f + 2.12f, 1, 1, "wooden_door_01a" ); Hole( "W", true, D, D - .2f, 1.5f, 2.9f, f + 1.05f, f + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 6.9f, 7.6f, f + 1.4f, f + 2.1f ); Hole( "W", true, D, D - .2f, 9.2f, 10.6f, f + .8f, f + 2.1f, 1, 0, "grid" );
	Hole( "O", false, 6, 6.12f, 3.38f, 4.43f, f, f + 2.1f ); Hole( "D", true, 3.32f, 3.2f, 9, 10.05f, f, f + 2.1f ); Hole( "D", true, 4.48f, 4.6f, 7.35f, 8.4f, f, f + 2.1f, 1, 1 ); Hole( "D", true, 4.48f, 4.6f, 8.8f, 9.85f, f, f + 2.1f ); Fit( false );
	Room( .2f, .2f, 6, 7.2f, f, 2.6f, "wWhite", "oak" ); Room( 6.12f, 3.32f, 11.3f, 4.48f, f, 2.6f, "wWhite", "oak" ); Room( 6.12f, .2f, 11.3f, 3.2f, f, 2.6f, "wGreen", "carpet" ); Room( 6.12f, 4.6f, 8.5f, 7.2f, f, 2.6f, "tile", "tile" ); Room( 8.62f, 4.6f, 11.3f, 7.2f, f, 2.6f, "wBlue", "carpet" );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D), (false, W, 1, 0f, D) } ) { Skin( "blue", WD, "lap", ax, c, n, a, b, f - .06f, p ); foreach ( var (s0, s1) in ax ? n < 0 ? new[] { (0f, 4.3f), (5.6f, W) } : new[] { (0f, 4.5f), (5.8f, W) } : new[] { (a, b) } ) Plinth( BRICK_A, ax, c, n, s0, s1, f - .05f ); } foreach ( var (c, n) in new[] { (0f, -1), (W, 1) } ) Skin( "blue", WD, "lap", false, c, n, 0, D, p, p + k * D / 2, (0, D, p, k * D / 2) );
	foreach ( float x in new[] { 0f, W } ) foreach ( float y in new[] { 0f, D } ) Corner( x, y, x < 1 ? -1 : 1, y < 1 ? -1 : 1, f - .06f, p );
	// standing-seam metal roof running out over the veranda at a flatter pitch
	Slope( "tin", PL, 0, 0, 0, 1, zt, k, -r, 0, W + r, 0, W + r, D / 2, -r, D / 2 ); Slope( "tin", PL, 0, D, 0, -1, zt, k, W + r, D + o, -r, D + o, -r, D / 2, W + r, D / 2 ); Slope( "tin", PL, 0, 0, 0, 1, zt, kv, -r, -vd, W + r, -vd, W + r, 0, -r, 0 );
	In( "tin", () => { for ( float x = -r + .05f; x < W + r; x += .47f ) { Vector3 q = V3( x, D / 2, zr + .015f ); Cap( PL, V3( x, 0, zt + .015f ), q, .03f, .035f ); Cap( PL, q, V3( x, D + o, zt - k * o + .015f ), .03f, .035f ); Cap( PL, V3( x, -vd, zt - kv * vd + .015f ), V3( x, 0, zt + .015f ), .03f, .035f ); } Cap( PL, V3( -r, D / 2, zr + .02f ), V3( W + r, D / 2, zr + .02f ), .28f, .05f ); } );
	Eave( true, D, 1, -r, W + r, o, zt - k * o, -r, W + r, .3f, W - .3f ); Eave( true, 0, -1, -r, W + r, vd, zt - kv * vd, 0, W ); foreach ( float x in new[] { -r, W + r } ) { Rake( V3( x, 0, zt ), V3( x, D / 2, zr ) ); Rake( V3( x, D / 2, zr ), V3( x, D + o, zt - k * o ) ); Rake( V3( x, -vd, zt - kv * vd ), V3( x, 0, zt ) ); }
	float vs = zt - kv * vd - .19f; In( "white", () => { Face( PL, new[] { V3( 0, 0, vs ), V3( 0, -vd, vs ), V3( 0, -vd, vs + .1f ), V3( 0, 0, zt - .1f ) } ); Face( PL, new[] { V3( W, -vd, vs ), V3( W, 0, vs ), V3( W, 0, zt - .1f ), V3( W, -vd, vs + .1f ) } ); } );
	In( "ply", () => { for ( int i = 0; i < 16; i++ ) Bx( FW, 0, W, -2.2f + i * .1375f, -2.2f + i * .1375f + .13f, f - .04f, f ); } ); In( "white", () => { Bx( WD, 0, W, -2.2f, -2.16f, .1f, f - .04f ); foreach ( float x in new[] { .02f, W - .06f } ) Bx( WD, x, x + .04f, -2.16f, 0, .1f, f - .04f ); Bx( WD, 0, W, -2.17f, -2.03f, vs - .2f, vs ); } );
	float[] posts = { .1f, 2.1f, 4.1f, 5.9f, 7.8f, 9.6f, 11.4f }; In( "white", () => { foreach ( float x in posts ) { Bx( WD, x - .06f, x + .06f, -2.16f, -2.04f, f, vs - .2f ); foreach ( int q in new[] { -1, 1 } ) if ( x + q * .4f > 0 && x + q * .4f < W ) Cap( PL, V3( x + q * .05f, -2.1f, vs - .55f ), V3( x + q * .4f, -2.1f, vs - .2f ), .05f, .05f ); } for ( int i = 0; i < 6; i++ ) if ( i != 2 ) { float a = posts[i] + .06f, b = posts[i + 1] - .06f; Bx( WD, a, b, -2.13f, -2.07f, f + .9f, f + .95f ); Bx( WD, a, b, -2.12f, -2.08f, f + .12f, f + .16f ); for ( float x = a + .1f; x < b - .04f; x += .14f ) Bx( WD, x - .012f, x + .012f, -2.112f, -2.088f, f + .16f, f + .9f ); } foreach ( float x in new[] { .1f, 11.4f } ) { Bx( WD, x - .03f, x + .03f, -2.04f, 0, f + .9f, f + .95f ); Bx( WD, x - .02f, x + .02f, -2.04f, 0, f + .12f, f + .16f ); for ( float y = -1.94f; y < -.05f; y += .14f ) Bx( WD, x - .012f, x + .012f, y - .012f, y + .012f, f + .16f, f + .9f ); } } );
	Steps( 4.2f, 5.8f, -2.2f, f, LAWN ); Stoop( 4.4f, 5.9f, D, 1, .9f ); Porch( 4.1f, 0, -90, f ); Porch( 4.45f, D, 90, f ); Meter( W + .03f, 5.4f, 0, f ); Chimney( BRICK_A, 5.7f, 6.4f, 3.3f, 4.1f, p + 1.5f, p + 3.1f );
	Units( "cabA", "top", true, 7.2f, -1, .2f, 3.9f, f, 2.2f ); P( "old_cooker", .6f, 6.12f, f, 0 ); Units( "cabA", "top", false, .2f, 1, 4.6f, 5.72f, f ); Splash( true, 7.2f, -1, .2f, 3.9f, f, .15f ); Splash( false, .2f, 1, 4.6f, 7.2f, f ); Uppers( "cabA", false, .2f, 1, 4.6f, 5.72f, f ); P( "fridge", .56f, 4.18f, f, 0, .8f ); BathSet( 6.12f, 1, 4.6f, 7.2f, f );
	Bulb( 3.1f, 2, f + 2.6f ); Bulb( 3.1f, 5.4f, f + 2.6f ); Bulb( 8.7f, 3.9f, f + 2.6f ); Bulb( 8.7f, 1.7f, f + 2.6f ); Bulb( 7.6f, 5.6f, f + 2.6f ); Bulb( 10, 5.9f, f + 2.6f ); Glow( 3.4f, 3.7f, f + 2.2f, 8, 1.6f ); Glow( 8.6f, 3.9f, f + 2.2f, 7, 1.4f );
	Route( "No 8 veranda, living, back door", 5, -5, LAWN, 5, -1.5f, f, 4.95f, .8f, f, 4.7f, 2, f, 4.7f, 5.5f, f, 5.1f, 6.2f, f, 5.12f, 7.8f, f, 5.1f, 10, LAWN ); Route( "No 8 passage, front bedroom", 4.8f, 3.9f, f, 9.55f, 3.9f, f, 9.55f, 2.2f, f ); Route( "No 8 bathroom", 7.9f, 3.9f, f, 7.85f, 5.5f, f ); Route( "No 8 back bedroom", 9.35f, 3.9f, f, 9.4f, 6, f );
	// detached garage
	ops.Clear(); fitFrom = 0; float g = .2f, gx0 = 12.3f, gx1 = 16.5f, gy0 = 9, gy1 = 15.2f, gq = 2.95f; Hole( "H", true, gy0, gy0 + .2f, 13.1f, 15.7f, g, 2.3f ); Slab( "walk", SLAB, gx0 - .9f, gx0, 13.5f, 15, 0, g ); Hole( "F", false, gx0, gx0 + .2f, 13.7f, 14.8f, g, g + 2.05f, 1, 1, "wooden_door_01a" ); Hole( "W", false, gx1, gx1 - .2f, 11.5f, 12.5f, g + 1.1f, g + 1.9f ); Fit( false ); Room( gx0 + .2f, gy0 + .2f, gx1 - .2f, gy1 - .2f, g, 2.65f, "wGrey", "conc" );
	foreach ( var (ax, c, n, a, b) in new[] { (true, gy0, -1, gx0, gx1), (true, gy1, 1, gx0, gx1), (false, gx0, -1, gy0, gy1), (false, gx1, 1, gy0, gy1) } ) Skin( "blue", WD, "lap", ax, c, n, a, b, .02f, gq ); foreach ( var (c, n) in new[] { (gy0, -1), (gy1, 1) } ) Skin( "blue", WD, "lap", true, c, n, gx0, gx1, gq, gq + .5f * 2.1f, (gx0, gx1, gq, .5f * 2.1f) ); foreach ( float x in new[] { gx0, gx1 } ) foreach ( float y in new[] { gy0, gy1 } ) Corner( x, y, x < 14 ? -1 : 1, y < 12 ? -1 : 1, .02f, gq );
	GableY( "roofB", gx0, gx1, gy0, gy1, gq, .5f, .3f, .25f, gy1 - .3f ); Bulb( 14.4f, 13.2f, g + 2.65f ); Route( "No 8 garage side door", 14.4f, 11.5f, g, 14.2f, 14.25f, g, 10.6f, 14.25f, LAWN );
}
Close();

// ================================================================ 4. 1960s house with an integral garage, empty
Open( "House 3", new Vector3( -816.5f, 442, 75 ), 180 );
{
	float f = FF, fc = f + 2.6f, f2 = f + 2.9f, p = f2 + 2.72f, W = 10.4f, D = 9.2f, g = .2f, k = .42f, mid = f2 - .15f;
	Hole( "F", true, 0, .2f, 4.95f, 6.05f, f, f + 2.12f, 1, 0, "wooden_door_01c", null, 90, new Color( .8f, .56f, .12f ) ); Hole( "W", true, 0, .2f, .9f, 3.9f, f + .45f, f + 2.15f, 3, 0, "fixed" ); Hole( "H", true, 0, .2f, 7.35f, 9.95f, g, 2.25f ); Hole( "W", true, 0, .2f, .9f, 3.9f, f2 + .75f, f2 + 2.1f, 3 ); Hole( "W", true, 0, .2f, 5.1f, 6.3f, f2 + .75f, f2 + 2.1f, 2 ); Hole( "W", true, 0, .2f, 7.5f, 9.7f, f2 + .75f, f2 + 2.1f, 2 );
	Hole( "S", true, D, D - .2f, 1.4f, 3.8f, f, f + 2.12f ); Hole( "F", true, D, D - .2f, 5.2f, 6.3f, f, f + 2.12f, 1, 1, "wooden_door_01a" ); Hole( "W", true, D, D - .2f, 7, 8.8f, f + 1.05f, f + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 1.3f, 3.5f, f2 + .75f, f2 + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 5.5f, 6.2f, f2 + 1.4f, f2 + 2.1f ); Hole( "W", true, D, D - .2f, 7.7f, 9.5f, f2 + .75f, f2 + 2.1f, 2 ); Hole( "W", false, 0, .2f, 4, 5.2f, f + .8f, f + 2.1f );
	Hole( "O", false, 4.8f, 4.68f, 3.2f, 4.6f, f, f + 2.2f ); Hole( "O", false, 4.8f, 4.68f, 7, 8.4f, f, f + 2.2f ); Hole( "O", true, 6.2f, 6.32f, 4.86f, 5.92f, f, f + 2.1f ); Hole( "D", true, 6.2f, 6.32f, 8.95f, 10.0f, f, f + 2.1f, 1, 1, "wooden_door_01a" );
	Hole( "D", false, 4.8f, 4.68f, 3.2f, 4.25f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, 4.8f, 4.68f, 4.85f, 5.9f, f2, f2 + 2.1f ); Hole( "D", false, 6.98f, 7.1f, .38f, 1.43f, f2, f2 + 2.1f ); Hole( "D", false, 6.98f, 7.1f, 5.67f, 6.72f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", true, 6.75f, 6.87f, 4.92f, 5.97f, f2, f2 + 2.1f ); Fit( true );
	Room( 4.8f, .2f, 6.98f, 6.2f, f, 2.6f, "wWhite", "oak", null ); Room( .2f, .2f, 4.68f, 9, f, 2.6f, "wWhite", "oak" ); Room( 4.8f, 6.32f, 10.2f, 9, f, 2.6f, "wWhite", "tile" ); Room( 7.1f, .2f, 10.2f, 6.2f, g, 2.6f, "wGrey", "conc" ); Slab( "walk", SLAB, 8.8f, 10.15f, 5.15f, 6.2f, g, f );
	Room( 4.8f, .2f, 6.98f, 6.75f, f2, 2.6f, "wWhite", null ); Room( .2f, .2f, 4.68f, 4.5f, f2, 2.6f, "wSand", "carpet" ); Room( .2f, 4.62f, 4.68f, 9, f2, 2.6f, "wGreen", "carpet" ); Room( 7.1f, .2f, 10.2f, 4.9f, f2, 2.6f, "wBlue", "carpetB" ); Room( 7.1f, 5.02f, 10.2f, 9, f2, 2.6f, "wWhite", "carpetB" ); Room( 4.8f, 6.87f, 6.98f, 9, f2, 2.6f, "tile", "tile" );
	Stair( 5.93f, 6.98f, 2.05f, f, f2, fc, 16, .24f, -1 ); Well( 5.93f, 6.98f, 1.65f, 5.65f, fc, f2, -1 ); Sheet( "ceiling", PL, false, fc, 4.8f, 6.98f, .2f, 6.75f, 5.93f, 6.98f, 1.65f, 5.65f ); Sheet( "natural", OAK, true, f2, 4.8f, 6.98f, .2f, 6.75f, 5.93f, 6.98f, 1.65f, 5.65f );
	// painted ground floor, tile-hung upper front, boarded gable
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D), (false, W, 1, 0f, D) } ) { bool front = ax && n < 0; Skin( "stucco", PL, "flat", ax, c, n, a, b, .2f, front ? mid : p ); if ( front ) Skin( "hung", ROOF, "flat", ax, c, n, a, b, mid, p ); }
	foreach ( var (ax, c, n, s0, s1) in new[] { (true, 0f, -1, 0f, 4.85f), (true, 0f, -1, 6.15f, 7.3f), (true, 0f, -1, 10f, W), (true, D, 1, 0f, 1.35f), (true, D, 1, 3.85f, 5.15f), (true, D, 1, 6.35f, W), (false, 0f, -1, 0f, D), (false, W, 1, 0f, D) } ) Plinth( BRICK_A, ax, c, n, s0, s1, f - .02f, .015f );
	foreach ( var (c, n) in new[] { (0f, -1), (D, 1) } ) { Skin( "white", PL, "batten", true, c, n, 0, W, p, p + k * W / 2, (0, W, p, k * W / 2) ); In( "white", () => Wb( WD, true, c, n, 0, W, 0, .05f, p - .1f, p + .08f ) ); }
	In( "white", () => Wb( WD, true, 0, -1, 0, W, 0, .05f, mid - .08f, mid + .04f ) ); GableY( "roofE", 0, W, 0, D, p, k, .5f, .45f, .3f, D - .3f ); Chimney( BRICK_A, 2.6f, 3.4f, 5.2f, 5.9f, p + 1.0f, p + 3 );
	// flat canopy across the door and garage
	Slab( "white", WD, 4.6f, W + .2f, -1.15f, 0, f + 2.36f, f + 2.56f ); Slab( "roofB", FLATROOF, 4.63f, W + .17f, -1.12f, 0, f + 2.56f, f + 2.59f ); In( "white", () => { Bx( WD, 4.65f, 4.75f, -1.08f, -.98f, f, f + 2.36f ); Bx( WD, 6.75f, 6.85f, -1.08f, -.98f, .1f, f + 2.36f ); } );
	Stoop( 4.6f, 6.4f, 0, -1, 1.15f ); Stoop( 5.0f, 6.5f, D, 1, .9f ); Slab( "walk", SLAB, 1.2f, 4, D, D + .8f, 0, f ); Slab( "walk", SLAB, .4f, 4.8f, D, D + 3.4f, 0, .24f ); Porch( 6.55f, 0, -90, f ); Porch( 5.05f, D, 90, f ); Meter( W + .03f, 7.4f, 0, f );
	Units( "ochre", "topB", true, 9, -1, 6.6f, 9.1f, f, 7.9f ); P( "old_cooker", 9.55f, 8.6f, f, -90 ); Splash( true, 9, -1, 6.6f, 10.2f, f, .15f ); P( "fridge", 7.6f, 6.7f, f, 90, .8f ); Units( "ochre", "topB", true, 6.32f, 1, 8.05f, 8.75f, f ); BathSet( 6.98f, -1, 6.87f, 9, f2 );
	Bulb( 5.4f, 1.2f, fc ); Bulb( 5.4f, 5.4f, fc ); Bulb( 2.4f, 2.4f, fc ); Bulb( 2.4f, 6.8f, fc ); Bulb( 7.4f, 7.7f, fc ); Bulb( 8.6f, 4.6f, g + 2.6f ); Bulb( 5.4f, 3.6f, f2 + 2.6f ); Bulb( 2.4f, 2.3f, f2 + 2.6f ); Bulb( 2.4f, 6.8f, f2 + 2.6f ); Bulb( 8.6f, 2.5f, f2 + 2.6f ); Bulb( 8.6f, 7, f2 + 2.6f ); Bulb( 5.9f, 7.9f, f2 + 2.6f );
	Glow( 3.4f, 4.6f, fc - .4f, 9, 1.6f ); Glow( 8.2f, 6.9f, fc - .4f, 7, 1.4f ); Glow( 5.4f, 4.6f, f2 + 2.2f, 9, 1.6f );
	Route( "No 3 front door, hall, kitchen, back door", 5.5f, -4, LAWN, 5.5f, -.6f, f, 5.48f, 1.8f, f, 5.4f, 2.6f, f, 5.38f, 7.4f, f, 5.72f, 8.0f, f, 5.72f, 9.6f, f, 5.75f, 12, LAWN ); Route( "No 3 hall, living, kitchen", 5.38f, 3.9f, f, 3.5f, 3.9f, f, 3.4f, 7.6f, f, 5.8f, 7.6f, f ); Route( "No 3 garage, kitchen", 8.6f, -3, .15f, 8.6f, 1, g, 9.4f, 4.6f, g, 9.42f, 7.2f, f );
	Route( "No 3 patio door", 3.24f, 7.8f, f, 3.24f, 9.6f, f, 3.24f, 11.4f, .24f ); Route( "No 3 stair, landing, bathroom", 5.44f, 1.5f, f, 6.46f, 1.5f, f, 6.46f, 6.22f, f2, 5.45f, 6.22f, f2, 5.45f, 7.6f, f2 ); Route( "No 3 bedroom 1", 5.4f, 6, f2, 5.36f, 3.72f, f2, 3, 3.7f, f2 ); Route( "No 3 bedroom 2", 5.36f, 5.4f, f2, 3, 5.4f, f2 ); Route( "No 3 bedroom 3", 5.36f, 3, f2, 5.4f, .9f, f2, 8.4f, .92f, f2 ); Route( "No 3 bedroom 4", 5.5f, 6.2f, f2, 8.6f, 6.2f, f2 );
}
Close();

// ================================================================ 5. Brick house under renovation
Open( "House 5 (renovation)", new Vector3( -836, 442.5f, 75 ), 180 );
{
	float f = FF, fc = f + 2.7f, f2 = f + 3.0f, c2 = f2 + 2.6f, p = c2 + .12f, W = 9.6f, D = 8.6f, k = .7f, zt = p + .17f;
	Hole( "F", true, 0, .2f, 1.0f, 2.1f, f, f + 2.12f, 1, 1, "wooden_door_01a", null, 170 ); foreach ( float x in new[] { 3.5f, 6.8f } ) { Hole( "W", true, 0, .2f, x, x + 1.7f, f + .7f, f + 2.2f, 2 ); Hole( "W", true, 0, .2f, x, x + 1.7f, f2 + .7f, f2 + 2.1f, 2 ); } Hole( "W", true, 0, .2f, 1.1f, 1.9f, f2 + .7f, f2 + 2.1f );
	Hole( "S", true, D, D - .2f, 5, 7.6f, f, f + 2.12f ); Hole( "W", true, D, D - .2f, 1.9f, 3.3f, f + 1.05f, f + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 1.9f, 3.3f, f2 + .8f, f2 + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 6.2f, 7.8f, f2 + .8f, f2 + 2.1f, 2 ); Hole( "F", true, D, D - .2f, 8.1f, 9.2f, f, f + 2.12f, 1, 1, "wooden_door_01a" );
	float px0 = 7.5f, py0 = 3.2f, py1 = 5.3f, da = 3.55f, db = 4.6f; Hole( "X", false, px0, px0 + .12f, da, db, f, f + 2.1f ); Fit( true );
	Room( .2f, .2f, 9.4f, 8.4f, f, 2.7f, "bare", "conc", null ); Room( .2f, .2f, 9.4f, 8.4f, f2, 2.6f, "bare", null ); Stair( .2f, 1.25f, 2.2f, f, f2, fc, 17, .25f, 1, "natural" ); Well( .2f, 1.25f, 1.95f, 6.2f, fc, f2, 1, "bare" ); Sheet( "ceiling", PL, false, fc, .2f, 9.4f, .2f, 8.4f, .2f, 1.25f, 1.95f, 6.2f ); Sheet( "ply", OAK, true, f2, .2f, 9.4f, .2f, 8.4f, .2f, 1.25f, 1.95f, 6.2f );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D), (false, W, 1, 0f, D) } ) Skin( "old", BRICK_B, "flat", ax, c, n, a, b, 0, p ); foreach ( var (c, n) in new[] { (0f, -1), (W, 1) } ) Skin( "old", BRICK_B, "flat", false, c, n, 0, D, p, p + k * D / 2, (0, D, p, k * D / 2) );
	GableX( "roofB", 0, W, 0, D, p, k, .35f, .2f, .25f ); Chimney( BRICK_B, 8.3f, 9.3f, 3.9f, 4.7f, p + 2.2f, p + 4 );
	// blue sheet lashed over the stripped part of the front slope
	Slope( "tarp", PL, 0, 0, 0, 1, zt + .035f, k, 2.6f, .3f, 6.4f, .3f, 6.4f, 3.9f, 2.6f, 3.9f ); In( "ply", () => { foreach ( float x in new[] { 2.7f, 3.9f, 5.1f, 6.3f } ) Cap( FW, V3( x, .3f, zt + .06f + k * .3f ), V3( x, 3.9f, zt + .06f + k * 3.9f ), .05f, .03f ); } );
	Stoop( .75f, 2.2f, 0, -1, 1.1f ); Stoop( 7.9f, 9.4f, D, 1, .9f ); Slab( "walk", SLAB, 4.8f, 7.8f, D, D + .8f, 0, f ); Steps( 4.8f, 7.8f, D + .8f, f, LAWN, 1 );
	// the bricked-off pantry (the secret): its door is one of several identical plywood sheets
	foreach ( var (ax, c, n, a, b) in new[] { (false, px0, -1, py0, py1), (true, py0, -1, px0, 9.4f), (true, py1, 1, px0, 9.4f) } ) Skin( "bare", BRICK_B, "flat", ax, c, n, a, b, f, fc ); Room( px0 + .12f, py0 + .12f, 9.395f, py1 - .12f, f, 2.7f, "wTerra", null, null ); In( "bare", () => { Bx( CC, px0, px0 + .12f, da - .02f, da, f, f + 2.1f ); Bx( CC, px0, px0 + .12f, db, db + .02f, f, f + 2.1f ); Bx( CC, px0, px0 + .12f, da, db, f + 2.1f, f + 2.12f ); } );
	{
		var leaf = P( "wooden_door_01b", px0 + .08f, da + .025f, f + .01f, 180 ); leaf.Name = "Loose plywood sheet"; leaf.WorldScale = new Vector3( 1, (db - da - .05f) / 1.2f, 2.07f / 2.743f ); foreach ( var c in leaf.Components.GetAll<ModelCollider>() ) c.Static = false;
		var h = leaf.Components.Create<Sandbox.Mapping.Door>(); h.TargetAngle = -95; h.OpenAwayFromPlayer = false; h.AutoClose = false; doorCount++; Bx( FW, px0 - .018f, px0 + .045f, da + .012f, db - .012f, f + .012f, f + 2.09f ); for ( int i = 0; i < faces.Count; i++ ) faces[i] = (faces[i].m, faces[i].p.Select( T ).ToArray(), faces[i].uv); var skin = Flush( "ply", leaf, false, 0, styles["ply"].tint ).GameObject; skin.WorldRotation = Rotation.Identity; skin.WorldScale = 1;
	}
	// what the street hid behind it: a shelf of tins, a cash box, a chair and a lamp
	In( "natural", () => { for ( int i = 0; i < 4; i++ ) Bx( DARKWD, 9.1f, 9.39f, 3.36f, 5.14f, f + .45f + i * .45f, f + .48f + i * .45f ); foreach ( float y in new[] { 3.33f, 5.13f } ) Bx( DARKWD, 9.1f, 9.39f, y, y + .04f, f, f + 1.9f ); } ); for ( int i = 0; i < 15; i++ ) { float y = 3.5f + i % 5 * .34f + R( -.05f, .05f ), z = f + .48f + i / 5 * .45f, h = R( .14f, .24f ); In( five[rnd.Next( 5 )], () => { var c = Enumerable.Range( 0, 6 ).Select( q => new Vector2( MathF.Cos( q * 1.0472f ), MathF.Sin( q * 1.0472f ) ) * .065f ).ToArray(); Extrude( PL, c, V3( 9.24f, y, z ), V3( 9.24f, y, z + h ), Vector3.Forward ); Face( PL, c.Select( q => V3( 9.24f + q.x, y + q.y, z + h ) ).ToArray() ); } ); }
	P( CHAIR, 8.0f, 4.93f, f, -90, .85f ); P( "storage_box_01", 8.7f, 4.95f, f, 5 ); P( DLAMP, 9.24f, 4.6f, f + 1.83f, 180, .9f, false ); Glow( 8.5f, 4.4f, f + 2.1f, 3, .9f );
	{ var o = new GameObject( true, "Pantry note" ); o.Parent = home; o.WorldPosition = T( V3( 8.3f, py1 - .125f, f + 1.6f ) ) * U; o.WorldRotation = Rotation.FromYaw( 90 + yaw ); var t = o.Components.Create<TextRenderer>(); t.Text = "STREET FUND, 1961\nTAKE WHAT YOU NEED.\nLEAVE WHAT YOU CAN.\nTELL NO ONE."; t.FontSize = 64; t.Scale = .07f; t.Color = new Color( .16f, .1f, .08f ); }
	In( "ply", () => { Bx( FW, px0 - .018f, px0, db + .02f, py1 - .02f, f + .01f, f + 2.09f ); Bx( FW, px0 + .1f, px0 + 1.3f, py0 - .018f, py0, f + .01f, f + 2.09f ); Bx( FW, 9.36f, 9.4f, .6f, 1.8f, f + .01f, f + 2.09f ); Bx( FW, 9.36f, 9.4f, 1.82f, 3.0f, f + .01f, f + 2.09f ); Bx( FW, 6.75f, 8.55f, -.045f, -.025f, f2 + .65f, f2 + 2.15f ); } );   // boards on the walls and over one upper window
	// steel beam on props where the middle wall was taken out, timber studs upstairs
	In( "red", () => IBeam( PL, V3( 1.4f, 4.3f, fc - .11f ), V3( 7.5f, 4.3f, fc - .11f ), Vector3.Up, .2f, .15f ) ); foreach ( float x in new[] { 2.9f, 4.4f, 5.9f } ) { Tube( V3( x, 4.3f, f + .01f ), V3( x, 4.3f, f + 1.4f ), .035f, "tube", 8 ); Tube( V3( x, 4.3f, f + 1.4f ), V3( x, 4.3f, fc - .22f ), .026f, "tube", 8 ); In( "tube", () => { Bx( PL, x - .08f, x + .08f, 4.22f, 4.38f, f, f + .01f ); Bx( PL, x - .08f, x + .08f, 4.22f, 4.38f, fc - .22f, fc - .21f ); Bx( PL, x - .1f, x + .1f, 4.29f, 4.31f, f + 1.36f, f + 1.4f ); } ); }
	void Studs( bool ax, float c, float a, float b, float d0, float d1 ) => In( "ply", () => { void Q( float s0, float s1, float z0, float z1 ) { if ( s1 - s0 < .02f ) return; if ( ax ) Bx( FW, s0, s1, c - .045f, c + .045f, z0, z1 ); else Bx( FW, c - .045f, c + .045f, s0, s1, z0, z1 ); } Q( a, b, c2 - .045f, c2 ); Q( a, d0, f2, f2 + .045f ); Q( d1, b, f2, f2 + .045f ); for ( float s = a; s < b; s += .45f ) if ( s + .045f < d0 || s > d1 ) Q( s, s + .045f, f2 + .045f, c2 - .045f ); Q( d0 - .045f, d0, f2, c2 - .045f ); Q( d1, d1 + .045f, f2, c2 - .045f ); Q( d0, d1, f2 + 2.1f, f2 + 2.15f ); Q( a, d0, f2 + 1.25f, f2 + 1.295f ); Q( d1, b, f2 + 1.25f, f2 + 1.295f ); } );
	Studs( false, 2.5f, .2f, 8.4f, 6.6f, 7.8f ); Studs( true, 4.6f, 2.55f, 9.4f, 3.2f, 4.4f ); In( "wWhite", () => Bx( PL, 6, 9.4f, 4.645f, 4.66f, f2 + .02f, c2 - .02f ) );
	// scaffold across the front: two boarded lifts, guard rails, a ladder
	float[] sx = { -.35f, 2.5f, 5.0f, 7.5f, 9.95f }; float l1 = f + 2.55f, l2 = f2 + 2.0f; foreach ( float x in sx ) { foreach ( float y in new[] { -.45f, -1.45f } ) { Tube( V3( x, y, .15f ), V3( x, y, l2 + 1.15f ) ); Slab( "ply", FW, x - .11f, x + .11f, y - .11f, y + .11f, .1f, .15f ); } foreach ( float z in new[] { l1 - .08f, l2 - .08f } ) Tube( V3( x, -.2f, z ), V3( x, -1.6f, z ) ); }
	foreach ( float y in new[] { -.45f, -1.45f } ) foreach ( float z in new[] { l1 - .13f, l2 - .13f } ) Tube( V3( -.6f, y, z ), V3( 10.2f, y, z ) ); foreach ( float z in new[] { l1 + .5f, l1 + 1, l2 + .5f, l2 + 1 } ) Tube( V3( -.6f, -1.48f, z ), V3( 10.2f, -1.48f, z ) ); Tube( V3( 2.5f, -1.52f, .3f ), V3( 5, -1.52f, l1 ) ); Tube( V3( 7.5f, -1.52f, l1 ), V3( 5, -1.52f, l2 ) );
	In( "ply", () => { foreach ( float z in new[] { l1, l2 } ) { for ( int i = 0; i < 4; i++ ) Bx( FW, -.55f, 10.15f, -1.42f + i * .235f, -1.42f + i * .235f + .225f, z - .055f, z - .017f ); Bx( FW, -.55f, 10.15f, -1.46f, -1.43f, z - .02f, z + .15f ); } } );
	In( "steel", () => { float lx = 9.2f; foreach ( float q in new[] { -.2f, .2f } ) Cap( GALV, V3( lx + q, -2.4f, .12f ), V3( lx + q, -1.56f, l1 + 1 ), .035f, .07f ); for ( int i = 1; i < 14; i++ ) { float t = i / 14f; Cap( GALV, V3( lx - .2f, -2.4f + .84f * t, .12f + (l1 + .88f) * t ), V3( lx + .2f, -2.4f + .84f * t, .12f + (l1 + .88f) * t ), .025f, .025f ); } } );
	// materials and tools
	P( "plywood_stack", 5.6f, 1.3f, f, 0 ); P( "step_ladder_02", 1.9f, 7.7f, f, 30 ); P( "paint_can", 3.0f, 6.9f, f, 0 ); P( "paint_can", 3.25f, 7.1f, f, 40 ); P( "bulkbaga2", 3.3f, 11.9f, LAWN, 10 ); P( "bulkbaga2", 4.7f, 12, LAWN, 80 ); P( MIXER, 10.9f, 10.8f, LAWN, 200 ); P( "wheelbarrow", 3.6f, -3.0f, LAWN, 15 ); P( "brick_group_01", 5.4f, -3.1f, LAWN, 0 ); P( "brick_scatter_01", 5.0f, -2.2f, LAWN, 0, 1, false ); P( "pipe_stack", 9.0f, 15f, LAWN, 0 ); P( PALLET, 1.3f, 11.6f, LAWN, 5 ); P( "constructionzonesign", 2.9f, -4.6f, LAWN, -90, 1, false ); P( "step_ladder_02", 6.1f, 7.6f, f2, 100 ); P( "plywood_stack", 7.9f, 6.6f, f2, 90 );
	In( "wWhite", () => { for ( int i = 0; i < 7; i++ ) Bx( PL, 3.2f + i * .02f, 5.6f + i * .02f, 7.0f, 8.2f, f2 + i * .014f, f2 + (i + 1) * .014f ); } );   // plasterboard pile
	In( "wire", () => { foreach ( var (x, y, z) in new[] { (4.4f, 2.4f, fc), (4.4f, 6.4f, fc), (1.8f, 7.4f, c2), (5.6f, 2.4f, c2), (5.6f, 6.6f, c2) } ) Bx( PL, x - .006f, x + .006f, y - .006f, y + .006f, z - .35f, z ); } ); In( "lamp", () => { foreach ( var (x, y, z) in new[] { (4.4f, 2.4f, fc), (4.4f, 6.4f, fc), (1.8f, 7.4f, c2), (5.6f, 2.4f, c2), (5.6f, 6.6f, c2) } ) Soft( x - .045f, x + .045f, y - .045f, y + .045f, z - .46f, z - .35f, .03f ); } ); Glow( 4.4f, 3.2f, fc - .55f, 9, 1.6f ); Glow( 5.2f, 4.2f, c2 - .5f, 9, 1.6f );
	Route( "No 5 front door, ground floor, back door", 1.5f, -4, LAWN, 1.5f, -.6f, f, 1.58f, 1.2f, f, 3.4f, 3, f, 3.65f, 5, f, 6, 6.6f, f, 8.65f, 7.3f, f, 8.65f, 9, f, 8.65f, 11.5f, LAWN ); Route( "No 5 stair, studs, front room", 2, 1.7f, f, .72f, 1.7f, f, .72f, 6.8f, f2, 1.8f, 7.2f, f2, 3.4f, 7.2f, f2, 3.8f, 6.1f, f2, 3.8f, 3, f2, 6.4f, 2.6f, f2 );
	Route( "No 5 patio door", 6.99f, 7.2f, f, 6.99f, 9, f, 6.99f, 11, LAWN ); Route( "No 5 hidden pantry (open door)", 6.9f, 4.08f, f, 8.4f, 4.12f, f );
}
Close();

// ================================================================ 6. Corner shop with a flat above
Open( "Corner shop", new Vector3( -799, 446, 75 ), 180 );
{
	float f = .2f, fc = f + 3, f2 = f + 3.2f, c2 = f2 + 2.6f, p = c2 + .12f, W = 10, D = 10.4f, rise = 3.2f / 18; trim = "navy";
	Hole( "F", true, 0, .2f, 3.85f, 5.05f, f, f + 2.2f, 1, 0, "wooden_door_01e", null, 90, new Color( .13f, .17f, .24f ) ); Hole( "W", true, 0, .2f, .7f, 3.5f, f + .55f, f + 2.45f, 2, 0, "fixed" ); Hole( "W", true, 0, .2f, 5.4f, 8.0f, f + .55f, f + 2.45f, 2, 0, "fixed" ); Hole( "F", true, 0, .2f, 8.67f, 9.73f, f, f + 2.2f, 1, 0, "wooden_door_01b", null, 90, new Color( .42f, .11f, .09f ) ); Fit( true ); trim = "white";
	Hole( "F", true, D, D - .2f, 1.0f, 2.2f, f, f + 2.2f, 1, 0, "wooden_door_01a" ); Hole( "W", true, D, D - .2f, 6.6f, 7.8f, f + 1.3f, f + 2.2f, 2 ); Hole( "D", true, 7, 7.12f, 4.1f, 5.15f, f, f + 2.1f, 1, 0, "wooden_door_01a" ); Hole( "D", false, 5.4f, 5.52f, 7.9f, 8.95f, f, f + 2.1f, 1, 0, "wooden_door_01a" );
	foreach ( float x in new[] { .9f, 3.3f, 5.7f } ) Hole( "W", true, 0, .2f, x, x + 1.3f, f2 + .7f, f2 + 2.1f, 1, 0, null, null ); Hole( "W", true, 0, .2f, 8.1f, 9.3f, f2 + .7f, f2 + 2.1f ); Hole( "W", true, D, D - .2f, 1.3f, 3, f2 + .8f, f2 + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 5, 6.4f, f2 + 1.05f, f2 + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 8.2f, 8.9f, f2 + 1.4f, f2 + 2.1f ); Hole( "W", false, 0, .2f, 1.7f, 3, f2 + .7f, f2 + 2.1f );
	Hole( "D", false, 7.3f, 7.18f, 3.2f, 4.25f, f2, f2 + 2.1f ); Hole( "D", true, 4.6f, 4.72f, 2.9f, 3.95f, f2, f2 + 2.1f, 1, 1 ); Hole( "O", true, 4.6f, 4.72f, 5.2f, 6.5f, f2, f2 + 2.1f ); Hole( "D", true, 7.1f, 7.22f, 7.5f, 8.55f, f2, f2 + 2.1f ); Fit( true );
	Room( .2f, .2f, 8.48f, 7, f, 3, "wWhite", "tile" ); Room( 8.6f, .2f, 9.8f, 7, f, 3, "wSand", "tile", null ); Room( .2f, 7.12f, 5.4f, 10.2f, f, 3, "wGrey", "conc" ); Room( 5.52f, 7.12f, 9.8f, 10.2f, f, 3, "wWarm", "carpetB" );
	Room( 7.3f, .2f, 9.8f, 7.1f, f2, 2.6f, "wSand", null ); Room( .2f, .2f, 7.18f, 4.6f, f2, 2.6f, "wWhite", "oak" ); Room( .2f, 4.72f, 4.2f, 10.2f, f2, 2.6f, "wBlue", "carpet" ); Room( 4.32f, 4.72f, 7.18f, 10.2f, f2, 2.6f, "wWhite", "tile" ); Room( 7.3f, 7.22f, 9.8f, 10.2f, f2, 2.6f, "tile", "tile" );
	// enclosed stair to the flat
	In( "wSand", () => { for ( int i = 0; i < 17; i++ ) Bx( PL, 8.601f, 9.799f, 1.7f + i * .25f, 1.95f + i * .25f, f, f + (i + 1) * rise - .03f ); } ); In( "natural", () => { for ( int i = 0; i < 17; i++ ) Bx( OAK, 8.6f, 9.8f, 1.675f + i * .25f, 1.95f + i * .25f, f + (i + 1) * rise - .03f, f + (i + 1) * rise ); Cap( DARKWD, V3( 9.75f, 1.7f, f + 1.05f ), V3( 9.75f, 5.7f, f + 1.05f + 16 * rise ), .045f, .05f ); } );
	Well( 8.6f, 9.8f, 1.45f, 5.95f, fc, f2, -1, "wSand" ); Sheet( "ceiling", PL, false, fc, 8.6f, 9.8f, .2f, 7, 8.6f, 9.8f, 1.45f, 5.95f ); Sheet( "natural", OAK, true, f2, 7.3f, 9.8f, .2f, 7.1f, 8.6f, 9.8f, 1.45f, 5.95f );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D), (false, W, 1, 0f, D) } ) { Skin( "natural", BRICK_B, "flat", ax, c, n, a, b, 0, p ); In( "kerb", () => Wb( CC, ax, c, n, a, b, 0, .06f, p - .2f, p - .05f ) ); }
	In( "natural", () => { Bx( BRICK_B, 0, W, 0, .25f, p, p + .65f ); Bx( BRICK_B, 0, W, D - .25f, D, p, p + .65f ); Bx( BRICK_B, 0, .25f, .25f, D - .25f, p, p + .65f ); Bx( BRICK_B, W - .25f, W, .25f, D - .25f, p, p + .65f ); } ); In( "kerb", () => { Bx( CC, -.05f, W + .05f, -.05f, .3f, p + .65f, p + .73f ); Bx( CC, -.05f, W + .05f, D - .3f, D + .05f, p + .65f, p + .73f ); Bx( CC, -.05f, .3f, .3f, D - .3f, p + .65f, p + .73f ); Bx( CC, W - .3f, W + .05f, .3f, D - .3f, p + .65f, p + .73f ); } );
	In( "roofB", () => Quad( FLATROOF, V3( .25f, .25f, p + .06f ), V3( W - .25f, .25f, p + .06f ), V3( W - .25f, D - .25f, p + .06f ), V3( .25f, D - .25f, p + .06f ) ) ); Chimney( BRICK_B, 9.1f, 9.75f, 7.2f, 8.2f, p, p + 1.6f );
	// timber shopfront, fascia and awning
	In( "navy", () => { foreach ( var (a, b) in new[] { (.02f, .6f), (3.55f, 3.78f), (5.12f, 5.35f), (8.05f, 8.6f) } ) { Bx( WD, a, b, -.07f, 0, 0, f + 2.6f ); Bx( WD, a + .05f, b - .05f, -.09f, -.07f, f + .1f, f + 2.45f ); } foreach ( var (a, b) in new[] { (.6f, 3.55f), (5.35f, 8.05f) } ) { Bx( WD, a, b, -.04f, 0, 0, f + .46f ); Bx( WD, a + .1f, b - .1f, -.055f, -.04f, f, f + .38f ); } Bx( WD, 3.78f, 5.12f, -.04f, 0, f + 2.26f, f + 2.6f ); Bx( WD, 0, 8.6f, -.14f, 0, f + 2.6f, f + 3.1f ); Bx( WD, -.04f, 8.64f, -.24f, 0, f + 3.1f, f + 3.18f ); } ); In( "ochre", () => { Bx( PL, .15f, 8.45f, -.15f, -.14f, f + 2.66f, f + 2.68f ); Bx( PL, .15f, 8.45f, -.15f, -.14f, f + 3.02f, f + 3.04f ); } );
	int st = 0; for ( float x = .3f; x < 8.2f; x += .4f, st++ ) In( st % 2 == 0 ? "pk1" : "pk5", () => { float a = x, b = x + .4f; var q = new[] { V3( a, -1.35f, f + 2.22f ), V3( b, -1.35f, f + 2.22f ), V3( b, -.14f, f + 2.6f ), V3( a, -.14f, f + 2.6f ) }; Face( PL, q ); Face( PL, q.Reverse().ToArray() ); var v = new[] { V3( a, -1.35f, f + 2.08f ), V3( b, -1.35f, f + 2.08f ), V3( b, -1.35f, f + 2.22f ), V3( a, -1.35f, f + 2.22f ) }; Face( PL, v ); Face( PL, v.Reverse().ToArray() ); } ); foreach ( float x in new[] { .3f, 8.3f } ) Tube( V3( x, -.1f, f + 2.1f ), V3( x, -1.33f, f + 2.23f ), .014f );
	void Sign( string s, float x, float y, float z, float face, float size, Color c ) { var o = new GameObject( true, "Sign text" ); o.Parent = home; o.WorldPosition = T( V3( x, y, z ) ) * U; o.WorldRotation = Rotation.FromYaw( face + 180 + yaw ); var t = o.Components.Create<TextRenderer>(); t.Text = s; t.FontSize = 64; t.Scale = size; t.Color = c; } Sign( "BIRCH ROAD STORES", 4.3f, -.16f, f + 2.85f, -90, .16f, new Color( .96f, .86f, .6f ) );
	Slab( "walk", SLAB, 0, W, -.6f, 0, 0, f ); Slab( "walk", SLAB, .7f, 2.5f, D, D + .95f, 0, f ); Porch( 8.6f, 0, -90, f + .15f ); Porch( 2.5f, D, 90, f ); Meter( -.03f, 8.4f, 180, f );
	// shop fittings: counter by the door, wall shelves, two gondolas, freezer
	void Rack( bool ax, float c, int n, float a, float b, int rows, float h ) { In( "cabW", () => { Wb( WD, ax, c, n, a, b, 0, .03f, f, f + h ); foreach ( float s in new[] { a, b - .03f } ) Wb( WD, ax, c, n, s, s + .03f, .03f, .42f, f, f + h ); for ( int i = 0; i < rows; i++ ) Wb( WD, ax, c, n, a + .03f, b - .03f, .03f, .42f, f + .12f + i * (h - .1f) / rows, f + .15f + i * (h - .1f) / rows ); } );
		for ( int i = 0; i < rows; i++ ) for ( float s = a + .07f; s < b - .25f; ) { float w = R( .14f, .3f ), t = R( .14f, MathF.Min( .3f, (h - .1f) / rows - .06f ) ), z = f + .151f + i * (h - .1f) / rows; if ( rnd.Next( 9 ) > 0 ) In( five[rnd.Next( 5 )], () => Wb( PL, ax, c, n, s, s + w - .02f, R( .06f, .1f ), .38f, z, z + t ) ); s += w; } }
	Rack( false, .2f, 1, .5f, 6.8f, 5, 2 ); Rack( true, 7, -1, .8f, 3.9f, 5, 2 ); foreach ( int n in new[] { -1, 1 } ) Rack( false, 2.6f + (n > 0 ? 0 : 0), n, 2.6f, 5.2f, 4, 1.45f ); Rack( true, 7, -1, 5.4f, 8.3f, 5, 2 ); P( "chestfreezer", 7.95f, 4.9f, f, 180, .95f );
	In( "navy", () => { Bx( WD, 6.0f, 6.6f, 1.2f, 3.5f, f, f + .95f ); Bx( WD, 6.6f, 8.0f, 3.0f, 3.5f, f, f + .95f ); } ); In( "topB", () => { Bx( SLAB, 5.92f, 6.66f, 1.12f, 3.56f, f + .95f, f + 1 ); Bx( SLAB, 6.66f, 8.0f, 2.94f, 3.56f, f + .95f, f + 1 ); } ); In( "black", () => { Bx( PL, 6.1f, 6.5f, 2.2f, 2.6f, f + 1, f + 1.12f ); Cap( PL, V3( 6.42f, 2.4f, f + 1.1f ), V3( 6.46f, 2.4f, f + 1.4f ), .3f, .05f ); } ); Rack( false, 8.48f, -1, .5f, 2.7f, 5, 2 );
	for ( int i = 0; i < 7; i++ ) P( i % 3 == 0 ? CARTON : "cardboard_box", .7f + i % 4 * .72f, i < 4 ? 7.6f : 7.62f, f + (i < 4 ? 0 : .61f), i * 17, 1 ); P( "flourbag", 3.7f, 7.4f, f, 0 ); In( "natural", () => { } );
	P( WC, 9.2f, 9.6f, f, -90 ); P( SINK, 9.79f, 8.5f, f, 180, .8f ); var ds = P( TABLE, 7.7f, 9.7f, f, 90 ); ds.WorldScale = new Vector3( .7f, .8f, .8f ); P( OCHAIR, 7.8f, 9.0f, f, 90 ); P( MON, 7.7f, 9.85f, f + .755f, -90, 1, false );
	Units( "cabA", "top", false, 4.32f, 1, 7.2f, 9.2f, f2, 8.2f ); P( "old_cooker", 4.72f, 6.8f, f2, 0 ); Units( "cabA", "top", false, 4.32f, 1, 5.7f, 6.4f, f2 ); Splash( false, 4.32f, 1, 5.7f, 9.2f, f2 ); P( "fridge", 4.68f, 9.7f, f2, 0, .8f ); BathSet( 9.8f, -1, 7.22f, 10.2f, f2 );
	Bulb( 2.6f, 2, fc ); Bulb( 2.6f, 5.6f, fc ); Bulb( 6.2f, 2.4f, fc ); Bulb( 6.2f, 5.6f, fc ); Bulb( 2.8f, 8.6f, fc ); Bulb( 7.6f, 8.6f, fc ); Bulb( 9.2f, .9f, fc ); Bulb( 8, 3.4f, c2 ); Bulb( 3.6f, 2.4f, c2 ); Bulb( 2.2f, 7.4f, c2 ); Bulb( 5.8f, 7.4f, c2 ); Bulb( 8.5f, 8.6f, c2 );
	Glow( 4.5f, 2.6f, fc - .5f, 9, 1.7f ); Glow( 5.4f, 7.6f, fc - .5f, 7, 1.4f ); Glow( 7.9f, 3.4f, c2 - .4f, 7, 1.4f ); Glow( 3.9f, 4.9f, c2 - .4f, 9, 1.6f );
	Route( "Shop door, aisle, stock room, yard", 4.45f, -3, .15f, 4.45f, -.3f, f, 4.5f, 1.5f, f, 4.5f, 5.8f, f, 4.65f, 6.3f, f, 4.62f, 8.75f, f, 1.65f, 8.75f, f, 1.65f, 9.8f, f, 1.65f, 12, LAWN ); Route( "Shop stock room, office", 4.6f, 8.44f, f, 6.5f, 8.44f, f ); Route( "Shop left aisle", 4.5f, 1.98f, f, 1.6f, 2.0f, f, 1.4f, 2.4f, f, 1.4f, 5.9f, f );
	Route( "Flat door, stair, landing, living, bedroom", 9.2f, -3, .15f, 9.2f, 1.1f, f, 9.18f, 6.5f, f2, 7.95f, 6.5f, f2, 7.95f, 3.72f, f2, 5.8f, 3.7f, f2, 3.4f, 3.7f, f2, 3.42f, 6.4f, f2 ); Route( "Flat living, kitchen", 5.85f, 3.78f, f2, 5.85f, 9, f2 ); Route( "Flat bathroom", 7.95f, 6.5f, f2, 8.03f, 6.6f, f2, 8.05f, 8.2f, f2 );
}
Close();

// ================================================================ 7. Lock-up garages
Open( "Lock-up garages", new Vector3( -858, 438.5f, 75 ), 180 );
{
	float g = .17f, W = 13.55f, D = 6.2f, h = 2.45f, top = 2.75f; trim = "forest"; for ( int i = 0; i < 4; i++ ) Hole( "H", true, 0, .2f, .2f + i * 3.35f + .28f, .2f + i * 3.35f + 2.82f, g, 2.2f ); Fit( true ); trim = "white";
	for ( int i = 0; i < 4; i++ ) { float x = .2f + i * 3.35f; Room( x, .2f, x + 3.1f, D - .2f, g, h, "bare", "conc" ); Bulb( x + 1.55f, 4, g + h ); Route( "Lock-up " + (i + 1), x + 1.55f, -2, .15f, x + 1.55f, 4.5f, g ); } foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D), (false, W, 1, 0f, D) } ) Skin( "natural", BRICK_A, "flat", ax, c, n, a, b, 0, top );
	FlatRoof( 0, W, 0, D, top ); Glow( 6.8f, 3, g + 2, 9, 1.4f );
}
Close();

// ================================================================ street, plots, gardens and allotment (world x and y)
Open( "Street and gardens", new Vector3( 0, 0, 75 ), 0 );
{
	var roadDoc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ).RootElement.EnumerateArray().ToList();
	System.Text.Json.JsonElement Get( System.Text.Json.JsonElement e, string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
	int at0 = roadDoc.FindIndex( e => Get( e, "id" ).GetString() == "birch" ); var lane = Get( roadDoc[at0], "pts" ).EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).Where( q => q.x < -775 && q.y < 480 ).OrderBy( q => q.x ).ToArray(); float lift = at0 * .003f;
	float Yc( float x ) { if ( x <= lane[0].x ) return lane[0].y; for ( int i = 1; i < lane.Length; i++ ) if ( x <= lane[i].x ) return MathX.Lerp( lane[i - 1].y, lane[i].y, (x - lane[i - 1].x) / (lane[i].x - lane[i - 1].x) ); return lane[^1].y; }
	// point at offset o from the centre line, measured square to the road so that the bend keeps its width
	Vector3 V( float x, int s, float o, float z ) { float m = Yc( x + 1 ) - Yc( x - 1 ); var n = new Vector2( -m, 2 ).Normal; return new Vector3( x + s * o * n.x, Yc( x ) + s * o * n.y, z ); }
	void Up4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { if ( Vector3.Cross( b - a, d - a ).z < 0 ) Quad( m, d, c, b, a ); else Quad( m, a, b, c, d ); }
	void Side4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float ny ) { if ( Vector3.Cross( b - a, d - a ).y * ny < 0 ) Quad( m, d, c, b, a ); else Quad( m, a, b, c, d ); }
	const float E0 = -904; float[] E1 = { -799, -787 }; var cuts = new[] { new[] { (-823.4f, -820.2f), (-806.9f, -803.7f), (-833.4f, -830.1f), (-853.7f, -850.5f), (-888.9f, -885.7f) }, new[] { (-798.6f, -792.2f), (-826.8f, -823.5f), (-849.3f, -846.1f), (-868.4f, -861.2f) } };
	foreach ( int side in new[] { 0, 1 } )
	{
		int s = side == 0 ? 1 : -1; float Drop( float x ) { float k = 1; foreach ( var (a, b) in cuts[side] ) k = MathF.Min( k, Math.Clamp( MathF.Max( a - x, x - b ) / .7f, 0, 1 ) ); return k; }
		var xs = new List<float>(); for ( float x = E0; x <= E1[side] + .01f; x += 2 ) xs.Add( x ); xs.Add( E1[side] ); foreach ( var (a, b) in cuts[side] ) xs.AddRange( new[] { a - .7f, a, b, b + .7f } ); xs = xs.OrderBy( x => x ).ToList(); for ( int i = xs.Count - 1; i > 0; i-- ) if ( xs[i] - xs[i - 1] < .05f ) xs.RemoveAt( i );
		float far = side == 0 ? 491.4f : 419.4f, end = side == 0 ? 492.8f : 417.8f;
		for ( int i = 0; i + 1 < xs.Count; i++ )
		{
			float a = xs[i], b = xs[i + 1], ka = .035f + .115f * Drop( a ), kb = .035f + .115f * Drop( b ), g = lift + .004f; bool dr = Drop( (a + b) / 2 ) < .01f;
			In( "kerb", () => { Up4( CC, V( a, s, 3.55f, g ), V( b, s, 3.55f, g ), V( b, s, 4.0f, g + .006f ), V( a, s, 4.0f, g + .006f ) ); Side4( CC, V( a, s, 4.0f, -.1f ), V( b, s, 4.0f, -.1f ), V( b, s, 4.02f, kb ), V( a, s, 4.02f, ka ), -s ); Up4( CC, V( a, s, 4.02f, ka ), V( b, s, 4.02f, kb ), V( b, s, 4.17f, kb ), V( a, s, 4.17f, ka ) ); } );
			In( dr ? "drive" : "lawn", () => Up4( dr ? SLAB : GRASS, V( a, s, 4.17f, ka - .004f ), V( b, s, 4.17f, kb - .004f ), V( b, s, 5.35f, .146f ), V( a, s, 5.35f, .146f ) ) );
			In( "walk", () => { Up4( SLAB, V( a, s, 5.35f, .15f ), V( b, s, 5.35f, .15f ), V( b, s, 6.9f, .15f ), V( a, s, 6.9f, .15f ) ); Side4( SLAB, V( a, s, 6.9f, .05f ), V( b, s, 6.9f, .05f ), V( b, s, 6.9f, .15f ), V( a, s, 6.9f, .15f ), s ); } );
			var pa = V( a, s, 6.9f, LAWN ); var pb = V( b, s, 6.9f, LAWN ); In( "lawn", () => { for ( int j = 0; j < 6; j++ ) { float t0 = j / 6f, t1 = (j + 1f) / 6; Up4( GRASS, V3( pa.x, MathX.Lerp( pa.y, far, t0 ), LAWN ), V3( pb.x, MathX.Lerp( pb.y, far, t0 ), LAWN ), V3( pb.x, MathX.Lerp( pb.y, far, t1 ), LAWN ), V3( pa.x, MathX.Lerp( pa.y, far, t1 ), LAWN ) ); } Up4( GRASS, V3( pa.x, far, LAWN ), V3( pb.x, far, LAWN ), V3( pb.x, end, -.08f ), V3( pa.x, end, -.08f ) ); } );
		}
		In( "tyre", () => { for ( float x = E0 + 1.5f; x < E1[side]; x += 1.55f ) Up4( PL, V( x, s, 5.36f, .154f ), V( x + .014f, s, 5.36f, .154f ), V( x + .014f, s, 6.89f, .154f ), V( x, s, 6.89f, .154f ) ); } );
		In( "lawn", () => { foreach ( var (x, o) in new[] { (E0, -1.5f), (E1[side], 1.5f) } ) { var a = V( x, s, 6.9f, LAWN ); var b = V( x, s, 4.17f, .14f ); Up4( GRASS, a, V3( a.x, far, LAWN ), V3( a.x + o, far, -.08f ), V3( a.x + o, a.y, -.08f ) ); Up4( GRASS, a, b, V3( b.x + o, b.y, -.08f ), V3( a.x + o, a.y, -.08f ) ); } } );
	}
	// turning circle
	var hub = new Vector3( -911, Yc( -911 ), lift + .035f ); Vector3 Hq( int j, float r, float z ) => new( hub.x + MathF.Cos( j * MathF.PI / 16 ) * r, hub.y + MathF.Sin( j * MathF.PI / 16 ) * r, z );
	In( "natural", () => { for ( int i = 0; i < 32; i++ ) foreach ( var (r0, r1, z0, z1) in new[] { (.01f, 4f, hub.z + .03f, hub.z + .015f), (4f, 8.6f, hub.z + .015f, hub.z - .01f), (8.6f, 9.1f, hub.z - .01f, -.2f) } ) Up4( ASPH, Hq( i, r0, z0 ), Hq( i, r1, z1 ), Hq( i + 1, r1, z1 ), Hq( i + 1, r0, z0 ) ); } );
	In( "kerb", () => { for ( int i = 0; i < 32; i++ ) { if ( MathF.Cos( (i + .5f) * MathF.PI / 16 ) > .8f ) continue; Quad( CC, Hq( i, 8.6f, .15f ), Hq( i, 8.6f, -.1f ), Hq( i + 1, 8.6f, -.1f ), Hq( i + 1, 8.6f, .15f ) ); Up4( CC, Hq( i, 8.6f, .15f ), Hq( i, 8.76f, .15f ), Hq( i + 1, 8.76f, .15f ), Hq( i + 1, 8.6f, .15f ) ); Quad( CC, Hq( i, 8.76f, -.1f ), Hq( i, 8.76f, .15f ), Hq( i + 1, 8.76f, .15f ), Hq( i + 1, 8.76f, -.1f ) ); } } );
	// drives and paths, laid in jointed bays
	void Ramp( string key, string m, float x0, float x1, float ya, float za, float yb, float zb, float joint )
	{
		if ( yb < ya ) (ya, yb, za, zb) = (yb, ya, zb, za); int n = Math.Max( 1, (int)MathF.Round( (yb - ya) / joint ) );
		for ( int i = 0; i < n; i++ ) { float a = ya + (yb - ya) * i / n + .006f, b = ya + (yb - ya) * (i + 1) / n - .006f, z0 = MathX.Lerp( za, zb, i / (float)n ), z1 = MathX.Lerp( za, zb, (i + 1f) / n ); In( key, () => { Quad( m, new( x0, a, z0 ), new( x1, a, z0 ), new( x1, b, z1 ), new( x0, b, z1 ) ); Quad( m, new( x0, b, .02f ), new( x0, a, .02f ), new( x0, a, z0 ), new( x0, b, z1 ) ); Quad( m, new( x1, a, .02f ), new( x1, b, .02f ), new( x1, b, z1 ), new( x1, a, z0 ) ); Quad( m, new( x0, a, .02f ), new( x1, a, .02f ), new( x1, a, z0 ), new( x0, a, z0 ) ); Quad( m, new( x1, b, .02f ), new( x0, b, .02f ), new( x0, b, z1 ), new( x1, b, z1 ) ); } ); }
	}
	float N( float x ) => V( x, 1, 6.9f, 0 ).y - .01f; float S( float x ) => V( x, -1, 6.9f, 0 ).y + .01f;
	Ramp( "drive", SLAB, -823.2f, -820.4f, N( -822 ), .15f, 476.4f, .15f, 2.3f ); Ramp( "drive", SLAB, -806.7f, -803.9f, N( -805.3f ) + .25f, .15f, 476.4f, .15f, 2.3f ); Ramp( "drive", SLAB, -833.2f, -830.3f, N( -831.7f ), .15f, 468.5f, .25f, 2.2f ); Ramp( "drive", SLAB, -853.5f, -850.7f, N( -852 ), .15f, 478.5f, .2f, 2.3f );
	Ramp( "drive", SLAB, -826.6f, -823.7f, S( -825 ), .15f, 442, .2f, 2.2f ); Ramp( "drive", GRAV, -849.1f, -846.3f, S( -847.6f ), .15f, 433.4f, .15f, 20 ); Ramp( "asph", ASPH, -871.6f, -857.9f, S( -864 ), .15f, 438.5f, .17f, 20 );
	Ramp( "walk", CC, -818.65f, -817.25f, N( -818 ), .15f, 465.8f, .15f, .7f ); Ramp( "walk", CC, -809.75f, -808.35f, N( -809 ), .15f, 465.8f, .15f, .7f ); Ramp( "walk", CC, -839.4f, -838.0f, N( -838.7f ), .15f, 465.8f, .15f, .7f ); Ramp( "walk", CC, -862.3f, -860.8f, N( -861.5f ), .15f, 467.2f, .15f, .7f );
	Ramp( "walk", CC, -822.7f, -821.3f, S( -822 ), .15f, 443.3f, .15f, .7f ); Ramp( "walk", CC, -838.2f, -836.8f, S( -837.5f ), .15f, 443.8f, .15f, .7f );
	// shop front and side parking
	In( "walk", () => { for ( float x = -809; x < -798.9f; x += 1 ) Up4( CC, V3( x, 446.5f, .152f ), V3( x + 1, 446.5f, .152f ), V3( x + 1, S( x + 1 ) + .08f, .152f ), V3( x, S( x ) + .08f, .152f ) ); } );
	In( "asph", () => { for ( float x = -798; x < -786.1f; x += 1 ) { float b = MathF.Min( x + 1, -786 ); float Edge( float q ) { float best = 449; for ( float l = -803; l < -787; l += .25f ) { var e = V( l, -1, 6.9f, 0 ); if ( MathF.Abs( e.x - q ) < .3f ) best = e.y; } return best; } Up4( ASPH, V3( x, 437, .15f ), V3( b, 437, .15f ), V3( b, Edge( b ) + .06f, .15f ), V3( x, Edge( x ) + .06f, .15f ) ); } } );
	In( "kerb", () => { Bx( CC, -798, -786, 436.85f, 437, 0, .25f ); Bx( CC, -786, -785.85f, 436.85f, 452.6f, 0, .25f ); } ); In( "pk5", () => { foreach ( float x in new[] { -797.6f, -794.9f, -792.2f, -789.5f, -786.8f } ) Up4( PL, V3( x, 437.3f, .154f ), V3( x + .1f, 437.3f, .154f ), V3( x + .1f, 442.1f, .154f ), V3( x, 442.1f, .154f ) ); } );
	// concrete-post fencing with overlapped panels
	void Panels( float x0, float y0, float x1, float y1, float h = 1.75f )
	{
		var a = V3( x0, y0, .08f ); var d = V3( x1 - x0, y1 - y0, 0 ); float len = d.Length; d /= len; var sd = new Vector3( -d.y, d.x, 0 ); int n = Math.Max( 1, (int)MathF.Round( len / 1.9f ) ); float w = len / n;
		In( "post", () => { for ( int i = 0; i <= n; i++ ) { var c = a + d * (i * w); Cap( CC, c - Vector3.Up * .1f, c + Vector3.Up * (h + .07f), .1f, .1f ); } for ( int i = 0; i < n; i++ ) Cap( CC, a + d * (i * w + .05f) + Vector3.Up * .1f, a + d * (i * w + w - .05f) + Vector3.Up * .1f, .05f, .24f ); } );
		In( "fence", () => { for ( int i = 0; i < n; i++ ) { int fr = faces.Count; Vector3 l = a + d * (i * w + .05f), r = a + d * (i * w + w - .05f); int q = 9; float b0 = .23f, bh = (h - b0 - .04f) / q; for ( int j = 0; j < q; j++ ) { var z0 = Vector3.Up * (b0 + j * bh - .012f); var z1 = Vector3.Up * (b0 + (j + 1) * bh); Quad( FW, l - sd * .022f + z0, r - sd * .022f + z0, r - sd * .006f + z1, l - sd * .006f + z1 ); Quad( FW, r + sd * .022f + z0, l + sd * .022f + z0, l + sd * .006f + z1, r + sd * .006f + z1 ); } WUv( fr ); Cap( FW, l + Vector3.Up * h, r + Vector3.Up * h, .06f, .03f ); for ( int k = 0; k < 2; k++ ) { var c = Vector3.Lerp( l, r, .33f + k * .34f ); Cap( FW, c + Vector3.Up * b0, c + Vector3.Up * h, .05f, .05f ); } } } );
	}
	foreach ( var (a, b, c, d) in new[] { (-870f, 491f, -801.5f, 491f), (-801.6f, 468f, -801.6f, 491f), (-813.5f, 476.5f, -813.5f, 491f), (-825.4f, 468f, -825.4f, 491f), (-848.6f, 468f, -848.6f, 491f), (-870f, 468f, -870f, 491f), (-852f, 420f, -811.5f, 420f), (-811.7f, 420f, -811.7f, 441f), (-830.6f, 420f, -830.6f, 441f), (-852f, 420f, -852f, 441f) } ) { Panels( a, b, c, d ); cancellationToken.ThrowIfCancellationRequested(); }
	// low front walls with a coping, left open at drives and paths
	void Low( float x0, float x1, int s, string brick ) { int n = Math.Max( 1, (int)((x1 - x0) / 3) ); for ( int i = 0; i < n; i++ ) { float a = x0 + (x1 - x0) * i / n, b = x0 + (x1 - x0) * (i + 1) / n, y = V( (a + b) / 2, s, 7.15f, 0 ).y; Slab( "old", brick, a, b, y - .11f, y + .11f, 0, .66f ); Slab( "kerb", CC, a - .02f, b + .02f, y - .15f, y + .15f, .66f, .73f ); } foreach ( float x in new[] { x0, x1 } ) { float y = V( x, s, 7.15f, 0 ).y; Slab( "old", brick, x - .17f, x + .17f, y - .17f, y + .17f, 0, .86f ); Slab( "kerb", CC, x - .21f, x + .21f, y - .21f, y + .21f, .86f, .93f ); } }
	Low( -816.9f, -810.1f, 1, BRICK_B ); Low( -837.6f, -833.6f, 1, BRICK_A ); Low( -847.8f, -839.8f, 1, BRICK_A ); Low( -835.9f, -831.2f, -1, BRICK_B ); Low( -845.6f, -838.6f, -1, BRICK_B );
	Fence( -869.5f, N( -866 ) + .3f, -862.8f, N( -864 ) + .3f, .95f, "white" ); Fence( -860.3f, N( -858 ) + .3f, -854.2f, N( -855 ) + .3f, .95f, "white" ); foreach ( float x in new[] { -819.35f, -815.9f } ) P( "beech_hedge_40x128", x, S( x ) - .9f, LAWN, 90 );
	// allotment: gate, cinder path, dug plots, sheds, greenhouse
	Ramp( "walk", GRAV, -888.7f, -885.9f, N( -887 ), .15f, 489.5f, .14f, 30 ); foreach ( var (a, b, c, d) in new[] { (-902.5f, 462.4f, -889f, 462.4f), (-885.6f, 462.4f, -870.4f, 462.4f), (-902.5f, 462.4f, -902.5f, 490.6f), (-902.5f, 490.6f, -870.4f, 490.6f) } ) Fence( a, b, c, d, 1.05f, "fence" );
	void Plot( float x0, float x1, float y0, float y1, int crop )
	{
		In( "soil", () => { int n = (int)((x1 - x0) / .72f); float w = (x1 - x0) / n; for ( int i = 0; i < n; i++ ) { float a = x0 + i * w, b = a + w, m = (a + b) / 2; Up4( DIRT, V3( a, y0, .125f ), V3( m, y0, .25f ), V3( m, y1, .25f ), V3( a, y1, .125f ) ); Up4( DIRT, V3( m, y0, .25f ), V3( b, y0, .125f ), V3( b, y1, .125f ), V3( m, y1, .25f ) ); Side4( DIRT, V3( a, y0, .1f ), V3( b, y0, .1f ), V3( m, y0, .25f ), V3( m, y0, .25f ), -1 ); Side4( DIRT, V3( a, y1, .1f ), V3( b, y1, .1f ), V3( m, y1, .25f ), V3( m, y1, .25f ), 1 ); } } );
		int rows = (int)((x1 - x0) / .72f); float pw = (x1 - x0) / rows; for ( int i = 0; i < rows; i++ ) { float x = x0 + (i + .5f) * pw; if ( crop == 3 || (crop == 0 && i % 3 == 2) ) continue;
			if ( crop == 2 ) { for ( float y = y0 + .4f; y < y1 - .3f; y += .55f ) { int q = i % 2 == 0 ? 1 : -1; Tube( V3( x, y, .2f ), V3( x + q * pw / 2, y, 2.1f ), .012f, "ply", 4 ); In( "veg", () => { for ( int l = 0; l < 5; l++ ) { float t = .12f + l * .18f, r = R( .1f, .15f ), g = R( 0, 6 ); var c = V3( x + q * pw / 2 * t, y, .25f + 1.85f * t ); var u = V3( MathF.Cos( g ), MathF.Sin( g ), 0 ) * r; var w = V3( -MathF.Sin( g ) * .4f, MathF.Cos( g ) * .4f, -1 ) * r; var f = new[] { c - u * .1f - w * .2f, c + u * .6f, c + u * .15f + w * 1.4f, c - u * .65f + w * .1f }; Face( PL, f ); Face( PL, f.Reverse().ToArray() ); } } ); } if ( i % 2 == 0 ) Tube( V3( x + pw / 2, y0 + .3f, 2.06f ), V3( x + pw / 2, y1 - .3f, 2.06f ), .013f, "ply", 4 ); }
			else for ( float y = y0 + .4f; y < y1 - .2f; y += crop == 1 ? .55f : .42f ) In( "veg", () => { float r = crop == 1 ? R( .14f, .2f ) : R( .07f, .12f ), h = crop == 1 ? R( .1f, .16f ) : R( .2f, .3f ), g = R( 0, 1 ); for ( int l = 0; l < 5; l++ ) { float a = g + l * MathF.Tau / 5; var c = V3( x, y, .24f ); Vector3 L( float t, float q, float z ) => c + V3( MathF.Cos( a + t ) * r * q, MathF.Sin( a + t ) * r * q, h * z ); var f = new[] { c, L( -.62f, .8f, .7f ), L( 0, 1.25f, .75f ), L( .62f, .8f, .7f ) }; Face( PL, f ); Face( PL, f.Reverse().ToArray() ); } } ); }
	}
	Plot( -901, -896.7f, 464.5f, 473.5f, 1 ); Plot( -895.3f, -889.8f, 464.5f, 473.5f, 0 ); Plot( -884.8f, -879.8f, 464.5f, 473.5f, 2 ); Plot( -878.4f, -872, 464.5f, 473.5f, 1 ); Plot( -901, -896.7f, 476, 483, 3 ); Plot( -895.3f, -889.8f, 476, 482, 0 ); cancellationToken.ThrowIfCancellationRequested();
	void ShedHut( float x, float y, string paint )
	{   // 2.6 x 3.4 m timber hut, door on the -y side
		ops.Clear(); fitFrom = 0; float g = .22f, w = 2.6f, d = 3.4f, q = 2.35f, k = .45f; Hole( "F", true, y, y + .08f, x + .75f, x + 1.85f, g, g + 2.0f, 1, 0, "wooden_door_01a" ); Hole( "W", false, x + w, x + w - .08f, y + 1.2f, y + 2.1f, g + 1, g + 1.7f, 1, 0, "fixed" ); Fit( false ); Room( x + .08f, y + .08f, x + w - .08f, y + d - .08f, g, 2.1f, "natural", "oak" ); foreach ( var (ax, c, n, a, b) in new[] { (true, y, -1, x, x + w), (true, y + d, 1, x, x + w), (false, x, -1, y, y + d), (false, x + w, 1, y, y + d) } ) Skin( paint, FW, "lap", ax, c, n, a, b, .05f, q ); foreach ( var (c, n) in new[] { (y, -1), (y + d, 1) } ) Skin( paint, FW, "lap", true, c, n, x, x + w, q, q + k * w / 2, (x, x + w, q, k * w / 2) ); GableY( "roofB", x, x + w, y, y + d, q, k, .16f, .15f ); Slab( "walk", SLAB, x + .5f, x + 2.1f, y - .5f, y, 0, g ); Route( "Allotment hut " + paint, x + 1.3f, y - 2, LAWN, x + 1.3f, y - .25f, g, x + 1.32f, y + 2, g );
	}
	ShedHut( -900.6f, 486.2f, "cedar" ); ShedHut( -893.6f, 485.6f, "sage" ); ops.Clear(); fitFrom = 0;
	{   // greenhouse
		float x0 = -883.5f, x1 = -880.7f, y0 = 476.5f, y1 = 481.5f, h = 1.8f, xm = (x0 + x1) / 2, r = 2.65f; Slab( "old", BRICK_B, x0, x0 + .12f, y0, y1, 0, .5f ); Slab( "old", BRICK_B, x1 - .12f, x1, y0, y1, 0, .5f ); Slab( "old", BRICK_B, x0, x1, y1 - .12f, y1, 0, .5f ); foreach ( var (a, b) in new[] { (x0, xm - .55f), (xm + .55f, x1) } ) Slab( "old", BRICK_B, a, b, y0, y0 + .12f, 0, .5f ); Slab( "walk", CC, x0 + .12f, x1 - .12f, y0 - 1, y1 - .12f, 0, .15f );
		In( "steel", () => { void Q( Vector3 a, Vector3 b ) => Cap( GALV, a, b, .04f, .04f ); for ( int i = 0; i <= 5; i++ ) { float y = y0 + .03f + (y1 - y0 - .06f) * i / 5; Q( V3( x0 + .05f, y, .5f ), V3( x0 + .05f, y, h ) ); Q( V3( x1 - .05f, y, .5f ), V3( x1 - .05f, y, h ) ); Q( V3( x0 + .05f, y, h ), V3( xm, y, r ) ); Q( V3( xm, y, r ), V3( x1 - .05f, y, h ) ); } foreach ( var (x, z) in new[] { (x0 + .05f, h), (x1 - .05f, h), (xm, r) } ) Q( V3( x, y0, z ), V3( x, y1, z ) ); foreach ( float x in new[] { xm - .57f, xm + .57f } ) Q( V3( x, y0 + .03f, .1f ), V3( x, y0 + .03f, 2.28f ) ); Q( V3( xm - .57f, y0 + .03f, 2.26f ), V3( xm + .57f, y0 + .03f, 2.26f ) ); } );
		In( "glass", () => { int i = faces.Count; void Pane( params Vector3[] q ) { Face( GL, q ); Face( GL, q.Reverse().ToArray() ); } Pane( V3( x0 + .05f, y0, .5f ), V3( x0 + .05f, y1, .5f ), V3( x0 + .05f, y1, h ), V3( x0 + .05f, y0, h ) ); Pane( V3( x1 - .05f, y0, .5f ), V3( x1 - .05f, y1, .5f ), V3( x1 - .05f, y1, h ), V3( x1 - .05f, y0, h ) ); Pane( V3( x0 + .05f, y0, h ), V3( x0 + .05f, y1, h ), V3( xm, y1, r ), V3( xm, y0, r ) ); Pane( V3( x1 - .05f, y0, h ), V3( x1 - .05f, y1, h ), V3( xm, y1, r ), V3( xm, y0, r ) ); Pane( V3( x0, y1 - .05f, .5f ), V3( x1, y1 - .05f, .5f ), V3( x1, y1 - .05f, h ), V3( x0, y1 - .05f, h ) ); Pane( V3( x0, y1 - .05f, h ), V3( x1, y1 - .05f, h ), V3( xm, y1 - .05f, r ) ); foreach ( var (a, b) in new[] { (x0, xm - .57f), (xm + .57f, x1) } ) Pane( V3( a, y0 + .03f, .5f ), V3( b, y0 + .03f, .5f ), V3( b, y0 + .03f, h ), V3( a, y0 + .03f, h ) ); for ( ; i < faces.Count; i++ ) faces[i] = (GL, faces[i].p, faces[i].p.Select( ( _, j ) => new Vector2( .3f + .4f * (j is 1 or 2 ? 1 : 0), .3f + .4f * (j >= 2 ? 1 : 0) ) ).ToArray()); } );
		In( "natural", () => { Bx( FW, x0 + .15f, x0 + .7f, y0 + 1, y1 - .2f, .82f, .86f ); foreach ( float y in new[] { y0 + 1.1f, y0 + 2.9f, y1 - .35f } ) foreach ( float x in new[] { x0 + .17f, x0 + .63f } ) Bx( FW, x, x + .05f, y, y + .05f, .15f, .82f ); } ); In( "red", () => { for ( float y = y0 + 1.25f; y < y1 - .3f; y += .4f ) Extrude( CC, Enumerable.Range( 0, 8 ).Select( i => new Vector2( MathF.Cos( i * .785f ), MathF.Sin( i * .785f ) ) * .1f ).ToArray(), V3( x0 + .42f, y, .86f ), V3( x0 + .42f, y, 1.04f ), Vector3.Forward ); } ); for ( float y = y0 + 1.25f; y < y1 - .3f; y += .8f ) P( "grass_clump_b", x0 + .42f, y, 1.0f, R( 0, 360 ), .14f, false );
		Route( "Greenhouse", xm + .1f, 474.8f, LAWN, xm + .1f, y0 + .3f, .15f, xm + .35f, 480, .15f );
	}
	{   // scarecrow, compost bays, water tank, bench
		var c = V3( -892.5f, 469, 0 ); Tube( c + Vector3.Up * .2f, c + Vector3.Up * 1.75f, .03f, "ply" ); Tube( c + V3( -.7f, 0, 1.35f ), c + V3( .7f, 0, 1.35f ), .025f, "ply" ); In( "softR", () => { Soft( c.x - .22f, c.x + .22f, c.y - .12f, c.y + .12f, .75f, 1.45f, .08f ); Soft( c.x - .62f, c.x - .2f, c.y - .07f, c.y + .07f, 1.26f, 1.43f, .05f ); Soft( c.x + .2f, c.x + .62f, c.y - .07f, c.y + .07f, 1.26f, 1.43f, .05f ); } ); In( "straw", () => { Soft( c.x - .13f, c.x + .13f, c.y - .13f, c.y + .13f, 1.5f, 1.8f, .08f ); foreach ( int q in new[] { -1, 1 } ) for ( int i = 0; i < 4; i++ ) Cap( PL, c + V3( q * .6f, 0, 1.35f ), c + V3( q * .82f, -.06f + i * .04f, 1.3f + i * .03f ), .012f, .012f ); } ); In( "mulch", () => { Soft( c.x - .26f, c.x + .26f, c.y - .26f, c.y + .26f, 1.77f, 1.82f, .02f ); Soft( c.x - .14f, c.x + .14f, c.y - .14f, c.y + .14f, 1.8f, 1.98f, .05f ); } );
		In( "ply", () => { for ( int i = 0; i < 3; i++ ) { float x = -878.8f + i * 1.7f; Bx( FW, x, x + .06f, 487, 488.6f, .1f, 1 ); } for ( int j = 0; j < 6; j++ ) Bx( FW, -878.8f, -875.34f, 488.6f, 488.64f, .1f + j * .155f, .22f + j * .155f ); } ); In( "soil", () => { Soft( -878.7f, -877.15f, 487.1f, 488.55f, .05f, .7f, .3f ); Soft( -877, -875.45f, 487.1f, 488.55f, .05f, .45f, .2f ); } ); P( "ibc_water_tank", -873.2f, 487.5f, LAWN, 0 ); P( BENCH, -884.2f, 485.5f, LAWN, 180 ); P( "wheelbarrow", -891.3f, 474.75f, LAWN, 0 ); P( PALLET, -873, 484.6f, LAWN, 15 );
	}
	{ Slab( "post", CC, -889.6f, -889.4f, 461.75f, 461.95f, 0, 1.9f ); Slab( "post", CC, -892.1f, -891.9f, 461.75f, 461.95f, 0, 1.9f ); Slab( "forest", WD, -892.1f, -889.4f, 461.69f, 461.75f, 1.05f, 1.85f ); var o = new GameObject( true, "Allotment sign" ); o.Parent = home; o.WorldPosition = T( V3( -890.75f, 461.675f, 1.45f ) ) * U; o.WorldRotation = Rotation.FromYaw( 90 ); var t = o.Components.Create<TextRenderer>(); t.Text = "BIRCH ROAD\nALLOTMENTS"; t.FontSize = 64; t.Scale = .12f; t.Color = new Color( .95f, .92f, .8f ); }
	// street furniture
	foreach ( var (x, s) in new[] { (-828.3f, 1), (-857.5f, 1), (-894f, 1), (-812f, -1), (-842f, -1), (-876f, -1) } ) { var q = V( x, s, 4.75f, .14f ); P( "street_lamp_short", q.x, q.y, q.z, s > 0 ? -90 : 90, .85f ); }
	foreach ( var (x, s) in new[] { (-828.3f, 1), (-857.5f, 1), (-812f, -1), (-842f, -1) } ) { var q = V( x, s, 2.7f, 5.7f ); Glow( q.x, q.y, q.z, 13, 1.1f ); }
	float[] tp = { -800.5f, -829.5f, -853.6f, -880, -902 }; foreach ( float x in tp ) P( "telegraph_pole", x, S( x ) - .55f, .1f, 90 ); void Wire( Vector3 a, Vector3 b, float sag, int n = 8 ) => In( "wire", () => { Vector3 Q( int i ) { float t = i / (float)n; return Vector3.Lerp( a, b, t ) - Vector3.Up * sag * 4 * t * (1 - t); } for ( int i = 0; i < n; i++ ) Cap( PL, Q( i ), Q( i + 1 ), .014f, .014f ); } );
	for ( int i = 0; i + 1 < tp.Length; i++ ) foreach ( float d in new[] { -.24f, .24f } ) Wire( V3( tp[i], S( tp[i] ) - .55f + d, 7.75f ), V3( tp[i + 1], S( tp[i + 1] ) - .55f + d, 7.75f ), .8f ); foreach ( var (i, x, y, z) in new[] { (0, -809f, 467.4f, 5.6f), (1, -838f, 467.5f, 3.1f), (2, -861f, 467.2f, 2.9f), (1, -827f, 441.8f, 5.9f), (2, -845.8f, 442.4f, 6f) } ) Wire( V3( tp[i], S( tp[i] ) - .55f, 7.6f ), V3( x, y, z ), .3f, 6 );
	foreach ( var (x, s) in new[] { (-816.4f, 1), (-810.6f, 1), (-837.4f, 1), (-860, 1), (-820.7f, -1), (-839f, -1) } ) { var q = V( x, s, 4.65f, 0 ); Mailbox( q.x, q.y, s > 0 ? -90 : 90 ); } P( DEAD, -796.6f, V( -798.5f, 1, 4.9f, 0 ).y, .13f, 0, .9f );
	{ var q = V( -807.8f, -1, 4.85f, .14f ); P( "street_bin", q.x, q.y, .14f, 90 ); } P( "telephone_box_no_door", -810.2f, 446.6f, .14f, 90 ); P( "skip", -844.4f, 445.9f, .13f, 0 ); foreach ( var (x, y, t) in new[] { (-820.0f, 474, 180f), (-807.1f, 474, 0f), (-833.9f, 476.2f, 90f), (-854.4f, 477.2f, -90f), (-827.2f, 440.4f, 180f) } ) P( WBIN, x, y, .13f, t, .9f ); P( "metal_wheely_bin", -804.6f, 433.6f, .13f, -90 );
	P( "vista_car", -805.3f, 470.5f, .16f, 90 ); P( "vista_van", -790.9f, 440, .16f, -90 ); P( "vista_pickup", -847.7f, 437, .16f, -90 );
	// back yard paving behind the shop and small patios
	Ramp( "drive", SLAB, -808.8f, -799.2f, 427, .13f, 435.5f, .14f, 2.4f ); foreach ( var (a, b, c, d) in new[] { (-818.6f, -814.2f, 477.3f, 480.4f), (-812.8f, -808.6f, 477.3f, 480.4f), (-843.6f, -838.6f, 476.4f, 479.8f), (-864.6f, -859.6f, 477.8f, 480.6f) } ) Ramp( "walk", CC, a, b, c, .14f, d, .14f, 1 ); P( "bench_table_01", -841, 484, LAWN, 15 ); foreach ( var (x, y) in new[] { (-818.0f, 478.6f), (-817.9f, 479.8f) } ) P( PCHAIR, x, y, .15f, R( 0, 360 ) );
	{   // washing line at No 2, goal frames and bench on the green
		foreach ( float x in new[] { -823.6f, -815.4f } ) { Tube( V3( x, 486.5f, .05f ), V3( x, 486.5f, 2.05f ), .03f ); Tube( V3( x, 485.9f, 2 ), V3( x, 487.1f, 2 ), .02f ); } foreach ( float y in new[] { 486, 487f } ) Wire( V3( -823.6f, y, 2 ), V3( -815.4f, y, 2 ), .08f ); int w = 0; foreach ( var (x, l, h) in new[] { (-822.6f, .9f, .7f), (-821.4f, .5f, .75f), (-820.5f, 1.3f, .95f), (-818.7f, .7f, .6f) } ) In( new[] { "softW", "softB", "softG", "pk1" }[w++], () => { for ( int i = 0; i < 4; i++ ) { float a = x + l * i / 4, b = x + l * (i + 1) / 4, sa = i % 2 * .05f, sb = (i + 1) % 2 * .05f; var q = new[] { V3( a, 486 + sa, 1.93f - h ), V3( b, 486 + sb, 1.93f - h ), V3( b, 486, 1.93f ), V3( a, 486, 1.93f ) }; Face( PL, q ); Face( PL, q.Reverse().ToArray() ); } } );
		foreach ( float x in new[] { -901.5f, -878.5f } ) { foreach ( float y in new[] { 429f, 434 } ) Tube( V3( x, y, .05f ), V3( x, y, 2.1f ), .045f, "tube", 8 ); Tube( V3( x, 428.96f, 2.1f ), V3( x, 434.04f, 2.1f ), .045f, "tube", 8 ); } P( BENCH, -890, 444, LAWN, -90 ); P( PBIN, -887.6f, 444.2f, LAWN, -90 );
	}
	foreach ( var (id, x, y, s) in new[] { ("oak_tree_3", -803.5f, 486f, .7f), ("weed_tree_large", -827.8f, 486.5f, .8f), ("oak_tree_3", -845.5f, 488f, .75f), ("weed_tree_large", -866.8f, 487f, .85f), ("oak_tree_3", -814.5f, 424f, .8f), ("weed_tree_large", -828, 425f, .8f), ("oak_tree_3", -849, 424f, .8f), ("oak_tree_3", -882, 424f, .95f), ("weed_tree_large", -897, 424.5f, .9f), ("oak_tree_3", -900.5f, 443f, .8f), ("oak_tree_3", -876.5f, 443.5f, .7f), ("weed_tree_large", -789, 431, .9f), ("oak_tree_3", -856.5f, 427f, .75f) } ) P( id, x, y, .08f, R( 0, 360 ), s );
	foreach ( var (a, b, y) in new[] { (-812.9f, -803f, 489.6f), (-847.5f, -827f, 489.6f), (-868.5f, -850f, 489.6f), (-829.5f, -813f, 421.4f) } ) { Bed2D( a, b, y - .6f, y + .6f ); for ( float x = a + .9f; x < b - .5f; x += 3.1f ) { Shrub( x, y, .85f ); Flowers( x + 1.4f, y ); } } Bed2D( -816.6f, -813.4f, 462.9f, 463.8f ); foreach ( float x in new[] { -816, -814.9f, -813.9f } ) Flowers( x, 463.3f );
	// car-sized driving lines
	Route( "DRIVE No 2", -821.8f, 456, 0, -821.8f, 461, .15f, -821.8f, 473.5f, .15f ); Route( "DRIVE No 4 (car parked)", -805.3f, 456, 0, -805.3f, 466, .15f ); Route( "DRIVE No 6 to garage", -831.75f, 456, 0, -831.75f, 461, .15f, -831.75f, 471.9f, .25f ); Route( "DRIVE No 8 to garage", -852.1f, 456, 0, -852.1f, 461, .15f, -852.1f, 481.6f, .2f ); Route( "DRIVE No 3 to garage", -825.15f, 453, 0, -825.15f, 447, .15f, -825.15f, 439.2f, .2f ); Route( "DRIVE No 5 (pickup parked)", -847.7f, 453, 0, -847.7f, 442.6f, .15f );
	for ( int i = 0; i < 4; i++ ) { float x = -859.75f - i * 3.35f; Route( "DRIVE lock-up " + (i + 1), x, 445, .15f, x, 435.4f, .17f ); } Route( "DRIVE shop parking", -796.8f, 453.5f, 0, -793.4f, 447.5f, .15f, -793.55f, 440, .15f ); Route( "DRIVE allotment gate", -887.3f, 456, 0, -887.3f, 465, .15f, -887.3f, 485, .15f );
	foreach ( var (nm, sd, a, b) in new[] { ("North pavement", 1, -800f, -903f), ("South pavement", -1, -788.5f, -903f) } ) Route( nm, Enumerable.Range( 0, 36 ).Select( i => V( a + (b - a) * i / 35, sd, 6.05f, .15f ) ).SelectMany( v => new[] { v.x, v.y, v.z } ).ToArray() );
}
Close();

System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/birch_routes.json" ), System.Text.Json.JsonSerializer.Serialize( routes ) );
return new { faceTotal, doorCount, objects = root.GetAllObjects( true ).Count(), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
