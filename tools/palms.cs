// Palms and beach planting of the whole beach town (root "Palms"). Run from tools: python sb.py cs lib.cs palms.cs
// Everything to be planted is in the DATA block, each group with its reason. A plant is only set where traces show clear ground: otherwise it moves
// up to 1.5 m within its zone or is left out, so the script can be run again on whatever stands there. Results: .build/palms_placed.json, .build/palms_skipped.txt
// Models and materials come from make_palm.py. All positions in metres.
const string SANDM = "materials/ironvale_cove/cove_sand.vmat", KERBM = "materials/sbox/wall/concrete_painted_a.vmat", MULCH = "floor_gravel_sand_a", FADE = "materials/ironvale_palms/bed_litter.vmat";
const string TALL = "palm_fan_tall", MID = "palm_fan_mid", COCO = "palm_coco", BIRD = "bird_of_paradise", AGAVE = "agave", NAU = "naupaka", GRASS = "dune_grass";
const int MAXPLANTS = 260;
await Mats( SANDM, KERBM, MULCH, FADE ); repeat[SANDM] = 4; repeat[MULCH] = 2.2f; repeat[KERBM] = 3.25f;
foreach ( var n in new[] { TALL, MID, COCO, BIRD, AGAVE, NAU, GRASS } ) { var m = Model.Load( $"models/ironvale_palms/{n}.vmdl" ); if ( m is null || m.IsError ) throw new Exception( "model " + n ); modelCache[n] = m; }
var root = Root( "Palms" );

// ============================================================================================ DATA
// Rows in a well at the kerb: the kerb itself is found by trace, outwards from the middle of the carriageway.
var kerbRows = new List<(string group, string id, float x, float y, float dx, float dy)>();
for ( int i = 0; i < 16; i++ ) if ( i != 12 ) kerbRows.Add( ("Strand Street", TALL, -177 + i * 15f, -880, 0, -1) );   // south side only: the north sidewalk is 2.3 m wide and stays clear; x 3 would narrow the walk to 1.2 m
foreach ( float y in new[] { -834f, -845f, -861f, -872f, -883f, -898f, -909f, -919f } ) foreach ( int s in new[] { -1, 1 } ) kerbRows.Add( ("Palm Avenue", TALL, y > -838 ? 170 + (-820 - y) / 9 : y > -858 ? 172 + (-838 - y) * .15f : 175, y, s, 0) );   // the avenue is named for them; it frames the sea
for ( int i = 0; i < 6; i++ ) foreach ( int s in new[] { -1, 1 } ) kerbRows.Add( ("Surfside Drive", MID, 194 + i * 16f, -888, 0, s) );                    // lower palms: a street of houses
// The promenade's lamp strip, y -937.9: single tall palms between the lamps, to be seen from the pier and the water. Not at the pier, the steps or a street end.
var strip = new (float x, float y)[] { (-196, -937.88f), (-177, -937.88f), (-152, -937.88f), (-117, -937.88f), (-104, -937.88f), (-88, -937.88f), (-74, -937.88f), (-48, -937.88f), (-34, -937.88f), (-20, -937.88f), (-4, -937.88f), (24, -937.88f), (49, -937.88f), (72.5f, -937.88f) };
// Places named by the owners of the ground: islands of the town car park, wells of the market and of the marina road
var named = new (string group, string id, float x, float y)[] { ("Car parks", MID, -17.3f, -861.6f), ("Car parks", MID, -1.7f, -861.6f), ("Car parks", MID, 11.3f, -861.6f), ("Car parks", MID, -12.3f, -871.4f), ("Car parks", MID, .7f, -871.4f), ("Car parks", MID, 11.3f, -871.4f),
	("Market", TALL, 16.4f, -861.4f), ("Market", TALL, 37.6f, -861.4f), ("Marina road", TALL, 126.8f, -862), ("Marina road", TALL, 126.8f, -876), ("Marina road", TALL, 126.8f, -890), ("Marina road", TALL, 126.8f, -904), ("Marina road", TALL, 126.8f, -918), ("Marina road", TALL, 126.8f, -950) };
// Ground that must stay free: x0, y0, x1, y1
var keep = new (string why, float x0, float y0, float x1, float y1)[] { ("fire station bay", -110, -884, -99, -870), ("view of the plaza fountain", -123, -874, -119, -869), ("marina road", 116.6f, -957, 125.4f, -833), ("marina road mouth", 113, -850, 129, -833), ("slipway", 95.5f, -1011, 106, -970), ("boat yard", 104, -935, 119, -884), ("Lot 3", 8, -912, 46.5f, -887), ("Lot 4", -13.2f, -906, 5.5f, -887),
	// Surfside, with 0.45 m added at drives for the half width of a well
	("driveway", 193.05f, -884.8f, 201.95f, -881.4f), ("driveway", 213.25f, -884.8f, 217.55f, -881.4f), ("driveway", 224.95f, -884.8f, 230.85f, -881.4f), ("driveway", 247.45f, -884.8f, 251.75f, -881.4f), ("driveway", 258.95f, -884.8f, 264.85f, -881.4f), ("driveway", 183.35f, -894.6f, 187.65f, -891.2f), ("driveway", 195.55f, -894.6f, 199.85f, -891.2f), ("driveway", 207.75f, -894.6f, 212.05f, -891.2f), ("driveway", 235.55f, -894.6f, 243.45f, -891.2f), ("gas station drive", 179.05f, -881.35f, 182.95f, -876.45f), ("beach parking mouth", 165.5f, -891.95f, 170.95f, -884.05f), ("sea view", 170, -1000, 180, -924), ("Surfside lot", 217.4f, -881.9f, 238.6f, -859.8f), ("Surfside lot", 251.6f, -881.9f, 272.2f, -861) };
