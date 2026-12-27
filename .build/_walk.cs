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

#line 1 "walk.cs"
var res = new List<string>(); Vector3 fo = default; float fy = 0; void Fr( float x, float y, float z, float a ) { fo = new( x, y, z ); fy = a; }
void Walk( string name, float hull, params (float x, float y)[] r )
{
	var box = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, hull ) ); Vector3 P( int i ) => (fo + Rotation.FromYaw( fy ) * new Vector3( r[i].x, r[i].y, 0 )) * U; SceneTraceResult T( Vector3 a, Vector3 b ) => scene.Trace.Box( box, a, b ).Run();
	var st = P( 0 ); float g0 = Ground( st.x / U, st.y / U ) * U; var d0 = T( st.WithZ( g0 + 40 ), st.WithZ( g0 - 20 ) ); var p = d0.EndPosition; if ( d0.StartedSolid ) { res.Add( name + ": START SOLID " + d0.GameObject?.Name ); return; } float top = p.z;
	for ( int i = 1; i < r.Length; i++ )
	{
		var q = P( i ); int guard = 0; while ( (q - p).WithZ( 0 ).Length > 3 && guard++ < 1500 )
		{
			var dir = (q - p).WithZ( 0 ).Normal * MathF.Min( 4, (q - p).WithZ( 0 ).Length ); var flat = T( p + Vector3.Up * .1f, p + Vector3.Up * .1f + dir ); if ( !flat.Hit && !flat.StartedSolid ) { p = T( flat.EndPosition, flat.EndPosition - Vector3.Up * 24 ).EndPosition; top = MathF.Max( top, p.z ); continue; } var up = T( p, p + Vector3.Up * 18 ); var mv = T( up.EndPosition, up.EndPosition + dir ); var dn = T( mv.EndPosition, mv.EndPosition - Vector3.Up * 42 );
			if ( (mv.EndPosition - up.EndPosition).Length < .5f ) { res.Add( $"{name}: BLOCKED leg {i} at {Rotation.FromYaw( -fy ) * (p / U - fo):0.00} by {mv.GameObject?.Name}/{mv.GameObject?.Parent?.Name}" ); return; } p = dn.EndPosition; top = MathF.Max( top, p.z );
		}
	}
	res.Add( $"{name}: ok, end height {p.z / U - fo.z:0.00}, highest {top / U - fo.z:0.00}" );
}
void Clear( string name, Vector3 lo, Vector3 hi ) { var c = (fo + Rotation.FromYaw( fy ) * ((lo + hi) / 2)) * U; var h = (hi - lo) / 2 * U; var t = scene.Trace.Box( new BBox( -h, h ), c, c + Vector3.Up * .1f ).Rotated( Rotation.FromYaw( fy ) ).Run(); res.Add( $"{name}: {(t.StartedSolid || t.Hit ? "OBSTRUCTED " + t.GameObject?.Name + "/" + t.GameObject?.Parent?.Name : "clear")}" ); }
Fr( 795, 1008, 75.2f, 0 ); Walk( "radar entrance-ops", 72, (-3.35f, 4), (-3.35f, 12), (-3.4f, 15.6f), (1.55f, 15.6f), (1.55f, 13), (1.6f, 9.6f), (8f, 9.6f) ); Walk( "radar corridor-hall-yard", 72, (-3.35f, 4), (-3.35f, 12), (-3.4f, 15.6f), (11, 15.6f), (14, 15.6f), (24, 16), (31, 16) ); Walk( "radar store-gap-cypher crouched", 36, (-3.35f, 4), (-3.35f, 12), (-3.4f, 15.6f), (2.75f, 15.6f), (2.75f, 18), (5.35f, 18.4f), (5.35f, 22.15f), (8, 22.15f), (9, 20) ); Walk( "radar generator outside door", 72, (-9, 20.3f), (-4.6f, 20.3f), (-4.2f, 18.2f), (-3.65f, 17.9f), (-3.65f, 15.6f) ); Walk( "radar gate", 72, (-33, 8), (-20, 5) ); Walk( "guard hut", 72, (-21, 12.95f), (-23.6f, 12.95f) ); Walk( "radar breach", 72, (18, -26), (18, -20.5f) ); Clear( "hall 13.4x14.8x5.5", new( 12.6f, 8.6f, .3f ), new( 26, 23.4f, 5.75f ) );
Fr( 799, 996, 75.2f, 0 ); Walk( "tower stair", 72, (-4, -2.1f), (-2.1f, -2.1f), (2.1f, -2.1f), (2.1f, 2.1f), (-2.1f, 2.1f), (-2.1f, -2.1f), (2, -2.3f) );
Fr( -805.5f, 944.5f, 80.8f, 74 ); Walk( "hamlet house", 72, (0, -5), (0, -.8f), (-1.5f, 0) ); Fr( -803, 962.5f, 80.8f, -17 ); Walk( "hamlet store front-back", 72, (8.5f, 0), (3, 0), (-3, 0), (-6, 0) ); Fr( -781.5f, 941.5f, 80.8f, 254 ); Walk( "stable", 72, (0, -7), (0, 2) ); Clear( "stable 9.6x6.4x3", new( -4.8f, -3.2f, .25f ), new( 4.4f, 2.9f, 3.2f ) ); Fr( -775, 958.5f, 80.8f, 256 ); Walk( "cottage", 72, (0, -5), (0, 0) );
Fr( 455, 296, 97.4f, 0 ); Walk( "hangar", 72, (0, -12), (0, 5) ); Clear( "hangar 14x11x4", new( -7, -6, .25f ), new( 7, 5, 4.2f ) ); Fr( 471.2f, 291.5f, 97.4f, -90 ); Walk( "club hut", 72, (-1.35f, -4), (-1.35f, -.5f) );
Fr( -523, 875, 67.8f, 0 ); Walk( "homestead-curtain room", 72, (0, -4), (0, 3.6f), (-3.6f, 4.6f), (-3.6f, 8) ); Walk( "homestead bedroom", 72, (0, -4), (0, 3.6f), (1.4f, 4.4f), (4, 4.4f) ); Fr( -500.5f, 876.5f, 67.8f, 0 ); Walk( "greenhouse", 72, (-5.5f, 0), (2, 0) ); Fr( -492, 848, 67.8f, 90 ); Walk( "workshop", 72, (0, 7), (0, 0) );
Fr( 1037, 365.5f, 108.5f, 0 ); Walk( "eagle lodge", 72, (0, 6), (0, 1.2f), (-2, .8f) ); Fr( 1039.5f, 398.5f, 108.5f, 0 ); Walk( "observatory", 72, (0, -6), (0, -1.8f), (1.3f, -1.3f) ); Fr( 1045, 380, 108.5f, 0 ); Clear( "eagle plot 22x36", new( 8, -23, .3f ), new( 29.5f, 13, 6 ) );
Fr( 911, -152.5f, 64.8f, 0 ); Walk( "salvage office", 72, (.75f, -6), (.75f, -.6f) ); Fr( 960, -165, 64.8f, 0 ); Walk( "salvage container", 72, (14, 28.6f), (20.4f, 28.6f) ); Walk( "salvage gate", 72, (-73, -1), (-40, 0) ); Clear( "salvage yard 50x34", new( -10, -26, .3f ), new( 40, 8, 8 ) );
Fr( 717, 946, Ground( 717, 946 ), 38 ); Walk( "lookout stair", 72, (-7, 0), (-1, 0), (.1f, -.6f) ); var eye = new Vector3( 717, 946, Ground( 717, 946 ) + 4.7f ) * U; var see = scene.Trace.Ray( eye + Rotation.FromYaw( 38 ) * new Vector3( 90, 0, 0 ), new Vector3( 800, 996, 90.5f ) * U ).Run(); res.Add( $"lookout sees radar sail: {!see.Hit || see.GameObject?.Name is "grey" or "olive"} {see.GameObject?.Name} at {see.HitPosition / U:0}" );
// terrain or foreign objects inside our floors
foreach ( var p in scene.Children.First( c => c.Name == "Hidden Places" ).GetComponentsInChildren<ModelRenderer>( true ).Where( m => m is not null && m.Model is not null ).Select( m => m.Model.ResourcePath ).Distinct() ) if ( p.Contains( "dev" ) || p.Contains( "error" ) ) res.Add( "BAD MODEL " + p ); return res.Where( q => !q.Contains( ": ok" ) && !q.EndsWith( ": clear" ) ).Append( res.Count + " checks" ).ToList();
