// Tries one lift in a private scene (never shown, never saved) in real time with a real PlayerController. Run: python sb.py cs lib.cs lift_lib.cs lifts_bench.cs
var o = new List<string>(); var sc = new Scene(); sc.Name = "lift bench";
try
{
	GameObject lift, pl; PlayerController pc; Dictionary<string, Sandbox.Mapping.Button> b; GameObject cab; var heights3 = new[] { .2f, 4.8f, 9f };
	using ( sc.Push() )
	{
		var top = new GameObject( true, "Elevators" ); lift = BuildLift( top, "Bench", new Vector3( 0, 0, 0 ), 0, .2f, heights3, "G 1 2", "hospital", "steel", "steel", "steel", "steel", 2 ); foreach ( float z in heights3 ) { var g = new GameObject( true, "Floor" ); g.Tags.Add( "world" ); var c = g.Components.Create<BoxCollider>(); c.Scale = new Vector3( 5, 4, .2f ) * U; g.WorldPosition = new Vector3( 0, -2.2f, z - .1f ) * U; }
		pl = new GameObject( true, "Player" ); pl.WorldPosition = new Vector3( 0, -2, .25f ) * U; pc = pl.Components.Create<PlayerController>(); pc.UseInputControls = false; pc.UseLookControls = false; pc.UseCameraControls = false; pc.UseAnimatorControls = false;
		b = lift.Components.GetAll<Sandbox.Mapping.Button>( FindMode.EverythingInSelfAndDescendants ).ToDictionary( q => q.GameObject.Name ); cab = lift.Children.First( q => q.Name == "Cab" ); sc.GameTick( .02 );
	}
	GameObject Kid( string n ) => lift.Children.First( q => q.Name == n ); float Z( GameObject g ) => g.WorldPosition.z / U; var w = System.Diagnostics.Stopwatch.StartNew(); double prev = 0; float worst = 0; int air = 0, ticks = 0; double cost = 0, most = 0; bool riding = false;
	async Task For( float seconds, Func<bool> until = null, Vector3 walk = default )
	{
		double end = w.Elapsed.TotalSeconds + seconds; while ( w.Elapsed.TotalSeconds < end && !(until?.Invoke() ?? false) )
		{
			cancellationToken.ThrowIfCancellationRequested(); await System.Threading.Tasks.Task.Delay( 5 ); double t = w.Elapsed.TotalSeconds; pc.WishVelocity = walk; var m = System.Diagnostics.Stopwatch.StartNew(); using ( sc.Push() ) sc.GameTick( Math.Min( t - prev, .1 ) ); double ms = m.Elapsed.TotalMilliseconds; cost += ms; most = Math.Max( most, ms ); prev = t; ticks++;
			if ( riding ) { float gap = pl.WorldPosition.z - cab.WorldPosition.z; if ( MathF.Abs( gap ) > MathF.Abs( worst ) ) worst = gap; if ( !pc.IsOnGround ) air++; }
		}
	}
	string Now() => $"cab {Z( cab ):0.00}, player {pl.WorldPosition / U:0.00}, doors {string.Join( "/", Enumerable.Range( 0, 3 ).Select( i => $"{-.2825f - Kid( $"L{i}" ).LocalPosition.x / U:0.00}" ) )}, lit {string.Join( " ", b.Values.Where( q => q.IsOn ).Select( q => q.GameObject.Name ) )}";
	bool Running() => lift.Tags.Has( "lift_running" ); float Open( int i ) => -.2825f - Kid( $"L{i}" ).LocalPosition.x / U;
	await For( .6f ); o.Add( "start: " + Now() ); using ( sc.Push() ) b["Call0"].TurnOn(); await For( 4, () => Open( 0 ) > .53f ); o.Add( "called: " + Now() + $", lamp y {b["Call0"].MoveTarget.LocalPosition.y / U:0.000}" );
	await For( 3, () => pl.WorldPosition.y / U > 1.1f, new Vector3( 0, 90, 0 ) ); o.Add( "walked in: " + Now() );
	using ( sc.Push() ) { b["Go2"].TurnOn(); b["Go1"].TurnOn(); } await For( 12, () => Open( 0 ) < .001f && Z( cab ) > .3f ); riding = true; using ( sc.Push() ) b["Call0"].TurnOn(); await For( 14, () => Open( 1 ) > .53f ); o.Add( "first stop (1 and 2 and 0 asked for): " + Now() ); await For( 25, () => Open( 2 ) > .53f ); riding = false; o.Add( $"second stop: {Now()}; worst gap floor to feet {worst:0.00} in, steps off the floor {air}" );
	await For( 4, () => pl.WorldPosition.y / U < .07f, new Vector3( 0, -90, 0 ) ); await For( 6 ); o.Add( "standing in the doorway for 6 s: " + Now() ); await For( 2, () => pl.WorldPosition.y / U < -.9f, new Vector3( 0, -90, 0 ) ); await For( 30, () => !Running() ); o.Add( $"stepped out, lift went on to floor 0: {Now()}, running {Running()}" );
	double rest = 0; { cost = 0; ticks = 0; most = 0; await For( 2 ); rest = cost / ticks; } using ( sc.Push() ) b["Call1"].TurnOn(); await For( 1.2f ); cost = 0; ticks = 0; most = 0; await For( 2 ); o.Add( $"whole scene step: at rest {rest:0.000} ms, lift moving {cost / ticks:0.000} ms, longest {most:0.0} ms" ); await For( 20, () => !Running() );
	// a host who leaves half way: the run is cut, cab and doors stay where they are, the next press picks the lift up
	using ( sc.Push() ) b["Call2"].TurnOn(); await For( 6, () => Z( cab ) > 6 ); foreach ( var q in b.Values ) q.OnComponentFixedUpdate = null; foreach ( var q in b.Values ) q.StopAllDoo(); lift.Tags.Remove( "lift_running" ); await For( 1 ); o.Add( "cut off half way: " + Now() ); using ( sc.Push() ) b["Go0"].TurnOn(); await For( 40, () => !Running() ); o.Add( "after the next press: " + Now() + $", running {Running()}" );
	// under the cab: somebody stands in the shaft
	using ( sc.Push() ) b["Call2"].TurnOn(); await For( 30, () => !Running() ); pl.WorldPosition = new Vector3( 0, 1, .25f ) * U; using ( sc.Push() ) { var g = new GameObject( true, "Pit" ); g.Tags.Add( "world" ); g.WorldPosition = new Vector3( 0, 1, .1f ) * U; g.Components.Create<BoxCollider>().Scale = new Vector3( 3, 3, .2f ) * U; b["Call0"].TurnOn(); } await For( 14 ); o.Add( "somebody under the cab for 14 s: " + Now() ); pl.WorldPosition = new Vector3( 0, -2, .25f ) * U; await For( 30, () => !Running() ); o.Add( "after that one left: " + Now() + $", running {Running()}" );
}
catch ( Exception e ) { o.Add( "" + e ); }
finally { sc.Destroy(); }
return string.Join( "\n", o );
