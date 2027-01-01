// Does every lift fit its shaft, and can a player walk up to every door? Changes nothing. Run: python sb.py cs lib.cs lifts_fit.cs
var o = new List<string>(); var top = scene.Children.First( g => g.Name == "Elevators" ); int faults = 0;
foreach ( var lift in top.Children.Where( q => q.Name.StartsWith( "Lift " ) ) )
{
	var f = lift.WorldTransform; GameObject Kid( string n ) => lift.Children.FirstOrDefault( q => q.Name == n ); int n = 0; while ( Kid( $"L{n}" ) is not null ) n++; bool goods = Kid( "CabL" ) is null; var bad = new List<string>(); bool square = MathF.Abs( f.Rotation.Forward.y ) > .5f;
	float Lev( int i ) => f.PointToLocal( Kid( $"L{i}" ).WorldPosition ).z / U; Vector3 W( float x, float y, float z ) => f.PointToWorld( new Vector3( x, y, z ) * U ); Vector3 S( float x, float y, float z ) => (square ? new Vector3( y, x, z ) : new Vector3( x, y, z )) * U;
	SceneTraceResult T( Vector3 size, Vector3 a, Vector3 b ) => scene.Trace.Box( size, a, b ).IgnoreGameObjectHierarchy( top ).Run(); string Hit( SceneTraceResult r ) => $"{r.GameObject?.Root.Name}/{r.GameObject?.Parent?.Name}/{r.GameObject?.Name} at {r.HitPosition / U:0.00}{(r.StartedSolid ? " (from the start)" : "")}";
	float w = goods ? 3.30f : 1.96f, y0 = goods ? .20f : .10f, y1 = goods ? 3.25f : 1.97f, h = goods ? 2.72f : 2.45f; var shaft = T( S( w, y1 - y0, h - .13f ), W( 0, (y0 + y1) / 2, h / 2 ), W( 0, (y0 + y1) / 2, Lev( n - 1 ) + h / 2 ) ); if ( shaft.Hit ) bad.Add( "shaft: " + Hit( shaft ) );
	for ( int i = 0; i < n; i++ )
	{
		float z = Lev( i ); if ( !goods ) foreach ( int s in new[] { -1, 1 } ) { var r = T( S( .5f, .03f, 2f ), W( s * .30f, .045f, z + 1.1f ), W( s * .84f, .045f, z + 1.1f ) ); if ( r.Hit ) bad.Add( $"floor {i} door {(s < 0 ? "left" : "right")}: " + Hit( r ) ); }
		else { var r = T( S( 3.0f, .09f, .1f ), W( 0, .09f, z + .1f ), W( 0, .09f, z + 3.75f ) ); if ( r.Hit ) bad.Add( $"floor {i} gate: " + Hit( r ) ); }
		var walk = T( S( goods ? 1.6f : .8f, .3f, 1.8f ), W( 0, -1.6f, z + .98f ), W( 0, .4f, z + .98f ) ); if ( walk.Hit ) bad.Add( $"floor {i} way in: " + Hit( walk ) );
		foreach ( float y in new[] { -.35f, -.8f, -1.3f } ) { var d = scene.Trace.Ray( W( 0, y, z + .5f ), W( 0, y, z - 1 ) ).IgnoreGameObjectHierarchy( top ).Run(); float gap = d.Hit ? f.PointToLocal( d.HitPosition ).z / U - z : -9; if ( MathF.Abs( gap ) > .02f ) bad.Add( $"floor {i}, {y:0.00} m before the door: ground {gap:+0.000;-0.000} m" ); }
	}
	faults += bad.Count; o.Add( $"{lift.Name}: {n} floors, {(bad.Count == 0 ? "fits" : bad.Count + " faults")}" ); o.AddRange( bad.Select( b => "   " + b ) );
}
foreach ( var lift in top.Children.Where( q => q.Name.StartsWith( "Closed" ) ) ) { var f = lift.WorldTransform; int n = 0, bad = 0; foreach ( var g in lift.Children.Where( q => q.Name.StartsWith( "L" ) ) ) { n++; float z = f.PointToLocal( g.WorldPosition ).z / U + 1.1f; foreach ( float x in new[] { -.4f, 0, .4f } ) { var h = scene.Trace.Ray( f.PointToWorld( new Vector3( x, -1.2f, z ) * U ), f.PointToWorld( new Vector3( x, .3f, z ) * U ) ).Run(); if ( !h.Hit || !(h.GameObject.Parent == lift) ) { bad++; o.Add( $"   {lift.Name} at {f.PointToWorld( new Vector3( x, 0, z ) * U ) / U:0.0}: covered by {h.GameObject?.Name}" ); } } } faults += bad; o.Add( $"{lift.Name}: {n} doors, {(bad == 0 ? "all visible" : bad + " rays covered")}" ); }
o.Insert( 0, $"{top.Children.Count} lifts, {faults} faults" ); return string.Join( "\n", o );
