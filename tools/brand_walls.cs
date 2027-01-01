// Read only: surfaces around the wished wall places, to find where the wall really is.
var o = new List<string>(); foreach ( var (n, x, y, z) in new[] { ("hotel lobby", -195f, -210f, 45.75f), ("tunnel lobby", -185f, -136f, 37.6f), ("theatre foyer", -153f, -190f, 45.4f), ("gull", -115.4f, -931f, 16.3f), ("mesa", -957f, -814f, 60.95f), ("depot station", -153f, -34f, 45f), ("lofts gate", -231f, -40f, 45.2f) } )
	for ( int a = 0; a < 360; a += 30 ) { var d = Rotation.FromYaw( a ).Forward; var r = scene.Trace.Ray( new Vector3( x, y, z ) * U, (new Vector3( x, y, z ) + d * 14) * U ).Run(); o.Add( $"{n} {a}: {(r.Hit ? $"{r.EndPosition.x / U:0.00},{r.EndPosition.y / U:0.00} normal {r.Normal.x:0.0},{r.Normal.y:0.0} {r.GameObject?.Name}" : "open")}" ); }
return o;
