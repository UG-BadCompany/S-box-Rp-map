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

#line 1 "roads.cs"
// Roads, tunnels, portals, guardrails, water, sun and sky. Needs world.cs to have run (reads .build/roads.json).
const string ASPHALT = "floor_asphalt_b", PAINT = "materials/sbox/wall/concrete_painted_a.vmat", CONC = "materials/sbox/wall/concrete_rough_a.vmat", TILE = "materials/sbox/wall/tile_a.vmat", STEEL = "metal_trim_galvanized", WATER = "materials/water/water_dark.vmat";
const string GRAVEL = "floor_gravel_a"; await Mats( GRAVEL, ASPHALT, PAINT, CONC, TILE, STEEL, WATER, "materials/sbox/trimsheets/metal/metal_trim_galvanized.vmat" );
await Models( "models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl street_lamp_tall telegraph_pole" );
repeat[ASPHALT] = 4; repeat[WATER] = 14; repeat[CONC] = 3.2f;
var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) );
var roads = doc.RootElement.EnumerateArray().Select( e =>
{
	System.Text.Json.JsonElement G( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
	return (id: G( "id" ).GetString(), half: G( "half" ).GetSingle(), pts: G( "pts" ).EnumerateArray().Select( a => { var v = a.EnumerateArray().Select( x => x.GetSingle() ).ToArray(); return (p: new Vector3( v[0], v[1], v[2] ), t: new Vector2( v[3], v[4] ), tun: v[5] > .5f); } ).ToArray());
} ).ToArray();
var root = Root( "Road Network" ); var tunnels = Root( "Tunnels" ); int rails = 0, lamps = 0, bores = 0;
var whites = new List<(string, Vector3[], Vector2[])>(); var yellows = new List<(string, Vector3[], Vector2[])>(); var steel = new List<(string, Vector3[], Vector2[])>();
void Into( List<(string, Vector3[], Vector2[])> list, Action build ) { var keep = faces.ToList(); faces.Clear(); build(); list.AddRange( faces ); faces.Clear(); faces.AddRange( keep ); }
void Drain( List<(string, Vector3[], Vector2[])> list, string name, GameObject parent, bool solid, Color tint, float smooth = 0 ) { faces.AddRange( list ); list.Clear(); Flush( name, parent, solid, smooth, tint, name == "Guardrail" ); }
int order = 0;
foreach ( var road in roads )
{
	if ( road.id.StartsWith( "t_" ) ) continue; // trails are worn into the terrain itself
	var l = road.pts; float half = road.half; bool town = road.id is "main" or "civic" or "canal" or "market" or "depot" or "granite" or "mill" or "capitol" or "union" or "exchange"; float lift = .003f * order++;
	Vector3 At( int k, float off, float up = 0 ) { var s = l[k]; return new Vector3( s.p.x - s.t.y * off, s.p.y + s.t.x * off, s.p.z + lift + up ); }
	bool Junction( int k ) => roads.Any( o => o.id != road.id && !o.id.StartsWith( "t_" ) && o.pts.Any( q => (q.p - l[k].p).WithZ( 0 ).Length < half + o.half + 1 ) );
	var junction = Enumerable.Range( 0, l.Length ).Select( Junction ).ToArray();
	void Strip( int k, int e, float a, float b, float up, List<(string, Vector3[], Vector2[])> to ) { if ( road.id != "ramp" ) Into( to, () => Quad( PAINT, At( k, b, up ), At( k, a, up ), At( e, a, up ), At( e, b, up ) ) ); } // haul ramp: loose surface, no paint
	for ( int k = 0; k + 1 < l.Length; k++ )
	{
		int e = k + 1; float v0 = k * 2 / 4f, v1 = e * 2 / 4f, crown = .07f;
		void Lane( float a, float b, float za, float zb ) => Face( road.id == "ramp" ? GRAVEL : ASPHALT, new[] { At( k, b, zb ), At( k, a, za ), At( e, a, za ), At( e, b, zb ) }, new[] { new Vector2( b / 4, v0 ), new Vector2( a / 4, v0 ), new Vector2( a / 4, v1 ), new Vector2( b / 4, v1 ) } );
		Lane( -half, 0, 0, crown ); Lane( 0, half, crown, 0 );
		if ( !l[k].tun ) { Lane( half, half + .5f, 0, -.32f ); Lane( -half - .5f, -half, -.32f, 0 ); }
		if ( !junction[k] )
		{
			float Up( float off ) => crown * (1 - MathF.Abs( off ) / half) + .012f;
			Strip( k, e, half - .42f, half - .3f, Up( half - .36f ), whites ); Strip( k, e, -half + .3f, -half + .42f, Up( half - .36f ), whites );
			Strip( k, e, .1f, .21f, Up( .1f ), yellows ); Strip( k, e, -.21f, -.1f, Up( .1f ), yellows );
			if ( half > 7 && k % 6 < 2 ) { Strip( k, e, half / 2 - .06f, half / 2 + .06f, Up( half / 2 ), whites ); Strip( k, e, -half / 2 - .06f, -half / 2 + .06f, Up( half / 2 ), whites ); }
			if ( !l[k].tun && !town ) foreach ( int s in new[] { -1, 1 } )
			{
				float side = half + 1.1f; var probe = At( k, s * (half + 8) );
				if ( Ground( probe.x, probe.y ) > l[k].p.z - 2.4f ) continue;
				rails++;
				Into( steel, () =>
				{
					var a = At( k, s * side, .62f ); var b = At( e, s * side, .62f ); if ( s > 0 ) (a, b) = (b, a);
					Extrude( STEEL, new Vector2[] { new( 0, -.155f ), new( .025f, -.155f ), new( .075f, -.09f ), new( .02f, 0 ), new( .075f, .09f ), new( .025f, .155f ), new( 0, .155f ), new( .05f, .09f ), new( 0, 0 ), new( .05f, -.09f ) }, a, b, Vector3.Up );
					if ( k % 2 == 0 ) { var g = At( k, s * (side + .1f) ); Box( STEEL, g + new Vector3( -.05f, -.05f, -.7f ), g + new Vector3( .05f, .05f, .8f ) ); }
				} );
			}
		}
		if ( (k + 1) % 32 == 0 || e == l.Length - 1 )
		{
			cancellationToken.ThrowIfCancellationRequested();
			Flush( $"{road.id} surface", root, true, 30 ); Drain( whites, "Edge lines", root, false, new Color( .92f, .92f, .88f ) );
			Drain( yellows, "Centre line", root, false, new Color( .95f, .68f, .12f ) ); Drain( steel, "Guardrail", root, true, Color.White );
		}
	}
	// Bores
	for ( int k = 0; k < l.Length; )
	{
		if ( !l[k].tun ) { k++; continue; }
		int end = k; while ( end + 1 < l.Length && l[end + 1].tun ) end++;
		bores++; float hw = half + 1, wall = 4.3f, top = 6.9f;
		var prof = new List<(Vector2 q, float along)>(); float run = 0; Vector2 last = new( hw, -.3f );
		void Add( float x, float z ) { var q = new Vector2( x, z ); run += (q - last).Length; last = q; prof.Add( (q, run) ); }
		Add( hw, -.3f ); Add( hw, 2.6f ); Add( hw, wall ); for ( int a = 1; a < 14; a++ ) { float t = a / 14f * MathF.PI; Add( hw * MathF.Cos( t ), wall + (top - wall) * MathF.Sin( t ) ); } Add( -hw, wall ); Add( -hw, 2.6f ); Add( -hw, -.3f );
		Vector3 Pt( int i, Vector2 q ) { float push = i == k ? -.6f : i == end ? .6f : 0; return At( i, -q.x, q.y ) + new Vector3( l[i].t.x, l[i].t.y, 0 ) * push; }
		for ( int i = k; i < end; i++ )
		{
			int n = i + 1;
			for ( int a = 0; a + 1 < prof.Count; a++ )
			{
				bool low = a == 0 || a == prof.Count - 2; var p = prof[a]; var q = prof[a + 1];
				Face( low ? TILE : CONC, new[] { Pt( i, p.q ), Pt( n, p.q ), Pt( n, q.q ), Pt( i, q.q ) }.Reverse().ToArray(), new[] { new Vector2( i * 2, -p.along ), new Vector2( n * 2, -p.along ), new Vector2( n * 2, -q.along ), new Vector2( i * 2, -q.along ) }.Reverse().Select( v => v / (low ? 2.6f : 3.2f) ).ToArray() );
			}
			foreach ( int s in new[] { -1, 1 } )
			{   // raised walkway and its kerb face
				Vector3 K( int j, float off, float up ) => At( j, s * off, up ); var A = new[] { K( i, half - .02f, .2f ), K( n, half - .02f, .2f ), K( n, hw, .2f ), K( i, hw, .2f ) }; Face( CONC, s > 0 ? A : A.Reverse().ToArray() );
				var B = new[] { K( i, half - .02f, -.05f ), K( n, half - .02f, -.05f ), K( n, half - .02f, .2f ), K( i, half - .02f, .2f ) }; Face( CONC, s > 0 ? B : B.Reverse().ToArray() );
			}
			Into( steel, () => Bar( STEEL, At( i, hw - .28f, 3.75f ), At( n, hw - .28f, 3.75f ), .42f, .07f ) );
			if ( (i - k) % 4 == 2 ) foreach ( int s in new[] { -1, 1 } ) { var at = At( i, s * hw * .55f, wall + (top - wall) * .835f - .06f ); Put( "models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl", at, 0, tunnels, 1, Rotation.LookAt( new Vector3( l[i].t.x, l[i].t.y, 0 ) ), false ); }
			if ( (i - k) % 10 == 4 ) { Lamp( At( i, 0, 5.4f ), 17, new Color( 1f, .87f, .68f ) * 2.2f, tunnels ); lamps++; }
			if ( (i - k) % 40 == 39 || n == end ) { Flush( $"{road.id} lining", tunnels, true, 40 ); Drain( steel, "Cable tray", tunnels, false, Color.White ); }
		}
		foreach ( var (i, sign) in new[] { (k, 1), (end, -1) } )
		{
			if ( i == 0 || i == l.Length - 1 ) continue;
			var f = new Vector3( l[i].t.x, l[i].t.y, 0 ) * sign; var r = new Vector3( f.y, -f.x, 0 ); var o = l[i].p; float W = hw + 9, T = 11.2f, thick = 1.7f;
			Vector3 P( float x, float z, float d ) => o + r * x + Vector3.Up * z + f * d;
			void Front( float x0, float z0, float x1, float z1, float x2, float z2, float x3, float z3 ) => Face( CONC, new[] { P( x0, z0, -.62f ), P( x1, z1, -.62f ), P( x2, z2, -.62f ), P( x3, z3, -.62f ) }, new[] { new Vector2( x0, -z0 ) / 3.2f, new Vector2( x1, -z1 ) / 3.2f, new Vector2( x2, -z2 ) / 3.2f, new Vector2( x3, -z3 ) / 3.2f } );
			Front( hw, -1, W, -1, W, T, hw, T ); Front( -W, -1, -hw, -1, -hw, T, -W, T );
			for ( int a = 2; a + 3 < prof.Count; a++ ) { var p = prof[a].q; var q = prof[a + 1].q; Front( q.x, q.y, p.x, p.y, p.x, T, q.x, T ); }
			void Block( float x0, float x1, float z0, float z1, float d0, float d1 ) { Vector3 V( int b ) => P( (b & 1) == 0 ? x0 : x1, (b & 4) == 0 ? z0 : z1, (b & 2) == 0 ? d0 : d1 ); void Q( int a, int b, int c, int d ) => Quad( CONC, V( a ), V( b ), V( c ), V( d ) ); Q( 0, 1, 5, 4 ); Q( 3, 2, 6, 7 ); Q( 2, 0, 4, 6 ); Q( 1, 3, 7, 5 ); Q( 4, 5, 7, 6 ); Q( 0, 2, 3, 1 ); }
			Block( -W - .3f, W + .3f, T, T + .55f, -.95f, thick );                                                    // coping
			foreach ( int s in new[] { -1, 1 } ) { Block( s * W - .35f, s * W + .35f, -1, T, -.85f, thick ); Block( s * (hw + .75f) - .4f, s * (hw + .75f) + .4f, -1, T, -.9f, -.5f ); }   // pilasters
			Quad( CONC, P( -hw - 3, T, .4f ), P( hw + 3, T, .4f ), P( hw + 3, 15.5f, 5.2f ), P( -hw - 3, 15.5f, 5.2f ) );                                                                  // cover slab behind the headwall
			Block( -W, W, 8.2f, 8.5f, -.78f, -.5f );                                                                 // string course
			Block( -hw - 2.4f, hw + 2.4f, -.8f, -.2f, -4, 3.4f );                                                   // threshold slab
			Flush( $"{road.id} portal", tunnels, true );
		}
		k = end + 1;
	}
}
var env = Root( "Environment" );
foreach ( var g in scene.GetAllObjects( true ).Where( g => g.Parent == scene && g.Name is "Directional Light" or "Point Light" ).ToArray() ) g.DestroyImmediate();
// Engine water: draws the surface and gives swimming, buoyancy, waves and underwater fog.
WaterBody Water( string name, Vector3 centre, bool ocean, Vector2 size, float depth, float wave, float length )
{
	var w = new GameObject( false, name ); w.Parent = env; w.WorldPosition = centre * U; w.NetworkMode = NetworkMode.Never;
	var body = w.Components.Create<WaterBody>(); body.Ocean = ocean; body.Size = size * U; body.Depth = depth * U;
	body.Waves = wave > 0; body.WaveHeight = wave * U; body.WaveLength = length * U; body.WaveDirection = 70; body.Material = Material.Load( "materials/water/dark.water.vmat" );
	w.Enabled = true; return body;
}
Water( "Sable Sound", new Vector3( 0, -1100, 8 ), true, new Vector2( 2560, 2560 ), 40, .16f, 14 );
Water( "Corrow Lake", new Vector3( 900, 745, 124 ), false, new Vector2( 320, 230 ), 14, .04f, 6 );
var sun = new GameObject( true, "Sun" ); sun.Parent = env; sun.WorldRotation = Rotation.From( 47, 142, 0 );
var dl = sun.Components.Create<DirectionalLight>(); dl.LightColor = new Color( 1f, .93f, .82f ) * 1.6f; dl.SkyColor = new Color( .50f, .54f, .58f ); dl.Shadows = true; dl.ContactShadows = true;
var sky = new GameObject( true, "Sky" ); sky.Parent = env; var sb2 = sky.Components.Create<SkyBox2D>(); sb2.SkyMaterial = Material.Load( "materials/skybox/skybox_day_01.vmat" ); sb2.SkyIndirectLighting = true;
var fog = sky.Components.Create<GradientFog>(); fog.Color = new Color( .62f, .71f, .8f, .8f ); fog.StartDistance = 14000; fog.EndDistance = 210000; fog.Height = 14000; fog.FalloffExponent = 1.6f;
return new { faceTotal, rails, lamps, bores, seconds = clock.Elapsed.TotalSeconds };
