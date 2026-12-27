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

#line 1 "caves.cs"
// Ironvale County natural caves: Smugglers' Cove, Blackpine Cavern and the hermit's den. Run: python sb.py cs lib.cs caves.cs
// Each cave is a signed distance field (tubes, rooms, noise, strata, dripstone) turned into one welded rock skin with surface nets.
// g < 0 is rock, g > 0 is air. The script also writes tools/holes_caves.json (terrain openings), which world.cs applies.
// Metres, X east, Y north.
const string RA = "cliff_rock_a", RB = "cliff_rock_b", RC = "cliff_rock_c", FR = "floor_rock_a", GRAV = "floor_gravel_sand_a", GRAVB = "floor_gravel_b", DIRT = "floor_dirt_a", DIRTB = "floor_dirt_b";
await Mats( RA, RB, RC, FR, GRAV, GRAVB, DIRT, DIRTB );
repeat[RA] = repeat[RB] = repeat[RC] = 4.2f; repeat[FR] = 3.2f; repeat[GRAV] = repeat[GRAVB] = 2.6f; repeat[DIRT] = repeat[DIRTB] = 2.8f;
const float AUTO = -999;   // floor height taken from the terrain

float Sm( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
float Hs( int x, int y, int z ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + z * 1440662683); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 8388607.5f - 1; } }
float N3( float x, float y, float z )
{
	int ix = (int)MathF.Floor( x ), iy = (int)MathF.Floor( y ), iz = (int)MathF.Floor( z ); float fx = x - ix, fy = y - iy, fz = z - iz;
	fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy); fz = fz * fz * (3 - 2 * fz);
	float L( float a, float b, float t ) => a + (b - a) * t;
	return L( L( L( Hs( ix, iy, iz ), Hs( ix + 1, iy, iz ), fx ), L( Hs( ix, iy + 1, iz ), Hs( ix + 1, iy + 1, iz ), fx ), fy ), L( L( Hs( ix, iy, iz + 1 ), Hs( ix + 1, iy, iz + 1 ), fx ), L( Hs( ix, iy + 1, iz + 1 ), Hs( ix + 1, iy + 1, iz + 1 ), fx ), fy ), fz );
}
float SMin( float a, float b, float k ) { float h = MathF.Max( k - MathF.Abs( a - b ), 0 ) / k; return MathF.Min( a, b ) - h * h * k * .25f; }
float SMax( float a, float b, float k ) => -SMin( -a, -b, k );
float P4( float x ) { x *= x; return x * x; }

// ---- cave under construction
var segs = new List<(Vector3 a, Vector3 b, float wa, float wb, float ha, float hb, float amp)>();
var rooms = new List<(Vector3 c, float rx, float ry, float cs, float sn, float h, float amp)>();
var digs = new List<(Vector2 a, Vector2 b, float r, float z)>();
var cones = new List<(Vector3 a, Vector3 b, float ra, float rb)>();
var ramps = new List<(float x, float z, float slope, float y0, float y1)>();   // bank rising towards +x from (x, z), full width between y0 and y1
var mouths = new List<(Vector3 p, Vector2 dir, float shell)>();
var holeCells = new HashSet<(int i, int j)>();
var paths = new List<(string name, List<Vector3> pts)>();
var notes = new List<string>();
Vector3 V( float x, float y, float z ) => new( x, y, z );
var root = Root( "Caves" ); GameObject cur = root;

// Winding passage. Each node: x, y, floor, half-width, height.
void Path( string name, float amp, params (float x, float y, float z, float w, float h)[] n )
{
	for ( int i = 0; i < n.Length; i++ ) if ( n[i].z == AUTO ) n[i].z = Ground( n[i].x, n[i].y ) + .05f;
	var pts = new List<(Vector3 p, float w, float h)>();
	for ( int i = 0; i + 1 < n.Length; i++ )
	{
		var a = n[Math.Max( 0, i - 1 )]; var b = n[i]; var c = n[i + 1]; var d = n[Math.Min( n.Length - 1, i + 2 )]; int k = Math.Max( 2, (int)(new Vector2( c.x - b.x, c.y - b.y ).Length / 1.1f) );
		for ( int s = 0; s < k; s++ )
		{
			float t = s / (float)k, t2 = t * t, t3 = t2 * t; float CR( float q, float r, float u, float v ) => .5f * (2 * r + (u - q) * t + (2 * q - 5 * r + 4 * u - v) * t2 + (3 * r - q - 3 * u + v) * t3);
			pts.Add( (V( CR( a.x, b.x, c.x, d.x ), CR( a.y, b.y, c.y, d.y ), b.z + (c.z - b.z) * t ), b.w + (c.w - b.w) * Sm( 0, 1, t ), b.h + (c.h - b.h) * Sm( 0, 1, t )) );
		}
	}
	var e = n[^1]; pts.Add( (V( e.x, e.y, e.z ), e.w, e.h) );
	for ( int i = 0; i + 1 < pts.Count; i++ ) segs.Add( (pts[i].p, pts[i + 1].p, pts[i].w, pts[i + 1].w, pts[i].h, pts[i + 1].h, amp) );
	if ( name != "" ) paths.Add( (name, pts.Select( q => q.p ).ToList()) );   // unnamed: shapes the rock, but is not a walking line
}
void Room( float x, float y, float z, float rx, float ry, float yaw, float h, float amp ) => rooms.Add( (V( x, y, z ), rx, ry, MathF.Cos( yaw * MathF.PI / 180 ), MathF.Sin( yaw * MathF.PI / 180 ), h, amp) );

// air with floor, air without floor, floor height
(float air, float nf, float F) Field( Vector3 p, (Vector3 a, Vector3 b, float wa, float wb, float ha, float hb, float amp)[] sg, (Vector3 c, float rx, float ry, float cs, float sn, float h, float amp)[] rm, (Vector2 a, Vector2 b, float r, float z)[] dg, (Vector3 a, Vector3 b, float ra, float rb)[] cn )
{
	float d = 50, core = 50, sw = 0, sf = 0, sa = 0;
	foreach ( var s in sg )
	{
		float ax = s.b.x - s.a.x, ay = s.b.y - s.a.y, l2 = ax * ax + ay * ay, t = l2 < 1e-4f ? 0 : Math.Clamp( ((p.x - s.a.x) * ax + (p.y - s.a.y) * ay) / l2, 0, 1 );
		float qx = p.x - s.a.x - ax * t, qy = p.y - s.a.y - ay * t, dist = MathF.Sqrt( qx * qx + qy * qy ), f = s.a.z + (s.b.z - s.a.z) * t, w = s.wa + (s.wb - s.wa) * t, h = s.ha + (s.hb - s.ha) * t;
		float dz = p.z - (f + h * .4f), rz = dz > 0 ? h * .6f : h * 1.5f, u = dist / w, v = dz / rz, k = MathF.Sqrt( u * u + v * v ), len = MathF.Sqrt( dist * dist + dz * dz );
		float sd = k < .05f ? -MathF.Min( w, rz ) : (k - 1) * len / k; d = MathF.Min( d, sd );
		float cz = p.z - (f + 1.2f); if ( dist < 2 && MathF.Abs( cz ) < 3 ) { float ck = MathF.Pow( P4( dist / .92f ) + P4( cz / 1.5f ), .25f ); core = MathF.Min( core, (ck - 1) * .92f ); }
		float ww = MathF.Exp( -2.2f * MathF.Max( 0, dist - w ) - .9f * MathF.Max( 0, MathF.Abs( p.z - f - 1 ) - 3.5f ) - .6f * dist ) + 1e-9f; sw += ww; sf += ww * f; sa += ww * s.amp;
	}
	foreach ( var r in rm )
	{
		float x = p.x - r.c.x, y = p.y - r.c.y, lx = x * r.cs + y * r.sn, ly = y * r.cs - x * r.sn, dz = p.z - (r.c.z + r.h * .25f), rz = dz > 0 ? r.h * .75f : r.h * 1.4f;
		float pl = MathF.Sqrt( lx * lx / (r.rx * r.rx) + ly * ly / (r.ry * r.ry) ), v = MathF.Abs( dz ) / rz, k = MathF.Pow( MathF.Pow( pl, 2.5f ) + MathF.Pow( v, 2.5f ), .4f ), len = MathF.Sqrt( x * x + y * y + dz * dz );
		float sd = k < .05f ? -MathF.Min( r.rx, rz ) : (k - 1) * len / k; d = SMin( d, sd, 1f );
		float ww = MathF.Exp( -1.6f * MathF.Max( 0, (pl - 1) * MathF.Min( r.rx, r.ry ) ) - .9f * MathF.Max( 0, MathF.Abs( p.z - r.c.z - 1 ) - r.h ) ) * 1.5f + 1e-9f; sw += ww; sf += ww * r.c.z; sa += ww * r.amp;
	}
	float F = sw > 0 ? sf / sw : -900, amp = sw > 0 ? sa / sw : 0;
	if ( MathF.Abs( d ) < 4 )
	{
		// broad bulges, ribs, cobble-sized detail, then sloping rock beds that stand out as ledges
		float big = N3( p.x / 4.6f, p.y / 4.6f, p.z / 3.4f ) * .9f + N3( p.x / 2.1f + 40, p.y / 2.1f, p.z / 1.7f ) * .5f, rib = (1 - MathF.Abs( N3( p.x / 1.7f, p.y / 1.7f + 90, p.z / 1.4f ) )); rib = rib * rib * .62f - .3f; float fine = N3( p.x / .7f, p.y / .7f, p.z / .6f + 50 ) * .16f;
		float bed = (p.z + p.x * .13f - p.y * .08f + N3( p.x / 7, p.y / 7, 3 ) * .8f) / 1.5f, fr = bed - MathF.Floor( bed ), ledge = (fr < .8f ? fr / .8f : (1 - fr) / .2f) * .5f * (.3f + .7f * Math.Clamp( N3( p.x / 6 + 9, p.y / 6, p.z / 6 ) + .5f, 0, 1 ));
		// jointed blocks: whole pieces of the bed stand forward or have dropped out
		float jx = (p.x * .86f + p.y * .5f) / 1.9f + N3( p.x / 3, p.y / 3, p.z / 3 ) * .35f, jy = (p.y * .86f - p.x * .5f) / 1.7f + N3( p.x / 3, p.y / 3, p.z / 3 + 30 ) * .35f; fine += Hs( (int)MathF.Floor( jx ), (int)MathF.Floor( jy ), (int)MathF.Floor( bed ) ) * .32f;
		d += amp * (big + rib + fine + ledge - .1f);
	}
	F += N3( p.x / 2.6f, p.y / 2.6f, 7 ) * .12f + N3( p.x / 1.1f, p.y / 1.1f, 17 ) * .06f;
	float dry = F; foreach ( var g in dg ) { var ab = g.b - g.a; var q = new Vector2( p.x, p.y ) - g.a; float t = Math.Clamp( Vector2.Dot( q, ab ) / MathF.Max( .001f, ab.LengthSquared ), 0, 1 ), e = (q - ab * t).Length / g.r + N3( p.x / 2.2f, p.y / 2.2f, 31 ) * .16f; F = MathF.Min( F, dry + (MathF.Min( dry, g.z ) - dry) * Sm( 1, .45f, e ) ); }
	foreach ( var r in ramps ) if ( p.x > r.x - 1 ) { float w = Sm( r.y0 - 2.5f, r.y0, p.y ) * Sm( r.y1 + 2.5f, r.y1, p.y ) * Sm( r.x - 1, r.x, p.x ); F += (MathF.Min( dry, r.z + MathF.Max( 0, p.x - r.x ) * r.slope ) - F) * w; }
	foreach ( var c in cn )
	{
		var ab = c.b - c.a; float t = Math.Clamp( Vector3.Dot( p - c.a, ab ) / ab.LengthSquared, 0, 1 ), sd = (p - c.a - ab * t).Length - (c.ra + (c.rb - c.ra) * t) + N3( p.x / .5f, p.y / .5f, p.z / 1.1f ) * .09f; d = SMax( d, -sd, .35f );
	}
	float air = MathF.Min( SMax( d, F - p.z, .3f ), MathF.Max( core, F - p.z ) ); return (air, MathF.Min( d, core ), F);
}

