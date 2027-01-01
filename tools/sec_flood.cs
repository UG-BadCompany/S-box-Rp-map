// Read only: how much of a building a player (32 x 32 x 72 inch, 18 inch step) can reach from a point outside, on a 0.2 m grid, every floor. Doors stand as built, so rooms behind shut doors do not count.
// Heights count in steps of 0.1 m and cells from the start point, so that no start lies on a rounding edge. Compare two runs, before and after a change. Lines: name, box, start.
var o = new List<string>(); var hull = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) ); const float C = .2f; SceneTraceResult T( Vector3 a, Vector3 b ) => scene.Trace.Box( hull, a, b ).WithoutTags( "trigger" ).Run();
foreach ( var (n, x0, y0, x1, y1, sx, sy, sz) in new[] { ("General store", 3.5f, 844f, 24f, 859f, 4.6f, 851.6f, 97.6f), ("Chapel", -34f, 880f, -8f, 893f, -9.5f, 886.5f, 97.6f), ("House No 4", -26f, 859f, -9f, 873f, -10f, 866f, 97.6f), ("House No 2", -25f, 843f, -8f, 857f, -9f, 850f, 97.6f), ("Diner", 7f, 864f, 20f, 883f, 7.6f, 873f, 97.6f), ("Farmhouse", 50f, 738f, 70.5f, 756f, 70f, 747f, 97.2f), ("Barn", 97f, 722f, 127f, 740f, 98f, 731f, 97.1f), ("Feed store", 97.5f, 755f, 112f, 769f, 98.2f, 762f, 97.2f), ("Birch 2 and 4", -822f, 464f, -805f, 481f, -817f, 464.6f, 75.2f), ("Birch 5", -848.5f, 425f, -834f, 448f, -841f, 447.6f, 75.2f), ("Parade", 948f, -845f, 1000f, -824f, 955f, -843f, 68.4f), ("Ashcombe", 870f, -807f, 908f, -776f, 889f, -806.4f, 68.2f) } )
{
	cancellationToken.ThrowIfCancellationRequested(); var s = T( new Vector3( sx, sy, sz + 1.2f ) * U, new Vector3( sx, sy, sz - 1.5f ) * U ); if ( s.StartedSolid ) { o.Add( n + ": start stands in " + s.GameObject?.Name ); continue; }
	var seen = new HashSet<(int, int, int)>(); var q = new Queue<Vector3>(); void Add( Vector3 p ) { var k = ((int)MathF.Round( (p.x / U - sx) / C ), (int)MathF.Round( (p.y / U - sy) / C ), (int)MathF.Round( p.z / U / .1f )); if ( seen.Add( k ) ) q.Enqueue( p ); } Add( s.EndPosition );
	while ( q.Count > 0 && seen.Count < 60000 )
	{
		var p = q.Dequeue(); foreach ( var d in new[] { new Vector3( 1, 0, 0 ), new Vector3( -1, 0, 0 ), new Vector3( 0, 1, 0 ), new Vector3( 0, -1, 0 ) } )
		{
			var e = p + d * C * U; if ( e.x < x0 * U || e.x > x1 * U || e.y < y0 * U || e.y > y1 * U ) continue; var at = p; bool ok = true;
			for ( int i = 0; i < 2 && ok; i++ ) { var step = d * C * U / 2; var up = at + Vector3.Up * .25f; var f = T( up, up + step ); if ( f.Hit || f.StartedSolid ) { up = T( at, at + Vector3.Up * 18 ).EndPosition; f = T( up, up + step ); } if ( f.Hit || f.StartedSolid ) { ok = false; break; } var g = T( f.EndPosition, f.EndPosition - Vector3.Up * 60 ); if ( !g.Hit ) { ok = false; break; } at = g.EndPosition; }
			if ( ok ) Add( at );
		}
	}
	o.Add( $"{n}: {seen.Count} places; by height " + string.Join( ", ", seen.GroupBy( k => k.Item3 / 10 * 1f ).OrderBy( g => g.Key ).Select( g => $"{g.Key:0} m: {g.Count()}" ) ) );
}
o.Add( $"{clock.Elapsed.TotalSeconds:0} s" ); return o;
