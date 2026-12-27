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

#line 1 "wf_check.cs"
var outp = new List<string>();
SceneTraceResult Cap( Vector3 a, Vector3 b ) => scene.Trace.Capsule( new Capsule( Vector3.Up * 16, Vector3.Up * 56, 15 ), a * U, b * U ).WithoutTags( "ladder", "water", "trigger" ).Run();
void Path( string n, float step, params Vector3[] p ) { // walk: at each point find the floor, then sweep a player capsule 0.3 m above it
  Vector3? last = null; float maxStep = 0; string bad = ""; 
  for ( int i = 0; i + 1 < p.Length; i++ ) { int k = (int)MathF.Ceiling( (p[i+1]-p[i]).Length / step ); for ( int j = 0; j <= k; j++ ) { var q = Vector3.Lerp( p[i], p[i+1], j / (float)k ); var g = scene.Trace.Ray( (q + Vector3.Up * 1.2f) * U, (q - Vector3.Up * 3) * U ).WithoutTags( "ladder", "water" ).Run(); if ( !g.Hit ) { bad += $" nofloor@{q}"; continue; } var f = g.HitPosition / U; if ( last is Vector3 l ) { maxStep = MathF.Max( maxStep, MathF.Abs( f.z - l.z ) ); float up = MathF.Max( f.z, l.z ) + .06f; var c = Cap( l.WithZ( up ), f.WithZ( up ) ); if ( c.Hit ) bad += $" block@{c.HitPosition / U}:{c.GameObject?.Name}"; } last = f; } }
  outp.Add( $"{n}: maxstep {maxStep:0.00} {(bad == "" ? "clear" : bad)}" ); }
Vector3 V( float x, float y, float z ) => new( x, y, z );
Path( "gate to quay", .5f, V(175,-845,12.4f), V(175,-940,12.4f), V(186,-958,12.4f), V(186,-1000,12.4f), V(150,-1005,12.4f) );
Path( "shed ramp and through", .3f, V(186,-971,12.4f), V(172,-971,13.5f), V(143,-971,13.5f) );
Path( "west door", .15f, V(143,-971,13.5f), V(131.6f,-971,13.5f), V(129f,-971,12.5f) );
Path( "dock steps, door 3", .15f, V(172,-961,12.4f), V(169,-961,13.5f), V(164.5f,-960,13.5f), V(164.5f,-965,13.5f) );
Path( "quay steps, door", .15f, V(135,-981.8f,12.4f), V(138.2f,-981.8f,13.5f), V(159.5f,-981.8f,13.5f), V(159.5f,-976,13.5f) );
Path( "office door", .15f, V(139.3f,-970,13.5f), V(139.3f,-965.5f,13.5f), V(135.5f,-965.6f,13.5f) );
Path( "gatehouse", .15f, V(169,-866.5f,12.4f), V(165.5f,-866.5f,12.5f) );
Path( "chandlery", .15f, V(115,-956,12.5f), V(106,-956,12.5f) );
Path( "marina road, pier, pontoon", .3f, V(172,-853,12.5f), V(121,-853,12.5f), V(121,-967,12.5f), V(116,-967,12.5f), V(116,-1001,12.4f), V(116,-1017.4f,8.8f), V(116,-1045,8.8f), V(116,-1042,8.8f), V(108,-1042,8.8f) );
Path( "slipway", .4f, V(101,-966,12.4f), V(101,-971,12.4f), V(101,-1008,5.6f) );
Path( "plot diag", .5f, V(170,-917,12.4f), V(131,-935,12.4f), V(131,-899,12.4f), V(167,-899,12.4f) );
foreach ( var (n,x0,y0,x1,y1,z,h) in new[]{ ("plot",130.4f,-935.6f,167f,-898.4f,12.45f,30f), ("shed floor",142.2f,-978.2f,169.2f,-964f,13.5f,5.6f), ("open yard",196f,-958f,230f,-923f,12.45f,8f) } ) { var c = V((x0+x1)/2,(y0+y1)/2,z+h/2)*U; var t = scene.Trace.Box( V(x1-x0,y1-y0,h)*U, c, c + Vector3.Up ).WithoutTags("ladder","water").RunAll(); outp.Add( n + $" {x1-x0:0.0}x{y1-y0:0.0}x{h} obstructions: " + string.Join( ", ", t.Where(q=>q.Hit||q.StartedSolid).Select( q => q.GameObject?.Name + "@" + (q.HitPosition/U) ).Distinct().Take(6) ) ); }
// terrain poking through paving
int poke = 0; float worst = 0; for ( float x = 129; x < 288; x += 1.25f ) for ( float y = -983; y < -863; y += 1.25f ) { float g = Ground(x,y); if ( g > 12.29f ) poke++; worst = MathF.Max( worst, g ); } outp.Add( $"yard terrain max {worst:0.00} above {poke}" );
poke = 0; worst = -9; for ( float x = 97; x < 104.5f; x += .5f ) for ( float y = -1008; y < -971; y += .5f ) { float d = Ground(x,y) - (12.30f - (-971 - y) * .185f); worst = MathF.Max( worst, d ); if ( d > 0 ) poke++; } outp.Add( $"slip terrain worst {worst:0.00} n {poke}" );
poke = 0; worst = -9; for ( float x = 94; x < 124f; x += .5f ) for ( float y = -971; y < -850; y += .5f ) { if ( x < 118 && y > -963 ) continue; float d = Ground(x,y) - 12.30f; worst = MathF.Max( worst, d ); } outp.Add( $"marina road terrain minus 12.30: {worst:0.00}" );
return string.Join( "\n", outp );
