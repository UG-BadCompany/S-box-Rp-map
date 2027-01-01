// Read only: brand pieces against everything the casino rebuilt (models and built meshes), by bounds and by traces.
var brand = scene.Children.First( g => g.Name == "Aether" ); var o = new List<string>(); var cas = scene.Children.Where( g => g.Name.Contains( "Casino" ) ).ToArray(); var models = cas.SelectMany( c => c.GetAllObjects( true ) ).Select( g => g.Components.Get<ModelRenderer>() ).Where( r => r?.Model is not null ).ToArray();
o.Add( "roots " + string.Join( ", ", cas.Select( c => $"{c.Name} {c.GetAllObjects( true ).Count()}" ) ) );
foreach ( var r in brand.GetAllObjects( true ).Select( g => g.Components.Get<ModelRenderer>() ).Where( r => r?.Model is not null ) )
{
	var b = r.Bounds; var p = r.WorldPosition / U; if ( p.x < -300 || p.x > -195 || p.y < -400 || p.y > -270 ) continue; var id = r.Model.Name.Split( '/' ).Last(); var hit = models.Where( m => { var a = m.Bounds; return a.Mins.x < b.Maxs.x && a.Maxs.x > b.Mins.x && a.Mins.y < b.Maxs.y && a.Maxs.y > b.Mins.y && a.Mins.z < b.Maxs.z && a.Maxs.z > b.Mins.z; } ).Select( m => m.Model.Name.Split( '/' ).Last() ).ToArray();
	var near = models.Select( m => (n: m.Model.Name.Split( '/' ).Last(), d: (m.Bounds.ClosestPoint( b.Center ) - b.ClosestPoint( m.Bounds.ClosestPoint( b.Center ) )).Length / U) ).Where( q => q.d < 1.2f ).OrderBy( q => q.d ).Take( 5 ).Select( q => $"{q.n} {q.d:0.00}" );
	var t = scene.Trace.Box( new BBox( new Vector3( -b.Size.x, -b.Size.y, -b.Size.z ) * .5f + 1.2f, new Vector3( b.Size.x, b.Size.y, b.Size.z ) * .5f - 1.2f ), b.Center, b.Center + Vector3.Up * .1f ).IgnoreGameObjectHierarchy( brand ).Run(); o.Add( $"{id} {p:0.00}: models through it [{string.Join( ", ", hit )}], solid inside {(t.Hit || t.StartedSolid ? t.GameObject?.Name + " / " + t.GameObject?.Parent?.Name : "none")}, near: {string.Join( ", ", near )}" );
}
return o;
