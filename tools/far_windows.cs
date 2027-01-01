// Step 3 of the far windows, started by far_windows.py install, on the open PLAY scene. Puts the sheets of far_windows_make.py under the root "Far Windows", switched off,
// and joins each as a circuit of its own to the end of the lists of IronvaleDayNight, which then switches them like all other lit windows. The .csx files stay as they are.
// Safe to repeat: what an earlier run added is taken out first. "off" in .build/opt/far/win/mode.txt only takes out. Does not save: save_play.cs does.
var ses = Editor.SceneEditorSession.Active; var s = ses.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_play.scene" || Game.IsPlaying ) throw new Exception( "open scenes/ironvale_play.scene, not playing" );
using var scope = s.Push(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/opt/far/win/" ); bool off = System.IO.File.Exists( dir + "mode.txt" ) && System.IO.File.ReadAllText( dir + "mode.txt" ).Trim() == "off"; const string ROOT = "Far Windows";
var ty = TypeLibrary.GetType( "IronvaleDayNight" )?.TargetType ?? throw new Exception( "IronvaleDayNight did not compile" ); var c = s.GetAllObjects( false ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType() == ty );
T Get<T>( string n ) => (T)ty.GetProperty( n ).GetValue( c ); void Set( string n, object v ) => ty.GetProperty( n ).SetValue( c, v );
var kinds = ((Array)TypeLibrary.GetType( "IronvaleData" ).TargetType.GetField( "Kinds" ).GetValue( null )).Cast<object>().Select( k => (string)k.GetType().GetField( "Name" ).GetValue( k ) ).ToList();
var panes = Get<List<GameObject>>( "Panes" ).ToList(); var paneFirst = Get<List<int>>( "PaneFirst" ).ToList(); var lensFirst = Get<List<int>>( "LensFirst" ).ToList(); var glowFirst = Get<List<int>>( "GlowFirst" ).ToList(); var kind = Get<List<int>>( "CircuitKind" ).ToList(); var seed = Get<List<int>>( "CircuitSeed" ).ToList();

// out with the last run: its panes stand at the end, one circuit each
int old = 0; while ( panes.Count > 0 && (!panes[^1].IsValid() || panes[^1].Root.Name == ROOT) ) { if ( !panes[^1].IsValid() ) throw new Exception( "a pane of the list is gone: living.cs, bake.py and far_all.py must run again" ); panes.RemoveAt( panes.Count - 1 ); old++; }
if ( panes.Any( p => p.IsValid() && p.Root.Name == ROOT ) ) throw new Exception( "far windows stand in the middle of the list" );
foreach ( var l in new[] { kind, seed } ) l.RemoveRange( l.Count - old, old ); foreach ( var l in new[] { paneFirst, lensFirst, glowFirst } ) l.RemoveRange( l.Count - old, old );
int n = kind.Count; if ( seed.Count != n || paneFirst.Count != n + 1 || lensFirst.Count != n + 1 || glowFirst.Count != n + 1 || paneFirst[^1] != panes.Count ) throw new Exception( $"the lists do not fit together: {n} circuits, {seed.Count} seeds, {paneFirst.Count}/{lensFirst.Count}/{glowFirst.Count} starts, {panes.Count} panes" );
var rows = off ? new System.Text.Json.JsonElement[0] : System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir + "list.json" ) ).RootElement.EnumerateArray().ToArray();
var models = rows.Select( r => Model.Load( $"models/ironvale/far_windows/{r.GetProperty( "name" ).GetString()}.vmdl" ) ).ToArray(); int bad = models.Count( m => m is null || m.IsError ); if ( bad > 0 ) throw new Exception( $"nothing changed: {bad} models missing" );
foreach ( var g in s.Children.Where( g => g.Name == ROOT ).ToArray() ) g.DestroyImmediate();
int windows = 0, count = 0; if ( !off )
{
	var root = new GameObject( true, ROOT ); root.Tags.Add( "world" ); root.NetworkMode = NetworkMode.Snapshot;
	for ( int i = 0; i < rows.Length; i++ )
	{
		var r = rows[i]; var k = kinds.IndexOf( r.GetProperty( "kind" ).GetString() ); if ( k < 0 ) throw new Exception( "no lamp kind " + r.GetProperty( "kind" ) ); var at = r.GetProperty( "at" ).EnumerateArray().Select( v => v.GetSingle() ).ToArray();
		var g = new GameObject( false, r.GetProperty( "name" ).GetString() ); g.Parent = root; g.WorldPosition = new Vector3( at[0], at[1], at[2] ); g.Tags.Add( "world" ); g.NetworkMode = NetworkMode.Snapshot; var q = g.Components.Create<ModelRenderer>(); q.Model = models[i]; q.RenderType = ModelRenderer.ShadowRenderType.Off;
		panes.Add( g ); kind.Add( k ); seed.Add( r.GetProperty( "seed" ).GetInt32() ); paneFirst.Add( panes.Count ); lensFirst.Add( lensFirst[^1] ); glowFirst.Add( glowFirst[^1] ); if ( r.GetProperty( "group" ).GetString()[0] == 'w' ) { windows++; count += r.GetProperty( "panes" ).GetInt32(); }
	}
}
Set( "Panes", panes ); Set( "PaneFirst", paneFirst ); Set( "LensFirst", lensFirst ); Set( "GlowFirst", glowFirst ); Set( "CircuitKind", kind ); Set( "CircuitSeed", seed ); ses.HasUnsavedChanges = true;
return new { off, takenOut = old, windowSheets = windows, panes = count, lightPools = rows.Length - windows, circuitsBefore = n, circuits = kind.Count, objects = s.GetAllObjects( false ).Count() };
