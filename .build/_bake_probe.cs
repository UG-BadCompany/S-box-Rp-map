#line 1 "bake_probe.cs"
// Step 1 of 2, run by bake.py on the master scene, one root at a time (reads .build/bake/root.txt).
// Compiles editable meshes into model assets. Read-only for the scene. File names carry a content hash, so reruns only bake changes.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" || Game.IsPlaying ) throw new Exception( "open the master scene, not playing" );
var work = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/bake" ); var rootName = System.IO.File.ReadAllText( work + "/root.txt" ).Trim();
var slug = new string( rootName.ToLower().Select( c => char.IsLetterOrDigit( c ) ? c : '_' ).ToArray() );
var dir = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "models", "ironvale", slug ); System.IO.Directory.CreateDirectory( dir );
var clock = System.Diagnostics.Stopwatch.StartNew();
ulong Mix( ulong h, float v ) => (h ^ (uint)BitConverter.SingleToInt32Bits( MathF.Round( v * 64 ) / 64 )) * 1099511628211UL;
ulong Hash( MeshComponent m, Transform to )
{
	ulong h = 14695981039346656037UL;
	foreach ( var v in m.Mesh.GetVertexPositions() ) { var p = to.PointToLocal( m.WorldTransform.PointToWorld( v ) ); h = Mix( Mix( Mix( h, p.x ), p.y ), p.z ); }
	foreach ( var f in m.Mesh.FaceHandles ) { foreach ( char c in m.Mesh.GetFaceMaterial( f )?.ResourcePath ?? "" ) h = (h ^ c) * 1099511628211UL; foreach ( var u in m.Mesh.GetFaceTextureCoords( f ) ) h = Mix( Mix( h, u.x ), u.y ); }
	return Mix( h, m.SmoothingAngle );
}
var all = s.GetAllComponents<MeshComponent>().Where( m => m.GameObject.Root.Name == rootName && m.Mesh is not null && m.Mesh.FaceHandles.Any() ).ToArray();
// Static geometry merges within a style, a 40 m cell and a 12 m storey band, so that hidden parts can still be culled. Moving parts stay separate.
var groups = all.GroupBy( m => { var c = m.Model.Bounds.Transform( m.WorldTransform ).Center / 39.37008f; return m.Static ? (m.Color, m.Collision, m.RenderType, m.SmoothingAngle, x: (int)MathF.Floor( c.x / 40 ), y: (int)MathF.Floor( c.y / 40 ), z: (int)MathF.Floor( c.z / 12 ), id: Guid.Empty) : (m.Color, m.Collision, m.RenderType, m.SmoothingAngle, x: 0, y: 0, z: 0, id: m.Id); } );
var entries = new List<object>(); int baked = 0, reused = 0; var done = new HashSet<string>();
foreach ( var g in groups )
{
	cancellationToken.ThrowIfCancellationRequested();
	var list = g.OrderBy( m => m.Id ).ToList();
	for ( int at = 0; at < list.Count; )
	{
		int n = 0, faces = 0; while ( at + n < list.Count && (n == 0 || faces + list[at + n].Mesh.FaceHandles.Count() <= 9000) ) faces += list[at + n++].Mesh.FaceHandles.Count();
		var set = list.Skip( at ).Take( n ).ToArray(); at += n;
		var origin = set[0].WorldTransform; ulong h = 1469598103934665603UL; foreach ( var m in set ) h = (h ^ Hash( m, origin )) * 1099511628211UL;
		if ( $"{h:x16}" != "04ccc9434b84100d" ) continue; return new { key = g.Key.ToString(), parts = set.Select( c => { var v = c.Mesh.GetVertexPositions().ToArray(); return new { c.GameObject.Name, path = c.GameObject.Parent?.Name, c.WorldPosition, rot = c.WorldRotation.Angles().ToString(), scale = c.WorldScale.ToString(), faces = c.Mesh.FaceHandles.Count(), verts = v.Length, nan = v.Count( p => p.IsNaN || p.IsInfinity ), thin = c.Mesh.FaceHandles.Count( f => { c.Mesh.ComputeFaceNormal( f, out var n ); return !(n.Length > .5f); } ), mats = c.Mesh.FaceHandles.Select( f => c.Mesh.GetFaceMaterial( f )?.ResourcePath ).Distinct().ToArray(), bounds = c.Mesh.CalculateBounds().ToString() }; } ).ToArray() }; } } return "not found";