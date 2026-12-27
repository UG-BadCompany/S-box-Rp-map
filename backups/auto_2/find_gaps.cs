// Surface faults on built ground in the master scene, by rays straight down on a grid. Read-only.
// gap = bare terrain where the neighbours on both sides are paved; fight = two different surfaces within 2 mm facing up.
var s = Editor.SceneEditorSession.Active.Scene; var terrain = s.GetAllComponents<Terrain>().First().GameObject;
var areas = new (string name, float x0, float x1, float y0, float y1, float step)[] {
	("downtown", -524, -136, -384, 2, .8f), ("fernhollow", -925, -775, 522, 598, .8f), ("alder", -925, -775, 617, 693, .8f), ("birch", -925, -775, 417, 493, .8f), ("heights", 846, 1034, -924, -757, .8f), ("village", -72, 60, 842, 918, .8f), ("works", 271, 420, -294, -176, .8f), ("yard", 309, 475, -89, 1, .8f) };
var report = new List<object>();
foreach ( var a in areas )
{
	int w = (int)((a.x1 - a.x0) / a.step), h = (int)((a.y1 - a.y0) / a.step); var bare = new bool[w, h]; var fights = new Dictionary<string, (int n, Vector3 at)>();
	for ( int j = 0; j < h; j++ ) for ( int i = 0; i < w; i++ )
	{
		if ( (i & 63) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = a.x0 + (i + .5f) * a.step, y = a.y0 + (j + .5f) * a.step, g = Ground( x, y );
		var top = new Vector3( x, y, g + 2.2f ) * U; var tr = s.Trace.Ray( top, top - Vector3.Up * 3.4f * U ).Run(); if ( !tr.Hit || tr.StartedSolid ) continue;
		if ( tr.GameObject == terrain ) { bare[i, j] = true; continue; }
		if ( tr.Normal.z < .9f || tr.Component is not MeshComponent ) continue;
		var under = s.Trace.Ray( tr.EndPosition + Vector3.Up * .5f, tr.EndPosition - Vector3.Up * .08f ).IgnoreGameObject( tr.GameObject ).Run();
		if ( under.Hit && !under.StartedSolid && under.Component is MeshComponent && MathF.Abs( under.EndPosition.z - tr.EndPosition.z ) < .08f )
		{
			var key = string.Join( " + ", new[] { tr.GameObject, under.GameObject }.Select( q => q.Root.Name + "/" + q.Name ).OrderBy( q => q ) ); var f = fights.GetValueOrDefault( key ); fights[key] = (f.n + 1, f.n == 0 ? tr.EndPosition / U : f.at);
		}
	}
	// Small bare patches enclosed by paving are faults; big ones are lawns or open land.
	var seen = new bool[w, h]; var patches = new List<(int n, float x, float y)>();
	for ( int j = 0; j < h; j++ ) for ( int i = 0; i < w; i++ )
	{
		if ( !bare[i, j] || seen[i, j] ) continue; var q = new Queue<(int, int)>(); q.Enqueue( (i, j) ); seen[i, j] = true; int n = 0; float sx = 0, sy = 0; bool edge = false;
		while ( q.Count > 0 ) { var (p, r) = q.Dequeue(); n++; sx += p; sy += r; foreach ( var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) } ) { int u = p + dx, v = r + dy; if ( u < 0 || v < 0 || u >= w || v >= h ) { edge = true; continue; } if ( bare[u, v] && !seen[u, v] ) { seen[u, v] = true; q.Enqueue( (u, v) ); } } }
		if ( n <= 60 && !edge ) patches.Add( (n, a.x0 + (sx / n + .5f) * a.step, a.y0 + (sy / n + .5f) * a.step) );
	}
	report.Add( new { a.name, gaps = patches.Count, gapList = patches.OrderByDescending( p => p.n ).Take( 40 ).Select( p => $"{p.x:0.0},{p.y:0.0} ({p.n * a.step * a.step:0.0} m2)" ).ToArray(), fights = fights.OrderByDescending( f => f.Value.n ).Take( 12 ).Select( f => $"{f.Key}: {f.Value.n} pts, first {f.Value.at.x:0.0},{f.Value.at.y:0.0},{f.Value.at.z:0.00}" ).ToArray() } );
	if ( clock.Elapsed.TotalSeconds > 60 ) { report.Add( "stopped early after " + a.name ); break; }
}
return new { seconds = clock.Elapsed.TotalSeconds, report };
