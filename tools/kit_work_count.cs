// Objects, hand-built faces and kit models under the roots of the offices, shops and works. Read only.
var s = Editor.SceneEditorSession.Active.Scene; var rows = new List<string>();
foreach ( var g in s.Children.Where( g => g.Name.StartsWith( "Downtown" ) || g.Name.Contains( "Industrial" ) || g.Name.Contains( "Foundry" ) || g.Name.Contains( "Works" ) ) )
{
	var all = g.GetAllObjects( true ).ToArray(); int f = all.Select( o => o.Components.Get<MeshComponent>( true ) ).Where( m => m.IsValid() && m.Mesh is not null ).Sum( m => m.Mesh.FaceHandles.Count() ); var kit = all.Select( o => o.Components.Get<ModelRenderer>( true ) ).Where( r => r.IsValid() && (r.Model?.ResourcePath?.Contains( "ironvale_kit" ) ?? false) ).ToArray();
	rows.Add( $"{g.Name}: objects {all.Length}, faces {f}, kit pieces {kit.Length} of {kit.Select( r => r.Model.ResourcePath + r.MaterialGroup ).Distinct().Count()} kinds and colours" );
}
return string.Join( "\n", rows );
