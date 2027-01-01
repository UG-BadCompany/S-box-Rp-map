// Repairs every face that draws nothing, in place, in the master scene. Run: python sb.py cs lib.cs mend_scene.cs   (then find_broken_faces.cs, then save.cs)
// Leaves root objects named "Block" alone: those were drawn by hand.
int fixedFaces = 0, dropped = 0, added = 0, parts = 0; var byRoot = new SortedDictionary<string, int>();
foreach ( var c in scene.GetAllComponents<MeshComponent>().ToArray() )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( c.Mesh is null || c.GameObject.Root.Name == "Block" ) continue; var mesh = c.Mesh; var drawn = new HashSet<string>();
	int tris = c.Model is null ? 0 : (c.Model.GetIndices()?.Length ?? 0) / 3; if ( tris == 0 ) continue;
	for ( int t = 0; t < tris; t++ ) { var f = mesh.TriangleToFace( t ); if ( f.IsValid ) drawn.Add( f.ToString() ); }
	var broken = mesh.FaceHandles.Where( f => !drawn.Contains( f.ToString() ) ).ToArray(); if ( broken.Length == 0 ) continue;
	var jobs = broken.Select( f => (m: mesh.GetFaceMaterial( f ), p: mesh.GetFaceVertexPositions( f, Transform.Zero ).ToArray(), uv: mesh.GetFaceTextureCoords( f ).ToArray()) ).ToArray();
	mesh.RemoveFaces( broken );
	foreach ( var j in jobs )
	{
		var parts2 = Mend( j.p.Select( q => q / U ).ToArray(), j.uv, true ); if ( parts2.Count == 0 ) { dropped++; continue; } fixedFaces++;
		foreach ( var (p, uv) in parts2 ) { var h = mesh.AddFace( mesh.AddVertices( p.Select( q => q * U ).ToArray() ) ); if ( !h.IsValid ) throw new Exception( "face not added in " + c.GameObject.Name ); mesh.SetFaceMaterial( h, j.m ); mesh.SetFaceTextureCoords( h, uv ); added++; }
	}
	c.Mesh = mesh; c.RebuildMesh(); parts++; byRoot[c.GameObject.Root.Name] = byRoot.GetValueOrDefault( c.GameObject.Root.Name ) + broken.Length;
}
return new { parts, fixedFaces, removedAsZeroSize = dropped, newFaces = added, byRoot, seconds = clock.Elapsed.TotalSeconds };
