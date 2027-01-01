"""One-time change of club.cs and ironvale_club.csx for update 3 (31 Dec 2026): light show, light desk, office window, music. Stops without writing if a place is not found exactly once."""
from sb import ROOT
f = ROOT / "tools" / "club.cs"; t = f.read_text("utf-8-sig")


def swap(a, b):
    global t
    assert t.count(a) == 1, (t.count(a), a[:80]); t = t.replace(a, b)


swap('// Coloured light comes from spot lamps that look down, so nothing above is lit.', '''// Before it: kit_club2.py, kit_club2_install.py, compile_kit.cs (models fuse_...), Assets/scripts/ironvale_club.csx (moves the show and plays the music; the lights over the floor exist only while somebody is near).
// Coloured light comes from spot lamps that look down, so nothing above is lit.''')
swap('Glim( -192.6f, -129.45f', '''K( "sign_strobe", -193.09f, -128.25f, SW + 1.62f, 90, false ); K( "sign_strobe", -190.21f, -124.25f, F + 1.62f, -90, false );   // flashing lights: at the steel door and before the hall
Glim( -192.6f, -129.45f''')
swap('(-118.2f, Y1, -106.9f, -105.8f) } ) {', '(-115.7f, Y1, -106.9f, -105.8f) } ) {')
swap('''Jamb( "trim", 'y', -123.4f, -121.8f, -190.2f, X0''', '''Pane( "clubwall", ( u, v ) => v3( X1, u, v ), -118.2f, -115.7f, F, TOP, -XP, (-117.9f, -116.1f, F + 1.15f, F + 2.2f) ); Jamb( "trim", 'y', -117.9f, -116.1f, X1, X1 + .3f, F + 1.15f, F + 2.2f, "trim" ); K( "fuse_window", X1 + .15f, -117f, F + 1.15f, 90 );   // window of the office, over the bar to the dance floor
Jamb( "trim", 'y', -123.4f, -121.8f, -190.2f, X0''')
swap('foreach ( float x in new[] { -185.5f, -173.5f } ) foreach', '''var tubes = new List<ModelRenderer>(); var blockLo = new List<Vector3>(); var blockHi = new List<Vector3>(); ModelRenderer Look( GameObject g ) => g.Components.Get<ModelRenderer>();
foreach ( float x in new[] { -185.5f, -173.5f } ) foreach''')
swap('K( y < -115 ? "neon_tube:aqua" : "neon_tube", x, y + s * .22f, F + .5f, s > 0 ? 180 : 0, false ); }', 'tubes.Add( Look( K( "fuse_tube", x, y + s * .22f, F + .5f, s > 0 ? 180 : 0, false ) ) ); blockLo.Add( v3( x - .22f, y - .22f, F ) * U ); blockHi.Add( v3( x + .22f, y + .22f, TOP ) * U ); }')
a, b = t.index('for ( int i = 0; i < 5; i++ ) for ( int j = 0; j < 5; j++ )'), t.index('for ( int i = 0; i < 8; i++ ) K( "duct_round"')
t = t[:a] + '''// the dance floor, 10 x 10 m, its tiles in eight channels; the light rig over it. Everything that moves or changes colour is driven by ironvale_club.csx, real lights are made there
const float DX = -179.5f, DY = -116.3f; K( "fuse_floor", DX, DY, F, 0 ); var tiles = Enumerable.Range( 0, 8 ).Select( i => Look( K( $"fuse_tiles_{i}", DX, DY, F, 0, false ) ) ).ToList();
var ball = K( "ball_mirror", DX, DY, TOP, 0, false ); foreach ( float y in new[] { DY - 3, DY + 3 } ) for ( int i = -1; i <= 1; i++ ) K( "fuse_truss", DX + i * 3, y, TOP, 0, false ); foreach ( float x in new[] { DX - 4.36f, DX + 4.36f } ) foreach ( float y in new[] { DY - 1.5f, DY + 1.5f } ) K( "fuse_truss", x, y, TOP, 90, false );
var yokes = new List<GameObject>(); var heads = new List<GameObject>(); var strobes = new List<ModelRenderer>(); const float RIG = TOP - .62f;
foreach ( var (x, y) in new[] { (DX - 2.7f, DY - 3), (DX + 2.7f, DY - 3), (DX + 2.7f, DY + 3), (DX - 2.7f, DY + 3) } ) { K( "fuse_mover_base", x, y, RIG, 0, false ); yokes.Add( K( "fuse_mover_yoke", x, y, RIG - .11f, 0, false ) ); heads.Add( K( "fuse_mover_head", x, y, RIG - .35f, 0, false, 1, Rotation.FromAxis( Vector3.Forward, 70 ) ) ); } foreach ( float y in new[] { DY - 3, DY + 3 } ) strobes.Add( Look( K( "fuse_strobe", DX, y, RIG, 0, false ) ) );
''' + t[b:]
swap('foreach ( float x in new[] { -182.3f, -176.7f } ) K( "speaker_stack", x, -108f, F, 0 ); K( "neon_fuse_wall", -179.5f, Y1 - .01f, F + 3.0f, 0, false );', '''foreach ( float x in new[] { -183.28f, -182.3f, -176.7f, -175.72f } ) K( "speaker_stack", x, -108f, F, 0 ); var name = Look( K( "neon_fuse_wall", DX, Y1 - .01f, F + 3.0f, 0, false ) );
var bars = new List<ModelRenderer>(); for ( int i = 0; i < 4; i++ ) foreach ( int s in new[] { -1, 1 } ) bars.Add( Look( K( "fuse_tube", DX + s * (1.8f + i * .42f), Y1 - .005f, F + .8f, 0, false ) ) ); var lasers = new[] { -3.6f, 3.6f }.Select( x => K( "fuse_laser", DX + x, Y1 - .005f, F + 3.55f, 0, false ) ).ToList();''')
swap('K( "bar_club_back", X1 - .01f, -117f + i * 2, F, -90 ); }', 'if ( i > 0 ) K( "bar_club_back", X1 - .01f, -117f + i * 2, F, -90 ); }')
swap('''Rm( X1 + .3f, -118.3f, -161.2f, -112.5f, F, LOW, "green", "boards", "ceilc", ('N\'''', '''Rm( X1 + .3f, -118.3f, -161.2f, -112.5f, F, LOW, "green", "boards", "ceilc", ('W', -117.9f, -116.1f, F + 1.15f, F + 2.2f), ('N\'''')
swap('foreach ( float y in new[] { -108.8f, -115.4f } ) { K( "light_tube", -164.4f, y, LOW, 0, false ); Beam( -164.4f, y, LOW - .2f, 7, 84, 1, .9f, .78f, 3.6f ); }', '''K( "sign_office_lights", -167.1f, -112.31f, F + 1.62f, 180, false );
foreach ( var (x, y, r, k) in new[] { (-164.4f, -108.8f, 7f, 3.6f), (-163.6f, -115.4f, 4.6f, 1.7f) } ) { K( "light_tube", x, y, LOW, 0, false ); Beam( x, y, LOW - .2f, r, 84, 1, .9f, .78f, k ); }   // the office stays dim, so that one sees out into the hall''')
i, j = t.index('foreach ( var (x, y, r, g, b) in new[] { (-182.4f, -118.8f'), t.index('Beam( -170.6f, -115.4f, F + 3.0f'); t = t[:i] + t[j:]
swap('Beam( -170.6f, -115.4f, F + 3.0f, 8, 84, 1, .55f, .28f, 6f ); Beam( -170.6f, -110.4f, F + 3.0f, 8, 84, 1, .55f, .28f, 6f );', 'Beam( -170.3f, -115.4f, F + 3.0f, 5, 80, 1, .55f, .28f, 4f ); Beam( -170.3f, -110.4f, F + 3.0f, 5, 80, 1, .55f, .28f, 4f );')
swap('Beam( x, -124.4f, F + 3.6f, 8, 82, 1, .5f, .35f, 4f ); Beam( -179.5f, -107f, TOP - .6f, 8, 72, .3f, .8f, 1, 8f );', 'Beam( x, -124.6f, F + 3.0f, 4.5f, 76, 1, .42f, .30f, 1.8f );   // low light at the booths')
swap('Done(); return new { doorCount', '''// ---- places for sound, empty objects; the script plays the music there
var ears = new Dictionary<string, GameObject>(); foreach ( var (n, x, y, z) in new[] { ("sound_fuse_floor", DX, -110f, F + 2.2f), ("sound_fuse_bar", -170.8f, -113f, F + 2.2f), ("sound_fuse_hall", -193.4f, -121.8f, F + 2.2f), ("sound_fuse_staff", -165f, -118f, F + 2.2f) } ) { var g = new GameObject( true, n ) { Parent = root }; g.WorldPosition = v3( x, y, z ) * U; g.Tags.Add( "sound_place" ); ears[n] = g; }
// ---- the light desk in the office, before the window, and the script. Places of the keys: see fuse_desk in kit_club2.py
{
	var type = TypeLibrary.GetType( "IronvaleClub" ) ?? throw new Exception( "ironvale_club.csx did not compile: run living_check.cs" ); var ctl = new GameObject( true, "Fuse Lights" ) { Parent = root }; var keep = part; part = ctl; var keys = new List<GameObject>(); var acts = new List<int>();
	var desk = v3( X1 + .62f, -117f, F ); K( "fuse_desk", desk.x, desk.y, F, 90 ); K( "fuse_desk_words", desk.x, desk.y, F, 90, false ); float tilt = 25 * MathF.PI / 180;
	void Key( string id, float u, float v, int act, string title, string say )
	{
		var at = desk + v3( .02f - v * MathF.Cos( tilt ), u, .98f + v * MathF.Sin( tilt ) ); var q = K( id, at.x, at.y, at.z, 0, true, 1, Rotation.FromYaw( 90 ) * Rotation.FromAxis( Vector3.Forward, 25 ) ); q.Name = "Key " + title; foreach ( var c in q.Components.GetAll<ModelCollider>() ) c.Static = false;
		var k = q.Components.Create<Sandbox.Mapping.Button>(); k.Mode = Sandbox.Mapping.Button.ButtonMode.Continuous; k.Move = true; k.MoveTarget = q; k.MoveDelta = new Vector3( 0, 0, -.008f * U ); k.AnimationTime = .08f; k.OnSound = ResourceLibrary.Get<SoundEvent>( "sounds/kenney/ui/ui.button.press.sound" ); k.TooltipTitle = k.TooltipTitleOff = title; k.TooltipDescription = k.TooltipDescriptionOff = say; k.TooltipIcon = k.TooltipIconOff = "nightlife"; keys.Add( q ); acts.Add( act );
	}
	int n = 0; foreach ( var (t, say) in new[] { ("All on or off", "The whole light show and the music"), ("Strobe", "Flashing white light, twice a second. Warn your guests"), ("Lasers", "Two fans over the heads"), ("Moving lights", "Four spots that sweep the dance floor"), ("Haze", "Makes the beams visible"), ("Colour", "All colours, amber, pink and aqua, green, blue, red"), ("Speed", "Slow, brisk or fast") } ) { Key( "fuse_key", -.60f + n * .20f, .085f, n, t, say ); n++; }
	n = 0; foreach ( var (t, say) in new[] { ("Warm-up", "Amber, slow, no lasers"), ("Party", "Everything but the strobe, all colours"), ("Slow", "Blue and violet, calm"), ("Blackout", "Hall dark, only the bar is lit"), ("Cleaning", "Plain white light, no music") } ) { Key( "fuse_key_wide", -.56f + n * .28f, -.135f, 10 + n, t, say ); n++; }
	var o = ctl.Components.Create( type, false ); void Set( string p, object v ) => o.GetType().GetProperty( p ).SetValue( o, v ); Model Km( string id ) { var m = Model.Load( $"models/ironvale_kit/{id}.vmdl" ); return m is null || m.IsError ? throw new Exception( id ) : m; }
	Set( "Keys", keys ); Set( "KeyActs", acts ); Set( "Centre", v3( DX, DY, F + 2 ) * U ); Set( "WakeBelow", 42.3f * U ); Set( "RoomMins", v3( X0, Y0, F + .04f ) * U ); Set( "RoomMaxs", v3( X1, Y1, TOP ) * U ); Set( "BlockMins", blockLo ); Set( "BlockMaxs", blockHi ); Set( "Tiles", tiles ); Set( "Tubes", tubes ); Set( "Bars", bars ); Set( "Signs", new List<ModelRenderer> { name } );
	Set( "Yokes", yokes ); Set( "Heads", heads ); Set( "LaserBoxes", lasers ); Set( "Strobes", strobes ); Set( "Balls", new List<GameObject> { ball } ); Set( "Washes", new List<Vector3> { v3( DX - 2.6f, DY, TOP - .7f ) * U, v3( DX + 2.6f, DY, TOP - .7f ) * U, v3( DX, -107.4f, TOP - .6f ) * U } ); Set( "BeamModel", Km( "fuse_beam" ) ); Set( "RayModel", Km( "fuse_ray" ) ); Set( "PuffModel", Km( "fuse_puff" ) ); Set( "DotModel", Km( "fuse_dot" ) );
	Set( "Music", ResourceLibrary.Get<SoundEvent>( "sounds/ironvale/club_music.sound" ) ); Set( "Muffled", ResourceLibrary.Get<SoundEvent>( "sounds/ironvale/club_muffled.sound" ) ); Set( "MusicAt", new List<GameObject> { ears["sound_fuse_floor"], ears["sound_fuse_bar"] } ); Set( "MuffledAt", new List<GameObject> { ears["sound_fuse_hall"], ears["sound_fuse_staff"] } );
	Set( "LoudMins", new List<Vector3> { v3( -190.1f, Y0, F - 1 ) * U, v3( -198f, -118.2f, F - 1 ) * U } ); Set( "LoudMaxs", new List<Vector3> { v3( X1, Y1, TOP ) * U, v3( -190.1f, -106.5f, TOP ) * U } ); if ( o.GetType().GetProperty( "Music" ).GetValue( o ) is null ) notes.Add( "club_music.sound is not there yet: run club.cs again later" );
	o.Enabled = true; foreach ( var q in ctl.Children ) q.NetworkMode = NetworkMode.Snapshot; ctl.NetworkMode = NetworkMode.Object; part = keep;
}
Done();
// the words above exist as signs already (root "Signs", signs_place.cs): their live texts stay switched off
if ( scene.Children.Any( g => g.Name == "Signs" ) ) foreach ( var t in root.GetAllObjects( true ).Select( g => g.Components.Get<TextRenderer>() ).Where( t => t is not null ).ToArray() ) { t.Enabled = false; t.GameObject.Tags.Add( "signed" ); }
Editor.SceneEditorSession.Active.HasUnsavedChanges = true; return new { doorCount''')

