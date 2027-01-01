// Runs the update code of the living scripts by hand in the editor, measures it, tries the cinema's rules, and puts everything back. Run: python sb.py cs living_run_test.cs
var sc = Editor.SceneEditorSession.Active.Scene; using var scope = sc.Push(); var o = new List<string>(); var F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
Component C( string n ) { var t = TypeLibrary.GetType( n ).TargetType; return sc.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType() == t ); }
object Call( Component c, string n, params object[] a ) => c.GetType().GetMethod( n, F ).Invoke( c, a ); T Val<T>( Component c, string n ) => (T)c.GetType().GetProperty( n ).GetValue( c ); void Put( Component c, string n, object v ) => c.GetType().GetProperty( n ).SetValue( c, v );
var watch = new System.Diagnostics.Stopwatch(); string Time( Component c, int n ) { var u = c.GetType().GetMethod( "OnUpdate", F ); double worst = 0, sum = 0; for ( int i = 0; i < n; i++ ) { watch.Restart(); u.Invoke( c, null ); var ms = watch.Elapsed.TotalMilliseconds; if ( i > 5 ) { sum += ms; worst = Math.Max( worst, ms ); } } return $"{c.GetType().Name}: {sum / (n - 6):0.000} ms a call on average, worst {worst:0.00} ms"; }
var day = C( "IronvaleDayNight" ); var lights = C( "IronvaleSignals" ); var film = C( "IronvaleTheater" ); var groups = Val<List<ModelRenderer>>( lights, "Heads" ).Concat( Val<List<ModelRenderer>>( lights, "Walks" ) ).Select( r => (r, r.MaterialGroup) ).ToArray(); var frame = Val<GameObject>( film, "FlownFrame" ); var at = frame.WorldPosition;
try
{
	Call( day, "Prepare" ); o.Add( Time( day, 900 ) + "  (no camera in the editor: without the lamp search)" ); o.Add( "" + Call( day, "Report" ) );
	watch.Restart(); for ( int i = 0; i < 200; i++ ) { Call( day, "Deal", new Vector3( -13000, -7500, 1760 ), 24 ); Call( day, "FadeLamps", .04f ); } o.Add( $"lamp search and fading: {watch.Elapsed.TotalMilliseconds / 200:0.000} ms a frame" ); o.Add( "" + Call( day, "Report" ) );
	o.Add( Time( lights, 300 ) );
	string State() => $"down {Val<bool>( film, "ScreenDown" )}, video '{Val<string>( film, "VideoCode" )}'"; double Clock() => RealTime.GlobalNow;
	Call( film, "Ask", 1, "not an id!!" ); o.Add( "bad id: " + State() ); await System.Threading.Tasks.Task.Delay( 450 ); Call( film, "Ask", 1, "aqz-KE-bpKQ" ); o.Add( $"good id: {State()}, starts in {Val<double>( film, "StartedAt" ) - Clock():0.0} s" );
	Call( film, "Ask", 0, "" ); o.Add( "screen button while it still moves: " + State() ); Call( film, "Ask", 2, "" ); o.Add( "stop: " + State() ); Put( film, "MovedAt", Clock() - 5.5 ); o.Add( Time( film, 60 ) ); o.Add( $"half way down: frame {(frame.WorldPosition.z - Val<Vector3>( film, "Lowered" ).z) / 39.37f:0.00} m above its lowest place" );
}
catch ( Exception e ) { o.Add( "FAILED " + (e.InnerException ?? e) ); }
Put( film, "ScreenDown", false ); Put( film, "MovedAt", 0.0 ); Put( film, "VideoCode", "" ); Put( film, "StartedAt", 0.0 ); Put( film, "HostClock", 0.0 ); frame.WorldPosition = at; Call( day, "Restore" ); foreach ( var (r, g) in groups ) r.MaterialGroup = g; Call( lights, "OnEnabled" );
var sun = sc.GetAllComponents<DirectionalLight>().First(); var sky = sc.GetAllComponents<SkyBox2D>().First(); o.Add( $"put back: sun {sun.WorldRotation.Angles()}, {sun.LightColor}, sky {sky.SkyMaterial.ResourcePath}, {sky.Tint}, lamps on {sc.GetAllComponents<PointLight>().Count()}" );
return string.Join( "\n", o );
