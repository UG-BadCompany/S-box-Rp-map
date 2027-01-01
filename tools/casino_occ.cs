// read-only: bounds of every renderer, metres, for a site plan (casino agent)
var sc = Editor.SceneEditorSession.Active.Scene; var sb = new System.Text.StringBuilder(); int n = 0;
void Row( GameObject g, BBox b )
{
	var top = g; string sub = top.Name; while ( top.Parent is not null && top.Parent != sc ) { sub = top.Name; top = top.Parent; }
	var a = b.Mins / 39.37008f; var z = b.Maxs / 39.37008f; sb.Append( $"{top.Name}\t{sub}\t{g.Name}\t{a.x:0.00}\t{a.y:0.00}\t{a.z:0.00}\t{z.x:0.00}\t{z.y:0.00}\t{z.z:0.00}\n" ); n++;
}
foreach ( var r in sc.GetAllComponents<ModelRenderer>() ) Row( r.GameObject, r.Bounds );
foreach ( var r in sc.GetAllComponents<MeshComponent>() ) if ( r.Model is not null ) Row( r.GameObject, r.Model.Bounds.Transform( r.GameObject.WorldTransform ) );
System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/casino_occ.tsv" ), sb.ToString() );
return new { n, roots = sc.Children.Select( g => g.Name ).ToArray() };
