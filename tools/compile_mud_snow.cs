// Registers and compiles surfaces and materials of make_mud_snow.py / make_surfaces.py. Does not touch the scene. python sb.py cs compile_mud_snow.cs
var assets = Project.Current.GetAssetsPath(); var rows = new List<string>();
string F( string p ) => System.IO.Path.Combine( assets, p );
Editor.Asset Reg( string p ) { p = F( p ); return Editor.AssetSystem.FindByPath( p ) ?? Editor.AssetSystem.RegisterFile( p ); }
foreach ( var s in new[] { "tw_mud", "tw_snow", "tw_snow_deep", "tw_ice" } ) { var a = Reg( $"surfaces/ironvale/{s}.surface" ); rows.Add( $"{s}: {a.IsCompiledAndUpToDate || a.Compile( true )} loaded {ResourceLibrary.Get<Surface>( $"surfaces/ironvale/{s}.surface" )?.ResourceName}" ); }
foreach ( var name in new[] { "ironvale_mud", "ironvale_snow", "ironvale_snow_wide", "ironvale_mud_wide" } )
{
	foreach ( var part in new[] { "_color.png", "_normal.png", "_rough.png", "_height.png", "_ao.png" } ) Reg( $"materials/ironvale_terrain/{name.Replace( "_wide", "" )}{part}" );
	var a = Reg( $"materials/ironvale_terrain/{name}.tmat" ); bool ok = a is not null && (a.IsCompiledAndUpToDate || a.Compile( true )); var m = ResourceLibrary.Get<TerrainMaterial>( $"materials/ironvale_terrain/{name}.tmat" );
	rows.Add( $"{name}: compiled {ok}, colour {m?.BCRTexture?.Width}, normal {m?.NHOTexture?.Width}, repeats {m?.UVScale * .8128f:0.0} m, surface {m?.Surface?.ResourceName}" );
}
foreach ( var p in new[] { "ironvale_mudwater_color.png", "ironvale_mudwater_rough.png" } ) Reg( "materials/ironvale_terrain/" + p );
foreach ( var p in new[] { "_color.png", "_normal.png", "_rough.png" } ) Reg( "materials/ironvale_offroad/pond_ice" + p ); foreach ( var p in new[] { "_color.png", "_normal.png", "_rough.png", "_trans.png" } ) Reg( "materials/ironvale_offroad/mud_pool" + p );
foreach ( var v in new[] { "mud_ruts", "mud_water", "mud_pool", "pond_ice", "snow_cap" } ) { var a = Reg( $"materials/ironvale_offroad/{v}.vmat" ); bool ok = a is not null && (a.IsCompiledAndUpToDate || a.Compile( true )); var m = Material.Load( $"materials/ironvale_offroad/{v}.vmat" ); rows.Add( $"{v}: compiled {ok}, error {m?.IsError}" ); }
return rows;
