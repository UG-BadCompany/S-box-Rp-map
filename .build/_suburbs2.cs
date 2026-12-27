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

#line 1 "suburbs2.cs"
// Alder Court: six more enterable homes (two townhouses, a large house with a pool, bungalow, mid-century, gambrel) and a pocket park.
// The helper section is the one from suburbs.cs; only the root name and the lamp rule differ.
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
var root = Root( "Alder Court" ); var rnd = new Random( 23 ); float R( float a, float b ) => a + (float)rnd.NextDouble() * (b - a);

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

// ================================================================ 1. Townhouses: brick unit furnished, siding unit empty
Open( "Townhouses 21 and 23", new Vector3( -823, 669, 75 ), 0 );
{
	float f = FF, fc = f + 2.6f, f2 = f + 2.9f, p = f2 + 2.72f, W = 13.2f, D = 10, m = 6.6f, o = .45f, r = .35f, k = .6f, zt = p + .17f, ze = zt - k * o;
	for ( int u = 0; u < 2; u++ )
	{
		float b = u == 0 ? .2f : 6.75f; string dr = u == 0 ? "curtA" : null, st = u == 0 ? "grid" : null;
		Hole( "F", true, 0, .2f, b + 1, b + 2.1f, f, f + 2.12f, 1, 1, u == 0 ? "wooden_door_01e" : "wooden_door_01c", null, 90, u == 0 ? new Color( .1f, .22f, .16f ) : new Color( .5f, .16f, .1f ) ); Hole( "W", true, 0, .2f, b + 3.2f, b + 5.4f, f + .6f, f + 2.1f, 2, 0, st, dr ); Hole( "W", true, 0, .2f, b + 3.3f, b + 5.3f, f2 + .8f, f2 + 2.1f, 2, 0, st, dr ); Hole( "W", true, 0, .2f, b + .65f, b + 1.55f, f2 + .8f, f2 + 2.1f, 1, 0, st );
		Hole( "S", true, D, D - .2f, b + 3, b + 5.4f, f, f + 2.12f ); Hole( "W", true, D, D - .2f, b + .7f, b + 1.4f, f + 1.4f, f + 2.1f ); Hole( "W", true, D, D - .2f, b + 3.2f, b + 5.2f, f2 + .8f, f2 + 2.1f, 2, 0, st, dr ); Hole( "W", true, D, D - .2f, b + 1.2f, b + 1.9f, f2 + 1.4f, f2 + 2.1f );
		if ( u == 1 ) { Hole( "W", false, W, W - .2f, 1.8f, 3.1f, f + .8f, f + 2.1f ); Hole( "W", false, W, W - .2f, 7.4f, 8.6f, f + 1.05f, f + 2.1f ); Hole( "W", false, W, W - .2f, 1.8f, 3.1f, f2 + .8f, f2 + 2.1f ); Hole( "W", false, W, W - .2f, 7, 8.2f, f2 + .8f, f2 + 2.1f ); } else Hole( "W", false, 0, .2f, 6.4f, 7, f2 + .8f, f2 + 2.1f, 1, 0, st );
		Hole( "O", false, b + 2.2f, b + 2.32f, 2.5f, 4.1f, f, f + 2.2f ); Hole( "O", false, b + 2.2f, b + 2.32f, 6.08f, 7.13f, f, f + 2.1f ); Hole( "D", true, 7.2f, 7.32f, b + 1.05f, b + 2.1f, f, f + 2.1f ); Hole( "O", true, 5, 5.12f, b + 3.8f, b + 5.4f, f, f + 2.2f );
		Hole( "D", false, b + 2.2f, b + 2.32f, 3.3f, 4.35f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, b + 2.2f, b + 2.32f, 6.05f, 7.1f, f2, f2 + 2.1f ); Hole( "D", true, 7.2f, 7.32f, b + 1.05f, b + 2.1f, f2, f2 + 2.1f, 1, 1 );
		Fit( u == 0 );
		string w1 = u == 0 ? "wSand" : "wWhite", w2 = u == 0 ? "wGrey" : "wWhite", w3 = u == 0 ? "wGreen" : "wWhite";
		Room( b, .2f, b + 2.2f, 7.2f, f, 2.6f, w1, "oak", null ); Room( b + 2.32f, .2f, b + 6.25f, 5, f, 2.6f, w1, "oak" ); Room( b + 2.32f, 5.12f, b + 6.25f, 9.8f, f, 2.6f, w1, "tile" ); Room( b, 7.32f, b + 2.2f, 9.8f, f, 2.6f, "wWhite", "tile" );
		Room( b, .2f, b + 2.2f, 7.2f, f2, 2.6f, w1, null ); Room( b + 2.32f, .2f, b + 6.25f, 4.6f, f2, 2.6f, w2, "carpet" ); Room( b + 2.32f, 4.72f, b + 6.25f, 9.8f, f2, 2.6f, w3, "carpetB" ); Room( b, 7.32f, b + 2.2f, 9.8f, f2, 2.6f, "tile", "tile" );
		Stair( b, b + 1.05f, 2.3f, f, f2, fc, 16, .25f, 1, w1 ); Well( b, b + 1.05f, 2.05f, 6.05f, fc, f2, 1, w1 ); Sheet( "ceiling", PL, false, fc, b, b + 2.2f, .2f, 7.2f, b, b + 1.05f, 2.05f, 6.05f ); Sheet( "natural", OAK, true, f2, b, b + 2.2f, .2f, 7.2f, b, b + 1.05f, 2.05f, 6.05f );
		// fitted kitchen and bathrooms in both
		string cab = u == 0 ? "cabB" : "cabW", tp = u == 0 ? "topB" : "top"; float R1 = b + 6.25f; Units( cab, tp, false, R1, -1, 5.14f, 6.4f, f ); P( "old_cooker", R1 - .4f, 6.82f, f, 180 ); Units( cab, tp, false, R1, -1, 7.24f, 9.0f, f, 8 ); P( "fridge", R1 - .36f, 9.4f, f, 180, .8f ); Splash( false, R1, -1, 5.14f, 9.0f, f, u == 0 ? .5f : .15f ); Uppers( cab, false, R1, -1, 5.14f, u == 0 ? 9f : 7.2f, f );
		P( WC, b + .8f, 9.25f, f, -90 ); P( SINK, b + .02f, 8.2f, f, 0, .8f ); Bathroom( b + 1.1f, 9.34f, 0, b + .54f, 7.72f, 0, b + .01f, 8.48f, 0, f2 );
		Bulb( b + 1.65f, 1.2f, fc ); Bulb( b + 1.65f, 6.5f, fc ); Bulb( b + 4.3f, 2.6f, fc ); Bulb( b + 4.3f, 7.4f, fc ); Bulb( b + 1.1f, 8.6f, fc ); Bulb( b + 1.6f, 4.4f, f2 + 2.6f ); Bulb( b + 4.3f, 2.4f, f2 + 2.6f ); Bulb( b + 4.3f, 7.2f, f2 + 2.6f ); Bulb( b + 1.1f, 8.4f, f2 + 2.6f );
		Glow( b + 3.6f, 3, fc - .4f, 7 ); Glow( b + 3.4f, 7.4f, fc - .4f, 6 ); if ( u == 0 ) { Glow( 6.6f, 2.9f, f2 + 2.2f, 8.5f, 1.5f ); Glow( 6.6f, 7.4f, f2 + 2.2f, 8.5f, 1.5f ); }
		// entrance step, hood, services, back terrace
		In( "walk", () => Bx( SLAB, b + .7f, b + 2.4f, -1.1f, 0, 0, f ) ); Steps( b + .7f, b + 2.4f, -1.1f, f, LAWN ); Hood( b + 1.55f, 0, f + 2.62f, 1.9f, u == 0, "roofA" ); Porch( b + .72f, 0, -90, f ); In( "walk", () => { Bx( SLAB, b + 2.8f, b + 5.6f, D, D + .7f, 0, f ); Bx( SLAB, b + .8f, b + 6, D + .3f, D + 3.6f, 0, .2f ); } ); Porch( b + 2.7f, D, 90, f ); Condenser( b + .3f, D + 1.1f, 90 );
	}
	P( SOFA2, 4.7f, 3.95f, f, -90 ); P( LOWT, 4.7f, 2.75f, f, 90, .8f ); Tv( true, .2f, 1, 4.5f, f ); P( PIC1, 2.525f, 1.6f, f + 1.6f, 0, 1.2f, false ); In( "rug", () => Bx( PL, 3.4f, 6, 1.9f, 3.4f, f, f + .012f ) );
	var tt = P( TABLE, 3.6f, 8.1f, f, 0 ); tt.WorldScale = new Vector3( .9f, .75f, .8f ); P( CHAIR, 3.05f, 8.1f, f, 0, .92f ); P( CHAIR, 4.2f, 8.1f, f, 180, .92f ); P( "microwave", 6.15f, 5.7f, f + .9f, 180 ); P( "toaster", 6.2f, 7.5f, f + .9f, 90 );
	Bed( false, 6.45f, -1, 1.7f, 1.55f, f2, "softR" ); Stand( false, 6.45f, -1, .62f, f2 ); Stand( false, 6.45f, -1, 2.8f, f2 ); P( "wardrobe01", 5.4f, 4.2f, f2, -90 ); Bed( false, 6.45f, -1, 7.3f, 1, f2, "softB" ); Stand( false, 6.45f, -1, 8.15f, f2 ); P( "cabinet_a3", 2.8f, 8.6f, f2, 0 ); P( PIC2, 2.525f, 8.6f, f2 + 1.6f, 0, 1.3f, false );
	// walls: brick unit, siding unit
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, m), (true, D, 1, 0f, m), (false, 0f, -1, 0f, D) } ) { Skin( "natural", BRICK_B, "flat", ax, c, n, a, b, 0, p ); In( "kerb", () => Wb( CC, ax, c, n, a, b, 0, .03f, f2 - .28f, f2 - .1f ) ); } Skin( "natural", BRICK_B, "flat", false, 0, -1, 0, D, p, p + 3, (0, D, p, 3) );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, m, W), (true, D, 1, m, W), (false, W, 1, 0f, D) } ) { Skin( "ochre", WD, "lap", ax, c, n, a, b, f - .06f, p ); foreach ( var (s0, s1) in ax ? n < 0 ? new[] { (m, 7.45f), (9.15f, W) } : new[] { (m, 9.5f), (12.4f, W) } : new[] { (a, b) } ) Plinth( BRICK_B, ax, c, n, s0, s1, f - .05f ); In( "white", () => Wb( WD, ax, c, n, a, b, 0, .04f, f2 - .3f, f2 - .08f ) ); } Skin( "ochre", WD, "lap", false, W, 1, 0, D, p, p + 3, (0, D, p, 3) );
	Corner( W, 0, 1, -1, f - .06f, p ); Corner( W, D, 1, 1, f - .06f, p ); In( "white", () => { Bx( WD, m - .07f, m + .07f, -.045f, 0, f - .06f, p ); Bx( WD, m - .07f, m + .07f, D, D + .045f, f - .06f, p ); } );
	float gl = 9.3f, gr = 12.8f, gm = 11.05f, gh = 1.75f, q0 = -.45f; Skin( "ochre", WD, "lap", true, 0, -1, gl, gr, p, p + k * gh, (gl, gr, p, k * gh) ); In( "white", () => Bx( WD, gl, gr, -.045f, 0, p - .1f, p + .05f ) );
	Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, -r, -o, gl, -o, gl, 5, -r, 5 ); Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, gl, 0, gm, gh, gm, 5, gl, 5 ); Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, gm, gh, gr, 0, gr, 5, gm, 5 ); Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, gr, -o, W + r, -o, W + r, 5, gr, 5 ); Slope( "roofA", ROOF, 0, D, 0, -1, zt, k, W + r, D + o, -r, D + o, -r, 5, W + r, 5 );
	Slope( "roofA", ROOF, gl, 0, 1, 0, zt, k, gl, q0, gm, q0, gm, gh, gl, 0 ); Slope( "roofA", ROOF, gl, 0, 1, 0, zt, k, gl - .3f, q0, gl, q0, gl, 0, gl - .3f, -.3f ); Slope( "roofA", ROOF, gr, 0, -1, 0, zt, k, gm, q0, gr, q0, gr, 0, gm, gh ); Slope( "roofA", ROOF, gr, 0, -1, 0, zt, k, gr, q0, gr + .3f, q0, gr + .3f, -.3f, gr, 0 );
	Rake( new( gl - .3f, q0, zt - k * .3f ), new( gm, q0, zt + k * gh ) ); Rake( new( gm, q0, zt + k * gh ), new( gr + .3f, q0, zt - k * .3f ) ); Ridge( "roofA", new( gm, q0, zt + k * gh ), new( gm, gh, zt + k * gh ), k ); Eave( true, 0, -1, -r, gl - .3f, o, ze, -r, gl, .25f, 6.35f ); Eave( true, 0, -1, gr + .3f, W + r, o, ze, gr, W + r ); Eave( true, D, 1, -r, W + r, o, ze, -r, W + r, .25f, W - .25f );
	foreach ( float x in new[] { -r, W + r } ) { Rake( new( x, -o, ze ), new( x, 5, zt + 3 ) ); Rake( new( x, 5, zt + 3 ), new( x, D + o, ze ) ); } Ridge( "roofA", new( -r, 5, zt + 3 ), new( W + r, 5, zt + 3 ), k ); Chimney( BRICK_B, 6.1f, 7.1f, 4.6f, 5.4f, p + 2.2f, p + 4.1f );
	Meter( -.03f, 2.2f, 180, f ); Meter( W + .03f, 5.2f, 0, f ); Bed2D( 2.9f, 6.4f, -.9f, -.05f ); Bed2D( 9.5f, 13, -.9f, -.05f ); foreach ( float x in new[] { 3.4f, 4.7f, 5.9f, 10, 11.3f, 12.5f } ) { Shrub( x, -.5f, .7f ); Flowers( x + .6f, -.7f ); } Fence( m, D + .3f, m, 21.8f, 1.75f, "fence" );
}
Close();

