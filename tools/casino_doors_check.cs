// Swings every door under "Casino" to its other position with rays along the leaf and reports what it would hit. Read-only.
var sc = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var top = sc.Children.First( g => g.Name == "Casino" ); var rows = new List<string>(); int n = 0;
foreach ( var d in top.Components.GetAll<Sandbox.Mapping.Door>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
{
	var g = d.GameObject; var r = g.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).FirstOrDefault(); if ( r?.Model is null ) continue; n++; var b = r.Model.Bounds; bool ax = b.Size.x > b.Size.y; float lo = ax ? b.Mins.x : b.Mins.y, hi = ax ? b.Maxs.x : b.Maxs.y, end = MathF.Abs( lo ) > MathF.Abs( hi ) ? lo : hi; var hits = new HashSet<string>();
	foreach ( float part in new[] { 0f, .5f, 1f } ) { var q = g.WorldRotation * Rotation.FromYaw( d.TargetAngle * part ); foreach ( float z in new[] { 8f, 30, 50, 80 } ) { Vector3 L( float t ) => g.WorldPosition + q * ((ax ? new Vector3( t, 0, z ) : new Vector3( 0, t, z )) * g.WorldScale); var h = sc.Trace.Ray( L( MathF.Sign( end ) * 9 ), L( end - MathF.Sign( end ) * 1.5f ) ).IgnoreGameObjectHierarchy( g ).Run(); if ( h.Hit && !(h.GameObject?.Name ?? "").Contains( "door", StringComparison.OrdinalIgnoreCase ) ) hits.Add( $"{h.GameObject?.Name} at {part * 100:0} %" ); } }
	if ( hits.Count > 0 ) rows.Add( $"{g.Name} {(g.WorldPosition / U)} target {d.TargetAngle:0}: {string.Join( ", ", hits )}" );
}
return new { doors = n, blocked = rows };
