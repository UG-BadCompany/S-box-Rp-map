// Fills small holes between paved surfaces, where bare ground shows, with the paving next to them. Root "Gap Fill" is rebuilt on every run.
// Run last, after every area script: python sb.py cs lib.cs fill_gaps.cs   Reads .build/fill_mode.txt: "dry" lists only.
bool dry = System.IO.File.Exists( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/fill_mode.txt" ) ) && System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/fill_mode.txt" ) ).Contains( "dry" );
var terrain = scene.GetAllComponents<Terrain>().First().GameObject; const float C = .25f;
foreach ( var old in scene.Children.Where( g => g.Name == "Gap Fill" ).ToArray() ) old.DestroyImmediate();
var areas = new (string name, float x0, float x1, float y0, float y1)[] { ("downtown", -524, -136, -384, 2), ("heights", 846, 1034, -924, -757) };
// Green on purpose: lawns and planted strips behind walls.
bool Keep( float x, float y ) => x > -341 && x < -339 && y < -338 && y > -364 || y < -379 && y > -382;
bool Forced( float x, float y ) => x > -347 && x < -335 && y > -211 && y < -199;   // street corner partly under the bank canopy
bool x0Indoor( float x, float y ) => x > -453 && x < -446 && y > -255 && y < -248;   // restaurant kitchen, floored already
var fills = new Dictionary<(Material m, Color c), List<(Vector3[] p, Vector2[] uv)>>(); var list = new List<string>(); int cells = 0, skippedGreen = 0;
foreach ( var a in areas )
{
	int w = (int)((a.x1 - a.x0) / C), h = (int)((a.y1 - a.y0) / C); var bare = new bool[w, h];
	for ( int j = 0; j < h; j++ ) for ( int i = 0; i < w; i++ )
	{
		if ( (i & 63) == 0 ) cancellationToken.ThrowIfCancellationRequested();
		float x = a.x0 + (i + .5f) * C, y = a.y0 + (j + .5f) * C, g = Ground( x, y ); var low = new Vector3( x, y, g - 1.2f ) * U; var tr = scene.Trace.Ray( new Vector3( x, y, g + 2.2f ) * U, low ).Run();
		if ( tr.Hit && !tr.StartedSolid && tr.GameObject == terrain ) bare[i, j] = Forced( x, y ) || scene.Trace.Ray( new Vector3( x, y, g + 120 ) * U, low ).Run().GameObject == terrain;
	}
	var seen = new bool[w, h];
	for ( int j = 0; j < h; j++ ) for ( int i = 0; i < w; i++ )
	{
		if ( !bare[i, j] || seen[i, j] ) continue; var q = new Queue<(int i, int j)>(); q.Enqueue( (i, j) ); seen[i, j] = true; var patch = new List<(int i, int j)>(); bool edge = false;
		while ( q.Count > 0 ) { var c = q.Dequeue(); patch.Add( c ); foreach ( var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) } ) { int u = c.i + dx, v = c.j + dy; if ( u < 0 || v < 0 || u >= w || v >= h ) { edge = true; continue; } if ( bare[u, v] && !seen[u, v] ) { seen[u, v] = true; q.Enqueue( (u, v) ); } } }
		float mx = a.x0 + ((float)patch.Average( c => c.i ) + .5f) * C, my = a.y0 + ((float)patch.Average( c => c.j ) + .5f) * C; if ( edge || patch.Count > (Forced( mx, my ) ? 300 : 80) || Keep( mx, my ) ) continue;
		// What lies round it: material, tint and level of the flat surfaces touching the hole.
		var round = new List<(Material m, Color c, float z)>(); int walls = 0;
		foreach ( var c in patch ) foreach ( var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) } )
		{
			int u = c.i + dx, v = c.j + dy; if ( bare[u, v] ) continue; float x = a.x0 + (u + .5f) * C, y = a.y0 + (v + .5f) * C, g = Ground( x, y );
			var t = scene.Trace.Ray( new Vector3( x, y, g + 2.2f ) * U, new Vector3( x, y, g - 1.2f ) * U ).Run(); if ( !t.Hit || t.StartedSolid || t.Normal.z < .95f || t.Component is not MeshComponent mc || t.EndPosition.z / U > g + .6f ) { walls++; continue; }
			var f = mc.Mesh.TriangleToFace( t.Triangle ); var m = f.IsValid ? mc.Mesh.GetFaceMaterial( f ) : null; if ( m is not null ) round.Add( (m, mc.Color, t.EndPosition.z / U) );
		}
		if ( round.Count == 0 || walls > round.Count * 2 && !Forced( mx, my ) ) continue; var best = round.GroupBy( r => (r.m, r.c) ).OrderByDescending( r => r.Count() ).First(); string id = best.Key.m.ResourceName ?? "?";
		float z = round.Min( r => r.z ) - .012f, spread = round.Max( r => r.z ) - round.Min( r => r.z );
		if ( id.Contains( "grass" ) || id.Contains( "lawn" ) || id.Contains( "dirt" ) || id.Contains( "soil" ) || id.Contains( "leaves" ) || id.Contains( "wood" ) || id.Contains( "gravel" ) || x0Indoor( mx, my ) ) { skippedGreen++; continue; }
		list.Add( $"{a.name} {mx:0.0},{my:0.0} {patch.Count * C * C:0.0} m2 with {id}, level spread {spread * 100:0} cm, walls {walls}/{round.Count}" ); cells += patch.Count; if ( dry ) continue;
		var set = patch.ToHashSet(); foreach ( var c in patch ) for ( int dy = -1; dy <= 1; dy++ ) for ( int dx = -1; dx <= 1; dx++ ) set.Add( (c.i + dx, c.j + dy) );
		if ( !fills.TryGetValue( best.Key, out var into ) ) fills[best.Key] = into = new();
		foreach ( var (u, v) in set )
		{
			float x = a.x0 + u * C, y = a.y0 + v * C; if ( Ground( x + C / 2, y + C / 2 ) > z ) continue; var p = new[] { new Vector3( x, y, z ), new Vector3( x + C, y, z ), new Vector3( x + C, y + C, z ), new Vector3( x, y + C, z ) };
			into.Add( (p, p.Select( k => new Vector2( k.x, -k.y ) / 3.2512f ).ToArray()) );
		}
	}
}
if ( !dry )
{
	var root = Root( "Gap Fill" ); foreach ( var (key, parts) in fills ) { var name = "fill " + matCache.Count; matCache[name] = key.m; foreach ( var (p, uv) in parts ) Face( name, p, uv ); Flush( key.m.ResourceName, root, true, 0, key.c, false ); }
}
return new { dry, holes = list.Count, squareMetres = cells * C * C, skippedGreen, faceTotal, list = list.OrderByDescending( l => l.Length ).Take( 90 ).ToArray(), seconds = clock.Elapsed.TotalSeconds };
