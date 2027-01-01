// Proof for the hidden places: every leaf is moved to its open place, a 32 x 32 x 72 inch player walks each route there and back with an 18 inch step, and must be stopped while it is shut.
// Routes: .build/sec_routes.json  { name, leaves, root (optional), pts } in metres. Leaves are put back exactly. Run: python sb.py cs lib.cs sec_walk.cs
var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/sec_routes.json" ) ) ).RootElement; var res = new List<string>();
var box = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) ); SceneTraceResult Hull( Vector3 a, Vector3 b ) => scene.Trace.Box( box, a, b ).WithoutTags( "trigger" ).Run(); string What( SceneTraceResult t ) => $"{t.GameObject?.Root.Name}/{t.GameObject?.Name} @ {t.HitPosition / U}";
string Walk( Vector3[] p )
{
	var s = Hull( p[0] + Vector3.Up * 4, p[0] - Vector3.Up * 30 ); if ( s.StartedSolid ) return "starts inside " + What( s ); var at = s.EndPosition;
	for ( int i = 1; i < p.Length; i++ )
	{
		for ( int guard = 0; guard < 4000; guard++ )
		{
			var to = (p[i] - at).WithZ( 0 ); if ( to.Length < 1.5f ) break; var step = to.Normal * MathF.Min( 3, to.Length ); var up = at + Vector3.Up * .25f; var fwd = Hull( up, up + step ); if ( fwd.Hit || fwd.StartedSolid ) { up = Hull( at, at + Vector3.Up * 18 ).EndPosition; fwd = Hull( up, up + step ); }
			if ( fwd.StartedSolid || fwd.Hit && (fwd.EndPosition - up).Length < step.Length * .5f ) return $"stopped before point {i} at {at / U} by {What( fwd )}"; at = Hull( fwd.EndPosition, fwd.EndPosition - Vector3.Up * 40 ).EndPosition;
		}
		if ( MathF.Abs( at.z - p[i].z ) > .15f * U ) return $"height at point {i}: {at.z / U:0.00}, expected {p[i].z / U:0.00}";
	}
	return null;
}
foreach ( var r in doc.EnumerateArray() )
{
	cancellationToken.ThrowIfCancellationRequested(); var pts = r.GetProperty( "pts" ).EnumerateArray().Select( q => new Vector3( q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle() ) * U ).ToArray(); var name = r.GetProperty( "name" ).GetString();
	var rootH = scene.Children.First( g => g.Name == (r.TryGetProperty( "root", out var rn ) ? rn.GetString() : "Hidden Rooms") ); var shut = Walk( pts ); var back = new List<(GameObject g, Vector3 p, Rotation q)>();
	foreach ( var l in r.GetProperty( "leaves" ).EnumerateArray() )
	{
		var g = rootH.GetAllObjects( true ).FirstOrDefault( o => o.Name == l.GetString() && o.Components.Get<Sandbox.Mapping.Door>() is not null ); if ( g is null ) { res.Add( name + ": no leaf " + l.GetString() ); continue; } var d = g.Components.Get<Sandbox.Mapping.Door>(); back.Add( (g, g.WorldPosition, g.WorldRotation) );
		if ( d.Mode == Sandbox.Mapping.Door.DoorMode.Sliding ) g.WorldPosition += g.WorldRotation * d.SlideOffset; else { var ax = d.Pivot.IsValid() ? d.Pivot.WorldRotation.Up : Vector3.Up; var o = d.Pivot.IsValid() ? d.Pivot.WorldPosition : g.WorldPosition; var q = Rotation.FromAxis( ax, d.TargetAngle ); g.WorldPosition = o + q * (g.WorldPosition - o); g.WorldRotation = q * g.WorldRotation; }
	}
	string there, home; try { there = Walk( pts ); home = Walk( pts.Reverse().ToArray() ); } finally { foreach ( var (g, p, q) in back ) { g.WorldPosition = p; g.WorldRotation = q; } }
	bool door = r.GetProperty( "leaves" ).GetArrayLength() > 0; res.Add( $"{name}: open {(there ?? "ok")} / back {(home ?? "ok")} / shut {(!door ? "not tested, the route lists no leaf" : shut is null ? "NOT STOPPED" : "stopped" + (shut.Contains( "Hidden Rooms" ) ? "" : " by " + shut))}" );
}
return res;
