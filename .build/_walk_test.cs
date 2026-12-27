#line 1 "walk_test.cs"
// Real PlayerController walked along routes in play mode on the host. Reads .build/walk.txt (written by walk_routes.py), lines: name|x,y,z;x,y,z;...
// Metres; z "g" = ground. Walkers are temporary and nothing is saved.
if ( !Game.IsPlaying ) throw new Exception( "play mode only" );
var s = Game.ActiveScene; const float U = 39.37008f; var rows = new List<string>();
var wish = typeof( PlayerController ).GetProperty( "WishVelocity" ) ?? throw new Exception( "no WishVelocity: " + string.Join( ",", typeof( PlayerController ).GetProperties().Select( p => p.Name ) ) );
async System.Threading.Tasks.Task Walk( string line )
{
	var part = line.Split( '|' );
	var pts = part[1].Split( ';' ).Select( q =>
	{
		var v = q.Split( ',' ); float x = float.Parse( v[0] ), y = float.Parse( v[1] );
		float z = v[2] == "g" ? s.Trace.Ray( new Vector3( x, y, 300 ) * U, new Vector3( x, y, -30 ) * U ).Run().EndPosition.z / U : float.Parse( v[2] );
		return new Vector3( x, y, z ) * U;
	} ).ToArray();
	var go = new GameObject( true, "Test Walker" ); go.NetworkMode = NetworkMode.Never; go.WorldPosition = pts[0] + Vector3.Up * 6; go.Tags.Add( "player" );
	var pc = go.Components.Create<PlayerController>(); pc.UseInputControls = false; pc.UseLookControls = false; pc.UseCameraControls = false;
	foreach ( var mode in new[] { "MoveModeSwim", "MoveModeLadder" } ) { var d = TypeLibrary.GetType( mode ); if ( d is not null && !go.Components.GetAll().Any( c => c.GetType().Name == mode ) ) go.Components.Create( d ); }
	bool swam = false; string result = "reached the end"; float walked = 0; var clock = System.Diagnostics.Stopwatch.StartNew();
	await System.Threading.Tasks.Task.Delay( 700 );
	for ( int k = 1; k < pts.Length; k++ )
	{
		var last = go.WorldPosition; double movedAt = clock.Elapsed.TotalSeconds;
		while ( true )
		{
			cancellationToken.ThrowIfCancellationRequested();
			var to = (pts[k] - go.WorldPosition).WithZ( 0 ); if ( to.Length < 26 ) break;
			wish.SetValue( pc, to.Normal * 190 ); await System.Threading.Tasks.Task.Delay( 30 ); swam |= pc.IsSwimming;
			float step = (go.WorldPosition - last).Length; if ( step > 20 ) { walked += step; last = go.WorldPosition; movedAt = clock.Elapsed.TotalSeconds; }
			bool late = clock.Elapsed.TotalSeconds > 60;
			if ( late || clock.Elapsed.TotalSeconds - movedAt > 2.5 )
			{
				var p = go.WorldPosition / U; var blocker = s.Trace.Ray( go.WorldPosition + Vector3.Up * 20, go.WorldPosition + Vector3.Up * 20 + to.Normal * 60 ).Radius( 10 ).IgnoreGameObjectHierarchy( go ).Run(); result = $"{(late ? "out of time" : "STUCK")} at {p.x:0.0},{p.y:0.0},{p.z:0.0} before point {k} of {pts.Length - 1}, facing {(blocker.Hit ? blocker.GameObject.Name + " in " + blocker.GameObject.Parent?.Name : "nothing")} slope {blocker.Normal.z:0.00}, target z {pts[k].z / U:0.0}"; k = pts.Length; break;
			}
		}
	}
	var end = go.WorldPosition / U; go.Destroy();
	rows.Add( $"{part[0]}: {result}, {walked / U:0} m in {clock.Elapsed.TotalSeconds:0} s, end z {end.z:0.0}{(swam ? ", swam" : "")}" );
}
var lines = System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/walk.txt" ) ).Where( l => l.Contains( '|' ) ).ToArray();
await System.Threading.Tasks.Task.WhenAll( lines.Select( Walk ) );
return rows.OrderBy( r => r ).ToArray();
