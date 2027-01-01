// Test of the cinema panel in the RUNNING game (host or joined player, over -mcp or in the editor's play mode). Changes nothing but the cinema's state.
// .build/cinema_press.txt holds one word (nothing = only report):
//   place           puts this computer's player 0.9 m in front of the panel, looking at PLAY
//   look KEY        turns the player to a key: play pause stop next screen lights off quieter louder
//   press KEY       the engine's own press on that key (PlayerController.StartPressing, what E does), 0.3 s, then the release
//   film ID         Ask( 10, ID ): a film without the little window;  list ID  puts it on the list
// STEPS WITH THE REAL KEY E (this is the proof; "press" only stands in for it):
//  1. Sandbox, map loaded, as host. "place". The tooltip "Play" must show under the cross-hair. Tap E: the window "YouTube link of the film" opens. Report: holds nothing, window True.
//  2. Cancel. "look screen", tap E: the display says SCREEN MOVING, after 11 s READY - PRESS PLAY, screen down True. Do it once with empty hands, once with the tool gun, once with the physgun in the hand.
//  3. "look play", E, paste https://www.youtube.com/watch?v=g4mHPeMGTJM (ten hours of silence) or any film, Show now: NOW PLAYING, lights go down, page here = the id after some seconds.
//  4. "look pause", E: PAUSED, the picture stands still, lights come up, held True. Wait 10 s. "look play", E: goes on at the same second, on all computers.
//  5. "look quieter", hold E for 2 s: YouTube shows its volume going down (95 % ... ); "look louder" the same upwards. Only on this computer.
//  6. "look play", E, another link, Add to list: ADDED TO THE LIST, list 1. "look next", E: the new film starts, list 0. "next" again: NO FILM IN THE LIST, the film goes on.
//  7. "look lights", E: house lights up while the film runs, E again: down.
//  8. "look off", E: OFF FOR YOU ONLY, page gone here only; E again: it comes back at the right second.
//  9. "look stop", E: film gone for everybody, title card, READY - PRESS PLAY. "look screen", E: the screen goes up.
// 10. The same 1 to 9 as a joined player (sbox.exe -joinlocal ... -mcp), watching the host's report: film, no., paused, list, screen must be equal on both.
var scene = Game.ActiveScene ?? Editor.SceneEditorSession.Active.Scene; if ( !Game.IsPlaying ) throw new Exception( "the game is not running" ); using var scope = scene.Push();
var c = scene.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == "IronvaleTheater" ); var ty = c.GetType(); string Report() => (string)ty.GetMethod( "Report" ).Invoke( c, null );
var f = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/cinema_press.txt" ); var word = (System.IO.File.Exists( f ) ? System.IO.File.ReadAllText( f ).Trim( '\uFEFF', ' ', '\r', '\n' ) : "").Split( ' ' );
var me = scene.GetAllComponents<PlayerController>().Where( p => !p.IsProxy ).OrderBy( p => scene.Camera.IsValid() ? p.WorldPosition.Distance( scene.Camera.WorldPosition ) : 0 ).FirstOrDefault() ?? throw new Exception( "no player controller of this computer" );
var keys = (List<GameObject>)ty.GetProperty( "PostButtons" ).GetValue( c ); GameObject Key( string n ) => keys.First( k => k.Name == "Cinema key " + n );
void Look( GameObject k ) { me.EyeAngles = Rotation.LookAt( k.Components.Get<ModelRenderer>().Bounds.Center - me.EyePosition ).Angles(); }
switch ( word[0] )
{
	case "place": { var k = Key( "play" ); var p = keys[2].WorldPosition + k.WorldRotation * new Vector3( 0, -1, 0 ) * 35; me.WorldPosition = p.WithZ( 44.2f * 39.37f + 1 ); if ( me.Body.IsValid() ) me.Body.Velocity = 0; await System.Threading.Tasks.Task.Delay( 200 ); Look( k ); break; }
	case "look": Look( Key( word[1] ) ); break;
	case "press": { var b = Key( word[1] ).Components.Get<Sandbox.Mapping.Button>(); Look( b.GameObject ); await System.Threading.Tasks.Task.Delay( 150 ); me.StartPressing( b ); await System.Threading.Tasks.Task.Delay( 300 ); me.StopPressing(); break; }
	case "film": ty.GetMethod( "Ask" ).Invoke( c, new object[] { 10, word[1] } ); break;
	case "list": ty.GetMethod( "Ask" ).Invoke( c, new object[] { 11, word[1] } ); break;
}
await System.Threading.Tasks.Task.Delay( 600 ); return $"{string.Join( " ", word )}: looks at {(me.Hovered.IsValid() ? me.Hovered.GameObject.Name : "nothing")}; host {Networking.IsHost}; {Report()}";
