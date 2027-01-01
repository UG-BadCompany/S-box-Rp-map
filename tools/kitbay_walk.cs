// Moves the player hull (32 x 32 x 72 inch) and a car body along the ways of Sable Cove, step by step, against real collision. Read-only.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>(); var src = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/cove.cs" ) );
var rt = src.Substring( src.IndexOf( "var rt = new" ) ); rt = rt.Substring( 0, rt.IndexOf( "};" ) ); var hill = System.Text.RegularExpressions.Regex.Matches( rt, @"\((-?[\d.]+)f, (-?[\d.]+)f\)" ).Select( m => new Vector2( float.Parse( m.Groups[1].Value ), float.Parse( m.Groups[2].Value ) ) ).ToArray();
void Walk( string name, float z0, Vector3 half, float height, float step, params Vector2[] p )
{
	var box = new BBox( new Vector3( -half.x, -half.y, 0 ), new Vector3( half.x, half.y, height ) ); SceneTrace T( Vector3 a, Vector3 b ) => s.Trace.Box( box, a, b ).WithoutTags( "player", "trigger" );
	var at = new Vector3( p[0].x * U, p[0].y * U, z0 * U ); var d0 = T( at, at - Vector3.Up * 160 ).Run(); if ( d0.StartedSolid ) { rows.Add( $"{name}: start blocked by {d0.GameObject?.Name}" ); return; } at = d0.EndPosition; float len = 0, up = 0, down = 0; int stuck = 0;
	for ( int i = 1; i < p.Length; i++ )
	{
		var goal = p[i] * U; int guard = 0; while ( (goal - new Vector2( at.x, at.y )).Length > 3 )
		{
			if ( guard++ > 3000 ) break; var dir = (goal - new Vector2( at.x, at.y )); float m = MathF.Min( 8, dir.Length ); var mv = new Vector3( dir.Normal.x, dir.Normal.y, 0 ) * m; var hi = T( at, at + Vector3.Up * step ).Run().EndPosition; var f = T( hi, hi + mv ).Run(); var to = f.EndPosition; var dn = T( to, to - Vector3.Up * (step + 60) ).Run();
			if ( f.Hit && f.Fraction < .2f )
			{	// slide sideways round it, as a player would
				bool ok = false; foreach ( float a in new[] { 40f, -40f, 75f, -75f } ) { var v = Rotation.FromYaw( a ) * mv; var f2 = T( hi, hi + v ).Run(); if ( f2.Fraction > .8f ) { at = T( f2.EndPosition, f2.EndPosition - Vector3.Up * (step + 60) ).Run().EndPosition; ok = true; break; } } stuck++;
				if ( !ok || stuck > 60 ) { rows.Add( $"{name}: STOPPED at {at.x / U:0.0},{at.y / U:0.0},{at.z / U:0.00} after {len:0} m by {f.GameObject?.Parent?.Name}/{f.GameObject?.Name}" ); return; } continue;
			}
			if ( at.z - dn.EndPosition.z > 20 ) rows.Add( $"   {name}: drop {(at.z - dn.EndPosition.z) / U * 100:0} cm at {to.x / U:0.0},{to.y / U:0.0},{at.z / U:0.00} from {T( at + Vector3.Up, at - Vector3.Up * 2 ).Run().GameObject?.Name} to {dn.GameObject?.Name}" ); up = MathF.Max( up, dn.EndPosition.z - at.z ); down = MathF.Max( down, at.z - dn.EndPosition.z ); len += m / U; at = dn.EndPosition;
		}
	}
	rows.Add( $"{name}: through, {len:0} m, highest step up {up / U * 100:0} cm, down {down / U * 100:0} cm, side steps {stuck}, ends {at.x / U:0.0},{at.y / U:0.0},{at.z / U:0.00}" );
}
Vector2 V( float x, float y ) => new( x, y ); var pl = new Vector3( 16, 16, 0 );
Walk( "gap to lot", 69.5f, pl, 72, 18, hill );
Walk( "lot to club porch", 14.5f, pl, 72, 18, V( 866.4f, -1112f ), V( 866.4f, -1121f ), V( 869f, -1131.9f ), V( 886.5f, -1131.9f ), V( 889.4f, -1132 ), V( 895, -1130.4f ), V( 901.6f, -1129.8f ), V( 908, -1131.2f ), V( 913, -1134 ), V( 916.6f, -1136 ), V( 918, -1137.4f ) );
Walk( "porch round the club to the jetty head", 12f, pl, 72, 18, V( 918, -1137.4f ), V( 917f, -1137.95f ), V( 912, -1137.95f ), V( 912, -1150.4f ), V( 916.6f, -1151.2f ), V( 917, -1155.7f ), V( 930, -1155f ), V( 936.4f, -1157 ), V( 943, -1163.6f ), V( 951.4f, -1168 ), V( 957.6f, -1174 ), V( 960, -1181.1f ), V( 960, -1239 ), V( 960, -1240.5f ) );
Walk( "club: front door to terrace", 12f, pl, 72, 18, V( 920.2f, -1137 ), V( 920.2f, -1142.6f ), V( 923.4f, -1146.5f ), V( 923.4f, -1151 ), V( 923.4f, -1155.5f ), V( 922, -1160 ) );
Walk( "terrace to west cabanas", 13f, pl, 72, 18, V( 917, -1155.7f ), V( 911.2f, -1154.6f ), V( 906, -1156.8f ), V( 900.6f, -1160.2f ), V( 896, -1164.4f ), V( 892.4f, -1168.5f ), V( 892.2f, -1173 ), V( 900, -1178 ) );
Walk( "jetty foot to east cabana", 12f, pl, 72, 18, V( 952.4f, -1167.8f ), V( 959, -1165.6f ), V( 966, -1165.4f ), V( 972.4f, -1166.6f ) );
Walk( "beach to the wreck", 12f, pl, 72, 18, V( 978, -1172 ), V( 996, -1150 ), V( 998.2f, -1131 ) );
Walk( "along the water", 11f, pl, 72, 18, V( 875, -1179 ), V( 920, -1179 ), V( 943, -1178 ), V( 951, -1176 ), V( 954.5f, -1171.5f ), V( 962, -1172 ), V( 966, -1183 ), V( 990, -1184 ) );
var roads = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ).RootElement.EnumerateArray().First( e => e.EnumerateObject().Any( q => q.Name.ToLower() == "id" && q.Value.GetString() == "cove" ) ); var cp = roads.EnumerateObject().First( q => q.Name.ToLower() == "pts" ).Value.EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).ToList(); cp.Insert( 0, V( 800.4f, -845f ) ); cp.Add( V( 866.4f, -1121 ) ); cp.Add( V( 858, -1121 ) );
Walk( "car, 1.8 m square body, Drive to lot", 64f, new Vector3( 35, 35, 0 ), 55, 9, cp.ToArray() );
return rows;
