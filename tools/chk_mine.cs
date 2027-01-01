// Read-only: carts, buffers, lamps, posts and loose models of mine and caves. Floating, buried, off the rails, hanging from nothing.
var scene = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var o = new List<string>(); string S( Vector3 v ) => $"{v.x / U:0.0},{v.y / U:0.0},{v.z / U:0.00}";
foreach ( var rn in new[] { "Copperhead Mine", "Caves" } )
{
	var r = scene.Children.First( g => g.Name == rn ); var track = r.GetAllObjects( true ).Where( g => g.Name == "track" ).ToHashSet();
	foreach ( var m in r.GetAllObjects( true ).Select( g => g.Components.Get<ModelRenderer>() ).Where( m => m is not null && m.Model is not null && m.Components.Get<MeshComponent>() is null ) )
	{
		var n = System.IO.Path.GetFileNameWithoutExtension( m.Model.Name ); var b = m.Bounds; var c = b.Center;
		if ( n.StartsWith( "light_" ) )
		{
			var up = scene.Trace.Ray( c.WithZ( b.Maxs.z - 2 ), c.WithZ( b.Maxs.z + 40 ) ).IgnoreGameObjectHierarchy( m.GameObject ).Run(); float side = 99; for ( int k = 0; k < 12; k++ ) { var d = Rotation.FromYaw( k * 30 ).Forward; var t = scene.Trace.Ray( c, c + d * 60 ).IgnoreGameObjectHierarchy( m.GameObject ).Run(); if ( t.Hit ) side = MathF.Min( side, t.Distance / U ); }
			float gap = up.Hit ? (up.Distance - 2) / U : 9; if ( gap > .06f && side > .25f ) o.Add( $"LAMP hangs free {n} {S( c )} above {gap:0.00} side {side:0.00} light {m.GameObject.GetAllObjects( true ).Any( g => g.Components.Get<PointLight>() is not null )}" ); continue;
		}
		// four feet and the middle
		int hit = 0, touch = 0; float low = 99, high = -99; foreach ( var (u, v) in new[] { (0f, 0f), (.7f, .7f), (-.7f, .7f), (.7f, -.7f), (-.7f, -.7f) } )
		{
			var p = c + new Vector3( b.Extents.x * u, b.Extents.y * v, 0 ); var t = scene.Trace.Ray( p.WithZ( b.Mins.z + MathF.Min( b.Size.z, 30 ) ), p.WithZ( b.Mins.z - 60 ) ).IgnoreGameObjectHierarchy( m.GameObject ).Run(); if ( !t.Hit || t.StartedSolid ) { high = 9; continue; } hit++; float g = (b.Mins.z - t.HitPosition.z) / U; low = MathF.Min( low, g ); high = MathF.Max( high, g );
		}
		if ( hit > 0 && low > .05f ) o.Add( $"FLOATS {n} {S( b.Center.WithZ( b.Mins.z ) )} by {low:0.00}..{high:0.00}" );
		if ( hit > 2 && high < -.12f && high < -.25f * b.Size.z / U ) o.Add( $"BURIED {n} {S( b.Center.WithZ( b.Mins.z ) )} {low:0.00}..{high:0.00} of {b.Size.z / U:0.00}" );
		if ( n.StartsWith( "minecart" ) || n.StartsWith( "rail_buffer" ) ) { int on = 0, all = 0; var ax = m.WorldRotation.Forward; for ( int a = -4; a <= 4; a++ ) for ( int q = -8; q <= 8; q++ ) { var p = m.WorldPosition + m.WorldRotation.Forward * a * 4 + m.WorldRotation.Left * q * 2; all++; var t = scene.Trace.Ray( p + Vector3.Up * 14, p - Vector3.Up * 8 ).IgnoreGameObjectHierarchy( m.GameObject ).Run(); if ( t.Hit && t.GameObject.Name == "track" ) on++; } o.Add( $"{n} {S( m.WorldPosition )} yaw {m.WorldRotation.Yaw():0} points over track {on}/{all}" ); }
	}
	// anything of 'old' (timber) or 'rubble' standing between the rails: a cart box swept along each track face centre
	foreach ( var g in track ) { var mc = g.Components.Get<MeshComponent>(); var cells = new HashSet<(int, int)>(); int n2 = 0; foreach ( var f in mc.Mesh.FaceHandles ) { var v = mc.Mesh.GetFaceVertexPositions( f, mc.WorldTransform ).ToArray(); if ( v.Length < 3 ) continue; var c = v.Aggregate( Vector3.Zero, ( a, b ) => a + b ) / v.Length; var k = ((int)(c.x / 20), (int)(c.y / 20)); if ( !cells.Add( k ) ) continue; n2++; var t = scene.Trace.Box( new BBox( new Vector3( -8, -8, 0 ), new Vector3( 8, 8, 30 ) ), c + Vector3.Up * 14, c + Vector3.Up * 15 ).IgnoreGameObjectHierarchy( g ).Run(); if ( t.StartedSolid || t.Hit ) o.Add( $"IN THE TRACK {S( c )}: {t.GameObject?.Name}" ); } o.Add( $"track {g.Parent.Name}: {n2} spots" ); }
}
return string.Join( "\n", o );
