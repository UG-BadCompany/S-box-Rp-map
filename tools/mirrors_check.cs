// Read-only check of the root "Basin Mirrors" (mirrors.cs): python sb.py cs lib.cs mirrors_check.cs
// For each mirror: error model, wall behind it at the four corners (gap 0 to 12 mm), a basin below its middle, and 0.6 m of free air in front of its middle.
var top = scene.Children.Where( g => g.Name == "Basin Mirrors" ).ToArray(); if ( top.Length != 1 ) return $"FAULT: {top.Length} roots named Basin Mirrors"; var bad = new List<string>(); int n = 0; var kinds = new Dictionary<string, int>();
var basins = scene.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && System.Text.RegularExpressions.Regex.IsMatch( System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ?? "" ), "^(basin_|sink_0)" ) ).Select( r => r.WorldPosition / U ).ToArray();
foreach ( var r in top[0].Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ) )
{
	cancellationToken.ThrowIfCancellationRequested(); var g = r.GameObject; var p = g.WorldPosition / U; string at = $"{g.Name} {p.x:0.00},{p.y:0.00},{p.z:0.00}"; n++; if ( r.Model is null || r.Model.IsError ) { bad.Add( at + ": error model" ); continue; }
	kinds[g.Name + ":" + r.MaterialGroup] = kinds.GetValueOrDefault( g.Name + ":" + r.MaterialGroup ) + 1; var b = r.Model.Bounds; var o = g.WorldRotation * new Vector3( 0, -1, 0 );
	foreach ( float x in new[] { b.Mins.x + .2f, b.Maxs.x - .2f } ) foreach ( float z in new[] { b.Mins.z + .2f, b.Maxs.z - .2f } )
	{
		var s = g.WorldTransform.PointToWorld( new Vector3( x, b.Mins.y - 2, z ) ); var h = scene.Trace.Ray( s, s - o * 12 ).IgnoreGameObjectHierarchy( g ).UseRenderMeshes( true ).Run(); float gap = h.Hit ? (h.Distance - 2 + b.Mins.y) / U * 1000 : 999; if ( gap < -1 || gap > 12 ) { bad.Add( $"{at}: wall {gap:0} mm behind a corner ({h.GameObject?.Name})" ); break; }
	}
	var near = basins.Where( q => MathF.Abs( q.z - p.z ) < .5f ).Select( q => (q - p).WithZ( 0 ) ).OrderBy( q => q.Length ).FirstOrDefault( new Vector3( 9, 9, 0 ) ); if ( near.Length > .2f ) bad.Add( $"{at}: nearest basin {near.Length:0.00} m away" );
	var c = g.WorldTransform.PointToWorld( new Vector3( 0, b.Mins.y - 1, b.Center.z ) ); var f = scene.Trace.Ray( c, c + o * .6f * U ).IgnoreGameObjectHierarchy( g ).UseRenderMeshes( true ).Run(); if ( f.Hit ) bad.Add( $"{at}: {f.GameObject?.Name} {f.Distance / U:0.00} m in front" );
}
return new { mirrors = n, faults = bad.Count, bad, kinds };