// ================================================================ 2. Large house with pool, furnished
Open( "Alder House 20", new Vector3( -866, 670, 75 ), 0 );
{
	trim = "bronze"; float f = FF, fc = f + 2.9f, f2 = f + 3.2f, c2 = f2 + 2.7f, p = c2 + .12f, wp = f + 3.32f, gp = f + 2.72f, g = f - .2f;
	foreach ( float s in new[] { 8.2f, 16.7f } ) { Hole( "W", true, 0, .2f, s, s + 2.1f, f + .3f, f + 2.4f, 2, 0, "grid", "curtA" ); Hole( "W", true, 0, .2f, s, s + 2.1f, f2 + .5f, f2 + 2.2f, 2, 0, "grid", "curtB" ); }
	Hole( "F", true, 0, .2f, 12.9f, 14.1f, f, f + 2.2f, 1, 0, "wooden_door_01e", null, 92, new Color( .16f, .1f, .07f ) ); Hole( "W", true, 0, .2f, 12.3f, 12.68f, f + .1f, f + 2.23f, 1, 0, "fixed" ); Hole( "W", true, 0, .2f, 14.32f, 14.7f, f + .1f, f + 2.23f, 1, 0, "fixed" ); Hole( "W", true, 0, .2f, 12.4f, 14.6f, f2 + .3f, f2 + 2.2f, 2, 0, "grid" );
	Hole( "W", true, 1.5f, 1.7f, 1.6f, 5.4f, f + .4f, f + 2.6f, 4, 0, "grid", "curtA" ); Hole( "W", false, 0, .2f, 2.4f, 3.6f, f + .4f, f + 2.6f, 1, 0, "grid" ); Hole( "W", false, 0, .2f, 7.4f, 8.6f, f + .4f, f + 2.6f, 1, 0, "grid" ); Hole( "S", true, 9.5f, 9.3f, 1.8f, 5.2f, f, f + 2.3f );
	Hole( "W", true, 10, 9.8f, 8.1f, 10.3f, f + .5f, f + 2.4f, 2, 0, "grid" ); Hole( "S", true, 10, 9.8f, 12, 15, f, f + 2.3f ); Hole( "W", true, 10, 9.8f, 17.3f, 19.1f, f + 1.05f, f + 2.3f, 2 ); Hole( "W", true, 10, 9.8f, 8.6f, 9.8f, f2 + 1.2f, f2 + 2.2f, 1, 0, "grid" ); Hole( "W", true, 10, 9.8f, 13, 14, f2 + 1.2f, f2 + 2.2f ); Hole( "W", true, 10, 9.8f, 16.8f, 18.8f, f2 + .5f, f2 + 2.2f, 2, 0, "grid", "curtB" );
	Hole( "H", true, .6f, .8f, 20.9f, 25.7f, g, f + 2.05f ); Hole( "W", false, 26.8f, 26.6f, 3.4f, 4.8f, f + .9f, f + 2.1f );
	Hole( "O", false, 11.4f, 11.28f, 1.5f, 3.1f, f, f + 2.4f ); Hole( "O", false, 11.4f, 11.28f, 4.28f, 5.4f, f, f + 2.2f ); Hole( "D", false, 9.12f, 9, 4.3f, 5.35f, f, f + 2.1f ); Hole( "O", true, 5.6f, 5.72f, 9.5f, 10.8f, f, f + 2.2f ); Hole( "O", false, 7.2f, 7, 6.4f, 8.8f, f, f + 2.4f ); Hole( "O", false, 11.28f, 11.4f, 8.2f, 9.5f, f, f + 2.3f ); Hole( "O", true, 7.8f, 7.92f, 11.9f, 14.2f, f, f + 2.4f );
	Hole( "D", false, 15.6f, 15.72f, .55f, 1.65f, f, f + 2.1f ); Hole( "O", false, 15.6f, 15.72f, 8.2f, 9.5f, f, f + 2.3f ); Hole( "D", false, 19.8f, 20, 4.85f, 5.95f, f, f + 2.1f );
	Hole( "D", false, 11.4f, 11.28f, 1.2f, 2.3f, f2, f2 + 2.1f ); Hole( "D", true, 6, 6.12f, 9.9f, 11, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, 15.6f, 15.72f, .6f, 1.7f, f2, f2 + 2.1f ); Hole( "D", false, 15.6f, 15.72f, 6.7f, 7.75f, f2, f2 + 2.1f ); Hole( "D", true, 7.8f, 7.92f, 11.6f, 12.7f, f2, f2 + 2.1f );
	Fit( false );
	Room( 11.4f, .2f, 15.6f, 7.8f, f, 2.9f, "wSand", "oak", null ); Room( 7.2f, .2f, 11.28f, 4, f, 2.9f, "wTerra", "oak" ); Room( 7.2f, 4.12f, 9, 5.6f, f, 2.9f, "tile", "tile" ); Room( 9.12f, 4.12f, 11.28f, 5.6f, f, 2.9f, "wSand", "oak" ); Room( 7.2f, 5.72f, 11.28f, 9.8f, f, 2.9f, "wSand", "oak" ); Room( 15.72f, .2f, 19.8f, 4.6f, f, 2.9f, "wGreen", "carpet" ); Room( 15.72f, 4.72f, 19.8f, 9.8f, f, 2.9f, "wWhite", "tile" ); Room( 11.4f, 7.92f, 15.6f, 9.8f, f, 2.9f, "wSand", "oak" );
	Room( .2f, 1.7f, 6.98f, 9.3f, f, 3.2f, "wSand", "oak" ); Room( 20.02f, .8f, 26.6f, 7.9f, g, 2.8f, "wGrey", "conc" ); In( "walk", () => Bx( SLAB, 20, 20.3f, 4.75f, 6.05f, g, g + .1f ) );
	Room( 11.4f, .2f, 15.6f, 7.8f, f2, 2.7f, "wSand", null ); Room( 7.2f, .2f, 11.28f, 6, f2, 2.7f, "wBlue", "carpet" ); Room( 7.2f, 6.12f, 11.28f, 9.8f, f2, 2.7f, "tile", "tile" ); Room( 15.72f, .2f, 19.8f, 4.6f, f2, 2.7f, "wTerra", "carpet" ); Room( 15.72f, 4.72f, 19.8f, 9.8f, f2, 2.7f, "wGreen", "carpetB" ); Room( 11.4f, 7.92f, 15.6f, 9.8f, f2, 2.7f, "tile", "tile" );
	Stair( 14.4f, 15.6f, 2.4f, f, f2, fc, 18, .25f, -1, "wSand" ); Well( 14.4f, 15.6f, 2.15f, 6.65f, fc, f2, -1, "wSand" ); Sheet( "ceiling", PL, false, fc, 11.4f, 15.6f, .2f, 7.8f, 14.4f, 15.6f, 2.15f, 6.65f ); Sheet( "natural", OAK, true, f2, 11.4f, 15.6f, .2f, 7.8f, 14.4f, 15.6f, 2.15f, 6.65f );
	// render walls on a stone base, with string course and quoins
	void Wall( bool ax, float c, int n, float a, float b, float top, params (float, float)[] gaps ) { Skin( "stucco", PL, "flat", ax, c, n, a, b, 0, top ); In( "stone", () => { float s = a; foreach ( var (g0, g1) in gaps.Append( (b, b) ) ) { if ( g0 > s ) { Wb( CC, ax, c, n, s, g0, 0, .05f, -.05f, f - .06f ); Wb( CC, ax, c, n, s, g0, 0, .07f, f - .06f, f + .02f ); } s = g1; } } ); }
	Wall( true, 0, -1, 7, 20, p, (12, 15) ); Wall( true, 10, 1, 7, 20, p, (11.9f, 15.1f) ); Wall( false, 7, -1, 0, 10, p, (1.5f, 9.5f) ); Wall( false, 20, 1, 0, 10, p, (.6f, 8.1f) ); Wall( true, 1.5f, -1, 0, 7, wp ); Wall( true, 9.5f, 1, 0, 7, wp, (1.7f, 5.3f) ); Wall( false, 0, -1, 1.5f, 9.5f, wp ); Wall( true, .6f, -1, 20, 26.8f, gp, (20.85f, 25.75f) ); Wall( true, 8.1f, 1, 20, 26.8f, gp ); Wall( false, 26.8f, 1, .6f, 8.1f, gp );
	In( "stone", () => { foreach ( var (c, n) in new[] { (0f, -1), (10f, 1) } ) { Wb( CC, true, c, n, 7, 20, 0, .05f, f2 - .32f, f2 - .14f ); Wb( CC, true, c, n, 7, 20, 0, .08f, f2 - .14f, f2 - .08f ); } void Quoin( float x, float y, int nx, int ny, float top ) { for ( int i = 0; f + .06f + i * .32f + .3f < top - .35f; i++ ) { float z = f + .06f + i * .32f; if ( z < f2 - .05f && z + .3f > f2 - .34f ) continue; float a = i % 2 == 0 ? .46f : .3f, b = i % 2 == 0 ? .3f : .46f; Bx( CC, x + nx * .035f, x - nx * a, y + ny * .035f, y, z, z + .29f ); Bx( CC, x + nx * .035f, x, y, y - ny * b, z, z + .29f ); } } foreach ( float x in new[] { 7f, 20f } ) foreach ( float y in new[] { 0f, 10f } ) Quoin( x, y, x < 10 ? -1 : 1, y < 5 ? -1 : 1, p ); Quoin( 0, 1.5f, -1, -1, wp ); Quoin( 0, 9.5f, -1, 1, wp ); Quoin( 26.8f, .6f, 1, -1, gp ); Quoin( 26.8f, 8.1f, 1, 1, gp ); } );
	Hip( "roofD", 7, 20, 0, 10, p, .45f, .6f, 7.55f, 19.45f ); HalfHip( "roofD", 0, 7, 1.5f, 9.5f, wp, .45f, .5f, -1, .6f ); HalfHip( "roofD", 20, 26.8f, .6f, 8.1f, gp, .45f, .5f, 1, 26.2f ); Chimney( BRICK_A, 3.0f, 4.0f, 5.0f, 5.9f, wp + 1.2f, p + 1.6f );
	// columned entrance with a balcony over
	In( "walk", () => Bx( SLAB, 11.7f, 15.3f, -2.4f, 0, 0, f ) ); Steps( 11.7f, 15.3f, -2.4f, f, LAWN ); float pz = f + 2.95f; In( "stone", () =>
	{
		foreach ( float x in new[] { 11.95f, 12.75f, 14.25f, 15.05f } ) { Extrude( CC, Enumerable.Range( 0, 14 ).Select( i => new Vector2( MathF.Cos( i * .4488f ), MathF.Sin( i * .4488f ) ) * .14f ).ToArray(), new( x, -2.15f, f + .12f ), new( x, -2.15f, pz - .42f ), Vector3.Forward ); Bx( CC, x - .19f, x + .19f, -2.34f, -1.96f, f, f + .12f ); Bx( CC, x - .19f, x + .19f, -2.34f, -1.96f, pz - .44f, pz - .34f ); }
		Bx( CC, 11.7f, 15.3f, -2.36f, -1.94f, pz - .34f, pz - .1f ); foreach ( float x in new[] { 11.7f, 15.06f } ) Bx( CC, x, x + .24f, -1.94f, 0, pz - .34f, pz - .1f ); Bx( CC, 11.55f, 15.45f, -2.5f, -.001f, pz - .1f, pz + .03f ); foreach ( float x in new[] { 11.65f, 13.4f, 15.15f } ) Bx( CC, x, x + .2f, -2.45f, -2.25f, pz + .03f, pz + 1.0f );
	} );
	In( "bronze", () => { void Rail( float x0, float y0, float x1, float y1 ) { float l = MathF.Abs( x1 - x0 ) + MathF.Abs( y1 - y0 ); Bx( WD, x0 - .02f, x1 + .02f, y0 - .02f, y1 + .02f, pz + .9f, pz + .95f ); Bx( WD, x0 - .015f, x1 + .015f, y0 - .015f, y1 + .015f, pz + .12f, pz + .15f ); for ( float s = .1f; s < l; s += .12f ) { float x = x0 + (x1 > x0 ? s : 0), y = y0 + (y1 > y0 ? s : 0); Bx( WD, x - .008f, x + .008f, y - .008f, y + .008f, pz + .15f, pz + .9f ); } } Rail( 11.85f, -2.35f, 13.4f, -2.35f ); Rail( 13.6f, -2.35f, 15.15f, -2.35f ); Rail( 11.75f, -2.25f, 11.75f, -.05f ); Rail( 15.25f, -2.25f, 15.25f, -.05f ); } );
	In( "white", () => Bx( WD, 11.95f, 15.05f, -1.94f, 0, pz - .2f, pz - .17f ) ); Porch( 12.05f, 0, -90, f ); Porch( 20.45f, .6f, -90, f ); Porch( 26.2f, .6f, -90, f ); Porch( 11.6f, 10, 90, f ); Porch( 5.6f, 9.5f, 90, f );
	// terrace, raised pool deck and pool (the ground here is solid, so the pool stands in a raised terrace)
	In( "walk", () => Bx( SLAB, 0, 20, 9.5f, 13.4f, 0, f - .02f ) ); Steps( 0, 20, 13.4f, f - .02f, LAWN, 1 ); float dk = 1.3f, bx0 = 6, bx1 = 17, by0 = 15.2f, by1 = 18.6f; In( "stone", () => { Bx( CC, 4.2f, 18.8f, 14.2f, 14.35f, 0, dk - .06f ); Bx( CC, 4.2f, 18.8f, 20.6f, 20.75f, 0, dk - .06f ); Bx( CC, 4.2f, 4.35f, 14.35f, 20.6f, 0, dk - .06f ); Bx( CC, 18.65f, 18.8f, 14.35f, 20.6f, 0, dk - .06f ); } );
	In( "walk", () => { Bx( SLAB, 4.15f, 18.85f, 14.15f, by0, dk - .08f, dk ); Bx( SLAB, 4.15f, 18.85f, by1, 20.8f, dk - .08f, dk ); Bx( SLAB, 4.15f, bx0, by0, by1, dk - .08f, dk ); Bx( SLAB, bx1, 18.85f, by0, by1, dk - .08f, dk ); for ( int i = 0; i < 5; i++ ) Bx( SLAB, 2.55f + i * .32f, 4.2f, 15.6f, 17.6f, 0, LAWN + (i + 1) * (dk - LAWN) / 6 ); } );
	In( "pool", () => { float b = .15f, t = dk - .08f; Quad( TL, new( bx0, by0, b ), new( bx1, by0, b ), new( bx1, by1, b ), new( bx0, by1, b ) ); Quad( TL, new( bx1, by0, b ), new( bx0, by0, b ), new( bx0, by0, t ), new( bx1, by0, t ) ); Quad( TL, new( bx0, by1, b ), new( bx1, by1, b ), new( bx1, by1, t ), new( bx0, by1, t ) ); Quad( TL, new( bx0, by0, b ), new( bx0, by1, b ), new( bx0, by1, t ), new( bx0, by0, t ) ); Quad( TL, new( bx1, by1, b ), new( bx1, by0, b ), new( bx1, by0, t ), new( bx1, by1, t ) ); for ( int i = 0; i < 3; i++ ) Bx( TL, bx0, bx0 + .9f - i * .3f, by0, by0 + 1.6f, .15f + i * .26f, .41f + i * .26f ); } );
	In( "water", () => { for ( int i = 0; i < 11; i++ ) for ( int j = 0; j < 2; j++ ) { float x = bx0 + i, y = by0 + j * 1.7f; faces.Add( (GL, new Vector3[] { new( x, y, dk - .14f ), new( x + 1, y, dk - .14f ), new( x + 1, y + 1.7f, dk - .14f ), new( x, y + 1.7f, dk - .14f ) }, new Vector2[] { new( .35f, .35f ), new( .65f, .35f ), new( .65f, .65f ), new( .35f, .65f ) }) ); } } );
	In( "steel", () => { foreach ( float y in new[] { 17.2f, 17.7f } ) { Vector3 V( float x, float z ) => new( x, y, z ); Cap( GALV, V( bx1 + .4f, dk ), V( bx1 + .4f, dk + .75f ), .045f, .045f ); Cap( GALV, V( bx1 + .4f, dk + .75f ), V( bx1 - .1f, dk + .75f ), .045f, .045f ); Cap( GALV, V( bx1 - .1f, dk + .77f ), V( bx1 - .1f, .4f ), .045f, .045f ); } foreach ( float z in new[] { .45f, .75f, 1.05f } ) Bx( GALV, bx1 - .16f, bx1 - .06f, 17.2f, 17.7f, z, z + .03f ); } );
	void Rails( float x0, float y0, float x1, float y1 ) { float l = MathF.Abs( x1 - x0 ) + MathF.Abs( y1 - y0 ); int n = (int)MathF.Ceiling( l / 1.8f ); In( "bronze", () => { for ( int i = 0; i <= n; i++ ) { float t = i / (float)n, x = x0 + (x1 - x0) * t, y = y0 + (y1 - y0) * t; Bx( WD, x - .025f, x + .025f, y - .025f, y + .025f, dk, dk + 1.05f ); } Bx( WD, x0 - .03f, x1 + .03f, y0 - .03f, y1 + .03f, dk + 1.05f, dk + 1.1f ); } ); In( "glass", () => { int i = faces.Count; Bx( GL, x0, x1 + .008f, y0, y1 + .008f, dk + .06f, dk + 1.0f ); for ( ; i < faces.Count; i++ ) faces[i] = (GL, faces[i].p, new Vector2[] { new( .3f, .3f ), new( .7f, .3f ), new( .7f, .7f ), new( .3f, .7f ) }); } ); }
	Rails( 4.3f, 14.28f, 18.7f, 14.28f ); Rails( 4.3f, 20.68f, 18.7f, 20.68f ); Rails( 18.7f, 14.28f, 18.7f, 20.68f ); Rails( 4.28f, 17.7f, 4.28f, 20.68f ); Rails( 4.28f, 14.28f, 4.28f, 15.5f );
	foreach ( float x in new[] { 7.5f, 9, 13.2f, 14.7f } ) { float y = 18.75f; In( "natural", () => { foreach ( float q in new[] { 0f, .56f } ) { Bx( DARKWD, x + q, x + q + .05f, y, y + 1.8f, dk + .24f, dk + .3f ); foreach ( float e in new[] { .1f, 1.65f } ) Bx( DARKWD, x + q, x + q + .05f, y + e, y + e + .06f, dk, dk + .24f ); } } ); In( "softW", () => Soft( x + .02f, x + .59f, y + .02f, y + 1.28f, dk + .29f, dk + .37f, .03f ) ); In( "white", () => { Vector3 a = new( x + .02f, y + 1.26f, dk + .3f ), b = new( x + .59f, y + 1.26f, dk + .3f ), c = new( x + .59f, y + 1.72f, dk + .78f ), d = new( x + .02f, y + 1.72f, dk + .78f ); var n = new Vector3( 0, -.06f, .06f ); Quad( PL, a + n, b + n, c + n, d + n ); Quad( PL, d, c, b, a ); Quad( PL, a, a + n, d + n, d ); Quad( PL, b, c, c + n, b + n ); Quad( PL, d, d + n, c + n, c ); } ); }
	var tt = P( TABLE, 13.5f, 11.9f, f - .02f, 90 ); tt.WorldScale = new Vector3( 1.1f, 1.1f, .8f ); foreach ( var (x, y, t) in new[] { (12.9f, 11.2f, 90f), (14.1f, 11.2f, 90f), (12.9f, 12.6f, -90f), (14.1f, 12.6f, -90f) } ) P( CHAIR, x, y, f - .02f, t, .92f ); P( "bench_plastic", 8.6f, 10.7f, f - .02f, 90, .85f );
	// great room
	In( "stone", () => { Bx( CC, .2f, .62f, 4.6f, 5.05f, f, f + 1.3f ); Bx( CC, .2f, .62f, 6.05f, 6.5f, f, f + 1.3f ); Bx( CC, .2f, .62f, 5.05f, 6.05f, f + .85f, f + 1.3f ); Bx( CC, .2f, .72f, 4.5f, 6.6f, f + 1.3f, f + 1.38f ); Bx( CC, .2f, .5f, 4.85f, 6.25f, f + 1.38f, f + 3.2f ); Bx( CC, .2f, 1.1f, 4.5f, 6.6f, f, f + .05f ); } ); In( "black", () => Bx( BRICK_B, .2f, .24f, 5.05f, 6.05f, f + .05f, f + .85f ) ); P( PIC1, .51f, 5.55f, f + 2.2f, 0, 1.5f, false );
	P( SOFA2, 3.3f, 3.0f, f, 90 ); P( SOFA2, 4.95f, 5.3f, f, 180 ); P( LOWT, 3.1f, 5.3f, f + .012f, 0 ); In( "rugB", () => Bx( PL, 1.6f, 4.9f, 3.6f, 7, f, f + .012f ) ); P( PIC2, 6.975f, 4.2f, f + 1.65f, 180, 1.6f, false ); Bulb( 3.5f, 3.6f, f + 3.2f ); Bulb( 3.5f, 7.4f, f + 3.2f );
	// dining, study, family room, cloakroom
	var td = P( TABLE, 9.2f, 2.1f, f, 90 ); td.WorldScale = new Vector3( 1.1f, 1.15f, .8f ); foreach ( var (x, y, t) in new[] { (8.6f, 1.35f, 90f), (9.8f, 1.35f, 90f), (8.6f, 2.9f, -90f), (9.8f, 2.9f, -90f) } ) P( CHAIR, x, y, f, t, .92f ); P( "pendant_light", 9.2f, 2.1f, f + 2.5f, 0, 1.4f, false ); In( "black", () => Bx( PL, 9.192f, 9.208f, 2.092f, 2.108f, f + 2.48f, fc ) ); P( PIC1, 9.2f, 3.995f, f + 1.7f, -90, 1.2f, false );
	var ds = P( TABLE, 18.6f, 2.6f, f, 0 ); ds.WorldScale = new Vector3( .9f, .95f, .8f ); P( OCHAIR, 17.7f, 2.6f, f, 0 ); P( MON, 18.75f, 2.6f, f + .755f, 180, 1, false ); P( KEYB, 18.35f, 2.6f, f + .76f, 180, 1, false ); P( DLAMP, 18.7f, 3.2f, f + .755f, 200, 1, false ); P( "modern_shelving_a6", 16.6f, 4.58f, f, -90, 1.1f ); Bulb( 17.8f, 2.4f, fc );
	Tv( true, 5.72f, 1, 8.35f, f ); P( SOFA1, 8.5f, 8.9f, f, -90 ); P( WC, 7.75f, 5.0f, f, 0 ); P( SINK, 7.7f, 4.13f, f, 90, .8f ); Bulb( 8.1f, 4.9f, fc ); Bulb( 10.2f, 4.9f, fc ); Bulb( 9.2f, 7.8f, fc ); Bulb( 12.9f, 1.4f, fc ); Bulb( 12.8f, 5.4f, fc ); Bulb( 13.5f, 8.9f, fc );
	// kitchen with island
	Units( "cabW", "marble", true, 9.8f, -1, 17, 19.8f, f, 18.2f ); Units( "cabW", "marble", false, 19.8f, -1, 6.1f, 7.2f, f ); P( "old_cooker", 19.4f, 7.62f, f, 180 ); Units( "cabW", "marble", false, 19.8f, -1, 8.04f, 9.2f, f ); Splash( true, 9.8f, -1, 17, 19.8f, f, .15f ); Splash( false, 19.8f, -1, 6.1f, 9.8f, f ); Uppers( "cabW", false, 19.8f, -1, 6.1f, 9.2f, f ); P( "fridge", 16.15f, 5.2f, f, 0, .84f ); P( "microwave", 19.45f, 6.6f, f + .9f, 180 ); P( "toaster", 19.5f, 8.5f, f + .9f, 90 );
	In( "navy", () => Bx( WD, 17.1f, 17.9f, 6.75f, 8.15f, f + .1f, f + .86f ) ); In( "black", () => Bx( PL, 17.16f, 17.84f, 6.8f, 8.1f, f, f + .1f ) ); In( "marble", () => Bx( SLAB, 16.9f, 17.98f, 6.65f, 8.25f, f + .86f, f + .91f ) ); Doors( "navy", false, 17.9f, 1, 6.77f, 8.13f, 0, f + .12f, f + .85f, true ); P( "chopping_board_01", 17.4f, 7.4f, f + .91f, 80, 1, false ); foreach ( float y in new[] { 7f, 7.9f } ) { P( "pendant_light", 17.45f, y, f + 2.2f, 0, 1, false ); In( "black", () => Bx( PL, 17.442f, 17.458f, y - .008f, y + .008f, f + 2.18f, fc ) ); }
	// upstairs
	Bed( false, 7.2f, 1, 3.4f, 1.8f, f2, "softB" ); Stand( false, 7.2f, 1, 2.2f, f2 ); Stand( false, 7.2f, 1, 4.6f, f2 ); P( "cabinet_a3", 10.95f, 4.2f, f2, 180 ); P( "wardrobe01", 8.2f, 5.6f, f2, -90 ); P( ARMCH, 7.95f, .95f, f2, 60, .95f ); In( "rugB", () => Bx( PL, 8.2f, 10.3f, 2.1f, 4.7f, f2, f2 + .013f ) ); Bulb( 9.3f, 3, c2 ); Bathroom( 7.68f, 8.4f, 90, 9.5f, 9.27f, -90, 11.27f, 8.4f, 180, f2 ); Bulb( 9.3f, 8, c2 );
	Bed( false, 19.8f, -1, 3.4f, 1.4f, f2, "softR" ); Stand( false, 19.8f, -1, 2.35f, f2 ); P( "wardrobe01", 17.2f, 4.2f, f2, -90 ); Bulb( 17.8f, 2.4f, c2 ); Bed( false, 19.8f, -1, 6.4f, 1.4f, f2, "softG" ); Stand( false, 19.8f, -1, 7.5f, f2 ); P( "cabinet_a3", 16, 5.4f, f2, 0 ); Bulb( 17.8f, 7.4f, c2 ); Bathroom( 14.6f, 9.33f, 0, 13.2f, 9.27f, -90, 14.6f, 7.93f, 90, f2 ); Bulb( 13.4f, 8.8f, c2 ); Bulb( 12.7f, 3, c2 ); Bulb( 12.7f, 6.4f, c2 );
	Bulb( 23.4f, 4.4f, g + 2.8f ); P( "toolchest", 26.2f, 6.9f, g, 180 ); Meter( 26.83f, 6.4f, 0, f ); Condenser( 24.5f, 8.8f, 90 ); Condenser( 22.9f, 8.8f, 90 );
	Glow( 3.6f, 5.6f, f + 2.7f, 8, 1.6f ); Glow( 9.6f, 3.6f, fc - .5f, 8, 1.4f ); Glow( 13, 5.6f, fc - .4f, 8, 1.4f ); Glow( 17.6f, 6.2f, fc - .5f, 8, 1.5f ); Glow( 23.3f, 4.4f, g + 2.4f, 8, 1.4f ); Glow( 9.6f, 5, c2 - .4f, 9, 1.5f ); Glow( 17.4f, 5, c2 - .4f, 9, 1.5f );
	Bed2D( .1f, 6.9f, .3f, 1.42f ); Bed2D( 7.2f, 11.5f, -1.1f, -.08f ); Bed2D( 15.5f, 19.8f, -1.1f, -.08f ); foreach ( float x in new[] { .8f, 2.2f, 3.6f, 5, 6.3f } ) { Shrub( x, .85f, .8f ); Flowers( x + .6f, .6f ); } foreach ( float x in new[] { 7.8f, 9.2f, 10.6f, 16.2f, 17.6f, 19 } ) { Shrub( x, -.6f, .8f ); Flowers( x + .6f, -.85f ); } trim = "white";
}
Close();

