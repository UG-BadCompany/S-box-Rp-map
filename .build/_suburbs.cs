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

#line 1 "suburbs.cs"
// Fernhollow: a short residential street. Three enterable houses, one vacant lot, street furniture and gardens.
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
await Models( "beech_hedge_40x32 weed_tree_small weed_tree_large wooden_door_01a wooden_door_01b wooden_door_01c wooden_door_01d wooden_door_01e wardrobe01 fridge old_cooker washingmachine microwave toaster cabinet_a3 modern_shelving_a6 modern_shelving_wall_b1 aircon electricalmeter consumerunit pendant_light sconce_wall_light switch double_socket_back_wall_socket satellite_dish2 bench_table_01 bench_plastic constructionzonesign beech_hedge_40x128 beech_bush_regular_small beech_bush_small beech_shrub_wide_small summer_flowers_01 summer_flowers_02 summer_flowers_03 grass_clump_a grass_clump_b tallgrass_c oak_tree_3 street_lamp_short telegraph_pole fence_panel_large fencing_feet plywood_stack pipe_stack wheelbarrow bulkbaga2 brick_group_01 vista_car vista_pickup toolchest books_x largesaucepan fryingpan chopping_board_01 storage_box_01 step_ladder_02 paint_can book_01 rake01".Replace( "books_x ", "" ) );
repeat[ROOF] = 1.9f; repeat[FLATROOF] = 2.4f; repeat[BRICK_A] = 2.5f; repeat[BRICK_B] = 2.5f; repeat[CC] = 2.6f; repeat[TL] = 1.7f; repeat[GRASS] = 3.6f; repeat[SLAB] = 2.2f; repeat[PL] = 1.1f; repeat[GALV] = 1.5f; repeat[OAK] = 2.6f; repeat[ASPH] = 4; repeat[PAVE] = 3;
var root = Root( "Fernhollow" ); var rnd = new Random( 71 ); float R( float a, float b ) => a + (float)rnd.NextDouble() * (b - a);

