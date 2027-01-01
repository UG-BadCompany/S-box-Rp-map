// Read-only: walks a player hull up a stair in 4 cm steps along parallel lines 2 cm apart and says which lines get through and what stops the others.
// .build/inspect_stair.txt: name x0 y0 x1 y1 z0 z1 (metres; z0 = floor at the start, z1 = floor that must be reached). Doors are ignored.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var inv = System.Globalization.CultureInfo.InvariantCulture; var rows = new List<string>();
foreach ( var line in System.IO.File.ReadAllLines( dir + "inspect_stair.txt" ).Where( l => l.Trim().Length > 5 ) )
{
	var p = line.Split( ' ', StringSplitOptions.RemoveEmptyEntries ); var v = p.Skip( 1 ).Select( q => float.Parse( q, inv ) ).ToArray(); var a = new Vector3( v[0], v[1], 0 ) * U; var b = new Vector3( v[2], v[3], 0 ) * U; var d = (b - a).Normal; var side = new Vector3( -d.y, d.x, 0 );
	foreach ( var (w, h) in new[] { (15.9f, 72f), (15.9f, 66f), (14f, 72f), (12f, 72f) } )
	{
		int ok = 0, tried = 0; var stops = new Dictionary<string, int>(); float o0 = 99, o1 = -99; var hull = new BBox( new Vector3( -w, -w, 0 ), new Vector3( w, w, h ) );
		SceneTraceResult Box( Vector3 q, Vector3 r ) { var t = s.Trace.Box( hull, q, r ); var hit = t.Run(); for ( int k = 0; k < 4 && hit.Hit && hit.GameObject is not null && hit.GameObject.Components.GetAll().Any( c => c.GetType().Name == "Door" ); k++ ) { t = t.IgnoreGameObjectHierarchy( hit.GameObject ); hit = t.Run(); } return hit; }
		for ( float off = -.6f; off <= .6f; off += .02f )
		{
			var at = a + side * off * U; at.z = v[4] * U + 2; tried++; bool fail = false; string stop = null; var start = Box( at, at ); if ( start.Hit || start.StartedSolid ) continue;
			for ( float s0 = 0; s0 < (b - a).Length; s0 += 1.6f )
			{
				var n = at + d * 1.6f; bool moved = false; SceneTraceResult last = default;
				foreach ( float lift in new[] { 18f, 9f, 2f } ) { var up = Box( at, at + Vector3.Up * lift ); float real = up.Hit ? up.Distance - .1f : lift; var fw = Box( at + Vector3.Up * real, n + Vector3.Up * real ); if ( fw.Hit ) { last = fw; continue; } var dn = Box( n + Vector3.Up * real, n - Vector3.Up * 20 ); at = dn.Hit ? dn.EndPosition + Vector3.Up * .1f : n; moved = true; break; }
				if ( !moved ) { fail = true; stop = $"{last.GameObject?.Name} at {last.HitPosition / U:0.00} feet {at.z / U:0.00}"; break; }
			}
			if ( !fail && at.z / U > v[5] - .3f ) { ok++; o0 = MathF.Min( o0, off ); o1 = MathF.Max( o1, off ); } else { stop ??= $"ends at z {at.z / U:0.00}"; if ( MathF.Abs( off ) < .13f ) stops[stop] = stops.GetValueOrDefault( stop ) + 1; }
		}
		rows.Add( $"{p[0]} hull {w * 2:0}x{h}: {ok} of {tried} lines pass{(ok > 0 ? $" ({o0:0.00}..{o1:0.00})" : "")}; stopped by {string.Join( " | ", stops.OrderByDescending( q => q.Value ).Take( 3 ).Select( q => q.Value + "x " + q.Key ) )}" );
	}
}
return rows;
