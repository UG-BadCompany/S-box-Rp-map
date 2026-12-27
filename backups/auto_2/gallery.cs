// Lines the installed kit up in rows for visual review. Run in scenes/kit_gallery.scene only.
var s = Editor.SceneEditorSession.Active.Scene;
if ( s.Source?.ResourcePath != "scenes/kit_gallery.scene" ) throw new Exception( "Open scenes/kit_gallery.scene first" );
using var scope = s.Push();
foreach ( var go in s.GetAllObjects( true ).Where( x => x.Name.StartsWith( "KIT " ) || x.Name == "Block" ).ToArray() ) go.DestroyImmediate();
var rows = new[]{
	"corrugated_wall_a_128 corrugated_windowframe_a_128 metal_beam_a_128 metal_beam_b_128 metal_beam_stairs_a_128 trim_metal_roof_ledge_128 windowframe_metal_b metal_door_01a metaldoor02a aircon_unit_large_128x64_a aircon electricalindustrialpanel1 cable_tray_a pipe_a_128 wall_vent_a_32",
	"street_lamp_tall telegraph_pole road_barrier_straight_a metal_fence_panel street_cabinet_medium temporary_barrier parking_barrier shippingcontainer shippingcontainer02 skip ibc_water_tank bulkbaga2 pallet_dev toolchest office_desk",
	"forklift_down_dev truck_cargo_dev pickup_dev van_dev car_dev vista_truck vista_pickup vista_car vista_flatbed",
	"tree_oak_big_a tree_oak_big_b tree_oak_medium_a tree_oak_small_a treeoakdrymediuma oak_tree_3 pine_bush_regular_a pine_shrub_tall_a beech_shrub_wide_large tallgrass_a grass_clump_a weed_tree_large",
	"suburb_block_1 terrace_houses_01 vistawarehouse01 vista_warehouse_03a vista_farm_building_01 vista_farm_silo vistatower01 vistaflat01" };
float x = 0; var cams = new List<string>();
foreach ( var row in rows )
{
	var ms = new List<Model>();
	foreach ( var id in row.Split( ' ' ) ) ms.Add( await Cloud.Load<Model>( "facepunch." + id ) );
	float depth = ms.Max( m => m.Bounds.Size.x ), width = ms.Sum( m => m.Bounds.Size.y + 60 + m.Bounds.Size.y * .1f ), tall = ms.Max( m => m.Bounds.Size.z );
	float y = -width / 2;
	foreach ( var m in ms )
	{
		var go = new GameObject( true, "KIT " + m.ResourcePath );
		float gap = 60 + m.Bounds.Size.y * .1f;
		go.WorldPosition = new Vector3( x - m.Bounds.Center.x, y - m.Bounds.Mins.y, -m.Bounds.Mins.z );
		go.Components.Create<ModelRenderer>().Model = m;
		y += m.Bounds.Size.y + gap;
	}
	float back = depth / 2 + width * .56f;
	cams.Add( $"{x - back:0},0,{MathF.Max( 90, tall * .6f ):0}" );
	x += depth + 3000 + tall * 2;
}
return cams;
