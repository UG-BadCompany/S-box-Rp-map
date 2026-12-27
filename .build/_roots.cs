#line 1 "roots.cs"
var sc = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f;
return sc.Children.Select( g => { var b = g.GetBounds(); return $"{g.Name}: {g.GetAllObjects( true ).Count()} at {(g.WorldPosition / U)} size {(b.Size / U)}"; } ).ToArray();
