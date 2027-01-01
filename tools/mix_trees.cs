// USER, 31 Dec 2026: "I really don't wanna change the tree model ... I like the fullness of it. Maybe you can make some that are like dead or not as big and stuff like that around the map".
// And: "I really enjoy the naturey look of the entire map ... a shame to remove and change so much trees". So NO tree is taken out (thin_trees.cs and opt3_plants.cs are not run); only about one in fifteen big oaks becomes a younger one or, on high and rocky ground, a dead tree.
// python sb.py cs lib.cs mix_trees.cs     after all plant scripts; runs once.
const string OAK = "models/props/nature/weeds/oak_tree_3.vmdl", K = "models/ironvale_kit/"; const float SMALL = .46f; var sys = scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); var st = sys.Storage;
var names = new[] { "dead_tree_tall", "dead_tree_bent", "dead_tree_snag" }; var solid = new Dictionary<string, bool>(); var high = new Dictionary<string, float>(); foreach ( var n in names ) { var m = Model.Load( K + n + ".vmdl" ); if ( m is null || m.IsError ) return "not compiled: " + n; solid[n] = (m.Physics?.Parts.Count ?? 0) > 0; high[n] = m.Bounds.Size.z / U; }
var note = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/mixed.txt" ); if ( System.IO.File.Exists( note ) && System.IO.File.ReadAllText( note ).Trim() == st.GetInstances( OAK ).Count().ToString() ) return "mixed already"; float oakHigh = Model.Load( OAK ).Bounds.Size.z / U;
uint Mix( Vector3 p, int salt ) { unchecked { uint h = (uint)((int)p.x * 374761393 + (int)p.y * 668265263 + salt * 1442695041); h = (h ^ (h >> 13)) * 1274126177; return h ^ (h >> 16); } } float R( Vector3 p, int salt ) => Mix( p, salt ) % 10007 / 10007f;
float Steep( Vector3 p ) { float gx = (Ground( p.x + 6, p.y ) - Ground( p.x - 6, p.y )) / 12, gy = (Ground( p.x, p.y + 6 ) - Ground( p.x, p.y - 6 )) / 12; return MathF.Sqrt( gx * gx + gy * gy ); }
bool Town( Vector3 p ) => p.x is > -600 and < -60 && p.y is > -460 and < 60 || p.x is > 200 and < 620 && p.y is > -350 and < 20 || p.y < -780 && p.x is > -350 and < 560 || p.x is > -960 and < -720 && p.y is > 380 and < 720;
var stay = new List<Sandbox.Clutter.ClutterGridSystem.ClutterStorage.Instance>(); var put = names.ToDictionary( n => n, _ => new List<Sandbox.Clutter.ClutterGridSystem.ClutterStorage.Instance>() ); int young = 0, dead = 0;
void Give( string n, Sandbox.Clutter.ClutterGridSystem.ClutterStorage.Instance q, float scale ) { q.Scale = scale; q.EnablePhysics &= solid[n]; put[n].Add( q ); }
foreach ( var one in st.GetInstances( OAK ).ToArray() )
{
	var q = one; var w = q.Position; var p = w / U; if ( q.Scale < SMALL || MathF.Abs( p.x ) > 1270 || MathF.Abs( p.y ) > 1270 ) { stay.Add( q ); continue; }
	bool town = Town( p ); float rough = Math.Clamp( (Steep( p ) - .25f) * 1.6f, 0, 1 ) * .5f + Math.Clamp( (p.z - 105) / 60, 0, 1 ) * .5f, d = town ? 0 : .008f + .07f * rough, r = R( w, 1 );
	if ( r < d ) { var n = R( w, 2 ) < .45f ? "dead_tree_tall" : R( w, 2 ) < .75f ? "dead_tree_bent" : "dead_tree_snag"; Give( n, q, q.Scale * oakHigh / high[n] * (n == "dead_tree_snag" ? .45f : .62f + .25f * R( w, 3 )) ); dead++; }
	else if ( r < d + (town ? .02f : .05f) ) { q.Scale *= .58f + .24f * R( w, 4 ); stay.Add( q ); young++; }
	else stay.Add( q );
}
st.ClearModel( OAK ); st.AddInstances( OAK, stay ); foreach ( var (n, l) in put ) if ( l.Count > 0 ) st.AddInstances( K + n + ".vmdl", l ); sys.Flush(); System.IO.File.WriteAllText( note, st.GetInstances( OAK ).Count().ToString() ); Editor.SceneEditorSession.Active.HasUnsavedChanges = true;
return new { fullOaks = stay.Count - young, young, dead, total = st.TotalCount };
