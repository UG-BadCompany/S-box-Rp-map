// Tells the map which machine of the user's add-on ArcadeWorks (Workshop 3866894407) belongs on which place of the Lucky Gull. Run after harbour2.cs, master scene open:
//   python sb.py cs arcade_fill.cs
// Every place under "Arcade Places" carries the name of its machine as a tag (arcade_plan.py > arcade_plan.txt > harbour2.cs). Names, positions and directions go into a component IronvaleAddons
// (Assets/scripts/ironvale_addons.csx) under the root "Add-on Arcade", beside the casino's "Add-on Places". Without the add-on nothing happens and the places stay empty.
var ses = Editor.SceneEditorSession.Active; var s = ses.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" || Game.IsPlaying ) throw new Exception( "open the master scene, not playing" );
using var scope = s.Push(); var type = TypeLibrary.GetType( "IronvaleAddons" ) ?? throw new Exception( "ironvale_addons.csx did not compile" ); if ( type.GetProperty( "What" ) is null ) throw new Exception( "ironvale_addons.csx is the old version" );
var ids = System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/arcade_plan.txt" ) ).Where( l => l.Length > 0 ).Select( l => l.Split( ' ' )[0] ).ToArray();
var home = s.Children.First( g => g.Name == "Arcade Places" ); var names = new List<string>(); var spots = new List<Vector3>(); var yaws = new List<float>();
foreach ( var id in ids ) { var g = home.Children.Where( g => g.Tags.Has( "addon_place" ) && g.Tags.Has( id ) ).ToArray(); if ( g.Length != 1 ) throw new Exception( id + ": " + g.Length + " places, expected 1; run harbour2.cs" ); names.Add( id ); spots.Add( g[0].WorldPosition ); yaws.Add( g[0].WorldRotation.Angles().yaw ); }
if ( names.Count != 32 || home.Children.Count != 32 ) throw new Exception( $"{names.Count} machines, {home.Children.Count} places, expected 32" );
foreach ( var g in s.Children.Where( g => g.Name == "Add-on Arcade" ).ToArray() ) g.DestroyImmediate();
var root = new GameObject( true, "Add-on Arcade" ); root.NetworkMode = NetworkMode.Snapshot; var c = root.Components.Create( type, false ); void Set( string n, object v ) => c.GetType().GetProperty( n ).SetValue( c, v );
Set( "What", "arcade machines" ); Set( "PrefabFolder", "arcadeworks/prefabs/" ); Set( "ItemType", "ArcadeWorksSpot" ); Set( "ItemNames", names ); Set( "ItemSpots", spots ); Set( "ItemYaws", yaws ); c.Enabled = true; ses.HasUnsavedChanges = true;
return new { filled = names.Count, names, yaws };
