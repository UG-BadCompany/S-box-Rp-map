// Puts the object "Clock Control" (component IronvaleClockControl, Assets/scripts/ironvale_clock_control.csx) into the open master. Safe to run again; the bake carries it over.
//   python sb.py cs clock_control.cs        test of the arithmetic: python sb.py cs clock_test.cs
var ses = Editor.SceneEditorSession.Active; var s = ses.Scene; if ( Game.IsPlaying || s.Source?.ResourcePath is not ("scenes/ironvale_county.scene" or "scenes/ironvale_play.scene") ) throw new Exception( "open the master or the play scene, not playing" );
var type = TypeLibrary.GetType( "IronvaleClockControl" ) ?? throw new Exception( "ironvale_clock_control.csx did not compile" );
using var scope = s.Push(); foreach ( var g in s.Children.Where( g => g.Name == "Clock Control" ).ToArray() ) g.DestroyImmediate();
var root = new GameObject( true, "Clock Control" ); root.Components.Create( type ); root.NetworkMode = NetworkMode.Object; ses.HasUnsavedChanges = true; return new { root.Name, mode = root.NetworkMode.ToString(), dayNight = s.GetAllComponents<Component>().Count( c => c.GetType().Name == "IronvaleDayNight" ) };
