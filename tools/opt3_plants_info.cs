// Read only: how the painted oaks are spread by size, and spots at a forest edge for a picture. python sb.py cs opt3_plants_info.cs
const float U = 39.37008f; var s = Editor.SceneEditorSession.Active.Scene; var sys = s.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); var all = sys.Storage.GetAllInstances();
string Name( object k ) => k is Model m ? m.ResourcePath : k.ToString();
var oaks = all.Where( q => Name( q.Key ).Contains( "oak_tree_3" ) || Name( q.Key ).Contains( "oak_forest" ) || Name( q.Key ).Contains( "oak_bush" ) ).SelectMany( q => q.Value ).ToArray();
return new { scene = s.Source?.ResourcePath, playing = Game.IsPlaying, models = all.Count, key = all.Keys.First().GetType().FullName, total = sys.Storage.TotalCount, oaks = oaks.Length,
	sizes = oaks.GroupBy( q => MathF.Round( q.Scale * 5 ) / 5f ).OrderBy( g => g.Key ).Select( g => $"{g.Key}: {g.Count()}" ).ToArray(),
	type = all.Values.First().GetType().FullName, item = all.Values.First()[0].GetType().GetMembers().Where( m => m.MemberType is System.Reflection.MemberTypes.Property or System.Reflection.MemberTypes.Field ).Select( m => m.ToString() ).ToArray(),
	api = sys.GetType().GetMethods().Where( m => m.DeclaringType == sys.GetType() ).Select( m => m.ToString() ).ToArray(), store = sys.Storage.GetType().GetMethods().Where( m => m.DeclaringType == sys.Storage.GetType() ).Select( m => m.ToString() ).ToArray() };
