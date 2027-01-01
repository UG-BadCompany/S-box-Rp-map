// Compiles the files named in .build/opt/compile.txt (paths under Assets, one a line) that are newer than their compiled form, for at most 40 s a call. Touches no scene.
// The editor refuses a compile while its own content build runs, so this waits for the gaps; what that build compiles meanwhile counts as well. Called by far_all.py until nothing waits.
var assets = Project.Current.GetAssetsPath(); var clock = System.Diagnostics.Stopwatch.StartNew(); int here = 0, refused = 0; string last = null;
bool Old( string f ) { var c = new System.IO.FileInfo( f + "_c" ); return !c.Exists || c.LastWriteTimeUtc < System.IO.File.GetLastWriteTimeUtc( f ); }
var files = System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/opt/compile.txt" ) ).Where( l => l.Length > 0 ).Select( l => System.IO.Path.Combine( assets, l ) ).ToArray(); var todo = files.Where( Old ).ToList(); int before = todo.Count;
foreach ( var f in todo ) if ( Editor.AssetSystem.FindByPath( f ) is null ) { Editor.AssetSystem.RegisterFile( f ); if ( clock.Elapsed.TotalSeconds > 15 ) break; }
for ( int i = 0; todo.Count > 0 && clock.Elapsed.TotalSeconds < 40; )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( i >= todo.Count ) { i = 0; todo.RemoveAll( f => !Old( f ) ); if ( todo.Count == 0 ) break; }
	var f = todo[i]; if ( !Old( f ) ) { todo.RemoveAt( i ); continue; }
	var a = Editor.AssetSystem.FindByPath( f ); if ( a is not null && a.Compile( true ) && !Old( f ) ) { here++; todo.RemoveAt( i ); if ( here % 20 == 0 ) await System.Threading.Tasks.Task.Delay( 1 ); continue; }
	refused++; last = f; i++; await System.Threading.Tasks.Task.Delay( 400 );
}
var left = files.Where( Old ).ToArray(); return new { total = files.Length, waiting = left.Length, compiledHere = here, compiledByEditor = Math.Max( 0, before - left.Length - here ), refused, example = left.Length > 0 ? System.IO.Path.GetFileName( last ?? left[0] ) : null, seconds = clock.Elapsed.TotalSeconds };
