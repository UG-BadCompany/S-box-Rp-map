// The edge of the world. python sb.py cs edge.cs   (without lib.cs; after world.cs and roads.cs, because roads.cs makes the sea again in its old size), then edge_trees.cs with lib.cs.
// 1. Root "World Edge" in the master: foothills behind the rims and the island opposite the beach as real, solid ground (second Terrain, 6.4 km, open in the middle), invisible walls all round.
// 2. scenes/ironvale_sky.scene: the 3D skybox at 1:16 with the high ranges, the mesas behind the Badlands, the far islands and the open sea; shown by the Skybox3D under "World Edge". Its light follows the map (ironvale_sky.csx).
// Both grounds come from one height function, so they run into each other without a seam.
// A player's camera draws the real land only up to its far limit (seen: about 3 km; the land ends at 3.84 km). So the skybox land must go on UNDER the real land, a little lower, and must have no hole there; and the haze of map and skybox must be one formula. Both was wrong until 31 Dec 2026: ranges hung in the air when flying.
// .build/edge_mode.txt with "dry" = only calculate and compare the islands with the last height_far.f32. A run that would change an island stops before it writes anything.
const float U = 39.37008f, SEA = 8f, LOW = -24, EDGE = 1280, BED = -14; const float WALL = 1262, SOUTH = -3150, TOP = 1500;   // walls, metres; SOUTH lies behind the island
const float S2 = 7680, H2 = 720, S3 = 20480, H3 = 1500, K = 16; const int N = 2048;
var ses = Editor.SceneEditorSession.Active; var scene = ses.Scene; if ( scene.Source?.ResourcePath != "scenes/ironvale_county.scene" || Game.IsPlaying ) throw new Exception( "open scenes/ironvale_county.scene, not playing" );
var clock = System.Diagnostics.Stopwatch.StartNew();
float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
float Noise( float x, float y ) { int ix = (int)MathF.Floor( x ), iy = (int)MathF.Floor( y ); float fx = x - ix, fy = y - iy; fx = fx * fx * fx * (fx * (fx * 6 - 15) + 10); fy = fy * fy * fy * (fy * (fy * 6 - 15) + 10); float a = Hash( ix, iy ), b = Hash( ix + 1, iy ), c = Hash( ix, iy + 1 ), d = Hash( ix + 1, iy + 1 ); return (a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy) * 2 - 1; }
float Fbm( float x, float y, int o ) { float s = 0, a = .5f; for ( int i = 0; i < o; i++ ) { s += Noise( x, y ) * a; (x, y) = (x * 1.6f + y * 1.2f + 17.3f, y * 1.6f - x * 1.2f + 9.1f); a *= .5f; } return s; }
float Ridged( float x, float y, int o ) { float s = 0, a = .5f, w = 1; for ( int i = 0; i < o; i++ ) { float n = 1 - MathF.Abs( Noise( x, y ) ); n *= n * w; w = Math.Clamp( n * 1.8f, 0, 1 ); s += n * a; (x, y) = (x * 1.6f + y * 1.2f + 5.7f, y * 1.6f - x * 1.2f + 3.3f); a *= .5f; } return s; }
var root0 = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var heights = new float[2048 * 2048]; Buffer.BlockCopy( System.IO.File.ReadAllBytes( root0 + "height.f32" ), 0, heights, 0, heights.Length * 4 );
float Near( float x, float y )   // height of the played map, clamped to its rim
{
	float fx = Math.Clamp( (x + 1280) / 1.25f - .5f, 0, 2046.99f ), fy = Math.Clamp( (y + 1280) / 1.25f - .5f, 0, 2046.99f ); int i = Math.Min( 2046, (int)fx ), j = Math.Min( 2046, (int)fy ); float u = fx - i, w = fy - j;
	return heights[j * 2048 + i] * (1 - u) * (1 - w) + heights[j * 2048 + i + 1] * u * (1 - w) + heights[(j + 1) * 2048 + i] * (1 - u) * w + heights[(j + 1) * 2048 + i + 1] * u * w;
}
// Islands: middle, half sizes, height above the sea. The first three are real and can be reached, the others stand in the skybox.
var islands = new (float x, float y, float rx, float ry, float h, int seed)[] { (330, -2620, 470, 200, 88, 3), (1010, -2420, 95, 60, 24, 11), (-420, -2450, 70, 46, 17, 23),
	(-1950, -4500, 430, 220, 120, 63), (2250, -4450, 390, 240, 135, 83), (-650, -5000, 780, 330, 260, 113), (1450, -5300, 580, 290, 210, 127), (-4600, -4600, 720, 370, 300, 131), (4900, -4500, 660, 350, 270, 139), (6300, -3300, 520, 310, 190, 97), (-6200, -3700, 480, 280, 170, 101), (100, -7200, 1500, 480, 470, 151) };
