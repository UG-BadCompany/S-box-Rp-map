// LEAD ONLY, last step of far_all.py. Puts the far shells (far_build.py) into the PLAY scene, sets the mesh groups of patched models back to their default and saves.
// Safe to repeat: everything it makes is under the root "Far Shells". Undo: "off" in .build/opt/far/mode.txt and run again (removes the root and saves).
// Only renderers are added, no colliders: collision stays with the real parts, whose models keep it at every detail level. The root "Elevators" is not touched.
const System.Reflection.BindingFlags ANY = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
var switchOf = typeof( Model ).GetMethod( "GetLodSwitchDistances", ANY ); var maskOf = typeof( Model ).GetProperty( "DefaultBodyGroupMask", ANY ); if ( switchOf is null || maskOf is null ) throw new Exception( "the engine changed: GetLodSwitchDistances or DefaultBodyGroupMask is gone" );
var ses = Editor.SceneEditorSession.Active; var s = ses.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_play.scene" || Game.IsPlaying ) throw new Exception( "open scenes/ironvale_play.scene, not playing" );
using var scope = s.Push(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/opt/far" ); var modeFile = dir + "/mode.txt"; bool off = System.IO.File.Exists( modeFile ) && System.IO.File.ReadAllText( modeFile ).Trim() == "off";
var models = new Dictionary<string, (Model m, Vector3 at)>(); var wrong = new List<string>();
if ( !off ) foreach ( var c in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir + "/cells.json" ) ).RootElement.EnumerateObject() )
{
	if ( !c.Value.TryGetProperty( "at", out var at ) ) continue; var m = Model.Load( $"models/ironvale/far/cell_{c.Name}.vmdl" ); var p = at.EnumerateArray().Select( v => v.GetSingle() ).ToArray();
	if ( m is null || m.IsError || ((float[])switchOf.Invoke( m, null )).Length < 2 ) wrong.Add( c.Name ); else models[c.Name] = (m, new Vector3( p[0], p[1], p[2] ));	// without levels a shell would show close by
}
if ( wrong.Count > 0 ) throw new Exception( $"nothing changed: {wrong.Count} shells missing or without levels ({string.Join( " ", wrong.Take( 5 ) )})" );
foreach ( var old in s.Children.Where( g => g.Name == "Far Shells" ).ToArray() ) old.DestroyImmediate();
if ( !off )
{
	var root = new GameObject( true, "Far Shells" ); root.Tags.Add( "world" ); root.NetworkMode = NetworkMode.Snapshot;
	foreach ( var (name, q) in models )
	{
		var g = new GameObject( false, "Shell " + name ); g.Parent = root; g.WorldPosition = q.at; g.Tags.Add( "world" ); g.NetworkMode = NetworkMode.Snapshot; var r = g.Components.Create<ModelRenderer>(); r.Model = q.m; g.Enabled = true;
	}
}
// A renderer saved before its model was patched shows "all groups", so the last level would draw its one triangle instead of nothing.
int groups = 0; foreach ( var r in s.GetAllComponents<ModelRenderer>().ToArray() ) { if ( r.Model is null || r.BodyGroups != ulong.MaxValue || r.GameObject.Root.Name == "Elevators" ) continue; var d = (ulong)maskOf.GetValue( r.Model ); if ( d == ulong.MaxValue || d == 0 ) continue; r.BodyGroups = d; groups++; }
var file = Editor.AssetSystem.FindByPath( "scenes/ironvale_play.scene" ).AbsolutePath; var before = System.IO.File.GetLastWriteTimeUtc( file ); ses.HasUnsavedChanges = true; ses.Save( false ); if ( System.IO.File.GetLastWriteTimeUtc( file ) <= before ) throw new Exception( "not written" );
return new { off, shells = off ? 0 : models.Count, groupsSet = groups, objects = s.GetAllObjects( true ).Count(), megabytes = new System.IO.FileInfo( file ).Length / 1048576f };
