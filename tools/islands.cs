// The three islands south of the beach: Merrow Island (lighthouse, cottage, landing stage, path, lookout, signal station with a hidden room), the wreck isle and the castaway's isle.
//   python sb.py cs lib.cs islands.cs     Own root "Islands", safe to run again. Run after edge.cs and edge_trees.cs (it clears painted plants from its places). No split_planes needed.
// Everything but the path is a kit model (kit_island.py and older kits). Heights come from rays on the terrain "Ironvale Far Land"; it is not changed. Light at night: Assets/scripts/ironvale_lighthouse.csx.
// Free for building: Merrow Meadow, middle 645, -2650, about 70 x 70 m, ground z 22 to 25, trees cleared.
const string EARTH = "floor_gravel_sand_a"; await Mats( EARTH ); await Models( "wooden_door_01a" ); repeat[EARTH] = 3.4f;
var land = scene.GetAllComponents<Terrain>().First( t => t.GameObject.Name == "Ironvale Far Land" ); var root = Root( "Islands" ); GameObject here = root; var notes = new List<string>();
GameObject Area( string n ) { var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); g.NetworkMode = NetworkMode.Never; here = g; return g; }
float G( float x, float y ) { for ( int k = 0; k < 4; k++, x += .013f, y += .017f ) /* a ray exactly on a seam of the ground can slip through */ foreach ( var t in scene.Trace.Ray( new Vector3( x, y, 300 ) * U, new Vector3( x, y, -30 ) * U ).WithoutTags( "player", "trigger", "water" ).RunAll() ) if ( t.GameObject == land.GameObject ) return t.HitPosition.z / U; throw new Exception( $"no ground at {x} {y}" ); }
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
// a place with its own axes: o its origin, yaw its turn
Vector3 At( Vector3 o, float yaw, float x, float y, float z = 0 ) => o + Rotation.FromYaw( yaw ) * new Vector3( x, y, z );
GameObject K( string choice, Vector3 at, float yaw, bool solid = true, float scale = 1, Rotation? rot = null ) { var c = choice.Split( ':' ); return KitPut( c[0], at, yaw, here, c.Length > 1 ? c[1] : null, scale, rot, solid ); }
GameObject OnLand( string choice, float x, float y, float yaw, float sink = .02f, bool tilt = false, float scale = 1, bool solid = true )
{
	float z = G( x, y ); Rotation? r = null; if ( tilt ) { var n = new Vector3( G( x - .6f, y ) - G( x + .6f, y ), G( x, y - .6f ) - G( x, y + .6f ), 1.2f ).Normal; r = Rotation.FromToRotation( Vector3.Up, n ) * Rotation.FromYaw( yaw ); } return K( choice, new Vector3( x, y, z - sink ), yaw, solid, scale, r );
}
float Highest( Vector3 o, float yaw, float w, float d ) { float z = -99; for ( int i = 0; i <= 8; i++ ) for ( int j = 0; j <= 6; j++ ) { var p = At( o, yaw, w * (i / 8f - .5f), d * (j / 6f - .5f) ); z = MathF.Max( z, G( p.x, p.y ) ); } return z; }
void Door( string name, Vector3 hinge, float yaw, float turn, Func<GameObject> make, Vector3? slide = null )
{
	var k = make(); k.Name = name; foreach ( var c in k.Components.GetAll<ModelCollider>() ) c.Static = false; var d = k.Components.Create<Sandbox.Mapping.Door>(); d.AutoClose = false; d.OpenAwayFromPlayer = false; if ( slide is { } s ) { d.Mode = Sandbox.Mapping.Door.DoorMode.Sliding; d.SlideOffset = s * U; d.Speed = 40; } else d.TargetAngle = turn;
}
void Steel( string name, Vector3 o, float yaw, float x, float y, string version, float turn ) => Door( name, o, yaw, turn, () => { var g = K( "door_bunker" + version, At( o, yaw, x, y, .012f ), yaw ); g.WorldScale = new Vector3( 1.13f, 1, 1.02f ); return g; } );   // leaf 1.04 x 2.11 for an opening of 1.10 x 2.14
void Steps( Vector3 o, float yaw, float x, float y, float top ) { for ( int i = 1; i < 9; i++ ) { var p = At( o, yaw, x, y - i * .42f + .2f ); float z = o.z + top - i * .19f; if ( G( p.x, p.y ) > z - .02f ) break; K( "step_stone", p.WithZ( z ), yaw ); } }
var plantsOut = new List<(float x, float y, float r)>(); void Clear( float x, float y, float r ) => plantsOut.Add( (x, y, r) );

