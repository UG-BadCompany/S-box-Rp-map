// Mud park (valley north of Kessler Quarry, 780..1240, -178..278) and snowy Harlan Peak (17,306): puts the result of mud_snow_plan.py into the open master. Safe to run twice.
//   python sb.py cs mud_snow_base.cs ; python blender_run.py mud_snow_plan.py ; python sb.py cs lib.cs mud_snow.cs
// After world.cs, cliffs.cs and nature.cs (every run of world.cs or nature.cs undoes a part of it: run the three lines again).
// Undo: "off" in .build/mudsnow_mode.txt and run this script: ground, heights and roads.json come back as world.cs left them, root "Offroad" goes. Removed plants return with nature.cs.
// Terrain: writes terrain/ironvale.terrain (mud = material 11, snow = 12, at the end of the list) and .build/height.f32. Objects: own root "Offroad".
var B = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var log = new List<string>(); const float LOW = -24, H = 340; const int N = 2048;
bool off = System.IO.File.Exists( B + "mudsnow_mode.txt" ) && System.IO.File.ReadAllText( B + "mudsnow_mode.txt" ).Trim() == "off";
string src = off ? "mudsnow_base_" : "mudsnow_";
const string ICE = "materials/ironvale_offroad/pond_ice.vmat", CAP = "materials/ironvale_offroad/snow_cap.vmat", CONC = "materials/sbox/wall/concrete_rough_a.vmat", WD = "wood_trim_weathered_blend_01", PLANK = "materials/sbox/floor/wooden_flooring_c_dirty.vmat", ROCK = "cliff_rock_c", GLASS = "materials/sbox/glass/glass_a.vmat", LIGHT = "materials/sbox/fx/light_100.vmat";
TerrainMaterial Tm( string id ) { var m = ResourceLibrary.Get<TerrainMaterial>( $"materials/ironvale_terrain/{id}.tmat" ); if ( m?.BCRTexture is null ) throw new Exception( id + " is not compiled: compile_mud_snow.cs" ); return m; }
var hb = System.IO.File.ReadAllBytes( B + src + "height.u16" ); var cb = System.IO.File.ReadAllBytes( B + src + "control.u32" ); var newHeights = System.IO.File.ReadAllBytes( B + src + "height.f32" );
if ( hb.Length != N * N * 2 || cb.Length != N * N * 4 || newHeights.Length != N * N * 4 ) throw new Exception( "plan files have the wrong size" );
await Mats( "materials/ironvale_offroad/mud_ruts.vmat", "materials/ironvale_offroad/mud_pool.vmat", ICE, CAP, CONC, WD, PLANK, ROCK, GLASS, LIGHT ); await Models( "wooden_door_01b oak_tree_3 weed_tree_large weed_tree_small pine_shrub_tall_b budleja pine_bush_regular_a beech_bush_regular_small large_weed_clump tallgrass_a tallgrass_c grass_clump_a grass_clump_b" );

// ---- the ground, into the same terrain object and asset
var terrain = scene.GetAllComponents<Terrain>().First( t => t.GameObject.Name == "Ironvale Terrain" ); var old = terrain.Storage; var mats = old.Materials.Take( 11 ).ToList(); if ( mats.Count != 11 || mats[9].ResourceName != "ironvale_sand" ) throw new Exception( "unexpected material list" );
mats.Add( Tm( "ironvale_mud_wide" ) ); mats.Add( Tm( "ironvale_snow_wide" ) );
var st = new TerrainStorage(); st.SetResolution( N ); st.TerrainSize = old.TerrainSize; st.TerrainHeight = old.TerrainHeight; var hm = new ushort[N * N]; var cm = new uint[N * N]; Buffer.BlockCopy( hb, 0, hm, 0, hb.Length ); Buffer.BlockCopy( cb, 0, cm, 0, cb.Length ); st.HeightMap = hm; st.ControlMap = cm; st.Materials = mats;
var asset = Editor.AssetSystem.FindByPath( "terrain/ironvale.terrain" ); if ( asset is null || !asset.SaveToDisk( st ) ) throw new Exception( "terrain asset was not written" );
st = ResourceLibrary.Get<TerrainStorage>( "terrain/ironvale.terrain" ); int probe = 1262 * N + 1035; if ( st?.HeightMap is null || st.HeightMap[probe] != hm[probe] || st.Materials.Count != 13 ) throw new Exception( "terrain asset does not match" );
terrain.Enabled = false; terrain.Storage = st; terrain.Enabled = true; terrain.Create(); terrain.SyncGPUTexture(); terrain.UpdateMaterialsBuffer(); log.Add( $"terrain {clock.Elapsed.TotalSeconds:0.0}s" );

