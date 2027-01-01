// Registers and compiles the sheet, the material and the models of signs_make.py, about 22 s per call. Repeat until "waiting" is 0. Does not touch the scene.
var assets = Project.Current.GetAssetsPath(); var clock = System.Diagnostics.Stopwatch.StartNew(); int now = 0; string why = null;
bool Old( string p ) => !System.IO.File.Exists( p + "_c" ) || System.IO.File.GetLastWriteTimeUtc( p + "_c" ) < System.IO.File.GetLastWriteTimeUtc( p );
var mats = System.IO.Path.Combine( assets, "materials", "ironvale_signs" ); foreach ( var n in new[] { "board_color.png", "board_rough.png", "board_metal.png" } ) { var p = System.IO.Path.Combine( mats, n ); if ( Editor.AssetSystem.FindByPath( p ) is null ) Editor.AssetSystem.RegisterFile( p ); }
var used = new HashSet<string>( System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/signs/place.json" ) ) ).RootElement.EnumerateArray().Select( e => System.IO.Path.GetFileName( e.GetProperty( "model" ).GetString() ) ) );
var all = new[] { System.IO.Path.Combine( mats, "board.vmat" ) }.Concat( System.IO.Directory.GetFiles( System.IO.Path.Combine( assets, "models", "ironvale_signs" ), "*.vmdl" ).Where( p => used.Contains( System.IO.Path.GetFileName( p ) ) ) ).ToArray();
foreach ( var p in all.Where( Old ) )
{
	cancellationToken.ThrowIfCancellationRequested(); var a = Editor.AssetSystem.FindByPath( p ) ?? Editor.AssetSystem.RegisterFile( p ); if ( clock.Elapsed.TotalSeconds > 22 ) continue;
	if ( a?.Compile( true ) ?? false ) now++; else { why = System.IO.Path.GetFileName( p ); break; }   // a content build is running: come back in a minute
}
return new { compiled = now, of = all.Length, waiting = all.Count( Old ), firstRefused = why, seconds = clock.Elapsed.TotalSeconds };