float Smooth( float x ) { x = Math.Clamp( x, 0, 1 ); return x * x * (3 - 2 * x); }
float Slow( int i, int row ) { int a = i / 7; float t = Smooth( i % 7 / 7f ); return Hash( a, row ) * (1 - t) + Hash( a + 1, row ) * t; }   // width changes over some seven metres, no corners
// ---- worn path that follows the ground: high in the middle, edges under the grass
void Way( string name, float half, Vector2[] c, float liftEnd = 0, bool branch = false )
{
	var g = Area( name ); var p = new List<Vector2>(); for ( int i = 0; i + 1 < c.Length; i++ ) { Vector2 a = c[Math.Max( 0, i - 1 )], b = c[i], d = c[i + 1], e = c[Math.Min( c.Length - 1, i + 2 )]; int n = Math.Max( 2, (int)MathF.Round( (d - b).Length ) ); for ( int q = 0; q < n; q++ ) { float t = q / (float)n; p.Add( .5f * (2 * b + (d - a) * t + (2 * a - 5 * b + 4 * d - e) * t * t + (3 * b - a - 3 * d + e) * t * t * t) ); } } p.Add( c[^1] );
	Vector3[] Cut( int i ) { cancellationToken.ThrowIfCancellationRequested(); var dir = (p[Math.Min( p.Count - 1, i + 1 )] - p[Math.Max( 0, i - 1 )]).Normal; var side = new Vector2( -dir.y, dir.x ); float up = liftEnd * Smooth( 1 - (p.Count - 1 - i) / 6f ), end = branch && i < 3 ? -.03f : i == 0 || i == p.Count - 1 && liftEnd == 0 ? -.20f : 0; float calm = Math.Clamp( (p.Count - 1 - i) / 8f, 0, 1 ), l = half * (1 + (Slow( i, 1 ) - .5f) * .5f * calm), r = half * (1 + (Slow( i, 2 ) - .5f) * .5f * calm); return new[] { (-r - .45f, -.22f), (-r, .11f), (0f, .15f), (l, .11f), (l + .45f, -.22f) }.Select( q => { var w = p[i] + side * q.Item1; return new Vector3( w.x, w.y, G( w.x, w.y ) + q.Item2 + end + up ); } ).ToArray(); }
	var last = Cut( 0 ); for ( int i = 1; i < p.Count; i++ ) { var now = Cut( i ); for ( int k = 0; k < 4; k++ ) { Face( EARTH, new[] { last[k], now[k], now[k + 1] } ); Face( EARTH, new[] { last[k], now[k + 1], last[k + 1] } ); } last = now; if ( i % 3 == 0 ) Clear( p[i].x, p[i].y, 2.6f ); if ( i % 60 == 0 || i == p.Count - 1 ) Flush( name, g, true, 40, new Color( .62f, .54f, .44f ), false ); }
	for ( int i = 14, s = 1; i < p.Count - 8; i += 24, s = -s ) { var dir = (p[i + 1] - p[i]).Normal; var w = p[i] + new Vector2( -dir.y, dir.x ) * s * (half + .75f); OnLand( Hash( i, 5 ) > .5f ? "signpost_stake" : "signpost_stake:grey", w.x, w.y, MathF.Atan2( dir.y, dir.x ) * 57.3f + 90, .12f ); }
}
Way( "Lighthouse path", .8f, new Vector2[] { new( 483.7f, -2409.6f ), new( 481.2f, -2419.3f ), new( 479.8f, -2432.2f ), new( 477.8f, -2442.2f ), new( 471.9f, -2456.1f ), new( 464.9f, -2471.4f ), new( 462.7f, -2485.3f ), new( 464.7f, -2496.6f ), new( 455.8f, -2499.8f ), new( 446.4f, -2498.3f ), new( 442.9f, -2506.7f ), new( 441.0f, -2515.8f ), new( 443.7f, -2526.7f ), new( 450.0f, -2533.3f ), new( 443.9f, -2539.7f ), new( 430.5f, -2541.3f ), new( 420.5f, -2540.7f ), new( 411.6f, -2535.1f ), new( 402.8f, -2534.8f ), new( 392.3f, -2536.3f ), new( 382.9f, -2537.5f ), new( 371.4f, -2541.0f ), new( 362.6f, -2542.9f ), new( 353.2f, -2548.6f ), new( 345.6f, -2553.8f ), new( 333.5f, -2549.3f ), new( 321.6f, -2543.4f ), new( 312.0f, -2536.0f ), new( 302.4f, -2528.6f ), new( 290.5f, -2522.7f ), new( 277.9f, -2518.8f ), new( 267.5f, -2521.6f ), new( 259.0f, -2523.4f ), new( 254.2f, -2526.2f ), new( 252.2f, -2529.0f ), new( 252.0f, -2531.6f ) }, .2f );
Way( "Lookout path", .65f, new Vector2[] { new( 260.5f, -2523.2f ), new( 262.0f, -2529.5f ), new( 263.6f, -2538.6f ), new( 268.0f, -2546.8f ), new( 260.4f, -2553.4f ), new( 262.6f, -2559.4f ), new( 271.8f, -2566.1f ), new( 279.7f, -2573.5f ), new( 287.0f, -2580.0f ) }, 0, true );
Way( "Station path", .6f, new Vector2[] { new( 449.2f, -2532.6f ), new( 458.0f, -2534.5f ), new( 467.0f, -2537.5f ), new( 474.0f, -2541.0f ), new( 480.4f, -2543.0f ) }, 0, true );

