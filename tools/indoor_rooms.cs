// Read-only: every roofed floor cell (0.5 m grid) near an indoor prop or a door, for the room list in indoor_rooms.py. Models are ignored, only building meshes and terrain count.
// In: .build/indoor_columns.txt "ix iy ztop zbottom" (cells of 0.5 m, metres). Out: .build/indoor_cells.txt "ix iy z core height enclosure owner". Resumes from .build/indoor_rooms_at.txt, 45 s a run.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var inv = System.Globalization.CultureInfo.InvariantCulture; string atFile = dir + "indoor_rooms_at.txt";
int start = System.IO.File.Exists( atFile ) ? int.Parse( System.IO.File.ReadAllText( atFile ) ) : 0; var L = System.IO.File.ReadAllLines( dir + "indoor_columns.txt" ); var o = new System.Text.StringBuilder(); int n = start, cells = 0;
SceneTraceResult Wall( Vector3 a, Vector3 b ) { var t = s.Trace.Ray( a * U, b * U ); var h = t.Run(); for ( int k = 0; k < 8 && h.Hit && h.Component is not MeshComponent && h.Component is not Terrain && h.GameObject is not null; k++ ) { t = t.IgnoreGameObjectHierarchy( h.GameObject ); h = t.Run(); } return h; }
var dirs = Enumerable.Range( 0, 8 ).Select( k => new Vector3( MathF.Cos( k * MathF.PI / 4 ), MathF.Sin( k * MathF.PI / 4 ), 0 ) ).ToArray();
for ( ; n < L.Length && clock.Elapsed.TotalSeconds < 45; n++ )
{
	if ( (n & 127) == 0 ) cancellationToken.ThrowIfCancellationRequested(); var f = L[n].Split( ' ' ); int ix = int.Parse( f[0] ), iy = int.Parse( f[1] ); float top = float.Parse( f[2], inv ), bot = float.Parse( f[3], inv ); float x = ix * .5f + .013f, y = iy * .5f + .017f, last = 1e9f;
	for ( int g = 0; g < 40 && top > bot; g++ )
	{
		var h = Wall( new( x, y, top ), new( x, y, bot ) ); if ( !h.Hit ) break; float z = h.EndPosition.z / U; top = z - .04f; if ( h.Normal.z < .7f || last - z < .03f ) continue; last = z;
		var up = Wall( new( x, y, z + .1f ), new( x, y, z + 16 ) ); if ( !up.Hit ) continue; float high = up.Distance / U + .1f; if ( high < 1.95f ) continue; var c = new Vector3( x, y, z + 1.15f ); int core = 1, encl = 0;
		foreach ( var d in dirs ) { if ( Wall( c, c + d * .6f ).Hit || Wall( c + d * .6f, c ).Hit ) core = 0; if ( Wall( c, c + d * 18 ).Hit ) encl++; }
		var q = h.GameObject; string own = h.Component is Terrain ? "Terrain" : q.Name; if ( q.Parent is not null && q.Parent != s && h.Component is not Terrain ) { var p = q; while ( p.Parent is not null && p.Parent != s && p.Parent.Parent is not null && p.Parent.Parent != s ) p = p.Parent; own = q.Root.Name + "/" + p.Name; }
		o.AppendLine( string.Create( inv, $"{ix} {iy} {z:0.00} {core} {high:0.0} {encl} {own}" ) ); cells++;
	}
}
if ( start == 0 ) System.IO.File.WriteAllText( dir + "indoor_cells.txt", o.ToString() ); else System.IO.File.AppendAllText( dir + "indoor_cells.txt", o.ToString() ); System.IO.File.WriteAllText( atFile, n.ToString() ); return new { done = n, of = L.Length, cells, seconds = clock.Elapsed.TotalSeconds };
