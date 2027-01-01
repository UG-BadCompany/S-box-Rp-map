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
// A part moves if it says so, or if anything above it is a door or a physics body. Such parts must never merge into the building.
bool Moves( MeshComponent m ) { if ( !m.Static ) return true; for ( var g = m.GameObject; g is not null && g is not Scene; g = g.Parent ) if ( g.Components.GetAll( FindMode.EverythingInSelf ).Any( c => c is Rigidbody || c.GetType().Name.Contains( "Door" ) ) ) return true; return false; }
var all = s.GetAllComponents<MeshComponent>().Where( m => m.GameObject.Root.Name == rootName && m.Mesh is not null && m.Mesh.FaceHandles.Any() ).ToArray();
// Static geometry merges within a style, a 40 m cell and a 12 m storey band, so that hidden parts can still be culled. Moving parts stay separate.
var groups = all.GroupBy( m => { var c = m.Model.Bounds.Transform( m.WorldTransform ).Center / 39.37008f; return !Moves( m ) ? (m.Color, m.Collision, m.RenderType, m.SmoothingAngle, x: (int)MathF.Floor( c.x / 40 ), y: (int)MathF.Floor( c.y / 40 ), z: (int)MathF.Floor( c.z / 12 ), id: Guid.Empty) : (m.Color, m.Collision, m.RenderType, m.SmoothingAngle, x: 0, y: 0, z: 0, id: m.Id); } );
// Models that an older far_patch.py merge had robbed of faces (roof of the farmhouse, 30 Dec 2026): they get a new name and are written again. The list stays as it is, else the old names come back.
var again = System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/bake_again.txt" ) ).Select( l => l.Trim() ).ToHashSet();
// What a wheel stands on (TractionWorks): the kind of ground that covers most of the upward faces, empty for walls, roofs and mixed pieces.
string Ground( MeshComponent[] set )
{
	var by = new Dictionary<string, float>(); float all = 0;
	foreach ( var c in set ) foreach ( var f in c.Mesh.FaceHandles )
	{
		c.Mesh.ComputeFaceNormal( f, out var n ); if ( (c.WorldRotation * n).z < .7f ) continue; var p = c.Mesh.GetFaceVertexPositions( f, c.WorldTransform ).ToArray(); float a = 0; for ( int i = 2; i < p.Length; i++ ) a += Vector3.Cross( p[i - 1] - p[0], p[i] - p[0] ).Length / 2; all += a;
		var m = c.Mesh.GetFaceMaterial( f )?.ResourcePath ?? ""; if ( m.Contains( "roof" ) || m.Contains( "/wall/" ) || m.Contains( "plaster" ) ) continue;
		var k = m.Contains( "mud_ruts" ) ? "tw_mud" : m.Contains( "pond_ice" ) ? "tw_ice" : m.Contains( "snow_cap" ) ? "tw_snow" : m.Contains( "asphalt" ) ? "tw_asphalt" : m.Contains( "gravel" ) || m.Contains( "litter" ) ? "tw_gravel" : m.Contains( "cove_sand" ) || m.Contains( "beach_sand" ) ? "tw_sand" : m.Contains( "grass" ) ? "tw_grass" : m.Contains( "floor_dirt" ) ? "tw_dirt" : m.Contains( "concrete" ) || m.Contains( "pavement" ) || m.Contains( "paving" ) ? "tw_concrete" : null;
		if ( k is not null ) by[k] = by.GetValueOrDefault( k ) + a;
	}
	return all > 0 && by.Count > 0 && by.Values.Max() > all * .6f ? by.MaxBy( q => q.Value ).Key : "";
}
var entries = new List<object>(); int baked = 0, reused = 0; var done = new HashSet<string>();
foreach ( var g in groups )
{
	cancellationToken.ThrowIfCancellationRequested();
	var list = g.OrderBy( m => m.Id ).ToList();
	for ( int at = 0; at < list.Count; )
	{
		int n = 0, faces = 0; while ( at + n < list.Count && (n == 0 || faces + list[at + n].Mesh.FaceHandles.Count() <= 9000) ) faces += list[at + n++].Mesh.FaceHandles.Count();
		var set = list.Skip( at ).Take( n ).ToArray(); at += n;
		var origin = new Transform( set[0].WorldPosition ); /* baked models keep world orientation */ ulong h = 1469598103934665603UL; foreach ( var m in set ) h = (h ^ Hash( m, origin )) * 1099511628211UL;
		if ( again.Contains( $"models/ironvale/{slug}/{h:x16}.vmdl" ) ) h = (h ^ 1) * 1099511628211UL; var name = $"{h:x16}.vmdl"; var rel = $"models/ironvale/{slug}/{name}"; var file = System.IO.Path.Combine( dir, name );
		// Only the source is written here; the editor's own content build compiles it in the background (bake.py waits for that).
		if ( done.Contains( rel ) || System.IO.File.Exists( file ) ) reused++;
		else { if ( Editor.EditorUtility.CreateModelFromMeshComponents( set, file ) is null && !System.IO.File.Exists( file ) ) throw new Exception( "bake failed " + rel ); baked++; }
		var box = BBox.FromPoints( set.SelectMany( c => c.Mesh.FaceHandles.Where( f => { c.Mesh.ComputeFaceNormal( f, out var n ); return n.Length > .5f; } ).SelectMany( f => c.Mesh.GetFaceVertexPositions( f, c.WorldTransform ) ) ).Select( v => origin.PointToLocal( v ) ) ); // surfaces only: stray points and zero-area slivers are never drawn
		done.Add( rel );
		entries.Add( new { model = rel, box = new[] { box.Mins.x, box.Mins.y, box.Mins.z, box.Maxs.x, box.Maxs.y, box.Maxs.z }, objects = set.Select( m => m.GameObject.Id ).ToArray(), tint = new[] { g.Key.Color.r, g.Key.Color.g, g.Key.Color.b, g.Key.Color.a }, solid = g.Key.Collision != MeshComponent.CollisionType.None, shadow = g.Key.RenderType.ToString(), fixedInPlace = !Moves( set[0] ), ground = g.Key.Collision != MeshComponent.CollisionType.None && !Moves( set[0] ) ? Ground( set ) : "" } );
	}
}
System.IO.File.WriteAllText( $"{work}/{slug}.json", Json.Serialize( entries ) );
return new { rootName, meshes = all.Length, models = entries.Count, baked, reused, seconds = clock.Elapsed.TotalSeconds };