// ---- buckets: faces sharing a tint and collision setting become one mesh
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadows)>(); var buckets = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
void Style( string k, float r, float g, float b, bool solid = true, float smooth = 0, bool shadows = true ) => styles[k] = (new Color( r, g, b ), solid, smooth, shadows);
void In( string k, Action build ) { int i = faces.Count; build(); if ( !buckets.TryGetValue( k, out var l ) ) buckets[k] = l = new(); l.AddRange( faces.GetRange( i, faces.Count - i ).Select( f => k == "walk" && f.m == SLAB ? (CC, f.p, f.uv) : f ) ); faces.RemoveRange( i, faces.Count - i ); }
var ops = new List<(string kind, bool ax, float c0, float c1, float s0, float s1, float z0, float z1, int units, int hinge, string leaf, string drape, float swing, Color? paint)>();
int fitFrom = 0; Vector3 org = default; float yaw = 0; GameObject home = root;
Vector3 T( Vector3 v ) { float a = yaw * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return org + new Vector3( v.x * c - v.y * s, v.x * s + v.y * c, v.z ); }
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
GameObject P( string id, float x, float y, float z, float turn, float scale = 1, bool solid = true, Color? tint = null, Rotation? rot = null ) => Put( id, T( new Vector3( x, y, z ) ), turn + yaw, home, scale, rot is Rotation q ? Rotation.FromYaw( yaw ) * q : null, solid, tint );
void Light( float x, float y, float z, float metres, float power = 1 ) => Lamp( T( new Vector3( x, y, z ) ), metres, new Color( 1f, .86f, .68f ) * power, home );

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
				if ( butt && i > 0 ) In( bucket + "~", () => Put4( Wp( ax, c, n, la, .0232f, low ), Wp( ax, c, n, ra, .0232f, low ), Wp( ax, c, n, ra, .0225f, low + .011f ), Wp( ax, c, n, la, .0225f, low + .011f ), null ) );
			}
			foreach ( var o in cut ) if ( o.z0 <= a + .003f && o.z1 >= b - .003f ) { Piece( MathF.Min( o.s0, Hi( a ) ), MathF.Min( o.s0, Hi( b ) ) ); la = MathF.Max( la, o.s1 ); lb = MathF.Max( lb, o.s1 ); }
			Piece( Hi( a ), Hi( b ) );
		}
		if ( mode == "batten" ) for ( float s = s0 + .2f; s < s1 - .05f; s += .4f )
		{
			float z = z0, end = Top( s ) - .02f; foreach ( var o in cut.Where( o => s > o.s0 - .12f && s < o.s1 + .12f ).OrderBy( o => o.z0 ) ) { if ( o.z0 - .05f > z + .05f ) Wb( WD, ax, c, n, s - .025f, s + .025f, 0, .02f, z, MathF.Min( end, o.z0 - .05f ) ); z = o.z1 + .12f; }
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
			var u = Along( o.swing ); var at = Wp( o.ax, o.c0, n, hs, d, z0 + .014f ); var g = P( o.leaf, at.x, at.y, at.z, Turn( o.swing ), 1, true, o.kind == "F" ? o.paint : null ); g.WorldScale = new Vector3( 1, wide / 1.2f, (z1 - z0 - .045f) / 2.743f );
			foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; float rest = o.swing == 0 ? Turn( 95 ) - Turn( 0 ) : Turn( 0 ) - Turn( o.swing ); while ( rest > 180 ) rest -= 360; while ( rest < -180 ) rest += 360; var hinge = g.Components.Create<Sandbox.Mapping.Door>(); hinge.TargetAngle = rest; hinge.OpenAwayFromPlayer = false; hinge.AutoClose = false; doorCount++;
			var k = at + u * (wide - .08f) + Vector3.Up * .98f; var side = new Vector3( -u.y, u.x, 0 ); Cap( GALV, k - side * .075f, k + side * .075f, .02f, .02f ); foreach ( int q in new[] { -1, 1 } ) Cap( GALV, k + side * .072f * q, k + side * .072f * q - u * .11f, .018f, .022f );
			for ( int f = 0; f < faces.Count; f++ ) faces[f] = (faces[f].m, faces[f].p.Select( T ).ToArray(), faces[f].uv); var knob = Flush( "handle", g, false, 0, styles["handle"].tint ).GameObject; knob.WorldRotation = Rotation.Identity; knob.WorldScale = 1;
		}
		if ( o.kind == "S" ) { float m = (a + b) / 2; In( "steel", () => B( GALV, a, b, .03f, .15f, z0 + .012f, z0 + .03f ) ); Sash( a + .02f, m + .03f, .05f, z0 + .03f, z1 - .02f, .06f ); Sash( a + .1f, m + .1f, .1f, z0 + .03f, z1 - .02f, .06f ); }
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
	string wm = wall == "tile" ? TL : PL, wk = wall == "tile" ? "natural" : wall;
	foreach ( var (ax, c, n, s0, s1) in new[] { (true, y0, 1, x0, x1), (true, y1, -1, x0, x1), (false, x0, 1, y0, y1), (false, x1, -1, y0, y1) } )
	{
		Skin( wk, wm, "flat", ax, c, n, s0, s1, z, z + h ); float s = s0;
		void Skirt( float e ) { if ( e - s > .1f && floor != "conc" && wall != "tile" ) In( "white", () => { Wb( WD, ax, c, n, s, e, 0, .013f, z, z + .1f ); } ); }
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

// ================================================================ 1. Ranch, fully furnished
Open( "Ranch house 14", new Vector3( -826.5f, 576, 75 ), 0 );
{
	float f = FF, p = f + 2.72f, g = f - .2f, o = .6f, k = .42f, zt = p + .17f, ze = zt - k * o, yf = -2.75f;
	Hole( "W", true, 0, .2f, 6.4f, 9.4f, f + .65f, f + 2.1f, 3, 0, "grid", "curtA" ); Hole( "F", true, 0, .2f, 11, 12.1f, f, f + 2.12f, 1, 1, "wooden_door_01e", null, 100, new Color( .32f, .09f, .07f ) ); Hole( "W", true, 0, .2f, 1.5f, 3.5f, f + .8f, f + 2.1f, 2, 0, "grid", "curtB" );
	Hole( "G", true, -2.4f, -2.2f, 15.2f, 20, g, f + 2.05f ); Hole( "W", false, 0, .2f, 1.2f, 2.6f, f + 1.4f, f + 2.1f, 2 ); Hole( "W", false, 0, .2f, 5.2f, 6.3f, f + .8f, f + 2.1f, 1, 0, "grid", "curtB" );
	Hole( "W", true, 8.4f, 8.2f, 1.2f, 2.7f, f + .8f, f + 2.1f, 2, 0, "grid", "curtB" ); Hole( "W", true, 8.4f, 8.2f, 4.9f, 5.7f, f + 1.4f, f + 2.1f ); Hole( "S", true, 8.4f, 8.2f, 6.9f, 9.3f, f, f + 2.12f ); Hole( "W", true, 8.4f, 8.2f, 10.7f, 12.1f, f + 1.05f, f + 2.1f, 2 ); Hole( "F", true, 8.4f, 8.2f, 15.3f, 16.4f, f, f + 2.12f, 1, 0, "wooden_door_01a" );
	Hole( "W", false, 20.8f, 20.6f, 1, 2.2f, f + .9f, f + 2.1f ); Hole( "W", false, 20.8f, 20.6f, 6.4f, 7.4f, f + 1, f + 2.1f );
	Hole( "X", false, 5.26f, 5.26f, 3.66f, 4.76f, f, f + 2.6f ); Hole( "D", true, 3.66f, 3.54f, 3.9f, 5, f, f + 2.1f, 1, 1 ); Hole( "D", true, 4.76f, 4.88f, 2.6f, 3.7f, f, f + 2.1f, 1, 1 ); Hole( "D", true, 4.76f, 4.88f, 4.15f, 5.2f, f, f + 2.1f ); Hole( "D", false, 1.3f, 1.18f, 3.7f, 4.72f, f, f + 2.1f, 1, 0, "wooden_door_01d", null, 0 );
	Hole( "O", true, 4.76f, 4.88f, 7.4f, 10.4f, f, f + 2.25f ); Hole( "D", false, 14.3f, 14.6f, 5.9f, 7, f, f + 2.1f ); Hole( "D", true, 5.72f, 5.6f, 16.6f, 17.7f, f, f + 2.1f );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, 14.4f), (true, -2.4f, -1, 14.4f, 20.8f), (false, 14.4f, -1, -2.4f, 0f), (false, 0f, -1, 0f, 8.4f), (false, 20.8f, 1, -2.4f, 8.4f), (true, 8.4f, 1, 0f, 20.8f) } ) { Skin( "natural", BRICK_A, "flat", ax, c, n, a, b, 0, p ); In( "kerb", () => { foreach ( var (s0, s1) in ax && c == 0 ? new[] { (a, 10.4f), (12.7f, b) } : ax && c < 0 ? new[] { (a, 15.15f), (20.05f, b) } : ax ? new[] { (a, 6.8f), (9.6f, 15.1f), (16.6f, b) } : new[] { (a, b) } ) Wb( CC, ax, c, n, s0, s1, 0, .03f, .02f, f - .08f ); } ); }
	Skin( "cream", WD, "lap", true, -2.4f, -1, 14.4f, 20.8f, p, p + 1.344f, (14.4f, 20.8f, p, 1.344f) ); In( "white", () => { Bx( WD, 14.4f, 20.8f, -2.44f, -2.38f, p - .1f, p + .06f ); foreach ( float x in new[] { 17.3f, 17.9f } ) Bx( WD, x - .03f, x + .03f, -2.45f, -2.4f, p + .25f, p + .85f ); for ( int i = 0; i < 8; i++ ) Bx( WD, 17.33f, 17.87f, -2.445f, -2.4f, p + .27f + i * .073f, p + .31f + i * .073f ); } ); In( "black", () => Bx( PL, 17.3f, 17.9f, -2.428f, -2.4f, p + .25f, p + .85f ) );
	Room( 5.26f, .2f, 14.3f, 4.76f, f, 2.6f, "wWarm", "oak" ); Room( .2f, .2f, 5.14f, 3.54f, f, 2.6f, "wBlue", "carpet" ); Room( 1.3f, 3.66f, 5.26f, 4.76f, f, 2.6f, "wWarm", "oak" ); Room( .2f, 3.66f, 1.18f, 4.76f, f, 2.6f, "wWhite", "oak" ); Room( .2f, 4.88f, 3.94f, 8.2f, f, 2.6f, "wGreen", "carpetB" ); Room( 4.06f, 4.88f, 6.54f, 8.2f, f, 2.6f, "tile", "tile" );
	P( PIC1, 6.665f, 6.4f, f + 1.55f, 0, 1.1f, false ); Room( 6.66f, 4.88f, 14.3f, 8.2f, f, 2.6f, "wWarm", "tile" ); Room( 14.6f, 5.72f, 20.6f, 8.2f, f, 2.6f, "wWhite", "tile" ); Room( 14.6f, -2.2f, 20.6f, 5.6f, g, 2.8f, "wGrey", "conc" ); In( "walk", () => Bx( SLAB, 16.5f, 17.8f, 5.3f, 5.6f, g, g + .1f ) );
	Fit( true );
	// roof: hipped body, garage gable dying into the front slope
	Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, -o, -o, 14.4f, -o, 14.4f, 4.2f, 4.2f, 4.2f ); Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, 14.4f, 0, 20.8f, 0, 16.6f, 4.2f, 14.4f, 4.2f ); Slope( "roofA", ROOF, 0, 8.4f, 0, -1, zt, k, 20.8f + o, 8.4f + o, -o, 8.4f + o, 4.2f, 4.2f, 16.6f, 4.2f );
	Slope( "roofA", ROOF, 0, 0, 1, 0, zt, k, -o, 8.4f + o, -o, -o, 4.2f, 4.2f ); Slope( "roofA", ROOF, 20.8f, 0, -1, 0, zt, k, 20.8f + o, -o, 20.8f + o, 8.4f + o, 16.6f, 4.2f );
	Slope( "roofA", ROOF, 14.4f, 0, 1, 0, zt, k, 14.4f, yf, 17.6f, yf, 17.6f, 3.2f, 14.4f, 0 ); Slope( "roofA", ROOF, 14.4f, 0, 1, 0, zt, k, 14.4f - o, yf, 14.4f, yf, 14.4f, 0, 14.4f - o, 0 ); Slope( "roofA", ROOF, 20.8f, 0, -1, 0, zt, k, 17.6f, yf, 20.8f + o, yf, 20.8f + o, -o, 17.6f, 3.2f );
	Eave( true, 0, -1, -o, 14.4f - o, o, ze, -o, 14.4f, .25f, 10.1f ); Eave( false, 14.4f, -1, yf, -o, o, ze, -2.4f, -.02f ); Eave( false, 20.8f, 1, yf, 8.4f + o, o, ze, -2.4f, 8.4f, 5 ); Eave( true, 8.4f, 1, -o, 20.8f + o, o, ze, -o, 20.8f + o, .3f, 13.6f ); Eave( false, 0, -1, -o, 8.4f + o, o, ze, 0, 8.4f );
	Rake( new( 14.4f - o, yf, ze ), new( 17.6f, yf, zt + 1.344f ) ); Rake( new( 17.6f, yf, zt + 1.344f ), new( 20.8f + o, yf, ze ) );
	float zr = zt + k * 4.2f; Ridge( "roofA", new( 4.2f, 4.2f, zr ), new( 16.6f, 4.2f, zr ), k ); Ridge( "roofA", new( 17.6f, yf, zt + 1.344f ), new( 17.6f, 3.2f, zt + 1.344f ), k ); foreach ( var (a, b) in new[] { (new Vector3( -o, -o, ze ), new Vector3( 4.2f, 4.2f, zr )), (new Vector3( -o, 8.4f + o, ze ), new Vector3( 4.2f, 4.2f, zr )), (new Vector3( 20.8f + o, 8.4f + o, ze ), new Vector3( 16.6f, 4.2f, zr )), (new Vector3( 17.6f, 3.2f, zt + 1.344f ), new Vector3( 16.6f, 4.2f, zr )) } ) Ridge( "roofA", a, b, k * .7f );
	Chimney( BRICK_A, 6.0f, 6.7f, 5.2f, 5.9f, p + 1.2f, p + 2.7f ); foreach ( float x in new[] { 5.6f, 13.4f } ) In( "steel", () => Extrude( GALV, Enumerable.Range( 0, 8 ).Select( i => new Vector2( MathF.Cos( i * .7854f ), MathF.Sin( i * .7854f ) ) * .05f ).ToArray(), new( x, 6.6f, p + .7f ), new( x, 6.6f, p + 1.35f ), Vector3.Forward ) );
	// stoop, services
	In( "walk", () => Bx( SLAB, 10.4f, 12.7f, -1.5f, 0, 0, f ) ); Steps( 10.4f, 12.7f, -1.5f, f, LAWN ); Porch( 10.72f, 0, -90, f ); Porch( 14.9f, 8.4f, 90, f ); Steps( 15.1f, 16.6f, 9.2f, f, LAWN, 1 ); In( "walk", () => Bx( SLAB, 15.1f, 16.6f, 8.4f, 9.2f, 0, f ) );
	In( "walk", () => { Bx( SLAB, 6.2f, 12.6f, 8.4f, 12.4f, 0, .2f ); Bx( SLAB, 6.8f, 9.6f, 8.4f, 9, 0, f ); } ); Meter( 20.83f, 5.7f, 0, f ); Condenser( 19.4f, 9.4f, 90 );
	// living room
	In( "rug", () => Bx( PL, 6.1f, 8.3f, .75f, 3.1f, f, f + .012f ) ); In( "natural", () => { Bx( DARKWD, 5.28f, 5.72f, .9f, 2.9f, f + .08f, f + .48f ); Bx( DARKWD, 5.27f, 5.75f, .86f, 2.94f, f + .48f, f + .52f ); Bx( DARKWD, 5.3f, 5.68f, .95f, 2.85f, f, f + .08f ); } ); Doors( "cabB", false, 5.27f, 1, .92f, 2.88f, .45f, f + .1f, f + .46f );
	In( "black", () => { Bx( PL, 5.4f, 5.45f, 1.2f, 2.6f, f + .6f, f + 1.4f ); Bx( PL, 5.36f, 5.6f, 1.6f, 2.2f, f + .52f, f + .54f ); Bx( PL, 5.4f, 5.44f, 1.82f, 1.98f, f + .53f, f + .62f ); } ); In( "black", () => Bx( WD, 5.45f, 5.453f, 1.23f, 2.57f, f + .63f, f + 1.37f ) );
	P( SOFA1, 8.75f, 1.9f, f, 180 ); P( ARMCH, 7.1f, 2.98f, f, -80 ); P( LOWT, 7.25f, 1.9f, f + .012f, 0, .85f ); P( "book_01", 7.2f, 1.7f, f + .51f, 25, 1, false ); P( "modern_shelving_a6", 11, 4.75f, f, -90 ); P( PIC1, 9.9f, .203f, f + 1.55f, 90, 1, false ); P( PIC1, 13.4f, 4.757f, f + 1.6f, -90, 1.1f, false ); P( PIC2, 5.262f, 3.2f, f + 1.6f, 0, 1, false ); P( PIC3, 11.4f, 4.5f, f + 1.23f, -90, .8f, false );
	for ( int i = 0; i < 9; i++ ) { float w = R( .025f, .045f ), h = R( .19f, .26f ), x = 11.95f + i * .05f; In( new[] { "softB", "softR", "softG", "curtA", "navy" }[i % 5], () => Bx( PL, x, x + w, 4.42f, 4.6f, f + 1.225f, f + 1.225f + h ) ); }
	In( "natural", () => { Bx( DARKWD, 13.85f, 14.28f, 1.2f, 2.5f, f + .72f, f + .76f ); foreach ( float y in new[] { 1.24f, 2.4f } ) foreach ( float x in new[] { 13.89f, 14.2f } ) Bx( DARKWD, x, x + .05f, y, y + .05f, f, f + .72f ); } ); P( DLAMP, 14.05f, 2.2f, f + .762f, 160, 1, false ); P( PIC2, 14.297f, 1.8f, f + 1.6f, 180, 1.3f, false );
	Bulb( 7.4f, 2.3f, f + 2.6f ); Bulb( 11.9f, 2.4f, f + 2.6f ); Bulb( 3.2f, 4.2f, f + 2.6f, 3.2f, .7f );
	// kitchen and dining
	Units( "cabA", "top", true, 8.2f, -1, 9.75f, 12.4f, f, 11.4f ); Splash( true, 8.2f, -1, 9.75f, 14.3f, f, .15f ); Uppers( "cabA", true, 8.2f, -1, 9.75f, 10.5f, f ); Uppers( "cabA", true, 8.2f, -1, 12.3f, 14.25f, f ); P( "old_cooker", 12.83f, 7.8f, f, -90 ); P( "fridge", 13.8f, 7.85f, f, -90, .8f ); P( "microwave", 10.1f, 7.9f, f + .9f, -90 ); P( "toaster", 12.15f, 7.95f, f + .9f, 10 ); P( "chopping_board_01", 10.7f, 7.85f, f + .9f, 0, 1, false ); P( "fryingpan", 12.7f, 7.7f, f + 1.07f, 30, 1, false );
	var tb = P( TABLE, 7.8f, 6.35f, f, 90 ); tb.WorldScale = new Vector3( 1, 1, .8f ); foreach ( var (x, y, t) in new[] { (7.3f, 5.75f, 90f), (8.15f, 5.75f, 90f), (7.35f, 6.98f, -90f), (8.15f, 6.95f, -86f) } ) P( CHAIR, x, y, f, t, .92f ); P( "pendant_light", 7.95f, 6.35f, f + 2.3f, 0, 1.3f, false ); In( "black", () => Bx( PL, 7.942f, 7.958f, 6.342f, 6.358f, f + 2.28f, f + 2.6f ) ); Light( 7.95f, 6.35f, f + 1.9f, 4.5f, .9f ); Bulb( 12, 6.4f, f + 2.6f, 4.5f );
	// bedrooms, bathroom
	Bed( false, .2f, 1, 1.9f, 1.55f, f, "softB" ); Stand( false, .2f, 1, .72f, f ); Stand( false, .2f, 1, 3.08f, f ); P( "wardrobe01", 4.72f, 1.15f, f, 180 ); P( "cabinet_a3", 3.0f, .45f, f, 90 ); In( "rugB", () => Bx( PL, 1.2f, 3.2f, .85f, 2.95f, f, f + .014f ) ); P( PIC2, 2.4f, 3.537f, f + 1.6f, -90, 1.4f, false ); Bulb( 2.7f, 1.9f, f + 2.6f );
	Bed( false, .2f, 1, 7.35f, 1, f, "softR" ); Stand( false, .2f, 1, 6.6f, f ); var dk = P( TABLE, 3.62f, 7.1f, f, 180 ); dk.WorldScale = new Vector3( .7f, .8f, .8f ); P( OCHAIR, 2.95f, 7.1f, f, 20 ); P( DLAMP, 3.65f, 7.6f, f + .76f, 200, 1, false ); P( "book_01", 3.6f, 6.9f, f + .77f, 70, 1, false ); P( PIC3, 3.7f, 6.6f, f + .76f, 180, 1, false ); P( "cabinet_a3", .47f, 5.6f, f, 0 ); P( PIC1, 3.937f, 7.1f, f + 1.6f, 180, 1, false ); Bulb( 2, 6.5f, f + 2.6f, 4.5f );
	Bathroom( 5.3f, 7.74f, 0, 6, 6.55f, 180, 6.53f, 5.5f, 180, f ); P( RAIL, 4.065f, 6.6f, f + 1.15f, 0, 1, false ); In( "softW", () => Bx( PL, 4.13f, 4.17f, 6.35f, 6.8f, f + .7f, f + 1.18f ) ); Bulb( 5.3f, 6.4f, f + 2.6f, 3.5f );
	// utility and garage
	P( "washingmachine", 18.6f, 7.72f, f, -90 ); Units( "cabA", "top", true, 8.2f, -1, 16.75f, 18.15f, f ); Uppers( "cabA", true, 8.2f, -1, 16.75f, 18.95f, f ); Bulb( 17.5f, 6.9f, f + 2.6f, 4 ); P( "toolchest", 19.9f, 5.25f, g, -90 ); P( "modern_shelving_a6", 14.62f, 2.4f, g, 0, 1.1f ); for ( int i = 0; i < 3; i++ ) P( CARTON, 14.88f, 2.75f + i * .55f, g + 1.5f, R( -8, 8 ) + 90, .5f, false ); P( "step_ladder_02", 19.9f, 4.1f, g, 90 ); P( "consumerunit", 14.6f, 1.2f, g + 1.6f, 0, 1.4f, false ); Bulb( 17.6f, .2f, g + 2.8f, 6 ); Bulb( 17.6f, 3.8f, g + 2.8f, 6 );
	// planting
	Bed2D( .2f, 9.9f, -1.0f, -.05f ); for ( int i = 0; i < 6; i++ ) Shrub( .9f + i * 1.75f, -.55f, .75f ); for ( int i = 0; i < 6; i++ ) Flowers( 1.7f + i * 1.6f, -.75f );
}
Close();

