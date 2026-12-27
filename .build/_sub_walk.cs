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

#line 1 "sub_walk.cs"
var o = new System.Text.StringBuilder(); float r = 16;
void Walk( string name, float ox, float oy, int k, params float[] xy )
{
	Vector3 W( int i ) => new( ox + k * xy[i * 2], oy + k * xy[i * 2 + 1], 0 ); float z = 75.5f * 39.37f; Vector3? last = null; var box = new BBox( new Vector3( -r, -r, 0 ), new Vector3( r, r, 72 ) );
	SceneTraceResult Tr( Vector3 u, Vector3 v ) => scene.Trace.Box( box, u, v ).Run();
	for ( int i = 1; i < xy.Length / 2; i++ )
	{
		var a = W( i - 1 ); var b = W( i ); int n = (int)((b - a).Length / .08f) + 1;
		for ( int s = 0; s <= n; s++ )
		{
			var q = Vector3.Lerp( a, b, s / (float)n ) * 39.37f; var from = last ?? q.WithZ( z ); var flat = Tr( from.WithZ( z + .5f ), q.WithZ( z + .5f ) ); float top = z + .5f;
			if ( flat.Hit || flat.StartedSolid )
			{
				SceneTraceResult up = default, fw = default; foreach ( float st in new[] { 3f, 7.5f, 12f, 18f } ) { up = Tr( from.WithZ( z + .5f ), from.WithZ( z + st ) ); top = up.StartedSolid ? z + .5f : up.EndPosition.z; fw = Tr( from.WithZ( top ), q.WithZ( top ) ); if ( !fw.Hit && !fw.StartedSolid ) break; }
				if ( fw.Hit || fw.StartedSolid ) { o.Append( $"{name}: BLOCKED seg {i} at local {(q.x / 39.37f - ox) * k:0.00},{(q.y / 39.37f - oy) * k:0.00} z {z / 39.37f - 75:0.00} by {flat.GameObject?.Name} / {fw.GameObject?.Name} normal {flat.Normal}\n" ); return; }
			}
			var tr = Tr( q.WithZ( top ), q.WithZ( z - 40 ) ); if ( !tr.Hit ) { o.Append( name + " NO FLOOR\n" ); return; } last = q; z = tr.EndPosition.z + .05f;
		}
	}
	o.Append( $"{name}: ok, ends z {z / 39.37f - 75:0.00}\n" );
}
foreach ( int u in new[] { 0, 1 } ) { float b = u == 0 ? .2f : 6.75f, x = -823 + b; string t = "T" + (21 + 2 * u); float y = 669;
	Walk( t + " front-living-kitchen-terrace", x, y, 1, 1.55f, -5, 1.55f, 1.4f, 1.62f, 3.3f, 2.9f, 3.3f, 3.0f, 4.3f, u == 0 ? 3.0f : 4.6f, 4.4f );
	Walk( t + " kitchen-terrace", x, y, 1, 1.55f, -5, 1.55f, 1.4f, 1.64f, 6.6f, 3.3f, 6.6f, 4.75f, 6.8f, 4.75f, 12 ); Walk( t + " wc", x, y, 1, 1.55f, 1.4f, 1.62f, 6.6f, 1.6f, 7.8f );
	Walk( t + " stairs-bed1", x, y, 1, 1.55f, 1.2f, .5f, 1.5f, .5f, 6.62f, 1.62f, 6.62f, 1.62f, 3.82f, 3.2f, 3.82f ); Walk( t + " stairs-bed2", x, y, 1, 1.55f, 1.2f, .5f, 1.5f, .5f, 6.58f, 3.2f, 6.58f ); Walk( t + " stairs-bath", x, y, 1, 1.55f, 1.2f, .5f, 1.5f, .5f, 6.62f, 1.6f, 6.62f, 1.55f, 8.2f ); }
