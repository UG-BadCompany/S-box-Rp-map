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

#line 1 "walk1.cs"
var rt = scene.Children.First( g => g.Name == "Caves" ); var ter = scene.GetAllComponents<Terrain>().First().GameObject; bool skipT = false; var o = new List<string>();
bool Mine( GameObject g ) { for ( ; g is not null; g = g.Parent ) if ( g == rt ) return true; return false; } string Nm( GameObject g ) => g is null ? "-" : g.Parent?.Name + "/" + g.Name;
SceneTrace T( SceneTrace t ) { t = t.IgnoreDynamic(); return skipT ? t.IgnoreGameObject( ter ) : t; }
var hull = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) );
SceneTraceResult Tr( Vector3 a, Vector3 b ) => T( scene.Trace.Box( hull, a, b ) ).Run();
var file = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/cave_paths.json" ); using var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( file ) );
void Walk( string name, List<Vector3> w )
{
	var p = (w[0] + Vector3.Up * .3f) * U; var d0 = Tr( p + Vector3.Up * 30, p - Vector3.Up * 80 ); if ( d0.StartedSolid ) { o.Add( $"{name}: start solid" ); return; } p = d0.EndPosition + Vector3.Up * .1f; int blocks = 0; float minHead = 99, minWide = 99, steep = 0; string ha = "", wa = "", sa = ""; var other = new HashSet<string>();
	foreach ( var q in w )
	{
		int stuck = 0; for ( int k = 0; k < 400; k++ )
		{
			var t = (q * U).WithZ( p.z ); var v = t - p; float len = v.Length; if ( len < 3 ) break; var step = v / len * MathF.Min( 6, len );
			var f = Tr( p, p + step ); if ( f.Hit ) { var up = Tr( p, p + Vector3.Up * 18 ).EndPosition; var f2 = Tr( up, up + step ); if ( (f2.EndPosition - p).WithZ( 0 ).Length > (f.EndPosition - p).WithZ( 0 ).Length ) f = f2; }
			var dn = Tr( f.EndPosition, f.EndPosition - Vector3.Up * 60 ); if ( !dn.Hit ) { o.Add( $"{name}: FALL at {p / U}" ); return; } if ( !Mine( dn.GameObject ) ) other.Add( Nm( dn.GameObject ) );
			float ang = MathF.Acos( Math.Clamp( dn.Normal.z, -1, 1 ) ) * 57.3f; if ( ang > steep && dn.Distance > .2f ) { steep = ang; sa = $"{dn.EndPosition / U}"; }
			var np = dn.EndPosition + Vector3.Up * .1f; if ( (np - p).WithZ( 0 ).Length < 1 ) { if ( ++stuck > 1 ) { o.Add( $"{name}: BLOCKED at {p / U} toward {q} by {Nm( f.GameObject )}" ); blocks++; p = (q + Vector3.Up * .4f) * U; if ( blocks > 5 ) return; break; } } else stuck = 0; p = np;
		}
		var e = p + Vector3.Up * 45; var h = T( scene.Trace.Ray( e, e + Vector3.Up * 900 ) ).Run(); if ( h.Hit && (h.Distance + 45) / U < minHead ) { minHead = (h.Distance + 45) / U; ha = $"{p / U}"; }
		float wide = 99; for ( int a = 0; a < 12; a++ ) { var dir = Rotation.FromYaw( a * 15 ).Forward; float L( Vector3 dd ) { var r = T( scene.Trace.Ray( e, e + dd * 900 ) ).Run(); return r.Hit ? r.Distance : 900; } wide = MathF.Min( wide, (L( dir ) + L( -dir )) / U ); } if ( wide < minWide ) { minWide = wide; wa = $"{p / U}"; }
	}
	o.Add( $"{name}: reached {p / U}, blocks {blocks}, headroom {minHead:0.00} at {ha}, width {minWide:0.00} at {wa}, steepest floor {steep:0} at {sa}, other floors {string.Join( ",", other )}" );
}
int leaks = 0, rays = 0, bad = 0, sky = 0, terr = 0; var seen = new List<string>();
foreach ( var e in doc.RootElement.EnumerateArray() )
{
	var pts = e.GetProperty( "pts" ).EnumerateArray().Select( q => new Vector3( q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle() ) ).ToList(); var n = e.GetProperty( "name" ).GetString(); Walk( n + " in", pts ); pts.Reverse(); Walk( n + " out", pts );
	foreach ( var q in pts ) { if ( Ground( q.x, q.y ) < q.z + 3.5f ) continue; for ( int i = 0; i < 150; i++ ) { float z = 1 - (i + .5f) / 75, a = i * 2.39996f, r = MathF.Sqrt( 1 - z * z ); var at = (q + Vector3.Up * 1.4f) * U; var h = T( scene.Trace.Ray( at, at + new Vector3( r * MathF.Cos( a ), r * MathF.Sin( a ), z ) * 6000 ) ).Run(); rays++;
		if ( h.Hit && Mine( h.GameObject ) ) { if ( Vector3.Dot( h.Normal, h.Direction ) > 0 ) { bad++; if ( seen.Count < 12 ) seen.Add( $"backface {n} {q} -> {h.HitPosition / U}" ); } continue; }
		if ( !h.Hit ) { sky++; var hd = new Vector3( r * MathF.Cos( a ), r * MathF.Sin( a ), z ); bool viaMouth = new[] { new Vector3( -380, -1044, 11 ), new Vector3( -361, -920.7f, 34 ), new Vector3( -167, -672.5f, 61 ), new Vector3( -203.2f, -702.5f, 48.5f ), new Vector3( 455, 542, 111 ) }.Any( m => { var c = m - at / U; float s = MathF.Max( 0, Vector3.Dot( c, hd ) ); return (c - hd * s).Length < 6; } ); if ( !viaMouth ) leaks++; if ( seen.Count < 12 && !viaMouth ) seen.Add( $"open {n} {q} dir {r * MathF.Cos( a ):0.0},{r * MathF.Sin( a ):0.0},{z:0.0}" ); } else { terr++; if ( h.GameObject == ter && Ground( h.HitPosition.x / U, h.HitPosition.y / U ) > 0 && Vector3.Dot( h.Normal, h.Direction ) > 0 || h.GameObject != ter ) { bad++; if ( seen.Count < 12 ) seen.Add( $"{Nm( h.GameObject )} {n} {q} -> {h.HitPosition / U}" ); } } } }
}
o.Add( $"rays {rays}: bad {bad}, out of the mouths {sky} to sky, {terr} to terrain or others; leaks away from a mouth {leaks}" ); o.AddRange( seen ); return string.Join( "\n", o );

