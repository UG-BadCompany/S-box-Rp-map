// Read-only: player hull (0.81 m square, 1.83 m) walks routes with 0.45 m step-up; vehicle box slides along its lanes. Local block coordinates.
var outp = new List<string>();
void Walk( string name, float half, float tall, params (float x, float y, float z)[] pts )
{
	Vector3 G( int i ) => new Vector3( pts[i].x - 392, pts[i].y - 80, pts[i].z ) * U; var p = G( 0 ) + Vector3.Up * 6; string res = "ok"; float h = half * U;
	SceneTraceResult T( Vector3 a, Vector3 b ) => scene.Trace.Box( new BBox( new Vector3( -h, -h, 0 ), new Vector3( h, h, tall * U ) ), a, b ).UseHitPosition( true ).Run();
	for ( int i = 1; i < pts.Length && res == "ok"; i++ )
	{
		var goal = G( i ).WithZ( 0 ); int guard = 0;
		while ( (goal - p).WithZ( 0 ).Length > 3 )
		{
			if ( guard++ > 3000 ) { res = "guard"; break; }
			var d = (goal - p).WithZ( 0 ); d = d.Normal * MathF.Min( 3, d.Length ); var up = T( p, p + Vector3.Up * 18 ).EndPosition; var f = T( up, up + d );
			if ( f.StartedSolid || f.Fraction < .9f ) { res = $"BLOCKED leg {i} at {(p.x / U + 392):0.00},{(p.y / U + 80):0.00},{(p.z / U):0.00} by {f.GameObject?.Name}/{f.GameObject?.Parent?.Name}/{f.GameObject?.Parent?.Parent?.Name}"; break; }
			var dn = T( f.EndPosition, f.EndPosition - Vector3.Up * 60 ); if ( !dn.Hit ) { res = $"NO FLOOR at {(p.x / U + 392):0.00},{(p.y / U + 80):0.00}"; break; } p = dn.EndPosition + Vector3.Up * .1f;
		}
	}
	outp.Add( $"{name}: {res} end {(p.x / U + 392):0.0},{(p.y / U + 80):0.0},{(p.z / U):0.00}" );
}
void M( string n, params (float x, float y, float z)[] p ) => Walk( n, .405f, 1.83f, p );
M( "Civic door, lobby, corridor, staff door, yard", (53.5f,17,43.2f), (45,17,0), (42,16.3f,0), (33,16.3f,0), (6.4f,16.4f,0), (6.3f,30,0), (6.3f,33.2f,0), (6.3f,38,0) );
M( "records", (45,13,43.3f), (45,7.5f,0) );
M( "dispatch", (40,22,43.3f), (40.2f,24.1f,0), (37.3f,24.1f,0), (37.2f,28,0) );
M( "desk rear", (39.5f,16.8f,43.3f), (35.7f,17.2f,0), (35.7f,20.5f,0) );
M( "bullpen, briefing", (23.3f,16.3f,43.3f), (23.3f,13,0), (16.5f,12.5f,0), (16.6f,4.5f,0), (13.5f,4.5f,0), (4.4f,4.7f,0) );
M( "interview 1", (2.5f,16.3f,43.3f), (2.5f,13.6f,0) ); M( "observation", (6.5f,16.3f,43.3f), (6.5f,13.6f,0) ); M( "interview 2", (10.5f,16.3f,43.3f), (10.5f,13.6f,0) );
M( "locker room, washroom", (6.3f,19.2f,43.3f), (3.3f,19.1f,0), (3.3f,24.2f,0), (3.85f,24.4f,0), (3.85f,26.8f,0) );
M( "cell aisle both gates, booking, sally port", (6.3f,23,43.3f), (26.3f,23,0), (30.5f,22.9f,0), (31,25,0), (30.5f,33,0), (30.5f,49,0) );
M( "corridor to booking", (27.2f,16.3f,43.3f), (27.2f,20,0) );
foreach ( var (n, x) in new[] { (7, 16.95f), (9, 22.8f) } ) M( "cell " + n, (x,23,43.3f), (x,19.6f,0) );
M( "holding tank", (12,23,43.3f), (11.85f,23,0), (11.85f,19.5f,0) );
foreach ( var (n, x) in new[] { (2, 12.63f), (4, 18.47f), (6, 24.2f) } ) M( "cell " + n, (x - .02f,23,43.3f), (x - .02f,25.6f,0) );
M( "evidence", (26.2f,31.6f,43.3f), (23.4f,31.5f,0), (22.5f,32.6f,0) ); M( "armoury", (6.3f,31.6f,43.3f), (9.4f,31.5f,0), (9.4f,32.4f,0), (11,32.4f,0) );
M( "stair A to roof", (37.5f,11.5f,43.3f), (37.5f,8.6f,0), (38.7f,6.6f,0), (38.7f,1.4f,0), (36.3f,1.4f,0), (36.3f,6.6f,0), (38.7f,6.6f,0), (38.7f,1.4f,0), (36.3f,1.4f,0), (36.3f,6.6f,0), (38.7f,6.6f,0), (38.7f,1.4f,0), (36.3f,1.4f,0), (36.3f,7f,0), (37.5f,8.4f,0), (37.5f,13,0) );
M( "stair B to roof", (6.3f,28.95f,43.3f), (3.4f,28.95f,0), (1.4f,29.1f,0), (1.4f,34,0), (3.8f,34,0), (3.8f,29.1f,0), (1.4f,29,0), (1.4f,34,0), (3.8f,34,0), (3.8f,29.1f,0), (1.4f,29,0), (1.4f,34,0), (3.8f,34,0), (3.8f,29.1f,0), (2.6f,29,0), (2.6f,26,0) );
M( "2F hall, corridor, training, stair B lobby", (37.5f,8.6f,47.7f), (37.5f,12,0), (37,16.3f,0), (33,16.3f,0), (20,16.4f,0), (20,24,0), (7,22.7f,0), (2.5f,22.7f,0), (2.5f,29,0) );
M( "2F chief", (39,13,47.7f), (41.3f,11.5f,0), (41.6f,8,0) ); M( "2F conference", (39,23,47.7f), (37.3f,23.8f,0), (37.2f,28,0) ); M( "2F break", (7.5f,16.3f,47.7f), (7.5f,12.5f,0) ); M( "2F detectives", (23.3f,16.3f,47.7f), (23.3f,12,0) );
M( "3F", (37.5f,8.6f,51.7f), (37.5f,13,0), (30.5f,14,0), (30.5f,21,0), (4,24,0), (2.5f,26,0), (2.5f,29,0) );
M( "bonds front to lane", (-30.5f,6,43.2f), (-26,6,0), (-22.2f,4.2f,0), (-18,4.35f,0), (-14,4.4f,0), (-7,4.2f,0) ); M( "bonds washroom", (-14.4f,4.2f,43.3f), (-14.4f,1.6f,0), (-10.9f,1.5f,0) );
M( "pawn front to lane", (-30.5f,13,43.2f), (-26,13,0), (-18.5f,13,0), (-18.4f,16.5f,0), (-13,16.4f,0), (-12.6f,13,0), (-7,13,0) );
M( "unit front to lane", (-30.5f,25.5f,43.2f), (-20,25.5f,0), (-11,21.6f,0), (-7,21.6f,0) );
M( "motor pool side door", (0,72.4f,43.2f), (-5,72.2f,0) );
void V( string n, params (float x, float y, float z)[] p ) => Walk( n, 1.25f, 2.6f, p );
V( "van: Depot St, gate, yard, sally port", (30.5f,82f,43.2f), (30.5f,50,0), (29.8f,46,0), (29.8f,39,0) );
V( "van: yard to garage 1", (30.5f,64,43.2f), (4,61.9f,0), (-12,61.9f,0) ); V( "van: yard to garage 2", (30.5f,64,43.2f), (4,67.15f,0), (-12,67.15f,0) );
V( "van: Canal St, lane, yard", (-4.6f,-.2f,43.2f), (-4.6f,40,0), (8,60,0) ); V( "van: lane to unit roller", (-4.6f,28.2f,43.2f), (-14,28.2f,0) );
foreach ( var (n, x, y) in new[] { ("Depot gate", 30.5f, 82.8f), ("Canal lane", -4.5f, -2.8f) } ) { var o = new Vector3( x - 392, y - 80, 44.3f ) * U; foreach ( var h in scene.Trace.Box( new Vector3( 6.4f, 4.4f, 1.6f ) * U, o, o + Vector3.Up ).RunAll() ) outp.Add( $"in front of {n}: {h.GameObject?.Name}/{h.GameObject?.Parent?.Name}/{h.GameObject?.Parent?.Parent?.Name} at {h.GameObject.WorldPosition / U}" ); }
return outp;