// ================================================================ 3. Craftsman bungalow, lightly furnished
Open( "Bungalow 26", new Vector3( -893, 669, 75 ), 0 );
{
	trim = "cream"; float f = FF, p = f + 2.72f, k = .42f, o = .7f, zt = p + .17f, ze = zt - k * o, W = 9, y0 = 2.4f, D = 12.4f, zr = zt + k * 4.5f, r = .55f;
	Hole( "F", true, y0, y0 + .2f, 3.7f, 4.8f, f, f + 2.12f, 1, 1, "wooden_door_01e", null, 90, new Color( .5f, .2f, .1f ) ); Hole( "W", true, y0, y0 + .2f, .9f, 2.9f, f + .7f, f + 2.1f, 2, 0, "grid", "curtA" ); Hole( "W", true, y0, y0 + .2f, 5.9f, 8, f + .7f, f + 2.1f, 2, 0, "grid", "curtA" ); Hole( "W", false, 0, .2f, 4.4f, 6.2f, f + .8f, f + 2.1f, 2, 0, "grid" ); Hole( "W", false, 0, .2f, 8.8f, 10, f + 1.05f, f + 2.1f, 1, 0, "grid" ); Hole( "W", true, D, D - .2f, 2, 3.4f, f + 1.05f, f + 2.1f, 2 ); Hole( "F", true, D, D - .2f, 3.95f, 5.0f, f, f + 2.12f, 1, 1, "wooden_door_01a" ); Hole( "W", true, D, D - .2f, 6.2f, 7.8f, f + .8f, f + 2.1f, 2, 0, "grid" ); Hole( "W", false, W, W - .2f, 3.8f, 5, f + .8f, f + 2.1f, 1, 0, "grid" ); Hole( "W", false, W, W - .2f, 8, 8.7f, f + 1.4f, f + 2.1f );
	Hole( "O", false, 5.2f, 5.32f, 6.14f, 7.2f, f, f + 2.1f ); Hole( "O", true, 7.22f, 7.34f, 1.4f, 3.4f, f, f + 2.2f ); Hole( "D", true, 6.12f, 6, 5.6f, 6.65f, f, f + 2.1f, 1, 0, "wooden_door_01a" ); Hole( "D", true, 7.22f, 7.34f, 5.6f, 6.65f, f, f + 2.1f, 1, 0, "wooden_door_01a" ); Hole( "D", false, 5.2f, 5.32f, 9.5f, 10.55f, f, f + 2.1f, 1, 0, "wooden_door_01a" ); Fit( false );
	Room( .2f, y0 + .2f, 5.2f, 7.22f, f, 2.6f, "wGreen", "oak" ); Room( .2f, 7.34f, 5.2f, D - .2f, f, 2.6f, "wWarm", "tile" ); Room( 5.32f, y0 + .2f, W - .2f, 6, f, 2.6f, "wWarm", "carpet" ); Room( 5.32f, 6.12f, W - .2f, 7.22f, f, 2.6f, "wGreen", "oak" ); Room( 5.32f, 7.34f, W - .2f, 9.2f, f, 2.6f, "tile", "tile" ); Room( 5.32f, 9.32f, W - .2f, D - .2f, f, 2.6f, "wBlue", "carpetB" );
	foreach ( var (ax, c, n, a, b) in new[] { (true, y0, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, y0, D), (false, W, 1, y0, D) } ) { Skin( "forest", WD, "lap", ax, c, n, a, b, f - .06f, p ); foreach ( var (s0, s1) in ax && n > 0 ? new[] { (a, 3.6f), (5.4f, b) } : new[] { (a, b) } ) Plinth( BRICK_A, ax, c, n, s0, s1, f - .05f, .02f ); } foreach ( var (c, n) in new[] { (y0, -1), (D, 1) } ) { Skin( "mustard", PL, "batten", true, c, n, 0, W, p, p + k * 4.5f, (0, W, p, k * 4.5f) ); In( trim, () => Wb( WD, true, c, n, 0, W, 0, .05f, p - .1f, p + .08f ) ); } foreach ( float x in new[] { 0f, W } ) foreach ( float y in new[] { y0, D } ) Corner( x, y, x < 1 ? -1 : 1, y < 5 ? -1 : 1, f - .06f, p - .1f );
	Slope( "roofC", ROOF, 0, 0, 1, 0, zt, k, -o, y0 - r, 4.5f, y0 - r, 4.5f, D + r, -o, D + r ); Slope( "roofC", ROOF, W, 0, -1, 0, zt, k, 4.5f, y0 - r, W + o, y0 - r, W + o, D + r, 4.5f, D + r ); Eave( false, 0, -1, y0 - r, D + r, o, ze, y0 - r, D + r, y0 + .3f, D - .3f ); Eave( false, W, 1, y0 - r, D + r, o, ze, y0 - r, D + r, D - .3f ); foreach ( float y in new[] { y0 - r, D + r } ) { Rake( new( -o, y, ze ), new( 4.5f, y, zr ) ); Rake( new( 4.5f, y, zr ), new( W + o, y, ze ) ); } Ridge( "roofC", new( 4.5f, y0 - r, zr ), new( 4.5f, D + r, zr ), k );
	foreach ( float y in new[] { y0, D } ) foreach ( float x in new[] { .2f, 2.4f, 4.5f, 6.6f, 8.8f } ) { float z = zt - .2f + k * (4.5f - MathF.Abs( x - 4.5f )); int n = y < 5 ? -1 : 1; In( trim, () => { Bx( WD, x - .05f, x + .05f, y, y + n * (r - .04f), z - .16f, z - .03f ); Cap( PL, new( x, y + n * .03f, z - .5f ), new( x, y + n * .42f, z - .12f ), .08f, .08f ); } ); }
	// porch: lower offset gable on tapered posts and brick piers
	float px0 = 2.7f, px1 = 9, pm = 5.85f, ph = 3.15f, pp = f + 2.42f, pt = pp + .17f, pz = pt + k * ph; In( "walk", () => Bx( SLAB, px0, px1, 0, y0, .28f, f ) ); In( "natural", () => { Bx( BRICK_A, px0 + .05f, px1 - .05f, .05f, y0, 0, .28f ); foreach ( float x in new[] { px0 + .3f, 5.0f, px1 - .3f } ) Bx( BRICK_A, x - .28f, x + .28f, .02f, .58f, 0, f + .85f ); Bx( BRICK_A, 5.28f, px1 - .58f, .2f, .4f, f, f + .7f ); } ); In( "kerb", () => { foreach ( float x in new[] { px0 + .3f, 5.0f, px1 - .3f } ) Bx( CC, x - .33f, x + .33f, -.03f, .63f, f + .85f, f + .92f ); Bx( CC, 5.28f, px1 - .58f, .16f, .44f, f + .7f, f + .76f ); } );
	In( trim, () => { foreach ( float x in new[] { px0 + .3f, 5.0f, px1 - .3f } ) { Vector3 V( int i, float q, float z ) => new( x + (i is 0 or 3 ? -q : q), .3f + (i < 2 ? -q : q), z ); int s = faces.Count; for ( int i = 0; i < 4; i++ ) { int j = (i + 1) % 4; Quad( WD, V( i, .21f, f + .92f ), V( j, .21f, f + .92f ), V( j, .13f, pp - .3f ), V( i, .13f, pp - .3f ) ); } WUv( s ); Bx( WD, x - .18f, x + .18f, .12f, .48f, pp - .3f, pp - .22f ); } Bx( WD, px0, px1, .18f, .42f, pp - .22f, pp + .02f ); foreach ( float x in new[] { px0, px1 - .2f } ) Bx( WD, x, x + .2f, .42f, y0, pp - .22f, pp + .02f ); Bx( PL, px0 + .2f, px1 - .2f, .42f, y0, pp - .1f, pp - .08f ); } );
	Skin( "mustard", PL, "batten", true, .2f, -1, px0, px1, pp, pp + k * ph, (px0, px1, pp, k * ph) ); Slope( "roofC", ROOF, px0, 0, 1, 0, pt, k, px0 - .45f, -.35f, pm, -.35f, pm, y0, px0 - .45f, y0 ); Slope( "roofC", ROOF, px1, 0, -1, 0, pt, k, pm, -.35f, px1 + .45f, -.35f, px1 + .45f, y0, pm, y0 ); float pe = pt - k * .45f; Eave( false, px0, -1, -.35f, y0 - .02f, .45f, pe, -.35f, y0 - .02f, .45f ); Eave( false, px1, 1, -.35f, y0 - .6f, .45f, pe, -.35f, y0 - .02f, .6f ); Rake( new( px0 - .45f, -.35f, pe ), new( pm, -.35f, pz ) ); Rake( new( pm, -.35f, pz ), new( px1 + .45f, -.35f, pe ) ); Ridge( "roofC", new( pm, -.35f, pz ), new( pm, y0, pz ), k );
	Steps( 3.35f, 4.7f, 0, f, LAWN ); Porch( 3.4f, y0, -90, f ); P( "bench_plastic", 6.9f, 2.0f, f, -90, .85f ); In( "walk", () => Bx( SLAB, 3.8f, 5.2f, D, D + 1, 0, f ) ); Steps( 3.8f, 5.2f, D + 1, f, LAWN, 1 ); Porch( 5.25f, D, 90, f ); Chimney( BRICK_A, -.55f, 0, 6.6f, 7.7f, 0, zr + .3f );
	P( SOFA1, .7f, 5.3f, f, 0 ); P( LOWT, 1.95f, 5.3f, f + .012f, 0, .9f ); In( "rug", () => Bx( PL, 1.2f, 3.1f, 4.1f, 6.5f, f, f + .012f ) ); P( PIC2, .205f, 3.6f, f + 1.6f, 0, 1.3f, false ); Bulb( 2.7f, 4.8f, f + 2.6f ); Bulb( 2.7f, 9.7f, f + 2.6f ); Bulb( 7, 4.3f, f + 2.6f ); Bulb( 7, 6.65f, f + 2.6f ); Bulb( 7, 8.3f, f + 2.6f ); Bulb( 7, 10.7f, f + 2.6f ); Glow( 4.4f, 5.4f, f + 2.2f, 8, 1.5f ); Glow( 4.4f, 9.9f, f + 2.2f, 8, 1.5f );
	Units( "sage", "top", true, D - .2f, -1, .2f, 3.7f, f, 2.7f ); Units( "sage", "top", false, .2f, 1, 8.7f, 11.57f, f ); P( "old_cooker", .6f, 8.28f, f, 0 ); Splash( true, D - .2f, -1, .2f, 3.7f, f, .15f ); Splash( false, .2f, 1, 7.9f, D - .2f, f, .15f ); Uppers( "sage", false, .2f, 1, 7.85f, 8.65f, f ); Uppers( "sage", false, .2f, 1, 10.15f, 11.8f, f ); P( "fridge", 4.85f, 8.0f, f, 180, .8f );
	Bed( false, W - .2f, -1, 4.4f, 1.4f, f, "softB" ); Bathroom( 7.8f, 7.82f, 0, 7.9f, 8.75f, 180, 5.95f, 9.19f, -90, f ); Meter( -.03f, 11.4f, 180, f ); Condenser( 7.4f, D + .8f, 90 ); Bed2D( .1f, 2.6f, 1.4f, y0 - .05f ); foreach ( float x in new[] { .6f, 1.4f, 2.2f } ) { Shrub( x, 1.9f, .7f ); Flowers( x + .3f, 1.6f ); } trim = "white";
}
Close();

