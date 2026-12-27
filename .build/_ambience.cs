#line 1 "lib.cs"
// Shared builder library, joined in front of build scripts by `sb.py cs lib.cs <script>`.
// Metres in, inches out. Faces are wound counter-clockwise seen from outside.
const float U = 39.37008f;
var scene = Editor.SceneEditorSession.Active.Scene;
if ( scene.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "Open scenes/ironvale_county.scene first" );
using var sceneScope = scene.Push();
var clock = System.Diagnostics.Stopwatch.StartNew();
var matCache = new Dictionary<string, Material>(); var modelCache = new Dictionary<string, Model>();
// Install into the project (not just this session), so the saved scene keeps working after a restart.
async Task<T> Installed<T>( string id ) where T : Resource { await Editor.AssetSystem.InstallAsync( "facepunch." + id ); return await Cloud.Load<T>( "facepunch." + id ); }
async Task Mats( params string[] ids ) { foreach ( var id in ids ) { var m = id.Contains( '/' ) ? Material.Load( id ) : await Installed<Material>( id ); if ( m is null || m.IsError ) throw new Exception( "material " + id ); matCache[id] = m; } }
async Task Models( string ids ) { foreach ( var id in ids.Split( new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries ) ) { var m = id.Contains( '/' ) ? Model.Load( id ) : await Installed<Model>( id ); if ( m is null || m.IsError ) throw new Exception( "model " + id ); modelCache[id] = m; } }
GameObject Root( string name ) { foreach ( var g in scene.GetAllObjects( true ).Where( g => g.Name == name && g.Parent == scene ).ToArray() ) g.DestroyImmediate(); var go = new GameObject( true, name ); go.Tags.Add( "world" ); go.NetworkMode = NetworkMode.Never; return go; }

