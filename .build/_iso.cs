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

#line 1 "iso.cs"
var o = new List<string>();
await Models( "tree_oak_medium_a oak_tree_3 beech_bush_medium pine_shrub_tall_b" ); await Mats( "floor_grass_a" );
var dir = @"C:\Users\thoma\AppData\Local\Temp\claude\s\778582760003\scratchpad\";
foreach ( var m in modelCache.Values ) foreach ( var q in m.Materials.Where( q => q.ShaderName.Contains( "foliage" ) ) )
{
	var col = q.GetTexture( "g_tColor" ); var rma = q.GetTexture( "g_tRma" ); int mip = 3; var c = col.GetPixels( mip ); var r = rma.GetPixels( rma.Width == col.Width ? mip : mip ); int n = Math.Min( c.Length, r.Length );
	var ix = Enumerable.Range( 0, n ).Where( i => c[i].a > 140 ).ToArray();
	string fl = ""; 
	if ( ix.Length > 0 ) o.Add( $"{q.Name} leafRGB {ix.Average( i => c[i].r ):0},{ix.Average( i => c[i].g ):0},{ix.Average( i => c[i].b ):0} rough {ix.Average( i => r[i].r ):0} metal {ix.Average( i => r[i].g ):0} ao {ix.Average( i => r[i].b ):0} trans? {q.GetTexture( "g_tTransmissiveColor" ) != null}{fl}" );
}
var sc = Scene.CreateEditorScene(); sc.Name = "iso";
try
{
	using ( sc.Push() )
	{
		var sun = new GameObject( true, "sun" ); sun.WorldRotation = Rotation.LookAt( new Vector3( -.620960891f, .485147774f, -.615661383f ) );
		var dl = sun.Components.Create<DirectionalLight>(); dl.LightColor = new Color( 1f, .93f, .82f ) * 1.5f; dl.SkyColor = new Color( .24f, .28f, .34f );
		var sk = new GameObject( true, "sky" ).Components.Create<SkyBox2D>(); sk.SkyMaterial = Material.Load( "materials/skybox/skybox_day_01.vmat" ); sk.SkyIndirectLighting = true;
		var rs = new List<ModelRenderer>(); float x = 0; foreach ( var id in new[] { "tree_oak_medium_a", "oak_tree_3", "beech_bush_medium", "pine_shrub_tall_b" } ) { var g = new GameObject( true, id ); g.WorldPosition = new Vector3( x, 0, 0 ); var r = g.Components.Create<ModelRenderer>(); r.Model = modelCache[id]; rs.Add( r ); x += id.StartsWith( "tree" ) ? 520 : 330; }
		var gr = new GameObject( true, "ground" ); gr.WorldScale = new Vector3( 100, 100, 1 ); var gm = gr.Components.Create<ModelRenderer>(); gm.Model = Model.Load( "models/dev/plane.vmdl" ); gm.MaterialOverride = matCache["floor_grass_a"];
		var cg = new GameObject( true, "cam" ); var cam = cg.Components.Create<CameraComponent>(); cam.FieldOfView = 60; cam.ZFar = 90000; cam.WorldPosition = new Vector3( 450, 1250, 330 ); cam.WorldRotation = Rotation.From( 2, -90, 0 );
		async Task Save( string n )
		{
			var b = new Bitmap( 640, 360 ); for ( int k = 0; k < 4; k++ ) { sc.EditorTick( RealTime.Now, .016f ); await Task.Delay( 60 ); cam.RenderToBitmap( b ); }
			System.IO.File.WriteAllBytes( dir + "iso_" + n + ".png", b.ToPng() );
			// mean colour over the oak canopy (right side of frame) and the oak_tree_3 canopy
			string Mean( int x0, int y0, int x1, int y1 ) { double r = 0, g = 0, bl = 0; int c = 0; for ( int yy = y0; yy < y1; yy++ ) for ( int xx = x0; xx < x1; xx++ ) { var p = b.GetPixel( xx, yy ); r += p.r; g += p.g; bl += p.b; c++; } return $"{r / c * 255:0},{g / c * 255:0},{bl / c * 255:0}"; }
			o.Add( $"{n}: oak {Mean( 480, 60, 590, 180 )} oak3 {Mean( 255, 175, 315, 240 )} ground {Mean( 60, 320, 250, 350 )}" );
		}
		await Task.Delay( 500 ); await Save( "1_current" );
		sk.SkyIndirectLighting = false; await Save( "2_noSkyIndirect" );
		dl.SkyColor = Color.Black; await Save( "3_noSkyIndirect_noSkyColor" );
		sk.SkyIndirectLighting = true; await Save( "4_skyIndirect_noSkyColor" );
		dl.SkyColor = new Color( .24f, .28f, .34f ); dl.Enabled = false; await Save( "5_noSun" ); dl.Enabled = true;
		var mat = modelCache["tree_oak_medium_a"].Materials.First( m => m.Name.Contains( "branch" ) );
		var tm = mat.CreateCopy(); tm.Set( "MinRoughness", 1f ); foreach ( var r in rs.Take( 1 ) ) r.Materials.SetOverride( modelCache["tree_oak_medium_a"].Materials.ToList().FindIndex( m => m.Name.Contains( "branch" ) ), tm ); await Save( "6_rough1" );
		var ep = new GameObject( true, "probe" ).Components.Create<EnvmapProbe>(); ep.WorldPosition = new Vector3( 300, 0, 900 ); ep.Bounds = BBox.FromPositionAndSize( 0, 60000 ); ep.Mode = EnvmapProbe.EnvmapProbeMode.Realtime; rs[0].Materials.SetOverride( modelCache["tree_oak_medium_a"].Materials.ToList().FindIndex( m => m.Name.Contains( "branch" ) ), null );
		await Task.Delay( 500 ); await Save( "7_probe" );
	}
}
catch ( Exception e ) { o.Add( e.ToString() ); }
finally { sc.Destroy(); }
return o;