var fieldOf = new Dictionary<string, Func<Vector3, (float air, float nf, float F)>>(); int totalQuads = 0; float minCover = 99; string coverAt = ""; var mine = new List<GameObject>();
// Flush with per-vertex shading. A half-edge is matched to its corner by its texture coordinate.
void Skin( string name, List<(string m, Vector3[] p, Vector2[] uv, Color32[] col)> q, float smooth, Color tint )
{
	if ( q.Count == 0 ) return; var c = Vector3.Zero; foreach ( var f in q ) c += f.p[0]; c /= q.Count; c = V( MathF.Round( c.x ), MathF.Round( c.y ), MathF.Round( c.z ) );
	var go = new GameObject( false, name ); go.Parent = cur; go.WorldPosition = c * U; go.Tags.Add( "world" ); var mesh = new PolygonMesh(); var weld = new Dictionary<(int, int, int), HalfEdgeMesh.VertexHandle>();
	foreach ( var (m, p0, uv0, col0) in q )
	{
		// corners that fall on the same welded vertex are dropped
		(int, int, int) Key( Vector3 z ) { var l = (z - c) * U; return ((int)MathF.Round( l.x * 8 ), (int)MathF.Round( l.y * 8 ), (int)MathF.Round( l.z * 8 )); } var ks = p0.Select( Key ).ToArray(); var use = Enumerable.Range( 0, ks.Length ).Where( i => Array.IndexOf( ks, ks[i] ) == i ).ToArray(); if ( use.Length < 3 ) continue;
		var p = use.Select( i => p0[i] ).ToArray(); var uv = use.Select( i => uv0[i] ).ToArray(); var col = use.Select( i => col0[i] ).ToArray();
		var v = p.Select( z => { var l = (z - c) * U; var k = ((int)MathF.Round( l.x * 8 ), (int)MathF.Round( l.y * 8 ), (int)MathF.Round( l.z * 8 )); if ( !weld.TryGetValue( k, out var h ) ) weld[k] = h = mesh.AddVertex( l ); return h; } ).ToArray();
		var face = mesh.AddFace( v ); if ( !face.IsValid ) face = mesh.AddFace( mesh.AddVertices( p.Select( z => (z - c) * U ).ToArray() ) ); if ( !face.IsValid ) continue;
		mesh.SetFaceMaterial( face, matCache[m] ); mesh.SetFaceTextureCoords( face, uv );
		foreach ( var he in mesh.GetFaceEdges( face ) ) { var tc = mesh.GetTextureCoord( he ); int best = 0; float bd = 1e9f; for ( int i = 0; i < uv.Length; i++ ) { float e = (tc - uv[i]).LengthSquared; if ( e < bd ) { bd = e; best = i; } } mesh.SetVertexColor( he, col[best] ); }
	}
	var mc = go.Components.Create<MeshComponent>(); mc.Static = true; mc.SmoothingAngle = smooth; mc.Color = tint; mc.Collision = MeshComponent.CollisionType.Mesh; mc.Mesh = mesh; go.Enabled = true; faceTotal += q.Count;
}