// ---- landing stage on the north side, open to the beach; 5 m of water at its head
{
	Area( "Merrow landing" ); const float Z = 9.05f; for ( int i = 0; i < 8; i++ ) K( "jetty_long", new Vector3( 484, -2407 + i * 4, Z ), i % 2 * 180 ); foreach ( int s in new[] { -1, 1 } ) K( "jetty_long", new Vector3( 484 + s * 3.2f, -2378.2f, Z ), 90 );
	foreach ( var (x, y) in new[] { (482.95f, -2388.6f), (485.05f, -2385.6f), (479.4f, -2377.2f), (488.6f, -2377.2f) } ) K( "post_mooring", new Vector3( x, y, Z ), 0 );
	K( "crate_box:grey", new Vector3( 480.0f, -2378.9f, Z ), 12 ); K( "barrel_oak:grey", new Vector3( 488.2f, -2378.9f, Z ), 40 ); K( "rope_coil:white", new Vector3( 483.2f, -2380.2f, Z ), 30 ); K( "light_pier", new Vector3( 485.0f, -2377.35f, Z ), 0 ); Lamp( new Vector3( 485.0f, -2377.35f, Z + .95f ), 7, new Color( 1f, .82f, .55f ), here );
	OnLand( "sign_merrow", 487.6f, -2413.5f, 180 ); OnLand( "bench_driftwood", 480.0f, -2412.6f, 200, .03f, true ); foreach ( var (x, y, r) in new[] { (470f, -2408f, 20f), (494f, -2410f, 130f) } ) OnLand( "driftwood_log", x, y, r, .08f, true ); Clear( 482, -2414, 11 );
}

