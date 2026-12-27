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

#line 1 "dta_walk.cs"
var log = new List<string>(); int bad = 0;
void Walk( string name, float X, float Y, float yaw, float z, float w, float h, float lift, params (float x, float y)[] pts )
{
	float r = yaw * MathF.PI / 180, c = MathF.Cos( r ), s = MathF.Sin( r ); Vector3 T( (float x, float y) p, float zz ) => new( X + p.x * c - p.y * s, Y + p.x * s + p.y * c, zz ); var box = new BBox( new Vector3( -w / 2, -w / 2, 0 ) * U, new Vector3( w / 2, w / 2, h ) * U );
	SceneTraceResult Tr( Vector3 a, Vector3 b ) => scene.Trace.Box( box, a * U, b * U ).WithoutTags( "doorleaf" ).Run();
	var p = T( pts[0], z ); var d0 = Tr( p + Vector3.Up * lift, p - Vector3.Up * 1f ); p = d0.EndPosition / U; var zs = new List<string> { $"{p.z:0.00}" };
	for ( int i = 1; i < pts.Length; i++ )
	{
		var goal = T( pts[i], p.z ); int guard = 0; while ( (goal - p).WithZ( 0 ).Length > .03f && guard++ < 1500 )
		{
			var dir = (goal - p).WithZ( 0 ); var step = dir.Normal * MathF.Min( .12f, dir.Length ); var up = Tr( p + Vector3.Up * .02f, p + Vector3.Up * lift ).EndPosition / U; var f = Tr( up, up + step ); if ( f.StartedSolid || f.Fraction < .3f ) { log.Add( $"BLOCKED {name} leg {i} at {p.x:0.0},{p.y:0.0},{p.z:0.00} by {f.GameObject?.Name} / {f.GameObject?.Parent?.Name}" ); bad++; return; }
			var q = f.EndPosition / U; p = Tr( q, q - Vector3.Up * (lift + .5f) ).EndPosition / U;
		}
		zs.Add( $"{p.z:0.00}" );
	}
	log.Add( $"ok {name}: " + string.Join( " ", zs ) );
}
(float, float)[] Up( int n, float xa, float xb, float y0, float y1, params (float, float)[] tail ) => Enumerable.Repeat( new[] { (xa, y0), (xa, y1), (xb, y1), (xb, y0) }, n ).SelectMany( q => q ).Concat( tail ).ToArray();
const float pw = .8f, ph = 1.83f, lf = .3f;
foreach ( var (nm, x, y, yaw, n, st) in new[] { ("Suds stair", -504.5f, -299.5f, 180f, 4, 0), ("12 Market", -493.5f, -301.7f, 180f, 4, 1), ("14 Market", -482.5f, -301.7f, 180f, 4, 1), ("Grocery stair", -404.5f, -299.5f, 180f, 4, 0), ("22 Market", -393.5f, -301.7f, 180f, 4, 1), ("24 Market", -382.5f, -301.7f, 180f, 4, 1), ("26 Market", -371.5f, -301.7f, 180f, 5, 1), ("3 Granite", -356.1f, -380.5f, 0f, 3, 0) } )
{
	Walk( nm + " to roof", x, y, yaw, 43.2f, pw, ph, lf, new[] { (1.75f, -3f), (1.75f, 5f) }.Concat( Up( n, 1.0f, 2.45f, 6.85f, 10.8f, (1.75f, 6.8f), (1.75f, 4f) ) ).ToArray() );
	if ( st == 1 ) Walk( nm + " ground flats", x, y, yaw, 43.2f, pw, ph, lf, (1.75f, -3f), (1.75f, 2.4f), (5f, 2.4f), (1.75f, 2.4f), (1.75f, 6.85f), (5f, 6.85f), (5.6f, 13f), (4.05f, 13f), (4.05f, 15f) ); else Walk( nm + " shop", x, y, yaw, 43.2f, pw, ph, lf, (9.45f, -2f), (9.45f, 3.2f), (nm.StartsWith( "S" ) ? 6.2f : 9.95f, 3.3f), (nm.StartsWith( "S" ) ? 6.2f : 9.95f, 10.1f), (6.4f, 10.2f), (6.4f, 13.5f), (10f, 14f), (10f, 19.5f) );
	Walk( nm + " first floor flats", x, y, yaw, 43.2f, pw, ph, lf, new[] { (1.75f, -3f), (1.75f, 5f) }.Concat( Up( 1, 1.0f, 2.45f, 6.85f, 10.8f, (1.7f, 6.85f), (1.7f, 5.1f), (4.3f, 5.0f), (5.5f, 2.6f), (4.3f, 5.0f), (1.7f, 5.1f), (1.7f, 6.85f), (4.2f, 6.85f), (4.2f, 12.75f), (2.2f, 12.75f) ) ).ToArray() );
}
foreach ( var (nm, x, y, yaw, c, n, bal) in new[] { ("Court A", -489.5f, -380.5f, 90f, 11.5f, 4, false), ("Court D", -465.5f, -357.5f, -90f, 11.5f, 4, false), ("Court B", -501.5f, -357.5f, 0f, 16f, 4, false), ("Court C", -477.5f, -357.5f, 0f, 8f, 4, false), ("21 Mill", -520.5f, -340.5f, -90f, 10f, 3, true), ("23 Mill", -520.5f, -360.5f, -90f, 10f, 3, true), ("41 Granite", -420.5f, -380.5f, 0f, 10f, 4, true), ("43 Granite", -400.5f, -380.5f, 0f, 10f, 4, true), ("45 Granite", -380.5f, -380.5f, 0f, 10f, 4, true) } )
{
	Walk( nm + " to roof", x, y, yaw, 43.2f, pw, ph, lf, new[] { (c, -1.8f), (c, 1f) }.Concat( Up( n, c - .75f, c + .75f, 1.0f, 4.9f, (c, 1f), (c, -.0f) ) ).Take( 2 + 4 * n + 1 ).ToArray() );
	Walk( nm + " flats", x, y, yaw, 43.2f, pw, ph, lf, new[] { (c, -1.8f), (c, 1f) }.Concat( Up( 1, c - .75f, c + .75f, 1.0f, 4.9f, (c, 1.05f), (c + 2.82f, 1.05f), (c + 2.82f, 4f), (c + 2.82f, 1.05f), (c - 2.82f, 1.05f), (c - 2.82f, 4f) ) ).ToArray() );
	if ( bal ) Walk( nm + " balcony", x, y, yaw, 43.2f, pw, ph, lf, new[] { (c, -1.8f), (c, 1f) }.Concat( Up( 1, c - .75f, c + .75f, 1.0f, 4.9f, (c, 1.05f), (c + 3.4f, 1.05f), (c + 3.4f, -.9f) ) ).ToArray() );
}
Walk( "Loft to roof", -439.5f, -299.5f, 180, 43.2f, pw, ph, lf, new[] { (19f, -2f), (19f, 14f) }.Concat( Up( 5, 18.25f, 19.75f, 15.25f, 20.6f, (19f, 15.25f), (19f, 13f) ) ).ToArray() );
Walk( "Loft units", -439.5f, -299.5f, 180, 43.2f, pw, ph, lf, new[] { (19f, -2f), (19f, 14f) }.Concat( Up( 2, 18.25f, 19.75f, 15.25f, 20.6f, (19f, 15.25f), (22f, 15.25f), (22f, 16.4f), (24.2f, 16.4f), (24.2f, 18.9f), (22.4f, 18.9f), (24.2f, 18.9f), (24.2f, 15.6f), (19f, 15.3f), (15f, 15.3f) ) ).ToArray() );
Walk( "Loft loading van", -439.5f, -299.5f, 180, 43.2f, 2.0f, 2.3f, .2f, (8.2f, 25f), (8.2f, 12f) );
Walk( "Loft loading van B", -439.5f, -299.5f, 180, 43.2f, 2.0f, 2.3f, .2f, (29.83f, 25f), (29.83f, 12f) );
Walk( "Marlowe to roof", -340.1f, -299.5f, 180, 43.2f, pw, ph, lf, new[] { (12.4f, -2f), (12.4f, 9f), (13f, 12.2f) }.Concat( Up( 10, 12.25f, 13.75f, 12.25f, 16.55f, (13f, 12.25f), (13f, 7f) ) ).ToArray() );
Walk( "Marlowe flats 5F", -340.1f, -299.5f, 180, 43.2f, pw, ph, lf, new[] { (12.4f, -2f), (12.4f, 9f), (13f, 12.2f) }.Concat( Up( 4, 12.25f, 13.75f, 12.25f, 16.55f, (13f, 12.25f), (13f, 10.6f), (9.4f, 10.6f), (9.4f, 8f), (8.4f, 6.4f), (6.7f, 6.4f), (6.7f, 7.7f), (6.7f, 6.2f), (2.95f, 5.8f), (2.95f, 4.2f), (2.95f, 5.8f), (9.4f, 6.5f), (9.4f, 10.6f), (6.5f, 10.7f), (6.5f, 15f), (6.5f, 10.7f), (16.6f, 10.6f), (16.6f, 8f), (16.6f, 10.6f), (19.5f, 10.7f), (19.5f, 14f) ) ).ToArray() );
Walk( "Parkade SW stair", 0, 0, 0, 43.2f, pw, ph, lf, new[] { (-315.17f, -382f), (-315.17f, -378.8f) }.Concat( Enumerable.Repeat( new[] { (-315.17f, -379.5f), (-319.0f, -379.5f), (-319.0f, -378.0f), (-315.17f, -378.0f) }, 4 ).SelectMany( q => q ) ).Concat( new[] { (-315.17f, -378.8f), (-312f, -378.8f) } ).ToArray() );
Walk( "Parkade SE stair", 0, 0, 0, 43.2f, pw, ph, lf, new[] { (-282.43f, -382f), (-282.43f, -378.8f) }.Concat( Enumerable.Repeat( new[] { (-282.43f, -378.0f), (-278.6f, -378.0f), (-278.6f, -379.5f), (-282.43f, -379.5f) }, 4 ).SelectMany( q => q ) ).Concat( new[] { (-282.43f, -378.8f), (-285f, -378.8f) } ).ToArray() );
var car = new List<(float, float)> { (-324f, -333.9f), (-316f, -333.9f), (-290f, -333.5f) }; for ( int k = 0; k < 4; k++ ) car.AddRange( new[] { (-282f, -335f), (-282f, -345f), (-282f, -368f), (-282f, -373f), (-294.5f, -373f), (-294.5f, -334f) } ); Walk( "CAR 2.0 m box, street to roof", 0, 0, 0, 43.1f, 2.0f, 2.1f, .16f, car.ToArray() );
Walk( "Site stair", 0, 0, 0, 43.2f, pw, ph, lf, new[] { (-296f, -297f), (-296f, -319f), (-275f, -319f), (-271f, -341f), (-256f, -340f), (-256f, -328.4f), (-254.75f, -328.2f) }.Concat( Enumerable.Repeat( new[] { (-254.75f, -326.6f), (-254.75f, -322.35f), (-253.2f, -322.35f), (-253.2f, -326.6f) }, 4 ).SelectMany( q => q ) ).Concat( new[] { (-254f, -330f) } ).ToArray() );
Walk( "Site cabins stair", 0, 0, 0, 43.2f, pw, ph, lf, (-299f, -322.5f), (-307.6f, -322.5f), (-317f, -322.5f) ); Walk( "Site truck N gate", 0, 0, 0, 43.1f, 2.6f, 3.2f, .16f, (-296f, -293f), (-296f, -319f), (-275f, -319f) ); Walk( "Site truck S gate", 0, 0, 0, 43.1f, 2.6f, 3.2f, .16f, (-256f, -386f), (-256f, -350f) );
Walk( "C1 alley van", 0, 0, 0, 43.1f, 2.1f, 2.3f, .16f, (-480f, -300.5f), (-480f, -324.5f), (-514f, -324.5f), (-526f, -324.5f) ); Walk( "C2 alley van", 0, 0, 0, 43.1f, 2.1f, 2.3f, .16f, (-368.8f, -296f), (-368.8f, -326f), (-336f, -328.5f) ); Walk( "C2 Granite lane", 0, 0, 0, 43.1f, 2.1f, 2.3f, .16f, (-358.3f, -386f), (-358.3f, -330f), (-424f, -327.5f) ); Walk( "Lock-up", 0, 0, 0, 43.1f, 2.0f, 2.1f, .16f, (-394.8f, -334f), (-394.8f, -345f) ); Walk( "Playground gate", 0, 0, 0, 43.1f, pw, ph, lf, (-486.4f, -326f), (-486.4f, -331f) ); Walk( "Court gate", 0, 0, 0, 43.1f, pw, ph, lf, (-477.5f, -384f), (-477.5f, -370f) );
// clear height above every deck route and ramp
float min = 9; for ( float y = -379; y < -328; y += .5f ) foreach ( float x in new[] { -311.2f, -294.5f, -283.5f, -280f } ) for ( int k = 0; k < 4; k++ ) { var a = new Vector3( x, y, 43.17f + k * 3.1f + 1.6f ); var dn = scene.Trace.Ray( a * U, (a - Vector3.Up * 3) * U ).Run(); var up = scene.Trace.Ray( a * U, (a + Vector3.Up * 6) * U ).Run(); if ( !dn.Hit || !up.Hit ) continue; float h = (up.EndPosition.z - dn.EndPosition.z) / U; if ( h < min && h > .7f && !(x < -285 ? false : y < -376.5f) ) min = h; }
log.Add( $"bad {bad}, lowest parkade clearance {min:0.00} m" ); return log;
