// Read-only (fault O6): clear height under the lowest leaves and branches of every street tree. Leaf points (0.3 m cells, lowest first, trunk left out) are dropped on what is below them: road mesh = lane, else walk.
// Writes .build/indoor_trees.txt: model, x, y, scale, lowest over walk, lowest over lane (metres), share of cells under 2.3 / 4.3 m.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var inv = System.Globalization.CultureInfo.InvariantCulture;
var cache = new Dictionary<Model, Vector3[]>(); var rows = new List<string>(); int n = 0, badWalk = 0, badLane = 0; var lows = new List<(float w, float l, float sc)>(); string shape = "";
Vector3[] Low( Model m )
{
	if ( cache.TryGetValue( m, out var r ) ) return r; var d = new Dictionary<(int, int), Vector3>(); float top = m.Bounds.Size.z, cell = top / 26;
	foreach ( var v in m.GetVertices() ) { var p = v.Position; if ( p.WithZ( 0 ).Length < top * .055f || p.z < top * .08f ) continue; var k = ((int)MathF.Floor( p.x / cell ), (int)MathF.Floor( p.y / cell )); if ( !d.TryGetValue( k, out var q ) || p.z < q.z ) d[k] = p; }
	var o = d.Values.OrderBy( p => p.z ).ToArray(); shape += $"{System.IO.Path.GetFileNameWithoutExtension( m.ResourcePath )}: tall {top / U:0.00} m at scale 1, lowest leaf at {100 * o[0].z / top:0}% of the height, 5 % quantile {100 * o[o.Length / 20].z / top:0}%, cells {o.Length}; "; return cache[m] = o;
}
foreach ( var r in s.GetAllComponents<ModelRenderer>() )
{
	var name = System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? "" ); if ( (name != "oak_tree_3" && name != "weed_tree_large") || !(r.GameObject.Root.Name.StartsWith( "Downtown" )) ) continue; if ( (++n & 7) == 0 ) cancellationToken.ThrowIfCancellationRequested(); if ( clock.Elapsed.TotalSeconds > 45 ) break;
	var x = r.GameObject.WorldTransform; float w = 99, l = 99; int cw = 0, cl = 0, bw = 0, bl = 0;
	foreach ( var p in Low( r.Model ).Where( p => p.WithZ( 0 ).Length * x.Scale.x > .8f * U ) )
	{
		var q = x.PointToWorld( p ); var h = s.Trace.Ray( q, q - Vector3.Up * 14 * U ).IgnoreGameObjectHierarchy( r.GameObject ).Run(); if ( !h.Hit ) continue; float c = h.Distance / U; if ( h.GameObject.Root.Name == "Road Network" ) { cl++; l = MathF.Min( l, c ); if ( c < 4.3f ) bl++; } else { cw++; w = MathF.Min( w, c ); if ( c < 2.3f ) bw++; }
	}
	if ( w < 2.3f ) badWalk++; if ( l < 4.3f ) badLane++; lows.Add( (w, l, x.Scale.x) ); rows.Add( string.Create( inv, $"{r.GameObject.Root.Name}\t{x.Position.x / U:0.00},{x.Position.y / U:0.00}\t{x.Scale.x:0.000}\t{w:0.00}\t{l:0.00}\t{bw}/{cw}\t{bl}/{cl}" ) );
}
System.IO.File.WriteAllLines( dir + "indoor_trees.txt", rows ); return new { n, badWalk, badLane, minWalk = lows.Min( q => q.w ), medianWalk = lows.OrderBy( q => q.w ).ElementAt( lows.Count / 2 ).w, minLane = lows.Min( q => q.l ), shape, seconds = clock.Elapsed.TotalSeconds };
