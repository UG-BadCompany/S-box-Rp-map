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

#line 1 "lk_t.cs"
// Corrow Lake Cabins: eight cabins, ranger station, jetties, beach, picnic place and a hidden tree house round the lake.
// Run from tools: python sb.py cs lib.cs lake.cs      Metres, X east, Y north. Lake level 124. Helpers are shared with highlands.cs.
const string WD = "wood_trim_weathered_blend_01", PINE = "wood_trim_03", CEIL = "woodenceilinga", FLOORW = "woodenflooringc", SLATE = "roof_tile_a", SEAM = "roof_metal_panels_copper_hs", CORR = "corrugated_roof_a",
	ROCK = "cliff_rock_c", ROCK2 = "floor_rock_a", CONC = "materials/sbox/wall/concrete_rough_a.vmat", GLASS = "materials/sbox/glass/glass_a.vmat", IRON = "metal_painted_black_a_hs", GALV = "metal_trim_galvanized", TILE = "floortilec",
	WTILE = "materials/sbox/wall/tile_a.vmat", GRAVEL = "floor_gravel_sand_a", DIRT = "floor_dirt_a", ASH = "floor_gravel_a", CLOTH = "plasterbark", RUG = "wallpaperpatternc", ASPH = "floor_asphalt_b", PAINTM = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( WD, PINE, CEIL, FLOORW, SLATE, SEAM, CORR, ROCK, ROCK2, CONC, GLASS, IRON, GALV, TILE, WTILE, GRAVEL, DIRT, ASH, CLOTH, RUG, ASPH, PAINTM );
const string SB = "models/sbox/";
await Models( "old_window lantern pendant_light sconce_wall_light wooden_door_01a wooden_door_01c wooden_door_01e wooden_door_frame_single_01a bed_frame_01 mattress wardrobe01 wooden_desk_01 cabinet_a3 cabinetb coffeetablea tablerounda old_cooker fridge fryingpan largesaucepan chopping_board_01 toaster wooden_crate_01 wooden_crate_02 bench_table_01 metalwheelybin02 woodaxe wheelbarrow water_drum_01 electricalmeter consumerunit lockershelf modern_shelving_wall_a1 storage_box_01 watering_can_01 ladder toolchest plywood_stack oak_tree_3 weed_tree_small chestfreezer modern_shelving_a6 storage_plastic_box_01 water_drum_01"
	+ $" {SB}home/upholstered_sofa/upholstered_sofa.vmdl {SB}home/upholstered_armchair/upholstered_armchair.vmdl {SB}home/wooden_chair/wooden_chair.vmdl {SB}home/bentwood_chair/bentwood_chair.vmdl {SB}home/wooden_table_01/wooden_table_01.vmdl {SB}home/wooden_table_02/wooden_table_02.vmdl {SB}home/wooden_table_03/wooden_table_03.vmdl {SB}home/single_mattress/single_mattress.vmdl {SB}home/metal_bed_frame_01/metal_bed_frame_01.vmdl"
	+ $" {SB}home/radiator/radiator.vmdl {SB}home/picture_frame_01/picture_frame_01.vmdl {SB}home/picture_frame_02/picture_frame_02.vmdl {SB}home/umbrella_stand/umbrella_stand.vmdl {SB}bathroom/toilet_a/toilet_a.vmdl {SB}bathroom/bathtub/bathtub_01.vmdl {SB}bathroom/sink/sink_01.vmdl {SB}bathroom/bathroomprops/towel_rail/towel_rail.vmdl {SB}street/book_01/books_01.vmdl {SB}street/book_01/books_02.vmdl {SB}office/desk_lamp/desk_lamp.vmdl"
	+ $" {SB}park/timber_park_bench/timber_park_bench.vmdl {SB}park/park_bin/park_bin.vmdl {SB}industrial/gas_cylinder_tall/gas_cylinder_tall.vmdl {SB}industrial/fire_extinguisher/fire_extinguisher.vmdl" );
var root = Root( "Corrow Lake Cabins" ); root.WorldPosition = new Vector3( 900, 745, 124 ) * U; var rng = new Random( 1905 ); float R( float a, float b ) => a + (b - a) * (float)rng.NextDouble();
GameObject part = root; GameObject Part( string n ) { part = new GameObject( true, n ); part.Parent = root; part.WorldPosition = new Vector3( 900, 745, 124 ) * U; part.Tags.Add( "world" ); return part; }

// ---- face buckets: one mesh per finish
var finish = new Dictionary<string, (Color tint, bool solid, float smooth)> {
	["log0"] = (new( 1f, .80f, .58f ), true, 40), ["log1"] = (new( .90f, .70f, .49f ), true, 40), ["log2"] = (new( 1f, .87f, .68f ), true, 40), ["pole"] = (new( .82f, .68f, .52f ), true, 40), ["bark"] = (new( .42f, .35f, .30f ), true, 40),
	["trim"] = (new( .55f, .40f, .29f ), true, 0), ["deck"] = (new( .86f, .80f, .72f ), true, 0), ["pine"] = (new( .95f, .82f, .66f ), true, 0), ["barn"] = (new( .50f, .56f, .50f ), true, 0), ["green"] = (new( .24f, .36f, .29f ), true, 0),
	["stone"] = (new( 1.5f, 1.44f, 1.34f ), true, 0), ["mortar"] = (new( .72f, .70f, .66f ), true, 0), ["floor"] = (new( 1f, .92f, .82f ), true, 0), ["roof"] = (Color.White, true, 0), ["ceil"] = (new( 1f, .88f, .72f ), false, 0),
	["glass"] = (Color.White, true, 0), ["iron"] = (new( .5f, .5f, .5f ), true, 40), ["white"] = (Color.White, true, 0), ["ground"] = (Color.White, true, 40), ["loose"] = (Color.White, false, 40), ["cream"] = (new( .93f, .88f, .74f ), false, 0),
	["canvas"] = (new( .50f, .47f, .30f ), true, 50), ["quiltA"] = (new( .62f, .30f, .24f ), true, 60), ["quiltB"] = (new( .34f, .42f, .52f ), true, 60), ["linen"] = (new( .93f, .90f, .84f ), true, 60), ["tent2"] = (new( .66f, .33f, .16f ), true, 50), ["white2"] = (new( .82f, .80f, .74f ), true, 0), ["sand"] = (new( 1f, .90f, .70f ), true, 40), ["steel"] = (new( .30f, .31f, .33f ), true, 0), ["render"] = (new( .80f, .78f, .74f ), true, 0), ["mapW"] = (new( .25f, .42f, .58f ), false, 0), ["mapG"] = (new( .55f, .62f, .40f ), false, 0), ["mapB"] = (new( .66f, .56f, .42f ), false, 0), ["mapR"] = (new( .75f, .20f, .14f ), false, 0), ["red"] = (new( .68f, .16f, .11f ), true, 40), ["ember"] = (new( .35f, .33f, .32f ), true, 0), ["stained"] = (new( .43f, .30f, .23f ), true, 0) };
