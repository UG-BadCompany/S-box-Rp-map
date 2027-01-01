// Compiles the three test models of far_install.py tests, material first. Does not touch the scene.
var assets = Project.Current.GetAssetsPath(); var rows = new List<string>(); var clock = System.Diagnostics.Stopwatch.StartNew();
foreach ( var f in new[] { "materials/ironvale_far/far.vmat", "models/ironvale_opt_test/opt_test_shell.vmdl", "models/ironvale_opt_test/opt_test_dot.vmdl", "models/ironvale_opt_test/opt_test_hidden.vmdl" }.Select( n => System.IO.Path.Combine( assets, n ) ) )
{
	var a = Editor.AssetSystem.FindByPath( f ) ?? Editor.AssetSystem.RegisterFile( f );
	var old = !System.IO.File.Exists( f + "_c" ) || System.IO.File.GetLastWriteTimeUtc( f + "_c" ) < System.IO.File.GetLastWriteTimeUtc( f );
	var ok = !old || a.Compile( true );
	rows.Add( $"{System.IO.Path.GetFileName( f )}: accepted {ok}, compiled file {System.IO.File.Exists( f + "_c" )}, {clock.Elapsed.TotalSeconds:0.0} s" );
}
return rows;
