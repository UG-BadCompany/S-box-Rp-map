// Faces of editable meshes that yield no triangles: invisible holes in the game, outlined red in the editor's Mapping tool. Read-only, master scene.
// Also writes .build/broken_faces.json. Run: python sb.py cs find_broken_faces.cs
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew();
int meshes = 0, facesTotal = 0, noTriangles = 0, slivers = 0; var rows = new List<(string root, string part, string cause, float area, Vector3 at, string pts)>(); var errors = new Dictionary<string, int>();
foreach ( var c in s.GetAllComponents<MeshComponent>() )
{
	if ( c.Mesh is null ) continue; cancellationToken.ThrowIfCancellationRequested(); meshes++; var m = c.Mesh; var drawn = new HashSet<string>();
	int tris = (c.Model?.GetIndices()?.Length ?? 0) / 3; if ( tris == 0 && m.FaceHandles.Any() ) errors[$"no triangles at all: {c.GameObject.Root?.Name}/{c.GameObject.Name}"] = m.FaceHandles.Count();
	for ( int t = 0; t < tris; t++ ) { try { var f = m.TriangleToFace( t ); if ( f.IsValid ) drawn.Add( f.ToString() ); } catch ( Exception e ) { errors[e.Message] = errors.GetValueOrDefault( e.Message ) + 1; break; } }
	foreach ( var f in m.FaceHandles )
	{
		facesTotal++; if ( drawn.Contains( f.ToString() ) ) continue; noTriangles++;
		var p = m.GetFaceVertexPositions( f, c.WorldTransform ).ToArray(); var sum = Vector3.Zero; for ( int i = 1; i + 1 < p.Length; i++ ) sum += Vector3.Cross( p[i] - p[0], p[i + 1] - p[0] ); float area = sum.Length / 2 / (U * U);
		float gross = 0; for ( int i = 1; i + 1 < p.Length; i++ ) gross += Vector3.Cross( p[i] - p[0], p[i + 1] - p[0] ).Length / 2 / (U * U);
		int dup = 0; for ( int i = 0; i < p.Length; i++ ) if ( (p[i] - p[(i + 1) % p.Length]).Length < .02f ) dup++;
		string cause = gross < .0002f ? "zero area" : gross > area * 1.05f ? "crosses itself or bent" : dup > 0 ? "repeated corner" : "other"; if ( gross < .0002f ) slivers++;
		var mid = p.Aggregate( Vector3.Zero, ( a, b ) => a + b ) / p.Length / U; rows.Add( (c.GameObject.Root.Name, c.GameObject.Name, cause, gross, mid, string.Join( " ", p.Take( 8 ).Select( q => $"({q.x / U:0.000},{q.y / U:0.000},{q.z / U:0.000})" ) )) );
	}
}
var real = rows.Where( r => r.cause != "zero area" ).ToArray();
System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/broken_faces.json" ), Json.Serialize( rows.Select( r => new { r.root, r.part, r.cause, r.area, x = r.at.x, y = r.at.y, z = r.at.z, r.pts } ) ) );
return new
{
	meshes, facesTotal, noTriangles, slivers, visible = real.Length, errors,
	byRoot = rows.GroupBy( r => r.root ).OrderByDescending( g => g.Count() ).Select( g => $"{g.Key}: " + string.Join( ", ", g.GroupBy( r => r.cause ).Select( q => $"{q.Count()} {q.Key}" ) ) ).ToArray(),
	biggest = real.OrderByDescending( r => r.area ).Take( 14 ).Select( r => $"{r.root}/{r.part} {r.area:0.00} m2 {r.cause} at {r.at.x:0.0},{r.at.y:0.0},{r.at.z:0.0}: {r.pts}" ).ToArray(),
	bollards = rows.Where( r => r.at.x > -382 && r.at.x < -368 && r.at.y > -215 && r.at.y < -180 ).Take( 6 ).Select( r => $"{r.root}/{r.part} {r.area:0.00} {r.cause} {r.pts}" ).ToArray(), seconds = clock.Elapsed.TotalSeconds
};
