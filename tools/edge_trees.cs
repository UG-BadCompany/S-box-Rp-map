// Woods on the land outside the walls (edge.cs): a belt along the rim, groves further out, and the islands. Painted like the forest of nature.cs, without collision.
// python sb.py cs lib.cs edge_trees.cs     after edge.cs, and again after nature.cs (which clears all painted plants). Replaces only what stands outside the played square.
await Models( "oak_tree_3 weed_tree_large pine_shrub_tall_b pine_shrub_tall_a budleja rock_scatter_01 rock_scatter_02 rock_scatter_03 rock_scatter_pile_01 rock_scatter_pile_04 models/ironvale_palms/agave.vmdl models/ironvale_kit/dead_tree_tall.vmdl models/ironvale_kit/dead_tree_bent.vmdl models/ironvale_kit/dead_tree_snag.vmdl models/ironvale_kit/dry_thorn_bush.vmdl" );
var far = System.IO.File.ReadAllBytes( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/height_far.f32" ) );
var old = System.IO.File.ReadAllBytes( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/height_far_trees.f32" ) );   // ground of 30 Dec 2026: decides where a tree may stand, so that the woods on the islands stay as they are
float Was( float x, float y ) => Read( old, x, y ); float Far( float x, float y ) => Read( far, x, y );
var white = System.IO.File.ReadAllBytes( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/snow_far.f32" ) ); float Snow( float x, float y ) => Read( white, x, y );   // written by edge.cs
float Read( byte[] far, float x, float y )
{
	float fx = Math.Clamp( (x + 3840) / 3.75f - .5f, 0, 2046.99f ), fy = Math.Clamp( (y + 3840) / 3.75f - .5f, 0, 2046.99f ); int i = (int)fx, j = (int)fy; float u = fx - i, w = fy - j; float A( int a, int b ) => BitConverter.ToSingle( far, (b * 2048 + a) * 4 );
	return A( i, j ) * (1 - u) * (1 - w) + A( i + 1, j ) * u * (1 - w) + A( i, j + 1 ) * (1 - u) * w + A( i + 1, j + 1 ) * u * w;
}
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
float Noise( float x, float y ) { int ix = (int)MathF.Floor( x ), iy = (int)MathF.Floor( y ); float fx = x - ix, fy = y - iy; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy); float a = Hash( ix, iy ), b = Hash( ix + 1, iy ), c = Hash( ix, iy + 1 ), d = Hash( ix + 1, iy + 1 ); return (a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy) * 2 - 1; }
var sys = scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); int gone = 0; foreach ( var list in sys.Storage.GetAllInstances().Values ) gone += list.RemoveAll( q => MathF.Abs( q.Position.x ) > 1281 * U || MathF.Abs( q.Position.y ) > 1281 * U );
var entries = modelCache.ToDictionary( q => q.Key, q => new Sandbox.Clutter.ClutterEntry { Model = q.Value, EnablePhysics = false } );
var rng = new Random( 60606 ); float R( float a, float b ) => a + (b - a) * (float)rng.NextDouble(); int rim = 0, groves = 0, island = 0;
bool Dry( float x, float y ) => x < -1240 && y < -120 + Noise( x / 260, y / 260 ) * 160;   // behind the Badlands: no woods, see Bare()
float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
// Own dice, so that the woods elsewhere keep their places. The same dry growth stands inside the old map edge: edge_badlands.cs.
var dice = new Random( 3112 ); float D( float a, float b ) => a + (b - a) * (float)dice.NextDouble(); int dryCount = 0;
float Arid( float x, float y ) => x > -1240 ? 0 : Smooth( 30, -250, y + Noise( x / 260, y / 260 ) * 130 );   // 1 = desert, woods thin out over about 300 m
void Bare( float x, float y )
{
	float t = D( 0, 1 ), z = Far( x, y ); if ( z < 12 ) return; var (id, lo, hi, sink) = t < .40f ? ("models/ironvale_kit/dry_thorn_bush.vmdl", .9f, 1.9f, .05f) : t < .52f ? ("budleja", .6f, 1.2f, .05f) : t < .58f ? ("models/ironvale_palms/agave.vmdl", .8f, 1.4f, .04f) : t < .84f ? ($"rock_scatter_0{dice.Next( 1, 4 )}", 3f, 10f, .02f) : t < .92f ? (dice.Next( 2 ) == 0 ? "rock_scatter_pile_01" : "rock_scatter_pile_04", 1.4f, 3f, .03f) : ($"models/ironvale_kit/dead_tree_{new[] { "tall", "bent", "snag" }[dice.Next( 3 )]}.vmdl", .8f, 1.35f, .1f);
	float s = D( lo, hi ); sys.Paint( entries[id], new Vector3( x, y, z - sink * s ) * U, Rotation.FromYaw( D( 0, 360 ) ), s ); dryCount++;
}
bool Tree( float x, float y, float big )
{
	if ( Dry( x, y ) ) { if ( R( 0, 1 ) > .14f || Was( x, y ) < 12 ) return false; R( .7f, 1.5f ); R( 0, 360 ); Bare( x, y ); return true; }
	float z = Was( x, y ), gx = (Was( x + 4, y ) - Was( x - 4, y )) / 8, gy = (Was( x, y + 4 ) - Was( x, y - 4 )) / 8; if ( z < 12.5f || z > 330 || gx * gx + gy * gy > .55f ) return false;
	float r = R( 0, 1 ) - (z - 90) / 500; var (id, lo, hi, sink) = r > .55f ? ("oak_tree_3", 1.2f, 2.1f, .15f) : r > .38f ? ("weed_tree_large", 1.1f, 1.6f, .1f) : r > .1f ? ("pine_shrub_tall_b", 1.9f, 3f, .08f) : ("pine_shrub_tall_a", 1.8f, 2.8f, .08f); float s = R( lo, hi ) * big;
	float turn = R( 0, 360 ); if ( D( 0, 1 ) < Arid( x, y ) ) { if ( D( 0, 1 ) < .45f ) Bare( x, y ); return true; } if ( y > -1100 && D( 0, 1 ) < Smooth( .1f, .7f, Snow( x, y ) ) * .94f ) return true;   // only single trees stand in the snow
	if ( y > -1100 && D( 0, 1 ) < .92f * Smooth( 1900, 2900, MathF.Max( MathF.Abs( x ), y ) ) ) return true;   // thin out before the place where a camera stops drawing: no ring of trees
	sys.Paint( entries[id], new Vector3( x, y, Far( x, y ) - sink * s ) * U, Rotation.FromYaw( turn ), s ); return true;
}
for ( int k = 0; k < 60000 && rim < 3000; k++ )   // belt along the rim, thinning outwards
{
	float t = R( -1500, 1500 ), d = 2 + MathF.Pow( R( 0, 1 ), 1.7f ) * 330; int side = rng.Next( 3 ); float x = side == 0 ? 1280 + d : side == 1 ? -1280 - d : t, y = side == 2 ? 1280 + d : t; if ( side < 2 && y < -1000 ) continue; if ( Noise( x / 55, y / 55 ) + Noise( x / 19, y / 19 ) * .4f < -.12f ) continue; if ( Tree( x, y, 1 ) ) rim++;
}
for ( int k = 0; k < 60000 && groves < 3000; k++ )   // further out only what still shows: larger trees in dense groves
{
	float x = R( -3000, 3000 ), y = R( -1000, 3000 ); if ( MathF.Abs( x ) < 1600 && y < 1600 ) continue; if ( Noise( x / 170 + 9, y / 170 ) + Noise( x / 50, y / 50 ) * .35f < .18f ) continue; if ( Tree( x, y, 1.9f ) ) groves++;
}
foreach ( var (cx, cy, rx, ry, want) in new[] { (330f, -2620f, 510f, 225f, 1300), (1010, -2420, 100, 65, 60), (-420, -2450, 75, 50, 45) } )
	for ( int k = 0, n = 0; k < want * 25 && n < want; k++ ) { float x = cx + R( -rx, rx ), y = cy + R( -ry, ry ); if ( Noise( x / 60 + 3, y / 60 ) + Noise( x / 22, y / 22 ) * .4f < -.05f ) continue; if ( Tree( x, y, 1.25f ) ) { n++; island++; } }
for ( int k = 0, n = 0; k < 20000 && n < 750; k++ )   // the dry country itself: loose groups, thinning out westwards
{
	float x = -1282 - MathF.Pow( D( 0, 1 ), 1.6f ) * 900, y = D( -1000, 40 ); if ( Noise( x / 48 + 5, y / 48 ) + Noise( x / 15, y / 15 ) * .5f < .02f || D( 0, 1 ) > Arid( x, y ) ) continue; Bare( x, y ); n++;
}
sys.Flush(); Editor.SceneEditorSession.Active.HasUnsavedChanges = true;
return new { gone, rim, groves, island, dryCount, total = sys.Storage.TotalCount, seconds = clock.Elapsed.TotalSeconds };
