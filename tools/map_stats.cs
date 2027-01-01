// Counts what is in the open scene. Changes nothing. python sb.py cs map_stats.cs
var s = Editor.SceneEditorSession.Active.Scene; var all = s.GetAllObjects( false ).ToArray();
T[] Of<T>() where T : Component => all.SelectMany( g => g.Components.GetAll<T>( FindMode.EverythingInSelf ) ).ToArray();
var meshes = Of<MeshComponent>(); long faces = 0, meshTris = 0; foreach ( var m in meshes ) { if ( m.Mesh is null ) continue; foreach ( var f in m.Mesh.FaceHandles ) { faces++; meshTris += Math.Max( 1, m.Mesh.GetFaceVertices( f ).Length - 2 ); } }
var rend = Of<ModelRenderer>(); var tris = new Dictionary<string, long>(); long modelTris = 0; int broken = 0;
foreach ( var r in rend ) { if ( r.Model is null || r.Model.IsError ) { broken++; continue; } var n = r.Model.Name; if ( !tris.TryGetValue( n, out var t ) ) { try { t = (r.Model.GetIndices()?.Length ?? 0) / 3; } catch { t = 0; } tris[n] = t; } modelTris += t; }
var types = all.SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).GroupBy( c => c.GetType().Name ).OrderByDescending( g => g.Count() ).Take( 45 ).ToDictionary( g => g.Key, g => g.Count() );
return new { scene = s.Source?.ResourcePath, objects = all.Length, editableMeshes = meshes.Length, faces, meshTris, placedModels = rend.Length, differentModels = tris.Count, ownModels = tris.Keys.Count( k => k.Contains( "ironvale" ) ), modelTris, broken,
 doors = Of<Sandbox.Mapping.Door>().Length, lamps = Of<PointLight>().Length, spots = Of<SpotLight>().Length, texts = Of<TextRenderer>().Length, types,
 roots = s.Children.Select( g => (g.Name, n: g.GetAllObjects( false ).Count()) ).OrderByDescending( q => q.n ).Take( 60 ).ToDictionary( q => q.Name + "#" + q.GetHashCode() % 97, q => q.n ) };
