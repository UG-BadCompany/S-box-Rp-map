// Area sounds. Run: python sb.py cs lib.cs ambience.cs   (after the areas, since underground zones copy their reverb volumes)
// Uses only sound files from the engine's core content. Writes Assets/sounds/ambience/iv_*.sndscape and places SoundscapeTriggers.
// The engine plays one soundscape at a time; a county-wide one hangs far overhead so that every local zone is nearer.
var dir = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "sounds", "ambience" ); System.IO.Directory.CreateDirectory( dir );
const string A = "sounds/ambience/", ST = "sounds/ambience/stings/";
string N( float v ) => v.ToString( "0.00", System.Globalization.CultureInfo.InvariantCulture );
var made = new Dictionary<string, Soundscape>(); var bad = new List<string>();
void Scape( string id, (string file, float vol)[] loops, params (string file, float lo, float hi, float near, float far)[] stings )
{
	foreach ( var l in loops ) if ( SoundFile.Load( l.file ) is not { IsValid: true } ) bad.Add( l.file );
	foreach ( var s in stings ) if ( ResourceLibrary.Get<SoundEvent>( s.file ) is null ) bad.Add( s.file );
	var json = "{\n\t\"MasterVolume\": \"0.35,1.00,0\",\n\t\"LoopedSounds\": [" + string.Join( ",", loops.Select( l => $"\n\t\t{{ \"Volume\": \"{N( l.vol )},1.00,0\", \"SoundFile\": \"{l.file}\" }}" ) ) + "\n\t],\n\t\"StingSounds\": ["
		+ string.Join( ",", stings.Select( s => $"\n\t\t{{ \"InstanceCount\": 1, \"RepeatTime\": \"{N( s.lo )},{N( s.hi )},1\", \"SoundFile\": \"{s.file}\", \"Distance\": \"{N( s.near )},{N( s.far )},1\" }}" ) ) + "\n\t]\n}\n";
	var file = System.IO.Path.Combine( dir, "iv_" + id + ".sndscape" ); if ( !System.IO.File.Exists( file ) || System.IO.File.ReadAllText( file ) != json ) System.IO.File.WriteAllText( file, json );
	var asset = Editor.AssetSystem.RegisterFile( file ); asset?.Compile( true );
	made[id] = ResourceLibrary.Get<Soundscape>( "sounds/ambience/iv_" + id + ".sndscape" ); if ( made[id] is null ) bad.Add( "iv_" + id );
}
string birds = ST + "sting-songbirds.sound", crow = ST + "sting-crow.sound", gulls = ST + "sting-gulls.sound", frog = ST + "sting-frog.sound";
Scape( "county", new[] { (A + "plains-wind-loop.vsnd", .22f), (A + "forest-day-loop.vsnd", .16f) }, (crow, 60, 200, 300, 900) );
Scape( "forest", new[] { (A + "forest-day-loop.vsnd", .5f), (A + "plains-wind-loop.vsnd", .08f) }, (crow, 40, 120, 300, 800) );
Scape( "farmland", new[] { (A + "forest-day-loop.vsnd", .22f), (A + "plains-wind-loop.vsnd", .2f) }, (crow, 30, 110, 300, 900) );
Scape( "city", new[] { (A + "plains-wind-loop.vsnd", .1f), (A + "electric_loop.vsnd", .035f) }, (crow, 90, 260, 400, 900) );
Scape( "suburb", new[] { (A + "forest-day-loop.vsnd", .28f), (A + "plains-wind-loop.vsnd", .08f) }, (crow, 70, 220, 300, 800) );
Scape( "industry", new[] { (A + "electric_loop.vsnd", .14f), (A + "plains-wind-loop.vsnd", .12f) }, (crow, 100, 260, 400, 900) );
Scape( "coast", new[] { ("sounds/water/water-movement-loop.vsnd", .3f), (A + "cliffs-wind-loop.vsnd", .16f) }, (gulls, 14, 50, 300, 900) );
Scape( "lake", new[] { ("sounds/water/water-movement-loop.vsnd", .14f), (A + "forest-day-loop.vsnd", .32f) }, (frog, 25, 90, 300, 700) );
Scape( "mountain", new[] { (A + "cliffs-wind-loop.vsnd", .4f) }, (crow, 60, 180, 400, 900) );
Scape( "desert", new[] { (A + "plains-wind-loop.vsnd", .34f), (A + "cliffs-wind-loop.vsnd", .1f) }, (crow, 60, 200, 400, 1000) );
Scape( "cave", new[] { (A + "cave-loop.vsnd", .5f) } );
Scape( "tunnel", new[] { (A + "fluorescent-humming-loop.vsnd", .1f), (A + "cave-loop.vsnd", .16f) } );
Scape( "power", new[] { (A + "electric-buzz-loop.vsnd", .2f), (A + "electric_loop.vsnd", .2f) } );
if ( bad.Count > 0 ) return new { failed = "missing sounds, nothing placed", bad = bad.Distinct().ToArray() };

