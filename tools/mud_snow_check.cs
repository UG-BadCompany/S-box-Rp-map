// Drives a car-sized box (2 x 4.6 m, wheels at +-0.85 and +-1.4 m, body from 0.35 m up) along the tracks of mud_snow.cs by rays: gaps, steps over 0.3 m, things in the way, grades, and what the wheels feel. Changes nothing.
// python sb.py cs lib.cs mud_snow_check.cs
using var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ); var outp = new List<object>();
foreach ( var r in doc.RootElement.EnumerateArray() )
{
	var id = r.GetProperty( "id" ).GetString(); if ( id != "t_summit" && id != "t_north" && !id.StartsWith( "t_mud_" ) ) continue; var p = r.GetProperty( "pts" ).EnumerateArray().Select( q => new Vector3( q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle() ) ).ToArray();
	var line = new List<Vector3>(); for ( int k = 0; k + 1 < p.Length; k++ ) for ( int q = 0; q < 4; q++ ) line.Add( Vector3.Lerp( p[k], p[k + 1], q / 4f ) );
	var feel = new Dictionary<string, int>(); int gaps = 0, steps = 0, walls = 0; float worst = 0, off = 0; var notes = new List<string>(); var mid = new float[line.Count]; float lastL = float.NaN, lastR = float.NaN;
	for ( int k = 0; k < line.Count; k++ )
	{
		cancellationToken.ThrowIfCancellationRequested(); var c = line[k]; var d = (line[Math.Min( k + 2, line.Count - 1 )] - line[Math.Max( 0, k - 2 )]).WithZ( 0 ).Normal; var side = new Vector3( -d.y, d.x, 0 );
		float Wheel( float o, float a ) { var q = c + side * o + d * a; var t = scene.Trace.Ray( (q + Vector3.Up * 1.6f) * U, (q - Vector3.Up * 3) * U ).WithoutTags( "player", "trigger", "water" ).Run(); if ( !t.Hit ) { q += new Vector3( .03f, .02f, 0 ); t = scene.Trace.Ray( (q + Vector3.Up * 1.6f) * U, (q - Vector3.Up * 3) * U ).WithoutTags( "player", "trigger", "water" ).Run(); }   // a ray exactly along a cell edge can slip through
			if ( !t.Hit || t.StartedSolid ) { gaps++; if ( notes.Count < 12 ) notes.Add( $"no ground {q.x:0.0},{q.y:0.0}" ); return float.NaN; } if ( a == 0 ) { var s = t.Surface?.ResourceName ?? "-"; feel[s] = feel.GetValueOrDefault( s ) + 1; } return t.EndPosition.z / U; }
		float l = Wheel( .85f, 0 ), w = Wheel( -.85f, 0 ), f = (Wheel( .85f, 1.4f ) + Wheel( -.85f, 1.4f )) / 2, b = (Wheel( .85f, -1.4f ) + Wheel( -.85f, -1.4f )) / 2; mid[k] = (l + w) / 2; off = MathF.Max( off, MathF.Abs( mid[k] - c.z ) );
		foreach ( var (now, last) in new[] { (l, lastL), (w, lastR) } ) if ( !float.IsNaN( now + last ) ) { float st = MathF.Abs( now - last ); worst = MathF.Max( worst, st ); if ( st > .3f ) { steps++; if ( notes.Count < 12 ) notes.Add( $"step {st:0.00} at {c.x:0.0},{c.y:0.0}" ); } } lastL = l; lastR = w;
		if ( k % 2 == 0 && !float.IsNaN( f + b ) )
		{
			var ang = Rotation.LookAt( new Vector3( d.x, d.y, (f - b) / 2.8f ) ); var mp = new Vector3( c.x, c.y, (f + b) / 2 + .55f + .65f ) * U; var hit = scene.Trace.Box( new Vector3( 4.6f, 2, 1.3f ) * U, mp, mp + d * .1f * U ).Rotated( ang ).WithoutTags( "player", "trigger", "water" ).Run();
			if ( hit.Hit || hit.StartedSolid ) { walls++; if ( notes.Count < 12 ) notes.Add( $"body meets {hit.GameObject?.Name} at {c.x:0.0},{c.y:0.0}" ); }
		}
	}
	float Grade( int n ) => Enumerable.Range( n, line.Count - n ).Max( k => MathF.Abs( mid[k] - mid[k - n] ) / (line[k] - line[k - n]).WithZ( 0 ).Length * 100 );
	int g = Enumerable.Range( 10, line.Count - 10 ).OrderByDescending( k => MathF.Abs( mid[k] - mid[k - 10] ) / (line[k] - line[k - 10]).WithZ( 0 ).Length ).First(); outp.Add( new { id, steepestAt = line[g], metres = line.Count / 2, gaps, steps, worstStep = worst, bodyHits = walls, offPlan = off, grade5m = Grade( 10 ), grade20m = Grade( 40 ), feel, notes } );
}
return new { outp, seconds = clock.Elapsed.TotalSeconds };