// ---- lighthouse
{
	var g = Area( "Merrow Lighthouse" ); const float YAW = 180; var o = new Vector3( 252, -2536, 0 ); o.z = Highest( o, 0, 7, 7 ) + .06f; K( "lighthouse_tower", o, YAW ); for ( int i = 0; i < 5; i++ ) K( "lighthouse_stair", o + Vector3.Up * (3.6f * i), YAW ); var top = o + Vector3.Up * 18; K( "lighthouse_head", top, YAW ); var lens = K( "lighthouse_lens", top, YAW ); var beam = K( "lighthouse_beam", top + Vector3.Up * 2, 20, false );
	var br = beam.Components.Get<ModelRenderer>(); br.RenderType = ModelRenderer.ShadowRenderType.Off; br.Tint = new Color( 1f, .93f, .76f ); beam.Enabled = false; var glow = K( "lighthouse_glow", top + Vector3.Up * 2, 90, false ); glow.Components.Get<ModelRenderer>().RenderType = ModelRenderer.ShadowRenderType.Off; glow.Enabled = false; Steel( "Lighthouse door", o, YAW, -.535f, -2.40f, "", -95 );
	foreach ( var (a, z, r) in new[] { (40f, 4.2f, 4.3f), (150f, 9.2f, 5f), (260f, 13.4f, 4.4f) } ) { var d = Rotation.FromYaw( YAW + a ).Forward; K( "light_wall_ship:grey", o + d * 2.32f + Vector3.Up * z, YAW + a - 90, false ); Lamp( o + d * 1.6f + Vector3.Up * z, r, new Color( 1f, .84f, .60f ), here ); }
	if ( TypeLibrary.GetType( "IronvaleLighthouse" ) is { } type ) { var c = g.Components.Create( type ); c.GetType().GetProperty( "Beam" ).SetValue( c, beam ); if ( c.GetType().GetProperty( "Glow" ) is { } gp ) gp.SetValue( c, glow ); else notes.Add( "old ironvale_lighthouse.csx still loaded: run again" ); c.GetType().GetProperty( "Lens" ).SetValue( c, lens.Components.Get<ModelRenderer>() ); } else notes.Add( "ironvale_lighthouse.csx not compiled yet: run again" );
	OnLand( "sign_merrow_light", 256.6f, -2528.6f, 200 ); OnLand( "bench_stone_block", 247.2f, -2531.6f, 160, .03f, true ); for ( float x = -30; x <= 30; x += 6 ) for ( float y = -24; y <= 72; y += 6 ) if ( new Vector2( x, y ).Length < 30 || y > 0 && MathF.Abs( x ) < 26 ) Clear( 252 + x, -2536 + y, 4.6f );   /* open to the beach, so that the tower shows from there */ notes.Add( $"lighthouse floor z {o.z:0.00}, top floor {top.z:0.00}" );
}
// ---- keeper's cottage: a bed, a table, a stove; the rest is free
{
	Area( "Keeper's cottage" ); const float YAW = 270; var o = new Vector3( 276, -2550, 0 ); o.z = Highest( o, YAW, 8.2f, 5.6f ) + .05f; K( "cottage_keeper", o, YAW ); Steps( o, YAW, -1.2f, -3.55f, -.05f );
	void Wood( string n, float x, float y, float dirYaw, float turn ) => Door( n, o, YAW, turn, () => { var d = Put( "wooden_door_01a", At( o, YAW, x, y, .015f ), YAW + dirYaw, here, 1, null, true, new Color( .42f, .52f, .44f ) ); d.WorldScale = new Vector3( .86f, .86f, .90f ); return d; } );   // the leaf reaches to its -y
	Wood( "Cottage door", -1.73f, -2.44f, 90, 92 ); Wood( "Bedroom door", 1.1f, 1.98f, 0, 92 );
	K( "stove_box", At( o, YAW, -3.25f, .6f ), YAW + 90 ); for ( int i = 0; i < 2; i++ ) K( "stove_pipe", At( o, YAW, -3.29f, .6f, 1 + i ), YAW ); K( "table_cabin", At( o, YAW, -.85f, 1.75f ), YAW ); K( "chair_ladderback", At( o, YAW, -1.9f, 1.8f ), YAW + 80 ); K( "chair_log", At( o, YAW, -3.0f, -1.6f ), YAW + 140 ); K( "bed_log_single:navy", At( o, YAW, 3.1f, 1.25f ), YAW ); K( "chest_plank", At( o, YAW, 1.75f, -2.0f ), YAW + 180 ); { var w = At( o, YAW, 2.4f, -3.1f ); OnLand( "logpile_short", w.x, w.y, YAW, .05f ); }
	foreach ( var (x, r) in new[] { (-1.3f, 3.5f), (2.5f, 3.2f) } ) { K( "light_dome_l:navy", At( o, YAW, x, 0, 4.16f ), YAW, false ); Lamp( At( o, YAW, x, 0, 2.4f ), r, new Color( 1f, .84f, .60f ), here ); }
	Clear( 276, -2550, 9 );
}
// ---- lookout on the summit
{
	Area( "Merrow lookout" ); OnLand( "bench_plank_rustic", 288.4f, -2582.6f, 180, .03f, true ); OnLand( "telescope_tripod:brass", 289.4f, -2579.4f, 180 ); OnLand( "cairn_tall", 291.4f, -2583.6f, 40, .06f ); Clear( 288, -2580, 9 ); Clear( 286, -2571, 6 ); Clear( 280, -2566, 5 );
}
// ---- signal station with the hidden room: the rack of receivers slides east along the partition
{
	Area( "Signal station" ); const float YAW = 270; var o = new Vector3( 485, -2546, 0 ); o.z = Highest( o, YAW, 10.6f, 5.6f ) + .06f; K( "bunker_station", o, YAW ); Steps( o, YAW, -3.05f, -3.7f, -.02f ); Steel( "Station door", o, YAW, -3.585f, -2.55f, ":grey", 95 );
	Vector3 L( float x, float y, float z = .015f ) => At( o, YAW, x, y, z ); var way = new Vector3( -1.34f, 0, 0 );   /* in the axes of the rack itself */ Door( "Receiver rack", o, YAW, 0, () => K( "rack_receivers", L( 1.59f, -.60f ), YAW + 270 ), way );
	K( "panel_desk:olive", L( -.4f, -1.85f ), YAW + 180 ); K( "chair_office_task:green", L( -.3f, -1.15f ), YAW + 200 ); K( "bed_camp", L( -4.35f, 1.2f ), YAW ); K( "panel_locker:olive", L( -1.6f, 2.02f ), YAW ); K( "crate_broken", L( -3.0f, 1.6f ), YAW + 25 );
	K( "table_cabin:grey", L( 3.6f, 1.9f ), YAW ); K( "radio_set", L( 3.45f, 1.95f, .775f ), YAW ); K( "stool_stump", L( 3.4f, 1.0f ), YAW + 10 ); K( "chest_iron", L( 4.45f, -1.9f ), YAW + 270 ); K( "sign_station_log", L( 4.895f, .2f, 1.55f ), YAW + 270 ); K( "jerry_can", L( 2.2f, 2.1f ), YAW + 80 );
	K( "light_mine_cage", L( -1.6f, .2f, 2.598f ), YAW, false ); Lamp( L( -1.6f, .2f, 2.1f ), 3.5f, new Color( 1f, .86f, .66f ), here ); K( "light_mine_cage:red", L( 3.5f, 0, 2.598f ), YAW, false ); Lamp( L( 3.5f, 0, 1.9f ), 1.8f, new Color( 1f, .45f, .28f ), here );
	K( "sign_station", L( -4.35f, -2.705f, 1.6f ), YAW ); var m = L( 8.4f, 3.2f ); OnLand( "mast_station", m.x, m.y, 15, .1f ); var gen = L( 6.9f, -1.2f ); OnLand( "generator_diesel", gen.x, gen.y, YAW + 90, .04f, true ); Clear( 485, -2546, 11 ); Clear( m.x, m.y, 6 ); notes.Add( $"station floor z {o.z:0.00}, rack {L( 1.59f, -.6f )}, hidden room {L( 3.35f, 0 )}" );
}
for ( float x = 610; x <= 680; x += 6 ) for ( float y = -2685; y <= -2615; y += 6 ) if ( new Vector2( x - 645, y + 2650 ).Length < 37 ) Clear( x, y, 4.6f );

