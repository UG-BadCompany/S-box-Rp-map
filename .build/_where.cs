#line 1 "where.cs"
// Where is the user looking? Reports the open sessions and any camera state the editor exposes. Read-only.
var a = Editor.SceneEditorSession.Active; var rows = new List<string>();
void Dump( object o, string path, int depth )
{
	if ( o is null || depth > 2 ) return;
	foreach ( var p in o.GetType().GetProperties( System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance ) )
	{
		if ( p.GetIndexParameters().Length > 0 ) continue; object v; try { v = p.GetValue( o ); } catch { continue; }
		if ( v is Vector3 or Rotation or Angles or Transform ) rows.Add( $"{path}.{p.Name} = {v}" );
		else if ( v is not null && (p.Name.Contains( "Camera" ) || p.Name.Contains( "Viewport" ) || p.Name == "State") && !v.GetType().IsPrimitive ) { if ( v is System.Collections.IEnumerable list && v is not string ) { int i = 0; foreach ( var x in list ) { Dump( x, $"{path}.{p.Name}[{i++}]", depth + 1 ); if ( i > 4 ) break; } } else Dump( v, path + "." + p.Name, depth + 1 ); }
	}
}
Dump( a, "session", 0 );
var cam = a.Scene.Children.FirstOrDefault( g => g.Name == "editor_camera" );
return new { active = a.Scene.Source?.ResourcePath, playing = Game.IsPlaying, open = Editor.SceneEditorSession.All.Select( x => x.Scene?.Source?.ResourcePath + (x.HasUnsavedChanges ? " (unsaved)" : "") ).ToArray(), editorCamera = cam is null ? null : cam.WorldPosition + " / " + cam.WorldRotation.Angles(), selection = a.Selection.Take( 5 ).Select( x => x is GameObject g ? g.Root.Name + "/" + g.Name + " " + g.WorldPosition : x?.ToString() ).ToArray(), rows = rows.Take( 40 ).ToArray() };
