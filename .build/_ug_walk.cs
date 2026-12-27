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

#line 1 "ug_walk.cs"
var ugr = scene.Children.First( g => g.Name == "Underground Network" ); var o = new List<string>();
float M( float m ) => m * U;
var hull = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) );
SceneTraceResult Tr( Vector3 a, Vector3 b ) => scene.Trace.Box( hull, a, b ).IgnoreDynamic().Run();
string Nm( GameObject g ) => g is null ? "-" : (g.Parent?.Name + "/" + g.Name);
void Walk( string name, Vector3 start, params (float x, float y)[] w )
{
	var p = start * U; var d = Tr( p + Vector3.Up * 20, p - Vector3.Up * 60 ); if ( d.StartedSolid ) { o.Add( $"{name}: start solid {Nm( d.GameObject )}" ); return; } p = d.EndPosition + Vector3.Up * .1f; int blocks = 0; float minHead = 999; string headAt = ""; var foreign = new HashSet<string>();
	foreach ( var (x, y) in w )
	{
		int stuck = 0;
		for ( int k = 0; k < 2000; k++ )
		{
			var t = new Vector3( M( x ), M( y ), p.z ); var v = t - p; float len = v.Length; if ( len < 2 ) break; var step = v / len * MathF.Min( 6, len );
			var f = Tr( p, p + step ); if ( f.Hit ) { var up = Tr( p, p + Vector3.Up * 18 ).EndPosition; var f2 = Tr( up, up + step ); if ( (f2.EndPosition - p).WithZ( 0 ).Length > (f.EndPosition - p).WithZ( 0 ).Length ) f = f2; } var dn = Tr( f.EndPosition, f.EndPosition - Vector3.Up * 40 );
			if ( !dn.Hit ) { o.Add( $"{name}: FALL at {p / U}" ); return; }
			var gn = dn.GameObject; bool mine = false; for ( var q = gn; q is not null; q = q.Parent ) if ( q == ugr ) mine = true; if ( !mine && gn is not null ) foreign.Add( $"{gn.Name}@{(int)(p.x / U)},{(int)(p.y / U)}" );
			var np = dn.EndPosition + Vector3.Up * .1f; if ( (np - p).WithZ( 0 ).Length < 1 ) { if ( ++stuck > 1 ) { o.Add( $"{name}: BLOCKED at {p / U} toward {x},{y} by {Nm( f.GameObject )}" ); blocks++; p = new Vector3( M( x ), M( y ), p.z ); if ( blocks > 4 ) return; break; } } else stuck = 0; p = np;
			var h = scene.Trace.Ray( p + Vector3.Up * 40, p + Vector3.Up * 600 ).IgnoreDynamic().Run(); float hh = h.Hit ? (h.Distance + 40) / U : 99; if ( hh < minHead ) { minHead = hh; headAt = $"{p.x / U:0.0},{p.y / U:0.0} {Nm( h.GameObject )}"; }
		}
	}
	o.Add( $"{name}: end {p / U} blocks {blocks} min headroom {minHead:0.00} at {headAt}; other floors: {string.Join( " ", foreign.Take( 6 ) )}" );
}
(float, float)[] cs = { (-195.79f, -137), (-195.79f, -132.75f), (-194.21f, -132.75f), (-194.21f, -136.9f), (-195.79f, -136.9f), (-195.79f, -132.75f), (-194.21f, -132.75f), (-194.21f, -136.88f) }; (float, float)[] fs = { (235.0f, -100.88f), (236.24f, -100.88f), (236.24f, -96.75f), (234.66f, -96.75f), (234.66f, -100.9f), (236.24f, -100.9f), (236.24f, -96.75f), (234.66f, -96.75f), (234.66f, -100.9f) };
var main = new (float, float)[] { (-195, -143), (-195, -139) }.Concat( cs ).Concat( new (float, float)[] { (-190.5f, -136.7f), (-190.5f, -131.5f), (-190.5f, -136.2f), (-186, -136.8f), (-177.5f, -136.6f), (-169, -128.3f), (-160, -128), (-148, -128), (-138, -127.8f), (-122, -112.2f), (-112, -112), (-104, -111), (-97, -110), (-88, -109.8f), (-76, -102.2f), (-66, -102), (-54, -102.2f), (-43, -107.8f), (-29, -108), (-26.8f, -109.5f), (-26.6f, -114.2f), (-26.1f, -115.4f), (-24.5f, -115.4f), (-20.8f, -115.6f), (-17.6f, -118.2f), (-12, -118.4f), (-4, -118), (-12, -118.4f), (-17.6f, -118.2f), (-20.8f, -115.6f), (-24.5f, -115.4f), (-26.1f, -115.4f), (-26.6f, -113.6f), (-26.6f, -110), (-20.6f, -107.5f), (-20.3f, -104), (-10, -103.8f), (4, -92.2f), (16, -92), (22, -92), (24, -89.5f), (34, -88.8f), (35.3f, -84.3f), (35.8f, -82.65f), (38.6f, -82.65f), (38.6f, -80.2f), (38.6f, -82.65f), (35.8f, -82.65f), (35.3f, -84.3f), (34, -89), (36.5f, -94), (42, -94), (52, -94.2f), (63.5f, -101), (67.5f, -103.4f), (80, -104), (86.4f, -103.5f), (93, -101.5f), (102, -101.3f), (114, -90.3f), (124, -90), (129, -91), (134, -92.5f), (143, -92.7f), (155, -103.6f), (167, -104), (200, -108), (208.5f, -99), (222, -99), (229, -100.88f) } ).Concat( fs ).Concat( new (float, float)[] { (235, -103.5f), (235, -106.3f), (290.8f, -106.2f), (296, -109), (290, -113.5f), (212, -113.5f), (190, -110), (171, -119) } ).ToArray();
Walk( "forward", new( -195, -150, 43.6f ), main ); Walk( "back", new( 171, -119, 29.6f ), main.Reverse().Skip( 1 ).ToArray() ); Walk( "road", new( 296.5f, -152, 37.5f ), (296.5f, -122), (296.5f, -113), (292, -113.3f), (215, -113.3f) );
// sealing: rays in 60 directions from points through the network must hit my own geometry
int rays = 0, bad = 0; var seen = new HashSet<string>(); var rooms = new[] { (-193f, -139.7f, -186.2f, -133.9f, 36f, 39f), (-193, -133.2f, -186.2f, -128, 36, 39), (-159.8f, -133.3f, -148.2f, -122.7f, 35.4f, 39.4f), (-111.8f, -118.8f, -97.2f, -106.2f, 34.5f, 39.3f), (-65.8f, -104.8f, -61.7f, -99.2f, 33.7f, 38.3f), (-28.8f, -111.8f, -19.2f, -101.2f, 32.9f, 38.1f), (-28.2f, -116.4f, -25.6f, -112.8f, 32.9f, 35.6f), (-13.3f, -122.2f, -2.2f, -114.6f, 32.9f, 35.4f), (16.2f, -101.8f, 41.8f, -82.2f, 30.95f, 37f), (35.6f, -81.2f, 41.6f, -77, 30.85f, 33.5f), (80.2f, -109.8f, 92.8f, -98.7f, 31.15f, 35.9f), (124.2f, -95.8f, 133.8f, -85.2f, 30.45f, 34.5f), (167.2f, -121.8f, 210.8f, -95.2f, 29.5f, 36.6f), (214.2f, -104.4f, 230.8f, -94.2f, 29.5f, 33.4f), (-196.3f, -137.4f, -193.7f, -132.2f, 36, 42), (234.1f, -101.4f, 236.8f, -96.2f, 29.5f, 35.5f), (213, -115.9f, 243, -110.2f, 30, 33) };
void Star( Vector3 c, string tag ) { for ( int i = 0; i < 60; i++ ) { float z = 1 - (i + .5f) / 30, a = i * 2.39996f, q = MathF.Sqrt( 1 - z * z ); var h = scene.Trace.Ray( c * U, c * U + new Vector3( q * MathF.Cos( a ), q * MathF.Sin( a ), z ) * M( 90 ) ).IgnoreDynamic().Run(); rays++; bool mine = false; if ( h.Hit ) for ( var g = h.GameObject; g is not null; g = g.Parent ) if ( g == ugr ) mine = true; if ( !mine ) { bad++; if ( seen.Count < 25 ) seen.Add( $"{tag} {c} -> {(h.Hit ? Nm( h.GameObject ) + " " + h.HitPosition / U : "nothing")}" ); } } }
foreach ( var (x0, y0, x1, y1, z0, z1) in rooms ) for ( int i = 0; i < 4; i++ ) for ( int j = 0; j < 3; j++ ) Star( new( x0 + (x1 - x0) * (i + .5f) / 4, y0 + (y1 - y0) * (j + .5f) / 3, z0 + (z1 - z0) * (.3f + .4f * ((i + j) % 2)) ), "room" );
var line = new[] { (-184f, -136.8f, 36f), (-173, -132.4f, 35.7f), (-163, -128, 35.4f), (-145, -128, 35.4f), (-130, -120, 35), (-115, -112, 34.5f), (-94, -110, 34.4f), (-82, -106, 34.1f), (-69, -102, 33.7f), (-58, -102, 33.6f), (-48.5f, -105, 33.3f), (-33, -108, 33), (-22.7f, -115.5f, 32.9f), (-16, -118.4f, 32.9f), (-15, -104, 32.8f), (-3, -98, 32.5f), (12, -92, 32.1f), (46, -94, 32), (59, -99, 31.6f), (75, -104, 31.3f), (98, -101.5f, 31), (108, -95.7f, 30.8f), (120, -90, 30.5f), (138, -92.5f, 30.3f), (149, -98.2f, 29.9f), (163, -104, 29.6f) };
foreach ( var (x, y, z) in line ) Star( new( x, y, z + 1.5f ), "tunnel" );
o.Add( $"rays {rays} bad {bad}" ); o.AddRange( seen ); for ( float y = -178; y < -143; y += 3 ) { var h = scene.Trace.Ray( new Vector3( -195, y, 60 ) * U, new Vector3( -195, y, 40 ) * U ).Run(); o.Add( $"y {y} z {h.HitPosition.z / U:0.00} {Nm( h.GameObject )}" ); } return string.Join( "\n", o );
