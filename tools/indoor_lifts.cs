// Read-only: is every lift shaft closed on all sides on every floor, and what lies at its bottom? Rays from outside the cab at each landing height, ignoring the lift itself.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>(); var top = s.Children.First( g => g.Name == "Elevators" );
foreach ( var lift in top.Children.Where( q => q.Name.StartsWith( "Lift " ) ) )
{
	var f = lift.WorldTransform; GameObject Kid( string n ) => lift.Children.FirstOrDefault( q => q.Name == n ); int n = 0; while ( Kid( $"L{n}" ) is not null ) n++; var cab = lift.Children.FirstOrDefault( q => q.Name.StartsWith( "Cab" ) ); var cb = cab is null ? lift.GetBounds() : cab.GetBounds(); var c = cb.Center; var size = cb.Size / U; var bad = new List<string>(); float z0 = Kid( "L0" ).WorldPosition.z;
	SceneTraceResult Tr( Vector3 a, Vector3 b ) { var t = s.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( top ); var h = t.Run(); for ( int k = 0; k < 6 && h.Hit && h.Component is not MeshComponent && h.Component is not Terrain && h.GameObject is not null; k++ ) { t = t.IgnoreGameObjectHierarchy( h.GameObject ); h = t.Run(); } return h; }
	for ( int i = 0; i < n; i++ )
	{
		float z = Kid( $"L{i}" ).WorldPosition.z + 1.2f * U; var per = new List<string>();
		foreach ( var (nm, d) in new[] { ("E", new Vector3( 1, 0, 0 )), ("N", new Vector3( 0, 1, 0 )), ("W", new Vector3( -1, 0, 0 )), ("S", new Vector3( 0, -1, 0 )) } )
		{
			float half = MathF.Abs( d.x ) > 0 ? cb.Size.x / 2 : cb.Size.y / 2; var side = new Vector3( -d.y, d.x, 0 ); int open = 0; float far = 0; foreach ( float u in new[] { -.8f, -.4f, 0, .4f, .8f } ) { float w = MathF.Abs( d.x ) > 0 ? cb.Size.y / 2 : cb.Size.x / 2; var h = Tr( c.WithZ( z ) + side * w * u, c.WithZ( z ) + side * w * u + d * (half + 6 * U) ); float g = h.Hit ? (h.Distance - half) / U : 9; if ( g > .6f ) { var a = c.WithZ( z ) + side * w * u + d * (half + MathF.Min( g, 1.6f ) * U - 1); var back = Tr( a, c.WithZ( z ) + side * w * u + d * (half + .03f * U) ); if ( !back.Hit ) { open++; far = MathF.Max( far, g ); } } } if ( open > 0 ) per.Add( $"{nm} {open}/5 open to {far:0.0}" );
		}
		if ( per.Count > 0 ) bad.Add( $"L{i}: {string.Join( ", ", per )}" );
	}
	var under = new List<string>(); foreach ( var (u, v) in new[] { (-1f, -1f), (1, -1), (1, 1), (-1, 1), (0, 0) } ) { var p = c.WithZ( z0 + .5f * U ) + new Vector3( u * (cb.Size.x / 2 + 4), v * (cb.Size.y / 2 + 4), 0 ); var h = Tr( p, p - Vector3.Up * 4 * U ); under.Add( h.Hit ? $"{(h.EndPosition.z - z0) / U:0.00} {(h.Component is Terrain ? "GRASS" : h.GameObject.Root.Name.Replace( "Downtown ", "" ) + "/" + h.GameObject.Name)}" : "none" ); }
	rows.Add( $"{lift.Name} {n} floors at {c / U:0.0} z0 {z0 / U:0.00} cab {cab?.Name} {size:0.00} | bottom: {string.Join( "; ", under )} | {(bad.Count == 0 ? "closed" : string.Join( " / ", bad ))}" );
}
return rows;
