#line 1 "mine_far.cs"
var sc = Editor.SceneEditorSession.Active.Scene; float u = 39.37008f;
var far = sc.Children.First( g => g.Name == "Copperhead Mine" ).GetAllObjects( true ).Where( g => g.Components.GetAll().Any() && (g.GetBounds().Mins.x / u < -950 || g.GetBounds().Mins.y / u < -1100) ).Take( 10 ).Select( g => new { g.Name, parent = g.Parent.Name, pos = (g.WorldPosition / u).ToString(), min = (g.GetBounds().Mins / u).ToString(), max = (g.GetBounds().Maxs / u).ToString(), comps = string.Join( ",", g.Components.GetAll().Select( c => c.GetType().Name ) ) } ).ToArray();
var ladders = sc.GetAllComponents<ModelRenderer>().Where( m => (m.Model?.ResourcePath ?? "").Contains( "dev/ladder" ) ).Select( m => new { name = m.GameObject.Name, root = m.GameObject.Root.Name, pos = (m.WorldPosition / u).ToString() } ).ToArray();
return new { far, ladders };
