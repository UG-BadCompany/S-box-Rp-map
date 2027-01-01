// Read only: standing places at a forest edge with many painted oaks in front, eye 1.65 m, as arguments for shoot.py. python sb.py cs opt3_spots.cs
const float U = 39.37008f; var s = Editor.SceneEditorSession.Active.Scene; var all = s.GetSystem<Sandbox.Clutter.ClutterGridSystem>().Storage.GetAllInstances(); var rng = new Random( 5 );
var trees = all.Where( q => q.Key.Contains( "tree" ) || q.Key.Contains( "oak" ) || q.Key.Contains( "scrub" ) ).SelectMany( q => q.Value.Select( w => (p: w.Position / U, k: w.Scale, oak: q.Key.Contains( "oak" )) ) ).Where( q => MathF.Abs( q.p.x ) < 1200 && MathF.Abs( q.p.y ) < 1200 ).ToArray();
var best = new List<(float score, string text)>(); var terrain = s.GetAllComponents<Terrain>().First().GameObject;
for ( int k = 0; k < 6000; k++ )
{
	var t = trees[rng.Next( trees.Length )]; float a = (float)rng.NextDouble() * 6.283f; var d = new Vector3( MathF.Cos( a ), MathF.Sin( a ), 0 ); var e = t.p - d * 20; int front = 0, close = 0; float small = 0;
	foreach ( var q in trees ) { var v = (q.p - e).WithZ( 0 ); float f = Vector3.Dot( v, d ), w = v.Length; if ( w > 60 ) continue; if ( w < 12 && f > -4 ) { close++; break; } if ( f > .82f * w && q.oak ) { front++; if ( q.k < .45f && w < 32 ) small++; } }
	if ( close > 0 || front < 12 ) continue; var tr = s.Trace.Ray( e.WithZ( 200 ) * U, e.WithZ( -20 ) * U ).Run(); if ( !tr.Hit || tr.GameObject != terrain ) continue; float z = tr.EndPosition.z / U + 1.65f; if ( MathF.Abs( z - 1.65f - t.p.z ) > 2 ) continue;
	best.Add( (MathF.Min( front, 30 ) + small * 3, FormattableString.Invariant( $"{e.x * U:0},{e.y * U:0},{z * U:0}/-6,{a * 57.2958f:0},0  oaks {front} small {small}" )) );
}
return best.OrderByDescending( q => q.score ).Take( 8 ).Select( q => q.text ).ToArray();
