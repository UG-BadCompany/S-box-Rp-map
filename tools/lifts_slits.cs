// Can one look out of a lift past its doors? Rays from eye heights inside every cab, in all directions, at every floor, doors shut and open, against what is DRAWN (front faces only, as the game does).
// The cab and leaves are moved for the test and put back. Changes nothing. Run: python sb.py cs lib.cs lifts_slits.cs     .build/lifts_slits.txt: part of a lift name = only those, empty = all. A ray against drawn meshes takes 2 ms: about 0.7 s a floor, so do not raise the numbers.
// slit = with the doors shut the ray ends in front of the shaft (in the lobby), in another room, or nowhere. With the doors open only rays beside the opening count.
var pick = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/lifts_slits.txt" ); var want = System.IO.File.Exists( pick ) ? System.IO.File.ReadAllText( pick ).Trim() : "";
var top = scene.Children.First( g => g.Name == "Elevators" ); var o = new List<string>(); int all = 0, slits = 0;
SceneTraceResult Look( Vector3 a, Vector3 b ) => scene.Trace.Ray( a, b ).UsePhysicsWorld( false ).UseRenderMeshes( true, false ).Run();
foreach ( var lift in top.Children.Where( q => q.Name.StartsWith( "Lift " ) && (want == "" || want.Split( '|' ).Any( w => q.Name.Contains( w ) )) ) )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( clock.Elapsed.TotalSeconds > 25 ) { o.Add( "STOPPED for time before " + lift.Name ); break; }
	var f = lift.WorldTransform; GameObject Kid( string n ) => lift.Children.FirstOrDefault( q => q.Name == n ); int n = 0; while ( Kid( $"L{n}" ) is not null ) n++; bool goods = Kid( "CabL" ) is null; var keep = lift.Children.ToDictionary( g => g, g => g.WorldPosition ); var lines = new Dictionary<string, (int n, string first)>(); int rays = 0, bad = 0;
	Vector3 L( GameObject g ) => f.PointToLocal( keep[g] ) / U; void To( GameObject g, Vector3 p ) => g.WorldPosition = f.PointToWorld( p * U ); float Lev( int i ) => L( Kid( $"L{i}" ) ).z; float slide = goods ? 2.54f : .54f;
	var floors = Enumerable.Range( 0, n ).ToArray();
	try
	{
		foreach ( int i in floors ) foreach ( bool open in new[] { false, true } )
		{
			float z = Lev( i ), s = open ? slide : 0; To( Kid( "Cab" ), new Vector3( 0, 0, z ) );
			if ( goods ) { To( Kid( $"L{i}" ), L( Kid( $"L{i}" ) ).WithZ( z + s ) ); To( Kid( $"R{i}" ), L( Kid( $"R{i}" ) ).WithZ( z + 1.27f + s / 2 ) ); }
			else foreach ( var (a, b) in new[] { ("CabL", "CabR"), ($"L{i}", $"R{i}") } ) { To( Kid( a ), L( Kid( a ) ).WithZ( z ) + new Vector3( -s, 0, 0 ) ); To( Kid( b ), L( Kid( b ) ).WithZ( z ) + new Vector3( s, 0, 0 ) ); }
			float hx = goods ? 1.5f : .55f, hz = goods ? 2.5f : 2.15f, y1 = goods ? 3.0f : 1.8f, w = goods ? 1.45f : .85f;
			foreach ( var (ex, ey, ez) in new[] { (-w, .45f, 1.6f), (w * .6f, .9f, 1.6f), (0f, y1, 1.6f), (w, .5f, 1.1f), (-w * .5f, 1.3f, 1.75f) } )
			{
				var eye = new Vector3( ex, ey, z + ez );
				void Ray( Vector3 aim, string what )
				{
					rays++; var d = (aim - eye).Normal; var r = Look( f.PointToWorld( eye * U ), f.PointToWorld( (eye + d * 7) * U ) ); var p = r.Hit ? f.PointToLocal( r.HitPosition ) / U : eye + d * 7; bool ours = r.Hit && r.GameObject.Root == top;
					if ( ours ) return; bool inShaft = r.Hit && p.y > (goods ? -.30f : -.02f) && MathF.Abs( p.x ) < (goods ? 2.45f : 1.45f) && p.y < (goods ? 4f : 2.6f); if ( inShaft ) return;
					if ( goods ) { float t = (0 - eye.y) / d.y; var q = eye + d * t; if ( d.y < 0 && MathF.Abs( q.x ) < hx + .02f && q.z - z > -.05f && q.z - z < hz + .05f ) return; }   // a barred gate: one looks through it into the lobby
					else if ( open && d.y < 0 ) { float t = (-.10f - eye.y) / d.y; var q = eye + d * t; if ( MathF.Abs( q.x ) < hx && q.z - z > -.02f && q.z - z < hz ) return; }
					bad++; var key = $"floor {i} {(open ? "open" : "shut")} {what}"; var e = lines.GetValueOrDefault( key ); lines[key] = (e.n + 1, e.first ?? $"eye {ex:0.00},{ey:0.00},{ez:0.0} aim {aim.x:0.000},{aim.y:0.000},{aim.z - z:0.00} sees {(r.Hit ? r.GameObject.Root.Name + "/" + r.GameObject.Name : "nothing")} at {p.x:0.00},{p.y:0.00},{p.z - z:0.00}");
				}
				// fine rows of points over the edges of the doorway, in the plane of the leaves, then a coarse ball for walls, ceiling and floor
				foreach ( int k in new[] { -1, 1 } ) for ( int j = 0; j < 7; j++ ) foreach ( float zz in new[] { .4f, 1.7f } ) Ray( new Vector3( k * (hx - .012f + j * .012f), .07f, z + zz ), "side" );
				for ( int j = 0; j < 5; j++ ) foreach ( float x in new[] { -.6f, .6f } ) { Ray( new Vector3( x * hx, .07f, z + hz - .012f + j * .012f ), "head" ); Ray( new Vector3( x * hx, .07f, z + .0005f + j * .001f ), "foot" ); }
				for ( int a = 0; a < 12; a++ ) foreach ( float el in new[] { -40f, 5f, 45f } ) { float c = MathF.Cos( el / 57.3f ); Ray( eye + new Vector3( MathF.Cos( a * 30 / 57.3f ) * c, MathF.Sin( a * 30 / 57.3f ) * c, MathF.Sin( el / 57.3f ) ), "around" ); }
			}
			foreach ( var (g, p) in keep ) g.WorldPosition = p;
		}
	}
	finally { foreach ( var (g, p) in keep ) g.WorldPosition = p; }
	all += rays; slits += bad; o.Add( $"{lift.Name}: {floors.Length} floors tried of {n}, {rays} rays, {bad} look out" ); foreach ( var (k, v) in lines.Take( 10 ) ) o.Add( $"   {k}: {v.n} rays, first {v.first}" );
}
o.Insert( 0, $"{all} rays, {slits} look out" ); return string.Join( "\n", o );