const float FAR = S2 / 2;   // where the real ground ends and the skybox takes over
float Desert( float x, float y ) { float w = Fbm( x / 700 + 21, y / 700, 3 ) * 420; return Smooth( -950, -1290, x ) * Smooth( -40, -330, y + w * Smooth( 1300, 2200, -x ) - MathF.Max( 0, -x - 1800 ) * .16f ) * Smooth( -2700, -2200, y ); }   // the country behind the Badlands
float Height( float x, float y )
{
	float ox = MathF.Max( MathF.Abs( x ) - EDGE, 0 ), oy = MathF.Max( MathF.Abs( y ) - EDGE, 0 ), d = MathF.Sqrt( ox * ox + oy * oy );
	if ( d <= 0 ) return Near( x, y ) - .05f - MathF.Min( 14, MathF.Max( 0, MathF.Min( EDGE - MathF.Abs( x ), EDGE - MathF.Abs( y ) ) - 5 ) * .5f );   // level with the played ground at the seam, otherwise a lip shows there as a line
	float wx = x + Fbm( x / 500, y / 500, 4 ) * 190, wy = y + Fbm( x / 500 + 40, y / 500 - 11, 4 ) * 190, rug = Ridged( wx / 1150 + 3, wy / 1150 - 7, 7 ), fine = Fbm( x / 95, y / 95, 5 );
	// Foothills near the map, wide open valleys, then range behind range, each higher than the one before.
	float r = MathF.Max( MathF.Abs( x ), y ), start = Smooth( 2500, 4300, r + Fbm( x / 1600 + 3, y / 1600, 2 ) * 900 ), range = Smooth( -.2f, .22f, Fbm( wx / 2100 + 5.3f, wy / 2100 + 2.1f, 2 ) ), outer = Smooth( 6200, 8600, r ); range = start * MathF.Max( range, outer );
	float peaks = Smooth( .05f, 1.15f, Ridged( wx / 2300 + 11, wy / 2300 + 4, 7 ) * 1.08f ), land = 58 + fine * 14 + rug * (60 + 60 * start) + range * (90 + peaks * 640) + outer * (80 + peaks * 220);
	float dry = Desert( x, y );
	if ( dry > 0 )   // as in the Badlands themselves: dry flats between hills of layered rock, each layer a step (same rule as in world.cs), higher and broader further out
	{
		float rough = Ridged( wx / 640 + 13, wy / 560 + 6, 5 ), hill = 54 + fine * 6 + Smooth( .28f, .95f, rough ) * (95 + 210 * start) + start * range * 170, band = 13 + 13 * start;
			// Beds of uneven thickness, each a slope of talus with a cliff above it; whole stretches have worn away, so no band runs round a hill without a break.
			float t0 = hill / band + .4f * Noise( x / 310 + 2, y / 310 ) + fine * .25f; t0 += .3f * MathF.Sin( t0 * 2.1f + 1.3f ); float f0 = MathF.Floor( t0 ), part = t0 - f0, foot = .4f + .34f * Hash( (int)f0, 7 ), step = .24f * Smooth( .08f, foot, part ) + .76f * Smooth( foot, MathF.Min( .98f, foot + .26f ), part ), worn = .08f + .84f * Smooth( -.2f, .26f, Fbm( x / 170 + 31, y / 170, 3 ) );
			land += (hill + (step - part) * band * worn * Smooth( 60, 74, hill ) - land) * dry;
	}
	float side = MathF.Max( MathF.Abs( x ) - EDGE, 0 ), coast = -1015 + (x > 0 ? Smooth( 0, 3600, side ) * 620 : -Smooth( 0, 2600, side ) * 330) + (Fbm( x / 420, 6.4f, 4 ) * 260 + Fbm( x / 90, 2.4f, 3 ) * 34) * Smooth( 0, 420, side ), inland = y - coast;
	float shore = SEA + inland * .055f + fine * 2.5f, steep = SEA + 3 + MathF.Max( 0, inland ) * .62f + rug * 26, cliffy = Smooth( -.12f, .2f, Fbm( x / 330 + 8, 1.7f, 2 ) );
	float cap = inland < 0 ? MathF.Max( BED, SEA + inland * .075f ) : shore + (steep - shore) * cliffy + MathF.Max( 0, inland - 90 ) * (.55f + dry * 1.2f), v = MathF.Min( land, cap ); if ( MathF.Abs( x ) <= EDGE && y < 0 ) v = BED;
	foreach ( var q in islands )
	{
		float ix = x - q.x + Fbm( x / 120 + q.seed, y / 120, 4 ) * q.rx * .42f, iy = y - q.y + Fbm( x / 120, y / 120 + q.seed, 4 ) * q.ry * .5f, e = MathF.Sqrt( ix * ix / (q.rx * q.rx) + iy * iy / (q.ry * q.ry) ); if ( e > 1.6f ) continue; float w = MathF.Max( 1, q.rx / 400 );
		float up = 1 - e, rise = up < 0 ? SEA + up * MathF.Min( q.rx, q.ry ) * .16f : SEA + MathF.Pow( up, 1.15f ) * q.h * (.62f + Ridged( x / (190 * w) + q.seed, y / (190 * w), 5 ) * .95f) + fine * 5 * Smooth( 0, .2f, up ); v = MathF.Max( v, MathF.Max( BED, rise ) );
	}
	float rim = Near( x, y ); return rim + (v - rim) * Smooth( 0, y < -EDGE && MathF.Abs( x ) < EDGE + 60 ? 120 : 330, d ) + fine * 5 * Smooth( 0, 60, d ) * Smooth( SEA, SEA + 30, rim ) * (1 - Smooth( 200, 330, d ));
}
var near = ResourceLibrary.Get<TerrainStorage>( "terrain/ironvale.terrain" ) ?? throw new Exception( "no terrain/ironvale.terrain" );
// Seen from 3 km the small pictures of rock, scree and snow repeat like a weave. So the far land has versions of its own with a large picture (13, 14, 15, ironvale_*_far.tmat); the reachable islands and the first metres behind the walls keep the near ones.
if ( near.Materials.Count != 13 ) throw new Exception( "terrain/ironvale.terrain should have 13 materials (11 mud, 12 snow): run mud_snow.cs first" );
var large = new[] { "rock", "scree", "snow" }.Select( q => ResourceLibrary.Get<TerrainMaterial>( $"materials/ironvale_terrain/ironvale_{q}_far.tmat" ) ?? throw new Exception( q + "_far.tmat is not compiled yet" ) ).ToList();
var snowMap = new float[N * N];   // of the far land, for edge_trees.cs: trees thin out at the snow
// How far the skybox land lies under the real land, so that it never looks out over it: nothing at the border, more towards the middle, little on low shores.
float Sink( float x, float y, float z ) { float r = MathF.Max( MathF.Abs( x ), MathF.Abs( y ) ), s = (2.5f + 17 * Smooth( 1600, 1240, r )) * Smooth( FAR, FAR - 320, r ); return z > SEA ? MathF.Min( s, (z - SEA) * .5f ) : s; }
async Task<(ushort[] hm, uint[] cm, float top, float[] h)> Make( float size, float high, float open, bool under )
{
	float cell = size / N; var h = new float[N * N]; var hm = new ushort[N * N]; var cm = new uint[N * N];
	await System.Threading.Tasks.Task.Run( () =>
	{
		var par = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 10 };
		System.Threading.Tasks.Parallel.For( 0, N, par, j => { for ( int i = 0; i < N; i++ ) { float x = (i + .5f) * cell - size / 2, y = (j + .5f) * cell - size / 2, z = Height( x, y ); if ( under && MathF.Abs( x ) < EDGE && MathF.Abs( y ) < EDGE ) z = Near( x, y ); h[j * N + i] = under ? z - Sink( x, y, z ) : z; } } );
		System.Threading.Tasks.Parallel.For( 0, N, par, j =>
		{
			for ( int i = 0; i < N; i++ )
			{
				int o = j * N + i; float x = (i + .5f) * cell - size / 2, y = (j + .5f) * cell - size / 2, z = h[o]; hm[o] = (ushort)Math.Clamp( (z - LOW) / high * 65535, 0, 65535 );
				float gx = (h[j * N + Math.Min( N - 1, i + 1 )] - h[j * N + Math.Max( 0, i - 1 )]) / (2 * cell), gy = (h[Math.Min( N - 1, j + 1 ) * N + i] - h[Math.Max( 0, j - 1 ) * N + i]) / (2 * cell), slope = MathF.Sqrt( gx * gx + gy * gy ), n = Fbm( x / 60, y / 60, 4 ), n2 = Fbm( x / 240 + 9, y / 240, 3 );
				// materials by index as in world.cs: 0 grass, 1 dry grass, 2 rock, 4 gravel, 6 riverbed, 9 sand, 10 scree. Two materials that overlap widely, so no hard borders.
				float rock = Smooth( .46f, .92f, slope + n * .34f ), dry = Desert( x, y ) + n * .35f; int soil = z > 330 + n * 90 ? 10 : 0, a = soil, b = 2; float f = rock;
				if ( dry > .34f )   // the same ground as in the Badlands: scree and sand in wide patches, grey-brown rock where it is steep
				{
					float n3 = Fbm( x / 24, y / 24, 4 ), n4 = Fbm( x / 95 + 9, y / 95, 3 ), bare = Smooth( .5f, 1.0f, slope + n3 * .4f ); a = 10; b = 9; bare *= .5f + .5f * Smooth( -.3f, .12f, n4 + n3 * .5f ); f = Math.Clamp( .3f + n3 * .8f + n4 * 1.1f, 0, .75f ) * (1 - .75f * Smooth( .2f, .45f, slope )); if ( bare > .05f ) { a = f > .5f && bare < .5f ? 9 : 10; b = 2; f = bare; }
				}
				else if ( dry > .05f && rock < .5f ) { a = 1; b = 10; f = Smooth( .05f, .34f, dry ); }
				else if ( rock < .05f ) { b = 1; f = Math.Clamp( .34f + n * .3f + n2 * .22f + (z - 120) / 900, .12f, .62f ); } else if ( rock > .98f ) { a = 2; b = 10; f = Math.Clamp( n * .6f + .1f, 0, .4f ); }
				float wood = Noise( x / 170 + 9, y / 170 ) + Noise( x / 50, y / 50 ) * .35f; if ( rock < .05f && dry < .05f && z < 330 ) f = MathF.Max( .04f, f - .34f * Smooth( .02f, .3f, wood ) );   // darker ground under the groves of edge_trees.cs, on both sides of the join, so that the tone of the woods goes on where the trees end
				if ( z < SEA + 3.4f + n * 3 && slope < .5f ) { a = 9; b = z < SEA ? 6 : soil; f = z < SEA ? Smooth( SEA, SEA - 9, z ) : Smooth( SEA + 1.5f, SEA + 4.6f, z ); } else if ( z < SEA + 2 ) { a = 2; b = 4; f = .3f; }
				// Snow, the same rule as inside the walls (mud_snow_plan.py). Its line climbs from 158 m at the walls to 288 m at the ranges, or the high valleys out there would be white; far higher in the desert and on the islands. Further out also flatter faces stay bare.
				float away = MathF.Max( MathF.Max( MathF.Abs( x ), MathF.Abs( y ) ) - EDGE, 0 ), far_ = Smooth( 300, 5000, away ), sand = Math.Clamp( Desert( x, y ), 0, 1 );
				int s1 = Math.Max( 1, (int)(24 / cell) ), s2 = Math.Max( 2, (int)(62 / cell) ); float At( int p, int q ) => h[Math.Clamp( q, 0, N - 1 ) * N + Math.Clamp( p, 0, N - 1 )]; float Mean( int s ) => (At( i - s, j ) + At( i + s, j ) + At( i, j - s ) + At( i, j + s )) / 4;
				float hollow = Math.Clamp( (Mean( s1 ) - z) / 4, -1, 1 ) * .6f + Math.Clamp( (Mean( s2 ) - z) / 9, -1, 1 ) * .7f, m1 = Fbm( x / 24, y / 24, 4 ) * (1 - far_) + n * far_, m2 = Fbm( x / 95 + 9, y / 95, 3 ), level = 158 + 130 * far_ + sand * (62 + 200 * far_) + 150 * Smooth( -1500, -2400, y );
				float snow = Smooth( -26, 16 + 30 * far_, z - level + m1 * 34 + m2 * 30 + hollow * 21 ) * (1 - Smooth( .92f - .22f * far_, 1.42f - .32f * far_, slope + m1 * .42f - hollow * .62f - Smooth( level + 14, level + 72, z ) * (.5f - .28f * far_) )); if ( z < SEA + 20 ) snow = 0;
				if ( snow > .04f ) { a = f > .5f ? b : a; b = 12; f = snow; if ( snow > .97f ) { b = a; a = 12; f = 0; } } if ( !under ) snowMap[o] = snow;
				if ( !under && away + n * 60 > 220 && !islands.Take( 3 ).Any( q => MathF.Abs( x - q.x ) < q.rx * 1.7f && MathF.Abs( y - q.y ) < q.ry * 1.7f ) ) { int Big( int q ) => q == 2 ? 13 : q == 10 ? 14 : q == 12 ? 15 : q; a = Big( a ); b = Big( b ); }
				bool bare_ = !under && z < SEA - .4f && MathF.Max( MathF.Abs( x ), -y ) > FAR - 218;   // the sea bed beyond the end of the real water would lie dry over the sea of the skybox: a brown strip
				cm[o] = new CompactTerrainMaterial { BaseTextureId = (byte)a, OverlayTextureId = (byte)b, BlendFactor = (byte)(f * 255), IsHole = bare_ || MathF.Abs( x ) < open && MathF.Abs( y ) < open }.Packed;
					// Under the map its own ground; outside the first metres carry the mirror picture of the ground inside, ending in patches, so that no line shows where the map once ended.
					float ax = MathF.Abs( x ), ay = MathF.Abs( y ), out_ = MathF.Max( ax, ay ) - EDGE;
					if ( out_ <= 0 ? under : z > SEA + 4 && out_ + n * 34 < 26 )
					{
						float mx = ax > EDGE ? MathF.Sign( x ) * (2 * EDGE - ax) : x, my = ay > EDGE ? MathF.Sign( y ) * (2 * EDGE - ay) : y; int q = Math.Clamp( (int)((my + 1280) / 1.25f), 2, 2045 ) * 2048 + Math.Clamp( (int)((mx + 1280) / 1.25f), 2, 2045 );
						var g = new CompactTerrainMaterial( near.ControlMap[q] ); cm[o] = new CompactTerrainMaterial { BaseTextureId = g.BaseTextureId, OverlayTextureId = g.OverlayTextureId, BlendFactor = g.BlendFactor, IsHole = MathF.Abs( x ) < open && MathF.Abs( y ) < open }.Packed;
					}
			}
		} );
	} );
	return (hm, cm, h.Max(), h);
}
Terrain Lay( string name, string file, GameObject parent, (ushort[] hm, uint[] cm, float top, float[] h) m, float size, float high, float k, bool solid, List<TerrainMaterial> more = null )
{
	if ( m.top - LOW > high ) throw new Exception( $"{name}: {m.top} m is higher than the terrain allows" );
	var go = new GameObject( false, name ); if ( parent is not null ) go.Parent = parent; go.Tags.Add( "world" ); go.LocalPosition = new Vector3( -size / 2, -size / 2, LOW ) * U / k;
	var st = new TerrainStorage(); st.SetResolution( N ); st.TerrainSize = size * U / k; st.TerrainHeight = high * U / k; st.HeightMap = m.hm; st.ControlMap = m.cm; { var ms = st.MaterialSettings; ms.HeightBlendSharpness = .25f; st.MaterialSettings = ms; }   // soft borders: from the air the two tones of grass looked like camouflage
	st.Materials = near.Materials.Concat( more ?? new() ).ToList();
	var path = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "terrain", file ); var asset = Editor.AssetSystem.FindByPath( "terrain/" + file ) ?? Editor.AssetSystem.CreateResource( "terrain", path ); if ( asset is null || !asset.SaveToDisk( st ) ) throw new Exception( file + " was not written" );
	st = ResourceLibrary.Get<TerrainStorage>( "terrain/" + file ); if ( st?.HeightMap is null || st.HeightMap.Length != N * N || st.HeightMap[N * 300 + 300] != m.hm[N * 300 + 300] ) throw new Exception( file + " does not match" );
	var tr = go.Components.Create<Terrain>(); tr.RenderType = ModelRenderer.ShadowRenderType.Off; tr.Storage = st; tr.TerrainSize = size * U / k; tr.TerrainHeight = high * U / k; tr.EnableCollision = solid; go.Enabled = true; tr.Create(); tr.SyncGPUTexture(); tr.UpdateMaterialsBuffer(); return tr;
}
var hills = await Make( S2, H2, EDGE - 7, false );
var last = new float[N * N]; Buffer.BlockCopy( System.IO.File.ReadAllBytes( root0 + "height_far.f32" ), 0, last, 0, last.Length * 4 ); float moved = 0; int compared = 0;
for ( int j = 0; j < N; j++ ) for ( int i = 0; i < N; i++ ) { float x = (i + .5f) * S2 / N - S2 / 2, y = (j + .5f) * S2 / N - S2 / 2; if ( !islands.Take( 3 ).Any( q => MathF.Abs( x - q.x ) < q.rx * 1.7f && MathF.Abs( y - q.y ) < q.ry * 1.7f ) ) continue; compared++; moved = MathF.Max( moved, MathF.Abs( hills.h[j * N + i] - last[j * N + i] ) ); }
bool dryRun = System.IO.File.Exists( root0 + "edge_mode.txt" ) && System.IO.File.ReadAllText( root0 + "edge_mode.txt" ).Trim() == "dry"; if ( dryRun ) return new { dry = true, compared, moved, hills = hills.top, seconds = clock.Elapsed.TotalSeconds };
if ( moved > .005f ) throw new Exception( $"the islands would move by {moved} m: nothing written" );
var ranges = await Make( S3, H3, 0, true );
void Keep( string file, float[] h ) { var bytes = new byte[h.Length * 4]; Buffer.BlockCopy( h, 0, bytes, 0, bytes.Length ); System.IO.File.WriteAllBytes( root0 + file, bytes ); } Keep( "height_far.f32", hills.h ); Keep( "height_sky.f32", ranges.h ); Keep( "snow_far.f32", snowMap );
// nothing may draw the old ground while its file is written again
using ( scene.Push() ) foreach ( var g in scene.Children.Where( g => g.Name == "World Edge" ).SelectMany( g => g.Children ).Where( g => g.Name is "Ironvale Far Land" or "Ranges and Islands" ).ToArray() ) g.Enabled = false;
await System.Threading.Tasks.Task.Delay( 300 );

