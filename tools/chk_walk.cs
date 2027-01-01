// Read-only. Player box walked along .build/chk_routes.json both ways, 18 inch steps; also headroom, slope and holes (rays from eye height).
var scene = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" );
var hf = new float[2048 * 2048]; Buffer.BlockCopy( System.IO.File.ReadAllBytes( dir + "height.f32" ), 0, hf, 0, hf.Length * 4 ); float G( float x, float y ) => hf[Math.Clamp( (int)((y + 1280) / 1.25f), 0, 2047 ) * 2048 + Math.Clamp( (int)((x + 1280) / 1.25f), 0, 2047 )];
var box = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) ); SceneTraceResult Hull( Vector3 a, Vector3 b ) => scene.Trace.Box( box, a, b ).WithoutTags( "trigger" ).Run(); string S( Vector3 v ) => $"{v.x / U:0.0},{v.y / U:0.0},{v.z / U:0.0}"; string What( SceneTraceResult t ) => $"{t.GameObject?.Root.Name}/{t.GameObject?.Name}";
var res = new List<string>();
List<string> Walk( Vector3[] p )
{
	var bad = new List<string>(); int i0 = 0;
	while ( i0 < p.Length - 1 && bad.Count < 6 )
	{
		var s = Hull( p[i0] + Vector3.Up * 10, p[i0] - Vector3.Up * 60 ); if ( s.StartedSolid ) { bad.Add( $"solid at {S( p[i0] )} {What( s )}" ); i0 += 3; continue; }
		var at = s.EndPosition; int next = p.Length;
		for ( int i = i0 + 1; i < p.Length && next == p.Length; i++ )
		{
			for ( int guard = 0; guard < 600; guard++ )
			{
				var to = (p[i] - at).WithZ( 0 ); if ( to.Length < 6f ) break; var step = to.Normal * MathF.Min( 4, to.Length ); var up = at + Vector3.Up * .25f; var fwd = Hull( up, up + step ); if ( fwd.Hit || fwd.StartedSolid ) { up = Hull( at, at + Vector3.Up * 18 ).EndPosition; fwd = Hull( up, up + step ); }
				if ( fwd.StartedSolid || fwd.Hit && (fwd.EndPosition - up).Length < step.Length * .5f ) { bad.Add( $"stopped at {S( at )} by {What( fwd )}" ); next = i + 3; break; }
				var dn = Hull( fwd.EndPosition, fwd.EndPosition - Vector3.Up * 80 ); if ( !dn.Hit ) { bad.Add( $"falls at {S( fwd.EndPosition )}" ); next = i + 3; break; }
				if ( fwd.EndPosition.z - dn.EndPosition.z > 30 && bad.Count < 6 ) bad.Add( $"drop {(fwd.EndPosition.z - dn.EndPosition.z) / U:0.0} m at {S( dn.EndPosition )}" );
				if ( dn.Normal.z < .69f && bad.Count < 6 ) bad.Add( $"steep {MathF.Acos( dn.Normal.z ) * 57.3f:0} deg at {S( dn.EndPosition )} {What( dn )}" ); at = dn.EndPosition;
			}
			if ( next == p.Length && MathF.Abs( at.z - p[i].z ) > .6f * U && bad.Count < 6 ) bad.Add( $"height {at.z / U:0.0} instead of {p[i].z / U:0.0} at {S( at )}" );
		}
		i0 = next;
	}
	return bad;
}
foreach ( var r in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir + "chk_routes.json" ) ).RootElement.EnumerateArray() )
{
	if ( clock.Elapsed.TotalSeconds > 27 ) { res.Add( "TIME" ); break; } cancellationToken.ThrowIfCancellationRequested(); var name = r.GetProperty( "name" ).GetString(); var own = r.GetProperty( "root" ).GetString();
	var pts = r.GetProperty( "pts" ).EnumerateArray().Select( q => new Vector3( q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle() ) * U ).ToArray(); var a = Walk( pts ); var b = Walk( pts.Reverse().ToArray() );
	res.Add( $"{name}: {(a.Count == 0 ? "ok" : string.Join( " ; ", a ))} | back {(b.Count == 0 ? "ok" : string.Join( " ; ", b ))}" );
	if ( own == "-" ) continue; float low = 99; Vector3 lowAt = default; var holes = new Dictionary<string, (int n, Vector3 from, Vector3 d)>(); int every = Math.Max( 1, pts.Length / 14 );
	for ( int i = 0; i < pts.Length; i += every )
	{
		var e = pts[i] + Vector3.Up * 60; var hr = scene.Trace.Ray( pts[i] + Vector3.Up * 12, pts[i] + Vector3.Up * 400 ).WithoutTags( "trigger" ).Run(); if ( hr.Hit && (hr.Distance + 12) / U < low ) { low = (hr.Distance + 12) / U; lowAt = pts[i]; }
		for ( int k = 0; k < 260; k++ )
		{
			float z = 1 - 2 * (k + .5f) / 260, q = MathF.Sqrt( 1 - z * z ), h = k * 2.399963f; var d = new Vector3( q * MathF.Cos( h ), q * MathF.Sin( h ), z ); var t = scene.Trace.Ray( e, e + d * 4000 ).WithoutTags( "trigger" ).Run();
			string kind = !t.Hit ? "nothing" : t.GameObject.Root.Name == own ? null : t.GameObject.Root.Name; if ( kind is null ) continue;
			var c = e + d * MathF.Min( t.Hit ? t.Distance : 4000, 400 ); bool under = c.z / U < G( c.x / U, c.y / U ) - 2; if ( !under ) continue;   // does it leave the skin inside the hill?
			var key = kind + " near " + S( new Vector3( MathF.Round( e.x / U / 5 ) * 5, MathF.Round( e.y / U / 5 ) * 5, e.z / U ) * U ); var o = holes.GetValueOrDefault( key ); holes[key] = (o.n + 1, e, d);
		}
	}
	res.Add( $"    lowest roof {low:0.00} at {S( lowAt )}" ); foreach ( var h in holes.OrderByDescending( h => h.Value.n ).Take( 6 ) ) res.Add( $"    HOLE {h.Value.n} rays {h.Key}, e.g. from {S( h.Value.from )} dir {h.Value.d.x:0.00},{h.Value.d.y:0.00},{h.Value.d.z:0.00}" );
}
return string.Join( "\n", res ) + $"\n{clock.Elapsed.TotalSeconds:0} s";
