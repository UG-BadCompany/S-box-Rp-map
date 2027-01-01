// Read-only: plans camera places from which every indoor prop is seen. In: .build/indoor_targets.txt "i x y z floor" (metres), out: .build/indoor_views.txt "x y z yaw props..." . Used by indoor_tour.py.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var inv = System.Globalization.CultureInfo.InvariantCulture;
var results = new List<object>(); foreach ( var tag in System.IO.File.ReadAllText( dir + "indoor_tags.txt" ).Split( ' ', StringSplitOptions.RemoveEmptyEntries ) )
{
if ( clock.Elapsed.TotalSeconds > 45 ) { results.Add( tag + " not reached" ); continue; }
var T = System.IO.File.ReadAllLines( dir + $"indoor_targets_{tag}.txt" ).Where( l => l.Length > 5 ).Select( l => l.Split( ' ' ).Select( q => float.Parse( q, inv ) ).ToArray() ).Select( v => (id: (int)v[0], p: new Vector3( v[1], v[2], v[3] ), f: v[4]) ).ToArray();
var grid = new Dictionary<(int, int), List<int>>(); for ( int i = 0; i < T.Length; i++ ) { var k = ((int)MathF.Floor( T[i].p.x / 7 ), (int)MathF.Floor( T[i].p.y / 7 )); if ( !grid.TryGetValue( k, out var l ) ) grid[k] = l = new(); l.Add( i ); }
SceneTraceResult Wall( Vector3 a, Vector3 b ) { var t = s.Trace.Ray( a * U, b * U ); var h = t.Run(); for ( int k = 0; k < 6 && h.Hit && h.Component is not MeshComponent && h.Component is not Terrain && h.GameObject is not null; k++ ) { t = t.IgnoreGameObjectHierarchy( h.GameObject ); h = t.Run(); } return h; }
var cand = new Dictionary<(int, int, int), Vector3>(); foreach ( var t in T ) for ( int a = -9; a <= 9; a++ ) for ( int b = -9; b <= 9; b++ ) { int gx = (int)MathF.Round( t.p.x * 2 ) + a, gy = (int)MathF.Round( t.p.y * 2 ) + b; var k = (gx, gy, (int)MathF.Round( t.f )); if ( !cand.ContainsKey( k ) ) cand[k] = new Vector3( gx / 2f, gy / 2f, t.f + 1.62f ); }
var see = new List<(Vector3 p, List<(int t, float yaw, float w)> l)>(); int n = 0; var bx = new BBox( -.22f * U, .22f * U );
foreach ( var c in cand.Values )
{
	if ( (++n & 63) == 0 ) cancellationToken.ThrowIfCancellationRequested(); if ( clock.Elapsed.TotalSeconds > 45 ) break;
	if ( s.Trace.Box( bx, c * U, c * U + Vector3.Up * .1f ).Run().Hit ) continue; var dn = Wall( c, c - Vector3.Up * 2.2f ); if ( !dn.Hit || dn.Distance / U < 1.2f ) continue; if ( !Wall( c, c + Vector3.Up * 14 ).Hit ) continue;
	int hx = (int)MathF.Floor( c.x / 7 ), hy = (int)MathF.Floor( c.y / 7 ); var l = new List<(int, float, float)>();
	for ( int i = -1; i <= 1; i++ ) for ( int j = -1; j <= 1; j++ ) if ( grid.TryGetValue( (hx + i, hy + j), out var g ) ) foreach ( int k in g )
	{
		var d = T[k].p - c; float dh = d.WithZ( 0 ).Length; if ( dh < 1.3f || dh > 7 || d.z / dh > .2f || d.z / dh < -.62f ) continue; var h = Wall( c, T[k].p ); if ( h.Hit && (h.EndPosition / U - T[k].p).Length > .45f ) continue;
		l.Add( (k, MathF.Atan2( d.y, d.x ) * 180 / MathF.PI, dh < 5 ? 1 : .6f) );
	}
	if ( l.Count > 0 ) see.Add( (c, l) );
}
var left = new HashSet<int>( Enumerable.Range( 0, T.Length ) ); var rows = new List<string>(); var best = see.Select( q => 1e9f ).ToArray(); double planned = clock.Elapsed.TotalSeconds;
(float s, float yaw) Score( int c ) { float bs = 0, by = 0; var l = see[c].l.Where( q => left.Contains( q.t ) ).ToArray(); if ( l.Length == 0 ) return (0, 0); for ( int y = 0; y < 360; y += 15 ) { float v = 0; foreach ( var q in l ) { float a = MathF.Abs( (q.yaw - y + 540) % 360 - 180 ); if ( a < 33 ) v += q.w * (a < 26 ? 1 : .7f); } if ( v > bs ) { bs = v; by = y; } } return (bs, by); }
while ( left.Count > 0 && clock.Elapsed.TotalSeconds < 58 )
{
	int bi = -1; float bs = 0, by = 0; foreach ( int c in Enumerable.Range( 0, see.Count ).OrderByDescending( q => best[q] ) ) { if ( best[c] <= bs ) break; var (v, y) = Score( c ); best[c] = v; if ( v > bs ) { bs = v; by = y; bi = c; } }
	if ( bi < 0 ) break; var got = see[bi].l.Where( q => MathF.Abs( (q.yaw - by + 540) % 360 - 180 ) < 33 ).Select( q => q.t ).ToArray(); int fresh = got.Count( left.Contains ); foreach ( int g in got ) left.Remove( g ); var p = see[bi].p;
	rows.Add( string.Create( inv, $"{p.x:0.00} {p.y:0.00} {p.z:0.00} {by:0} {fresh} " ) + string.Join( ",", got.Select( g => T[g].id ) ) );
}
System.IO.File.WriteAllLines( dir + $"indoor_views_{tag}.txt", rows ); results.Add( new { tag, targets = T.Length, cand = cand.Count, usable = see.Count, views = rows.Count, unseen = string.Join( ",", left.Take( 80 ).Select( q => T[q].id ) ), unseenN = left.Count, planned, seconds = clock.Elapsed.TotalSeconds } );
}
return results;