// ---- the skybox scene

var sky = new Scene(); sky.Name = "ironvale_sky"; string skyFile = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "scenes", "ironvale_sky.scene" );
var mainSun = scene.GetAllComponents<DirectionalLight>().First(); var mainSky = scene.GetAllComponents<SkyBox2D>().First(); var mainFog = scene.GetAllComponents<GradientFog>().First(); var sea = scene.GetAllComponents<WaterBody>().First( w => w.GameObject.Name == "Sable Sound" );
const float FOGSTART = 14000, FOGEND = 450000, FOGTOP = 60000, FOGCURVE = 1.3f; mainFog.Color = new Color( .67f, .89f, 1.05f, .8f ); mainFog.StartDistance = FOGSTART; mainFog.EndDistance = FOGEND; mainFog.Height = FOGTOP; mainFog.FalloffExponent = FOGCURVE;   // one haze for map and skybox: the engine draws the skybox with the haze of the MAP (tested 31 Dec 2026); the GradientFog inside the skybox scene is ignored and only kept in step
using ( sky.Push() )
{
	Lay( "Far Ranges", "ironvale_sky.terrain", null, ranges, S3, H3, K, false );
	// a plain dark surface that fades into the sky (edge_sea.py): the engine's WaterBody draws nothing in a 3D skybox
	var w = new GameObject( false, "Open Sea" ); w.WorldPosition = new Vector3( 0, 0, SEA - .6f ) * U / K;  var wm = Model.Load( "models/ironvale_living/sea_far.vmdl" ); if ( wm is null || wm.IsError ) throw new Exception( "sea_far.vmdl is missing: run edge_sea.py" ); var b = w.Components.Create<ModelRenderer>(); b.Model = wm; b.MaterialOverride = Material.Load( "materials/ironvale_living/water_far.vmat" ); b.RenderType = ModelRenderer.ShadowRenderType.Off; w.Enabled = true;
	var l = new GameObject( true, "Sun" ); l.WorldRotation = mainSun.WorldRotation; var dl = l.Components.Create<DirectionalLight>(); dl.LightColor = mainSun.LightColor; dl.SkyColor = mainSun.SkyColor; dl.Shadows = false;
	var s2 = new GameObject( true, "Sky" ); var sb = s2.Components.Create<SkyBox2D>(); sb.SkyMaterial = mainSky.SkyMaterial; sb.Tint = mainSky.Tint; sb.SkyIndirectLighting = true;
	var fg = s2.Components.Create<GradientFog>(); fg.Color = new Color( mainFog.Color.r * .78f, mainFog.Color.g * .97f, mainFog.Color.b * 1.12f, MathF.Min( 1, mainFog.Color.a * 1.25f ) ); fg.StartDistance = FOGSTART / K; fg.EndDistance = (FOGSTART + (FOGEND - FOGSTART) * MathF.Pow( 1.25f, 1 / FOGCURVE )) / K; /* full haze at the horizon (alpha x 1.25), so the sea ends in the sky, yet the same curve as the map up to the join */ fg.Height = FOGTOP / K; fg.FalloffExponent = FOGCURVE;
	if ( TypeLibrary.GetType( "IronvaleSky" ) is { } follow ) s2.Components.Create( follow );
}
var frame = System.Text.Json.Nodes.JsonNode.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.GetAssetsPath(), "scenes", "kit_gallery.scene" ) ) ).AsObject(); var things = new System.Text.Json.Nodes.JsonArray(); using ( sky.Push() ) foreach ( var g in sky.Children.ToArray() ) things.Add( g.Serialize() );
frame["GameObjects"] = things; frame["__guid"] = "5b0d6c1e-3c0f-4f0e-9a51-7f1d1c0a16e5"; System.IO.File.WriteAllText( skyFile, frame.ToJsonString() ); sky.Destroy();
var skyAsset = Editor.AssetSystem.FindByPath( skyFile ) ?? Editor.AssetSystem.RegisterFile( skyFile ); bool compiled = skyAsset?.Compile( true ) ?? false;

