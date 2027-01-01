// Read-only: light slits. From the camera places of all rooms (.build/indoor_slit_in.txt: "id x y z floor") rays fan out level at 0.6, 1.5 and 2.3 m, 0.05 degrees apart. A run narrower than 5 cm between two building faces
// at about the same distance, through which the ray goes at least 0.4 m farther, is a slit. Writes .build/indoor_slits.txt. Resumes from .build/indoor_slits_at.txt, 45 s a run.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var inv = System.Globalization.CultureInfo.InvariantCulture; string atFile = dir + "indoor_slits_at.txt";
int start = System.IO.File.Exists( atFile ) ? int.Parse( System.IO.File.ReadAllText( atFile ) ) : 0; var L = System.IO.File.ReadAllLines( dir + "indoor_slit_in.txt" ); var o = new List<string>(); int n = start; const int N = 7200; var D = new float[N]; var M = new bool[N]; var P = new Vector3[N]; var G = new string[N]; var R = new Vector3[N];
for ( ; n < L.Length && clock.Elapsed.TotalSeconds < 45; n++ )
{
	if ( (n & 3) == 0 ) cancellationToken.ThrowIfCancellationRequested(); var f = L[n].Split( ' ' ); float x = float.Parse( f[1], inv ), y = float.Parse( f[2], inv ), fl = float.Parse( f[4], inv );
	foreach ( float up in new[] { .6f, 1.5f, 2.3f } )
	{
		var c = new Vector3( x, y, fl + up ) * U; for ( int i = 0; i < N; i++ ) { float a = i * MathF.Tau / N; var h = s.Trace.Ray( c, c + new Vector3( MathF.Cos( a ), MathF.Sin( a ), 0 ) * 40 * U ).Run(); D[i] = h.Hit ? h.Distance / U : 40; M[i] = h.Hit && h.Component is MeshComponent; R[i] = h.Normal; P[i] = h.Hit ? h.EndPosition / U : c / U; G[i] = h.Hit ? h.GameObject?.Root.Name + "/" + h.GameObject?.Name : "open air"; }
		if ( up == 1.5f ) for ( int i = 0; i < N; i++ )
		{	// strip: the last few centimetres of a wall before a corner belong to another part (the end of a door casing that pokes through from the next room)
			int p = (i + N - 1) % N; if ( !M[p] || !M[i] || G[i] == G[p] || Vector3.Dot( R[i], R[p] ) < .99f || MathF.Abs( Vector3.Dot( P[i] - P[p], R[p] ) ) > .004f ) continue; int k = 1; while ( k < 30 && G[(i + k) % N] == G[i] && Vector3.Dot( R[(i + k) % N], R[i] ) > .99f ) k++; int q = (i + k) % N; if ( k >= 30 || !M[q] ) continue; float wide = (P[(q + N - 1) % N] - P[p]).Length; if ( wide > .045f || (P[q] - P[p]).Length > .08f ) continue;
			o.Add( string.Create( inv, $"{f[0]}\t{P[p].x:0.00},{P[p].y:0.00},{P[p].z:0.00}\tSTRIP {wide * 100:0.0} cm\tof {G[i]} n({R[i].x:0},{R[i].y:0})\tbetween {G[p]} and {G[q]}\trays {k} dist {D[p]:0.0}" ) );
		}
		for ( int i = 0; i < N; i++ )
		{
			int p = (i + N - 1) % N; if ( !M[p] || D[i] < D[p] + .4f ) continue; int k = 1; while ( k < 24 && D[(i + k) % N] > D[p] + .4f ) k++; int q = (i + k) % N; if ( k >= 24 || !M[q] || MathF.Abs( D[q] - D[p] ) > .35f ) continue; float wide = (P[q] - P[p]).Length; if ( wide > .05f + D[p] * .0018f ) continue;
			o.Add( string.Create( inv, $"{f[0]}\t{P[p].x:0.00},{P[p].y:0.00},{P[p].z:0.00}\twide {wide * 100:0.0} cm\tbehind {D[i] - D[p]:0.0} m {G[(i + k / 2) % N]}\tbetween {G[p]} and {G[q]}\trays {k} dist {D[p]:0.0}" ) );
		}
	}
}
if ( start == 0 ) System.IO.File.WriteAllLines( dir + "indoor_slits.txt", o ); else System.IO.File.AppendAllLines( dir + "indoor_slits.txt", o ); System.IO.File.WriteAllText( atFile, n.ToString() ); return new { done = n, of = L.Length, found = o.Count, seconds = clock.Elapsed.TotalSeconds };
