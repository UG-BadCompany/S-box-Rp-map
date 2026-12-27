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

#line 1 "dt_walk3.cs"
// Downtown agent only. Player-sized hull (0.81 m square, 1.83 m tall) walked along routes with 0.45 m step-up. Read-only traces.
var outp = new List<string>(); var half = 16f; float tall = 72, stepUp = 18;
void Walk( string name, params (float x, float y, float z)[] pts )
{
	var p = new Vector3( pts[0].x, pts[0].y, pts[0].z ) * U + Vector3.Up * 6; string res = "ok";
	SceneTraceResult T( Vector3 a, Vector3 b ) => scene.Trace.Box( new BBox( new Vector3( -half, -half, 0 ), new Vector3( half, half, tall ) ), a, b ).UseHitPosition( true ).Run();
	for ( int i = 1; i < pts.Length && res == "ok"; i++ )
	{
		var goal = new Vector3( pts[i].x, pts[i].y, 0 ) * U; int guard = 0;
		while ( (goal - p).WithZ( 0 ).Length > 3 )
		{
			if ( guard++ > 3000 ) { res = "guard"; break; }
			var d = (goal - p).WithZ( 0 ); d = d.Normal * MathF.Min( 3, d.Length ); var up = T( p, p + Vector3.Up * stepUp ).EndPosition; var f = T( up, up + d );
			if ( f.StartedSolid || f.Fraction < .9f ) { res = $"BLOCKED leg {i} at {(p.x / U):0.00},{(p.y / U):0.00},{(p.z / U):0.00} by {f.GameObject?.Name}/{f.GameObject?.Parent?.Name} solid={f.StartedSolid}"; break; }
			var dn = T( f.EndPosition, f.EndPosition - Vector3.Up * 60 ); if ( !dn.Hit ) { res = $"NO FLOOR at {(p.x / U):0.00},{(p.y / U):0.00}"; break; } p = dn.EndPosition + Vector3.Up * .1f;
		}
	}
	outp.Add( $"{name}: {res} end {(p.x / U):0.0},{(p.y / U):0.0},{(p.z / U):0.00}" );
}
Walk( "cafe door to kitchen to alley", (-321.5f, -178f, 43.2f), (-318.2f, -174.7f, 0), (-316.6f, -173f, 0), (-316f, -168.4f, 0), (-311.7f, -167.6f, 0), (-309.75f, -166.8f, 0), (-309.75f, -162f, 0), (-311.6f, -160.2f, 0), (-311.6f, -154f, 0) );
Walk( "small shop to store", (-305.2f, -178.5f, 43.2f), (-305.2f, -170f, 0), (-303.9f, -163.5f, 0), (-303.9f, -159.5f, 0) );
Walk( "unit 1 through to loading door", (-280.5f, -176f, 43.1f), (-278.9f, -174.5f, 0), (-278.9f, -170f, 0), (-278.9f, -160f, 0), (-274.5f, -158f, 0), (-274.5f, -151f, 0) );
Walk( "unit 1 washroom", (-278.9f, -160f, 43.1f), (-287f, -155.8f, 0), (-289.8f, -155.8f, 0) );
Walk( "stairs street to roof", (-290.05f, -176f, 43.1f), (-290.05f, -172f, 0), (-290.87f, -170.2f, 0), (-290.87f, -165.7f, 0), (-289.02f, -165.7f, 0), (-289.02f, -170.3f, 0), (-290.87f, -170.5f, 0), (-290.87f, -165.7f, 0), (-289.02f, -165.7f, 0), (-289.02f, -170.3f, 0), (-290.87f, -170.5f, 0), (-290.87f, -165.7f, 0), (-289.02f, -165.7f, 0), (-289.02f, -170.8f, 0), (-284.6f, -170.8f, 0), (-284.6f, -163f, 0), (-272f, -163f, 0) );
Walk( "second floor door", (-290f, -171.85f, 47.3f), (-284f, -171.85f, 0), (-284f, -161.8f, 0), (-290f, -161.8f, 0) );
Walk( "third floor door", (-290f, -171.85f, 50.6f), (-284f, -171.85f, 0), (-284f, -161.8f, 0), (-290f, -161.8f, 0) );
Walk( "alley to yard and lane", (-322f, -152.5f, 43.1f), (-296.5f, -150.5f, 0), (-296.5f, -130f, 0), (-296.5f, -150.5f, 0), (-266.8f, -150.5f, 0), (-266.8f, -178f, 0) );
Walk( "pavement", (-322.2f, -140f, 43.2f), (-321.2f, -175f, 0), (-317f, -178.2f, 0), (-300f, -177.0f, 0), (-268f, -175.3f, 0), (-242f, -174f, 0) );
Walk( "theatre street to lobby to hall to stage", (-235.5f, -159.1f, 43.3f), (-242.5f, -159.1f, 0), (-242.5f, -164.6f, 0), (-249f, -164.6f, 0), (-251f, -156f, 0), (-251f, -150.5f, 0) );
Walk( "theatre loading door to lane", (-255f, -166f, 43.3f), (-266.5f, -166f, 0), (-266.5f, -150.5f, 0) );
Walk( "motor works bay 2 and office", (-235f, -134.2f, 43.3f), (-250f, -134.2f, 0), (-250f, -146f, 0), (-240f, -146f, 0) );
Walk( "motor works office street door", (-235.5f, -143.54f, 43.3f), (-239f, -143.54f, 0) );
Walk( "canal house east door, stair to first floor", (-235f, -112.75f, 43.3f), (-242f, -112.75f, 0), (-248f, -115f, 0), (-254f, -123.85f, 0), (-258.75f, -123.85f, 0), (-258.75f, -118f, 0), (-256.95f, -118f, 0), (-256.95f, -122.3f, 0), (-258f, -123.85f, 0), (-253.5f, -123.85f, 0), (-248f, -114f, 0), (-248f, -101f, 0), (-240f, -101f, 0) );
Walk( "canal house north door", (-248.65f, -97.5f, 43.3f), (-248.65f, -105f, 0) );
Walk( "market hall through, street to alley", (-276f, -97f, 43.3f), (-276f, -120f, 0), (-281f, -140f, 0), (-281f, -150.5f, 0) );
Walk( "market hall side door", (-270.75f, -97.5f, 43.3f), (-270.75f, -103f, 0) );
Walk( "unit 3 street to car park", (-322f, -105.4f, 43.3f), (-315f, -105.4f, 0), (-315f, -120f, 0), (-313.3f, -122f, 0), (-313.3f, -130f, 0), (-296.5f, -142f, 0), (-296.5f, -151f, 0) );
Walk( "unit 4", (-297.1f, -97.5f, 43.3f), (-297.1f, -108f, 0) );
Walk( "residents hall", (-304.5f, -97.5f, 43.3f), (-304.5f, -110f, 0) );
Walk( "motor works rear door shut check", (-262f, -145.7f, 43.2f), (-261f, -145.7f, 0) ); Walk( "theatre stage steps east door", (-243f, -153.6f, 43.3f), (-248f, -153.6f, 0) );
half = 40; tall = 88; stepUp = 9;
Walk( "VEHICLE alley from Civic to lane to Foundry", (-330f, -152.4f, 43.2f), (-297f, -150.4f, 0), (-284f, -150.4f, 0), (-266.8f, -147.5f, 0), (-266.8f, -180f, 0) );
Walk( "VEHICLE alley to car park", (-296.5f, -150.5f, 43.2f), (-296.5f, -133f, 0), (-313.3f, -133f, 0), (-313.3f, -118f, 0) );
Walk( "VEHICLE hall alley door to Canal", (-281f, -149f, 43.2f), (-281f, -120f, 0), (-276f, -110f, 0), (-276f, -92f, 0) );
Walk( "VEHICLE unit 1 loading", (-274.5f, -150f, 43.2f), (-274.5f, -158f, 0) );
Walk( "VEHICLE theatre loading", (-267f, -166f, 43.2f), (-255f, -166f, 0) );
foreach ( float y in new[] { -139.5f, -134.2f, -128.9f } ) Walk( $"VEHICLE motor bay y {y}", (-231f, y, 43.2f), (-248f, y, 0) );
// pavement scan: steps and holes between neighbouring samples, and layers closer than 4 mm
Vector3 M( float x, float y, float z ) => new Vector3( x, y, z ) * U; var bad = new List<string>(); int n2 = 0;
void Scan( string nm, float x0, float x1, float y0, float y1 )
{
	int steps = 0, thin = 0, terr = 0; string where = ""; for ( float x = x0; x <= x1; x += .2f ) { float last = float.NaN; string ln = ""; for ( float y = y0; y <= y1; y += .1f ) { n2++; var h = scene.Trace.Ray( M( x, y, 43.9f ), M( x, y, 42.4f ) ).Run(); if ( !h.Hit ) { last = float.NaN; continue; } float z = h.HitPosition.z / U; if ( h.StartedSolid ) { last = float.NaN; continue; } if ( h.GameObject?.Name == "Ironvale Terrain" ) { terr++; if ( where.Length < 160 ) where += $" terrain {x:0.0},{y:0.0}"; } if ( !float.IsNaN( last ) && !ln.Contains( "surface" ) && MathF.Abs( z - last ) > .04f && z < 43.4f && last < 43.4f ) { steps++; if ( where.Length < 260 ) where += $" [{x:0.0},{y:0.0} {last:0.00}>{z:0.00} {h.GameObject?.Name}]"; }
		var g = scene.Trace.Ray( M( x, y, z - .0002f ), M( x, y, z - .004f ) ).Run(); if ( g.Hit && !g.StartedSolid ) { thin++; if ( thin % 12 == 1 && where.Length < 420 ) where += $" thin({x:0.0},{y:0.0} {z:0.000} {h.GameObject?.Name}/{h.GameObject?.Root.Name} on {g.GameObject?.Name}/{g.GameObject?.Root.Name})"; } last = z; ln = h.GameObject?.Name ?? ""; } }
	outp.Add( $"scan {nm}: steps>5cm {steps}, under 4 mm layers {thin}, terrain {terr}{where}" );
}
Scan( "Foundry pavement -300..-264", -300, -264, -186, -174.2f ); Scan( "Foundry pavement -263.4..-233", -263.2f, -233.4f, -178.5f, -170.9f ); Scan( "Civic north end", -324.3f, -320.1f, -104, -95 ); Scan( "Canal side", -319, -238, -99.4f, -95.2f ); Scan( "Union side", -237.3f, -233.2f, -169, -101 ); Scan( "alley and lane", -319.5f, -264, -153.8f, -144.3f );
return outp;





