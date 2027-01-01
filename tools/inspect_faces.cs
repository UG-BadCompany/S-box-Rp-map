// Read-only: (1) mesh faces of different material or colour lying in the same plane, facing the same way and overlapping: they flicker; (2) faces whose texture is
// stretched or at a scale far from that material's usual one. Areas from .build/inspect_area.txt (name x0 x1 y0 y1), resumes from .build/inspect_faces_at.txt, 45 s a run.
// Writes .build/inspect_faces_<name>.txt
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var inv = System.Globalization.CultureInfo.InvariantCulture;
string atFile = dir + "inspect_faces_at.txt"; int start = System.IO.File.Exists( atFile ) ? int.Parse( System.IO.File.ReadAllText( atFile ) ) : 0; var lines = System.IO.File.ReadAllLines( dir + "inspect_area.txt" ).Where( l => l.Trim().Length > 5 ).ToArray();
var meshes = s.GetAllComponents<MeshComponent>().Where( m => m.Mesh is not null && m.Model is not null ).Select( m => (m, c: m.Model.Bounds.Transform( m.WorldTransform ).Center / U) ).ToArray(); var results = new List<object>(); int at = start;
Vector2[] Clip( Vector2[] a, Vector2[] b )
{	// Sutherland-Hodgman, both convex; b made counter-clockwise
	float ar = 0; for ( int i = 0; i < b.Length; i++ ) { var p = b[i]; var q = b[(i + 1) % b.Length]; ar += p.x * q.y - q.x * p.y; } var cl = ar < 0 ? b.Reverse().ToArray() : b; var o = a.ToList();
	for ( int i = 0; i < cl.Length && o.Count > 0; i++ )
	{
		var p = cl[i]; var q = cl[(i + 1) % cl.Length]; float Sd( Vector2 v ) => (q.x - p.x) * (v.y - p.y) - (q.y - p.y) * (v.x - p.x); var n = new List<Vector2>();
		for ( int k = 0; k < o.Count; k++ ) { var u = o[k]; var w = o[(k + 1) % o.Count]; float su = Sd( u ), sw = Sd( w ); if ( su >= 0 ) n.Add( u ); if ( su >= 0 != sw >= 0 ) n.Add( u + (w - u) * (su / (su - sw)) ); } o = n;
	}
	return o.ToArray();
}
for ( ; at < lines.Length && clock.Elapsed.TotalSeconds < 30; at++ )
{
	var ar = lines[at].Split( ' ', StringSplitOptions.RemoveEmptyEntries ); var F = ar.Skip( 1 ).Select( v => float.Parse( v, inv ) ).ToArray(); double began = clock.Elapsed.TotalSeconds;
	var list = new List<(int mesh, string mat, Vector3[] p, Vector3 n, float d)>(); var bucket = new Dictionary<(int, int, int, int), List<int>>(); var mine = meshes.Where( m => m.c.x >= F[0] && m.c.x < F[1] && m.c.y >= F[2] && m.c.y < F[3] ).Select( m => m.m ).ToArray(); var tex = new List<(int mesh, string mat, float scale, float aniso, float area, Vector3 at)>(); bool cut = false;
	for ( int mi = 0; mi < mine.Length; mi++ )
	{
		if ( clock.Elapsed.TotalSeconds > 50 ) { cut = true; break; } cancellationToken.ThrowIfCancellationRequested(); var m = mine[mi]; var x = m.WorldTransform; var mesh = m.Mesh;
		foreach ( var f in mesh.FaceHandles )
		{
			var p = mesh.GetFaceVertexPositions( f, x ).ToArray(); if ( p.Length < 3 ) continue; var nn = Vector3.Zero; for ( int i = 1; i + 1 < p.Length; i++ ) nn += Vector3.Cross( p[i] - p[0], p[i + 1] - p[0] ); float area = nn.Length / 2; if ( area < 4 ) continue; var n = nn.Normal; float d = Vector3.Dot( n, p[0] );
			string mat = System.IO.Path.GetFileNameWithoutExtension( mesh.GetFaceMaterial( f )?.ResourcePath ?? "none" ); int id = list.Count; list.Add( (mi, mat, p, n, d) );
			var key = ((int)MathF.Round( n.x * 50 ), (int)MathF.Round( n.y * 50 ), (int)MathF.Round( n.z * 50 ), (int)MathF.Floor( d / .16f )); if ( !bucket.TryGetValue( key, out var l ) ) bucket[key] = l = new(); l.Add( id );
			if ( area > 300 )
			{
				var uv = mesh.GetFaceTextureCoords( f ); if ( uv.Length == p.Length ) for ( int i = 1; i + 1 < p.Length; i++ )
				{
					var e1 = p[i] - p[0]; var e2 = p[i + 1] - p[0]; if ( Vector3.Cross( e1, e2 ).Length < area * .4f ) continue; var ax = e1.Normal; var ay = Vector3.Cross( n, ax ); float a1 = e1.Length, b1 = Vector3.Dot( e2, ax ), b2 = Vector3.Dot( e2, ay ); var t1 = uv[i] - uv[0]; var t2 = uv[i + 1] - uv[0];
					var dx = t1 / a1; var dy = (t2 - dx * b1) / b2; float E = dx.x * dx.x + dx.y * dx.y, G = dy.x * dy.x + dy.y * dy.y, M = dx.x * dy.x + dx.y * dy.y; float tr = (E + G) / 2, df = MathF.Sqrt( MathF.Max( 0, (E - G) * (E - G) / 4 + M * M ) ); float hi = MathF.Sqrt( tr + df ), lo = MathF.Sqrt( MathF.Max( 0, tr - df ) );
					tex.Add( (mi, mat, hi < 1e-7f ? 999 : 1 / MathF.Sqrt( hi * MathF.Max( lo, 1e-7f ) ) / U, hi / MathF.Max( lo, 1e-7f ), area / U / U, p.Aggregate( Vector3.Zero, ( a, b ) => a + b ) / p.Length / U) ); break;
				}
			}
		}
	}
	var groups = new Dictionary<string, (int n, float area, float worst, List<string> at)>(); var tried = new Dictionary<string, int>();
	void Pair( int a, int b )
	{
		var A = list[a]; var B = list[b]; if ( MathF.Abs( A.d - B.d ) > .045f || Vector3.Dot( A.n, B.n ) < .9998f ) return; if ( A.mat == B.mat && mine[A.mesh].Color == mine[B.mesh].Color ) return;
		var ex = Vector3.Cross( A.n, MathF.Abs( A.n.z ) < .9f ? Vector3.Up : Vector3.Forward ).Normal; var ey = Vector3.Cross( A.n, ex ); var o0 = A.p[0]; Vector2 T( Vector3 v ) => new( Vector3.Dot( v - o0, ex ), Vector3.Dot( v - o0, ey ) ); var c = Clip( A.p.Select( T ).ToArray(), B.p.Select( T ).ToArray() ); if ( c.Length < 3 ) return;
		float s2 = 0; var mid = Vector2.Zero; for ( int i = 0; i < c.Length; i++ ) { var p = c[i]; var q = c[(i + 1) % c.Length]; s2 += p.x * q.y - q.x * p.y; mid += p; } float area = MathF.Abs( s2 ) / 2; if ( area < 5 ) return; mid /= c.Length; var w = o0 + ex * mid.x + ey * mid.y;
		string N( MeshComponent q, string mat ) => $"{q.GameObject.Root.Name}/{q.GameObject.Parent?.Name}/{q.GameObject.Name}[{mat}]"; string na = N( mine[A.mesh], A.mat ), nb = N( mine[B.mesh], B.mat ); string key = string.CompareOrdinal( na, nb ) < 0 ? na + "  X  " + nb : nb + "  X  " + na;
		if ( !groups.TryGetValue( key, out var g ) ) g = (0, 0, 0, new());
		int k = tried.GetValueOrDefault( key ); tried[key] = k + 1; bool open;
		if ( k < 25 ) { var r = s.Trace.Ray( w + A.n * .12f, w + A.n * 14f ).UseRenderMeshes( true ).Run(); open = !r.Hit || r.Distance > 3; if ( open ) g.at.Add( $"{w.x / U:0.00},{w.y / U:0.00},{w.z / U:0.00} n({A.n.x:0},{A.n.y:0},{A.n.z:0}) {area / U / U:0.000}m2" ); } else open = g.at.Count > 0;
		if ( open ) { g.n++; g.area += area / U / U; g.worst = MathF.Max( g.worst, area / U / U ); groups[key] = g; }
	}
	foreach ( var kv in bucket )
	{
		if ( clock.Elapsed.TotalSeconds > 55 ) { cut = true; break; } var a = kv.Value; bucket.TryGetValue( (kv.Key.Item1, kv.Key.Item2, kv.Key.Item3, kv.Key.Item4 + 1), out var b ); if ( a.Count + (b?.Count ?? 0) < 2 ) continue;
		var nrm = list[a[0]].n; bool byY = MathF.Abs( nrm.x ) > .7f, flat = MathF.Abs( nrm.z ) > .7f;
		var e = a.Select( i => (i, own: true) ).Concat( (b ?? new()).Select( i => (i, own: false) ) ).Select( q => { var p = list[q.i].p; return (q.i, q.own, lo: p.Min( v => byY ? v.y : v.x ), hi: p.Max( v => byY ? v.y : v.x ), lz: p.Min( v => flat ? v.y : v.z ), hz: p.Max( v => flat ? v.y : v.z )); } ).OrderBy( q => q.lo ).ToArray();
		for ( int i = 0; i < e.Length; i++ ) for ( int j = i + 1; j < e.Length && e[j].lo < e[i].hi - .2f; j++ ) if ( (e[i].own || e[j].own) && e[i].lz < e[j].hz - .2f && e[j].lz < e[i].hz - .2f ) Pair( e[i].i, e[j].i );
	}
	var outp = groups.OrderByDescending( g => g.Value.area ).Select( g => $"{g.Value.area:0.000} m2\t{g.Value.n}x\t{g.Key}\t{string.Join( " ; ", g.Value.at.Take( 6 ) )}" ).ToList(); int fights = outp.Count; outp.Add( "=== TEXTURES" );
	var med = tex.GroupBy( t => t.mat ).ToDictionary( g => g.Key, g => g.OrderBy( t => t.scale ).ElementAt( g.Count() / 2 ).scale ); int bad = 0;
	foreach ( var g in tex.Where( t => t.aniso > 3 || t.scale > med[t.mat] * 3 || t.scale < med[t.mat] / 3 ).GroupBy( t => (t.mesh, t.mat, t.aniso > 3) ).OrderByDescending( g => g.Sum( t => t.area ) ) ) { bad++; var t = g.OrderByDescending( q => q.area ).First(); var q = mine[g.Key.mesh].GameObject; outp.Add( $"{(g.Key.Item3 ? "STRETCHED" : "SCALE")}\t{g.Count()}x\t{g.Sum( v => v.area ):0.0} m2\t{q.Root.Name}/{q.Parent?.Name}/{q.Name}[{t.mat}]\trepeat {t.scale:0.00} m, usual {med[t.mat]:0.00} m, ratio {t.aniso:0.0}\tat {t.at.x:0.0},{t.at.y:0.0},{t.at.z:0.0}" ); }
	System.IO.File.WriteAllLines( dir + $"inspect_faces_{ar[0]}.txt", outp ); results.Add( $"{ar[0]}: meshes {mine.Length}, faces {list.Count}, cut {cut}, fight groups {fights}, texture groups {bad}, {clock.Elapsed.TotalSeconds - began:0.0} s" );
}
System.IO.File.WriteAllText( atFile, at.ToString() ); results.Add( $"next {at} of {lines.Length}" ); return results;
