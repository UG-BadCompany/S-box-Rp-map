// Opens all doors of the floor where the cab stands, for pictures only. .build/lifts_show.txt: "open" or "shut". Run: python sb.py cs lib.cs lifts_show.cs
bool open = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/lifts_show.txt" ) ).Contains( "open" ); int n = 0;
foreach ( var lift in scene.Children.First( g => g.Name == "Elevators" ).Children )
{
	GameObject Kid( string k ) => lift.Children.FirstOrDefault( q => q.Name == k ); var f = lift.WorldTransform; bool goods = Kid( "CabL" ) is null; float s = open ? 1 : 0; void To( string k, float x, float dz = 0 ) { var g = Kid( k ); var p = f.PointToLocal( g.WorldPosition ); g.WorldPosition = f.PointToWorld( goods ? p.WithZ( dz * U ) : p.WithX( x * U ) ); n++; }
	if ( goods ) { To( "L0", 0, 2.54f * s ); To( "R0", 0, 1.27f + 1.27f * s ); } else foreach ( var (a, b) in new[] { ("CabL", "CabR"), ("L0", "R0") } ) { To( a, -.2825f - .54f * s ); To( b, .2825f + .54f * s ); }
}
return $"{(open ? "open" : "shut")}: {n} leaves";
