// Undo of opt3_plants.cs: the engine's oak_tree_3 and weed_tree_large again, same places and sizes. python sb.py cs opt3_plants_back.cs
const string W = "models/props/nature/weeds/", K = "models/ironvale_kit/"; var ses = Editor.SceneEditorSession.Active; var sys = ses.Scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); var st = sys.Storage; int moved = 0;
foreach ( var (n, old) in new[] { ("oak_forest_a", "oak_tree_3"), ("oak_forest_b", "oak_tree_3"), ("oak_forest_bush", "oak_tree_3"), ("oak_forest_scrub", "weed_tree_large") } )
{
	var l = st.GetInstances( K + n + ".vmdl" ).ToList(); if ( l.Count == 0 ) continue; for ( int i = 0; i < l.Count; i++ ) { var q = l[i]; q.EnablePhysics = true; l[i] = q; }
	st.ClearModel( K + n + ".vmdl" ); st.AddInstances( W + old + ".vmdl", l ); moved += l.Count;
}
sys.Flush(); ses.HasUnsavedChanges = true; return new { moved, st.TotalCount };
