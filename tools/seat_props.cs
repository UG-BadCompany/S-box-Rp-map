// Sets engine models down whose lowest point lies above their origin (armchair 3.9 cm, van 3.9 cm, pickup 2.8 cm). Safe to repeat: it only moves
// upright ones that hang 1.5 to 6 cm above, or sit 1.5 to 7.5 cm in, what is under them. Run it once before every save for a bake. Run: python sb.py cs seat_props.cs
var ids = new[] { "upholstered_armchair", "vista_van", "vista_pickup" }; var scene = Editor.SceneEditorSession.Active.Scene; const float M = 39.37008f;
int moved = 0, raised = 0, right = 0, other = 0; var odd = new List<string>();
foreach ( var r in scene.GetAllComponents<ModelRenderer>().ToArray() )
{
	var n = System.IO.Path.GetFileNameWithoutExtension( r.Model?.Name ?? "" ); if ( !ids.Contains( n ) ) continue; var g = r.GameObject;
	if ( g.WorldRotation.Up.z < .999f ) { other++; continue; }
	var foot = g.WorldPosition + Vector3.Up * r.Model.Bounds.Mins.z * g.WorldScale.z; var ext = r.Model.Bounds.Size * .3f; float gap = 999;
	foreach ( var (a, b) in new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) } )
	{
		var p = foot + g.WorldRotation.Forward * ext.x * a + g.WorldRotation.Left * ext.y * b + Vector3.Up * 3;
		var q = scene.Trace.Ray( p, p - Vector3.Up * 12 ).IgnoreGameObjectHierarchy( g ); var t = q.Run(); for ( int k = 0; k < 4 && t.StartedSolid && t.GameObject is not null; k++ ) { q = q.IgnoreGameObjectHierarchy( t.GameObject ); t = q.Run(); }   // a separate collision box round a car
		if ( t.Hit && !t.StartedSolid ) gap = MathF.Min( gap, t.Distance - 3 );
	}
	if ( gap > .015f * M && gap < .06f * M || gap < -.015f * M && gap > -.075f * M ) { if ( gap < 0 ) raised++; g.WorldPosition -= Vector3.Up * (gap - .003f * M); moved++; }
	else if ( MathF.Abs( gap ) <= .015f * M ) right++;
	else { other++; if ( odd.Count < 8 ) odd.Add( $"{n} {g.WorldPosition / M:0.0} gap {(gap > 900 ? "nothing below" : (gap / M).ToString( "0.000" ))}" ); }
}
return new { moved, raised, right, other, odd };
