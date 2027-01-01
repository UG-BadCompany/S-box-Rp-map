// Shows the lights of Fuse and The Freight Room in the editor, without play mode. .build/club_look.txt: "show SWITCHES MOOD COLOURS SPEED seconds eyex eyey eyez (metres)" or "off" (always end with off). Used by club_look.py.
var sc = Editor.SceneEditorSession.Active.Scene; using var scope = sc.Push(); var w = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/club_look.txt" ) ).Trim().Split( ' ' ); var rows = new List<string>(); var day = sc.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == "IronvaleDayNight" ); const System.Reflection.BindingFlags ALL = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic; float N( int i ) => float.Parse( w[i], System.Globalization.CultureInfo.InvariantCulture );
foreach ( var c in sc.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).Where( c => c.GetType().Name == "IronvaleClub" ).ToArray() )
{
	var t = c.GetType(); void Set( string n, object v ) => t.GetProperty( n ).SetValue( c, v );
	if ( w[0] == "off" ) { t.GetMethod( "Away" ).Invoke( c, null ); Set( "Switches", 25 ); Set( "Mood", 0 ); Set( "Colours", 1 ); Set( "Speed", 0 ); continue; }
	Set( "Switches", (int)N( 1 ) ); Set( "Mood", (int)N( 2 ) ); Set( "Colours", (int)N( 3 ) ); Set( "Speed", (int)N( 4 ) ); t.GetMethod( "Show" ).Invoke( c, new object[] { (double)N( 5 ), new Vector3( N( 6 ), N( 7 ), N( 8 ) ) * 39.37f } ); rows.Add( (string)t.GetMethod( "Report" ).Invoke( c, null ) );
}
if ( w[0] == "off" ) foreach ( var g in sc.Children.Where( g => g.Name == "Club lights here" ).ToArray() ) g.DestroyImmediate();
if ( w[0] == "off" ) { if ( System.IO.File.Exists( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/club_night.txt" ) ) ) day.GetType().GetMethod( "Restore", ALL ).Invoke( day, null ); } else if ( w.Length > 9 ) day.GetType().GetMethod( "Preview", ALL ).Invoke( day, new object[] { N( 9 ), new Vector3( N( 6 ), N( 7 ), N( 8 ) ) * 39.37f } );
return rows;
