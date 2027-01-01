// Floods a place on foot with a player box 32 in wide and 72 in high (steps up to 18 in, drops to 24 in), every door taken as open.
// .build/flood.txt: line 1 "x0 y0 x1 y1 startx starty startz" in metres, then "name x y z" goals. Doors are switched off for the test and on again; nothing else changes.
var sc = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f, G = 6f; var ci = System.Globalization.CultureInfo.InvariantCulture; float N( string s ) => float.Parse( s, ci );
var lines = System.IO.File.ReadAllLines( System.IO.Path.Combine( System.IO.Directory.GetParent( Project.Current.RootDirectory.FullName ).FullName, ".build", "flood.txt" ) ).Where( l => l.Trim() != "" ).Select( l => l.Trim().Split( ' ' ) ).ToArray(); var b = lines[0].Select( N ).ToArray();
var lo = new Vector3( b[0], b[1], 0 ) * U; var hi = new Vector3( b[2], b[3], 0 ) * U; var start = new Vector3( b[4], b[5], b[6] ) * U + Vector3.Up * 4; var hull = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) ); var clock = System.Diagnostics.Stopwatch.StartNew();
var off = sc.GetAllComponents<Sandbox.Mapping.Door>().Select( d => d.GameObject ).Where( g => g.Enabled && g.WorldPosition.x > lo.x - 200 && g.WorldPosition.x < hi.x + 200 && g.WorldPosition.y > lo.y - 200 && g.WorldPosition.y < hi.y + 200 ).ToArray(); foreach ( var g in off ) g.Enabled = false;
var seen = new HashSet<(int, int, int)>(); var spots = new List<Vector3>(); bool full = false;
try
{
	SceneTraceResult T( Vector3 a, Vector3 c ) => sc.Trace.Box( hull, a, c ).WithoutTags( "player", "trigger" ).Run();
	var d0 = T( start, start - Vector3.Up * 60 ); if ( d0.StartedSolid ) return "start is inside something: " + d0.GameObject?.Name; var q = new Queue<Vector3>(); q.Enqueue( d0.EndPosition ); spots.Add( d0.EndPosition );
	(int, int, int) Key( Vector3 p ) => ((int)MathF.Round( p.x / G ), (int)MathF.Round( p.y / G ), (int)MathF.Round( p.z / 30 )); seen.Add( Key( d0.EndPosition ) );
	while ( q.Count > 0 )
	{
		if ( clock.Elapsed.TotalSeconds > 50 ) { full = true; break; } var p = q.Dequeue();
		foreach ( var dir in new[] { Vector3.Forward, Vector3.Backward, Vector3.Left, Vector3.Right } )
		{
			var to = p + dir * G; if ( to.x < lo.x || to.x > hi.x || to.y < lo.y || to.y > hi.y || seen.Contains( Key( to ) ) ) continue;
			var r = T( p + Vector3.Up * .5f, to + Vector3.Up * .5f ); Vector3 at;
			if ( !r.Hit ) at = to; else { var up = T( p + Vector3.Up * .5f, p + Vector3.Up * 18 ); var over = T( up.EndPosition, up.EndPosition + dir * G ); if ( over.Hit || over.StartedSolid ) continue; at = over.EndPosition; }
			var down = T( at + Vector3.Up * .5f, at - Vector3.Up * 42 ); if ( !down.Hit || down.StartedSolid ) continue; var e = down.EndPosition; if ( e.z < p.z - 24 ) continue; if ( seen.Add( Key( e ) ) ) { q.Enqueue( e ); spots.Add( e ); }
		}
	}
}
finally { foreach ( var g in off ) if ( g.IsValid() ) g.Enabled = true; }
var bad = new List<string>(); int ok = 0; foreach ( var l in lines.Skip( 1 ) ) { var g = new Vector3( N( l[1] ), N( l[2] ), N( l[3] ) ) * U; var near = spots.Where( s => MathF.Abs( s.z - g.z ) < 30 ).Select( s => (s - g).WithZ( 0 ).Length / U ).DefaultIfEmpty( 99 ).Min(); if ( near < .45f ) ok++; else bad.Add( $"{l[0]} nearest {near:0.0} m" ); }
return new { reached = ok, notReached = bad, spots = spots.Count, timeUp = full, doorsOpened = off.Length, seconds = clock.Elapsed.TotalSeconds };