var buckets = new Dictionary<string, List<(string, Vector3[], Vector2[])>>(); int groups = 0;
void Done( string name )
{
	foreach ( var (k, list) in buckets ) for ( int i = 0; i < list.Count; i += 4500 )
	{
		cancellationToken.ThrowIfCancellationRequested(); faces.AddRange( list.Skip( i ).Take( 4500 ) ); var f = finish[k]; Flush( $"{name} {k}", part, f.solid, f.smooth, f.tint, k is not ("glass" or "loose") ); groups++;
	}
	buckets.Clear();
}
Vector3 FO = default; float FA = 0; void Frame( float x, float y, float z, float deg = 0 ) { FO = new( x, y, z ); FA = deg; }
Vector3 W( Vector3 v ) { float a = FA * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return FO + new Vector3( v.x * c - v.y * s, v.x * s + v.y * c, v.z ); }
void E( string b, string m, Vector3 outward, Vector3[] p, Vector2[] uv )
{
	if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), outward ) < 0 ) { p = p.Reverse().ToArray(); uv = uv.Reverse().ToArray(); }
	if ( !buckets.TryGetValue( b, out var l ) ) buckets[b] = l = new(); l.Add( (m, p.Select( W ).ToArray(), uv) );
}
// planar face in local axes
void Flat( string b, string m, Vector3 outward, float rep, params Vector3[] p ) { float ax = MathF.Abs( outward.x ), ay = MathF.Abs( outward.y ), az = MathF.Abs( outward.z ); E( b, m, outward, p, p.Select( v => (az >= ax && az >= ay ? new Vector2( v.x, -v.y ) : ax >= ay ? new Vector2( v.y, -v.z ) : new Vector2( v.x, -v.z )) / rep ).ToArray() ); }
void BoxL( string b, string m, Vector3 lo, Vector3 hi, float rep = 3.2512f )
{
	Vector3 V( int i ) => new( (i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z ); void Q( Vector3 n, int a, int c, int d, int e ) => Flat( b, m, n, rep, V( a ), V( c ), V( d ), V( e ) );
	Q( Vector3.Down, 0, 2, 3, 1 ); Q( Vector3.Up, 4, 5, 7, 6 ); Q( new( 0, -1, 0 ), 0, 1, 5, 4 ); Q( new( 0, 1, 0 ), 3, 2, 6, 7 ); Q( new( -1, 0, 0 ), 2, 0, 4, 6 ); Q( new( 1, 0, 0 ), 1, 3, 7, 5 );
}
(float lo, float hi) Band( string m ) => m == WD ? (.118f, .518f) : m == PINE ? (.12f, .505f) : (0f, 1f);
// a sawn face: grain along a0->b0, kept inside the clean band of the trim sheet
void Grain( string b, string m, Vector3 n, Vector3 a0, Vector3 b0, Vector3 b1, Vector3 a1 )
{
	float len = (b0 - a0).Length / 3.2512f; var (lo, hi) = Band( m ); float w = MathF.Min( MathF.Max( (a1 - a0).Length, (b1 - b0).Length ) / 3.2512f, hi - lo ), v = R( lo, hi - w ), u = R( 0, 1 );
	E( b, m, n, new[] { a0, b0, b1, a1 }, new Vector2[] { new( u, v ), new( u + len, v ), new( u + len, v + w ), new( u, v + w ) } );
}
void Beam( string b, string m, Vector3 a, Vector3 c, float w, float h, Vector3? up = null, bool caps = true, bool under = true )
{
	var f = (c - a).Normal; var u0 = up ?? (MathF.Abs( f.z ) > .95f ? new Vector3( 0, 1, 0 ) : Vector3.Up); var r = Vector3.Cross( f, u0 ).Normal; var t = Vector3.Cross( r, f ).Normal; r *= w / 2; t *= h / 2;
	Grain( b, m, t, a - r + t, c - r + t, c + r + t, a + r + t ); if ( under ) Grain( b, m, -t, a - r - t, c - r - t, c + r - t, a + r - t );
	Grain( b, m, r, a + r - t, c + r - t, c + r + t, a + r + t ); Grain( b, m, -r, a - r - t, c - r - t, c - r + t, a - r + t );
	if ( caps ) { Grain( b, m, -f, a - r - t, a + r - t, a + r + t, a - r + t ); Grain( b, m, f, c - r - t, c + r - t, c + r + t, c - r + t ); }
}
void Log( string b, Vector3 a, Vector3 c, float rad, int n = 10, string m = WD, float taper = 1, bool caps = true, string capB = null )
{
	var f = (c - a).Normal; var r = Vector3.Cross( f, MathF.Abs( f.z ) > .9f ? new Vector3( 0, 1, 0 ) : Vector3.Up ).Normal; var t = Vector3.Cross( r, f ).Normal; float ph = R( 0, 6.28f ), len = (c - a).Length / 3.2512f, u = R( 0, 1 ); var (lo, hi) = Band( m );
	float circ = MathF.Min( rad * 6.283f / 3.2512f, hi - lo ), v = R( lo, hi - circ ); Vector3 D( int i ) { float q = ph + i % n * 6.28318f / n; return r * MathF.Cos( q ) + t * MathF.Sin( q ); }
	for ( int i = 0; i < n; i++ ) { var p = D( i ); var q = D( i + 1 ); float v0 = v + circ * i / n, v1 = v + circ * (i + 1) / n; E( b, m, p + q, new[] { a + p * rad, c + p * rad * taper, c + q * rad * taper, a + q * rad }, new Vector2[] { new( u, v0 ), new( u + len, v0 ), new( u + len, v1 ), new( u, v1 ) } ); }
	if ( !caps ) return;
	foreach ( var (o, sgn, k) in new[] { (a, -1f, 1f), (c, 1f, taper) } ) E( capB ?? b, capB is null ? m : PINE, f * sgn, Enumerable.Range( 0, n ).Select( i => o + D( i ) * rad * k ).ToArray(), Enumerable.Range( 0, n ).Select( i => { float q = ph + i * 6.28318f / n; return new Vector2( u + MathF.Cos( q ) * rad * .25f, .3f + MathF.Sin( q ) * rad * .25f ); } ).ToArray() );
}
string AnyLog() => "log" + rng.Next( 3 );
Vector3 V2( Vector2 o, Vector2 d, float s, float n, float z ) => new( o.x + d.x * s - d.y * n, o.y + d.y * s + d.x * n, z );   // s along the wall, n to its left
IEnumerable<(float a, float b)> Runs( float a, float b, IEnumerable<(float a, float b)> holes ) { float at = a; foreach ( var h in holes.OrderBy( q => q.a ) ) { if ( h.a > at + .01f ) yield return (at, MathF.Min( h.a, b )); at = MathF.Max( at, h.b ); } if ( b > at + .01f ) yield return (at, b); }
const float CRS = .27f;
void LogWall( Vector2 o, Vector2 d, float len, float z0, int courses, (float a, float b, int k0, int k1)[] open, float e0 = .38f, float e1 = .38f, Func<int, float> trim = null )
{
	for ( int k = 0; k < courses; k++ )
	{
		float z = z0 + (k + .5f) * CRS, t = trim?.Invoke( k ) ?? 0; float a = trim is null || t <= 0 ? -e0 + R( -.05f, .05f ) : t, b = trim is null || t <= 0 ? len + e1 + R( -.05f, .05f ) : len - t; if ( b - a < .3f ) break; string fin = AnyLog();
		foreach ( var (s, q) in Runs( a, b, open.Where( w => k >= w.k0 && k < w.k1 ).Select( w => (w.a, w.b) ) ) ) Log( fin, V2( o, d, s, 0, z ), V2( o, d, q, 0, z ), .15f, 10 );
	}
}
// lining and architrave round an opening
void Casing( string b, Vector2 o, Vector2 d, float s0, float s1, float z0, float z1, float depth, bool sill, float arch = .11f )
{
	var up = new Vector3( -d.y, d.x, 0 ); float t = .045f;
	foreach ( float s in new[] { s0 - t / 2, s1 + t / 2 } ) Beam( b, WD, V2( o, d, s, 0, z0 ), V2( o, d, s, 0, z1 ), t, depth, up );
	Beam( b, WD, V2( o, d, s0 - t, 0, z1 + t / 2 ), V2( o, d, s1 + t, 0, z1 + t / 2 ), depth, t ); if ( sill ) Beam( b, WD, V2( o, d, s0 - .09f, 0, z0 - t / 2 ), V2( o, d, s1 + .09f, 0, z0 - t / 2 ), depth + .1f, t );
	foreach ( int q in new[] { -1, 1 } )
	{
		float n = q * (depth / 2 + .012f); foreach ( float s in new[] { s0 - arch / 2, s1 + arch / 2 } ) Beam( b, WD, V2( o, d, s, n, z0 - (sill ? t : 0) ), V2( o, d, s, n, z1 ), arch, .028f, up );
		Beam( b, WD, V2( o, d, s0 - arch - .03f, n, z1 + arch / 2 ), V2( o, d, s1 + arch + .03f, n, z1 + arch / 2 ), .034f, arch + .02f );
	}
}
// vertical boarding, both faces, clipped to top(s)
void Boards( string b, string m, Vector2 o, Vector2 d, float len, float z0, Func<float, float> top, (float a, float b, float z0, float z1)[] open, float thick, float bw = .16f, bool batten = false, string inner = null )
{
	int n = (int)MathF.Ceiling( len / bw ); bw = len / n; var cuts = new SortedSet<float>( Enumerable.Range( 0, n + 1 ).Select( i => i * bw ) ); foreach ( var h in open ) { cuts.Add( h.a ); cuts.Add( h.b ); } var c = cuts.ToArray();
	for ( int i = 0; i + 1 < c.Length; i++ )
	{
		float s0 = c[i], s1 = c[i + 1]; if ( s1 - s0 < .004f ) continue; float mid = (s0 + s1) / 2, t0 = top( s0 ), t1 = top( s1 ); if ( MathF.Max( t0, t1 ) < z0 + .02f ) continue;
		foreach ( var (a, q) in Runs( z0, MathF.Max( t0, t1 ), open.Where( w => mid > w.a && mid < w.b ).Select( w => (w.z0, w.z1) ) ) ) foreach ( int side in new[] { -1, 1 } )
		{
			float n0 = side * thick / 2, bev = MathF.Min( .008f, (s1 - s0) / 4 ), n1 = n0 - side * .009f; float Z( float s ) => MathF.Max( a, MathF.Min( q, t0 + (t1 - t0) * (s - s0) / (s1 - s0) ) ); var nn = V2( default, d, 0, side, 0 ); var bk = side < 0 || inner is null ? b : inner; var mt = bk == inner ? PINE : m;
			Grain( bk, mt, nn, V2( o, d, s0 + bev, n0, a ), V2( o, d, s0 + bev, n0, Z( s0 + bev ) ), V2( o, d, s1 - bev, n0, Z( s1 - bev ) ), V2( o, d, s1 - bev, n0, a ) );
			Grain( bk, mt, nn, V2( o, d, s0, n1, a ), V2( o, d, s0, n1, Z( s0 ) ), V2( o, d, s0 + bev, n0, Z( s0 + bev ) ), V2( o, d, s0 + bev, n0, a ) ); Grain( bk, mt, nn, V2( o, d, s1 - bev, n0, a ), V2( o, d, s1 - bev, n0, Z( s1 - bev ) ), V2( o, d, s1, n1, Z( s1 ) ), V2( o, d, s1, n1, a ) );
			if ( batten && side < 0 && Z( s0 ) > a + .05f && i > 0 && !open.Any( w => MathF.Abs( s0 - w.a ) < .03f || MathF.Abs( s0 - w.b ) < .03f ) ) { float z1 = Z( s0 ), nb = n0 - .014f; Grain( bk, mt, nn, V2( o, d, s0 - .014f, nb, a ), V2( o, d, s0 - .014f, nb, z1 ), V2( o, d, s0 + .014f, nb, z1 ), V2( o, d, s0 + .014f, nb, a ) ); foreach ( int w in new[] { -1, 1 } ) Grain( bk, mt, nn, V2( o, d, s0 + w * .014f, nb, a ), V2( o, d, s0 + w * .014f, nb, z1 ), V2( o, d, s0 + w * .036f, n0, z1 ), V2( o, d, s0 + w * .036f, n0, a ) ); }
		}
	}
}
// coursed rubble: individual bevelled stones over a mortar bed. o = lower left seen from outside
void Rubble( Vector3 o, Vector3 u, Vector3 n, float w, float h, float scale = 1, Func<float, float, bool> skip = null )
{
	var up = Vector3.Up; if ( skip is null ) Flat( "mortar", CONC, n, 3.2f, o, o + u * w, o + u * w + up * h, o + up * h );
	for ( float z = 0; z < h - .02f; )
	{
		float rh = MathF.Min( R( .17f, .36f ) * scale, h - z ); if ( h - z - rh < .1f ) rh = h - z;
		for ( float x = 0; x < w - .02f; )
		{
			float rw = MathF.Min( rh * R( 1.0f, 2.3f ), w - x ); if ( w - x - rw < .12f ) rw = w - x; float mx = x + rw / 2, mz = z + rh / 2;
			if ( skip is null || !skip( mx, mz ) )
			{
				float g = .013f, d = R( .035f, .085f ) * MathF.Sqrt( scale ), c = d * R( .5f, .9f ); Vector3 P( float a, float b, float t ) => o + u * a + up * b + n * t; float J() => R( -.014f, .014f );
				var A = new[] { P( x + g, z + g, -.01f ), P( x + rw - g, z + g, -.01f ), P( x + rw - g, z + rh - g, -.01f ), P( x + g, z + rh - g, -.01f ) }; var B = new[] { P( x + g + c + J(), z + g + c + J(), d + J() ), P( x + rw - g - c + J(), z + g + c + J(), d + J() ), P( x + rw - g - c + J(), z + rh - g - c + J(), d + J() ), P( x + g + c + J(), z + rh - g - c + J(), d + J() ) };
				string m = rng.Next( 3 ) == 0 ? ROCK2 : ROCK; var ou = new Vector2( R( 0, 1 ), R( 0, 1 ) ); Vector2 T( Vector3 v ) => ou + new Vector2( Vector3.Dot( v - o, u ), -(v - o).z ) / 1.7f; void F( Vector3 nn, params Vector3[] p ) => E( "stone", m, nn, p, p.Select( T ).ToArray() );
				F( n, B ); F( n - up, A[0], A[1], B[1], B[0] ); F( n + u, A[1], A[2], B[2], B[1] ); F( n + up, A[2], A[3], B[3], B[2] ); F( n - u, A[3], A[0], B[0], B[3] );
			}
			x += rw;
		}
		z += rh;
	}
}
void Slab( Vector3 lo, Vector3 hi ) { string m = ROCK2; BoxL( "stone", m, lo, hi, 1.9f ); }
void StoneBox( Vector3 lo, Vector3 hi, string sides = "nsew", bool quoins = true )
{
	float w = hi.x - lo.x, l = hi.y - lo.y, h = hi.z - lo.z;
	if ( sides.Contains( 's' ) ) Rubble( lo, new( 1, 0, 0 ), new( 0, -1, 0 ), w, h ); if ( sides.Contains( 'n' ) ) Rubble( new( hi.x, hi.y, lo.z ), new( -1, 0, 0 ), new( 0, 1, 0 ), w, h );
	if ( sides.Contains( 'e' ) ) Rubble( new( hi.x, lo.y, lo.z ), new( 0, 1, 0 ), new( 1, 0, 0 ), l, h ); if ( sides.Contains( 'w' ) ) Rubble( new( lo.x, hi.y, lo.z ), new( 0, -1, 0 ), new( -1, 0, 0 ), l, h );
	if ( !quoins ) return;
	foreach ( var (cx, sx, cs) in new[] { (lo.x, -1, 'w'), (hi.x, 1, 'e') } ) foreach ( var (cy, sy, ct) in new[] { (lo.y, -1, 's'), (hi.y, 1, 'n') } )
	{
		if ( !sides.Contains( cs ) || !sides.Contains( ct ) ) continue; int i = 0;
		for ( float z = lo.z; z < hi.z - .05f; i++ ) { float q = MathF.Min( R( .24f, .34f ), hi.z - z ), a = (i & 1) == 0 ? .42f : .22f, c = (i & 1) == 0 ? .22f : .42f, px = R( .075f, .1f ), py = R( .075f, .1f ); a = MathF.Min( a, w * .45f ); c = MathF.Min( c, l * .45f );
			float x0 = cx + sx * px, x1 = cx - sx * a, y0 = cy + sy * py, y1 = cy - sy * c; BoxL( "stone", rng.Next( 2 ) == 0 ? ROCK : ROCK2, new( MathF.Min( x0, x1 ), MathF.Min( y0, y1 ), z + .008f ), new( MathF.Max( x0, x1 ), MathF.Max( y0, y1 ), z + q - .008f ), R( 1.5f, 2.1f ) ); z += q; }
	}
}
// gable roof, ridge along local y; zr = underside of decking at the ridge
void GableRoof( float cx, float half, float zr, float tan, float y0, float y1, string kind, float step, float rw, float rh, int only = 0, string raft = "trim" )
{
	float cs = 1 / MathF.Sqrt( 1 + tan * tan ), sn = tan * cs, L = half / cs;
	foreach ( int s in new[] { -1, 1 } )
	{
		if ( only != 0 && s != only ) continue; var n = new Vector3( s * sn, 0, cs ); Vector3 P( float d, float y, float lift ) => new Vector3( cx + s * (half - d * cs), y, zr - half * tan + d * sn ) + n * lift; float len = y1 - y0;
		E( "ceil", CEIL, -n, new[] { P( 0, y0, 0 ), P( 0, y1, 0 ), P( L, y1, 0 ), P( L, y0, 0 ) }, new Vector2[] { new( 0, 0 ), new( len / 3.25f, 0 ), new( len / 3.25f, L / 3.25f ), new( 0, L / 3.25f ) } );
		if ( kind == SLATE )
		{
			const float C = .4064f; for ( int i = 0; i * C < L; i++ )
			{
				float d0 = i * C, d1 = MathF.Min( L, d0 + C ), v0 = .117f + .125f * (8 - i % 8), v1 = v0 - .125f * (d1 - d0) / C, u = i % 8 == 0 ? 0 : 0; float l0 = i == 0 ? .085f : .09f, l1 = .09f - .032f * (d1 - d0) / C;
				E( "roof", SLATE, n, new[] { P( d0, y0, l0 ), P( d0, y1, l0 ), P( d1, y1, l1 ), P( d1, y0, l1 ) }, new Vector2[] { new( u, v0 ), new( u + len / 3.25f, v0 ), new( u + len / 3.25f, v1 ), new( u, v1 ) } );
				var dn = new Vector3( s * cs, 0, -sn ); E( "roof", SLATE, dn, new[] { P( d0, y0, i == 0 ? 0 : .055f ), P( d0, y1, i == 0 ? 0 : .055f ), P( d0, y1, l0 ), P( d0, y0, l0 ) }, new Vector2[] { new( 0, .05f ), new( len / 3.25f, .05f ), new( len / 3.25f, .06f ), new( 0, .06f ) } );
			}
		}
		else
		{
			float a = -.05f; E( "roof", kind, n, new[] { P( a, y0, .06f ), P( a, y1, .06f ), P( L, y1, .06f ), P( L, y0, .06f ) }, new Vector2[] { new( 0, 0 ), new( len / 3.25f, 0 ), new( len / 3.25f, -(L - a) / 3.25f ), new( 0, -(L - a) / 3.25f ) } );
			E( "roof", kind, -n, new[] { P( a, y0, .05f ), P( a, y1, .05f ), P( .1f, y1, .05f ), P( .1f, y0, .05f ) }, new Vector2[] { new( 0, 0 ), new( len / 3.25f, 0 ), new( len / 3.25f, .05f ), new( 0, .05f ) } );
			if ( kind == SEAM ) for ( float y = y0 + .02f; y < y1; y += .4064f ) { var A = P( a, y, .075f ); var B = P( L, y, .075f ); var o = new Vector3( 0, .012f, 0 ); var h = n * .018f; foreach ( var (nn, p) in new[] { (n, new[] { A - o + h, B - o + h, B + o + h, A + o + h }), (new Vector3( 0, 1, 0 ), new[] { A + o - h, B + o - h, B + o + h, A + o + h }), (new Vector3( 0, -1, 0 ), new[] { A - o - h, B - o - h, B - o + h, A - o + h }) } ) E( "roof", SEAM, nn, p, new Vector2[] { new( .05f, 0 ), new( .05f, L / 3.25f ), new( .08f, L / 3.25f ), new( .08f, 0 ) } ); }
		}
		for ( float y = y0 + .1f; y < y1 - .05f; y += step ) Beam( raft, WD, P( .03f, y, -rh / 2 ), P( L, y, -rh / 2 ), rw, rh, n );
		Beam( raft, WD, P( -.02f, y0, -.06f ), P( -.02f, y1, -.06f ), .035f, .2f, n );
		foreach ( var (y, q) in new[] { (y0, -1), (y1, 1) } ) { Beam( raft, WD, P( -.05f, y + q * .025f, -.055f ), P( L, y + q * .025f, -.055f ), .05f, .27f, n ); }
	}
	if ( only == 0 ) foreach ( int s in new[] { -1, 1 } ) Beam( kind == SLATE ? "iron" : "roof", kind == SLATE ? IRON : kind == CORR ? GALV : kind, new( cx + s * .11f, y0 - .03f, zr + .115f - .11f * tan * .5f ), new( cx + s * .11f, y1 + .03f, zr + .115f - .11f * tan * .5f ), .26f, .025f, new Vector3( s * sn, 0, cs ) );
}
GameObject P3( string id, float x, float y, float z, float yaw = 0, float scale = 1, Color? tint = null, bool solid = true ) => Put( id, W( new Vector3( x, y, z ) ), FA + yaw, part, scale, null, solid, tint );
string S( string dir, string n ) => $"{SB}{dir}/{n}.vmdl";
Color doorGreen = new( .23f, .34f, .28f ), brown = new( .45f, .33f, .25f ), winTint = new( .55f, .45f, .36f );
// window model fitted to an opening s0..s1, z0..z1 in a wall
void Window( Vector2 o, Vector2 d, float s0, float s1, float z0, float z1, Color? tint = null )
{
	var g = Put( "old_window", W( V2( o, d, (s0 + s1) / 2, 0, z0 ) ), FA + MathF.Atan2( d.y, d.x ) * 57.29578f - 90, part, 1, null, true, tint ?? winTint ); g.WorldScale = new Vector3( .84f, (s1 - s0 - .016f) * U / 56, (z1 - z0 - .02f) * U / 76 ); g.WorldPosition += Vector3.Up * .01f * U;
	foreach ( int q in new[] { -1, 1 } ) Flat( "glass", GLASS, V2( default, d, 0, q, 0 ), 2, V2( o, d, s0 + .06f, q * .004f, z0 + .06f ), V2( o, d, s1 - .06f, q * .004f, z0 + .06f ), V2( o, d, s1 - .06f, q * .004f, z1 - .06f ), V2( o, d, s0 + .06f, q * .004f, z1 - .06f ) );
}
// leaves stand open; using one swings it shut (same method as downtown.cs)
int doorCount = 0; void Hinge( GameObject g, float close ) { foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; var d = g.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = close; d.OpenAwayFromPlayer = false; d.AutoClose = false; doorCount++; }
// door frame and leaf (clear width about 1.05 m at .86)
void Door( Vector2 o, Vector2 d, float s, float z, float swing, string leaf, Color tint, float k = .86f, bool flip = false, Color? frame = null )
{
	float yaw = MathF.Atan2( d.y, d.x ) * 57.29578f - 90; Put( "wooden_door_frame_single_01a", W( V2( o, d, s, .05f * k, z ) ), FA + yaw, part, k, null, true, frame ?? brown );
	float h = (flip ? -1 : 1) * 23.8f * k / U; Hinge( Put( leaf, W( V2( o, d, s + h, -.01f, z + .012f ) ), FA + yaw + swing + (flip ? 180 : 0), part, k, null, true, tint ), -swing );
	Log( "iron", V2( o, d, s, 0, z - .5f ), V2( o, d, s, 0, z - .49f ), .004f, 3, IRON );
}
void Text( string s, Vector3 at, Vector3 outward, float cap, Color c, int weight = 600 )
{
	var g = new GameObject( true, "Lettering" ); g.Parent = part; g.WorldPosition = at * U; g.WorldRotation = Rotation.LookAt( -outward, Vector3.Up ); var t = g.Components.Create<TextRenderer>(); t.TextScope = new TextRendering.Scope( s, c, 96, "Roboto", weight ); t.Scale = cap * U / 68f;
}
var warm = new Color( 1f, .78f, .52f );
void Pendant( float x, float y, float ztop, float drop, float radius, float power ) { Log( "iron", new( x, y, ztop ), new( x, y, ztop - drop ), .008f, 5, IRON ); P3( "pendant_light", x, y, ztop - drop, 0, 1.25f, null, false ); Lamp( W( new( x, y, ztop - drop - .45f ) ), radius, warm * power, part ); }
void Sconce( Vector2 o, Vector2 d, float s, float n, float z, float radius, float power ) { float yaw = MathF.Atan2( d.y, d.x ) * 57.29578f + (n > 0 ? 90 : -90); var at = V2( o, d, s, n, z ); Put( "sconce_wall_light", W( at ), FA + yaw, part, 1, null, false ); Lamp( W( V2( o, d, s, n + MathF.Sign( n ) * .32f, z - .35f ) ), radius, warm * power, part ); }
// routed timber sign on two posts, readable from both sides if back is given
void Sign( float x, float y, float z, float yaw, string[] lines, float width = 1.7f, float cap = .13f, bool back = false, float clear = 1.0f )
{
	var (fo, fa) = (FO, FA); Frame( x, y, z, yaw ); float h = lines.Length * cap * 1.75f + .16f; foreach ( int s in new[] { -1, 1 } ) { Log( "pole", new( s * (width / 2 + .02f), 0, -.6f ), new( s * (width / 2 + .02f), 0, clear + h + .14f ), .06f, 8 ); }
	int nb = Math.Max( 1, (int)MathF.Round( h / .24f ) ); for ( int i = 0; i < nb; i++ ) Beam( "stained", WD, new( -width / 2 - .06f, -.075f, clear + (i + .5f) * h / nb ), new( width / 2 + .06f, -.075f, clear + (i + .5f) * h / nb ), .045f, h / nb - .006f );
	for ( int i = 0; i < lines.Length; i++ ) Text( lines[i], W( new( 0, -.102f, clear + h - .08f - (i + .5f) * cap * 1.75f ) ), W( new( 0, -1, 0 ) ) - W( default ), cap * (i == 0 ? 1.12f : .86f), new Color( .93f, .88f, .74f ) );
	if ( back ) { for ( int i = 0; i < nb; i++ ) Beam( "stained", WD, new( -width / 2 - .06f, .075f, clear + (i + .5f) * h / nb ), new( width / 2 + .06f, .075f, clear + (i + .5f) * h / nb ), .045f, h / nb - .006f ); for ( int i = 0; i < lines.Length; i++ ) Text( lines[i], W( new( 0, .102f, clear + h - .08f - (i + .5f) * cap * 1.75f ) ), W( new( 0, 1, 0 ) ) - W( default ), cap * (i == 0 ? 1.12f : .86f), new Color( .93f, .88f, .74f ) ); }
	(FO, FA) = (fo, fa);
}
void Marker( float x, float y, float yaw, string text, bool blaze = true )
{
	var (fo, fa) = (FO, FA); Frame( x, y, Ground( x, y ), yaw ); Beam( "trim", WD, new( 0, 0, -.5f ), new( 0, 0, 1.25f ), .11f, .11f ); Beam( "trim", WD, new( 0, 0, 1.25f ), new( 0, 0, 1.3f ), .07f, .07f );
	if ( blaze ) foreach ( int q in new[] { -1, 1 } ) Flat( "cream", PAINTM, new( 0, q, 0 ), 3, new( -.03f, q * .0565f, .62f ), new( .03f, q * .0565f, .62f ), new( .03f, q * .0565f, .78f ), new( -.03f, q * .0565f, .78f ) );
	if ( text != null ) { Beam( "stained", WD, new( -.32f, -.075f, 1.08f ), new( .42f, -.075f, 1.08f ), .035f, .17f ); Text( text, W( new( .05f, -.096f, 1.08f ) ), W( new( 0, -1, 0 ) ) - W( default ), .075f, new Color( .93f, .88f, .74f ) ); }
	(FO, FA) = (fo, fa);
}
// surface strip draped on the ground
List<Vector2> Resample( Vector2[] c, float step )
{
	var o = new List<Vector2>(); var q = new List<Vector2> { c[0] * 2 - c[1] }; q.AddRange( c ); q.Add( c[^1] * 2 - c[^2] );
	for ( int k = 1; k + 2 < q.Count; k++ ) { int n = Math.Max( 2, (int)((q[k + 1] - q[k]).Length / step) ); for ( int i = 0; i < n; i++ ) { float t = i / (float)n; Vector2 a = q[k - 1], b = q[k], d = q[k + 1], e = q[k + 2]; o.Add( (b * 2 + (d - a) * t + (a * 2 - b * 5 + d * 4 - e) * t * t + (b * 3 - a - d * 3 + e) * t * t * t) * .5f ); } }
	o.Add( c[^1] ); return o;
}
void Trail( string m, Vector2[] c, float width, float lift = .05f, float wob = .14f, float rep = 3.25f )
{
	var l = Resample( c, .625f ); int n = Math.Max( 3, (int)MathF.Ceiling( width / .5f ) ); float along = 0; Vector3[] last = null; float lastA = 0;
	for ( int k = 0; k < l.Count; k++ )
	{
		var t = (l[Math.Min( k + 1, l.Count - 1 )] - l[Math.Max( k - 1, 0 )]).Normal; var r = new Vector2( t.y, -t.x ); if ( k > 0 ) along += (l[k] - l[k - 1]).Length; float wl = width / 2 + R( -wob, wob ), wr = width / 2 + R( -wob, wob );
		if ( k == 0 || k == l.Count - 1 ) { wl *= .55f; wr *= .55f; }
		var row = new List<Vector3>(); void A( float off, float up ) { var p = l[k] + r * off; row.Add( new( p.x, p.y, Ground( p.x, p.y ) + up ) ); }
		A( -wl - .3f, -.07f ); for ( int i = 0; i <= n; i++ ) A( -wl + (wl + wr) * i / n, lift * (i == 0 || i == n ? .55f : 1) ); A( wr + .3f, -.07f );
		if ( last != null ) for ( int i = 0; i + 1 < row.Count; i++ ) { var p = new[] { last[i], last[i + 1], row[i + 1], row[i] }; var (fo, fa) = (FO, FA); Frame( 0, 0, 0 ); E( "ground", m, Vector3.Up, p, p.Select( v => new Vector2( v.x, -v.y ) / rep ).ToArray() ); (FO, FA) = (fo, fa); }
		last = row.ToArray();
	}
}
// post and rail between two points (post tops follow the line)
void Rail( string b, Vector3 a, Vector3 c, float h = 1.0f, bool endPosts = true, float every = 1.9f, bool balusters = false, float postDown = .1f )
{
	int n = Math.Max( 1, (int)MathF.Round( (c - a).WithZ( 0 ).Length / every ) ); var up = Vector3.Up;
	for ( int i = endPosts ? 0 : 1; i <= (endPosts ? n : n - 1); i++ ) { var p = Vector3.Lerp( a, c, i / (float)n ); Beam( b, WD, p - up * postDown, p + up * (h + .03f), .09f, .09f ); }
	Beam( b, WD, a + up * h, c + up * h, .12f, .05f ); Beam( b, WD, a + up * (h * .16f), c + up * (h * .16f), .05f, .08f );
	if ( !balusters ) Beam( b, WD, a + up * (h * .58f), c + up * (h * .58f), .05f, .09f );
	else { int m = (int)((c - a).WithZ( 0 ).Length / .13f); for ( int i = 1; i < m; i++ ) { var p = Vector3.Lerp( a, c, i / (float)m ); Beam( b, WD, p + up * (h * .17f), p + up * (h - .02f), .035f, .035f, null, false ); } }
}
void DeckX( string b, float x0, float x1, float y0, float y1, float z, float bw = .14f ) { int n = (int)MathF.Round( (y1 - y0) / bw ); bw = (y1 - y0) / n; for ( int i = 0; i < n; i++ ) { float y = y0 + (i + .5f) * bw, j = R( -.012f, .012f ); Beam( b, WD, new( x0 + j, y, z - .02f + R( -.0015f, .0015f ) ), new( x1 + j, y, z - .02f ), bw - .008f, .04f ); } }
void DeckY( string b, float x0, float x1, float y0, float y1, float z, float bw = .14f ) { int n = (int)MathF.Round( (x1 - x0) / bw ); bw = (x1 - x0) / n; for ( int i = 0; i < n; i++ ) { float x = x0 + (i + .5f) * bw, j = R( -.012f, .012f ); Beam( b, WD, new( x, y0 + j, z - .02f + R( -.0015f, .0015f ) ), new( x, y1 + j, z - .02f ), bw - .008f, .04f ); } }
// open-riser stair flight; a = nosing line of the floor below, dir = plan direction, first tread one riser up
void Flight( string b, Vector3 a, Vector2 dir, int risers, float rise, float going, float width, bool closed = false )
{
	var d = new Vector3( dir.x, dir.y, 0 ); var s = new Vector3( -dir.y, dir.x, 0 ); for ( int i = 1; i < risers; i++ ) { var c = a + d * ((i - .5f) * going) + Vector3.Up * (rise * i - .025f); Beam( b, WD, c - s * (width / 2), c + s * (width / 2), going + .03f, .05f ); if ( closed ) { var k = a + d * ((i - 1) * going + .02f) + Vector3.Up * (rise * (i - .5f) - .025f); Beam( b, WD, k - s * (width / 2 - .02f), k + s * (width / 2 - .02f), .02f, rise ); } }
	foreach ( int q in new[] { -1, 1 } ) Beam( b, WD, a + s * (q * (width / 2 + .025f)) + Vector3.Up * (.03f) - d * .05f, a + s * (q * (width / 2 + .025f)) + d * ((risers - 1) * going + .1f) + Vector3.Up * (rise * (risers - .45f) + .0f), .05f, .3f );
}

// soft goods: superellipsoid cushion, axis aligned in the local frame
void Cushion( string b, string m, Vector3 c, Vector3 size, float e = .45f, float rep = 1f, int nu = 20, int nv = 8 )
{
	float Pw( float v ) => MathF.Sign( v ) * MathF.Pow( MathF.Abs( v ), e ); Vector3 At( int i, int j ) { float u = i % nu * 6.28318f / nu, v = -MathF.PI / 2 + j * MathF.PI / nv; return c + new Vector3( Pw( MathF.Cos( v ) ) * Pw( MathF.Cos( u ) ) * size.x / 2, Pw( MathF.Cos( v ) ) * Pw( MathF.Sin( u ) ) * size.y / 2, Pw( MathF.Sin( v ) ) * size.z / 2 ); }
	for ( int j = 0; j < nv; j++ ) for ( int i = 0; i < nu; i++ ) { var p = j == 0 ? new[] { At( 0, 0 ), At( i, 1 ), At( i + 1, 1 ) } : j == nv - 1 ? new[] { At( i, j ), At( i + 1, j ), At( 0, nv ) } : new[] { At( i, j ), At( i + 1, j ), At( i + 1, j + 1 ), At( i, j + 1 ) }; var n = p.Aggregate( Vector3.Zero, ( a, q ) => a + q ) / p.Length - c; if ( Vector3.Cross( p[1] - p[0], p[2] - p[0] ).Length < 1e-9f ) continue; E( b, m, n, p, p.Select( q => new Vector2( q.x + q.z, q.y + q.z ) / rep + new Vector2( .37f, .37f ) ).ToArray() ); }
}
// bed models are oversized, so they are scaled to a 1.6 x 2.2 m double; head at local -x of yaw 0
void DoubleBed( float x, float y, float z, float yaw, string quilt )
{
	var (fo, fa) = (FO, FA); var o = W( new( x, y, z ) ); Frame( o.x, o.y, o.z, FA + yaw ); P3( "bed_frame_01", 0, 0, 0, 0, .68f ); P3( "mattress", .02f, -.0f, .27f, 90, .66f );
	Cushion( quilt, RUG, new( .32f, 0, .5f ), new( 1.42f, 1.55f, .24f ), .28f, 1.1f, 28, 10 ); foreach ( int q in new[] { -1, 1 } ) Cushion( "linen", TILE, new( -.68f, q * .36f, .62f ), new( .42f, .64f, .15f ), .55f, 40 ); (FO, FA) = (fo, fa);
}
void SingleBed( float x, float y, float z, float yaw, string quilt )
{
	var (fo, fa) = (FO, FA); var o = W( new( x, y, z ) ); Frame( o.x, o.y, o.z, FA + yaw ); P3( S( "home/metal_bed_frame_01", "metal_bed_frame_01" ), 0, 0, 0 ); P3( S( "home/single_mattress", "single_mattress" ), 0, 0, .37f );
	Cushion( quilt, RUG, new( .2f, 0, .58f ), new( 1.5f, 1.04f, .2f ), .28f, 1.1f, 28, 10 ); Cushion( "linen", TILE, new( -.74f, 0, .67f ), new( .38f, .62f, .14f ), .55f, 40 ); (FO, FA) = (fo, fa);
}

// stacked split logs along local x, open face toward local -y
void Woodpile( Vector3 o, float len, float high, float depth = .42f )
{
	float r = .062f, z = r; bool odd = false; for ( ; z < high; z += r * 1.78f, odd = !odd ) for ( float x = odd ? r * 2 : r; x < len - r * .5f; x += r * 2.05f ) { float k = r * R( .8f, 1.05f ), j = R( -.03f, .03f ); Log( "bark", o + new Vector3( x, j, z ), o + new Vector3( x + R( -.01f, .01f ), depth + j, z ), k, 7, WD, 1, true, "linen" ); }
}
// timber lamp post with the bracket light
void LampPost( float x, float y, float yaw, float power = 1.5f )
{
	Frame( x, y, Ground( x, y ), yaw ); Log( "pole", new( 0, 0, -.6f ), new( 0, 0, 3.3f ), .085f, 10, WD, .85f ); Beam( "trim", WD, new( 0, -.12f, 3.05f ), new( 0, .55f, 3.05f ), .07f, .09f ); Beam( "trim", WD, new( 0, .06f, 2.6f ), new( 0, .45f, 3.01f ), .05f, .06f );
	P3( "pendant_light", 0, .5f, 3.0f, 0, 1, null, false ); Lamp( W( new( 0, .5f, 2.6f ) ), 9, warm * power, part );
}


// ============================================================ lake helpers
const float LAKE = 124f, DECKZ = 124.85f;
float Gl( float x, float y ) { var w = W( new( x, y, 0 ) ); return Ground( w.x, w.y ) - FO.z; }
(float lo, float hi) Under( float x0, float x1, float y0, float y1 ) { float lo = 1e9f, hi = -1e9f; for ( int i = 0; i <= 8; i++ ) for ( int j = 0; j <= 8; j++ ) { float g = Gl( x0 + (x1 - x0) * i / 8, y0 + (y1 - y0) * j / 8 ); lo = MathF.Min( lo, g ); hi = MathF.Max( hi, g ); } return (lo, hi); }
// put the frame on sloping ground so that the floor clears the highest point under the footprint
void Site( float x, float y, float deg, float hx, float hy, float over = .16f ) { Frame( x, y, 0, deg ); var (_, hi) = Under( -hx, hx, -hy, hy ); Frame( x, y, hi + over, deg ); }
void Plinth( float hx, float hy, float drop = .1f ) { var (lo, _) = Under( -hx, hx, -hy, hy ); StoneBox( new( -hx - .08f, -hy - .08f, lo - .45f ), new( hx + .08f, hy + .08f, -drop ) ); }
void PostTo( float x, float y, float top, float w = .14f, string b = "trim" ) { float g = Gl( x, y ); if ( g > top - .05f ) return; Beam( b, WD, new( x, y, g - .7f ), new( x, y, top ), w, w ); if ( FO.z + g > LAKE + .1f && top - g > .4f ) BoxL( "mortar", CONC, new( x - .18f, y - .18f, g - .5f ), new( x + .18f, y + .18f, g + .07f ) ); }
// timber deck on posts; rails = sides (n s e w) with a guard, gap = opening on one side
void Deck( float x0, float x1, float y0, float y1, string rails = "", char gs = ' ', float ga = 0, float gb = 0, float z = 0, bool along = false )
{
	if ( along ) DeckX( "deck", x0, x1, y0, y1, z ); else DeckY( "deck", x0, x1, y0, y1, z ); int nx = Math.Max( 1, (int)MathF.Round( (x1 - x0) / 2.4f ) ), ny = Math.Max( 1, (int)MathF.Round( (y1 - y0) / 2.4f ) );
	for ( int j = 0; j <= ny; j++ ) { float y = y0 + .08f + (y1 - y0 - .16f) * j / ny; Beam( "trim", WD, new( x0 + .02f, y, z - .14f ), new( x1 - .02f, y, z - .14f ), .08f, .2f ); for ( int i = 0; i <= nx; i++ ) PostTo( x0 + .1f + (x1 - x0 - .2f) * i / nx, y, z - .2f ); }
	foreach ( float x in new[] { x0 + .03f, x1 - .03f } ) Beam( "trim", WD, new( x, y0, z - .13f ), new( x, y1, z - .13f ), .05f, .18f );
	foreach ( char c in rails ) { Vector3 P( float s ) => c switch { 'n' => new( s, y1 - .06f, z ), 's' => new( s, y0 + .06f, z ), 'e' => new( x1 - .06f, s, z ), _ => new( x0 + .06f, s, z ) }; float a = c is 'n' or 's' ? x0 + .06f : y0 + .06f, b = c is 'n' or 's' ? x1 - .06f : y1 - .06f; if ( c != gs ) Rail( "trim", P( a ), P( b ) ); else { if ( ga - a > .25f ) Rail( "trim", P( a ), P( ga ) ); if ( b - gb > .25f ) Rail( "trim", P( gb ), P( b ) ); } }
}
// open timber stair from a floor edge down to wherever the ground is
void StairDown( float x, float y, float dx, float dy, float width, float z = 0, bool rail = true )
{
	int n = 1; float g = 0; for ( ; n < 60; n++ ) { float r = (n - 1) * .28f + .12f; g = Gl( x + dx * r, y + dy * r ); if ( z - g <= n * .19f ) break; } float rise = (z - g) / n; if ( n < 2 ) return; var a = new Vector3( x + dx * (n - 1) * .28f, y + dy * (n - 1) * .28f, g ); Flight( "deck", a, new( -dx, -dy ), n, rise, .28f, width );
	var s = new Vector3( -dy, dx, 0 ); var top = new Vector3( x, y, z ); if ( rail && n > 4 ) foreach ( int q in new[] { -1, 1 } ) Rail( "trim", a + s * (q * (width / 2 + .1f)) + Vector3.Up * .12f, top + s * (q * (width / 2 + .1f)) + Vector3.Up * .02f, .95f, true, 2f ); BoxL( "mortar", CONC, a - new Vector3( .3f + MathF.Abs( s.x ) * width / 2, .3f + MathF.Abs( s.y ) * width / 2, .5f ), a + new Vector3( .3f + MathF.Abs( s.x ) * width / 2, .3f + MathF.Abs( s.y ) * width / 2, .02f ) );
}
// log-edged steps cut into a bank, world coordinates, top to bottom
void BankSteps( float ax, float ay, float bx, float by, float width )
{
	var (fo, fa) = (FO, FA); float yaw = MathF.Atan2( by - ay, bx - ax ) * 57.29578f, len = new Vector2( bx - ax, by - ay ).Length; Frame( ax, ay, 0, yaw ); float s0 = 0, z = Gl( 0, 0 ) + .05f;
	for ( float s = .1f; s <= len + .05f; s += .05f ) { float g = Gl( s, 0 ); if ( g > z - .13f && s < len ) continue; if ( s - s0 < .26f && s < len ) continue; float lo = MathF.Min( g, Gl( s0, 0 ) ) - .5f; BoxL( "ground", GRAVEL, new( s0, -width / 2, lo ), new( s, width / 2, z ) ); Log( "pole", new( s - .02f, -width / 2 - .12f, z - .055f ), new( s - .02f, width / 2 + .12f, z - .055f ), .075f, 8 ); foreach ( int q in new[] { -1, 1 } ) Log( "pole", new( s + .06f, q * width * .36f, z - .5f ), new( s + .06f, q * width * .36f, z + .0f ), .025f, 6 ); s0 = s; z = MathF.Max( g + .04f, z - .32f ); }
	(FO, FA) = (fo, fa);
}
void Pile( float x, float y, float top, float r = .115f ) => Log( "pole", new( x, y, Gl( x, y ) - 1.2f ), new( x, y, top ), r, 10, WD, .92f );
// jetty in its own frame: local +y runs out over the water
void Jetty( float x, float y, float deg, float len, float w, float head, bool ladder = true )
{
	Frame( x, y, DECKZ, deg ); DeckX( "deck", -w / 2, w / 2, 0, len, 0, .145f ); if ( head > 0 ) DeckX( "deck", -head / 2, head / 2, len, len + 3, 0, .145f );
	for ( float v = .3f; v < len + .1f; v += 2.5f ) { foreach ( int q in new[] { -1, 1 } ) Pile( q * (w / 2 + .03f), v, (int)(v / 2.5f) % 3 == 2 ? .7f : -.02f ); Beam( "trim", WD, new( -w / 2 - .14f, v + .14f, -.27f ), new( w / 2 + .14f, v + .14f, -.27f ), .1f, .2f ); } foreach ( float q in new[] { -w / 2 + .1f, w / 2 - .1f } ) Beam( "trim", WD, new( q, 0, -.11f ), new( q, len, -.11f ), .08f, .14f );
	if ( head > 0 ) { foreach ( float q in new[] { -head / 2 + .08f, 0, head / 2 - .08f } ) { foreach ( float v in new[] { len + .1f, len + 2.9f } ) Pile( q, v, q == 0 ? -.04f : .75f ); Beam( "trim", WD, new( q, len, -.12f ), new( q, len + 3, -.12f ), .09f, .16f ); } foreach ( float v in new[] { len + .06f, len + 2.94f } ) Beam( "trim", WD, new( -head / 2, v, -.26f ), new( head / 2, v, -.26f ), .08f, .2f ); }
	if ( ladder ) Ladder( head > 0 ? -head / 2 - .06f : -w / 2 - .06f, head > 0 ? len + 1.6f : len - .8f );
}
void Ladder( float x, float y )
{
	float zw = LAKE - FO.z; foreach ( float q in new[] { -.24f, .24f } ) { Log( "iron", new( x, y + q, zw - 1.4f ), new( x, y + q, .85f ), .02f, 8, GALV ); Log( "iron", new( x, y + q, .85f ), new( x + .32f, y + q, .02f ), .02f, 8, GALV ); } for ( float z = zw - 1.3f; z < 0; z += .28f ) Log( "iron", new( x, y - .24f, z ), new( x, y + .24f, z ), .016f, 6, GALV ); ClimbVolume( new( x - .1f, y, (zw - 1.4f + .5f) / 2 ), new( .3f, .5f, 1.9f - zw ) );
}
void ClimbVolume( Vector3 c, Vector3 size ) { var g = new GameObject( true, "Ladder climb volume" ); g.Parent = part; g.WorldPosition = W( c ) * U; g.WorldRotation = Rotation.FromYaw( FA ); g.Tags.Add( "ladder" ); var b = g.Components.Create<BoxCollider>(); b.Scale = size * U; b.IsTrigger = true; b.Static = true; }
void RowBoat( string paint, bool oars = true )
{
	const int NS = 14, NP = 6; float L = 3.7f; Vector3 H( int i, int p, int side, float inn ) { float u = i / (float)NS, x = (u - .5f) * L, full = i == NS ? .03f : MathF.Pow( MathF.Sin( MathF.PI * MathF.Min( .985f, .17f + u * .815f ) ), .62f ), q = p / (float)NP, k = 2 * u - 1, sheer = .52f + .2f * k * k + (u > .5f ? .1f * k : 0), keel = u > .8f ? (u - .8f) * (u - .8f) * 4.5f : 0, yy = MathF.Pow( q, .55f ) * .66f * full * (1 - .12f * (1 - q)); return new( x, side * MathF.Max( 0, yy - inn ), keel + (sheer - keel) * MathF.Pow( q, 1.25f ) + (p == 0 ? inn : 0) ); }
	foreach ( int side in new[] { -1, 1 } ) for ( int i = 0; i < NS; i++ ) for ( int p = 0; p < NP; p++ ) { var a = H( i, p, side, 0 ); var b = H( i + 1, p, side, 0 ); var c = H( i + 1, p + 1, side, 0 ); var d = H( i, p + 1, side, 0 ); var lap = new Vector3( 0, side * .012f, 0 ); Grain( paint, WD, new( 0, side, -.3f ), a + lap, b + lap, c, d ); Grain( "trim", WD, new( 0, -side, .5f ), H( i, p, side, .022f ), H( i + 1, p, side, .022f ), H( i + 1, p + 1, side, .022f ), H( i, p + 1, side, .022f ) ); if ( p == NP - 1 ) Beam( "trim", WD, d, c, .05f, .035f, null, false ); }
	for ( int q = 0; q < NP; q++ ) foreach ( float off in new[] { 0f, .03f } ) { var o = new Vector3( off, 0, 0 ); Grain( paint, WD, new( off > 0 ? 1 : -1, 0, 0 ), H( 0, q, -1, 0 ) + o - new Vector3( 0, .001f, 0 ), H( 0, q, 1, 0 ) + o + new Vector3( 0, .001f, 0 ), H( 0, q + 1, 1, 0 ) + o, H( 0, q + 1, -1, 0 ) + o ); }
	for ( int i = 0; i < 4; i++ ) Beam( "trim", WD, new( -1.55f, -.27f + i * .18f, .175f ), new( 1.05f, -.27f + i * .18f, .175f ), .17f, .02f ); foreach ( var (x, hw) in new[] { (-1.45f, .42f), (-.15f, .6f), (1.05f, .42f) } ) Beam( "trim", WD, new( x, -hw, .37f ), new( x, hw, .37f ), .24f, .03f );
	if ( oars ) foreach ( int side in new[] { -1, 1 } ) { Log( "pole", new( -1.5f, side * .22f, .41f ), new( .75f, side * .3f, .41f ), .02f, 8 ); Beam( "pole", WD, new( .75f, side * .3f, .41f ), new( 1.25f, side * .31f, .41f ), .12f, .015f ); }
}
void Boulder( Vector3 c, float r ) { const int nu = 8, nv = 5; var j = Enumerable.Range( 0, nu * (nv + 1) ).Select( _ => R( .84f, 1.12f ) ).ToArray(); float ph = R( 0, 6 ), sx = R( .9f, 1.3f ), sz = R( .7f, .9f ); Vector3 V( int i, int k ) { float u = ph + i % nu * 6.28318f / nu, v = -1.5708f + k * MathF.PI / nv, q = k is 0 or nv ? 1 : j[k * nu + i % nu]; return c + new Vector3( MathF.Cos( v ) * MathF.Cos( u ) * sx, MathF.Cos( v ) * MathF.Sin( u ), MathF.Sin( v ) * sz ) * r * q; }
	for ( int k = 0; k < nv; k++ ) for ( int i = 0; i < nu; i++ ) { var p = k == 0 ? new[] { V( 0, 0 ), V( i, 1 ), V( i + 1, 1 ) } : k == nv - 1 ? new[] { V( i, k ), V( i + 1, k ), V( 0, nv ) } : new[] { V( i, k ), V( i + 1, k ), V( i + 1, k + 1 ), V( i, k + 1 ) }; E( "stone", ROCK, p.Aggregate( Vector3.Zero, ( a, q ) => a + q ) / p.Length - c, p, p.Select( q => new Vector2( q.x + q.z, q.y + q.z ) / 1.6f ).ToArray() ); } }
void FirePit( float x, float y, bool lit = true, float seats = 1.9f )
{
	var (fo, fa) = (FO, FA); Frame( x, y, Ground( x, y ) + .04f, R( 0, 90 ) ); for ( int i = 0; i < 11; i++ ) { float a = i * 6.28318f / 11; Boulder( new( MathF.Cos( a ) * .56f, MathF.Sin( a ) * .56f, .06f ), R( .13f, .17f ) ); } var ring = Enumerable.Range( 0, 14 ).Select( i => new Vector3( MathF.Cos( i * .4488f ) * .5f, MathF.Sin( i * .4488f ) * .5f, .05f ) ).ToArray(); E( "ember", ASH, Vector3.Up, ring, ring.Select( v => new Vector2( v.x, v.y ) / 2 ).ToArray() );
	for ( int i = 0; i < 5; i++ ) { float a = i * 1.257f; Log( i % 2 == 0 ? "ember" : "bark", new( MathF.Cos( a ) * .38f, MathF.Sin( a ) * .38f, .1f ), new( MathF.Cos( a ) * .03f, MathF.Sin( a ) * .03f, .4f ), .04f, 7 ); } if ( lit ) Lamp( W( new( 0, 0, .55f ) ), 6, new Color( 1f, .48f, .18f ) * 1.4f, part );
	if ( seats > 0 ) for ( int i = 0; i < 3; i++ ) { float a = i * 2.094f + .5f; var c = new Vector3( MathF.Cos( a ), MathF.Sin( a ), 0 ) * seats; var t = new Vector3( -MathF.Sin( a ), MathF.Cos( a ), 0 ) * .85f; float g = Gl( c.x, c.y ); Log( "bark", c - t + Vector3.Up * (g + .17f), c + t + Vector3.Up * (g + .17f), .21f, 12, WD, .94f, true, "linen" ); } (FO, FA) = (fo, fa);
}
// ---- parametric house: ridge along local x, front = +y. Openings per wall (front back right left): from, to, sill, head, kind (w window, d door, g fixed glass, o open)
void House( float hx, float hy, float eave, float tn, string ext, string wall, string roofKind, (float a, float b, float z0, float z1, char t)[][] op, string leaf, Color dt, float over = .45f, string inner = "pine", float roofFrom = 0, float roofTo = 0 )
{
	float zr = eave + .2f + hy * tn; float Und( float y ) => zr - MathF.Abs( y ) * tn; bool log = wall == "log", stone = wall == "stone"; int nc = (int)MathF.Round( eave / CRS );
	FA += 90; GableRoof( 0, hy + over, zr, tn, roofFrom == 0 ? -hx - .5f : roofFrom, roofTo == 0 ? hx + .5f : roofTo, roofKind, .7f, .07f, .13f ); FA -= 90;
	var w = new[] { (o: new Vector2( hx, hy ), d: new Vector2( -1, 0 ), len: hx * 2), (new( -hx, -hy ), new( 1, 0 ), hx * 2), (new( hx, -hy ), new( 0, 1 ), hy * 2), (new( -hx, hy ), new( 0, -1 ), hy * 2) };
	for ( int i = 0; i < 4; i++ )
	{
		var (o, d, len) = w[i]; bool gable = i > 1; Func<float, float> top = gable ? s => Und( s - hy ) - .02f : s => Und( hy ) - .02f; float off = log && gable ? .135f : 0; var open = op[i];
		if ( log ) for ( int q = 0; q < open.Length; q++ ) { var e = open[q]; e.z0 = e.t is 'd' or 'o' && e.z0 == 0 ? 0 : MathF.Round( (e.z0 - off) / CRS ) * CRS + off; e.z1 = MathF.Round( (e.z1 - off) / CRS ) * CRS + off; open[q] = e; }
		var holes = open.Select( e => (e.a, e.b, e.z0, e.z1) ).ToArray(); float depth = log ? .37f : stone ? .56f : .19f;
		if ( log )
		{
			LogWall( o, d, len, off, nc, open.Select( e => (e.a, e.b, (int)MathF.Round( (e.z0 - (e.z0 == 0 ? 0 : off)) / CRS ), (int)MathF.Round( (e.z1 - off) / CRS )) ).ToArray() ); if ( gable ) { Beam( "trim", WD, V2( o, d, 0, 0, .06f ), V2( o, d, len, 0, .06f ), .24f, .15f ); LogWall( o, d, len, off + nc * CRS, (int)((zr - eave) / CRS) + 1, open.Select( e => (e.a, e.b, (int)MathF.Round( (e.z0 - off) / CRS ) - nc, (int)MathF.Round( (e.z1 - off) / CRS ) - nc) ).ToArray(), 0, 0, k => MathF.Max( .01f, hy - (zr - .16f - (off + (nc + k + 1) * CRS)) / tn ) ); }
			Boards( "pine", PINE, o, d, len, gable ? eave - .1f : 0, top, holes, .05f );
		}
		else if ( stone ) { Boards( "mortar", CONC, o, d, len, -.1f, top, holes, .34f, .55f, false, inner ); var n = V2( default, d, 0, -1, 0 ); Rubble( V2( o, d, -.17f, -.17f, -.1f ), V2( default, d, 1, 0, 0 ), n, len + .34f, top( hy ) + .1f, 1.1f, ( x, z ) => { float s = x - .17f; return z - .1f > top( Math.Clamp( s, 0, len ) ) - .08f || open.Any( e => s > e.a - .12f && s < e.b + .12f && z - .1f > e.z0 - .1f && z - .1f < e.z1 + .12f ); } ); }
		else Boards( ext, WD, o, d, len, -.1f, top, holes, .13f, .2f, true, inner );
		foreach ( var e in open )
		{
			Casing( "trim", o, d, e.a, e.b, e.z0, e.z1, depth, e.z0 > .1f ); if ( e.t == 'w' ) Window( o, d, e.a, e.b, e.z0, e.z1 ); if ( e.t == 'd' ) Door( o, d, (e.a + e.b) / 2, e.z0, 100, leaf, dt, .86f, true );
			if ( e.t == 'g' ) { foreach ( int q in new[] { -1, 1 } ) Flat( "glass", GLASS, V2( default, d, 0, q, 0 ), 2, V2( o, d, e.a, q * .004f, e.z0 ), V2( o, d, e.b, q * .004f, e.z0 ), V2( o, d, e.b, q * .004f, e.z1 ), V2( o, d, e.a, q * .004f, e.z1 ) ); int n = Math.Max( 1, (int)MathF.Round( (e.b - e.a) / .9f ) ); var up = V2( default, d, 0, 1, 0 ); for ( int q = 1; q < n; q++ ) { float s = e.a + (e.b - e.a) * q / n; Beam( "trim", WD, V2( o, d, s, 0, e.z0 ), V2( o, d, s, 0, e.z1 ), .055f, .09f, up, false ); } if ( e.z1 - e.z0 > 1.4f ) Beam( "trim", WD, V2( o, d, e.a, 0, (e.z0 + e.z1) / 2 + .25f ), V2( o, d, e.b, 0, (e.z0 + e.z1) / 2 + .25f ), .08f, .05f, null, false ); }
		}
	}
	if ( !log && !stone ) foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { Beam( "trim", WD, new( a * (hx + .08f), b * hy, -.1f ), new( a * (hx + .08f), b * hy, Und( hy ) ), .03f, .16f, new Vector3( 0, 1, 0 ) ); Beam( "trim", WD, new( a * hx, b * (hy + .08f), -.1f ), new( a * hx, b * (hy + .08f), Und( hy ) ), .16f, .03f, new Vector3( 0, 1, 0 ) ); }
	int nt = Math.Max( 1, (int)(hx * 2 / 2.4f) ); for ( int i = 1; i < nt; i++ ) { float x = -hx + hx * 2 * i / nt; if ( log ) { Log( "log1", new( x, -hy, eave ), new( x, hy, eave ), .12f, 10 ); Log( "log0", new( x, 0, eave ), new( x, 0, Und( 0 ) - .2f ), .09f, 8 ); } else { Beam( "trim", WD, new( x, -hy, eave ), new( x, hy, eave ), .1f, .18f ); Beam( "trim", WD, new( x, 0, eave ), new( x, 0, Und( 0 ) - .12f ), .1f, .1f ); } } if ( roofFrom == 0 ) Beam( "trim", WD, new( -hx, 0, Und( 0 ) - .2f ), new( hx, 0, Und( 0 ) - .2f ), .08f, .2f );
}
void FloorBox( float hx, float hy, string m = null ) => BoxL( "floor", m ?? FLOORW, new( -hx, -hy, -.1f ), new( hx, hy, 0 ) );
// lean-to porch roof along the front, deck below
void Porch( float x0, float x1, float hy, float depth, float eaveTop, string rails, float ga, float gb, string kind = null )
{
	float py = hy + depth, pz = eaveTop - .42f; Vector3 Pr( float x, float t, float l ) => new( x, hy + .3f + t * depth, eaveTop - t * .42f + l ); int n = Math.Max( 2, (int)((x1 - x0) / 2.7f) ); Deck( x0 - .1f, x1 + .1f, hy + .07f, py + .22f, rails, 'n', ga, gb );
	for ( int i = 0; i <= n; i++ ) { float x = x0 + .1f + (x1 - x0 - .2f) * i / n; Log( "pole", new( x, py, -.1f ), new( x, py, pz - .1f ), .075f, 10 ); Beam( "trim", WD, new( x, py, 1.9f ), new( x + (i == n ? -.5f : .5f), py, pz - .1f ), .06f, .08f ); } Beam( "trim", WD, new( x0 - .3f, py, pz - .06f ), new( x1 + .3f, py, pz - .06f ), .1f, .16f ); for ( float x = x0; x <= x1 + .01f; x += .7f ) Beam( "trim", WD, new( x, hy, eaveTop - .01f ), Pr( x, 1.05f, -.02f ), .05f, .1f );
	float a = x0 - .45f, b = x1 + .45f, u = (b - a) / 3.25f; Vector3 A = Pr( a, -.14f, .06f ), B = Pr( b, -.14f, .06f ), C = Pr( b, 1.12f, .06f ), Q = Pr( a, 1.12f, .06f ); var uv = new Vector2[] { new( 0, 0 ), new( u, 0 ), new( u, .84f ), new( 0, .84f ) }; E( "roof", kind ?? CORR, Vector3.Up, new[] { A, B, C, Q }, uv ); var dn = new Vector3( 0, 0, .03f ); E( "ceil", CEIL, Vector3.Down, new[] { A - dn, B - dn, C - dn, Q - dn }, uv ); Beam( "trim", WD, Q - dn, C - dn, .03f, .12f ); Beam( "trim", WD, A - dn, Q - dn, .03f, .12f ); Beam( "trim", WD, B - dn, C - dn, .03f, .12f );
}
// wood stove, flue to height top
void Stove( float x, float y, float face, float top )
{
	var (fo, fa) = (FO, FA); var o = W( new( x, y, 0 ) ); Frame( o.x, o.y, o.z, FA + face ); Slab( new( -.62f, -.55f, 0 ), new( .55f, .55f, .07f ) ); BoxL( "iron", IRON, new( -.3f, -.28f, .24f ), new( .28f, .28f, .78f ), 5 ); BoxL( "iron", IRON, new( -.35f, -.32f, .78f ), new( .32f, .32f, .815f ), 5 ); BoxL( "iron", IRON, new( -.33f, -.19f, .34f ), new( -.3f, .19f, .66f ), 5 ); BoxL( "ember", ROCK2, new( -.335f, -.13f, .42f ), new( -.33f, .13f, .6f ), 3 );
	foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Beam( "iron", IRON, new( a * .24f, b * .22f, .07f ), new( a * .24f, b * .22f, .25f ), .05f, .05f ); Log( "iron", new( .1f, 0, .8f ), new( .1f, 0, top ), .075f, 12, IRON ); Log( "iron", new( .1f, 0, top ), new( .1f, 0, top + .12f ), .15f, 12, IRON, .3f ); (FO, FA) = (fo, fa);
}
// kitchen run along local x at the given corner, doors toward local +y after turning
void Counter( float x, float y, float yaw, float len, string paint, bool sink = true )
{
	var (fo, fa) = (FO, FA); var o = W( new( x, y, 0 ) ); Frame( o.x, o.y, o.z, FA + yaw ); BoxL( "trim", IRON, new( 0, 0, 0 ), new( len, .54f, .1f ) ); BoxL( "pine", PINE, new( 0, 0, .1f ), new( len, .58f, .86f ), 9 ); int n = Math.Max( 1, (int)MathF.Round( len / .55f ) ); float w = len / n;
	for ( int i = 0; i < n; i++ ) { Boards( paint, PINE, new( i * w + w - .01f, .59f ), new( -1, 0 ), w - .02f, .13f, s => .66f, new[] { (0f, 0f, 0f, 0f) }, .024f, .13f ); Beam( paint, WD, new( i * w + .01f, .59f, .76f ), new( i * w + w - .01f, .59f, .76f ), .024f, .15f ); Log( "iron", new( i * w + w / 2 - .07f, .63f, .76f ), new( i * w + w / 2 + .07f, .63f, .76f ), .008f, 5, IRON ); }
	float a = sink ? len * .4f : len + 1, b = a + .62f; if ( sink ) { BoxL( "trim", CEIL, new( -.02f, 0, .86f ), new( a, .62f, .905f ), 1.6f ); BoxL( "trim", CEIL, new( b, 0, .86f ), new( len + .02f, .62f, .905f ), 1.6f ); BoxL( "trim", CEIL, new( a, 0, .86f ), new( b, .1f, .905f ), 1.6f ); BoxL( "white", TILE, new( a, .1f, .66f ), new( b, .64f, .7f ), 40 ); BoxL( "white", TILE, new( a, .1f, .7f ), new( b, .13f, .9f ), 40 ); BoxL( "white", TILE, new( a, .6f, .7f ), new( b, .64f, .9f ), 40 ); BoxL( "white", TILE, new( a, .13f, .7f ), new( a + .03f, .6f, .9f ), 40 ); BoxL( "white", TILE, new( b - .03f, .13f, .7f ), new( b, .6f, .9f ), 40 ); Log( "iron", new( a + .31f, .05f, .9f ), new( a + .31f, .05f, 1.14f ), .013f, 8, GALV ); Log( "iron", new( a + .31f, .05f, 1.14f ), new( a + .31f, .27f, 1.12f ), .011f, 8, GALV ); } else BoxL( "trim", CEIL, new( -.02f, 0, .86f ), new( len + .02f, .62f, .905f ), 1.6f );
	(FO, FA) = (fo, fa);
}
// real map of the lake drawn from the terrain and road data, on a wall: o = lower left, u = right, n = outward
void MapPanel( Vector3 o, Vector3 u, Vector3 n, float w )
{
	const int NX = 46, NY = 34; float c = w / NX; int Cls( int i, int j ) { float x = 675 + (i + .5f) * 400f / NX, y = 585 + (j + .5f) * 300f / NY, g = Ground( x, y ); return g < LAKE ? 0 : g < 137 ? 1 : 2; } string[] bk = { "mapW", "mapG", "mapB" }; var up = Vector3.Up; void Q( string b, float x0, float y0, float x1, float y1, float t ) { var p = o + n * t; E( b, TILE, n, new[] { p + u * x0 + up * y0, p + u * x1 + up * y0, p + u * x1 + up * y1, p + u * x0 + up * y1 }, new Vector2[] { new( .3f, .3f ), new( .31f, .3f ), new( .31f, .31f ), new( .3f, .31f ) } ); }
	for ( int j = 0; j < NY; j++ ) for ( int i = 0; i < NX; ) { int k = Cls( i, j ), e = i; while ( e < NX && Cls( e, j ) == k ) e++; Q( bk[k], i * c, j * c, e * c, (j + 1) * c, .002f ); i = e; }
	using var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) );
	foreach ( var r in doc.RootElement.EnumerateArray() ) { string id = r.GetProperty( "id" ).GetString(); if ( id is not ("pass" or "lodge" or "t_shore") ) continue; int k = 0; foreach ( var v in r.GetProperty( "pts" ).EnumerateArray() ) { if ( k++ % (id == "t_shore" ? 3 : 1) != 0 ) continue; float X = (v[0].GetSingle() - 675) / 400 * w, Y = (v[1].GetSingle() - 585) / 300 * NY * c; if ( X < 0 || X > w || Y < 0 || Y > NY * c ) continue; float q = id == "t_shore" ? .004f : .006f; Q( id == "t_shore" ? "cream" : "mapR", X - q, Y - q, X + q, Y + q, .005f ); } }
	foreach ( var (a, b) in new[] { (Vector3.Zero, u * w), (up * NY * c, u * w + up * NY * c), (Vector3.Zero, up * NY * c), (u * w, u * w + up * NY * c) } ) Beam( "stained", WD, o + a + n * .012f, o + b + n * .012f, .03f, .03f, n );
}
void Name( float x, float y, float yaw, string text ) => Marker( x, y, yaw, text, false );

return 1;
