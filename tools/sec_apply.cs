
// ---- SecretCuts (the same text in every area script that uses it; source tools/secret_cuts.txt): openings for the hidden places, listed in tools/secret_cuts.json.
// "cut": that box (metres) is taken out of the script's own still meshes; secrets_more.cs closes every edge. "clear": the script's models of that name in the box go.
// Safe to repeat: what is already open stays open. Change the list, never the copies of this block.
string SecretCuts( string scRoot )
{
	var scTop = scene.Children.FirstOrDefault( g => g.Name == scRoot ); var scFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/secret_cuts.json" ); if ( scTop is null || !System.IO.File.Exists( scFile ) ) return "no secret cuts";
	int scFaces = 0, scGone = 0, scMeshes = 0;
	bool ScMoves( GameObject g ) { for ( ; g is not null && g is not Scene; g = g.Parent ) if ( g.Components.Get<Sandbox.Mapping.Door>( FindMode.EverythingInSelf ) is not null ) return true; return false; }
	List<List<(Vector3 p, Vector2 t)>> ScConvex( List<(Vector3 p, Vector2 t)> f )
	{
		var done = new List<List<(Vector3, Vector2)>>(); var n = Vector3.Zero; for ( int i = 1; i + 1 < f.Count; i++ ) n += Vector3.Cross( f[i].p - f[0].p, f[i + 1].p - f[0].p ); n = n.Normal; var r = f.ToList();
		float Turn( List<(Vector3 p, Vector2 t)> q, int i ) => Vector3.Dot( Vector3.Cross( q[i].p - q[(i + q.Count - 1) % q.Count].p, q[(i + 1) % q.Count].p - q[i].p ), n );
		if ( Enumerable.Range( 0, r.Count ).All( i => Turn( r, i ) > -1e-5f ) ) { done.Add( r ); return done; }
		for ( int guard = 0; r.Count > 3 && guard < 400; guard++ )
		{
			int ear = -1; for ( int i = 0; i < r.Count && ear < 0; i++ ) { if ( Turn( r, i ) <= 1e-7f ) continue; var (a, b, c) = (r[(i + r.Count - 1) % r.Count].p, r[i].p, r[(i + 1) % r.Count].p); if ( !r.Any( q => (q.p - a).Length > 1e-4f && (q.p - b).Length > 1e-4f && (q.p - c).Length > 1e-4f && Vector3.Dot( Vector3.Cross( b - a, q.p - a ), n ) > 0 && Vector3.Dot( Vector3.Cross( c - b, q.p - b ), n ) > 0 && Vector3.Dot( Vector3.Cross( a - c, q.p - c ), n ) > 0 ) ) ear = i; }
			if ( ear < 0 ) break; done.Add( new() { r[(ear + r.Count - 1) % r.Count], r[ear], r[(ear + 1) % r.Count] } ); r.RemoveAt( ear );
		}
		if ( r.Count >= 3 ) done.Add( r ); return done;
	}
	foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( scFile ) ).RootElement.EnumerateArray() )
	{
		if ( e.GetProperty( "root" ).GetString() != scRoot ) continue; var b = e.GetProperty( "box" ).EnumerateArray().Select( x => x.GetSingle() ).ToArray(); var lo = new Vector3( b[0], b[1], b[2] ); var hi = new Vector3( b[3], b[4], b[5] );
		if ( e.TryGetProperty( "clear", out var what ) )
		{
			foreach ( var r in scTop.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).ToArray() ) { var p = r.WorldPosition / U; if ( p.x > lo.x && p.y > lo.y && p.z > lo.z && p.x < hi.x && p.y < hi.y && p.z < hi.z && (r.Model?.ResourcePath ?? "").Contains( what.GetString() ) && !ScMoves( r.GameObject ) ) { r.GameObject.DestroyImmediate(); scGone++; } }
			continue;
		}
		var planes = new (Vector3 n, float d)[] { (new( 1, 0, 0 ), hi.x), (new( -1, 0, 0 ), -lo.x), (new( 0, 1, 0 ), hi.y), (new( 0, -1, 0 ), -lo.y), (new( 0, 0, 1 ), hi.z), (new( 0, 0, -1 ), -lo.z) }; var box = new BBox( lo * U, hi * U );
		foreach ( var mc in scTop.Components.GetAll<MeshComponent>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
		{
			if ( mc.Mesh is null || mc.Model is null || !mc.Model.Bounds.Transform( mc.WorldTransform ).Overlaps( box ) || ScMoves( mc.GameObject ) ) continue; cancellationToken.ThrowIfCancellationRequested();
			var m = mc.Mesh; var to = mc.WorldTransform; var old = new List<HalfEdgeMesh.FaceHandle>(); var fresh = new List<(Material m, List<(Vector3 p, Vector2 t)> f)>();
			foreach ( var f in m.FaceHandles )
			{
				var pos = m.GetFaceVertexPositions( f, to ).Select( v => v / U ).ToArray(); if ( pos.Length < 3 || planes.Any( q => pos.All( v => Vector3.Dot( v, q.n ) >= q.d - .0015f ) ) ) continue;
				var uv = m.GetFaceTextureCoords( f ).ToArray(); if ( uv.Length != pos.Length ) uv = new Vector2[pos.Length]; var keep = new List<List<(Vector3 p, Vector2 t)>>(); bool hit = false;
				foreach ( var part in ScConvex( pos.Select( ( v, i ) => (v, uv[i]) ).ToList() ) )
				{
					var rest = part; var mine = new List<List<(Vector3 p, Vector2 t)>>();
					foreach ( var (n, d) in planes )
					{
						var o = new List<(Vector3 p, Vector2 t)>(); var i2 = new List<(Vector3 p, Vector2 t)>(); float S( Vector3 v ) => Vector3.Dot( v, n ) - d;
						if ( rest.All( q => S( q.p ) <= .0015f ) ) continue; if ( rest.All( q => S( q.p ) >= -.0015f ) ) { mine.Add( rest ); rest = null; break; }
						for ( int i = 0; i < rest.Count; i++ ) { var q = rest[i]; var w = rest[(i + 1) % rest.Count]; float sq = S( q.p ), sw = S( w.p ); if ( sq >= 0 ) o.Add( q ); if ( sq <= 0 ) i2.Add( q ); if ( sq * sw < 0 ) { float k = sq / (sq - sw); var c = (q.p + (w.p - q.p) * k, q.t + (w.t - q.t) * k); o.Add( c ); i2.Add( c ); } }
						if ( o.Count >= 3 ) mine.Add( o ); if ( i2.Count < 3 ) { rest = null; break; } rest = i2;
					}
					if ( rest is null ) keep.Add( part ); else { hit = true; keep.AddRange( mine ); }
				}
				if ( !hit ) continue; old.Add( f ); foreach ( var k in keep ) { var ar = Vector3.Zero; for ( int i = 1; i + 1 < k.Count; i++ ) ar += Vector3.Cross( k[i].p - k[0].p, k[i + 1].p - k[0].p ); if ( ar.Length > 2e-5f ) fresh.Add( (m.GetFaceMaterial( f ), k) ); }
			}
			if ( old.Count == 0 ) continue; m.RemoveFaces( old ); scFaces += old.Count; scMeshes++;
			foreach ( var (mat, k) in fresh ) { var h = m.AddFace( m.AddVertices( k.Select( q => to.PointToLocal( q.p * U ) ).ToArray() ) ); if ( !h.IsValid ) continue; m.SetFaceMaterial( h, mat ); m.SetFaceTextureCoords( h, k.Select( q => q.t ).ToArray() ); }
			mc.Mesh = m; mc.RebuildMesh();
		}
	}
	return $"{scFaces} faces opened in {scMeshes} meshes, {scGone} models cleared";
}

return new { did = new[] { "Downtown Retail", "Harlan Village", "Sable Heights", "Birch Road", "Surfside", "Harlan Flats", "Underground Network" }.Select( r => r + ": " + SecretCuts( r ) ).ToArray(), seconds = clock.Elapsed.TotalSeconds };
