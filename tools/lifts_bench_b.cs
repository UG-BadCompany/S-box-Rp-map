// Second bench: a goods lift turned by 90 degrees and a five-floor passenger lift turned by 180, both written to scene JSON and read back first (what a save, the bake and a joining player do).
// Then: presses from two people at once, a loose box in the doorway, buttons that nobody may switch off. Run: python sb.py cs lib.cs lift_lib.cs lifts_bench_b.cs
var o = new List<string>();
foreach ( bool goods in new[] { true, false } )
{
	var sc = new Scene(); sc.Name = "lift bench"; var sd = new Scene(); sd.Name = "lift bench copy";
	try
	{
		float yaw = goods ? 90 : 180; var levels = goods ? new[] { .2f, 4.75f, 8.95f, 13.15f } : new[] { .2f, 4.8f, 7.95f, 11.1f, 14.25f, 17.4f, 20.55f }; System.Text.Json.Nodes.JsonObject json; string first; var at = new Vector3( 30, 20, 0 );
		using ( sc.Push() ) { var g = BuildLift( new GameObject( true, "Elevators" ), "Bench", at, yaw, .2f, levels, string.Join( " ", Enumerable.Range( 1, levels.Length ) ), goods ? "goods_four" : "market", goods ? "green" : "office", goods ? "butter" : "steel", "steel", "steel", goods ? 1.2f : 2.2f, goods, goods ? 1.8f : .86f ); first = g.Components.Get<Sandbox.Mapping.Button>( FindMode.EverythingInSelfAndDescendants ).OnTurnedOn.Source; json = g.Serialize(); }
		GameObject lift, box = null; Dictionary<string, Sandbox.Mapping.Button> b; GameObject cab, pl; PlayerController pc; Vector3 W( float x, float y, float z ) => (at + Rotation.FromYaw( yaw ) * new Vector3( x, y, 0 )) * U + Vector3.Up * z * U;
		using ( sd.Push() )
		{
			lift = new GameObject( true, "x" ); lift.Deserialize( json ); foreach ( float z in levels ) { var g = new GameObject( true, "Floor" ); g.Tags.Add( "world" ); g.WorldRotation = Rotation.FromYaw( yaw ); g.Components.Create<BoxCollider>().Scale = new Vector3( 5, 4, .2f ) * U; g.WorldPosition = W( 0, -2.2f, z - .1f ); }
			b = lift.Components.GetAll<Sandbox.Mapping.Button>( FindMode.EverythingInSelfAndDescendants ).ToDictionary( q => q.GameObject.Name ); cab = lift.Children.First( q => q.Name == "Cab" ); var target = b["Go1"].OnTurnedOn.Inputs[0]; o.Add( $"=== {(goods ? "goods" : "passenger")} yaw {yaw}, {levels.Length} floors, from JSON ({json.ToJsonString().Length / 1024} KB): {b.Count} buttons, script {(b["Go1"].OnTurnedOn.Source == first ? "same" : "CHANGED")}, legacy {b["Go1"].OnTurnedOn.UsesLegacyEvent}, input {target.Name} -> {target.Target.Value}, lamp target {b["Go1"].MoveTarget}" );
			pl = new GameObject( true, "Player" ); pl.WorldPosition = W( 0, 1.2f, .25f ); pc = pl.Components.Create<PlayerController>(); pc.UseInputControls = false; pc.UseLookControls = false; pc.UseCameraControls = false; pc.UseAnimatorControls = false; sd.GameTick( .02 );
		}
		var w = System.Diagnostics.Stopwatch.StartNew(); double prev = 0; float worst = 0; int air = 0; bool riding = false; float Z() => cab.WorldPosition.z / U; bool Running() => lift.Tags.Has( "lift_running" );
		async Task For( float s, Func<bool> until = null ) { double end = w.Elapsed.TotalSeconds + s; while ( w.Elapsed.TotalSeconds < end && !(until?.Invoke() ?? false) ) { cancellationToken.ThrowIfCancellationRequested(); await System.Threading.Tasks.Task.Delay( 5 ); double t = w.Elapsed.TotalSeconds; using ( sd.Push() ) sd.GameTick( Math.Min( t - prev, .1 ) ); prev = t; if ( riding ) { float gap = pl.WorldPosition.z - cab.WorldPosition.z; if ( MathF.Abs( gap ) > MathF.Abs( worst ) ) worst = gap; if ( !pc.IsOnGround ) air++; } } }
		string L( int i ) { var g = lift.Children.First( q => q.Name == $"L{i}" ); var p = lift.WorldTransform.PointToLocal( g.WorldPosition ) / U; return goods ? $"{p.z + levels[0] - levels[i]:0.00}" : $"{-.2825f - p.x:0.00}"; } string Now() => $"cab {Z():0.00}, leaves {string.Join( "/", Enumerable.Range( 0, levels.Length ).Select( L ) )}, lit {string.Join( " ", b.Values.Where( q => q.IsOn ).Select( q => q.GameObject.Name ) )}, running {Running()}";
		await For( .5f ); riding = true; int last = levels.Length - 1; using ( sd.Push() ) { b[$"Go{last}"].TurnOn(); b["Call2"].TurnOn(); } await For( .3f ); o.Add( $"two pressed at once: {Now()}, lamp y {b[$"Go{last}"].MoveTarget.LocalPosition.y / U:0.0000}" ); await For( 60, () => Z() > levels[last] - .001f ); await For( 3.2f ); riding = false; o.Add( $"at the top: {Now()}; player {(pl.WorldPosition / U)}, worst gap {worst:0.00} in, steps off the floor {air}" );
		using ( sd.Push() ) { box = new GameObject( true, "Crate" ); box.WorldPosition = W( .2f, .05f, levels[last] + .3f ); box.Components.Create<BoxCollider>().Scale = new Vector3( .4f, .4f, .4f ) * U; box.Components.Create<Rigidbody>(); } await For( 9 ); o.Add( "crate in the doorway for 9 s: " + Now() ); box.Destroy(); await For( 12, () => !Running() ); o.Add( "crate gone: " + Now() );
	}
	catch ( Exception e ) { o.Add( "" + e ); }
	finally { sc.Destroy(); sd.Destroy(); }
}
return string.Join( "\n", o );