// Underground zones first: read the reverb volumes before this script's own root is cleared.
var vols = scene.GetAllComponents<DspVolume>().Select( d => (root: d.GameObject.Root.Name, pos: d.WorldPosition, b: d.SceneVolume.Box, type: d.SceneVolume.Type.ToString()) ).ToArray();
var root = Root( "Ambience" ); var counts = new SortedDictionary<string, int>();
SoundscapeTrigger Zone( string id, Vector3 at, SoundscapeTrigger.TriggerType type )
{
	var g = new GameObject( true, "Sound " + id ); g.Parent = root; g.WorldPosition = at;
	var t = g.Components.Create<SoundscapeTrigger>(); t.Type = type; t.Soundscape = made[id]; t.Volume = 1; t.StayActiveOnExit = false; counts[id] = counts.GetValueOrDefault( id ) + 1; return t;
}
void Ball( string id, float x, float y, float r, float up = 2 ) => Zone( id, new Vector3( x, y, Ground( x, y ) + up ) * U, SoundscapeTrigger.TriggerType.Sphere ).Radius = r * U;
Zone( "county", new Vector3( 0, 0, 6000 ) * U, SoundscapeTrigger.TriggerType.Point );
foreach ( var (x, y) in new[] { (-440f, -290f), (-220f, -290f), (-440f, -90f), (-220f, -90f), (-330f, -190f) } ) Ball( "city", x, y, 165 );
foreach ( var (x, y, r) in new[] { (-215f, -510f, 110f), (-130f, -600f, 130f), (-60f, -720f, 130f), (-250f, -650f, 120f), (440f, 420f, 170f), (430f, 290f, 90f), (150f, 520f, 190f), (-400f, 700f, 210f), (-513f, 862f, 110f), (-800f, 935f, 150f), (795f, 1008f, 150f), (420f, 900f, 200f) } ) Ball( "forest", x, y, r );
foreach ( var (x, y, r) in new[] { (70f, 730f, 160f), (-10f, 880f, 120f), (230f, 780f, 130f) } ) Ball( "farmland", x, y, r );
foreach ( var (x, y) in new[] { (-850f, 455f), (-850f, 560f), (-850f, 655f) } ) Ball( "suburb", x, y, 100 );
Ball( "suburb", 940, -840, 110 );
foreach ( var (x, y, r) in new[] { (392f, -44f, 110f), (345f, -235f, 100f), (515f, -255f, 80f), (985f, -345f, 150f), (960f, -165f, 80f) } ) Ball( "industry", x, y, r );
for ( float x = -1000; x <= 1100; x += 150 ) { float y = -700; while ( y > -1230 && Ground( x, y ) > 9.5f ) y -= 5; Ball( "coast", x, y, 125 ); }
Ball( "coast", 210, -915, 150 ); Ball( "coast", 445, -915, 130 ); Ball( "coast", -70, -905, 100 );
foreach ( var (x, y) in new[] { (900f, 745f), (790f, 745f), (1000f, 745f), (900f, 850f), (900f, 640f) } ) Ball( "lake", x, y, 125 );
foreach ( var (x, y, r) in new[] { (1045f, 380f, 130f), (650f, 300f, 180f), (620f, 650f, 170f), (0f, 300f, 200f), (650f, -500f, 200f) } ) Ball( "mountain", x, y, r );
foreach ( var (x, y, r) in new[] { (-900f, -770f, 170f), (-866f, -600f, 170f), (-1080f, -800f, 180f), (-800f, -930f, 110f), (-640f, -700f, 170f) } ) Ball( "desert", x, y, r );
int copied = 0; foreach ( var v in vols ) { if ( v.type != "Box" ) continue; var t = Zone( v.root is "Caves" or "Copperhead Mine" ? "cave" : "tunnel", v.pos + v.b.Center, SoundscapeTrigger.TriggerType.Box ); /* half extents */ t.BoxSize = v.b.Size / 2; copied++; }
return new { counts, reverbVolumes = vols.GroupBy( v => v.root + "/" + v.type ).ToDictionary( g => g.Key, g => g.Count() ), copied, firstBox = copied > 0 ? (vols[0].b.Size / U).ToString() : "" };
