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

#line 1 "dtc_walk.cs"
var log = new List<string>(); var ig = new List<GameObject>();
(Vector3 p, bool ok) Walk( string name, params (float x, float y, float z)[] w )
{
	var mins = new Vector3( -16, -16, 0 ); var maxs = new Vector3( 16, 16, 72 ); var box = new BBox( mins, maxs ); Vector3 P( (float x, float y, float z) q ) => new Vector3( q.x, q.y, q.z ) * U;
	SceneTraceResult T( Vector3 a, Vector3 b ) => scene.Trace.Box( box, a, b ).Run();
	var p = P( w[0] ) + Vector3.Up * 20; var d0 = T( p, p - Vector3.Up * 80 ); if ( d0.StartedSolid ) { log.Add( name + " START SOLID " + d0.GameObject?.Name + "/" + d0.GameObject?.Parent?.Name ); return (p, false); } p = d0.EndPosition + Vector3.Up * .1f;
	for ( int i = 1; i < w.Length; i++ )
	{
		var g = P( w[i] ); int n = 0, stuck = 0;
		while ( (g - p).WithZ( 0 ).Length > 3 && n++ < 3000 )
		{
			var d = (g - p).WithZ( 0 ); var step = d.Normal * MathF.Min( 4, d.Length ); var t = T( p, p + step ); Vector3 q = t.EndPosition;
			if ( t.Hit ) { var u = T( p, p + Vector3.Up * 18 ).EndPosition; var f = T( u, u + step ); q = f.EndPosition; if ( (q - p).WithZ( 0 ).Length < .5f ) { if ( stuck++ > 2 ) { log.Add( $"{name} seg{i} BLOCKED at {p.x / U:0.00},{p.y / U:0.00},{p.z / U:0.00} by {f.GameObject?.Name}/{f.GameObject?.Parent?.Name}" ); return (p, false); } } }
			var dn = T( q, q - Vector3.Up * 24 ); if ( !dn.Hit ) { log.Add( $"{name} seg{i} FALLS at {q.x / U:0.00},{q.y / U:0.00},{q.z / U:0.00}" ); return (q, false); } p = dn.EndPosition + Vector3.Up * .1f;
		}
		if ( MathF.Abs( p.z / U - w[i].z ) > .35f ) { log.Add( $"{name} seg{i} WRONG LEVEL {p.z / U:0.00} want {w[i].z}" ); return (p, false); }
	}
	log.Add( name + " ok" ); return (p, true);
}
const float S0 = 43.15f, F = 44.65f, L = 49.75f, G = 43.75f, cx = -374.5f, yc = -120.5f;
Walk( "main steps>rotunda>stair W>gallery", (cx, -150, S0), (cx, -139, F), (cx, -132.5f, F), (cx, -122, F), (cx, -110, F), (cx, -103, F + 2.55f), (cx - 3.6f, -103, F + 2.55f), (cx - 3.6f, -109.8f, L), (cx, -110.2f, L), (cx, -113.7f, L), (cx - 2.8f, -113.95f, L), (cx - 5.1f, -115.5f, L), (cx - 6.9f, yc, L), (cx - 5.1f, -125.5f, L), (cx - 2.8f, -127.05f, L), (cx, -126.9f, L), (cx, -132, L) );
Walk( "stair E", (cx, -110, F), (cx, -103, F + 2.55f), (cx + 3.6f, -103, F + 2.55f), (cx + 3.6f, -109.8f, L) );
Walk( "ramp", (-344.8f, -137.15f, S0), (-364.6f, -137.15f, F), (cx, -138, F) );
Walk( "civic ave door", (-339.5f, yc, S0), (-345, yc, F), (-362, yc, F), (-372, yc, F) );
Walk( "clerk", (-357, yc, F), (-357, -125.8f, F), (-345.1f, -126.3f, F), (-345.1f, -129.2f, F), (-360, -129.3f, F) );
Walk( "suite104", (-353, yc, F), (-353, -115, F), (-346, -109f, F), (-362, -109f, F) );
Walk( "council", (-378, yc, F), (-388, yc, F), (-393.6f, yc, F), (-395.6f, yc, F), (-395.6f, yc + 8f, F), (-403.6f, yc + 8f, F), (-403.6f, yc + 5.6f, F + .45f) );
Walk( "public gallery", (-381.4f, yc, L), (-387.2f, yc, L), (-387.8f, -112, L) );
Walk( "wc W", (cx, -110.4f, F), (cx - 7, -110.4f, F), (cx - 6.4f, -103.5f, F) ); Walk( "wc E", (cx, -110.4f, F), (cx + 8, -110.4f, F), (cx + 7.6f, -103.5f, F) );
Walk( "staff W up", (cx, -110.4f, L), (cx - 7, -110.4f, L) ); Walk( "staff E up", (cx, -110.4f, L), (cx + 7, -110.4f, L) );
Walk( "mayor", (-367.6f, yc, L), (-359, yc, L), (-359, -124.75f, L), (-355, -124.75f, L), (-352, -124.75f, L), (-350.6f, -126.4f, L) );
Walk( "committee", (-359.6f, yc, L), (-359.6f, -116.5f, L), (-362.6f, -116.8f, L), (-362.6f, -109, L) ); Walk( "suite204", (-349.5f, yc, L), (-349.5f, -114, L), (-346, -109, L) );
Walk( "court main", (-390, -178, S0), (-396, -178, G), (-400, -178, G), (-406, -181, G), (-406, -190, G), (-406.4f, -194.5f, G) );
Walk( "court ramp", (-396.7f, -164.5f, S0), (-396.7f, -174f, G) );
Walk( "bench", (-406.5f, -192f, G), (-409, -197.8f, G), (-412.4f, -198.4f, G), (-412.4f, -201.4f, G), (-410.7f, -201.4f, G + .25f), (-408.6f, -201.4f, G + .5f) );
Walk( "judge", (-412.5f, -199.1f, G), (-415.4f, -199.15f, G) ); Walk( "jury", (-412.5f, -189.4f, G), (-414.7f, -189.4f, G), (-414.7f, -185, G), (-416.8f, -185f, G), (-416.8f, -181.6f, G), (-412, -181.6f, G) );
Walk( "court wc", (-418, -181.5f, G), (-418f, -177, G) ); Walk( "court wc2", (-415.2f, -181.5f, G), (-415f, -177, G) );
Walk( "hall", (-409, -176, G), (-409, -165, G), (-409, -155, G), (-409, -146, 43.1f) );
// clear passage for a vehicle-sized box through the loading door
{ var b = new BBox( new Vector3( -88, -40, 0 ), new Vector3( 88, 40, 130 ) ); var t = scene.Trace.Box( b, new Vector3( -408.85f, -156, 43.85f ) * U, new Vector3( -408.85f, -153.2f, 43.85f ) * U ).Run(); log.Add( "vehicle door hit=" + t.Hit + " " + t.GameObject?.Name ); }
// build space emptiness and size
foreach ( var (n, a, c) in new[] { ("county hall", new Vector3( -419.1f, -172.7f, 43.97f ), new Vector3( -398.65f, -154.6f, 50.4f )), ("suite104", new Vector3( -363.95f, -117.4f, 44.85f ), new Vector3( -344.2f, -107.85f, 49.1f )), ("suite204", new Vector3( -354.95f, -117.4f, 49.95f ), new Vector3( -344.2f, -107.7f, 54.1f )) } ) { var h = (c - a) / 2 * U; var t = scene.Trace.Box( new BBox( -h, h ), (a + c) / 2 * U, (a + c) / 2 * U + Vector3.Up * .01f ).Run(); log.Add( $"{n} empty={!t.StartedSolid} {t.GameObject?.Name}/{t.GameObject?.Parent?.Name}" ); }
return string.Join( "\n", log );
