// Registers and compiles materials/ironvale_living, models/ironvale_living and the lit window models. Does not touch the scene. Run again while "waiting" is above 0.
var assets = Project.Current.GetAssetsPath(); var files = new List<string>();
foreach ( var (sub, ext) in new[] { ("materials/ironvale_living", "*.png"), ("materials/ironvale_living", "*.vmat"), ("models/ironvale_living", "*.vmdl"), ("models/ironvale/living_panes", "*.vmdl") } ) { var d = System.IO.Path.Combine( assets, sub ); if ( System.IO.Directory.Exists( d ) ) foreach ( var p in System.IO.Directory.GetFiles( d, ext ) ) { if ( Editor.AssetSystem.FindByPath( p ) is null ) Editor.AssetSystem.RegisterFile( p ); if ( ext != "*.png" ) files.Add( p ); } }
bool Old( string p ) => !System.IO.File.Exists( p + "_c" ) || System.IO.File.GetLastWriteTimeUtc( p + "_c" ) < System.IO.File.GetLastWriteTimeUtc( p );
for ( int i = 0; i < 6 && files.Any( Old ); i++ ) { cancellationToken.ThrowIfCancellationRequested(); await System.Threading.Tasks.Task.Delay( 500 ); }
var clock = System.Diagnostics.Stopwatch.StartNew(); int tried = 0; foreach ( var p in files.Where( Old ).ToArray() ) { if ( clock.Elapsed.TotalSeconds > 10 ) break; Editor.AssetSystem.FindByPath( p )?.Compile( true ); tried++; }
var bad = files.Where( p => p.EndsWith( ".vmdl" ) && !Old( p ) ).Where( p => { var m = Model.Load( System.IO.Path.GetRelativePath( assets, p ).Replace( '\\', '/' ) ); return m is null || m.IsError; } ).Select( System.IO.Path.GetFileName ).Take( 20 ).ToArray();
return new { files = files.Count, waiting = files.Count( Old ), tried, bad };
