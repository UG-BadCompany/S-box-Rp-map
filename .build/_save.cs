#line 1 "save.cs"
// The only safe way to save: script edits do not mark the scene dirty, and save_scene then silently skips the write.
if ( Game.IsPlaying ) return "skipped: play mode is running"; // never write the runtime copy over the map
var ses = Editor.SceneEditorSession.Active;
if ( ses.Scene.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "Open scenes/ironvale_county.scene first" );
var file = Editor.AssetSystem.FindByPath( "scenes/ironvale_county.scene" ).AbsolutePath;
var before = System.IO.File.GetLastWriteTimeUtc( file ); var sw = System.Diagnostics.Stopwatch.StartNew();
ses.HasUnsavedChanges = true;
ses.Save( false );
var info = new System.IO.FileInfo( file );
if ( info.LastWriteTimeUtc <= before ) throw new Exception( "Save did not write the file" );
return new { file, megabytes = info.Length / 1048576f, objects = ses.Scene.GetAllObjects( true ).Count(), seconds = sw.Elapsed.TotalSeconds };