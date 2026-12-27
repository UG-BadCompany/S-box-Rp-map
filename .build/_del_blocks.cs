#line 1 "del_blocks.cs"
var ses = Editor.SceneEditorSession.Active; var s = ses.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" || Game.IsPlaying ) throw new Exception( "open the Ironvale master, not playing" );
var ids = new[] { "63685b47-34be-4017-bb54-099ead109185", "c96f3d5c-f494-4b36-a1ae-3d2c48aa2dab", "3cbfd5cb-e7d0-44d9-9a9d-263d59538273" }; var gone = new List<string>(); int before = s.GetAllObjects( false ).Count();
foreach ( var g in s.Children.Where( g => g.Name == "Block" && ids.Contains( g.Id.ToString() ) && g.Children.Count == 0 ).ToArray() ) { gone.Add( g.Id.ToString() ); g.DestroyImmediate(); }
return new { deleted = gone, objectsBefore = before, objectsAfter = s.GetAllObjects( false ).Count(), otherBlocksLeft = s.Children.Where( g => g.Name == "Block" ).Select( g => g.Id.ToString() ).ToArray() };