async Task Build( string name, Vector3 lo, Vector3 hi, float h, Func<Vector3, string> rock, Func<Vector3, string> ground, Color inner )
{
	cancellationToken.ThrowIfCancellationRequested();
	int nx = (int)((hi.x - lo.x) / h) + 1, ny = (int)((hi.y - lo.y) / h) + 1, nz = (int)((hi.z - lo.z) / h) + 1; const int B = 8; var g = new float[nx * ny * nz]; Array.Fill( g, -9 );
	var sgA = segs.ToArray(); var rmA = rooms.ToArray(); var dgA = digs.ToArray(); var cnA = cones.ToArray(); var mo = mouths.ToArray(); float R = B * h * .87f;
	int bx = (nx + B - 1) / B, by = (ny + B - 1) / B, bz = (nz + B - 1) / B;
	bool Zone( float x, float y, float r ) { foreach ( var m in mo ) if ( (m.p.x - x) * (m.p.x - x) + (m.p.y - y) * (m.p.y - y) < (17 + r) * (17 + r) ) return true; return false; }
	// rock shell and threshold slab standing proud of the hillside round each mouth
	float Shell( Vector3 p, float air, float nf, float F )
	{
		float best = 50;
		foreach ( var m in mo )
		{
			float dx = p.x - m.p.x, dy = p.y - m.p.y; if ( dx * dx + dy * dy > 17 * 17 ) continue; float s = dx * m.dir.x + dy * m.dir.y, side = MathF.Abs( dx * m.dir.y - dy * m.dir.x );
			float T = m.shell + N3( p.x / 2.4f, p.y / 2.4f, p.z / 2.2f + 70 ) * .9f + N3( p.x / .9f, p.y / .9f, p.z / .8f + 20 ) * .3f, lip = N3( p.x / 1.9f + 5, p.y / 1.9f, p.z / 1.7f ) * .95f + N3( p.x / .7f, p.y / .7f, p.z / .7f ) * .22f - side * .14f;
			float a = SMax( nf - T, s - lip + MathF.Max( 0, p.z - F ) * .3f, .6f ), b = MathF.Max( p.z - F, MathF.Max( nf - 1.1f, s - (m.p.y < -1000 ? 7.9f : 4.6f) ) ); best = MathF.Min( best, MathF.Min( SMax( a, -(s + 9), .5f ), b ) );
		}
		return best;
	}
	float Full( Vector3 p, (Vector3 a, Vector3 b, float wa, float wb, float ha, float hb, float amp)[] s, (Vector3 c, float rx, float ry, float cs, float sn, float h, float amp)[] r, (Vector2 a, Vector2 b, float r, float z)[] d, (Vector3 a, Vector3 b, float ra, float rb)[] c, bool zone )
	{
		var (air, nf, F) = Field( p, s, r, d, c ); if ( !zone ) return -air; float hill = p.z - (Ground( p.x, p.y ) - .34f), sh = Shell( p, air, nf, F ); return MathF.Max( -air, MathF.Min( hill, sh ) );
	}
	((Vector3 a, Vector3 b, float wa, float wb, float ha, float hb, float amp)[], (Vector3 c, float rx, float ry, float cs, float sn, float h, float amp)[], (Vector2 a, Vector2 b, float r, float z)[], (Vector3 a, Vector3 b, float ra, float rb)[]) Near( Vector3 c, float r )
		=> (sgA.Where( s => { var m = (s.a + s.b) / 2; float q = r + 5 + MathF.Max( s.wa, s.wb ), dx = m.x - c.x, dy = m.y - c.y; return dx * dx + dy * dy < q * q && MathF.Abs( c.z - m.z - s.ha * .5f ) < r + 6 + s.ha; } ).ToArray(),
			rmA.Where( s => { float q = r + 6 + MathF.Max( s.rx, s.ry ); return (s.c - c).WithZ( 0 ).LengthSquared < q * q && MathF.Abs( c.z - s.c.z - s.h * .5f ) < r + 6 + s.h; } ).ToArray(),
			dgA.Where( s => { var ab = s.b - s.a; var w = new Vector2( c.x, c.y ) - s.a; float t = Math.Clamp( Vector2.Dot( w, ab ) / MathF.Max( .001f, ab.LengthSquared ), 0, 1 ); return (w - ab * t).Length < r + s.r * 1.3f; } ).ToArray(),
			cnA.Where( s => { var m = (s.a + s.b) / 2; return (m - c).Length < r + (s.a - s.b).Length / 2 + 1 + MathF.Max( s.ra, s.rb ); } ).ToArray());
	var hill0 = new List<(int, int)>();
	await Task.Run( () =>
	{
		// terrain cells to open: where the ground surface lies inside a mouth
		var all = Near( (lo + hi) / 2, 500 );
		foreach ( var m in mo ) { int ci = (int)((m.p.x + 1280) / 1.25f), cj = (int)((m.p.y + 1280) / 1.25f); for ( int j = cj - 11; j <= cj + 11; j++ ) for ( int i = ci - 11; i <= ci + 11; i++ )
		{
			float x = (i + .5f) * 1.25f - 1280, y = (j + .5f) * 1.25f - 1280, s = (x - m.p.x) * m.dir.x + (y - m.p.y) * m.dir.y; if ( s > (m.p.y < -1000 ? 7.5f : 4.2f) || s < -11 ) continue; bool open = false;
			for ( int k = 0; k < 9 && !open; k++ ) { float qx = x + (k % 3 - 1) * .625f, qy = y + (k / 3 - 1) * .625f, z = Ground( qx, qy ); var (a, nf, F) = Field( V( qx, qy, z ), all.Item1, all.Item2, all.Item3, all.Item4 ); if ( nf < .8f && z > F + .05f ) open = true; }
			if ( open ) foreach ( var (di, dj) in new[] { (0, 0), (-1, 0), (0, -1), (-1, -1) } ) if ( !hill0.Contains( (i + di, j + dj) ) ) hill0.Add( (i + di, j + dj) );   // the collision cell of a texel lies half a cell further north-east
		} }
		System.Threading.Tasks.Parallel.For( 0, bx * by * bz, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 10 }, b =>
		{
			int i0 = b % bx * B, j0 = b / bx % by * B, k0 = b / (bx * by) * B; var c = lo + V( i0 + B / 2, j0 + B / 2, k0 + B / 2 ) * h; bool zone = Zone( c.x, c.y, R ); var n = Near( c, R );
			if ( !zone && n.Item1.Length + n.Item2.Length == 0 ) return;
			for ( int k = k0; k < Math.Min( nz, k0 + B ); k++ ) for ( int j = j0; j < Math.Min( ny, j0 + B ); j++ ) for ( int i = i0; i < Math.Min( nx, i0 + B ); i++ ) { var p = lo + V( i, j, k ) * h; g[(k * ny + j) * nx + i] = Full( p, n.Item1, n.Item2, n.Item3, n.Item4, zone && Zone( p.x, p.y, 0 ) ); }
		} );
	} );
	foreach ( var c in hill0 ) holeCells.Add( c );
	bool HoleNear( float x, float y, float r ) { for ( float b = -r; b <= r; b += r ) for ( float a = -r; a <= r; a += r ) if ( holeCells.Contains( ((int)((x + a + 1280) / 1.25f), (int)((y + b + 1280) / 1.25f)) ) ) return true; return false; }
	int[] vid = new int[nx * ny * nz]; Array.Fill( vid, -1 ); var vp = new List<Vector3>();
	var quads = new List<(int a, int b, int c, int d)>();
	float Gs( Vector3 p ) { var q = (p - lo) / h; int i = Math.Clamp( (int)q.x, 0, nx - 2 ), j = Math.Clamp( (int)q.y, 0, ny - 2 ), k = Math.Clamp( (int)q.z, 0, nz - 2 ); float u = q.x - i, v = q.y - j, w = q.z - k; int o = (k * ny + j) * nx + i; float S( int a ) => (g[a] * (1 - u) + g[a + 1] * u) * (1 - v) + (g[a + nx] * (1 - u) + g[a + nx + 1] * u) * v; return S( o ) * (1 - w) + S( o + nx * ny ) * w; }
	Vector3 Grad( Vector3 p, float e ) => V( Gs( p + V( e, 0, 0 ) ) - Gs( p - V( e, 0, 0 ) ), Gs( p + V( 0, e, 0 ) ) - Gs( p - V( 0, e, 0 ) ), Gs( p + V( 0, 0, e ) ) - Gs( p - V( 0, 0, e ) ) );
	var outq = new Dictionary<(int, int, bool), List<(string, Vector3[], Vector2[], Color32[])>>(); int dropped = 0;
	await Task.Run( () =>
	{
		int[] co = { 0, 1, nx, nx + 1, nx * ny, nx * ny + 1, nx * ny + nx, nx * ny + nx + 1 }; int[,] ed = { { 0, 1 }, { 2, 3 }, { 4, 5 }, { 6, 7 }, { 0, 2 }, { 1, 3 }, { 4, 6 }, { 5, 7 }, { 0, 4 }, { 1, 5 }, { 2, 6 }, { 3, 7 } };
		for ( int k = 0; k < nz - 1; k++ ) for ( int j = 0; j < ny - 1; j++ ) for ( int i = 0; i < nx - 1; i++ )
		{
			int o = (k * ny + j) * nx + i; bool s0 = g[o] > 0; bool mix = false; for ( int c = 1; c < 8; c++ ) if ( g[o + co[c]] > 0 != s0 ) { mix = true; break; } if ( !mix ) continue;
			var sum = Vector3.Zero; int n = 0; for ( int e = 0; e < 12; e++ ) { int a = ed[e, 0], b = ed[e, 1]; float ga = g[o + co[a]], gb = g[o + co[b]]; if ( ga > 0 == gb > 0 ) continue; float t = ga / (ga - gb); var pa = V( a & 1, a >> 1 & 1, a >> 2 ); var pb = V( b & 1, b >> 1 & 1, b >> 2 ); sum += pa + (pb - pa) * t; n++; }
			vid[o] = vp.Count; vp.Add( lo + (V( i, j, k ) + sum / n) * h );
		}
		void Q( int a, int b, int c, int d, bool flip ) { if ( vid[a] < 0 || vid[b] < 0 || vid[c] < 0 || vid[d] < 0 ) return; quads.Add( flip ? (vid[a], vid[d], vid[c], vid[b]) : (vid[a], vid[b], vid[c], vid[d]) ); }
		int X = 1, Y = nx, Z = nx * ny;
		// g[o] is air when s is true, so the face then looks back towards o
		for ( int k = 1; k < nz - 1; k++ ) for ( int j = 1; j < ny - 1; j++ ) for ( int i = 1; i < nx - 1; i++ )
		{
			int o = (k * ny + j) * nx + i; bool s = g[o] > 0;
			if ( g[o + X] > 0 != s ) Q( o - Y - Z, o - Z, o, o - Y, s ); if ( g[o + Y] > 0 != s ) Q( o - X - Z, o - X, o, o - Z, s ); if ( g[o + Z] > 0 != s ) Q( o - X - Y, o - Y, o, o - X, s );
		}
		var col = new Color32[vp.Count];
		System.Threading.Tasks.Parallel.For( 0, vp.Count, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 10 }, i =>
		{
			var p = vp[i]; var n = Grad( p, h * .8f ).Normal; float ao = 0; foreach ( float d in new[] { .5f, 1.1f, 2.2f } ) ao += Math.Clamp( (Gs( p + n * d ) + .05f) / d, 0, 1 ) / 3;
			float damp = .9f + .16f * N3( p.x / 3.1f, p.y / 3.1f, p.z / 2.3f + 8 ) + .06f * N3( p.x / .7f, p.y / .7f, p.z / .7f ), v = Math.Clamp( (.34f + .72f * MathF.Pow( ao, .8f )) * damp, .2f, 1 ); col[i] = new Color( v, v * .985f, v * .96f ).ToColor32();
		} );
		var made = new (string m, Vector3[] p, Vector2[] uv, Color32[] col, float cover)[quads.Count];
		System.Threading.Tasks.Parallel.For( 0, quads.Count, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 10 }, qi =>
		{
			var (a, b, c, d) = quads[qi];
			var p = new[] { vp[a], vp[b], vp[c], vp[d] }; var m = (p[0] + p[1] + p[2] + p[3]) / 4; var nn = Vector3.Cross( p[2] - p[0], p[3] - p[1] ).Normal; var n = Near( m, 1 ); bool zone = Zone( m.x, m.y, 0 ); var f = Field( m, n.Item1, n.Item2, n.Item3, n.Item4 ); float gr = Ground( m.x, m.y ), cover = 99;
			bool keep = MathF.Abs( f.air ) < 2.2f;
			if ( zone ) { float sh = Shell( m, f.air, f.nf, f.F ), hl = m.z - (gr - .34f); if ( !keep && MathF.Abs( sh ) < h && m.z > gr - 1.1f ) keep = true; if ( !keep && MathF.Abs( hl ) < h && HoleNear( m.x, m.y, 1.3f ) ) keep = true; }
			else if ( keep && nn.z < -.3f && gr - m.z > 0 ) cover = gr - m.z;
			if ( !keep ) return;
			bool floor = nn.z > .3f && MathF.Abs( m.z - f.F ) < .5f && f.nf < -.45f || nn.z > .8f && MathF.Abs( m.z - f.F ) < .5f && f.nf < .15f; string mat = floor ? ground( m ) : rock( m ); float rp = repeat[mat];
			// projection follows the broad shape of the wall, so neighbouring faces share one texture direction
			var bn = Grad( m + nn * .3f, 1.1f ); if ( bn.LengthSquared < .01f ) bn = nn; float ax = MathF.Abs( bn.x ), ay = MathF.Abs( bn.y ), az = MathF.Abs( bn.z ) * .85f; if ( floor ) az = 9;
			if ( Vector3.Dot( bn.Normal, nn ) < .25f ) { ax = MathF.Abs( nn.x ); ay = MathF.Abs( nn.y ); az = floor ? 9 : MathF.Abs( nn.z ); }
			var uv = p.Select( q => (az >= ax && az >= ay ? new Vector2( q.x, -q.y ) : ax >= ay ? new Vector2( q.y, -q.z ) : new Vector2( q.x, -q.z )) / rp ).ToArray();
			made[qi] = (mat, p, uv, new[] { col[a], col[b], col[c], col[d] }, cover);
		} );
		foreach ( var q in made )
		{
			if ( q.m is null ) { dropped++; continue; } if ( q.cover < minCover ) { minCover = q.cover; coverAt = $"{name} {q.p[0]}"; }
			var key = ((int)MathF.Floor( q.p[0].x / 14 ), (int)MathF.Floor( q.p[0].y / 14 ), q.p[0].z > Ground( q.p[0].x, q.p[0].y ) - 1.6f); if ( !outq.TryGetValue( key, out var l ) ) outq[key] = l = new(); 
			// a strongly bent quad can fold over when it is triangulated, which leaves a pinhole: split it along the diagonal that folds least
			Vector3 Tn( int a, int b, int c ) => Vector3.Cross( q.p[b] - q.p[a], q.p[c] - q.p[a] ).Normal; float d0 = Vector3.Dot( Tn( 0, 1, 2 ), Tn( 0, 2, 3 ) ), d1 = Vector3.Dot( Tn( 1, 2, 3 ), Tn( 1, 3, 0 ) );
			if ( MathF.Min( d0, d1 ) > .7f ) l.Add( (q.m, q.p, q.uv, q.col) ); else foreach ( var ix in d0 > d1 ? new[] { new[] { 0, 1, 2 }, new[] { 0, 2, 3 } } : new[] { new[] { 1, 2, 3 }, new[] { 1, 3, 0 } } ) l.Add( (q.m, ix.Select( i => q.p[i] ).ToArray(), ix.Select( i => q.uv[i] ).ToArray(), ix.Select( i => q.col[i] ).ToArray()) );
		}
	} );
	int count = 0; foreach ( var (k, l) in outq ) { cancellationToken.ThrowIfCancellationRequested(); count += l.Count; for ( int i = 0; i < l.Count; i += 5000 ) Skin( $"{name} rock {k.Item1} {k.Item2}", l.Skip( i ).Take( 5000 ).ToList(), 50, k.Item3 ? Color.White : inner ); }
	totalQuads += count; notes.Add( $"{name}: {count} faces, {dropped} hidden faces dropped, {hill0.Count} terrain cells, {clock.Elapsed.TotalSeconds:0.0}s" );
	var rampHere = ramps.ToList(); fieldOf[name] = p => { if ( ramps.Count != rampHere.Count ) { ramps.Clear(); ramps.AddRange( rampHere ); } var n = Near( p, .5f ); return Field( p, n.Item1, n.Item2, n.Item3, n.Item4 ); };
	segs.Clear(); rooms.Clear(); digs.Clear(); ramps.Clear(); cones.Clear(); mouths.Clear();
}
GameObject Group( string n ) { cur = new GameObject( true, n ) { Parent = root }; cur.Tags.Add( "world" ); return cur; }
void Mouth( float x, float y, float z, float dx, float dy, float shell = 2.3f ) => mouths.Add( (V( x, y, z ), new Vector2( dx, dy ).Normal, shell) );

// ======== 1. Smugglers' Cove
var gCove = Group( "Smugglers Cove" );
Path( "cove mouth", .8f, (-371.5f, -1051.2f, AUTO, 1.3f, 3), (-375.2f, -1048.4f, 8.7f, 1.6f, 3.6f), (-376.8f, -1044.5f, 8.8f, 1.6f, 3.6f), (-377.3f, -1040, 8.9f, 1.6f, 3.6f), (-377.4f, -1034, 9, 1.6f, 3.6f), (-377.8f, -1026, 9, 1.6f, 3.6f), (-376, -1014, 9.3f, 1.6f, 3.6f), (-371.5f, -1007, 10, 1.6f, 3.6f) );
Path( "", .8f, (-371.5f, -1051.2f, AUTO, 1.3f, 3), (-375.2f, -1048.4f, 8.7f, 1.8f, 3.8f), (-379.6f, -1043.4f, 8.8f, 4.6f, 5), (-381, -1039, 8.9f, 5.4f, 5.4f), (-379.4f, -1034, 9, 5.6f, 6), (-378.4f, -1026, 9, 6, 7), (-376, -1014, 9.3f, 4, 5), (-371.5f, -1007, 10, 4, 5) );
Room( -383, -1019, 9, 12.5f, 13, 0, 9.5f, 1 );
Room( -371.5f, -1007, 10, 8.5f, 7, 20, 5.2f, .7f );
digs.Add( (new( -384.5f, -1064 ), new( -384.5f, -1034 ), 3.6f, 6.1f) ); digs.Add( (new( -386, -1031 ), new( -388.4f, -1019 ), 6.6f, 5.6f) );
Path( "", .5f, (-383, -1051, 8.8f, 1.7f, 4.4f), (-383, -1047, 8.8f, 1.7f, 4.6f), (-382.6f, -1041, 8.8f, 2, 5) );   // opens the sill so a swimmer comes straight in
ramps.Add( (-383.6f, 6.1f, .56f, -1047, -1031) );   // beach for swimmers: about 29 degrees from the channel bed up to the shelf
Mouth( -381.5f, -1043.5f, 8.9f, -.1f, -1, 2.8f );
Path( "cove back passage", .62f, (-371, -1006, 10, 1.6f, 2.8f), (-374.5f, -998.5f, 10.7f, .95f, 2.5f), (-383, -993, 13, 1.5f, 3), (-393, -987, 15.8f, 1.3f, 2.8f), (-399, -977, 18.8f, 1.7f, 3.2f), (-396, -967, 21.6f, 1.5f, 3), (-388, -961, 24.3f, 1.2f, 2.7f), (-386, -951, 27, 1.7f, 3.4f), (-388, -941, 29.5f, 1.4f, 2.8f), (-383, -932, 31.8f, 1.4f, 2.8f), (-374, -926, 33, 1.3f, 2.7f), (-366, -922, 33.1f, 1.2f, 2.5f), (-360.5f, -920.5f, 32.5f, 1.3f, 2.5f), (-355.5f, -920, AUTO, 1.3f, 2.5f) );
Room( -393, -962, 22.8f, 4, 3.4f, 30, 3.4f, .5f );
Mouth( -361.8f, -920.8f, 33.4f, 1, .15f );
await Build( "Cove", V( -412, -1060, 3 ), V( -346, -905, 48 ), .48f, p => p.y < -1040.5f || p.y > -923 || p.z > Ground( p.x, p.y ) - 1.2f ? RB : RA, p => p.y < -1000 ? GRAV : p.y > -926 ? DIRT : GRAVB, new Color( .80f, .79f, .77f ) );

