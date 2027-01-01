// Read-only: clear height under every street and plaza tree of kit_tree.py, in all of the map. Each leaf and twig point (0.3 m cells, lowest first, from 0.3 m off the trunk) is dropped on what is under it: road mesh = lane, everything else = walk.
// Wanted: 2.4 m over walks, 4.0 m over lanes, no crown in a wall, 0 old trees left where the new ones belong. "low" counts what stands under a tree too (hedges, bins, lamps), look at the named object before calling it a fault.
// Writes .build/tree_clear.txt. Goes on from where it stopped: repeat until done is true. Run: python sb.py cs lib.cs tree_clear_check.cs
var list = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/tree_clear.txt" ); var atFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/tree_clear_at.txt" ); int from = System.IO.File.Exists( atFile ) ? int.Parse( System.IO.File.ReadAllText( atFile ) ) : 0; var inv = System.Globalization.CultureInfo.InvariantCulture;
var trees = scene.GetAllComponents<ModelRenderer>().Where( r => (r.Model?.Name ?? "").Contains( "oak_tree_street_" ) || (r.Model?.Name ?? "").Contains( "oak_tree_plaza_" ) ).OrderBy( r => r.WorldPosition.x ).ThenBy( r => r.WorldPosition.y ).ToArray(); if ( from >= trees.Length ) from = 0; if ( from == 0 ) System.IO.File.WriteAllText( list, "" );
var cache = new Dictionary<Model, Vector3[]>(); Vector3[] Low( Model m )
{
	if ( cache.TryGetValue( m, out var r ) ) return r; var d = new Dictionary<(int, int), Vector3>(); const float C = .3f * U;
	foreach ( var v in m.GetVertices() ) { var p = v.Position; if ( p.WithZ( 0 ).Length < .3f * U || p.z < .6f * U ) continue; var k = ((int)MathF.Floor( p.x / C ), (int)MathF.Floor( p.y / C )); if ( !d.TryGetValue( k, out var q ) || p.z < q.z ) d[k] = p; }
	return cache[m] = d.Values.OrderBy( p => p.z ).ToArray();
}
var rows = new List<string>(); var bad = new List<string>(); int start = from;
for ( ; from < trees.Length && clock.Elapsed.TotalSeconds < 28; from++ )
{
	cancellationToken.ThrowIfCancellationRequested(); var r = trees[from]; var x = r.WorldTransform; float w = 99, l = 99; string wOn = "", lOn = ""; int n = 0, wall = 0; var wallOn = "";
	foreach ( var p in Low( r.Model ) )
	{
		var q = x.PointToWorld( p ); n++; var h = scene.Trace.Ray( q, q - Vector3.Up * 14 * U ).IgnoreGameObjectHierarchy( r.GameObject ).WithoutTags( "player" ).Run(); if ( h.Hit && !h.StartedSolid ) { float c = h.Distance / U; if ( h.GameObject.Root.Name == "Road Network" ) { if ( c < l ) { l = c; lOn = h.GameObject.Name; } } else if ( c < w ) { w = c; wOn = $"{h.GameObject.Root.Name}/{h.GameObject.Name}"; } }
		var stem = x.Position.WithZ( q.z ); var s = scene.Trace.Ray( stem, q ).IgnoreGameObjectHierarchy( r.GameObject ).WithoutTags( "player" ).Run(); if ( s.Hit ) { wall++; wallOn = $"{s.GameObject?.Root.Name}/{s.GameObject?.Name}"; }
	}
	var row = string.Create( inv, $"{r.GameObject.Root.Name}\t{System.IO.Path.GetFileNameWithoutExtension( r.Model.Name )}\t{x.Position.x / U:0.0},{x.Position.y / U:0.0}\t{x.Scale.x:0.00}\twalk {w:0.00} {wOn}\tlane {l:0.00} {lOn}\tbehind a wall {100f * wall / Math.Max( 1, n ):0}% {wallOn}" ); rows.Add( row ); if ( w < 2.4f || l < 4f || wall > n * .12f ) bad.Add( row );
}
System.IO.File.AppendAllLines( list, rows ); bool done = from >= trees.Length; System.IO.File.WriteAllText( atFile, done ? "0" : from.ToString() );
var old = scene.GetAllComponents<ModelRenderer>().Where( r => r.GameObject.Root.Name.StartsWith( "Downtown" ) && ((r.Model?.Name ?? "").EndsWith( "oak_tree_3.vmdl" ) || (r.Model?.Name ?? "").EndsWith( "weed_tree_large.vmdl" )) ).GroupBy( r => r.GameObject.Root.Name ).ToDictionary( g => g.Key, g => g.Count() );
return new { done, from = start, to = from, of = trees.Length, byModel = trees.GroupBy( r => System.IO.Path.GetFileNameWithoutExtension( r.Model.Name ) ).ToDictionary( g => g.Key, g => g.Count() ), naturalTreesLeftDowntown = old, bad, seconds = clock.Elapsed.TotalSeconds };
