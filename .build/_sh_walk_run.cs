#line 1 "sh_walk_run.cs"
var s = Editor.SceneEditorSession.Active.Scene; const float K = 39.37008f; var log = new List<string>();
var body = new BBox( new Vector3( -16, -16, 0 ), new Vector3( 16, 16, 72 ) ); Vector3 up = Vector3.Up * 18;
void Walk( string name, float z, params float[] xy )
{
	var p = new Vector3( xy[0], xy[1], z ) * K; var d0 = s.Trace.Box( body, p + Vector3.Up * 24, p - Vector3.Up * 60 ).Run(); if ( d0.StartedSolid ) { log.Add( $"{name}: START SOLID" ); return; } p = d0.EndPosition; float maxStep = 0; string at = "";
	for ( int i = 2; i < xy.Length; i += 2 )
	{
		var t = new Vector3( xy[i], xy[i + 1], 0 ) * K; int guard = 0;
		while ( guard++ < 900 )
		{
			var d = (t - p).WithZ( 0 ); float len = d.Length; if ( len < .5f ) break; var mv = d / len * MathF.Min( 4, len );
			var f = s.Trace.Box( body, p + Vector3.Up * .2f, p + mv + Vector3.Up * .2f ).Run(); if ( f.Hit || f.StartedSolid ) { var u = s.Trace.Box( body, p, p + up ).Run(); var hi = u.EndPosition; f = s.Trace.Box( body, hi, hi + mv ).Run(); } if ( f.Hit && f.Fraction < .9f ) { log.Add( $"{name}: BLOCKED at {f.EndPosition / K:0.00} going to {xy[i]},{xy[i + 1]} by {f.GameObject?.Parent?.Name}/{f.GameObject?.Name} n {f.Normal:0.0}" ); return; }
			var q = s.Trace.Box( body, f.EndPosition, f.EndPosition - Vector3.Up * 90 ).Run(); if ( !q.Hit ) { log.Add( $"{name}: FALL at {f.EndPosition / K:0.00}" ); return; } float dz = (q.EndPosition.z - p.z) / K; if ( dz < -.6f ) { log.Add( $"{name}: DROP {dz:0.00} at {q.EndPosition / K:0.00}" ); return; } if ( MathF.Abs( dz ) > maxStep ) { maxStep = MathF.Abs( dz ); at = $"{q.EndPosition / K:0.0}"; } p = q.EndPosition;
		}
		if ( guard >= 900 ) { log.Add( $"{name}: STUCK near {p / K:0.00}" ); return; }
	}
	log.Add( $"{name}: ok, ends z {p.z / K:0.00}, largest step {maxStep:0.00}{(maxStep > .3f ? " at " + at : "")}" );
}
Walk( "Villa door, hall, living, terrace", 68.2f, 868, -870, 868, -881, 867.2f, -886, 867.8f, -888, 867.8f, -896 );
Walk( "Villa kitchen", 69.6f, 867.2f, -886.05f, 878.5f, -886.05f, 878.5f, -883.2f );
Walk( "Villa WC", 69.6f, 867.2f, -881, 872.2f, -881 );
Walk( "Villa garage to living", 68.3f, 856.5f, -870, 856.5f, -889, 864, -889 );
Walk( "Villa stair, lounge, balcony", 69.6f, 866, -878, 863.25f, -878, 863.25f, -884.7f, 866.3f, -885.1f, 866.3f, -890, 864.6f, -890, 864.6f, -895.4f );
Walk( "Villa bedrooms", 73.2f, 866.5f, -883.4f, 873, -883.4f, 873, -879, 873, -883.4f, 884, -883.4f, 884, -879 );
Walk( "Villa master", 73.2f, 866.5f, -883.4f, 878, -883.4f, 878, -888, 882.2f, -889, 882.2f, -895.4f );
Walk( "Villa bath", 73.2f, 866.5f, -883.4f, 870.8f, -883.4f, 870.8f, -887 );
Walk( "Villa side steps", 68.2f, 898, -896.8f, 890, -896.8f );
Walk( "Casa steps, hall, loggia, pool", 68.2f, 989, -873, 989, -898, 989, -902, 989, -906.6f );
Walk( "Casa stair, landing, roof terrace", 70.7f, 989, -883, 992.8f, -883, 992.8f, -891.6f, 989, -892, 989, -901 );
Walk( "Casa salon, dining, kitchen", 70.7f, 989, -895.3f, 982, -896.4f, 989, -895.3f, 997.6f, -895.3f, 997.6f, -888.2f );
var bk = s.GetAllObjects( true ).First( g => g.Name == "Library bookcase" ); var was = bk.WorldRotation; bk.WorldRotation = Rotation.FromYaw( 130 );
Walk( "Casa library (bookcase swung open), hidden stair, cellar, strong room", 70.7f, 989, -886.4f, 978, -886.4f, 976.6f, -884.12f, 973.3f, -884.12f, 973.3f, -891, 979.1f, -891.5f, 979.1f, -886 );
bk.WorldRotation = was; Walk( "Bookcase shut must block", 70.7f, 978, -884, 973.3f, -883.96f );
Walk( "Casa bedrooms", 74.7f, 989, -892, 989, -895, 981.6f, -895, 981.6f, -886 );
Walk( "Casa bedroom 2", 74.7f, 989, -895, 998, -895 );
Walk( "Casa bedroom 3", 74.7f, 989, -882.55f, 998, -882.55f );
Walk( "Casa coach house", 68.3f, 969.6f, -884, 962, -884 );
Walk( "Ashcombe portico, hall, terrace", 68.2f, 889, -808, 889, -782, 889, -773 );
Walk( "Ashcombe stair", 69.1f, 889, -797.75f, 884.7f, -797.75f, 884.7f, -789, 889, -789, 889, -802 );
Walk( "Ashcombe ballroom", 69.1f, 888, -787.4f, 878, -787.4f );
Walk( "Ashcombe drawing room, kitchen", 69.1f, 889, -796, 896.4f, -796, 896.4f, -788 );
Walk( "Ashcombe kitchen from hall", 69.1f, 889, -787.6f, 898, -787.6f );
Walk( "Ashcombe upper west", 73.3f, 888, -787, 880, -787 );
Walk( "Ashcombe upper south-west", 73.3f, 886.8f, -798.45f, 880, -798.45f );
Walk( "Ashcombe upper east", 73.3f, 888, -787, 898, -787 );
Walk( "Ashcombe upper south-east", 73.3f, 888, -796, 898, -796 );
Walk( "Ashcombe coach house", 68.3f, 868, -815.2f, 856, -815.2f );
Walk( "Meridian entrance, lounge, terrace", 68.2f, 913.4f, -872, 913.4f, -888.6f, 922, -888.6f, 922, -897, 922, -905 );
Walk( "Meridian stair to roof", 68.4f, 919.9f, -888.6f, 919.9f, -886, 919, -885.6f, 919, -882.1f, 920.8f, -882.1f, 920.8f, -885.9f, 919, -885.9f, 919, -882.1f, 920.8f, -882.1f, 920.8f, -885.9f, 919, -885.9f, 919, -882.1f, 920.8f, -882.1f, 920.8f, -885.9f, 919, -885.9f, 919, -882.1f, 920.8f, -882.1f, 920.8f, -885.9f, 919.9f, -885.9f, 919.9f, -890, 915, -890 );
foreach ( int k in new[] { 1, 2, 3 } ) { float z = 68.4f + 3.6f * k; Walk( $"Meridian flat {k}: stair, hall, living, balcony", z, 919.9f, -886, 919.9f, -888.6f, 922, -888.6f, 922, -903, 922, k == 3 ? -903.5f : -906 ); Walk( $"Meridian flat {k}: bedroom, bath", z, 913.6f, -893, 913.6f, -888, 914.6f, -887, 914.6f, -883.6f ); Walk( $"Meridian flat {k}: kitchen", z, 931, -893, 931, -886 ); }