float lx = -866, ly = 670;
Walk( "L foyer-family-great-terrace", lx, ly, 1, 13.45f, -6, 13.45f, 5, 13, 7, 13, 8.8f, 10.8f, 8.85f, 10.4f, 7.7f, 6, 7.6f, 4.4f, 8.2f, 4.4f, 11, 2.2f, 16.6f );
Walk( "L pool steps", lx, ly, 1, 2.2f, 14.5f, 1.8f, 16.6f, 5.1f, 16.6f, 5.1f, 19.4f ); Walk( "L dining", lx, ly, 1, 13.45f, 2.3f, 12.2f, 2.3f, 10.75f, 2.3f ); Walk( "L wc", lx, ly, 1, 12.2f, 4.85f, 10, 4.85f, 8.75f, 4.85f ); Walk( "L study", lx, ly, 1, 13.45f, 1.1f, 16.8f, 1.1f );
Walk( "L kitchen-garage-out", lx, ly, 1, 13.4f, 6, 13, 7.2f, 13, 8.85f, 16.3f, 8.8f, 16.31f, 6.1f, 17.2f, 6.1f, 17.4f, 5.42f, 21.8f, 5.42f, 23.3f, 4, 23.3f, -2 );
Walk( "L stairs-master-ensuite", lx, ly, 1, 13.9f, 1.8f, 15, 1.9f, 15, 7.2f, 13, 7.2f, 13, 1.75f, 10.1f, 1.75f, 10.0f, 5.2f, 10.42f, 5.4f, 10.42f, 7 ); Walk( "L stairs-bed2", lx, ly, 1, 15, 1.9f, 15, 7.2f, 13, 7.2f, 13, 1.15f, 16.9f, 1.15f ); Walk( "L stairs-bed3", lx, ly, 1, 15, 1.9f, 15, 7.23f, 17, 7.23f ); Walk( "L stairs-bath", lx, ly, 1, 15, 1.9f, 15, 7.2f, 12.15f, 7.2f, 12.15f, 9 );
float kx = -893, ky = 669; Walk( "K porch-living-kitchen-back", kx, ky, 1, 4.1f, -4, 4.1f, 1.2f, 4.2f, 4, 3.6f, 5.5f, 2.9f, 6.7f, 2.9f, 8.6f, 4.3f, 9.3f, 4.45f, 14 ); Walk( "K bed1", kx, ky, 1, 4.2f, 5.6f, 4.3f, 6.67f, 6.12f, 6.67f, 6.12f, 4.9f ); Walk( "K bath", kx, ky, 1, 4.3f, 6.67f, 6.12f, 6.67f, 6.12f, 8 ); Walk( "K bed2", kx, ky, 1, 3, 8.6f, 4.2f, 10.03f, 6.4f, 10.03f );
float mx = -805, my = 643; Walk( "M living-kitchen-utility-back", mx, my, -1, 6.35f, -5, 6.35f, 2, 3.2f, 3.4f, 3.2f, 5.6f, 5.9f, 5.6f, 5.9f, 10 ); Walk( "M slider", mx, my, -1, 3.2f, 3.4f, 3.2f, 7, 3.15f, 10 ); Walk( "M beds", mx, my, -1, 6.35f, 2, 6.4f, 3.77f, 10.4f, 3.77f, 10.4f, 2 ); Walk( "M study", mx, my, -1, 6.4f, 3.77f, 12.35f, 3.77f, 12.35f, 2 ); Walk( "M bath", mx, my, -1, 6.4f, 3.77f, 8.15f, 3.77f, 8.15f, 5.7f ); Walk( "M bed3", mx, my, -1, 6.4f, 3.77f, 10.65f, 3.77f, 10.65f, 5.6f ); Walk( "M carport", mx, my, -1, 17, -4, 17, 4.6f );
float gx = -834, gy = 642.5f; Walk( "G hall-living-kitchen-terrace", gx, gy, -1, 1.5f, -5, 1.5f, .8f, 1.7f, 1.4f, 1.8f, 2.2f, 1.8f, 3.2f, 4, 3.2f, 7, 3.6f, 7, 5.6f, 5, 6.4f, 4.9f, 11 ); Walk( "G wc", gx, gy, -1, 1.5f, .8f, 1.7f, 1.4f, 1.8f, 2.2f, 1.8f, 6, 1.75f, 7.35f ); Walk( "G stairs-bed1", gx, gy, -1, 1.4f, 1.1f, .72f, 1.3f, .72f, 6.35f, 1.8f, 6.2f, 1.82f, 4.48f, 7.6f, 4.48f ); Walk( "G stairs-bed2", gx, gy, -1, .72f, 1.3f, .72f, 6.35f, 1.8f, 6.2f, 1.82f, 4.48f, 5.42f, 4.48f, 5.42f, 2.6f ); Walk( "G stairs-bath", gx, gy, -1, .72f, 1.3f, .72f, 6.35f, 1.8f, 6.2f, 1.82f, 4.48f, 5.42f, 4.48f, 5.42f, 6.4f );
Walk( "B garage (Fernhollow)", -804, 545.5f, -1, 7.25f, 6.3f, 7.8f, 5.25f, 11.6f, 5.25f, 12.6f, 5, 12.6f, -4 ); Walk( "B front (Fernhollow)", -804, 545.5f, -1, 5.2f, -7, 5.1f, .9f, 5.08f, 1.5f, 4.68f, 1.52f, 4.64f, 2, 4.64f, 6.36f, 7.25f, 6.36f, 7.25f, 11 ); Walk( "Lot (Fernhollow)", 0, 0, 1, -843.5f, 556, -843.5f, 548, -853.8f, 548, -853.8f, 526.3f, -832.2f, 526.3f, -832.2f, 551 );
return o.ToString();

