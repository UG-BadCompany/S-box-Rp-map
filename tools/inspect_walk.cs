// Read-only: floods a standing player (hull 32x32x72 in, step 18 in, doors ignored) from every road and spawn point in an area, 0.2 m grid, and lists doors,
// lamps and spawn points it cannot get to, and places where it falls out of the world. Area from .build/inspect_area.txt: name x0 x1 y0 y1 (metres) [hull half width, hull height in inches], one line per area.
// Writes .build/inspect_walk_<name>.txt and the reached cells to .build/inspect_reach_<name>.csv
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" );
var results = new List<object>(); var doorSet = s.GetAllObjects( true ).Where( g => g.Components.GetAll( FindMode.EverythingInSelf ).Any( c => c.GetType().Name == "Door" ) ).ToArray(); var doorHash = new HashSet<GameObject>( doorSet.SelectMany( d => d.GetAllObjects( true ) ) ); bool IsDoor( GameObject g ) => doorHash.Contains( g );
foreach ( var line in System.IO.File.ReadAllLines( dir + "inspect_area.txt" ).Where( l => l.Trim().Length > 5 ) )
{
if ( clock.Elapsed.TotalSeconds > 45 ) { results.Add( "not started: " + line ); continue; } double began = clock.Elapsed.TotalSeconds;
var ar = line.Split( ' ', StringSplitOptions.RemoveEmptyEntries ); string name = ar[0]; var F = ar.Skip( 1 ).Select( v => float.Parse( v, System.Globalization.CultureInfo.InvariantCulture ) ).ToArray(); float x0 = F[0], x1 = F[1], y0 = F[2], y1 = F[3];
const float C = .2f; int W = (int)((x1 - x0) / C), H = (int)((y1 - y0) / C); var cells = new Dictionary<int, List<float>>(); var queue = new Queue<(int i, int j, float z)>(); var holes = new List<string>(); int count = 0; long traces = 0; bool stopped = false;
Vector3 P( int i, int j, float z ) => new( (x0 + (i + .5f) * C) * U, (y0 + (j + .5f) * C) * U, z );
float hw = F.Length > 4 ? F[4] : 15.8f, hh = F.Length > 5 ? F[5] : 71; var hull = new BBox( new Vector3( -hw, -hw, 0 ), new Vector3( hw, hw, hh ) );
SceneTraceResult Box( Vector3 a, Vector3 b )
{
	var t = s.Trace.Box( hull, a, b ); traces++; var h = t.Run();
	for ( int k = 0; k < 4 && h.Hit && h.GameObject is not null && IsDoor( h.GameObject ); k++ ) { t = t.IgnoreGameObjectHierarchy( h.GameObject ); traces++; h = t.Run(); } return h;
}
bool Add( int i, int j, float z ) { int k = j * W + i; if ( !cells.TryGetValue( k, out var l ) ) cells[k] = l = new(); foreach ( float q in l ) if ( MathF.Abs( q - z ) < 24 ) return false; l.Add( z ); queue.Enqueue( (i, j, z) ); count++; return true; }
bool Known( int i, int j, float z ) => cells.TryGetValue( j * W + i, out var l ) && l.Any( q => MathF.Abs( q - z ) < 24 );
void Seed( float x, float y, float top ) { int i = (int)((x - x0) / C), j = (int)((y - y0) / C); if ( i < 1 || j < 1 || i >= W - 1 || j >= H - 1 ) return; var h = Box( P( i, j, top * U ), P( i, j, (top - 6) * U ) ); if ( h.Hit && !h.StartedSolid ) Add( i, j, h.EndPosition.z ); }
foreach ( var q in s.GetAllComponents<SpawnPoint>() ) Seed( q.WorldPosition.x / U, q.WorldPosition.y / U, q.WorldPosition.z / U + 1 );
foreach ( var r in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir + "roads.json" ) ).RootElement.EnumerateArray() ) foreach ( var prop in r.EnumerateObject() ) if ( prop.Name.ToLower() == "pts" ) { int n = 0; foreach ( var pt in prop.Value.EnumerateArray() ) if ( n++ % 4 == 0 ) Seed( pt[0].GetSingle(), pt[1].GetSingle(), pt[2].GetSingle() + 1 ); }
int seeds = count; var step = new[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
while ( queue.Count > 0 )
{
	if ( (count & 255) == 0 ) { cancellationToken.ThrowIfCancellationRequested(); if ( clock.Elapsed.TotalSeconds - began > 25 ) { stopped = true; break; } }
	var (i, j, z) = queue.Dequeue();
	foreach ( var (dx, dy) in step )
	{
		int a = i + dx, b = j + dy; if ( a < 0 || b < 0 || a >= W || b >= H || Known( a, b, z ) ) continue;
		foreach ( float lift in new[] { 17.5f, 8f, 1f } )
		{
			var h = Box( P( i, j, z + lift ), P( a, b, z + lift ) ); if ( h.Hit ) continue;
			var d = Box( P( a, b, z + lift ), P( a, b, z - 160 ) ); if ( !d.Hit ) { var far = s.Trace.Ray( P( a, b, z ), P( a, b, z - 12000 ) ).Run(); if ( !far.Hit && holes.Count < 200 ) holes.Add( $"{P( a, b, z ) / U:0.0}" ); break; }
			if ( d.Normal.z < .68f && d.EndPosition.z < z - 20 ) break; Add( a, b, d.EndPosition.z ); break;
		}
	}
}
bool Near( Vector3 p, float r, float dz0, float dz1 ) { int i = (int)((p.x / U - x0) / C), j = (int)((p.y / U - y0) / C), n = (int)(r / C); for ( int a = -n; a <= n; a++ ) for ( int b = -n; b <= n; b++ ) { int u = i + a, v = j + b; if ( u < 0 || v < 0 || u >= W || v >= H || !cells.TryGetValue( v * W + u, out var l ) ) continue; if ( l.Any( z => z > p.z + dz0 * U && z < p.z + dz1 * U ) ) return true; } return false; }
bool In( Vector3 p ) => p.x > (x0 + 2) * U && p.x < (x1 - 2) * U && p.y > (y0 + 2) * U && p.y < (y1 - 2) * U;
string Name( GameObject g ) => $"{g.Root.Name}/{g.Parent?.Name}/{g.Name}"; var outp = new List<string>(); int dn = 0, ln = 0, dbad = 0, lbad = 0;
foreach ( var g in doorSet )
{
	var r = g.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelfAndDescendants ).FirstOrDefault(); var bb = r is not null ? r.Bounds : g.GetBounds(); var c = bb.Center.WithZ( bb.Mins.z ); if ( !In( c ) || bb.Size.z < 60 ) continue; dn++;
	bool any = Near( c, 1.2f, -.6f, .6f ); if ( !any ) { dbad++; outp.Add( $"DOOR not reached\t{Name( g )}\t{c.x / U:0.0},{c.y / U:0.0},{c.z / U:0.0}" ); }
}
foreach ( var l in s.GetAllComponents<PointLight>() ) { var p = l.WorldPosition; if ( !In( p ) ) continue; ln++; if ( !Near( p, 3f, -9f, 0 ) ) { lbad++; outp.Add( $"LAMP over no reached floor\t{Name( l.GameObject )}\t{p.x / U:0.0},{p.y / U:0.0},{p.z / U:0.0}" ); } }
foreach ( var h in holes ) outp.Add( "HOLE falls out of the world\t" + h );
System.IO.File.WriteAllLines( dir + $"inspect_walk_{name}.txt", outp );
System.IO.File.WriteAllLines( dir + $"inspect_reach_{name}.csv", cells.SelectMany( q => q.Value.Select( z => FormattableString.Invariant( $"{x0 + (q.Key % W + .5f) * C:0.0},{y0 + (q.Key / W + .5f) * C:0.0},{z / U:0.00}" ) ) ) );
results.Add( $"{name}: seeds {seeds}, cells {count}, stopped {stopped}, doors {dn} bad {dbad}, lamps {ln} bad {lbad}, holes {holes.Count}, {clock.Elapsed.TotalSeconds - began:0.0} s" );
}
return results;
