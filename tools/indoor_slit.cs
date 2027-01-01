// Read-only: what is that line on the wall? .build/indoor_slit.txt: "x y z yaw0 yaw1 pitch" per line (metres, degrees). Fans drawn-mesh rays and lists each change of object, face direction or distance.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var inv = System.Globalization.CultureInfo.InvariantCulture; var rows = new List<string>();
foreach ( var l in System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/indoor_slit.txt" ) ).Where( q => q.Length > 5 ) )
{
	var v = l.Split( ' ', StringSplitOptions.RemoveEmptyEntries ).Select( q => float.Parse( q, inv ) ).ToArray(); var o = new Vector3( v[0], v[1], v[2] ) * U; string last = ""; float ld = 0; int n = 1200; float dy = (v[4] - v[3]) / n; rows.Add( "== " + l );
	for ( int i = 0; i <= n; i++ )
	{
		var d = Rotation.From( v[5], v[3] + dy * i, 0 ).Forward; var h = s.Trace.Ray( o, o + d * 60 * U ).UseRenderMeshes( true ).Run(); float dist = h.Hit ? h.Distance / U : 99; string k = h.Hit ? $"{h.GameObject?.Name} n({h.Normal.x:0.0},{h.Normal.y:0.0},{h.Normal.z:0.0})" : "nothing";
		if ( k != last || MathF.Abs( dist - ld ) > .06f ) rows.Add( $"yaw {v[3] + dy * i:0.00}: {k} at {(h.Hit ? h.EndPosition / U : Vector3.Zero):0.000} dist {dist:0.00}" ); last = k; ld = dist;
	}
}
return rows.Take( 160 );