// ================================================================ 2. Two-storey colonial, empty for players
Open( "Colonial house 11", new Vector3( -804, 545.5f, 75 ), 180 );
{
	float f = FF, f2 = f + 2.9f, p = f2 + 2.72f, g = f - .2f, o = .45f, k = .7f, zt = p + .17f, ze = zt - k * o, r = .35f;
	foreach ( float z in new[] { f, f2 } )
	{
		bool up = z > f; foreach ( float x in new[] { 1.4f, 7.7f } ) Hole( "W", true, 0, .2f, x, x + 1.3f, z + (up ? .8f : .6f), z + 2.1f, 1, 0, "grid" );
		Hole( "W", false, 0, .2f, 1.3f, 2.3f, z + .8f, z + 2.1f, 1, 0, "grid" ); Hole( "W", false, 0, .2f, 6.2f, 7.2f, z + (up ? 1.2f : .8f), z + 2.1f, 1, 0, "grid" ); if ( !up ) Hole( "W", true, 8.4f, 8.2f, 1.4f, 2.7f, z + .8f, z + 2.1f, 1, 0, "grid" );
	}
	Hole( "F", true, 0, .2f, 4.65f, 5.75f, f, f + 2.12f, 1, 0, "wooden_door_01b", null, 115, new Color( .1f, .16f, .26f ) ); Hole( "W", true, 0, .2f, 4.75f, 5.65f, f2 + .8f, f2 + 2.1f, 1, 0, "grid" ); Hole( "W", true, 8.4f, 8.2f, 5.1f, 5.7f, f + 1.4f, f + 2.1f ); Hole( "W", true, 8.4f, 8.2f, 8.5f, 9.8f, f + 1.05f, f + 2.1f, 2 ); Hole( "F", true, 8.4f, 8.2f, 6.7f, 7.8f, f, f + 2.12f, 1, 0, "wooden_door_01e" );
	Hole( "W", true, 8.4f, 8.2f, 1.7f, 2.5f, f2 + 1.2f, f2 + 2.1f ); Hole( "W", true, 8.4f, 8.2f, 4.7f, 5.7f, f2 + .8f, f2 + 2.1f, 1, 0, "grid" ); Hole( "W", true, 8.4f, 8.2f, 7.7f, 9.0f, f2 + .8f, f2 + 2.1f, 1, 0, "grid" ); Hole( "W", false, 10.4f, 10.2f, 1.1f, 2.1f, f2 + .8f, f2 + 2.1f, 1, 0, "grid" ); Hole( "W", false, 10.4f, 10.2f, 1.1f, 2.1f, f + .8f, f + 2.1f, 1, 0, "grid" );
	Hole( "O", false, 3.94f, 4.06f, 2, 3.6f, f, f + 2.2f ); Hole( "O", false, 6.34f, 6.46f, .4f, 1.5f, f, f + 2.1f ); Hole( "O", false, 6.34f, 6.46f, 5.84f, 6.89f, f, f + 2.1f ); Hole( "D", true, 6.9f, 7.02f, 4.2f, 5.25f, f, f + 2.1f ); Hole( "O", true, 3.94f, 4.06f, 7.4f, 8.6f, f, f + 2.1f ); Hole( "D", false, 10.2f, 10.4f, 4.7f, 5.8f, f, f + 2.1f, 1, 1, "wooden_door_01d" );
	Hole( "D", false, 4.06f, 3.94f, 3.7f, 4.75f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, 4.06f, 3.94f, 6.4f, 7.45f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, 6.34f, 6.46f, .5f, 1.55f, f2, f2 + 2.1f ); Hole( "D", false, 6.34f, 6.46f, 6.5f, 7.55f, f2, f2 + 2.1f, 1, 1 );
	Hole( "H", true, 3, 3.2f, 11.2f, 14.0f, g, f + 2.05f ); Hole( "W", false, 14.8f, 14.6f, 5, 6.2f, f + .9f, f + 2.1f, 1, 0, "grid" );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, 10.4f), (true, 8.4f, 1, 0f, 10.4f), (false, 0f, -1, 0f, 8.4f), (false, 10.4f, 1, 0f, 8.4f) } ) { Skin( "blue", WD, "lap", ax, c, n, a, b, f - .06f, p ); if ( ax || n < 0 ) In( "natural", () => { foreach ( var (s0, s1) in ax && n < 0 ? new[] { (a, 4.1f), (6.3f, b) } : ax ? new[] { (a, 6.5f), (8f, b) } : new[] { (a, b) } ) Wb( BRICK_B, ax, c, n, s0, s1, -.1f, -.004f, -.1f, f - .05f ); } ); In( "white", () => { if ( ax ) Wb( WD, ax, c, n, a, b, 0, .04f, p - .2f, p ); } ); }
	In( "natural", () => Wb( BRICK_B, false, 10.4f, 1, 0, 3, -.1f, -.004f, -.1f, f - .05f ) );
	foreach ( var (c, n) in new[] { (0f, -1), (10.4f, 1) } ) Skin( "blue", WD, "lap", false, c, n, 0, 8.4f, p, p + 2.94f, (0, 8.4f, p, 2.94f) ); foreach ( int x in new[] { 0, 1 } ) foreach ( int y in new[] { 0, 1 } ) if ( !(x == 1 && y == 1) ) Corner( x * 10.4f, y * 8.4f, x * 2 - 1, y * 2 - 1, f - .06f, p - .02f );
	// garage wing
	float gp = f + 2.72f, gt = gp + .17f, gk = .55f, ge = gt - gk * .4f, gr = gk * 2.7f; foreach ( var (ax, c, n, a, b) in new[] { (true, 3f, -1, 10.4f, 14.8f), (true, 8.4f, 1, 10.4f, 14.8f), (false, 14.8f, 1, 3f, 8.4f) } ) { Skin( "blue", WD, "lap", ax, c, n, a, b, f - .06f, gp ); In( "natural", () => { foreach ( var (s0, s1) in ax && n < 0 ? new[] { (a, 11.1f), (14.1f, b) } : new[] { (a, b) } ) Wb( BRICK_B, ax, c, n, s0, s1, -.1f, -.004f, -.1f, f - .05f ); } ); }
	Skin( "blue", WD, "lap", false, 14.8f, 1, 3, 8.4f, gp, gp + gr, (3, 8.4f, gp, gr) ); Corner( 14.8f, 3, 1, -1, f - .06f, gp - .02f ); Corner( 14.8f, 8.4f, 1, 1, f - .06f, gp - .02f );
	Slope( "roofB", ROOF, 0, 3, 0, 1, gt, gk, 10.4f, 2.6f, 14.8f + r, 2.6f, 14.8f + r, 5.7f, 10.4f, 5.7f ); Slope( "roofB", ROOF, 0, 8.4f, 0, -1, gt, gk, 14.8f + r, 8.8f, 10.4f, 8.8f, 10.4f, 5.7f, 14.8f + r, 5.7f ); Eave( true, 3, -1, 10.44f, 14.8f + r, .4f, ge, 10.4f, 14.8f + r, 14.6f ); Eave( true, 8.4f, 1, 10.44f, 14.8f + r, .4f, ge, 10.4f, 14.8f + r, 14.6f ); Rake( new( 14.8f + r, 2.6f, ge ), new( 14.8f + r, 5.7f, gt + gr ) ); Rake( new( 14.8f + r, 5.7f, gt + gr ), new( 14.8f + r, 8.8f, ge ) ); Ridge( "roofB", new( 10.4f, 5.7f, gt + gr ), new( 14.8f + r, 5.7f, gt + gr ), gk );
	// main roof
	Slope( "roofB", ROOF, 0, 0, 0, 1, zt, k, -r, -o, 10.4f + r, -o, 10.4f + r, 4.2f, -r, 4.2f ); Slope( "roofB", ROOF, 0, 8.4f, 0, -1, zt, k, 10.4f + r, 8.4f + o, -r, 8.4f + o, -r, 4.2f, 10.4f + r, 4.2f ); Eave( true, 0, -1, -r, 10.4f + r, o, ze, -r, 10.4f + r, .3f, 10.1f ); Eave( true, 8.4f, 1, -r, 10.4f + r, o, ze, -r, 10.4f + r, .3f ); foreach ( float x in new[] { -r, 10.4f + r } ) { Rake( new( x, -o, ze ), new( x, 4.2f, zt + 2.94f ) ); Rake( new( x, 4.2f, zt + 2.94f ), new( x, 8.4f + o, ze ) ); } Ridge( "roofB", new( -r, 4.2f, zt + 2.94f ), new( 10.4f + r, 4.2f, zt + 2.94f ), k );
	In( "natural", () => Bx( BRICK_B, -.62f, .0f, 3.3f, 5.1f, 0, f + 2.4f ) ); Chimney( BRICK_B, -.62f, .0f, 3.6f, 4.8f, f + 2.4f, p + 3.9f ); In( "kerb", () => Bx( CC, -.64f, 0, 3.27f, 5.13f, f + 2.4f, f + 2.47f ) );
	// shutters, portico
	foreach ( float z in new[] { f + .6f, f2 + .8f } ) foreach ( float x in new[] { 1.4f, 7.7f } ) foreach ( float s in new[] { x - .52f, x + 1.42f } ) { float h = (z < f2 ? f : f2) + 2.1f; In( "navy", () => { Bx( WD, s, s + .4f, -.05f, -.022f, z, h ); foreach ( var (a, b, c, d) in new[] { (s, s + .05f, z, h), (s + .35f, s + .4f, z, h), (s + .05f, s + .35f, z, z + .07f), (s + .05f, s + .35f, h - .07f, h), (s + .05f, s + .35f, (z + h) / 2 - .035f, (z + h) / 2 + .035f) } ) Bx( WD, a, b, -.068f, -.05f, c, d ); for ( float q = z + .1f; q < h - .1f; q += .055f ) if ( MathF.Abs( q - (z + h) / 2 ) > .06f ) Cap( PL, new( s + .05f, -.056f, q ), new( s + .35f, -.056f, q ), .02f, .03f ); } ); }
	In( "walk", () => Bx( SLAB, 4.1f, 6.3f, -1.5f, 0, 0, f ) ); Steps( 4.1f, 6.3f, -1.5f, f, LAWN ); float pt = f + 2.75f, pw = 1.35f, pk = .5f; foreach ( float x in new[] { 4.3f, 6.1f } ) In( "white", () => { Bx( WD, x - .09f, x + .09f, -1.4f, -1.22f, f, f + 2.35f ); Bx( WD, x - .13f, x + .13f, -1.44f, -1.18f, f, f + .12f ); Bx( WD, x - .13f, x + .13f, -1.44f, -1.18f, f + 2.25f, f + 2.35f ); Bx( WD, x - .08f, x + .08f, -1.2f, -.03f, f + 2.35f, f + 2.55f ); } ); In( "white", () => { Bx( WD, 4.16f, 6.24f, -1.44f, -1.2f, f + 2.35f, f + 2.56f ); Bx( WD, 4.38f, 6.02f, -1.2f, -.03f, f + 2.5f, f + 2.53f ); } );
	Skin( "white", PL, "flat", true, -1.4f, -1, 4.1f, 6.3f, f + 2.55f, f + 3.1f, (4.1f, 6.3f, f + 2.55f, .55f) ); Slope( "roofB", ROOF, 5.2f, 0, 1, 0, pt + pk * 1.1f, pk, 5.2f - pw, -1.65f, 5.2f, -1.65f, 5.2f, 0, 5.2f - pw, 0 ); Slope( "roofB", ROOF, 5.2f, 0, -1, 0, pt + pk * 1.1f, pk, 5.2f, -1.65f, 5.2f + pw, -1.65f, 5.2f + pw, 0, 5.2f, 0 ); foreach ( int q in new[] { -1, 1 } ) Rake( new( 5.2f + q * pw, -1.65f, pt + pk * (1.1f - pw) ), new( 5.2f, -1.65f, pt + pk * 1.1f ) );
	foreach ( int q in new[] { -1, 1 } ) In( "white", () => Bx( WD, 5.2f + q * pw, 5.2f + q * (pw - .02f), -1.65f, 0, pt + pk * (1.1f - pw) - .17f, pt + pk * (1.1f - pw) ) ); P( "pendant_light", 5.2f, -.75f, f + 2.5f, 0, 1, false ); Light( 5.2f, -.8f, f + 1.9f, 2.4f, .35f ); Porch( 6.45f, 8.4f, 90, f ); In( "walk", () => { Bx( SLAB, 6.5f, 8, 8.4f, 9.3f, 0, f ); Bx( SLAB, 1.4f, 8, 9.3f, 12.4f, 0, .2f ); } );
	// rooms
	Room( .2f, .2f, 3.94f, 8.2f, f, 2.6f, "wWhite", "oak" ); Room( 4.06f, .2f, 6.34f, 6.9f, f, 2.6f, "wWhite", "oak", null ); Room( 4.06f, 7.02f, 6.34f, 8.2f, f, 2.6f, "wGrey", "tile" ); Room( 6.46f, .2f, 10.2f, 3.94f, f, 2.6f, "wWhite", "oak" ); Room( 6.46f, 4.06f, 10.2f, 8.2f, f, 2.6f, "wWhite", "tile" ); Room( 10.426f, 3.2f, 14.6f, 8.2f, g, 2.8f, "wGrey", "conc" ); In( "walk", () => Bx( SLAB, 10.4f, 10.7f, 4.6f, 5.9f, g, g + .1f ) );
	Room( .2f, .2f, 3.94f, 4.9f, f2, 2.6f, "wWhite", "carpet" ); Room( .2f, 5.02f, 3.94f, 8.2f, f2, 2.6f, "wGrey", "tile" ); Room( 4.06f, .2f, 6.34f, 8.2f, f2, 2.6f, "wWhite", null ); Room( 6.46f, .2f, 10.2f, 4.1f, f2, 2.6f, "wWhite", "carpet" ); Room( 6.46f, 4.22f, 10.2f, 8.2f, f2, 2.6f, "wWhite", "carpet" );
	const float vx = 5.2f, v0 = 1.85f, v1 = 5.83f; In( "natural", () => { foreach ( var (a, b, c, d) in new[] { (4.06f, vx, .2f, 8.2f), (vx, 6.34f, .2f, v0), (vx, 6.34f, v1, 8.2f) } ) Quad( OAK, new( a, c, f2 ), new( b, c, f2 ), new( b, d, f2 ), new( a, d, f2 ) ); } );
	In( "ceiling", () => { foreach ( var (a, b, c, d) in new[] { (4.06f, vx, .2f, 6.9f), (vx, 6.34f, .2f, v0), (vx, 6.34f, v1, 6.9f) } ) Quad( PL, new( a, d, f + 2.6f ), new( b, d, f + 2.6f ), new( b, c, f + 2.6f ), new( a, c, f + 2.6f ) ); } );
	In( "white", () => { Bx( WD, vx, vx + .02f, v0, v1, f + 2.58f, f2 + .015f ); Bx( WD, vx, 6.34f, v0, v0 + .02f, f + 2.58f, f2 + .015f ); Bx( WD, vx, 6.34f, v1 - .02f, v1, f + 2.58f, f2 + .015f ); } ); In( "wWhite", () => Quad( PL, new( 6.338f, v1, f + 2.59f ), new( 6.338f, v0, f + 2.59f ), new( 6.338f, v0, f2 + .01f ), new( 6.338f, v1, f2 + .01f ) ) );
	// stair: sixteen risers of 181 mm on 250 mm goings, closed below
	float rise = 2.9f / 16, go = .25f, y0 = 2.08f; In( "wWhite", () => { for ( int i = 0; i < 15; i++ ) Bx( PL, 5.26f, 6.34f, y0 + i * go, y0 + (i + 1) * go, f, f + (i + 1) * rise - .03f ); } ); In( "natural", () => { for ( int i = 0; i < 15; i++ ) Bx( OAK, 5.235f, 6.34f, y0 - .025f + i * go, y0 + (i + 1) * go, f + (i + 1) * rise - .03f, f + (i + 1) * rise ); } );
	In( "white", () =>
	{
		void Post( float x, float y, float z, float h ) { Bx( WD, x - .045f, x + .045f, y - .045f, y + .045f, z, z + h ); Bx( WD, x - .06f, x + .06f, y - .06f, y + .06f, z + h, z + h + .035f ); }
		Post( 5.29f, y0 - .02f, f, 1.1f ); for ( int i = 0; i < 15; i++ ) foreach ( float q in new[] { .065f, .19f } ) { float y = y0 + i * go + q, z = f + (i + 1) * rise; float hand = f + rise + .9f + (y - y0) / go * rise; if ( hand < f + 2.55f ) Bx( WD, 5.275f, 5.305f, y - .015f, y + .015f, z, hand ); }
		Post( vx + .04f, v0 + .03f, f2, 1.0f ); Post( vx + .04f, v1 - .03f, f2, 1.0f ); for ( float y = v0 + .13f; y < v1 - .08f; y += .12f ) Bx( WD, vx + .025f, vx + .055f, y - .015f, y + .015f, f2, f2 + .92f ); for ( float x = vx + .15f; x < 6.32f; x += .12f ) Bx( WD, x - .015f, x + .015f, v0 + .015f, v0 + .045f, f2, f2 + .92f );
	} );
	In( "natural", () => { float z0 = f + rise + .9f; Cap( DARKWD, new( 5.29f, y0, z0 ), new( 5.29f, y0 + 1.5f / rise * go, z0 + 1.5f ), .06f, .05f ); Cap( DARKWD, new( vx + .04f, v0, f2 + .94f ), new( vx + .04f, v1, f2 + .94f ), .06f, .05f ); Cap( DARKWD, new( vx + .04f, v0 + .03f, f2 + .94f ), new( 6.34f, v0 + .03f, f2 + .94f ), .06f, .05f ); Cap( DARKWD, new( 6.29f, y0 + .1f, z0 + .05f ), new( 6.29f, y0 + 3.6f, z0 + .05f + 3.5f / go * rise ), .045f, .05f ); } );
	Fit( false );
	// fitted items only: kitchen, bathrooms, fireplace
	Units( "cabB", "topB", true, 8.2f, -1, 8.0f, 10.2f, f, 9.15f ); Units( "cabB", "topB", false, 10.2f, -1, 6.0f, 6.75f, f ); P( "old_cooker", 9.8f, 7.13f, f, 180, .94f ); Splash( true, 8.2f, -1, 8.0f, 10.2f, f, .15f ); Splash( false, 10.2f, -1, 6, 8.2f, f ); Uppers( "cabB", false, 10.2f, -1, 6.0f, 7.8f, f ); Bulb( 8.3f, 6, f + 2.6f ); Bulb( 8.3f, 2, f + 2.6f ); Bulb( 2, 2.2f, f + 2.6f ); Bulb( 2, 6.2f, f + 2.6f ); Bulb( 4.7f, 1.4f, f + 2.6f, 5 ); Bulb( 4.65f, 5.6f, f + 2.6f, 3.5f, .7f );
	P( WC, 5.75f, 7.62f, f, 180 ); P( SINK, 4.55f, 8.19f, f, -90, .8f ); Bulb( 5.2f, 7.5f, f + 2.6f, 2.6f, .8f ); Bathroom( .72f, 6.4f, 90, 1.5f, 7.65f, -90, 2.9f, 8.18f, -90, f2 ); Bulb( 2, 6.4f, f2 + 2.6f, 4 ); Bulb( 2, 2.4f, f2 + 2.6f ); Bulb( 4.7f, 4.4f, f2 + 2.6f ); Bulb( 8.3f, 2, f2 + 2.6f ); Bulb( 8.3f, 6.2f, f2 + 2.6f ); Bulb( 12.4f, 5.4f, g + 2.8f, 6 );
	In( "white", () => { Bx( WD, .2f, .42f, 3.3f, 3.6f, f, f + 1.2f ); Bx( WD, .2f, .42f, 4.8f, 5.1f, f, f + 1.2f ); Bx( WD, .2f, .42f, 3.3f, 5.1f, f + .95f, f + 1.2f ); Bx( WD, .2f, .5f, 3.2f, 5.2f, f + 1.2f, f + 1.26f ); } ); In( "natural", () => { Bx( BRICK_B, .2f, .34f, 3.6f, 3.78f, f, f + .95f ); Bx( BRICK_B, .2f, .34f, 4.62f, 4.8f, f, f + .95f ); Bx( BRICK_B, .2f, .34f, 3.78f, 4.62f, f + .75f, f + .95f ); Bx( SLAB, .2f, .85f, 3.3f, 5.1f, f, f + .03f ); } ); In( "black", () => Bx( BRICK_B, .2f, .23f, 3.78f, 4.62f, f + .03f, f + .75f ) );
	Meter( 10.43f, 2.6f, 0, f ); Condenser( .9f, 9.3f, 90 ); P( "satellite_dish2", 9.6f, 8.44f, p - .5f, 90, 1, false ); Bed2D( .1f, 3.9f, -1, -.03f ); Bed2D( 6.5f, 10.2f, -1, -.03f ); foreach ( float x in new[] { .7f, 2.05f, 3.4f, 7.1f, 8.4f, 9.6f } ) { Shrub( x, -.55f, .7f ); Flowers( x + .6f, -.8f ); }
}
Close();

