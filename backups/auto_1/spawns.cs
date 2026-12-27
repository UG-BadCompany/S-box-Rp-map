// Player spawn points on Union Square's event lawn, facing the fountain and skyline. Each is dropped onto real ground.
var root = Root( "Spawns" );
foreach ( var g in scene.Children.Where( g => g.Name == "Spawn Point" ).ToArray() ) g.DestroyImmediate(); // template spawn at the map origin
var bad = new List<string>(); int made = 0;
for ( int row = 0; row < 4; row++ ) for ( int col = 0; col < 8; col++ )
{
	var p = new Vector3( -186 + col * 5.5f, -165 + row * 4.6f, 0 );
	var ground = scene.Trace.Ray( (p + Vector3.Up * 50) * U, (p + Vector3.Up * 40) * U ).Run();
	if ( !ground.Hit || ground.StartedSolid ) { bad.Add( $"{p.x:0},{p.y:0}: no ground" ); continue; }
	var body = scene.Trace.Box( new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) ), ground.HitPosition + Vector3.Up * 60, ground.HitPosition + Vector3.Up * 4 ).Run();
	if ( body.StartedSolid || body.Hit ) { bad.Add( $"{p.x:0},{p.y:0}: blocked by {body.GameObject?.Name}" ); continue; }
	var go = new GameObject( false, "Spawn " + ++made ); go.Parent = root; go.WorldPosition = ground.HitPosition + Vector3.Up * 2; go.WorldRotation = Rotation.FromYaw( 180 );
	go.Components.Create<SpawnPoint>(); go.Enabled = true;
}
return new { made, bad, z = root.Children.FirstOrDefault()?.WorldPosition.z / U };
