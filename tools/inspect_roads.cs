// Read-only: cross-sections of every road each 2.5 m: ground showing through the carriageway, steps in it, things standing on it, deep drops right at its edge,
// headroom under 4.2 m. Writes .build/inspect_roads.txt. Trails (ids t_) are left out.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var outp = new List<string>(); var counts = new Dictionary<string, int>(); int sections = 0;
foreach ( var r in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir + "roads.json" ) ).RootElement.EnumerateArray() )
{
	string id = r.GetProperty( "id" ).GetString(); if ( id.StartsWith( "t_" ) ) continue; float half = r.GetProperty( "half" ).GetSingle(); var pts = r.GetProperty( "pts" ).EnumerateArray().Select( q => q.EnumerateArray().Select( v => v.GetSingle() ).ToArray() ).ToArray(); if ( clock.Elapsed.TotalSeconds > 50 ) { outp.Add( "not reached: " + id ); continue; }
	for ( int i = 1; i + 1 < pts.Length; i++ )
	{
		if ( (i & 63) == 0 ) cancellationToken.ThrowIfCancellationRequested(); sections++; var p = new Vector3( pts[i][0], pts[i][1], pts[i][2] ); var d = new Vector3( pts[i + 1][0] - pts[i - 1][0], pts[i + 1][1] - pts[i - 1][1], 0 ).Normal; var side = new Vector3( -d.y, d.x, 0 ); float last = float.NaN; string lastName = "";
		void Say( string kind, float off, string more ) { var q = p + side * off; counts[id + " " + kind] = counts.GetValueOrDefault( id + " " + kind ) + 1; outp.Add( $"{id}\t{kind}\t{q.x:0.0},{q.y:0.0},{q.z:0.00}\toff {off:0.0} of {half:0.0}\t{more}" ); }
		for ( float off = -half - 1.5f; off <= half + 1.5f; off += .25f )
		{
			var q = p + side * off; bool inside = MathF.Abs( off ) < half - .4f; var h = s.Trace.Ray( (q + Vector3.Up * 2.2f) * U, (q - Vector3.Up * 6) * U ).Run(); if ( !h.Hit ) { Say( "nothing under", off, "" ); last = float.NaN; continue; }
			float z = h.EndPosition.z / U; string name = $"{h.GameObject.Root.Name}/{h.GameObject.Name}"; bool ground = h.Component is Terrain;
			if ( inside )
			{
				if ( ground ) Say( "terrain in the carriageway", off, $"{(z - p.z) * 100:0} cm against the road line" ); else if ( z > p.z + .35f ) Say( "object on the carriageway", off, $"{name} {z - p.z:0.00} m high" );
				else if ( !float.IsNaN( last ) && MathF.Abs( z - last ) > .05f && MathF.Abs( z - last ) < .35f ) Say( "step in the carriageway", off, $"{(z - last) * 100:0} cm, {lastName} to {name}" );
				if ( MathF.Abs( off ) < .2f ) { var u = s.Trace.Ray( (q + Vector3.Up * 2.2f) * U, (q + Vector3.Up * 4.2f) * U ).Run(); if ( u.Hit ) Say( "low headroom", off, $"{(u.EndPosition.z / U - z):0.0} m under {u.GameObject?.Root.Name}/{u.GameObject?.Name}" ); }
			}
			else if ( !float.IsNaN( last ) && z < last - .4f && MathF.Abs( off ) < half + 1 && off > 0 ) Say( "drop at the edge", off, $"{last - z:0.00} m, {lastName} to {name}" );
			last = z; lastName = name;
		}
	}
}
System.IO.File.WriteAllLines( dir + "inspect_roads.txt", outp ); return new { sections, counts = counts.OrderByDescending( c => c.Value ).ToDictionary( c => c.Key, c => c.Value ), seconds = clock.Elapsed.TotalSeconds };
