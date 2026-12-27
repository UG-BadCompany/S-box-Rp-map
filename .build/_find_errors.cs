#line 1 "find_errors.cs"
// Finds anything that draws as a red ERROR in the active scene: models, collider models, materials, overrides, plants. Read-only.
var s = Game.IsPlaying ? Game.ActiveScene : Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f;
var found = new List<(string kind, string what, string where)>();
bool BadModel( Model m ) => m is null || m.IsError || (m.ResourcePath ?? "").Contains( "dev/error" );
bool BadMat( Material m ) => m is null || !m.IsValid() || (m.ResourcePath ?? "").Contains( "error" ) || (m.Shader?.ResourcePath ?? "").Contains( "error" );
string At( GameObject g ) { var p = g.WorldPosition / U; return $"{g.Root.Name} / {g.Name} at {p.x:0},{p.y:0},{p.z:0}{(g.Active ? "" : " (off)")}"; }
var okModels = new Dictionary<Model, string>();
string ModelMats( Model m ) { if ( okModels.TryGetValue( m, out var r ) ) return r; r = ""; try { foreach ( var x in m.Materials ) if ( BadMat( x ) ) r = "bad material " + (x?.ResourcePath ?? "null"); } catch ( Exception e ) { r = "materials unreadable: " + e.Message; } return okModels[m] = r; }
foreach ( var g in s.GetAllObjects( false ) ) foreach ( var c in g.Components.GetAll( FindMode.EverythingInSelf ) )
{
	switch ( c )
	{
		case ModelRenderer r:
			if ( BadModel( r.Model ) ) found.Add( ("model", r.Model?.ResourcePath ?? "none", At( g )) );
			else { var t = ModelMats( r.Model ); if ( t != "" ) found.Add( ("material", r.Model.ResourcePath + ": " + t, At( g )) ); if ( r.MaterialOverride is not null && BadMat( r.MaterialOverride ) ) found.Add( ("override", r.MaterialOverride.ResourcePath, At( g )) ); }
			break;
		case ModelCollider k: if ( BadModel( k.Model ) ) found.Add( ("collider", k.Model?.ResourcePath ?? "none", At( g )) ); break;
		case MeshComponent m when m.Mesh is not null: foreach ( var f in m.Mesh.FaceHandles ) { var x = m.Mesh.GetFaceMaterial( f ); if ( BadMat( x ) ) { found.Add( ("mesh face", x?.ResourcePath ?? "no material", At( g )) ); break; } } break;
	}
	if ( c.GetType().Name.Contains( "Missing" ) ) found.Add( ("missing component", c.GetType().Name, At( g )) );
}
var clutter = s.GetSystem<Sandbox.Clutter.ClutterGridSystem>()?.Storage;
return new
{
	scene = s.Source?.ResourcePath, playing = Game.IsPlaying, total = found.Count,
	groups = found.GroupBy( f => f.kind + " | " + f.what ).OrderByDescending( g => g.Count() ).Take( 40 ).Select( g => new { g.Key, count = g.Count(), examples = g.Take( 3 ).Select( f => f.where ).ToArray() } ).ToArray(),
	roots = found.GroupBy( f => f.where.Split( " / " )[0] ).ToDictionary( g => g.Key, g => g.Count() ), plants = clutter?.TotalCount
};
