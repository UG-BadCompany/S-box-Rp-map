#line 1 "net_mode.cs"
// Everything static must be in the join snapshot: with NetworkMode.Never a joining player receives none of it.
if ( Game.IsPlaying ) throw new Exception( "stop play mode first" );
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "wrong scene" );
int changed = 0; foreach ( var g in s.GetAllObjects( true ).Where( g => g.NetworkMode == NetworkMode.Never && g.Name != "editor_camera" ).ToArray() ) { g.NetworkMode = NetworkMode.Snapshot; changed++; }
return new { changed, stillNever = s.GetAllObjects( true ).Count( g => g.NetworkMode == NetworkMode.Never ) };