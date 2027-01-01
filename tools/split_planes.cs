// Ends flicker: where two mesh faces of different material or colour lie in one plane, face the same way, overlap and can be seen, the smaller one is
// moved 4 mm out along its normal; faces 1.3 to 2.1 mm apart end 5 mm apart where they overlap by more than 0.05 m2 (30 Dec). Safe to repeat (a moved face is no longer in the plane). Run after every area script and fill_gaps.cs, before a save for a bake:
//   python sb.py cs split_planes.cs      again until "next" equals "of" (about 35 s a run; it goes on from .build/split_planes_at.txt, and starts anew when it was through)
// Roads, terrain and root "Block" are left alone. "dry" in .build/split_planes_mode.txt only counts.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f, TILE = 120 * U, OUT = .16f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" );
bool dry = System.IO.File.Exists( dir + "split_planes_mode.txt" ) && System.IO.File.ReadAllText( dir + "split_planes_mode.txt" ).Contains( "dry" );
var skip = new HashSet<string> { "Road Network", "Environment", "Block" };
var meshes = s.GetAllComponents<MeshComponent>().Where( m => m.Mesh is not null && m.Model is not null && !skip.Contains( m.GameObject.Root.Name ) ).Select( m => (m, c: m.Model.Bounds.Transform( m.WorldTransform ).Center) ).ToArray();
var tiles = meshes.GroupBy( q => ((int)MathF.Floor( q.c.x / TILE ), (int)MathF.Floor( q.c.y / TILE )) ).ToDictionary( g => g.Key, g => g.Select( q => q.m ).ToArray() );
// each round looks at a tile together with its next neighbours, so that seams between tiles are seen as well
var keys = tiles.Keys.OrderBy( k => k.Item1 ).ThenBy( k => k.Item2 ).ToArray(); string atFile = dir + "split_planes_at.txt"; int at = System.IO.File.Exists( atFile ) ? int.Parse( System.IO.File.ReadAllText( atFile ) ) : 0; if ( at >= keys.Length ) at = 0;
int moved = 0, pairs = 0; float area2 = 0; var byRoot = new SortedDictionary<string, int>();
Vector2[] Clip( Vector2[] a, Vector2[] b )
{
	float ar = 0; for ( int i = 0; i < b.Length; i++ ) { var p = b[i]; var q = b[(i + 1) % b.Length]; ar += p.x * q.y - q.x * p.y; } var cl = ar < 0 ? b.Reverse().ToArray() : b; var o = a.ToList();
	for ( int i = 0; i < cl.Length && o.Count > 0; i++ )
	{
		var p = cl[i]; var q = cl[(i + 1) % cl.Length]; float Sd( Vector2 v ) => (q.x - p.x) * (v.y - p.y) - (q.y - p.y) * (v.x - p.x); var n = new List<Vector2>();
		for ( int k = 0; k < o.Count; k++ ) { var u = o[k]; var w = o[(k + 1) % o.Count]; float su = Sd( u ), sw = Sd( w ); if ( su >= 0 ) n.Add( u ); if ( su >= 0 != sw >= 0 ) n.Add( u + (w - u) * (su / (su - sw)) ); } o = n;
	}
	return o.ToArray();
}
for ( ; at < keys.Length && clock.Elapsed.TotalSeconds < 32; at++ )
{
	var (tx, ty) = keys[at]; var mine = new List<MeshComponent>(); foreach ( var k in new[] { (tx, ty), (tx + 1, ty), (tx, ty + 1), (tx + 1, ty + 1), (tx + 1, ty - 1) } ) if ( tiles.TryGetValue( k, out var l ) ) mine.AddRange( l );
	var list = new List<(int mesh, HalfEdgeMesh.FaceHandle f, string mat, Vector3[] p, Vector3 n, float d, float area)>(); var bucket = new Dictionary<(int, int, int, int), List<int>>();
	for ( int mi = 0; mi < mine.Count; mi++ )
	{
		cancellationToken.ThrowIfCancellationRequested(); var m = mine[mi]; var x = m.WorldTransform; var mesh = m.Mesh;
		foreach ( var f in mesh.FaceHandles )
		{
			var p = mesh.GetFaceVertexPositions( f, x ).ToArray(); if ( p.Length < 3 ) continue; var nn = Vector3.Zero; for ( int i = 1; i + 1 < p.Length; i++ ) nn += Vector3.Cross( p[i] - p[0], p[i + 1] - p[0] ); float area = nn.Length / 2; if ( area < 4 ) continue; var n = nn.Normal; float d = Vector3.Dot( n, p[0] );
			int id = list.Count; list.Add( (mi, f, mesh.GetFaceMaterial( f )?.ResourcePath ?? "none", p, n, d, area) ); var key = ((int)MathF.Round( n.x * 50 ), (int)MathF.Round( n.y * 50 ), (int)MathF.Round( n.z * 50 ), (int)MathF.Floor( d / .16f )); if ( !bucket.TryGetValue( key, out var l ) ) bucket[key] = l = new(); l.Add( id );
		}
	}
	var touch = new Dictionary<int, List<int>>(); var ahead = new Dictionary<(int, int), float>();   // ahead[(a, b)]: how far b lies in front of a, inches
	float Step( float front ) => MathF.Abs( front ) <= .05f ? OUT : MathF.Max( OUT, front + .2f );   // nearly one plane: as always; otherwise to 5 mm in front of the other face
	void Pair( int a, int b )
	{
		var A = list[a]; var B = list[b]; float front = Vector3.Dot( A.n, B.p[0] - A.p[0] ); if ( MathF.Abs( front ) > .083f || Vector3.Dot( A.n, B.n ) < .9998f || A.mat == B.mat && mine[A.mesh].Color == mine[B.mesh].Color ) return;
		var ex = Vector3.Cross( A.n, MathF.Abs( A.n.z ) < .9f ? Vector3.Up : Vector3.Forward ).Normal; var ey = Vector3.Cross( A.n, ex ); var o0 = A.p[0]; Vector2 T( Vector3 v ) => new( Vector3.Dot( v - o0, ex ), Vector3.Dot( v - o0, ey ) ); var c = Clip( A.p.Select( T ).ToArray(), B.p.Select( T ).ToArray() ); if ( c.Length < 3 ) return;
		float s2 = 0; var mid = Vector2.Zero; for ( int i = 0; i < c.Length; i++ ) { var p = c[i]; var q = c[(i + 1) % c.Length]; s2 += p.x * q.y - q.x * p.y; mid += p; } float area = MathF.Abs( s2 ) / 2; if ( area < (MathF.Abs( front ) > .05f ? 80 : 5) ) return; mid /= c.Length;   // strips under 0.05 m2 that stand 2 mm proud (cupboard handles) are steady: left alone
		// can it be seen? the middle, and halfway to the corners
		bool open = false; foreach ( var t in c.Select( v => (v + mid) / 2 ).Prepend( mid ).Take( 5 ) ) { var w = o0 + ex * t.x + ey * t.y; var r = s.Trace.Ray( w + A.n * .12f, w + A.n * 14f ).UseRenderMeshes( true ).Run(); if ( !r.Hit || r.Distance > 1.5f ) { open = true; break; } } if ( !open ) return;
		pairs++; area2 += area / U / U; ahead[(a, b)] = front; ahead[(b, a)] = -front; if ( !touch.TryGetValue( a, out var la ) ) touch[a] = la = new(); la.Add( b ); if ( !touch.TryGetValue( b, out var lb ) ) touch[b] = lb = new(); lb.Add( a );
	}
	foreach ( var kv in bucket )
	{
		cancellationToken.ThrowIfCancellationRequested(); var a = kv.Value; bucket.TryGetValue( (kv.Key.Item1, kv.Key.Item2, kv.Key.Item3, kv.Key.Item4 + 1), out var b ); if ( a.Count + (b?.Count ?? 0) < 2 ) continue;
		var nrm = list[a[0]].n; bool byY = MathF.Abs( nrm.x ) > .7f, flat = MathF.Abs( nrm.z ) > .7f;
		var e = a.Select( i => (i, own: true) ).Concat( (b ?? new()).Select( i => (i, own: false) ) ).Select( q => { var p = list[q.i].p; return (q.i, q.own, lo: p.Min( v => byY ? v.y : v.x ), hi: p.Max( v => byY ? v.y : v.x ), lz: p.Min( v => flat ? v.y : v.z ), hz: p.Max( v => flat ? v.y : v.z )); } ).OrderBy( q => q.lo ).ToArray();
		for ( int i = 0; i < e.Length; i++ ) for ( int j = i + 1; j < e.Length && e[j].lo < e[i].hi - .2f; j++ ) if ( (e[i].own || e[j].own) && e[i].lz < e[j].hz - .2f && e[j].lz < e[i].hz - .2f ) Pair( e[i].i, e[j].i );
	}
	// largest face stays, every smaller one that touches it goes one step further out
	var off = new Dictionary<int, float>(); foreach ( int i in touch.Keys.OrderByDescending( i => list[i].area ).ThenBy( i => i ) ) off[i] = touch[i].Where( j => off.ContainsKey( j ) ).Select( j => off[j] + Step( ahead[(i, j)] ) ).DefaultIfEmpty( 0 ).Max();
	foreach ( var g in off.Where( q => q.Value > 0 ).GroupBy( q => list[q.Key].mesh ) )
	{
		var m = mine[g.Key]; var mesh = m.Mesh; var x = m.WorldTransform; byRoot[m.GameObject.Root.Name] = byRoot.GetValueOrDefault( m.GameObject.Root.Name ) + g.Count(); moved += g.Count(); if ( dry ) continue; var done = new HashSet<HalfEdgeMesh.VertexHandle>();
		foreach ( var (i, by) in g ) { var step = x.Rotation.Inverse * (list[i].n * MathF.Min( by, OUT * 4 )); foreach ( var v in mesh.GetFaceVertices( list[i].f ) ) if ( done.Add( v ) ) mesh.SetVertexPosition( v, mesh.GetVertexPosition( v ) + step ); }
		m.Mesh = mesh; m.RebuildMesh();
	}
}
System.IO.File.WriteAllText( atFile, at.ToString() ); return new { dry, next = at, of = keys.Length, pairs, squareMetres = area2, moved, byRoot, seconds = clock.Elapsed.TotalSeconds };
