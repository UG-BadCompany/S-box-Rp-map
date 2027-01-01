// Read-only: old pieces left standing after a swap. (1) two models filling the same space; (2) mesh faces inside the middle of a kit model. Writes .build/inspect_twice.txt
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); var outp = new List<string>(); int twice = 0, inside = 0, kits = 0;
var all = s.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && r.GetType().Name == "ModelRenderer" && !r.GameObject.Root.Name.Contains( "Display" ) && !r.GameObject.Root.Name.Contains( "Test" ) ).Select( r => (r, b: r.Bounds, n: System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ), kit: r.Model.ResourcePath.Contains( "ironvale_kit" )) ).Where( q => q.b.Size.Length < 400 ).ToArray();
string N( ModelRenderer r, string n ) => $"{r.GameObject.Root.Name}/{r.GameObject.Parent?.Name}/{n}"; float Vol( Vector3 v ) => MathF.Max( v.x, .5f ) * MathF.Max( v.y, .5f ) * MathF.Max( v.z, .5f );
var grid = new Dictionary<(int, int), List<int>>(); for ( int i = 0; i < all.Length; i++ ) { var c = all[i].b.Center; var k = ((int)MathF.Floor( c.x / 80 ), (int)MathF.Floor( c.y / 80 )); if ( !grid.TryGetValue( k, out var l ) ) grid[k] = l = new(); l.Add( i ); }
for ( int i = 0; i < all.Length; i++ )
{
	if ( (i & 255) == 0 ) cancellationToken.ThrowIfCancellationRequested(); var a = all[i]; var c = a.b.Center; int gx = (int)MathF.Floor( c.x / 80 ), gy = (int)MathF.Floor( c.y / 80 );
	for ( int dx = -1; dx <= 1; dx++ ) for ( int dy = -1; dy <= 1; dy++ ) if ( grid.TryGetValue( (gx + dx, gy + dy), out var l ) ) foreach ( int j in l )
	{
		if ( j <= i ) continue; var b = all[j]; if ( !a.kit && !b.kit && a.n != b.n ) continue; var lo = Vector3.Max( a.b.Mins, b.b.Mins ); var hi = Vector3.Min( a.b.Maxs, b.b.Maxs ); var d = hi - lo; if ( d.x <= 0 || d.y <= 0 || d.z <= 0 ) continue;
		float big = MathF.Max( Vol( a.b.Size ), Vol( b.b.Size ) ), share = Vol( d ) / big; if ( share < .4f ) continue; twice++; outp.Add( $"TWICE\t{share:0.00}\t{N( a.r, a.n )}\t+ {b.n}\t{c.x / U:0.00},{c.y / U:0.00},{a.b.Mins.z / U:0.00}" );
	}
	if ( !a.kit || a.b.Size.x < 10 || a.b.Size.y < 10 || a.b.Size.z < 10 ) continue; kits++; int hit = 0; var who = new Dictionary<string, int>(); var h2 = a.b.Size * .32f;
	for ( int u = -1; u <= 1; u++ ) for ( int v = -1; v <= 1; v++ ) for ( int ax = 0; ax < 3; ax++ )
	{
		Vector3 P( float t ) => ax == 0 ? c + new Vector3( h2.x * t, h2.y * u, h2.z * v ) : ax == 1 ? c + new Vector3( h2.x * u, h2.y * t, h2.z * v ) : c + new Vector3( h2.x * u, h2.y * v, h2.z * t );
		var h = s.Trace.Ray( P( -1 ), P( 1 ) ).IgnoreGameObjectHierarchy( a.r.GameObject ).Run(); if ( h.Hit && h.Component is MeshComponent ) { hit++; string k = h.GameObject.Name; who[k] = who.GetValueOrDefault( k ) + 1; }
	}
	if ( hit >= 8 ) { inside++; outp.Add( $"FACES INSIDE\t{hit}/27\t{N( a.r, a.n )}\t{string.Join( ", ", who.OrderByDescending( q => q.Value ).Take( 3 ).Select( q => q.Key + " " + q.Value ) )}\t{c.x / U:0.00},{c.y / U:0.00},{a.b.Mins.z / U:0.00}" ); }
}
System.IO.File.WriteAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/inspect_twice.txt" ), outp ); return new { models = all.Length, kits, twice, inside, seconds = clock.Elapsed.TotalSeconds };