Walk( "Drive through gate, pavement, Casa gate", 68, 860, -851, 890, -852.3f, 905, -856.2f, 971, -856.2f, 976, -855, 976, -864, 984, -873, 989, -873 );
Walk( "Villa gate", 67.5f, 893, -852, 893, -868, 868, -868, 868, -873 );
Walk( "Lodge", 67.5f, 890, -844.6f, 887.6f, -843, 887.4f, -841.2f, 881.6f, -841.2f, 881.6f, -837.8f );
Walk( "Ashcombe front walk", 67.5f, 889, -849, 889, -824, 885, -818 );
Walk( "Ashcombe drive", 68.3f, 940, -814, 914, -814, 898, -817.5f, 868, -817 );
Walk( "Meridian gate", 68, 914.5f, -852, 914.5f, -872 );
Walk( "Belvedere stair, tower to lantern", 68.3f, 948, -856, 948, -900, 948, -909.9f, 936.5f, -909.9f, 936.5f, -913, 948, -915.5f, 948, -918.9f, 948.9f, -918.9f, 948.9f, -922.7f, 947.1f, -922.7f, 947.1f, -918.9f, 948.9f, -918.9f, 948.9f, -922.7f, 947.1f, -922.7f, 947.1f, -918.9f, 948.9f, -918.9f, 948.9f, -922.7f, 947.1f, -922.7f, 947.1f, -918.9f, 948.9f, -918.9f, 948.9f, -922.7f, 947.1f, -922.7f, 947.1f, -916.6f, 951, -916.6f, 951, -924 );
Walk( "Promenade end to end through undercroft", 68.3f, 850, -920.4f, 937, -920.4f, 939, -918, 939, -913, 957, -913, 957, -918, 959, -920.4f, 1030, -920.4f );
for ( int i = 0; i < 4; i++ ) { float a = 950 + 12 * i; Walk( $"Shop {i + 1}: rear doors, floor, street", 68.2f, a + 6.2f, -822.5f, a + 6.2f, -832, a + 5.4f, -836, a + 5.4f, -841.3f, a + 5.4f, -848 ); }
Walk( "Service lane, estate plot", 68.2f, 960, -822, 1006, -822, 1006, -800 );

return string.Join( "\n", log );
