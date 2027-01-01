// Tests ironvale_clock_control.csx and, in memory only, ironvale_sguard.csx against S&Guard's own sgcommands.csx and sgcore.csx (read from the Workshop folder, taken out again at the end). Changes nothing in the scene.
var o = new List<string>(); var sys = Game.Scripting; Type T( string n ) => TypeLibrary.GetType( n )?.TargetType; const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance;
var time = T( "IronvaleTime" ); var st = time.GetField( "State", F ).GetValue( null ); void S( string n, object v ) => st.GetType().GetField( n ).SetValue( st, v ); float H( double now ) => (float)time.GetMethod( "HourAt", F ).Invoke( null, new object[] { now } );
var plain = T( "IronvaleDayNight" ).GetMethod( "HourAt", F ); int wrong = 0; void Is( string what, float a, float b ) { if ( MathF.Abs( a - b ) > .02f ) { wrong++; o.Add( $"WRONG {what}: {a} not {b}" ); } }
try
{
	for ( double t = 0; t < 6000; t += 333 ) Is( "normal " + t, H( t ), (float)plain.Invoke( null, new object[] { t } ) );
	S( "Custom", true ); S( "AnchorAt", 1000.0 ); S( "DayMinutes", 10f ); S( "NightMinutes", 5f ); S( "AnchorHour", 6f ); Is( "sunrise", H( 1000 ), 6 ); Is( "noon", H( 1000 + 600 * 6 / 14.0 ), 12 ); Is( "sunset", H( 1600 ), 20 ); Is( "midnight", H( 1600 + 300 * .4 ), 0 ); Is( "next sunrise", H( 1900 ), 6 );
	S( "AnchorHour", 22.5f ); Is( "night", H( 1000 ), 22.5f ); Is( "clock before the anchor", H( 1000 - 900 ), 22.5f ); S( "AnchorHour", 2f ); Is( "two", H( 1000 ), 2 ); Is( "two to six", H( 1000 + 300 * .4 ), 6 ); S( "Stopped", true ); Is( "stopped", H( 99999 ), 2 );
	o.Add( "day in the editor: " + (string)time.GetMethod( "Day", F ).Invoke( null, null ) );
}
finally { S( "Custom", false ); S( "Stopped", false ); S( "Blackout", false ); }
var dir = @"C:\Program Files (x86)\Steam\steamapps\workshop\content\590830\3866200373\sguard\code\"; var mine = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.GetAssetsPath(), "scripts/ironvale_sguard.csx" ) );
if ( T( "SgPack" ) is null && System.IO.File.Exists( dir + "sgcommands.csx" ) ) try
{
	o.Add( "bridge without S&Guard: type " + (T( "IronvalePack" ) is null ? "absent" : "there") + ", day and night " + (T( "IronvaleDayNight" ) is null ? "GONE" : "there") );
	foreach ( var f in new[] { "sgcore.csx", "sgcommands.csx" } ) { /* this project does not know Sandbox's Player */ var r = sys.LoadFile( "zz_" + f, System.IO.File.ReadAllText( dir + f ).Replace( "List<Player>", "List<GameObject>" ) ); o.Add( f + " " + r.Success + " " + string.Join( "; ", r.Diagnostics.Select( d => d.FilePath + ": " + d.Message ).Take( 3 ) ) ); }
	if ( T( "IronvalePack" ) is null ) { var r = sys.LoadFile( "zz_bridge.csx", mine ); o.Add( "bridge given again " + r.Success + " " + string.Join( "; ", r.Diagnostics.Select( d => d.Message ).Take( 3 ) ) ); } else o.Add( "bridge came by itself" );
	var w = Activator.CreateInstance( T( "SgWords" ) ); var p = Activator.CreateInstance( T( "IronvalePack" ) ); p.GetType().GetMethod( "Add" ).Invoke( p, new[] { w } );
	foreach ( var c in (System.Collections.IEnumerable)w.GetType().GetField( "Commands" ).GetValue( w ) ) o.Add( c.GetType().GetMethod( "Usage" ).Invoke( c, null ) + " " + c.GetType().GetField( "Level" ).GetValue( c ) );
}
catch ( Exception e ) { o.Add( (e.InnerException ?? e).ToString()[..Math.Min( 600, (e.InnerException ?? e).ToString().Length )] ); }
finally { foreach ( var f in new[] { "zz_bridge.csx", "scripts/ironvale_sguard.csx", "zz_sgcommands.csx", "zz_sgcore.csx" } ) { var r = sys.RemoveFile( f ); if ( !r.Published && r.Diagnostics.Count > 0 && f != "zz_bridge.csx" ) o.Add( f + " not removed: " + string.Join( ";", r.Diagnostics.Select( d => d.Message ) ) ); } }
sys.LoadFile( "scripts/ironvale_sguard.csx", mine ); o.Add( "after: SgPack " + (T( "SgPack" ) is null ? "gone" : "STILL THERE") + ", day and night " + (T( "IronvaleDayNight" ) is null ? "GONE" : "there") ); return new { wrong, o };
