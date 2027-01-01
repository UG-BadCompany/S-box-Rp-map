// Temporary (never saved) grid of models high in the air to see where their front is. Lines of .build/indoor_show.txt are models; rows from the top = yaw 0, 90, 180, 270, seen from -y. An empty file clears.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" ); using var sc = s.Push(); const float U = 39.37008f;
foreach ( var q in s.Children.Where( q => q.Name == "Indoor Display" ).ToArray() ) q.DestroyImmediate();
var ids = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/indoor_show.txt" ) ).Split( new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries ); if ( ids.Length == 0 ) return "cleared";
var root = new GameObject( true, "Indoor Display" ); root.Flags |= GameObjectFlags.NotSaved; root.NetworkMode = NetworkMode.Never; var have = s.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null ).GroupBy( r => System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ?? "" ) ).ToDictionary( q => q.Key, q => q.First().Model ); var rows = new List<string>();
for ( int i = 0; i < ids.Length; i++ )
{
	if ( !have.TryGetValue( ids[i], out var m ) ) { rows.Add( ids[i] + " missing" ); continue; } var b = m.Bounds; float f = 1.75f * U / MathF.Max( b.Size.x, MathF.Max( b.Size.y, b.Size.z ) ); rows.Add( $"{i + 1} {ids[i]} {b.Mins / U:0.00} {b.Maxs / U:0.00}" );
	for ( int k = 0; k < 4; k++ )
	{
		var g = new GameObject( true, ids[i] ); g.Flags |= GameObjectFlags.NotSaved; g.Parent = root; g.WorldScale = f; g.WorldRotation = Rotation.FromYaw( k * 90 );
		g.WorldPosition = new Vector3( (i - (ids.Length - 1) / 2f) * 1.95f * U, 200 * U, (500 + (1.5f - k) * 2) * U ) - g.WorldRotation * b.Center * f; g.Components.Create<ModelRenderer>().Model = m;
	}
}
return rows;