c = ROOT / "ironvale_county" / "Assets" / "scripts" / "ironvale_club.csx"; club, t = t, c.read_text("utf-8-sig")
swap("dip = 4 + 2.5f * MathF.Sin", "dip = 2.6f + 1.4f * MathF.Sin")
swap("	/// <summary>Only for the music bar:", """	// Music: loops of exactly 32 bars. Loud in the hall and the VIP room, only the bass outside them
	[Property] public SoundEvent Music { get; set; }
	[Property] public SoundEvent Muffled { get; set; }
	[Property] public List<GameObject> MusicAt { get; set; } = new();
	[Property] public List<GameObject> MuffledAt { get; set; } = new();
	[Property] public List<Vector3> LoudMins { get; set; } = new();
	[Property] public List<Vector3> LoudMaxs { get; set; } = new();
	[Property] public float MusicVolume { get; set; } = .8f;
	[Property] public float MuffledVolume { get; set; } = .7f;
	/// <summary>Only for the music bar:""")
swap("Feel(); Show( IronvaleClock.Now(), p );", "Feel(); var now = IronvaleClock.Now(); Show( now, p ); Hear( now, p );")
swap("OnDisabled() { awake = false; Away(); }", "OnDisabled() { awake = false; Hush(); Away(); }")
swap("awake = near; lastPressed = null; wasOn = null;", "awake = near; lastPressed = null; wasOn = null; if ( !near ) Hush();")
swap("	// ------------------------------------------------------------------ keys, as in", """	// ------------------------------------------------------------------ music, on this computer, at the same place of the loop for everybody
	const double Loop = 32 * 4 * 60 / 124.0;
	readonly List<SoundHandle> loud = new(), dull = new(); float loudness, muffle; double nextFix;

	void Hear( double now, Vector3 p )
	{
		if ( Music is null && Muffled is null ) return; bool play = (Switches & IsOn) != 0 && Mood != 4, inside = false;
		for ( int i = 0; i < LoudMins.Count; i++ ) { Vector3 a = LoudMins[i], b = LoudMaxs[i]; if ( p.x > a.x && p.y > a.y && p.z > a.z && p.x < b.x && p.y < b.y && p.z < b.z ) inside = true; }
		float step = Time.Delta * 2; loudness = Math.Clamp( loudness + (play && inside ? step : -step), 0, 1 ); muffle = Math.Clamp( muffle + (play && !inside ? step : -step), 0, 1 );
		if ( !play && loudness <= 0 && muffle <= 0 ) { Hush(); return; }
		bool fix = RealTime.NowDouble > nextFix; if ( fix ) nextFix = RealTime.NowDouble + 1; Run( loud, Music, MusicAt, loudness * MusicVolume, now, fix ); Run( dull, Muffled, MuffledAt, muffle * MuffledVolume, now, fix );
	}

	void Run( List<SoundHandle> all, SoundEvent what, List<GameObject> at, float volume, double now, bool fix )
	{
		if ( what is null ) return; float want = (float)(now % Loop);
		if ( all.Count == 0 && fix ) foreach ( var g in at ) { if ( !g.IsValid() ) continue; var h = Sound.Play( what, g.WorldPosition ); if ( h is null ) continue; h.Volume = volume; h.Time = want; all.Add( h ); }
		foreach ( var h in all )
		{
			h.Volume = volume; if ( !fix ) continue; float off = h.Time % (float)Loop - want; if ( off > Loop / 2 ) off -= (float)Loop; else if ( off < -Loop / 2 ) off += (float)Loop; if ( MathF.Abs( off ) > .06f ) h.Time = want;
		}
		if ( fix ) for ( int i = 0; i < all.Count; i++ ) if ( all[i].IsStopped ) { foreach ( var h in all ) h.Stop(); all.Clear(); break; }
	}

	void Hush() { foreach ( var h in loud ) h.Stop(); foreach ( var h in dull ) h.Stop(); loud.Clear(); dull.Clear(); loudness = muffle = 0; nextFix = 0; }

	// ------------------------------------------------------------------ keys, as in""")
f.write_text(club, "utf-8"); c.write_text(t, "utf-8"); print("written")
