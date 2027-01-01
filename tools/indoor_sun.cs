// Read-only: thin sun streaks on indoor floors (light leaks). For every room box in .build/indoor_sun_in.txt "id x0 y0 x1 y1 z" rays go from the floor to the sun along 5 lines each way, 1.5 cm apart.
// A lit run under 0.2 m is a leak, and the place where the ray leaves the building (last point with a roof overhead) says where the gap is. Writes .build/indoor_sun.txt; resumes from indoor_sun_at.txt, 40 s a run.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var inv = System.Globalization.CultureInfo.InvariantCulture; string atf = dir + "indoor_sun_at.txt";
var sun = -s.GetAllComponents<DirectionalLight>().First().WorldRotation.Forward; var L = System.IO.File.ReadAllLines( dir + "indoor_sun_in.txt" ); int n = System.IO.File.Exists( atf ) ? int.Parse( System.IO.File.ReadAllText( atf ) ) : 0, n0 = n; var rows = new List<string>(); const float C = .015f;
bool Lit( Vector3 p ) => !s.Trace.Ray( p * U, (p + sun * 60) * U ).Run().Hit;
for ( ; n < L.Length && clock.Elapsed.TotalSeconds < 40; n++ )
{
	cancellationToken.ThrowIfCancellationRequested(); var f = L[n].Split( ' ' ); var v = f.Skip( 1 ).Select( q => float.Parse( q, inv ) ).ToArray(); var ex = new Dictionary<(int, int, int), (int n, Vector3 p, Vector3 at, float w)>();
	for ( int ax = 0; ax < 2; ax++ ) for ( int g = 0; g < 5; g++ )
	{
		float a0 = ax == 0 ? v[0] : v[1], a1 = ax == 0 ? v[2] : v[3], c = MathX.Lerp( ax == 0 ? v[1] : v[0], ax == 0 ? v[3] : v[2], (g + .5f) / 5 ); int run = 0; Vector3 P( float a ) => ax == 0 ? new( a, c, v[4] + .03f ) : new( c, a, v[4] + .03f );
		for ( float a = a0; a <= a1 + C; a += C )
		{
			bool l = a <= a1 && Lit( P( a ) ); if ( l ) { run++; continue; } float w = run * C; if ( run > 0 && w < .2f )
			{
				var p = P( a - w / 2 - C / 2 ); var last = p; bool roof = false; for ( float t = .2f; t < 30; t += .05f ) { var r = p + sun * t; if ( s.Trace.Ray( r * U, (r + Vector3.Up * 30) * U ).Run().Hit ) { last = r; roof = true; } else if ( roof ) break; }
				if ( roof ) { var k = ((int)MathF.Round( last.x / 2 ), (int)MathF.Round( last.y / 2 ), (int)MathF.Round( last.z )); var o = ex.GetValueOrDefault( k ); ex[k] = (o.n + 1, p, last, MathF.Max( o.w, w )); }
			}
			run = 0;
		}
	}
	foreach ( var (k, o) in ex.OrderByDescending( q => q.Value.n ).Take( 5 ) ) rows.Add( $"{f[0]}\tstreaks {o.n} up to {o.w * 100:0} cm\tfloor {o.p:0.00}\tcomes in at {o.at:0.00}" );
}
if ( n0 == 0 ) System.IO.File.WriteAllLines( dir + "indoor_sun.txt", rows ); else System.IO.File.AppendAllLines( dir + "indoor_sun.txt", rows ); System.IO.File.WriteAllText( atf, n.ToString() ); return new { done = n, of = L.Length, sun, found = rows.Count, rows = rows.Take( 25 ), seconds = clock.Elapsed.TotalSeconds };
