// Makes the open editor take changed numbers from ironvale_data.csx (it keeps old values of a changed file otherwise; a fresh start of the editor or game does not need this).
// Removes the root "Living Map" first, so run living.cs again afterwards. Run: python sb.py cs living_refresh.cs
var sc = Editor.SceneEditorSession.Active.Scene; using var scope = sc.Push(); foreach ( var g in sc.Children.Where( g => g.Name == "Living Map" ).ToArray() ) g.DestroyImmediate();
var s = Game.Scripting; s.RemoveFile( "scripts/ironvale_data.csx" ); object r = s.LoadFile( "scripts/ironvale_data.csx", System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.GetAssetsPath(), "scripts/ironvale_data.csx" ) ) );
return "loaded: " + r.GetType().GetProperty( "Success" ).GetValue( r );
