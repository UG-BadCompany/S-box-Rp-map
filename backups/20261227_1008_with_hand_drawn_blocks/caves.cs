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
	paths.Add( (name, pts.Select( q => q.p ).ToList()) );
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
		float big = N3( p.x / 4.6f, p.y / 4.6f, p.z / 3.4f ) * .85f + N3( p.x / 2.1f + 40, p.y / 2.1f, p.z / 1.7f ) * .42f, rib = (1 - MathF.Abs( N3( p.x / 1.35f, p.y / 1.35f + 90, p.z / 1.1f ) )) * .42f - .27f, fine = N3( p.x / .62f, p.y / .62f, p.z / .5f + 50 ) * .13f;
		float bed = (p.z + p.x * .13f - p.y * .08f + N3( p.x / 7, p.y / 7, 3 ) * .8f) / .95f, fr = bed - MathF.Floor( bed ), ledge = (fr < .72f ? fr / .72f : (1 - fr) / .28f) * .34f * (.35f + .65f * Math.Clamp( N3( p.x / 6 + 9, p.y / 6, p.z / 6 ) + .5f, 0, 1 ));
		d += amp * (big + rib + fine + ledge - .1f);
	}
	F += N3( p.x / 2.6f, p.y / 2.6f, 7 ) * .09f + N3( p.x / .8f, p.y / .8f, 17 ) * .045f;
	float dry = F; foreach ( var g in dg ) { var ab = g.b - g.a; var q = new Vector2( p.x, p.y ) - g.a; float t = Math.Clamp( Vector2.Dot( q, ab ) / MathF.Max( .001f, ab.LengthSquared ), 0, 1 ), e = (q - ab * t).Length / g.r + N3( p.x / 2.2f, p.y / 2.2f, 31 ) * .16f; F = MathF.Min( F, dry + (MathF.Min( dry, g.z ) - dry) * Sm( 1, .45f, e ) ); }
	foreach ( var c in cn )
	{
		var ab = c.b - c.a; float t = Math.Clamp( Vector3.Dot( p - c.a, ab ) / ab.LengthSquared, 0, 1 ), sd = (p - c.a - ab * t).Length - (c.ra + (c.rb - c.ra) * t) + N3( p.x / .5f, p.y / .5f, p.z / 1.1f ) * .09f; d = SMax( d, -sd, .35f );
	}
	float air = MathF.Min( SMax( d, F - p.z, .3f ), MathF.Max( core, F - p.z ) ); return (air, MathF.Min( d, core ), F);
}

int totalQuads = 0; float minCover = 99; string coverAt = ""; var mine = new List<GameObject>();
// Flush with per-vertex shading. A half-edge is matched to its corner by its texture coordinate.
void Skin( string name, List<(string m, Vector3[] p, Vector2[] uv, Color32[] col)> q, float smooth )
{
	if ( q.Count == 0 ) return; var c = Vector3.Zero; foreach ( var f in q ) c += f.p[0]; c /= q.Count; c = V( MathF.Round( c.x ), MathF.Round( c.y ), MathF.Round( c.z ) );
	var go = new GameObject( false, name ); go.Parent = cur; go.WorldPosition = c * U; go.Tags.Add( "world" ); var mesh = new PolygonMesh(); var weld = new Dictionary<(int, int, int), HalfEdgeMesh.VertexHandle>();
	foreach ( var (m, p, uv, col) in q )
	{
		var v = p.Select( z => { var l = (z - c) * U; var k = ((int)MathF.Round( l.x * 8 ), (int)MathF.Round( l.y * 8 ), (int)MathF.Round( l.z * 8 )); if ( !weld.TryGetValue( k, out var h ) ) weld[k] = h = mesh.AddVertex( l ); return h; } ).ToArray();
		var face = mesh.AddFace( v ); if ( !face.IsValid ) face = mesh.AddFace( mesh.AddVertices( p.Select( z => (z - c) * U ).ToArray() ) ); if ( !face.IsValid ) continue;
		mesh.SetFaceMaterial( face, matCache[m] ); mesh.SetFaceTextureCoords( face, uv );
		foreach ( var he in mesh.GetFaceEdges( face ) ) { var tc = mesh.GetTextureCoord( he ); int best = 0; float bd = 1e9f; for ( int i = 0; i < uv.Length; i++ ) { float e = (tc - uv[i]).LengthSquared; if ( e < bd ) { bd = e; best = i; } } mesh.SetVertexColor( he, col[best] ); }
	}
	var mc = go.Components.Create<MeshComponent>(); mc.Static = true; mc.SmoothingAngle = smooth; mc.Collision = MeshComponent.CollisionType.Mesh; mc.Mesh = mesh; go.Enabled = true; faceTotal += q.Count;
}

