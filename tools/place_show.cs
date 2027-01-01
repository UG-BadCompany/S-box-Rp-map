// Temporary (never saved) grid of models in the air, to see where their front is: columns = models of .build/place_show.txt, rows from the top = yaw 0, 90, 180, 270, seen from -y. "clear" removes it.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" ); using var sc = s.Push(); const float U = 39.37008f;
foreach ( var q in s.GetAllObjects( true ).Where( q => q.Name == "Place Display" ).ToArray() ) q.DestroyImmediate();
var ids = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/place_show.txt" ) ).Split( ' ', '\n', '\r' ).Where( t => t.Length > 0 ).ToArray(); if ( ids.Length == 0 || ids[0] == "clear" ) return "cleared";
var root = new GameObject( true, "Place Display" ); root.Flags |= GameObjectFlags.NotSaved; root.NetworkMode = NetworkMode.Never; var have = s.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null ).GroupBy( r => System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ?? "" ) ).ToDictionary( q => q.Key, q => q.First().Model ); var miss = new List<string>();
for ( int i = 0; i < ids.Length; i++ ) for ( int k = 0; k < 4; k++ )
{
	if ( !have.TryGetValue( ids[i], out var m ) ) { if ( k == 0 ) miss.Add( ids[i] ); continue; } var b = m.Bounds; float f = 1.6f * U / MathF.Max( b.Size.x, MathF.Max( b.Size.y, b.Size.z ) ); var g = new GameObject( true, ids[i] ); g.Flags |= GameObjectFlags.NotSaved; g.Parent = root; g.WorldScale = f; g.WorldRotation = Rotation.FromYaw( k * 90 );
	g.WorldPosition = new Vector3( (i - (ids.Length - 1) / 2f) * 2 * U, 0, (400 + (1.5f - k) * 2) * U ) - g.WorldRotation * b.Center * f; g.Components.Create<ModelRenderer>().Model = m;
}
return new { n = ids.Length, miss };
