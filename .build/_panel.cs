#line 1 "panel.cs"
// Walking test for Birch Road: moves a 32 x 32 x 72 inch hull along the lines in .build/birch_panel.json with an 18 inch step,
// and a 1.9 x 4.4 x 1.5 m box along the lines whose name starts with DRIVE. Read only.
var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( @"C:\Users\thoma\AppData\Local\Temp\claude\s\778582760003\scratchpad\panel.json" ) ).RootElement; const float U = 39.37008f; var scene = Editor.SceneEditorSession.Active.Scene; var bad = new List<string>(); var loose = scene.GetAllObjects( true ).FirstOrDefault( g => g.Name == "(none)" ); int ok = 0; var pn = scene.GetAllObjects( true ).First( g => g.Name == "Panel" && g.Parent?.Name == "Pub" ); pn.WorldRotation = Rotation.FromYaw( pn.Components.Get<Sandbox.Mapping.Door>().TargetAngle ); await System.Threading.Tasks.Task.Delay( 400 ); float walked = 0;
// every line is walked out and back; the secret door is ignored because it stands closed
foreach ( var (r, back) in doc.EnumerateArray().SelectMany( q => new[] { (q, false), (q, true) } ) )
{
	cancellationToken.ThrowIfCancellationRequested(); string name = r.GetProperty( "name" ).GetString(); var pts = r.GetProperty( "pts" ).EnumerateArray().Select( q => new Vector3( q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle() ) * U ).ToArray(); string fail = null; if ( back ) { Array.Reverse( pts ); name += " (back)"; }
	SceneTraceResult Hull( Vector3 a, Vector3 b, BBox box ) { var t = scene.Trace.Box( box, a, b ).WithoutTags( "trigger" ); if ( loose.IsValid() ) t = t.IgnoreGameObjectHierarchy( loose ); return t.Run(); } string What( SceneTraceResult t ) => $"{t.GameObject?.Name} @ {t.HitPosition / U}";
	if ( name.StartsWith( "DRIVE" ) )
	{
		for ( int i = 0; i + 1 < pts.Length && fail is null; i++ )
		{
			var d = (pts[i + 1] - pts[i]).WithZ( 0 ).Normal; bool alongX = MathF.Abs( d.x ) > MathF.Abs( d.y ); float w = .95f * U, l = 2.2f * U; var e = alongX ? new Vector3( l, w, 0 ) : new Vector3( w, l, 0 ); var box = new BBox( -e, e.WithZ( 1.5f * U ) ); int n = (int)((pts[i + 1] - pts[i]).Length / 4) + 1; var up = Vector3.Up * .22f * U;
			var t = Hull( pts[i] + up, pts[i + 1] + up, box ); if ( t.StartedSolid || t.Hit ) fail = (t.StartedSolid ? "starts inside " : "blocked by ") + What( t );
		}
	}
	else
	{
		var box = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) ); var at = pts[0]; if ( at.z < 0 ) at = scene.Trace.Ray( at.WithZ( 40 * U ), at.WithZ( 0 ) ).Run().EndPosition + Vector3.Up * 6; var s = Hull( at + Vector3.Up * 4, at - Vector3.Up * 30, box ); if ( s.StartedSolid ) fail = "starts inside " + What( s ); at = s.EndPosition;
		for ( int i = 1; i < pts.Length && fail is null; i++ )
		{
			for ( int guard = 0; guard < 4000; guard++ )
			{
				var to = (pts[i] - at).WithZ( 0 ); if ( to.Length < 1f ) break; var step = to.Normal * MathF.Min( 3, to.Length );
				var up = at + Vector3.Up * .25f; var fwd = Hull( up, up + step, box ); if ( fwd.Hit || fwd.StartedSolid ) { up = Hull( at, at + Vector3.Up * 18, box ).EndPosition; fwd = Hull( up, up + step, box ); }
				if ( fwd.StartedSolid || fwd.Hit && (fwd.EndPosition - up).Length < step.Length * .5f ) { fail = $"stopped before point {i} at {at / U} by " + What( fwd ); break; }
				at = Hull( fwd.EndPosition, fwd.EndPosition - Vector3.Up * 40, box ).EndPosition; walked += step.Length / U;
			}
			if ( fail is null && pts[i].z > 0 && MathF.Abs( at.z - pts[i].z ) > .12f * U ) fail = $"height at point {i}: {at.z / U:0.00}, expected {pts[i].z / U:0.00}";
		}
	}
	if ( fail is null ) ok++; else bad.Add( name + ": " + fail );
}
return new { ok, total = doc.GetArrayLength() * 2, walkedMetres = walked, bad };
