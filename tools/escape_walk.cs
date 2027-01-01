// Proof for the fire escapes of dt_apartments.cs: a 32 x 32 x 72 inch player with an 18 inch step walks from the pavement, outside the railing, to the top and back down, without a jump.
// Also gives the smallest free height over the walking line (a 16 inch wide probe from 0.45 m above the feet). Read-only. Run: python sb.py cs lib.cs escape_walk.cs
var box = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) ); var probe = new BBox( new Vector3( -8, -8, 0 ), new Vector3( 8, 8, 2 ) ); var res = new List<string>();
SceneTraceResult Hull( Vector3 a, Vector3 b ) => scene.Trace.Box( box, a, b ).WithoutTags( "trigger" ).Run(); string What( SceneTraceResult t ) => $"{t.GameObject?.Parent?.Name}/{t.GameObject?.Name} @ {t.HitPosition / U:0.00}"; float low = 99; Vector3 lowAt = default;
string Walk( Vector3[] p )
{
	var s = Hull( p[0] + Vector3.Up * 6, p[0] - Vector3.Up * 40 ); if ( s.StartedSolid ) return "starts inside " + What( s ); var at = s.EndPosition;
	for ( int i = 1; i < p.Length; i++ )
	{
		for ( int guard = 0; guard < 4000; guard++ )
		{
			cancellationToken.ThrowIfCancellationRequested(); var to = (p[i] - at).WithZ( 0 ); if ( to.Length < 1.5f ) break; var step = to.Normal * MathF.Min( 3, to.Length ); var up = at + Vector3.Up * .25f; var fwd = Hull( up, up + step ); if ( fwd.Hit || fwd.StartedSolid ) { up = Hull( at + Vector3.Up * .1f, at + Vector3.Up * 18 ).EndPosition; fwd = Hull( up, up + step ); }
			if ( fwd.StartedSolid || fwd.Hit && (fwd.EndPosition - up).Length < step.Length * .5f ) return $"stopped before point {i} ({p[i] / U:0.00}) at {at / U:0.00} by {What( fwd )}"; at = Hull( fwd.EndPosition, fwd.EndPosition - Vector3.Up * 40 ).EndPosition;
			var h = scene.Trace.Box( probe, at + Vector3.Up * 18, at + Vector3.Up * 160 ).WithoutTags( "trigger" ).Run(); if ( h.Hit && !h.StartedSolid ) { float free = (h.EndPosition.z + 2 - at.z) / U; if ( free < low ) { low = free; lowAt = at / U; } }
		}
		if ( MathF.Abs( at.z - p[i].z ) > .15f * U ) return $"height at point {i}: {at.z / U:0.00}, expected {p[i].z / U:0.00}";
	}
	return null;
}
void Test( string name, Func<float, float, Vector3> W, float a0, float a1, int dir, float[] zs, (float a, float d, float z)[] start, (float d, float z)[] roof )
{	// W( a, d ): along the wall and out from it to world metres
	float len = a1 - a0; Vector3 P( float s, float d, float z ) => W( dir > 0 ? a0 + s : a1 - s, d ).WithZ( z ) * U; var p = start.Select( q => W( q.a, q.d ).WithZ( q.z ) * U ).ToList();
	for ( int k = 0; k < zs.Length; k++ ) { if ( k > 0 ) { p.Add( P( .56f, .6f, zs[k - 1] ) ); p.Add( P( .56f, 1.66f, zs[k - 1] ) ); } p.Add( P( len - .56f, 1.66f, zs[k] ) ); p.Add( P( len - .56f, .6f, zs[k] ) ); }
	if ( roof.Length > 0 ) p.Add( P( len / 2, .6f, zs[^1] ) ); foreach ( var (d, z) in roof ) p.Add( P( len / 2, d, z ) );
	low = 99; var there = Walk( p.ToArray() ); var back = there is null ? Walk( Enumerable.Reverse( p ).ToArray() ) : "not tried"; res.Add( $"{name}: up {there ?? "ok"} / down {back ?? "ok"}, {p[^1].z / U:0.00} m reached, least free height {low:0.00} m at {lowAt:0.0}" );
}
foreach ( var (nm, X, n) in new[] { ("12 Market", -493.5f, 4), ("14 Market", -482.5f, 4), ("26 Market", -371.5f, 5) } )
	Test( nm, ( a, d ) => new Vector3( X - a, -301.7f + d, 0 ), 3.2f, 8.9f, -1, Enumerable.Range( 1, n - 1 ).Select( k => 44.17f + 3.3f * k + .62f ).ToArray(), new[] { (9.4f, 3.4f, 43.15f), (9.4f, 1.66f, 43.33f) }, Array.Empty<(float, float)>() );
