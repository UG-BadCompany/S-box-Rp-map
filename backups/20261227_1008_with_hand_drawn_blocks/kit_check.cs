// Installs the candidate kit and reports bounds (inches). Writes docs/kit_bounds.json.
var models = @"corrugated_wall_a_128 corrugated_wall_a_sheet_128 corrugated_windowframe_a_128 corrugated_windowframe_a_64 metal_beam_a_128 metal_beam_b_128 metal_beam_base_a metal_beam_corner_a_128 metal_beam_a_bracket_in metal_beam_stairs_a_128 trim_metal_roof_border_128 trim_metal_roof_border_corner trim_metal_roof_ledge_128 trim_metal_roof_ledge_corner roof_side_cap_1_1 roof_top_cap_1_1 windowframe_metal_a windowframe_metal_b metal_door_01a metaldoor02a industrial_light_fixture bulkhead_light industrial_stair_step_a railing railing_mid_a_64 railing_stairs_a_64 railing_pillar_straight_a catwalk_ladder
aircon_unit_large_128x64_a aircon_unit_large_64x64_a aircon electricalindustrialpanel1 electricalindustrialpanel2 electricalmeter junction_box_a cable_tray_a cable_tray_support_a pipe_a_128 pipe_wall_support_a wall_vent_a_32 boiler_exhaust_1
street_lamp_tall street_lamp_short street_lamp_pole_tall street_lamp_arm_long street_lamp_light_unit lamp_post_lamp_01 telegraph_pole road_barrier_straight_a road_barrier_end_a road_barrier_pole_a roadbarrierrustystraighta metal_fence_panel metal_fence_post street_cabinet_medium pavement_sewer_element_a trench_cover bollard temporary_barrier sign_street_name_mid hydrant_marker parking_barrier
shippingcontainer shippingcontainer02 shippingcontainer05 skip pallet_dev crate_stack_01 pipe_stack plywood_stack square_metal_stack ibc_water_tank bulkbaga2 wheelbarrow toolchest modern_shelving_a6 office_desk forklift_down_dev truck_cargo_dev pickup_dev van_dev car_dev vista_truck vista_pickup vista_car vista_flatbed
tree_oak_big_a tree_oak_big_b tree_oak_medium_a tree_oak_small_a treeoakdrymediuma treeoakdrysmalla oak_tree_3 pine_bush_regular_a pine_shrub_tall_a pine_shrub_wide beech_bush_medium beech_shrub_wide_large budleja grass_clump_a grass_weeds_01 tallgrass_a tallgrass_b tall_weed_1 weed_tree_large weed_tree_small rock_scatter_01 rock_scatter_pile_01 rock_scatter_pile_04 terrain_embankment_a1 dirt_mound_a
suburb_block_1 suburb_fence suburb_shed terrace_houses_01 vistawarehouse01 vista_warehouse_03a vista_farm_building_01 vista_farm_silo vistatower01 vistaflat01 vista_trees_card_01".Split( new[]{' ','\n','\r','\t'}, StringSplitOptions.RemoveEmptyEntries );
var gate = new SemaphoreSlim( 6 );
var rows = new List<object>(); var bad = new List<string>();
async Task One( string id )
{
	await gate.WaitAsync( cancellationToken );
	try
	{
		var m = await Cloud.Load<Model>( "facepunch." + id );
		if ( m is null || m.IsError ) { bad.Add( id ); return; }
		var b = m.Bounds;
		rows.Add( new { id, path = m.ResourcePath, size = $"{b.Size.x:0}x{b.Size.y:0}x{b.Size.z:0}", mins = $"{b.Mins.x:0},{b.Mins.y:0},{b.Mins.z:0}", phys = m.Physics?.Parts.Count ?? 0 } );
	}
	catch ( Exception e ) { bad.Add( id + ":" + e.Message ); }
	finally { gate.Release(); }
}
var sw = System.Diagnostics.Stopwatch.StartNew();
await Task.WhenAll( models.Select( One ) );
var file = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../docs/kit_bounds.json" );
System.IO.File.WriteAllText( file, Json.Serialize( rows ) );
return new { loaded = rows.Count, bad, seconds = sw.Elapsed.TotalSeconds };
