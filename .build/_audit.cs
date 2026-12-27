#line 1 "audit.cs"
// Read-only integration audit: root objects, their contents, errors, and anything floating or stray.
var s = Editor.SceneEditorSession.Active.Scene;
if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "Open scenes/ironvale_county.scene first" );
const float U = 39.37008f;
return s.Children.Select( r =>
{
	var all = r.GetAllObjects( true ).ToArray();
	var models = all.SelectMany( g => g.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelf ) ).ToArray();
	var meshes = all.SelectMany( g => g.Components.GetAll<MeshComponent>( FindMode.EverythingInSelf ) ).ToArray();
	var b = r.GetBounds();
	return new
	{
		r.Name, objects = all.Length, models = models.Length, meshes = meshes.Length,
		lamps = all.Count( g => g.Components.Get<PointLight>( FindMode.EverythingInSelf ) is not null || g.Components.Get<SpotLight>( FindMode.EverythingInSelf ) is not null ),
		badModels = models.Where( m => m.Model is null || m.Model.IsError ).Select( m => m.GameObject.Name ).Distinct().Take( 5 ).ToArray(),
		greybox = models.Where( m => m.Model?.ResourcePath?.Contains( "/dev/" ) == true || m.Model?.ResourcePath?.Contains( "_dev" ) == true ).Select( m => m.Model.ResourcePath ).Distinct().Take( 8 ).ToArray(),
		boundsMetres = $"x {b.Mins.x / U:0}..{b.Maxs.x / U:0}  y {b.Mins.y / U:0}..{b.Maxs.y / U:0}  z {b.Mins.z / U:0}..{b.Maxs.z / U:0}"
	};
} ).ToArray();