// ================================================================ 4. Mid-century house with a rising roof and carport, empty
Open( "Mid-century house 22", new Vector3( -805, 643, 75 ), 180 );
{
	trim = "bronze"; float f = FF, p = f + 2.72f, k = .15f, W = 15, D = 7.4f, zt = p + .17f; float Zw( float y ) => p + k * (D - y);
	Hole( "W", true, 0, .2f, .7f, 5.1f, f + .1f, f + 2.7f, 4, 0, "fixed" ); Hole( "F", true, 0, .2f, 5.8f, 6.9f, f, f + 2.12f, 1, 1, "wooden_door_01c", null, 90, new Color( .75f, .38f, .08f ) ); Hole( "W", true, 0, .2f, 8.4f, 10.4f, f + 1.2f, f + 2.3f, 2, 0, "fixed" ); Hole( "W", true, 0, .2f, 12.2f, 14.2f, f + 1.2f, f + 2.3f, 2, 0, "fixed" ); Hole( "W", false, 0, .2f, 1.2f, 3.6f, f + .1f, f + 2.5f, 2, 0, "fixed" ); Hole( "S", true, D, D - .2f, 1.2f, 3.8f, f, f + 2.12f );
	Hole( "F", true, D, D - .2f, 5.3f, 6.35f, f, f + 2.12f, 1, 0, "wooden_door_01c" ); Hole( "W", true, D, D - .2f, 8, 9, f + 1.4f, f + 2.1f ); Hole( "W", true, D, D - .2f, 11, 13.4f, f + .8f, f + 2.1f, 2, 0, "fixed" );
	Hole( "O", true, 4.4f, 4.52f, 2.2f, 4.2f, f, f + 2.25f ); Hole( "O", false, 7.2f, 7.32f, 3.24f, 4.3f, f, f + 2.25f ); Hole( "D", false, 4.6f, 4.72f, 5.1f, 6.15f, f, f + 2.1f ); Hole( "D", true, 3.22f, 3.1f, 9.9f, 10.95f, f, f + 2.1f, 1, 1 ); Hole( "D", true, 3.22f, 3.1f, 11.8f, 12.85f, f, f + 2.1f ); Hole( "D", true, 4.32f, 4.44f, 7.6f, 8.65f, f, f + 2.1f ); Hole( "D", true, 4.32f, 4.44f, 10.1f, 11.15f, f, f + 2.1f ); Fit( false );
	Room( .2f, .2f, 7.2f, 4.4f, f, 3, "wWhite", "oak" ); Room( .2f, 4.52f, 4.6f, D - .2f, f, 2.6f, "wWhite", "tile" ); Room( 4.72f, 4.52f, 7.2f, D - .2f, f, 2.6f, "wWhite", "tile" ); Room( 7.32f, 3.22f, W - .2f, 4.32f, f, 2.6f, "wWhite", "oak" ); Room( 7.32f, .2f, 11.2f, 3.1f, f, 2.6f, "wWhite", "carpet" ); Room( 11.32f, .2f, W - .2f, 3.1f, f, 2.6f, "wWhite", "carpet" ); Room( 7.32f, 4.44f, 9.7f, D - .2f, f, 2.6f, "tile", "tile" ); Room( 9.82f, 4.44f, W - .2f, D - .2f, f, 2.6f, "wWhite", "carpet" );
	// cedar boarding, a brick flank, walls rising to the street
	Skin( "cedar", FW, "lap", true, 0, -1, 0, 7.6f, f - .06f, Zw( 0 ) ); Skin( "natural", BRICK_B, "flat", true, 0, -1, 7.6f, W, 0, Zw( 0 ) ); Skin( "cedar", FW, "lap", true, D, 1, 0, W, f - .06f, p ); foreach ( var (c, n) in new[] { (0f, -1), (W, 1) } ) { string bk = n < 0 ? "cedar" : "natural", mt = n < 0 ? FW : BRICK_B; Skin( bk, mt, n < 0 ? "lap" : "flat", false, c, n, 0, D, n < 0 ? f - .06f : 0, p ); In( bk, () => { var q = new[] { new Vector3( c, 0, p ), new Vector3( c, D, p ), new Vector3( c, 0, Zw( 0 ) ) }; int i = faces.Count; Face( mt, n > 0 ? q : q.Reverse().ToArray() ); if ( n < 0 ) WUv( i ); } ); }
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, 5.2f), (true, 0f, -1, 7.4f, 7.6f), (true, D, 1, 0f, 1f), (true, D, 1, 4.0f, 5.1f), (true, D, 1, 6.6f, W), (false, 0f, -1, 0f, D) } ) Plinth( CC, ax, c, n, a, b, f - .05f );
	float o = 1.1f, rk = .7f; Slope( "roofD", FLATROOF, 0, D, 0, -1, zt, k, -rk, -o, W + rk, -o, W + rk, D + .6f, -rk, D + .6f ); In( trim, () => { float zf = zt + k * (D + o), zb = zt - k * .6f; Bx( WD, -rk - .02f, W + rk + .02f, -o - .03f, -o, zf - .24f, zf + .02f ); foreach ( float x in new[] { -rk, W + rk } ) Cap( PL, new( x, -o, zf - .11f ), new( x, D + .6f, zb - .11f ), .04f, .25f ); } ); Eave( true, D, 1, -rk, W + rk, .6f, zt - k * .6f, -.01f, 0, .4f, W - .4f );
	In( "cedar", () => { for ( float x = .3f; x < W; x += 1.8f ) Cap( FW, new( x, -o + .05f, Zw( -o ) - .08f ), new( x, .1f, Zw( .1f ) - .08f ), .09f, .16f ); } ); Chimney( BRICK_B, 6.5f, 7.6f, 1.6f, 2.4f, f + 3.05f, zt + 2.2f );
	// carport with store room
	float cx = 19.2f, cz = f + 2.35f; In( "bronze", () => { foreach ( float y in new[] { .9f, 3.6f } ) Bx( WD, cx - .16f, cx - .04f, y, y + .12f, .1f, cz ); Bx( WD, W, cx + .1f, .4f, .46f, cz, cz + .3f ); Bx( WD, W, cx + .1f, D + .1f, D + .16f, cz, cz + .3f ); Bx( WD, cx + .1f, cx + .16f, .4f, D + .16f, cz, cz + .3f ); } ); In( "white", () => Bx( PL, W, cx + .1f, .46f, D + .1f, cz + .02f, cz + .05f ) ); In( "roofB", () => Bx( FLATROOF, W, cx + .1f, .46f, D + .1f, cz + .05f, cz + .27f ) ); In( "cedar", () => { for ( float y = 1; y < D; y += 1.1f ) Bx( FW, W, cx + .1f, y, y + .08f, cz - .12f, cz + .02f ); } );
	In( "walk", () => Bx( SLAB, W + .05f, cx, .4f, D, 0, .22f ) ); Hole( "D", true, 5.4f, 5.6f, 16.4f, 17.5f, .22f, 2.33f, 1, 0, "wooden_door_01c", null, 0 ); Fit( false ); Skin( "cedar", FW, "lap", true, 5.4f, -1, W, cx, .22f, cz ); Skin( "cedar", FW, "lap", false, cx, 1, 5.4f, D, .1f, cz ); Skin( "cedar", FW, "lap", true, D, 1, W, cx, .1f, cz ); Room( W + .02f, 5.6f, cx - .1f, D - .1f, .225f, 2.4f, "wGrey", "conc" ); Bulb( 17, 6.4f, 2.625f );
	In( "walk", () => Bx( SLAB, 5.3f, 7.4f, -1.8f, 0, 0, f ) ); Steps( 5.3f, 7.4f, -1.8f, f, LAWN ); Porch( 7.15f, 0, -90, f ); In( "walk", () => { Bx( SLAB, .6f, 5, D, D + 3.6f, 0, .24f ); Bx( SLAB, 1, 4, D, D + .7f, 0, f ); Bx( SLAB, 5.1f, 6.6f, D, D + .9f, 0, f ); } ); Steps( 5.1f, 6.6f, D + .9f, f, LAWN, 1 );
	Units( "cedar", "topB", false, .2f, 1, 4.6f, 7.2f, f, 5.9f ); Units( "cedar", "topB", true, 4.52f, 1, .85f, 1.7f, f ); P( "old_cooker", 4.2f, 6.75f, f, 180 ); Splash( false, .2f, 1, 4.52f, 7.2f, f ); Uppers( "cedar", false, .2f, 1, 4.6f, 7.2f, f ); P( "washingmachine", 6.85f, 6.6f, f, 180 ); Bathroom( 8.6f, 6.72f, 0, 9.15f, 5.75f, 180, 9.69f, 4.92f, 180, f );
	Bulb( 2.6f, 2.2f, f + 3 ); Bulb( 5.9f, 2.4f, f + 3 ); Bulb( 2.4f, 5.9f, f + 2.6f ); Bulb( 5.9f, 5.7f, f + 2.6f ); Bulb( 11, 3.77f, f + 2.6f ); Bulb( 9.2f, 1.6f, f + 2.6f ); Bulb( 13, 1.6f, f + 2.6f ); Bulb( 8.5f, 5.6f, f + 2.6f ); Bulb( 12.4f, 5.8f, f + 2.6f ); Glow( 3.2f, 3.6f, f + 2.4f, 8, 1.5f ); Glow( 9.3f, 3.77f, f + 2.3f, 8, 1.5f ); Glow( 14, 3.9f, f + 2.3f, 7, 1.4f );
	Meter( W + .02f, 3.2f, 0, f ); Condenser( 9.6f, D + .8f, 90 ); Bed2D( .1f, 5.1f, -1.2f, -.08f ); Bed2D( 7.8f, 14.8f, -1, -.05f ); foreach ( float x in new[] { .7f, 2, 3.3f, 4.6f, 8.4f, 10, 11.6f, 13.2f, 14.4f } ) { if ( x < 6 ) P( "grass_clump_b", x, -.7f, .14f, R( 0, 360 ), .45f, false ); else Shrub( x, -.55f, .7f ); Flowers( x + .5f, -.75f ); } trim = "white";
}
Close();

