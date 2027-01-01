// Read-only: for objects that inspect_support.cs found floating, how far is the nearest surface in each direction (cm)? Up to 5 samples of each model per area.
// Writes .build/inspect_probe.txt
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var inv = System.Globalization.CultureInfo.InvariantCulture; var outp = new List<string>();
var rend = s.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && r.GetType().Name == "ModelRenderer" ).GroupBy( r => r.GameObject.Root.Name + "|" + System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ) ).ToDictionary( g => g.Key, g => g.ToArray() );
var dirs = new List<Vector3>(); for ( int a = -1; a < 2; a++ ) for ( int b = -1; b < 2; b++ ) for ( int c = -1; c < 2; c++ ) if ( a != 0 || b != 0 || c != 0 ) dirs.Add( new Vector3( a, b, c ).Normal ); int skipped = 0;
var six = new (string n, Vector3 d)[] { ("up", Vector3.Up), ("down", Vector3.Down), ("+x", new Vector3( 1, 0, 0 )), ("-x", new Vector3( -1, 0, 0 )), ("+y", new Vector3( 0, 1, 0 )), ("-y", new Vector3( 0, -1, 0 )) };
foreach ( var g in System.IO.File.ReadAllLines( dir + "inspect_support.txt" ).Where( l => l.StartsWith( "FLOAT" ) ).Select( l => l.Split( '\t' ) ).GroupBy( f => f[2] + "|" + f[4] ) )
{
	var rows = g.ToArray(); foreach ( var f in rows.Where( ( q, i ) => i % Math.Max( 1, rows.Length / 5 ) == 0 ).Take( 5 ) )
	{
		if ( clock.Elapsed.TotalSeconds > 50 ) { skipped++; continue; } cancellationToken.ThrowIfCancellationRequested(); if ( !rend.TryGetValue( g.Key, out var cand ) ) continue;
		var c = f[5].Split( ',' ).Select( v => float.Parse( v, inv ) ).ToArray(); var want = new Vector3( c[0], c[1], c[2] ) * U; var r = cand.OrderBy( q => (q.Bounds.Center.WithZ( q.Bounds.Mins.z ) - want).Length ).First(); var go = r.GameObject; var x = go.WorldTransform; var v = r.Model.GetVertices();
		var pts = dirs.Select( d => { var best = v[0].Position; float bd = float.MinValue; foreach ( var q in v ) { float k = Vector3.Dot( q.Position, d ); if ( k > bd ) { bd = k; best = q.Position; } } return x.PointToWorld( best ); } ).Distinct().ToArray(); var res = new List<string>();
		foreach ( var (n, d) in six ) { float min = 999; string on = ""; foreach ( var q in pts ) { var h = s.Trace.Ray( q - d * .4f, q + d * 80 ).IgnoreGameObjectHierarchy( go ).UseRenderMeshes( true ).Run(); if ( h.Hit && h.Distance - .4f < min ) { min = h.Distance - .4f; on = h.GameObject?.Name; } } if ( min < 80 ) res.Add( $"{n} {min * 2.54f:0.0} ({on})" ); }
		outp.Add( $"{f[2]}\t{f[4]}\t{rows.Length}x\t{f[5]}\tyaw {go.WorldRotation.Yaw():0}\t{string.Join( ", ", res )}" );
	}
}
System.IO.File.WriteAllLines( dir + "inspect_probe.txt", outp ); return new { rows = outp.Count, skipped, seconds = clock.Elapsed.TotalSeconds };
