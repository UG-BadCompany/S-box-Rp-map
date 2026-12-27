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

#line 1 "nat_check.cs"
// Independent check of the painted instances against the rules, using exact road polylines.
var sys = scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>();
var segs = new List<(string id, float half, Vector2 a, Vector2 b)>();
using ( var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ) )
	foreach ( var r in doc.RootElement.EnumerateArray() )
	{
		var p = r.GetProperty( "pts" ).EnumerateArray().Select( q => (new Vector2( q[0].GetSingle(), q[1].GetSingle() ), q[5].GetSingle() > .5f) ).ToArray();
		for ( int i = 1; i < p.Length; i++ ) if ( !p[i].Item2 && !p[i - 1].Item2 ) segs.Add( (r.GetProperty( "id" ).GetString(), r.GetProperty( "half" ).GetSingle(), p[i - 1].Item1, p[i].Item1) );
	}
var grid = new Dictionary<(int, int), List<int>>();
for ( int k = 0; k < segs.Count; k++ ) { var c = ((int)MathF.Floor( segs[k].a.x / 20 ), (int)MathF.Floor( segs[k].a.y / 20 )); for ( int j = -1; j <= 1; j++ ) for ( int i = -1; i <= 1; i++ ) { var q = (c.Item1 + i, c.Item2 + j); if ( !grid.TryGetValue( q, out var l ) ) grid[q] = l = new(); l.Add( k ); } }
var sites = new[] { (392f, -44f, 84f, 46f), (-277f, -135f, 42f, 36f), (-850f, 560f, 75f, 40f), (210f, -915f, 80f, 70f), (985f, -345f, 50f, 45f), (70f, 730f, 70f, 42f), (-900f, -770f, 65f, 45f), (915f, 600f, 45f, 24f), (-195f, -135f, 14f, 14f), (262f, -105f, 38f, 26f) };
var minTree = new SortedDictionary<string, float>(); var minAny = new SortedDictionary<string, float>(); int onSite = 0, wet = 0, steep = 0, n = 0, farm = 0, quarry = 0; float maxGap = 0, siteMin = 1e9f; var kinds = new Dictionary<string, int>();
foreach ( var (path, list) in sys.Storage.GetAllInstances() ) foreach ( var it in list )
{
	n++; bool tree = path.Contains( "tree" ) || path.Contains( "pine_shrub_tall" ), reed = path.Contains( "tallgrass" ); float x = it.Position.x / U, y = it.Position.y / U, z = Ground( x, y ); var pt = new Vector2( x, y );
	if ( grid.TryGetValue( ((int)MathF.Floor( x / 20 ), (int)MathF.Floor( y / 20 )), out var l ) ) foreach ( var k in l ) { var s = segs[k]; var d = s.b - s.a; float t = Math.Clamp( Vector2.Dot( pt - s.a, d ) / d.LengthSquared, 0, 1 ), e = (pt - s.a - d * t).Length - s.half; if ( e < minAny.GetValueOrDefault( s.id, 99 ) ) minAny[s.id] = e; if ( tree && e < minTree.GetValueOrDefault( s.id, 99 ) ) minTree[s.id] = e; }
	foreach ( var (cx, cy, hx, hy) in sites ) { float d = MathF.Max( MathF.Abs( x - cx ) - hx, MathF.Abs( y - cy ) - hy ); siteMin = MathF.Min( siteMin, d ); if ( d < 3 ) onSite++; }
	if ( z < 8 || (x - 900) * (x - 900) + (y - 745) * (y - 745) < 230 * 230 && z < 124 ) { if ( !reed ) wet++; else if ( z < 7.5f ) wet++; }
	float gx = (Ground( x + 1.25f, y ) - Ground( x - 1.25f, y )) / 2.5f, gy = (Ground( x, y + 1.25f ) - Ground( x, y - 1.25f )) / 2.5f; if ( gx * gx + gy * gy > 1 ) steep++;
	maxGap = MathF.Max( maxGap, it.Position.z / U - z ); if ( tree && x > -150 && x < 250 && y > 640 && y < 860 ) farm++; if ( (x - 985) * (x - 985) + (y + 345) * (y + 345) < 190 * 190 ) quarry++;
}
// Serialised data and collision: write the storage as the scene does and read it back; trace into a trunk near the camera.
var js = scene.Serialize()?.ToJsonString() ?? ""; int at = js.IndexOf( "ClutterGridSystem" );
var cam = scene.GetAllComponents<CameraComponent>().FirstOrDefault()?.WorldPosition;
return new { n, onSite, siteMin, wet, steep, maxGap, farm, quarry, minTree, minAny, jsonChars = js.Length, saved = at < 0 ? "not in scene json" : js.Substring( Math.Max( 0, at - 60 ), Math.Min( 500, js.Length - at ) ), cam };
