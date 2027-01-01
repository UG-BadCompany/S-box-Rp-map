// Read-only: every junction of the road network. Drives along each side road onto the other road, along the other road past the mouth, and round both corners,
// and reports the biggest height step per 10 cm on each. Writes .build/joints_all.txt; returns the joints with a step above 3 cm.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" );
var roads = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir + "roads.json" ) ).RootElement.EnumerateArray().Select( e => { System.Text.Json.JsonElement G( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value; return (id: G( "id" ).GetString(), half: G( "half" ).GetSingle(), p: G( "pts" ).EnumerateArray().Select( a => { var v = a.EnumerateArray().Select( x => x.GetSingle() ).ToArray(); return new Vector3( v[0], v[1], v[2] ); } ).ToArray()); } ).ToArray();
(float d, float at) Near( Vector3[] p, Vector3 q ) { float bd = 1e9f, ba = 0; for ( int i = 0; i + 1 < p.Length; i++ ) { var a = p[i].WithZ( 0 ); var e = p[i + 1].WithZ( 0 ) - a; float t = Math.Clamp( Vector3.Dot( q.WithZ( 0 ) - a, e ) / MathF.Max( e.LengthSquared, 1e-6f ), 0, 1 ), d = (a + e * t - q.WithZ( 0 )).Length; if ( d < bd ) { bd = d; ba = i + t; } } return (bd, ba); }
(Vector3 p, Vector3 t) At( Vector3[] p, float k ) { k = Math.Clamp( k, 0, p.Length - 1.001f ); int i = (int)k; return (Vector3.Lerp( p[i], p[i + 1], k - i ), (p[i + 1] - p[i]).WithZ( 0 ).Normal); }
(float step, string at) Drive( List<Vector3> way )
{
	float last = float.NaN, max = 0; string at = "", lastName = "";
	for ( int i = 0; i + 1 < way.Count; i++ )
	{
		float len = (way[i + 1] - way[i]).WithZ( 0 ).Length; int n = Math.Max( 1, (int)MathF.Round( len / .1f ) );
		for ( int k = 0; k < n; k++ )
		{
			var q = Vector3.Lerp( way[i], way[i + 1], (k + .37f) / n ) + new Vector3( .013f, .017f, 0 ); var h = s.Trace.Ray( (q + Vector3.Up * 1.6f) * U, (q - Vector3.Up * 3) * U ).Run(); if ( !h.Hit ) { last = float.NaN; continue; }
			float z = h.EndPosition.z / U; string name = $"{h.GameObject.Root.Name}/{h.GameObject.Name}"; if ( !float.IsNaN( last ) && MathF.Abs( z - last ) > max ) { max = MathF.Abs( z - last ); at = $"({q.x:0.0},{q.y:0.0},{z:0.00}) {lastName} > {name}"; } last = z; lastName = name;
		}
	}
	return (max, at);
}
var rows = new List<string>(); var bad = new List<string>(); int joints = 0;
foreach ( var a in roads ) foreach ( var b in roads )
{
	if ( a.id == b.id || b.id.StartsWith( "t_" ) && !a.id.StartsWith( "t_" ) ) continue; bool trail = a.id.StartsWith( "t_" );
	var spots = new List<(float ka, float kb, int into)>();   // into: the way that a runs onto b (+1 forwards, -1 backwards, 0 crosses)
	foreach ( int e in new[] { 0, a.p.Length - 1 } ) { var n = Near( b.p, a.p[e] ); if ( n.d < b.half + 3 ) spots.Add( (e, n.at, e == 0 ? -1 : 1) ); }
	if ( spots.Count == 0 && string.CompareOrdinal( a.id, b.id ) < 0 && !trail ) { float bd = 1e9f; int bk = 0; for ( int k = 0; k < a.p.Length; k++ ) { float d = Near( b.p, a.p[k] ).d; if ( d < bd ) { bd = d; bk = k; } } if ( bd < 1.5f ) spots.Add( (bk, Near( b.p, a.p[bk] ).at, 0) ); }
	foreach ( var (ka, kb, into) in spots )
	{
		cancellationToken.ThrowIfCancellationRequested(); joints++; var o = a.p[(int)ka]; bool star = kb < 1.5f || kb > b.p.Length - 2.5f; var res = new List<(float step, string what)>(); void Add( string what, List<Vector3> w ) { var (st, at) = Drive( w ); res.Add( (st, what + " " + at) ); }
		foreach ( float f in new[] { -.7f, -.35f, 0, .35f, .7f } )
		{
			Vector3 Off( Vector3[] p, float k, float off ) { var (q, t) = At( p, k ); return q + new Vector3( -t.y, t.x, 0 ) * off; }
			var w = new List<Vector3>(); if ( into == 0 ) for ( float k = -12; k <= 12; k += 1 ) w.Add( Off( a.p, ka + k, f * a.half ) );
			else { for ( float k = 14; k >= 0; k -= 1 ) w.Add( Off( a.p, ka - into * k, f * a.half ) ); if ( !star ) { var (_, t) = At( a.p, ka ); w.Add( w[^1] + t * into * (b.half - .6f - Near( b.p, o ).d) ); } }
			Add( $"along {a.id} {f * a.half:0.0}", w ); if ( !star && !trail ) { w = new(); for ( float k = -9; k <= 9; k += 1 ) w.Add( Off( b.p, kb + k, f * b.half ) ); Add( $"past on {b.id} {f * b.half:0.0}", w ); }
		}
		if ( into != 0 ) foreach ( int turn in new[] { -1, 1 } )
		{
			if ( star && (turn < 0) == (kb < 1.5f) ) continue; var p0 = At( a.p, ka - into * 6 ).p; var p2 = At( b.p, kb + turn * 6 ).p;
			foreach ( float sh in new[] { 0f, .9f } ) { var w = new List<Vector3>(); var c = At( b.p, kb ).p; var inw = (p0 + p2 - c * 2).WithZ( 0 ).Normal * sh; for ( int i = 0; i <= 24; i++ ) { float t = i / 24f; w.Add( p0 * (1 - t) * (1 - t) + c * 2 * t * (1 - t) + p2 * t * t + inw * MathF.Sin( t * MathF.PI ) ); } Add( $"turn {a.id}>{b.id}{(turn > 0 ? "+" : "-")}", w ); }
		}
		var top = res.OrderByDescending( r => r.step ).ToList(); string head = $"{a.id}/{b.id} at ({o.x:0.0},{o.y:0.0}){(star ? " ends meet" : into == 0 ? " crossing" : "")}: {top[0].step * 100:0.0} cm"; rows.Add( head ); foreach ( var r in top.Where( r => r.step > .02f ) ) rows.Add( $"    {r.step * 100:0.0} cm {r.what}" ); if ( top[0].step > .03f ) bad.Add( head + ", " + top[0].what + $" [{top.Count( r => r.step > .03f )}/{top.Count}]" );
	}
}
System.IO.File.WriteAllLines( dir + "joints_all.txt", rows ); return new { joints, over3cm = bad.Count, bad, seconds = clock.Elapsed.TotalSeconds };
