// Registers and compiles the ground materials of make_rock.py. Does not touch the scene. Run: python sb.py cs compile_ground.cs
var folder = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "materials", "ironvale_terrain" ); var rows = new List<string>();
foreach ( var name in new[] { "ironvale_rock", "ironvale_scree" } )
{
	foreach ( var part in new[] { "_color.png", "_normal.png", "_rough.png", "_height.png", "_ao.png", ".tmat" } ) { var p = System.IO.Path.Combine( folder, name + part ); if ( Editor.AssetSystem.FindByPath( p ) is null ) Editor.AssetSystem.RegisterFile( p ); }
	var a = Editor.AssetSystem.FindByPath( System.IO.Path.Combine( folder, name + ".tmat" ) ); bool ok = a?.Compile( true ) ?? false; var m = ResourceLibrary.Get<TerrainMaterial>( $"materials/ironvale_terrain/{name}.tmat" );
	rows.Add( $"{name}: compiled {ok}, colour {m?.BCRTexture?.Width} {m?.BCRTexture?.ImageFormat}, normal {m?.NHOTexture?.Width} {m?.NHOTexture?.ImageFormat}, repeats every {m?.UVScale * .8128f:0.0} m" );
}
return rows;
