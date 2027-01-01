// Read-only: things modelled as leaning (feet at y 0, contact at y c, height h of the model): how far is the surface they should lean on? gap 0 = touches, + = air between, "nothing" within 1.5 m. Drawn meshes count.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>(); int n = 0;
var C = new Dictionary<string, (float y, float z)> { ["axe_felling"] = (.20f, .78f), ["tools_leaning"] = (.24f, 1.22f), ["shovel_leaning"] = (.24f, 1.15f), ["oars_leaning"] = (.45f, 2.15f), ["rod_leaning"] = (.30f, 2.0f), ["landing_net"] = (.16f, 1.15f), ["car_door"] = (.30f, .95f), ["wheel_wagon"] = (.30f, 1.08f), ["survey_stakes"] = (.25f, 1.7f), ["ladder_timber"] = (.95f, 3.2f), ["tyre_leaning"] = (.20f, .65f) };
foreach ( var r in s.GetAllComponents<ModelRenderer>() )
{
	var m = System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? "" ); if ( !C.TryGetValue( m, out var c ) || r.GameObject.Root.Name.Contains( "Display" ) ) continue; n++; var x = r.WorldTransform; var best = 99f; string on = "nothing";
	foreach ( float u in new[] { -.12f, 0, .12f } ) foreach ( float dz in new[] { 0f, .12f } ) { var a = x.PointToWorld( new Vector3( u, c.y - .30f, c.z - dz ) * U ); var h = s.Trace.Ray( a, a + r.WorldRotation * new Vector3( 0, 1, 0 ) * 1.8f * U ).IgnoreGameObjectHierarchy( r.GameObject ).UseRenderMeshes( true ).Run(); if ( h.Hit ) { float g = h.Distance / U - .30f; if ( g < best ) { best = g; on = h.GameObject?.Name; } } }
	if ( best > .06f || best < -.12f ) rows.Add( $"{m} {x.Position / U:0.00} yaw {x.Rotation.Yaw():0} {r.GameObject.Root.Name}: gap {(best > 90 ? "none within 1.5 m" : best.ToString( "0.00" ) + " to " + on)}" );
}
return new { n, bad = rows.Count, rows };