// ================================================================ 5. Dutch colonial with a gambrel roof, empty
Open( "Gambrel house 24", new Vector3( -834, 642.5f, 75 ), 180 );
{
	float f = FF, fc = f + 2.6f, f2 = f + 2.9f, p = f + 2.72f, W = 9.6f, D = 8.4f, kn = 1.3f, k1 = 2.1f, k2 = .45f, r = .3f, zt = p + .17f, zk = zt + k1 * kn, zr = zk + k2 * 2.9f, d0 = 2.3f, d1 = 6.3f, dy = .5f, dz = f2 + 2.5f + .12f, dk = .2f, u2 = f2 + 2.45f;
	Hole( "F", true, 0, .2f, .95f, 2.05f, f, f + 2.12f, 1, 1, "wooden_door_01b", null, 102, new Color( .12f, .12f, .13f ) ); Hole( "W", true, 0, .2f, 3.2f, 5, f + .7f, f + 2.1f, 2, 0, "grid" ); Hole( "W", true, 0, .2f, 6.8f, 8.6f, f + .7f, f + 2.1f, 2, 0, "grid" ); Hole( "W", false, W, W - .2f, 5.7f, 6.8f, f + 1.05f, f + 2.1f, 1, 0, "grid" ); Hole( "W", false, W, W - .2f, 3.4f, 5, f2 + .6f, f2 + 2, 2, 0, "grid" ); Hole( "W", false, 0, .2f, 4.6f, 5.6f, f2 + .8f, f2 + 2, 1, 0, "grid" ); Hole( "W", false, 0, .2f, 7.3f, 7.9f, f + 1.4f, f + 2.1f );
	Hole( "S", true, D, D - .2f, 3.1f, 5.5f, f, f + 2.12f ); Hole( "W", true, D, D - .2f, 6.8f, 8.2f, f + 1.05f, f + 2.1f, 2, 0, "grid" ); Hole( "W", true, dy, dy + .2f, 2.9f, 5.7f, f2 + 1.05f, f2 + 2.1f, 3, 0, "grid" ); Hole( "W", true, D - dy, D - dy - .2f, 3.6f, 5, f2 + 1.1f, f2 + 2.1f, 2, 0, "grid" );
	Hole( "O", false, 2.4f, 2.52f, 2.4f, 4, f, f + 2.2f ); Hole( "O", false, 2.4f, 2.52f, 5.75f, 6.8f, f, f + 2.1f ); Hole( "D", true, 6.88f, 7, 1.2f, 2.25f, f, f + 2.1f ); Hole( "O", true, 4.4f, 4.52f, 6.4f, 8f, f, f + 2.2f );
	Hole( "O", false, 2.4f, 2.52f, 3.95f, 5.01f, f2, f2 + 2.1f ); Hole( "D", true, 3.93f, 3.81f, 4.9f, 5.95f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", true, 5.03f, 5.15f, 4.9f, 5.95f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, 6.08f, 6.2f, 3.95f, 5.01f, f2, f2 + 2.1f ); Fit( false );
	Room( .2f, .2f, 2.4f, 6.88f, f, 2.6f, "wWhite", "oak", null ); Room( .2f, 7, 2.4f, 8.2f, f, 2.6f, "wGrey", "tile" ); Room( 2.52f, .2f, 9.4f, 4.4f, f, 2.6f, "wWhite", "oak" ); Room( 2.52f, 4.52f, 9.4f, 8.2f, f, 2.6f, "wWhite", "tile" );
	Room( .2f, 1.45f, 2.4f, 6.95f, f2, 2.45f, "wWhite", null ); Room( 2.52f, .7f, 6.08f, 3.81f, f2, 2.45f, "wWhite", "carpet" ); Room( 2.52f, 3.93f, 6.08f, 5.03f, f2, 2.45f, "wWhite", "oak" ); Room( 2.52f, 5.15f, 6.08f, 7.7f, f2, 2.45f, "tile", "tile" ); Room( 6.2f, 1.45f, 9.4f, 6.95f, f2, 2.45f, "wWhite", "carpet" );
	Stair( .2f, 1.25f, 2.0f, f, f2, fc, 16, .25f, 1 ); Well( .2f, 1.25f, 1.75f, 5.75f, fc, f2, 1 ); Sheet( "ceiling", PL, false, fc, .2f, 2.4f, .2f, 6.88f, .2f, 1.25f, 1.75f, 5.75f ); Sheet( "natural", OAK, true, f2, .2f, 2.4f, 1.45f, 6.95f, .2f, 1.25f, 1.75f, 5.75f );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D), (false, W, 1, 0f, D) } ) Skin( "natural", BRICK_A, "flat", ax, c, n, a, b, 0, p );
	foreach ( var (c, n) in new[] { (0f, -1), (W, 1) } ) { Skin( "slate", WD, "lap", false, c, n, 0, D, p, p + k1 * kn, (0, D, p, k1 * D / 2) ); Skin( "slate", WD, "lap", false, c, n, kn, D - kn, p + k1 * kn, p + k1 * kn + k2 * 2.9f, (kn, D - kn, p + k1 * kn, k2 * 2.9f) ); In( "white", () => Wb( WD, false, c, n, 0, D, 0, .05f, p - .12f, p + .06f ) ); }
	foreach ( int s in new[] { 0, 1 } )
	{   // steep and shallow slopes with a long shed dormer, front and back
		float Y( float y ) => s == 0 ? y : D - y; int up = s == 0 ? 1 : -1, n = -up; Slope( "roofE", ROOF, 0, Y( 0 ), 0, up, zt, k1, -r, Y( -.12f ), d0, Y( -.12f ), d0, Y( kn ), -r, Y( kn ) ); Slope( "roofE", ROOF, 0, Y( 0 ), 0, up, zt, k1, d1, Y( -.12f ), W + r, Y( -.12f ), W + r, Y( kn ), d1, Y( kn ) ); Slope( "roofE", ROOF, 0, Y( 0 ), 0, up, zt, k1, d0, Y( -.12f ), d1, Y( -.12f ), d1, Y( dy ), d0, Y( dy ) ); Slope( "roofE", ROOF, 0, Y( kn ), 0, up, zk, k2, -r, Y( kn ), d0, Y( kn ), d0, Y( 4.2f ), -r, Y( 4.2f ) ); Slope( "roofE", ROOF, 0, Y( kn ), 0, up, zk, k2, d1, Y( kn ), W + r, Y( kn ), W + r, Y( 4.2f ), d1, Y( 4.2f ) );
		float zd = dz + .17f, meet = (zd - dk * dy - zk + k2 * kn) / (k2 - dk); Slope( "roofE", ROOF, 0, Y( dy ), 0, up, zd, dk, d0 - .25f, Y( dy - .35f ), d1 + .25f, Y( dy - .35f ), d1 + .25f, Y( meet ), d0 - .25f, Y( meet ) ); Slope( "roofE", ROOF, 0, Y( kn ), 0, up, zk, k2, d0, Y( meet ), d1, Y( meet ), d1, Y( 4.2f ), d0, Y( 4.2f ) ); Eave( true, Y( dy ), n, d0 - .25f, d1 + .25f, .35f, zd - dk * .35f, d0 - .25f, d1 + .25f ); foreach ( float x in new[] { d0 - .25f, d1 + .25f } ) Rake( new( x, Y( dy - .35f ), zd - dk * .35f ), new( x, Y( meet ), zd + dk * (meet - dy) ) );
		Skin( "slate", WD, "lap", true, Y( dy ), n, d0, d1, zt + k1 * dy - .05f, dz ); foreach ( var (x, q) in new[] { (d0, -1), (d1, 1) } ) In( "slate", () => { var v = new Vector3[] { new( x, Y( dy ), zt + k1 * dy - .1f ), new( x, Y( kn ), zk - .1f ), new( x, Y( meet ), zk + k2 * (meet - kn) - .1f ), new( x, Y( dy ), dz + .02f ) }; int i = faces.Count; bool flip = (q > 0) != (s == 0); Face( WD, flip ? v.Reverse().ToArray() : v ); WUv( i ); } ); Corner( d0, Y( dy ), -1, n, zt + k1 * dy, dz ); Corner( d1, Y( dy ), 1, n, zt + k1 * dy, dz );
		Eave( true, Y( 0 ), n, -r, W + r, .14f, zt - k1 * .12f, -r, W + r, .25f, W - .25f ); foreach ( float x in new[] { -r, W + r } ) { Rake( new( x, Y( -.12f ), zt - k1 * .12f ), new( x, Y( kn ), zk ) ); Rake( new( x, Y( kn ), zk ), new( x, Y( 4.2f ), zr ) ); }
	}
	Ridge( "roofE", new( -r, 4.2f, zr ), new( W + r, 4.2f, zr ), k2 ); Chimney( BRICK_A, W, W + .62f, 2.0f, 2.9f, 0, zr + .7f );
	In( "walk", () => Bx( SLAB, .5f, 2.5f, -1.3f, 0, 0, f ) ); Steps( .5f, 2.5f, -1.3f, f, LAWN ); Hood( 1.5f, 0, f + 2.55f, 2, true, "roofE" ); Porch( .62f, 0, -90, f ); In( "walk", () => { Bx( SLAB, 2.9f, 5.7f, D, D + .7f, 0, f ); Bx( SLAB, 1.4f, 7.4f, D + .3f, D + 3.8f, 0, .2f ); } ); Porch( 2.85f, D, 90, f );
	Units( "cabA", "top", true, 8.2f, -1, 6.4f, 9.4f, f, 7.5f ); Units( "cabA", "top", false, 9.4f, -1, 5.55f, 7.55f, f ); P( "old_cooker", 9.0f, 5.1f, f, 180 ); Splash( true, 8.2f, -1, 6.4f, 9.4f, f, .15f ); Splash( false, 9.4f, -1, 4.7f, 8.2f, f, .15f ); Uppers( "cabA", false, 9.4f, -1, 6.95f, 7.85f, f ); P( WC, .75f, 7.6f, f, 0 ); P( SINK, 1.85f, 8.19f, f, -90, .75f ); Bathroom( 3.0f, 6.68f, 90, 3.95f, 7.16f, -90, 5.4f, 7.69f, -90, f2 );
	Bulb( 1.8f, 1.1f, fc ); Bulb( 1.8f, 6.3f, fc ); Bulb( 4.4f, 2.4f, fc ); Bulb( 7.6f, 2.4f, fc ); Bulb( 6, 6.4f, fc ); Bulb( 1.3f, 7.6f, fc ); Bulb( 1.8f, 4.5f, u2 ); Bulb( 4.3f, 2.3f, u2 ); Bulb( 4.3f, 4.5f, u2 ); Bulb( 4.4f, 6.2f, u2 ); Bulb( 7.8f, 4.2f, u2 ); Glow( 4.2f, 3.4f, fc - .4f, 8, 1.5f ); Glow( 5.4f, 6.2f, fc - .4f, 7, 1.4f ); Glow( 4.3f, 4.5f, u2 - .4f, 8, 1.5f );
	Meter( -.03f, 3, 180, f ); Condenser( 8.6f, D + .8f, 90 ); Bed2D( 2.8f, 9.4f, -1, -.05f ); foreach ( float x in new[] { 3.4f, 4.8f, 6.2f, 7.6f, 9 } ) { Shrub( x, -.55f, .75f ); Flowers( x + .6f, -.8f ); }
}
Close();

