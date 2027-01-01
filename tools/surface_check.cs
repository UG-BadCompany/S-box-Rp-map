// Every upward face of every editable mesh against the ground and against each other. Read-only. Run: python sb.py cs lib.cs surface_check.cs
// Writes to .build/, one line per 6 m patch (root | position in metres | worst value | points | root/object):
//   surface_poke.txt    ground sticks out in the middle of paving, road or floor: the bare spot is closed in by the same surface. Real faults.
//   surface_margin.txt  ground covers the rim of a surface. Gravel, turf and path plates run into the ground like this on purpose (secrets.cs Patch, badlands.cs yard): only hard floors here are faults.
//   surface_edge.txt    rim hangs in the air AND somebody standing outside can look under it.
//   surface_fight.txt   two surfaces of different material or tint, both open to the sky side, less than 2 mm apart: flicker. "same" = same material and tint, only the texture may jump.
//   surface_near.txt    the same, 2 to 4 mm apart: steady from near, may flicker from far away.
// .build/surface_roots.txt may limit it to some roots, one per line; delete the file for the whole map.
// Version 2 (surface agent, 2026-12-29). Version 1 counted run-out rims as "poke", floor plates inside hollow walls as "edge" and covered faces as "fight".
clock.Restart(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var only = System.IO.File.Exists( dir + "surface_roots.txt" ) ? System.IO.File.ReadAllLines( dir + "surface_roots.txt" ).Where( q => q.Length > 0 ).ToHashSet() : null;
var skip = new HashSet<string> { "Underground Network", "Tunnels", "Caves", "Fountain Water", "Kit Display" }; var terrain = scene.Children.First( g => g.Name == "Ironvale Terrain" );
Dictionary<(string, int, int), (float worst, int n, Vector3 at, string who)> New() => new(); var poke = New(); var margin = New(); var edge = New(); var fight = New(); var near = New();
void Note( Dictionary<(string, int, int), (float worst, int n, Vector3 at, string who)> d, string root, Vector3 p, float v, string who ) { var k = (root, (int)MathF.Floor( p.x / 6 ), (int)MathF.Floor( p.y / 6 )); var o = d.GetValueOrDefault( k ); d[k] = v > o.worst ? (v, o.n + 1, p, who) : (o.worst, o.n + 1, o.at, o.who); }
var tops = new Dictionary<(int, int), List<(float z, string who, string root, string look)>>(); long topFaces = 0, points = 0; int rays = 0; bool cut = false;
bool Clear( Vector3 a, Vector3 b ) { rays++; return !scene.Trace.Ray( a * U, b * U ).Run().Hit; }
foreach ( var m in scene.GetAllComponents<MeshComponent>() )
{
	var root = m.GameObject.Root.Name; if ( skip.Contains( root ) || only is not null && !only.Contains( root ) || m.Mesh is null ) continue; if ( clock.Elapsed.TotalSeconds > 50 ) { cut = true; break; } cancellationToken.ThrowIfCancellationRequested();
	var who = root + "/" + (m.GameObject.Parent is GameObject q && q.Name != root ? q.Name + "/" : "") + m.GameObject.Name; var wt = m.WorldTransform; var cells = new Dictionary<(int, int), (bool open, float over, Vector3 at)>();
	foreach ( var f in m.Mesh.FaceHandles )
	{
		var v = m.Mesh.GetFaceVertexPositions( f, wt ).ToArray(); if ( v.Length < 3 ) continue; for ( int i = 0; i < v.Length; i++ ) v[i] /= U; var n = Vector3.Cross( v[1] - v[0], v[2] - v[0] ).Normal; if ( n.z < .82f ) continue; topFaces++; bool flank = n.z < .985f;   // sloped rims of roads and paving run into the ground on purpose
		var c = v.Aggregate( Vector3.Zero, ( a, b ) => a + b ) / v.Length; float g = Ground( c.x, c.y ); if ( c.z < g - 1.2f || c.z > g + 1.6f ) continue;   // only what lies near the ground
		var lo = v[0]; var hi = v[0]; foreach ( var p in v ) { lo = Vector3.Min( lo, p ); hi = Vector3.Max( hi, p ); } float step = MathF.Max( .5f, MathF.Max( hi.x - lo.x, hi.y - lo.y ) / 40 ); var look = (m.Mesh.GetFaceMaterial( f )?.ResourcePath ?? "none") + m.Color.ToString();
		for ( float y = MathF.Ceiling( lo.y / step ) * step; y <= hi.y; y += step ) for ( float x = MathF.Ceiling( lo.x / step ) * step; x <= hi.x; x += step )
		{
			bool inside = true; for ( int i = 0; i < v.Length && inside; i++ ) { var a = v[i]; var b = v[(i + 1) % v.Length]; if ( (b.x - a.x) * (y - a.y) - (b.y - a.y) * (x - a.x) < -.001f ) inside = false; } if ( !inside ) continue; points++;
			float z = c.z - (n.x * (x - c.x) + n.y * (y - c.y)) / n.z, over = Ground( x, y ) - z; var at = new Vector3( x, y, z ); var key = ((int)MathF.Round( x * 2 ), (int)MathF.Round( y * 2 ));
			bool bare = false; if ( !flank && over > .012f && over < 1.2f ) { rays++; var t = scene.Trace.Ray( (at + Vector3.Up * (over + .35f)) * U, (at - Vector3.Up * .1f) * U ).Run(); bare = t.Hit && t.GameObject == terrain; }
			if ( bare ) { if ( !cells.TryGetValue( key, out var o ) || o.over < over ) cells[key] = (false, over, at); } else if ( !cells.ContainsKey( key ) ) cells[key] = (true, 0, at);
			if ( !tops.TryGetValue( key, out var l ) ) tops[key] = l = new();
			foreach ( var (oz, ow, or, ol) in l ) { float d = MathF.Abs( oz - z ); if ( d >= .004f || ow == who || (ol == look && d < .0002f && or == root) ) continue; if ( !Clear( new Vector3( x, y, MathF.Max( z, oz ) + .6f ), new Vector3( x, y, MathF.Max( z, oz ) + .006f ) ) ) continue; Note( d < .002f ? fight : near, root, at, d + .0001f, (ol == look ? "same: " : "") + who + "  with  " + ow ); }
			l.Add( (z, who, root, look) );
		}
		for ( int i = 0; i < v.Length; i++ )   // rim: stand 12 cm outside, a little lower than the edge, and look in under it
		{
			var a = v[i]; var b = v[(i + 1) % v.Length]; float len = (b - a).Length; if ( len < .35f ) continue; var o = new Vector3( b.y - a.y, a.x - b.x ).Normal; var mid = (a + b) / 2; var outside = mid + o * .12f; float drop = mid.z - Ground( outside.x, outside.y ); if ( drop < .09f || drop > 1.6f || who.Contains( "rope" ) || who.Contains( "water" ) || (hi.x - lo.x) * (hi.y - lo.y) < 1.2f ) continue;   // cords, water discs and table tops are not floors
			var beside = scene.Trace.Ray( (outside + Vector3.Up * .25f) * U, (outside - Vector3.Up * .07f) * U ).Run(); rays++; if ( beside.Hit ) continue;   // something else goes on at this height
			var eye = outside - Vector3.Up * MathF.Min( .05f, drop / 2 ); if ( !Clear( eye, eye - o * .6f ) ) continue;
			var side = new Vector3( -o.y, o.x, 0 ); bool seen = false; foreach ( var (far, off, up) in new[] { (2.5f, 0f, 1.6f), (2.5f, 1.2f, 1.6f), (2.5f, -1.2f, 1.6f), (1.2f, 0f, .9f), (5f, 0f, 1.6f) } ) { var from = mid + o * far + side * off; from.z = Ground( from.x, from.y ) + up; if ( Clear( from, eye ) && Clear( eye, from ) ) { seen = true; break; } } if ( seen ) Note( edge, root, mid, drop, who );   // faces are one-sided: look both ways
		}
	}
	// bare spots of this surface: closed in by it (fault) or running out over its rim (margin)
	var done = new HashSet<(int, int)>(); foreach ( var (k0, c0) in cells )
	{
		if ( c0.open || done.Contains( k0 ) ) continue; var spot = new List<(int, int)>(); var todo = new Queue<(int, int)>(); todo.Enqueue( k0 ); done.Add( k0 ); int rim = 0, shut = 0;
		while ( todo.Count > 0 ) { var k = todo.Dequeue(); spot.Add( k ); foreach ( var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) } ) { var w = (k.Item1 + dx, k.Item2 + dy); if ( !cells.TryGetValue( w, out var cw ) ) { rim++; continue; } if ( cw.open ) { shut++; continue; } if ( done.Add( w ) ) todo.Enqueue( w ); } }
		foreach ( var k in spot ) Note( rim > shut * .25f ? margin : poke, root, cells[k].at, cells[k].over, who );
	}
}
void Out( string file, Dictionary<(string, int, int), (float worst, int n, Vector3 at, string who)> d, string unit, float k ) => System.IO.File.WriteAllLines( dir + file, d.OrderByDescending( q => q.Value.n * MathF.Min( q.Value.worst, .3f ) ).Select( q => $"{q.Key.Item1} | {q.Value.at.x:0.0},{q.Value.at.y:0.0},{q.Value.at.z:0.00} | {q.Value.worst * k:0.0} {unit} | {q.Value.n} points | {q.Value.who}" ) );
Out( "surface_poke.txt", poke, "cm", 100 ); Out( "surface_margin.txt", margin, "cm", 100 ); Out( "surface_edge.txt", edge, "cm", 100 ); Out( "surface_fight.txt", fight, "mm", 1000 ); Out( "surface_near.txt", near, "mm", 1000 );
var all = new[] { poke, margin, edge, fight, near }; var roots = all.SelectMany( d => d.Keys.Select( k => k.Item1 ) ).Distinct().OrderBy( q => q );
return new { stoppedEarly = cut, topFaces, points, rays, seconds = clock.Elapsed.TotalSeconds, columns = "poke / margin / edge / fight / near", total = string.Join( " / ", all.Select( d => d.Count ) ), byRoot = roots.Select( r => $"{r}: " + string.Join( " / ", all.Select( d => d.Keys.Count( k => k.Item1 == r ) ) ) ).ToArray() };
