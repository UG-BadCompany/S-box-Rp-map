// Read-only: objects of the mine and the caves with model and place
var scene = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var o = new List<string>();
foreach ( var rn in new[] { "Copperhead Mine", "Caves" } ) { var r = scene.Children.First( g => g.Name == rn );
foreach ( var m in r.GetAllObjects( true ).Select( g => g.Components.Get<ModelRenderer>() ).Where( m => m is not null && m.Model is not null ).GroupBy( m => System.IO.Path.GetFileNameWithoutExtension( m.Model.Name ) ) ) o.Add( rn[0] + " " + m.Key + ": " + string.Join( " ", m.Take( 30 ).Select( q => $"{q.WorldPosition.x / U:0.0},{q.WorldPosition.y / U:0.0},{q.WorldPosition.z / U:0.0}" ) ) );
o.Add( "meshes: " + string.Join( ", ", r.GetAllObjects( true ).Where( g => g.Components.Get<MeshComponent>() is not null ).GroupBy( g => (g.Parent == r ? "" : g.Parent.Name + "/") + System.Text.RegularExpressions.Regex.Replace( g.Name, "-?[0-9][-0-9, ]*", "#" ) ).Select( g => g.Key + " x" + g.Count() ) ) );
o.Add( "lights " + r.GetAllObjects( true ).Count( g => g.Components.Get<PointLight>() is not null ) ); }
return string.Join( "\n", o );
