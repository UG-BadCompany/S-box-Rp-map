// Read-only: what every seat of the Majestic sees through the stage opening (screen ignored, as if raised). Counts rays per thing hit, and lists seats that see the rear wall, the dock or the open air.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var top = s.Children.First( g => g.Name == "Downtown Hotel and Square" ); var count = new Dictionary<string, int>(); var bad = new Dictionary<string, (int n, Vector3 seat, Vector3 hit)>(); int seats = 0; var clock = System.Diagnostics.Stopwatch.StartNew();
var cin = s.GetAllObjects( true ).FirstOrDefault( g => g.Name == "Cinema" );
foreach ( var r in top.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelfAndDescendants ).Where( r => r.Model?.Name?.Contains( "seat_theatre" ) == true ) )
{
	var b = r.Bounds; foreach ( float t in new[] { .02f, .5f, .98f } )
	{
		if ( clock.Elapsed.TotalSeconds > 25 ) break; seats++; var e = new Vector3( MathX.Lerp( b.Mins.x, b.Maxs.x, t ) / U, b.Center.y / U, b.Mins.z / U + 1.15f );
		for ( int i = 0; i <= 26; i += 2 ) for ( int j = 0; j <= 14; j += 2 )
		{
			var p = new Vector3( -159.3f + i * .5f, -228.3f, 44.3f + j * .5f ); var d = (p - e).Normal; var q = s.Trace.Ray( p * U, (p + d * 40) * U ).UseRenderMeshes( true ); if ( cin is not null ) q = q.IgnoreGameObjectHierarchy( cin ); var h = q.Run();
			string k; var at = h.EndPosition / U; if ( !h.Hit ) k = "OPEN AIR"; else if ( h.Component is ModelRenderer m && h.Component is not MeshComponent ) k = m.Model?.ResourceName ?? "model"; else { k = h.Component is Terrain ? "OPEN AIR" : h.GameObject.Name; if ( at.y < -239.4f ) k = at.y < -240.5f ? "OPEN AIR" : "REAR WALL"; }
			count[k] = count.GetValueOrDefault( k ) + 1; if ( k is "OPEN AIR" or "REAR WALL" || k == "linen" ) { var o = bad.GetValueOrDefault( k ); bad[k] = (o.n + 1, e, at); }
		}
	}
}
return new { seats, cinema = cin is not null, count = count.OrderByDescending( q => q.Value ).Take( 14 ).Select( q => $"{q.Key} {q.Value}" ), bad = bad.Select( q => $"{q.Key}: {q.Value.n}, e.g. seat {q.Value.seat:0.0} hits {q.Value.hit:0.0}" ) };
