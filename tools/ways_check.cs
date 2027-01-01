// Drives a box of car width (2.0 wide, 1.3 high, held .5 m over the ground) along every road and trail of roads.json and along the ways that area scripts lay up to a road, and lists what stands in it. Read-only.
// Run: python sb.py cs lib.cs ways_check.cs      .build/ways_from.txt: route to start with (after "stopped for time")
var dir0 = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir0 + "roads.json" ) ); var o = new List<string>();
var routes = doc.RootElement.EnumerateArray().Select( e => { System.Text.Json.JsonElement G( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value; return (id: G( "id" ).GetString(), half: G( "half" ).GetSingle(), pts: G( "pts" ).EnumerateArray().Select( a => { var v = a.EnumerateArray().Select( x => x.GetSingle() ).ToArray(); return new Vector3( v[0], v[1], v[2] ); } ).ToArray()); } ).ToList();
void Way( string id, params float[] q ) { var p = new List<Vector3>(); for ( int i = 0; i + 3 < q.Length; i += 2 ) { var a = new Vector3( q[i], q[i + 1], 0 ); var b = new Vector3( q[i + 2], q[i + 3], 0 ); int n = Math.Max( 1, (int)((b - a).Length / 2) ); for ( int k = 0; k <= n; k++ ) { var c = Vector3.Lerp( a, b, k / (float)n ); p.Add( c.WithZ( Ground( c.x, c.y ) ) ); } } routes.Add( (id, 1.3f, p.ToArray()) ); }
foreach ( var l in System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/ways_extra.txt" ) ) ) { var c = l.Split( '#' )[0].Split( ' ', StringSplitOptions.RemoveEmptyEntries ); if ( c.Length > 4 ) Way( c[0], c.Skip( 1 ).Select( v => float.Parse( v, System.Globalization.CultureInfo.InvariantCulture ) ).ToArray() ); }
var from = System.IO.File.Exists( dir0 + "ways_from.txt" ) ? System.IO.File.ReadAllText( dir0 + "ways_from.txt" ).Trim() : ""; bool on = from == ""; int steps = 0;
foreach ( var r in routes )
{
	if ( r.id == from ) on = true; if ( !on ) continue; if ( clock.Elapsed.TotalSeconds > 22 ) { o.Add( "stopped for time before " + r.id ); break; } cancellationToken.ThrowIfCancellationRequested(); if ( r.half < 1.2f ) continue; var seen = new Dictionary<string, (int n, Vector3 at)>();
	var lanes = r.id.StartsWith( "t_" ) || r.half < 2 ? new[] { 0f } : new[] { -r.half / 2, r.half / 2 };   // trails in the middle, roads in both lanes
	foreach ( float off in lanes ) for ( int k = 0; k + 1 < r.pts.Length; k++ )
	{
		var a = r.pts[k]; var b = r.pts[k + 1]; var d = (b - a).WithZ( 0 ); if ( d.Length < .05f ) continue; var t = d.Normal; var s = new Vector3( -t.y, t.x, 0 ) * off; steps++; float half = .65f, climb = MathF.Abs( b.z - a.z ) / d.Length;
		var box = new BBox( new Vector3( -.6f, -1f, -half ) * U, new Vector3( .6f, 1f, half ) * U ); float up = half + .5f + climb * .6f; var tr = scene.Trace.Box( box, (a + s + Vector3.Up * up) * U, (b + s + Vector3.Up * up) * U ).Rotated( Rotation.FromYaw( MathF.Atan2( t.y, t.x ) * 57.29578f ) ).Run();
		if ( !tr.Hit && !tr.StartedSolid ) continue; if ( tr.GameObject is null || tr.Component is Terrain ) { var e0 = seen.GetValueOrDefault( "GROUND" ); seen["GROUND"] = (e0.n + 1, e0.n == 0 ? a + s : e0.at); continue; }
		if ( tr.GameObject.Name.EndsWith( " surface" ) || tr.GameObject.Name.EndsWith( " mouth" ) ) continue; var key = $"{tr.GameObject.Root.Name}/{tr.GameObject.Parent?.Name}/{tr.GameObject.Name}"; var e = seen.GetValueOrDefault( key ); seen[key] = (e.n + 1, e.n == 0 ? a + s : e.at);
	}
	o.Add( $"{r.id}: {(seen.Count == 0 ? "free" : string.Join( "; ", seen.OrderByDescending( q => q.Value.n ).Take( 14 ).Select( q => $"{q.Key} {q.Value.n}x first {q.Value.at:0.0}" ) ))}" );
}
o.Insert( 0, $"{steps} steps, {clock.Elapsed.TotalSeconds:0} s" ); return string.Join( "\n", o );
