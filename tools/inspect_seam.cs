// Read-only: is a road seam an open slit or only a ray falling exactly on the edge? Rays 1 mm to 6 cm either side of the seam. Also the points where one road lies over another.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>();
foreach ( var (n, x, y, z, ax) in new[] { ("canal", -466f, -92f, 43f, true), ("haul", 503.8f, -155.5f, 38f, true), ("alder", -813f, 658f, 75f, true), ("birch", -804.8f, 455.4f, 75f, true), ("strand", -88.3f, -881f, 14f, true), ("heights", 233.2f, -831f, 12.8f, true), ("freight", 443f, -277.8f, 36.7f, false), ("cove", 798f, -912.7f, 55.1f, false) } )
{
	var open = new List<string>(); foreach ( float render in new[] { 0f, 1f } ) { float a = 9, b = -9; int c = 0; for ( float o = -.3f; o <= .3f; o += .002f ) { var p = new Vector3( x + (ax ? o : 0), y + (ax ? 0 : o), z ); var h = s.Trace.Ray( (p + Vector3.Up) * U, (p - Vector3.Up) * U ).UseRenderMeshes( render > 0 ).Run(); if ( h.Component is Terrain ) { c++; a = MathF.Min( a, o ); b = MathF.Max( b, o ); } } open.Add( $"{(render > 0 ? "drawn" : "solid")}: {c} rays of 301 reach terrain{(c > 0 ? $" ({a:0.000}..{b:0.000})" : "")}" ); } rows.Add( n + " " + string.Join( "; ", open ) );
}
foreach ( var (n, x, y) in new[] { ("row over coast", -57.8f, -848.6f), ("heights over dock", 245f, -830.7f), ("strand over coast", 56f, -840.5f), ("flare over cove", 797.9f, -851.2f), ("haul over ramp", 813f, -304f) } )
{
	var l = new List<string>(); float last = 0; string ln = ""; for ( float o = -3; o <= 3; o += .05f ) { var p = new Vector3( x, y + o, 0 ); var h = s.Trace.Ray( (p + Vector3.Up * 90) * U, p * U ).Run(); float z = h.EndPosition.z / U; if ( o > -3 && MathF.Abs( z - last ) > .06f ) l.Add( $"y {y + o:0.00}: {(z - last) * 100:0} cm {ln} -> {h.GameObject?.Name}" ); last = z; ln = h.GameObject?.Name; } rows.Add( n + ": " + (l.Count == 0 ? "no step along y" : string.Join( "; ", l )) );
}
return rows;
