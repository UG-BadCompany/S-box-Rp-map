#line 1 "save_probe.cs"
var ses = Editor.SceneEditorSession.Active; var s = ses.Scene;
var a = Editor.AssetSystem.FindByPath( "scenes/ironvale_county.scene" );
return new { type = s.GetType().Name, s.Name, src = s.Source?.ResourcePath, asset = a?.AbsolutePath, roots = s.Children.Count, objects = s.GetAllObjects( true ).Count(), ses.HasUnsavedChanges,
 sessions = Editor.SceneEditorSession.All.Select( x => new { x.Scene.Name, src = x.Scene.Source?.ResourcePath, n = x.Scene.GetAllObjects( true ).Count(), x.HasUnsavedChanges } ).ToArray(),
 flags = s.Children.Select( c => c.Name + ": " + c.Flags ).ToArray() };