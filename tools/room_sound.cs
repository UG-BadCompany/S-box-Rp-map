// Background sound of the arcade, the casino and the Freight Room: own files of make_sounds.py, engine components only, no script.
// Writes and compiles Assets/sounds/ironvale/*.sound, then places the emitters under the root "Room Sound". Safe to run again; after casino.cs, harbour2.cs and music_bar.cs.
//   python sb.py cs lib.cs room_sound.cs        The club music is played by ironvale_club.csx, here only its two sound events are made.
var dir = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "sounds", "ironvale" ); var inv = System.Globalization.CultureInfo.InvariantCulture; var bad = new List<string>();
var ev = new Dictionary<string, SoundEvent>();
// name, files, loudness, reach in metres, pitch spread
void Event( string id, string[] files, float vol, float reach, float spread = 0 )
{
	foreach ( var f in files ) { var w = System.IO.Path.Combine( dir, f + ".wav" ); var wa = Editor.AssetSystem.FindByPath( w ) ?? Editor.AssetSystem.RegisterFile( w ); if ( wa is null || !wa.IsCompiled && !wa.Compile( true ) ) bad.Add( f + ".wav" ); }
	string N( float v ) => v.ToString( "0.###", inv );
	var json = $"{{\n  \"UI\": false,\n  \"Volume\": \"{N( vol * .92f )} {N( vol )}\",\n  \"Pitch\": \"{N( 1 - spread )} {N( 1 + spread )}\",\n  \"Decibels\": 70,\n  \"SelectionMode\": \"Random\",\n  \"Sounds\": [{string.Join( ", ", files.Select( f => $"\"sounds/ironvale/{f}.vsnd\"" ) )}],\n  \"DistanceAttenuation\": true,\n  \"Distance\": {N( reach * U )},\n  \"OcclusionEnabled\": true,\n  \"AirAbsorption\": false,\n  \"__references\": [],\n  \"__version\": 1\n}}\n";
	var p = System.IO.Path.Combine( dir, id + ".sound" ); if ( !System.IO.File.Exists( p ) || System.IO.File.ReadAllText( p ) != json ) System.IO.File.WriteAllText( p, json );
	var a = Editor.AssetSystem.FindByPath( p ) ?? Editor.AssetSystem.RegisterFile( p ); a?.Compile( true ); ev[id] = ResourceLibrary.Get<SoundEvent>( $"sounds/ironvale/{id}.sound" ); if ( ev[id] is null ) bad.Add( id + ".sound" );
}
for ( int i = 1; i <= 3; i++ ) Event( $"arcade_machines_{i}", new[] { $"arcade_machines_{i}" }, .34f, 26 );
Event( "arcade_coin", new[] { "arcade_coin" }, .4f, 20, .03f ); Event( "arcade_tokens", new[] { "arcade_tokens" }, .42f, 20, .06f ); Event( "arcade_tickets", new[] { "arcade_tickets" }, .4f, 16, .05f ); Event( "arcade_puck", new[] { "arcade_puck_1", "arcade_puck_2" }, .5f, 20, .06f ); Event( "arcade_buttons", new[] { "arcade_buttons" }, .4f, 12, .08f ); Event( "arcade_win", new[] { "arcade_win" }, .32f, 26, .05f );
Event( "casino_slots", new[] { "casino_slots" }, .3f, 24 ); Event( "casino_lounge", new[] { "casino_lounge" }, .3f, 22 ); Event( "casino_chips", new[] { "casino_chips_1", "casino_chips_2", "casino_chips_3" }, .5f, 14, .06f ); Event( "casino_shuffle", new[] { "casino_shuffle" }, .5f, 12, .05f ); Event( "casino_win", new[] { "casino_win" }, .3f, 28, .04f ); Event( "casino_cheer", new[] { "casino_cheer" }, .32f, 26, .06f );
Event( "crowd_busy", new[] { "crowd_busy" }, .24f, 24 ); Event( "crowd_low", new[] { "crowd_low" }, .22f, 20 );
Event( "bar_band", new[] { "bar_band" }, .42f, 28 ); Event( "bar_glass", new[] { "bar_glass_1", "bar_glass_2" }, .4f, 14, .08f ); Event( "bar_pool", new[] { "bar_pool_1", "bar_pool_2" }, .6f, 18, .05f ); Event( "bar_dart", new[] { "bar_dart" }, .5f, 12, .08f );
Event( "club_music", new[] { "club_music" }, .6f, 30 ); Event( "club_muffled", new[] { "club_muffled" }, .5f, 18 );
if ( bad.Count > 0 ) return new { failed = "not compiled yet, nothing placed: run again", bad };

