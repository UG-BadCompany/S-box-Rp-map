// The music panel in the office of Fuse: YouTube by link, picture on its small monitor, sound in the whole club. Own root "Club Music", safe to run again; after club.cs, whose light script is told to keep its own music silent meanwhile.
//   python sb.py cs lib.cs club_music.cs        model: fuse_music in kit_club2.py, keys and display words: kit_cinema.py, script: ironvale_club_music.csx
var type = TypeLibrary.GetType( "IronvaleClubMusic" ) ?? throw new Exception( "ironvale_club_music.csx did not compile: run living_check.cs" );
var root = Root( "Club Music" ); const float F = 34.4f; Vector3 V( float x, float y, float z ) => new( x, y, z );
var home = new GameObject( true, "Fuse Music" ) { Parent = root }; home.Tags.Add( "world" ); home.WorldPosition = V( -167.7f, -114.55f, F + 1.52f ) * U;
var wall = V( -167.7f, -114.55f, F + 1.52f ); const float turn = 90;	// the back lies on the west wall, front to +x; along the panel x runs to +y
Vector3 On( float x, float outward, float z ) => wall + V( outward, x, z );
KitPut( "fuse_music", wall, turn, home );
var picture = new GameObject( true, "Picture" ) { Parent = home }; picture.WorldPosition = On( 0, .0600f, .245f ) * U; picture.WorldRotation = Rotation.Identity; float scale = .315f * U / 612 / .05f; picture.WorldScale = scale;
var wp = picture.Components.Create<Sandbox.WorldPanel>( false ); wp.PanelSize = new Vector2( 1000, 612 ); wp.RenderScale = 1; wp.InteractionRange = 0;
(string key, float x, float z, string say)[] keys = { ("play", -.39f, -.165f, "Play|Paste a YouTube link, or go on after a pause"), ("pause", -.13f, -.165f, "Pause|For everybody, press again to go on"), ("stop", .13f, -.165f, "Stop|Ends the song, the club's own music comes back"), ("next", .39f, -.165f, "Next|The next song of the list"),
	("quieter", -.26f, -.345f, "Quieter|Only on your own computer, hold to go on"), ("louder", 0, -.345f, "Louder|Only on your own computer, hold to go on"), ("off", .26f, -.345f, "Off for me|No YouTube music, only on your own computer") };
var buttons = new List<GameObject>();
foreach ( var (key, x, z, say) in keys )
{
	var b = KitPut( "cinema_key_" + key, On( x, .052f, z ), turn, home ); b.Name = "Music key " + key; buttons.Add( b ); foreach ( var q in b.Components.GetAll<Collider>() ) q.Static = false;
	var bc = b.Components.Create<Sandbox.Mapping.Button>(); bc.Mode = Sandbox.Mapping.Button.ButtonMode.Continuous; bc.Move = true; bc.MoveTarget = b; bc.MoveDelta = new Vector3( 0, .012f * U, 0 ); bc.AnimationTime = .08f; bc.OnSound = ResourceLibrary.Get<SoundEvent>( "sounds/kenney/ui/ui.button.press.sound" );
	bc.TooltipTitle = bc.TooltipTitleOff = say.Split( '|' )[0]; bc.TooltipDescription = bc.TooltipDescriptionOff = say.Split( '|' )[1]; bc.TooltipIcon = bc.TooltipIconOff = "queue_music";
}
var states = new[] { "ready", "playing", "paused", "last", "none", "off", "added" }.Select( n => Model.Load( $"models/ironvale_kit/cinema_state_{n}.vmdl" ) ).ToList(); if ( states.Any( m => m is null || m.IsError ) ) throw new Exception( "cinema_state models" );
var sign = KitPut( "cinema_state_ready", On( 0, .0535f, .005f ), turn, home, null, 1, null, false ); sign.Name = "Music display";
var c = home.Components.Create( type, false ); void Set( string p, object v ) => c.GetType().GetProperty( p ).SetValue( c, v );
Set( "PagePanel", wp ); Set( "PictureScale", scale ); Set( "Keys", buttons ); Set( "StateSign", sign.Components.Get<ModelRenderer>() ); Set( "StateModels", states );
Set( "ZoneMins", new List<Vector3> { V( -190.1f, -126.1f, F - 1 ) * U, V( -198f, -118.2f, F - 1 ) * U } ); Set( "ZoneMaxs", new List<Vector3> { V( -161.1f, -104.9f, F + 4.7f ) * U, V( -190.1f, -106.5f, F + 4.7f ) * U } );
c.Enabled = true; foreach ( var g in home.Children ) g.NetworkMode = NetworkMode.Snapshot; home.NetworkMode = NetworkMode.Object;
var show = scene.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == "IronvaleClub" && q.GameObject.Name == "Fuse Lights" ); show.GetType().GetProperty( "Records" ).SetValue( show, c );
Editor.SceneEditorSession.Active.HasUnsavedChanges = true; return new { keys = buttons.Count, wall = wall.ToString(), linked = show.GetType().GetProperty( "Records" ).GetValue( show ) is not null };
