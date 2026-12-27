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
// The engine draws nothing for a face with a repeated corner or crossing edges: a hole in the game, a red outline in the editor.
// Mend returns null for a sound face, otherwise the triangles or polygons to use instead. Crossed faces are given both sides.
List<(Vector3[] p, Vector2[] uv)> Mend( Vector3[] p, Vector2[] uv, bool force = false )
{
	var keep = Enumerable.Range( 0, p.Length ).Where( i => (p[i] - p[(i + p.Length - 1) % p.Length]).Length > .0008f ).ToList(); bool bad = force || keep.Count < p.Length;
	if ( keep.Count < 3 ) return new();
	var v = keep.Select( i => p[i] ).ToArray(); var t = keep.Select( i => uv[i] ).ToArray(); int n = v.Length;
	Vector3 T( int a, int b, int c ) => Vector3.Cross( v[b] - v[a], v[c] - v[a] );
	if ( n == 3 ) return bad ? new() { (v, t) } : null;
	var axis = Vector3.Zero; for ( int i = 0; i < n; i++ ) for ( int j = i + 1; j < n; j++ ) for ( int k = j + 1; k < n; k++ ) { var q = T( i, j, k ); if ( q.LengthSquared > axis.LengthSquared * 1.0001f ) axis = q; if ( n > 12 && k > j + 3 ) break; }
	if ( axis.Length < 1e-9f ) return bad ? new() : null;
	axis = axis.Normal; var ex = Vector3.Cross( axis, MathF.Abs( axis.z ) < .9f ? Vector3.Up : Vector3.Forward ).Normal; var ey = Vector3.Cross( axis, ex );
	var f = v.Select( q => new Vector2( Vector3.Dot( q - v[0], ex ), Vector3.Dot( q - v[0], ey ) ) ).ToArray();
	float Side( Vector2 a, Vector2 b, Vector2 c ) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
	bool crossed = false; for ( int i = 0; i < n && !crossed; i++ ) for ( int j = i + 2; j < n; j++ ) { if ( i == 0 && j == n - 1 ) continue; var (a, b, c, d) = (f[i], f[i + 1], f[j], f[(j + 1) % n]); if ( Side( a, b, c ) * Side( a, b, d ) < -1e-14f && Side( c, d, a ) * Side( c, d, b ) < -1e-14f ) { crossed = true; break; } }
	if ( !crossed && !bad ) return null;
	var outp = new List<(Vector3[], Vector2[])>(); void Add( params int[] k ) => outp.Add( (k.Select( i => v[i] ).ToArray(), k.Select( i => t[i] ).ToArray()) );
	if ( !crossed ) { if ( n != 4 ) { Add( Enumerable.Range( 0, n ).ToArray() ); return outp; } if ( Vector3.Dot( T( 0, 1, 2 ), T( 0, 2, 3 ) ) >= Vector3.Dot( T( 0, 1, 3 ), T( 1, 2, 3 ) ) ) { Add( 0, 1, 2 ); Add( 0, 2, 3 ); } else { Add( 0, 1, 3 ); Add( 1, 2, 3 ); } return outp; }
	var mid = f.Aggregate( Vector2.Zero, ( a, b ) => a + b ) / n; var o = Enumerable.Range( 0, n ).OrderBy( i => MathF.Atan2( f[i].y - mid.y, f[i].x - mid.x ) ).ToArray();
	for ( int i = 1; i + 1 < n; i++ ) { Add( o[0], o[i], o[i + 1] ); Add( o[0], o[i + 1], o[i] ); }
	return outp;
}
int faceTotal = 0;
MeshComponent Flush( string name, GameObject parent, bool solid = true, float smooth = 0, Color? tint = null, bool shadows = true )
{
	if ( faces.Count == 0 ) return null;
	var c = Vector3.Zero; foreach ( var f in faces ) c += f.p[0]; c /= faces.Count; c = new Vector3( MathF.Round( c.x ), MathF.Round( c.y ), MathF.Round( c.z ) );
	var go = new GameObject( false, name ); go.Parent = parent; go.WorldPosition = c * U; go.Tags.Add( "world" );
	var mesh = new PolygonMesh(); var weld = new Dictionary<(int, int, int), HalfEdgeMesh.VertexHandle>();
	foreach ( var (m, p, uv) in faces.SelectMany( q => Mend( q.p, q.uv ) is { } fixedUp ? fixedUp.Select( w => (q.m, w.p, w.uv) ) : new[] { q } ).ToArray() )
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

#line 1 "chk.cs"
var o = new List<string>(); const float F = 36.62f, G = 36.57f;
SceneTraceResult Bx( Vector3 s, Vector3 a, Vector3 b, bool doors = false ) { var h = s * U / 2; var t = scene.Trace.Box( new BBox( -h, h ), a * U, b * U ); return doors ? t.Run() : t.WithoutTags( "door" ).Run(); }
string D( SceneTraceResult r ) => r.StartedSolid ? "STARTSOLID " + r.GameObject?.Name : r.Hit ? $"hit {r.GameObject?.Name} at {r.EndPosition / U}" : "clear";
void Low( string n, float x0, float x1, float y0, float y1, float fl ) { float min = 99; Vector3 at = default; string who = ""; for ( float x = x0; x <= x1 + .01f; x += .5f ) for ( float y = y0; y <= y1 + .01f; y += .5f ) { var r = Bx( new( .4f, .4f, .1f ), new( x, y, fl + .2f ), new( x, y, fl + 12 ), true ); float z = r.StartedSolid ? 0 : r.Hit ? r.EndPosition.z / U - fl + .05f : 99; if ( z < min ) { min = z; at = new( x, y, 0 ); who = r.GameObject?.Name; } } o.Add( $"{n} min clear {min:0.00} at {at.x:0.0},{at.y:0.0} {who}" ); }
var man = new Vector3( .8f, .8f, 1.83f ); void Walk( string n, float ax, float ay, float bx, float by ) => o.Add( $"walk {n}: {D( Bx( man, new( ax, ay, F + 1 ), new( bx, by, F + 1 ) ) )}" );
for ( int k = 0; k < 6; k++ ) { float x = 466 + k * 10; Low( $"unit {k + 1} main", x + .6f, x + 5f, -311.3f, -299.0f, F ); Low( $"unit {k + 1} rear", x + .6f, x + 9.4f, -311.3f, -304.1f, F ); Walk( $"u{k + 1} front door", x + 6.5f, -296, x + 6.5f, -299.6f ); Walk( $"u{k + 1} office to shop", x + 6.72f, -300.6f, x + 6.72f, -303.5f ); Walk( $"u{k + 1} toilet", x + 7.0f, -302.57f, x + 8.6f, -302.57f ); o.Add( $"u{k + 1} van: " + D( Bx( new( 2.2f, 6, 3.4f ), new( x + 2.9f, -285, F + 1.85f ), new( x + 2.9f, -306, F + 1.85f ) ) ) ); }
Walk( "secret", 524.5f, -305.75f, 527.8f, -305.75f ); o.Add( "secret closed: " + D( Bx( man, new( 524.5f, -305.75f, F + 1 ), new( 527.8f, -305.75f, F + 1 ), true ) ) );
var lorry = new Vector3( 2.6f, 10, 3.9f ); o.Add( "warehouse N lorry: " + D( Bx( lorry, new( 553f, -262, F + 2.1f ), new( 553f, -291, F + 2.1f ) ) ) ); o.Add( "warehouse W lorry: " + D( Bx( new( 10, 2.6f, 3.9f ), new( 534f, -288.4f, F + 2.1f ), new( 552f, -288.4f, F + 2.1f ) ) ) ); Low( "warehouse", 542.2f, 563.8f, -302.2f, -273.9f, F ); 
Walk( "wh door W", 543.55f, -271, 543.55f, -275 );
foreach ( float s in new[] { 3.1f, 8.1f } ) o.Add( $"garage bay {s}: " + D( Bx( new( 2.1f, 4, 2.6f ), new( 489 + s, -217, F + 1.45f ), new( 489 + s, s < 5 ? -209 : -201, F + 1.45f ) ) ) ); Walk( "garage reception", 500.85f, -213, 500.85f, -209.5f ); Walk( "garage back", 500.97f, -207.5f, 500.97f, -204.3f ); Low( "garage bay 2", 495.4f, 498.8f, -209.9f, -199.2f, F );
foreach ( var (n, x) in new[] { ("way in W", 473f), ("way in E", 532f) } ) o.Add( n + ": " + D( Bx( lorry, new( x, -236, G + 2.2f ), new( x, -262, G + 2.2f ) ) ) ); o.Add( "court lorry: " + D( Bx( new( 10, 2.6f, 3.9f ), new( 468, -270, G + 2.1f ), new( 560, -270, G + 2.1f ) ) ) ); o.Add( "fuel lane: " + D( Bx( new( 2.6f, 6, 4.3f ), new( 474, -227.0f, G + 2.4f ), new( 474, -213, G + 2.4f ) ) ) ); foreach ( var (n, x) in new[] { ("fuel in", 467.5f), ("garage in", 504f) } ) o.Add( n + ": " + D( Bx( new( 2.6f, 6, 3.9f ), new( x, -236, G + 2.2f ), new( x, -228, G + 2.2f ) ) ) );
o.Add( "yard gate lorry: " + D( Bx( lorry, new( 527.4f, -237, G + 2.2f ), new( 527.4f, -205, G + 2.2f ) ) ) ); Low( "yard", 519, 561, -224, -200.6f, G );
foreach ( float y in new[] { -231f, -235f, -239f } ) o.Add( $"turning head {y}: " + D( Bx( new( 6, 2.4f, 2.6f ), new( 552, y, G + 1.6f ), new( 563.5f, y, G + 1.6f ) ) ) );
var rt = scene.GetAllObjects( true ).First( g => g.Name == "Works East" && g.Parent == scene ); var ms = rt.GetComponentsInChildren<ModelRenderer>().ToArray(); o.Add( $"error {ms.Count( m => m.Model is null || m.Model.IsError )} dev {ms.Count( m => m.Model.ResourcePath.Contains( "/dev/" ) || m.Model.ResourcePath.Contains( "_dev" ) )} oak {ms.Count( m => m.Model.ResourcePath.Contains( "tree_oak" ) )}" ); foreach ( var d in rt.GetComponentsInChildren<Sandbox.Mapping.Door>() ) if ( d.GetComponentsInChildren<MeshComponent>().Any( m => m.Static ) || !d.GetComponentsInChildren<MeshComponent>().Any() ) o.Add( "bad door " + d.GameObject.Name );
foreach ( var r0 in ms ) { var b = r0.Bounds; if ( b.Mins.z / U > F + .6f || r0.GameObject.Name.Contains( "weed" ) ) continue; var c = b.Center; var h = scene.Trace.Ray( new Vector3( c.x, c.y, b.Mins.z + 4 ), new Vector3( c.x, c.y, b.Mins.z - 60 ) ).IgnoreGameObject( r0.GameObject ).Run(); float gap = (b.Mins.z - h.EndPosition.z) / U; if ( !h.StartedSolid && gap > .06f ) o.Add( $"gap {gap:0.00} {System.IO.Path.GetFileName( r0.GameObject.Name )} {c / U}" ); }
return string.Join( "\n", o );