// ================================================================ street, plots, gardens and the pocket park (world x and y)
Open( "Street and gardens", new Vector3( 0, 0, 75 ), 0 );
var roadDoc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ).RootElement.EnumerateArray().ToList();
System.Text.Json.JsonElement Get( System.Text.Json.JsonElement e, string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
int at0 = roadDoc.FindIndex( e => Get( e, "id" ).GetString() == "alder" ); var lane = Get( roadDoc[at0], "pts" ).EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).Where( q => q.x < -780 ).OrderBy( q => q.x ).ToArray(); float lift = at0 * .003f;
float Yc( float x ) { if ( x <= lane[0].x ) return lane[0].y; for ( int i = 1; i < lane.Length; i++ ) if ( x <= lane[i].x ) return MathX.Lerp( lane[i - 1].y, lane[i].y, (x - lane[i - 1].x) / (lane[i].x - lane[i - 1].x) ); return lane[^1].y; }
const float E0 = -904, E1 = -798; var cuts = new[] { new[] { (-827.6f, -824.2f), (-808.6f, -805.2f), (-845.3f, -840.1f), (-882.4f, -878.8f) }, new[] { (-824.3f, -820.1f), (-848f, -844.8f) } };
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
		float far = side == 0 ? 691.5f : 619, end = side == 0 ? 692.9f : 617.4f; for ( float x0 = E0; x0 < E1 - .01f; x0 += 2 )
		{
			float x = x0, ya = Yc( x ) + s * 6.9f, yb = Yc( x + 2 ) + s * 6.9f; In( "lawn", () => { for ( int j = 0; j < 8; j++ ) { float t0 = j / 8f, t1 = (j + 1f) / 8; Up4( GRASS, new( x, MathX.Lerp( ya, far, t0 ), LAWN ), new( x + 2, MathX.Lerp( yb, far, t0 ), LAWN ), new( x + 2, MathX.Lerp( yb, far, t1 ), LAWN ), new( x, MathX.Lerp( ya, far, t1 ), LAWN ) ); } Up4( GRASS, new( x, far, LAWN ), new( x + 2, far, LAWN ), new( x + 2, end, -.08f ), new( x, end, -.08f ) ); } );
		}
		In( "lawn", () => { foreach ( var (x, o) in new[] { (E0, -1.5f), (E1, 1.5f) } ) Up4( GRASS, new( x, Yc( x ) + s * 4.17f, .14f ), new( x, far, LAWN ), new( x + o, far, -.08f ), new( x + o, Yc( x ) + s * 4.17f, -.08f ) ); } );
	}
	// turning circle; the kerb is open to the north-west where Hollow Trail starts
	var hub = new Vector3( -911, Yc( -911 ), lift + .035f ); Vector3 Hq( int j, float r, float z ) => new( hub.x + MathF.Cos( j * MathF.PI / 16 ) * r, hub.y + MathF.Sin( j * MathF.PI / 16 ) * r, z );
	In( "natural", () => { for ( int i = 0; i < 32; i++ ) foreach ( var (r0, r1, z0, z1) in new[] { (.01f, 4f, hub.z + .03f, hub.z + .015f), (4f, 8.6f, hub.z + .015f, hub.z - .01f), (8.6f, 9.1f, hub.z - .01f, -.2f) } ) Up4( ASPH, Hq( i, r0, z0 ), Hq( i, r1, z1 ), Hq( i + 1, r1, z1 ), Hq( i + 1, r0, z0 ) ); } );
	In( "kerb", () => { for ( int i = 0; i < 32; i++ ) { float am = (i + .5f) * MathF.PI / 16; if ( MathF.Cos( am ) > .8f || (am > 1.95f && am < 3.0f) ) continue; Quad( CC, Hq( i, 8.6f, .15f ), Hq( i, 8.6f, -.1f ), Hq( i + 1, 8.6f, -.1f ), Hq( i + 1, 8.6f, .15f ) ); Up4( CC, Hq( i, 8.6f, .15f ), Hq( i, 8.76f, .15f ), Hq( i + 1, 8.76f, .15f ), Hq( i + 1, 8.6f, .15f ) ); Quad( CC, Hq( i, 8.76f, -.1f ), Hq( i, 8.76f, .15f ), Hq( i + 1, 8.76f, .15f ), Hq( i + 1, 8.76f, -.1f ) ); } } );
	In( "fence", () => { foreach ( float y in new[] { 663.8f, 665.0f } ) Bx( FW, -916.86f, -916.74f, y - .06f, y + .06f, -.2f, 1.5f ); Bx( FW, -916.74f, -916.69f, 663.6f, 665.2f, .95f, 1.42f ); } );
	{ var g = new GameObject( true, "Trail sign" ); g.Parent = home; g.WorldPosition = T( new Vector3( -916.68f, 664.4f, 1.19f ) ) * U; g.WorldRotation = Rotation.FromYaw( 180 ); var t = g.Components.Create<TextRenderer>(); t.Text = "HOLLOW TRAIL"; t.FontSize = 64; t.Scale = .11f; t.Color = new Color( .95f, .9f, .75f ); }
	void Ramp( string key, float x0, float x1, float ya, float za, float yb, float zb, float joint )
	{
		if ( yb < ya ) (ya, yb, za, zb) = (yb, ya, zb, za); int n = Math.Max( 1, (int)MathF.Round( (yb - ya) / joint ) );
		for ( int i = 0; i < n; i++ ) { float a = ya + (yb - ya) * i / n + .006f, b = ya + (yb - ya) * (i + 1) / n - .006f, z0 = MathX.Lerp( za, zb, i / (float)n ), z1 = MathX.Lerp( za, zb, (i + 1f) / n ); In( key, () => { Quad( SLAB, new( x0, a, z0 ), new( x1, a, z0 ), new( x1, b, z1 ), new( x0, b, z1 ) ); Quad( SLAB, new( x0, b, .02f ), new( x0, a, .02f ), new( x0, a, z0 ), new( x0, b, z1 ) ); Quad( SLAB, new( x1, a, .02f ), new( x1, b, .02f ), new( x1, b, z1 ), new( x1, a, z0 ) ); Quad( SLAB, new( x0, a, .02f ), new( x1, a, .02f ), new( x1, a, z0 ), new( x0, a, z0 ) ); Quad( SLAB, new( x1, b, .02f ), new( x0, b, .02f ), new( x0, b, z1 ), new( x1, b, z1 ) ); } ); }
	}
	float gz = FF - .2f; float N( float x ) => Yc( x ) + 6.93f; float S( float x ) => Yc( x ) - 6.93f;
	Ramp( "drive", -827.5f, -824.3f, N( -826 ), .15f, 673.5f, .15f, 2.2f ); Ramp( "drive", -808.5f, -805.3f, N( -807 ), .15f, 673.5f, .15f, 2.2f ); Ramp( "drive", -845.2f, -840.2f, N( -843 ), .15f, 670.8f, gz, 2.3f ); Ramp( "drive", -882.3f, -878.9f, N( -881 ), .15f, 684, .15f, 2.4f ); Ramp( "drive", -824.2f, -820.2f, S( -822 ), .15f, 642.6f, .22f, 2.1f ); Ramp( "drive", -847.9f, -844.9f, S( -846.4f ), .15f, 633, .15f, 2.4f );
	Ramp( "walk", -822.1f, -820.6f, N( -821 ), .15f, 667.6f, .15f, 1.5f ); Ramp( "walk", -815.55f, -814.05f, N( -815 ), .15f, 667.6f, .15f, 1.5f ); Ramp( "walk", -853.6f, -851.4f, N( -852 ), .15f, 667.3f, .15f, 1.5f ); Ramp( "walk", -889.6f, -888.3f, N( -889 ), .15f, 668.7f, .15f, 1.5f ); Ramp( "walk", -812.1f, -810.6f, S( -811 ), .15f, 645.1f, .15f, 1.5f ); Ramp( "walk", -836.3f, -834.8f, S( -835.5f ), .15f, 644.1f, .15f, 1.5f );
	foreach ( var (a, b, c, d) in new[] { (-903f, 691f, -799f, 691f), (-903f, 676f, -903f, 691f), (-873f, 676f, -873f, 691f), (-829.5f, 676f, -829.5f, 691f), (-799f, 676f, -799f, 691f), (-903f, 676f, -893.7f, 676f), (-829.5f, 676f, -823.1f, 676f), (-809.7f, 676f, -799f, 676f), (-873f, 678.5f, -866.6f, 678.5f), (-838.6f, 677f, -829.5f, 677f), (-858f, 619.6f, -800f, 619.6f), (-800f, 619.6f, -800f, 637f), (-829.5f, 619.6f, -829.5f, 637f), (-858f, 619.6f, -858f, 637f), (-805f, 637f, -800f, 637f), (-829.5f, 637f, -824.3f, 637f), (-834f, 637f, -829.5f, 637f), (-858f, 637f, -848.2f, 637f) } ) { Fence( a, b, c, d, 1.75f, "fence" ); cancellationToken.ThrowIfCancellationRequested(); }
	foreach ( var (a, b) in new[] { (-869.5f, -854.6f), (-850.4f, -846.4f) } ) for ( float x = a + 1.6f; x < b; x += 3.35f ) P( "beech_hedge_40x128", x, N( x ) + .9f, LAWN, 90 ); foreach ( float y in new[] { 645.5f, 642.2f, 638.9f } ) P( "beech_hedge_40x128", -829.8f, y, LAWN, 0 );
	foreach ( var (x, s) in new[] { (-819f, 1), (-857f, 1), (-895f, 1), (-838f, -1), (-876f, -1) } ) P( "street_lamp_short", x, Yc( x ) + s * 4.75f, .14f, s > 0 ? -90 : 90, .85f ); float[] tp = { -802, -841, -870, -902 }; foreach ( float x in tp ) P( "telegraph_pole", x, Yc( x ) - 7.6f, .1f, 90 );
	void Wire( Vector3 a, Vector3 b, float sag, int n = 8 ) => In( "wire", () => { Vector3 Q( int i ) { float t = i / (float)n; return Vector3.Lerp( a, b, t ) - Vector3.Up * sag * 4 * t * (1 - t); } for ( int i = 0; i < n; i++ ) Cap( PL, Q( i ), Q( i + 1 ), .014f, .014f ); } ); for ( int i = 0; i + 1 < tp.Length; i++ ) foreach ( float d in new[] { -.24f, .24f } ) Wire( new( tp[i], Yc( tp[i] ) - 7.6f + d, 7.75f ), new( tp[i + 1], Yc( tp[i + 1] ) - 7.6f + d, 7.75f ), .8f );
	foreach ( var (x, y) in new[] { (-820.2f, 1), (-816f, 1), (-850.6f, 1), (-887.8f, 1), (-810.2f, -1), (-836.8f, -1) } ) Mailbox( x, Yc( x ) + y * 4.65f, y > 0 ? -90 : 90 ); P( DEAD, -800, Yc( -800 ) + 4.9f, .13f, 0, .9f );
	foreach ( var (x, y, t) in new[] { (-828.3f, 674.8f, 0f), (-804.4f, 674.8f, 180f), (-838.4f, 675.6f, 90f), (-883f, 682f, 180f), (-848.7f, 635.5f, 0f), (-825f, 641.5f, 180f) } ) P( WBIN, x, y, .13f, t, .9f ); P( "vista_car", -825.9f, 668.6f, .15f, 90 ); P( "vista_van", -880.6f, 672, .15f, 90 ); P( "vista_pickup", -842.6f, 667.3f, .17f, 90 );
	// pocket park
	P( PG + "roundabout/roundabout.vmdl", -872, 630, LAWN + .03f, 0 ); P( PG + "sandpit/sandpit.vmdl", -885, 629, LAWN + .03f, 0 ); P( PG + "seesaw_support/seesaw_support.vmdl", -878, 636.5f, LAWN + .03f, 0 ); P( PG + "seesaw_plank/seesaw_plank.vmdl", -878, 636.5f, LAWN + .03f + modelCache[PG + "seesaw_support/seesaw_support.vmdl"].Bounds.Maxs.z / U, 0 ); P( PG + "spring_rider/spring_rider.vmdl", -886, 636, LAWN + .03f, 30 ); foreach ( var (x, y, t) in new[] { (-867.6f, 632f, 180f), (-880f, 640.4f, -90f) } ) P( BENCH, x, y, LAWN, t ); P( PBIN, -876.5f, 640.6f, LAWN, -90 ); P( "bench_table_01", -895, 638, LAWN, 20 );
	Ramp( "walk", -875, -873, S( -874 ), .15f, 639, .15f, 1.5f ); In( "mulch", () => Bx( DIRT, -889.5f, -869, 625, 639, .02f, LAWN + .025f ) ); In( "fence", () => { foreach ( var (a, b, c, d) in new[] { (-889.6f, -868.9f, 624.9f, 625.05f), (-889.6f, -875.1f, 638.95f, 639.1f), (-872.9f, -868.9f, 638.95f, 639.1f), (-889.6f, -889.45f, 625.05f, 638.95f), (-869.05f, -868.9f, 625.05f, 638.95f) } ) Bx( FW, a, b, c, d, 0, .24f ); } );
	foreach ( var (a, b) in new[] { (-900f, -875.3f), (-872.7f, -858.3f) } ) Fence( a, S( a ) - .4f, b, S( b ) - .4f, .95f, "white" );
	foreach ( var (id, x, y, s) in new[] { ("oak_tree_3", -897f, 671f, .8f), ("oak_tree_3", -870f, 667.5f, .6f), ("weed_tree_large", -835.5f, 668.5f, .8f), ("weed_tree_large", -801.5f, 667.5f, .8f), ("oak_tree_3", -876f, 688f, .8f), ("oak_tree_3", -832.5f, 686f, .75f), ("weed_tree_large", -802.5f, 686f, .9f), ("weed_tree_large", -801.8f, 646f, .7f), ("oak_tree_3", -812f, 624f, .8f), ("oak_tree_3", -853f, 625f, .85f), ("weed_tree_large", -852.5f, 645f, .8f), ("oak_tree_3", -864f, 624f, .95f), ("oak_tree_3", -897f, 624f, 1f), ("oak_tree_3", -893f, 643.5f, .8f), ("weed_tree_large", -861f, 643f, .8f) } ) P( id, x, y, .08f, R( 0, 360 ), s );
	Bed2D( -871.5f, -864, 689.4f, 690.7f ); Bed2D( -828.5f, -817.5f, 689.4f, 690.7f ); Bed2D( -815.5f, -800, 689.4f, 690.7f ); Bed2D( -828.5f, -802, 620, 621.2f ); Bed2D( -857, -832, 620, 621.2f ); foreach ( var (a, b, y) in new[] { (-871f, -865f, 690f), (-828f, -818f, 690f), (-815f, -801f, 690f), (-828f, -803f, 620.6f), (-856f, -833f, 620.6f) } ) for ( float x = a; x < b; x += 2.1f ) { Shrub( x, y, .85f ); Flowers( x + 1, y + .1f ); }
	P( "bench_table_01", -812, 686, LAWN, 10 ); foreach ( var (x, y) in new[] { (-806.1f, 632.6f), (-805.9f, 634f) } ) P( PCHAIR, x, y, .24f, R( 0, 360 ) );
}
Close();

return new { faceTotal, doorCount, objects = root.GetAllObjects( true ).Count(), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
