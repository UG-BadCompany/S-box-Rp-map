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

#line 1 "go.cs"
var rt = scene.GetAllObjects( true ).First( g => g.Name == "Copperhead Mine" && g.Parent == scene ); var hull = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 60 ) ); var res = new List<string>();
void Go( string id, params Vector3[] w )
{
	Vector3? c = null; int n = 0; for ( int k = 0; k + 1 < w.Length; k++ ) { int m = (int)MathF.Ceiling( (w[k + 1] - w[k]).WithZ( 0 ).Length / .28f ); for ( int i = 0; i <= m; i++ ) { var q = w[k] + (w[k + 1] - w[k]) * (i / (float)m); var g = scene.Trace.Box( hull, q * U + Vector3.Up * 20, q * U - Vector3.Up * 30 ).Run(); if ( g.StartedSolid || !g.Hit ) { res.Add( $"{id} {(g.Hit ? "solid " + g.GameObject?.Name : "no floor")} {q}" ); return; } if ( c is Vector3 a ) { float z = MathF.Max( a.z, g.EndPosition.z ) + 1; var t = scene.Trace.Box( hull, a.WithZ( z ), g.EndPosition.WithZ( z ) ).Run(); if ( t.Hit || g.EndPosition.z - a.z > 18 ) { res.Add( $"{id} blocked {q} {t.GameObject?.Name} step {g.EndPosition.z - a.z:0}" ); return; } } c = g.EndPosition; n++; } } res.Add( $"{id} clear, {n} steps" );
}
float Mx( float x, float y, float rx, float ry ) { float m = -99; for ( int i = -3; i <= 3; i++ ) for ( int j = -3; j <= 3; j++ ) m = MathF.Max( m, Ground( x + rx * i / 3, y + ry * j / 3 ) ); return m; } float wz = Mx( -861, -922, 4.4f, 3.4f ) + .17f, oz = Mx( -797.5f, -903, 2.9f, 2.4f ) + .15f;
Go( "ledge and stair", new Vector3( -703, -950.5f, 66 ), new Vector3( -698, -948.6f, 66 ), new Vector3( -696.9f, -948.6f, 66 ), new Vector3( -685.5f, -948.6f, 57.5f ), new Vector3( -684, -950, 57.5f ) );
Go( "stair up", new Vector3( -684, -948.6f, 57.5f ), new Vector3( -685.5f, -948.6f, 57.5f ), new Vector3( -696.9f, -948.6f, 66 ), new Vector3( -699, -949, 66 ) );
Go( "walkway", new Vector3( -659.5f, -970.7f, 57.6f ), new Vector3( -656.6f, -968.2f, 57.6f ), new Vector3( -653, -953.8f, 57.6f ) );
Go( "pool to vault", new Vector3( -649.5f, -965.5f, 56.4f ), new Vector3( -646.8f, -966.2f, 56.9f ), new Vector3( -642.5f, -969.3f, 57.3f ), new Vector3( -637, -969f, 57.5f ), new Vector3( -634.6f, -966.4f, 57.5f ), new Vector3( -632.8f, -963.6f, 57.5f ), new Vector3( -631, -961.5f, 57.5f ) );
Go( "winding house", new Vector3( -858.4f, -914.5f, Ground( -858.4f, -914.5f ) ), new Vector3( -858.4f, -916.8f, Ground( -858.4f, -916.8f ) ), new Vector3( -858.4f, -918.4f, wz ), new Vector3( -858.4f, -919.2f, wz ) ); Go( "assay office", new Vector3( -805, -903, Ground( -805, -903 ) ), new Vector3( -802, -903, oz ), new Vector3( -797.8f, -902.9f, oz ) );
var ts = scene.Trace.Box( new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 60 ) ), new Vector3( -842.6f, -922, 65.6f ) * U, new Vector3( -842.6f, -922, 58 ) * U ).Run(); res.Add( "shaft drop " + (ts.Hit ? ts.GameObject?.Name + " " + ts.EndPosition / U : "clear") );
var bad = rt.GetAllObjects( true ).SelectMany( g => g.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelf ) ).Select( m => m.Model?.ResourcePath ?? "null" ).Distinct().Where( p => p.Contains( "/dev/" ) || p.Contains( "_dev" ) || p.Contains( "error" ) || p == "null" ).ToArray();
return new { res, bad };