async Task Build( string name, Vector3 lo, Vector3 hi, float h, Func<Vector3, string> rock, Func<Vector3, string> ground )
{
	cancellationToken.ThrowIfCancellationRequested();
	int nx = (int)((hi.x - lo.x) / h) + 1, ny = (int)((hi.y - lo.y) / h) + 1, nz = (int)((hi.z - lo.z) / h) + 1; const int B = 8; var g = new float[nx * ny * nz]; Array.Fill( g, -9 );
	var sgA = segs.ToArray(); var rmA = rooms.ToArray(); var dgA = digs.ToArray(); var cnA = cones.ToArray(); var mo = mouths.ToArray(); float R = B * h * .87f;
	int bx = (nx + B - 1) / B, by = (ny + B - 1) / B, bz = (nz + B - 1) / B;
	bool Zone( float x, float y, float r ) { foreach ( var m in mo ) if ( (m.p.x - x) * (m.p.x - x) + (m.p.y - y) * (m.p.y - y) < (13 + r) * (13 + r) ) return true; return false; }
	// rock shell and threshold slab standing proud of the hillside round each mouth
	float Shell( Vector3 p, float air, float nf, float F )
	{
		float best = 50;
		foreach ( var m in mo )
		{
			float dx = p.x - m.p.x, dy = p.y - m.p.y; if ( dx * dx + dy * dy > 13 * 13 ) continue; float s = dx * m.dir.x + dy * m.dir.y, side = MathF.Abs( dx * m.dir.y - dy * m.dir.x );
			float T = m.shell + N3( p.x / 2.4f, p.y / 2.4f, p.z / 2.2f + 70 ) * .9f + N3( p.x / .9f, p.y / .9f, p.z / .8f + 20 ) * .3f, lip = N3( p.x / 1.9f + 5, p.y / 1.9f, p.z / 1.7f ) * .95f + N3( p.x / .7f, p.y / .7f, p.z / .7f ) * .22f - side * .14f;
			float a = SMax( nf - T, s - lip + MathF.Max( 0, p.z - F ) * .3f, .6f ), b = MathF.Max( p.z - F, MathF.Max( nf - 1.1f, s - 2.4f ) ); best = MathF.Min( best, MathF.Min( SMax( a, -(s + 9), .5f ), b ) );
		}
		return best;
	}
	float Full( Vector3 p, (Vector3 a, Vector3 b, float wa, float wb, float ha, float hb, float amp)[] s, (Vector3 c, float rx, float ry, float cs, float sn, float h, float amp)[] r, (Vector2 a, Vector2 b, float r, float z)[] d, (Vector3 a, Vector3 b, float ra, float rb)[] c, bool zone )
	{
		var (air, nf, F) = Field( p, s, r, d, c ); if ( !zone ) return -air; float hill = p.z - (Ground( p.x, p.y ) - .13f), sh = Shell( p, air, nf, F ); return MathF.Max( -air, MathF.Min( hill, sh ) );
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
			float x = (i + .5f) * 1.25f - 1280, y = (j + .5f) * 1.25f - 1280, s = (x - m.p.x) * m.dir.x + (y - m.p.y) * m.dir.y; if ( s > 2.2f || s < -11 ) continue; bool open = false;
			for ( int k = 0; k < 9 && !open; k++ ) { float qx = x + (k % 3 - 1) * .625f, qy = y + (k / 3 - 1) * .625f, z = Ground( qx, qy ); var (a, nf, F) = Field( V( qx, qy, z ), all.Item1, all.Item2, all.Item3, all.Item4 ); if ( nf < .25f && z > F + .06f ) open = true; }
			if ( open ) hill0.Add( (i, j) );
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
	var outq = new Dictionary<(int, int), List<(string, Vector3[], Vector2[], Color32[])>>(); int dropped = 0;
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
			bool keep = MathF.Abs( f.air ) < h * .9f;
			if ( zone ) { float sh = Shell( m, f.air, f.nf, f.F ), hl = m.z - (gr - .13f); if ( !keep && MathF.Abs( sh ) < h && m.z > gr - 1.1f ) keep = true; if ( !keep && MathF.Abs( hl ) < h && HoleNear( m.x, m.y, 1.3f ) ) keep = true; }
			else if ( keep && nn.z < -.3f ) cover = gr - m.z;
			if ( !keep ) return;
			bool floor = nn.z > .74f && MathF.Abs( m.z - f.F ) < .55f && f.nf < .2f; string mat = floor ? ground( m ) : rock( m ); float rp = repeat[mat];
			// projection follows the broad shape of the wall, so neighbouring faces share one texture direction
			var bn = Grad( m + nn * .3f, 1.1f ); if ( bn.LengthSquared < .01f ) bn = nn; float ax = MathF.Abs( bn.x ), ay = MathF.Abs( bn.y ), az = MathF.Abs( bn.z ) * .85f; if ( floor ) az = 9;
			if ( Vector3.Dot( bn.Normal, nn ) < .25f ) { ax = MathF.Abs( nn.x ); ay = MathF.Abs( nn.y ); az = floor ? 9 : MathF.Abs( nn.z ); }
			var uv = p.Select( q => (az >= ax && az >= ay ? new Vector2( q.x, -q.y ) : ax >= ay ? new Vector2( q.y, -q.z ) : new Vector2( q.x, -q.z )) / rp ).ToArray();
			made[qi] = (mat, p, uv, new[] { col[a], col[b], col[c], col[d] }, cover);
		} );
		foreach ( var q in made )
		{
			if ( q.m is null ) { dropped++; continue; } if ( q.cover < minCover ) { minCover = q.cover; coverAt = $"{name} {q.p[0]}"; }
			var key = ((int)MathF.Floor( q.p[0].x / 14 ), (int)MathF.Floor( q.p[0].y / 14 )); if ( !outq.TryGetValue( key, out var l ) ) outq[key] = l = new(); l.Add( (q.m, q.p, q.uv, q.col) );
		}
	} );
	int count = 0; foreach ( var (k, l) in outq ) { cancellationToken.ThrowIfCancellationRequested(); count += l.Count; for ( int i = 0; i < l.Count; i += 5000 ) Skin( $"{name} rock {k.Item1} {k.Item2}", l.Skip( i ).Take( 5000 ).ToList(), 62 ); }
	totalQuads += count; notes.Add( $"{name}: {count} faces, {dropped} hidden faces dropped, {hill0.Count} terrain cells, {clock.Elapsed.TotalSeconds:0.0}s" );
	segs.Clear(); rooms.Clear(); digs.Clear(); cones.Clear(); mouths.Clear();
}
GameObject Group( string n ) { cur = new GameObject( true, n ) { Parent = root }; cur.Tags.Add( "world" ); return cur; }
void Mouth( float x, float y, float z, float dx, float dy, float shell = 2.3f ) => mouths.Add( (V( x, y, z ), new Vector2( dx, dy ).Normal, shell) );