// ---- wreck isle
{
	Area( "Wreck" ); const float YAW = 60; var o = new Vector3( 1078, -2424, 0 ); o.z = Highest( o, YAW, 15, 3.4f ) - .09f; K( "wreck_hull", o, YAW ); K( "wreck_frame", o, YAW ); Vector3 L( float x, float y, float z = .15f ) => At( o, YAW, x, y, z );
	K( "crate_broken", L( 4.3f, .7f ), YAW + 20 ); K( "barrel_broken", L( -5.8f, 1.0f ), YAW + 70 ); K( "crate_slat:grey", L( -4.4f, -1.3f ), YAW + 12 ); K( "rope_coil_old", L( 4.6f, -.7f ), YAW ); K( "lantern_teak:silver", L( -3.2f, 1.2f ), YAW + 15 ); Lamp( L( -3.2f, .9f, .8f ), 3.2f, new Color( 1f, .74f, .42f ), here );
	foreach ( var (id, x, y, r) in new[] { ("barrel_oak:grey", 1089.5f, -2431f, 0f), ("driftwood_fork", 1088f, -2417f, 70f), ("driftwood_log:pale", 1070f, -2441f, 20f), ("crate_broken:grey", 1086.5f, -2436f, 50f), ("driftwood_root", 1090.5f, -2424f, 200f) } ) OnLand( id, x, y, r, .06f, true ); for ( float x = 1066; x <= 1092; x += 5 ) for ( float y = -2438; y <= -2410; y += 5 ) Clear( x, y, 4.5f ); notes.Add( $"wreck floor z {o.z + .15f:0.00}" );
}
// ---- the smugglers' rock on the west side; its mouth looks to the hill, away from the water
{
	Area( "Smugglers' rock" ); const float YAW = 90; var o = new Vector3( 955, -2420, 0 ); o.z = Highest( o, 0, 5, 5 ) - .35f; K( "rock_den", o, YAW ); // boulders lean on it all round and over the top; two hide the edges of the mouth, one lies across above it. h = height of the block's foot over the ground
	foreach ( var (id, x, y, r, s, h, tip) in new[] { ("boulder_big", 960.9f, -2422.9f, 30f, 1.15f, -.5f, 12f), ("boulder_sharp", 960.9f, -2417.3f, 250f, 1.55f, -.6f, -10f), ("boulder_flat", 958.7f, -2420.2f, 80f, 1.4f, 2.85f, -5f), ("boulder_big", 956.2f, -2427.0f, 100f, 1.45f, -.7f, -14f), ("boulder_flat", 949.6f, -2425.2f, 210f, 1.7f, -.4f, 16f), ("boulder_big", 948.4f, -2418.2f, 300f, 1.6f, -.8f, -12f), ("boulder_sharp", 953.0f, -2413.4f, 60f, 1.8f, -.8f, 14f), ("boulder_big", 953.4f, -2419.6f, 160f, 1.35f, 2.9f, 10f), ("boulder_sharp:dark", 962.8f, -2412.6f, 110f, .9f, -.5f, 0f), ("boulder_flat:dark", 945.6f, -2429.0f, 200f, .8f, -.4f, 0f) } )
		K( id, new Vector3( x, y, G( x, y ) + h ), r, true, s, Rotation.FromYaw( r ) * Rotation.FromPitch( tip ) );
	foreach ( var (id, x, y, r) in new[] { ("crate_box:dark", 953.2f, -2418.2f, 8f), ("crate_open", 953.4f, -2421.6f, 95f), ("barrel_oak:dark", 954.6f, -2417.7f, 0f), ("chest_plank:dark", 952.8f, -2420.0f, 90f), ("post_lantern_rough", 956.9f, -2417.6f, 0f) } ) OnLand( id, x, y, r, .03f, id != "post_lantern_rough" ); float z = G( 956.9f, -2417.6f ); Lamp( new Vector3( 956.4f, -2418.6f, z + 1.6f ), 4.2f, new Color( 1f, .72f, .40f ), here );
	{ float y = G( 954.2f, -2422.4f ); K( "sign_den", new Vector3( 954.6f, -2422.35f, y + 1.35f ), 180 ); } Clear( 955, -2420, 11 ); Clear( 964, -2420, 5 ); notes.Add( $"den ground {G( 955, -2420 ):0.00}, model z {o.z:0.00}" );
}
// ---- castaway's isle
{
	Area( "Castaway camp" ); OnLand( "shelter_sail", -394, -2425.6f, 180, .06f ); float s = G( -394.6f, -2425.6f ); OnLand( "bedroll:sand", -393.2f, -2425.9f, 5, .02f, true ); OnLand( "crate_slat:grey", -395.3f, -2425.9f, 20, .02f, true ); OnLand( "fire_ring", -393.4f, -2419.6f, 30, .05f, true ); OnLand( "embers_fire", -393.4f, -2419.6f, 10, 0, true, 1, false ); OnLand( "cook_tripod:grey", -393.4f, -2419.6f, 60, .02f ); OnLand( "driftwood_seat", -396.4f, -2419.4f, 250, .04f, true ); OnLand( "stool_stump:grey", -390.9f, -2418.4f, 0, .03f, true );
	Lamp( new Vector3( -393.4f, -2419.6f, G( -393.4f, -2419.6f ) + .7f ), 7, new Color( 1f, .56f, .24f ), here ); OnLand( "logpile_heap:grey", -389.6f, -2422.6f, 40, .04f, true ); OnLand( "fish_trap", -387.6f, -2410.4f, 100, .02f, true ); OnLand( "bucket_wood:grey", -391.4f, -2424.6f, 0, .01f, true );
	foreach ( var (id, x, y, r) in new[] { ("driftwood_log", -400f, -2408.6f, 8f), ("driftwood_fork:pale", -376f, -2411f, 160f), ("driftwood_root", -407f, -2411f, 40f) } ) OnLand( id, x, y, r, .07f, true );
	const float Z = 8.85f; float y0 = -2402; while ( G( -386, y0 ) < Z - .08f && y0 > -2416 ) y0 -= .25f; for ( int i = 0; i < 8; i++ ) K( "jetty_rough", new Vector3( -386, y0 + 1.25f + i * 2.5f, Z ), i % 2 * 180 ); K( "rope_hank:grey", new Vector3( -386.64f, y0 + 17.5f, Z + .42f ), 90, false ); notes.Add( $"small stage from y {y0:0.0} to {y0 + 20:0.0}, ground at its head {G( -386, y0 + 20 ):0.0}" );
	for ( float x = -402; x <= -380; x += 5 ) for ( float y = -2430; y <= -2406; y += 5 ) Clear( x, y, 4.5f );
}
var clutter = scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); int before = clutter.Storage.TotalCount; foreach ( var q in plantsOut ) { cancellationToken.ThrowIfCancellationRequested(); clutter.Erase( new Vector3( q.x, q.y, G( q.x, q.y ) ) * U, q.r * U ); } clutter.Flush();
Editor.SceneEditorSession.Active.HasUnsavedChanges = true;
return new { notes, faceTotal, plantsRemoved = before - clutter.Storage.TotalCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