// The scene shows the first ground if it has no "Offroad" yet (it was not saved after the last run), whatever height.f32 says.
bool fresh = !scene.Children.Any( g => g.Name == "Offroad" ); if ( fresh ) heights = System.IO.File.ReadAllBytes( B + "mudsnow_base_height.f32" );
// ---- plants and rocks of nature.cs move with the ground; those on tracks and under snow go
// Everything that nature.cs had put on ground touched now or by the last run is taken off here and painted again from its own list, so a place that goes back gets exactly its old plants.
var clear = System.IO.File.ReadAllBytes( B + "mudsnow_clear.u8" ); var now = off ? new byte[N * N] : System.IO.File.ReadAllBytes( B + "mudsnow_touched.u8" ); var lastFile = B + "mudsnow_touched_last.u8"; var last = !fresh && System.IO.File.Exists( lastFile ) ? System.IO.File.ReadAllBytes( lastFile ) : new byte[N * N];
int CellOf( float x, float y ) => Math.Clamp( (int)((y + 1280) / 1.25f), 0, N - 1 ) * N + Math.Clamp( (int)((x + 1280) / 1.25f), 0, N - 1 ); bool Mine( float x, float y ) { int o = CellOf( x, y ); return now[o] != 0 || last[o] != 0; }
var sys = scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); int moved = 0, gone = 0, balls = 0, blocked = 0; var mine = B + "mudsnow_painted.txt"; var list0 = System.IO.File.ReadAllLines( B + "mudsnow_nature.txt" );
var before = !fresh && System.IO.File.Exists( mine ) ? System.IO.File.ReadAllLines( mine ).ToHashSet() : new HashSet<string>(); string Key( float x, float y ) => $"{MathF.Round( x, 1 ):0.0} {MathF.Round( y, 1 ):0.0}";
float Rnd( float x, float y ) { unchecked { uint q = (uint)((int)(x * 10) * 374761393 + (int)(y * 10) * 668265263); q = (q ^ (q >> 13)) * 1274126177; return ((q ^ (q >> 16)) & 0xffff) / 65535f; } }
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }   // as in nature.cs
int wasAll = sys.Storage.TotalCount; foreach ( var (path, list) in sys.Storage.GetAllInstances() ) gone += list.RemoveAll( q => { float x = q.Position.x / U, y = q.Position.y / U; return MathF.Abs( x ) < 1279.9f && MathF.Abs( y ) < 1279.9f && (Mine( x, y ) || before.Contains( Key( x, y ) )); } );
var ballsRoot = scene.Children.First( g => g.Name == "Nature" ).Children.First( g => g.Name == "Boulder collision" ); foreach ( var c in ballsRoot.Components.GetAll<SphereCollider>( FindMode.EverythingInSelf ).ToArray() ) if ( Mine( c.Center.x / U, c.Center.y / U ) ) c.Destroy();
heights = newHeights; System.IO.File.WriteAllBytes( B + "height.f32", newHeights ); System.IO.File.Copy( B + src + "roads.json", B + "roads.json", true ); System.IO.File.WriteAllBytes( lastFile, now );
async Task Replant()
{
	var inv = System.Globalization.CultureInfo.InvariantCulture; var need = new List<string[]>(); foreach ( var row in list0 ) { var p = row.Split( '|' ); if ( Mine( float.Parse( p[2], inv ), float.Parse( p[3], inv ) ) ) need.Add( p ); }
	await Models( string.Join( ' ', need.Select( p => p[1] ).Distinct() ) ); var en = need.Select( p => p[1] ).Distinct().ToDictionary( id => id, id => new Sandbox.Clutter.ClutterEntry { Model = modelCache[id], EnablePhysics = (modelCache[id].Physics?.Parts.Count ?? 0) > 0 } );
	foreach ( var p in need )
	{
		float V( int i ) => float.Parse( p[i], inv ); float x = V( 2 ), y = V( 3 ), scale = V( 4 ), z = Ground( x, y ); bool tree = p[8] == "T", stone = p[8] == "R", hand = p[9] == "1"; byte c = off ? (byte)0 : clear[CellOf( x, y )];
		if ( c == 1 || c == 2 && !(stone && Rnd( x, y ) < .55f) || c == 3 && !stone && Rnd( x, y ) < (tree ? .55f : .4f) ) continue;
		var at = new Vector3( x, y, z ) * U; var tr = scene.Trace.Ray( at + Vector3.Up * 60 * U, at - Vector3.Up * 2 * U ).Radius( (hand ? .3f : tree ? 1.6f : .5f) * U ).WithoutTags( "trigger" ).Run(); if ( tr.Hit && tr.GameObject != terrain.GameObject ) { blocked++; continue; }
		float e = 1.5f; var n = new Vector3( Ground( x - e, y ) - Ground( x + e, y ), Ground( x, y - e ) - Ground( x, y + e ), 2 * e ).Normal; var up = Vector3.Lerp( Vector3.Up, n, V( 7 ) ).Normal; if ( tree ) up = (Vector3.Up + new Vector3( Hash( (int)(x * 7), 1 ) - .5f, Hash( (int)(y * 7), 2 ) - .5f, 0 ) * .2f).Normal;
		var rot = Rotation.FromToRotation( Vector3.Up, up ) * Rotation.FromYaw( V( 5 ) ); if ( p[1] is "rock_scatter_01" or "rock_scatter_02" or "rock_scatter_03" ) rot *= Rotation.From( (Hash( (int)(x * 9), 3 ) - .5f) * 50, 0, (Hash( (int)(y * 9), 4 ) - .5f) * 50 );
		sys.Paint( en[p[1]], at - Vector3.Up * (V( 6 ) * scale + .02f) * U, rot, scale ); moved++;
		if ( p[1].StartsWith( "rock_scatter_0" ) && scale > 4.5f ) { var s = ballsRoot.Components.Create<SphereCollider>(); s.Static = true; s.Center = at; s.Radius = modelCache[p[1]].Bounds.Size.Length * .27f * scale; balls++; }
	}
}
var root = Root( "Offroad" ); root.Tags.Remove( "world" ); GameObject Part( string n ) { var g = new GameObject( true, n ) { Parent = root }; g.Tags.Add( "world" ); return g; } if ( off ) { await Replant(); sys.Flush(); System.IO.File.Delete( mine ); root.DestroyImmediate(); return new { undone = true, repainted = moved, gone, blocked, wasAll, total = sys.Storage.TotalCount, balls }; }