// ================================================================ 3. Cross-gabled cottage with a porch, lightly furnished
Open( "Porch house 18", new Vector3( -866, 574, 75 ), 0 );
{
	float f = FF, p = f + 2.72f, o = .4f, k = .6f, zt = p + .17f, ze = zt - k * o, r = .4f, W = 13, D = 10.4f;
	Hole( "W", true, 0, .2f, 1.3f, 4.3f, f + .6f, f + 2.1f, 3, 0, null, "curtA" ); Hole( "W", false, 0, .2f, 2, 3.3f, f + .8f, f + 2.1f, 1 ); Hole( "W", false, 0, .2f, 7.8f, 9, f + 1.05f, f + 2.1f ); Hole( "W", false, 5.6f, 5.4f, 1, 2.1f, f + .8f, f + 2.1f ); Hole( "F", true, 3.6f, 3.8f, 6.1f, 7.2f, f, f + 2.12f, 1, 1, "wooden_door_01a", null, 100, new Color( .55f, .33f, .1f ) ); Hole( "W", true, 3.6f, 3.8f, 9.2f, 11.2f, f + .8f, f + 2.1f, 2, 0, null, "curtB" );
	Hole( "W", false, W, W - .2f, 4.5f, 5.6f, f + .8f, f + 2.1f ); Hole( "W", false, W, W - .2f, 8.3f, 9.6f, f + .8f, f + 2.1f, 1, 0, null, "curtB" ); Hole( "F", true, D, D - .2f, 4.1f, 5.2f, f, f + 2.12f, 1, 1, "wooden_door_01e" ); Hole( "W", true, D, D - .2f, 1.3f, 2.8f, f + 1.05f, f + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 6.4f, 7.1f, f + 1.4f, f + 2.1f ); Hole( "W", true, D, D - .2f, 9.9f, 11.6f, f + .8f, f + 2.1f, 2 );
	Hole( "O", true, 5.94f, 6.06f, 1.5f, 4.1f, f, f + 2.25f ); Hole( "O", false, 5.4f, 5.52f, 4.1f, 5.6f, f, f + 2.25f ); Hole( "X", false, 7.5f, 7.5f, 6.4f, 7.5f, f, f + 2.6f ); Hole( "D", true, 6.4f, 6.28f, 7.75f, 8.8f, f, f + 2.1f, 1, 0, "wooden_door_01b" ); Hole( "D", true, 7.5f, 7.62f, 5.7f, 6.75f, f, f + 2.1f, 1, 0, "wooden_door_01b" ); Hole( "D", true, 7.5f, 7.62f, 8.4f, 9.45f, f, f + 2.1f, 1, 0, "wooden_door_01b" ); Hole( "D", false, 11.4f, 11.52f, 6.43f, 7.47f, f, f + 2.1f, 1, 0, "wooden_door_01d", null, 0 );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, 5.6f), (false, 5.6f, 1, 0f, 3.6f), (true, 3.6f, -1, 5.6f, W), (false, W, 1, 3.6f, D), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D) } ) { Skin( "sage", PL, "batten", ax, c, n, a, b, f - .05f, p ); In( "natural", () => { foreach ( var (s0, s1) in ax && n > 0 ? new[] { (a, 3.9f), (5.4f, b) } : new[] { (a, b) } ) Wb( BRICK_B, ax, c, n, s0, s1, -.1f, .05f, -.1f, f - .06f ); } ); In( "white", () => { foreach ( var (s0, s1) in ax && c == 3.6f ? new[] { (a, 6f), (7.3f, b) } : ax && n > 0 ? new[] { (a, 4f), (5.3f, b) } : new[] { (a, b) } ) Wb( WD, ax, c, n, s0, s1, 0, .045f, f - .06f, f + .06f ); } ); }
	Skin( "cream", WD, "lap", true, 0, -1, 0, 5.6f, p, p + 1.68f, (0, 5.6f, p, 1.68f) ); foreach ( var (c, n) in new[] { (0f, -1), (W, 1) } ) { Skin( "cream", WD, "lap", false, c, n, 3.6f, D, p, p + 2.04f, (3.6f, D, p, 2.04f) ); In( "white", () => Wb( WD, false, c, n, 3.6f, D, 0, .045f, p - .08f, p + .06f ) ); } In( "white", () => { Bx( WD, 0, 5.6f, -.045f, 0, p - .08f, p + .06f ); Bx( WD, 2.76f, 2.84f, -r + .02f, -r + .08f, zt + .8f, zt + 1.55f ); Cap( PL, new( 1.55f, -r + .05f, zt + .82f ), new( 4.05f, -r + .05f, zt + .82f ), .06f, .1f ); } );
	foreach ( var (x, y, nx, ny) in new[] { (0f, 0f, -1, -1), (5.6f, 0f, 1, -1), (W, 3.6f, 1, -1), (W, D, 1, 1), (0f, D, -1, 1) } ) Corner( x, y, nx, ny, f - .05f, p - .02f );
	// roofs: main gable, front cross gable, low porch roof
	float zr = zt + 2.04f, zw = zt + 1.68f, pk = .13f, pe = zt - pk * 2.55f; Slope( "roofC", ROOF, 0, 3.6f, 0, 1, zt, k, -r, 3.6f - r, 2.8f, 6.4f, 2.8f, 7, -r, 7 ); Slope( "roofC", ROOF, 0, 3.6f, 0, 1, zt, k, 2.8f, 6.4f, 5.6f, 3.6f, 5.6f, 7, 2.8f, 7 ); Slope( "roofC", ROOF, 0, 3.6f, 0, 1, zt, k, 5.6f, 3.6f, W + r, 3.6f, W + r, 7, 5.6f, 7 ); Slope( "roofC", ROOF, 0, D, 0, -1, zt, k, W + r, D + o, -r, D + o, -r, 7, W + r, 7 );
	Slope( "roofC", ROOF, 0, 0, 1, 0, zt, k, -o, -r, 2.8f, -r, 2.8f, 6.4f, -o, 3.6f - o ); Slope( "roofC", ROOF, 5.6f, 0, -1, 0, zt, k, 2.8f, -r, 5.6f, -r, 5.6f, 3.6f, 2.8f, 6.4f ); Slope( "roofC", ROOF, 5.6f, 0, -1, 0, zt, k, 5.6f, -r, 5.6f + o, -r, 5.6f + o, 1.76f, 5.6f, 3.6f ); Slope( "roofB", FLATROOF, 0, 3.6f, 0, 1, zt, pk, 5.6f, 1.05f, W + r, 1.05f, W + r, 3.62f, 5.6f, 3.62f );
	Eave( false, 0, -1, -r, 3.6f - o, o, ze, 0, 3.6f - o, .3f ); Eave( false, 5.6f, 1, -r, .95f, o, ze, 0, 1.05f ); Eave( true, D, 1, -r, W + r, o, ze, -r, W + r, .3f, W - .4f ); Eave( true, 3.6f, -1, 5.7f, W + r, 2.55f, pe, 5.7f, 5.71f ); Ridge( "roofC", new( -r, 7, zr ), new( W + r, 7, zr ), k ); Ridge( "roofC", new( 2.8f, -r, zw ), new( 2.8f, 6.4f, zw ), k );
	Rake( new( -o, -r, ze ), new( 2.8f, -r, zw ) ); Rake( new( 2.8f, -r, zw ), new( 5.6f + o, -r, ze ) ); Rake( new( -r, 3.6f - r, ze ), new( -r, 7, zr ) ); Rake( new( -r, 7, zr ), new( -r, D + o, ze ) ); Rake( new( W + r, 3.6f, zt ), new( W + r, 7, zr ) ); Rake( new( W + r, 7, zr ), new( W + r, D + o, ze ) ); Rake( new( W + r, 1.05f, pe ), new( W + r, 3.6f, zt ) );
	// porch
	In( "natural", () => Bx( OAK, 5.6f, W, 1.3f, 3.6f, f - .06f, f ) ); In( "white", () => Bx( WD, 5.65f, W, 1.26f, 1.3f, .1f, f ) ); In( "natural", () => Bx( BRICK_B, W - .05f, W, 1.3f, 3.6f, 0, f - .06f ) ); float bt = pe + pk * .4f - .17f; In( "white", () =>
	{
		Bx( WD, 5.66f, W, 1.4f, 1.55f, bt - .2f, bt + .01f ); Bx( WD, W - .15f, W, 1.55f, 3.6f, bt - .2f, bt + .01f ); foreach ( float x in new[] { 5.78f, 7.75f, 10.35f, W - .075f } ) { Bx( WD, x - .065f, x + .065f, 1.41f, 1.54f, f, bt - .2f ); Bx( WD, x - .1f, x + .1f, 1.375f, 1.575f, f, f + .16f ); Bx( WD, x - .1f, x + .1f, 1.375f, 1.575f, bt - .3f, bt - .2f ); }
		foreach ( var (a, b) in new[] { (7.82f, 10.28f), (10.42f, W - .14f) } ) { Bx( WD, a, b, 1.45f, 1.5f, f + .82f, f + .88f ); Bx( WD, a, b, 1.455f, 1.495f, f + .07f, f + .12f ); for ( float x = a + .08f; x < b; x += .13f ) Bx( WD, x - .016f, x + .016f, 1.46f, 1.49f, f + .12f, f + .82f ); } Bx( WD, W - .1f, W - .05f, 1.55f, 3.58f, f + .82f, f + .88f ); Bx( WD, W - .095f, W - .055f, 1.55f, 3.58f, f + .07f, f + .12f ); for ( float y = 1.65f; y < 3.55f; y += .13f ) Bx( WD, W - .09f, W - .06f, y - .016f, y + .016f, f + .12f, f + .82f );
	} );
	Steps( 5.95f, 7.55f, 1.3f, f, LAWN ); P( "sconce_wall_light", 5.85f, 3.55f, f + 1.95f, -90, .62f, false ); P( "sconce_wall_light", 7.45f, 3.55f, f + 1.95f, -90, .62f, false ); Light( 6.7f, 2.9f, f + 1.9f, 3.5f, .8f ); P( "bench_plastic", 10.2f, 3.15f, f, -90, .85f ); Porch( 3.75f, D + .03f, 90, f ); In( "walk", () => Bx( SLAB, 3.9f, 5.4f, D, D + 1, 0, f ) ); Steps( 3.9f, 5.4f, D + 1, f, LAWN, 1 );
	// rooms
	Room( .2f, .2f, 5.4f, 5.94f, f, 2.6f, "wGreen", "oak" ); Room( .2f, 6.06f, 5.4f, D - .2f, f, 2.6f, "wWarm", "tile" ); Room( 5.52f, 3.8f, 7.5f, 7.5f, f, 2.6f, "wWarm", "oak" ); Room( 7.5f, 6.4f, 11.4f, 7.5f, f, 2.6f, "wWarm", "oak" ); Room( 7.62f, 3.8f, W - .2f, 6.28f, f, 2.6f, "wTerra", "carpet" ); Room( 11.52f, 6.4f, W - .2f, 7.5f, f, 2.6f, "wWhite", "oak" ); Room( 5.52f, 7.62f, 8.14f, D - .2f, f, 2.6f, "tile", "tile" ); Room( 8.26f, 7.62f, W - .2f, D - .2f, f, 2.6f, "wGrey", "carpetB" );
	Fit( false );
	P( SOFA2, .75f, 4.3f, f, 0 ); P( ARMCH, 3.7f, 1.0f, f, 140 ); P( LOWT, 1.95f, 4.3f, f, 0, .9f ); P( PIC1, .205f, 4.9f, f + 1.6f, 0, 1.1f, false ); In( "rugB", () => Bx( PL, 1.1f, 3.3f, 3.0f, 5.4f, f, f + .012f ) ); Bulb( 2.8f, 3, f + 2.6f ); Bulb( 2.8f, 8, f + 2.6f ); Bulb( 6.5f, 5.4f, f + 2.6f, 4 ); Bulb( 9.5f, 6.95f, f + 2.6f, 3.5f, .7f ); Bulb( 10.2f, 5, f + 2.6f ); Bulb( 10.5f, 8.9f, f + 2.6f );
	Units( "cream", "top", true, D - .2f, -1, .2f, 3.4f, f, 2.05f ); Units( "cream", "top", false, .2f, 1, 7.45f, 9.55f, f ); P( "old_cooker", .6f, 7.05f, f, 0, .95f ); P( "fridge", 4.95f, 8.4f, f, 180, .8f ); Splash( true, D - .2f, -1, .2f, 3.6f, f, .15f ); Splash( false, .2f, 1, 6.65f, D - .2f, f, .15f ); Uppers( "cream", true, D - .2f, -1, 2.95f, 3.4f, f ); Uppers( "cream", false, .2f, 1, 6.65f, 7.6f, f );
	var tb = P( TABLE, 2.5f, 7.9f, f, 0 ); tb.WorldScale = new Vector3( 1, .75f, .8f ); P( CHAIR, 1.95f, 7.9f, f, 0, .92f ); P( CHAIR, 3.1f, 8.0f, f, 172, .92f );
	Bed( false, W - .2f, -1, 5.0f, 1.5f, f, "softG" ); P( "wardrobe01", 8.05f, 4.7f, f, 0, .95f ); for ( int i = 0; i < 4; i++ ) P( CARTON, 12.3f - (i % 2) * .85f, 9.75f - (i / 3) * .5f, f + .3f + (i == 2 ? .61f : 0), 5 * i, 1, true ); Bathroom( 6.85f, 9.74f, 0, 7.6f, 8.85f, 180, 5.53f, 8.95f, 0, f ); Bulb( 6.8f, 8.7f, f + 2.6f, 3.5f );
	Meter( W + .02f, 6.6f, 0, f ); Condenser( 11.6f, D + .9f, 90 ); Bed2D( .1f, 5.5f, -.95f, -.05f ); foreach ( float x in new[] { .7f, 2.1f, 3.5f, 4.9f } ) { Shrub( x, -.5f, .7f ); Flowers( x + .65f, -.75f ); } Bed2D( 7.8f, 12.9f, .5f, 1.24f ); foreach ( float x in new[] { 8.4f, 9.7f, 11.1f, 12.4f } ) { Shrub( x, .85f, .6f ); Flowers( x + .6f, .75f ); }
	// garden shed at the end of the drive
	float sx = 14.8f, sy = 13, sw = 2.6f, sd = 2.6f, sp = 2.2f; foreach ( var (ax, c, n, a, b) in new[] { (true, sy, -1, sx, sx + sw), (true, sy + sd, 1, sx, sx + sw), (false, sx, -1, sy, sy + sd), (false, sx + sw, 1, sy, sy + sd) } ) Skin( "red", WD, "lap", ax, c, n, a, b, .16f, sp ); foreach ( var (c, n) in new[] { (sy, -1), (sy + sd, 1) } ) Skin( "red", WD, "lap", true, c, n, sx, sx + sw, sp, sp + .78f, (sx, sx + sw, sp, .78f) ); foreach ( int x in new[] { 0, 1 } ) foreach ( int y in new[] { 0, 1 } ) Corner( sx + x * sw, sy + y * sd, x * 2 - 1, y * 2 - 1, .16f, sp );
	Slope( "roofC", ROOF, sx, 0, 1, 0, sp + .17f, .6f, sx - .2f, sy - .2f, sx + 1.3f, sy - .2f, sx + 1.3f, sy + sd + .2f, sx - .2f, sy + sd + .2f ); Slope( "roofC", ROOF, sx + sw, 0, -1, 0, sp + .17f, .6f, sx + 1.3f, sy - .2f, sx + sw + .2f, sy - .2f, sx + sw + .2f, sy + sd + .2f, sx + 1.3f, sy + sd + .2f ); foreach ( float y in new[] { sy - .2f, sy + sd + .2f } ) { Rake( new( sx - .2f, y, sp + .05f ), new( sx + 1.3f, y, sp + .95f ) ); Rake( new( sx + 1.3f, y, sp + .95f ), new( sx + sw + .2f, y, sp + .05f ) ); }
	Ridge( "roofC", new( sx + 1.3f, sy - .2f, sp + .95f ), new( sx + 1.3f, sy + sd + .2f, sp + .95f ), .6f ); In( "white", () => { foreach ( float x in new[] { sx + .5f, sx + 1.3f } ) { Bx( WD, x + .01f, x + .79f, sy - .05f, sy - .02f, .2f, 2.05f ); Bx( WD, x + .01f, x + .1f, sy - .07f, sy - .05f, .2f, 2.05f ); Bx( WD, x + .7f, x + .79f, sy - .07f, sy - .05f, .2f, 2.05f ); foreach ( float z in new[] { .2f, 1.05f, 1.95f } ) Bx( WD, x + .1f, x + .7f, sy - .07f, sy - .05f, z, z + .1f ); } } ); In( "kerb", () => Bx( CC, sx - .1f, sx + sw + .1f, sy - .5f, sy + sd + .1f, .02f, .16f ) );
}
Close();

