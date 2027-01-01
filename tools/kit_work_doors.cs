// Kit models that stand in the way within 1 m of a door frame, and kit models that stand inside each other. Read only.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>(); int frames = 0, pieces = 0; using var scope = s.Push();
var roots = s.Children.Where( g => g.Name is "Downtown Police" or "Downtown Medical" or "Downtown Finance" or "Downtown Retail" or "Downtown Halls" or "Foundry Works" or "Industrial District" or "Works East" or "Surfside" or "Surfside Village" || g.Name.Contains( "Surfside" ) ).ToArray();
foreach ( var g in roots ) foreach ( var o in g.GetAllObjects( true ) )
{
	var r = o.Components.Get<ModelRenderer>( true ); if ( r is null || r.Model is null ) continue; var path = r.Model.ResourcePath;
	if ( path.Contains( "doorframe" ) )
	{
		frames++; var f = o.WorldRotation.Forward; float half = path.Contains( "double" ) ? .9f : .32f;
		foreach ( int k in new[] { -1, 1 } ) for ( float d = .45f; d < 1f; d += .25f )
		{
			var c = o.WorldPosition + f * k * d * U + Vector3.Up * 1.0f * U; var side = o.WorldRotation.Left; var e = new Vector3( MathF.Abs( f.x ) * .12f + MathF.Abs( side.x ) * half, MathF.Abs( f.y ) * .12f + MathF.Abs( side.y ) * half, .82f ) * U;
			foreach ( var t in s.Trace.Box( new BBox( -e, e ), c, c + Vector3.Up * .1f ).RunAll() ) if ( t.GameObject?.Components.Get<ModelRenderer>( true )?.Model?.ResourcePath is { } p && p.Contains( "ironvale_kit" ) ) { rows.Add( $"{g.Name}: {t.GameObject.Name} {t.GameObject.WorldPosition / U:0.0} blocks door {o.WorldPosition / U:0.0} at {k * d:0.0} m" ); d = 9; break; }
		}
	}
	else if ( path.Contains( "ironvale_kit" ) ) pieces++;
}
var kit = roots.SelectMany( g => g.GetAllObjects( true ) ).Select( o => o.Components.Get<ModelCollider>( true ) ).Where( c => c.IsValid() && (c.Model?.ResourcePath?.Contains( "ironvale_kit" ) ?? false) ).ToArray(); var seen = new HashSet<(GameObject, GameObject)>(); var inside = new List<string>();
foreach ( var c in kit )
{
	cancellationToken.ThrowIfCancellationRequested(); var b = c.Model.Bounds; if ( b.Size.z < 14 ) continue; var e = b.Size * .5f * .72f; e.z = b.Size.z * .3f; var at = c.WorldTransform.PointToWorld( b.Center );
	foreach ( var t in s.Trace.Box( new BBox( -e, e ), at, at ).Rotated( c.WorldRotation ).IgnoreGameObjectHierarchy( c.GameObject ).RunAll() ) { var o = t.GameObject; if ( o is null || o.Name.StartsWith( "light_" ) || !seen.Add( (c.GameObject, o) ) || seen.Contains( (o, c.GameObject) ) ) continue; inside.Add( $"{c.GameObject.Name} {c.WorldPosition / U:0.0} in {o.Name} ({o.Parent?.Name})" ); }
}
System.IO.File.WriteAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/kit_work_doors.txt" ), rows.Distinct().Concat( inside ) );
return $"frames {frames}, kit pieces {pieces}, blocked {rows.Distinct().Count()}, overlaps {inside.Count}\n" + string.Join( "\n", rows.Distinct().Take( 40 ).Concat( inside.Take( 60 ) ) );