string Kept( float x, float y ) => keep.Where( k => x > k.x0 && x < k.x1 && y > k.y0 && y < k.y1 ).Select( k => "kept free: " + k.why ).FirstOrDefault();
// Groups on open ground. p = palms (model, dx, dy, scale, lean yaw), q = plants at their feet (model, dx, dy, scale).
var groups = new List<(string name, string why, float x, float y, (string id, float dx, float dy, float s, float yaw)[] p, (string id, float dx, float dy, float s)[] q)>();
void G( string name, string why, float x, float y, (string, float, float, float, float)[] p, params (string, float, float, float)[] q ) => groups.Add( (name, why, x, y, p, q) );
(string, float, float, float, float)[] Three( float yaw ) => new[] { (COCO, 0f, 0f, 1.08f, yaw), (COCO, 1.9f, 1.1f, .92f, yaw + 70), (COCO, -1.2f, 1.9f, .85f, yaw - 75) };
(string, float, float, float, float)[] Two( float yaw ) => new[] { (COCO, 0f, 0f, 1.04f, yaw), (COCO, 1.7f, .9f, .88f, yaw + 80) };
(string, float, float, float, float)[] One( string id, float s, float yaw = 0 ) => new[] { (id, 0f, 0f, s, yaw) };
var none = Array.Empty<(string, float, float, float, float)>();
// pier entrance: both flanks, on the sand below the wall
G( "Pier entrance", "marks the way onto the pier", -151.5f, -945.2f, Three( 200 ), (NAU, .9f, 2.0f, .9f), (NAU, -2.4f, .5f, .75f), (GRASS, 1.4f, -.7f, 1), (GRASS, -.6f, -1.1f, .9f) );
G( "Pier entrance", "marks the way onto the pier", -128.6f, -945.0f, Three( -20 ), (NAU, -.9f, 1.4f, .85f), (NAU, 2.6f, -.4f, .8f), (GRASS, -1.2f, -.8f, 1), (GRASS, .9f, -1.2f, .9f) );
// beach accesses
G( "Beach accesses", "steps at Harbour Row", -69.5f, -945.0f, Two( 215 ), (NAU, -1.5f, .6f, .9f), (GRASS, .8f, -1.0f, 1), (GRASS, -.9f, -1.2f, .85f) );
G( "Beach accesses", "west ramp", -194, -945.2f, Two( 230 ), (NAU, -1.4f, 1f, .9f), (GRASS, .9f, -1f, 1) );
G( "Beach accesses", "east boardwalk", 78.5f, -946.5f, Three( -35 ), (NAU, -1.5f, -.4f, .85f), (GRASS, 1.0f, -1.1f, 1), (GRASS, 2.9f, 0, .9f) );
G( "Beach accesses", "foot of Palm Avenue", 182.5f, -944.6f, Two( -25 ), (NAU, -1.3f, .5f, .85f), (GRASS, .8f, -1.0f, 1), (GRASS, 2.6f, -.1f, .9f) );
G( "Beach accesses", "foot of Palm Avenue", 167, -944.8f, Two( 205 ), (NAU, 1.2f, -.9f, .8f), (GRASS, -1.1f, -.6f, 1) );
G( "Beach accesses", "Surfside east path", 255.5f, -945, Two( 215 ), (NAU, -1.3f, .8f, .9f), (GRASS, .7f, -1.1f, 1) );
// tiki bar
G( "Tiki bar", "shade behind the bar", 15.8f, -953.5f, Three( 200 ), (BIRD, .8f, -1.2f, .9f), (NAU, -1.3f, -.7f, .8f), (GRASS, -1.8f, .7f, 1) );
G( "Tiki bar", "shade behind the bar", 33.6f, -947.2f, Two( -10 ), (BIRD, -1.0f, .9f, .9f), (NAU, .7f, -1.1f, .75f), (GRASS, 2.6f, .1f, .9f) );
// terraces and plaza
G( "Hotel", "west garden of the hotel", -181.5f, -924, Three( 240 ), (BIRD, -1.3f, -.4f, 1), (BIRD, .7f, -1.1f, .85f), (AGAVE, 1.6f, -.3f, .9f), (NAU, -.2f, 3.0f, .9f) );
G( "Hotel", "side of the hotel drive", -181.5f, -908, Two( 160 ), (BIRD, -1.2f, .5f, 1), (AGAVE, .7f, -1f, .9f) );
// corners
G( "Corners", "Harbour Row and Sable Heights Drive", -72.5f, -860, One( MID, .92f ), (AGAVE, .9f, .7f, 1), (GRASS, -.8f, -.9f, 1) );
G( "Corners", "Harbour Row and Sable Heights Drive", -55.8f, -858.5f, One( MID, 1.0f ), (AGAVE, -.6f, .9f, .9f), (GRASS, .9f, .6f, 1) );
G( "Corners", "west bend of Strand Street", -181, -893, One( MID, 1.1f ), (AGAVE, .9f, .5f, 1), (AGAVE, .2f, -1f, .8f), (GRASS, -1f, .3f, 1) );
G( "Corners", "east bend of Strand Street", 56, -888, One( MID, 1.05f ), (AGAVE, -.8f, .7f, 1), (AGAVE, .5f, .9f, .8f), (GRASS, .8f, -.7f, 1) );
G( "Corners", "Palm Avenue at the coast road", 161.5f, -835, One( MID, 1.08f ), (AGAVE, .9f, -.5f, 1), (AGAVE, -.3f, -1f, .85f), (GRASS, -1f, .4f, 1) );
G( "Corners", "Palm Avenue at the coast road", 184, -836, One( MID, .98f ), (AGAVE, -.9f, -.5f, 1), (AGAVE, .3f, -1f, .85f), (GRASS, 1f, .4f, 1) );
// car parks
G( "Car parks", "town car park", -24.3f, -862, One( MID, 1.0f ), (AGAVE, -.3f, -1.1f, .9f), (GRASS, -.8f, .8f, 1) );
// yards: at the foot of walls and in the corners of fences
G( "Yards", "front gardens of the row houses", -54.6f, -928.6f, One( COCO, .92f, 250 ), (BIRD, -1.2f, 2.6f, .85f), (AGAVE, 1.0f, .8f, .8f) );
G( "Yards", "front gardens of the row houses", -49.6f, -925.6f, none, (BIRD, 0, 0, .85f), (AGAVE, 1.0f, -.3f, .75f), (NAU, -1.1f, -.2f, .55f) );
G( "Yards", "front gardens of the row houses", -44.4f, -928.8f, One( COCO, .88f, 290 ), (AGAVE, -.9f, .8f, .85f), (NAU, .6f, 2.6f, .6f) );
G( "Yards", "front gardens of the row houses", -38.8f, -925.6f, none, (BIRD, 0, 0, .9f), (NAU, 1.1f, -.2f, .6f), (GRASS, -1f, -.3f, .8f) );
G( "Yards", "front gardens of the row houses", -33.6f, -928.4f, One( COCO, .95f, 280 ), (BIRD, 1.0f, 2.5f, .85f), (AGAVE, -.9f, .7f, .8f) );
G( "Yards", "back gardens of the row houses", -50, -912.5f, One( COCO, 1.0f, 60 ), (NAU, .9f, -.7f, .6f) );
G( "Yards", "back gardens of the row houses", -34.5f, -912.5f, One( COCO, .9f, 110 ), (NAU, -.9f, -.7f, .6f) );
G( "Yards", "garden of the lofts", -106.4f, -927.5f, none, (NAU, 0, 0, .85f), (AGAVE, 1.2f, .4f, .9f), (GRASS, .4f, -1.1f, .9f) );
G( "Yards", "beside the board racks", -76.8f, -911.6f, One( COCO, .95f, 190 ), (BIRD, 1.1f, .4f, .85f), (GRASS, -.3f, -1f, .9f) );
G( "Yards", "lounge garden behind the pub", -17, -903.4f, Two( 20 ), (BIRD, -1.2f, -.7f, .95f), (AGAVE, -.6f, 1.2f, .85f) );
G( "Yards", "lounge garden behind the pub", -26.2f, -889, One( COCO, 1.02f, 200 ), (AGAVE, 1.0f, .5f, .9f), (NAU, .3f, -1.2f, .7f) );
// Surfside's Ocean Front Walk has wells of its own; only its end by the overlook gets a group
G( "Ocean Front Walk", "east end, towards the bluff", 283, -930, Three( -30 ), (NAU, -1.3f, .4f, .9f), (NAU, 1.4f, -.9f, .8f), (GRASS, .4f, -1.4f, 1), (GRASS, 3f, .2f, .9f) );

