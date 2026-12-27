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

#line 1 "mtest.cs"
// read only: player-sized walk along every drive and sealing rays from inside
var rt = scene.GetAllObjects( true ).First( g => g.Name == "Copperhead Mine" && g.Parent == scene ); var set = new HashSet<GameObject>( rt.GetAllObjects( true ) );
var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/mine_paths.json" ) ) ).RootElement;
var res = new List<string>(); var line = new List<string>(); var leaks = new List<string>(); var rng = new Random( 5 ); int rays = 0, steps = 0; var hull = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) );
foreach ( var d in doc.EnumerateArray() )
{
	string id = d.GetProperty( "id" ).GetString(); var p = d.GetProperty( "p" ).EnumerateArray().Select( a => { var q = a.EnumerateArray().Select( x => x.GetSingle() ).ToArray(); return new Vector3( q[0], q[1], q[2] ); } ).ToArray(); bool walk = d.GetProperty( "walk" ).GetBoolean();
	if ( id == "collapsed drift" ) p = p.Where( q => q.x < -716 || q.x > -707 ).ToArray();
	if ( walk )
	{
		var live = new Dictionary<int, Vector3>(); bool begun = false;
		for ( int i = 0; i < p.Length; i++ )
		{
			var d2 = (p[Math.Min( p.Length - 1, i + 1 )] - p[Math.Max( 0, i - 1 )]).WithZ( 0 ).Normal; var s = new Vector3( -d2.y, d2.x, 0 ); var next = new Dictionary<int, Vector3>(); string why = "";
			for ( int o = -5; o <= 5; o++ )
			{
				var q = p[i] + s * o * .35f; var g = scene.Trace.Box( hull, q * U + Vector3.Up * 10, q * U - Vector3.Up * 40 ).Run(); if ( g.StartedSolid ) { if ( o == 0 ) why = "solid " + g.GameObject?.Name; continue; } var foot = g.EndPosition; if ( !g.Hit ) continue; if ( !begun ) { next[o] = foot; continue; }
				foreach ( var (k, c) in live ) { if ( Math.Abs( k - o ) > 2 || MathF.Abs( foot.z - c.z ) > 18 + (p[i] - p[i - 1]).Length * 20 ) continue; var z = MathF.Max( c.z, foot.z ) + 4; if ( !scene.Trace.Box( hull, c.WithZ( z ), foot.WithZ( z ) ).Run().Hit ) { next[o] = foot; break; } else why += " hit"; }
			}
			steps++; if ( next.Count == 0 ) { res.Add( $"{id} no way past {p[i].x:0.0},{p[i].y:0.0},{p[i].z:0.0}: {why}" ); begun = false; } else { begun = true; live = next; }
		}
	}
	for ( int i = 0; i < p.Length; i += 2 ) for ( int k = 0; k < 40; k++ )
	{
		var v = Vector3.Random.Normal; var o = (p[i] + Vector3.Up * 1.5f) * U; var t = scene.Trace.Ray( o, o + v * 90 * U ).Radius( .4f ).Run(); rays++; if ( t.StartedSolid ) continue;
		if ( !t.Hit || !set.Contains( t.GameObject ) ) { var e = p[i]; if ( e.x < -809 && e.z > 60 || e.x < -760 && e.z > 60 && v.x < -.9f || MathF.Abs( e.x + 843 ) < 3 && v.z > .7f || e.x < -755 && e.z > 75 || e.x < -744 && e.y < -978 && e.z > 75 && v.x < .3f ) continue; if ( leaks.Count < 25 ) leaks.Add( $"{id} {e.x:0},{e.y:0},{e.z:0} dir {v.x:0.0},{v.y:0.0},{v.z:0.0} -> {(t.Hit ? t.GameObject.Name + $" {t.EndPosition.x / U:0},{t.EndPosition.y / U:0},{t.EndPosition.z / U:0}" : "nothing")}" ); }
	}
}
// The exact centre line, as the play-mode walker takes it, low hull: nothing may stand higher than 4 inches
foreach ( var d in doc.EnumerateArray() ) if ( d.GetProperty( "walk" ).GetBoolean() )
{
	string id = d.GetProperty( "id" ).GetString(); var p = d.GetProperty( "p" ).EnumerateArray().Select( a => { var q = a.EnumerateArray().Select( x => x.GetSingle() ).ToArray(); return new Vector3( q[0], q[1], q[2] ); } ).ToArray(); Vector3? c = null; int n = 0;
	for ( int i = 0; i + 1 < p.Length; i++ ) for ( int k = 0; k < 4; k++ ) { var q = p[i] + (p[i + 1] - p[i]) * k / 4; var g = scene.Trace.Box( hull, q * U + Vector3.Up * 10, q * U - Vector3.Up * 40 ).Run(); if ( g.StartedSolid ) { line.Add( $"{id} in {g.GameObject?.Name} {q}" ); c = null; continue; } if ( c is Vector3 a ) { float z = MathF.Max( a.z, g.EndPosition.z ) + 4; var t2 = scene.Trace.Box( hull, a.WithZ( z ), g.EndPosition.WithZ( z ) ).Run(); if ( t2.Hit || MathF.Abs( g.EndPosition.z - a.z ) > 6 ) line.Add( $"{id} at {q} {t2.GameObject?.Name} step {g.EndPosition.z - a.z:0.0}in" ); } c = g.EndPosition; n++; }
}
// car-sized box, 1.9 x 4.4 x 1.6 m, from the yard to the player chamber
var car = new List<string>(); var route = new[] { new Vector3( -815.5f, -916, 0 ), new Vector3( -817.5f, -926, 0 ), new Vector3( -814.8f, -933.6f, 0 ), new Vector3( -809, -934.4f, 0 ), new Vector3( -790, -935.4f, 0 ), new Vector3( -779, -938.4f, 0 ), new Vector3( -774, -940.5f, 0 ), new Vector3( -771.5f, -945, 0 ), new Vector3( -771, -960, 0 ) };
for ( int i = 0; i + 1 < route.Length; i++ ) { Vector3 F( Vector3 q ) { var g = scene.Trace.Ray( q.WithZ( i < 2 ? 75 : 68 ) * U, q.WithZ( 60 ) * U ).Run(); return g.EndPosition + Vector3.Up * (i < 2 ? 34 : 22); } var a = F( route[i] ); var b = F( route[i + 1] ); var r = Rotation.LookAt( (b - a).WithZ( 0 ) ); var t2 = scene.Trace.Box( new BBox( new Vector3( -87, -37, 0 ), new Vector3( 87, 37, 52 ) ), a, b ).Rotated( r ).Run(); car.Add( t2.StartedSolid ? "solid " + t2.GameObject?.Name : t2.Hit ? $"hit {t2.GameObject?.Name} {t2.EndPosition / U}" : "clear" ); }
int baseHits = 0; for ( float x = -780; x <= -762; x += 1 ) for ( float y = -968.8f; y <= -953.2f; y += 1 ) if ( scene.Trace.Ray( new Vector3( x, y, 66.4f ) * U, new Vector3( x, y, 70 ) * U ).Radius( 8 ).Run().Hit ) baseHits++;
int fan = 0; var gaps = new List<string>(); foreach ( var (e, z) in new[] { (new Vector3( -688, -954, 0 ), 63f), (new Vector3( -771, -961, 0 ), 69f), (new Vector3( -652, -961, 0 ), 60f), (new Vector3( -631, -961, 0 ), 59.5f), (new Vector3( -723, -948, 0 ), 68f) } ) for ( int i = 0; i < 60000; i++ ) { fan++; float zz = 1 - 2 * (i + .5f) / 60000, a = i * 2.39996f, q = MathF.Sqrt( 1 - zz * zz ); var o = e.WithZ( z ) * U; var t = scene.Trace.Ray( o, o + new Vector3( q * MathF.Cos( a ), q * MathF.Sin( a ), zz ) * 90 * U ).Run(); if ( !t.Hit || !set.Contains( t.GameObject ) ) gaps.Add( $"{e.x} {q * MathF.Cos( a ):0.000},{q * MathF.Sin( a ):0.000},{zz:0.000}" ); }
return new { line, fan, gapCount = gaps.Count, gaps = gaps.Take( 12 ), car, baseHits, steps, rays, problems = res.Take( 40 ), leaks };
