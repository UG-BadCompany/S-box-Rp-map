// Read-only: free distance round points, in 16 directions, at foot (0.15 m) and at a given height. .build/indoor_star.txt: "name x y z height" per line, metres. For setting leaning and wall pieces.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var inv = System.Globalization.CultureInfo.InvariantCulture; var rows = new List<string>();
foreach ( var l in System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/indoor_star.txt" ) ).Where( q => q.Length > 5 ) )
{
	var f = l.Split( ' ' ); var v = f.Skip( 1 ).Select( q => float.Parse( q, inv ) ).ToArray(); var o = new List<string>();
	for ( int k = 0; k < 16; k++ )
	{
		var d = Rotation.FromYaw( k * 22.5f ).Forward; string R( float z ) { var a = new Vector3( v[0], v[1], v[2] + z ) * U; var h = s.Trace.Ray( a, a + d * 4 * U ).UseRenderMeshes( true ).Run(); return h.Hit ? $"{h.Distance / U:0.00} {h.GameObject?.Name}" : "free"; }
		o.Add( $"{k * 22.5f:0}: {R( .15f )} | {R( v[3] )}" );
	}
	rows.Add( f[0] + "  " + string.Join( "; ", o ) );
}
return rows;