// ============================================================================================ what stands there now
const float VOX = .25f, RX0 = -215, RX1 = 305, RY0 = -962, RY1 = -815; var vox = new HashSet<(int, int, int)>(); var doors = new List<Vector2>(); var trees = new List<Vector2>();
(int, int, int) VK( Vector3 p ) => ((int)MathF.Floor( p.x / VOX ), (int)MathF.Floor( p.y / VOX ), (int)MathF.Floor( p.z / VOX ));
bool InZone( Vector3 p ) => p.x > RX0 && p.x < RX1 && p.y > RY0 && p.y < RY1;
foreach ( var c in scene.GetAllComponents<MeshComponent>() )   // signs, awnings and the like have no collision, so traces miss them
{
	if ( c.Collision != MeshComponent.CollisionType.None || c.Mesh is null || !InZone( c.WorldPosition / U ) || c.GameObject.Root == root ) continue; cancellationToken.ThrowIfCancellationRequested();
	foreach ( var f in c.Mesh.FaceHandles )
	{
		var p = c.Mesh.GetFaceVertexPositions( f, c.WorldTransform ).Select( q => q / U ).ToArray(); if ( p.Length < 3 ) continue;
		for ( int k = 1; k + 1 < p.Length; k++ ) { Vector3 a = p[k] - p[0], b = p[k + 1] - p[0]; int n = Math.Clamp( (int)MathF.Ceiling( MathF.Max( a.Length, b.Length ) / .22f ), 1, 60 ); for ( int i = 0; i <= n; i++ ) for ( int j = 0; j <= n - i; j++ ) vox.Add( VK( p[0] + a * ((float)i / n) + b * ((float)j / n) ) ); }
	}
}
foreach ( var r in scene.GetAllComponents<ModelRenderer>() )
{
	var at = r.WorldPosition / U; if ( !InZone( at ) || r.GameObject.Root == root ) continue;
	if ( r.GameObject.Name.Contains( "tree" ) ) trees.Add( new Vector2( at.x, at.y ) ); if ( r.GameObject.Name.Contains( "door" ) || r.GameObject.Components.Get<Sandbox.Mapping.Door>( FindMode.EverythingInSelfAndAncestors ) is not null ) doors.Add( new Vector2( at.x, at.y ) );
	if ( r.GameObject.Components.Get<Collider>() is not null || r.Model is null ) continue; var b = r.Bounds; var lo = b.Mins / U; var hi = b.Maxs / U; if ( (hi - lo).Length > 8 ) continue;
	for ( float x = lo.x; x <= hi.x; x += VOX ) for ( float y = lo.y; y <= hi.y; y += VOX ) for ( float z = lo.z; z <= hi.z; z += VOX ) vox.Add( VK( new Vector3( x, y, z ) ) );
}
foreach ( var d in scene.GetAllComponents<Sandbox.Mapping.Door>() ) if ( InZone( d.WorldPosition / U ) ) doors.Add( new Vector2( d.WorldPosition.x / U, d.WorldPosition.y / U ) );
bool Vox( float x, float y, float r, float z0, float z1 )
{
	for ( float a = x - r; a <= x + r + .01f; a += VOX ) for ( float b = y - r; b <= y + r + .01f; b += VOX ) for ( float z = z0; z <= z1; z += VOX ) if ( vox.Contains( VK( new Vector3( a, b, z ) ) ) ) return true;
	return false;
}
// Ground class: S sand (terrain or a sand yard), P paving, G gravel (may be parking), W timber walk, R road, B bike path, X anything else
(char c, float z) At( float x, float y )
{
	float g = Ground( x, y ); var t = scene.Trace.Ray( new Vector3( x, y, g + 3 ) * U, new Vector3( x, y, g - 1.2f ) * U ).WithoutTags( "trigger" ).IgnoreGameObjectHierarchy( root ).Run();
	if ( !t.Hit || t.StartedSolid ) return ('X', g); float z = t.EndPosition.z / U; if ( t.GameObject is null || t.Normal.z < .9f ) return ('X', z);
	if ( t.Component is Terrain || t.GameObject?.Name == "Ironvale Terrain" ) return ('S', z); if ( t.Component is not MeshComponent mc ) return ('X', z);
	string m; try { m = System.IO.Path.GetFileNameWithoutExtension( mc.Mesh.GetFaceMaterial( mc.Mesh.TriangleToFace( t.Triangle ) )?.Name ?? "" ); } catch { return ('X', z); }
	var c = mc.Color; if ( m.Contains( "asphalt" ) ) return ('R', z); bool raised = z > g + .7f; if ( raised ) return ('X', z);
	if ( m.Contains( "gravel" ) ) return ('G', z); if ( m.Contains( "sand" ) ) return ('S', z);
	if ( m.StartsWith( "concrete" ) ) return (c.g > c.r * 1.4f ? 'B' : c.r > c.g * 1.5f ? 'X' : c.r > c.b * 1.13f ? 'S' : 'P', z); if ( m.StartsWith( "wood_trim_painted" ) && t.GameObject.Name.Contains( " board" ) ) return ('W', z);
	return (m.StartsWith( "floor_pavement" ) || m.StartsWith( "stone_brick_tile" ) ? 'P' : 'X', z);
}
// Nothing may stand in the open ends of the streets and the pier: from there one sees the sea.
bool View( float x, float y, bool given = false ) => y < -922 && (MathF.Abs( x + 62 ) < (given ? 3.4f : 5.5f) || MathF.Abs( x - 175 ) < 5.4f || MathF.Abs( x + 140 ) < 6);