var zf = new[] { 0, 4.8f, 8.9f, 13f, 17.1f, 21.2f }.Select( q => q + 43.15f ).ToArray(); var g0 = scene.Trace.Ray( new Vector3( -478.2f, -304f, 45 ) * U, new Vector3( -478.2f, -304f, 42 ) * U ).Run().EndPosition.z / U;
Test( "Tannery Lofts", ( a, d ) => new Vector3( -477.5f - d, -299.5f - a, 0 ), 5.3f, 11.6f, 1, new[] { zf[1] + .7f, zf[2] + .7f, zf[3] + .7f, zf[4] + .7f, zf[5] + 1.17f }, new[] { (2.5f, 2.6f, g0), (5.4f, 1.66f, g0) }, new[] { (-.4f, zf[5] + 1.17f), (-2.6f, zf[5]) } );
float FL( int k ) => 43.2f + (k == 0 ? 0 : 4.55f + (k - 1) * 4.2f);
void Yard( string name, Func<float, float, Vector3> W, float a0, int n ) => Test( name, W, a0, a0 + 6.4f, 1, Enumerable.Range( 1, n - 1 ).Select( k => FL( k ) + .75f ).Append( FL( n ) + 1.22f ).ToArray(), new[] { (a0 - .6f, 3f, 43.15f), (a0 + .2f, 1.66f, 43.15f) }, new[] { (-.4f, FL( n ) + 1.22f), (-2.6f, FL( n )) } );
Yard( "Calloway House", ( a, d ) => new Vector3( -319.9f - d, .5f - a, 0 ), 28.5f, 5 ); Yard( "Union Store", ( a, d ) => new Vector3( -237.5f + d, -80.5f + a, 0 ), 29.3f, 3 ); Yard( "Freight House", ( a, d ) => new Vector3( -289.9f + d, -80.5f + a, 0 ), 12.6f, 4 );
Test( "214 Foundry", ( a, d ) => new Vector3( -302 - a, -156.5f + d, 0 ), 4.25f, 10.15f, 1, new[] { 48.1f, 51.45f, 54.8f, 58.72f }, new[] { (3.7f, 3f, 43.035f), (4.4f, 1.66f, 43.035f) }, new[] { (-.4f, 58.72f), (-2.6f, 57.6f) } );
// crowns: from the trunk of every street tree to the nearest edge of a fire escape on the street (slim crown at most 2.75 m, the others 3.6)
foreach ( var (nm, x0, x1, y0, y1) in new[] { ("12 Market", -502.4f, -496.7f, -301.7f, -299.5f), ("14 Market", -491.4f, -485.7f, -301.7f, -299.5f), ("26 Market", -380.4f, -374.7f, -301.7f, -299.5f), ("Calloway House", -322.1f, -319.9f, -34.4f, -28f), ("Union Store", -237.5f, -235.3f, -51.2f, -44.8f) } )
{
	var near = scene.GetAllObjects( true ).Where( g => g.Name.StartsWith( "oak_tree_street" ) ).Select( g => { var p = g.WorldPosition / U; return (g.Name, d: MathF.Sqrt( MathF.Pow( MathF.Max( 0, MathF.Max( x0 - p.x, p.x - x1 ) ), 2 ) + MathF.Pow( MathF.Max( 0, MathF.Max( y0 - p.y, p.y - y1 ) ), 2 ) )); } ).OrderBy( q => q.d ).First();
	res.Add( $"tree nearest to {nm}: {near.Name}, {near.d:0.00} m{(near.d < (near.Name.EndsWith( "slim" ) ? 2.75f : 3.6f) ? "  TOO CLOSE" : "")}" );
}
return res;
