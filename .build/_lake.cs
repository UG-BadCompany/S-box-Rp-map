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

#line 1 "lake.cs"
// Corrow Lake Cabins: eight cabins, ranger station, jetties, beach, picnic place and a hidden tree house round the lake.
// Run from tools: python sb.py cs lib.cs lake.cs      Metres, X east, Y north. Lake level 124. Helpers are shared with highlands.cs.
const string WD = "wood_trim_weathered_blend_01", PINE = "wood_trim_03", CEIL = "woodenceilinga", FLOORW = "woodenflooringc", SLATE = "roof_tile_a", SEAM = "roof_metal_panels_copper_hs", CORR = "corrugated_roof_a",
	ROCK = "cliff_rock_c", ROCK2 = "floor_rock_a", CONC = "materials/sbox/wall/concrete_rough_a.vmat", GLASS = "materials/sbox/glass/glass_a.vmat", IRON = "metal_painted_black_a_hs", GALV = "metal_trim_galvanized", TILE = "floortilec",
	WTILE = "materials/sbox/wall/tile_a.vmat", GRAVEL = "floor_gravel_sand_a", DIRT = "floor_dirt_a", ASH = "floor_gravel_a", CLOTH = "plasterbark", RUG = "wallpaperpatternc", ASPH = "floor_asphalt_b", PAINTM = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( WD, PINE, CEIL, FLOORW, SLATE, SEAM, CORR, ROCK, ROCK2, CONC, GLASS, IRON, GALV, TILE, WTILE, GRAVEL, DIRT, ASH, CLOTH, RUG, ASPH, PAINTM );
