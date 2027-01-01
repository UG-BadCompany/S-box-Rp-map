// Read-only (fault O6): how much clear trunk has each tree model in the scene? Height at scale 1, lowest foliage as share of the height at three widths, triangles.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>();
foreach ( var g in s.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null ).GroupBy( r => r.Model ) )
{
	var n = System.IO.Path.GetFileNameWithoutExtension( g.Key.ResourcePath ?? "" ); if ( !(n.Contains( "tree" ) || n.Contains( "palm" ) || n.Contains( "oak" ) || n.Contains( "pine" ) || n.Contains( "beech" )) || n.Contains( "grate" ) || n.Contains( "lamp" ) || n.Contains( "sign" ) ) continue; var v = g.Key.GetVertices(); float top = g.Key.Bounds.Size.z; if ( top < 3 * U ) continue; var parts = new List<string>();
	foreach ( float rad in new[] { .06f, .1f, .15f } ) { var q = v.Where( p => p.Position.WithZ( 0 ).Length > top * rad ).Select( p => p.Position.z ).OrderBy( z => z ).ToArray(); if ( q.Length > 0 ) parts.Add( $"r>{rad:0.00}: min {q[0] / top:0.00} 2% {q[q.Length / 50]  / top:0.00} 10% {q[q.Length / 10] / top:0.00}" ); }
	rows.Add( $"{n} x{g.Count()} tall {top / U:0.0} wide {g.Key.Bounds.Size.x / U:0.0} tris {g.Key.GetIndices().Length / 3} mats {string.Join( "+", g.Key.Materials.Select( m => System.IO.Path.GetFileNameWithoutExtension( m.ResourcePath ?? "?" ) ) )} groups {g.Key.MaterialGroupCount} bodygroups {g.Key.BodyParts.Count()} | {string.Join( "; ", parts )}" );
}
return rows;
