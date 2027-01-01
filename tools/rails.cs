// Guard rails, second pass after roads.cs: joins the pieces into runs, opens them where a way drives up to the road (tools/ways_extra.txt) with a gravel apron, and gives every free end a proper terminal:
// the rail turns away from the road and runs down into the ground. Run: python sb.py cs lib.cs rails.cs     Safe to run again: the pieces that roads.cs laid are kept in .build/rail_segments.txt.
const string STEEL = "metal_trim_galvanized", GRAVEL = "floor_gravel_sand_a", VERGE = "decal_trim_dirt_b"; await Mats( STEEL, GRAVEL, VERGE ); var inv = System.Globalization.CultureInfo.InvariantCulture; var dir0 = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../" );
var net = scene.Children.First( g => g.Name == "Road Network" ); var fresh = net.Children.Where( g => g.Name == "Guardrail" ).ToArray(); var keepFile = dir0 + ".build/rail_segments.txt"; var segs = new List<(Vector3 a, Vector3 b, Vector3 n)>();
if ( fresh.Length > 0 )
{
	foreach ( var g in fresh )
	{	// ten long faces make one piece; its ends and the side that looks at the road are read from them
		var mc = g.Components.Get<MeshComponent>(); var pieces = new List<(Vector3 mid, Vector3 d, List<Vector3> pa, List<Vector3> pb)>();
		foreach ( var f in mc.Mesh.FaceHandles )
		{
			var p = mc.Mesh.GetFaceVertexPositions( f, mc.WorldTransform ).Select( v => v / U ).ToArray(); if ( p.Length != 4 ) continue; int e = Enumerable.Range( 0, 4 ).OrderByDescending( i => (p[(i + 1) % 4] - p[i]).WithZ( 0 ).Length ).First(); var d = p[(e + 1) % 4] - p[e]; if ( d.WithZ( 0 ).Length < 1.2f ) continue; d = d.WithZ( 0 ).Normal; if ( d.x < -.001f || MathF.Abs( d.x ) <= .001f && d.y < 0 ) d = -d;
			var mid = (p[0] + p[1] + p[2] + p[3]) / 4; int at = pieces.FindIndex( q => (q.mid - mid).WithZ( 0 ).Length < .3f && MathF.Abs( q.mid.z - mid.z ) < .4f ); if ( at < 0 ) { at = pieces.Count; pieces.Add( (mid, d, new(), new()) ); } foreach ( var v in p ) (Vector3.Dot( v - pieces[at].mid, pieces[at].d ) < 0 ? pieces[at].pa : pieces[at].pb).Add( v );
		}
		foreach ( var q in pieces )
		{
			Vector3 Back( List<Vector3> l, out Vector3 n ) { float top = l.Max( v => v.z ), low = l.Min( v => v.z ), c = (top + low) / 2; var axis = new Vector3( -q.d.y, q.d.x, 0 ); float o = Vector3.Dot( l[0], axis ), e0 = l.Min( v => Vector3.Dot( v, axis ) ), e1 = l.Max( v => Vector3.Dot( v, axis ) ), rim = l.Where( v => MathF.Abs( v.z - c ) > .13f ).Average( v => Vector3.Dot( v, axis ) ); n = rim - e0 < e1 - rim ? axis : -axis; float back = rim - e0 < e1 - rim ? e0 : e1; var m = l.Aggregate( Vector3.Zero, ( a, b ) => a + b ) / l.Count; return (m + axis * (back - Vector3.Dot( m, axis ))).WithZ( c ); }
			var a = Back( q.pa, out var n ); var b = Back( q.pb, out _ ); segs.Add( (a, b, n) );
		}
	}
	System.IO.File.WriteAllLines( keepFile, segs.Select( s => string.Join( " ", new[] { s.a.x, s.a.y, s.a.z, s.b.x, s.b.y, s.b.z, s.n.x, s.n.y }.Select( v => v.ToString( "0.0000", inv ) ) ) ) );
}
else segs = System.IO.File.ReadAllLines( keepFile ).Select( l => l.Split( ' ' ).Select( v => float.Parse( v, inv ) ).ToArray() ).Select( v => (new Vector3( v[0], v[1], v[2] ), new Vector3( v[3], v[4], v[5] ), new Vector3( v[6], v[7], 0 )) ).ToList();
if ( segs.Count == 0 ) throw new Exception( "no rails found" );
var ways = System.IO.File.ReadAllLines( dir0 + "tools/ways_extra.txt" ).Select( l => l.Split( '#' )[0].Split( ' ', StringSplitOptions.RemoveEmptyEntries ) ).Where( c => c.Length > 4 ).Select( c => (id: c[0], p: Enumerable.Range( 0, (c.Length - 1) / 2 ).Select( i => new Vector3( float.Parse( c[1 + i * 2], inv ), float.Parse( c[2 + i * 2], inv ), 0 ) ).ToArray()) ).ToArray();
float To( Vector3 q, Vector3[] p ) { float best = 1e9f; for ( int i = 0; i + 1 < p.Length; i++ ) { var d = p[i + 1] - p[i]; float t = Math.Clamp( Vector3.Dot( q.WithZ( 0 ) - p[i], d ) / d.LengthSquared, 0, 1 ); best = MathF.Min( best, (p[i] + d * t - q.WithZ( 0 )).Length ); } return best; }
const float OPEN = 4.2f; int before = segs.Count; var cut = segs.Where( s => ways.Any( w => To( s.a, w.p ) < OPEN || To( s.b, w.p ) < OPEN ) ).ToList(); segs = segs.Except( cut ).ToList();
// runs: every piece turned so that the road lies to its right (n = right of a to b), then joined end to start
segs = segs.Select( s => Vector3.Dot( Vector3.Cross( (s.b - s.a).WithZ( 0 ).Normal, Vector3.Up ), s.n ) > 0 ? s : (s.b, s.a, s.n) ).ToList(); var left = segs.ToList(); var runs = new List<List<Vector3>>();
while ( left.Count > 0 )
{
	var s = left[^1]; left.RemoveAt( left.Count - 1 ); var r = new List<Vector3> { s.a, s.b };
	for ( ; ; ) { int i = left.FindIndex( q => (q.a - r[^1]).Length < .7f ); if ( i < 0 ) break; r[^1] = (r[^1] + left[i].a) / 2; r.Add( left[i].b ); left.RemoveAt( i ); }
	for ( ; ; ) { int i = left.FindIndex( q => (q.b - r[0]).Length < .7f ); if ( i < 0 ) break; r[0] = (r[0] + left[i].b) / 2; r.Insert( 0, left[i].a ); left.RemoveAt( i ); }
	runs.Add( r );
}
foreach ( var g in fresh ) g.DestroyImmediate(); foreach ( var g in net.Children.Where( g => g.Name == "Guard rails" ).ToArray() ) g.DestroyImmediate();
var root = new GameObject( true, "Guard rails" ) { Parent = net }; root.Tags.Add( "world" ); root.NetworkMode = NetworkMode.Never; int ends = 0, held = 0, dropped = 0, aprons = 0; const float DOWN = 3.2f;
var prof = new Vector2[] { new( 0, -.155f ), new( .025f, -.155f ), new( .075f, -.09f ), new( .02f, 0 ), new( .075f, .09f ), new( .025f, .155f ), new( 0, .155f ), new( .05f, .09f ), new( 0, 0 ), new( .05f, -.09f ) };
foreach ( var r in runs )
{
	cancellationToken.ThrowIfCancellationRequested(); float len = 0; for ( int i = 0; i + 1 < r.Count; i++ ) len += (r[i + 1] - r[i]).Length; if ( len < 7 ) { dropped++; continue; }   // a stump of two or three posts guards nothing
	Vector3 Right( Vector3 a, Vector3 b ) => Vector3.Cross( (b - a).WithZ( 0 ).Normal, Vector3.Up ).Normal;
	// does the end meet a portal, wall or bridge? Then it runs up to it straight.
	bool Free( Vector3 end, Vector3 from ) { var d = (end - from).WithZ( 0 ).Normal; foreach ( float up in new[] { 0f, .3f } ) { var t = scene.Trace.Ray( (end + d * .05f + Vector3.Up * up) * U, (end + d * 1.6f + Vector3.Up * up) * U ).Run(); if ( t.Hit && t.Component is not Terrain ) return false; } return true; }
	bool f0 = Free( r[0], r[1] ), f1 = Free( r[^1], r[^2] ); foreach ( bool f in new[] { f0, f1 } ) if ( f ) ends++; else held++;
	// finer points in the terminals
	var p = new List<(Vector3 p, float at)>(); float run = 0; for ( int i = 0; i + 1 < r.Count; i++ ) { float l = (r[i + 1] - r[i]).Length; int parts = f0 && run < DOWN || f1 && len - run - l < DOWN ? 6 : 1; for ( int k = 0; k < parts; k++ ) p.Add( (Vector3.Lerp( r[i], r[i + 1], k / (float)parts ), run + l * k / parts) ); run += l; } p.Add( (r[^1], len) );
	var line = p.Select( ( q, i ) => { var n = Right( p[Math.Max( 0, i - 1 )].p, p[Math.Min( p.Count - 1, i + 1 )].p ); float s = 0; if ( f0 && q.at < DOWN ) s = 1 - q.at / DOWN; if ( f1 && len - q.at < DOWN ) s = 1 - (len - q.at) / DOWN; if ( s <= 0 ) return (p: q.p, n, q.at, s: 0f); var o = q.p - n * (.55f * s * s); float e = s * s * (3 - 2 * s), g = Ground( o.x, o.y ) - .22f; return (p: o.WithZ( o.z + (g - o.z) * e ), n, q.at, s); } ).ToArray();
	void Close() { Flush( "Guardrail", root, true ); }
	int since = 0;
	for ( int i = 0; i + 1 < line.Length; i++ )
	{
		var A = line[i]; var B = line[i + 1]; float at = 0; Vector3 V( (Vector3 p, Vector3 n, float at, float s) q, Vector2 w ) => q.p + q.n * w.x + Vector3.Up * w.y;
		for ( int k = 0; k < prof.Length; k++ ) { var q = prof[k]; var n = prof[(k + 1) % prof.Length]; float e = (n - q).Length; Face( STEEL, new[] { V( B, q ), V( B, n ), V( A, n ), V( A, q ) }, new[] { new Vector2( at, B.at ), new Vector2( at + e, B.at ), new Vector2( at + e, A.at ), new Vector2( at, A.at ) } ); at += e; }
		if ( ++since >= 60 && line[i + 1].s == 0 ) { Close(); since = 0; }
	}
	// posts every 4 m, the first and last where the rail begins to go down, one short one in each terminal
	float a0 = f0 ? DOWN : .15f, a1 = len - (f1 ? DOWN : .15f); int np = Math.Max( 1, (int)MathF.Round( (a1 - a0) / 4 ) ); var where = Enumerable.Range( 0, np + 1 ).Select( i => a0 + (a1 - a0) * i / np ).ToList(); if ( f0 ) where.Insert( 0, DOWN * .55f ); if ( f1 ) where.Add( len - DOWN * .55f );
	foreach ( float w in where )
	{
		int i = Math.Clamp( Array.FindLastIndex( line, q => q.at <= w ), 0, line.Length - 2 ); float t = (w - line[i].at) / MathF.Max( .001f, line[i + 1].at - line[i].at ); var c = Vector3.Lerp( line[i].p, line[i + 1].p, t ); var n = line[i].n; var d = new Vector3( -n.y, n.x, 0 ); var g = c - n * .055f; float low = MathF.Min( Ground( g.x, g.y ), c.z - .3f ) - .35f, top = c.z + .17f;
		Vector3 Q( float x, float y, float z ) => (g + n * x + d * y).WithZ( z ); const float h = .05f; foreach ( var (x0, y0, x1, y1) in new[] { (h, -h, h, h), (h, h, -h, h), (-h, h, -h, -h), (-h, -h, h, -h) } ) { var f = new[] { Q( x0, y0, low ), Q( x1, y1, low ), Q( x1, y1, top ), Q( x0, y0, top ) }; Face( STEEL, f, new[] { new Vector2( .02f, 0 ), new Vector2( .12f, 0 ), new Vector2( .12f, top - low ), new Vector2( .02f, top - low ) } ); }
		Quad( STEEL, Q( -h, -h, top ), Q( h, -h, top ), Q( h, h, top ), Q( -h, h, top ) );
	}
	Close();
}
// the way itself: gravel from the edge of the asphalt down to its first metres
foreach ( var w in ways )
{
	var near = cut.Where( s => MathF.Min( To( s.a, w.p ), To( s.b, w.p ) ) < OPEN ).OrderBy( s => To( (s.a + s.b) / 2, w.p ) ).ToArray(); if ( near.Length == 0 ) continue; var first = near[0]; var t = (first.b - first.a).WithZ( 0 ).Normal; var n = first.n;
	var c = first.a + t * Math.Clamp( Vector3.Dot( w.p.OrderBy( q => (q - first.a.WithZ( 0 )).Length ).First() - first.a.WithZ( 0 ), t ), -2, 4 ); const int NU = 16, NV = 9; float Down( Vector3 q ) { var h = scene.Trace.Ray( q.WithZ( c.z + 1.2f ) * U, q.WithZ( c.z - 2.5f ) * U ).Run(); return h.Hit ? h.EndPosition.z / U : Ground( q.x, q.y ); }
	Vector3 Q( float i, float v, float up = 0 ) { float u = -1 + 2 * i / NU, wide = 1.45f + 1.35f * (1 - v) * (1 - v), k = Math.Clamp( v * 1.15f, 0, 1 ); k = k * k * (3 - 2 * k); var e = c + t * (u * wide) + n * 1.16f; var q = e - n * (3.5f * v); float ez = Down( e ), g = Ground( q.x, q.y ) + .035f; return q.WithZ( (v < .01f ? ez - .003f : MathF.Max( g, ez + (g - ez) * k )) + up ); }
	void Up( string m, Vector3[] f, Vector2[] uv = null ) { if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); if ( uv is not null ) Array.Reverse( uv ); } Face( m, f, uv ); }
	for ( int i = 0; i < NU; i++ ) for ( int j = 0; j < NV; j++ ) { float v0 = j / (float)NV, v1 = (j + 1) / (float)NV; Up( GRAVEL, new[] { Q( i, v0 ), Q( i + 1, v0 ), Q( i + 1, v1 ) } ); Up( GRAVEL, new[] { Q( i, v0 ), Q( i + 1, v1 ), Q( i, v1 ) } ); }
	Flush( $"{w.id} mouth", root, true, 30, new Color( .92f, .9f, .86f ), false ); aprons++;
	// soft edges on both sides, as on the ways themselves
	foreach ( int s in new[] { 0, NU } ) for ( int j = 0; j < NV; j++ ) { float v0 = j / (float)NV, v1 = (j + 1) / (float)NV, o = s == 0 ? -2.6f : 2.6f, inn = s == 0 ? .05f : -.05f; Up( VERGE, new[] { Q( s + o, v0, .008f ), Q( s + o, v1, .008f ), Q( s + inn, v1, .008f ), Q( s + inn, v0, .008f ) }, new Vector2[] { new( v0 * 1.2f, .02f ), new( v1 * 1.2f, .02f ), new( v1 * 1.2f, .97f ), new( v0 * 1.2f, .97f ) } ); }
	Flush( $"{w.id} verge", root, false, 0, null, false );
}
return new { read = fresh.Length > 0 ? "from roads.cs" : "from file", pieces = before, cutAway = cut.Count, runs = runs.Count, dropped, terminals = ends, straightEnds = held, aprons, faceTotal, seconds = clock.Elapsed.TotalSeconds };
