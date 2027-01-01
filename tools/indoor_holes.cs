// Read-only: which of the suspected floor holes (.build/indoor_holes_in.txt "x y z name") lie in open rooms, not inside a wall? 8 directions, 0.7 m, both ways, at 0.5 m height; and is the bare ground really drawn there?
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var inv = System.Globalization.CultureInfo.InvariantCulture; string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var rows = new List<string>(); int n = 0;
bool Free( Vector3 a, Vector3 b ) { bool One( Vector3 p, Vector3 q ) { var t = s.Trace.Ray( p * U, q * U ).UseRenderMeshes( true ); var h = t.Run(); for ( int k = 0; k < 6 && h.Hit && h.Component is not MeshComponent && h.Component is not Terrain && h.GameObject is not null; k++ ) { t = t.IgnoreGameObjectHierarchy( h.GameObject ); h = t.Run(); } return !h.Hit; } return One( a, b ) && One( b, a ); }
foreach ( var l in System.IO.File.ReadAllLines( dir + "indoor_holes_in.txt" ) )
{
	var f = l.Split( ' ', 4 ); var p = new Vector3( float.Parse( f[0], inv ) + .013f, float.Parse( f[1], inv ) + .017f, float.Parse( f[2], inv ) ); n++; var h = s.Trace.Ray( (p + Vector3.Up * .9f) * U, (p - Vector3.Up * .3f) * U ).UseRenderMeshes( true ).Run(); if ( h.Component is not Terrain ) continue;
	int open = 0; for ( int k = 0; k < 8; k++ ) { var a = p + Vector3.Up * .55f; if ( Free( a, a + Rotation.FromYaw( k * 45 ).Forward * .7f ) ) open++; } if ( open >= 3 ) rows.Add( $"{f[3]} {p:0.0} open {open}/8" );
}
System.IO.File.WriteAllLines( dir + "indoor_holes.txt", rows ); return new { n, holes = rows.Count, rows = rows.Take( 90 ) };
