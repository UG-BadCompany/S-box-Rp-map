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

#line 1 "q_walk.cs"
var half = 16f; var outp = new List<string>();
SceneTrace Tr( Vector3 a, Vector3 b, float h = 72 ) => scene.Trace.Box( new BBox( new Vector3( -half, -half, 0 ), new Vector3( half, half, h ) ), a, b );
void Walk( string name, params Vector3[] w )
{
	var p = w[0] * U + Vector3.Up * 4; var d0 = Tr( p, p - Vector3.Up * 60 ).Run(); if ( d0.StartedSolid ) { outp.Add( name + ": starts solid in " + d0.GameObject?.Name ); return; } p = d0.EndPosition + Vector3.Up * .1f;
	for ( int k = 1; k < w.Length; k++ )
	{
		int guard = 0; while ( (w[k] * U - p).WithZ( 0 ).Length > 5 )
		{
			var dir = (w[k] * U - p).WithZ( 0 ).Normal; var q = p; if ( guard++ > 2500 ) { outp.Add( $"{name}: stuck guard leg {k} at {p / U}" ); return; }
			var flat = Tr( q, q + dir * 4 ).Run(); if ( !flat.Hit ) { var dn = Tr( flat.EndPosition, flat.EndPosition - Vector3.Up * 26 ).Run(); if ( !dn.Hit ) { outp.Add( $"{name}: FALL leg {k} at {p / U}" ); return; } if ( !dn.StartedSolid ) { p = dn.EndPosition + Vector3.Up * .1f; continue; } } var up = Tr( q, q + Vector3.Up * 18 ).Run(); var hi = up.EndPosition; var f = Tr( hi, hi + dir * 4 ).Run(); var land = Tr( f.EndPosition, f.EndPosition - Vector3.Up * 44 ).Run();
			if ( (f.EndPosition - hi).Length < .5f || land.StartedSolid ) { outp.Add( $"{name}: BLOCKED leg {k} at {(p / U).x:0.0},{(p / U).y:0.0},{(p / U).z:0.0} by {f.GameObject?.Name}" ); return; }
			if ( !land.Hit ) { outp.Add( $"{name}: FALL leg {k} at {p / U}" ); return; }
			p = land.EndPosition + Vector3.Up * .1f;
		}
	}
	outp.Add( $"{name}: ok, ends z {p.z / U:0.00}" );
}
Vector3 W( float x, float y, float z ) => new( x, y, z );
Walk( "workshop bay", W( 918, -343.4f, 22.3f ), W( 905, -343.4f, 22.4f ), W( 901, -343.4f, 22.4f ), W( 901, -334.5f, 22.4f ) );
Walk( "workshop part-lowered bay", W( 918, -338.6f, 22.3f ), W( 906, -338.6f, 22.4f ) );
Walk( "workshop side door", W( 914, -334f, 22.4f ), W( 907.8f, -334f, 22.4f ) );
Walk( "office", W( 1048.6f, -305, 22.3f ), W( 1048.6f, -299.2f, 23 ), W( 1048.6f, -296.7f, 23 ), W( 1050.4f, -296.8f, 23 ) );
Walk( "tower top", W( 970, -311.2f, 22.4f ), W( 979.9f, -311.2f, 27 ), W( 979.8f, -312.25f, 27 ), W( 974.3f, -312.25f, 30.6f ), W( 974.3f, -311.2f, 30.6f ), W( 979.8f, -311.2f, 33.5f ), W( 979.8f, -309.2f, 33.5f ), W( 973f, -309.2f, 33.5f ) );
Walk( "tower level 1", W( 970, -311.2f, 22.4f ), W( 979.9f, -311.2f, 27 ), W( 979.9f, -309.4f, 27 ) );
Walk( "tower level 2", W( 979.9f, -312.25f, 27.6f ), W( 974.3f, -312.25f, 30.6f ), W( 974.3f, -309.4f, 30.6f ), W( 978f, -309.4f, 30.6f ) );
Walk( "crusher south", W( 948, -310.46f, 22.4f ), W( 942.4f, -310.46f, 24.6f ), W( 938, -310.0f, 24.6f ) ); Walk( "crusher north", W( 948, -302.72f, 22.4f ), W( 942.4f, -302.72f, 24.6f ), W( 938, -303.2f, 24.6f ) );
Walk( "control cabin", W( 920.8f, -299f, 22.9f ), W( 929.5f, -299f, 27.6f ), W( 929.55f, -299.3f, 27.6f ), W( 931.4f, -299.3f, 27.6f ) );
Walk( "feed walkway", W( 948f, -304f, 22.3f ), W( 943.9f, -304f, 22.3f ), W( 943.9f, -305.4f, 22.3f ), W( 949.8f, -305.26f, 25 ), W( 976.6f, -305.2f, 33 ), W( 977f, -303.8f, 33.5f ) );
Walk( "tip ramp", W( 884, -306.5f, 23.8f ), W( 926, -306.5f, 27.2f ) );
Walk( "ramp to floor", W( 1069.2f, -349f, 23.4f ), W( 1060, -338, 22.3f ), W( 992, -352, 22.3f ), W( 944, -384, 22.3f ) );
Walk( "weighbridge", W( 1066, -314.05f, 22.3f ), W( 1040, -314.05f, 22.3f ) );
int hits = 0; float lo = 1e9f, hi2 = -1e9f; var who = new HashSet<string>();
for ( float x = 942; x <= 1042; x += 2 ) for ( float y = -386; y <= -318; y += 2 ) { var t = scene.Trace.Ray( W( x, y, 200 ) * U, W( x, y, 10 ) * U ).Run(); if ( !t.Hit ) { hits++; continue; } float z = t.EndPosition.z / U; lo = MathF.Min( lo, z ); hi2 = MathF.Max( hi2, z ); who.Add( t.GameObject?.Name ); }
var doors = scene.GetAllObjects( true ).First( g => g.Name == "Kessler Quarry" && g.Parent == scene ).GetAllObjects( true ).Where( g => g.Components.Get<Sandbox.Mapping.Door>() != null ).ToArray(); foreach ( var d in doors ) { var a = d.Components.Get<Sandbox.Mapping.Door>().TargetAngle; var tr = new Transform( d.WorldPosition, d.WorldRotation * Rotation.FromYaw( a ), 1 ); var tip = tr.PointToWorld( new Vector3( 0, -47, 0 ) * d.WorldScale ) / U; outp.Add( $"door hinge {d.WorldPosition / U} closed tip {tip}" ); }
return new { outp, build = new { lo, hi2, miss = hits, who } };
