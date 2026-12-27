#line 1 "mesh_stats.cs"
var t = typeof( Editor.EditorUtility ).GetMethods().Where( m => m.Name.Contains( "Model" ) || m.Name.Contains( "Mesh" ) ).Select( m => m.ToString() ).ToArray();
var s = Editor.SceneEditorSession.Active.Scene; var mcs = s.GetAllComponents<MeshComponent>().ToArray();
return new { t, meshes = mcs.Length, faces = mcs.Sum( m => m.Mesh?.FaceHandles.Count() ?? 0 ), solid = mcs.Count( m => m.Collision != MeshComponent.CollisionType.None ), notStatic = mcs.Count( m => !m.Static ),
 perRoot = mcs.GroupBy( m => m.GameObject.Root.Name ).Select( g => $"{g.Key}: {g.Count()} meshes, {g.Sum( m => m.Mesh?.FaceHandles.Count() ?? 0 )} faces, {g.Select( m => (m.Color, m.Collision, m.RenderType) ).Distinct().Count()} styles" ).ToArray(),
 withChildrenOrOther = mcs.Count( m => m.GameObject.Components.GetAll().Count() > 1 || m.GameObject.Children.Count > 0 ), hasBlend = mcs.Take( 400 ).Count( m => m.Mesh.HalfEdgeHandles.Any( h => m.Mesh.GetVertexBlend( h ).r > 0 ) ) };