using var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( B + "mudsnow_places.json" ) ); var J = doc.RootElement; float F( System.Text.Json.JsonElement e, int i ) => e[i].GetSingle(); Vector3 P3( string k ) => new( F( J.GetProperty( k ), 0 ), F( J.GetProperty( k ), 1 ), F( J.GetProperty( k ), 2 ) );
var painted = new List<string>(); var entries = new Dictionary<string, Sandbox.Clutter.ClutterEntry>();
foreach ( var e in J.GetProperty( "plants" ).EnumerateArray() ) { var id = e[0].GetString(); if ( !entries.TryGetValue( id, out var en ) ) entries[id] = en = new Sandbox.Clutter.ClutterEntry { Model = modelCache[id], EnablePhysics = (modelCache[id].Physics?.Parts.Count ?? 0) > 0 }; sys.Paint( en, new Vector3( F( e, 1 ), F( e, 2 ), F( e, 3 ) ) * U, Rotation.FromYaw( F( e, 4 ) ), F( e, 5 ) ); painted.Add( Key( F( e, 1 ), F( e, 2 ) ) ); }
await Replant(); sys.Flush(); System.IO.File.WriteAllLines( mine, painted ); log.Add( $"plants {clock.Elapsed.TotalSeconds:0.0}s" );

// ---- rutted mud: strips along the driving line, their edges dip under the painted mud
var ground = Part( "Mud" ); const string RUTS = "materials/ironvale_offroad/mud_ruts.vmat", WATER = "materials/ironvale_offroad/mud_pool.vmat"; Vector2 Uv( Vector3 p ) => new Vector2( p.x, -p.y ) / 8.941f; var tw = ResourceLibrary.Get<Surface>( "surfaces/ironvale/tw_mud.surface" ); int strips = 0;
foreach ( var strip in J.GetProperty( "strips" ).EnumerateArray() ) { var rows = strip.EnumerateArray().Select( r => r.EnumerateArray().Select( p => new Vector3( F( p, 0 ), F( p, 1 ), F( p, 2 ) ) ).ToArray() ).ToArray(); repeat[WATER] = 5.2f; for ( int a = 0; a + 1 < rows.Length; a += 66 )
{
	for ( int r = a; r < Math.Min( rows.Length - 1, a + 66 ); r++ ) for ( int c = 0; c + 1 < rows[r].Length; c++ ) { var q = new[] { rows[r][c + 1], rows[r][c], rows[r + 1][c], rows[r + 1][c + 1] }; if ( Vector3.Cross( q[1] - q[0], q[2] - q[0] ).z < 0 ) Array.Reverse( q ); Face( RUTS, q, q.Select( Uv ).ToArray() ); }
	var mc = Flush( $"Ruts {++strips}", ground, true, 70 ); mc.Surface = tw;
} }
int pool = 0; foreach ( var w in J.GetProperty( "puddles" ).EnumerateArray() )
{
	float z = w.GetProperty( "z" ).GetSingle(), e = w.GetProperty( "e" ).GetSingle() / 2; foreach ( var c in w.GetProperty( "cells" ).EnumerateArray() ) Face( WATER, new Vector3[] { new( F( c, 0 ) - e, F( c, 1 ) - e, z ), new( F( c, 0 ) + e, F( c, 1 ) - e, z ), new( F( c, 0 ) + e, F( c, 1 ) + e, z ), new( F( c, 0 ) - e, F( c, 1 ) + e, z ) } );
	Flush( $"Puddle {++pool}", ground, false, 30, null, false );
}
// ---- things, all kit models
var park = Part( "Mud Park" ); var peak = Part( "Harlan Peak" ); int things = 0;
foreach ( var e in J.GetProperty( "things" ).EnumerateArray() )
{
	var rot = Rotation.FromYaw( F( e, 4 ) ) * Rotation.From( F( e, 6 ), 0, F( e, 7 ) ); var id = e[0].GetString(); float s = F( e, 5 ), z = F( e, 3 );
	var g = KitPut( id, new Vector3( F( e, 1 ), F( e, 2 ), z ), F( e, 4 ), F( e, 1 ) < 600 ? peak : park, e[8].GetString(), s, rot );
	if ( e.GetArrayLength() > 9 ) { float top = g.Components.Get<ModelRenderer>().Bounds.Maxs.z / U; g.WorldPosition += Vector3.Up * (z + .20f - top) * U; }   // stones in the crawl stand 20 cm out of the mud
	things++;
}
// ---- lettering: live texts, turned into cut letters by signs_all.py like every other sign of the map
void Text( string t, Vector3 foot, float yaw, float up, float front, float size, Color c, GameObject to )   // yaw of the board model, which looks along -y
{
	float a = (yaw - 90) * MathF.PI / 180; var g = new GameObject( true, "Sign " + t ) { Parent = to }; g.WorldPosition = (foot + new Vector3( MathF.Cos( a ), MathF.Sin( a ), 0 ) * front + Vector3.Up * up) * U; g.WorldRotation = Rotation.FromYaw( yaw + 90 );
	var r = g.Components.Create<TextRenderer>(); r.TextScope = new TextRendering.Scope( t, c, 96, "Roboto Slab", 700 ); r.Scale = size; r.HorizontalAlignment = TextRenderer.HAlignment.Center; r.VerticalAlignment = TextRenderer.VAlignment.Center;
}
var cream = new Color( .95f, .9f, .75f ); var gold = new Color( .95f, .78f, .42f );
foreach ( var e in J.GetProperty( "texts" ).EnumerateArray() ) Text( e[0].GetString(), new Vector3( F( e, 1 ), F( e, 2 ), F( e, 3 ) ), F( e, 4 ), F( e, 5 ), F( e, 6 ), F( e, 7 ), e[8].GetBoolean() ? gold : cream, F( e, 1 ) < 600 ? peak : park );
{ var p = P3( "board" ); Text( "HARLAN PEAK", p, 0, 1.71f, .056f, .088f, cream, peak ); Text( $"{MathF.Round( J.GetProperty( "top" ).GetSingle() ):0} m ABOVE THE SEA", p, 0, 1.43f, .056f, .058f, cream, peak ); Text( "DOWNTOWN  -  FOUNDRY  -  COAST", p, 0, 1.15f, .056f, .041f, gold, peak ); }
// ---- the six additions of 31 Dec 2026
{	// rinse spot at the exit: pad, frame, drain and hose post are kit models, the pad is paving; the trigger is what the car add-on looks for
	var p = P3( "pad" ); repeat[CONC] = 3.2f; Box( CONC, p + new Vector3( -3.7f, -2.6f, -.45f ), p + new Vector3( 3.7f, 2.6f, .05f ) ); Flush( "Rinse pad", park, true, 0, new Color( .66f, .64f, .61f ) ).Surface = ResourceLibrary.Get<Surface>( "surfaces/ironvale/tw_concrete.surface" );
	var z = new GameObject( false, "Rinse area" ) { Parent = root }; z.WorldPosition = (p + Vector3.Up * 1.55f) * U; z.WorldRotation = Rotation.FromYaw( 90 ); z.Tags.Add( "tw_carwash" ); var c = z.Components.Create<BoxCollider>(); c.IsTrigger = true; c.Static = true; c.Scale = new Vector3( 4.2f, 7f, 3 ) * U; z.Enabled = true;
}
{	// floodlights: four kit masts, one real light each, no shadows
	var g = Part( "Floodlights" ); foreach ( var e in J.GetProperty( "masts" ).EnumerateArray() )
	{
		var foot = new Vector3( F( e, 0 ), F( e, 1 ), F( e, 2 ) - .08f ); var r = Rotation.FromYaw( F( e, 3 ) + 90 ); Vector3 L( float x, float y, float z ) => foot + r * new Vector3( x, y, z );
		foreach ( float o in new[] { -.5f, .5f } ) Face( LIGHT, new[] { L( o - .14f, -.15f, 7.236f ), L( o - .14f, .08f, 7.236f ), L( o + .14f, .08f, 7.236f ), L( o + .14f, -.15f, 7.236f ) } );
		Flush( "lit", g, false, 0, null, false ); var lg = new GameObject( true, "Lamp" ) { Parent = g }; lg.WorldPosition = L( 0, -.45f, 7.0f ) * U; lg.WorldRotation = Rotation.From( 27, F( e, 3 ), 0 ); var sl = lg.Components.Create<SpotLight>(); sl.Radius = 60 * U; sl.ConeInner = 34; sl.ConeOuter = 62; sl.LightColor = new Color( 1f, .93f, .80f ) * 60f; sl.Shadows = false;
	}
}
{	// frozen pond: a level sheet; the drifted snow of the terrain lies over its rim
	var p = P3( "ice" ); repeat[ICE] = 9; const int M = 30; Vector3 E( int k, float s ) { float a = k * MathF.PI * 2 / M; return p + new Vector3( MathF.Cos( a ) * 13.5f * s, MathF.Sin( a ) * 9.5f * s, 0 ); }
	for ( int k = 0; k < M; k++ ) { Face( ICE, new[] { p, E( k, .65f ), E( k + 1, .65f ) } ); Quad( ICE, E( k, .65f ), E( k, 1.36f ), E( k + 1, 1.36f ), E( k + 1, .65f ) ); }
	Flush( "Frozen pond", peak ).Surface = ResourceLibrary.Get<Surface>( "surfaces/ironvale/tw_ice.surface" );
}
{	// warming hut: 4.2 x 3.4 m inside a plank wall, door and window to the lookout, a second window to the west
	var hut = Part( "Warming Hut" ); var o = P3( "hut" ); const float HX = 2.1f, HY = 1.7f, W = .14f, FL = .30f, EAVE = 2.66f, TAN = .78f, OVER = .42f; Vector3 V( float x, float y, float z ) => o + new Vector3( x, y, z ); void B3( string m, float x0, float y0, float z0, float x1, float y1, float z1 ) => Box( m, V( x0, y0, z0 ), V( x1, y1, z1 ) );
	float Zr( float y ) => EAVE + (HY - MathF.Abs( y )) * TAN; repeat[PLANK] = 2.2f; repeat[WD] = 3.2512f;
	B3( ROCK, -HX - .08f, -HY - .08f, -.8f, HX + .08f, HY + .08f, FL - .04f ); B3( PLANK, -HX + W, -HY + W, FL - .05f, HX - W, HY - W, FL ); Flush( "Base", hut );
	// walls as strips between the openings
	const float D0 = .35f, D1 = 1.45f, DH = FL + 2.2f, S0 = FL + .92f, S1 = FL + 1.82f, A0 = -1.55f, A1 = -.15f, B0 = -.8f, B1 = .8f;
	foreach ( var (x0, x1, z0, z1) in new[] { (-HX, A0, 0f, EAVE), (A0, A1, 0f, S0), (A0, A1, S1, EAVE), (A1, D0, 0f, EAVE), (D0, D1, DH, EAVE), (D1, HX, 0f, EAVE) } ) B3( PLANK, x0, -HY, z0, x1, -HY + W, z1 );
	B3( PLANK, -HX, HY - W, 0, HX, HY, EAVE ); B3( PLANK, HX - W, -HY + W, 0, HX, HY - W, EAVE );
	foreach ( var (y0, y1, z0, z1) in new[] { (-HY + W, B0, 0f, EAVE), (B0, B1, 0f, S0), (B0, B1, S1, EAVE), (B1, HY - W, 0f, EAVE) } ) B3( PLANK, -HX, y0, z0, -HX + W, y1, z1 );
	foreach ( float x in new[] { -HX, HX - W } ) { Vector3 a = V( x, -HY, EAVE ), b = V( x, HY, EAVE ), c = V( x, 0, Zr( 0 ) ), w = new( W, 0, 0 ); Face( PLANK, new[] { a + w, b + w, c + w } ); Face( PLANK, new[] { b, a, c } ); }
	Flush( "Walls", hut );
	foreach ( float x in new[] { -HX - .03f, HX - .13f } ) foreach ( float y in new[] { -HY - .03f, HY - .13f } ) B3( WD, x, y, -.3f, x + .16f, y + .16f, EAVE + .02f );
	void Trim( bool south, float a, float b, float z0, float z1, bool sill ) { void K( float p, float q, float u, float v, float d ) { if ( south ) B3( WD, p, -HY - d, u, q, -HY + W + .02f, v ); else B3( WD, -HX - d, p, u, -HX + W + .02f, q, v ); } K( a - .09f, a + .02f, z0 - .02f, z1 + .09f, .03f ); K( b - .02f, b + .09f, z0 - .02f, z1 + .09f, .03f ); K( a + .02f, b - .02f, z1 - .02f, z1 + .09f, .03f ); if ( sill ) { K( a - .12f, b + .12f, z0 - .07f, z0 + .02f, .08f ); float m = (a + b) / 2; K( m - .02f, m + .02f, z0, z1, -.04f ); } }
	Trim( true, A0, A1, S0, S1, true ); Trim( false, B0, B1, S0, S1, true ); Trim( true, D0, D1, FL, DH, false ); B3( WD, D0 - .1f, -HY - .34f, -.2f, D1 + .1f, -HY - .03f, FL - .14f );
	foreach ( float x in new[] { -1.35f, 0, 1.35f } ) B3( WD, x - .05f, -HY + W, EAVE - .10f, x + .05f, HY - W, EAVE + .02f );
	B3( WD, -HX - OVER, -.06f, Zr( 0 ) - .16f, HX + OVER, .06f, Zr( 0 ) - .02f ); Flush( "Timber", hut );
	var ax = V( A0, -HY + .07f, S0 ); Quad( GLASS, ax, ax + new Vector3( A1 - A0, 0, 0 ), ax + new Vector3( A1 - A0, 0, S1 - S0 ), ax + new Vector3( 0, 0, S1 - S0 ) ); var bx = V( -HX + .07f, B1, S0 ); Quad( GLASS, bx, bx + new Vector3( 0, B0 - B1, 0 ), bx + new Vector3( 0, B0 - B1, S1 - S0 ), bx + new Vector3( 0, 0, S1 - S0 ) ); Flush( "Panes", hut, true, 0, null, false );
	foreach ( int s in new[] { -1, 1 } )
	{
		Vector3 R( float x, float d, float up ) => V( x, s * d, Zr( 0 ) - d * TAN + up ); float e = HY + OVER, x0 = -HX - OVER, x1 = HX + OVER; void Q( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { if ( s > 0 ) Quad( m, a, b, c, d ); else Quad( m, d, c, b, a ); }
		Q( PLANK, R( x0, 0, .07f ), R( x0, e, .07f ), R( x1, e, .07f ), R( x1, 0, .07f ) ); Q( PLANK, R( x1, 0, 0 ), R( x1, e, 0 ), R( x0, e, 0 ), R( x0, 0, 0 ) ); Q( WD, R( x0, e, 0 ), R( x1, e, 0 ), R( x1, e, .07f ), R( x0, e, .07f ) ); Q( WD, R( x0, 0, 0 ), R( x0, e, 0 ), R( x0, e, .07f ), R( x0, 0, .07f ) ); Q( WD, R( x1, e, 0 ), R( x1, 0, 0 ), R( x1, 0, .07f ), R( x1, e, .07f ) );
	}
	Flush( "Roof", hut );
	{	// one blanket of snow over both slopes: thick on the ridge, sagging over the eaves
		const int NX = 14, NY = 16; Vector3 S( int i, int j ) { float u = (float)i / NX, v = (float)j / NY * 2 - 1, x = (u * 2 - 1) * (HX + OVER + .05f), y = v * (HY + OVER + .07f), rim = MathF.Min( 1, MathF.Min( 1 - MathF.Abs( u * 2 - 1 ), 1 - MathF.Abs( v ) ) * 5 ); float th = .27f + .05f * MathF.Sin( x * 1.9f + y * 1.3f ) + .04f * MathF.Sin( y * 3.1f - x ); float round = MathF.Sqrt( y * y + .09f ) - .1f; return V( x, y, EAVE + (HY - round) * TAN + .02f + th * MathF.Sqrt( rim ) - (rim < .01f ? .05f : 0) ); }
		for ( int i = 0; i < NX; i++ ) for ( int j = 0; j < NY; j++ ) Quad( CAP, S( i, j ), S( i + 1, j ), S( i + 1, j + 1 ), S( i, j + 1 ) ); repeat[CAP] = 9.8f; Flush( "Roof snow", hut, false, 60 );
	}
	// door: stands open, the engine's door closes it (as in camp.cs)
	{ float g = 95 * MathF.PI / 180; var n = new Vector3( 0, -1, 0 ); var shut = new Vector3( -1, 0, 0 ); var dir = shut * MathF.Cos( g ) - n * MathF.Sin( g ); float open = MathF.Atan2( dir.x, -dir.y ) * 57.29578f, close = MathF.Atan2( shut.x, -shut.y ) * 57.29578f - open; while ( close > 180 ) close -= 360; while ( close < -180 ) close += 360; var d = Put( "wooden_door_01b", V( D1 - .03f, -HY + W - .03f, FL + .01f ), open, hut, (D1 - D0 - .06f) / 1.21f, null, true, new Color( .13f, .21f, .15f ) ); foreach ( var c in d.Components.GetAll<ModelCollider>() ) c.Static = false; var k = d.Components.Create<Sandbox.Mapping.Door>(); k.TargetAngle = close; k.OpenAwayFromPlayer = false; k.AutoClose = false; }
	B3( ROCK, .85f, .55f, FL - .01f, HX - W, HY - W, FL + .04f ); Flush( "Hearth", hut ); float sx = 1.42f, sy = 1.02f; KitPut( "stove_potbelly", V( sx, sy, FL + .04f ), 0, hut ); KitPut( "stove_pipe", V( sx, sy + .04f, FL + 1.05f ), 0, hut ); KitPut( "stove_pipe", V( sx, sy + .04f, FL + 2.04f ), 0, hut ); KitPut( "stove_pipe_cap", V( sx, sy + .04f, FL + 3.02f ), 0, hut );
	KitPut( "bench_plank_rustic", V( -.65f, HY - W - .19f, FL ), 0, hut ); KitPut( "logpile_short", V( HX + .27f, .15f, 0 ), 90, hut ); KitPut( "shovel_leaning", V( 1.86f, -HY - .27f, .02f ), 0, hut );
	HangAny( "light_dome", V( 0, 0, EAVE - .10f ), .55f, hut ); { var g = new GameObject( true, "Lamp" ) { Parent = hut }; g.WorldPosition = V( 0, 0, EAVE - .60f ) * U; g.WorldRotation = Rotation.From( 90, 0, 0 ); var s = g.Components.Create<SpotLight>(); s.Radius = 4.2f * U; s.ConeInner = 38; s.ConeOuter = 56; s.LightColor = new Color( 1f, .78f, .50f ) * 3f; s.Shadows = false; }   // looks down: a point lamp shone through the walls onto the snow
}
return new { log, strips, pool, things, repainted = moved, gone, blocked, wasAll, total = sys.Storage.TotalCount, balls, plants = painted.Count, faceTotal, bounds = new[] { "signboard_trail", "signpost_board", "driftwood_log", "boulder_flat", "post_fence" }.Select( id => $"{id} {modelCache[id].Bounds.Mins / U:0.00} {modelCache[id].Bounds.Maxs / U:0.00}" ), seconds = clock.Elapsed.TotalSeconds };
