// Upward surfaces near the ground that really lie on each other, less than 2.1 mm apart. Read-only. Run: python sb.py cs lib.cs flicker_check.cs
// Same question as surface_fight.txt of surface_check.cs, but the test points stand off the half-metre lines on which floors begin and end, and must lie
// inside both faces: floors that only touch along a line (41 patches in Downtown Halls on 29 Dec) are not counted. Every face has the same 0.5 m point grid.
// "flat": the two faces are parallel, real flicker. "cross": they pass through each other at an angle, only the crossing line shows.
// Writes .build/flicker_flat.txt and .build/flicker_cross.txt, one line per 6 m patch: root | position | smallest distance | points | pair.
clock.Restart(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); const float STEP = .5f, OFF = .117f; bool cut = false; long points = 0; int near = 0;
var skip = new HashSet<string> { "Underground Network", "Tunnels", "Caves", "Fountain Water", "Kit Display" };
var tops = new Dictionary<(int, int), List<(float z, Vector3 n, int who, string look)>>(); var names = new List<(string who, string root)>(); var hits = new Dictionary<(string pair, int x, int y, bool flat), (float d, int n, Vector3 at, string root)>();
foreach ( var m in scene.GetAllComponents<MeshComponent>() )
{
	var root = m.GameObject.Root.Name; if ( skip.Contains( root ) || m.Mesh is null ) continue; if ( clock.Elapsed.TotalSeconds > 50 ) { cut = true; break; } cancellationToken.ThrowIfCancellationRequested();
	int id = names.Count; names.Add( (root + "/" + (m.GameObject.Parent is GameObject q && q.Name != root ? q.Name + "/" : "") + m.GameObject.Name, root) ); var wt = m.WorldTransform;
	foreach ( var f in m.Mesh.FaceHandles )
	{
		var v = m.Mesh.GetFaceVertexPositions( f, wt ).ToArray(); if ( v.Length < 3 ) continue; for ( int i = 0; i < v.Length; i++ ) v[i] /= U; var n = Vector3.Cross( v[1] - v[0], v[2] - v[0] ).Normal; if ( n.z < .82f ) continue;
		var c = v.Aggregate( Vector3.Zero, ( a, b ) => a + b ) / v.Length; float g = Ground( c.x, c.y ); if ( c.z < g - 1.2f || c.z > g + 1.6f ) continue;
		float x0 = v.Min( p => p.x ), x1 = v.Max( p => p.x ), y0 = v.Min( p => p.y ), y1 = v.Max( p => p.y ); string look = null;
		for ( int j = (int)MathF.Ceiling( (y0 - OFF) / STEP ); j * STEP + OFF <= y1; j++ ) for ( int i = (int)MathF.Ceiling( (x0 - OFF) / STEP ); i * STEP + OFF <= x1; i++ )
		{
			float x = i * STEP + OFF, y = j * STEP + OFF; bool inside = true; for ( int k = 0; k < v.Length && inside; k++ ) { var a = v[k]; var b = v[(k + 1) % v.Length]; if ( (b.x - a.x) * (y - a.y) - (b.y - a.y) * (x - a.x) <= 0 ) inside = false; } if ( !inside ) continue; points++;
			look ??= (m.Mesh.GetFaceMaterial( f )?.ResourcePath ?? "none") + m.Color.ToString(); float z = v[0].z - (n.x * (x - v[0].x) + n.y * (y - v[0].y)) / n.z; if ( !tops.TryGetValue( (i, j), out var l ) ) tops[(i, j)] = l = new();
			foreach ( var o in l )
			{
				float d = MathF.Abs( o.z - z ); if ( d >= .0045f || o.look == look ) continue; float hi = MathF.Max( z, o.z );
				if ( scene.Trace.Ray( new Vector3( x, y, hi + .6f ) * U, new Vector3( x, y, hi + .0045f ) * U ).UseRenderMeshes( true ).Run().Hit ) continue;   // covered
				if ( d >= .0021f ) { near++; continue; } bool flat = Vector3.Dot( n, o.n ) > .9998f; var key = (names[id].who + "  with  " + names[o.who].who, (int)MathF.Floor( x / 6 ), (int)MathF.Floor( y / 6 ), flat); var was = hits.TryGetValue( key, out var w ) ? w : (d, 0, new Vector3( x, y, z ), root); hits[key] = (MathF.Min( was.Item1, d ), was.Item2 + 1, was.Item3, root);
			}
			l.Add( (z, n, id, look) );
		}
	}
}
string[] Lines( bool flat ) => hits.Where( q => q.Key.flat == flat ).OrderByDescending( q => q.Value.n ).Select( q => $"{q.Value.root} | {q.Value.at.x:0.0},{q.Value.at.y:0.0},{q.Value.at.z:0.00} | {q.Value.d * 1000:0.0} mm | {q.Value.n} points | {q.Key.pair}" ).ToArray();
var one = Lines( true ); var two = Lines( false ); System.IO.File.WriteAllLines( dir + "flicker_flat.txt", one ); System.IO.File.WriteAllLines( dir + "flicker_cross.txt", two );
return new { stoppedEarly = cut, points, flat = one.Length, cross = two.Length, pointsAt2To4mm = near, flatByRoot = hits.Where( q => q.Key.flat ).GroupBy( q => q.Value.root ).ToDictionary( g => g.Key, g => g.Count() ), worst = one.Take( 40 ).ToArray(), seconds = clock.Elapsed.TotalSeconds };