// ======== 1. Smugglers' Cove
var gCove = Group( "Smugglers Cove" );
Path( "cove mouth", .8f, (-377.5f, -1052, AUTO, 2, 4.4f), (-378.5f, -1048, 8.9f, 3.6f, 4.8f), (-380.5f, -1042, 8.9f, 5.4f, 5), (-381, -1034, 9, 5.6f, 6), (-380, -1026, 9, 6, 7), (-376, -1014, 9.3f, 4, 5), (-371.5f, -1007, 10, 4, 5) );
Room( -383, -1019, 9, 12.5f, 13, 0, 9.5f, 1 );
Room( -371.5f, -1007, 10, 8.5f, 7, 20, 5.2f, .7f );
digs.Add( (new( -384.5f, -1064 ), new( -384.5f, -1034 ), 3.6f, 6.1f) ); digs.Add( (new( -384.5f, -1034 ), new( -388, -1019 ), 6.8f, 5.6f) );
Mouth( -381.5f, -1043.5f, 8.9f, -.1f, -1, 2.4f );
Path( "cove back passage", .5f, (-371, -1006, 10, 1.6f, 2.8f), (-374.5f, -998.5f, 10.7f, .95f, 2.5f), (-383, -993, 13, 1.5f, 3), (-393, -987, 15.8f, 1.3f, 2.8f), (-399, -977, 18.8f, 1.7f, 3.2f), (-396, -967, 21.6f, 1.5f, 3), (-388, -961, 24.3f, 1.2f, 2.7f), (-386, -951, 27, 1.7f, 3.4f), (-388, -941, 29.5f, 1.4f, 2.8f), (-383, -932, 31.8f, 1.4f, 2.8f), (-374, -926, 33, 1.3f, 2.7f), (-366, -922, 33.5f, 1.2f, 2.5f), (-360.5f, -920.5f, AUTO, 1.3f, 2.5f), (-356, -920, AUTO, 1.3f, 2.5f) );
Room( -393, -962, 22.8f, 4, 3.4f, 30, 3.4f, .5f );
Mouth( -361.8f, -920.8f, 33.4f, 1, .15f );
await Build( "Cove", V( -412, -1060, 3 ), V( -346, -905, 48 ), .44f, p => RA, p => p.y < -1000 ? GRAV : GRAVB );

