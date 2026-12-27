#line 1 "water_probe.cs"
var s = Editor.SceneEditorSession.Active.Scene; var p = new Vector3( 5500, -39200, 560 );
return new {
 bodies = s.GetAllComponents<WaterBody>().Select( w => new { w.GameObject.Name, root = w.GameObject.Root.Name, w.Ocean, w.WorldPosition, w.Depth, contains = w.Contains( p ), mat = w.Material?.ResourcePath } ).ToArray(),
 volumes = s.GetAllComponents<WaterVolume>().Select( w => w.GameObject.Name ).ToArray(),
 tagged = s.GetAllObjects( true ).Where( g => g.Tags.Has( "water" ) ).Select( g => new { g.Name, root = g.Root.Name, b = g.GetBounds().ToString() } ).Take( 10 ).ToArray(),
 post = s.GetAllComponents<Component>().Select( c => c.GetType().Name ).Where( n => n.Contains( "Underwater" ) || n.Contains( "PostProcess" ) || n.Contains( "Vignette" ) || n.Contains( "Blur" ) ).Distinct().ToArray(),
 candidates = new[]{ "dark.water", "green.water", "clear.water", "blue.water", "water_dark", "water_canal", "water" }.Select( n => { var m = Material.Load( $"materials/water/{n}.vmat" ); return $"{n}: {m?.ShaderName}"; } ).ToArray() };