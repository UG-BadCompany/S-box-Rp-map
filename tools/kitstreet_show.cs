// kit-street's own display in the hall (east half), rows of single models in turning colour versions. .build/kitstreet_show.txt: names; "clear" removes it.
var want = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/kitstreet_show.txt" ) ).Split( new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries );
foreach ( var g in scene.Children.Where( g => g.Name == "Kit Display Street" ).ToArray() ) g.DestroyImmediate(); if ( want.Contains( "clear" ) ) return "cleared";
var show = Root( "Kit Display Street" ); float sx = 338, sy = -207; int vi = 0; var rows = new List<string>();
foreach ( var id in want )
{
	if ( id == "/" ) { sx = 338; sy += 6; continue; }
	var m = Model.Load( $"models/ironvale_kit/{id}.vmdl" ); if ( m is null || m.IsError ) { rows.Add( id + " ERROR" ); continue; } float w = m.Bounds.Size.x / U;
	float lift = m.Bounds.Mins.z / U < -.05f ? -m.Bounds.Mins.z / U + .2f : 0; modelCache[id] = m; var g = Put( id, new Vector3( sx - m.Bounds.Mins.x / U, sy, 36.62f + lift ), 0, show ); if ( m.MaterialGroupCount > 0 ) { var v = m.GetMaterialGroupName( vi++ % m.MaterialGroupCount ); if ( v != "default" ) g.Components.Get<ModelRenderer>().MaterialGroup = v; } rows.Add( $"{id} x {sx:0.0}..{sx + w:0.0} y {sy} faults {m.Bounds.Mins.z / U:0.00}" ); sx += w + .5f;
}
return rows;