const string SB = "models/sbox/";
await Models( "old_window lantern pendant_light sconce_wall_light wooden_door_01a wooden_door_01c wooden_door_01d wooden_door_01e wooden_door_frame_single_01a bed_frame_01 mattress wardrobe01 wooden_desk_01 cabinet_a3 cabinetb coffeetablea tablerounda old_cooker fridge fryingpan wooden_crate largesaucepan chopping_board_01 toaster wooden_crate_01 wooden_crate_02 bench_table_01 metalwheelybin02 woodaxe wheelbarrow water_drum_01 electricalmeter consumerunit lockershelf modern_shelving_wall_a1 storage_box_01 watering_can_01 ladder toolchest plywood_stack oak_tree_3 weed_tree_small chestfreezer modern_shelving_a6 storage_plastic_box_01 water_drum_01"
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
	["canvas"] = (new( .50f, .47f, .30f ), true, 50), ["quiltA"] = (new( .62f, .30f, .24f ), true, 60), ["quiltB"] = (new( .34f, .42f, .52f ), true, 60), ["linen"] = (new( .93f, .90f, .84f ), true, 60), ["tent2"] = (new( .66f, .33f, .16f ), true, 50), ["white2"] = (new( .82f, .80f, .74f ), true, 0), ["sand"] = (new( 1f, .90f, .70f ), true, 40), ["steel"] = (new( .30f, .31f, .33f ), true, 0), ["render"] = (new( .80f, .78f, .74f ), true, 0), ["tarp"] = (new( .20f, .38f, .55f ), true, 50), ["red2"] = (new( .56f, .20f, .15f ), true, 0), ["cream2"] = (new( .92f, .86f, .72f ), true, 0), ["mapW"] = (new( .25f, .42f, .58f ), false, 0), ["mapG"] = (new( .55f, .62f, .40f ), false, 0), ["mapB"] = (new( .66f, .56f, .42f ), false, 0), ["mapR"] = (new( .75f, .20f, .14f ), false, 0), ["red"] = (new( .68f, .16f, .11f ), true, 40), ["ember"] = (new( .35f, .33f, .32f ), true, 0), ["stained"] = (new( .43f, .30f, .23f ), true, 0) };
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
void Rubble( Vector3 o, Vector3 u, Vector3 n, float w, float h, float scale = 1, Func<float, float, bool> skip = null, float[] xc = null, float[] zc = null )
{
	var up = Vector3.Up; if ( skip is null ) Flat( "mortar", CONC, n, 3.2f, o, o + u * w, o + u * w + up * h, o + up * h );
	for ( float z = 0; z < h - .02f; )
	{
		float rh = MathF.Min( R( .17f, .36f ) * scale, h - z ); if ( h - z - rh < .1f ) rh = h - z; if ( zc != null ) foreach ( float q in zc ) if ( q > z + .01f && q < z + rh ) rh = q - z;
		for ( float x = 0; x < w - .02f; )
		{
			float rw = MathF.Min( rh * R( 1.0f, 2.3f ), w - x ); if ( w - x - rw < .12f ) rw = w - x; if ( xc != null ) foreach ( float q in xc ) if ( q > x + .01f && q < x + rw ) rw = q - x; float mx = x + rw / 2, mz = z + rh / 2;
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
			int nl = gable ? Math.Min( nc, (int)((zr - (hy + .38f) * tn - .1f - off) / CRS) ) : nc; LogWall( o, d, len, off, nl, open.Select( e => (e.a, e.b, (int)MathF.Round( (e.z0 - (e.z0 == 0 ? 0 : off)) / CRS ), (int)MathF.Round( (e.z1 - off) / CRS )) ).ToArray() ); if ( gable ) { Beam( "trim", WD, V2( o, d, 0, 0, .06f ), V2( o, d, len, 0, .06f ), .24f, .15f ); LogWall( o, d, len, off + nl * CRS, (int)((zr - nl * CRS) / CRS) + 1, open.Select( e => (e.a, e.b, (int)MathF.Round( (e.z0 - off) / CRS ) - nl, (int)MathF.Round( (e.z1 - off) / CRS ) - nl) ).ToArray(), 0, 0, k => MathF.Max( .01f, hy - (zr - .16f - (off + (nl + k + 1) * CRS)) / tn ) ); }
			Boards( "pine", PINE, o, d, len, gable ? eave - .1f : 0, top, holes, .05f );
		}
		else if ( stone ) { Boards( "mortar", CONC, o, d, len, -.1f, top, holes, .34f, .55f, false, inner ); var n = V2( default, d, 0, -1, 0 ); Rubble( V2( o, d, -.17f, -.17f, -.1f ), V2( default, d, 1, 0, 0 ), n, len + .34f, top( hy ) + .1f, 1.1f, ( x, z ) => { float s = x - .17f; return z - .1f > top( Math.Clamp( s, 0, len ) ) - .08f || open.Any( e => s > e.a - .06f && s < e.b + .06f && z - .1f > e.z0 - .06f && z - .1f < e.z1 + .06f ); }, open.SelectMany( e => new[] { e.a + .11f, e.b + .23f } ).ToArray(), open.SelectMany( e => new[] { e.z0 + .04f, e.z1 + .16f } ).ToArray() ); }
		else Boards( ext, WD, o, d, len, -.1f, top, holes, .13f, .2f, true, inner );
		foreach ( var e in open )
		{
			Casing( "trim", o, d, e.a, e.b, e.z0, e.z1, depth, e.z0 > .1f ); if ( e.t == 'w' ) Window( o, d, e.a, e.b, e.z0, e.z1 ); if ( e.t is 'd' or 'e' ) Door( o, d, (e.a + e.b) / 2, e.z0, e.t == 'e' ? -106 : 106, leaf, dt, .86f, e.t == 'd' );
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

// ============================================================ 1. Corrow Pass ranger station (furnished)
{
	Part( "Ranger Station" ); float hx = 5.2f, hy = 3.3f; Site( 721, 658.5f, 61, hx, hy ); Plinth( hx, hy ); FloorBox( hx, hy );
	House( hx, hy, 2.75f, .52f, "green", "board", SEAM, new[] {
		new[] { (4.6f, 5.81f, 0f, 2.42f, 'd'), (1.2f, 2.4f, .8f, 2.42f, 'w'), (7.9f, 9.1f, .8f, 2.42f, 'w') }, new[] { (1.0f, 2.2f, .8f, 2.42f, 'w'), (8.0f, 9.0f, 1.2f, 2.42f, 'w') }, new[] { (2.6f, 3.8f, .8f, 2.42f, 'w') }, new[] { (2.7f, 3.9f, .8f, 2.42f, 'w') } }, "wooden_door_01e", new( .62f, .55f, .36f ) );
	Porch( -hx, hx, hy, 2.0f, 2.94f, "new", -1.0f, 1.0f, SEAM ); StairDown( 0, hy + 2.22f, 0, 1, 1.7f );
	Beam( "stained", WD, new( -1.7f, hy + 2.1f, 2.72f ), new( 1.7f, hy + 2.1f, 2.72f ), .05f, .34f ); Text( "CORROW PASS RANGERS", W( new( 0, hy + 2.135f, 2.72f ) ), W( new( 0, 1, 0 ) ) - W( default ), .17f, new( .93f, .88f, .74f ), 700 );
	// public side: counter and wall map; behind: bunk room
	Boards( "pine", PINE, new( 2.0f, -hy + .07f ), new( 0, 1 ), hy * 2 - .14f, 0, s => 2.75f + .2f + (hy - MathF.Abs( s + .07f - hy )) * .52f - .03f, new[] { (3.9f, 5.11f, 0f, 2.42f) }, .1f ); Casing( "trim", new( 2.0f, -hy + .07f ), new( 0, 1 ), 3.9f, 5.11f, 0, 2.42f, .14f, false );
	Boards( "pine", PINE, new( -3.6f, -.55f ), new( 1, 0 ), 3.7f, 0, s => 1.0f, new[] { (0f, 0f, 0f, 0f) }, .5f ); BoxL( "trim", CEIL, new( -3.68f, -.86f, 1.0f ), new( .18f, -.24f, 1.05f ), 1.6f );
	MapPanel( new( -.55f, -hy + .085f, .95f ), new( -1, 0, 0 ), new( 0, 1, 0 ), 1.9f );
	P3( "wooden_desk_01", -4.35f, -1.9f, 0, 0, .9f ); P3( S( "home/wooden_chair", "wooden_chair" ), -3.75f, -1.9f, 0, 180 ); P3( S( "office/desk_lamp", "desk_lamp" ), -4.45f, -1.3f, .775f, -20 ); P3( "cabinetb", .0f, -2.95f, 0, 90 ); P3( "cabinet_a3", 1.2f, -2.95f, 0, 90 ); P3( "storage_box_01", 1.2f, -2.95f, .82f, 90 );
	P3( S( "home/bentwood_chair", "bentwood_chair" ), -4.75f, 1.1f, 0, 0 ); P3( S( "home/bentwood_chair", "bentwood_chair" ), -4.75f, 1.8f, 0, 3 ); P3( S( "industrial/fire_extinguisher", "fire_extinguisher" ), -1.4f, 3.05f, .4f, -90 ); P3( "lantern", -.4f, -.55f, 1.05f, 20, 1, null, false ); for ( int i = 0; i < 4; i++ ) P3( S( "street/book_01", "books_01" ), -3.3f + i * .06f, -.5f, 1.2f, 90, 1, null, false );
	SingleBed( 3.95f, -2.55f, 0, 180, "quiltB" ); P3( "wardrobe01", 2.42f, -1.2f, 0, 0, .8f ); P3( S( "home/wooden_table_03", "wooden_table_03" ), 4.7f, -1.55f, 0, 90 ); Stove( 4.45f, .4f, 0, 4.9f ); Counter( 3.2f, 3.2f, 180, 1.05f, "barn", false ); P3( "largesaucepan", 2.6f, 2.85f, .905f );
	Pendant( -1.7f, .6f, 2.66f, .15f, 7, 1.6f ); Pendant( 3.6f, 0, 2.66f, .15f, 5.5f, 1.3f ); Sconce( new( hx, hy ), new( -1, 0 ), 6.3f, -.09f, 2.25f, 5, 1 );
	Done( "Ranger station" );
	// yard: notice board with roof and map, flag, bin, woodpile
	{ var (fo, fa) = (FO, FA); var o = W( new( -4.6f, hy + 5.2f, 0 ) ); Frame( o.x, o.y, Ground( o.x, o.y ), fa + 25 ); foreach ( int q in new[] { -1, 1 } ) Beam( "trim", WD, new( q * 1.05f, 0, -.7f ), new( q * 1.05f, 0, 2.15f ), .12f, .12f ); for ( int i = 0; i < 7; i++ ) Beam( "stained", WD, new( -1.0f, 0, .82f + i * .18f ), new( 1.0f, 0, .82f + i * .18f ), .05f, .176f ); MapPanel( new( .85f, .03f, .8f ), new( -1, 0, 0 ), new( 0, 1, 0 ), 1.25f );
		foreach ( int q in new[] { -1, 1 } ) { Vector3 a = new( -1.35f, q * .42f, 2.05f ), b = new( 1.35f, q * .42f, 2.05f ), c = new( 1.35f, 0, 2.38f ), e = new( -1.35f, 0, 2.38f ); Grain( "trim", WD, new( 0, q, 1 ), a, b, c, e ); Grain( "trim", WD, new( 0, -q, -1 ), a - Vector3.Up * .03f, b - Vector3.Up * .03f, c - Vector3.Up * .03f, e - Vector3.Up * .03f ); } foreach ( int q in new[] { -1, 1 } ) Beam( "trim", WD, new( q * 1.05f, -.4f, 2.04f ), new( q * 1.05f, .4f, 2.04f ), .08f, .08f );
		foreach ( var (x, z, b) in new[] { (-.35f, 1.55f, "linen"), (-.62f, 1.5f, "cream"), (-.4f, 1.1f, "cream"), (-.68f, 1.05f, "linen") } ) Flat( b == "linen" ? "white" : b, TILE, new( 0, 1, 0 ), 60, new( x - .1f, .028f, z - .15f ), new( x + .1f, .028f, z - .15f ), new( x + .1f, .028f, z + .15f ), new( x - .1f, .028f, z + .15f ) ); Text( "LAKESHORE TRAILS", W( new( 0, .032f, 1.93f ) ), W( new( 0, 1, 0 ) ) - W( default ), .1f, new( .93f, .88f, .74f ) ); (FO, FA) = (fo, fa); }
	{ float g = Gl( 4.6f, hy + 5 ); Log( "white", new( 4.6f, hy + 5, g - .6f ), new( 4.6f, hy + 5, g + 7.6f ), .05f, 10, GALV, .7f ); Vector3 F( int i, float v ) => new( 4.65f + i * .19f, hy + 5 + .11f * MathF.Sin( i * .9f ) * (i / 9f), g + 7.35f - v - i * .025f ); for ( int i = 0; i < 9; i++ ) foreach ( int q in new[] { -1, 1 } ) { E( "green", TILE, new( 0, q, 0 ), new[] { F( i, 1.1f ), F( i + 1, 1.1f ), F( i + 1, .4f ), F( i, .4f ) }, new Vector2[] { new( .3f, .3f ), new( .31f, .3f ), new( .31f, .31f ), new( .3f, .31f ) } ); E( "cream", TILE, new( 0, q, 0 ), new[] { F( i, .4f ), F( i + 1, .4f ), F( i + 1, 0 ), F( i, 0 ) }, new Vector2[] { new( .3f, .3f ), new( .31f, .3f ), new( .31f, .31f ), new( .3f, .31f ) } ); } }
	{ float g = Gl( hx + 1.1f, -1 ); var (fo, fa) = (FO, FA); var o = W( new( hx + .75f, -2.4f, g ) ); Frame( o.x, o.y, Ground( o.x, o.y ), fa + 90 ); Woodpile( new( 0, -.45f, .0f ), 2.4f, 1.1f ); (FO, FA) = (fo, fa); }
	{ var o = W( new( 2.3f, hy + 3.4f, 0 ) ); P3( S( "park/park_bin", "park_bin" ), 2.6f, hy + 3.4f, Gl( 2.6f, hy + 3.4f ) ); } Done( "Ranger yard" );
	Trail( GRAVEL, new Vector2[] { new( 699.5f, 671 ), new( 704, 668.6f ), new( 709.5f, 666.3f ), new( 714.2f, 663.2f ) }, 5.6f, .07f ); Done( "Ranger drive" );
}

// ============================================================ 2. Miller place: old log cabin under repair (empty)
{
	Part( "Miller Place (under repair)" ); float hx = 3.7f, hy = 2.7f; Site( 772, 655, 75, hx, hy, .3f ); Plinth( hx, hy ); BoxL( "floor", CEIL, new( -hx, -hy, -.1f ), new( hx, hy, 0 ), 2.6f );
	House( hx, hy, 9 * CRS, .8f, "", "log", CORR, new[] { new[] { (3.1f, 4.31f, 0f, 9 * CRS, 'd'), (5.2f, 6.3f, .81f, 2.16f, 'w') }, new[] { (1.0f, 2.2f, .81f, 2.16f, 'o'), (4.8f, 6.0f, .81f, 2.16f, 'w') }, new[] { (2.1f, 3.3f, .81f, 2.16f, 'w') }, new (float, float, float, float, char)[0] }, "wooden_door_01c", new( .52f, .45f, .36f ), .5f, "pine", -hx - .5f, .4f );
	// the other half of the roof is new timber waiting for sheets, part under a tarpaulin
	{ float tn = .8f, half = hy + .5f, zr = 9 * CRS + .2f + hy * tn, cs = 1 / MathF.Sqrt( 1 + tn * tn ), sn = tn * cs, L = half / cs; foreach ( int q in new[] { -1, 1 } ) { var n = new Vector3( 0, q * sn, cs ); Vector3 P( float d, float x, float l ) => new Vector3( x, q * (half - d * cs), zr - half * tn + d * sn ) + n * l; for ( float x = -hx - .4f; x < -.45f; x += .62f ) Beam( "pine", PINE, P( 0, x, -.06f ), P( L, x, -.06f ), .06f, .13f, n ); for ( float d = .15f; d < L; d += .5f ) Beam( "pine", PINE, P( d, -hx - .5f, .02f ), P( d, -.38f, .02f ), .07f, .035f, n ); if ( q < 0 ) for ( int i = 0; i < 6; i++ ) for ( int k = 0; k < 6; k++ ) { Vector3 T( int a, int b ) => P( .35f + b * .5f, -hx - .2f + a * .5f, .06f + .035f * MathF.Sin( a * 2.1f + b * 1.3f ) ); E( "tarp", TILE, n, new[] { T( i, k ), T( i + 1, k ), T( i + 1, k + 1 ), T( i, k + 1 ) }, new Vector2[] { new( .3f, .3f ), new( .31f, .3f ), new( .31f, .31f ), new( .3f, .31f ) } ); } } Beam( "pine", PINE, new( -hx - .45f, 0, zr - .12f ), new( -.4f, 0, zr - .12f ), .05f, .24f ); }
	Deck( .1f - 1.6f, 1.6f, hy + .2f, hy + 1.7f ); StairDown( 0, hy + 1.7f, 0, 1, 1.4f );
	// scaffold on the back, materials, trestles
	for ( int i = 0; i < 4; i++ ) foreach ( float y in new[] { -hy - .55f, -hy - 1.55f } ) { float x = -hx + i * 2.4f; Log( "steel", new( x, y, Gl( x, y ) ), new( x, y, 4.1f ), .024f, 8, GALV ); BoxL( "steel", GALV, new( x - .08f, y - .08f, Gl( x, y ) - .05f ), new( x + .08f, y + .08f, Gl( x, y ) + .02f ) ); } foreach ( float z in new[] { 1.0f, 2.05f, 3.05f } ) foreach ( float y in new[] { -hy - .55f, -hy - 1.55f } ) Log( "steel", new( -hx - .2f, y, z ), new( -hx + 7.4f, y, z ), .024f, 8, GALV ); for ( int i = 0; i < 4; i++ ) foreach ( float z in new[] { 1.95f } ) Log( "steel", new( -hx + i * 2.4f, -hy - .4f, z ), new( -hx + i * 2.4f, -hy - 1.7f, z ), .024f, 8, GALV );
	for ( int i = 0; i < 4; i++ ) Beam( "pine", PINE, new( -hx - .3f, -hy - .72f - i * .23f, 2.0f ), new( hx + .2f, -hy - .72f - i * .23f, 2.0f ), .22f, .045f ); { float g = Gl( hx + .3f, -hy - 1.05f ); foreach ( int q in new[] { -1, 1 } ) Beam( "deck", WD, new( hx + 1.0f, -hy - 1.05f + q * .2f, Gl( hx + 1.0f, -hy - 1 ) ), new( hx + .1f, -hy - 1.05f + q * .2f, 2.9f ), .035f, .08f ); for ( int i = 1; i < 9; i++ ) { float u = i / 9.5f, gz = Gl( hx + 1.0f, -hy - 1 ); Log( "deck", new( hx + 1.0f - .9f * u, -hy - 1.25f, gz + (2.9f - gz) * u ), new( hx + 1.0f - .9f * u, -hy - .85f, gz + (2.9f - gz) * u ), .018f, 6 ); } }
	for ( int i = 0; i < 24; i++ ) { float x = 5.6f + (i % 6) * .17f, z = Gl( 6, .5f ) + .16f + i / 6 * .05f; Beam( "pine", PINE, new( x, -1.6f + R( -.08f, .08f ), z ), new( x, 1.6f + R( -.08f, .08f ), z ), .155f, .042f ); } foreach ( float y in new[] { -1.1f, 1.1f } ) Beam( "trim", WD, new( 5.4f, y, Gl( 6, y ) + .07f ), new( 6.7f, y, Gl( 6, y ) + .07f ), .1f, .12f );
	foreach ( float x in new[] { -5.2f, -6.6f } ) { float g = Gl( x, 1.6f ); Beam( "deck", WD, new( x, 1.1f, g + .72f ), new( x, 2.1f, g + .72f ), .09f, .06f ); foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Beam( "deck", WD, new( x + a * .22f, 1.6f + b * .42f, g ), new( x, 1.6f + b * .36f, g + .7f ), .05f, .04f ); } Beam( "pine", PINE, new( -7.2f, 1.55f, Gl( -6, 1.6f ) + .78f ), new( -4.4f, 1.65f, Gl( -6, 1.6f ) + .78f ), .24f, .045f );
	P3( "plywood_stack", 6.4f, 3.4f, Gl( 6.4f, 3.4f ), 12 ); P3( "wheelbarrow", 3.2f, 5.2f, Gl( 3.2f, 5.2f ), 140 ); P3( "water_drum_01", -4.6f, -1.2f, Gl( -4.6f, -1.2f ) ); P3( "toolchest", -2.9f, -2.1f, 0, 90 ); Pendant( 1.6f, 0, 9 * CRS - .1f, .15f, 6, 1.5f ); Lamp( W( new( -1.8f, 0, 1.9f ) ), 4.5f, warm * .8f, part );
	Trail( DIRT, new Vector2[] { new( 716.6f, 667.5f ), new( 724, 668.5f ), new( 735, 665.2f ), new( 748, 659.5f ), new( 760, 656.6f ), new( 766.2f, 656.6f ) }, 1.5f, .08f ); Done( "Miller place" );
}

// ============================================================ 3. The Ledge: architect's cabin cantilevered over the west shore (furnished). local +y looks down the lake
{
	Part( "The Ledge" ); float hx = 5.8f, hy = 2.9f; Site( 803.6f, 827.6f, -143, hx, hy, .12f ); float fy = hy + 2.3f; var (lo, _) = Under( -hx, hx, -hy, -.4f );
	StoneBox( new( -hx + .2f, -hy + .05f, lo - .5f ), new( hx - .2f, -.6f, -.3f ) ); BoxL( "render", CONC, new( -hx - .1f, -hy - .1f, -.3f ), new( hx + .1f, hy + .1f, -.02f ) ); BoxL( "floor", FLOORW, new( -hx, -hy, -.02f ), new( hx, hy, 0 ) ); DeckX( "deck", -hx - .1f, hx + .1f, hy + .11f, fy, -.01f, .12f );
	foreach ( float x in new[] { -5.2f, -1.75f, 1.75f, 5.2f } ) { Bar3( x, -hy, x, fy, -.42f ); foreach ( float y in new[] { hy - .3f, fy - .35f } ) { float g = Gl( x, y ); IBeamL( new( x, y, g - .4f ), new( x, y, -.5f ) ); BoxL( "mortar", CONC, new( x - .32f, y - .32f, g - .7f ), new( x + .32f, y + .32f, g + .14f ) ); } { float g = Gl( x, hy - .3f ); Log( "steel", new( x, hy - .3f, g + (-.6f - g) * .25f ), new( x, fy - .35f, -.6f ), .03f, 8, IRON ); } }
	void Bar3( float x, float y, float x2, float y2, float z ) => Beam( "steel", IRON, new( x, y, z ), new( x2, y2, z ), .14f, .24f ); void IBeamL( Vector3 a, Vector3 b ) { Beam( "steel", IRON, a, b, .16f, .016f, new Vector3( 0, 1, 0 ) ); foreach ( int q in new[] { -1, 1 } ) Beam( "steel", IRON, a + new Vector3( 0, q * .08f, 0 ), b + new Vector3( 0, q * .08f, 0 ), .16f, .016f, new Vector3( 0, 1, 0 ) ); }
	float Rz( float y ) => 2.62f + (y + hy) * .13f; var X1 = new Vector2( 1, 0 );
	// back wall, end walls (one concrete, one glass)
	var back = new[] { (6.6f, 7.81f, 0f, 2.42f), (1.0f, 2.4f, 1.5f, 2.2f), (9.2f, 10.6f, 1.5f, 2.2f) }; Boards( "stained", WD, new( -hx, -hy ), X1, hx * 2, -.3f, s => Rz( -hy ), back, .16f, .11f, false, "render" ); Casing( "steel", new( -hx, -hy ), X1, 6.6f, 7.81f, 0, 2.42f, .2f, false, .05f ); Door( new( -hx, -hy ), X1, 7.205f, 0, 100, "wooden_door_01d", new( .20f, .22f, .24f ), .86f, true, new( .2f, .2f, .2f ) );
	foreach ( var (a, b) in new[] { (1.0f, 2.4f), (9.2f, 10.6f) } ) { Casing( "steel", new( -hx, -hy ), X1, a, b, 1.5f, 2.2f, .22f, true, .04f ); GlassL( new( a - hx, -hy, 1.5f ), new( b - hx, -hy, 2.2f ), true ); }
	Prism( -hx - .1f, -hx + .12f, "render", CONC ); void Prism( float x0, float x1, string bk, string m ) { foreach ( var (x, n) in new[] { (x0, new Vector3( -1, 0, 0 )), (x1, new Vector3( 1, 0, 0 )) } ) E( bk, m, n, new[] { new Vector3( x, -hy, -.3f ), new( x, hy, -.3f ), new( x, hy, Rz( hy ) ), new( x, -hy, Rz( -hy ) ) }, new Vector2[] { new( 0, 0 ), new( hy * 2 / 3.2f, 0 ), new( hy * 2 / 3.2f, -Rz( hy ) / 3.2f ), new( 0, -Rz( -hy ) / 3.2f ) } ); Flat( bk, m, new( 0, 1, 0 ), 3.2f, new( x0, hy, -.3f ), new( x1, hy, -.3f ), new( x1, hy, Rz( hy ) ), new( x0, hy, Rz( hy ) ) ); }
	void GlassL( Vector3 a, Vector3 b, bool alongX ) { foreach ( int q in new[] { -1, 1 } ) { var o = alongX ? new Vector3( 0, q * .005f, 0 ) : new Vector3( q * .005f, 0, 0 ); Flat( "glass", GLASS, o, 2, a + o, (alongX ? new Vector3( b.x, a.y, a.z ) : new Vector3( a.x, b.y, a.z )) + o, b + o, (alongX ? new Vector3( a.x, a.y, b.z ) : new Vector3( a.x, a.y, b.z )) + o ); } }
	// lake wall: steel posts, sliding opening between x -.6 and 1.0
	var px = new[] { -5.68f, -3.9f, -2.2f, -.6f, 1.0f, 2.6f, 4.2f, 5.72f }; foreach ( float x in px ) Beam( "steel", IRON, new( x, hy, 0 ), new( x, hy, Rz( hy ) ), .07f, .12f, new Vector3( 0, 1, 0 ) ); foreach ( float z in new[] { .04f, 2.5f, Rz( hy ) - .06f } ) Beam( "steel", IRON, new( -hx, hy, z ), new( hx, hy, z ), .1f, .07f ); for ( int i = 0; i + 1 < px.Length; i++ ) { GlassL( new( px[i], hy, 2.53f ), new( px[i + 1], hy, Rz( hy ) - .1f ), true ); if ( i != 3 ) GlassL( new( px[i], hy, .08f ), new( px[i + 1], hy, 2.46f ), true ); } GlassL( new( 1.0f, hy - .09f, .08f ), new( 2.6f, hy - .09f, 2.46f ), true ); foreach ( float x in new[] { 1.02f, 2.58f } ) Beam( "steel", IRON, new( x, hy - .09f, .05f ), new( x, hy - .09f, 2.47f ), .05f, .05f );
	// glazed end
	foreach ( float y in new[] { -1.0f, .95f } ) Beam( "steel", IRON, new( hx, y, 0 ), new( hx, y, Rz( y ) ), .07f, .1f ); Beam( "steel", IRON, new( hx, -hy, 2.5f ), new( hx, hy, 2.5f ), .1f, .07f ); foreach ( var (a, b) in new[] { (-hy + .1f, -1.0f), (-1.0f, .95f), (.95f, hy) } ) { GlassL( new( hx, a, .08f ), new( hx, b, 2.46f ), false ); foreach ( int q in new[] { -1, 1 } ) Flat( "glass", GLASS, new( q, 0, 0 ), 2, new( hx + q * .005f, a, 2.53f ), new( hx + q * .005f, b, 2.53f ), new( hx + q * .005f, b, Rz( b ) ), new( hx + q * .005f, a, Rz( a ) ) ); }
	// thin monopitch roof with deep lake overhang
	{ float a = -hy - .6f, b = fy - .1f, x0 = -hx - .55f, x1 = hx + .8f; Vector3 P( float x, float y, float l ) => new( x, y, Rz( y ) + l ); void Q( string bk, string m, Vector3 n, params Vector3[] v ) => E( bk, m, n, v, v.Select( w => new Vector2( w.x, -w.y - w.z ) / 3.25f ).ToArray() ); Q( "roof", ASH, Vector3.Up, P( x0 + .1f, a + .1f, .26f ), P( x1 - .1f, a + .1f, .26f ), P( x1 - .1f, b - .1f, .26f ), P( x0 + .1f, b - .1f, .26f ) ); Q( "ceil", CEIL, Vector3.Down, P( x0, a, 0 ), P( x1, a, 0 ), P( x1, b, 0 ), P( x0, b, 0 ) );
		foreach ( var (u, v) in new[] { (P( x0, a, .14f ), P( x1, a, .14f )), (P( x0, b, .14f ), P( x1, b, .14f )), (P( x0, a, .14f ), P( x0, b, .14f )), (P( x1, a, .14f ), P( x1, b, .14f )) } ) Beam( "steel", IRON, u, v, .1f, .32f ); for ( float x = -5.2f; x < 6; x += 1.73f ) Beam( "trim", WD, P( x, -hy, -.09f ), P( x, b - .1f, -.09f ), .08f, .18f ); }
	// glass balustrade
	foreach ( var (a, b) in new[] { (new Vector3( -hx, fy - .08f, 0 ), new Vector3( hx, fy - .08f, 0 )), (new Vector3( hx, hy + .2f, 0 ), new Vector3( hx, fy - .08f, 0 )), (new Vector3( -hx, hy + .2f, 0 ), new Vector3( -hx, fy - .08f, 0 )) } ) { int n = Math.Max( 1, (int)MathF.Round( (b - a).Length / 1.45f ) ); bool ax = MathF.Abs( b.x - a.x ) > 1; for ( int i = 0; i <= n; i++ ) { var q = Vector3.Lerp( a, b, i / (float)n ); Beam( "steel", IRON, q - Vector3.Up * .1f, q + Vector3.Up * 1.05f, .045f, .045f ); if ( i < n ) { var e = Vector3.Lerp( a, b, (i + 1f) / n ); GlassL( q + Vector3.Up * .08f, e + Vector3.Up * 1.0f, ax ); } } Beam( "deck", WD, a + Vector3.Up * 1.07f, b + Vector3.Up * 1.07f, .09f, .045f ); }
	// entrance bridge: stone steps from the drive
	Slab( new( .5f, -hy - 1.7f, Gl( 1.4f, -hy - 1 ) - .4f ), new( 2.3f, -hy - .1f, -.03f ) ); StairDown( 1.4f, -hy - 1.7f, 0, -1, 1.6f );
	// interior: sleeping end screened off, bathroom core, living end
	Boards( "stained", WD, new( -2.3f, -hy + .1f ), new( 0, 1 ), 4.1f, 0, s => Rz( s - hy ) - .02f, new[] { (2.75f, 3.96f, 0f, 2.42f) }, .1f, .11f ); Boards( "render", PINE, new( -hx + .15f, -.55f ), X1, 1.9f, 0, s => Rz( -.55f ) - .02f, new[] { (0f, 0f, 0f, 0f) }, .1f, .6f );
	P3( S( "bathroom/toilet_a", "toilet_a" ), -5.15f, -2.2f, 0, 0 ); P3( S( "bathroom/sink", "sink_01" ), -4.3f, -.6f - .02f, 0, -90 ); DoubleBed( -4.3f, 1.2f, 0, 0, "quiltB" ); P3( "cabinet_a3", -3.3f, -2.55f, 0, 90 );
	Counter( 2.85f, -hy + .1f, 0, 2.7f, "steel" ); P3( "toaster", 5.0f, -hy + .4f, .905f, 90, .62f ); BoxL( "stained", WD, new( 2.7f, -1.05f, .1f ), new( 4.7f, -.45f, .88f ), 7 ); BoxL( "render", CONC, new( 2.6f, -1.15f, .88f ), new( 4.8f, -.35f, .94f ) ); BoxL( "steel", IRON, new( 2.75f, -1.0f, 0 ), new( 4.65f, -.5f, .1f ) );
	P3( S( "home/upholstered_sofa", "upholstered_sofa" ), .2f, .35f, 0, 0 ); BoxL( "loose", RUG, new( .3f, -.7f, .002f ), new( 2.7f, 1.5f, .012f ), 1.6f ); P3( S( "home/wooden_table_03", "wooden_table_03" ), 1.45f, .35f, .012f, 0 ); P3( S( "home/upholstered_armchair", "upholstered_armchair" ), 2.6f, .6f, 0, 170 ); P3( S( "home/wooden_table_01", "wooden_table_01" ), 4.6f, 1.45f, 0 ); foreach ( var (x, y, a) in new[] { (3.95f, 1.45f, 0f), (5.2f, 1.45f, 180f), (4.6f, 2.1f, -90f) } ) P3( S( "home/bentwood_chair", "bentwood_chair" ), x, y, 0, a ); Stove( -1.7f, .9f, 180, 3.9f );
	P3( S( "park/timber_park_bench", "timber_park_bench" ), -3.6f, hy + .55f, 0, 90 ); foreach ( var (x, y, r) in new[] { (1.4f, 0f, 6.5f), (4.0f, -.8f, 5.5f), (-4.0f, .6f, 5f) } ) Pendant( x, y, Rz( y ) - .02f, .35f, r, 1.4f ); Sconce( new( -hx, -hy ), X1, 8.15f, -.1f, 2.2f, 5, 1 );
	Done( "Ledge" ); Trail( GRAVEL, new Vector2[] { new( 795.3f, 841.4f ), new( 796.6f, 838.2f ), new( 798.2f, 834.8f ), new( 799.2f, 833.2f ) }, 3.6f, .08f ); Done( "Ledge drive" );
}

// fireplace and outside stack on the wall at local +x = wx after turning by yaw
void Chimney( float wx, float cy, float ztop, float yaw )
{
	FA += yaw; float g = MathF.Min( Gl( wx + 1, cy - 1 ), Gl( wx + 1, cy + 1 ) ) - .5f, x0 = wx - .75f, xi = wx - .19f, x1 = wx + 1.05f; StoneBox( new( wx + .1f, cy - .9f, g ), new( x1, cy + .9f, 2.4f ) ); Slab( new( wx + .1f, cy - .95f, 2.38f ), new( x1 + .05f, cy + .95f, 2.48f ) ); StoneBox( new( wx + .1f, cy - .56f, 2.42f ), new( x1 - .15f, cy + .56f, ztop ) ); Slab( new( wx, cy - .68f, ztop ), new( x1 - .04f, cy + .68f, ztop + .13f ) ); Log( "stone", new( wx + .5f, cy, ztop + .12f ), new( wx + .5f, cy, ztop + .55f ), .15f, 12, CONC, .85f );
	foreach ( int q in new[] { -1, 1 } ) StoneBox( new( x0, q < 0 ? cy - .9f : cy + .46f, 0 ), new( xi, q < 0 ? cy - .46f : cy + .9f, .92f ), "nsw" ); StoneBox( new( x0, cy - .9f, .92f ), new( xi, cy + .9f, 2.5f ), "nsw" ); Slab( new( x0 - .02f, cy - .92f, 2.5f ), new( xi, cy + .92f, 2.56f ) ); Flat( "stone", ROCK2, Vector3.Down, 1.7f, new( x0, cy - .46f, .92f ), new( xi, cy - .46f, .92f ), new( xi, cy + .46f, .92f ), new( x0, cy + .46f, .92f ) ); Flat( "ember", ROCK2, new( -1, 0, 0 ), 1.7f, new( xi - .01f, cy - .46f, 0 ), new( xi - .01f, cy + .46f, 0 ), new( xi - .01f, cy + .46f, .92f ), new( xi - .01f, cy - .46f, .92f ) );
	Beam( "trim", WD, new( x0 - .09f, cy - 1.05f, 1.2f ), new( x0 - .09f, cy + 1.05f, 1.2f ), .27f, .13f ); Slab( new( x0 - .45f, cy - 1.0f, 0 ), new( xi, cy + 1.0f, .06f ) ); for ( int i = 0; i < 4; i++ ) Log( i < 2 ? "ember" : "bark", new( xi - .38f + (i % 2) * .14f, cy - .28f, .14f + i / 2 * .1f ), new( xi - .36f + (i % 2) * .12f, cy + .28f, .14f + i / 2 * .1f ), .05f, 8 ); Lamp( W( new( x0 + .05f, cy, .5f ) ), 3, new Color( 1f, .45f, .16f ) * 1.4f, part ); FA -= yaw;
}
// first point along a direction where the bank falls below a level
Vector2 Shore( float x, float y, float dx, float dy, float level ) { for ( float t = 0; t < 60; t += .1f ) if ( Ground( x + dx * t, y + dy * t ) < level ) return new( x + dx * t, y + dy * t ); return new( x, y ); }

// ============================================================ 4. Birchwater: family log cabin on the north shore (furnished). local +y = lake (south)
{
	Part( "Birchwater Cabin" ); float hx = 5.4f, hy = 3.7f, eave = 11 * CRS; Site( 864, 847.5f, 180, hx, hy ); Plinth( hx, hy ); FloorBox( hx, hy ); float Und( float y ) => eave + .2f + (hy - MathF.Abs( y )) * .75f;
	House( hx, hy, eave, .75f, "", "log", SLATE, new[] { new[] { (4.4f, 5.61f, 0f, 9 * CRS, 'd'), (1.0f, 2.2f, .81f, 2.43f, 'w'), (6.4f, 7.6f, .81f, 2.43f, 'w'), (8.6f, 9.8f, .81f, 2.43f, 'w') }, new[] { (4.0f, 5.21f, 0f, 9 * CRS, 'd'), (1.4f, 2.6f, .81f, 2.43f, 'w'), (8.0f, 9.2f, .81f, 2.43f, 'w') }, new[] { (1.2f, 2.4f, .81f, 2.43f, 'w'), (5.0f, 6.2f, .81f, 2.43f, 'w') }, new[] { (.9f, 1.9f, .81f, 2.43f, 'w'), (5.5f, 6.5f, .81f, 2.43f, 'w') } }, "wooden_door_01e", new( .20f, .29f, .42f ), .7f );
	Porch( -hx, hx, hy, 2.5f, eave + .02f, "new", -.1f, 1.5f, SLATE ); StairDown( .7f, hy + 2.72f, 0, 1, 1.6f ); Deck( -1.9f, .5f, -hy - 1.6f, -hy - .2f ); StairDown( -.8f, -hy - 1.6f, 0, -1, 1.5f ); Chimney( hx, 0, eave + 4.0f, 180 );
	Boards( "pine", PINE, new( 1.75f, -hy + .15f ), new( 0, 1 ), hy * 2 - .3f, 0, s => Und( s + .15f - hy ) - .04f, new[] { (1.9f, 3.11f, 0f, 2.42f), (4.0f, 5.21f, 0f, 2.42f) }, .1f ); foreach ( var (a, b) in new[] { (1.9f, 3.11f), (4.0f, 5.21f) } ) Casing( "trim", new( 1.75f, -hy + .15f ), new( 0, 1 ), a, b, 0, 2.42f, .14f, false ); Boards( "pine", PINE, new( 1.8f, 0 ), new( 1, 0 ), hx - 1.95f, 0, s => Und( 0 ) - .25f, new[] { (0f, 0f, 0f, 0f) }, .1f );
	DoubleBed( 4.0f, 2.4f, 0, 180, "quiltA" ); P3( "wardrobe01", 2.4f, 3.3f, 0, -90, .8f ); P3( "cabinet_a3", 3.0f, .3f, 0, 90, .9f ); SingleBed( 4.1f, -.75f, 0, 180, "quiltB" ); SingleBed( 4.1f, -3.0f, 0, 180, "quiltA" ); P3( S( "home/wooden_table_03", "wooden_table_03" ), 4.75f, -1.9f, 0, 90 );
	Counter( -4.7f, -hy + .16f, 0, 2.6f, "green" ); P3( "old_cooker", -1.8f, -3.12f, 0, 90, .95f ); P3( "fridge", 1.3f, -3.05f, 0, 90, .9f ); P3( "largesaucepan", -1.95f, -3.15f, 1.0f ); P3( S( "home/wooden_table_02", "wooden_table_02" ), -1.3f, .6f, 0, 0 ); foreach ( var (x, y, a) in new[] { (-1.95f, .2f, 0f), (-1.95f, 1.0f, 3f), (-.65f, .2f, 180f), (-.65f, 1.05f, 176f) } ) P3( S( "home/wooden_chair", "wooden_chair" ), x, y, 0, a );
	BoxL( "loose", RUG, new( -4.1f, -1.2f, .002f ), new( -2.3f, 1.2f, .012f ), 1.6f ); P3( S( "home/upholstered_sofa", "upholstered_sofa" ), -3.2f, 2.35f, 0, -90 ); P3( S( "home/upholstered_armchair", "upholstered_armchair" ), -2.7f, -1.2f, 0, 150 ); P3( S( "home/picture_frame_02", "picture_frame_02" ), 1.68f, .3f - .5f, 1.6f, 180, 1.3f, null, false );
	Pendant( -1.3f, .6f, eave + .4f, .9f, 6.5f, 1.5f ); Pendant( -3.2f, -1.6f, eave + .4f, .7f, 5.5f, 1.2f ); Pendant( 3.4f, 1.8f, eave, .25f, 4.5f, 1.1f ); Pendant( 3.4f, -1.8f, eave, .25f, 4.5f, 1.1f ); Sconce( new( hx, hy ), new( -1, 0 ), 5.9f, -.17f, 2.25f, 5, 1 ); P3( S( "park/timber_park_bench", "timber_park_bench" ), -3.4f, hy + .6f, 0, 90 ); Done( "Birchwater" );
	{ var (fo, fa) = (FO, FA); var o = W( new( hx + .75f, -2.6f, 0 ) ); Frame( o.x, o.y, Ground( o.x, o.y ), fa + 90 ); Woodpile( new( 0, -.3f, .0f ), 2.6f, 1.2f ); }
	Trail( GRAVEL, new Vector2[] { new( 866.5f, 869.6f ), new( 866.3f, 864 ), new( 865.5f, 858 ), new( 865, 853.8f ) }, 3.2f, .07f ); var sh = Shore( 868, 838, 0, -1, 124.7f ); BankSteps( 866.6f, 839.6f, sh.x, sh.y + .3f, 1.5f ); Trail( DIRT, new Vector2[] { new( 863.4f, 840.6f ), new( 865, 840.4f ), new( 866.7f, 839.7f ) }, 1.4f, .06f ); Jetty( sh.x, sh.y, 180, 10, 1.7f, 4.6f );
	Frame( sh.x - 1.75f, sh.y - 7.5f, LAKE - .13f, -86 ); RowBoat( "barn" ); Frame( sh.x, sh.y, DECKZ, 180 ); P3( S( "park/timber_park_bench", "timber_park_bench" ), 1.2f, 12.3f, 0, 90 ); Done( "Birchwater jetty" );
}

// ============================================================ 5. Stonefly Lodge: stone fishing lodge (furnished). local +y = lake
{
	Part( "Stonefly Lodge" ); float hx = 4.8f, hy = 3.1f, eave = 2.7f; Site( 912, 848, 180, hx, hy ); Plinth( hx + .1f, hy + .1f ); FloorBox( hx, hy, CEIL ); float Und( float y ) => eave + .2f + (hy - MathF.Abs( y )) * .85f;
	House( hx, hy, eave, .85f, "", "stone", SLATE, new[] { new[] { (4.2f, 5.41f, 0f, 2.42f, 'e'), (1.2f, 2.4f, .8f, 2.42f, 'w'), (7.2f, 8.4f, .8f, 2.42f, 'w') }, new[] { (6.4f, 7.61f, 0f, 2.42f, 'd'), (2.6f, 3.8f, .8f, 2.42f, 'w') }, new (float, float, float, float, char)[0], new[] { (2.5f, 3.7f, .8f, 2.42f, 'w') } }, "wooden_door_01e", new( .36f, .16f, .10f ), .55f );
	Chimney( hx, 0, eave + 3.7f, 0 ); Deck( -hx, hx, hy + .3f, hy + 2.7f, "new", 'n', -.8f, .8f ); StairDown( 0, hy + 2.7f, 0, 1, 1.6f ); Deck( 1.2f, 3.2f, -hy - 1.6f, -hy - .3f ); StairDown( 2.2f, -hy - 1.6f, 0, -1, 1.5f );
	SingleBed( -3.45f, -2.35f, 0, 0, "quiltA" ); SingleBed( -3.45f, 2.3f, 0, 0, "quiltB" ); P3( "cabinetb", -4.4f, -1.2f, 0, 0, .9f ); P3( S( "home/wooden_table_02", "wooden_table_02" ), .1f, .3f, 0, 90 ); foreach ( var (x, y, a) in new[] { (-.4f, -.35f, 90f), (.5f, -.35f, 88f), (-.4f, 1.0f, -90f), (.6f, 1.0f, -94f) } ) P3( S( "home/wooden_chair", "wooden_chair" ), x, y, 0, a ); P3( S( "home/upholstered_armchair", "upholstered_armchair" ), 3.35f, 1.6f, 0, -40 ); P3( S( "home/upholstered_armchair", "upholstered_armchair" ), 3.35f, -1.4f, 0, 40 ); Counter( -.9f, -hy + .18f, 0, 2.1f, "barn" ); P3( "fryingpan", .8f, -2.75f, .905f, 40 ); P3( "lantern", .1f, .3f, .93f, 0, 1, null, false );
	Beam( "trim", WD, new( -4.6f, -.55f, 1.95f ), new( -4.6f, .55f, 1.95f ), .06f, .1f ); for ( int i = 0; i < 6; i++ ) { float y = -.45f + i * .18f; Log( i % 2 == 0 ? "stained" : "pole", new( -4.45f, y, .05f ), new( -4.6f, y * .95f, 2.35f ), .012f, 6, WD, .35f ); Log( "iron", new( -4.44f, y + .03f, .42f ), new( -4.44f, y + .07f, .42f ), .04f, 8, IRON ); }
	Pendant( .1f, .3f, eave + .5f, .95f, 6.5f, 1.5f ); Pendant( -3.3f, 0, eave + .3f, .6f, 5, 1.1f ); Sconce( new( hx, hy ), new( -1, 0 ), 3.7f, -.27f, 2.25f, 5, 1 ); Sconce( new( -hx, -hy ), new( 1, 0 ), 8.0f, -.27f, 2.25f, 5, 1 );
	// cleaning bench on the deck
	Beam( "deck", WD, new( -4.4f, hy + 2.3f, .9f ), new( -2.6f, hy + 2.3f, .9f ), .5f, .05f ); foreach ( float x in new[] { -4.3f, -2.7f } ) foreach ( float y in new[] { 2.1f, 2.5f } ) Beam( "deck", WD, new( x, hy + y, 0 ), new( x, hy + y, .88f ), .07f, .07f ); P3( S( "park/timber_park_bench", "timber_park_bench" ), 3.0f, hy + .75f, 0, 90 ); Text( "STONEFLY", W( new( 0, hy + .33f, 2.68f ) ), W( new( 0, 1, 0 ) ) - W( default ), .16f, new( .93f, .88f, .74f ) ); Done( "Stonefly" );
	Trail( GRAVEL, new Vector2[] { new( 910.4f, 872 ), new( 910.2f, 865 ), new( 910, 859 ), new( 909.8f, 855.6f ) }, 3.0f, .07f ); var sh = Shore( 912, 836, 0, -1, 124.7f ); BankSteps( 912, 838.4f, sh.x, sh.y + .3f, 1.5f ); Jetty( sh.x, sh.y, 180, 13, 1.7f, 0 ); Done( "Stonefly jetty" );
}

// ============================================================ 6. Loon Cabin: A-frame on stilts over the shallows (empty). local +y = lake, y 0 = landward gable
{
	Part( "Loon Cabin (empty)" ); Frame( 981.2f, 794.5f, 127.1f, 143 ); float hw = 3.1f, len = 7.4f, zr = 5.9f, tan = 1.7f; var X1 = new Vector2( 1, 0 ); float Und( float x ) => zr - MathF.Abs( x ) * tan;
	FloorA(); void FloorA() { BoxL( "floor", FLOORW, new( -hw - .1f, 0, -.1f ), new( hw + .1f, len, 0 ) ); foreach ( float x in new[] { -hw, 0, hw } ) Beam( "stained", WD, new( x, -.1f, -.24f ), new( x, len + 2, -.24f ), .16f, .26f ); foreach ( float y in new[] { .1f, 2.5f, 4.95f, 7.35f, 9.25f } ) { Beam( "stained", WD, new( -hw - .1f, y, -.48f ), new( hw + .1f, y, -.48f ), .16f, .22f ); foreach ( float x in new[] { -hw + .1f, 0, hw - .1f } ) Pile( x, y, -.55f, .14f ); float g = Gl( 0, y ); if ( g < -2.2f ) foreach ( int q in new[] { -1, 1 } ) Beam( "stained", WD, new( -q * (hw - .1f), y + .16f, -.7f ), new( 0, y + .16f, MathF.Max( g + .4f, -3.0f ) ), .07f, .16f ); } }
	GableRoof( 0, 3.75f, zr, tan, -.7f, len + 1.6f, SEAM, .92f, .08f, .16f ); foreach ( int q in new[] { -1, 1 } ) Beam( "trim", WD, new( q * (hw + .03f), -.5f, -.0f ), new( q * (hw + .03f), len + 1.5f, .0f ), .16f, .22f );
	var rear = new[] { (hw - .605f, hw + .605f, 0f, 2.42f), (hw - .5f, hw + .5f, 3.3f, 4.3f) }; Boards( "canvas", WD, new( -hw, .06f ), X1, hw * 2, -.1f, s => Und( s - hw ) - .02f, rear, .12f, .17f, true, "pine" ); Casing( "trim", new( -hw, .06f ), X1, hw - .605f, hw + .605f, 0, 2.42f, .17f, false ); Casing( "trim", new( -hw, .06f ), X1, hw - .5f, hw + .5f, 3.3f, 4.3f, .17f, true ); Window( new( -hw, .06f ), X1, hw - .5f, hw + .5f, 3.3f, 4.3f ); Door( new( -hw, .06f ), X1, hw, 0, -100, "wooden_door_01e", new( .70f, .50f, .18f ) );
	// lake gable: glass from floor to apex round a pair of posts
	float fy = len - .06f; var mul = new[] { -2.7f, -1.65f, -.62f, .62f, 1.65f, 2.7f }; foreach ( float x in mul ) Beam( "trim", WD, new( x, fy, 0 ), new( x, fy, Und( x ) - .12f ), .1f, .14f, new Vector3( 0, 1, 0 ) ); Beam( "trim", WD, new( -1.95f, fy, 2.47f ), new( 1.95f, fy, 2.47f ), .13f, .12f ); Beam( "trim", WD, new( -2.7f, fy, .05f ), new( -.62f, fy, .05f ), .13f, .1f ); Beam( "trim", WD, new( .62f, fy, .05f ), new( 2.7f, fy, .05f ), .13f, .1f );
	for ( int i = 0; i < 5; i++ ) foreach ( int q in new[] { -1, 1 } ) { float a = mul[i], b = mul[i + 1], y = fy + q * .004f; if ( i != 2 ) Flat( "glass", GLASS, new( 0, q, 0 ), 2, new( a, y, .1f ), new( b, y, .1f ), new( b, y, MathF.Min( 2.42f, Und( b ) - .05f ) ), new( a, y, MathF.Min( 2.42f, Und( a ) - .05f ) ) ); if ( i is 1 or 3 ) Flat( "glass", GLASS, new( 0, q, 0 ), 2, new( a, y, 2.52f ), new( b, y, 2.52f ), new( b, y, Und( b ) - .05f ), new( a, y, Und( a ) - .05f ) ); }
	foreach ( int q in new[] { -1, 1 } ) Flat( "glass", GLASS, new( 0, q, 0 ), 2, new( -.62f, fy + q * .004f, 2.52f ), new( .62f, fy + q * .004f, 2.52f ), new( .62f, fy + q * .004f, Und( .62f ) - .05f ), new( 0, fy + q * .004f, Und( 0 ) - .1f ), new( -.62f, fy + q * .004f, Und( .62f ) - .05f ) ); foreach ( int q in new[] { -1, 1 } ) { Boards( "canvas", WD, q < 0 ? new( -hw, fy ) : new( 2.7f, fy ), X1, .4f, -.1f, s => Und( q < 0 ? hw - s : 2.7f + s ) - .02f, new[] { (0f, 0f, 0f, 0f) }, .12f, .17f, false, "pine" ); }
	foreach ( float y in new[] { .75f, 2.6f, 4.45f, 6.3f } ) Beam( "trim", WD, new( -(zr - 2.75f) / tan, y, 2.75f ), new( (zr - 2.75f) / tan, y, 2.75f ), .1f, .18f ); Pendant( 0, 3.5f, 2.66f, .2f, 6.5f, 1.5f );
	DeckX( "deck", -hw - .1f, hw + .1f, len + .02f, len + 2.0f, -.01f ); foreach ( var (a, b) in new[] { (new Vector3( -hw, len + 1.94f, 0 ), new Vector3( -.65f, len + 1.94f, 0 )), (new Vector3( .65f, len + 1.94f, 0 ), new Vector3( hw, len + 1.94f, 0 )), (new Vector3( -hw, len + .2f, 0 ), new Vector3( -hw, len + 1.94f, 0 )), (new Vector3( hw, len + .2f, 0 ), new Vector3( hw, len + 1.94f, 0 )) } ) Rail( "trim", a, b, 1, true, 1.9f, true );
	// steps from the deck down to a swimming stage
	Flight( "deck", new( 0, len + 1.96f + 10 * .28f, DECKZ - FO.z - .35f ), new( 0, -1 ), 11, (FO.z - DECKZ + .35f) / 11, .28f, 1.05f ); float sz = DECKZ - FO.z - .35f; foreach ( int q in new[] { -1, 1 } ) Rail( "trim", new( q * .62f, len + 1.96f + 10 * .28f, sz + .1f ), new( q * .62f, len + 1.96f, .02f ), .95f ); DeckX( "deck", -1.7f, 1.7f, len + 4.7f, len + 7.0f, sz ); foreach ( float x in new[] { -1.6f, 1.6f } ) foreach ( float y in new[] { len + 4.85f, len + 6.85f } ) Pile( x, y, sz + (y > len + 6 ? .7f : -.04f) ); foreach ( float y in new[] { len + 4.85f, len + 6.85f } ) Beam( "trim", WD, new( -1.7f, y, sz - .14f ), new( 1.7f, y, sz - .14f ), .08f, .18f );
	// gangway to the bank
	float L = 1; while ( L < 14 && Gl( 0, -L ) < -.12f ) L += .1f; Deck( -.75f, .75f, -L, .0f, "ew", ' ', 0, 0, 0, true ); var e = W( new( 0, -L, 0 ) ); Done( "Loon" ); Trail( DIRT, new Vector2[] { new( e.x, e.y ), new( e.x + 3, e.y + 5 ), new( 995, 815 ), new( 1002, 828 ), new( 1007.6f, 838.2f ) }, 1.5f, .08f ); Done( "Loon path" );
}

// ============================================================ 7. Kingfisher boathouse: boat slip below, empty living floor above. local = world axes, lake to the west
{
	Part( "Kingfisher Boathouse (empty)" ); float hx = 5.6f, hy = 4.3f; Frame( 1034, 700, 125.1f ); float up = 2.95f; DeckX( "deck", -hx, 2, 1.95f, hy, 0 ); DeckX( "deck", -hx, 2, -hy, -1.95f, 0 ); DeckX( "deck", 2, hx, -hy, hy, 0 );
	foreach ( float x in new[] { -hx + .1f, -2.9f, -.1f, 2.1f, 4.0f, hx - .1f } ) { foreach ( float y in new[] { -hy + .1f, -2.05f, 2.05f, hy - .1f } ) if ( Gl( x, y ) < -.15f ) Pile( x, y, -.05f, .13f ); foreach ( int q in new[] { -1, 1 } ) Beam( "trim", WD, new( x, q * 1.95f, -.16f ), new( x, q * hy, -.16f ), .1f, .22f ); } foreach ( int q in new[] { -1, 1 } ) Beam( "stained", WD, new( -hx, q * 1.97f, -.14f ), new( 2, q * 1.97f, -.14f ), .06f, .24f ); Beam( "stained", WD, new( 2, -1.97f, -.14f ), new( 2, 1.97f, -.14f ), .06f, .24f ); { var (lo, _) = Under( 2, hx, -hy, hy ); StoneBox( new( 2.4f, -hy - .04f, lo - .4f ), new( hx + .06f, hy + .04f, -.06f ) ); }
	var wl = new[] { (o: new Vector2( hx, hy ), d: new Vector2( -1, 0 ), len: hx * 2, op: new[] { (2.6f, 3.8f, .8f, 2.42f), (7.4f, 8.6f, .8f, 2.42f) }), (new( -hx, -hy ), new( 1, 0 ), hx * 2, new[] { (2.6f, 3.8f, .8f, 2.42f), (7.0f, 8.2f, .8f, 2.42f) }), (new( hx, -hy ), new( 0, 1 ), hy * 2, new[] { (5.2f, 6.41f, 0f, 2.42f) }), (new( -hx, hy ), new( 0, -1 ), hy * 2, new[] { (2.35f, 6.25f, -.2f, 2.45f) }) };
	for ( int i = 0; i < 4; i++ ) { var (o, d, len, op) = wl[i]; Boards( "red2", WD, o, d, len, -.1f, s => up - .02f, op, .13f, .2f, true, "pine" ); foreach ( var q in op ) { if ( i < 3 ) Casing( "trim", o, d, q.Item1, q.Item2, q.Item3, q.Item4, .19f, i < 2 ); if ( i < 2 ) Window( o, d, q.Item1, q.Item2, q.Item3, q.Item4 ); if ( i == 2 ) Door( o, d, (q.Item1 + q.Item2) / 2, 0, 100, "wooden_door_01c", new( .85f, .82f, .74f ), .86f, true ); } }
	foreach ( int q in new[] { -1, 1 } ) { Beam( "trim", WD, new( -hx, q * 2.0f, -.3f ), new( -hx, q * 2.0f, 2.5f ), .2f, .14f, new Vector3( 0, 1, 0 ) ); Boards( "red2", WD, new( -hx - 1.95f, q * 2.12f ), new( 1, 0 ), 1.9f, -.35f, s => 2.4f, new[] { (0f, 0f, 0f, 0f) }, .05f, .16f ); foreach ( float z in new[] { .2f, 1.9f } ) Beam( "trim", WD, new( -hx - 1.93f, q * 2.07f, z ), new( -hx - .07f, q * 2.07f, z ), .04f, .14f ); Beam( "trim", WD, new( -hx - 1.9f, q * 2.07f, .25f ), new( -hx - .1f, q * 2.07f, 1.85f ), .035f, .12f ); } Beam( "trim", WD, new( -hx, -2.1f, 2.56f ), new( -hx, 2.1f, 2.56f ), .2f, .2f );
	{ var f = FO; Frame( f.x - 1.9f, f.y, LAKE - .13f, 180 ); RowBoat( "cream2" ); FO = f; FA = 0; } P3( "toolchest", 2.7f, 3.85f, 0, -90 ); for ( int i = 0; i < 3; i++ ) { foreach ( float x in new[] { -5.2f, -3.5f } ) Beam( "trim", WD, new( x, hy - .08f, .7f + i * .75f ), new( x, hy - .72f, .7f + i * .75f ), .08f, .07f ); for ( int k = 0; k < 3; k++ ) Beam( "deck", WD, new( -5.45f, hy - .2f - k * .21f, .755f + i * .75f ), new( -3.25f, hy - .2f - k * .21f, .755f + i * .75f ), .2f, .03f ); } { var f = FO; Frame( f.x - 2.9f, f.y + hy - .62f, f.z + .75f, 0 ); FO = f; FA = 0; } for ( int i = 0; i < 4; i++ ) { Log( "pole", new( -5.4f, hy - .25f - .13f * i, .8f ), new( -3.0f, hy - .25f - .13f * i, .8f ), .02f, 7 ); Beam( "pole", WD, new( -3.0f, hy - .25f - .13f * i, .8f ), new( -2.45f, hy - .25f - .13f * i, .8f ), .12f, .015f ); }
	foreach ( var (x, y) in new[] { (-3.6f, 0f), (3.6f, 1.5f) } ) Pendant( x, y, up - .18f, .15f, 6, 1.4f ); Flight( "trim", new( 4.9f, -3.3f, 0 ), new( 0, 1 ), 16, up / 16, .25f, 1.05f, true ); Rail( "trim", new( 4.33f, -3.25f, .1f ), new( 4.33f, .4f, .1f + up * 15 / 16 ), .95f, true, 1.9f, true ); Log( "pole", new( 1.9f, 0, 0 ), new( 1.9f, 0, up - .3f ), .1f, 10 ); Slab( new( hx + .1f, .7f, Gl( hx + .8f, 1.5f ) - .4f ), new( hx + 1.3f, 2.4f, -.02f ) ); StairDown( hx + 1.3f, 1.5f, 1, 0, 1.3f ); Done( "Kingfisher slip" );
	// upper floor
	Frame( 1034, 700, 125.1f + up ); foreach ( var (a, b, c, d) in new[] { (-hx, 4.25f, -hy, hy), (4.25f, hx, .45f, hy), (4.25f, hx, -hy, -3.9f) } ) { BoxL( "floor", FLOORW, new( a, c, -.06f ), new( b, d, 0 ) ); } for ( float x = -5.2f; x < 5.6f; x += .8f ) if ( x < 4.2f ) Beam( "trim", WD, new( x, -hy, -.15f ), new( x, hy, -.15f ), .07f, .18f ); Beam( "trim", WD, new( 4.25f, -hy, -.14f ), new( 4.25f, hy, -.14f ), .08f, .2f );
	House( hx, hy, 2.6f, .7f, "red2", "board", SEAM, new[] { new[] { (1.6f, 2.8f, .8f, 2.42f, 'w'), (5.0f, 6.2f, .8f, 2.42f, 'w'), (8.4f, 9.6f, .8f, 2.42f, 'w') }, new[] { (1.6f, 2.8f, .8f, 2.42f, 'w'), (5.0f, 6.2f, .8f, 2.42f, 'w') }, new[] { (5.2f, 6.41f, 0f, 2.42f, 'e') }, new[] { (.7f, 3.3f, .25f, 2.42f, 'g'), (3.7f, 4.91f, 0f, 2.42f, 'd'), (5.3f, 7.9f, .25f, 2.42f, 'g'), (3.2f, 5.4f, 3.1f, 4.1f, 'g') } }, "wooden_door_01e", new( .85f, .82f, .74f ), .6f );
	Rail( "trim", new( 4.2f, -3.9f, 0 ), new( 4.2f, .42f, 0 ), 1, true, 1.9f, true ); Rail( "trim", new( 4.2f, -3.92f, 0 ), new( hx - .1f, -3.92f, 0 ), 1, false, 1.9f, true ); Counter( -1.0f, hy - .1f, 180, 2.4f, "cream2" ); Pendant( -2.6f, 0, 2.5f, .15f, 7, 1.5f ); Pendant( 2.2f, 0, 2.5f, .15f, 6, 1.3f );
	DeckY( "deck", -hx - 1.8f, -hx - .08f, -hy, hy, -.01f ); foreach ( float y in new[] { -hy + .1f, 0, hy - .1f } ) { Beam( "trim", WD, new( -hx - 1.8f, y, -.14f ), new( -hx + .5f, y, -.14f ), .1f, .2f ); Beam( "trim", WD, new( -hx - 1.5f, y, -.2f ), new( -hx - .05f, y, -1.35f ), .08f, .12f ); } Rail( "trim", new( -hx - 1.74f, -hy + .06f, 0 ), new( -hx - 1.74f, hy - .06f, 0 ), 1, true, 1.9f, true ); foreach ( int q in new[] { -1, 1 } ) Rail( "trim", new( -hx - 1.7f, q * (hy - .06f), 0 ), new( -hx - .15f, q * (hy - .06f), 0 ), 1, false, 1.9f, true );
	float xb = hx + 1; while ( xb < 20 && Gl( xb, 1.5f ) < -.12f ) xb += .1f; Deck( hx + .07f, xb, .75f, 2.25f, "ns" ); Text( "KINGFISHER", W( new( -hx - .1f, 0, 2.75f ) ), new( -1, 0, 0 ), .2f, new( .93f, .88f, .74f ) ); Done( "Kingfisher upper" ); var bx = W( new( xb, 1.5f, 0 ) );
	BankSteps( 1059.6f, 701.5f, bx.x + .2f, 701.5f, 1.6f ); BankSteps( 1048.6f, 706.8f, 1041.6f, 702.6f, 1.4f ); Trail( DIRT, new Vector2[] { new( 1056, 703.2f ), new( 1053, 706.5f ), new( 1048.8f, 706.9f ) }, 1.3f, .06f ); Done( "Kingfisher path" );
}

// ============================================================ 8. Trapper's hut (furnished), tucked behind the track on the east side
{
	Part( "Trapper's Hut" ); float hx = 2.2f, hy = 1.8f, eave = 9 * CRS; Site( 1084, 742, 90, hx, hy ); Plinth( hx, hy, .06f ); FloorBox( hx, hy, CEIL ); House( hx, hy, eave, .8f, "", "log", CORR, new[] { new[] { (1.0f, 2.21f, 0f, 9 * CRS, 'd'), (3.0f, 3.8f, 1.08f, 1.89f, 'w') }, new (float, float, float, float, char)[0], new[] { (1.3f, 2.2f, 1.1f, 2.0f, 'w') }, new (float, float, float, float, char)[0] }, "wooden_door_01c", new( .42f, .32f, .24f ), .75f );
	Slab( new( -.4f, hy + .1f, Gl( .6f, hy + .5f ) - .4f ), new( 1.6f, hy + 1.0f, MathF.Max( -.17f, Gl( .6f, hy + .5f ) + .05f ) ) ); SingleBed( -1.05f, -1.15f, 0, 0, "quiltA" ); Stove( -1.35f, .75f, 180, 4.6f ); P3( S( "home/wooden_table_01", "wooden_table_01" ), 1.45f, -.9f, 0, 0, .8f ); P3( S( "home/wooden_chair", "wooden_chair" ), 1.3f, -.1f, 0, -90 ); P3( "lantern", 1.45f, -.9f, .76f, 0, 1, null, false ); Lamp( W( new( .6f, 0, 2.0f ) ), 4.5f, warm * 1.2f, part );
	for ( int i = 0; i < 4; i++ ) { var c = new Vector3( -.7f + i * .42f, -hy + .19f, 1.85f ); for ( int k = 0; k < 10; k++ ) { float a = k * .628f, b = a + .628f; Log( "iron", c + new Vector3( MathF.Cos( a ), 0, MathF.Sin( a ) ) * .13f, c + new Vector3( MathF.Cos( b ), 0, MathF.Sin( b ) ) * .13f, .008f, 4, IRON, 1, false ); } Log( "iron", c + Vector3.Up * .13f, c + Vector3.Up * .3f, .005f, 4, IRON, 1, false ); } Done( "Trapper" );
	{ var (fo, fa) = (FO, FA); var o = W( new( hx + .55f, -1.4f, 0 ) ); Frame( o.x, o.y, Ground( o.x, o.y ), fa + 90 ); Woodpile( new( 0, -.4f, 0 ), 2.2f, 1.0f ); (FO, FA) = (fo, fa); } Trail( DIRT, new Vector2[] { new( 1066.8f, 741.5f ), new( 1072, 743 ), new( 1077.5f, 742.8f ), new( 1081.2f, 742.6f ) }, 1.2f, .06f ); Done( "Trapper yard" );
}

// ============================================================ 9. Kestrel Workshop: big empty garage and workshop on the south-east bench. local +y = track (west)
{
	Part( "Kestrel Workshop (empty)" ); float hx = 7.5f, hy = 5f, eave = 4.2f; Site( 1064, 613, 90, hx, hy, .1f ); Plinth( hx, hy ); BoxL( "render", CONC, new( -hx, -hy, -.1f ), new( hx, hy, 0 ) );
	House( hx, hy, eave, .42f, "stained", "board", CORR, new[] { new[] { (2.2f, 6.8f, 0f, 3.6f, 'o'), (9.6f, 10.81f, 0f, 2.42f, 'd'), (12.0f, 13.6f, 1.0f, 2.42f, 'w') }, new[] { (1.5f, 3.1f, 1.6f, 2.7f, 'g'), (6.7f, 8.3f, 1.6f, 2.7f, 'g'), (11.9f, 13.5f, 1.6f, 2.7f, 'g') }, new[] { (4.3f, 5.7f, 1.0f, 2.42f, 'g') }, new[] { (2.0f, 3.4f, 1.0f, 2.42f, 'g'), (6.6f, 8.0f, 1.0f, 2.42f, 'g') } }, "wooden_door_01e", new( .23f, .34f, .28f ), .6f );
	// sliding doors parked either side, on a track
	Beam( "steel", IRON, new( hx - .1f, hy + .16f, 3.82f ), new( -hx + 5.2f, hy + .16f, 3.82f ), .05f, .1f ); foreach ( float a in new[] { -.15f, 6.95f } ) { var o = new Vector2( hx - a, hy + .19f ); Boards( "green", WD, o, new( -1, 0 ), 2.3f, .06f, s => 3.72f, new[] { (0f, 0f, 0f, 0f) }, .05f, .18f ); foreach ( float z in new[] { .3f, 1.9f, 3.5f } ) Beam( "green", WD, new( o.x, hy + .24f, z ), new( o.x - 2.3f, hy + .24f, z ), .04f, .17f ); Beam( "green", WD, new( o.x - .05f, hy + .24f, .35f ), new( o.x - 2.25f, hy + .24f, 1.85f ), .036f, .15f ); }
	// ramp
	{ float x0 = .3f, x1 = 5.7f, y1 = hy + 8, z1 = Gl( 3, y1 ) + .04f; Vector3 a = new( x0, hy + .05f, -.01f ), b = new( x1, hy + .05f, -.01f ), c = new( x1, y1, z1 ), d = new( x0, y1, z1 ); var dn = Vector3.Up * 1.6f; Flat( "mortar", CONC, Vector3.Up, 3.2f, a, b, c, d ); Flat( "mortar", CONC, new( -1, 0, 0 ), 3.2f, a, d, d - dn, a - dn ); Flat( "mortar", CONC, new( 1, 0, 0 ), 3.2f, b, c, c - dn, b - dn ); } StairDown( hx - 10.2f, hy + .1f, 0, 1, 1.4f );
	// office corner and benches; the rest stays clear
	Boards( "pine", PINE, new( -4.4f, -hy + .07f ), new( 0, 1 ), 3.6f, 0, s => 2.7f, new[] { (1.9f, 3.11f, 0f, 2.42f) }, .1f ); Boards( "pine", PINE, new( -hx + .07f, -1.33f ), new( 1, 0 ), 3.05f, 0, s => 2.7f, new[] { (0f, 0f, 0f, 0f) }, .1f ); BoxL( "ceil", CEIL, new( -hx + .07f, -hy + .07f, 2.7f ), new( -4.34f, -1.27f, 2.76f ) ); Casing( "trim", new( -4.4f, -hy + .07f ), new( 0, 1 ), 1.9f, 3.11f, 0, 2.42f, .14f, false );
	Beam( "trim", CEIL, new( 1.0f, -hy + .45f, .9f ), new( 6.8f, -hy + .45f, .9f ), .7f, .07f ); foreach ( float x in new[] { 1.1f, 3.9f, 6.7f } ) foreach ( float y in new[] { .18f, .72f } ) Beam( "trim", WD, new( x, -hy + y, 0 ), new( x, -hy + y, .87f ), .09f, .09f ); Beam( "trim", WD, new( 1.1f, -hy + .5f, .25f ), new( 6.7f, -hy + .5f, .25f ), .5f, .035f ); P3( "toolchest", 7.0f, -2.6f, 0, 180 ); P3( "storage_plastic_box_01", 2.0f, -hy + .5f, .27f, 90 ); P3( "consumerunit", -4.33f, -3.9f, 1.5f, 0 );
	foreach ( var (x, y) in new[] { (3.4f, -1.2f), (3.0f, 2.6f), (-1.8f, 1.0f) } ) Pendant( x, y, eave - .08f, .35f, 8.5f, 2.0f ); Pendant( -5.9f, -3.1f, 2.68f, .15f, 4.5f, 1.1f ); Sconce( new( hx, hy ), new( -1, 0 ), 11.3f, -.09f, 2.4f, 6, 1.1f ); Text( "KESTREL WORKSHOP", W( new( 3, hy + .12f, 4.02f ) ), W( new( 0, 1, 0 ) ) - W( default ), .26f, new( .93f, .88f, .74f ) ); Done( "Kestrel" );
	Trail( GRAVEL, new Vector2[] { new( 1032.6f, 611.5f ), new( 1038, 613.5f ), new( 1045, 615.5f ), new( 1051.6f, 616 ) }, 5.2f, .07f ); Trail( GRAVEL, new Vector2[] { new( 1048, 613 ), new( 1051, 609 ), new( 1056.6f, 610.5f - .1f ) }, 3.4f, .05f ); P3( S( "park/park_bin", "park_bin" ), -4.8f, hy + 1.4f, Gl( -4.8f, hy + 1.4f ) ); Done( "Kestrel drive" );
}
// ============================================================ 10. Sandy cove: public beach, jetty, raft, boat shed, fire pit
{
	Part( "Corrow Beach" ); Frame( 0, 0, 0 );
	{ Vector3 V( int i, int j ) { float y = 724 + j * 1.25f, w0 = 1021 + 1.2f * MathF.Sin( y * .5f ), w1 = 1041.5f + 1.6f * MathF.Sin( y * .37f + 1 ), x = w0 + (w1 - w0) * i / 18f, e = MathF.Min( i, MathF.Min( j, MathF.Min( 18 - i, 22 - j ) ) ); return new( x, y, Ground( x, y ) + (e == 0 ? -.08f : e == 1 ? .04f : .08f) ); } for ( int j = 0; j < 22; j++ ) for ( int i = 0; i < 18; i++ ) { var q = new[] { V( i, j ), V( i + 1, j ), V( i + 1, j + 1 ), V( i, j + 1 ) }; E( "sand", GRAVEL, Vector3.Up, q, q.Select( v => new Vector2( v.x, -v.y ) / 2.4f ).ToArray() ); } }
	Trail( DIRT, new Vector2[] { new( 1062.0f, 742 ), new( 1056, 742.4f ), new( 1049, 741.2f ), new( 1041.5f, 739.8f ) }, 1.8f, .06f ); Done( "Beach" );
	P3( "bench_table_01", 1046.2f, 746.8f, Ground( 1046.2f, 746.8f ) + .03f, 80 ); P3( "bench_table_01", 1046.6f, 733.4f, Ground( 1046.6f, 733.4f ) + .03f, 95 ); P3( S( "park/park_bin", "park_bin" ), 1049.6f, 738.4f, Ground( 1049.6f, 738.4f ) ); FirePit( 1037.6f, 746.4f );
	// lifebuoy post
	{ float x = 1039.6f, y = 733.6f, g = Ground( x, y ); Beam( "cream2", WD, new( x, y, g - .5f ), new( x, y, g + 1.75f ), .1f, .1f ); for ( int i = 0; i < 16; i++ ) { float a = i * .3927f, b = a + .3927f; Log( i % 4 == 0 ? "cream" : "red", new( x - .1f, y + MathF.Cos( a ) * .29f, g + 1.3f + MathF.Sin( a ) * .29f ), new( x - .1f, y + MathF.Cos( b ) * .29f, g + 1.3f + MathF.Sin( b ) * .29f ), .055f, 8, TILE, 1, false ); } }
	// raft on drums
	{ Frame( 1006.5f, 739, LAKE + .34f, 12 ); DeckX( "deck", -1.7f, 1.7f, -1.7f, 1.7f, 0 ); foreach ( float q in new[] { -1.5f, 0, 1.5f } ) Beam( "trim", WD, new( q, -1.65f, -.11f ), new( q, 1.65f, -.11f ), .09f, .14f ); foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Log( "iron", new( a * .95f - .42f, b * 1.1f, -.42f ), new( a * .95f + .42f, b * 1.1f, -.42f ), .27f, 14, IRON ); Ladder( 1.78f, 0 ); }
	{ var sh = Shore( 1040, 727.6f, -1, 0, 124.75f ); Jetty( sh.x, sh.y, 90, 9.5f, 1.7f, 0 ); Frame( sh.x - 6.5f, sh.y + 1.85f, LAKE - .13f, 176 ); RowBoat( "red2" ); } Done( "Beach jetty" );
	// boat shed
	{
		Frame( 1044.6f, 753.8f, 0, 90 ); var (lo, hi) = Under( -2.3f, 2.3f, -1.7f, 1.7f ); Frame( 1044.6f, 753.8f, hi + .08f, 90 ); StoneBox( new( -2.4f, -1.8f, lo - hi - .5f ), new( 2.4f, 1.8f, -.08f ) ); DeckX( "deck", -2.4f, 2.4f, -1.8f, 1.8f, 0 ); Boards( "red2", WD, new( -2.3f, -1.7f ), new( 1, 0 ), 4.6f, 0, s => 2.0f, new[] { (0f, 0f, 0f, 0f) }, .05f, .2f ); Boards( "red2", WD, new( 2.3f, -1.7f ), new( 0, 1 ), 3.4f, 0, s => 2.0f + s * .13f, new[] { (0f, 0f, 0f, 0f) }, .05f, .2f ); Boards( "red2", WD, new( -2.3f, 1.7f ), new( 0, -1 ), 3.4f, 0, s => 2.44f - s * .13f, new[] { (0f, 0f, 0f, 0f) }, .05f, .2f );
		foreach ( float x in new[] { -2.3f, 2.3f } ) Beam( "trim", WD, new( x, 1.7f, 0 ), new( x, 1.7f, 2.42f ), .12f, .12f ); foreach ( var (y, z) in new[] { (1.7f, 2.5f), (-1.7f, 2.06f) } ) Beam( "trim", WD, new( -2.6f, y, z ), new( 2.6f, y, z ), .08f, .14f ); for ( float x = -2.2f; x < 2.4f; x += .73f ) Beam( "trim", WD, new( x, -2.0f, 2.1f ), new( x, 2.2f, 2.65f ), .06f, .1f );
		{ Vector3 A = new( -2.7f, -2.1f, 2.15f ), B = new( 2.7f, -2.1f, 2.15f ), C = new( 2.7f, 2.3f, 2.73f ), D = new( -2.7f, 2.3f, 2.73f ); var uv = new Vector2[] { new( 0, 0 ), new( 1.66f, 0 ), new( 1.66f, 1.35f ), new( 0, 1.35f ) }; E( "roof", CORR, Vector3.Up, new[] { A, B, C, D }, uv ); var d = Vector3.Up * .025f; E( "ceil", CEIL, Vector3.Down, new[] { A - d, B - d, C - d, D - d }, uv ); }
		foreach ( float x in new[] { -1.1f, 1.1f } ) { Beam( "trim", WD, new( x, -.9f, .42f ), new( x, .8f, .42f ), .1f, .08f ); foreach ( float y in new[] { -.8f, .7f } ) Beam( "trim", WD, new( x, y, 0 ), new( x, y, .4f ), .08f, .08f ); } var f = FO; var (fo, fa) = (FO, FA); var o = W( new( 0, -.05f, .43f ) ); Frame( o.x, o.y, o.z, fa ); RowBoat( "green" ); (FO, FA) = (fo, fa); Lamp( W( new( 0, .8f, 1.9f ) ), 4, warm * .8f, part ); Done( "Boat shed" );
	}
	// two changing cubicles
	{ Frame( 1047.4f, 729.0f, 0, 90 ); var (lo, hi) = Under( -1.3f, 1.3f, -.7f, .7f ); Frame( 1047.4f, 729.0f, hi + .1f, 90 ); Deck( -1.35f, 1.35f, -.75f, 1.5f ); Boards( "cream2", WD, new( -1.3f, -.7f ), new( 1, 0 ), 2.6f, 0, s => 2.1f, new[] { (0f, 0f, 0f, 0f) }, .04f, .15f ); foreach ( float x in new[] { -1.3f, 0, 1.3f } ) { Boards( "cream2", WD, new( x, -.7f ), new( 0, 1 ), 1.4f, 0, s => 2.1f, new[] { (0f, 0f, 0f, 0f) }, .04f, .16f ); Beam( "trim", WD, new( x, .72f, 0 ), new( x, .72f, 2.2f ), .08f, .08f ); } Beam( "trim", WD, new( -1.35f, .72f, 2.2f ), new( 1.35f, .72f, 2.2f ), .08f, .08f ); foreach ( float x in new[] { -1.15f, -.0f + .15f } ) for ( int i = 0; i < 6; i++ ) { float a = x + i * .17f; Vector3 P( float u, float z ) => new( u, .74f + .04f * MathF.Sin( u * 24 ), z ); foreach ( int q in new[] { -1, 1 } ) E( "cream", TILE, new( 0, q, 0 ), new[] { P( a, .35f ), P( a + .17f, .35f ), P( a + .17f, 2.12f ), P( a, 2.12f ) }, new Vector2[] { new( .3f, .3f ), new( .31f, .3f ), new( .31f, .31f ), new( .3f, .31f ) } ); if ( i == 2 ) break; } StairDown( 0, 1.5f, 0, 1, 2.0f ); Done( "Changing cubicles" ); }
	Frame( 0, 0, 0 ); Sign( 1052.6f, 744.4f, Ground( 1052.6f, 744.4f ), 90, new[] { "CORROW BEACH", "Swim inside the raft" }, 1.6f, .12f ); Done( "Beach sign" );
}

// ============================================================ 11. North shore picnic place
{
	Part( "Picnic Place" ); Frame( 0, 0, 0 ); Trail( GRAVEL, new Vector2[] { new( 952.6f, 863.4f ), new( 953.6f, 858 ), new( 955.2f, 853.6f ) }, 2.4f, .06f ); foreach ( var (x, y, a) in new[] { (950.0f, 851.6f, 15f), (960.8f, 853.6f, -20f) } ) P3( "bench_table_01", x, y, Ground( x, y ) + .03f, a ); FirePit( 955.6f, 848.0f, false ); P3( S( "park/park_bin", "park_bin" ), 957.6f, 858.2f, Ground( 957.6f, 858.2f ) ); P3( S( "park/timber_park_bench", "timber_park_bench" ), 954.6f, 841.4f, Ground( 954.6f, 841.4f ) + .02f, -90 );
	Sign( 949.9f, 860.6f, Ground( 949.9f, 860.6f ), 170, new[] { "NORTH SHORE PICNIC", "Take your litter home" }, 1.8f, .12f ); Name( 868.8f, 868.6f, 180, "Birchwater" ); Name( 907.2f, 870.0f, 180, "Stonefly" ); Name( 1004.4f, 838.0f, 160, "Loon" ); Name( 1058.2f, 703.8f, 90, "Boathouse" ); Name( 1033.2f, 607.4f, -90, "Workshop" ); Done( "Picnic" );
}

// ============================================================ 12. Hidden: a tree house in the wood west of the track. A small cairn on the verge is the only clue
{
	Part( "Hidden Tree House" ); const float X = 739.5f, Y = 871; float g0 = Ground( X, Y ); Frame( X, Y, 0 ); P3( "oak_tree_3", 0, 0, g0 - .12f, 40, 1.6f ); Frame( X, Y, g0 + 4.6f, 20 );
	foreach ( var (a, b, c, d) in new[] { (-2.1f, 2.1f, .55f, 2.1f), (-2.1f, 2.1f, -2.1f, -.55f), (-2.1f, -.55f, -.55f, .55f), (.55f, 2.1f, -.55f, .55f) } ) DeckX( "deck", a, b, c, d, 0 ); foreach ( float q in new[] { -2.0f, -.65f, .65f, 2.0f } ) { Beam( "trim", WD, new( q, -2.1f, -.13f ), new( q, 2.1f, -.13f ), .09f, .18f ); } foreach ( float q in new[] { -1.9f, 1.9f } ) Beam( "trim", WD, new( -2.15f, q, -.3f ), new( 2.15f, q, -.3f ), .12f, .18f );
	foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { Beam( "trim", WD, new( a * .22f, b * .22f, -2.3f ), new( a * 1.75f, b * 1.75f, -.35f ), .11f, .14f ); Log( "pole", new( a * 1.95f, b * 1.9f, Gl( a * 1.95f, b * 1.9f ) - .5f ), new( a * 1.95f, b * 1.9f, 2.1f ), .075f, 8 ); }
	var sides = new[] { (new Vector2( 2.05f, 2.05f ), new Vector2( -1, 0 )), (new Vector2( -2.05f, 2.05f ), new Vector2( 0, -1 )), (new Vector2( 2.05f, -2.05f ), new Vector2( 0, 1 )) }; foreach ( var (o, d) in sides ) Boards( "deck", WD, o, d, 4.1f, 0, s => 1.0f + .04f * MathF.Sin( s * 7 ), new[] { (0f, 0f, 0f, 0f) }, .035f, .17f ); Rail( "trim", new( -2.05f, -2.05f, 0 ), new( -.45f, -2.05f, 0 ), 1.0f ); Rail( "trim", new( .45f, -2.05f, 0 ), new( 2.05f, -2.05f, 0 ), 1.0f );
	// patched roof over the back half
	{ Vector3 A = new( -2.4f, -.7f, 2.45f ), B = new( 2.4f, -.7f, 2.45f ), C = new( 2.4f, 2.5f, 2.0f ), D = new( -2.4f, 2.5f, 2.0f ); var uv = new Vector2[] { new( 0, 0 ), new( 1.48f, 0 ), new( 1.48f, 1f ), new( 0, 1f ) }; E( "roof", CORR, Vector3.Up, new[] { A, B, C, D }, uv ); var d = Vector3.Up * .025f; E( "ceil", CEIL, Vector3.Down, new[] { A - d, B - d, C - d, D - d }, uv ); foreach ( float q in new[] { -.65f, 1.9f } ) Beam( "trim", WD, new( -2.3f, q, q < 0 ? 2.36f : 2.0f ), new( 2.3f, q, q < 0 ? 2.36f : 2.0f ), .08f, .1f ); foreach ( float q in new[] { -1.95f, 1.95f } ) Log( "pole", new( q, -.65f, 0 ), new( q, -.65f, 2.32f ), .06f, 8 ); }
	// rope ladder on the uphill side
	{ float gz = Gl( 0, -2.25f ); foreach ( float q in new[] { -.21f, .21f } ) Log( "canvas", new( q, -2.2f, .05f ), new( q * 1.05f, -2.3f, gz + .15f ), .014f, 5, RUG, 1, false ); for ( float z = -.25f; z > gz + .2f; z -= .29f ) Log( "deck", new( -.26f, -2.24f, z ), new( .26f, -2.24f, z + .01f ), .018f, 6 ); foreach ( float q in new[] { -.42f, .42f } ) Log( "canvas", new( q, -2.05f, .95f ), new( q * .5f, -2.2f, .05f ), .012f, 5, RUG, 1, false ); ClimbVolume( new( 0, -2.32f, (gz + .7f) / 2 ), new( .6f, .35f, .7f - gz ) ); }
	// what somebody left here
	P3( S( "home/single_mattress", "single_mattress" ), -1.15f, 1.35f, .0f, 0, .85f ); Cushion( "quiltA", RUG, new( -.95f, 1.35f, .24f ), new( 1.25f, .85f, .14f ), .35f, 1 ); P3( "wooden_crate", 1.5f, 1.5f, 0, 12, .8f ); P3( "lantern", 1.5f, 1.5f, .66f, 30, 1, null, false ); Lamp( W( new( 1.3f, 1.2f, 1.0f ) ), 4.5f, warm * 1.1f, part ); P3( "storage_box_01", 1.6f, .3f, 0, 80 ); for ( int i = 0; i < 3; i++ ) P3( S( "street/book_01", "books_02" ), 1.35f + i * .06f, 1.72f, .66f + .1f, 90, 1, null, false );
	MapPanel( new( 1.0f, 2.02f, .18f ), new( -1, 0, 0 ), new( 0, -1, 0 ), 1.0f ); { var o = new Vector3( -1.55f, -1.35f, 0 ); for ( int i = 0; i < 3; i++ ) { float a = i * 2.094f; Log( "trim", o + new Vector3( MathF.Cos( a ) * .35f, MathF.Sin( a ) * .35f, 0 ), o + Vector3.Up * 1.15f, .018f, 6 ); } Log( "iron", o + new Vector3( -.2f, -.3f, 1.12f ), o + new Vector3( .22f, .33f, 1.3f ), .035f, 10, GALV, .7f ); } Done( "Tree house" );
	Frame( 0, 0, 0 ); foreach ( var (r, z) in new[] { (.2f, .1f), (.15f, .32f), (.1f, .49f), (.06f, .6f) } ) Boulder( new( 780.2f, 834.4f, Ground( 780.2f, 834.4f ) + z ), r ); Done( "Cairn" );
}return new { faceTotal, groups, doorCount, objects = root.GetAllObjects( true ).Count(), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), s = clock.Elapsed.TotalSeconds };
