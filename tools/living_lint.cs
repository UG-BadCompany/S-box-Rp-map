// Checks script drafts outside the project against the engine's script rules, without loading them. Paths, one per line, in .build/living_lint.txt. Run: python sb.py cs living_lint.cs
var s = Game.Scripting; var t = s.GetType(); var rows = new List<string>();
var a = t.GetMethods().Where( m => m.Name == "Analyze" ).ToArray();
foreach ( var path in System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/living_lint.txt" ) ).Where( l => l.Trim() != "" ) )
{
	var src = System.IO.File.ReadAllText( path.Trim() ); var name = "scripts/" + System.IO.Path.GetFileName( path.Trim() ); object r = null;
	foreach ( var m in a ) { var ps = m.GetParameters(); var args = ps.Select( p => p.ParameterType == typeof( string ) ? (p.Name.Contains( "ath" ) || p.Name.Contains( "ame" ) ? name : src) : p.HasDefaultValue ? p.DefaultValue : null ).ToArray(); try { r = m.Invoke( s, args ); break; } catch ( Exception e ) { rows.Add( e.InnerException?.Message ?? e.Message ); } }
	rows.Add( name + ": " + r ); if ( r is System.Collections.IEnumerable l and not string ) foreach ( var d in l ) rows.Add( "   " + d ); else if ( r is not null ) foreach ( var p in r.GetType().GetProperties().Where( p => p.Name.Contains( "Diag" ) || p.PropertyType == typeof( bool ) ) ) { var v = p.GetValue( r ); rows.Add( $"   {p.Name}: {v}" ); if ( v is System.Collections.IEnumerable q and not string ) foreach ( var d in q ) rows.Add( "      " + d ); }
}
return string.Join( "\n", rows );
