#line 1 "lods.cs"
var sb = new System.Text.StringBuilder();
var fl = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
object Call( object o, string n, params object[] a ) { var m = o.GetType().GetMethods( fl ).FirstOrDefault( q => q.Name == n && q.GetParameters().Length == a.Length ); return m?.Invoke( o, a ); }
foreach ( var id in "tree_oak_big_a tree_oak_big_b tree_oak_medium_a tree_oak_small_a oak_tree_3 weed_tree_large weed_tree_small beech_bush_large beech_bush_medium beech_bush_regular_medium_a beech_bush_regular_small beech_bush_small beech_shrub_tall_small beech_shrub_wide_large beech_shrub_wide_small pine_bush_low_a pine_bush_regular_b pine_shrub_tall_b pine_shrub_wide large_weed_clump dock_weed_clump tall_weed_1 budleja grass_clump_a grass_clump_b grass_clump_c grassclumpd tallgrass_a tallgrass_b rock_scatter_01 rock_scatter_pile_01 rock_scatter_pile_05 rockscatterpile06".Split( ' ' ) )
{
	var m = await Cloud.Load<Model>( "facepunch." + id );
	int max = (int)(m.GetType().GetProperty( "MaxLodLevel", fl )?.GetValue( m ) ?? -9);
	var dist = Call( m, "GetLodSwitchDistances" ) as System.Collections.IEnumerable;
	var d = dist is null ? "?" : string.Join( "/", dist.Cast<object>().Select( x => $"{x:0.##}" ) );
	var c = string.Join( "/", Enumerable.Range( 0, Math.Max( 1, max + 1 ) ).Select( l => { try { return (m.GetIndexCountForLod( l ) / 3).ToString(); } catch ( Exception e ) { return "x"; } } ) );
	string ph = m.Physics is null || m.Physics.Parts.Count == 0 ? "" : $"phys {m.PhysicsBounds.Mins / 39.37f} .. {m.PhysicsBounds.Maxs / 39.37f}";
	sb.AppendLine( $"{id} maxlod {max} switch {d} tris {c} {ph}" );
}
var scene = Editor.SceneEditorSession.Active.Scene;
sb.AppendLine( scene.Source?.ResourcePath + " roots: " + string.Join( ", ", scene.Children.Select( g => g.Name + ":" + g.GetAllObjects( true ).Count() ) ) );
var sys = scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>();
sb.AppendLine( $"clutter total {sys?.Storage?.TotalCount} physR {sys?.PhysicsRadius}" );
return sb.ToString();
