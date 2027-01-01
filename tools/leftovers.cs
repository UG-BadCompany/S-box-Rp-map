// Small repairs on the finished areas, safe to run again after any rebuild and before signs_all.py.   python sb.py cs lib.cs leftovers.cs
var done = new List<string>();
// 1. No sand on the boards under the canopy at the west end of the promenade (harbour2.cs, Drift at -196,-937)
foreach ( var m in scene.GetAllComponents<MeshComponent>().Where( m => m.GameObject.Name == "Promenade drift" && m.Mesh is not null ).ToArray() )
{
	var f = m.Mesh.FaceHandles.Where( q => m.Mesh.GetFaceVertexPositions( q, m.WorldTransform ).All( p => p.x / U is > -198.6f and < -193.4f && p.y / U is > -940.6f and < -933.4f ) ).ToArray();
	if ( f.Length > 0 ) { m.Mesh.RemoveFaces( f ); m.RebuildMesh(); done.Add( $"sand faces taken off the boards: {f.Length}" ); }
}
// 2. Kessler Bench Trail (y -165) ran against a closed fence at x 1028: that panel becomes an open gate of two leaves
var root = Root( "Small Repairs" );
var panel = scene.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && r.Model.ResourcePath.Contains( "chain_link_fence_panel_03" ) && (r.WorldPosition / U - new Vector3( 1028, -163.4f, r.WorldPosition.z / U )).Length < 1 ).Select( r => r.GameObject ).ToArray();
foreach ( var p in panel ) { p.Enabled = false; p.Tags.Add( "gate_here" ); done.Add( "fence panel opened" ); }
foreach ( var (y, yaw) in new[] { (-166.62f, 8f), (-160.18f, -8f) } ) { float z = MathF.Max( Ground( 1028.2f, y ), Ground( 1031.4f, y + yaw / 18 ) ) - .03f; KitPut( "gate_yard_leaf", new Vector3( 1028.05f, y, z ), yaw, root, null, .87f, null, true ); }
// 3. The name of Osprey cabin was half behind the porch roof: now on the front beam of the porch
foreach ( var g in scene.GetAllObjects( false ).Where( g => g.Components.Get<TextRenderer>( FindMode.EverythingInSelf )?.Text == "OSPREY" && MathF.Abs( g.WorldPosition.y / U - 584.8f ) < .3f ).ToArray() ) { g.WorldPosition += new Vector3( 0, 2.16f, -.27f ) * U; done.Add( "OSPREY moved" ); }
// 4. The old street letters FREIGHT ROOM: the bar has a sign model of its own (music_bar.cs)
foreach ( var g in scene.GetAllObjects( false ).Where( g => g.Root?.Name == "Downtown Halls" && g.Components.Get<TextRenderer>( FindMode.EverythingInSelf )?.Text == "FREIGHT ROOM" ).ToArray() ) { g.DestroyImmediate(); done.Add( "old street letters removed" ); }
// 5. The sides of the boardwalk showed a carved panel stretched along them: now the same painted boards as the deck
{
	var paint = scene.GetAllComponents<MeshComponent>().Where( m => m.GameObject.Name == "Promenade board1" && m.Mesh is not null ).Select( m => m.Mesh.GetFaceMaterial( m.Mesh.FaceHandles.First() ) ).FirstOrDefault(); int sides = 0;
	foreach ( var m in scene.GetAllComponents<MeshComponent>().Where( m => m.GameObject.Name == "Promenade palet" && m.Mesh is not null ).ToArray() )
	{
		int n = 0; foreach ( var f in m.Mesh.FaceHandles.ToArray() )
		{
			var v = m.Mesh.GetFaceVertexPositions( f, m.WorldTransform ).ToArray(); if ( v.Length != 4 ) continue; float lo = v.Min( q => q.z ) / U, hi = v.Max( q => q.z ) / U, len = v.Max( q => (q - v[0]).WithZ( 0 ).Length ) / U; if ( hi - lo is < .28f or > .42f || len < 2 || v.Any( q => q.z / U > lo + .01f && q.z / U < hi - .01f ) ) continue;
			var d = (v.OrderByDescending( q => (q - v[0]).WithZ( 0 ).Length ).First() - v[0]).WithZ( 0 ).Normal; m.Mesh.SetFaceMaterial( f, paint ); m.Mesh.SetFaceTextureCoords( f, v.Select( q => new Vector2( Vector3.Dot( q - v[0], d ) / U / 2.2f, .13f + (q.z / U - lo) / 2.2f ) ).ToArray() ); n++;
		}
		if ( n > 0 ) { m.RebuildMesh(); sides += n; }
	}
	done.Add( $"boardwalk sides {sides}" );
}
Editor.SceneEditorSession.Active.HasUnsavedChanges = true; return done;
