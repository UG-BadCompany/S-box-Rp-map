// The dry growth INSIDE the western map edge behind the Badlands: the woods thin out over some 300 m into thorn bushes, dead trees and loose rock, as they do outside (edge_trees.cs).
// python sb.py cs lib.cs edge_badlands.cs     after nature.cs, range.cs and edge_trees.cs. Safe to run again: which trees go is decided by their place, and what it planted itself is listed in .build/edge_badlands.txt and taken out first.
await Models( "budleja rock_scatter_01 rock_scatter_02 rock_scatter_03 rock_scatter_pile_01 rock_scatter_pile_04 models/ironvale_palms/agave.vmdl models/ironvale_kit/dead_tree_tall.vmdl models/ironvale_kit/dead_tree_bent.vmdl models/ironvale_kit/dead_tree_snag.vmdl models/ironvale_kit/dry_thorn_bush.vmdl" );
float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
float Noise( float x, float y ) { int ix = (int)MathF.Floor( x ), iy = (int)MathF.Floor( y ); float fx = x - ix, fy = y - iy; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy); float a = Hash( ix, iy ), b = Hash( ix + 1, iy ), c = Hash( ix, iy + 1 ), d = Hash( ix + 1, iy + 1 ); return (a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy) * 2 - 1; }
float Arid( float x, float y ) => x < -1281 ? 0 : Smooth( 30, -250, y + Noise( x / 260, y / 260 ) * 130 ) * Smooth( -930, -1262, x + Noise( x / 70 + 4, y / 70 ) * 55 );
var file = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/edge_badlands.txt" ); (int, int) Key( Vector3 p ) => ((int)MathF.Round( p.x ), (int)MathF.Round( p.y ));
var mine = new HashSet<(int, int)>(); if ( System.IO.File.Exists( file ) ) foreach ( var l in System.IO.File.ReadAllLines( file ) ) { var q = l.Split( ' ' ); mine.Add( (int.Parse( q[0] ), int.Parse( q[1] )) ); }
var sys = scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); int again = 0, felled = 0, planted = 0;
foreach ( var (model, list) in sys.Storage.GetAllInstances().Select( q => (q.Key.ToString(), q.Value) ) )
{
	again += list.RemoveAll( q => mine.Contains( Key( q.Position ) ) );
	if ( model.Contains( "oak_tree" ) || model.Contains( "weed_tree" ) || model.Contains( "pine_" ) || model.Contains( "beech" ) ) felled += list.RemoveAll( q => { float x = q.Position.x / U, y = q.Position.y / U; return x > -1281 && x < -900 && Hash( (int)MathF.Round( q.Position.x ), (int)MathF.Round( q.Position.y ) ) < MathF.Pow( Arid( x, y ), .8f ) * .97f; } );
}
// roads and trails, and the shooting range (its own metres, see range.cs) stay free
var ways = new List<(float x, float y, float r)>(); using ( var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ) ) foreach ( var r in doc.RootElement.EnumerateArray() ) foreach ( var p in r.GetProperty( "pts" ).EnumerateArray() ) { float x = p[0].GetSingle(), y = p[1].GetSingle(); if ( x < -880 && y < 80 ) ways.Add( (x, y, r.GetProperty( "half" ).GetSingle() + 2.6f) ); }
bool Taken( float x, float y ) { foreach ( var w in ways ) if ( (w.x - x) * (w.x - x) + (w.y - y) * (w.y - y) < w.r * w.r ) return true; float a = 195 * MathF.PI / 180, dx = x + 830, dy = y + 540, u = dx * MathF.Cos( a ) + dy * MathF.Sin( a ), v = -dx * MathF.Sin( a ) + dy * MathF.Cos( a ); return u > 50 && u < 345 && v > -24 && v < 64 || u > 50 && u < 130 && v > -24 && v < 136; }
var ground = scene.GetAllComponents<Terrain>().Where( t => t.GameObject.Name is "Ironvale Terrain" ).First().GameObject; var dice = new Random( 1231 ); float D( float a, float b ) => a + (b - a) * (float)dice.NextDouble(); var entries = modelCache.ToDictionary( q => q.Key, q => new Sandbox.Clutter.ClutterEntry { Model = q.Value, EnablePhysics = q.Key.Contains( "dead_tree" ) } ); var log = new List<string>();
for ( int k = 0; k < 30000 && planted < 620; k++ )
{
	float x = D( -1277, -940 ), y = D( -1000, 40 ), z = Ground( x, y ); if ( z < 13 || Noise( x / 48 + 5, y / 48 ) + Noise( x / 15, y / 15 ) * .5f < .02f || D( 0, 1 ) > Arid( x, y ) || Taken( x, y ) ) continue;
	float gx = (Ground( x + 2, y ) - Ground( x - 2, y )) / 4, gy = (Ground( x, y + 2 ) - Ground( x, y - 2 )) / 4, steep = MathF.Sqrt( gx * gx + gy * gy ); if ( steep > 1.1f ) continue; float t = D( 0, 1 ); if ( steep > .6f && t is < .58f or > .92f ) continue;
	var (id, lo, hi, sink) = t < .42f ? ("models/ironvale_kit/dry_thorn_bush.vmdl", .7f, 1.5f, .05f) : t < .52f ? ("budleja", .6f, 1.1f, .04f) : t < .58f ? ("models/ironvale_palms/agave.vmdl", .7f, 1.3f, .03f) : t < .85f ? ($"rock_scatter_0{dice.Next( 1, 4 )}", 2f, 7f, .02f) : t < .93f ? (dice.Next( 2 ) == 0 ? "rock_scatter_pile_01" : "rock_scatter_pile_04", 1f, 2.4f, .02f) : ($"models/ironvale_kit/dead_tree_{new[] { "tall", "bent", "snag" }[dice.Next( 3 )]}.vmdl", .75f, 1.25f, .06f);
	var hit = scene.Trace.Ray( new Vector3( x, y, z + 40 ) * U, new Vector3( x, y, z - 4 ) * U ).Radius( .8f * U ).Run(); if ( !hit.Hit || hit.GameObject != ground ) continue;
	float s = D( lo, hi ); var n = new Vector3( -gx, -gy, 1 ).Normal; var at = new Vector3( x, y, z - sink * s ) * U; var up = Vector3.Lerp( Vector3.Up, n, id.Contains( "dead_tree" ) ? .1f : .8f ).Normal;
	sys.Paint( entries[id], at, Rotation.FromToRotation( Vector3.Up, up ) * Rotation.FromYaw( D( 0, 360 ) ), s ); var key = Key( at ); log.Add( $"{key.Item1} {key.Item2}" ); planted++;
}
sys.Flush(); System.IO.File.WriteAllLines( file, log ); Editor.SceneEditorSession.Active.HasUnsavedChanges = true;
return new { again, felled, planted, total = sys.Storage.TotalCount, seconds = clock.Elapsed.TotalSeconds };