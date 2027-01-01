// Read-only: armchairs and parked vista vehicles, lowest corner against the surface below. Inspector agent (checks W1 and W2).
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var bad = new List<string>(); int n = 0;
foreach ( var r in s.GetAllComponents<ModelRenderer>() )
{
	string m = System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? "" ); if ( m is not ("upholstered_armchair" or "vista_van" or "vista_pickup") ) continue; n++;
	var x = r.WorldTransform; var v = r.Model.GetVertices().Select( q => x.PointToWorld( q.Position ) ).ToArray(); float lo = v.Min( q => q.z ), gap = 999; foreach ( var q in v.Where( q => q.z < lo + .3f ).Take( 200 ) ) { var h = s.Trace.Ray( q + Vector3.Up * 6, q - Vector3.Up * 40 ).IgnoreGameObjectHierarchy( r.GameObject ).Run(); if ( h.Hit ) gap = MathF.Min( gap, q.z - h.EndPosition.z ); }
	if ( MathF.Abs( gap ) > .5f ) bad.Add( $"{r.GameObject.Root.Name}/{r.GameObject.Parent?.Name}/{m} at {r.WorldPosition / U:0.00}: {gap * 2.54f:0.0} cm" );
}
return new { n, bad = bad.Count, list = bad.Take( 25 ) };