// ======== 2. Blackpine Cavern
var gPine = Group( "Blackpine Cavern" );
Path( "pine upper", .5f, (-165, -675, AUTO, 1.7f, 2.9f), (-168, -671, 59.6f, 1.6f, 2.9f), (-172, -665, 58.6f, 1.3f, 2.7f), (-178, -659, 57, 1.8f, 3.4f), (-177, -651, 55.2f, .8f, 2.5f), (-170, -646, 53.5f, 1.9f, 3.6f), (-163, -640, 51.8f, 1.4f, 3), (-166, -632, 50.2f, 1.5f, 3.2f), (-175, -628, 48.8f, 2.4f, 4), (-182, -627, 48.5f, 2.5f, 4) );
Path( "pine lower", .5f, (-203, -706, AUTO, 1.5f, 2.6f), (-203.5f, -701, 47.7f, 1.4f, 2.6f), (-205, -691, 47.3f, 1.5f, 2.9f), (-210, -680, 47, 2.1f, 3.8f), (-206, -671, 46.8f, .8f, 2.5f), (-198, -664, 46.9f, 1.7f, 3.2f), (-196, -654, 47.4f, 1.3f, 2.8f), (-191, -644, 48.2f, 2.2f, 4), (-190, -634, 48.5f, 3, 5) );
Path( "pine gallery", .5f, (-196, -625, 48.5f, 2, 3.5f), (-204.5f, -623, 48.7f, 1.5f, 3), (-212, -620, 49.1f, .85f, 2.5f), (-221, -624, 49.7f, 1.5f, 3), (-228, -629, 50, 2, 3.5f) );
Room( -190, -625, 48.5f, 16, 14.5f, 0, 11.5f, 1 );
Room( -177.5f, -614, 48.5f, 7.5f, 6.5f, 20, 6, .8f );
Room( -228, -629, 50, 6.5f, 5.5f, 15, 5, .7f );
digs.Add( (new( -178.6f, -614.6f ), new( -176.4f, -613.2f ), 5, 46.2f) );
Mouth( -167, -672.4f, 59.6f, .6f, -.8f ); Mouth( -203.2f, -702.5f, 47.7f, 0, -1 );
var rnd = new Random( 7321 ); float Rn( float a, float b ) => a + (b - a) * (float)rnd.NextDouble();
// thick dripstone belongs to the rock itself; the player floor (-198..-183, -632..-617) stays clear
foreach ( var (x, y, r, col) in new[] { (-201.6f, -632.5f, .75f, true), (-179.6f, -635.4f, .8f, true), (-200.8f, -615.2f, .6f, true), (-184.2f, -612.6f, .7f, false), (-181.8f, -620.6f, .5f, false), (-177.6f, -632.6f, .55f, false), (-196f, -636.2f, .5f, false), (-190.8f, -613f, .55f, false), (-203.4f, -618.6f, .5f, false), (-173.2f, -619.5f, .45f, false) } )
{
	if ( col ) { cones.Add( (V( x, y, 47.8f ), V( x + .15f, y, 53 ), r * 1.5f, r * .62f) ); cones.Add( (V( x + .15f, y, 53 ), V( x, y + .2f, 61 ), r * .62f, r * 2.1f) ); }
	else { float t = Rn( 1.6f, 3 ); cones.Add( (V( x, y, 47.8f ), V( x + Rn( -.15f, .15f ), y, 48.5f + t ), r * 1.35f, r * .3f) ); cones.Add( (V( x, y, 62 ), V( x, y, 48.5f + t + Rn( 2, 3.4f ) ), r * 2.4f, r * .25f) ); }
}
await Build( "Pine", V( -240, -712, 42 ), V( -152, -600, 68 ), .44f, p => RC, p => p.z > 52.5f ? DIRT : GRAVB );

