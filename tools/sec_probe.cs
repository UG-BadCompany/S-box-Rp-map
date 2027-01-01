// Read only, for secrets_more.cs: plan maps of the clear space at a height. Lines in .build/sec_probe.txt: name x0 y0 x1 y1 z step   (metres)
// '#' wall or built geometry, 'o' model, 'D' door leaf, '0'-'9' clear height in metres above z (9 = 9 or more), ' ' no floor within 1.2 m below z
var sb = new System.Text.StringBuilder(); var file = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/sec_probe" );
foreach ( var line in System.IO.File.ReadAllLines( file + ".txt" ) )
{
	var a = line.Split( ' ', StringSplitOptions.RemoveEmptyEntries ); if ( a.Length < 7 ) continue; float F( int i ) => float.Parse( a[i], System.Globalization.CultureInfo.InvariantCulture ); float x0 = F( 1 ), y0 = F( 2 ), x1 = F( 3 ), y1 = F( 4 ), z = F( 5 ), st = F( 6 );
	sb.AppendLine( $"## {a[0]} x {x0}..{x1} (step {st}), top row y {y1}, z {z}" ); float e = st * .42f; var box = new BBox( new Vector3( -e, -e, 0 ) * U, new Vector3( e, e, .25f ) * U ); int nx = (int)MathF.Round( (x1 - x0) / st ), ny = (int)MathF.Round( (y1 - y0) / st );
	for ( int j = ny - 1; j >= 0; j-- )
	{
		cancellationToken.ThrowIfCancellationRequested(); float y = y0 + (j + .5f) * st; sb.Append( $"{y,8:0.0} " );
		for ( int i = 0; i < nx; i++ )
		{
			var p = new Vector3( x0 + (i + .5f) * st, y, z ) * U; var t = scene.Trace.Box( box, p, p + Vector3.Up * 9 * U ).WithoutTags( "trigger" ).Run();
			if ( t.StartedSolid ) { var g = t.GameObject; bool door = false; for ( var q = g; q.IsValid() && q is not Scene; q = q.Parent ) if ( q.Components.Get<Sandbox.Mapping.Door>() is not null ) door = true; sb.Append( door ? 'D' : t.Component is ModelCollider ? 'o' : '#' ); continue; }
			var d = scene.Trace.Ray( p, p - Vector3.Up * 1.7f * U ).WithoutTags( "trigger" ).Run(); sb.Append( !d.Hit ? ' ' : (char)('0' + (int)MathF.Min( 9, t.Hit ? t.Distance / U : 9 )) );
		}
		sb.AppendLine();
	}
}
System.IO.File.WriteAllText( file + "_out.txt", sb.ToString() ); return sb.Length;

