#line 1 "reload_check.cs"
// Read-only. Confirms that what a fresh editor loaded is complete.
var s = Editor.SceneEditorSession.Active.Scene; var tr = s.GetAllComponents<Terrain>().ToArray();
var models = s.GetAllComponents<ModelRenderer>().ToArray(); var problems = new List<string>();
if ( tr.Length != 1 ) problems.Add( $"{tr.Length} terrains" );
var st = tr.FirstOrDefault()?.Storage; if ( st is null || st.Resolution != 2048 ) problems.Add( "terrain data missing" );
problems.AddRange( (st?.Materials ?? new()).Where( m => m is null || (m.BCRTexture?.Width ?? 0) < 8 ).Select( m => "terrain texture missing: " + m?.ResourcePath ) );
var badModels = models.Where( m => m.Model is null || m.Model.IsError ).ToArray(); if ( badModels.Length > 0 ) problems.Add( $"{badModels.Length} error models" );
var badMats = s.GetAllComponents<MeshComponent>().SelectMany( m => m.Mesh?.FaceHandles.Select( f => m.Mesh.GetFaceMaterial( f ) ).Distinct() ?? Array.Empty<Material>() ).Where( m => m is null || m.IsError ).Count();
if ( badMats > 0 ) problems.Add( $"{badMats} mesh material slots missing" );
return new { ok = problems.Count == 0, problems, models = models.Length, plants = s.GetSystem<Sandbox.Clutter.ClutterGridSystem>()?.Storage?.TotalCount };