// ======== 2. Blackpine Cavern
var gPine = Group( "Blackpine Cavern" );
Path( "pine upper", .62f, (-165, -675, AUTO, 1.7f, 2.9f), (-168, -671, 59.6f, 1.6f, 2.9f), (-172, -665, 58.6f, 1.3f, 2.7f), (-178, -659, 57, 1.8f, 3.4f), (-177, -651, 55.2f, .8f, 2.5f), (-170, -646, 53.5f, 1.9f, 3.6f), (-163, -640, 51.8f, 1.4f, 3), (-166, -632, 50.2f, 1.5f, 3.2f), (-175, -628, 48.8f, 2.4f, 4), (-182, -627, 48.5f, 2.5f, 4) );
Path( "pine lower", .62f, (-203, -706, AUTO, 1.5f, 2.6f), (-203.5f, -701, 47f, 1.4f, 2.6f), (-205, -691, 47.1f, 1.5f, 2.9f), (-210, -680, 47, 2.1f, 3.8f), (-206, -671, 46.8f, .8f, 2.5f), (-198, -664, 46.9f, 1.7f, 3.2f), (-196, -654, 47.4f, 1.3f, 2.8f), (-191, -644, 48.2f, 2.2f, 4), (-190, -634, 48.5f, 3, 5) );
Path( "pine gallery", .62f, (-196, -625, 48.5f, 2, 3.5f), (-204.5f, -623, 48.7f, 1.5f, 3), (-212, -620, 49.1f, .85f, 2.5f), (-221, -624, 49.7f, 1.5f, 3), (-228, -629, 50, 2, 3.5f) );
Room( -190, -625, 48.5f, 16, 14.5f, 0, 11.5f, 1 );
Room( -177.5f, -614, 48.5f, 7.5f, 6.5f, 20, 6, .8f );
Room( -228, -629, 50, 6.5f, 5.5f, 15, 5, .7f );
digs.Add( (new( -178.6f, -614.6f ), new( -176.4f, -613.2f ), 5, 46.2f) );
Mouth( -167, -672.4f, 59.6f, .6f, -.8f ); Mouth( -203.2f, -702.5f, 47.7f, 0, -1 );
var rnd = new Random( 7321 ); float Rn( float a, float b ) => a + (b - a) * (float)rnd.NextDouble();
// thick dripstone belongs to the rock itself; the player floor (-198..-183, -632..-617) stays clear
foreach ( var (x, y, r, col) in new[] { (-201.6f, -632.5f, .75f, true), (-179.6f, -635.4f, .8f, true), (-200.8f, -615.2f, .6f, true), (-184.6f, -609.9f, .55f, true), (-171.6f, -622.8f, .7f, true), (-195.6f, -610.9f, .5f, true), (-204.8f, -629.6f, .55f, true), (-181.8f, -620.6f, .5f, false), (-177.6f, -632.6f, .55f, false), (-196f, -636.2f, .5f, false), (-190.8f, -613f, .55f, false), (-203.4f, -618.6f, .5f, false), (-173.2f, -619.5f, .45f, false) } )
{
	if ( col ) { cones.Add( (V( x, y, 47.8f ), V( x + .15f, y, 53 ), r * 1.5f, r * .62f) ); cones.Add( (V( x + .15f, y, 53 ), V( x, y + .2f, 61 ), r * .62f, r * 2.1f) ); }
	else { float t = Rn( 1.6f, 3 ); cones.Add( (V( x, y, 47.8f ), V( x + Rn( -.15f, .15f ), y, 48.5f + t ), r * 1.35f, r * .3f) ); cones.Add( (V( x, y, 62 ), V( x, y, 48.5f + t + Rn( 2, 3.4f ) ), r * 2.4f, r * .25f) ); }
}
repeat[RB] = 6.2f;
await Build( "Pine", V( -240, -712, 42 ), V( -152, -600, 68 ), .5f, p => RB, p => p.z > 52.5f || p.y < -692 ? DIRT : GRAVB, new Color( .60f, .59f, .57f ) );

// ======== 3. The hermit's den on Old Ridge Trail
var gDen = Group( "Hermit Den" );
Path( "den", .45f, (453.2f, 539.1f, AUTO, 1.6f, 2.7f), (454.6f, 541.6f, 109.5f, 1.5f, 2.7f), (456.8f, 545.5f, 109.4f, 1.2f, 2.5f), (459, 549.5f, 109.3f, 1.6f, 3), (461, 554, 109.2f, 2, 3) );
Room( 461.5f, 554.5f, 109.2f, 5.6f, 4.8f, 25, 4, .6f ); Room( 466.6f, 558, 109.5f, 2.6f, 2.2f, 0, 2.8f, .4f );
Mouth( 454.9f, 542.1f, 109.5f, -.5f, -.87f, 2.1f );
repeat[RB] = 4.2f;
await Build( "Den", V( 442, 530, 104 ), V( 476, 568, 123 ), .34f, p => RB, p => DIRTB, new Color( .72f, .7f, .67f ) );

