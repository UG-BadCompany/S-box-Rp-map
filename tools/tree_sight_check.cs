// Read-only: do the crowns of the new street and plaza trees (kit_tree.py) hide a signal or a traffic sign from the driver, or grow into a lamp head?
// Sight: from a driver's eye (1.3 m up, in front of the sign's face) at 40, 25 and 15 m; counts leaf points within 0.35 m of the line. Lamps: leaf points within 0.45 m of the light. Run: python sb.py cs lib.cs tree_sight_check.cs
var points = new Dictionary<Model, Vector3[]>(); var trees = scene.GetAllComponents<ModelRenderer>().Where( r => (r.Model?.Name ?? "").Contains( "oak_tree_street_" ) || (r.Model?.Name ?? "").Contains( "oak_tree_plaza_" ) ).ToArray();
Vector3[] Leaves( Model m ) { if ( points.TryGetValue( m, out var had ) ) return had; return points[m] = m.GetVertices().Select( v => v.Position ).Where( p => p.z > 2 * U && p.WithZ( 0 ).Length > .3f * U ).GroupBy( p => ((int)(p.x / 6), (int)(p.y / 6), (int)(p.z / 6)) ).Select( g => g.First() ).ToArray(); }
var hiddenSigns = new List<string>(); int signs = 0, signals = 0, lines = 0, beside = 0; var kinds = new Dictionary<string, int>();
foreach ( var r in scene.GetAllComponents<ModelRenderer>().Where( r => r.GameObject.Root.Name.StartsWith( "Downtown" ) ).ToArray() )
{
	cancellationToken.ThrowIfCancellationRequested(); var n = System.IO.Path.GetFileNameWithoutExtension( r.Model?.Name ?? "" ); bool light = n.StartsWith( "signal_head" ), stop = n.StartsWith( "sign_stop" ), plate = n is "sign_plate_large" or "sign_route_board"; if ( !light && !stop && !plate ) continue; if ( light ) signals++; else signs++; kinds[n] = kinds.GetValueOrDefault( n ) + 1;
	var face = stop ? (r.WorldRotation * new Vector3( 1, 0, 0 )) : r.WorldRotation * new Vector3( 0, -1, 0 ); face = face.WithZ( 0 ).Normal; var b = r.Bounds; var aim = light ? b.Center : b.Center.WithZ( b.Maxs.z - .35f * U ); var worst = "";
	foreach ( float d in new[] { 40f, 25f, 15f } )
	{
		var eye = (aim + face * d * U).WithZ( r.GameObject.WorldPosition.z + (light ? 0 : 1.3f * U) ); if ( light ) { var t = scene.Trace.Ray( eye.WithZ( aim.z - .5f * U ), eye.WithZ( aim.z - 12 * U ) ).WithTag( "world" ).Run(); if ( !t.Hit ) continue; eye = t.HitPosition + Vector3.Up * 1.3f * U; }
		lines++; var dir = (aim - eye).Normal; float len = (aim - eye).Length; int near = 0; string who = "";
		foreach ( var t in trees ) { var c = t.WorldPosition + Vector3.Up * 7 * U; float s = Math.Clamp( Vector3.Dot( c - eye, dir ), 0, len ); if ( (eye + dir * s - c).Length > 6 * U ) continue; beside++; var x = t.WorldTransform; int k = 0; foreach ( var p in Leaves( t.Model ) ) { var q = x.PointToWorld( p ); float a = Vector3.Dot( q - eye, dir ); if ( a > 0 && a < len && (eye + dir * a - q).Length < .35f * U ) k++; } if ( k > 0 ) { near += k; who += $" {t.WorldPosition.x / U:0.0},{t.WorldPosition.y / U:0.0}({k})"; } }
		if ( near > 3 ) worst += $" at {d:0} m:{who};";
	}
	if ( worst != "" ) hiddenSigns.Add( $"{n} {r.WorldPosition.x / U:0.0},{r.WorldPosition.y / U:0.0},{r.WorldPosition.z / U:0.0} faces {MathF.Atan2( face.y, face.x ) * 57.3f:0}:{worst}" );
}
var lampsIn = new List<string>(); int lamps = 0;
foreach ( var r in scene.GetAllComponents<ModelRenderer>().Where( r => (r.Model?.Name ?? "").Contains( "lamp_street_" ) || (r.Model?.Name ?? "").Contains( "street_lamp_short" ) || (r.Model?.Name ?? "").Contains( "light_post_" ) ).ToArray() )
{
	cancellationToken.ThrowIfCancellationRequested(); lamps++; var n = r.Model.Name; var head = n.Contains( "lamp_street_arm" ) ? new Vector3( 0, -2.05f, 6.75f ) : n.Contains( "lamp_street_slim" ) ? new Vector3( 0, -2.1f, 7.12f ) : new Vector3( 0, 0, r.Model.Bounds.Maxs.z / U - .3f ); var at = r.WorldTransform.PointToWorld( head * U );
	foreach ( var t in trees.Where( t => (t.WorldPosition - at).WithZ( 0 ).Length < 4.5f * U ) ) { var x = t.WorldTransform; int k = Leaves( t.Model ).Count( p => (x.PointToWorld( p ) - at).Length < .45f * U ); if ( k > 0 ) lampsIn.Add( $"{System.IO.Path.GetFileNameWithoutExtension( n )} {at.x / U:0.0},{at.y / U:0.0} in tree {t.WorldPosition.x / U:0.0},{t.WorldPosition.y / U:0.0}, {k} points" ); }
}
return new { trees = trees.Length, signals, signs, kinds, linesTested = lines, treesBesideThem = beside, hidden = hiddenSigns.Count, hiddenSigns, lamps, lampsInCrown = lampsIn, seconds = clock.Elapsed.TotalSeconds };