// ================================================================ street, plots and gardens (world x and y)
Open( "Street and gardens", new Vector3( 0, 0, 75 ), 0 );
var roadDoc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ).RootElement.EnumerateArray().ToList();
System.Text.Json.JsonElement Get( System.Text.Json.JsonElement e, string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
int fernAt = roadDoc.FindIndex( e => Get( e, "id" ).GetString() == "fern" ); var lane = Get( roadDoc[fernAt], "pts" ).EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).OrderBy( q => q.x ).ToArray(); float lift = fernAt * .003f;
float Yc( float x ) { if ( x <= lane[0].x ) return lane[0].y + (lane[0].x - x) * -.0445f; for ( int i = 1; i < lane.Length; i++ ) if ( x <= lane[i].x ) return MathX.Lerp( lane[i - 1].y, lane[i].y, (x - lane[i - 1].x) / (lane[i].x - lane[i - 1].x) ); return lane[^1].y; }
const float E0 = -904, E1 = -778; var cuts = new[] { new[] { (-811.9f, -805.9f), (-851.9f, -847.9f) }, new[] { (-818.6f, -814.8f), (-846f, -841f) } };
{
	Vector3 V( float x, int s, float o, float z ) => new( x, Yc( x ) + s * o, z );
	void Up4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { if ( Vector3.Cross( b - a, d - a ).z < 0 ) Quad( m, d, c, b, a ); else Quad( m, a, b, c, d ); }
	void Side4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float ny ) { if ( Vector3.Cross( b - a, d - a ).y * ny < 0 ) Quad( m, d, c, b, a ); else Quad( m, a, b, c, d ); }
	foreach ( int side in new[] { 0, 1 } )
	{
		int s = side == 0 ? 1 : -1; float Drop( float x ) { float k = 1; foreach ( var (a, b) in cuts[side] ) k = MathF.Min( k, Math.Clamp( MathF.Max( a - x, x - b ) / .7f, 0, 1 ) ); return k; }
		var xs = new List<float>(); for ( float x = E0; x <= E1 + .01f; x += 2 ) xs.Add( x ); foreach ( var (a, b) in cuts[side] ) xs.AddRange( new[] { a - .7f, a, b, b + .7f } ); xs = xs.OrderBy( x => x ).ToList(); for ( int i = xs.Count - 1; i > 0; i-- ) if ( xs[i] - xs[i - 1] < .05f ) xs.RemoveAt( i );
		for ( int i = 0; i + 1 < xs.Count; i++ )
		{
			float a = xs[i], b = xs[i + 1], ka = .035f + .115f * Drop( a ), kb = .035f + .115f * Drop( b ), g = lift + .004f; bool dr = Drop( (a + b) / 2 ) < .01f;
			In( "kerb", () => { Up4( CC, V( a, s, 3.55f, g ), V( b, s, 3.55f, g ), V( b, s, 4.0f, g + .006f ), V( a, s, 4.0f, g + .006f ) ); Side4( CC, V( a, s, 4.0f, -.1f ), V( b, s, 4.0f, -.1f ), V( b, s, 4.02f, kb ), V( a, s, 4.02f, ka ), -s ); Up4( CC, V( a, s, 4.02f, ka ), V( b, s, 4.02f, kb ), V( b, s, 4.17f, kb ), V( a, s, 4.17f, ka ) ); } );
			In( dr ? "drive" : "lawn", () => Up4( dr ? SLAB : GRASS, V( a, s, 4.17f, ka - .004f ), V( b, s, 4.17f, kb - .004f ), V( b, s, 5.35f, .146f ), V( a, s, 5.35f, .146f ) ) );
			In( "walk", () => { Up4( SLAB, V( a, s, 5.35f, .15f ), V( b, s, 5.35f, .15f ), V( b, s, 6.9f, .15f ), V( a, s, 6.9f, .15f ) ); Side4( SLAB, V( a, s, 6.9f, .05f ), V( b, s, 6.9f, .05f ), V( b, s, 6.9f, .15f ), V( a, s, 6.9f, .15f ), s ); } );
		}
		In( "tyre", () => { for ( float x = E0 + 1.5f; x < E1; x += 1.55f ) Up4( PL, V( x, s, 5.36f, .154f ), V( x + .014f, s, 5.36f, .154f ), V( x + .014f, s, 6.89f, .154f ), V( x, s, 6.89f, .154f ) ); } );
		// lawns, with the vacant lot left as graded earth
		float far = side == 0 ? 597 : 523, end = side == 0 ? 598.5f : 521.3f; for ( float x0 = E0; x0 < E1 - .01f; x0 += 2 )
		{
			float x = x0; bool lot = side == 1 && x >= -858 && x < -830; float ya = Yc( x ) + s * 6.9f, yb = Yc( x + 2 ) + s * 6.9f; int n = 8;
			In( lot ? "mulch" : "lawn", () => { for ( int j = 0; j < n; j++ ) { float t0 = j / (float)n, t1 = (j + 1f) / n; Up4( lot ? DIRT : GRASS, new( x, MathX.Lerp( ya, far, t0 ), LAWN ), new( x + 2, MathX.Lerp( yb, far, t0 ), LAWN ), new( x + 2, MathX.Lerp( yb, far, t1 ), LAWN ), new( x, MathX.Lerp( ya, far, t1 ), LAWN ) ); } } );
			In( "lawn", () => Up4( GRASS, new( x, far, LAWN ), new( x + 2, far, LAWN ), new( x + 2, end, -.08f ), new( x, end, -.08f ) ) );
		}
		In( "lawn", () => { foreach ( var (x, o) in new[] { (E0, -1.5f), (E1, 1.5f) } ) Up4( GRASS, new( x, Yc( x ) + s * 4.17f, .14f ), new( x, far, LAWN ), new( x + o, far, -.08f ), new( x + o, Yc( x ) + s * 4.17f, -.08f ) ); } );
	}
	// turning circle at the lane end
	var hub = new Vector3( -913, Yc( -913 ), lift + .035f ); In( "natural", () => { for ( int i = 0; i < 32; i++ ) { Vector3 Q( int j, float r, float z ) => new( hub.x + MathF.Cos( j * MathF.PI / 16 ) * r, hub.y + MathF.Sin( j * MathF.PI / 16 ) * r, z ); foreach ( var (r0, r1, z0, z1) in new[] { (.01f, 4f, hub.z + .03f, hub.z + .015f), (4f, 8.6f, hub.z + .015f, hub.z - .01f), (8.6f, 9.1f, hub.z - .01f, -.2f) } ) Up4( ASPH, Q( i, r0, z0 ), Q( i, r1, z1 ), Q( i + 1, r1, z1 ), Q( i + 1, r0, z0 ) ); } } );
	In( "kerb", () => { for ( int i = 0; i < 32; i++ ) { float am = (i + .5f) * MathF.PI / 16; if ( MathF.Cos( am ) > .8f ) continue; Vector3 Q( int j, float r, float z ) => new( hub.x + MathF.Cos( j * MathF.PI / 16 ) * r, hub.y + MathF.Sin( j * MathF.PI / 16 ) * r, z ); Quad( CC, Q( i, 8.6f, .15f ), Q( i, 8.6f, -.1f ), Q( i + 1, 8.6f, -.1f ), Q( i + 1, 8.6f, .15f ) ); Up4( CC, Q( i, 8.6f, .15f ), Q( i, 8.76f, .15f ), Q( i + 1, 8.76f, .15f ), Q( i + 1, 8.6f, .15f ) ); Quad( CC, Q( i, 8.76f, -.1f ), Q( i, 8.76f, .15f ), Q( i + 1, 8.76f, .15f ), Q( i + 1, 8.76f, -.1f ) ); } } );
	// drives and front paths
	void Ramp( string key, string m, float x0, float x1, float ya, float za, float yb, float zb, float joint )
	{
		if ( yb < ya ) (ya, yb, za, zb) = (yb, ya, zb, za); int n = Math.Max( 1, (int)MathF.Round( (yb - ya) / joint ) );
		for ( int i = 0; i < n; i++ ) { float a = ya + (yb - ya) * i / n + .006f, b = ya + (yb - ya) * (i + 1) / n - .006f, z0 = MathX.Lerp( za, zb, i / (float)n ), z1 = MathX.Lerp( za, zb, (i + 1f) / n ); In( key, () => { Quad( m, new( x0, a, z0 ), new( x1, a, z0 ), new( x1, b, z1 ), new( x0, b, z1 ) ); Quad( m, new( x0, b, .02f ), new( x0, a, .02f ), new( x0, a, z0 ), new( x0, b, z1 ) ); Quad( m, new( x1, a, .02f ), new( x1, b, .02f ), new( x1, b, z1 ), new( x1, a, z0 ) ); Quad( m, new( x0, a, .02f ), new( x1, a, .02f ), new( x1, a, z0 ), new( x0, a, z0 ) ); Quad( m, new( x1, b, .02f ), new( x0, b, .02f ), new( x0, b, z1 ), new( x1, b, z1 ) ); } ); }
	}
	float gz = FF - .2f; Ramp( "drive", SLAB, -811.7f, -806.1f, Yc( -809 ) + 6.95f, .15f, 573.9f, gz, 2.1f ); Ramp( "drive", SLAB, -851.7f, -848.1f, Yc( -850 ) + 6.95f, .15f, 586.6f, .15f, 2.4f ); Ramp( "drive", SLAB, -818.4f, -815f, Yc( -816.7f ) - 6.95f, .15f, 542.2f, gz, 2.1f );
	Ramp( "walk", SLAB, -815.7f, -814.2f, Yc( -815 ) + 6.92f, .15f, 574.2f, .15f, 1.5f ); Ramp( "walk", SLAB, -860f, -858.5f, Yc( -859 ) + 6.92f, .15f, 575, .15f, 1.5f ); Ramp( "walk", SLAB, -809.95f, -808.45f, Yc( -809 ) - 6.92f, .15f, 547.3f, .15f, 1.5f ); In( "walk", () => Bx( SLAB, -814.2f, -811.8f, 571.6f, 572.9f, .02f, .152f ) );
	// boundary fences and hedges
	foreach ( var (a, b, c, d) in new[] { (-874f, 596f, -802f, 596f), (-874f, 580f, -874f, 596f), (-838f, 580f, -838f, 596f), (-802f, 580f, -802f, 596f), (-874f, 580f, -866.1f, 580f), (-847.6f, 580f, -838f, 580f), (-838f, 580.5f, -826.6f, 580.5f), (-805.5f, 580f, -803.1f, 580f), (-826f, 524.5f, -798f, 524.5f), (-826f, 524.5f, -826f, 541f), (-798f, 524.5f, -798f, 541f), (-803.4f, 541f, -798f, 541f), (-826f, 541f, -818.9f, 541f) } ) { Fence( a, b, c, d, 1.75f, "fence" ); cancellationToken.ThrowIfCancellationRequested(); }
	foreach ( var (a, b) in new[] { (-874f, -860.2f), (-858.3f, -852.2f) } ) { float ya = Yc( a ) + 7.25f, yb = Yc( b ) + 7.25f; Fence( a, ya, b, yb, .95f, "white" ); } Fence( -874, Yc( -874 ) + 7.25f, -874, 580, .95f, "white" );
	foreach ( float y in new[] { 550.9f, 547.6f, 544.3f } ) P( "beech_hedge_40x128", -798.4f, y, LAWN, 0, 1, true, new Color( .9f, 1, .75f ) ); foreach ( float y in new[] { 569.5f, 572.8f, 576.1f } ) P( "beech_hedge_40x128", -837.6f, y, LAWN, 0, 1, true, new Color( .9f, 1, .75f ) );
	// street furniture
	foreach ( var (x, s) in new[] { (-790f, 1), (-834f, 1), (-880f, 1), (-812f, -1), (-864f, -1) } ) P( "street_lamp_short", x, Yc( x ) + s * 4.75f, .14f, s > 0 ? -90 : 90, .85f ); float[] tp = { -781, -823, -862, -901 }; foreach ( float x in tp ) P( "telegraph_pole", x, Yc( x ) - 7.6f, .1f, 90 );
	void Wire( Vector3 a, Vector3 b, float sag, int n = 8 ) => In( "wire", () => { Vector3 Q( int i ) { float t = i / (float)n; return Vector3.Lerp( a, b, t ) - Vector3.Up * sag * 4 * t * (1 - t); } for ( int i = 0; i < n; i++ ) Cap( PL, Q( i ), Q( i + 1 ), .014f, .014f ); } );
	for ( int i = 0; i + 1 < tp.Length; i++ ) foreach ( float d in new[] { -.24f, .24f } ) Wire( new( tp[i], Yc( tp[i] ) - 7.6f + d, 7.75f ), new( tp[i + 1], Yc( tp[i + 1] ) - 7.6f + d, 7.75f ), .8f ); Wire( new( -823, Yc( -823 ) - 7.6f, 7.7f ), new( -814.6f, 545.1f, 5.6f ), .25f ); Wire( new( -823, Yc( -823 ) - 7.6f, 7.7f ), new( -826.9f, 577, 3.0f ), .4f ); Wire( new( -862, Yc( -862 ) - 7.6f, 7.7f ), new( -866, 573.8f, 3.4f ), .4f );
	Mailbox( -812.9f, Yc( -812.9f ) + 4.65f, -90 ); Mailbox( -857.6f, Yc( -857.6f ) + 4.65f, -90 ); Mailbox( -813.6f, Yc( -813.6f ) - 4.65f, 90 ); P( DEAD, -783, Yc( -783 ) + 4.8f, .13f, 0, .9f );
	foreach ( var (x, y, t) in new[] { (-805.2f, 578.6f, 0f), (-805.2f, 577.8f, 4f), (-852.6f, 582.4f, 5f), (-819.5f, 543.6f, 184f), (-819.5f, 542.8f, 178f) } ) P( WBIN, x, y, .13f, t, .9f, true, x > -806 && y > 578 ? new Color( .5f, .6f, .75f ) : (Color?)null ); P( "vista_car", -850, 571.8f, .15f, 90 ); P( "vista_pickup", -807.6f, 570.4f, .19f, 90 );
	// back gardens
	P( "bench_table_01", -859, 590.5f, LAWN, 12 ); var gt = P( TABLE, -815.4f, 586.9f, .2f, 90 ); gt.WorldScale = new Vector3( 1, .8f, .8f ); foreach ( var (x, y, t) in new[] { (-815.9f, 586.1f, 90f), (-814.8f, 587.8f, -95f), (-813.9f, 586.9f, 180f) } ) P( PCHAIR, x, y, .2f, t ); P( PCHAIR, -808.5f, 534.9f, .2f, 60 ); P( "wheelbarrow", -834.8f, 594, LAWN, 20 );
	Bed2D( -837.6f, -827, 594.4f, 595.7f ); Bed2D( -873.6f, -862, 594.4f, 595.7f ); Bed2D( -825.6f, -812, 524.9f, 526f ); for ( int i = 0; i < 6; i++ ) { Shrub( -836.5f + i * 1.8f, 595, .85f ); Shrub( -872.5f + i * 1.9f, 595, .85f ); Shrub( -824.6f + i * 2.2f, 525.4f, .85f ); Flowers( -835.8f + i * 1.8f, 594.7f ); Flowers( -823.6f + i * 2.2f, 525.6f ); }
	 foreach ( var (id, x, y, s) in new[] { ("weed_tree_large", -821.5f, 570.6f, .75f), ("oak_tree_3", -868.5f, 569.8f, .7f), ("weed_tree_large", -801.8f, 549.2f, .7f), ("oak_tree_3", -832.5f, 589.5f, .6f), ("oak_tree_3", -869, 589.5f, .85f), ("oak_tree_3", -803.5f, 529.5f, .55f), ("oak_tree_3", -790.5f, 573, .95f), ("weed_tree_large", -786, 584, .9f), ("oak_tree_3", -787, 541, .65f), ("oak_tree_3", -870, 541, .9f), ("oak_tree_3", -880, 532, .8f), ("weed_tree_large", -890, 543, 1f), ("oak_tree_3", -889, 584, .8f), ("oak_tree_3", -897, 573, 1f), ("weed_tree_large", -881, 574, .85f) } ) P( id, x, y, .08f, R( 0, 360 ), s, true );
	for ( int i = 0; i < 34; i++ ) { float x = R( -902, -879 ); bool n = i % 2 == 0; float y = n ? R( 572, 596 ) : R( 524, 545 ); P( new[] { "grass_clump_a", "grass_clump_b", "tallgrass_c", "weed_tree_small", "weed_tree_small" }[rnd.Next( 5 )], x, y, .1f, R( 0, 360 ), R( .6f, .95f ), false ); } for ( int i = 0; i < 14; i++ ) { float x = R( -796, -780 ); P( rnd.Next( 2 ) == 0 ? "grass_clump_a" : "weed_tree_small", x, i % 2 == 0 ? R( 578, 595 ) : R( 525, 538 ), .1f, R( 0, 360 ), R( .5f, .8f ), false ); }
	// vacant plot: panel fence, open gateway, sign, materials along the west edge
	void Panels( float x0, float y0, float x1, float y1, int n ) { var a = new Vector2( x0, y0 ); var b = new Vector2( x1, y1 ); float len = (b - a).Length / n, t = MathF.Atan2( y1 - y0, x1 - x0 ) * 180 / MathF.PI; for ( int i = 0; i < n; i++ ) { var q = a + (b - a) * i / n; var g = P( "fence_panel_large", q.x, q.y, .19f, t, 1 ); g.WorldScale = new Vector3( len / 3.34f, 1, 1 ); P( "fencing_feet", q.x, q.y, LAWN, t, 1.3f ); } P( "fencing_feet", b.x, b.y, LAWN, t, 1.3f ); }
	Panels( -857.5f, 524.2f, -830.5f, 524.2f, 8 ); Panels( -857.5f, 524.2f, -857.5f, 552.6f, 9 ); Panels( -830.5f, 524.2f, -830.5f, 553f, 9 ); Panels( -857.5f, 552.6f, -846.2f, 552.9f, 3 ); Panels( -840.8f, 553, -830.5f, 553, 3 ); Panels( -846.2f, 552.9f, -847.3f, 549.8f, 1 );
	In( "natural", () => Up4( GRAV, new( -846, 550.6f, .132f ), new( -841, 550.6f, .132f ), new( -841, 553.5f, .145f ), new( -846, 553.4f, .145f ) ) );
	foreach ( var (id, x, y, t) in new[] { ("plywood_stack", -856.3f, 528.5f, 0f), (PALLET, -856.2f, 531.4f, 0f), ("bulkbaga2", -856.2f, 534.2f, 8f), ("bulkbaga2", -856.1f, 535.6f, -5f), ("pipe_stack", -856.5f, 539, 0f), (MIXER, -856.3f, 541.8f, 30f), ("wheelbarrow", -856.2f, 543.6f, 100f), (PALLET, -856.2f, 546.2f, 3f), (CONE, -846.6f, 554.2f, 0f), (CONE, -840.4f, 554.2f, 0f) } ) P( id, x, y, id == CONE ? .15f : LAWN, t, id == MIXER ? 1.5f : 1 );
	In( "natural", () => { for ( int l = 0; l < 6; l++ ) for ( int i = 0; i < 5; i++ ) for ( int j = 0; j < 4; j++ ) { bool q = l % 2 == 0; float x = -857.0f + (q ? i * .23f : j * .29f), y = 530.7f + (q ? j * .33f : i * .27f); Bx( BRICK_A, x, x + (q ? .215f : .27f), y, y + (q ? .315f : .25f), LAWN + .2f + l * .12f, LAWN + .315f + l * .12f ); } } );
	In( "fence", () => { for ( int l = 0; l < 4; l++ ) for ( int i = 0; i < 6; i++ ) Bx( FW, -857.0f + i * .19f, -856.84f + i * .19f, 545.0f, 548.2f, LAWN + .2f + l * .06f, LAWN + .25f + l * .06f ); } ); P( "constructionzonesign", -839, 553.08f, 1.35f, 90, 1.6f, false );
	In( "fence", () => { foreach ( float x in new[] { -837f, -834.2f } ) Bx( FW, x - .05f, x + .05f, 551.6f, 551.7f, 0, 4.05f ); } ); In( "sign", () => Bx( WD, -837.2f, -834f, 551.71f, 551.75f, 2.4f, 4.05f ) ); In( "navy", () => Bx( PL, -837.2f, -834f, 551.75f, 551.756f, 3.5f, 4.05f ) );
	void Words( string text, float x, float y, float z, float size, Color c, float turn ) { var g = new GameObject( true, "Lettering" ); g.Parent = home; g.WorldPosition = T( new Vector3( x, y, z ) ) * U; g.WorldRotation = Rotation.FromYaw( turn ); var t = g.Components.Create<TextRenderer>(); t.Text = text; t.FontSize = 64; t.Scale = size; t.Color = c; }
	Words( "FERNHOLLOW LOT 16", -835.6f, 551.765f, 3.77f, .2f, Color.White, -90 ); Words( "BUILDING PLOT  22 x 26 m", -835.6f, 551.765f, 3.2f, .15f, Color.Black, -90 ); Words( "Permit approved. Services at kerb.", -835.6f, 551.765f, 2.8f, .1f, Color.Black, -90 );
}
Close();
return new { faceTotal, doorCount, objects = root.GetAllObjects( true ).Count(), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
