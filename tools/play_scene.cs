// LEAD ONLY: starts play mode with the play scene that is open in the active tab. Run: python sb.py cs play_scene.cs    Stop with the play_stop tool.
// Why it failed before ("Couldn't find 'start.scene'"): Editor.EditorScene.PlayMode was true, which means "start the game at its StartupScene" and not "play the open scene",
// and ironvale_county.sbproj names no StartupScene, so the engine looked for its default, start.scene, which does not exist.
var session = Editor.SceneEditorSession.Active; if ( Game.IsPlaying || session?.Scene?.Source?.ResourcePath != "scenes/ironvale_play.scene" || session.HasUnsavedChanges ) throw new Exception( "open scenes/ironvale_play.scene, saved, not playing" );
var cfg = Project.Current.Config; bool had = cfg.Metadata.ContainsKey( "StartupScene" ), mode = Editor.EditorScene.PlayMode;
try
{
	Editor.EditorScene.PlayMode = false;	// play the open scene
	if ( !had ) cfg.SetMeta( "StartupScene", "scenes/ironvale_play.scene" );	// second safety, in memory only: this alone worked on 2026-12-29 at 05:16
	Editor.EditorScene.Play( session ); await System.Threading.Tasks.Task.Delay( 4000 );
	return new { Game.IsPlaying, scene = Game.ActiveScene?.Name, playModeWas = mode, scripts = Game.ActiveScene?.GetAllComponents<Component>().Where( c => c.GetType().Name.StartsWith( "Ironvale" ) ).Select( c => c.GetType().Name + (c.Active ? " active" : " off") ).ToArray() };
}
finally { if ( !had ) cfg.Metadata.Remove( "StartupScene" ); }
