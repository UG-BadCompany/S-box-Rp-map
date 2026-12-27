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

#line 1 "ru_walk.cs"
// player-sized walk: 0.4 m radius, 1.75 m tall, 0.46 m step
Vector3 org; float turn; Vector3 Wd(float x,float y,float z){ float a=turn*MathF.PI/180,c=MathF.Cos(a),s=MathF.Sin(a); return new(org.x+x*c-y*s,org.y+x*s+y*c,org.z+z); }
var res=new List<string>();
void Walk(string n, Vector3 o, float t, params (float x,float y)[] p){ org=o; turn=t; var at=Wd(p[0].x,p[0].y,0); var d0=scene.Trace.Ray(at*U+Vector3.Up*30,at*U-Vector3.Up*60).Run(); float z=d0.HitPosition.z; string bad=null; float top=z;
 for(int i=0;i+1<p.Length&&bad==null;i++){ var a=Wd(p[i].x,p[i].y,0); var b=Wd(p[i+1].x,p[i+1].y,0); int k=(int)((b-a).Length/.1f)+1; for(int j=1;j<=k;j++){ var q=(a+(b-a)*((float)j/k))*U; var pr=(a+(b-a)*((float)(j-1)/k))*U;
   var box=new BBox(new Vector3(-13,-13,0),new Vector3(13,13,50)); var f=scene.Trace.Box(box,pr.WithZ(z+19),q.WithZ(z+19)).Run(); if(f.Hit){ bad=$"blocked at local leg {i} step {j}/{k} by {f.GameObject?.Name} z {z/U-o.z:0.00}"; break; }
   var g=scene.Trace.Box(new BBox(new Vector3(-13,-13,0),new Vector3(13,13,1)),q.WithZ(z+19),q.WithZ(z-60)).Run(); if(!g.Hit){ bad="no floor "+i; break; } z=g.EndPosition.z; } }
 res.Add($"{n}: {bad??"ok"} end z {z/U-o.z:0.00}"); }
var fh=new Vector3(65,740.5f,97);
Walk("farmhouse front to upstairs",fh,90,(5.7f,-5f),(5.8f,1.8f),(6.4f,1.8f),(6.4f,6.7f),(5.1f,7.2f),(5.1f,1.6f),(3.6f,1.6f));
Walk("farmhouse hall to kitchen to back door",fh,90,(5.8f,.7f),(5.8f,1.75f),(5.15f,2f),(5.15f,7f),(5.35f,9f),(5.35f,9.8f),(1.0f,9.8f));
Walk("farmhouse living, dining",fh,90,(5.8f,1.3f),(7.7f,1.3f),(5.8f,1.3f),(5.6f,1.75f),(3.4f,1.7f));
Walk("farmhouse study",fh,90,(5.15f,7.2f),(7.9f,7.2f)); Walk("farmhouse bath",fh,90,(5.1f,7.2f),(3.4f,7.35f));
var bn=new Vector3(100,738,97); Walk("barn through",bn,-90,(7,-4),(7,28)); Walk("barn loft stair",bn,-90,(12.4f,11),(12.4f,17),(7,18)); Walk("barn side door",bn,-90,(-2,2.15f),(3,2.15f));
var fs=new Vector3(101.5f,767.5f,97); Walk("feed store",fs,-90,(5.5f,-4),(5.5f,1.2f),(7.9f,2f),(7.9f,5.9f),(6.95f,6.1f),(6.95f,7.5f));
var ch=new Vector3(-14.5f,881.5f,97.5f); Walk("chapel",ch,90,(5,-6),(5,15.5f)); 
foreach(var (n,o) in new[]{("no4",new Vector3(-14,861,97.5f)),("no2",new Vector3(-13.4f,845,97.5f))}){ Walk(n+" front to bed1",o,90,(4.43f,-4),(4.43f,1.3f),(4.6f,2.9f),(6.4f,2.9f)); Walk(n+" living to kitchen to bed2 and back",o,90,(4.6f,2f),(1.75f,2f),(1.75f,7.62f),(5f,7.62f),(5.1f,7.4f),(6.5f,7.4f)); Walk(n+" back door",o,90,(1.75f,6.5f),(1.3f,7.2f),(1.3f,10.8f)); Walk(n+" bath",o,90,(4.95f,3.6f),(4.95f,4.66f),(6.6f,4.66f)); }
var gs=new Vector3(8.4f,857.5f,97.5f); Walk("store to upstairs",gs,-90,(5.5f,-3),(5.5f,1.7f),(8.75f,1.9f),(8.75f,10.2f),(5.71f,10.25f),(5.71f,9.48f),(.85f,9.48f),(.85f,10.7f),(5,10.9f));
var dn=new Vector3(9,881,97.5f); Walk("diner",dn,-90,(7.5f,-3),(7.5f,2.2f),(11.3f,2.2f),(11.85f,4f),(11.85f,6f),(8.5f,6f),(8.48f,10.5f));
var vh=new Vector3(10,904.5f,97.5f); Walk("hall front to store",vh,-90,(7,-4),(7,8),(10.5f,16),(10.5f,19.5f)); Walk("hall vehicle door",vh,-90,(17,10.7f),(3,10.7f)); Walk("hall kitchen",vh,-90,(3.5f,15),(3.5f,19.5f));
return string.Join("\n",res);




