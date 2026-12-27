// Experiment on the test client only. .build/hide.txt: "none", "root:<name>" or "indoor" (props with a roof close above them).
var s = Game.ActiveScene; var mode = System.IO.File.ReadAllText( @"C:\Users\thoma\Desktop\buildrp map\.build\hide.txt" ).Trim(); int hidden = 0;
foreach ( var r in s.GetAllObjects( true ).SelectMany( g => g.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelf ) ).ToArray() )
{
	bool hide = false; if ( r.Model is null ) continue;
	if ( mode.StartsWith( "root:" ) ) hide = r.GameObject.Root.Name == mode[5..];
	else if ( mode is "small" or "far" ) { var b = r.Model.Bounds.Transform( r.WorldTransform ); hide = !r.Model.ResourcePath.StartsWith( "models/ironvale/" ) && (mode == "small" ? b.Size.Length < 60 : (b.Center - s.Children.First( g => g.Name == "Test Camera" ).WorldPosition).Length > 150 * 39.37f); }
	else if ( mode == "indoor"&& !r.Model.ResourcePath.StartsWith( "models/ironvale/" ) ) { var b = r.Model.Bounds.Transform( r.WorldTransform ); var top = b.Center.WithZ( b.Maxs.z + 2 ); hide = b.Size.Length < 400 && s.Trace.Ray( top, top + Vector3.Up * 500 ).Run().Hit; }
	if ( hide ) hidden++; if ( r.Enabled == hide ) r.Enabled = !hide;
}
return hidden;