// ============================================================================================ planting
var last = new List<Action>(); // small plants in wells come last: palms and beds go first within the limit
var done = new List<(string id, float x, float y, float r)>(); var placed = new List<object>(); var skipped = new List<string>(); var per = new SortedDictionary<string, SortedDictionary<string, int>>(); int plants = 0, moved = 0;
var folders = new Dictionary<string, GameObject>(); GameObject Folder( string n ) { if ( !folders.TryGetValue( n, out var g ) ) { folders[n] = g = new GameObject( true, n ) { Parent = root }; g.Tags.Add( "world" ); } return g; }
float Height( string id ) => id == TALL ? 16.4f : id == MID ? 9.4f : 8.6f;
bool Palm( string id ) => id.StartsWith( "palm" );
string PalmFault( string id, float x, float y, float z, float s, ref float yaw, float gap, bool given = false )
{
	if ( plants >= MAXPLANTS ) return "limit of 260"; if ( Kept( x, y ) is string kept ) return kept; if ( View( x, y, given ) ) return "sea view"; if ( doors.Any( d => (d - new Vector2( x, y )).Length < 1.9f ) ) return "door";
	if ( trees.Any( d => (d - new Vector2( x, y )).Length < 4.5f ) ) return "another tree"; foreach ( var q in done ) if ( Palm( q.id ) && MathF.Sqrt( (q.x - x) * (q.x - x) + (q.y - y) * (q.y - y) ) < gap ) return "another palm";
	if ( Vox( x, y, .45f, z + .4f, z + 2.6f ) ) return "sign or awning"; float h = Height( id ) * s, first = yaw;
	foreach ( float turn in id == COCO ? new[] { 0f, 35, -35, 70, -70, 110, -110, 150, 180 } : new[] { 0f } )
	{
		float a = (first + turn) * MathF.PI / 180; var lean = id == COCO ? 3.1f * s : .3f; bool hit = false; Vector3 On( float t ) => new( x + MathF.Cos( a ) * lean * (1 - MathF.Pow( 1 - t, 1.9f )), y + MathF.Sin( a ) * lean * (1 - MathF.Pow( 1 - t, 1.9f )), z + h * t );
		for ( int k = 0; k < 4 && !hit; k++ ) { var p = k == 0 ? new Vector3( x, y, z + .75f ) : On( k / 4f ); var q = On( (k + 1) / 4f ); hit = scene.Trace.Sphere( .38f * U, p * U, q * U ).WithoutTags( "trigger" ).Run().Hit || Vox( q.x, q.y, .3f, q.z - h / 4, q.z ); }
		var top = On( 1 ); float cr = id == COCO ? 2.4f : 1.5f; hit |= scene.Trace.Sphere( cr * U, (top + Vector3.Up * .2f) * U, (top + Vector3.Up * .8f) * U ).WithoutTags( "trigger" ).Run().Hit;
		if ( !hit ) { yaw = first + turn; return null; }
	}
	return "building or lamp in the way";
}
string Flat( float x, float y, float hx, float hy, string allowed, float tol, out float z )
{
	z = 0; float lo = 1e9f, hi = -1e9f;
	for ( int i = -2; i <= 2; i++ ) for ( int j = -2; j <= 2; j++ ) { var (c, h) = At( x + hx * i / 2, y + hy * j / 2 ); if ( i == 0 && j == 0 ) z = h; if ( !allowed.Contains( c ) ) return c switch { 'R' => "road", 'B' => "bike path or court", 'P' or 'W' => "paving", 'G' => "gravel parking", 'S' => "open sand", _ => "building, floor or furniture" }; lo = MathF.Min( lo, h ); hi = MathF.Max( hi, h ); }
	return hi - lo > tol ? "step or edge" : null;
}
void Plant( string group, string id, float x, float y, float z, float s, float yaw, Random r )
{
	var rot = Rotation.FromYaw( yaw ); if ( id == TALL || id == MID ) rot = Rotation.FromAxis( new Vector3( MathF.Cos( yaw * 2.1f ), MathF.Sin( yaw * 2.1f ), 0 ), 1.6f * (float)r.NextDouble() ) * rot;
	var go = Put( id, new Vector3( x, y, z ), yaw, Folder( group ), s, rot, Palm( id ) ); if ( id == GRASS ) go.Components.Get<ModelRenderer>().RenderType = ModelRenderer.ShadowRenderType.Off;
	plants++; done.Add( (id, x, y, id switch { NAU => .75f * s, BIRD => .5f * s, AGAVE => .55f * s, GRASS => .3f * s, _ => .4f }) ); placed.Add( new object[] { id, x, y } );
	if ( !per.TryGetValue( group, out var c ) ) per[group] = c = new(); c[id] = c.GetValueOrDefault( id ) + 1;
}
var bufs = new Dictionary<(string style, int cell), List<(string m, Vector3[] p, Vector2[] uv)>>(); void Use( string style, float x ) { var k = (style, (int)MathF.Floor( x / 65 )); if ( !bufs.TryGetValue( k, out var l ) ) bufs[k] = l = new(); faces = l; }
// Tree well: pale kerb 8 cm above the paving, sand inside, a few plants
void Well( string group, float x, float y, float z, float hx, float hy, int n, Random r )
{
	const float K = .1f, H = .08f; Use( "kerb", x ); Vector3 V( float a, float b, float c ) => new( x + a, y + b, z + c );
	foreach ( var (x0, y0, x1, y1) in new[] { (-hx, -hy, hx, -hy + K), (-hx, hy - K, hx, hy), (-hx, -hy + K, -hx + K, hy - K), (hx - K, -hy + K, hx, hy - K) } ) Quad( KERBM, V( x0, y0, H ), V( x1, y0, H ), V( x1, y1, H ), V( x0, y1, H ) );
	Vector3[] o = { V( -hx, -hy, 0 ), V( hx, -hy, 0 ), V( hx, hy, 0 ), V( -hx, hy, 0 ) }; float ix = hx - K, iy = hy - K; Vector3[] e = { V( -ix, -iy, 0 ), V( ix, -iy, 0 ), V( ix, iy, 0 ), V( -ix, iy, 0 ) }; var up = Vector3.Up;
	for ( int i = 0; i < 4; i++ ) { int j = (i + 1) % 4; Quad( KERBM, o[i] - up * .06f, o[j] - up * .06f, o[j] + up * H, o[i] + up * H ); Quad( KERBM, e[j] - up * .02f, e[i] - up * .02f, e[i] + up * H, e[j] + up * H ); }
	Use( "sand", x ); var mid = V( 0, 0, .075f ); for ( int i = 0; i < 4; i++ ) Face( SANDM, new[] { e[i] + up * .035f, e[(i + 1) % 4] + up * .035f, mid } );
	Shade( x, y, z + .062f, .52f );
	WellPlants( group, x, y, z, hx, hy, n, r );
}
void WellPlants( string group, float x, float y, float z, float hx, float hy, int n, Random r )
{
	last.Add( () =>
	{
		var set = (n % 5) switch { 0 => new[] { (GRASS, .7f) }, 1 => new[] { (AGAVE, .55f) }, 2 => new[] { (GRASS, .75f) }, 3 => new[] { (NAU, .42f) }, _ => Array.Empty<(string, float)>() };
		float side = n % 2 == 0 ? 1 : -1; foreach ( var (id, s) in set ) { float l = MathF.Max( hx, hy ) - .42f; var at = hx >= hy ? new Vector2( side * l, 0 ) : new Vector2( 0, side * l ); if ( hx == hy ) at = new Vector2( side * .24f, .24f ); if ( plants < MAXPLANTS ) Plant( group, id, x + at.x, y + at.y, z + .03f, s, r.Next( 360 ), r ); side = -side; }
	} );
}
// Dark ground close to a trunk, fading outwards
void Shade( float x, float y, float z, float w ) { Use( "fade", x ); for ( int i = 0; i < 10; i++ ) { Vector3 P( int k, float d ) { float a = k * MathF.Tau / 10; return new( x + MathF.Cos( a ) * d, y + MathF.Sin( a ) * d, d > .2f ? z - .012f : z ); } Face( FADE, new[] { P( i, .1f ), P( i, w ), P( i + 1, w ), P( i + 1, .1f ) }, new Vector2[] { new( i * .1f, .8f ), new( i * .1f, .1f ), new( i * .1f + .1f, .1f ), new( i * .1f + .1f, .8f ) } ); } }