// ======== 3. The hermit's den on Old Ridge Trail
var gDen = Group( "Hermit Den" );
Path( "den", .45f, (453.2f, 539.1f, AUTO, 1.6f, 2.7f), (454.6f, 541.6f, 109.5f, 1.5f, 2.7f), (456.8f, 545.5f, 109.4f, 1.2f, 2.5f), (459, 549.5f, 109.3f, 1.6f, 3), (461, 554, 109.2f, 2, 3) );
Room( 461.5f, 554.5f, 109.2f, 5.6f, 4.8f, 25, 4, .6f ); Room( 466.6f, 558, 109.5f, 2.6f, 2.2f, 0, 2.8f, .4f );
Mouth( 454.9f, 542.1f, 109.5f, -.5f, -.87f, 2.1f );
await Build( "Den", V( 442, 530, 104 ), V( 476, 568, 123 ), .34f, p => RB, p => DIRTB );

// terrain openings, one rectangle per run of cells
{
	var rects = new List<string>(); var ci = System.Globalization.CultureInfo.InvariantCulture;
	foreach ( var row in holeCells.GroupBy( c => c.j ).OrderBy( r => r.Key ) ) { var xs = row.Select( c => c.i ).OrderBy( i => i ).ToList(); for ( int a = 0; a < xs.Count; ) { int b = a; while ( b + 1 < xs.Count && xs[b + 1] == xs[b] + 1 ) b++; float x0 = xs[a] * 1.25f - 1280, x1 = (xs[b] + 1) * 1.25f - 1280; rects.Add( string.Format( ci, "{{\"x\":{0:0.000},\"y\":{1:0.000},\"hx\":{2:0.000},\"hy\":0.5}}", (x0 + x1) / 2, (row.Key + .5f) * 1.25f - 1280, (x1 - x0) / 2 - .1f ) ); a = b + 1; } }
	System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/holes_caves.json" ), "[" + string.Join( ",\n", rects ) + "]" );
	System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/cave_paths.json" ), Json.Serialize( paths.Select( q => new { q.name, pts = q.pts.Select( v => new[] { v.x, v.y, v.z } ) } ) ) );
}
//DRESSING
return string.Join( "\n", notes ) + $"\nfaces {faceTotal}, holes {holeCells.Count}, thinnest roof {minCover:0.0} at {coverAt}, {clock.Elapsed.TotalSeconds:0.0}s";
