#line 1 "models.cs"
var sb = new System.Text.StringBuilder();
var mt = typeof( Model );
var fl = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
sb.AppendLine( string.Join( ", ", mt.GetMembers( fl ).Where( m => m.Name.ToLower().Contains( "lod" ) || m.Name.Contains( "Mesh" ) || m.Name.Contains( "Ind" ) || m.Name.Contains( "Vert" ) || m.Name.Contains( "Bounds" ) ).Select( m => m.ToString() ) ) );
foreach ( var id in "tree_oak_big_a tree_oak_big_b tree_oak_medium_a tree_oak_small_a oak_tree_3 treeoakdeadbiga treeoakdeadbigb treeoakdeadmediuma treeoakdeadsmalla treeoakdrybiga treeoakdrybigb treeoakdrymediuma treeoakdrysmalla vista_oak_a vista_oak_b vista_tree_card_01 vista_trees_card_01 vista_trees_card_3 weed_tree_large weed_tree_small beech_bush_large beech_bush_medium beech_bush_regular_medium_a beech_bush_regular_medium_b beech_bush_regular_small beech_bush_small beech_shrub_tall_small beech_shrub_wide_large beech_shrub_wide_small pine_bush_low_a pine_bush_low_b pine_bush_regular_a pine_bush_regular_b pine_bush_regular_c pine_shrub_tall_a pine_shrub_tall_b pine_shrub_wide budleja dock_weed_clump large_weed_clump large_weed_clump_2 tall_weed_1 yellow_weed_flower grass_clump_a grass_clump_b grass_clump_c grassclumpd grass_weeds_01 grass_weeds_02 grass_weeds_03 tallgrass_a tallgrass_b tallgrass_c summer_flowers_01 summer_flowers_02 summer_flowers_03 summer_flowers_04 rock_scatter_01 rock_scatter_02 rock_scatter_03 rock_scatter_pile_01 rock_scatter_pile_02 rock_scatter_pile_03 rock_scatter_pile_04 rock_scatter_pile_05 rockscatterpile05 rockscatterpile06 terrain_embankment_a1 terrain_embankment_a2 terrain_embankment_a3 terrain_embankment_a4 terrain_embankment_a5".Split( ' ' ) )
{
	try
	{
		var m = await Cloud.Load<Model>( "facepunch." + id );
		if ( m is null || m.IsError ) { sb.AppendLine( id + " ERROR" ); continue; }
		var b = m.Bounds; string idx = "";
		try { idx = "i" + m.GetIndexCount( 0 ); } catch ( Exception ) { try { idx = "t" + m.GetIndices().Length / 3; } catch ( Exception e2 ) { idx = e2.GetType().Name; } }
		sb.AppendLine( $"{id} {m.ResourcePath} size {b.Size.x / 39.37f:0.0}x{b.Size.y / 39.37f:0.0}x{b.Size.z / 39.37f:0.0}m minz {b.Mins.z:0} ctr {b.Center.x:0},{b.Center.y:0} phys {m.Physics?.Parts.Count ?? 0} meshes {m.MeshCount} {idx} mats {string.Join( ",", m.Materials.Select( q => q.Name.Split( '/' ).Last() ) )}" );
	}
	catch ( Exception e ) { sb.AppendLine( id + " " + e.Message ); }
}
return sb.ToString();
