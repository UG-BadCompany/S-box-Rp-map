// What a wheel feels: rays straight down on a grid over the whole map; surface name and, on terrain, the painted material. python sb.py cs lib.cs ground_probe.cs
// Counts per root and surface, so that TractionWorks surfaces (tw_*) can be checked. Changes nothing.
var tally = new Dictionary<string, (int n, Vector3 at)>(); var layers = new Dictionary<string, int>(); int rays = 0, none = 0;
for ( float x = -1270; x <= 1270; x += 5 ) for ( float y = -1270; y <= 1270; y += 5 )
{
	var tr = scene.Trace.Ray( new Vector3( x, y, 600 ) * U, new Vector3( x, y, -30 ) * U ).WithoutTags( "player", "trigger", "water" ).Run(); rays++; if ( !tr.Hit ) { none++; continue; }
	string sf = tr.Surface?.ResourceName ?? "-";
	if ( tr.GameObject?.GetComponent<Terrain>() is { } t )
	{
		var m = t.GetMaterialAtWorldPosition( tr.EndPosition ); var d = m?.GetDominantMaterial(); var k = $"{t.GameObject.Name} | layer {d?.ResourceName ?? "none"} | its surface {d?.Surface?.ResourceName ?? "none"} | ray says {sf}"; layers[k] = layers.GetValueOrDefault( k ) + 1; continue;
	}
	var key = $"{tr.GameObject?.Root.Name} | {sf}"; var o = tally.GetValueOrDefault( key ); tally[key] = (o.n + 1, o.n == 0 ? tr.EndPosition / U : o.at);
}
return new { rays, none, terrain = layers.OrderByDescending( q => q.Value ).Select( q => $"{q.Value}  {q.Key}" ).ToArray(), solid = tally.OrderByDescending( q => q.Value.n ).Take( 60 ).Select( q => $"{q.Value.n}  {q.Key}  e.g. {q.Value.at.x:0},{q.Value.at.y:0},{q.Value.at.z:0.0}" ).ToArray(), seconds = clock.Elapsed.TotalSeconds };
