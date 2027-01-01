// Sets out models of kit_work.py in the erecting hall, one group per line of .build/kit_work_show.txt ("model:version:yaw ..."); an empty file clears. Used by kit_work_look.py.
var lines = System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/kit_work_show.txt" ) ).Where( l => l.Trim() != "" ).ToArray();
foreach ( var g in scene.Children.Where( g => g.Name == "Kit Work Display" ).ToArray() ) g.DestroyImmediate();
if ( lines.Length == 0 ) return "cleared";
var root = Root( "Kit Work Display" ); var rows = new List<string>(); float x = 306;
foreach ( var l in lines )
{
	float x0 = x, tall = 0; foreach ( var w in l.Split( ' ', StringSplitOptions.RemoveEmptyEntries ) )
	{
		var q = w.Split( ':' ); var m = Model.Load( $"models/ironvale_kit/{q[0]}.vmdl" ); if ( m is null || m.IsError ) { rows.Add( q[0] + " ERROR" ); continue; }
		float yaw = q.Length > 2 ? float.Parse( q[2] ) : 22, r = yaw * MathF.PI / 180, wd = (m.Bounds.Size.x * MathF.Abs( MathF.Cos( r ) ) + m.Bounds.Size.y * MathF.Abs( MathF.Sin( r ) )) / U; x += wd / 2; tall = MathF.Max( tall, m.Bounds.Maxs.z / U );
		var up = m.Bounds.Maxs.z / U < .5f && m.Bounds.Size.x / U < .9f ? .8f : 0; KitPut( q[0], new Vector3( x, -187, 36.62f + up ), yaw, root, q.Length > 1 && q[1] != "" ? q[1] : null ); rows.Add( $"{q[0]} {m.Bounds.Mins / U:0.00} {m.Bounds.Maxs / U:0.00} solids {m.Physics?.Parts.Count}" ); x += wd / 2 + .22f;
	}
	float wide = x - x0; rows.Add( $"CAM {(x0 + x) / 2:0.00} {-187 - MathF.Max( 1.6f, wide * .56f + .5f ):0.00} {36.62f + MathF.Max( 1.25f, tall * .72f ):0.00} {(tall > 1.3f ? 6 : 13)}" ); x += 1.6f;
}
return string.Join( "\n", rows );