// texture repeat in metres per material; anything unlisted repeats every 3.25 m (128 units)
var repeat = new Dictionary<string, float>();
var faces = new List<(string m, Vector3[] p, Vector2[] uv)>();
void Face( string m, Vector3[] p, Vector2[] uv = null )
{
	if ( uv is null )
	{
		var n = Vector3.Cross( p[1] - p[0], p[2] - p[0] ); float r = repeat.GetValueOrDefault( m, 3.2512f );
		float ax = MathF.Abs( n.x ), ay = MathF.Abs( n.y ), az = MathF.Abs( n.z );
		uv = p.Select( v => az >= ax && az >= ay ? new Vector2( v.x, -v.y ) / r : ax >= ay ? new Vector2( v.y, -v.z ) / r : new Vector2( v.x, -v.z ) / r ).ToArray();
	}
	faces.Add( (m, p, uv) );
}
void Quad( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) => Face( m, new[] { a, b, c, d } );
void Box( string m, Vector3 lo, Vector3 hi )
{
	Vector3 V( int i ) => new( (i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z );
	Quad( m, V( 0 ), V( 2 ), V( 3 ), V( 1 ) ); Quad( m, V( 4 ), V( 5 ), V( 7 ), V( 6 ) ); Quad( m, V( 0 ), V( 1 ), V( 5 ), V( 4 ) );
	Quad( m, V( 3 ), V( 2 ), V( 6 ), V( 7 ) ); Quad( m, V( 2 ), V( 0 ), V( 4 ), V( 6 ) ); Quad( m, V( 1 ), V( 3 ), V( 7 ), V( 5 ) );
}
// Extrude a closed 2D section (counter-clockwise looking back along the member) from a to b.
void Extrude( string m, Vector2[] s, Vector3 a, Vector3 b, Vector3 up )
{
	var f = (b - a).Normal; var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal; float len = (b - a).Length, at = 0, rep = repeat.GetValueOrDefault( m, 1f );
	Vector3 P( Vector3 o, Vector2 q ) => o + r * q.x + w * q.y;
	for ( int i = 0; i < s.Length; i++ )
	{
		var q = s[i]; var n = s[(i + 1) % s.Length]; float e = (n - q).Length;
		Face( m, new[] { P( a, q ), P( a, n ), P( b, n ), P( b, q ) }.Reverse().ToArray(), new[] { new Vector2( at, 0 ), new Vector2( at + e, 0 ), new Vector2( at + e, len ), new Vector2( at, len ) }.Reverse().Select( v => v / rep ).ToArray() ); at += e;
	}
}
// Rolled I/H section made of its three plates.
void IBeam( string m, Vector3 a, Vector3 b, Vector3 up, float depth, float width, float web = .012f, float flange = .018f )
{
	float d = depth / 2, w = width / 2, t = web / 2;
	Extrude( m, new Vector2[] { new( -w, -d ), new( w, -d ), new( w, -d + flange ), new( t, -d + flange ), new( t, d - flange ), new( w, d - flange ), new( w, d ), new( -w, d ), new( -w, d - flange ), new( -t, d - flange ), new( -t, -d + flange ), new( -w, -d + flange ) }, a, b, up );
}
void Bar( string m, Vector3 a, Vector3 b, float w, float h ) => Extrude( m, new Vector2[] { new( -w / 2, -h / 2 ), new( w / 2, -h / 2 ), new( w / 2, h / 2 ), new( -w / 2, h / 2 ) }, a, b, MathF.Abs( (b - a).Normal.z ) > .95f ? Vector3.Forward : Vector3.Up );
int faceTotal = 0;
MeshComponent Flush( string name, GameObject parent, bool solid = true, float smooth = 0, Color? tint = null, bool shadows = true )
{
	if ( faces.Count == 0 ) return null;
	var c = Vector3.Zero; foreach ( var f in faces ) c += f.p[0]; c /= faces.Count; c = new Vector3( MathF.Round( c.x ), MathF.Round( c.y ), MathF.Round( c.z ) );
	var go = new GameObject( false, name ); go.Parent = parent; go.WorldPosition = c * U; go.Tags.Add( "world" );
	var mesh = new PolygonMesh(); var weld = new Dictionary<(int, int, int), HalfEdgeMesh.VertexHandle>();
	foreach ( var (m, p, uv) in faces )
	{
		HalfEdgeMesh.VertexHandle[] v;
		if ( smooth > 0 ) v = p.Select( q => { var l = (q - c) * U; var k = ((int)MathF.Round( l.x * 8 ), (int)MathF.Round( l.y * 8 ), (int)MathF.Round( l.z * 8 )); if ( !weld.TryGetValue( k, out var h ) ) weld[k] = h = mesh.AddVertex( l ); return h; } ).ToArray();
		else v = mesh.AddVertices( p.Select( q => (q - c) * U ).ToArray() );
		var face = mesh.AddFace( v ); if ( !face.IsValid ) face = mesh.AddFace( mesh.AddVertices( p.Select( q => (q - c) * U ).ToArray() ) );
		mesh.SetFaceMaterial( face, matCache[m] ); mesh.SetFaceTextureCoords( face, uv );
	}
	var mc = go.Components.Create<MeshComponent>(); mc.Static = true; mc.SmoothingAngle = smooth; mc.Color = tint ?? Color.White;
	mc.Collision = solid ? MeshComponent.CollisionType.Mesh : MeshComponent.CollisionType.None; if ( !shadows ) mc.RenderType = ModelRenderer.ShadowRenderType.Off;
	mc.Mesh = mesh; go.Enabled = true; faceTotal += faces.Count; faces.Clear(); return mc;
}
GameObject Put( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Rotation? rot = null, bool solid = true, Color? tint = null )
{
	var m = modelCache[id]; var go = new GameObject( false, id ); go.Parent = parent; go.WorldPosition = at * U; go.WorldRotation = rot ?? Rotation.FromYaw( yaw ); go.WorldScale = scale; go.Tags.Add( "world" );
	var r = go.Components.Create<ModelRenderer>(); r.Model = m; if ( tint is Color t ) r.Tint = t;
	if ( solid && (m.Physics?.Parts.Count ?? 0) > 0 ) { var c = go.Components.Create<ModelCollider>(); c.Model = m; c.Static = true; }
	go.Enabled = true; return go;
}
PointLight Lamp( Vector3 at, float metres, Color c, GameObject parent, bool shadows = false )
{
	var go = new GameObject( true, "Lamp" ); go.Parent = parent; go.WorldPosition = at * U; var l = go.Components.Create<PointLight>(); l.Radius = metres * U; l.LightColor = c; l.Shadows = shadows; return l;
}
var heights = System.IO.File.ReadAllBytes( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/height.f32" ) );
float Ground( float x, float y )
{
	float fx = Math.Clamp( (x + 1280) / 1.25f - .5f, 0, 2046 ), fy = Math.Clamp( (y + 1280) / 1.25f - .5f, 0, 2046 ); int i = (int)fx, j = (int)fy; float u = fx - i, w = fy - j;
	float A( int a, int b ) => BitConverter.ToSingle( heights, (b * 2048 + a) * 4 );
	return A( i, j ) * (1 - u) * (1 - w) + A( i + 1, j ) * u * (1 - w) + A( i, j + 1 ) * (1 - u) * w + A( i + 1, j + 1 ) * u * w;
}

#line 1 "ambience.cs"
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
Ball( "coast", 210, -915, 150 ); Ball( "coast", -70, -905, 100 );
foreach ( var (x, y) in new[] { (900f, 745f), (790f, 745f), (1000f, 745f), (900f, 850f), (900f, 640f) } ) Ball( "lake", x, y, 125 );
foreach ( var (x, y, r) in new[] { (1045f, 380f, 130f), (650f, 300f, 180f), (620f, 650f, 170f), (0f, 300f, 200f), (650f, -500f, 200f) } ) Ball( "mountain", x, y, r );
foreach ( var (x, y, r) in new[] { (-900f, -770f, 170f), (-866f, -600f, 170f), (-1080f, -800f, 180f), (-800f, -930f, 110f), (-640f, -700f, 170f) } ) Ball( "desert", x, y, r );
int copied = 0; foreach ( var v in vols ) { if ( v.type != "Box" ) continue; var t = Zone( v.root is "Caves" or "Copperhead Mine" ? "cave" : "tunnel", v.pos + v.b.Center, SoundscapeTrigger.TriggerType.Box ); /* half extents */ t.BoxSize = v.b.Size / 2; copied++; }
return new { counts, reverbVolumes = vols.GroupBy( v => v.root + "/" + v.type ).ToDictionary( g => g.Key, g => g.Count() ), copied, firstBox = copied > 0 ? (vols[0].b.Size / U).ToString() : "" };
