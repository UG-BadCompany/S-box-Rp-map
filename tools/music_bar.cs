// THE FREIGHT ROOM: live music bar on the ground floor of the Freight House (dt_halls.cs builds the house, this script the bar; own root "Music Bar"). Run from tools, safe to repeat:
//   python sb.py cs lib.cs room_lib.cs music_bar.cs        after dt_halls.cs, signs_place.cs and ironvale_club.csx; models: kit_club2.py, kit_club2_install.py, compile_kit.cs
// It first takes away what is left of the old night club in this room. The sign over the stage is the one of the signs system (text in dt_halls.cs).
// Free: the floor x -316..-298, y -75..-61; the ways to the street door (-319.9,-65.6), the yard door (-304.9,-80.2), the loading door (-290.4,-66.4), stairs (-294,-47.8) and lift (-294.1,-55.9).
const float F = 43.2f, X0 = -319.4f, X1 = -290.4f, Y0 = -80f, Y1 = -47f, SY = -55.6f, SX = -307.5f, UP = F + 4.33f; int gone = 0;
var halls = scene.Children.FirstOrDefault( g => g.Name == "Downtown Halls" ); string[] old = { "stock_bottles", "cash_register", "beer_bottle", "stool_bar", "desk_music", "speaker_stack", "sofa_", "table_coffee", "Lamp" };
if ( halls is not null ) foreach ( var g in halls.GetAllObjects( false ).ToArray() )
{
	if ( !g.IsValid() ) continue; if ( g.Parent?.Name == "Night club" || g.Name == "Night club" && g.Children.Count == 0 ) { g.DestroyImmediate(); gone++; continue; }
	var p = g.WorldPosition / U; if ( g.Parent?.Name == "Calloway Yard" && p.x > X0 && p.x < X1 && p.y > Y0 && p.y < Y1 && p.z > F - .1f && p.z < F + 4 && old.Any( g.Name.StartsWith ) ) { g.DestroyImmediate(); gone++; }
}
foreach ( var t in scene.GetAllComponents<TextRenderer>().Concat( scene.GetAllObjects( false ).Select( g => g.Components.Get<TextRenderer>( FindMode.EverythingInSelf ) ).Where( t => t is not null ) ).Distinct().ToArray() ) if ( t.IsValid() && t.Text == "FREIGHT ROOM" ) { t.GameObject.DestroyImmediate(); gone++; }
foreach ( var r in scene.GetAllComponents<ModelRenderer>().Where( r => r.GameObject.Root.Name == "Signs" ).ToArray() ) { var b = r.Bounds; var c = b.Center / U; if ( MathF.Abs( c.x + 320.14f ) < .1f && MathF.Abs( c.y + 65.6f ) < .3f && MathF.Abs( c.z - 47.55f ) < .3f ) { r.GameObject.DestroyImmediate(); gone++; } }

