#line 1 "blocks.cs"
var sc = Editor.SceneEditorSession.Active.Scene;
return sc.Children.Where( g => g.Name == "Block" ).Select( g => new { id = g.Id.ToString(), pos = g.WorldPosition.ToString(), size = g.GetBounds().Size.ToString(), flags = g.Flags.ToString(), tags = string.Join( ",", g.Tags.TryGetAll() ), comps = string.Join( ",", g.Components.GetAll().Select( c => c.GetType().Name ) ), faces = g.Components.Get<MeshComponent>()?.Mesh?.FaceHandles.Count() } ).ToArray();
