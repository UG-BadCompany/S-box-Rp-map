// Registers the models and inks of letters_mesh.py and compiles what is still waiting, about 40 s per call. Run by bake.py until "waiting" is 0.
var assets = Project.Current.GetAssetsPath(); var clock = System.Diagnostics.Stopwatch.StartNew(); int now = 0; string why = null;
foreach ( var f in System.IO.Directory.GetFiles( System.IO.Path.Combine( assets, "materials/ironvale_letters" ), "*.vmat" ).Concat( System.IO.Directory.GetFiles( System.IO.Path.Combine( assets, "models/ironvale/letters" ), "*.vmdl" ) ) )
{
	if ( System.IO.File.Exists( f + "_c" ) && System.IO.File.GetLastWriteTimeUtc( f + "_c" ) >= System.IO.File.GetLastWriteTimeUtc( f ) ) continue;
	var a = Editor.AssetSystem.FindByPath( f ) ?? Editor.AssetSystem.RegisterFile( f ); if ( clock.Elapsed.TotalSeconds > 40 ) continue; if ( a.Compile( true ) ) now++; else why ??= System.IO.Path.GetFileName( f );
}
int waiting = System.IO.Directory.GetFiles( System.IO.Path.Combine( assets, "models/ironvale/letters" ), "*.vmdl" ).Count( f => !System.IO.File.Exists( f + "_c" ) ); return new { compiled = now, waiting, firstRefused = why, seconds = clock.Elapsed.TotalSeconds };
