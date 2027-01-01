// Which member names in the ironvale scripts are also names of engine types? The script compiler takes "Kind[ i ]" for a type if two such types exist, and which types exist differs from session to session.
// Paths as for living_lint.cs. Run: python sb.py cs living_names.cs
var types = AppDomain.CurrentDomain.GetAssemblies().SelectMany( a => { try { return a.GetTypes(); } catch { return new Type[0]; } } ).Where( t => t.IsPublic || t.IsNestedPublic ).GroupBy( t => t.Name.Split( '`' )[0] ).ToDictionary( g => g.Key, g => g.Select( t => t.FullName ).Distinct().ToArray() ); var o = new List<string>();
foreach ( var path in System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/living_lint.txt" ) ).Where( l => l.Trim() != "" ) )
{
	var src = System.Text.RegularExpressions.Regex.Replace( System.IO.File.ReadAllText( path.Trim() ), "//.*|\"[^\"]*\"", "" );
	var own = System.Text.RegularExpressions.Regex.Matches( src, @"(?:public|\bvoid|\bfloat|\bint|\bstatic|\bconst|\bbool|\bstring)\s+(?:static\s+|readonly\s+|const\s+)*(?:[\w\.<>\[\]\?]+\s+)?([A-Z]\w*)\s*(?:\{|\(|=|;|,)" ).Select( m => m.Groups[1].Value ).Distinct();
	foreach ( var n in own ) if ( types.TryGetValue( n, out var t ) && !n.StartsWith( "Ironvale" ) ) o.Add( $"{System.IO.Path.GetFileName( path )}: {n} = {t.Length} types, {string.Join( ", ", t.Take( 3 ) )}" );
}
return o.Count == 0 ? "no clashes" : string.Join( "\n", o );
