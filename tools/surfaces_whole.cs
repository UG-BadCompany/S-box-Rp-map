// For surfaces_whole.py: writes the triangles of the master's own meshes for the models listed in tools/bake_again.txt, in the space of the baked model. Read-only for the scene.
// Run: python sb.py cs surfaces_whole.cs
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "open the master" ); var clock = System.Diagnostics.Stopwatch.StartNew(); var top = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, ".." );
var want = System.IO.File.ReadAllLines( top + "/tools/bake_again.txt" ).Select( l => l.Trim() ).ToHashSet(); var byId = s.GetAllObjects( false ).ToDictionary( g => g.Id ); using var w = new System.IO.StreamWriter( top + "/.build/surfaces_whole.txt" ); int models = 0, tris = 0; var gone = new List<string>();
foreach ( var f in System.IO.Directory.GetFiles( top + "/.build/bake", "*.json" ) ) foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( f ) ).RootElement.EnumerateArray() )
{
	System.Text.Json.JsonElement P( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value; var name = P( "model" ).GetString(); if ( !want.Contains( name ) ) continue; cancellationToken.ThrowIfCancellationRequested();
	var ids = P( "objects" ).EnumerateArray().Select( x => x.GetGuid() ).ToArray(); if ( ids.Any( i => !byId.ContainsKey( i ) || byId[i].Components.Get<MeshComponent>( FindMode.EverythingInSelf ) is null ) ) { gone.Add( name ); continue; }
	var origin = byId[ids[0]].WorldPosition; w.WriteLine( "model " + name ); models++;
	foreach ( var mc in ids.Select( i => byId[i].Components.Get<MeshComponent>( FindMode.EverythingInSelf ) ) )
	{
		var m = mc.Mesh; var v = mc.Model.GetVertices(); var ix = mc.Model.GetIndices(); var by = new Dictionary<string, List<int>>();
		for ( int t = 0; t * 3 < ix.Length; t++ ) { var fh = m.TriangleToFace( t ); var mat = (fh.IsValid ? m.GetFaceMaterial( fh )?.ResourcePath : null) ?? "none"; if ( !by.TryGetValue( mat, out var l ) ) by[mat] = l = new(); l.Add( t ); }
		foreach ( var (mat, l) in by ) { w.WriteLine( "mat " + mat ); foreach ( int t in l ) { tris++; w.WriteLine( string.Join( " ", Enumerable.Range( 0, 3 ).SelectMany( k => { var p = mc.WorldTransform.PointToWorld( v[ix[t * 3 + k]].Position ) - origin; return new[] { p.x, p.y, p.z }; } ).Select( q => q.ToString( "0.###", System.Globalization.CultureInfo.InvariantCulture ) ) ) ); } }
	}
}
return new { models, tris, wanted = want.Count, rebuiltSinceTheBake = gone, seconds = clock.Elapsed.TotalSeconds };
