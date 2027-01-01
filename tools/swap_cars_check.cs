// Do the parked cars (tag "parked", swap_cars.cs) shut a way? Round every car a field of 10 x 10 m (lorries 18 x 18 m) is walked by a hull, with and without the cars; doors count as open.
// "blocks": two places that belong together (each 1.5 m2 and more) come apart for a player 0.6 m wide. "narrows": the same for a way 1.2 m wide, on foot ground higher than the car's own.
// Read-only. Goes on by itself from .build/cars_at.txt until done. Run: python sb.py cs lib.cs swap_cars_check.cs
var file = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/cars_at.txt" ); int from = System.IO.File.Exists( file ) ? int.Parse( System.IO.File.ReadAllText( file ) ) : 0;
var cars = scene.GetAllObjects( true ).Where( g => g.Tags.Has( "parked" ) && g.Enabled ).OrderBy( g => g.WorldPosition.x ).ThenBy( g => g.WorldPosition.y ).ToArray(); if ( from >= cars.Length ) from = 0; var rows = new List<string>(); int i0 = from; const float S = .3f;
for ( ; from < cars.Length && clock.Elapsed.TotalSeconds < 32; from++ )
{
	cancellationToken.ThrowIfCancellationRequested(); var g = cars[from]; int M = g.Name is "trailer_low" or "truck_tractor" ? 60 : 34; var c = g.WorldPosition / U; var z = new float[M, M];
	for ( int i = 0; i < M; i++ ) for ( int j = 0; j < M; j++ ) { var p = new Vector3( c.x + (i - M / 2 + .5f) * S, c.y + (j - M / 2 + .5f) * S, c.z ); var t = scene.Trace.Ray( (p + Vector3.Up * 1.5f) * U, (p - Vector3.Up * 1.2f) * U ).WithoutTags( "door", "parked" ).Run(); z[i, j] = t.Hit && !t.StartedSolid ? t.HitPosition.z / U : float.NaN; }
	int[,] Zones( float wide, bool with )
	{
		var free = new bool[M, M]; for ( int i = 0; i < M; i++ ) for ( int j = 0; j < M; j++ ) { if ( float.IsNaN( z[i, j] ) ) continue; var q = new Vector3( c.x + (i - M / 2 + .5f) * S, c.y + (j - M / 2 + .5f) * S, z[i, j] + .47f + .65f ) * U; var tr = scene.Trace.Box( new Vector3( wide, wide, 1.3f ) * U, q, q + Vector3.Up * .5f ); var t = (with ? tr.WithoutTags( "door" ) : tr.WithoutTags( "door", "parked" )).Run(); free[i, j] = !t.Hit && !t.StartedSolid; }
		var id = new int[M, M]; int n = 0; for ( int i = 0; i < M; i++ ) for ( int j = 0; j < M; j++ ) { if ( !free[i, j] || id[i, j] != 0 ) continue; n++; var todo = new Queue<(int, int)>(); todo.Enqueue( (i, j) ); id[i, j] = n; while ( todo.Count > 0 ) { var (a, b) = todo.Dequeue(); foreach ( var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) } ) { int x = a + dx, y = b + dy; if ( x < 0 || y < 0 || x >= M || y >= M || !free[x, y] || id[x, y] != 0 || MathF.Abs( z[x, y] - z[a, b] ) > .5f ) continue; id[x, y] = n; todo.Enqueue( (x, y) ); } } }
		return id;
	}
	foreach ( float wide in new[] { .6f, 1.2f } )
	{
		var a = Zones( wide, false ); var b = Zones( wide, true ); var parts = new Dictionary<int, Dictionary<int, (int n, float x, float y, float z)>>(); for ( int i = 0; i < M; i++ ) for ( int j = 0; j < M; j++ ) if ( a[i, j] != 0 && b[i, j] != 0 ) { if ( !parts.TryGetValue( a[i, j], out var d ) ) parts[a[i, j]] = d = new(); var o = d.GetValueOrDefault( b[i, j] ); d[b[i, j]] = (o.n + 1, o.x + i, o.y + j, o.z + z[i, j]); }
		foreach ( var d in parts.Values ) { var big = d.Values.Where( q => q.n >= 17 ).OrderByDescending( q => q.n ).ToArray(); if ( big.Length < 2 ) continue; foreach ( var q in big.Skip( 1 ) ) { float qx = c.x + (q.x / q.n - M / 2 + .5f) * S, qy = c.y + (q.y / q.n - M / 2 + .5f) * S, qz = q.z / q.n - c.z; if ( wide > 1 && qz < .07f ) continue; rows.Add( $"{(wide < 1 ? "blocks" : "narrows")} {g.Root.Name} {g.Name} {c.x:0.0},{c.y:0.0},{c.z:0.00} yaw {g.WorldRotation.Yaw() - 90:0}: {q.n * S * S:0.0} m2 cut off round {qx:0.0},{qy:0.0}, {qz:+0.00;-0.00} over the car's ground" ); } }
	}
}
bool done = from >= cars.Length; System.IO.File.WriteAllText( file, done ? "0" : from.ToString() ); return new { done, checkedFrom = i0, to = from, of = cars.Length, rows, seconds = clock.Elapsed.TotalSeconds };
