// Runs day and night by hand in the editor under the clock control: night, blackout, normal again. Puts everything back. Run: python sb.py cs clock_run_test.cs
var sc = Editor.SceneEditorSession.Active.Scene; using var scope = sc.Push(); var o = new List<string>(); var F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
Component C( string n ) { var t = TypeLibrary.GetType( n ).TargetType; return sc.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType() == t ); }
object Call( Component c, string n, params object[] a ) => c.GetType().GetMethod( n, F ).Invoke( c, a );
var day = C( "IronvaleDayNight" ); var ctl = C( "IronvaleClockControl" ); void Run( string what ) { for ( int i = 0; i < 900; i++ ) { Call( ctl, "OnUpdate" ); Call( day, "OnUpdate" ); } o.Add( what + ": " + Call( day, "Report" ) ); }
try
{
	Call( day, "Prepare" ); Run( "own clock" ); Call( ctl, "Set", 22.5f, true, 32f, 16f ); Run( "night, stopped" ); ctl.GetType().GetProperty( "Blackout" ).SetValue( ctl, true ); Run( "blackout" ); ctl.GetType().GetProperty( "Blackout" ).SetValue( ctl, false ); Call( ctl, "Set", 12f, false, 10f, 5f ); Run( "noon, 10 and 5 minutes" ); Call( ctl, "Back" ); Run( "normal" );
}
catch ( Exception e ) { o.Add( "FAILED " + (e.InnerException ?? e) ); }
ctl.GetType().GetProperty( "AnchorAt" ).SetValue( ctl, 0.0 ); ctl.GetType().GetProperty( "AnchorHour" ).SetValue( ctl, 12f ); Call( ctl, "Back" ); Call( day, "Restore" );
var sun = sc.GetAllComponents<DirectionalLight>().First(); var sky = sc.GetAllComponents<SkyBox2D>().First(); o.Add( $"put back: sun {sun.WorldRotation.Angles()}, {sun.LightColor}, sky {sky.SkyMaterial.ResourcePath}" ); return string.Join( "\n", o );
