#line 1 "test_state.cs"
// Run on host and on client: completeness, plus the state of a fixed sample of doors.
var s = Game.ActiveScene; var r = s.GetAllComponents<ModelRenderer>().ToArray(); var tr = s.GetAllComponents<Terrain>().FirstOrDefault();
var doors = s.GetAllComponents<Sandbox.Mapping.Door>().OrderBy( d => d.GameObject.Id ).ToArray();
return new
{
	Networking.IsHost, errorModels = r.Count( m => m.Model is null || m.Model.IsError ), colliders = s.GetAllComponents<Collider>().Count(), terrainRes = tr?.Storage?.Resolution, terrainTextures = tr?.Storage?.Materials.Count( m => (m?.BCRTexture?.Width ?? 0) > 8 ),
	plants = s.GetSystem<Sandbox.Clutter.ClutterGridSystem>()?.Storage?.TotalCount, spawns = s.GetAllComponents<SpawnPoint>().Count(), water = s.GetAllComponents<WaterBody>().Count(), doors = doors.Length,
	sample = doors.Where( ( d, i ) => i % Math.Max( 1, doors.Length / 6 ) == 0 ).Take( 6 ).Select( d => $"{d.GameObject.Root.Name}/{d.GameObject.Name} {d.State} yaw {d.WorldRotation.Yaw():0} net {d.GameObject.Root.NetworkMode}/{d.GameObject.NetworkMode} active {d.GameObject.Network?.Active}" ).ToArray(),
	members = typeof( Sandbox.Mapping.Door ).GetMethods( System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly ).Where( m => !m.IsSpecialName ).Select( m => m.Name + "(" + string.Join( ",", m.GetParameters().Select( p => p.ParameterType.Name ) ) + ")" ).Distinct().ToArray()
};