int spot = 0;
// 1. tree wells which the street scripts left open: a square of sand, 1.0 to 1.7 m wide, with a kerb or paving on all four sides
var wells = new List<(float x, float y, float z, float r)>();
for ( float wy = -953; wy < -858; wy += .5f )
{
	cancellationToken.ThrowIfCancellationRequested(); for ( float wx = -205; wx < 292; wx += .5f )
	{
		if ( wells.Any( w => MathF.Abs( w.x - wx ) < 1.5f && MathF.Abs( w.y - wy ) < 1.5f ) ) continue; var (c, z) = At( wx, wy ); if ( c != 'S' || z < Ground( wx, wy ) + .03f ) continue;
		float Out( float dx, float dy ) { for ( float d = .1f; d < 2.6f; d += .05f ) { var (k, h) = At( wx + dx * d, wy + dy * d ); if ( k != 'S' || MathF.Abs( h - z ) > .02f ) return k == 'P' && MathF.Abs( h - z ) < .12f ? d : 99; } return 99; }
		float e = Out( 1, 0 ), w0 = Out( -1, 0 ); if ( e + w0 > 1.8f ) continue; float n = Out( 0, 1 ), s = Out( 0, -1 ); if ( n + s > 1.8f || MathF.Min( e + w0, n + s ) < .9f ) continue; wells.Add( (wx + (e - w0) / 2, wy + (n - s) / 2, z, MathF.Min( e + w0, n + s ) / 2) );
	}
}
foreach ( var (group, wish, nx, ny) in named )
{
	string id = wish;
	spot++; var r = new Random( 700 + spot ); float s = .9f + .2f * (float)r.NextDouble(), yaw = r.Next( 360 ), x = nx, y = ny; int k = wells.FindIndex( w => MathF.Abs( w.x - nx ) < 1.1f && MathF.Abs( w.y - ny ) < 1.1f ); bool open = k >= 0; float z = 0, half = .5f; string f = null; if ( open ) { (x, y, z, half) = wells[k]; wells.RemoveAt( k ); }
	else f = Flat( x, y, .45f, .45f, "SPG", .06f, out z ); f ??= Vox( x, y, .4f, z + .25f, z + 2 ) ? "sign or furniture" : PalmFault( id, x, y, z, s, ref yaw, 4.5f, true );
	if ( f != null && k >= 0 ) foreach ( var lower in new[] { MID, COCO } ) if ( PalmFault( lower, x, y, z, s, ref yaw, 4.5f, true ) is null ) { id = lower; f = null; break; }   // a lower palm where a tall one does not fit
	if ( f != null ) { skipped.Add( $"{group} {id} at {nx:0.0},{ny:0.0}: {f}" ); continue; }
	Plant( group, id, x, y, z, s, yaw, r ); Shade( x, y, z + .03f, MathF.Min( .62f, half - .05f ) ); WellPlants( group, x, y, z, half, half, spot, r );
}
foreach ( var (x, y, z, w) in wells )
{
	spot++; var r = new Random( 700 + spot ); string id = y > -905 && x > 186 ? MID : TALL;   // tall on the avenue, Strand Street and the front; lower in the street of houses
	 float s = .88f + .24f * (float)r.NextDouble(), yaw = r.Next( 360 ); string f = Vox( x, y, .4f, z + .2f, z + 2 ) ? "sign or furniture" : PalmFault( id, x, y, z, s, ref yaw, 4.5f, true );
	if ( f != null ) { skipped.Add( $"Wells of the street scripts {id} at {x:0.0},{y:0.0}: {f}" ); continue; } Plant( "Wells of the street scripts", id, x, y, z, s, yaw, r ); Shade( x, y, z + .02f, MathF.Min( .62f, w - .05f ) ); WellPlants( "Wells of the street scripts", x, y, z, w, w, spot, r );
}
// 2. rows at the kerb, only where the street scripts left a gap in the rhythm
foreach ( var (group, id, cx, cy, dx, dy) in kerbRows )
{
	cancellationToken.ThrowIfCancellationRequested(); spot++; var r = new Random( 700 + spot ); string why = "no kerb found"; bool ok = false;
	foreach ( float o in new[] { 0, .5f, -.5f, 1, -1, 1.5f, -1.5f } )
	{
		float ax = cx + MathF.Abs( dy ) * o, ay = cy + MathF.Abs( dx ) * o, edge = -1; int off = 0;
		for ( float d = .5f; d < 10; d += .06f ) { char c = At( ax + dx * d, ay + dy * d ).c; if ( c == 'R' ) { edge = d; off = 0; } else if ( edge > 0 && "SPGWB".Contains( c ) && ++off > 8 ) break; }
		if ( edge < 2 || edge > 9 ) { why = "road is not here"; continue; }
		bool main = group == "Strand Street"; float h = main ? .56f : .44f, room = main ? 1.6f : 1.15f; foreach ( float inn in main ? new[] { .82f, .95f, 1.1f, 1.4f } : new[] { .56f, .66f, .8f } )
		{
			float d = edge + inn, x = ax + dx * d, y = ay + dy * d, z, s = .88f + .24f * (float)r.NextDouble(), yaw = r.Next( 360 ); string f = Flat( x, y, h, h, "P", .035f, out z ); bool sand = false;
			if ( f != null ) { f = Flat( x, y, .6f, .6f, "S", .3f, out z ); sand = f == null; if ( f == "paving" || f == "open sand" ) f = "edge of the sidewalk"; }
			if ( f == null && !sand ) for ( float w = .1f; w < room; w += .1f ) { var (c, wz) = At( x + dx * (h + w), y + dy * (h + w) ); if ( !"PSGW".Contains( c ) || MathF.Abs( wz - z ) > .16f ) { f = "sidewalk too narrow"; break; } }
			if ( f == null && Vox( x, y, .5f, z + .2f, z + 2 ) ) f = "sign or furniture"; f ??= PalmFault( id, x, y, z, s, ref yaw, 9 ); if ( f != null ) { why = f; continue; }
			Plant( group, id, x, y, z, s, yaw, r ); if ( sand ) { Bed( new() { (x, y, 1.0f) }, r ); Shade( x, y, z + .075f, .7f ); } else Well( group, x, y, z, h, h, spot, r ); ok = true; if ( o != 0 ) moved++; break;
		}
		if ( ok ) break;
	}
	if ( !ok ) skipped.Add( $"{group} {id} near {cx + dx * 5:0},{cy + dy * 5:0}: {why}" );
}
// 3. the promenade strip
foreach ( var (cx, cy) in strip )
{
	spot++; var r = new Random( 700 + spot ); string why = null; bool ok = false; if ( wells.Any( w => MathF.Abs( w.x - cx ) < 11 && w.y < -926 ) ) continue; // the wells opposite do it here
	foreach ( float o in new[] { 0, .5f, -.5f, 1, -1, 1.5f, -1.5f } )
	{
		float x = cx + o, y = cy, z, s = .85f + .3f * (float)r.NextDouble(), yaw = r.Next( 360 ); string f = Flat( x, y, .75f, .47f, "PW", .035f, out z ); if ( f == null && Vox( x, y, .5f, z + .2f, z + 2 ) ) f = "sign or furniture"; f ??= PalmFault( TALL, x, y, z, s, ref yaw, 6 );
		if ( f != null ) { why = f; continue; } Plant( "Promenade", TALL, x, y, z, s, yaw, r ); Well( "Promenade", x, y, z, .75f, .47f, spot, r ); ok = true; if ( o != 0 ) moved++; break;
	}
	if ( !ok ) skipped.Add( $"Promenade {TALL} near {cx:0},{cy:0}: {why}" );
}
// 4. groups: all palms first, then the plants and beds at their feet
var beds = new List<Action>();
var ring = new List<Vector2> { default }; foreach ( float d in new[] { .5f, 1, 1.5f } ) for ( int k = 0; k < 8; k++ ) ring.Add( new Vector2( MathF.Cos( k * MathF.PI / 4 ), MathF.Sin( k * MathF.PI / 4 ) ) * d );
foreach ( var (name, reason, gx, gy, p, q) in groups )
{
	cancellationToken.ThrowIfCancellationRequested(); spot++; var r = new Random( 700 + spot ); var members = new List<(float x, float y, float r)>(); int palmsHere = 0;
	foreach ( var (id, dx, dy, s0, lean) in p )
	{
		string why = null; bool ok = false; foreach ( var o in ring )
		{
			float x = gx + dx + o.x, y = gy + dy + o.y, z, s = Math.Clamp( s0 * (.97f + .06f * (float)r.NextDouble()), .85f, 1.15f ), yaw = id == COCO ? lean : r.Next( 360 ); string f = Flat( x, y, .6f, .6f, "S", .35f, out z ); f ??= PalmFault( id, x, y, z, s, ref yaw, 1.7f ); if ( f != null ) { why ??= f; continue; }
			Plant( name, id, x, y, z, s, yaw, r ); Shade( x, y, z + .085f, .75f ); members.Add( (x, y, 1.0f) ); palmsHere++; ok = true; if ( o != default ) moved++; break;
		}
		if ( !ok && name == "Town square" ) foreach ( var o in ring )
		{
			float x = gx + o.x, y = gy + o.y, z, yaw = lean; if ( Flat( x, y, .75f, .75f, "P", .035f, out z ) != null || Vox( x, y, .6f, z + .2f, z + 2 ) || PalmFault( id, x, y, z, s0, ref yaw, 5 ) != null ) continue;
			Plant( name, id, x, y, z, s0, yaw, r ); Well( name, x, y, z, .75f, .75f, spot, r ); ok = true; break;
		}
		if ( !ok ) skipped.Add( $"{name} ({reason}) {id} near {gx + dx:0},{gy + dy:0}: {why}" );
	}
	beds.Add( () =>
	{
	if ( palmsHere == 0 && p.Length > 0 ) { if ( done.Any( d => Palm( d.id ) && MathF.Abs( d.x - gx ) < 1.6f && MathF.Abs( d.y - gy ) < 1.6f ) ) return; skipped.Add( $"{name} ({reason}): its {q.Length} small plants, as they belong to the palm" ); return; }
	foreach ( var (id, dx, dy, s) in q )
	{
		string why = null; bool ok = false; float pr = id switch { NAU => .75f * s, BIRD => .5f * s, AGAVE => .55f * s, _ => .3f * s }; foreach ( var o in ring )
		{
			float x = gx + dx + o.x, y = gy + dy + o.y, z = 0; string f = Kept( x, y ) ?? Flat( x, y, pr * .85f, pr * .85f, "S", .3f, out z ); if ( f == null && done.Any( d => MathF.Sqrt( (d.x - x) * (d.x - x) + (d.y - y) * (d.y - y) ) < (d.r + pr) * .85f ) ) f = "another plant";
			if ( f == null && (doors.Any( d => (d - new Vector2( x, y )).Length < 1.6f ) || Vox( x, y, pr * .7f, z + .15f, z + 1.2f ) || scene.Trace.Ray( new Vector3( x, y, z + .1f ) * U, new Vector3( x, y, z + 2 ) * U ).WithoutTags( "trigger" ).Run().Hit) ) f = "door or furniture"; if ( f != null ) { why ??= f; continue; }
			if ( plants >= MAXPLANTS ) { why = "limit of 260"; break; } Plant( name, id, x, y, z + .02f, s * (.92f + .16f * (float)r.NextDouble()), r.Next( 360 ), r ); members.Add( (x, y, pr + .3f) ); ok = true; break;
		}
		if ( !ok ) skipped.Add( $"{name} ({reason}) {id} near {gx + dx:0},{gy + dy:0}: {why}" );
	}
	if ( members.Count > 0 ) Bed( members, r );
	} );
}
foreach ( var b in beds ) b(); foreach ( var a in last ) a();
// One planting bed under a group: a low mound of shell mulch that follows the ground, stops at paving, sinks into the sand at its rim and fades out in a sand drift.
void Bed( List<(float x, float y, float r)> l, Random r )
{
	const int N = 30; float cx = l.Average( q => q.x ), cy = l.Average( q => q.y ); var rad = new float[N]; float ph = (float)r.NextDouble() * 6;
	for ( int i = 0; i < N; i++ ) { float a = i * MathF.Tau / N, best = .45f; var d = new Vector2( MathF.Cos( a ), MathF.Sin( a ) ); foreach ( var (x, y, q) in l ) { var m = new Vector2( x - cx, y - cy ); float along = Vector2.Dot( m, d ), off = MathF.Abs( m.x * d.y - m.y * d.x ); if ( off < q && along > -q ) best = MathF.Max( best, along + MathF.Sqrt( q * q - off * off ) ); } rad[i] = best; }
	for ( int pass = 0; pass < 2; pass++ ) { var c = rad.ToArray(); for ( int i = 0; i < N; i++ ) rad[i] = MathF.Max( c[i] * .9f, (c[(i + N - 1) % N] + c[i] * 2 + c[(i + 1) % N]) / 4 ); }
	const int R = 5; var at = new Vector3[N, R + 1]; var fade = new Vector3[N]; float z0 = At( cx, cy ).z; var far = new float[N];
	for ( int i = 0; i < N; i++ )
	{
		float a = i * MathF.Tau / N, w = rad[i] * (1 + .07f * MathF.Sin( a * 3 + ph ) + .05f * MathF.Sin( a * 7 + ph * 2 )); float reach = 0, last = z0; for ( float d = .1f; d <= w + .6f; d += .1f ) { var (c, z) = At( cx + MathF.Cos( a ) * d, cy + MathF.Sin( a ) * d ); if ( c != 'S' || MathF.Abs( z - last ) > .12f || MathF.Abs( z - z0 ) > .16f + .05f * d ) break;   // a bed stays on level ground and does not climb a slope
			 last = z; reach = d; }
		far[i] = Math.Clamp( reach - .02f - w, 0, .55f ); w = MathF.Max( .1f, MathF.Min( w, reach ) );
		for ( int k = 0; k <= R; k++ ) { float t = (float)k / R, x = cx + MathF.Cos( a ) * w * t, y = cy + MathF.Sin( a ) * w * t; at[i, k] = new Vector3( x, y, At( x, y ).z + (k == R ? -.015f : .06f * (1 - t * t * .7f)) ); }
		float fx = cx + MathF.Cos( a ) * (w + MathF.Max( .02f, far[i] )), fy = cy + MathF.Sin( a ) * (w + MathF.Max( .02f, far[i] )); fade[i] = new Vector3( fx, fy, At( fx, fy ).z + .012f );
	}
	Use( "mulch", cx ); for ( int i = 0; i < N; i++ ) { int j = (i + 1) % N; Face( MULCH, new[] { at[i, 0], at[i, 1], at[j, 1] } ); for ( int k = 1; k < R; k++ ) { Face( MULCH, new[] { at[i, k], at[i, k + 1], at[j, k + 1] } ); Face( MULCH, new[] { at[i, k], at[j, k + 1], at[j, k] } ); } }
	// spilled mulch: from inside the bed, over its rim, out on to the sand
	Use( "fade", cx ); float run = 0; for ( int i = 0; i < N; i++ )
	{
		int j = (i + 1) % N; var u = Vector3.Up * .008f; float s0 = run / 2, s1 = (run + (at[j, R] - at[i, R]).Length) / 2; run = s1 * 2; Vector2[] T( float a, float b, float c ) => new Vector2[] { new( s0, a ), new( s0, b ), new( s1, c ), new( s1, a ) };
		Face( FADE, new[] { at[i, R - 1] + u, at[i, R] + u * 3.2f, at[j, R] + u * 3.2f, at[j, R - 1] + u }, T( .98f, .72f, .72f ) ); if ( far[i] + far[j] > .06f ) Face( FADE, new[] { at[i, R] + u * 3.2f, fade[i], fade[j], at[j, R] + u * 3.2f }, T( .72f, .72f - far[i] * 1.27f, .72f - far[j] * 1.27f ) );
	}
}
int parts = 0; foreach ( var (k, l) in bufs )
{
	faces = l; bool solid = k.style == "kerb"; var tint = k.style switch { "kerb" => new Color( 1f, .98f, .93f ), "mulch" => new Color( .74f, .62f, .48f ), "sand" => new Color( .93f, .88f, .80f ), _ => new Color( .95f, .9f, .84f ) };
	Flush( "Bed " + k.style, Folder( "Beds and wells" ), solid, k.style == "mulch" ? 60 : 0, tint, false ); parts++;
}
var build = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); System.IO.File.WriteAllText( build + "palms_placed.json", Json.Serialize( placed ) ); System.IO.File.WriteAllLines( build + "palms_skipped.txt", skipped );
return new { plants, moved, wells = wells.Count, parts, faceTotal, skipped = skipped.Count, reasons = skipped.GroupBy( s => s[(s.LastIndexOf( ':' ) + 1)..].Trim() ).Select( g => $"{g.Key}: {g.Count()}" ).ToArray(), per = per.Select( g => g.Key + ": " + string.Join( ", ", g.Value.Select( v => $"{v.Value} {v.Key}" ) ) ).ToArray(), voxels = vox.Count, doors = doors.Count, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
