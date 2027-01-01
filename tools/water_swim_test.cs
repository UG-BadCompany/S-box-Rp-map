// In play mode: drops a player and a wooden crate into the lake and the cavern pool, once with the plain surface and its swimming volume, once with the real water, and tells what they do. Cleans up after itself.
var s = Game.ActiveScene; if ( !Game.IsPlaying ) throw new Exception( "not playing" ); using var scope = s.Push(); const float U = 39.37008f; var o = new List<string>();
GameObject G( string n ) => s.GetAllObjects( false ).First( g => g.Name == n && (n.Contains( ' ' ) && (g.Root?.Name is "Cheap Water" or "Environment" or "Caves")) ); var w = s.GetAllObjects( false ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == "IronvaleWater" ); w.Enabled = false;
foreach ( var (name, at) in new[] { ("Corrow Lake", new Vector3( 905, 745, 124 )), ("Cavern pool", new Vector3( -177.5f, -613.9f, 48.12f )) } ) foreach ( bool real in new[] { false, true } )
{
	G( name ).Enabled = real; G( name + " surface" ).Enabled = !real; G( name + " swimming" ).Enabled = !real; await Task.Delay( 300 );
	var p = new GameObject( true, "Swim Test Player" ); p.NetworkMode = NetworkMode.Never; p.WorldPosition = (at + Vector3.Up * -1.2f) * U; var c = p.Components.Create<PlayerController>(); c.UseCameraControls = false; c.UseInputControls = false; var m = p.Components.GetOrCreate<Sandbox.Movement.MoveModeSwim>();
	var box = new GameObject( true, "Swim Test Crate" ); box.NetworkMode = NetworkMode.Never; box.WorldPosition = (at + new Vector3( 2, 0, .6f )) * U; var bc = box.Components.Create<BoxCollider>(); bc.Scale = new Vector3( .6f, .6f, .6f ) * U; var rb = box.Components.Create<Rigidbody>(); rb.MassOverride = 80;
	var line = new List<string>(); for ( int i = 0; i < 6; i++ ) { await Task.Delay( 700 ); line.Add( $"{(p.WorldPosition.z / U - at.z):0.00}/{m.WaterLevel:0.00}{(c.IsSwimming ? " swims" : " no")} crate {(box.WorldPosition.z / U - at.z):0.00}" ); }
	o.Add( $"{name}, {(real ? "real water" : "plain surface")}: feet against the surface in m / share under water: {string.Join( " | ", line )}" ); p.Destroy(); box.Destroy(); await Task.Delay( 200 ); G( name ).Enabled = false; G( name + " surface" ).Enabled = G( name + " swimming" ).Enabled = true;
}
w.Enabled = true; return string.Join( "\n", o );