// terrain openings, one rectangle per run of cells
{
	// second line into the cove, for testing: in from the sea along the channel bed, then up the beach to the shelf
	{ var sea = new[] { V( -382.8f, -1052.5f, 5.6f ), V( -382.8f, -1050, 7.2f ), V( -382.8f, -1047, 6.6f ), V( -382.8f, -1043, 6.6f ), V( -382.8f, -1037, 6.6f ), V( -380.5f, -1036.5f, 7.9f ), V( -377.6f, -1036, 9 ) }; var l = new List<Vector3>(); for ( int i = 0; i + 1 < sea.Length; i++ ) for ( int k = 0; k < 4; k++ ) l.Add( sea[i] + (sea[i + 1] - sea[i]) * (k / 4f) ); l.Add( sea[^1] ); paths.Add( ("cove from the sea", l) ); }
	var rects = new List<string>(); var ci = System.Globalization.CultureInfo.InvariantCulture;
	foreach ( var row in holeCells.GroupBy( c => c.j ).OrderBy( r => r.Key ) ) { var xs = row.Select( c => c.i ).OrderBy( i => i ).ToList(); for ( int a = 0; a < xs.Count; ) { int b = a; while ( b + 1 < xs.Count && xs[b + 1] == xs[b] + 1 ) b++; float x0 = xs[a] * 1.25f - 1280, x1 = (xs[b] + 1) * 1.25f - 1280; rects.Add( string.Format( ci, "{{\"x\":{0:0.000},\"y\":{1:0.000},\"hx\":{2:0.000},\"hy\":0.5}}", (x0 + x1) / 2, (row.Key + .5f) * 1.25f - 1280, (x1 - x0) / 2 - .1f ) ); a = b + 1; } }
	System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/holes_caves.json" ), "[" + string.Join( ",\n", rects ) + "]" );
	System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/cave_paths.json" ), Json.Serialize( paths.Select( q => new { q.name, pts = q.pts.Select( v => new[] { v.x, v.y, v.z } ) } ) ) );
}
//DRESSING
// ======== Dressing
const string WOODT = "wood_a", IRONM = "metal_painted_black_a_hs", GLOW = "materials/sbox/fx/light_100.vmat", CLOTH = "plasterbark", WATERM = "materials/water/dark.water.vmat";
const string CRATEB = "models/sbox/warehouse/woodencrates/woodencrate_01.vmdl", MATT = "models/sbox/home/single_mattress/single_mattress.vmdl", BOOKS = "models/sbox/street/book_01/books_01.vmdl", BOOKS2 = "models/sbox/street/book_01/books_02.vmdl";
await Mats( WOODT, IRONM, GLOW, CLOTH ); repeat[WOODT] = 1.6f; repeat[CLOTH] = .9f; repeat[IRONM] = 1;
await Models( string.Join( " ", CRATEB, MATT, BOOKS, BOOKS2 ) + " lantern weapon_crate wooden_crate_01 wooden_crate_02 rock_scatter_pile_01 rock_scatter_pile_04 rock_scatter_pile_05 budleja pine_bush_regular_a pine_shrub_tall_a pine_bush_low_a beer_bottle woodaxe largesaucepan fryingpan storage_box_01 old_bench tallgrass_b debris_wood_01" );
var rd = new Random( 991 ); float Q( float a, float b ) => a + (b - a) * (float)rd.NextDouble(); int lamps = 0, lost = 0;
float FloorAt( string c, float x, float y, float near )
{
	var fd = fieldOf[c]; float z = near + 1.2f; if ( fd( V( x, y, z ) ).air > 0 ) z = near + .5f; if ( fd( V( x, y, z ) ).air > 0 ) { lost++; return float.NaN; } for ( int i = 0; i < 200; i++, z -= .04f ) if ( fd( V( x, y, z ) ).air > 0 ) return z + .02f; return float.NaN;
}
float CeilAt( string c, float x, float y, float near ) { var fd = fieldOf[c]; float z = near + 1.2f; if ( fd( V( x, y, z ) ).air > 0 ) return float.NaN; for ( int i = 0; i < 300; i++, z += .06f ) if ( fd( V( x, y, z ) ).air > 0 ) return z; return float.NaN; }
void Shaded( string m, Vector3[] p, Vector2[] uv ) => Face( m, p, uv );
// Weathered block: a cube grid pushed onto an uneven ball, then roughened.
void Boulder( string m, Vector3 at, Vector3 r, float yaw, int n = 4 )
{
	float sd = Q( 0, 90 ), cs = MathF.Cos( yaw ), sn = MathF.Sin( yaw );
	Vector3 P( Vector3 c )
	{
		var d = c.Normal; float cube = 1 / MathF.Max( MathF.Abs( d.x ), MathF.Max( MathF.Abs( d.y ), MathF.Abs( d.z ) ) ), k = (1 + (cube - 1) * .22f) * (1 + .34f * N3( d.x * 1.3f + sd, d.y * 1.3f, d.z * 1.3f ) + .2f * N3( d.x * 3.1f, d.y * 3.4f + sd, d.z * 3.4f ));
		var q = V( d.x * r.x, d.y * r.y, d.z * r.z ) * k; return at + V( q.x * cs - q.y * sn, q.x * sn + q.y * cs, q.z );
	}
	for ( int f = 0; f < 6; f++ ) for ( int i = 0; i < n; i++ ) for ( int j = 0; j < n; j++ )
	{
		Vector3 C( int a, int b ) { float u = a * 2f / n - 1, v = b * 2f / n - 1; return f switch { 0 => V( 1, u, v ), 1 => V( -1, -u, v ), 2 => V( -u, 1, v ), 3 => V( u, -1, v ), 4 => V( u, v, 1 ), _ => V( u, -v, -1 ) }; }
		if ( f == 5 ) continue; Quad( m, P( C( i, j ) ), P( C( i + 1, j ) ), P( C( i + 1, j + 1 ) ), P( C( i, j + 1 ) ) );
	}
}
// Dripstone: tapering, slightly bent and ringed; dir +1 grows up, -1 hangs down.
void Drip( string m, Vector3 at, float len, float r, float dir, int n = 7, int rings = 5 )
{
	float sd = Q( 0, 90 ), bx = Q( -.1f, .1f ) * len, by = Q( -.1f, .1f ) * len; var a = new Vector3[rings + 1, n];
	for ( int k = 0; k <= rings; k++ ) for ( int i = 0; i < n; i++ ) { float t = k / (float)rings, w = i * MathF.Tau / n, q = r * (MathF.Pow( 1 - t, dir > 0 ? .5f : .85f ) * .92f + .08f) * (k == 0 ? 1.7f : 1) * (1 + .22f * N3( i * 1.3f, k * 1.7f, sd )); a[k, i] = at + V( MathF.Cos( w ) * q + bx * t * t, MathF.Sin( w ) * q + by * t * t, dir * (t * len - .25f) ); }
	for ( int k = 0; k < rings; k++ ) for ( int i = 0; i < n; i++ ) { int j = (i + 1) % n; float us = MathF.Max( .06f, r * 6.3f / n / 2.4f ), u0 = i * us, u1 = u0 + us, v0 = k * len / rings / 2, v1 = v0 + len / rings / 2; if ( dir > 0 ) Face( m, new[] { a[k, i], a[k, j], a[k + 1, j], a[k + 1, i] }, new Vector2[] { new( u0, v0 ), new( u1, v0 ), new( u1, v1 ), new( u0, v1 ) } ); else Face( m, new[] { a[k + 1, i], a[k + 1, j], a[k, j], a[k, i] }, new Vector2[] { new( u0, v1 ), new( u1, v1 ), new( u1, v0 ), new( u0, v0 ) } ); }
}
void Turn( string m, Vector3 at, Vector3 up, (float r, float h)[] s, int n ) { up = up.Normal; var x = MathF.Abs( up.z ) > .9f ? Vector3.Cross( up, Vector3.Left ).Normal : Vector3.Cross( up, Vector3.Up ).Normal; var y = Vector3.Cross( up, x ); for ( int k = 0; k + 1 < s.Length; k++ ) for ( int i = 0; i < n; i++ ) { float a = i * MathF.Tau / n, b = (i + 1) * MathF.Tau / n; Vector3 P( float w, (float r, float h) q ) => at + up * q.h + (x * MathF.Cos( w ) + y * MathF.Sin( w )) * q.r; Face( m, new[] { P( a, s[k] ), P( b, s[k] ), P( b, s[k + 1] ), P( a, s[k + 1] ) }, new Vector2[] { new( a * .3f, s[k].h ), new( b * .3f, s[k].h ), new( b * .3f, s[k + 1].h ), new( a * .3f, s[k + 1].h ) } ); } }
void Barrel( Vector3 at, Vector3 up ) => Turn( WOODT, at, up, new[] { (.02f, .04f), (.27f, .04f), (.28f, 0f), (.35f, .28f), (.36f, .45f), (.35f, .62f), (.28f, .9f), (.27f, .86f), (.02f, .86f) }, 12 );
void Hoops( Vector3 at, Vector3 up ) { foreach ( var (h, r) in new[] { (.06f, .303f), (.25f, .352f), (.65f, .352f), (.84f, .303f) } ) Turn( IRONM, at + up.Normal * (h - .025f), up, new[] { (r - .02f, 0f), (r, 0f), (r, .05f), (r - .02f, .05f) }, 12 ); }
void Plank( Vector3 a, Vector3 b, float w, float h ) { var f = (b - a).Normal; Bar( WOODT, a, b, w, h ); var r = Vector3.Cross( f, MathF.Abs( f.z ) > .95f ? Vector3.Forward : Vector3.Up ).Normal * w / 2; var u = Vector3.Cross( r, f ).Normal * h / 2; foreach ( var (e, s) in new[] { (a, -1f), (b, 1f) } ) { var q = new[] { e - r - u, e + r - u, e + r + u, e - r + u }; if ( Vector3.Dot( Vector3.Cross( q[1] - q[0], q[2] - q[0] ), f ) * s < 0 ) q = q.Reverse().ToArray(); Face( WOODT, q ); } }
void Pole( Vector3 a, Vector3 b, float r ) => Turn( WOODT, a, b - a, new[] { (.005f, -.01f), (r, 0f), (r * 1.04f, (b - a).Length * .5f), (r * .95f, (b - a).Length), (0.005f, (b - a).Length + .01f) }, 8 );
void Glim( Vector3 at, float m, float k ) { Lamp( at, m, new Color( 1f, .64f, .30f ) * k, cur ); lamps++; }
void Lantern( Vector3 at, float yaw, float reach = 9, float k = 2.2f ) { if ( float.IsNaN( at.z ) ) { notes.Add( $"no floor for lantern at {at.x},{at.y}" ); return; } k *= 1.7f; Put( "lantern", at, yaw, cur, 1, null, false ); Glim( at + V( 0, 0, .42f ), reach, k ); }
void Item( string id, Vector3 at, float yaw, float s = 1, bool solid = true, Rotation? rot = null ) { if ( float.IsNaN( at.z ) ) { notes.Add( $"no floor for {id} at {at.x},{at.y}" ); return; } Put( id, at, yaw, cur, s, rot, solid ); }
void Echo( Vector3 a, Vector3 b, string preset ) { var g = new GameObject( true, "Reverb " + preset ); g.Parent = cur; g.WorldPosition = (a + b) / 2 * U; var h = (b - a) * U / 2; var d = g.Components.Create<DspVolume>(); d.SceneVolume = new Sandbox.Volumes.SceneVolume { Type = Sandbox.Volumes.SceneVolume.VolumeTypes.Box, Box = new BBox( -h, h ) }; d.Dsp = preset; }
var wet = new Color( .78f, .77f, .74f ); var dark = new Color( .62f, .6f, .57f ); var tar = new Color( .27f, .21f, .16f ); var oldWood = new Color( .40f, .32f, .245f );

// Rubble along the foot of the walls, clear of the walking line and of the open floors.
void Rubble( string c, string m, float x0, float y0, float x1, float y1, float near, int want, float zmin, Color tint )
{
	int got = 0; for ( int k = 0; k < want * 40 && got < want; k++ )
	{
		float x = Q( x0, x1 ), y = Q( y0, y1 ), z = FloorAt( c, x, y, near ); if ( float.IsNaN( z ) || z < zmin ) continue; float nf = fieldOf[c]( V( x, y, z + .5f ) ).nf; if ( nf < -1.5f || nf > -.15f || paths.Any( p => p.pts.Any( q => (q.x - x) * (q.x - x) + (q.y - y) * (q.y - y) < 1.5f ) ) ) continue;
		if ( got % 4 == 0 ) Item( got % 8 == 0 ? "rock_scatter_pile_01" : "rock_scatter_pile_05", V( x, y, z + .02f ), Q( 0, 360 ), Q( 1, 1.8f ), false ); float r = Q( .1f, 1 ); r = .1f + r * r * .42f; Boulder( m, V( x, y, z + r * .2f ), V( r, r * Q( .7f, 1.1f ), r * Q( .5f, .85f ) ), Q( 0, 6 ), 3 ); got++;
	}
	Flush( c + " rubble", cur, false, 50, tint );
}
void Probe( Vector3 at, Vector3 lo, Vector3 hi, int pri = 2 ) { var e0 = new GameObject( false, "Reflection probe" ); e0.Parent = cur; e0.WorldPosition = at * U; var e = e0.Components.Create<EnvmapProbe>(); e.Mode = EnvmapProbe.EnvmapProbeMode.Realtime; e.UpdateStrategy = EnvmapProbe.CubemapDynamicUpdate.OnEnabled; e.Resolution = EnvmapProbe.CubemapResolution.Small; e.Bounds = new BBox( (lo - at) * U, (hi - at) * U ); e.Priority = pri; e.Feathering = .05f; e.ZNear = 4; e0.Enabled = true; }

