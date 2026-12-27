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
// The engine draws nothing for a face with a repeated corner or crossing edges: a hole in the game, a red outline in the editor.
// Mend returns null for a sound face, otherwise the triangles or polygons to use instead. Crossed faces are given both sides.
List<(Vector3[] p, Vector2[] uv)> Mend( Vector3[] p, Vector2[] uv, bool force = false )
{
	var keep = Enumerable.Range( 0, p.Length ).Where( i => (p[i] - p[(i + p.Length - 1) % p.Length]).Length > .0008f ).ToList(); bool bad = force || keep.Count < p.Length;
	if ( keep.Count < 3 ) return new();
	var v = keep.Select( i => p[i] ).ToArray(); var t = keep.Select( i => uv[i] ).ToArray(); int n = v.Length;
	Vector3 T( int a, int b, int c ) => Vector3.Cross( v[b] - v[a], v[c] - v[a] );
	if ( n == 3 ) return bad ? new() { (v, t) } : null;
	var axis = Vector3.Zero; for ( int i = 0; i < n; i++ ) for ( int j = i + 1; j < n; j++ ) for ( int k = j + 1; k < n; k++ ) { var q = T( i, j, k ); if ( q.LengthSquared > axis.LengthSquared * 1.0001f ) axis = q; if ( n > 12 && k > j + 3 ) break; }
	if ( axis.Length < 1e-9f ) return bad ? new() : null;
	axis = axis.Normal; var ex = Vector3.Cross( axis, MathF.Abs( axis.z ) < .9f ? Vector3.Up : Vector3.Forward ).Normal; var ey = Vector3.Cross( axis, ex );
	var f = v.Select( q => new Vector2( Vector3.Dot( q - v[0], ex ), Vector3.Dot( q - v[0], ey ) ) ).ToArray();
	float Side( Vector2 a, Vector2 b, Vector2 c ) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
	bool crossed = false; for ( int i = 0; i < n && !crossed; i++ ) for ( int j = i + 2; j < n; j++ ) { if ( i == 0 && j == n - 1 ) continue; var (a, b, c, d) = (f[i], f[i + 1], f[j], f[(j + 1) % n]); if ( Side( a, b, c ) * Side( a, b, d ) < -1e-14f && Side( c, d, a ) * Side( c, d, b ) < -1e-14f ) { crossed = true; break; } }
	if ( !crossed && !bad ) return null;
	var outp = new List<(Vector3[], Vector2[])>(); void Add( params int[] k ) => outp.Add( (k.Select( i => v[i] ).ToArray(), k.Select( i => t[i] ).ToArray()) );
	if ( !crossed ) { if ( n != 4 ) { Add( Enumerable.Range( 0, n ).ToArray() ); return outp; } if ( Vector3.Dot( T( 0, 1, 2 ), T( 0, 2, 3 ) ) >= Vector3.Dot( T( 0, 1, 3 ), T( 1, 2, 3 ) ) ) { Add( 0, 1, 2 ); Add( 0, 2, 3 ); } else { Add( 0, 1, 3 ); Add( 1, 2, 3 ); } return outp; }
	var mid = f.Aggregate( Vector2.Zero, ( a, b ) => a + b ) / n; var o = Enumerable.Range( 0, n ).OrderBy( i => MathF.Atan2( f[i].y - mid.y, f[i].x - mid.x ) ).ToArray();
	for ( int i = 1; i + 1 < n; i++ ) { Add( o[0], o[i], o[i + 1] ); Add( o[0], o[i + 1], o[i] ); }
	return outp;
}
int faceTotal = 0;
MeshComponent Flush( string name, GameObject parent, bool solid = true, float smooth = 0, Color? tint = null, bool shadows = true )
{
	if ( faces.Count == 0 ) return null;
	var c = Vector3.Zero; foreach ( var f in faces ) c += f.p[0]; c /= faces.Count; c = new Vector3( MathF.Round( c.x ), MathF.Round( c.y ), MathF.Round( c.z ) );
	var go = new GameObject( false, name ); go.Parent = parent; go.WorldPosition = c * U; go.Tags.Add( "world" );
	var mesh = new PolygonMesh(); var weld = new Dictionary<(int, int, int), HalfEdgeMesh.VertexHandle>();
	foreach ( var (m, p, uv) in faces.SelectMany( q => Mend( q.p, q.uv ) is { } fixedUp ? fixedUp.Select( w => (q.m, w.p, w.uv) ) : new[] { q } ).ToArray() )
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

#line 1 "fill_gaps.cs"
// Fills small holes between paved surfaces, where bare ground shows, with the paving next to them. Root "Gap Fill" is rebuilt on every run.
// Run last, after every area script: python sb.py cs lib.cs fill_gaps.cs   Reads .build/fill_mode.txt: "dry" lists only.
bool dry = System.IO.File.Exists( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/fill_mode.txt" ) ) && System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/fill_mode.txt" ) ).Contains( "dry" );
var terrain = scene.GetAllComponents<Terrain>().First().GameObject; const float C = .25f;
foreach ( var old in scene.Children.Where( g => g.Name == "Gap Fill" ).ToArray() ) old.DestroyImmediate();
var areas = new (string name, float x0, float x1, float y0, float y1)[] { ("downtown", -524, -136, -384, 2), ("heights", 846, 1034, -924, -757) };
// Green on purpose: lawns and planted strips behind walls.
bool Keep( float x, float y ) => x > -341 && x < -339 && y < -338 && y > -364 || y < -379 && y > -382;
bool Forced( float x, float y ) => x > -347 && x < -335 && y > -211 && y < -199;   // street corner partly under the bank canopy
bool x0Indoor( float x, float y ) => x > -453 && x < -446 && y > -255 && y < -248;   // restaurant kitchen, floored already
var fills = new Dictionary<(Material m, Color c), List<(Vector3[] p, Vector2[] uv)>>(); var list = new List<string>(); int cells = 0, skippedGreen = 0;
foreach ( var a in areas )
{
	int w = (int)((a.x1 - a.x0) / C), h = (int)((a.y1 - a.y0) / C); var bare = new bool[w, h];
	for ( int j = 0; j < h; j++ ) for ( int i = 0; i < w; i++ )
	{
		if ( (i & 63) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = a.x0 + (i + .5f) * C, y = a.y0 + (j + .5f) * C, g = Ground( x, y ); var low = new Vector3( x, y, g - 1.2f ) * U; var tr = scene.Trace.Ray( new Vector3( x, y, g + 2.2f ) * U, low ).Run();
		if ( tr.Hit && !tr.StartedSolid && tr.GameObject == terrain ) bare[i, j] = Forced( x, y ) || scene.Trace.Ray( new Vector3( x, y, g + 120 ) * U, low ).Run().GameObject == terrain;
	}
	var seen = new bool[w, h];
	for ( int j = 0; j < h; j++ ) for ( int i = 0; i < w; i++ )
	{
		if ( !bare[i, j] || seen[i, j] ) continue; var q = new Queue<(int i, int j)>(); q.Enqueue( (i, j) ); seen[i, j] = true; var patch = new List<(int i, int j)>(); bool edge = false;
		while ( q.Count > 0 ) { var c = q.Dequeue(); patch.Add( c ); foreach ( var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) } ) { int u = c.i + dx, v = c.j + dy; if ( u < 0 || v < 0 || u >= w || v >= h ) { edge = true; continue; } if ( bare[u, v] && !seen[u, v] ) { seen[u, v] = true; q.Enqueue( (u, v) ); } } }
		float mx = a.x0 + ((float)patch.Average( c => c.i ) + .5f) * C, my = a.y0 + ((float)patch.Average( c => c.j ) + .5f) * C; if ( edge || patch.Count > (Forced( mx, my ) ? 300 : 80) || Keep( mx, my ) ) continue;
		// What lies round it: material, tint and level of the flat surfaces touching the hole.
		var round = new List<(Material m, Color c, float z)>(); int walls = 0;
		foreach ( var c in patch ) foreach ( var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) } )
		{
			int u = c.i + dx, v = c.j + dy; if ( bare[u, v] ) continue; float x = a.x0 + (u + .5f) * C, y = a.y0 + (v + .5f) * C, g = Ground( x, y );
			var t = scene.Trace.Ray( new Vector3( x, y, g + 2.2f ) * U, new Vector3( x, y, g - 1.2f ) * U ).Run(); if ( !t.Hit || t.StartedSolid || t.Normal.z < .95f || t.Component is not MeshComponent mc || t.EndPosition.z / U > g + .6f ) { walls++; continue; }
			var f = mc.Mesh.TriangleToFace( t.Triangle ); var m = f.IsValid ? mc.Mesh.GetFaceMaterial( f ) : null; if ( m is not null ) round.Add( (m, mc.Color, t.EndPosition.z / U) );
		}
		if ( round.Count == 0 || walls > round.Count * 2 && !Forced( mx, my ) ) continue; var best = round.GroupBy( r => (r.m, r.c) ).OrderByDescending( r => r.Count() ).First(); string id = best.Key.m.ResourceName ?? "?";
		float z = round.Min( r => r.z ) - .012f, spread = round.Max( r => r.z ) - round.Min( r => r.z );
		if ( id.Contains( "grass" ) || id.Contains( "lawn" ) || id.Contains( "dirt" ) || id.Contains( "soil" ) || id.Contains( "leaves" ) || id.Contains( "wood" ) || id.Contains( "gravel" ) || x0Indoor( mx, my ) ) { skippedGreen++; continue; }
		list.Add( $"{a.name} {mx:0.0},{my:0.0} {patch.Count * C * C:0.0} m2 with {id}, level spread {spread * 100:0} cm, walls {walls}/{round.Count}" ); cells += patch.Count; if ( dry ) continue;
		var set = patch.ToHashSet(); foreach ( var c in patch ) for ( int dy = -1; dy <= 1; dy++ ) for ( int dx = -1; dx <= 1; dx++ ) set.Add( (c.i + dx, c.j + dy) );
		if ( !fills.TryGetValue( best.Key, out var into ) ) fills[best.Key] = into = new();
		foreach ( var (u, v) in set )
		{
			float x = a.x0 + u * C, y = a.y0 + v * C; if ( Ground( x + C / 2, y + C / 2 ) > z ) continue; var p = new[] { new Vector3( x, y, z ), new Vector3( x + C, y, z ), new Vector3( x + C, y + C, z ), new Vector3( x, y + C, z ) };
			into.Add( (p, p.Select( k => new Vector2( k.x, -k.y ) / 3.2512f ).ToArray()) );
		}
	}
}
if ( !dry )
{
	var root = Root( "Gap Fill" ); foreach ( var (key, parts) in fills ) { var name = "fill " + matCache.Count; matCache[name] = key.m; foreach ( var (p, uv) in parts ) Face( name, p, uv ); Flush( key.m.ResourceName, root, true, 0, key.c, false ); }
}
return new { dry, holes = list.Count, squareMetres = cells * C * C, skippedGreen, faceTotal, list = list.OrderByDescending( l => l.Length ).Take( 90 ).ToArray(), seconds = clock.Elapsed.TotalSeconds };
