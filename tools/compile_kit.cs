// Registers and compiles the Ironvale kit (kit_core.py) and reports what the engine made of it. Does not touch the scene.
var sub = "ironvale_kit"; var assets = Project.Current.GetAssetsPath(); var bad = new List<string>(); var wait = new List<string>();
foreach ( var (kind, ext) in new[] { ("materials", "*.png"), ("materials", "*.vmat"), ("models", "*.vmdl") } )
{
	var folder = System.IO.Path.Combine( assets, kind, sub ); if ( !System.IO.Directory.Exists( folder ) ) continue;
	foreach ( var p in System.IO.Directory.GetFiles( folder, ext ) ) { if ( Editor.AssetSystem.FindByPath( p ) is null ) Editor.AssetSystem.RegisterFile( p ); if ( ext != "*.png" ) wait.Add( p ); }
}
// The editor's content build compiles new and changed files in the background and refuses other compiles meanwhile, so wait for it first.
bool Old( string p ) => !System.IO.File.Exists( p + "_c" ) || System.IO.File.GetLastWriteTimeUtc( p + "_c" ) < System.IO.File.GetLastWriteTimeUtc( p );
for ( int i = 0; i < 44 && wait.Any( Old ); i++ ) { cancellationToken.ThrowIfCancellationRequested(); await System.Threading.Tasks.Task.Delay( 500 ); }
foreach ( var p in wait.Where( Old ).Take( 60 ) ) { var a = Editor.AssetSystem.FindByPath( p ); if ( !(a?.Compile( true ) ?? false) ) bad.Add( System.IO.Path.GetFileName( p ) ); }
var rows = new List<string>();
foreach ( var p in System.IO.Directory.GetFiles( System.IO.Path.Combine( assets, "models", sub ), "*.vmdl" ) )
{
	var m = Model.Load( $"models/{sub}/{System.IO.Path.GetFileName( p )}" ); if ( m is null || m.IsError ) { bad.Add( "error model " + System.IO.Path.GetFileName( p ) ); continue; }
	var s = m.Bounds.Size / 39.37f; rows.Add( $"{m.Name.Split( '/' ).Last()}: {s.x:0.00} x {s.y:0.00} x {s.z:0.00} m, {m.Materials.Length} materials, versions {string.Join( "/", Enumerable.Range( 0, m.MaterialGroupCount ).Select( i => m.GetMaterialGroupName( i ) ) )}, solid {m.Physics?.Parts.Count ?? 0}" );
}
return new { stillOld = wait.Count( Old ), bad = bad.Take( 30 ).ToArray(), models = rows.Count, rows };