// ---- Smugglers' Cove
cur = gCove;
Rubble( "Cove", RA, -396, -1042, -363, -999, 9.5f, 42, 8.4f, Color.White );
Probe( V( -379, -1016, 11.5f ), V( -399, -1041, 4 ), V( -362, -999.5f, 20 ) ); Probe( V( -392.5f, -987, 17.4f ), V( -403, -999.5f, 10 ), V( -372, -966, 25 ) ); Probe( V( -386, -951, 28.6f ), V( -400, -966, 20 ), V( -365, -921.5f, 36.8f ) );
{
	float dz = 9.18f;   // landing stage out over the tidal pool
	for ( float x = -387.1f; x < -380.3f; x += .245f ) { float j = Q( -.07f, .07f ); Plank( V( x, -1026.6f + j, dz - .035f + Q( -.008f, .008f ) ), V( x + Q( -.012f, .012f ), -1024.2f + j, dz - .035f ), .22f, .05f ); }
	foreach ( float y in new[] { -1026.3f, -1025.4f, -1024.5f } ) Plank( V( -387.2f, y, dz - .16f ), V( -380.1f, y, dz - .16f ), .1f, .18f );
	foreach ( float x in new[] { -386.9f, -384.4f, -381.9f } ) { Plank( V( x, -1026.8f, dz - .33f ), V( x, -1024, dz - .33f ), .14f, .16f ); foreach ( float y in new[] { -1026.55f, -1024.25f } ) Pole( V( x, y, 4.8f ), V( x + Q( -.05f, .05f ), y, x < -386 ? dz + .85f : dz - .3f ), .1f ); }
	foreach ( float y in new[] { -1025.65f, -1025.15f } ) Plank( V( -387.3f, y, 6.2f ), V( -387.22f, y, dz + .3f ), .06f, .06f ); for ( float z = 6.5f; z < dz; z += .32f ) Plank( V( -387.26f, -1025.65f, z ), V( -387.26f, -1025.15f, z ), .05f, .05f );
	Flush( "Landing stage", cur, true, 30, tar );
	// clinker rowing boat, moored on the north side
	var o = V( -384.6f, -1022.9f, 7.72f ); int ns = 11, np = 7; Vector3 Hull( int s, int p, float inset ) { float t = s / (float)(ns - 1) * 2 - 1, u = p / (float)(np - 1), full = MathF.Pow( MathF.Max( 0, 1 - MathF.Pow( MathF.Abs( t ), t > 0 ? 2.4f : 4f ) * (t > 0 ? 1 : .55f) ), .7f ), b = (.12f + .66f * MathF.Pow( u, .55f )) * full - inset; return o + V( t * 2.1f, MathF.Max( .012f, b ), .06f + .62f * MathF.Pow( u, 1.35f ) + (t > 0 ? .3f : .12f) * t * t * (.3f + .7f * u) + inset * (1 - u) ); }
	Vector3 Mir( Vector3 v ) => V( v.x, 2 * o.y - v.y, v.z );
	for ( int s = 0; s + 1 < ns; s++ )
	{
		for ( int p = 0; p + 1 < np; p++ ) { var a = Hull( s, p, 0 ); var b = Hull( s + 1, p, 0 ); var c = Hull( s + 1, p + 1, 0 ); var d = Hull( s, p + 1, 0 ); Quad( WOODT, b, a, d, c ); Quad( WOODT, Mir( a ), Mir( b ), Mir( c ), Mir( d ) ); a = Hull( s, p, .035f ); b = Hull( s + 1, p, .035f ); c = Hull( s + 1, p + 1, .035f ); d = Hull( s, p + 1, .035f ); Quad( WOODT, a, b, c, d ); Quad( WOODT, Mir( b ), Mir( a ), Mir( d ), Mir( c ) ); }
		{ var a = Hull( s, np - 1, .05f ); var b = Hull( s + 1, np - 1, .05f ); var c = Hull( s + 1, np - 1, -.02f ); var d = Hull( s, np - 1, -.02f ); Quad( WOODT, a, b, c, d ); Quad( WOODT, Mir( b ), Mir( a ), Mir( d ), Mir( c ) ); a = Hull( s, 0, 0 ); b = Hull( s + 1, 0, 0 ); Quad( WOODT, a, b, Mir( b ), Mir( a ) ); Quad( WOODT, Mir( a ), Mir( b ), b, a ); a = Hull( s, 0, .035f ); b = Hull( s + 1, 0, .035f ); Quad( WOODT, Mir( a ), Mir( b ), b, a ); }
	}
	{ var a = Hull( 0, 0, 0 ); var b = Hull( 0, np - 1, 0 ); Quad( WOODT, a, Mir( a ), Mir( b ), b ); Quad( WOODT, b, Mir( b ), Mir( a ), a ); }
	foreach ( float x in new[] { -1.3f, 0, 1.1f } ) Plank( o + V( x, -.62f, .5f ), o + V( x, .62f, .5f ), .24f, .035f ); foreach ( float s in new[] { -1f, 1f } ) { Pole( o + V( -1.5f, s * .3f, .56f ), o + V( .9f, s * .36f, .56f ), .025f ); Plank( o + V( .85f, s * .36f, .56f ), o + V( 1.5f, s * .37f, .57f ), .13f, .02f ); }
	Flush( "Rowing boat", cur, true, 35, new Color( .30f, .27f, .22f ) );
	Bar( CLOTH, o + V( -2, .1f, .75f ), V( -386.9f, -1024.25f, 9.6f ), .025f, .025f ); foreach ( float h in new[] { 9.55f, 9.6f, 9.65f } ) Turn( CLOTH, V( -386.9f, -1024.25f, h ), Vector3.Up, new[] { (.1f, 0f), (.135f, .025f), (.1f, .05f) }, 10 );
	foreach ( var (cx, cy, r) in new[] { (-381.2f, -1024.7f, .3f), (-376.4f, -1006.5f, .34f) } ) for ( int k = 0; k < 4; k++ ) Turn( CLOTH, V( cx, cy, (cx < -380 ? dz : FloorAt( "Cove", cx, cy, 10 )) + k * .045f ), Vector3.Up, new[] { (r - .04f - k * .012f, 0f), (r - k * .012f, .025f), (r - .04f - k * .012f, .05f), (r - .08f - k * .012f, .025f), (r - .04f - k * .012f, 0f) }, 14 );
	Flush( "Ropes", cur, false, 40, new Color( .8f, .72f, .56f ) );
	// stores in the upper chamber; they screen the way up but leave it open
	float Z( float x, float y ) => FloorAt( "Cove", x, y, 9.8f );
	foreach ( var (x, y, a) in new[] { (-377.2f, -1003.4f, 12f), (-376.1f, -1002.6f, 28f), (-368.4f, -1002.2f, -8f), (-366.9f, -1003.2f, 40f), (-366, -1005.2f, 80f) } ) Item( CRATEB, V( x, y, Z( x, y ) ), a );
	foreach ( var (x, y, a) in new[] { (-370.2f, -1010.2f, 15f), (-369.1f, -1010.6f, -12f), (-366.2f, -1008, 95f) } ) Item( "weapon_crate", V( x, y, Z( x, y ) ), a );
	foreach ( var (x, y) in new[] { (-377.3f, -1011.2f), (-376.6f, -1011.9f), (-378, -1010.6f), (-379.8f, -1007.7f), (-379.1f, -1006.9f) } ) { var p = V( x, y, Z( x, y ) - .02f ); Barrel( p, Vector3.Up ); }
	Barrel( V( -381, -1008.9f, Z( -380.8f, -1008.9f ) + .33f ), V( 1, .3f, 0 ) ); Flush( "Barrels", cur, true, 40, oldWood );
	foreach ( var (x, y) in new[] { (-377.3f, -1011.2f), (-376.6f, -1011.9f), (-378, -1010.6f), (-379.8f, -1007.7f), (-379.1f, -1006.9f) } ) Hoops( V( x, y, Z( x, y ) - .02f ), Vector3.Up ); Hoops( V( -381, -1008.9f, Z( -380.8f, -1008.9f ) + .33f ), V( 1, .3f, 0 ) );
	// tally table
	{ float tx = -368.6f, ty = -1006.4f, tz = Z( tx, ty ); foreach ( float s in new[] { -.24f, 0, .24f } ) Plank( V( tx - .8f, ty + s, tz + .74f ), V( tx + .8f, ty + s, tz + .74f ), .23f, .035f ); foreach ( float s in new[] { -.6f, .6f } ) { Plank( V( tx + s, ty - .3f, tz + .68f ), V( tx + s, ty + .3f, tz + .68f ), .07f, .08f ); foreach ( float q in new[] { -1f, 1f } ) Plank( V( tx + s, ty + q * .3f, tz - .05f ), V( tx + s, ty - q * .22f, tz + .68f ), .06f, .06f ); } Flush( "Tally table", cur, true, 0, oldWood ); Lantern( V( tx - .5f, ty + .1f, tz + .76f ), 20, 9, 2.6f ); Item( BOOKS, V( tx + .1f, ty + .1f, tz + .76f ), 70, 1, false ); Item( "beer_bottle", V( tx + .5f, ty - .1f, tz + .76f ), 0, 1, false ); Item( "beer_bottle", V( tx + .58f, ty + .08f, tz + .76f ), 90, 1, false ); Item( "old_bench", V( tx, ty - .85f, tz ), 90 ); }
	// lantern posts
	void Post( string c, float x, float y, float near, float yaw, float k ) { float z = FloorAt( c, x, y, near ); var d = Rotation.FromYaw( yaw ).Forward; Pole( V( x, y, z - .3f ), V( x, y, z + 2 ), .055f ); Plank( V( x, y, z + 1.93f ), V( x, y, z + 1.93f ) + d * .42f, .05f, .06f ); Flush( "Lantern post", cur, true, 30, tar ); Lantern( V( x, y, z + 1.46f ) + d * .36f, yaw, 10, k ); }
	Post( "Cove", -380.2f, -1027.4f, 9, 180, 2.4f ); Post( "Cove", -376.3f, -1040.4f, 9, 200, 1.6f ); Post( "Cove", -392.2f, -1010.6f, 9, -60, 2 );
	// the way up: a few lanterns set down where the passage turns, two old props in the widest bends
	foreach ( var (x, y, z, s) in new[] { (-383.6f, -992.2f, 13.1f, 1.6f), (-399.6f, -976, 18.9f, 1.7f), (-394.2f, -963.6f, 22.8f, 2f), (-386.6f, -950.4f, 27.1f, 1.7f), (-383.7f, -931.4f, 31.6f, 1.6f) } ) Lantern( V( x, y, FloorAt( "Cove", x, y, z ) ), Q( 0, 360 ), 8, s );
	Item( "wooden_crate_02", V( -395, -962.2f, FloorAt( "Cove", -395, -962.2f, 22.8f ) ), 33 ); Item( "wooden_crate_01", V( -394.9f, -960.9f, FloorAt( "Cove", -394.9f, -960.9f, 22.8f ) ), -10 );
	// marker stakes down the cliff from the end of the track to the beach, on the gentlest line
	var way = new (float x, float y)[] { (-337.85f, -983.10f), (-334.65f, -991.20f), (-336.55f, -998.80f), (-344.65f, -1013.80f), (-345.32f, -1018.77f), (-347.76f, -1023.77f), (-348.46f, -1028.77f), (-349.93f, -1033.77f), (-352.24f, -1038.77f), (-355.28f, -1043.77f), (-358.44f, -1048.77f), (-362.82f, -1053.03f) };
	// log-faced steps where the bank is steeper than a player can walk: x, y, top, heading
	foreach ( var (x, y, z, a) in new[] { (-345.60f, -1013.80f, 43.42f, -90f), (-349.37f, -1027.29f, 40.37f, -94f), (-349.40f, -1027.82f, 40.07f, -91f), (-349.40f, -1028.34f, 39.80f, -91f), (-349.42f, -1028.92f, 39.52f, -94f), (-349.49f, -1029.49f, 39.23f, -101f), (-349.60f, -1029.95f, 38.94f, -107f), (-349.77f, -1030.38f, 38.65f, -112f), (-349.95f, -1030.80f, 38.35f, -114f), (-350.12f, -1031.19f, 38.07f, -113f), (-350.27f, -1031.58f, 37.79f, -111f), (-350.41f, -1031.96f, 37.52f, -107f), (-350.52f, -1032.40f, 37.22f, -103f), (-350.62f, -1032.87f, 36.95f, -102f), (-350.72f, -1033.28f, 36.66f, -107f), (-350.85f, -1033.67f, 36.36f, -113f), (-351.01f, -1033.99f, 36.08f, -119f), (-351.19f, -1034.30f, 35.80f, -122f), (-351.37f, -1034.56f, 35.52f, -124f), (-351.55f, -1034.83f, 35.24f, -125f), (-351.76f, -1035.13f, 34.93f, -124f), (-351.97f, -1035.44f, 34.64f, -124f), (-352.14f, -1035.70f, 34.36f, -123f), (-352.32f, -1035.97f, 34.06f, -123f), (-352.49f, -1036.23f, 33.75f, -121f), (-352.63f, -1036.51f, 33.46f, -118f), (-352.78f, -1036.78f, 33.16f, -115f), (-352.87f, -1037.01f, 32.88f, -110f), (-352.95f, -1037.26f, 32.59f, -106f), (-353.03f, -1037.55f, 32.27f, -101f), (-353.07f, -1037.87f, 31.95f, -97f), (-353.11f, -1038.19f, 31.63f, -97f), (-353.15f, -1038.50f, 31.31f, -99f), (-353.19f, -1038.77f, 31.04f, -103f), (-353.27f, -1039.01f, 30.75f, -108f), (-353.36f, -1039.25f, 30.47f, -112f), (-353.46f, -1039.48f, 30.19f, -117f), (-353.59f, -1039.69f, 29.91f, -120f), (-353.71f, -1039.91f, 29.64f, -121f), (-353.87f, -1040.17f, 29.32f, -121f), (-354.02f, -1040.44f, 29.01f, -119f), (-354.17f, -1040.71f, 28.72f, -116f), (-354.31f, -1041.04f, 28.42f, -114f), (-354.46f, -1041.38f, 28.11f, -113f), (-354.59f, -1041.67f, 27.82f, -115f), (-354.73f, -1041.95f, 27.52f, -119f), (-354.89f, -1042.20f, 27.23f, -123f), (-355.05f, -1042.46f, 26.93f, -126f), (-355.25f, -1042.70f, 26.63f, -130f), (-355.45f, -1042.94f, 26.33f, -131f), (-355.66f, -1043.17f, 26.02f, -132f), (-355.83f, -1043.36f, 25.72f, -134f), (-356.01f, -1043.54f, 25.43f, -134f), (-356.19f, -1043.73f, 25.15f, -133f), (-356.37f, -1043.92f, 24.87f, -132f), (-356.58f, -1044.16f, 24.56f, -132f), (-356.79f, -1044.39f, 24.26f, -128f), (-356.94f, -1044.61f, 23.93f, -125f), (-357.09f, -1044.83f, 23.59f, -122f), (-357.23f, -1045.05f, 23.28f, -116f), (-357.31f, -1045.28f, 22.98f, -110f), (-357.40f, -1045.52f, 22.70f, -107f), (-357.47f, -1045.77f, 22.40f, -104f), (-357.52f, -1046.03f, 22.07f, -103f), (-357.58f, -1046.28f, 21.75f, -106f), (-357.67f, -1046.53f, 21.44f, -110f), (-357.76f, -1046.77f, 21.14f, -114f), (-357.88f, -1046.99f, 20.85f, -120f), (-358.04f, -1047.25f, 20.54f, -123f), (-358.18f, -1047.46f, 20.25f, -127f), (-358.35f, -1047.66f, 19.93f, -130f), (-358.53f, -1047.86f, 19.61f, -132f), (-358.70f, -1048.05f, 19.29f, -133f), (-358.88f, -1048.24f, 18.99f, -134f), (-359.06f, -1048.43f, 18.71f, -134f), (-359.28f, -1048.65f, 18.41f, -134f), (-359.49f, -1048.88f, 18.09f, -134f), (-359.67f, -1049.06f, 17.81f, -134f), (-359.85f, -1049.24f, 17.53f, -134f), (-360.02f, -1049.43f, 17.24f, -133f), (-360.19f, -1049.62f, 16.93f, -132f), (-360.37f, -1049.81f, 16.62f, -131f), (-360.54f, -1050.00f, 16.32f, -130f), (-360.69f, -1050.20f, 16.02f, -128f), (-360.85f, -1050.41f, 15.72f, -127f), (-361.00f, -1050.61f, 15.44f, -126f), (-361.15f, -1050.82f, 15.13f, -125f), (-361.30f, -1051.03f, 14.82f, -125f), (-361.44f, -1051.23f, 14.51f, -127f), (-361.60f, -1051.44f, 14.18f, -128f), (-361.77f, -1051.65f, 13.87f, -129f), (-361.93f, -1051.86f, 13.55f, -132f), (-362.11f, -1052.03f, 13.26f, -135f), (-362.29f, -1052.20f, 12.97f, -136f), (-362.47f, -1052.38f, 12.68f, -141f), (-362.69f, -1052.53f, 12.40f, -145f), (-362.91f, -1052.67f, 12.12f, -148f), (-363.13f, -1052.82f, 11.83f, -154f), (-363.38f, -1052.90f, 11.55f, -161f), (-363.67f, -1052.99f, 11.23f, -166f), (-363.97f, -1053.05f, 10.96f, -172f), (-364.34f, -1053.09f, 10.66f, -176f), (-364.59f, -1053.09f, 10.39f, -178f), (-364.85f, -1053.10f, 10.11f, -179f), (-365.10f, -1053.10f, 9.82f, -180f), (-365.36f, -1053.10f, 9.54f, 180f), (-365.61f, -1053.10f, 9.26f, 180f), (-366.18f, -1053.10f, 8.98f, 180f), (-366.76f, -1053.10f, 8.71f, 180f), (-367.39f, -1053.10f, 8.43f, 180f) } )
	{ var fw = Rotation.FromYaw( a + Q( -7, 7 ) ).Forward; var sd = V( -fw.y, fw.x, 0 ); float wl = Q( .55f, .85f ), wr = Q( .55f, .85f ); var o2 = V( x, y, z + .05f ) + fw * .02f; Vector3 C( float s, float k, float dz ) => o2 + sd * s + fw * k + Vector3.Up * dz; var tp = new[] { C( -wr, -.33f, 0 ), C( -wr * Q( .85f, 1 ), .3f, -.02f ), C( Q( -.2f, .2f ), Q( .32f, .4f ), 0 ), C( wl * Q( .85f, 1 ), .3f, -.02f ), C( wl, -.33f, 0 ) }; Face( RB, tp ); for ( int i = 0; i < 4; i++ ) { var p = tp[i]; var q = tp[i + 1]; var ou = V( p.x + q.x - 2 * o2.x, p.y + q.y - 2 * o2.y, 0 ) * .06f; Quad( RB, p + ou - Vector3.Up * .56f, q + ou - Vector3.Up * .56f, q, p ); } }   // cut from the rock, worn and uneven
	Flush( "Cliff steps", cur, true, 0 );
	for ( int i = 0; i < way.Length; i++ ) { var (x, y) = way[i]; float z = Ground( x, y ); Pole( V( x, y, z - .5f ), V( x + Q( -.06f, .06f ), y, z + 1.05f ), .05f ); } Flush( "Cliff path stakes", cur, true, 30, tar );
	for ( int i = 2; i + 1 < way.Length; i++ ) { var a = V( way[i].x, way[i].y, Ground( way[i].x, way[i].y ) + .98f ); var b = V( way[i + 1].x, way[i + 1].y, Ground( way[i + 1].x, way[i + 1].y ) + .98f ); Vector3 S( float t ) { var q = a + (b - a) * t; return q.WithZ( MathF.Max( q.z - .3f * 4 * t * (1 - t), Ground( q.x, q.y ) + .06f ) ); } for ( int k = 0; k < 6; k++ ) Bar( CLOTH, S( k / 6f ), S( (k + 1) / 6f ), .03f, .03f ); } Flush( "Cliff path rope", cur, false, 0, new Color( .8f, .72f, .56f ) );
	Item( "debris_wood_01", V( -378.6f, -1012, Z( -378.6f, -1012 ) ), 40, 1, false );
	Echo( V( -398, -1034, 4 ), V( -362, -999, 21 ), "cave.large" ); Echo( V( -403, -999, 12 ), V( -364, -918, 38 ), "tunnel.small" );
}
// ---- Blackpine Cavern
cur = gPine;
Rubble( "Pine", RB, -207, -642, -170, -607, 49, 60, 48, new Color( .7f, .69f, .66f ) );
Probe( V( -190, -625, 52 ), V( -208, -643, 45.5f ), V( -169.5f, -606, 62 ) ); Probe( V( -228, -629, 51.8f ), V( -236, -636, 48.5f ), V( -208, -616, 56 ) ); Probe( V( -170, -646, 55.2f ), V( -182, -668, 49.5f ), V( -160, -630, 62.5f ), 3 ); Probe( V( -207, -679, 48.6f ), V( -214, -699, 45 ), V( -192, -643, 51.5f ) );
{
	bool Clear( float x, float y ) => x > -199.3f && x < -182.7f && y > -632.8f && y < -616.2f; int hung = 0;
	bool OnPath( float x, float y, float r ) => paths.Any( p => p.pts.Any( q => (q.x - x) * (q.x - x) + (q.y - y) * (q.y - y) < r * r ) );
	for ( int k = 0; k < 900 && hung < 130; k++ ) { float cx = Q( -207, -171 ), cy = Q( -641, -607 ); if ( N3( cx / 3.4f, cy / 3.4f, 5 ) < -.05f ) continue; float c = CeilAt( "Pine", cx, cy, 49 ); if ( float.IsNaN( c ) || c < 51.5f ) continue; float room = c - 48.6f, l = MathF.Min( Q( .4f, 1 ) * Q( .5f, 3.4f ), room - 2.6f ); if ( l < .3f ) continue; Drip( RB, V( cx, cy, c ), l, .05f + l * Q( .06f, .1f ), -1, l > 1.6f ? 8 : 6, l > 1.6f ? 6 : 4 ); hung++; }
	int grown = 0; for ( int k = 0; k < 900 && grown < 46; k++ ) { float cx = Q( -207, -171 ), cy = Q( -641, -607 ); if ( Clear( cx, cy ) || OnPath( cx, cy, 1.7f ) ) continue; float z = FloorAt( "Pine", cx, cy, 48.5f ); if ( float.IsNaN( z ) || z < 47.6f || float.IsNaN( CeilAt( "Pine", cx, cy, 48.6f ) ) ) continue; float l = Q( .25f, 1 ) * Q( .5f, 2.6f ); Drip( RB, V( cx, cy, z ), l, .1f + l * .12f, 1, 8, 5 ); grown++; }
	for ( int k = 0; k < 160; k++ ) { float cx = Q( -234, -222 ), cy = Q( -634, -624 ), c = CeilAt( "Pine", cx, cy, 50 ); if ( float.IsNaN( c ) || c < 52.6f ) continue; Drip( RB, V( cx, cy, c ), Q( .2f, .9f ), Q( .03f, .07f ), -1, 5, 3 ); }
	Flush( "Dripstone", cur, true, 45, new Color( 1f, .95f, .86f ) );
	// underground pool
	var w = new GameObject( false, "Cavern pool" ); w.Parent = cur; w.WorldPosition = V( -177.5f, -613.9f, 48.12f ) * U; w.NetworkMode = NetworkMode.Never; var body = w.Components.Create<WaterBody>(); body.Ocean = false; body.Size = new Vector2( 13, 12 ) * U; body.Depth = 2.4f * U; body.Waves = false; body.Material = Material.Load( WATERM ); w.Enabled = true;
	foreach ( var (x, y, z, r) in new[] { (-201.6f, -636.4f, 48.5f, .9f), (-203.6f, -629.4f, 48.5f, .7f), (-183, -637, 48.5f, .8f), (-175.4f, -622.4f, 48.5f, .75f), (-183.2f, -609.7f, 48.5f, .8f), (-196.8f, -612.6f, 48.5f, .7f), (-171.6f, -612, 48.4f, .6f), (-211.6f, -678.4f, 47, .6f), (-232.4f, -631.6f, 50, .6f), (-179.6f, -657.6f, 57, .5f) } ) { float f = FloorAt( "Pine", x, y, z ); if ( float.IsNaN( f ) ) continue; for ( int i = 0; i < 3; i++ ) { float s = r * Q( .4f, 1 ), px = x + Q( -.8f, .8f ), py = y + Q( -.8f, .8f ), g = FloorAt( "Pine", px, py, z ); if ( float.IsNaN( g ) || OnPath( px, py, .8f + s * 1.3f ) ) continue; Boulder( RB, V( px, py, g + s * .2f ), V( s, s * Q( .7f, 1.1f ), s * Q( .55f, .9f ) ), Q( 0, 6 ) ); } }
	foreach ( var (x, y, r) in new[] { (-206, -633.6f, 1.7f), (-185.4f, -638.6f, 1.5f), (-203.8f, -613.2f, 1.6f), (-172.4f, -626, 1.3f), (-188, -610.8f, 1.4f), (-198.6f, -638.4f, 1.3f) } ) if ( !OnPath( x, y, r + .9f ) ) { float g = FloorAt( "Pine", x, y, 48.5f ); if ( float.IsNaN( g ) ) g = 48.5f; Boulder( RB, V( x, y, g + r * .25f ), V( r, r * .8f, r * .75f ), Q( 0, 6 ), 7 ); }
	Flush( "Fallen rock", cur, true, 50, wet );
	// survey party's camp by the south-west wall, left as it was
	void Lt( float x, float y, float z, float r, float k ) => Lantern( V( x, y, FloorAt( "Pine", x, y, z ) ), Q( 0, 360 ), r, k );
	{ float x = -200.4f, y = -626.6f, z = FloorAt( "Pine", x, y, 48.5f ); Item( CRATEB, V( x, y - 1.4f, FloorAt( "Pine", x, y - 1.4f, 48.5f ) ), 14 ); Item( "storage_box_01", V( x - .1f, y - .1f, z ), 75 ); Item( "wooden_crate_01", V( x + .2f, y - 2.6f, FloorAt( "Pine", x + .2f, y - 2.6f, 48.5f ) ), -20 ); Item( "beer_bottle", V( x + .7f, y - .5f, FloorAt( "Pine", x + .7f, y - .5f, 48.5f ) ), 0, 1, false ); Lantern( V( x - .1f, y - .1f, z + .55f ), 0, 15, 3f ); }
	Lt( -181.6f, -633.6f, 48.5f, 14, 2.8f ); Lt( -192, -612.4f, 48.5f, 13, 2.4f ); Lt( -188.2f, -638.8f, 48.4f, 12, 2.2f ); Lt( -202.6f, -617.4f, 48.5f, 13, 2.4f ); Lt( -174.4f, -621, 48.5f, 13, 2.4f );
	Lt( -170.6f, -646.2f, 53.8f, 9, 1.8f ); Lt( -178.9f, -658.6f, 57, 8, 1.8f ); Lt( -211.5f, -681, 47, 9, 1.8f ); Lt( -197, -662.6f, 47, 8, 1.6f ); Lt( -164.2f, -639.4f, 51.8f, 7, 1.4f );
	// foxfire on rotting timber in the side gallery, and a chest somebody meant to come back for
	{ float x = -230.6f, y = -627.2f, z = FloorAt( "Pine", x, y, 50 ); Pole( V( x - 1.3f, y - .5f, z + .13f ), V( x + 1.2f, y + .5f, z + .16f ), .17f ); Pole( V( x + .3f, y - .9f, z + .1f ), V( x + .9f, y + 1.1f, z + .34f ), .11f ); Flush( "Rotten logs", cur, true, 40, new Color( .13f, .11f, .09f ) ); for ( int i = 0; i < 46; i++ ) { float t = Q( -.9f, .9f ), r = Q( .02f, .055f ); var c = V( x + t * 1.25f, y + t * .5f + Q( -.13f, .13f ), z + .27f + Q( -.06f, .03f ) ); Turn( GLOW, c, V( Q( -.4f, .4f ), Q( -.4f, .4f ), 1 ), new[] { (r, 0f), (r * .75f, r * .35f), (.002f, r * .5f) }, 6 ); } Flush( "Foxfire", cur, false, 30, new Color( .16f, .55f, .36f ), false ); Lamp( V( x, y, z + .8f ), 6.5f, new Color( .3f, .95f, .62f ) * .9f, cur ); lamps++; Item( "weapon_crate", V( -227, -632, FloorAt( "Pine", -227, -632, 50 ) ), 100 ); Lt( -224.6f, -626.4f, 50, 7, 1.2f ); }
	Lamp( V( -177.5f, -612.6f, 47.3f ), 9, new Color( .25f, .62f, .8f ) * 1.1f, cur ); lamps++;   // light carried up through the pool
	Echo( V( -208, -642, 45 ), V( -169, -606, 62 ), "cave.large" ); Echo( V( -214, -704, 45 ), V( -192, -642, 53 ), "tunnel.small" ); Echo( V( -181, -673, 50 ), V( -160, -632, 62 ), "tunnel.small" );
}
// ---- Hermit's den
cur = gDen;
Rubble( "Den", RB, 455, 547, 469, 561, 109.4f, 16, 108, Color.White ); Probe( V( 461.4f, 553.6f, 111 ), V( 455, 546, 107.5f ), V( 470, 562, 114.5f ) );
{
	float Z( float x, float y ) => FloorAt( "Den", x, y, 109.3f ); float hx = 460.4f, hy = 552.6f, hz = Z( hx, hy );
	for ( int i = 0; i < 9; i++ ) { float a = i * MathF.Tau / 9; Boulder( RB, V( hx + MathF.Cos( a ) * .52f, hy + MathF.Sin( a ) * .52f, hz + .04f ), V( Q( .13f, .18f ), Q( .12f, .16f ), Q( .1f, .15f ) ), Q( 0, 6 ), 3 ); } Flush( "Hearth stones", cur, false, 50, new Color( .5f, .47f, .45f ) );
	for ( int i = 0; i < 5; i++ ) { float a = i * MathF.Tau / 5 + .3f; Pole( V( hx + MathF.Cos( a ) * .36f, hy + MathF.Sin( a ) * .36f, hz + .05f ), V( hx - MathF.Cos( a ) * .05f, hy - MathF.Sin( a ) * .05f, hz + .24f ), .045f ); } Flush( "Charred logs", cur, false, 30, new Color( .16f, .14f, .13f ) );
	for ( int i = 0; i < 26; i++ ) { float a = Q( 0, 6.28f ), r = Q( 0, .24f ), s = Q( .02f, .045f ); Turn( GLOW, V( hx + MathF.Cos( a ) * r, hy + MathF.Sin( a ) * r, hz + .03f ), V( Q( -.3f, .3f ), Q( -.3f, .3f ), 1 ), new[] { (s, 0f), (s * .8f, s * .7f), (.002f, s ) }, 5 ); } Flush( "Embers", cur, false, 0, new Color( 1f, .26f, .05f ), false );
	Lamp( V( hx, hy, hz + .7f ), 8, new Color( 1f, .42f, .14f ) * 2.4f, cur ); lamps++;
	// plank bed on logs, shelf and split firewood
	{ float x = 464.3f, y = 552.6f, z = Z( x, y ); foreach ( float s in new[] { -.7f, .7f } ) Pole( V( x - .5f, y + s, z + .1f ), V( x + .5f, y + s, z + .1f ), .1f ); for ( int i = 0; i < 5; i++ ) Plank( V( x - .4f + i * .2f, y - 1, z + .22f ), V( x - .4f + i * .2f, y + 1, z + .22f ), .19f, .035f ); Item( MATT, V( x, y, z + .245f ), 90, .82f, false ); }
	{ float x = 458.4f, y = 557.2f, z = Z( x, y ); for ( int r = 0; r < 4; r++ ) for ( int i = 0; i < 6 - r; i++ ) Pole( V( x + i * .19f + r * .095f, y - .3f, z + .09f + r * .165f ), V( x + i * .19f + r * .095f + Q( -.02f, .02f ), y + .3f, z + .09f + r * .165f ), .088f ); Item( "woodaxe", V( x - .3f, y - .5f, z + .05f ), 40, 1, false ); }
	Flush( "Bed and firewood", cur, true, 35, oldWood );
	{ float x = 462.6f, y = 557.2f, z = Z( x, y ); Item( CRATEB, V( x, y, z ), 8, .8f ); Item( "wooden_crate_02", V( x + 1.2f, y + .1f, Z( x + 1.2f, y + .1f ) ), -14 ); Item( "largesaucepan", V( hx + .75f, hy + .3f, Z( hx + .75f, hy + .3f ) ), 30, 1, false ); Item( "storage_box_01", V( 466.4f, 557.8f, Z( 466.4f, 557.8f ) ), 60 ); Lantern( V( 465.2f, 556.4f, Z( 465.2f, 556.4f ) ), 0, 7, 1.8f ); Item( BOOKS2, V( 463.4f, 554.2f, Z( 463.4f, 554.2f ) ), 25, 1, false ); Item( "beer_bottle", V( 463, 551.3f, Z( 463, 551.3f ) ), 0, 1, false ); }
	Echo( V( 455, 545, 108 ), V( 470, 561, 115 ), "room.empty.small" );
}
// ---- Boulders, scree and plants that knit each mouth into its hillside
void Knit( GameObject g, string m, Color tint, (float x, float y, float r)[] rocks, (string id, float x, float y, float s)[] plants, string name )
{
	cur = g; foreach ( var (x, y, r) in rocks ) Boulder( m, V( x, y, MathF.Max( Ground( x, y ) - r * .28f, name == "Sea mouth" ? 7.5f : -99 ) ), V( r, r * Q( .7f, 1 ), r * Q( .6f, .85f ) ), Q( 0, 6 ), r > .8f ? 6 : 4 ); Flush( name + " boulders", g, true, 50, tint );
	foreach ( var (id, x, y, s) in plants ) Item( id, V( x, y, Ground( x, y ) - .04f * s ), Q( 0, 360 ), s, false );
}
Knit( gCove, RB, Color.White, new[] { (-391.4f, -1046.6f, 1.5f), (-393.4f, -1049.2f, .9f), (-389.4f, -1050.4f, .7f), (-378.4f, -1050.6f, .9f), (-376.8f, -1052.6f, .55f), (-380.2f, -1051.6f, .6f), (-379.4f, -1050.4f, .7f) }, new[] { ("budleja", -369.6f, -1045.4f, 1.5f), ("budleja", -373.4f, -1042.2f, 1.6f), ("budleja", -390.6f, -1041.6f, 1.8f) }, "Sea mouth" );
Knit( gCove, RB, Color.White, new[] { (-361, -923.4f, 1), (-360.6f, -918, .9f), (-358.2f, -923.2f, .6f), (-357.6f, -917.8f, .5f), (-364.6f, -924.6f, .7f) }, new[] { ("pine_bush_regular_a", -355.6f, -922.6f, 1.5f), ("budleja", -357, -917.2f, 2.3f), ("budleja", -353.8f, -921.7f, 2f), ("pine_shrub_tall_a", -353.4f, -917.6f, 1.5f), ("budleja", -363.4f, -917.4f, 1.8f), ("pine_bush_regular_a", -363.8f, -924.8f, 1.2f) }, "Hidden exit" );
Knit( gPine, RB, Color.White, new[] { (-169.6f, -674.2f, .8f), (-164.4f, -670.6f, .9f), (-170.8f, -676, .5f), (-163, -671.8f, .45f) }, new[] { ("budleja", -170.6f, -672.6f, 1.9f), ("budleja", -163.6f, -669.2f, 1.7f) }, "Upper mouth" );
Knit( gPine, RB, Color.White, new[] { (-205.6f, -703.6f, .9f), (-200.8f, -703.4f, 1), (-206.4f, -705.4f, .5f), (-199.6f, -705, .5f) }, new[] { ("pine_shrub_tall_a", -206, -701.6f, 1.6f), ("budleja", -200.6f, -701.4f, 2.2f), ("budleja", -201.1f, -705.5f, 1.5f), ("pine_bush_regular_a", -207.6f, -704.4f, 1.3f) }, "Lower mouth" );
Knit( gDen, RB, Color.White, new[] { (452.4f, 543.2f, .8f), (457.4f, 540.8f, .9f), (451, 542.4f, .45f), (458.9f, 539.8f, .5f) }, new[] { ("pine_shrub_tall_a", 451.4f, 544.4f, 1.5f), ("pine_bush_regular_a", 458.6f, 541.4f, 1.3f) }, "Den mouth" );
notes.Add( $"spots without floor {lost}, objects {root.GetAllObjects( true ).Count()}, lamps {lamps}" );
return string.Join( "\n", notes ) + $"\nfaces {faceTotal}, holes {holeCells.Count}, thinnest roof {minCover:0.0} at {coverAt}, {clock.Elapsed.TotalSeconds:0.0}s";
