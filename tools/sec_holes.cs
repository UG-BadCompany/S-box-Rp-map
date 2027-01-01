// Read only: plan of the terrain openings of tools/holes_secrets.json. 't' terrain, '.' open, 'x' something else in the way. 0.25 m a letter, top row = north.
var o = new System.Text.StringBuilder(); var ter = scene.GetAllComponents<Terrain>().First().GameObject;
foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/holes_secrets.json" ) ) ).RootElement.EnumerateArray() )
{
	float cx = e.GetProperty( "x" ).GetSingle(), cy = e.GetProperty( "y" ).GetSingle(), hx = e.GetProperty( "hx" ).GetSingle() + 2, hy = e.GetProperty( "hy" ).GetSingle() + 2; int nx = (int)(hx * 8), ny = (int)(hy * 8); o.AppendLine( $"## {cx},{cy}: x from {cx - hx + .125f:0.000}" );
	for ( int j = ny - 1; j >= 0; j-- ) { float y = cy - hy + (j + .5f) * .25f; o.Append( $"{y,9:0.000} " ); for ( int i = 0; i < nx; i++ ) { float x = cx - hx + (i + .5f) * .25f, z = Ground( x, y ); var t = scene.Trace.Ray( new Vector3( x, y, z + .1f ) * U, new Vector3( x, y, z - .1f ) * U ).WithoutTags( "trigger" ).Run(); o.Append( !t.Hit ? '.' : t.GameObject.Root == ter.Root ? 't' : 'x' ); } o.AppendLine(); }
}
System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/sec_holes_out.txt" ), o.ToString() ); return o.Length;
