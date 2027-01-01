// Read only: everything a vertical line meets, for the stair openings of secrets_more.cs. Also a grid check that the terrain is really open there.
var o = new List<string>();
foreach ( var (n, x, y, z0, z1) in new[] { ("loft", -498.1f, -258f, 44.5f, 37.5f), ("yard", -500f, -279.35f, 44.5f, 37.5f), ("annex", 21.85f, 854f, 98.8f, 93f), ("hatch", 29.35f, 853f, 97.7f, 93f), ("den", 963.05f, -830f, 69.5f, 63.5f), ("gas", 197.7f, -863.5f, 13.5f, 8.5f), ("crypt", -31.05f, 886.5f, 98.3f, 94.5f), ("barn", 102.2f, 735.62f, 97.0f, 93.5f) } )
{
	string s = n + ": "; var from = new Vector3( x, y, z0 ) * U; var to = new Vector3( x, y, z1 ) * U; for ( int i = 0; i < 8; i++ ) { var t = scene.Trace.Ray( from, to ).WithoutTags( "trigger" ).Run(); if ( !t.Hit ) break; s += $"{t.HitPosition.z / U:0.00} {t.GameObject?.Root.Name}/{t.GameObject?.Name}; "; from = t.HitPosition - Vector3.Up * 1f; } o.Add( s );
}
var ter = scene.GetAllComponents<Terrain>().First().GameObject;
foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/holes_secrets.json" ) ) ).RootElement.EnumerateArray() )
{
	float cx = e.GetProperty( "x" ).GetSingle(), cy = e.GetProperty( "y" ).GetSingle(); float a = 1e9f, b = -1e9f, c = 1e9f, d = -1e9f; int open = 0; var others = scene.Children.Where( g => g != ter.Root ).ToArray();
	for ( float x = cx - 5; x <= cx + 5; x += .125f ) for ( float y = cy - 5; y <= cy + 5; y += .125f )
	{
		var z = Ground( x, y ); var t = scene.Trace.Ray( new Vector3( x, y, z + .02f ) * U, new Vector3( x, y, z - .02f ) * U ).WithoutTags( "trigger" ).Run(); bool earth = t.Hit && t.GameObject.Root == ter.Root; if ( t.Hit && !earth ) continue; if ( !earth ) { open++; a = MathF.Min( a, x ); b = MathF.Max( b, x ); c = MathF.Min( c, y ); d = MathF.Max( d, y ); }
	}
	o.Add( $"hole {cx},{cy}: open points {open}, x {a:0.00}..{b:0.00}, y {c:0.00}..{d:0.00}" );
}
return o;
