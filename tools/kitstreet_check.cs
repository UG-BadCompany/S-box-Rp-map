var U2 = 39.37008f; var s = Editor.SceneEditorSession.Active.Scene; var roots = new[] { "Downtown Streets", "Harlan Village", "Harlan Flats" }; var mine = s.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && r.Model.Name.Contains( "ironvale_kit" ) && !r.Model.Name.Contains( "light_" ) ).ToArray();
var doors = s.GetAllComponents<Sandbox.Mapping.Door>().ToArray(); var rows = new List<string>(); var names = mine.GroupBy( r => r.GameObject.Root.Name ).Select( g => $"{g.Key}: {g.Count()} kit objects, {g.Select( r => r.Model.Name ).Distinct().Count()} shapes" ).ToArray();
foreach ( var r in mine.Where( r => r.GameObject.Root.Name.Contains( "Downtown" ) || r.GameObject.Root.Name.Contains( "Harlan" ) ) )
{
	if ( (r.Model.Physics?.Parts.Count ?? 0) == 0 ) continue; var b = r.Bounds; foreach ( var d in doors ) { var p = d.WorldPosition; if ( MathF.Abs( p.z - b.Mins.z ) > 60 ) continue; float dx = MathF.Max( 0, MathF.Max( b.Mins.x - p.x, p.x - b.Maxs.x ) ), dy = MathF.Max( 0, MathF.Max( b.Mins.y - p.y, p.y - b.Maxs.y ) ), q = MathF.Sqrt( dx * dx + dy * dy ) / U2; if ( q < .55f ) rows.Add( $"{r.GameObject.Root.Name}/{r.GameObject.Name} {r.WorldPosition / U2} near {d.GameObject.Name} {q:0.00}" ); }
}
// pieces that float or sink: ray down from the foot of each standing piece
var off = new List<string>(); foreach ( var r in mine.Where( r => (r.GameObject.Root.Name.Contains( "Downtown Streets" ) || r.GameObject.Root.Name.Contains( "Harlan" )) && (r.Model.Physics?.Parts.Count ?? 0) > 0 ) )
{ var n = r.GameObject.Name; if ( n.StartsWith( "signal_" ) || n.StartsWith( "sign_mast" ) || n.StartsWith( "bell" ) || n.StartsWith( "hay_" ) || n.StartsWith( "mailbox_wall" ) || n.StartsWith( "hose" ) || n.StartsWith( "gate" ) || n.StartsWith( "tree_" ) ) continue; var b = r.Bounds; var c = r.WorldPosition; var h = s.Trace.Ray( c + Vector3.Up * 20, c - Vector3.Up * 80 ).IgnoreGameObjectHierarchy( r.GameObject ).Run(); float gap = h.Hit ? (c.z - h.HitPosition.z) / U2 : 9; if ( MathF.Abs( gap ) > .06f ) off.Add( $"{n} {c / U2} gap {gap:0.00} on {h.GameObject?.Name}" ); }
return new { names, nearDoors = rows.Take( 40 ), offGround = off.Take( 60 ), offCount = off.Count };