// ---- the master
using var scope = scene.Push(); foreach ( var g in scene.Children.Where( g => g.Name == "World Edge" ).ToArray() ) g.DestroyImmediate();
var root = new GameObject( true, "World Edge" ); root.Tags.Add( "world" ); root.NetworkMode = NetworkMode.Never;
Lay( "Ironvale Far Land", "ironvale_far.terrain", root, hills, S2, H2, 1, true, large );
var box = new GameObject( false, "Ranges and Islands" ); box.Parent = root; box.WorldScale = K; var s3 = box.Components.Create<Skybox3D>(); s3.SkyboxScene = ResourceLibrary.Get<SceneFile>( "scenes/ironvale_sky.scene" ); box.Enabled = true;
// The real sea ends where the real ground does; the open sea of the skybox goes on from there.
sea.Ocean = false; const float SEAEND = FAR - 222; sea.GameObject.WorldPosition = new Vector3( 0, 180 - (180 + SEAEND) / 2, SEA ) * U; sea.Size = new Vector2( S2 - 444, 180 + SEAEND ) * U;   // a little short of the real ground: over its rim the water has no bed and shows another tone
// From above one looks through the last 200 m of water past the end of its bed into the skybox: a pale strip. A dark wall under the waterline closes it.
{
	var mesh = new PolygonMesh(); var dark = Material.Load( "materials/ironvale_living/sea_edge.vmat" ); const float A = SEAEND - 1, LO = BED - 6, HI = SEA - .6f;
	void Quad( Vector3 p, Vector3 q ) { foreach ( var (a, b) in new[] { (p, q), (q, p) } ) { var f = mesh.AddFace( mesh.AddVertices( new[] { a.WithZ( LO ) * U, b.WithZ( LO ) * U, b.WithZ( HI ) * U, a.WithZ( HI ) * U } ) ); mesh.SetFaceMaterial( f, dark ); mesh.SetFaceTextureCoords( f, new[] { new Vector2( 0, 0 ), new Vector2( 1, 0 ), new Vector2( 1, 1 ), new Vector2( 0, 1 ) } ); } }
	Quad( new( -A, -A, 0 ), new( A, -A, 0 ) ); Quad( new( -A, 0, 0 ), new( -A, -A, 0 ) ); Quad( new( A, -A, 0 ), new( A, 0, 0 ) );
	var g = new GameObject( false, "Sea Edge" ); g.Parent = root; g.Tags.Add( "world" ); var mc = g.Components.Create<MeshComponent>(); mc.Static = true; mc.Collision = MeshComponent.CollisionType.None; mc.RenderType = ModelRenderer.ShadowRenderType.Off; mc.Mesh = mesh; g.Enabled = true;
}
void Block( string name, Vector3 lo, Vector3 hi ) { var g = new GameObject( false, name ); g.Parent = root; g.Tags.Add( "world" ); g.WorldPosition = (lo + hi) / 2 * U; var c = g.Components.Create<BoxCollider>(); c.Static = true; c.Scale = (hi - lo) * U; g.Enabled = true; }
const float T = 60, B0 = -160; Block( "Wall West", new( -WALL - T, SOUTH - T, B0 ), new( -WALL, WALL + T, TOP ) ); Block( "Wall East", new( WALL, SOUTH - T, B0 ), new( WALL + T, WALL + T, TOP ) ); Block( "Wall North", new( -WALL, WALL, B0 ), new( WALL, WALL + T, TOP ) ); Block( "Wall South", new( -WALL, SOUTH - T, B0 ), new( WALL, SOUTH, TOP ) );
ses.HasUnsavedChanges = true;
return new { moved, hills = hills.top, ranges = ranges.top, compiled, skyboxScene = s3.SkyboxScene?.ResourcePath ?? "NOT LOADED, run again", follows = TypeLibrary.GetType( "IronvaleSky" ) is not null, seconds = clock.Elapsed.TotalSeconds };
