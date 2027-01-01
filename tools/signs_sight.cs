// Can every sign be read, and is something behind it? Nine points of each board: a ray from half a metre in front to the face (blocked by what?), one behind it (carried by what?). Reads only.
// Repeat while "partial". Result: .build/signs/sight.txt
var s = Editor.SceneEditorSession.Active.Scene; using var scope = s.Push(); var clock = System.Diagnostics.Stopwatch.StartNew(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/signs" );
var rows = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir + "/faces.json" ) ).RootElement.EnumerateArray().ToArray(); var part = dir + "/sight_part.txt"; int i = System.IO.File.Exists( part ) ? int.Parse( System.IO.File.ReadAllText( part ) ) : 0; var outFile = dir + "/sight.txt"; if ( i == 0 ) System.IO.File.WriteAllText( outFile, "" );
var root = s.Children.First( g => g.Name == "Signs" ); Vector3 V( System.Text.Json.JsonElement e ) { var q = e.EnumerateArray().Select( v => v.GetSingle() ).ToArray(); return new Vector3( q[0], q[1], q[2] ); } var lines = new List<string>();
for ( ; i < rows.Length && clock.Elapsed.TotalSeconds < 20; i++ )
{
	cancellationToken.ThrowIfCancellationRequested(); var e = rows[i]; var f = V( e.GetProperty( "front" ) ); int shut = 0, bare = 0; var by = new HashSet<string>();
	foreach ( var p in e.GetProperty( "points" ).EnumerateArray().Select( V ) )
	{
		var a = s.Trace.Ray( p + f * 20, p + f * .3f ).IgnoreGameObjectHierarchy( root ).UseRenderMeshes( true ).Run(); if ( a.Hit ) { shut++; by.Add( $"{a.GameObject?.Root.Name}/{a.GameObject?.Name}" ); }
		var b = s.Trace.Ray( p, p - f * 16 ).IgnoreGameObjectHierarchy( root ).UseRenderMeshes( true ).Run(); if ( !b.Hit ) bare++;
	}
	if ( shut > 0 || bare > 3 ) lines.Add( $"{e.GetProperty( "n" ).GetInt32()} | blocked {shut} of 9 | nothing behind {bare} of 9 | {string.Join( ", ", by )} | {e.GetProperty( "root" ).GetString()} | {e.GetProperty( "text" ).GetString()}" );
}
System.IO.File.AppendAllLines( outFile, lines ); if ( i < rows.Length ) System.IO.File.WriteAllText( part, i.ToString() ); else System.IO.File.Delete( part );
return new { partial = i < rows.Length, done = i, of = rows.Length, found = lines.Count, seconds = clock.Elapsed.TotalSeconds };
