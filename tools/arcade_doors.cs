// Turns every door of the arcade through its whole swing (in thought, nothing moves) and looks with rays along the leaf for anything in the way. Read-only.
var sc = Editor.SceneEditorSession.Active.Scene; var a = sc.Children.First( g => g.Name == "Harbour Town" ).Children.First( g => g.Name == "Arcade" ); var rows = new List<string>();
foreach ( var d in a.Components.GetAll<Sandbox.Mapping.Door>( FindMode.EnabledInSelfAndDescendants ) )
{
	var g = d.GameObject; var b = g.Components.Get<ModelRenderer>().Model.Bounds; bool ax = b.Size.x > b.Size.y; float lo = ax ? b.Mins.x : b.Mins.y, hi = ax ? b.Maxs.x : b.Maxs.y, free = MathF.Abs( lo ) > MathF.Abs( hi ) ? lo : hi, side = ax ? b.Center.y : b.Center.x; var hit = new HashSet<string>();
	for ( int i = 0; i <= 20; i++ ) { var q = g.WorldRotation * Rotation.FromYaw( d.TargetAngle * i / 20 ); Vector3 L( float t, float z ) => g.WorldPosition + q * ((ax ? new Vector3( t, side, z ) : new Vector3( side, t, z )) * g.WorldScale); foreach ( float z in new[] { 6f, 25, 45, 65, 80 } ) { var r = sc.Trace.Ray( L( MathF.Sign( free ) * 10, b.Mins.z + z ), L( free * .975f, b.Mins.z + z ) ).IgnoreGameObjectHierarchy( g ).Run(); if ( r.Hit ) hit.Add( $"{r.GameObject?.Name} at {i * 5} %" ); } }
	rows.Add( $"{g.Name} {(g.WorldPosition / 39.37f)} swing {d.TargetAngle:0}: {(hit.Count == 0 ? "free" : string.Join( ", ", hit.Take( 4 ) ))}" );
}
return rows;