var root = Root( "Room Sound" ); root.Tags.Remove( "world" ); int loops = 0, now_and_then = 0;
SoundPointComponent Emit( string id, float x, float y, float z ) { var g = new GameObject( false, "Sound " + id ); g.Parent = root; g.WorldPosition = new Vector3( x, y, z ) * U; var c = g.Components.Create<SoundPointComponent>(); c.SoundEvent = ev[id]; c.PlayOnStart = true; return c; }
void Loop( string id, float x, float y, float z ) { var c = Emit( id, x, y, z ); c.Repeat = false; c.GameObject.Enabled = true; loops++; }
void Now( string id, float x, float y, float z, float lo, float hi ) { var c = Emit( id, x, y, z ); c.PlayOnStart = false; c.Repeat = true; c.MinRepeatTime = lo; c.MaxRepeatTime = hi; c.GameObject.Enabled = true; now_and_then++; }

// ---- Lucky Gull arcade, hall 20 x 19 m, floor 14.2
Loop( "arcade_machines_1", -130.5f, -923.5f, 15.4f ); Loop( "arcade_machines_2", -121.5f, -918f, 15.4f ); Loop( "arcade_machines_3", -115.5f, -924f, 15.4f ); Loop( "crowd_low", -122.5f, -923f, 16f );
Now( "arcade_coin", -128.5f, -924.5f, 15.2f, 7, 22 ); Now( "arcade_coin", -118f, -920f, 15.2f, 9, 28 ); Now( "arcade_tokens", -114.5f, -913f, 15.1f, 24, 70 ); Now( "arcade_tickets", -120f, -926f, 15f, 14, 40 ); Now( "arcade_puck", -122f, -914f, 15.1f, 6, 18 ); Now( "arcade_buttons", -127.8f, -921.5f, 15.2f, 5, 16 ); Now( "arcade_buttons", -117f, -925f, 15.2f, 6, 19 ); Now( "arcade_win", -131f, -919.5f, 15.6f, 28, 80 );
// ---- The Meridian: slots in the north of the hall, tables in the middle, high room in the south, lounge and lobby at the front, floor 43.2
Loop( "casino_slots", -260.6f, -323f, 44.6f ); Loop( "casino_slots", -242.6f, -323f, 44.6f ); Loop( "crowd_low", -248.2f, -334.7f, 45.4f ); Loop( "casino_lounge", -241.2f, -302.4f, 45.2f ); Loop( "crowd_low", -249f, -306f, 45.2f );
foreach ( var (x, y) in new[] { (-260.8f, -330.8f), (-248.5f, -330.8f), (-254.7f, -338.6f), (-242.4f, -338.6f), (-252.4f, -351.1f) } ) Now( "casino_chips", x, y, 44.2f, 6, 24 );
Now( "casino_shuffle", -254.7f, -330.8f, 44.2f, 18, 50 ); Now( "casino_shuffle", -248.5f, -338.6f, 44.2f, 20, 55 ); Now( "casino_win", -251.6f, -323f, 44.8f, 35, 110 ); Now( "casino_cheer", -253f, -343f, 44.8f, 60, 180 ); Now( "bar_glass", -251f, -304f, 44.3f, 12, 40 );
// ---- The Freight Room: at the markers of music_bar.cs
var marks = scene.GetAllObjects( true ).Where( g => g.Name is "sound_bar_room" or "sound_bar_stage" ).ToDictionary( g => g.Name, g => g.WorldPosition / U );
if ( marks.TryGetValue( "sound_bar_stage", out var st ) ) Loop( "bar_band", st.x, st.y, st.z );
if ( marks.TryGetValue( "sound_bar_room", out var rm ) ) { Loop( "crowd_busy", rm.x, rm.y, rm.z ); Now( "bar_glass", rm.x + 2, rm.y, rm.z, 9, 30 ); }
foreach ( var (part, id, lo, hi) in new[] { ("table_pool", "bar_pool", 8f, 26f), ("dartboard", "bar_dart", 10f, 34f) } ) { var at = scene.GetAllComponents<ModelRenderer>().FirstOrDefault( r => r.Model is not null && r.GameObject.Root.Name == "Music Bar" && r.Model.ResourcePath.Contains( part ) ); if ( at is not null ) { var p = at.WorldPosition / U; Now( id, p.x, p.y, p.z + (part == "table_pool" ? .9f : 0), lo, hi ); } }
Editor.SceneEditorSession.Active.HasUnsavedChanges = true;
return new { loops, now_and_then, bar = marks.Keys.ToArray(), files = ev.Count };
