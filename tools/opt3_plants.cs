// Swaps the painted oaks and scrub trees for the light ones of opt3_plants.py, in the open master scene. Only the model changes: place, turn and size stay.
// python sb.py cs opt3_plants.cs      after nature.cs and after edge_trees.cs, before save.cs. Safe to run again: it finds only what is still old. To go back: opt3_plants_back.cs
const float U = 39.37008f, SMALL = .46f; var ses = Editor.SceneEditorSession.Active; var s = ses.Scene; if ( Game.IsPlaying ) throw new Exception( "not in play mode" );
const string W = "models/props/nature/weeds/", K = "models/ironvale_kit/"; var st = s.GetSystem<Sandbox.Clutter.ClutterGridSystem>().Storage; int before = st.TotalCount;
var has = new Dictionary<string, bool>(); foreach ( var n in new[] { "oak_forest_a", "oak_forest_b", "oak_forest_scrub", "oak_forest_bush" } ) { var m = Model.Load( K + n + ".vmdl" ); if ( m is null || m.IsError || m.Bounds.Size.z < 100 ) return "not compiled yet: " + n; has[n] = (m.Physics?.Parts.Count ?? 0) > 0; }
var put = new Dictionary<string, List<Sandbox.Clutter.ClutterGridSystem.ClutterStorage.Instance>>(); int moved = 0;
void Move( string to, Sandbox.Clutter.ClutterGridSystem.ClutterStorage.Instance q ) { if ( !put.TryGetValue( to, out var l ) ) put[to] = l = new(); q.EnablePhysics &= has[to]; l.Add( q ); moved++; }
uint Mix( Vector3 p ) { unchecked { uint h = (uint)((int)p.x * 374761393 + (int)p.y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return h ^ (h >> 16); } }
foreach ( var q in st.GetInstances( W + "oak_tree_3.vmdl" ).ToArray() ) Move( q.Scale < SMALL ? "oak_forest_bush" : Mix( q.Position ) % 5 < 3 ? "oak_forest_a" : "oak_forest_b", q );
foreach ( var q in st.GetInstances( W + "weed_tree_large.vmdl" ).ToArray() ) Move( "oak_forest_scrub", q );
if ( moved == 0 ) return $"nothing old left, {before} plants";
st.ClearModel( W + "oak_tree_3.vmdl" ); st.ClearModel( W + "weed_tree_large.vmdl" ); foreach ( var (n, l) in put ) st.AddInstances( K + n + ".vmdl", l );
s.GetSystem<Sandbox.Clutter.ClutterGridSystem>().Flush(); ses.HasUnsavedChanges = true;
return new { before, after = st.TotalCount, moved, now = st.GetAllInstances().Where( q => q.Key.Contains( "oak_" ) || q.Key.Contains( "weed_tree_large" ) ).Select( q => $"{q.Key}: {q.Value.Count}" ).ToArray() };