root = Root( "Music Bar" ); part = new GameObject( true, "Freight Room Pub" ) { Parent = root }; part.Tags.Add( "world" );
Style( "floorw", PARQ, .52f, .40f, .30f ); Style( "dado", RAW, .30f, .19f, .13f ); Style( "cap", RAW, .20f, .13f, .09f ); Style( "stagew", PARQ, .40f, .29f, .21f );
// ---- timber floor over the old concrete, boarding along the walls
Pane( "floorw", ( u, v ) => v3( u, v, F + .012f ), X0, X1, Y0, -58.2f, ZP ); Pane( "floorw", ( u, v ) => v3( u, v, F + .012f ), X0, -294.1f, -58.2f, Y1, ZP );
void Dado( float x0, float y0, float x1, float y1 ) { bool ns = x1 - x0 > y1 - y0; Use( "dado" ); B( x0, y0, F, x1, y1, F + 1.12f ); Use( "cap" ); float e = .025f; B( x0 - (ns ? 0 : e), y0 - (ns ? e : 0), F + 1.12f, x1 + (ns ? 0 : e), y1 + (ns ? e : 0), F + 1.17f ); B( x0 - (ns ? 0 : .012f), y0 - (ns ? .012f : 0), F, x1 + (ns ? 0 : .012f), y1 + (ns ? .012f : 0), F + .14f ); }
foreach ( var (a, b) in new[] { (-76.6f, -67.9f), (-63.3f, Y1) } ) Dado( X0, a, X0 + .035f, b ); Dado( X0, Y1 - .035f, -294.2f, Y1 ); Dado( -303.6f, Y0, X1, Y0 + .035f ); Dado( X1 - .035f, Y0, X1, -72.2f ); Dado( X1 - .035f, -64.2f, X1, -58.3f );
// ---- stage before a brick wall, two steps at the side
Use( "stagew" ); B( SX - 4.2f, SY - 3.8f, F, SX + 4.2f, SY, F + .45f ); foreach ( int i in new[] { 0 } ) B( SX + 4.2f, SY - 3.0f, F, SX + 4.8f, SY - 1.5f, F + .225f ); Use( "cap" ); B( SX - 4.24f, SY - 3.84f, F + .38f, SX + 4.24f, SY - 3.8f, F + .455f );
Use( "bricku" ); B( SX - 4.9f, SY, F, SX + 4.9f, SY + .4f, F + 3.4f ); Use( "cap" ); B( SX - 4.96f, SY - .06f, F + 3.4f, SX + 4.96f, SY + .46f, F + 3.5f );
const float ST = F + .45f; K( "rug_kilim", SX, SY - 1.5f, ST, 0, false ); K( "drum_kit", SX, SY - 1.25f, ST + .012f, 0 ); K( "amp_stack", SX - 2.75f, SY - .45f, ST, 4 ); K( "amp_combo:oxblood", SX - 1.75f, SY - .40f, ST, -6 ); K( "amp_combo:sand", SX + 2.0f, SY - .42f, ST, 5 ); K( "amp_stack", SX + 3.0f, SY - .46f, ST, -4 );
K( "mic_stand", SX, SY - 3.0f, ST, 0 ); K( "mic_stand", SX - 2.2f, SY - 2.7f, ST, 12 ); K( "mic_stand", SX + 2.2f, SY - 2.7f, ST, -12 ); foreach ( int s in new[] { -1, 1 } ) { K( "monitor_wedge", SX + s * 1.2f, SY - 3.5f, ST, 0 ); K( "speaker_stack", SX + s * 4.75f - (s > 0 ? -.75f : 0), SY - (s > 0 ? .6f : 2.9f), F, s * -6 ); K( s < 0 ? "guitar_wall" : "guitar_wall:red", SX + s * 4.3f, SY, F + 1.9f, 0, false ); }
// ---- bar, 11 m along the south wall, open at both ends
for ( int i = 0; i < 7; i++ ) K( "bar_counter_fluted", -317.4f + i * 1.6f, -77.35f, F, 180 ); for ( int i = 0; i < 5; i++ ) K( "bar_club_back:amber", -316.9f + i * 2, Y0 + .01f, F, 180 );
{ var cb = Model.Load( "models/ironvale_kit/bar_counter_fluted.vmdl" ).Bounds; Use( "cap" ); foreach ( float x in new[] { -318.225f, -307.0f } ) B( x, -77.35f - cb.Maxs.y / U + .03f, F, x + .025f, -77.35f - cb.Mins.y / U - .03f, F + cb.Maxs.z / U - .055f ); }   // end boards: the light strip under the top is open at the cut
K( "taps_beer", -313.2f, -77.3f, F + 1.10f, 0, false ); K( "cash_register:black", -308.6f, -77.35f, F + 1.10f, 0, false ); for ( int i = 0; i < 7; i++ ) K( i % 3 == 1 ? "stool_bar_pressed" : "stool_bar_timber:dark", -317.2f + i * 1.55f, -76.2f, F, i * 47 % 60 - 30 );
for ( int i = 0; i < 4; i++ ) HangAny( "light_cone:copper", v3( -316.6f + i * 2.8f, -77.35f, UP ), 1.6f, part );
// ---- pool, darts, a few tables; the rest of the floor stays free
foreach ( float y in new[] { -73.4f, -77.2f } ) { K( y > -75 ? "table_pool" : "table_pool:navy", -294.7f, y, F, 0 ); HangAny( "light_dome", v3( -294.7f, y, UP ), 1.6f, part ); } K( "rack_cues", X1 - .065f, -75.3f, F + .25f, -90 );
K( "dartboard_cabinet", -292.3f, -58.2f, F + 1.73f, 0, false ); K( "light_wall_picture:black", -292.3f, -58.2f, F + 2.35f, 0, false ); Use( "trim" ); B( -292.8f, -60.59f, F + .01f, -291.8f, -60.55f, F + .018f );
foreach ( float y in new[] { -71.8f, -60.4f } ) { K( "barrel_oak:dark", -318.5f, y, F, 20 ); foreach ( int s in new[] { -1, 1 } ) K( "stool_bar_timber", -318.35f, y + s * .85f, F, s * 20 ); }
K( "sofa_club:oxblood", -314.6f, -47.55f, F, 0 ); K( "sofa_club:black", -310.8f, -47.55f, F, 0 ); K( "table_side_drum:brown", -312.7f, -47.7f, F, 0 );
// ---- bills on the walls
foreach ( var (id, y) in new[] { ("poster_gig_blues", -72f), ("poster_gig_brass", -59.25f), ("poster_gig_stage", -55f) } ) K( id, X0, y, F + 1.75f, 90, false ); foreach ( var (id, x) in new[] { ("poster_gig_tonight", -316.8f), ("poster_record", -298.6f) } ) K( id, x, Y1, F + 1.85f, 0, false ); K( "poster_gig_tonight", X1, -61.3f, F + 1.85f, -90, false ); K( "poster_gig_brass", SX - 2, SY + .4f, F + 1.8f, 180, false ); K( "poster_gig_stage", SX + 2, SY + .4f, F + 1.8f, 180, false );
// ---- street sign
K( "sign_freight_room", -320.1f, -65.6f, F + 4.35f, -90, false );
// ---- light: warm and low, all of it downwards, so nothing reaches the floor above
foreach ( var (x, y, z, r, k) in new[] { (-315.2f, -77f, 2.7f, 5.5f, 4.5f), (-309.6f, -77f, 2.7f, 5.5f, 4.5f), (-294.7f, -73.4f, 2.6f, 4.5f, 5f), (-294.7f, -77.2f, 2.6f, 4.5f, 5f), (-303f, -67.6f, 3.6f, 9f, 6.5f), (-314.5f, -67.6f, 3.6f, 8f, 5f), (-311f, -50.6f, 3.4f, 6.5f, 3f), (-292.5f, -60.4f, 3.2f, 5f, 3f) } ) Beam( x, y, F + z, r, 80, 1, .62f, .34f, k );
foreach ( var (x, y) in new[] { (-303f, -67.6f), (-314.5f, -67.6f), (-311f, -50.6f) } ) HangAny( "light_deep", v3( x, y, UP ), .95f, part ); Beam( -321.6f, -65.6f, F + 4.6f, 5, 70, 1, .75f, .45f, 3f );   // the last one: pavement under the sign
// ---- stage lights with a switch behind the bar
var pars = K( "bar_pars", SX, SY - 5.6f, UP, 0, false );
{
	var type = TypeLibrary.GetType( "IronvaleClub" ) ?? throw new Exception( "ironvale_club.csx did not compile: run living_check.cs" ); var ctl = new GameObject( true, "Stage Lights" ) { Parent = root }; var keep = part; part = ctl; K( "switch_stage", -306.6f, Y0, F + 1.4f, 180 );
	var q = K( "fuse_key", -306.6f, Y0 + .052f, F + 1.37f, 0, true, 1, Rotation.FromYaw( 180 ) * Rotation.FromAxis( Vector3.Forward, 90 ) ); q.Name = "Key Stage lights"; foreach ( var c in q.Components.GetAll<ModelCollider>() ) c.Static = false;
	var k = q.Components.Create<Sandbox.Mapping.Button>(); k.Mode = Sandbox.Mapping.Button.ButtonMode.Continuous; k.Move = true; k.MoveTarget = q; k.MoveDelta = new Vector3( 0, 0, -.008f * U ); k.AnimationTime = .08f; k.OnSound = ResourceLibrary.Get<SoundEvent>( "sounds/kenney/ui/ui.button.press.sound" ); k.TooltipTitle = k.TooltipTitleOff = "Stage lights"; k.TooltipDescription = k.TooltipDescriptionOff = "On or off"; k.TooltipIcon = k.TooltipIconOff = "light_mode";
	var o = ctl.Components.Create( type, false ); void Set( string p, object v ) => o.GetType().GetProperty( p ).SetValue( o, v ); Set( "Keys", new List<GameObject> { q } ); Set( "KeyActs", new List<int> { 0 } ); Set( "Centre", v3( SX, -65, F + 2 ) * U ); Set( "WakeBelow", (F + 4.5f) * U ); Set( "StageLenses", new List<ModelRenderer> { pars.Components.Get<ModelRenderer>() } );
	Set( "StageFrom", new List<Vector3> { v3( SX - 1.7f, SY - 5.5f, F + 3.35f ) * U, v3( SX + 1.7f, SY - 5.5f, F + 3.35f ) * U } ); Set( "StageTo", new List<Vector3> { v3( SX - 1.2f, SY - 1.6f, F + .25f ) * U, v3( SX + 1.2f, SY - 1.6f, F + .25f ) * U } ); o.Enabled = true; foreach ( var g in ctl.Children ) g.NetworkMode = NetworkMode.Snapshot; ctl.NetworkMode = NetworkMode.Object; part = keep;
}
foreach ( var (n, x, y, z) in new[] { ("sound_bar_room", -306f, -70f, F + 2.2f), ("sound_bar_stage", SX, SY - 1.5f, F + 1.6f) } ) { var g = new GameObject( true, n ) { Parent = root }; g.WorldPosition = v3( x, y, z ) * U; g.Tags.Add( "sound_place" ); }
Done(); Editor.SceneEditorSession.Active.HasUnsavedChanges = true; return new { gone, lampCount, faceTotal, notes, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
